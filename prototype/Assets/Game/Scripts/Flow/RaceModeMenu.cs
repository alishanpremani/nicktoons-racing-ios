using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RaceModeMenu : MonoBehaviour
{
    public RaceDirector Director;
    public RacerSelection Selector;
    private int cupDifficulty, track;
    private Texture2D stage, landscape;
    private readonly Texture2D[] previews = new Texture2D[CupProgression.Scenes.Length];
    private GUIStyle type;
    private readonly Color navy = new Color32(8,18,40,255);
    private readonly Color tile = new Color32(29,54,88,255);
    private readonly Color ice = new Color32(118,225,255,255);
    private readonly Color gold = new Color32(255,192,59,255);

    private void Start()
    {
        cupDifficulty = CupProgression.MenuDifficulty;
        track = Mathf.Max(0,System.Array.IndexOf(CupProgression.Scenes,SceneManager.GetActiveScene().name));
        stage = Resources.Load<Texture2D>("Garage/Stage");
        for (int i=0;i<previews.Length;i++) previews[i]=Resources.Load<Texture2D>("Garage/Track"+i);
        LoadTrackPreview(track);
    }

    private void OnGUI()
    {
        if (!Director || Director.State != RaceState.Menu) return;
        if(type==null) type=new GUIStyle(GUIStyle.none)
        {
            font=GUI.skin.font, fontStyle=FontStyle.Bold, alignment=TextAnchor.MiddleCenter
        };
        GUI.depth=-110;
        var safe=Screen.safeArea;
        var top=Screen.height-safe.yMax;
        float h=safe.height;
        float w=Mathf.Min(safe.width,2.2f*h);
        float left=safe.center.x-w*.5f;
        float bay=Mathf.Min(h,w*.51f);
        float gutter=.034f*h;
        float right=left+bay+gutter;
        float span=w-bay-gutter*2;
        var saved=GUI.color;
        GUI.color=Color.white;
        void Plate(Rect r,Color c,float radius=0)
        {
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius*h);
        }
        void Text(Rect rect,string label,float size,Color color)
        {
            type.fontSize=Mathf.RoundToInt(size*h);
            var content=new GUIContent(label);
            float measured=type.CalcSize(content).x;
            if(measured>rect.width*.95f) type.fontSize=Mathf.Max(1,Mathf.FloorToInt(type.fontSize*rect.width*.95f/measured));
            type.normal.textColor=color;
            GUI.Label(rect,content,type);
        }
        bool Tap(Rect r,string label,float size,Color fill,Color ink)
        {
            bool hit=GUI.Button(r,GUIContent.none,GUIStyle.none);
            bool held=GUIUtility.hotControl!=0 && r.Contains(Event.current.mousePosition);
            Plate(new Rect(r.x,r.y+.006f*h,r.width,r.height),new Color(0,.018f,.065f,.8f),.019f);
            Plate(r,held?gold:fill,.019f);
            Text(r,label,size,held?navy:ink);
            return hit;
        }
        Rect R(float x,float y,float width,float height) =>
            new Rect(right+x*span,top+y*h,width*span,height*h);
        Plate(new Rect(0,0,Screen.width,Screen.height),navy);
        if(stage) GUI.DrawTexture(new Rect(left,top,bay,h),stage);
        Plate(new Rect(left+bay,top,.003f*h,h),tile);
        if(Selector)
        {
            Rect L(float x,float y,float width,float height) =>
                new Rect(left+x*bay,top+y*h,width*bay,height*h);
            var preview=L(.14f,.114f,.72f,.67f);
            Selector.SetPreviewInteractionRect(preview);
            Plate(L(.292f,.58f,.416f,.055f),new Color(0,0,.035f,.57f),.028f);
            if(Selector.PreviewTexture) GUI.DrawTexture(preview,Selector.PreviewTexture,ScaleMode.ScaleToFit);
            if(Tap(L(.045f,.655f,.125f,.103f),"◀",.045f,tile,ice)) Selector.Cycle(-1);
            if(Tap(L(.83f,.655f,.125f,.103f),"▶",.045f,tile,ice)) Selector.Cycle(1);
            Plate(L(.18f,.654f,.64f,.104f),new Color(.03f,.07f,.16f,.89f),.018f);
            Text(L(.177f,.657f,.646f,.061f),Selector.SelectedName,.047f,Color.white);
            Text(L(.19f,.712f,.62f,.041f),"RACER  "+(Selector.SelectedId+1).ToString("00")+"  /  "+RacerVisualIdentity.Names.Length,.023f,ice);

            var tune = RacerTuning.For(Selector.SelectedId);
            Plate(L(.045f,.771f,.91f,.087f),navy,.016f);
            void Rating(int column, string label, int points)
            {
                float x=.05f+.18f*column;
                Text(L(x,.776f,.18f,.041f),label,.025f,Color.white);
                for (int p=0;p<5;p++)
                    Plate(L(x+.016f+p*.03f,.824f,.026f,.017f),
                        p>=points ? tile : points>=4 ? gold : ice,.004f);
            }
            Rating(0,"ACCEL",tune.Acceleration);
            Rating(1,"TURN",tune.Handling);
            Rating(2,"WEIGHT",tune.Weight);
            Rating(3,"GRIP",tune.Grip);
            Rating(4,"DRIFT",tune.Drift);

            bool stick=MobileKartInput.UseJoystick;
            if(Tap(L(.045f,.873f,.29f,.099f),"",.03f,tile,ice)) Selector.CyclePaint();
            int paint=Selector.PaintIndex;
            Text(L(.045f,.878f,.29f,.039f),"PAINT  ▶",.023f,Color.white);
            Text(L(.045f,.913f,.29f,.041f),KartPaint.Label(paint),.026f,ice);
            if(paint!=0)
            {
                Plate(L(.059f,.892f,.018f,.061f),KartPaint.Primary(paint),.005f);
                Plate(L(.303f,.892f,.018f,.061f),KartPaint.Accent(paint),.005f);
            }
            if(Tap(L(.355f,.873f,.29f,.099f),"ARROWS",.03f,stick?tile:ice,stick?Color.white:navy))
                MobileKartInput.UseJoystick=false;
            if(Tap(L(.665f,.873f,.29f,.099f),"JOYSTICK",.03f,stick?ice:tile,stick?navy:Color.white))
                MobileKartInput.UseJoystick=true;
        }

        Plate(R(0,.04f,1,.346f),tile,.025f);
        if(landscape) GUI.DrawTexture(R(.006f,.046f,.988f,.226f),landscape,ScaleMode.ScaleAndCrop);
        Plate(R(.023f,.061f,.22f,.053f),navy,.013f);
        Text(R(.023f,.061f,.22f,.053f),"TRACK  0"+(track+1)+" / 04",.0215f,ice);
        if(Tap(R(0,.27f,.127f,.116f),"◀",.037f,tile,ice)) LoadTrackPreview((track+3)%4);
        Text(R(.13f,.27f,.74f,.116f),CupProgression.TrackNames[track],.046f,Color.white);
        if(Tap(R(.873f,.27f,.127f,.116f),"▶",.037f,tile,ice)) LoadTrackPreview((track+1)%4);
        Text(R(0,.41f,.216f,.051f),"DIFFICULTY",.024f,ice);
        Text(R(.22f,.41f,.39f,.051f),new[]{"5 MPH ADVANTAGE","EQUAL TOP SPEED","5 MPH HANDICAP"}[cupDifficulty],.022f,Color.white);
        int laps=CupProgression.MenuLaps;
        Text(R(.65f,.41f,.35f,.051f),"LAPS",.024f,ice);
        for(int d=0;d<3;d++)
        {
            bool chosen=d==cupDifficulty;
            if(Tap(R(d*.207f,.468f,.193f,.099f),d==0?"EASY":d==1?"MEDIUM":"HARD",.031f,
                chosen?ice:tile,chosen?navy:Color.white))
            {
                cupDifficulty=d;
                CupProgression.SetMenuDifficulty(d);
            }
            int count=3+2*d;
            if(Tap(R(.65f+d*.121f,.468f,.108f,.099f),count.ToString(),.035f,
                count==laps?ice:tile,count==laps?navy:Color.white)) CupProgression.MenuLaps=count;
        }
        if(Tap(R(0,.594f,.578f,.127f),"RACE FOR FUN   ▶",.042f,gold,navy))
            StartSelected(RaceMode.RaceForFun);
        if(Tap(R(.598f,.594f,.402f,.127f),"TIME TRIAL",.035f,tile,Color.white))
            StartSelected(RaceMode.TimeTrial);
        bool active=CupProgression.Active && !CupProgression.CupFinished;
        if(active && Tap(R(0,.746f,.58f,.098f),"RESUME CUP  /  "+CupProgression.DifficultyName+" / "+CupProgression.CupLaps+" LAPS",.031f,tile,ice))
        {
            if(CupProgression.ResultRecorded) CupProgression.Advance();
            RaceDirector.LaunchRace(CupProgression.Scenes[CupProgression.RaceIndex],RaceMode.Cup);
        }
        string caption=active?"NEW CUP":CupProgression.EverQualified?"START CUP 1    /    QUALIFIED":
            "START CUP 1    /    "+CupProgression.UnlockedTrackCount+" OF 4 UNLOCKED";
        if(Tap(active?R(.6f,.746f,.4f,.098f):R(0,.746f,1,.098f),caption,.031f,tile,Color.white))
        {
            CupProgression.StartNew(cupDifficulty);
            RaceDirector.LaunchRace(CupProgression.Scenes[0],RaceMode.Cup);
        }
        string Record(string key)
        {
            float time=PlayerPrefs.GetFloat(key=="best_race"?RaceDirector.RecordKey(RaceMode.RaceForFun,laps,CupProgression.TrackIds[track]):"nicktoons_private."+key+"."+CupProgression.TrackIds[track],0);
            return time>0?time.ToString("0.0")+"s":"—";
        }
        Text(R(0,.869f,.295f,.043f),"BEST RACE",.022f,ice);
        Text(R(0,.912f,.295f,.055f),Record("best_race"),.031f,Color.white);
        Text(R(.305f,.869f,.295f,.043f),"BEST TRIAL LAP",.022f,ice);
        Text(R(.305f,.912f,.295f,.055f),Record("best_time_trial_lap"),.031f,Color.white);
        bool reduced = MotionSettings.Reduced;
        if (Tap(R(.618f,.869f,.382f,.103f), reduced ? "REDUCE MOTION   ON" : "REDUCE MOTION   OFF",
            .026f, reduced ? ice : tile, reduced ? navy : Color.white))
            MotionSettings.Reduced = !reduced;
        GUI.color=saved;
    }

    private void LoadTrackPreview(int index)
    {
        track=index;
        landscape=previews[index];
    }

    private void StartSelected(RaceMode mode)
    {
        string scene=CupProgression.Scenes[track];
        if (scene==SceneManager.GetActiveScene().name) Director.BeginRace(mode);
        else RaceDirector.LaunchRace(scene,mode);
    }
}
