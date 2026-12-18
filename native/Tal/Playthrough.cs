using Godot;
namespace Tal;

public partial class Main
{
    IEnumerator<int>? probe;
    bool QaInput;
    string phase="Start";
    bool pictures=>OS.GetCmdlineUserArgs().Contains("--tal-view");
    // Match a known checkpoint, never use a supplied name as a path.
    readonly string? diagnosticView=OS.GetCmdlineUserArgs()
        .FirstOrDefault(arg=>arg.StartsWith("--tal-diagnose=",StringComparison.Ordinal))?["--tal-diagnose=".Length..];
    void Must(bool ok,string context){if(!ok)throw new InvalidOperationException(phase+" · "+context+" / "+Note);}
    void Hit(string label){
        phase=label;
        Must(Ui.Named(label),"Schaltfläche fehlt");
    }
    void Plot(int x,int z,int dx=0,int dz=0){
        QaInput=true;
        var a=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(x,z)) with{Y=0}));
        var b=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(x+dx,z+dz)) with{Y=0}));
        Must(!Ui.Covered(a)&&!Ui.Covered(b),$"Beet verdeckt {a} oder {b}");
        _Input(new InputEventMouseButton{Position=a,ButtonIndex=MouseButton.Left,Pressed=true});
        _Input(new InputEventMouseButton{Position=b,ButtonIndex=MouseButton.Left,Pressed=false});
        QaInput=false;
    }
    void Drain(){
        for(int i=0;i<5000&&V.Busy;i++){if(V.Resting)Simulate(.1f);else V.Advance(.1);}
        Must(!V.Busy,"Auftrag hängt");
    }
    void Shot(string name){
        if(!pictures)return;
        Must(DisplayServer.GetName()!="headless" && World.Eye.Current && World.Eye.IsInsideTree() &&
             GetViewport().GetTexture().GetWidth()>0 && GetViewport().GetTexture().GetHeight()>0,
             "Keine aktive 3D-Ansicht "+name);
        if(diagnosticView==name)
        {
            using var img=GetViewport().GetTexture().GetImage();
            Must(img.SavePng(System.IO.Path.Combine(QaDir,name+".png"))==Error.Ok,"Bildprobe");
        }
        GD.Print("OK VIEW ",name);
    }
    void BundledRuntime(){
        using var process=System.Diagnostics.Process.GetCurrentProcess();
        string root=System.IO.Path.GetDirectoryName(System.Environment.ProcessPath!)!;
        string folder=System.IO.Path.Combine(root,"data_BloomAndProsper_windows_x86_64");
        bool Local(string path)=>string.Equals(System.IO.Path.GetDirectoryName(path),folder,StringComparison.OrdinalIgnoreCase);
        var runtime=process.Modules.Cast<System.Diagnostics.ProcessModule>().Single(m=>
            string.Equals(m.ModuleName,"coreclr.dll",StringComparison.OrdinalIgnoreCase));
        // The bundled runtime has the major version of the target framework (TargetFramework in native/Directory.Build.props),
        // so a framework change needs no edit here. Until 1.1.0.0 this was a fixed 8 and stopped the first package start with .NET 11.
        var framework=(System.Runtime.Versioning.TargetFrameworkAttribute)Attribute.GetCustomAttribute(GetType().Assembly,
            typeof(System.Runtime.Versioning.TargetFrameworkAttribute))!;
        int major=new System.Runtime.Versioning.FrameworkName(framework.FrameworkName).Version.Major;
        Must(System.Environment.Version.Major==major&&Local(typeof(object).Assembly.Location)&&
             Local(typeof(Valley).Assembly.Location)&&Local(runtime.FileName),"Laufzeit außerhalb des Spielpakets");
        Must(System.Environment.GetEnvironmentVariable("DOTNET_MULTILEVEL_LOOKUP")=="0"&&
            !System.IO.Directory.Exists(System.Environment.GetEnvironmentVariable("DOTNET_ROOT")),
            "Prüfumgebung mit freiem Zugriff auf das SDK");
        GD.Print("OK PAKETLAUFZEIT · CoreCLR, Kernbibliothek und Spiel aus Paketordner · .NET ",System.Environment.Version);
    }

    IEnumerator<int> LoadRelease29(){
        // The script copies two known release saves to a new, empty QA directory.
        Load(1);yield return 0;
        Must(Slot==1&&!Store.Recovered&&V.F.Day==74&&V.S.Sites.Count==228&&V.F.Money==57.44m&&
            V.S.Water.Can==3&&V.S.Water.OpenGround==75&&V.ConsultBed(407) is {Crop:"tomato",CanPour:false}&&
            V.ConsultBed(188) is {Crop:"tomato",Missing:2m},
            "Schaugarten aus 0.2.0.29");
        var glass=V.By(407)!;
        World.FrameBed(glass);World.Camera(V,0,true);
        Must(V.ConfirmPour(V.ConsultBed(188,1.2m)!).Ok,"Altstand pflegen");Drain();yield return 0;
        Slot=3;Must(Save(false),"Altstand separat speichern");
        var farm=V;
        Load(3);yield return 0;
        Must(V!=farm&&!Store.Recovered&&V.F.Money==57.44m&&V.S.Water.Can==1.8m&&V.F.Find(188)!.Soil.Moisture==52&&
            V.History(V.F.Find(188)!)?.LastWater?.Litres==1.2m,"Pflege nach Formatwechsel");
        GD.Print("OK ALTGARTEN · Tag 74, 228 Orte, Pflege von 40 auf 52 %, 1,8 l Rest und Verlauf erneut geladen");
        Load(2);yield return 0;
        Must(Slot==2&&!Store.Recovered&&V.Selling&&V.F.Money==32&&V.Stock==1,"Marktweg aus 0.2.0.29");
        Drain();yield return 0;
        Must(!V.Selling&&V.Stock==0&&V.F.Money==43.26m&&Save(false),"Altverkauf und Speicherung");
        var sold=V;Load(2);V.Advance(20);yield return 0;
        Must(sold!=V&&!Store.Recovered&&!V.Selling&&V.Stock==0&&V.F.Money==43.26m,"Altverkauf doppelt");
        GD.Print("OK WEITENTAL ALTSTAND · 0.2.0.29 · Garten gepflegt und Marktauftrag einmal abgerechnet");
    }

    IEnumerator<int> Play(){
        if(OS.GetCmdlineUserArgs().Contains("--paketlaufzeit"))BundledRuntime();
        if(OS.GetCmdlineUserArgs().Contains("--alt29")){
            using var archived=LoadRelease29();
            while(archived.MoveNext())yield return archived.Current;
            yield break;
        }
        yield return 0;yield return 0;yield return 0;
        if(OS.GetCmdlineUserArgs().Contains("--resume")){
            Load(3);yield return 0;
            Must(V.Selling&&V.F.Money==32&&V.Stock==DataYield(),"Reise beim Laden");
            Drain();yield return 0;
            Must(V.F.Money>32&&V.Stock==0,"Zahlung");
            decimal paid=V.F.Money;Must(Save(false),"Endstand");Load(3);V.Advance(20);
            Must(V.F.Money==paid&&!V.Selling&&V.Stock==0,"Doppelte Zahlung");
            // Exercise the same controls used by players. All slots are in the isolated QA directory.
            World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;
            Hit("Karte");yield return 0;Hit("Zonen");yield return 0;Plot(0,0);yield return 0;
            Hit("Zone speichern");yield return 0;Must(V.S.Zones.Count==1,"Zonenauswahl");
            Hit("Aussäen");Drain();yield return 0;Must(V.F.Tiles.Single().Crop=="radish","Gruppensaat");
            Hit("Bauen");yield return 0;Hit("Apfelbaum");yield return 0;
            Plot(4,1);yield return 0;Hit("Platzieren");Drain();yield return 0;
            Must(V.S.Trees.Count==1&&V.F.Money==paid-24,"Jungbaum nicht gepflanzt");
            Hit("Spielstände");yield return 0;Hit("Figur anpassen");yield return 0;Hit("Bauer");yield return 0;
            Field.Text="Karl";Hit("Übernehmen");yield return 0;
            Must(V.S.Male&&V.Player.Name=="Karl","Profil");
            Slot=2;Must(Save(false),"Testkopie");Load(2);yield return 0;
            Must(V.S.Trees.Count==1&&V.S.Male&&V.S.Zones.Count==1&&V.Player.Name=="Karl","Kopie laden");
            decimal savedCash=V.F.Money;
            Must(Act(V.Buy("radish")),"Änderung vor Rückfrage");
            QaInput=true;
            _Input(new InputEventKey{Keycode=Key.F9,Pressed=true});
            _Input(new InputEventKey{Keycode=Key.F5,Pressed=true});
            QaInput=false;yield return 0;
            Must(ReloadPrompt&&Frozen&&V.F.Money<savedCash&&Store.Load(2).F.Money==savedCash,"F9 und Tastenschutz");
            Hit("Weiterspielen");yield return 0;
            Must(!ReloadPrompt&&V.F.Money<savedCash,"Abbrechen behält die Änderung");
            Hit("Spielstände");yield return 0;Hit("Laden 2");yield return 0;
            Must(ReloadPrompt&&V.F.Money<savedCash,"Aktiver Platz fragt nach");
            Hit("Stand neu laden");yield return 0;
            Must(!ReloadPrompt&&V.F.Money==savedCash&&V.Player.Name=="Karl","Stand bewusst zurückgesetzt");
            GD.Print("OK LADEN · F9 · Tastenschutz · Abbruch · bestätigtes Neuladen");
            Hit("Spielstände");yield return 0;Hit("Löschen 1");yield return 0;
            Hit("Abbrechen");yield return 0;Must(Store.Exists(1),"Abbruch");
            Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;
            Must(!Store.Exists(1)&&Store.Exists(2)&&Store.Exists(3)&&V.S.Male,"Spielstand löschen");
            Hit("Sicherung 3");yield return 0;
            Must(BackupPreview!=null&&Slot==2&&!Store.Exists(1),"Nur Vorschau");
            Hit("Auf Platz 1 kopieren");yield return 0;
            Must(BackupPreview==null&&Slot==2&&Store.Exists(1)&&V.Player.Name=="Karl","Sicherung als Kopie");
            Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;
            Hit("Kopie 1");yield return 0;
            Must(Slot==1&&Store.Load(1).Player.Name=="Karl"&&Store.Exists(2),"Getrennt weiterspielen");
            Hit("Laden 2");yield return 0;Must(Slot==2,"Original weiterführen");
            Open("profiles");yield return 0;Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;
            GD.Print("OK HOFKOPIE · Vorschau, Sicherung, freier Platz, Original und Rückkehr");
            Open("");yield return 0;
            Audio.UpdateSound(V,.1f,false,true);Audio.Click();
            Hit("Menü");yield return 0;
            Hit("Speichern und beenden");
            Must(leaving&&Store.Load(2).Player.Name=="Karl","Beenden mit Sicherung");
            GD.Print("OK BEENDEN · Ton · Speichern · Beenden");
            GD.Print("OK ZONEN UND PROFILE · Zone · Baum · Name · Neustart · Löschen");
            GD.Print("OK WEITENTAL NEUSTART · Übergabe einmal · ",paid," €");
            yield return 0;
            yield break;
        }
        Must(V.S.Land.Count(p=>p.Owner==0)==1&&V.F.Money==32&&V.F.Tiles.Count==0&&V.S.Sites.Count(x=>x.Owner==0)==2,"Start");
        Shot("start");
        if(OS.GetCmdlineUserArgs().Contains("--tal-einstieg")){foreach(var frame in StartChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-morgen")){foreach(var frame in MorningChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-hilfeziele")){foreach(var frame in FullHelp())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-ux")){foreach(var frame in GuidanceChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-kette")){foreach(var frame in ChainChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-regen")){foreach(var frame in WetChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-frost")){foreach(var frame in FrostChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-welt")){foreach(var frame in WorldChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-halle")){foreach(var frame in HallChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-klang")){foreach(var frame in SoundChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-kauf")){foreach(var frame in ShopChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-uebersicht")){foreach(var frame in OverviewChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-regeln")){foreach(var frame in RulesChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-ursachen")){foreach(var frame in CausesChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-qualitaet")){foreach(var frame in QualityChecks())yield return frame;yield break;}
        if(LiveModel() is {} live){foreach(var frame in MindLiveChecks(live.Port,live.Name))yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-mind")){
            foreach(var frame in MindChecks())yield return frame;
            foreach(var frame in MindDeskChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-premium")){foreach(var frame in PremiumChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-schalter")){foreach(var frame in FaceChecks())yield return frame;FaceSummary();yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-grafik")){foreach(var frame in GraphicsChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-freight")){foreach(var frame in FreightChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-content")){foreach(var frame in ContentChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-chronik")){foreach(var frame in ChronicleChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-personal")){foreach(var frame in StaffChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-schau")){foreach(var frame in ShowChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-zucht")){foreach(var frame in BreedingChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-betrieb")){foreach(var frame in EnterpriseChecks())yield return frame;yield break;}
        if(OS.GetCmdlineUserArgs().Contains("--tal-flora")){
            foreach(var frame in BotanyChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-teich")){
            foreach(var frame in FishingChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-ernte")){
            foreach(var frame in HarvestChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-werk")){
            foreach(var frame in WorkChecks())yield return frame;
            yield break;
        }
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-bau")){
            foreach(var frame in BearingChecks())yield return frame;
            yield break;
        }
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-punkte")){
            foreach(var frame in PointChecks())yield return frame;
            yield break;
        }
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-ort")){
            foreach(var frame in StreetSurvey())yield return frame;
            yield break;
        }
        if(pictures){
            World.Focus(WorldView.Locate(V.Home)+new Vector3(0,0,.32f),12);
            World.Pitch=.334f;World.Yaw=.41f;World.Camera(V,0,true);
            yield return 0;yield return 0;Shot("farm-home");
        }
        KeyPress(Key.C);yield return 0;yield return 0;
        Must(Panel=="camera","Kameramenü");
        Hit("Draufsicht");yield return 0;yield return 0;
        Must(World.Tilt==86&&World.Distance==49,"Ansicht von oben");
        Hit("Bodennah");yield return 0;yield return 0;
        Must(World.Distance==9&&Math.Abs(Mathf.RadToDeg(World.Pitch)-18)<.01f,"Bodennähe");
        Ui.Widget<HSlider>("view-bearing").Value=90;yield return 0;
        Must(World.Heading==90,"Osten");
        Hit("Nach Norden");
        yield return 0;yield return 0;
        Must(World.Heading==0,"Norden");
        Hit("Schräg");yield return 0;yield return 0;Shot("camera-panel");
        Hit("Steuerung & Touchpad");yield return 0;
        Ui.Widget<HSlider>("view-zoom").Value=125;
        Ui.Widget<CheckButton>("flip-y").ButtonPressed=true;
        Ui.Widget<CheckButton>("quick-ease").ButtonPressed=true;
        yield return 0;yield return 0;Shot("touchpad");
        PersistDesk();GetDesk(DeskSlot);yield return 0;
        Must(Desk is {FlipY:true,ZoomRate:125,FastEase:true},"Steuerprofil sichern");
        Hit("Vorgaben");yield return 0;Hit("Zur Ansicht");yield return 0;
        Must(Desk is {FlipY:false,ZoomRate:100,FastEase:false},"Steuerprofil rücksetzen");
        KeyPress(Key.C);yield return 0;yield return 0;
        Must(Panel==""&&World.Distance==28,"Kamera schließen");
        GD.Print("OK Perspektiven · drei Ansichten, Richtungsregler, Norden und Rückkehr");
        World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;yield return 0;
        Hit("Beete");yield return 0;
        Plot(0,0);yield return 0;Hit("Beete anlegen");Drain();Must(V.F.Tiles.Count==1,"Hacke");yield return 0;
        Hit("Saatgut");yield return 0;
        Hit("Radieschen");yield return 0;
        Plot(0,0);Drain();Must(V.F.Seeds["radish"]==3,"Aussaat");yield return 0;
        Hit("Gießen");yield return 0;
        Plot(0,0);V.Advance(.7);yield return 0;
        Drain();Must(V.S.Water.Total==10,"Wasser");yield return 0;
        for(int i=0;i<2;i++){
            Hit("Ausruhen");yield return 0;
            Hit("Ruhe beginnen");Drain();yield return 0;
        }
        Must(V.F.Tiles[0].Ready,"Wachstum");Shot("ready");
        Hit("Ernten");yield return 0;Plot(0,0);Drain();yield return 0;
        Must(V.Stock==DataYield(),"Ernte");
        Hit("Handel");yield return 0;yield return 0;
        Shot("market");Hit("Zum Markt bringen");
        for(int i=0;i<600&&V.Player.Jobs.FirstOrDefault()?.Tool=="load";i++)V.Advance(.1);
        V.Advance(.83);Must(V.Player.Jobs.FirstOrDefault()?.Tool=="sell"&&V.Player.Next!=null,"Auf dem Verkaufsweg");yield return 0;
        Must(V.Selling&&V.F.Money==32,"Unterwegs");Slot=3;Must(Save(false),"Speichern");
        Drain();yield return 0;Must(V.F.Money>32&&V.Stock==0,"Geld");
        World.Follow=false;World.Focus(WorldView.Locate(V.Market),23);World.Pitch=.53f;World.Yaw=-Mathf.Pi/2*(V.Market.Dir);yield return 0;yield return 0;
        Shot("village");
        Hit("Land");yield return 0;
        Must(Panel=="land","Kataster");Open("");
        if(pictures){
            // Exercise a garden assembled through normal paid actions only.
            World.Focus(new(0,0,0),23);World.Pitch=.72f;World.Yaw=-.2f;
            for(int i=0;i<11;i++){
                for(int n=0;n<6;n++){
                    Cell at=new((n%3)*2,n/3*2);
                    if(V.At(at)==null){Must(V.Order("hoe",at).Ok,"Beet");Drain();}
                    var bed=V.F.Find(V.At(at)!.Id)!;
                    if(bed.Ready){Must(V.Order("harvest",at).Ok,"Ernte");Drain();}
                    if(bed.Crop==""){
                        string k=n%3==0?"carrot":"radish";
                        if(V.F.Seeds[k]==0)Must(V.Buy(k).Ok,"Saat");
                        Must(V.Order("sow",at,k).Ok,"Anbau");Drain();
                    }
                    if(!V.Game.Wet(bed)){Must(V.Order("water",at).Ok,"Wasser");Drain();}
                }
                if(i<10)foreach(var lot in V.S.Lots.ToList()){
                    var offer=V.Offer(V.Market.Id,lot.K,lot.Q,lot.N);
                    if(offer!=null){V.Ship(offer);Drain();}
                }
                Must(V.Finish().Ok,"Tagesabschluss");
            }
            Must(V.Build("stand",new(-5,3)).Ok,"Hofstand");V.Build("lamp",new(-1,4));
            for(int n=-4;n<5;n++)V.Build("path",new(n,5));
            yield return 0;yield return 0;Shot("garden");
            var item=V.S.Lots.First();
            var trade=V.Offer(V.S.Sites.First(x=>x.Kind=="stand").Id,item.K,item.Q,item.N);
            Must(trade!=null&&V.Ship(trade).Ok,"Hofübergabe");
            for(int i=0;i<2000&&V.Player.Jobs.FirstOrDefault() is {} j&&(j.Tool=="load"||V.Player.Next!=null||V.Player.At!=j.Goal);i++)V.Advance(.05);
            Must(V.Player.Jobs.FirstOrDefault()?.Tool=="sell","Stand erreicht");
            World.Focus(new(-4,0,4),9);World.Pitch=.4f;World.Yaw=.36f;
            yield return 0;yield return 0;Shot("sale");
        }
        foreach(int frame in NewFarmChecks())yield return frame;
        foreach(int frame in SketchChecks())yield return frame;
        foreach(int frame in EarthChecks())yield return frame;
        foreach(int frame in InteractionChecks())yield return frame;
        foreach(var frame in VillageChecks())yield return frame;
        foreach(var frame in HarvestChecks())yield return frame;
        foreach(var frame in FishingChecks())yield return frame;
        foreach(var frame in BotanyChecks())yield return frame;
        foreach(var frame in BreedingChecks())yield return frame;
        foreach(var frame in QualityChecks())yield return frame;
        foreach(var frame in ContentChecks())yield return frame;
        foreach(var frame in FreightChecks())yield return frame;
        foreach(var frame in MindChecks())yield return frame;
        foreach(var frame in MindDeskChecks())yield return frame;
        foreach(var frame in MorningChecks())yield return frame;
        foreach(var frame in ChainChecks())yield return frame;
        foreach(var frame in WetChecks())yield return frame;
        foreach(var frame in FrostChecks())yield return frame;
        foreach(var frame in GuidanceChecks())yield return frame;
        foreach(var frame in StartChecks())yield return frame;
        foreach(var frame in WorkChecks())yield return frame;
        foreach(var frame in ChronicleChecks())yield return frame;
        foreach(var frame in ShowChecks())yield return frame;
        foreach(var frame in EnterpriseChecks())yield return frame;
        foreach(var frame in OverviewChecks())yield return frame;
        foreach(var frame in RulesChecks())yield return frame;
        foreach(var frame in CausesChecks())yield return frame;
        foreach(var frame in WorldChecks())yield return frame;
        foreach(var frame in StaffChecks())yield return frame;
        CameraChecks();
        foreach(int frame in PremiumChecks())yield return frame;
        foreach(int frame in FaceChecks())yield return frame;
        foreach(int frame in GraphicsChecks())yield return frame;
        foreach(int frame in SoundChecks())yield return frame;
        FaceSummary();
        GD.Print("OK WEITENTAL · Klickfolge · Handstart · Brunnen · Garten · Markt · Speicherung auf dem Weg");
    }
    static int DataYield()=>Valley.Content.Goods["radish"].Yield;
    void TestFrame(){
        try{
            if(Filming&&probe!=null){
                using var frame=GetViewport().GetTexture().GetImage();
                Must(frame.SaveJpg(System.IO.Path.Combine(QaDir,$"{filmFrame++:D4}.jpg"),.95f)==Error.Ok,"Aufnahme speichern");
            }
            probe??=profiling?ProfileGame().GetEnumerator():Filming?InteractionChecks().GetEnumerator():Play();
            if(!probe.MoveNext()){CloseScene(0);return;}
            Ui.TickUi(Filming?.1f:.2f);
            if(Draft!=null||Anchor!=null)ShowPlan();
            World.Camera(V,Filming?.1f:1f/60,!profiling&&(!Filming||filmFrame<2));
            if(marketView is {} pose)World.Eye.GlobalTransform=pose;
            World.Display(V,Filming?.1f:1f/60,false);Ui.QueueRedraw();
        }catch(Exception e){GD.PrintErr("FEHLER ",e.ToString());CloseScene(1);}
    }
}

public partial class Main
{
    bool profiling;
    IEnumerable<int> ProfileGame(){
        if(OS.GetCmdlineUserArgs().Contains("--tal-weglicht")){
            foreach(var frame in GardenLightChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-reaktion")){
            foreach(var frame in ResponseChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-regen")){
            // The dummy driver reports a square display. This camera probe
            // measures the authored 1600 × 900 frame in logical pixels.
            if(DisplayServer.GetName()=="headless"){
                GetWindow().ContentScaleAspect=Window.ContentScaleAspectEnum.Keep;
                yield return 0;
                Must(GetViewport().GetVisibleRect().Size==new Vector2(1600,900),"Messfläche 1600 × 900");
            }
            foreach(var frame in RainMorningChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-details")){
            foreach(var frame in DetailChecks())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-licht")){
            foreach(var frame in VisualBenchmark())yield return frame;
            yield break;
        }
        if(OS.GetCmdlineUserArgs().Contains("--tal-ortsmessung")){
            foreach(var frame in MarketProfile())yield return frame;
            yield break;
        }
        // Real inter-frame durations. Measurement uses monotonic wall time, never simulation delta.
        for(int scene=0;scene<2;scene++){
            LoadWorld(Valley.Create(263));
            if(scene==1){
                EarnGarden();
                var lot=V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).MinBy(p=>p.Price)!;
                Must(V.BuyLand(lot.Key).Ok,"Messhof erweitern");
                Must(V.Buy("radish",6).Ok&&V.Area("sow",new(-8,0),new(2,0),"radish").Ok,"Messhof säen");Drain();
            }
            World.Focus(new(0,0,1),30);World.Pitch=.74f;World.Yaw=0;
            for(int i=0;i<12;i++)yield return 0;
            var durations=new double[100];var menu=new List<double>();
            for(int i=0;i<durations.Length;i++){
                var start=Time.GetTicksUsec();
                if(i%20==0)Open("camera");
                if(i%20==10)Open("");
                World.Turn(3.6f,0);V.Advance(.05);
                yield return 0;
                durations[i]=(Time.GetTicksUsec()-start)/1000d;
                if(i%20==0)menu.Add(durations[i]);
            }
            var begin=Time.GetTicksUsec();
            for(int i=0;i<500;i++)Must(V.Map.Find(V.Home.Door,V.Market.Door)!=null,"Marktweg");
            double routeUs=(Time.GetTicksUsec()-begin)/500d;
            var bytes=ValleyStore.Encode(V);
            var copy=ValleyStore.Decode(bytes);begin=Time.GetTicksUsec();
            for(int i=0;i<1000;i++)copy.Advance(.05);
            double simUs=(Time.GetTicksUsec()-begin)/1000d;
            using var proc=System.Diagnostics.Process.GetCurrentProcess();
            var info=new {seed=263,parcels=V.S.Land.Count(p=>p.Owner==0),beds=V.F.Tiles.Count,sites=V.S.Sites.Count,
                renderer=RenderingServer.GetVideoAdapterName(),width=GetViewport().GetVisibleRect().Size.X,
                fps=1000/durations.Average(),frameMs=durations.Average(),worstOnePercentFps=1000/durations.Max(),
                openCameraFrameMs=menu.Average(),routeUs,simUs,processRss=proc.WorkingSet64,saveBytes=bytes.Length,
                vramBytes=(long?)null,durations};
            System.IO.File.WriteAllText(System.IO.Path.Combine(QaDir,$"Profil-{scene}.json"),System.Text.Json.JsonSerializer.Serialize(info));
            GD.Print($"OK Profil {scene} · {info.fps:F2} FPS · {info.frameMs:F2} ms · {info.beds} Beete · {info.processRss} B");
        }
    }
}
