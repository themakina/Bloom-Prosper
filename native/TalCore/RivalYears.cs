using Bloom;  // ↳ Geldbeträge, Medaillen und Spielkern.
namespace Tal;  // ↳ Ordnet den Jahresvergleich dem Tal zu.

// BP-086.04 · Höfe des Tals im Jahresvergleich. Am ersten Morgen eines neuen Jahres schreiben die Nachbarhöfe ihren
// Jahresstand (RivalFirm.Years), auch wenn sie gerade angehalten sind. Am selben Morgen hält dein Hof aus seinen
// Tagesberichten Umsatz, Ergebnis und verkaufte Feldfrüchte des abgelaufenen Jahres fest (HomeYear). Der Talbote
// vergleicht in der ersten Woche des neuen Jahres die vier Höfe nach Umsatz, Ergebnis, Stück und Marktanteil, dein Hof
// zeigt dazu seine Medaillen der Dorfschau und sein Ansehen am Jahresende. Alle Zahlen stammen aus gespeicherten Ständen,
// nie aus Schätzungen. Der Vergleich ändert weder Preise noch Kassen, Felder oder Pläne.

// Dein Hof in einem abgeschlossenen Jahr: Umsatz aus Markt, Direktverkauf und Lieferungen, Ergebnis aus allen Einnahmen
// und Ausgaben wie auf der Jahresseite der Hofchronik und verkaufte Feldfrüchte in Stück wie bei den Marktanteilen.
public sealed record HomeYear(int Year,decimal Sales,decimal Result,long Crops);  // ↳ Gespeichert in IntelligenceBook.HomeYears.

// Ein Hof im Jahresvergleich, nur für Talbote, Hofpost und Proben, nie gespeichert. Farm -1 ist dein Hof.
public sealed record YearRun(int Farm,string Name,decimal Sales,decimal Result,long Units,int Share);  // ↳ Umsatz, Ergebnis, Stück und Anteil in Prozent.

// Der Vergleich eines Jahres: vier Höfe nach Umsatz geordnet, dazu Medaillen und Ansehen deines Hofs am Jahresende mit
// den Punkten aus allen Auszeichnungen bis zum letzten Tag des Jahres und dem Titel dazu wie in der Hofchronik.
public sealed record YearRace(int Year,int From,int To,YearRun[] Runs,MedalCount Medals,int Points,string Standing)  // ↳ From und To sind erster und letzter Tag.
{  // ↳ Beginn von YearRace
    public YearRun Home=>Runs.First(r=>r.Farm<0);  // ↳ Dein Hof steht immer im Vergleich.
    public int SalesPlace(int farm)=>Array.FindIndex(Runs,r=>r.Farm==farm)+1;  // ↳ Die Reihenfolge ist schon die Rangfolge beim Umsatz.
    // Platz beim Ergebnis: höheres Ergebnis zuerst, bei Gleichstand dein Hof und dann die Nachbarhöfe in fester Folge.
    public int ResultPlace(int farm)=>Array.FindIndex(Runs.OrderByDescending(r=>r.Result).ThenBy(r=>r.Farm).ToArray(),r=>r.Farm==farm)+1;  // ↳ 1 bis 4.
}  // ↳ Ende von YearRace

public sealed partial class Valley  // ↳ Erweitert das Tal um den Jahresvergleich.
{  // ↳ Beginn von Valley
    // Tage, an denen der Talbote den Vergleich des abgelaufenen Jahres als eigene Zeile druckt.
    public const int RaceDays=7;  // ↳ Die erste Woche des neuen Jahres.
    static int FirstDayOf(Farm f,int year)=>(year-1)*4*f.Options.Length+1;  // ↳ Erster Tag eines Jahres wie Chronicle.YearOf.

    // Zahlen deines Hofs für ein abgeschlossenes Jahr aus den Tagesberichten, null, solange das Jahr läuft oder ein Tag
    // fehlt. Dieselbe Zählung wie Chronicle.Page, damit Ergebnis und Jahresseite der Hofchronik übereinstimmen.
    internal static HomeYear? HomeYearOf(Farm f,int year){  // ↳ Für den Morgen und die Ladeprüfung.
        int span=4*f.Options.Length,first=FirstDayOf(f,year),oldest=f.Day-f.Reports.Count;  // ↳ Jahreslänge, erster Tag und ältester Bericht.
        if(year<1||first<oldest||year*span>=f.Day)return null;  // ↳ Laufendes Jahr oder zu alte Tage.
        decimal sales=0,result=0;long crops=0;  // ↳ Summen des Jahres.
        foreach(var r in f.Reports.Skip(first-oldest).Take(span)){  // ↳ Jeder Tag des Jahres genau einmal.
            foreach(string account in SalesAccounts)sales+=r.Log.Income.GetValueOrDefault(account);  // ↳ Markt, Direktverkauf und Lieferungen wie in der Betriebsrechnung.
            result+=r.Plus-r.Minus;  // ↳ Alle Einnahmen minus alle Ausgaben wie die Jahresseite.
            foreach(var (k,n) in r.Log.Sales)if(n>0&&Content.Crop(k))crops+=n;  // ↳ Nur Feldfrüchte, wie sie die Nachbarhöfe anbieten.
        }  // ↳ Ende der Tage
        return new(year,sales,result,crops);  // ↳ Unveränderlicher Jahresstand.
    }  // ↳ Ende von HomeYearOf

    // Am Morgen nach den Jahresständen der Nachbarhöfe: Jahresstand deines Hofs für das abgelaufene Jahr, sobald alle drei
    // Betriebsbücher in diesem Jahr bestanden. Ältere Höfe holen ihn nach, solange die Tagesberichte das Jahr noch tragen.
    void HomeYearMorning(List<NeighbourFarm> farms){  // ↳ Läuft auch bei angehaltenen Nachbarhöfen.
        if(farms.Any(x=>x.Firm==null)||S.Intelligence is not {} book)return;  // ↳ Ohne Betriebsbücher gibt es keinen Vergleich.
        int year=Chronicle.YearOf(F,F.Day)-1;  // ↳ Das gerade abgeschlossene Jahr.
        if(year<Chronicle.YearOf(F,farms[0].Firm!.Since)||book.HomeYears?.Any(h=>h.Year>=year)==true||HomeYearOf(F,year) is not {} home)return;  // ↳ Schon festgehalten oder Tage fehlen.
        var years=book.HomeYears??=[];years.Add(home);  // ↳ Neuester Stand zuletzt.
        if(years.Count>RivalFirm.YearMarks-1)years.RemoveAt(0);  // ↳ Höchstens so viele Jahre, wie die Jahresstände der Nachbarhöfe vergleichen können.
        if(Race(year) is {} race)AddNotice(RaceNotice(race),BulletinKind.Market);  // ↳ Einmal im Jahr eine neue Meldung in der Hofpost.
    }  // ↳ Ende von HomeYearMorning

    // Vergleich eines abgeschlossenen Jahres, null ohne vollständige Stände. Die Nachbarhöfe zählen von ihrem Jahresstand
    // am ersten Morgen des Jahres bis zum ersten Morgen des Folgejahres. Ein Betriebsbuch, das mitten im Jahr begann, zählt
    // nur, wenn der Hof vorher nichts geliefert und kein Saatgut gekauft hatte, sonst fehlte ein Teil seines Jahres.
    public YearRace? Race(int year){  // ↳ Liest nur und ändert nichts.
        if(S.Intelligence is not {Farms:{Count:NeighbourFarm.Count} farms,HomeYears:{} homes}||homes.Find(h=>h.Year==year) is not {} home)return null;  // ↳ Dein Jahresstand fehlt.
        int first=FirstDayOf(F,year),next=FirstDayOf(F,year+1);  // ↳ Erster Tag des Jahres und des Folgejahres.
        var runs=new List<YearRun>{new(-1,"Dein Hof",home.Sales,home.Result,home.Crops,0)};  // ↳ Dein Hof zuerst, der Anteil folgt.
        foreach(var farm in farms){  // ↳ Feste Reihenfolge der drei Höfe.
            if(farm.Firm is not {} firm)return null;  // ↳ Ohne Betriebsbuch kein Vergleich.
            int i=firm.Years.FindIndex(m=>Chronicle.YearOf(F,m.Day)==year);  // ↳ Jahresstand dieses Jahres.
            if(i<0||i+1>=firm.Years.Count||firm.Years[i+1].Day!=next)return null;  // ↳ Beide Stände müssen gespeichert sein.
            RivalMark a=firm.Years[i],b=firm.Years[i+1];  // ↳ Anfang und Ende des Jahres.
            if(a.Day!=first&&(a.Day!=firm.Since||a!=new RivalMark(a.Day,0,0,0,0)))return null;  // ↳ Nur eine Anlage ohne frühere Lieferungen ersetzt den Jahresanfang.
            runs.Add(new(farm.Id,EstateName(farm.Id),b.Earned-a.Earned,b.Result-a.Result,b.Units-a.Units,0));  // ↳ Regionalmarkt und Hoftor des Jahres.
        }  // ↳ Ende der Höfe
        int[] shares=new RivalShare(first,next,home.Crops,runs.Skip(1).Select(r=>r.Units).ToArray()).Percents();  // ↳ Dieselbe Rundung wie die Wochenanteile.
        var ranked=runs.Select((r,n)=>r with{Share=shares[n]}).OrderByDescending(r=>r.Sales).ThenByDescending(r=>r.Result).ThenBy(r=>r.Farm).ToArray();  // ↳ Höchster Umsatz zuerst, dann Ergebnis, dann dein Hof.
        var shows=S.Chronicle?.Judged.Where(e=>e.Day>=first&&e.Day<next).Select(e=>ShowBook.Score(e).Medal).ToArray()??[];  // ↳ Wertungen der Dorfschauen dieses Jahres.
        var medals=new MedalCount(shows.Count(m=>m==3),shows.Count(m=>m==2),shows.Count(m=>m==1),shows.Length);  // ↳ Gold, Silber, Bronze und Teilnahmen.
        int points=S.Chronicle?.Honours.Where(h=>h.Day<next).Sum(h=>HonourBook.ById[h.Id].Points)??0;  // ↳ Ansehen aus den Auszeichnungen bis zum Jahresende.
        return new(year,first,next-1,ranked,medals,points,HonourBook.Ranks[HonourBook.Rank(points)].Title);  // ↳ Punkte und Titel wie in der Hofchronik.
    }  // ↳ Ende von Race

    // Jahre mit vollständigem Vergleich, ältestes zuerst, höchstens drei.
    public IReadOnlyList<int> RaceYears=>S.Intelligence?.HomeYears?.Select(h=>h.Year).Where(y=>Race(y)!=null).ToArray()??[];  // ↳ Für den Talboten und die Hofsuche.

    // Zeile im Talboten in der ersten Woche des neuen Jahres: Kopf als Verweis zum Vergleich, darunter deine Plätze.
    public (string Head,string Detail) YearHeadline(){  // ↳ Leer an allen anderen Tagen.
        int year=Chronicle.YearOf(F,F.Day)-1;  // ↳ Das abgeschlossene Jahr.
        if(year<1||F.Day-FirstDayOf(F,year+1)>=RaceDays||Race(year) is not {} race)return ("","");  // ↳ Nur in der ersten Woche und mit vollständigem Vergleich.
        return ($"Jahresvergleich · Jahr {year}",RaceDetail(race));  // ↳ Kopf und zweite Zeile.
    }  // ↳ Ende von YearHeadline
    public string YearLine()=>YearHeadline() is {Head.Length:>0} line?$"{line.Head} {line.Detail}":"";  // ↳ Kopf und zweite Zeile mit Leerzeichen wie die Zeile zum Dorfleben.
    // Zweite Zeile im Talboten: deine Plätze beim Umsatz und beim Ergebnis unter den vier Höfen.
    public static string RaceDetail(YearRace r)=>$"Dein Hof: Umsatz Platz {r.SalesPlace(-1)}, Ergebnis Platz {r.ResultPlace(-1)}";  // ↳ Eine Zeile in der Breite des Talboten.
    // Meldung der Hofpost am ersten Morgen des neuen Jahres.
    public static string RaceNotice(YearRace r){  // ↳ Nennt deine Plätze und den Hof mit dem höchsten Umsatz.
        var lead=r.Runs[0];  // ↳ Höchster Umsatz.
        return $"Jahresvergleich im Talboten · Jahr {r.Year}: Dein Hof liegt beim Umsatz auf Platz {r.SalesPlace(-1)} und beim Ergebnis auf Platz {r.ResultPlace(-1)} von 4. "+  // ↳ Deine Plätze.
            $"Vorn beim Umsatz: {(lead.Farm<0?"dein Hof":lead.Name)} mit {Euro.Show(lead.Sales)}.";  // ↳ Wer das Jahr anführt.
    }  // ↳ Ende von RaceNotice
    // Erklärung ohne vollständigen Vergleich, für die Seite im Talboten.
    public string RaceNote(){  // ↳ Ein bis zwei Sätze.
        if(Neighbours.Count==0||Neighbours.Any(f=>f.Firm==null))return "Den Jahresvergleich druckt der Talbote, sobald die Nachbarhöfe mit der Börse im Tal wirtschaften.";  // ↳ Weg über die Börse.
        int now=Chronicle.YearOf(F,F.Day),first=Neighbours.Max(f=>FirstRaceYear(f.Firm!))+1;  // ↳ Laufendes Jahr und Jahr des ersten Vergleichs, das alle drei Betriebsbücher tragen.
        return first>now?$"Der Talbote vergleicht die Höfe am ersten Morgen jedes neuen Jahres, zum ersten Mal am ersten Morgen von Jahr {first}.":  // ↳ Noch vor dem ersten vollständigen Jahr.
            $"Für Jahr {now-1} fehlen vollständige Stände. Der nächste Vergleich erscheint am ersten Morgen von Jahr {now+1}.";  // ↳ Ältere Höfe, deren Tagesberichte das Jahr nicht mehr tragen.
    }  // ↳ Ende von RaceNote
    // Erstes Jahr, das ein Betriebsbuch vollständig vergleichen kann: das Jahr der Anlage, wenn sie am Jahresanfang oder
    // ohne frühere Lieferungen begann, sonst das Folgejahr.
    int FirstRaceYear(RivalFirm firm){  // ↳ Für die Erklärung.
        int year=Chronicle.YearOf(F,firm.Since);  // ↳ Jahr der Anlage.
        return firm.Since==FirstDayOf(F,year)||firm.Years[0] is {Units:0,Earned:0,Spent:0,Costs:0}&&firm.Years[0].Day==firm.Since?year:year+1;  // ↳ Vollständig oder erst ab dem Folgejahr.
    }  // ↳ Ende von FirstRaceYear

    // Ladeprüfung: Jahre aufsteigend, nur mit Betriebsbüchern und nach deren Anlage, höchstens drei. Liegen alle Tage des
    // Jahres noch vor, stimmen die Zahlen genau, sonst passen sie zur Jahresseite der Hofchronik.
    internal static bool HomeYearsValid(List<HomeYear> years,State s){  // ↳ Teil von IntelligenceBook.Valid.
        var f=s.Farm;  // ↳ Tagesberichte und Kalender.
        if(years.Count is <1 or >RivalFirm.YearMarks-1||s.Intelligence?.Farms is not {} farms||farms.Any(x=>x.Firm==null))return false;  // ↳ Nur neben den Betriebsbüchern.
        int last=0,since=Chronicle.YearOf(f,farms[0].Firm!.Since),now=Chronicle.YearOf(f,f.Day);  // ↳ Vorheriges Jahr, Jahr der Anlage und laufendes Jahr.
        foreach(var h in years){  // ↳ Ältestes zuerst.
            if(h==null||h.Year<=last||h.Year<since||h.Year>=now||!Euro.Valid(h.Sales)||!Euro.Valid(Math.Abs(h.Result))||h.Crops is <0 or >1_000_000_000)return false;  // ↳ Jahr, Beträge in Cent und Stück.
            last=h.Year;  // ↳ Weiter zum nächsten Jahr.
            if(HomeYearOf(f,h.Year) is {} exact&&exact!=h)return false;  // ↳ Genau aus den Tagesberichten, solange sie vorliegen.
            if(s.Chronicle?.Years.Find(p=>p.Year==h.Year) is {} page&&(h.Result!=page.Result||h.Sales>page.Income||h.Crops>page.Sold))return false;  // ↳ Passend zur Jahresseite.
        }  // ↳ Ende der Jahre
        return true;  // ↳ Gültig.
    }  // ↳ Ende von HomeYearsValid
}  // ↳ Ende von Valley
