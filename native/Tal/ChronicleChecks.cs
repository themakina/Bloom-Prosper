using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Client probe for the farm chronicle (BP-090, BP-094, regular customers under BP-066).
// It takes the paths a player has into the window: ledger, notice card, farm post,
// farm guide and the household list. Looking never changes the farm.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> ChronicleChecks(){  // ↳ Definiert ChronicleChecks mit Rückgabetyp IEnumerable<int>
        phase="Hofchronik";  // ↳ Setzt phase auf "Hofchronik"
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"hofchronik"));  // ↳ Initialisiert primary mit Store
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        byte[] untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
        void Section(string name,int tab){  // ↳ Definiert die lokale Funktion Section
            Hit(name);Must(Panel=="ledger"&&Ui.ChronicleView.Tab==tab,"Abschnitt "+name);  // ↳ Ruft Hit mit name auf
        }  // ↳ Ende von Section
        void Find(string text){  // ↳ Definiert die lokale Funktion Find
            var field=Ui.Widget<LineEdit>("chronicle.find");  // ↳ Initialisiert field mit Ui.Widget<LineEdit>("chronicle.find")
            field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Ruft field.GrabFocus auf
        }  // ↳ Ende von Find

        // The ledger leads to the chronicle and back. A new farm shows an empty book.
        Open("ledger");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        int controls=Ui.AuditPremium();  // ↳ Initialisiert controls mit Ui.AuditPremium()
        Must(Ui.HasAction("Zeitvergleich")&&Ui.HasAction("Heute Nacht")&&Ui.HasAction("Hofkasse"),"Hofbuch behält seine Ansichten");  // ↳ Prüft „Hofbuch behält seine Ansichten“
        Hit("Hofchronik");yield return 0;  // ↳ Löst „Hofchronik“ im Test aus
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView is {Tab:0,Track:"ernte"}&&HonourBook.Tracks.Take(18).All(t=>Ui.HasAction("Wertung "+t.Key))&&  // ↳ Prüft „18 Wertungen auf der ersten Seite“
            Ui.HasAction("Wertungen weiter"),"18 Wertungen auf der ersten Seite");  // ↳ Ruft Ui.HasAction mit "Wertungen weiter" auf
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Hit("Wertung land");yield return 0;  // ↳ Löst „Wertung land“ im Test aus
        Must(Ui.ChronicleView.Track=="land","Wertung auswählen");controls+=Ui.AuditPremium();  // ↳ Prüft „Wertung auswählen“
        Section("Chronik",1);yield return 0;  // ↳ Ruft Section auf
        Must(Ui.ChronicleView.Lines==1&&Ui.Widget<OptionButton>("chronicle.year").ItemCount==2,"Gründungseintrag und Jahresfilter");  // ↳ Prüft „Gründungseintrag und Jahresfilter“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Find("Dorfschau xyz");yield return 0;  // ↳ Ruft Find mit "Dorfschau xyz" auf
        Must(Ui.ChronicleView.Lines==0&&Ui.HasAction("Alle Einträge zeigen"),"Leere Suche mit Rückweg");  // ↳ Prüft „Leere Suche mit Rückweg“
        Hit("Alle Einträge zeigen");yield return 0;  // ↳ Löst „Alle Einträge zeigen“ im Test aus
        Must(Ui.ChronicleView.Lines==1,"Suche zurückgesetzt");  // ↳ Prüft „Suche zurückgesetzt“
        Section("Jahre",2);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Section auf
        Section("Stammkunden",3);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Section auf
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="chronicle","Kontexthilfe der Chronik");Ui.AuditSheet();  // ↳ Prüft „Kontexthilfe der Chronik“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Haushalte");yield return 0;  // ↳ Löst „Haushalte“ im Test aus
        Must(Panel=="freight"&&Ui.HasAction("Stammkunden"),"Haushalte");controls+=Ui.AuditPremium();  // ↳ Prüft „Haushalte“
        Hit("Stammkunden");yield return 0;  // ↳ Löst „Stammkunden“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==3,"Rückweg von den Haushalten");  // ↳ Prüft „Rückweg von den Haushalten“
        Hit("Zum Hofbuch");yield return 0;  // ↳ Löst „Zum Hofbuch“ im Test aus
        Must(Panel=="ledger"&&Ui.HasAction("Hofchronik")&&!Ui.HasAction("Wertung ernte"),"Zurück im Tagesbuch");  // ↳ Prüft „Zurück im Tagesbuch“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.Explain("chronicle");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Ruft Ui.Explain mit "chronicle" auf
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0&&Ui.HasAction("Wertung ernte"),"Hofrat führt zur Chronik");  // ↳ Prüft „Hofrat führt zur Chronik“
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        var global=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert global mit Ui.Widget<LineEdit>("global")
        global.GrabFocus();global.Text="Stammkunden";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Ruft global.GrabFocus auf
        Hit("Treffer Stammkunden");yield return 0;  // ↳ Löst „Treffer Stammkunden“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==3,"Hofsuche führt zu den Stammkunden");  // ↳ Prüft „Hofsuche führt zu den Stammkunden“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.Standing() is {Points:0,Honours:0}&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");  // ↳ Prüft „Lesen ändert den Hof nicht“
        GD.Print("OK HOFCHRONIK FENSTER · Hofbuch, Hofrat, Hofsuche, Kontexthilfe und Haushalte führen hinein · 4 Abschnitte, 18 Wertungen auf der ersten Seite, Suche und Jahresfilter · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");  // ↳ Gibt "OK HOFCHRONIK FENSTER · Hofbuch… aus

        // First harvest: the entry arrives as a card and the card opens its track.
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Must(Act(V.Order("hoe",at)),"Beet");Drain();  // ↳ Prüft „Beet“
        Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();  // ↳ Prüft „Saat“
        for(int i=0;i<6&&!V.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<6&&!V.F.Tiles.Single().Ready
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(Act(V.Order("water",at)),"Gießen");Drain();}  // ↳ Führt den Zweig aus, wenn !V.Game.Wet(V.F.Tiles.Single())
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Initialisiert night mit V.Finish()
        }  // ↳ Ende von Zählschleife
        Must(V.Annals.Honours.Count==0&&!News.Any(n=>n.Kind==BulletinKind.Honour),"Arbeit allein zeichnet nicht aus");  // ↳ Prüft „Arbeit allein zeichnet nicht aus“
        Ui.ForgetAnnouncements();  // ↳ Ruft Ui.ForgetAnnouncements auf
        decimal cash=V.F.Money;int harvestDay=V.F.Day;  // ↳ Initialisiert cash mit V.F.Money
        Must(Act(V.Order("harvest",at)),"Ernte");Drain();ObserveHof();Open("");yield return 0;yield return 0;  // ↳ Prüft „Ernte“
        var card=News.First(n=>n.Kind==BulletinKind.Honour);  // ↳ Initialisiert card mit News.First(n=>n.Kind==BulletinKind.Honour)
        Must(V.Annals.Honours[0]==new Honour("ernte_1",harvestDay,1)&&V.F.Money==cash&&card.Text.StartsWith("Auszeichnung · ")&&!card.Read&&  // ↳ Prüft „Karte zur ersten Ernte“
            Ui.HasAction("Meldung ansehen")&&Ui.HasAction("Meldung später"),"Karte zur ersten Ernte");  // ↳ Ruft Ui.HasAction mit "Meldung ansehen" auf
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Meldung ansehen");yield return 0;  // ↳ Löst „Meldung ansehen“ im Test aus
        string shown=HonourBook.All.Single(h=>card.Text.StartsWith($"Auszeichnung · {h.Title} · ")).Track.Key;  // ↳ Initialisiert shown mit HonourBook.All.Single(h=>card.Text…
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0&&Ui.ChronicleView.Track==shown&&News.First(n=>n.Kind==BulletinKind.Honour).Read,"Karte öffnet ihre Wertung");  // ↳ Prüft „Karte öffnet ihre Wertung“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf

        // First sale: receipt record and customer book. Then the farm post leads back.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        int quality=Enumerable.Range(0,3).Single(q=>V.F.Stock("radish",q)==1);  // ↳ Initialisiert quality mit den eindeutigen Treffer aus Enumerable.Range(0,3)
        if(V.Offer(V.Market.Id,"radish",quality,1) is not {} offer)throw new InvalidOperationException(phase+" · kein Marktangebot");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls V.Offer(V.Market.Id,"radish",quality,1)…
        Must(Act(V.Ship(offer)),"Verkauf");Drain();ObserveHof();yield return 0;  // ↳ Prüft „Verkauf“
        Must(V.Annals.Honours.Any(h=>h.Id=="absatz_1")&&V.Annals.Records["verkauf"]==new Mark(offer.Price,V.F.Day)&&  // ↳ Prüft „Erster Verkauf im Kundenbuch“
            V.PatronOf(offer.Buyer) is {Days:1,Units:1}&&V.F.Money==cash+offer.Price,"Erster Verkauf im Kundenbuch");  // ↳ Ruft V.PatronOf mit offer.Buyer auf
        Open("inbox");yield return 0;Choose("notice",8);yield return 0;  // ↳ Ruft Open mit "inbox" auf
        int honours=News.Count(n=>n.Kind==BulletinKind.Honour);  // ↳ Initialisiert honours mit News.Count(n=>n.Kind==BulletinKind.Honour)
        Must(honours>=2&&Ui.HasAction("Zur Hofchronik")&&!Ui.HasAction("Zur Möglichkeit"),"Hofpost filtert Auszeichnungen");  // ↳ Prüft „Hofpost filtert Auszeichnungen“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Zur Hofchronik");yield return 0;  // ↳ Löst „Zur Hofchronik“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0,"Hofpost führt zur Chronik");  // ↳ Prüft „Hofpost führt zur Chronik“
        Section("Chronik",1);yield return 0;  // ↳ Ruft Section auf
        int entries=Ui.ChronicleView.Lines;  // ↳ Initialisiert entries mit Ui.ChronicleView.Lines
        Must(entries==V.ChronicleLines().Count&&entries>=4,"Einträge der Chronik");  // ↳ Prüft „Einträge der Chronik“
        Find("Rekord");yield return 0;  // ↳ Ruft Find mit "Rekord" auf
        Must(Ui.ChronicleView.Lines==V.Annals.Records.Count&&V.Annals.Records.Count>=2,"Suche nach Rekorden");  // ↳ Prüft „Suche nach Rekorden“
        Find("");yield return 0;Choose("chronicle.year",1);yield return 0;  // ↳ Ruft Find mit "" auf
        Must(Ui.ChronicleView is {Year:1}&&Ui.ChronicleView.Lines==entries,"Jahresfilter");  // ↳ Prüft „Jahresfilter“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Section("Stammkunden",3);yield return 0;Ui.AuditPremium();  // ↳ Ruft Section auf

        // Save and load keep every entry and announce nothing twice.
        int count=V.Annals.Honours.Count,points=V.Standing().Points;  // ↳ Legt count, points vom Typ int an
        Slot=3;Must(Save(false),"Speichern");  // ↳ Setzt Slot auf 3
        var farm=V;Load(3);yield return 0;ObserveHof();  // ↳ Initialisiert farm mit V
        Must(V!=farm&&!Store.Recovered&&V.Annals.Honours.Count==count&&V.Standing().Points==points&&V.PatronOf(offer.Buyer) is {Days:1}&&  // ↳ Prüft „Chronik nach dem Laden“
            News.Count(n=>n.Kind==BulletinKind.Honour)==honours&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Chronik nach dem Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.ChronicleView.Tab==0&&Ui.HasAction("Wertung absatz"),"Chronik nach dem Laden öffnen");  // ↳ Prüft „Chronik nach dem Laden öffnen“
        GD.Print("OK HOFCHRONIK SPIEL · erste Ernte an Tag ",harvestDay," als Karte mit Sprung zur Wertung · erster Verkauf im Kundenbuch · Hofpost, Suche und Jahresfilter · ",count," Auszeichnungen und ",points," Ansehen nach Speichern und Laden unverändert");  // ↳ Gibt „OK HOFCHRONIK SPIEL · erste Ernte an Tag “ aus

        // The show garden predates the chronicle. It receives its book quietly and closes a year in play.
        LoadWorld(Example());Open("");yield return 0;  // ↳ Ruft LoadWorld mit Example() auf
        Must(V.Annals is {Since:74,Years.Count:1}&&V.Standing().Points>0&&!News.Any(n=>n.Kind==BulletinKind.Honour),"Stiller Nachtrag im Schaugarten");  // ↳ Prüft „Stiller Nachtrag im Schaugarten“
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Ui.AuditPremium();  // ↳ Ruft Open mit "ledger" auf
        for(int i=0;i<HonourBook.Tracks.Count;i++){  // ↳ Wiederholt den Schritt, solange i<HonourBook.Tracks.Count
            if(i>0&&i%18==0){Hit("Wertungen weiter");yield return 0;}  // ↳ Führt den Zweig aus, wenn i>0&&i%18==0
            Hit("Wertung "+HonourBook.Tracks[i].Key);yield return 0;Ui.AuditPremium();  // ↳ Ruft Hit auf
        }  // ↳ Ende von Zählschleife
        Section("Chronik",1);yield return 0;  // ↳ Ruft Section auf
        Must(Ui.ChronicleView.Lines>7&&Ui.Widget<OptionButton>("chronicle.year").ItemCount==3,"Mehrseitige Chronik");  // ↳ Prüft „Mehrseitige Chronik“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Section("Jahre",2);yield return 0;Ui.AuditPremium();  // ↳ Ruft Section auf
        Section("Stammkunden",3);yield return 0;Ui.AuditPremium();  // ↳ Ruft Section auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        int year=V.F.Year,before=V.Annals.Years.Count;  // ↳ Legt year, before vom Typ int an
        for(int i=0;i<80&&V.F.Year==year;i++){  // ↳ Wiederholt den Schritt, solange i<80&&V.F.Year==year
            Drain();  // ↳ Ruft Drain auf
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Initialisiert night mit V.Finish()
        }  // ↳ Ende von Zählschleife
        var page=News.FirstOrDefault(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith($"Jahr {year} abgeschlossen · "));  // ↳ Initialisiert page mit den ersten Treffer oder den Standardwert aus News
        Must(V.F.Year==year+1&&V.Annals.Years.Count==before+1&&V.Annals.Years[^1].Year==year&&page!=null,"Jahresseite im Spiel");  // ↳ Prüft „Jahresseite im Spiel“
        Ui.OpenChronicle(page!);yield return 0;  // ↳ Ruft Ui.OpenChronicle mit page! auf
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==2,"Meldung führt zur Jahresseite");Ui.AuditPremium();  // ↳ Prüft „Meldung führt zur Jahresseite“
        Slot=2;Must(Save(false),"Schaugarten speichern");  // ↳ Setzt Slot auf 2
        var garden=V;Load(2);yield return 0;  // ↳ Initialisiert garden mit V
        Must(V!=garden&&!Store.Recovered&&V.Annals.Years.Count==before+1&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(garden)),"Jahresseite nach dem Laden");  // ↳ Prüft „Jahresseite nach dem Laden“
        GD.Print("OK HOFCHRONIK ALTSTAND · Schaugarten ab Tag 74 mit stillem Nachtrag · Jahr ",year," im Spiel abgeschlossen, Seite ",V.Annals.Years.Count," gebunden und gemeldet · ",V.Standing().Honours," Auszeichnungen, Rang ",V.Standing().Title," · gespeichert und geladen");  // ↳ Gibt "OK HOFCHRONIK ALTSTAND ·… aus
        Open("");Store=primary;Slot=slot;  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von ChronicleChecks
}  // ↳ Ende von Main
