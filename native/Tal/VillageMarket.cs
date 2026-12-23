using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] products=Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray();  // ↳ Initialisiert products mit ein Array aus Valley.Content.Goods.Keys.Where(Valley…
    static readonly string[] productNames=products.Select(k=>Valley.Content.Goods[k].Name).ToArray();  // ↳ Initialisiert productNames mit ein Array aus products.Select(k=>Valley.Content.Goods[k]…
    int chartIndex;  // ↳ Legt chartIndex vom Typ int an
    (Valley world,int rev,int day,int request,bool staff)? quoteStamp;  // ↳ Legt quoteStamp vom Typ (Valley world,int rev,int day,int request… an
    internal string RequestWarning {get;private set;}="";  // ↳ Sichtbarer Verlust an Vertragsdeckung durch die konkret vorgesehene Fahrt.
    internal string RequestLine {get;private set;}="";  // ↳ Zuletzt gezeigte Zeile unter der Anfrage: Anlass oder Warnung (BP-065.30).
    int requestFresh;  // ↳ Frühester Verfall der angebotenen Ladung, ohne fremde Lagerorte oder bereits gebundene Stücke.
    Trade? cachedQuote;  // ↳ Legt cachedQuote vom Typ Trade? an
    string[] dealCounts=[],dealGaps=[];  // ↳ Die Zahl der Abholungen bestimmt das Vertragsende.
    static readonly string[] dealIntervals=Enumerable.Range(1,Valley.DealMaxGap).Select(n=>n==1?"täglich":n<10?$"alle {n} Tage":$"{n} Tage").ToArray();  // ↳ Zeigt den Rhythmus direkt im Angebot.
    DealCycle draftCycle=DealCycle.Standard;  // ↳ Der Entwurf bleibt lokal, bis der Spieler den Vertrag schließt.
    string[] dealOptions=[];  // ↳ Nur kleinere Teilmengen als die aktuelle Vollmenge sind wählbar.
    void ResetPartial(){  // ↳ Nach einer unpassenden Mengenwahl keine ungewollte Teilabholung zulassen.
        draftPartial=false;draftCycle=draftCycle with{PartialFrom=null};  // ↳ Die Regel bleibt bis zur ausdrücklichen Freigabe auf vollständiger Abholung.
    }  // ↳ Ende der Rückstellung.
    string? draftBuyer;  // ↳ Nur der Angebotsentwurf kennt eine frei gewählte Gegenpartei.
    SupplyDeal? selectedDeal;  // ↳ Auswahl in der Vertragsliste, unabhängig von der aktuell verglichenen Ware.
    bool addingDeal;  // ↳ Ein weiterer Entwurf verändert die laufenden Verträge erst nach eigener Bestätigung.
    SupplyDeal? DisplayDeal=>addingDeal?null:selectedDeal??V.Deal;  // ↳ Der nächste Abholabend bleibt das übliche Einstiegsziel.
    internal string DealConflict {get;private set;}="";  // ↳ Text des ersten zusätzlich gefährdeten Abends für die sichtbare Gegenprobe.
    int focusDeadline;  // ↳ Nur für den direkten Sprung von der Betriebsrechnung zum ausgewählten Abholabend.
    void SelectAgreement(SupplyDeal? selected){  // ↳ Teilt den Rückweg aus Handel und Betriebsübersicht mit der Vertragsliste.
        exitOffer=null;focusDeadline=0;  // ↳ Ein Abnehmerwechsel beendet die unverbindliche Kündigungsvorschau.
        selectedDeal=selected;addingDeal=selected==null&&V.Deal!=null;  // ↳ Ein ausdrücklich neuer Vertrag beginnt bei den bisherigen Standardbedingungen.
        draftBuyer=null;draftQuantity=null;draftGrade=1;draftCycle=DealCycle.Standard;ResetPartial();dealChart=false;  // ↳ Keine fremden Bedingungen aus dem vorherigen Vertrag übernehmen.
        ChartGood(selected?.K??ChartProduct);dealStamp=null;  // ↳ Prüft alle Termine und Preise erneut.
    }  // ↳ Ende des Vertragswechsels.
    (Valley? Farm,int Revision) contractSource;  // ↳ Die Auflistung bleibt bis zur tatsächlichen Änderung im Dorfhandel bestehen.
    SupplyDeal[] agreements=[];string[] agreementNames=[];  // ↳ Der letzte Eintrag der Liste öffnet den neuen Entwurf.
    void AgreementChoice(){  // ↳ Der Abholtag identifiziert die Zusage auch bei zwei Verträgen desselben Betriebs.
        if(contractSource!=(V,V.Revision)){  // ↳ Kein erneutes Sortieren oder Beschriften in jedem Bild.
            agreements=V.Contracts.ToArray();contractSource=(V,V.Revision);  // ↳ Dieselbe zeitliche Ordnung wie beim Tagesabschluss.
            agreementNames=agreements.Select(d=>$"Tag {d.Next} · {Valley.Content.Buyers[d.Buyer].Name}").Append("+ Neuer Vertrag").ToArray();  // ↳ Trennt den neuen Entwurf von den bereits geschlossenen Vereinbarungen.
        }  // ↳ Ende des Listenaufbaus.
        int current=DisplayDeal is {} visible?Array.IndexOf(agreements,visible):agreements.Length;  // ↳ Die aktive Vereinbarung auch nach einem Wechsel der Reihenfolge erkennen.
        Choice("deal.slot",555,704,213,agreementNames,Math.Max(0,current),i=>{  // ↳ Jeder Vertrag ist ohne Schließen des Fensters erreichbar.
            if(contractSource==(V,V.Revision)&&i>=0&&i<=agreements.Length)SelectAgreement(i==agreements.Length?null:agreements[i]);  // ↳ Kein Wechsel aus einer überholten Liste.
        },"Wähle eine feste Abholung oder einen weiteren Vertrag. Am Hof ist je Abend eine Übergabe möglich.");  // ↳ Zeigt die gemeinsame Belegung am Haus vor der Wahl.
    }  // ↳ Ende der Vertragsauswahl.
    int? draftQuantity;  // ↳ Die Höchstmenge des gewählten Abnehmers gilt bis zur eigenen Wahl.
    string[] dealQuantities=[];  // ↳ Die Auswahlliste wird nur bei einer anderen Obergrenze erneuert.
    int draftGrade=1;  // ↳ Ausgangswert für neue Angebote ist Güte A.
    bool dealChart;  // ↳ Umschalten zwischen Preisgrundlage und freiem Marktverlauf.
    internal string DealUnitLine {get;private set;}="";  // ↳ Die Bedienprobe liest den sichtbaren Rechenweg.
    bool draftPartial;  // ↳ Der Entwurf darf keinen bestehenden Vertrag ändern.
    bool dealView;  // ↳ Legt dealView vom Typ bool an
    (Valley world,int rev,int day,int index,DealCycle cycle,bool partial,int grade,int? quantity)? dealStamp;  // ↳ Die Vorschau gilt nur für dieselbe Ware und Terminfolge am unveränderten Hof.
    DealTerms? dealQuote;  // ↳ Legt dealQuote vom Typ DealTerms? an
    internal IReadOnlyList<DealWeek> DealRows {get;private set;}=[];  // ↳ Hält die angezeigten Termine bei pausiertem Spiel für Anzeige und Bedienprobe bereit.
    internal string DealHarvestNote {get;private set;}="";  // ↳ Erklärt den bedingten Erntewert der angezeigten Termine.
    internal string DealRiskLine {get;private set;}="";  // ↳ Hält die zuletzt im Vertragsfenster gezeigte Frist für die Bedienprobe bereit.
    DealTrip? dealTrip;  // ↳ Behält die Wegschätzung nur für den pausierten Blick in den Vertrag.
    internal string DealTripLine {get;private set;}="";  // ↳ Die Bedienprobe prüft Teilernte und verbleibende Fehlmenge in der angezeigten Zeile.
    internal string DealTimeLine {get;private set;}="";  // ↳ Hält den sichtbaren Zeitvergleich für die Bedienprobe bereit.
    internal bool DealByEvening {get;private set;}  // ↳ Der Wechsel der Tabellensicht ändert nur die Darstellung.
    internal bool DealView=>dealView;  // ↳ DealView liefert dealView
    internal string ChartProduct=>products[chartIndex];  // ↳ Die Marktauswahl bleibt für einen freiwilligen Preisvergleich veränderbar.
    internal void ChartGood(string k){  // ↳ Eine vereinbarte Menge passt möglicherweise nicht zur nächsten Ware.
        if(k!=ChartProduct){draftBuyer=null;draftQuantity=null;ResetPartial();}  // ↳ Für eine andere Ware Menge und Teilgrenze erneut vereinbaren.
        chartIndex=Math.Max(0,Array.IndexOf(products,k));dealStamp=null;  // ↳ Verlangt eine aktuelle Vorschau für das gewählte Produkt.
    }  // ↳ Definiert die Aktion ChartGood

    int staffDay,returnDay,staffIndex;  // ↳ Nur im geöffneten Fristenplan und bis zur Rückkehr aus dem Team gültig.
    string[] staffDates=[];  // ↳ Der Terminwähler bleibt bis zur nächsten Auswahl unverändert.
    internal int ShiftEvening=>staffDay;  // ↳ Tatsächlich geöffnetes Abholdatum der Schichtansicht.
    internal IReadOnlyList<Valley.HarvestShift> ShownShifts {get;private set;}=[];  // ↳ Die sichtbaren Schichten stammen unmittelbar aus dem Dienstplan.
    (Valley? World,int Revision,string? Product) coldStamp;bool hasColdLots;  // ↳ Der direkte Zugang prüft den Bestand nur bei einer Änderung.
    bool coldCheck,coldHelper;int coldChoice;  // ↳ Hält nur die unverbindliche Auswahl im Vertragsfenster.
    Lot[] coldLots=[];string[] coldLabels=[];  // ↳ Keine neue Lagerabfrage beim Zeichnen.
    internal Valley.ColdPickup? PickupReview {get;private set;}  // ↳ Sichtbarer Vergleich für die Bedienprüfung.
    void CheckPickupLot(int id,bool helper){  // ↳ Nur bei Wahl, Terminwechsel oder Rückkehr den Fahrweg bestimmen.
        coldChoice=id;coldHelper=helper;  // ↳ Der Fahrer des Handels bleibt davon unberührt.
        PickupReview=V.ColdForPickup(id,staffDay,DisplayDeal,DisplayDeal==null?dealQuote:null,helper);  // ↳ Keine alte Offerte neben dem aktiven Vertrag.
    }  // ↳ Ende der Fahrtauswahl.
    void ShowPickupCold(int day){coldCheck=true;ShowShifts(day);}  // ↳ Öffnet dieselbe Terminwahl wie die Dienste.
    internal string WaitHint {get;private set;}="";  // ↳ Früheste mögliche Heimfahrt oder konkretes Hindernis im gewählten Zeitraum.
    void ColdWaitHint(Valley.ColdWait wait,int store){  // ↳ Wartet nur in der Rechnung, niemals durch Zeitfortschritt im Spiel.
        WaitHint=wait.Ready>0?$"Haltbarkeit reicht bei Heimfahrt ab Tag {wait.Ready} bis Tag {wait.Until}.":  // ↳ Die Fahrt selbst muss später neu geprüft werden.
            wait.Stopped>0?$"Tag {wait.Stopped} · {wait.Reason} · haltbar bis Tag {wait.Until}.":  // ↳ Tatsächliche Stromgrenze oder defekter Kühlraum.
            $"Nach {Many(wait.Nights,"Nacht","Nächten")} bis Tag {wait.Until} haltbar. Das reicht noch nicht.";  // ↳ Kühlfrist mit „nach 1 Nacht“ in der Einzahl (BP-105.06).
        T(WaitHint,260,631,811,17,wait.Ready>0?Green:Rust,false,true);  // ↳ Die Alternative verändert die Menge im oberen Vergleich nicht.
        string heat=wait.Heat>0?$" · Hitze +{wait.Heat} % Bedarf":"";  // ↳ Der Zuschlag ist bereits im echten Strombedarf enthalten.
        T($"Schuppen · {wait.Nights} {(wait.Nights==1?"Nacht":"Nächte")} · Strom {Euro.Show(wait.RoomCost)}{heat}",260,660,806,16,Ink);  // ↳ Kosten der ganzen Anlage statt eines fiktiven Anteils der einzelnen Charge.
        T("Bei gleichem Wetter und Kühlbedarf. Fahrt und freie Menge später neu prüfen.",260,689,1060,16,Fade);  // ↳ Keine zusätzliche Reservierung oder zugesagte Wetterfolge.
        LinkButton(1080,625,261,46,"Kühlplan prüfen",()=>ShiftDetail(()=>OpenFreight(1,store)));  // ↳ Der Rückweg berechnet die Wartezeit nach einer Änderung neu.
    }  // ↳ Ende des Haltbarkeitshinweises.
    internal string InboundLine {get;private set;}="";  // ↳ Die tatsächlich sichtbare Fahrphase einschließlich der Restzeit.
    void ColdTransitCard(DealWeek row,Lot lot,Valley.ColdPickup plan,Valley.ColdTransit run){  // ↳ Keine zweite Auftragstaste neben einer bereits gebundenen Ladung anbieten.
        string stage=run.Returning?"Zurück zum Schuppen":run.Loaded?"Unterwegs zum Haus":"Vor dem Beladen";  // ↳ Das Beladen ist ein eigener Schritt vor der Heimkehr.
        string time=run.Minutes is {} m?(m<1?"unter 1 Min.":$"ca. {m:0.#} Min."):"Zeit offen";  // ↳ Auch ein kurzer Restweg ist noch keine Ankunft.
        InboundLine=$"{(run.Staff?"Mira":"Du")} · {stage} · {time}";  // ↳ Die beim Start vereinbarte Person bleibt maßgeblich.
        T(InboundLine,878,360,464,17,Ink,false,true);  // ↳ Fahrerwechsel ist während der Fahrt ausgeschlossen.
        T($"Kühlung #{lot.Store} · {run.Chosen} von {lot.N} Stück dieser Charge für die Fahrt gebunden",260,422,1060,20,Ink,false,true);  // ↳ Nur der reservierte Teil der ausgewählten Charge.
        if(run.Arrival is not {} arrival){Hint(plan.Reason,260,488,1052,Rust,19,26);return;}  // ↳ Rückladung, gesperrte Ware und zu knappe Zeit sind keine künftige Deckung.
        T($"Ladeschein · {run.Product} Stück dieser Ware · alle Chargen mit ihrer jeweiligen Güte",260,468,1060,18,Ink);  // ↳ Bei mehreren Chargen wird die gemeinsame Wirkung gezeigt.
        T($"Nach Ankunft · Lager {arrival.Stock} · Ernte geschätzt {arrival.Growing} · Abholung {row.Evening.ExpectedPickup} → {arrival.ExpectedPickup} Stück",260,521,1060,19,Ink,false,true);  // ↳ Nur der Vergleich enthält den möglichen Zugang.
        string note=run.WorseDay>0?$"Achtung, durch eine frühere Abholung wird die Lücke an Tag {run.WorseDay} größer.":  // ↳ Volle Abnahmen können bisher ungenutzte Vorräte aufbrauchen.
            lot.Until<row.Day?"Die gewählte Charge verfällt vor diesem Abend. Sie kann für eine frühere Abholung reichen.":  // ↳ Keine Haltbarkeitsverlängerung aus der laufenden Fahrt ableiten.
            lot.Q<(DisplayDeal?.Grade??dealQuote!.Grade)?"Die gewählte Charge ist für diesen Vertrag nicht gut genug. Andere Chargen zählen nach Güte.":  // ↳ Erste Abnehmer mit niedrigerem Bedarf können die Ware dennoch erhalten.
            "Die Zeit umfasst den restlichen Weg und den Umschlag. Frühere Abholungen sind berücksichtigt.";  // ↳ Grenzen der Rechnung auch vor der Ankunft sichtbar machen.
        Hint(note,260,577,1060,run.WorseDay>0?Rust:Ink,18,26);  // ↳ Die erste betroffene Frist bleibt beim Wechsel des Abends erkennbar.
        T("Erst nach dem Entladen zählt die Ware zum Hausbestand.",260,668,1060,17,Fade);  // ↳ Der eigentliche Vertragsplan bleibt bis dahin unverändert.
    }  // ↳ Ende des Vergleichs mit der laufenden Heimfahrt.
    void PickupColdCard(DealWeek row){  // ↳ Nur ein Vergleich, keine Buchung und keine veränderte Vertragsprognose.
        WaitHint=InboundLine="";  // ↳ Keine vorherige Kühlfrist bei einer anderen Auswahl anzeigen.
        if(coldLots.Length==0){T("Für diese Ware liegt keine Charge in der Kühlung.",260,398,1050,20,Ink);return;}  // ↳ Die leere Ansicht bleibt über die Dienste erreichbar.
        int index=Array.FindIndex(coldLots,l=>l.Id==coldChoice);if(index<0)return;var lot=coldLots[index];  // ↳ Auswahl nach Kennung statt Listenplatz.
        Choice("deal.chill",259,332,606,coldLabels,index,i=>CheckPickupLot(coldLots[i].Id,coldHelper),"Kühlcharge wählen. Die angezeigte Haltbarkeit gilt bei heutiger Heimfahrt.");  // ↳ Freie und gebundene Mengen sind unten getrennt.
        if(PickupReview is {Inbound:{} run} active){ColdTransitCard(row,lot,active,run);return;}  // ↳ Die laufende Fahrt bleibt an den bestätigten Ladeschein gebunden.
        ChoiceButton(877,332,218,42,"Selbst fahren",()=>CheckPickupLot(lot.Id,false),!coldHelper);  // ↳ Persönliche Traglast.
        ChoiceButton(1107,332,232,42,"Mira einsetzen",()=>CheckPickupLot(lot.Id,true),coldHelper,control:"Abholhilfe");  // ↳ Zeigt auch eine fehlende Schicht.
        if(PickupReview is not {} plan){T("Prüfe zuerst die Vertragsbedingungen und Termine.",260,439,1060,19,Ink);return;}  // ↳ Keine stillschweigende Zusage bei gesperrtem Vertrag.
        T($"Kühlung #{lot.Store} · {plan.Free} von {lot.N} Stück frei · Traglast {plan.Capacity} Stück",260,417,1060,20,Ink,false,true);  // ↳ Nicht die gesamte Kammer als eine Ladung ausgeben.
        if(plan.Trip is {} trip)T($"Zum Haus · {trip.Count} Stück · {trip.Metres:N1} m · rund {Math.Ceiling(trip.Budget)} Min. mit Umschlag",260,465,1060,19,Ink);  // ↳ Strecke und Zeit laut dem echten Ladeschein.
        if(plan.Wait is {} wait)ColdWaitHint(wait,lot.Store);  // ↳ Die heutige Fahrt kann gesperrt sein, obwohl weiteres Kühlen möglich ist.
        if(plan.After is not {} after){Hint(plan.Reason,260,510,1052,Ink,19,26);return;}  // ↳ Bei einer Sperre keine fiktive Deckung ausweisen.
        T($"Bei Heimfahrt heute · Lager {after.Stock} · Ernte geschätzt {after.Growing} · Abholung {row.Evening.ExpectedPickup} → {after.ExpectedPickup} Stück",260,522,1060,19,Ink,false,true);  // ↳ Nur ein Termin nach den früheren Entnahmen.
        string note=plan.WorseDay>0?$"Achtung, an Tag {plan.WorseDay} wird die Lücke größer. Frühere Abholungen können dadurch mehr verbrauchen.":  // ↳ Auch andere Kunden sichtbar schützen.
            lot.Until<row.Day?"Bei Heimfahrt heute verfällt die Charge vorher. Frühere Abholungen können andere Ware übrig lassen.":  // ↳ Heutiges Haltbarkeitsdatum gilt ohne weitere gewonnene Kühltage.
            "Frühere Abholungen sind berücksichtigt. Kühlware zählt erst nach Ankunft im Haus. Die Ernte bleibt unsicher.";  // ↳ Kein Hinweis auf eine garantierte künftige Lieferung.
        Hint(note,260,572,1060,Ink,18,26);  // ↳ Genügend Raum für zwei Zeilen bei großer Schrift.
        LinkButton(961,721,380,45,"Heimfahrt prüfen",()=>ShiftDetail(()=>{OpenFreight();draft=plan.Trip!.Options;}));  // ↳ Erst „Umlagern“ bestätigt die tatsächliche Ladung.
    }  // ↳ Ende der Kühlprüfung.
    void ShowShifts(int day){  // ↳ Dieselbe Zeile des verbindlichen Vertrags oder unverbindlichen Angebots verwenden.
        if(App.Panel!="village"||!dealView||!DealRows.Any(x=>x.Day==day))return;  // ↳ Keine veraltete Auswahl nach einem Wechsel übernehmen.
        staffIndex=DealRows.ToList().FindIndex(r=>r.Day==day);staffDay=day;ShownShifts=V.HarvestRoster(day);  // ↳ Nur beim Wechsel oder Öffnen rechnen, nicht bei jedem Bild.
        if(coldCheck){  // ↳ Für die Dienste ist keine Wegsuche nötig.
            string k=DisplayDeal?.K??dealQuote!.K;  // ↳ Die Vertragsware kann vom separat angezeigten Kurs abweichen.
            coldLots=S.Lots.Where(l=>l.Store>0&&l.K==k).OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Kürzeste Resthaltbarkeit zuerst.
            coldLabels=coldLots.Select(l=>$"Charge #{l.Id} · {Valley.Content.Quality[l.Q]} · bis Tag {l.Until}").ToArray();  // ↳ Auch gleichartige Chargen bleiben unterscheidbar.
            var route=V.Trip is {Target:0} trip?coldLots.FirstOrDefault(l=>trip.Lines.Any(x=>x.Lot==l.Id)):null;  // ↳ Beim Einstieg möglichst sofort die bereits gebundene Ware zeigen.
            CheckPickupLot(coldLots.Any(l=>l.Id==coldChoice)?coldChoice:route?.Id??coldLots.FirstOrDefault()?.Id??0,coldHelper);  // ↳ Eine bewusst gewählte andere Charge bleibt beim Abendwechsel erhalten.
        }  // ↳ Ende der Bestandswahl.
        staffDates=DealRows.Select(r=>$"Tag {r.Day} · {Valley.WeekdayNames[Valley.Weekday(r.Day)]}").ToArray();  // ↳ Die Folge enthält nur echte und noch offene Abholungen.
    }  // ↳ Ende der Terminwahl.
    void ShiftTeam(string key)=>ShiftDetail(()=>OpenStaff(key==""?2:0,key));  // ↳ Derselbe Rückweg wie bei der Heimfahrt.
    void ShiftDetail(Action open){  // ↳ Personal und Ladeschein behalten ihre eigene ausdrückliche Bestätigung.
        var farm=V;var parent=detailReturn;var contract=DisplayDeal;int day=staffDay;string product=ChartProduct;  // ↳ Auch vor einer Unterschrift zum selben Angebot zurückfinden.
        var draft=(draftBuyer,draftCycle,draftGrade,draftQuantity,draftPartial,DealByEvening,dealChart);  // ↳ Nur die Auswahl merken, keine veraltete Berechnung.
        var cold=(coldCheck,coldChoice,coldHelper);open();  // ↳ Die Auswahl bis zur Rückkehr aus Personal oder Ladeschein behalten.
        detailReturn=(farm,"Zur Abholung",()=>{  // ↳ Der Rückweg ist an diesen einen Hof gebunden.
            if(V!=farm)return;  // ↳ Ein anderer Spielstand hat eine eigene Kalenderfolge.
            App.Open("village");dealView=true;detailReturn=parent;  // ↳ Auch den Rückweg zu einem vorherigen Arbeitsplan erhalten.
            if(contract!=null&&!V.Contracts.Contains(contract))return;  // ↳ Keine zwischenzeitlich entfallene Vereinbarung wiederbeleben.
            SelectAgreement(contract);ChartGood(product);  // ↳ Marktverlauf und ausgewählte Vertragsware können sich unterscheiden.
            (draftBuyer,draftCycle,draftGrade,draftQuantity,draftPartial,DealByEvening,dealChart)=draft;  // ↳ Der neue Dienstplan verändert keine Vertragsbedingung.
            (coldCheck,coldChoice,coldHelper)=cold;returnDay=focusDeadline=day;  // ↳ Erst nach erneuter Berechnung des Vertragsplans dieselbe Frist wieder öffnen.
        });  // ↳ Ende des Rückwegs.
    }  // ↳ Ende des Sprungs zur Personalplanung.
    void ShiftCard(DealWeek row){  // ↳ Zeigt echte Anwesenheit getrennt von der unterstellten rechtzeitigen Ernte.
        var evening=row.Evening;var k=DisplayDeal?.K??dealQuote!.K;  // ↳ Die Ware folgt der Zusage, nicht dem ausgewählten Kursdiagramm.
        Modal(200,88,1200,708,"Liefervertrag    /    "+Product(k),coldCheck?"Kühlware zur Abholung":"Schichten zur Abholung");  // ↳ Die Zusage selbst bleibt während der Prüfung unzugänglich.
        int index=staffIndex;  // ↳ Gewählter Abend in der echten Terminfolge.
        Choice("deal.shifts",877,123,400,staffDates,index,i=>{if(i>=0&&i<DealRows.Count)ShowShifts(DealRows[i].Day);},"Wähle den Abholabend für den Vergleich von Schichten oder Kühlware.");  // ↳ Auch späte Termine sind direkt erreichbar.
        Box(237,211,1126,94,Pine,15);  // ↳ Den Arbeitsbedarf nicht aus der kumulierten Fehlmenge ableiten.
        T($"Tag {row.Day} · Soll {evening.Required} Stück · Lager {evening.Stock} · Ernte geschätzt {evening.Growing}",260,239,1074,20,Milk,false,true);  // ↳ Geschätzte Ernte und freie Ware bleiben getrennt.
        int need=Math.Max(0,evening.Required-evening.Stock);  // ↳ Tatsächlicher Bedarf bis zur vollständigen Lieferung.
        T(need>0?$"Bis zur vollen Menge fehlen im Haus {need} Stück. Bei rechtzeitiger Ernte voraussichtlich {evening.ExpectedPickup} Stück abholbar.":"Der geplante Lagerbestand deckt diesen Abend.",260,277,1074,17,need>0?Ochre:Sub);  // ↳ Die Teilmengenschwelle gilt auch bei Ausfällen.
        LinkButton(579,721,327,45,coldCheck?"Dienste prüfen":"Kühlware prüfen",()=>{coldCheck=!coldCheck;ShowShifts(row.Day);});  // ↳ Derselbe Abend im jeweils anderen Vergleich.
        if(coldCheck)PickupColdCard(row);  // ↳ Statt Schichten die Heimfahrt prüfen.
        else ShiftPeople();  // ↳ Kein verdeckter Zugriff auf die Personalauswahl.
        LinkButton(237,721,330,45,"Zurück zum Vertrag",()=>{FirstVisibleDealRow=index/4*4;staffDay=0;coldCheck=false;});  // ↳ Beim Verlassen auch die Seite des gewählten Termins aufschlagen.
    }  // ↳ Ende der Schichtübersicht.
    void ShiftPeople(){  // ↳ Die Dienste teilen sich Kopfzeile und Rückweg mit der Kühlprüfung.
        if(ShownShifts.Count==0){  // ↳ Die Spielfigur bleibt der einzige sichere Ausgangspunkt.
            T("Kein Personal eingestellt. Plane Ernte und Rückweg selbst.",261,403,1060,20,Ink);  // ↳ Keine fiktive Aushilfe einrechnen.
            LinkButton(261,442,316,43,"Bewerbungen",()=>ShiftTeam(""));  // ↳ Zur vorhandenen Personalauswahl führen.
        }  // ↳ Ende der leeren Teamansicht.
        int y=320;foreach(var shift in ShownShifts){  // ↳ Für jede der höchstens drei Personen eine eigene Zeile.
            Box(237,y,1126,84,Leaf,11);  // ↳ Die Beschriftung muss auch bei großer Schrift neben die Taste passen.
            T(shift.Name,260,y+24,262,18,Ink,false,true);  // ↳ Die angezeigte Person bestimmt das Ziel im Personalbereich.
            string time=shift.End>shift.Start?$" · {Valley.Clock(shift.Start)}–{Valley.Clock(shift.End)}":"";  // ↳ Offene Dienste zeigen nur die verbleibende Zeit.
            T(shift.State+time,530,y+24,558,18,shift.Minutes>0?Green:Ink,false,true);  // ↳ Krankheit, Urlaub und Fortbildung liefern keine Arbeitsminuten.
            string text=shift.Minutes>0?$"{shift.Minutes} Min. Schicht · "+(shift.Automatic?"automatische Ernte erlaubt":"Ernte nur bei Zuteilung"):  // ↳ Ein Dienst ist keine garantierte Ernte.
                shift.Cover is {} help?$"Vorschlag · {help.Name} · {help.Minutes} Min. für {Euro.Show(help.Cost)} · noch nicht gebucht":  // ↳ Nur das reale Ersatzangebot dieses Tages nennen.
                shift.State is "Schicht" or "Im Dienst"?"Keine Qualifikation für die Beeternte.":"Keine Erntezeit aus diesem Dienst.";  // ↳ Auch eine gebuchte Aushilfe braucht die passende Fähigkeit.
            T(text,260,y+58,828,16,Ink);  // ↳ Die Kosten des Vorschlags sind bis zur Buchung unverbindlich.
            LinkButton(1106,y+20,229,44,"Personal",()=>ShiftTeam(shift.Key),control:"Schicht prüfen "+shift.Key);y+=92;  // ↳ Der Spieler prüft die Person vor jeder Änderung.
        }  // ↳ Ende des Schichtvergleichs.
        T($"Erntefähiges Team · {ShownShifts.Sum(x=>x.Minutes)} Min. Schichtzeit",260,619,1078,20,Ink,false,true);  // ↳ Die Aushilfe nie zusätzlich beim ausgefallenen Dienst mitzählen.
        Hint("Schichtzeit ist keine freie Arbeitszeit. Andere Aufträge, Wege, Werkzeug und Lohnzahlung bleiben zu prüfen. Die Ernte kann schon vor dem Abholtag nötig sein. Ersatz ist nur für heute oder morgen buchbar.",260,654,1070,Fade,17,23);  // ↳ Die Planung verändert weder den Ertrag noch die Vertragszahlung.
    }  // ↳ Ende der Dienste.
    internal void BrowseMarket(){
        coldCheck=coldHelper=false;coldChoice=0;coldLots=[];coldLabels=[];PickupReview=null;  // ↳ Keine Übernahme einer Ladung auf den nächsten Hof.
        staffDay=returnDay=0;ShownShifts=[];  // ↳ Jeder unabhängige Einstieg beginnt im regulären Dorfhandel.  // ↳ Definiert die Aktion BrowseMarket
        exitOffer=null;focusDeadline=0;  // ↳ Ein neuer Besuch verlangt eine neue Entscheidung.
        selectedDeal=null;addingDeal=false;draftBuyer=null;  // ↳ Jeder Besuch beginnt bei der nächsten im Hof gespeicherten Zusage.
        draftGrade=1;draftQuantity=null;dealChart=false;  // ↳ Ein neuer Besuch beginnt ohne übernommene Gütewahl.
        draftPartial=false;  // ↳ Bei einem neuen Besuch beginnt jedes Angebot ohne Teilabholung.
        DealByEvening=false;  // ↳ Jeder Besuch beginnt mit dem Gesamtplan und seinen kumulierten Salden.
        draftCycle=DealCycle.Standard;  // ↳ Ein neuer Besuch beginnt mit der bisherigen Voreinstellung.
        var key=dealView&&V.Deal is {} contract?contract.K:V.F.World.Open?.K??chosen;  // ↳ Initialisiert key mit V.F.World.Open?.K oder ersatzweise chosen
        chartIndex=Math.Max(0,Array.IndexOf(products,key));  // ↳ Setzt chartIndex auf den größeren Wert aus (0,Array.IndexOf(products,key))
        dealStamp=null;  // ↳ Auch ohne Bestandsänderung können Uhrzeit, Standort und Restweg seit dem letzten Blick abweichen.
        quoteStamp=null;  // ↳ Setzt quoteStamp auf null
    }  // ↳ Ende von BrowseMarket
    void VillageMarket(){  // ↳ Definiert die Aktion VillageMarket
        if(staffDay!=0&&dealView&&DealRows.FirstOrDefault(r=>r.Day==staffDay) is {} shift){ShiftCard(shift);return;}  // ↳ Beim Schichtvergleich keine verdeckten Unterschriften zulassen.
        var region=F.World;  // ↳ Initialisiert region mit F.World
        var o=region.Open;  // ↳ Initialisiert o mit region.Open
        Modal(200,88,1200,708,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Dorfhandel");  // ↳ Ruft Modal auf
        if(detailReturn is {} link&&link.Farm==V)LinkButton(926,124,187,42,link.Label,link.Back,size:16);  // ↳ Auch aus der Kassenprognose den passenden Rückweg benennen.
        else LinkButton(926,124,187,42,"Zum Handel",()=>App.Open("shop"));  // ↳ Nach der Vorratsprüfung die gekürzte Menge erhalten, sonst wie gewohnt den Handel öffnen.
        LinkButton(1128,124,170,42,"Hofbuch",()=>App.Open("ledger"));  // ↳ Ruft LinkButton auf
        DrawLine(new(804,218),new(804,762),Line,1.5f);  // ↳ Ruft DrawLine auf
        ChoiceButton(235,211,118,41,"Anfragen",()=>dealView=false,!dealView,control:"Kaufanfragen");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(361,211,148,41,"Liefervertrag",()=>{dealView=true;ChartGood(DisplayDeal?.K??ChartProduct);},dealView,control:"Liefervertrag");  // ↳ Ruft ChoiceButton auf
        if(!dealView)Toggle("alerts",517,211,255,"Neue Anfragen",F.Options.Opportunities,  // ↳ Ruft Toggle auf, falls !dealView
            enabled=>{if(enabled!=F.Options.Opportunities)App.Act(V.ToggleRequests());},  // ↳ Übergibt enabled=>{if(enabled!=F.Options…
            "Zum Tagesbeginn nach geeigneter Ware suchen. Bestehende Anfragen bleiben gültig.");  // ↳ Übergibt "Zum Tagesbeginn nach geeigneter Ware…
        if(dealView)DealCard();  // ↳ Ruft DealCard auf, falls dealView
        else if(o!=null)RequestCard(o);  // ↳ Sonst gilt die Bedingung o!=null
        else {  // ↳ Führt den Alternativzweig aus
            Box(235,270,533,419,Pine,18);  // ↳ Zeichnet die Übersicht für Tage ohne Kaufanfrage.
            Icon(products[chartIndex],292,334,70);  // ↳ Ruft Icon auf
            T(F.Options.Opportunities?"Keine offene Anfrage":"Neue Anfragen pausieren",350,318,395,24,Milk,false,true);  // ↳ Ruft T auf
            T("Interesse an "+productNames[chartIndex],350,354,384,18,Sub);  // ↳ Ruft T auf
            int row=0;  // ↳ Initialisiert row mit 0
            foreach(var (id,buyer) in Valley.Content.Buyers.Where(e=>e.Value.Wants.Contains(products[chartIndex]))){  // ↳ Setzt VillageMarket fort
                int first=Math.Max(F.Day+1,region.Last.GetValueOrDefault(id,-100)+buyer.Cooldown);  // ↳ Initialisiert first mit den größeren Wert aus (F.Day+1,region.Last.GetValueOrDefault(id…
                decimal budget=region.Wallet.GetValueOrDefault(id,buyer.Budget);  // ↳ Initialisiert budget mit region.Wallet.GetValueOrDefault(id,buyer…
                T($"{buyer.Name}   ·   bis {buyer.Limit} Stück   ·   {Euro.Show(budget)}   ·   ab Tag {first}",  // ↳ Ruft T auf
                    263,410+39*row++,479,18,Milk);  // ↳ Übergibt 263
            }  // ↳ Ende von Alternativzweig
            if(row==0)T("Nur im freien Verkauf gefragt.",263,410,478,18,Ochre);  // ↳ Zeichnet den Text „Nur im freien Verkauf gefragt.“, falls row==0
            DrawLine(new(263,486),new(737,486),Slate,2);  // ↳ Ruft DrawLine auf
            Hint(F.Options.Opportunities?"Um Mitternacht prüfen die Betriebe ihre Kasse und deine Vorräte. Ob jemand bestellt, bleibt offen.":  // ↳ Ruft Hint auf
                "Aktiviere „Neue Anfragen“, damit die Betriebe ab morgen Angebote für deine Vorräte machen können.",263,518,475,Milk,18,24);  // ↳ Ergänzt die Argumente von Hint
            Hint("Wähle rechts eine andere Ware. Du kannst jederzeit selbst verkaufen. Für verstrichene Fristen gibt es keine Strafe.",263,610,478,Sub,17,23);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Alternativzweig
        if(dealView&&DealRows.Count>0){  // ↳ Nur bei vorhandenen Fristen sind beide Ansichten sinnvoll.
            if(returnDay>0){ShowShifts(returnDay);returnDay=0;}  // ↳ Die angezeigten Werte sind nach dem Personalwechsel neu berechnet.
            ChoiceButton(235,703,113,43,"Gesamtplan",()=>DealByEvening=false,!DealByEvening,size:15,control:"Vertrag Gesamtplan",  // ↳ Die Summen bis zum Termin zeigen Planabweichungen.
                advice:"Saldo aller offenen Termine bis zum jeweiligen Tag. Frühere Lücken bleiben sichtbar.");  // ↳ Die Abweichung berechnet keine Vertragsstrafe.
            LinkButton(449,703,99,43,"Dienste",()=>ShowShifts(DealRows[FirstVisibleDealRow].Day),size:15,control:"Abholdienste",advice:"Schichten und Ausfälle für die einzelnen Abholabende prüfen.");  // ↳ Die gerade gewählte Seite liefert den ersten Abend.
            ChoiceButton(355,703,87,43,"Je Abend",()=>DealByEvening=true,DealByEvening,size:15,control:"Vertrag je Abend",  // ↳ Zeigt die Mengen des einzelnen Abholabends.
                advice:"Vergleiche die freie Menge und die nach der gewählten Regel erwartete Abholung.");  // ↳ Erklärt den Unterschied zwischen freier und abholbarer Menge.
        }else if(!dealView)T($"Erledigte Kaufanfragen   ·   {region.Deliveries}",236,724,312,18,Green);  // ↳ Der Zähler gehört zu den Kaufanfragen.
        if(dealView&&V.Deal!=null)AgreementChoice();  // ↳ Der Talbote bleibt auf der Anfrageseite erreichbar.
        else Button(555,703,213,43,"Der Talbote",()=>App.Open("paper"));  // ↳ Bietet „Der Talbote“ als Aktion an
        if(!dealView||exitOffer?.Contract!=DisplayDeal)exitOffer=null;  // ↳ Kein Kündigungsknopf aus einer anderen Ansicht.
        if(exitOffer is {} preview){ExitCard(preview);return;}  // ↳ Auf der linken Seite bleibt der bisherige Plan zum Vergleich stehen.
        PriceHistory(ChartProduct);  // ↳ Ruft PriceHistory mit products[chartIndex] auf
        if(dealView&&DealRows.Count>0){DealConditions();return;}  // ↳ Die Vertragsbedingungen stehen unmittelbar neben dem Angebot und bleiben nach der Unterschrift sichtbar.
        T("Aus dem Dorf",841,590,440,23,Ink,false,true);  // ↳ Zeichnet den Text „Aus dem Dorf“
        if(region.Memory.Count==0)  // ↳ Ruft Hint auf, falls region.Memory.Count==0
            Hint("Hier siehst du die letzten Anfragen und Übergaben. Die erste Ernte kommt mit dem Korb ins Haus.",841,638,510,Fade,18,25);  // ↳ Ruft Hint auf
        int y=632;  // ↳ Initialisiert y mit 632
        foreach(var line in region.Memory.AsEnumerable().Reverse().Take(4)){  // ↳ Verarbeitet jedes line aus region.Memory.AsEnumerable().Reverse()…
            T(line,841,y,516,17,Ink);y+=34;  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über region.Memory.AsEnumerable()…
    }  // ↳ Ende von VillageMarket

    // BP-066.06 · Liefervertrag: Bedingungen und Machbarkeit vor der Annahme, danach Stand der Lieferungen.
    static string DealMinimum(int grade)=>grade==2?"Nur Premium":$"Güte {Valley.Content.Quality[grade]} oder besser";  // ↳ Premium ist die höchste Güte.
    static string DealFrequency(DealCycle cycle)=>cycle.Count==1?"Einmalig":dealIntervals[cycle.Every-1];  // ↳ Für eine einzelne Abholung gibt es keinen künstlichen Abstand.
    internal string DealSummary {get;private set;}="";  // ↳ Sichtbare Terminzahl und Preisgrenze im Angebot oder im laufenden Vertrag.
    internal string DealPlanNote {get;private set;}="";  // ↳ Trennt die Aussage der Vorschau vom Beleg einer bereits erfolgten Zahlung.
    internal string DealPayment {get;private set;}="";  // ↳ Erklärt die vereinbarte Abrechnung bei Fehlmenge.
    int dealCrossed;  // ↳ Gilt jeweils für dieselbe Vorschau wie die Terminzeilen.
    internal string DealCrossNote {get;private set;}="";  // ↳ Zeigt die geschützte Menge getrennt von der freien Ernte.
    static readonly string[] stakes=Enumerable.Range(1,5).Select(i=>$"Strafe {5*i} % · Bonus {2*i} %").ToArray();  // ↳ Jede höhere Prämie verlangt das passende höhere Ausfallrisiko.
    internal string DealRiskFigures {get;private set;}="";  // ↳ Die sichtbare Eurorechnung hält Strafe je Abend und Gesamtbonus auseinander.
    void DealConditions(){  // ↳ Eigene Wahl vor der Unterschrift und feste Bedingungen des laufenden Vertrags.
        var d=DisplayDeal;  // ↳ Bei aktiven Verträgen gilt auch nach dem Wechsel der Preiskurve ausschließlich die Zusage.
        bool partial=d?.AllowPartial??draftPartial;  // ↳ Ein alter Vertrag bleibt bei der Vollabholung.
        decimal price=d?.Price??dealQuote!.Price,penalty=d?.Penalty??dealQuote!.Penalty;  // ↳ Weder Tagespreis noch aktueller Käuferaufschlag ändern die Bedingungen.
        int units=d?.Units??dealQuote!.Units;  // ↳ Alle Beiträge beziehen sich auf das Soll eines einzelnen Termins.
        T("Bei Fehlmenge",841,590,194,20,Ink,false,true);  // ↳ Kennzeichnet die Vertragswahl.
        int minimum=(d?.Schedule??draftCycle).PartialFrom??1;  // ↳ Der Altvertrag mit Teilfreigabe beginnt beim ersten Stück.
        if(d==null){  // ↳ Nur das neue Angebot lässt sich ändern.
            if(dealOptions.Length!=units)dealOptions=Enumerable.Range(0,units).Select(i=>i switch{  // ↳ Erst bei einer anderen Menge die Beschriftungen neu bilden.
                0=>"Nur vollständig",1=>"Teilmenge zulassen",_=>$"Ab {i} Stück"  // ↳ Der Eintrag an Position zwei bezeichnet genau zwei Stück.
            }).ToArray();  // ↳ Eine Zusage über ein Stück hat nur die Vollregel.
            Choice("deal.partial",1039,570,320,dealOptions,partial?minimum:0,i=>{  // ↳ Die Abendansicht zeigt die Wirkung sofort für alle offenen Termine.
                if(i<0||i>=units||dealStamp==null||dealStamp.Value.quantity!=draftQuantity)return;  // ↳ Keine Wahl aus einer überholten Mengenliste übernehmen.
                draftPartial=i>0;draftCycle=draftCycle with{PartialFrom=i>1?i:null};DealByEvening=true;  // ↳ Nur eine ausdrücklich höhere Schwelle benötigt eine neue Angabe.
            },"Teilmenge zulassen gilt ab einem Stück. Unter der gewählten Grenze bleibt alles im Haus. Bei Fehlmenge gilt die Strafe.");  // ↳ Nennt die Folge der Mindestwahl vor der Unterschrift.
        }  // ↳ Ende der wählbaren Abholbedingungen.
        else T(!partial?"Nur vollständig":minimum>1?$"Teilmenge ab {minimum} Stück":"Teilmenge vereinbart",1039,590,320,19,Green,false,true,true);  // ↳ Nennt die bindende Mindestzahl auch nach dem Laden.
        DealPayment=partial?$"Je abgeholtem Stück {Euro.Show(price/units)}. Keine Nachlieferung.":  // ↳ Keine Nachforderung des fehlenden Anteils.
            "Keine Abholung. Die Ware bleibt im Haus.";  // ↳ Bei der Vollregel entsteht bei einer Lücke kein Erlös.
        if(partial&&(d?.Schedule??draftCycle).Spot)DealPayment="Tagespreis je abgeholtem Stück. Keine Nachlieferung.";  // ↳ Die beim Abschluss gezeigte Vergleichssumme ist kein garantierter Erlös.
        T(DealPayment,841,626,518,17,Ink);  // ↳ Der Hinweis zur Teilabholung bleibt unabhängig vom gewählten Anteil sichtbar.
        var rule=d?.Schedule??draftCycle;decimal bonus=d?.Bonus??dealQuote!.Bonus;  // ↳ Alle Geldwerte kommen aus der bestehenden Vertragsrechnung.
        string reward=d!=null&&(d.Missed>0||d.Notice!=null)?"Bonus entfällt":$"Bonus {Euro.Show(bonus)}";  // ↳ Kein erreichbarer Bonus nach Kündigung oder Ausfall.
        DealRiskFigures=$"Je Fehltermin bis {Euro.Show(penalty)} · {reward}";  // ↳ Die Zahlung bleibt auch bei Tagespreis in genau dieser Höhe vereinbart.
        T(DealRiskFigures,841,652,518,17,Ink,false,true);  // ↳ Die konkrete Auswirkung der Wahl steht direkt darüber.
        if(dealCrossed>0)DealCrossNote=$"{dealCrossed} Stück nur bei Aufgabe der Kreuzung";  // ↳ Eine gekreuzte Mutter wird nicht automatisch geerntet.
        T(dealCrossed>0?DealCrossNote:"Strafe höchstens in Höhe der Kasse vor Abholung.",841,677,518,16,dealCrossed>0?Green:Ink);  // ↳ Ohne Zuchtvorbehalt die Obergrenze auf der Karte erläutern.
        if(d==null)Choice("deal.stake",841,692,518,stakes,rule.Strength/20-1,i=>{  // ↳ Standard bleibt die bisherige Stufe von 25 und zehn Prozent.
            if(i is >=0 and <5)draftCycle=draftCycle with{Stake=i==4?null:(i+1)*20};  // ↳ Die Wahl verändert nur den unbestätigten Vertragsentwurf.
        },"Strafe je Fehltermin bis zur vorherigen Kasse. Bonus nur für alle vollen Abende. Beide Beträge stehen bei Unterschrift fest.");  // ↳ Erklärt auch die feste Bezugsgröße bei Tagespreis.
        else T(stakes[rule.Strength/20-1]+" · fest vereinbart",841,712,518,17,Green);  // ↳ Im laufenden Vertrag nur die vereinbarte Stufe anzeigen.
        if(d?.Pickups is {Count:>0} list&&partial){  // ↳ Im laufenden Vertrag den jüngsten Beleg ausweisen.
            var last=list[^1];  // ↳ Die Buchungen stammen aus dem geladenen Nachweis.
            T($"Tag {last.Day} · {last.Units}/{units} Stück · +{Euro.Show(last.Paid)} · −{Euro.Show(last.Fee)}",841,748,518,17,Green);  // ↳ Erlös und gezahlte Strafe bleiben als zwei Beträge erkennbar.
        }else T(dealCrossed>0?"Strafe bis zur Kasse. Bonus nur bei voller Folge.":"Bonus nur bei voller Folge. Keine Strafe am Buchungslimit.",841,748,518,16,Fade);  // ↳ Ein technischer Ausfall kostet keine Ware.
    }  // ↳ Ende der Bedingungen.
    int firstDealDay=-1;  // ↳ Die Beschriftung der Abholabende hängt nur vom aktuellen Spieltag ab.
    string[] dealStarts=[];  // ↳ Verwendet die Kalenderdaten während des ganzen Tages wieder.
    void DealChoices(DealTerms terms){  // ↳ Ändert nur das noch unverbindliche Angebot.
        int room=Valley.DealHorizon-draftCycle.Lead;  // ↳ Alle drei Wahllisten zeigen nur Abende innerhalb der gespeicherten Tagesberichte.
        int count=1+room/draftCycle.Every,start=Math.Min(Valley.DealMaxLead,Valley.DealHorizon-draftCycle.Span);  // ↳ Bei täglicher Abholung ab morgen sind bis zu 112 Abende möglich.
        int gap=draftCycle.Count==1?Valley.DealMaxGap:Math.Min(Valley.DealMaxGap,room/(draftCycle.Count-1));  // ↳ Keine Umdeutung einer bereits gewählten längeren Laufzeit.
        if(dealCounts.Length!=count)dealCounts=Enumerable.Range(1,count).Select(n=>n==1?"1 Termin":n<10?$"{n} Termine":$"{n} ×").ToArray();  // ↳ Dreistellige Anzahlen auch bei großer Schrift ohne abgeschnittenen Text.
        if(dealGaps.Length!=gap)dealGaps=dealIntervals[..gap];  // ↳ Nur bei veränderter Reichweite neue Beschriftungen anlegen.
        if(firstDealDay!=F.Day||dealStarts.Length!=start){  // ↳ Terminzahl und Rhythmus bestimmen die verbleibende Auswahl des ersten Abends.
            firstDealDay=F.Day;  // ↳ Tag eins der Liste bezeichnet immer morgen.
            dealStarts=Enumerable.Range(1,start).Select(lead=>$"Erste Abholung · Tag {(long)firstDealDay+lead}").ToArray();  // ↳ Die gesamte Folge darf höchstens 112 Tage in die Zukunft reichen.
        }  // ↳ Ende der aktualisierten Anfangstage.
        void ChangeCycle(DealCycle cycle){if(cycle.Valid)draftCycle=cycle;}  // ↳ Mehrere schnelle Änderungen dürfen die Reichweite nicht umgehen.
        Choice("deal.first",252,325,350,dealStarts,draftCycle.Lead-1,  // ↳ Den ersten Abend wählen, ohne andere Termine heimlich zu streichen.
            i=>ChangeCycle(draftCycle with{Start=i+1==Valley.DealLead?null:i+1}),  // ↳ Der Standardvorlauf bleibt ohne gesonderten Wert.
            "Verschiebt alle Abende. Für mehr Vorlauf weniger Termine oder einen kürzeren Abstand wählen.");  // ↳ Benennt die beiden Ausweichmöglichkeiten.
        int maximum=Valley.DealMaximum(Valley.Content.Buyers[terms.Buyer]);  // ↳ Derselbe Bedarf begrenzt Angebot und Unterschrift.
        if(dealQuantities.Length!=maximum)dealQuantities=Enumerable.Range(1,maximum).Select(n=>$"{n} Stück").ToArray();  // ↳ Ein Eintrag je tatsächlich möglicher Stückzahl.
        Choice("deal.quantity",610,325,140,dealQuantities,terms.Units-1,i=>{  // ↳ Die Auswahl bezieht sich auf jeden einzelnen Abend.
            draftQuantity=i+1==maximum?null:i+1;  // ↳ Bei der bisherigen Höchstmenge bleibt das alte Format erhalten.
            if(i==0||draftCycle.PartialFrom>=i+1)ResetPartial();  // ↳ Eine nun unmögliche Teilgrenze nie stillschweigend absenken.
        },  // ↳ Ende der Mengenwahl.
            $"1 bis {maximum} Stück je Abholung. Eine kleinere Zusage senkt den Erlös, die Strafe und den Bonus.");  // ↳ Der Stückpreis bleibt gleich.
        Choice("deal.count",517,212,134,dealCounts,draftCycle.Count-1,i=>{  // ↳ Die Terminzahl richtet sich nach Beginn und Abstand.
            ChangeCycle(draftCycle with{Count=i+1,Every=i==0?Valley.DealEvery:draftCycle.Every});  // ↳ Behält den ersten Abend auch bei Wechsel zur einmaligen Abholung.
        },"Bis zu 112 Tage ab heute. Für mehr Abholungen den Abstand verkürzen oder früher beginnen.");  // ↳ Der Beginn kann unabhängig von der Vertragsdauer gewählt werden.
        if(draftCycle.Count==1)T("einmalig",658,230,138,17,Green,true);  // ↳ Für nur einen Termin entfällt die Abstandswahl.
        else Choice("deal.interval",658,212,138,dealGaps,draftCycle.Every-1,i=>ChangeCycle(draftCycle with{Every=i+1}),  // ↳ Ändert nur den Abstand zwischen den Abholungen.
            "Abstand in Tagen. Der letzte Termin muss innerhalb der nächsten 112 Tage liegen.");  // ↳ Kalender und Vertragsrhythmus bleiben unabhängig.
    }  // ↳ Ende der Terminwahl.
    string buyerProduct="";string[] buyerKeys=[],buyerNames=[];  // ↳ Abnehmerliste für die jeweils angezeigte Ware.
    void FollowOffer(SupplyDeal d){  // ↳ Die bisherige Unterschrift bleibt bestehen, nur eine neue Angebotskarte wird vorbereitet.
        long next=(long)d.Next+(d.Schedule.Count-d.Done-d.Missed)*d.Schedule.Every;  // ↳ Unmittelbar nach dem letzten Abend im alten Rhythmus fortsetzen.
        int day=F.Day;long lead=next-day;  // ↳ Die Frist beginnt am aktuellen Tag der neuen Preisberechnung.
        int allowed=Math.Min(Valley.DealMaxLead,Valley.DealHorizon-d.Schedule.Span);  // ↳ Auch die letzte Abholung der Anschlussfolge muss noch nachprüfbar sein.
        string? block=next+d.Schedule.Span>int.MaxValue?"Die letzte Abholung liegt außerhalb des Kalenders.":  // ↳ Auch das Ende der geplanten Folge muss im Kalender liegen.
            lead>allowed?$"Ab Tag {next-allowed} kannst du den Anschluss für Tag {next} prüfen.":null;  // ↳ Vor dem bekannten Planungshorizont keine verkürzte Folge unterstellen.
        Button(517,211,251,41,"Folgevertrag prüfen",()=>{  // ↳ Die Vorschau ist auch für die letzte noch offene Einzelabholung erreichbar.
            if(block!=null||App.Panel!="village"||!dealView||DisplayDeal!=d||F.Day!=day||d.Notice!=null||!V.Contracts.Contains(d))return;  // ↳ Kein veraltetes Angebot aus einer anderen Auswahl übernehmen.
            SelectAgreement(null);ChartGood(d.K);draftBuyer=d.Buyer;draftQuantity=d.Units;  // ↳ Zuerst die Ware wechseln, dann die dazugehörige Menge und den echten Abnehmer setzen.
            draftGrade=d.Grade;draftPartial=d.AllowPartial;draftCycle=d.Schedule with{Start=lead==Valley.DealLead?null:(int)lead};  // ↳ Güte, Terminzahl, Rhythmus und die Grenze der Teilabholung bleiben vorbelegt.
            App.Tell($"Folge ab Tag {next} mit neuer Preisprüfung. Erst die Zusage bindet dich.");  // ↳ Die normale Wettbewerbsprüfung bleibt für diesen Abschluss vollständig aktiv.
        },blocked:block,advice:"Öffnet ein neues Angebot mit aktueller Preisgrundlage. Die laufende Vereinbarung bleibt unverändert.");  // ↳ Die Vorschau selbst bucht nichts.
    }  // ↳ Ende der Vorbelegung.
    // Fehlmengen im Vertragsfenster und im Marktauftrag. Das Verb folgt der Zahl: „danach fehlt 1“, „Tag 5 fehlt 1 mehr“,
    // „Es fehlt 1 Stück dieser Güte im Lager.“ (BP-105.06).
    internal static string TripGap(int needed,int missing,string rest)=>$"Teilernte +{needed} · danach {Measures.Verb(missing,"fehlt","fehlen")} {missing} · noch {rest} Min.";  // ↳ Rest nach einer möglichen Teilernte am Abholabend.
    internal static string Displaced(int day,int units)=>$"Tag {day} {Measures.Verb(units,"fehlt","fehlen")} {units} mehr";  // ↳ Was ein früherer Abend einer anderen Zusage wegnimmt.
    internal static string GradeGap(int n)=>$"Es {Measures.Verb(n,"fehlt","fehlen")} {n} Stück dieser Güte im Lager.";  // ↳ Marktauftrag mit zu wenig Ware der verlangten Güte.
    void DealCard(){  // ↳ Definiert die Aktion DealCard
        DealTripLine="";  // ↳ Keine veraltete Teilmenge beim Wechsel des Vertrags oder nach Entladung.
        DealTimeLine="";  // ↳ Entfernt den alten Zeithinweis auch nach einer Abholung.
        DealHarvestNote="";  // ↳ Entfernt den Hinweis beim Wechsel auf eine Ware ohne Angebot.
        DealRiskLine="";  // ↳ Verwirft die vorige Warnung beim Wechsel von Ware oder Vertrag.
        DealCrossNote="";  // ↳ Ein Angebot ohne Abnehmer hat keine Prognose.
        Box(235,270,533,419,Pine,18);  // ↳ Ruft Box auf
        DealConflict="";  // ↳ Keine vorige Warnung auf die neue Auswahl übertragen.
        if(selectedDeal!=null&&!V.Contracts.Contains(selectedDeal))SelectAgreement(V.Deal);  // ↳ Ein abgerechneter Vertrag darf nicht mehr angezeigt werden.
        if(DisplayDeal is {} d){  // ↳ Verwendet die vereinbarten Bedingungen unabhängig von der Warenauswahl rechts.
            if(exitOffer==null&&d.Notice==null&&!V.FarmClosed)FollowOffer(d);  // ↳ Keine Verlängerung aus dem Kündigungsdialog oder für einen aufgegebenen Betrieb.
            var active=(V,V.Revision,F.Day,-1,d.Schedule,d.AllowPartial,d.Grade,d.Rate?.Quantity);  // ↳ Trennt den laufenden Vertrag von allen Angebotsindizes.
            if(dealStamp!=active){  // ↳ Nach Abbruch, Auftrag oder Laden alle Mengen gemeinsam aktualisieren.
                slipChoice=0;slipOptions=d.Schedule.Spot?new[]{"Heute · Vorschau"}.Concat(d.Pickups?.Select(p=>$"Tag {p.Day} · Abrechnung")??[]).ToArray():[];  // ↳ Den angezeigten Abend bei Vertragswechsel auf heute zurücksetzen.
                DealRows=V.RemainingDealWeeks(d);dealTrip=d==V.Deal?V.TodayDealTrip():null;  // ↳ Die Abholroute enthält ausschließlich freie Ernten.
                dealCrossed=DealRows.Count==0?0:V.DealCrossed(d.K,d.Grade,DealRows[^1].Day);  // ↳ Verwendet die Frist der letzten noch offenen Abholung.
                dealStamp=active;  // ↳ Erst die vollständige Vorschau wiederverwenden.
            }  // ↳ Ende der Aktualisierung.
            string name=Valley.Content.Buyers[d.Buyer].Name;  // ↳ Nennt den Abnehmer des laufenden Vertrags.
            Icon(d.K,292,334,70);  // ↳ Zeigt die vereinbarte Ware.
            T($"{name}   ·   {d.Units} × {Valley.Content.Goods[d.K].Name}",350,313,395,22,Milk,false,true);  // ↳ Zeigt die Menge je Abholung.
            T($"{DealFrequency(d.Schedule)} · {DealMinimum(d.Grade)}",350,345,395,18,Sub);  // ↳ Zeigt die vertragliche Mindestgüte.
            string count=d.AllowPartial?$"{d.Done} voll · {d.Shortfalls} mit Lücke"+(d.Blocked>0?$" · {d.Blocked} gesperrt":""):  // ↳ Unvollständige Termine und technische Ausfälle separat ausweisen.
                d.Blocked==0?$"{d.Done} geliefert   ·   {d.Missed} verpasst":$"{d.Done} geliefert · {d.Shortfalls}× zu wenig · {d.Blocked}× Limit";  // ↳ Eine geblockte Zahlung ist keine unvollständige Lieferung.
            DealSummary=d.AllowPartial?$"{count} · bis {Euro.Show(d.Price)}":$"{count}   ·   je {Euro.Show(d.Price)}";  // ↳ Bei Teilabholung ist die volle Rate der Höchstbetrag vor Bonus und Strafe.
            if(d.Schedule.Spot)DealSummary=$"{count} · Tagespreis";  // ↳ Bisherige Zahlungen sind rechts je Abend abrufbar.
            T(DealSummary,263,381,475,17,Milk);  // ↳ Der Zähler bezieht sich auf Termine, der Beleg rechts auf Stücke.
            string bonus=d.Notice!=null?"Kein Bonus":d.Missed==0?$"Bonus {Euro.Show(d.Bonus)}"+(d.Schedule.Count==1?"":$" für alle {d.Schedule.Count}"):"Bonus entfallen";  // ↳ Nach einer verpassten Lieferung ist der Bonus nicht mehr erreichbar.
            T($"Strafe bei Fehlmenge {Euro.Show(d.Penalty)}   ·   {bonus}",263,405,475,17,Milk);  // ↳ Eine volle Kasse allein löst keine Strafe aus.
            DealTable(d.Schedule,d.Notice!=null?"Gekündigt":d.Schedule.Count==1?"Einmalig":$"{d.Schedule.Label(d.Done+d.Missed+1)} von {d.Schedule.Count}");  // ↳ Zeigt nur die offenen Termine und die erste Lücke im verbleibenden Plan.
            T(d.Notice!=null?$"Letzter Abend · Tag {d.Next} · keine weiteren Termine":$"Heute im Haus frei   ·   {V.DealStock(d.K,d.Grade)} Stück",263,618,475,16,Milk);  // ↳ Unterscheidet den heutigen freien Vorrat vom haltbaren Anteil am Abholtag.
            if(dealTrip is {} trip){  // ↳ Nur heute fällige, noch einzulagernde Ware benötigt eine persönliche Zeitschätzung.
                string rest=trip.Remaining<1?"unter 1":$"{trip.Remaining:0.#}";  // ↳ Zeigt kurz vor Mitternacht keine irreführende Null.
                DealTripLine=trip.MissingAfter==0?$"Heute noch {trip.Needed} Stück holen   ·   bis Mitternacht {rest} Min.":  // ↳ Eine volle Runde kann den Abend noch decken.
                    trip.Minutes==null?$"Teilernte offen · bis Mitternacht {rest} Min.":  // ↳ Bei ungeklärtem Weg keine präzise Teilabholung versprechen.
                    TripGap(trip.Needed,trip.MissingAfter,rest);  // ↳ Der zusätzliche Erlös hebt die Fehlmenge nicht auf, „danach fehlt 1“ in der Einzahl.
                T(DealTripLine,263,642,475,16,trip.MissingAfter>0?Ochre:Milk);  // ↳ Restlücke und Zeit stehen getrennt vom vorhandenen Hausbestand.
                DealTimeLine=trip.Minutes is {} minutes  // ↳ Ein unklarer Weg bekommt keinen Zeitwert.
                    ?$"{(trip.Tight?"Zeit knapp":"Eigene Runde")}   ·   Ernte und Rückweg ca. {minutes:0.#} Min."  // ↳ Die Dauer der möglichen Runde ist keine harte Sperre.
                    :trip.Reason;  // ↳ Verweist bei belegter Arbeit oder fehlendem Platz auf die offene Planung.
                T(DealTimeLine,263,666,475,16,trip.Tight||trip.Minutes==null?Ochre:Sub);  // ↳ Warnt bei drohendem Tageswechsel und nicht messbarer Dauer.
                return;  // ↳ Die allgemeinen Hinweise bleiben bei anderen Vertragsfristen erhalten.
            }  // ↳ Ende der Zeitangabe am Abholtag.
            T($"{name} holt abends am Hof ab und zahlt sofort.",263,642,475,16,Sub);  // ↳ Bewahrt den Hinweis auf Abholung und Zahlung.
            T(d.Blocked>0?"Am Buchungslimit entfällt die Abholung ohne Strafe.":"Bei Fehlmenge zahlst du, soweit die Kasse reicht.",263,666,475,16,Sub);  // ↳ Die straffreie Zahlungsgrenze von einer echten Fehlmenge trennen.
            return;  // ↳ Ein weiterer Vertrag kann hier nicht abgeschlossen werden.
        }  // ↳ Ende der aktiven Vertragsansicht.
        var product=products[chartIndex];  // ↳ Bei einer zweiten Zusage den Abnehmer ausdrücklich an den neuen Entwurf binden.
        draftBuyer??=Valley.DealBuyer(product);  // ↳ Die erste Wahl entspricht dem bisherigen Angebot.
        (Valley,int,int,int,DealCycle,bool,int,int?) OfferKey()=>(V,V.Revision,F.Day,chartIndex,draftCycle,draftPartial,draftGrade,draftQuantity);  // ↳ Identifiziert das sichtbare Angebot einschließlich des gewählten ersten Termins.
        var key=OfferKey();  // ↳ Hält die beim Zeichnen gültigen Bedingungen für die spätere Zusage fest.
        // Time is paused here. Do not count the beds on every repaint.
        if(dealStamp!=key||dealQuote==null){dealQuote=V.DealQuote(products[chartIndex],draftCycle,draftPartial,draftGrade,draftQuantity,draftBuyer);dealStamp=key;}  // ↳ Berechnet die aktualisierte Vorschau nur einmal pro Änderung.
        var q=dealQuote;  // ↳ Verwendet das zur Warenauswahl passende Angebot.
        DealRows=q.Weeks;dealCrossed=q.Crossed;  // ↳ Zeigt die bedingte Stückzahl des aktuellen Angebots.
        Icon(products[chartIndex],292,298,46);  // ↳ Ruft Icon auf
        if(q.Buyer==""){  // ↳ Führt den Zweig aus, wenn q.Buyer==""
            T("Kein Vertrag für "+productNames[chartIndex],350,318,395,22,Milk,false,true);  // ↳ Ruft T auf
            Hint(q.Block+" Wähle rechts eine andere Ware.",263,410,475,Milk,18,26);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung q.Buyer==""
        DealChoices(q);  // ↳ Zeigt die Auswahl nur für Waren mit einem Angebot und vor der Unterschrift.
        if(buyerProduct!=product){  // ↳ Nur Betriebe aus dem tatsächlichen Warenbedarf anzeigen.
            buyerProduct=product;buyerKeys=Valley.Content.Buyers.Where(e=>e.Value.Wants.Contains(product)).Select(e=>e.Key).Order(StringComparer.Ordinal).ToArray();  // ↳ Die Reihenfolge entspricht dem bisherigen Standardangebot.
            buyerNames=buyerKeys.Select(k=>Valley.Content.Buyers[k].Name).ToArray();  // ↳ Keine abweichenden Bezeichnungen aus dem Preiskatalog übernehmen.
        }  // ↳ Ende der Abnehmerauswahl.
        if(buyerKeys.Length>1){  // ↳ Bei eindeutigem Abnehmer genügt dessen Name.
            Choice("deal.buyer",330,278,178,buyerNames,Array.IndexOf(buyerKeys,q.Buyer),i=>{  // ↳ Ermöglicht beispielsweise Kürbisangebote von Gasthaus und Mühle.
                if(product!=ChartProduct||i<0||i>=buyerKeys.Length||buyerKeys[i]==draftBuyer)return;  // ↳ Eine veraltete oder unveränderte Auswahl hat keine Wirkung.
                draftBuyer=buyerKeys[i];draftQuantity=null;ResetPartial();dealStamp=null;dealChart=false;  // ↳ Jeder Betrieb hat seine eigene Höchstmenge und seinen eigenen Preis.
            },"Abnehmer wechseln und Preis, Menge und Abholung erneut prüfen.");  // ↳ Keine automatische Unterschrift.
            T($"{q.Units} × {productNames[chartIndex]}",519,300,229,20,Milk,false,true);  // ↳ Rechts neben dem Betrieb steht die aktuelle Menge.
        }else T($"{Valley.Content.Buyers[q.Buyer].Name}   ·   {q.Units} × {productNames[chartIndex]}",350,300,395,22,Milk,false,true);  // ↳ Unveränderter Einzelbetrieb.
        bool once=q.Schedule.Count==1;  // ↳ Einzelabholung und wiederkehrende Raten sind vor der Zusage unterscheidbar.
        DealSummary=q.AllowPartial?(once?$"Tag {q.First} · bis {Euro.Show(q.Price)}":$"{q.Schedule.Count} Termine · je bis {Euro.Show(q.Price)}")  // ↳ Der volle Lieferpreis wird bei einer Teilmenge nicht versprochen.
            +$" · Bonus {Euro.Show(q.Bonus)}":  // ↳ Der Bonus bleibt getrennt vom möglichen Erlös einer Abholung.
            once?$"Abholung an Tag {q.First} für {Euro.Show(q.Price)} · Bonus {Euro.Show(q.Bonus)}":  // ↳ Bei einem einzigen Termin wird der Bonus bereits an diesem Abend fällig.
            $"{q.Schedule.Count} Lieferungen zu je {Euro.Show(q.Price)} · Bonus {Euro.Show(q.Bonus)} für alle";  // ↳ Hält den Bonus an die vollständige Lieferung gebunden.
        if(q.Schedule.Spot)DealSummary=$"{q.Schedule.Count} × Tagespreis · Bonus {Euro.Show(q.Bonus)} bei voller Folge";  // ↳ Nur der Bonus ist bereits beziffert.
        T(DealSummary,263,381,475,17,Milk);  // ↳ Vor der Unterschrift stehen Erlös und Bonus zusammen im Angebot.
        T($"Strafe bei Fehlmenge je Termin {Euro.Show(q.Penalty)}",263,405,475,17,Milk);  // ↳ Die Buchungsgrenze führt nicht zu einer Vertragsstrafe.
        DealTable(q.Schedule,q.Outlook);  // ↳ Verwendet schon vor Vertragsabschluss dieselben Spalten und Warnungen.
        if(q.DisplacedDay>0)DealConflict=Displaced(q.DisplacedDay,q.DisplacedUnits);  // ↳ Die Auswahl eines früheren Abends kann eine andere Zusage verschlechtern, „fehlt 1 mehr“ in der Einzahl.
        Button(235,622,533,51,q.DisplacedDay>0?$"Zusagen? {DealConflict}":q.Schedule.Spot?"Vertrag schließen · Tagespreis":q.AllowPartial?$"Vertrag schließen · {Euro.Show(q.Price/q.Units)} je Stück":  // ↳ Ein eigenes Risikoversprechen ersetzt die unbedingte Zusage.
            $"Vertrag schließen   ·   {Euro.Show(q.Price)}"+(once?"":" je Abholung"),()=>{  // ↳ Bestätigt nur das tatsächlich angezeigte Angebot.
                if(App.Panel!="village"||!dealView||DisplayDeal!=null||draftBuyer!=q.Buyer||dealStamp!=key||OfferKey()!=key){  // ↳ Sperrt auch einen geänderten Entwurf vor dem nächsten Bildaufbau.
                    dealStamp=null;App.Tell("Das Angebot hat sich geändert. Prüfe die Termine erneut.");return;  // ↳ Fordert eine neue Vorschau ohne Vertragsabschluss an.
                }  // ↳ Ende der Prüfung des sichtbaren Angebots.
                dealStamp=null;var signed=V.SignDeal(q,q.DisplacedDay>0);App.Act(signed);  // ↳ Das Risiko gilt nur für die unverändert gelesene Lücke.
                if(signed.Ok)SelectAgreement(V.Contracts.First(c=>c.Next==q.First));  // ↳ Direkt den neu abgeschlossenen Vertrag anzeigen.
            },  // ↳ Ende der ausdrücklichen Zusage.
            blocked:q.Ok?null:q.Block,primary:true,control:"Liefervertrag schließen",advice:q.DisplacedDay>0?"Die neue Abholung lässt bei einem bestehenden Vertrag zusätzliche Ware fehlen. Prüfe vor der Zusage den betroffenen Abend.":q.Schedule.Spot?"Die Zahlung richtet sich nach dem jeweiligen Abendkurs. Strafe und Bonus sind fest.":q.AllowPartial?"Teilmenge vereinbaren. Fehlende Stücke werden nicht nachgeholt. Bei Fehlmenge fällt die Strafe an.":  // ↳ Auch vor dem letzten Bestätigungsschritt gilt die gewählte Klausel.
                once?$"Einmalige Abholung am Abend von Tag {q.First} zum Festpreis.":$"Abholung {DealFrequency(q.Schedule)} ab Tag {q.First} bis Tag {q.Last} zum Festpreis.");  // ↳ Beschreibt den festen Preis und die gewählten Abholabende.
    }  // ↳ Ende von DealCard

    IReadOnlyList<DealWeek>? pageSource;string[] pageLabels=[];  // ↳ Die vier sichtbaren Zeilen sind immer ein Ausschnitt derselben vollständigen Berechnung.
    internal int FirstVisibleDealRow {get;private set;}  // ↳ Der erste sichtbare Index gilt für Gesamtplan und Einzelabende gemeinsam.
    void DealTable(DealCycle cycle,string status){  // ↳ Zeichnet die kumulierten Mengen ab dem ersten angezeigten Abholtag.
        var gap=DealRows.FirstOrDefault(w=>w.Balance<0);  // ↳ Prüft ausschließlich die noch ausstehenden Fristen.
        string prefix=cycle.Weekly?"Erste Lücke in Woche":"Lücke bei Termin";  // ↳ Die Nummer eines kurzen Termins ist keine Kalenderwoche.
        DealRiskLine=gap!=null?$"{status}   ·   {prefix} {gap.Week}   ·   Tag {gap.Day}":$"{status}   ·   Voraussichtlich gedeckt";  // ↳ Eine späte Ernte hebt eine frühere Lücke nicht auf.
        var night=DealRows.FirstOrDefault(w=>w.NightRisk>0);  // ↳ Eine rechnerische Deckung ist bei gefährdeter Ernte weiterhin bedingt.
        if(gap==null&&night!=null)DealRiskLine=$"Ernte gefährdet   ·   {cycle.Label(night.Week)}   ·   Tag {night.Day}";  // ↳ Nennt die erste betroffene Frist, ohne eine sichere Lücke zu behaupten.
        T(DealRiskLine,263,434,475,18,gap==null&&night==null?Milk:Ochre);  // ↳ Kennzeichnet das Risiko zusätzlich zur Farbe in Worten.
        void Row(int y,string day,string stock,string harvest,string wanted,string difference,string last,Color ink){  // ↳ Verwendet dieselben Spaltengrenzen für Kopfzeile und bis zu vier Termine.
            T(day,263,y,60,16,ink);  // ↳ Hält den Abholtag in der ersten Spalte.
            T(stock,327,y,68,16,ink,right:true);  // ↳ Zählt nur nutzbare Stücke aus dem Haus.
            T(harvest,399,y,98,16,ink,right:true);  // ↳ Weist den Anteil aus erwarteter Ernte getrennt aus.
            T(wanted,501,y,58,16,ink,right:true);  // ↳ Je nach Ansicht gilt das Soll für alle bisherigen Abende oder einen einzelnen.
            T(difference,563,y,76,16,ink,right:true);  // ↳ Zeigt den Saldo oder die tatsächliche Lücke des einzelnen Abends.
            T(last,643,y,95,16,ink,right:true);  // ↳ Nennt den Verfall im Zeitraum oder die voraussichtliche Abholmenge.
        }  // ↳ Ende der Tabellenzeile.
        if(DealByEvening)Row(464,"Tag","Lager","Ernte*","Soll","Fehlt","Abholung",Sub);  // ↳ Am Einzeltermin zählt nur der noch nutzbare Rest.
        else Row(464,"Bis Tag","Lager","Ernte*","Soll","Saldo","Verfall",Sub);  // ↳ Der Verfall bezieht sich auf das einzelne Intervall, der Saldo auf alle offenen Termine bis zu diesem Tag.
        int y=464;  // ↳ Beginnt auch bei späteren Terminen direkt unter der Kopfzeile.
        bool frost=DealRows.Any(w=>w.WarnFrost),mixed=frost&&DealRows.Any(w=>w.WarnWater);  // ↳ Bei verschiedenen Ursachen kennzeichnet jede Zeile ihr eigenes Risiko.
        string Harvest(DealWeek week){  // ↳ Die Klammer nennt eine einzige gemeinsame Risikomenge.
            int growing=DealByEvening?week.Evening.Growing:week.Growing;  // ↳ Bereits verwendete Ernten gehören nur in den Gesamtplan.
            if(week.NightRisk==0)return $"{growing}";  // ↳ Ohne zusätzlichen Ausfall entfällt die Kennzeichnung.
            string mark=mixed?(week.WarnFrost?"F":"")+(week.WarnWater?"W":""):"";  // ↳ Nur die in dieser Zeile wirksamen Ursachen erhalten ein Kürzel.
            return $"{growing} (−{week.NightRisk}{mark})";  // ↳ Frost und Wasser können dieselben Stücke betreffen.
        }  // ↳ Ende der Ernteangabe.
        if(pageSource!=DealRows){  // ↳ Bei einem neuen Vertrag oder einer neuen Berechnung zuerst den ersten offenen Abend zeigen.
            pageSource=DealRows;FirstVisibleDealRow=0;  // ↳ Eine alte Seite darf nicht in eine andere Vereinbarung hineinreichen.
            if(focusDeadline>0){  // ↳ Der Nutzer hat im Kassenvergleich einen konkreten Tag ausgewählt.
                int hit=DealRows.ToList().FindIndex(row=>row.Day==focusDeadline);FirstVisibleDealRow=Math.Max(0,hit)/4*4;focusDeadline=0;  // ↳ Bei entfallenem Termin auf die erste Seite zurückfallen.
            }  // ↳ Ende des einmaligen Sprungs.
            pageLabels=DealRows.Count<=4?[]:Enumerable.Range(0,(DealRows.Count+3)/4).Select(i=>{  // ↳ Vier Zeilen lassen Platz für alle bisherigen Hinweise und Bedientasten.
                int start=4*i,end=Math.Min(start+3,DealRows.Count-1);  // ↳ Die letzte Seite darf weniger als vier Termine zeigen.
                string warn=gap!=null&&gap.Week>=DealRows[start].Week&&gap.Week<=DealRows[end].Week?" · Lücke":"";  // ↳ Erste kumulierte Lücke auch in der Seitenauswahl finden.
                return $"Termine {DealRows[start].Week}–{DealRows[end].Week}{warn}";  // ↳ Die Reihenfolge wird nach bereits erfüllten Abenden fortgesetzt.
            }).ToArray();  // ↳ Keine neue Liste je Bild.
        }  // ↳ Ende des Seitenabgleichs.
        if(pageLabels.Length>0)Choice("deal.page",596,130,318,pageLabels,FirstVisibleDealRow/4,i=>{  // ↳ Im freien Kopfbereich neben dem Weg zum Handel.
            if(i>=0&&i<pageLabels.Length)FirstVisibleDealRow=i*4;  // ↳ Die Navigation verändert weder Termine noch Kasse.
        },"Vier Abholungen pro Seite. Der Saldo zählt über alle vorherigen Seiten hinweg.");  // ↳ Erklärt die fortlaufende Rechnung.
        foreach(var week in DealRows.Skip(FirstVisibleDealRow).Take(4))  // ↳ Kein fünfter Eintrag über dem Erntehinweis.
            if(DealByEvening){  // ↳ Die einzelne Lieferfähigkeit bleibt unabhängig von früheren Ausfällen erkennbar.
                var e=week.Evening;  // ↳ Die gleiche Zuordnung wie im Gesamtplan, unmittelbar vor der jeweiligen Entnahme.
                Row(y+=23,$"{week.Day}",$"{e.Stock}",Harvest(week),$"{e.Required}",$"{e.Missing}",$"{e.ExpectedPickup}",e.Missing>0?Ochre:Milk);  // ↳ Eine Fehlmenge verhindert die gesamte Abholung.
            }else Row(y+=23,$"{week.Day}",$"{week.Stock}",Harvest(week),$"{week.Required}",$"{week.Balance:+0;-0;0}",$"{week.Expiring}",week.Balance<0?Ochre:Milk);  // ↳ Die letzte Zeile endet oberhalb des Erntehinweises.
        bool exposed=night!=null;  // ↳ Nur gefährdete Termine tragen einen Klammerwert.
        DealHarvestNote=mixed?"* Risiko heute Nacht · F Frost, W Wassermangel.":frost?"* Schätzung · Klammer zeigt Frostrisiko heute Nacht.":  // ↳ Spätere Nächte werden nicht vorausgesagt.
            exposed?"* Schätzung · Klammer zeigt Risiko ohne Wasser heute.":"* Ernte geschätzt · Zeit für Einlagerung bleibt offen.";  // ↳ Ohne heutige Bewässerung fehlt mindestens eine Wachstumsnacht.
        T(DealHarvestNote,263,581,475,16,exposed?Ochre:Sub);  // ↳ Die Ernte bleibt eine Prognose.
        string rule=cycle.PartialFrom is int n?$"Unter {n} Stück bleibt alles da. Strafe bei Lücke.":  // ↳ Die Fehlmenge richtet sich weiterhin nach der vereinbarten Vollmenge.
            DealRows[0].Evening.AllowPartial?"Teilmenge möglich. Bei Fehlmenge droht Strafe.":"Nur volle Mengen. Bei einer Lücke bleibt die Ware.";  // ↳ Bestehende Regeln ohne neue Mindestwahl.
        DealPlanNote=DealByEvening?rule:"Verfall je Zeitraum vor Abholung ohne weitere Kühlung.";  // ↳ Am Einzelabend bleibt die Abholung bis zum Stichtag eine Möglichkeit.
        T(DealPlanNote,263,601,475,16,Sub);  // ↳ Verspricht weder Ertrag noch verfügbare Arbeitszeit.
    }  // ↳ Ende der gemeinsamen Fristenanzeige.

    void RequestCard(Offer o){  // ↳ Definiert die Aktion RequestCard
        var b=Valley.Content.Buyers[o.Buyer];  // ↳ Initialisiert b mit Valley.Content.Buyers[o.Buyer]
        int free=V.FreeForSale(o.K,o.Grade);  // ↳ Für Küche und Imbiss gebundene Ware steht auch bei einer Anfrage nicht frei.
        decimal spot=V.Game.Value(o.K,o.Grade,o.N);  // ↳ Initialisiert spot mit V.Game.Value(o.K,o.Grade,o.N)
        var key=(V,V.Revision,F.Day,o.Id,App.Staff);  // ↳ Initialisiert key mit (V,V.Revision,F.Day,o.Id,App.Staff)
        // Time is paused here. Do not solve three paths on every repaint.
        if(quoteStamp!=key){  // ↳ Die Warenprüfung nur bei einer geänderten Vorschau wiederholen.
            cachedQuote=V.RequestQuote(App.Staff);quoteStamp=key;  // ↳ Der gewählte Transport bestimmt die angebotene Ladung.
            RequestWarning=cachedQuote==null?"":V.TradeDealRisk(cachedQuote,false).Warning;  // ↳ Die feste Anfragemenge lässt sich nicht kürzen.
            requestFresh=cachedQuote==null?0:V.LastFreshDay(cachedQuote);  // ↳ Nur die tatsächlich ausgewählten Stücke bestimmen die Frist.
        }  // ↳ Fehlende Angebote löschen auch den bisherigen Warnhinweis.
        string warning=RequestWarning;int fresh=requestFresh;  // ↳ Beim Start gelten nur die Informationen der angezeigten Wahl.
        var deal=cachedQuote;  // ↳ Initialisiert deal mit cachedQuote
        var seller=App.Staff?V.Helper:V.Player;  // ↳ Initialisiert seller mit je nach App.Staff entweder V.Helper oder V.Player
        Box(235,268,533,222,Pine,16);  // ↳ Ruft Box auf
        T(b.Name+"   /   Aufträge erledigt   "+F.World.Relations.GetValueOrDefault(o.Buyer),258,297,267,18,Sub);  // ↳ Ruft T auf
        T(o.Until==F.Day?"Nur noch heute":$"Bis Tag {o.Until} inklusive",522,297,220,17,Ochre,false,false,true);  // ↳ Ruft T auf
        Icon(o.K,292,364,63);  // ↳ Ruft Icon auf
        T($"{o.N} × {Valley.Content.Goods[o.K].Name}",340,346,271,24,Milk,false,true);  // ↳ Ruft T auf
        T($"Güte {Valley.Content.Quality[o.Grade]}   ·   {free} frei",340,382,259,17,Sub);  // ↳ Ruft T auf
        T($"+{Euro.Show(o.Reward)}",600,358,139,32,Ochre,false,true,true);  // ↳ Ruft T auf
        RequestLine=warning==""?V.RequestOccasion(o):warning+" · vor Abholung prüfen";  // ↳ Anlass passend zu Betrieb, Ware, Jahreszeit und Jahr, eine Warnung geht vor (BP-065.30).
        T(RequestLine,258,423,484,17,warning==""?Milk:Ochre);  // ↳ Bei gefährdeter Abholung erhält die erste betroffene Frist Vorrang im Angebot.
        T($"Freier Markt heute   {Euro.Show(spot)}      /      Unterschied   {Cash(o.Reward-spot)}",258,460,487,17,Sub);  // ↳ Ruft T auf
        if(V.Shift){  // ↳ Führt den Zweig aus, wenn V.Shift
            ChoiceButton(235,505,246,41,"Selbst liefern",()=>App.Staff=false,!App.Staff);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(493,505,275,41,$"Mira   ·   {Many(4-S.Trips,"Weg","Wege")} frei",()=>App.Staff=true,  // ↳ Mira mit ihren freien Wegen, „1 Weg“ in der Einzahl (BP-105.06).
                blocked:(S.Trips<4)?null:"Mira hat ihre vier Fahrten verbraucht. Übernimm selbst oder warte auf die nächste Schicht.",selected:App.Staff,control:"Auftrag an Mira");  // ↳ Übergibt (S.Trips<4)?null:"Mira hat ihre vier…
        }else T("Selbst liefern oder Mira im Handel buchen (18 € je Schicht).",237,527,530,17,Fade);  // ↳ Ende von Bedingung V.Shift
        string info=deal!=null?$"{V.Courier(o).Name} holt am Dorfmarkt ab   ·   {Measures.Show(Decimals.From(deal.Metres),Unit.Metre)}   ·   ca. {deal.Minutes:0} min":  // ↳ Initialisiert info mit je nach deal!=null entweder $"{V.Courier(o)… oder V.Selling?"Ein…
            V.Selling?"Ein Verkauf ist bereits unterwegs.":V.IngredientHeld(o.K,o.Grade)?"Die Küche benötigt diese Charge.":  // ↳ Ergänzt den Wert für info
            free<o.N?GradeGap(o.N-free):  // ↳ Zu wenig Ware dieser Güte, „Es fehlt 1 Stück“ in der Einzahl.
            seller.Jobs.Count>0||seller.Next!=null||S.Earth!=null?"Erst laufende Arbeiten abschließen.":"Prüfe Schicht und Wege zum Markt.";  // ↳ Verknüpft die Teilausdrücke mit ||
        T(info,237,575,530,18,deal!=null?Ink:Rust);  // ↳ Ruft T auf
        Button(235,603,533,51,deal!=null?$"Lieferung starten   ·   {Euro.Show(o.Reward)}":"Lieferung nicht verfügbar",()=>{  // ↳ Bietet „Lieferung starten“ als Aktion an
            if(deal==null)return;  // ↳ Ohne Angebot kann keine Lieferung beginnen.
            if(V.TradeDealRisk(deal,false).Warning!=warning||V.LastFreshDay(deal)!=fresh){  // ↳ Ein anderer Fehlbestand oder eine neue Frist erfordert einen erneuten Blick.
                quoteStamp=null;App.Tell("Vorrat geändert. Prüfe die Kaufanfrage erneut.");return;  // ↳ Weder Ware noch Geld vor der erneuten Wahl festlegen.
            }  // ↳ Eine bekannte Lücke bleibt eine freie Entscheidung.
            quoteStamp=null;  // ↳ Auch nach abgewiesener Ladung das derzeitige Angebot einlesen.
            OfferAfterCheck(deal,()=>{if(App.Act(V.Ship(deal))){App.Open("");View.Track(seller);}});  // ↳ Der Versand vergleicht zusätzlich die konkreten Chargen und den Preis.
        },  // ↳ Ende von anonyme Funktion
            blocked:(deal!=null)?null:"Prüfe verfügbare Menge, Güte, Frist und freie Fahrt für diesen Auftrag.",primary:true,control:"Lieferung starten");  // ↳ Übergibt (deal!=null)?null:"Prüfe verfügbare Menge,…
        bool rush=deal!=null&&fresh<=o.Until;  // ↳ Nur eine rechtzeitig verfügbare Ladung besitzt eine eigene Frischefrist.
        string due=rush?$"Ladung bis Tag {fresh} haltbar.":"Du kannst die Anfrage auslassen.";  // ↳ Der Termin bezieht sich auf den Ladeschein des Angebots.
        T(rush?due+" Zahlung bei Übergabe.":  // ↳ Auch bei knapper Haltbarkeit wird erst am Markt bezahlt.
            "Zahlung bei Übergabe. "+due,237,677,530,16,rush?Rust:Fade);  // ↳ Ergänzt die Argumente von T
    }  // ↳ Ende von RequestCard

    static readonly string[] rateKinds=["Festpreis","Tagespreis"];  // ↳ Der bisherige Preis bleibt die erste Wahl.
    int slipChoice;string[] slipOptions=[];  // ↳ Die Auswahl selbst ist keine gespeicherte Änderung am Vertrag.
    void SpotCard(SupplyDeal d){  // ↳ Zeigt den aktuellen Kurs oder die tatsächliche Zahlung eines früheren Abends.
        Choice("deal.receipt",863,330,473,slipOptions,slipChoice,i=>{if(DisplayDeal==d&&i>=0&&i<slipOptions.Length)slipChoice=i;},  // ↳ Beim Wechsel darf kein fremder Beleg aufgerufen werden.
            "Marktpreis in der vereinbarten Güte und Stückpreis mit dem bei Abschluss festgelegten Aufschlag.");  // ↳ Früheren Preis und Menge getrennt zeigen.
        var receipt=slipChoice>0?d.Pickups![slipChoice-1]:(DealPickup?)null;var spot=receipt?.Spot;  // ↳ Ohne gewählten Beleg ist die Rechnung eine Momentaufnahme.
        decimal market=spot?.MarketUnit(d.Grade)??V.Game.Price(d.K,d.Grade),unit=spot?.Unit??V.PickupPrice(d)/d.Units;  // ↳ Die Auswahl eines früheren Abends verwendet niemals eine neue Marktnotierung.
        T($"Markt {Euro.Show(market)} · mit Aufschlag {Euro.Show(unit)}",863,391,473,17,Ink,true);  // ↳ Zeigt den Weg vom Gütepreis zum Vertrag.
        DealUnitLine=receipt is {} paid?$"{paid.Units} × {Euro.Show(unit)} = {Euro.Show(paid.Paid)}":$"{d.Units} × {Euro.Show(unit)} = {Euro.Show(unit*d.Units)}";  // ↳ Nur abgeholte Stücke wurden damals bezahlt.
        T(DealUnitLine,863,428,473,21,Green,true,true);  // ↳ Die Strafe wird nicht mit den Einnahmen verrechnet.
        T(receipt is {} booked?$"Tagespreis · Strafe {Euro.Show(booked.Fee)}":"Der Tagespreis kann bis zum Abend steigen oder fallen.",863,463,473,16,Ink,true);  // ↳ Die heutige Vorschau ist keine Garantie.
    }  // ↳ Ende der Tagespreisansicht.
    void DealPriceCard(){  // ↳ Beim Angebot und nach der Unterschrift dieselbe Grundlage zeigen.
        var d=DisplayDeal;  // ↳ Altverträge ohne Preisnachweis dürfen keinen heutigen Kurs als Basis bekommen.
        var rate=d==null?dealQuote!.Rate:d.Rate;  // ↳ Nur der Entwurf verwendet die heutige Marktlage.
        int grade=d?.Grade??draftGrade,units=d?.Units??dealQuote!.Units;  // ↳ Die Menge je Abholung hängt vom Betrieb ab.
        decimal price=d?.Price??dealQuote!.Price;  // ↳ Auch bei Teilabholung gilt dieser Wert für die volle Menge.
        T("Mindestgüte",863,302,217,20,Ink,false,true);  // ↳ Vor dem Abschluss ist die Untergrenze wählbar.
        if(d==null)Choice("deal.grade",1096,281,240,Valley.Content.Quality,grade,i=>draftGrade=i,  // ↳ Der nächste Bildaufbau berechnet Preis und alle Abende neu.
            "Höhere Güte zählt mit. Der Betrieb zahlt für jedes Stück den Preis der Mindestgüte.");  // ↳ Kein Aufpreis für bessere Ware.
        else T(Valley.Content.Quality[grade],1096,302,240,20,Green,false,true,true);  // ↳ Die Unterschrift bindet die Güte für alle offenen Termine.
        if(d?.Schedule.Spot==true)SpotCard(d);  // ↳ Die unverbindliche Vorschau wird nicht mit dem alten Preis bei Abschluss verwechselt.
        else{  // ↳ Beim Festpreis und beim Angebot gilt weiter der Preis des Unterschriftstags.
            if(rate!=null){  // ↳ Die Werte stammen aus dem ausgewiesenen Marktbeleg.
                T($"Tag {rate.Signed} · Markt je Stück in {Valley.Content.Quality[grade]}",863,353,326,17,Ink);  // ↳ Kurs am Tag der Zusage, nach Güte.
                T(Euro.Show(rate.MarketUnit),1193,353,143,17,Ink,false,false,true);  // ↳ Der damalige Kurs bleibt nach dem Laden erhalten.
                T("Abnehmer und Beziehung",863,387,326,17,Ink);  // ↳ Beide Aufschläge gemeinsam, einschließlich Cent-Rundung.
                T(Cash(rate.Unit-rate.MarketUnit),1193,387,143,17,Ink,false,false,true);  // ↳ Differenz statt einer zweiten Preisberechnung.
                DealUnitLine=$"{units} × {Euro.Show(rate.Unit)} = {Euro.Show(price)}";  // ↳ Die Rechnung bezieht sich auf den vollständigen Abend.
            }else DealUnitLine=$"{units} Stück für {Euro.Show(price)}";  // ↳ Bei Altverträgen ist nur die Gesamtsumme belegt.
            T(DealUnitLine,863,428,473,21,Green,true,true);  // ↳ Der Gesamtbetrag ist bei erfüllter Menge garantiert.
            T(draftCycle.Spot&&d==null?"Vergleich heute. Es gilt der Kurs am Abholabend.":grade==2?"Nur Premium zählt.": "Bessere Ware zählt zum selben Festpreis.",863,463,473,16,Ink,true);  // ↳ Auch gemischte Güten verdienen keinen Aufschlag.
        }  // ↳ Ende der einheitlichen Preisaufschlüsselung.
        if(d==null){  // ↳ Eine bestehende Vereinbarung lässt sich nicht rückwirkend umpreisen.
            LinkButton(850,494,253,43,"Marktverlauf für Güte A",()=>dealChart=true,size:16);  // ↳ Der Kursverlauf bleibt unabhängig von der Vertragsform abrufbar.
            Choice("deal.rate",1110,494,238,rateKinds,draftCycle.Spot?1:0,i=>draftCycle=draftCycle with{Spot=i==1},  // ↳ Die Preisregel ist Teil der geprüften Angebotskennung.
                "Festpreis ab Abschluss oder Marktpreis am Abholabend. Bei beiden bleiben Güte, Aufschlag, Strafe und Bonus fest.");  // ↳ Wahl vor der Unterschrift erklären.
            return;  // ↳ Nur laufende Verträge haben einen Kündigungseinstieg.
        }  // ↳ Ende der Preiswahl.
        if(d!=null&&d.Notice==null&&d.Done+d.Missed+1<d.Schedule.Count&&!V.FarmClosed){  // ↳ Ein Einzeltermin oder bereits letzter Abend lässt keine künftige Freigabe zu.
            LinkButton(850,494,253,43,"Marktverlauf für Güte A",()=>dealChart=true,size:16);  // ↳ Der Preisvergleich bleibt bei längeren Verträgen erhalten.
            LinkButton(1110,494,238,43,"Vertrag kündigen",()=>exitOffer=V.QuoteDealExit(d),size:16,advice:"Erst die Folgen für den nächsten und alle späteren Termine prüfen.");  // ↳ Die erste Auswahl ändert weder Ware noch Vertrag.
        }else LinkButton(888,494,426,43,"Marktverlauf für Güte A",()=>dealChart=true);  // ↳ Ohne Kündigungsoption bleibt die bisherige breite Taste.
    }  // ↳ Ende der Vertragsrechnung.

    DealExit? exitOffer;  // ↳ Die gelesenen Bedingungen sind nur für diese Karte gültig.
    internal string ExitSummary {get;private set;}="";  // ↳ Stellt die sichtbare Gegenüberstellung für die Bedienprobe bereit.
    void ExitCard(DealExit plan){  // ↳ Der alte Terminplan bleibt links, die Folgen für genau diesen Vertrag stehen rechts.
        var d=plan.Contract;var n=plan.Notice;string name=Valley.Content.Buyers[d.Buyer].Name;  // ↳ Bindet alle Angaben an denselben Haushalt.
        T($"Vertrag mit {name} kündigen?",841,230,518,22,Ink,false,true);  // ↳ Nennt den Empfänger vor dem verbindlichen Schritt.
        Box(841,267,518,180,new("e7eee6"),16);  // ↳ Die letzte Pflicht und die entfallenen Termine stehen beieinander.
        ExitSummary=$"Letzter Abend · Tag {plan.OriginalEnd} → Tag {n.LastDay}";  // ↳ Vergleicht das ursprüngliche und das geänderte Ende.
        T(ExitSummary,859,298,482,19,Green,false,true);  // ↳ Auch nach einem vorangegangenen Ausfall bleibt diese Pflicht bestehen.
        T($"Es bleiben {d.Units} × {Product(d.K)} am Tag {n.LastDay}.",859,339,482,17,Ink);  // ↳ Die Menge am nächsten Tag wird nicht reduziert.
        T((d.Schedule.Spot?"Volle Menge heute · ":"Volle Lieferung · ")+Euro.Show(V.PickupPrice(d)),859,377,482,17,Ink);  // ↳ Der bisherige Einzelpreis bleibt fest.
        T($"Bei Fehlmenge bis {Euro.Show(d.Penalty)} Strafe.",859,415,482,17,Ink);  // ↳ Der Betrag gilt nur am letzten tatsächlichen Abend.
        T($"{n.Released} × {d.Units} Stück entfallen · {(d.Schedule.Spot?"heute":"bis")} {Euro.Show(plan.ReleasedValue)}",841,477,518,17,Ink,false,true);  // ↳ Kein versprochener Erlös aus gestrichenen Abholungen.
        T($"Entfallender Bonus · {Euro.Show(plan.LostBonus)}",841,514,518,17,Ink);  // ↳ Ein bereits verwirkter Bonus zählt nicht doppelt.
        T($"Vorschuss {Euro.Show(plan.Advance)} · Erstattung {Euro.Show(plan.Refund)}",841,551,518,17,Ink);  // ↳ Dieser Vertragsweg nimmt keine Vorauszahlung an.
        T("Keine Gebühr. Frühere Zahlungen bleiben.",841,588,518,17,Ink);  // ↳ Heute bewegt sich kein Geld.
        Hint("Die nächste Abholung bleibt verbindlich. Danach endet nur dieser Vertrag. Andere Zusagen laufen weiter.",841,610,518,Ink,16,24);  // ↳ Die bekannte Abholregel bleibt einschließlich der Teilgrenze wirksam.
        Button(841,703,161,43,"Behalten",()=>exitOffer=null);  // ↳ Die Vorschau ohne Folgen verlassen.
        Button(1014,703,345,43,"Kündigung bestätigen",()=>{  // ↳ Erst nach der Gegenüberstellung darf der Hof kündigen.
            if(App.Panel!="village"||!dealView||DisplayDeal!=d||exitOffer!=plan)return;  // ↳ Eine alte Schaltfläche erreicht keinen fremden Vertrag.
            exitOffer=null;dealStamp=null;App.Act(V.CancelDeal(plan));  // ↳ Der Kern prüft die ursprünglichen Bedingungen vor jeder Änderung erneut.
        },primary:true);  // ↳ Ende der Kündigungsbestätigung.
    }  // ↳ Ende der Gegenüberstellung.

    void PriceHistory(string k){  // ↳ Definiert die Aktion PriceHistory
        bool contract=dealView&&DealRows.Count>0;  // ↳ Bei nicht nachgefragten Waren bleibt die Marktansicht erhalten.
        bool showChart=contract&&(dealChart||DisplayDeal is {} active&&active.K!=k);  // ↳ Andere Produkte sind nur ein Vergleich zum laufenden Vertrag.
        if(contract&&!showChart&&coldStamp!=(V,V.Revision,k)){coldStamp=(V,V.Revision,k);hasColdLots=S.Lots.Any(l=>l.K==k&&l.Store>0);}  // ↳ Keine Durchsicht aller Chargen je Bild.
        if(showChart)LinkButton(841,211,198,41,"Vertragspreis",()=>{dealChart=false;ChartGood(DisplayDeal?.K??k);});  // ↳ Zurück zur gebundenen Ware ohne Änderung des Vertrags.
        else if(contract&&hasColdLots)LinkButton(841,211,198,41,"Kühlware",()=>ShowPickupCold(DealRows[FirstVisibleDealRow].Day),control:"Abholkühlung");  // ↳ Direkter Zugang zur Heimfahrt für die Vertragsware.
        else T(contract?"Vertragsware":"Marktpreis",841,229,198,22,Ink,false,true);  // ↳ Die Auswahl rechts betrifft nur im Entwurf die Vertragsware.
        Choice("price-history",1050,211,309,productNames,chartIndex,i=>ChartGood(products[i]),"Schlusskurse der letzten 28 Tage und der aktuelle Einzelpreis.");  // ↳ Ruft Choice auf
        decimal now=V.Game.Price(k);  // ↳ Initialisiert now mit V.Game.Price(k)
        var history=F.Market[k].History;  // ↳ Initialisiert history mit F.Market[k].History
        int n=history.Count;  // ↳ Initialisiert n mit history.Count
        Box(841,268,518,288,new("e7eee6"),16);  // ↳ Ruft Box auf
        DealUnitLine="";  // ↳ Im Verlauf steht keine Preisrechnung.
        if(contract&&!showChart){DealPriceCard();return;}  // ↳ Nur der Rechenweg enthält die bindende Mindestgüte.
        T($"Güte A   /   1 Stück",863,299,263,17,Green);  // ↳ Ruft T auf
        T($"Jetzt   {Euro.Show(now)}",1122,299,209,22,Ink,false,true,true);  // ↳ Ruft T auf
        if(n==0){Hint("Nach der ersten Nacht kannst du die Preisentwicklung vergleichen.",866,380,452,Fade);return;}  // ↳ Führt den Zweig aus, wenn n==0
        decimal low=Math.Min(now,history.Min()),high=Math.Max(now,history.Max());  // ↳ Legt low, high vom Typ decimal an
        float H(decimal v)=>high==low?411:471-120f*(float)((v-low)/(high-low));  // ↳ Definiert die lokale Funktion H
        float X(int i)=>922+393f*i/n;  // ↳ Definiert die lokale Funktion X
        foreach(decimal value in new[]{low,high}.Distinct()){  // ↳ Verarbeitet jedes value aus new[]{low,high}.Distinct()
            float y=H(value);T(Euro.Show(value),843,y,73,14,Fade,false,false,true);  // ↳ Initialisiert y mit H(value)
            DrawLine(new(922,y),new(1316,y),new("c1cfc1"),1.5f);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Schleife über new[]{low,high}.Distinct()
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            Vector2 start=new(X(i),H(history[i])),end=new(X(i+1),H(i+1==n?now:history[i+1]));  // ↳ Legt start, end vom Typ Vector2 an
            DrawLine(start,end,Green,3,true);DrawCircle(start,3.8f,Green);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Zählschleife
        DrawCircle(new(X(n),H(now)),6,Rust);  // ↳ Ruft DrawCircle auf
        var mouse=GetLocalMousePosition();  // ↳ Initialisiert mouse mit GetLocalMousePosition()
        int at=mouse.X>=914&&mouse.X<=1323&&mouse.Y>=330&&mouse.Y<=488?Math.Clamp((int)Math.Round((mouse.X-922)*n/393f),0,n):n;  // ↳ Initialisiert at mit je nach mouse.X>=914&&mouse.X<… entweder Math.Clamp((int… oder n
        if(at<n){  // ↳ Führt den Zweig aus, wenn at<n
            DrawLine(new(X(at),338),new(X(at),487),Fade,1.4f);  // ↳ Ruft DrawLine auf
            DrawCircle(new(X(at),H(history[at])),6,Rust);  // ↳ Ruft DrawCircle auf
        }  // ↳ Ende von Bedingung at<n
        T($"Tag {F.Day-n}",872,513,110,15,Fade);  // ↳ Ruft T auf
        T(at==n?"Seit gestern   "+Cash(now-history[^1]):$"Tag {F.Day-n+at}   ·   {Euro.Show(history[at])}",987,513,235,17,Green,true);  // ↳ Ruft T auf
        T("Heute",1229,513,99,15,Fade,false,false,true);  // ↳ Zeichnet den Text „Heute“
    }  // ↳ Ende von PriceHistory
}  // ↳ Ende von Hud
