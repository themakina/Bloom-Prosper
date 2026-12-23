using System.Collections.Immutable;  // ↳ Bereits abgerechnete Termine können nicht nachträglich in der Liste überschrieben werden.
using System.Text.Json.Serialization;  // ↳ Lässt ältere Verträge ohne Beleg unverändert.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-066.06 und BP-066.10 · Liefervertrag mit wählbaren Abholterminen. Ein Betrieb aus dem Dorf, der eine Ware sucht, schließt auf Wunsch einen
// ↳ Vertrag über eine bis vier Lieferungen im Abstand von einem bis 28 Tagen. Es gelten bis zur doppelten
// ↳ Anfragemenge die gewählte Stückzahl, die Mindestgüte und ein fester Preis nach dem
// Anfragepreis des Tages. Am Abend des Liefertags holt der Abnehmer die Ware am Hof ab. Fehlt sie, zahlt der Hof die
// Vertragsstrafe, ein Viertel des Lieferpreises, soweit die Kasse reicht. Wer alle vereinbarten Lieferungen schafft, erhält
// mit der letzten einen Bonus von 10 % des Vertragswerts. Anfragen, ihre Zählung und das Verhältnis zum Abnehmer
// bleiben davon getrennt. Menge, Laufzeit, Vorlauf, Strafe und Bonus sind Spielannahmen.
public readonly record struct DealCycle(int Count,int Every){  // ↳ BP-066.10 · Anzahl der Abholungen und Abstand in ganzen Spieltagen.
    public static DealCycle Standard=>new(Valley.DealWeeks,Valley.DealEvery);  // ↳ Frühere Verträge und neue Entwürfe beginnen mit vier Wochen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Start {get;init;}  // ↳ Nur ein abweichender Vorlauf ergänzt die bisherige Terminfolge im Vertrag und im Preisbeleg.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Spot {get;init;}  // ↳ Nur nach ausdrücklicher Wahl zählt der Markt am Abholabend.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Stake {get;init;}  // ↳ Beide Geldfolgen lassen sich gemeinsam auf einen Anteil der bisherigen Regel absenken.
    [JsonIgnore] public int Strength=>Stake??100;  // ↳ Bestehende Höfe behalten ohne neues Feld den vollen bisherigen Satz.
    internal decimal ShortfallFee(decimal amount)=>Euro.Round(amount*Valley.DealPenaltyShare*Strength/100);  // ↳ Erst am Ende auf Cent runden, jeweils für einen ausgefallenen Abend.
    internal decimal CompletionBonus(decimal amount)=>Euro.Round(amount*Count*Valley.DealBonusShare*Strength/100);  // ↳ Der gleiche Anteil gilt für die vollständige Summe aller Abholungen.
    [JsonIgnore] public int Lead=>Start??Valley.DealLead;  // ↳ Bleibt ohne eigenen Vorlauf bei den bisherigen drei Tagen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? PartialFrom {get;init;}  // ↳ Ohne Mindestwahl gilt bei erlaubter Teilabholung weiterhin jedes einzelne Stück.
    internal bool FitsPartial(int units,bool allow)=>PartialFrom is not int n||allow&&n>=2&&n<units;  // ↳ Ein Stück und die volle Menge haben schon eigene eindeutige Vertragsformen.
    internal int Threshold(int units,bool allow)=>allow?PartialFrom??1:units;  // ↳ Die Abendplanung, der Ernteweg und die Abrechnung verwenden dieselbe Mindestzahl.
    [JsonIgnore] public bool Valid=>Count is >=1 and <=Valley.DealHorizon&&Every is >=1 and <=Valley.DealMaxGap&&  // ↳ Vor der Berechnung beide Faktoren gegen den Kalender begrenzen.
        (Stake is null or 20 or 40 or 60 or 80)&&  // ↳ Kein kostenloser Bonus, keine Erhöhung oder zweite Darstellung der Vorgabe.
        (Count>1||Every==Valley.DealEvery)&&(Start is null or (>=1 and <=Valley.DealMaxLead and not Valley.DealLead))&&Lead+Span<=Valley.DealHorizon;  // ↳ Für den Einzeltermin und den üblichen Vorlauf gibt es jeweils nur eine gültige Schreibweise.
    internal int? BoundUntil(int signed)=>Lead is <3 or >7||Every>7||Count>Valley.DealWeeks?signed+Lead+Span:null;  // ↳ Neue Zeiträume binden zusätzlich den letzten Tag, alte Belege behalten ihr Format.
    [JsonIgnore] public int Span=>(Count-1)*Every;  // ↳ Zeit zwischen erster und letzter Abholung.
    [JsonIgnore] public bool Weekly=>Count>1&&Every==Valley.DealEvery;  // ↳ Bei kürzeren Abständen bezeichnet eine Zeile einen Termin, keine Woche.
    public string Label(int number)=>Weekly?$"Woche {number}":$"Termin {number}";  // ↳ Verwendet dieselbe Nummerierung im Hofbuch und im Dorfhandel.
}  // ↳ Ende der vereinbarten Terminfolge.

// Der bei der Unterschrift geltende Marktansatz und der damalige Kundenaufschlag bleiben unabhängig
// von späteren Tagespreisen und weiteren Lieferungen erhalten. Die Zusage gilt für den einzelnen Artikel.
public sealed record DealRate(string Buyer,string K,int Grade,int Signed,decimal Basis,int Relations,decimal Unit){  // ↳ Bewahrt den vereinbarten Stückpreis samt seinen Grundlagen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Quantity {get;init;}  // ↳ Bindet eine kleinere Menge an den unterschriebenen Preisbeleg. Die volle Menge bleibt im bisherigen Format.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? BoundUntil {get;init;}  // ↳ Bei erweiterten Terminen reicht eine nachträglich geänderte Folge in beiden Feldern nicht.
    [JsonIgnore] public decimal MarketUnit=>Game.GradedPrice(Basis,Grade);  // ↳ Zeigt den damaligen Marktpreis der Mindestgüte vor dem Kundenaufschlag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealCycle? Cycle {get;init;}  // ↳ Bindet vom Standard abweichende Termine an die Preisvereinbarung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? Market {get;init;}  // ↳ Ohne Angabe gilt der frühere Festpreisbeleg vor Einführung der Abholnachweise.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool AllowPartial {get;init;}  // ↳ Die Wahl ist bei Unterzeichnung fest an den Stückpreis gebunden.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Gap {get;init;}  // ↳ Die tatsächliche Knappheit bei Unterschrift von einem früheren Regenzuschlag unterscheiden.
}  // ↳ Ende des Preisbelegs.
public readonly record struct DealBefore(int Offered,decimal Cash,int Sold,decimal Income);  // ↳ Bereitgestellte Stücke bis zum Soll, Kasse und vorherige Verkäufe für den Abgleich am selben Tag.
public sealed record DealSpot(decimal Basis,bool Market,int Gap,decimal Unit,int Supply,decimal Demand){  // ↳ Tatsächliche Marktlage vor dem Warenabgang, getrennt von der Zahlung.
    public decimal MarketUnit(int grade)=>Game.GradedPrice(Basis,grade);  // ↳ Auch der sichtbare frühere Marktpreis berücksichtigt die vereinbarte Güte.
}  // ↳ Ende des Tageskurses.
public readonly record struct DealPickup(int Day,int Units,decimal Paid,decimal Fee){  // ↳ Hält tatsächlich abgeholte Menge, Auszahlung und Vertragsstrafe getrennt fest.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealSpot? Spot {get;init;}  // ↳ Bei Festpreis und in alten Höfen bleibt allein der unterschriebene Preis maßgeblich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealBefore? Before {get;init;}  // ↳ Nur die freiwillige Teilabholung braucht die Werte vor der Buchung.
}  // ↳ Ende des Abholbelegs.

public sealed record DealNotice(int Requested,int LastDay,int Released);  // ↳ Merkt die bewusste Kündigung vor dem letzten weiterhin fälligen Abend.
public sealed record DealExit(SupplyDeal Contract,DealNotice Notice,int OriginalEnd,decimal ReleasedValue,decimal LostBonus){  // ↳ Diese Vorschau selbst gehört nicht zum Spielstand.
    public decimal Advance=>0m;  // ↳ Hausverträge zahlen ausschließlich bei Übergabe, nie vorab.
    public decimal Refund=>Advance;  // ↳ Für frei werdende Abende wurde deshalb kein Vorschuss eingenommen.
}  // ↳ Ende der Gegenüberstellung vor einer Kündigung.
public sealed class SupplyDeal  // ↳ Definiert die Klasse SupplyDeal
{  // ↳ Beginn von SupplyDeal
    public string Buyer="",K="";  // ↳ Legt Buyer, K vom Typ string an
    public int Units,Grade=1,Signed,Next,Done,Missed;  // ↳ Legt Units, Grade, Signed, Next, Done, Missed vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealRate? Rate;  // ↳ Vor diesem Beleg vereinbarte Preise bleiben Festpreise.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableList<DealPickup>? Pickups;  // ↳ Nur für abgeschlossene Termine eines noch laufenden Neuvertrags.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealCycle? Cycle;  // ↳ Lässt die gespeicherte Standardfolge auch in Altständen unverändert.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool AllowPartial;  // ↳ Alte und unveränderte Verträge verlangen die volle Menge.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DealNotice? Notice;  // ↳ Alte und ungekündigte Verträge brauchen kein Zusatzfeld.
    [JsonIgnore] public DealCycle OpenSchedule=>Notice==null?Schedule:Schedule with{Count=Done+Missed+1,Every=Done+Missed==0?Valley.DealEvery:Schedule.Every};  // ↳ Nur der Plan endet früher, die unterschriebene Folge und ihre Bonusbedingung bleiben unverändert.
    [JsonIgnore] public DealCycle Schedule=>Cycle??DealCycle.Standard;  // ↳ Alle Verbraucher lesen dieselbe wirksame Terminfolge.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableList<int>? LimitedDays;  // ↳ Nur die tatsächlich an der Buchungsgrenze ausgefallenen Abende festhalten.
    [JsonIgnore] public int Blocked=>LimitedDays?.Count??0;  // ↳ Teilmenge der verstrichenen Termine ohne Abholung, auch bei älteren Verträgen.
    [JsonIgnore] public int Shortfalls=>Missed-Blocked;  // ↳ Nur an diesen Abenden fehlte Ware.
    public decimal Price,Penalty,Bonus;  // ↳ Legt Price, Penalty, Bonus vom Typ decimal an
}  // ↳ Ende von SupplyDeal

public readonly record struct DealEvening(int Stock,int Growing,int Required,bool AllowPartial=false){  // ↳ Zeigt allein die vor dieser Abholung noch verfügbaren Mengen und ihr eigenes Soll.
    public int Missing=>Math.Max(0,Required-Stock-Growing);  // ↳ Frühere Fehlmengen erhöhen den Bedarf dieses Abends nicht.
    public int? PartialFrom {get;init;}  // ↳ Zeigt die individuell gewählte Untergrenze auch im laufenden Terminplan.
    public int ExpectedPickup=>Missing==0||AllowPartial&&Required-Missing>=(PartialFrom??1)?Required-Missing:0;  // ↳ Unterhalb der Mindestzahl bleibt der Bestand für den nächsten Abend im Haus.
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
    public DealRate? Rate {get;init;}  // ↳ Der Entwurf zeigt dieselbe Preisgrundlage, die der Abschluss bindet.
    public int Crossed {get;init;}  // ↳ Diese Stücke erfordern die Aufgabe einer Kreuzung und decken keinen Termin.
    public IReadOnlyList<DealWeek> Weeks {get;init;}=[];  // ↳ Zeigt die Fristen ausschließlich mit frei verfügbarer Ernte.
    public int Existing {get;init;}  // ↳ Ein früherer Entwurf darf zwischenzeitliche Zusagen nicht übergehen.
    public int DisplacedDay {get;init;}  // ↳ Erste zusätzliche Fehlmenge bei einem bereits gebundenen Abnehmer, sonst null als Tageszahl.
    public int DisplacedUnits {get;init;}  // ↳ Nur die zusätzliche Lücke verlangt eine gesonderte Bestätigung.
    public DealWeek? FirstGap=>Weeks.FirstOrDefault(w=>w.Balance<0);  // ↳ Ein späterer Überschuss kann eine frühere Lücke nicht aufheben.
    public bool Ok=>Block=="";  // ↳ Ok liefert Block==""
    public bool AllowPartial {get;init;}  // ↳ Die Entscheidung gehört zum gezeigten Angebot.
    public DealCycle Schedule {get;init;}=DealCycle.Standard;  // ↳ Die Auswahl gehört zum Angebot, nicht zu einer globalen Einstellung.
    public int Last=>First+Schedule.Span;  // ↳ Bei einer einzigen Abholung fallen der erste und letzte Termin zusammen.
}  // ↳ Ende von DealTerms

// BP-066.06 · Nur für den heutigen Abholabend, mit dem persönlichen Weg ab jetzt.
public sealed record DealTrip(int Needed,double Remaining,double? Minutes,string Reason){  // ↳ Ohne belastbaren Weg steht die Dauer ausdrücklich offen.
    public int MissingAfter {get;init;}  // ↳ So viele Stück fehlen selbst nach rechtzeitiger Rückkehr mit der Teilernte.
    public bool Tight=>Minutes is {} time&&time>=Remaining;  // ↳ Wie im Arbeitsplan ist eine Ankunft zur Tagesgrenze nicht sicher rechtzeitig.
}  // ↳ Ende der unverbindlichen Zeitschätzung.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int DealWeeks=4,DealEvery=7,DealLead=3;  // ↳ Unverändert vier Termine im Wochenabstand ab dem dritten Folgetag.
    public const int DealMaxLead=28,DealMaxGap=28,DealHorizon=112;  // ↳ Der letzte Abend liegt spätestens 112 Tage nach der Zusage und damit innerhalb der Tagesberichte.
    public const decimal DealPenaltyShare=.25m,DealBonusShare=.1m;  // ↳ Legt DealPenaltyShare, DealBonusShare vom Typ decimal an
    readonly record struct DealStamp(string Buyer,string K,int Units,int Grade,int Signed,int Next,int Done,int Missed,  // ↳ Bindet Vertrag und bereits abgerechnete Termine an diesen Hof.
        decimal Price,decimal Penalty,decimal Bonus,DealCycle? Cycle,DealRate? Rate,ImmutableList<DealPickup>? Pickups,ImmutableList<int>? LimitedDays,bool AllowPartial,DealNotice? Notice);  // ↳ Auch den Grund für ausgefallene Abholungen an die tatsächliche Abrechnung binden.
    DealStamp[] confirmedDeal=[];  // ↳ Die geprüften Zusagen bleiben bis zur nächsten tatsächlichen Änderung gebunden.
    static DealStamp Stamp(SupplyDeal d)=>new(d.Buyer,d.K,d.Units,d.Grade,d.Signed,d.Next,d.Done,d.Missed,  // ↳ Schützt jeden Vertrag einschließlich des Preisbelegs und aller bisherigen Abholungen.
        d.Price,d.Penalty,d.Bonus,d.Cycle,d.Rate,d.Pickups,d.LimitedDays,d.AllowPartial,d.Notice);  // ↳ Die Beleglisten sind unveränderlich.
    DealStamp[] DealState()=>Contracts.Select(Stamp).ToArray();  // ↳ Nur nach Laden, bestätigter Unterschrift oder echter Abrechnung neu erfassen.
    internal bool DealIntact{  // ↳ Verhindert eine nachträglich geänderte Zusage auch unter den später fälligen Verträgen.
        get{  // ↳ Prüft den üblichen Einzelvertrag ohne dauernde Listenbildung.
            if(S.Deal==null)return confirmedDeal.Length==0&&S.FurtherDeals==null;  // ↳ Kein Nachtrag ohne erste Unterschrift.
            if(confirmedDeal.Length!=1+(S.FurtherDeals?.Count??0)||confirmedDeal[0]!=Stamp(S.Deal))return false;  // ↳ Die nächste Abholung steht immer vorn.
            for(int i=1;i<confirmedDeal.Length;i++)if(S.FurtherDeals![i-1] is not {} d||confirmedDeal[i]!=Stamp(d))return false;  // ↳ Auch vertauschte Abnehmer bleiben erkennbar.
            return S.FurtherDeals is not {Count:0};  // ↳ Keine leere Zusatzliste im alten Format.
        }  // ↳ Ende des Vertragsvergleichs.
    }  // ↳ Ende der Prüfung auf unveränderte Zusagen.
    public IEnumerable<SupplyDeal> Contracts{  // ↳ Liefert die laufenden Verträge in der Reihenfolge ihrer nächsten Fälligkeit.
        get{  // ↳ Der früheste Abend bleibt für bestehende Zugriffe unmittelbar verfügbar.
            if(S.Deal!=null)yield return S.Deal;  // ↳ Bisherige Höfe kennen ausschließlich diesen ersten Eintrag.
            if(S.FurtherDeals!=null)foreach(var d in S.FurtherDeals)if(d!=null)yield return d;  // ↳ Fehlerhafte leere Einträge weist die Ladeprüfung ab.
        }  // ↳ Ende der Auflistung.
    }  // ↳ Ende der laufenden Verträge.
    void ArrangeContracts(IEnumerable<SupplyDeal> contracts){  // ↳ Nach jeder Unterschrift und Abholung die nächste Fälligkeit bestimmen.
        var ordered=contracts.OrderBy(d=>d.Next).ToArray();  // ↳ Vor dem Austausch auslesen, damit die vorherige Liste vollständig bleibt.
        S.Deal=ordered.FirstOrDefault();S.FurtherDeals=ordered.Length>1?ordered.Skip(1).ToList():null;  // ↳ Nach der letzten parallelen Abholung genügt wieder das bisherige Speicherformat.
        confirmedDeal=DealState();  // ↳ Bindet alle Verträge zugleich.
    }  // ↳ Ende der zeitlichen Einordnung.
    public static IEnumerable<int> PickupDays(SupplyDeal d){  // ↳ Nur noch offene Abende tragen zur Planung bei.
        for(int i=d.Done+d.Missed;i<d.OpenSchedule.Count;i++)yield return d.Next+(i-d.Done-d.Missed)*d.Schedule.Every;  // ↳ Die bereits gebuchten Stücke stehen nicht ein zweites Mal zur Verfügung.
    }  // ↳ Ende der offenen Termine.
    public SupplyDeal? ContractFor(string k)=>S.Deal?.K==k?S.Deal:S.FurtherDeals?.FirstOrDefault(d=>d.K==k);  // ↳ Die Verkaufsansicht sucht zuerst die gewählte Ware.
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
    static decimal MissedDealFee(SupplyDeal deal,decimal cash)=>Math.Min(deal.Penalty,Math.Max(0,cash));  // ↳ Deckelt Vorschau und tatsächliche Strafe mit der Kasse unmittelbar vor der Abholung.
    public decimal MissedPickupRisk(decimal cash,bool sold=false){  // ↳ Schätzt nur die heutige Strafe, ohne einen möglichen Erlös zu versprechen.
        if(Deal is not {} d||d.Next!=F.Day||!DealIntact)return 0;  // ↳ Zukünftige Fehlmengen und alte Plansalden lösen keinen Vorabzug aus.
        int free=sold?0:DealStock(d.K,d.Grade);  // ↳ Nach vollständigem Abverkauf fehlt auch die zuvor freie Ware.
        if(free>=d.Units)return 0;  // ↳ Auch bei Teilübergabe gilt die vereinbarte Strafe für die fehlende Menge.
        return MissedDealFee(d,cash);  // ↳ Die Vorschau verändert weder Bestand noch Kasse.
    }  // ↳ Ende von MissedPickupRisk
    public (int Stock,int After,int Reduced) DealSale(string key,int grade,int units){  // ↳ Vergleicht den freien Hausvorrat vor und nach der gewählten Verkaufsmenge am nächsten Abholabend.
        if((ContractFor(key)??Deal) is not {} d)return default;  // ↳ Kein Liefervertrag bindet die Auswahl.
        int stock=S.Lots.Where(l=>l.K==d.K&&l.Q>=d.Grade&&l.Until>=d.Next).Sum(FreeForSale);  // ↳ Nur heute freie und bis einschließlich zum Termin haltbare Ware zählt.
        if(key!=d.K||grade<d.Grade||grade>2||units<=0||IngredientHeld(key,grade))return (stock,stock,0);  // ↳ Keine geeignete Ware verlässt das Haus.
        var selected=Allocate(key,grade,Math.Min(units,BarrowLimit));  // ↳ Nimmt wie Ship zuerst die Chargen mit der kürzesten Restfrist.
        int after=stock-selected.Count(id=>FindLot(id)!.Until>=d.Next);  // ↳ Früher verderbende Stücke fehlen am Abholabend ohnehin.
        int risk=Math.Max(0,Math.Min(d.Units,stock)-after);  // ↳ Trennt die zusätzliche Lücke von einer bereits offenen Menge.
        return (stock,after,risk>0?selected.Count-risk:0);  // ↳ Bei Bedarf bleibt nur der verkäufliche Teil ohne weitere Lücke für diesen Termin.
    }  // ↳ Die Vorschau reserviert und bucht nichts.
    // What the beds with this crop yield by the given day in the grade or better.
    public int DealGrowing(string k,int grade,int until)=>  // ↳ Die Ernteauskunft verwendet dieselben Beete wie die Fristen und der heutige Arbeitsweg.
        DealBeds(k).Where(t=>RipeDay(t)<=until&&Game.Grade(t)>=grade).Sum(t=>Game.HarvestUnits(t));  // ↳ Nur rechtzeitige Reife und passende Güte zählen.
    HashSet<int> BedsWithoutProduce()=>Player.Jobs.Where(j=>j.Tool is "save_seed" or "uproot").Select(j=>j.Id).ToHashSet();  // ↳ Saatgewinnung und Räumung erzeugen keine Frischware.
    public int DealCrossed(string k,int grade,int until)=>SeedCrop(k)?  // ↳ Zeigt dieselbe bedingte Menge auch während eines laufenden Vertrags.
        DealBeds(k,true).Where(t=>RipeDay(t)<=until&&Game.Grade(t)>=grade).Sum(t=>Game.HarvestUnits(t)):0;  // ↳ Ausgefallene Güte und zu späte Ernte zählen nicht.
    IEnumerable<Tile> DealBeds(string k,bool crossed=false){  // ↳ Beide Mengen verwenden dieselben Reservierungen und schließen einander aus.
        var excluded=BedsWithoutProduce();  // ↳ Abbruch und Laden wirken beim nächsten Blick auf den Plan.
        return F.Tiles.Where(t=>t.Bed&&t.Crop==k&&!excluded.Contains(t.Id)&&CrossProtected(t)==crossed);  // ↳ Wochenrechnung und heutige Abholroute überspringen alle geschützten Mutterbeete.
    }  // ↳ Ende der Beetauswahl für den Vertrag.

    internal readonly record struct DealSupply(int From,int Until,int Grade,int Units,bool Harvest=false,bool Dry=false,int FrostLoss=0,int? FrostGrade=null,bool Planned=false){  // ↳ Nur der Saatvergleich markiert eine noch nicht vorhandene Quelle.
        internal DealSupply AfterFrost()=>this with{Units=Units-FrostLoss,Grade=FrostGrade??Grade};  // ↳ Dieselbe Nachtwirkung gilt in Vertragsvergleich und Saatplanung.
    }  // ↳ Diese Rechengröße gehört nicht zum gespeicherten Liefervertrag.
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
    public IReadOnlyList<DealWeek> RemainingDealWeeks()=>S.Deal is {} d?RemainingDealWeeks(d):[];  // ↳ Alte Aufrufe beziehen sich weiterhin auf den nächsten Vertrag.
    public IReadOnlyList<DealWeek> RemainingDealWeeks(SupplyDeal d)=>DealSchedule(d.Next,d.Units,d.Grade,DealSources(d.K),  // ↳ Berücksichtigt auch frühere Abholungen aus konkurrierenden Zusagen derselben Ware.
        d.OpenSchedule,d.Done+d.Missed,d.AllowPartial,Contracts.Where(other=>other!=d&&other.K==d.K));  // ↳ Der eigene Vertrag erscheint nur einmal.

    public sealed record ColdTransit(bool Staff,bool Loaded,bool Returning,int Chosen,int Product,double? Minutes,DealEvening? Arrival,int WorseDay);  // ↳ Ein tatsächlicher Ladeschein mit eigener Vorschau, keine zweite bestellbare Fahrt.
    double? HomeMinutes(Freight trip){  // ↳ Restweg und Umschlag bei unverändertem Wegnetz vom tatsächlichen Standort aus.
        var actor=S.People[trip.Actor];var job=actor.Jobs[0];  // ↳ Der bestätigte Auftrag hält den aktuellen Halt fest.
        var at=actor.Next??actor.At;double elapsed=actor.Next.HasValue?(1-actor.Alpha)*Map.Cost(actor.At,at):0;  // ↳ Die bereits zurückgelegte Teilstrecke nicht erneut zählen.
        bool Walk(Cell goal,bool underway){  // ↳ Eine bereits gewählte Strecke hat Vorrang vor einer neu berechneten.
            IEnumerable<Cell>? path=underway&&actor.Road.Count>0?actor.Road:Map.Find(at,goal);  // ↳ Der zweite Abschnitt beginnt erst am Schuppen.
            if(path==null)return false;  // ↳ Keine erfundene Dauer ohne Verbindung.
            foreach(var step in path){elapsed+=Map.Cost(at,step);at=step;}  // ↳ Dieselben Geländezeiten wie beim tatsächlichen Gehen.
            return at==goal;  // ↳ Eine veraltete Strecke darf keine günstige Ankunft liefern.
        }  // ↳ Ende eines Abschnitts.
        if(!Walk(job.Goal,true))return null;  // ↳ Im laufenden Abschnitt kann das Laden schon begonnen haben.
        elapsed+=Math.Max(0,Length(job)-actor.Work)/Rate(actor,job);  // ↳ Nur noch die restliche Arbeitsdauer am aktuellen Ziel.
        if(!trip.Loaded){  // ↳ Nach dem Laden fehlt noch der Weg zum Haus samt Abladen.
            if(!Walk(Home.Door,false))return null;  // ↳ Einen versperrten Heimweg nicht als gesichert ausweisen.
            elapsed+=Duration("unload");  // ↳ Der Umschlag dauert für beide Fahrer gleich lang.
        }  // ↳ Beim Rücktransport ist der Schuppen bereits das einzige verbleibende Ziel.
        return elapsed*ClockRate;  // ↳ Minuten im Spiel ohne die bereits vergangene Fahrzeit.
    }  // ↳ Die Vorschau verändert weder Auftrag noch Weg.
    public sealed record ColdPickup(int Lot,int Free,int Capacity,Manifest? Trip,DealEvening? After,int WorseDay,string Reason){  // ↳ Nur eine heutige Heimfahrt ohne Reservierung.
        public ColdTransit? Inbound {get;init;}  // ↳ Nur bei einer bereits bestätigten Heimfahrt aus der gewählten Kühlung.
        public ColdWait? Wait {get;init;}  // ↳ Alternative bei zu kurzer Haltbarkeit, nie zum erreichbaren Hausbestand addieren.
    }  // ↳ Ende des Vergleichs.
    public ColdPickup? ColdForPickup(int id,int day,SupplyDeal? signed,DealTerms? draft,bool staff=false){  // ↳ Prüft eine reale Kühlcharge vor der Unterschrift und bei laufender Zusage gleich.
        if((signed==null)==(draft==null)||FindLot(id) is not {Store:>0} lot)return null;  // ↳ Kein Mischfall und keine bereits im Haus liegende Ware.
        if(signed==null){  // ↳ Nur die tatsächlich noch angebotenen Termine vergleichen.
            var quote=DealQuote(draft!.K,draft.Schedule,draft.AllowPartial,draft.Grade,draft.Units,draft.Buyer);  // ↳ Eine Kollision mit einem neuen Vertrag macht den Entwurf unbrauchbar.
            if(!quote.Ok||quote.First!=draft.First)return null;  // ↳ Kein stiller Wechsel des Kalenders.
            signed=new(){Buyer=quote.Buyer,K=quote.K,Grade=quote.Grade,Units=quote.Units,Next=quote.First,Cycle=quote.Schedule,AllowPartial=quote.AllowPartial};  // ↳ Die Vorschau belegt keinen echten Abholabend.
        }else if(!Contracts.Contains(signed))return null;  // ↳ Nur weiter wirksame Zusagen einbeziehen.
        if(lot.K!=signed.K||!PickupDays(signed).Contains(day))return null;  // ↳ Artikel und Abend müssen zum ausgewählten Vertrag gehören.
        int free=FreeCooled(lot),capacity=TransportLimit(staff);  // ↳ Echte Vormerkungen und aktuelle Tragkraft statt der gesamten Kühlmenge.
        ColdPickup Block(string reason,Manifest? trip=null)=>new(id,free,capacity,trip,null,0,reason);  // ↳ Ohne ausführbare Fahrt keine fiktive Hausmenge.
        (DealEvening Evening,int Worse) Compare(IEnumerable<DealSupply> cargo){  // ↳ Entwurf und laufende Fahrt verwenden dieselbe zeitliche Zuteilung.
            var others=Contracts.Where(x=>x.K==signed.K&&x!=signed).ToArray();  // ↳ Auch alle anderen Käufer derselben Ware beachten.
            Dictionary<int,DealEvening> Plan(IEnumerable<DealSupply> supply){  // ↳ Mengen nach Abholabend zusammenführen.
                var result=new Dictionary<int,DealEvening>();  // ↳ Je Abend darf genau ein Käufer kommen.
                AllocateWeeks(signed.Next,signed.Units,supply,signed.OpenSchedule,signed.Done+signed.Missed,null,signed.AllowPartial,minimumGrade:signed.Grade,others:others,byDay:result);  // ↳ Die normalen Güte- und Teilmengenregeln verwenden.
                return result;  // ↳ Die echten Verträge bleiben unverändert.
            }  // ↳ Ende der Zuteilung.
            var sources=DealSources(lot.K).ToArray();var before=Plan(sources);var after=Plan(sources.Concat(cargo));  // ↳ Die Fracht steht noch nicht im Haus.
            int worse=after.Where(x=>x.Value.Missing>before[x.Key].Missing).Select(x=>x.Key).DefaultIfEmpty().Min();  // ↳ Auch eine neu mögliche frühere Vollabholung kann andere Zusagen verdrängen.
            return (after[day],worse);  // ↳ Für beide Wege zählt nur der gewählte Abend.
        }  // ↳ Ende des gemeinsamen Vergleichs.
        if(Trip is {Target:0} run&&run.Source==lot.Store&&FreightIntact&&run.Lines.Any(x=>x.Lot==id)){  // ↳ Nur die bereits gebundene Heimladung der gewählten Charge verfolgen.
            int chosen=run.Lines.Where(x=>x.Lot==id).Sum(x=>x.N);  // ↳ Eine Teilentnahme ist kein Transport der ganzen Charge.
            double? minutes=HomeMinutes(run);  // ↳ Die tatsächliche Fahrt entscheidet über Person, Restweg und Umschlag.
            var cargo=new List<DealSupply>();  // ↳ Die gesamte bereits gebundene Ladung dieser Ware gemeinsam vergleichen.
            foreach(var line in run.Lines){  // ↳ Andersartige Produkte und für die Küche gesperrte Ware stehen nicht zur Verfügung.
                if(FindLot(line.Lot) is not {} item||item.K!=lot.K||IngredientHeld(item.K,item.Q))continue;  // ↳ Für frühere Käufer kann auch eine niedrigere Güte nützlich sein.
                cargo.Add(new(F.Day,item.Until,item.Q,line.N));  // ↳ Haltbarkeit und Güte dieser einen Position übernehmen.
            }  // ↳ Ende der Ladescheinprüfung.
            string reason=run.Returning?"Fahrt abgebrochen. Die Ladung geht zum Schuppen zurück.":minutes==null?"Restweg offen. Zugang zum Lager prüfen.":  // ↳ Eine Rückladung darf die Abholung nicht mehr verbessern.
                F.Minutes+minutes.Value+Turnaround(run.Loaded?0:1)>=1440-1e-8?"Ankunft bis Mitternacht unsicher. Nächsten Tag neu prüfen.":  // ↳ Auch die Zeit für den Wechsel zwischen beiden Aufgaben einplanen.
                cargo.Count==0?"Ware für die Küche gebunden. Keine freie Menge für die Abholung.":"";  // ↳ Keine Freigabe der Küchenreserve unterstellen.
            DealEvening? arrival=null;int displaced=0;  // ↳ Bei zu knapper Zeit bleibt die Liefermenge bewusst offen.
            if(reason=="")(arrival,displaced)=Compare(cargo);  // ↳ Den gesamten Ladeschein höchstens einmal in diesen Plan einsetzen.
            var underway=new ColdTransit(run.Actor==1,run.Loaded,run.Returning,chosen,cargo.Sum(x=>x.Units),minutes,arrival,displaced);  // ↳ Abfrage der echten Fahrt statt erneuter Bestellung.
            return new(id,free,TransportLimit(underway.Staff),null,null,0,reason){Inbound=underway};  // ↳ Keine zweite Fahrt und keine vorzeitige Gutschrift.
        }  // ↳ Nur ungebundene Chargen lassen sich für eine neue Heimfahrt prüfen.
        if(lot.Q<signed.Grade)return Block("Diese Charge erreicht die vereinbarte Güte nicht.");  // ↳ Niedrigere Güte nicht als Ersatz anbieten.
        if(free==0)return Block("Keine freie Ware. Prüfe Reservierung und Haltbarkeit.");  // ↳ Auch während einer laufenden Fahrt nur freie Reste anzeigen.
        ColdWait? wait=null;  // ↳ Nur bei einer zu kurzen Haltbarkeit ist weiteres Kühlen entscheidend.
        if(lot.Until<day&&Chillable(lot)){  // ↳ Die Rechnung beschränkt sich auf erreichbare Kühlgewinne der nächsten Woche.
            CashPlan(Math.Min(ForecastDays,day-F.Day),0,out var cooling);  // ↳ Vorhandene Prognose mit eingerechneten Zahlungen und tatsächlicher Akkuladung.
            wait=ColdLife(lot,cooling,day);  // ↳ Eine mögliche spätere Fahrt reserviert keine Kapazität.
        }  // ↳ Ende der Wartealternative.
        var trip=PlanFreight(new(lot.Store,0,Math.Min(capacity,free),staff,id));  // ↳ Fahrt bis zum Haus mit genau dieser Charge.
        if(!trip.CanStart)return Block(trip.Reason) with{Wait=wait};  // ↳ Verwende die Sperre der tatsächlichen Tour.
        if(F.Minutes+trip.Budget>=1440-1e-8)return Block("Heute reicht die Zeit bis Mitternacht nicht sicher. Morgen erneut prüfen.",trip) with{Wait=wait};  // ↳ Einschließlich Ladezeit muss die Heimfahrt heute noch abschließbar sein.
        var impact=Compare([new(F.Day,lot.Until,lot.Q,trip.Count)]);  // ↳ Nur die im Vorschlag tatsächlich tragbare Teilmenge einsetzen.
        return new(id,free,capacity,trip,impact.Evening,impact.Worse,""){Wait=wait};  // ↳ Der Entwurf bleibt von einer laufenden Fahrt getrennt.
    }  // ↳ Ende der Kühlwarenprüfung.
    public DealTrip? TodayDealTrip(){  // ↳ Rechnet nur beim Blick auf den fälligen Vertrag, ohne einen Auftrag zu erteilen.
        if(S.Deal is not {} d||d.Next!=F.Day)return null;  // ↳ Künftige Standorte und freie Arbeitszeit sind noch unbekannt.
        int need=d.Units-DealStock(d.K,d.Grade);  // ↳ Die im Haus verfügbaren Stücke müssen nicht erneut geholt werden.
        if(need<=0)return null;  // ↳ Ohne Erntebedarf entfällt auch der Zeitvergleich.
        double left=1440-F.Minutes;  // ↳ Die automatische Abholung geschieht beim Abschluss des Tages.

        int carried=S.Lots.Where(l=>Carried(l.Id)&&l.K==d.K&&l.Q>=d.Grade).Sum(l=>l.N);  // ↳ Berücksichtigt den bereits gepflückten Teil auf dem Rückweg genau einmal.
        var beds=DealBeds(d.K).Where(t=>t.Ready&&Game.Grade(t)>=d.Grade).OrderBy(t=>t.Id).ToArray();  // ↳ Heute zählen nur freie, reife Beete in passender Güte.
        int available=carried+beds.Sum(t=>Game.HarvestUnits(t));  // ↳ Nur die heute erreichbare Güte aus Korb und reifen Beeten ist ein möglicher Zusatzerlös.
        int missing=Math.Max(0,need-available);  // ↳ Auch eine vollständige Runde kann eine Restlücke lassen.
        if(available==0||d.Units-missing<d.Schedule.Threshold(d.Units,d.AllowPartial))return null;  // ↳ Keine Extraernte empfehlen, wenn selbst danach keine Abholung möglich wäre.
        need-=missing;  // ↳ Für eine Teilabholung zählt der Weg bis zur zusätzlich verkaufbaren Menge.
        DealTrip Open(string reason)=>new(need,left,null,reason){MissingAfter=missing};  // ↳ Bei belegter Arbeit bleibt die Dauer unbekannt.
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
            if(home>=need)return new(need,left,minutes,""){MissingAfter=missing};  // ↳ Erst mit Entladung ist die vollständige oder anteilige Menge im Haus.
        }  // ↳ Ende der bekannten Entladungen.
        return Open("Zeit offen. Ernte und Rückweg prüfen.");  // ↳ Der Plan belegt keine vollständige Einlagerung bis zum Termin.
    }  // ↳ Ende der Zeitprüfung am Abholtag.

    internal static DealWeek[] DealSchedule(int first,int units,int grade,IEnumerable<DealSupply> sources,DealCycle schedule,int closed=0,bool allowPartial=false,IEnumerable<SupplyDeal>? others=null){  // ↳ Angebot und laufender Vertrag verwenden dieselbe zeitliche Zuteilung.
        if(!schedule.Valid||closed<0||closed>=schedule.Count)return [];  // ↳ Fehlerhafte Fortschritte erzeugen keine negative oder übergroße Vorschau.
        var all=sources.ToArray();  // ↳ Jeder einzelne Abnehmer prüft seine eigene Mindestgüte aus dem gemeinsamen Vorrat.
        bool frost=all.Any(l=>l.FrostGrade!=null||l.FrostLoss>0);  // ↳ Ohne weitere Frostwirkung genügt die normale Rechnung.
        int[]? supplied=frost?new int[schedule.Count-closed]:null;  // ↳ Für den Vergleich zählt die tatsächlich deckbare Einzelrate.
        var weeks=AllocateWeeks(first,units,all,schedule,closed,supplied,allowPartial,minimumGrade:grade,others:others);  // ↳ Rechnet alle offenen Fristen mit dem derzeitigen Ertrag.
        if(supplied==null)return weeks;  // ↳ Die Wasserwarnung bleibt auch ohne Frost erhalten.
        var reduced=all.Select(l=>l.AfterFrost());  // ↳ Prüft die Mindestgüte nach der aktuellen Frostnacht erneut.
        int[] covered=new int[weeks.Length];  // ↳ Auch Ausweichware kann nur einer Abholung zugeteilt werden.
        var alternative=AllocateWeeks(first,units,reduced,schedule,closed,covered,allowPartial,minimumGrade:grade,others:others);  // ↳ Bezieht die veränderte Gütereihenfolge und vorherigen Verbrauch ein.
        for(int i=0;i<weeks.Length;i++){  // ↳ Die heutige Nacht kann eine spätere Frist treffen, ohne weiteres Wetter anzunehmen.
            int delta=supplied[i]-covered[i];  // ↳ Bei genug Ersatz oder schon fehlender Ware entsteht keine doppelte Lücke.
            int combined=Math.Max(weeks[i].WaterRisk,delta+alternative[i].WaterRisk);  // ↳ Trockenheit trifft nur die nach Frost noch verwendbaren Stücke.
            weeks[i]=weeks[i] with{FrostRisk=Math.Max(0,delta),NightRisk=combined};  // ↳ Der normale Saldo bleibt unverändert.
        }  // ↳ Ende des Vergleichs je Termin.
        return weeks;  // ↳ Kein Eingriff in Lager, Schutzmaßnahmen oder Vertrag.
    }  // ↳ Ende der Fristenvorschau.

    static DealWeek[] AllocateWeeks(int first,int units,IEnumerable<DealSupply> sources,DealCycle schedule,int closed,int[]? supplied,bool allowPartial,  // ↳ Verteilt alle passenden Mengen nur einmal nach Güte und Haltbarkeit.
        OutletPickup[]? outlets=null,int minimumGrade=0,IEnumerable<SupplyDeal>? others=null,Dictionary<int,DealEvening>? byDay=null){  // ↳ Nur der Saatplan benötigt zusätzlich die je Abend aus dem Entwurf entnommene Teilmenge.
        var lots=sources.OrderBy(l=>l.Grade).ThenBy(l=>l.Until).ToArray();  // ↳ Entspricht der Abholung nach niedrigster passender Güte und kürzester Haltbarkeit.
        var weeks=new DealWeek[schedule.Count-closed];  // ↳ Erzeugt genau eine Zeile je offenem Abholabend.
        int stored=0,harvested=0;  // ↳ Hält bereits zugeteilte Mengen getrennt nach ihrer Herkunft fest.
        var own=Enumerable.Range(0,weeks.Length).Select(i=>(Day:first+i*schedule.Every,Index:i,Grade:minimumGrade,Units:units,Partial:allowPartial,Minimum:schedule.PartialFrom));  // ↳ Jedem angezeigten Abend bleibt sein Platz im Vertrag zugeordnet.
        var extra=(others??[]).SelectMany(d=>PickupDays(d).Select(day=>(Day:day,Index:-1,Grade:d.Grade,Units:d.Units,Partial:d.AllowPartial,Minimum:d.Schedule.PartialFrom)));  // ↳ Fremde Termine entnehmen aus denselben Chargen, ohne den Vertragssaldo zu erhöhen.
        foreach(var slot in own.Concat(extra).OrderBy(t=>t.Day)){  // ↳ Kürzere und längere Intervalle können sich beliebig abwechseln.
            int i=slot.Index,day=slot.Day;  // ↳ Negative Indizes bezeichnen die anderen Abnehmer.
            var ready=lots.Where(l=>l.Grade>=slot.Grade&&l.From<=day&&day<=l.Until);  // ↳ Menge und Güte werden erst am tatsächlichen Abholabend geprüft.
            int stock=ready.Where(l=>!l.Harvest).Sum(l=>l.Units),growing=ready.Where(l=>l.Harvest).Sum(l=>l.Units);  // ↳ Enthält nur noch nicht verbrauchte Stücke.
            var evening=new DealEvening(stock,growing,slot.Units,slot.Partial){PartialFrom=slot.Minimum};  // ↳ Eine Teilabholung gilt nur ab der eigenen Mindestzahl.
            if(byDay!=null)byDay[day]=evening;  // ↳ Optional auch die Zwischenabende konkurrierender Zusagen zum Vergleich festhalten.
            if(i>=0){  // ↳ Nur der aufgerufene Vertrag liefert Zeilen für die Anzeige.
                int expiring=lots.Where(l=>l.Grade>=minimumGrade&&l.Until<day&&(i==0||l.Until>=day-schedule.Every)).Sum(l=>l.Units);  // ↳ Verfall nach bereits erfolgten Fremdentnahmen.
                if(outlets!=null){  // ↳ Trennt vor der Entnahme die echte Beetprognose vom hypothetischen Neuanbau.
                    int pending=ready.Where(l=>l.Planned).Sum(l=>l.Units);  // ↳ Nur noch nicht zugeteilte, bereits haltbare Planware zählt für diesen Abend.
                    outlets[i]=new(day,minimumGrade,units,stock,growing-pending,0,evening.Missing,allowPartial){PlanReady=pending,PartialFrom=schedule.PartialFrom};  // ↳ Der Saatplan sieht die tatsächliche Abholgrenze.
                }  // ↳ Die reguläre Vertragsrechnung braucht diese Aufteilung nicht.
                if(supplied!=null)supplied[i]=units-evening.Missing;  // ↳ Trennt die heute deckbare Menge von früheren Fehlmengen und Überschuss.
                int dry=ready.Where(l=>l.Harvest&&l.Dry&&l.From==day).Sum(l=>l.Units);  // ↳ Nur bei Reife genau am Abholtag kostet die heutige Wachstumspause den Termin.
                int risk=Math.Max(0,dry-Math.Max(0,stock+growing-units));  // ↳ Sonst nutzbarer Überschuss fängt den möglichen Ausfall auf.
                weeks[i]=new(closed+i+1,day,stored+stock,harvested+growing,(i+1)*units,evening){WaterRisk=risk,NightRisk=risk,Expiring=expiring};  // ↳ Behält die ursprüngliche Terminnummer bei, summiert aber nur den noch offenen Bedarf.
            }  // ↳ Ende der eigenen Terminzeile.
            int left=evening.ExpectedPickup;  // ↳ Nur die in der Abendansicht erwartete Abholung mindert die verfügbaren Reste.
            for(int j=0;j<lots.Length&&left>0;j++){  // ↳ Teilt auch größere Chargen über mehrere Abende auf.
                var lot=lots[j];  // ↳ Arbeitet ausschließlich auf der lokalen Kopie.
                if(lot.Grade<slot.Grade||lot.From>day||lot.Until<day)continue;  // ↳ Überspringt noch unreife oder nicht mehr haltbare Stücke.
                int take=Math.Min(left,lot.Units);  // ↳ Begrenzt die Entnahme auf die noch fehlende Menge.
                lots[j]=lot with{Units=lot.Units-take};  // ↳ Verhindert eine zweite Zuordnung derselben Stücke.
                if(i>=0&&outlets!=null&&lot.Planned)outlets[i]=outlets[i] with{Planned=outlets[i].Planned+take};  // ↳ Bei Vollabnahme zählen nur die entnommenen neuen Stücke, nicht der gesamte durch sie ermöglichte Absatz.
                if(i>=0){if(lot.Harvest)harvested+=take;else stored+=take;}  // ↳ Bereits verwendete Stücke bleiben auch nach Ablauf der ursprünglichen Haltbarkeit im kumulierten Vergleich.
                left-=take;  // ↳ Beendet die Vergabe, sobald der Termin gedeckt ist.
            }  // ↳ Ende der Verteilung für diesen Abend.
        }  // ↳ Ende der Terminfolge.
        return weeks;  // ↳ Die Vorschau löst keine Abholung oder Vertragsstrafe aus.
    }  // ↳ Ende der Fristenprüfung.

    public static int DealMaximum(Buyer buyer)=>buyer.Limit*2;  // ↳ Die bisherige Vertragsmenge bleibt die Obergrenze des Betriebs.
    public DealTerms DealQuote(string k)=>DealQuote(k,DealCycle.Standard);  // ↳ Bewahrt die bisherige Auswahl an allen bestehenden Aufrufstellen.
    public DealTerms DealQuote(string k,DealCycle schedule,bool allowPartial=false,int grade=1,int? quantity=null,string? buyer=null){  // ↳ Ein weiterer Vertrag verlangt die ausdrückliche Wahl seines Abnehmers.
        if(grade is <0 or >2)return Refuse("Wähle B, A oder Premium als Mindestgüte.");  // ↳ Ungültige Güten vor jeder Markt- und Bestandsabfrage abweisen.
        DealTerms Refuse(string why)=>new("",k??"",0,1,0,0,0,0,0,0,0,"",why);  // ↳ Definiert die lokale Funktion Refuse
        if(!schedule.Valid)return Refuse("Vorlauf und Abstand je 1 bis 28 Tage. Letzte Abholung spätestens in 112 Tagen.");  // ↳ Unzulässige Eingaben vor jeder Terminrechnung verwerfen.
        if(F.Day>int.MaxValue-schedule.Lead-schedule.Span)return Refuse("Die Abholung liegt außerhalb des Kalenders.");  // ↳ Auch die letzte Abholung nach längerem Vorlauf muss in den Kalender passen.
        if(k==null||!Content.Goods.ContainsKey(k)||!Produce(k))return Refuse("Unbekannte Ware.");  // ↳ Liefert Refuse("Unbekannte Ware."), falls k==null||!Content.Goods.ContainsKey(k…
        if((buyer??DealBuyer(k)) is not {} id||!Content.Buyers.TryGetValue(id,out var b)||!b.Wants.Contains(k))return Refuse("Kein passender Vertragspartner für diese Ware.");  // ↳ Nur Betriebe mit tatsächlichem Bedarf sind wählbar.

        int maximum=DealMaximum(b),units=quantity??maximum;  // ↳ Ohne Auswahl gilt wie bei bisherigen Höfen der volle Bedarf je Abend.
        if(units<1||units>maximum)return Refuse($"Wähle 1 bis {maximum} Stück je Abholung.");  // ↳ Prüft zuerst die verbindliche Menge.
        if(!schedule.FitsPartial(units,allowPartial))return Refuse("Die Teilmenge muss kleiner als die volle Abholung sein. Für ein Stück genügt „Teilmenge zulassen“.");  // ↳ Kein verdeckter Wechsel der Abholregel.
        int first=F.Day+schedule.Lead,last=first+schedule.Span;  // ↳ Der Vorlauf verschiebt alle Abende gemeinsam, der Preis gilt ab dem heutigen Abschluss.
        int relations=F.World.Relations.GetValueOrDefault(id);  // ↳ Für Preis und Nachweis zählt dieselbe Beziehung zum Betrieb.
        decimal price=ValleyDirector.RewardFor(Game.Price(k,grade),units,b,relations);  // ↳ Der heutige Stückpreis der Mindestgüte gilt auch für bessere Ware.
        var rate=new DealRate(id,k,grade,F.Day,Game.MarketBasis(k),relations,price/units){  // ↳ Die Vorschau zeigt den Marktansatz vor Güte und Aufschlag.
            BoundUntil=schedule.BoundUntil(F.Day),  // ↳ Hält bei erweiterten Abständen den letzten garantierten Festpreistag fest.
            Quantity=units==maximum?null:units,Cycle=schedule==DealCycle.Standard?null:schedule,AllowPartial=allowPartial,  // ↳ Belegt die gewählte Menge und Terminfolge nur für abweichende Vereinbarungen.
            Market=F.Options.Market,Gap=F.Options.Market?Scarcity(k):0};  // ↳ Mit aktiver Marktregel gehört die heutige Knappheit zum Beleg.
        decimal penalty=schedule.ShortfallFee(price),bonus=schedule.CompletionBonus(price);  // ↳ Die Strafe bezieht sich auf eine Lieferung, der Bonus auf die gesamte Zusage.
        var all=DealSources(k).Where(l=>l.From<=last).ToArray();  // ↳ Andere Abnehmer dürfen ihre günstigeren Güten zuerst einsetzen.
        var sources=all.Where(l=>l.Grade>=grade).ToArray();  // ↳ Für die Angebotsmenge selbst gilt nur die gewählte Güte.
        int need=units*schedule.Count,stock=sources.Where(l=>!l.Harvest).Sum(l=>l.Units),growing=sources.Where(l=>l.Harvest).Sum(l=>l.Units);  // ↳ Erhält die Gesamtmengen für den Angebotsvergleich.
        var related=Contracts.Where(d=>d.K==k).ToArray();  // ↳ Nur dieselbe Ware konkurriert mit dem Angebot.
        var weeks=DealSchedule(first,units,grade,all,schedule,allowPartial:allowPartial,others:related);  // ↳ Bereits verplante Stücke fehlen bei jeder weiteren Abholung.
        int collision=Contracts.SelectMany(PickupDays).Intersect(weeks.Select(w=>w.Day)).Order().FirstOrDefault();  // ↳ Am Haus gibt es nur einen belegbaren Übergabetermin pro Abend.
        string outlook=weeks.All(w=>w.Balance>=0)?"Realistisch":weeks[0].Balance<0||weeks.Max(w=>w.Stock+w.Growing)<need/2?"Unrealistisch":"Knapp";  // ↳ Nur eine lückenlose Folge ist realistisch, ohne erste Lieferung oder halbe Menge bleibt das Angebot unrealistisch.
        string block=S.Deal!=null&&buyer==null?"Wähle für einen weiteren Vertrag einen Abnehmer.":collision>0?$"Hofabholung an Tag {collision} belegt. Ändere Beginn oder Abstand.":FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Die Tagesbuchung und der Warenbeleg müssen eindeutig bleiben.
            price<=0||!Euro.Valid(price*schedule.Count+bonus)?"Buchungsgrenze erreicht.":"";  // ↳ Der vollständige Vertragswert einschließlich Bonus muss buchbar sein.
        if(block=="")block=FirmRefusal(id);  // ↳ Nach viel Ärger schließt der Betrieb vorerst keinen neuen Vertrag, Grund und Tag stehen auf der Karte (BP-083.05).
        int displaced=0,loss=0;  // ↳ Eine frühe neue Zusage kann eine spätere bisher gedeckte Lieferung gefährden.
        if(block==""&&related.Length>0){  // ↳ Nur unverbindliche Entwürfe derselben Ware konkurrieren um diese Chargen.
            var proposal=new SupplyDeal{Buyer=id,K=k,Grade=grade,Units=units,Next=first,Cycle=schedule,AllowPartial=allowPartial};  // ↳ Dieser Vergleich erzeugt weder einen Preisbeleg noch einen Auftrag.
            var supply=DealSources(k).ToArray();  // ↳ Auch spätere Ernten als Ersatz bis zum letzten alten Termin prüfen.
            foreach(var old in related){  // ↳ Vergleicht alle bisherigen Abnehmer getrennt nach deren eigener Güte.
                var prior=RemainingDealWeeks(old);  // ↳ Ohne die neue Zusage.
                var after=DealSchedule(old.Next,old.Units,old.Grade,supply,old.OpenSchedule,old.Done+old.Missed,old.AllowPartial,related.Where(x=>x!=old).Append(proposal));  // ↳ Mit der früheren Abholung.
                for(int i=0;i<after.Length;i++){  // ↳ Den ersten zusätzlich gefährdeten Abend über alle Verträge merken.
                    int gap=after[i].Evening.Missing-prior[i].Evening.Missing;  // ↳ Bereits vorher fehlende Ware nicht nochmals melden.
                    if(gap>0&&(displaced==0||after[i].Day<displaced)){displaced=after[i].Day;loss=gap;}  // ↳ Spätere Überschüsse heilen die erste Lücke nicht.
                }  // ↳ Ende der Abendfolge.
            }  // ↳ Ende des Vergleichs mit früheren Zusagen.
        }  // ↳ Ende der Konkurrenzprüfung.
        return new(id,k,units,grade,price,penalty,bonus,first,need,stock,growing,outlook,block){  // ↳ Liefert den Betrag für eine vollständige Abholung.
            Existing=Contracts.Count(),DisplacedDay=displaced,DisplacedUnits=loss,  // ↳ Bindet die Folgen für bisherige Abnehmer an den gelesenen Entwurf.
            Weeks=weeks,Schedule=schedule,AllowPartial=allowPartial,Rate=rate,Crossed=DealCrossed(k,grade,last)};  // ↳ Nur die zusätzliche Auskunft zeigt die bedingte Menge.
    }  // ↳ Ende von DealQuote

    public Result SignDeal(DealTerms terms,bool acceptRisk=false){  // ↳ Definiert SignDeal mit Rückgabetyp Result
        if(!DealIntact)return No("Liefervertrag hat sich geändert. Bitte den letzten gültigen Hof laden.");  // ↳ Auch ein gelöschter laufender Vertrag sperrt den nächsten Abschluss.
        if(terms==null||!terms.Ok)return No("Vertrag prüfen.");  // ↳ Meldet die Ablehnung „Vertrag prüfen.“, falls terms==null
        var now=DealQuote(terms.K,terms.Schedule,terms.AllowPartial,terms.Grade,terms.Units,terms.Buyer);  // ↳ Auch der gewählte Abnehmer muss weiterhin genau diese Konditionen anbieten.
        if(!now.Ok)return No(now.Block);  // ↳ Ruft No mit now.Block auf, falls !now.Ok
        if(now.Existing!=terms.Existing||now.DisplacedDay!=terms.DisplacedDay||now.DisplacedUnits!=terms.DisplacedUnits)return No("Die anderen Zusagen haben sich geändert. Prüfe die Termine erneut.");  // ↳ Nach einem neuen Vertrag oder einer Lageränderung erneut vergleichen.
        if(now.DisplacedDay>0&&!acceptRisk)return No($"An Tag {now.DisplacedDay} {Measures.Verb(now.DisplacedUnits,"fehlt","fehlen")} dann zusätzlich {now.DisplacedUnits} Stück. Risiko ausdrücklich bestätigen.");  // ↳ Die Bestätigung gilt nur für den eben geprüften Nachteil, ein Stück mit „fehlt“.
        if(now.Rate!=terms.Rate||(now.Buyer,now.Units,now.Grade,now.Price,now.Penalty,now.Bonus,now.First)!=(terms.Buyer,terms.Units,terms.Grade,terms.Price,terms.Penalty,terms.Bonus,terms.First))  // ↳ Gleicht den Beleg und alle Geldbeträge vor der Unterschrift erneut ab.
            return No("Die Bedingungen haben sich geändert. Vertrag erneut prüfen.");  // ↳ Ruft No auf
        if(terms.Need!=now.Need||terms.Weeks==null||!now.Weeks.SequenceEqual(terms.Weeks))  // ↳ Auch bei gleichem Preis kann sich die Deckung eines einzelnen Termins ändern.
            return No("Der Lieferplan hat sich geändert. Prüfe die Termine erneut.");  // ↳ Vor einer Zusage den neuen Lager- und Erntestand zeigen.
        SupplyDeal signed=new(){Buyer=now.Buyer,K=now.K,Units=now.Units,Grade=now.Grade,Signed=F.Day,Next=now.First,  // ↳ Erhält alle bisherigen Verpflichtungen.
            Price=now.Price,Penalty=now.Penalty,Bonus=now.Bonus,Cycle=now.Rate!.Cycle,AllowPartial=now.AllowPartial,  // ↳ Fixiert die erneut geprüften Bedingungen.
            Rate=now.Rate};  // ↳ Der frisch berechnete Nachweis gilt unabhängig von künftigen Marktpreisen.
        ArrangeContracts(Contracts.Append(signed));  // ↳ Die erste tatsächliche Abholung steht unabhängig vom Zeitpunkt der Unterschrift vorn.
        string name=Content.Buyers[now.Buyer].Name;  // ↳ Initialisiert name mit Content.Buyers[now.Buyer].Name
        ValleyDirector.Note(F.World,$"Tag {F.Day}: Liefervertrag mit {name} über {now.Schedule.Count} × {now.Units} {Content.Goods[now.K].Name}.");  // ↳ Nennt Zahl der Abholungen und Menge je Lieferung.
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Liefervertrag mit {name}   ·   {(now.Schedule.Count==1?"Abholung":"erste Lieferung")} an Tag {now.First}");  // ↳ Bei einem Einzeltermin gibt es keine Folgelieferung.
    }  // ↳ Ende von SignDeal

    internal DealSpot PickupMarket(SupplyDeal d){  // ↳ Vorschau und Abrechnung lesen dieselbe Güte, Nachfrage und Ware zur jeweiligen Zeit.
        var quote=F.Market[d.K];bool market=F.Options.Market;decimal basis=Game.MarketBasis(d.K);  // ↳ Bei abgeschaltetem Markt bleibt der Grundpreis.
        decimal unit=ValleyDirector.RewardFor(Game.GradedPrice(basis,d.Grade),1,Content.Buyers[d.Buyer],d.Rate!.Relations);  // ↳ Die vereinbarte Beziehung ändert sich während der Laufzeit nicht.
        return new(basis,market,market?Scarcity(d.K):0,unit,market?quote.Supply:0,market?Decimals.From(quote.Interest):1m);  // ↳ Die Preisgrundlage wird vor Entnahme der Charge gelesen.
    }  // ↳ Ende des unverbindlichen Preisabrufs.
    public decimal PickupPrice(SupplyDeal d)=>d.Schedule.Spot?PickupMarket(d).Unit*d.Units:d.Price;  // ↳ Der heutige Vergleichswert für eine volle Abholung.
    public DealExit? QuoteDealExit(SupplyDeal contract){  // ↳ Die Kündigung beendet die Laufzeit nach dem nächsten ohnehin zugesagten Termin.
        if(contract==null||FarmClosed||!DealIntact||contract.Notice!=null||!Contracts.Contains(contract))return null;  // ↳ Eine alte Karte oder abgeschlossene Vereinbarung bietet keine Freigabe.
        int released=contract.Schedule.Count-contract.Done-contract.Missed-1;  // ↳ Der nächste Abend bleibt mit allen Zahlungsbedingungen verbindlich.
        if(released<1)return null;  // ↳ Am letzten Termin gibt es nichts mehr zu kündigen.
        return new(contract,new(F.Day,contract.Next,released),contract.Next+released*contract.Schedule.Every,  // ↳ Vergleicht den alten und den neuen letzten Abholtag.
            released*PickupPrice(contract),contract.Missed==0?contract.Bonus:0);  // ↳ Ein schon verwirkter Bonus geht bei der Kündigung nicht ein zweites Mal verloren.
    }  // ↳ Ende der unverbindlichen Vorschau.
    public Result CancelDeal(DealExit offer){  // ↳ Ausschließlich die geprüfte Kündigung des ausgewählten Vertrags übernehmen.
        if(offer==null||QuoteDealExit(offer.Contract)!=offer)return No("Die Vereinbarung hat sich geändert. Prüfe den letzten Abend erneut.");  // ↳ Veraltete, gefälschte und doppelte Bestätigungen bleiben folgenlos.
        var d=offer.Contract;d.Notice=offer.Notice;confirmedDeal=DealState();  // ↳ Keine Ware entnehmen, kein Geld buchen und keine anderen Abnehmer ändern.
        Memorize(FirmCircle,d.Buyer,"gekuendigt",d.K);  // ↳ Der Betrieb merkt sich die vorzeitige Kündigung, Preise und Strafen des Vertrags bleiben unverändert (BP-083.05).
        string message=$"{Content.Buyers[d.Buyer].Name} · Ende nach Tag {d.Next}. {offer.Notice.Released} weitere Abholungen entfallen. Kein Bonus.";  // ↳ Die letzte fällige Lieferung bleibt ausdrücklich sichtbar.
        ValleyDirector.Note(F.World,$"Tag {F.Day}: {message}");Revision++;  // ↳ Lager, Saatplan und Betriebsübersicht rechnen ab jetzt mit der kürzeren Frist.
        return Yes(message);  // ↳ Die Hofkasse bleibt bis zur letzten tatsächlichen Abholung unverändert.
    }  // ↳ Ende der bestätigten Kündigung.

    (List<int> Ids,DealSpot? Spot,decimal Amount,decimal Due,bool Fits) PickupAtDusk(SupplyDeal d,decimal cash){  // ↳ Die Nachtvorschau und die Abrechnung wählen dieselben Chargen ohne Vorabentnahme.
        List<int> ids=[];  // ↳ Initialisiert ids mit []
        for(int q=d.Grade;q<=2&&ids.Count<d.Units;q++){  // ↳ Weicht bei gebundener Mindestgüte auf freie bessere Ware aus.
            int take=Math.Min(d.Units-ids.Count,FreeForSale(d.K,q));  // ↳ Schützt Aufträge für Küche oder Imbiss auch beim laufenden Tageswechsel.
            if(take>0)ids.AddRange(Allocate(d.K,q,take));  // ↳ Ermittelt die freien Stücke in der bisherigen Reihenfolge der Haltbarkeit.
        }  // ↳ Ende der Auswahl für die vollständige Lieferung.
        bool full=ids.Count==d.Units;  // ↳ Nur eine vollständige Lieferung kann den Abschlussbonus auslösen.
        var spot=d.Schedule.Spot?PickupMarket(d):null;  // ↳ Die vorhandene Tagesnotierung vor der Übergabe gilt für alle Stücke einer Abholung.
        decimal amount=full?(spot?.Unit*d.Units??d.Price):ids.Count>=d.Schedule.Threshold(d.Units,d.AllowPartial)?(spot?.Unit??d.Rate!.Unit)*ids.Count:0;  // ↳ Nur bei Erreichen der Mindestmenge werden die verfügbaren Stücke bezahlt und entnommen.
        decimal due=amount+(full&&d.Done+1==d.Schedule.Count?d.Bonus:0);  // ↳ Ein Bonus ist nur bei lückenlos erfülltem Vertrag möglich.
        bool fits=amount>0&&Euro.Valid(cash+due)&&Euro.Valid(F.Record["gain"]+F.Log.Gain+due)&&Game.CanCreditSale(amount,ids.Count,cash);  // ↳ Erlös und Bonus müssen nach dem Kühlstrom zusammen in die Kasse passen.
        return (ids,spot,amount,due,fits);  // ↳ Die angebotene Stückzahl bleibt auch bei gesperrter Buchung für den Beleg erhalten.
    }  // ↳ Nur der Tagesabschluss bucht die Auswahl.
    internal void DealsAtDusk(){  // ↳ Definiert die Aktion DealsAtDusk
        if(!DealIntact||S.Deal is not {} d||d.Next!=F.Day)return;  // ↳ Beendet den Aufruf, falls S.Deal is not {} d||d.Next!=F.Day
        var w=F.World;  // ↳ Initialisiert w mit F.World
        string name=Content.Buyers[d.Buyer].Name,good=Content.Goods[d.K].Name;  // ↳ Legt name, good vom Typ string an
        var (ids,spot,amount,due,fits)=PickupAtDusk(d,F.Money);  // ↳ Der Kühlstrom ist hier bereits bezahlt.
        var items=ids.GroupBy(id=>id).Select(g=>(lot:S.Lots.First(l=>l.Id==g.Key),n:g.Count())).ToArray();  // ↳ Initialisiert items mit ein Array aus ids.GroupBy(id=>id).Select(g=>(lot:S.Lots…
        var parts=items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key,g.Sum(x=>x.n))).ToArray();  // ↳ Initialisiert parts mit ein Array aus items.GroupBy(x=>x.lot.Q).Select(g=>(g.Key…
        DealPickup pickup;  // ↳ Erst die echte Buchung ergibt den Beleg für diesen Termin.
        bool full=ids.Count==d.Units;  // ↳ Nur die komplette Übergabe erfüllt den Termin.
        DealBefore? before=d.AllowPartial?new(ids.Count,F.Money,F.Log.Sales.GetValueOrDefault(d.K),F.Log.Income.GetValueOrDefault("Lieferungen")):null;  // ↳ Getrennt von anderen Verkäufen und vor dem Erlös festhalten.
        decimal fee=full?0:MissedDealFee(d,F.Money);  // ↳ Die Strafe bleibt auf das vor der Übergabe verfügbare Geld begrenzt.
        if(amount>0&&(!fits||!Game.BookDelivery(d.K,parts,amount).Ok)){  // ↳ Die Buchungsstelle prüft vor jeder Entnahme Stückzahl und Umsatz.
            d.LimitedDays=(d.LimitedDays??ImmutableList<int>.Empty).Add(F.Day);  // ↳ Ein technisch gesperrter Verkauf ist kein zusätzlicher Fehltermin.
            d.Missed++;  // ↳ Auch eine blockierte Teilabholung verstreicht nur einmal.
            pickup=new(F.Day,0,0,0);  // ↳ Weder Ware noch Erlös oder Strafe bewegen.
            string note=$"{name} · Buchungsgrenze für {Euro.Show(due)} erreicht. Keine Abholung, keine Strafe.";  // ↳ Erklärt den neutralen Ausfall.
            ValleyDirector.Note(w,$"Tag {F.Day}: {note}");  // ↳ Die Ursache bleibt beim Dorf sichtbar.
            F.Log.Events.Add("Liefervertrag · "+note);  // ↳ Auch der Tagesabschluss nennt die Grenze.
        }else{  // ↳ Der Verkauf wurde bestätigt oder bei null abholbaren Stücken ausgelassen.
            int taken=amount>0?ids.Count:0;  // ↳ Ohne vereinbarte Teilabholung bleibt eine unvollständige Menge vollständig im Haus.
            if(taken>0){  // ↳ Nur abgeholte Ware erzeugt einen Warenbeleg.
                Receipt("Anfrage",Home.Id,Courier(new(){Buyer=d.Buyer}).Id,0,amount,items);  // ↳ Die Kostenstelle erhält genau die gebuchten Chargenanteile.
                Consume(ids);  // ↳ Dieselben Stücke einmal aus dem Hauslager ausbuchen.
            }  // ↳ Ende der Warenbewegung.
            pickup=new(F.Day,taken,amount,fee);  // ↳ Erlös und Ausfallstrafe bleiben getrennt prüfbar.
            if(full){  // ↳ Die normale vollständige Lieferung bleibt unverändert.
                d.Done++;  // ↳ Nur volle Mengen zählen für den Bonus.
                ValleyDirector.Note(w,$"Tag {F.Day}: {name} holt {d.Units} × {good} ab ({Euro.Show(amount)}).");  // ↳ Bestätigt die Abholung im Dorf.
                F.Log.Events.Add($"Liefervertrag · {name} holt {d.Units} × {good} ab   ·   +{Euro.Show(amount)}");  // ↳ Zeigt die tatsächliche Zahlung des Betriebs.
            }else{  // ↳ Auch eine bezahlte Teilmenge erfüllt die vereinbarte Menge nicht.
                if(fee>0)Pay("Vertragsstrafe",fee,d.K);  // ↳ Genau eine Strafe, ohne Zugriff auf den gerade gezahlten Erlös.
                d.Missed++;  // ↳ Die fehlenden Stücke werden nicht nachgefordert.
                string note=taken>0?$"{name} holt {taken} von {d.Units} × {good} für {Euro.Show(amount)} ab. Strafe {Euro.Show(fee)}.":  // ↳ Die Strafe gilt auch bei einer bezahlten Teilmenge.
                    ids.Count>0&&d.Schedule.PartialFrom is int min?$"{name} braucht mindestens {min} Stück. {ids.Count} {Measures.Verb(ids.Count,"bleibt","bleiben")} im Haus. Strafe {Euro.Show(fee)}.":  // ↳ Erklärt die ausgebliebene Teilabholung trotz vorhandener Ware, ein Stück mit „bleibt“.
                    $"Lieferung an {name} fehlt, Vertragsstrafe {Euro.Show(fee)}.";  // ↳ Ohne Übergabe bleibt die bisherige Meldung bestehen.
                ValleyDirector.Note(w,$"Tag {F.Day}: {note}");  // ↳ Im Dorf bleiben tatsächliche Abholmenge und Zahlung nachvollziehbar.
                F.Log.Events.Add(taken>0?"Liefervertrag · "+note:  // ↳ Auch im Tagesbericht keine Teilmenge als Vollerfolg ausweisen.
                    $"Liefervertrag · Es {Measures.Lack(d.Units-ids.Count,good)} für {name}   ·   Strafe −{Euro.Show(fee)}");  // ↳ Bei null Übergabe den tatsächlichen Fehlbestand nennen, ein Stück mit „fehlt“.
            }  // ↳ Ende der Unterscheidung nach Erfüllung.
        }  // ↳ Ende der Abrechnung für diesen Abend.
        if(spot!=null)F.Log.Events.Add($"Abholkurs · {good} · Markt {Euro.Show(spot.MarketUnit(d.Grade))} · {pickup.Units} × {Euro.Show(spot.Unit)} = {Euro.Show(pickup.Paid)}");  // ↳ Der letzte Tagesbericht bleibt auch nach Ende des Vertrags verständlich.
        if(spot!=null)pickup=pickup with{Spot=spot};  // ↳ Auch eine ausgefallene Abholung hat einen Tageskurs und getrennt davon null Erlös.
        pickup=pickup with{Before=before};  // ↳ Eine freiwillige Teilklausel bindet auch die leeren und technisch blockierten Abende an ihren Ausgangszustand.
        RememberPickup(d,pickup);  // ↳ Noch vor dem Fortschreiben des Vertrags den abgerechneten Termin am eigenen Hof merken.
        MemorizeDelivery(d,pickup);  // ↳ Der Betrieb merkt sich volle, zu kleine und ausgefallene Lieferungen, nicht aber die Buchungsgrenze (BP-083.05).
        if(d.Notice==null&&d.Done+d.Missed<d.Schedule.Count)d.Next+=d.Schedule.Every;  // ↳ Berechnet nur für noch laufende Verträge einen Folgetermin.
        if(d.Notice!=null||d.Done+d.Missed>=d.Schedule.Count){  // ↳ Schließt den Vertrag am letzten vereinbarten Abend ab.
            bool kept=d.Done==d.Schedule.Count;  // ↳ Der volle Bonus wurde bereits zusammen mit der letzten Gutschrift geprüft.
            if(kept)Memorize(FirmCircle,d.Buyer,"erfuellt",d.K);  // ↳ Ein ganz erfüllter Vertrag bleibt dem Betrieb lange gut in Erinnerung (BP-083.05).
            if(kept&&d.Bonus>0)Game.BookMoney("Vertragsbonus",d.Bonus,d.K);  // ↳ Ruft Game.BookMoney auf, falls kept&&d.Bonus>0
            ValleyDirector.Note(w,kept?$"Tag {F.Day}: Liefervertrag mit {name} erfüllt, Bonus {Euro.Show(d.Bonus)}.":  // ↳ Ruft ValleyDirector.Note auf
                d.Notice!=null?$"Tag {F.Day}: Vertrag mit {name} nach dem letzten vereinbarten Abend beendet. Kein Bonus.":  // ↳ Auch bei vollständiger letzter Lieferung kein Bonus für die entfallenen Termine.
                d.AllowPartial?$"Tag {F.Day}: Vertrag mit {name} beendet. {d.Done} voll, {d.Shortfalls} unvollständig, {d.Blocked} gesperrt. Kein Bonus.":  // ↳ Eine bezahlte Teilmenge ist keine ausgefallene Abholung.
                d.Blocked>0?$"Tag {F.Day}: Liefervertrag mit {name} beendet. Fehlmenge {d.Shortfalls}×, Buchungsgrenze {d.Blocked}×. Kein Bonus.":  // ↳ Die Buchungsgrenze nicht als fehlende Ware ausgeben.
                d.Schedule.Count==1?$"Tag {F.Day}: Einzelabholung durch {name} ausgefallen. Kein Bonus.":  // ↳ Bei einem einzigen Termin gibt es keine Folgeabholung.
                $"Tag {F.Day}: Liefervertrag mit {name} beendet, {d.Missed} von {d.Schedule.Count} Lieferungen {(d.Missed==1?"fehlte":"fehlten")}.");  // ↳ Schlussnotiz mit Verb in passender Zahl, „1 von 4 Lieferungen fehlte“ (BP-105.06).
            S.Deal=null;  // ↳ Nur der Vertrag dieses Abends ist beendet, spätere Zusagen rücken nach.
        }else if(d.Rate?.Market!=null)d.Pickups=(d.Pickups??ImmutableList<DealPickup>.Empty).Add(pickup);  // ↳ Bis zu drei abgeschlossene Termine vor Vertragsende, keine nachträglichen Belege für Altverträge.
        ArrangeContracts(Contracts);  // ↳ Auch die nächste Abholung eines weiterlaufenden Vertrags kann hinter einem anderen Termin liegen.
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von DealsAtDusk

    bool HousePickupMatches(SupplyDeal d,DealPickup slip){  // ↳ Ein erhaltener Warenbeleg kann einem leeren oder abweichenden Vertragsbeleg widersprechen.
        if(S.Flow is not {} flow)return true;  // ↳ Ältere Höfe ohne Warenbuch bleiben lesbar.
        int home=Home.Id;  // ↳ Die gewöhnliche Kaufanfrage wird dagegen am Markt erfüllt.
        DeliveryEntry? receipt=null;  // ↳ Der Abholabend muss eindeutig belegt sein.
        foreach(var entry in flow.Receipts){  // ↳ Das Warenbuch behält höchstens 64 Einträge.
            if(entry.Day!=slip.Day||entry.Place!=home||entry.Purpose!="Anfrage")continue;  // ↳ Nur der Hausvertrag wird an diesem Ort als Anfrage gebucht.
            if(receipt!=null)return false;  // ↳ Der einzige laufende Vertrag erlaubt am selben Abend keine zweite Abholung.
            receipt=entry;  // ↳ Erst nach der Zuordnung die belegten Eigenschaften prüfen.
        }  // ↳ Ende der Belegsuche.
        if(receipt==null)return true;  // ↳ Ältere oder bereits aus dem Warenbuch verdrängte Einzelbelege bleiben entbehrlich.
        if(receipt.Staff!=0||receipt.Buyer!=Courier(new(){Buyer=d.Buyer}).Id||  // ↳ Die Abholung ist keine Fahrt der Aushilfe und gehört zum vereinbarten Betrieb.
            receipt.Goods.Any(g=>g.K!=d.K||g.Q<d.Grade))return false;  // ↳ Jede abgeholte Charge muss die vereinbarte Ware und Mindestgüte erfüllen.
        int units=receipt.Goods.Sum(g=>g.N);  // ↳ Zählt die tatsächlich übernommenen Stücke über alle zulässigen Güten.
        return slip.Units==units&&slip.Paid==receipt.Value&&receipt.Value==(slip.Spot?.Unit??d.Rate!.Unit)*units;  // ↳ Zum eindeutigen Warenbeleg müssen Menge, Zahlung und gebundener Stückpreis stimmen.
    }  // ↳ Ende des ergänzenden Abgleichs mit dem Warenbuch.

    static bool ValidSpot(SupplyDeal d,DealSpot? spot,int season){  // ↳ Die historische Grundlage je Abend gegen Saison, Nachfrage und Einheitspreis rechnen.
        if(spot==null)return !d.Schedule.Spot;  // ↳ Ein Festpreis braucht keinen zweiten Kurs und darf auch keinen enthalten.
        if(!d.Schedule.Spot||d.Rate==null||spot.Supply<0||spot.Gap<0||spot.Gap>DryLedger.MaxShortage*3/2||spot.Demand is <0 or >2)return false;  // ↳ Nur plausible Eingangsgrößen vor jeder Multiplikation zulassen.
        if(!spot.Market&&(spot.Supply!=0||spot.Gap!=0||spot.Demand!=1))return false;  // ↳ Die feste Grundpreisliste darf keine Angebotsabschläge enthalten.
        var good=Content.Goods[d.K];decimal factor=good.Season.Contains(season)?1.12m:1m;  // ↳ Ausschließlich die Jahreszeit des Belegs zählt.
        decimal basis=spot.Market?good.Base*(spot.Demand*factor)*Game.SupplyFactor(spot.Supply,spot.Gap):good.Base;  // ↳ Der Tageskurs wird ohne vorzeitiges Runden erneut bestimmt.
        return spot.Basis==basis&&spot.Unit==ValleyDirector.RewardFor(Game.GradedPrice(basis,d.Grade),1,Content.Buyers[d.Buyer],d.Rate.Relations);  // ↳ Erst die Güte runden, anschließend den unveränderten Käuferaufschlag.
    }  // ↳ Ende der Kursprüfung.
    bool ValidPickups(SupplyDeal d){  // ↳ Prüft die fälligen Termine gegen Tagesbücher und noch vorhandene Hausbelege.
        var farm=F;  // ↳ Verwendet den Hof der bereits geprüften Warenbelege.
        int closed=d.Done+d.Missed,fulfilled=0;  // ↳ Die Zahl bestätigter Lieferungen unabhängig vom Vertragszähler ermitteln.
        if(d.LimitedDays is {Count:0}||d.Blocked>d.Missed)return false;  // ↳ Jeder gesperrte Termin zählt genau einmal unter den nicht belieferten Terminen.
        int blocked=0;  // ↳ Die gesperrten Abende in ihrer zeitlichen Reihenfolge einzeln abgleichen.
        bool needsSlips=d.Rate?.Market!=null&&closed>0;  // ↳ Vor der ersten Abholung und bei Altverträgen bleibt die Liste aus.
        if(needsSlips?d.Pickups?.Count!=closed:d.Pickups!=null)return false;  // ↳ Für jeden abgelaufenen neuen Termin genau einen Beleg verlangen.
        for(int i=0;i<closed;i++){  // ↳ Die Reihenfolge ist fest und beginnt nach dem Vorlauf.
            int due=d.Signed+d.Schedule.Lead+i*d.Schedule.Every,age=farm.Day-due;  // ↳ Abholbelege und Buchungsgrenzen am tatsächlich vereinbarten Abend prüfen.
            if(age<1||age>farm.Reports.Count)return false;  // ↳ Heute oder später fällige Termine können noch nicht abgerechnet sein.
            var log=farm.Reports[^age].Log;  // ↳ Die Speicherprüfung sichert bereits die lückenlose Reihenfolge der Tagesbücher.
            decimal fee=log.Expense.GetValueOrDefault("Vertragsstrafe");  // ↳ Nur dieser eine Vertrag kann an diesem Abend eine Strafe auslösen.
            if(fee>d.Penalty)return false;  // ↳ Bei knapper Kasse kann die tatsächliche Strafe kleiner oder null sein.
            bool limited=blocked<d.Blocked&&d.LimitedDays![blocked]==due;  // ↳ Nur bereits abgerechnete Vertragstage können an der Grenze gescheitert sein.
            if(limited){if(fee!=0)return false;blocked++;}  // ↳ Eine Vertragsstrafe widerspricht dem ausgewiesenen Buchungshindernis.
            var spot=d.Pickups?[i].Spot;  // ↳ Alte Vereinbarungen ohne Einzelbelege verwenden ausschließlich ihren Festpreis.
            if(!ValidSpot(d,spot,farm.Reports[^age].Season))return false;  // ↳ Eine neue Vertragsform darf keine Preise aus fehlenden Belegen erfinden.
            decimal price=spot?.Unit*d.Units??d.Price;  // ↳ Jetzt erst die getrennten Erlösbelege mit dem fälligen Betrag vergleichen.
            bool possible=!limited&&fee==0&&log.Income.GetValueOrDefault("Lieferungen")>=price&&log.Sales.GetValueOrDefault(d.K)>=d.Units;  // ↳ Eine Anfrage oder ein zusätzlicher Verkauf darf die Tagessummen erhöhen.
            if(d.Pickups==null){if(possible)fulfilled++;continue;}  // ↳ Alte Tagesbücher liefern nur eine Obergrenze für Erfolge.
            var slip=d.Pickups[i];  // ↳ Beim neuen Vertrag zählt die belegte Abholung und nicht die Summe fremder Verkäufe.
            if(slip.Day!=due||slip.Fee!=fee||!HousePickupMatches(d,slip))return false;  // ↳ Nur Verträge mit Abholbelegen benötigen diesen Abgleich.
            if(d.AllowPartial){  // ↳ Für freiwillige Teilmengen muss auch der Tagesumsatz vor und nach der Übergabe stimmen.
                if(slip.Before is not {} prior||prior.Offered<0||prior.Offered>d.Units||prior.Sold<0||!Euro.Valid(prior.Income)||!Euro.Valid(prior.Cash))return false;  // ↳ Ein gültiger Ausgangszustand ist für jeden abgeschlossenen Termin erforderlich.
                int eligible=prior.Offered>=d.Schedule.Threshold(d.Units,true)?prior.Offered:0;  // ↳ Unterhalb der Mindestmenge ist eine technische Buchungsgrenze ausgeschlossen.
                int taken=limited?0:eligible;  // ↳ Die vorgehaltene Menge bleibt im Beleg auch bei unterbliebener Abholung erhalten.
                if(limited&&eligible==0||slip.Units!=taken||slip.Paid!=(spot?.Unit??d.Rate!.Unit)*taken||  // ↳ Ablehnung auch bei einer erfundenen Zahlung unterhalb der Mindestmenge.
                    fee!=(limited||taken==d.Units?0:Math.Min(d.Penalty,prior.Cash))||  // ↳ Nur eine unvollständige Menge kostet die vereinbarte Strafe.
                    log.Income.GetValueOrDefault("Lieferungen")!=prior.Income+slip.Paid||  // ↳ Frühere Lieferungen am selben Tag dürfen keinen falschen Beleg decken.
                    log.Sales.GetValueOrDefault(d.K)!=(long)prior.Sold+taken)return false;  // ↳ Die tatsächlichen Stücke müssen im Tagesbuch fehlen oder genau einmal hinzukommen.
                if(taken==d.Units)fulfilled++;  // ↳ Nur vollständig bezahlte Termine zählen für die Erfüllung.
                continue;  // ↳ Keine zweite Zählung in der Prüfung für Altverträge.
            }  // ↳ Ende des Teilmengenabgleichs.
            if(slip.Before!=null)return false;  // ↳ Ein nachträglicher Wechsel zurück zur vollen Menge darf die Zusatzbelege nicht umgehen.
            if(slip.Units==0&&slip.Paid==0)continue;  // ↳ Ohne Übergabe und Auszahlung bleibt es ein Ausfall.
            if(!possible||slip.Units!=d.Units||slip.Paid!=price)return false;  // ↳ Weder Teilmengen noch abweichende Gutschriften erfüllen einen Termin.
            fulfilled++;  // ↳ Erst jetzt trägt der Beleg zum Bonus bei.
        }  // ↳ Ende der abgeschlossenen Termine.
        return blocked==d.Blocked&&(needsSlips?d.Done==fulfilled:d.Done<=fulfilled);  // ↳ Falsche oder doppelte Sperrtage sowie unbelegte Erfolge ablehnen.
    }  // ↳ Ende der Abholprüfung.

    internal bool ValidDeal(){  // ↳ Nutzt für Haus und Abnehmer dieselbe Zuordnung wie die echte Abholung.
        if(S.FurtherDeals!=null&&(S.Deal==null||S.FurtherDeals.Count is <1 or >DealHorizon||S.FurtherDeals.Any(d=>d==null)))return false;  // ↳ Heute und höchstens 112 weitere Abende können im belegbaren Zeitraum offen sein.
        int last=0;HashSet<int> days=[];  // ↳ Prüft bereits verstrichene und ausstehende Abende aller noch aktiven Zusagen.
        foreach(var d in Contracts){  // ↳ Jeder geladene Vertrag muss für sich gültig und zeitlich eindeutig sein.
            if(d.Next<=last||!ValidAgreement(d))return false;  // ↳ Eine vertauschte Reihenfolge könnte die tatsächliche Mitternachtsabrechnung verhindern.
            last=d.Next;  // ↳ Prüft die Reihenfolge nach der jeweils nächsten Fälligkeit.
            for(int i=0;i<d.OpenSchedule.Count;i++)if(!days.Add(d.Signed+d.Schedule.Lead+i*d.Schedule.Every))return false;  // ↳ Derselbe Übergabeabend darf keinen zweiten Vertrag belegen.
        }  // ↳ Ende der Einzelprüfungen.
        return true;  // ↳ Auch alte Höfe ohne zweite Zusage bleiben unverändert.
    }  // ↳ Ende der gemeinsamen Vertragsprüfung.
    bool ValidAgreement(SupplyDeal d){  // ↳ Prüft den unveränderten Einzelbeleg unabhängig vom Listenplatz.
        var s=S;int day=F.Day;  // ↳ Vertragsdaten und aktueller Tag stammen aus demselben Spielstand.
        if(!Content.Buyers.TryGetValue(d.Buyer,out var b)||!b.Wants.Contains(d.K)||!Content.Goods.ContainsKey(d.K))return false;  // ↳ Liefert false, falls !Content.Buyers.TryGetValue(d.Buyer,out…
        var schedule=d.Schedule;  // ↳ Bei fehlender Terminangabe bleiben frühere Verträge auf vier Wochen festgelegt.
        if(d.AllowPartial!=(d.Rate?.AllowPartial??false)||d.AllowPartial&&d.Rate?.Market==null)return false;  // ↳ Ohne den vollständigen Beleg gilt stets die Altregel.
        if(!schedule.Valid||d.Cycle!=d.Rate?.Cycle||d.Cycle!=null&&(d.Rate?.Market==null||schedule==DealCycle.Standard))return false;  // ↳ Nur eine übereinstimmend belegte Sonderfolge darf vom Standard abweichen.
        if(d.Signed<1||d.Signed>day||d.Signed>int.MaxValue-schedule.Lead-schedule.Span||d.Done<0||d.Done>=schedule.Count||d.Missed<0||d.Missed>=schedule.Count||!Euro.Valid(d.Price))return false;  // ↳ Vor jeder Addition den gesamten Zeitraum ab der Unterschrift absichern.
        if(d.Rate?.BoundUntil!=schedule.BoundUntil(d.Signed))return false;  // ↳ Keine nachträgliche Umdeutung eines alten Vertrags in eine längere Bindung.
        if(d.Grade is <0 or >2||d.Grade!=1&&d.Rate?.Market==null)return false;  // ↳ Abweichende Güten brauchen einen vollständigen Marktbeleg, Altverträge gelten ab A.
        int maximum=DealMaximum(b);  // ↳ Bei alten Belegen bleibt nur die bisher vereinbarte Höchstmenge zulässig.
        if(d.Rate?.Quantity is int n&&(d.Rate.Market==null||n<1||n>=maximum))return false;  // ↳ Kleinere Mengen brauchen den vollständigen Preisbeleg und dürfen nie ein zweites Standardformat bilden.
        if(d.Units!=(d.Rate?.Quantity??maximum)||!schedule.FitsPartial(d.Units,d.AllowPartial))return false;  // ↳ Auch nach dem Laden muss die Teilmenge zur unterschriebenen Vollmenge passen.
        if(d.Rate is {} rate){  // ↳ Prüft neue Zusagen am Beleg. Für ältere Verträge den damaligen Kurs nicht rückwirkend schätzen.
            int age=day-d.Signed;  // ↳ Auch bei spätem Beginn zählt für die Marktgrundlage der Tag der Unterschrift.
            if(age>schedule.Lead+schedule.Span||age>s.Farm.Reports.Count||  // ↳ Bis zum letzten Termin werden höchstens 28 Tagesberichte benötigt.
                (rate.Buyer,rate.K,rate.Grade,rate.Signed)!=(d.Buyer,d.K,d.Grade,d.Signed)||  // ↳ Vertrag und Beleg müssen dieselbe Mindestgüte und denselben Abschluss ausweisen.
                rate.Relations<0||rate.Relations>s.Farm.World.Relations.GetValueOrDefault(d.Buyer)||  // ↳ Nachträgliche Aufträge erhöhen den damaligen Aufschlag nicht.
                rate.Basis is <=0 or >500||!PossibleOpening(s.Farm,d.K,age,rate.Basis,rate.Market,rate.Gap)||  // ↳ Nutzt die gemeinsame Marktprüfung für den Tag der Zusage.
                rate.Unit!=ValleyDirector.RewardFor(rate.MarketUnit,1,b,rate.Relations)||  // ↳ Ermittelt den gebundenen Stückpreis aus dem ursprünglichen Ansatz.
                d.Price!=rate.Unit*d.Units)return false;  // ↳ Erkennt gemeinsam veränderte Preise, Strafen und Boni vor dem Laden.
        }  // ↳ Ende der Belegprüfung.
        if(d.Notice is {} notice){  // ↳ Der feste Preisbeleg behält die ursprüngliche Laufzeit und die unveränderten früheren Zahlungen.
            int settled=d.Done+d.Missed;  // ↳ Vorherige Lieferungen und Fehltermine bleiben abgeschlossen.
            if(notice.Requested<d.Signed||notice.Requested>day||notice.LastDay!=d.Next||notice.Released<1||notice.Released!=schedule.Count-settled-1||  // ↳ Die Kündigung kann nur genau einen kommenden Abend stehen lassen.
                settled>0&&notice.Requested<=d.Next-schedule.Every)return false;  // ↳ Kein nachträglich erfundener Antrag vor einer schon erledigten Abholung.
        }  // ↳ Ende der Prüfung des Änderungsbelegs.
        return d.Done+d.Missed<schedule.Count&&  // ↳ Ein gespeicherter Vertrag braucht mindestens einen offenen Termin.
            d.Next==d.Signed+schedule.Lead+(d.Done+d.Missed)*schedule.Every&&d.Next>=day&&ValidPickups(d)&&  // ↳ Der Vorlauf gilt einmal, nur abgerechnete Abende verschieben den nächsten Termin.
            d.Price>0&&Euro.Valid(d.Price*schedule.Count)&&d.Penalty==schedule.ShortfallFee(d.Price)&&  // ↳ Prüft Gesamtpreis und Strafe je ausgefallener Abholung.
            d.Bonus==schedule.CompletionBonus(d.Price)&&(d.Cycle==null||Euro.Valid(d.Price*schedule.Count+d.Bonus));  // ↳ Sonderfolgen müssen wie im Angebot einschließlich Bonus buchbar sein.
    }  // ↳ Ende von ValidDeal
}  // ↳ Ende von Valley
