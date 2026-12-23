using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Nutzt Ergebnisse und den Katalog des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet den Dorfkalender dem Tal zu.

// BP-088.01 · Dorfkalender mit Jahreszeitenfesten. BP-088.02 · Ereignisse für die Spielleitung.
// Auf Höfen mit dem neuen Dorfplatz (Valley.NewFarm, Ortsanlage 2) feiert das Dorf am letzten Tag jeder Jahreszeit,
// dem Tag der Dorfschau, ein festes Jahreszeitenfest. Dazwischen gibt es wählbare Ereignisse: Markttag und Wanderhändler.
// Wann ein wählbares Ereignis stattfindet, entscheidet eine Spielleitung über EventCandidates und ScheduleEvent. Ohne
// Spielleitung plant der Dorfrat jeden Morgen mit einer festen Regel vier Tage voraus. Ein Ereignis wirkt nur über
// vorhandene Wege: Am Ereignistag hebt der Gästetag (BP-094.13) den Lohn der Haushalte von auswärts, die Haushalte
// kommen zu festen Zeiten auf den Platz, Hofpost und Talbote kündigen es an, die gefragten Waren erhalten beim
// Tageswechsel mehr Nachfrage (EventDawn), und EventMarket nennt der Börse denselben Schub. Preise, Börsenkurse und
// Bestände setzt der Dorfkalender nie selbst. Zufall stammt nur aus Mix mit der Weltzahl und einem eigenen Kanal,
// deshalb sehen zwei gleiche Höfe denselben Kalender, und keine andere Ziehung
// verschiebt sich. Höfe aus Valley.Create (Proben, Balance-Messung) bleiben ohne Dorfleben.
// BP-088.04 · Termine im Freien weichen dem Regen aus: Sagt der Wetterbericht für den ersten Tag eines Markttags Regen
// an, verlegt das Dorf ihn am Vorabend einmal auf den nächsten möglichen Tag (ShelterEvents).
// BP-088.07 · Jahreszeitenfeste folgen dem Hof und dem Wetter: Am Vorabend des Schautags legt das Dorf die Form des
// Fests fest (VillageMorning, FeastOutlook in VillageFeasts.cs) und hält sie im Dorfkalender (VillageEventBook.Feasts).
// Hat der Hof in der Jahreszeit mindestens FeastPlenty Stück verkauft, wird das Fest groß: mehr Gäste, eine Ware mehr mit
// mehr Nachfrage und eine Festtafel auf dem Platz. Hat ein schwerer Wetterschaden die Jahreszeit getroffen (Hagel,
// Spätfrost, Dürre, Land unter) und hat der Hof das Tal dabei mit FeastRelief Stück versorgt, dankt ihm das Dorf beim Fest
// wie gewohnt. Blieb der Verkauf darunter, feiert das Dorf still: weniger Gäste, eine Ware mit mehr Nachfrage, keine
// Girlanden. Sonst wie gewohnt, dann steht nichts im Spielstand. Art und Name des Fests bleiben, nur die Kennzahlen der
// Art ändern sich (FeastShape), so wirken Gästetag, Börse und Wege der Haushalte unverändert mit.

// Eine Ereignisart im Katalog. Open und Close sind Spielminuten, in denen die Haushalte kommen. Guests ist der Gästetag
// in Prozent, Gap der kleinste Abstand zweier Termine derselben Art, Chance die tägliche Neigung des Dorfrats in
// Prozent. Wares nennt bevorzugte Waren; ohne Angabe kommt jede Saisonware ohne Rezept in Frage. Push ist die
// Nachfrage in Promille je gefragter Ware. Form ist bei Jahreszeitenfesten „gross“, „dank“ oder „still“ (BP-088.07), im
// Katalog und bei einem Fest wie gewohnt leer.
public sealed record VillageEventSpec(string Key,string Kind,string Name,int Days,int Open,int Close,int Guests,int Gap,int Chance,  // ↳ Art, Dauer, Zeiten und Wirkung.
    int[] Seasons,string[] Wares,int Goods,int Push,string Place,string Cause,string Look,string Form="")  // ↳ Jahreszeiten, Waren, Ort, Texte und Form des Fests.
{  // ↳ Beginn von VillageEventSpec
    public bool Fixed=>Kind==Valley.FestivalKind;  // ↳ Jahreszeitenfeste stehen fest im Kalender und sind nicht wählbar.
    public string Where=>Place=="inn"?"am Gasthof":"auf dem Dorfplatz";  // ↳ Ort in Sätzen der Hofpost und des Talboten.
    public string Whither=>Place=="inn"?"zum Gasthof":"auf den Dorfplatz";  // ↳ Ziel in Sätzen wie „kommen auf den Dorfplatz“.
    public string Spot=>Place=="inn"?"Gasthof":"Dorfplatz";  // ↳ Ort als Wort für Kalender und Listen.
    public bool Outdoor=>!Fixed&&Place=="square";  // ↳ Wählbare Termine im Freien, die bei angesagtem Regen ausweichen; Feste und der Gasthof bleiben.
}  // ↳ Ende von VillageEventSpec

// Ein wählbares Ereignis für die Spielleitung: Kennung, Art, Name, erster Tag, Dauer, Anlass und Wirkung in Worten.
public sealed record ValleyEventOption(string Key,string Kind,string Name,int Start,int Days,string Cause,string Effect);  // ↳ Unveränderlicher Vorschlag.

// Nachfrage eines Ereignisses für die Börse: Ware, Schub in Promille, erster Tag, verbleibende Tage einschließlich des
// gefragten Tages und Anlass. Die Börse entscheidet selbst, wie sie den Schub in ihre Kurse aufnimmt.
public sealed record EventPush(string Ware,int Permille,int Start,int Days,string Cause);  // ↳ Unveränderlicher Schub.

// Ein Termin im Dorfkalender, fest oder geplant. By nennt die Herkunft: Jahreszeitenfest, Dorfrat oder Spielleitung.
// From ist der ursprünglich geplante erste Tag, wenn Regen den Termin verschoben hat, sonst 0.
public sealed record ValleyEventDate(VillageEventSpec Spec,int Start,string By,IReadOnlyList<string> Wares,int From=0)  // ↳ Art, erster Tag, Herkunft, gefragte Waren, früherer Tag.
{  // ↳ Beginn von ValleyEventDate
    public bool Moved=>From>0;  // ↳ Wegen Regen verschoben?
    public string Key=>Spec.Key;  // ↳ Kennung der Art.
    public string Name=>Spec.Name;  // ↳ Name für Hofpost, Talbote und Kalender.
    public int End=>Start+Spec.Days-1;  // ↳ Letzter Tag des Termins.
    public bool Covers(int day)=>day>=Start&&day<=End;  // ↳ Liegt der Tag im Termin?
}  // ↳ Ende von ValleyEventDate

// Ein geplanter Termin im Spielstand: Art, erster Tag, Tag der Planung und Herkunft „dorf“ oder „leitung“. From steht
// nur nach einer Verschiebung im Spielstand, ältere und unverschobene Termine bleiben bytegleich.
public sealed record PlannedEvent([property:JsonRequired] string Key,[property:JsonRequired] int Start,  // ↳ Art und erster Tag.
    [property:JsonRequired] int Booked,[property:JsonRequired] string By,  // ↳ Planungstag und Herkunft.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] int From=0);  // ↳ Ursprünglicher erster Tag nach einer Verschiebung wegen Regen, sonst 0.

public sealed partial class VillageEventBook  // ↳ Speicherteil des Dorfkalenders, nur vorhanden, wenn etwas geplant ist, eine Spielleitung plant oder ein Fest seine Form hat.
{  // ↳ Beginn von VillageEventBook
    public List<PlannedEvent> Planned=[];  // ↳ Geplante und kürzlich vergangene Termine, nach erstem Tag geordnet.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Led;  // ↳ Wahr, solange eine Spielleitung plant; der Dorfrat plant dann nicht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<FeastPlan>? Feasts;  // ↳ Formen besonderer Feste nach Schautag geordnet (BP-088.07), fehlt ohne solche, ältere Stände bleiben bytegleich.
    [JsonIgnore] internal bool Empty=>Planned.Count==0&&!Led&&Feasts==null;  // ↳ Ohne Inhalt bleibt kein Speicherteil.

    // Prüft den Speicherteil beim Laden und Speichern. Feste mit dem Schautag vergleicht die Prüfung nicht: Die Länge
    // der Jahreszeit bleibt im Tal fest, und ein solcher Fehler könnte nur aus einer Handänderung stammen. Die Formen der
    // Feste prüft sie gegen die Länge der Jahreszeit: nur Schautage, höchstens bis morgen, stimmig mit Verkauf und Wetter.
    internal bool Valid(int day,int length)  // ↳ Tag des Hofs und Tage je Jahreszeit zum Zeitpunkt der Prüfung.
    {  // ↳ Beginn von Valid
        if(!FeastsValid(day,length))return false;  // ↳ Formen der Feste zuerst (BP-088.07).
        if(Planned==null||Planned.Count>Valley.MostEvents)return false;  // ↳ Liste vorhanden und begrenzt.
        int previousEnd=int.MinValue;  // ↳ Letzter Tag des vorigen Termins samt freiem Tag danach.
        var last=new Dictionary<string,int>();  // ↳ Letzter Beginn je Art für den Mindestabstand.
        foreach(var p in Planned){  // ↳ Prüft jeden Termin.
            if(p==null||Valley.EventSpec(p.Key) is not {Fixed:false} spec||p.By is not ("dorf" or "leitung"))return false;  // ↳ Nur wählbare Arten und bekannte Herkunft.
            int first=p.From>0?p.From:p.Start;  // ↳ Ursprünglich geplanter erster Tag.
            if(p.Booked<1||p.Booked>day||first<p.Booked+Valley.EventLead||first>p.Booked+Valley.EventHorizon)return false;  // ↳ Geplant im erlaubten Vorlauf.
            if(p.From>0&&(!spec.Outdoor||p.From-1>day||p.Start<p.From+1||p.Start>p.From-1+Valley.EventHorizon))return false;  // ↳ Verschoben nur im Freien, am Vorabend und nach den Regeln der Planung.
            if(p.Start+spec.Days-1<day-Valley.EventMemory)return false;  // ↳ Alte Termine räumt der Morgen ab.
            if(p.Start<=previousEnd+1)return false;  // ↳ Aufsteigend, ohne Überschneidung und mit einem freien Tag dazwischen.
            if(last.TryGetValue(p.Key,out int before)&&p.Start-before<spec.Gap)return false;  // ↳ Mindestabstand derselben Art.
            last[p.Key]=p.Start;previousEnd=p.Start+spec.Days-1;  // ↳ Merkt Beginn und Ende für den nächsten Termin.
        }  // ↳ Ende von Schleife über Planned
        return true;  // ↳ Der Kalender ist stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von VillageEventBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um Dorfkalender und Ereignisse.
{  // ↳ Beginn von Valley
    // EventLead und EventHorizon begrenzen, wie weit voraus geplant wird. Der Dorfrat plant EventPlanAhead Tage voraus.
    // MostEvents begrenzt den Kalender im Spielstand, EventMemory hält vergangene Termine für die Rückschau.
    public const int EventLead=2,EventHorizon=14,EventPlanAhead=4,MostEvents=24,EventMemory=28,StrongestEventPush=60;  // ↳ Feste Grenzen des Dorfkalenders.
    public const string FestivalKind="festival";  // ↳ Art der festen Jahreszeitenfeste.
    const int EventChannel=0x46455354;  // ↳ Eigener Kanal „FEST“ für alle Würfe des Dorfkalenders.

    // Katalog in fester Reihenfolge: zuerst die vier Jahreszeitenfeste in der Reihenfolge der Jahreszeiten, dann die
    // wählbaren Ereignisse. Die Reihenfolge der wählbaren Arten bestimmt den Vorrang des Dorfrats.
    public static readonly VillageEventSpec[] EventCatalog=[  // ↳ Alle Ereignisarten des ersten Pakets.
        new("fruehlingsfest",FestivalKind,"Frühlingsfest",1,840,1200,125,0,0,[0],["berry","radish","lettuce","chive","egg"],2,40,"square",  // ↳ Frühling: Maibaum zur Frühjahrsschau.
            "Das Dorf stellt zur Frühjahrsschau den Maibaum auf","Maibaum mit Bändern und Kränzen"),  // ↳ Anlass und Schmuck.
        new("sommerfest",FestivalKind,"Sommerfest",1,900,1200,130,0,0,[1],["berry","tomato","watermelon","cucumber","apricot","peach"],2,40,"square",  // ↳ Sommer: Lampions zur Sommerschau.
            "Das Dorf feiert die Sommerschau bis in den Abend","Lampions und Wimpel über dem Platz"),  // ↳ Anlass und Schmuck.
        new("erntedankfest",FestivalKind,"Erntedankfest",1,840,1200,140,0,0,[2],["pumpkin","apple","quince","plum","beet","carp"],2,40,"square",  // ↳ Herbst: Erntekrone zur Erntedankschau.
            "Das Dorf dankt mit der Erntedankschau für die Ernte","Erntekrone und Kürbisse"),  // ↳ Anlass und Schmuck.
        new("lichtermarkt",FestivalKind,"Lichtermarkt",1,960,1200,120,0,0,[3],["kale","lavender","garlic","beet","egg","lambslettuce"],2,40,"square",  // ↳ Winter: Lichter zur Winterschau.
            "Das Dorf schmückt den Platz zur Winterschau mit Lichtern","Lichterketten und Tannengrün"),  // ↳ Anlass und Schmuck.
        new("markttag","market","Markttag",1,480,780,115,6,35,[0,1,2],[],2,30,"square",  // ↳ Wählbar von Frühling bis Herbst.
            "Nachbarhöfe bauen ihre Marktstände auf","Marktstände mit Markisen"),  // ↳ Anlass und Schmuck.
        new("haendler","visit","Wanderhändler",2,540,1020,110,12,25,[0,1,2,3],[],1,45,"inn",  // ↳ Wählbar das ganze Jahr, zwei Tage lang.
            "Ein Händler aus der Stadt kauft am Planwagen für die Stadt ein","Planwagen vor dem Gasthof"),  // ↳ Anlass und Schmuck.
    ];  // ↳ Ende von EventCatalog
    public static VillageEventSpec? EventSpec(string? key)=>Array.Find(EventCatalog,s=>s.Key==key);  // ↳ Art zur Kennung oder null.

    // Dorfleben gibt es nur auf Höfen mit dem neuen Dorfplatz. Ältere Spielstände dieser Anlage erhalten es beim nächsten Morgen.
    public bool VillageLife=>S.VillageEdition==2;  // ↳ Schalter für Kalender, Feste, Hofpost und Wege der Haushalte.
    public bool EventsLed=>S.Events?.Led==true;  // ↳ Plant gerade eine Spielleitung?
    int SeasonLength=>Math.Max(1,F.Options.Length);  // ↳ Tage je Jahreszeit wie bei der Dorfschau.
    uint EventDraw(int key)=>Mix(Mix(S.Seed,EventChannel),key);  // ↳ Wurf aus eigenem Kanal, unabhängig von allen anderen Würfen.

    // Fest an einem Tag: am Schautag jeder Jahreszeit das Fest dieser Jahreszeit, in der Form, die das Dorf am Vorabend
    // festgelegt hat (BP-088.07).
    VillageEventSpec? FestivalSpec(int day){  // ↳ Feste Termine, nur die Form steht im Spielstand.
        if(!VillageLife||!ShowBook.Held(day,SeasonLength))return null;  // ↳ Nur am Schautag mit Dorfleben.
        var spec=EventCatalog[ShowBook.Season(day,SeasonLength)];  // ↳ Fest der Jahreszeit aus dem Katalog.
        return FeastOf(day) is {} plan?FeastShape(spec,plan.Form):spec;  // ↳ Groß oder still, sonst wie im Katalog.
    }  // ↳ Ende von FestivalSpec

    ValleyEventDate Dated(VillageEventSpec spec,int start,string by,int from=0)=>new(spec,start,by,EventWares(spec,from>0?from:start),from);  // ↳ Termin mit seinen gefragten Waren; verschobene behalten die angekündigten.

    // Gefragte Waren eines Termins: bevorzugte oder alle Saisonwaren ohne Rezept, ausgewählt nach Weltzahl und Tag.
    // Hofpost, Talbote und Kalender fragen oft. Die Auswahl hängt nur von Weltzahl, Katalog, Tag und Form ab, daher der
    // Speicher. Die Form ändert nur die Zahl der Züge: Ein großes Fest fragt die Waren des gewohnten Fests und eine dazu,
    // ein stilles nur die erste davon.
    readonly Dictionary<(string key,int start,string form),IReadOnlyList<string>> eventWares=[];  // ↳ Bereits gezogene Waren je Art, Tag und Form.
    public IReadOnlyList<string> EventWares(VillageEventSpec spec,int start){  // ↳ Gleiche Eingaben liefern immer dieselben Waren.
        if(eventWares.TryGetValue((spec.Key,start,spec.Form),out var known))return known;  // ↳ Schon gezogen.
        int kind=Array.FindIndex(EventCatalog,s=>s.Key==spec.Key);  // ↳ Platz der Art im Katalog, auch für ein abgewandeltes Fest derselbe.
        int season=ShowBook.Season(start,SeasonLength);  // ↳ Jahreszeit des ersten Tages.
        var pool=(spec.Wares.Length>0?spec.Wares:Content.Goods.Keys.Order(StringComparer.Ordinal).ToArray())  // ↳ Feste Reihenfolge für gleiche Würfe.
            .Where(k=>Content.Goods.TryGetValue(k,out var g)&&!Content.Recipe(k)&&g.Base>0&&g.Season.Contains(season)).ToList();  // ↳ Nur Saisonware ohne Rezept, wie die Börse sie führt.
        var picked=new List<string>();  // ↳ Ausgewählte Waren in Ziehungsreihenfolge.
        for(int n=0;n<spec.Goods&&pool.Count>0;n++){  // ↳ Zieht ohne Zurücklegen.
            int i=(int)(EventDraw(unchecked(start*61+n*7+kind))%(uint)pool.Count);  // ↳ Wurf je Tag, Platz und Art.
            picked.Add(pool[i]);pool.RemoveAt(i);  // ↳ Übernimmt die Ware und entfernt sie aus der Auswahl.
        }  // ↳ Ende von Zählschleife
        if(eventWares.Count>=256)eventWares.Clear();  // ↳ Begrenzt den Speicher bei langen Sitzungen.
        return eventWares[(spec.Key,start,spec.Form)]=picked.AsReadOnly();  // ↳ Höchstens spec.Goods Waren, unveränderlich.
    }  // ↳ Ende von EventWares

    // Termin an einem Tag, fest oder geplant, sonst null.
    public ValleyEventDate? EventOn(int day){  // ↳ Höchstens ein Termin je Tag.
        if(!VillageLife||day<1)return null;  // ↳ Ohne Dorfleben gibt es keine Termine.
        if(FestivalSpec(day) is {} fest)return Dated(fest,day,"fest");  // ↳ Jahreszeitenfest am Schautag.
        if(S.Events?.Planned.Find(p=>p.Start<=day&&day<p.Start+EventSpec(p.Key)!.Days) is {} plan)  // ↳ Geplanter Termin, der den Tag abdeckt.
            return Dated(EventSpec(plan.Key)!,plan.Start,plan.By,plan.From);  // ↳ Mit Herkunft und früherem Tag aus dem Spielstand.
        return null;  // ↳ Kein Termin.
    }  // ↳ Ende von EventOn
    public ValleyEventDate? EventToday=>EventOn(F.Day);  // ↳ Heutiger Termin für Fenster und Proben.

    // Alle Termine, die den Zeitraum from bis to berühren, nach erstem Tag geordnet.
    public IReadOnlyList<ValleyEventDate> EventsAhead(int from,int to){  // ↳ Für Kalender, Spielleitung und Proben, ändert nichts.
        var list=new List<ValleyEventDate>();  // ↳ Gesammelte Termine.
        if(!VillageLife||to<from)return list;  // ↳ Ohne Dorfleben leer.
        for(int day=Math.Max(1,from-1);day<=to;day++)  // ↳ Ein Tag früher, damit ein laufender Wanderhändler mitzählt.
            if(EventOn(day) is {} e&&e.End>=from&&(list.Count==0||list[^1].Start!=e.Start))list.Add(e);  // ↳ Jeder Termin genau einmal.
        return list;  // ↳ Nach erstem Tag geordnet.
    }  // ↳ Ende von EventsAhead
    // Nächstes Jahreszeitenfest ab einem Tag, auch über den Planungshorizont hinaus.
    public ValleyEventDate? NextFestival(int from){  // ↳ Höchstens eine Jahreszeit voraus.
        if(!VillageLife)return null;  // ↳ Ohne Dorfleben gibt es kein Fest.
        int day=Math.Max(1,from);  // ↳ Erster geprüfter Tag.
        int next=(day+SeasonLength-1)/SeasonLength*SeasonLength;  // ↳ Nächster Schautag ab day.
        return EventOn(next);  // ↳ Das Fest dieses Schautags.
    }  // ↳ Ende von NextFestival

    // Grund, warum eine Art an einem Tag nicht geplant werden kann, oder "" wenn es geht.
    string EventBlock(VillageEventSpec spec,int start){  // ↳ Gemeinsame Prüfung für Vorschläge, Planung und Dorfrat.
        if(!VillageLife)return "Dorfleben gibt es auf Höfen mit dem neuen Dorfplatz.";  // ↳ Ältere Ortsanlagen bleiben ohne Kalender.
        if(spec.Fixed)return "Jahreszeitenfeste stehen fest im Kalender.";  // ↳ Feste sind nicht wählbar.
        if(start<F.Day+EventLead||start>F.Day+EventHorizon)return $"Ereignisse beginnen frühestens in {EventLead} und spätestens in {EventHorizon} Tagen.";  // ↳ Planungsfenster.
        int season=ShowBook.Season(start,SeasonLength);  // ↳ Jahreszeit des ersten Tages.
        if(!spec.Seasons.Contains(season))return $"{spec.Name} gibt es nicht im {Content.Seasons[season]}.";  // ↳ Etwa kein Markttag im Winter.
        if(S.Events is {} book&&book.Planned.Count>=MostEvents)return "Der Dorfkalender ist voll.";  // ↳ Grenze des Spielstands.
        for(int day=start-1;day<=start+spec.Days;day++)  // ↳ Alle Tage des Termins und je ein freier Tag davor und danach.
            if(EventOn(day) is {} busy)return $"Am Tag {day} ist {busy.Name}. Zwischen zwei Terminen bleibt ein freier Tag.";  // ↳ Höchstens ein Termin je Tag.
        if(S.Events?.Planned.Find(p=>p.Key==spec.Key&&Math.Abs(p.Start-start)<spec.Gap) is {} near)  // ↳ Mindestabstand derselben Art.
            return $"{spec.Name} findet höchstens alle {spec.Gap} Tage statt, zuletzt geplant für Tag {near.Start}.";  // ↳ Nennt den nahen Termin.
        return "";  // ↳ Die Art ist an diesem Tag möglich.
    }  // ↳ Ende von EventBlock

    // Wirkung eines Termins in Worten, für Spielleitung, Kalender und Proben.
    public string EventEffect(VillageEventSpec spec,IReadOnlyList<string> wares)=>  // ↳ Zeiten, Gästetag und gefragte Waren.
        $"Haushalte {spec.Where} {HoursText(spec.Open,spec.Close)} · Lohn von auswärts {EventGuests(spec)} %"+  // ↳ Ort, Zeit und Gästetag samt Dorfprojekten.
        (wares.Count>0?$" · Nachfrage {PushText(spec.Push)} für {WareList(wares)}":"");  // ↳ Gefragte Waren, falls vorhanden.
    // Gästetag eines Termins in Prozent mit den eingeweihten Dorfprojekten (BP-088.05): Blumenschmuck hebt den Markttag,
    // Lichterketten heben die Jahreszeitenfeste, höchstens bis zur festen Grenze eines Gästetags.
    public int EventGuests(VillageEventSpec spec)=>Math.Min(GuestDayMost,spec.Guests+  // ↳ Grundwert des Katalogs.
        (spec.Fixed?ProjectEffect("feste"):spec.Key=="markttag"?ProjectEffect("markttag"):0));  // ↳ Zuschlag nur für die passende Art.
    // Markthütten (BP-088.05) schützen den Markttag: Er weicht dem Regen nicht mehr aus, und die Haushalte bleiben auf dem Platz.
    public bool Sheltered(VillageEventSpec spec)=>spec.Key=="markttag"&&ProjectEffect("regenfest")>0;  // ↳ Nur der Markttag und nur mit eingeweihten Hütten.
    // Tägliche Neigung des Dorfrats in Prozent, mit dem Händlerplatz (BP-088.05) für den Wanderhändler höher. Der Abstand bleibt.
    internal int EventChance(VillageEventSpec spec)=>Math.Min(95,spec.Chance+(spec.Key=="haendler"?ProjectEffect("haendler"):0));  // ↳ Höchstens 95 %, damit andere Arten Raum behalten.
    static string ClockText(int minutes)=>minutes%60==0?$"{minutes/60} Uhr":$"{minutes/60}:{minutes%60:00} Uhr";  // ↳ 480 ergibt „8 Uhr“.
    static string HoursText(int open,int close)=>$"von {ClockText(open)[..^4]} bis {ClockText(close)}";  // ↳ 480 und 780 ergeben „von 8 bis 13 Uhr“.
    public static string PushText(int permille)=>$"+{permille/10}"+(permille%10!=0?$",{permille%10}":"")+" %";  // ↳ 45 Promille ergeben „+4,5 %“.
    public static string WareList(IReadOnlyList<string> wares){  // ↳ „Erdbeere und Kopfsalat“.
        var names=wares.Select(w=>Content.Goods[w].Name).ToArray();  // ↳ Namen aus dem Katalog.
        return names.Length<2?string.Concat(names):string.Join(", ",names[..^1])+" und "+names[^1];  // ↳ Aufzählung mit „und“ vor dem letzten Namen.
    }  // ↳ Ende von WareList

    // Schnittstelle für eine Spielleitung (BP-088.02): wählbare Ereignisse, die an Tag start beginnen können. Feste
    // Jahreszeitenfeste erscheinen hier nicht, EventsAhead nennt sie. Ohne Dorfleben oder außerhalb des Fensters leer.
    public IReadOnlyList<ValleyEventOption> EventCandidates(int start){  // ↳ Liest nur, ändert nichts.
        var options=new List<ValleyEventOption>();  // ↳ Gesammelte Vorschläge in Katalogreihenfolge.
        foreach(var spec in EventCatalog){  // ↳ Prüft jede Art.
            if(EventBlock(spec,start)!="")continue;  // ↳ Nur mögliche Arten.
            options.Add(new(spec.Key,spec.Kind,spec.Name,start,spec.Days,spec.Cause,EventEffect(spec,EventWares(spec,start))));  // ↳ Vorschlag mit Wirkung.
        }  // ↳ Ende von Schleife über EventCatalog
        return options;  // ↳ Höchstens eine Zeile je Art.
    }  // ↳ Ende von EventCandidates

    // Plant ein wählbares Ereignis für eine Spielleitung. Prüft dieselben Regeln wie EventCandidates.
    public Result ScheduleEvent(string key,int start){  // ↳ Herkunft „leitung“ im Spielstand.
        if(EventSpec(key) is not {} spec)return No("Unbekanntes Ereignis.");  // ↳ Nur Arten aus dem Katalog.
        return PlanEvent(spec,start,"leitung");  // ↳ Gemeinsamer Weg mit dem Dorfrat.
    }  // ↳ Ende von ScheduleEvent
    Result PlanEvent(VillageEventSpec spec,int start,string by){  // ↳ Trägt einen Termin ein.
        if(EventBlock(spec,start) is {Length:>0} reason)return No(reason);  // ↳ Lehnt mit Grund ab.
        var book=S.Events??=new();  // ↳ Legt den Kalender beim ersten Termin an.
        book.Planned.Add(new(spec.Key,start,F.Day,by));  // ↳ Neuer Termin.
        book.Planned.Sort((a,b)=>a.Start.CompareTo(b.Start));  // ↳ Hält die Liste nach erstem Tag geordnet.
        Revision++;  // ↳ Fenster und Dorfplatz lesen den neuen Stand.
        return Yes($"{spec.Name} {spec.Where} an Tag {start} geplant");  // ↳ Bestätigt Art, Ort und Tag.
    }  // ↳ Ende von PlanEvent
    // Eine Spielleitung übernimmt die Planung (true) oder gibt sie an den Dorfrat zurück (false). Geplante Termine bleiben.
    public Result LeadEvents(bool led){  // ↳ Schalter für die Spielleitung.
        if(!VillageLife)return No("Dorfleben gibt es auf Höfen mit dem neuen Dorfplatz.");  // ↳ Ohne Dorfleben nichts zu leiten.
        if(EventsLed==led)return Yes(led?"Die Spielleitung plant bereits.":"Der Dorfrat plant bereits.");  // ↳ Keine Änderung.
        if(led)(S.Events??=new()).Led=true;  // ↳ Die Spielleitung plant.
        else{S.Events!.Led=false;if(S.Events.Empty)S.Events=null;}  // ↳ Ohne Termine und Festformen bleibt kein leerer Speicherteil.
        Revision++;  // ↳ Fenster lesen den neuen Stand.
        return Yes(led?"Die Spielleitung plant die Ereignisse im Tal.":"Der Dorfrat plant die Ereignisse im Tal.");  // ↳ Bestätigt den Wechsel.
    }  // ↳ Ende von LeadEvents

    // Feste Regel des Dorfrats: der erste wählbare Vorschlag, dessen Wurf unter seiner täglichen Neigung liegt, sonst keiner.
    // Eine Spielleitung kann dieselbe Regel als Kernregel nutzen.
    public ValleyEventOption? VillageChoice(int start){  // ↳ Liest nur, ändert nichts.
        foreach(var option in EventCandidates(start)){  // ↳ Vorschläge in Katalogreihenfolge.
            var spec=EventSpec(option.Key)!;  // ↳ Art des Vorschlags.
            if(EventDraw(unchecked(start*16+Array.IndexOf(EventCatalog,spec)))%100<(uint)EventChance(spec))return option;  // ↳ Wurf je Tag und Art gegen die Neigung samt Händlerplatz.
        }  // ↳ Ende von Schleife über EventCandidates
        return null;  // ↳ Heute plant der Dorfrat nichts.
    }  // ↳ Ende von VillageChoice

    // Nachfrage der Termine an einem Tag für die Börse (BP-066.11). Leer ohne Termin.
    public IReadOnlyList<EventPush> EventMarket(int day)=>EventOn(day) is {} e  // ↳ Liest nur, ändert nichts.
        ?e.Wares.Select(w=>new EventPush(w,e.Spec.Push,e.Start,e.End-day+1,e.Name)).ToList():[];  // ↳ Ein Schub je gefragter Ware, Restdauer einschließlich des Tages.
    // Haken der Börse aus MarketCourse.cs: Die Börse setzt die Nachfrage jeder Ware mit Kurs in der Nacht nach EventDawn
    // neu. Über diesen Haken rechnet sie den Schub des Termins wieder ein, so wirkt er mit und ohne Börse genau einmal.
    partial void CalendarPush(string key,int day,ref int permille){  // ↳ Liest nur den Kalender, ändert nichts.
        foreach(var push in EventMarket(day))if(push.Ware==key)permille+=push.Permille;  // ↳ Schub des Termins für diese Ware am Tag day, ohne Termin keiner.
    }  // ↳ Ende von CalendarPush

    // Nachfrage am Termintag: Beim Tageswechsel vor jedem Termintag hebt der Kalender die Nachfrage jeder gefragten Ware
    // um ihren Schub, im Band 0,82 bis 1,18, in dem Anfragen und Lieferverträge ihren Eröffnungskurs nachrechnen.
    // Eingekochtes folgt seiner Zutat wie in der Nacht des Kerns. Läuft in DryDawn nach der Nachfrageregel des Kerns und
    // vor Preisänderung und Anfragen des neuen Tages, also nie tagsüber. In den Folgetagen klingt der Schub mit der
    // Nachfrageregel des Kerns ab. Eine Börse, die danach die Nachfrage aus eigenen Kursen neu setzt, nimmt EventMarket
    // selbst auf, so wirkt der Schub genau einmal.
    void EventDawn(){  // ↳ Aufruf aus DryDawn.
        ShelterEvents();  // ↳ Erst das Wetter von morgen, dann die Nachfrage von heute.
        foreach(var push in EventMarket(F.Day)){  // ↳ Gefragte Waren des neuen Tages, ohne Termin keine.
            if(!F.Market.TryGetValue(push.Ware,out var quote))continue;  // ↳ Nur Waren, die der Markt führt.
            quote.Interest=Math.Clamp(quote.Interest*(1+push.Permille/1000d),.82,1.18);  // ↳ Schub in Promille, im Band der Anfragen.
            foreach(var (key,good) in Content.Goods)  // ↳ Eingekochtes aus dieser Ware.
                if(good.Input==push.Ware&&Content.Recipe(key)&&F.Market.TryGetValue(key,out var jar))jar.Interest=quote.Interest;  // ↳ Folgt der Zutat.
        }  // ↳ Ende von Schleife über EventMarket
    }  // ↳ Ende von EventDawn

    // Regen am Vorabend (BP-088.04): Beginnt morgen ein wählbarer Termin im Freien und sagt der Wetterbericht Regen an,
    // verlegt das Dorf ihn einmal auf den ersten Tag, den auch die Planung erlauben würde (frühestens übermorgen, höchstens
    // zwei Wochen voraus, ein freier Tag zu anderen Terminen, Abstand derselben Art). Die angekündigten Waren bleiben.
    // Läuft beim Tageswechsel vor Nachfrage, Börse und Hofpost, so gilt die Nachfrage für morgen weiter ab dem Vorabend als
    // endgültig. Findet sich kein Tag, bleibt der Termin, und die Haushalte gehen bei Regen wie bisher in den Gasthof.
    internal void ShelterEvents(){  // ↳ Aufruf aus EventDawn, für Proben auch direkt.
        if(!VillageLife||F.Forecast is not ("rain" or "snow")||S.Events is not {} book)return;  // ↳ Nur bei angesagtem Niederschlag.
        int i=book.Planned.FindIndex(p=>p.Start==F.Day+1&&p.From==0&&EventSpec(p.Key) is {Outdoor:true} spec&&!Sheltered(spec));  // ↳ Morgen beginnender, noch nicht verschobener Termin im Freien ohne Markthütten.
        if(i<0)return;  // ↳ Nichts auszuweichen.
        var plan=book.Planned[i];var spec=EventSpec(plan.Key)!;  // ↳ Termin und Art.
        book.Planned.RemoveAt(i);  // ↳ Der Termin selbst blockiert seine neuen Tage nicht.
        int start=Enumerable.Range(F.Day+EventLead,EventHorizon-EventLead+1).FirstOrDefault(d=>EventBlock(spec,d)=="");  // ↳ Erster erlaubter Tag oder 0.
        book.Planned.Add(start>0?plan with{Start=start,From=plan.Start}:plan);  // ↳ Verschoben oder unverändert zurück.
        book.Planned.Sort((a,b)=>a.Start.CompareTo(b.Start));  // ↳ Hält die Liste nach erstem Tag geordnet.
        if(start>0)Revision++;  // ↳ Fenster und Dorfplatz lesen den neuen Tag.
    }  // ↳ Ende von ShelterEvents

    // Morgen eines neuen Tages: räumt alte Termine ab, lässt ohne Spielleitung den Dorfrat planen und setzt am
    // Ereignistag den Gästetag. Läuft nach der Lohnnacht der Haushalte, die den Gästetag des Vortags verbraucht.
    void VillageMorning(){  // ↳ Aufruf aus NewDayInMind.
        if(!VillageLife)return;  // ↳ Ohne Dorfleben ändert sich nichts.
        if(S.Events is {} book){  // ↳ Räumt vergangene Termine ab.
            book.Planned.RemoveAll(p=>p.Start+EventSpec(p.Key)!.Days-1<F.Day-EventMemory);  // ↳ Behält vier Wochen Rückschau.
            if(book.Feasts is {} feasts&&feasts.RemoveAll(f=>f.Day<F.Day-EventMemory)>=0&&feasts.Count==0)book.Feasts=null;  // ↳ Formen vergangener Feste ebenso, ohne Eintrag keine Liste (BP-088.07).
            if(book.Empty)S.Events=null;  // ↳ Ohne Termine und Festformen bleibt kein leerer Speicherteil.
        }  // ↳ Ende von Bedingung S.Events is {} book
        FeastMorning();  // ↳ Am Vorabend des Schautags legt das Dorf die Form des Fests fest (BP-088.07).
        if(!EventsLed&&VillageChoice(F.Day+EventPlanAhead) is {} choice)PlanEvent(EventSpec(choice.Key)!,choice.Start,"dorf");  // ↳ Der Dorfrat plant vier Tage voraus.
        if(EventToday is {} today&&GuestDayTonight<EventGuests(today.Spec))SetGuestDay(EventGuests(today.Spec),today.Name);  // ↳ Gäste von auswärts am Ereignistag samt Dorfprojekten, eine höhere Entscheidung bleibt.
        ProjectMorning();  // ↳ Einweihung eines Dorfprojekts mit Dank und Gästen (BP-088.05).
    }  // ↳ Ende von VillageMorning

    // Ort eines Termins: der Gasthof oder der Fachmarkt am Dorfplatz. Wege, Kamera und Festschmuck richten sich nach ihm.
    public Site EventSite(ValleyEventDate e)=>e.Spec.Place=="inn"?Residence(2):Centre;  // ↳ Dieselbe Tür wie in den Wegen der Haushalte.

    // Plätze, die ein Termin dem Haushalt i (0 bis 3) vor dem Ort anbietet, in der Reihenfolge des Vorrangs. Zwei Haushalte
    // stehen links, zwei rechts der Tür, die Tür selbst bleibt frei. Der Aufbau im Bild hält dieselben Zellen frei.
    IEnumerable<Cell> FestiveOffers(Site anchor,int i){  // ↳ Vier Zellen in den Achsen des Gebäudes.
        int side=i<2?-1:1;  // ↳ Zwei Haushalte links, zwei rechts der Tür.
        foreach(var (along,forward) in new[]{(3+i%2,1+i%2),(4+i%2,2-i%2),(5,1),(3,2)})yield return Outside(anchor,side*along,forward);  // ↳ Erst der eigene Platz, dann die Ausweichplätze.
    }  // ↳ Ende von FestiveOffers

    // Plätze aller vier Haushalte für heute: Haushalt 0 wählt zuerst, jeder nimmt den ersten freien, erreichbaren und noch
    // nicht vergebenen Platz, ohne Platz bleibt der Gasthof (null). Die Vergabe hängt nur vom Wegenetz ab und nicht davon,
    // welcher Haushalt zuerst fragt. So gelten nach dem Laden dieselben Plätze wie vor dem Speichern.
    (WayMap roads,int day,Cell?[] spots)? festive;  // ↳ Vergabe des Tages, bis sich das Wegenetz ändert.
    Cell?[] FestiveSpots(ValleyEventDate e){  // ↳ Je Haushalt ein Platz oder null.
        if(festive is {} cache&&cache.roads==Map&&cache.day==F.Day)return cache.spots;  // ↳ Eine Vergabe je Tag und Wegenetz.
        var spots=new Cell?[4];  // ↳ Plätze der Haushalte 0 bis 3.
        Site anchor=EventSite(e);  // ↳ Gasthof oder Fachmarkt am Dorfplatz.
        for(int i=0;i<4;i++){  // ↳ Feste Reihenfolge wie beim gestaffelten Kommen.
            var home=Residence(i+2).Door;  // ↳ Ausgangspunkt der Wegsuche.
            foreach(var spot in FestiveOffers(anchor,i)){  // ↳ Angebotene Plätze in Vorrangfolge.
                if(!spot.Inside||!Map.Free(spot)||spots.Contains(spot)||Map.Find(home,spot) is not {Count:>0})continue;  // ↳ Nur freie, unvergebene und erreichbare Zellen.
                spots[i]=spot;break;  // ↳ Erster passender Platz.
            }  // ↳ Ende von Schleife über Plätze
        }  // ↳ Ende von Schleife über Haushalte
        festive=(Map,F.Day,spots);  // ↳ Merkt die Vergabe für den Tag.
        return spots;  // ↳ Vergabe für alle Haushalte.
    }  // ↳ Ende von FestiveSpots

    // Ziel eines Haushalts während eines Termins: sein Platz vor dem Fachmarkt oder dem Gasthof, ohne freien Platz und
    // bei Regen der Gasthof. Außerhalb der Zeiten null, dann gilt der übliche Tagesablauf.
    Stop? FestiveOuting(Agent a,int time,Stop inn){  // ↳ Aufruf am Anfang von DailyOuting.
        if(EventToday is not {} e)return null;  // ↳ Kein Termin heute.
        int i=a.Id-2;  // ↳ Haushalt 0 bis 3.
        if(time<e.Spec.Open+i*9||time>=e.Spec.Close-i*6)return null;  // ↳ Die Haushalte kommen und gehen gestaffelt.
        if(F.Weather=="rain"&&!Sheltered(e.Spec))return inn with{Reason=$"{e.Name} im Gasthof"};  // ↳ Bei Regen trifft sich das Dorf drinnen, unter den Markthütten bleibt es draußen.
        return FestiveSpots(e)[i] is {} spot?new(spot,$"{e.Name} {e.Spec.Where}"):inn with{Reason=$"{e.Name} {e.Spec.Where}"};  // ↳ Eigener Platz oder Ersatz am Gasthof.
    }  // ↳ Ende von FestiveOuting

    // Ein Besuchsziel ist gültig, wenn der heutige Termin es dem Haushalt anbietet. Die Ladeprüfung fragt das ab, denn ein
    // Platz kann auf Rasen statt auf einem Gemeindeweg liegen. Ein später geändertes Wegenetz macht den Gang nicht ungültig.
    internal bool FestiveGoal(int id,Cell goal)=>id is >=2 and <=5&&EventToday is {} e&&FestiveOffers(EventSite(e),id-2).Contains(goal);  // ↳ Nur die vier Plätze dieses Haushalts am Termintag.

    // Zeile des Talboten zu einem Termin heute oder in den nächsten drei Tagen, getrennt in Kopf und Ort mit Zeiten,
    // etwa „Dorfleben · Morgen Markttag“ und „auf dem Dorfplatz, 8 bis 13 Uhr“. Der Talbote zeigt den Kopf als
    // Verweis zum Dorfkalender. Ohne Termin in Sicht sind beide Teile leer.
    public (string Head,string Detail) EventHeadline(){  // ↳ Höchstens ein Termin, der nächste zuerst.
        foreach(var e in EventsAhead(F.Day,F.Day+3)){  // ↳ Der nächste Termin zuerst.
            string when=e.Covers(F.Day)?"Heute":e.Start==F.Day+1?"Morgen":$"In {e.Start-F.Day} Tagen";  // ↳ Zeitangabe.
            string show=e.Spec.Fixed?$"mit {ShowName(e.Start)} ":"";  // ↳ Feste nennen die Dorfschau mit.
            return ($"Dorfleben · {when} {FeastTitle(e.Spec)}{e.Name}",$"{show}{e.Spec.Where}, {HoursText(e.Spec.Open,e.Spec.Close)[4..]}"+(e.Moved?", verlegt":""));  // ↳ Form eines Fests vor dem Namen (BP-088.07), Ort und Zeiten, etwa „8 bis 13 Uhr“, und ob Regen den Termin verlegt hat; der Grund steht in der Hofpost.
        }  // ↳ Ende von Schleife über EventsAhead
        return ("","");  // ↳ Kein Termin in Sicht.
    }  // ↳ Ende von EventHeadline
    // Dieselbe Zeile in einem Stück für den Talboten im Kern, "" ohne Termin.
    public string EventLine()=>EventHeadline() is {Head.Length:>0} line?$"{line.Head} {line.Detail}":"";  // ↳ Kopf und Ort mit Leerzeichen.

    // Hofpost am Morgen: am Vortag und am ersten Tag eines wählbaren Termins. Feste nennt die Ankündigung der Dorfschau.
    // Was, wann und wo steht vorn, damit die Karte es in zwei Zeilen zeigt. Anlass und Gäste folgen im vollen Text, der
    // Anlass aus Dorfkalender.psv nach Jahreszeit und Spieljahr (EventCause in CalendarTexts.cs, BP-088.08).
    internal string? EventNotice(){  // ↳ Text oder null, für Proben auch direkt lesbar.
        if(EventsAhead(F.Day+EventLead,F.Day+EventHorizon).FirstOrDefault(x=>x.From==F.Day+1) is {} moved)  // ↳ Heute früh wegen Regen verlegt.
            return $"Dorfleben · {moved.Name} verlegt: Für morgen ist Regen angesagt. Neuer Termin {(moved.Start==F.Day+2?"übermorgen":$"in {moved.Start-F.Day} Tagen")} {moved.Spec.Where} {HoursText(moved.Spec.Open,moved.Spec.Close)}.";  // ↳ Was, warum und wann neu.
        var e=EventToday is {} now&&now.Start==F.Day?now:EventOn(F.Day+1) is {} next&&next.Start==F.Day+1?next:null;  // ↳ Beginnt heute oder morgen ein Termin?
        if(e==null||e.Spec.Fixed)return null;  // ↳ Feste kündigt die Dorfschau an.
        string when=e.Start==F.Day?"Heute":"Morgen";  // ↳ Heute oder morgen.
        string wares=e.Wares.Count switch{0=>"",1=>$" Gefragt ist {WareList(e.Wares)}.",_=>$" Gefragt sind {WareList(e.Wares)}."};  // ↳ Gefragte Waren in Einzahl oder Mehrzahl.
        string what=e.Spec.Kind=="visit"  // ↳ Besuch oder Termin am Ort.
            ?$"kommt der {e.Name}"+(e.Spec.Days>1?$" für {e.Spec.Days} Tage":"")+$" {e.Spec.Whither}, {(e.Spec.Days>1?"jeweils ":"")}{HoursText(e.Spec.Open,e.Spec.Close)}"  // ↳ „kommt der Wanderhändler für 2 Tage zum Gasthof, jeweils von 9 bis 17 Uhr“.
            :$"ist {e.Name} {e.Spec.Where} {HoursText(e.Spec.Open,e.Spec.Close)}";  // ↳ „ist Markttag auf dem Dorfplatz von 8 bis 13 Uhr“.
        return $"Dorfleben · {when} {what}.{wares} {EventCause(e)} Gäste von auswärts bringen den Haushalten mehr Lohn.";  // ↳ Art, Ort, Zeit, Waren, Anlass nach Jahreszeit und Jahr (BP-088.08) und Gäste.
    }  // ↳ Ende von EventNotice
    // Steht ein Haushalt gerade beim heutigen Termin? Dieselbe Auskunft wie Whereabouts, bei Regen auch im Gasthof.
    // Für den Dorfkalender und für Freundschaften, die beim Plaudern auf einem Fest mehr zählen sollen.
    public bool AtEvent(Agent a)=>a.Id>=2&&EventToday is {} e&&Whereabouts(a).StartsWith(e.Name+" ",StringComparison.Ordinal);  // ↳ Name des Termins vorn in der Auskunft.
    // Satz zum Jahreszeitenfest für die Ankündigung der Dorfschau, "" ohne Dorfleben. Ein großes oder stilles Fest nennt
    // seine Form vor dem Namen und danach den Grund (BP-088.07). Zuletzt folgt ein Programmpunkt des Jahres (BP-088.08).
    string FestivalSentence(int day)=>EventOn(day) is {Spec.Fixed:true} fest  // ↳ Nur am Schautag mit Dorfleben.
        ?$" Dazu ist {FeastTitle(fest.Spec)}{fest.Name} {fest.Spec.Where} ab {ClockText(fest.Spec.Open)}: {fest.Spec.Look}.{FeastReason(fest.Start)}{FeastProgramme(day)}":"";  // ↳ Form, Name, Ort, Beginn, Schmuck, Grund und Programm.
}  // ↳ Ende von Valley
