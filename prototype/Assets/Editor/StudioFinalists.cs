using UnityEngine;

public static partial class RacerVisualFactory
{
    static void StudioFinalist(Transform root,int id,Material white,Material black,Material blue)
    {
        bool cat=id==11;
        var suit=cat?Mat("Racer Stimpy Red",new Color(.83f,.125f,.085f)):black;
        var trim=cat?white:blue;
        Sculpt(root,"Fitted torso",suit,
            (.06f,0,-.36f,.22f,.2f),(.2f,0,-.36f,.38f,.32f),
            (.42f,0,-.34f,.35f,.27f),(.53f,0,-.34f,.22f,.2f));
        if(cat)
        {
            Sculpt(root,"Pear head",suit,(.36f,0,-.34f,.20f,.21f),
                (.57f,0,-.31f,.47f,.33f),(.78f,0,-.32f,.435f,.335f),
                (1.02f,0,-.36f,.36f,.28f),(1.14f,0,-.38f,.22f,.195f),
                (1.19f,0,-.385f,.01f,.01f));
            Orb(root,"Bib",white,new(0,.338f,-.12f),new(.48f,.39f,.25f));
            Orb(root,"Grin",black,new(0,.55f,.029f),new(.535f,.29f,.152f));
            Orb(root,"Tongue",Mat("Coral tongue",new Color(1,.34f,.35f)),new(0,.47f,.09f),new(.24f,.092f,.038f));
            for(int s=-1;s<=1;s+=2)
            {
                Sculpt(root,"Cat Ear",suit,(.98f,s*.228f,-.395f,.135f,.1f),
                    (1.128f,s*.27f,-.4f,.108f,.077f),(1.25f,s*.34f,-.425f,.047f,.038f),
                    (1.279f,s*.355f,-.43f,.003f,.003f));
                Orb(root,"Eye",white,new(.147f*s,.906f,-.02f),new(.302f,.368f,.193f),-s*10);
                Orb(root,"Pupil",black,new(.116f*s,.886f,.07f),new(.085f,.157f,.045f));
                Orb(root,"Spark",white,new(.116f*s-.015f,.92f,.092f),Vector3.one*.03f);
                Orb(root,"Cheek",white,new(.173f*s,.65f,.053f),new(.365f,.205f,.185f),s*15);
                for(int i=0;i<3;i++)
                    Orb(root,"Whisker",black,new(s*(.174f+i*.046f),.65f+i%2*.026f,.143f-i*.005f),Vector3.one*.016f);
            }
            Orb(root,"Nose",blue,new(0,.747f,.173f),new(.38f,.245f,.246f));
            Orb(root,"Gloss",white,new(-.057f,.801f,.273f),new(.083f,.036f,.018f),17);
            Stroke(root,"Tail",suit,.043f,new(.12f,.22f,-.59f),new(.34f,.28f,-.71f),new(.42f,.48f,-.74f),new(.5f,.515f,-.72f));
        }
        else
        {
            var shell=Mat("Midnight lacquer",new Color(.085f,.1f,.165f));
            shell.SetFloat("_Glossiness",.68f);
            var glass=Mat("Polarized indigo",new Color(.04f,.22f,.37f));
            glass.SetFloat("_Glossiness",.91f);
            Sculpt(root,"Helmet",shell,(.454f,0,-.31f,.245f,.274f),
                (.56f,0,-.29f,.345f,.375f),(.8f,0,-.34f,.393f,.36f),
                (1f,0,-.365f,.34f,.311f),(1.13f,0,-.37f,.235f,.21f),(1.2f,0,-.37f,.01f,.01f));
            Orb(root,"Visor seal",black,new(0,.824f,-.164f),new(.785f,.436f,.514f));
            Orb(root,"Mirrored visor",glass,new(0,.824f,-.148f),new(.764f,.392f,.52f));
            Stroke(root,"Horizon",blue,.012f,new(-.29f,.88f,.011f),new(0,.93f,.073f),new(.29f,.88f,.011f));
            for(int s=-1;s<=1;s+=2)
            {
                Orb(root,"Hinge",blue,new(s*.382f,.79f,-.24f),new(.054f,.147f,.147f));
                Stroke(root,"Speed stripe",blue,.024f,new(s*.112f,.53f,-.62f),new(s*.09f,.81f,-.697f),
                    new(s*.08f,1.05f,-.635f),new(s*.071f,1.181f,-.427f),new(s*.058f,1.125f,-.174f));
                Stroke(root,"Harness",blue,.034f,new(s*.175f,.49f,-.47f),new(s*.202f,.46f,-.15f),new(s*.154f,.21f,-.062f));
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            Stroke(root,"Arm",suit,.081f,new(s*.26f,.415f,-.32f),new(s*.424f,.304f,-.18f),new(s*.232f,.261f,.114f));
            Orb(root,"Hand cuff",trim,new(s*.283f,.26f,.066f),new(.169f,.163f,.16f));
            Orb(root,"Hand",cat?white:black,new(s*.222f,.249f,.117f),new(.171f,.162f,.16f));
        }
    }
}
