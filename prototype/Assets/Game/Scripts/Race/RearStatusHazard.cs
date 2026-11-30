using UnityEngine;

/// <summary>Shared rear trap behavior for trashcan, gritty litter, and Goooze.</summary>
public sealed class RearStatusHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public HeldItemKind Kind;
    public float LifetimeSeconds = 12f;

    private Material material;
    private Transform visual;
    private float bornAt;
    private bool spent;
    private bool preview;
    private BoxCollider trigger;

    public static RearStatusHazard Spawn(ItemHolder owner, HeldItemKind kind)
    {
        if (owner == null) return null;
        GameObject root = new GameObject(kind + " Rear Hazard");
        root.transform.position = owner.transform.position - owner.transform.forward * 2.8f;
        root.transform.rotation = owner.transform.rotation;
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.25f, 1f, 2.25f);
        RearStatusHazard hazard = root.AddComponent<RearStatusHazard>();
        hazard.Owner = owner;
        hazard.Kind = kind;
        hazard.trigger = trigger;
        hazard.Build();
        return hazard;
    }

    public static RearStatusHazard BeginPreview(ItemHolder owner, HeldItemKind kind)
    {
        RearStatusHazard hazard = Spawn(owner, kind);
        if (hazard == null) return null;
        hazard.preview = true;
        hazard.trigger.enabled = false;
        hazard.name = kind + " Held Preview";
        return hazard;
    }

    public void Place()
    {
        if (!preview) return;
        FollowOwner();
        preview = false;
        bornAt = Time.time;
        trigger.enabled = true;
        name = Kind + " Rear Hazard";
    }

    private void FollowOwner()
    {
        if (Owner == null) return;
        transform.SetPositionAndRotation(Owner.transform.position -
            Owner.transform.forward * 2.8f, Owner.transform.rotation);
    }

    private void Build()
    {
        material = new Material(Shader.Find("Standard"));
        material.color = Kind == HeldItemKind.Trashcan ?
            new Color(0.38f, 0.46f, 0.51f) :
            Kind == HeldItemKind.GrittyLitter ?
                new Color(0.75f, 0.66f, 0.40f) :
                new Color(0.22f, 0.80f, 0.29f);
        GameObject art = GameObject.CreatePrimitive(
            Kind == HeldItemKind.Trashcan ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
        art.name = Kind + " Art";
        art.transform.SetParent(transform, false);
        art.transform.localPosition = new Vector3(0f, -0.24f, 0f);
        art.transform.localScale = Kind == HeldItemKind.Trashcan ?
            new Vector3(0.66f, 0.54f, 0.66f) :
            new Vector3(1.45f, 0.28f, 1.45f);
        Collider artCollider = art.GetComponent<Collider>();
        artCollider.enabled = false;
        Destroy(artCollider);
        art.GetComponent<Renderer>().sharedMaterial = material;
        visual = art.transform;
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
        if (age > LifetimeSeconds) { Destroy(gameObject); return; }
        if (visual == null) return;
        // Goooze bounces briefly before settling, as described by the manual.
        if (Kind == HeldItemKind.Goooze && age < 1.1f)
            visual.localPosition = new Vector3(0f,
                -0.24f + Mathf.Abs(Mathf.Sin(age * 13f)) * (1f - age / 1.1f), 0f);
        visual.Rotate(0f, 35f * Time.deltaTime, 0f, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (spent || preview) return;
        ItemHolder victim = other.GetComponentInParent<ItemHolder>();
        if (victim == null || victim == Owner) return;
        float duration = Kind == HeldItemKind.Trashcan ? 3.2f :
            Kind == HeldItemKind.GrittyLitter ? 1.35f : 2.25f;
        bool hit = victim.TryApplyStatus(Kind, duration);
        if (Owner != null) Owner.RecordWeaponImpact(hit);
        if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        spent = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
