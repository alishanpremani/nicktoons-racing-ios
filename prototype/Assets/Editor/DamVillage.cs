using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class PlayableRaceBootstrap
{
    // Static architectural details are batched by material. The source pieces
    // never enter the scene, so there are no decorative collision surfaces.
    private static void BuildMillVillage(Transform root)
    {
        var batches = new Dictionary<Material,List<CombineInstance>>();
        Material Dye(string name,int rgb) => MaterialAsset("Mill "+name,
            new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
        Material oak=Dye("Oak",0x663622), plank=Dye("Cedar",0xb96431),
            pine=Dye("Deep teal",0x174857), copper=Dye("Turquoise",0x308782),
            cream=Dye("Cream",0xffdfa4), light=Dye("Lantern",0xffbf38),
            red=Dye("Cinnabar",0xd7442b), black=Dye("Slate",0x24313b);
        Mesh cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        Mesh cylinder=Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
        Vector3 origin=Center(Angle(0,64));
        Quaternion facing=Quaternion.LookRotation(Tangent(Angle(0,64)));
        float scale=1;
        void Piece(Material m,Vector3 p,Vector3 size,float angle=0,bool disc=false)
        {
            if(!batches.TryGetValue(m,out var batch))
                batches.Add(m,batch=new List<CombineInstance>());
            batch.Add(new CombineInstance{
                mesh=disc?cylinder:cube,
                transform=Matrix4x4.TRS(origin+facing*(scale*p),
                    facing*Quaternion.Euler(0,0,angle)*Quaternion.Euler(disc?90:0,0,0),
                    scale*size)
            });
        }
        void Box(Material m,float x,float y,float z,float w,float h,float d,float roll=0) =>
            Piece(m,new Vector3(x,y,z),new Vector3(w,h,d),roll);
        void Disc(Material m,float x,float y,float z,float diameter,float depth) =>
            Piece(m,new Vector3(x,y,z),new Vector3(diameter,depth*.5f,diameter),0,true);

        // A trestle above the finish straight with alternating checkers and
        // a sunburst at the centre. The underside clears the camera by 4 m.
        float width=RoadHalfWidth+2.6f;
        while(width<22 && (!DamClear(origin+facing*Vector3.right*width,1.3f) ||
                            !DamClear(origin-facing*Vector3.right*width,1.3f))) width+=.5f;
        Box(oak,0,9.55f,0,2*width+2,2.6f,1.24f);
        Box(pine,0,11,0,2*width+3,.42f,2);
        Box(light,0,8.18f,0,2*width+1,.16f,1.42f);
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*width;
            Box(oak,x,6,0,1.24f,13,1.45f);
            Box(black,x,1,0,1.85f,2.5f,1.9f);
            Box(plank,x-s*1.4f,7.25f,0,.68f,4.6f,.82f,-s*47);
            Box(cream,x,13.6f,0,.14f,4.2f,.14f);
            Box(red,x+s*1.52f,14.75f,0,3,1.7f,.13f);
            Box(light,x+s*1.52f,14.25f,0,3,.21f,.15f);
            for(int row=0;row<2;row++)
            for(int col=0;col<28;col++)
                Box((row+col)%2==0?cream:black,(col-13.5f)*1.1f,9+row*1.1f,s*.65f,1.1f,1.1f,.09f);
            Disc(red,0,9.6f,s*.88f,5.2f,.37f);
            Disc(light,0,9.6f,s*1.12f,4.58f,.15f);
            for(int j=0;j<6;j++) Box(oak,0,9.6f,s*1.22f,.18f,4.1f,.1f,j*30);
            Disc(pine,0,9.6f,s*1.33f,1.54f,.21f);
            Disc(cream,0,9.6f,s*1.5f,.72f,.15f);
        }

        var placed=new List<Vector3>();
        foreach(int j in new[]{5,0,1,2,3,4,6,7,8,9})
        {
            int side=j%2==0?1:-1;
            float angle=Angle(856+j/2*27+(side<0?7:0),1000);
            bool mill=j==5;
            scale=mill?1.32f:.78f+.09f*(j%4);
            float radius=8.15f*scale;
            Vector3 outward=side*Normal(angle);
            origin=Center(angle)+outward*(RoadHalfWidth+radius+1);
            facing=Quaternion.LookRotation(-outward);
            if(!DamClear(origin,radius) || placed.Exists(p=>(p-origin).magnitude<radius+5.2f)) continue;
            placed.Add(origin);
            Material plaster=j%3==0?red:j%3==1?cream:plank;
            Material roof=j%3==0?pine:copper;
            float h=mill?9:5.2f+j%3;
            Box(plaster,0,h*.5f-.3f,0,9,h+.6f,7);
            Box(black,0,.45f,0,9.35f,1.1f,7.3f);
            Box(oak,0,h,0,9.55f,.46f,7.6f);
            Box(oak,0,h-2.85f,0,9.34f,.26f,7.4f);
            // Narrowing planks close the gable beneath both slopes.
            for(int k=0;k<10;k++)
                Box(k%2==0?plank:oak,0,h+.21f+k*.335f,0,8.95f-.89f*k,.352f,7);
            Box(black,2.65f,h+2,1.28f,1.05f,4.9f,1.14f);
            Box(red,2.65f,h+4.42f,1.28f,1.33f,.37f,1.41f);
            for(int s=-1;s<=1;s+=2)
            {
                Box(roof,s*2.65f,h+1.49f,0,6.94f,.43f,8.56f,-s*37);
                Box(cream,s*2.65f,h+1.49f,4.29f,6.94f,.25f,.18f,-s*37);
                Box(oak,s*4.4f,h*.5f,3.51f,.42f,h,.38f);
                for(int k=0;k<2;k++)
                {
                    float y=h-1.54f-k*2.71f;
                    Box(oak,s*2.7f,y,3.61f,2.31f,1.98f,.23f);
                    Box(light,s*2.7f,y,3.76f,1.85f,1.48f,.13f);
                    Box(oak,s*2.7f,y,3.86f,.12f,1.54f,.09f);
                    Box(oak,s*2.7f,y,3.86f,1.9f,.11f,.09f);
                    Box(cream,s*2.7f,y-.95f,3.82f,2.55f,.2f,.52f);
                }
            }
            Disc(cream,0,h+1.32f,3.58f,1.65f,.2f);
            Disc(black,0,h+1.32f,3.75f,1.26f,.19f);
            Box(oak,0,1.65f,3.62f,2.18f,3.4f,.24f);
            if(!mill) continue;
            var spin=new GameObject("Mill axle").transform;
            spin.SetParent(root,false);
            spin.SetPositionAndRotation(origin+facing*(new Vector3(0,4.68f,5.11f)*scale),facing);
            spin.localScale=Vector3.one*scale;
            spin.gameObject.AddComponent<MillWheel>();
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Art/Mill/Wheel.fbx");
            var wheel=Object.Instantiate(source,spin,false);
            var renderer=wheel.GetComponentInChildren<MeshRenderer>();
            var slots=renderer.sharedMaterials;
            var brass=Dye("Brass",0xf3a533);
            brass.SetFloat("_Metallic",.52f);
            brass.SetFloat("_Glossiness",.56f);
            for(int i=0;i<slots.Length;i++)
                slots[i]=slots[i].name switch
                {
                    "Cypress"=>plank, "Heartwood"=>oak, "Hoop"=>black, "Brass"=>brass,
                    _=>throw new System.InvalidOperationException("Unknown mill material "+slots[i].name)
                };
            renderer.sharedMaterials=slots;
        }
        var cedar=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game/Art/Mill/Cedar.png");
        var shingles=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game/Art/Mill/Shingles.png");
        foreach(var pair in batches)
        {
            string file=GeneratedFolder+"/"+pair.Key.name.Replace(' ','_')+"_Village.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
            bool fresh=!mesh;
            if(fresh) mesh=new Mesh{name=pair.Key.name+" Village"};
            else mesh.Clear();
            mesh.CombineMeshes(pair.Value.ToArray(),true,true);
            bool roof=pair.Key==pine || pair.Key==copper;
            if(roof || pair.Key==plank || pair.Key==red || pair.Key==oak || pair.Key==cream)
            {
                // Unity's cube uses an atlas. Project each combined face in
                // metres so shingles and courses stay the same size on all huts.
                var pos=mesh.vertices;
                var normals=mesh.normals;
                var uv=new Vector2[pos.Length];
                for(int v=0;v<pos.Length;v++)
                {
                    var across=Vector3.Cross(Vector3.up,normals[v]);
                    if(across.sqrMagnitude<.001f) across=Vector3.right;
                    across.Normalize();
                    var up=Vector3.Cross(normals[v],across);
                    uv[v]=new Vector2(Vector3.Dot(pos[v],across),Vector3.Dot(pos[v],up))/(roof?4.6f:3.8f);
                }
                mesh.uv=uv;
                pair.Key.mainTexture=roof?shingles:cedar;
                pair.Key.SetFloat("_Glossiness",roof ? .24f : .13f);
                EditorUtility.SetDirty(pair.Key);
            }
            if(fresh) AssetDatabase.CreateAsset(mesh,file);
            else EditorUtility.SetDirty(mesh);
            var group=new GameObject(mesh.name);
            group.transform.SetParent(root,false);
            group.AddComponent<MeshFilter>().sharedMesh=mesh;
            group.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
    }
}
