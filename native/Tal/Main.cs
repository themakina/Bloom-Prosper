using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main:Node3D  // ↳ Definiert die Klasse Main mit Node3D
{  // ↳ Beginn von Main
    internal int IrrigationGoal=100;  // ↳ Initialisiert IrrigationGoal mit 100
    internal decimal? IrrigationLitres;  // ↳ Legt IrrigationLitres vom Typ decimal? an
    internal Valley V=null!;  // ↳ Initialisiert V mit null!
    internal WorldView World=null!;  // ↳ Initialisiert World mit null!
    internal readonly FarmAudio Audio=new();  // ↳ Initialisiert Audio mit eine neue Instanz mit ()
    internal bool Sound=true;  // ↳ Initialisiert Sound mit true
    internal readonly VisualSettings Graphics = new();  // ↳ Initialisiert Graphics mit eine neue Instanz mit ()
    internal ValleyStore Store=null!;  // ↳ Initialisiert Store mit null!
    internal Hud Ui=null!;  // ↳ Initialisiert Ui mit null!
    internal string? Sapling;  // ↳ Legt Sapling vom Typ string? an
    internal string PotKey="FL-114";  // ↳ Initialisiert PotKey mit "FL-114"
    internal string Panel="",Tool="look",Crop="radish",Plan="stand",Overlay="",Note="";  // ↳ Legt Panel, Tool, Crop, Plan, Overlay, Note vom Typ string an
    internal int Selected,PlanTurn,Moving,Speed=1,Slot=1,PendingSlot,OfferId,Amount=6;  // ↳ Legt Selected, PlanTurn, Moving, Speed, Slot, PendingSlot, OfferId, Amount vom Typ int an
    internal bool Staff,Paused,Creating,Male,RemovePrompt,ReloadPrompt,QuickCamera;  // ↳ Legt Staff, Paused, Creating, Male, RemovePrompt, ReloadPrompt, QuickCamera vom Typ bool an
    internal bool SeedWeather=true;  // ↳ Die Wetterwahl gehört bis zum Start nur zum Gründungsentwurf.
    internal float NoteTime,WakeTime;  // ↳ Legt NoteTime, WakeTime vom Typ float an
    internal Cell? Drag,Hover,PlotKey;  // ↳ Legt Drag, Hover, PlotKey vom Typ Cell? an
    internal HashSet<int> GroupIds=[];  // ↳ Initialisiert GroupIds mit []
    internal int GroupId;  // ↳ Legt GroupId vom Typ int an
    internal string GroupCrop="radish";  // ↳ Initialisiert GroupCrop mit "radish"
    internal void SelectGroup(Zone? z){  // ↳ Definiert die Aktion SelectGroup
        GroupId=z?.Id??0;GroupIds=z==null?[]:[..z.Beds];GroupCrop=z?.Crop??Crop;  // ↳ Setzt GroupId auf z?.Id oder ersatzweise 0
    }  // ↳ Ende von SelectGroup
    internal LineEdit Field=null!,Seed=null!;  // ↳ Legt Field, Seed vom Typ LineEdit an
    internal bool Testing;  // ↳ Legt Testing vom Typ bool an
    internal string QaDir="";  // ↳ Initialisiert QaDir mit ""
    bool pan,orbit,loaded,pressWorld,dirty;  // ↳ Legt pan, orbit, loaded, pressWorld, dirty vom Typ bool an
    internal ValleyStore.Overview? BackupPreview;  // ↳ Legt BackupPreview vom Typ ValleyStore.Overview? an
    internal readonly string[] SlotNames = new string[4];  // ↳ Initialisiert SlotNames mit new string[4]
    internal readonly bool[] UsedSlots = new bool[4], Copies = new bool[4];  // ↳ Legt UsedSlots, Copies vom Typ bool[] an

    readonly ValleyStore.SlotPreview?[] shownSlots = new ValleyStore.SlotPreview?[4];  // ↳ Verknüpft jede Profilzeile mit den angezeigten Dateien.
    ValleyStore.SlotPreview? pendingDeletion;  // ↳ Die offene Rückfrage behält ihre eigene Vorschau auch bei F5.

    internal string? DeletionBlock(int slot) => shownSlots[slot] is not {} preview  // ↳ Für eine Löschung müssen beide Dateien prüfbar sein.
        ? "Platz gerade nicht prüfbar. Öffne die Spielstände erneut."  // ↳ Eine fremde Schreibsperre darf nicht zum Löschen führen.
        : loaded && slot==Slot && !preview.MatchesLoaded  // ↳ Der aktive Hof zeigt die laufende Sitzung, keine fremde Neuanlage.
            ? "Dieser Platz wurde geändert. Sichere deinen Hof auf einem freien Platz oder lade den neuen Stand." : null;  // ↳ Zeigt den nächsten sicheren Schritt.

    internal void RequestDeletion(int slot)  // ↳ Merkt den Stand der Profilzeile vor der Rückfrage.
    {  // ↳ Keine erneute Vorschau nach dem Klick.
        if (DeletionBlock(slot) is {} block) { Tell(block); return; }  // ↳ Verwirft unzulässige Eingaben.
        pendingDeletion=shownSlots[slot]; PendingSlot=slot; RemovePrompt=true;  // ↳ Bindet Nummer und Kennungen gemeinsam.
    }  // ↳ Erst die nächste Bestätigung darf löschen.

    void RefreshSlots()  // ↳ Definiert die Aktion RefreshSlots
    {  // ↳ Beginn von RefreshSlots
        for (int i=1; i<=3; i++)  // ↳ Wiederholt den Schritt, solange i<=3
        {  // ↳ Beginn von Zählschleife
            shownSlots[i]=null;  // ↳ Verwirft auch bei einem Lesefehler die frühere Löschfreigabe.
            UsedSlots[i]=Store.Exists(i);  // ↳ Setzt UsedSlots[i] auf Store.Exists(i)
            Copies[i]=Store.HasBackup(i);  // ↳ Setzt Copies[i] auf Store.HasBackup(i)
            SlotNames[i]="Freier Platz";  // ↳ Setzt SlotNames[i] auf "Freier Platz"
            if (!UsedSlots[i]) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !UsedSlots[i]
            try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            {  // ↳ Beginn von geschützter Abschnitt
                var preview=Store.PreviewSlot(i);  // ↳ Liest Profil und Sicherungskennung unter derselben Sperre.
                Copies[i]=preview.Backup!=null;  // ↳ Zeigt nur die geprüfte Sicherung an.
                UsedSlots[i]=preview.Primary!=null||Copies[i];  // ↳ Erkennt eine zwischenzeitliche Löschung.
                if (!UsedSlots[i]) continue;  // ↳ Keine Rückfrage zu einem leeren Platz.
                shownSlots[i]=preview;  // ↳ Erlaubt auch das bewusste Entfernen defekter Dateien.
                if (preview.Main is not {} info)  // ↳ Die Sicherung bleibt über ihre eigene Vorschau erreichbar.
                {  // ↳ Zeigt den Unterschied zwischen einer Sicherung und ganz unlesbaren Daten.
                    SlotNames[i]=Copies[i]?"Hauptdatei nicht lesbar · Sicherung prüfen":"Nicht lesbar";  // ↳ Dateistand ist trotzdem bekannt.
                    continue;  // ↳ Es gibt keinen Namen aus der Hauptdatei.
                }  // ↳ Ende der beschädigten Hauptdatei.
                SlotNames[i]=$"{info.Name}   ·   Tag {info.Day}   ·   {Euro.Show(info.Cash)}";  // ↳ Setzt SlotNames[i] auf $"{info.Name} · Tag {info.Day} · {Euro…
            }  // ↳ Ende von geschützter Abschnitt
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
            {  // ↳ Beginn von Fehlerbehandlung
                SlotNames[i]=Copies[i]?"Hauptdatei nicht lesbar · Sicherung prüfen":"Nicht lesbar oder gerade belegt";  // ↳ Setzt SlotNames[i] auf je nach Copies[i] entweder "Hauptdatei nicht… oder "Nicht lesbar…
            }  // ↳ Ende von Fehlerbehandlung
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von RefreshSlots

    internal void PreviewBackup(int source)  // ↳ Definiert die Aktion PreviewBackup
    {  // ↳ Beginn von PreviewBackup
        try { BackupPreview=Store.Inspect(source,true); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
        { Tell("Sicherung nicht lesbar. " + e.Message); }  // ↳ Beginn von Fehlerbehandlung
    }  // ↳ Ende von PreviewBackup

    internal void CopyTo(int target)  // ↳ Definiert die Aktion CopyTo
    {  // ↳ Beginn von CopyTo
        try  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        {  // ↳ Beginn von geschützter Abschnitt
            if (BackupPreview is {} backup)  // ↳ Führt den Zweig aus, wenn BackupPreview is {} backup
            {  // ↳ Beginn von Bedingung BackupPreview is {} backup
                Store.CopyBackup(backup,target);  // ↳ Ruft Store.CopyBackup auf
                Tell($"Sicherung in Platz {target} kopiert. Dein aktiver Hof ist unverändert.");  // ↳ Ruft Tell auf
            }  // ↳ Ende von Bedingung BackupPreview is {} backup
            else  // ↳ Führt den Alternativzweig aus
            {  // ↳ Beginn von Alternativzweig
                if (!loaded) return;  // ↳ Beendet den Aufruf, falls !loaded
                V.FlushNotes();  // ↳ Übernimmt offene Leseliste und Nachrichten vor dem ersten Speichern der Kopie.
                Store.Create(target,V);  // ↳ Ruft Store.Create auf
                Slot=target;  // ↳ Setzt Slot auf target
                dirty=false;sinceSave=0;Preferences();  // ↳ Setzt dirty auf false
                Tell($"Du spielst jetzt auf Platz {target} weiter.");  // ↳ Ruft Tell auf
            }  // ↳ Ende von Alternativzweig
            Open("profiles");  // ↳ Ruft Open mit "profiles" auf
        }  // ↳ Ende von geschützter Abschnitt
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
        {  // ↳ Beginn von Fehlerbehandlung
            Open("profiles");  // ↳ Ruft Open mit "profiles" auf
            Tell("Kopie fehlgeschlagen. " + e.Message);  // ↳ Ruft Tell auf
        }  // ↳ Ende von Fehlerbehandlung
    }  // ↳ Ende von CopyTo
    float sinceSave;  // ↳ Legt sinceSave vom Typ float an
    Vector2 last;  // ↳ Legt last vom Typ Vector2 an
    int previousSignal;  // ↳ Legt previousSignal vom Typ int an
    internal bool Photo;  // ↳ Legt Photo vom Typ bool an
    internal bool Frozen=>Photo||Ui?.Examining==true||Ui?.Explaining==true||Paused||Panel is "nature" or "retreat" or "morning" or "route" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "profiles" or "day" or "help" or "graphics" or "options" or "shop" or "village" or "ledger" or "desk" or "friends" or "title";  // ↳ Frozen liefert Photo||Ui?.Examining==true||Ui?.Explaining…, auch das Titelbild hält die Zeit an.
    internal Site? Target=>Selected>0?V.By(Selected):null;  // ↳ Target liefert je nach Selected>0 entweder V.By(Selected) oder null
    internal int Density;  // ↳ Legt Density vom Typ int an
    internal static string[] CropsList=>cropKeys;  // ↳ CropsList liefert cropKeys
    static readonly string[] cropKeys=Valley.Content.Goods.Keys.Where(Valley.Content.Crop).ToArray();  // ↳ Initialisiert cropKeys mit ein Array aus Valley.Content.Goods.Keys.Where(Valley…
    internal static uint RandomSeed()=>BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4));  // ↳ RandomSeed liefert BitConverter.ToUInt32(System.Security…
    // Läuft vor dem ersten Bild und vor jedem Text: Zahlen stehen auf jedem Rechner deutsch, etwa „9,8 h“ (BP-105).
    static Main()=>Measures.UseGerman();  // ↳ Ein englisch eingestelltes Windows zeigt sonst „9.8 h“ neben „1,07 m/s“.
    public override void _Ready(){  // ↳ Definiert die Aktion _Ready
        var args=OS.GetCmdlineUserArgs();  // ↳ Initialisiert args mit OS.GetCmdlineUserArgs()
        Explanation.Keys=id=>Hud.KeyName(Shortcut(id));  // ↳ Anleitungen und Möglichkeiten nennen die unter F4 belegten Tasten (BP-105.07).
        profiling=args.Contains("--tal-bench");  // ↳ Setzt profiling auf args.Contains("--tal-bench")
        Testing=profiling||Filming||args.Contains("--tal-check")||args.Contains("--tal-view");  // ↳ Setzt Testing auf profiling||Filming||args.Contains…
        QaDir=Testing?System.Environment.GetEnvironmentVariable("BLOOM_TAL_QA")??"":"";  // ↳ Setzt QaDir auf je nach Testing entweder System.Environmen… oder ""
        if(Testing&&!System.IO.Path.IsPathFullyQualified(QaDir)){GetTree().Quit(2);return;}  // ↳ Führt den Zweig aus, wenn Testing&&!System.IO.Path…
        var folder=Testing?System.IO.Path.Combine(QaDir,"isolated"):ProjectSettings.GlobalizePath("user://Welten");  // ↳ Initialisiert folder mit je nach Testing entweder System.IO.Path… oder ProjectSettings…
        string previous=System.IO.Path.Combine(OS.GetDataDir(),"BloomAndProsper_Weitental");  // ↳ Initialisiert previous mit System.IO.Path.Combine(OS.GetDataDir()…
        string migrated=Testing?"":ValleyStore.ImportFirstRun(System.IO.Path.Combine(previous,"Welten"),folder);  // ↳ Initialisiert migrated mit je nach Testing entweder "" oder ValleyStore…
        Store=new(folder);  // ↳ Setzt Store auf eine neue Instanz mit (folder)
        if (!Testing) Graphics.Load(GraphicsPath);  // ↳ Ruft Graphics.Load mit GraphicsPath auf, falls !Testing
        else if (args.FirstOrDefault(x=>x.StartsWith("--darstellung=",StringComparison.Ordinal)) is {} token &&  // ↳ Sonst gilt die Bedingung args.FirstOrDefault(x=>x.StartsWith…
            int.TryParse(token.Split('=')[1],out int level) && (uint)level<VisualSettings.Names.Length) Graphics.Preset(level);  // ↳ Ruft int.TryParse auf
        Graphics.Apply(GetViewport(),Testing);  // ↳ Ruft Graphics.Apply auf
        AddChild(Audio);  // ↳ Hängt Audio in den Szenenbaum ein
        if(Testing||DisplayServer.GetName()!="headless")Audio.Build();  // ↳ Ruft Audio.Build auf, falls Testing||DisplayServer.GetName()!…
        var layer=new CanvasLayer();AddChild(layer);  // ↳ Initialisiert layer mit ein neues Objekt vom Typ CanvasLayer
        Ui=new(){App=this,MouseFilter=Control.MouseFilterEnum.Ignore};layer.AddChild(Ui);  // ↳ Setzt Ui auf eine neue Instanz mit ()
        Ui.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);InitDesk();  // ↳ Ruft Ui.SetAnchorsAndOffsetsPreset auf
        Field=InputBox(628,350,343,22);Seed=InputBox(628,451,343,0);  // ↳ Nur beim Welt-Seed die vollständige Eingabe statt eines abgeschnittenen Zahlenanfangs prüfen
        if(Testing){  // ↳ Führt den Zweig aus, wenn Testing
            LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Testing
        var config=new ConfigFile();  // ↳ Initialisiert config mit ein neues Objekt vom Typ ConfigFile
        bool hasProfile=config.Load("user://Auswahl.cfg")==Error.Ok;  // ↳ Initialisiert hasProfile mit config.Load("user://Auswahl.cfg")==Error…
        if(hasProfile||migrated!=""&&config.Load(System.IO.Path.Combine(previous,"Auswahl.cfg"))==Error.Ok){  // ↳ Führt den Zweig aus, wenn hasProfile||migrated!=""&&config.Load…
            Slot=Math.Clamp(config.GetValue("Hof","Slot",1).AsInt32(),1,3);  // ↳ Setzt Slot auf den begrenzten Wert aus (config.GetValue("Hof","Slot",1).AsInt32()…
            Sound=config.GetValue("Ton","aktiv",true).AsBool();  // ↳ Setzt Sound auf config.GetValue("Ton","aktiv",true).AsBool…
            Audio.Mix.Load(config);Audio.ApplyMix();  // ↳ Ruft Audio.Mix.Load mit config auf
            CameraSpeed=Math.Clamp(config.GetValue("Sicht","tempo",100).AsInt32(),30,180);  // ↳ Setzt CameraSpeed auf den begrenzten Wert aus (config.GetValue("Sicht","tempo",100)…
            QuickCamera=config.GetValue("Sicht","direkt",false).AsBool();  // ↳ Setzt QuickCamera auf config.GetValue("Sicht","direkt",false)…
        }  // ↳ Ende von Bedingung hasProfile||migrated!=""&&config…
        if(!Store.Exists(Slot))Slot=Enumerable.Range(1,3).FirstOrDefault(Store.Exists,Slot);  // ↳ Setzt Slot auf den ersten Treffer oder den Standardwert aus Enumerable.Range(1,3), falls !Store.Exists(Slot)
        if(Store.Exists(Slot)){  // ↳ Führt den Zweig aus, wenn Store.Exists(Slot)
            try{LoadWorld(Store.Load(Slot));Tell(Store.Recovered?"Sicherung wiederhergestellt.":"Willkommen zurück, "+V.S.Name+"!");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(Exception){LoadWorld(Valley.NewFarm(RandomSeed()));loaded=false;Open("profiles");Tell("Spielstand beschädigt. Bitte einen anderen Platz wählen.");}  // ↳ Behandelt Exception
        }else{  // ↳ Ende von Bedingung Store.Exists(Slot)
            LoadWorld(Valley.NewFarm(RandomSeed()));  // ↳ Ruft LoadWorld auf
            try { Store.Create(Slot,V);Preferences(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
            { loaded=false;Open("profiles");Tell("Startplatz gerade nicht verfügbar. "+e.Message); }  // ↳ Beginn von Fehlerbehandlung
        }  // ↳ Ende von Alternativzweig
        if(migrated!=""&&loaded){Tell(migrated);NoteTime=9;Preferences();}  // ↳ Führt den Zweig aus, wenn migrated!=""&&loaded
        ShowTitle();  // ↳ Zeigt vor dem geladenen Hof das Titelbild mit Hauptmenü (BP-006.03).
        GetTree().AutoAcceptQuit=false;  // ↳ Setzt GetTree().AutoAcceptQuit auf false
    }  // ↳ Ende von _Ready
    LineEdit InputBox(int x,int y,int width,int length){  // ↳ Definiert InputBox mit Rückgabetyp LineEdit
        var box=new LineEdit{Position=new(x,y),Size=new(width,48),MaxLength=length,Visible=false,Alignment=HorizontalAlignment.Center};  // ↳ Initialisiert box mit ein neues Objekt vom Typ LineEdit
        Ui.ProfileField(box);return box;  // ↳ Ruft Ui.ProfileField mit box auf
    }  // ↳ Ende von InputBox
    internal void LoadWorld(Valley v){  // ↳ Lädt den ausgewählten Hof.
        Ui.CloseStatement();  // ↳ Definiert die Aktion LoadWorld
        GardenMove=null;tableReturn=null;SitePreviewPending=false;  // ↳ Beim Hofwechsel weder Stellvorschau noch alte Rückkehrprüfung weiterverwenden.
        ForgetHouse();  // ↳ Ein Hausentwurf gehört nur zum Hof, auf dem er entstand (BP-021.25).
        if(World!=null)Ui.DropSetupChoice();  // ↳ Ein anderer oder erneut geladener Hof übernimmt keine ausstehende Profilfreigabe.
        waitingPoints=null;  // ↳ Entwürfe im Fachmarkt dürfen nie in einen geladenen oder neuen Hof gelangen.
        ClearPointSeeds();  // ↳ Übernimmt keine unbestätigten Saatpunkte in die nächste Ansicht.
        Ui.ResetGardenLimits();  // ↳ Auch beim erneuten Laden desselben Hofs beginnt der Vergleich im Spiel neu.
        Ui.ResetFreight();  // ↳ Beim Laden Rücksprünge, Angebote und Touren des alten Hofs freigeben.
        Ui.ResetNameTries();  // ↳ Auch zwei Höfe mit derselben Ausgangswelt haben getrennte Namensfolgen.
        Ui.ForgetPaint();  // ↳ Beim Laden eines Hofs beginnt die Liste bezahlter Farben leer.
        Ui.CloseCloset();  // ↳ Beim Fenster- oder Hofwechsel die Anprobe vollständig verwerfen
        Ui.CloseFence();  // ↳ Ein Ortsentwurf gehört nur zum offenen Zauninspektor.
        Ui.CloseCup();  // ↳ Beim Laden keine Tassen aus anderen Höfen bewegen.
        Ui.CloseVase();  // ↳ Eine Vasenposition ist immer an den gerade geöffneten Hof gebunden.
        Ui.CloseMark();  // ↳ Gleich nummerierte Objekte in einem anderen Hof übernehmen keinen Entwurf.
        if(World!=null)Ui.CloseStain();  // ↳ Ein unbestätigter Anstrich wechselt nie in den nächsten Spielstand.
        Meter.Clear();  // ↳ Leert Meter
        if(World!=null){Ui.OnMenuChanged();Ui.ResetToday();RemoveChild(World);World.QueueFree();}  // ↳ Führt den Zweig aus, wenn World!=null
        Ui.ResetGuide();Crop="radish";Ui.ResetBook();Selection=null;shownEarth=null;EarthQuote=null;EarthStep=2;EarthRadius=TargetLevel=0;EarthMode="raise";  // ↳ Ruft Ui.ResetGuide auf
        Sapling=null;PhaseIndex=0;Trace=TraceMode.Straight;FreeStraight=true;BendRadius=6;ReverseBend=false;Layout=PlotStyle.InkBed;InkWidth=100;InkMode="Malen";BrushRadius=0;LeaveMargin=Eraser=false;TurfMode="";Aligned=true;Density=Desk.SeedDensity(Crop);PathWidth=Bays=DepthRows=1;Fine=0;Pivot=null;turnStart=null;Across=Pavers=RaisedBeds=false;BedGap=RowGap=0;Plan="stand";PlanTurn=0;  // ↳ Setzt Sapling auf null;PhaseIndex=0;Trace=TraceMode.…
        FreshChoice=null;  // ↳ Laden übernimmt keine offene Einwilligung aus dem vorigen Hof.
        if(!Testing)v.BeginStory();  // ↳ Jeder Hof im Spiel erzählt die Talgeschichte (BP-094.14), Proben schalten sie selbst ein.
        IrrigationGoal=100;IrrigationLitres=null;ResumeDraft=null;Ui.ForgetAnnouncements();v.BeginObserving();Ui.InvalidateSearch();Station=null;Ui.Unfold();Ui.ResetPoultry();V=v;lastPreview=null;World=new(){IndividualSquare=Testing&&OS.GetCmdlineUserArgs().Contains("--tal-einzeln")};AddChild(World);World.Build(v);World.ApplyVisuals(Graphics);previousSignal=v.Signals;  // ↳ Setzt IrrigationGoal auf 100
        TerracePart=-1;  // ↳ Eine frühere Teilwahl darf nicht zur gleich nummerierten Terrasse eines anderen Hofs gehören.
        padDrag=pan=orbit=pressWorld=false;ResetDrawing();Panel="";Tool="look";Selected=Moving=UprootTarget=0;PlotKey=null;Drag=null;Staff=false;Paused=false;Overlay="";  // ↳ Setzt padDrag auf pan=orbit=pressWorld=false
        GardenPreview=false;BackupPreview=null;Creating=RemovePrompt=ReloadPrompt=false;Field.Visible=Seed.Visible=false;  // ↳ Setzt GardenPreview auf false
        WakeMinute=420;Tomorrow=true;Speed=1;sinceSave=0;loaded=true;dirty=true;NoteTime=WakeTime=0;  // ↳ Setzt WakeMinute auf 420
    }  // ↳ Ende von LoadWorld
    internal void Personal(bool create,int slot){  // ↳ Definiert die Aktion Personal
        PendingSlot=slot;Creating=create;RemovePrompt=false;Male=!create&&V.S.Male;  // ↳ Setzt PendingSlot auf slot
        if(create)SeedWeather=true;  // ↳ Jeder neue Gründungsversuch beginnt mit vergleichbarem Wetter, auch nach Abbruch.
        Field.Text=create?"Mila":V.S.Name;Seed.Text=(create?RandomSeed():V.S.Seed).ToString();  // ↳ Setzt Field.Text auf je nach create entweder "Mila" oder V.S.Name
        Field.Visible=true;Seed.Visible=create;Field.GrabFocus();Field.SelectAll();  // ↳ Setzt Field.Visible auf true
    }  // ↳ Ende von Personal
    internal void ConfirmPerson(){  // ↳ Definiert die Aktion ConfirmPerson
        string name=Valley.Clean(Field.Text);  // ↳ Initialisiert name mit Valley.Clean(Field.Text)
        if(Creating){  // ↳ Führt den Zweig aus, wenn Creating
            var key=SeedInput.Read(Seed.Text);  // ↳ Auch bei einem Klick unmittelbar nach dem Tippen den aktuellen Wert prüfen
            if(key.Error is {} problem){Tell(problem);return;}  // ↳ Vor dem Speichern beide Spielstände unverändert lassen
            if(Store.Exists(PendingSlot)){Tell("Dieser Platz ist belegt.");return;}  // ↳ Führt den Zweig aus, wenn Store.Exists(PendingSlot)
            if(loaded&&!Save(false))return;  // ↳ Beendet den Aufruf, falls loaded&&!Save(false)
            var next=Valley.NewFarm(key.Number,name,Male,SeedWeather);  // ↳ Erst bei der bestätigten Gründung übernimmt der neue Hof die Wetterregel.
            try { Store.Create(PendingSlot,next); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)  // ↳ Behandelt Exception
            { Tell("Neuer Hof konnte nicht gespeichert werden. "+e.Message);return; }  // ↳ Beginn von Fehlerbehandlung
            Slot=PendingSlot;LoadWorld(next);Preferences();  // ↳ Setzt Slot auf PendingSlot
        }else{  // ↳ Ende von Bedingung Creating
            bool changed = Male != V.S.Male;  // ↳ Initialisiert changed mit Male != V.S.Male
            V.Personalise(name, Male);  // ↳ Ruft V.Personalise auf
            if (changed) World.Redress(V);  // ↳ Ruft World.Redress mit V auf, falls changed
            Save(true);  // ↳ Speichert über Save
        }  // ↳ Ende von Alternativzweig
        Open("");  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von ConfirmPerson
    internal void Open(string which){  // ↳ Definiert die Aktion Open
        which=TitleWay(which);  // ↳ Ein Fenster aus dem Hauptmenü führt beim Schließen ins Titelbild zurück (BP-006.04).
        bool homeIn=which==HouseTool&&Panel!=HouseTool,homeOut=Panel==HouseTool&&which!=HouseTool;  // ↳ Betreten und Verlassen des Hausbaus.
        if(homeOut)CloseHouse();  // ↳ Beim Verlassen zeigt die Welt wieder das gebaute Haus, der Entwurf bleibt im Speicher.
        ClearPointSeeds();  // ↳ Übernimmt keine unbestätigten Saatpunkte in die nächste Ansicht.
        Ui.CloseCloset();  // ↳ Beim Fenster- oder Hofwechsel die Anprobe vollständig verwerfen
        Ui.CloseFence();  // ↳ Ein Ortsentwurf gehört nur zum offenen Zauninspektor.
        Ui.CloseCup();  // ↳ Beim Wechsel der Karte die Vorschau verwerfen.
        Ui.CloseVase();  // ↳ Ein Objektwechsel verwirft nur die unbestätigte Stellung.
        Ui.CloseMark();  // ↳ Auch beim direkten Wechsel zwischen zwei Inspektoren den Entwurf verwerfen.
        Ui.CloseStain();  // ↳ Auch bei direktem Wechsel zu einem anderen Inspektor verwirft der Hof die Vorschau.
        GardenPreview=false;BackupPreview=null;  // ↳ Setzt GardenPreview auf false
        pendingDeletion=null;  // ↳ Abbruch und Fensterwechsel verwerfen die Löschfreigabe.
        if(which=="profiles") RefreshSlots();  // ↳ Ruft RefreshSlots auf, falls which=="profiles"
        if(which!="")WakeTime=0;  // ↳ Setzt WakeTime auf 0, falls which!=""
        if(Panel=="camera"&&which!=Panel){Preferences();PersistDesk();}  // ↳ Führt den Zweig aus, wenn Panel=="camera"&&which!=Panel
        if(Panel=="desk"){Listening=false;PersistDesk();}  // ↳ Führt den Zweig aus, wenn Panel=="desk"
        if(Panel=="hall"&&which!=Panel)World.Centre.Mark(V.Hall,null,"");  // ↳ Ruft World.Centre.Mark auf, falls Panel=="hall"&&which!=Panel
        if(GardenMove is {} seat){  // ↳ Ein einzelner vorhandener Stuhl ist weder Bauvorlage noch fortsetzbarer Neubau.
            GardenMove=null;Anchor=null;Pivot=null;lastPreview=null;Approach=null;turnStart=null;SitePreviewPending=false;  // ↳ Keine Stellung an den nächsten Bauauftrag weitergeben.
            if(ChairFinish.Linked(Plan))Plan=seat.Previous;  // ↳ Den Möbelentwurf nicht als nächste Bauart übernehmen.
            World.Preview(null,false);  // ↳ Die Vorschau verschwindet bereits beim Verlassen der Karte.
        }  // ↳ Ein früher gemerkter regulärer Entwurf bleibt unberührt.
        if(which!=Panel){Stash();Ui.OnMenuChanged();}  // ↳ Führt den Zweig aus, wenn which!=Panel
        FreshChoice=null;  // ↳ Beim Fensterwechsel bleibt keine alte Ernteeinwilligung zurück.
        EmptyPrompt=false;UprootTarget=0;  // ↳ Setzt EmptyPrompt auf false
        if(which=="shop"&&Panel!="shop")Ui.SelectHarvest(Panel is "info" or "context"?Selected:0);  // ↳ Die Beetkultur vor dem Zurücksetzen der Auswahl an den Handel übergeben.
        if(which=="station"){Station=V.CurrentStation();Selected=Station?.Site??0;StationPower=false;}else Station=null;  // ↳ Eine neu geöffnete Regenstation beginnt beim bestätigten Wasserprogramm.
        Selection=null;UpdateEarth(null);Ui.DismissEdit();Ui.Unfold();Ui.ResetPoultry();Ui.ResetFishing();Ui.ResetSmoke();Panel=which;RemovePrompt=ReloadPrompt=false;Creating=false;PendingSlot=0;Field.Visible=Seed.Visible=false;  // ↳ Setzt Selection auf null
        ResetDrawing();padDrag=orbit=pan=false;  // ↳ Ruft ResetDrawing auf
        TerracePart=-1;  // ↳ Jede neue Objektansicht beginnt beim Ganzen, bis ausdrücklich ein Teil gewählt wird.
        if(which!="build")Moving=0;  // ↳ Setzt Moving auf 0, falls which!="build"
        if(which is not ("seeds" or "build" or "land"))Tool="look";  // ↳ Setzt Tool auf "look", falls which is not ("seeds" or "build" or…
        if(which is not ("info" or "flock" or "fishery" or "preserves" or "context" or "station"))Selected=0;  // ↳ Setzt Selected auf 0, falls which is not ("info" or "flock" or…
        if(which=="terrain")Tool="terrain";  // ↳ Setzt Tool auf "terrain", falls which=="terrain"
        if(which==HouseTool){Tool=HouseTool;if(homeIn)OpenHouse();}  // ↳ Hausbau ist Fenster und Werkzeug zugleich (BP-021.25).
        if(which=="zones"){  // ↳ Führt den Zweig aus, wenn which=="zones"
            Tool="zones";SelectGroup(V.S.Zones.FirstOrDefault());  // ↳ Setzt Tool auf "zones"
        }  // ↳ Ende von Bedingung which=="zones"
        if(which=="land"){Tool="land";Overlay="land";PlotKey=null;World.Focus(new(8,0,0),110);World.Pitch=1.5f;World.Yaw=0;}else if(Overlay=="land")Overlay="";  // ↳ Führt den Zweig aus, wenn which=="land"
        if(which=="day"&&Panel!="day")Tomorrow=true;  // ↳ Setzt Tomorrow auf true, falls which=="day"&&Panel!="day"
        if(which=="seeds")Ui.SyncSeeds();  // ↳ Ruft Ui.SyncSeeds auf, falls which=="seeds"
        if(which=="village")Ui.BrowseMarket();  // ↳ Ruft Ui.BrowseMarket auf, falls which=="village"
        if(which is "shop" or "village"){Staff=V.Shift&&V.S.Trips<4&&Staff;Amount=V.LoadLimit;}  // ↳ Führt den Zweig aus, wenn which is "shop" or "village"
        if(which!="shop")OfferId=0;  // ↳ Setzt OfferId auf 0, falls which!="shop"
    }  // ↳ Ende von Open
    internal void SwitchTool(string t){  // ↳ Definiert die Aktion SwitchTool
        if(t=="shop"){Open("shop");return;}  // ↳ Führt den Zweig aus, wenn t=="shop"
        if(t=="land"){Open(Panel=="land"?"":"land");return;}  // ↳ Führt den Zweig aus, wenn t=="land"
        Open(t=="sow"?"seeds":t=="build"?"build":t=="hoe"?"garden":t=="water"?"waterplan":"");  // ↳ Ruft Open mit t=="sow"?"seeds":t=… auf
        Tool=t;PlanTurn=Fine=0;Moving=0;Pivot=t=="build"&&Site.FreePosition(Plan)?new FinePoint(50,50):null;  // ↳ Neue Einzelbauten folgen dem Mauspunkt, bis Raster gewählt wird.
        if(t=="hoe"){Layout=PlotStyle.InkBed;InkMode="Malen";}  // ↳ Ohne Raster beginnen. Meter- und Feinraster bleiben auswählbar.
        Eraser=false;  // ↳ Setzt Eraser auf false;
    }  // ↳ Ende von SwitchTool
    internal int UprootTarget;  // ↳ Legt UprootTarget vom Typ int an
    internal bool NoteFailed;  // ↳ Legt NoteFailed vom Typ bool an
    internal int NoteSerial;  // ↳ Legt NoteSerial vom Typ int an
    internal void Tell(string value){NoteFailed=false;NoteSerial++;Note=value.Replace("Münzen","€");NoteTime=4.3f;}  // ↳ Definiert die Aktion Tell
    internal bool Act(Result r,bool log=false){V.Say(r.Message,r.Ok&&log);Tell(V.Message);NoteFailed=!r.Ok;Report(V.Message,!r.Ok,Selected);previousSignal=V.Signals;if(r.Ok){V.FlushNotes();dirty=true;ObserveHof();}return r.Ok;}  // ↳ Definiert Act mit Rückgabetyp bool
    internal void Focus(Site b){  // ↳ Definiert die Aktion Focus
        if(World.EgoFace(b)){Selected=b.Id;return;}  // ↳ In der Ego-Ansicht dreht sich der Blick zum Objekt in Sichtweite, ausgewählt wird es wie nach dem Sprung (BP-100.09).
        if(b.Kind is "pond" or "lake"){  // ↳ Führt den Zweig aus, wenn b.Kind is "pond" or "lake"
            World.Focus(WorldView.Locate(b),Math.Max(10,b.Width*1.65f));World.Pitch=.87f;  // ↳ Ruft World.Focus auf
            World.Yaw=-Mathf.DegToRad(b.Degrees)+.35f;  // ↳ Setzt World.Yaw auf -Mathf.DegToRad(b.Degrees)+.35f
        }else if(b.Grows)World.FrameBed(b);  // ↳ Ende von Bedingung b.Kind is "pond" or "lake"
        else if(b.Kind is "market" or "inn" or "house" or "hut")World.FrameSite(b);  // ↳ Sonst gilt die Bedingung b.Kind is "market" or "inn" or "house" or…
        else {World.Focus(WorldView.Locate(b),17);World.Pitch=Math.Min(World.Pitch,.84f);}  // ↳ Führt den Alternativzweig aus
        Selected=b.Id;  // ↳ Setzt Selected auf b.Id
    }  // ↳ Ende von Focus
    internal void GoHome(){if(World.EgoFace(V.Home))return;World.Focus(WorldView.Locate(V.Home)+new Vector3(3,0,4),25);World.Pitch=.78f;}  // ↳ Zeigt den Hof, in der Ego-Ansicht dreht sich nur der Blick zum Wohnhaus in Sichtweite (BP-100.09).
    internal void Overview(){World.Focus(Vector3.Zero,98);World.Pitch=1.42f;World.Yaw=0;}  // ↳ Definiert die Aktion Overview
    internal void SpeedMode(int n){if(Panel is "retreat" or "route" or "morning")return;Paused=n==0;if(n>0)Speed=n;}  // ↳ Definiert die Aktion SpeedMode
    internal void EndDay(){  // ↳ Definiert die Aktion EndDay
        if(!Act(V.StartRest(V.F.Day+(Tomorrow?1:0),WakeMinute),true))return;  // ↳ Beendet den Aufruf, falls !Act(V.StartRest(V.F.Day+(Tomorrow?1:0)…
        Open("");Paused=false;pressWorld=false;Drag=null;Save(false);  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von EndDay
    internal void Preferences(){  // ↳ Definiert die Aktion Preferences
        if(Testing)return;  // ↳ Beendet den Aufruf, falls Testing
        var cfg=new ConfigFile();cfg.SetValue("Hof","Slot",Slot);cfg.SetValue("Sicht","direkt",QuickCamera);  // ↳ Initialisiert cfg mit ein neues Objekt vom Typ ConfigFile
        cfg.SetValue("Ton","aktiv",Sound);cfg.SetValue("Sicht","tempo",CameraSpeed);  // ↳ Ruft cfg.SetValue auf
        Audio.Mix.Store(cfg);  // ↳ Ruft Audio.Mix.Store mit cfg auf
        cfg.Save("user://Auswahl.cfg");  // ↳ Speichert über cfg.Save
    }  // ↳ Ende von Preferences
    internal bool Save(bool announce=true){  // ↳ Definiert Save mit Rückgabetyp bool
        if(!loaded)return false;  // ↳ Liefert false, falls !loaded
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            V.FlushNotes();Store.Save(Slot,V);Preferences();  // ↳ Ruft V.FlushNotes auf
            if(Panel=="profiles")RefreshSlots();  // ↳ Ruft RefreshSlots auf, falls Panel=="profiles"
            dirty=false;sinceSave=0;  // ↳ Setzt dirty auf false
            if(announce)Tell("Spielstand gespeichert.");  // ↳ Ruft Tell auf, falls announce
            return true;  // ↳ Liefert true
        }catch(Exception e){GD.Print("Save: ",e.Message);Tell("Speichern fehlgeschlagen. "+e.Message);return false;}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Save
    internal void RequestLoad(int slot){  // ↳ Definiert die Aktion RequestLoad
        if(!loaded||slot!=Slot){Load(slot,true);return;}  // ↳ Führt den Zweig aus, wenn !loaded||slot!=Slot
        Open("profiles");ReloadPrompt=true;  // ↳ Ruft Open mit "profiles" auf
    }  // ↳ Ende von RequestLoad
    internal void Load(int slot,bool switching=false){  // ↳ Definiert die Aktion Load
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            if(switching&&loaded&&Slot!=slot&&!Save(false))return;  // ↳ Beendet den Aufruf, falls switching&&loaded&&Slot!=slot&&!Save…
            var v=Store.Load(slot);Slot=slot;LoadWorld(v);Preferences();  // ↳ Initialisiert v mit Store.Load(slot)
            Tell(Store.Recovered?"Sicherung wiederhergestellt.":"Spielstand geladen.");  // ↳ Ruft Tell auf
        }catch(Exception e){Tell("Laden fehlgeschlagen. "+e.Message);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Load
    internal void DeleteSlot(){  // ↳ Definiert die Aktion DeleteSlot
        if(Panel!="profiles"||!RemovePrompt||pendingDeletion is not {} preview||PendingSlot!=preview.Slot)return;  // ↳ Verlangt die passende offene Rückfrage.
        int k=preview.Slot;  // ↳ Nutzt nur den bestätigten Platz.
        pendingDeletion=null;RemovePrompt=false;  // ↳ Die Freigabe gilt auch im Fehlerfall nur einmal.
        try{  // ↳ Der Speicher prüft die Kennungen unter der Platzsperre.
            Store.Delete(preview);  // ↳ Erst nach Erfolg darf die Sitzung wechseln.
            if(k==Slot){  // ↳ Führt den Zweig aus, wenn k==Slot
                loaded=false;  // ↳ Setzt loaded auf false
                int next=Enumerable.Range(1,3).FirstOrDefault(s=>Store.Exists(s));  // ↳ Initialisiert next mit den ersten Treffer oder den Standardwert aus Enumerable.Range(1,3)
                if(next!=0)Load(next);else{Open("profiles");Personal(true,k);}  // ↳ Ruft Load mit next auf, falls next!=0
            }  // ↳ Ende von Bedingung k==Slot
            if(Panel=="profiles")RefreshSlots();  // ↳ Ruft RefreshSlots auf, falls Panel=="profiles"
            Tell($"Spielstand {k} und Sicherung gelöscht.");  // ↳ Ruft Tell auf
        }catch(Exception e){Open("profiles");Tell("Löschen fehlgeschlagen. "+e.Message);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von DeleteSlot
    internal bool MustChoose=>!loaded;  // ↳ MustChoose liefert !loaded
    bool leaving;  // ↳ Legt leaving vom Typ bool an
    ulong quitAt;  // ↳ Legt quitAt vom Typ ulong an
    long firstEmptyFrame=-1;  // ↳ Initialisiert firstEmptyFrame mit -1
    int bufferedFrames;  // ↳ Legt bufferedFrames vom Typ int an
    long workerFence=-1;  // ↳ Initialisiert workerFence mit -1
    int exitCode;  // ↳ Legt exitCode vom Typ int an
    internal void Exit(){  // ↳ Definiert die Aktion Exit
        if(leaving||loaded&&!Save(false))return;  // ↳ Beendet den Aufruf, falls leaving||loaded&&!Save(false)
        CloseScene(0);  // ↳ Ruft CloseScene mit 0 auf
    }  // ↳ Ende von Exit
    void CloseScene(int code){  // ↳ Definiert die Aktion CloseScene
        if(leaving)return;  // ↳ Beendet den Aufruf, falls leaving
        loaded=false;leaving=true;exitCode=code;  // ↳ Setzt loaded auf false
        SetProcessInput(false);  // ↳ Ruft SetProcessInput mit false auf
        Ui.Hide();  // ↳ Ruft Ui.Hide auf
        Ui.OnMenuChanged();  // ↳ Ruft Ui.OnMenuChanged auf
        Audio.Shutdown();  // ↳ Ruft Audio.Shutdown auf
        // Drain the 3D scene while the rendering server is still processing frames.
        // On Mobile, disposing a full garden during SceneTree teardown can stall exit.
        World.QueueFree();  // ↳ Merkt World zum Freigeben vor
        // The mixer consumes buffers in wall time even when simulated frames are accelerated.
        quitAt=Time.GetTicksMsec()+180;  // ↳ Setzt quitAt auf Time.GetTicksMsec()+180
    }  // ↳ Ende von CloseScene
    void FinishExit()  // ↳ Definiert die Aktion FinishExit
    {  // ↳ Beginn von FinishExit
        // A time interval alone cannot drain frames still referencing the garden
        // when the driver is compiling pipelines. Start counting after deletion.
        if(IsInstanceValid(World))return;  // ↳ Beendet den Aufruf, falls IsInstanceValid(World)
        long drawn=Engine.GetFramesDrawn();  // ↳ Initialisiert drawn mit Engine.GetFramesDrawn()
        if(firstEmptyFrame<0){  // ↳ Führt den Zweig aus, wenn firstEmptyFrame<0
            firstEmptyFrame=drawn;  // ↳ Setzt firstEmptyFrame auf drawn
            if(RenderingServer.GetRenderingDevice() is {} device)  // ↳ Setzt bufferedFrames auf (int)device.GetFrameDelay(), falls RenderingServer.GetRenderingDevice() is…
                bufferedFrames=(int)device.GetFrameDelay();  // ↳ Setzt bufferedFrames auf (int)device.GetFrameDelay()
        }  // ↳ Ende von Bedingung firstEmptyFrame<0
        ulong now=Time.GetTicksMsec();  // ↳ Initialisiert now mit Time.GetTicksMsec()
        if(now<quitAt)return;  // ↳ Beendet den Aufruf, falls now<quitAt
        if(bufferedFrames>0){  // ↳ Führt den Zweig aus, wenn bufferedFrames>0
            // A minimized window can stop drawing. In either case flush once on
            // the main thread while the rendering server can still service work.
            if(drawn-firstEmptyFrame<bufferedFrames&&now-quitAt<900)return;  // ↳ Beendet den Aufruf, falls drawn-firstEmptyFrame<bufferedFrames&&no…
            if(workerFence<0){  // ↳ Führt den Zweig aus, wenn workerFence<0
                RenderingServer.ForceSync();  // ↳ Ruft RenderingServer.ForceSync auf
                // ForceSync only drains the rendering server. A new light can
                // still have low-priority pipeline jobs in Godot's worker pool.
                // Queue behind them and keep processing frames in the meantime.
                workerFence=WorkerThreadPool.AddTask(Callable.From(static ()=>{}),false,"Grafik abschließen");  // ↳ Setzt workerFence auf WorkerThreadPool.AddTask(Callable.From…
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung workerFence<0
            if(!WorkerThreadPool.IsTaskCompleted(workerFence))return;  // ↳ Beendet den Aufruf, falls !WorkerThreadPool.IsTaskCompleted…
            WorkerThreadPool.WaitForTaskCompletion(workerFence);  // ↳ Ruft WorkerThreadPool.WaitForTaskCompletion mit workerFence auf
            if(Testing&&profiling)  // ↳ Gibt $"OK GRAFIKENDE · Szene entladen… aus, falls Testing&&profiling
                GD.Print($"OK GRAFIKENDE · Szene entladen, {bufferedFrames} gepufferte Bilder, {drawn-firstEmptyFrame} weitere Bilder, Grafik und Arbeitswarteschlange synchronisiert");  // ↳ Gibt $"OK GRAFIKENDE · Szene entladen… aus
        }  // ↳ Ende von Bedingung bufferedFrames>0
        GetTree().Quit(exitCode);  // ↳ Ruft GetTree().Quit mit exitCode auf
    }  // ↳ Ende von FinishExit
    public override void _Notification(int what){  // ↳ Definiert die Aktion _Notification
        if(what==NotificationWMCloseRequest&&!Testing)Exit();  // ↳ Ruft Exit auf, falls what==NotificationWMCloseRequest&&!Testi…
        if(what==NotificationWMWindowFocusOut&&loaded&&!Testing){  // ↳ Beim Verlassen des Spielfensters laufende Eingaben beenden und pausieren.
            padDrag=pan=orbit=false;  // ↳ Kamerabewegungen dürfen nach der Rückkehr nicht fortlaufen.
            if(siteDrag!=null)EndSiteDrag(false);  // ↳ Während des Ziehens zum letzten gewählten Standort zurückkehren.
            else if(turnStart!=null)EndTurn(false);  // ↳ Eine begonnene Drehung zurücknehmen.
            else if(Nodes)DropPoint(false);  // ↳ Einen gegriffenen Stützpunkt loslassen.
            else if(Brush&&pressWorld)AbortBrush();  // ↳ Eine unvollständige Pinselspur abbrechen.
            else if(!Brush){  // ↳ Sonstige angefangene Gesten wie bisher verwerfen.
                var keep=Panel=="build"&&FreeLocation?Anchor:null;  // ↳ Ein bereits gesetzter freier Entwurf ist keine laufende Geste.
                ResetDrawing();Anchor=keep;  // ↳ Spätes Loslassen ignorieren und die Mitte mit unverändertem Zentimeterversatz erhalten.
            }  // ↳ Ende der Eingaberücknahme.
            Paused=true;  // ↳ Die Hofzeit erst nach bewusster Fortsetzung weiterlaufen lassen.
        }  // ↳ Ende der Behandlung des Fokusverlusts.
    }  // ↳ Ende von _Notification
    // Spielminuten je Sekunde beim Ausruhen: im Haus 300, auf dem Heimweg 8, wie vor den längeren Tagen.
    const double SleepPace=300,RestPace=8;  // ↳ Legt SleepPace, RestPace vom Typ double an
    void Simulate(float dt){  // ↳ Definiert die Aktion Simulate
        // Nach der Betriebsaufgabe steht die Zeit still. Es bleiben Laden oder ein neues Spiel.
        if(V.FarmClosed){  // ↳ Führt den Zweig aus, wenn V.FarmClosed
            if(Panel!="profiles"&&!Photo){Open("profiles");Tell(V.CreditWarning(true)??"Der Hof ist aufgegeben.");}  // ↳ Führt den Zweig aus, wenn Panel!="profiles"&&!Photo
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung V.FarmClosed
        if(Frozen)return;  // ↳ Beendet den Aufruf, falls Frozen
        int day=V.F.Day;  // ↳ Initialisiert day mit V.F.Day
        bool resting=V.Resting;  // ↳ Initialisiert resting mit V.Resting
        // Ausruhen läuft in festen Spielminuten je Sekunde, unabhängig von der Tageslänge.
        var beforeWork=V.WorkReceipts;  // ↳ Nur die Abschlüsse dieses Bildes melden.
        V.Advance(dt*(V.Sleeping?SleepPace/Valley.ClockRate:resting?RestPace/Valley.ClockRate:Speed));dirty=true;  // ↳ Rückt die Simulation um dt*(V.Sleeping?SleepPace/Valley… vor
        if(resting&&!V.Resting){  // ↳ Führt den Zweig aus, wenn resting&&!V.Resting
            WakeTime=12;  // ↳ Setzt WakeTime auf 12
            if(Sound)Audio.Morning();  // ↳ Ruft Audio.Morning auf, falls Sound
        }  // ↳ Ende von Bedingung resting&&!V.Resting
        var completed=V.WorkReceipts;  // ↳ Ein schneller Zeitlauf kann mehrere Handgriffe zusammenfassen.
        bool signal=V.Signals!=previousSignal;  // ↳ Bestehende Meldungen samt Protokoll unverändert weiterreichen.
        if(signal||completed!=beforeWork){  // ↳ Auch eine stille Buchung erhält eine sichtbare Bestätigung.
            string notice=signal?V.Message:"";  // ↳ Keine alte Meldung mit einem neuen Abschluss verknüpfen.
            if(completed!=beforeWork){  // ↳ Nur bei tatsächlichen Abschlüssen eine Liste anlegen.
                List<string> labels=[];  // ↳ Jede Art erscheint höchstens einmal pro Bild.
                if(completed.Fresh!=beforeWork.Fresh)labels.Add("Frisch geerntet");  // ↳ Direkte Abgrenzung zur Saatgewinnung.
                if(completed.Seed!=beforeWork.Seed)labels.Add("Saat gewonnen");  // ↳ Erst nach Eintrag in die Saatgutbank.
                if(completed.Sale!=beforeWork.Sale)labels.Add("Verkauft");  // ↳ Erst beim bezahlten Wechsel der Ware.
                if(notice!="")labels.Add(notice);  // ↳ Originalmeldung und Zahlen bleiben erhalten.
                notice=string.Join(" · ",labels);  // ↳ Auch bei stummem Spiel und ohne Animation lesbar.
            }  // ↳ Ende der sichtbaren Bestätigung.
            previousSignal=V.Signals;Tell(notice);  // ↳ Die übliche Meldungsfläche und Anzeigedauer beibehalten.
            if(signal)Report(V.Message,false,0);  // ↳ Nur die ursprüngliche Meldung ins Hofbuch übernehmen.
        }  // ↳ Ende der Meldung dieses Zeitschritts.
        ObserveHof();  // ↳ Ruft ObserveHof auf
        if(!Testing&&(V.F.Day!=day||resting&&!V.Resting))Save(false);  // ↳ Speichert über Save, falls !Testing&&(V.F.Day!=day||resting&&!V…
    }  // ↳ Ende von Simulate
    // Tasten, Sticks und Trigger lenken die Kamera nur ohne Ruhepause, Erklärung, gefangene Kamera, Drehgriff, Menüauswahl,
    // Eingabefeld und ohne Fenster, das den Hof verdeckt, nie unter dem Titelbild. Ein Zug mit der Maus hält die Kamera an,
    // ein mit A des Gamepads begonnener Zug nicht: Dort bewegt erst die Kamera das Fadenkreuz über den Boden (BP-100.08).
    internal bool SteerFree=>!V.Resting&&!Ui.Explaining&&!Ui.CameraCaptured&&(!pressWorld||PadStroke)&&turnStart==null&&grab==null&&!Ui.HasCursor&&!Ui.Editing&&!Field.Visible&&Panel is not ("nature" or "profiles" or "help" or "graphics" or "options" or "day" or "shop" or "village" or "ledger" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "desk" or "title");  // ↳ Während eines Gamepadzugs bleibt die Kamera beweglich, beim Mauszug nicht.
    public override void _Process(double delta){  // ↳ Definiert die Aktion _Process
        if(leaving){  // ↳ Führt den Zweig aus, wenn leaving
            FinishExit();  // ↳ Ruft FinishExit auf
            if(Testing)OS.DelayMsec(4);  // ↳ Ruft OS.DelayMsec mit 4 auf, falls Testing
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung leaving
        if(V==null)return;  // ↳ Beendet den Aufruf, falls V==null
        if(V.S.Intelligence!=null&&V.Brain.Queued!=0)V.Brain.ProcessNotices();  // ↳ Ruft V.Brain.ProcessNotices auf, falls V.S.Intelligence!=null&&V.Brain.Queued!…
        Ui.PollTalk();  // ↳ Ruft Ui.PollTalk auf
        UpdateEgoLook();  // ↳ Fängt den Zeiger im Mausblick der Ego-Ansicht oder gibt ihn frei (BP-100.04).
        WorldTick();  // ↳ Weltmarkt-Modul (BP-066.12): beendeten Abruf übernehmen, neuere Zahlen an den Hof geben, fälligen Abruf starten.
        if(Testing){TestFrame();return;}  // ↳ Führt den Zweig aus, wenn Testing
        Meter.Frame();  // ↳ Ruft Meter.Frame auf
        float dt=Math.Min(.24f,(float)delta);Ui.TickUi(dt);  // ↳ Initialisiert dt mit den kleineren Wert aus (.24f,(float)delta)
        if(SteerFree){  // ↳ Tasten, Sticks und Trigger lenken die Kamera nur, wenn SteerFree es zulässt.
            int Axis(Key a,Key b)=>(Input.IsKeyPressed(a)?1:0)-(Input.IsKeyPressed(b)?1:0);  // ↳ Definiert die lokale Funktion Axis
            if(!Input.IsKeyPressed(Key.Ctrl)&&!Input.IsKeyPressed(Key.Alt)&&!Input.IsKeyPressed(Key.Meta)){  // ↳ Führt den Zweig aus, wenn !Input.IsKeyPressed(Key.Ctrl)&&!Input…
                var axis=new Vector2(Axis(Shortcut("right"),Shortcut("left")),Axis(Shortcut("down"),Shortcut("up")));  // ↳ Initialisiert axis mit ein neues Objekt vom Typ Vector2
                World.Move(PadMove(axis),dt*Desk.Travel*.01f);  // ↳ Der linke Stick eines Gamepads geht in der Ego-Ansicht mit und schiebt in der Hofansicht die Kamera (BP-100.08).
                if(World.EgoNote!=""){Tell(World.EgoNote);World.EgoNote="";}  // ↳ Nennt einmal den Grund, wenn die Ego-Ansicht keinen Schritt annimmt (BP-100.03).
                RotateInput(Axis(Shortcut("ccw"),Shortcut("cw"))*dt*92,Axis(Shortcut("rise"),Shortcut("lower"))*dt*57*(World.Ego?-1:1));  // ↳ In der Ego-Ansicht hebt Pfeil oben den Blick wie bei einem eigenen Kopf.
                PadLook(dt);  // ↳ Der rechte Stick lenkt den Blick in der Ego-Ansicht und dreht und neigt die Hofansicht (BP-100.08).
                int zoom=Axis(Shortcut("in"),Shortcut("out"));  // ↳ Initialisiert zoom mit Axis(Shortcut("in"),Shortcut("out"))
                if(zoom!=0)World.Zoom(GetViewport().GetVisibleRect().Size*.5f,MathF.Exp(-dt*zoom*ZoomScale*1.65f));  // ↳ Ruft World.Zoom auf, falls zoom!=0
                PadZoom(dt);  // ↳ Die Trigger zoomen in der Hofansicht zur Bildmitte (BP-100.08).
            }  // ↳ Ende von Bedingung !Input.IsKeyPressed(Key.Ctrl…
        }  // ↳ Ende von Bedingung !V.Resting&&!Ui.Explaining&&!Ui…
        Simulate(dt);  // ↳ Ruft Simulate mit dt auf
        World.RapidEase=Desk.FastEase;World.Camera(V,dt,QuickCamera||Desk.Still);  // ↳ Setzt World.RapidEase auf Desk.FastEase
        World.Display(V,dt,Frozen);  // ↳ Ruft World.Display auf
        Audio.UpdateSound(V,dt,Frozen,Sound,World.Look);  // ↳ Ruft Audio.UpdateSound auf
        if(!orbit&&!padDrag&&!pan){  // ↳ Wertet den Zeiger für die Umrandung nur einmal aus.
            var pointer=AimPoint;  // ↳ Die Vorschau folgt der aktuellen Kamera, im Mausblick und beim Zielen mit dem Gamepad in beiden Ansichten dem Fadenkreuz.
            if(PointSeedsActive)Hover=TargetCell(pointer,"look",out SeedHoverSite);  // ↳ Behält neben der Zelle den tatsächlichen Beetrand unter dem Zeiger.
            else Hover=BuildingHover(pointer);  // ↳ Die übrigen Werkzeuge behalten ihre bisherige Vorschau.
            if(Tool=="sow"&&!PointSeedsActive&&Drag==null&&Hover is {} meter)Hover=DirectPlot(pointer,meter);  // ↳ Zeigt die Saatvorschau am getroffenen Beet, nie an dessen Nachbarobjekt.
            PadFollow();  // ↳ Hält A einen Zug, folgt der Strich der Bildmitte, während die Sticks die Kamera bewegen (BP-100.08).
        }  // ↳ Prüft die Bedingung (!orbit&&!padDrag&&!pan)Hover=BuildingHover(GetV…
        ShowPlan();NoteTime-=dt;if(!Frozen)WakeTime=Math.Max(0,WakeTime-dt);  // ↳ Ruft ShowPlan auf
        if(V.Signals!=previousSignal){previousSignal=V.Signals;Tell(V.Message);Report(V.Message,false,0);ObserveHof();}  // ↳ Führt den Zweig aus, wenn V.Signals!=previousSignal
        sinceSave+=dt;  // ↳ Ergänzt sinceSave um dt
        if(dirty&&Panel!="profiles"&&sinceSave>60){sinceSave=0;Save(false);}  // ↳ Führt den Zweig aus, wenn dirty&&Panel!="profiles"&&sinceSave>60
        Ui.QueueRedraw();  // ↳ Ruft Ui.QueueRedraw auf
    }  // ↳ Ende von _Process
    (int rev,Site site,int moving,decimal money,bool busy,int traffic)? lastPreview;  // ↳ Legt lastPreview vom Typ (int rev,Site site,int moving,decimal… an
    Result lastValidation;  // ↳ Legt lastValidation vom Typ Result an
    internal Result SiteCheck(Site b){  // ↳ Definiert SiteCheck mit Rückgabetyp Result
        int traffic=0;  // ↳ Initialisiert traffic mit 0
        foreach(var a in V.S.People)traffic=HashCode.Combine(traffic,a.At,a.Next,a.Jobs.Count);  // ↳ Verarbeitet jedes a aus V.S.People
        var key=(V.Revision,b,Moving,V.F.Money,V.Busy,traffic);  // ↳ Initialisiert key mit (V.Revision,b,Moving,V.F.Money,V.Busy…
        if(lastPreview!=key){  // ↳ Die Mausvorschau und das Seitenfenster teilen sich die Standortprüfung.
            if(ChairFinish.Linked(b.Kind)){  // ↳ Stühle und Schirme werden als eigene Stücke der vorhandenen Terrasse geprüft.
                Approach=null;  // ↳ Keine Weglinie eines vorherigen Gebäudes übernehmen.
                lastValidation=GardenMove is {} seat?V.SurveyGardenFurniture(seat.Table,seat.Number,b):Result.No("Wähle das Möbel erneut.");  // ↳ Zuordnung zum Tisch und Standort gemeinsam prüfen.
            }else lastValidation=V.Survey(b,Moving,true,Site.Rotatable(b.Kind),out Approach);  // ↳ Andere Bauwerke behalten Preis und Zugangsprüfung.
            lastPreview=key;  // ↳ Beim nächsten Standort oder Weltwechsel wird erneut geprüft.
        }  // ↳ Ende der gemeinsamen Standortprüfung.
        return lastValidation;  // ↳ Liefert lastValidation
    }  // ↳ Ende von SiteCheck
    bool possible;  // ↳ Legt possible vom Typ bool an
    internal void RefreshSite(){lastPreview=null;ShowPlan();}  // ↳ Definiert die Aktion RefreshSite
    internal void ShowPlan(){  // ↳ Definiert die Aktion ShowPlan
        if(Tool==HouseTool){  // ↳ Der Hausbau zeigt seinen Entwurf statt einer Bauvorschau.
            if(!orbit&&!padDrag&&!pan)AimHouse(EgoLook||PadAim?EgoCentre:GetViewport().GetMousePosition());  // ↳ Ziel unter dem Zeiger, nicht während einer Kamerabewegung.
            World.ShowHomeDraft(HouseShown,HouseShownView,HouseCut);World.Preview(null,false);lastPreview=null;return;  // ↳ Entwurf samt laufendem Zug in der Welt, bis zum gewählten Geschoss.
        }  // ↳ Ende des Hausbaus.
        if(Tool=="terrain"){  // ↳ Führt den Zweig aus, wenn Tool=="terrain"
            EarthPlan? proposed=Selection;  // ↳ Initialisiert proposed mit Selection
            if(Hover is Cell h&&!Ui.Covered(AimPoint)&&(Drag!=null||Selection==null))  // ↳ Plant die Erdarbeit nur, wenn kein Fenster über dem Zielpunkt liegt, beim Gamepad an der Bildmitte.
                proposed=interrupted&&Drag!=null?null:MakePlan(Drag??h,Drag!=null&&EarthRadius>0&&samples.Count>0?samples[^1]:h);  // ↳ Kamerabewegungen ändern eine laufende Freihandspur nicht.
            UpdateEarth(proposed);  // ↳ Ruft UpdateEarth mit proposed auf
        }  // ↳ Ende von Bedingung Tool=="terrain"
        if(Drawing){  // ↳ Führt den Zweig aus, wenn Drawing
            PreviewStroke(Ui.Covered(AimPoint)?null:Hover);  // ↳ Zeigt die Strichvorschau nur, wenn kein Fenster über dem Zielpunkt liegt, beim Gamepad an der Bildmitte.
            World.Preview(null,false);lastPreview=null;return;  // ↳ Ruft World.Preview auf
        }  // ↳ Ende von Bedingung Drawing
        if(Tool!="build"||placement is not Cell c||Anchor==null&&Ui.Covered(AimPoint)){  // ↳ Ohne Bauentwurf keine Vorschau unter einem Fenster am Zielpunkt, beim Gamepad an der Bildmitte.
            World.Preview(null,false);lastPreview=null;return;  // ↳ Ruft World.Preview auf
        }  // ↳ Ende von Bedingung Tool!="build"||placement is not…
        var b=Proposed(c);  // ↳ Initialisiert b mit Proposed(c)
        if(GardenMove is {} seat){  // ↳ Der frühere Standort bleibt bis zur Bestätigung als Vergleich erhalten.
            possible=SiteCheck(b).Ok;  // ↳ Die andere Sitzposition darf auch während einer Pause frei sein.
            World.Preview(b,possible,seat.Table,seat.Number);return;  // ↳ Zeigt die Farben des gewählten Stuhls am neuen Ort.
        }  // ↳ Das übrige Bauen verwendet weiterhin die gewöhnliche Finanzierung.
        possible=!V.Busy&&(V.F.Money>=V.BuildCost(b,Moving)||Moving==0&&Valley.HasAssembly(b.Kind)&&V.FeeGap(b)==null)&&SiteCheck(b).Ok;  // ↳ Eigenbau bleibt möglich, solange die Kasse eine fällige Baugebühr deckt.
        World.Preview(b,possible,Moving>0&&b.Kind=="terrace"?V.By(Moving):null);  // ↳ Die Sitzgruppe wandert in der Vorschau mit, während der Bauvorschlag unverändert bleibt.
    }  // ↳ Ende von ShowPlan
    Cell? pressedPlot;  // ↳ Hält den genauen Einzelgriff getrennt vom unveränderten Anfang der Flächenauswahl.
    bool PlotTool=>Tool is "sow" or "weed" or "water" or "feed" or "harvest";  // ↳ Nur direkte Beetwerkzeuge unterscheiden einen Einzelgriff von einer gezogenen Fläche.
    Cell? DirectPlot(Vector2 position,Cell cell){  // ↳ Ein freies Objekt kann einen Meter mit einem angeschnittenen Beet teilen.
        if(V.At(cell) is not {Grows:false} site||!site.Angled&&site.Fence==null&&site.Arc==null)return cell;  // ↳ Eindeutige Bodenmeter behalten ihre bisherigen Werkzeugkoordinaten.
        if(!V.S.Sites.Any(b=>b.Form!=null&&b.Has(cell)))return cell;  // ↳ Außerhalb einer tatsächlich geteilten Beetzelle ist keine zweite Sichtprüfung nötig.
        return PointTarget(position) is {Form:not null} bed&&bed.Has(cell)?bed.At:null;  // ↳ Nutzt den Sichttreffer von Inspektor und Pflegepunkten, ohne die freie Lücke zu belegen.
    }  // ↳ Ende der genauen Einzelauswahl.
    internal Cell? ToCell(Vector2 p)=>ToCell(p,out _);  // ↳ Die Flächenauswahl behält die unter dem Zeiger liegende Zelle.
    Cell? ToCell(Vector2 p,out Site? picked)=>TargetCell(p,Tool,out picked);  // ↳ Flächenwerkzeuge bleiben an ihre eigene Zielart gebunden.
    internal Site? PointTarget(Vector2 p){  // ↳ Einzelne Pflege- und Saatpunkte verwenden die Sichtprüfung des Inspektors.
        TargetCell(p,"look",out var site);return site;  // ↳ Kein Rückschluss von einer angeschnittenen Meterzelle auf das getroffene Objekt.
    }
    Cell? TargetCell(Vector2 p,string mode,out Site? picked){  // ↳ Die Auswahl übernimmt den nächsten Treffer direkt aus der Szene.
        picked=null;  // ↳ Freier Boden und Fachmarkt haben keinen auswählbaren Hofgegenstand.
        if(mode is "look" or "zones"&&World.Pick(V,p,out _,out picked) is {} cellAtHeight)return cellAtHeight;  // ↳ Eine angeschnittene Zelle kann mehreren Gegenständen gehören.
        if(mode is "sow" or "weed" or "water" or "feed" or "harvest"&&  // ↳ Liefert field, falls mode is "sow" or "weed" or "water" or…
           World.Pick(V,p,out _,bedsOnly:true) is {} field)return field;  // ↳ Ruft World.Pick auf
        if(mode=="look"&&World.MarketPick(p) is {} kiosk)return kiosk;  // ↳ Liefert kiosk, falls mode=="look"&&World.MarketPick(p) is {}…
        if(World.Ground(p) is not {} hit)return null;  // ↳ Liefert null, falls World.Ground(p) is not {} hit
        Cell cell=new(Mathf.FloorToInt(hit.X),Mathf.FloorToInt(hit.Z));  // ↳ Initialisiert cell mit eine neue Instanz mit (Mathf.FloorToInt(hit.X),Mathf.FloorToInt…
        if(mode=="look"&&cell.Inside){  // ↳ Bei verfehltem Baukörper zählt die tatsächliche Grundfläche.
            bool Covers(Site b){  // ↳ Sucht am Boden nur Ziele, die der direkte Strahltest noch nicht behandelt hat.
                if(ChairFinish.Linked(b.Kind))return false;  // ↳ Nur das tatsächlich getroffene Modell öffnet eine Einzelkarte, kein freier Boden unter der Kuppel.
                if(b.Form is {} rim)return rim.Contains(hit.X,hit.Z);  // ↳ Lässt freie Zwischenräume von Beeten offen.
                if(b.Arc is {} arc){  // ↳ Auch zwischen einem schmalen Weg und dem Einzelobjekt kann Boden frei bleiben.
                    foreach(var strip in arc.Layout().Tiles[cell]){  // ↳ Verwendet dieselben Wegstreifen wie die Platzierungsprüfung.
                        if(Geometry2D.IsPointInPolygon(new(hit.X,hit.Z),strip.Select(c=>new Vector2(c.At.X,c.At.Y)).ToArray()))return true;  // ↳ Ein Weg zählt nur an seiner gezeichneten Stelle.
                    }
                    return false;  // ↳ Außerhalb aller Teilflächen trifft der Strahl diesen Weg nicht.
                }
                if(!b.Angled)return true;  // ↳ Rasterobjekte belegen die ganze zugewiesene Zelle.
                var local=b.Shape.Local(hit.X,hit.Z);  // ↳ Rechnet um die genaue Mitte und mit dem tatsächlichen Winkel zurück.
                return Math.Abs(local.Across)<=b.Width*.5&&Math.Abs(local.Forward)<=b.Depth*.5;  // ↳ Ein Klick neben dem Objekt gehört dem Boden.
            }
            picked=V.At(cell);  // ↳ Nutzt im üblichen Fall die vorhandene Zuordnung.
            if(picked!=null&&!Covers(picked)){  // ↳ Sucht nur bei einer Abweichung nach einem zweiten Gegenstand.
                foreach(var other in V.S.Sites)if(other.Id!=picked.Id&&other.Has(cell)&&Covers(other)){picked=other;return cell;}  // ↳ Erfasst auch einen benachbarten Weg in derselben Zelle.
                bool outsideBed=picked.Form!=null;picked=null;  // ↳ Die freie Fläche neben einem Einzelobjekt bleibt begehbar.
                if(outsideBed)return null;  // ↳ Bewahrt den bisherigen Konturschutz bei freien Beeten.
            }
            return cell;  // ↳ Die Bodenposition bleibt unabhängig von der Objektmitte erhalten.
        }
        if(mode is "sow" or "water" or "weed" or "feed" or "harvest" or "zones"&&  // ↳ Liefert null, falls mode is "look" or "sow" or "water" or…
            V.At(cell)?.Form is {} form&&!form.Contains(hit.X,hit.Z))return null;  // ↳ Ruft V.At mit cell auf
        return cell.Inside?cell:null;  // ↳ Liefert je nach cell.Inside entweder cell oder null
    }  // ↳ Ende von ToCell
    internal Site Proposed(Cell cell){  // ↳ Definiert Proposed mit Rückgabetyp Site
        var original=Moving>0?V.By(Moving):null;  // ↳ Initialisiert original mit je nach Moving>0 entweder V.By(Moving) oder null
        int built=original?.BuiltDay??0;  // ↳ Initialisiert built mit original?.BuiltDay oder ersatzweise 0
        if(Plan=="pot")return new(0,Plan,cell,PlanTurn,0){Display=PotKey,BuiltDay=built,Pivot=FreeLocation?Pivot:null};  // ↳ Behält die genaue Kübelposition auch beim Verschieben.
        if(Plan=="apple")return new(0,Plan,cell,0,0){Cultivar=Sapling,BuiltDay=built,Pivot=FreeLocation?Pivot:null};  // ↳ Liefert eine neue Instanz mit (0,Plan,cell,0,0), falls Plan=="apple"
        return new Site(0,Plan,cell,PlanTurn,0){  // ↳ Liefert new Site(0,Plan,cell,PlanTurn,0){…
            Extension=Plan is "shed" or "pond"?Bays-1:0,ExtraRows=Plan=="shed"?DepthRows-1:0,  // ↳ Setzt Extension auf je nach Plan is "shed" or "pond" entweder Bays-1 oder 0
            Skew=Site.Rotatable(Plan)?Fine:0,Pivot=FreeLocation?Pivot:null,Pavers=original?.Pavers==true,BuiltDay=built  // ↳ Setzt Skew auf Site.Rotatable(Plan)?Fine:0,Pivot=…
        }.Centred(cell);  // ↳ Ende von Anfangswerte
    }  // ↳ Ende von Proposed
    internal void Place(){  // ↳ Definiert die Aktion Place
        if(SitePreviewPending)return;  // ↳ Schützt Auftrag, Ausbau und Versetzen auch bei direkter Bestätigung über die Eingabetaste.
        if(Anchor is not Cell c)return;  // ↳ Beendet den Aufruf, falls Anchor is not Cell c
        var b=Proposed(c);  // ↳ Initialisiert b mit Proposed(c)
        if(GardenMove is {} seat){  // ↳ Enter und der Knopf führen dieselbe Bestätigung aus.
            if(Panel=="build"&&Tool=="build"&&b.Kind==ChairFinish.Kind(seat.Number)&&Act(V.PlaceGardenFurniture(seat.Table,seat.Number,b),true))BackToPiece();  // ↳ Teil und Art müssen vor der erneuten Standortprüfung übereinstimmen.
            return;  // ↳ Nie einen Stuhl mit der allgemeinen Baufunktion bestellen.
        }  // ↳ Ende des einzelnen Stellauftrags.
        if(!Act(V.BuildSite(b,Moving),true))return;  // ↳ Beendet den Aufruf, falls !Act(V.BuildSite(b,Moving),true)
        Anchor=null;  // ↳ Setzt Anchor auf null
        if(Plan==Pasture.Kind&&Moving==0){Open("flock");Selected=V.At(b.At)!.Id;return;}  // ↳ Ein neuer Offenstall öffnet gleich sein Fenster mit dem Tierkauf.
        if(Plan is "pond" or "coop" or "kitchen" or "pump" or "shed"){Open("info");Selected=V.At(b.At)!.Id;}  // ↳ Führt den Zweig aus, wenn Plan is "pond" or "coop" or "kitchen" or…
        else if(Plan==Smokery.Kind&&Moving==0){Open("fishery");Selected=V.At(b.At)!.Id;}  // ↳ Eine neue Räucherkammer öffnet gleich ihr Fenster (BP-047.13).
        else if(Plan=="hive"&&Moving==0){Open("flock");Selected=V.At(b.At)!.Id;}  // ↳ Ein neuer Bienenstand öffnet gleich sein Fenster mit dem Volkskauf.
        else if(Moving!=0){Moving=0;Open("");}  // ↳ Sonst gilt die Bedingung Moving!=0
    }  // ↳ Ende von Place
    bool ObservePiece(Site? site,Vector2 cursor,bool focus){  // ↳ Erst den regulären Sichttreffer auf der eigenen Terrasse genauer zuordnen.
        if(site is {Owner:0,Kind:"terrace" or "bistro"}&&V.S.Bouquet is {Phase:BouquetPhase.Vase} b&&V.By(b.Terrace) is {} table&&  // ↳ Nur den real getroffenen Tisch weiter untersuchen.
           V.FurnitureLocation(table,ChairFinish.Table)==site&&World.HitVase(table,cursor)){  // ↳ Nicht die ganze Terrasse als Vasenfläche verwenden.
            InspectPiece(table.Id,ChairFinish.Table,focus);Ui.OpenVase(table);return true;  // ↳ Bei der Rückkehr die richtige Tischkarte anzeigen.
        }  // ↳ Ende der direkten Vasenwahl.
        if(site is {Owner:0,Kind:"terrace" or "bistro"}){  // ↳ Den Becher nur auf der tatsächlich getroffenen Tischplatte suchen.
            var group=site.Kind=="terrace"?site:V.FurnitureOwner(site.Id)?.Table;  // ↳ Beim Gartentisch den richtigen Besitzer ermitteln.
            if(group!=null&&V.FurnitureLocation(group,ChairFinish.Table)==site&&World.CupAt(group,cursor) is bool teal){  // ↳ Creme und Petrol auch nach dem Platzwechsel unterscheiden.
                InspectPiece(group.Id,ChairFinish.Table,focus);Ui.OpenCup(group,teal);return true;  // ↳ Die eigene Tassenkarte mit dem Rückweg zum Tisch öffnen.
            }  // ↳ Ende der direkten Tassenauswahl.
        }  // ↳ Andere Möbel behalten die gewohnte Steuerung.
        if(site is {Owner:0}&&ChairFinish.Linked(site.Kind)){Inspect(site.Id,focus);return true;}  // ↳ Für abgetrennte Möbel die zugehörige Einzelkarte am richtigen Tisch finden.
        if(site is not {Kind:"terrace",Owner:0}||World.PieceAt(site,cursor) is not int part)return false;  // ↳ Das Pflaster und der Tisch behalten ihren bisherigen Inspektor.
        InspectPiece(site.Id,part,focus);  // ↳ Auch zwischen den beiden Stühlen derselben geöffneten Terrasse wechseln.
        return true;  // ↳ Keine zweite Auswahl und keinen Gehauftrag auslösen.
    }  // ↳ Ende der Einzelwahl im Hof.
    void ObserveAt(Cell end,Site? picked){  // ↳ Nutzt den Sichttreffer für den Inspektor und nur den Bodenpunkt zum Gehen.
        if(V.Hall.Contains(end)){Ui.MarketObject(end);return;}  // ↳ Der Fachmarkt behält seine eigenen Regal- und Kassenziele.
        if(picked!=null){Inspect(picked.Id,false);return;}  // ↳ Die Ansicht bleibt beim einfachen Klick an ihrem Ort.
        Open("");Act(V.Order("walk",end));  // ↳ Eine freie Fläche löst keine Objektwahl aus.
    }
    internal void Use(Cell start,Cell end){  // ↳ Definiert die Aktion Use
        if(Tool=="terrain"){  // ↳ Führt den Zweig aus, wenn Tool=="terrain"
            Selection=MakePlan(start,end);  // ↳ Setzt Selection auf MakePlan(start,end)
            UpdateEarth(Selection);NoteTime=0;return;  // ↳ Ruft UpdateEarth mit Selection auf
        }  // ↳ Ende von Bedingung Tool=="terrain"
        if(Tool=="zones"){  // ↳ Führt den Zweig aus, wenn Tool=="zones"
            if(interrupted){Tell("Auswahl außerhalb der Karte oder über einem Fenster abgebrochen.");return;}  // ↳ Führt den Zweig aus, wenn interrupted
            var cells=ZoneFootprint(start,end);  // ↳ Initialisiert cells mit ZoneFootprint(start,end)
            var beds=V.S.Sites.Where(b=>b.Owner==0&&b.Grows&&b.Cells().Any(cells.Contains));  // ↳ Initialisiert beds mit die Auswahl nach (b=>b.Owner==0&&b.Grows&&b.Cells().Any…
            foreach(var bed in beds)if(!GroupIds.Add(bed.Id))GroupIds.Remove(bed.Id);  // ↳ Verarbeitet jedes bed aus beds
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Tool=="zones"
        if(Tool=="land"){PlotKey=Valley.Plot(end);return;}  // ↳ Führt den Zweig aus, wenn Tool=="land"
        if(Drawing){DrawWork(start,end);return;}  // ↳ Führt den Zweig aus, wenn Drawing
        if(Tool=="build"){  // ↳ Führt den Zweig aus, wenn Tool=="build"
            Anchor=end;NoteTime=0;lastPreview=null;ShowPlan();return;  // ↳ Setzt Anchor auf end
        }  // ↳ Ende von Bedingung Tool=="build"
        if(Tool=="look"){ObserveAt(end,V.At(end));return;}  // ↳ Reine Zellbefehle ohne Zeiger besitzen keinen genaueren Modelltreffer.
        if(Tool=="harvest"&&start==end&&V.At(end) is {} target&&ProtectCross(target.Id,Tool))return;  // ↳ Die gezielte Einzelernte fragt vor dem Verlust, eine Sammelernte lässt Kreuzungen stehen.
        if(Tool=="feed"&&start==end&&V.At(end) is {Grows:true,Owner:0} feedBed&&V.F.Find(feedBed.Id) is {Crop.Length:>0}){  // ↳ Ein Klick auf eine Kultur verwendet denselben Auftrag wie der Rechtsklick.
            DoAt(feedBed,"feed");return;  // ↳ Die Flächenplanung bleibt für das Ziehen über mehrere Felder erhalten.
        }  // ↳ Der Einzelauftrag ist vollständig geprüft.
        if(Tool=="water"&&(IrrigationLitres==null||!Ui.InvalidAmount("water.litres"))&&  // ↳ Unbestätigte oder fehlerhafte Mengen nie in eine Teilgabe umdeuten.
            V.PlanWaterArea(start,end,IrrigationGoal,IrrigationLitres) is {} offer){Ui.ShowWaterArea(offer);return;}  // ↳ Bei einer knappen Flächengabe pausieren, bevor der erste Auftrag angelegt wird.
        if(Tool=="water"&&IrrigationLitres is decimal dose){  // ↳ Führt den Zweig aus, wenn Tool=="water"&&IrrigationLitres is…
            if(Ui.InvalidAmount("water.litres")){Act(Result.No("Bitte die Gießmenge korrigieren."));return;}  // ↳ Führt den Zweig aus, wenn Ui.InvalidAmount("water.litres")
            Act(V.Irrigate(start,end,dose));return;  // ↳ Ruft Act auf
        }  // ↳ Ende von Bedingung Tool=="water"&&IrrigationLitres…
        Act(V.Area(Tool,start,end,Crop,Density,Tool=="water"?IrrigationGoal:100));  // ↳ Ruft Act auf
    }  // ↳ Ende von Use
    internal void SwitchPhoto(){  // ↳ Definiert die Aktion SwitchPhoto
        if(Photo){World.Photograph=false;Photo=false;Ui.Visible=true;padDrag=orbit=pan=false;Ui.QueueRedraw();return;}  // ↳ Führt den Zweig aus, wenn Photo
        Open("");pressWorld=false;Drag=null;Ui.ClearCursor();ShowPlan();  // ↳ Ruft Open mit "" auf
        Ui.Visible=false;World.Photograph=true;Photo=true;  // ↳ Setzt Ui.Visible auf false
    }  // ↳ Ende von SwitchPhoto
    public override void _Input(InputEvent e){  // ↳ Definiert die Aktion _Input
        if(leaving||V==null||Testing&&!QaInput)return;  // ↳ Beendet den Aufruf, falls leaving||V==null||Testing&&!QaInput
        if(EgoLookInput(e))return;  // ↳ Im Mausblick lenkt die Maus den Blick, Klicks wirken am Fadenkreuz (BP-100.04).
        if(siteDrag!=null){SiteDragInput(e);GetViewport().SetInputAsHandled();return;}  // ↳ Ein laufender Griff darf weder eine Schaltfläche noch ein zweites Werkzeug auslösen.
        if(V.Resting){RestInput(e);return;}  // ↳ Führt den Zweig aus, wenn V.Resting
        if(EgoPadButton(e))return;  // ↳ A und X des Gamepads wirken am Fadenkreuz, in der Hofansicht A erst nach Sticks oder Triggern (BP-100.08).
        if(PadWidthButton(e))return;  // ↳ Steuerkreuz hoch und runter ändern im Pinselwerkzeug die Breite, statt die Leiste zu wählen (BP-100.08).
        if(!Photo&&e is InputEventJoypadButton {Pressed:true} pad&&Ui.PadKey(pad) is Key key&&key!=Key.None){  // ↳ Führt den Zweig aus, wenn !Photo&&e is InputEventJoypadButton…
            using var command=new InputEventKey{Pressed=true,Keycode=key,CtrlPressed=pad.ButtonIndex is JoyButton.X or JoyButton.RightStick};  // ↳ Tastendruck wie auf der Tastatur. X und der rechte Stick kommen mit Strg, als Strg + Z und Strg + Y im Werkzeug.
            if(!Ui.InspectEvent(command)&&!Ui.NavigationEvent(command)&&!Ui.GuideInput(command))HandleKey(command);  // ↳ Ruft HandleKey mit command auf, falls !Ui.InspectEvent(command)&&!Ui…
            GetViewport().SetInputAsHandled();return;  // ↳ Ruft GetViewport().SetInputAsHandled auf
        }  // ↳ Ende von Bedingung !Photo&&e is InputEventJoypadBut…
        if(!Photo&&(Ui.InspectEvent(e)||Ui.NavigationEvent(e)||Ui.GuideInput(e)))return;  // ↳ Beendet den Aufruf, falls !Photo&&(Ui.InspectEvent(e)||Ui…
        if(RoundBrush&&e is InputEventMouseButton {CtrlPressed:true,ButtonIndex:MouseButton.WheelUp or MouseButton.WheelDown} wheel&&!Ui.Covered(wheel.Position)){  // ↳ Prüft die Bedingung (RoundBrush&&e is InputEventMouseButton…
            if(wheel.Pressed&&!pressWorld){  // ↳ Strg und Rad ändern ausschließlich die nächste Spitze.
                int delta=wheel.ButtonIndex==MouseButton.WheelUp?1:-1;  // ↳ Dieselbe Richtung für beide Raster.
                StepBrush(delta);  // ↳ Frei gemalte Beete in Zentimetern, die übrigen Pinsel in ihren Stufen.
            }  // ↳ Ende der Breitenwahl.
            GetViewport().SetInputAsHandled();return;  // ↳ Ruft GetViewport auf.
        }  // ↳ Ende von SwitchPhoto
        if(!Photo&&e is InputEventKey{Pressed:true} direction&&FineKey(direction))return;  // ↳ Prüft die Bedingung (!Photo&&e is InputEventKey{Pressed:true}…
        if(TurnInput(e)||PointInput(e)||CameraInput(e))return;  // ↳ Beendet den Aufruf, falls TurnInput(e)||PointInput(e)||CameraInput…
        if(Photo){  // ↳ Führt den Zweig aus, wenn Photo
            if(e is InputEventKey {Pressed:true,Echo:false} k2&&k2.Keycode is Key.F10 or Key.Escape)SwitchPhoto();  // ↳ Ruft SwitchPhoto auf, falls e is InputEventKey {Pressed:true…
            if(e is InputEventMouseButton {ButtonIndex:MouseButton.Right} right){pan=right.Pressed;last=right.Position;}  // ↳ Führt den Zweig aus, wenn e is InputEventMouseButton…
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Photo
        if(Ui.WindowEvent(e))return;  // ↳ Beendet den Aufruf, falls Ui.WindowEvent(e)
        if(e is InputEventMouseButton{Pressed:true})Ui.ClearCursor();  // ↳ Ruft Ui.ClearCursor auf, falls e is InputEventMouseButton{Pressed:true}
        if(e is InputEventMouseButton click&&click.Pressed&&Ui.Editing&&!Field.Visible&&!Ui.FieldAt(click.Position)){  // ↳ Die aktuelle Zahl übernehmen, bevor der Strich beginnt.
            bool paint=click.ButtonIndex==MouseButton.Left&&Ui.BrushEditorFocused();  // ↳ Bei anderen Textfeldern bleibt der erste Klick ein Fokuswechsel.
            Ui.DismissEdit();  // ↳ Der Zahlenregler übernimmt seine Eingabe vor dem ersten Abdruck.
            if(!paint&&!Ui.Covered(click.Position))return;  // ↳ Verhindert unbeabsichtigte Weltaktionen.
        }  // ↳ Ende der Fokusübergabe.
        if(e is InputEventMouseButton button&&button.Pressed&&Ui.FieldAt(button.Position))return;  // ↳ Beendet den Aufruf, falls e is InputEventMouseButton…
        if(e is InputEventKey {Pressed:true,Echo:false} k){HandleKey(k);return;}  // ↳ Führt den Zweig aus, wenn e is InputEventKey {Pressed:true…
        if(e is InputEventMouseMotion move)TrackPointer(move.Position);  // ↳ Eine Mausbewegung führt Zaunziel, Vorschau und laufenden Strich an den Zeiger.
        if(e is InputEventMouseButton m)HandlePointer(m);  // ↳ Ruft HandlePointer mit m auf, falls e is InputEventMouseButton m
    }  // ↳ Ende von _Input
    // Zeigerbewegung während eines Weltgriffs und davor: Ein Zaunentwurf zielt neu, sonst folgen Umrandung und laufender
    // Strich derselben Stelle. Die Maus meldet sie mit jeder Bewegung, das Gamepad je Bild an der Bildmitte (PadFollow).
    void TrackPointer(Vector2 at){  // ↳ Gemeinsamer Weg für Maus und Gamepad.
        if(pressWorld&&Ui.FenceDraft!=null){Ui.AimFence(at,false);return;}  // ↳ Während des Ziehens keine andere Arbeit auslösen.
        Hover=BuildingHover(at);Sample(Hover,Ui.Covered(at));  // ↳ Neues Ziel unter dem Zeiger, ein Fenster darüber unterbricht den Strich.
    }  // ↳ Ende von TrackPointer

    void HandleKey(InputEventKey k){  // ↳ Definiert die Aktion HandleKey
        if(k.Keycode==Key.F6&&!Listening&&Ui.KeyboardAction(k)){GetViewport().SetInputAsHandled();return;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Key.F6&&!Listening&&Ui…
        if(Ui.Editing&&!Field.Visible){if(k.Keycode==Key.Escape){Ui.DismissEdit();GetViewport().SetInputAsHandled();}return;}  // ↳ Führt den Zweig aus, wenn Ui.Editing&&!Field.Visible
        if(Listening&&ShortcutEvent(k))return;  // ↳ Beendet den Aufruf, falls Listening&&ShortcutEvent(k)
        if(k.Keycode==Key.Escape&&Ui.KeepCargo()){GetViewport().SetInputAsHandled();return;}  // ↳ Die Vertragswarnung verlassen, ohne den Verkauf auszuführen.
        if(k.Keycode==Key.Escape&&Ui.CancelColdRemoval()){GetViewport().SetInputAsHandled();return;}  // ↳ Verwirft die Rückbaufrage vor dem Verlassen der Tastaturführung oder Kühlansicht.
        if((!Field.Visible||Ui.HasCursor)&&Ui.KeyboardAction(k)){GetViewport().SetInputAsHandled();return;}  // ↳ Führt den Zweig aus, wenn (!Field.Visible||Ui.HasCursor)&&Ui…
        if(Panel is "nature" or "retreat" or "morning" or "route"&&k.Keycode is Key.Space or Key.Key1 or Key.Key2 or Key.Key3)return;  // ↳ Beendet den Aufruf, falls Panel is "nature" or "retreat" or…
        if(k.Keycode==Key.Escape){  // ↳ Führt den Zweig aus, wenn k.Keycode==Key.Escape
            if(FreshChoice is {} choice){DecideFresh(choice,false);return;}  // ↳ Escape schließt zuerst die Erntefrage und bewahrt die Kreuzung.
            if(Panel=="retreat"){Ui.CancelSeats();return;}  // ↳ Erst nach Ende einer Texteingabe schließt Escape die Sitzplatzberatung.
            if(Ui.CloseDensity()||Ui.BackFromFlowers()||Ui.BackFromMind())return;  // ↳ Beendet den Aufruf, falls Ui.BackFromMind()
            if(PointSeedsActive&&PointSupplyOpen){PointSupplyOpen=false;return;}  // ↳ Erst aus der Saatübersicht zum unveränderten Entwurf zurückkehren.
            if(Ui.BackFromSeedDemand())return;  // ↳ Erst ein weiterer Abbruch verlässt die Saatwahl.
            if(Ui.CloseCloset())return;  // ↳ Escape führt von der Anprobe zu den Spielständen
            if(Ui.CloseCup())return;  // ↳ Esc kehrt aus der Tassenvorschau zum Tisch zurück.
            if(Ui.CloseVase())return;  // ↳ Esc kehrt von der Vorschau zuerst zur Tischkarte zurück.
            if(Ui.CloseFence()||Ui.CloseMark())return;  // ↳ Esc verwirft zuerst den Entwurf im Inspektor.
            if(Ui.CloseStain())return;  // ↳ Esc führt von der Lasur zur unveränderten Hausauswahl zurück.
            if(Panel=="profiles"&&Ui.CloseStatement())return;  // ↳ Zuerst zur Platzwahl zurückkehren.
            if(Field.Visible||RemovePrompt||ReloadPrompt||GardenPreview||BackupPreview!=null){Open("profiles");return;}  // ↳ Führt den Zweig aus, wenn Field.Visible||RemovePrompt||ReloadPromp…
            if(GardenMove!=null){BackToPiece();return;}  // ↳ Esc verlässt den Stuhlentwurf ohne Bestätigung. Ein aktiver Griff fängt Esc zuvor selbst ab.
            if(Tool==HouseTool&&(CancelHouseDrag()||CancelFurnish()||CancelLiving()))return;  // ↳ Esc bricht im Hausbau zuerst den laufenden Zug ab, legt beim Einrichten das Stück ab oder hebt die Wahl von Stück oder Raum auf, dann schließt es das Fenster.
            if(MustChoose||CancelDrawing())return;  // ↳ Alle weiteren Entwürfe behalten die bisherige Rücknahme.
            if(Panel!=""||Tool!="look")Open("");else Open("options");  // ↳ Ruft Open mit "" auf, falls Panel!=""||Tool!="look"
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung k.Keycode==Key.Escape
        if(Field.Visible||RemovePrompt||ReloadPrompt||GardenPreview||BackupPreview!=null||MustChoose)return;  // ↳ Beendet den Aufruf, falls Field.Visible||RemovePrompt||ReloadPromp…
        if(Ui.PickingCare&&k.CtrlPressed&&k.Keycode==Key.Z){Ui.UndoCarePoint();return;}  // ↳ Nur den letzten markierten Pflegebereich entfernen.
        if(PointSeedsActive&&k.CtrlPressed&&k.Keycode==Key.Z){UndoPointSeed();return;}  // ↳ Entfernt nur den letzten Punkt der offenen Aussaat.
        if(Nodes&&k.Keycode==Key.Delete){RemovePoint();return;}  // ↳ Führt den Zweig aus, wenn Nodes&&k.Keycode==Key.Delete
        if(Tool==HouseTool&&HouseFurnish&&k.Keycode==Key.Delete){if(FurnishHand==null)StowFurnish();return;}  // ↳ Entf lagert das gewählte Stück kostenlos ein, nicht während eines Umsetzens (BP-021.37).
        if(pressWorld&&(Brush||Tool=="terrain")&&k.Keycode is Key.Z or Key.Y or Key.Enter)return;  // ↳ Die vorherige Auswahl nicht während des Zeichnens ausführen.
        if(Tool==HouseTool&&(k.CtrlPressed&&k.Keycode is Key.Z or Key.Y||k.Keycode==Key.Enter)){  // ↳ Hausbau: Strg + Z, Strg + Y und Enter wirken auf den Entwurf.
            if(!pressWorld&&!HouseLiving){if(k.Keycode==Key.Enter)ConfirmHouse();else if(k.Keycode==Key.Z)UndoHouse();else RedoHouse();}  // ↳ Nicht mitten im Zug und nicht im Reiter „Wohnen“, der den Entwurf nicht zeigt.
            return;  // ↳ Keine andere Rücknahme.
        }  // ↳ Ende des Hausbaus.
        if((Nodes||Brush)&&k.CtrlPressed&&k.Keycode==Key.Y&&HasRedo){StepPoint(true);return;}  // ↳ Führt den Zweig aus, wenn (Nodes||Brush)&&k.CtrlPressed&&k.Keycode…
        if(k.CtrlPressed&&k.Keycode==Key.Z){if(Drawing)UndoDrawing();else CancelDrawing();return;}  // ↳ Führt den Zweig aus, wenn k.CtrlPressed&&k.Keycode==Key.Z
        if(k.CtrlPressed&&k.Keycode==Key.Y){if(GardenMove!=null)return;if(redo!=null)RevisePlan();else ResumeDraft?.Invoke();return;}  // ↳ Eine gespeicherte Bauvorlage darf den aktiven Stuhl nicht ersetzen.
        if(k.Keycode==Key.Enter){  // ↳ Führt den Zweig aus, wenn k.Keycode==Key.Enter
            if(Selection!=null)StartEarth();else if(Draft!=null)ConfirmStroke();else if(Anchor!=null)Place();  // ↳ Ruft StartEarth auf, falls Selection!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung k.Keycode==Key.Enter
        if(ShortcutEvent(k))return;  // ↳ Beendet den Aufruf, falls ShortcutEvent(k)
        RunHotkey(k.Keycode);  // ↳ Ruft RunHotkey mit k.Keycode auf
    }  // ↳ Ende von HandleKey

    void RunHotkey(Key key){  // ↳ Definiert die Aktion RunHotkey
        switch(key){  // ↳ Wählt den Fall für key
            case Key.F3:ShowMeter();break;  // ↳ Behandelt den Wert Key.F3
            case Key.F7:ExportMeasurement();break;  // ↳ Behandelt den Wert Key.F7
            case Key.F10:SwitchPhoto();break;  // ↳ Behandelt den Wert Key.F10
            case Key.F2:Open("profiles");break;  // ↳ Behandelt den Wert Key.F2
            case Key.F5:Save();break;  // ↳ Behandelt den Wert Key.F5
            case Key.F9:RequestLoad(Slot);break;  // ↳ Behandelt den Wert Key.F9
            case Key.F1:Ui.Explain();break;  // ↳ Behandelt den Wert Key.F1
            case Key.Space:Paused=!Paused;break;  // ↳ Behandelt den Wert Key.Space
            case Key.R:  // ↳ Behandelt den Wert Key.R
                if(Tool==HouseTool&&HouseFurnish)TurnFurnish();  // ↳ Beim Einrichten dreht R das Stück am Zeiger oder das gewählte Stück.
                else if(Tool==HouseTool&&!HouseLiving&&HouseMode=="treppe")TurnStair();  // ↳ Beim Treppenwerkzeug dreht R die Treppe am Zeiger (BP-021.31).
                else if(Radial)FlipBend();  // ↳ Prüft die Bedingung (Radial)FlipBend();
                else if(StraightPath&&PrecisePath)TurnLane();  // ↳ Dreht eine frei gesetzte Gerade um die Mitte des Entwurfs.
                else if(InkBed&&ActivePhase() is {} ink)ShiftPlan(ink.Anchor,1);  // ↳ Die Vorlage dreht sich samt Aussparungen.
                else if(SingleBed&&Draft!=null)ShiftPlan(Draft[0],1);  // ↳ Prüft die Bedingung (SingleBed&&Draft!=null)ShiftPlan(Draft[0],1);
                else{PlanTurn=(PlanTurn+1)%4;RefreshSite();}  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case Key.Key1:SpeedMode(1);break;  // ↳ Behandelt den Wert Key.Key1
            case Key.Key2:SpeedMode(2);break;  // ↳ Behandelt den Wert Key.Key2
            case Key.Key3:SpeedMode(4);break;  // ↳ Behandelt den Wert Key.Key3
            case Key.F11:DisplayServer.WindowSetMode(DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen);break;  // ↳ Behandelt den Wert Key.F11
        }  // ↳ Ende von Fallunterscheidung für key
    }  // ↳ Ende von RunHotkey

    void HandlePointer(InputEventMouseButton m){  // ↳ Definiert die Aktion HandlePointer
        if(m.ButtonIndex==MouseButton.Left&&!m.Pressed){  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left&&!m…
            if(Ui.FenceDraft!=null&&pressWorld){pressWorld=false;Drag=null;Ui.AimFence(m.Position,true);return;}  // ↳ Beim Loslassen nur das Ziel prüfen.
            if(Ui.PlanningSeed){pressWorld=false;Drag=null;return;}  // ↳ Auch ein vor dem Öffnen begonnener Weltgriff darf nicht zur Saat werden.
            if(Tool==HouseTool){  // ↳ Hausbau: Loslassen führt den Schritt aus, über einem Fenster verfällt der Zug.
                bool held=pressWorld;pressWorld=false;Drag=null;  // ↳ Nur ein Druck auf der Karte zählt.
                if(held&&!Ui.Covered(m.Position))HouseRelease(m.Position,m.ShiftPressed);else CancelHouseDrag();  // ↳ Schritt oder Abbruch, Umschalt behält beim Einrichten das Stück in der Hand.
                return;  // ↳ Keine weitere Werkzeugaktion.
            }  // ↳ Ende des Hausbaus.
            if(Ui.PickingCare&&pressWorld){  // ↳ Der Entwurf bleibt von den Direktwerkzeugen getrennt.
                pressWorld=false;Drag=null;  // ↳ Keine zweite Flächenaktion auslösen.
                if(!Ui.Covered(m.Position))Ui.CareClick(m.Position,m.ShiftPressed);  // ↳ Loslassen über dem Fenster verwirft den Klick.
                return;  // ↳ Nur die Vorschau wird geändert.
            }  // ↳ Ende der Pflegeauswahl.
            if(PointSeedsActive&&pressWorld){  // ↳ Der Saatklick darf nicht zusätzlich die normale Flächenaussaat auslösen.
                pressWorld=false;Drag=null;  // ↳ Beendet die Geste auch beim Loslassen über der Karte.
                if(!Ui.Covered(m.Position))PointSeedClick(m.Position,m.ShiftPressed);  // ↳ Über einem Fenster entsteht kein versteckter Pflanzpunkt.
                return;  // ↳ Nur der Knopf in der Saatkarte kann den Auftrag bestätigen.
            }  // ↳ Ende des einzelnen Saatklicks.
            Site? released=null;  // ↳ Merkt sich den Körper unter der Maustaste genau beim Loslassen.
            if(pressWorld&&Drag is Cell from&&!Ui.Covered(m.Position)&&(FinePixels||InkBed||PrecisePath?BuildingHover(m.Position):ToCell(m.Position,out released)) is Cell to){  // ↳ Auch eine Bewegung zwischen der letzten Meldung und dem Loslassen berücksichtigen, beim Mähen auf zehn Zentimeter genau.
                if(from==to&&PlotTool){  // ↳ Bei echten Flächen bleiben beide ursprünglichen Eckpunkte erhalten.
                    if(DirectPlot(m.Position,to) is not {} spot||spot!=pressedPlot){pressWorld=false;Drag=null;return;}  // ↳ Druck und Loslassen müssen auf derselben nutzbaren Fläche liegen.
                    from=to=spot;  // ↳ Übergibt nur beim Einzelgriff den sicheren Beetanker an die vorhandene Werkzeuglogik.
                }  // ↳ Ende der eindeutigen Zielprüfung.
                if(RoundBrush||PrecisePath||Tool=="terrain")Sample(to,false);  // ↳ Ausschließlich echte Eingaben erzeugen neue Punkte.
                if(Tool=="terrain"&&interrupted)Tell("Strich unterbrochen. Ziehe auf freiem Gelände außerhalb der Fenster.");  // ↳ Verdeckte Meter dürfen die Höhe nicht verändern.
                else if(Tool=="look"){  // ↳ Die Wahl gilt erst beim Loslassen auf der freien Spielfläche.
                    if(!Greet(m.Position,to)&&!ObservePiece(released,m.Position,false))ObserveAt(to,released);  // ↳ Personen und laufende Werkzeugaktionen behalten Vorrang.
                }  // ↳ Ende des einfachen Prüfklicks.
                else if(Drawing||!Greet(m.Position,to))ChooseLocation(m.Position,from,to,m.CtrlPressed);  // ↳ Markiert nur die Fläche. Aufträge bleiben separat.
            }  // ↳ Ende der gültigen Freigabe auf der Karte.
            else if(pressWorld&&Brush)AbortBrush();  // ↳ Prüft die Bedingung (pressWorld&&Brush)AbortBrush();
            else if(pressWorld&&Drawing)ResetDrawing();  // ↳ Sonst gilt die Bedingung pressWorld&&Drawing
            if(pressWorld&&Tool=="terrain")EndEarthStroke();  // ↳ Eine alte Markierung bleibt bei Loslassen über der Oberfläche erhalten.
            pressWorld=false;Drag=null;return;  // ↳ Kein Folgeereignis kann den Strich erneut übernehmen.
        }  // ↳ Ende von Bedingung m.ButtonIndex==MouseButton…
        if(m.Pressed&&m.ButtonIndex is MouseButton.Middle or MouseButton.Right&&Ui.Covered(m.Position))return;  // ↳ Beendet den Aufruf, falls m.Pressed&&m.ButtonIndex is MouseButton…
        if(m.ButtonIndex==MouseButton.Right){  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Right
            if(!m.Pressed)pan=false;  // ↳ Setzt pan auf false, falls !m.Pressed
            else if(!MustChoose){  // ↳ Sonst gilt die Bedingung !MustChoose
                if(GardenMove!=null){BackToPiece();return;}  // ↳ Rechtsklick verwirft nur den noch offenen Standort.
                if(Tool==HouseTool&&(CancelHouseDrag()||CancelFurnish()||CancelLiving()))return;  // ↳ Im Hausbau bricht der Rechtsklick zuerst den laufenden Zug ab, legt das Stück ab oder hebt die Raumwahl auf.
                if(CancelDrawing())return;  // ↳ Beendet den Aufruf, falls CancelDrawing()
                if(Panel=="retreat"){Ui.CancelSeats();return;}  // ↳ Rechtsklick verwirft den Vorschlag ohne Gespräch oder Weltauftrag.
                var atMouse=ToCell(m.Position,out var targetSite);  // ↳ Verwendet denselben Treffer für Gespräch, Fachmarkt und Objektmenü.
                if(Tool=="look"&&atMouse is {} picked&&V.Hall.Contains(picked))Ui.MarketObject(picked,true);  // ↳ Öffnet das Menü der Markthalle.
                else if(atMouse is Cell under&&Greet(m.Position,under)){}  // ↳ Eine sichtbare Person behält Vorrang.
                else if(Tool=="look"&&Panel is "" or "info" or "context"&&targetSite!=null){if(ChairFinish.Linked(targetSite.Kind))Inspect(targetSite.Id,false);else Context(targetSite,m.Position);}  // ↳ Auch der Rechtsklick öffnet nur die Karte des getroffenen Einzelstücks.
                else if(Tool!="look"||Panel!="")Open("");else{pan=true;last=m.Position;}  // ↳ Sonst gilt die Bedingung Tool!="look"||Panel!=""
                Drag=null;pressWorld=false;  // ↳ Setzt Drag auf null
            }  // ↳ Ende von Bedingung !MustChoose
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung m.ButtonIndex==MouseButton.Right
        if(!m.Pressed)return;  // ↳ Beendet den Aufruf, falls !m.Pressed
        if(m.ButtonIndex==MouseButton.Left&&Ui.Click(m.Position,m.DoubleClick)){if(Sound)Audio.Click();GetViewport().SetInputAsHandled();return;}  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left&&Ui…
        if(m.ButtonIndex==MouseButton.Left&&Ui.PlanningSeed){  // ↳ Die Karte hatte Vorrang. Ein Weltklick im Saatbedarf startet keinen Auftrag.
            pressWorld=false;Drag=null;GetViewport().SetInputAsHandled();return;  // ↳ Auch Ziehen und ein zweiter Druck bleiben ohne Wirkung auf den Hof.
        }  // ↳ Ende der Eingabesperre während der Mengenplanung.
        if(Ui.PickingCare&&m.ButtonIndex==MouseButton.Left){  // ↳ Nur ein Klick aus der Kartenfläche darf ein Pflegeziel setzen.
            pressWorld=!m.DoubleClick&&!Ui.Covered(m.Position);Drag=null;return;  // ↳ Ein Doppelklick darf den ersten Punkt nicht wieder abwählen.
        }  // ↳ Ende der Kartenprüfung.
        if(Ui.Covered(m.Position)||Panel is "nature" or "retreat" or "morning" or "route" or "day" or "profiles" or "options" or "help" or "village" or "ledger" or "shop" or "flock" or "fishery" or "preserves" or "flora" or "seedbank" or "catalog" or "freight" or "farm" or "staff" or "desk")return;  // ↳ Beendet den Aufruf, falls Ui.Covered(m.Position)||Panel is…
        if(m.ButtonIndex==MouseButton.Left&&Tool==HouseTool){  // ↳ Hausbau: Druck merkt Anfangsecke und Anfangszelle.
            pressWorld=!orbit&&!pan&&!padDrag&&!Ui.WindowDragging;Drag=null;  // ↳ Kamerabewegung und Fenstergriffe gehen vor.
            if(pressWorld)HousePress(m.Position);  // ↳ Beginn von Raum, Wand, Abriss oder Bodenfläche.
            GetViewport().SetInputAsHandled();return;  // ↳ Kein Gehauftrag und keine Auswahl.
        }  // ↳ Ende des Hausbaus.
        if(m.ButtonIndex==MouseButton.Left&&Ui.FenceDraft!=null){  // ↳ Auch ein Doppelklick verändert keine Auswahl während des Entwurfs.
            pressWorld=!orbit&&!pan&&!padDrag&&!Ui.WindowDragging;Drag=null;  // ↳ Kamerabewegung und Fenstergriffe gehen vor.
            if(pressWorld)Ui.AimFence(m.Position,false);  // ↳ Ein einfacher Klick und ein Zug nutzen denselben Griff.
            GetViewport().SetInputAsHandled();return;  // ↳ Kein automatischer Gehauftrag hinter der Vorschau.
        }  // ↳ Ende der Zielwahl.
        if(m.ButtonIndex==MouseButton.Left&&Ui.CupDraft!=null){  // ↳ Im Entwurf nur den Stellpunkt auf dem Tisch wählen.
            pressWorld=false;Drag=null;  // ↳ Keinen parallelen Gehauftrag beginnen.
            if(!orbit&&!pan&&!padDrag&&!Ui.WindowDragging)Ui.PlaceCupAt(m.Position);  // ↳ Bei Kamerabewegung das Gedeck in Ruhe lassen.
            GetViewport().SetInputAsHandled();return;  // ↳ Erst durch die Schaltfläche übernehmen.
        }  // ↳ Ende der Tischwahl.
        if(m.ButtonIndex==MouseButton.Left&&Ui.VaseDraft!=null){  // ↳ Im Entwurf wählt der Weltklick eine Lage auf der Tischplatte.
            pressWorld=false;Drag=null;  // ↳ Kein gleichzeitiger Gehauftrag beim Loslassen.
            if(!orbit&&!pan&&!padDrag&&!Ui.WindowDragging)Ui.PlaceVaseAt(m.Position);  // ↳ Kamerabewegungen nicht als Stellwunsch behandeln.
            GetViewport().SetInputAsHandled();return;  // ↳ Erst Übernehmen verändert die Vase.
        }  // ↳ Ende der Punktwahl.
        if(m.ButtonIndex==MouseButton.Left&&Ui.ChairDraft!=null){  // ↳ Nach Fenstern, Eingabefeldern und Kameragesten hat die Stuhlvorschau Vorrang vor der Weltwahl.
            pressWorld=false;Drag=null;  // ↳ Auch beim Loslassen oder Doppelklick weder inspizieren noch einen Auftrag beginnen.
            if(!orbit&&!pan&&!padDrag&&!Ui.WindowDragging)Ui.PlaceChairAt(m.Position);  // ↳ Eine laufende Kamerafahrt oder ein Fenstergriff ist keine Stellabsicht.
            GetViewport().SetInputAsHandled();return;  // ↳ Kein Durchgriff auf das Objekt unter dem Pflaster.
        }  // ↳ Die übrigen Werkzeuge behalten ihre bisherige Bedienung.
        if(m.ButtonIndex==MouseButton.Left&&Ui.CompareBed(m.Position))return;  // ↳ Im Dichtevergleich wählt ein Klick ausschließlich die Bezugsfläche.
        if(Panel=="context"){Open("");return;}  // ↳ Führt den Zweig aus, wenn Panel=="context"
        if(m.ButtonIndex==MouseButton.Left&&m.DoubleClick&&Tool=="look"&&ToCell(m.Position,out var focus)!=null&&focus!=null){  // ↳ Der Doppelklick behält die Kamerafunktion des ausgewählten Objekts.
            pressWorld=false;Drag=null;  // ↳ Das Loslassen darf die Auswahl nicht erneut ausführen.
            if(!ObservePiece(focus,m.Position,true))Inspect(focus.Id,true);  // ↳ Beim Heranholen eines Stuhls oder Schirms dieselbe Einzelwahl behalten.
            return;  // ↳ Keine weitere Werkzeugaktion beginnen.
        }  // ↳ Ende der fokussierten Auswahl.
        if(m.ButtonIndex==MouseButton.Left){  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left
            if(PointSeedsActive){pressWorld=true;Drag=null;return;}  // ↳ Erfasst nur einen freien Weltklick, niemals ein Rechteck für die Aussaat.
            if(ShiftPhase&&CanPlan){  // ↳ Führt den Zweig aus, wenn ShiftPhase&&CanPlan
                if(InkBed)ShiftInk(m.Position);  // ↳ Versetzt freie Beetkonturen an ihrer ersten Ecke.
                else if(PrecisePath||FreeLocation)ShiftExact(m.Position);  // ↳ Setzt den ersten Linienpunkt oder das Objektzentrum auf den Mauspunkt.
                else if(ToCell(m.Position) is {} at)ShiftPlan(at,0);  // ↳ Verschiebt Rastervorlagen weiterhin in ganzen Metern.
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung ShiftPhase&&CanPlan
            ErasePhase=false;  // ↳ Setzt ErasePhase auf false
            if(m!=padClick&&BeginSiteDrag(m.Position)){GetViewport().SetInputAsHandled();return;}  // ↳ Erst nach Fenster-, Drehgriff- und Vorlagenbedienung den freien Entwurf greifen. A des Gamepads setzt ihn stattdessen ans Fadenkreuz, denn sein Loslassen erreicht keinen laufenden Griff.
            if(Nodes){BeginPoint(m.Position);return;}  // ↳ Führt den Zweig aus, wenn Nodes
            Drag=FinePixels||InkBed||PrecisePath?BuildingHover(m.Position):ToCell(m.Position);pressWorld=Drag!=null;  // ↳ Bewahrt die Position innerhalb einer Meterzelle, auch beim runden Mähpinsel.
            pressedPlot=PlotTool&&Drag is {} meter?DirectPlot(m.Position,meter):null;  // ↳ Merkt das Einzelziel auch dann getrennt, wenn später über mehrere Meter gezogen wird.
            if(LaneTool)BeginLane(m.Position);  // ↳ Beginnt die freie Weg- oder Zaunspur am genauen Druckpunkt.
            if(pressWorld&&Tool=="terrain"){  // ↳ Eine neue Erdspur ist von der letzten Auswahl unabhängig.
                interrupted=false;earthTrail=null;samples.Clear();Sample(Drag,false);  // ↳ Der erste Punkt zählt auch bei einem einzelnen Klick.
            }  // ↳ Ende der Geländeinitialisierung.
            if(pressWorld&&(Drawing||Tool=="zones")){  // ↳ Nur im freien Kartenbereich beginnen.
                if(InkBed)ClearInk();  // ↳ Jeden Strich mit dem ersten echten Bodenpunkt beginnen.
                interrupted=false;if(!Brush)Draft=null;eraseStroke=Brush&&(m.ShiftPressed||RoundBrush&&Eraser);redo=null;  // ↳ Setzt interrupted auf false;if(!Brush)Draft=null;eraseSt…
                NoteTime=0;lastStroke=null;samples.Clear();Sample(Drag,false);  // ↳ Setzt NoteTime auf 0
            }  // ↳ Ende von Bedingung pressWorld&&(Drawing||Tool=…
        }  // ↳ Ende von Bedingung m.ButtonIndex==MouseButton.Left
    }  // ↳ Ende von HandlePointer
}  // ↳ Ende von Main
