using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    readonly bool Filming=OS.GetCmdlineUserArgs().Contains("--tal-film");  // ↳ Initialisiert Filming mit OS.GetCmdlineUserArgs().Contains…
    int filmFrame;  // ↳ Legt filmFrame vom Typ int an
    IEnumerable<int> Hold(int frames){  // ↳ Definiert Hold mit Rückgabetyp IEnumerable<int>
        for(int i=0;i<(Filming?frames:1);i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<(Filming?frames:1)
    }  // ↳ Ende von Hold
    void KeyPress(Key key,bool control=false){  // ↳ Definiert die Aktion KeyPress
        QaInput=true;  // ↳ Setzt QaInput auf true
        try{_Input(new InputEventKey{Keycode=key,Pressed=true,CtrlPressed=control});}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{QaInput=false;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von KeyPress
    void MouseAt(Vector2 p,bool down=true,MouseButton button=MouseButton.Left){  // ↳ Definiert die Aktion MouseAt
        QaInput=true;  // ↳ Setzt QaInput auf true
        try{_Input(new InputEventMouseButton{Position=p,ButtonIndex=button,Pressed=down});}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally{QaInput=false;}  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
    }  // ↳ Ende von MouseAt
    void Choose(string key,int option){  // ↳ Definiert die Aktion Choose
        var field=Ui.Widget<OptionButton>(key);  // ↳ Initialisiert field mit Ui.Widget<OptionButton>(key)
        field.Select(option);field.EmitSignal(OptionButton.SignalName.ItemSelected,option);  // ↳ Ruft field.Select mit option auf
    }  // ↳ Ende von Choose
    IEnumerable<int> InteractionChecks(){  // ↳ Definiert InteractionChecks mit Rückgabetyp IEnumerable<int>
        phase="Bedienung";  // ↳ Setzt phase auf "Bedienung"
        var primary=Store;Store=new(System.IO.Path.Combine(QaDir,"tool-playthrough"));  // ↳ Initialisiert primary mit Store
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(0,0,1),26);World.Pitch=1.02f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(V.Pump==null&&V.F.Money==32&&V.Stock==0,"Handstart");  // ↳ Prüft „Handstart“
        KeyPress(Key.V);yield return 0;  // ↳ Ruft KeyPress mit Key.V auf
        Must(Panel=="station"&&Station==null,"Keine geschenkte Anlage");  // ↳ Prüft „Keine geschenkte Anlage“
        Hit("Standort planen");yield return 0;Plot(4,3);yield return 0;  // ↳ Löst „Standort planen“ im Test aus
        Must(!Ui.Named("Platzieren")&&V.Pump==null,"Kredit durch Vorschau");  // ↳ Prüft „Kredit durch Vorschau“
        KeyPress(Key.Escape);yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(Panel==""&&Anchor==null,"Escape zuerst lösen");  // ↳ Prüft „Escape zuerst lösen“
        KeyPress(Key.T);yield return 0;Plot(-1,2,2,0);  // ↳ Ruft KeyPress mit Key.T auf
        foreach(var f in Hold(6))yield return f;  // ↳ Verarbeitet jedes f aus Hold(6)
        var radius=Ui.Widget<HSlider>("radius");  // ↳ Initialisiert radius mit Ui.Widget<HSlider>("radius")
        // Exercise the real viewport dispatch in addition to the widget signals.
        var track=radius.GetGlobalRect();  // ↳ Initialisiert track mit radius.GetGlobalRect()
        Vector2 click=track.Position+track.Size*new Vector2(.42f,.5f);  // ↳ Initialisiert click mit track.Position+track.Size*new Vector2(.42f…
        QaInput=true;  // ↳ Setzt QaInput auf true
        GetViewport().PushInput(new InputEventMouseButton{Position=click,ButtonIndex=MouseButton.Left,Pressed=true},true);  // ↳ Ruft GetViewport().PushInput auf
        GetViewport().PushInput(new InputEventMouseButton{Position=click,ButtonIndex=MouseButton.Left,Pressed=false},true);  // ↳ Ruft GetViewport().PushInput auf
        QaInput=false;  // ↳ Setzt QaInput auf false
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(EarthRadius==2&&Selection?.A==new Cell(-1,2),"Maus auf Regler statt Welt "+EarthRadius);  // ↳ Prüft EarthRadius==2&&Selection?.A=…
        Ui.Widget<SpinBox>("step.number").Value=30;  // ↳ Setzt Ui.Widget<SpinBox>("step… auf 30
        foreach(var f in Hold(11))yield return f;  // ↳ Verarbeitet jedes f aus Hold(11)
        Must(EarthQuote is {Ok:true}&&V.F.Money==32&&V.S.Terrain==null,"Vorschau unverbindlich");  // ↳ Prüft „Vorschau unverbindlich“
        Shot("brush");  // ↳ Ruft Shot mit "brush" auf
        Hit("Schnell supply");yield return 0;Hit("Fortsetzen");yield return 0;  // ↳ Löst „Schnell supply“ im Test aus
        Must(Selection is {Radius:2,Step:3}&&V.F.Money==32,"Unterbrochene Planung");  // ↳ Prüft „Unterbrochene Planung“
        Hit("Leeren");yield return 0;  // ↳ Löst „Leeren“ im Test aus
        Hit("Beete");yield return 0;Hit("Beetgruppe");yield return 0;  // ↳ Öffnet die Abstandsregler der Beetgruppe.
        Hit("Rechteck");yield return 0;Plot(-5,0,10,5);  // ↳ Zieht das Rechteck für den Abstandsvergleich auf.
        foreach(var f in Hold(7))yield return f;  // ↳ Verarbeitet jedes f aus Hold(7)
        int n=BedPreview!.Ready.Count;  // ↳ Initialisiert n mit BedPreview!.Ready.Count
        Ui.Widget<HSlider>("rows").Value=1;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("rows")… auf 1
        Ui.Widget<SpinBox>("beds.number").Value=1;  // ↳ Setzt Ui.Widget<SpinBox>("beds… auf 1
        foreach(var f in Hold(11))yield return f;  // ↳ Verarbeitet jedes f aus Hold(11)
        Must(BedPreview!.Ready.Count<n&&V.F.Tiles.Count==0,"Rasterabstand");  // ↳ Prüft „Rasterabstand“
        Shot("plan-beds");KeyPress(Key.Z,true);yield return 0;  // ↳ Ruft Shot mit "plan-beds" auf
        Must(Draft==null&&V.F.Tiles.Count==0,"Rückgängig");KeyPress(Key.Y,true);yield return 0;  // ↳ Prüft „Rückgängig“
        Must(Draft!=null&&BedPreview!.Ready.Count>0,"Wiederholen");  // ↳ Prüft „Wiederholen“
        Hit("Lösen");yield return 0;  // ↳ Löst „Lösen“ im Test aus
        Ui.Widget<HSlider>("rows").Value=0;Ui.Widget<HSlider>("beds").Value=0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("rows")… auf 0
        Plot(0,0,4,0);yield return 0;Hit("Beete anlegen");yield return 0;  // ↳ Ruft Plot auf
        Hit("Schnell jobs");  // ↳ Löst „Schnell jobs“ im Test aus
        foreach(var f in Hold(12)){V.Advance(.1);yield return f;}  // ↳ Verarbeitet jedes f aus Hold(12)
        Must(V.Busy,"Auftrag sichtbar");Shot("jobs");Drain();yield return 0;  // ↳ Prüft „Auftrag sichtbar“
        KeyPress(Key.Z);yield return 0;Choose("selection",1);yield return 0;  // ↳ Ruft KeyPress mit Key.Z auf
        SketchInput(new(0,0),new(4,0));yield return 0;Must(GroupIds.Count==3,"Pinsel wählt drei Beete");  // ↳ Ruft SketchInput auf
        Choose("selection",2);yield return 0;SketchInput(new(1,0),new(2,0),new(2,1),new(1,1));yield return 0;  // ↳ Ruft Choose auf
        Must(GroupIds.Count==1,"Kontur wählt zwei ab");  // ↳ Prüft „Kontur wählt zwei ab“
        Shot("selection");KeyPress(Key.F,true);yield return 0;  // ↳ Ruft Shot mit "selection" auf
        string latin=Valley.Content.Goods["radish"].Latin;  // ↳ Initialisiert latin mit Valley.Content.Goods["radish"].Latin
        Must(latin.Length>1,"Botanischer Name");  // ↳ Prüft „Botanischer Name“
        var search=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("global")
        search.GrabFocus();search.Text=latin[..Math.Min(latin.Length,7)];  // ↳ Ruft search.GrabFocus auf
        search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);KeyPress(Key.B);  // ↳ Ruft search.EmitSignal auf
        foreach(var f in Hold(8))yield return f;  // ↳ Verarbeitet jedes f aus Hold(8)
        Must(Panel=="find"&&Ui.Editing,"Tastenschutz");  // ↳ Prüft „Tastenschutz“
        Shot("finder");Hit("Treffer Radieschen");yield return 0;  // ↳ Ruft Shot mit "finder" auf
        Must(Panel=="seeds"&&Crop=="radish","Suchergebnis");  // ↳ Prüft „Suchergebnis“
        Plot(0,0,4,0);Drain();yield return 0;Hit("Gießen");yield return 0;Plot(0,0,4,0);Drain();yield return 0;  // ↳ Ruft Plot auf
        for(int i=0;i<2;i++){Hit("Ausruhen");yield return 0;Hit("Ruhe beginnen");Drain();yield return 0;}  // ↳ Wiederholt den Schritt, solange i<2
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var p=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(0,0)) with{Y=0}));  // ↳ Initialisiert p mit World.Eye.UnprojectPosition(World.OnGround…
        MouseAt(p,true,MouseButton.Right);MouseAt(p,false,MouseButton.Right);  // ↳ Ruft MouseAt auf
        foreach(var f in Hold(8))yield return f;  // ↳ Verarbeitet jedes f aus Hold(8)
        Must(Panel=="context"&&Target?.Grows==true,"Kontext am Beet");  // ↳ Prüft „Kontext am Beet“
        Shot("context");Hit("Details öffnen");  // ↳ Ruft Shot mit "context" auf
        foreach(var f in Hold(9))yield return f;  // ↳ Verarbeitet jedes f aus Hold(9)
        Must(Panel=="info"&&V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Ready),"Inspektor");Shot("inspector");  // ↳ Prüft „Inspektor“
        Hit("Ernten");Drain();Open("");yield return 0;Hit("Ernten");yield return 0;Plot(2,0,2,0);Drain();yield return 0;Must(V.Stock==3*DataYield(),"Ernte");  // ↳ Löst „Ernten“ im Test aus
        Hit("Schnell supply");  // ↳ Löst „Schnell supply“ im Test aus
        foreach(var f in Hold(9))yield return f;  // ↳ Verarbeitet jedes f aus Hold(9)
        Shot("inventory");Hit("Anbieten radish");yield return 0;  // ↳ Ruft Shot mit "inventory" auf
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Ui.Widget<SpinBox>("quantity.number").Value=2;  // ↳ Setzt Ui.Widget<SpinBox>("quantity… auf 2
        foreach(var f in Hold(11))yield return f;  // ↳ Verarbeitet jedes f aus Hold(11)
        Must(Amount==2&&V.F.Money==cash&&V.Stock==3*DataYield(),$"Angebot zunächst unverbindlich {Amount}/{V.Stock}");  // ↳ Prüft Amount==2&&V.F.Money==cash&&V…
        Shot("dispatch");  // ↳ Ruft Shot mit "dispatch" auf
        Hit("Zum Markt bringen");yield return 0;  // ↳ Löst „Zum Markt bringen“ im Test aus
        Must(V.Selling&&V.F.Money==cash,"Keine vorzeitige Zahlung");  // ↳ Prüft „Keine vorzeitige Zahlung“
        foreach(var f in Hold(12)){V.Advance(.18);yield return f;}  // ↳ Verarbeitet jedes f aus Hold(12)
        Drain();yield return 0;Must(V.Stock==3*DataYield()-2&&V.F.Money>cash,"Übergabe bezahlt");  // ↳ Ruft Drain auf
        KeyPress(Key.J);foreach(var f in Hold(8))yield return f;  // ↳ Ruft KeyPress mit Key.J auf
        Shot("ledger");Open("");  // ↳ Ruft Shot mit "ledger" auf
        LoadWorld(Valley.Create(263));EarnGarden();  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(0,0,1),28);World.Pitch=1.10f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        foreach(var f in Hold(11))yield return f;  // ↳ Verarbeitet jedes f aus Hold(11)
        cash=V.F.Money;  // ↳ Setzt cash auf V.F.Money
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;Hit("Raster");yield return 0;  // ↳ Vergleicht den bisherigen Pflasterpreis je ganzem Meterfeld.
        Plot(-4,-3,8,0);foreach(var f in Hold(6))yield return f;  // ↳ Ruft Plot auf
        Ui.Widget<HSlider>("path").Value=2;yield return 0;Choose("paving",1);  // ↳ Setzt Ui.Widget<HSlider>("path")… auf 2
        foreach(var f in Hold(11))yield return f;  // ↳ Verarbeitet jedes f aus Hold(11)
        Must(V.F.Money==cash&&RoadOK&&Pavers,"Pflaster "+RoadHint);Shot("plan-road");  // ↳ Prüft V.F.Money==cash&&RoadOK&&Pavers
        var count=RoadPreview.Count;  // ↳ Initialisiert count mit RoadPreview.Count
        Hit("Strecke bauen");yield return 0;  // ↳ Löst „Strecke bauen“ im Test aus
        Must(V.F.Money==cash-count*3&&V.At(new(-4,-3))?.Pavers==true,"Belag und Preis");  // ↳ Prüft „Belag und Preis“
        Hit("Geräteschuppen");yield return 0;Plot(-2,6);foreach(var f in Hold(6))yield return f;  // ↳ Löst „Geräteschuppen“ im Test aus
        Ui.Widget<HSlider>("bays").Value=2;  // ↳ Setzt Ui.Widget<HSlider>("bays")… auf 2
        foreach(var f in Hold(11))yield return f;Shot("plan-bays");  // ↳ Verarbeitet jedes f aus Hold(11)
        int capacity=V.Capacity;  // ↳ Initialisiert capacity mit V.Capacity
        Hit("Platzieren");yield return 0;  // ↳ Löst „Platzieren“ im Test aus
        Must(V.Capacity==capacity+80&&Target is {Bays:2},"Erweiterung");  // ↳ Prüft „Erweiterung“
        // Natural rain from the regular weather sequence for the earned garden. Dry spells raise
        // prices, so the garden may be paid off on a dry day. Then the next rain is awaited.
        phase="Regen auf dem Hof";  // ↳ Setzt phase auf "Regen auf dem Hof"
        for(int i=0;i<21&&V.F.Weather!="rain";i++)Must(V.Finish().Ok,"Warten auf Regen");  // ↳ Wiederholt den Schritt, solange i<21&&V.F.Weather!="rain"
        Must(V.F.Weather=="rain"&&V.F.Tiles.Count==6&&V.F.Tiles.All(t=>t.Soil.Moisture==100),"Nasse Erde an Tag "+V.F.Day);  // ↳ Prüft V.F.Weather=="rain"&&V.F.Tiles…
        Inspect(V.At(new(0,0))!.Id,false);yield return 0;Hit("Karte");yield return 0;Hit("Wasser");  // ↳ Ruft Inspect auf
        foreach(var f in Hold(14))yield return f;  // ↳ Verarbeitet jedes f aus Hold(14)
        Must(Overlay=="water"&&Target?.Kind=="bed"&&V.S.Water.OpenGround==100,"Regenkarte");  // ↳ Prüft „Regenkarte“
        Shot("rain");Hit("Karte");yield return 0;Hit("Karte Ansicht");yield return 0;  // ↳ Öffnet die Kameraauswahl mit angezeigter Regenkarte.
        Must(Target==V.At(new(0,0))&&Overlay=="water"&&Panel=="info","Beet neben der Kartenansicht");  // ↳ Beim Blättern bleibt der Beetinspektor an seinem Ziel.
        Hit("Karte Ebenen");yield return 0;Hit("Wasser");yield return 0;  // ↳ Schaltet die Bodenfeuchte über den ursprünglichen Weg wieder aus.
        KeyPress(Key.V);yield return 0;Hit("Standort planen");yield return 0;Plot(4,4);yield return 0;  // ↳ Ruft KeyPress mit Key.V auf
        Hit("Platzieren");yield return 0;Must(Target?.Kind=="pump","Pumpenkauf");  // ↳ Löst „Platzieren“ im Test aus
        Hit("Programm und Wartung");yield return 0;  // ↳ Löst „Programm und Wartung“ im Test aus
        var before=V.CurrentStation();Ui.Widget<HSlider>("reach").Value=5;yield return 0;  // ↳ Initialisiert before mit V.CurrentStation()
        Ui.Widget<SpinBox>("threshold.number").Value=65;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("threshold… auf 65
        Ui.Widget<HSlider>("quota").Value=19;  // ↳ Setzt Ui.Widget<HSlider>("quota")… auf 19
        yield return 0;Ui.Widget<CheckButton>("fine-dose").ButtonPressed=true;  // ↳ Gibt 0 als nächsten Wert aus
        foreach(var f in Hold(12))yield return f;  // ↳ Verarbeitet jedes f aus Hold(12)
        Must(before==V.CurrentStation()&&Station is {Radius:5,Limit:65,Quota:19,Fine:true},"Programm bleibt Entwurf");  // ↳ Prüft „Programm bleibt Entwurf“
        Shot("pumpdesk");Hit("Programm übernehmen");yield return 0;  // ↳ Ruft Shot mit "pumpdesk" auf
        Must(ValleyStore.Decode(ValleyStore.Encode(V)).CurrentStation()==Station,"Anlage gespeichert");  // ↳ Prüft „Anlage gespeichert“
        Must(Panel=="station"&&Ui.RoleOf("Zum Gerät")==FaceRole.Flat&&Ui.LinkLead("Zum Gerät")=="open",$"Weg von der Regenstation zur Pumpe als Verweis ↗ · {Panel} {Ui.RoleOf("Zum Gerät")} {Ui.LinkLead("Zum Gerät")}");  // ↳ Vorher eine Platte; „Zum“ allein zeigte ← wie ein Rückweg (BP-105.05).
        Hit("Mehr");yield return 0;Hit("Schnell inbox");foreach(var f in Hold(8))yield return f;Shot("notices");  // ↳ Löst „Mehr“ im Test aus
        Must(News.Count>=4,"Ereignisse");Hit("Zum Ort");yield return 0;  // ↳ Prüft „Ereignisse“
        Must(Panel=="info"&&Target?.Kind=="pump","Verweis auf Pumpe");  // ↳ Prüft „Verweis auf Pumpe“
        Hit("Einklappen");yield return 0;Hit("Öffnen");yield return 0;  // ↳ Löst „Einklappen“ im Test aus
        Hit("Anheften");yield return 0;Must(Desk.Pinned,"Fixieren");  // ↳ Löst „Anheften“ im Test aus
        KeyPress(Key.F4);yield return 0;  // ↳ Ruft KeyPress mit Key.F4 auf
        Ui.Widget<HSlider>("scale").Value=92;Ui.Widget<SpinBox>("fontsize.number").Value=110;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("scale")… auf 92
        // Seit Godot 4.8 kommt die Einheit über SpinBox.Format, das Prozentzeichen steht wie vorher hinter der Zahl.
        Must(Ui.Widget<SpinBox>("fontsize.number").GetLineEdit().Text=="110 %","Zahlenfeld mit Prozent");  // ↳ Prüft „Zahlenfeld mit Prozent“
        Choose("dock",0);yield return 0;  // ↳ Ruft Choose auf
        Hit("Taste ändern");yield return 0;KeyPress(Key.W);yield return 0;Must(Listening,"Reservierte Taste");  // ↳ Löst „Taste ändern“ im Test aus
        KeyPress(Key.P);foreach(var f in Hold(9))yield return f;  // ↳ Ruft KeyPress mit Key.P auf
        Shot("settings");  // ↳ Ruft Shot mit "settings" auf
        Hit("Speichern und schließen");yield return 0;  // ↳ Löst „Speichern und schließen“ im Test aus
        GetDesk(1);Must(Desk.Size==100,"Zweites Profil");GetDesk(0);  // ↳ Ruft GetDesk mit 1 auf
        Must(Desk is {Size:92,Text:110,Pinned:true,Dock:-1}&&Shortcut("find")==Key.P,"Profil wiederhergestellt");  // ↳ Prüft „Profil wiederhergestellt“
        KeyPress(Key.P);yield return 0;Must(Panel=="find","Alternative Taste");  // ↳ Ruft KeyPress mit Key.P auf
        Hit("Anheften");yield return 0;  // ↳ Löst „Anheften“ im Test aus
        MouseAt(new(100,166));QaInput=true;  // ↳ Ruft MouseAt mit new(100,166) auf
        _Input(new InputEventMouseMotion{Position=new(550,210)});QaInput=false;yield return 0;  // ↳ Ruft _Input auf
        MouseAt(new(550,210),false);yield return 0;  // ↳ Ruft MouseAt auf
        Must(Desk.Dock==0&&Desk.X>400&&!V.Busy,"Verschieben ohne Weltklick");  // ↳ Prüft „Verschieben ohne Weltklick“
        KeyPress(Key.F4);yield return 0;Hit("Profil zurücksetzen");yield return 0;Hit("Speichern und schließen");yield return 0;  // ↳ Ruft KeyPress mit Key.F4 auf
        Must(Desk.Size==100&&Desk.Dock==1&&Shortcut("find")==Key.L,"Standardprofil");  // ↳ Prüft „Standardprofil“
        KeyPress(Key.F6);yield return 0;Must(Ui.HasCursor,"Tastaturfokus");  // ↳ Ruft KeyPress mit Key.F6 auf
        KeyPress(Key.Escape);yield return 0;Must(!Ui.HasCursor&&Panel=="","Fokus lösen");  // ↳ Ruft KeyPress mit Key.Escape auf
        phase="Bodenreserve nach dem Regen";  // ↳ Setzt phase auf "Bodenreserve nach dem Regen"
        for(int i=0;i<10&&V.F.Weather=="rain";i++){Must(V.Finish().Ok,"Tag abschließen");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<10&&V.F.Weather=="rain"
        Inspect(V.At(new(0,0))!.Id,false);yield return 0;Hit("Karte");yield return 0;Hit("Wasser");  // ↳ Ruft Inspect auf
        foreach(var f in Hold(15))yield return f;  // ↳ Verarbeitet jedes f aus Hold(15)
        Must(V.S.Water.OpenGround==75&&V.F.Tiles.All(t=>t.Soil.Moisture==75),"Feuchte bei Trockenwetter");  // ↳ Prüft „Feuchte bei Trockenwetter“
        Shot("after-rain");Open("");Overlay="";  // ↳ Ruft Shot mit "after-rain" auf
        GD.Print("OK Regenkarte · sechs offene Beete bei 100 % am Regentag und 75 % Restfeuchte am ersten trockenen Morgen");  // ↳ Gibt "OK Regenkarte · sechs offene… aus
        phase="Zeitung und Hofrat";  // ↳ Setzt phase auf "Zeitung und Hofrat"
        KeyPress(Key.J);yield return 0;Hit("Der Talbote");yield return 0;  // ↳ Ruft KeyPress mit Key.J auf
        Must(Panel=="paper"&&V.F.World.News.Count>0&&V.Edition().Any(),"Ausgabe mit Nachrichten");  // ↳ Prüft „Ausgabe mit Nachrichten“
        Hit("Zum Beet");yield return 0;  // ↳ Löst „Zum Beet“ im Test aus
        Must(Panel=="info"&&Target?.Grows==true,"Hofrat zum richtigen Beet");  // ↳ Prüft „Hofrat zum richtigen Beet“
        GD.Print("OK Talbote · Hofbuch, Ausgabe und Hofrat verweisen auf das vorhandene Beet");  // ↳ Gibt "OK Talbote · Hofbuch, Ausgabe… aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var beforePhoto=ValleyStore.Encode(V);  // ↳ Initialisiert beforePhoto mit ValleyStore.Encode(V)
        KeyPress(Key.F10);yield return 0;  // ↳ Ruft KeyPress mit Key.F10 auf
        Must(Photo&&Frozen&&!Ui.Visible,"Fotomodus");  // ↳ Prüft „Fotomodus“
        MouseAt(new(510,410));MouseAt(new(510,410),false);KeyPress(Key.B);KeyPress(Key.Space);  // ↳ Ruft MouseAt mit new(510,410) auf
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(!Photo&&Ui.Visible&&Panel==""&&beforePhoto.SequenceEqual(ValleyStore.Encode(V)),"Sperre und Rückkehr");  // ↳ Prüft „Sperre und Rückkehr“
        GD.Print("OK Fotomodus · F10, Pause, HUD, Eingabesperre, Escape und Zustand");  // ↳ Gibt "OK Fotomodus · F10, Pause, HUD,… aus
        World.Focus(new(0,0,1),28);World.Pitch=1.1f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Löst „Saatgut“ im Test aus
        Choose("density",2);yield return 0;  // ↳ Ruft Choose auf
        Must(Density==1&&beforePhoto.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        bool shortOnSeed=V.FreeSeed("radish")<2;  // ↳ Initialisiert shortOnSeed mit V.FreeSeed("radish")<2
        Plot(0,0);Drain();yield return 0;  // ↳ Ruft Plot auf
        if(shortOnSeed){  // ↳ Führt den Zweig aus, wenn shortOnSeed
            Must(!V.Busy&&beforePhoto.SequenceEqual(ValleyStore.Encode(V))&&Note.Contains("Saatgut"),"Saatmangel ohne Buchung");  // ↳ Prüft „Saatmangel ohne Buchung“
            Must(V.Buy("radish",2).Ok,"Saat nachkaufen");yield return 0;Plot(0,0);Drain();yield return 0;  // ↳ Prüft „Saat nachkaufen“
        }  // ↳ Ende von Bedingung shortOnSeed
        Must(V.F.Find(V.At(new(0,0))!.Id) is {Crop:"radish",Density:1},"Abstand per Palette");  // ↳ Prüft „Abstand per Palette“
        GD.Print("OK Saatpalette · Eng wählen, unverbindliche Vorschau, Aussaat im 3D-Client");  // ↳ Gibt "OK Saatpalette · Eng wählen,… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        KeyPress(Key.J);yield return 0;Hit("Dorfhandel");yield return 0;  // ↳ Ruft KeyPress mit Key.J auf
        Shot("village-prices");  // ↳ Ruft Shot mit "village-prices" auf
        Must(Frozen&&Panel=="village"&&V.RequestQuote()==null,"Erste Ausgabe ohne Kaufzusage");  // ↳ Prüft „Erste Ausgabe ohne Kaufzusage“
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.ToArray(),"pumpkin"));yield return 0;  // ↳ Ruft Choose auf
        Shot("village-buyers");  // ↳ Ruft Shot mit "village-buyers" auf
        Must(V.F.World.Draws==0&&V.F.World.Wallet.Count==0,"Interesse ohne Geschäft");  // ↳ Prüft „Interesse ohne Geschäft“
        var toggle=Ui.Widget<CheckButton>("alerts");  // ↳ Initialisiert toggle mit Ui.Widget<CheckButton>("alerts")
        toggle.ButtonPressed=false;yield return 0;  // ↳ Setzt toggle.ButtonPressed auf false
        Must(!V.F.Options.Opportunities,"Anfragen abschalten");  // ↳ Prüft „Anfragen abschalten“
        toggle.ButtonPressed=true;yield return 0;  // ↳ Setzt toggle.ButtonPressed auf true
        Must(V.F.Options.Opportunities,"Anfragen zulassen");  // ↳ Prüft „Anfragen zulassen“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(Panel=="","Dorfhandel schließen");  // ↳ Prüft „Dorfhandel schließen“
        NoteTime=0;  // ↳ Setzt NoteTime auf 0
        var garden=new Cell(0,0);  // ↳ Initialisiert garden mit ein neues Objekt vom Typ Cell
        Must(V.Order("hoe",garden).Ok,"Handbeet");Drain();  // ↳ Prüft „Handbeet“
        Must(V.Order("sow",garden,"radish").Ok,"Saat");Drain();  // ↳ Prüft „Saat“
        for(int i=0;i<5&&!V.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<5&&!V.F.Tiles.Single().Ready
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(V.Order("water",garden).Ok,"Gießweg");Drain();}  // ↳ Führt den Zweig aus, wenn !V.Game.Wet(V.F.Tiles.Single())
            Must(V.Finish().Ok,"Wachstum");  // ↳ Prüft „Wachstum“
        }  // ↳ Ende von Zählschleife
        Must(V.Order("harvest",garden).Ok,"Ernte");Drain();  // ↳ Prüft „Ernte“
        Must(V.Finish().Ok&&V.F.World.Open!=null,"Bestellung aus der Ernte");  // ↳ Prüft „Bestellung aus der Ernte“
        KeyPress(Key.J);yield return 0;Hit("Der Talbote");yield return 0;  // ↳ Ruft KeyPress mit Key.J auf
        Hit("Dorfhandel");yield return 0;  // ↳ Löst „Dorfhandel“ im Test aus
        Shot("village-request");  // ↳ Ruft Shot mit "village-request" auf
        decimal reward=V.F.World.Open!.Reward;  // ↳ Initialisiert reward mit V.F.World.Open!.Reward
        var state=ValleyStore.Encode(V);  // ↳ Initialisiert state mit ValleyStore.Encode(V)
        Choose("price-history",1);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.Widget<OptionButton>("price-history").Selected==1&&state.SequenceEqual(ValleyStore.Encode(V)),"Preisvergleich ohne Buchung");  // ↳ Prüft „Preisvergleich ohne Buchung“
        Hit("Lieferung starten");yield return 0;  // ↳ Löst „Lieferung starten“ im Test aus
        Must(Panel==""&&V.Selling&&V.F.Money==32&&V.Stock==1,"Kein Erlös bei Zusage");  // ↳ Prüft „Kein Erlös bei Zusage“
        Slot=2;Must(Save(false),"Lieferung speichern");Load(2);yield return 0;  // ↳ Setzt Slot auf 2
        Must(V.Selling&&V.Player.Jobs.Last().Request!=0,"Lieferung laden");  // ↳ Prüft „Lieferung laden“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.F.Money==32+reward&&V.Stock==0&&V.F.World.Deliveries==1,"Übergabe buchen");  // ↳ Prüft „Übergabe buchen“
        Hit("Handel");yield return 0;Hit("Dorfhandel");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Must(V.F.World.Open==null&&V.F.World.Memory.Count==2,"Dorfverlauf");  // ↳ Prüft „Dorfverlauf“
        Hit("Hofbuch");yield return 0;  // ↳ Löst „Hofbuch“ im Test aus
        Must(Panel=="ledger"&&V.F.Log.Gain==reward,"Hofbuch und Anfrage");  // ↳ Prüft „Hofbuch und Anfrage“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK Dorfhandel · Schalter, Talbote, Preisvergleich, Handernte, Zusage, Speichern, Übergabe und Hofbuch");  // ↳ Gibt "OK Dorfhandel · Schalter,… aus
        LoadWorld(Valley.Create(263,"Tom",true));yield return 0;  // ↳ Ruft LoadWorld auf
        // Bis 17:00 Uhr, in Spielminuten unabhängig von der Tageslänge.
        V.Advance(600/Valley.ClockRate);yield return 0;  // ↳ Rückt die Simulation um 600/Valley.ClockRate vor
        var active=ValleyStore.Encode(V);  // ↳ Initialisiert active mit ValleyStore.Encode(V)
        Hit("Ausruhen");yield return 0;  // ↳ Löst „Ausruhen“ im Test aus
        Ui.Widget<HSlider>("wake").Value=390;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("wake")… auf 390
        Must(Frozen&&WakeMinute==390&&active.SequenceEqual(ValleyStore.Encode(V)),"Ruhevorschau");  // ↳ Prüft „Ruhevorschau“
        Hit("Später");yield return 0;  // ↳ Löst „Später“ im Test aus
        Must(WakeMinute==395,"Wecker in Fünf-Minuten-Schritten");  // ↳ Prüft „Wecker in Fünf-Minuten-Schritten“
        Hit("Früher");yield return 0;Shot("wake-setting");  // ↳ Löst „Früher“ im Test aus
        Hit("Ruhe beginnen");yield return 0;  // ↳ Löst „Ruhe beginnen“ im Test aus
        Must(V.Sleeping&&V.F.Minutes>1000,"Schlaf zu Hause");  // ↳ Prüft „Schlaf zu Hause“
        KeyPress(Key.Space);double stopped=V.F.Minutes;  // ↳ Ruft KeyPress mit Key.Space auf
        Simulate(2);KeyPress(Key.B);yield return 0;  // ↳ Ruft Simulate mit 2 auf
        Must(Paused&&Panel==""&&V.F.Minutes==stopped,"Ruhepause und Eingabeschutz");  // ↳ Prüft „Ruhepause und Eingabeschutz“
        KeyPress(Key.Space);Simulate(1.6f);yield return 0;  // ↳ Ruft KeyPress mit Key.Space auf
        Must(V.F.Day==2&&V.Sleeping&&V.F.Reports.Count==1,"Mitternacht im Schlaf");  // ↳ Prüft „Mitternacht im Schlaf“
        Shot("night");Must(Save(false),"Schlaf speichern");Load(Slot);yield return 0;  // ↳ Ruft Shot mit "night" auf
        Must(V.Sleeping&&V.Remaining>0,"Schlaf fortgesetzt");  // ↳ Prüft „Schlaf fortgesetzt“
        Simulate(3);yield return 0;  // ↳ Ruft Simulate mit 3 auf
        Must(!V.Resting&&V.F.Minutes==390&&V.F.Day==2&&V.S.Body.Hunger>0&&V.S.Body.Thirst>0,"Wecker 06:30");  // ↳ Prüft „Wecker 06:30“
        Must(WakeTime>0,"Aufwachhinweis");Shot("morning");  // ↳ Prüft „Aufwachhinweis“
        Hit("Aufwachhinweis");yield return 0;  // ↳ Löst „Aufwachhinweis“ im Test aus
        Must(Panel=="paper"&&V.F.Money==32,"Aufwachen zum Talboten");  // ↳ Prüft „Aufwachen zum Talboten“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Ausruhen");yield return 0;Hit("Trinken");Drain();yield return 0;  // ↳ Löst „Ausruhen“ im Test aus
        Must(V.S.Water.Total==1,"Durst löschen");  // ↳ Prüft „Durst löschen“
        Hit("Ausruhen");yield return 0;Hit("Heute");yield return 0;  // ↳ Löst „Ausruhen“ im Test aus
        Ui.Widget<HSlider>("wake").Value=620;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("wake")… auf 620
        Hit("Ruhe beginnen");yield return 0;  // ↳ Löst „Ruhe beginnen“ im Test aus
        Simulate(.1f);yield return 0;Hit("Aufstehen");yield return 0;  // ↳ Ruft Simulate mit .1f auf
        Must(!V.Resting&&V.F.Day==2&&V.F.Minutes<620,"Freiwillig früher aufstehen");  // ↳ Prüft „Freiwillig früher aufstehen“
        V.F.Minutes=1439;Simulate((float)(1/Valley.ClockRate));yield return 0;  // ↳ Setzt V.F.Minutes auf 1439
        Must(V.F.Day==3&&V.F.Minutes==0&&V.F.Reports.Count==2,"Uhr läuft über Mitternacht");  // ↳ Prüft „Uhr läuft über Mitternacht“
        GD.Print("OK Ausruhen · Schieberegler, Pause, Schlaf sichern, 06:30, Trinken, Wecken und 23:59 auf 00:00");  // ↳ Gibt "OK Ausruhen · Schieberegler,… aus
        Store=primary;  // ↳ Setzt Store auf primary
        GD.Print("OK Bedienung · acht Referenzmenüs · Maus, Felder, Kontext, Suche, Meldungen, Fenster, Profile, Eingabeschutz und Kaufprüfung");  // ↳ Gibt "OK Bedienung · acht… aus
    }  // ↳ Ende von InteractionChecks
}  // ↳ Ende von Main
