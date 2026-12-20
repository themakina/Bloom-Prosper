using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Seite "Haushaltsbuch" unter Frische & Wege › Haushalte (BP-066.03). Links stehen Lohn, Ausgaben bei
// dir und im Fachmarkt und der Etat eines Haushalts für die letzten sieben Tage, rechts, was das Dorf
// heute von jeder Ware kaufen würde. Die Seite liest nur das Haushaltsbuch des Kerns und bucht nichts.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool comparingBudget;  // ↳ Wechselt zwischen Tagesliste und Vergleich, auch wenn ein anderer Haushalt gewählt wird.
    internal BudgetComparison? ShownBudget {get;private set;}  // ↳ Hält nur die zuletzt gezeichneten Werte für die Bedienprobe bereit.
    int budgetHousehold=2,demandPage,budgetRows,demandRows;  // ↳ Legt budgetHousehold, demandPage, budgetRows, demandRows vom Typ int an
    Valley? demandOf;  // ↳ Legt demandOf vom Typ Valley? an
    (int Revision,int Day,decimal Money,int Minute) demandKey;  // ↳ Legt demandKey vom Typ (int Revision,int Day,decimal Money,int… an
    IReadOnlyList<DoorDemand> demandShown=[];  // ↳ Initialisiert demandShown mit []
    (int Household,string Text,float Top) doorShown=(0,"",DoorBottom);  // ↳ Initialisiert doorShown mit (0,"",DoorBottom)
    // Preisaufschlüsselung einer Ware für den gewählten Haushalt (BP-066.05), gerechnet je Spielminute.
    string priceGood="";  // ↳ Initialisiert priceGood mit ""
    (int Household,string Good,IReadOnlyList<PricePart> Parts) priceShown=(0,"",[]);  // ↳ Initialisiert priceShown mit (0,"",[])
    Lot? priceSource;  // ↳ Nur eine reale Charge darf vom Haustürpreis auf den Ladeschein wechseln.
    Manifest? doorTrip;  // ↳ Die Einzelroute wird zusammen mit der aufgeschlüsselten Preisansicht aktualisiert.
    const int DemandLines=9,DoorBottom=712,DoorLine=19,DoorLines=3;  // ↳ Legt DemandLines, DoorBottom, DoorLine, DoorLines vom Typ int an
    // Read by the client probe: open page, chosen household, listed days and listed goods.
    internal (bool Open,int Household,int Days,int Goods) BudgetView=>(App.Panel=="freight"&&routePage==11,budgetHousehold,budgetRows,demandRows);  // ↳ BudgetView liefert (App.Panel=="freight"&&routePage==11…
    internal int FreightMask=>draft.Mask;  // ↳ FreightMask liefert draft.Mask
    internal (string Good,int Household,int Lines,decimal Sum) PriceView=>priceGood==""||!BudgetView.Open?("",0,0,0):  // ↳ PriceView liefert je nach priceGood==""||!BudgetVie… entweder ("",0,0,0) oder (priceShown.Good…
        (priceShown.Good,priceShown.Household,priceShown.Parts.Count,priceShown.Parts.Sum(x=>x.Amount));  // ↳ Ergänzt die Deklaration von PriceView

    void OpenBudget(int household=0){  // ↳ Definiert die Aktion OpenBudget
        priceGood="";  // ↳ Ein neu geöffnetes Buch beginnt ohne Warenauswahl des letzten Besuchs.
        if(household is >=2 and <=5)budgetHousehold=household;  // ↳ Setzt budgetHousehold auf household, falls household is >=2 and <=5
        comparingBudget=false;  // ↳ Jeder neue Einstieg beginnt mit den einzelnen Buchungstagen.
        demandPage=0;  // ↳ Setzt demandPage auf 0
        if(App.Panel=="freight")FreightTab(11);else OpenFreight(11);  // ↳ Ruft FreightTab mit 11 auf, falls App.Panel=="freight"
    }  // ↳ Ende von OpenBudget
    // The demand only changes with the farm, the clock or the wallets, so it is computed once per game minute.
    IReadOnlyList<DoorDemand> ShownDemand(){  // ↳ Definiert ShownDemand mit Rückgabetyp IReadOnlyList<DoorDemand>
        var key=(V.Revision,F.Day,F.Money,(int)F.Minutes);  // ↳ Initialisiert key mit (V.Revision,F.Day,F.Money,(int)F.Minutes)
        if(!ReferenceEquals(demandOf,V)||key!=demandKey){demandShown=V.VillageDemand();demandOf=V;demandKey=key;doorShown=(0,"",DoorBottom);priceShown=(0,"",[]);}  // ↳ Führt den Zweig aus, wenn !ReferenceEquals(demandOf,V)||key!…
        return demandShown;  // ↳ Liefert demandShown
    }  // ↳ Ende von ShownDemand
    // Die Erklärung des Aufschlags an der Haustür steht unten links. Braucht sie mehr als drei Zeilen,
    // etwa mit Lieblingswaren, Vertrauen, Kundenbuch, Schausiegel und Schwerpunkt zugleich, rückt sie
    // nach oben, statt unten aus dem Fenster zu laufen. Text und Höhe gelten bis zur nächsten Spielminute.
    internal float DoorTop(string text){  // ↳ Definiert DoorTop mit Rückgabetyp float
        int lines=1;string line="";  // ↳ Initialisiert lines mit 1
        foreach(var word in text.Split(' ')){  // ↳ Verarbeitet jedes word aus text.Split(' ')
            string next=line==""?word:line+" "+word;  // ↳ Initialisiert next mit je nach line=="" entweder word oder line+" "+word
            if(Body.GetStringSize(next,fontSize:14).X>578&&line!=""){lines++;line=word;}else line=next;  // ↳ Führt den Zweig aus, wenn Body.GetStringSize(next,fontSize:14)…
        }  // ↳ Ende von Schleife über text.Split(' ')
        return DoorBottom-DoorLine*Math.Max(0,lines-DoorLines);  // ↳ Liefert DoorBottom-DoorLine*Math.Max(0…
    }  // ↳ Ende von DoorTop
    (string Text,float Top) ShownDoor(int id){  // ↳ Definiert ShownDoor mit Rückgabetyp (string Text,float Top)
        ShownDemand();  // ↳ Ruft ShownDemand auf
        if(doorShown.Household!=id){string text=V.ExplainDoor(id);doorShown=(id,text,DoorTop(text));}  // ↳ Führt den Zweig aus, wenn doorShown.Household!=id
        return (doorShown.Text,doorShown.Top);  // ↳ Liefert (doorShown.Text,doorShown.Top)
    }  // ↳ Ende von ShownDoor
    IReadOnlyList<PricePart> ShownPrice(int id,string k){  // ↳ Definiert ShownPrice mit Rückgabetyp IReadOnlyList<PricePart>
        ShownDemand();  // ↳ Ruft ShownDemand auf
        if(priceShown.Household!=id||priceShown.Good!=k){  // ↳ Eine neue Berechnung ist nur bei anderer Auswahl oder geändertem Hofzustand nötig.
            var sample=V.DoorSample(id,k);  // ↳ Die gezeigten Preisbestandteile und die Charge müssen zusammengehören.
            priceShown=(id,k,sample.Parts);priceSource=sample.Source;  // ↳ Auch die leere Quelle ersetzt die vorherige Auswahl vollständig.
            doorTrip=priceSource is {} lot?V.PlanFreight(new(lot.Store,Valley.Village,1,Lot:lot.Id,Mask:1<<(id-2))):null;  // ↳ Prüft den angezeigten ersten Stückpreis bei genau einem Haushalt am echten Startlager.
        }  // ↳ Keine Wegsuche in unveränderten Bildern.
        return priceShown.Parts;  // ↳ Liefert priceShown.Parts
    }  // ↳ Ende von ShownPrice
    // Woraus sich der Preis des ersten Stücks an der Haustür zusammensetzt: Grundpreis, Markt, Güte,
    // Aufschläge des Haushalts und Geschmack der Sorte, jede Zeile mit ihrem Betrag in Euro.
    void PlanDoorSample(int id,string key,Lot? source,Manifest? trip){  // ↳ Der Klick plant nur das betrachtete Stück, ohne den Verkauf zu starten.
        var sample=V.DoorSample(id,key);  // ↳ Prüft vor der Übernahme auch Lagerwechsel und neu gebundene Ware.
        if(!ReferenceEquals(demandOf,V)||budgetHousehold!=id||priceGood!=key||source==null||sample.Source!=source||  // ↳ Auch ein noch nicht neu gezeichnetes Fenster darf keine frühere Auswahl übernehmen.
            trip==null||!trip.CanStart||V.PlanFreight(trip.Options) is not {CanStart:true} fresh||  // ↳ Keine automatische Ersatzcharge und kein Ausweichen auf weitere Käufer.
            fresh.Value!=trip.Value||fresh.Value!=sample.Parts.Sum(p=>p.Amount)){  // ↳ Der inzwischen gültige Preis muss noch zum Stück im Buch passen.
            demandOf=null;App.Tell("Die Auswahl hat sich geändert. Prüfe Charge und Preis erneut.");return;  // ↳ Bleibt bei der Preisansicht und fordert eine neue Wahl an.
        }  // ↳ Erst ein unveränderter Vorschlag darf die Tour vorbereiten.
        draft=fresh.Options;priceGood="";FreightTab(0);  // ↳ Die gewohnte Tourenplanung erfordert weiterhin eine ausdrückliche Freigabe.
    }  // ↳ Es wird kein Auftrag gespeichert oder gesendet.
    void PriceBreakdown(int id,string k,string name){  // ↳ Definiert die Aktion PriceBreakdown
        T($"Preis an der Haustür · {Product(k)}",826,262,350,19,Ink,false,true);  // ↳ Ruft T auf
        Button(1186,248,222,40,"Zurück zur Nachfrage",()=>priceGood="",size:15,control:"Zurück zur Nachfrage");  // ↳ Bietet „Zurück zur Nachfrage“ als Aktion an
        var parts=ShownPrice(id,k);  // ↳ Initialisiert parts mit ShownPrice(id,k)
        string origin=priceSource is {} lot?$"Charge #{lot.Id} · {V.DepotName(lot.Store)}":"Beispiel ohne freien Bestand";  // ↳ Kennzeichnet eine bloße Beispielrechnung, bevor der Spieler plant.
        T($"Erstes Stück für {name}",826,304,245,14,Fade);  // ↳ Die Rechnung gilt nur für das erste Stück dieser Tour.
        T(origin,1076,304,332,14,Fade,false,false,true);  // ↳ Nennt das Startlager auch bei gekühlter Ware.
        int y=340;  // ↳ Initialisiert y mit 340
        foreach(var part in parts){  // ↳ Verarbeitet jedes part aus parts
            DrawLine(new(820,y-13),new(1414,y-13),Line,1);  // ↳ Ruft DrawLine auf
            T(part.Label,826,y,380,15,Ink);  // ↳ Ruft T auf
            T(y==340?Euro.Show(part.Amount):Cash(part.Amount),1220,y,188,15,part.Amount<0?Rust:y==340?Ink:Green,false,false,true);  // ↳ Ruft T auf
            y+=24;  // ↳ Ergänzt y um 24
        }  // ↳ Ende von Schleife über parts
        DrawLine(new(820,y-13),new(1414,y-13),Line,1);  // ↳ Ruft DrawLine auf
        T("Preis an der Haustür",826,y,380,15,Ink,false,true);  // ↳ Zeichnet den Text „Preis an der Haustür“
        T(Euro.Show(parts.Sum(x=>x.Amount)),1220,y,188,15,Green,false,true,true);  // ↳ Ruft T auf
        if(y<575)Hint("Eigene Sorten können den Preis je nach Geschmack verändern. Bei größeren Mengen sinkt der Stückpreis um bis zu 45 %.",826,y+30,582,Fade,14,19);  // ↳ Trennt Sorteneinfluss und späteren Mengenabschlag.
        if(doorTrip is {CanStart:false} blocked)Hint(blocked.Reason,826,670,582,Rust,14,18);  // ↳ Die tatsächliche Sperre der Tour steht vor der Schaltfläche.
        else if(priceSource==null)T("Güte "+Valley.Content.Quality[1]+" als Beispiel · zuerst freie Ware einlagern.",826,686,582,14,Fade);  // ↳ Ohne Bestand lässt sich nur der Preis vergleichen.
        else{  // ↳ Die freie Charge bleibt bis zur Tourfreigabe nur ein Vorschlag.
            string variety=LotVariety(priceSource);  // ↳ Verwendet dieselbe Herkunftsbezeichnung wie der Ladeschein.
            T($"Güte {Valley.Content.Quality[priceSource.Q]} · bis Tag {priceSource.Until}"+(variety==""?"":" · "+variety),826,686,582,15,Green);  // ↳ Ergänzt nur belegte Sorten oder Zuchtlinien.
        }  // ↳ Die untere Leiste bleibt der Freigabe des Entwurfs vorbehalten.
    }  // ↳ Ende von PriceBreakdown
    void BudgetDays(int id){  // ↳ Zeichnet die Tagesliste und erklärt den Aufschlag für den gewählten Haushalt.
        string[] heads=["Tag","Lohn","bei dir","Fachmarkt","Etat"];  // ↳ Initialisiert heads mit ["Tag","Lohn","bei dir","Fachmarkt","Etat"…
        int[] hx=[190,350,450,555,665],hw=[150,90,95,100,103];  // ↳ Legt hx, hw vom Typ int[] an
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],368,hw[i],14,Fade,false,false,i>0);  // ↳ Wiederholt den Schritt, solange i<heads.Length
        var (days,week,explanation)=V.BudgetPage(id);  // ↳ Verwendet dieselbe Abfrage für Tagesliste, Summe und Erläuterung.
        budgetRows=days.Length;  // ↳ Setzt budgetRows auf days.Length
        int y=398;  // ↳ Initialisiert y mit 398
        foreach(var d in days){  // ↳ Verarbeitet jedes d aus days
            DrawLine(new(184,y-14),new(774,y-14),Line,1);  // ↳ Ruft DrawLine auf
            T(d.Day==F.Day?"Heute":$"{Valley.WeekdayNames[Valley.Weekday(d.Day)]} · Tag {d.Day}",hx[0],y,hw[0],15,Ink);  // ↳ Ruft T auf
            T(d.Income==0?"–":Euro.Show(d.Income),hx[1],y,hw[1],15,Ink,false,false,true);  // ↳ Ruft T auf
            T(d.Farm==0?"–":Euro.Show(d.Farm),hx[2],y,hw[2],15,d.Farm==0?Ink:Green,false,false,true);  // ↳ Ruft T auf
            T(d.Shop==0?"–":Euro.Show(d.Shop),hx[3],y,hw[3],15,Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(d.Closing),hx[4],y,hw[4],15,Ink,false,false,true);  // ↳ Ruft T auf
            y+=28;  // ↳ Ergänzt y um 28
        }  // ↳ Ende von Schleife über days
        if(days.Length>0){  // ↳ Führt den Zweig aus, wenn days.Length>0
            DrawLine(new(184,y-14),new(774,y-14),Line,1);  // ↳ Ruft DrawLine auf
            T(week.Day==1?"1 Tag":$"{week.Day} Tage",hx[0],y,hw[0],15,Green,false,true);  // ↳ Ruft T auf
            T(Euro.Show(week.Income),hx[1],y,hw[1],15,Green,false,true,true);  // ↳ Ruft T auf
            T(Euro.Show(week.Farm),hx[2],y,hw[2],15,Green,false,true,true);  // ↳ Ruft T auf
            T(Euro.Show(week.Shop),hx[3],y,hw[3],15,Green,false,true,true);  // ↳ Ruft T auf
            y+=28;  // ↳ Ergänzt y um 28
        }  // ↳ Ende von Bedingung days.Length>0
        Hint(explanation,190,Math.Max(y+16,420),578,Fade,15,20);  // ↳ Ruft Hint auf
        var door=ShownDoor(id);  // ↳ Initialisiert door mit ShownDoor(id)
        Hint(door.Text,190,door.Top,578,Fade,14,DoorLine);  // ↳ Ruft Hint auf
    }  // ↳ Ende der Tagesliste.
    void BudgetWeeks(int id){  // ↳ Zeigt getrennte Buchzeiträume und einen Ausblick ohne weitere Käufe.
        var view=V.CompareBudget(id);  // ↳ Bezieht Etat und Vorrat gemeinsam aus der laufenden Partie.
        ShownBudget=view;budgetRows=view.Current.Day;  // ↳ Merkt den sichtbaren Vergleich einschließlich der belegten Tage.
        T("Gebuchte Tage",190,368,190,15,Fade);  // ↳ Macht erkennbar, dass frühe Wochen noch unvollständig sind.
        T($"Davor · {view.Previous.Day}/7",388,368,170,15,Fade,false,false,true);  // ↳ Nennt die erfassten Tage des vorherigen Fensters.
        T($"Bis heute · {view.Current.Day}/7",568,368,200,15,Fade,false,false,true);  // ↳ Bezieht den noch laufenden Tag ein.
        int y=398;  // ↳ Beginnt die Geldbewegungen unter den Zeiträumen.
        void Row(string title,Func<BudgetDay,decimal> amount,bool change=false){  // ↳ Verwendet dieselbe Kennzahl in beiden Spalten.
            string Value(BudgetDay w)=>w.Day==0?"–":change?Cash(amount(w)):Euro.Show(amount(w));  // ↳ Fehlt das Buch ganz, erscheint ein Strich anstelle einer erfundenen Null.
            DrawLine(new(184,y-14),new(774,y-14),Line,1);  // ↳ Trennt die Positionen über beide Zeiträume.
            T(title,190,y,190,15,Ink);  // ↳ Benennt die jeweilige Buchungsart.
            T(Value(view.Previous),388,y,170,15,Fade,false,false,true);  // ↳ Richtet den vorigen Wert am rechten Spaltenrand aus.
            T(Value(view.Current),568,y,200,15,Ink,false,false,true);  // ↳ Zeigt den derzeit gebuchten Wert daneben.
            y+=28;  // ↳ Rückt um eine Tabellenzeile weiter.
        }  // ↳ Ende der Vergleichszeile.
        Row("Anfangsetat",w=>w.Opening);  // ↳ Beginnt vor der ersten belegten Lohnzahlung.
        Row("Lohn aus Hofausbau",w=>w.Local);  // ↳ Trennt die am Hof finanzierten Anteile ab.
        Row("Lohn von auswärts",w=>w.External);  // ↳ Zeigt nur den tatsächlich gutgeschriebenen Auswärtslohn.
        Row("Bei dir ausgegeben",w=>w.Farm);  // ↳ Zeigt Käufe beim Hof.
        Row("Im Fachmarkt",w=>w.Shop);  // ↳ Zeigt getrennt die Zahlungen an der Fachmarktkasse.
        Row("Änderung des Etats",w=>w.Closing-w.Opening,true);  // ↳ Zeigt das Vorzeichen, ohne die Differenz als Sparbetrag zu deuten.
        Row("Endetat",w=>w.Closing);  // ↳ Schließt mit dem Etat nach den erfassten Bewegungen.
        T("Je sieben Tage. Heute läuft noch. Ein Strich bedeutet fehlende Einträge.",190,602,578,14,Fade);  // ↳ Warnt vor dem Vergleich ungleicher Beobachtungszeiten.
        DrawLine(new(184,626),new(774,626),Line,1);  // ↳ Trennt gebuchte Werte von der bedingten Vorschau.
        T("Morgen ohne weitere Geschäfte oder Ausbau",190,650,578,18,Green,false,true);  // ↳ Bindet die Vorschau an die heutige Ausgangslage.
        T($"Etat {Euro.Show(view.MorningWallet)} nach {Euro.Show(view.Pay.Paid)} Lohn · Grenze {Euro.Show(HouseholdBook.Purse)}",190,683,578,15,Ink);  // ↳ Zeigt den tatsächlichen Spielraum bis zur Etatgrenze.
        T($"Vorrat heute {view.Stock} Stück · Verbrauch {view.Used} · Verderb {view.Expired}",190,714,578,15,Ink);  // ↳ Trennt Essen vom Verfall der Reste.
        T($"Vorrat morgen {view.MorningStock} Stück · Platz für {Valley.CupboardSize-view.MorningStock} weitere",190,745,578,15,Ink);  // ↳ Beschreibt die Lagergrenze ohne Kaufzusage.
    }  // ↳ Ende des Wochenvergleichs.
    void BudgetBook(){  // ↳ Definiert die Aktion BudgetBook
        int id=budgetHousehold is >=2 and <=5?budgetHousehold:2;  // ↳ Initialisiert id mit je nach budgetHousehold is >=2… entweder budgetHousehold oder 2
        var a=S.People[id];  // ↳ Initialisiert a mit S.People[id]
        T("Haushaltsbuch",170,210,350,25,Ink,false,true);  // ↳ Hält neben dem Titel den Platz für den Rückweg frei.
        ReturnButton(532,194);  // ↳ Bietet bei Einstieg vom Hofstand den Weg zurück zu den Kundengeboten an.
        string switchLabel=comparingBudget?"Tagesliste":"Wochenvergleich";  // ↳ Beschriftet den Wechsel mit seiner Zielansicht.
        Button(806,188,295,43,switchLabel,()=>comparingBudget=!comparingBudget,control:switchLabel);  // ↳ Wechselt allein die linke Buchseite.
        Button(1115,188,312,43,"Zu den Haushalten",()=>FreightTab(4),control:"Zu den Haushalten");  // ↳ Bietet „Zu den Haushalten“ als Aktion an
        foreach(var b in V.Buyers){  // ↳ Verarbeitet jedes b aus V.Buyers
            int bid=b.Id;  // ↳ Initialisiert bid mit b.Id
            TabButton(170+156*(bid-2),240,150,40,b.Name,()=>{budgetHousehold=bid;demandPage=0;},budgetHousehold==bid,size:16,control:"Haushaltsbuch "+bid);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Schleife über V.Buyers

        // Seven days of the household.
        Box(170,296,618,486,Leaf,14);  // ↳ Ruft Box auf
        T($"{a.Name}   /   {Valley.Occupation(id)}",190,330,390,19,Ink,false,true);  // ↳ Ruft T auf
        T("Etat "+Euro.Show(a.Wallet),586,330,182,19,Green,false,true,true);  // ↳ Ruft T auf
        ShownBudget=null;  // ↳ Entfernt den zuletzt gezeigten Vergleich beim Zurückschalten.
        if(comparingBudget)BudgetWeeks(id);else BudgetDays(id);  // ↳ Erhält rechts den direkten Zugang zu Nachfrage und Tourplanung.

        // What the village would buy today.
        Box(806,240,622,542,Leaf,14);  // ↳ Ruft Box auf
        var demand=ShownDemand();  // ↳ Initialisiert demand mit ShownDemand()
        if(priceGood!=""&&demand.Any(g=>g.K==priceGood))PriceBreakdown(id,priceGood,a.Name);  // ↳ Ruft PriceBreakdown auf, falls priceGood!=""&&demand.Any(g=>g.K=…
        else{  // ↳ Führt den Alternativzweig aus
        priceGood="";  // ↳ Setzt priceGood auf ""
        PageBar("Nachfrage im Dorf heute",826,256,582,demand.Count,demandPage,DemandLines,n=>demandPage=n);  // ↳ Ruft PageBar auf
        demandPage=Math.Clamp(demandPage,0,Math.Max(0,(demand.Count-1)/DemandLines));  // ↳ Setzt demandPage auf den begrenzten Wert aus (demandPage,0,Math.Max(0,(demand.Count-1…
        string[] cols=["Ware",a.Name,"Dorf","Wert"];  // ↳ Initialisiert cols mit ["Ware",a.Name,"Dorf","Wert"]
        int[] cx=[826,986,1206,1300],cw=[156,212,88,108];  // ↳ Legt cx, cw vom Typ int[] an
        for(int i=0;i<cols.Length;i++)T(cols[i],cx[i],318,cw[i],14,Fade,false,false,i>1);  // ↳ Wiederholt den Schritt, solange i<cols.Length
        var shown=demand.Skip(demandPage*DemandLines).Take(DemandLines).ToArray();  // ↳ Initialisiert shown mit ein Array aus demand.Skip(demandPage*DemandLines).Take…
        demandRows=shown.Length;  // ↳ Setzt demandRows auf shown.Length
        int row=348;  // ↳ Initialisiert row mit 348
        foreach(var g in shown){  // ↳ Verarbeitet jedes g aus shown
            DrawLine(new(820,row-14),new(1414,row-14),Line,1);  // ↳ Ruft DrawLine auf
            var mine=g.Shares.FirstOrDefault(s=>s.Household==id);  // ↳ Initialisiert mine mit den ersten Treffer oder den Standardwert aus g.Shares
            string good=g.K;  // ↳ Initialisiert good mit g.K
            RowFace(new(820,row-14,594,28),"Preis "+good,()=>priceGood=good,tip:"Preisaufschlüsselung für "+a.Name);  // ↳ Ruft RowFace auf
            T(Product(g.K),cx[0],row,cw[0],15,Ink);  // ↳ Ruft T auf
            if(mine is {Units:>0})T($"{mine.Units} Stück · {Euro.Show(mine.Value)}",cx[1],row,cw[1],15,Green);  // ↳ Ruft T auf, falls mine is {Units:>0}
            else T(mine?.Reason is {Length:>0} why?why:"–",cx[1],row,cw[1],15,mine?.Reason=="Etat zu klein"?Rust:Fade);  // ↳ Führt den Alternativzweig aus
            T(g.Units==0?"–":$"{g.Units} Stück",cx[2],row,cw[2],15,Ink,false,false,true);  // ↳ Ruft T auf
            T(g.Units==0?"–":Euro.Show(g.Value),cx[3],row,cw[3],15,g.Units==0?Ink:Green,false,false,true);  // ↳ Ruft T auf
            row+=30;  // ↳ Ergänzt row um 30
        }  // ↳ Ende von Schleife über shown
        if(demand.Count==0)Hint("Heute ist keine Ware der Jahreszeit auf dem Hof oder im Handel.",826,350,582,Fade,15,20);  // ↳ Ruft Hint auf, falls demand.Count==0
        Hint("Die Nachfrage richtet sich nach Aufschlag, Bedarf und Etat. Klicke auf eine Ware für den ersten Stückpreis. Den Preis deiner geplanten Lieferung findest du auf dem Ladeschein.",  // ↳ Ruft Hint auf
            826,642,582,Fade,14,19);  // ↳ Übergibt 826
        }  // ↳ Ende von Alternativzweig
        int mask=1<<(id-2);  // ↳ Initialisiert mask mit 1<<(id-2)
        if(priceGood!=""){  // ↳ Die Einzelrechnung führt zur konkret geprüften Ware.
            string key=priceGood;var source=priceSource;var route=doorTrip;  // ↳ Hält die sichtbare Auswahl für den Klick fest.
            Button(826,718,300,44,"1 Stück planen",()=>PlanDoorSample(id,key,source,route),  // ↳ Ein Wechsel des Haushalts oder der Charge erfordert eine neue Prüfung.
                blocked:route==null?"Für dieses Beispiel fehlt freie Ware.":route.CanStart?null:route.Reason,control:"Buch liefern "+id,  // ↳ Übernimmt den tatsächlichen Sperrgrund statt eine Ersatzware zu liefern.
                advice:"Prüfe die einzelne Charge auf dem Ladeschein. Erst die Dorfrunde startet die Lieferung.");  // ↳ Der Spieler behält die letzte Entscheidung.
        }else Button(826,718,300,44,$"Für {a.Name} planen",()=>{draft=draft with{Mask=mask,Target=Valley.Village};FreightTab(0);},  // ↳ In der Übersicht bleibt die bisherige freie Warenwahl erhalten.
            blocked:V.Demand(id)>0?null:"Dieser Haushalt hat heute keinen weiteren Bedarf.",control:"Buch liefern "+id);  // ↳ Die Übersicht setzt weiterhin Bedarf voraus.
        Button(1138,718,270,44,"Stammkunden",()=>OpenChronicle(3),size:16,advice:"Kauftage, Vertrauen und Treueaufschlag je Haushalt in der Hofchronik.");  // ↳ Bietet „Stammkunden“ als Aktion an
    }  // ↳ Ende von BudgetBook
}  // ↳ Ende von Hud
