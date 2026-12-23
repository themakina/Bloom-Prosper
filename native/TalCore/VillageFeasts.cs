using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
namespace Tal;  // ↳ Ordnet die Festformen dem Tal zu.

// BP-088.07 · Jahreszeitenfeste folgen dem Hof und dem Wetter. Am Morgen vor dem Schautag, dem Vorabend, legt das Dorf
// die Form des Fests fest und hält sie im Dorfkalender. Groß wird das Fest, wenn der Hof in der Jahreszeit bis zum Tag
// vor dem Vorabend mindestens FeastPlenty Stück verkauft hat, gezählt in den Tagesberichten wie der stärkste
// Verkaufstag der Hofchronik (Markt, Hofstand, Anfragen und Lieferverträge). Still wird es, wenn ein schwerer
// Wetterschaden die Jahreszeit getroffen hat und der Hof nicht einmal FeastRelief Stück verkauft hat. Hat er das Tal in
// der Not mindestens damit versorgt, feiert das Dorf wie gewohnt und dankt ihm dafür (Form „dank“). Ohne Wetterschaden
// und ohne großen Verkauf feiert es wie gewohnt, dann steht nichts im Spielstand. Die Form ändert nur die Kennzahlen der
// Katalogart (FeastShape): Gästetag, Nachfrage der Börse, Zahl der gefragten Waren und Schmuck. Kennung, Name, Ort und
// Zeiten bleiben, so wirken Wege der Haushalte, Freundschaften, Hofpost und Talbote unverändert mit. Die Form zieht keine
// Zufallszahl und bucht nichts.

// Form eines Jahreszeitenfests, am Vorabend festgelegt: Schautag, Form „gross“, „dank“ oder „still“, verkaufte Stück der
// Jahreszeit bis zum Tag vor dem Vorabend und der Wetterschaden der Jahreszeit („hagel“, „frost“, „duerre“, „regen“ oder
// leer). Ein Fest wie gewohnt steht nicht im Spielstand.
public sealed record FeastPlan([property:JsonRequired] int Day,[property:JsonRequired] string Form,  // ↳ Schautag und Form.
    [property:JsonRequired] int Supply,[property:JsonRequired] string Hardship);  // ↳ Verkaufte Stück und Wetterschaden.

public sealed partial class VillageEventBook  // ↳ Ergänzt den Speicherteil des Dorfkalenders um die Festformen.
{  // ↳ Beginn von VillageEventBook
    // Bekannte Wetterschäden eines Fests: keiner, Hagel, Spätfrost, Dürre und Dauerregen bis Land unter.
    internal static readonly string[] Hardships=["","hagel","frost","duerre","regen"];  // ↳ Feste Kennungen für Spielstand und Texte.

    // Formen der Feste: keine leere Liste, nur Schautage in aufsteigender Folge, festgelegt frühestens am Vorabend und
    // nach vier Wochen abgeräumt wie die Termine. Groß genau dann, wenn der Verkauf die Schwelle erreicht, Dank und still
    // nur mit Wetterschaden darunter, Dank ab FeastRelief Stück, still darunter.
    bool FeastsValid(int day,int length){  // ↳ Tag des Hofs und Tage je Jahreszeit.
        if(Feasts==null)return true;  // ↳ Ohne besondere Form nichts zu prüfen.
        if(length<=0||Feasts.Count is 0 or >Valley.MostFeasts)return false;  // ↳ Begrenzte, nicht leere Liste.
        int previous=0;  // ↳ Schautag des vorigen Eintrags.
        foreach(var f in Feasts){  // ↳ Prüft jeden Eintrag.
            if(f==null||f.Form is not ("gross" or "dank" or "still")||!Hardships.Contains(f.Hardship))return false;  // ↳ Nur bekannte Formen und Wetterschäden.
            if(f.Day<1||!ShowBook.Held(f.Day,length)||f.Day<=previous||f.Day>day+1||f.Day<day-Valley.EventMemory)return false;  // ↳ Schautag im Spiel, aufsteigend, nicht vor dem Vorabend, alte räumt der Morgen ab.
            if(f.Supply is <0 or >Valley.MostFeastSupply)return false;  // ↳ Verkaufte Stück in den Grenzen der Zähler.
            if(f.Form=="gross"!=(f.Supply>=Valley.FeastPlenty(length)))return false;  // ↳ Groß genau ab der Schwelle.
            if(f.Form!="gross"&&(f.Hardship==""||f.Form=="dank"!=(f.Supply>=Valley.FeastRelief(length))))return false;  // ↳ Dank und still nur nach Wetterschaden, getrennt durch FeastRelief.
            previous=f.Day;  // ↳ Merkt den Schautag für den nächsten Eintrag.
        }  // ↳ Ende von Schleife über Feasts
        return true;  // ↳ Die Formen sind stimmig.
    }  // ↳ Ende von FeastsValid
}  // ↳ Ende von VillageEventBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Formen der Jahreszeitenfeste.
{  // ↳ Beginn von Valley
    // Ein großes Fest bringt FeastGuests Prozentpunkte mehr Gäste (höchstens GuestDayMost), ein stilles QuietGuests
    // weniger. Beide fragen mit FeastPush Promille mehr nach. FeastRate Stück je gezähltem Tag der Jahreszeit machen das
    // Fest groß, die Hälfte davon bewahrt es nach einem Wetterschaden vor der stillen Form. MostFeasts begrenzt die Formen
    // im Spielstand, MostFeastSupply die gespeicherte Stückzahl.
    public const int FeastGuests=15,QuietGuests=10,FeastPush=10,FeastRate=5,MostFeasts=8,MostFeastSupply=1_000_000;  // ↳ Feste Grenzen der Festformen.
    // Wetterschäden in Worten: als Grund, als Gegensatz und als Anlass. „Wegen“ passt auch, solange der Schaden andauert.
    static readonly Dictionary<string,(string Because,string Despite,string Name)> HardshipTexts=new(){  // ↳ Je Kennung drei Satzteile.
        ["hagel"]=("Wegen des Hagels","Trotz des Hagels","Hagel"),  // ↳ Hagel auf Freilandbeeten.
        ["frost"]=("Wegen des Spätfrosts","Trotz des Spätfrosts","Spätfrost"),  // ↳ Spätfrost mit erfrorenen Beeten.
        ["duerre"]=("Wegen der Dürre","Trotz der Dürre","Dürre"),  // ↳ Höchste Stufe der Trockenperioden.
        ["regen"]=("Wegen des Dauerregens","Trotz des Dauerregens","Dauerregen"),  // ↳ Dauerregen bis zur Stufe Land unter, benannt wie die Wirkungskette.
    };  // ↳ Ende von HardshipTexts

    // Form eines Fests als Abwandlung seiner Katalogart. Groß: mehr Gäste, eine Ware mehr mit mehr Nachfrage und eine
    // Festtafel im Schmuck. Still: weniger Gäste, nur die erste Ware mit mehr Nachfrage, Schmuck ohne Girlanden.
    // Kennung, Name, Ort und Zeiten bleiben, so erkennen Wege, Freundschaften und Proben das Fest wieder.
    public static VillageEventSpec FeastShape(VillageEventSpec spec,string form)=>!spec.Fixed?spec:form switch{  // ↳ Nur Jahreszeitenfeste haben eine Form.
        "gross"=>spec with{Form=form,Guests=Math.Min(GuestDayMost,spec.Guests+FeastGuests),Push=Math.Min(StrongestEventPush,spec.Push+FeastPush),  // ↳ Mehr Gäste und mehr Nachfrage, in den Grenzen von Gästetag und Börse.
            Goods=Math.Min(3,spec.Goods+1),Look="Festtafel, "+spec.Look},  // ↳ Eine Ware mehr, die Festtafel vorn im Schmuck.
        "still"=>spec with{Form=form,Guests=Math.Max(GuestDayBase+5,spec.Guests-QuietGuests),Push=Math.Min(StrongestEventPush,spec.Push+FeastPush),  // ↳ Weniger Gäste, die eine Ware stärker gefragt.
            Goods=1,Look=spec.Key switch{"sommerfest"=>"Lampionmast ohne Wimpel","lichtermarkt"=>"Tanne mit Lichtern ohne Lichterketten",_=>spec.Look}},  // ↳ Schmuck ohne Girlanden in Worten.
        "dank"=>spec with{Form=form},  // ↳ Wie gewohnt, nur der Dank an den Hof steht in den Texten.
        _=>spec  // ↳ Wie gewohnt.
    };  // ↳ Ende von FeastShape
    // Gespeicherte Form des Fests am Schautag day oder null für ein Fest wie gewohnt.
    public FeastPlan? FeastOf(int day)=>S.Events?.Feasts?.Find(f=>f.Day==day);  // ↳ Höchstens ein Eintrag je Schautag.
    // Verkaufte Stück, ab denen das Fest groß wird: FeastRate je Tag der Jahreszeit, den der Vorabend schon kennt.
    public static int FeastPlenty(int length)=>FeastRate*Math.Max(1,length-2);  // ↳ 60 Stück bei 14 Tagen, 25 bei 7, 130 bei 28.
    // Verkaufte Stück, mit denen der Hof das Tal nach einem Wetterschaden versorgt: die Hälfte davon.
    public static int FeastRelief(int length)=>FeastPlenty(length)/2;  // ↳ 30 Stück bei 14 Tagen, 12 bei 7, 65 bei 28.

    // Form des Fests am Schautag day nach heutigem Stand, ohne etwas festzulegen: verkaufte Stück der Jahreszeit bis zum
    // Tag vor dem Vorabend und der Wetterschaden der Jahreszeit bis heute. Am Vorabend ist das die endgültige Form.
    public FeastPlan FeastOutlook(int day){  // ↳ Liest nur, ändert nichts.
        int first=day-SeasonLength+1;  // ↳ Erster Tag der Jahreszeit.
        long sold=F.Reports.Where(r=>r.Day>=first&&r.Day<=day-2).Sum(r=>(long)r.Log.Sales.Values.Sum());  // ↳ Verkaufte Stück aus den Tagesberichten der Jahreszeit.
        int supply=(int)Math.Min(MostFeastSupply,sold);  // ↳ Begrenzt wie im Spielstand.
        string hardship=SeasonHardship(first);  // ↳ Wetterschaden der Jahreszeit.
        string form=supply>=FeastPlenty(SeasonLength)?"gross":hardship==""?"":supply>=FeastRelief(SeasonLength)?"dank":"still";  // ↳ Verkauf geht vor Wetter.
        return new(day,form,supply,hardship);  // ↳ Form mit ihren Gründen.
    }  // ↳ Ende von FeastOutlook

    // Wetterschaden der Jahreszeit vom Tag first bis heute, soweit seine Regel Folgen hat: Hagel auf Freilandbeeten,
    // Spätfrost mit erfrorenen Beeten, Dürre (ab DryLedger.Severe Tagen ohne Niederschlag) und Dauerregen bis Land unter
    // (höchste Stufe der Nässe). Eine kürzere Trockenperiode oder nasse Tage zählen nicht, sie kommen fast jede
    // Jahreszeit vor. Bei mehreren gilt der erste in dieser Reihenfolge, ohne Schaden "".
    string SeasonHardship(int first){  // ↳ Liest nur die Hauptbücher der Wetterketten.
        bool Touches(int start,int days)=>start<=F.Day&&start+days-1>=first;  // ↳ Berührt der Zeitraum die Jahreszeit?
        if(WetRule>0&&S.Downpour is {Struck:>0} hail&&hail.HailDay>=first)return "hagel";  // ↳ Hagel traf in dieser Jahreszeit Beete ohne Netz.
        if(FrostCounts&&S.Frost is {Begin:>0,Peak:>=2,Bitten:>0} frost&&frost.Begin>=first)return "frost";  // ↳ Spätfrost hat in diesem Frühling Beete erfrieren lassen.
        if(DryRule>0&&(S.Dry is {Days:>=DryLedger.Severe}||DryHistory.Any(e=>e.Peak>=3&&Touches(e.Start,e.Days))))return "duerre";  // ↳ Laufende oder vergangene Dürre in dieser Jahreszeit.
        if(WetRule>0&&(S.Wet is {Days:>0,Peak:>=3}||WetHistory.Any(e=>e.Peak>=3&&Touches(e.Start,e.Days))))return "regen";  // ↳ Laufender oder vergangener Dauerregen bis Land unter in dieser Jahreszeit.
        return "";  // ↳ Kein Wetterschaden.
    }  // ↳ Ende von SeasonHardship

    // Am Vorabend des Schautags legt das Dorf die Form des Fests fest. Ein Fest wie gewohnt hinterlässt nichts im
    // Spielstand. Läuft in VillageMorning, also nach dem Tagesbericht von gestern und vor der Hofpost des Vorabends.
    void FeastMorning(){  // ↳ Aufruf aus VillageMorning.
        int day=F.Day+1;  // ↳ Morgen.
        if(!ShowBook.Held(day,SeasonLength)||FeastOf(day)!=null)return;  // ↳ Nur am Vorabend und nur einmal.
        var plan=FeastOutlook(day);  // ↳ Form nach Verkauf und Wetter der Jahreszeit.
        if(plan.Form=="")return;  // ↳ Wie gewohnt, nichts zu speichern.
        var book=S.Events??=new();  // ↳ Legt den Kalender bei Bedarf an.
        (book.Feasts??=[]).Add(plan);  // ↳ Hält die Form fest.
        book.Feasts.Sort((a,b)=>a.Day.CompareTo(b.Day));  // ↳ Nach Schautag geordnet.
        Revision++;  // ↳ Fenster und Dorfplatz lesen die neue Form.
    }  // ↳ Ende von FeastMorning

    // Jahreszeit des Schautags in Worten, etwa „Frühling“.
    string FeastSeason(int day)=>Content.Seasons[ShowBook.Season(day,SeasonLength)];  // ↳ Name aus dem Katalog.
    // Form vor dem Namen: „großes Frühlingsfest“, „stiller Lichtermarkt“, leer wie gewohnt.
    static string FeastTitle(VillageEventSpec spec)=>spec.Form switch{  // ↳ Endung nach dem Geschlecht des Namens.
        "gross"=>spec.Name.EndsWith("markt",StringComparison.Ordinal)?"großer ":"großes ",  // ↳ Der Lichtermarkt, das Fest.
        "still"=>spec.Name.EndsWith("markt",StringComparison.Ordinal)?"stiller ":"stilles ",  // ↳ Ebenso still.
        _=>""  // ↳ Wie gewohnt ohne Zusatz.
    };  // ↳ Ende von FeastTitle
    // Grund der Form als Satz mit führendem Leerzeichen für Hofpost und Kalender, "" wie gewohnt.
    string FeastReason(int day)=>FeastOf(day) switch{  // ↳ Nur gespeicherte Formen haben einen Grund.
        {Form:"gross",Hardship:""} f=>$" Dein Hof hat das Tal in diesem {FeastSeason(day)} mit {f.Supply} Stück beliefert.",  // ↳ Verkauf ohne Wetterschaden.
        {Form:"gross"} f=>$" {HardshipTexts[f.Hardship].Despite} hat dein Hof das Tal in diesem {FeastSeason(day)} mit {f.Supply} Stück beliefert.",  // ↳ Verkauf trotz Wetterschaden.
        {Form:"dank"} f=>$" Dein Hof hat das Tal {Lower(HardshipTexts[f.Hardship].Despite)} mit {f.Supply} Stück versorgt.",  // ↳ Genug Verkauf in der Not.
        {Form:"still"} f=>$" {HardshipTexts[f.Hardship].Because} feiert das Dorf im kleinen Kreis.",  // ↳ Wetterschaden bei wenig Verkauf.
        _=>""  // ↳ Wie gewohnt.
    };  // ↳ Ende von FeastReason
    static string Lower(string text)=>char.ToLowerInvariant(text[0])+text[1..];  // ↳ „Trotz der Dürre“ mitten im Satz.

    // Herkunft eines Fests für den Dorfkalender, etwa „Großes Jahreszeitenfest zur Frühjahrsschau“.
    public string FeastOrigin(ValleyEventDate e)=>e.Spec.Form switch{"gross"=>"Großes ","still"=>"Stilles ",_=>""}+  // ↳ Form vorn, das Fest mit Dank sieht aus wie gewohnt.
        "Jahreszeitenfest zur "+ShowName(e.Start);  // ↳ Art und Dorfschau.
    // Anlass einer Form in einer kurzen Zeile für den Dorfkalender, etwa „Anlass: 64 Stück vom Hof in diesem Frühling“,
    // null wie gewohnt.
    public string? FeastNote(ValleyEventDate e)=>e.Spec.Fixed?FeastOf(e.Start) switch{  // ↳ Nur Jahreszeitenfeste.
        {Form:"gross"} f=>$"Anlass: {f.Supply} Stück vom Hof in diesem {FeastSeason(e.Start)}",  // ↳ Verkauf der Jahreszeit.
        {Form:"dank"} f=>$"Anlass: {f.Supply} Stück vom Hof {Lower(HardshipTexts[f.Hardship].Despite)}",  // ↳ Verkauf in der Not.
        {Form:"still"} f=>$"Anlass: {HardshipTexts[f.Hardship].Name} in diesem {FeastSeason(e.Start)}",  // ↳ Wetterschaden der Jahreszeit.
        _=>null  // ↳ Wie gewohnt.
    }:null;  // ↳ Ende von FeastNote

    // Ausblick auf das Fest am Schautag day für den Dorfkalender: vor dem Vorabend, wie viele Stück für ein großes Fest
    // noch fehlen und ob ein Wetterschaden es still macht, ab dem Vorabend die festgelegte Form. "" ohne Fest.
    public string FeastLine(int day){  // ↳ Liest nur, ändert nichts.
        if(EventOn(day) is not {Spec.Fixed:true} fest)return "";  // ↳ Nur Jahreszeitenfeste mit Dorfleben.
        if(F.Day>=day-1)return $"{(F.Day>=day?"Heute":"Morgen")} {FeastTitle(fest.Spec)}{fest.Name}"+  // ↳ Am Vorabend steht die Form fest.
            (fest.Spec.Form is "" or "dank"?" wie gewohnt.":".")+FeastReason(day);  // ↳ Form und Grund.
        var plan=FeastOutlook(day);  // ↳ Stand von heute.
        int need=FeastPlenty(SeasonLength)-plan.Supply,relief=FeastRelief(SeasonLength)-plan.Supply;  // ↳ Fehlende Stück bis zum großen Fest und bis zur Versorgung in der Not.
        string head=$"{fest.Name} in {day-F.Day} Tagen";  // ↳ Name und Abstand.
        return plan.Form switch{  // ↳ Vier Lagen.
            "gross"=>$"{head}: Dein Hof hat in diesem {FeastSeason(day)} schon {plan.Supply} Stück verkauft. Das Dorf feiert groß.",  // ↳ Die Schwelle ist erreicht und bleibt es.
            "still"=>$"{head}: {HardshipTexts[plan.Hardship].Because} feiert das Dorf still, außer dein Hof verkauft bis Tag {day-2} noch {relief} Stück.",  // ↳ Wetterschaden, Verkauf kann es noch wenden.
            "dank"=>$"{head}: Dein Hof versorgt das Tal {Lower(HardshipTexts[plan.Hardship].Despite)}. Mit {need} weiteren Stück bis Tag {day-2} feiert das Dorf groß.",  // ↳ Die Not ist abgewendet, das große Fest noch offen.
            _=>$"{head}: Verkauft dein Hof bis Tag {day-2} noch {need} Stück, feiert das Dorf groß."  // ↳ Ziel für ein großes Fest.
        };  // ↳ Ende der Lagen
    }  // ↳ Ende von FeastLine
}  // ↳ Ende von Valley
