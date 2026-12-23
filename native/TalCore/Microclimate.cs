using System.Numerics;  // ↳ Berechnet den Schatten unabhängig von Kamera und Grafikbibliothek.
using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The game uses a compressed calendar at 51° north. All directions are in
// world space (+X east, +Z south), independent of the camera and quality level.
public readonly record struct SunPosition(float Year,float Height,float Azimuth,float Hours)  // ↳ Definiert den Datensatz SunPosition
{  // ↳ Beginn von SunPosition
    public static SunPosition At(int season,int date,int length,float hour)  // ↳ Definiert At mit Rückgabetyp SunPosition
    {  // ↳ Beginn von At
        float year=(season+(date-1f+hour/24)/Max(1,length))*.25f;  // ↳ Initialisiert year mit (season+(date-1f+hour/24)/Max(1,length))*…
        const float lat=51*PI/180;  // ↳ Initialisiert lat mit 51*PI/180
        float dec=.4091f*Sin(Tau*year),meridian=(hour-12.05f)*PI/12;  // ↳ Legt dec, meridian vom Typ float an
        float height=Sin(lat)*Sin(dec)+Cos(lat)*Cos(dec)*Cos(meridian);  // ↳ Initialisiert height mit Sin(lat)*Sin(dec)+Cos(lat)*Cos(dec)*Cos…
        float azimuth=Atan2(-Sin(meridian),Sin(lat)*Cos(meridian)-Cos(lat)*Tan(dec));  // ↳ Initialisiert azimuth mit Atan2(-Sin(meridian),Sin(lat)*Cos(meridian…
        return new(year,height,azimuth,24/PI*Acos(Math.Clamp(-Tan(lat)*Tan(dec),-1,1)));  // ↳ Liefert eine neue Instanz mit (year,height,azimuth,24/PI*Acos(Math.Clamp…
    }  // ↳ Ende von At
}  // ↳ Ende von SunPosition

public readonly record struct Wind(float X,float Z,float Speed,float Gust)  // ↳ Definiert den Datensatz Wind
{  // ↳ Beginn von Wind
    // Stable integer mixing avoids changing the farm's weather random stream.
    public static float Noise(uint seed,int x,int z,int day=0)  // ↳ Definiert Noise mit Rückgabetyp float
    {  // ↳ Beginn von Noise
        unchecked{  // ↳ Setzt Noise fort
            uint h=seed^((uint)x*0x9e3779b9u)^((uint)z*0x8da6b343u)^((uint)day*0x6c8e9cf5u);  // ↳ Initialisiert h mit seed^((uint)x*0x9e3779b9u)^((uint…
            h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;h^=h>>16;  // ↳ Aktualisiert h über ^= mit h>>16
            return (h>>8)*(1f/16777216);  // ↳ Liefert (h>>8)*(1f/16777216)
        }  // ↳ Ende von Noise
    }  // ↳ Ende von Noise

    public static Wind At(uint seed,int day,string weather,float hour)  // ↳ Definiert At mit Rückgabetyp Wind
    {  // ↳ Beginn von At
        float time=day+hour/24f;  // ↳ Initialisiert time mit day+hour/24f
        float phase=Noise(seed,7,19)*Tau;  // ↳ Initialisiert phase mit Noise(seed,7,19)*Tau
        float angle=1.1f+phase+.97f*Sin(.71f*time+phase)+.38f*Sin(time*4.83f)+.19f*Sin(time*12.73f-phase);  // ↳ Initialisiert angle mit 1.1f+phase+.97f*Sin(.71f*time+phase)+…
        float baseSpeed=weather switch{"rain"=>7.9f,"snow"=>5.7f,"mist"=>.91f,"cloud"=>4.32f,_=>2.54f};  // ↳ Initialisiert baseSpeed mit den passenden Fall für weather
        float speed=baseSpeed*(.57f+.64f*Noise(seed,2,7,day)+.17f*Sin(time*11+phase)+.071f*Sin(time*28.1f));  // ↳ Initialisiert speed mit baseSpeed*(.57f+.64f*Noise(seed,2,7,day)+…
        return new(Cos(angle),Sin(angle),speed,speed*(1.22f+.65f*Noise(seed,day,3)));  // ↳ Liefert eine neue Instanz mit (Cos(angle),Sin(angle),speed,speed*(1.22f+…
    }  // ↳ Ende von At

    // Air travels along (X,Z). The compass names its origin, clockwise from north.
    public int FromDegrees=>((int)Round(Atan2(-X,Z)*180/PI)+360)%360;  // ↳ FromDegrees liefert ((int)Round(Atan2(-X,Z)*180/PI)+360)%360
    public string FromCompass=>Compass(FromDegrees);  // ↳ FromCompass liefert Compass(FromDegrees)
    public static string Compass(int degrees)=>((degrees+22)/45%8) switch{  // ↳ Compass liefert den passenden Fall für ((degrees+22)/45%8)
        0=>"N",1=>"NO",2=>"O",3=>"SO",4=>"S",5=>"SW",6=>"W",_=>"NW"};  // ↳ Für 0 gilt "N"

    public int Sector=>((int)Round(Atan2(Z,X)*8/PI)+16)%16;  // ↳ Sector liefert ((int)Round(Atan2(Z,X)*8/PI)+16)%16
    public static Wind InSector(int sector)=>new(Cos(sector*PI/8),Sin(sector*PI/8),1,1);  // ↳ InSector liefert eine neue Instanz mit (Cos(sector*PI/8),Sin(sector*PI/8),1,1)
}  // ↳ Ende von Wind

public enum SoilKind { Lehm, Sand, Humus, Ton }  // ↳ Definiert die Aufzählung SoilKind

public readonly record struct LocalClimate(float SunHours,float DayLength,float Temperature,float GroundTemperature,  // ↳ Definiert den Datensatz LocalClimate
    float Humidity,float Evaporation,float Breeze,float Gust,float Shelter,float Slope,  // ↳ Übernimmt Humidity vom Typ float
    bool Glass,SoilKind Ground,float Shade,float Rain,float Height,float ToLightX,float ToLightZ,bool Bentonite=false)  // ↳ Bentonite: Sand dieses Felds mit Bentonit (BP-040.07).
{  // ↳ Beginn von LocalClimate
    public string SoilName=>Ground switch{SoilKind.Sand=>Bentonite?"Sand mit Bentonit":"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"};  // ↳ Behandelter Sand trägt den Zusatz „mit Bentonit“ (BP-040.07).
}  // ↳ Ende von LocalClimate

// The scene, the field inspector and the daily simulation sample one and the
// same obstacle grid. Only the small footprint around a parcel is inspected.
public sealed partial record Site{  // ↳ Stoff und Volant haben dieselben Abmessungen für Licht und sichtbares Modell.
    public const int CanopySides=10;  // ↳ Zehn Bahnen laufen zur gemeinsamen Schirmspitze.
    public const float CanopyHeight=2.38f;  // ↳ Höhe in Metern über dem Mastfuß.
    public const float ParasolDeck=.076f,CanopyFoldRoot=.05f,CanopyFoldMax=.29f;  // ↳ Pflasterhöhe, oberer Stoffkranz und äußerster Faltenradius in Metern.
    static float Pleat(float u)=>(1-Cos(2*Tau*u))*.5f;  // ↳ Die zwei äußeren Falten jeder Bahn liegen bei einem Viertel und drei Vierteln.
    public static float CanopyFoldRadius(float u)=>.108f+(CanopyFoldMax-.108f)*Pleat(u);  // ↳ Abstand der unteren Stoffkante vom Mast.
    public static float CanopyCloth(float u,float v,bool folded)=>folded?CanopyHeight+v*(1.124f+.03f*Pleat(u)-CanopyHeight):CanopyCloth(u,v);  // ↳ Falten fallen vom Aufhängekranz geradlinig zum wechselnd hohen Saum.
    public static float CanopyHem(float u,bool folded)=>CanopyCloth(u,1,folded)-(.103f+.038f*Sin(PI*u));  // ↳ Beide Stellungen tragen denselben Volant.
    public static float CanopyCloth(float u,float v)=>CanopyHeight-v*(.209f+.115f*v+.041f*Sin(PI*u));  // ↳ Quer zwischen den Streben hängt die Bahn zum Rand hin durch.
    public static float CanopyHem(float u)=>CanopyHem(u,false);  // ↳ Bei bisheriger Verwendung bleibt der Schirm geöffnet.
}  // ↳ Ende der gemeinsam verwendeten Schirmmaße.

public sealed partial class ClimateGrid  // ↳ Definiert die Klasse ClimateGrid
{  // ↳ Beginn von ClimateGrid
    const int Side=72;  // ↳ Initialisiert Side mit 72
    readonly float[] baseHeight=new float[Side*Side],top=new float[Side*Side];  // ↳ Legt baseHeight, top vom Typ float[] an
    readonly byte[] water=new byte[Side*Side],sealedGround=new byte[Side*Side];  // ↳ Legt water, sealedGround vom Typ byte[] an
    readonly int[] owner=new int[Side*Side];  // ↳ Initialisiert owner mit new int[Side*Side]
    readonly List<Canopy>? canopies;  // ↳ Freie und zusammengefaltete Dächer werfen ihren eigenen, vom Boden getrennten Schatten.
    readonly HashSet<int>? foldedMasts;  // ↳ Enthält nur die wirksame Standortkennung jedes zusammengefalteten Schirms.
    readonly Valley farm;  // ↳ Legt farm vom Typ Valley an
    readonly int day;  // ↳ Legt day vom Typ int an
    readonly WayMap map;  // ↳ Legt map vom Typ WayMap an
    readonly Relief? relief;  // ↳ Legt relief vom Typ Relief? an
    internal bool OpenGround(Cell p)=>owner[p.Index]<=0;  // ↳ OpenGround liefert owner[p.Index]<=0
    internal bool Current(Valley v)=>map==v.Map&&day==v.F.Day&&v.S.Terrain==relief;  // ↳ Current liefert map==v.Map&&day==v.F.Day&&v.S.Terrain=…

    internal ClimateGrid(Valley v)  // ↳ Initialisiert eine Instanz von ClimateGrid
    {  // ↳ Beginn von ClimateGrid
        farm=v;day=v.F.Day;map=v.Map;relief=v.S.Terrain;  // ↳ Setzt farm auf v
        for(int i=0;i<top.Length;i++){  // ↳ Wiederholt den Schritt, solange i<top.Length
            var p=Cell.At(i);  // ↳ Initialisiert p mit Cell.At(i)
            baseHeight[i]=top[i]=(float)v.Elevation(p.X+.5,p.Z+.5);  // ↳ Setzt baseHeight[i] auf top[i]=(float)v.Elevation(p.X+.5,p.Z+.5)
        }  // ↳ Ende von Zählschleife
        if(v.Diary.Nature?.Land is {} cover){  // ↳ Führt den Zweig aus, wenn v.Diary.Nature?.Land is {} cover
            for(int i=0;i<top.Length;i++){  // ↳ Wiederholt den Schritt, solange i<top.Length
                if(cover.Wood[i]<10)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls cover.Wood[i]<10
                top[i]+=Vegetation.BrushHeight(cover.Wood[i]);  // ↳ Ergänzt top[i] um Vegetation.BrushHeight(cover…
                owner[i]=-1;dense[i]=Brush;  // ↳ Setzt owner[i] auf -1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung v.Diary.Nature?.Land is {} cover
        foreach(var table in v.S.Sites)if(table.Chairs is {Folded:true} finish&&!finish.InStore(ChairFinish.Parasol))  // ↳ Auch nach Versetzen der Terrasse kann der freie Schirm vor seinem Tisch gespeichert sein.
            (foldedMasts??=[]).Add(finish.Garden(0)??table.Id);  // ↳ Der Stoff liegt entweder am Tisch oder auf der Wiese, nie an beiden Orten.
        var crops=v.F.Tiles.ToDictionary(t=>t.Id);  // ↳ Initialisiert crops mit v.F.Tiles.ToDictionary(t=>t.Id)
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            bool folded=foldedMasts?.Contains(site.Id)==true;  // ↳ Bei ausgelagertem Schirm gilt die Faltung nur für den eigenständigen Mast.
            if(site.Kind=="parasol"||folded){  // ↳ Offene Schirme am Tisch behalten die bisherige Rasterwirkung.
                var (x,z)=site.ParasolCentre;float yaw=site.Degrees*(PI/180);  // ↳ Der Mast steht am frei gewählten Mittelpunkt und dreht die Stoffbahnen mit.
                float y=(float)v.Elevation(site.X,site.Z)+(site.Kind=="terrace"?Site.ParasolDeck:0);  // ↳ Der Mast steht am Tisch auf dem Pflaster und auf der Wiese direkt auf dem Boden.
                (canopies??=[]).Add(new(site.Id,(float)x,y,(float)z,Cos(yaw),Sin(yaw),folded));  // ↳ Die Faltung ändert die benutzte Stofffläche, nicht den Platzbedarf beim Öffnen.
                if(site.Kind=="parasol")continue;  // ↳ Die Wiese behält ihre Bodenwerte. Am Tisch werden auch die übrigen Möbel eingetragen.
            }  // ↳ Ende der getrennten Schirmaufnahme.
            float h=site.Kind switch{  // ↳ Initialisiert h mit den passenden Fall für site.Kind
                "wood"=>6.15f,"apple"=>1.18f+(v.Fruit(site.Id)?.Stage??0)*1.19f,  // ↳ Für "wood" gilt 6.15f
                "house"=>5.28f,"inn"=>6.72f,"hut"=>3.68f,"shed"=>3.13f,  // ↳ Für "house" gilt 5.28f
                Valley.HouseKind=>3.9f,  // ↳ Eigenheim: Merkzeichen für eine eigene Klimahöhe, je Meter gilt die Höhe des Dachs (BP-021.33).
                "glass"=>2.51f,"kitchen"=>3.36f,"coop"=>1.97f,"fence"=>1.27f,  // ↳ Für "glass" gilt 2.51f
                "terrace"=>folded||!site.ChairColours.OnDeck(ChairFinish.Parasol)?.96f:Site.CanopyHeight,  // ↳ Nur der offene Schirm am Tisch behält die frühere gemeinsame Höhe.
                "pump"=>1.63f,"market"=>3.05f,"stand"=>2.26f,"border"=>.85f,  // ↳ Unveränderte Höhen der übrigen Objekte.
                Pasture.Kind=>2.42f,  // ↳ Pultdach des Offenstalls.
                Smokery.Kind=>2.42f,  // ↳ First der Räucherkammer aus SmokeModel.cs (BP-047.13).
                "yard"=>1.04f,"pot"=>.68f,"well"=>.94f,_=>0  // ↳ Für "yard" gilt 1.04f
            };  // ↳ Ende von Schleife über v.S.Sites
            if(site.Kind=="apple"&&v.SincePruning(site.Id) is >=0 and <6 and var after)  // ↳ Multipliziert h mit .78f+after*.036f, falls site.Kind=="apple"&&v.SincePruning(site…
                h*=.78f+after*.036f;  // ↳ Multipliziert h mit .78f+after*.036f
            if(site.Kind=="bed"&&crops.GetValueOrDefault(site.Id) is {Crop.Length:>0} t)  // ↳ Setzt h auf Valley.Atlas.Profiles[t.Crop].Height*…, falls site.Kind=="bed"&&crops…
                h=Valley.Atlas.Profiles[t.Crop].Height*.01f*t.Age/Max(1,t.Definition.Days);  // ↳ Setzt h auf Valley.Atlas.Profiles[t.Crop].Height*…
            byte density=site.Kind=="bed"?Crop:Density(site);  // ↳ Die Restmöbel bremsen den Wind schwächer als der vollständig aufgespannte Schirm.
            foreach(var c in site.Cells()){  // ↳ Verarbeitet jedes c aus site.Cells()
                if(site.Kind=="apple"&&site.Pivot!=null&&c!=site.At)continue;  // ↳ Die Krone gehört zu einem einzigen Stamm, auch an der Grenze mehrerer Felder.
                if(!c.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !c.Inside
                int i=c.Index;  // ↳ Initialisiert i mit c.Index
                if(h>0||owner[i]<=0||top[i]<=baseHeight[i]){  // ↳ Eine Fläche ohne eigene Klimahöhe darf in einer Randzelle keinen bereits erfassten Baum oder Baukörper löschen.
                    float lift=site.House is {Cells.Count:>0} home?home.RoofHeight(c.X+.5f,c.Z+.5f):h;  // ↳ Das Eigenheim ist je Meter so hoch wie sein Dach über der Feldmitte, Mansarde, Pultdach und Obergeschoss also höher als ein flaches Dach.
                    top[i]=baseHeight[i]+lift;owner[i]=site.Id;dense[i]=density;  // ↳ Höhe, Zuordnung und Winddichte gehören immer zur gleichen Quelle.
                }  // ↳ Wasser und versiegelter Boden wirken unabhängig vom Schatten weiter.
                if(site.Kind is "lake" or "pond")water[i]=1;  // ↳ Setzt water[i] auf 1, falls site.Kind is "lake" or "pond"
                if(site.Pavers||site.Kind is "house" or "hut" or "inn" or "shed" or "kitchen" or "market" or Valley.HouseKind)  // ↳ Unter Häusern samt Eigenheim ist der Boden versiegelt.
                    sealedGround[i]=1;  // ↳ Setzt sealedGround[i] auf 1
            }  // ↳ Ende von Schleife über site.Cells()
        }  // ↳ Ende von Schleife über v.S.Sites
        Crowns(v);  // ↳ Ruft Crowns mit v auf
    }  // ↳ Ende von ClimateGrid

    // Every tested spot on the farm shares one solar path. A new grid is
    // created on day change, and a change of calendar invalidates the path.
    readonly record struct Ray(float X,float Z,float Rise,bool Low)  // ↳ Definiert den Datensatz Ray
    {  // ↳ Beginn von Ray
        public Ray(SunPosition sun):this(Sin(sun.Azimuth),Cos(sun.Azimuth),  // ↳ Initialisiert eine Instanz von Ray
            sun.Height/Sqrt(Max(.001f,1-sun.Height*sun.Height)),sun.Height<.02f){}  // ↳ Übergibt sun.Height/Sqrt(Max(.001f,1-sun.Height*sun…
    }  // ↳ Ende von Ray
    const int ShadowReach=19;  // ↳ Derselbe maximale Strahlweg gilt für Rasterhindernisse und frei stehende Schirme.
    readonly record struct Canopy(int Id,float X,float Y,float Z,float C,float S,bool Folded){  // ↳ Pro Mast genau eine Stellung und eine Weltlage.
        internal bool Blocks(Cell sample,float height,Ray ray){  // ↳ Prüft den Lichtweg vom Zellmittelpunkt zur Sonne.
            float x=sample.X+.5f-X,z=sample.Z+.5f-Z,y=height-Y;  // ↳ Bezugspunkt ist der Mastfuß auf dem tatsächlichen Gelände.
            float radius=Folded?Site.CanopyFoldMax:(float)Site.ParasolRadius;  // ↳ Bereits die schnelle Vorprüfung beschränkt den gefalteten Schatten auf den schmalen Stoff.
            float along=-x*ray.X-z*ray.Z;  // ↳ Entfernung bis zur Projektion des Masts auf den Lichtstrahl.
            if(along< -radius||along>ShadowReach+radius||Abs(x*ray.Z-z*ray.X)>radius)return false;  // ↳ Der Strahl verläuft vor, hinter oder neben dem gesamten Dach.
            if(y+Max(0,along-radius)*ray.Rise>Site.CanopyHeight||y+Min(ShadowReach,along+radius)*ray.Rise<(Folded?.98f:1.87f))return false;  // ↳ Licht unter der niedrigsten Saumkante oder über der Kappe geht vorbei.
            var origin=new Vector3(x*C+z*S,y,z*C-x*S);  // ↳ Den Messpunkt zurück in das lokale System der Stoffbahnen drehen.
            var direction=new Vector3(ray.X*C+ray.Z*S,ray.Rise,ray.Z*C-ray.X*S);  // ↳ Auch die Sonne wird relativ zu den Streben betrachtet.
            foreach(var panel in Folded?Folds:Panels)if(panel.Hit(origin,direction))return true;  // ↳ Geschlossener Stoff und offenes Dach werfen nie gleichzeitig Schatten.
            return false;  // ↳ Das Licht fällt zwischen Rand und Boden hindurch.
        }  // ↳ Ende des örtlichen Schattentests.
        readonly record struct Panel(Vector3 Corner,Vector3 U,Vector3 V){  // ↳ Ein Stoffdreieck mit zwei bereits vorberechneten Kanten.
            internal bool Hit(Vector3 origin,Vector3 direction){  // ↳ Der Strahl muss die Ebene innerhalb der drei Kanten treffen.
                var normal=Vector3.Cross(direction,V);float determinant=Vector3.Dot(U,normal);  // ↳ Schnitt nach Möller und Trumbore ohne Bevorzugung einer Stoffseite.
                if(Abs(determinant)<1e-8f)return false;  // ↳ Parallel zur Bahn laufendes Licht hat keinen eindeutigen Schnitt.
                var offset=origin-Corner;float u=Vector3.Dot(offset,normal)/determinant;  // ↳ Erste Koordinate im Dreieck.
                const float seam=.00001f;  // ↳ Verhindert Lichtspalten durch Rundung direkt auf einer Naht.
                if(u< -seam||u>1+seam)return false;  // ↳ Bereits neben der Bahn.
                var side=Vector3.Cross(offset,U);float v=Vector3.Dot(direction,side)/determinant;  // ↳ Zweite Koordinate relativ zur gemeinsamen Ecke.
                if(v< -seam||u+v>1+seam)return false;  // ↳ Außerhalb der übrigen beiden Kanten.
                float t=Vector3.Dot(V,side)/determinant;  // ↳ Waagerechte Entfernung vom Messpunkt zum Schnitt.
                return t is >=0 and <=ShadowReach;  // ↳ Nur Stoff zwischen Messpunkt und Sonne kann abschatten.
            }  // ↳ Ende der Dreiecksprüfung.
        }  // ↳ Ende der Stofffläche.
        static readonly Panel[] Panels=MakePanels(false),Folds=MakePanels(true);  // ↳ Je Stellung ein einziger geteilter Satz an Stoffdreiecken.
        static Panel[] MakePanels(bool folded){  // ↳ Die Stoffpunkte folgen denselben Maßen und Falten wie die Darstellung.
            var panels=new List<Panel>();  // ↳ Dieser Aufbau erfolgt nur einmal.
            void Add(Vector3 a,Vector3 b,Vector3 c)=>panels.Add(new(a,b-a,c-a));  // ↳ Die Kanten müssen beim einzelnen Lichttest nicht neu entstehen.
            static Vector3 Tip(int i){float angle=i*Tau/Site.CanopySides;return new(Cos(angle),0,Sin(angle));}  // ↳ Dieselbe erste Strebe zeigt in der Grundstellung nach Osten.
            for(int i=0;i<Site.CanopySides;i++){  // ↳ Alle Bahnen stimmen an den Nähten überein.
                var left=Tip(i);var right=Tip(i+1);  // ↳ Die beiden benachbarten Schirmstreben.
                Vector3 Cloth(float u,float v){  // ↳ Eine geschlossene Bahn läuft zum gerundeten Kranz, eine offene zur Spitze.
                    if(!folded)return Vector3.Lerp(left,right,u)*((float)Site.ParasolRadius*v)+Vector3.UnitY*Site.CanopyCloth(u,v);  // ↳ Bisherige offene Fläche unverändert lassen.
                    float angle=(i+u)*Tau/Site.CanopySides,r=Site.CanopyFoldRoot+v*(Site.CanopyFoldRadius(u)-Site.CanopyFoldRoot);  // ↳ Vom Kranz bis zur inneren oder äußeren Falte.
                    return new(Cos(angle)*r,Site.CanopyCloth(u,v,true),Sin(angle)*r);  // ↳ Hängender Stoff über der jeweiligen Bodenhöhe.
                }  // ↳ Ende der gemeinsamen Bahngeometrie.
                Vector3 Hem(float u)=>Cloth(u,1) with{Y=Site.CanopyHem(u,folded)};  // ↳ Der Saum folgt beim Schließen der Sternform des Stoffes.
                for(int j=0;j<4;j++){  // ↳ Den Durchhang zwischen zwei Streben berücksichtigen.
                    float u=j*.25f,w=u+.25f;  // ↳ Linker und rechter Rand des Streifens.
                    if(folded)Add(Vector3.UnitY*Site.CanopyHeight,Cloth(u,0),Cloth(w,0));  // ↳ Die Kappe oben am Kranz lässt kein Lichtloch über dem Mast.
                    for(int k=0;k<4;k++){  // ↳ Vier abgestufte Radien bilden die gewölbte Dachfläche.
                        float r=k*.25f;var a=Cloth(u,r);var c=Cloth(w,r+.25f);  // ↳ Die Diagonale entspricht der sichtbaren Stoffbahn.
                        Add(a,Cloth(u,r+.25f),c);if(folded||k>0)Add(a,c,Cloth(w,r));  // ↳ Bei geschlossenem Stoff besitzt auch der obere Abschnitt vier verschiedene Ecken.
                    }  // ↳ Ende der Dachfläche des Streifens.
                    Add(Cloth(u,1),Cloth(w,1),Hem(w));Add(Cloth(u,1),Hem(w),Hem(u));  // ↳ Auch der Volant fängt flach einfallendes Licht auf.
                }  // ↳ Ende des Streifens.
            }  // ↳ Ende der zehn Bahnen.
            return panels.ToArray();  // ↳ Bei Messungen entstehen keine weiteren Dreiecke.
        }  // ↳ Ende des gemeinsamen Schattenmodells.
    }  // ↳ Ende des frei aufgestellten Schirms.
    const int Steps=9;  // ↳ Initialisiert Steps mit 9
    readonly Ray[] sunlight=new Ray[Steps];  // ↳ Initialisiert sunlight mit new Ray[Steps]
    SunPosition noon;  // ↳ Legt noon vom Typ SunPosition an
    (int Season,int Date,int Length) sampled;  // ↳ Legt sampled vom Typ (int Season,int Date,int Length) an
    void SampleSun(int season,int date,int length)  // ↳ Definiert die Aktion SampleSun
    {  // ↳ Beginn von SampleSun
        if(sampled==(season,date,length))return;  // ↳ Beendet den Aufruf, falls sampled==(season,date,length)
        sampled=(season,date,length);  // ↳ Setzt sampled auf (season,date,length)
        noon=SunPosition.At(season,date,length,12);  // ↳ Setzt noon auf SunPosition.At(season,date,length,12)
        for(int i=0;i<Steps;i++){  // ↳ Wiederholt den Schritt, solange i<Steps
            float at=12.05f+((i+.5f)/Steps-.5f)*noon.Hours;  // ↳ Initialisiert at mit 12.05f+((i+.5f)/Steps-.5f)*noon.Hours
            sunlight[i]=new(SunPosition.At(season,date,length,at));  // ↳ Setzt sunlight[i] auf eine neue Instanz mit (SunPosition.At(season,date,length,at))
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von SampleSun

    public bool Shaded(Cell p,SunPosition sun,int ignore=0)=>Shaded(p,new Ray(sun),ignore);  // ↳ Shaded liefert Shaded(p,new Ray(sun),ignore)

    bool Shaded(Cell p,Ray ray,int ignore)  // ↳ Definiert Shaded mit Rückgabetyp bool
    {  // ↳ Beginn von Shaded
        if(!p.Inside||ray.Low)return true;  // ↳ Liefert true, falls !p.Inside||ray.Low
        float dx=ray.X,dz=ray.Z,h=baseHeight[p.Index]+.18f,rise=ray.Rise;  // ↳ Legt dx, dz, h, rise vom Typ float an
        for(int i=1;i<=ShadowReach;i++){  // ↳ Die bisherige Entfernung der Rasterprobe bleibt unverändert.
            var c=p.Offset((int)Round(dx*i),(int)Round(dz*i));  // ↳ Initialisiert c mit p.Offset((int)Round(dx*i),(int)Round(dz*i)…
            if(!c.Inside)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !c.Inside
            int k=c.Index;  // ↳ Initialisiert k mit c.Index
            if((owner[k]==ignore?baseHeight[k]:top[k])>h+rise*i)return true;  // ↳ Liefert true, falls (owner[k]==ignore?baseHeight[k]:top[k]…
        }  // ↳ Ende von Zählschleife
        if(canopies!=null)foreach(var roof in canopies)if(roof.Id!=ignore&&roof.Blocks(p,h,ray))return true;  // ↳ Nur bei freiem Lichtweg zusätzlich die tatsächlich ausgelagerten Dächer prüfen.
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Shaded

    // BP-103.13 · Anteil der Sonnenstrahlung je Wetter und Lufttemperatur des offenen Tals ohne Ort: Jahreslauf,
    // Tageslaune und Bewölkung. At ergänzt die Lage des Felds, die Talprognose (WeatherStation.cs) sagt genau diesen
    // Wert für den nächsten Tag an. Die Summe läuft in derselben Reihenfolge wie zuvor in At, das Hofklima bleibt gleich.
    internal static float Flux(string weather)=>weather switch{"sun"=>1,"cloud"=>.66f,"rain"=>.39f,"mist"=>.48f,_=>.32f};  // ↳ Sonne voll, Wolken, Nebel und Regen schwächer.
    internal static float ValleyAir(uint seed,int day,float year,float flux)=>  // ↳ Lufttemperatur des Tals für Tag und Sonnenjahr.
        11.75f+12.8f*Sin((year-.125f)*Tau)+6*(Wind.Noise(seed,day,42)-.5f)+3.6f*(flux-.64f);  // ↳ Jahreslauf, Tageslaune aus Kanal 42 und Bewölkung.

    internal static SoilKind GroundAt(uint seed,Cell p)  // ↳ GroundAt liefert (SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6…
        =>(SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6,(p.Z+36)/6,79)*4);  // ↳ Bestimmt das Ergebnis aus (SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6…

    public LocalClimate At(Cell p,int ignore=0,bool glass=false)  // ↳ Definiert At mit Rückgabetyp LocalClimate
    {  // ↳ Beginn von At
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !p.Inside
        var f=farm.F;  // ↳ Initialisiert f mit farm.F
        uint seed=farm.S.Seed;  // ↳ Initialisiert seed mit farm.S.Seed
        // Preserve the fixed reference hour for growth, even if a map is open.
        var wind=WindAt(p,Wind.At(seed,f.Day,f.Weather,14),ignore,glass);  // ↳ Initialisiert wind mit WindAt(p,Wind.At(seed,f.Day,f.Weather,14)…
        SampleSun(f.Season,f.Date,f.Options.Length);  // ↳ Ruft SampleSun auf
        float h=baseHeight[p.Index],incline=0,damp=0,paving=0;  // ↳ Legt h, incline, damp, paving vom Typ float an
        for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++){  // ↳ Wiederholt den Schritt, solange x<=4
            var q=p.Offset(x,z);  // ↳ Initialisiert q mit p.Offset(x,z)
            int r=x*x+z*z;  // ↳ Initialisiert r mit x*x+z*z
            if(!q.Inside||r>16)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !q.Inside||r>16
            int i=q.Index;  // ↳ Initialisiert i mit q.Index
            if(r==1)incline=Max(incline,Abs(h-baseHeight[i]));  // ↳ Setzt incline auf Max(incline,Abs(h-baseHeight[i])), falls r==1
            damp=Max(damp,water[i]*(1-Sqrt(r)*.21f));  // ↳ Setzt damp auf Max(damp,water[i]*(1-Sqrt(r)*.21f))
            paving=Max(paving,sealedGround[i]*(1-Sqrt(r)*.21f));  // ↳ Setzt paving auf Max(paving,sealedGround[i]*(1-Sqrt(r)*.21f…
        }  // ↳ Ende von Zählschleife
        float hours=0,xLight=0,zLight=0;  // ↳ Legt hours, xLight, zLight vom Typ float an
        foreach(var ray in sunlight){  // ↳ Verarbeitet jedes ray aus sunlight
            if(Shaded(p,ray,ignore))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Shaded(p,ray,ignore)
            hours+=noon.Hours/Steps;  // ↳ Ergänzt hours um noon.Hours/Steps
            xLight+=ray.X/Steps;zLight+=ray.Z/Steps;  // ↳ Ergänzt xLight um ray.X/Steps
        }  // ↳ Ende von Schleife über sunlight
        float shade=1-hours/noon.Hours;  // ↳ Initialisiert shade mit 1-hours/noon.Hours
        float flux=Flux(f.Weather);  // ↳ Anteil der Sonnenstrahlung beim heutigen Wetter, wie in der Talprognose.
        var room=glass?farm.GlassAirOf(ignore):Valley.GlassAir.Closed;  // ↳ Lüftung und Schattierung des Gewächshauses (BP-045.06/07), geschlossen ohne Gewebe alles 1.
        float light=flux*hours*(glass?.87f*room.Light:1f);  // ↳ Glas lässt 87 % durch, ausgezogenes Gewebe nimmt den überspannten Reihen Licht.
        float rain=RainAmount(seed,day,f.Weather);  // ↳ Tagesmenge im offenen Tal, dieselbe Rechnung wie für Regenmesser und Beete (BP-103.14).
        float breeze=wind.Speed;  // ↳ Initialisiert breeze mit wind.Speed
        float air=ValleyAir(seed,day,noon.Year,flux)  // ↳ Beginnt mit der Luft des offenen Tals, die auch die Talprognose ansagt.
            -.11f*h+1.84f*paving-1.61f*damp-2.12f*shade;  // ↳ Ergänzt Höhe, Pflaster, Wassernähe und Schatten des Felds.
        if(f.Weather=="snow")air=Min(-1,air);  // ↳ Setzt air auf Min(-1,air), falls f.Weather=="snow"
        if(glass)air+=(4.6f+light*.28f)*room.Keep;  // ↳ Glasüberschuss, offene Lüftung führt einen Teil davon ab.
        float humidity=Math.Clamp(61+15*damp+10*shade+24*(1-flux)-.94f*(air-13)-1.3f*breeze+(glass?9*room.Damp:0),22,99);  // ↳ Feuchte aus Wasser, Schatten, Wolken, Luft und Wind, unter Glas 9 Punkte mehr, offene Lüftung nimmt sie mit.
        // During sustained precipitation the wet canopy limits drying even
        // at an exposed site. The greenhouse has its own humidity balance.
        if(!glass&&rain>0)humidity=Max(humidity,73+rain*.89f);  // ↳ Setzt humidity auf Max(humidity,73+rain*.89f), falls !glass&&rain>0
        if(!glass&&f.Weather=="mist")humidity=Max(humidity,88);  // ↳ Setzt humidity auf Max(humidity,88), falls !glass&&f.Weather=="mist"
        var soil=GroundAt(seed,p);  // ↳ Initialisiert soil mit GroundAt(seed,p)
        bool clay=soil==SoilKind.Sand&&Clay(p.Index);  // ↳ Bentonit im Sand dieses Felds (BP-040.07).
        float ground=air*.81f+1.2f+light*.32f+1.1f*paving-1.84f*damp;  // ↳ Initialisiert ground mit air*.81f+1.2f+light*.32f+1.1f*paving-1…
        float evaporation=Math.Clamp((light*.54f+Max(0,air)*.32f+breeze*.72f)*(1.23f-humidity*.01f)  // ↳ Initialisiert evaporation mit den begrenzten Wert aus ((light*.54f+Max(0,air)*.32f+breeze*.72f)*…
            *(soil==SoilKind.Sand?clay?BentoniteSoil.SandFactor:1.33f:soil==SoilKind.Ton?.73f:1)*(1+.21f*incline),0,28);  // ↳ Behandelter Sand verdunstet weniger, Lehm, Humus und Ton bleiben gleich.
        return new(light,noon.Hours,air,ground,humidity,evaporation,breeze,wind.Gust,  // ↳ Liefert eine neue Instanz mit (light,noon.Hours,air,ground,humidity…
            wind.Shelter,incline,glass,soil,Math.Clamp(room.Light<1?1-(1-shade)*room.Light:shade,0,1),glass?0:rain,h,xLight,zLight,clay);  // ↳ Übergibt Windschutz, Neigung, Glas, Boden, Schatten samt ausgezogenem Gewebe, Regen, Höhe und ob Bentonit im Sand liegt.
    }  // ↳ Ende von At
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    ClimateGrid? climate;  // ↳ Legt climate vom Typ ClimateGrid? an
    public ClimateGrid Climate=>climate!=null&&climate.Current(this)?climate:climate=new(this);  // ↳ Climate liefert je nach climate!=null&&climate… entweder climate oder climate=new(this)
    // Das Gitter merkt sich die Wuchshöhe jedes Beets. Ernte, Aussaat und Räumen ändern sie mitten am Tag.
    // Ohne neues Gitter rechneten Schatten und Windschutz bis Mitternacht mit der alten Höhe, ein geladener Spielstand
    // dagegen mit der neuen. Kältestunden der Obstbäume und die Teichwärme liefen dann je nach Speicherzeitpunkt anders (BP-046.01).
    static (string Crop,int Age)? Growth(Tile? bed)=>bed==null?null:(bed.Crop,bed.Age);  // ↳ Kultur und Alter bestimmen die Wuchshöhe im Gitter.
    void Reshade((string Crop,int Age)? before,Tile? bed){  // ↳ Verwirft das Gitter, wenn eine Arbeit Kultur oder Alter des Beets geändert hat.
        if(before!=Growth(bed))climate=null;  // ↳ Die nächste Abfrage baut das Gitter mit der neuen Höhe, wie nach dem Laden.
    }  // ↳ Ende von Reshade
    // Snow cover is continuous in farm time. Use the same daily air,
    // shelter and incident sunlight as the crop model for melt.
    ClimateGrid? coverGrid;  // ↳ Legt coverGrid vom Typ ClimateGrid? an
    string coverSky="";  // ↳ Initialisiert coverSky mit ""
    float thawRate;  // ↳ Legt thawRate vom Typ float an
    public float SnowCover=>SnowAt(F.Minutes);  // ↳ SnowCover liefert SnowAt(F.Minutes)
    float SnowAt(double minute)  // ↳ Definiert SnowAt mit Rückgabetyp float
    {  // ↳ Beginn von SnowAt
        float previous=S.Water.SnowAtDawn*.01f;  // ↳ Initialisiert previous mit S.Water.SnowAtDawn*.01f
        float fraction=Math.Clamp((float)(minute/1440),0,1);  // ↳ Initialisiert fraction mit den begrenzten Wert aus ((float)(minute/1440),0,1)
        if(F.Weather=="snow"){  // ↳ Führt den Zweig aus, wenn F.Weather=="snow"
            float snow=.72f+.6f*Wind.Noise(S.Seed,F.Day,87);  // ↳ Initialisiert snow mit .72f+.6f*Wind.Noise(S.Seed,F.Day,87)
            return Math.Min(1,previous+snow*fraction);  // ↳ Liefert den kleineren Wert aus (1,previous+snow*fraction)
        }  // ↳ Ende von Bedingung F.Weather=="snow"
        if(previous<=0)return 0;  // ↳ Liefert 0, falls previous<=0
        var grid=Climate;  // ↳ Initialisiert grid mit Climate
        if(coverGrid!=grid||coverSky!=F.Weather){  // ↳ Führt den Zweig aus, wenn coverGrid!=grid||coverSky!=F.Weather
            coverGrid=grid;coverSky=F.Weather;  // ↳ Setzt coverGrid auf grid
            var area=ClimateAt(Home);  // ↳ Initialisiert area mit ClimateAt(Home)
            thawRate=.036f+.041f*Math.Max(0,area.Temperature)+.019f*area.SunHours+.034f*area.Rain;  // ↳ Setzt thawRate auf .036f+.041f*Math.Max(0,area.Temperature)+…
        }  // ↳ Ende von Bedingung coverGrid!=grid||coverSky!=F…
        return Math.Max(0,previous-thawRate*fraction);  // ↳ Liefert den größeren Wert aus (0,previous-thawRate*fraction)
    }  // ↳ Ende von SnowAt
    void SettleSnow()=>S.Water.SnowAtDawn=(int)MathF.Round(100*SnowAt(1440));  // ↳ SettleSnow liefert S.Water.SnowAtDawn=(int)MathF.Round…

    public Wind Airflow=>Wind.At(S.Seed,F.Day,F.Weather,(float)F.Minutes/60);  // ↳ Airflow liefert Wind.At(S.Seed,F.Day,F.Weather,(float)F…
    public LocalClimate ClimateAt(Site site)=>Climate.At(new((int)Math.Floor(site.X),(int)Math.Floor(site.Z)),site.Id,site.Kind=="glass");  // ↳ ClimateAt liefert Climate.At(new((int)Math.Floor(site.X),…
}  // ↳ Ende von Valley
