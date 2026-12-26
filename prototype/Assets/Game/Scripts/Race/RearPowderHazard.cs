using System.Collections.Generic;
using UnityEngine;

/// <summary>Tommy's rear drop: a visible patch that briefly slows a rival.</summary>
public sealed class RearPowderHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public float LifetimeSeconds = 12f;
    // Only the placer gets grace; a racer already following close behind is
    // affected as soon as the patch enters the physics simulation.
    public float OwnerGraceSeconds = 0.65f;
    public float SlowSeconds = 3.4f;
    public float SpeedMultiplier = 0.42f;

    private Material powderMaterial;
    private Transform dispenser;
    private Transform[] puffs;
    private float bornAt;
    private bool spent;
    private HashSet<ItemHolder> contacts;
    private const float CloudSeconds = 3f;
    private float cloudStarted = -1f;

    public static RearPowderHazard Spawn(ItemHolder owner)
    {
        if (owner == null) return null;
        GameObject patch = new GameObject("Talcum Powder Patch");
        Vector3 position = owner.transform.position - owner.transform.forward * 3.4f;
        if (owner.Powered) RearStatusHazard.TryGround(ref position);
        patch.transform.position = position;
        patch.transform.rotation = owner.transform.rotation;
        BoxCollider trigger = patch.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.4f, 0.85f, 2.2f);
        RearPowderHazard hazard = patch.AddComponent<RearPowderHazard>();
        hazard.Owner = owner;
        if (owner.Powered)
        {
            patch.transform.localScale = new Vector3(1.5f, 1f, 1.25f);
            hazard.SpeedMultiplier = .32f;
            hazard.contacts = new HashSet<ItemHolder>();
        }
        hazard.BuildVisual();
        return hazard;
    }

    private void BuildVisual()
    {
        dispenser = WeaponVisual.Mount(transform, HeldItemKind.Powder, 0.9f, 0.15f);
        powderMaterial = new Material(Shader.Find("Standard"));
        powderMaterial.color = new Color(0.88f, 0.96f, 1f);
        powderMaterial.EnableKeyword("_EMISSION");
        powderMaterial.SetColor("_EmissionColor", new Color(0.06f, 0.12f, 0.16f));
        puffs = new Transform[7];
        for (int i = 0; i < puffs.Length; i++)
        {
            GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            puff.name = "Powder Puff";
            puff.transform.SetParent(transform, false);
            float angle = i * Mathf.PI * 2f / puffs.Length;
            puff.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * 0.68f, -0.2f + (i % 2) * 0.1f,
                Mathf.Sin(angle) * 0.68f);
            puff.transform.localScale = new Vector3(0.72f, 0.24f, 0.72f);
            Collider puffCollider = puff.GetComponent<Collider>();
            puffCollider.enabled = false;
            Destroy(puffCollider);
            puff.GetComponent<Renderer>().sharedMaterial = powderMaterial;
            puffs[i] = puff.transform;
        }
        bornAt = Time.time;
    }

    private void Update()
    {
        if (cloudStarted >= 0f)
        {
            AnimateCloud(Time.time - cloudStarted);
            return;
        }
        float age = Time.time - bornAt;
        if (age >= LifetimeSeconds)
        {
            Destroy(gameObject);
            return;
        }
        float pulse = 1f + 0.06f * Mathf.Sin(age * 4f);
        foreach (Transform puff in puffs)
            if (puff != null) puff.localScale = new Vector3(0.72f * pulse,
                0.24f, 0.72f * pulse);
    }

    private void Burst()
    {
        cloudStarted = Time.time;
        if (dispenser != null) dispenser.gameObject.SetActive(false);
        var trigger = GetComponent<BoxCollider>();
        trigger.center = Vector3.up * .5f;
        trigger.size = new Vector3(3.5f, 2f, 3.5f);
        // Reuse the seven powder puffs. The soft, translucent edges keep the
        // road visible through the cloud without adding a particle system.
        powderMaterial.shader = Resources.Load<Shader>("PowderMist");
        foreach (var puff in puffs)
            puff.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        AnimateCloud(0f);
    }

    private void AnimateCloud(float age)
    {
        if (age >= CloudSeconds) { Destroy(gameObject); return; }
        float bloom = 1f - Mathf.Exp(-age * 8f);
        powderMaterial.SetFloat("_Density", .69f * Mathf.SmoothStep(0f, 1f, (CloudSeconds - age) / 1.1f));
        for (int i = 0; i < puffs.Length; i++)
        {
            float angle = i * 2.4f + age * .37f;
            float radius = i == 0 ? 0f : .68f + .31f * bloom;
            float height = (.6f + .33f * Mathf.Sin(i * 4f + age * 2f)) * bloom;
            puffs[i].localPosition = new Vector3(radius * Mathf.Cos(angle),
                height + age * .16f, radius * Mathf.Sin(angle));
            float size = .72f + (1.2f + (i % 3) * .22f) * bloom;
            puffs[i].localScale = new Vector3(size, size * .92f, size);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTrigger(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryTrigger(other);
    }

    private void TryTrigger(Collider other)
    {
        if (spent) return;
        ItemHolder victim = other.GetComponentInParent<ItemHolder>();
        if (victim == null) return;
        if (victim == Owner && Time.time - bornAt < OwnerGraceSeconds) return;
        if (contacts != null && !contacts.Add(victim)) return;
        if (cloudStarted >= 0f)
        {
            // Passing through the airborne powder fogs vision only. The
            // original patch deals the slowdown and pineapple loss once.
            if (victim.ShieldRemaining <= 0f) victim.ApplyPowderFog(SlowSeconds);
            return;
        }
        bool hit = victim.TryApplySlow(SlowSeconds, SpeedMultiplier);
        if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
        CoconutHitEffect.Spawn(victim.transform, hit, HeldItemKind.Powder);
        if (hit && contacts != null)
        {
            victim.ApplyPowderFog(SlowSeconds);
            Burst();
            return;
        }
        spent = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (powderMaterial != null) Destroy(powderMaterial);
    }
}
