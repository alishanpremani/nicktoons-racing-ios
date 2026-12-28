using System.Collections.Generic;
using UnityEngine;

/// <summary>Shared rear trap behavior for trashcan, gritty litter, and Goooze.</summary>
public sealed class RearStatusHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public HeldItemKind Kind;
    // The placer alone gets a brief grace period. Rivals can be hit on the
    // first physics step, including when they overlap the newly placed trap.
    public float OwnerGraceSeconds = 0.65f;

    private Transform visual;
    private float bornAt;
    private bool spent;
    private int litterHits;
    private float restHeight;
    // A single pass through both cans, or a spin inside the litter, must
    // not exhaust the whole drop. Both cans share the same contact list.
    private HashSet<ItemHolder> contacts;
    private BoxCollider trigger;
    private const float SpillSeconds = 3f;
    private float spillStarted = -1f;

    public static RearStatusHazard Spawn(ItemHolder owner, HeldItemKind kind)
    {
        if (owner == null) return null;
        var center = owner.transform.position - owner.transform.forward * 3.4f;
        TryGround(ref center);
        if (!owner.Powered) return Drop(owner, kind, center, null);

        var contacts = new HashSet<ItemHolder>();
        if (kind != HeldItemKind.Trashcan) return Drop(owner, kind, center, contacts);

        Vector3 lane = owner.transform.right * 2.05f;
        Vector3 left = center - lane, right = center + lane;
        bool leftOnRoad = TryGround(ref left), rightOnRoad = TryGround(ref right);
        if (leftOnRoad != rightOnRoad)
        {
            // Near a wall, shift the pair inward instead of losing one can.
            lane *= leftOnRoad ? -1f : 1f;
            left = center;
            right = center + 2f * lane;
            TryGround(ref right);
        }
        Drop(owner, kind, left, contacts);
        return Drop(owner, kind, right, contacts);
    }

    private static Collider road;
    internal static bool TryGround(ref Vector3 position)
    {
        if (!road) road = GameObject.Find("Raceway Road")?.GetComponent<Collider>();
        if (!road || !road.Raycast(new Ray(position + Vector3.up * 3f, Vector3.down),
                out RaycastHit hit, 12f)) return false;
        position.y = hit.point.y + .4f;
        return true;
    }

    private static RearStatusHazard Drop(ItemHolder owner, HeldItemKind kind,
        Vector3 position, HashSet<ItemHolder> contacts)
    {
        GameObject root = new GameObject(kind + " Rear Hazard");
        root.transform.position = position;
        root.transform.rotation = owner.transform.rotation;
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.25f, 1f, 2.25f);
        RearStatusHazard hazard = root.AddComponent<RearStatusHazard>();
        hazard.Owner = owner;
        hazard.Kind = kind;
        hazard.trigger = trigger;
        hazard.contacts = contacts;
        // Capture the upgrade now, even if the owner loses fruit before impact.
        if (contacts != null)
        {
            if (kind == HeldItemKind.GrittyLitter)
                root.transform.localScale = new Vector3(1.8f, 1f, 1f);
            else if (kind == HeldItemKind.Trashcan)
            {
                root.transform.localScale = Vector3.one * 1.35f;
            }
            else
                root.transform.localScale = new Vector3(1.25f, 1f, 1.4f);
        }
        hazard.Build();
        return hazard;
    }

    private void Build()
    {
        bornAt = Time.time;
        restHeight = Kind == HeldItemKind.GrittyLitter ? 0.04f : 0.16f;
        visual = WeaponVisual.Mount(transform, Kind,
            Kind == HeldItemKind.Trashcan ? 1.07f : 1.5f, restHeight, powered: contacts != null);
    }

    private void Update()
    {
        float age = Time.time - bornAt;
        if (spillStarted >= 0f)
        {
            SpreadPuddle(Time.time - spillStarted);
            return;
        }
        if (visual == null) return;
        // Goooze bounces briefly before settling, as described by the manual.
        if (Kind == HeldItemKind.Goooze && age < 1.1f)
            visual.localPosition = new Vector3(0f,
                restHeight + Mathf.Abs(Mathf.Sin(age * 13f)) * (1f - age / 1.1f), 0f);
        else if (Kind != HeldItemKind.Goooze && age < 0.32f)
        {
            // The can/litter drops into place rather than blinking into a
            // fully settled pose behind the kart.
            float settle = 1f - Mathf.SmoothStep(0f, 1f, age / 0.32f);
            visual.localPosition = new Vector3(0f, restHeight + 0.42f * settle, 0f);
        }
        visual.localRotation = Quaternion.Euler(0f, 22f * Mathf.Sin(age * 3f),
            Mathf.Sin(age * 25f) * 20f * Mathf.Exp(-age * 6f));
    }

    private void SpreadPuddle(float age)
    {
        if (age >= SpillSeconds) { Destroy(gameObject); return; }
        float spread = Mathf.SmoothStep(0f, 1f, age / .32f);
        float dry = Mathf.SmoothStep(0f, 1f, (SpillSeconds - age) / .45f);
        // The visible splat and its damaging footprint expand and dry up together.
        float size = Mathf.Lerp(2.25f, 4.5f, spread) * dry;
        trigger.size = new Vector3(size, 1f, size);
        if (visual == null) return;
        float width = Mathf.Lerp(1.5f, 4.5f, spread) * dry;
        visual.localScale = new Vector3(width, Mathf.Lerp(1.5f, .28f, spread), width);
        visual.localPosition = Vector3.up * Mathf.Lerp(restHeight, -.31f, spread);
        visual.localRotation = Quaternion.identity;
    }

    // An overlap only counts once, but a later pass can spend the second
    // litter charge or trigger the surviving can. Both cans share this set.
    private void OnTriggerExit(Collider other)
    {
        if (contacts == null || Kind == HeldItemKind.Goooze) return;
        var racer = other.GetComponentInParent<ItemHolder>();
        if (racer) contacts.Remove(racer);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTrigger(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // A rival already inside the trigger at placement receives the hit.
        TryTrigger(other);
    }

    private void TryTrigger(Collider other)
    {
        if (spent) return;
        ItemHolder victim = other.GetComponentInParent<ItemHolder>();
        if (victim == null) return;
        // The placer may still trigger their own trap after the initial
        // placement window by reversing or driving back over it.
        if (victim == Owner && Time.time - bornAt < OwnerGraceSeconds) return;
        if (contacts != null && Kind == HeldItemKind.Trashcan && victim.StatusRemaining > 0f &&
            victim.ActiveStatus == HeldItemKind.Trashcan) return;
        if (contacts != null && !contacts.Add(victim)) return;
        float duration = Kind == HeldItemKind.Trashcan ? 3.8f :
            Kind == HeldItemKind.GrittyLitter ? 1.7f : 3.0f;
        if (contacts != null && Kind == HeldItemKind.Goooze) duration += .75f;
        bool hit = victim.TryApplyStatus(Kind, duration);
        if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
        if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        if (contacts != null && Kind == HeldItemKind.GrittyLitter)
        {
            if (!hit) return;
            if (++litterHits == 2)
            {
                spent = true;
                Destroy(gameObject);
                return;
            }
            if (visual != null) visual.localScale = new Vector3(1.5f, .8f, 1.5f);
            return;
        }
        if (spillStarted >= 0f) return;
        if (contacts != null && Kind == HeldItemKind.Goooze && hit)
        {
            spillStarted = Time.time;
            // Stop the idle squash before flattening the authored model.
            if (visual != null && visual.GetComponentInChildren<WeaponVisual>() is WeaponVisual motion)
                motion.enabled = false;
            return;
        }
        // Unity does not send Exit when this particular can is destroyed.
        // The active hit reaction protects the adjacent can until the spin clears.
        if (Kind == HeldItemKind.Trashcan) contacts?.Remove(victim);
        spent = true;
        Destroy(gameObject);
    }

}
