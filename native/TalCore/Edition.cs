using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Use the Core's existing bulletin. Opening or filtering it cannot draw a new price.
    public IEnumerable<string> Edition(){  // ↳ Definiert Edition mit Rückgabetyp IEnumerable<string>
        string dry=ChainHeadline() is {Length:>0} chain?chain:StormHeadline() is {Length:>0} storm?storm:HeatWaveHeadline();  // ↳ Initialisiert dry mit je nach ChainHeadline() is… entweder chain oder StormHeadline()…
        string season=SeasonHeadline();  // ↳ Am ersten Tag einer Jahreszeit eine eigene Zeile unter der Wetterlage (BP-103.18).
        string village=VillageLine();  // ↳ Termin im Dorfkalender heute oder in den nächsten drei Tagen (BP-088) und ein bekannter Geburtstag (BP-058.17).
        // In der ersten Woche eines neuen Jahres der Vergleich der vier Höfe (BP-086.04). Er nimmt nur eine freie Kopfzeile:
        // An Tagen mit Wetterlage, Jahreszeit und Dorfleben weicht er, die Seite trägt wie bisher höchstens drei Kopfzeilen.
        string year=(dry!=""?1:0)+(season!=""?1:0)+(village!=""?1:0)<3?YearLine():"";  // ↳ Die Meldung in der Hofpost und die Hofsuche führen auch an solchen Tagen zum Vergleich.
        string local=LocalNews((dry!=""?1:0)+(season!=""?1:0)+(year!=""?1:0)+(village!=""?1:0));  // ↳ Nachricht aus dem Dorf in einer freien Zeile oder an Stelle der Erntezeile (BP-087.01, BP-087.02), der Jahresvergleich zählt mit.
        if(dry!="")yield return dry;  // ↳ Gibt dry als nächsten Wert aus, falls dry!=""
        if(season!="")yield return season;  // ↳ Der Anfang der Jahreszeit steht unter einer Wetterwarnung.
        if(year!="")yield return year;  // ↳ Der Jahresvergleich steht unter dem Anfang des Frühlings.
        if(village!="")yield return village;  // ↳ Das Dorfleben steht unter einer Wetterwarnung.
        if(local!="")yield return local;  // ↳ Die Nachricht aus dem Dorf steht unter dem Termin.
        if(F.World.News.Count==0){  // ↳ Führt den Zweig aus, wenn F.World.News.Count==0
            yield return "Die erste Marktausgabe erscheint nach deinem ersten Tagesabschluss.";  // ↳ Gibt "Die erste Marktausgabe erscheint nach… als nächsten Wert aus
            yield return WeatherLine("Heute");  // ↳ Wetter und Talprognose für heute und morgen.
        }else{  // ↳ Ende von Bedingung F.World.News.Count==0
            // Vier Zeilen passen auf die Seite. Preis und Wetter bleiben. Für Wetterlage, Jahreszeit und Dorfleben weichen von hinten
            // zuerst die Erntezeile und dann die Zeile der Hofküche. Eine Nachricht aus dem Dorf steht in einer freien Zeile oder
            // verdrängt die Erntezeile, die direkt vor dem Wetter steht, nie die Hofküche (BP-087.02).
            var news=F.World.News.Take(4).ToList();  // ↳ Initialisiert news mit eine Liste aus F.World.News.Take(4)
            // Mit der Börse im Tal ersetzt die Börsenzeile die Preiszeile des Kerns, die immer zuerst steht (BP-066.11).
            if(MarketLine() is {Length:>0} market&&news.Count>0)news[0]=market;  // ↳ Talindex und Anlass statt der größten Einzeländerung.
            int room=4-(dry!=""?1:0)-(season!=""?1:0)-(year!=""?1:0)-(village!=""?1:0)-(local!=""?1:0);  // ↳ Zeilen, die neben Wetterlage, Jahreszeit, Jahresvergleich, Dorfleben und Nachricht frei bleiben.
            while(news.Count>room&&news.Count>2)news.RemoveAt(news.Count-2);  // ↳ Entfernt die Zeile vor dem Wetter, solange zu viele Zeilen da sind.
            // Die Wetterzeile des Kerns kennt keine Temperatur. Sie erscheint mit der Talprognose (BP-103.13).
            foreach(string s in news) yield return s.StartsWith("Wetter · ",StringComparison.Ordinal)?WeatherLine("Wetter"):s.Replace("Münzen","€");  // ↳ Ersetzt nur die Wetterzeile, alle anderen Meldungen bleiben.
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Edition
    // Wetter mit Talprognose in ganzen Grad: für heute die Ansage vom Vorabend, für morgen die heutige Ansage. Zwischen
    // Zahl und Einheit steht ein geschütztes Leerzeichen, damit der Umbruch im Talboten „21“ nicht von „°C“ trennt.
    string WeatherLine(string today)=>$"{today} · {Content.Weather[F.Weather]} {ForecastToday}\u00A0°C   /   Morgen · {Content.Weather[F.Forecast]} {ForecastTomorrow}\u00A0°C";  // ↳ Zeile des Talboten, Grad und Zahl bleiben zusammen.
    public (string Text,int Site,string Menu) FarmAdvice(){  // ↳ Definiert FarmAdvice mit Rückgabetyp (string Text,int Site,string Menu)
        if(CreditWarning(true) is {} warning)return (warning+" Öffne die Hofkasse für deinen Ratenplan und Alternativen.",0,"finance");  // ↳ Liefert (warning+" Öffne die Hofkasse für deinen…, falls CreditWarning(true) is {} warning
        if(PendingPurchase is {Carrier:-1,Leg:CargoLeg.Back} back)return ($"{back.Total()-back.Delivered} Stück {Measures.Verb(back.Total()-back.Delivered,"wartet","warten")} im Hauslager auf den Weg zurück zum Fachmarkt. Starte die Fahrt an der Ausgabe oder beende die Rückgabe.",Market.Id,"info");  // ↳ Die Rückgabe wartet im Hauslager auf den Weg, ein Stück mit „wartet“.
        if(PendingPurchase is {Carrier:-1} order)return (order.Total()-order.Delivered==1?"1 bezahlter Artikel wartet im Fachmarkt. Du kannst ihn selbst holen oder Mira beauftragen.":  // ↳ Ein Artikel mit „wartet“ und „ihn“.
            $"{order.Total()-order.Delivered} bezahlte Artikel warten im Fachmarkt. Du kannst sie selbst holen oder Mira beauftragen.",Market.Id,"info");  // ↳ Mehrere Artikel wie bisher, Ziel bleibt der Fachmarkt.
        int due=S.Lots.Where(l=>l.Until==F.Day).Sum(l=>l.N);  // ↳ Initialisiert due mit die Summe für S.Lots.Where(l=>l.Until==F.Day)
        if(due>0)return ($"{due} Stück {Measures.Verb(due,"ist","sind")} heute zum letzten Mal haltbar. Prüfe deinen Vorrat vor Mitternacht.",0,"supply");  // ↳ Ware am letzten Haltbarkeitstag, ein Stück mit „ist“, der Weg führt ins Lager.
        if(Stock>=Capacity)return ("Das Lager ist voll. Schaffe Platz, bevor du erntest.",0,"supply");  // ↳ Liefert ("Das Lager ist voll. Schaffe Platz, bevor…, falls Stock>=Capacity
        var dry=F.Tiles.Where(t=>S.Water.Need(t)>0).OrderBy(t=>t.Soil.Moisture).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Initialisiert dry mit den ersten Treffer oder den Standardwert aus F.Tiles.Where(t=>S.Water…
        if(dry!=null){  // ↳ Führt den Zweig aus, wenn dry!=null
            string next=Player.Jobs.Any(j=>j.Tool=="water"&&j.Id==dry.Id)?"Gießen läuft bereits.":S.Water.Can+S.Water.Well==0?"Das Handwasser ist aufgebraucht.":"Du kannst von Hand gießen.";  // ↳ Initialisiert next mit je nach Player.Jobs.Any(j=>j.Tool… entweder "Gießen läuft… oder S.Water.Can+S…
            return ($"{Valley.Content.Goods[dry.Crop].Name} braucht Wasser. {S.Water.Need(dry)} l füllen den Boden auf. {next}",dry.Id,"info");  // ↳ Liefert ($"{Valley.Content.Goods[dry.Crop].Name}…
        }  // ↳ Ende von Bedingung dry!=null
        if(Diary.SiteEffects&&SaltyBed() is {} saline)  // ↳ Liefert ($"{Content.Goods[saline.Crop].Name} ·…, falls Diary.SiteEffects&&SaltyBed() is {}…
            return ($"{Content.Goods[saline.Crop].Name} · erhöhte Salzfracht. Gieße mit Regenwasser oder prüfe die Aufbereitung im Wasserbuch.",saline.Id,"info");  // ↳ Liefert ($"{Content.Goods[saline.Crop].Name} ·…
        if(F.Tiles.FirstOrDefault(SeedReady) is {} pod)return ($"{Content.Goods[pod.Crop].Name} ist samenreif. Wähle zwischen Frischware und eigener Saat.",pod.Id,"info");  // ↳ Liefert ($"{Content.Goods[pod.Crop].Name} ist…, falls F.Tiles.FirstOrDefault(SeedReady) is {}…
        if(F.Tiles.FirstOrDefault(t=>t.Ready) is {} ripe)return ("Erntereif. Prüfe die Lagerplätze und den Weg zurück zum Haus.",ripe.Id,"info");  // ↳ Liefert ("Erntereif. Prüfe die Lagerplätze und den…, falls F.Tiles.FirstOrDefault(t=>t.Ready) is {}…
        foreach(var (risk,location) in Locations())if(location.Stress)  // ↳ Setzt FarmAdvice fort
            return (Content.Goods[risk.Crop].Name+" · "+location.Message,risk.Id,"info");  // ↳ Liefert (Content.Goods[risk.Crop].Name+" · "…
        if(F.Tiles.FirstOrDefault(t=>t.Crop=="") is {} empty)return ("Freies Beet. Ein Wechsel der Pflanzenfamilie kann die Güte erhöhen.",empty.Id,"info");  // ↳ Liefert ("Freies Beet. Ein Wechsel der…, falls F.Tiles.FirstOrDefault(t=>t.Crop=="") is…
        if(F.Tiles.Count>0)return ("Die Beete sind versorgt. Prüfe vor dem Tagesabschluss noch die Haltbarkeit deiner Vorräte.",0,"supply");  // ↳ Liefert ("Die Beete sind versorgt. Prüfe vor dem…, falls F.Tiles.Count>0
        return ("Lege ein Beet in Brunnen- oder Hausnähe an. Kurze Wege sparen Zeit beim Gießen und Ernten.",0,"garden");  // ↳ Liefert ("Lege ein Beet in Brunnen- oder Hausnähe…
    }  // ↳ Ende von FarmAdvice
}  // ↳ Ende von Valley
