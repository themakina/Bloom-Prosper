using Godot;
using Bloom;
using System.Security.Cryptography;
namespace Tal;

public partial class Main:Node3D
{
    internal int IrrigationGoal=100;
    internal decimal? IrrigationLitres;
    internal Valley V=null!;
    internal WorldView World=null!;
    internal readonly FarmAudio Audio=new();
    internal bool Sound=true;
    internal readonly VisualSettings Graphics = new();
    internal ValleyStore Store=null!;
    internal Hud Ui=null!;
    internal string? Sapling;
    internal string PotKey="FL-114";
    internal string Panel="",Tool="look",Crop="radish",Plan="stand",Overlay="",Note="";
    internal int Selected,PlanTurn,Moving,Speed=1,Slot=1,PendingSlot,OfferId,Amount=6;
    internal bool Staff,Paused,Creating,Male,RemovePrompt,ReloadPrompt,QuickCamera;
    internal float NoteTime,WakeTime;
    internal Cell? Drag,Hover,PlotKey;
    internal HashSet<int> GroupIds=[];
    internal int GroupId;
    internal string GroupCrop="radish";
    internal void SelectGroup(Zone? z){
        GroupId=z?.Id??0;GroupIds=z==null?[]:[..z.Beds];GroupCrop=z?.Crop??Crop;
    }
    internal LineEdit Field=null!,Seed=null!;
    internal bool Testing;
    internal string QaDir="";
    bool pan,orbit,loaded,pressWorld,dirty;
    internal ValleyStore.Overview? BackupPreview;
    internal readonly string[] SlotNames = new string[4];
    internal readonly bool[] UsedSlots = new bool[4], Copies = new bool[4];

    void RefreshSlots()
    {
        for (int i=1; i<=3; i++)
        {
            UsedSlots[i]=Store.Exists(i);
            Copies[i]=Store.HasBackup(i);
            SlotNames[i]="Freier Platz";
            if (!UsedSlots[i]) continue;
            try
            {
                var info=Store.Inspect(i, false);
                SlotNames[i]=$"{info.Name}   ·   Tag {info.Day}   ·   {Euro.Show(info.Cash)}";
            }
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                SlotNames[i]=Copies[i]?"Hauptdatei nicht lesbar · Sicherung prüfen":"Nicht lesbar oder gerade belegt";
            }
        }
    }

    internal void PreviewBackup(int source)
    {
        try { BackupPreview=Store.Inspect(source,true); }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        { Tell("Sicherung nicht lesbar. " + e.Message); }
    }

    internal void CopyTo(int target)
    {
        try
        {
            if (BackupPreview is {} backup)
            {
                Store.CopyBackup(backup,target);
                Tell($"Sicherung in Platz {target} kopiert. Dein aktiver Hof ist unverändert.");
            }
            else
            {
                if (!loaded) return;
                Store.Create(target,V);
                Slot=target;
                dirty=false;sinceSave=0;Preferences();
                Tell($"Du spielst jetzt auf Platz {target} weiter.");
            }
            Open("profiles");
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Open("profiles");
            Tell("Kopie fehlgeschlagen. " + e.Message);
        }
    }
    float sinceSave;
    Vector2 last;
    int previousSignal;
    internal bool Photo;
    internal bool Frozen=>Photo||Ui?.Examining==true||Ui?.Explaining==true||Paused||Panel is "nature" or "retreat" or "morning" or "route" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "profiles" or "day" or "help" or "graphics" or "options" or "shop" or "village" or "ledger" or "desk";
    internal Site? Target=>Selected>0?V.By(Selected):null;
    internal int Density;
    internal static string[] CropsList=>cropKeys;
    static readonly string[] cropKeys=Valley.Content.Goods.Keys.Where(Valley.Content.Crop).ToArray();
    internal static uint RandomSeed()=>BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4));
    public override void _Ready(){
        var args=OS.GetCmdlineUserArgs();
        profiling=args.Contains("--tal-bench");
        Testing=profiling||Filming||args.Contains("--tal-check")||args.Contains("--tal-view");
        QaDir=Testing?System.Environment.GetEnvironmentVariable("BLOOM_TAL_QA")??"":"";
        if(Testing&&!System.IO.Path.IsPathFullyQualified(QaDir)){GetTree().Quit(2);return;}
        var folder=Testing?System.IO.Path.Combine(QaDir,"isolated"):ProjectSettings.GlobalizePath("user://Welten");
        string previous=System.IO.Path.Combine(OS.GetDataDir(),"BloomAndProsper_Weitental");
        string migrated=Testing?"":ValleyStore.ImportFirstRun(System.IO.Path.Combine(previous,"Welten"),folder);
        Store=new(folder);
        if (!Testing) Graphics.Load(GraphicsPath);
        else if (args.FirstOrDefault(x=>x.StartsWith("--darstellung=",StringComparison.Ordinal)) is {} token &&
            int.TryParse(token.Split('=')[1],out int level) && (uint)level<VisualSettings.Names.Length) Graphics.Preset(level);
        Graphics.Apply(GetViewport(),Testing);
        AddChild(Audio);
        if(Testing||DisplayServer.GetName()!="headless")Audio.Build();
        var layer=new CanvasLayer();AddChild(layer);
        Ui=new(){App=this,MouseFilter=Control.MouseFilterEnum.Ignore};layer.AddChild(Ui);
        Ui.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);InitDesk();
        Field=InputBox(628,350,343,22);Seed=InputBox(628,451,343,10);
        if(Testing){
            LoadWorld(Valley.Create(263));
            return;
        }
        var config=new ConfigFile();
        bool hasProfile=config.Load("user://Auswahl.cfg")==Error.Ok;
        if(hasProfile||migrated!=""&&config.Load(System.IO.Path.Combine(previous,"Auswahl.cfg"))==Error.Ok){
            Slot=Math.Clamp(config.GetValue("Hof","Slot",1).AsInt32(),1,3);
            Sound=config.GetValue("Ton","aktiv",true).AsBool();
            Audio.Mix.Load(config);Audio.ApplyMix();
            CameraSpeed=Math.Clamp(config.GetValue("Sicht","tempo",100).AsInt32(),30,180);
            QuickCamera=config.GetValue("Sicht","direkt",false).AsBool();
        }
        if(!Store.Exists(Slot))Slot=Enumerable.Range(1,3).FirstOrDefault(Store.Exists,Slot);
        if(Store.Exists(Slot)){
            try{LoadWorld(Store.Load(Slot));Tell(Store.Recovered?"Sicherung wiederhergestellt.":"Willkommen zurück, "+V.S.Name+"!");}
            catch(Exception){LoadWorld(Valley.Create(RandomSeed()));loaded=false;Open("profiles");Tell("Spielstand beschädigt. Bitte einen anderen Platz wählen.");}
        }else{
            LoadWorld(Valley.Create(RandomSeed()));
            try { Store.Create(Slot,V);Preferences(); }
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
            { loaded=false;Open("profiles");Tell("Startplatz gerade nicht verfügbar. "+e.Message); }
        }
        if(migrated!=""&&loaded){Tell(migrated);NoteTime=9;Preferences();}
        GetTree().AutoAcceptQuit=false;
    }
    LineEdit InputBox(int x,int y,int width,int length){
        var box=new LineEdit{Position=new(x,y),Size=new(width,48),MaxLength=length,Visible=false,Alignment=HorizontalAlignment.Center};
        Ui.ProfileField(box);return box;
    }
    internal void LoadWorld(Valley v){
        Meter.Clear();
        if(World!=null){Ui.OnMenuChanged();Ui.ResetToday();RemoveChild(World);World.QueueFree();}
        Ui.ResetGuide();Crop="radish";Ui.ResetBook();Selection=null;shownEarth=null;EarthQuote=null;EarthStep=2;EarthRadius=TargetLevel=0;EarthMode="raise";
        Sapling=null;PhaseIndex=0;Trace=TraceMode.Straight;Layout=PlotStyle.Rectangle;Aligned=true;Density=0;PathWidth=Bays=DepthRows=1;Fine=0;turnStart=null;Across=Pavers=RaisedBeds=false;BedGap=RowGap=0;Plan="stand";PlanTurn=0;
        IrrigationGoal=100;IrrigationLitres=null;ResumeDraft=null;Ui.ForgetAnnouncements();v.BeginObserving();Ui.InvalidateSearch();Station=null;Ui.Unfold();Ui.ResetPoultry();V=v;lastPreview=null;World=new(){IndividualSquare=Testing&&OS.GetCmdlineUserArgs().Contains("--tal-einzeln")};AddChild(World);World.Build(v);World.ApplyVisuals(Graphics);previousSignal=v.Signals;
        padDrag=pan=orbit=pressWorld=false;ResetDrawing();Panel="";Tool="look";Selected=Moving=UprootTarget=0;PlotKey=null;Drag=null;Staff=false;Paused=false;Overlay="";
        GardenPreview=false;BackupPreview=null;Creating=RemovePrompt=ReloadPrompt=false;Field.Visible=Seed.Visible=false;
        WakeMinute=420;Tomorrow=true;Speed=1;sinceSave=0;loaded=true;dirty=true;NoteTime=WakeTime=0;
    }
    internal void Personal(bool create,int slot){
        PendingSlot=slot;Creating=create;RemovePrompt=false;Male=!create&&V.S.Male;
        Field.Text=create?"Mila":V.S.Name;Seed.Text=(create?RandomSeed():V.S.Seed).ToString();
        Field.Visible=true;Seed.Visible=create;Field.GrabFocus();Field.SelectAll();
    }
    internal void ConfirmPerson(){
        string name=Valley.Clean(Field.Text);
        if(Creating){
            if(!uint.TryParse(Seed.Text,out uint number)){Tell("Seed als Zahl von 0 bis 4294967295 eingeben.");return;}
            if(Store.Exists(PendingSlot)){Tell("Dieser Platz ist belegt.");return;}
            if(loaded&&!Save(false))return;
            var next=Valley.Create(number,name,Male);
            try { Store.Create(PendingSlot,next); }
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
            { Tell("Neuer Hof konnte nicht gespeichert werden. "+e.Message);return; }
            Slot=PendingSlot;LoadWorld(next);Preferences();
        }else{
            bool changed = Male != V.S.Male;
            V.Personalise(name, Male);
            if (changed) World.Redress(V);
            Save(true);
        }
        Open("");
    }
    internal void Open(string which){
        GardenPreview=false;BackupPreview=null;
        if(which=="profiles") RefreshSlots();
        if(which!="")WakeTime=0;
        if(Panel=="camera"&&which!=Panel){Preferences();PersistDesk();}
        if(Panel=="desk"){Listening=false;PersistDesk();}
        if(Panel=="hall"&&which!=Panel)World.Centre.Mark(V.Hall,null,"");
        if(which!=Panel){Stash();Ui.OnMenuChanged();}
        EmptyPrompt=false;UprootTarget=0;
        if(which=="station"){Station=V.CurrentStation();Selected=Station?.Site??0;}else Station=null;
        Selection=null;UpdateEarth(null);Ui.DismissEdit();Ui.Unfold();Ui.ResetPoultry();Ui.ResetFishing();Panel=which;RemovePrompt=ReloadPrompt=false;Creating=false;PendingSlot=0;Field.Visible=Seed.Visible=false;
        ResetDrawing();padDrag=orbit=pan=false;
        if(which!="build")Moving=0;
        if(which is not ("seeds" or "build" or "land"))Tool="look";
        if(which is not ("info" or "flock" or "fishery" or "preserves" or "context" or "station"))Selected=0;
        if(which=="terrain")Tool="terrain";
        if(which=="zones"){
            Tool="zones";SelectGroup(V.S.Zones.FirstOrDefault());
        }
        if(which=="land"){Tool="land";Overlay="land";PlotKey=null;World.Focus(new(8,0,0),110);World.Pitch=1.5f;World.Yaw=0;}else if(Overlay=="land")Overlay="";
        if(which=="day"&&Panel!="day")Tomorrow=true;
        if(which=="seeds")Ui.SyncSeeds();
        if(which=="village")Ui.BrowseMarket();
        if(which is "shop" or "village"){Staff=V.Shift&&V.S.Trips<4&&Staff;Amount=V.LoadLimit;}
        if(which!="shop")OfferId=0;
    }
    internal void SwitchTool(string t){
        if(t=="shop"){Open("shop");return;}
        if(t=="land"){Open(Panel=="land"?"":"land");return;}
        Open(t=="sow"?"seeds":t=="build"?"build":t=="hoe"?"garden":t=="water"?"waterplan":"");
        Tool=t;PlanTurn=Fine=0;Moving=0;
    }
    internal int UprootTarget;
    internal bool NoteFailed;
    internal int NoteSerial;
    internal void Tell(string value){NoteFailed=false;NoteSerial++;Note=value.Replace("Münzen","€");NoteTime=4.3f;}
    internal bool Act(Result r,bool log=false){V.Say(r.Message,r.Ok&&log);Tell(V.Message);NoteFailed=!r.Ok;Report(V.Message,!r.Ok,Selected);previousSignal=V.Signals;if(r.Ok){V.FlushNotes();dirty=true;ObserveHof();}return r.Ok;}
    internal void Focus(Site b){
        if(b.Kind is "pond" or "lake"){
            World.Focus(WorldView.Locate(b),Math.Max(10,b.Width*1.65f));World.Pitch=.87f;
            World.Yaw=-Mathf.DegToRad(b.Degrees)+.35f;
        }else if(b.Grows)World.FrameBed(b);
        else if(b.Kind is "market" or "inn" or "house" or "hut")World.FrameSite(b);
        else {World.Focus(WorldView.Locate(b),17);World.Pitch=Math.Min(World.Pitch,.84f);}
        Selected=b.Id;
    }
    internal void GoHome(){World.Focus(WorldView.Locate(V.Home)+new Vector3(3,0,4),25);World.Pitch=.78f;}
    internal void Overview(){World.Focus(Vector3.Zero,98);World.Pitch=1.42f;World.Yaw=0;}
    internal void SpeedMode(int n){if(Panel is "retreat" or "route" or "morning")return;Paused=n==0;if(n>0)Speed=n;}
    internal void EndDay(){
        if(!Act(V.StartRest(V.F.Day+(Tomorrow?1:0),WakeMinute),true))return;
        Open("");Paused=false;pressWorld=false;Drag=null;Save(false);
    }
    internal void Preferences(){
        if(Testing)return;
        var cfg=new ConfigFile();cfg.SetValue("Hof","Slot",Slot);cfg.SetValue("Sicht","direkt",QuickCamera);
        cfg.SetValue("Ton","aktiv",Sound);cfg.SetValue("Sicht","tempo",CameraSpeed);
        Audio.Mix.Store(cfg);
        cfg.Save("user://Auswahl.cfg");
    }
    internal bool Save(bool announce=true){
        if(!loaded)return false;
        try{
            V.FlushNotes();Store.Save(Slot,V);Preferences();
            if(Panel=="profiles")RefreshSlots();
            dirty=false;sinceSave=0;
            if(announce)Tell("Spielstand gespeichert.");
            return true;
        }catch(Exception e){GD.Print("Save: ",e.Message);Tell("Speichern fehlgeschlagen. "+e.Message);return false;}
    }
    internal void RequestLoad(int slot){
        if(!loaded||slot!=Slot){Load(slot,true);return;}
        Open("profiles");ReloadPrompt=true;
    }
    internal void Load(int slot,bool switching=false){
        try{
            if(switching&&loaded&&Slot!=slot&&!Save(false))return;
            var v=Store.Load(slot);Slot=slot;LoadWorld(v);Preferences();
            Tell(Store.Recovered?"Sicherung wiederhergestellt.":"Spielstand geladen.");
        }catch(Exception e){Tell("Laden fehlgeschlagen. "+e.Message);}
    }
    internal void DeleteSlot(){
        int k=PendingSlot;
        try{
            Store.Delete(k);RemovePrompt=false;
            if(k==Slot){
                loaded=false;
                int next=Enumerable.Range(1,3).FirstOrDefault(s=>Store.Exists(s));
                if(next!=0)Load(next);else{Open("profiles");Personal(true,k);}
            }
            if(Panel=="profiles")RefreshSlots();
            Tell($"Spielstand {k} und Sicherung gelöscht.");
        }catch(Exception e){Tell("Löschen fehlgeschlagen. "+e.Message);}
    }
    internal bool MustChoose=>!loaded;
    bool leaving;
    ulong quitAt;
    long firstEmptyFrame=-1;
    int bufferedFrames;
    long workerFence=-1;
    int exitCode;
    internal void Exit(){
        if(leaving||loaded&&!Save(false))return;
        CloseScene(0);
    }
    void CloseScene(int code){
        if(leaving)return;
        loaded=false;leaving=true;exitCode=code;
        SetProcessInput(false);
        Ui.Hide();
        Ui.OnMenuChanged();
        Audio.Shutdown();
        // Drain the 3D scene while the rendering server is still processing frames.
        // On Mobile, disposing a full garden during SceneTree teardown can stall exit.
        World.QueueFree();
        // The mixer consumes buffers in wall time even when simulated frames are accelerated.
        quitAt=Time.GetTicksMsec()+180;
    }
    void FinishExit()
    {
        // A time interval alone cannot drain frames still referencing the garden
        // when the driver is compiling pipelines. Start counting after deletion.
        if(IsInstanceValid(World))return;
        long drawn=Engine.GetFramesDrawn();
        if(firstEmptyFrame<0){
            firstEmptyFrame=drawn;
            if(RenderingServer.GetRenderingDevice() is {} device)
                bufferedFrames=(int)device.GetFrameDelay();
        }
        ulong now=Time.GetTicksMsec();
        if(now<quitAt)return;
        if(bufferedFrames>0){
            // A minimized window can stop drawing. In either case flush once on
            // the main thread while the rendering server can still service work.
            if(drawn-firstEmptyFrame<bufferedFrames&&now-quitAt<900)return;
            if(workerFence<0){
                RenderingServer.ForceSync();
                // ForceSync only drains the rendering server. A new light can
                // still have low-priority pipeline jobs in Godot's worker pool.
                // Queue behind them and keep processing frames in the meantime.
                workerFence=WorkerThreadPool.AddTask(Callable.From(static ()=>{}),false,"Grafik abschließen");
                return;
            }
            if(!WorkerThreadPool.IsTaskCompleted(workerFence))return;
            WorkerThreadPool.WaitForTaskCompletion(workerFence);
            if(Testing&&profiling)
                GD.Print($"OK GRAFIKENDE · Szene entladen, {bufferedFrames} gepufferte Bilder, {drawn-firstEmptyFrame} weitere Bilder, Grafik und Arbeitswarteschlange synchronisiert");
        }
        GetTree().Quit(exitCode);
    }
    public override void _Notification(int what){
        if(what==NotificationWMCloseRequest&&!Testing)Exit();
        if(what==NotificationWMWindowFocusOut&&loaded&&!Testing){padDrag=pan=orbit=false;if(turnStart!=null)EndTurn(false);else if(Nodes)DropPoint(false);else ResetDrawing();Paused=true;}
    }
    // Spielminuten je Sekunde beim Ausruhen: im Haus 300, auf dem Heimweg 8, wie vor den längeren Tagen.
    const double SleepPace=300,RestPace=8;
    void Simulate(float dt){
        // Nach der Betriebsaufgabe steht die Zeit still. Es bleiben Laden oder ein neues Spiel.
        if(V.FarmClosed){
            if(Panel!="profiles"&&!Photo){Open("profiles");Tell(V.CreditWarning(true)??"Der Hof ist aufgegeben.");}
            return;
        }
        if(Frozen)return;
        int day=V.F.Day;
        bool resting=V.Resting;
        // Ausruhen läuft in festen Spielminuten je Sekunde, unabhängig von der Tageslänge.
        V.Advance(dt*(V.Sleeping?SleepPace/Valley.ClockRate:resting?RestPace/Valley.ClockRate:Speed));dirty=true;
        if(resting&&!V.Resting){
            WakeTime=12;
            if(Sound)Audio.Morning();
        }
        if(V.Signals!=previousSignal){previousSignal=V.Signals;Tell(V.Message);Report(V.Message,false,0);}
        ObserveHof();
        if(!Testing&&(V.F.Day!=day||resting&&!V.Resting))Save(false);
    }
    public override void _Process(double delta){
        if(leaving){
            FinishExit();
            if(Testing)OS.DelayMsec(4);
            return;
        }
        if(V==null)return;
        if(V.S.Intelligence!=null&&V.Brain.Queued!=0)V.Brain.ProcessNotices();
        Ui.PollTalk();
        if(Testing){TestFrame();return;}
        Meter.Frame();
        float dt=Math.Min(.24f,(float)delta);Ui.TickUi(dt);
        if(!V.Resting&&!Ui.Explaining&&!Ui.CameraCaptured&&!pressWorld&&turnStart==null&&grab==null&&!Ui.HasCursor&&!Ui.Editing&&!Field.Visible&&Panel is not ("nature" or "profiles" or "help" or "graphics" or "options" or "day" or "shop" or "village" or "ledger" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "desk")){
            int Axis(Key a,Key b)=>(Input.IsKeyPressed(a)?1:0)-(Input.IsKeyPressed(b)?1:0);
            if(!Input.IsKeyPressed(Key.Ctrl)&&!Input.IsKeyPressed(Key.Alt)&&!Input.IsKeyPressed(Key.Meta)){
                var axis=new Vector2(Axis(Shortcut("right"),Shortcut("left")),Axis(Shortcut("down"),Shortcut("up")));
                World.Move(axis.Normalized(),dt*Desk.Travel*.01f);
                RotateInput(Axis(Shortcut("ccw"),Shortcut("cw"))*dt*92,Axis(Shortcut("rise"),Shortcut("lower"))*dt*57);
                int zoom=Axis(Shortcut("in"),Shortcut("out"));
                if(zoom!=0)World.Zoom(GetViewport().GetVisibleRect().Size*.5f,MathF.Exp(-dt*zoom*ZoomScale*1.65f));
            }
        }
        Simulate(dt);
        World.RapidEase=Desk.FastEase;World.Camera(V,dt,QuickCamera||Desk.Still);
        World.Display(V,dt,Frozen);
        Audio.UpdateSound(V,dt,Frozen,Sound,World.Look);
        if(!orbit&&!padDrag&&!pan)Hover=ToCell(GetViewport().GetMousePosition());
        ShowPlan();NoteTime-=dt;if(!Frozen)WakeTime=Math.Max(0,WakeTime-dt);
        if(V.Signals!=previousSignal){previousSignal=V.Signals;Tell(V.Message);Report(V.Message,false,0);ObserveHof();}
        sinceSave+=dt;
        if(dirty&&Panel!="profiles"&&sinceSave>60){sinceSave=0;Save(false);}
        Ui.QueueRedraw();
    }
    (int rev,Site site,int moving,decimal money,bool busy,int traffic)? lastPreview;
    Result lastValidation;
    internal Result SiteCheck(Site b){
        int traffic=0;
        foreach(var a in V.S.People)traffic=HashCode.Combine(traffic,a.At,a.Next,a.Jobs.Count);
        var key=(V.Revision,b,Moving,V.F.Money,V.Busy,traffic);
        if(lastPreview!=key){lastValidation=V.Survey(b,Moving,true,Site.Rotatable(b.Kind),out Approach);lastPreview=key;}
        return lastValidation;
    }
    bool possible;
    internal void RefreshSite(){lastPreview=null;ShowPlan();}
    internal void ShowPlan(){
        if(Tool=="terrain"){
            EarthPlan? proposed=Selection;
            if(Hover is Cell h&&!Ui.Covered(GetViewport().GetMousePosition())&&(Drag!=null||Selection==null))
                proposed=MakePlan(Drag??h,h);
            UpdateEarth(proposed);
        }
        if(Drawing){
            PreviewStroke(Ui.Covered(GetViewport().GetMousePosition())?null:Hover);
            World.Preview(null,false);lastPreview=null;return;
        }
        if(Tool!="build"||placement is not Cell c||Anchor==null&&Ui.Covered(GetViewport().GetMousePosition())){
            World.Preview(null,false);lastPreview=null;return;
        }
        var b=Proposed(c);
        possible=!V.Busy&&(V.F.Money>=V.BuildCost(b,Moving)||Moving==0&&Valley.HasAssembly(b.Kind))&&SiteCheck(b).Ok;
        World.Preview(b,possible);
    }
    internal Cell? ToCell(Vector2 p){
        if(Tool is "look" or "zones"&&World.Pick(V,p) is {} cellAtHeight)return cellAtHeight;
        if(Tool is "sow" or "weed" or "water" or "feed" or "harvest"&&
           World.Pick(V,p,out _,bedsOnly:true) is {} field)return field;
        if(Tool=="look"&&World.MarketPick(p) is {} kiosk)return kiosk;
        if(World.Ground(p) is not {} hit)return null;
        Cell cell=new(Mathf.FloorToInt(hit.X),Mathf.FloorToInt(hit.Z));
        if(Tool is "look" or "sow" or "water" or "weed" or "feed" or "harvest" or "zones"&&
            V.At(cell)?.Form is {} form&&!form.Contains(hit.X,hit.Z))return null;
        return cell.Inside?cell:null;
    }
    internal Site Proposed(Cell cell){
        var original=Moving>0?V.By(Moving):null;
        int built=original?.BuiltDay??0;
        if(Plan=="pot")return new(0,Plan,cell,PlanTurn,0){Display=PotKey,BuiltDay=built};
        if(Plan=="apple")return new(0,Plan,cell,0,0){Cultivar=Sapling,BuiltDay=built};
        return new Site(0,Plan,cell,PlanTurn,0){
            Extension=Plan is "shed" or "pond"?Bays-1:0,ExtraRows=Plan=="shed"?DepthRows-1:0,
            Skew=Site.Rotatable(Plan)?Fine:0,Pavers=original?.Pavers==true,BuiltDay=built
        }.Centred(cell);
    }
    internal void Place(){
        if(Anchor is not Cell c)return;
        var b=Proposed(c);
        if(!Act(V.BuildSite(b,Moving),true))return;
        Anchor=null;
        if(Plan is "pond" or "coop" or "kitchen" or "pump" or "shed"){Open("info");Selected=V.At(b.At)!.Id;}
        else if(Moving!=0){Moving=0;Open("");}
    }
    internal void Use(Cell start,Cell end){
        if(Tool=="terrain"){
            Selection=MakePlan(start,end);
            UpdateEarth(Selection);NoteTime=0;return;
        }
        if(Tool=="zones"){
            if(interrupted){Tell("Auswahl außerhalb der Karte oder über einem Fenster abgebrochen.");return;}
            var cells=ZoneFootprint(start,end);
            var beds=V.S.Sites.Where(b=>b.Owner==0&&b.Grows&&b.Cells().Any(cells.Contains));
            foreach(var bed in beds)if(!GroupIds.Add(bed.Id))GroupIds.Remove(bed.Id);
            return;
        }
        if(Tool=="land"){PlotKey=Valley.Plot(end);return;}
        if(Drawing){DrawWork(start,end);return;}
        if(Tool=="build"){
            Anchor=end;NoteTime=0;lastPreview=null;ShowPlan();return;
        }
        if(Tool=="look"){
            if(V.Hall.Contains(end)){Ui.MarketObject(end);return;}
            if(V.At(end) is {} site){Open("info");Selected=site.Id;return;}
            Open("");Act(V.Order("walk",end));return;
        }
        if(Tool=="water"&&IrrigationLitres is decimal dose){
            if(Ui.InvalidAmount("water.litres")){Act(Result.No("Bitte die Gießmenge korrigieren."));return;}
            Act(V.Irrigate(start,end,dose));return;
        }
        Act(V.Area(Tool,start,end,Crop,Density,Tool=="water"?IrrigationGoal:100));
    }
    internal void SwitchPhoto(){
        if(Photo){World.Photograph=false;Photo=false;Ui.Visible=true;padDrag=orbit=pan=false;Ui.QueueRedraw();return;}
        Open("");pressWorld=false;Drag=null;Ui.ClearCursor();ShowPlan();
        Ui.Visible=false;World.Photograph=true;Photo=true;
    }
    public override void _Input(InputEvent e){
        if(leaving||V==null||Testing&&!QaInput)return;
        if(V.Resting){RestInput(e);return;}
        if(!Photo&&e is InputEventJoypadButton {Pressed:true} pad&&Ui.PadKey(pad) is Key key&&key!=Key.None){
            using var command=new InputEventKey{Pressed=true,Keycode=key};
            if(!Ui.InspectEvent(command)&&!Ui.NavigationEvent(command)&&!Ui.GuideInput(command))HandleKey(command);
            GetViewport().SetInputAsHandled();return;
        }
        if(!Photo&&(Ui.InspectEvent(e)||Ui.NavigationEvent(e)||Ui.GuideInput(e)))return;
        if(TurnInput(e)||PointInput(e)||CameraInput(e))return;
        if(Photo){
            if(e is InputEventKey {Pressed:true,Echo:false} k2&&k2.Keycode is Key.F10 or Key.Escape)SwitchPhoto();
            if(e is InputEventMouseButton {ButtonIndex:MouseButton.Right} right){pan=right.Pressed;last=right.Position;}
            return;
        }
        if(Ui.WindowEvent(e))return;
        if(e is InputEventMouseButton{Pressed:true})Ui.ClearCursor();
        if(e is InputEventMouseButton click&&click.Pressed&&Ui.Editing&&!Field.Visible&&!Ui.FieldAt(click.Position)){Ui.DismissEdit();if(!Ui.Covered(click.Position))return;}
        if(e is InputEventMouseButton button&&button.Pressed&&Ui.FieldAt(button.Position))return;
        if(e is InputEventKey {Pressed:true,Echo:false} k){HandleKey(k);return;}
        if(e is InputEventMouseMotion move){
            Hover=ToCell(move.Position);Sample(Hover,Ui.Covered(move.Position));
        }
        if(e is InputEventMouseButton m)HandlePointer(m);
    }

    void HandleKey(InputEventKey k){
        if(k.Keycode==Key.F6&&!Listening&&Ui.KeyboardAction(k)){GetViewport().SetInputAsHandled();return;}
        if(Ui.Editing&&!Field.Visible){if(k.Keycode==Key.Escape){Ui.DismissEdit();GetViewport().SetInputAsHandled();}return;}
        if(Listening&&ShortcutEvent(k))return;
        if((!Field.Visible||Ui.HasCursor)&&Ui.KeyboardAction(k)){GetViewport().SetInputAsHandled();return;}
        if(Panel is "nature" or "retreat" or "morning" or "route"&&k.Keycode is Key.Space or Key.Key1 or Key.Key2 or Key.Key3)return;
        if(k.Keycode==Key.Escape){
            if(Ui.BackFromMind())return;
            if(Field.Visible||RemovePrompt||ReloadPrompt||GardenPreview||BackupPreview!=null){Open("profiles");return;}
            if(MustChoose||CancelDrawing())return;
            if(Panel!=""||Tool!="look")Open("");else Open("options");
            return;
        }
        if(Field.Visible||RemovePrompt||ReloadPrompt||GardenPreview||BackupPreview!=null||MustChoose)return;
        if(Nodes&&k.Keycode==Key.Delete){RemovePoint();return;}
        if((Nodes||Brush)&&k.CtrlPressed&&k.Keycode==Key.Y&&HasRedo){StepPoint(true);return;}
        if(k.CtrlPressed&&k.Keycode==Key.Z){if(Drawing)UndoDrawing();else CancelDrawing();return;}
        if(k.CtrlPressed&&k.Keycode==Key.Y){if(redo!=null)RevisePlan();else ResumeDraft?.Invoke();return;}
        if(k.Keycode==Key.Enter){
            if(Selection!=null)StartEarth();else if(Draft!=null)ConfirmStroke();else if(Anchor!=null)Place();
            return;
        }
        if(ShortcutEvent(k))return;
        RunHotkey(k.Keycode);
    }

    void RunHotkey(Key key){
        switch(key){
            case Key.F3:ShowMeter();break;
            case Key.F7:ExportMeasurement();break;
            case Key.F10:SwitchPhoto();break;
            case Key.F2:Open("profiles");break;
            case Key.F5:Save();break;
            case Key.F9:RequestLoad(Slot);break;
            case Key.F1:Ui.Explain();break;
            case Key.Space:Paused=!Paused;break;
            case Key.R:
                if(SingleBed&&Draft!=null)ShiftPlan(Draft[0],1);
                else{PlanTurn=(PlanTurn+1)%4;RefreshSite();}
                break;
            case Key.Key1:SpeedMode(1);break;
            case Key.Key2:SpeedMode(2);break;
            case Key.Key3:SpeedMode(4);break;
            case Key.F11:DisplayServer.WindowSetMode(DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen);break;
        }
    }

    void HandlePointer(InputEventMouseButton m){
        if(m.ButtonIndex==MouseButton.Left&&!m.Pressed){
            if(pressWorld&&Drag is Cell from&&ToCell(m.Position) is Cell to&&!Ui.Covered(m.Position)){if(!Greet(m.Position,to))Use(from,to);}
            else if(pressWorld&&Brush){Drag=null;interrupted=eraseStroke=false;samples.Clear();UpdateDraft();}
            else if(pressWorld&&Drawing)ResetDrawing();
            pressWorld=false;Drag=null;return;
        }
        if(m.Pressed&&m.ButtonIndex is MouseButton.Middle or MouseButton.Right&&Ui.Covered(m.Position))return;
        if(m.ButtonIndex==MouseButton.Right){
            if(!m.Pressed)pan=false;
            else if(!MustChoose){
                if(CancelDrawing())return;
                if(Tool=="look"&&ToCell(m.Position) is {} picked&&V.Hall.Contains(picked))Ui.MarketObject(picked,true);
                else if(ToCell(m.Position) is Cell under&&Greet(m.Position,under)){}
                else if(Tool=="look"&&Panel is "" or "info" or "context"&&ToCell(m.Position) is Cell cell&&V.At(cell) is {} site)Context(site,m.Position);
                else if(Tool!="look"||Panel!="")Open("");else{pan=true;last=m.Position;}
                Drag=null;pressWorld=false;
            }
            return;
        }
        if(!m.Pressed)return;
        if(m.ButtonIndex==MouseButton.Left&&Ui.Click(m.Position,m.DoubleClick)){if(Sound)Audio.Click();GetViewport().SetInputAsHandled();return;}
        if(Ui.Covered(m.Position)||Panel is "nature" or "retreat" or "morning" or "route" or "day" or "profiles" or "options" or "help" or "village" or "ledger" or "shop" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "desk")return;
        if(Panel=="context"){Open("");return;}
        if(m.ButtonIndex==MouseButton.Left&&m.DoubleClick&&Tool=="look"&&ToCell(m.Position) is Cell p&&V.At(p) is {} focus){Inspect(focus.Id,true);return;}
        if(m.ButtonIndex==MouseButton.Left){
            if(ShiftPhase&&CanPlan){
                if(ToCell(m.Position) is {} at)ShiftPlan(at,0);
                return;
            }
            ErasePhase=false;
            if(Nodes){BeginPoint(m.Position);return;}
            Drag=ToCell(m.Position);pressWorld=Drag!=null;
            if(pressWorld&&(Drawing||Tool=="zones")){
                interrupted=false;if(!Brush)Draft=null;eraseStroke=Brush&&m.ShiftPressed;redo=null;
                NoteTime=0;lastStroke=null;samples.Clear();Sample(Drag,false);
            }
        }
    }
}
