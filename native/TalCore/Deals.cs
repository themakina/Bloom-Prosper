using System.Collections.Immutable;  // ↳ Bereits abgerechnete Termine können nicht nachträglich in der Liste überschrieben werden.
using System.Text.Json.Serialization;  // ↳ Lässt ältere Verträge ohne Beleg unverändert.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-066.06 und BP-066.10 · Liefervertrag mit wählbaren Abholterminen. Ein Betrieb aus dem Dorf, der eine Ware sucht, schließt auf Wunsch einen
// Vertrag über eine bis vier Lieferungen im Abstand von einem bis sieben Tagen. Es gelten die doppelte
// Anfragemenge, Güte normal oder besser und ein fester Preis nach dem
// Anfragepreis des Tages. Am Abend des Liefertags holt der Abnehmer die Ware am Hof ab. Fehlt sie, zahlt der Hof die
// Vertragsstrafe, ein Viertel des Lieferpreises, soweit die Kasse reicht. Wer alle vereinbarten Lieferungen schafft, erhält
// mit der letzten einen Bonus von 10 % des Vertragswerts. Anfragen, ihre Zählung und das Verhältnis zum Abnehmer
// bleiben davon getrennt. Menge, Laufzeit, Vorlauf, Strafe und Bonus sind Spielannahmen.
public readonly record struct DealCycle(int Count,int Every){  // ↳ BP-066.10 · Anzahl der Abholungen und Abstand in ganzen Spieltagen.
    public static DealCycle Standard=>new(Valley.DealWeeks,Valley.DealEvery);  // ↳ Frühere Verträge und neue Entwürfe beginnen mit vier Wochen.
    [JsonIgnore] public bool Valid=>Count is >=1 and <=Valley.DealWeeks&&Every is >=1 and <=Valley.DealEvery&&(Count>1||Every==Valley.DealEvery);  // ↳ Ein Einzeltermin hat keine zweite, frei veränderbare Frist.
    [JsonIgnore] public int Span=>(Count-1)*Every;  // ↳ Zeit zwischen erster und letzter Abholung.
    [JsonIgnore] public bool Weekly=>Count>1&&Every==Valley.DealEvery;  // ↳ Bei kürzeren Abständen bezeichnet eine Zeile einen Termin, keine Woche.
    public string Label(int number)=>Weekly?$"Woche {number}":$"Termin {number}";  // ↳ Verwendet dieselbe Nummerierung im Hofbuch und im Dorfhandel.
}  // ↳ Ende der vereinbarten Terminfolge.

// Der bei der Unterschrift geltende Marktansatz und der damalige Kundenaufschlag bleiben unabhängig
// von späteren Tagespreisen und weiteren Lieferungen erhalten. Die Zusage gilt für den einzelnen Artikel.
public sealed record DealRate(string Buyer,string K,int Grade,int Signed,decimal Basis,int Relations,decimal Unit){  // ↳ Bewahrt den vereinbarten Stückpreis samt seinen Grundlagen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealCycle? Cycle {get;init;}  // ↳ Bindet vom Standard abweichende Termine an die Preisvereinbarung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? Market {get;init;}  // ↳ Ohne Angabe gilt der frühere Festpreisbeleg vor Einführung der Abholnachweise.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Gap {get;init;}  // ↳ Die tatsächliche Knappheit bei Unterschrift von einem früheren Regenzuschlag unterscheiden.
}  // ↳ Ende des Preisbelegs.
public readonly record struct DealPickup(int Day,int Units,decimal Paid,decimal Fee);  // ↳ Hält die tatsächlich abgeholte Menge, Auszahlung und einbehaltene Strafe getrennt fest.

public sealed class SupplyDeal  // ↳ Definiert die Klasse SupplyDeal
{  // ↳ Beginn von SupplyDeal
    public string Buyer="",K="";  // ↳ Legt Buyer, K vom Typ string an
    public int Units,Grade=1,Signed,Next,Done,Missed;  // ↳ Legt Units, Grade, Signed, Next, Done, Missed vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealRate? Rate;  // ↳ Vor diesem Beleg vereinbarte Preise bleiben Festpreise.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableList<DealPickup>? Pickups;  // ↳ Nur für abgeschlossene Termine eines noch laufenden Neuvertrags.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealCycle? Cycle;  // ↳ Lässt die gespeicherte Standardfolge auch in Altständen unverändert.
    [JsonIgnore] public DealCycle Schedule=>Cycle??DealCycle.Standard;  // ↳ Alle Verbraucher lesen dieselbe wirksame Terminfolge.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableList<int>? LimitedDays;  // ↳ Nur die tatsächlich an der Buchungsgrenze ausgefallenen Abende festhalten.
    [JsonIgnore] public int Blocked=>LimitedDays?.Count??0;  // ↳ Teilmenge der verstrichenen Termine ohne Abholung, auch bei älteren Verträgen.
    [JsonIgnore] public int Shortfalls=>Missed-Blocked;  // ↳ Nur an diesen Abenden fehlte Ware.
    public decimal Price,Penalty,Bonus;  // ↳ Legt Price, Penalty, Bonus vom Typ decimal an
}  // ↳ Ende von SupplyDeal

public readonly record struct DealEvening(int Stock,int Growing,int Required){  // ↳ Zeigt allein die vor dieser Abholung noch verfügbaren Mengen und ihr eigenes Soll.
    public int Missing=>Math.Max(0,Required-Stock-Growing);  // ↳ Frühere Fehlmengen erhöhen den Bedarf dieses Abends nicht.
    public int ExpectedPickup=>Missing==0?Required:0;  // ↳ Die Vorschau plant ausschließlich volle Abholungen ein und bucht nichts.
}  // ↳ Ende der einzelnen Abendprognose.

// BP-066.06 · Bis zum jeweiligen Abend zählen bereits zugeordnete Mengen und die noch haltbaren Reste.
// Die nächste Ernte ist eine Schätzung bei sofortiger Ernte am Reifetag, keine Reservierung.
public sealed record DealWeek(int Week,int Day,int Stock,int Growing,int Required,DealEvening Evening){  // ↳ Trennt Hausbestand und erwartete Ernte für jede einzelne Frist.
    public int Expiring {get;init;}  // ↳ Ungenutzte Stücke, die seit der vorigen offenen Frist vor diesem Abholabend ablaufen.
    public int NightRisk {get;init;}  // ↳ Gemeinsame Risikomenge für die heutige Nacht, jedes Stück höchstens einmal.
    public int FrostRisk {get;init;}  // ↳ Differenz bei ausreichendem Wasser und alleiniger Wirkung des angekündigten Frostes.
    public bool WarnFrost=>FrostRisk>0||NightRisk>WaterRisk;  // ↳ Auch ein erst gemeinsam mit Trockenheit wirksamer Ausfall wird erklärt.
    public bool WarnWater=>WaterRisk>0||NightRisk>FrostRisk;  // ↳ Dieselbe Ernte kann durch beide Ursachen gefährdet sein.
    public int WaterRisk {get;init;}  // ↳ Anteil dieser einzelnen Lieferung, der ohne Wasser heute zu spät reift.
    public int Balance=>Stock+Growing-Required;  // ↳ Zeigt den kumulierten Überschuss oder Fehlbetrag in Stück, ohne Geld zu buchen.
}  // ↳ Ende der Terminansicht.

// Vertragsbedingungen und unverbindliche Vorschau vor der Annahme.
public sealed record DealTerms(string Buyer,string K,int Units,int Grade,decimal Price,decimal Penalty,decimal Bonus,int First,  // ↳ Definiert den Datensatz DealTerms
    int Need,int Stock,int Growing,string Outlook,string Block)  // ↳ Übernimmt Need vom Typ int
{  // ↳ Beginn von DealTerms
    public IReadOnlyList<DealWeek> Weeks {get;init;}=[];  // ↳ Lehnt der Abnehmer die Ware ab, gibt es keine Fristen.
    public DealWeek? FirstGap=>Weeks.FirstOrDefault(w=>w.Balance<0);  // ↳ Ein späterer Überschuss kann eine frühere Lücke nicht aufheben.
    public bool Ok=>Block=="";  // ↳ Ok liefert Block==""
    public DealCycle Schedule {get;init;}=DealCycle.Standard;  // ↳ Die Auswahl gehört zum Angebot, nicht zu einer globalen Einstellung.
    public int Last=>First+Schedule.Span;  // ↳ Bei einer einzigen Abholung fallen der erste und letzte Termin zusammen.
}  // ↳ Ende von DealTerms

// BP-066.06 · Nur für den heutigen Abholabend, mit dem persönlichen Weg ab jetzt.
public sealed record DealTrip(int Needed,double Remaining,double? Minutes,string Reason){  // ↳ Ohne belastbaren Weg steht die Dauer ausdrücklich offen.
    public bool Tight=>Minutes is {} time&&time>=Remaining;  // ↳ Wie im Arbeitsplan ist eine Ankunft zur Tagesgrenze nicht sicher rechtzeitig.
}  // ↳ Ende der unverbindlichen Zeitschätzung.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int DealWeeks=4,DealEvery=7,DealLead=3;  // ↳ Vier Termine und sieben Tage Abstand sind Vorgabe und Obergrenze. Der Vorlauf bleibt fest.
    public const decimal DealPenaltyShare=.25m,DealBonusShare=.1m;  // ↳ Legt DealPenaltyShare, DealBonusShare vom Typ decimal an
    readonly record struct DealStamp(string Buyer,string K,int Units,int Grade,int Signed,int Next,int Done,int Missed,  // ↳ Bindet Vertrag und bereits abgerechnete Termine an diesen Hof.
        decimal Price,decimal Penalty,decimal Bonus,DealCycle? Cycle,DealRate? Rate,ImmutableList<DealPickup>? Pickups,ImmutableList<int>? LimitedDays);  // ↳ Auch den Grund für ausgefallene Abholungen an die tatsächliche Abrechnung binden.
    DealStamp? confirmedDeal;  // ↳ Wird nur beim Laden, bei Unterschrift und nach regulärer Abrechnung gesetzt.
    DealStamp? DealState()=>S.Deal is {} d?new(d.Buyer,d.K,d.Units,d.Grade,d.Signed,d.Next,d.Done,d.Missed,  // ↳ Liest den Vertrag ohne Änderung an Ware und Geld.
        d.Price,d.Penalty,d.Bonus,d.Cycle,d.Rate,d.Pickups,d.LimitedDays):null;  // ↳ Ein Austausch der Beleglisten sperrt eine weitere Abrechnung.
    internal bool DealIntact=>confirmedDeal==DealState();  // ↳ Eine gemeinsame Änderung der Felder darf die ursprüngliche Zusage nicht ersetzen.
    public SupplyDeal? Deal=>S.Deal;  // ↳ Deal liefert S.Deal

    // The buyer who asks for the good, the first by key as the catalogue lists them.
    public static string? DealBuyer(string k)=>Content.Buyers.Where(e=>e.Value.Wants.Contains(k)).Select(e=>e.Key)  // ↳ DealBuyer liefert den ersten Treffer oder den Standardwert aus Content.Buyers.Where(e…
        .OrderBy(x=>x,StringComparer.Ordinal).FirstOrDefault();  // ↳ Ergänzt die Argumente von Content.Buyers.Where(e=>e…
    // Free stock in the house in the grade or better.
    public int DealStock(string k,int grade){  // ↳ Definiert DealStock mit Rückgabetyp int
        int n=0;  // ↳ Initialisiert n mit 0
        for(int q=grade;q<=2;q++)n+=FreeForSale(k,q);  // ↳ Zeigt im laufenden Vertrag nur die für den Verkauf freien Güten an.
        return n;  // ↳ Liefert n
    }  // ↳ Ende von DealStock
    // What the beds with this crop yield by the given day in the grade or better.
    public int DealGrowing(string k,int grade,int until)=>  // ↳ Die Ernteauskunft verwendet dieselben Beete wie die Fristen und der heutige Arbeitsweg.
        DealBeds(k).Where(t=>RipeDay(t)<=until&&Game.Grade(t)>=grade).Sum(t=>Game.HarvestUnits(t));  // ↳ Nur rechtzeitige Reife und passende Güte zählen.
    HashSet<int> BedsWithoutProduce()=>Player.Jobs.Where(j=>j.Tool is "save_seed" or "uproot").Select(j=>j.Id).ToHashSet();  // ↳ Saatgewinnung und Räumung erzeugen keine Frischware.
    IEnumerable<Tile> DealBeds(string k){  // ↳ Auch bei mehreren Fristen wird jede Kultur nur einmal geprüft.
        var excluded=BedsWithoutProduce();  // ↳ Abbruch und Laden wirken beim nächsten Blick auf den Plan.
        return F.Tiles.Where(t=>t.Bed&&t.Crop==k&&!excluded.Contains(t.Id));  // ↳ Laufende Ernteaufträge behalten ihre erwartete Frischware.
    }  // ↳ Ende der Beetauswahl für den Vertrag.

    internal readonly record struct DealSupply(int From,int Until,int Grade,int Units,bool Harvest=false,bool Dry=false,int FrostLoss=0,int? FrostGrade=null);  // ↳ Beschreibt das nutzbare Zeitfenster einer Charge oder einer erwarteten Ernte.
    IEnumerable<DealSupply> DealSources(string k){  // ↳ Liest ausschließlich die für das Angebot gewählte Ware.
        foreach(var lot in S.Lots.Where(l=>l.K==k).OrderBy(l=>l.Id))  // ↳ Ordnet gleichwertige Lose wie bei der Abholung nach Kennung.
            if(FreeForSale(lot) is >0 and var n)yield return new(F.Day,lot.Until,lot.Q,n);  // ↳ Lässt auch die für Imbiss oder Küche vorgemerkte Güte aus der Fristvorschau heraus.
        foreach(var bed in DealBeds(k)){  // ↳ Jedes freie Beet kann höchstens die nächste Pflückrunde beitragen.
            int day=RipeDay(bed);  // ↳ Nimmt die früheste Reife ohne zusätzliche Ausfälle an.
            int grade=Game.Grade(bed),units=Game.HarvestUnits(bed);  // ↳ Die Ausgangslage enthält alle bereits eingetretenen Schäden.
            var source=new DealSupply(day,day+ShelfLife(k)-1,grade,units,true,!bed.Ready&&!Game.Wet(bed));  // ↳ Erwartete Haltbarkeit ab der ersten möglichen Ernte.
            if(FrostThreat(bed)&&History(bed) is {} state&&state.Last!=F.Day){  // ↳ Nur die kommende Nacht mit heutiger Abdeckung und wirksamer Frostregel.
                int nights=StressNights(bed,Math.Min(99,state.Frost+1));  // ↳ Die Widerstandsfähigkeit der eigenen Linie gilt auch für die nächste Nacht.
                var toll=(S.Frost??new FrostLedger()).Toll(nights);  // ↳ Dieselbe Güte- und Mengenstufe wie beim echten Nachtwechsel.
                int after=toll.Grade<0?Game.GradeWith(bed,toll.Grade):grade;  // ↳ Eine Gütestufe weniger trifft gegebenenfalls die ganze Vertragscharge.
                int loss=Math.Max(0,units-Game.ProjectedYield(bed,toll.Missing-BredYield(bed,state)));  // ↳ Nur der stärkere Verlust gegenüber dem bereits verminderten Ertrag zählt.
                if(loss>0||after<grade)source=source with{FrostLoss=loss,FrostGrade=Math.Min(grade,after)};  // ↳ Hält den Vergleich getrennt von der erwarteten Ernte.
            }  // ↳ Ende des Frostvergleichs unter sonst gleichen Bedingungen.
            yield return source;  // ↳ Ab dem Erntetag gilt die gewöhnliche Haltbarkeit ohne erhoffte Kühlgewinne.
        }  // ↳ Ende der Ernteschätzung.
    }  // ↳ Ende der verfügbaren Quellen.
    public IReadOnlyList<DealWeek> RemainingDealWeeks()=>S.Deal is {} d  // ↳ Leitet die offenen Fristen aus dem gespeicherten Vertrag und dem aktuellen Hof ab.
        ?DealSchedule(d.Next,d.Units,d.Grade,DealSources(d.K),d.Schedule,d.Done+d.Missed):[];  // ↳ Beginnt am nächsten Abholabend, ohne erledigte oder verpasste Lieferungen nachzufordern.

    public DealTrip? TodayDealTrip(){  // ↳ Rechnet nur beim Blick auf den fälligen Vertrag, ohne einen Auftrag zu erteilen.
        if(S.Deal is not {} d||d.Next!=F.Day)return null;  // ↳ Künftige Standorte und freie Arbeitszeit sind noch unbekannt.
        int need=d.Units-DealStock(d.K,d.Grade);  // ↳ Die im Haus verfügbaren Stücke müssen nicht erneut geholt werden.
        if(need<=0)return null;  // ↳ Ohne Erntebedarf entfällt auch der Zeitvergleich.
        double left=1440-F.Minutes;  // ↳ Die automatische Abholung geschieht beim Abschluss des Tages.
        DealTrip Open(string reason)=>new(need,left,null,reason);  // ↳ Eine unklare Route ist kein feststehender Ausfall.
        int carried=S.Lots.Where(l=>Carried(l.Id)&&l.K==d.K&&l.Q>=d.Grade).Sum(l=>l.N);  // ↳ Berücksichtigt den bereits gepflückten Teil auf dem Rückweg genau einmal.
        var beds=DealBeds(d.K).Where(t=>t.Ready&&Game.Grade(t)>=d.Grade).OrderBy(t=>t.Id).ToArray();  // ↳ Heute zählen nur freie, reife Beete in passender Güte.
        if(carried+beds.Sum(t=>Game.HarvestUnits(t))<need)return null;  // ↳ Eine echte Mengenlücke erklärt bereits der Fristenplan.
        IReadOnlyList<GardenStop>? stops;  // ↳ Nutzt dieselbe Berechnung wie Arbeitskarte und Morgenrunde.
        if(Player.Jobs.Count>0){  // ↳ Für eine laufende Ernte gilt deren Reihenfolge und der verbleibende Weg.
            if(InHand!=carried||Player.Jobs.Any(j=>j.Tool!="deliver"&&(j.Tool!="harvest"||!beds.Any(t=>t.Id==j.Id))))  // ↳ Mischladungen und andere Aufträge erlauben keine eindeutige Zuordnung.
                return Open("Andere Arbeit läuft. Erntezeit bleibt offen.");  // ↳ Kein erfundener Startzeitpunkt nach einem fremden Auftrag.
            stops=GardenRun.Begin(this)?.Stops;  // ↳ Bezieht Restarbeit und begonnene Schritte ein.
        }else{  // ↳ Eine freie Person könnte jetzt mit der ersten passenden Fläche beginnen.
            List<TaskOrder> jobs=[];int planned=0;  // ↳ Der Entwurf bleibt von den echten Aufträgen getrennt.
            foreach(var bed in beds){  // ↳ Eine mögliche Runde in Beetfolge, keine Behauptung über den schnellsten Weg.
                int units=Game.HarvestUnits(bed);  // ↳ Bei Teilernte ist nur der stehende Rest verfügbar.
                if(Picking(bed)>LoadLimit||planned+units>Capacity-Stock||By(bed.Id) is not {} site)continue;  // ↳ Für den Entwurf müssen die gewählten Beete vollständig ins Lager passen.
                if(!StageTask(jobs,"harvest",site.At,"",0,100,null).Ok)continue;  // ↳ Vertragsware auf bereits vergebenen Beeten wird nicht doppelt verplant.
                planned+=units;if(planned>=need)break;  // ↳ Beendet die Runde, sobald genug Ware unterwegs wäre.
            }  // ↳ Ende der unverbindlichen Auswahl.
            if(planned<need)return Open("Zeit offen. Lager, Korb und Personal prüfen.");  // ↳ Andere Wege und Personal können weiterhin helfen.
            stops=GardenRun.Preview(this,jobs);  // ↳ Enthält Weg zum Beet, Pflücken, Rückwege und Entladen.
        }  // ↳ Ende der Wahl zwischen laufender Arbeit und eigenem Entwurf.
        double minutes=0;int home=0;  // ↳ Erst entladene Stücke sind für den Abnehmer am Haus verfügbar.
        if(stops!=null)foreach(var stop in stops){  // ↳ Spätere Aufträge nach ausreichender Einlagerung sind unerheblich.
            if(stop.Drops>1||stop.LeftStanding>0)break;  // ↳ Bei mehreren Teilfahrten fehlt die Zeit der einzelnen Entladung.
            minutes+=stop.Minutes;home+=stop.Unloaded;  // ↳ Verwendet die Restdauer einschließlich Rückweg und Abladen.
            if(home>=need)return new(need,left,minutes,"");  // ↳ Die Schätzung ändert weder Vertrag noch Auftragsliste.
        }  // ↳ Ende der bekannten Entladungen.
        return Open("Zeit offen. Ernte und Rückweg prüfen.");  // ↳ Der Plan belegt keine vollständige Einlagerung bis zum Termin.
    }  // ↳ Ende der Zeitprüfung am Abholtag.

    internal static DealWeek[] DealSchedule(int first,int units,int grade,IEnumerable<DealSupply> sources,DealCycle schedule,int closed=0){  // ↳ Angebot und laufender Vertrag verwenden dieselbe zeitliche Zuteilung.
        if(!schedule.Valid||closed<0||closed>=schedule.Count)return [];  // ↳ Fehlerhafte Fortschritte erzeugen keine negative oder übergroße Vorschau.
        var all=sources.Where(l=>l.Grade>=grade).ToArray();  // ↳ Hält Ausgangsware und Vergleich unabhängig vom späteren Verbrauch fest.
        bool frost=all.Any(l=>l.FrostGrade!=null||l.FrostLoss>0);  // ↳ Ohne weitere Frostwirkung genügt die normale Rechnung.
        int[]? supplied=frost?new int[schedule.Count-closed]:null;  // ↳ Für den Vergleich zählt die tatsächlich deckbare Einzelrate.
        var weeks=AllocateWeeks(first,units,all,schedule,closed,supplied);  // ↳ Rechnet alle offenen Fristen mit dem derzeitigen Ertrag.
        if(supplied==null)return weeks;  // ↳ Die Wasserwarnung bleibt auch ohne Frost erhalten.
        var reduced=all.Select(l=>l with{Units=l.Units-l.FrostLoss,Grade=l.FrostGrade??l.Grade}).Where(l=>l.Grade>=grade);  // ↳ Verwendet dieselbe Mindestgüte und nur den möglichen Rest.
        int[] covered=new int[weeks.Length];  // ↳ Auch Ausweichware kann nur einer Abholung zugeteilt werden.
        var alternative=AllocateWeeks(first,units,reduced,schedule,closed,covered);  // ↳ Bezieht die veränderte Gütereihenfolge und vorherigen Verbrauch ein.
        for(int i=0;i<weeks.Length;i++){  // ↳ Die heutige Nacht kann eine spätere Frist treffen, ohne weiteres Wetter anzunehmen.
            int delta=supplied[i]-covered[i];  // ↳ Bei genug Ersatz oder schon fehlender Ware entsteht keine doppelte Lücke.
            int combined=Math.Max(weeks[i].WaterRisk,delta+alternative[i].WaterRisk);  // ↳ Trockenheit trifft nur die nach Frost noch verwendbaren Stücke.
            weeks[i]=weeks[i] with{FrostRisk=Math.Max(0,delta),NightRisk=combined};  // ↳ Der normale Saldo bleibt unverändert.
        }  // ↳ Ende des Vergleichs je Termin.
        return weeks;  // ↳ Kein Eingriff in Lager, Schutzmaßnahmen oder Vertrag.
    }  // ↳ Ende der Fristenvorschau.

    static DealWeek[] AllocateWeeks(int first,int units,IEnumerable<DealSupply> sources,DealCycle schedule,int closed,int[]? supplied){  // ↳ Verwendet genau eine zeitliche Zuteilung für beide Wetterlagen.
        var lots=sources.OrderBy(l=>l.Grade).ThenBy(l=>l.Until).ToArray();  // ↳ Entspricht der Abholung nach niedrigster passender Güte und kürzester Haltbarkeit.
        var weeks=new DealWeek[schedule.Count-closed];  // ↳ Erzeugt genau eine Zeile je offenem Abholabend.
        int stored=0,harvested=0;  // ↳ Hält bereits zugeteilte Mengen getrennt nach ihrer Herkunft fest.
        for(int i=0;i<weeks.Length;i++){  // ↳ Bezieht den Abholabend selbst in die Haltbarkeit ein.
            int day=first+i*schedule.Every;  // ↳ Zählt vom ersten noch offenen Termin im gewählten Abstand weiter.
            int expiring=lots.Where(l=>l.Until<day&&(i==0||l.Until>=day-schedule.Every)).Sum(l=>l.Units);  // ↳ Am letzten haltbaren Abend kann das Dorf noch abholen, danach zählt nur der ungenutzte Rest.
            var ready=lots.Where(l=>l.From<=day&&day<=l.Until);  // ↳ Spätere Ernten und ungenutzte verdorbene Reste zählen nicht.
            int stock=ready.Where(l=>!l.Harvest).Sum(l=>l.Units),growing=ready.Where(l=>l.Harvest).Sum(l=>l.Units);  // ↳ Ermittelt die noch nicht zugeteilten Stücke.
            var evening=new DealEvening(stock,growing,units);  // ↳ Noch haltbare Reste sind vor der Abholung frei, bereits gelieferte Ware fehlt hier.
            if(supplied!=null)supplied[i]=units-evening.Missing;  // ↳ Trennt die heute deckbare Menge von früheren Fehlmengen und Überschuss.
            int dry=ready.Where(l=>l.Harvest&&l.Dry&&l.From==day).Sum(l=>l.Units);  // ↳ Nur bei Reife genau am Abholtag kostet die heutige Wachstumspause den Termin.
            int risk=Math.Max(0,dry-Math.Max(0,stock+growing-units));  // ↳ Sonst nutzbarer Überschuss fängt den möglichen Ausfall auf.
            weeks[i]=new(closed+i+1,day,stored+stock,harvested+growing,(i+1)*units,evening){WaterRisk=risk,NightRisk=risk,Expiring=expiring};  // ↳ Behält die ursprüngliche Terminnummer bei, summiert aber nur den noch offenen Bedarf.
            int left=evening.ExpectedPickup;  // ↳ Nur die in der Abendansicht erwartete Abholung mindert die verfügbaren Reste.
            for(int j=0;j<lots.Length&&left>0;j++){  // ↳ Teilt auch größere Chargen über mehrere Abende auf.
                var lot=lots[j];  // ↳ Arbeitet ausschließlich auf der lokalen Kopie.
                if(lot.From>day||lot.Until<day)continue;  // ↳ Überspringt noch unreife oder nicht mehr haltbare Stücke.
                int take=Math.Min(left,lot.Units);  // ↳ Begrenzt die Entnahme auf die noch fehlende Menge.
                lots[j]=lot with{Units=lot.Units-take};  // ↳ Verhindert eine zweite Zuordnung derselben Stücke.
                if(lot.Harvest)harvested+=take;else stored+=take;  // ↳ Bereits verwendete Stücke bleiben auch nach Ablauf der ursprünglichen Haltbarkeit im kumulierten Vergleich.
                left-=take;  // ↳ Beendet die Vergabe, sobald der Termin gedeckt ist.
            }  // ↳ Ende der Verteilung für diesen Abend.
        }  // ↳ Ende der Terminfolge.
        return weeks;  // ↳ Die Vorschau löst keine Abholung oder Vertragsstrafe aus.
    }  // ↳ Ende der Fristenprüfung.

    public DealTerms DealQuote(string k)=>DealQuote(k,DealCycle.Standard);  // ↳ Bewahrt die bisherige Auswahl an allen bestehenden Aufrufstellen.
    public DealTerms DealQuote(string k,DealCycle schedule){  // ↳ Erstellt ein Angebot mit fester Frist für jede gewählte Abholung.
        DealTerms Refuse(string why)=>new("",k??"",0,1,0,0,0,0,0,0,0,"",why);  // ↳ Definiert die lokale Funktion Refuse
        if(!schedule.Valid)return Refuse("Wähle ein bis vier Termine und bei mehreren Abholungen ein bis sieben Tage Abstand.");  // ↳ Verwirft unzulässige Eingaben vor jeder Terminrechnung.
        if(F.Day>int.MaxValue-DealLead-schedule.Span)return Refuse("Die Abholung liegt außerhalb des Kalenders.");  // ↳ Schützt die letzte Frist vor Überlauf.
        if(k==null||!Content.Goods.ContainsKey(k)||!Produce(k))return Refuse("Unbekannte Ware.");  // ↳ Liefert Refuse("Unbekannte Ware."), falls k==null||!Content.Goods.ContainsKey(k…
        if(DealBuyer(k) is not {} id)return Refuse("Für diese Ware schließt im Dorf niemand einen Vertrag.");  // ↳ Liefert Refuse("Für diese Ware schließt im Dorf…, falls DealBuyer(k) is not {} id
        var b=Content.Buyers[id];  // ↳ Initialisiert b mit Content.Buyers[id]
        int units=b.Limit*2,grade=1,first=F.Day+DealLead,last=first+schedule.Span;  // ↳ Menge, Güte und Vorlauf bleiben für alle Terminfolgen gleich.
        decimal price=ValleyDirector.RewardFor(Game.Price(k,grade),units,b,F.World.Relations.GetValueOrDefault(id));  // ↳ Setzt den gerundeten Stückpreis der Mindestgüte für jede Einheit der Lieferung an.
        decimal penalty=Euro.Round(price*DealPenaltyShare),bonus=Euro.Round(price*schedule.Count*DealBonusShare);  // ↳ Die Strafe bezieht sich auf eine Lieferung, der Bonus auf die gesamte Zusage.
        var sources=DealSources(k).Where(l=>l.Grade>=grade&&l.From<=last).ToArray();  // ↳ Ermittelt freie Ware und erwartete Ernten einmal für das Angebot.
        int need=units*schedule.Count,stock=sources.Where(l=>!l.Harvest).Sum(l=>l.Units),growing=sources.Where(l=>l.Harvest).Sum(l=>l.Units);  // ↳ Erhält die Gesamtmengen für den Angebotsvergleich.
        var weeks=DealSchedule(first,units,grade,sources,schedule);  // ↳ Prüft jeden gewählten Termin in zeitlicher Reihenfolge.
        string outlook=weeks.All(w=>w.Balance>=0)?"Realistisch":weeks[0].Balance<0||weeks.Max(w=>w.Stock+w.Growing)<need/2?"Unrealistisch":"Knapp";  // ↳ Nur eine lückenlose Folge ist realistisch, ohne erste Lieferung oder halbe Menge bleibt das Angebot unrealistisch.
        string block=S.Deal!=null?"Es läuft bereits ein Liefervertrag.":FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Initialisiert block mit je nach S.Deal!=null entweder "Es läuft bereits… oder FarmClosed?"Der…
            price<=0||!Euro.Valid(price*schedule.Count+bonus)?"Buchungsgrenze erreicht.":"";  // ↳ Der vollständige Vertragswert einschließlich Bonus muss buchbar sein.
        return new(id,k,units,grade,price,penalty,bonus,first,need,stock,growing,outlook,block){Weeks=weeks,Schedule=schedule};  // ↳ Gibt die Termine nur mit der Vorschau zurück, der gespeicherte Vertrag bleibt unverändert.
    }  // ↳ Ende von DealQuote

    public Result SignDeal(DealTerms terms){  // ↳ Definiert SignDeal mit Rückgabetyp Result
        if(!DealIntact)return No("Liefervertrag hat sich geändert. Bitte den letzten gültigen Hof laden.");  // ↳ Auch ein gelöschter laufender Vertrag sperrt den nächsten Abschluss.
        if(terms==null)return No("Vertrag prüfen.");  // ↳ Meldet die Ablehnung „Vertrag prüfen.“, falls terms==null
        var now=DealQuote(terms.K,terms.Schedule);  // ↳ Prüft dieselbe Terminfolge zu den jetzt gültigen Bedingungen.
        if(!now.Ok)return No(now.Block);  // ↳ Ruft No mit now.Block auf, falls !now.Ok
        if((now.Buyer,now.Units,now.Grade,now.Price,now.Penalty,now.Bonus,now.First)!=(terms.Buyer,terms.Units,terms.Grade,terms.Price,terms.Penalty,terms.Bonus,terms.First))  // ↳ Ruft No auf, falls (now.Buyer,now.Units,now.Grade,now.Price…
            return No("Die Bedingungen haben sich geändert. Vertrag erneut prüfen.");  // ↳ Ruft No auf
        if(terms.Need!=now.Need||terms.Weeks==null||!now.Weeks.SequenceEqual(terms.Weeks))  // ↳ Auch bei gleichem Preis kann sich die Deckung eines einzelnen Termins ändern.
            return No("Der Lieferplan hat sich geändert. Prüfe die Termine erneut.");  // ↳ Vor einer Zusage den neuen Lager- und Erntestand zeigen.
        DealCycle? cycle=now.Schedule==DealCycle.Standard?null:now.Schedule;  // ↳ Speichert nur abweichende Folgen in Vertrag und Beleg.
        S.Deal=new(){Buyer=now.Buyer,K=now.K,Units=now.Units,Grade=now.Grade,Signed=F.Day,Next=now.First,  // ↳ Setzt S.Deal auf eine neue Instanz mit ()
            Price=now.Price,Penalty=now.Penalty,Bonus=now.Bonus,Cycle=cycle,  // ↳ Fixiert die erneut geprüften Beträge.
            Rate=new(now.Buyer,now.K,now.Grade,F.Day,Game.MarketBasis(now.K),F.World.Relations.GetValueOrDefault(now.Buyer),  // ↳ Hält den tatsächlichen Kurs vor Güte und Aufschlag fest.
                now.Price/now.Units){Cycle=cycle,Market=F.Options.Market,Gap=F.Options.Market?Scarcity(now.K):0}};  // ↳ Ab diesem Abschluss ist zu jedem abgerechneten Termin ein Einzelbeleg erforderlich.
        confirmedDeal=DealState();  // ↳ Schützt die neue Zusage bis zum nächsten regulären Termin.
        string name=Content.Buyers[now.Buyer].Name;  // ↳ Initialisiert name mit Content.Buyers[now.Buyer].Name
        ValleyDirector.Note(F.World,$"Tag {F.Day}: Liefervertrag mit {name} über {now.Schedule.Count} × {now.Units} {Content.Goods[now.K].Name}.");  // ↳ Nennt Zahl der Abholungen und Menge je Lieferung.
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Liefervertrag mit {name}   ·   {(now.Schedule.Count==1?"Abholung":"erste Lieferung")} an Tag {now.First}");  // ↳ Bei einem Einzeltermin gibt es keine Folgelieferung.
    }  // ↳ Ende von SignDeal

    // At dusk of the delivery day the buyer collects at the farm: the lowest eligible grade first, the oldest lots first.
    // Payment books like a fulfilled request; a missing delivery costs the penalty as far as the cash reaches.
    internal void DealsAtDusk(){  // ↳ Definiert die Aktion DealsAtDusk
        if(!DealIntact||S.Deal is not {} d||d.Next!=F.Day)return;  // ↳ Beendet den Aufruf, falls S.Deal is not {} d||d.Next!=F.Day
        var w=F.World;  // ↳ Initialisiert w mit F.World
        string name=Content.Buyers[d.Buyer].Name,good=Content.Goods[d.K].Name;  // ↳ Legt name, good vom Typ string an
        List<int> ids=[];  // ↳ Initialisiert ids mit []
        for(int q=d.Grade;q<=2&&ids.Count<d.Units;q++){  // ↳ Weicht bei gebundener Mindestgüte auf freie bessere Ware aus.
            int take=Math.Min(d.Units-ids.Count,FreeForSale(d.K,q));  // ↳ Schützt Aufträge für Küche oder Imbiss auch beim laufenden Tageswechsel.
            if(take>0)ids.AddRange(Allocate(d.K,q,take));  // ↳ Ermittelt die freien Stücke in der bisherigen Reihenfolge der Haltbarkeit.
        }  // ↳ Ende der Auswahl für die vollständige Lieferung.
        var items=ids.GroupBy(id=>id).Select(g=>(lot:S.Lots.First(l=>l.Id==g.Key),n:g.Count())).ToArray();  // ↳ Initialisiert items mit ein Array aus ids.GroupBy(id=>id).Select(g=>(lot:S.Lots…
        var parts=items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key,g.Sum(x=>x.n))).ToArray();  // ↳ Initialisiert parts mit ein Array aus items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key…
        DealPickup pickup;  // ↳ Erst die echte Buchung ergibt den Beleg für diesen Termin.
        decimal due=d.Price+(d.Done+1==d.Schedule.Count?d.Bonus:0);  // ↳ Nur bei lückenloser Erfüllung wird zur letzten Abholung der Bonus fällig.
        bool fits=Euro.Valid(F.Money+due)&&Euro.Valid(F.Record["gain"]+F.Log.Gain+due);  // ↳ Vor dem Warenabgang auch die Gesamteinnahmen nach Tagesabschluss absichern.
        if(ids.Count==d.Units&&fits&&Game.BookDelivery(d.K,parts,d.Price).Ok){  // ↳ Der normale Verkauf prüft Umsatz und Stückzahl, der Bonus ist kein Warenumsatz.
            Receipt("Anfrage",Home.Id,Courier(new(){Buyer=d.Buyer}).Id,0,d.Price,items);  // ↳ Ruft Receipt auf
            Consume(ids);  // ↳ Ruft Consume mit ids auf
            d.Done++;  // ↳ Erhöht d.Done um eins
            pickup=new(F.Day,ids.Count,d.Price,0);  // ↳ Nur die abgerechnete und ausgebuchte Ware zählt als Lieferung.
            ValleyDirector.Note(w,$"Tag {F.Day}: {name} holt {d.Units} × {good} ab ({Euro.Show(d.Price)}).");  // ↳ Ruft ValleyDirector.Note auf
            F.Log.Events.Add($"Liefervertrag · {name} holt {d.Units} × {good} ab   ·   +{Euro.Show(d.Price)}");  // ↳ Ergänzt $"Liefervertrag · {name} holt {d… in F.Log.Events
        }else if(ids.Count==d.Units){  // ↳ Vollständiger Vorrat bei unbuchbarer Zahlung ist keine Fehlmenge.
            d.LimitedDays=(d.LimitedDays??ImmutableList<int>.Empty).Add(F.Day);  // ↳ Den verstrichenen Termin getrennt ausweisen und nie doppelt versuchen.
            d.Missed++;  // ↳ Ohne tatsächliche Übergabe gibt es keinen Erfüllungsbonus.
            pickup=new(F.Day,0,0,0);  // ↳ Weder Warenabgang noch Gutschrift oder Vertragsstrafe.
            string note=$"{name} · Buchungsgrenze für {Euro.Show(due)} erreicht. Keine Abholung, keine Strafe.";  // ↳ Den gesamten nicht buchbaren Betrag nennen.
            ValleyDirector.Note(w,$"Tag {F.Day}: {note}");  // ↳ Die Ursache auch in der Dorfmeldung nennen.
            F.Log.Events.Add("Liefervertrag · "+note);  // ↳ Im Tagesbericht bleibt der Grund nach dem Vertragsende sichtbar.
        }else{  // ↳ Nur bei tatsächlich fehlender Menge die bisherige Strafe berechnen.
            decimal fee=Math.Min(d.Penalty,F.Money);  // ↳ Initialisiert fee mit den kleineren Wert aus (d.Penalty,F.Money)
            if(fee>0)Pay("Vertragsstrafe",fee,d.K);  // ↳ Ruft Pay auf, falls fee>0
            d.Missed++;  // ↳ Erhöht d.Missed um eins
            pickup=new(F.Day,0,0,fee);  // ↳ Auch ein Ausfall bei leerer Kasse hinterlässt einen Beleg.
            ValleyDirector.Note(w,$"Tag {F.Day}: Lieferung an {name} fehlt, Vertragsstrafe {Euro.Show(fee)}.");  // ↳ Ruft ValleyDirector.Note auf
            F.Log.Events.Add($"Liefervertrag · Es fehlen {d.Units-ids.Count} × {good} für {name}   ·   Strafe −{Euro.Show(fee)}");  // ↳ Ergänzt $"Liefervertrag · Es fehlen {d… in F.Log.Events
        }  // ↳ Ende von Alternativzweig
        if(d.Done+d.Missed<d.Schedule.Count)d.Next+=d.Schedule.Every;  // ↳ Berechnet nur für noch laufende Verträge einen Folgetermin.
        if(d.Done+d.Missed>=d.Schedule.Count){  // ↳ Schließt den Vertrag am letzten vereinbarten Abend ab.
            bool kept=d.Done==d.Schedule.Count;  // ↳ Der volle Bonus wurde bereits zusammen mit der letzten Gutschrift geprüft.
            if(kept&&d.Bonus>0)Game.BookMoney("Vertragsbonus",d.Bonus,d.K);  // ↳ Ruft Game.BookMoney auf, falls kept&&d.Bonus>0
            ValleyDirector.Note(w,kept?$"Tag {F.Day}: Liefervertrag mit {name} erfüllt, Bonus {Euro.Show(d.Bonus)}.":  // ↳ Ruft ValleyDirector.Note auf
                d.Blocked>0?$"Tag {F.Day}: Liefervertrag mit {name} beendet. Fehlmenge {d.Shortfalls}×, Buchungsgrenze {d.Blocked}×. Kein Bonus.":  // ↳ Die Buchungsgrenze nicht als fehlende Ware ausgeben.
                d.Schedule.Count==1?$"Tag {F.Day}: Einzelabholung durch {name} ausgefallen. Kein Bonus.":  // ↳ Bei einem einzigen Termin gibt es keine Folgeabholung.
                $"Tag {F.Day}: Liefervertrag mit {name} beendet, {d.Missed} von {d.Schedule.Count} Lieferungen fehlten.");  // ↳ Ergänzt die Argumente von ValleyDirector.Note
            S.Deal=null;  // ↳ Setzt S.Deal auf null
        }else if(d.Rate?.Market!=null)d.Pickups=(d.Pickups??ImmutableList<DealPickup>.Empty).Add(pickup);  // ↳ Bis zu drei abgeschlossene Termine vor Vertragsende, keine nachträglichen Belege für Altverträge.
        confirmedDeal=DealState();  // ↳ Erst die wirksame Abrechnung bindet den neuen Fortschritt.
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von DealsAtDusk

    static bool ValidPickups(Farm farm,SupplyDeal d){  // ↳ Den Fortschritt getrennt vom Preis gegen die fälligen Termine und Tagesbücher prüfen.
        int closed=d.Done+d.Missed,fulfilled=0;  // ↳ Die Zahl bestätigter Lieferungen unabhängig vom Vertragszähler ermitteln.
        if(d.LimitedDays is {Count:0}||d.Blocked>d.Missed)return false;  // ↳ Jeder gesperrte Termin zählt genau einmal unter den nicht belieferten Terminen.
        int blocked=0;  // ↳ Die gesperrten Abende in ihrer zeitlichen Reihenfolge einzeln abgleichen.
        bool needsSlips=d.Rate?.Market!=null&&closed>0;  // ↳ Vor der ersten Abholung und bei Altverträgen bleibt die Liste aus.
        if(needsSlips?d.Pickups?.Count!=closed:d.Pickups!=null)return false;  // ↳ Für jeden abgelaufenen neuen Termin genau einen Beleg verlangen.
        for(int i=0;i<closed;i++){  // ↳ Die Reihenfolge ist fest und beginnt nach dem Vorlauf.
            int due=d.Signed+DealLead+i*d.Schedule.Every,age=farm.Day-due;  // ↳ Auf den Abschluss des jeweiligen Abholabends zugreifen.
            if(age<1||age>farm.Reports.Count)return false;  // ↳ Heute oder später fällige Termine können noch nicht abgerechnet sein.
            var log=farm.Reports[^age].Log;  // ↳ Die Speicherprüfung sichert bereits die lückenlose Reihenfolge der Tagesbücher.
            decimal fee=log.Expense.GetValueOrDefault("Vertragsstrafe");  // ↳ Nur dieser eine Vertrag kann an diesem Abend eine Strafe auslösen.
            if(fee>d.Penalty)return false;  // ↳ Bei knapper Kasse kann die tatsächliche Strafe kleiner oder null sein.
            bool limited=blocked<d.Blocked&&d.LimitedDays![blocked]==due;  // ↳ Nur bereits abgerechnete Vertragstage können an der Grenze gescheitert sein.
            if(limited){if(fee!=0)return false;blocked++;}  // ↳ Eine Vertragsstrafe widerspricht dem ausgewiesenen Buchungshindernis.
            bool possible=!limited&&fee==0&&log.Income.GetValueOrDefault("Lieferungen")>=d.Price&&log.Sales.GetValueOrDefault(d.K)>=d.Units;  // ↳ Eine Anfrage oder ein zusätzlicher Verkauf darf die Tagessummen erhöhen.
            if(d.Pickups==null){if(possible)fulfilled++;continue;}  // ↳ Alte Tagesbücher liefern nur eine Obergrenze für Erfolge.
            var slip=d.Pickups[i];  // ↳ Beim neuen Vertrag zählt die belegte Abholung und nicht die Summe fremder Verkäufe.
            if(slip.Day!=due||slip.Fee!=fee)return false;  // ↳ Vertauschte Termine und abweichende Strafen ablehnen.
            if(slip.Units==0&&slip.Paid==0)continue;  // ↳ Ohne Übergabe und Auszahlung bleibt es ein Ausfall.
            if(!possible||slip.Units!=d.Units||slip.Paid!=d.Price)return false;  // ↳ Weder Teilmengen noch abweichende Gutschriften erfüllen einen Termin.
            fulfilled++;  // ↳ Erst jetzt trägt der Beleg zum Bonus bei.
        }  // ↳ Ende der abgeschlossenen Termine.
        return blocked==d.Blocked&&(needsSlips?d.Done==fulfilled:d.Done<=fulfilled);  // ↳ Falsche oder doppelte Sperrtage sowie unbelegte Erfolge ablehnen.
    }  // ↳ Ende der Abholprüfung.

    internal static bool ValidDeal(State s,int day){  // ↳ Definiert ValidDeal mit Rückgabetyp bool
        if(s.Deal is not {} d)return true;  // ↳ Liefert true, falls s.Deal is not {} d
        if(!Content.Buyers.TryGetValue(d.Buyer,out var b)||!b.Wants.Contains(d.K)||!Content.Goods.ContainsKey(d.K))return false;  // ↳ Liefert false, falls !Content.Buyers.TryGetValue(d.Buyer,out…
        var schedule=d.Schedule;  // ↳ Bei fehlender Terminangabe bleiben frühere Verträge auf vier Wochen festgelegt.
        if(!schedule.Valid||d.Cycle!=d.Rate?.Cycle||d.Cycle!=null&&(d.Rate?.Market==null||schedule==DealCycle.Standard))return false;  // ↳ Nur eine übereinstimmend belegte Sonderfolge darf vom Standard abweichen.
        if(d.Signed<1||d.Signed>day||d.Signed>int.MaxValue-DealLead-schedule.Span||d.Done<0||d.Done>=schedule.Count||d.Missed<0||d.Missed>=schedule.Count||!Euro.Valid(d.Price))return false;  // ↳ Begrenzt Zahlen vor der Termin- und Preisrechnung.
        if(d.Rate is {} rate){  // ↳ Prüft neue Zusagen am Beleg. Für ältere Verträge den damaligen Kurs nicht rückwirkend schätzen.
            int age=day-d.Signed;  // ↳ Am letzten offenen Termin sind höchstens 24 Tage seit Unterschrift vergangen.
            if(age>DealLead+schedule.Span||age>s.Farm.Reports.Count||  // ↳ Schützt den Zugriff auf die damalige Jahreszeit.
                (rate.Buyer,rate.K,rate.Grade,rate.Signed)!=(d.Buyer,d.K,d.Grade,d.Signed)||d.Grade!=1||  // ↳ Die aktuell ausgegebenen Verträge verlangen normale Güte.
                rate.Relations<0||rate.Relations>s.Farm.World.Relations.GetValueOrDefault(d.Buyer)||  // ↳ Nachträgliche Aufträge erhöhen den damaligen Aufschlag nicht.
                rate.Basis is <=0 or >500||!PossibleOpening(s.Farm,d.K,age,rate.Basis,rate.Market,rate.Gap)||  // ↳ Nutzt die gemeinsame Marktprüfung für den Tag der Zusage.
                rate.Unit!=ValleyDirector.RewardFor(Game.GradedPrice(rate.Basis,d.Grade),1,b,rate.Relations)||  // ↳ Ermittelt den gebundenen Stückpreis aus dem ursprünglichen Ansatz.
                d.Price!=rate.Unit*d.Units)return false;  // ↳ Erkennt gemeinsam veränderte Preise, Strafen und Boni vor dem Laden.
        }  // ↳ Ende der Belegprüfung.
        return d.Units==b.Limit*2&&d.Grade is >=0 and <=2&&d.Done+d.Missed<schedule.Count&&  // ↳ Ein gespeicherter Vertrag braucht mindestens einen offenen Termin.
            d.Next==d.Signed+DealLead+(d.Done+d.Missed)*schedule.Every&&d.Next>=day&&ValidPickups(s.Farm,d)&&  // ↳ Der nächste Termin ist offen und alle früheren müssen wirklich vorbei sein.
            d.Price>0&&Euro.Valid(d.Price*schedule.Count)&&d.Penalty==Euro.Round(d.Price*DealPenaltyShare)&&  // ↳ Prüft Gesamtpreis und Strafe je ausgefallener Abholung.
            d.Bonus==Euro.Round(d.Price*schedule.Count*DealBonusShare)&&(d.Cycle==null||Euro.Valid(d.Price*schedule.Count+d.Bonus));  // ↳ Sonderfolgen müssen wie im Angebot einschließlich Bonus buchbar sein.
    }  // ↳ Ende von ValidDeal
}  // ↳ Ende von Valley
