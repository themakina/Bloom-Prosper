using System.Text.Json.Serialization;  // ↳ Steuert, welche Angaben der Spielstand schreibt.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Hauptbuch des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Rückmeldungen.
namespace Tal;  // ↳ Ordnet die Regenmesser dem Tal zu.

// BP-103.14 · Zwei Regenmesser. Zwei gleiche Messbecher mit 40 mm Skala stehen an frei gewählten Plätzen: im Freiland,
// unter dem Dachüberstand eines eigenen Gebäudes oder in einem eigenen Beet. An jedem Morgen mit Regen sammelt jeder
// Becher die Tagesmenge mal dem Anteil, der an seinem Platz ankommt (RainShadow). Ablesen ist ein kurzer Arbeitsgang am
// Platz, danach ist der Becher leer und ein Eintrag steht in der Rückschau. Werden beide am selben Tag geleert, zeigt das
// Fenster den Unterschied zwischen den Plätzen. Umstellen und Tauschen kosten nichts, gehen aber nur mit leeren Bechern,
// damit jede Menge zu genau einem Platz gehört. Nach dem Tauschen folgt der Unterschied dem Platz und nicht dem Becher.

// Ein Messplatz. Key steht im Spielstand: "open" für das Freiland, "eave:<Ort>:<Seite>" für den Platz unter dem
// Dachüberstand eines Gebäudes (Seite im Gebäudemaß wie RoofShape.Overhang), "bed:<Ort>" für ein eigenes Beet. X und Z
// sind die Weltmeter des Messpunkts, Access ist das Feld, auf dem beim Ablesen gestanden wird.
public sealed record RainSpot(string Key,string Name,string Detail,double X,double Z,Cell Access,int Site=0);  // ↳ Platz mit Anzeige und Zugang.

// Ein Messbecher: Platz, gesammelte Menge in Zehntelmillimetern, Tag des letzten Leerens und ob er übergelaufen ist.
public sealed class RainGauge  // ↳ Zustand eines Bechers im Spielstand.
{  // ↳ Beginn von RainGauge
    public string Spot="open";  // ↳ Schlüssel des Platzes.
    public int Tenths,Since;  // ↳ Inhalt und Tag seit dem Leeren oder Aufstellen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Over;  // ↳ Mehr als 40 mm gefallen, der Rest lief über.
}  // ↳ Ende von RainGauge

// Eine Ablesung: Tag, Becher 1 oder 2, Platz mit Namen zum Zeitpunkt des Ablesens, Menge und Tag des vorigen Leerens.
public sealed record RainReading([property:JsonRequired] int Day,[property:JsonRequired] int Gauge,[property:JsonRequired] string Spot,  // ↳ Wann, welcher Becher, wo.
    [property:JsonRequired] string Name,[property:JsonRequired] int Tenths,[property:JsonRequired] int From)  // ↳ Name, Menge und Beginn des Zeitraums.
{  // ↳ Beginn von RainReading
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Over {get;init;}  // ↳ Übergelaufen, die Menge ist eine Untergrenze.
}  // ↳ Ende von RainReading

public sealed class RainGauges  // ↳ Speicherteil der Regenmesser, nur vorhanden, wenn der Hof welche gekauft hat.
{  // ↳ Beginn von RainGauges
    public const decimal Price=12;  // ↳ Zwei Messbecher zu je 6 €.
    public const int Count=2,Scale=400,Keep=40;  // ↳ Zwei Becher, Skala bis 40,0 mm, Rückschau mit 40 Ablesungen.
    public int Since;  // ↳ Kauftag.
    public List<RainGauge> Units=[];  // ↳ Genau zwei Becher.
    public List<RainReading> Log=[];  // ↳ Ablesungen, älteste zuerst.

    // Form eines Platzschlüssels, ohne zu prüfen, ob der Ort noch steht.
    internal static bool Known(string key,int next)  // ↳ Prüft den Schlüssel beim Laden.
    {  // ↳ Beginn von Known
        if(key=="open")return true;  // ↳ Das Freiland gibt es immer.
        var parts=key?.Split(':');  // ↳ Art, Ort und Seite.
        if(parts is not {Length:2 or 3}||!int.TryParse(parts[1],out int site)||site<=0||site>=next||parts[1]!=site.ToString())return false;  // ↳ Gültige Ortsnummer ohne Zusätze.
        return parts[0]=="bed"&&parts.Length==2||parts[0]=="eave"&&parts.Length==3&&parts[2] is "0" or "1" or "2" or "3";  // ↳ Beet oder Gebäudeseite.
    }  // ↳ Ende von Known
    internal bool Valid(int day,int next)  // ↳ Prüft den Speicherteil beim Laden und Speichern.
    {  // ↳ Beginn von Valid
        if(Since<1||Since>day||Units==null||Units.Count!=Count||Log==null||Log.Count>Keep)return false;  // ↳ Kauftag, zwei Becher, begrenzte Rückschau.
        foreach(var u in Units)  // ↳ Jeder Becher für sich.
            if(u==null||!Known(u.Spot,next)||u.Tenths is <0 or >Scale||u.Over&&u.Tenths!=Scale||u.Since<Since||u.Since>day)return false;  // ↳ Platz, Inhalt und Zeitraum.
        if(Units[0].Spot==Units[1].Spot)return false;  // ↳ Zwei Becher nie am selben Platz.
        int previous=Since;  // ↳ Ablesungen frühestens am Kauftag.
        foreach(var r in Log){  // ↳ Prüft jede Ablesung.
            if(r==null||r.Day<previous||r.Day>day||r.Gauge is <1 or >Count||!Known(r.Spot,next)||string.IsNullOrWhiteSpace(r.Name)||  // ↳ Aufsteigende Tage, Becher, Platz.
               r.Tenths is <0 or >Scale||r.Over&&r.Tenths!=Scale||r.From<Since||r.From>r.Day)return false;  // ↳ Menge und Zeitraum.
            previous=r.Day;  // ↳ Merkt den Tag für die Reihenfolge.
        }  // ↳ Ende von Schleife über Log
        return true;  // ↳ Der Speicherteil ist stimmig.
    }  // ↳ Ende von Valid
    // Menge mit einer Nachkommastelle, etwa „12,4 mm“.
    public static string Show(int tenths)=>$"{tenths/10},{tenths%10} mm";  // ↳ Zehntelmillimeter mit Komma.
}  // ↳ Ende von RainGauges

// Kaufangebot für das Paar Regenmesser. Vorschau und Buchung rechnen mit derselben Funktion.
public sealed record GaugeOffer(decimal Cost,string Reason)  // ↳ Preis und Sperrgrund.
{  // ↳ Beginn von GaugeOffer
    public bool Ok=>Reason=="";  // ↳ Ohne Sperrgrund ist das Angebot ausführbar.
    internal int Day {get;init;}  // ↳ Tag des Angebots.
    internal int Revision {get;init;}  // ↳ Stand des Hofs beim Angebot.
    internal decimal Cash {get;init;}  // ↳ Kassenstand beim Angebot.
}  // ↳ Ende von GaugeOffer

public sealed partial class Valley  // ↳ Ergänzt das Tal um zwei Regenmesser.
{  // ↳ Beginn von Valley
    public RainGauges? Gauges=>S.Gauges;  // ↳ Für Fenster und Proben.
    const float FreeRoof=12;  // ↳ Ab zwölf Metern Abstand zum nächsten Dach gilt ein Feld als frei.

    // Alle Plätze in fester Folge: Freiland, die Seiten der eigenen Gebäude mit Dachüberstand, dann die eigenen Beete.
    public IReadOnlyList<RainSpot> RainSpots()  // ↳ Für die Auswahl im Fenster.
    {  // ↳ Beginn von RainSpots
        var list=new List<RainSpot>{OpenRainSpot()};  // ↳ Das Freiland zuerst.
        foreach(var s in S.Sites.Where(s=>s.Owner==0&&s.BuildAs==null&&RoofShape.Of(s)!=null)  // ↳ Eigene Gebäude mit Dach.
                    .OrderBy(s=>s.Kind switch{"hut"=>0,"kitchen"=>1,"coop"=>2,_=>3}).ThenBy(s=>s.Id))  // ↳ Landhaus zuerst.
            foreach(int side in Enumerable.Range(0,4).OrderBy(i=>Bearing(s,i)))  // ↳ Seiten im Uhrzeigersinn ab Norden.
                if(EaveSpot(s,side) is {} spot)list.Add(spot);  // ↳ Nur Seiten mit Überstand.
        foreach(var b in S.Sites.Where(b=>b.Owner==0&&b.Kind=="bed").OrderBy(b=>b.Id))list.Add(BedSpot(b));  // ↳ Eigene Beete.
        return list;  // ↳ Feste Folge für Vorige und Nächste.
    }  // ↳ Ende von RainSpots
    // Ein Platz nach seinem Schlüssel, null, wenn Gebäude, Seite oder Beet nicht mehr bestehen.
    public RainSpot? RainSpotOf(string key)  // ↳ Löst den Schlüssel am heutigen Hof auf.
    {  // ↳ Beginn von RainSpotOf
        if(key=="open")return OpenRainSpot();  // ↳ Das Freiland gibt es immer.
        var parts=key.Split(':');  // ↳ Art, Ort und Seite.
        if(parts.Length<2||!int.TryParse(parts[1],out int id)||By(id) is not {Owner:0} site)return null;  // ↳ Der Ort fehlt oder gehört nicht zum Hof.
        if(parts[0]=="bed"&&parts.Length==2)return site.Kind=="bed"?BedSpot(site):null;  // ↳ Ein eigenes Beet.
        if(parts[0]=="eave"&&parts.Length==3&&int.TryParse(parts[2],out int side)&&side is >=0 and <=3)return EaveSpot(site,side);  // ↳ Eine Gebäudeseite.
        return null;  // ↳ Unbekannte Form.
    }  // ↳ Ende von RainSpotOf

    // Himmelsrichtung, in die eine Seite nach außen zeigt, in Grad ab Norden im Uhrzeigersinn.
    static int Bearing(Site s,int side)  // ↳ Dreht die Seitennormale ins Tal.
    {  // ↳ Beginn von Bearing
        var (nx,nz)=RoofShape.Outward(side);var shape=s.Shape;  // ↳ Normale im Gebäudemaß.
        var (ax,az)=shape.World(0,0);var (bx,bz)=shape.World(nx,nz);  // ↳ Mitte und ein Meter nach außen.
        return ((int)Math.Round(Math.Atan2(bx-ax,az-bz)*180/Math.PI)+360)%360;  // ↳ Norden ist −Z, Osten +X.
    }  // ↳ Ende von Bearing
    static string SideWord(int degrees)=>CompassWord(Wind.Compass(degrees));  // ↳ Kurzes Wort für die Himmelsrichtung.
    static string CompassWord(string compass)=>compass switch{  // ↳ Ausgeschriebene Himmelsrichtung.
        "N"=>"Nord","NO"=>"Nordost","O"=>"Ost","SO"=>"Südost","S"=>"Süd","SW"=>"Südwest","W"=>"West",_=>"Nordwest"};  // ↳ Acht Richtungen.
    string BuildingName(Site s)=>S.Sites.Count(x=>x.Owner==0&&x.Kind==s.Kind)>1?$"{s.Spec.Name} {s.Id}":s.Spec.Name;  // ↳ Nummer nur bei mehreren gleichen Gebäuden.

    // Platz unter dem Dachüberstand einer Seite, null ohne Überstand. Gestanden wird vor der Dachkante.
    RainSpot? EaveSpot(Site s,int side)  // ↳ Messpunkt und Zugang einer Seite.
    {  // ↳ Beginn von EaveSpot
        if(RoofShape.Of(s) is not {} roof||roof.Overhang(side)<.1f)return null;  // ↳ Ohne mindestens 10 cm Überstand kein geschützter Platz.
        var shape=s.Shape;var (ex,ez)=roof.Eaves(side);var (ox,oz)=RoofShape.Outward(side);  // ↳ Punkt und Richtung im Gebäudemaß.
        var (x,z)=shape.World(ex,ez);  // ↳ Messpunkt im Tal.
        Cell access=s.Door;  // ↳ Ohne freien Platz vor der Seite wird an der Tür abgelesen.
        foreach(float step in new[]{.6f,1.1f,1.6f}){  // ↳ Vor der Dachkante nach außen.
            var (ax,az)=shape.World(ex+ox*(roof.Overhang(side)*.5f+step),ez+oz*(roof.Overhang(side)*.5f+step));  // ↳ Punkt vor der Seite.
            var c=new Cell((int)Math.Floor(ax),(int)Math.Floor(az));  // ↳ Feld dieses Punkts.
            if(c.Inside&&Map.Free(c)&&!s.Has(c)){access=c;break;}  // ↳ Erstes freies Feld außerhalb des Gebäudes.
        }  // ↳ Ende von Schleife über Abstände
        string word=SideWord(Bearing(s,side));  // ↳ Himmelsrichtung der Seite.
        int cm=(int)Math.Round(roof.Overhang(side)*100);  // ↳ Überstand in Zentimetern.
        return new($"eave:{s.Id}:{side}",$"{BuildingName(s)} {word}",$"Unter dem Dach, {cm} cm Überstand",x,z,access,s.Id);  // ↳ Name wie „Landhaus Süd“.
    }  // ↳ Ende von EaveSpot
    RainSpot BedSpot(Site b)=>new($"bed:{b.Id}",$"Beet {b.Id}",F.Find(b.Id) is {Crop.Length:>0} t?$"Im Beet bei {Content.Goods[t.Crop].Name}":"Im freien Beet",b.X,b.Z,b.Door,b.Id);  // ↳ Mitte des Beets, Zugang am Beet.

    // Freiland: das eigene, unbebaute und begehbare Feld mit dem größten Abstand zum nächsten Dach. Ab zwölf Metern gilt
    // jedes Feld als frei, dann zählt die Nähe zur Haustür, danach die Leserichtung. Ändert sich der Hof, wandert der Platz mit.
    RainSpot OpenRainSpot()  // ↳ Wählt den freien Platz am heutigen Hof.
    {  // ↳ Beginn von OpenRainSpot
        var door=Home.Door;Cell best=door;float clear=-1;int near=int.MaxValue;  // ↳ Ohne freies Feld wird an der Haustür gemessen.
        var roofs=Climate.Roofs;  // ↳ Alle Dächer der Karte.
        foreach(var parcel in S.Land.Where(p=>p.Owner==0))  // ↳ Nur eigener Grund.
            for(int z=0;z<ParcelSide;z++)for(int x=0;x<ParcelSide;x++){  // ↳ Jedes Feld der Parzelle.
                var c=new Cell((parcel.Key.X+1)*ParcelSide-36+x,(parcel.Key.Z+1)*ParcelSide-36+z);  // ↳ Weltfeld aus Parzelle und Lage.
                if(!c.Inside||Plot(c)!=parcel.Key||At(c)!=null||!Map.Free(c))continue;  // ↳ Unbebaut und begehbar.
                float d=FreeRoof;  // ↳ Abstand zum nächsten Dach, höchstens zwölf Meter.
                foreach(var (site,roof,_) in roofs){  // ↳ Jedes Dach.
                    var (lx,lz)=site.Shape.Local(c.X+.5,c.Z+.5);  // ↳ Feldmitte im Gebäudemaß.
                    double ox=Math.Max(0,Math.Abs(lx)-roof.RoofX),oz=Math.Max(0,Math.Abs(lz-roof.RoofAt)-roof.RoofZ);  // ↳ Abstand zum Dachrechteck.
                    d=Math.Min(d,(float)Math.Sqrt(ox*ox+oz*oz));  // ↳ Kürzester Abstand.
                }  // ↳ Ende von Schleife über roofs
                int steps=Math.Abs(c.X-door.X)+Math.Abs(c.Z-door.Z);  // ↳ Nähe zur Haustür.
                if(d>clear||d==clear&&steps<near){best=c;clear=d;near=steps;}  // ↳ Freier oder bei gleichem Abstand näher.
            }  // ↳ Ende von Zählschleife
        string detail=clear<0?"An der Haustür":clear>=FreeRoof?"Freie Wiese, kein Dach in 12 m":$"Freie Wiese, {Math.Round(clear):0} m bis zum nächsten Dach";  // ↳ Wie frei der Platz ist.
        return new("open","Freiland",detail,best.X+.5,best.Z+.5,best);  // ↳ Mitte des Felds.
    }  // ↳ Ende von OpenRainSpot

    // Anteil des heutigen Regens am Platz: im Beet das Mittel über das Beet, sonst am Messpunkt in Bodenhöhe.
    public float SpotShare(RainSpot spot)=>spot.Key.StartsWith("bed:",StringComparison.Ordinal)&&By(spot.Site) is {} bed?RainShareOf(bed):Climate.RainShare(spot.X,spot.Z);  // ↳ Dieselbe Rechnung wie für die Beete.

    // Vorschau des Kaufs: zwei Becher zu 12 €. Ein Hof kauft das Paar nur einmal.
    public GaugeOffer GaugeOffer()  // ↳ Liefert Preis und Sperrgrund ohne Buchung.
    {  // ↳ Beginn von GaugeOffer
        decimal cost=RainGauges.Price;  // ↳ Preis des Paars.
        string reason=S.Gauges!=null?"Die Regenmesser stehen schon auf dem Hof.":  // ↳ Nur ein Paar je Hof.
            F.Money<cost?$"Für die Regenmesser fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Nennt den fehlenden Betrag.
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Hält den Tagesrahmen des Hauptbuchs ein.
        return new(cost,reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Hält Tag, Hofstand und Kasse für die Bestätigung fest.
    }  // ↳ Ende von GaugeOffer

    // Kauf: Becher 1 kommt ins Freiland, Becher 2 unter den Dachüberstand des Landhauses an der ersten Seite im
    // Uhrzeigersinn ab Norden. Gebucht wird nur das Angebot, das die Spielerin gesehen hat.
    public Result ConfirmGauges(GaugeOffer quote)  // ↳ Kauft und stellt auf.
    {  // ↳ Beginn von ConfirmGauges
        if(quote==null)return No("Prüfe den Kauf erneut.");  // ↳ Ohne Angebot keine Buchung.
        var offer=GaugeOffer();  // ↳ Rechnet das Angebot am heutigen Stand neu.
        if(offer!=quote)return No("Der Hof oder die Kasse haben sich geändert. Prüfe den Kauf erneut.");  // ↳ Verhindert Doppelkauf und veraltete Preise.
        if(!offer.Ok)return No(offer.Reason);  // ↳ Nennt den Sperrgrund.
        var eave=RainSpots().First(s=>s.Key.StartsWith("eave:",StringComparison.Ordinal));  // ↳ Das Landhaus hat immer einen Überstand.
        Pay("Ausrüstung",offer.Cost,"gauge");  // ↳ Bucht den Kauf als Gerät über den gemeinsamen Buchungsweg.
        S.Gauges=new(){Since=F.Day,Units=[new(){Spot="open",Since=F.Day},new(){Spot=eave.Key,Since=F.Day}]};  // ↳ Beide leer ab heute.
        Revision++;  // ↳ Neuer Hofstand für alle Angebote.
        return Yes($"Zwei Regenmesser aufgestellt   ·   Freiland und {eave.Name}   ·   −{Euro.Show(offer.Cost)}");  // ↳ Meldet Plätze und Preis.
    }  // ↳ Ende von ConfirmGauges

    // Sperrgrund für das Umstellen eines Bechers mit Inhalt.
    static string Unread(int number)=>$"Lies Regenmesser {number} zuerst ab. Seine Menge gehört zum bisherigen Platz.";  // ↳ Menge und Platz bleiben zusammen.

    // Sperrgrund für das Umstellen von Becher number an den Platz key, leer, wenn es geht. Fenster und Umstellen nutzen
    // dieselbe Prüfung.
    public string GaugeMoveBlock(int number,string key)  // ↳ Prüft ohne Wirkung.
    {  // ↳ Beginn von GaugeMoveBlock
        if(S.Gauges is not {} g)return "Kaufe zuerst die Regenmesser.";  // ↳ Ohne Becher nichts umzustellen.
        if(number is <1 or >RainGauges.Count)return "Es gibt Regenmesser 1 und 2.";  // ↳ Nur zwei Becher.
        var unit=g.Units[number-1];var other=g.Units[2-number];  // ↳ Gewählter und anderer Becher.
        if(RainSpotOf(key)==null)return "Diesen Platz gibt es nicht mehr.";  // ↳ Ort ist fort.
        if(unit.Spot==key)return $"Regenmesser {number} steht bereits dort.";  // ↳ Kein Umstellen an denselben Platz.
        if(other.Spot==key)return $"Dort steht Regenmesser {3-number}. Tausche die beiden.";  // ↳ Zwei Becher nie am selben Platz.
        if(unit.Tenths>0||unit.Over)return Unread(number);  // ↳ Erst ablesen.
        return "";  // ↳ Umstellen möglich.
    }  // ↳ Ende von GaugeMoveBlock
    // Stellt Becher number (1 oder 2) an den Platz key. Kostet nichts, verlangt einen leeren Becher.
    public Result PlaceGauge(int number,string key)  // ↳ Umstellen ohne Arbeitsgang.
    {  // ↳ Beginn von PlaceGauge
        string why=GaugeMoveBlock(number,key);if(why!="")return No(why);  // ↳ Dieselbe Prüfung wie im Fenster.
        var unit=S.Gauges!.Units[number-1];var spot=RainSpotOf(key)!;  // ↳ Becher und neuer Platz.
        unit.Spot=key;unit.Since=F.Day;Revision++;  // ↳ Misst ab jetzt am neuen Platz.
        return Yes($"Regenmesser {number} steht jetzt: {spot.Name}");  // ↳ Meldet den neuen Platz.
    }  // ↳ Ende von PlaceGauge

    // Sperrgrund für das Tauschen, leer, wenn beide Becher leer sind.
    public string GaugeSwapBlock()=>S.Gauges is not {} g?"Kaufe zuerst die Regenmesser.":  // ↳ Ohne Becher nichts zu tauschen.
        Enumerable.Range(1,RainGauges.Count).FirstOrDefault(n=>g.Units[n-1].Tenths>0||g.Units[n-1].Over) is int full&&full>0?Unread(full):"";  // ↳ Erst den ersten vollen Becher ablesen.
    // Tauscht die Plätze der beiden Becher. Beide müssen leer sein.
    public Result SwapGauges()  // ↳ Tauschen ohne Arbeitsgang.
    {  // ↳ Beginn von SwapGauges
        string why=GaugeSwapBlock();if(why!="")return No(why);  // ↳ Dieselbe Prüfung wie im Fenster.
        var g=S.Gauges!;  // ↳ Die beiden Becher.
        (g.Units[0].Spot,g.Units[1].Spot)=(g.Units[1].Spot,g.Units[0].Spot);  // ↳ Becher 1 an den Platz von 2 und umgekehrt.
        g.Units[0].Since=g.Units[1].Since=F.Day;Revision++;  // ↳ Beide messen ab heute.
        return Yes($"Regenmesser getauscht   ·   1: {RainSpotOf(g.Units[0].Spot)?.Name}   ·   2: {RainSpotOf(g.Units[1].Spot)?.Name}");  // ↳ Meldet beide Plätze.
    }  // ↳ Ende von SwapGauges

    // Ablesen als Arbeitsgang: hingehen, ablesen, ausleeren. Auch ein leerer Becher lässt sich ablesen, so beginnen beide
    // am selben Tag einen neuen Zeitraum.
    public Result ReadGauge(int number)=>S.Gauges is {} g&&number is >=1 and <=RainGauges.Count&&RainSpotOf(g.Units[number-1].Spot) is {} spot?  // ↳ Zugang des heutigen Platzes.
        Order("rain_gauge",spot.Access,number.ToString()):No(S.Gauges==null?"Kaufe zuerst die Regenmesser.":"Diesen Platz gibt es nicht mehr.");  // ↳ Derselbe Weg wie jeder Auftrag.
    Result StageGaugeReading(List<TaskOrder> jobs,string key)  // ↳ Wird von StageTask aufgerufen.
    {  // ↳ Beginn von StageGaugeReading
        if(jobs.Count!=0)return No("Zum Ablesen zuerst den laufenden Auftrag abschließen.");  // ↳ Ein eigener Arbeitsgang.
        if(S.Gauges is not {} g||!int.TryParse(key,out int n)||n is <1 or >RainGauges.Count)return No("Wähle Regenmesser 1 oder 2.");  // ↳ Nur gekaufte Becher.
        if(RainSpotOf(g.Units[n-1].Spot) is not {} spot)return No("Diesen Platz gibt es nicht mehr.");  // ↳ Ort ist fort.
        if(ReferenceEquals(jobs,Player.Jobs)&&Map.Find(Player.Next??Player.At,spot.Access)==null)return No("Kein Weg zum Regenmesser.");  // ↳ Die Figur muss hinkommen.
        jobs.Add(new("rain_gauge",spot.Access,spot.Site,spot.Key,n));  // ↳ Ort des Platzes als Ziel, Becher als Menge, Platz als Schlüssel.
        return Yes($"{Label("rain_gauge")} vorgemerkt   ·   {spot.Name}");  // ↳ Nennt den Platz.
    }  // ↳ Ende von StageGaugeReading
    // Ein gültiger Ableseauftrag: Becher (Q) vorhanden und noch am Platz des Auftrags (K), Ort und Zugang wie heute.
    internal bool ValidGaugeReading(TaskOrder j)=>S.Gauges is {} g&&j.Q is >=1 and <=RainGauges.Count&&g.Units[j.Q-1].Spot==j.K&&  // ↳ Becher und Platz passen.
        RainSpotOf(j.K) is {} spot&&j==new TaskOrder("rain_gauge",spot.Access,spot.Site,j.K,j.Q);  // ↳ Genau dieser Auftrag.
    Result FinishRainGauge(TaskOrder j)  // ↳ Wird am Ende des Arbeitsgangs aufgerufen.
    {  // ↳ Beginn von FinishRainGauge
        if(!ValidGaugeReading(j))return No("Der Regenmesser steht nicht mehr dort. Nichts abgelesen.");  // ↳ Inzwischen umgestellt oder der Ort ist fort.
        var g=S.Gauges!;var unit=g.Units[j.Q-1];var spot=RainSpotOf(j.K)!;  // ↳ Becher und Platz.
        g.Log.Add(new(F.Day,j.Q,unit.Spot,spot.Name,unit.Tenths,unit.Since){Over=unit.Over});  // ↳ Eintrag mit Menge und Zeitraum.
        if(g.Log.Count>RainGauges.Keep)g.Log.RemoveAt(0);  // ↳ Hält nur die letzten Ablesungen.
        string text=$"Regenmesser {j.Q}   ·   {spot.Name}   ·   {(unit.Over?"über ":"")}{RainGauges.Show(unit.Tenths)} seit Tag {unit.Since}";  // ↳ Meldung vor dem Leeren.
        unit.Tenths=0;unit.Over=false;unit.Since=F.Day;Revision++;  // ↳ Ausgeleert, neuer Zeitraum ab heute.
        return Yes(text);  // ↳ Meldet Platz, Menge und Zeitraum.
    }  // ↳ Ende von FinishRainGauge

    // Am Morgen nach dem Wetterwechsel: Ein verschwundener Platz schickt den Becher leer zurück ins Freiland oder an den
    // ersten freien Platz. An einem Regentag sammelt jeder Becher die Tagesmenge mal dem Anteil an seinem Platz.
    void GaugesAtDawn()  // ↳ Aus NewMorning nach dem Regen im Boden.
    {  // ↳ Beginn von GaugesAtDawn
        if(S.Gauges is not {} g)return;  // ↳ Ohne Becher nichts zu tun.
        for(int n=1;n<=RainGauges.Count;n++){  // ↳ Beide Becher.
            var unit=g.Units[n-1];  // ↳ Dieser Becher.
            if(RainSpotOf(unit.Spot)!=null)continue;  // ↳ Der Platz besteht noch.
            string other=g.Units[2-n].Spot;  // ↳ Platz des anderen Bechers.
            var home=RainSpots().First(s=>s.Key!=other);  // ↳ Freiland oder der erste freie Platz.
            unit.Spot=home.Key;unit.Tenths=0;unit.Over=false;unit.Since=F.Day;  // ↳ Leer am neuen Platz.
            (F.Reports.Count>0?F.Reports[^1].Log:F.Log).Events.Add($"Regenmesser {n} · Sein Platz besteht nicht mehr. Er steht jetzt leer: {home.Name}.");  // ↳ Meldet den Umzug im Bericht der vergangenen Nacht.
        }  // ↳ Ende von Zählschleife
        float rain=RainToday;  // ↳ Tagesmenge im offenen Tal.
        if(rain<=0)return;  // ↳ Nur Regen füllt die Becher.
        foreach(var unit in g.Units){  // ↳ Jeder Becher an seinem Platz.
            int add=(int)MathF.Round(rain*SpotShare(RainSpotOf(unit.Spot)!)*10);  // ↳ Menge in Zehntelmillimetern.
            if(unit.Tenths+add>RainGauges.Scale){unit.Tenths=RainGauges.Scale;unit.Over=true;}  // ↳ Mehr als 40 mm läuft über.
            else unit.Tenths+=add;  // ↳ Sammelt die Menge.
        }  // ↳ Ende von Schleife über Units
    }  // ↳ Ende von GaugesAtDawn

    // Vergleich der beiden Becher, wenn sie seit demselben Tag sammeln, sonst null. Percent ist die Menge von Becher 2 in
    // Prozent von Becher 1, ohne Wert, solange Becher 1 leer ist.
    public (int Since,int First,int Second,int? Percent)? GaugeComparison()  // ↳ Für das Fenster.
    {  // ↳ Beginn von GaugeComparison
        if(S.Gauges is not {} g||g.Units[0].Since!=g.Units[1].Since)return null;  // ↳ Nur bei gleichem Zeitraum vergleichbar.
        int a=g.Units[0].Tenths,b=g.Units[1].Tenths;  // ↳ Beide Mengen.
        return (g.Units[0].Since,a,b,a==0?null:(int)Math.Round(100m*b/a,MidpointRounding.AwayFromZero));  // ↳ Prozent von Becher 2 an Becher 1.
    }  // ↳ Ende von GaugeComparison

    // Hauptwind während des heutigen Regens: Herkunft als Wort aus dem Mittel der Stundenwinde und mittlere Stärke.
    public (string From,float Speed) RainWind()  // ↳ Erklärt, warum eine Seite trocken bleibt.
    {  // ↳ Beginn von RainWind
        var winds=ClimateGrid.RainWinds(S.Seed,F.Day,F.Weather);  // ↳ Dieselben Winde wie für den Regenanteil.
        float x=0,z=0,speed=0;  // ↳ Summen.
        foreach(var w in winds){x+=w.X*w.Speed;z+=w.Z*w.Speed;speed+=w.Speed;}  // ↳ Gewichtet nach Stärke.
        return (CompassWord(new Wind(x,z,0,0).FromCompass),speed/winds.Length);  // ↳ Herkunft wie „Nordwest“ und mittlere Stärke.
    }  // ↳ Ende von RainWind
}  // ↳ Ende von Valley
