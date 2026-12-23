using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Prognose der Betriebsrechnung. A forecast reads the farm and never books, plans or reserves.
// Fixed payments are what the farm has already decided: planned shifts, loan instalments, the
// cooling of the store, the nightly premium of a crop insurance and the taxes the Finanzamt collects
// after the instalment (BP-071.10). The harvest is what each bed may bring at the earliest, valued at
// today's market price. Low assumes that nothing is sold, High that store and harvest are.
public sealed record PickupBudget(SupplyDeal Contract,DealWeek Deadline,int Units,decimal Sales,decimal Bonus,decimal FeeLimit);  // ↳ Ein alternatives Szenario neben dem freien Verkauf, keine zusätzliche Einnahme.
public sealed record ForecastDay(int Day,decimal Wages,decimal Instalment,decimal Interest,decimal Cooling,decimal Cover,  // ↳ Definiert den Datensatz ForecastDay
    int Beds,int Units,decimal Harvest,decimal HarvestCost,int Expiring,decimal Depreciation,decimal Low,decimal High)  // ↳ Übernimmt Beds vom Typ int
{  // ↳ Beginn von ForecastDay
    public decimal Tax {get;init;}  // ↳ Vorauszahlung, Nachzahlung und Zuschläge dieses Abends wie TaxTonight (BP-071.10).
    // In der Sanierung zahlt der Abend Steuern nur über dem geschützten Betrag. Tax sind dort die ohne Verkauf bezahlten
    // Forderungen, TaxOpen was danach offen bleibt (BP-072.06). Bis zum 23.12. zog die Prognose dort alle Steuern ab.
    public decimal TaxOpen {get;init;}  // ↳ Ohne Sanierung immer null.
    public decimal Fixed=>Wages+Instalment+Interest+Cooling+Cover+Tax;  // ↳ Alle festen Zahlungen des Tages, die Steuern eingeschlossen.
}  // ↳ Ende von ForecastDay
public sealed record MoneyForecast(int Day,decimal Cash,int StockUnits,decimal Stock,decimal StockCost,bool Recovery,  // ↳ Definiert den Datensatz MoneyForecast
    IReadOnlyList<ForecastDay> Days)  // ↳ Übernimmt Days vom Typ IReadOnlyList<ForecastDay>
{  // ↳ Beginn von MoneyForecast
    public decimal MissedPickup {get;init;}  // ↳ Heutiges Ausfallrisiko ohne weitere Verkäufe, getrennt von den festen Zahlungen.
    public decimal MissedAfterSale {get;init;}  // ↳ Beim Verkauf aller Vorräte kann die vor der Abholung verfügbare Kasse höher sein.
    public int CoolingShortDay {get;init;}  // ↳ Erster Tag mit einem wegen fehlender Mittel nicht mehr erreichbaren Kühlbonus.
    // Abend, an dem der Hof mit der Regel Betriebsaufgabe in der Sanierung endet, ohne Verkauf und mit dem Verkauf von
    // Lager und Ernte, sonst null. Danach bleibt die Kasse des Verlaufs stehen (BP-072.06). Bis zum 23.12. nannte die
    // Prognose das Ende nicht und rechnete Löhne und Ernte weiter.
    public int Closing {get;init;}  // ↳ Ohne Verkauf.
    public int ClosingAfterSale {get;init;}  // ↳ Mit Verkauf von Lager und Ernte.
    public ForecastDay? TaxBacklog=>Days.FirstOrDefault(d=>d.TaxOpen>0);  // ↳ Erster Abend, nach dem ohne Verkauf Steuern offen bleiben.
    public int Last=>Days[^1].Day;  // ↳ Last liefert Days[^1].Day
    public decimal Wages=>Days.Sum(d=>d.Wages);  // ↳ Wages liefert die Summe für Days
    public decimal Instalments=>Days.Sum(d=>d.Instalment);  // ↳ Instalments liefert die Summe für Days
    public decimal Interest=>Days.Sum(d=>d.Interest);  // ↳ Interest liefert die Summe für Days
    public decimal Cooling=>Days.Sum(d=>d.Cooling);  // ↳ Cooling liefert die Summe für Days
    public decimal Cover=>Days.Sum(d=>d.Cover);  // ↳ Cover liefert die Summe für Days
    public decimal Taxes=>Days.Sum(d=>d.Tax);  // ↳ Steuern aller Abende der Prognose.
    public decimal Fixed=>Days.Sum(d=>d.Fixed);  // ↳ Fixed liefert die Summe für Days
    public int Beds=>Days.Sum(d=>d.Beds);  // ↳ Beds liefert die Summe für Days
    public int Units=>Days.Sum(d=>d.Units);  // ↳ Units liefert die Summe für Days
    public decimal Harvest=>Days.Sum(d=>d.Harvest);  // ↳ Harvest liefert die Summe für Days
    public decimal HarvestCost=>Days.Sum(d=>d.HarvestCost);  // ↳ HarvestCost liefert die Summe für Days
    public int Expiring=>Days.Sum(d=>d.Expiring);  // ↳ Expiring liefert die Summe für Days
    public decimal Depreciation=>Days.Sum(d=>d.Depreciation);  // ↳ Depreciation liefert die Summe für Days
    public decimal Low=>Days[^1].Low;  // ↳ Low liefert Days[^1].Low
    public decimal High=>Days[^1].High;  // ↳ High liefert Days[^1].High
    // The first evening on which the planned payments exceed the cash if nothing is sold until then.
    public ForecastDay? Short=>Days.FirstOrDefault(d=>d.Low<0);  // ↳ Short liefert den ersten Treffer oder den Standardwert aus Days
    // Result of the period if store and harvest sell at today's market price, after taxes like the Betriebsrechnung.
    public decimal Result=>Stock-StockCost+Harvest-HarvestCost-Wages-Cooling-Cover-Interest-Depreciation-MissedAfterSale-Taxes;  // ↳ Ergebnis nach Steuern wie Statements.Result.
}  // ↳ Ende von MoneyForecast
// What a night expected of the evening of the day it opened, and of the evening six days later.
public sealed record ForecastNote(int Day,decimal Low,decimal High,decimal Fixed,decimal WeekLow,decimal WeekHigh);  // ↳ Definiert den Datensatz ForecastNote
// A closed day against its note. Paid are the fixed payments that were really booked.
public sealed record ForecastCheck(int Day,decimal Low,decimal High,decimal Planned,decimal Actual,decimal Income,decimal Paid,  // ↳ Definiert den Datensatz ForecastCheck
    decimal Other,decimal Borrowed,AmountLine[] Extras)  // ↳ Übernimmt Other vom Typ decimal
{  // ↳ Beginn von ForecastCheck
    public int Verdict=>Actual<Low?-1:Actual>High?1:0;  // ↳ Verdict liefert je nach Actual<Low entweder -1 oder Actual>High?1:0
}  // ↳ Ende von ForecastCheck
public sealed record WeekCheck(int From,int Day,decimal Low,decimal High,decimal Actual)  // ↳ Definiert den Datensatz WeekCheck
{  // ↳ Beginn von WeekCheck
    public int Verdict=>Actual<Low?-1:Actual>High?1:0;  // ↳ Verdict liefert je nach Actual<Low entweder -1 oder Actual>High?1:0
}  // ↳ Ende von WeekCheck

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int ForecastDays=7,ForecastNotes=14;  // ↳ Legt ForecastDays, ForecastNotes vom Typ int an
    // Mira on her standing days is a fixed payment as well. A day booked by hand counts here too.
    // Steuern und Zuschläge des Finanzamts sind ebenfalls fest, eine Erstattung bleibt Einnahme (BP-071.10).
    static readonly string[] FixedAccounts=["Löhne","Aushilfe","Kühlstrom","Kreditzinsen",CropCover.Premium,TaxBook.Tax,TaxBook.Charges];  // ↳ Der Abgleich zählt gezahlte Steuern zu den geplanten Zahlungen.

    // The earliest day a bed can be harvested: every missing night of growth still has to come.
    public int RipeDay(Tile bed)=>F.Day+Math.Max(0,bed.Definition.Days-bed.Age);  // ↳ RipeDay liefert F.Day+Math.Max(0,bed.Definition.Days-bed…
    // The wage that the roster books when the shift begins, decided exactly as BeginShift decides it.
    decimal WageDue(Worker w,int day){  // ↳ Definiert WageDue mit Rückgabetyp decimal
        if(PlannedShift(w,day) is not {} plan)return 0;  // ↳ Liefert 0, falls PlannedShift(w,day) is not {} plan
        if(day>F.Day)return ShiftWage(w.Rate,plan.Minutes);  // ↳ Liefert ShiftWage(w.Rate,plan.Minutes), falls day>F.Day
        if(w.Seen==day||w.Paid==day)return 0;  // ↳ Liefert 0, falls w.Seen==day||w.Paid==day
        int late=(int)Math.Ceiling(F.Minutes)-plan.Start;  // ↳ Initialisiert late mit (int)Math.Ceiling(F.Minutes)-plan.Start
        int minutes=plan.Kind=="Schicht"&&late>1?plan.Minutes-late:plan.Minutes;  // ↳ Initialisiert minutes mit je nach plan.Kind=="Schicht"&&lat… entweder plan.Minutes-late oder plan.Minutes
        return minutes<30?0:ShiftWage(w.Rate,minutes);  // ↳ Liefert je nach minutes<30 entweder 0 oder ShiftWage(w.Rate…
    }  // ↳ Ende von WageDue
    // Löhne eines Tages aus Dienstplan und Miras festen Tagen, heute nur, was noch nicht gebucht ist. Prognose und
    // Ruhefenster lesen denselben Betrag (BP-071.08, BP-071.10).
    decimal WagesOn(int day)=>Crew.Sum(w=>WageDue(w,day))+MiraDue(day);  // ↳ Wie BeginShift und Miras Tage.
    // Police eines Abends wie in CoverNight: jedes versicherte Beet im Freien zahlt für jede Nacht, in der es noch wächst.
    decimal CoverOn(int day)=>F.Tiles.Where(t=>!t.Ready&&Covered(t)&&day<RipeDay(t)).Sum(t=>CoverPremium(t,day));  // ↳ Berücksichtigt den Frühlingswechsel auch bei heute beitragsfreiem Frostschutz.
    // Goods valued as if they went to the market today, one after the other. Every further piece
    // of a product meets a fuller market, so a large store is never valued at the first price.
    decimal MarketWorth(Dictionary<string,int> valued,string k,int q,int n){  // ↳ Definiert MarketWorth mit Rückgabetyp decimal
        if(n<=0||q is <0 or >2||!F.Market.ContainsKey(k)||!Content.Goods.ContainsKey(k))return 0;  // ↳ Liefert 0, falls n<=0||q is <0 or >2||!F.Market…
        int from=valued.GetValueOrDefault(k);  // ↳ Initialisiert from mit valued.GetValueOrDefault(k)
        valued[k]=from+n;  // ↳ Setzt valued[k] auf from+n
        decimal sum=0;  // ↳ Initialisiert sum mit 0
        for(int i=0;i<n;i++)sum+=Game.Price(k,q,from+i);  // ↳ Wiederholt den Schritt, solange i<n
        return sum;  // ↳ Liefert sum
    }  // ↳ Ende von MarketWorth
    // A recovery plan takes half of the cash above the protected amount, as CloseCredit does.
    static (decimal Principal,decimal Interest) Recover(decimal cash,ref decimal carry,ref decimal debt){  // ↳ Definiert Recover mit Rückgabetyp (decimal Principal,decimal Interest)
        decimal payment=Math.Min(carry+debt,Euro.Round(Math.Max(0,cash-Financing.ProtectedCash)/2));  // ↳ Initialisiert payment mit den kleineren Wert aus (carry+debt,Euro.Round(Math.Max(0…
        decimal charge=Math.Min(carry,payment),principal=payment-charge;  // ↳ Legt charge, principal vom Typ decimal an
        carry-=charge;debt-=principal;  // ↳ Zieht charge von carry ab
        return (principal,charge);  // ↳ Liefert (principal,charge)
    }  // ↳ Ende von Recover
    // Steuern eines Abends wie TaxEvening: erst was von früheren Abenden offen blieb, dann die Forderungen des Abends in
    // ihrer Folge, bis eine nicht mehr passt. Solange nach der Rate Schuld bleibt, schützt die Sanierung 8,00 €, nach der
    // letzten Rate zahlt die ganze Kasse. Was nicht passt, bleibt in open für den nächsten Abend.
    static decimal Settle(ref decimal cash,List<decimal> open,IEnumerable<decimal> claims,bool crisis){  // ↳ Liefert die bezahlten Steuern.
        open.AddRange(claims);decimal keep=crisis?Financing.ProtectedCash:0,paid=0;int n=0;  // ↳ Ältere offene Beträge stehen vorn.
        while(n<open.Count&&cash-open[n]>=keep){cash-=open[n];paid+=open[n];n++;}  // ↳ Keine Überziehung und kein Griff in den Schutzbetrag.
        open.RemoveRange(0,n);return paid;  // ↳ Der Rest bleibt offen.
    }  // ↳ Ende von Settle

    public readonly record struct ColdWait(int Until,int Ready,int Nights,decimal RoomCost,int Heat,int Stopped,string Reason);  // ↳ Heute bekannte Kühlung für eine einzelne Charge ohne vorgemerkte Heimfahrt.
    ColdWait ColdLife(Lot lot,Dictionary<int,NightQuote>[] cooling,int target){  // ↳ Nur vollständig gewonnene Kühltage verlängern die Haltbarkeit.
        int until=lot.Until,credit=lot.Cooling,cap=ExtraLimit(lot)*3,mode=Cold(lot.Store)!.Mode;  // ↳ Teilgutschriften und Höchstgrenze bleiben nach Laden erhalten.
        int ready=0,nights=0,stop=0;string reason="";decimal cost=0;  // ↳ Stromkosten des ganzen Schuppens bis zur ersten geeigneten Heimfahrt.
        for(int i=0;i<cooling.Length&&until>=F.Day+i;i++){  // ↳ Bereits verdorbene Ware kann keine späteren Kühltage gewinnen.
            var quote=cooling[i][lot.Store];nights++;  // ↳ Limite, Batterie, Hitze und Kasse wie in der Betriebsprognose.
            if(quote.Enabled)cost+=quote.Cost;  // ↳ Kein Stromaufwand für gesperrte Nächte.
            else if(stop==0&&credit<cap){stop=F.Day+i;reason=quote.Reason;}  // ↳ Ersten tatsächlichen Hinderungsgrund behalten.
            int next=quote.Enabled?Math.Min(credit+mode,cap):credit;  // ↳ Gleiche Dritteltage wie beim nächtlichen Wareneingang.
            until+=next/3-credit/3;credit=next;  // ↳ Die frühere Gutschrift nicht erneut zählen.
            if(until>=target){ready=F.Day+i+1;break;}  // ↳ Ein Gewinn über Nacht gilt erst ab dem folgenden Morgen.
            if(credit>=cap)break;  // ↳ Nach Erreichen der Höchstdauer hilft Warten nicht mehr.
        }  // ↳ Ende der bedingten Kühlfolge.
        return new(until,ready,nights,cost,target==int.MaxValue?0:HeatCoolingShare,stop,reason);  // ↳ Keine Wetterkenntnis für spätere Nächte behaupten.
    }  // ↳ Ende der Haltbarkeitsrechnung.
    void LimitWornCooling(Dictionary<int,NightQuote>[] plans,int i){  // ↳ Keine weiteren Kühlgewinne oder Stromausgaben nach einem absehbaren Ausfall.
        if(!UpkeepRule||i==0)return;  // ↳ Für heute prüft bereits der wirkliche Kühlplan den Zustand.
        foreach(var night in plans[i].Values){  // ↳ Nur Räume prüfen, die bei höchster Belastung überhaupt ausfallen können.
            int id=night.Site,wear=WearOf(id);if(!night.Enabled||wear+4*i<WearFail)continue;  // ↳ Alter, Nutzung, Intensivbetrieb und Sommer ergeben zusammen höchstens vier Punkte.
            for(int prior=0;prior<i&&wear<WearFail;prior++)wear=NightWear(wear,Cold(id)!,plans[prior][id].Enabled,F.Season==1);  // ↳ Tatsächliche Betriebsmöglichkeit je voriger Nacht, bei weiterhin heutigen Bedingungen.
            if(wear<WearFail)continue;  // ↳ Der letzte durchführbare Lauf zählt noch.
            if(ReferenceEquals(plans[i],plans[i-1]))plans[i]=new(plans[i]);  // ↳ Die wiederverwendete Prognose früherer Nächte bleibt unverändert.
            plans[i][id]=night with{Enabled=false,Reason="Ausgefallen",Extra=0,Saved=0};  // ↳ Die Reparatur ist freiwillig und wird nicht vorweggenommen.
        }  // ↳ Ende der Kühlzimmer.
    }  // ↳ Ende der Verschleißprüfung.
    // Bestand vor der Nacht night der Prognose: Jede Charge in einer Kühlzelle sammelt in den geplanten Nächten davor
    // Kühlguthaben und Haltbarkeit wie in CoolAtDusk und ColdLife, bis zu ihrer höchsten Kühldauer. Verdorbene Ware fällt weg.
    List<Lot> ColdStock(Dictionary<int,NightQuote>[] plans,int night){  // ↳ Offener Befund aus Paket 4: Kühlstrom auch für Ware, die nichts mehr aufnimmt (BP-071.08).
        var stock=new List<Lot>(S.Lots.Count);  // ↳ Der Spielstand bleibt unverändert, die Prognose rechnet mit Kopien.
        foreach(var lot in S.Lots){  // ↳ Jede Charge einzeln, wie die Abendbuchung.
            if(Cold(lot.Store) is not {} room||!plans[0].ContainsKey(lot.Store)){stock.Add(lot);continue;}  // ↳ Ware außerhalb einer Kühlzelle zählt für den Kühlstrom ohnehin nicht.
            int until=lot.Until,credit=lot.Cooling,cap=ExtraLimit(lot)*3;bool spoiled=false;  // ↳ Startwerte wie in ColdLife.
            for(int i=0;i<night&&!spoiled;i++){  // ↳ Nur die Nächte vor der betrachteten.
                if(until<F.Day+i){spoiled=true;break;}  // ↳ Die Charge war schon vor dieser Nacht verdorben.
                if(!plans[i][lot.Store].Enabled||credit>=cap)continue;  // ↳ Ohne Kühlung oder an der Höchstdauer wächst nichts.
                int next=Math.Min(credit+room.Mode,cap);until+=next/3-credit/3;credit=next;  // ↳ Dieselbe Rechnung wie AdvanceCredit und CoolAtDusk.
            }  // ↳ Ende der Nächte davor.
            if(!spoiled&&until>=F.Day+night)stock.Add(lot with{Cooling=credit,Until=until});  // ↳ Nur Ware, die die betrachtete Nacht erreicht, mit ihrem dann gültigen Guthaben.
        }  // ↳ Ende der Chargen.
        return stock;  // ↳ ProjectCooling zählt daraus nur Ware unter ihrer Höchstdauer.
    }  // ↳ Ende von ColdStock
    Dictionary<int,NightQuote>[] CoolingOutlook(int days,decimal spend,out bool interrupted){  // ↳ Heutige Anschaffung vor der Kühlabrechnung ansetzen.
        var plans=new Dictionary<int,NightQuote>[days];  // ↳ Ablauf und Kasse lesen dieselbe unverbindliche Vorschau.
        var current=CoolingPlan();  // ↳ Zum Vergleich die tatsächlich verfügbare Kühlung vor dem Kauf lesen.
        plans[0]=(spend==0?current:ProjectCooling(0,0,0,budget:new(F.Money-spend,F.Log.Cost+spend))).ToDictionary(q=>q.Site);  // ↳ Den neuen Kassenstand und den Tagesrahmen gemeinsam prüfen.
        interrupted=spend>0&&current.Any(q=>q.Enabled&&!plans[0][q.Site].Enabled);  // ↳ Ein zusätzlicher Ausfall darf nicht als bloße Ersparnis erscheinen.
        for(int i=1;i<days;i++){  // ↳ Die Vortagsladung ist frühestens am nächsten Tag verfügbar.
            var last=plans[i-1];  // ↳ Kein Zugriff auf einen veränderten Spielstand.
            bool changed=last.Values.Any(q=>q.Recharge>0||q.Enabled&&q.Discharge>0||q.Pump>0);  // ↳ Nach einem Pumpenlauf nur die Restladung fortschreiben, keine weiteren Gaben unterstellen.
            var stock=ColdStock(plans,i);  // ↳ Ware, die in dieser Nacht noch da ist und Kühlung aufnimmt, nach den geplanten Nächten davor.
            bool aged=last.Values.Any(q=>q.Eligible!=stock.Where(l=>l.Store==q.Site&&Chillable(l)).Sum(InRoom));  // ↳ Eine Charge hat ihre höchste Kühldauer erreicht oder ist verdorben.
            if(!changed&&!aged){plans[i]=last;LimitWornCooling(plans,i);continue;}  // ↳ Bei gleichem Zustand bleiben die folgenden Nächte identisch, etwa auf Höfen ohne Speicher.
            plans[i]=ProjectCooling(0,0,0,previous:last,stock:stock).ToDictionary(q=>q.Site);LimitWornCooling(plans,i);  // ↳ Entladene Reserven, wirksame Tageslimits und der kleinere Kühlbestand auch für spätere Nächte.
        }  // ↳ Ende der unverbindlichen Folge.
        return plans;  // ↳ Weder Geld noch gespeicherte Energie ändern sich.
    }  // ↳ Ende der Kühlprognose.
    // Die Kasse nach den Löhnen eines Tages. Mira und jede Schicht zahlen beim Antritt, in der Reihenfolge ihres
    // Beginns wie in StepCrew. Reicht die Kasse für einen Lohn nicht, fällt die Schicht aus und das Geld bleibt.
    decimal AfterWages(decimal cash,int day){  // ↳ Codeprüfung vom 20.12.: Die Löhne gehen morgens ab, die Kühlung zahlt erst am Abend.
        var due=Crew.Select(w=>(Start:PlannedShift(w,day)?.Start??0,Wage:WageDue(w,day))).Prepend((Start:MiraMorning,Wage:MiraDue(day)));  // ↳ Mira tritt um 6 Uhr an, die Angestellten zu ihrer geplanten Minute.
        foreach(var (_,wage) in due.Where(x=>x.Wage>0).OrderBy(x=>x.Start))if(cash>=wage)cash-=wage;  // ↳ Dieselbe Deckungsprüfung wie BeginShift und Hire, Gleichstand in der Reihenfolge von StepCrew.
        return cash;  // ↳ Was am Abend für Kühlung, Abholung, Police und Kredit bleibt.
    }  // ↳ Ende der Lohnfolge.
    int CoolingRisk(Dictionary<int,NightQuote>[] plans,List<ForecastDay> budget,decimal cash,decimal spent){  // ↳ Den finanziellen Bedarf im Plan stehen lassen, bei der Haltbarkeit aber nur erreichbare Kühlung anrechnen.
        decimal delta=0;int first=0;  // ↳ Ausgefallene Schichten und Netzzahlungen lassen mehr Geld für Folgetage übrig.
        for(int i=0;i<plans.Length;i++){  // ↳ Auch heute gehen noch ausstehende Löhne vor der Kühlung am Abend ab.
            int day=budget[i].Day;decimal start=i==0?cash:Math.Max(0,budget[i-1].Low+delta);  // ↳ Kasse zu Tagesbeginn: heute der jetzige Stand nach dem Kauf, sonst der Vorabend ohne zusätzliche Verkäufe.
            decimal funds=AfterWages(start,day);delta+=budget[i].Wages-(start-funds);  // ↳ Die Kühlung zahlt aus dem Rest nach den Löhnen. Ein nicht gezahlter Lohn bleibt in der Kasse.
            if(first==0&&funds>=budget[i].Cooling)continue;  // ↳ Solange nichts ausfällt, gilt der normale Ladeverlauf.
            var actual=ProjectCooling(0,0,0,previous:i==0?null:plans[i-1],budget:new(funds,(i==0?spent:0)+start-funds),stock:i==0?null:ColdStock(plans,i)).ToDictionary(q=>q.Site);  // ↳ Heute mit dem wirklichen Speicher, danach mit der ausgebliebenen Entladung der Vornacht.
            var planned=plans[i];plans[i]=actual;LimitWornCooling(plans,i);  // ↳ Auch die Rechnung bei Geldmangel muss frühere Ausfälle berücksichtigen.
            if(first==0&&planned.Values.Any(q=>q.Enabled&&!actual[q.Site].Enabled))first=day;  // ↳ Den ersten tatsächlichen Ausfall zur Erklärung der Lagerfrist merken.
            delta+=budget[i].Cooling-actual.Values.Where(q=>q.Enabled).Sum(q=>q.Cost);  // ↳ Eine ausgefallene Kühlung bezahlt keinen Netzstrom.
        }  // ↳ Ende des Verlaufs mit begrenzten Mitteln.
        return first;  // ↳ Null steht für keinen zusätzlichen Ausfall.
    }  // ↳ Ende der Prüfung der finanzierbaren Kühlung.
    public IReadOnlyList<PickupBudget> ForecastPickups(){  // ↳ Für dieselbe kommende Woche wie die Betriebsrechnung, ohne neue Reservierung.
        List<PickupBudget> result=[];  // ↳ Keine Schätzung wird ins Kassenbuch eingetragen.
        foreach(var contract in Contracts){  // ↳ Nur bereits unterschriebene Verträge gehören in die Vorschau.
            if(contract.Next-F.Day>=ForecastDays)break;  // ↳ Die Verträge sind nach ihrem nächsten Abend geordnet.
            bool complete=contract.Missed==0&&contract.Notice==null;decimal price=PickupPrice(contract);  // ↳ Bei variabler Vergütung ist allein der heutige Kurs bekannt.
            foreach(var row in RemainingDealWeeks(contract)){  // ↳ Lager und Reife einschließlich konkurrierender Zusagen genau wie im Dorfhandel aufteilen.
                if(row.Day-F.Day>=ForecastDays)break;  // ↳ Keine Einnahme vor dem eigentlichen Abholabend.
                int units=row.Evening.ExpectedPickup;bool full=units==contract.Units;  // ↳ Eine verfehlte Teilgrenze lässt die Ware für den Folgetermin frei.
                complete&=full;  // ↳ Spätere Überschüsse heilen keinen ausgefallenen Abend.
                decimal sales=full?price:units==0?0:price/contract.Units*units;  // ↳ Ältere Gesamtpreise bleiben ungeteilt. Teilzahlung nur für tatsächliche Stücke.
                decimal bonus=complete&&row.Week==contract.Schedule.Count?contract.Bonus:0;  // ↳ Genau ein Schlussbonus bei einer durchgehend erfüllbaren Vereinbarung.
                result.Add(new(contract,row,units,sales,bonus,full?0:contract.Penalty));  // ↳ Die mögliche Strafe hängt am einzelnen Abend und vor Ort an der vorherigen Kasse.
            }  // ↳ Ende des Vertragsplans.
        }  // ↳ Ende der unterschriebenen Vereinbarungen.
        return result.OrderBy(x=>x.Deadline.Day).ToArray();  // ↳ Abwechselnde Abnehmer in der tatsächlichen zeitlichen Folge darstellen.
    }  // ↳ Ende des Abholvergleichs.
    public MoneyForecast Forecast(int days=ForecastDays)=>CashPlan(days,0);  // ↳ Das Hofbuch bleibt beim aktuellen Kassenstand.
    public MoneyForecast? AfterExpense(decimal spend)=>Euro.Valid(spend)&&spend<=F.Money&&Euro.Valid(F.Log.Cost+spend)?CashPlan(ForecastDays,spend):null;  // ↳ Bei einem heute unmöglichen Kauf keinen Verlauf vortäuschen.
    MoneyForecast CashPlan(int days,decimal spend)=>CashPlan(days,spend,out _);  // ↳ Bisherige Aufrufer benötigen keine Einzelprognose je Kühlzelle.
    MoneyForecast CashPlan(int days,decimal spend,out Dictionary<int,NightQuote>[] cooling){  // ↳ Die Rechnung verwendet vorhandene Verpflichtungen und keine hypothetischen neuen Erträge.
        if(days is <1 or >28)throw new ArgumentOutOfRangeException(nameof(days));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls days is <1 or >28
        var book=Books;  // ↳ Initialisiert book mit Books
        int today=F.Day,last=today+days-1;  // ↳ Legt today, last vom Typ int an
        var loan=S.Finance?.Loan;  // ↳ Initialisiert loan mit S.Finance?.Loan
        bool recovery=loan is {Crisis:not 0};  // ↳ Initialisiert recovery mit loan is {Crisis:not 0}
        var dues=loan==null||recovery?[]:loan.Schedule(today).Select(d=>d with{Day=Math.Max(d.Day,today)}).Where(d=>d.Day<=last).ToArray();  // ↳ Initialisiert dues mit je nach loan==null||recovery entweder [] oder loan.Schedule…
        decimal lowCarry=loan?.Carry??0,lowDebt=loan?.Principal??0,highCarry=lowCarry,highDebt=lowDebt;  // ↳ Legt lowCarry, lowDebt, highCarry, highDebt vom Typ decimal an
        cooling=CoolingOutlook(days,spend,out bool interrupted);  // ↳ Dieselbe Kühlplanung speist beide Kassenverläufe.
        Dictionary<string,int> valued=new(StringComparer.Ordinal);  // ↳ Initialisiert valued mit eine neue Instanz mit (StringComparer.Ordinal)
        decimal worth=0;int stored=0;  // ↳ Initialisiert worth mit 0
        foreach(var g in S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g.Key.K,StringComparer.Ordinal).ThenBy(g=>g.Key.Q)){  // ↳ Verarbeitet jedes g aus S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g…
            int n=g.Sum(l=>l.N);  // ↳ Initialisiert n mit die Summe für g
            decimal value=MarketWorth(valued,g.Key.K,g.Key.Q,n);  // ↳ Initialisiert value mit MarketWorth(valued,g.Key.K,g.Key.Q,n)
            if(value>0){worth+=value;stored+=n;}  // ↳ Führt den Zweig aus, wenn value>0
        }  // ↳ Ende von Schleife über S.Lots.GroupBy(l=>(l.K,l.Q))…
        decimal held=S.Lots.Select(l=>l.Origin).Distinct().Sum(id=>book.Lots.GetValueOrDefault(id)?.Value??0);  // ↳ Initialisiert held mit die Summe für S.Lots.Select(l=>l.Origin).Distinct()
        var ripe=F.Tiles.Where(t=>t.Bed&&t.Crop!="").Select(t=>(Bed:t,Day:RipeDay(t))).Where(x=>x.Day<=last)  // ↳ Initialisiert ripe mit ein Array aus F.Tiles.Where(t=>t.Bed&&t.Crop!="").Select…
            .Select(x=>(x.Bed,x.Day,Units:Game.HarvestUnits(x.Bed),Grade:Game.Grade(x.Bed))).ToArray();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Bed&&t…
        var list=new List<ForecastDay>(days);  // ↳ Initialisiert list mit ein neues Objekt vom Typ List<ForecastDay>
        decimal low=F.Money-spend,high=low+worth,missed=0,afterSale=0;  // ↳ Den Einmalpreis vor dem ersten Abend in beiden Varianten genau einmal abziehen.
        // Betriebsaufgabe wie CloseLoan und GiveUp: Jede Sanierungsrate schiebt das Ende auf eine Woche nach ihr, frühestens
        // vier Wochen nach Beginn der Sanierung. Ohne Rate endet der Hof an diesem Abend, danach steht die Zeit still.
        int end=ClosingDay(),lowEnd=end,highEnd=end,lowClosed=0,highClosed=0;  // ↳ Ohne Regel oder Sanierung null.
        List<decimal> lowTaxes=[],highTaxes=[];  // ↳ In der Sanierung offen gebliebene Steuern je Verlauf.
        int Ends(int until,(decimal Principal,decimal Interest) paid,decimal left,int day,ref int closed){  // ↳ Nächster letzter Abend eines Verlaufs.
            if(until==0)return 0;  // ↳ Nach der letzten Rate endet nichts mehr.
            if(paid.Principal+paid.Interest>0)return left>0?Math.Max(loan!.Crisis+Financing.Recovery,day+Financing.Silence):0;  // ↳ Eine Rate verschiebt das Ende, die letzte beendet die Sanierung.
            if(day>=until)closed=day;  // ↳ Ohne Rate endet der Hof heute Abend.
            return until;  // ↳ Sonst bleibt der Tag.
        }  // ↳ Ende von Ends
        for(int day=today;day<=last;day++){  // ↳ Wiederholt den Schritt, solange day<=last
            decimal night=cooling[day-today].Values.Where(q=>q.Enabled).Sum(q=>q.Cost);  // ↳ Den Netzanteil genau dieses Tages abziehen.
            decimal wages=WagesOn(day);  // ↳ Löhne dieses Tages, dieselbe Rechnung wie im Ruhefenster.
            var beds=ripe.Where(x=>x.Day==day).ToArray();  // ↳ Initialisiert beds mit ein Array aus ripe.Where(x=>x.Day==day)
            decimal harvest=beds.GroupBy(x=>(x.Bed.Crop,x.Grade)).OrderBy(g=>g.Key.Crop,StringComparer.Ordinal).ThenBy(g=>g.Key.Grade)  // ↳ Initialisiert harvest mit die Summe für beds.GroupBy(x=>(x.Bed.Crop,x.Grade))…
                .Sum(g=>MarketWorth(valued,g.Key.Crop,g.Key.Grade,g.Sum(x=>x.Units)));  // ↳ Ergänzt die Argumente von beds.GroupBy(x=>(x.Bed.Crop…
            decimal cost=beds.Sum(x=>book.Centres.GetValueOrDefault(x.Bed.Id)?.Value??0);  // ↳ Initialisiert cost mit die Summe für beds
            decimal wear=book.Assets.Sum(a=>a.Worn(day)-a.Worn(day-1));  // ↳ Initialisiert wear mit die Summe für book.Assets
            decimal cover=CoverOn(day);  // ↳ Police dieses Abends für alle noch wachsenden versicherten Beete.
            if(day==today){  // ↳ Nur der aktuelle Abholabend hat einen überprüfbaren Hausbestand.
                missed=MissedPickupRisk(low-wages-night);  // ↳ Der Vertrag wird nach der Kühlung und vor Police und Kredit abgerechnet.
                afterSale=MissedPickupRisk(high+harvest-wages-night,true);  // ↳ Beim Verkauf zum Marktpreis bleibt keine zusätzliche Ernte zur Nachlieferung.
                low-=missed;high-=afterSale;  // ↳ Setzt das Ausfallrisiko einmalig an, ohne einen festen Ausgabeposten zu erfinden.
            }  // ↳ Ende der heutigen Risikoschätzung
            bool lowOn=lowClosed==0,highOn=highClosed==0,gone=!lowOn&&!highOn;  // ↳ Nach dem Ende des Hofs bucht ein Verlauf nichts mehr.
            if(lowOn)low-=wages+night+cover;if(highOn)high+=harvest-wages-night-cover;  // ↳ Löhne, Kühlstrom und Police, mit Verkauf dazu die Ernte.
            (decimal Principal,decimal Interest) none=(0,0);  // ↳ Ein beendeter Hof zahlt keine Rate.
            var due=!lowOn?none:recovery?Recover(low,ref lowCarry,ref lowDebt):  // ↳ In der Sanierung die Hälfte über 8,00 €, sonst die Raten des Plans.
                (Principal:dues.Where(d=>d.Day==day).Sum(d=>d.Principal),Interest:dues.Where(d=>d.Day==day).Sum(d=>d.Interest));  // ↳ Ergänzt den Wert für due
            var top=!highOn?none:recovery?Recover(high,ref highCarry,ref highDebt):due;  // ↳ Mit Verkauf eine eigene Sanierungsrate.
            low-=due.Principal+due.Interest;high-=top.Principal+top.Interest;  // ↳ Zieht due.Principal+due.Interest von low ab
            if(end>0&&lowOn)lowEnd=Ends(lowEnd,due,lowDebt+lowCarry,day,ref lowClosed);  // ↳ Ohne Verkauf.
            if(end>0&&highOn)highEnd=Ends(highEnd,top,highDebt+highCarry,day,ref highClosed);  // ↳ Mit Verkauf.
            decimal tax=TaxDueOn(day),owed=0;  // ↳ Das Finanzamt kommt nach der Rate wie in CloseCredit, mit demselben Betrag wie in der Hofkasse (BP-071.10).
            if(recovery){  // ↳ In der Sanierung Forderung für Forderung wie TaxEvening, am Abend des Endes nichts mehr.
                var claims=TaxClaimsOn(day).Select(c=>c.Amount).ToArray();  // ↳ Die Forderungen des Abends in der Folge der Zahlung.
                tax=lowOn&&lowClosed==0?Settle(ref low,lowTaxes,claims,lowDebt+lowCarry>0):0;  // ↳ Ohne Verkauf bezahlt.
                if(highOn&&highClosed==0)Settle(ref high,highTaxes,claims,highDebt+highCarry>0);  // ↳ Mit Verkauf eigener Rest.
                owed=lowClosed==0?lowTaxes.Sum():0;  // ↳ Nach dem Ende des Hofs zählt nichts mehr.
            }else{low-=tax;high-=tax;}  // ↳ Beide Verläufe zahlen dieselben Steuern, ein Verkauf ändert sie nicht.
            list.Add(new(day,gone?0:wages,due.Principal,due.Interest,gone?0:night,gone?0:cover,gone?0:beds.Length,gone?0:beds.Sum(x=>x.Units),gone?0:harvest,gone?0:cost,0,wear,low,high){Tax=tax,TaxOpen=owed});  // ↳ Der Tag führt die bezahlten Steuern als feste Zahlung.
        }  // ↳ Ende von Zählschleife
        int coolingShort=CoolingRisk(cooling,list,F.Money-spend,F.Log.Cost+spend);  // ↳ Unterdeckung sichtbar lassen und den stillstehenden Schuppen bei der Haltbarkeit beachten.
        int[] expiring=new int[days];  // ↳ Initialisiert expiring mit new int[days]
        foreach(var l in S.Lots){  // ↳ Verarbeitet jedes l aus S.Lots
            int inside=cooling[0].ContainsKey(l.Store)?InRoom(l):0;  // ↳ Eine heute gesperrte Zelle kann nach dem Laden am nächsten Tag wieder laufen.
            if(l.N>inside&&l.Until<=last)expiring[Math.Max(l.Until,today)-today]+=l.N-inside;  // ↳ Ergänzt expiring[Math.Max(l.Until… um l.N-inside, falls l.N>inside&&l.Until<=last
            if(inside<=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls inside<=0
            int until=ColdLife(l,cooling,int.MaxValue).Until;  // ↳ Gleiche Fortschreibung für die Kassenprognose und die Wartezeit vor einer Heimfahrt.
            if(until<=last)expiring[Math.Max(until,today)-today]+=inside;  // ↳ Einmalig nach der letzten möglichen Kühlung ausbuchen.
        }  // ↳ Ende von Schleife über S.Lots
        for(int i=0;i<days;i++)if(expiring[i]>0)list[i]=list[i] with{Expiring=expiring[i]};  // ↳ Verluste auch dann zeigen, wenn das Netz nach Verbrauch der Reserve zu teuer ist.
        return new(today,F.Money-spend,stored,worth,held,recovery,list){MissedPickup=missed,MissedAfterSale=afterSale,CoolingShortDay=interrupted?today:coolingShort,  // ↳ Den ersten gefährdeten Kühltag mit dem verfügbaren Betrag ausgeben.
            Closing=lowClosed,ClosingAfterSale=highClosed};  // ↳ Ende des Hofs je Verlauf.
    }  // ↳ Ende von Forecast

    static string Pieces(int n)=>$"{n} Stück";  // ↳ Pieces liefert $"{n} Stück"
    // Folgen eines Engpasses in der Reihenfolge des Abends: Schicht, Rate, Police, Finanzamt. Zwei Folgen verbindet „oder“.
    static string ShortFollows(MoneyForecast f){  // ↳ Wie bisher für Schicht und Rate, Police und Steuern nur, wenn sie in der Woche anfallen.
        List<string> follows=["fällt eine Schicht aus","eine Rate bleibt offen"];  // ↳ Die bisherigen Folgen bleiben wörtlich erhalten.
        if(f.Cover>0)follows.Add("die Ernteversicherung endet");  // ↳ Ein ungedeckter Beitrag beendet die Police.
        if(f.Taxes>0)follows.Add("das Finanzamt erhebt Säumniszuschlag");  // ↳ Eine offene Steuer kostet je angefangenen Monat 1 % (BP-071.10).
        return string.Join(", ",follows[..^1])+" oder "+follows[^1];  // ↳ „A oder B“, „A, B oder C“.
    }  // ↳ Ende von ShortFollows
    static string BedCount(int n)=>n==1?"1 Beet":$"{n} Beete";  // ↳ BedCount liefert je nach n==1 entweder "1 Beet" oder $"{n} Beete"
    // The forecast in sentences. Every figure is one of the forecast itself.
    public IReadOnlyList<string> ExplainForecast(MoneyForecast f){  // ↳ Definiert ExplainForecast mit Rückgabetyp IReadOnlyList<string>
        List<string> text=[];  // ↳ Initialisiert text mit []
        string until=$"Tag {f.Last}",span=f.Days.Count==1?"des Tages":$"der {f.Days.Count} Tage";  // ↳ Legt until, span vom Typ string an
        if(f.MissedAfterSale>0)text.Add($"Heutige Vertragsstrafe bei jetzigem Vorrat {Euro.Show(f.MissedPickup)}, bei komplettem Abverkauf {Euro.Show(f.MissedAfterSale)}. Ohne mögliche Vertragserlöse, auch aus Teilmengen.");  // ↳ Zeigt die Annahme auch bei einer sonst vollen Erklärungsspalte zuerst.
        if(f.Recovery)text.Add($"Der Hof ist in der Sanierung. Die Bank nimmt jeden Abend die Hälfte der Kasse über {Euro.Show(Financing.ProtectedCash)}, bis der Kredit getilgt ist.");  // ↳ Die Regel der Bank.
        if(f.Closing>0)text.Add($"Ohne Verkäufe endet der Hof am Abend von Tag {f.Closing}, weil dann eine ganze Woche keine Sanierungsrate geflossen ist."+  // ↳ Wie Ratenplan und Hofkasse (BP-072.06).
            (f.Stock+f.Harvest<=0?"":f.ClosingAfterSale==0?" Verkaufst du Lager und Ernte zum heutigen Marktpreis, fließt eine Rate und der Hof bleibt.":  // ↳ Mit Verkauf gerettet.
            $" Auch mit dem Verkauf von Lager und Ernte endet er am Abend von Tag {f.ClosingAfterSale}."));  // ↳ Oder auch dann verloren.
        if(f.TaxBacklog is {} owed)text.Add($"Ohne Verkäufe bleiben am Abend von Tag {owed.Day} Steuern von {Euro.Show(owed.TaxOpen)} offen. In der Sanierung nimmt die Bank zuerst die Hälfte über {Euro.Show(Financing.ProtectedCash)}, "+  // ↳ Warum das Finanzamt leer ausgeht.
            $"und {Euro.Show(Financing.ProtectedCash)} bleiben auch vor dem Finanzamt geschützt. Auf offene Steuern erhebt das Finanzamt Säumniszuschlag.");  // ↳ Folge wie in der Hofkasse.
        if(f.Fixed==0)text.Add($"Bis {until} stehen keine festen Zahlungen an.");  // ↳ Ergänzt $"Bis {until} stehen keine… in text, falls f.Fixed==0
        else{  // ↳ Führt den Alternativzweig aus
            List<string> parts=[];  // ↳ Initialisiert parts mit []
            decimal mira=f.Days.Sum(d=>MiraDue(d.Day));  // ↳ Initialisiert mira mit die Summe für f.Days
            if(f.Wages>0)parts.Add($"Löhne {Euro.Show(f.Wages)}"+(mira>0?$", davon Mira an festen Tagen {Euro.Show(mira)}":""));  // ↳ Ergänzt $"Löhne {Euro.Show(f.Wages)}"+… in parts, falls f.Wages>0
            if(f.Instalments+f.Interest>0)parts.Add($"Kredit {Euro.Show(f.Instalments+f.Interest)}"+(f.Interest>0?$", davon {Euro.Show(f.Interest)} Zinsen":""));  // ↳ Ergänzt $"Kredit {Euro.Show(f… in parts, falls f.Instalments+f.Interest>0
            if(f.Cooling>0)parts.Add($"Kühlstrom {Euro.Show(f.Cooling)}");  // ↳ Ergänzt $"Kühlstrom {Euro.Show(f.Cooling… in parts, falls f.Cooling>0
            if(f.Cover>0)parts.Add($"Ernteversicherung {Euro.Show(f.Cover)}");  // ↳ Ergänzt $"Ernteversicherung {Euro.Show(f… in parts, falls f.Cover>0
            if(f.Taxes>0)parts.Add($"Steuern {Euro.Show(f.Taxes)}");  // ↳ Vorauszahlung, Nachzahlung und Zuschläge des Finanzamts (BP-071.10).
            text.Add($"Bis {until} stehen feste Zahlungen von {Euro.Show(f.Fixed)} an: {string.Join(" · ",parts)}.");  // ↳ Ergänzt $"Bis {until} stehen feste… in text
        }  // ↳ Ende von Alternativzweig
        if(f.CoolingShortDay>0&&f.Short is {} shortage)text.Add($"Ohne Verkäufe fehlen an Tag {shortage.Day} {Euro.Show(-shortage.Low)}. An Tag {f.CoolingShortDay} fällt Kühlung aus. Die Haltbarkeit berücksichtigt den Ausfall.");  // ↳ Den ungedeckten Betrag und die Folge für die gelagerte Ware nennen.
        else  // ↳ Ohne zusätzlichen Kühlausfall gilt der allgemeine Hinweis auf fällige Zahlungen.
            text.Add(f.Short is {} gap?$"Ohne Verkäufe reicht die Kasse nicht. Am Abend von Tag {gap.Day} fehlen {Euro.Show(-gap.Low)}. Dann "+ShortFollows(f)+".":  // ↳ Nennt nur Folgen der Zahlungen, die in der Woche anstehen können.
            $"Ohne Verkäufe bleiben am Abend von {until} {Euro.Show(f.Low)} in der Kasse.");  // ↳ Ergänzt die Argumente von text.Add
        if(f.StockUnits>0)text.Add($"Im Lager {(f.StockUnits==1?"liegt":"liegen")} {Pieces(f.StockUnits)}. Zum heutigen Marktpreis sind das {Euro.Show(f.Stock)} bei {Euro.Show(f.StockCost)} Herstellkosten.");  // ↳ Das Verb folgt der Zahl (BP-105.06). Bis zum 23.12. hieß es „Im Lager liegen 1 Stück.“
        text.Add(f.Units>0?$"Bis {until} {(f.Beds==1?"kann":"können")} frühestens {BedCount(f.Beds)} reif werden: {Pieces(f.Units)}, zum heutigen Marktpreis {Euro.Show(f.Harvest)} bei bisher {Euro.Show(f.HarvestCost)} Herstellkosten.":  // ↳ Ergänzt f.Units>0?$"Bis {until} {(f.Beds… in text
            $"Bis {until} wird kein Beet reif.");  // ↳ Ergänzt die Argumente von text.Add
        if(f.Stock+f.Harvest>0)text.Add($"Verkaufst du Lager und Ernte zum heutigen Marktpreis, stehen am Abend von {until} {Euro.Show(f.High)} in der Kasse. Das Ergebnis {span} läge dann bei {Euro.Show(f.Result,true)}"+  // ↳ Ergänzt $"Verkaufst du Lager und Ernte… in text, falls f.Stock+f.Harvest>0
            (f.Depreciation>0?$", {Euro.Show(f.Depreciation)} Abschreibung eingerechnet.":"."));  // ↳ Ergänzt die Argumente von text.Add
        if(f.Expiring>0)text.Add($"Bis {until} läuft bei {Pieces(f.Expiring)} im Lager die Haltbarkeit ab, die laufende Kühlung schon eingerechnet.");  // ↳ Ergänzt $"Bis {until} läuft bei {Pieces… in text, falls f.Expiring>0
        text.Add(S.Water.Program is {BatterySite:>0,Radius:>BaseReach}?  // ↳ Kommende Wassergaben hängen von neuen Bodenwerten ab.
            "Die Prognose bucht und reserviert nichts. Dienstplan, Preise, genügend Wasser, Wetter und Kühlbedarf gelten weiter. Pumpenstrom zählt nur heute.":  // ↳ Der nächste Abend übernimmt den Rest nach der heutigen Bewässerung.
            "Die Prognose bucht und reserviert nichts. Sie nutzt Dienstplan, Miras feste Tage, heutige Marktpreise und genügend Wasser. Bei gleichem Wetter und Kühlbedarf wird die Speicherladung täglich fortgeschrieben.");  // ↳ Gleichbleibende Bedingungen und fortlaufende Energie klar trennen.
        return text;  // ↳ Liefert text
    }  // ↳ Ende von ExplainForecast

    // Each night notes what the new day and the new week should leave in the till.
    void NoteForecast(){  // ↳ Definiert die Aktion NoteForecast
        var notes=Books.Outlooks??=[];  // ↳ Initialisiert notes mit Books.Outlooks??=[]
        var f=Forecast();  // ↳ Initialisiert f mit Forecast()
        var first=f.Days[0];  // ↳ Initialisiert first mit f.Days[0]
        notes.RemoveAll(n=>n.Day>=F.Day);  // ↳ Ruft notes.RemoveAll mit n=>n.Day>=F.Day auf
        notes.Add(new(F.Day,first.Low,first.High,first.Fixed,f.Low,f.High));  // ↳ Ergänzt new(F.Day,first.Low,first.High… in notes
        if(notes.Count>ForecastNotes)notes.RemoveRange(0,notes.Count-ForecastNotes);  // ↳ Ruft notes.RemoveRange auf, falls notes.Count>ForecastNotes
    }  // ↳ Ende von NoteForecast
    public IReadOnlyList<ForecastNote> ForecastHistory=>S.Books?.Outlooks is {} notes?notes:[];  // ↳ ForecastHistory liefert je nach S.Books?.Outlooks is {}… entweder notes oder []
    // The evening of a noted day is read from its report. Nothing is kept twice.
    public IReadOnlyList<ForecastCheck> ForecastChecks(){  // ↳ Definiert ForecastChecks mit Rückgabetyp IReadOnlyList<ForecastCheck>
        List<ForecastCheck> list=[];  // ↳ Initialisiert list mit []
        foreach(var note in ForecastHistory){  // ↳ Verarbeitet jedes note aus ForecastHistory
            if(F.Reports.Find(r=>r.Day==note.Day) is not {} report)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls F.Reports.Find(r=>r.Day==note.Day) is…
            var log=report.Log;  // ↳ Initialisiert log mit report.Log
            decimal paid=FixedAccounts.Sum(a=>log.Expense.GetValueOrDefault(a));  // ↳ Initialisiert paid mit die Summe für FixedAccounts
            var extras=log.Expense.Where(e=>e.Value>0&&!FixedAccounts.Contains(e.Key)).OrderByDescending(e=>e.Value)  // ↳ Initialisiert extras mit ein Array aus log.Expense.Where(e=>e…
                .ThenBy(e=>e.Key,StringComparer.Ordinal).Take(3).Select(e=>new AmountLine(e.Key,e.Value)).ToArray();  // ↳ Ergänzt die Argumente von log.Expense.Where(e=>e…
            list.Add(new(note.Day,note.Low,note.High,note.Fixed,report.Money,log.Gain,paid+log.Repaid,log.Cost-paid,log.Borrowed,extras));  // ↳ Ergänzt new(note.Day,note.Low,note.High… in list
        }  // ↳ Ende von Schleife über ForecastHistory
        return list;  // ↳ Liefert list
    }  // ↳ Ende von ForecastChecks
    public IReadOnlyList<WeekCheck> WeekChecks(){  // ↳ Definiert WeekChecks mit Rückgabetyp IReadOnlyList<WeekCheck>
        List<WeekCheck> list=[];  // ↳ Initialisiert list mit []
        foreach(var note in ForecastHistory)  // ↳ Verarbeitet jedes note aus ForecastHistory
            if(F.Reports.Find(r=>r.Day==note.Day+ForecastDays-1) is {} report)  // ↳ Ergänzt new(note.Day,report.Day,note… in list, falls F.Reports.Find(r=>r.Day==note.Day…
                list.Add(new(note.Day,report.Day,note.WeekLow,note.WeekHigh,report.Money));  // ↳ Ergänzt new(note.Day,report.Day,note… in list
        return list;  // ↳ Liefert list
    }  // ↳ Ende von WeekChecks
    public string ExplainCheck(ForecastCheck c){  // ↳ Definiert ExplainCheck mit Rückgabetyp string
        string text=c.Verdict switch{  // ↳ Initialisiert text mit den passenden Fall für c.Verdict
            0=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} in der erwarteten Spanne von {Euro.Show(c.Low)} bis {Euro.Show(c.High)}.",  // ↳ Für 0 gilt $"Tag {c.Day} schloss mit {Euro.Show(c…
            <0=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} unter der erwarteten Spanne ab {Euro.Show(c.Low)}.",  // ↳ Für <0 gilt $"Tag {c.Day} schloss mit {Euro.Show(c…
            _=>$"Tag {c.Day} schloss mit {Euro.Show(c.Actual)} über der erwarteten Spanne bis {Euro.Show(c.High)}."};  // ↳ Für _ gilt $"Tag {c.Day} schloss mit {Euro.Show(c…
        if(c.Income>0)text+=$" Einnahmen {Euro.Show(c.Income)}.";  // ↳ Ergänzt text um $" Einnahmen {Euro.Show(c…, falls c.Income>0
        if(c.Paid==c.Planned){if(c.Paid>0)text+=$" Feste Zahlungen wie geplant {Euro.Show(c.Paid)}.";}  // ↳ Führt den Zweig aus, wenn c.Paid==c.Planned
        else text+=$" Feste Zahlungen {Euro.Show(c.Paid)} statt geplanter {Euro.Show(c.Planned)}.";  // ↳ Führt den Alternativzweig aus
        if(c.Other>0)text+=$" Weitere Ausgaben {Euro.Show(c.Other)}"+  // ↳ Ergänzt text um $" Weitere Ausgaben {Euro.Show…, falls c.Other>0
            (c.Extras.Length>0?$" ({string.Join(", ",c.Extras.Select(x=>$"{x.Name} {Euro.Show(x.Amount)}"))})":"")+".";  // ↳ Vervollständigt die Zuweisung an text
        if(c.Borrowed>0)text+=$" Neuer Kredit {Euro.Show(c.Borrowed)}.";  // ↳ Ergänzt text um $" Neuer Kredit {Euro.Show(c…, falls c.Borrowed>0
        return text;  // ↳ Liefert text
    }  // ↳ Ende von ExplainCheck
    static bool SoundForecasts(CostBook b,int day){  // ↳ Definiert SoundForecasts mit Rückgabetyp bool
        if(b.Outlooks is not {} notes)return true;  // ↳ Liefert true, falls b.Outlooks is not {} notes
        if(notes.Count is 0 or >ForecastNotes)return false;  // ↳ Liefert false, falls notes.Count is 0 or >ForecastNotes
        int previous=b.Since;  // ↳ Initialisiert previous mit b.Since
        foreach(var note in notes){  // ↳ Verarbeitet jedes note aus notes
            if(note==null||note.Day<=previous||note.Day>day||!SoundTotal(note.Low)||!SoundTotal(note.High)||!SoundAmount(note.Fixed)||  // ↳ Liefert false, falls note==null||note.Day<=previous||note…
               !SoundTotal(note.WeekLow)||!SoundTotal(note.WeekHigh))return false;  // ↳ Ergänzt die Bedingung note==null||note.Day<=previous||note…
            previous=note.Day;  // ↳ Setzt previous auf note.Day
        }  // ↳ Ende von Schleife über notes
        return true;  // ↳ Liefert true
    }  // ↳ Ende von SoundForecasts
}  // ↳ Ende von Valley
