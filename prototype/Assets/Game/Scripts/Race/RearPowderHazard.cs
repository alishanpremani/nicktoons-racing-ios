using UnityEngine;

/// <summary>Tommy's rear drop: a visible patch that briefly slows a rival.</summary>
public sealed class RearPowderHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public float LifetimeSeconds = 12f;
    public float SlowSeconds = 2.5f;
    public float SpeedMultiplier = 0.65f;

    private Material powderMaterial;
    private Transform[] puffs;
    private float bornAt;
    private bool spent;
    private bool preview;
    private BoxCollider trigger;

    public static RearPowderHazard Spawn(ItemHolder owner)
    {
        if (owner == null) return null;
        GameObject patch = new GameObject("Talcum Powder Patch");
        patch.transform.position = owner.transform.position -
            owner.transform.forward * 2.7f;
        patch.transform.rotation = owner.transform.rotation;
        BoxCollider trigger = patch.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.4f, 0.85f, 2.2f);
        RearPowderHazard hazard = patch.AddComponent<RearPowderHazard>();
        hazard.Owner = owner;
        hazard.trigger = trigger;
        hazard.BuildVisual();
        return hazard;
    }

    public static RearPowderHazard BeginPreview(ItemHolder owner)
    {
        RearPowderHazard hazard = Spawn(owner);
        if (hazard == null) return null;
        hazard.preview = true;
        hazard.trigger.enabled = false;
        hazard.name = "Talcum Powder Held Preview";
        return hazard;
    }

    public void Place()
    {
        if (!preview) return;
        FollowOwner();
        preview = false;
        bornAt = Time.time;
        trigger.enabled = true;
        name = "Talcum Powder Patch";
    }

    private void FollowOwner()
    {
        if (Owner == null) return;
        transform.SetPositionAndRotation(Owner.transform.position -
            Owner.transform.forward * 2.7f, Owner.transform.rotation);
    }

    private void BuildVisual()
    {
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
        if (preview)
        {
            FollowOwner();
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

    private void OnTriggerEnter(Collider other)
    {
        if (spent || preview) return;
        ItemHolder victim = other.GetComponentInParent<ItemHolder>();
        if (victim == null || victim == Owner) return;
        bool hit = victim.TryApplySlow(SlowSeconds, SpeedMultiplier);
        if (Owner != null) Owner.RecordWeaponImpact(hit);
        CoconutHitEffect.Spawn(victim.transform, hit);
        spent = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (powderMaterial != null) Destroy(powderMaterial);
    }
}
