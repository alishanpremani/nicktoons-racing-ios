using UnityEditor.SceneManagement;
using UnityEngine;

// Regenerates the source scenes only. Never invokes BuildPipeline or Xcode.
public static class CourseLengthCheck
{
    public static void RegenerateAndVerify()
    {
        PlayableRaceBootstrap.CreatePlayableRace();
        PlayableRaceBootstrap.CreateDamPrix();
        PlayableRaceBootstrap.CreateRancidRaceway();
        PlayableRaceBootstrap.CreateBikiniBottomBlowout();
        Verify();
    }

    public static void Verify()
    {
        foreach (var name in CupProgression.Scenes)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity");
            Physics.SyncTransforms();
            var race = Object.FindFirstObjectByType<RaceDirector>();
            var road = GameObject.Find("Raceway Road").GetComponent<MeshCollider>();
            var ground = GameObject.Find("Ground").GetComponent<Collider>();
            var points = road.sharedMesh.vertices;
            int count = points.Length / 2 - 1;
            Vector3 Mid(int i) => (points[i * 2] + points[i * 2 + 1]) * .5f;
            void Require(bool valid, string issue)
            {
                if (!valid) throw new System.Exception(name + " " + issue);
            }

            float length = 0f;
            int lips = 0;
            for (int i = 0; i < count; i++)
            {
                Vector3 a = Mid(i), b = Mid(i + 1);
                length += Vector3.Distance(a, b);
                Vector3 across = points[i * 2 + 1] - points[i * 2];
                Require(Mathf.Abs(across.magnitude - 28f) < .01f, "road width at " + i);
                if (a.y < 1f && b.y >= 1f) lips++;
                for (int side = 0; side < 2; side++)
                {
                    int j = i * 2 + side;
                    Require(Vector3.Cross(points[j + 2] - points[j], across).y > 0,
                        "folded inside edge at " + i);
                    Vector3 shoulder = points[j] + across.normalized * (side == 0 ? -6 : 6);
                    Require(ground.Raycast(new Ray(shoulder + Vector3.up * 4, Vector3.down), out _, 8f),
                        "missing recovery ground at " + i);
                }
                // Probe three common racing lines. Ignore the grid, triggers and road.
                for (int lane = -1; lane <= 1; lane++)
                {
                    Vector3 p = a + across.normalized * (lane * 6f) + Vector3.up;
                    foreach (var hit in Physics.OverlapSphere(p, .35f, ~0, QueryTriggerInteraction.Ignore))
                        Require(hit == road || hit.attachedRigidbody, "lane " + lane +
                            " obstructed by " + hit.name + " at " + i);
                }
            }
            Require(length > 1030 && length < 1210, "lap length " + length);
            Require(lips == 2, "expected two independent launch ramps");
            Require(Vector3.Distance(Mid(0), Mid(count)) < .01f, "open finish seam");
            foreach (var racer in race.Racers)
            {
                Require(road.Raycast(new Ray(racer.transform.position + Vector3.up, Vector3.down),
                    out _, 3f), "grid kart outside road");
                var route = racer.GetComponent<KartRespawn>().Waypoints;
                for (int k = 0; k < route.Length; k++)
                    Require(Vector3.Distance(route[k].position, Mid(k * count / route.Length)) < .2f,
                        "recovery waypoint mismatch " + k);
            }
            for (int k = 0; k < race.Checkpoints.Length; k++)
            {
                var gate = race.Checkpoints[k].GetComponent<BoxCollider>();
                var p = Mid(Mathf.RoundToInt(k * count / (float)race.Checkpoints.Length)) + Vector3.up;
                Require(gate.isTrigger && Vector3.Distance(gate.ClosestPoint(p), p) < .01f,
                    "gate misses road " + k);
            }
            float speed = race.Racers[0].GetComponent<KartMotor>().TopSpeed;
            Debug.Log($"PASS {name}: {length:F1} m, {length / speed:F1} s at {speed:F2} m/s constant cruise. " +
                "Checked road edges, clear lanes, recovery ground, ramps, spawn grid, waypoints and gates.");
        }
        EditorSceneManager.OpenScene("Assets/Scenes/" + CupProgression.Scenes[0] + ".unity");
    }
}
