using UnityEngine;

public static partial class RacerVisualFactory
{
    private static void StudioKids(Transform root, int id)
    {
        bool baby = id == 2, doll = id == 3, football = id == 6, bow = id == 7, scout = id == 8;
        Material Dye(string name, float r, float g, float b) =>
            Mat("Studio " + name, new Color(r,g,b));
        var skin = scout ? Dye("Apricot",.94f,.64f,.41f) : Dye("Peach",1f,.755f,.55f);
        var blush = Dye("Ear",.94f,.48f,.35f);
        var ink = Dye("Ink",.085f,.053f,.073f);
        var white = Dye("Ivory",1,.985f,.96f);
        var gold = Dye("Honey",1,.78f,.095f);
        var scarlet = Dye("Carmine",.87f,.13f,.18f);
        var rose = Dye("Rose",1,.22f,.49f);
        var lilac = Dye("Violet",.56f,.23f,.79f);
        var teal = Dye("Spruce",.05f,.53f,.47f);
        var sky = Dye("Sky",.14f,.69f,.99f);
        var hair = scout ? Dye("Auburn",.84f,.21f,.055f) : gold;
        var shirt = baby ? sky : doll ? lilac : football ? teal : bow ? rose : gold;
        var trim = football ? scarlet : doll ? Dye("Tangerine",1,.44f,.07f) : white;
        string key = "Junior" + id + "_";
        void O(string n, Material m,float x,float y,float z,float w,float h,float d,float roll=0) =>
            Orb(root,n,m,new Vector3(x,y,z),new Vector3(w,h,d),roll);
        void Line(string n, Material m, float r, params Vector3[] p) =>
            Stroke(root,key+n,m,r,p);
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        O("Seat hem",trim,0,.15f,-.35f,.62f,.25f,.46f);
        Sculpt(root,key+"Jersey",shirt,(.145f,0,-.35f,.29f,.21f),
            (.19f,0,-.35f,.32f,.24f),(.32f,0,-.35f,.29f,.218f),
            (.425f,0,-.35f,.31f,.195f),(.49f,0,-.35f,.155f,.14f));
        O("Collar",trim,0,.466f,-.35f,.42f,.104f,.356f);
        O("Neck",skin,0,.51f,-.35f,.234f,.222f,.207f);

        float w = football ? .579f : baby ? .419f : scout ? .326f : .367f;
        float h = football ? .28f : baby ? .353f : .334f;
        float mid = baby ? .756f : .794f;
        // Push the lower face forward for cheeks, taper the jaw into the neck.
        Sculpt(root,key+"Portrait",skin,
            (mid-h,0,-.301f,w*.23f,.08f),
            (mid-.86f*h,0,-.305f,w*.58f,.187f),
            (mid-.57f*h,0,-.313f,w*.845f,.273f),
            (mid-.31f*h,0,-.327f,w*.961f,.303f),
            (mid,0,-.343f,w,.311f),
            (mid+.37f*h,0,-.35f,w*.955f,.305f),
            (mid+.68f*h,0,-.358f,w*.792f,.247f),
            (mid+.915f*h,0,-.36f,w*.49f,.153f),
            (mid+h,0,-.36f,.015f,.015f));
        if (!baby)
        {
            O("Nape",hair,0,.895f,-.514f,2*w+.012f,.538f,.415f);
            O("Crown",hair,0,1.061f,-.389f,w*2.13f,.249f,.615f);
        }
        if (football)
        {
            var denim = Dye("Denim",.08f,.27f,.74f);
            O("Cap",denim,0,1.186f,-.363f,.272f,.127f,.277f);
            O("Visor",denim,.072f,1.155f,-.254f,.294f,.036f,.25f);
            O("Cap button",sky,0,1.247f,-.36f,.047f,.031f,.042f);
        }
        if (bow) O("Bow knot",rose,0,1.187f,-.353f,.16f,.17f,.204f);
        if (baby)
            for(int i=-1;i<=1;i++)
                Line("Small Hair Wisp"+i,ink,.011f,V(i*.064f,1.087f,-.34f),
                    V(i*.084f+.012f,1.15f,-.31f),V(i*.119f+.045f,1.174f,-.32f));
        float e = football ? .128f : baby ? .153f : scout ? .134f : .12f;
        float eye = mid+.016f;
        for (int s=-1;s<=1;s+=2)
        {
            O("Ear",skin,s*w,mid-.054f,-.355f,.169f,.19f,.135f);
            O("Inner ear",blush,s*(w+.027f),mid-.054f,-.3f,.086f,.111f,.035f);
            O("Sclera",white,s*e,eye,-.042f,.211f,football?.254f:.217f,.131f);
            O("Pupil",ink,s*(e-.026f),eye,.021f,.081f,.109f,.036f);
            O("Catchlight",white,s*(e-.026f)-.012f,eye+.022f,.038f,.024f,.026f,.011f);
            if (!football && !baby)
                O("Fringe",hair,s*.232f,1.041f,-.136f,.18f,.249f,.163f,s*32);
            if (scout)
            {
                Vector3[] rim = new Vector3[25];
                for (int i=0;i<=24;i++)
                {
                    float a=i*Mathf.PI/12;
                    rim[i]=V(s*e+.132f*Mathf.Cos(a),eye+.132f*Mathf.Sin(a),.055f);
                }
                Line("Rim"+s,ink,.012f,rim);
                Line("Temple"+s,ink,.012f,V(s*.266f,eye,.055f),V(s*.335f,eye,-.16f),V(s*.35f,eye,-.356f));
                for(int j=0;j<3;j++)
                    O("Freckle",scarlet,s*(.108f+.03f*j),.641f+.016f*(j%2),-.049f-j*.017f,.02f,.019f,.021f);
            }
            else
                Line("Brow"+s,ink,bow?.024f:.012f,
                    V(s*(bow?0:e-.073f),eye+(bow?.102f:.13f),-.009f),
                    V(s*e,eye+(bow?.141f:.158f),-.045f),
                    V(s*(e+.08f),eye+(bow?.164f:.138f),-.088f));
            if (football)
            {
                for(int j=0;j<3;j++)
                {
                    float x=.38f+j*.097f;
                    float y=.927f+j*.023f;
                    Sculpt(root,key+"Hair Wing"+s+"_"+j,gold,
                        (y,s*(x-.083f),-.41f,.058f,.067f),
                        (y+.113f,s*x,-.398f,.14f,.183f),
                        (y+.196f,s*(x+.078f),-.39f,.102f,.127f),
                        (y+.303f,s*(x+.18f),-.36f,.006f,.007f));
                }
            }
            if (doll || bow || scout)
            {
                float length=bow?.744f:scout?.502f:.632f;
                float width=scout?.08f:.132f;
                float bottom=bow?.783f:scout?.884f:.93f;
                Sculpt(root,key+"Pigtail"+s,hair,
                    (bottom,s*length,-.451f,.008f,.008f),
                    (bottom+.062f,s*(length-.039f),-.44f,width*.65f,.062f),
                    (1.058f,s*(length-.082f),-.426f,width,.127f),
                    (1.123f,s*.424f,-.414f,width,.113f),
                    (1.178f,s*.382f,-.406f,.079f,.073f),
                    (1.208f,s*.384f,-.40f,.014f,.01f));
                O("Hair ribbon",doll?lilac:scarlet,s*.341f,1.104f,-.413f,.127f,.182f,.245f,s*27);
                if (bow) O("Ribbon loop",rose,s*.154f,1.237f,-.374f,.288f,.232f,.175f,s*29);
                if (scout)
                    for(int i=0;i<4;i++)
                        O("Braid",hair,s*(.46f+i*.023f),.926f-i*.067f,-.426f,.136f-.015f*i,.128f,.126f,s*(i%2==0?35:-35));
            }
            O("Sleeve",bow||doll?trim:shirt,s*.285f,.378f,-.265f,.19f,.194f,.26f,s*-23f);
            Line("Arm"+s,football?shirt:skin,.054f,V(s*.31f,.391f,-.225f),
                V(s*.368f,.277f,-.078f),V(s*.24f,.3f,.15f));
            O("Hand",skin,s*.24f,.30f,.15f,.153f,.126f,.137f);
            O("Hand thumb",skin,s*.2f,.34f,.145f,.072f,.079f,.074f);
        }
        O("Nose",skin,0,eye-.095f,.009f,football?.166f:.104f,baby?.084f:.113f,scout||bow?.226f:.14f);
        float lip = mid-.158f;
        Line("Smile",ink,.012f,V(-.121f,lip+.029f,-.048f),
            V(-.058f,lip+.002f,-.032f),V(0,lip,-.03f),
            V(.061f,lip+.008f,-.031f),V(.121f,lip+(bow?.011f:.039f),-.047f));
        if(baby || doll)
            O("Tooth",white,0,lip-.013f,-.025f,.049f,.046f,.022f);
    }
}
