using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerator<int>? probe;  // ↳ Legt probe vom Typ IEnumerator<int>? an
    bool QaInput;  // ↳ Legt QaInput vom Typ bool an
    string phase="Start";  // ↳ Initialisiert phase mit "Start"
    bool pictures=>OS.GetCmdlineUserArgs().Contains("--tal-view");  // ↳ pictures liefert OS.GetCmdlineUserArgs().Contains…
    // Match a known checkpoint, never use a supplied name as a path.
    readonly HashSet<string> diagnosticViews=OS.GetCmdlineUserArgs()  // ↳ Mehrere bekannte Ansichten lassen sich im selben Lauf vergleichen.
        .Where(arg=>arg.StartsWith("--tal-diagnose=",StringComparison.Ordinal))  // ↳ Ohne ausdrückliche Auswahl entsteht keine Bilddatei.
        .Select(arg=>arg["--tal-diagnose=".Length..]).ToHashSet(StringComparer.Ordinal);  // ↳ Nur die Namen der im Prüfcode vorgesehenen Haltepunkte werden abgefragt.
    void Must(bool ok,string context){if(!ok)throw new InvalidOperationException(phase+" · "+context+" / "+Note);}  // ↳ Definiert die Aktion Must
    void Hit(string label){  // ↳ Definiert die Aktion Hit
        phase=label;  // ↳ Setzt phase auf label
        Must(Ui.Named(label),"Schaltfläche fehlt");  // ↳ Prüft „Schaltfläche fehlt“
    }  // ↳ Ende von Hit
    void Plot(int x,int z,int dx=0,int dz=0){  // ↳ Definiert die Aktion Plot
        QaInput=true;  // ↳ Setzt QaInput auf true
        var a=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(x,z)) with{Y=0}));  // ↳ Initialisiert a mit World.Eye.UnprojectPosition(World.OnGround…
        var b=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(x+dx,z+dz)) with{Y=0}));  // ↳ Initialisiert b mit World.Eye.UnprojectPosition(World.OnGround…
        Must(!Ui.Covered(a)&&!Ui.Covered(b),$"Beet verdeckt {a} oder {b}");  // ↳ Prüft !Ui.Covered(a)&&!Ui.Covered(b)
        _Input(new InputEventMouseButton{Position=a,ButtonIndex=MouseButton.Left,Pressed=true});  // ↳ Ruft _Input auf
        _Input(new InputEventMouseButton{Position=b,ButtonIndex=MouseButton.Left,Pressed=false});  // ↳ Ruft _Input auf
        QaInput=false;  // ↳ Setzt QaInput auf false
    }  // ↳ Ende von Plot
    void Drain(){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<5000&&V.Busy;i++){if(V.Resting)Simulate(.1f);else V.Advance(.1);}  // ↳ Wiederholt den Schritt, solange i<5000&&V.Busy
        Must(!V.Busy,"Auftrag hängt");  // ↳ Prüft „Auftrag hängt“
    }  // ↳ Ende von Drain
    void Shot(string name){  // ↳ Definiert die Aktion Shot
        if(!pictures)return;  // ↳ Beendet den Aufruf, falls !pictures
        Must(DisplayServer.GetName()!="headless" && World.Eye.Current && World.Eye.IsInsideTree() &&  // ↳ Prüft DisplayServer.GetName()!…
             GetViewport().GetTexture().GetWidth()>0 && GetViewport().GetTexture().GetHeight()>0,  // ↳ Verknüpft die Teilausdrücke mit >
             "Keine aktive 3D-Ansicht "+name);  // ↳ Übergibt "Keine aktive 3D-Ansicht "+name
        if(diagnosticViews.Contains(name))  // ↳ Verwendet ausschließlich den Namen aus dem Prüfablauf als Dateinamen.
        {  // ↳ Beginn von Bildprüfung am benannten Haltepunkt
            using var img=GetViewport().GetTexture().GetImage();  // ↳ Initialisiert img mit GetViewport().GetTexture().GetImage()
            Must(img.SavePng(System.IO.Path.Combine(QaDir,name+".png"))==Error.Ok,"Bildprobe");  // ↳ Prüft „Bildprobe“
        }  // ↳ Ende von Bildprüfung am benannten Haltepunkt
        GD.Print("OK VIEW ",name);  // ↳ Gibt „OK VIEW “ aus
    }  // ↳ Ende von Shot
    void BundledRuntime(){  // ↳ Definiert die Aktion BundledRuntime
        using var process=System.Diagnostics.Process.GetCurrentProcess();  // ↳ Initialisiert process mit System.Diagnostics.Process…
        string root=System.IO.Path.GetDirectoryName(System.Environment.ProcessPath!)!;  // ↳ Initialisiert root mit System.IO.Path.GetDirectoryName(System…
        string folder=System.IO.Path.Combine(root,"data_BloomAndProsper_windows_x86_64");  // ↳ Initialisiert folder mit System.IO.Path.Combine(root…
        bool Local(string path)=>string.Equals(System.IO.Path.GetDirectoryName(path),folder,StringComparison.OrdinalIgnoreCase);  // ↳ Definiert die lokale Funktion Local
        var runtime=process.Modules.Cast<System.Diagnostics.ProcessModule>().Single(m=>  // ↳ Initialisiert runtime mit den eindeutigen Treffer aus process.Modules.Cast<System…
            string.Equals(m.ModuleName,"coreclr.dll",StringComparison.OrdinalIgnoreCase));  // ↳ Ruft string.Equals auf
        // The bundled runtime has the major version of the target framework (TargetFramework in native/Directory.Build.props),
        // so a framework change needs no edit here. Until 1.1.0.0 this was a fixed 8 and stopped the first package start with .NET 11.
        var framework=(System.Runtime.Versioning.TargetFrameworkAttribute)Attribute.GetCustomAttribute(GetType().Assembly,  // ↳ Initialisiert framework mit (System.Runtime.Versioning…
            typeof(System.Runtime.Versioning.TargetFrameworkAttribute))!;  // ↳ Übergibt typeof(System.Runtime.Versioning…
        int major=new System.Runtime.Versioning.FrameworkName(framework.FrameworkName).Version.Major;  // ↳ Initialisiert major mit new System.Runtime.Versioning…
        Must(System.Environment.Version.Major==major&&Local(typeof(object).Assembly.Location)&&  // ↳ Prüft „Laufzeit außerhalb des Spielpakets“
             Local(typeof(Valley).Assembly.Location)&&Local(runtime.FileName),"Laufzeit außerhalb des Spielpakets");  // ↳ Ruft Local auf
        Must(System.Environment.GetEnvironmentVariable("DOTNET_MULTILEVEL_LOOKUP")=="0"&&  // ↳ Prüft „Prüfumgebung mit freiem Zugriff auf das SDK“
            !System.IO.Directory.Exists(System.Environment.GetEnvironmentVariable("DOTNET_ROOT")),  // ↳ Ergänzt die Argumente von Must
            "Prüfumgebung mit freiem Zugriff auf das SDK");  // ↳ Übergibt "Prüfumgebung mit freiem Zugriff auf das…
        GD.Print("OK PAKETLAUFZEIT · CoreCLR, Kernbibliothek und Spiel aus Paketordner · .NET ",System.Environment.Version);  // ↳ Gibt "OK PAKETLAUFZEIT · CoreCLR,… aus
    }  // ↳ Ende von BundledRuntime

    IEnumerator<int> LoadRelease29(){  // ↳ Definiert LoadRelease29 mit Rückgabetyp IEnumerator<int>
        // The script copies two known release saves to a new, empty QA directory.
        Load(1);yield return 0;  // ↳ Ruft Load mit 1 auf
        Must(Slot==1&&!Store.Recovered&&V.F.Day==74&&V.S.Sites.Count==228&&V.F.Money==57.44m&&  // ↳ Prüft „Schaugarten aus 0.2.0.29“
            V.S.Water.Can==3&&V.S.Water.OpenGround==75&&V.ConsultBed(407) is {Crop:"tomato",CanPour:false}&&  // ↳ Verknüpft die Teilausdrücke mit ==
            V.ConsultBed(188) is {Crop:"tomato",Missing:2m},  // ↳ Ruft V.ConsultBed mit 188 auf
            "Schaugarten aus 0.2.0.29");  // ↳ Übergibt "Schaugarten aus 0.2.0.29"
        var glass=V.By(407)!;  // ↳ Initialisiert glass mit V.By(407)!
        World.FrameBed(glass);World.Camera(V,0,true);  // ↳ Ruft World.FrameBed mit glass auf
        Must(V.ConfirmPour(V.ConsultBed(188,1.2m)!).Ok,"Altstand pflegen");Drain();yield return 0;  // ↳ Prüft „Altstand pflegen“
        Slot=3;Must(Save(false),"Altstand separat speichern");  // ↳ Setzt Slot auf 3
        var farm=V;  // ↳ Initialisiert farm mit V
        Load(3);yield return 0;  // ↳ Ruft Load mit 3 auf
        Must(V!=farm&&!Store.Recovered&&V.F.Money==57.44m&&V.S.Water.Can==1.8m&&V.F.Find(188)!.Soil.Moisture==52&&  // ↳ Prüft „Pflege nach Formatwechsel“
            V.History(V.F.Find(188)!)?.LastWater?.Litres==1.2m,"Pflege nach Formatwechsel");  // ↳ Verknüpft die Teilausdrücke mit ==
        GD.Print("OK ALTGARTEN · Tag 74, 228 Orte, Pflege von 40 auf 52 %, 1,8 l Rest und Verlauf erneut geladen");  // ↳ Gibt "OK ALTGARTEN · Tag 74, 228 Orte… aus
        Load(2);yield return 0;  // ↳ Ruft Load mit 2 auf
        Must(Slot==2&&!Store.Recovered&&V.Selling&&V.F.Money==32&&V.Stock==1,"Marktweg aus 0.2.0.29");  // ↳ Prüft „Marktweg aus 0.2.0.29“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(!V.Selling&&V.Stock==0&&V.F.Money==43.26m&&Save(false),"Altverkauf und Speicherung");  // ↳ Prüft „Altverkauf und Speicherung“
        var sold=V;Load(2);V.Advance(20);yield return 0;  // ↳ Initialisiert sold mit V
        Must(sold!=V&&!Store.Recovered&&!V.Selling&&V.Stock==0&&V.F.Money==43.26m,"Altverkauf doppelt");  // ↳ Prüft „Altverkauf doppelt“
        GD.Print("OK WEITENTAL ALTSTAND · 0.2.0.29 · Garten gepflegt und Marktauftrag einmal abgerechnet");  // ↳ Gibt "OK WEITENTAL ALTSTAND · 0.2.0… aus
    }  // ↳ Ende von LoadRelease29

    IEnumerator<int> Play(){  // ↳ Definiert Play mit Rückgabetyp IEnumerator<int>
        if(OS.GetCmdlineUserArgs().Contains("--paketlaufzeit"))BundledRuntime();  // ↳ Ruft BundledRuntime auf, falls OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--alt29")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            using var archived=LoadRelease29();  // ↳ Initialisiert archived mit LoadRelease29()
            while(archived.MoveNext())yield return archived.Current;  // ↳ Wiederholt den Block, solange archived.MoveNext()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        yield return 0;yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        if(OS.GetCmdlineUserArgs().Contains("--resume")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            Load(3);yield return 0;  // ↳ Ruft Load mit 3 auf
            Must(V.Selling&&V.F.Money==32&&V.Stock==DataYield(),"Reise beim Laden");  // ↳ Prüft „Reise beim Laden“
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Must(V.F.Money>32&&V.Stock==0,"Zahlung");  // ↳ Prüft „Zahlung“
            decimal paid=V.F.Money;Must(Save(false),"Endstand");Load(3);V.Advance(20);  // ↳ Initialisiert paid mit V.F.Money
            Must(V.F.Money==paid&&!V.Selling&&V.Stock==0,"Doppelte Zahlung");  // ↳ Prüft „Doppelte Zahlung“
            // Exercise the same controls used by players. All slots are in the isolated QA directory.
            World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
            Hit("Karte");yield return 0;Hit("Zonen");yield return 0;Plot(0,0);yield return 0;  // ↳ Löst „Karte“ im Test aus
            Hit("Zone speichern");yield return 0;Must(V.S.Zones.Count==1,"Zonenauswahl");  // ↳ Löst „Zone speichern“ im Test aus
            Hit("Aussäen");Drain();yield return 0;Must(V.F.Tiles.Single().Crop=="radish","Gruppensaat");  // ↳ Löst „Aussäen“ im Test aus
            Hit("Bauen");yield return 0;Hit("Apfelbaum");yield return 0;  // ↳ Löst „Bauen“ im Test aus
            Plot(4,1);yield return 0;Hit("Platzieren");Drain();yield return 0;  // ↳ Ruft Plot auf
            Must(V.S.Trees.Count==1&&V.F.Money==paid-24,"Jungbaum nicht gepflanzt");  // ↳ Prüft „Jungbaum nicht gepflanzt“
            Hit("Spielstände");yield return 0;Hit("Figur anpassen");yield return 0;Hit("Bauer");yield return 0;  // ↳ Löst „Spielstände“ im Test aus
            Field.Text="Karl";Hit("Übernehmen");yield return 0;  // ↳ Setzt Field.Text auf "Karl"
            Must(V.S.Male&&V.Player.Name=="Karl","Profil");  // ↳ Prüft „Profil“
            Slot=2;Must(Save(false),"Testkopie");Load(2);yield return 0;  // ↳ Setzt Slot auf 2
            Must(V.S.Trees.Count==1&&V.S.Male&&V.S.Zones.Count==1&&V.Player.Name=="Karl","Kopie laden");  // ↳ Prüft „Kopie laden“
            decimal savedCash=V.F.Money;  // ↳ Initialisiert savedCash mit V.F.Money
            Must(Act(V.Buy("radish")),"Änderung vor Rückfrage");  // ↳ Prüft „Änderung vor Rückfrage“
            QaInput=true;  // ↳ Setzt QaInput auf true
            _Input(new InputEventKey{Keycode=Key.F9,Pressed=true});  // ↳ Ruft _Input auf
            _Input(new InputEventKey{Keycode=Key.F5,Pressed=true});  // ↳ Ruft _Input auf
            QaInput=false;yield return 0;  // ↳ Setzt QaInput auf false
            Must(ReloadPrompt&&Frozen&&V.F.Money<savedCash&&Store.Load(2).F.Money==savedCash,"F9 und Tastenschutz");  // ↳ Prüft „F9 und Tastenschutz“
            Hit("Weiterspielen");yield return 0;  // ↳ Löst „Weiterspielen“ im Test aus
            Must(!ReloadPrompt&&V.F.Money<savedCash,"Abbrechen behält die Änderung");  // ↳ Prüft „Abbrechen behält die Änderung“
            Hit("Spielstände");yield return 0;Hit("Laden 2");yield return 0;  // ↳ Löst „Spielstände“ im Test aus
            Must(ReloadPrompt&&V.F.Money<savedCash,"Aktiver Platz fragt nach");  // ↳ Prüft „Aktiver Platz fragt nach“
            Hit("Stand neu laden");yield return 0;  // ↳ Löst „Stand neu laden“ im Test aus
            Must(!ReloadPrompt&&V.F.Money==savedCash&&V.Player.Name=="Karl","Stand bewusst zurückgesetzt");  // ↳ Prüft „Stand bewusst zurückgesetzt“
            GD.Print("OK LADEN · F9 · Tastenschutz · Abbruch · bestätigtes Neuladen");  // ↳ Gibt "OK LADEN · F9 · Tastenschutz ·… aus
            Hit("Spielstände");yield return 0;Hit("Löschen 1");yield return 0;  // ↳ Löst „Spielstände“ im Test aus
            Hit("Abbrechen");yield return 0;Must(Store.Exists(1),"Abbruch");  // ↳ Löst „Abbrechen“ im Test aus
            Hit("Löschen 1");yield return 0;  // ↳ Lässt die Rückfrage im ersten Fenster offen.
            var otherStore=new ValleyStore(System.IO.Path.Combine(QaDir,"isolated"));  // ↳ Öffnet denselben Testordner unabhängig.
            otherStore.Delete(otherStore.PreviewSlot(1));  // ↳ Das zweite Fenster räumt den bisherigen Platz.
            var replacement=Valley.Create(812);otherStore.Create(1,replacement);  // ↳ Belegt denselben Platz mit einem anderen Hof.
            replacement.ToggleLights();otherStore.Save(1,replacement);  // ↳ Erzeugt zusätzlich eine eigene Sicherung.
            var fresh=otherStore.PreviewSlot(1);  // ↳ Vergleicht beide Dateien nach der alten Bestätigung.
            Hit("Dauerhaft löschen");yield return 0;  // ↳ Bestätigt die überholte Rückfrage.
            Must(!RemovePrompt&&Panel=="profiles"&&Slot==2&&otherStore.PreviewSlot(1)==fresh,"Ersetzter Platz bleibt erhalten");  // ↳ Kein Verlust, keine offene Freigabe.
            GD.Print("OK LÖSCHRÜCKFRAGE · anderer Hof mit Sicherung bleibt nach alter Bestätigung erhalten");  // ↳ Belegt den Bedienweg über die Profilansicht.
            Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;  // ↳ Löst „Löschen 1“ im Test aus
            Must(!Store.Exists(1)&&Store.Exists(2)&&Store.Exists(3)&&V.S.Male,"Spielstand löschen");  // ↳ Prüft „Spielstand löschen“
            Hit("Sicherung 3");yield return 0;  // ↳ Löst „Sicherung 3“ im Test aus
            Must(BackupPreview!=null&&Slot==2&&!Store.Exists(1),"Nur Vorschau");  // ↳ Prüft „Nur Vorschau“
            Hit("Auf Platz 1 kopieren");yield return 0;  // ↳ Löst „Auf Platz 1 kopieren“ im Test aus
            Must(BackupPreview==null&&Slot==2&&Store.Exists(1)&&V.Player.Name=="Karl","Sicherung als Kopie");  // ↳ Prüft „Sicherung als Kopie“
            Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;  // ↳ Löst „Löschen 1“ im Test aus
            V.Remember("shop/radish");V.AddNotice("Hinweis zur Hofkopie",BulletinKind.Warning,read:true);  // ↳ Beide Änderungen stehen noch vor dem regulären Speichern aus.
            Hit("Kopie 1");yield return 0;  // ↳ Löst „Kopie 1“ im Test aus
            var immediate=Store.Load(1);  // ↳ Prüft die Kopie unmittelbar vor jeder weiteren Speicherung.
            Must(immediate.HelpState.Shelf.Recent.Contains("shop/radish")&&immediate.Notices.Any(n=>n.Text=="Hinweis zur Hofkopie"),"Notizen in der ersten Kopie");  // ↳ Kein späteres Speichern darf den Test verdecken.
            Must(Slot==1&&immediate.Player.Name=="Karl"&&Store.Exists(2),"Getrennt weiterspielen");  // ↳ Prüft „Getrennt weiterspielen“
            Hit("Laden 2");yield return 0;Must(Slot==2,"Original weiterführen");  // ↳ Löst „Laden 2“ im Test aus
            Open("profiles");yield return 0;Hit("Löschen 1");yield return 0;Hit("Dauerhaft löschen");yield return 0;  // ↳ Ruft Open mit "profiles" auf
            GD.Print("OK HOFKOPIE · Vorschau, Sicherung, freier Platz, Original und Rückkehr");  // ↳ Gibt "OK HOFKOPIE · Vorschau,… aus
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Audio.UpdateSound(V,.1f,false,true);Audio.Click();  // ↳ Ruft Audio.UpdateSound auf
            Hit("Menü");yield return 0;  // ↳ Löst „Menü“ im Test aus
            Hit("Speichern und beenden");  // ↳ Löst „Speichern und beenden“ im Test aus
            Must(leaving&&Store.Load(2).Player.Name=="Karl","Beenden mit Sicherung");  // ↳ Prüft „Beenden mit Sicherung“
            GD.Print("OK BEENDEN · Ton · Speichern · Beenden");  // ↳ Gibt „OK BEENDEN · Ton · Speichern · Beenden“ aus
            GD.Print("OK ZONEN UND PROFILE · Zone · Baum · Name · Neustart · Löschen");  // ↳ Gibt "OK ZONEN UND PROFILE · Zone ·… aus
            GD.Print("OK WEITENTAL NEUSTART · Übergabe einmal · ",paid," €");  // ↳ Gibt „OK WEITENTAL NEUSTART · Übergabe einmal · “ aus
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        Must(V.S.Land.Count(p=>p.Owner==0)==1&&V.F.Money==32&&V.F.Tiles.Count==0&&V.S.Sites.Count(x=>x.Owner==0)==2,"Start");  // ↳ Prüft „Start“
        Shot("start");  // ↳ Ruft Shot mit "start" auf
        if(OS.GetCmdlineUserArgs().Contains("--tal-rueckwege")){foreach(var frame in ReturnRouteChecks())yield return frame;yield break;}  // ↳ Prüft die Rückwege und die Tastatureingabe bei großer Schrift in zwei Formaten.
        if(OS.GetCmdlineUserArgs().Contains("--tal-einstieg")){foreach(var frame in StartChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-morgen")){foreach(var frame in MorningChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-hilfeziele")){foreach(var frame in FullHelp())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-ux")){foreach(var frame in GuidanceChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-kette")){foreach(var frame in ChainChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-regen")){foreach(var frame in WetChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-frost")){foreach(var frame in FrostChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-austrieb")){foreach(var frame in LeafoutChecks())yield return frame;yield break;}  // ↳ Winterruhe und Austrieb der Obstbäume einzeln (BP-103.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-fallobst")){foreach(var frame in WindfallChecks())yield return frame;yield break;}  // ↳ Fallobst auflesen und sichten einzeln (BP-034.13).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egohaende")){foreach(var frame in EgoBodyChecks())yield return frame;yield break;}  // ↳ Prüft nur Hände und Werkzeug im Bild der Ego-Ansicht (BP-100.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egogleiten")){foreach(var frame in EgoSlideChecks())yield return frame;yield break;}  // ↳ Prüft nur das Gleiten an Kanten in der Ego-Ansicht (BP-100.06).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egohalle")){foreach(var frame in EgoHallChecks())yield return frame;yield break;}  // ↳ Prüft nur den Fachmarkt aus der Ego-Ansicht (BP-100.07).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egohof")){foreach(var frame in EgoFarmChecks())yield return frame;yield break;}  // ↳ Prüft nur den Hoftag aus der Ego-Ansicht (BP-100.03, BP-100.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egopad")){foreach(var frame in EgoPadChecks())yield return frame;yield break;}  // ↳ Prüft nur das Gamepad in der Ego-Ansicht (BP-100.08).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egozeigen")){foreach(var frame in EgoShowChecks())yield return frame;yield break;}  // ↳ Prüft nur das Zeigen in der Ego-Ansicht (BP-100.09).
        if(OS.GetCmdlineUserArgs().Contains("--tal-egomaus")){foreach(var frame in EgoLookChecks())yield return frame;yield break;}  // ↳ Prüft nur den Mausblick der Ego-Ansicht (BP-100.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-ego")){foreach(var frame in EgoChecks())yield return frame;yield break;}  // ↳ Prüft nur die Ego-Ansicht (BP-100.03).
        if(OS.GetCmdlineUserArgs().Contains("--tal-wetterstation")){foreach(var frame in SkyChecks())yield return frame;yield break;}  // ↳ Prüft nur das Fenster der Wetterstation.
        if(OS.GetCmdlineUserArgs().Contains("--tal-saattiefe")){foreach(var frame in SoilChecks())yield return frame;yield break;}  // ↳ Prüft nur Messung und Warnung zur Bodentemperatur in Saattiefe.
        if(OS.GetCmdlineUserArgs().Contains("--tal-kompostecke")){foreach(var frame in CompostKitChecks())yield return frame;yield break;}  // ↳ Prüft nur Sieb und Wurmkiste in der Kompostecke.
        if(OS.GetCmdlineUserArgs().Contains("--tal-gewaechshaus")){foreach(var frame in GlassChecks())yield return frame;yield break;}  // ↳ Prüft nur Lüftung und Schattierung im Gewächshaus.
        if(OS.GetCmdlineUserArgs().Contains("--tal-laubrahmen")){foreach(var frame in FoliageFrameChecks())yield return frame;yield break;}  // ↳ Prüft nur den Laubrahmen an den oberen Bildecken.
        if(OS.GetCmdlineUserArgs().Contains("--tal-boerse")){foreach(var frame in MarketChecks())yield return frame;yield break;}  // ↳ Prüft nur die Börse im Tal (BP-066.11).
        if(OS.GetCmdlineUserArgs().Contains("--tal-boersenanlaesse")){foreach(var frame in MarketCauseChecks())yield return frame;yield break;}  // ↳ Prüft nur die wechselnden Anlässe der Marktmeldungen (BP-066.14).
        if(OS.GetCmdlineUserArgs().Contains("--tal-weltmarkt")){foreach(var frame in WorldMarketChecks())yield return frame;yield break;}  // ↳ Prüft nur das Weltmarkt-Modul im Fenster der Börse (BP-066.12).
        if(OS.GetCmdlineUserArgs().Contains("--tal-spielleitung")){foreach(var frame in DirectorChecks())yield return frame;yield break;}  // ↳ Prüft nur die KI-Spielleitung im Dorfkalender (BP-088.03).
        if(OS.GetCmdlineUserArgs().Contains("--tal-konkurrenz")){foreach(var frame in RivalChecks())yield return frame;yield break;}  // ↳ Prüft nur das Fenster der Nachbarhöfe am Markt (BP-086.02).
        if(OS.GetCmdlineUserArgs().Contains("--tal-jahresvergleich")){foreach(var frame in YearPaperChecks())yield return frame;yield break;}  // ↳ Prüft nur die Seite „Höfe im Jahresvergleich“ im Talboten (BP-086.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-nachbarmeldungen")){foreach(var frame in NeighbourNoteChecks())yield return frame;yield break;}  // ↳ Prüft nur die wechselnden Wortlaute der Meldungen der Nachbarhöfe unter Meldungen (BP-086.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-freunde")){foreach(var frame in FriendChecks())yield return frame;yield break;}  // ↳ Prüft nur die Freundschaften im Dorf (BP-058.01).
        if(OS.GetCmdlineUserArgs().Contains("--tal-gedaechtnis")){foreach(var frame in MemoryChecks())yield return frame;yield break;}  // ↳ Prüft nur die Erinnerungen im Tal (BP-083.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-regenschatten")){foreach(var frame in RainChecks())yield return frame;yield break;}  // ↳ Prüft nur Dachmaße, Regenmesser und Regen am Ort im Hofatlas (BP-103.14).
        if(OS.GetCmdlineUserArgs().Contains("--tal-schlauchwagen")){foreach(var frame in HoseChecks())yield return frame;yield break;}  // ↳ Prüft nur Fenster, Kauf und Füllung am Beet des Schlauchwagens (BP-042.09).
        if(OS.GetCmdlineUserArgs().Contains("--tal-bentonit")){foreach(var frame in BentoniteChecks())yield return frame;yield break;}  // ↳ Prüft nur Bodenarten und Bentonit (BP-040.07).
        if(OS.GetCmdlineUserArgs().Contains("--tal-umland")){foreach(var frame in OutskirtsChecks())yield return frame;yield break;}  // ↳ Prüft nur den Streifzug in Talwald, Talbach und Talhang (BP-093.01, BP-093.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-hausbau")){foreach(var frame in HouseChecks())yield return frame;yield break;}  // ↳ Prüft nur den Hausbau für das Eigenheim (BP-021.25 bis 021.27).
        if(OS.GetCmdlineUserArgs().Contains("--tal-dachformen")){foreach(var frame in RoofChecks())yield return frame;yield break;}  // ↳ Prüft nur Dachform, Neigung und Giebel des Eigenheims (BP-021.33).
        if(OS.GetCmdlineUserArgs().Contains("--tal-einrichten")){foreach(var frame in FurnishChecks())yield return frame;yield break;}  // ↳ Prüft nur das Einrichten des Eigenheims (BP-021.28, BP-021.36).
        if(OS.GetCmdlineUserArgs().Contains("--tal-wohnen")){foreach(var frame in LivingChecks())yield return frame;yield break;}  // ↳ Prüft nur das Wohnen im Eigenheim (BP-021.41, BP-021.29, BP-021.38).
        if(OS.GetCmdlineUserArgs().Contains("--tal-landkarte")){foreach(var frame in LandMapChecks())yield return frame;foreach(var frame in RelicMapChecks())yield return frame;yield break;}  // ↳ Prüft nur die Landkarte mit Nebel und Erkunden (BP-012.01) und die Fundstellen (BP-012.02).
        if(OS.GetCmdlineUserArgs().Contains("--tal-doerfer")){foreach(var frame in TownMapChecks())yield return frame;foreach(var frame in TownWishChecks())yield return frame;yield break;}  // ↳ Prüft nur Nachbardörfer, Kleinstadt, Handelsgang und Wunsch der Woche (BP-012.03, BP-012.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-wuensche")){foreach(var frame in TownWishChecks())yield return frame;yield break;}  // ↳ Prüft nur den Wunsch der Woche in Karte und Dorfansicht (BP-012.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-aussenflaechen")){foreach(var frame in OutfieldMapChecks())yield return frame;yield break;}  // ↳ Prüft nur Kauf, Weg, Gang und Pacht der Außenflächen auf der Landkarte (BP-012.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-dorfgedaechtnis")){foreach(var frame in TownMemoryChecks())yield return frame;yield break;}  // ↳ Prüft nur das Gedächtnis der Nachbarorte in Karte und Dorfansicht (BP-012.06).
        if(OS.GetCmdlineUserArgs().Contains("--tal-fuhrmann")){foreach(var frame in TownCarterChecks())yield return frame;yield break;}  // ↳ Prüft nur den Fuhrmann in Dorfansicht, Landkarte und Hofpost (BP-012.07).
        if(OS.GetCmdlineUserArgs().Contains("--tal-welt")){foreach(var frame in WorldChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-regalblick")){  // ↳ Wählt die drei auch im Hallenlauf enthaltenen Ansichten für die gezielte Sichtprüfung aus.
            foreach(var frame in ReceivingChecks())yield return frame;  // ↳ Prüft zuerst das Einräumen der morgendlichen Lieferung.
            foreach(var frame in SeedPrintChecks())yield return frame;  // ↳ Prüft die Saatmotive im echten Produktfenster.
            foreach(var frame in DisplayGoodsChecks())yield return frame;yield break;  // ↳ Beendet die gezielte Ansicht nach den Werkzeugen und Gebinden.
        }  // ↳ Der reguläre Fachmarktlauf bleibt unabhängig erreichbar.
        if(OS.GetCmdlineUserArgs().Contains("--tal-halle")){foreach(var frame in HallChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-klang")){foreach(var frame in SoundChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-dorffest")){foreach(var frame in VillageEventChecks())yield return frame;yield break;}  // ↳ Prüft Dorfkalender und Festschmuck einzeln (BP-088.01).
        if(OS.GetCmdlineUserArgs().Contains("--tal-tagesablauf")){foreach(var frame in DayRoutineChecks())yield return frame;yield break;}  // ↳ Prüft den Tagesablauf der Dorfbewohner einzeln (BP-058.18).
        if(OS.GetCmdlineUserArgs().Contains("--tal-dorfgeschichten")){foreach(var frame in TaleChecks())yield return frame;yield break;}  // ↳ Prüft die Geschichten der Dorfbewohner im Fenster einzeln (BP-058.19).
        if(OS.GetCmdlineUserArgs().Contains("--tal-dorfprojekt")){foreach(var frame in ProjectChecks())yield return frame;yield break;}  // ↳ Prüft Fenster, Gaben und Bauten der Dorfprojekte einzeln (BP-088.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-mitmachen")){foreach(var frame in FestChecks())yield return frame;yield break;}  // ↳ Prüft Fenster, Einstiege und Gang zum Festplatz beim Mitmachen einzeln (BP-088.06).
        if(OS.GetCmdlineUserArgs().Contains("--tal-kundenstimmen")){foreach(var frame in VoiceChecks())yield return frame;yield break;}  // ↳ Prüft die Stimmen der Kundschaft an Karten, Haustür und im Dorfhandel einzeln (BP-066.13).
        if(OS.GetCmdlineUserArgs().Contains("--tal-kauf")){foreach(var frame in ShopChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-uebersicht")){foreach(var frame in OverviewChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-regeln")){foreach(var frame in RulesChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-ursachen")){foreach(var frame in CausesChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-kohlpause")){foreach(var frame in RotationChecks())yield return frame;yield break;}  // ↳ Prüft nur Beetfenster und Ursachen-Seite zur Kohlpause.
        if(OS.GetCmdlineUserArgs().Contains("--tal-qualitaet")){foreach(var frame in QualityChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(LiveModel() is {} live){foreach(var frame in MindLiveChecks(live.Port,live.Name))yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn LiveModel() is {} live
        if(OS.GetCmdlineUserArgs().Contains("--tal-mind")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in MindChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MindChecks()
            foreach(var frame in MindDeskChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MindDeskChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-vertrag")){foreach(var frame in RepaymentChecks())yield return frame;yield break;}  // ↳ Prüft die Bedingung (OS.GetCmdlineUserArgs().Contains("--tal-vertrag…
        if(OS.GetCmdlineUserArgs().Contains("--tal-uebergabe")){foreach(var frame in TakeoverChecks())yield return frame;yield break;}  // ↳ Prüft die Hofübergabe in der Hofkasse einzeln (BP-072.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-steuern")){foreach(var frame in TaxChecks())yield return frame;yield break;}  // ↳ Prüft die Steuern in der Hofkasse einzeln (BP-071.10).
        if(OS.GetCmdlineUserArgs().Contains("--tal-wildbienen")){foreach(var frame in WildBeeChecks())yield return frame;yield break;}  // ↳ Prüft die Bedingung (OS.GetCmdlineUserArgs().Contains("--tal-wildbie…
        if(OS.GetCmdlineUserArgs().Contains("--tal-imkerei")){foreach(var frame in ApiaryChecks())yield return frame;yield break;}  // ↳ Prüft die Imkerei am Bienenstand einzeln (BP-052.01).
        if(OS.GetCmdlineUserArgs().Contains("--tal-raeucherkammer")){foreach(var frame in SmokeChecks())yield return frame;yield break;}  // ↳ Prüft die Räucherkammer einzeln (BP-047.13).
        if(OS.GetCmdlineUserArgs().Contains("--tal-gestalten")){foreach(var frame in PaintChecks())yield return frame;yield break;}  // ↳ Startet die Gestaltungsprobe auch einzeln mit echtem Hof und Mausereignissen.
        if(OS.GetCmdlineUserArgs().Contains("--tal-premium")){foreach(var frame in PremiumChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-schalter")){foreach(var frame in FaceChecks())yield return frame;FaceSummary();yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-objektiv")){foreach(int frame in LensChecks())yield return frame;yield break;}  // ↳ Einzelprobe für den Bildvergleich mit derselben Kamera wie im Gesamtlauf.
        if(OS.GetCmdlineUserArgs().Contains("--tal-grafik")){foreach(var frame in GraphicsChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-freight")){foreach(var frame in FreightChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-kochplan")){  // ↳ Startet die beiden gezielten Küchenproben auf Wunsch einzeln.
            foreach(var frame in KitchenPlanChecks())yield return frame;  // ↳ Vergleicht gemeinsame Bestände für mehrere Rezepte.
            foreach(var frame in PlumKitchenChecks())yield return frame;  // ↳ Verarbeitet die eigene Zwetschgenernte in der Küche.
            yield break;  // ↳ Beendet danach den ausgewählten Prüfzweig.
        }  // ↳ Schließt den getrennten Küchenlauf ab.
        if(OS.GetCmdlineUserArgs().Contains("--tal-fruchtformen")){foreach(var frame in TreeFruitFormChecks())yield return frame;yield break;}  // ↳ Prüft Birne, Kirsche und die Fruchtformen einzeln (BP-034.03).
        if(OS.GetCmdlineUserArgs().Contains("--tal-rasen")){foreach(var frame in SwardChecks())yield return frame;yield break;}  // ↳ Grasnarbe abtragen und Rasen ansäen über den Wiesenpinsel (BP-035.05).
        if(OS.GetCmdlineUserArgs().Contains("--tal-schnittblumen")){foreach(var frame in CutFlowerChecks())yield return frame;yield break;}  // ↳ Prüft Rosen, Lilien und Wiesenblumen in Beet, Wiese, Vase, Auslage und Floristik einzeln (BP-035.04).
        if(OS.GetCmdlineUserArgs().Contains("--tal-content")){foreach(var frame in ContentChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-chronik")){foreach(var frame in ChronicleChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-fertigkeiten")){foreach(var frame in SkillChecks())yield return frame;yield break;}  // ↳ Fertigkeiten und Freischaltungen einzeln prüfen (BP-056.08, BP-094.07).
        if(OS.GetCmdlineUserArgs().Contains("--tal-personal")){foreach(var frame in StaffChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-schau")){foreach(var frame in ShowChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-jury")){foreach(var frame in JuryChecks())yield return frame;yield break;}  // ↳ Kurzlauf der Urteile der Jury bei der Dorfschau (BP-094.20)
        if(OS.GetCmdlineUserArgs().Contains("--tal-mitbewerber")){foreach(var frame in EntrantChecks())yield return frame;yield break;}  // ↳ Kurzlauf der Mitbewerber und Sonderpreise der Dorfschau (BP-094.21)
        if(OS.GetCmdlineUserArgs().Contains("--tal-warnungen")){foreach(var frame in WarningChecks())yield return frame;yield break;}  // ↳ Kurzlauf der wechselnden Einleitungen der Warnungen (BP-137.02)
        if(OS.GetCmdlineUserArgs().Contains("--tal-hinweise")){foreach(var frame in HintChecks())yield return frame;yield break;}  // ↳ Kurzlauf der wechselnden Sätze der täglichen Hinweise (BP-137.03)
        if(OS.GetCmdlineUserArgs().Contains("--tal-dorfnachrichten")){foreach(var frame in NewsChecks())yield return frame;yield break;}  // ↳ Kurzlauf der Nachrichten aus dem Dorf im Talboten und zur Wetterlage (BP-087.01, BP-087.02)
        if(OS.GetCmdlineUserArgs().Contains("--tal-lieferechos")){foreach(var frame in EchoChecks())yield return frame;yield break;}  // ↳ Kurzlauf der Echos der Lieferungen im Talboten (BP-087.03)
        if(OS.GetCmdlineUserArgs().Contains("--tal-geschichte")){foreach(var frame in StoryChecks().Concat(StoryOrderChecks()))yield return frame;yield break;}  // ↳ Prüft nur das Fenster der Talgeschichte (BP-094.14) und ihre Folge nach dem Hof (BP-094.19).
        if(OS.GetCmdlineUserArgs().Contains("--tal-jahreszeit")){foreach(var frame in SeasonChecks())yield return frame;yield break;}  // ↳ Prüft nur Karte, Talbote und Startbild (BP-103.18, BP-118.02).
        if(OS.GetCmdlineUserArgs().Contains("--tal-titel")){foreach(var frame in TitleChecks())yield return frame;yield break;}  // ↳ Prüft nur das Titelbild mit Hauptmenü (BP-006.03).
        if(OS.GetCmdlineUserArgs().Contains("--tal-lesbar")){foreach(var frame in LegibilityChecks())yield return frame;yield break;}  // ↳ Prüft nur Umbruch, Erklärungen beim Zeigen, Kompass und Zähltexte (BP-105.06).
        if(OS.GetCmdlineUserArgs().Contains("--tal-zucht")){foreach(var frame in BreedingChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-stallpflege")){foreach(var frame in CoopGearChecks())yield return frame;yield break;}  // ↳ Prüft Futterautomat, Tanktränke, Einstreu und Brutnest im Hühnerstall einzeln
        if(OS.GetCmdlineUserArgs().Contains("--tal-weide")){foreach(var frame in PastureChecks())yield return frame;yield break;}  // ↳ Prüft Offenstall, Schafe, Ziegen und ihre Erzeugnisse einzeln (BP-052.02).
        if(OS.GetCmdlineUserArgs().Contains("--tal-rassen")){foreach(var frame in BreedChecks())yield return frame;yield break;}  // ↳ Prüft die Seiten „Rassen“ in Hühnerstall und Offenstall einzeln (BP-051.03).
        if(OS.GetCmdlineUserArgs().Contains("--tal-einbauten")){foreach(var frame in FittingChecks())yield return frame;yield break;}  // ↳ Prüft Kistenregal und Traufrinne am Geräteschuppen einzeln (BP-021.32)
        if(OS.GetCmdlineUserArgs().Contains("--tal-anlaesse")){foreach(var frame in OccasionChecks())yield return frame;yield break;}  // ↳ Kurzlauf der Anlässe unter den Anfragen (BP-065.30)
        if(OS.GetCmdlineUserArgs().Contains("--tal-betrieb")){foreach(var frame in EnterpriseChecks())yield return frame;yield break;}  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-huelsen")){foreach(var frame in PodStageChecks())yield return frame;yield break;}  // ↳ Verfolgt beide Ernten von Erbsen und Buschbohnen einzeln.
        if(OS.GetCmdlineUserArgs().Contains("--tal-bauhilfe")){foreach(var frame in BuildReviewChecks())yield return frame;yield break;}  // ↳ Prüft die Bauberatung bei Bedarf einzeln im laufenden Spiel.
        if(OS.GetCmdlineUserArgs().Contains("--tal-baugebuehr")){foreach(var frame in BuildFeeChecks())yield return frame;yield break;}  // ↳ Prüft die Baugebühr weiterer Gewächshäuser einzeln im laufenden Spiel (BP-014.06).
        if(OS.GetCmdlineUserArgs().Contains("--tal-zaunlinie")){foreach(var frame in FencePanelChecks())yield return frame;yield break;}  // ↳ Wiederholt die gleiche Zaunprobe isoliert.
        if(OS.GetCmdlineUserArgs().Contains("--tal-freibau")){  // ↳ Startet die drei zusammengehörenden Bauprüfungen im Spielfenster.
            foreach(var frame in FreeBuildChecks())yield return frame;  // ↳ Bedient die freien Baukanten und Wegenden.
            foreach(var frame in LocationChecks())yield return frame;  // ↳ Prüft weiterhin die vorhandenen Winkel- und Koordinatenfelder.
            foreach(var frame in RadiusChecks())yield return frame;  // ↳ Sichert Belag und Preis der bisherigen Kreiswege.
            yield break;  // ↳ Beendet den gezielten Lauf nach der letzten Bauprobe.
        }  // ↳ Ende der gezielten Prüfung.
        if(OS.GetCmdlineUserArgs().Contains("--tal-pflanzplatz")){foreach(var frame in PlantPlaceChecks())yield return frame;yield break;}  // ↳ Startet nur die gezielte Prüfung der freien Pflanzplätze.
        if(OS.GetCmdlineUserArgs().Contains("--tal-flora")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in BotanyChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BotanyChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-teich")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in FishingChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FishingChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-zweige")){  // ↳ Die Biegung für schnelle Bildvergleiche ohne langen Ernteweg prüfen
            foreach(var frame in TwigChecks())yield return frame;  // ↳ Denselben Versuch wie im regulären Erntelauf benutzen
            yield break;  // ↳ Die Probe hat einen eigenen Hof geladen
        }  // ↳ Der vollständige Lauf bleibt unverändert
        if(OS.GetCmdlineUserArgs().Contains("--tal-ernte")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in HarvestChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus HarvestChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-werk")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in WorkChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus WorkChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-lebendig")){foreach(var frame in LifeChecks())yield return frame;yield break;}  // ↳ Prüft nur die Körpersprache der Figuren
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-bau")){  // ↳ Führt den Zweig aus, wenn pictures&&OS.GetCmdlineUserArgs()…
            foreach(var frame in BearingChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BearingChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung pictures&&OS.GetCmdlineUserArgs(…
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-punkte")){  // ↳ Führt den Zweig aus, wenn pictures&&OS.GetCmdlineUserArgs()…
            foreach(var frame in PointChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus PointChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung pictures&&OS.GetCmdlineUserArgs(…
        if(pictures&&OS.GetCmdlineUserArgs().Contains("--tal-ort")){  // ↳ Führt den Zweig aus, wenn pictures&&OS.GetCmdlineUserArgs()…
            foreach(var frame in StreetSurvey())yield return frame;  // ↳ Verarbeitet jedes frame aus StreetSurvey()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung pictures&&OS.GetCmdlineUserArgs(…
        if(pictures){  // ↳ Führt den Zweig aus, wenn pictures
            World.Focus(WorldView.Locate(V.Home)+new Vector3(0,0,.32f),12);  // ↳ Ruft World.Focus auf
            World.Pitch=.334f;World.Yaw=.41f;World.Camera(V,0,true);  // ↳ Setzt World.Pitch auf .334f
            yield return 0;yield return 0;Shot("farm-home");  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Bedingung pictures
        KeyPress(Key.C);yield return 0;yield return 0;  // ↳ Ruft KeyPress mit Key.C auf
        Must(Panel=="camera","Kameramenü");  // ↳ Prüft „Kameramenü“
        Hit("Draufsicht");yield return 0;yield return 0;  // ↳ Löst „Draufsicht“ im Test aus
        Must(World.Tilt==86&&World.Distance==49,"Ansicht von oben");  // ↳ Prüft „Ansicht von oben“
        Hit("Bodennah");yield return 0;yield return 0;  // ↳ Löst „Bodennah“ im Test aus
        Must(World.Distance==9&&Math.Abs(Mathf.RadToDeg(World.Pitch)-18)<.01f,"Bodennähe");  // ↳ Prüft „Bodennähe“
        Ui.Widget<HSlider>("view-bearing").Value=90;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>… auf 90
        Must(World.Heading==90,"Osten");  // ↳ Prüft „Osten“
        Hit("Nach Norden");  // ↳ Löst „Nach Norden“ im Test aus
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(World.Heading==0,"Norden");  // ↳ Prüft „Norden“
        Hit("Schräg");yield return 0;yield return 0;Shot("camera-panel");  // ↳ Löst „Schräg“ im Test aus
        Hit("Steuerung & Touchpad");yield return 0;  // ↳ Löst „Steuerung & Touchpad“ im Test aus
        Ui.Widget<HSlider>("view-zoom").Value=125;  // ↳ Setzt Ui.Widget<HSlider>("view-zoom"… auf 125
        Ui.Widget<CheckButton>("flip-y").ButtonPressed=true;  // ↳ Setzt Ui.Widget<CheckButton>… auf true
        Ui.Widget<CheckButton>("quick-ease").ButtonPressed=true;  // ↳ Setzt Ui.Widget<CheckButton>… auf true
        yield return 0;yield return 0;Shot("touchpad");  // ↳ Gibt 0 als nächsten Wert aus
        PersistDesk();GetDesk(DeskSlot);yield return 0;  // ↳ Ruft PersistDesk auf
        Must(Desk is {FlipY:true,ZoomRate:125,FastEase:true},"Steuerprofil sichern");  // ↳ Prüft „Steuerprofil sichern“
        Hit("Vorgaben");yield return 0;Hit("Zur Ansicht");yield return 0;  // ↳ Löst „Vorgaben“ im Test aus
        Must(Desk is {FlipY:false,ZoomRate:100,FastEase:false},"Steuerprofil rücksetzen");  // ↳ Prüft „Steuerprofil rücksetzen“
        KeyPress(Key.C);yield return 0;yield return 0;  // ↳ Ruft KeyPress mit Key.C auf
        Must(Panel==""&&World.Distance==28,"Kamera schließen");  // ↳ Prüft „Kamera schließen“
        GD.Print("OK Perspektiven · drei Ansichten, Richtungsregler, Norden und Rückkehr");  // ↳ Gibt "OK Perspektiven · drei… aus
        World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Beete");yield return 0;  // ↳ Löst „Beete“ im Test aus
        Hit("Beetgruppe");yield return 0;  // ↳ Zeigt die Anordnung der klassischen Beetgruppen.
        Hit("Rechteck");yield return 0;  // ↳ Für die Vergleichsmengen der folgenden Ernte ein klassisches Vier-Quadratmeter-Beet wählen.
        Plot(0,0);yield return 0;Hit("Beete anlegen");Drain();Must(V.F.Tiles.Count==1,"Hacke");yield return 0;  // ↳ Ruft Plot auf
        Hit("Saatgut");yield return 0;  // ↳ Löst „Saatgut“ im Test aus
        Hit("Radieschen");yield return 0;  // ↳ Löst „Radieschen“ im Test aus
        Plot(0,0);Drain();Must(V.F.Seeds["radish"]==3,"Aussaat");yield return 0;  // ↳ Ruft Plot auf
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Plot(0,0);V.Advance(.7);yield return 0;  // ↳ Ruft Plot auf
        Drain();Must(V.S.Water.Total==10,"Wasser");yield return 0;  // ↳ Ruft Drain auf
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            Hit("Ausruhen");yield return 0;  // ↳ Löst „Ausruhen“ im Test aus
            Hit("Ruhe beginnen");Drain();yield return 0;  // ↳ Löst „Ruhe beginnen“ im Test aus
        }  // ↳ Ende von Zählschleife
        Must(V.F.Tiles[0].Ready,"Wachstum");Shot("ready");  // ↳ Prüft „Wachstum“
        Hit("Ernten");yield return 0;Plot(0,0);Drain();yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Must(V.Stock==DataYield(),"Ernte");  // ↳ Prüft „Ernte“
        Hit("Handel");yield return 0;yield return 0;  // ↳ Löst „Handel“ im Test aus
        Shot("market");Hit("Zum Markt bringen");  // ↳ Ruft Shot mit "market" auf
        for(int i=0;i<600&&V.Player.Jobs.FirstOrDefault()?.Tool=="load";i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<600&&V.Player.Jobs.FirstOrDefault()?…
        V.Advance(.83);Must(V.Player.Jobs.FirstOrDefault()?.Tool=="sell"&&V.Player.Next!=null,"Auf dem Verkaufsweg");yield return 0;  // ↳ Rückt die Simulation um .83 vor
        Must(V.Selling&&V.F.Money==32,"Unterwegs");Slot=3;Must(Save(false),"Speichern");  // ↳ Prüft „Unterwegs“
        Drain();yield return 0;Must(V.F.Money>32&&V.Stock==0,"Geld");  // ↳ Ruft Drain auf
        World.Follow=false;World.Focus(WorldView.Locate(V.Market),23);World.Pitch=.53f;World.Yaw=-Mathf.Pi/2*(V.Market.Dir);yield return 0;yield return 0;  // ↳ Setzt World.Follow auf false
        Shot("village");  // ↳ Ruft Shot mit "village" auf
        Hit("Land");yield return 0;  // ↳ Löst „Land“ im Test aus
        Must(Panel=="land","Kataster");Open("");  // ↳ Prüft „Kataster“
        if(pictures){  // ↳ Führt den Zweig aus, wenn pictures
            // Exercise a garden assembled through normal paid actions only.
            World.Focus(new(0,0,0),23);World.Pitch=.72f;World.Yaw=-.2f;  // ↳ Ruft World.Focus auf
            for(int i=0;i<11;i++){  // ↳ Wiederholt den Schritt, solange i<11
                for(int n=0;n<6;n++){  // ↳ Wiederholt den Schritt, solange n<6
                    Cell at=new((n%3)*2,n/3*2);  // ↳ Initialisiert at mit eine neue Instanz mit ((n%3)*2,n/3*2)
                    if(V.At(at)==null){Must(V.Order("hoe",at).Ok,"Beet");Drain();}  // ↳ Führt den Zweig aus, wenn V.At(at)==null
                    var bed=V.F.Find(V.At(at)!.Id)!;  // ↳ Initialisiert bed mit V.F.Find(V.At(at)!.Id)!
                    if(bed.Ready){Must(V.Order("harvest",at).Ok,"Ernte");Drain();}  // ↳ Führt den Zweig aus, wenn bed.Ready
                    if(bed.Crop==""){  // ↳ Führt den Zweig aus, wenn bed.Crop==""
                        string k=n%3==0?"carrot":"radish";  // ↳ Initialisiert k mit je nach n%3==0 entweder "carrot" oder "radish"
                        if(V.F.Seeds[k]==0)Must(V.Buy(k).Ok,"Saat");  // ↳ Prüft „Saat“, falls V.F.Seeds[k]==0
                        Must(V.Order("sow",at,k).Ok,"Anbau");Drain();  // ↳ Prüft „Anbau“
                    }  // ↳ Ende von Bedingung bed.Crop==""
                    if(!V.Game.Wet(bed)){Must(V.Order("water",at).Ok,"Wasser");Drain();}  // ↳ Führt den Zweig aus, wenn !V.Game.Wet(bed)
                }  // ↳ Ende von Zählschleife
                if(i<10)foreach(var lot in V.S.Lots.ToList()){  // ↳ Führt den Zweig aus, wenn i<10
                    var offer=V.Offer(V.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert offer mit V.Offer(V.Market.Id,lot.K,lot.Q,lot.N)
                    if(offer!=null){V.Ship(offer);Drain();}  // ↳ Führt den Zweig aus, wenn offer!=null
                }  // ↳ Ende von Schleife über V.S.Lots.ToList()
                Must(V.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            }  // ↳ Ende von Zählschleife
            Must(V.Build("stand",new(-5,3)).Ok,"Hofstand");V.Build("lamp",new(-1,4));  // ↳ Prüft „Hofstand“
            for(int n=-4;n<5;n++)V.Build("path",new(n,5));  // ↳ Wiederholt den Schritt, solange n<5
            yield return 0;yield return 0;Shot("garden");  // ↳ Gibt 0 als nächsten Wert aus
            var item=V.S.Lots.First();  // ↳ Initialisiert item mit V.S.Lots.First()
            var trade=V.Offer(V.S.Sites.First(x=>x.Kind=="stand").Id,item.K,item.Q,item.N);  // ↳ Initialisiert trade mit V.Offer(V.S.Sites.First(x=>x.Kind=="stand"…
            Must(trade!=null&&V.Ship(trade).Ok,"Hofübergabe");  // ↳ Prüft „Hofübergabe“
            for(int i=0;i<2000&&V.Player.Jobs.FirstOrDefault() is {} j&&(j.Tool=="load"||V.Player.Next!=null||V.Player.At!=j.Goal);i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.Player.Jobs.FirstOrDefault() is…
            Must(V.Player.Jobs.FirstOrDefault()?.Tool=="sell","Stand erreicht");  // ↳ Prüft „Stand erreicht“
            World.Focus(new(-4,0,4),9);World.Pitch=.4f;World.Yaw=.36f;  // ↳ Ruft World.Focus auf
            yield return 0;yield return 0;Shot("sale");  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Bedingung pictures
        foreach(int frame in NewFarmChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus NewFarmChecks()
        foreach(int frame in PaintChecks())yield return frame;  // ↳ Steuert die Schleife mit int frame in PaintChecks())yield return frame;
        foreach(int frame in SwardChecks())yield return frame;  // ↳ Abtragen und Ansaat mit demselben Pinsel wie das Mähen.
        foreach(int frame in WildBeeChecks())yield return frame;  // ↳ Steuert die Schleife mit int frame in WildBeeChecks())yield return frame;
        foreach(int frame in ApiaryChecks())yield return frame;  // ↳ Prüft die Imkerei im vollständigen Ablauf.
        foreach(int frame in SmokeChecks())yield return frame;  // ↳ Prüft die Räucherkammer im vollständigen Ablauf nach der Imkerei (BP-047.13).
        foreach(int frame in RepaymentChecks())yield return frame;  // ↳ Prüft die neuen Werkzeuge auch im vollständigen Ablauf.
        foreach(int frame in TakeoverChecks())yield return frame;  // ↳ Prüft die Hofübergabe im vollständigen Ablauf.
        foreach(int frame in TaxChecks())yield return frame;  // ↳ Prüft die Steuern im vollständigen Ablauf nach der Hofübergabe (BP-071.10).
        foreach(int frame in SketchChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus SketchChecks()
        foreach(int frame in EarthChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus EarthChecks()
        foreach(int frame in InteractionChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus InteractionChecks()
        foreach(var frame in VillageChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus VillageChecks()
        foreach(var frame in HarvestChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus HarvestChecks()
        foreach(var frame in FishingChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FishingChecks()
        foreach(var frame in BotanyChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BotanyChecks()
        foreach(var frame in BreedingChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus BreedingChecks()
        foreach(var frame in CoopGearChecks())yield return frame;  // ↳ Bedient die Ausstattung des Hühnerstalls im vollständigen Ablauf
        foreach(var frame in PastureChecks())yield return frame;  // ↳ Bedient den Offenstall mit Schafen und Ziegen im vollständigen Ablauf.
        foreach(var frame in BreedChecks())yield return frame;  // ↳ Bedient die Rassenseiten beider Ställe im vollständigen Ablauf (BP-051.03).
        foreach(var frame in FittingChecks())yield return frame;  // ↳ Baut Regal und Rinne am Geräteschuppen im vollständigen Ablauf ein und wieder aus
        foreach(var frame in QualityChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus QualityChecks()
        foreach(var frame in PodStageChecks())yield return frame;  // ↳ Verfolgt den Wechsel vom ersten zum zweiten Fruchtansatz im vollständigen Ablauf.
        foreach(var frame in BuildReviewChecks())yield return frame;  // ↳ Spielt den Bauvergleich bis zur letzten Montage in jedem vollständigen Spieldurchlauf.
        foreach(var frame in BuildFeeChecks())yield return frame;  // ↳ Spielt die Baugebühr für das zweite und dritte Gewächshaus in jedem vollständigen Spieldurchlauf.
        foreach(var frame in PlantPlaceChecks())yield return frame;  // ↳ Prüft die freien Plätze auch im vollständigen Ablauf.
        foreach(var frame in ContentChecks())yield return frame;  // ↳ Prüft den Weg vom Hofatlas zur Küche.
        foreach(var frame in KitchenPlanChecks())yield return frame;  // ↳ Prüft mehrere Rezepte am selben Herd.
        foreach(var frame in PlumKitchenChecks())yield return frame;  // ↳ Prüft die Verarbeitung der Zwetschgen auch im vollständigen Ablauf.
        foreach(var frame in TreeFruitFormChecks())yield return frame;  // ↳ Prüft Fruchtformen, Birne und Kirsche auch im vollständigen Ablauf.
        foreach(var frame in CutFlowerChecks())yield return frame;  // ↳ Prüft Rosen, Lilien und Wiesenblumen auch im vollständigen Ablauf.
        foreach(var frame in FreightChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FreightChecks()
        foreach(var frame in CompostKitChecks())yield return frame;  // ↳ Prüft Sieb über der Schubkarre und Wurmkiste nach dem Komposter (BP-048.05, BP-048.03).
        foreach(var frame in MindChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MindChecks()
        foreach(var frame in MindDeskChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MindDeskChecks()
        foreach(var frame in MorningChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus MorningChecks()
        foreach(var frame in ChainChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus ChainChecks()
        foreach(var frame in WetChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus WetChecks()
        foreach(var frame in WarningChecks())yield return frame;  // ↳ Wechselnde Einleitungen der Warnungen nach den Wetterketten (BP-137.02)
        foreach(var frame in HintChecks())yield return frame;  // ↳ Wechselnde Sätze der täglichen Hinweise aus derselben Tabelle (BP-137.03)
        foreach(var frame in FrostChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FrostChecks()
        foreach(var frame in LeafoutChecks())yield return frame;  // ↳ Austrieb der Obstbäume nach der Winterruhe im vollständigen Ablauf.
        foreach(var frame in WindfallChecks())yield return frame;  // ↳ Fallobst unter dem Baum, Auflesen und Sichten im vollständigen Ablauf.
        foreach(var frame in SkyChecks())yield return frame;  // ↳ Prüft Wetterstation und Talprognose nach den Wetterketten.
        foreach(var frame in SoilChecks())yield return frame;  // ↳ Prüft die Bodentemperatur in Saattiefe nach der Wetterstation.
        foreach(var frame in GlassChecks())yield return frame;  // ↳ Prüft Lüftung und Schattierung im Gewächshaus nach der Wetterstation.
        foreach(var frame in MarketChecks())yield return frame;  // ↳ Prüft die Börse im Tal nach dem Talboten der Wetterstation.
        foreach(var frame in WorldMarketChecks())yield return frame;  // ↳ Prüft das Weltmarkt-Modul direkt nach der Börse, in deren Fenster es liegt.
        foreach(var frame in MarketCauseChecks())yield return frame;  // ↳ Prüft die wechselnden Anlässe nach Börse und Weltmarkt, deren Fenster sie mit zeigt (BP-066.14).
        foreach(var frame in DirectorChecks())yield return frame;  // ↳ Prüft die KI-Spielleitung im Dorfkalender nach der Börse (BP-088.03).
        foreach(var frame in RivalChecks())yield return frame;  // ↳ Prüft die Nachbarhöfe am Markt direkt nach der Börse, aus der ihr Verweis führt.
        foreach(var frame in YearPaperChecks())yield return frame;  // ↳ Prüft den Jahresvergleich im Talboten nach den Nachbarhöfen, zu denen sein Verweis führt (BP-086.04).
        foreach(var frame in NeighbourNoteChecks())yield return frame;  // ↳ Prüft die Meldungen der Nachbarhöfe unter Meldungen nach dem Jahresvergleich (BP-086.05).
        foreach(var frame in FriendChecks())yield return frame;  // ↳ Prüft Plaudern, Geschenke und Briefe aus dem Dorf (BP-058.01, 058.15 bis 058.17).
        foreach(var frame in MemoryChecks())yield return frame;  // ↳ Prüft die Erinnerungen im Tal mit Hofpost, Hofchronik, Freunden, Personal und Löschen (BP-083.05).
        foreach(var frame in RainChecks())yield return frame;  // ↳ Prüft Dachmaße, Regenmesser und Regen am Ort nach der Bodentemperatur (BP-103.14).
        foreach(var frame in HoseChecks())yield return frame;  // ↳ Prüft den Schlauchwagen am Brunnen nach den Regenmessern (BP-042.09).
        foreach(var frame in BentoniteChecks())yield return frame;  // ↳ Prüft Bodenarten und Bentonit nach dem Schlauchwagen (BP-040.07).
        foreach(var frame in OutskirtsChecks())yield return frame;  // ↳ Prüft den Streifzug ins Umland nach den Bodenarten (BP-093.01).
        foreach(var frame in LandMapChecks())yield return frame;  // ↳ Prüft die Landkarte nach dem Umland, aus dem ihr Verweis führt (BP-012.01).
        foreach(var frame in RelicMapChecks())yield return frame;  // ↳ Prüft die Fundstellen auf der Landkarte (BP-012.02).
        foreach(var frame in TownMapChecks())yield return frame;  // ↳ Prüft Nachbardörfer, Kleinstadt und Handelsgang auf der Landkarte (BP-012.03).
        foreach(var frame in TownWishChecks())yield return frame;  // ↳ Prüft den Wunsch der Woche in Karte und Dorfansicht (BP-012.04).
        foreach(var frame in OutfieldMapChecks())yield return frame;  // ↳ Prüft Kauf, Weg, Gang und Pacht der Außenflächen auf der Landkarte (BP-012.05).
        foreach(var frame in TownMemoryChecks())yield return frame;  // ↳ Prüft Stimmung, Satz und Preis der Nachbarorte, die sich an den Hof erinnern (BP-012.06).
        foreach(var frame in TownCarterChecks())yield return frame;  // ↳ Prüft Fuhre, Rückkehr und Karte der Hofpost des Fuhrmanns (BP-012.07).
        foreach(var frame in HouseChecks())yield return frame;  // ↳ Prüft den Hausbau nach der Landkarte (BP-021.25 bis 021.27).
        foreach(var frame in RoofChecks())yield return frame;  // ↳ Prüft danach Dachform, Neigung und Giebel (BP-021.33).
        foreach(var frame in FurnishChecks())yield return frame;  // ↳ Prüft danach das Einrichten des Eigenheims (BP-021.28, BP-021.36).
        foreach(var frame in LivingChecks())yield return frame;  // ↳ Prüft danach das Wohnen im Eigenheim (BP-021.41, BP-021.29, BP-021.38).
        foreach(var frame in GuidanceChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus GuidanceChecks()
        foreach(var frame in StartChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus StartChecks()
        foreach(var frame in WorkChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus WorkChecks()
        foreach(var frame in LifeChecks())yield return frame;  // ↳ Prüft Standbein, Gesten, Blicke, Gespräch und Wegbögen im vollständigen Ablauf
        foreach(var frame in ChronicleChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus ChronicleChecks()
        foreach(var frame in SkillChecks())yield return frame;  // ↳ Fertigkeiten und Freischaltungen gehören zum vollen Lauf.
        foreach(var frame in ShowChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus ShowChecks()
        foreach(var frame in JuryChecks())yield return frame;  // ↳ Urteile der Jury nach der Dorfschau (BP-094.20).
        foreach(var frame in EntrantChecks())yield return frame;  // ↳ Mitbewerber und Sonderpreise nach Schau und Jury (BP-094.21).
        foreach(var frame in StoryChecks())yield return frame;  // ↳ Talgeschichte nach Chronik und Dorfschau.
        foreach(var frame in StoryOrderChecks())yield return frame;  // ↳ Folge der Talgeschichte nach dem Hof (BP-094.19).
        foreach(var frame in VillageEventChecks())yield return frame;  // ↳ Dorfkalender und Festschmuck nach der Dorfschau (BP-088.01).
        foreach(var frame in DayRoutineChecks())yield return frame;  // ↳ Tagesablauf der Dorfbewohner nach dem Dorfkalender (BP-058.18).
        foreach(var frame in TaleChecks())yield return frame;  // ↳ Geschichten der Dorfbewohner im Fenster „Freunde im Dorf“ (BP-058.19).
        foreach(var frame in NewsChecks())yield return frame;  // ↳ Nachrichten aus dem Dorf nach dem Dorfkalender, weil Termine ihnen den Platz nehmen (BP-087.01, Wetterlagen BP-087.02).
        foreach(var frame in EchoChecks())yield return frame;  // ↳ Echos der Lieferungen nach den Nachrichten aus dem Dorf, deren Stelle sie einnehmen (BP-087.03).
        foreach(var frame in ProjectChecks())yield return frame;  // ↳ Dorfprojekte nach dem Dorfkalender (BP-088.05).
        foreach(var frame in FestChecks())yield return frame;  // ↳ Mitmachen beim Jahreszeitenfest nach den Dorfprojekten (BP-088.06).
        foreach(var frame in VoiceChecks())yield return frame;  // ↳ Stimmen der Kundschaft nach dem Fest, mit eigenem Hof (BP-066.13).
        foreach(var frame in SeasonChecks())yield return frame;  // ↳ Prüft den Jahreszeitenwechsel und das Startbild im vollständigen Ablauf.
        foreach(var frame in TitleChecks())yield return frame;  // ↳ Prüft das Titelbild mit Hauptmenü im vollständigen Ablauf.
        foreach(var frame in LegibilityChecks())yield return frame;  // ↳ Prüft lesbare Texte im vollständigen Ablauf.
        foreach(var frame in EnterpriseChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus EnterpriseChecks()
        foreach(var frame in OverviewChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus OverviewChecks()
        foreach(var frame in RulesChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus RulesChecks()
        foreach(var frame in CausesChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus CausesChecks()
        foreach(var frame in RotationChecks())yield return frame;  // ↳ Prüft die Kohlpause nach den Ursachen, weil sie dort als eigener Einfluss erscheint.
        foreach(var frame in WorldChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus WorldChecks()
        foreach(var frame in StaffChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus StaffChecks()
        foreach(int frame in LensChecks())yield return frame;  // ↳ Den optischen Abstand und die Bedienung auch in der Gesamtprobe prüfen.
        CameraChecks();  // ↳ Ruft CameraChecks auf
        foreach(int frame in EgoChecks())yield return frame;  // ↳ Ego-Ansicht der Hofperson (BP-100.03).
        foreach(int frame in EgoLookChecks())yield return frame;  // ↳ Mausblick mit Fadenkreuz in der Ego-Ansicht (BP-100.04).
        foreach(int frame in EgoBodyChecks())yield return frame;  // ↳ Hände und Werkzeug im Bild der Ego-Ansicht (BP-100.05).
        foreach(int frame in EgoSlideChecks())yield return frame;  // ↳ Gleiten an Kanten in der Ego-Ansicht (BP-100.06).
        foreach(int frame in EgoHallChecks())yield return frame;  // ↳ Fachmarkt aus der Ego-Ansicht (BP-100.07).
        foreach(int frame in EgoFarmChecks())yield return frame;  // ↳ Hoftag vom Beet bis zum Verkauf aus der Ego-Ansicht (BP-100.03, BP-100.04).
        foreach(int frame in EgoPadChecks())yield return frame;  // ↳ Gamepad in der Ego-Ansicht (BP-100.08).
        foreach(int frame in EgoShowChecks())yield return frame;  // ↳ Zeigen in der Ego-Ansicht (BP-100.09).
        foreach(int frame in PremiumChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus PremiumChecks()
        foreach(int frame in FaceChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus FaceChecks()
        foreach(int frame in GraphicsChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus GraphicsChecks()
        foreach(int frame in FoliageFrameChecks())yield return frame;  // ↳ Prüft den Laubrahmen nach den Grafikeinstellungen.
        foreach(int frame in SoundChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus SoundChecks()
        FaceSummary();  // ↳ Ruft FaceSummary auf
        GD.Print("OK WEITENTAL · Klickfolge · Handstart · Brunnen · Garten · Markt · Speicherung auf dem Weg");  // ↳ Gibt "OK WEITENTAL · Klickfolge ·… aus
    }  // ↳ Ende von Play
    static int DataYield()=>Valley.Content.Goods["radish"].Yield;  // ↳ DataYield liefert Valley.Content.Goods["radish"].Yield
    void TestFrame(){  // ↳ Definiert die Aktion TestFrame
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            if(Filming&&probe!=null){  // ↳ Führt den Zweig aus, wenn Filming&&probe!=null
                using var frame=GetViewport().GetTexture().GetImage();  // ↳ Initialisiert frame mit GetViewport().GetTexture().GetImage()
                Must(frame.SaveJpg(System.IO.Path.Combine(QaDir,$"{filmFrame++:D4}.jpg"),.95f)==Error.Ok,"Aufnahme speichern");  // ↳ Prüft „Aufnahme speichern“
            }  // ↳ Ende von Bedingung Filming&&probe!=null
            probe??=profiling?ProfileGame().GetEnumerator():Filming?InteractionChecks().GetEnumerator():Play();  // ↳ Setzt probe nur dann auf profiling?ProfileGame()…, wenn der Wert fehlt
            if(!probe.MoveNext()){CloseScene(0);return;}  // ↳ Führt den Zweig aus, wenn !probe.MoveNext()
            Ui.TickUi(Filming?.1f:.2f);  // ↳ Ruft Ui.TickUi mit Filming?.1f:.2f auf
            if(Draft!=null||Anchor!=null)ShowPlan();  // ↳ Ruft ShowPlan auf, falls Draft!=null||Anchor!=null
            World.Camera(V,Filming?.1f:1f/60,!profiling&&(!Filming||filmFrame<2));  // ↳ Ruft World.Camera auf
            if(marketView is {} pose)World.Eye.GlobalTransform=pose;  // ↳ Setzt World.Eye.GlobalTransform auf pose, falls marketView is {} pose
            World.Display(V,Filming?.1f:1f/60,false);Ui.QueueRedraw();  // ↳ Ruft World.Display auf
        }catch(Exception e){GD.PrintErr("FEHLER ",e.ToString());CloseScene(1);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von TestFrame
}  // ↳ Ende von Main

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    bool profiling;  // ↳ Legt profiling vom Typ bool an
    IEnumerable<int> ProfileGame(){  // ↳ Definiert ProfileGame mit Rückgabetyp IEnumerable<int>
        if(OS.GetCmdlineUserArgs().Contains("--tal-weglicht")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in GardenLightChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus GardenLightChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-reaktion")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in ResponseChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus ResponseChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-regen")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            // The dummy driver reports a square display. This camera probe
            // measures the authored 1600 × 900 frame in logical pixels.
            if(DisplayServer.GetName()=="headless"){  // ↳ Führt den Zweig aus, wenn DisplayServer.GetName()=="headless"
                GetWindow().ContentScaleAspect=Window.ContentScaleAspectEnum.Keep;  // ↳ Setzt GetWindow().ContentScaleAspect auf Window.ContentScaleAspectEnum.Keep
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                Must(GetViewport().GetVisibleRect().Size==new Vector2(1600,900),"Messfläche 1600 × 900");  // ↳ Prüft „Messfläche 1600 × 900“
            }  // ↳ Ende von Bedingung DisplayServer.GetName()=…
            foreach(var frame in RainMorningChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus RainMorningChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-details")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in DetailChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus DetailChecks()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-licht")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in VisualBenchmark())yield return frame;  // ↳ Verarbeitet jedes frame aus VisualBenchmark()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        if(OS.GetCmdlineUserArgs().Contains("--tal-ortsmessung")){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().Contains…
            foreach(var frame in MarketProfile())yield return frame;  // ↳ Verarbeitet jedes frame aus MarketProfile()
            yield break;  // ↳ Beendet die Folge
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs().Contains…
        // Real inter-frame durations. Measurement uses monotonic wall time, never simulation delta.
        for(int scene=0;scene<2;scene++){  // ↳ Wiederholt den Schritt, solange scene<2
            LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
            if(scene==1){  // ↳ Führt den Zweig aus, wenn scene==1
                EarnGarden();  // ↳ Ruft EarnGarden auf
                var lot=V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).MinBy(p=>p.Price)!;  // ↳ Initialisiert lot mit V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent…
                Must(V.BuyLand(lot.Key).Ok,"Messhof erweitern");  // ↳ Prüft „Messhof erweitern“
                Must(V.Buy("radish",6).Ok&&V.Area("sow",new(-8,0),new(2,0),"radish").Ok,"Messhof säen");Drain();  // ↳ Prüft „Messhof säen“
            }  // ↳ Ende von Bedingung scene==1
            World.Focus(new(0,0,1),30);World.Pitch=.74f;World.Yaw=0;  // ↳ Ruft World.Focus auf
            for(int i=0;i<12;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<12
            var durations=new double[100];var menu=new List<double>();  // ↳ Initialisiert durations mit new double[100]
            for(int i=0;i<durations.Length;i++){  // ↳ Wiederholt den Schritt, solange i<durations.Length
                var start=Time.GetTicksUsec();  // ↳ Initialisiert start mit Time.GetTicksUsec()
                if(i%20==0)Open("camera");  // ↳ Ruft Open mit "camera" auf, falls i%20==0
                if(i%20==10)Open("");  // ↳ Ruft Open mit "" auf, falls i%20==10
                World.Turn(3.6f,0);V.Advance(.05);  // ↳ Ruft World.Turn auf
                yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                durations[i]=(Time.GetTicksUsec()-start)/1000d;  // ↳ Setzt durations[i] auf (Time.GetTicksUsec()-start)/1000d
                if(i%20==0)menu.Add(durations[i]);  // ↳ Ergänzt durations[i] in menu, falls i%20==0
            }  // ↳ Ende von Zählschleife
            var begin=Time.GetTicksUsec();  // ↳ Initialisiert begin mit Time.GetTicksUsec()
            for(int i=0;i<500;i++)Must(V.Map.Find(V.Home.Door,V.Market.Door)!=null,"Marktweg");  // ↳ Wiederholt den Schritt, solange i<500
            double routeUs=(Time.GetTicksUsec()-begin)/500d;  // ↳ Initialisiert routeUs mit (Time.GetTicksUsec()-begin)/500d
            var bytes=ValleyStore.Encode(V);  // ↳ Initialisiert bytes mit ValleyStore.Encode(V)
            var copy=ValleyStore.Decode(bytes);begin=Time.GetTicksUsec();  // ↳ Initialisiert copy mit ValleyStore.Decode(bytes)
            for(int i=0;i<1000;i++)copy.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000
            double simUs=(Time.GetTicksUsec()-begin)/1000d;  // ↳ Initialisiert simUs mit (Time.GetTicksUsec()-begin)/1000d
            using var proc=System.Diagnostics.Process.GetCurrentProcess();  // ↳ Initialisiert proc mit System.Diagnostics.Process…
            var info=new {seed=263,parcels=V.S.Land.Count(p=>p.Owner==0),beds=V.F.Tiles.Count,sites=V.S.Sites.Count,  // ↳ Initialisiert info mit new {seed=263,parcels=V.S.Land.Count(p=>p…
                renderer=RenderingServer.GetVideoAdapterName(),width=GetViewport().GetVisibleRect().Size.X,  // ↳ Ergänzt den Wert für info
                fps=1000/durations.Average(),frameMs=durations.Average(),worstOnePercentFps=1000/durations.Max(),  // ↳ Ergänzt den Wert für info
                openCameraFrameMs=menu.Average(),routeUs,simUs,processRss=proc.WorkingSet64,saveBytes=bytes.Length,  // ↳ Ergänzt den Wert für info
                vramBytes=(long?)null,durations};  // ↳ Ergänzt den Wert für info
            System.IO.File.WriteAllText(System.IO.Path.Combine(QaDir,$"Profil-{scene}.json"),System.Text.Json.JsonSerializer.Serialize(info));  // ↳ Ruft System.IO.File.WriteAllText auf
            GD.Print($"OK Profil {scene} · {info.fps:F2} FPS · {info.frameMs:F2} ms · {info.beds} Beete · {info.processRss} B");  // ↳ Gibt $"OK Profil {scene} · {info… aus
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von ProfileGame
}  // ↳ Ende von Main
