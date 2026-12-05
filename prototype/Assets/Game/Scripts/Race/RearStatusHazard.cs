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
    private static Mesh trashcanMesh;

    // The runtime Cylinder primitive requires a CapsuleCollider. The iOS
    // player can strip that component when scene cylinders are visual-only;
    // the old build then threw while creating a trashcan and never cleared
    // the held item. This visual has no collider because the root trigger
    // handles gameplay collision.
    public static GameObject CreateTrashcanVisual(string name)
    {
        if (trashcanMesh == null) trashcanMesh = BuildTrashcanMesh();
        GameObject art = new GameObject(name);
        art.AddComponent<MeshFilter>().sharedMesh = trashcanMesh;
        art.AddComponent<MeshRenderer>();
        return art;
    }

    private static Mesh BuildTrashcanMesh()
    {
        const int sides = 12;
        Vector3[] vertices = new Vector3[sides * 2 + 2];
        int[] triangles = new int[sides * 12];
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);
            vertices[i] = new Vector3(x * 0.44f, -0.5f, z * 0.44f);
            vertices[sides + i] = new Vector3(x * 0.5f, 0.5f, z * 0.5f);
        }
        vertices[sides * 2] = new Vector3(0f, -0.5f, 0f);
        vertices[sides * 2 + 1] = new Vector3(0f, 0.5f, 0f);
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            int t = i * 12;
            triangles[t] = i;
            triangles[t + 1] = sides + i;
            triangles[t + 2] = next;
            triangles[t + 3] = next;
            triangles[t + 4] = sides + i;
            triangles[t + 5] = sides + next;
            triangles[t + 6] = sides * 2;
            triangles[t + 7] = i;
            triangles[t + 8] = next;
            triangles[t + 9] = sides * 2 + 1;
            triangles[t + 10] = sides + next;
            triangles[t + 11] = sides + i;
        }
        Mesh mesh = new Mesh { name = "Trashcan Visual Mesh" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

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
        bornAt = Time.time;
        material = new Material(Shader.Find("Standard"));
        material.color = Kind == HeldItemKind.Trashcan ?
            new Color(0.38f, 0.46f, 0.51f) :
            Kind == HeldItemKind.GrittyLitter ?
                new Color(0.75f, 0.66f, 0.40f) :
                new Color(0.22f, 0.80f, 0.29f);
        GameObject art = Kind == HeldItemKind.Trashcan
            ? CreateTrashcanVisual(Kind + " Art")
            : GameObject.CreatePrimitive(PrimitiveType.Sphere);
        art.name = Kind + " Art";
        art.transform.SetParent(transform, false);
        art.transform.localPosition = new Vector3(0f, -0.24f, 0f);
        art.transform.localScale = Kind == HeldItemKind.Trashcan ?
            new Vector3(0.90f, 0.85f, 0.90f) :
            new Vector3(1.45f, 0.28f, 1.45f);
        Collider artCollider = art.GetComponent<Collider>();
        if (artCollider != null)
        {
            artCollider.enabled = false;
            Destroy(artCollider);
        }
        art.GetComponent<Renderer>().sharedMaterial = material;
        visual = art.transform;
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
        if (victim == null) return;
        // Once armed, the placer can trigger their own trap by reversing or
        // driving a loop back over it. The initial rear offset avoids an
        // accidental self-hit at the placement frame.
        float duration = Kind == HeldItemKind.Trashcan ? 3.8f :
            Kind == HeldItemKind.GrittyLitter ? 1.7f : 3.0f;
        bool hit = victim.TryApplyStatus(Kind, duration);
        if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
        if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        spent = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
