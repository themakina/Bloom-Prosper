namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.06 · Nachbarorte erinnern sich an den Hof. Jeder erkundete Ort der Landkarte, Dorf oder Kleinstadt, merkt sich als
// Ganzes, wie die Handelsgänge des Hofs liefen: der erste Besuch, ein erfüllter Wunsch der Woche, ein Gang zum Markttag, ein
// zweiter Gang binnen einer Woche, drei Waren auf einmal und beste Güte freuen die Leute, Ware kurz vor dem Verderb und vier
// Wochen ohne Besuch ärgern sie. Das Wissen steht im gemeinsamen Gedächtnis (PeopleMemory.cs, BP-083.05) im Kreis „dorf“ mit
// dem Gebiet des Orts als Kennung, mit denselben Gewichten, Halbwertszeiten und Grenzen wie bei den Haushalten. Die Haltung
// eines Orts ändert dort den Preis jedes Stücks um höchstens sechs Prozent in jede Richtung, nach derselben Regel wie
// MemoryPoints an der Haustür, und gilt wie dort ab dem Morgen nach dem Gang. Eine Erinnerung entsteht nur nach der Buchung
// in FinishTown. Höfe ohne Dorfleben (VillageLife) erinnern nichts und zahlen in den Orten wie bisher.
public sealed partial class Valley  // ↳ Erweitert das Tal um das Gedächtnis der Nachbarorte.
{  // ↳ Beginn von Valley
    public const int TownWeek=7,TownAway=28;  // ↳ Wiederkommen binnen einer Woche zählt als Stammgast, ab vier Wochen Pause wundern sich die Leute.

    // Haltung eines Orts heute, −50 bis +50, über den Tag gleich.
    public int TownAttitude(Township town)=>Disposition(TownCircle,town.Id);  // ↳ Summe der wirksamen Erinnerungen.
    // Hat der Ort mindestens eine Erinnerung an den Hof?
    public bool TownRemembers(Township town)=>MemoryOn&&Track(TownCircle,town.Id) is {Notes.Count:>0};  // ↳ Auch noch nicht wirksame von heute.
    // Erinnerungen eines Orts für Fenster und Proben, neueste zuerst, mit heutiger Stärke.
    public IReadOnlyList<MemoryLine> TownRecollections(Township town)=>Lines(TownCircle,town.Id);  // ↳ Gleiche Aufbereitung wie bei den Haushalten.

    // Prozentpunkte auf den Preis jedes Stücks im Ort: je sechs Punkte Haltung einer, dazu je drei Punkte aus Erinnerungen
    // an genau diese Ware einer, höchstens vier. Zusammen höchstens sechs in jede Richtung. Dieselbe Rechnung wie
    // MemoryPoints für die Haushalte, nur mit dem Wissen des Orts.
    public int TownPoints(Township town,string k){  // ↳ Wirkung der Erinnerungen eines Orts auf eine Ware.
        if(!MemoryOn||Track(TownCircle,town.Id) is not {} t)return 0;  // ↳ Ohne Erinnerung kein Anteil.
        long ware=0;foreach(var n in t.Notes)if(n.Ware==k&&Effective(n,F.Day))ware+=Strength(n,F.Day);  // ↳ Nur wirksame Erinnerungen an genau diese Ware.
        int general=TownAttitude(town)/MemoryGeneral,special=(int)Math.Clamp(Points(ware)/MemoryWare,-4,4);  // ↳ Zur Null hin gerundet, kleine Erinnerungen bewegen keinen Preis.
        return Math.Clamp(general+special,-MemoryLimit,MemoryLimit);  // ↳ Feste Grenze für jeden Ort.
    }  // ↳ Ende von TownPoints
    // Faktor auf den Stückpreis im Ort aus TownPoints, 0,94 bis 1,06.
    internal decimal TownFavour(Township town,string k)=>1+TownPoints(town,k)/100m;  // ↳ Für TownUnit, vor Güte und Centrundung.

    // Wirkung in Worten für die Dorfansicht, leer ohne Erinnerung: allgemeiner Anteil und die Ware mit eigener Wirkung.
    public string TownEffect(Township town){  // ↳ Etwa „Preise +3 %   ·   Eier +5 %“.
        if(!TownRemembers(town))return "";  // ↳ Ohne Erinnerung kein Satz.
        int general=TownAttitude(town)/MemoryGeneral;  // ↳ Wie in TownPoints.
        var wares=TownRecollections(town).Where(x=>x.Active&&x.Ware!=null).Select(x=>x.Ware!).Distinct().ToArray();  // ↳ Waren mit wirksamer Erinnerung.
        string? ware=wares.Where(k=>TownPoints(town,k)!=Math.Clamp(general,-MemoryLimit,MemoryLimit))  // ↳ Nur Waren mit eigener Wirkung.
            .OrderByDescending(k=>Math.Abs(TownPoints(town,k)-general)).ThenBy(k=>k,StringComparer.Ordinal).FirstOrDefault();  // ↳ Die deutlichste zuerst.
        List<string> parts=[];  // ↳ Teilsätze.
        if(general!=0||ware==null)parts.Add($"Preise {Signed(Math.Clamp(general,-MemoryLimit,MemoryLimit))} %");  // ↳ Wirkung auf alle Waren, ohne eigene Ware auch ±0.
        if(ware!=null)parts.Add($"{WareName(ware)} {Signed(TownPoints(town,ware))} %");  // ↳ Wirkung auf die Ware mit eigener Erinnerung.
        return string.Join("   ·   ",parts);  // ↳ Ein Satz für die Zeile.
    }  // ↳ Ende von TownEffect

    // Wer im Ort über die stärkste wirksame Erinnerung spricht, und was: bei einer Ware die Person des ersten Ladens, der
    // ihre Gruppe kauft, sonst die Person des ersten Ladens. Null ohne wirksame Erinnerung.
    public (Townsfolk Person,string Saying,string Line)? TownVoice(Township town){  // ↳ Für Dorfansicht und Probe.
        if(Strongest(TownCircle,town.Id) is not {} n)return null;  // ↳ Erst ab dem Morgen nach dem ersten Gang.
        string? group=n.Ware is {} k?Townships.Group(k):null;  // ↳ Gruppe der erinnerten Ware.
        int shop=group==null?-1:Array.FindIndex(town.Shops,s=>s.Wants.Contains(group));  // ↳ Laden, der diese Gruppe kauft.
        return (town.People[Math.Max(0,shop)],Saying(n),MemoryText(n));  // ↳ Person, Satz und Zeile der Übersicht.
    }  // ↳ Ende von TownVoice

    // Anlässe eines abgerechneten Handelsgangs. Aufruf aus FinishTown nach Buchung, Beleg und Buch. first ist der erste Besuch,
    // before der Tag des vorigen Besuchs oder 0, wished ein erfüllter Wunsch, lines die verkauften Posten mit ihren Chargen.
    void MemorizeTown(Township town,int day,int before,bool wished,IReadOnlyList<(string K,int Q,int N,int Until)> lines){  // ↳ Nur Höfe mit Dorfleben.
        if(!MemoryOn)return;  // ↳ Ältere Höfe wie bisher.
        void Note(string kind,string? ware=null)=>Memorize(TownCircle,town.Id,kind,ware);  // ↳ Einziger Weg ins Gedächtnis.
        if(before==0)Note("erstbesuch");  // ↳ Zum ersten Mal Ware gebracht.
        else if(day-before>=TownAway)Note("lange_fort");  // ↳ Vier Wochen oder länger nicht da.
        else if(day-before<=TownWeek)Note("stammgast");  // ↳ Binnen einer Woche wiedergekommen.
        if(wished)Note("wunschwoche");  // ↳ Wunsch der Woche erfüllt (BP-012.04).
        if(TownMarket(town,day))Note("markttag");  // ↳ Am Markttag des Orts.
        if(lines.Select(l=>l.K).Distinct().Count()>=Townships.Wares)Note("vielfalt");  // ↳ Drei verschiedene Waren.
        foreach(var ware in lines.GroupBy(l=>l.K).OrderBy(g=>g.Key,StringComparer.Ordinal)){  // ↳ Je Ware in fester Reihenfolge.
            if(ware.Any(l=>l.Until-day<=StaleDays))Note("knapp",ware.Key);  // ↳ Mindestens ein Stück hielt nach dem Verkauf höchstens noch einen Tag.
            else if(ware.Where(l=>l.Q==2).Sum(l=>l.N)*2>=ware.Sum(l=>l.N))Note("spitzenware",ware.Key);  // ↳ Mindestens die Hälfte in Premiumgüte, frische Ware vorausgesetzt.
        }  // ↳ Ende der Waren
    }  // ↳ Ende von MemorizeTown
}  // ↳ Ende von Valley
