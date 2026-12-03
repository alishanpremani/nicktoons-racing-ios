using UnityEngine;

/// <summary>Shared rear trap behavior for trashcan, gritty litter, and Goooze.</summary>
public sealed class RearStatusHazard : MonoBehaviour
{
    public ItemHolder Owner;
    public HeldItemKind Kind;
    public float LifetimeSeconds = 12f;
    public float ArmingDelaySeconds = 0.65f;

    private Material material;
    private Transform visual;
    private float bornAt;
    private bool spent;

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
        hazard.Build();
        return hazard;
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
        float age = Time.time - bornAt;
        if (age > LifetimeSeconds) { Destroy(gameObject); return; }
        if (visual == null) return;
        // Goooze bounces briefly before settling, as described by the manual.
        if (Kind == HeldItemKind.Goooze && age < 1.1f)
            visual.localPosition = new Vector3(0f,
                -0.24f + Mathf.Abs(Mathf.Sin(age * 13f)) * (1f - age / 1.1f), 0f);
        else if (Kind != HeldItemKind.Goooze && age < 0.32f)
        {
            // The can/litter drops into place rather than blinking into a
            // fully settled pose behind the kart.
            float settle = 1f - Mathf.SmoothStep(0f, 1f, age / 0.32f);
            visual.localPosition = new Vector3(0f, -0.24f + 0.42f * settle, 0f);
        }
        visual.Rotate(0f, 35f * Time.deltaTime, 0f, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTrigger(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // A rival already inside the trigger when it arms still receives the
        // hit. Ignoring that initial overlap alone would make the trap inert.
        TryTrigger(other);
    }

    private void TryTrigger(Collider other)
    {
        // A tight starting pack used to consume the trap on the first physics
        // step, making a successful FIRE look like a canceled placement.
        if (spent || Time.time - bornAt < ArmingDelaySeconds) return;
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
