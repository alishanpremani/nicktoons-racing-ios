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
    private Transform[] puffs;
    private float bornAt;
    private bool spent;

    public static RearPowderHazard Spawn(ItemHolder owner)
    {
        if (owner == null) return null;
        GameObject patch = new GameObject("Talcum Powder Patch");
        patch.transform.position = owner.transform.position -
            owner.transform.forward * 3.4f;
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
        }
        hazard.BuildVisual();
        return hazard;
    }

    private void BuildVisual()
    {
        WeaponVisual.Mount(transform, HeldItemKind.Powder, 0.9f, 0.15f);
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
        bool hit = victim.TryApplySlow(SlowSeconds, SpeedMultiplier);
        if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
        CoconutHitEffect.Spawn(victim.transform, hit, HeldItemKind.Powder);
        spent = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (powderMaterial != null) Destroy(powderMaterial);
    }
}
