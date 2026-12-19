using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// The skin and fabric follow the same oval sections. The smile, tongue,
// waist piping and flower print follow those surfaces even in side view.
internal static class PatrickDriver
{
    public static void Build(Transform root, params Material[] palette)
    {
        const string path = "Assets/Game/Generated/PatrickSeated_v2.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!mesh)
        {
            mesh = Sculpt();
            AssetDatabase.CreateAsset(mesh, path);
        }
        GameObject figure = new GameObject("Patrick Seated Star");
        figure.transform.SetParent(root, false);
        figure.AddComponent<MeshFilter>().sharedMesh = mesh;
        figure.AddComponent<MeshRenderer>().sharedMaterials = palette;
    }

    private static Mesh Sculpt()
    {
        var points = new List<Vector3>();
        var faces = new List<int>[8];
        for (int i = 0; i < faces.Length; i++) faces[i] = new List<int>();

        // Weld closed angular seams. U runs around the figure, V upwards.
        void Patch(int material, int cols, int rows, Func<float,float,Vector3> sample, bool closed = false)
        {
            int start = points.Count;
            int stride = closed ? cols : cols + 1;
            for (int j = 0; j <= rows; j++)
            for (int i = 0; i < stride; i++)
            {
                points.Add(sample((float)i / cols, (float)j / rows));
                if (j == rows || i >= cols) continue;
                int a = start + j * stride + i;
                int b = start + j * stride + (i + 1) % stride;
                faces[material].AddRange(new[] { a,b,a+stride, b,b+stride,a+stride });
            }
        }

        Vector3 Skin(float angle, float y, float offset = 0f)
        {
            float t = Mathf.Clamp01((y - .46f) / 1.1f);
            float radius = (.49f - .39f * Mathf.Pow(t, 1.3f)) *
                Mathf.Sqrt(1f - Mathf.Pow(t, 16f));
            return new Vector3((radius + offset) * Mathf.Sin(angle) - .082f * t*t*t,
                y, -.34f - .095f*t*t + (.8f*radius + offset)*Mathf.Cos(angle));
        }
        const float tau = 2f * Mathf.PI;
        Patch(0, 48, 40, (u,v) => Skin(tau*u, .44f + 1.12f * Mathf.Sin(v*Mathf.PI*.5f)), true);
        Vector3 Fabric(float angle, float y, float offset)
        {
            float r = Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((y - .43f) / .335f, 2f)));
            return new Vector3((.526f*r + offset)*Mathf.Sin(angle), y,
                -.34f + (.424f*r + offset)*Mathf.Cos(angle));
        }
        Patch(1, 48, 20, (u,v) => Fabric(tau*u, .095f + .425f*v, 0f), true);
        Patch(2, 48, 10, (u,v) => Fabric(tau*u, .508f - .022f*Mathf.Cos(tau*v),
            .017f*Mathf.Sin(tau*v)), true);
        for (int i = 0; i < 7; i++)
        {
            float center = .4f + tau*i/7f;
            Patch(3, 48, 6, (u,v) => {
                float angle = tau*u;
                float r = (1f-v) * (.83f + .24f*Mathf.Cos(5f*angle + center));
                return Fabric(center + .27f*r*Mathf.Cos(angle),
                    .372f + .103f*r*Mathf.Sin(angle), .004f);
            }, true);
        }

        void Oval(int material, Vector3 center, Vector3 radius, float tilt = 0f)
        {
            Quaternion rotation = Quaternion.Euler(0f,0f,tilt);
            Patch(material, 20, 12, (u,v) => {
                float angle = Mathf.PI * (v - .5f);
                float r = Mathf.Cos(angle);
                return center + rotation * Vector3.Scale(radius, new Vector3(
                    Mathf.Sin(tau*u)*r, Mathf.Sin(angle), Mathf.Cos(tau*u)*r));
            }, true);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            // Taper the star points forward and inward to meet the wheel.
            Patch(0, 24, 26, (u,v) => {
                float t = 1f-v;
                Vector3 center = new Vector3(side*(.245f + .32f*Mathf.Sin(Mathf.PI*t) - .065f*t),
                    .72f - .54f*t, -.35f + .52f*t);
                Vector3 up = new Vector3(side*(.065f - .32f*Mathf.PI*Mathf.Cos(Mathf.PI*t)),.54f,-.52f).normalized;
                Vector3 right = Vector3.Cross(up, Vector3.forward).normalized;
                Vector3 front = Vector3.Cross(right, up);
                float r = Mathf.Sqrt(Mathf.Clamp01(t * 10f)) * (.214f - .148f*t) * Mathf.Sqrt(1f-Mathf.Pow(t,16f));
                return center + r*(right*Mathf.Sin(tau*u) + front*Mathf.Cos(tau*u));
            }, true);
            Oval(4, new Vector3(side*.114f,.96f,-.077f), new Vector3(.119f,.155f,.091f));
            Oval(5, new Vector3(side*.086f,.951f,.007f), new Vector3(.043f,.056f,.02f));
            Oval(4, new Vector3(side*.086f-.012f,.974f,.025f), Vector3.one*.012f);
            Oval(5, Skin(side*.42f,1.168f,.012f), new Vector3(.088f,.022f,.028f), -side*19f);
        }
        Patch(6, 32, 10, (u,v) => {
            float x = 2f*u-1f;
            return Skin(x*.53f, .74f + .046f*x*x - (1f-v)*.151f*(1f-x*x), .005f);
        });
        Patch(7, 24, 5, (u,v) => {
            float x = 2f*u-1f;
            return Skin(x*.27f, .598f + .05f*x*x + v*.048f*(1f-x*x), .009f);
        });
        Mesh result = new Mesh { name = "Patrick Seated Star", subMeshCount = faces.Length };
        result.SetVertices(points);
        for (int i = 0; i < faces.Length; i++) result.SetTriangles(faces[i], i);
        result.RecalculateNormals();
        result.RecalculateBounds();
        return result;
    }
}
