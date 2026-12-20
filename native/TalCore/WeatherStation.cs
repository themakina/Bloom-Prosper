using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Hauptbuch des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Wetterstation dem Tal zu.

// BP-103.17 · Eigene Wetterstation, dazu aus BP-103.13 die Tagestemperatur des nächsten Tages (Talprognose).
// Der Talbote sagt am Vorabend die Tagestemperatur des offenen Tals an. Die Ansage rechnet mit demselben Jahreslauf,
// derselben Tageslaune und derselben Bewölkung wie das Klima des Hofs (ClimateGrid.ValleyAir) und mit dem schon sicher
// angesagten Wetter. Höhe, Pflaster, Wasser, Schatten und Glas am einzelnen Ort kennt sie nicht. Dazu kommt ein eigener
// Vorhersagefehler von höchstens anderthalb Grad. Eine gekaufte Wetterstation misst am Abend die Tagestemperatur an
// ihrem Standort mit ClimateAt, wie Hitze- und Frostkette, und schreibt die Ansage vom Vorabend daneben. Ein Eintrag
// bleibt danach unverändert, auch wenn sich später eine Ansage ändert. Aus den Einträgen am heutigen Standort folgt,
// wie stark die Talprognose dort regelmäßig abweicht. Keine eigene Zufallszahl: Der Fehler stammt aus einem eigenen
// Kanal von Wind.Noise und verschiebt keine andere Ziehung.

// Ein Abend der Station: Tag, Standort, Ansage vom Vorabend und Messung in ganzen Grad.
public sealed record StationReading([property:JsonRequired] int Day,[property:JsonRequired] int Site,  // ↳ Tag und Standort der Messung.
    [property:JsonRequired] int Forecast,[property:JsonRequired] int Measured)  // ↳ Angesagte und gemessene Tagestemperatur in °C.
{  // ↳ Beginn von StationReading
    [JsonIgnore] public int Gap=>Measured-Forecast;  // ↳ Positiv wärmer als angesagt (Überschreitung), negativ kälter (Unterschreitung).
}  // ↳ Ende von StationReading

public sealed class WeatherStation  // ↳ Speicherteil der Wetterstation, nur vorhanden, wenn der Hof eine gekauft hat.
{  // ↳ Beginn von WeatherStation
    public const decimal Price=58;  // ↳ Anschaffung einmalig, im Anlagenbuch als Gerät abgeschrieben.
    // Keep Einträge reichen bei 14 Tagen je Jahreszeit für ein Jahr. Ab Enough Messungen am Standort nennt die Station
    // eine Ortsangabe. Coldest und Hottest begrenzen nur unsinnige Werte im Spielstand.
    public const int Keep=56,Enough=3,Coldest=-60,Hottest=60;  // ↳ Legt Länge der Rückschau, Mindestzahl und Wertebereich fest.
    public int Site,Since;  // ↳ Standort (Objektnummer) und Kauftag.
    public int For,Forecast;  // ↳ Ansage vom Vorabend: für Tag For gilt Forecast °C.
    public List<StationReading> Log=[];  // ↳ Rückschau, älteste zuerst, ein Eintrag je Abend.

    static bool Sane(int t)=>t is >=Coldest and <=Hottest;  // ↳ Grenzt Temperaturen auf den möglichen Bereich ein.
    internal bool Valid(int day,int next)  // ↳ Prüft den Speicherteil beim Laden und Speichern.
    {  // ↳ Beginn von Valid
        if(Site<=0||Site>=next||Since<1||Since>day||For<=Since||For<day||For>day+1||!Sane(Forecast)||  // ↳ Standort, Kauftag und offene Ansage müssen zueinander passen.
           Log==null||Log.Count>Keep)return false;  // ↳ Die Rückschau ist vorhanden und begrenzt.
        int previous=Since;  // ↳ Die erste Messung folgt frühestens auf den Kauftag.
        foreach(var r in Log){  // ↳ Prüft jeden Abend der Rückschau.
            if(r==null||r.Day<=previous||r.Day>=For||r.Site<=0||r.Site>=next||!Sane(r.Forecast)||!Sane(r.Measured))return false;  // ↳ Aufsteigende Tage vor der offenen Ansage, gültige Werte.
            previous=r.Day;  // ↳ Merkt den Tag für die Reihenfolge.
        }  // ↳ Ende von Schleife über Log
        return true;  // ↳ Der Speicherteil ist stimmig.
    }  // ↳ Ende von Valid

    // Abweichung in Worten wie in der Rückschau: angekündigt 12 und gemessen 9 °C ergibt „3 °C Unterschreitung“.
    public static string GapText(int gap)=>gap<0?$"{-gap} °C Unterschreitung":gap>0?$"{gap} °C Überschreitung":"Treffer";  // ↳ Benennt Richtung und Größe der Abweichung.
}  // ↳ Ende von WeatherStation

// Rückschau an einem Standort: Zahl der Messungen, mittlere Abweichung in Zehntelgrad, gerundete mittlere Abweichung
// in ganzen Grad, größte Abweichung, Treffer bis ein Grad und die letzten Einträge, neueste zuerst.
public sealed record StationReview(int Site,int Readings,int Bias,int Shift,int Widest,int Hits,IReadOnlyList<StationReading> Recent)  // ↳ Auswertung für das Fenster und die Proben.
{  // ↳ Beginn von StationReview
    public bool Settled=>Readings>=WeatherStation.Enough;  // ↳ Erst ab drei Messungen folgt eine Ortsangabe.
    // Mittlere Abweichung als Satz, etwa „Im Mittel 1,8 °C über der Talprognose“.
    public string BiasText=>Readings==0?"Noch keine Messung an diesem Standort.":  // ↳ Ohne Messung gibt es keine Aussage.
        Bias==0?"Im Mittel genau wie die Talprognose.":  // ↳ Keine regelmäßige Abweichung.
        $"Im Mittel {Math.Abs(Bias)/10},{Math.Abs(Bias)%10} °C {(Bias<0?"unter":"über")} der Talprognose.";  // ↳ Nennt den Mittelwert mit einer Nachkommastelle.
}  // ↳ Ende von StationReview

// Angebot zum Aufstellen oder Umstellen. Vorschau und Buchung rechnen mit derselben Funktion.
public sealed record StationOffer(int Site,decimal Cost,string Place,string Reason)  // ↳ Standort, Preis, Ortsname und Sperrgrund.
{  // ↳ Beginn von StationOffer
    public bool Ok=>Reason=="";  // ↳ Ohne Sperrgrund ist das Angebot ausführbar.
    internal int Day {get;init;}  // ↳ Tag des Angebots.
    internal int Revision {get;init;}  // ↳ Stand des Hofs beim Angebot.
    internal decimal Cash {get;init;}  // ↳ Kassenstand beim Angebot.
}  // ↳ Ende von StationOffer

public sealed partial class Valley  // ↳ Ergänzt das Tal um Talprognose und Wetterstation.
{  // ↳ Beginn von Valley
    // Die Ansage weicht höchstens um die Hälfte von ForecastSpread Grad vom Tal ab. ForecastChannel trennt ihren
    // Fehler von allen anderen Würfen aus Wind.Noise.
    public const int ForecastSpread=3;  // ↳ Spannweite des Vorhersagefehlers in °C.
    const uint ForecastChannel=0x54414C50u;  // ↳ Eigener Kanal „TALP“ für den Vorhersagefehler.

    // Talprognose für einen Tag, an dem das angesagte Wetter weather gilt, in ganzen Grad wie HeatToday.
    public int ValleyForecast(int day,string weather)  // ↳ Rechnet die Ansage aus Kalender, Weltzahl und Wetter.
    {  // ↳ Beginn von ValleyForecast
        int length=Math.Max(1,F.Options.Length),calendar=Math.Max(0,F.Calendar+day-F.Day);  // ↳ Kalenderstelle des Tages wie bei den Angebotstagen.
        var noon=SunPosition.At(calendar/length%4,calendar%length+1,length,12);  // ↳ Sonnenstand zur Mittagszeit wie im Hofklima.
        float air=ClimateGrid.ValleyAir(S.Seed,day,noon.Year,ClimateGrid.Flux(weather));  // ↳ Lufttemperatur des offenen Tals ohne Ort.
        if(weather=="snow")air=MathF.Min(-1,air);  // ↳ Bei Schnee bleibt es wie im Hofklima unter null.
        air+=ForecastSpread*(Wind.Noise(S.Seed^ForecastChannel,day,0)-.5f);  // ↳ Eigener Vorhersagefehler, je Tag fest.
        return (int)MathF.Floor(air);  // ↳ Ganze Grad, abgerundet wie die Hitzetage.
    }  // ↳ Ende von ValleyForecast
    public int ForecastToday=>ValleyForecast(F.Day,F.Weather);  // ↳ Die Ansage vom Vorabend für heute.
    public int ForecastTomorrow=>ValleyForecast(F.Day+1,F.Forecast);  // ↳ Die heutige Ansage für morgen.

    // Standorte für die Station: das Landhaus, eigene Beete, das eigene Gewächshaus und eigene Obstbäume.
    public static bool StationSpot(Site s)=>s.Owner==0&&s.Kind is "hut" or "bed" or "glass" or "apple";  // ↳ Nur eigene Orte mit Pflanzen oder das Haus.
    public IReadOnlyList<Site> StationSites()=>[..S.Sites.Where(StationSpot).OrderBy(s=>s.Kind switch{"hut"=>0,"glass"=>1,"bed"=>2,_=>3}).ThenBy(s=>s.Id)];  // ↳ Haus, Gewächshaus, Beete, Bäume in fester Folge.
    public string StationPlace(Site s)=>s.Kind switch{  // ↳ Name des Standorts im Fenster und in Meldungen.
        "hut"=>"Landhaus","glass"=>"Gewächshaus",  // ↳ Haus und Gewächshaus gibt es je einmal.
        "bed"=>F.Find(s.Id) is {Crop.Length:>0} t?$"Beet {s.Id} · {Content.Goods[t.Crop].Name}":$"Beet {s.Id}",  // ↳ Beete mit Nummer und Kultur.
        _=>$"{FruitName(s.Cultivar)} {s.Id}"};  // ↳ Obstbäume mit Sorte und Nummer.
    // Der Standort, an dem die Station misst. Ein verschwundener Standort zählt bis zum Abend als Landhaus.
    public Site? StationSite=>S.Station is {} w?By(w.Site) is {} s&&StationSpot(s)?s:Home:null;  // ↳ Ohne Station gibt es keinen Standort.

    // Vorschau für den Standort site: Kauf, wenn der Hof noch keine Station hat, sonst kostenloses Umstellen.
    public StationOffer StationOffer(int site)  // ↳ Liefert Preis und Sperrgrund ohne Buchung.
    {  // ↳ Beginn von StationOffer
        var s=By(site);  // ↳ Sucht den gewählten Standort.
        decimal cost=S.Station==null?WeatherStation.Price:0;  // ↳ Nur die erste Station kostet Geld.
        string reason=s==null||!StationSpot(s)?"Die Wetterstation steht am Landhaus, an einem eigenen Beet, im Gewächshaus oder an einem eigenen Obstbaum.":  // ↳ Fremde oder ungeeignete Orte sind gesperrt.
            S.Station!=null&&StationSite?.Id==site?"Die Wetterstation steht bereits dort.":  // ↳ Kein Umstellen an denselben Ort.
            F.Money<cost?$"Für die Wetterstation fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Nennt den fehlenden Betrag.
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Hält den Tagesrahmen des Hauptbuchs ein.
        return new(site,cost,s==null?"":StationPlace(s),reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Hält Tag, Hofstand und Kasse für die Bestätigung fest.
    }  // ↳ Ende von StationOffer

    // Gebucht wird nur das Angebot, das die Spielerin gesehen hat. Ein zweiter Klick oder ein inzwischen geänderter Hof
    // führt zurück zur Auswahl. Umstellen kostet nichts, frühere Einträge behalten ihren Standort.
    public Result ConfirmStation(StationOffer quote)  // ↳ Stellt die Station auf oder um.
    {  // ↳ Beginn von ConfirmStation
        if(quote==null)return No("Wähle den Standort erneut.");  // ↳ Ohne Angebot keine Buchung.
        var offer=StationOffer(quote.Site);  // ↳ Rechnet das Angebot am heutigen Stand neu.
        if(offer!=quote)return No("Der Hof oder die Kasse haben sich geändert. Prüfe den Standort erneut.");  // ↳ Verhindert Doppelkauf und veraltete Preise.
        if(!offer.Ok)return No(offer.Reason);  // ↳ Nennt den Sperrgrund.
        if(S.Station is {} w){  // ↳ Vorhandene Station: nur umstellen.
            w.Site=offer.Site;Revision++;  // ↳ Misst ab heute Abend am neuen Ort.
            return Yes($"Wetterstation umgestellt   ·   {offer.Place}");  // ↳ Meldet den neuen Standort.
        }  // ↳ Ende von Bedingung S.Station is {} w
        Pay("Ausrüstung",offer.Cost,"station");  // ↳ Bucht den Kauf als Gerät über den gemeinsamen Buchungsweg.
        S.Station=new(){Site=offer.Site,Since=F.Day,For=F.Day+1,Forecast=ForecastTomorrow};  // ↳ Merkt die heutige Ansage für die erste Messung morgen Abend.
        Revision++;  // ↳ Neuer Hofstand für alle Angebote.
        return Yes($"Wetterstation aufgestellt   ·   {offer.Place}   ·   −{Euro.Show(offer.Cost)}");  // ↳ Meldet Standort und Preis.
    }  // ↳ Ende von ConfirmStation

    // Am Abend vor den Beeten: Die Station misst die Tagestemperatur an ihrem Standort und schreibt die Ansage vom
    // Vorabend daneben. Danach merkt sie sich die heutige Ansage für morgen. Liest nur Wetter, Kalender und Hofklima.
    void StationEvening()  // ↳ Schreibt einen Abend in die Rückschau.
    {  // ↳ Beginn von StationEvening
        if(S.Station is not {} w)return;  // ↳ Ohne Station gibt es nichts zu messen.
        var site=By(w.Site);  // ↳ Sucht den Standort.
        if(site==null||!StationSpot(site)){  // ↳ Beet oder Baum ist fort oder gehört nicht mehr zum Hof.
            site=Home;w.Site=site.Id;  // ↳ Die Station kommt zurück ans Landhaus.
            F.Log.Events.Add("Wetterstation · Ihr Standort besteht nicht mehr. Sie steht jetzt am Landhaus.");  // ↳ Meldet den Umzug im Tagesbericht.
        }  // ↳ Ende von Bedingung site==null||!StationSpot(site)
        if(w.For==F.Day){  // ↳ Für heute liegt die Ansage vom Vorabend vor.
            int measured=(int)MathF.Floor(ClimateAt(site).Temperature);  // ↳ Tagestemperatur am Standort, abgerundet wie HeatToday.
            var reading=new StationReading(F.Day,site.Id,w.Forecast,measured);  // ↳ Der Eintrag bleibt danach unverändert.
            w.Log.Add(reading);  // ↳ Ergänzt die Rückschau.
            if(w.Log.Count>WeatherStation.Keep)w.Log.RemoveAt(0);  // ↳ Behält höchstens ein Jahr.
            F.Log.Events.Add($"Wetterstation · {StationPlace(site)}: angesagt {w.Forecast} °C, gemessen {measured} °C, {WeatherStation.GapText(reading.Gap)}.");  // ↳ Nennt die Messung im Tagesbericht.
        }  // ↳ Ende von Bedingung w.For==F.Day
        w.For=F.Day+1;w.Forecast=ForecastTomorrow;  // ↳ Merkt die heutige Ansage für die Messung morgen Abend.
    }  // ↳ Ende von StationEvening

    // Rückschau am Standort site, neueste Einträge zuerst. Ändert den Spielstand nicht.
    public StationReview StationReview(int site,int recent=6)  // ↳ Wertet die Einträge eines Standorts aus.
    {  // ↳ Beginn von StationReview
        var log=S.Station?.Log??[];  // ↳ Ohne Station ist die Rückschau leer.
        int n=0,sum=0,widest=0,hits=0;  // ↳ Zählt Messungen, Summe, größte Abweichung und Treffer.
        var rows=new List<StationReading>();  // ↳ Sammelt die neuesten Einträge.
        for(int i=log.Count-1;i>=0;i--){  // ↳ Läuft vom neuesten zum ältesten Eintrag.
            var r=log[i];  // ↳ Liest einen Abend.
            if(r.Site!=site)continue;  // ↳ Andere Standorte zählen nicht mit.
            n++;sum+=r.Gap;widest=Math.Max(widest,Math.Abs(r.Gap));  // ↳ Zählt den Abend.
            if(Math.Abs(r.Gap)<=1)hits++;  // ↳ Bis ein Grad gilt als Treffer.
            if(rows.Count<recent)rows.Add(r);  // ↳ Behält die neuesten Einträge.
        }  // ↳ Ende von Zählschleife
        int bias=n==0?0:(int)Math.Round(sum*10m/n,MidpointRounding.AwayFromZero);  // ↳ Mittlere Abweichung in Zehntelgrad.
        int shift=n==0?0:(int)Math.Round((decimal)sum/n,MidpointRounding.AwayFromZero);  // ↳ Mittlere Abweichung in ganzen Grad.
        return new(site,n,bias,shift,widest,hits,rows);  // ↳ Übergibt die Auswertung.
    }  // ↳ Ende von StationReview
    // Ortsangabe für morgen: Talprognose plus regelmäßige Abweichung am Standort, sobald drei Messungen vorliegen.
    public int? LocalForecast(StationReview review)=>review.Settled?ForecastTomorrow+review.Shift:null;  // ↳ Ohne genug Messungen keine Ortsangabe.
}  // ↳ Ende von Valley
