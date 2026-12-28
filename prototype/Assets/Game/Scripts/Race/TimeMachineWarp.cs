using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Each pulse passes one live rival. Only the art shrinks through the portal.</summary>
public sealed class TimeMachineWarp : MonoBehaviour
{
    private RacerProgress driver;
    private RaceDirector race;
    private Rigidbody body;
    private Transform art, dial;
    private Vector3 restScale;
    private Material glow;
    private static Mesh clockFace;
    private static readonly float[] Lanes = { 0f, -3f, 3f, -6f, 6f, -9f, 9f };

    public static bool TryBegin(ItemHolder owner, bool powered)
    {
        if (!owner || Time.timeScale <= 0f || owner.GetComponent<TimeMachineWarp>() ||
            !owner.TryGetComponent<RacerProgress>(out var me) || me.Finished ||
            !owner.TryGetComponent<Rigidbody>(out var kart)) return false;
        var race = me.Director;
        if (!race || !race.RaceActive || race.Checkpoints == null || race.Racers == null)
            return false;
        int place = race.GetPlace(me);
        int hops = powered && place > 2 ? 2 : 1;
        // Reject a bad destination before ItemHolder consumes the pickup.
        if (!FindLanding(me, place, out _, out _, out _, hops == 2 ? 2f : 5f)) return false;

        WeaponVisual.Mount(owner.transform, HeldItemKind.TimeMachine, 1.1f, 1.57f, .95f, powered);
        var warp = owner.gameObject.AddComponent<TimeMachineWarp>();
        warp.driver = me;
        warp.race = race;
        warp.body = kart;
        if (owner.TryGetComponent<RacerVisualIdentity>(out var identity) && identity.VisualRoot)
        {
            warp.art = identity.VisualRoot;
            warp.restScale = warp.art.localScale;
        }
        warp.StartCoroutine(warp.Play(owner, place - hops, hops, powered));
        return true;
    }

    private bool Racing => driver && !driver.Finished && race && race.RaceActive && body;

    private IEnumerator Play(ItemHolder owner, int goal, int hops, bool powered)
    {
        BuildDial();
        bool moved = false;
        for (int hop = 0; hop < hops && Racing; hop++)
        {
            // Always show both pulses when used from third or farther back.
            // In a tight group the first jump can already clear both rivals.
            yield return Pulse(true, hop);
            if (!Racing) break;
            // A gate crossing or a passing kart can close a lane during
            // wind-up. Recheck briefly, counting only scaled racing time.
            float retryUntil = Time.time + .18f;
            while (Racing)
            {
                int place = race.GetPlace(driver);
                if (place <= goal) break;
                if (Hop(place, hop == hops - 1 ? 5f : 2f))
                {
                    moved = true;
                    if (powered) owner.Motor.ApplyTrackBoost(1.25f, 1.2f);
                    break;
                }
                if (Time.time >= retryUntil) break;
                yield return new WaitForSeconds(.04f);
            }
            yield return Pulse(false, hop);
            if (hop + 1 < hops && Racing) yield return new WaitForSeconds(.22f);
        }
        if (!moved && Racing && race.GetPlace(driver) > goal)
            owner.TryCollect(HeldItemKind.TimeMachine);
        Destroy(this);
    }

    private bool Hop(int place, float lead)
    {
        if (!FindLanding(driver, place, out var next, out var destination, out var forward, lead))
            return false;
        float score = next.GetProgressScore(race.Checkpoints, race.CheckpointsPerLap);
        driver.WarpAheadOf(next, score);
        body.position = destination;
        body.rotation = Quaternion.LookRotation(forward, Vector3.up);
        float speed = next.TryGetComponent<Rigidbody>(out var other)
            ? Mathf.Max(10f, Vector3.Dot(other.linearVelocity, forward)) : 10f;
        body.linearVelocity = forward * speed;
        body.angularVelocity = Vector3.zero;
        return true;
    }

    private static bool FindLanding(RacerProgress me, int place, out RacerProgress rival,
        out Vector3 destination, out Vector3 forward, float preferredLead)
    {
        rival = null;
        destination = forward = Vector3.zero;
        if (place <= 1) return false;
        var director = me.Director;
        foreach (var candidate in director.Racers)
        {
            if (!candidate || candidate == me || candidate.Finished ||
                !candidate.gameObject.activeInHierarchy || director.GetPlace(candidate) != place - 1)
                continue;
            rival = candidate;
            break;
        }
        if (!rival || !rival.TryGetComponent<KartRespawn>(out var route) ||
            route.Waypoints == null || route.Waypoints.Length < 2 ||
            rival.NextCheckpoint >= director.Checkpoints.Length) return false;
        var gate = director.Checkpoints[rival.NextCheckpoint];
        if (!gate) return false;

        // Project onto the route, independent of a spinning rival's heading.
        var path = route.Waypoints;
        int segment = -1;
        float nearest = float.PositiveInfinity;
        Vector3 center = Vector3.zero;
        for (int i = 0; i < path.Length; i++)
        {
            var a = path[i];
            var b = path[(i + 1) % path.Length];
            if (!a || !b) continue;
            var edge = b.position - a.position;
            edge.y = 0f;
            if (edge.sqrMagnitude < .01f) continue;
            float fraction = Mathf.Clamp01(Vector3.Dot(rival.transform.position - a.position, edge)
                / edge.sqrMagnitude);
            var point = Vector3.Lerp(a.position, b.position, fraction);
            var offset = point - rival.transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude >= nearest) continue;
            nearest = offset.sqrMagnitude;
            center = point;
            segment = i;
        }
        if (segment < 0) return false;

        // Use a short lead so a packed grid still shows each overtake. Never
        // teleport through the next checkpoint, especially the finish line.
        float toGate = Vector3.Dot(gate.position - center, gate.forward);
        float lead = Mathf.Clamp(toGate - 2f, .35f, preferredLead);
        for (int step = 0; step < path.Length; step++)
        {
            segment = (segment + 1) % path.Length;
            if (!path[segment]) return false;
            Vector3 end = path[segment].position;
            Vector3 edge = end - center;
            edge.y = 0f;
            float length = edge.magnitude;
            if (lead <= length)
            {
                center = Vector3.Lerp(center, end, lead / length);
                forward = edge / length;
                break;
            }
            lead -= length;
            center = end;
        }
        if (forward == Vector3.zero) return false;

        var road = GameObject.Find("Raceway Road")?.GetComponent<MeshCollider>();
        var right = Vector3.Cross(Vector3.up, forward);
        foreach (float lane in Lanes)
        {
            if (Mathf.Abs(lane) > route.RoadHalfWidth - 1.5f) continue;
            Vector3 point = center + right * lane;
            if (Vector3.Dot(point - gate.position, gate.forward) > 0f) continue;
            if (road)
            {
                if (!road.Raycast(new Ray(point + Vector3.up * 5f, Vector3.down), out var hit, 10f))
                    continue;
                point = hit.point;
            }
            bool occupied = false;
            foreach (var other in director.Racers)
            {
                if (!other || other == me || !other.gameObject.activeInHierarchy) continue;
                var gap = other.transform.position - point;
                gap.y = 0f;
                if (gap.sqrMagnitude < 2.8f * 2.8f) { occupied = true; break; }
            }
            if (occupied) continue;
            destination = point + Vector3.up * .85f;
            return true;
        }
        return false;
    }

    private IEnumerator Pulse(bool depart, int hop)
    {
        float duration = depart ? .16f : .26f;
        for (float age = 0f; age < duration && Racing; age += Time.deltaTime)
        {
            float t = age / duration;
            float pulse = depart ? t : 1f - t;
            float size = Mathf.SmoothStep(1f, .015f, pulse);
            if (art) art.localScale = restScale * (size + (depart ? 0f : .15f * Mathf.Sin(t * Mathf.PI)));
            dial.localPosition = new Vector3(0f, .4f, Mathf.Lerp(.9f, -1.2f, t));
            dial.localRotation = Quaternion.Euler(20f, 0f, (depart ? -1f : 1f) * t * 195f);
            dial.localScale = Vector3.one * (depart ? 1.55f - t * 1.4f : .15f + t * 1.95f);
            var tint = hop == 0 ? new Color(.05f, .88f, 1f) : new Color(1f, .61f, .08f);
            glow.SetColor("_EmissionColor", Color.Lerp(tint, Color.white, pulse * pulse));
            glow.color = tint;
            yield return null;
        }
        if (art) art.localScale = restScale * (depart ? .015f : 1f);
        dial.localScale = Vector3.zero;
    }

    private void BuildDial()
    {
        dial = new GameObject("Time Machine dial").transform;
        dial.SetParent(transform, false);
        glow = new Material(Shader.Find("Standard"));
        glow.EnableKeyword("_EMISSION");
        if (!clockFace) clockFace = MakeClockFace();
        dial.gameObject.AddComponent<MeshFilter>().sharedMesh = clockFace;
        var surface = dial.gameObject.AddComponent<MeshRenderer>();
        surface.sharedMaterial = glow;
        surface.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        surface.receiveShadows = false;
    }

    // Two broken concentric arcs and twelve hour marks in a single draw.
    private static Mesh MakeClockFace()
    {
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        void Arc(float start, float end, float inner, float outer)
        {
            var a = new Vector3(Mathf.Cos(start), Mathf.Sin(start), 0f);
            var b = new Vector3(Mathf.Cos(end), Mathf.Sin(end), 0f);
            int n = vertices.Count;
            vertices.Add(a * inner);
            vertices.Add(a * outer);
            vertices.Add(b * inner);
            vertices.Add(b * outer);
            triangles.AddRange(new[] { n, n+2, n+1, n+1, n+2, n+3, n, n+1, n+2, n+1, n+3, n+2 });
        }
        float step = Mathf.PI / 36f;
        for (int i = 0; i < 72; i++)
        {
            float angle = step * i;
            if (i % 18 < 16) Arc(angle, angle + step, .96f, 1f);
            if (i % 24 > 2) Arc(angle, angle + step, 1.04f, 1.06f);
            if (i % 6 == 0) Arc(angle - .039f, angle + .039f, i % 18 == 0 ? .67f : .78f, .92f);
        }
        var mesh = new Mesh { name = "Clock portal" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        // Both windings draw the same dial from chase and reverse cameras.
        // Recalculating would cancel opposing normals on the shared vertices.
        var normals = new Vector3[vertices.Count];
        for (int i = 0; i < normals.Length; i++) normals[i] = Vector3.back;
        mesh.normals = normals;
        return mesh;
    }

    private void OnDisable()
    {
        if (art) art.localScale = restScale;
        if (dial) Destroy(dial.gameObject);
        if (glow) Destroy(glow);
    }
}
