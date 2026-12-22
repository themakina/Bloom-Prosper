using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> BotanyChecks(){  // ↳ Definiert BotanyChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Buchhandel";  // ↳ Setzt phase auf "Buchhandel"
        void Work(Result r){  // ↳ Definiert die lokale Funktion Work
            Must(r.Ok,r.Message);  // ↳ Prüft r.Ok
            Drain();  // ↳ Ruft Drain auf
        }  // ↳ Ende von Work
        void Text(string id,string value){  // ↳ Definiert die lokale Funktion Text
            var field=Ui.Widget<LineEdit>(id);  // ↳ Initialisiert field mit Ui.Widget<LineEdit>(id)
            field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);  // ↳ Setzt field.Text auf value
        }  // ↳ Ende von Text
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Work(V.Order("hoe",new(0,0)));  // ↳ Ruft Work auf
        var priorDesk=Desk;var profile=DeskSlot;  // ↳ Sichert die im isolierten Prüfhof aktiven Bedienvorgaben.
        var priorFarm=ValleyStore.Encode(V);  // ↳ Belegt, dass eine Einstellung keine Saat verbraucht oder eine Pflanze anlegt.
        Desk=new();  // ↳ Die Probe beginnt mit der üblichen Normaldichte.
        try{  // ↳ Hält den Vergleich von den nachfolgenden Prüfungen getrennt.
            Hit("Saatgut");yield return 0;Hit("Dichtewirkung");yield return 0;  // ↳ Öffnet den Vergleich für Radieschen.
            var start=Valley.Content.Goods["radish"];  // ↳ Der Ausgangsbestand enthält reguläre Saat für den Vergleich.
            var normal=Bloom.Planting.For(start);var dense=Bloom.Planting.For(start,1);  // ↳ Prüft die Dichte mit dem tatsächlich verwendeten Katalog.
            Hit("Dichte Eng");yield return 0;  // ↳ Wählt die dichte Variante direkt in der Gegenüberstellung.
            Must(Density==1&&dense.Plants>normal.Plants&&dense.Portions>normal.Portions&&dense.Water>normal.Water&&dense.GradePenalty>0,"Enge Saat mit Mehrbedarf und Gütefolge");  // ↳ Zeigt Nutzen und Aufwand zusammen.
            Hit("Für diese Kultur");yield return 0;Hit("Dichte Weit");yield return 0;Hit("Für alle Kulturen");yield return 0;  // ↳ Überlagert die gemeinsame Vorgabe mit einer Ausnahme.
            Hit("Dichte Einzelexemplar");yield return 0;  // ↳ Die einmalige dünne Aussaat bleibt außerhalb der Profilvorgaben.
            Must(Density==-2&&!Ui.HasAction("Für alle Kulturen"),"Einzelexemplar sperrt eine Reihenvorgabe");  // ↳ Verhindert eine versehentliche dauerhafte Änderung.
            Hit("Zur Saatwahl");yield return 0;Open("");GetDesk(profile);yield return 0;  // ↳ Liest die Werte aus der isolierten Konfigurationsdatei.
            Hit("Saatgut");yield return 0;  // ↳ Eine frische Wahl verwendet die gespeicherte Kulturvorgabe.
            Must(Density==1&&Desk.SeedDensity("lettuce")==-1,"Getrennte Saatvorgaben nach Profilwechsel");  // ↳ Salat erbt die gemeinsame Einstellung.
            Hit("Dichtewirkung");yield return 0;Hit("Vorgabe erben");yield return 0;  // ↳ Löst nur die Radieschenausnahme.
            Must(Density==-1&&Desk.SeedOverrides.Count==0&&ValleyStore.Encode(V).SequenceEqual(priorFarm),"Vorgabe ohne Buchung");  // ↳ Weder das Saatlager noch ein Auftrag haben sich verändert.
            KeyPress(Key.Escape);yield return 0;  // ↳ Esc soll nur die Vergleichsebene verlassen.
            Must(Panel=="seeds"&&Ui.HasAction("Dichtewirkung"),"Dichtevergleich kehrt zur Saatwahl zurück");  // ↳ Die Kultur bleibt sichtbar.
            GD.Print("OK SAATDICHTE · Weit, Normal, Eng, Einzelexemplar, Wirkung, Profil, Kulturvorgabe und Rückkehr ohne Buchung");  // ↳ Bindet die tatsächliche Spielprobe ans Register.
        }finally{Desk=priorDesk;PersistDesk();Density=priorDesk.SeedDensity(Crop);Open("");}  // ↳ Stellt die zuvor aktive Konfiguration wieder her.
        yield return 0;  // ↳ Baut die Werkzeugleiste für die Pflanzenbuchprobe neu auf.
        Hit("Saatgut");yield return 0;Hit("Saat weiter");yield return 0;  // ↳ Löst „Saatgut“ im Test aus
        Hit("Mangold");yield return 0;Hit("Pflanzenbuch");yield return 0;  // ↳ Löst „Mangold“ im Test aus
        Must(Frozen&&Panel=="flora","Lexikon pausiert");  // ↳ Prüft „Lexikon pausiert“
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Text("plant-name","beta");yield return 0;  // ↳ Ruft Text auf
        Hit("Eintrag FL-126");yield return 0;  // ↳ Löst „Eintrag FL-126“ im Test aus
        Hit("Vergleich merken");yield return 0;  // ↳ Löst „Vergleich merken“ im Test aus
        Hit("Eintrag FL-165");yield return 0;yield return 0;Shot("buch-vergleich");  // ↳ Löst „Eintrag FL-165“ im Test aus
        Hit("Erntevergleich");yield return 0;Choose("density",2);yield return 0;  // ↳ Löst „Erntevergleich“ im Test aus
        Hit("Erntevergleich");yield return 0;  // ↳ Löst „Erntevergleich“ im Test aus
        Hit("Alle anzeigen");yield return 0;Choose("plant-filter",5);yield return 0;  // ↳ Löst „Alle anzeigen“ im Test aus
        Text("plant-name","amanita");yield return 0;  // ↳ Ruft Text auf
        Hit("Eintrag FL-230");yield return 0;yield return 0;Shot("buch-hinweis");  // ↳ Löst „Eintrag FL-230“ im Test aus
        Must(!Ui.Named("Zur Aussaat")&&before.SequenceEqual(ValleyStore.Encode(V)),"Hinweis ohne Vermehrung oder Kauf");  // ↳ Prüft „Hinweis ohne Vermehrung oder Kauf“
        Hit("Alle anzeigen");yield return 0;  // ↳ Löst „Alle anzeigen“ im Test aus
        Text("plant-name","peperoni");yield return 0;Hit("Eintrag FL-341");yield return 0;yield return 0;  // ↳ Findet das Cayenne-Chili unter seinem Handelsnamen (BP-035.03).
        Must(Ui.Shows("Buchsaat chili")&&Ui.Shows("Zur Aussaat")&&!Ui.Shows("Buchsaat paprika"),"Cayenne-Chili mit eigener Saat");  // ↳ Die Kulturform zeigt Kauf und Aussaat ihrer eigenen Beetkultur, ohne zu klicken.
        Text("plant-name","chili");yield return 0;Hit("Eintrag FL-029");yield return 0;yield return 0;  // ↳ Öffnet den Sammelnamen der Gattung.
        Must(!Ui.Shows("Buchsaat chili")&&!Ui.Shows("Zur Aussaat")&&before.SequenceEqual(ValleyStore.Encode(V)),"Chili als Gattung ohne Saat");  // ↳ Die Gattung bietet weder Kauf noch Aussaat an.
        Hit("Alle anzeigen");yield return 0;  // ↳ Hebt die Suche wieder auf.
        Text("plant-name","gartenerbse");yield return 0;Hit("Eintrag FL-047");yield return 0;  // ↳ Ruft Text auf
        Text("plant-note","Saat für das nächste Frühjahr");  // ↳ Ruft Text auf
        Hit("Pflanze merken");yield return 0;  // ↳ Löst „Pflanze merken“ im Test aus
        Choose("density",3);yield return 0;  // ↳ Ruft Choose auf
        Hit("Buchsaat pea");yield return 0;yield return 0;Shot("buch-erbse");  // ↳ Löst „Buchsaat pea“ im Test aus
        foreach(var frame in SettleAndCarry("flora"))yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry("flora")
        Must(V.F.Money==32-Valley.Content.Goods["pea"].Seed&&V.FreeSeed("pea")==1,"bezahlte Saat");  // ↳ Prüft „bezahlte Saat“
        Hit("Zur Aussaat");yield return 0;  // ↳ Löst „Zur Aussaat“ im Test aus
        Must(Crop=="pea"&&Density==-2&&Tool=="sow","Saat ins Beet");  // ↳ Prüft „Saat ins Beet“
        World.Focus(new(0,0,1),20);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("buch-plan");Plot(0,0);Drain();  // ↳ Gibt 0 als nächsten Wert aus
        var tile=V.F.Tiles.Single();  // ↳ Initialisiert tile mit den eindeutigen Treffer aus V.F.Tiles
        Must(tile.Crop=="pea"&&Planting.For(tile).Plants==1,"Einzelpflanze");  // ↳ Prüft „Einzelpflanze“
        void GrowDay(){  // ↳ Definiert die lokale Funktion GrowDay
            foreach(var t in V.F.Tiles.Where(t=>!t.Ready)){  // ↳ Verarbeitet jedes t aus V.F.Tiles.Where(t=>!t.Ready)
                var c=V.By(t.Id)!.At;  // ↳ Initialisiert c mit V.By(t.Id)!.At
                if(t.Weed)Work(V.Order("weed",c));  // ↳ Ruft Work mit V.Order("weed",c) auf, falls t.Weed
                if(V.S.Water.Can+V.S.Water.Well>0&&V.S.Water.Need(t)>0)Work(V.Order("water",c));  // ↳ Ruft Work mit V.Order("water",c) auf, falls V.S.Water.Can+V.S.Water.Well>0&&V.S…
            }  // ↳ Ende von Schleife über V.F.Tiles.Where(t=>!t.Ready)
            var night=V.Finish();Must(night.Ok,night.Message);  // ↳ Initialisiert night mit V.Finish()
        }  // ↳ Ende von GrowDay
        for(int i=0;i<12&&!tile.Ready;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<12&&!tile.Ready
        Must(tile.Ready&&tile.Ripening==0,"Erntereife");  // ↳ Prüft „Erntereife“
        GrowDay();GrowDay();  // ↳ Ruft GrowDay auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Diary.Notes["FL-047"].Contains("Frühjahr")&&V.Diary.Stars.Contains("FL-047"),"Hofnotiz");  // ↳ Prüft „Hofnotiz“
        Inspect(tile.Id,false);yield return 0;yield return 0;Shot("buch-saat");  // ↳ Ruft Inspect auf
        Hit("Saat gewinnen");Drain();yield return 0;  // ↳ Löst „Saat gewinnen“ im Test aus
        Must(V.FreeSeed("pea")==1&&V.Stock==0&&V.F.Tiles.Single().Crop=="","Ernteverzicht");  // ↳ Prüft „Ernteverzicht“
        GD.Print("OK PFLANZENBUCH · Suche, Peperoni mit Saat und Chili als Gattung ohne Saat, Vergleich, Pilzwarnung, Favorit, Notiz, Kauf, Einzelexemplar, Durchreifen, Laden, eigene Saat");  // ↳ Meldet die geprüften Wege im Pflanzenbuch.
        phase="Gemüsegarten";  // ↳ Setzt phase auf "Gemüsegarten"
        LoadWorld(Valley.Create(263));V.F.Money=700;  // ↳ Frischer Hof mit genug Geld für die Saat aller neuen Kulturen und danach die Einkochküche.
        int n=0;  // ↳ Initialisiert n mit 0
        // Sieben Spalten von −4 bis 8 m und sechs Reihen von 0 bis 10 m bleiben auf der eigenen Parzelle und frei von der
        // späteren Küche bei (−10, 6). Mit 44 Beetkulturen reichen fünf Spalten nicht mehr bis zur Grundstücksgrenze bei 11 m.
        var spots=Enumerable.Range(0,42).Select(i=>new Cell((i%7-2)*2,i/7*2)).GetEnumerator();  // ↳ Feste Reihenfolge der Beetplätze im Abstand von 2 m.
        foreach(var p in Valley.Atlas.Profiles.Values.Where(p=>p.Added)){  // ↳ Verarbeitet jedes p aus Valley.Atlas.Profiles.Values.Where(p=>p…
            Result hoe;  // ↳ Antwort des Hackauftrags am nächsten Platz.
            do{Must(spots.MoveNext(),"Freier Beetplatz für "+p.Key);hoe=V.Order("hoe",spots.Current);}while(!hoe.Ok);  // ↳ Überspringt Plätze, an denen schon ein Hofobjekt steht.
            var at=spots.Current;n++;Drain();  // ↳ Führt das Hacken am gefundenen Platz aus und zählt die Kultur.
            Work(V.Buy(p.Key));Work(V.Order("sow",at,p.Key));  // ↳ Kauft die Saat der neuen Kultur und sät sie ins frische Beet.
        }  // ↳ Ende von Schleife über Valley.Atlas.Profiles.Values…
        for(int i=0;i<15&&V.F.Tiles.Any(t=>!t.Ready);i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<15&&V.F.Tiles.Any(t=>!t.Ready)
        int added=Valley.Atlas.Profiles.Values.Count(p=>p.Added);  // ↳ Initialisiert added mit Valley.Atlas.Profiles.Values.Count(p=>p…
        Must(n==added&&added>=10&&V.F.Tiles.Count(t=>t.Ready)==added,"alle neuen Kulturen");  // ↳ Prüft „alle neuen Kulturen“
        World.Focus(new(0,0,1),12);World.Pitch=.62f;World.Yaw=.32f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("buch-garten");  // ↳ Gibt 0 als nächsten Wert aus
        World.Focus(new(1,0,1),6);World.Yaw=-.48f;World.Pitch=.49f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("buch-nah");  // ↳ Gibt 0 als nächsten Wert aus
        Open("shop");yield return 0;Hit("Sortiment weiter");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Einkauf chard");yield return 0;  // ↳ Löst „Einkauf chard“ im Test aus
        foreach(var frame in SettleAndCarry("shop"))yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry("shop")
        Must(V.FreeSeed("chard")==1,"zweite Handelsseite");  // ↳ Prüft „zweite Handelsseite“
        Hit("Sortiment weiter");yield return 0;Hit("Einkauf chive");yield return 0;  // ↳ Löst „Sortiment weiter“ im Test aus
        foreach(var frame in SettleAndCarry("shop"))yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry("shop")
        Must(V.FreeSeed("chive")==1,"dritte Handelsseite");Shot("buch-handel");  // ↳ Prüft „dritte Handelsseite“
        Hit("Pflanzenbuch");yield return 0;Text("plant-name","Rote Bete");yield return 0;  // ↳ Löst „Pflanzenbuch“ im Test aus
        Hit("Eintrag FL-165");yield return 0;Hit("Erntevergleich");yield return 0;yield return 0;Shot("buch-kasse");  // ↳ Löst „Eintrag FL-165“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var roots=V.F.Tiles.Single(t=>t.Crop=="beet");  // ↳ Initialisiert roots mit den eindeutigen Treffer aus V.F.Tiles
        Work(V.Order("harvest",V.By(roots.Id)!.At));  // ↳ Ruft Work auf
        Must(V.Diary.Picks["beet"].Units==2,"Hofbilanz");  // ↳ Prüft „Hofbilanz“
        var kitchen=V.Build("kitchen",new(-10,6));Must(kitchen.Ok,"Küche · "+kitchen.Message);  // ↳ Baut die Einkochküche und nennt bei einer Ablehnung den Grund.
        Open("preserves");Selected=V.At(new(-10,6))!.Id;yield return 0;  // ↳ Ruft Open mit "preserves" auf
        Hit("Gartenrezepte");yield return 0;Hit("Gartenrezepte");yield return 0;yield return 0;  // ↳ Löst „Gartenrezepte“ im Test aus
        Shot("buch-rezepte");  // ↳ Ruft Shot mit "buch-rezepte" auf
        // Two recipes per page: walk on until the first garden page with the beet jar shows again.
        int gardenPages=(Valley.Atlas.Profiles.Values.Count(p=>p.Process!=null)+1)/2;  // ↳ Initialisiert gardenPages mit (Valley.Atlas.Profiles.Values.Count(p=>p…
        for(int page=1;page<gardenPages;page++){Hit("Gartenrezepte");yield return 0;}  // ↳ Wiederholt den Schritt, solange page<gardenPages
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Shot("buch-einkochen");Hit("Kochen beetjar "+V.S.Lots.Single().Q);Drain();  // ↳ Ruft Shot mit "buch-einkochen" auf
        Must(V.F.Kitchen.Single().K=="beetjar"&&V.Stock==0,"Küchenauftrag aus der Ernte");  // ↳ Prüft „Küchenauftrag aus der Ernte“
        GD.Print("OK GARTENKÜCHE · Preiskurve, Ernteprotokoll, Rezeptwechsel und Bete im Glas");  // ↳ Gibt "OK GARTENKÜCHE · Preiskurve,… aus
        GD.Print($"OK KULTUREN · Saat aus dem Handel, {added} neue Beetkulturen bis zur Reife im selben Hof, drei Handelsseiten");  // ↳ Gibt $"OK KULTUREN · Saat aus dem… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
    }  // ↳ Ende von BotanyChecks
}  // ↳ Ende von Main
