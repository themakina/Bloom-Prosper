using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Verwendet dieselbe Trefferfläche wie beim Spielen.
{  // ↳ Der Prüfpunkt liegt in der aktiven Schaltfläche.
    internal NightReview? ShownNight=>reviewTab==2?nightReview:null;  // ↳ Liest genau die angezeigte Nachtvorschau ohne zweiten Rechenweg.
    internal bool RegionalQuotes(Trade? market,Trade? regional)=>market!=null&&regional!=null&&marketQuote==market&&localQuote==regional&&  // ↳ Vergleicht beide sichtbaren Angebote einschließlich Käufer und Weg.
        standBids.Count==0&&personal.Count==0&&StandAccount==null&&StandLoss==0;  // ↳ Weder alte Gebote noch eine frühere Verlustwarnung bleiben zurück.
    internal Vector2 StandAccountPoint=>hits.Single(h=>h.label=="Kosten und Absatz").rect.GetCenter();  // ↳ Unabhängig von Fensterrand und Skalierung.
    internal bool ChargeShown(int id)=>routePage==2&&detailPage==detail/7&&  // ↳ Vergleicht die sichtbare Seite mit dem tatsächlichen Platz der Charge.
        S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ElementAtOrDefault(detail)?.Id==id;  // ↳ Der Test übernimmt keine gespeicherte Zeilennummer aus dem Rückweg.
    internal bool InspectionShown(int id)=>routePage==8&&filterLot==3&&lotOffset==1&&reviewLot==id&&reviewCount==2;  // ↳ Prüft Filter, zweite Seite, Prüflos und gewählte Teilmenge.
    internal (PathPriority Order,int Time,int Units,bool Fixed,int Row,string Buyers) ComparedChoice=>  // ↳ Erfasst das sichtbare Vergleichsergebnis vor und nach dem Rückweg.
        (priority,timeLimit,minimumUnits,sameGoods!=null,selectedPath,string.Join(",",availablePaths[selectedPath].Buyers));  // ↳ Unterscheidet auch gleich große Lieferungen an verschiedene Haushalte.
    internal bool ColdPaths(Shipment ask)=>routePage==7&&draft==ask&&dayOffers is {Options.Count:>0}&&  // ↳ Prüft die tatsächlich angezeigte Vergleichsauswahl.
        dayOffers.Options.All(o=>o.Delivery?.Options.Source==ask.Source&&o.Stock.All(id=>id==ask.Lot));  // ↳ Jede angebotene Fahrt holt genau die gewählte Kühlcharge.
    internal bool TourMatches(Shipment ask,int count)=>routePage==0&&draft==ask&&cachedTour is {} plan&&  // ↳ Der sichtbare Ladeschein muss zum aktuellen Entwurf passen.
        plan.Options==ask&&plan.Count==count&&plan.CanStart==(count>0);  // ↳ Eine leere neue Quelle darf keinen alten Auftrag behalten.
}  // ↳ Der Klick selbst folgt über die Spieleingabe.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> StandChangeChecks(){  // ↳ Prüft eine geänderte Entnahme im noch geöffneten Haushaltsgebot.
        const string flower="lavender";  // ↳ Verwendet dieselben Schnittblumen für die Bindung und den Einzelverkauf.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Zeigt die Ersatzchargen mit großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=500;  // ↳ Beginnt mit eigenem Hof und ausreichendem Baugeld.
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand für Lavendel");Drain();  // ↳ Eröffnet den Verkaufsweg für einzelne Haushalte.
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Bezieht die spätere Abfrage auf denselben Stand.
        int Add(int n){  // ↳ Legt eine eigene Hauscharge mit regulärer Haltbarkeit an.
            int id=V.F.Next++;V.F.House[flower][1]+=n;  // ↳ Zählt jeden Stiel genau einmal.
            V.S.Lots.Add(new(id,flower,1,n,V.F.Day,V.F.Day+Valley.ShelfLife(flower)-1));  // ↳ Unterscheidet die beiden frischen Chargen trotz gleicher Güte.
            return id;  // ↳ Behält die ursprüngliche Kennung auch über das Laden hinweg.
        }  // ↳ Ende der Bestandsvorbereitung.
        int first=Add(1),last=V.S.Lots.Single().Until;  // ↳ Der erste Stiel ist am Verkaufstag gerade noch haltbar.
        while(V.F.Day<last)Must(V.Finish().Ok,"Lavendel bis zum letzten Tag lagern");  // ↳ Verwendet echte Tageswechsel bis zur zweiten Ernte.
        int second=Add(2),loose=Add(2);  // ↳ Die letzte Charge soll zunächst allein angeboten werden.
        var plan=V.PlanBouquet(flower,1,out var reason);  // ↳ Lässt den verbindlichen Entwurf vom Spiel erstellen.
        Must(plan!=null&&plan.A==first&&plan.B==second&&plan.C==second&&V.TieBouquet(plan).Ok,"Strauß binden · "+reason);  // ↳ Reserviert den älteren Stiel und zwei weitere.
        Drain();LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft die Ausgangslage mit fertig gebundenem Strauß.
        void Cargo(params int[] ids){  // ↳ Vergleicht die tatsächliche Vorschau mit den lesbaren Chargenzeilen.
            var rows=Ui.StandOrigins;  // ↳ Nutzt nur die auf der geöffneten Seite angezeigten Zeilen.
            Must(Ui.StandAccount is {} view&&view.Cargo.SelectMany(p=>Enumerable.Repeat(p.Lot.Id,p.Units)).SequenceEqual(ids),"Andere Entnahme am Stand");  // ↳ Prüft Reihenfolge und Teilmenge.
            var groups=ids.GroupBy(id=>id).ToArray();  // ↳ Fasst gleiche Stiele für den sichtbaren Ladeschein zusammen.
            Must(rows.Count==groups.Length&&groups.Select((g,i)=>rows[i].StartsWith($"Charge #{g.Key} · {g.Count()} Stück ·",StringComparison.Ordinal)).All(match=>match),  // ↳ Akzeptiert keinen leeren oder alten Ladeschein.
                "Meine Ware muss die aktuelle Ladung zeigen · "+string.Join(" | ",rows));  // ↳ Meldet die tatsächlich sichtbaren Kennungen.
        }  // ↳ Ende des Sichtvergleichs.
        Open("shop");yield return 0;Hit("Charge "+flower+" 1");yield return 0;yield return 0;  // ↳ Wählt die einzige freie Lavendelgüte.
        Hit("Kundengebote");yield return 0;yield return 0;  // ↳ Öffnet den Preisvergleich am eigenen Hofstand.
        var field=Ui.Widget<LineEdit>("bids.price");field.Text="0,01";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);  // ↳ Legt für beide Zusagen denselben Stückpreis fest.
        yield return 0;yield return 0;Hit("Kosten und Absatz");yield return 0;yield return 0;  // ↳ Wartet auf die Neuberechnung vor der ersten Prüfung.
        Hit("Meine Ware");yield return 0;yield return 0;Cargo(loose,loose);  // ↳ Zeigt zunächst zwei Stiele aus der freien Charge.
        Hit("Alle Gebote");yield return 0;yield return 0;  // ↳ Die nächste Betätigung verwendet genau diese angezeigte Zusage.
        int buyer=V.CompareStand(stall,flower,1,2,false,.01m).Deals.Keys.First();  // ↳ Wählt einen Haushalt mit gültigem Angebot.
        decimal cash=V.F.Money,wallet=V.S.People[buyer].Wallet;  // ↳ Sichert beide Kassen vor der Übergabe.
        Must(Amount==2&&Ui.HasAction("Zusage "+buyer)&&V.UntieBouquet(V.S.Bouquet!).Ok,"Stiele bei offenem Gebot lösen");  // ↳ Ändert die freie Ladung ohne weiteres Bild.
        var before=ValleyStore.Encode(V);Hit("Zusage "+buyer);  // ↳ Betätigt das alte Angebot vor dem nächsten Aufbau der Anzeige.
        Must(NoteFailed&&Note.Contains("Chargen")&&!V.Selling&&V.Player.Dispatch==null&&before.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Erlaubt nur den Hinweis und keine Reservierung oder Zahlung.
            "Alte Zusage muss folgenlos abgelehnt werden · "+Note);  // ↳ Zeigt bei einem Fehler die empfangene Meldung.
        yield return 0;yield return 0;Cargo(first,second);  // ↳ Verlangt ohne weiteren Klick die neu geöffnete Warenansicht.
        Must(Amount==2&&Ui.Widget<LineEdit>("bids.price").Text=="0,01"&&Ui.HasAction("Alle Gebote")&&!Ui.HasAction("Zusage "+buyer),"Menge und Preis behalten, neue Zustimmung abwarten");  // ↳ Schließt einen direkten zweiten Verkaufsklick aus.
        Hit("Alle Gebote");yield return 0;yield return 0;Hit("Zusage "+buyer);  // ↳ Wählt ausdrücklich denselben Haushalt für die geänderte Ware.
        Must(V.Selling&&V.F.Money==cash&&V.S.People[buyer].Wallet==wallet,"Erst bei Ankunft bezahlen");  // ↳ Trennt Abfahrt und tatsächliche Abrechnung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt die bestätigte Lieferung vor der Übergabe.
        Must(V.Player.Dispatch!=null&&V.Player.Dispatch.SequenceEqual(new[]{first,second})&&V.F.Money==cash,"Neue Stiele beim Laden erhalten");  // ↳ Belegt die konkrete Bindung unterwegs.
        Drain();  // ↳ Führt den tatsächlichen Weg zum Käufer aus.
        Must(V.FindLot(first)==null&&V.FindLot(second)?.N==1&&V.FindLot(loose)?.N==2&&V.F.Money==cash+.02m&&  // ↳ Die zuerst angebotene Charge bleibt vollständig liegen.
            V.S.People[buyer].Wallet==wallet-.02m&&V.SaleNotes(flower).Single().Units==2,"Genau eine Übergabe und zwei Cent in beiden Kassen");  // ↳ Vergleicht beide Buchungsseiten mit dem Verkaufsbeleg.
        Desk.Text=previous;  // ↳ Stellt die Schriftgröße für die nächste Probe wieder her.
        GD.Print("OK STANDWECHSEL 3D · Strauß gelöst, alte Zusage abgelehnt, zwei neue Chargen automatisch gezeigt, erneut zugesagt, nach Laden einmal für 0,02 € verkauft");  // ↳ Bestätigt die vollständig durchlaufene Bedienfolge.
    }  // ↳ Ende der Probe mit wechselnder Ladung.
    IEnumerable<int> StandOriginChecks(){  // ↳ Prüft die sichtbare Aufteilung der Verkaufsmenge auf echte Hauschargen.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Testet die Übersicht mit großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Beginnt mit einem gesonderten Prüfhof.
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand für Herkunft");Drain();  // ↳ Baut den Stand über den regulären Bauweg.
        var bank=V.Diary.Bank??=new();  // ↳ Bereitet zwei unterscheidbare Hofsorten wie in der Schauprobe vor.
        int genes=0;  // ↳ Beginnt mit einem reinerbigen Erbsensatz.
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,i>=Genome.TraitLoci||i%2==0?2:0);  // ↳ Besetzt die Erbanlagen eindeutig.
        int NamedPea(int dna,string name){  // ↳ Legt die Abstammung einer stabilen Hofsorte fest.
            var strain=new Strain{Id=bank.Next+1,Crop="pea",Genes=dna,Dam=bank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Vergibt getrennte Kennungen für Mutter und Nachkomme.
            bank.Next+=2;bank.Lines.Add(strain);bank.Bred++;bank.Stable++;bank.Top=1;  // ↳ Schreibt die passenden Zuchtbuchzähler fort.
            Must(V.NameLine(strain.Id,name).Ok,"Erbsenlinie "+name);return strain.Id;  // ↳ Verwendet die echte Namensvergabe.
        }  // ↳ Ende der Sortenanlage.
        int pearl=NamedPea(genes,"Talperle"),gold=NamedPea(Genome.With(genes,Genome.TraitLoci,0),"Talgold");  // ↳ Zwei verschieden benannte Linien derselben Kultur.
        Must(V.Finish().Ok,"Erster Erntetag am Stand");ObserveHof();  // ↳ Erlaubt eine abweichende Lagerfrist für die ältere Charge.
        Lot Put(string key,int units,int line,int day,string? cultivar=null){  // ↳ Ergänzt kontrollierte Hauschargen derselben Güte.
            int keep=cultivar==null?Valley.ShelfLife(key):Valley.Library.Varieties[cultivar].Orchard!.Keep;  // ↳ Verwendet bei Äpfeln die Haltbarkeit der konkreten Sorte.
            var lot=new Lot(V.F.Next++,key,1,units,day,day+keep-1){Source=1,Line=line,Cultivar=cultivar};  // ↳ Hält Kennung und Haltbarkeit als unabhängige Erwartung fest.
            V.S.Lots.Add(lot);V.F.Bag[key][1]+=units;return lot;  // ↳ Führt Bestandszahl und Herkunft gemeinsam.
        }  // ↳ Ende der vorbereiteten Ernte.
        int today=V.F.Day;  // ↳ Die jüngeren Chargen haben gleiche Fristen und werden nach Nummer geordnet.
        var second=Put("pea",2,pearl,today);  // ↳ Die kleinste Kennung darf erst an zweiter Stelle stehen.
        var first=Put("pea",1,gold,today-1);  // ↳ Diese Charge läuft zuerst ab.
        var third=Put("pea",1,gold,today);  // ↳ Eine weitere Charge derselben Linie bleibt getrennt sichtbar.
        var fourth=Put("pea",2,pearl,today);  // ↳ Von zwei vorhandenen Stücken wird zunächst nur eines benötigt.
        string sort=Valley.Library.Varieties.First(p=>p.Value.Orchard?.Fruit=="apple").Key;  // ↳ Wählt eine tatsächlich vorhandene Apfelsorte.
        var apple=Put("apple",1,0,today,sort);  // ↳ Prüft die Sortenherkunft unabhängig von der Zuchtlinie.
        var plain=Put("radish",1,0,today);  // ↳ Bei fehlender Linie keine der benannten Sorten aus dem vorigen Vergleich übernehmen.
        ObserveHof();  // ↳ Aktualisiert den sichtbaren Prüfhof.
        var before=ValleyStore.Encode(V);  // ↳ Hält auch Geld, Buchungen, Saatbank und Ware vor der Anzeige fest.
        int controls=0;  // ↳ Zählt geprüfte Bedienflächen.
        void Page(int page,params (Lot lot,int count)[] cargo){  // ↳ Vergleicht das vollständige Angebot und nur die tatsächlich sichtbaren Zeilen.
            var account=Ui.StandAccount;  // ↳ Liest die in der Kostenkontrolle gezeigte Berechnung.
            Must(account!=null&&account.Cargo.Select(p=>(p.Lot,p.Units)).SequenceEqual(cargo),"Ladeschein stimmt nicht mit der vorgegebenen Teilmenge überein");  // ↳ Verlangt exakte Reihenfolge, Chargen und Stückzahlen.
            var expected=cargo.Skip(page*3).Take(3).ToArray();  // ↳ Begrenzt die Erwartung auf die gewählte Seite.
            var rows=Ui.StandOrigins;  // ↳ Verwendet den Text der sichtbaren Anzeige.
            Must(rows.Count==expected.Length,"Anzahl der sichtbaren Chargen · "+string.Join(" | ",rows));  // ↳ Erkennt Restzeilen der vorherigen Auswahl.
            for(int i=0;i<expected.Length;i++){  // ↳ Prüft jede Zeile unabhängig von der Kostenberechnung.
                var (lot,n)=expected[i];  // ↳ Unterscheidet die angebotene Teilmenge von der vorhandenen Menge.
                string prefix=$"Charge #{lot.Id} · {n} Stück · bis Tag {lot.Until}";  // ↳ Prüft Kennung, Stückzahl und Lagerfrist gemeinsam.
                if(lot.Line!=0)prefix+=$" · „{(lot.Line==gold?"Talgold":"Talperle")}“ · Linie {lot.Line}";  // ↳ Verknüpft die Zuchtnummer mit ihrem vorgegebenen Namen.
                Must(rows[i].StartsWith(prefix,StringComparison.Ordinal)&&(lot.Cultivar==null||rows[i].Contains(Valley.FruitName(sort))),  // ↳ Verlangt bei Baumobst den Namen der Apfelsorte.
                    $"Erwartet {prefix} · gelesen {rows[i]}");  // ↳ Meldet die betroffene sichtbare Zeile.
            }  // ↳ Ende des Zeilenvergleichs.
            controls+=Ui.AuditPremium();  // ↳ Prüft die Bedienflächen auf jeder angezeigten Seite.
            Must(!V.Selling&&before.SequenceEqual(ValleyStore.Encode(V)),"Die Kostenkontrolle verändert den Hof");  // ↳ Schließt auch eine stille Reservierung oder Zahlung aus.
        }  // ↳ Ende der Seitenprüfung.
        IEnumerable<int> Show(string key){  // ↳ Öffnet die Kostenkontrolle ausschließlich über die sichtbaren Bedienelemente.
            Open("shop");yield return 0;Hit("Charge "+key+" 1");yield return 0;yield return 0;  // ↳ Wählt die Kultur und die gemeinsame Güte.
            if(key=="pea"){Ui.Widget<HSlider>("quantity").Value=5;yield return 0;yield return 0;}  // ↳ Wählt fünf der sechs Erbsen.
            Hit("Kundengebote");yield return 0;Hit("Kosten und Absatz");yield return 0;yield return 0;  // ↳ Wechselt von den Geboten zur Kostenkontrolle.
            Hit("Meine Ware");yield return 0;yield return 0;  // ↳ Öffnet die chargengenaue Herkunft.
        }  // ↳ Ende des Bedienwegs.
        for(int pass=0;pass<2;pass++){  // ↳ Wiederholt die Auswahl nach echtem Speichern und Laden.
            if(pass==1){LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;}  // ↳ Verwendet die geprüften gespeicherten Chargen im neuen Hofobjekt.
            foreach(int frame in Show("pea"))yield return frame;  // ↳ Fragt die gemischte Auswahl erneut am Stand ab.
            Page(0,(first,1),(second,2),(third,1),(fourth,1));  // ↳ Prüft die ersten drei Chargen mit zusammen vier Stück.
            Hit("Meine Chargen weiter");yield return 0;yield return 0;  // ↳ Öffnet die Seite mit dem fünften Stück.
            Page(1,(first,1),(second,2),(third,1),(fourth,1));  // ↳ Verlangt nur ein Stück der letzten Charge.
            Hit("Meine Chargen zurück");yield return 0;yield return 0;  // ↳ Blättert zur ersten Seite zurück.
            Page(0,(first,1),(second,2),(third,1),(fourth,1));  // ↳ Prüft die unveränderte Reihenfolge.
            Hit("Meine Chargen weiter");yield return 0;yield return 0;  // ↳ Ändert die Menge bewusst auf der später entfallenden Seite.
            Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Verkürzt das Angebot auf zwei einzelne Stücke aus zwei Chargen.
            Page(0,(first,1),(second,1));  // ↳ Die nicht mehr benötigten Chargen dürfen nicht stehen bleiben.
            Ui.Widget<HSlider>("bids.amount").Value=5;yield return 0;yield return 0;  // ↳ Erweitert die Menge wieder auf fünf.
            Page(0,(first,1),(second,2),(third,1),(fourth,1));  // ↳ Die letzte Charge muss erneut in der Auswahl enthalten sein.
            Open("");yield return 0;  // ↳ Schließt die Vorschau ohne Verkaufsauftrag.
        }  // ↳ Ende des Ladevergleichs.
        foreach(int frame in Show("apple"))yield return frame;  // ↳ Wechselt zur eigenen Apfelsorte.
        Page(0,(apple,1));  // ↳ Prüft den Sortennamen und die sorteneigene Lagerfrist.
        Open("");yield return 0;  // ↳ Auch die Herkunftsanzeige beim Beenden des Vergleichs leeren.
        foreach(int frame in Show("radish"))yield return frame;  // ↳ Ernte ohne Sorteneintrag wählen.
        Page(0,(plain,1));  // ↳ Bei nicht erfasster Sorte sind Nummer, Menge und Haltbarkeit weiterhin belegt.
        Must(Ui.StandOrigins.Single().Contains("Sorte nicht erfasst")&&!Ui.StandOrigins.Single().Contains("Linie "),"Keine erfundene Sorte am Stand");  // ↳ Sortennamen setzen einen passenden Eintrag voraus.
        Open("");Desk.Text=previous;yield return 0;  // ↳ Stellt die bisherige Schriftgröße für die Folgeproben wieder her.
        GD.Print("OK STANDHERKUNFT 3D · vier Chargen, zwei Erbsenlinien, fünf und zwei Stück, Blättern und Laden, Apfelsorte, Hof unverändert · ",controls," Bedienflächen");  // ↳ Meldet nur vollständig geprüfte Auswahlen.
    }  // ↳ Ende der Herkunftsprobe.
    IEnumerable<int> StandPriceChecks(){  // ↳ Verfolgt echten Saatkauf, Anbau, Absage und Verkauf bis zum Beleg im Spiel.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Finanziert den Prüfstand und die erste Saat.
        const string k="lettuce";  // ↳ Im Startpaket ist kein Salatsaatgut.
        void Do(Bloom.Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Wartet jeden Arbeitsschritt bis zum Abschluss ab.
        Do(V.Build("stand",new(0,5)));Do(V.Area("hoe",new(-4,0),new(0,0)));  // ↳ Legt drei Beete vor dem Stand an.
        Do(V.Checkout(V.QuoteBasket([new(k,3)])));Do(V.CollectGoods());  // ↳ Die Kosten entstehen an der echten Kasse.
        foreach(var b in V.F.Tiles)Do(V.Order("sow",V.By(b.Id)!.At,k));  // ↳ Bestellt jedes Beet mit einer gekauften Portion.
        for(int i=0;i<8&&V.F.Tiles.Any(b=>!b.Ready);i++){  // ↳ Pflegt die Pflanzen bis zur Reife.
            foreach(var b in V.F.Tiles.Where(b=>!b.Ready)){  // ↳ Reife Ware benötigt keine weitere Pflege.
                var at=V.By(b.Id)!.At;  // ↳ Die Arbeit findet am jeweiligen Beet statt.
                if(b.Weed)Do(V.Order("weed",at));  // ↳ Entfernt aufkommendes Unkraut.
                if(!V.Game.Wet(b))Do(V.Order("water",at));  // ↳ Bewässert bei Bedarf.
            }  // ↳ Alle Beete sind versorgt.
            Do(V.Finish());  // ↳ Wachstum folgt der Tagesabrechnung.
        }  // ↳ Zu lange Reife lässt die folgende Ernte scheitern.
        foreach(var b in V.F.Tiles)Do(V.Order("harvest",V.By(b.Id)!.At));  // ↳ Übernimmt die bezahlte Saat in die Erntekosten.
        int q=V.S.Lots.GroupBy(l=>l.Q).MaxBy(g=>g.Sum(l=>l.N))!.Key;  // ↳ Vergleicht Stücke derselben Güte.
        int stall=V.S.Sites.Single(s=>s.Kind=="stand").Id;  // ↳ Verwendet den gebauten Stand.
        decimal cost=V.ListPrice(k,1),cash=V.F.Money;  // ↳ Hält den unabhängigen Saatpreis und den Kassenstand fest.
        Open("shop");yield return 0;Hit("Charge "+k+" "+q);yield return 0;yield return 0;  // ↳ Wählt die frisch geerntete Ware.
        Ui.Widget<HSlider>("quantity").Value=1;yield return 0;yield return 0;  // ↳ Beginnt mit einem Kopf.
        void Price(string key,string text){var field=Ui.Widget<LineEdit>(key);field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Nutzt das Eingabesignal des sichtbaren Preisfeldes.
        var pristine=ValleyStore.Encode(V);  // ↳ Ein Blick in die Kalkulation darf keine Buchung auslösen.
        Price("stand-price","0,01");yield return 0;yield return 0;  // ↳ Gibt absichtlich einen Preis unter den Kosten ein.
        Must(Ui.StandLoss==cost-.01m&&Ui.HasAction("Vor Ort verkaufen"),"Verlustwarnung ohne Verbot");  // ↳ Der eigene Preis bleibt möglich.
        Hit("Auto");yield return 0;yield return 0;  // ↳ Wechselt vom Verlustangebot zur Regionalabnahme.
        foreach(int n in new[]{2,1}){  // ↳ Auch ein Mengenwechsel braucht im Automatikmodus keine Haushaltsliste.
            Ui.Widget<HSlider>("quantity").Value=n;yield return 0;yield return 0;  // ↳ Ändert die Zahl der angebotenen Salatköpfe.
            Must(Ui.RegionalQuotes(V.Offer(V.Market.Id,k,q,n),V.Offer(stall,k,q,n)),"Beide Regionalangebote ohne Haushaltsliste");  // ↳ Prüft die vollständigen Angebote gegen die Fachrechnung.
        }  // ↳ Die Menge entspricht wieder der ursprünglichen Wahl.
        Price("stand-price","0,01");yield return 0;yield return 0;  // ↳ Ruft nach der Rückkehr zur Preiswahl wieder die Kosten auf.
        Must(Ui.StandLoss==cost-.01m&&pristine.SequenceEqual(ValleyStore.Encode(V)),"Verlust nach Automatik ohne Buchung");  // ↳ Der Wechsel verändert weder Kasse noch Bestand.
        GD.Print("OK REGIONALABNAHME 3D · Auto nach Verlust, zwei Mengen, beide Angebote unverändert, keine Haushaltsliste, zurück zum eigenen Preis");  // ↳ Belegt den kurzen Weg und die Rückkehr zur vollständigen Rechnung.
        Hit("Kundengebote");yield return 0;yield return 0;  // ↳ Übernimmt den eigenen Preis in den Vergleich.
        int controls=Ui.AuditPremium();var point=Ui.StandAccountPoint;  // ↳ Prüft die neue Fläche in der Gebotsliste.
        MouseAt(point);MouseAt(point,false);yield return 0;yield return 0;  // ↳ Öffnet die Kosten per Mausklick.
        Must(Ui.HasAction("Alle Gebote")&&Ui.StandAccount is {Sales.Count:0,Declined.Count:0},"Leere Absatzliste");  // ↳ Die Auskunft zählt nicht als Geschäft.
        controls+=Ui.AuditPremium();  // ↳ Prüft die geöffnete Ansicht auf Überlagerungen.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Ändert die Menge in der Rechnung.
        Must(Ui.StandLoss==2*(cost-.01m),"Zwei Köpfe unter Kosten");  // ↳ Verwendet die neue Menge.
        Price("bids.price","3,555");yield return 0;yield return 0;  // ↳ Ein Preis mit drei Nachkommastellen ist ungültig.
        Must(Ui.StandLoss==0,"Alte Warnung verworfen");  // ↳ Die ungültige Eingabe gilt nicht als Nullangebot.
        Ui.Widget<HSlider>("bids.amount").Value=1;Price("bids.price","0,01");yield return 0;yield return 0;  // ↳ Wählt erneut einen Kopf.
        Hit("Alle Gebote");yield return 0;yield return 0;  // ↳ Kehrt zu den eigentlichen Angeboten zurück.
        int buyer=V.Bids(stall,k,q,1,.01m).First(b=>b.Accepts).Person;  // ↳ Verhandelt mit einem kaufbereiten Haushalt.
        Must(pristine.SequenceEqual(ValleyStore.Encode(V)),"Absatzvorschau ohne Wirkung");  // ↳ Auch die Erinnerung bleibt unangetastet.
        Hit("Verhandeln "+buyer);yield return 0;Hit("Absagen");yield return 0;yield return 0;  // ↳ Erst die ausdrückliche Ablehnung zählt.
        Must(Ui.StandAccount is {Sales.Count:0,Declined.Count:1}&&V.F.Money==cash,"Gemerkte Absage ohne Verkauf");  // ↳ Zeigt die neue Erinnerung sofort an.
        Hit("Zusage "+buyer);yield return 0;  // ↳ Liefert anschließend zum selbst gesetzten Preis.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Vollendet die Übergabe nach dem Laden.
        Open("shop");yield return 0;Hit("Charge "+k+" "+q);yield return 0;yield return 0;  // ↳ Ruft die Belege bei der verbleibenden Ware auf.
        Hit("Kundengebote");yield return 0;Hit("Kosten und Absatz");yield return 0;yield return 0;  // ↳ Öffnet den aktualisierten Verlauf.
        Must(Ui.StandAccount is {Sales.Count:1,Declined.Count:1} view&&view.Sales[0].Cost==cost&&view.Sales[0].Value==.01m&&V.F.Money==cash+.01m,"Absage und abgerechneter Verkauf getrennt");  // ↳ Gleicht Erlös und Herstellkosten mit dem tatsächlichen Geschäft ab.
        controls+=Ui.AuditPremium();Open("");  // ↳ Prüft auch die gefüllte Ansicht.
        GD.Print("OK STANDKOSTEN 3D · Salat, Mausklick, Mengenwechsel, ungültiger Preis, eine Absage, 0,01 € Erlös nach Laden, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Kennzeichnet die vollständige Spielprobe.
    }  // ↳ Der nächste Fall beginnt mit einem neuen Hof.
    IEnumerable<int> StandTrialChecks(){  // ↳ Spielt den Radieschenhof aus der Kostenprobe über die tatsächlichen Preisfelder.
        var farm=Valley.Create(263);const string k="radish";  // ↳ Beginnt mit dem normalen Startkapital ohne geschenkte Ware.
        void Do(Bloom.Result result){  // ↳ Prüft jeden Weg und wartet auch die letzte Teilhandlung ab.
            Must(result.Ok,result.Message);  // ↳ Verlangt eine erfolgreiche Freigabe.
            for(int i=0;i<40000&&farm.Busy;i++)farm.Advance(.05/Valley.ClockRate);  // ↳ Geht in Schritten von einer zwanzigstel Spielminute vor.
            Must(!farm.Busy,"Radieschenhof wartet auf Arbeit");  // ↳ Verhindert Folgeschritte bei blockiertem Auftrag.
        }  // ↳ Ende der Auftragsprüfung.
        void Grow(int count,int buy){  // ↳ Finanziert den Stand aus der ersten Ernte und bietet die zweite an.
            Do(farm.Checkout(farm.QuoteBasket([new(k,buy)])));Do(farm.CollectGoods());  // ↳ Kauft die fehlenden Saatportionen im Markt.
            var beds=farm.F.Tiles.Take(count).ToArray();  // ↳ Verwendet dieselben Beete in derselben Reihenfolge wie die Kernprobe.
            for(int day=0;day<=7&&!beds.All(b=>b.Ready);day++){  // ↳ Endet bei Erntereife oder nach spätestens sieben Nächten.
                if(day>0)Do(farm.Finish());  // ↳ Lässt nach der Aussaat den nächsten Morgen beginnen.
                foreach(var bed in beds.Where(b=>!b.Ready)){  // ↳ Pflegt nur die noch wachsenden Pflanzen.
                    var at=farm.By(bed.Id)!.At;  // ↳ Wählt den tatsächlichen Beetort.
                    if(bed.Weed)Do(farm.Order("weed",at));  // ↳ Entfernt vorhandene Beikräuter.
                    if(day==0)Do(farm.Order("sow",at,k));  // ↳ Sät genau einmal.
                    if(!farm.Game.Wet(bed))Do(farm.Order("water",at));  // ↳ Gießt nach Bedarf.
                }  // ↳ Ende der Pflege.
            }  // ↳ Ende der Wachstumszeit.
            foreach(var bed in beds)Do(farm.Order("harvest",farm.By(bed.Id)!.At));  // ↳ Bringt die eigene Ernte ins Haus.
        }  // ↳ Ende des Anbaus.
        Do(farm.Area("hoe",new(-8,0),new(2,0)));Grow(6,2);  // ↳ Legt sechs Beete an und verbraucht auch die Startsaat.
        Do(farm.Ship(farm.Offer(farm.Market.Id,k,1,6)!));  // ↳ Bezahlt den Stand aus einem echten Marktverkauf.
        Do(farm.Build("stand",new(0,5)));Grow(3,3);  // ↳ Erzeugt drei Radieschen mit je vier Euro Kosten.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft die Preisansicht mit großer Schrift.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Öffnet den geladenen Hof ohne eingetragene Wunschpreise.
        Must(V.F.Day==5&&V.F.Money==9.64m&&V.Stock==3,"Tag fünf nach zwei Ernten");  // ↳ Sichert die Ausgangslage der Preisgrenze.
        void Price(string text){  // ↳ Benutzt das Preisfeld der Kundengebote.
            var field=Ui.Widget<LineEdit>("bids.price");  // ↳ Holt nach jedem Reiterwechsel das aktive Eingabefeld.
            field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Löst denselben Preiswechsel wie eine Eingabe aus.
        }  // ↳ Ende der Preiseingabe.
        Open("shop");yield return 0;Hit("Charge radish 1");yield return 0;yield return 0;  // ↳ Wählt die selbst produzierte Güte.
        Ui.Widget<HSlider>("quantity").Value=1;yield return 0;yield return 0;  // ↳ Beschränkt die Anfrage auf ein Stück.
        Hit("Kundengebote");yield return 0;Hit("Kosten und Absatz");yield return 0;yield return 0;  // ↳ Öffnet zunächst den Rückblick.
        Must(!Ui.TestingPrices&&Ui.StandAccount is {Cost:4m,Sales.Count:0},"Rückblick mit eigenen Stückkosten");  // ↳ Verwechselt die Marktfahrt nicht mit Hofstandabsatz.
        var before=ValleyStore.Encode(V);int controls=Ui.AuditPremium();  // ↳ Merkt auch die Gesprächs- und Marktgeschichte.
        Hit("Preise testen");yield return 0;yield return 0;  // ↳ Wechselt in die unverbindliche Vorschau.
        Price("3,555");yield return 0;yield return 0;  // ↳ Verlangt einen Preis mit zu vielen Nachkommastellen.
        Must(Ui.TestingPrices&&!Ui.HasAction("Preis merken")&&Ui.BlockReason("Preis merken").Contains("Stückpreis")&&  // ↳ Erklärt die gesperrte Auswahl.
            Ui.CurrentTrial is {Unit:0,Buyers:0,Revenue:null,Rest:null},"Ungültiger Stückpreis ohne Ergebnis");  // ↳ Zeigt weder alte Erlöse noch eine vermeintliche Marge.
        Price("15,34");yield return 0;yield return 0;Hit("Preis merken");yield return 0;yield return 0;  // ↳ Merkt den höchsten erzielbaren Preis.
        Must(Ui.SavedTrial is {Unit:15.34m,Buyers:>0,Revenue:15.34m,Rest:11.34m,Block:null},"Erlös abzüglich vier Euro Herstellkosten");  // ↳ Prüft den Rest vor Verkaufslohn.
        Price("15,35");yield return 0;yield return 0;  // ↳ Überschreitet die Gebotsgrenze um einen Cent.
        Must(Ui.CurrentTrial is {Unit:15.35m,Buyers:0,Revenue:null,Rest:null}&&Ui.CurrentTrial.Block?.Contains("Preis senken")==true&&  // ↳ Erfordert eine Abhilfe statt eines rechnerischen Gewinns.
            Ui.SavedTrial.Revenue==15.34m&&!Ui.HasAction("Zusage 3"),"Kein Käufer für 15,35 Euro");  // ↳ Trennt die beiden Preise und verbietet die direkte Zusage in der Vorschau.
        controls+=Ui.AuditPremium();Hit("Rückblick");yield return 0;yield return 0;  // ↳ Prüft beide Spalten und kehrt zum Beleg zurück.
        Must(!Ui.TestingPrices&&Ui.StandAccount is {Sales.Count:0,Declined.Count:0},"Preisprobe ohne Absage");  // ↳ Schreibt keinen Gesprächsausgang.
        Hit("Preise testen");yield return 0;yield return 0;  // ↳ Holt den Vergleich für dieselbe Menge wieder hervor.
        Must(Ui.SavedTrial.Unit==15.34m&&Ui.CurrentTrial.Unit==15.35m,"Reiterwechsel bewahrt beide Preise");  // ↳ Bewahrt die Vergleichsgrundlage.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Ändert die Menge über den Regler.
        Must(Ui.SavedTrial.Unit==0&&Ui.StandAccount is {Units:2,Cost:8m},"Andere Menge verwirft den gemerkten Preis");  // ↳ Verhindert die Nutzung des alten Vergleichs.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;yield return 0;  // ↳ Kehrt zu einem Stück zurück.
        Price("15,34");yield return 0;yield return 0;Hit("Preis merken");yield return 0;yield return 0;  // ↳ Wählt den Preis erneut ausdrücklich.
        Price("0,01");yield return 0;yield return 0;  // ↳ Zeigt den Verkauf unter Herstellkosten.
        Must(Ui.CurrentTrial is {Revenue:.01m,Rest:-3.99m}&&Ui.SavedTrial.Rest==11.34m,"Verlust und positiver Rest getrennt");  // ↳ Verwechselt einen Verlust nicht mit einem fehlenden Käufer.
        controls+=Ui.AuditPremium();Hit("Preis übernehmen");yield return 0;yield return 0;  // ↳ Überträgt nur den Wunschpreis in die Eingabe.
        Must(Bloom.Euro.TryUnit(Ui.Widget<LineEdit>("bids.price").Text,out var unit)&&unit==15.34m&&  // ↳ Prüft den tatsächlichen Feldinhalt.
            !V.Selling&&before.SequenceEqual(ValleyStore.Encode(V)),"Übernahme ohne Reservierung oder Buchung");  // ↳ Vergleicht den vollständigen Speicherstand.
        Hit("Alle Gebote");yield return 0;yield return 0;  // ↳ Öffnet erst jetzt die zusagbaren Einzelgebote.
        Must(Ui.SavedTrial.Unit==0&&Ui.HasAction("Zusage 3"),"Zurück zu den Einzelgeboten ohne alten Vergleich");  // ↳ Prüft den Käufer am übernommenen Preis.
        Hit("Zusage 3");yield return 0;  // ↳ Bestätigt die einzelne Lieferung an Haushalt drei.
        Must(V.Selling&&V.F.Money==9.64m&&V.AvailableStock(k,1)==2,"Nur reserviert, noch nicht bezahlt");  // ↳ Trennt Versand und Übergabe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Beendet die Lieferung nach dem Laden.
        Must(!V.Selling&&V.Stock==2&&V.F.Money==24.98m&&V.S.People[3].Wallet==184.66m&&V.Pantry(3)==1&&  // ↳ Prüft beide Kassen und die tatsächlich übergebene Ware.
            V.StandCosts(k,1,1)!.Sales.Single() is {Buyer:3,Units:1,Value:15.34m,Cost:4m},"Ein Verkauf zum übernommenen Preis");  // ↳ Verlangt genau einen passenden Beleg.
        Open("shop");yield return 0;Hit("Charge radish 1");yield return 0;yield return 0;  // ↳ Verwendet den verbleibenden Bestand.
        Hit("Kundengebote");yield return 0;Hit("Kosten und Absatz");yield return 0;yield return 0;  // ↳ Öffnet die aktualisierte Auswertung.
        Hit("Preise testen");yield return 0;yield return 0;Price("0,01");yield return 0;yield return 0;  // ↳ Beginnt einen neuen Vergleich.
        Hit("Preis merken");yield return 0;yield return 0;Must(Ui.SavedTrial.Unit==.01m,"Preis vor Hofwechsel");  // ↳ Erfordert eine tatsächlich gemerkte Auswahl.
        Price("0,02");yield return 0;yield return 0;  // ↳ Für beide verschiedenen Preise dieselbe verfügbare Person voraussetzen.
        Must(Ui.SavedTrial.Buyers>0&&Ui.CurrentTrial.Buyers>0&&V.Order("walk",V.Well.Door).Ok,"Stand vor dem Gang zum Brunnen");  // ↳ Die Bedienung während des offenen Vergleichs belegen.
        yield return 0;yield return 0;  // ↳ Das Fenster muss auf die geänderte Verfügbarkeit reagieren.
        Must(Ui.SavedTrial is {Unit:.01m,Buyers:0,Rest:null}&&Ui.CurrentTrial is {Unit:.02m,Buyers:0,Rest:null},"Beide Preise ohne freie Zustellung gesperrt");  // ↳ Die frühere Zustellbarkeit nicht weiter anzeigen.
        V.Cancel();yield return 0;yield return 0;  // ↳ Ohne abgeschlossenen Weg ist der Stand wieder erreichbar.
        Must(Ui.SavedTrial.Buyers>0&&Ui.CurrentTrial.Buyers>0&&V.F.Money==24.98m,"Nach Freigabe neu geprüft, kein weiterer Verkauf");  // ↳ Die Eingabe bleibt unverbindlich.
        Desk.Text=previous;LoadWorld(Valley.Create(264));yield return 0;  // ↳ Wechselt direkt aus dem offenen Vergleich auf einen anderen Hof.
        Must(Ui.SavedTrial.Unit==0&&Ui.CurrentTrial.Unit==0&&!Ui.TestingPrices,"Kein Preis aus dem vorigen Hof");  // ↳ Verhindert die Mitnahme der alten Auswahl.
        GD.Print("OK HOFSTANDVERGLEICH 3D · 120 % Schrift, 15,35 € ohne Käufer, 15,34 € einmal bezahlt, 4,00 € Kosten, Mengen- und Hofwechsel, ",controls," Bedienflächen");  // ↳ Meldet die geprüften Preisgrenzen und Zustandswechsel.
    }  // ↳ Ende der Preisvergleichsprobe.
    IEnumerable<int> MarketPriceChecks(){  // ↳ Bedient den Dorfmarkt in der Handelskarte.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Startet ohne frühere Marktlieferung.
        foreach(int q in new[]{0,2}){  // ↳ Hält zwei klar unterscheidbare Güten derselben Ware vor.
            int units=q==2?6:2;  // ↳ Die bessere Güte belegt zwei Seiten der Preisliste.
            V.F.Bag["apple"][q]=units;  // ↳ Spiegelt die Menge im Hausbestand.
            V.S.Lots.Add(new(V.F.Next++,"apple",q,units,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Legt eine gültige Charge pro Güte an.
        }  // ↳ Ende der Vorbereitung.
        var before=ValleyStore.Encode(V);  // ↳ Prüft Öffnen, Blättern und den Wechsel der Auswahl auf Nebenwirkungen.
        Open("shop");yield return 0;Hit("Charge apple 0");yield return 0;yield return 0;  // ↳ Beginnt mit der niedrigen Güte.
        Hit("Marktpreis erklären");yield return 0;yield return 0;  // ↳ Öffnet die Erklärung über die bestehende Marktkarte.
        Must(Ui.MarketPriceView==(2,4.80m,9.45m)&&!Ui.HasAction("Zum Markt bringen"),"Güteabschlag ohne Versand");  // ↳ Die Ansicht enthält keine ausführbare Zusage.
        Hit("Zurück zum Handel");yield return 0;Hit("Charge apple 2");yield return 0;yield return 0;  // ↳ Wählt sechs Stück der höheren Güte.
        int controls=Ui.AuditPremium();  // ↳ Prüft auch den neuen Verweis auf der Handelskarte.
        Hit("Marktpreis erklären");yield return 0;yield return 0;  // ↳ Öffnet die neue Rechnung.
        controls+=Ui.AuditPremium();Hit("Einzelpreise weiter");yield return 0;yield return 0;  // ↳ Blättert zur letzten Einheit dieser Fahrt.
        Must(Ui.MarketPriceView==(6,6.80m,44.70m)&&Ui.HasAction("Marktstück 6"),"Sechstes Stück mit Mengenabschlag");  // ↳ 8,10 Euro mal 84 Prozent auf volle Cent.
        Hit("Zurück zum Handel");yield return 0;yield return 0;  // ↳ Wechselt zurück zur Mengenauswahl.
        Ui.Widget<HSlider>("quantity").Value=3;yield return 0;yield return 0;  // ↳ Reduziert die Lieferung ohne die Güte zu wechseln.
        Hit("Marktpreis erklären");yield return 0;yield return 0;Hit("Marktstück 3");yield return 0;yield return 0;  // ↳ Wählt das letzte Stück der Teilmenge.
        Must(Ui.MarketPriceView==(3,7.58m,23.52m)&&!Ui.HasAction("Marktstück 4")&&before.SequenceEqual(ValleyStore.Encode(V)),"Nur drei Stück und keine Buchung");  // ↳ Kein alter Seitenstand und keine Reservierung.
        Must(V.CommitReview(V.PlanReview(V.S.Lots.Single(l=>l.Q==2).Id,4)).Ok,"Vier Äpfel sperren");yield return 0;yield return 0;  // ↳ Eine geänderte Freigabe überholt die sichtbare Rechnung.
        Must(Ui.MarketPriceView.Count==0&&Amount==2&&Ui.HasAction("Marktpreis erklären"),"Geändertes Angebot neu berechnen");  // ↳ Der Handel begrenzt die Menge auf die verfügbaren Stücke.
        Hit("Marktpreis erklären");yield return 0;yield return 0;Hit("Marktstück 2");yield return 0;yield return 0;  // ↳ Prüft die korrigierte Auswahl vor dem Verkauf.
        Must(!Ui.HasAction("Marktstück 3")&&Ui.MarketPriceView==(2,7.84m,15.94m),"Zwei freie Äpfel");  // ↳ Alte Einzelpreise dürfen nicht mitlaufen.
        Hit("Zurück zum Handel");yield return 0;yield return 0;decimal cash=V.F.Money;  // ↳ Erst von der Handelskarte aus wird der Versand ausgelöst.
        Hit("Zum Markt bringen");yield return 0;Must(V.Selling&&V.F.Money==cash,"Erst bei Übergabe bezahlt");  // ↳ Die Abholung bindet die Ware.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Beendet die gebuchte Fahrt nach dem Laden.
        Must(!V.Selling&&V.F.Money==cash+15.94m&&V.Stock==6&&V.FreeForSale("apple",2)==0,"Nur die ausgewählte Güte und Menge geliefert");  // ↳ Die vier gesperrten und zwei anderen Äpfel bleiben liegen.
        GD.Print("OK DORFMARKTPREIS 3D · Zwei Güten, Stück 6, Auswahl 3, nach Sperre 2 Stück für 15,94 € nach Laden, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Belegt den Weg über die Handelskarte.
    }  // ↳ Ende der Dorfmarktprobe.
    IEnumerable<int> SlipPriceChecks(){  // ↳ Spielt eine Dorfrunde mit zwei Apfelchargen über die tatsächlichen Fenster.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt mit leerem Lager und unveränderten Haushaltsbudgets.
        foreach(int q in new[]{2,0}){  // ↳ Liefert zwei Güten derselben Ware.
            V.F.Bag["apple"][q]=3;  // ↳ Legt drei Stück dieser Güte bereit.
            V.S.Lots.Add(new(V.F.Next++,"apple",q,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Bildet zwei eigenständige Chargen.
        }  // ↳ Ende der Vorbereitung.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;yield return 0;  // ↳ Öffnet den Ladeschein der automatisch zusammengestellten Runde.
        var before=ValleyStore.Encode(V);  // ↳ Sichert den Stand vor der ersten Einsicht.
        var plan=V.PlanFreight(new(0,Valley.Village,6));  // ↳ Vergleicht die Fenster mit der regulären Planung des Spielkerns.
        Must(plan.CanStart&&plan.Count==6&&plan.Lines.Count is >=2 and <=4,"Sechs Äpfel auf dem Ladeschein");  // ↳ Verlangt mindestens zwei abrechenbare Posten.
        int controls=Ui.AuditPremium();  // ↳ Prüft, dass alle Preisschaltflächen frei liegen.
        Hit("Ladescheinpreis 1");yield return 0;yield return 0;  // ↳ Öffnet die erste Berechnung.
        Must(Ui.SlipPriceView.Count>0&&!Ui.HasAction("Dorfrunde starten"),"Keine Zusage in der Preiserklärung");  // ↳ Die Ansicht bleibt unverbindlich.
        Ui.Widget<HSlider>("tour.limit").Value=1;yield return 0;yield return 0;  // ↳ Verändert die Menge bei geöffneter Ansicht.
        Must(Ui.SlipPriceView.Count==0&&!Ui.HasAction("Ladescheinpreis 2"),"Alte Rechnung nach Mengenwechsel verworfen");  // ↳ Die alte Auswahl darf nicht auf die neue Runde übergehen.
        Ui.Widget<HSlider>("tour.limit").Value=6;yield return 0;yield return 0;  // ↳ Stellt die vollständige Bestellung wieder her.
        decimal sum=0,cash=V.F.Money;  // ↳ Addiert die angezeigten Posten unabhängig von der späteren Buchung.
        for(int i=0;i<plan.Lines.Count;i++){  // ↳ Prüft auch die späteren Übergaben der Ware.
            Hit("Ladescheinpreis "+(i+1));yield return 0;yield return 0;  // ↳ Öffnet genau den gewünschten Posten.
            controls+=Ui.AuditPremium();  // ↳ Prüft Rückweg und weiterhin verfügbare Planfelder.
            decimal amount=Ui.SlipPriceView.Sum(p=>p.Amount);  // ↳ Addiert die im Fenster verwendeten Centbeträge.
            Must(amount==plan.Lines[i].Value,"Posten stimmt mit der Lieferung überein");sum+=amount;  // ↳ Rechnet nur den jeweiligen Anteil an.
            Hit("Zum Ladeschein");yield return 0;  // ↳ Kehrt zur unveränderten Runde zurück.
        }  // ↳ Ende der einzelnen Preisansichten.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Ladescheinpreis ohne Buchung");  // ↳ Schließt Reservierung, Bezahlung und Lageränderung aus.
        Hit("Dorfrunde starten");yield return 0;  // ↳ Startet erst jetzt die geprüfte Lieferung.
        Must(V.Trip!=null&&V.F.Money==cash,"Kein Erlös vor der Übergabe");  // ↳ Erwartet die reservierte, unbezahlte Ladung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Führt die Runde nach dem Laden aus.
        Must(V.Trip==null&&V.Stock==0&&V.F.Money==cash+sum,"Alle Posten nach Laden genau einmal bezahlt");  // ↳ Prüft Erlös und Restbestand gegen die Anzeige.
        GD.Print("OK LADESCHEINPREIS 3D · ",plan.Lines.Count," Posten, Auswahl nach Mengenwechsel verworfen, ",Bloom.Euro.Show(sum)," nach Laden bezahlt, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die tatsächlich gelieferten Posten.
    }  // ↳ Ende der Bedienprobe zum Ladeschein.
    IEnumerable<int> BookParcelChecks(){  // ↳ Folgt dem ersten Stück aus der Preisansicht bis zur tatsächlichen Haustür.
        phase="Einzelstück aus dem Haushaltsbuch";  // ↳ Verwendet den wieder geladenen Kühlhof aus der vorherigen Probe.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft die Lieferwahl auch bei großer Schrift.
        var lot=V.S.Lots.Single(l=>l.K=="apple");  // ↳ Im Haus gibt es keinen Ersatz für diese gekühlte Ware.
        int id=V.Buyers.First(a=>V.PlanFreight(new(lot.Store,Valley.Village,1,Lot:lot.Id,Mask:1<<(a.Id-2))).CanStart).Id;  // ↳ Benötigt einen Haushalt mit echtem Bedarf und ausreichendem Etat.
        var ask=new Shipment(lot.Store,Valley.Village,1,Lot:lot.Id,Mask:1<<(id-2));  // ↳ Das Ergebnis muss die Kühlung und genau ein Stück unmittelbar übernehmen.
        var before=ValleyStore.Encode(V);  // ↳ Ein Preisvergleich bucht nichts.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Haushalte");yield return 0;  // ↳ Beginnt im normalen Handelsfenster.
        Hit("Haushaltsbuch");yield return 0;Hit("Haushaltsbuch "+id);yield return 0;  // ↳ Legt den tatsächlichen Käufer fest.
        string missing=V.VillageDemand().Take(9).First(g=>g.K!="apple").K;  // ↳ Für eine weitere Saisonware gibt es nur ein Rechenbeispiel.
        Hit("Preis "+missing);yield return 0;yield return 0;  // ↳ Öffnet die Rechnung ohne Ladung.
        Must(Ui.Locked("Buch liefern "+id)&&Ui.BlockReason("Buch liefern "+id).Contains("freie Ware"),"Preisbeispiel ohne Ersatzware");  // ↳ Kein Apfel darf anstelle der fehlenden Ware eingeplant werden.
        Hit("Zurück zur Nachfrage");yield return 0;  // ↳ Die allgemeine Tourplanung bleibt getrennt von der Einzelwahl.
        for(int page=0;page<10&&!Ui.HasAction("Preis apple");page++){  // ↳ Nachfrage und Saison bestimmen die Reihenfolge.
            Hit("Nachfrage im Dorf heute weiter");yield return 0;  // ↳ Sucht den Apfel über die sichtbaren Seiten.
        }  // ↳ Anschließend muss die Preiszeile erreichbar sein.
        Hit("Preis apple");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Öffnet das erste Stück der Kühlcharge.
        decimal price=Ui.PriceView.Sum,cash=V.F.Money,purse=V.S.People[id].Wallet;  // ↳ Hält den angezeigten Stückpreis und beide Kassen fest.
        Must(price>0&&Ui.PriceView.Household==id&&Ui.PriceView.Good=="apple","Apfelpreis für den gewählten Haushalt");  // ↳ Schließt eine alte Preisansicht aus.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Die Preisansicht verändert den Hof nicht");  // ↳ Auch die gesperrte Beispielwahl hat keine Ware gebunden.
        Must(V.Send(V.PlanFreight(ask with{Target=0,Limit=3})).Ok,"Kühlcharge zwischenzeitlich für das Haus gebunden");  // ↳ Eine konkurrierende Umlagerung belegt den ganzen Vorrat vor dem nächsten Bild.
        var reserved=ValleyStore.Encode(V);Hit("Buch liefern "+id);yield return 0;yield return 0;  // ↳ Klickt noch auf das vorher gültige Angebot.
        Must(Ui.BudgetView.Open&&Ui.Locked("Buch liefern "+id)&&reserved.SequenceEqual(ValleyStore.Encode(V)),"Keine Ersatzcharge nach Bindung");  // ↳ Der alte Klick darf weder eine zweite Fahrt noch einen Ersatzentwurf auslösen.
        V.Cancel();yield return 0;yield return 0;  // ↳ Gibt die ungestartete Umlagerung regulär wieder frei.
        before=ValleyStore.Encode(V);  // ↳ Erst die erneute Wahl führt zum Ladeschein.
        Hit("Buch liefern "+id);yield return 0;yield return 0;  // ↳ Übernimmt den Vorschlag ohne Buchung.
        Must(Ui.TourMatches(ask,1)&&Ui.Widget<OptionButton>("tour.start").Selected==1&&before.SequenceEqual(ValleyStore.Encode(V)),"Ladeschein nur für den ersten gekühlten Apfel");  // ↳ Die freie Tour hätte hier im leeren Haus begonnen.
        Hit("Ladescheinpreis 1");yield return 0;yield return 0;  // ↳ Vergleicht den tatsächlich freizugebenden Posten.
        Must(Ui.SlipPriceView.Sum(p=>p.Amount)==price,"Ladeschein zum ersten Stückpreis des Haushaltsbuchs");  // ↳ Keine zweite Mengenstaffel oder andere Güte.
        Hit("Zum Ladeschein");yield return 0;Hit("Dorfrunde starten");  // ↳ Erst dieser ausdrückliche Auftrag darf die Ware binden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Setzt den Auftrag nach dem Laden fort.
        Must(V.Trip==null&&V.Stored(lot.Store)==2&&V.FreeForSale("apple",1)==0&&V.F.Money==cash+price&&V.S.People[id].Wallet==purse-price&&  // ↳ Bestand und Gegenkonto müssen exakt eine Übergabe zeigen.
            V.BudgetOf(id).Last().Farm==price&&V.Pantry(id)==1,"Haushalt hat ein Stück erhalten und genau einmal bezahlt");  // ↳ Die tatsächliche Ausgabe erscheint im selben Haushaltsbuch.
        Desk.Text=previous;  // ↳ Die nachfolgenden Preisproben laufen mit der ursprünglichen Einstellung.
        GD.Print("OK BUCHCHARGE 3D · Beispiel ohne Ware und gebundene Charge gesperrt, erster Apfel aus der Kühlung, Stückpreis, Laden, beide Kassen und Vorräte");  // ↳ Der Marker steht erst nach der tatsächlichen Übergabe.
    }  // ↳ Die nächste Probe legt ihren eigenen Hof an.
    IEnumerable<int> ColdHintPathChecks(){  // ↳ Verfolgt eine eigene Testcharge vom Tageshinweis bis zur unbestätigten Umlagerung.
        var farm=Valley.Create(263);farm.F.Money=520;  // ↳ Nutzt denselben Hof wie die Lagerortprobe im Kern.
        Must(farm.Build("shed",new(4,3)).Ok,"Schuppen für den Kühlweg");  // ↳ Baut einen eigenen Lagerort.
        int cold=farm.At(new(4,3))!.Id;  // ↳ Die tatsächliche Schuppennummer ist das erwartete Startlager.
        Must(farm.Install(cold).Ok&&farm.ConfigureCold(cold,2,200).Ok,"Kühlzelle betriebsbereit");  // ↳ Verwendet die reguläre Kühltechnik.
        farm.F.Bag["apple"][1]+=3;  // ↳ Ergänzt im isolierten Testhof drei Äpfel gleicher Güte.
        farm.S.Lots.Add(new(farm.F.Next++,"apple",1,3,farm.F.Day,farm.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Legt dafür genau eine Charge im Haus an.
        Must(farm.Send(farm.PlanFreight(new(0,cold,3))).Ok,"Äpfel einlagern");  // ↳ Die Einlagerung erfolgt über den normalen Transport.
        for(int i=0;i<5000&&farm.Busy;i++)farm.Advance(.1);  // ↳ Wartet begrenzt auf die vollständige Übergabe.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(farm));  // ↳ Lädt die abgeschlossene Einlagerung neu.
        loaded.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Schaltet allein den Tageshinweis für den aufgebauten Hof frei.
        LoadWorld(loaded);for(int i=0;i<4;i++)yield return 0;  // ↳ Lässt die Anzeige des neuen Hofs vollständig aufbauen.
        var apple=V.S.Lots.Single();var ask=new Shipment(cold,Valley.Village,3,Lot:apple.Id);  // ↳ Leitet die Erwartung unabhängig vom Hinweis aus dem eingelagerten Apfel ab.
        Must(V.Stored(0)==0&&V.Stored(cold)==3&&V.FreeForSale("apple",1)==0&&Ui.StartHead=="HEUTE AM HOF"&&  // ↳ Ohne Hausware gibt es keinen Marktverkauf.
            Ui.StartLine==V.NextStep().Title&&Ui.TipFor("Nächster Schritt").Contains("ins Haus umlagern"),"Tageshinweis auf die Kühlzelle");  // ↳ Der Hinweis nennt den nötigen Weg zum Markt.
        var before=ValleyStore.Encode(V);  // ↳ Erfasst den vollständigen Spielstand vor dem ersten Klick.
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Öffnet den Vergleich über die sichtbare Tageszeile.
        Must(Panel=="freight"&&Frozen&&Ui.ColdPaths(ask)&&Ui.HasAction("Absatz bestätigen"),"Liefervergleich ab Kühlzelle");  // ↳ Kontrolliert das konkrete Angebot vor jeder Freigabe.
        Hit("Zur Tourplanung");yield return 0;yield return 0;  // ↳ Prüft den Rückweg zur geplanten Dorfrunde.
        Must(Ui.TourMatches(ask,3)&&Ui.Widget<OptionButton>("tour.start").Selected==1,"Dorfrunde ab Schuppen");  // ↳ Der Rückweg behält Quelle und Charge.
        Hit("Absatz vergleichen");yield return 0;yield return 0;  // ↳ Kehrt mit unveränderter Auswahl zum Vergleich zurück.
        Must(Ui.ColdPaths(ask),"Kühlcharge nach Rückkehr");  // ↳ Auch der erneute Vergleich bleibt auf die Äpfel beschränkt.
        Hit("Ins Haus planen");yield return 0;yield return 0;  // ↳ Bereitet die Rückfahrt vor, ohne sie zu bestätigen.
        Must(Ui.TourMatches(ask with{Target=0},3)&&Ui.HasAction("Umlagern")&&Ui.Widget<OptionButton>("tour.end").Selected==1&&  // ↳ Das Ziel ist jetzt das Haus.
            before.SequenceEqual(ValleyStore.Encode(V)),"Ungebuchte Rückfahrt mit drei Äpfeln");  // ↳ Keine Buchung oder Reservierung während der Vorschau.
        Choose("tour.start",0);yield return 0;yield return 0;  // ↳ Wechselt die Quelle auf das leere Haus.
        Must(Ui.TourMatches(new(0,Valley.Village,3),0)&&!Ui.HasAction("Umlagern")&&!Ui.HasAction("Dorfrunde starten"),"Leere Quelle verwirft den Ladeschein");  // ↳ Der alte Auftrag ist nicht mehr ausführbar.
        KeyPress(Key.Escape);for(int i=0;i<4;i++)yield return 0;  // ↳ Bricht den Entwurf ab und kehrt zum Hof zurück.
        Must(Panel==""&&Ui.HasAction("Nächster Schritt")&&V.Trip==null&&!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Abbruch ohne Lagerbewegung");  // ↳ Die ungebundene Ware bleibt vollständig in der Kühlzelle.
        GD.Print("OK KÜHLWEG · Tageshinweis, Liefervergleich, Rückweg und Hausplanung für drei Äpfel · Quellenwechsel und Abbruch ohne Buchung");  // ↳ Meldet nur den vollständig geprüften Bedienweg.
    }  // ↳ Für die anschließenden Verkaufsproben wird ein eigener Hof geladen.
    IEnumerable<int> ChargeReturnChecks(){  // ↳ Prüft den Rückweg von einer Kühlcharge jenseits der ersten Listenseite.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Nutzt die größte Schrift und stellt die Einstellung nach der Probe zurück.
        LoadWorld(Valley.Create(263));V.F.Money=520;  // ↳ Verwendet einen eigenen Testhof.
        Must(V.Build("shed",new(4,3)).Ok,"Schuppen für den Chargenrückweg");  // ↳ Erzeugt ein reales Ziel für die Ware und die Kamera.
        var shed=V.At(new(4,3))!;  // ↳ Merkt die konkrete Schuppennummer.
        Must(V.Install(shed.Id).Ok&&V.ConfigureCold(shed.Id,2,200).Ok,"Kühlung für den Chargenrückweg");  // ↳ Bereitet die Kühlzelle über die Spielbefehle vor.
        V.F.Bag["apple"][1]+=10;  // ↳ Der isolierte Prüfbestand passt in das Haus.
        for(int i=0;i<8;i++)V.S.Lots.Add(new(V.F.Next++,"apple",1,i==7?3:1,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Sieben Einzelposten liegen vor der Dreiercharge.
        int id=V.S.Lots.Last().Id;  // ↳ Die letzte Charge hat bei gleicher Haltbarkeit die höchste Kennung.
        Must(V.Send(V.PlanFreight(new(0,shed.Id,3,Lot:id))).Ok,"Nur die Dreiercharge einlagern");Drain();  // ↳ Die Einlagerung ist der einzige Transport der Probe.
        World.Focus(WorldView.Locate(shed)+Vector3.Up*.4f,12);World.Camera(V,0,true);  // ↳ Setzt einen bekannten Kamerafokus auf den Schuppen.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kühltechnik");yield return 0;  // ↳ Steigt über die reguläre Lieferverwaltung ein.
        var before=ValleyStore.Encode(V);var target=World.Target;  // ↳ Merkt Spielwelt und Kameraziel nach Ankunft.
        void ClickControl(string label){  // ↳ Drückt und löst die linke Maustaste am tatsächlichen Bedienelement.
            var point=Ui.Spot(label)??throw new InvalidOperationException("Fehlende Bedienfläche · "+label);  // ↳ Verlangt eine sichtbare und aktive Schaltfläche.
            MouseAt(point);MouseAt(point,false);  // ↳ Nutzt den Eingabeweg der Spielwelt einschließlich der Ereigniszuordnung.
        }  // ↳ Keine direkte Ausführung des hinterlegten Befehls.
        IEnumerable<int> EnterControl(string label){  // ↳ Geht mit den regulären Fokustasten zur gewünschten Aktion.
            KeyPress(Key.F6);  // ↳ Aktiviert die Tastaturnavigation.
            for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!=label;i++)KeyPress(Key.Tab);  // ↳ Überspringt nur tatsächlich vorhandene Bedienelemente.
            yield return 0;  // ↳ Zeichnet den Fokusrahmen vor der Auslösung.
            Must(Ui.FocusName==label,"Tastaturziel fehlt · "+label);KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Eine Eingabe muss genau den fokussierten Schritt auslösen.
        }  // ↳ Ende der einzelnen Tastaturaktion.
        ClickControl("Chargen");yield return 0;ClickControl("Nach Fälligkeit weiter");yield return 0;  // ↳ Blättert zur zweiten Bestandsseite.
        ClickControl("Bestand 7");yield return 0;Must(Ui.ChargeShown(id),"Auswahl auf Seite zwei");  // ↳ Bestätigt die Ausgangslage noch vor dem Vergleich.
        ClickControl("Charge vergleichen");yield return 0;yield return 0;  // ↳ Öffnet den Absatz ausschließlich für die gekühlten Äpfel.
        var ask=new Shipment(shed.Id,Valley.Village,3,Lot:id);  // ↳ Erwartet die Schuppenquelle und nicht die sieben ungekühlten Äpfel.
        Must(Ui.ColdPaths(ask),"Vergleich der achten Charge");  // ↳ Stellt vor dem Rückweg das richtige Ziel sicher.
        ClickControl("Chargen");yield return 0;yield return 0;  // ↳ Prüft zuerst den bereits vorhandenen Reiter auch im unveränderten Spiel.
        Must(Ui.ChargeShown(id)&&Ui.HasAction("Bestand 7"),"Chargenrückweg verliert die gekühlte Charge auf Seite zwei");  // ↳ Diese Gegenprobe scheitert beim Rücksprung zur ersten Zeile.
        ClickControl("Charge vergleichen");yield return 0;yield return 0;  // ↳ Öffnet die Vergleichsliste erneut.
        Choose("paths.order",2);yield return 0;Ui.Widget<HSlider>("paths.count").Value=2;yield return 0;yield return 0;  // ↳ Grenzt auf kurze Wege mit mindestens zwei Äpfeln ein.
        ClickControl("Ladung eingrenzen");yield return 0;  // ↳ Bindet die Auswahl an dieselbe Ladung.
        if(Ui.HasAction("Absatzweg 1")){ClickControl("Absatzweg 1");yield return 0;}  // ↳ Wählt bei mehreren Treffern einen anderen Haushalt.
        var choice=Ui.ComparedChoice;  // ↳ Erfasst auch die Reihenfolge der Käufer.
        Must(choice is {Order:PathPriority.Distance,Units:2,Fixed:true},"Gesetzte Vergleichsfilter");  // ↳ Schließt eine unbemerkte Prüfung der Voreinstellungen aus.
        int controls=Ui.AuditPremium();  // ↳ Prüft sichtbare, getrennte Bedienflächen im Vergleich.
        ClickControl("Zur Tourplanung");yield return 0;yield return 0;ClickControl("Absatz vergleichen");yield return 0;yield return 0;  // ↳ Die unveränderte Tour wird neu angeboten.
        Must(Ui.ColdPaths(ask)&&Ui.ComparedChoice==choice,"Filter und Ziel nach Rückkehr aus der Tourplanung");  // ↳ Die aktuelle Prüfung behält die zuvor gewählte Übergabe.
        ClickControl("Zur Charge");yield return 0;yield return 0;  // ↳ Kehrt über den sichtbaren Rückweg zur Charge zurück.
        Must(Ui.ChargeShown(id)&&World.Target.IsEqualApprox(target)&&before.SequenceEqual(ValleyStore.Encode(V)),"Mausrückweg ohne Kamerasprung oder Buchung");  // ↳ Hält den Zustand bei der Navigation unverändert.
        foreach(int frame in EnterControl("Charge vergleichen"))yield return frame;  // ↳ Betritt den Vergleich mit F6, Tab und Eingabe.
        Must(Ui.ComparedChoice==choice,"Auswahl beim erneuten Aufruf derselben Charge");  // ↳ Die vorherige Eingrenzung bleibt für diese Charge erhalten.
        foreach(int frame in EnterControl("Zur Charge"))yield return frame;  // ↳ Prüft denselben Rückweg mit der Tastatur.
        Must(Ui.ChargeShown(id)&&Ui.FocusName=="Bestand 7","Fokus auf zurückgekehrter Charge");  // ↳ Der Tastaturfokus liegt bei der richtigen Ware.
        controls+=Ui.AuditPremium();  // ↳ Prüft auch die zurückgekehrte Listenseite.
        ClickControl("Charge prüfen");yield return 0;ClickControl("Passend");yield return 0;  // ↳ Öffnet die Qualitätsprüfung und wählt passende Ware.
        ClickControl("Nach Ablaufdatum weiter");yield return 0;ClickControl("Prüflos "+id);yield return 0;  // ↳ Wählt dieselbe Charge in der gefilterten zweiten Seite.
        Ui.Widget<HSlider>("qc.units").Value=2;yield return 0;yield return 0;  // ↳ Vergleicht nur einen Teil des Bestands.
        ClickControl("Absatz vergleichen");yield return 0;yield return 0;  // ↳ Wechselt aus dem Prüfplan in die Angebote.
        Must(Ui.ColdPaths(ask with{Limit=2}),"Zwei geprüfte Äpfel aus der Kühlzelle");  // ↳ Die geänderte Auswahl benötigt eine eigene Vorschau.
        ClickControl("Zur Prüfung");yield return 0;yield return 0;  // ↳ Ruft die vorherige Prüfseite wieder auf.
        Must(Ui.InspectionShown(id)&&Ui.HasAction("Prüflos "+id)&&World.Target.IsEqualApprox(target)&&before.SequenceEqual(ValleyStore.Encode(V)),"Prüffilter, Menge und Kamera nach Rückkehr");  // ↳ Auch dieser Weg ist rein lesend.
        ClickControl("Absatz vergleichen");yield return 0;yield return 0;  // ↳ Bereitet eine zwischenzeitlich gesperrte Charge vor.
        Must(V.CommitReview(V.PlanReview(id,2)).Ok,"Teilmenge inzwischen gesperrt");  // ↳ Zwei der drei Äpfel in eine gesperrte Teilcharge verschieben.
        var partial=ValleyStore.Encode(V);yield return 0;yield return 0;  // ↳ Die alte Vorschau darf auch bei einem freien Rest keine Zusage anbieten.
        Must(V.Uncommitted(V.FindLot(id)!)==1&&Ui.ChargeShown(id)&&!Ui.HasAction("Absatz bestätigen")&&Note.Contains("Menge")&&  // ↳ Auf den inzwischen gesunkenen freien Bestand hinweisen.
            partial.SequenceEqual(ValleyStore.Encode(V)),"Teilbindung verwirft den Vergleich");  // ↳ Der Rücksprung verbraucht keine Ware.
        ClickControl("Charge vergleichen");yield return 0;yield return 0;  // ↳ Eine Vorschau des verbliebenen Stücks muss weiterhin möglich sein.
        Must(Ui.ColdPaths(ask with{Limit=1}),"Neuer Vergleich für den freien Rest");  // ↳ Nur den noch freien Apfel einplanen.
        Must(V.CommitReview(V.PlanReview(id,1)).Ok,"Gegenprobe mit echter Qualitätssperre");  // ↳ Entzieht ausnahmsweise im Test die Freigabe während der Vorschau.
        var blocked=ValleyStore.Encode(V);yield return 0;yield return 0;  // ↳ Erlaubt nur die absichtlich vorgenommene Sperre.
        Must(Ui.ChargeShown(id)&&Ui.Locked("Charge vergleichen")&&Note.Contains("gesperrt")&&!Ui.HasAction("Absatz bestätigen"),"Sperre verwirft veraltete Angebote mit Erklärung");  // ↳ Kein stiller Wechsel zu einer anderen Charge.
        ClickControl("×");yield return 0;yield return 0;  // ↳ Schließt die Lieferverwaltung ausdrücklich.
        Must(Panel==""&&V.Trip==null&&!V.Busy&&blocked.SequenceEqual(ValleyStore.Encode(V)),"Schließen ohne Auftrag");  // ↳ Es gab keine zusätzliche Buchung.
        Desk.Text=previous;GD.Print($"OK CHARGENRÜCKWEG · Seite zwei, Filter, Ziel, Tastaturfokus, Maus und Sperre · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Meldet ausschließlich den tatsächlich durchlaufenen Weg.
    }  // ↳ Ende der Bedienprobe für einzelne Chargen.
    IEnumerable<int> ColdTabChecks(){  // ↳ Zwei Schuppen unterscheiden die aktive Kühlzelle vom leeren Nachbargebäude.
        int previous=Desk.Text,controls=0;Desk.Text=120;  // ↳ Alle drei Seiten mit großer Schrift bedienen.
        try{  // ↳ Die Schriftwahl unabhängig vom Prüfergebnis bewahren.
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Die Kühlprüfung beginnt mit einem eigenen Hof.
            V.F.Money=2*Spec.All["shed"].Price+Valley.Fee("shed",1)+Valley.Cooler.Price;  // ↳ Zwei Schuppen samt Baugebühr des zweiten (BP-014.06) und eine Zelle lassen für ein Solardach kein Geld übrig.
            Cell empty=new(-6,2),room=new(1,2);  // ↳ Die zweite Zeile der Standortwahl muss auch nach einem Rückweg erhalten bleiben.
            Must(V.Build("shed",empty).Ok&&V.Build("shed",room).Ok,"Zwei Schuppen für die Kühltechnik");  // ↳ Beide Standorte tatsächlich bauen.
            int first=V.At(empty)!.Id,second=V.At(room)!.Id;  // ↳ Die Kennungen werden beim Bauen vergeben.
            Must(V.Install(second).Ok&&V.ConfigureCold(second,2,87).Ok&&V.F.Money==0,"Zweite Zelle mit eigenem Limit und leerer Kasse");  // ↳ Eine vom Standard unterscheidbare Einstellung vorgeben.
            var before=ValleyStore.Encode(V);  // ↳ Auch kleine Änderungen an Ware, Kosten, Aufträgen oder Einstellungen fallen beim Vergleich auf.
            string[] tabs=["Kühlung Betrieb","Kühlung Solarstrom","Kühlung Ausbau & Wartung"];  // ↳ Die Beschriftungen sind unabhängig von den oberen Frachtreitern.
            void Page(int current,int location=1,bool confirm=false){  // ↳ Standort, Hervorhebung, Rückbaufrage und Bedienflächen gemeinsam prüfen.
                Must(Panel=="freight"&&Ui.ColdTab==current&&Ui.Widget<OptionButton>("cold.shed").Selected==location,"Kühlseite oder Schuppen gewechselt");  // ↳ Keine heimliche Rückkehr zum ersten Eintrag.
                var faces=Ui.Faces.Where(f=>f.Role==FaceRole.Tab&&tabs.Contains(f.Id)).ToArray();  // ↳ Die Hauptnavigation und die Reiter der Kühlung getrennt betrachten.
                Must(faces.Length==3&&tabs.All(t=>faces.Count(f=>f.Id==t)==1)&&faces.Where(f=>f.Mode.HasFlag(FaceMode.Selected)).Select(f=>f.Id).SequenceEqual([tabs[current]]),"Eindeutige Reiterwahl");  // ↳ Auch gesperrte Seiten müssen erkennbar bleiben.
                string cue=location==0?"Kühlzelle einbauen":confirm?"Rückbau prüfen":current==0?"Stufen vergleichen":current==1?"Solardach prüfen":"Verschleiß";  // ↳ Nutzt die bekannte Einrichtung der beiden Testschuppen als Sollwert.
                Must(Ui.FreightTip.Contains(cue),"Unpassender nächster Schritt im Kühlraum · "+Ui.FreightTip);  // ↳ Vorhandene Technik soll keinen erneuten Einbau nahelegen.
                Must(Ui.Shows("Jetzt entfernen")==confirm&&Ui.HasAction("Stufen vergleichen")==(current==0),"Rückbau und Vergleich nur auf ihrer Seite");  // ↳ Verdeckte Bestätigungen dürfen nicht mehr erreichbar sein.
                if(current==0)Must(Ui.Widget<OptionButton>("cold.mode").Selected==2&&Ui.Widget<HSlider>("cold.cap").Value==87,"Stufe und Tageslimit im Betrieb");  // ↳ Die Felder müssen nach jeder Rückkehr die echte Einstellung zeigen.
                if(current==1)Must(Ui.BatteryView.Site==second&&!Ui.BatteryView.Installed&&Ui.Locked("Speicher kaufen"),"Solarstrom ohne Dach am zweiten Standort");  // ↳ Ohne Dach bleibt der Speicher gesperrt.
                Must(Desk.Text==120&&before.SequenceEqual(ValleyStore.Encode(V)),"Kühlseiten ohne Buchung, Abbau oder Einstellungswechsel");  // ↳ Eine Vorschau darf auch keine neue Wartungsregel aktivieren.
                controls+=Ui.AuditPremium();  // ↳ Alle aktiven Ziele und Felder auf Begrenzung und Überlagerung prüfen.
            }  // ↳ Ende des Seitenvergleichs.
            Inspect(second,false);yield return 0;Hit("Kühltechnik");yield return 0;yield return 0;Page(0);  // ↳ Vorhandene Zellen öffnen den Betrieb am gewählten Standort.
            void LateCold(int limit){  // ↳ Vor dem nächsten Bild können noch Meldungen der bisherigen Felder eintreffen.
                Ui.Widget<HSlider>("cold.cap").Value=limit;Choose("cold.mode",0);  // ↳ Regler und Auswahlliste senden die wirklichen Godot-Signale.
                Must(V.Cold(second) is {Mode:2,Ceiling:87}&&V.Cold(first)==null,"Verspätete Kühlwerte nach Wechsel auf "+limit+" Cent");  // ↳ Weder den alten Schuppen ändern noch eine Zelle am neuen Ort voraussetzen.
            }  // ↳ Keine Wartezeit zwischen dem Wechsel und den alten Eingaben einfügen.
            Choose("cold.shed",0);LateCold(88);  // ↳ Der erste Schuppen hat keine Kühlzelle und darf keine Betriebswerte annehmen.
            Must(!Ui.Named("Stufen vergleichen"),"Kein alter Vergleich nach Schuppenwechsel");yield return 0;yield return 0;Page(2,0);  // ↳ Auch die bisherigen Schaltflächen sind sofort ungültig.
            Choose("cold.shed",1);yield return 0;yield return 0;Page(2);  // ↳ Auf dem zweiten Schuppen ist der Betrieb wieder zugänglich.
            Hit(tabs[0]);yield return 0;yield return 0;Page(0);  // ↳ Die echten Felder der Betriebsseite erneut aktivieren.
            Hit(tabs[1]);LateCold(89);yield return 0;yield return 0;Page(1);  // ↳ Dieselbe Sperre gilt beim Wechsel auf die Solaransicht.
            Hit(tabs[0]);yield return 0;yield return 0;Page(0);  // ↳ Der folgende Kassenweg beginnt wie bisher im Betrieb.
            Hit(tabs[1]);yield return 0;yield return 0;Page(1);  // ↳ Den Speicher über die getrennte Solarseite ansehen.
            Hit("Hofkasse prüfen");yield return 0;Must(Panel=="ledger"&&Ui.HasAction("Zur Kühltechnik"),"Rückweg aus der Hofkasse");  // ↳ Der Finanzierungsengpass führt zu den Hofzahlen.
            Hit("Zur Kühltechnik");yield return 0;yield return 0;Page(1);  // ↳ Öffnet wieder Solarstrom am zweiten Schuppen.
            Hit(tabs[2]);yield return 0;yield return 0;Page(2);  // ↳ Der bloße Wechsel öffnet keine Bestätigung.
            Hit("Kühltechnik entfernen");yield return 0;yield return 0;Page(2,confirm:true);  // ↳ Der erste Klick darf noch nichts abbauen.
            KeyPress(Key.Escape);yield return 0;yield return 0;Page(2);  // ↳ Escape verwirft zuerst nur die Rückbaufrage.
            Hit("Kühltechnik entfernen");yield return 0;Hit("Abbrechen");yield return 0;yield return 0;Page(2);  // ↳ Der sichtbare Abbruch hat dieselbe Wirkung.
            Hit("Kühltechnik entfernen");yield return 0;Hit(tabs[0]);yield return 0;yield return 0;Page(0);  // ↳ Der Betrieb übernimmt keine offene Bestätigung.
            Hit(tabs[2]);yield return 0;yield return 0;Page(2);  // ↳ Auch nach der Rückkehr bleibt der Rückbau verworfen.
            Hit("Kühltechnik entfernen");yield return 0;Choose("cold.shed",0);yield return 0;yield return 0;Page(2,0);  // ↳ Die Abbaufrage darf nicht auf das leere Gebäude übergehen.
            Must(!Ui.HasAction(tabs[0])&&!Ui.HasAction(tabs[1])&&Ui.Locked("Zelle einbauen")&&V.Cold(first)==null,"Kein Betrieb ohne Zelle und kein Einbau ohne Geld");  // ↳ Der erste Standort hat keine Kühltechnik.
            Choose("cold.shed",1);yield return 0;yield return 0;Page(2);  // ↳ Beim Zurückwechseln bleibt die Bestätigung geschlossen.
            Hit(tabs[1]);yield return 0;Choose("cold.shed",0);yield return 0;yield return 0;Page(2,0);  // ↳ Ohne Zelle führt die Standortwahl von Solarstrom zum Ausbau.
            Choose("cold.shed",1);yield return 0;Hit(tabs[0]);yield return 0;yield return 0;Page(0);  // ↳ Der ausgebaute Schuppen behält Stufe und Limit.
            Hit("Zum Schuppen");yield return 0;yield return 0;  // ↳ Den Inspektor des aktuell gewählten Gebäudes öffnen.
            Must(Panel=="info"&&Selected==second&&Ui.HasAction("Kühltechnik")&&before.SequenceEqual(ValleyStore.Encode(V)),"Richtiger Schuppen ohne Buchung");  // ↳ Vergleichen und Abbrechen verändern den Hof nicht.
            GD.Print("OK KÜHLHINWEIS 3D · leerer Schuppen, vorhandene Zelle, Betrieb, Solardach, Verschleiß und Rückbau");  // ↳ Die Hilfe muss sich zusammen mit der Bedienung ändern.
            GD.Print($"OK KÜHLREITER 3D · zwei Schuppen, drei Seiten, Hofkasse, Rückbauabbruch und Rückkehr ohne Buchung · {controls} Bedienflächen bei 120 % Schrift");  // ↳ Nur die beobachteten Bedienwege bestätigen.
            Hit("Kühltechnik");yield return 0;yield return 0;Page(0);  // ↳ Im geladenen Hof stimmen beide Standortnummern mit dem bisherigen Hof überein.
            LoadWorld(ValleyStore.Decode(before));LateCold(90);yield return 0;yield return 0;  // ↳ Noch vor dem ersten Bild die alten Feldsignale auf den Hofwechsel folgen lassen.
            Must(before.SequenceEqual(ValleyStore.Encode(V)),"Keine alten Kühlwerte im neu geladenen Hof");  // ↳ Die neue Welt darf keine Eingaben aus dem alten Fenster übernehmen.
            V.F.Money=Valley.Cooler.Solar;Inspect(second,false);yield return 0;Hit("Kühltechnik");yield return 0;yield return 0;  // ↳ Auf dem zweiten Schuppen wäre das Dach tatsächlich bezahlbar.
            Hit(tabs[1]);yield return 0;yield return 0;Must(Ui.HasAction("Dach montieren"),"Solardach vor Standortwechsel freigegeben");  // ↳ Eine schon vorher gesperrte Taste wäre kein Nachweis.
            Choose("cold.shed",0);Must(!Ui.Named("Dach montieren")&&V.Cold(second) is {Solar:false}&&V.F.Money==Valley.Cooler.Solar,"Kein alter Dachkauf am falschen Standort");  // ↳ Der Klick kommt im selben Bild wie der Wechsel zum leeren Schuppen.
            yield return 0;yield return 0;Must(Ui.ColdTab==2&&Ui.Locked(tabs[1]),"Am leeren Schuppen bleibt nur der Ausbau");  // ↳ Nach dem Neuzeichnen gelten die neuen Freigaben.
            GD.Print("OK KÜHLWECHSEL 3D · alte Regler, Stufe, Vergleich und Dachkauf nach Schuppen-, Reiter- oder Hofwechsel gesperrt");  // ↳ Belegt die Eingabegrenze vor dem nächsten Bild.
        }finally{Desk.Text=previous;}  // ↳ Folgende Proben verwenden wieder die vorige Schriftgröße.
    }  // ↳ Ende der Reiterprüfung.
    IEnumerable<int> SolarPumpChecks(){  // ↳ Prüft die optionale Reichweite mit echter Ladung und Regenwasser auf einem eigenen Hof.
        int previous=Desk.Text;Desk.Text=120;LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der Bedienweg muss auch mit großer Schrift erreichbar bleiben.
        V.F.Money=600;V.F.Weather="sun";V.F.Forecast="rain";  // ↳ Ein Sonnentag lädt den Akku, Regen füllt am nächsten Morgen die Tonne.
        Must(V.Build("pump",new(0,3)).Ok&&V.Build("shed",new(4,3)).Ok,"Regenstation und Schuppen");  // ↳ Beide Gebäude stehen auf dem eigenen Hof.
        int id=V.At(new(4,3))!.Id;  // ↳ Die Auswahl muss nach dem Laden auf denselben Schuppen zeigen.
        Must(V.Install(id).Ok&&V.Install(id,true).Ok&&V.InstallBattery(id).Ok&&V.Finish().Ok,"Solarstrom für die Pumpe");  // ↳ Der leere Kühlraum gibt seinen Überschuss an den Speicher ab.
        V.F.Forecast="cloud";Must(V.Finish().Ok&&V.S.Water.Reserve==24&&V.Cold(id)!.Battery is {Charge:2.07m},"Regenwasser und zwei echte Ladeabende");  // ↳ Aus 1,62 und 0,45 kWh entsteht die Reserve vor dem Betriebsabend.
        Cell far=new(-8,1);Must(V.Order("hoe",far).Ok,"Entferntes Beet");Drain();  // ↳ Nur ein einziges Beet darf die Wasserbilanz beeinflussen.
        Must(Valley.Range(V.At(far)!,V.Pump!) is >6 and <=9&&V.Order("sow",far,"radish").Ok,"Radieschen außerhalb des Grundkreises");Drain();  // ↳ Die zusätzliche Reichweite muss für diese Pflanzung erforderlich sein.
        V.F.Tiles.Single().Soil.SetMoisture(0);V.F.Forecast="cloud";  // ↳ Das trockene Beet braucht eine vollständige Gabe aus der Tonne.
        var original=V.CurrentStation();KeyPress(Key.V);yield return 0;yield return 0;  // ↳ Der direkte Zugang startet im Programm.
        int pumpHits=Ui.AuditPremium();  // ↳ Im Programm alle Bedienflächen bei großer Schrift auf Überlagerungen prüfen.
        var reach=Ui.Widget<HSlider>("reach");reach.Value=9;yield return 0;  // ↳ Ohne Speicher darf der Regler keinen erweiterten Radius zulassen.
        Must(reach.MaxValue==Valley.BaseReach&&Station is {Radius:6,BatterySite:0}&&Ui.PumpView is {EffectiveRadius:6,Served:0,Litres:0},"Ohne Speicher nur sechs Meter");  // ↳ Die Ferngabe bleibt aus der Prognose heraus.
        Ui.Widget<HSlider>("quota").Value=19;yield return 0;Hit("Solarstrom");yield return 0;  // ↳ Eine bisherige Programmeinstellung muss den Reiterwechsel überstehen.
        Choose("pump.battery",1);yield return 0;yield return 0;  // ↳ Der erste Eintrag nach der stromlosen Wahl ist das einzige Solardach mit Akku.
        pumpHits+=Ui.AuditPremium();  // ↳ Auch im Reiter Solarstrom Schaltflächen, Wahlfeld und beide Eingaben prüfen.
        var reserve=Ui.Widget<HSlider>("pump.reserve");Must(reserve.MaxValue==2400&&reserve.Step==10,"Reserve in zehn Wattstunden");  // ↳ Der Regler orientiert sich an der tatsächlichen Kapazität.
        reserve.Value=2070;yield return 0;Hit("Programm");yield return 0;yield return 0;  // ↳ Zunächst bleibt die gesamte vorhandene Ladung geschützt.
        Must(Ui.Widget<HSlider>("reach").MaxValue==Valley.SolarReach,"Erweiterte Reichweite fehlt");  // ↳ Die gewählte Anlage erlaubt die Planung bis neun Meter.
        Ui.Widget<HSlider>("reach").Value=9;yield return 0;Hit("Solarstrom");yield return 0;yield return 0;  // ↳ Schaltet für die gemeinsame Vorschau zurück zur Stromwahl.
        Must(Station is {Radius:9,Quota:19,KeepWh:2070}&&Station.BatterySite==id&&Ui.PumpView is {EffectiveRadius:6,PumpEnergy:0,Served:0,PowerReason.Length:>0},"Geschützte Ladung darf keine Ferngabe erlauben");  // ↳ Die heutige neue Solarernte steht noch nicht zur Verfügung.
        Ui.Widget<HSlider>("pump.reserve").Value=2060;yield return 0;yield return 0;var draft=Station;  // ↳ Genau zehn Wattstunden dürfen entnommen werden.
        Must(draft is {KeepWh:2060}&&Ui.PumpView is {Ok:true,EffectiveRadius:9,Served:1,Distant:1,Litres:5,PumpEnergy:Valley.PumpKwh}&&V.CurrentStation()==original,"Eine Ferngabe nur als Entwurf");  // ↳ Der laufende Hof behält sein früheres Programm.
        Hit("Zur Kühltechnik");yield return 0;yield return 0;  // ↳ Die Regenstation öffnet direkt den zugeordneten Speicher.
        Must(Ui.ColdTab==1&&Ui.BatteryView.Site==id&&Ui.HasAction("Zur Regenstation"),"Solarstrom am verknüpften Schuppen");  // ↳ Die Pumpenwahl bleibt bis zur Freigabe ein Entwurf.
        Hit("Kühlung Betrieb");yield return 0;Hit("Stufen vergleichen");yield return 0;  // ↳ Den Entwurf beim Abstecher in die Kühlstufen behalten.
        Hit("Zur Kühltechnik");yield return 0;Must(Ui.HasAction("Zur Regenstation"),"Rückweg nach dem Stufenvergleich fehlt");  // ↳ Mit demselben Entwurf zur Pumpe zurückkehren können.
        Must(Ui.ColdTab==0,"Betrieb nach dem Stufenvergleich");Hit("Kühlung Solarstrom");yield return 0;  // ↳ Vom Vergleich zurück zum Speicher wechseln.
        Hit("Reserve halten");yield return 0;Hit("Zur Regenstation");yield return 0;yield return 0;  // ↳ Das Halten des Akkus soll auch die Fernbewässerung sperren.
        Must(Panel=="station"&&Station==draft&&Ui.HasAction("Zur Kühltechnik")&&Ui.PumpView is {EffectiveRadius:6,PumpEnergy:0,Litres:0,PowerReason.Length:>0},"Rückweg mit Entwurf und gehaltener Reserve");  // ↳ Der Solarreiter zeigt den aktuellen Sperrgrund statt der alten Prognose.
        Hit("Zur Kühltechnik");yield return 0;Hit("Reserve nutzen");yield return 0;Hit("Zur Regenstation");yield return 0;yield return 0;  // ↳ Die Freigabe ändert nur die Speicherwahl am Schuppen.
        Must(Station==draft&&V.CurrentStation()==original&&Ui.PumpView is {EffectiveRadius:9,Served:1,Distant:1,PumpEnergy:Valley.PumpKwh},"Rückkehr nach Freigabe");  // ↳ Der unbestätigte Radius ist weiterhin nur ein Vorschlag.
        Hit("Programm übernehmen");yield return 0;Must(V.CurrentStation()==draft&&V.S.Water.Pumped==0&&V.Cold(id)!.Battery!.Charge==2.07m,"Übernahme ohne sofortigen Verbrauch");  // ↳ Die Abrechnung erfolgt erst am Abend.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;KeyPress(Key.V);yield return 0;yield return 0;  // ↳ Öffnet die tatsächliche Station im wieder eingelesenen Spiel.
        Must(Station==draft&&V.CurrentStation()==draft&&Ui.Widget<HSlider>("reach").Value==9,"Programm nach Laden");  // ↳ Speicher, Mindestladung und Reichweite gehören zum selben Programm.
        Hit("Solarstrom");yield return 0;Choose("pump.battery",0);yield return 0;yield return 0;  // ↳ Abwählen darf den bestätigten Anschluss nicht entfernen.
        Must(Station is {BatterySite:0,Radius:6,KeepWh:0}&&V.CurrentStation()==draft,"Zurück zum Grundkreis als Vorschau");  // ↳ Ohne Akku sind Zusatzradius und Restladung unwirksam.
        Hit("Zurücksetzen");yield return 0;yield return 0;  // ↳ Der gespeicherte Anschluss wird ohne neue Zahlung wieder angezeigt.
        Must(Station==draft&&Ui.Widget<OptionButton>("pump.battery").Selected==1&&Ui.Widget<HSlider>("pump.reserve").Value==2060,"Speicher und Restladung wiederhergestellt");  // ↳ Beide Steuerelemente folgen der Rücknahme.
        Open("");BeginMove(V.Pump!);yield return 0;yield return 0;  // ↳ Die vorhandene Station am ursprünglichen Platz als versetzbaren Entwurf öffnen.
        Must(Moving==draft!.Site&&Ui.PumpView is {EffectiveRadius:9}&&V.CurrentStation()==draft,"Kreis beim Versetzen der Station");  // ↳ Der Entwurf hat eine vorläufige Kennung und behält die gewählte Reichweite.
        SwitchTool("look");Open("");Must(V.Finish().Ok,"Abend mit Fernbewässerung");  // ↳ Die tatsächlich ausgeführte Gabe mit der letzten Anzeige vergleichen.
        Must(V.S.Water is {Pumped:5,Reserve:19}&&V.F.Tiles.Single().Age==1&&V.S.Flow!.Meter[0].Pump==Valley.PumpKwh,"Fünf Liter, Wachstum und genau ein Pumpenlauf");  // ↳ Der Tageswechsel zählt die Energie getrennt von der Kühlung.
        Desk.Text=previous;GD.Print($"OK SOLARPUMPE 3D · 6 und 9 m, Reserve, Stufenvergleich und Rückkehr, Übernahme, Laden, Rücknahme, Versetzen und Ferngabe mit 5 l und 0,01 kWh · {pumpHits} Bedienflächen bei 120 % Schrift");  // ↳ Meldet den vollständig geprüften Bedienweg.
    }  // ↳ Ende der Prüfung der stromgestützten Bewässerung.
    IEnumerable<int> SolarReserveChecks(){  // ↳ Vergleicht dieselbe Kühlzelle mit gehaltener und genutzter Solarreserve.
        int previous=Desk.Text;Desk.Text=120;  // ↳ Prüft auch die Bedienflächen mit großer Schrift.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt auf einem Hof ohne Kühltechnik.
        V.F.Money=520;V.F.Weather="sun";V.F.Forecast="rain";  // ↳ Auf einen sonnigen Ladetag folgt ein Regentag mit geringerem Ertrag.
        Must(V.Build("shed",new(4,3)).Ok,"Schuppen für das Solardach");  // ↳ Verwendet einen eigenen Schuppen auf der Hofwiese.
        int id=V.At(new(4,3))!.Id;  // ↳ Verfolgt dasselbe Gerät über beide Abende.
        Inspect(id,false);yield return 0;Hit("Kühltechnik");yield return 0;Hit("Zelle einbauen");yield return 0;  // ↳ Erreicht den Einbau über das Gebäude.
        Must(Ui.ColdTab==2,"Nach dem Einbau bleibt der Ausbau offen");Hit("Kühlung Solarstrom");yield return 0;yield return 0;  // ↳ Erst hier sind Dach und Speicher erreichbar.
        Must(Ui.Locked("Speicher kaufen")&&V.Cold(id) is {Solar:false,Battery:null},"Ohne Dach kein Speicherkauf");  // ↳ Die Kühlzelle allein liefert keinen Ladestrom.
        Hit("Dach montieren");yield return 0;yield return 0;  // ↳ Schaltet das Angebot über das Solardach frei.
        decimal cash=V.F.Money;  // ↳ Misst nur den Preis des zusätzlichen Speichers.
        Must(Ui.HasAction("Speicher kaufen")&&!Ui.BatteryView.Installed&&Valley.Cooler.Battery==39.50m&&Valley.Cooler.Capacity==2.40m,"Speicherangebot nach Dachmontage");  // ↳ Prüft die festgelegten Gerätedaten vor dem Kauf.
        Ui.AuditPremium();Hit("Speicher kaufen");yield return 0;yield return 0;  // ↳ Bestätigt den Kauf genau einmal.
        var empty=Ui.BatteryView;  // ↳ Liest die tatsächliche Anzeige und ihre Vorschau getrennt.
        Must(empty.Site==id&&empty.Installed&&!empty.Hold&&empty.Charge==0&&empty.Recharge==1.62m&&empty.After==1.62m&&  // ↳ Bei leerer Zelle ergeben 1,80 kWh vom Dach nach Ladeverlust 1,62 kWh.
            !Ui.HasAction("Speicher kaufen")&&V.F.Money==cash-39.50m&&V.Cold(id)!.Battery is {Charge:0,Hold:false},"Ein Kauf, Ladung erst am Abend");  // ↳ Die Anzeige darf den Speicher nicht vorzeitig füllen.
        Hit("Reserve halten");yield return 0;Ui.AuditPremium();  // ↳ Hält künftige Überschüsse für später zurück.
        Must(Ui.BatteryView.Hold&&V.F.Money==cash-39.50m,"Reserve halten ohne weiteren Kauf");  // ↳ Eine Betriebswahl kostet nichts.
        Open("");Must(V.Finish().Ok&&V.F.Weather=="rain"&&V.Cold(id)!.Battery is {Charge:1.62m,Hold:true},"Sonnenüberschuss trotz Haltewahl gespeichert");  // ↳ Die Einstellung betrifft nur die Entnahme.
        V.F.Bag["apple"][1]+=6;  // ↳ Sechs Äpfel benötigen in der sparsamen Stufe zusammen 0,84 kWh.
        for(int i=0;i<6;i++)V.S.Lots.Add(new(V.F.Next++,"apple",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Jeder Apfel besitzt eine eigene frische Charge.
        Must(V.Send(V.PlanFreight(new(0,id,6))).Ok,"Sechs Äpfel in die Kühlzelle");Drain();  // ↳ Nur die tatsächlich eingelagerte Ware benötigt Strom.
        var saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Übernimmt Ladung und Betriebswahl aus dem Spielstand.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kühltechnik");yield return 0;yield return 0;  // ↳ Öffnet die gespeicherte Kühlung über den Handelsweg.
        Must(Ui.ColdTab==0,"Installierte Kühlung startet im Betrieb");Hit("Kühlung Solarstrom");yield return 0;yield return 0;  // ↳ Den Ladestand am gespeicherten Standort ablesen.
        var kept=Ui.BatteryView;  // ↳ Die direkte Dachleistung sinkt im Regen auf 0,50 kWh.
        Must(kept.Site==id&&kept.Enabled&&kept.Hold&&kept.Charge==1.62m&&kept.After==1.62m&&kept.Discharge==0&&kept.Grid==.34m&&kept.Cost==.12m,"Gehaltene Reserve und Netzpreis nach Laden");  // ↳ Der verbleibende Bedarf wird aus dem Netz bezahlt.
        var held=ValleyStore.Decode(saved);  // ↳ Vergleicht beide Entscheidungen aus demselben unbezahlten Ausgangszustand.
        Must(held.Finish().Ok&&held.Cold(id)!.Battery is {Charge:1.62m}&&held.S.Flow!.Meter[0] is {Usage:.84m,Solar:.50m,FromBattery:0,Cost:.12m},"Gehaltene Reserve mit echtem Netzbezug");  // ↳ Bestätigt die erste Vorschau am tatsächlichen Zähler.
        cash=V.F.Money;Hit("Reserve nutzen");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Gibt die Reserve am selben Regentag frei.
        var use=Ui.BatteryView;  // ↳ Die Vorschau trennt den bisherigen Ladestand von der nächsten Entnahme.
        Must(use.Enabled&&!use.Hold&&use.Charge==1.62m&&use.Discharge==.34m&&use.After==1.28m&&use.Grid==0&&use.Cost==0&&  // ↳ Der Speicher ersetzt nur den nach dem Dach verbleibenden Netzbedarf.
            V.F.Money==cash&&V.Cold(id)!.Battery is {Charge:1.62m,Hold:false},"Freigabe ohne vorzeitige Entladung");  // ↳ Das Umschalten löst keine Abrechnung aus.
        Open("");Must(V.Finish().Ok,"Regentag aus der Reserve kühlen");  // ↳ Bucht die Entnahme genau einmal.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft auch den bereits abgerechneten Speicherstand.
        Must(V.S.Flow!.Meter[0] is {Usage:.84m,Solar:.84m,FromBattery:.34m,Cost:0}&&V.Cold(id)!.Battery is {Charge:1.28m,Hold:false}&&  // ↳ Die Entladung ist im Eigenverbrauch enthalten.
            V.F.Money==held.F.Money+.12m&&V.Stored(id)==6&&V.S.Lots.Where(l=>l.Store==id).All(l=>l.Cooling==1),"Gleiche Kühlung für zwölf Cent weniger Netzstrom");  // ↳ Die Äpfel haben tatsächlich Kühlzeit erhalten.
        Desk.Text=previous;GD.Print("OK SOLARRESERVE 3D · Speicher gekauft · 1,62 kWh gehalten · im Regen 0,34 kWh genutzt · 0,12 € gespart · Ladung und Zähler nach Laden");  // ↳ Meldet beide geprüften Betriebsarten.
    }  // ↳ Ende der Solarreserveprobe.
    IEnumerable<int> StandWalletChecks(){  // ↳ Derselbe Käufer zahlt zweimal aus einem begrenzten Etat.
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Eigener Vergleichshof ohne frühere Haushaltsbuchungen.
        Must(V.Build("stand",new(0,5)).Ok,"Stand für den Etatvergleich");  // ↳ Nutzt einen begehbaren Hofstand.
        V.F.Bag["apple"][1]+=3;V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Alle drei Äpfel stammen aus derselben Charge.
        int stand=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Auf diesem Hof ist keine Standwahl nötig.
        int buyer=V.Bids(stand,"apple",1,1,3.50m).First(b=>b.Accepts).Person;  // ↳ Nur ein Interessent mit ausreichend hoher Zahlungsbereitschaft kommt infrage.
        V.S.People[buyer].Wallet=4.23m;decimal cash=V.F.Money;  // ↳ Vor dem ersten Bucheintrag bleiben nach dem geplanten Kauf 73 Cent für zwei Stück.
        void Ask(string text){  // ↳ Nutzt für jeden Preis die reale Texteingabe des Handels.
            var field=Ui.Widget<LineEdit>("bids.price");field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);  // ↳ Löst die Neuberechnung des Angebots aus.
        }  // ↳ Ende der Preiseingabe.
        Open("shop");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Öffnet die Haushalte vor der ersten Zahlung.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;yield return 0;Ask("3,50");yield return 0;yield return 0;  // ↳ Nur der erste Apfel wird zum eigenen Preis angeboten.
        Hit("Gebot erklären "+buyer);yield return 0;yield return 0;  // ↳ Prüft vor der Zusage die ausgewiesene Rechnung.
        Must(Ui.BidView.Total==3.50m&&Ui.BidView.Unit>=3.50m,"Preis vor Etatänderung");  // ↳ Die Grenze des Kunden reicht für diesen Kauf.
        Hit("Alle Gebote");yield return 0;Hit("Zusage "+buyer);yield return 0;Drain();Open("");  // ↳ Die tatsächliche Übergabe verringert den Etat.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Alte Angebotszeilen dürfen den Hofwechsel nicht überleben.
        Must(V.F.Money==cash+3.50m&&V.S.People[buyer].Wallet==.73m&&V.Stock==2,"Restetat nach erstem Verkauf");  // ↳ Überprüft beide Geldseiten vor der zweiten Eingabe.
        var saved=ValleyStore.Encode(V);Open("shop");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Beginnt eine zweite Verhandlung mit dem gleichen Haushalt.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;Ask("0,37");yield return 0;yield return 0;  // ↳ 74 Cent wären einen Cent zu viel.
        Must(!Ui.HasAction("Zusage "+buyer),"Kein Verkauf über Restetat");  // ↳ Kein Abrunden des Gesamtbetrags zugunsten des Standes.
        Hit("Gebot erklären "+buyer);yield return 0;yield return 0;  // ↳ Die Preisgrenze bleibt trotz Ablehnung einsehbar.
        Must(Ui.BidView==(buyer,2,.36m,(decimal?)null),"Verbleibende 73 Cent begrenzen zwei Äpfel auf je 36 Cent");  // ↳ Ein nicht zahlbares Angebot zeigt keinen Erlös.
        Ask("");yield return 0;yield return 0;  // ↳ Das automatische Angebot verwendet den höchsten bezahlbaren Stückpreis.
        Must(Ui.BidView==(buyer,2,.36m,.72m)&&saved.SequenceEqual(ValleyStore.Encode(V)),"Automatische Rechnung ohne Buchung");  // ↳ Die Erklärung und die abgelehnte Vorgabe bleiben unverbindlich.
        Hit("Alle Gebote");yield return 0;Hit("Zusage "+buyer);yield return 0;  // ↳ Gibt beide übrigen Äpfel ausdrücklich frei.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();Open("");  // ↳ Setzt auch die zweite Zusage nach Laden fort.
        Must(V.Stock==0&&V.Pantry(buyer)==3&&V.F.Money==cash+4.22m&&V.S.People[buyer].Wallet==.01m,"Zweite Übergabe mit einem Cent Rest");  // ↳ Vergleicht Preiszeilen, Lager und beide Kassen.
        GD.Print("OK RESTETAT 3D · 4,23 € Etat, 3,50 € bezahlt, zweimal 37 Cent abgelehnt, zweimal 36 Cent nach Laden gebucht, 1 Cent übrig");  // ↳ Protokolliert nur den bestätigten Ausgang.
    }  // ↳ Ende der Etatprobe.
    IEnumerable<int> PickupNightChecks(){  // ↳ Vergleicht den Weg über den Tagesabschluss mit der tatsächlichen Vertragsabholung.
        phase="Abholung vor Verderb";var farm=Valley.Create(263);farm.F.Money=500;  // ↳ Genug Geld für einen Komposter am Haus.
        Must(farm.InstallBin().Ok,"Sammelbox am Haus");  // ↳ Der verbleibende Rest hat damit einen echten Verwendungsort.
        const string key="tomato";int until=Valley.ShelfLife(key),id=farm.F.Next;  // ↳ Tag eins ist der erste haltbare Tag der Charge.
        farm.F.House[key][1]+=7;  // ↳ Sieben Tomaten derselben Güte am Haus.
        foreach(int n in new[]{2,2,1,2})farm.S.Lots.Add(new(farm.F.Next++,key,1,n,1,until));  // ↳ Die letzte Ernte wird nur zum Teil abgeholt.
        int lead=until-1;var cycle=new DealCycle(1,7){Start=lead==Valley.DealLead?null:lead};  // ↳ Abholung genau am letzten haltbaren Abend.
        var terms=farm.DealQuote(key,cycle,quantity:6);Must(farm.SignDeal(terms).Ok,"Sechs Stück fest zugesagt");  // ↳ Das siebte Stück bleibt auf dem Hof.
        while(farm.F.Day<until)Must(farm.Finish().Ok,"Abend vor der Abholung");  // ↳ Haltbarkeit, Kalender und Kredit bleiben regulär.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(farm)));yield return 0;  // ↳ Nimmt den Vertrag am Abholtag wieder auf.
        int previous=Desk.Text;Desk.Text=120;var before=ValleyStore.Encode(V);  // ↳ Die zweite Zeile je Charge bleibt auch in großer Schrift zugänglich.
        Open("day");yield return 0;Hit("Nachtvorschau");yield return 0;yield return 0;  // ↳ Der übliche Weg vor dem Schlafengehen.
        Must(Ui.ShownNight is {Pickup:6,Saved:0,Loss:1,Recovered:1,Items:[{Units:2,Pickup:1,Loss:1},..]}&&Ui.HasAction("Frist "+id),"Sechs für das Dorf und ein Rest für die Box");  // ↳ Gesamt- und Chargenansicht stimmen überein.
        Ui.AuditPremium();Hit("Zum Ausruhen");yield return 0;Open("");Desk.Text=previous;  // ↳ Die Vorschau lässt sich ohne Übergabe verlassen.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Nachtvorschau vor der Abholung ohne Buchung");  // ↳ Keine vorgezogene Zahlung, Entnahme oder Reservierung.
        decimal cash=V.F.Money;Must(V.Finish().Ok,"Abrechnung der Nacht");  // ↳ Erst der Abschluss übergibt die sechs Tomaten.
        Must(V.F.Money==cash+terms.Price+terms.Bonus&&V.Stock==0&&V.S.Spoiled==1&&V.Bin!.Waiting==1,"Einmalige Auszahlung und ein Rest");  // ↳ Die verfügbare Charge ist vollständig aufgeteilt.
        GD.Print("OK ABHOLNACHT 3D · sieben Tomaten nach Laden, sechs abgeholt, eine in der Sammelbox, Auszahlung erst zum Abschluss");  // ↳ Belegt die Anzeige am echten Bedienweg.
    }  // ↳ Ende der Fristenprüfung.
    IEnumerable<int> FreightChecks(){  // ↳ Definiert FreightChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Lieferungen";  // ↳ Setzt phase auf "Lieferungen"
        foreach(int frame in StandWalletChecks())yield return frame;  // ↳ Vergleicht zwei tatsächliche Zahlungen aus demselben Etat.
        foreach(int frame in ChargeReturnChecks())yield return frame;  // ↳ Prüft den Rückweg vor den weiteren Lieferproben.
        foreach(int frame in ColdHintPathChecks())yield return frame;  // ↳ Prüft den Tageshinweis vor den übrigen Lieferwegen.
        foreach(int frame in BookParcelChecks())yield return frame;  // ↳ Nutzt die drei noch unverkauften Äpfel vom abgebrochenen Liefervergleich.
        foreach(int frame in StandPriceChecks())yield return frame;  // ↳ Prüft die Kosten vor dem Vergleich mit dem Dorfmarkt.
        foreach(int frame in StandChangeChecks())yield return frame;  // ↳ Prüft die erneute Freigabe nach einem Wechsel der freien Stiele.
        foreach(int frame in StandOriginChecks())yield return frame;  // ↳ Prüft die Herkunft der tatsächlich angebotenen Stücke vor dem Marktwechsel.
        foreach(int frame in StandTrialChecks())yield return frame;  // ↳ Prüft den unverbindlichen Vergleich vor dem echten Verkauf.
        foreach(int frame in MarketPriceChecks())yield return frame;  // ↳ Prüft die direkte Marktlieferung vor der Dorfrunde.
        foreach(int frame in SlipPriceChecks())yield return frame;  // ↳ Prüft die geplante Preisrechnung vor dem bisherigen Ablauf.
        foreach(int frame in ColdTabChecks())yield return frame;  // ↳ Die Reiter getrennt von den anschließenden Käufen und Stromabrechnungen prüfen.
        foreach(int frame in SolarPumpChecks())yield return frame;  // ↳ Prüft beide Programme der Station vor der unabhängigen Kühlprobe.
        foreach(int frame in PickupNightChecks())yield return frame;  // ↳ Prüft den Vertragsanteil der Nachtansicht vor dem Lagervergleich.
        foreach(int frame in SolarReserveChecks())yield return frame;  // ↳ Prüft den Speicher unabhängig von der anschließenden Kühltour.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var start=ValleyStore.Encode(V);  // ↳ Initialisiert start mit ValleyStore.Encode(V)
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;yield return 0;  // ↳ Ruft Open mit "shop" auf
        Shot("lieferstart");  // ↳ Ruft Shot mit "lieferstart" auf
        Must(Frozen&&Panel=="freight"&&!Ui.Named("Dorfrunde starten"),"Kein Auftrag ohne Ware");  // ↳ Prüft „Kein Auftrag ohne Ware“
        Hit("Kühltechnik");yield return 0;yield return 0;Shot("kuehlplanung");  // ↳ Löst „Kühltechnik“ im Test aus
        Must(!Ui.Named("Zelle einbauen")&&start.SequenceEqual(ValleyStore.Encode(V)),"Kein Gratisstart");  // ↳ Prüft „Kein Gratisstart“
        Hit("Pläne");yield return 0;Ui.Widget<HSlider>("tour.days").Value=7;yield return 0;  // ↳ Löst „Pläne“ im Test aus
        Hit("Lieferplan speichern");yield return 0;yield return 0;  // ↳ Löst „Lieferplan speichern“ im Test aus
        int firstPlan=V.RouteBook.Single().Id;  // ↳ Initialisiert firstPlan mit V.RouteBook.Single().Id
        Must(V.F.Money==32&&V.RouteBook.Single().Next==8&&V.Trip==null,"Vorlage ohne Arbeit");  // ↳ Prüft „Vorlage ohne Arbeit“
        Shot("planbuch");Hit("Vorlage "+firstPlan);yield return 0;  // ↳ Ruft Shot mit "planbuch" auf
        Hit("Pläne");yield return 0;Hit("Plan löschen "+firstPlan);yield return 0;  // ↳ Löst „Pläne“ im Test aus
        Hit("Plan löschen "+firstPlan);yield return 0;Must(V.RouteBook.Count==0,"Vorlage löschen");  // ↳ Ruft Hit auf
        Open("");  // ↳ Ruft Open mit "" auf
        // Counted arrivals in an isolated upgraded test farm.
        V.F.Money=500;  // ↳ Setzt V.F.Money auf 500
        var ok=V.Build("shed",new(4,3));Must(ok.Ok,ok.Message);  // ↳ Initialisiert ok mit V.Build("shed",new(4,3))
        foreach(var item in new[]{"carp","radish","tomato","egg"}){  // ↳ Verarbeitet jedes item aus new[]{"carp","radish","tomato","egg"}
            V.F.Bag[item][1]+=3;  // ↳ Ergänzt V.F.Bag[item][1] um 3
            for(int i=0;i<3;i++)V.S.Lots.Add(new(V.F.Next++,item,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(item)-1));  // ↳ Wiederholt den Schritt, solange i<3
        }  // ↳ Ende von Schleife über new[]{"carp","radish"…
        Must(V.Upgrade().Ok,"Traglast");  // ↳ Prüft „Traglast“
        var shed=V.At(new(4,3))!;  // ↳ Initialisiert shed mit V.At(new(4,3))!
        Inspect(shed.Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Kühltechnik");yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ Ruft die Anleitung direkt vor dem Kauf der Kühlzelle auf.
        Must(Ui.GuideTopic=="cool"&&Ui.ToolHelp("cool").Steps.Contains(Bloom.Euro.Show(Valley.Cooler.Solar))&&Ui.ToolHelp("cool").Risk.Contains("sofort")&&Ui.ToolHelp("cool").Risk.Contains(Bloom.Euro.Show(Valley.Cooler.Battery))&&V.Cold(shed.Id)==null,"Hilfe vor der Kühlzelle nennt Preis und Soforteinbau ohne Buchung");  // ↳ Prüft die Anleitung gegen die Einkaufskosten ohne vorzeitigen Einbau.
        KeyPress(Key.Escape);yield return 0;Hit("Zelle einbauen");yield return 0;  // ↳ Kehrt zum Schuppen zurück und löst erst jetzt den Kauf aus.
        Must(V.RackCapacity(shed.Id)==12&&World.HasRotor(shed.Id),"Kühlmodul im Bestand und Modell");  // ↳ Prüft „Kühlmodul im Bestand und Modell“
        Hit("Kühlung Solarstrom");yield return 0;  // ↳ Das Dach wird am Schuppen auf der Solarseite gekauft.
        Hit("Dach montieren");yield return 0;  // ↳ Löst „Dach montieren“ im Test aus
        Hit("Kühlung Betrieb");yield return 0;yield return 0;  // ↳ Stufe, Tageslimit und Umlagerung gehören zum Betrieb.
        Choose("cold.mode",2);yield return 0;  // ↳ Ruft Choose auf
        Ui.Widget<HSlider>("cold.cap").Value=87;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("cold.cap")… auf 87
        Must(V.Cold(shed.Id) is {Solar:true,Ceiling:87,Mode:2},"Einstellung übernehmen");  // ↳ Prüft „Einstellung übernehmen“
        Hit("Ware einlagern");yield return 0;  // ↳ Löst „Ware einlagern“ im Test aus
        Choose("tour.end",0);yield return 0;  // ↳ Ruft Choose auf
        Choose("tour.priority",1);yield return 0;  // ↳ Ruft Choose auf
        Choose("tour.end",1);yield return 0;  // ↳ Ruft Choose auf
        var snapshot=ValleyStore.Encode(V);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(V)
        Ui.Widget<HSlider>("tour.limit").Value=12;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("tour… auf 12
        Must(snapshot.SequenceEqual(ValleyStore.Encode(V)),"Planung verändert Lager");  // ↳ Prüft „Planung verändert Lager“
        Hit("Zum Planbuch");yield return 0;Hit("Lieferplan speichern");yield return 0;  // ↳ Löst „Zum Planbuch“ im Test aus
        Must(!Ui.Named("Lieferplan speichern"),"Verdeckte Dorfoption erzeugt kein Duplikat");  // ↳ Prüft „Verdeckte Dorfoption erzeugt kein Duplikat“
        Hit("Vorlage "+V.RouteBook.Single().Id);yield return 0;yield return 0;  // ↳ Ruft Hit auf
        Shot("umladen");Hit("Umlagern");yield return 0;  // ↳ Ruft Shot mit "umladen" auf
        Must(V.Trip is {Loaded:false,Units:12},"Umlagern beauftragt");  // ↳ Prüft „Umlagern beauftragt“
        Drain();yield return 0;yield return 0;  // ↳ Ruft Drain auf
        Must(V.Stored(shed.Id)==12&&World.CoolingNow(shed.Id)&&V.RouteBook.Single().Completed==1,"Eingelagert, Gerät aktiv");  // ↳ Prüft „Eingelagert, Gerät aktiv“
        World.Focus(WorldView.Locate(shed)+Vector3.Up*.4f,12);World.Pitch=.6f;World.Yaw=.62f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("solardach");  // ↳ Gibt 0 als nächsten Wert aus
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;  // ↳ Ruft Open mit "shop" auf
        var unchanged=ValleyStore.Encode(V);  // ↳ Initialisiert unchanged mit ValleyStore.Encode(V)
        Choose("tour.end",1);yield return 0;  // ↳ Ruft Choose auf
        Ui.Widget<HSlider>("tour.limit").Value=5;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("tour… auf 5
        Hit("Alternativen prüfen");yield return 0;  // ↳ Löst „Alternativen prüfen“ im Test aus
        Hit("Alternative 1");yield return 0;  // ↳ Löst „Alternative 1“ im Test aus
        Must(Ui.HasAction("Umlagern")&&Ui.Widget<OptionButton>("tour.start").Selected==1&&  // ↳ Prüft „Teilmenge zum Hof planen“
            Ui.Widget<HSlider>("tour.limit").Value==5,"Teilmenge zum Hof planen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Vorigen Entwurf laden");yield return 0;  // ↳ Löst „Vorigen Entwurf laden“ im Test aus
        Must(!Ui.HasAction("Umlagern")&&Ui.Widget<OptionButton>("tour.start").Selected==0&&  // ↳ Prüft „Alte Tour zurück“
            Ui.Widget<OptionButton>("tour.end").Selected==1,"Alte Tour zurück");  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Kühlzelle öffnen");yield return 0;Hit("Platz schaffen");yield return 0;  // ↳ Löst „Kühlzelle öffnen“ im Test aus
        Must(Ui.HasAction("Umlagern")&&V.Trip==null&&unchanged.SequenceEqual(ValleyStore.Encode(V)),"Nur einen Rückweg planen");  // ↳ Prüft „Nur einen Rückweg planen“
        GD.Print("OK TOURENTWURF 3D · volle Kühlzelle, Teilmenge, Rückweg und Wiederherstellung ohne Reservierung");  // ↳ Gibt "OK TOURENTWURF 3D · volle… aus
        Hit("Kühltechnik");yield return 0;Hit("Stufen vergleichen");yield return 0;  // ↳ Löst „Kühltechnik“ im Test aus
        KeyPress(Key.F1);yield return 0;Must(Ui.GuideTopic=="cool","Passende Anleitung im Vergleich");  // ↳ Ruft KeyPress mit Key.F1 auf
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Kühlstufe 1");yield return 0;Ui.Widget<HSlider>("trial.limit").Value=0;yield return 0;  // ↳ Löst „Kühlstufe 1“ im Test aus
        Hit("Hofkasse prüfen");yield return 0;Hit("Zum Kühlvergleich");yield return 0;  // ↳ Löst „Hofkasse prüfen“ im Test aus
        Must(Ui.Widget<HSlider>("trial.limit").Value==0&&unchanged.SequenceEqual(ValleyStore.Encode(V)),"Limit nur im Entwurf");  // ↳ Prüft „Limit nur im Entwurf“
        Hit("Einstellungen übernehmen");yield return 0;  // ↳ Löst „Einstellungen übernehmen“ im Test aus
        Must(V.Cold(shed.Id) is {Mode:1,Ceiling:0}&&V.S.Flow!.Paid==0,"Erst nach Bestätigung speichern");  // ↳ Prüft „Erst nach Bestätigung speichern“
        Hit("Stufen vergleichen");yield return 0;Hit("Kühlstufe 2");yield return 0;  // ↳ Löst „Stufen vergleichen“ im Test aus
        Ui.Widget<HSlider>("trial.limit").Value=87;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("trial… auf 87
        Hit("Einstellungen übernehmen");yield return 0;  // ↳ Löst „Einstellungen übernehmen“ im Test aus
        // Confirming both changes leaves notices in the farm inbox.
        var afterChange=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert afterChange mit ValleyStore.Decode(ValleyStore.Encode(V))
        Must(afterChange.Cold(shed.Id) is {Mode:2,Ceiling:87}&&afterChange.Notices.Count>0,"Gespeicherte Änderung");  // ↳ Prüft „Gespeicherte Änderung“
        afterChange.S.Guide=ValleyStore.Decode(unchanged).S.Guide;  // ↳ Setzt afterChange.S.Guide auf ValleyStore.Decode(unchanged).S.Guide
        Must(unchanged.SequenceEqual(ValleyStore.Encode(afterChange)),"Außer der Hofpost alles wie zuvor");  // ↳ Prüft „Außer der Hofpost alles wie zuvor“
        GD.Print("OK STROMPLAN 3D · Stufe und Limit testen, Hofkasse, zurück zum Entwurf, Übernahme ohne Vorabzahlung");  // ↳ Gibt "OK STROMPLAN 3D · Stufe und… aus
        Open("");Must(V.Finish().Ok,"Erste Kühlperiode");  // ↳ Ruft Open mit "" auf
        var previewNight=ValleyStore.Encode(V);  // ↳ Initialisiert previewNight mit ValleyStore.Encode(V)
        var night=V.ForecastNight();  // ↳ Initialisiert night mit V.ForecastNight()
        Must(night.Saved==3&&night.Loss==0,"Vorhersage Fisch");  // ↳ Prüft „Vorhersage Fisch“
        Open("day");yield return 0;yield return 0;  // ↳ Ruft Open mit "day" auf
        Hit("Nachtvorschau");yield return 0;yield return 0;Shot("nachtblick");  // ↳ Löst „Nachtvorschau“ im Test aus
        Hit("Zum Ausruhen");yield return 0;Must(Panel=="day","Zurück zur Ruhe");  // ↳ Löst „Zum Ausruhen“ im Test aus
        Hit("Nachtvorschau");yield return 0;Hit("Frist "+night.Items.First().Lot);yield return 0;  // ↳ Löst „Nachtvorschau“ im Test aus
        Must(Panel=="freight","Direkt zur betroffenen Charge");  // ↳ Prüft „Direkt zur betroffenen Charge“
        Hit("Charge vergleichen");yield return 0;yield return 0;  // ↳ Löst „Charge vergleichen“ im Test aus
        Must(Ui.Named("Zur Tourplanung"),"Angebote für fällige Ware");  // ↳ Prüft „Angebote für fällige Ware“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Open("");Must(previewNight.SequenceEqual(ValleyStore.Encode(V)),"Vorschau hat gebucht");  // ↳ Ruft Open mit "" auf
        Must(V.Finish().Ok,"Zweite Kühlperiode");  // ↳ Prüft „Zweite Kühlperiode“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Stock==12&&V.S.Flow!.Meter.Count==2,"Fische gerettet");  // ↳ Prüft „Fische gerettet“
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kühltechnik");yield return 0;yield return 0;  // ↳ Ruft Open mit "shop" auf
        Shot("kuehlraum");Hit("Chargen");yield return 0;Hit("Bestand 0");yield return 0;yield return 0;  // ↳ Ruft Shot mit "kuehlraum" auf
        Shot("herkunft");Hit("Charge ausliefern");yield return 0;  // ↳ Ruft Shot mit "herkunft" auf
        Choose("tour.lot",0);yield return 0;Choose("tour.priority",1);yield return 0;  // ↳ Ruft Choose auf
        Ui.Widget<HSlider>("tour.limit").Value=12;yield return 0;yield return 0;Shot("dorfrunde");  // ↳ Setzt Ui.Widget<HSlider>("tour… auf 12
        var stage=ValleyStore.Encode(V);  // ↳ Initialisiert stage mit ValleyStore.Encode(V)
        Hit("Absatz vergleichen");yield return 0;  // ↳ Löst „Absatz vergleichen“ im Test aus
        Choose("paths.order",3);yield return 0;  // ↳ Ruft Choose auf
        Ui.Widget<HSlider>("paths.count").Value=3;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("paths… auf 3
        Ui.Widget<HSlider>("paths.time").Value=1;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("paths… auf 1
        Must(!Ui.Named("Absatz bestätigen"),"Keine Buchung bei zu wenig Zeit");  // ↳ Prüft „Keine Buchung bei zu wenig Zeit“
        Shot("zeitfenster");Hit("Zeit anpassen");yield return 0;  // ↳ Ruft Shot mit "zeitfenster" auf
        Hit("Ladung eingrenzen");yield return 0;Hit("Ladung eingrenzen");yield return 0;  // ↳ Löst „Ladung eingrenzen“ im Test aus
        Ui.Widget<HSlider>("paths.time").Value=1;yield return 0;Hit("Beide Grenzen zurücksetzen");yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("paths… auf 1
        Hit("Absatzweg 1");yield return 0;Hit("Ladung eingrenzen");yield return 0;yield return 0;  // ↳ Löst „Absatzweg 1“ im Test aus
        Shot("gleiche-ladung");Hit("Ladung eingrenzen");yield return 0;  // ↳ Ruft Shot mit "gleiche-ladung" auf
        Hit("Absatzweg 1");yield return 0;yield return 0;  // ↳ Löst „Absatzweg 1“ im Test aus
        Shot("absatzwege");  // ↳ Ruft Shot mit "absatzwege" auf
        Hit("Tour ansehen");yield return 0;yield return 0;  // ↳ Löst „Tour ansehen“ im Test aus
        Must(Ui.Named("Absatz vergleichen")&&stage.SequenceEqual(ValleyStore.Encode(V)),"Ladung ohne Umsatz vergleichen");  // ↳ Prüft „Ladung ohne Umsatz vergleichen“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Zur Tourplanung");yield return 0;  // ↳ Löst „Zur Tourplanung“ im Test aus
        foreach(var n in new[]{2,3,4,5}){  // ↳ Verarbeitet jedes n aus new[]{2,3,4,5}
            var button=Ui.Widget<CheckButton>("tour.b"+n);  // ↳ Initialisiert button mit Ui.Widget<CheckButton>("tour.b"+n)
            if(!button.ButtonPressed){button.ButtonPressed=true;yield return 0;}  // ↳ Führt den Zweig aus, wenn !button.ButtonPressed
        }  // ↳ Ende von Schleife über new[]{2,3,4,5}
        Choose("tour.priority",1);yield return 0;  // ↳ Ruft Choose auf
        decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        Hit("Dorfrunde starten");  // ↳ Löst „Dorfrunde starten“ im Test aus
        for(int i=0;i<2000&&V.S.Flow!.Sales==0;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.S.Flow!.Sales==0
        Must(V.S.Flow!.Sales>0&&V.Trip is {Loaded:true,Returning:false},"Erste Tür abgerechnet");  // ↳ Prüft „Erste Tür abgerechnet“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Resttour abbrechen");Drain();yield return 0;  // ↳ Ruft Open mit "shop" auf
        Must(V.Trip==null&&V.F.Money>money&&V.S.Flow!.Sales+V.Stored(shed.Id)==12,"Rücklauf ohne Doppelbuchung");  // ↳ Prüft „Rücklauf ohne Doppelbuchung“
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Belege");yield return 0;yield return 0;Shot("lieferbeleg");  // ↳ Ruft Open mit "shop" auf
        Hit("Haushalte");yield return 0;yield return 0;Shot("haushalte");Hit("Zum Handel");yield return 0;  // ↳ Löst „Haushalte“ im Test aus
        Must(Panel=="shop","Zurück zum Handel");Open("");  // ↳ Prüft „Zurück zum Handel“
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Inspect(V.Home.Id,false);yield return 0;Hit("Komposter am Haus");yield return 0;  // ↳ Ruft Inspect auf
        V.F.Money=Valley.Composting.Price-.01m;yield return 0;  // ↳ Setzt V.F.Money auf Valley.Composting.Price-.01m
        Must(!Ui.HasAction("Komposter aufstellen"),"fehlender Cent");  // ↳ Prüft „fehlender Cent“
        Hit("Hofkasse prüfen");yield return 0;  // ↳ Löst „Hofkasse prüfen“ im Test aus
        Must(Panel=="ledger"&&V.Bin==null&&V.F.Money==Valley.Composting.Price-.01m,"Hofkasse ohne Buchung");  // ↳ Prüft „Hofkasse ohne Buchung“
        Hit("Zum Komposter");yield return 0;  // ↳ Löst „Zum Komposter“ im Test aus
        Must(Panel=="freight"&&!Ui.HasAction("Komposter aufstellen"),"Kein Kauf auf dem Rückweg");  // ↳ Prüft „Kein Kauf auf dem Rückweg“
        V.F.Money=32;yield return 0;  // ↳ Setzt V.F.Money auf 32
        Hit("Komposter aufstellen");yield return 0;  // ↳ Löst „Komposter aufstellen“ im Test aus
        Hit("Chargen ansehen");yield return 0;  // ↳ Löst „Chargen ansehen“ im Test aus
        Must(Panel=="freight"&&V.Bin!=null,"Kompost und Charge");  // ↳ Prüft „Kompost und Charge“
        GD.Print("OK KOMPOSTHILFE 3D · ein Cent fehlt, Hofkasse ohne Kauf, Aufstellen und Chargen");  // ↳ Gibt "OK KOMPOSTHILFE 3D · ein Cent… aus
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            V.F.Bag["berry"][1]++;  // ↳ Erhöht V.F.Bag["berry"][1] um eins
            V.S.Lots.Add(new(V.F.Next++,"berry",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("berry")-1));  // ↳ Ergänzt new(V.F.Next++,"berry",1,1,V.F… in V.S.Lots
        }  // ↳ Ende von Zählschleife
        Must(V.Bin!=null&&V.F.Money==12.10m&&!Ui.Named("Mischung ansetzen"),"Sammelbox");  // ↳ Prüft „Sammelbox“
        Open("");for(int i=0;i<3;i++)Must(V.Finish().Ok,"Reststoffe sammeln");  // ↳ Ruft Open mit "" auf
        Inspect(V.Home.Id,false);yield return 0;Hit("Komposter am Haus");yield return 0;yield return 0;  // ↳ Ruft Inspect auf
        Shot("reststoffe");Hit("Mischung ansetzen");Drain();yield return 0;  // ↳ Ruft Shot mit "reststoffe" auf
        Must(V.Bin!.Running&&V.S.Water.Total==2,"Einsatz beim Mischen");  // ↳ Prüft „Einsatz beim Mischen“
        for(int i=0;i<3;i++)Must(V.Finish().Ok,"Reife");  // ↳ Wiederholt den Schritt, solange i<3
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Kompost");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Kompost im Hofatlas");yield return 0;Hit("Zum Komposter");yield return 0;yield return 0;  // ↳ Löst „Kompost im Hofatlas“ im Test aus
        int compost=V.F.Items["compost"];  // ↳ Initialisiert compost mit V.F.Items["compost"]
        Shot("reif");Hit("Kompost sieben");Drain();yield return 0;  // ↳ Ruft Shot mit "reif" auf
        Must(V.Bin!.Made==1&&V.F.Items["compost"]==compost+1,"Ausgabe");  // ↳ Prüft „Ausgabe“
        World.Focus(WorldView.Locate(V.Home),12);World.Pitch=.63f;World.Yaw=-.48f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("komposter");  // ↳ Gibt 0 als nächsten Wert aus
        Open("");  // ↳ Ruft Open mit "" auf
        LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Build("stand",new(7,7)).Ok,"Erster Stand für den Wechsel");  // ↳ Ein zweiter Stand macht ein versehentliches Zurücksetzen der Auswahl sichtbar.
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        V.F.Bag["apple"][1]+=3;V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt V.F.Bag["apple"][1] um 3
        int stall=V.S.Sites.Last(x=>x.Kind=="stand").Id;  // ↳ Prüft die Rückkehr zum zweiten eigenen Stand.
        Open("shop");yield return 0;Hit("Wechsel");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Wählt im Handel ausdrücklich den zweiten Stand aus.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Wählt zwei Stück für einen echten Mengenabschlag.
        var pristine=ValleyStore.Encode(V);  // ↳ Hält den Zustand vor aller Einsicht in die Rechnung fest.
        var pair=V.Bids(stall,"apple",1,2,0).First(b=>b.Accepts);  // ↳ Wählt den ersten Haushalt mit Bedarf für zwei Äpfel.
        int offerControls=Ui.AuditPremium();  // ↳ Prüft die zusätzlichen Flächen der Preisübersicht.
        Hit("Gebotsbuch "+pair.Person);yield return 0;  // ↳ Folgt dem Namen eines Haushalts aus der Gebotsliste.
        Must(Ui.BudgetView.Open&&Ui.BudgetView.Household==pair.Person,"Haushalt direkt aus den Kundengeboten");  // ↳ Verlangt das Buch des ausgewählten Bieters.
        offerControls+=Ui.AuditPremium();  // ↳ Prüft den Platz für den Rückweg zwischen Titel und Wochenvergleich.
        Hit("Zurück zu den Geboten");yield return 0;yield return 0;  // ↳ Kehrt zum unverbindlichen Vergleich zurück.
        Must(Panel=="shop"&&OfferId==stall&&Amount==2&&Ui.Widget<LineEdit>("bids.price").Text==""&&pristine.SequenceEqual(ValleyStore.Encode(V)),"Menge und Einzelgebot nach Buchansicht");  // ↳ Schließt eine Buchung oder eine neue Preisvorgabe aus.
        Hit("Gebot erklären "+pair.Person);yield return 0;yield return 0;  // ↳ Öffnet die Stückrechnung dieses Haushalts.
        offerControls+=Ui.AuditPremium();  // ↳ Prüft die Rückkehr aus der Erklärung auf Überlagerungen.
        Must(Ui.BidView==(pair.Person,2,pair.Limit,2*pair.Limit)&&!Ui.HasAction("Zusage "+pair.Person),"Gebotszeilen und Menge ohne Zusage");  // ↳ Die tatsächlichen Zeilen müssen die Gebotsgrenze ergeben.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;yield return 0;  // ↳ Ändert die Menge bei geöffneter Preisrechnung.
        var single=V.Bids(stall,"apple",1,1,0).Single(b=>b.Person==pair.Person);  // ↳ Ermittelt die neue Stückgrenze unabhängig von der Anzeige.
        Must(single.Limit!=pair.Limit&&Ui.BidView==(single.Person,1,single.Limit,single.Limit),"Aktuelle Menge statt überholter Preiszeilen");  // ↳ Prüft das Verwerfen des alten Mengenabschlags.
        Hit("Alle Gebote");yield return 0;  // ↳ Kehrt zum Vergleich desselben Standes zurück.
        Must(pristine.SequenceEqual(ValleyStore.Encode(V)),"Gebotsdetails ohne Buchung");  // ↳ Schließt Änderungen an Kassen, Beständen und Reservierungen aus.
        var field=Ui.Widget<LineEdit>("bids.price");  // ↳ Initialisiert field mit Ui.Widget<LineEdit>("bids.price")
        var preview=ValleyStore.Encode(V);  // ↳ Initialisiert preview mit ValleyStore.Encode(V)
        foreach(var text in new[]{"3,555","205,90","3,50"}){  // ↳ Verarbeitet jedes text aus new[]{"3,555","205,90","3,50"}
            field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);yield return 0;yield return 0;  // ↳ Setzt field.Text auf text
            if(text!="3,50")Must(!Ui.Named("Zusage 2"),"Fehleingabe oder kein ausreichender Etat");  // ↳ Prüft „Fehleingabe oder kein ausreichender Etat“, falls text!="3,50"
        }  // ↳ Ende von Schleife über new[]{"3,555","205,90","3…
        Must(preview.SequenceEqual(ValleyStore.Encode(V)),"Kundenvergleich ohne Zahlung");  // ↳ Prüft „Kundenvergleich ohne Zahlung“
        var selected=V.Bids(stall,"apple",1,1,3.50m).Last(b=>b.Accepts);  // ↳ Initialisiert selected mit V.Bids(stall,"apple",1,1,3.50m).Last(b=>b…
        Hit("Gebot erklären "+selected.Person);yield return 0;yield return 0;  // ↳ Öffnet die Rechnung mit einem eigenen Stückpreis.
        Must(Ui.BidView==(selected.Person,1,selected.Limit,3.50m)&&preview.SequenceEqual(ValleyStore.Encode(V)),"Eigener Preis und Gebotsgrenze getrennt");  // ↳ Verlangt die tatsächliche Vorgabe als Summe und die Haushaltsgrenze als Erklärung.
        Hit("Buch zum Gebot");yield return 0;  // ↳ Steigt aus der aufgeschlüsselten Preisrechnung mit eigenem Stückpreis ein.
        Must(Ui.BudgetView.Open&&Ui.BudgetView.Household==selected.Person,"Buch zur Preisrechnung");  // ↳ Prüft die Zuordnung auch beim zweiten Bieter.
        Hit("Wochenvergleich");yield return 0;  // ↳ Prüft den Wochenvergleich für einen Hof ohne bisherige Käufe.
        Must(Ui.ShownBudget is {Current.Day:0,Previous.Day:0},"Leeres Buch vor der ersten Zusage");  // ↳ Schließt erfundene Buchungstage aus.
        Hit("Zurück zu den Geboten");yield return 0;yield return 0;  // ↳ Kehrt unmittelbar in die Stückpreisrechnung zurück.
        Must(Ui.BidView==(selected.Person,1,selected.Limit,3.50m)&&Ui.Widget<LineEdit>("bids.price").Text=="3,50"&&  // ↳ Prüft Menge, Gebotsgrenze, eigenen Preis und Eingabetext.
            !Ui.HasAction("Zusage "+selected.Person)&&preview.SequenceEqual(ValleyStore.Encode(V)),"Preisrechnung nach Wochenvergleich ohne Zusage");  // ↳ Verlangt die richtige Detailseite und einen unveränderten Hof.
        GD.Print("OK GEBOT UND HAUSHALTSBUCH · zwei Stück automatisch, eigener Stückpreis 3,50 € über den Wochenvergleich erhalten, keine Buchung");  // ↳ Meldet beide Wege in das Haushaltsbuch und zurück.
        Hit("Alle Gebote");yield return 0;  // ↳ Kehrt ohne Änderung der Eingabe zum Versand zurück.
        Hit("Zurück zum Handel");yield return 0;yield return 0;  // ↳ Prüft auch die gewöhnliche Handelsansicht nach der Rückkehr.
        Must(OfferId==stall&&Amount==1&&Ui.Widget<LineEdit>("stand-price").Text=="3,50","Stand und Preis im Handel erhalten");  // ↳ Verhindert einen stillen Wechsel auf den ersten Stand oder den automatischen Preis.
        Hit("Kundengebote");yield return 0;  // ↳ Kehrt für die tatsächliche Zusage zur selben Auswahl zurück.
        var before=V.S.People[selected.Person].Wallet;  // ↳ Initialisiert before mit V.S.People[selected.Person].Wallet
        var cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Shot("kundenpreise");  // ↳ Ruft Shot mit "kundenpreise" auf
        Hit("Zusage "+selected.Person);yield return 0;  // ↳ Ruft Hit auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Ruft LoadWorld auf
        Must(V.Stock==2&&V.F.Money==cash+3.50m&&V.S.People[selected.Person].Wallet==before-3.50m&&V.Pantry(selected.Person)==1,"Bestimmter Haushalt");  // ↳ Prüft „Bestimmter Haushalt“
        Open("");  // ↳ Ruft Open mit "" auf
        var remaining=V.S.Lots.Single();  // ↳ Initialisiert remaining mit den eindeutigen Treffer aus V.S.Lots
        var study=V.CompareSales(new(0,Valley.Village,remaining.N,Lot:remaining.Id));  // ↳ Initialisiert study mit V.CompareSales(new(0,Valley.Village…
        var chosen=study.Select(PathPriority.Distance,1440,2).First();  // ↳ Initialisiert chosen mit study.Select(PathPriority.Distance,1440,2)…
        decimal previous=V.F.Money;  // ↳ Initialisiert previous mit V.F.Money
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Chargen");yield return 0;  // ↳ Ruft Open mit "shop" auf
        Hit("Charge vergleichen");yield return 0;  // ↳ Löst „Charge vergleichen“ im Test aus
        Choose("paths.order",2);yield return 0;  // ↳ Ruft Choose auf
        Ui.Widget<SpinBox>("paths.count.number").Value=2;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("paths… auf 2
        Shot("absatzvergleich");Hit("Absatz bestätigen");yield return 0;  // ↳ Ruft Shot mit "absatzvergleich" auf
        Must(V.Busy&&V.F.Money==previous,"Echte Beauftragung vor Zahlung");  // ↳ Prüft „Echte Beauftragung vor Zahlung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Ruft LoadWorld auf
        Must(V.F.Money==previous+chosen.Value&&V.Stock==0,"Vergleich liefert den geplanten Erlös");  // ↳ Prüft „Vergleich liefert den geplanten Erlös“
        Open("");for(int i=0;i<14;i++)Must(V.Finish().Ok,"Tage abschließen");  // ↳ Ruft Open mit "" auf
        var reviewData=ValleyStore.Encode(V);  // ↳ Initialisiert reviewData mit ValleyStore.Encode(V)
        Open("ledger");yield return 0;Hit("Zeitvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Zeitraum 14");yield return 0;yield return 0;Shot("kassenverlauf");  // ↳ Löst „Zeitraum 14“ im Test aus
        Hit("Zeitraum 7");yield return 0;Hit("‹  Früher");yield return 0;  // ↳ Löst „Zeitraum 7“ im Test aus
        Hit("Später  ›");yield return 0;Hit("Heute Nacht");yield return 0;Hit("Tagesbuch");yield return 0;  // ↳ Löst „Später ›“ im Test aus
        Must(Ui.Named("Dorfhandel")&&reviewData.SequenceEqual(ValleyStore.Encode(V)),"Vergleich ohne Buchungen");  // ↳ Prüft „Vergleich ohne Buchungen“
        Open("");  // ↳ Ruft Open mit "" auf
        GD.Print("OK ABSATZWEGE · Vergleich aus Nacht und Tour, Zeitfilter, Mindestmenge, leere Auswahl, Eingabe, Details, Auftrag, Laden und Zahlung");  // ↳ Gibt "OK ABSATZWEGE · Vergleich aus… aus
        GD.Print("OK ÜBERBLICK · Restmenge mit Kühlvorteil, Rückkehr zur Ruhe, Direktzugriff auf die Charge, Kassenvergleich und Blättern");  // ↳ Gibt "OK ÜBERBLICK · Restmenge mit… aus
        GD.Print("OK GEBOTSFENSTER · Stückrechnung für zwei Äpfel, Mengenwechsel ohne Buchung, eigener Preis 3,50 € nach Laden bezahlt, ",offerControls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die geprüfte Preisansicht nach der tatsächlichen Übergabe.
        GD.Print("OK GEBOTE · Mengenregler, 3,555 und 205,90 € ohne Verkauf, freie Kundenauswahl, 3,50 €, Wiederaufnahme und Haushaltsvorrat");  // ↳ Gibt "OK GEBOTE · Mengenregler, 3,555… aus
        GD.Print("OK KOMPOST · Hausbesuch, Kauf, tatsächlicher Verderb, Brunnenweg, Ansatz, Reife, Wiederaufnahme, Hofatlas und Vorrat");  // ↳ Gibt "OK KOMPOST · Hausbesuch, Kauf,… aus
        GD.Print("OK PLANBUCH · leere Planung, Termin, Löschdialog, Laden und tatsächliche Umlagerung");  // ↳ Gibt "OK PLANBUCH · leere Planung,… aus
        GD.Print("OK FRISCHE · Startschutz, Kauf, Solardach, Kühlregler, Umlagern, Fisch, Herkunft, Routenwahl, Laden, Teilabbruch, Rücklauf, Belege und Dorfvorrat");  // ↳ Gibt "OK FRISCHE · Startschutz, Kauf,… aus
    }  // ↳ Ende von FreightChecks
}  // ↳ Ende von Main
