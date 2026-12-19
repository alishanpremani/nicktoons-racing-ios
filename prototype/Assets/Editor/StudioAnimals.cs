using UnityEngine;

public static partial class RacerVisualFactory
{
    // Each two-headed driver has a separate pivot per face, so the eyes,
    // ear inserts, whiskers and teeth all move with the animated head.
    private static void StudioAnimals(Transform root, int id)
    {
        Material Tint(string name, int rgb) => Mat("Studio " + name, new Color32(
            (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
        var ink = Tint("Espresso",0x23182A);
        var ivory = Tint("Porcelain",0xFFFBEF);
        var tan = Tint("Biscuit",0xFFC080);
        var rose = Tint("Salmon",0xF17777);
        var cocoa = Tint("Chestnut",0x804026);
        var gold = Tint("Apricot",0xFC9427);
        var plum = Tint("Orchid",0xAF4ABE);
        var butter = Tint("Marigold",0xFFD643);
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        Transform Pivot(Transform parent,string name,Vector3 p)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition=p;
            return t;
        }
        void Eye(Transform head,float x,float y,float z,float size,Material shell,float tilt=0)
        {
            Vector3 p=V(x,y,z);
            Orb(head,"Eye",shell,p,V(size,1.23f*size,.65f*size),tilt);
            p+=V(-.068f*Mathf.Sign(x),.015f,.30f)*size;
            Orb(head,"Gaze",ink,p,V(.47f,.66f,.22f)*size);
            Orb(head,"Reflection",ivory,p+V(-.07f,.135f,.108f)*size,Vector3.one*size*.145f);
        }

        if (id==4)
        {
            var vest=Tint("Denim",0x296AB5);
            Sculpt(root,"Darwin tailored vest",vest,
                (.06f,0,-.35f,.205f,.17f),(.18f,0,-.35f,.313f,.255f),
                (.373f,0,-.35f,.33f,.237f),(.51f,0,-.35f,.185f,.15f));
            Sculpt(root,"Darwin crown",cocoa,
                (.438f,0,-.33f,.093f,.13f),(.588f,0,-.33f,.306f,.28f),
                (.82f,0,-.36f,.363f,.323f),(1.01f,0,-.375f,.311f,.263f),
                (1.124f,0,-.38f,.128f,.145f),(1.14f,0,-.38f,.002f,.002f));
            for(int s=-1;s<=1;s+=2)
            {
                Orb(root,"Round ear",cocoa,V(s*.37f,.786f,-.353f),V(.32f,.362f,.18f));
                Orb(root,"Ear lining",tan,V(s*.395f,.79f,-.3f),V(.223f,.265f,.124f));
                Orb(root,"Ear fold",rose,V(s*.39f,.79f,-.246f),V(.133f,.16f,.044f));
                Orb(root,"Facial mask",tan,V(s*.111f,.835f,-.102f),V(.292f,.398f,.181f),-s*15);
                Eye(root,s*.106f,.85f,-.03f,.17f,ivory);
                Orb(root,"Brow",ink,V(s*.128f,.978f,-.053f),V(.145f,.034f,.052f),s*14);
                Orb(root,"Nostril",ink,V(s*.048f,.701f,.135f),V(.041f,.026f,.021f),s*20);
                Orb(root,"Collar",ivory,V(s*.139f,.447f,-.186f),V(.264f,.117f,.12f),s*24);
            }
            Orb(root,"Muzzle",tan,V(0,.631f,-.018f),V(.507f,.283f,.349f));
            Stroke(root,"Darwin smile",ink,.009f,V(-.174f,.61f,.11f),V(-.09f,.572f,.129f),
                V(.04f,.57f,.14f),V(.158f,.601f,.118f));
            for(int i=-1;i<=1;i++)
                Sculpt(root,"Darwin cowlick "+i,cocoa,(1.046f,.116f*i,-.36f,.095f,.11f),
                    (1.143f,.116f*i+.045f,-.35f,.072f,.074f),
                    (1.226f-.033f*Mathf.Abs(i),.116f*i+.12f,-.371f,.003f,.003f));
        }
        else if(id==10)
        {
            var lilac=Tint("Lilac",0xDA7FDE);
            var grape=Tint("Mulberry",0x69307B);
            Sculpt(root,"Ickis pear",plum,
                (.064f,0,-.36f,.12f,.128f),(.25f,0,-.36f,.305f,.24f),
                (.468f,0,-.35f,.24f,.189f),(.59f,0,-.35f,.316f,.254f),
                (.78f,0,-.34f,.357f,.276f),(.94f,0,-.345f,.255f,.202f),
                (1.005f,0,-.345f,.003f,.003f));
            Orb(root,"Belly",lilac,V(0,.299f,-.157f),V(.362f,.343f,.102f));
            Orb(root,"Grin",ink,V(0,.588f,-.114f),V(.44f,.204f,.101f));
            Orb(root,"Tongue",rose,V(0,.544f,-.077f),V(.233f,.076f,.037f));
            for(int s=-1;s<=1;s+=2)
            {
                var ear=Pivot(root,"Ickis Huge Pointed Ear",V(s*.192f,.848f,-.37f));
                Sculpt(ear,"Ickis pinna "+s,plum,(-.09f,0,0,.073f,.08f),(.054f,.097f*s,0,.168f,.125f),
                    (.254f,.218f*s,-.01f,.174f,.099f),(.428f,.343f*s,-.051f,.118f,.061f),
                    (.623f,.486f*s,-.124f,.002f,.002f));
                Sculpt(ear,"Ickis lining "+s,grape,(.031f,.09f*s,.116f,.014f,.013f),
                    (.229f,.224f*s,.081f,.105f,.033f),(.408f,.344f*s,.013f,.065f,.015f),
                    (.544f,.428f*s,-.063f,.002f,.002f));
                Eye(root,.14f*s,.79f,-.091f,.241f,butter,-s*17);
                Orb(root,"Brow",grape,V(s*.166f,.934f,-.143f),V(.263f,.066f,.099f),s*22);
                Sculpt(root,"Ickis fang "+s,ivory,(.526f,.128f*s,-.045f,.002f,.002f),
                    (.602f,.116f*s,-.055f,.035f,.024f),(.644f,.116f*s,-.077f,.044f,.031f));
            }
        }
        else
        {
            bool pair=id==5;
            for(int s=-1;s<=1;s+=2)
            {
                bool left=s<0;
                Material fur=left?gold:pair?butter:cocoa;
                float x=.274f*s;
                float y=left ? .784f:.725f;
                Sculpt(root,"Joined shoulders "+id+" "+s,fur,
                    (.09f,x*.62f,-.35f,.161f,.18f),(.251f,x*.81f,-.35f,.265f,.279f),
                    (.424f,x,-.35f,.218f,.221f),(.673f,x,-.35f,.153f,.16f));
                Transform head=Pivot(root,pair?(left?"Cat Head":"Dog Head"):"Beaver Head",V(x,y,-.35f));
                Sculpt(head,"Portrait "+id+" "+s,fur,
                    (-.268f,0,.033f,.009f,.009f),(-.201f,0,.027f,.193f,.207f),
                    (-.061f,0,0,.267f,.254f),(.147f,0,0,.226f,.208f),
                    (.241f,0,0,.161f,.141f),(.283f,0,0,.003f,.003f));
                for(int k=-1;k<=1;k+=2)
                {
                    Eye(head,k*.084f,.061f,.205f,.155f,ivory,!pair?k*13:0);
                    if(pair && left)
                    {
                        var ear=Pivot(head,"Cat Ear",V(.144f*k,.168f,0));
                        Sculpt(ear,"Cat point "+k,fur,(-.066f,0,0,.098f,.113f),
                            (.068f,.027f*k,0,.098f,.09f),(.289f,.112f*k,-.039f,.004f,.004f));
                        Orb(ear,"Lining",rose,V(.05f*k,.096f,.067f),V(.092f,.205f,.046f),-k*22);
                        for(int j=0;j<2;j++)
                            Stroke(head,"Whisker "+k+" "+j,ink,.005f,V(k*.151f,-.079f-.034f*j,.258f),
                               V(k*.214f,-.069f-.05f*j,.263f),V(k*.287f,-.045f-.088f*j,.265f));
                    }
                    else if(pair)
                    {
                        Orb(head,"Velvet ear",cocoa,V(k*.225f,.094f,-.097f),V(.132f,.399f,.178f),k*16);
                        Orb(head,"Spot",gold,V(k*.109f,.018f,-.213f),V(.13f,.148f,.063f));
                    }
                    else
                    {
                        var ear=Pivot(head,"Beaver Ear",V(.165f*k,.19f,-.045f));
                        Orb(ear,"Rim",fur,Vector3.zero,V(.148f,.192f,.103f),-k*24);
                        Orb(ear,"Fold",tan,V(0,0,.046f),V(.082f,.124f,.036f),-k*24);
                        Orb(head,"Brow",ink,V(k*.093f,.157f,.198f),V(.185f,.04f,.041f),k*(left?9:23));
                        MeshPart("Incisor",head,V(k*.04f,-.212f,.307f),V(.076f,.144f,.047f),
                            Quaternion.Euler(0,0,k*3),ivory,RoundedKartMesh());
                    }
                    Orb(head,"Cheek",tan,V(k*.088f,-.106f,.241f),V(.213f,.159f,.185f));
                }
                Orb(head,"Nose",pair&&left?rose:ink,V(0,-.035f,.321f),V(.155f,.108f,.092f));
                if(pair)
                {
                    Orb(head,"Smile",ink,V(0,-.181f,.23f),V(.222f,.103f,.096f));
                    if(!left) Orb(head,"Tongue",rose,V(.036f,-.236f,.265f),V(.107f,.143f,.055f),18);
                }
                else
                {
                    for(int j=-1;j<=1;j++)
                        Sculpt(head,"Tuft "+s+" "+j,fur,(.192f,j*.07f,0,.088f,.096f),
                            (.282f,j*.083f,0,.072f,.079f),(.385f-.05f*Mathf.Abs(j),j*.121f+s*.06f,-.048f,.002f,.002f));
                    var tail=Pivot(root,"Broad Beaver Tail",V(x,.18f,-.59f));
                    tail.localRotation=Quaternion.Euler(-47,0,-s*16);
                    Orb(tail,"Paddle",cocoa,V(0,.24f,0),V(.343f,.631f,.115f));
                    for(int j=-1;j<=1;j++)
                        Orb(tail,"Ridge",ink,V(0,.25f+.103f*j,-.047f),V(.178f,.015f,.023f),s*15);
                }
            }
        }

        for(int s=-1;s<=1;s+=2)
        {
            Material fur=id==4?cocoa:id==10?plum:s<0?gold:id==5?butter:cocoa;
            var limb=Pivot(root,"Driver Arm",V(s*(id==4||id==10 ? .205f:.347f),.397f,-.319f));
            var grip=V(s*.24f,.301f,.148f)-limb.localPosition;
            Stroke(limb,"Reach "+id+" "+s,fur,id==10 ? .049f:.071f,Vector3.zero,
                V(.093f*s,-.048f,.139f),V(.094f*s,-.108f,.253f),grip);
            Orb(limb,"Grip",id==4?tan:fur,grip,V(.147f,.134f,.142f));
        }
    }
}
