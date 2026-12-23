using static System.MathF;  // ↳ Gleitkommafunktionen für die Dachgeometrie.
namespace Tal;  // ↳ Ordnet den Regenschatten dem Tal zu.

// BP-103.14 · Regenschatten am Gebäude. Regen fällt mit RainFall Metern je Sekunde und treibt dabei mit dem Wind der
// Stunde. Wo die Bahn eines Tropfens vor dem Boden ein Dach oder eine Wand trifft, kommt er nicht an. Gerechnet wird mit
// den Dachformen der eigenen Hofgebäude, so wie sie das sichtbare Modell zeigt (Architecture im Client): Landhaus,
// Einkochküche, Hühnerstall, Geräteschuppen und Gewächshaus, dazu das Eigenheim mit dem Höhenfeld aus HouseRoof. Ein Tag mit Regen wird in 24 Stunden mit dem Wind der
// halben Stunde geteilt, der Anteil ist die Zahl der Stunden ohne Hindernis durch 24. Bei Windstille fällt der Regen
// senkrecht und erreicht nur, was nicht unter einem Dach liegt. Keine eigene Zufallszahl, keine Speicherung.

// Dachform eines Hofgebäudes in Metern im Gebäudemaß des Modells: Ursprung am Boden unter der Mitte, +Z zur Tür.
// Wände (Körper) und Dachfläche sind Rechtecke um die Mitte, verschoben um BodyAt und RoofAt in Z. Eave und Ridge sind
// Traufe und höchster Punkt über dem Boden. Ein Satteldach trägt den First entlang der Breite bei RoofAt, ein Pultdach
// steigt von der Rückseite (−Z) zur Vorderseite (+Z) an.
public readonly record struct RoofShape(float BodyX,float BodyZ,float BodyAt,float RoofX,float RoofZ,float RoofAt,  // ↳ Halbe Maße von Körper und Dach, Lage in Z.
    float Eave,float Ridge,bool Mono)  // ↳ Höhen über dem Boden und Dachart.
{  // ↳ Beginn von RoofShape
    // Höhe der Dachfläche über dem Boden an der Stelle z im Gebäudemaß.
    public float Height(float z)=>Mono?Eave+(Ridge-Eave)*Math.Clamp((z-RoofAt+RoofZ)/(2*RoofZ),0,1):  // ↳ Pultdach steigt gleichmäßig nach vorn.
        Eave+(Ridge-Eave)*Math.Clamp(1-Abs(z-RoofAt)/RoofZ,0,1);  // ↳ Satteldach fällt vom First zu beiden Traufen.
    public bool OverRoof(float x,float z)=>Abs(x)<=RoofX&&Abs(z-RoofAt)<=RoofZ;  // ↳ Liegt der Punkt unter der Dachfläche?
    public bool InBody(float x,float z)=>Abs(x)<=BodyX&&Abs(z-BodyAt)<=BodyZ;  // ↳ Liegt der Punkt innerhalb der Wände?
    public float Reach=>Sqrt(RoofX*RoofX+(Abs(RoofAt)+RoofZ)*(Abs(RoofAt)+RoofZ));  // ↳ Größter Abstand eines Dachpunkts von der Mitte.

    // Breite des Dachüberstands an einer Seite: 0 vorn (+Z, Tür), 1 rechts (+X), 2 hinten (−Z), 3 links (−X).
    public float Overhang(int side)=>side switch{  // ↳ Abstand von der Wand bis zur Dachkante.
        0=>RoofAt+RoofZ-(BodyAt+BodyZ),2=>BodyAt-BodyZ-(RoofAt-RoofZ),_=>RoofX-BodyX};  // ↳ Vorn und hinten Traufe, an den Seiten Ortgang.
    // Messpunkt unter dem Dachüberstand einer Seite: mittig zwischen Wand und Dachkante, vorn und hinten neben der Mitte,
    // damit kein Vordach oder Eingang den Platz belegt.
    public (float X,float Z) Eaves(int side)=>side switch{  // ↳ Punkt im Gebäudemaß.
        0=>(BodyX*.5f,BodyAt+BodyZ+Overhang(0)*.5f),2=>(BodyX*.5f,BodyAt-BodyZ-Overhang(2)*.5f),  // ↳ Vorn und hinten seitlich der Mitte.
        1=>(BodyX+Overhang(1)*.5f,BodyAt),_=>(-BodyX-Overhang(3)*.5f,BodyAt)};  // ↳ An den Giebelseiten auf halber Tiefe.
    // Auswärts gerichtete Seitennormale im Gebäudemaß.
    public static (float X,float Z) Outward(int side)=>side switch{0=>(0,1),1=>(1,0),2=>(0,-1),_=>(-1,0)};  // ↳ Richtung von der Wand ins Freie.

    // Die Maße stammen aus den Modellen im Client: Landhaus aus VillageHouse (Smallholding, HutEave, HutRise, HutSpan),
    // Einkochküche aus PreservingHouse, Hühnerstall aus Coop (CoopEave, CoopRise, CoopSpan, CoopRidge), Gewächshaus aus
    // Glasshouse (GlassWidth, GlassDepth, GlassEave, GlassRise), Geräteschuppen aus Storage und StandingSeam. Die
    // Clientprobe vergleicht sie mit den Eckpunkten der Modelle.
    public static RoofShape? Of(Site s)=>s.Kind switch{  // ↳ Nur Gebäude mit bekanntem Dach.
        "hut"=>new(2.515f,1.755f,0,2.8735f,2.2275f,0,2.79f,4.54f,false),  // ↳ Landhaus: 5,03 × 3,51 m, Dach 5,75 × 4,46 m, Traufe 2,79 m, First 4,54 m.
        "kitchen"=>new(2.118f,1.331f,0,2.3825f,1.728f,0,2.505f,3.75f,false),  // ↳ Einkochküche: 4,24 × 2,66 m, Dach 4,77 × 3,46 m.
        "coop"=>new(2.515f,.7235f,-1.527f,2.803f,.865f,-1.527f,1.87f,2.517f,false),  // ↳ Hühnerstall: Stallhaus hinten, Auslauf ohne Dach.
        "glass"=>new(2.3915f,1.88f,0,2.3915f,1.88f,0,2.112f,3.051f,false),  // ↳ Gewächshaus: Glasdach ohne Überstand.
        "shed"=>Shed(s.Bays,s.Rows),  // ↳ Geräteschuppen nach Zahl der Felder und Reihen.
        _=>null};  // ↳ Übrige Orte halten keinen Regen ab.
    static RoofShape Shed(int bays,int rows)  // ↳ Pultdach des Schuppens wie StorageHall.Storage.
    {  // ↳ Beginn von Shed
        float w=bays*4-.68f,d=rows*3-.72f,level=2.69f+.09f*d*.5f;  // ↳ Wandmaße und Dachhöhe in der Mitte.
        float rx=(w+.46f)*.5f,rz=(d+.478f)*.5f;  // ↳ Dachfläche ragt 23 cm seitlich und 24 cm vorn und hinten über.
        return new(w*.5f,d*.5f,0,rx,rz,0,level-.09f*rz,level+.09f*rz,true);  // ↳ Neun Prozent Gefälle nach hinten.
    }  // ↳ Ende von Shed

    // Wird ein Tropfen auf dem Weg zum Punkt (x,z) in y Metern über dem Boden des Gebäudes abgefangen? Rückwärts in der Zeit
    // läuft seine Bahn vom Punkt in Richtung (ux,uz) gegen den Wind und steigt dabei je Meter waagrecht um rise Meter. Ein
    // unendliches rise steht für senkrechten Regen. Abgefangen wird der Tropfen, wenn die Bahn über dem Dachrechteck die
    // Dachfläche kreuzt oder unter der Dachfläche zwischen die Wände gerät.
    public bool Blocks(float x,float z,float y,float ux,float uz,float rise)  // ↳ Rechnet im Gebäudemaß.
    {  // ↳ Beginn von Blocks
        if(y>=Ridge)return false;  // ↳ Über dem höchsten Punkt hält nichts ab.
        if(!float.IsFinite(rise))return OverRoof(x,z)&&y<Height(z);  // ↳ Senkrechter Regen: geschützt ist nur, was unter dem Dach liegt.
        float a=0,b=(Ridge-y)/rise;  // ↳ Weiter als bis zur Firsthöhe muss die Bahn nicht verfolgt werden.
        if(!Clip(x,ux,RoofX,ref a,ref b)||!Clip(z-RoofAt,uz,RoofZ,ref a,ref b))return false;  // ↳ Die Bahn führt nie über das Dach.
        Span<float> at=stackalloc float[3];int n=0;  // ↳ Knickstellen der Höhendifferenz zwischen Bahn und Dach.
        at[n++]=a;  // ↳ Eintritt in das Dachrechteck.
        if(!Mono&&uz!=0&&(RoofAt-z)/uz is var top&&top>a&&top<b)at[n++]=top;  // ↳ Beim Satteldach knickt die Dachfläche am First.
        at[n++]=b;  // ↳ Austritt oder Firsthöhe.
        bool under=false,over=false;  // ↳ Liegt die Bahn irgendwo unter oder über der Dachfläche?
        for(int i=0;i<n;i++){  // ↳ Zwischen den Knickstellen verläuft die Differenz gerade.
            if(y+rise*at[i]-Height(z+uz*at[i])<=0)under=true;else over=true;  // ↳ Vorzeichen der Höhendifferenz.
        }  // ↳ Ende von Zählschleife
        if(over&&under)return true;  // ↳ Die Bahn kreuzt die Dachfläche.
        if(!under)return false;  // ↳ Die Bahn bleibt über dem Dach.
        float c=a,d=b;  // ↳ Ganz unter dem Dach: nur die Wände können den Tropfen noch abfangen.
        return Clip(x,ux,BodyX,ref c,ref d)&&Clip(z-BodyAt,uz,BodyZ,ref c,ref d);  // ↳ Unter dem Überstand hindurch erreicht der Tropfen den Punkt.
    }  // ↳ Ende von Blocks
    // Schränkt den Bahnabschnitt [a,b] auf |c+u·s| ≤ h ein. Ohne Überlappung false.
    static bool Clip(float c,float u,float h,ref float a,ref float b)  // ↳ Eine Achse des Rechtecks.
    {  // ↳ Beginn von Clip
        if(Abs(u)<1e-6f)return Abs(c)<=h&&a<=b;  // ↳ Parallel zur Achse: ganz drin oder ganz draußen.
        float s1=(-h-c)/u,s2=(h-c)/u;  // ↳ Schnittpunkte mit beiden Grenzen.
        a=Max(a,Min(s1,s2));b=Min(b,Max(s1,s2));  // ↳ Schnittmenge mit dem bisherigen Abschnitt.
        return a<=b;  // ↳ Der Abschnitt ist nicht leer.
    }  // ↳ Ende von Clip
}  // ↳ Ende von RoofShape

public sealed partial class ClimateGrid  // ↳ Ergänzt das Hofklima um den Regenanteil je Ort.
{  // ↳ Beginn von ClimateGrid
    // Fallgeschwindigkeit eines Tropfens um 1,3 mm (Gunn und Kinzer 1949, J. Meteor. 6, 243: 1,0 mm 4,0 m/s, 1,4 mm 5,2 m/s).
    internal const float RainFall=5;  // ↳ Meter je Sekunde nach unten.
    internal const int RainHours=24;  // ↳ Je Stunde ein Wind.
    // Tagesmenge im offenen Tal in Millimetern, wie im Hofklima seit jeher: 4 bis 20 mm an einem Regentag.
    internal static float RainAmount(uint seed,int day,string weather)=>weather=="rain"?4+16*Wind.Noise(seed,day,87):0;  // ↳ Eigener Kanal 87, unverändert.
    // Winde eines Tages zur halben Stunde, in derselben Rechnung wie die Windkarte.
    internal static Wind[] RainWinds(uint seed,int day,string weather)=>  // ↳ 24 Stundenwinde.
        [..Enumerable.Range(0,RainHours).Select(h=>Wind.At(seed,day,weather,h+.5f))];  // ↳ Mitte jeder Stunde.

    List<(Site Site,RoofShape Roof,float Base)>? roofs;  // ↳ Dächer der Karte, gilt solange die Karte gilt.
    Wind[]? rainWinds;  // ↳ Winde des heutigen Wetters.
    string rainSky="";  // ↳ Wetter, für das rainWinds und shares gelten.
    Dictionary<int,float>? shares;  // ↳ Anteil je Beet, nur für das heutige Wetter.

    internal IReadOnlyList<(Site Site,RoofShape Roof,float Base)> Roofs=>roofs??=[..farm.S.Sites  // ↳ Alle Gebäude mit Dach.
        .Where(s=>s.BuildAs==null)  // ↳ Bausätze im Hof haben andere Formen.
        .Select(s=>(Site:s,Roof:RoofShape.Of(s)))  // ↳ Dachform je Ort.
        .Where(r=>r.Roof!=null)  // ↳ Nur Orte mit Dach.
        .Select(r=>(r.Site,r.Roof!.Value,(float)farm.Elevation(r.Site.X,r.Site.Z)))];  // ↳ Das Modell steht auf der Höhe seiner Mitte.
    List<(HouseRoof Roof,float Base)>? homes;  // ↳ Dächer der Eigenheime nach eigenem Grundriss (BP-021.33), gilt wie roofs solange die Karte gilt.
    internal IReadOnlyList<(HouseRoof Roof,float Base)> Homes=>homes??=[..farm.S.Sites  // ↳ Eigenheime mit Dach.
        .Where(s=>s.Kind==Valley.HouseKind&&s.BuildAs==null&&s.House is {Cells.Count:>0})  // ↳ Nur gebaute Häuser mit Wohnfläche.
        .SelectMany(s=>s.House!.Roofs.Select(r=>(r,(float)farm.Elevation(s.House!.Anchor.X+.5,s.House!.Anchor.Z+.5))))];  // ↳ Dach und Flachdächer über Obergeschossen (BP-021.31), das Haus steht auf eingeebnetem Grund, die erste Wohnzelle gibt die Bodenhöhe.

    // Anteil des heutigen Regens, der am Punkt (x,z) in lift Metern über dem Boden ankommt, zwischen 0 und 1.
    public float RainShare(double x,double z,float lift=0)=>RainShare(x,z,lift,TodayWinds());  // ↳ Mit den Winden des Tages.
    Wind[] TodayWinds()  // ↳ Winde für das aktuelle Wetter, bei einem Wetterwechsel neu.
    {  // ↳ Beginn von TodayWinds
        if(rainWinds==null||rainSky!=farm.F.Weather){rainSky=farm.F.Weather;rainWinds=RainWinds(farm.S.Seed,day,rainSky);shares=null;}  // ↳ Wechselt mit dem Wetter.
        return rainWinds;  // ↳ Winde des Tages.
    }  // ↳ Ende von TodayWinds
    internal float RainShare(double x,double z,float lift,Wind[] winds)  // ↳ Zählt die Stunden ohne Hindernis.
    {  // ↳ Beginn von RainShare
        int open=0;  // ↳ Stunden, in denen der Regen ankommt.
        foreach(var w in winds)if(!Sheltered(x,z,lift,w))open++;  // ↳ Jede Stunde mit ihrem Wind.
        return open/(float)winds.Length;  // ↳ Anteil der Stunden.
    }  // ↳ Ende von RainShare
    // Hält irgendein Dach den Regen dieser Stunde vom Punkt ab?
    bool Sheltered(double x,double z,float lift,Wind w)  // ↳ Prüft alle Dächer.
    {  // ↳ Beginn von Sheltered
        float ground=(float)farm.Elevation(x,z);  // ↳ Geländehöhe am Punkt.
        foreach(var (site,roof,floor) in Roofs)if(Shelters(site,roof,x,z,lift+ground-floor,w))return true;  // ↳ Höhe über dem Boden des Gebäudes.
        float rise=w.Speed<.2f?float.PositiveInfinity:RainFall/w.Speed;  // ↳ Steigung der Bahn gegen den Wind wie in Shelters.
        foreach(var (home,floor) in Homes)if(home.Blocks((float)x,(float)z,lift+ground-floor,-w.X,-w.Z,rise))return true;  // ↳ Dach und Giebel des Eigenheims in Hofmetern, gegen den Wind.
        return false;  // ↳ Der Regen kommt an.
    }  // ↳ Ende von Sheltered
    // Hält dieses Gebäude den Regen der Stunde vom Punkt (x,z) in y Metern über seinem Boden ab? Rechnet ins Gebäudemaß um,
    // auch bei gedrehten und schräg gestellten Gebäuden.
    internal static bool Shelters(Site site,RoofShape roof,double x,double z,float y,Wind w)  // ↳ Ein Gebäude, eine Stunde.
    {  // ↳ Beginn von Shelters
        float rise=w.Speed<.2f?float.PositiveInfinity:RainFall/w.Speed;  // ↳ Steigung der Bahn gegen den Wind, bei Windstille senkrecht.
        float dx=(float)(x-site.X),dz=(float)(z-site.Z),reach=roof.Reach+(float.IsFinite(rise)?Max(0,roof.Ridge-y)/rise:0);  // ↳ Weiter reicht kein Schatten.
        if(dx*dx+dz*dz>reach*reach)return false;  // ↳ Zu weit weg.
        var shape=site.Shape;var (lx,lz)=shape.Local(x,z);var (ax,az)=shape.Local(x-w.X,z-w.Z);  // ↳ Punkt und ein Meter gegen den Wind im Gebäudemaß.
        return roof.Blocks((float)lx,(float)lz,y,(float)(ax-lx),(float)(az-lz),rise);  // ↳ Dach oder Wand fängt den Tropfen ab.
    }  // ↳ Ende von Shelters

    // Anteil eines Orts: Mittel aus vier Punkten je belegtem Meterfeld, am Boden.
    internal float RainShareOf(Site site)  // ↳ Für Beete im Tagesmittel.
    {  // ↳ Beginn von RainShareOf
        var winds=TodayWinds();  // ↳ Setzt bei Wetterwechsel auch die Beetwerte zurück.
        shares??=[];  // ↳ Je Beet einmal am Tag.
        if(shares.TryGetValue(site.Id,out float known))return known;  // ↳ Schon gerechnet.
        return shares[site.Id]=RainShareOf(site,winds);  // ↳ Rechnet und merkt den Wert.
    }  // ↳ Ende von RainShareOf
    internal float RainShareOf(Site site,Wind[] winds)  // ↳ Mittel über alle Punkte.
    {  // ↳ Beginn von RainShareOf
        float sum=0;int n=0;  // ↳ Summe und Zahl der Punkte.
        foreach(var c in site.Cells())foreach(var (u,v) in Quarters){sum+=RainShare(c.X+u,c.Z+v,0,winds);n++;}  // ↳ Vier Punkte je Feld.
        return n==0?1:sum/n;  // ↳ Ohne Fläche voller Regen.
    }  // ↳ Ende von RainShareOf
    static readonly (double,double)[] Quarters=[(.25,.25),(.75,.25),(.25,.75),(.75,.75)];  // ↳ Viertelpunkte eines Meterfelds.
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Regen am Ort für Beete, Fenster und Regenmesser.
{  // ↳ Beginn von Valley
    // Regen des Tages im offenen Tal in Millimetern, 0 ohne Regen.
    public float RainToday=>ClimateGrid.RainAmount(S.Seed,F.Day,F.Weather);  // ↳ Dieselbe Menge wie im Hofklima.
    // Anteil des heutigen Regens in der Mitte eines Felds und im Mittel eines Orts.
    public float RainShare(Cell c)=>Climate.RainShare(c.X+.5,c.Z+.5);  // ↳ Am Boden in der Feldmitte.
    public float RainShareOf(Site s)=>Climate.RainShareOf(s);  // ↳ Mittel über die Fläche, etwa eines Beets.
    // Regen in Millimetern am Ort, auf eine Nachkommastelle gerundet wie in den Anzeigen.
    public float RainAt(Cell c)=>Tenth(RainToday*RainShare(c));  // ↳ Feldmitte.
    public float RainOn(Site s)=>Tenth(RainToday*RainShareOf(s));  // ↳ Mittel über den Ort.
    static float Tenth(float mm)=>MathF.Round(mm*10)/10;  // ↳ Zehntelmillimeter.
    // Anteil eines Orts an einem anderen Tag mit angesagtem Wetter, etwa morgen.
    public float RainShareOf(Site s,int day,string weather)=>Climate.RainShareOf(s,ClimateGrid.RainWinds(S.Seed,day,weather));  // ↳ Mit den Winden jenes Tages.
    // Ausblick im Pflanzenrat: Glas hält Regen ab, im Regenschatten kommt morgen nur ein Teil an, sonst alles.
    string RainOutlook(Site place)=>place.Kind=="glass"?"Das Glasdach hält Regen ab.":  // ↳ Unter Glas kein Regen.
        F.Forecast=="rain"&&RainShareOf(place,F.Day+1,F.Forecast) is var share&&share<.95f?  // ↳ Angesagter Regen mit dem Wind von morgen.
        $"Im Regenschatten erreicht morgen nur etwa {MathF.Round(share*100):0} % des Regens die Erde.":"Niederschlag erreicht die Erde hier direkt.";  // ↳ Teil oder voller Regen.
}  // ↳ Ende von Valley
