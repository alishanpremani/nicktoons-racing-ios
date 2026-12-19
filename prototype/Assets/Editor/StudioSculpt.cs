using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static partial class RacerVisualFactory
{
    internal static void Flipper(Transform root,int side,Material skin)
    {
        Sweep(root,"Star Arm",skin,new Vector3[]{
            new(side*.224f,.722f,-.354f),new(side*.407f,.641f,-.284f),
            new(side*.548f,.492f,-.149f),new(side*.503f,.356f,-.015f),
            new(side*.325f,.292f,.092f),new(side*.222f,.25f,.121f)},
            new Vector2[]{Vector2.one*.104f,Vector2.one*.18f,Vector2.one*.155f,
                Vector2.one*.122f,Vector2.one*.075f,Vector2.one*.05f},-1f);
        Orb(root,"Star Hand",skin,new(side*.222f,.25f,.121f),Vector3.one*.105f);
    }

    static GameObject Orb(Transform root,string name,Material m,Vector3 pos,Vector3 size,float roll=0) =>
        Part(PrimitiveType.Sphere,name,root,pos,size,Quaternion.Euler(0,0,roll),m);

    static GameObject Sculpt(Transform root,string name,Material m,
        params (float y,float x,float z,float rx,float rz)[] rings)
    {
        var path = new Vector3[rings.Length];
        var radii = new Vector2[rings.Length];
        for(int i=0;i<rings.Length;i++)
        {
            var r=rings[i];
            path[i]=new Vector3(r.x,r.y,r.z);
            radii[i]=new Vector2(r.rx,r.rz);
        }
        return Sweep(root,name,m,path,radii,0);
    }

    static GameObject Stroke(Transform root,string name,Material m,float radius,params Vector3[] points) =>
        Sweep(root,name,m,points,null,radius);

    // Cross sections follow a cubic centreline. Transport the section axis
    // along curves so a bend through vertical never flips the tube.
    static GameObject Sweep(Transform root,string name,Material mat,Vector3[] path,Vector2[] radii,float radius)
    {
        bool loft=radii!=null && radius>=0;
        int sides=loft?32:10, steps=(path.Length-1)*(loft?4:5);
        var key=new Hash128();
        key.Append(path);
        if(radii!=null) key.Append(radii);
        key.Append(radius);
        string file=GeneratedFolder+"/Studio_"+key+".asset";
        Vector3 pivot=(path[0]+path[path.Length-1])*.5f;
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        if(!mesh)
        {
            var vertices=new List<Vector3>();
            var indices=new List<int>();
            Vector3 axis=Vector3.right, last=Vector3.up;
            for(int j=0;j<=steps;j++)
            {
                float u=(float)j*(path.Length-1)/steps;
                int i=Mathf.Min((int)u,path.Length-2);
                float t=u-i;
                Vector3 a=path[Mathf.Max(i-1,0)], b=path[i], c=path[i+1], d=path[Mathf.Min(i+2,path.Length-1)];
                Vector3 p=(c-a)*.5f, q=(2*a-5*b+4*c-d)*.5f, r=(3*(b-c)+d-a)*.5f;
                Vector3 pos=b+t*(p+t*(q+t*r))-pivot;
                var tangent=loft?Vector3.up:(p+t*(2*q+3*t*r)).normalized;
                if(tangent.sqrMagnitude<.1f) tangent=last;
                axis=Quaternion.FromToRotation(last,tangent)*axis;
                last=tangent;
                var forward=Vector3.Cross(axis,tangent);
                Vector2 size=Vector2.one*radius;
                if(radii!=null)
                {
                    Vector2 prev=radii[Mathf.Max(0,i-1)], next=radii[Mathf.Min(i+2,radii.Length-1)];
                    Vector2 left=radii[i], right=radii[i+1];
                    size=left+.5f*t*((right-prev)+t*((2*prev-5*left+4*right-next)+t*(3*(left-right)+next-prev)));
                    size=Vector2.Max(size,Vector2.zero);
                }
                for(int k=0;k<sides;k++)
                {
                    float ang=k*2*Mathf.PI/sides;
                    int h=j*sides+k, next=j*sides+(k+1)%sides;
                    vertices.Add(pos+axis*(size.x*Mathf.Sin(ang))+forward*(size.y*Mathf.Cos(ang)));
                    if(j<steps) indices.AddRange(new[]{h,next,h+sides,next,next+sides,h+sides});
                    if(k>0 && k<sides-1 && (j==0 || j==steps))
                        indices.AddRange(j==0?new[]{0,h+1,h}:new[]{j*sides,h,h+1});
                }
            }
            mesh=new Mesh{name=name};
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            AssetDatabase.CreateAsset(mesh,file);
        }
        return MeshPart(name,root,pivot,Vector3.one,Quaternion.identity,mat,mesh);
    }
}
