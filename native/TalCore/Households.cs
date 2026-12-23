using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Erlaubt, Gästeanteil und Gästetag ohne Wirkung aus dem Spielstand wegzulassen.
using static Bloom.Result;  // ↳ Antworten Yes und No für den Befehl SetGuestDay.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The simulation boundary is the village. Employment outside the map is an explicit inflow.
// Four shares of the labour cost in local construction are paid from the farm's REAL outlay.
// Plant purchases and farm supplies already finance businesses and are excluded here.
// Guests (BP-094.13): the standing of the farm draws visitors to the valley. They raise the outside pay of the four
// households, who run the inn, the mill, the café and the weekly market. The €200 shopping envelope stays.
public sealed record PaySlip(int Day,decimal Before,decimal Local,decimal External,  // ↳ Definiert den Datensatz PaySlip
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] int Guests=0,  // ↳ Gästeanteil in Prozent; ältere Spielstände ohne Feld lesen ihn als 0.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] int? Boost=null){  // ↳ Gästetag in Prozent (101 bis 150), fehlt an gewöhnlichen Abenden.
    public decimal Paid=>Local+External;  // ↳ Paid liefert Local+External
    public bool Valid(int day,decimal wallet)=>Day==day-1&&Day>0&&Euro.Valid(Before)&&Euro.Valid(Local)&&  // ↳ Valid liefert Day==day-1&&Day>0&&Euro.Valid(Before…
        Euro.Valid(External)&&Local<=12m&&Valley.GuestRate(Guests)&&Boost is null or (>Valley.GuestDayBase and <=Valley.GuestDayMost)&&  // ↳ Gästeanteil und Gästetag liegen in ihren festen Grenzen.
        External<=Valley.OutsideCap(Guests,Boost??Valley.GuestDayBase)&&  // ↳ Der Lohn von auswärts darf nur um die eigenen Gäste über 39,50 € liegen.
        Before+Paid<=200m&&wallet<=Before+Paid;  // ↳ Der Etat von höchstens 200 € gilt auch mit Gästen.
}  // ↳ Ende von PaySlip
// Gästetag (BP-094.13): Eine Spielleitung, später etwa die KI-Marktlenkung, holt für den Abend eines Tages mehr Gäste
// ins Tal, etwa zu einem Markttag. Der Lohn von auswärts steigt an diesem Abend auf 101 bis 150 % des Lohns mit Gästen.
public sealed record GuestDay(int Day,int Percent,string Cause){  // ↳ Offene Entscheidung für den Abend des Tages Day.
    public bool Valid(int day)=>Day==day&&Percent is >Valley.GuestDayBase and <=Valley.GuestDayMost&&Valley.GuestCause(Cause);  // ↳ Gilt nur am laufenden Tag; die Nacht löscht ihn.
}  // ↳ Ende von GuestDay
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static string Occupation(int id)=>id switch{  // ↳ Occupation liefert den passenden Fall für id
        2=>"Gastronomie",3=>"Mühle",4=>"Café",5=>"Wochenmarkt",_=>""};  // ↳ Für 2 gilt "Gastronomie"
    static readonly decimal[] DailyAllowance=[31.75m,39.50m,27.80m,34.25m];  // ↳ Initialisiert DailyAllowance mit [31.75m,39.50m,27.80m,34.25m]
    // Jeder Rang des Ansehens über „Neuer Hof“ bringt so viele Prozent mehr Lohn von auswärts.
    public const int GuestStep=15;  // ↳ Rang 1 bringt 15 %, Rang 6 (Legende des Tals) 90 %.
    public static int GuestShare(int rank)=>Math.Clamp(rank,0,HonourBook.Ranks.Length-1)*GuestStep;  // ↳ Klassischer Gästeanteil eines Rangs in Prozent.
    public static int MostGuests=>GuestShare(HonourBook.Ranks.Length-1)+ProjectMost("gaeste");  // ↳ Größter Anteil überhaupt samt Gästezimmern (BP-088.05), Grenze für Lohnzettel und Haushaltsbuch.
    public static bool GuestRate(int guests)=>guests>=0&&guests<=MostGuests;  // ↳ Ein Anteil außerhalb von 0 bis 100 % ist ungültig.
    // Höchster Anteil, den ein geladener Lohnzettel beim heutigen Rang tragen darf. Ansehen sinkt nie, deshalb
    // genügt der Rang beim Laden als obere Grenze. Eine spätere Marktlenkung erweitert den Rahmen nur hier.
    public static int GuestCeiling(int rank)=>GuestShare(rank);  // ↳ Heute gleich dem klassischen Anteil des Rangs.
    // Rang, den die Hofchronik belegt: eingetragene Auszeichnungen und die Stufen, die der nächste Abgleich sofort
    // nachträgt, wie bei Spielständen aus Versionen mit kleinerem Katalog. Liest nur und legt keine Hofchronik an.
    internal static int ProvenRank(State s){  // ↳ Grundlage der Ladeprüfung für den Gästeanteil.
        if(s.Chronicle is not {} book)return 0;  // ↳ Ohne Hofchronik gab es noch keinen Abend mit Gästen.
        int points=0;Dictionary<string,int> earned=[];  // ↳ Ansehen und Zahl der Stufen je Wertung.
        foreach(var h in book.Honours){  // ↳ Die Hofchronik ist zu diesem Zeitpunkt geprüft.
            var def=HonourBook.ById[h.Id];points+=def.Points;earned[def.Track.Key]=earned.GetValueOrDefault(def.Track.Key)+1;  // ↳ Zählt eingetragene Stufen.
        }  // ↳ Ende der Einträge
        foreach(var (key,tiers) in HonourBook.ByTrack){  // ↳ Stufen, die Chronicle.Award jetzt nachtragen würde.
            int have=earned.GetValueOrDefault(key);  // ↳ Bereits eingetragene Stufen dieser Wertung.
            if(have>=tiers.Length)continue;  // ↳ Wertung vollständig.
            decimal value=Chronicle.Measure(s,key);  // ↳ Heutiger Beleg aus Hofbuch und Büchern.
            for(int i=have;i<tiers.Length&&value>=tiers[i].Need;i++)points+=tiers[i].Points;  // ↳ Wie Award, ohne einzutragen.
        }  // ↳ Ende der Wertungen
        return HonourBook.Rank(points);  // ↳ Rang aus dem belegten Ansehen.
    }  // ↳ Ende von ProvenRank
    // Gästeanteil des heutigen Abends. Klassisch folgt er dem Rang. Eine Marktlenkung (etwa das lokale Modell) darf
    // hier später innerhalb von 0 bis GuestCeiling wählen; Buchung, Haushaltsbuch und Ladeprüfung bleiben gleich.
    public int GuestsTonight=>GuestShare(Standing().Rank)+ProjectEffect("gaeste");  // ↳ Liest nur die Auszeichnungen und die Gästezimmer (BP-088.05) und ändert den Hof nicht.
    // Satz für die Hofchronik: was der erreichte Rang den Haushalten bringt, vor dem ersten Rang ein Ausblick.
    public static string GuestText(int rank)=>GuestShare(rank) is >0 and var guests  // ↳ Höchstens zwei Zeilen in der linken Spalte, siehe HonourMisfit.
        ?$"Gäste im Tal: Die Haushalte verdienen von auswärts {guests} % mehr."  // ↳ Nennt den Anteil des erreichten Rangs.
        :$"Ab {HonourBook.Ranks[1].Title} kommen Gäste ins Tal. Die Haushalte verdienen dann mehr.";  // ↳ Ausblick für einen neuen Hof.
    // Grenzen eines Gästetags in Prozent des Lohns von auswärts mit Gästen. 100 % heißt: kein Gästetag.
    public const int GuestDayBase=100,GuestDayMost=150;  // ↳ Feste Grenzen für jede Spielleitung, auch für das lokale Modell.
    public int GuestDayTonight=>S.GuestDay is {} g&&g.Day==F.Day?g.Percent:GuestDayBase;  // ↳ Anhebung für den heutigen Abend, ohne Gästetag 100 %.
    // Anlass eines Gästetags, etwa „Markttag“: kurz, ohne Rand, Steuerzeichen und Trennzeichen der Meldungen.
    public static bool GuestCause(string? cause)=>cause is {Length:>0 and <=24}&&cause.Trim()==cause&&  // ↳ Passt in die Erklärung im Haushaltsbuch.
        !cause.Any(c=>char.IsControl(c)||c is '·' or '|');  // ↳ Hält Meldungen und Registerzeilen trennbar.
    // Schnittstelle für eine Spielleitung: hebt den Lohn von auswärts für den heutigen Abend auf 101 bis 150 %.
    // 100 nimmt die Anhebung zurück. Die Nacht wendet sie einmal an, hält sie im Lohnzettel fest und löscht sie.
    public Result SetGuestDay(int percent,string cause){  // ↳ Ändert nur den Abend des laufenden Tages.
        if(percent is <GuestDayBase or >GuestDayMost)return No($"Ein Gästetag liegt zwischen {GuestDayBase} und {GuestDayMost} %.");  // ↳ Feste Grenzen.
        if(percent>GuestDayBase&&!GuestCause(cause))return No("Ein Gästetag braucht einen kurzen Anlass.");  // ↳ Der Anlass erscheint im Haushaltsbuch.
        S.GuestDay=percent==GuestDayBase?null:new(F.Day,percent,cause);  // ↳ Ohne Anhebung bleibt der Spielstand wie zuvor.
        Revision++;  // ↳ Fenster lesen den neuen Stand.
        return Yes(percent==GuestDayBase?"Kein Gästetag":$"Gästetag · {cause} · Lohn von auswärts heute Abend {percent} %");  // ↳ Bestätigt die Entscheidung.
    }  // ↳ Ende von SetGuestDay
    // Tageslohn von auswärts eines Haushalts mit Gästen und Gästetag, auf den Cent gerundet.
    static decimal OutsidePay(int id,int guests,int boost)=>Euro.Round(DailyAllowance[id-2]*(100+guests)*boost/10000);  // ↳ 31,75 € mit 15 % ergeben 36,51 €.
    public static decimal OutsideCap(int guests,int boost=GuestDayBase)=>Euro.Round(39.50m*(100+guests)*boost/10000);  // ↳ Höchster Tageslohn von auswärts (Mühle) bei diesen Gästen.
    public static PaySlip Income(int id,int day,decimal balance,decimal construction,int guests=0,int boost=GuestDayBase){  // ↳ Ohne Angaben gilt der Lohn wie bisher.
        if(id is <2 or >5||day<1||!Euro.Valid(balance)||balance>200||!Euro.Valid(construction)||!GuestRate(guests)||  // ↳ Lehnt ungültige Haushalte, Tage, Beträge und Gästeanteile ab.
           boost is <GuestDayBase or >GuestDayMost)  // ↳ Auch ein Gästetag bleibt in seinen Grenzen.
            throw new ArgumentOutOfRangeException();  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab
        decimal room=200m-balance;  // ↳ Initialisiert room mit 200m-balance
        decimal local=Math.Min(room,Math.Min(12m,decimal.Floor(construction*5m)/100m));  // ↳ Initialisiert local mit den kleineren Wert aus (room,Math.Min(12m,decimal.Floor…
        // Stagger the two rest days. Only spendable pay enters the €200 shopping envelope.
        decimal external=(day+id)%7<5?Math.Min(room-local,OutsidePay(id,guests,boost)):0;  // ↳ An Ruhetagen bringen auch Gäste keinen Lohn; der Etat begrenzt weiter.
        return new(day,balance,local,external,guests,boost==GuestDayBase?null:boost);  // ↳ Der Lohnzettel hält Gästeanteil und Gästetag fest.
    }  // ↳ Ende von Income
    void FundHouseholds(Report day){  // ↳ Definiert die Aktion FundHouseholds
        decimal construction=day.Log.Expense.GetValueOrDefault(ConstructionAccount);  // ↳ Initialisiert construction mit day.Log.Expense.GetValueOrDefault…
        int guests=GuestsTonight;  // ↳ Rang vor den Auszeichnungen dieser Nacht, die ChronicleNight erst danach einträgt.
        int boost=S.GuestDay is {} g&&g.Day==day.Day?g.Percent:GuestDayBase;  // ↳ Ein Gästetag gilt nur am Abend des Tages, an dem er beschlossen wurde.
        S.GuestDay=null;  // ↳ Die Nacht verbraucht den Gästetag; der Lohnzettel hält ihn fest.
        foreach(var a in Buyers){  // ↳ Verarbeitet jedes a aus Buyers
            a.LastPay=Income(a.Id,day.Day,a.Wallet,construction,guests,boost);  // ↳ Alle vier Haushalte erhalten dieselben Gäste.
            Earn(a,a.LastPay);  // ↳ Ruft Earn auf
        }  // ↳ Ende von Schleife über Buyers
    }  // ↳ Ende von FundHouseholds
}  // ↳ Ende von Valley
