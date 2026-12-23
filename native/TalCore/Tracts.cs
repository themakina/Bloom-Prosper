using Bloom;  // ↳ Waren, Euro und Ergebnisse des Spielkerns.
using static Bloom.Result;  // ↳ Yes und No für Vorschau und Abrechnung.
using System.Text.Json.Serialization;  // ↳ Das Feld der Landkarte fehlt im Spielstand, bis das erste Gebiet erkundet ist.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.01 · Landkarte mit Nebel, erste Stufe der offenen Welt. Rund um den Hof liegt die Gegend in Gebieten von
// 72 × 72 m, so groß wie das Hofraster. Gebiet (0,0) ist der Hof, daneben liegen das Dorf mit Fachmarkt und Wohnviertel
// und die drei Orte des Umlands am Wanderweg (BP-093). Alles andere liegt im Nebel. Jedes Gebiet folgt fest aus Startwert
// und Lage: Landschaft, Flurname, höchstens ein Ort wie Quelle, Alte Linde oder Weiler und die Funde je Jahreszeit aus
// dem Katalog des Umlands. Der Spielstand hält nur fest, was die Hofperson schon erkundet hat. So ist die Gegend nach
// außen offen, ohne dass der Spielstand wächst, solange niemand hingeht. Erkundet wird mit dem vorhandenen Streifzug
// (Auftrag „foray“), dessen Ort hier ein Gebiet ist, etwa „gebiet:2,-1“. Gehzeit, Ausgang am Hofrand, Vorschau,
// Sperrgründe, feste Funde, Lager, Frist und Heimweg folgen denselben Regeln wie beim Streifzug ins Umland. Ein Gang je
// Gebiet und Tag, zurück vor der Dämmerung um 21 Uhr, damit reicht ein Tag etwa zehn Gebiete weit. Norden ist −Z wie im
// ganzen Spiel, Osten +X.

// Ein Gebiet in ganzen 72-m-Schritten. (0,0) ist der Hof, (1,0) liegt östlich, (0,−1) nördlich davon.
public readonly record struct Tract(int X,int Z)  // ↳ Lage in der Gegend, unabhängig vom Spielstand.
{  // ↳ Beginn von Tract
    public const int Size=72;  // ↳ Kantenlänge in Metern, gleich dem Hofraster.
    public const string Prefix="gebiet:";  // ↳ Vorsatz des Orts im Auftrag des Streifzugs, etwa „gebiet:2,-1“.
    public string Id=>$"{X},{Z}";  // ↳ Schlüssel im Spielstand, etwa „2,-1“.
    public string Key=>Prefix+Id;  // ↳ Ort im Auftrag des Streifzugs.
    public int Ring=>Math.Max(Math.Abs(X),Math.Abs(Z));  // ↳ Abstand vom Hof in Gebieten, auch über Eck.
    public bool Touches(Tract o)=>this!=o&&Math.Max(Math.Abs(X-o.X),Math.Abs(Z-o.Z))==1;  // ↳ Grenzt an, auch über Eck.
    public Cell Middle=>new(X*Size,Z*Size);  // ↳ Mitte in Feldern des Hofrasters, beim Hof das Feld 0/0.
    public static Tract Of(Cell c)=>new(Down(c.X+Cell.Half),Down(c.Z+Cell.Half));  // ↳ Gebiet eines Felds, auch außerhalb des Hofs.
    static int Down(int v)=>v>=0?v/Size:-((Size-1-v)/Size);  // ↳ Rundet auch negative Werte nach unten ab.
    // Liest „2,-1“ oder „gebiet:2,-1“ in genau dieser Schreibweise. Alles andere, auch „+2“ oder „02“, ergibt null.
    public static Tract? FromKey(string? key)=>key!=null&&key.StartsWith(Prefix,StringComparison.Ordinal)?Parse(key):null;  // ↳ Gebiet aus dem Ort eines Auftrags, nur mit Vorsatz.
    public static Tract? Parse(string? text){  // ↳ Für Auftrag, Spielstand und Ladeprüfung.
        if(text==null)return null;  // ↳ Kein Text, kein Gebiet.
        string body=text.StartsWith(Prefix,StringComparison.Ordinal)?text[Prefix.Length..]:text;  // ↳ Vorsatz des Auftrags abtrennen.
        int comma=body.IndexOf(',');  // ↳ Trenner zwischen X und Z.
        if(comma<1||comma>5||body.Length-comma>6)return null;  // ↳ Höchstens vier Ziffern mit Vorzeichen je Achse.
        if(!int.TryParse(body.AsSpan(0,comma),System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int x)||  // ↳ Erste Zahl.
            !int.TryParse(body.AsSpan(comma+1),System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out int z))return null;  // ↳ Zweite Zahl.
        var t=new Tract(x,z);  // ↳ Gelesenes Gebiet.
        return t.Id==body&&t.Ring<=Countryside.Reach?t:null;  // ↳ Nur die eine Schreibweise und nur innerhalb der Reichweite des Spielstands.
    }  // ↳ Ende von Parse
}  // ↳ Ende von Tract

// Landschaft eines Gebiets: Name, Farbe auf der Karte, Waren je Jahreszeit aus dem Katalog des Umlands und Hinweis.
public sealed record Landform(string Key,string Name,string Color,string[][] Goods,string Note);  // ↳ Goods[0] ist der Frühling, Goods[3] der Winter.

// Ein Ort in einem Gebiet: Name, Landschaften, in denen er vorkommt, und Text im Fenster.
public sealed record Sight(string Key,string Name,string[] Forms,string Note);  // ↳ Höchstens einer je Gebiet.

// Was die Karte über ein Gebiet weiß.
public enum TractLevel{Fog,Seen,Known,Farm,Village,Outskirts}  // ↳ Nebel, überblickt, erkundet, Hof, Dorf und Ort des Umlands.

// Ansicht eines Gebiets für Karte und Proben. Name, Ort und Tag stehen erst nach dem Erkunden fest.
public sealed record TractView(Tract Tract,TractLevel Level,Landform? Form,string Name,Sight? Sight,string Mark,int Day,RelicSite? Site=null)  // ↳ Mark ist der Name des Orts, Day der Tag der Erkundung, Site der verlassene Ort (BP-012.02).
{  // ↳ Beginn von TractView
    public bool Explored=>Level>=TractLevel.Known;  // ↳ Erkundet oder von Beginn an bekannt.
}  // ↳ Ende von TractView

// Spielstand der Landkarte. Fehlt bis zum ersten erkundeten Gebiet.
public sealed class SurveyBook  // ↳ Erkundete Gebiete, Besuche und Vorräte je Jahreszeit.
{  // ↳ Beginn von SurveyBook
    public int Since,Trips,Term;  // ↳ Tag der ersten Erkundung, Zahl der Gänge in Gebiete und Jahreszeit der Vorratszähler.
    public Dictionary<string,int> Explored=[];  // ↳ Tag der Erkundung je Gebiet, Schlüssel „x,z“.
    public Dictionary<string,int> Visited=[];  // ↳ Letzter Besuchstag je Gebiet.
    public Dictionary<string,int> Taken=[];  // ↳ In der Jahreszeit Term heimgebrachte Stück je Gebiet und Ware, Schlüssel „x,z|ware“.
    public Dictionary<string,int> Found=[];  // ↳ Seit der ersten Erkundung aus Gebieten heimgebrachte Stück je Ware.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Searched;  // ↳ Tag, an dem ein Behältnis eines verlassenen Orts durchsucht wurde, Schlüssel „x,z|nummer“. Fehlt bis zum ersten Behältnis, so laden Bücher ohne Fundstellen unverändert (BP-012.02).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,string>? Relics;  // ↳ Gefundene Fundstücke mit dem Behältnis, aus dem sie stammen. Fehlt bis zum ersten Fundstück (BP-012.02).
}  // ↳ Ende von SurveyBook

// Feste Daten der Gegend: acht Landschaften, sechzehn Orte und die Bausteine der Flurnamen.
public static class Countryside  // ↳ Katalog und Erzeugung ohne Spielstand.
{  // ↳ Beginn von Countryside
    public const int Work=30;  // ↳ Spielminuten im Gebiet zum Umsehen und Sammeln.
    public const double Pace=2.4;  // ↳ Meter je Spielminute auf Feldwegen, wie das Gehen auf den Wegen am Hof.
    public const int Reach=40;  // ↳ Größter Abstand in Gebieten, den ein Spielstand kennen darf. Ein Tag reicht etwa zehn Gebiete weit.
    public const int Lookout=3;  // ↳ Ein Aussichtspunkt überblickt drei Gebiete in jede Richtung.
    public const int Chance=42;  // ↳ Anteil der Gebiete mit einem Ort in Prozent.
    public const string Overlook="aussicht";  // ↳ Schlüssel des Aussichtspunkts.
    public static readonly Landform[] Landforms=[  // ↳ Reihenfolge der Legende auf der Karte.
        new("wiese","Wiese","9fbf62",[["loewenzahn"],["holunderbluete"],["holunderbeere"],[]],  // ↳ Offene Wiesen mit Holunder am Heckenrand.
            "Offene Wiesen mit Holunder am Rand. Im Frühling Löwenzahn, im Sommer Blüten, im Herbst Beeren."),  // ↳ Hinweis im Fenster.
        new("feld","Felder","d6c06f",[[],[],[],[]],  // ↳ Äcker der Nachbarhöfe, nichts zum Sammeln.
            "Äcker der Nachbarhöfe. Hier wächst nichts für deinen Korb, aber es gibt Wege, Scheunen und Weiler."),  // ↳ Hinweis im Fenster.
        new("laubwald","Laubwald","5e8d45",[["baerlauch"],["heidelbeere"],["marone"],["schlehe"]],  // ↳ Wie der Talwald je Jahreszeit eine Ware.
            "Buchen und Eichen mit Hecken am Saum. Bärlauch, Heidelbeeren, Maronenpilze und Schlehen wie im Talwald."),  // ↳ Hinweis im Fenster.
        new("nadelwald","Nadelwald","3d664c",[[],["heidelbeere"],["marone"],[]],  // ↳ Fichten mit Beeren und Pilzen.
            "Dunkle Fichten auf den Höhen. Im Sommer Heidelbeeren im Unterholz, im Herbst Maronenpilze."),  // ↳ Hinweis im Fenster.
        new("hecken","Heckenhang","b3ad5e",[["loewenzahn"],["holunderbluete"],["holunderbeere"],["hagebutte"]],  // ↳ Wie der Talhang je Jahreszeit eine Ware.
            "Trockene Hänge mit Wildrosen und Holunder. Löwenzahn, Holunderblüten, Holunderbeeren und Hagebutten wie am Talhang."),  // ↳ Hinweis im Fenster.
        new("aue","Bachaue","74ad86",[["baerlauch"],["holunderbluete"],["holunderbeere"],["schlehe"]],  // ↳ Auwald am Bach.
            "Ein Bach mit Erlen und Auwald. Bärlauch im Frühling, Holunder im Sommer und Herbst, Schlehen nach dem Frost."),  // ↳ Hinweis im Fenster.
        new("weiher","Weiher","6b9cc0",[[],[],[],[]],  // ↳ Stilles Wasser, nichts zum Sammeln.
            "Ein stiller Weiher mit Schilf. Zum Sammeln gibt es hier nichts, aber am Ufer liegt oft ein Ort zum Entdecken."),  // ↳ Hinweis im Fenster, ohne Funde.
        new("fels","Felskuppe","a8a08e",[[],[],[],["schlehe","hagebutte"]],  // ↳ Kahle Kuppe mit Hecken.
            "Kahle Kuppen mit Schlehen und Wildrosen. Erst nach dem Frost lohnt der Weg für Schlehen und Hagebutten."),  // ↳ Hinweis im Fenster.
    ];  // ↳ Ende von Landforms
    public static readonly Sight[] Sights=[  // ↳ Orte, die ein Gebiet haben kann. Neue Orte nur hinten anfügen, die Wahl nutzt den Index.
        new("quelle","Quelle",["laubwald","nadelwald","aue","fels"],"Klares Wasser tritt zwischen moosigen Steinen hervor. Wanderer füllen hier ihre Flaschen."),  // ↳ Wald, Aue und Kuppe.
        new("linde","Alte Linde",["wiese","feld","hecken"],"Ein mächtiger Baum mit einer Bank darunter. Früher traf sich hier die Nachbarschaft."),  // ↳ Offenes Land.
        new("eiche","Alte Eiche",["laubwald","wiese"],"Eine knorrige Eiche, mehrere Hundert Jahre alt, mit Spechtlöchern im Stamm."),  // ↳ Wald und Wiese.
        new("hochsitz","Hochsitz",["laubwald","nadelwald","feld","wiese"],"Ein Ansitz des Jägers am Waldrand. Von oben sieht man Rehe auf die Lichtung ziehen."),  // ↳ Waldrand.
        new("wegkreuz","Wegkreuz",["feld","wiese","hecken"],"Ein steinernes Kreuz an einer Weggabelung, frisch mit Blumen geschmückt."),  // ↳ Feldwege.
        new("scheune","Feldscheune",["feld","wiese"],"Eine Scheune eines Nachbarhofs für Heu und Geräte. Das Tor steht offen."),  // ↳ Felder.
        new("bienenhaus","Bienenhaus",["wiese","hecken"],"Bunte Beuten eines Imkers aus der Gegend. Im Sommer summt es weithin."),  // ↳ Blühende Flächen.
        new("findling","Findling",["wiese","feld","fels"],"Ein riesiger Stein, den das Eis der Eiszeit hier liegen ließ."),  // ↳ Offenes Land und Kuppen.
        new("steinbruch","Alter Steinbruch",["fels"],"Hier brachen sie früher Sandstein für die Häuser im Tal. Heute wachsen Birken in der Wand."),  // ↳ Nur auf Kuppen.
        new(Overlook,"Aussichtspunkt",["fels","hecken"],"Von hier überblickst du die Gebiete ringsum. Die Karte zeigt ihre Landschaft bis drei Gebiete weit."),  // ↳ Deckt den Nebel weiter auf.
        new("kapelle","Feldkapelle",["feld","wiese","hecken"],"Eine kleine Kapelle mit Glockentürmchen, gebaut nach einem Gelübde."),  // ↳ Offenes Land.
        new("muehle","Alte Mühle",["aue"],"Ein Mühlrad dreht sich am Bach. Gemahlen wird hier nicht mehr, aber das Wehr hält den Mühlgraben voll."),  // ↳ Nur in der Aue.
        new("biber","Biberdamm",["aue","weiher"],"Biber haben den Bach mit Ästen aufgestaut. Angenagte Stämme stehen am Ufer."),  // ↳ Am Wasser.
        new("koehler","Köhlerplatz",["laubwald","nadelwald"],"Ein schwarzer Kreis im Wald. Hier brannten Köhler einst Holzkohle für die Schmiede."),  // ↳ Im Wald.
        new("weiler","Weiler",["feld","wiese"],"Ein paar Höfe an einem Feldweg. Die Leute grüßen und fragen nach deinem Hof."),  // ↳ Bekommt einen eigenen Namen.
        new("steg","Holzsteg",["weiher"],"Ein alter Steg führt ins Schilf. Von hier sieht man Libellen über dem Wasser."),  // ↳ Am Weiher.
    ];  // ↳ Ende von Sights
    // Vorderglieder der Flurnamen und je Landschaft vier Endungen, etwa „Erlen“ und „grund“ zu „Erlengrund“.
    static readonly string[] fronts=["Erlen","Birken","Eichen","Linden","Buchen","Hasel","Weiden","Fuchs","Dachs","Hirsch","Reh","Kranich",  // ↳ Bäume und Tiere.
        "Lerchen","Stein","Sand","Moos","Sonnen","Wind","Kalten","Roten","Hohen","Langen","Krummen","Alten"];  // ↳ Boden, Wetter und Form.
    static readonly Dictionary<string,string[]> ends=new(){  // ↳ Endungen passend zur Landschaft.
        ["wiese"]=["wiese","anger","matte","weide"],["feld"]=["feld","acker","breite","kamp"],  // ↳ Offenes Land.
        ["laubwald"]=["holz","hain","loh","busch"],["nadelwald"]=["tann","forst","wald","schlag"],  // ↳ Wälder.
        ["hecken"]=["hang","rain","bühl","leite"],["aue"]=["grund","au","bruch","ried"],  // ↳ Hänge und Auen.
        ["weiher"]=["weiher","teich","see","pfuhl"],["fels"]=["stein","kopf","fels","kuppe"]};  // ↳ Wasser und Kuppen.
    static readonly string[] hamlets=["hausen","hof","dorf","weiler","reuth","bach"];  // ↳ Endungen der Weiler.
    static readonly Dictionary<string,Landform> formByKey=Landforms.ToDictionary(f=>f.Key);  // ↳ Schneller Zugriff nach Schlüssel.
    public static Landform? Form(string key)=>formByKey.GetValueOrDefault(key);  // ↳ Landschaft oder null.
    public static Sight? FindSight(string key)=>Array.Find(Sights,s=>s.Key==key);  // ↳ Ort oder null.

    // Weiche Wertekarte über den Gebieten: Stützwerte alle scale Gebiete, dazwischen geglättet. So hängen Wälder,
    // Felder und Hügel zusammen, statt einen Flickenteppich zu bilden. Eigener Kanal je Karte, kein Zufallszug des Hofs.
    internal static float Smooth(uint seed,int x,int z,int salt,int scale){  // ↳ Wert zwischen 0 und 1.
        int gx=Down(x,scale),gz=Down(z,scale);  // ↳ Stützpunkt links oben.
        float fx=(x-gx*scale+.5f)/scale,fz=(z-gz*scale+.5f)/scale;  // ↳ Lage im Stützfeld.
        fx=fx*fx*(3-2*fx);fz=fz*fz*(3-2*fz);  // ↳ Weicher Übergang ohne Knick.
        float a=Wind.Noise(seed,gx,gz,salt),b=Wind.Noise(seed,gx+1,gz,salt),c=Wind.Noise(seed,gx,gz+1,salt),d=Wind.Noise(seed,gx+1,gz+1,salt);  // ↳ Vier feste Stützwerte.
        float top=a+(b-a)*fx,bottom=c+(d-c)*fx;  // ↳ Waagerecht verbunden.
        return top+(bottom-top)*fz;  // ↳ Senkrecht verbunden.
    }  // ↳ Ende von Smooth
    static int Down(int v,int step)=>v>=0?v/step:-((step-1-v)/step);  // ↳ Rundet auch negative Werte nach unten ab.

    // Landschaft eines Gebiets aus Höhe, Feuchte und Bachlauf. Fest je Startwert und Lage.
    public static Landform FormAt(uint seed,Tract t){  // ↳ Gleich für Karte, Funde und Ladeprüfung.
        float height=Smooth(seed,t.X,t.Z,9101,4),wet=Smooth(seed,t.X,t.Z,9102,3),brook=Smooth(seed,t.X,t.Z,9103,5);  // ↳ Drei weiche Karten.
        string key=Math.Abs(brook-.5f)<.045f&&height<.66f?"aue":  // ↳ Schmales Band entlang der Mitte der Bachkarte, nicht auf den Höhen.
            wet>.66f&&height<.44f?"weiher":  // ↳ Feuchte Senke.
            height>.78f?"fels":  // ↳ Höchste Lagen.
            height>.62f?(wet>.5f?"nadelwald":"hecken"):  // ↳ Höhen, feucht mit Fichten, trocken mit Hecken.
            wet>.55f?"laubwald":  // ↳ Feuchte Mitte.
            wet<.4f?"feld":"wiese";  // ↳ Trockene Lagen als Acker, sonst Wiese.
        return formByKey[key];  // ↳ Katalogeintrag.
    }  // ↳ Ende von FormAt
    // Flurname, etwa „Erlengrund“ oder „Fuchsbühl“.
    public static string NameAt(uint seed,Tract t){  // ↳ Fest je Startwert und Lage.
        var form=FormAt(seed,t);  // ↳ Endung nach Landschaft.
        string front=fronts[(int)(Wind.Noise(seed,t.X,t.Z,9106)*fronts.Length)];  // ↳ Vorderglied.
        string[] tail=ends[form.Key];  // ↳ Endungen dieser Landschaft.
        return front+tail[(int)(Wind.Noise(seed,t.X,t.Z,9107)*tail.Length)];  // ↳ Zusammengesetzt.
    }  // ↳ Ende von NameAt
    // Ort im Gebiet oder null. Weiler erhalten einen eigenen Namen.
    public static Sight? SightAt(uint seed,Tract t){  // ↳ Höchstens ein Ort je Gebiet.
        if(Wind.Noise(seed,t.X,t.Z,9104)*100>=Chance)return null;  // ↳ Gut die Hälfte der Gebiete hat keinen Ort.
        string form=FormAt(seed,t).Key;  // ↳ Landschaft des Gebiets.
        var fits=Array.FindAll(Sights,s=>s.Forms.Contains(form));  // ↳ Orte, die hierher passen.
        return fits.Length==0?null:fits[(int)(Wind.Noise(seed,t.X,t.Z,9105)*fits.Length)];  // ↳ Fester Ort aus der passenden Auswahl.
    }  // ↳ Ende von SightAt
    // Name eines Orts im Fenster, beim Weiler mit eigenem Namen, etwa „Weiler Lindenhausen“.
    public static string SightName(uint seed,Tract t,Sight s)=>s.Key=="weiler"?  // ↳ Nur der Weiler bekommt einen Namen.
        "Weiler "+fronts[(int)(Wind.Noise(seed,t.X,t.Z,9108)*fronts.Length)]+hamlets[(int)(Wind.Noise(seed,t.X,t.Z,9109)*hamlets.Length)]:s.Name;  // ↳ Sonst der Name aus dem Katalog.

    // Menge je Gang und Vorrat je Jahreszeit in einem Gebiet: kleiner als an den drei Orten des Umlands.
    public static (int Least,int Most,int Stock) Span(WildGood g){  // ↳ Aus den Angaben des Katalogs abgeleitet.
        int least=Math.Max(1,g.Least-2);  // ↳ Mindestens ein Stück.
        return (least,Math.Max(least,g.Most-2),Math.Max(2,g.Stock/4));  // ↳ Höchstens zwei weniger als am Ort des Umlands, ein Viertel des Vorrats.
    }  // ↳ Ende von Span
    // Waren eines Gebiets in einer Jahreszeit, in der Reihenfolge des Katalogs.
    public static IEnumerable<WildGood> GoodsAt(Landform form,int season)=>Outskirts.Goods.Where(g=>form.Goods[season].Contains(g.Key));  // ↳ Höchstens zwei Waren.
    // Gehzeit vom Ausgang am Hofrand bis zur Mitte des Gebiets in Spielminuten.
    public static int Walk(Tract t,Cell gate,bool boots=false){  // ↳ Gleiche Rechnung für Vorschau, Auftrag und Ladeprüfung.
        var m=t.Middle;double dx=m.X-gate.X,dz=m.Z-gate.Z;  // ↳ Abstand in Metern.
        return Math.Max(1,(int)Math.Ceiling(Math.Sqrt(dx*dx+dz*dz)/(boots?Relics.BootsPace:Pace)));  // ↳ Auf Feldwegen, mit Wanderstiefeln schneller (BP-012.02), mindestens eine Minute.
    }  // ↳ Ende von Walk
    // Ganzer Gang: hin, im Gebiet und zurück zum Ausgang.
    public static int Minutes(Tract t,Cell gate,bool boots=false)=>2*Walk(t,gate,boots)+Work;  // ↳ Für Länge des Auftrags und Anzeige.
}  // ↳ Ende von Countryside

public sealed partial class Valley  // ↳ Erweitert das Tal um die Landkarte.
{  // ↳ Beginn von Valley
    Dictionary<Tract,TractLevel>? fixedTracts;Dictionary<string,Tract>? placeTracts;  // ↳ Hof, Dorf und Orte des Umlands, fest je Hof.
    readonly Dictionary<Cell,(WayMap Map,Cell? Gate)> gates=[];  // ↳ Ausgang je Richtung, gilt bis zum nächsten Umbau des Wegenetzes.

    // Gebiete, die von Beginn an bekannt sind: der Hof, das Dorf mit Fachmarkt und Wohnviertel und die drei Orte des
    // Umlands nördlich des Hofs am Wanderweg. Liegt dort das Dorf, rücken die Orte ein Gebiet weiter nach Norden.
    IReadOnlyDictionary<Tract,TractLevel> FixedTracts(){  // ↳ Einmal je Hof berechnet.
        if(fixedTracts!=null)return fixedTracts;  // ↳ Schon bekannt.
        var map=new Dictionary<Tract,TractLevel>{[new(0,0)]=TractLevel.Farm};  // ↳ Der Hof in der Mitte.
        for(int i=0;i<Hall.Count;i++)map.TryAdd(Tract.Of(Hall.At(i)),TractLevel.Village);  // ↳ Fachmarkt und Vorplatz.
        for(int x=36;x<77;x++)for(int z=14;z<57;z++)map.TryAdd(Tract.Of(Hall.World(x,z)),TractLevel.Village);  // ↳ Wohnviertel mit Straßen bis zum äußersten Bauplatz, auch vor dem Zuzug.
        var places=new Dictionary<string,Tract>();  // ↳ Lage der drei Orte des Umlands.
        foreach(var (key,x) in new[]{(Outskirts.Brook,0),(Outskirts.Forest,-1),(Outskirts.Hill,1)}){  // ↳ Bach mit Auensee in der Mitte, Wald westlich, Hang östlich davon.
            int z=-1;while(map.ContainsKey(new(x,z)))z--;  // ↳ Weiter nach Norden, solange dort schon etwas liegt.
            map[new(x,z)]=TractLevel.Outskirts;places[key]=new(x,z);  // ↳ Merkt Gebiet und Ort.
        }  // ↳ Ende von Schleife über die Orte
        placeTracts=places;  // ↳ Für Karte und Fenster.
        return fixedTracts=map;  // ↳ Fest für diesen Hof.
    }  // ↳ Ende von FixedTracts
    // Gebiet eines Orts des Umlands, etwa des Talwalds.
    public Tract PlaceTract(string place){FixedTracts();return placeTracts![place];}  // ↳ Für Karte und Proben.
    // Ort des Umlands in diesem Gebiet oder null.
    public OutskirtsPlace? PlaceIn(Tract t){FixedTracts();foreach(var (key,at) in placeTracts!)if(at==t)return Outskirts.Place(key);return null;}  // ↳ Höchstens einer je Gebiet.

    // Erkundet oder von Beginn an bekannt.
    public bool Explored(Tract t)=>FixedTracts().ContainsKey(t)||S.Survey?.Explored.ContainsKey(t.Id)==true;  // ↳ Grundlage für Nebel und Erreichbarkeit.
    // Ein Streifzug kann dorthin: kein Hof, kein Dorf, kein Ort des Umlands und erkundet oder neben einem erkundeten Gebiet.
    public bool Reachable(Tract t){  // ↳ Grenze der Erkundung.
        if(FixedTracts().ContainsKey(t)||t.Ring>Countryside.Reach)return false;  // ↳ Diese Gebiete erreicht man auf anderen Wegen.
        if(Explored(t))return true;  // ↳ Schon erkundet, also wieder erreichbar.
        for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++)if((dx!=0||dz!=0)&&Explored(new(t.X+dx,t.Z+dz)))return true;  // ↳ Grenzt an Erkundetes, auch über Eck.
        return false;  // ↳ Noch zu weit im Nebel.
    }  // ↳ Ende von Reachable
    // Erkundete Aussichtspunkte. Ihre Umgebung zeigt die Karte ohne Nebel. Gemerkt je Buch und Zahl der erkundeten
    // Gebiete, denn die Karte fragt jedes Gebiet im Bild ab und Erkundetes kommt nur hinzu.
    (SurveyBook? Book,int Count,Tract[] List) overlooks=(null,0,[]);  // ↳ Letzte Liste der Aussichtspunkte.
    Tract[] Overlooks(){  // ↳ Höchstens einmal je neuer Erkundung gerechnet.
        var b=S.Survey;int n=b?.Explored.Count??0;  // ↳ Stand des Buchs.
        if(!ReferenceEquals(overlooks.Book,b)||overlooks.Count!=n)  // ↳ Neues Buch oder neues Gebiet.
            overlooks=(b,n,b==null?[]:[..b.Explored.Keys.Select(k=>Tract.Parse(k)!.Value).Where(t=>Countryside.SightAt(S.Seed,t)?.Key==Countryside.Overlook)]);  // ↳ Nur erkundete Aussichtspunkte.
        return overlooks.List;  // ↳ Gemerkte Liste.
    }  // ↳ Ende von Overlooks
    // Was die Karte über ein Gebiet weiß.
    public TractLevel LevelOf(Tract t){  // ↳ Nebel, überblickt oder erkundet.
        if(FixedTracts().TryGetValue(t,out var known))return known;  // ↳ Hof, Dorf oder Ort des Umlands.
        if(S.Survey?.Explored.ContainsKey(t.Id)==true)return TractLevel.Known;  // ↳ Schon dort gewesen.
        if(Reachable(t)||Overlooks().Any(o=>Math.Max(Math.Abs(o.X-t.X),Math.Abs(o.Z-t.Z))<=LookoutRange))return TractLevel.Seen;  // ↳ Vom Rand oder vom Aussichtspunkt überblickt, mit dem Fernglas weiter (BP-012.02).
        return TractLevel.Fog;  // ↳ Noch im Nebel.
    }  // ↳ Ende von Level
    // Ansicht eines Gebiets für Karte und Fenster.
    public TractView TractInfo(Tract t){  // ↳ Name, Ort und Tag erst nach dem Erkunden.
        var level=LevelOf(t);  // ↳ Wissensstand.
        switch(level){  // ↳ Je Wissensstand eine Ansicht.
            case TractLevel.Fog:return new(t,level,null,"",null,"",0);  // ↳ Nichts bekannt.
            case TractLevel.Farm:return new(t,level,null,"Dein Hof",null,"",0);  // ↳ Der Hof selbst.
            case TractLevel.Village:return new(t,level,null,S.Village,null,"",0);  // ↳ Das Dorf mit seinem Namen.
            case TractLevel.Outskirts:  // ↳ Talwald, Talbach oder Talhang.
                var place=PlaceIn(t)!;  // ↳ Der Ort in diesem Gebiet.
                return new(t,level,Countryside.Form(place.Key==Outskirts.Brook?"aue":place.Key==Outskirts.Forest?"laubwald":"hecken"),place.Name,null,"",0);  // ↳ Landschaft nach dem Ort.
        }  // ↳ Ende von switch
        var form=Countryside.FormAt(S.Seed,t);  // ↳ Landschaft ist schon aus der Ferne zu sehen.
        if(level==TractLevel.Seen)return new(t,level,form,"",null,"",0);  // ↳ Name und Ort erst nach dem Besuch.
        var sight=Countryside.SightAt(S.Seed,t);  // ↳ Ort im Gebiet.
        return new(t,level,form,Countryside.NameAt(S.Seed,t),sight,sight==null?"":Countryside.SightName(S.Seed,t,sight),S.Survey!.Explored[t.Id],RelicSiteIn(t));  // ↳ Alles bekannt, auch ein verlassener Ort (BP-012.02).
    }  // ↳ Ende von TractInfo
    // Erkundete Gebiete mit Tag, in der Reihenfolge der Erkundung.
    public IReadOnlyList<(Tract Tract,int Day)> ExploredTracts()=>S.Survey==null?[]:  // ↳ Leer vor der ersten Erkundung.
        [..S.Survey.Explored.Select(e=>(Tract:Tract.Parse(e.Key)!.Value,Day:e.Value)).OrderBy(e=>e.Day).ThenBy(e=>e.Tract.Ring).ThenBy(e=>e.Tract.X).ThenBy(e=>e.Tract.Z)];  // ↳ Feste Reihenfolge für Fenster und Proben.
    // Entdeckte Orte in erkundeten Gebieten.
    public int SightsFound()=>ExploredTracts().Count(e=>Countryside.SightAt(S.Seed,e.Tract)!=null);  // ↳ Für den Kopf des Fensters.

    // Ausgang zu einem Gebiet: das freie, vom Landhaus erreichbare Randfeld, das dem Gebiet am nächsten liegt.
    public Cell? Gate(Tract t){  // ↳ Gleiche Wahl für Vorschau, Auftrag und Darstellung.
        var m=t.Middle;var aim=new Cell(Math.Clamp(m.X,-Cell.Half,Cell.Half-1),Math.Clamp(m.Z,-Cell.Half,Cell.Half-1));  // ↳ Nächster Punkt des Hofrands, höchstens acht verschiedene.
        if(gates.TryGetValue(aim,out var kept)&&ReferenceEquals(kept.Map,Map))return kept.Gate;  // ↳ Ohne Umbau bleibt die Wahl gleich.
        Cell? found=null;var rim=new List<Cell>();  // ↳ Noch kein Ausgang.
        for(int x=-Cell.Half;x<Cell.Half;x++)for(int z=-Cell.Half;z<Cell.Half;z++){var c=new Cell(x,z);if(Rim(c))rim.Add(c);}  // ↳ Alle Randfelder.
        foreach(var c in rim.OrderBy(c=>(c.X-aim.X)*(c.X-aim.X)+(c.Z-aim.Z)*(c.Z-aim.Z)).ThenBy(c=>c.X).ThenBy(c=>c.Z))  // ↳ Zuerst die Randfelder in Richtung des Gebiets.
            if(Map.Free(c)&&(c==Home.Door||Map.Find(Home.Door,c)!=null)){found=c;break;}  // ↳ Frei und zu Fuß vom Landhaus erreichbar.
        gates[aim]=(Map,found);  // ↳ Merkt die Wahl für diese Wegekarte.
        return found;  // ↳ Ausgang oder null, wenn der Rand verbaut ist.
    }  // ↳ Ende von Gate

    // Fester Wurf zu Tag, Gebiet und Ware. Eigene Folge neben den Orten des Umlands, kein Zufallszug des Hofs.
    uint TractRoll(Tract t,int good,int salt)=>Mix(Mix(Mix(S.Seed,F.Day*131+good*17+7019),t.X*7919+t.Z*104729+1),salt);  // ↳ Gleich bei Vorschau, Laden und Abrechnung.
    // Was von einer Ware in diesem Gebiet in dieser Jahreszeit noch zu finden ist.
    public int TractLeft(Tract t,WildGood g)=>Math.Max(0,Countryside.Span(g).Stock-(S.Survey is {} b&&b.Term==WildTerm?b.Taken.GetValueOrDefault(t.Id+"|"+g.Key):0));  // ↳ Neue Jahreszeit, voller Vorrat.
    // Heute schon in diesem Gebiet gewesen?
    public bool VisitedToday(Tract t)=>S.Survey?.Visited.GetValueOrDefault(t.Id)==F.Day;  // ↳ Ein Gang je Gebiet und Tag.
    // Funde eines Gangs in diesem Gebiet, heute und bei diesem Wetter.
    public IReadOnlyList<(WildGood Good,int N,int Q)> TractFinds(Tract t){  // ↳ Je Ware Menge und Güte.
        var list=new List<(WildGood,int,int)>();  // ↳ Leer, wenn hier nichts wächst.
        if(!Reachable(t))return list;  // ↳ Hof, Dorf, Orte des Umlands und Nebel haben hier keine Funde.
        var form=Countryside.FormAt(S.Seed,t);  // ↳ Landschaft bestimmt die Waren.
        for(int i=0;i<Outskirts.Goods.Length;i++){  // ↳ In der Reihenfolge des Katalogs.
            var g=Outskirts.Goods[i];  // ↳ Mögliche Ware.
            if(!form.Goods[F.Season].Contains(g.Key))continue;  // ↳ Wächst hier in dieser Jahreszeit nicht.
            var (least,most,_)=Countryside.Span(g);  // ↳ Spanne im Gebiet.
            int n=least+(int)(TractRoll(t,i,1)%(uint)(most-least+1));  // ↳ Menge innerhalb der Spanne.
            if(g.Key=="marone"&&F.Weather is "rain" or "mist")n++;  // ↳ Nach Regen und bei Nebel stehen mehr Pilze, wie im Talwald.
            n=Math.Clamp(n,0,TractLeft(t,g));  // ↳ Nicht mehr als der Vorrat der Jahreszeit.
            if(n==0)continue;  // ↳ Heute nichts von dieser Ware.
            uint r=TractRoll(t,i,2)%1000;int q=r<150?2:r<700?1:0;  // ↳ Premium zu 15 %, A zu 55 %, B zu 30 %, wie im Umland.
            if(g.Key=="heidelbeere"&&F.Weather=="rain")q=Math.Min(q,1);  // ↳ Nasse Beeren erreichen keine Premiumgüte.
            list.Add((g,n,q));  // ↳ Merkt den Fund.
        }  // ↳ Ende von Schleife über Goods
        return list;  // ↳ Feste Funde des Tages.
    }  // ↳ Ende von TractFinds
    // Kleinste und größte Menge eines Gangs bei heutigem Wetter, ohne den Wurf zu verraten.
    (int Least,int Most) TractSpan(Tract t){  // ↳ Für Anzeige und Lagerprüfung.
        int least=0,most=0;var form=Countryside.FormAt(S.Seed,t);  // ↳ Summen über die Waren des Gebiets.
        foreach(var g in Countryside.GoodsAt(form,F.Season)){  // ↳ Waren dieser Jahreszeit.
            var (low,high,_)=Countryside.Span(g);int left=TractLeft(t,g);  // ↳ Spanne und Vorrat.
            if(g.Key=="marone"&&F.Weather is "rain" or "mist")high++;  // ↳ Derselbe Zuschlag wie beim Fund.
            least+=Math.Clamp(low,0,left);most+=Math.Clamp(high,0,left);  // ↳ Höchstens der Vorrat.
        }  // ↳ Ende von Schleife über die Waren
        return (least,most);  // ↳ Spanne des Gangs.
    }  // ↳ Ende von TractSpan
    // Name des Ziels eines Streifzugs in Sätzen, etwa „im Gebiet Erlengrund“ oder „im unerkundeten Gebiet“.
    public string TractThere(Tract t)=>S.Survey?.Explored.ContainsKey(t.Id)==true?"im Gebiet "+Countryside.NameAt(S.Seed,t):"im unerkundeten Gebiet";  // ↳ Der Flurname gehört zur Entdeckung.
    // Kurzer Name des Ziels eines Streifzugs: Ort des Umlands, Flurname, „Unerkundetes Gebiet“ oder beim Handelsgang der Ort.
    public string ForayName(string key)=>Outskirts.Place(key)?.Short??(Tract.FromKey(key) is {} t?(S.Survey?.Explored.ContainsKey(t.Id)==true?Countryside.NameAt(S.Seed,t):"Unerkundetes Gebiet"):  // ↳ Für Fenster, Wegweiser und Meldungen.
        Townships.FromKey(key) is {} at&&TownIn(at) is {} town?town.Name:  // ↳ Handelsgang nach Dorf oder Stadt (BP-012.03).
        Outfields.FromKey(key) is {} plot&&OutfieldIn(plot) is {} holding?OutfieldName(holding):key);  // ↳ Gang zur eigenen Außenfläche (BP-012.05).

    // Vorschau eines Gangs in ein Gebiet. Aufruf aus PreviewForay, wenn der Ort ein Gebiet ist.
    ForayQuote PreviewTract(Tract t){  // ↳ Dieselbe Form wie das Angebot an einem Ort des Umlands.
        var gate=Gate(t);var level=LevelOf(t);  // ↳ Ausgang am Hofrand und Wissensstand.
        var order=new TaskOrder(Outskirts.Tool,gate??default,0,t.Key,Units:Stride);  // ↳ Auftrag am Ausgang, mit Wanderstiefeln kürzer (BP-012.02).
        bool known=level==TractLevel.Known;var (least,most)=TractSpan(t);  // ↳ Erkundet und Spanne der Funde.
        string finds=known?string.Join(", ",Countryside.GoodsAt(Countryside.FormAt(S.Seed,t),F.Season).Where(g=>TractLeft(t,g)>0).Select(g=>g.Name)):"";  // ↳ Die Waren nennt die Karte erst nach dem Erkunden.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Streifzug.
            level==TractLevel.Farm?"Hier liegt dein Hof.":  // ↳ Der Hof ist kein Ziel.
            level==TractLevel.Village?$"Hier liegt {S.Village}. Dorthin führt die Straße.":  // ↳ Das Dorf erreicht man über Handel und Dorfrunde.
            level==TractLevel.Outskirts?$"{PlaceIn(t)!.Short} erreichst du über den Wanderweg im Fenster Umland.":  // ↳ Die drei Orte haben ihren eigenen Gang.
            !Reachable(t)?"Erkunde zuerst ein Gebiet daneben.":  // ↳ Die Erkundung wächst nur am Rand.
            VisitedToday(t)?$"Heute warst du schon {TractThere(t)}. Morgen wieder.":  // ↳ Ein Gang je Gebiet und Tag.
            known&&most==0&&RelicOpen(t)==0?$"Im Gebiet {Countryside.NameAt(S.Seed,t)} ist in dieser Jahreszeit nichts mehr zu finden.":  // ↳ Vorrat erschöpft und nichts mehr zu durchsuchen (BP-012.02).
            known&&Math.Min(most,LoadLimit)>Capacity-Stock?(Math.Min(most,LoadLimit)-(Capacity-Stock)==1?"Im Lager fehlt 1 Platz für die Funde.":$"Im Lager fehlen {Math.Min(most,LoadLimit)-(Capacity-Stock)} Plätze für die Funde."):  // ↳ Wie im Umland. Beim ersten Gang zählt das Erkunden, Überzähliges bleibt draußen.
            gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":"";  // ↳ Der Rand ist in Richtung des Gebiets verbaut.
        if(problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";  // ↳ Der Streifzug ist ein eigener Gang.
        if(problem==""&&TrailWalk(gate!.Value) is var walk&&(walk<0||F.Minutes+walk+TractMinutes(t,gate.Value)/.8+.2>=TractDusk))  // ↳ Mit dem Weg zum Ausgang vor der Dämmerung zurück, mit Sturmlaterne bis 22 Uhr (BP-012.02).
            problem=walk<0?"Kein freier Weg zum Hofrand in dieser Richtung.":TractDusk==Outskirts.Dusk?"Vor der Dämmerung um 21 Uhr reicht die Zeit nicht mehr.":  // ↳ Nennt den Grund.
                "Auch mit der Sturmlaterne reicht die Zeit bis 22 Uhr nicht mehr.";  // ↳ Mit Laterne eine Stunde später.
        return new(order,0,least,most,finds,problem);  // ↳ Angebot ohne Kosten.
    }  // ↳ Ende von PreviewTract
    // Ladeprüfung eines laufenden Gangs in ein Gebiet: erreichbares Gebiet und Randfeld als Ausgang.
    bool ValidTractOrder(TaskOrder j)=>Tract.FromKey(j.K) is {} t&&j.K==t.Key&&Reachable(t)&&Rim(j.Goal);  // ↳ Form des Auftrags prüft ValidForay.

    // Rückkehr aus einem Gebiet: erkunden, Funde einlagern, Zähler fortschreiben. Aufruf aus FinishForay.
    Result FinishTract(TaskOrder j,Tract t){  // ↳ Wie FinishForay ohne Tageskarte.
        if(Player.At!=j.Goal)return No("Hofrand nicht erreicht.");  // ↳ Nur die eigene Figur am Ausgang.
        if(!Reachable(t))return No("Dieses Gebiet liegt noch im Nebel.");  // ↳ Die Erkundung wächst nur am Rand.
        if(VisitedToday(t))return No($"Heute warst du schon {TractThere(t)}.");  // ↳ Doppelte Gänge zählen nicht.
        var finds=TractFinds(t);  // ↳ Feste Funde des Tages.
        var book=S.Survey??=new(){Since=F.Day,Term=WildTerm};  // ↳ Die erste Erkundung legt das Buch an.
        if(book.Term!=WildTerm){book.Term=WildTerm;book.Taken.Clear();}  // ↳ Neue Jahreszeit, neuer Vorrat.
        bool first=book.Explored.TryAdd(t.Id,F.Day);  // ↳ Erster Besuch deckt das Gebiet auf.
        book.Trips++;book.Visited[t.Id]=F.Day;  // ↳ Zählt den Gang auch ohne Fund.
        string what=StoreFinds(finds,(g,n)=>{string k=t.Id+"|"+g.Key;book.Taken[k]=book.Taken.GetValueOrDefault(k)+n;book.Found[g.Key]=book.Found.GetValueOrDefault(g.Key)+n;},out int left);  // ↳ Gemeinsamer Weg ins Lager.
        var site=RelicSiteIn(t);string loot=SearchRelics(t,book);  // ↳ Verlassener Ort und Durchsuchen nach dem Einlagern, Fundstücke brauchen keinen Lagerplatz (BP-012.02).
        if(what=="")what=Countryside.GoodsAt(Countryside.FormAt(S.Seed,t),F.Season).Any()?"Heute nichts gefunden":"Hier wächst nichts zum Sammeln";  // ↳ Ergebnis in Worten.
        string name=Countryside.NameAt(S.Seed,t);var sight=Countryside.SightAt(S.Seed,t);  // ↳ Flurname und Ort.
        string head=first?$"Neues Gebiet   ·   {name}, {Countryside.FormAt(S.Seed,t).Name}"+(sight==null?"":$"   ·   {Countryside.SightName(S.Seed,t,sight)} entdeckt")+  // ↳ Beim ersten Gang mit Landschaft und Ort.
            (site==null?"":$"   ·   {Relics.SiteName(S.Seed,t,site)} entdeckt")+  // ↳ Oder mit dem verlassenen Ort.
            (TownIn(t) is {} town?$"   ·   {(town.Town?"Kleinstadt":town.Kind.Name)} {town.Name} entdeckt":"")+  // ↳ Oder mit einem Nachbardorf oder der Kleinstadt (BP-012.03).
            (OutfieldIn(t) is {} plot?$"   ·   {plot.Use.Name} zu verkaufen":""):name;  // ↳ Oder mit Land zum Kauf, das die Karte ab jetzt zeigt (BP-012.05).
        string view=first&&sight?.Key==Countryside.Overlook?"   ·   Die Karte zeigt die Gebiete ringsum.":"";  // ↳ Der Aussichtspunkt deckt den Nebel weiter auf.
        Revision++;  // ↳ Karte, Fenster und Hofchronik zeichnen neu.
        return Yes(head+(loot==""?"":"   ·   "+loot)+$"   ·   {what}"+(left>0?$"   ·   {left} mangels Platz zurückgelassen":"")+view);  // ↳ Rückmeldung für Tagebuch und Meldung, Fundstücke vorn, damit die einzeilige Meldung sie zeigt.
    }  // ↳ Ende von FinishTract

    // Ladeprüfung der Landkarte: nur Gebiete am Rand des Bekannten, zusammenhängend vom Hof aus erkundet, Tage, Besuche,
    // Vorräte und Funde in ihren Grenzen, nie mehr Funde, als die Hofchronik zählt, und stimmige Fundstellen (BP-012.02).
    internal bool ValidSurvey(){  // ↳ Aufruf aus SnapshotRules.
        if(S.Survey is not {} b)return true;  // ↳ Ohne Landkarte nichts zu prüfen.
        var f=F;var fixedSet=FixedTracts();  // ↳ Hof und bekannte Gebiete.
        if(b.Since<1||b.Since>f.Day||b.Trips<1||b.Trips<b.Explored.Count||b.Trips>16*(f.Day-b.Since+1)||b.Term<0||b.Term>WildTerm)return false;  // ↳ Höchstens sechzehn Gänge am Tag, wie es die Uhr erlaubt.
        if(b.Explored.Count==0||b.Visited.Count!=b.Explored.Count)return false;  // ↳ Jedes erkundete Gebiet hat einen letzten Besuch.
        var open=new Dictionary<Tract,int>();  // ↳ Erkundete Gebiete mit Tag.
        foreach(var (key,day) in b.Explored){  // ↳ Jedes erkundete Gebiet.
            if(Tract.Parse(key) is not {} t||t.Id!=key||fixedSet.ContainsKey(t)||day<b.Since||day>f.Day)return false;  // ↳ Schreibweise, keine festen Gebiete, Tag im Zeitraum.
            if(!b.Visited.TryGetValue(key,out int last)||last<day||last>f.Day)return false;  // ↳ Letzter Besuch nach der Erkundung und nicht in der Zukunft.
            open[t]=day;  // ↳ Merkt das Gebiet.
        }  // ↳ Ende von Schleife über Explored
        var reached=new HashSet<Tract>(fixedSet.Keys);var queue=new Queue<Tract>(fixedSet.Keys);  // ↳ Erkundung wächst vom Bekannten aus.
        while(queue.Count>0){var c=queue.Dequeue();foreach(var (t,_) in open)if(!reached.Contains(t)&&t.Touches(c)&&(fixedSet.ContainsKey(c)||open[c]<=open[t])){reached.Add(t);queue.Enqueue(t);}}  // ↳ Ein Gebiet grenzt an ein früher oder gleichzeitig erkundetes.
        if(open.Keys.Any(t=>!reached.Contains(t)))return false;  // ↳ Kein Sprung durch den Nebel.
        foreach(var (key,n) in b.Taken){  // ↳ Vorrat je Gebiet und Ware.
            int bar=key.IndexOf('|');  // ↳ Trenner zwischen Gebiet und Ware.
            if(bar<0||!b.Explored.ContainsKey(key[..bar])||Outskirts.Find(key[(bar+1)..]) is not {} g||n<1||n>Countryside.Span(g).Stock||n>b.Found.GetValueOrDefault(g.Key))return false;  // ↳ Nur erkundete Gebiete und bekannte Waren innerhalb des Vorrats.
        }  // ↳ Ende von Schleife über Taken
        foreach(var (key,n) in b.Found)  // ↳ Summen je Ware.
            if(!Outskirts.IsGood(key)||n<1||n+(S.Outskirts?.Found.GetValueOrDefault(key)??0)>f.Collection.GetValueOrDefault(key))return false;  // ↳ Zusammen mit dem Umland nie mehr, als die Hofchronik zählt.
        return ValidRelics(b);  // ↳ Durchsuchte Behältnisse und Fundstücke (BP-012.02).
    }  // ↳ Ende von ValidSurvey
}  // ↳ Ende von Valley
