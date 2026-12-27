using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// One race-local mesh for contact shadows, tyre ribbons, airborne grit and
/// exhaust. Pools overwrite their oldest entry. No per-particle objects,
/// frame allocations, physics contacts or use of the gameplay RNG.
/// </summary>
[DefaultExecutionOrder(100)]
public sealed class KartSurfaceEffects : MonoBehaviour
{
    private enum Surface { Asphalt, Sand, Grass, Wet, Plank }
    // Each row follows the three submeshes in PlayableRaceBootstrap.BuildRoad,
    // followed by the shoulder material for that course.
    private static readonly Surface[,] Types =
    {
        { Surface.Sand, Surface.Asphalt, Surface.Grass, Surface.Sand },
        { Surface.Asphalt, Surface.Wet, Surface.Sand, Surface.Grass },
        { Surface.Asphalt, Surface.Asphalt, Surface.Asphalt, Surface.Grass },
        { Surface.Asphalt, Surface.Asphalt, Surface.Plank, Surface.Sand }
    };
    private static readonly Color[] Dust =
    {
        new Color(.78f,.82f,.87f,.36f), new Color(1f,.82f,.52f,.57f),
        new Color(.73f,.74f,.42f,.42f), new Color(.77f,.96f,1f,.55f),
        new Color(.91f,.7f,.42f,.38f)
    };
    private static readonly Color[] Chips =
    {
        new Color(.19f,.18f,.23f,.9f), new Color(.72f,.48f,.21f,.85f),
        new Color(.37f,.62f,.13f,.94f), new Color(.91f,1f,1f,.83f),
        new Color(.57f,.32f,.15f,.9f)
    };
    private sealed class Driver
    {
        public KartMotor motor;
        public KartRaceEffects impacts;
        public Transform chassis;
        public float interval, size, nextPulse, nextDust, lastImpact = -100f;
        public Color heat;
        public bool marking;
        public Vector3 rear, right;
        public int side = 1;
    }
    private struct Stroke
    {
        public Vector3 a,b,c,d;
        public float until;
        public Color color;
    }
    private struct Mote
    {
        public Vector3 origin, velocity;
        public float born, life, size;
        public Color color;
        public bool chip;
    }
    private readonly Stroke[] marks = new Stroke[480];
    private readonly Mote[] motes = new Mote[224];
    private int markIndex, moteIndex, track, firstEnd, secondEnd;
    private Driver[] drivers;
    private MeshCollider road;
    private Collider ground;
    private Camera view;
    private Mesh mesh;
    private Texture2D atlas;
    private Material material;
    private readonly List<Vector3> points = new List<Vector3>(3200);
    private readonly List<Vector2> uvs = new List<Vector2>(3200);
    private readonly List<Color32> colors = new List<Color32>(3200);
    private readonly List<int> indices = new List<int>(4800);
    private uint seed = 127;
    private float Noise()
    {
        seed = unchecked(1664525u * seed + 1013904223u);
        return (seed >> 8) / 16777216f;
    }

    public static void Attach(RaceDirector race)
    {
        if (!race || race.Racers == null || race.Racers.Length == 0) return;
        var road = GameObject.Find("Raceway Road")?.GetComponent<MeshCollider>();
        var shader = Shader.Find("Sprites/Default");
        if (!road || !road.sharedMesh || !shader) return;
        // Vertices are in world space. Keep this node independent of the camera.
        var node = new GameObject("Contact shadows and road spray");
        var effects = node.AddComponent<KartSurfaceEffects>();
        effects.road = road;
        effects.Setup(race,shader);
    }

    private void Setup(RaceDirector race, Shader shader)
    {
        view = Camera.main;
        ground = GameObject.Find("Ground")?.GetComponent<Collider>();
        track = Mathf.Clamp(System.Array.IndexOf(CupProgression.TrackIds, race.TrackId), 0, 3);
        var source = road.sharedMesh;
        firstEnd = (int)source.GetIndexCount(0)/3;
        secondEnd = firstEnd + (source.subMeshCount > 1 ? (int)source.GetIndexCount(1)/3 : 0);
        drivers = new Driver[race.ActiveRacerCount];
        for (int i=0; i<drivers.Length; i++)
        {
            var racer = race.Racers[i];
            if (!racer || !racer.TryGetComponent<KartMotor>(out var motor)) continue;
            racer.TryGetComponent<RacerVisualIdentity>(out var identity);
            int id = identity ? identity.RacerId : i;
            var profile = RacerTuning.For(id);
            drivers[i] = new Driver
            {
                motor = motor, impacts = racer.GetComponent<KartRaceEffects>(),
                chassis = identity && identity.VisualRoot ? identity.VisualRoot : racer.transform,
                // Low, heavy pulses for large motors, small rapid ones for sprinters.
                interval = .157f + .009f*profile.Weight - .011f*profile.Acceleration,
                size = .10f + .023f*profile.Weight,
                heat = Color.HSVToRGB(Mathf.Repeat(.08f + .381966f*id, 1f),.52f,1f),
                nextPulse = Time.time + i*.017f
            };
        }
        mesh = new Mesh { name = "Wheel contact batch" };
        mesh.MarkDynamic();
        atlas = CreateAtlas();
        material = new Material(shader) { mainTexture = atlas };
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var surface = gameObject.AddComponent<MeshRenderer>();
        surface.shadowCastingMode = ShadowCastingMode.Off;
        surface.receiveShadows = false;
        surface.lightProbeUsage = LightProbeUsage.Off;
        surface.reflectionProbeUsage = ReflectionProbeUsage.Off;
        surface.sharedMaterial = material;
    }

    // A soft radial mask and a grooved tread strip share one tiny texture.
    private static Texture2D CreateAtlas()
    {
        var texture = new Texture2D(64,128,TextureFormat.RGBA32,false)
            { name = "Tyre and smoke masks", wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[64*128];
        for (int i=0;i<pixels.Length;i++)
        {
            float x = (i%64 - 31.5f)/31.5f, y = (i/64 - 31.5f)/31.5f;
            float alpha = i < 4096 ? Mathf.SmoothStep(1,0,x*x+y*y)
                : Mathf.Clamp01((1-Mathf.Abs(x))*5) *
                    (Mathf.Abs(Mathf.Abs(x)-.38f)<.085f ? .35f : 1f);
            pixels[i] = new Color32(255,255,255,(byte)(255*alpha));
        }
        texture.SetPixels32(pixels);
        texture.Apply(false,true);
        return texture;
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0 || !mesh || !road) return;
        if (!view) view = Camera.main;
        if (!view) return;
        float now = Time.time;
        points.Clear(); colors.Clear(); uvs.Clear(); indices.Clear();
        for (int i=0; i<marks.Length; i++)
        {
            ref Stroke s = ref marks[i];
            if (s.until <= now) continue;
            Color ink = s.color;
            // Fade the oldest entries early if a full grid is carving ruts at once.
            int reserve = (i-markIndex+marks.Length)%marks.Length;
            ink.a *= Mathf.Clamp01(s.until-now)*Mathf.Clamp01(reserve/80f);
            Quad(s.a,s.b,s.c,s.d,ink,true);
        }
        Vector3 right = view.transform.right, up = view.transform.up;
        bool reduced = MotionSettings.Reduced;
        foreach (var driver in drivers)
            if (driver != null && driver.motor && driver.motor.isActiveAndEnabled)
                Sample(driver, now, reduced);
        for (int i=0; i<motes.Length; i++)
        {
            ref Mote m = ref motes[i];
            float age = now-m.born;
            if (age >= m.life) continue;
            float t = age/m.life;
            Vector3 center = m.origin + m.velocity*age;
            Color color = m.color;
            color.a *= 1-t*t;
            if (m.chip)
            {
                center.y -= 6.5f*age*age;
                Vector3 axis = (right*Mathf.Cos(i+t*5) + up*Mathf.Sin(i+t*5))*m.size;
                Disc(center, axis, Vector3.Cross(view.transform.forward,axis)*.45f,color);
            }
            else
            {
                float size = m.size*(.35f+t);
                Disc(center,right*size,up*size*.78f,color);
            }
        }
        mesh.Clear();
        if (points.Count == 0) return;
        mesh.SetVertices(points); mesh.SetUVs(0,uvs); mesh.SetColors(colors);
        mesh.SetTriangles(indices,0,true);
    }

    private void Sample(Driver d, float now, bool reduced)
    {
        var motor = d.motor;
        var chassis = d.chassis;
        Vector3 position = motor.transform.position;
        if (!chassis || (position-view.transform.position).sqrMagnitude > 90f*90f)
        {
            d.marking = false;
            return;
        }
        float speed = motor.SpeedMetersPerSecond;
        if (!reduced && !motor.IsBoosting && !motor.IsStunned && now >= d.nextPulse)
        {
            float load = Mathf.Clamp01(speed/30f);
            d.nextPulse = now + d.interval*(1f-.6f*load);
            d.side *= -1;
            Vector3 outlet = chassis.TransformPoint(new Vector3(.30f*d.side,-.214f,-1.31f));
            Color steam = Color.Lerp(Color.white,d.heat,.34f);
            steam.a = .30f-load*.09f;
            // Carry some chassis velocity so the puffs stay near the pipes at speed.
            Vector3 inherited = chassis.forward*motor.ForwardSpeedMetersPerSecond;
            Emit(outlet,Vector3.up*.52f+inherited*.77f-chassis.forward*.76f,steam,.23f,d.size);
            if (motor.ThrottleInput > .5f)
                Emit(outlet,inherited-chassis.forward*.9f,d.heat,.062f,.084f);
        }
        Ray ray = new Ray(position+Vector3.up*.45f,Vector3.down);
        int section;
        if (road.Raycast(ray,out var hit,6f))
            section = hit.triangleIndex < firstEnd ? 0 : hit.triangleIndex < secondEnd ? 1 : 2;
        else if (ground && ground.Raycast(ray,out hit,6f)) section = 3;
        else { d.marking = false; return; }
        Surface type = Types[track, section];
        Vector3 n = hit.normal;
        Vector3 f = Vector3.ProjectOnPlane(chassis.forward,n).normalized;
        if (motor.IsFlipping || f.sqrMagnitude < .5f)
            f = Vector3.ProjectOnPlane(motor.transform.forward,n).normalized;
        Vector3 r = Vector3.Cross(n,f);
        float clearance = Mathf.Max(0,position.y-hit.point.y-.41f) + motor.JumpHeight;
        if (motor.IsFlipping)
        {
            KartMotor.FlipPose(motor.FlipAge,out float height,out _);
            clearance += height;
        }
        Vector3 center = hit.point + n*.026f;
        float strength = 1f/(1f+clearance);
        Disc(center,r*1.28f,f*1.73f,new Color(.025f,.03f,.075f,.63f*strength));
        for (int side=-1;side<=1;side+=2)
            Disc(center + r*(side*.75f),r*.32f,f*1.36f,new Color(.025f,.03f,.075f,.48f*strength*strength));

        if (d.impacts && d.impacts.LastImpact > d.lastImpact)
        {
            d.lastImpact = d.impacts.LastImpact;
            if (now-d.lastImpact<.1f)
                for (int j=0;j<(reduced?2:8);j++)
                {
                    float angle = j*2.4f;
                    Vector3 axis = r*Mathf.Cos(angle)+f*Mathf.Sin(angle);
                    Emit(center+axis*.68f,axis*(1f+d.impacts.ImpactForce)+n*.5f,
                        Dust[(int)type],.42f,.31f*d.impacts.ImpactForce);
                }
        }
        if (motor.IsAirborne || motor.IsFlipping || clearance>.11f || speed<3f)
        {
            d.marking = false;
            return;
        }
        bool loose = type == Surface.Sand || type == Surface.Grass || type == Surface.Wet;
        bool skid = motor.IsSliding || motor.IsStunned;
        Vector3 rear = center - .67f*f;
        if (skid || loose)
        {
            // Sample by distance so tread lifetime is independent of display refresh.
            float distance = (rear-d.rear).sqrMagnitude;
            if (d.marking && distance < 9f && distance >= .49f)
                for (int side=-1;side<=1;side+=2)
                    DrawTread(d, rear, r, side, type, skid, now);
            if (!d.marking || distance >= .49f)
            {
                d.rear = rear;
                d.right = r;
            }
            d.marking = true;
            if (now < d.nextDust) return;
            d.nextDust = now + (reduced ? .22f : skid ? .053f : .095f);
            for (int side=-1;side<=1;side+=2)
            {
                Vector3 origin = rear+r*(.75f*side)+n*.08f;
                Vector3 spray = r*(side*(.5f+Noise()))-f*(.8f+Noise());
                Emit(origin,spray+n*.73f,Dust[(int)type],.43f,skid ? .45f : .28f);
                if (!reduced)
                    Emit(origin,spray*1.4f+n*(2.35f+Noise()),Chips[(int)type],.35f,
                        type==Surface.Grass ? .13f : .085f,true);
            }
        }
        else d.marking = false;
    }

    private void DrawTread(Driver d, Vector3 rear, Vector3 right, int side, Surface type, bool skid, float now)
    {
        Vector3 start = d.rear + d.right*(side*.75f), end = rear + right*(side*.75f);
        Color ink = type == Surface.Wet ? new Color(.68f,.94f,1f,.30f) :
            new Color(.09f,.07f,.09f,skid ? .55f : .22f);
        marks[markIndex] = new Stroke
        {
            a = start - d.right*.16f, b = start + d.right*.16f,
            c = end + right*.16f, d = end - right*.16f,
            color = ink, until = now + (skid ? 2.6f : 1.2f)
        };
        markIndex = (markIndex+1)%marks.Length;
    }

    private void Emit(Vector3 origin, Vector3 velocity, Color color, float lifetime, float size, bool chip=false)
    {
        motes[moteIndex] = new Mote { origin=origin,velocity=velocity,color=color,
            life=lifetime,size=size,chip=chip,born=Time.time };
        moteIndex = (moteIndex+1)%motes.Length;
    }

    private void Disc(Vector3 center, Vector3 right, Vector3 up, Color color)
    {
        Quad(center-right-up,center+right-up,center+right+up,center-right+up,color,false);
    }

    private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 color, bool tread)
    {
        int i = points.Count;
        points.Add(a); points.Add(b); points.Add(c); points.Add(d);
        float v = tread ? .52f : .01f;
        uvs.Add(new Vector2(0,v)); uvs.Add(new Vector2(1,v));
        uvs.Add(new Vector2(1,v+.48f)); uvs.Add(new Vector2(0,v+.48f));
        for (int j=0;j<4;j++) colors.Add(color);
        indices.Add(i); indices.Add(i+1); indices.Add(i+2);
        indices.Add(i); indices.Add(i+2); indices.Add(i+3);
    }

    private void OnDestroy()
    {
        if (mesh) Destroy(mesh);
        if (material) Destroy(material);
        if (atlas) Destroy(atlas);
    }
}
