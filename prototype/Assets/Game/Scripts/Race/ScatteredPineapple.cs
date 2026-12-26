using System.Collections.Generic;
using UnityEngine;

/// <summary>One lost fruit, launched from a hit and collectible by a different racer.</summary>
[RequireComponent(typeof(SphereCollider))]
public sealed class ScatteredPineapple : MonoBehaviour
{
    private const float Flight = .52f, Lifetime = 8f;
    private static Mesh mesh;
    private static Material paint;
    private ItemHolder owner;
    private RaceDirector race;
    private Transform art;
    private SphereCollider pickup;
    private bool collected;
    private float born, phase;
    private Vector3 departure;

    public static void Scatter(ItemHolder victim, int count)
    {
        if (count <= 0 || !victim.TryGetComponent<RacerProgress>(out var driver) ||
            !driver.Director || !driver.Director.RaceActive || driver.Director.Mode == RaceMode.TimeTrial) return;

        Vector3 origin = victim.transform.position;
        Vector3 forward = victim.transform.forward;
        float lane = 0f, limit = 12f;
        // A spun-out or off-road racer still sheds fruit onto the track.
        if (victim.TryGetComponent<KartRespawn>(out var route) && route.Waypoints != null &&
            route.FindClosestRoutePoint(out var center, out var along, out _))
        {
            origin = center;
            forward = along;
            limit = Mathf.Max(2.5f, route.RoadHalfWidth - 1.5f);
            lane = Mathf.Clamp(Vector3.Dot(victim.transform.position - center,
                Vector3.Cross(Vector3.up, forward)), 2.5f - limit, limit - 2.5f);
        }
        var right = Vector3.Cross(Vector3.up, forward);
        if (!mesh || !paint) CreateArt();
        for (int i = 0; i < count; i++)
        {
            float side = i - .5f * (count - 1);
            var point = origin + right * (lane + 2.35f * side) - forward * (3.8f - Mathf.Abs(side) * 1.6f);
            // Settle against the actual ramp profile when available.
            if (RearStatusHazard.TryGround(ref point)) point.y += .23f;
            else point.y = origin.y + .55f;
            var fruit = new GameObject("Scattered pineapple").AddComponent<ScatteredPineapple>();
            fruit.transform.position = point;
            fruit.owner = victim;
            fruit.race = driver.Director;
            fruit.born = Time.time;
            fruit.phase = side * 2f;
            fruit.departure = victim.transform.position + Vector3.up * .75f - point;
            fruit.pickup = fruit.GetComponent<SphereCollider>();
            fruit.pickup.isTrigger = true;
            fruit.pickup.radius = .78f;
            fruit.pickup.enabled = false;
            var model = new GameObject("Golden rind");
            fruit.art = model.transform;
            fruit.art.SetParent(fruit.transform, false);
            fruit.art.localPosition = fruit.departure;
            model.AddComponent<MeshFilter>().sharedMesh = mesh;
            model.AddComponent<MeshRenderer>().sharedMaterial = paint;
        }
    }

    private void Update()
    {
        float age = Time.time - born;
        if (collected || !race || !race.RaceActive || age >= Lifetime)
        {
            Destroy(gameObject);
            return;
        }
        float t = Mathf.Clamp01(age / Flight);
        if (t >= 1f && !pickup.enabled) pickup.enabled = true;
        float pulse = age * 5f + phase;
        art.localPosition = departure * (1f - t) +
            Vector3.up * (6f * t * (1f - t) + .09f * Mathf.Sin(pulse));
        art.localRotation = Quaternion.Euler(360f * t, 150f * age, 9f * Mathf.Sin(pulse));
        float size = Mathf.SmoothStep(.3f, 1f, t * 3f) * Mathf.Clamp01((Lifetime - age) * 2f);
        art.localScale = Vector3.one * size;
    }

    public bool CanCollect(ItemHolder racer) => racer && racer != owner && !racer.Powered &&
        !collected && pickup.enabled && race && race.RaceActive && Time.time - born < Lifetime;

    private void OnTriggerEnter(Collider other)
    {
        var racer = other.GetComponentInParent<ItemHolder>();
        if (!CanCollect(racer) || !racer.CollectPineapples(1)) return;
        collected = true;
        pickup.enabled = false;
        CoconutHitEffect.Spawn(transform, true);
        Destroy(gameObject);
    }

    // One shared mesh and texture for a whole field of dropped fruit.
    // Lower three quarters of the texture wrap the rind, top band shades the crown.
    private static void CreateArt()
    {
        const int n = 64;
        var texture = new Texture2D(n,n,TextureFormat.RGBA32,true) { name = "Pineapple skin" };
        var pixels = new Color32[n*n];
        for (int i = 0; i < pixels.Length; i++)
        {
            int x = i%n, y = i/n;
            bool groove = (x+y)%8 < 2 || (x-y+64)%8 < 2;
            pixels[i] = y >= 48 ? new Color32(111,240,48,255) :
                groove ? new Color32(219,98,8,255) : new Color32(255,220,44,255);
        }
        texture.SetPixels32(pixels);
        texture.Apply(true,true);
        paint = new Material(Shader.Find("Standard")) { name = "Pineapple gold", mainTexture = texture };
        paint.EnableKeyword("_EMISSION");
        paint.SetTexture("_EmissionMap", texture);
        paint.SetColor("_EmissionColor", Color.white * .48f);

        var points = new List<Vector3>();
        var uv = new List<Vector2>();
        var triangles = new List<int>();
        const int segments = 12;
        for (int j=0; j<=8; j++)
        {
            float latitude = (j/8f - .5f) * Mathf.PI;
            float radius = .39f * Mathf.Cos(latitude);
            for (int k=0; k<=segments; k++)
            {
                float turn = k/(float)segments;
                int a = points.Count;
                points.Add(Quaternion.Euler(0,360f*turn,0) * new Vector3(0,.47f*Mathf.Sin(latitude),radius));
                uv.Add(new Vector2(turn,.05f+.63f*j/8f));
                if (j == 8 || k == segments) continue;
                int b = a + segments + 1;
                triangles.AddRange(new[]{a,a+1,b, b,a+1,b+1});
            }
        }
        for (int k=0; k<9; k++)
        {
            var q = Quaternion.Euler(0,k*137f,0);
            int a = points.Count;
            points.Add(q * new Vector3(-.13f,.34f,0));
            points.Add(q * new Vector3(.13f,.34f,0));
            points.Add(q * new Vector3(0,.8f-.13f*(k%3),.11f+.13f*(k%3)));
            for (int i=0; i<3; i++) uv.Add(new Vector2(.5f,.88f));
            triangles.AddRange(new[]{a,a+1,a+2,a+2,a+1,a});
        }
        mesh = new Mesh { name = "Crowned pineapple" };
        mesh.SetVertices(points);
        mesh.SetUVs(0,uv);
        mesh.SetTriangles(triangles,0);
        mesh.RecalculateNormals();
    }
}
