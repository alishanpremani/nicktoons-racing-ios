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

        // Bottom-anchor one full-width row per action. When there is no cup
        // to resume, return the unused row to the landscape instead of leaving a gap.
        bool active=CupProgression.Active && !CupProgression.CupFinished;
        const float rowPitch=.110f, rowHeight=.097f;
        float firstRow=active ? .546f : .546f+rowPitch;
        float imageBottom=firstRow-.178f;
        int countTracks=previews.Length;
        Plate(R(0,.016f,1,imageBottom-.016f),tile,.023f);
        if(landscape) GUI.DrawTexture(R(.005f,.021f,.99f,imageBottom-.026f),landscape,ScaleMode.ScaleAndCrop);
        var badge=R(.022f,.038f,.251f,.057f);
        Plate(badge,navy,.013f);
        Text(badge,$"TRACK  {track+1:00} / {countTracks:00}",.023f,ice);
        bool reduced=MotionSettings.Reduced;
        if (Tap(R(.590f,.037f,.386f,.089f), reduced ? "REDUCE MOTION   ON" : "REDUCE MOTION   OFF",
            .025f, reduced ? ice : navy, reduced ? navy : Color.white))
            MotionSettings.Reduced=!reduced;
        float titleY=imageBottom-.106f;
        Plate(R(.005f,titleY,.99f,.101f),new Color(.03f,.07f,.16f,.84f));
        if(Tap(R(0,titleY,.125f,.101f),"◀",.037f,tile,ice))
            LoadTrackPreview((track+countTracks-1)%countTracks);
        Text(R(.13f,titleY,.74f,.101f),CupProgression.TrackNames[track],.042f,Color.white);
        if(Tap(R(.875f,titleY,.125f,.101f),"▶",.037f,tile,ice))
            LoadTrackPreview((track+1)%countTracks);

        float headingY=imageBottom+.005f, settingsY=firstRow-.116f;
        Text(R(0,headingY,.216f,.051f),"DIFFICULTY",.024f,ice);
        Text(R(.22f,headingY,.39f,.051f),cupDifficulty==0?"5 MPH ADVANTAGE":
            cupDifficulty==1?"EQUAL TOP SPEED":"5 MPH HANDICAP",.022f,Color.white);
        int laps=CupProgression.MenuLaps;
        Text(R(.65f,headingY,.35f,.051f),"LAPS",.024f,ice);
        for(int d=0;d<3;d++)
        {
            bool chosen=d==cupDifficulty;
            if(Tap(R(d*.207f,settingsY,.193f,.098f),d==0?"EASY":d==1?"MEDIUM":"HARD",.031f,
                chosen?ice:tile,chosen?navy:Color.white))
            {
                cupDifficulty=d;
                CupProgression.SetMenuDifficulty(d);
            }
            int count=3+2*d;
            if(Tap(R(.65f+d*.121f,settingsY,.108f,.098f),count.ToString(),.035f,
                count==laps?ice:tile,count==laps?navy:Color.white)) CupProgression.MenuLaps=count;
        }

        // Keep records and session information alongside the action they describe.
        string Record(string key)
        {
            float time=PlayerPrefs.GetFloat(key,0f);
            return time>0?time.ToString("0.0")+"s":"—";
        }
        bool ModeRow(int row,string label,string detail,bool primary=false)
        {
            float y=firstRow+row*rowPitch;
            var bounds=R(0,y,1,rowHeight);
            bool pressed=GUIUtility.hotControl!=0 && bounds.Contains(Event.current.mousePosition);
            bool hit=Tap(bounds,"",.03f,primary?gold:tile,navy);
            Color ink=primary || pressed ? navy : Color.white;
            type.alignment=TextAnchor.MiddleLeft;
            Text(R(.04f,y,.44f,rowHeight),label,.036f,ink);
            type.alignment=TextAnchor.MiddleRight;
            Text(R(.488f,y,.403f,rowHeight),detail,.025f,primary || pressed ? navy : ice);
            type.alignment=TextAnchor.MiddleCenter;
            Text(R(.905f,y,.082f,rowHeight),"▶",.030f,ink);
            return hit;
        }
        string id=CupProgression.TrackIds[track];
        if(ModeRow(0,"RACE FOR FUN","BEST RACE  "+Record(RaceDirector.RecordKey(RaceMode.RaceForFun,laps,id)),true))
            StartSelected(RaceMode.RaceForFun);
        if(ModeRow(1,"TIME TRIAL","BEST LAP  "+Record(RaceDirector.LapRecordKey(id))))
            StartSelected(RaceMode.TimeTrial);
        if(active && ModeRow(2,"RESUME CUP",CupProgression.DifficultyName+"  /  "+CupProgression.CupLaps+" LAPS"))
        {
            if(CupProgression.ResultRecorded) CupProgression.Advance();
            RaceDirector.LaunchRace(CupProgression.Scenes[CupProgression.RaceIndex],RaceMode.Cup);
        }
        string caption=active ? "RESTART CUP 1" : CupProgression.EverQualified ? "CUP 1  /  QUALIFIED" :
            CupProgression.UnlockedTrackCount+" OF "+countTracks+" UNLOCKED";
        if(ModeRow(active?3:2,"NEW CUP",caption))
        {
            CupProgression.StartNew(cupDifficulty);
            RaceDirector.LaunchRace(CupProgression.Scenes[0],RaceMode.Cup);
        }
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
