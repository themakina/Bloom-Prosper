using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Client probe for the village show (BP-094.04) and its seals (BP-063.02). The farm
// grows its own entry. Only the button on the show page books anything.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> WishEstimate(int inn,Shipment shipment,string wish,int other=0){  // ↳ Vergleicht echte Preiswege im Haushaltsbuch mit dem Gasthausbrief.
        int text=Desk.Text;Desk.Text=120;var original=ValleyStore.Encode(V);  // ↳ Die folgenden Rückwege bleiben ohne Kauf oder Abzug.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;Hit("Haushalte");yield return 0;  // ↳ Von der Markttafel zur konkreten Person wechseln.
        Hit("Haushaltsbuch");yield return 0;Hit("Haushaltsbuch "+inn);yield return 0;  // ↳ Der Empfänger kommt aus der echten Adresse.
        for(int i=0;i<12&&!Ui.HasAction("Preis pea");i++){Hit("Nachfrage im Dorf heute weiter");yield return 0;}  // ↳ Funktioniert auch bei mehreren Seiten Saisonware.
        Hit("Preis pea");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die erste Zeile gehört noch zur ältesten freien Ernte.
        var order=V.DoorLots("pea").Select(l=>l.Id).ToList();  // ↳ Auch frühere Ernten derselben Kultur können vor der heutigen Vergleichslinie liegen.
        Must(order.Count>=2&&Ui.DoorChoice==order[0],"Erster Preis nach Haltbarkeit und Güte · "+Ui.DoorChoice+" / "+string.Join(",",order));  // ↳ Keine feste Position einer Sortennummer voraussetzen.
        IEnumerable<int> SelectLot(int target){  // ↳ Die tatsächliche Sortenwahl über jeden intervenierenden Pfeilschritt prüfen.
            int start=order.IndexOf(Ui.DoorChoice),end=order.IndexOf(target);  // ↳ Geladene Chargennummern sind stabil, ihre Reihenfolge kann sich ändern.
            Must(start>=0&&end>=0,"Charge für Haushaltsvergleich fehlt");  // ↳ Kein Ersatz durch eine erstbeste andere Sorte.
            while(start!=end){  // ↳ Die Anzahl der Schritte ist durch den aktuellen Lagerbestand begrenzt.
                Hit(start<end?"Haustür weiter":"Haustür zurück");yield return 0;yield return 0;  // ↳ Beiden Richtungen dieselbe Zeit zur Aktualisierung geben.
                start+=Math.Sign(end-start);Must(Ui.DoorChoice==order[start],"Chargenfolge im Haushaltsbuch · "+Ui.DoorChoice+" / "+order[start]);  // ↳ Die Auswahl darf keinen Eintrag überspringen.
            }  // ↳ Die gewünschte Quelle ist erreicht.
        }  // ↳ Die Oberfläche führt allein die Auswahl aus.
        if(other!=0){  // ↳ Die zweite Prüfung hat nur die gewünschte Linie im Lager.
            foreach(int frame in SelectLot(other))yield return frame;  // ↳ Die eigene Erbse mit abweichender Herkunft wählen.
            Must(Ui.DoorChoice==other&&Ui.DoorWish=="","Fremde Erbsensorte erfüllt keine Einladung · "+Ui.DoorWish);  // ↳ Die Ware allein genügt nicht als Sortennachweis.
        }  // ↳ Erst danach zur gewünschten Lieferung blättern.
        foreach(int frame in SelectLot(shipment.Lot))yield return frame;  // ↳ Bewusst auf die richtige Charge derselben Kultur wechseln.
        Ui.AuditPremium();  // ↳ Die aktiven Vor- und Rückwege dürfen sich nicht überlagern.
        var expected=V.PlanFreight(shipment);  // ↳ Der echte Ladeschein prüft den gekühlten oder ungekühlten Posten.
        Must(expected.CanStart&&Ui.DoorChoice==shipment.Lot&&Ui.DoorWish.StartsWith(wish)&&Ui.PriceView.Sum==expected.Value,"Sortenwunsch und Preis · "+Ui.DoorWish);  // ↳ Käufer, Preis und Sorte müssen zusammenpassen.
        int next=V.Buyers.First(b=>b.Id!=inn).Id;  // ↳ Ein anderer Haushalt hat kein Gericht im Gasthaus.
        Hit("Haushaltsbuch "+next);yield return 0;yield return 0;  // ↳ Dieselbe Ernte einem zweiten Käufer gegenüberstellen.
        Must(Ui.DoorChoice==shipment.Lot&&Ui.DoorWish==""&&Ui.PriceView.Household==next,"Keine fremde Sortenzusage");  // ↳ Der Käuferwechsel verwirft den Hinweis, aber nicht die Charge.
        Hit("Haushaltsbuch "+inn);yield return 0;yield return 0;  // ↳ Mit einer anderen Charge beginnen und dann die gewünschte wieder aufrufen.
        foreach(int frame in SelectLot(order.First(number=>number!=shipment.Lot)))yield return frame;  // ↳ Bei zwei Chargen den Rückweg zur ersten prüfen.
        foreach(int frame in SelectLot(shipment.Lot))yield return frame;  // ↳ Nur der zuvor bestätigte Zielposten ist zulässig.
        Must(Ui.DoorChoice==shipment.Lot&&Ui.DoorWish.StartsWith(wish)&&original.SequenceEqual(ValleyStore.Encode(V)),"Zurück ohne Buchung");  // ↳ Weder Vertrag noch Lieferzähler sind fortgeschritten.
        Hit("Buch liefern "+inn);yield return 0;yield return 0;  // ↳ Die Wahl darf nur einen Entwurf öffnen.
        Must(Ui.TourMatches(shipment,1)&&V.Trip==null&&original.SequenceEqual(ValleyStore.Encode(V)),"Ausgesuchte Sorte am richtigen Lagerort auf dem Ladeschein");  // ↳ Kein automatischer Vertrag und keine Abbuchung.
        Open("");yield return 0;Desk.Text=text;  // ↳ Die eigentliche Zustellung bleibt dem bestehenden Gasthausweg vorbehalten.
    }  // ↳ Die Prüfung verwendet Haus- und Kühlware zu verschiedenen Terminen.
    IEnumerable<int> ShowChecks(){  // ↳ Definiert ShowChecks mit Rückgabetyp IEnumerable<int>
        phase="Dorfschau";  // ↳ Setzt phase auf "Dorfschau"
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"dorfschau"));  // ↳ Initialisiert primary mit Store
        var start=Valley.Create(263);start.F.Options.Length=7;  // ↳ Initialisiert start mit Valley.Create(263)
        LoadWorld(start);Open("");yield return 0;  // ↳ Ruft LoadWorld mit start auf
        byte[] untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
        // The way a player takes: ledger, chronicle, show.
        IEnumerable<int> Page(){  // ↳ Definiert die lokale Funktion Page
            Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;  // ↳ Ruft Open mit "ledger" auf
            Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");  // ↳ Prüft „Seite Dorfschau“
        }  // ↳ Ende von Page
        void Night(){  // ↳ Definiert die lokale Funktion Night
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();  // ↳ Initialisiert night mit V.Finish()
        }  // ↳ Ende von Night
        Bulletin[] Notes(string head)=>News.Where(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith(head)).ToArray();  // ↳ Definiert die lokale Funktion Notes

        // Reading: the honour board has a second page, the show page lists seven classes.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.ChronicleView.Tab==0&&HonourBook.Tracks.Take(18).All(t=>Ui.HasAction("Wertung "+t.Key))&&  // ↳ Prüft „Erste Seite der Wertungen“
            !Ui.HasAction("Wertung schau")&&Ui.HasAction("Wertungen weiter"),"Erste Seite der Wertungen");  // ↳ Ergänzt die Argumente von Must
        int controls=Ui.AuditPremium();  // ↳ Initialisiert controls mit Ui.AuditPremium()
        // Seit den Wertungen für Tiere und Umland (BP-094.16) und für Fundstücke und Sammlungen (BP-012.02) füllen 41 Wertungen drei Seiten zu je 18.
        int pages=(HonourBook.Tracks.Count+17)/18;string[] ordinal=["Erste","Zweite","Dritte","Vierte","Fünfte"];  // ↳ Zahl der Seiten und ihre Namen in den Meldungen der Probe.
        for(int page=1;page<pages;page++){  // ↳ Blättert jede weitere Seite einmal auf.
            Hit("Wertungen weiter");yield return 0;  // ↳ Löst „Wertungen weiter“ im Test aus
            var shown=HonourBook.Tracks.Skip(18*page).Take(18).Select(t=>t.Key).ToArray();  // ↳ Die Wertungen dieser Seite in Katalogordnung.
            Must(Ui.ShowView.Page==page&&shown.All(k=>Ui.HasAction("Wertung "+k))&&!Ui.HasAction("Wertung ernte")&&  // ↳ Prüft die Seite ohne Wertungen der ersten Seite.
                Ui.HasAction("Wertungen weiter")==(page<pages-1),ordinal[page]+" Seite der Wertungen");  // ↳ Nur vor der letzten Seite geht es weiter.
            foreach(string key in shown){  // ↳ Wählt jede Wertung der Seite einmal.
                Hit("Wertung "+key);yield return 0;  // ↳ Ruft Hit mit "Wertung "+key auf
                Must(Ui.ChronicleView.Track==key&&Ui.ShowView.Page==page,"Wertung "+key);controls+=Ui.AuditPremium();  // ↳ Die Wahl bleibt auf ihrer Seite, die Regeln gelten für jede Ansicht.
            }  // ↳ Ende der Wertungen dieser Seite.
        }  // ↳ Ende der Seiten.
        // No name, title or text of the catalogue has to be shrunk or cut on this page.
        Must(Ui.HonourMisfit()=="","Text der Wertungen passt nicht · "+Ui.HonourMisfit());  // ↳ Prüft Ui.HonourMisfit()==""
        // Gäste im Tal (BP-094.13): Satz der Hofchronik und Meldung zum neuen Rang je Rang (in HonourMisfit), dazu die
        // Erklärung im Haushaltsbuch mit Gästetag, jeweils mit den Schriften und Breiten des Fensters gemessen.
        Must(Ui.BudgetMisfit()=="","Erklärung im Haushaltsbuch passt nicht · "+Ui.BudgetMisfit());  // ↳ Höchstens drei Zeilen über dem Aufschlag an der Haustür.
        GD.Print("OK GÄSTE IM TAL SEITE · ",HonourBook.Ranks.Length," Ränge mit Satz zu den Gästen in der Hofchronik und Meldung zum neuen Rang ohne gekürzten Text · Erklärung im Haushaltsbuch mit Gästetag in drei Zeilen");  // ↳ Clientnachweis für BP-094.13.
        for(int page=pages-1;page>0;page--){Hit("Wertungen zurück");yield return 0;}  // ↳ Blättert Seite für Seite bis zur ersten zurück.
        Must(Ui.ShowView.Page==0&&Ui.HasAction("Wertung ernte"),"Zurück zur ersten Seite");  // ↳ Prüft „Zurück zur ersten Seite“
        Hit("Dorfschau");yield return 0;  // ↳ Löst „Dorfschau“ im Test aus
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");  // ↳ Prüft „Seite Dorfschau“
        Must(ShowBook.Classes.All(c=>Ui.HasAction("Schauklasse "+c.Key))&&!Ui.HasAction("Einreichen radish"),"Sieben Klassen, keine Ware");  // ↳ Prüft „Sieben Klassen, keine Ware“
        Shot("dorfschau");  // ↳ Ruft Shot mit "dorfschau" auf
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Regelprüfung vor den Klassen ohne Ware.
        foreach(var c in ShowBook.Classes){  // ↳ Verarbeitet jedes c aus ShowBook.Classes
            Hit("Schauklasse "+c.Key);yield return 0;  // ↳ Ruft Hit mit "Schauklasse "+c.Key auf
            Must(Ui.ShowView.Class==c.Key,"Klasse "+c.Name);controls+=Ui.AuditPremium();  // ↳ Prüft Ui.ShowView.Class==c.Key
        }  // ↳ Ende von Schleife über ShowBook.Classes
        // Ohne Ware nennt jede Klasse ihre Erzeugnisse. Das Eingemachte hat mehr Gläser, als der Hinweis nennt, und endet
        // trotzdem über den Schausiegeln (BP-094.04). Jede Überlagerung im Bild zählt die Regelprüfung als Befund.
        int jars=ShowBook.Classes.First(c=>c.Key=="glas").Items.Length;  // ↳ Alle Gläser der Hofküche.
        Must(jars>Hud.ClassNamesShown&&Ui.FaceIssues.Count==issues,$"Klassen ohne Ware ohne Überlagerung · {jars} Gläser · "+string.Join(" / ",Ui.FaceIssues));  // ↳ Gekürzte Liste ohne neuen Befund.
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        var global=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert global mit Ui.Widget<LineEdit>("global")
        global.GrabFocus();global.Text="Medaille";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Ruft global.GrabFocus auf
        Hit("Treffer Dorfschau");yield return 0;  // ↳ Löst „Treffer Dorfschau“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4,"Hofsuche führt zur Dorfschau");  // ↳ Prüft „Hofsuche führt zur Dorfschau“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.ShowDate()=="Frühjahrsschau an Tag 7, in 6 Tagen."&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");  // ↳ Prüft „Lesen ändert den Hof nicht“
        GD.Print("OK DORFSCHAU SEITE · Hofbuch und Hofsuche führen hinein · 7 Schauklassen, ohne Ware nennt das Eingemachte ",Hud.ClassNamesShown," von ",jars," Gläsern · ",HonourBook.Tracks.Count," Wertungen auf ",pages," Seiten, alle ",HonourBook.All.Count," Stufen ohne gekürzten Text · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");  // ↳ Nennt die tatsächlich geblätterten Seiten der Wertungen. Gibt "OK DORFSCHAU SEITE · Hofbuch… aus

        // Playing: sow for the show, follow the announcement, hand in one piece.
        while(V.F.Day<5)Night();  // ↳ Wiederholt den Block, solange V.F.Day<5
        Must(Notes("Dorfschau").Length==0,"Keine Ankündigung vor dem Vortag");  // ↳ Prüft „Keine Ankündigung vor dem Vortag“
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Must(Act(V.Order("hoe",at)),"Beet");Drain();  // ↳ Prüft „Beet“
        Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();  // ↳ Prüft „Saat“
        while(V.F.Day<7){  // ↳ Wiederholt den Block, solange V.F.Day<7
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(Act(V.Order("water",at)),"Gießen");Drain();}  // ↳ Führt den Zweig aus, wenn !V.Game.Wet(V.F.Tiles.Single())
            Ui.ForgetAnnouncements();  // ↳ Ruft Ui.ForgetAnnouncements auf
            Night();  // ↳ Ruft Night auf
            if(V.F.Day==6)Must(Notes("Dorfschau · Morgen ist Frühjahrsschau · ").Length==1,"Ankündigung am Vortag");  // ↳ Prüft „Ankündigung am Vortag“, falls V.F.Day==6
        }  // ↳ Ende von while-Schleife
        Must(V.ShowToday&&V.F.Tiles.Single().Ready&&Notes("Dorfschau · Heute ist Frühjahrsschau · ").Single() is {Read:false,Path:"chronicle"},"Schautag mit reifem Beet");  // ↳ Prüft „Schautag mit reifem Beet“
        Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        Must(Ui.HasAction("Meldung ansehen"),"Karte zum Schautag");Ui.AuditPremium();  // ↳ Prüft „Karte zum Schautag“
        Hit("Meldung ansehen");yield return 0;  // ↳ Löst „Meldung ansehen“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4&&Notes("Dorfschau · Heute ist ").Single().Read&&!Ui.HasAction("Einreichen radish"),"Karte öffnet die Dorfschau");  // ↳ Prüft „Karte öffnet die Dorfschau“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(Act(V.Order("harvest",at)),"Ernte");Drain();ObserveHof();  // ↳ Prüft „Ernte“
        var lot=V.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus V.S.Lots
        var pick=V.ShowCandidates("wurzel").Single();  // ↳ Initialisiert pick mit den eindeutigen Treffer aus V.ShowCandidates("wurzel")
        int points=ShowScore.GradePoints[lot.Q]+40,medal=points>=85?3:points>=70?2:1;  // ↳ Legt points, medal vom Typ int an
        Must(pick.Ready&&pick.Lot==lot&&pick.Score.Total==points,"Vorschau der Jury");  // ↳ Prüft „Vorschau der Jury“
        foreach(int frame in Page())yield return frame;  // ↳ Verarbeitet jedes frame aus Page()
        Hit("Schauklasse wurzel");yield return 0;  // ↳ Löst „Schauklasse wurzel“ im Test aus
        Must(Ui.HasAction("Einreichen radish"),"Einreichen am Schautag");Ui.AuditPremium();  // ↳ Prüft „Einreichen am Schautag“
        Shot("schautag");  // ↳ Ruft Shot mit "schautag" auf
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        byte[] look=ValleyStore.Encode(V);  // ↳ Initialisiert look mit ValleyStore.Encode(V)
        foreach(var c in ShowBook.Classes){Hit("Schauklasse "+c.Key);yield return 0;Ui.AuditPremium();}  // ↳ Verarbeitet jedes c aus ShowBook.Classes
        Must(look.SequenceEqual(ValleyStore.Encode(V)),"Blättern bucht nichts");  // ↳ Prüft „Blättern bucht nichts“
        Hit("Schauklasse wurzel");yield return 0;  // ↳ Löst „Schauklasse wurzel“ im Test aus
        Ui.ForgetAnnouncements();  // ↳ Ruft Ui.ForgetAnnouncements auf
        Hit("Einreichen radish");yield return 0;  // ↳ Löst „Einreichen radish“ im Test aus
        string title=ShowBook.Medals[medal]+" für Radieschen";  // ↳ Initialisiert title mit ShowBook.Medals[medal]+" für Radieschen"
        var entry=V.ShowEntries.Single();  // ↳ Initialisiert entry mit den eindeutigen Treffer aus V.ShowEntries
        Must(entry==new ShowEntry(7,"wurzel","radish",lot.Q,100,lot.Id){Season=true}&&V.ShowScoreOf(entry).Total==points&&V.Stock==0&&V.F.Money==cash&&  // ↳ Prüft „Eintrag ohne Geld“
            Note.StartsWith(title+"   ·   "+points+" Punkte")&&!Ui.HasAction("Einreichen radish"),"Eintrag ohne Geld");  // ↳ Ruft Note.StartsWith auf
        Must(Notes("Dorfschau · "+title+" · ").Length==1&&Notes("Auszeichnung · Erste Medaille · ").Length==1&&  // ↳ Prüft „Meldung, Auszeichnung und Rekord“
            V.Annals.Records["schau"]==new Mark(points,7)&&V.ShowMedals().Medals==1&&V.Seal("radish")==0,"Meldung, Auszeichnung und Rekord");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        Must(Ui.HasAction("Meldung ansehen"),"Karte zur Wertung");Ui.AuditPremium();  // ↳ Prüft „Karte zur Wertung“
        Hit("Meldung ansehen");yield return 0;  // ↳ Löst „Meldung ansehen“ im Test aus
        Must(Panel=="ledger"&&(Ui.ChronicleView.Tab==4||Ui.ChronicleView is {Tab:0,Track:"schau" or "gold"}&&Ui.ShowView.Page==1),"Karte führt zum Eintrag");  // ↳ Prüft „Karte führt zum Eintrag“
        Ui.OpenChronicle(Notes("Auszeichnung · Erste Medaille · ").Single());yield return 0;  // ↳ Ruft Ui.OpenChronicle auf
        Must(Ui.ChronicleView is {Tab:0,Track:"schau"}&&Ui.ShowView.Page==1&&Ui.HasAction("Wertung schau"),"Auszeichnung öffnet ihre Wertung auf Seite 2");  // ↳ Prüft „Auszeichnung öffnet ihre Wertung auf Seite 2“
        Ui.AuditPremium();Shot("schauwertung");  // ↳ Ruft Ui.AuditPremium auf
        Ui.OpenChronicle(Notes("Dorfschau · "+title+" · ").Single());yield return 0;  // ↳ Ruft Ui.OpenChronicle auf
        Must(Ui.ChronicleView.Tab==4,"Wertung öffnet die Dorfschau");  // ↳ Prüft „Wertung öffnet die Dorfschau“
        Hit("Chronik");yield return 0;  // ↳ Löst „Chronik“ im Test aus
        var field=Ui.Widget<LineEdit>("chronicle.find");  // ↳ Initialisiert field mit Ui.Widget<LineEdit>("chronicle.find")
        field.GrabFocus();field.Text="Dorfschau";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;  // ↳ Ruft field.GrabFocus auf
        Must(Ui.ChronicleView.Lines==V.ChronicleLines("Dorfschau").Count&&V.ChronicleLines("Dorfschau").Count(l=>l.Kind=="Dorfschau")==1,"Eintrag in der Chronik");  // ↳ Prüft „Eintrag in der Chronik“
        Ui.AuditPremium();Shot("schauchronik");  // ↳ Ruft Ui.AuditPremium auf
        Hit("Jahre");yield return 0;Ui.AuditPremium();  // ↳ Löst „Jahre“ im Test aus

        // The seal counts from the next morning and survives saving and loading.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Night();  // ↳ Ruft Night auf
        Must(V.ShowSeals().Single()==new ShowSeal("radish",medal,35)&&V.Seal("radish")==medal&&V.NextShow==14,"Schausiegel ab dem nächsten Morgen");  // ↳ Prüft „Schausiegel ab dem nächsten Morgen“
        foreach(int frame in Page())yield return frame;Ui.AuditPremium();  // ↳ Verarbeitet jedes frame aus Page()
        int honours=V.Annals.Honours.Count,notes=Notes("").Length;  // ↳ Legt honours, notes vom Typ int an
        Slot=3;Must(Save(false),"Speichern");  // ↳ Setzt Slot auf 3
        var farm=V;Load(3);yield return 0;ObserveHof();  // ↳ Initialisiert farm mit V
        Must(V!=farm&&!Store.Recovered&&V.ShowEntries.Single()==entry&&V.Seal("radish")==medal&&V.Annals.Honours.Count==honours&&  // ↳ Prüft „Dorfschau nach dem Laden“
            Notes("").Length==notes&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Dorfschau nach dem Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        foreach(int frame in Page())yield return frame;  // ↳ Verarbeitet jedes frame aus Page()
        Must(ShowBook.Classes.All(c=>Ui.HasAction("Schauklasse "+c.Key)),"Seite nach dem Laden");  // ↳ Prüft „Seite nach dem Laden“
        GD.Print("OK DORFSCHAU SPIEL · Radieschen an Tag 5 gesät, am Schautag 7 geerntet und eingereicht · ",title," mit ",points," Punkten · Karte am Schautag und zur Wertung · Schausiegel ab Tag 8 bis Tag 35 · nach Speichern und Laden unverändert");  // ↳ Gibt "OK DORFSCHAU SPIEL · Radieschen… aus

        // A full store on the next show day: every class has its candidates, a lot without
        // provenance says why it stays out, and seven seals need a second page.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        while(V.F.Day<14)Night();  // ↳ Wiederholt den Block, solange V.F.Day<14
        Must(V.ShowToday&&V.ShowName(14)=="Sommerschau","Zweiter Schautag");  // ↳ Prüft „Zweiter Schautag“
        string variety=Valley.Library.Varieties.First(e=>e.Value.Orchard!=null).Key;  // ↳ Initialisiert variety mit Valley.Library.Varieties.First(e=>e.Value…
        // One piece as a harvest, a nest or the kitchen would have stored it.
        int Put(string k,int grade,int age=0,bool traced=true,string? sort=null,int line=0){  // ↳ Definiert die lokale Funktion Put
            int id=V.F.Next++,born=V.F.Day-age;  // ↳ Legt id, born vom Typ int an
            int keep=sort!=null?Valley.Library.Varieties[sort].Orchard!.Keep:Valley.ShelfLife(k);  // ↳ Initialisiert keep mit je nach sort!=null entweder Valley.Library… oder Valley.ShelfLife…
            List<Ingredient>? inputs=null;  // ↳ Initialisiert inputs mit null
            if(Valley.Content.Recipe(k)){  // ↳ Führt den Zweig aus, wenn Valley.Content.Recipe(k)
                var g=Valley.Content.Goods[k];  // ↳ Initialisiert g mit Valley.Content.Goods[k]
                inputs=Enumerable.Range(0,g.Count).Select(_=>new Ingredient(id-1,1,g.Input,grade,1,born,null)).ToList();  // ↳ Setzt inputs auf eine Liste aus Enumerable.Range(0,g.Count).Select(_=>new…
            }  // ↳ Ende von Bedingung Valley.Content.Recipe(k)
            V.F.Bag[k][grade]++;  // ↳ Erhöht V.F.Bag[k][grade] um eins
            V.S.Lots.Add(new Lot(id,k,grade,1,born,born+keep-1){Source=traced?1:0,Cultivar=sort,Inputs=inputs,Line=line});  // ↳ Ergänzt new Lot(id,k,grade,1,born,born… in V.S.Lots
            return id;  // ↳ Liefert id
        }  // ↳ Ende von Put
        // A pure bean line as longer breeding would have left it. It receives its name today.
        var bank=V.Diary.Bank??=new();  // ↳ Initialisiert bank mit V.Diary.Bank??=new()
        int genes=0;  // ↳ Initialisiert genes mit 0
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,i>=Genome.TraitLoci||i%2==0?2:0);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        var own=new Strain{Id=bank.Next+1,Crop="bean",Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Initialisiert own mit ein neues Objekt vom Typ Strain
        bank.Next+=2;bank.Lines.Add(own);bank.Bred++;bank.Stable++;bank.Top=Math.Max(bank.Top,1);  // ↳ Ergänzt bank.Next um 2
        var naming=V.NameLine(own.Id,"Talbohne");  // ↳ Initialisiert naming mit V.NameLine(own.Id,"Talbohne")
        Must(naming.Ok,naming.Message);  // ↳ Prüft naming.Ok
        Put("carrot",2);Put("beet",1,2);Put("kohlrabi",0);Put("radish",1);  // ↳ Ruft Put auf
        Put("lettuce",1,1);Put("spinach",2);  // ↳ Ruft Put auf
        Put("tomato",1);int bred=Put("bean",1,line:own.Id);int unproven=Put("pumpkin",1,traced:false);  // ↳ Ruft Put auf
        Put("lavender",0,6);  // ↳ Ruft Put auf
        Put("apple",1,sort:variety);Put("berry",1);  // ↳ Ruft Put auf
        Put("egg",2);  // ↳ Ruft Put auf
        Put("jam",2);  // ↳ Ruft Put auf
        int stocked=V.S.Lots.Count,goldBefore=V.ShowMedals().Gold;  // ↳ Legt stocked, goldBefore vom Typ int an
        cash=V.F.Money;  // ↳ Setzt cash auf V.F.Money
        foreach(int frame in Page())yield return frame;  // ↳ Verarbeitet jedes frame aus Page()
        int handed=0,total=0;  // ↳ Legt handed, total vom Typ int an
        foreach(var c in ShowBook.Classes){  // ↳ Verarbeitet jedes c aus ShowBook.Classes
            Hit("Schauklasse "+c.Key);yield return 0;Ui.AuditPremium();  // ↳ Ruft Hit mit "Schauklasse "+c.Key auf
            if(c.Key=="frucht"){  // ↳ Führt den Zweig aus, wenn c.Key=="frucht"
                var held=V.ShowCandidates(c.Key);  // ↳ Initialisiert held mit V.ShowCandidates(c.Key)
                Must(held.Count==3&&held[^1] is {Ready:false,Lot.Id:var blocked}&&blocked==unproven&&held[^1].Blocked.StartsWith("Herkunft nicht lückenlos")&&  // ↳ Prüft „Charge ohne Herkunft bleibt außen vor“
                    !Ui.HasAction("Einreichen pumpkin")&&Ui.HasAction("Einreichen tomato")&&Ui.HasAction("Einreichen bean"),"Charge ohne Herkunft bleibt außen vor");  // ↳ Ergänzt die Argumente von Must
                // Same grade and freshness: the harvest of the named farm variety leads by its five points.
                Must(held[0].Lot.Id==bred&&held[0].Score.Named&&!held[1].Score.Named&&held[0].Score.Total==held[1].Score.Total+ShowScore.NameBonus&&  // ↳ Prüft „Hofsorte führt die Klasse an“
                    V.ShowLine(held[0].Lot)==own.Id,"Hofsorte führt die Klasse an");  // ↳ Verknüpft die Teilausdrücke mit ==
                Shot("schaulager");  // ↳ Ruft Shot mit "schaulager" auf
            }  // ↳ Ende von Bedingung c.Key=="frucht"
            var best=V.ShowCandidates(c.Key)[0];  // ↳ Initialisiert best mit V.ShowCandidates(c.Key)[0]
            Must(best.Ready,"Freie Ware in "+c.Name);  // ↳ Prüft best.Ready
            Hit("Einreichen "+best.Lot.K);yield return 0;  // ↳ Ruft Hit auf
            Must(V.EnteredToday(c.Key) is {} judged&&judged.Item==best.Lot.K&&V.ShowScoreOf(judged)==best.Score&&judged.Line==(c.Key=="frucht"?own.Id:0)&&  // ↳ Prüft V.EnteredToday(c.Key) is {}…
                !V.ShowCandidates(c.Key).Any(p=>Ui.HasAction("Einreichen "+p.Lot.K)),"Einreichung in "+c.Name);  // ↳ Ergänzt die Argumente von Must
            Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
            handed++;total+=best.Score.Total;  // ↳ Erhöht handed um eins
        }  // ↳ Ende von Schleife über ShowBook.Classes
        var tally=V.ShowMedals();  // ↳ Initialisiert tally mit V.ShowMedals()
        Must(handed==7&&V.S.Lots.Count==stocked-7&&V.F.Money==cash&&V.Annals.Records["schau"]==new Mark(total,14)&&tally.Entries==8&&tally.Gold==goldBefore+6&&  // ↳ Prüft „Sieben Einreichungen, sechsmal Gold“
            ShowBook.Classes.Count(c=>V.ClassMedal(c.Key)==3)>=6&&V.ClassMedal("kraut")==0,"Sieben Einreichungen, sechsmal Gold");  // ↳ Verknüpft die Teilausdrücke mit >=
        var named=V.ChronicleLines("Talbohne");  // ↳ Initialisiert named mit V.ChronicleLines("Talbohne")
        Must(V.ClassMedal("frucht")==3&&named.Count==2&&named.Any(l=>l.Kind=="Hofsorte"&&l.Title=="Buschbohne „Talbohne“ benannt")&&  // ↳ Prüft „Hofsorte mit Gold in der Chronik“
            named.Any(l=>l.Kind=="Dorfschau"&&l.Text.Contains("Hofsorte „Talbohne“")),"Hofsorte mit Gold in der Chronik");  // ↳ Ruft named.Any auf
        Shot("eingereicht");  // ↳ Ruft Shot mit "eingereicht" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Night();  // ↳ Ruft Night auf
        var seals=V.ShowSeals();  // ↳ Initialisiert seals mit V.ShowSeals()
        Must(seals.Count==7&&seals.Count(x=>x.Until==42)==6&&V.Seal("carrot")==3&&V.Seal("lavender")==0&&  // ↳ Prüft „Sieben Schausiegel“
            V.HonourTracks().Single(t=>t.Track.Key=="siegel") is {Value:7,Earned:2},"Sieben Schausiegel");  // ↳ Ruft V.HonourTracks().Single auf
        foreach(int frame in Page())yield return frame;  // ↳ Verarbeitet jedes frame aus Page()
        Must(Ui.HasAction("7 Schausiegel weiter"),"Siegelliste blättert");Ui.AuditPremium();  // ↳ Prüft „Siegelliste blättert“
        Hit("7 Schausiegel weiter");yield return 0;Hit("7 Schausiegel weiter");yield return 0;  // ↳ Löst „7 Schausiegel weiter“ im Test aus
        Must(!Ui.HasAction("7 Schausiegel weiter")&&Ui.HasAction("7 Schausiegel zurück"),"Letzte Seite der Siegel");Ui.AuditPremium();  // ↳ Prüft „Letzte Seite der Siegel“
        Shot("schausiegel");  // ↳ Ruft Shot mit "schausiegel" auf
        // The seal is part of every household's bid at the farm stand.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        V.F.Money=350;  // ↳ Setzt V.F.Money auf 350
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        Put("carrot",2);  // ↳ Ruft Put auf
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stall mit V.S.Sites.Single(x=>x.Kind=="stand").Id
        Open("shop");yield return 0;  // ↳ Ruft Open mit "shop" auf
        for(int i=0;i<4&&!Ui.HasAction("Charge carrot 2");i++){Hit("Weiter");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4&&!Ui.HasAction("Charge carrot 2")
        Hit("Charge carrot 2");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Löst „Charge carrot 2“ im Test aus
        var bids=V.Bids(stall,"carrot",2,1,0);  // ↳ Initialisiert bids mit V.Bids(stall,"carrot",2,1,0)
        Must(bids.Count==V.Buyers.Count()&&bids.All(b=>b.Seal==3)&&V.Bids(stall,"radish",1,1,0).All(b=>b.Seal==2),"Siegelanteil in den Geboten");  // ↳ Prüft „Siegelanteil in den Geboten“
        Ui.AuditPremium();Shot("siegelgebot");  // ↳ Ruft Ui.AuditPremium auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Slot=3;Must(Save(false),"Speichern mit Siegeln");  // ↳ Setzt Slot auf 3
        farm=V;Load(3);yield return 0;ObserveHof();  // ↳ Setzt farm auf V
        Must(V!=farm&&!Store.Recovered&&V.ShowEntries.Count==8&&V.ShowSeals().Count==7&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Siegel nach dem Laden");  // ↳ Prüft „Siegel nach dem Laden“
        GD.Print("OK DORFSCHAU LAGER · Sommerschau an Tag 14 mit ",stocked," Chargen in 7 Klassen · 7 Einreichungen über die Seite, ",total," Punkte, sechsmal Gold, darunter die Hofsorte „Talbohne“ in Güte A · Charge ohne Herkunft bleibt außen vor · 7 Schausiegel auf 3 Seiten · Siegelanteil in ",bids.Count," Kundengeboten · gespeichert und geladen");  // ↳ Gibt „OK DORFSCHAU LAGER · Sommerschau an Tag 14 mit “ aus
        // The focus of the farm: the medals of this show open six classes, the standing the places.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Schwerpunkte");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        int places=V.FocusPlaces,picked=0;  // ↳ Legt places, picked vom Typ int an
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==5&&places>=1&&V.FocusUsed==0&&ShowBook.Classes.All(c=>Ui.HasAction("Schwerpunkt "+c.Key)==(c.Key!="kraut")),  // ↳ Prüft Panel=="ledger"&&Ui…
            "Sechs Klassen mit Medaille wählbar, Kräuter ohne Medaille gesperrt");  // ↳ Übergibt "Sechs Klassen mit Medaille wählbar,…
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        while(picked<places){  // ↳ Wiederholt den Block, solange picked<places
            string key=ShowBook.Classes.Where(c=>c.Key!="kraut").ElementAt(picked).Key;  // ↳ Initialisiert key mit ShowBook.Classes.Where(c=>c.Key!="kraut")…
            Hit("Schwerpunkt "+key);yield return 0;picked++;  // ↳ Ruft Hit mit "Schwerpunkt "+key auf
            Must(V.FocusEntries.Count==picked&&V.FocusEntries[^1]==new FocusEntry(key,16)&&V.FocusOf(key)!.From==16,"Schwerpunkt ab morgen · "+key);  // ↳ Prüft V.FocusEntries.Count==picked&&V…
            controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        }  // ↳ Ende von while-Schleife
        Must(V.FocusUsed==places&&V.Focus("carrot")==0&&ShowBook.Classes.Count(c=>Ui.HasAction("Schwerpunkt "+c.Key))==places,"Alle Plätze belegt, heute noch ohne Aufschlag");  // ↳ Prüft „Alle Plätze belegt, heute noch ohne Aufschlag“
        Hit("Schwerpunkt wurzel");yield return 0;  // ↳ Löst „Schwerpunkt wurzel“ im Test aus
        Must(V.FocusOf("wurzel")==null&&V.FocusUsed==places-1&&Ui.HasAction("Schwerpunkt wurzel"),"Wahl zurückgenommen");  // ↳ Prüft „Wahl zurückgenommen“
        Hit("Schwerpunkt wurzel");yield return 0;  // ↳ Löst „Schwerpunkt wurzel“ im Test aus
        Must(V.FocusOf("wurzel") is {From:16,Until:0},"Wieder gewählt");  // ↳ Prüft „Wieder gewählt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Night();  // ↳ Ruft Night auf
        Must(V.F.Day==16&&V.Focus("carrot")==2&&V.Focus("lavender")==0,"Schwerpunkt ab Tag 16");  // ↳ Prüft „Schwerpunkt ab Tag 16“
        Open("shop");yield return 0;  // ↳ Ruft Open mit "shop" auf
        for(int i=0;i<4&&!Ui.HasAction("Charge carrot 2");i++){Hit("Weiter");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4&&!Ui.HasAction("Charge carrot 2")
        Hit("Charge carrot 2");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Löst „Charge carrot 2“ im Test aus
        var focused=V.Bids(stall,"carrot",2,1,0);  // ↳ Initialisiert focused mit V.Bids(stall,"carrot",2,1,0)
        Must(focused.Count==V.Buyers.Count()&&focused.All(b=>b.Focus==2&&b.Seal==3)&&V.Bids(stall,"radish",1,1,0).All(b=>b.Focus==2&&b.Seal==2),"Schwerpunkt in den Geboten");  // ↳ Prüft „Schwerpunkt in den Geboten“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Slot=3;Must(Save(false),"Speichern mit Schwerpunkt");  // ↳ Setzt Slot auf 3
        farm=V;Load(3);yield return 0;ObserveHof();  // ↳ Setzt farm auf V
        Must(V!=farm&&!Store.Recovered&&V.FocusEntries.SequenceEqual(farm.FocusEntries)&&V.Focus("carrot")==2,"Schwerpunkt nach dem Laden");  // ↳ Prüft „Schwerpunkt nach dem Laden“
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Schwerpunkte");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Schwerpunkt wurzel");yield return 0;  // ↳ Löst „Schwerpunkt wurzel“ im Test aus
        Must(V.FocusOf("wurzel") is {From:16,Until:22}&&!Ui.HasAction("Schwerpunkt wurzel")&&V.Focus("carrot")==2,"Beendet nach der ersten Jahreszeit");  // ↳ Prüft „Beendet nach der ersten Jahreszeit“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Must(V.ChronicleLines("Schwerpunkt").Count(l=>l.Kind=="Schwerpunkt")==places,"Schwerpunkte in der Chronik");  // ↳ Prüft „Schwerpunkte in der Chronik“
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        global=Ui.Widget<LineEdit>("global");  // ↳ Setzt global auf Ui.Widget<LineEdit>("global")
        global.GrabFocus();global.Text="Spezialisierung";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Ruft global.GrabFocus auf
        Hit("Treffer Schwerpunkte");yield return 0;  // ↳ Löst „Treffer Schwerpunkte“ im Test aus
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==5,"Hofsuche führt zu den Schwerpunkten");  // ↳ Prüft „Hofsuche führt zu den Schwerpunkten“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK SCHWERPUNKTE · Medaillen der Sommerschau öffnen 6 Klassen, ",places==1?"1 Platz":$"{places} Plätze"," mit dem Rang ",V.Standing().Title," · Wahl, Zurücknehmen und Ende über die Seite · ab Tag 16 je Gebot +2 % neben dem Schausiegel · nach Speichern und Laden unverändert · Hofsuche führt hinein · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Gibt "OK SCHWERPUNKTE · Medaillen der… aus
        var showcase=Valley.Create(263);showcase.F.Options.Length=7;LoadWorld(showcase);Open("");yield return 0;  // ↳ Eine eigene Schau lässt die bisherigen sieben Klassen und deren Medaillen unverändert.
        while(V.F.Day<7)Night();  // ↳ Die Abgabe erfolgt am tatsächlichen Schautag.
        var peaBank=V.Diary.Bank??=new();  // ↳ Die Testlinie nutzt denselben Aufbau wie die Bohne in der Sommerprobe.
        var pea=new Strain{Id=peaBank.Next+1,Crop="pea",Genes=genes,Dam=peaBank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Eine stabile Erbsenlinie kann einen eigenen Namen tragen.
        peaBank.Next+=2;peaBank.Lines.Add(pea);peaBank.Bred++;peaBank.Stable++;peaBank.Top=Math.Max(peaBank.Top,1);  // ↳ Hält die Linienzählung und den Zuchtfortschritt konsistent.
        Must(V.NameLine(pea.Id,"Talperle").Ok,"Hofsorte für die Chargenwahl");  // ↳ Der Name entsteht durch den normalen Spielbefehl.
        int premium=Put("pea",2),target=Put("pea",1,line:pea.Id);  // ↳ Die Premiumerbse verdrängt die eigene Ernte aus dem Schnellweg.
        Put("bean",2);Put("cucumber",2);Put("tomato",2);int unknown=Put("pumpkin",2,traced:false);  // ↳ Ein weiterer Posten bleibt sichtbar, aber gesperrt.
        ObserveHof();foreach(int frame in Page())yield return frame;  // ↳ Öffnet die Schau über den normalen Hofbuchweg.
        Hit("Schauklasse frucht");yield return 0;  // ↳ Nicht die zunächst aktive Wurzelklasse prüfen.
        var all=V.ShowLots("frucht");var original=ValleyStore.Encode(V);  // ↳ Die Anzeige darf keine Ware festhalten oder abbuchen.
        Must(all.Count==6&&V.ShowCandidates("frucht").Single(p=>p.Lot.K=="pea").Lot.Id==premium&&Ui.HasAction("Andere Charge"),"Andere Charge neben der Empfehlung");  // ↳ Die eigene Sorte liegt außerhalb der Vorschläge.
        Hit("Andere Charge");yield return 0;Ui.AuditPremium();  // ↳ Öffnet die neue Einzelansicht.
        Hit("Zurück zur Empfehlung");yield return 0;  // ↳ Der Rückweg darf keine Einreichung auslösen.
        Must(Ui.ShowView.Class=="frucht"&&Ui.HasAction("Andere Charge"),"Rückkehr zur gewählten Klasse");  // ↳ Die Klassenauswahl bleibt bestehen.
        Hit("Andere Charge");yield return 0;  // ↳ Blättert nun durch jede Nummer bis zum letzten Eintrag.
        for(int i=0;i<all.Count;i++){  // ↳ Auch Einträge nach der dritten Karte müssen bedienbar sein.
            if(i>0){Hit("Chargen weiter");yield return 0;}  // ↳ Nutzt den vorhandenen Seitenwechsler.
            var current=all[i];Ui.AuditPremium();  // ↳ Prüft die Bedienflächen jeder Seite.
            Must(Ui.HasAction("Schaucharge "+current.Lot.Id)==current.Ready&&all.Where(p=>p.Lot.Id!=current.Lot.Id).All(p=>!Ui.HasAction("Schaucharge "+p.Lot.Id)),"Nur aktive freie Nummer einreichbar");  // ↳ Es gibt kein verdecktes zweites Abgabeziel.
            if(current.Lot.Id==unknown){Must(current.Blocked.Contains("Herkunft"),"Fehlender Herkunftsnachweis");Shot("schaugesperrt");}  // ↳ Hält auch die gesperrte Ansicht für die Sichtprobe fest.
        }  // ↳ Ende der vollständigen Seitenfolge.
        Must(!Ui.HasAction("Chargen weiter")&&Ui.HasAction("Chargen zurück"),"Letzte Chargenseite");  // ↳ Kein Sprung über das Lagerende hinaus.
        for(int i=0;i<all.Count&&!Ui.HasAction("Schaucharge "+target);i++){Hit("Chargen zurück");yield return 0;}  // ↳ Sucht die eigene Erbse anhand der Nummer und nicht anhand der Güte.
        Must(Ui.HasAction("Schaucharge "+target)&&original.SequenceEqual(ValleyStore.Encode(V)),"Freie Wahl ohne Buchung");Shot("schaupartie");  // ↳ Auch Rückkehr und erneutes Öffnen verändern den Hof nicht.
        cash=V.F.Money;Hit("Schaucharge "+target);yield return 0;  // ↳ Bestätigt genau die benannte Erbse.
        Must(V.EnteredToday("frucht") is {Grade:1} chose&&chose.Lot==target&&chose.Line==pea.Id&&V.FindLot(target)==null&&V.FindLot(premium)?.N==1&&V.Stock==5&&V.F.Money==cash,"Nur die ausgewählte Hofsorte abgegeben");  // ↳ Die bessere Ernte bleibt im Lager.
        Must(!Ui.HasAction("Andere Charge")&&!Ui.HasAction("Schaucharge "+target)&&!Ui.HasAction("Einreichen pea"),"Keine zweite Abgabe");Ui.AuditPremium();  // ↳ Nach der Wertung verschwinden alle Einreichwege.
        GD.Print("OK SCHAUPARTIE 3D · sechs Chargen, gesperrte Herkunft, Rückkehr und geblätterte Wahl der eigenen Erbse statt Premium, Wiederholung gesperrt");  // ↳ Belegt den Bedienweg zusätzlich zum Kerntest.
        Must(Ui.HasAction("Einladung prüfen")&&V.InnLetters.Single().Pending,"Nach der Schau ist eine Einladung für die eigene Erbse sichtbar");  // ↳ Der Zugriff folgt auf die echte Chargenabgabe.
        var unaccepted=ValleyStore.Encode(V);Hit("Einladung prüfen");yield return 0;Ui.AuditPremium();  // ↳ Die reine Prüfung darf nichts kaufen oder bestätigen.
        Must(Ui.InnHint.Contains("Tag 14")&&Ui.ControlTip("Einladung annehmen")==Ui.InnHint&&V.PreviewInn(pea.Id)!.Advice.Contains("Tag 8"),"Frist und nächster Saisonbeginn vor der Entscheidung");  // ↳ Auch ohne übrige Saat gibt es eine Rückkehrmöglichkeit.
        Shot("gasthausbrief");Hit("Einladung später");yield return 0;  // ↳ Der erste Aufruf bleibt ohne Antwort.
        Must(V.InnLetters.Single().Pending&&unaccepted.SequenceEqual(ValleyStore.Encode(V))&&Ui.HasAction("Gasthausbriefe"),"Später ohne Buchung");  // ↳ Der Brief bleibt in der Dorfschau erreichbar.
        Hit("Gasthausbriefe");yield return 0;Hit("Einladung Zuchtbuch");yield return 0;Ui.AuditPremium();  // ↳ Der Zuchtbuchweg wählt die eingereichte Linie aus.
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Crop:"pea",Tab:2} bookView&&bookView.Line==pea.Id&&Ui.HasAction("Zuchtbuch Einladung"),"Zuchtbuch derselben Erbse mit Rückkehr");  // ↳ Kein Wechsel zur Handelssaat.
        Hit("Zuchtbuch Einladung");yield return 0;  // ↳ Der Rückweg stellt die ursprüngliche Einladung wieder her.
        Must(Panel=="ledger"&&Ui.ShowView.Class=="frucht"&&Ui.InnHint.Contains("Tag 14"),"Rückkehr zur Frist");  // ↳ Die Frist bleibt vor der Annahme sichtbar.
        Hit("Einladung ablehnen");yield return 0;Must(V.InnLetters.Single().Pending,"Absage zunächst nur prüfen");  // ↳ Ein einzelner Fehlklick verwirft den Brief nicht.
        Hit("Einladung später");yield return 0;Hit("Gasthausbriefe");yield return 0;  // ↳ Nach dem Verlassen ist eine neue Entscheidung möglich.
        Hit("Einladung annehmen");yield return 0;Ui.AuditPremium();  // ↳ Annahme über die wirkliche Schaltfläche.
        Must(V.InnLetters.Single() is {Accepted:7,Until:14}&&V.F.Money==cash&&V.Deal==null&&!Ui.HasAction("Einladung annehmen")&&!Ui.HasAction("Einladung ablehnen"),"Annahme ohne Zahlung und Vertrag");  // ↳ Die Antwortwege sind nach Abschluss gesperrt.
        Open("");Slot=3;Must(Save(false),"Einladung speichern");Load(3);yield return 0;  // ↳ Verwendet denselben isolierten Testhof wie die Schausiegel.
        foreach(int frame in Page())yield return frame;Hit("Gasthausbriefe");yield return 0;  // ↳ Der Brief ist auch ohne erneute Schau erreichbar.
        Must(V.InnLetters.Single() is {Accepted:7,Until:14}&&Ui.InnHint.Contains("Tag 14")&&!Ui.HasAction("Einladung annehmen"),"Ein Brief nach dem Laden");  // ↳ Kein doppeltes Angebot.
        Hit("Zur Dorfschau");yield return 0;Ui.AuditPremium();  // ↳ Eine Rückkehr bleibt auch nach der Bestätigung möglich.
        GD.Print("OK GASTHAUSBRIEF 3D · Schautag, Frist vor Annahme, später, Zuchtbuch und zurück, Antwort, Laden ohne Doppelangebot");  // ↳ Kennzeichnet die vollständige Bedienprobe.
        Open("");yield return 0;  // ↳ Für beide Fahrten bleibt der gerade geladene Brief auf dem Hof.
        var invitationCopy=ValleyStore.Encode(V);  // ↳ Den angenommenen Brief für die bisherige Zweitagesprobe unverändert behalten.
        LoadWorld(ValleyStore.Decode(invitationCopy));V.F.Money=520;  // ↳ Nur die getrennte Prüfkopie erhält das Budget für einen Kühlschuppen.
        Must(V.SignDeal(V.DealQuote("pea")).Ok&&V.Build("shed",new(4,3)).Ok,"Erbsenvertrag und Kühlschuppen vorbereiten");  // ↳ Der Vertragsabschluss an Tag sieben ergibt einen echten Abholtermin.
        int innDepot=V.At(new(4,3))!.Id;  // ↳ Den Lagerort über das gebaute Objekt bestimmen.
        Must(V.Install(innDepot).Ok&&V.ConfigureCold(innDepot,2,200).Ok,"Kühlzelle für die Chargenwahl");  // ↳ Beide Quellen derselben Art im Spiel verfügbar machen.
        Night();yield return 0;  // ↳ Die frische Hausware reicht jetzt bis zur Abholung an Tag zehn.
        var altBank=V.Diary.Bank!;  // ↳ Eine zweite eigene Linie darf trotz derselben Erbsenart nicht auf den Brief gelangen.
        var altPea=new Strain{Id=altBank.Next+1,Crop="pea",Genes=Genome.With(genes,Genome.TraitLoci,0),Dam=altBank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Eine eigenständige Herkunft wie bei der späteren zweiten Schau einsetzen.
        altBank.Next+=2;altBank.Lines.Add(altPea);altBank.Bred++;altBank.Stable++;  // ↳ Die Zuchtbilanz auf der Prüfkopie fortschreiben.
        Must(V.NameLine(altPea.Id,"Schneeperle").Ok,"Weitere Erbsenlinie für den direkten Vergleich");  // ↳ Beide Linien bleiben unterscheidbar.
        int innOther=Put("pea",1,line:altPea.Id),innCold=Put("pea",1,line:pea.Id),innHouse=Put("pea",1,line:pea.Id);  // ↳ Die fremde Linie läge bei gleicher Haltbarkeit vor beiden gültigen Chargen.
        Must(V.Send(V.PlanFreight(new(0,innDepot,1,Lot:innCold))).Ok,"Erste passende Charge wirklich einlagern");Drain();  // ↳ Kein bloßes Umsetzen der Lagernummer.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ohne vorherige Fensterauswahl mit beiden Herkünften fortfahren.
        int innBuyer=V.Buyers.Single(person=>V.AddressOf(person.Id).Kind=="inn").Id,innMask=1<<(innBuyer-2);  // ↳ Nur der tatsächliche Gasthaushalt darf auf dem Ladeschein stehen.
        var coldAsk=new Shipment(innDepot,Valley.Village,1,Lot:innCold,Mask:innMask);  // ↳ Beide erwarteten Wege unabhängig vom Brief aus den Lagerorten aufbauen.
        var houseAsk=new Shipment(0,Valley.Village,1,Lot:innHouse,Mask:innMask);  // ↳ Der zweite Weg darf keine Ersatzauswahl zulassen.
        Must(V.InnRoutes(pea.Id).SequenceEqual(new[]{coldAsk,houseAsk})&&V.InnLetters.Single().Days==0,"Nur passende Erbsen nach Haltbarkeit und Nummer");  // ↳ Der Lagerwechsel zählt nicht als Liefertag.
        foreach(var frame in WishEstimate(innBuyer,coldAsk,"Einladung",innOther))yield return frame;  // ↳ Die ältere Konkurrenzlinie darf nicht versehentlich im Kühlauftrag landen.
        var innPlan=V.PlanFreight(houseAsk);string innWarning=V.FreightDealNote(innPlan);  // ↳ Die Warnung aus dem vollständigen Auftrag mit dem Brief vergleichen.
        Must(innPlan.CanStart&&innPlan.Value>0&&innWarning.Contains("Tag 10")&&V.FreightDealNote(V.PlanFreight(coldAsk))=="","Nur der Hausposten mindert die Vertragsdeckung");  // ↳ Der Kühlposten gehört nicht zum verfügbaren Hausbestand.
        foreach(int frame in Page())yield return frame;Hit("Gasthausbriefe");yield return 0;  // ↳ Den Brief wie im normalen Spiel über die Schau öffnen.
        var innBefore=ValleyStore.Encode(V);  // ↳ Durchsehen und Blättern verändern weder Vorräte noch Termine.
        var batches=Ui.InnBatches;yield return 0;yield return 0;  // ↳ Dieselbe Ansicht mehrfach ausgeben, ohne einen Eingriff auszulösen.
        Must(batches.Count==2&&ReferenceEquals(batches,Ui.InnBatches),"Beide Chargen ohne erneute Suche zeichnen");  // ↳ Der Vergleich darf im Leerlauf keine neue Liste aufbauen.
        Must(Ui.InnBatch==innCold&&Ui.InnContract==""&&Ui.HasAction("Gasthaus nächste Charge"),"Kühlposten zuerst");Ui.AuditPremium();  // ↳ Die erste Auswahl braucht keine Vertragswarnung.
        Hit("Gasthaus nächste Charge");yield return 0;  // ↳ Zur zweiten passenden Ernte wechseln.
        Must(Ui.InnBatch==innHouse&&Ui.InnContract==innWarning,"Hausposten mit Vertragsfrist");Ui.AuditPremium();  // ↳ Die Warnung gehört zum angezeigten Weg.
        Hit("Gasthaus vorige Charge");yield return 0;  // ↳ Die Warnung darf beim Rücksprung nicht stehen bleiben.
        Must(Ui.InnBatch==innCold&&Ui.InnContract=="","Zurück zur Kühlcharge");  // ↳ Frühere Kosten und Fristen nicht mit der neuen Quelle mischen.
        Hit("Gasthaus nächste Charge");yield return 0;  // ↳ Den Hausposten für den Reservierungskonflikt auswählen.
        Must(ReferenceEquals(batches,Ui.InnBatches)&&innBefore.SequenceEqual(ValleyStore.Encode(V))&&Ui.InnBatch==innHouse,"Wahl ohne Reservierung oder Zahlung");  // ↳ Keine unbestätigte Fahrt durch Blättern.
        Must(V.Send(V.PlanFreight(new(0,innDepot,1,Lot:innHouse))).Ok,"Gewählte Ernte inzwischen gebunden");yield return 0;  // ↳ Die gewählte Charge während der Anzeige durch eine echte Umlagerung reservieren.
        Must(!ReferenceEquals(batches,Ui.InnBatches)&&Ui.InnBatches.Count==1&&Ui.InnBatch==0&&!Ui.HasAction("Gasthausfahrt")&&Ui.HasAction("Gasthaus neu wählen"),"Keine stille Ersatzcharge");Ui.AuditPremium();  // ↳ Nicht automatisch mit dem Kühlposten fortfahren.
        Hit("Gasthaus neu wählen");yield return 0;  // ↳ Erst nach dem ausdrücklichen Wechsel die verbliebene freie Charge zeigen.
        Must(Ui.InnBatch==innCold&&V.Trip is {Loaded:false}&&V.InnLetters.Single().Days==0,"Auswahl ersetzt die laufende Fahrt nicht");  // ↳ Solange der Brief offen ist, ruht die Spielzeit.
        V.Cancel();yield return 0;  // ↳ Die noch ungeladene Umlagerung zurücknehmen.
        Must(V.Trip==null&&Ui.InnBatch==innCold&&Ui.HasAction("Gasthaus nächste Charge"),"Hauscharge wieder frei");  // ↳ Der Kühlposten bleibt bis zur ausdrücklichen Auswahl markiert.
        Hit("Gasthaus nächste Charge");yield return 0;  // ↳ Bewusst die zweite Charge statt der Standardauswahl wählen.
        var innShown=ValleyStore.Encode(V);decimal innCash=V.F.Money,innWallet=V.S.People[innBuyer].Wallet;  // ↳ Vor der Freigabe beide Kassen und den Speicherstand festhalten.
        Must(Ui.InnBatch==innHouse&&Ui.InnContract==innWarning,"Vertragswarnung nach Freigabe");Hit("Gasthausfahrt");yield return 0;Ui.AuditPremium();  // ↳ Die genaue Charge im regulären Frachtfenster öffnen.
        Must(Panel=="freight"&&Ui.TourMatches(houseAsk,1)&&innShown.SequenceEqual(ValleyStore.Encode(V)),"Nur der gezeigte Hausposten auf dem Ladeschein");  // ↳ Noch kein Liefertag, keine Abbuchung und kein Verkaufsauftrag.
        string peaLabel=$"Charge #{innHouse} · „Talperle“ · Linie {pea.Id}";  // ↳ Erwartet die gewählte Hofsorte unabhängig vom ersten Kühlposten.
        Must(Ui.SlipOrigin==peaLabel,"Ladeschein der Erbsenlinie · "+Ui.SlipOrigin);  // ↳ Vergleicht die vollständige Zusatzzeile mit dem Gasthausbrief.
        int LotRow(int id)=>1+Array.FindIndex(V.S.Lots.Where(l=>l.Store==0).OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray(),l=>l.Id==id);  // ↳ Ermittelt den tatsächlichen Listenplatz nach Haltbarkeit und Nummer.
        Choose("tour.lot",LotRow(innOther));yield return 0;yield return 0;  // ↳ Wählt im Ladeschein die andere echte Linie derselben Ware.
        Must(Ui.SlipOrigin==$"Charge #{innOther} · „Schneeperle“ · Linie {altPea.Id}","Umwahl ohne alte Sortenbezeichnung");  // ↳ Name und Liniennummer müssen gemeinsam wechseln.
        Choose("tour.lot",0);yield return 0;yield return 0;Must(Ui.SlipOrigin=="","Keine pauschale Linie für automatische Mischung");  // ↳ Verhindert eine falsche Herkunft bei freier Zusammenstellung.
        Choose("tour.lot",LotRow(innHouse));yield return 0;yield return 0;  // ↳ Stellt die ausdrücklich gewählte Hauscharge wieder her.
        Must(Ui.SlipOrigin==peaLabel&&Ui.TourMatches(houseAsk,1)&&innShown.SequenceEqual(ValleyStore.Encode(V)),"Ursprüngliche Charge ohne Buchung wiedergewählt");  // ↳ Der anschließende Versand behält Empfänger, Preis und Menge.
        GD.Print("OK FRACHTSORTE 3D · Gasthausbrief, zwei Erbsenlinien, Mischwahl ohne Sortenangabe und unveränderter Ladeschein");  // ↳ Meldet nur die tatsächlich geprüfte Auswahl.
        Hit("Dorfrunde starten");yield return 0;  // ↳ Die gewählte Hauscharge ist bereits für die Abholung eingeplant.
        Must(Ui.PendingLoss is {Day:10,Additional:1}&&V.Trip==null&&innShown.SequenceEqual(ValleyStore.Encode(V)),"Vertragslücke vor Gasthausfahrt ungebucht");  // ↳ Noch kein Auftrag und kein Geldfluss.
        Hit("Trotz Lücke beauftragen");yield return 0;  // ↳ Erst diese Bestätigung startet den Weg.
        for(int i=0;i<5000&&V.Trip is {Loaded:false};i++)V.Advance(.05);  // ↳ Mit echter Last zwischen Haus und Gasthaus sichern.
        Must(V.Trip is {Loaded:true} innTrip&&innTrip.Lines.SequenceEqual(innPlan.Lines)&&V.F.Money==innCash&&V.S.People[innBuyer].Wallet==innWallet&&V.InnLetters.Single().Days==0,"Nur reserviert und noch nicht bezahlt");  // ↳ Person, Menge, Einzelcharge und Preis je Zeile prüfen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Nach dem Laden die tatsächliche Haustürübergabe abwarten.
        Must(V.Trip==null&&V.FindLot(innHouse)==null&&V.FindLot(innCold)?.Store==innDepot&&V.FindLot(innOther)?.Line==altPea.Id&&  // ↳ Nur der bestätigte Hausposten verlässt das Lager.
            V.InnLetters.Single() is {FirstDay:8,SecondDay:0}&&V.F.Money==innCash+innPlan.Value&&V.S.People[innBuyer].Wallet==innWallet-innPlan.Value,"Genau eine Bezahlung am Gasthaus");  // ↳ Kein Zusatzerlös durch den Brief oder das Laden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Erneut laden und dieselbe Einladung am Liefertag öffnen.
        foreach(int frame in Page())yield return frame;Hit("Gasthausbriefe");yield return 0;  // ↳ Der kalte Posten allein berechtigt heute zu keiner weiteren Brieffahrt.
        Must(!Ui.HasAction("Gasthausfahrt")&&V.InnRoutes(pea.Id).Count==0&&V.F.Money==innCash+innPlan.Value&&V.S.People[innBuyer].Wallet==innWallet-innPlan.Value,"Kein doppelter Erlös nach Wiederaufnahme");  // ↳ Die Zahlung bleibt einmalig.
        GD.Print("OK GASTHAUSWAHL 3D · zwei Chargen, fremde Linie ausgeschlossen, Kühlzelle, Vertrag, neue Wahl, Laden und eine Zahlung");  // ↳ Den zusätzlichen Bedienweg separat ausweisen.
        LoadWorld(ValleyStore.Decode(invitationCopy));V.F.Money=520;Night();yield return 0;  // ↳ Beginnt eine getrennte Gegenprobe mit derselben angenommenen Einladung.
        int pairId=Put("pea",1,line:pea.Id);  // ↳ Legt einen Posten der im Brief genannten Linie an.
        V.S.Lots[^1]=V.S.Lots[^1] with{N=2};V.F.Bag["pea"][1]++;  // ↳ Stellt zwei statt einer Erbse derselben Charge für die Mengenprobe bereit.
        Must(V.Hire().Ok&&V.BuyBarrow().Ok&&V.LoadLimit>V.TransportLimit(true),"Schicht und verschiedene Traglasten");  // ↳ Ermöglicht den echten Fahrerwechsel mit und ohne Schubkarre.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Prüft die Testcharge und beide Transportmöglichkeiten beim Laden.
        var onePea=new Shipment(0,Valley.Village,1,Lot:pairId,Mask:innMask);  // ↳ Verlangt weiterhin ein Stück an genau den Gasthof.
        int hand=V.TransportLimit(true),cart=V.LoadLimit;  // ↳ Vergleicht die jeweils gültigen Grenzen ohne feste Annahme über den Korb.
        Must(V.InnRoutes(pea.Id).Single()==onePea&&V.PlanFreight(onePea with{Staff=true,Limit=2}).Count==2,"Zweite Erbse wäre lieferbar");  // ↳ Ein fehlender Käufer darf das Überschreiten der Wunschmenge nicht verdecken.
        foreach(int frame in Page())yield return frame;Hit("Gasthausbriefe");yield return 0;  // ↳ Öffnet den Brief im normalen Spiel.
        var beforeSwitch=ValleyStore.Encode(V);Hit("Gasthausfahrt");yield return 0;yield return 0;  // ↳ Übernimmt die Einzelmenge auf den Ladeschein.
        void AmountShown(Shipment expected,int count){  // ↳ Prüft die sichtbare Obergrenze und alle Optionen auch bei gesperrter Fahrt.
            int visible=(int)Ui.Widget<HSlider>("tour.limit").Value;  // ↳ Liest den Regler der aktuellen Tour.
            Must(visible==expected.Limit&&Ui.Widget<OptionButton>("tour.who").Selected==(expected.Staff?1:0)&&Ui.TourMatches(expected,count),  // ↳ Vergleicht Fahrer, Menge, Charge, Zielmaske und tatsächlich geplante Stückzahl.
                $"Gasthaus · Limit {expected.Limit}, angezeigt {visible}, Maske {expected.Mask}, Charge {expected.Lot}, Ladung {count}");  // ↳ Meldet insbesondere eine ungewollte Erhöhung auf die Traglast.
        }  // ↳ Ende des Abgleichs mit dem sichtbaren Entwurf.
        AmountShown(onePea,1);  // ↳ Der Gasthausbrief beginnt mit einer einzelnen Erbse.
        Choose("tour.who",1);yield return 0;yield return 0;AmountShown(onePea with{Staff=true},1);  // ↳ Mira erhält denselben Auftrag ohne zweite Erbse.
        Choose("tour.who",0);yield return 0;yield return 0;AmountShown(onePea,1);  // ↳ Auch die Schubkarre vergrößert die ausgewählte Lieferung nicht.
        Must(beforeSwitch.SequenceEqual(ValleyStore.Encode(V))&&V.Send(V.PlanFreight(onePea)).Ok,"Vorschau unverändert, eine Erbse anschließend vorgemerkt");  // ↳ Belegt die Tour vor einer zweiten Fahrerwahl.
        var duringSwitch=ValleyStore.Encode(V);  // ↳ Bewahrt den echten offenen Auftrag für den Vergleich.
        Choose("tour.who",1);yield return 0;yield return 0;AmountShown(onePea with{Staff=true},0);  // ↳ Die aktive Lieferung blockiert die zweite Fahrt, nicht die Anzeige der richtigen Menge.
        Must(!Ui.HasAction("Dorfrunde starten")&&duringSwitch.SequenceEqual(ValleyStore.Encode(V)),"Keine zweite Reservierung beim Wechsel");  // ↳ Schließt auch eine Umbuchung des ersten Auftrags aus.
        V.Cancel();yield return 0;yield return 0;AmountShown(onePea with{Staff=true},1);  // ↳ Der Abbruch gibt die unveränderte Vorschau wieder frei.
        Choose("tour.lot",0);yield return 0;yield return 0;  // ↳ Schaltet für die Gegenprobe bewusst auf automatische Mischung.
        Choose("tour.who",0);yield return 0;yield return 0;  // ↳ Ohne feste Charge gilt weiterhin die gewählte kleinere Menge.
        var mixedPeas=onePea with{Lot=0};AmountShown(mixedPeas,1);  // ↳ Die Empfängermaske bleibt unverändert.
        Ui.Widget<HSlider>("tour.limit").Value=hand+1;yield return 0;yield return 0;  // ↳ Wählt unterhalb der Schubkarrengrenze mehr als Mira tragen kann.
        Choose("tour.who",1);yield return 0;yield return 0;  // ↳ Begrenzt die Menge für Mira auf ihre tatsächliche Traglast.
        Must(Ui.Widget<HSlider>("tour.limit").Value==hand,"Wunschmenge auf Miras Traglast begrenzt");  // ↳ Verhindert eine unzulässige Menge.
        Choose("tour.who",0);yield return 0;yield return 0;  // ↳ Holt den unveränderten Mengenwunsch der Schubkarre zurück.
        Must(Ui.Widget<HSlider>("tour.limit").Value==hand+1,"Vorige Wunschmenge statt voller Schubkarre");  // ↳ Die gekürzte Wahl bleibt von einer Vollbeladung unterscheidbar.
        Choose("tour.who",1);yield return 0;yield return 0;Ui.Widget<HSlider>("tour.limit").Value=1;yield return 0;yield return 0;  // ↳ Eine neue Wahl bei Mira ersetzt die vorübergehend gekürzte Menge.
        Choose("tour.who",0);yield return 0;yield return 0;AmountShown(mixedPeas,1);  // ↳ Holt den überholten Wunsch nicht wieder hervor.
        Ui.Widget<HSlider>("tour.limit").Value=cart;yield return 0;yield return 0;  // ↳ Aktiviert die volle automatische Ladung für den Gegenweg.
        Choose("tour.who",1);yield return 0;yield return 0;Must(Ui.Widget<HSlider>("tour.limit").Value==hand,"Volle Traglast bei Mira");  // ↳ Passt den unbeschränkten Entwurf der kleineren Tragehilfe an.
        Choose("tour.who",0);yield return 0;yield return 0;Must(Ui.Widget<HSlider>("tour.limit").Value==cart,"Volle Traglast bei Rückwechsel");  // ↳ Erhält die bisherige Vollauslastung der automatischen Tour.
        GD.Print($"OK GASTHAUSMENGE 3D · eine von zwei Erbsen, Maske {innMask}, Fahrerwechsel mit und ohne Sperre, Wunschmenge und volle Traglast");  // ↳ Meldet nur die geprüfte Planung und den abgebrochenen Auftrag.
        LoadWorld(ValleyStore.Decode(invitationCopy));Open("");yield return 0;  // ↳ Den bisherigen Ablauf mit zwei Liefertagen und Speisekarte unverändert fortführen.
        while(V.F.Day<14)Night();  // ↳ Diese Kopie erreicht den letzten Tag noch ohne eine einzige Lieferung.
        var finalInn=V.S.Sites.Single(b=>b.Kind=="inn");Inspect(finalInn.Id,true);yield return 0;  // ↳ Die Speisekarte kann allein mit dem heutigen Tag nicht mehr entstehen.
        Must(Ui.ControlTip("Gasthausbrief vor Ort").Contains("zu spät"),"Letzter Tag ohne erste Lieferung am Gebäude");  // ↳ Der Eingang darf keinen späteren Liefertag versprechen.
        Hit("Gasthausbrief vor Ort");yield return 0;  // ↳ Auch ohne Erbsen im Lager zum Brief gelangen.
        Must(Ui.InnHint.Contains("zu spät")&&V.InnMenu().Count()==0,"Brief ohne unmögliche Aussicht auf das Gericht");  // ↳ Die Tagesgrenze gilt vor der freien Verkaufsentscheidung.
        Open("");Night();Inspect(finalInn.Id,true);yield return 0;  // ↳ Am Folgetag ist die freiwillige Einladung abgelaufen.
        Must(!Ui.HasAction("Gasthausbrief vor Ort")&&!Ui.HasAction("Speisekarte"),"Keine erneute Anfrage nach verpasster Frist");  // ↳ Weder Menü noch Aufforderung erfinden.
        LoadWorld(ValleyStore.Decode(invitationCopy));Open("");yield return 0;  // ↳ Für beide echten Liefertage den angenommenen Brief wiederherstellen.
        for(int visit=0;visit<2;visit++){  // ↳ Die zweite Fahrt folgt nach einer echten Nacht.
            if(visit>0)Night();  // ↳ Ein neuer Spieltag öffnet die nächste Gelegenheit.
            int parcel=Put("pea",1,line:pea.Id);var proposal=V.InnRoute(pea.Id)!;  // ↳ Eine passende Ernte zwischen den übrigen Waren im Haus.
            Must(proposal.Lot==parcel&&V.FindLot(premium)!=null,"Nur die eigene Linie zum Gasthaus");  // ↳ Die stärkere Erbse wird nicht automatisch ausgetauscht.
            var atDoor=ValleyStore.Encode(V);Inspect(V.S.Sites.Single(b=>b.Kind=="inn").Id,true);yield return 0;  // ↳ In beiden Fällen den Weg direkt vom Gasthaus aus beginnen.
            Must(Ui.HasAction("Gasthausbrief vor Ort")&&!Ui.HasAction("Speisekarte")&&Ui.ControlTip("Gasthausbrief vor Ort").Contains($"Linie {pea.Id}"),"Eigene Sorte vor den beiden Liefertagen");  // ↳ Die Speisekarte darf nicht vorweggenommen werden.
            Ui.AuditPremium();Hit("Gasthausbrief vor Ort");yield return 0;  // ↳ Öffnet die ausgewählte Einladung ohne Zusage oder Verkauf.
            Must(Ui.InnBatch==parcel&&atDoor.SequenceEqual(ValleyStore.Encode(V)),"Richtige Charge über den Eingang, Hof unverändert");  // ↳ Die ursprüngliche Fortsetzung prüft die tatsächliche Übergabe.
            Hit("Gasthausfahrt");yield return 0;Ui.AuditPremium();  // ↳ Der Brief führt nur zur regulären Vorschau.
            var delivery=V.PlanFreight(proposal);cash=V.F.Money;  // ↳ Die tatsächliche Zahlung wird mit dem angebotenen Preis verglichen.
            Must(Panel=="freight"&&Ui.TourMatches(proposal,1)&&V.Trip==null&&V.InnLetters.Single().Days==visit,"Ladeschein ohne Fortschritt");  // ↳ Keine Übergabe durch bloßes Öffnen.
            Hit("Dorfrunde starten");yield return 0;Drain();  // ↳ Erst die Ankunft verbucht die Ernte und den Liefertag.
            Must(V.InnLetters.Single().Days==visit+1&&V.F.Money==cash+delivery.Value&&V.FindLot(parcel)==null,"Ein Liefertag und genau ein Erlös");  // ↳ Die Einladung zahlt keinen weiteren Betrag.
            foreach(int frame in Page())yield return frame;Hit("Gasthausbriefe");yield return 0;  // ↳ Die aktualisierte Einladung erneut lesen.
            Must(!Ui.HasAction("Gasthausfahrt"),"Keine zweite Fahrt für denselben Tag");Ui.AuditPremium();Open("");yield return 0;  // ↳ Die gewöhnliche Dorfrunde bleibt weiterhin erreichbar.
        }  // ↳ Ende der beiden echten Übergaben.
        GD.Print("OK GASTHAUSFAHRT 3D · Brief, Chargenwahl, Ladeschein und zwei echte Lieferungen an verschiedenen Tagen");  // ↳ Belegt den vollständigen Weg durch beide Fenster.
        var tavern=V.S.Sites.Single(b=>b.Kind=="inn");Inspect(tavern.Id,true);yield return 0;  // ↳ Die Speisekarte wird direkt am vorhandenen Gasthaus aufgerufen.
        Must(Ui.HasAction("Speisekarte")&&!Ui.HasAction("Gasthausbrief vor Ort"),"Speisekarte am Gasthaus");Ui.AuditPremium();Hit("Speisekarte");yield return 0;  // ↳ Öffnet die echte Kartenansicht.
        Must(Ui.InnDish=="Erbsensuppe aus deiner Sorte Talperle","Sortenname am zweiten Liefertag");Ui.AuditPremium();Shot("speisekarte");  // ↳ Belegt die sichtbare Suppe mit der gelieferten Linie.
        Must(!Ui.HasAction("Sortenwunsch")&&!V.InnLetters.Single().RepeatOpen(V.F),"Im Abschlussjahr noch kein Folgewunsch");  // ↳ Verlangt zuerst den Jahreswechsel.
        Hit("Karte Brief");yield return 0;Hit("Brief Speisekarte");yield return 0;Hit("Karte Gasthaus");yield return 0;  // ↳ Die Rückkehr bleibt zwischen Haus, Brief und Gericht erhalten.
        Open("");while(V.F.Day<29)Night();yield return 0;  // ↳ Die Einladung ist längst abgelaufen, die Speisekarte bleibt.
        var reminder=Notes("Speisekarte · ").Single();Ui.OpenChronicle(reminder);yield return 0;  // ↳ Der einmalige Gruß führt unmittelbar zum richtigen Gericht.
        Must(Ui.InnDish=="Erbsensuppe aus deiner Sorte Talperle"&&reminder.Count==1,"Karte im folgenden Frühjahr");  // ↳ Eine Wiederholung des Schautags ist nicht erforderlich.
        Hit("Karte Zuchtbuch");yield return 0;Must(Ui.SeedBankView.Line==pea.Id,"Karte führt zur richtigen Linie");  // ↳ Der Name auf der Karte verweist auf die ursprüngliche Hofsorte.
        GD.Print("OK SPEISEKARTE 3D · vom Gasthaus zur Suppe, Brief und zurück, Frühlingsgruß und Zuchtbuch der Hofsorte");  // ↳ Die Oberfläche setzt den dauerhaften Erfolg in einen erreichbaren Spielweg um.
        Open("");var wishBase=ValleyStore.Encode(V);int wishFont=Desk.Text;  // ↳ Die weiteren Schauproben behalten ihre unveränderte Ausgangslage.
        try{  // ↳ Prüft nur den freiwilligen Folgeweg mit vergrößerter Schrift.
            Desk.Text=120;Inspect(tavern.Id,true);yield return 0;Hit("Speisekarte");yield return 0;  // ↳ Öffnet das Gericht auch unabhängig von der Jahresmeldung.
            Must(Ui.InnWish=="Sortenwunsch bis Tag 42"&&V.InnLetters.Single().RepeatOpen(V.F)&&Ui.HasAction("Sortenwunsch"),"Frühjahr und Sommer des zweiten Jahres");Ui.AuditPremium();  // ↳ Zwei Jahreszeiten mit jeweils sieben Tagen stehen zur Verfügung.
            Hit("Sortenwunsch");yield return 0;Ui.AuditPremium();  // ↳ Öffnet die Auswahl ohne Zusage.
            Must(Ui.InnBatch==0&&!Ui.HasAction("Gasthausfahrt")&&V.RepeatRoutes(pea.Id).Count==0,"Keine Fahrt ohne freie Erbsen der Sorte");  // ↳ Das alte Gericht ersetzt keine Ware.
            Hit("Wunsch Speisekarte");yield return 0;  // ↳ Der Rückweg muss dasselbe Gericht zeigen.
            Must(Ui.VisibleMealLine==pea.Id&&V.Deal==null&&V.Trip==null&&V.InnLetters.Single().RepeatDay==0,"Keine Verpflichtung nach einem Blick auf den Wunsch");  // ↳ Trennt die freiwillige Lieferung vom Hausvertrag.
            Open("");Must(V.SignDeal(V.DealQuote("pea")).Ok,"Unabhängigen Erbsenvertrag vereinbaren");Night();  // ↳ Die erste Abholung fällt auf Tag 32.
            int earlyLot=Put("pea",1,age:1,line:pea.Id),freshLot=Put("pea",1,line:pea.Id);  // ↳ Nur der jüngere Posten hält bis zum Vertragsabend.
            var wishAsk=new Shipment(0,Valley.Village,1,Lot:freshLot,Mask:innMask);  // ↳ Genau eine frische Erbse für das tatsächliche Gasthaus.
            foreach(var frame in WishEstimate(innBuyer,wishAsk,"Sortenwunsch bis Tag 42"))yield return frame;  // ↳ Die Folgeanfrage bleibt auf das richtige Jahr und die verlangte Linie beschränkt.
            var wishPlan=V.PlanFreight(wishAsk);string wishRisk=V.FreightDealNote(wishPlan);  // ↳ Bestimmt Preis und Deckungsverlust vor der Fahrt aus dem Kern.
            Must(wishPlan.CanStart&&wishPlan.Value>0&&wishRisk.Contains("Tag 32"),"Bezahlbare Folgelieferung mit Vertragsrisiko");  // ↳ Schließt einen wirkungslosen Vergleich aus.
            Inspect(tavern.Id,true);yield return 0;Hit("Speisekarte");yield return 0;Hit("Sortenwunsch");yield return 0;  // ↳ Öffnet den Wunsch mit beiden verfügbaren Posten neu.
            var wishBefore=ValleyStore.Encode(V);  // ↳ Prüft die gesamte Auswahl bis zur endgültigen Freigabe auf Nebenwirkungen.
            Must(Ui.InnBatches.Count==2&&Ui.InnBatch==earlyLot&&Ui.InnContract=="","Zuerst die früher ablaufende Ernte");Ui.AuditPremium();  // ↳ Die ältere Charge gefährdet die Abholung nicht.
            Hit("Gasthaus nächste Charge");yield return 0;Ui.AuditPremium();  // ↳ Wechselt ausdrücklich zur vertragsrelevanten Ernte.
            Must(Ui.InnBatch==freshLot&&Ui.InnContract==wishRisk,"Deckung des Hausvertrags vor der Wahl sichtbar");  // ↳ Verlangt den exakten Hinweis der echten Dorfrunde.
            Hit("Gasthaus vorige Charge");yield return 0;Must(Ui.InnBatch==earlyLot&&Ui.InnContract=="","Warnung gehört zur gewählten Charge");  // ↳ Beim Zurückblättern bleibt kein fremder Hinweis stehen.
            Hit("Gasthaus nächste Charge");yield return 0;Hit("Gasthausfahrt");yield return 0;  // ↳ Übernimmt die Auswahl zunächst nur auf den Ladeschein.
            Must(Panel=="freight"&&Ui.TourMatches(wishAsk,1)&&V.Trip==null&&wishBefore.SequenceEqual(ValleyStore.Encode(V)),"Ladeschein ohne automatische Fahrt");  // ↳ Bis zur Bestätigung ist noch nichts reserviert.
            decimal wishMoney=V.F.Money,wishWallet=V.S.People[innBuyer].Wallet;  // ↳ Bilanziert beide Seiten der Übergabe unabhängig.
            Hit("Dorfrunde starten");yield return 0;  // ↳ Auch im zweiten Jahr muss die Freigabe zur gewählten frischen Erbse passen.
            Must(Ui.PendingLoss is {Day:32,Additional:1}&&V.Trip==null&&wishBefore.SequenceEqual(ValleyStore.Encode(V)),"Keine Reservierung vor der Bestätigung für Tag 32");  // ↳ Die früh verfallende Ernte ersetzt keine spätere Abholung.
            Ui.AuditPremium();Hit("Ware behalten");yield return 0;yield return 0;  // ↳ Der Abbruch lässt sich am selben Ladeschein prüfen.
            Must(Ui.PendingLoss==null&&Ui.TourMatches(wishAsk,1)&&wishBefore.SequenceEqual(ValleyStore.Encode(V)),"Abgebrochene Freigabe erhält Charge und Guthaben");  // ↳ Keine automatische Ausweichfahrt.
            Hit("Dorfrunde starten");yield return 0;Hit("Trotz Lücke beauftragen");yield return 0;Drain();  // ↳ Ausschließlich die zweite ausdrückliche Entscheidung führt zur Zahlung.
            Must(V.FindLot(freshLot)==null&&V.FindLot(earlyLot)!=null&&V.F.Money==wishMoney+wishPlan.Value&&V.S.People[innBuyer].Wallet==wishWallet-wishPlan.Value,"Nur die gewählte Erbse einmal bezahlt");  // ↳ Weder die andere Charge noch ein fiktiver Bonus zählen.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Das erledigte Anliegen muss ohne erneute Meldung bestehen bleiben.
            Inspect(tavern.Id,true);yield return 0;Hit("Speisekarte");yield return 0;Ui.AuditPremium();  // ↳ Erneut vom Gebäude aus lesen.
            Must(V.InnLetters.Single() is {FirstDay:7,SecondDay:8,RepeatDay:30}&&Ui.InnWish=="Sortenwunsch erfüllt an Tag 30"&&  // ↳ Die beiden ursprünglichen Liefertage bleiben erhalten.
                !Ui.HasAction("Sortenwunsch")&&V.RepeatRoutes(pea.Id).Count==0,"Trotz Restware kein zweiter Sortenwunsch nach Laden");  // ↳ Die abgeschlossene Lieferung erscheint nur noch als Hinweis.
        }finally{Desk.Text=wishFont;}  // ↳ Die nachfolgenden Ansichten erhalten ihre bisherige Schriftgröße.
        LoadWorld(ValleyStore.Decode(wishBase));yield return 0;  // ↳ Der ursprüngliche Hof setzt seine zweite Dorfschau ohne den Probevertrag fort.
        GD.Print("OK SORTENPREIS 3D · Haushaltsbuch, andere Linie, Käuferwechsel, Kühlware, Folgewunsch und Ladeschein ohne Buchung");  // ↳ Erst nach beiden kontrollierten Preiswegen bestätigen.
        GD.Print("OK SORTENWUNSCH 3D · Folgejahr, Frist, fehlende Ware, Chargenwechsel, Vertragswarnung, Ladeschein und eine bezahlte Erbse nach Laden bei 120 % Schrift");  // ↳ Belegt den freiwilligen Weg über die Speisekarte.
        Open("");while(V.F.Day<35)Night();  // ↳ Prüft den dauerhaften Weg unabhängig von der einmaligen Meldung.
        Must(V.NameLine(pea.Id,"Talgold").Ok,"Erste Sorte nach dem Abschluss umbenannt");  // ↳ Der historische Name wird wieder frei.
        var secondBank=V.Diary.Bank!;  // ↳ Verwendet die seit dem Laden gültige Saatgutbank.
        var secondPea=new Strain{Id=secondBank.Next+1,Crop="pea",Genes=Genome.With(genes,Genome.TraitLoci,0),Dam=secondBank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Eine zweite Testlinie bekommt den früheren Namen der ersten.
        secondBank.Next+=2;secondBank.Lines.Add(secondPea);secondBank.Bred++;secondBank.Stable++;  // ↳ Beide Hofsorten besitzen verschiedene Kennungen.
        Must(V.NameLine(secondPea.Id,"Talperle").Ok&&V.EnterShow("frucht",Put("pea",1,line:secondPea.Id)).Ok,"Zweite gleichnamige Schauernte");  // ↳ Erst die echte Schau erzeugt den zweiten Brief.
        foreach(string crop in new[]{"carrot","lettuce","lavender","berry"})Must(V.EnterShow(ShowBook.ClassOf(crop)!.Key,Put(crop,1)).Ok,"Weitere Schauklasse "+crop);  // ↳ Die ältere Suppe liegt sicher hinter der ersten Seite.
        var pendingMeal=ValleyStore.Encode(V);Inspect(tavern.Id,true);yield return 0;  // ↳ Eine weitere gleichnamige Linie ist noch nicht angenommen.
        Must(Ui.HasAction("Speisekarte")&&Ui.HasAction("Gasthausbrief vor Ort")&&Ui.ControlTip("Gasthausbrief vor Ort").Contains($"Linie {secondPea.Id}"),"Altes Gericht und neuer Brief nebeneinander");  // ↳ Hier zählt die Liniennummer, nicht der gemeinsame Name.
        Ui.AuditPremium();Hit("Gasthausbrief vor Ort");yield return 0;  // ↳ Der neue Brief muss neben dem alten Gericht erreichbar bleiben.
        Must(Ui.HasAction("Einladung annehmen")&&pendingMeal.SequenceEqual(ValleyStore.Encode(V)),"Entscheidung bleibt frei");  // ↳ Der Aufruf allein ist keine Annahme.
        Open("");yield return 0;  // ↳ Schließen verändert den ausstehenden Brief nicht.
        GD.Print("OK GASTHAUSTÜR 3D · zwei Liefertage am Gebäude, Speisekarte und offener Brief mit gleichem Sortennamen");  // ↳ Belegt beide Wege zum Gasthaus.
        Must(V.AnswerInn(V.PreviewInn(secondPea.Id)!,true).Ok,"Zweiter Brief angenommen");  // ↳ Beide Gerichte entstehen auf dem gewöhnlichen Lieferweg.
        for(int visit=0;visit<2;visit++){  // ↳ Je eine bezahlte Fahrt an zwei Tagen.
            if(visit==1)Night();Put("pea",1,line:secondPea.Id);  // ↳ Nutzt nur Ware der zweiten Linie.
            Must(V.Send(V.PlanFreight(V.InnRoute(secondPea.Id)!)).Ok,"Zweite Linie zum Gasthaus");Drain();  // ↳ Wartet auf die tatsächliche Buchung.
        }  // ↳ Ende der beiden Lieferungen.
        for(int i=0;i<81;i++)V.AddNotice($"Weitere Hofmeldung {i}",BulletinKind.Farm,read:true);  // ↳ Verdrängt den Gruß aus der begrenzten Liste mit unterscheidbaren Testmeldungen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Der Rückweg muss ohne vorherige Fensterdaten funktionieren.
        Must(Notes("Speisekarte · ").Length==0&&V.InnMenu().Count()==2&&V.InnMenu().Select(m=>m.Dish).Distinct().Count()==1,"Zwei identische Titel ohne Gruß");  // ↳ Der Name allein würde zum falschen Gericht führen.
        var menuBefore=ValleyStore.Encode(V);string firstDish="Chronik Gericht "+pea.Id;  // ↳ Der reine Seitenwechsel darf keine Buchungen auslösen.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Chronik");yield return 0;  // ↳ Nutzt den normalen Zugang statt eines Aufrufs über die Meldung.
        var menuRows=V.ChronicleLines().ToList();int oldPage=menuRows.FindIndex(row=>row.InnLine==pea.Id)/7;  // ↳ Ermittelt die richtige Seite unabhängig von der Zahl der Auszeichnungen.
        Must(oldPage>0&&!Ui.HasAction(firstDish),"Erstes Gericht liegt weiter hinten");  // ↳ Eine Rückkehr auf Seite eins wäre ein Fehler.
        for(int i=0;i<oldPage;i++){Hit($"{menuRows.Count} Einträge weiter");yield return 0;}  // ↳ Blättert bis zur tatsächlichen Zeile.
        Ui.AuditPremium();Hit(firstDish);yield return 0;  // ↳ Wählt die ältere Suppe trotz desselben Titels.
        Must(Ui.VisibleMealLine==pea.Id&&Ui.HasAction("Karte Chronik"),"Ältere Linie auf der Speisekarte");Ui.AuditPremium();  // ↳ Die Kennung entscheidet.
        Hit("Speisekarte zurück");yield return 0;Must(Ui.VisibleMealLine==secondPea.Id,"Neueres gleichnamiges Gericht");  // ↳ Die Rückkehr gehört weiterhin der ersten Wahl.
        Hit("Karte Chronik");yield return 0;Must(Ui.ChronicleView.Tab==1&&Ui.HasAction(firstDish),"Rückkehr auf die ursprüngliche Seite");  // ↳ Die gewählte Zeile ist wieder sichtbar.
        Choose("chronicle.year",1);yield return 0;  // ↳ Trennt das erste vom zweiten Hofjahr.
        var menuField=Ui.Widget<LineEdit>("chronicle.find");menuField.Text="Talperle";menuField.EmitSignal(LineEdit.SignalName.TextChanged,menuField.Text);yield return 0;  // ↳ Sucht nach dem historischen Namen.
        Hit(firstDish);yield return 0;Hit("Karte Brief");yield return 0;Hit("Karte Chronik");yield return 0;  // ↳ Auch der Umweg über den Brief erhält die Auswahl.
        Must(Ui.ChronicleView is {Tab:1,Year:1}&&Ui.Widget<LineEdit>("chronicle.find").Text=="Talperle"&&Ui.HasAction(firstDish)&&!Ui.HasAction("Chronik Gericht "+secondPea.Id),"Jahr und Suche erhalten");  // ↳ Kein Sprung zur anderen Sorte.
        Must(menuBefore.SequenceEqual(ValleyStore.Encode(V)),"Chronik und Speisekarte sind buchungsfrei");  // ↳ Ebenfalls keine weitere Einladung oder Meldung.
        GD.Print("OK CHRONIKGERICHT 3D · Zwei gleichnamige Gerichte, ältere Zeile nach Laden ohne Gruß, Rückweg mit Seite, Jahr und Suche");  // ↳ Belegt den Weg aus der Hofchronik.
        Open("");Store=primary;Slot=slot;  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von ShowChecks
    // BP-094.20 · Urteile der Jury: Nach dem Einreichen steht unter der Wertung ein Absatz der Jury aus Befund und Urteil.
    // Die Probe reicht am ersten Schautag in allen sieben Klassen über die Seite ein. Der Absatz kommt aus dem Kern, das
    // Lesen bucht nichts, nach dem Laden steht derselbe Absatz da, und jeder mögliche Absatz passt in drei Zeilen.
    public IEnumerable<int> JuryChecks(){  // ↳ Probe der Urteile auf der Schauseite
        phase="Jury";  // ↳ Name des Abschnitts in den Meldungen
        var farm=Valley.Create(263);farm.F.Options.Length=7;LoadWorld(farm);Open("");yield return 0;  // ↳ Hof mit siebentägigen Jahreszeiten wie in der Schauprobe
        while(V.F.Day<7)Must(V.Finish().Ok,"Tag bis zur Frühjahrsschau");  // ↳ Bis zum ersten Schautag
        Must(V.ShowToday,"Schautag");  // ↳ Heute nimmt die Jury Stücke an
        (string K,int Grade,int Age)[] stock=[("carrot",2,0),("lettuce",1,1),("tomato",0,0),("lavender",0,6),("apple",1,0),("egg",2,0),("jam",1,0)];  // ↳ Je Klasse ein Stück, verschieden in Güte und Frische
        foreach(var (k,grade,age) in stock){  // ↳ Jedes Stück wie aus Ernte, Stall oder Küche
            int id=V.F.Next++,born=V.F.Day-age;var good=Valley.Content.Goods[k];  // ↳ Nummer, Tag der Ernte und Ware
            List<Ingredient>? inputs=Valley.Content.Recipe(k)?Enumerable.Range(0,good.Count).Select(_=>new Ingredient(id-1,1,good.Input,grade,1,born,null)).ToList():null;  // ↳ Ein Glas trägt seine Zutaten
            V.F.Bag[k][grade]++;V.S.Lots.Add(new Lot(id,k,grade,1,born,born+Valley.ShelfLife(k)-1){Source=1,Inputs=inputs});  // ↳ Bestand und Warenbuch mit lückenloser Herkunft
        }  // ↳ Ende des Lagers
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;  // ↳ Der Weg des Spielers zur Schauseite
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");  // ↳ Schauseite offen
        Dictionary<string,string> shown=[];List<string> medals=[];  // ↳ Gezeigte Urteile je Klasse und ihre Medaillen
        foreach(var c in ShowBook.Classes){  // ↳ Jede Klasse über die Seite einreichen
            Hit("Schauklasse "+c.Key);yield return 0;  // ↳ Klasse wählen
            Must(Ui.JuryText=="","Urteil vor dem Einreichen in "+c.Name);  // ↳ Ohne Abgabe gibt es kein Urteil
            var best=V.ShowCandidates(c.Key)[0];  // ↳ Das empfohlene Stück
            Must(best.Ready,"Freie Ware in "+c.Name);  // ↳ Am Schautag frei
            Hit("Einreichen "+best.Lot.K);yield return 0;yield return 0;  // ↳ Einreichen und die Wertung zeichnen lassen
            Must(V.EnteredToday(c.Key) is {} judged&&Ui.JuryText!=""&&Ui.JuryText==V.JuryVerdict(judged),"Urteil in "+c.Name+" · "+Ui.JuryText);  // ↳ Der gezeigte Absatz ist der des Kerns
            Must(Ui.Rows("„"+Ui.JuryText+"“",438,15).Count<=3,"Urteil länger als drei Zeilen in "+c.Name);  // ↳ Ohne Auslassung
            Ui.AuditPremium();  // ↳ Keine Überlagerung mit Wertung, Hinweis und Schausiegeln
            shown[c.Key]=Ui.JuryText;medals.Add(ShowBook.Medals[V.ShowScoreOf(V.EnteredToday(c.Key)!).Medal]);  // ↳ Für den Vergleich nach dem Laden
        }  // ↳ Ende der Klassen
        var before=ValleyStore.Encode(V);  // ↳ Spielstand nach den Abgaben
        foreach(var c in ShowBook.Classes){Hit("Schauklasse "+c.Key);yield return 0;Must(Ui.JuryText==shown[c.Key],"Urteil wechselt beim Blättern in "+c.Name);}  // ↳ Dasselbe Urteil bei jedem Besuch
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Lesen der Urteile ändert den Spielstand");  // ↳ Keine Buchung, kein Zufallszug
        LoadWorld(ValleyStore.Decode(before));yield return 0;  // ↳ Speichern und Laden
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;  // ↳ Wieder zur Schauseite
        foreach(var c in ShowBook.Classes){Hit("Schauklasse "+c.Key);yield return 0;Must(Ui.JuryText==shown[c.Key],"Urteil nach dem Laden in "+c.Name);}  // ↳ Derselbe Absatz nach dem Laden
        // Jeder mögliche Absatz: jede Ware jeder Klasse mit jeder erreichbaren Wertung, alle Paare aus Befund und Urteil.
        HashSet<string> paragraphs=[];  // ↳ Verschiedene Absätze
        foreach(var c in ShowBook.Classes)foreach(string k in c.Items){  // ↳ Jede Ware
            bool seasonal=Valley.Content.Goods[k].Season.Length>0;  // ↳ Saisonware nur mit Saison
            HashSet<JuryView> views=[];  // ↳ Verschiedene Ansichten der Ware
            for(int grade=0;grade<3;grade++)for(int fresh=1;fresh<=100;fresh++)foreach(bool season in seasonal?new[]{false,true}:[false])foreach(bool named in new[]{false,true})  // ↳ Güte, Frische, Saison und Sorte
                views.Add(JuryBook.View(new ShowScore(grade,fresh,season,named),seasonal));  // ↳ Was die Jury abliest
            foreach(var view in views)  // ↳ Je Ansicht alle Paare
                foreach(var (finding,_) in JuryBook.Candidates(JuryPart.Befund,k,c.Key,view))foreach(var (verdict,_) in JuryBook.Candidates(JuryPart.Urteil,k,c.Key,view))  // ↳ Befund mal Urteil
                    paragraphs.Add("„"+finding.Text+" "+JuryBook.Fill(verdict.Text,view)+"“");  // ↳ So wie die Seite ihn zeigt
        }  // ↳ Ende der Waren
        var wide=paragraphs.Where(t=>Ui.Rows(t,438,15).Count>3).ToList();  // ↳ Absätze über drei Zeilen
        Must(wide.Count==0,$"{wide.Count} Urteile länger als drei Zeilen · "+string.Join(" | ",wide.Take(3)));  // ↳ Jeder Absatz passt
        Open("");  // ↳ Fenster schließen
        GD.Print($"OK URTEILE DER JURY 3D · sieben Klassen über die Seite eingereicht ({string.Join(", ",medals)}), Absatz aus dem Kern unter der Wertung, Blättern ohne Buchung, nach dem Laden gleich, alle {paragraphs.Count} möglichen Absätze in drei Zeilen");  // ↳ Marker für das Register
    }  // ↳ Ende der Probe der Urteile
}  // ↳ Ende von Main
