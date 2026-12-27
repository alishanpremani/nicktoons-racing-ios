using System.Collections.Generic;
using UnityEngine;

// A pose belongs to a visual root, never to a physics body. Bind only after
// the roster is locked. The separate garage copy animates independently.
internal sealed class DriverFace
{
    enum Feature { White, Iris, Brow, Smile, Glint }
    struct Part
    {
        public Transform node;
        public Feature feature;
        public Vector3 position, scale;
        public Quaternion rotation;
        public float center, width;
    }

    readonly List<Part> parts = new List<Part>(10);
    readonly float phase;
    readonly MeshRenderer combined;
    readonly Material[] original, lids;
    static readonly int Open = Shader.PropertyToID("_Open");
    float lastOpen = -1f;

    public DriverFace(Transform driver, int id)
    {
        if (!driver) return;
        phase = Mathf.Repeat(id*.73f, 3.1f);
        if (id == 0 || id == 1)
        {
            // The two joined models have no eyelid transforms. Animate
            // their eye material slots with a local vertex displacement.
            var shader = Resources.Load<Shader>("FaceLids");
            if (!shader || !shader.isSupported) return;
            foreach (var renderer in driver.GetComponentsInChildren<MeshRenderer>(true))
            {
                var materials = renderer.sharedMaterials;
                if (materials.Length < 8) continue;
                var toDriver = driver.worldToLocalMatrix * renderer.localToWorldMatrix;
                Vector4 plane = toDriver.GetRow(1);
                plane.w -= id == 0 ? .856f : .96f;
                var up = toDriver.inverse.MultiplyVector(Vector3.up);
                combined = renderer;
                original = (Material[])materials.Clone();
                lids = new Material[materials.Length];
                for (int i=0; i<materials.Length; i++)
                {
                    var source = materials[i];
                    if (!source || source.name is not ("Racer_White" or "Racer_Black" or "Reef_Iris")) continue;
                    var lid = new Material(shader) { color = source.color };
                    if (source.HasProperty("_Glossiness")) lid.SetFloat("_Glossiness", source.GetFloat("_Glossiness"));
                    lid.SetVector("_EyePlane",plane);
                    lid.SetVector("_Up",up);
                    materials[i] = lids[i] = lid;
                }
                combined.sharedMaterials = materials;
                break;
            }
            return;
        }

        var nodes = driver.GetComponentsInChildren<Transform>(true);
        foreach (var node in nodes)
        {
            string name = node.name;
            Feature feature;
            if (name is "Eye" or "Sclera") feature = Feature.White;
            else if (name is "Gaze" or "Pupil" or "Catchlight" or "Reflection" or "Spark") feature = Feature.Iris;
            else if (name == "Brow" || name.Contains("_Brow")) feature = Feature.Brow;
            else if (name == "Horizon") feature = Feature.Glint;
            else if (name.EndsWith("Smile") || name is "Grin" or "Darwin smile") feature = Feature.Smile;
            else continue;
            var p = new Part { node = node, position = node.localPosition, scale = node.localScale, rotation = node.localRotation,
                feature = feature, center = node.localPosition.y };
            if (feature == Feature.Iris)
            {
                // Each paired head owns a local frame. Keep pupils and their
                // highlights locked to the same blink axis under head turns.
                foreach (var eye in nodes)
                    if (eye.parent == node.parent && (eye.name is "Eye" or "Sclera") &&
                        eye.localPosition.x * node.localPosition.x > 0f)
                    {
                        p.center = eye.localPosition.y;
                        p.width = eye.localScale.x;
                        break;
                    }
            }
            parts.Add(p);
        }
    }

    public void Pose(float clock, float steer, float focus, float impact, float delight, float slump)
    {
        // Two asymmetrically timed blinks. Lid closes faster than it opens.
        float t = Mathf.Repeat(clock + phase, 7.43f + .21f * phase);
        float age = t < 4f ? t-1.55f : t-5.81f;
        float blink = age < 0f ? 0f : Mathf.SmoothStep(0f,1f,age/.055f)
            * (1f-Mathf.SmoothStep(0f,1f,(age-.088f)/.105f));
        float emotion = Mathf.Clamp(delight - slump,-1f,1f);
        float idle = Mathf.Sin(clock*1.73f+phase);
        float squint = Mathf.Max(blink, Mathf.Max(.87f*impact,
            Mathf.Clamp01(.2f*focus + .34f*slump + .08f*delight)));
        float open = Mathf.Lerp(1f,.052f,squint);
        if (lids != null && Mathf.Abs(lastOpen-open) > .001f)
        {
            foreach (var lid in lids) if (lid) lid.SetFloat(Open,open);
            lastOpen = open;
        }
        foreach (var p in parts)
        {
            if (!p.node) continue;
            var pos = p.position;
            var scale = p.scale;
            switch (p.feature)
            {
                case Feature.White:
                    // Level tilted whites as they shut so their lids stay on the
                    // horizontal axis used by the independently rigged pupils.
                    p.node.localRotation = Quaternion.Slerp(Quaternion.identity,p.rotation,open);
                    scale.y *= open;
                    break;
                case Feature.Iris:
                    scale.y *= open;
                    pos.y = p.center + (pos.y-p.center)*open;
                    pos.x += p.width * (.085f*steer + .018f*idle) * open;
                    break;
                case Feature.Brow:
                    pos.y += .021f*emotion - .018f*focus - .019f*squint;
                    break;
                case Feature.Smile:
                    scale.x *= 1f + .10f*emotion - .09f*impact;
                    scale.y *= 1f + .20f*emotion - .12f*impact;
                    break;
                case Feature.Glint:
                    pos.y += .013f*idle + .009f*emotion;
                    scale.x *= 1f - .17f*squint;
                    break;
            }
            p.node.localScale = scale;
            p.node.localPosition = pos;
        }
    }

    public void Dispose()
    {
        if (combined) combined.sharedMaterials = original;
        if (lids != null) foreach (var lid in lids) if (lid) Object.Destroy(lid);
        foreach (var p in parts)
        {
            if (!p.node) continue;
            p.node.localScale = p.scale;
            p.node.localRotation = p.rotation;
            p.node.localPosition = p.position;
        }
    }
}
