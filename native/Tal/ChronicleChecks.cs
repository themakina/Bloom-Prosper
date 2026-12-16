using Godot;
using Bloom;
namespace Tal;

// Client probe for the farm chronicle (BP-090, BP-094, regular customers under BP-066).
// It takes the paths a player has into the window: ledger, notice card, farm post,
// farm guide and the household list. Looking never changes the farm.
public partial class Main
{
    IEnumerable<int> ChronicleChecks(){
        phase="Hofchronik";
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"hofchronik"));
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        byte[] untouched=ValleyStore.Encode(V);
        void Section(string name,int tab){
            Hit(name);Must(Panel=="ledger"&&Ui.ChronicleView.Tab==tab,"Abschnitt "+name);
        }
        void Find(string text){
            var field=Ui.Widget<LineEdit>("chronicle.find");
            field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);
        }

        // The ledger leads to the chronicle and back. A new farm shows an empty book.
        Open("ledger");yield return 0;
        int controls=Ui.AuditPremium();
        Must(Ui.HasAction("Zeitvergleich")&&Ui.HasAction("Heute Nacht")&&Ui.HasAction("Hofkasse"),"Hofbuch behält seine Ansichten");
        Hit("Hofchronik");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView is {Tab:0,Track:"ernte"}&&HonourBook.Tracks.Take(18).All(t=>Ui.HasAction("Wertung "+t.Key))&&
            Ui.HasAction("Wertungen weiter"),"18 Wertungen auf der ersten Seite");
        controls+=Ui.AuditPremium();
        Hit("Wertung land");yield return 0;
        Must(Ui.ChronicleView.Track=="land","Wertung auswählen");controls+=Ui.AuditPremium();
        Section("Chronik",1);yield return 0;
        Must(Ui.ChronicleView.Lines==1&&Ui.Widget<OptionButton>("chronicle.year").ItemCount==2,"Gründungseintrag und Jahresfilter");
        controls+=Ui.AuditPremium();
        Find("Dorfschau xyz");yield return 0;
        Must(Ui.ChronicleView.Lines==0&&Ui.HasAction("Alle Einträge zeigen"),"Leere Suche mit Rückweg");
        Hit("Alle Einträge zeigen");yield return 0;
        Must(Ui.ChronicleView.Lines==1,"Suche zurückgesetzt");
        Section("Jahre",2);yield return 0;controls+=Ui.AuditPremium();
        Section("Stammkunden",3);yield return 0;controls+=Ui.AuditPremium();
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="chronicle","Kontexthilfe der Chronik");Ui.AuditSheet();
        KeyPress(Key.Escape);yield return 0;
        Hit("Haushalte");yield return 0;
        Must(Panel=="freight"&&Ui.HasAction("Stammkunden"),"Haushalte");controls+=Ui.AuditPremium();
        Hit("Stammkunden");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==3,"Rückweg von den Haushalten");
        Hit("Zum Hofbuch");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Hofchronik")&&!Ui.HasAction("Wertung ernte"),"Zurück im Tagesbuch");
        Open("");yield return 0;
        Ui.Explain("chronicle");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0&&Ui.HasAction("Wertung ernte"),"Hofrat führt zur Chronik");
        Open("find");yield return 0;
        var global=Ui.Widget<LineEdit>("global");
        global.GrabFocus();global.Text="Stammkunden";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;
        Hit("Treffer Stammkunden");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==3,"Hofsuche führt zu den Stammkunden");
        Open("");yield return 0;
        Must(V.Standing() is {Points:0,Honours:0}&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");
        GD.Print("OK HOFCHRONIK FENSTER · Hofbuch, Hofrat, Hofsuche, Kontexthilfe und Haushalte führen hinein · 4 Abschnitte, 18 Wertungen auf der ersten Seite, Suche und Jahresfilter · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");

        // First harvest: the entry arrives as a card and the card opens its track.
        var at=new Cell(0,0);
        Must(Act(V.Order("hoe",at)),"Beet");Drain();
        Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();
        for(int i=0;i<6&&!V.F.Tiles.Single().Ready;i++){
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(Act(V.Order("water",at)),"Gießen");Drain();}
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
        }
        Must(V.Annals.Honours.Count==0&&!News.Any(n=>n.Kind==BulletinKind.Honour),"Arbeit allein zeichnet nicht aus");
        Ui.ForgetAnnouncements();
        decimal cash=V.F.Money;int harvestDay=V.F.Day;
        Must(Act(V.Order("harvest",at)),"Ernte");Drain();ObserveHof();Open("");yield return 0;yield return 0;
        var card=News.First(n=>n.Kind==BulletinKind.Honour);
        Must(V.Annals.Honours[0]==new Honour("ernte_1",harvestDay,1)&&V.F.Money==cash&&card.Text.StartsWith("Auszeichnung · ")&&!card.Read&&
            Ui.HasAction("Meldung ansehen")&&Ui.HasAction("Meldung später"),"Karte zur ersten Ernte");
        Ui.AuditPremium();
        Hit("Meldung ansehen");yield return 0;
        string shown=HonourBook.All.Single(h=>card.Text.StartsWith($"Auszeichnung · {h.Title} · ")).Track.Key;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0&&Ui.ChronicleView.Track==shown&&News.First(n=>n.Kind==BulletinKind.Honour).Read,"Karte öffnet ihre Wertung");
        Ui.AuditPremium();

        // First sale: receipt record and customer book. Then the farm post leads back.
        Open("");yield return 0;
        int quality=Enumerable.Range(0,3).Single(q=>V.F.Stock("radish",q)==1);
        if(V.Offer(V.Market.Id,"radish",quality,1) is not {} offer)throw new InvalidOperationException(phase+" · kein Marktangebot");
        Must(Act(V.Ship(offer)),"Verkauf");Drain();ObserveHof();yield return 0;
        Must(V.Annals.Honours.Any(h=>h.Id=="absatz_1")&&V.Annals.Records["verkauf"]==new Mark(offer.Price,V.F.Day)&&
            V.PatronOf(offer.Buyer) is {Days:1,Units:1}&&V.F.Money==cash+offer.Price,"Erster Verkauf im Kundenbuch");
        Open("inbox");yield return 0;Choose("notice",8);yield return 0;
        int honours=News.Count(n=>n.Kind==BulletinKind.Honour);
        Must(honours>=2&&Ui.HasAction("Zur Hofchronik")&&!Ui.HasAction("Zur Möglichkeit"),"Hofpost filtert Auszeichnungen");
        Ui.AuditPremium();
        Hit("Zur Hofchronik");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==0,"Hofpost führt zur Chronik");
        Section("Chronik",1);yield return 0;
        int entries=Ui.ChronicleView.Lines;
        Must(entries==V.ChronicleLines().Count&&entries>=4,"Einträge der Chronik");
        Find("Rekord");yield return 0;
        Must(Ui.ChronicleView.Lines==V.Annals.Records.Count&&V.Annals.Records.Count>=2,"Suche nach Rekorden");
        Find("");yield return 0;Choose("chronicle.year",1);yield return 0;
        Must(Ui.ChronicleView is {Year:1}&&Ui.ChronicleView.Lines==entries,"Jahresfilter");
        Ui.AuditPremium();
        Section("Stammkunden",3);yield return 0;Ui.AuditPremium();

        // Save and load keep every entry and announce nothing twice.
        int count=V.Annals.Honours.Count,points=V.Standing().Points;
        Slot=3;Must(Save(false),"Speichern");
        var farm=V;Load(3);yield return 0;ObserveHof();
        Must(V!=farm&&!Store.Recovered&&V.Annals.Honours.Count==count&&V.Standing().Points==points&&V.PatronOf(offer.Buyer) is {Days:1}&&
            News.Count(n=>n.Kind==BulletinKind.Honour)==honours&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Chronik nach dem Laden");
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;
        Must(Ui.ChronicleView.Tab==0&&Ui.HasAction("Wertung absatz"),"Chronik nach dem Laden öffnen");
        GD.Print("OK HOFCHRONIK SPIEL · erste Ernte an Tag ",harvestDay," als Karte mit Sprung zur Wertung · erster Verkauf im Kundenbuch · Hofpost, Suche und Jahresfilter · ",count," Auszeichnungen und ",points," Ansehen nach Speichern und Laden unverändert");

        // The show garden predates the chronicle. It receives its book quietly and closes a year in play.
        LoadWorld(Example());Open("");yield return 0;
        Must(V.Annals is {Since:74,Years.Count:1}&&V.Standing().Points>0&&!News.Any(n=>n.Kind==BulletinKind.Honour),"Stiller Nachtrag im Schaugarten");
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Ui.AuditPremium();
        for(int i=0;i<HonourBook.Tracks.Count;i++){
            if(i>0&&i%18==0){Hit("Wertungen weiter");yield return 0;}
            Hit("Wertung "+HonourBook.Tracks[i].Key);yield return 0;Ui.AuditPremium();
        }
        Section("Chronik",1);yield return 0;
        Must(Ui.ChronicleView.Lines>7&&Ui.Widget<OptionButton>("chronicle.year").ItemCount==3,"Mehrseitige Chronik");
        Ui.AuditPremium();
        Section("Jahre",2);yield return 0;Ui.AuditPremium();
        Section("Stammkunden",3);yield return 0;Ui.AuditPremium();
        Open("");yield return 0;
        int year=V.F.Year,before=V.Annals.Years.Count;
        for(int i=0;i<80&&V.F.Year==year;i++){
            Drain();
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
        }
        var page=News.FirstOrDefault(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith($"Jahr {year} abgeschlossen · "));
        Must(V.F.Year==year+1&&V.Annals.Years.Count==before+1&&V.Annals.Years[^1].Year==year&&page!=null,"Jahresseite im Spiel");
        Ui.OpenChronicle(page!);yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==2,"Meldung führt zur Jahresseite");Ui.AuditPremium();
        Slot=2;Must(Save(false),"Schaugarten speichern");
        var garden=V;Load(2);yield return 0;
        Must(V!=garden&&!Store.Recovered&&V.Annals.Years.Count==before+1&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(garden)),"Jahresseite nach dem Laden");
        GD.Print("OK HOFCHRONIK ALTSTAND · Schaugarten ab Tag 74 mit stillem Nachtrag · Jahr ",year," im Spiel abgeschlossen, Seite ",V.Annals.Years.Count," gebunden und gemeldet · ",V.Standing().Honours," Auszeichnungen, Rang ",V.Standing().Title," · gespeichert und geladen");
        Open("");Store=primary;Slot=slot;
    }
}
