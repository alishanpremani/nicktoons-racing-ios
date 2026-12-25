using UnityEngine;

/// <summary>Shared rear trap behavior for trashcan, gritty litter, and Goooze.</summary>
public sealed class RearStatusHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public HeldItemKind Kind;
    public float LifetimeSeconds = 12f;
    // The placer alone gets a brief grace period. Rivals can be hit on the
    // first physics step, including when they overlap the newly placed trap.
    public float OwnerGraceSeconds = 0.65f;

    private Transform visual;
    private float bornAt;
    private bool spent, upgraded;
    private float restHeight;

    public static RearStatusHazard Spawn(ItemHolder owner, HeldItemKind kind)
    {
        if (owner == null) return null;
        GameObject root = new GameObject(kind + " Rear Hazard");
        root.transform.position = owner.transform.position - owner.transform.forward * 3.4f;
        root.transform.rotation = owner.transform.rotation;
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.25f, 1f, 2.25f);
        RearStatusHazard hazard = root.AddComponent<RearStatusHazard>();
        hazard.Owner = owner;
        hazard.Kind = kind;
        // Capture the upgrade now, even if the owner loses fruit before impact.
        if (owner.Powered)
        {
            if (kind == HeldItemKind.GrittyLitter)
                root.transform.localScale = new Vector3(1.8f, 1f, 1f);
            else if (kind == HeldItemKind.Trashcan)
            {
                root.transform.localScale = Vector3.one * 1.35f;
                hazard.LifetimeSeconds = 18f;
            }
            else
                root.transform.localScale = new Vector3(1.25f, 1f, 1.4f);
            hazard.upgraded = true;
        }
        hazard.Build();
        return hazard;
    }

    private void Build()
    {
        bornAt = Time.time;
        restHeight = Kind == HeldItemKind.GrittyLitter ? 0.04f : 0.16f;
        visual = WeaponVisual.Mount(transform, Kind,
            Kind == HeldItemKind.Trashcan ? 1.07f : 1.5f, restHeight);
    }

    private void Update()
    {
        float age = Time.time - bornAt;
        if (age > LifetimeSeconds) { Destroy(gameObject); return; }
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
        float duration = Kind == HeldItemKind.Trashcan ? 3.8f :
            Kind == HeldItemKind.GrittyLitter ? 1.7f : 3.0f;
        if (upgraded && Kind == HeldItemKind.Goooze) duration += .75f;
        bool hit = victim.TryApplyStatus(Kind, duration);
        if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
        if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        spent = true;
        Destroy(gameObject);
    }

}
