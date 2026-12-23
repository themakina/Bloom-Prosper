using Godot;  // ↳ Nutzt Eingaben und Flächen von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Landkarte.
{  // ↳ Beginn von Main
    // Landkarte mit Nebel (BP-012.01). Geprüft werden die Breite aller Texte, der Weg über das Kartenmenü, der Vorschlag
    // zum Erkunden, Zoom über Plus, Minus und Mausrad, Verschieben und „Hof“, die Zuordnung von Bildpunkt und Gebiet,
    // die festen Gebiete mit ihren Wegen in Grundstück und Umland, der Nebel mit Sperrgrund, Hofsuche und Umland als
    // Einstieg, der Start über das Fenster, das Schild am Ausgang, Speichern und Laden unterwegs, die Rückkehr mit Flurname
    // und die Regeln für Bedienelemente in jeder Stufe. Ansehen ändert nichts.
    IEnumerable<int> LandMapChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Landkarte";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        var wide=new List<string>();  // ↳ Zu breite Texte, gesammelt für eine Meldung.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst einen Text in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits
        void Lines(string text,int size,float width,int most,string where){if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.
        void Send(InputEvent input){QaInput=true;try{_Input(input);}finally{QaInput=false;input.Dispose();}}  // ↳ Eingabe wie im Spiel, nur während der Übergabe.

        // 1 · Texte: Legende, Maßstab, Zähler, Zustände, Namen, Orte, Erklärungen und Schaltflächen in jeder Jahreszeit.
        foreach(var f in Countryside.Landforms){  // ↳ Jede Landschaft.
            Fits(f.Name,15,124,"Legende");Lines(f.Note,15,602,2,"Landschaft");  // ↳ Legende und Erklärung.
            Fits($"{f.Name}   ·   erkundet am Tag 9999   ·   40 Gebiete vom Hof",15,602,"Kopf erkundet");Fits($"Aus der Ferne: {f.Name}   ·   40 Gebiete vom Hof",15,602,"Kopf überblickt");  // ↳ Zweite Zeile.
            for(int season=0;season<4;season++){  // ↳ Jede Jahreszeit.
                Fits(Hud.LandNext(f,season),14,558,"Ausblick");  // ↳ Nächste Jahreszeit.
                var goods=Countryside.GoodsAt(f,season).ToArray();  // ↳ Waren der Jahreszeit.
                if(goods.Length>0)Fits(Hud.ForayRange(new(default!,0,0,goods.Sum(g=>Countryside.Span(g).Most)+1,string.Join(", ",goods.Select(g=>g.Name)),"")),15,558,"Spanne");  // ↳ Längste Zeile der Funde.
            }  // ↳ Ende der Jahreszeiten
        }  // ↳ Ende der Landschaften
        foreach(var name in new[]{"Hof","Dorf","Unerkundet","Nebel","Entdeckter Ort"})Fits(name,15,124,"Legende");  // ↳ Übrige Einträge der Legende.
        foreach(var s in Countryside.Sights)Lines(s.Note,14,602,2,"Ort");  // ↳ Text jedes Orts.
        foreach(var p in Outskirts.Places)Lines(p.Note,15,602,2,"Ort des Umlands");  // ↳ Talwald, Talbach und Talhang.
        foreach(var note in new[]{"Von hier führen Feldwege in jede Richtung. Ein Gang beginnt am Hofrand, der dem Gebiet am nächsten liegt.",  // ↳ Hof.
            "Das Dorf erreichst du über die Straße. Auf dem Markt verkaufst du, im Fachmarkt kaufst du ein.",  // ↳ Dorf.
            "Was hier liegt, zeigt sich, wenn du ein Gebiet daneben erkundest. Ein Aussichtspunkt überblickt drei Gebiete in jede Richtung."})Lines(note,15,602,2,"Erklärung");  // ↳ Nebel.
        Lines("Flurname, Orte, Funde und Land zum Kauf zeigt der erste Gang. Danach siehst du auch die Gebiete ringsum.",14,602,2,"Überblickt");  // ↳ Was das Erkunden bringt.
        string longest="";string mark="";int far=0;  // ↳ Längster Flurname, längster Ort und weitester Weg.
        for(int x=-Countryside.Reach;x<=Countryside.Reach;x+=2)for(int z=-Countryside.Reach;z<=Countryside.Reach;z+=2){  // ↳ Jedes zweite Gebiet der Reichweite.
            var t=new Tract(x,z);string n=Countryside.NameAt(V.S.Seed,t);if(Ui.SkyWidth(n,24,true)>Ui.SkyWidth(longest,24,true))longest=n;  // ↳ Flurname.
            if(Countryside.SightAt(V.S.Seed,t) is {} s&&Countryside.SightName(V.S.Seed,t,s) is var m&&Ui.SkyWidth(m,17,true)>Ui.SkyWidth(mark,17,true))mark=m;  // ↳ Ort.
            if(V.Gate(t) is {} g)far=Math.Max(far,Countryside.Walk(t,g));  // ↳ Weg vom Ausgang.
        }  // ↳ Ende der Schleife über die Gegend
        Fits(longest,24,602,"Name",true);Fits(mark,17,582,"Ort",true);  // ↳ Kopf und Ort.
        Fits($"Im Nordwesten   ·   {far} Min. hin, {Countryside.Work} Min. dort, {far} Min. zurück",14,602,"Weg");Fits($"Wieder hingehen   ·   {2*far+Countryside.Work} Min.",17,560,"Schaltfläche");  // ↳ Weitester Weg.
        Fits($"Unterwegs im Gebiet {longest}, zurück gegen 20:59 Uhr",15,458,"Zustand");Fits("Unterwegs im unerkundeten Gebiet, zurück gegen 20:59 Uhr",15,458,"Zustand");  // ↳ Laufender Gang in der Landkarte.
        Fits("Ein Gang je Gebiet und Tag. Weiter draußen dauert er länger.",15,458,"Regel");Fits("3280 Gebiete erkundet   ·   16 Orte entdeckt",17,458,"Zähler",true);  // ↳ Zeilen unter dem Zoom.
        foreach(var state in new[]{"Unterwegs im Gebiet","Unterwegs zum Hofrand"})Fits(state,24,347,"Umland unterwegs",true);  // ↳ Zustand im Fenster Umland.
        foreach(var n in new[]{longest,"Unerkundetes Gebiet"})Fits($"{n}   ·   zurück gegen 20:59 Uhr",15,347,"Umland Rückkehr");  // ↳ Zweite Zeile im Fenster Umland.
        Fits("Weitere Gebiete im Nebel",15,220,"Umland Verweis");Fits("3280 Gebiete erkundet",15,220,"Umland Verweis");  // ↳ Neben dem Verweis zur Landkarte.
        foreach(int span in Hud.LandSpans){Fits($"{span} × {span} Gebiete",17,200,"Ausschnitt",true);Fits(Hud.LandScale(span),14,200,"Maßstab");}  // ↳ Jede Zoomstufe.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide));  // ↳ Alle Befunde auf einmal.

        // 2 · Bildpunkt, Gebiet und Grenzen der Mitte ohne Fenster.
        var square=new Rect2(10,10,90,90);  // ↳ Neun Gebiete zu zehn Punkten.
        Must(Hud.LandTractAt(square,new(10.5f,99.5f),default,9)==new Tract(-4,4)&&Hud.LandTractAt(square,new(55,55),default,9)==default&&  // ↳ Südwestecke und Mitte.
            Hud.LandTractAt(square,new(99.5f,10.5f),new(3,-2),9)==new Tract(7,-6)&&Hud.LandTractAt(square,new(500,-500),default,9)==new Tract(4,-4),"Bildpunkt und Gebiet");  // ↳ Nordostecke mit Versatz und begrenzt außerhalb.
        Must(Hud.ClampLand(new(40,-40),9)==new Tract(36,-36)&&Hud.ClampLand(new(5,5),81)==default&&Hud.ClampLand(new(2,-3),9)==new Tract(2,-3),"Mitte in der Reichweite");  // ↳ Rand, ganze Reichweite und frei.
        Must(Hud.LandBearing(new(-1,0))=="Westen"&&Hud.LandBearing(new(0,-2))=="Norden"&&Hud.LandBearing(new(2,2))=="Südosten","Himmelsrichtung");  // ↳ Norden ist −Z.

        // 3 · Kartenmenü → Landkarte mit Vorschlag: unerkundet, erreichbar, Hauptschaltfläche frei.
        Ui.OpenFlyout("map",false);yield return 0;yield return 0;  // ↳ Kartenmenü auf dem Reiter Ebenen.
        Must(Ui.HasAction("Landkarte"),"Landkarte im Kartenmenü");  // ↳ Auf beiden Reitern.
        Hit("Landkarte");yield return 0;yield return 0;  // ↳ Öffnet das Fenster.
        var first=Ui.landPick;  // ↳ Vorgeschlagenes Gebiet.
        Must(Panel=="karte"&&Ui.landCentre==default&&Ui.landZoom==1&&V.LevelOf(first)==TractLevel.Seen&&V.Reachable(first)&&first.Ring==1,$"Vorschlag am Nebelrand · {first.Id}");  // ↳ Hof in der Mitte, Wahl am Rand.
        Must(Ui.HasAction("Gebiet erkunden")&&!Ui.Locked("Gebiet erkunden")&&Ui.RoleOf("Gebiet erkunden")==FaceRole.Primary,"Erkunden frei");  // ↳ Hauptschaltfläche.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am ersten Morgen.

        // 4 · Zoom über Schaltflächen und Mausrad, Verschieben und „Hof“.
        Hit("Landkarte näher");yield return 0;yield return 0;  // ↳ 5 × 5 Gebiete mit Namen.
        Must(Ui.landZoom==0&&Ui.Locked("Landkarte näher"),"Nächste Stufe");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Namen auf der Karte.
        for(int i=0;i<5;i++){Hit("Landkarte weiter");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();}  // ↳ Jede Stufe bis zur ganzen Reichweite.
        Must(Ui.landZoom==Hud.LandSpans.Length-1&&Ui.Locked("Landkarte weiter")&&Ui.Locked("Landkarte Norden")&&Ui.Locked("Landkarte Osten")&&Ui.landCentre==default,"Ganze Reichweite");  // ↳ 81 × 81 Gebiete, die Mitte steht.
        for(int i=0;i<4;i++){Hit("Landkarte näher");yield return 0;}yield return 0;  // ↳ Zurück zu 9 × 9 Gebieten.
        Must(Ui.landZoom==1,"Zurück bei 9 × 9");  // ↳ Ausgangsstufe.
        Send(new InputEventMouseButton{Position=Ui.landArea.GetCenter(),ButtonIndex=MouseButton.WheelUp,Factor=1,Pressed=true});yield return 0;  // ↳ Rad nach vorn über der Mitte.
        Must(Ui.landZoom==0&&Ui.landCentre==default,"Mausrad näher");  // ↳ Die Mitte bleibt.
        Send(new InputEventMouseButton{Position=Ui.landArea.Position+new Vector2(2,2),ButtonIndex=MouseButton.WheelDown,Factor=1,Pressed=true});yield return 0;  // ↳ Rad zurück über der Nordwestecke.
        Must(Ui.landZoom==1&&Ui.landCentre==new Tract(2,2),$"Mausrad weiter um die Ecke · {Ui.landCentre.Id}");  // ↳ Das Eckgebiet −2/−2 bleibt in der Ecke, die Karte wächst nach Südosten.
        Hit("Landkarte Hof");yield return 0;  // ↳ Hof wieder in die Mitte.
        Hit("Landkarte Osten");yield return 0;Hit("Landkarte Süden");yield return 0;yield return 0;  // ↳ Je ein Drittel des Ausschnitts.
        Must(Ui.landCentre==new Tract(3,3)&&!Ui.Locked("Landkarte Hof"),"Verschieben");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Drei Gebiete nach Osten und Süden.
        Hit("Landkarte Hof");yield return 0;yield return 0;  // ↳ Zurück.
        Must(Ui.landCentre==default&&Ui.Locked("Landkarte Hof")&&(Ui.ModeOf("Landkarte Hof")&FaceMode.Locked)==0,"Hof in der Mitte");  // ↳ Matt ohne Schloss wie die Zoomtasten, solange er dort ist.

        // 5 · Feste Gebiete führen in ihre Fenster, der Nebel nennt den Sperrgrund.
        Ui.landPick=default;yield return 0;yield return 0;  // ↳ Der Hof.
        Must(!Ui.HasAction("Gebiet erkunden")&&Ui.HasAction("Landkarte Grundstücke"),"Hof ohne Streifzug");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Weg zu den Grundstücken.
        Hit("Landkarte Grundstücke");yield return 0;yield return 0;  // ↳ Wechselt ins Fenster Grundstück.
        Must(Panel=="land","Hof führt zu den Grundstücken");  // ↳ Dasselbe Fenster wie über die Leiste.
        Ui.OpenLandMap(V.PlaceTract(Outskirts.Forest));yield return 0;yield return 0;  // ↳ Talwald.
        Must(Panel=="karte"&&Ui.HasAction("Landkarte Zum Umland")&&!Ui.HasAction("Gebiet erkunden"),"Talwald ohne Streifzug der Karte");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Funde wie im Umland.
        Hit("Landkarte Zum Umland");yield return 0;yield return 0;  // ↳ Wechselt ins Umland.
        Must(Panel=="umland","Talwald führt ins Umland");  // ↳ Seitenfenster.
        Tract town=default;for(int x=-3;x<=3&&town==default;x++)for(int z=-3;z<=3;z++)if(V.LevelOf(new(x,z))==TractLevel.Village){town=new(x,z);break;}  // ↳ Ein Gebiet des Dorfs.
        Ui.OpenLandMap(town);yield return 0;yield return 0;  // ↳ Das Dorf.
        Must(town!=default&&Ui.HasAction("Landkarte Zum Marktplatz")&&!Ui.HasAction("Gebiet erkunden"),"Dorf ohne Streifzug");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Weg zum Markt.
        var fog=new Tract(-6,0);Ui.landPick=fog;yield return 0;yield return 0;  // ↳ Weit im Westen.
        Must(V.LevelOf(fog)==TractLevel.Fog&&Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden").Contains("Erkunde zuerst ein Gebiet daneben",StringComparison.Ordinal),"Nebel gesperrt · "+Ui.TipFor("Gebiet erkunden"));  // ↳ Sperrgrund aus dem Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht im Nebel.

        // 6 · Hofsuche und Umland als Einstieg.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="erkunden";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach dem Erkunden.
        Hit("Treffer Landkarte");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="karte"&&Ui.landPick==first,"Hofsuche führt zur Landkarte");  // ↳ Mit demselben Vorschlag.
        Open("umland");yield return 0;yield return 0;  // ↳ Das Fenster Umland.
        Must(Ui.HasAction("Landkarte"),"Verweis im Umland");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Unten im Fenster.
        Hit("Landkarte");yield return 0;yield return 0;  // ↳ Zur Landkarte.
        Must(Panel=="karte","Umland führt zur Landkarte");  // ↳ Großes Fenster.
        // Unter der Landkarte steht wie unter jedem großen Fenster der ruhige Hilfestreifen. Bisher lag das Hinweisband über dem Fensterkopf.
        Must(Ui.WindowCard() is {} map&&Ui.ActionArea("Kontexthilfe").Position.Y>=map.End.Y,"Hilfestreifen unter der Landkarte · "+Ui.ActionArea("Kontexthilfe"));  // ↳ Die Hilfe beginnt unterhalb der Fensterkarte.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Menü, Zoom, Wahl und Verweise legen nichts an.

        // 7 · Start über das Fenster, Schild am Ausgang, Figur unterwegs ausgeblendet, Speichern und Laden unterwegs.
        var finds=V.TractFinds(first);int stock=V.S.Lots.Where(l=>Outskirts.IsGood(l.K)).Sum(l=>l.N);  // ↳ Feste Funde dieses Tags und Bestand vorher.
        Ui.OpenLandMap(first);yield return 0;yield return 0;  // ↳ Das vorgeschlagene Gebiet.
        Hit("Gebiet erkunden");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].Tool==Outskirts.Tool&&V.Player.Jobs[0].K==first.Key&&Note.Contains("Unerkundetes Gebiet",StringComparison.Ordinal),"Start über das Fenster");  // ↳ Auftrag und Meldung.
        var gate=V.Player.Jobs[0].Goal;  // ↳ Ausgang am Hofrand.
        Open("umland");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");  // ↳ Umland auf dem Weg zum Ausgang.
        for(int i=0;i<5000&&!V.Roaming;i++)V.Advance(.1/Valley.ClockRate);  // ↳ Bis zur Ankunft am Ausgang.
        Must(V.Roaming&&V.ForayBack is {} back&&back>V.F.Minutes,"Unterwegs im Gebiet");yield return 0;yield return 0;  // ↳ Rückkehr liegt in der Zukunft.
        Must(!World.FigureShown(V.Player.Id),"Figur unterwegs ausgeblendet");  // ↳ Die Hofperson ist draußen.
        World.Focus(WorldView.Grid(gate),20);World.Pitch=Math.Min(World.Pitch,.9f);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Kamera über dem Ausgang.
        Must(Ui.HasAction("Wegweiser Landkarte"),"Schild am Ausgang");  // ↳ Schild mit dem Gebiet.
        Hit("Wegweiser Landkarte");yield return 0;yield return 0;  // ↳ Klick auf das Schild.
        Must(Panel=="karte"&&Ui.landPick==first&&Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden")=="Beende zuerst die laufende Arbeit.","Schild öffnet die Landkarte mit dem Ziel");  // ↳ Ein Gang zur Zeit.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Karte unterwegs mit goldenem Rahmen.
        Open("umland");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Umland unterwegs.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;  // ↳ Speichern und Laden mitten im Gebiet.
        Must(V.Roaming&&!World.FigureShown(V.Player.Id),"Nach dem Laden weiter unterwegs");  // ↳ Gang und Darstellung bleiben.

        // 8 · Rückkehr: Funde im Lager, das Gebiet trägt seinen Namen, ein Gang je Gebiet und Tag, Nachbarn überblickt.
        Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        int found=finds.Sum(f=>f.N);var view=V.TractInfo(first);  // ↳ Stück aus dem Gebiet und neue Ansicht.
        Must(view.Level==TractLevel.Known&&V.S.Lots.Where(l=>Outskirts.IsGood(l.K)).Sum(l=>l.N)==stock+found&&World.FigureShown(V.Player.Id),$"Zurück mit {found} Stück · {Note}");  // ↳ Erkundet, Funde im Lager, Figur sichtbar.
        Ui.OpenLandMap();yield return 0;yield return 0;  // ↳ Neuer Vorschlag.
        Must(Ui.landPick!=first&&V.LevelOf(Ui.landPick)==TractLevel.Seen,"Neuer Vorschlag nach dem Erkunden");  // ↳ Das erkundete Gebiet ist nicht mehr vorgeschlagen.
        Ui.landPick=first;yield return 0;yield return 0;  // ↳ Das erkundete Gebiet.
        Must(Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden").StartsWith($"Heute warst du schon im Gebiet {view.Name}",StringComparison.Ordinal),"Ein Gang je Gebiet und Tag · "+Ui.TipFor("Gebiet erkunden"));  // ↳ Sperrgrund mit Flurname.
        Must(V.LevelOf(new(first.X-1,first.Z))==TractLevel.Seen,"Nachbar dahinter überblickt");  // ↳ Der Nebel weicht.
        Hit("Landkarte näher");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Name des neuen Gebiets auf der Karte.
        Hit("Landkarte weiter");yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Zurück und erneut geprüft.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK LANDKARTE IM SPIEL · Texte passen in jeder Jahreszeit · Kartenmenü, Hofsuche und Umland führen ins Fenster · Vorschlag {first.Id} am Nebelrand · "+  // ↳ Meldet das Ergebnis.
            $"Zoom über sechs Stufen und Mausrad, Verschieben und Hof · Hof, Talwald und Dorf mit eigenen Wegen, Nebel gesperrt · Start über das Fenster, Schild am Ausgang, "+  // ↳ Wege.
            $"Figur unterwegs ausgeblendet, Laden unterwegs · zurück mit {found} Stück aus {view.Name} ({view.Form!.Name}) · {regions} Bedienflächen ohne Überlagerung");  // ↳ Rückkehr und Flächen.
    }  // ↳ Ende von LandMapChecks
}  // ↳ Ende von Main
