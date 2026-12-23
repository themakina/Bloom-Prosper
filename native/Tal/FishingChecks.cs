using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> FishingChecks(){  // ↳ Definiert FishingChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        #if DEBUG
        phase="See im Bestand";
        var legacy=System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),"..","TalTests","Fixtures","Hof0214.bloomtal");
        if(System.IO.File.Exists(legacy)){
            LoadWorld(ValleyStore.Decode(System.IO.File.ReadAllBytes(legacy)));Drain();yield return 0;
            var ids=V.S.Sites.ToArray();decimal wallet=V.F.Money;
            Hit("Betrieb   K");yield return 0;Hit("See planen");yield return 0;
            Must(!V.Waters.Lake,"Bloße Planung");
            Hit("Zurück");yield return 0;
            Must(!V.Waters.Lake,"Abbruch");
            Hit("See planen");yield return 0;yield return 0;Shot("see-bestand");
            Hit("Dorfsee ergänzen");yield return 0;yield return 0;
            Must(V.Waters.Lake&&Panel=="fishery"&&V.F.Money==wallet&&ids.SequenceEqual(V.S.Sites.Take(ids.Length)),"Ergänzung");
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
            Hit("Betrieb   K");yield return 0;Hit("Fischen am See");yield return 0;
            Must(V.Waters.LaterLake==Selected&&Panel=="fishery","Einmaliger Ausbau");
            GD.Print("OK ALTUFER · 0.2.0.14 geöffnet, Abbruch, Bestätigung, Gemeindegewässer und Rücklesen");
        }
        #endif
        phase="Dorfsee";  // ↳ Setzt phase auf "Dorfsee"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var lake=V.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Initialisiert lake mit den eindeutigen Treffer aus V.S.Sites
        Must(World.PavedSites==V.S.Sites.Count(b=>b.Kind=="path"&&b.Owner==1)&&  // ↳ Prüft „alle Beläge und Stauden“
            World.Borders==V.S.Sites.Count(b=>b.Kind=="border"),"alle Beläge und Stauden");  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Betrieb   K");yield return 0;  // ↳ Löst „Betrieb  K“ im Test aus
        Hit("Fischen am See");yield return 0;yield return 0;Shot("see-karte");  // ↳ Löst „Fischen am See“ im Test aus
        Must(Frozen&&Panel=="fishery"&&V.F.Money==32&&!Ui.Named("Uferauftrag"),"Kauf freiwillig");  // ↳ Prüft „Kauf freiwillig“
        Must(Ui.RoleOf("Betrieb")==FaceRole.Flat&&!Ui.Named("Betriebsübersicht"),"Verweis „Betrieb“ am Dorfsee");  // ↳ Der Fensterkopf nennt die Hofübersicht wie die Navigation (BP-105.05).
        Hit("Angel kaufen");yield return 0;  // ↳ Löst „Angel kaufen“ im Test aus
        Hit("Art tench");yield return 0;  // ↳ Löst „Art tench“ im Test aus
        Ui.Widget<SpinBox>("fishing.number").Value=2;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("fishing… auf 2
        Must(V.F.Money==15.50m&&V.Stock==0&&V.Player.Jobs.Count==0,"Preisvorschau");  // ↳ Prüft „Preisvorschau“
        yield return 0;Shot("see-fang");  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Uferauftrag");yield return 0;  // ↳ Löst „Uferauftrag“ im Test aus
        Must(!Frozen&&V.Player.Jobs.Single().Units==2,"Fangmenge");  // ↳ Prüft „Fangmenge“
        for(int i=0;i<2000&&V.Player.Work<3;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.Player.Work<3
        Must(V.Player.Action=="fish_catch","Angelpose");  // ↳ Prüft „Angelpose“
        World.Focus(WorldView.Locate(lake),11);World.Yaw=-Mathf.DegToRad(lake.Degrees)+.35f;World.Pitch=.86f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("see-steg");  // ↳ Gibt 0 als nächsten Wert aus
        World.Track(V.Player);World.Distance=5;World.Yaw+=1.02f;World.Pitch=.39f;  // ↳ Ruft World.Track mit V.Player auf
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            V.Advance(.4);Audio.UpdateSound(V,.4f,false,true,World.Eye.Position);  // ↳ Rückt die Simulation um .4 vor
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Zählschleife
        Must(World.VisibleFish(lake.Id)==V.PoolAt(lake.Id)!.Total,"Fische der Gemeinde");  // ↳ Prüft „Fische der Gemeinde“
        Shot("see-nah");  // ↳ Ruft Shot mit "see-nah" auf
        var snapshot=ValleyStore.Encode(V);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(V)
        LoadWorld(ValleyStore.Decode(snapshot));yield return 0;  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.F.Money==11.70m&&V.Stock==2&&V.AvailableStock("tench",1)==2,"Neustart am Ufer");  // ↳ Prüft „Neustart am Ufer“
        Hit("Handel");yield return 0;yield return 0;Shot("see-handel");  // ↳ Löst „Handel“ im Test aus
        Hit("Zum Markt bringen");yield return 0;  // ↳ Löst „Zum Markt bringen“ im Test aus
        for(int i=0;i<1600&&V.Player.Action!="sell";i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1600&&V.Player.Action!="sell"
        Must(V.Player.Action=="sell","Verkauf am Stand");  // ↳ Prüft „Verkauf am Stand“
        World.Focus(WorldView.Locate(V.Market),8);World.Yaw=-Mathf.DegToRad(V.Market.Degrees)+.7f;World.Pitch=.44f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("see-auslage");  // ↳ Gibt 0 als nächsten Wert aus
        Drain();  // ↳ Ruft Drain auf
        Must(V.F.Money>32&&V.Stock==0,"Fangerlös");  // ↳ Prüft „Fangerlös“
        GD.Print("OK DORFSEE · Betrieb mit Verweis im Fensterkopf, Angelkauf, Auswahl, Menge, Schulteransicht, Speicherprobe, Heimweg, Dorfmarkt und Gemeindeflächen");  // ↳ Gibt "OK DORFSEE · Betriebsübersicht,… aus
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        V.F.Money=500;  // ↳ Setzt V.F.Money auf 500
        World.Focus(new(1,0,4),28);World.Pitch=1.22f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Bauen");yield return 0;Hit("Fischteich");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Plot(1,3);yield return 0;  // ↳ Ruft Plot auf
        Ui.Widget<HSlider>("width.pond").Value=2;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("width… auf 2
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("bearing… auf 19
        Must(Approach!=null&&V.F.Money==500,"Vorschau Teich");  // ↳ Prüft „Vorschau Teich“
        Shot("teich-plan");  // ↳ Ruft Shot mit "teich-plan" auf
        Hit("Platzieren");yield return 0;  // ↳ Löst „Platzieren“ im Test aus
        var pond=V.S.Sites.Single(b=>b.Kind=="pond");  // ↳ Initialisiert pond mit den eindeutigen Treffer aus V.S.Sites
        Must(pond.Width==10&&pond.Degrees==19&&V.F.Money==335,"Grundfläche, Drehung und Preis");  // ↳ Prüft „Grundfläche, Drehung und Preis“
        void Water(){Open("fishery");Selected=pond.Id;}  // ↳ Definiert die lokale Funktion Water
        Hit("Fischerei");yield return 0;  // ↳ Löst „Fischerei“ im Test aus
        Hit("Einsetzen");yield return 0;  // ↳ Löst „Einsetzen“ im Test aus
        Ui.Widget<HSlider>("fishing").Value=4;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("fishing")… auf 4
        Hit("Uferauftrag");Drain();yield return 0;  // ↳ Löst „Uferauftrag“ im Test aus
        Water();yield return 0;Hit("Pflege");yield return 0;  // ↳ Ruft Water auf
        Hit("fish_filter");yield return 0;yield return 0;Shot("teich-filter");  // ↳ Löst „fish_filter“ im Test aus
        Hit("Uferauftrag");Drain();yield return 0;  // ↳ Löst „Uferauftrag“ im Test aus
        Water();yield return 0;Hit("Pflege");yield return 0;  // ↳ Ruft Water auf
        Hit("fish_feed");yield return 0;Hit("Uferauftrag");Drain();yield return 0;  // ↳ Löst „fish_feed“ im Test aus
        var pool=V.PoolAt(pond.Id)!;  // ↳ Initialisiert pool mit V.PoolAt(pond.Id)!
        Must(pool.Fed&&pool.Reeds&&pool.Total==4&&pool.Capacity(pond)==12,"Pflege, Bestand und Filter");  // ↳ Prüft „Pflege, Bestand und Filter“
        for(int i=0;i<5;i++)Must(V.Finish().Ok,"Tageswechsel");  // ↳ Wiederholt den Schritt, solange i<5
        Water();yield return 0;  // ↳ Ruft Water auf
        Hit("Ufer ansehen");yield return 0;yield return 0;  // ↳ Löst „Ufer ansehen“ im Test aus
        Must(World.VisibleFish(pond.Id)==4&&pool.Adults==4,"Größe und Sichtbarkeit");  // ↳ Prüft „Größe und Sichtbarkeit“
        var water=World.WaterBody(pond.Id);  // ↳ Initialisiert water mit World.WaterBody(pond.Id)
        Must(water.Filtered&&Mathf.IsEqualApprox(water.Clarity,pool.Quality*.01f)&&  // ↳ Prüft „Wasseroptik folgt Uferfilter, Grundfläche und Güte“
            water.WaterDepth is >=.64f and <=1.86f,"Wasseroptik folgt Uferfilter, Grundfläche und Güte");  // ↳ Ergänzt die Argumente von Must
        water.SetLilies(1,.53f,1,0);Must(water.Lilies==(true,true),"Offene Seerosen im Sommer");  // ↳ Ruft water.SetLilies auf
        water.SetLilies(1,.53f,.07f,0);Must(water.Lilies==(true,false),"Geschlossene Blüten bei Nacht");  // ↳ Ruft water.SetLilies auf
        water.SetLilies(3,.53f,1,.8f);Must(water.Lilies==(false,false),"Winterruhe unter dem Eis");  // ↳ Ruft water.SetLilies auf
        GD.Print("OK SEEROSEN · Sommerlicht, Nachtruhe und Winter am selben Teich");  // ↳ Gibt "OK SEEROSEN · Sommerlicht,… aus
        GD.Print("OK TEICHGRUND · Filter, Wasserqualität und optische Tiefe am bepflanzten Teich");  // ↳ Gibt "OK TEICHGRUND · Filter,… aus
        Shot("teich-reif");  // ↳ Ruft Shot mit "teich-reif" auf
        Water();yield return 0;Hit("Angel kaufen");yield return 0;  // ↳ Ruft Water auf
        Hit("Uferauftrag");Drain();yield return 0;  // ↳ Löst „Uferauftrag“ im Test aus
        Must(V.Stock==1&&pool.Total==3,"Tatsächliche Entnahme");  // ↳ Prüft „Tatsächliche Entnahme“
        Must(V.Build("kitchen",new(-10,6)).Ok,"Küche");  // ↳ Prüft „Küche“
        int stove=V.At(new(-10,6))!.Id;  // ↳ Initialisiert stove mit V.At(new(-10,6))!.Id
        Open("preserves");Selected=stove;yield return 0;  // ↳ Ruft Open mit "preserves" auf
        Hit("Fisch");yield return 0;yield return 0;Shot("teich-glas");  // ↳ Löst „Fisch“ im Test aus
        Hit("Kochen broth "+V.S.Lots.Single().Q);Drain();  // ↳ Ruft Hit auf
        Must(V.F.Kitchen.Single().K=="broth"&&V.Stock==0,"Fischgericht");  // ↳ Prüft „Fischgericht“
        GD.Print("OK TEICHBAU · Breite, 19 Grad, Kosten, Besatz, Filter, Futter, vier Alttiere, Entnahme und Fischrezept");  // ↳ Gibt "OK TEICHBAU · Breite, 19 Grad,… aus
        foreach(var frame in PondCareChecks())yield return frame;  // ↳ Danach die Teichpflege im selben Fenster.
    }  // ↳ Ende von FishingChecks
    // BP-047.06, 047.09, 047.10 und 047.11 · Messen, Gabe, Laub und Geräte über das Teichfenster bei großer Schrift.
    IEnumerable<int> PondCareChecks(){  // ↳ Prüft den Bedienweg der Teichpflege von der Auswahl bis zur Wirkung in der Nacht.
        int text=Desk.Text;Desk.Text=120;  // ↳ Alle Bedienflächen müssen auch bei 120 % Schrift frei liegen.
        try{  // ↳ Stellt die Schrift auch bei einem Fehler zurück.
            phase="Teichpflege";  // ↳ Name des Abschnitts für Fehlermeldungen
            LoadWorld(Valley.Create(263));V.F.Money=400;yield return 0;  // ↳ Frischer Hof mit genug Geld für Teich, Besatz und Geräte
            Must(V.Build("pond",new(1,3)).Ok,"Teich für die Pflege");  // ↳ Eigener Teich mit einem Teichteil
            var own=V.At(new(1,3))!;var care=V.PoolAt(own.Id)!;  // ↳ Teich und Bestand
            foreach(var kind in new[]{"carp","tench"}){Must(V.Fish(V.PreviewFishing(own.Id,"fish_stock",kind,2)).Ok,"Besatz "+kind);Drain();}  // ↳ Vier Jungfische, damit Zufutter wirkt
            void Pond(){Open("fishery");Selected=own.Id;}  // ↳ Öffnet das Teichfenster
            Pond();yield return 0;Hit("Pflege");yield return 0;Hit("fish_probe");yield return 0;yield return 0;  // ↳ Reiter Pflege mit fünf Arbeiten
            int controls=Ui.AuditPremium();  // ↳ Keine Überlagerung bei großer Schrift
            double start=V.F.Minutes;Hit("Uferauftrag");Drain();yield return 0;  // ↳ Messung am Steg
            Must(care.Probed==V.F.Day&&V.F.Minutes>start,"Messung am Steg kostet Zeit");  // ↳ Tag und Ergebnis der Messung
            int advice=PondCare.Advice(care.Probe/10.0);  // ↳ Empfehlung zur gemessenen Temperatur
            Pond();yield return 0;Hit("Pflege");yield return 0;Hit("fish_feed");yield return 0;yield return 0;  // ↳ Zufutter mit Regler
            Must((int)Math.Round(Ui.Widget<HSlider>("fishing.feed").Value)==advice*10,"Gabe nach Messung vorgewählt");  // ↳ Die Messung bestimmt den Vorschlag.
            controls=Math.Max(controls,Ui.AuditPremium());  // ↳ Regler und Zahlenfeld liegen frei.
            Ui.Widget<SpinBox>("fishing.feed.number").Value=50;yield return 0;yield return 0;  // ↳ Eigene Gabe von 50 %
            decimal cash=V.F.Money;Hit("Uferauftrag");Drain();yield return 0;  // ↳ Füttern am Steg
            Must(care.Dose==5&&V.F.Money==cash-Valley.FeedCost(care,5),"Gewählte Gabe am Ufer");  // ↳ Gabe und Preis wie im Fenster
            var door=own.Door;  // ↳ Steg des Teichs
            var spot=Enumerable.Range(-3,7).SelectMany(dx=>Enumerable.Range(-3,7).Select(dz=>door.Offset(dx,dz)))  // ↳ Felder um den Steg
                .First(c=>own.Has(c)&&(c.X-door.X)*(c.X-door.X)+(c.Z-door.Z)*(c.Z-door.Z)<=9);  // ↳ Ein Teichfeld in Reichweite des Keschers
            care.Leaves=[PondLeaf.At(spot,120,V.F.Day)];care.LeafIn+=120;  // ↳ 1,2 kg Laub, wie es der Wind am Steg ablegt
            Must(V.ReachableLeaves(own.Id)==120,"Laub in Reichweite");  // ↳ Vorbedingung des Abschöpfens
            Pond();yield return 0;Hit("Pflege");yield return 0;Hit("fish_skim");yield return 0;yield return 0;  // ↳ Laub abschöpfen
            controls=Math.Max(controls,Ui.AuditPremium());  // ↳ Hinweis mit Menge und Reichweite
            Hit("Uferauftrag");Drain();yield return 0;  // ↳ Kescher am Steg
            Must(care.Leaves==null&&care.LeafOut==120,"Laub abgeschöpft");  // ↳ Das Laub liegt am Ufer.
            Pond();yield return 0;Hit("Technik");yield return 0;yield return 0;  // ↳ Reiter Technik, zuerst der Belüfter
            controls=Math.Max(controls,Ui.AuditPremium());  // ↳ Gerätewahl, Kauf und Vorschau der Nacht
            V.F.Money=20;yield return 0;yield return 0;  // ↳ Zu wenig Geld für jedes Gerät
            Must(Ui.Locked("Belüfter kaufen"),"Belüfter ohne Geld gesperrt");  // ↳ Gesperrt mit Grund
            Hit("Eisfreihalter");yield return 0;yield return 0;  // ↳ Anderes Gerät wählen
            Must(Ui.Locked("Eisfreihalter kaufen")&&!Ui.Shows("Belüfter kaufen"),"Eisfreihalter ohne Geld gesperrt");  // ↳ Nur das gewählte Gerät zeigt seinen Kauf.
            V.F.Money=200;Hit("Belüfter");yield return 0;yield return 0;  // ↳ Genug Geld, zurück zum Belüfter
            Hit("Belüfter kaufen");yield return 0;yield return 0;  // ↳ Belüfter am Teich
            Must(care.Aerator==2&&V.F.Money==200-PondCare.AeratorPrice,"Belüfter bei Bedarf");  // ↳ Neue Geräte laufen bei Bedarf.
            Hit("Belüfter Jede Nacht");yield return 0;yield return 0;  // ↳ Betriebsart wählen
            controls=Math.Max(controls,Ui.AuditPremium());  // ↳ Drei Betriebsarten ohne Überlagerung
            Hit("Eisfreihalter");yield return 0;yield return 0;  // ↳ Zum Eisfreihalter
            Hit("Eisfreihalter kaufen");yield return 0;yield return 0;Hit("Eisfreihalter Aus");yield return 0;yield return 0;  // ↳ Eisfreihalter kaufen und ausschalten
            Must(care.Aerator==3&&care.Deicer==1&&V.F.Money==200-PondCare.AeratorPrice-PondCare.DeicerPrice,"Betriebsarten");  // ↳ Beide Geräte geschaltet
            var night=V.PondPlan(care,own);  // ↳ Vorschau, die das Fenster zeigt
            Must(V.Finish().Ok&&care.AirWh==night.AirWh&&care.Power==night.AirCost&&care.IceWh==0,"Strom nur für den Belüfter");  // ↳ Die Nacht bucht, was das Fenster ankündigt.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichern und Laden
            var back=V.PoolAt(own.Id)!;  // ↳ Teich nach dem Laden
            Must(back.Aerator==3&&back.Deicer==1&&back.LeafOut==120&&back.AirWh==night.AirWh,"Laden");  // ↳ Geräte, Laubbilanz und Verbrauch bleiben.
            Pond();yield return 0;Hit("Technik");yield return 0;yield return 0;  // ↳ Fenster nach dem Laden
            Must(Ui.HasAction("Belüfter Aus")&&!Ui.Shows("Belüfter kaufen"),"Belüfter nach dem Laden");  // ↳ Gekaufte Geräte zeigen nur noch Betriebsarten.
            Hit("Eisfreihalter");yield return 0;yield return 0;  // ↳ Zweites Gerät
            Must(Ui.HasAction("Eisfreihalter Bei Eis")&&!Ui.Shows("Eisfreihalter kaufen"),"Eisfreihalter nach dem Laden");  // ↳ Ebenso der Eisfreihalter
            GD.Print($"OK TEICHPFLEGE 3D · Messung mit vorgewählter Gabe {advice*10} %, eigene Gabe 50 %, Laub am Steg, Belüfter jede Nacht mit {night.AirWh} Wh, Eisfreihalter aus, Sperre ohne Geld und Laden · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Meldet den durchlaufenen Weg.
        }finally{Desk.Text=text;}  // ↳ Folgende Proben nutzen wieder die vorige Schrift.
    }  // ↳ Ende von PondCareChecks
}  // ↳ Ende von Main
