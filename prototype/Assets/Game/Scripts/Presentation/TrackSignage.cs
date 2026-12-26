using UnityEngine;

// Optional local art only. No campaign asset means no change to the course.
// A single approved mesh can be an illustrated facade, a banner or a bridge.
// Bake the sponsorship disclosure into the artwork. Never load remote content.
[CreateAssetMenu(menuName = "Racing/Local track signage")]
public sealed class TrackSignage : ScriptableObject
{
    [System.Serializable]
    public struct Placement
    {
        public Mesh artwork;
        public Material finish;
        [Min(0)] public int waypoint;
        [Tooltip("Metres right, up and along the road from the marker.")]
        public Vector3 offset;
        public float yaw;
        [Min(.01f)] public float scale;
    }

    public Placement[] signs;

    public static void LoadFor(RaceDirector race)
    {
        if (race.Mode == RaceMode.TimeTrial || race.Racers == null || race.Racers.Length == 0) return;
        var local = Resources.Load<TrackSignage>("TrackSigns/" + race.TrackId);
        if (local && race.Racers[0].TryGetComponent<KartRespawn>(out var route))
            local.Place(race.transform, route);
    }

    public int Place(Transform parent, KartRespawn route)
    {
        if (!route || route.Waypoints == null || signs == null) return 0;
        int placed = 0;
        foreach (var sign in signs)
        {
            if (placed == 4) break;
            if (!sign.artwork || !sign.finish || sign.waypoint < 0 ||
                sign.waypoint >= route.Waypoints.Length || sign.scale <= 0f) continue;
            Transform marker = route.Waypoints[sign.waypoint];
            if (!marker) continue;
            var rotation = Quaternion.Euler(0f, sign.yaw, 0f);
            var bounds = sign.artwork.bounds;
            Vector3 mid = sign.offset + rotation * (bounds.center * sign.scale);
            Vector3 half = bounds.extents * sign.scale;
            float halfWidth = Mathf.Abs((rotation * Vector3.right).x) * half.x +
                              Mathf.Abs((rotation * Vector3.forward).x) * half.z;
            // Fail closed if a sign intrudes into this section's driving corridor.
            if (mid.y - half.y < 7f && Mathf.Abs(mid.x) - halfWidth < route.RoadHalfWidth + 1f) continue;
            var node = new GameObject("Local sign " + sign.waypoint);
            node.transform.SetParent(parent, false);
            node.transform.SetPositionAndRotation(marker.position + marker.rotation * sign.offset,
                marker.rotation * rotation);
            node.transform.localScale = Vector3.one * sign.scale;
            node.AddComponent<MeshFilter>().sharedMesh = sign.artwork;
            var surface = node.AddComponent<MeshRenderer>();
            surface.sharedMaterial = sign.finish;
            surface.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            surface.receiveShadows = false;
            placed++;
        }
        return placed;
    }
}
