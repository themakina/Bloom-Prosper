using System.Text.Json.Serialization;  // ↳ Steuert, welche Felder im Spielstand erscheinen.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und die Buchungsstelle des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Steuern auf den Hofgewinn (BP-071.10). Eine freiwillige Spielregel nach deutschem Vorbild, bewusst vereinfacht.
// Einkommensteuer: Gewinn wie in der Einnahmen-Überschuss-Rechnung (Einnahmen minus Ausgaben, Anschaffungen nur über
// die Abschreibung), Freibetrag für Land- und Forstwirte, Verlustvortrag und Tarif nach § 32a EStG. Ein Spieltag zählt
// wie ein Kalendertag: Der Gewinn der steuerpflichtigen Tage wird auf 365 Tage hochgerechnet, der Jahrestarif
// angewandt und davon der Anteil dieser Tage verlangt. Vorauszahlungen am ersten Abend jeder Jahreszeit, Erklärung
// bis Ende Frühling des Folgejahres, sonst Schätzung mit Verspätungszuschlag. Was am Fälligkeitsabend nicht gedeckt
// ist, bleibt offen und kostet je angefangenen Monat Säumniszuschlag. Umsatzsteuer nach Durchschnittssatz (§ 24 UStG)
// gleicht sich mit der Vorsteuerpauschale aus und kostet nichts. Geld bewegt sich nur über Pay und die gemeinsame
// Buchungsstelle. Ohne Regel bleibt alles wie bisher.

// Tarif eines Steuerjahres nach § 32a Abs. 1 EStG: Grundfreibetrag, Zonengrenzen und Koeffizienten der fünf Zonen,
// dazu Freibetrag für Land- und Forstwirte (§ 13 Abs. 3 EStG) und Durchschnittssatz der Umsatzsteuer. Standard ist der
// Tarif 2026. Ein Modul mit Markt- oder Internetdaten kann über ProposeTaxTariff einen geprüften Tarif setzen.
public sealed record TaxTariff(int Law,decimal Basic,decimal Edge2,decimal Edge3,decimal Edge4,decimal A2,decimal B2,  // ↳ Gesetzesjahr, Grundfreibetrag, Zonengrenzen und Zone 2.
    decimal A3,decimal B3,decimal C3,decimal R4,decimal D4,decimal R5,decimal D5,  // ↳ Koeffizienten der Zonen 3 bis 5.
    decimal Allowance,decimal AllowanceLimit,decimal FlatVat)  // ↳ Freibetrag, seine Einkommensgrenze und Durchschnittssatz.
{  // ↳ Beginn von TaxTariff
    // Werte ab 2026, geprüft am 20.12.2026: Grundfreibetrag 12.348 €, 42 % ab 69.879 €, 45 % ab 277.826 €.
    public static readonly TaxTariff Y2026=new(2026,12_348m,17_799m,69_878m,277_825m,914.51m,1_400m,  // ↳ Grundfreibetrag und Zone 2.
        173.10m,2_397m,1_034.87m,.42m,11_135.63m,.45m,19_470.38m,900m,30_700m,.078m);  // ↳ Zonen 3 bis 5, Freibetrag 900 € bis 30.700 €, Durchschnittssatz 7,8 %.
    // Jahressteuer in vollen Euro für ein zu versteuerndes Einkommen, das zuvor auf volle Euro abgerundet wird.
    public decimal Tax(decimal income){  // ↳ Rechnet die Formel der passenden Zone.
        decimal x=decimal.Floor(Math.Max(0,income));  // ↳ Rundet das Einkommen auf volle Euro ab.
        decimal y=(x-Basic)/10_000m,z=(x-Edge2)/10_000m;  // ↳ Ein Zehntausendstel des Betrags über dem Beginn von Zone 2 und 3.
        decimal tax=x<=Basic?0:x<=Edge2?(A2*y+B2)*y:x<=Edge3?(A3*z+B3)*z+C3:x<=Edge4?R4*x-D4:R5*x-D5;  // ↳ Wählt die Zone nach dem Einkommen.
        return decimal.Floor(Math.Max(0,tax));  // ↳ Die Steuer wird auf volle Euro abgerundet.
    }  // ↳ Ende von Tax
    // Prüft einen Tarif von außen: aufsteigende Grenzen in vollen Euro, Sätze bis 60 %, Übergänge ohne Sprung über
    // 2 € und eine Steuer, die mit dem Einkommen nie fällt. Liefert den ersten Mangel oder null.
    public string? Check(){  // ↳ Wird vor jeder Übernahme und beim Laden gerufen.
        if(Law is <2000 or >2200)return "Das Tarifjahr liegt außerhalb von 2000 bis 2200.";  // ↳ Grenzt das Gesetzesjahr ein.
        decimal[] edges=[Basic,Edge2,Edge3,Edge4];  // ↳ Die vier Zonengrenzen.
        if(Basic<=0||Basic>=Edge2||Edge2>=Edge3||Edge3>=Edge4||Edge4>10_000_000m||edges.Any(e=>e!=decimal.Floor(e)))  // ↳ Grenzen steigen in vollen Euro.
            return "Die Zonengrenzen müssen in vollen Euro aufsteigen.";  // ↳ Nennt den Mangel.
        if(new[]{A2,B2,A3,B3,C3,D4,D5}.Any(c=>c<0)||R4 is <=0 or >.6m||R5<R4||R5>.6m)  // ↳ Keine negativen Koeffizienten, Spitzensatz nicht unter Zone 4.
            return "Koeffizienten oder Steuersätze liegen außerhalb der Grenzen.";  // ↳ Nennt den Mangel.
        if(Allowance is <0 or >10_000m||AllowanceLimit is <0 or >1_000_000m||FlatVat is <0 or >.25m)  // ↳ Freibetrag und Durchschnittssatz in sinnvollen Grenzen.
            return "Freibetrag oder Durchschnittssatz liegen außerhalb der Grenzen.";  // ↳ Nennt den Mangel.
        decimal y=(Edge2-Basic)/10_000m,z=(Edge3-Edge2)/10_000m;  // ↳ Lage der Zonenenden in der jeweiligen Formel.
        if(Math.Abs((A2*y+B2)*y-C3)>2||Math.Abs((A3*z+B3)*z+C3-(R4*Edge3-D4))>2||Math.Abs(R4*Edge4-D4-(R5*Edge4-D5))>2)  // ↳ Vergleicht die Formeln an jeder Grenze.
            return "Der Tarif springt an einer Zonengrenze.";  // ↳ Nennt den Mangel.
        decimal last=0;  // ↳ Steuer des vorigen Prüfpunkts.
        for(decimal x=0;x<=Edge4+100_000m;x+=500m){  // ↳ Prüft in Schritten von 500 € bis über die letzte Grenze.
            decimal tax=Tax(x);  // ↳ Steuer an diesem Punkt.
            if(tax<last||tax>x*.6m)return $"Der Tarif fällt oder verlangt mehr als 60 % bei {x:0} €.";  // ↳ Steuer fällt nie und bleibt unter 60 %.
            last=tax;  // ↳ Merkt den Wert für den nächsten Schritt.
        }  // ↳ Ende der Stichprobe
        return null;  // ↳ Ohne Mangel ist der Tarif gültig.
    }  // ↳ Ende von Check
}  // ↳ Ende von TaxTariff

// Art einer Forderung des Finanzamts: Vorauszahlung, Abschlusszahlung aus dem Bescheid, Verspätungs- und Säumniszuschlag.
public enum TaxClaim { Prepayment, Settlement, LateFee, Surcharge }  // ↳ Definiert die Aufzählung TaxClaim.
// Offene Forderung. Charged zählt die Monate, für die schon Säumniszuschlag erhoben wurde.
public sealed record TaxDue(int Year,TaxClaim Kind,decimal Amount,int Due)  // ↳ Steuerjahr, Art, Betrag und Fälligkeitstag.
{  // ↳ Beginn von TaxDue
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Charged {get;init;}  // ↳ Bereits belegte Säumnismonate.
}  // ↳ Ende von TaxDue

// Erklärung oder Bescheid eines Steuerjahres. Profit bis Tax in Euro des Spiels, Annual und Yearly in vollen Euro des
// hochgerechneten Kalenderjahres. Before und Loss sind der Verlustvortrag vor und nach dem Bescheid.
public sealed record TaxNotice(int Year,int Days,decimal Profit,bool Estimated,decimal Base,decimal Allowance,decimal Before,  // ↳ Jahr, Tage, Gewinn, Schätzung, Grundlage, Freibetrag, Vortrag vorher.
    decimal Carry,decimal Taxable,decimal Annual,decimal Yearly,decimal Tax,decimal Prepaid,decimal LateFee,decimal Loss)  // ↳ Verrechneter Vortrag bis Vortrag danach.
{  // ↳ Beginn von TaxNotice
    public decimal Balance=>Tax+LateFee-Prepaid;  // ↳ Über null Nachzahlung, unter null Erstattung.
    internal int Day {get;init;}  // ↳ Tag einer Vorschau. Gespeicherte Bescheide tragen 0.
    internal int Revision {get;init;}  // ↳ Stand des Hofs bei der Vorschau.
}  // ↳ Ende von TaxNotice

// Ein Steuerjahr, Tag für Tag aus Tagesbericht und Betriebsrechnung gezählt.
public sealed class TaxYear  // ↳ Definiert die Klasse TaxYear.
{  // ↳ Beginn von TaxYear
    public int Year,From,To,Days;  // ↳ Spieljahr, erster und letzter gezählter Tag, steuerpflichtige Tage.
    // Einnahmen, davon Verkäufe, Ausgaben ohne Anschaffungen, Abschreibung mit Anlagenabgängen und geleistete Vorauszahlungen.
    public decimal Revenue,Sales,Expenses,Depreciation,Prepaid;  // ↳ Summen des Jahres in Euro.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Closed;  // ↳ Das Jahr ist vorbei, die Erklärung ist möglich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Filed;  // ↳ Tag der Abgabe, 0 ohne Erklärung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Assessed;  // ↳ Tag des Bescheids, 0 solange offen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TaxNotice? Notice;  // ↳ Der Bescheid.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TaxTariff? Tariff;  // ↳ Abweichender Tarif, sonst gilt 2026.
    [JsonIgnore] public decimal Profit=>Revenue-Expenses-Depreciation;  // ↳ Gewinn wie in der Einnahmen-Überschuss-Rechnung.
}  // ↳ Ende von TaxYear

// Steuerbuch des Hofs. Fehlt ohne Regel im Spielstand.
public sealed class TaxBook  // ↳ Definiert die Klasse TaxBook.
{  // ↳ Beginn von TaxBook
    public const string Tax="Einkommensteuer",Charges="Steuerzuschläge",Refund="Steuererstattung";  // ↳ Konten im Tagesbuch.
    public const int Kept=6,Limit=48;  // ↳ Aufbewahrte Bescheide und höchstens offene Forderungen.
    // Schätzung mit 10 % Aufschlag, Säumniszuschlag 1 % je Monat, Verspätungszuschlag 0,25 % je Monat, mindestens 25 €
    // je Monat auf das Kalenderjahr gerechnet, Vorauszahlungen erst ab 400 € Jahressteuer (§ 37 Abs. 5 EStG).
    public const decimal Estimate=1.10m,Surcharge=.01m,LateRate=.0025m,LateFloor=25m,PrepayFloor=400m;  // ↳ Feste Sätze der Abgabenordnung.
    public int Since,Ended,Counted;  // ↳ Beginn und Ende der Steuerpflicht, letzter gezählter Tag.
    public decimal Loss,Prepay,Paid,Refunded;  // ↳ Verlustvortrag, Vorauszahlung je Jahreszeit, Summen gezahlt und erstattet.
    public List<TaxYear> Years=[];  // ↳ Laufendes, offene und die letzten beschiedenen Jahre.
    public List<TaxDue> Open=[];  // ↳ Offene Forderungen des Finanzamts.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TaxTariff? Tariff;  // ↳ Geltender Tarif, ohne Eintrag 2026.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TaxTariff? Next;  // ↳ Angekündigter Tarif.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int NextFrom;  // ↳ Spieljahr, ab dem der angekündigte Tarif gilt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Source;  // ↳ Herkunft des angekündigten Tarifs.
    [JsonIgnore] public bool Running=>Since>0&&Ended==0;  // ↳ Die Steuerpflicht läuft.

    // Prüft das Steuerbuch beim Laden. Zahlungen und Erstattungen stimmen mit dem Tagesbuch überein, jeder Bescheid
    // folgt aus seinem Steuerjahr, und keine Forderung ist ungültig.
    public static bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool.
        var f=s.Farm;  // ↳ Hof und Tagesberichte.
        decimal paid=0,refunded=0;  // ↳ Summen aus den gespeicherten Tagesbüchern.
        for(int i=f.Reports.Count;i>=0;i--){  // ↳ Heutiges Tagesbuch und alle aufbewahrten Tage.
            var log=i==f.Reports.Count?f.Log:f.Reports[i].Log;  // ↳ Das jeweilige Tagesbuch.
            paid+=log.Expense.GetValueOrDefault(Tax)+log.Expense.GetValueOrDefault(Charges);  // ↳ Steuern und Zuschläge.
            refunded+=log.Income.GetValueOrDefault(Refund);  // ↳ Erstattungen.
        }  // ↳ Ende der Tagesbücher
        if(s.Taxes is not {} b)return paid==0&&refunded==0;  // ↳ Ohne Steuerbuch keine Steuerbuchung.
        if(b.Since<1||b.Since>f.Day||b.Ended!=0&&(b.Ended<b.Since||b.Ended>f.Day)||b.Counted<0||b.Counted>=f.Day||  // ↳ Laufzeit und Zählstand passen zum Hof.
           !Euro.Valid(b.Loss)||!Euro.Valid(b.Prepay)||!Euro.Valid(b.Paid)||!Euro.Valid(b.Refunded)||  // ↳ Gültige Eurobeträge.
           paid>b.Paid||refunded>b.Refunded||f.Day<=113&&(paid!=b.Paid||refunded!=b.Refunded)||  // ↳ Solange alle Tage vorliegen, genau gleich.
           b.Years is not {Count:<=Kept+4}||b.Open is not {Count:<=Limit}||(b.Next==null)!=(b.NextFrom==0)||  // ↳ Begrenzte Listen und vollständige Ankündigung.
           b.Source is {Length:0 or >80}||b.Tariff?.Check()!=null||b.Next?.Check()!=null)return false;  // ↳ Herkunft und Tarife gültig.
        int last=0;  // ↳ Jahr des vorigen Eintrags.
        foreach(var y in b.Years){  // ↳ Prüft jedes Steuerjahr.
            if(y==null||y.Year<=last||y.Days<0||y.Days>0&&(y.From<1||y.To<y.From||y.Days>y.To-y.From+1||y.To>b.Counted)||  // ↳ Aufsteigende Jahre und passende Zähltage.
               y.Days==0&&(y.From!=0||y.To!=0)||!Euro.Valid(y.Revenue)||!Euro.Valid(y.Sales)||y.Sales>y.Revenue||  // ↳ Leere Jahre ohne Zähltage, gültige Einnahmen.
               !Euro.Valid(y.Expenses)||!Euro.Valid(y.Depreciation)||!Euro.Valid(y.Prepaid)||y.Tariff?.Check()!=null||  // ↳ Gültige Ausgaben, Vorauszahlungen und Tarif.
               y.Filed<0||y.Filed>f.Day||y.Filed>0&&!y.Closed||(y.Assessed==0)!=(y.Notice==null)||  // ↳ Abgabe nur nach Jahresende, Bescheid mit Tag.
               y.Assessed!=0&&(!y.Closed||y.Assessed<y.Filed||y.Assessed>f.Day))return false;  // ↳ Bescheid nach der Abgabe und nicht in der Zukunft.
            if(y.Notice is {} n&&(n.Year!=y.Year||n.Days!=y.Days||n.Profit!=y.Profit||n.Prepaid!=y.Prepaid||n.Estimated!=(y.Filed==0)||  // ↳ Der Bescheid gehört zum Jahr.
               !Euro.Valid(n.Before)||Valley.Assess(y,n.Before,y.Tariff??TaxTariff.Y2026,n.Estimated)!=n))return false;  // ↳ Und folgt genau aus der Rechnung.
            if(y.Year==f.Year&&y.Days>0&&y.From<b.Since)return false;  // ↳ Ein Beginn mitten im laufenden Jahr nach gezählten Tagen wäre ein ausgelassener Zeitraum.
            last=y.Year;  // ↳ Merkt das Jahr für die Reihenfolge.
        }  // ↳ Ende der Steuerjahre
        foreach(var d in b.Open)  // ↳ Prüft jede offene Forderung.
            if(d==null||d.Year<1||!Enum.IsDefined(d.Kind)||d.Amount<=0||!Euro.Valid(d.Amount)||d.Due<1||d.Charged is <0 or >10_000)return false;  // ↳ Positiver Betrag, gültige Art und Fälligkeit.
        return true;  // ↳ Das Steuerbuch ist stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von TaxBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Steuern.
{  // ↳ Beginn von Valley
    public TaxBook? Taxes=>S.Taxes;  // ↳ Das Steuerbuch, null ohne Regel.
    public bool Taxed=>S.Taxes is {Running:true};  // ↳ Die Steuerpflicht läuft.
    // Ein Monat des Finanzamts ist ein Drittel einer Jahreszeit, mindestens ein Tag.
    public int TaxMonth=>Math.Max(1,(F.Options.Length+2)/3);  // ↳ Bei 14 Tagen je Jahreszeit fünf Tage.
    static bool Liable(TaxBook b,int day)=>b.Since>0&&day>=b.Since&&(b.Ended==0||day<b.Ended);  // ↳ Zählt der Tag zur Steuerpflicht?
    static TaxTariff TariffFor(TaxBook b,int year)=>b.Next is {} next&&year>=b.NextFrom?next:b.Tariff??TaxTariff.Y2026;  // ↳ Tarif eines Spieljahres.
    public TaxTariff TaxTariffNow=>S.Taxes is {} b?TariffFor(b,F.Year):TaxTariff.Y2026;  // ↳ Tarif des laufenden Spieljahres.
    public TaxYear? TaxYearNow=>S.Taxes?.Years.Find(y=>y.Year==F.Year);  // ↳ Laufendes Steuerjahr, bis gestern gezählt.
    public TaxYear? PendingTaxYear=>S.Taxes?.Years.Find(y=>y.Closed&&y.Notice==null);  // ↳ Ältestes abgeschlossenes Jahr ohne Bescheid.
    public TaxYear? LastAssessed=>S.Taxes?.Years.LastOrDefault(y=>y.Notice!=null);  // ↳ Jüngster Bescheid.
    public decimal TaxOpen=>S.Taxes?.Open.Sum(d=>d.Amount)??0;  // ↳ Alle offenen Forderungen.
    // Heute Abend fällig: offene Beträge bis heute und am ersten Tag einer Jahreszeit die Vorauszahlung.
    public decimal TaxTonight=>TaxDueOn(F.Day);  // ↳ Hofkasse und Kassenprognose lesen denselben Betrag (BP-071.10, BP-071.08).
    // Steuern am Abend eines Tages ab heute, ohne Buchung wie in TaxEvening: heute alle fälligen Forderungen, später die an
    // diesem Abend fälligen und am ersten Abend einer Jahreszeit die Vorauszahlung, solange die Steuerpflicht läuft.
    // Ein Bescheid oder Säumniszuschlag, der erst an einem dieser Abende entsteht, zählt erst ab dem folgenden Morgen.
    public decimal TaxDueOn(int day)=>TaxClaimsOn(day).Sum(c=>c.Amount);  // ↳ Summe der Forderungen dieses Abends.
    // Dieselben Forderungen einzeln in der Folge, in der TaxEvening zahlt: zuerst die älteste Fälligkeit, bei gleichem Tag
    // nach Art. Die Kassenprognose zahlt sie in der Sanierung damit wie der Abend, bis eine nicht mehr über den geschützten
    // Betrag passt (BP-071.08, BP-072.06). Bis zum 23.12. kannte die Prognose nur die Summe.
    internal IEnumerable<(int Due,TaxClaim Kind,decimal Amount)> TaxClaimsOn(int day){  // ↳ Bucht nichts, liest nur das Steuerbuch.
        if(S.Taxes is not {} b||FarmClosed||day<F.Day)yield break;  // ↳ Ohne Steuerbuch, nach Betriebsaufgabe und für vergangene Tage nichts.
        var claims=b.Open.Where(d=>day==F.Day?d.Due<=day:d.Due==day).Select(d=>(d.Due,d.Kind,d.Amount)).ToList();  // ↳ Rückstände zählen nur heute, damit kein Betrag zweimal erscheint.
        if((F.Calendar+day-F.Day)%F.Options.Length==0&&Liable(b,day)&&b.Prepay>0)claims.Add((day,TaxClaim.Prepayment,b.Prepay));  // ↳ Erster Tag einer Jahreszeit nach dem Kalender, wie F.Date==1 am Abend selbst.
        foreach(var c in claims.OrderBy(c=>c.Due).ThenBy(c=>c.Kind))yield return c;  // ↳ Folge wie in TaxEvening.
    }  // ↳ Ende von TaxClaimsOn
    // Erster Abend der nächsten Jahreszeit, heute am ersten Tag einer Jahreszeit.
    public int NextPrepayDay=>F.Date==1?F.Day:F.Day+F.Options.Length-F.Date+1;  // ↳ Tag der nächsten Vorauszahlung.
    // Rate, die die Bank am Abend des Tages day vor dem Finanzamt abbucht (CloseCredit): die fällige oder überfällige Rate
    // außerhalb der Sanierung, wie im Schritt „Für die Rate fehlen“. Sanierungsraten richten sich nach der Kasse des Abends.
    public decimal RateOn(int day)=>Bank.Loan is {Crisis:0} loan&&loan.Due<=day?loan.Next.Total:0;  // ↳ Ohne Kredit, vor der Fälligkeit und in der Sanierung null.
    // Was der heutige Abend vor Rate und Steuern bucht (CloseDate): offene Löhne, Kühlstrom, die Strafe einer heute
    // verpassten Vertragsabholung und die Police, wie Kassenprognose und Kopf der Hofkasse. Ruhefenster, „Heute am Hof“,
    // Kreditwarnung, Kostenhinweise und Hofkasse lesen denselben Betrag (BP-071.10). Ohne cooling gilt der Kühlstrom der
    // Nachtvorschau, ohne money die heutige Kasse. Bis zum 23.12. zählten Ruhefenster und Zeile die Strafe nicht.
    decimal BeforeCredit(decimal? cooling=null,decimal? money=null)=>AheadOfCredit(cooling,money).Sum(p=>p.Amount);  // ↳ Wer die Nachtvorschau schon hat, gibt ihren Kühlstrom mit.
    // Name der Vertragsstrafe unter den Posten des Abends.
    const string Penalty="Vertragsstrafe";  // ↳ Betriebsregeln lassen sie weg, wenn danach nichts mehr fällig ist.
    // Dieselben Posten einzeln in der Reihenfolge des Abends, für Texte, die sie benennen. money ist die Kasse vor dem Abend,
    // etwa nach einem geplanten Kauf. Die Strafe nimmt höchstens, was nach Löhnen und Kühlstrom in der Kasse ist
    // (MissedPickupRisk wie DealsAtDusk), und bleibt null, solange genug freie Ware für die Abholung im Haus liegt.
    (decimal Amount,string Name)[] AheadOfCredit(decimal? cooling=null,decimal? money=null){  // ↳ Löhne, Kühlstrom, Vertragsstrafe und Police.
        decimal wages=WagesOn(F.Day),cold=cooling??CoolingTonight;  // ↳ Löhne bucht der Schichtbeginn, den Kühlstrom die Dämmerung.
        return [(wages,"Löhne"),(cold,"Kühlstrom"),(MissedPickupRisk((money??F.Money)-wages-cold),Penalty),(CoverOn(F.Day),"Police")];  // ↳ Folge wie in CloseDate: Schichten, Kühlung, Abholung, Police.
    }  // ↳ Ende von AheadOfCredit
    // Dieselben Posten für den Kopf der Hofkasse mit dem Kühlstrom ihrer Nachtvorschau (BP-072.01, BP-071.10).
    public (decimal Wages,decimal Cooling,decimal Penalty,decimal Cover) EveningCosts(decimal cooling){  // ↳ Liest nur, bucht nichts.
        var a=AheadOfCredit(cooling);return (a[0].Amount,a[1].Amount,a[2].Amount,a[3].Amount);  // ↳ In der Folge des Abends.
    }  // ↳ Ende von EveningCosts
    // Posten über null als Aufzählung wie „Löhne, Rate und Steuern“, leer ohne Posten.
    static string Named(IEnumerable<(decimal Amount,string Name)> parts){  // ↳ Für Betriebsregeln und „Heute am Hof“.
        string[] names=[..parts.Where(p=>p.Amount>0).Select(p=>p.Name)];  // ↳ Nur fällige Posten.
        return names.Length<2?string.Concat(names):string.Join(", ",names[..^1])+" und "+names[^1];  // ↳ Komma, zuletzt „und“.
    }  // ↳ Ende von Named
    // Kühlstrom der heutigen Nacht wie ForecastNight().Cost, ohne die übrige Nachtvorschau zu rechnen.
    decimal CoolingTonight=>CoolingPlan().Where(q=>q.Enabled).Sum(q=>q.Cost);  // ↳ Dieselbe Kühlplanung wie die Abrechnung am Abend.
    // Fehlbetrag der nächsten Rate an ihrem Abend, gemessen an der heutigen Kasse ohne weitere Verkäufe. Vorher bucht der
    // heutige Abend Löhne, Kühlstrom, eine Vertragsstrafe und die Police, vor einer Rate an einem späteren Tag auch die
    // Steuern von heute. Zahlungen späterer Abende nennt die Kassenprognose. First ist, was vorher abgeht, Gap höchstens
    // null, wenn die Kasse reicht.
    // Bis zum 23.12. verglichen Kreditwarnung und „Heute am Hof“ nur die Rate mit der Kasse (BP-071.10, BP-136.10).
    (decimal Gap,decimal First) RateGap(FarmLoan loan){  // ↳ Für die Rate außerhalb der Sanierung.
        decimal first=BeforeCredit()+(loan.Due>F.Day?TaxTonight:0);  // ↳ Heute fällige Steuern zahlt der Abend erst nach der Rate (CloseCredit).
        return (loan.Next.Total-Math.Max(0,F.Money-first),first);  // ↳ Wie im Ruhefenster: Reicht die Kasse nicht einmal für den Abend, bleibt nichts für die Rate.
    }  // ↳ Ende von RateGap
    // Hinweis im Ruhefenster vor der Nacht: Reicht die Kasse nach den übrigen Zahlungen des Abends nicht für Rate und
    // Steuern, nennt er beide Beträge zusammen, den Fehlbetrag und die Folge in der Reihenfolge des Abends. Vorher bucht der
    // Abend offene Löhne, Kühlstrom, eine Vertragsstrafe und die Police (BeforeCredit), die Bank bucht eine Rate nur ganz,
    // danach zahlt das Finanzamt aus dem Rest. Null, wenn alles gedeckt ist oder nichts fällig wird (BP-071.10).
    public string? NightBill(decimal cooling){  // ↳ cooling ist der Kühlstrom der Nachtvorschau.
        decimal before=BeforeCredit(cooling);  // ↳ Löhne, Kühlstrom, Vertragsstrafe und Police gehen am Abend vor (CloseDate).
        decimal rate=RateOn(F.Day),tax=TaxTonight,cash=Math.Max(0,F.Money-before);  // ↳ Was heute Abend fällig ist und was davor bleibt.
        if(Bank.Loan is {Crisis:>0} loan)return RecoveryBill(loan,tax,cash,before>0);  // ↳ In der Sanierung gilt die Abendrechnung der Bank (BP-072.06).
        if(rate+tax<=cash)return null;  // ↳ Gedeckt oder nichts fällig.
        bool rateOpen=rate>cash,taxOpen=tax>(rateOpen?cash:cash-rate);  // ↳ Ohne Rate bleibt dem Finanzamt die ganze Kasse.
        string what=rate>0&&tax>0?$"Heute Abend verlangen Bank und Finanzamt {Euro.Show(rate+tax)}.":  // ↳ Beide am selben Abend.
            rate>0?$"Heute Abend bucht die Bank die Rate von {Euro.Show(rate)} ab.":$"Heute Abend verlangt das Finanzamt {Euro.Show(tax)}.";  // ↳ Nur eine Zahlung.
        string follow=rateOpen&&taxOpen?"bleiben Rate und Steuern offen":rateOpen?"bleibt die Rate offen":"fällt auf die Steuern Säumniszuschlag an";  // ↳ Folge wie in CloseLoan und TaxEvening.
        return $"{what} {(before>0?"Nach den übrigen Zahlungen des Abends fehlen":"Es fehlen")} {Euro.Show(rate+tax-cash)}. Verkaufe vorher Ware, sonst {follow}.";  // ↳ Betrag, Fehlbetrag und Folge.
    }  // ↳ Ende von NightBill
    // Hinweis des Ruhefensters in der Sanierung: Die Bank nimmt die Hälfte über 8,00 €, danach zahlt das Finanzamt nur aus dem
    // Rest über dem Schutzbetrag, und am letzten Abend ohne Rate endet der Hof ohne einen Cent Rate. Der Fehlbetrag ist, was
    // bis zum Bedarf des Abends fehlt (RecoveryNeed), mit derselben Folge wie CloseLoan und TaxEvening. Null, wenn die Kasse
    // reicht oder der Abend nichts bindet. Bis zum 23.12. schwieg das Ruhefenster in der Sanierung, solange die Kasse die
    // Steuern allein deckte, und am letzten Abend ganz (BP-072.06, BP-071.10).
    string? RecoveryBill(FarmLoan loan,decimal tax,decimal cash,bool before){  // ↳ cash ist die Kasse nach den Zahlungen vor dem Kredit.
        decimal need=RecoveryNeed(tax);if(cash>=need)return null;  // ↳ Gedeckt oder heute Abend nichts gebunden.
        bool last=ClosingDay()==F.Day,end=last&&RecoveryRate(loan,cash)==0;  // ↳ Ohne einen Cent Rate endet der Hof heute Abend (GiveUp).
        string half=$"die Bank nimmt die Hälfte über {Euro.Show(Financing.ProtectedCash)}";  // ↳ Wie im Ratenplan und in der Kassenprognose.
        string what=(last?"Heute ist der letzte Abend ohne Sanierungsrate, "+half:"Heute Abend nimmt die Bank die Hälfte über "+Euro.Show(Financing.ProtectedCash))+  // ↳ Am letzten Abend zuerst das Ende.
            (tax>0?$", danach verlangt das Finanzamt {Euro.Show(tax)}.":".");  // ↳ Die Steuern kommen nach der Bank.
        return $"{what} {(before?"Nach den übrigen Zahlungen des Abends fehlen":"Es fehlen")} {Euro.Show(need-cash)}. Verkaufe vorher Ware, sonst {(end?"endet der Hof":"fällt auf die Steuern Säumniszuschlag an")}.";  // ↳ Fehlbetrag und Folge.
    }  // ↳ Ende von RecoveryBill
    // Für „Heute am Hof“ vor der Nacht, nach der Rate der Bank: zuerst Steuern, für die das Geld an einem der nächsten drei
    // Abende fehlt, mit derselben Vorschau wie Hofkasse und Prognose, danach eine Erklärung, deren Frist in drei Tagen endet.
    // Eine Rate in diesen Abenden bucht die Bank vor den Steuern ab, sie zählt deshalb mit, ebenso Löhne, Kühlstrom,
    // Vertragsstrafe und Police von heute Abend. Bis zum 22.12. verglich die Zeile nur die Steuern mit der Kasse und schwieg, wenn erst Rate und
    // Steuern zusammen die Kasse überstiegen, bis zum 23.12. ohne die übrigen Zahlungen des Abends.
    // Ohne Steuerbuch und nach der Betriebsaufgabe bleibt die Zeile still (BP-071.10, BP-136.10).
    StartStep? TaxStep(){  // ↳ Beide Fälle führen zur Seite Steuern der Hofkasse.
        if(S.Taxes==null||FarmClosed)return null;  // ↳ Ohne Steuerbuch nichts, nach der Betriebsaufgabe lässt sich keine Erklärung mehr abgeben.
        decimal sum=0,rate=0;  // ↳ Steuern bis zum jeweiligen Abend zusammen, die Kasse zahlt sie nacheinander, dazu die Rate davor.
        var ahead=AheadOfCredit();decimal first=ahead.Sum(p=>p.Amount),cash=Math.Max(0,F.Money-first);  // ↳ Rate und Steuern zahlt erst, was nach Löhnen, Kühlstrom, Vertragsstrafe und Police von heute Abend bleibt, wie im Ruhefenster.
        // In der Sanierung nimmt die Bank an jedem Abend vorher die Hälfte über 8,00 €, und 8,00 € bleiben auch vor dem
        // Finanzamt geschützt. Ob spätere Steuern gedeckt sind, entscheidet erst die Kasse ihres Abends, die Zeile nennt sie
        // deshalb an ihrem Tag mit dem Bedarf wie das Ruhefenster. Bis zum 23.12. verglich sie dort nur die Steuern mit der
        // Kasse, auch für die nächsten zwei Abende (BP-072.06).
        if(Bank.Loan is {Crisis:>0}){  // ↳ Nur der heutige Abend.
            decimal tonight=TaxTonight,need=RecoveryNeed(tonight);  // ↳ Steuern und Bedarf des Abends.
            if(tonight>0&&need>cash)return new(StartStage.Bank,"tax",$"Für die Steuern fehlen {Euro.Show(need-cash)}",  // ↳ Derselbe Fehlbetrag wie im Ruhefenster.
                $"Heute Abend verlangt das Finanzamt {Euro.Show(tonight)}. Vorher nimmt die Bank die Hälfte über {Euro.Show(Financing.ProtectedCash)} als Sanierungsrate, und {Euro.Show(Financing.ProtectedCash)} bleiben geschützt."+  // ↳ Warum mehr als die Steuern fehlt.
                (first>0?$" Davor gehen heute Abend {Euro.Show(first)} für {Named(ahead)} ab.":"")+  // ↳ Nur, wenn der Abend vorher etwas bucht.
                " Was offen bleibt, kostet je angefangenen Monat 1 % Säumniszuschlag. Verkaufe Ware oder öffne die Hofkasse unter Steuern.");  // ↳ Folge und Weg wie außerhalb der Sanierung.
        }else for(int day=F.Day;day<=F.Day+2;day++){  // ↳ Wie die Rate der Bank bis zu zwei Tage im Voraus.
            if(rate==0)rate=RateOn(day);  // ↳ Die nächste Rate zählt ab ihrem Abend einmal, eine größere als die Kasse meldet schon der Schritt der Bank.
            decimal due=TaxDueOn(day);sum+=due;  // ↳ Betrag dieses Abends und Summe bis dahin.
            if(due>0&&sum+rate>cash)return new(StartStage.Bank,"tax",$"Für die Steuern fehlen {Euro.Show(sum+rate-cash)}",  // ↳ Die Kasse nach dem heutigen Abend deckt Rate und Steuern nicht zusammen.
                $"{(day==F.Day?"Heute Abend":$"Bis zum Abend von Tag {day}")} verlangt das Finanzamt {Euro.Show(sum)}{(rate>0?$", vorher bucht die Bank die Rate von {Euro.Show(rate)} ab":"")}."+  // ↳ Abend, Betrag und die Rate davor.
                (first>0?$" Davor gehen heute Abend {Euro.Show(first)} für {Named(ahead)} ab.":"")+  // ↳ Nur, wenn der Abend vorher etwas bucht.
                " Was offen bleibt, kostet je angefangenen Monat 1 % Säumniszuschlag. Verkaufe Ware oder öffne die Hofkasse unter Steuern.");  // ↳ Folge und Weg wie bisher.
        }  // ↳ Ende der drei Abende.
        if(PendingTaxYear is {Filed:0} y&&TaxDeadline(y) is >0 and var end&&end-F.Day<=2)  // ↳ Erklärung offen und die Frist endet bald.
            return new(StartStage.Bank,"tax",$"Steuererklärung für Jahr {y.Year} abgeben",  // ↳ Benennt das Jahr.
                $"Gib sie {(end==F.Day?"heute":$"bis Tag {end}")} ab. Danach schätzt das Finanzamt den Gewinn mit 10 % Aufschlag und Verspätungszuschlag. Die Erklärung liegt in der Hofkasse unter Steuern.");  // ↳ Nennt Frist und Folge.
        return null;  // ↳ Nichts für das Finanzamt zu tun.
    }  // ↳ Ende von TaxStep
    // Letzter Tag der Abgabefrist: Ende des Frühlings im Folgejahr, 0 wenn die Frist nicht mehr läuft.
    public int TaxDeadline(TaxYear y)=>F.Year==y.Year+1&&F.Season==0?F.Day+F.Options.Length-F.Date:0;  // ↳ Tag des Fristendes.
    bool TaxLate(TaxYear y)=>F.Year>y.Year+1||F.Year==y.Year+1&&F.Season>=1;  // ↳ Die Frist ist abgelaufen.
    // Umsatzsteuer, die nach Durchschnittssatz im Bruttobetrag der Verkäufe steckt.
    public static decimal FlatVatIn(decimal sales,TaxTariff t)=>Euro.Round(sales*t.FlatVat/(1+t.FlatVat));  // ↳ Betrag mal Satz durch eins plus Satz.

    public string? TaxRuleBlock(bool on)=>FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Nach der Betriebsaufgabe keine Änderung.
        on&&Taxed?"Die Steuerpflicht läuft bereits.":!on&&!Taxed?"Es läuft keine Steuerpflicht.":  // ↳ Doppelter Beginn oder Ende ohne Wirkung.
        on&&S.Taxes is {Ended:>0} b&&b.Ended!=F.Day&&TaxYearNow!=null?  // ↳ Nach einem Ende in diesem Jahr kein tageweises Aus- und Einschalten.
            $"Die Steuerpflicht für Jahr {F.Year} ist beendet. Ein neuer Beginn ist ab Jahr {F.Year+1} möglich.":null;  // ↳ Nennt das erste mögliche Jahr.
    // Beginn oder Ende der Steuerpflicht. Der heutige Tag zählt ab dem Beginn mit, nach dem Ende nicht mehr. Offene
    // Erklärungen, Bescheide und Forderungen bleiben bestehen. Ein Ende lässt sich am selben Tag zurücknehmen, sonst
    // beginnt die Pflicht frühestens im nächsten Spieljahr wieder. So lassen sich einzelne Tage nicht auslassen.
    public Result SetTaxRule(bool on){  // ↳ Schaltet die freiwillige Regel.
        if(TaxRuleBlock(on) is {} reason)return No(reason);  // ↳ Nennt den Sperrgrund.
        if(on){  // ↳ Beginn der Steuerpflicht.
            var b=S.Taxes??=new(){Counted=F.Day-1};  // ↳ Ein neues Steuerbuch zählt ab heute.
            if(b.Ended!=F.Day)b.Since=F.Day;  // ↳ Am Tag des Endes hebt ein neuer Beginn das Ende auf, der noch nicht gezählte Vortag bleibt pflichtig.
            b.Ended=0;Revision++;  // ↳ Der heutige Tag zählt mit.
            return Yes($"Steuerpflicht ab Tag {F.Day} · Der Hofgewinn wird jährlich versteuert, die Erklärung folgt nach dem Jahresende.");  // ↳ Meldet den Beginn.
        }  // ↳ Ende des Beginns
        var book=S.Taxes!;book.Ended=F.Day;YearRow(book,F.Year);Revision++;  // ↳ Ab heute zählt kein Tag mehr, das laufende Jahr ist als beendet vermerkt.
        return Yes($"Steuerpflicht beendet · Ab heute zählt kein Gewinn mehr. Offene Erklärungen und Beträge bleiben bestehen. Ein neuer Beginn ist heute oder ab Jahr {F.Year+1} möglich.");  // ↳ Meldet das Ende.
    }  // ↳ Ende von SetTaxRule

    // Rechnet Erklärung oder Bescheid eines Steuerjahres. Eine Schätzung legt 10 % auf einen Gewinn und erkennt keinen
    // Verlust an. Freibetrag und Verspätungszuschlag gelten anteilig für die steuerpflichtigen Tage.
    public static TaxNotice Assess(TaxYear y,decimal loss,TaxTariff t,bool estimated){  // ↳ Reine Rechnung ohne Buchung.
        decimal profit=y.Profit,basis=estimated?(profit>0?Euro.Round(profit*TaxBook.Estimate):0):profit;  // ↳ Gewinn oder geschätzte Grundlage.
        int n=y.Days;  // ↳ Steuerpflichtige Tage.
        if(n<=0)return new(y.Year,0,profit,estimated,basis,0,loss,0,0,0,0,0,y.Prepaid,0,loss);  // ↳ Ohne steuerpflichtige Tage keine Steuer.
        decimal allowance=basis>0&&decimal.Floor(basis*365/n)<=t.AllowanceLimit?Math.Min(basis,Euro.Round(t.Allowance*n/365)):0;  // ↳ Freibetrag anteilig bis zur Einkommensgrenze.
        decimal rest=basis-allowance,carry=rest>0?Math.Min(loss,rest):0;  // ↳ Rest nach Freibetrag und verrechneter Verlustvortrag.
        decimal taxable=Math.Max(0,rest-carry),left=rest<0?loss-rest:loss-carry;  // ↳ Zu versteuern und Vortrag danach.
        decimal annual=decimal.Floor(taxable*365/n),yearly=t.Tax(annual);  // ↳ Hochgerechnetes Einkommen und Jahressteuer.
        decimal tax=decimal.Floor(yearly*n/365*100)/100;  // ↳ Anteil der Tage, auf volle Cent abgerundet.
        decimal late=estimated&&tax>y.Prepaid?Math.Max(Euro.Round((tax-y.Prepaid)*TaxBook.LateRate),Euro.Round(TaxBook.LateFloor*n/365)):0;  // ↳ Ein Monat Verspätung bei Nachzahlung.
        return new(y.Year,n,profit,estimated,basis,allowance,loss,carry,taxable,annual,yearly,tax,y.Prepaid,late,left);  // ↳ Alle Zeilen des Bescheids.
    }  // ↳ Ende von Assess

    // Vorschau der Erklärung für das älteste abgeschlossene Jahr ohne Bescheid. Vorschau und Abgabe rechnen gleich.
    public TaxNotice? TaxReturn()=>S.Taxes is {} b&&PendingTaxYear is {} y?  // ↳ Nur mit offenem Jahr.
        Assess(y,b.Loss,y.Tariff??TaxTariff.Y2026,false) with{Day=F.Day,Revision=Revision}:null;  // ↳ Hält Tag und Stand für die Abgabe fest.
    public string? TaxReturnBlock()=>PendingTaxYear is not {} y?"Keine Erklärung offen. Sie entsteht nach dem Ende eines Jahres mit Steuerpflicht.":  // ↳ Ohne abgeschlossenes Jahr nichts abzugeben.
        FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Nach der Betriebsaufgabe keine Erklärung.
        y.Filed>0?$"Die Erklärung für Jahr {y.Year} ist abgegeben. Der Bescheid kommt heute Abend.":  // ↳ Kein zweites Mal.
        TaxLate(y)?"Die Frist ist abgelaufen. Das Finanzamt schätzt den Gewinn heute Abend.":null;  // ↳ Nach Fristende schätzt das Finanzamt.
    // Abgegeben wird nur die Erklärung, die die Spielerin gesehen hat. Der Bescheid folgt am selben Abend.
    public Result FileTaxReturn(TaxNotice draft){  // ↳ Gibt die Erklärung ab.
        if(draft==null)return No("Prüfe die Erklärung erneut.");  // ↳ Ohne Vorschau keine Abgabe.
        if(TaxReturnBlock() is {} reason)return No(reason);  // ↳ Nennt den Sperrgrund.
        if(TaxReturn()!=draft)return No("Die Zahlen haben sich geändert. Prüfe die Erklärung erneut.");  // ↳ Verhindert veraltete Erklärungen.
        PendingTaxYear!.Filed=F.Day;Revision++;  // ↳ Merkt den Tag der Abgabe.
        return Yes($"Steuererklärung für Jahr {draft.Year} abgegeben · Der Bescheid kommt heute Abend.");  // ↳ Meldet die Abgabe.
    }  // ↳ Ende von FileTaxReturn

    // Schnittstelle für Markt- und Internetmodule: Ein geprüfter Tarif gilt ab dem nächsten Spieljahr. Laufende und
    // abgeschlossene Jahre behalten ihren Tarif.
    public Result ProposeTaxTariff(TaxTariff tariff,string source){  // ↳ Kündigt einen neuen Tarif an.
        if(S.Taxes is not {} b)return No("Ohne Steuerpflicht gibt es keinen Tarif.");  // ↳ Erst mit Steuerbuch.
        if(tariff==null)return No("Der Tarif fehlt.");  // ↳ Ohne Tarif keine Änderung.
        if(tariff.Check() is {} reason)return No(reason);  // ↳ Nennt den ersten Mangel.
        if(string.IsNullOrWhiteSpace(source)||source.Trim().Length>80)return No("Nenne die Quelle in höchstens 80 Zeichen.");  // ↳ Herkunft bleibt nachvollziehbar.
        b.Next=tariff;b.NextFrom=F.Year+1;b.Source=source.Trim();Revision++;  // ↳ Gilt ab dem nächsten Spieljahr.
        return Yes($"Tarif {tariff.Law} gilt ab Jahr {b.NextFrom} · Quelle {b.Source}.");  // ↳ Meldet die Ankündigung.
    }  // ↳ Ende von ProposeTaxTariff

    // Steuerjahr finden oder anlegen. Ein neues Jahr übernimmt den Tarif, der für es gilt.
    TaxYear YearRow(TaxBook b,int year){  // ↳ Liefert das Steuerjahr.
        if(b.Years.Find(y=>y.Year==year) is {} found)return found;  // ↳ Vorhandenes Jahr.
        var tariff=TariffFor(b,year);  // ↳ Tarif dieses Jahres.
        if(b.Next!=null&&year>=b.NextFrom){b.Tariff=b.Next;b.Next=null;b.NextFrom=0;b.Source=null;}  // ↳ Der angekündigte Tarif gilt ab jetzt.
        var row=new TaxYear{Year=year,Tariff=tariff==TaxTariff.Y2026?null:tariff};  // ↳ Neues Jahr mit seinem Tarif.
        b.Years.Add(row);b.Years.Sort((p,q)=>p.Year.CompareTo(q.Year));  // ↳ Hält die Jahre aufsteigend.
        return row;  // ↳ Liefert das neue Jahr.
    }  // ↳ Ende von YearRow
    void TaxNote(string text,BulletinKind kind=BulletinKind.Farm){  // ↳ Schreibt Tagesbuch und Hofpost.
        F.Log.Events.Add("Finanzamt · "+text);  // ↳ Zeile im Tagesbericht.
        AddNotice("Finanzamt · "+text,kind);  // ↳ Meldung in der Hofpost.
    }  // ↳ Ende von TaxNote

    // Am Abend nach der Kreditrate (siehe CloseCredit). Zählt den gestern abgeschlossenen Tag aus Tagesbericht und
    // Betriebsrechnung, schließt vergangene Steuerjahre, setzt Bescheide fest und zieht fällige Beträge ein, soweit die
    // Kasse reicht. Nichts wird überzogen: Ein ungedeckter Betrag bleibt offen und kostet später Säumniszuschlag.
    void TaxEvening(){  // ↳ Abendabrechnung des Finanzamts.
        if(S.Taxes is not {} b||FarmClosed)return;  // ↳ Ohne Steuerbuch oder nach Betriebsaufgabe nichts.
        int month=TaxMonth;  // ↳ Länge eines Monats in Spieltagen.
        // 1. Abgeschlossene Tage zählen. Die Abschreibung eines Tages steht erst nach seinem Abschluss fest.
        for(int day=b.Counted+1;day<F.Day;day++){  // ↳ Alle Tage seit dem letzten Abend.
            b.Counted=day;  // ↳ Jeder Tag wird nur einmal gezählt.
            if(!Liable(b,day)||F.Reports.Find(r=>r.Day==day) is not {} report)continue;  // ↳ Nur steuerpflichtige Tage mit Bericht.
            var y=YearRow(b,report.Year);var row=CostRow(day,false);  // ↳ Steuerjahr und Zeile der Betriebsrechnung.
            foreach(var (name,value) in report.Log.Income){  // ↳ Betriebseinnahmen des Tages.
                if(name==TaxBook.Refund)continue;  // ↳ Eine Steuererstattung ist keine Einnahme.
                y.Revenue+=value;if(SalesAccounts.Contains(name))y.Sales+=value;  // ↳ Alle Einnahmen, Verkäufe getrennt.
            }  // ↳ Ende der Einnahmen
            decimal spent=report.Log.Expense.Where(e=>e.Key is not (TaxBook.Tax or TaxBook.Charges)).Sum(e=>e.Value);  // ↳ Ausgaben ohne Steuern und Zuschläge.
            y.Expenses+=Math.Max(0,spent-(row?.Invested.Values.Sum()??0));  // ↳ Anschaffungen zählen erst über die Abschreibung.
            y.Depreciation+=(row?.Depreciation??0)+(row?.Disposal??0);  // ↳ Abschreibung und Restbuchwert abgegangener Anlagen.
            if(y.Days==0)y.From=day;y.To=day;y.Days++;  // ↳ Erster und letzter Tag des Jahres.
        }  // ↳ Ende der Zähltage
        // 2. Vergangene Jahre schließen. Ein Jahr ohne Tage und ohne Vorauszahlung entfällt.
        foreach(var y in b.Years.Where(y=>!y.Closed&&y.Year<F.Year).ToArray()){  // ↳ Jahre vor dem laufenden sind nach Schritt 1 vollständig gezählt.
            if(y.Days==0&&y.Prepaid==0&&!b.Open.Any(d=>d.Year==y.Year&&d.Kind==TaxClaim.Prepayment)){b.Years.Remove(y);continue;}  // ↳ Nichts zu erklären.
            y.Closed=true;  // ↳ Die Erklärung ist ab jetzt möglich.
            TaxNote($"Die Steuererklärung für Jahr {y.Year} liegt bereit. Gib sie bis Ende Frühling in der Hofkasse unter Steuern ab, sonst schätzt das Finanzamt.");  // ↳ Weist auf die Frist hin.
        }  // ↳ Ende der Jahresabschlüsse
        // 3. Bescheide für abgegebene Erklärungen und nach Fristablauf geschätzte Jahre.
        foreach(var y in b.Years.Where(y=>y.Closed&&y.Notice==null&&(y.Filed>0||TaxLate(y))).ToArray()){  // ↳ Jahre, über die heute entschieden wird.
            var notice=Assess(y,b.Loss,y.Tariff??TaxTariff.Y2026,y.Filed==0);  // ↳ Rechnung wie in der Vorschau.
            y.Notice=notice;y.Assessed=F.Day;b.Loss=notice.Loss;  // ↳ Bescheid und neuer Verlustvortrag.
            b.Open.RemoveAll(d=>d.Year==y.Year&&d.Kind==TaxClaim.Prepayment);  // ↳ Unbezahlte Vorauszahlungen gehen in die Abschlusszahlung über.
            b.Prepay=notice.Yearly>=TaxBook.PrepayFloor?decimal.Floor(notice.Yearly*F.Options.Length/365*100)/100:0;  // ↳ Vorauszahlung je Jahreszeit aus der Jahressteuer.
            if(notice.Tax>y.Prepaid)AddDue(b,new(y.Year,TaxClaim.Settlement,notice.Tax-y.Prepaid,F.Day+month));  // ↳ Nachzahlung nach einem Monat fällig.
            if(notice.LateFee>0)AddDue(b,new(y.Year,TaxClaim.LateFee,notice.LateFee,F.Day+month));  // ↳ Verspätungszuschlag mit derselben Frist.
            decimal refund=notice.Prepaid-notice.Tax;  // ↳ Zu viel gezahlte Vorauszahlungen.
            if(refund>0&&Euro.Valid(F.Money+refund)){Game.BookMoney(TaxBook.Refund,refund);b.Refunded+=refund;}  // ↳ Erstattung über die gemeinsame Buchungsstelle.
            string due=notice.Balance>0?$"Nachzahlung {Euro.Show(notice.Balance)} bis Tag {F.Day+month}":refund>0?$"Erstattung {Euro.Show(refund)}":"keine Zahlung";  // ↳ Ergebnis in Worten.
            TaxNote($"Steuerbescheid für Jahr {y.Year}{(notice.Estimated?" nach Schätzung":"")} · Steuer {Euro.Show(notice.Tax)}, {due}."+  // ↳ Nennt Steuer und Ergebnis.
                (b.Prepay>0?$" Vorauszahlung ab jetzt {Euro.Show(b.Prepay)} je Jahreszeit.":""),notice.Estimated?BulletinKind.Warning:BulletinKind.Farm);  // ↳ Nennt die neue Vorauszahlung.
            var kept=b.Years.Where(x=>x.Notice!=null).ToList();  // ↳ Alle beschiedenen Jahre.
            for(int i=0;i<kept.Count-TaxBook.Kept;i++)b.Years.Remove(kept[i]);  // ↳ Bewahrt nur die jüngsten Bescheide.
        }  // ↳ Ende der Bescheide
        // 4. Vorauszahlung am ersten Abend jeder Jahreszeit, solange die Steuerpflicht läuft.
        if(F.Date==1&&Liable(b,F.Day)&&b.Prepay>0)AddDue(b,new(F.Year,TaxClaim.Prepayment,b.Prepay,F.Day));  // ↳ Heute fällig.
        // 5. Fällige Beträge zahlen, älteste zuerst. Reicht die Kasse nicht, bleibt dieser und jeder spätere offen. In der
        // Sanierung bleibt der geschützte Betrag für den Handgarten auch vor dem Finanzamt geschützt.
        decimal keep=Bank.Loan is {Crisis:>0}?Financing.ProtectedCash:0;  // ↳ Untergrenze der Kasse.
        foreach(var d in b.Open.Where(d=>d.Due<=F.Day).OrderBy(d=>d.Due).ThenBy(d=>d.Kind).ToArray()){  // ↳ Feste Reihenfolge.
            if(F.Money-d.Amount<keep||!Euro.Valid(F.Log.Cost+d.Amount))break;  // ↳ Keine Überziehung und kein Griff in den Schutzbetrag.
            Pay(d.Kind is TaxClaim.Prepayment or TaxClaim.Settlement?TaxBook.Tax:TaxBook.Charges,d.Amount);  // ↳ Bucht über die gemeinsame Stelle.
            b.Paid+=d.Amount;b.Open.Remove(d);  // ↳ Summe gezahlt, Forderung erledigt.
            if(d.Kind==TaxClaim.Prepayment)YearRow(b,d.Year).Prepaid+=d.Amount;  // ↳ Die Vorauszahlung wird dem Jahr gutgeschrieben.
            F.Log.Events.Add($"Finanzamt · {ClaimName(d.Kind)} für Jahr {d.Year} bezahlt: {Euro.Show(d.Amount)}.");  // ↳ Zeile im Tagesbericht.
        }  // ↳ Ende der Zahlungen
        // 6. Säumniszuschlag: 1 % des auf 50 € abgerundeten Rückstands je angefangenen Monat nach der Fälligkeit.
        for(int i=0;i<b.Open.Count;i++){  // ↳ Prüft jede offene Steuer.
            var d=b.Open[i];  // ↳ Die Forderung.
            if(d.Kind is not (TaxClaim.Prepayment or TaxClaim.Settlement)||d.Due>F.Day)continue;  // ↳ Nur fällige Steuern, keine Zuschläge auf Zuschläge.
            if(d.Due==F.Day){if(d.Charged==0)TaxNote($"{ClaimName(d.Kind)} {Euro.Show(d.Amount)} heute nicht gedeckt. Ohne Zahlung fällt ab morgen Säumniszuschlag an.",BulletinKind.Warning);continue;}  // ↳ Warnt am Fälligkeitsabend.
            int months=(F.Day-d.Due+month-1)/month;  // ↳ Angefangene Monate seit der Fälligkeit.
            if(months<=d.Charged)continue;  // ↳ Für diese Monate ist schon gezahlt.
            b.Open[i]=d with{Charged=months};  // ↳ Merkt die belegten Monate.
            decimal fee=Euro.Round(decimal.Floor(d.Amount/50)*50*TaxBook.Surcharge*(months-d.Charged));  // ↳ 1 % je neuem Monat.
            if(fee>0){  // ↳ Ein Zuschlag unter einem Cent entfällt.
                AddDue(b,new(d.Year,TaxClaim.Surcharge,fee,F.Day));  // ↳ Wird am nächsten Abend eingezogen.
                TaxNote($"Säumniszuschlag {Euro.Show(fee)} auf {ClaimName(d.Kind)} für Jahr {d.Year}.",BulletinKind.Warning);  // ↳ Meldet den Zuschlag.
            }  // ↳ Ende des Zuschlags
        }  // ↳ Ende der Säumnisprüfung
    }  // ↳ Ende von TaxEvening
    // Neue Forderung ins Steuerbuch. Zuschläge eines Jahres stehen in einer Zeile. Ist die Liste voll, geht der Betrag in
    // die älteste Forderung derselben Art, damit kein Betrag verloren geht und das Buch begrenzt bleibt.
    static void AddDue(TaxBook b,TaxDue d){  // ↳ Fügt hinzu oder fasst zusammen.
        int i=d.Kind is TaxClaim.LateFee or TaxClaim.Surcharge?b.Open.FindIndex(x=>x.Kind==d.Kind&&x.Year==d.Year):-1;  // ↳ Gleicher Zuschlag desselben Jahres.
        if(i<0&&b.Open.Count>=TaxBook.Limit)i=Math.Max(0,b.Open.FindIndex(x=>x.Kind==d.Kind));  // ↳ Volle Liste: älteste Forderung derselben Art.
        if(i<0){b.Open.Add(d);return;}  // ↳ Sonst eine neue Zeile.
        var x=b.Open[i];b.Open[i]=x with{Amount=x.Amount+d.Amount,Due=Math.Min(x.Due,d.Due)};  // ↳ Summe mit der früheren Fälligkeit.
    }  // ↳ Ende von AddDue
    public static string ClaimName(TaxClaim kind)=>kind switch{  // ↳ Benennt die Art der Forderung.
        TaxClaim.Prepayment=>"Vorauszahlung",TaxClaim.Settlement=>"Nachzahlung",TaxClaim.LateFee=>"Verspätungszuschlag",_=>"Säumniszuschlag"};  // ↳ Namen wie im Bescheid.
}  // ↳ Ende von Valley
