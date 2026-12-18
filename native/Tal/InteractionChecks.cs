using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    readonly bool Filming=OS.GetCmdlineUserArgs().Contains("--tal-film");
    int filmFrame;
    IEnumerable<int> Hold(int frames){
        for(int i=0;i<(Filming?frames:1);i++)yield return 0;
    }
    void KeyPress(Key key,bool control=false){
        QaInput=true;
        try{_Input(new InputEventKey{Keycode=key,Pressed=true,CtrlPressed=control});}
        finally{QaInput=false;}
    }
    void MouseAt(Vector2 p,bool down=true,MouseButton button=MouseButton.Left){
        QaInput=true;
        try{_Input(new InputEventMouseButton{Position=p,ButtonIndex=button,Pressed=down});}
        finally{QaInput=false;}
    }
    void Choose(string key,int option){
        var field=Ui.Widget<OptionButton>(key);
        field.Select(option);field.EmitSignal(OptionButton.SignalName.ItemSelected,option);
    }
    IEnumerable<int> InteractionChecks(){
        phase="Bedienung";
        var primary=Store;Store=new(System.IO.Path.Combine(QaDir,"tool-playthrough"));
        LoadWorld(Valley.Create(263));
        World.Focus(new(0,0,1),26);World.Pitch=1.02f;World.Yaw=0;
        yield return 0;yield return 0;
        Must(V.Pump==null&&V.F.Money==32&&V.Stock==0,"Handstart");
        KeyPress(Key.V);yield return 0;
        Must(Panel=="station"&&Station==null,"Keine geschenkte Anlage");
        Hit("Standort planen");yield return 0;Plot(4,3);yield return 0;
        Must(!Ui.Named("Platzieren")&&V.Pump==null,"Kredit durch Vorschau");
        KeyPress(Key.Escape);yield return 0;KeyPress(Key.Escape);yield return 0;
        Must(Panel==""&&Anchor==null,"Escape zuerst lösen");
        KeyPress(Key.T);yield return 0;Plot(-1,2,2,0);
        foreach(var f in Hold(6))yield return f;
        var radius=Ui.Widget<HSlider>("radius");
        // Exercise the real viewport dispatch in addition to the widget signals.
        var track=radius.GetGlobalRect();
        Vector2 click=track.Position+track.Size*new Vector2(.42f,.5f);
        QaInput=true;
        GetViewport().PushInput(new InputEventMouseButton{Position=click,ButtonIndex=MouseButton.Left,Pressed=true},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=click,ButtonIndex=MouseButton.Left,Pressed=false},true);
        QaInput=false;
        yield return 0;
        Must(EarthRadius==2&&Selection?.A==new Cell(-1,2),"Maus auf Regler statt Welt "+EarthRadius);
        Ui.Widget<SpinBox>("step.number").Value=30;
        foreach(var f in Hold(11))yield return f;
        Must(EarthQuote is {Ok:true}&&V.F.Money==32&&V.S.Terrain==null,"Vorschau unverbindlich");
        Shot("brush");
        Hit("Schnell supply");yield return 0;Hit("Fortsetzen");yield return 0;
        Must(Selection is {Radius:2,Step:3}&&V.F.Money==32,"Unterbrochene Planung");
        Hit("Leeren");yield return 0;
        Hit("Beete");yield return 0;Plot(-5,0,10,5);
        foreach(var f in Hold(7))yield return f;
        int n=BedPreview!.Ready.Count;
        Ui.Widget<HSlider>("rows").Value=1;yield return 0;
        Ui.Widget<SpinBox>("beds.number").Value=1;
        foreach(var f in Hold(11))yield return f;
        Must(BedPreview!.Ready.Count<n&&V.F.Tiles.Count==0,"Rasterabstand");
        Shot("plan-beds");KeyPress(Key.Z,true);yield return 0;
        Must(Draft==null&&V.F.Tiles.Count==0,"Rückgängig");KeyPress(Key.Y,true);yield return 0;
        Must(Draft!=null&&BedPreview!.Ready.Count>0,"Wiederholen");
        Hit("Lösen");yield return 0;
        Ui.Widget<HSlider>("rows").Value=0;Ui.Widget<HSlider>("beds").Value=0;yield return 0;
        Plot(0,0,4,0);yield return 0;Hit("Beete anlegen");yield return 0;
        Hit("Schnell jobs");
        foreach(var f in Hold(12)){V.Advance(.1);yield return f;}
        Must(V.Busy,"Auftrag sichtbar");Shot("jobs");Drain();yield return 0;
        KeyPress(Key.Z);yield return 0;Choose("selection",1);yield return 0;
        SketchInput(new(0,0),new(4,0));yield return 0;Must(GroupIds.Count==3,"Pinsel wählt drei Beete");
        Choose("selection",2);yield return 0;SketchInput(new(1,0),new(2,0),new(2,1),new(1,1));yield return 0;
        Must(GroupIds.Count==1,"Kontur wählt zwei ab");
        Shot("selection");KeyPress(Key.F,true);yield return 0;
        string latin=Valley.Content.Goods["radish"].Latin;
        Must(latin.Length>1,"Botanischer Name");
        var search=Ui.Widget<LineEdit>("global");
        search.GrabFocus();search.Text=latin[..Math.Min(latin.Length,7)];
        search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);KeyPress(Key.B);
        foreach(var f in Hold(8))yield return f;
        Must(Panel=="find"&&Ui.Editing,"Tastenschutz");
        Shot("finder");Hit("Treffer Radieschen");yield return 0;
        Must(Panel=="seeds"&&Crop=="radish","Suchergebnis");
        Plot(0,0,4,0);Drain();yield return 0;Hit("Gießen");yield return 0;Plot(0,0,4,0);Drain();yield return 0;
        for(int i=0;i<2;i++){Hit("Ausruhen");yield return 0;Hit("Ruhe beginnen");Drain();yield return 0;}
        Open("");yield return 0;
        var p=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(0,0)) with{Y=0}));
        MouseAt(p,true,MouseButton.Right);MouseAt(p,false,MouseButton.Right);
        foreach(var f in Hold(8))yield return f;
        Must(Panel=="context"&&Target?.Grows==true,"Kontext am Beet");
        Shot("context");Hit("Details öffnen");
        foreach(var f in Hold(9))yield return f;
        Must(Panel=="info"&&V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Ready),"Inspektor");Shot("inspector");
        Hit("Ernten");Drain();Open("");yield return 0;Hit("Ernten");yield return 0;Plot(2,0,2,0);Drain();yield return 0;Must(V.Stock==3*DataYield(),"Ernte");
        Hit("Schnell supply");
        foreach(var f in Hold(9))yield return f;
        Shot("inventory");Hit("Anbieten radish");yield return 0;
        decimal cash=V.F.Money;
        Ui.Widget<SpinBox>("quantity.number").Value=2;
        foreach(var f in Hold(11))yield return f;
        Must(Amount==2&&V.F.Money==cash&&V.Stock==3*DataYield(),$"Angebot zunächst unverbindlich {Amount}/{V.Stock}");
        Shot("dispatch");
        Hit("Zum Markt bringen");yield return 0;
        Must(V.Selling&&V.F.Money==cash,"Keine vorzeitige Zahlung");
        foreach(var f in Hold(12)){V.Advance(.18);yield return f;}
        Drain();yield return 0;Must(V.Stock==3*DataYield()-2&&V.F.Money>cash,"Übergabe bezahlt");
        KeyPress(Key.J);foreach(var f in Hold(8))yield return f;
        Shot("ledger");Open("");
        LoadWorld(Valley.Create(263));EarnGarden();
        World.Focus(new(0,0,1),28);World.Pitch=1.10f;World.Yaw=0;
        foreach(var f in Hold(11))yield return f;
        cash=V.F.Money;
        Hit("Bauen");yield return 0;Hit("Kiesweg");yield return 0;
        Plot(-4,-3,8,0);foreach(var f in Hold(6))yield return f;
        Ui.Widget<HSlider>("path").Value=2;yield return 0;Choose("paving",1);
        foreach(var f in Hold(11))yield return f;
        Must(V.F.Money==cash&&RoadOK&&Pavers,"Pflaster "+RoadHint);Shot("plan-road");
        var count=RoadPreview.Count;
        Hit("Strecke bauen");yield return 0;
        Must(V.F.Money==cash-count*3&&V.At(new(-4,-3))?.Pavers==true,"Belag und Preis");
        Hit("Geräteschuppen");yield return 0;Plot(-2,6);foreach(var f in Hold(6))yield return f;
        Ui.Widget<HSlider>("bays").Value=2;
        foreach(var f in Hold(11))yield return f;Shot("plan-bays");
        int capacity=V.Capacity;
        Hit("Platzieren");yield return 0;
        Must(V.Capacity==capacity+80&&Target is {Bays:2},"Erweiterung");
        // Natural rain from the regular weather sequence for the earned garden. Dry spells raise
        // prices, so the garden may be paid off on a dry day. Then the next rain is awaited.
        phase="Regen auf dem Hof";
        for(int i=0;i<21&&V.F.Weather!="rain";i++)Must(V.Finish().Ok,"Warten auf Regen");
        Must(V.F.Weather=="rain"&&V.F.Tiles.Count==6&&V.F.Tiles.All(t=>t.Soil.Moisture==100),"Nasse Erde an Tag "+V.F.Day);
        Inspect(V.At(new(0,0))!.Id,false);yield return 0;Hit("Karte");yield return 0;Hit("Wasser");
        foreach(var f in Hold(14))yield return f;
        Must(Overlay=="water"&&Target?.Kind=="bed"&&V.S.Water.OpenGround==100,"Regenkarte");
        Shot("rain");Hit("Karte");yield return 0;Hit("Wasser");yield return 0;
        KeyPress(Key.V);yield return 0;Hit("Standort planen");yield return 0;Plot(4,4);yield return 0;
        Hit("Platzieren");yield return 0;Must(Target?.Kind=="pump","Pumpenkauf");
        Hit("Programm und Wartung");yield return 0;
        var before=V.CurrentStation();Ui.Widget<HSlider>("reach").Value=5;yield return 0;
        Ui.Widget<SpinBox>("threshold.number").Value=65;yield return 0;
        Ui.Widget<HSlider>("quota").Value=19;
        yield return 0;Ui.Widget<CheckButton>("fine-dose").ButtonPressed=true;
        foreach(var f in Hold(12))yield return f;
        Must(before==V.CurrentStation()&&Station is {Radius:5,Limit:65,Quota:19,Fine:true},"Programm bleibt Entwurf");
        Shot("pumpdesk");Hit("Programm übernehmen");yield return 0;
        Must(ValleyStore.Decode(ValleyStore.Encode(V)).CurrentStation()==Station,"Anlage gespeichert");
        Hit("Mehr");yield return 0;Hit("Schnell inbox");foreach(var f in Hold(8))yield return f;Shot("notices");
        Must(News.Count>=4,"Ereignisse");Hit("Zum Ort");yield return 0;
        Must(Panel=="info"&&Target?.Kind=="pump","Verweis auf Pumpe");
        Hit("Einklappen");yield return 0;Hit("Öffnen");yield return 0;
        Hit("Anheften");yield return 0;Must(Desk.Pinned,"Fixieren");
        KeyPress(Key.F4);yield return 0;
        Ui.Widget<HSlider>("scale").Value=92;Ui.Widget<SpinBox>("fontsize.number").Value=110;yield return 0;
        // Seit Godot 4.8 kommt die Einheit über SpinBox.Format, das Prozentzeichen steht wie vorher hinter der Zahl.
        Must(Ui.Widget<SpinBox>("fontsize.number").GetLineEdit().Text=="110 %","Zahlenfeld mit Prozent");
        Choose("dock",0);yield return 0;
        Hit("Taste ändern");yield return 0;KeyPress(Key.W);yield return 0;Must(Listening,"Reservierte Taste");
        KeyPress(Key.P);foreach(var f in Hold(9))yield return f;
        Shot("settings");
        Hit("Speichern und schließen");yield return 0;
        GetDesk(1);Must(Desk.Size==100,"Zweites Profil");GetDesk(0);
        Must(Desk is {Size:92,Text:110,Pinned:true,Dock:-1}&&Shortcut("find")==Key.P,"Profil wiederhergestellt");
        KeyPress(Key.P);yield return 0;Must(Panel=="find","Alternative Taste");
        Hit("Anheften");yield return 0;
        MouseAt(new(100,166));QaInput=true;
        _Input(new InputEventMouseMotion{Position=new(550,210)});QaInput=false;yield return 0;
        MouseAt(new(550,210),false);yield return 0;
        Must(Desk.Dock==0&&Desk.X>400&&!V.Busy,"Verschieben ohne Weltklick");
        KeyPress(Key.F4);yield return 0;Hit("Profil zurücksetzen");yield return 0;Hit("Speichern und schließen");yield return 0;
        Must(Desk.Size==100&&Desk.Dock==1&&Shortcut("find")==Key.L,"Standardprofil");
        KeyPress(Key.F6);yield return 0;Must(Ui.HasCursor,"Tastaturfokus");
        KeyPress(Key.Escape);yield return 0;Must(!Ui.HasCursor&&Panel=="","Fokus lösen");
        phase="Bodenreserve nach dem Regen";
        for(int i=0;i<10&&V.F.Weather=="rain";i++){Must(V.Finish().Ok,"Tag abschließen");yield return 0;}
        Inspect(V.At(new(0,0))!.Id,false);yield return 0;Hit("Karte");yield return 0;Hit("Wasser");
        foreach(var f in Hold(15))yield return f;
        Must(V.S.Water.OpenGround==75&&V.F.Tiles.All(t=>t.Soil.Moisture==75),"Feuchte bei Trockenwetter");
        Shot("after-rain");Open("");Overlay="";
        GD.Print("OK Regenkarte · sechs offene Beete bei 100 % am Regentag und 75 % Restfeuchte am ersten trockenen Morgen");
        phase="Zeitung und Hofrat";
        KeyPress(Key.J);yield return 0;Hit("Der Talbote");yield return 0;
        Must(Panel=="paper"&&V.F.World.News.Count>0&&V.Edition().Any(),"Ausgabe mit Nachrichten");
        Hit("Zum Beet");yield return 0;
        Must(Panel=="info"&&Target?.Grows==true,"Hofrat zum richtigen Beet");
        GD.Print("OK Talbote · Hofbuch, Ausgabe und Hofrat verweisen auf das vorhandene Beet");
        Open("");yield return 0;
        var beforePhoto=ValleyStore.Encode(V);
        KeyPress(Key.F10);yield return 0;
        Must(Photo&&Frozen&&!Ui.Visible,"Fotomodus");
        MouseAt(new(510,410));MouseAt(new(510,410),false);KeyPress(Key.B);KeyPress(Key.Space);
        KeyPress(Key.Escape);yield return 0;
        Must(!Photo&&Ui.Visible&&Panel==""&&beforePhoto.SequenceEqual(ValleyStore.Encode(V)),"Sperre und Rückkehr");
        GD.Print("OK Fotomodus · F10, Pause, HUD, Eingabesperre, Escape und Zustand");
        World.Focus(new(0,0,1),28);World.Pitch=1.1f;World.Yaw=0;yield return 0;
        Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;
        Choose("density",2);yield return 0;
        Must(Density==1&&beforePhoto.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert Welt");
        bool shortOnSeed=V.FreeSeed("radish")<2;
        Plot(0,0);Drain();yield return 0;
        if(shortOnSeed){
            Must(!V.Busy&&beforePhoto.SequenceEqual(ValleyStore.Encode(V))&&Note.Contains("Saatgut"),"Saatmangel ohne Buchung");
            Must(V.Buy("radish",2).Ok,"Saat nachkaufen");yield return 0;Plot(0,0);Drain();yield return 0;
        }
        Must(V.F.Find(V.At(new(0,0))!.Id) is {Crop:"radish",Density:1},"Abstand per Palette");
        GD.Print("OK Saatpalette · Eng wählen, unverbindliche Vorschau, Aussaat im 3D-Client");
        LoadWorld(Valley.Create(263));yield return 0;
        KeyPress(Key.J);yield return 0;Hit("Dorfhandel");yield return 0;
        Shot("village-prices");
        Must(Frozen&&Panel=="village"&&V.RequestQuote()==null,"Erste Ausgabe ohne Kaufzusage");
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.ToArray(),"pumpkin"));yield return 0;
        Shot("village-buyers");
        Must(V.F.World.Draws==0&&V.F.World.Wallet.Count==0,"Interesse ohne Geschäft");
        var toggle=Ui.Widget<CheckButton>("alerts");
        toggle.ButtonPressed=false;yield return 0;
        Must(!V.F.Options.Opportunities,"Anfragen abschalten");
        toggle.ButtonPressed=true;yield return 0;
        Must(V.F.Options.Opportunities,"Anfragen zulassen");
        KeyPress(Key.Escape);yield return 0;
        Must(Panel=="","Dorfhandel schließen");
        NoteTime=0;
        var garden=new Cell(0,0);
        Must(V.Order("hoe",garden).Ok,"Handbeet");Drain();
        Must(V.Order("sow",garden,"radish").Ok,"Saat");Drain();
        for(int i=0;i<5&&!V.F.Tiles.Single().Ready;i++){
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(V.Order("water",garden).Ok,"Gießweg");Drain();}
            Must(V.Finish().Ok,"Wachstum");
        }
        Must(V.Order("harvest",garden).Ok,"Ernte");Drain();
        Must(V.Finish().Ok&&V.F.World.Open!=null,"Bestellung aus der Ernte");
        KeyPress(Key.J);yield return 0;Hit("Der Talbote");yield return 0;
        Hit("Dorfhandel");yield return 0;
        Shot("village-request");
        decimal reward=V.F.World.Open!.Reward;
        var state=ValleyStore.Encode(V);
        Choose("price-history",1);yield return 0;
        Must(Ui.Widget<OptionButton>("price-history").Selected==1&&state.SequenceEqual(ValleyStore.Encode(V)),"Preisvergleich ohne Buchung");
        Hit("Lieferung starten");yield return 0;
        Must(Panel==""&&V.Selling&&V.F.Money==32&&V.Stock==1,"Kein Erlös bei Zusage");
        Slot=2;Must(Save(false),"Lieferung speichern");Load(2);yield return 0;
        Must(V.Selling&&V.Player.Jobs.Last().Request!=0,"Lieferung laden");
        Drain();yield return 0;
        Must(V.F.Money==32+reward&&V.Stock==0&&V.F.World.Deliveries==1,"Übergabe buchen");
        Hit("Handel");yield return 0;Hit("Dorfhandel");yield return 0;
        Must(V.F.World.Open==null&&V.F.World.Memory.Count==2,"Dorfverlauf");
        Hit("Hofbuch");yield return 0;
        Must(Panel=="ledger"&&V.F.Log.Gain==reward,"Hofbuch und Anfrage");
        Open("");yield return 0;
        GD.Print("OK Dorfhandel · Schalter, Talbote, Preisvergleich, Handernte, Zusage, Speichern, Übergabe und Hofbuch");
        LoadWorld(Valley.Create(263,"Tom",true));yield return 0;
        // Bis 17:00 Uhr, in Spielminuten unabhängig von der Tageslänge.
        V.Advance(600/Valley.ClockRate);yield return 0;
        var active=ValleyStore.Encode(V);
        Hit("Ausruhen");yield return 0;
        Ui.Widget<HSlider>("wake").Value=390;yield return 0;
        Must(Frozen&&WakeMinute==390&&active.SequenceEqual(ValleyStore.Encode(V)),"Ruhevorschau");
        Hit("Später");yield return 0;
        Must(WakeMinute==395,"Wecker in Fünf-Minuten-Schritten");
        Hit("Früher");yield return 0;Shot("wake-setting");
        Hit("Ruhe beginnen");yield return 0;
        Must(V.Sleeping&&V.F.Minutes>1000,"Schlaf zu Hause");
        KeyPress(Key.Space);double stopped=V.F.Minutes;
        Simulate(2);KeyPress(Key.B);yield return 0;
        Must(Paused&&Panel==""&&V.F.Minutes==stopped,"Ruhepause und Eingabeschutz");
        KeyPress(Key.Space);Simulate(1.6f);yield return 0;
        Must(V.F.Day==2&&V.Sleeping&&V.F.Reports.Count==1,"Mitternacht im Schlaf");
        Shot("night");Must(Save(false),"Schlaf speichern");Load(Slot);yield return 0;
        Must(V.Sleeping&&V.Remaining>0,"Schlaf fortgesetzt");
        Simulate(3);yield return 0;
        Must(!V.Resting&&V.F.Minutes==390&&V.F.Day==2&&V.S.Body.Hunger>0&&V.S.Body.Thirst>0,"Wecker 06:30");
        Must(WakeTime>0,"Aufwachhinweis");Shot("morning");
        Hit("Aufwachhinweis");yield return 0;
        Must(Panel=="paper"&&V.F.Money==32,"Aufwachen zum Talboten");
        Open("");yield return 0;
        Hit("Ausruhen");yield return 0;Hit("Trinken");Drain();yield return 0;
        Must(V.S.Water.Total==1,"Durst löschen");
        Hit("Ausruhen");yield return 0;Hit("Heute");yield return 0;
        Ui.Widget<HSlider>("wake").Value=620;yield return 0;
        Hit("Ruhe beginnen");yield return 0;
        Simulate(.1f);yield return 0;Hit("Aufstehen");yield return 0;
        Must(!V.Resting&&V.F.Day==2&&V.F.Minutes<620,"Freiwillig früher aufstehen");
        V.F.Minutes=1439;Simulate((float)(1/Valley.ClockRate));yield return 0;
        Must(V.F.Day==3&&V.F.Minutes==0&&V.F.Reports.Count==2,"Uhr läuft über Mitternacht");
        GD.Print("OK Ausruhen · Schieberegler, Pause, Schlaf sichern, 06:30, Trinken, Wecken und 23:59 auf 00:00");
        Store=primary;
        GD.Print("OK Bedienung · acht Referenzmenüs · Maus, Felder, Kontext, Suche, Meldungen, Fenster, Profile, Eingabeschutz und Kaufprüfung");
    }
}
