using Bloom;  // ↳ Importiert Bloom für Kalender und Jahreszeitennamen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Winterruhe eines Obstbaums vom ersten Herbsttag bis zum sichtbaren Austrieb (BP-103.04). Kältestunden zwischen
// 0 und 7,2 °C beenden die Ruhe, danach treiben Gradstunden über 4,5 °C den Baum aus. Fehlt der Eintrag, hat der
// Baum noch keinen eigenen Herbst erlebt und treibt wie bisher mit dem Kalender aus.
public sealed class TreeRest  // ↳ Hält den Stand eines Baums bis zum nächsten Herbst.
{  // ↳ Beginn von TreeRest
    // Erster Herbsttag dieser Ruhe, Morgen nach dem Ende der Ruhe und Morgen des sichtbaren Austriebs (0 = noch nicht).
    public int Since,Ended,Bud;  // ↳ Alle drei Angaben sind Spieltage wie F.Day.
    // Kältestunden bis zum Austrieb und Gradstunden über 4,5 °C nach dem Ende der Ruhe, jeweils ganze Stunden.
    public int Chill,Heat;  // ↳ Ganze Zahlen halten Speicherstand und Vergleich exakt.
    // Kältesumme und Austrieb des vorigen Winters zum Vergleich am Baum (0 = kein beobachteter Winter).
    public int LastChill,LastBud;  // ↳ Wird beim nächsten Herbst aus dem abgeschlossenen Stand übernommen.
    // Prüft die Reihenfolge Herbst, Ende der Ruhe, Austrieb und schließt Wärme vor dem Ende der Ruhe aus.
    public bool Valid(int day)=>Since>=1&&Since<day&&Chill>=0&&Heat>=0&&LastChill>=0&&LastBud>=0&&LastBud<Since&&  // ↳ Die Ruhe beginnt in einer vergangenen Nacht.
        (Ended==0?Heat==0&&Bud==0:Ended>Since&&Ended<=day&&(Bud==0||Bud>=Ended&&Bud<=day));  // ↳ Ohne Ende der Ruhe gibt es weder Wärme noch Austrieb.
}  // ↳ Ende von TreeRest
// Bedarf einer Baumart: Kältestunden bis zum Ende der Ruhe, danach Gradstunden über 4,5 °C bis zum Austrieb.
public sealed record RestNeed(int Chill,int Heat);  // ↳ Feste Werte je Frucht, siehe RestNeeds.

public sealed partial class Valley  // ↳ Ergänzt den Hof um die Winterruhe der Obstbäume.
{  // ↳ Beginn von Valley
    public const double ChillLow=0,ChillHigh=7.2,HeatBase=4.5;  // ↳ Kältestunden zählen zwischen 0 und 7,2 °C, Wärme ab 4,5 °C.
    // Kältebedarf: untere Grenze der Spanne aus UC ANR Home Orchard (Stunden unter 7,2 °C) für übliche Sorten.
    // Wärmebedarf: an den verdichteten Frühling des Spiels angepasst, damit die Arten in der Reihenfolge Aprikose,
    // Pfirsich, Kirsche, Zwetschge, Birne, Apfel, Quitte und Granatapfel austreiben. Quelle und Grenzen in Funktionen.psv, BP-103.04.
    public static readonly IReadOnlyDictionary<string,RestNeed> RestNeeds=new Dictionary<string,RestNeed>{  // ↳ Ein Eintrag je Baumfrucht.
        ["apple"]=new(1200,300),["quince"]=new(300,700),["plum"]=new(800,250),  // ↳ Apfel, Quitte und Zwetschge.
        ["apricot"]=new(700,75),["peach"]=new(650,150),["pomegranate"]=new(200,1400),  // ↳ Aprikose, Pfirsich und Granatapfel.
        ["cherry"]=new(1100,200),["pear"]=new(1200,275)};  // ↳ Süßkirsche und Birne: untere Grenzen der Kältespanne nach UC ANR, Wärme zwischen Pfirsich und Zwetschge bzw. Zwetschge und Apfel.
    // Wild- und Waldbäume ruhen je Art gemeinsam im Klima am Hof, ohne Schatten einzelner Stämme. Die Werte sind
    // Richtwerte für die Austriebsfolge in Mitteleuropa: Gebüsch und Jungwuchs vor Ahorn, Ahorn vor Buche und
    // Laubwald. Sie sind wie der Wärmebedarf der Obstbäume an den verdichteten Frühling angepasst, nicht gemessen.
    public static readonly IReadOnlyDictionary<string,RestNeed> WildNeeds=new Dictionary<string,RestNeed>{  // ↳ Feste Reihenfolge für Speicherstand und Bild.
        ["shrub"]=new(400,100),["maple"]=new(800,200),["beech"]=new(1200,450)};  // ↳ Gebüsch, Ahorn, Buche mit Laubwald.
    public static readonly IReadOnlyDictionary<string,string> WildNames=new Dictionary<string,string>{  // ↳ Namen für Texte und Proben.
        ["shrub"]="Gebüsch",["maple"]="Ahorn",["beech"]="Buche"};  // ↳ Wie die Gruppen der Landschaft.
    public static RestNeed NeedOf(TreeFruit fruit)=>RestNeeds[fruit.Key];  // ↳ Jede Frucht aus TreeFruits hat einen Bedarf, siehe Prüfung im Kernlauf.
    public RestNeed NeedOf(FruitTree t)=>NeedOf(FruitOn(t));  // ↳ Bedarf nach der Frucht der gepflanzten Sorte.
    // Ein Spieljahr steht für 365,25 Tage, eine Jahreszeit für ein Viertel davon. So bleibt die Kältesumme eines
    // Winters bei jeder Länge der Jahreszeit gleich groß.
    public double HoursPerDay=>24*365.25/(4*F.Options.Length);  // ↳ Bei 14 Tagen je Jahreszeit gut 156 Stunden je Spieltag.
    // Dreiecksverfahren (UC IPM): Die Temperatur steigt von der Nachttiefe gerade zur Tageswärme und fällt ebenso.
    // Anteil des Tages zwischen lo und hi. Nur Grundrechenarten, damit Linux und Windows gleich rechnen.
    public static double ShareBetween(double low,double high,double lo,double hi)  // ↳ Liefert einen Wert von 0 bis 1.
    {  // ↳ Beginn von ShareBetween
        if(high<=low)return low>=lo&&low<hi?1:0;  // ↳ Ein gleichbleibender Tag liegt ganz im Band oder ganz daneben.
        return Math.Max(0,Math.Min(high,hi)-Math.Max(low,lo))/(high-low);  // ↳ Überlappung des Bands mit dem Tagesgang, bezogen auf dessen Spanne.
    }  // ↳ Ende von ShareBetween
    // Mittlere Grad über der Basis im selben Tagesgang. Liegt die Basis innerhalb, zählt nur die Spitze des Dreiecks.
    public static double MeanAbove(double low,double high,double basis)  // ↳ Liefert Grad, die über den Tag gemittelt über der Basis liegen.
    {  // ↳ Beginn von MeanAbove
        if(high<=basis)return 0;  // ↳ Ein kalter Tag bringt keine Wärme.
        if(low>=basis)return (low+high)/2-basis;  // ↳ Ein ganz warmer Tag zählt mit seinem Mittel.
        return (high-basis)*(high-basis)/(2*(high-low));  // ↳ Fläche der Dreiecksspitze über der Basis, geteilt durch die Tagesdauer.
    }  // ↳ Ende von MeanAbove
    int RestHours(double share)=>(int)Math.Round(HoursPerDay*share);  // ↳ Rundet je Nacht auf ganze Stunden.
    // Jede Nacht: Ab dem ersten Herbsttag beginnt jeder Baum eine neue Ruhe. Kältestunden zählen bis zum Austrieb,
    // Gradstunden erst nach dem Ende der Ruhe. Austrieb frühestens zum ersten Frühlingsmorgen, spätestens zum ersten
    // Sommermorgen, dann auch ohne volle Kältesumme. Die Nacht am Baum folgt der Frostnacht am Ort (SiteNight).
    void RestNight()  // ↳ Läuft vor dem Wachstum der Obstbäume im Tageswechsel.
    {  // ↳ Beginn von RestNight
        int length=F.Options.Length;  // ↳ Tage je Jahreszeit im laufenden Spiel.
        bool spring=F.Season==0||F.Season==3&&F.Date==length;  // ↳ Morgen nach dieser Nacht liegt im Frühling.
        bool latest=F.Season==0&&F.Date==length;  // ↳ Morgen nach dieser Nacht ist der erste Sommermorgen.
        foreach(var t in S.Trees){  // ↳ Jeder Obstbaum für sich, am eigenen Standort.
            if(F.Season==2&&t.Rest is null or {Bud:>0})t.Rest=NextRest(t.Rest);  // ↳ Im Herbst beginnt eine neue Ruhe, auch für neu gepflanzte Bäume.
            if(t.Rest is not {Bud:0} rest||By(t.Id) is not {} site)continue;  // ↳ Ausgetriebene Bäume warten auf den nächsten Herbst.
            float high=ClimateAt(site).Temperature;  // ↳ Tageswärme am Standort mit Schatten, Pflaster und Nässe.
            RestStep(rest,NeedOf(t),SiteNight(high),high,spring,latest);  // ↳ Dieselbe Nachttiefe wie im Frostmodell an diesem Ort.
        }  // ↳ Ende von Schleife über S.Trees
        WildNight(spring,latest);  // ↳ Danach die Wild- und Waldbäume im Klima am Hof.
    }  // ↳ Ende von RestNight
    // Neue Ruhe ab der ersten Herbstnacht. Kältesumme und Austrieb des vorigen Winters bleiben zum Vergleich.
    TreeRest NextRest(TreeRest? last)=>new(){Since=F.Day,LastChill=last?.Chill??0,LastBud=last?.Bud??0};  // ↳ Gilt für Obst- und Waldbäume.
    // Eine Nacht für einen Baum oder eine Waldbaumart: Kälte bis zum Austrieb, Wärme erst nach dem Ende der Ruhe.
    void RestStep(TreeRest rest,RestNeed need,int low,float high,bool spring,bool latest)  // ↳ Gemeinsame Regel, damit Obst und Wald gleich rechnen.
    {  // ↳ Beginn von RestStep
        rest.Chill+=RestHours(ShareBetween(low,high,ChillLow,ChillHigh));  // ↳ Kältestunden zählen bis zum Austrieb weiter.
        if(rest.Ended>0)rest.Heat+=RestHours(MeanAbove(low,high,HeatBase));  // ↳ Wärme zählt erst nach dem Ende der Ruhe.
        else if(rest.Chill>=need.Chill)rest.Ended=F.Day+1;  // ↳ Die Ruhe endet zum nächsten Morgen.
        if(latest&&rest.Ended==0)rest.Ended=F.Day+1;  // ↳ Zu wenig Kälte: Die Ruhe endet spätestens mit dem Frühling.
        if(rest.Ended>0&&(spring&&rest.Heat>=need.Heat||latest))rest.Bud=F.Day+1;  // ↳ Sichtbarer Austrieb zum nächsten Morgen.
    }  // ↳ Ende von RestStep
    // Wild- und Waldbäume: je Art eine Ruhe im Tagesgang am Hof (Tageswärme am Haus, Nachttiefe wie im Frostmodell).
    // Ältere Spielstände ohne Eintrag folgen bis zum ersten Herbst dem Kalender.
    void WildNight(bool spring,bool latest)  // ↳ Aus RestNight.
    {  // ↳ Beginn von WildNight
        if(F.Season==2){  // ↳ Im Herbst beginnt für jede Art eine neue Ruhe.
            var wild=S.WildRest??=[];  // ↳ Legt die Einträge beim ersten Herbst an.
            foreach(var kind in WildNeeds.Keys)  // ↳ Immer in derselben Reihenfolge.
                if(wild.GetValueOrDefault(kind) is null or {Bud:>0})wild[kind]=NextRest(wild.GetValueOrDefault(kind));  // ↳ Ausgetriebene Arten beginnen neu.
        }  // ↳ Ende von Bedingung F.Season==2
        if(S.WildRest is not {} rests)return;  // ↳ Noch kein Herbst beobachtet.
        float high=ClimateAt(Home).Temperature;  // ↳ Tageswärme am Hof.
        int low=SiteNight(high);  // ↳ Am Haus genau die Nacht des Frostmodells.
        foreach(var (kind,rest) in rests)if(rest.Bud==0)RestStep(rest,WildNeeds[kind],low,high,spring,latest);  // ↳ Nur Arten in Ruhe.
    }  // ↳ Ende von WildNight
    // Sichtbarer Stand der Krone im Frühling als Anteil des Frühlings bis zum Austrieb: 0 = treibt mit dem ersten
    // Frühlingsmorgen aus, 1 = noch in Winterruhe. Außerhalb des Frühlings und ohne beobachtete Ruhe null, dann gilt
    // der Kalender. Die Kronen-Shader lesen genau diesen Wert (Tal/Leafout).
    public float? Leafout(FruitTree t)=>SpringShare(t.Rest);  // ↳ Gemeinsamer Wert für Bild und Proben.
    // Derselbe Wert für eine Art der Wild- und Waldbäume (WildNeeds), gelesen von den Kronen der Landschaft.
    public float? WildLeafout(string kind)=>SpringShare(S.WildRest?.GetValueOrDefault(kind));  // ↳ Ohne Eintrag gilt der Kalender.
    float? SpringShare(TreeRest? observed)  // ↳ Anteil des Frühlings bis zum Austrieb.
    {  // ↳ Beginn von SpringShare
        if(F.Season!=0||observed is not {} rest)return null;  // ↳ Nur der Frühling hängt an der Winterruhe.
        if(rest.Bud==0||rest.Bud>F.Day)return 1;  // ↳ Noch in Ruhe: Die Krone bleibt kahl.
        int date=F.Date-1-(F.Day-rest.Bud);  // ↳ Frühlingstag des Austriebs, ab 0 gezählt.
        return Math.Clamp(date,0,F.Options.Length)/(float)F.Options.Length;  // ↳ Ein Austrieb vor dem Frühling zählt wie der erste Morgen.
    }  // ↳ Ende von SpringShare
    // Austrieb in diesem Jahr schon sichtbar? Im Herbst und Winter ruht jeder beobachtete Baum.
    public bool Sprouted(FruitTree t)=>t.Rest is {} rest?rest.Bud>0&&rest.Bud<=F.Day:F.Season is 0 or 1;  // ↳ Ohne Beobachtung gilt der Kalender.
    // Tag als "5. Frühlingstag", aus einem früheren Spieljahr mit dessen Nummer wie in der Kopfzeile. Das Spieljahr
    // beginnt mit dem Frühling, der Winter vor dem Austrieb gehört also zum Vorjahr. Zahlen mit Tausenderpunkt.
    static readonly string[] SeasonDays=["Frühlingstag","Sommertag","Herbsttag","Wintertag"];  // ↳ Zusammengesetzte Namen in der Reihenfolge von F.Season.
    static readonly System.Globalization.CultureInfo German=System.Globalization.CultureInfo.GetCultureInfo("de-DE");  // ↳ Unabhängig von der Spracheinstellung des Rechners.
    static string Hours(int n)=>n.ToString("N0",German);  // ↳ Zum Beispiel 1.200.
    string RestDay(int day)  // ↳ Benennt einen Spieltag mit Jahreszeit und Datum.
    {  // ↳ Beginn von RestDay
        int calendar=Math.Max(0,F.Calendar+day-F.Day),length=F.Options.Length;  // ↳ Kalenderstand dieses Tags.
        string name=$"{calendar%length+1}. {SeasonDays[calendar/length%4]}";  // ↳ Zum Beispiel 5. Frühlingstag.
        int year=calendar/(4*length)+1;  // ↳ Spieljahr dieses Tags, gezählt wie F.Year.
        return year<F.Year?$"{name} in Jahr {year}":name;  // ↳ Zum Beispiel 11. Wintertag in Jahr 1.
    }  // ↳ Ende von RestDay
    // Eine Zeile für die Standortansicht: Stand der Winterruhe, Bedarf der Baumart und der vorige Winter.
    public string RestNote(FruitTree t)  // ↳ Text ohne Zahlen aus dem Bild, nur aus dem Spielstand.
    {  // ↳ Beginn von RestNote
        var need=NeedOf(t);var fruit=FruitOn(t);  // ↳ Bedarf und Name der Baumart.
        string chill=$"{Hours(need.Chill)} Kältestunden zwischen 0 und 7,2 °C";  // ↳ Bedarf bis zum Ende der Ruhe.
        if(t.Rest is not {} rest)return $"{fruit.Tree} · braucht {chill}, dann {Hours(need.Heat)} Gradstunden über 4,5 °C bis zum Austrieb · gezählt ab dem ersten Herbsttag";  // ↳ Noch kein eigener Herbst.
        string before=rest.LastBud>0?$" · voriger Winter {Hours(rest.LastChill)} Kältestunden, Austrieb am {RestDay(rest.LastBud)}":"";  // ↳ Vergleich mit dem vorigen Winter.
        if(rest.Ended==0)return $"Winterruhe · {Hours(rest.Chill)} von {chill} seit dem {RestDay(rest.Since)}"+before;  // ↳ Kälte fehlt noch.
        if(rest.Bud==0)return $"Ruhe beendet am {RestDay(rest.Ended)} · {Hours(rest.Heat)} von {Hours(need.Heat)} Gradstunden über 4,5 °C bis zum Austrieb · {Hours(rest.Chill)} Kältestunden"+before;  // ↳ Wartet auf Wärme.
        return $"Ausgetrieben am {RestDay(rest.Bud)} · Ruhe beendet am {RestDay(rest.Ended)} · {Hours(rest.Chill)} Kältestunden"+before;  // ↳ Stand bis zum nächsten Herbst.
    }  // ↳ Ende von RestNote
}  // ↳ Ende von Valley
