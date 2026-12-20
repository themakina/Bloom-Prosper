using Bloom;  // ↳ Bindet Bloom; ein.
using System.Numerics;  // ↳ Bindet System.Numerics; ein.
using static Bloom.Result;  // ↳ Bindet static Bloom.Result; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Zentimeter ab Beetmitte. Der Index gehört immer zur selben Pflanze und damit
// zu ihrem bisherigen Wuchs, Stress und Gewebeschaden.
public readonly record struct PlantOffset(int East,int South)  // ↳ Erfasst einen Ort in ganzen Zentimetern relativ zur Beetmitte.
{  // ↳ Beginn von PlantPlaces
    [System.Text.Json.Serialization.JsonIgnore] public Vector2 Metres=>new(East/100f,South/100f);  // ↳ Rechnet den frei gesetzten Platz für Klima und Weltansicht in Meter um.
    public static PlantOffset At(Vector2 point)=>new((int)MathF.Round(point.X*100),(int)MathF.Round(point.Y*100));  // ↳ Rundet beide Achsen des angeklickten Ziels auf den nächsten Zentimeter.
}  // ↳ Ende von At
public readonly record struct SpacingReview(string Reason,int Nearest,int Distance,int Minimum)  // ↳ Liefert den Grund einer Sperre und die Entfernung zum nächsten Nachbarn.
{  // ↳ Beginn von At
    public bool OK=>Reason=="";  // ↳ Erlaubt ein Ziel ohne Sperrgrund.
}  // ↳ Ende von At

public sealed partial class Valley  // ↳ Verbindet freie Pflanzplätze mit Wuchs und Speicherung im Hof.
{  // ↳ Beginn von At
    // Derselbe leichte Versatz wie im bisherigen 3D-Modell. So bleiben alle
    // Nachbarpflanzen beim ersten manuellen Eingriff an Ort und Stelle.
    public static int BedVariant(uint seed,Cell at)=>((at.X>>1)*((seed&4)==0?1:-1)+(at.Z>>1)*2+(int)(seed&3))&3;  // ↳ Übernimmt die vier bisherigen Wuchsvarianten auch westlich des Ursprungs.
    public static Vector2 RowPoint(int i,int j,int across,int deep,int variant){  // ↳ Definiert die Aktion RowPoint.
        uint h=unchecked((uint)(i*45137+j*86171+variant*7691+12821));  // ↳ Kombiniert Reihe, Spalte und vorhandene Wuchsvariante zum festen Startwert.
        h=unchecked((h^(h>>13))*0x85ebca6bu);  // ↳ Mischt die Koordinaten wie beim bisherigen Pflanzmodell.
        h=unchecked((h^(h>>16))*0xc2b2ae35u);  // ↳ Verteilt den Versatz auf beide Achsen.
        float dx=((h&65535)/32767.5f-1)*MathF.Min(.068f,.228f/across);  // ↳ Begrenzt die Abweichung quer zur Reihe.
        float dz=((h>>16)/32767.5f-1)*MathF.Min(.062f,.225f/deep);  // ↳ Begrenzt den Versatz in der Tiefe bei dicht gesäten Pflanzen.
        return new((i+.5f-across*.5f)*(1.77f/across)+dx,(j+.5f-deep*.5f)*(1.76f/deep)+dz);  // ↳ Behält die Lage der bisherigen Pflanzlöcher bei.
    }  // ↳ Ende von RowPoint
    static Vector2 Relative(Site place,Planting pattern,int index,uint seed,Dictionary<int,PlantOffset>? moved){  // ↳ Berechnet die Kartenposition mit und ohne eigene Anpassung.
        if(moved!=null&&moved.TryGetValue(index,out var offset))return offset.Metres;  // ↳ Der gewählte Platz hat Vorrang vor der automatischen Verteilung.
        if(place.Form is {} shape)return shape.Roots(pattern.Plants)[index]-shape.Centre;  // ↳ Behält die berechneten Plätze innerhalb der gemalten Kontur bei.
        var p=RowPoint(index%pattern.Across,index/pattern.Across,pattern.Across,pattern.Rows,BedVariant(seed,place.At));  // ↳ Ermittelt p für Relative.
        if(place.Degrees==0)return p;  // ↳ Prüft die Bedingung (place.Degrees==0)return p;
        return Vector2.Transform(p,Matrix3x2.CreateRotation(place.Degrees*MathF.PI/180));  // ↳ Dreht die reguläre Reihe aus dem Beet in die Kartenrichtung.
    }  // ↳ Ende von Relative
    public Vector2[] PlantPlaces(Tile tile){  // ↳ Liefert die aktuelle Lage aller Pflanzen eines Beets.
        var site=By(tile.Id)!;  // ↳ Ermittelt site für PlantPlaces.
        var pattern=Planting.For(tile);  // ↳ Ermittelt pattern für PlantPlaces.
        var moved=History(tile)?.Positions;  // ↳ Ermittelt moved für PlantPlaces.
        var points=new Vector2[pattern.Plants];  // ↳ Ermittelt points für PlantPlaces.
        for(int i=0;i<points.Length;i++)points[i]=Relative(site,pattern,i,S.Seed,moved);  // ↳ Liefert die Mittelpunkte in derselben Reihenfolge wie die Einzelpflanzen.
        return points;  // ↳ Liefert points
    }  // ↳ Ende von PlantPlaces
    const int MaxClearance=20;  // ↳ Begrenzung und räumliche Suche verwenden dieselbe Obergrenze in Zentimetern.
    static int Clearance(Planting pattern)=>Math.Clamp(Math.Min(pattern.PitchCm,pattern.RowCm)/3,5,MaxClearance);  // ↳ Leitet den Mindestabstand aus der engeren Richtung ab.
    sealed class SeedNeighbours(BedSlice? target=null){  // ↳ Indiziert konkrete Pflanzpunkte eines gemeinsamen Beetrahmens in Weltzentimetern.
        readonly Dictionary<(int,int),List<(double X,double Z,int Gap)>> cells=[];  // ↳ Eine Zelle ist so breit wie der größtmögliche Pflanzabstand.
        static int CellOf(double cm)=>(int)Math.Floor(cm/MaxClearance);  // ↳ Behandelt beide Seiten des Weltursprungs gleich.
        void Put(double x,double z,int gap){  // ↳ Alle Quellen verwenden dieselbe Einheit und dieselbe räumliche Suche.
            if(target!=null&&(x<target.Left*100-MaxClearance||x>target.Right*100+MaxClearance||  // ↳ Nimmt nur Punkte im möglichen Abstand zum gewählten Teil auf.
                z<target.Top*100-MaxClearance||z>target.Bottom*100+MaxClearance))return;  // ↳ Bei gemeinsamer Mischsaat ohne Zielfilter bleiben alle Punkte erhalten.
            var cell=(CellOf(x),CellOf(z));  // ↳ Ordnet die Wurzel ihrem Suchbereich zu.
            if(!cells.TryGetValue(cell,out var list))cells[cell]=list=[];  // ↳ Legt nur tatsächlich belegte Zellen an.
            list.Add((x,z,gap));  // ↳ Der größere der beiden Pflanzabstände ist maßgeblich.
        }  // ↳ Ende der Punktaufnahme.
        public void Add(Site site,IEnumerable<PlantOffset> points,int gap){  // ↳ Verwendet bei jeder Teilfläche deren eigene Mitte.
            foreach(var p in points)Put(site.X*100+p.East,site.Z*100+p.South,gap);  // ↳ Behält auch Bruchteile eines Zentimeters aus freien Umrissen bei.
        }  // ↳ Ende der Flächenaufnahme.
        public void Rows(BedOutline shape,Planting layout,Dictionary<int,PlantOffset>? moved){  // ↳ Die Teilfläche bestimmt die Reihen bereits beim Vormerken eindeutig.
            int gap=Clearance(layout);  // ↳ Der Pflanzabstand hängt von der tatsächlich gewählten Dichte ab.
            var roots=shape.Roots(layout.Plants);  // ↳ Verwendet die gespeicherte Verteilung der Kontur ohne ein zweites Pflanzenfeld.
            for(int i=0;i<roots.Count;i++){  // ↳ Auch in einer teilweise geänderten Reihe zählen alle übrigen Pflanzplätze.
                if(moved!=null&&moved.TryGetValue(i,out var p))Put(shape.Centre.X*100d+p.East,shape.Centre.Y*100d+p.South,gap);  // ↳ Der neue Ort ersetzt den alten vollständig.
                else Put(roots[i].X*100d,roots[i].Y*100d,gap);  // ↳ Ungerundete Weltkoordinaten vermeiden künstlich knappe Abstände.
            }  // ↳ Ende der einzelnen Reihenplätze.
        }  // ↳ Ende der Reihenerfassung.
        public int Conflict(Site site,PlantOffset p,int gap)=>Conflict(site.X*100+p.East,site.Z*100+p.South,gap);  // ↳ Wandelt einen gesetzten Punkt in Weltzentimeter um.
        public int Conflict(double x,double z,int gap){  // ↳ Prüft auch die ungerundeten Weltpositionen der Reihen.
            int col=CellOf(x),row=CellOf(z);  // ↳ Beschränkt den Vergleich auf den unmittelbaren Umkreis.
            for(int j=row-1;j<=row+1;j++)for(int i=col-1;i<=col+1;i++){  // ↳ Erfasst auch diagonal benachbarte Wurzeln.
                if(!cells.TryGetValue((i,j),out var plants))continue;  // ↳ Freie Zellen benötigen keinen Abstandstest.
                foreach(var q in plants){  // ↳ Vergleicht die Punkte ohne Rundung auf volle Zentimeter.
                    int required=Math.Max(gap,q.Gap);  // ↳ Berücksichtigt die Platzansprüche beider Kulturen.
                    if((x-q.X)*(x-q.X)+(z-q.Z)*(z-q.Z)+.001<required*required)return required;  // ↳ Erlaubt die exakte Grenze wie bei gemeinsamer Mischsaat.
                }  // ↳ Ende des Vergleichs in einer Zelle.
            }  // ↳ Ende der Nachbarsuche.
            return 0;  // ↳ Der neue Punkt wahrt alle Abstände.
        }  // ↳ Ende der Einzelprüfung.
    }  // ↳ Ende der räumlichen Suche.
    SeedNeighbours? AdjacentSeeds(Site site,bool manualOnly=false){  // ↳ Alte Belegungen bleiben ladbar, nur neue Vorhaben fragen den aktuellen Bestand ab.
        if(site.Form?.Slice is not {} target)return null;  // ↳ Ungeteilte Beete haben keine Geschwisterflächen.
        SeedNeighbours? nearby=null;  // ↳ Baut die Suche nur für tatsächlich gesetzte oder reservierte Pflanzen auf.
        foreach(var other in S.Sites){  // ↳ Zwei getrennte Beete behalten ihre voneinander unabhängige Bewirtschaftung.
            if(other.Id==site.Id||other.BedNumber!=site.BedNumber||other.Form is not {Slice:{} bounds} shape)continue;  // ↳ Vergleicht nur andere Teile desselben Rahmens.
            if(bounds.Right<target.Left||bounds.Left>target.Right||bounds.Bottom<target.Top||bounds.Top>target.Bottom)continue;  // ↳ Ein ganzer Meter dazwischen übersteigt jeden geforderten Abstand.
            if(F.Find(other.Id) is {Crop.Length:>0} tile){  // ↳ Der gewachsene Bestand hat Vorrang vor geplanten Aufträgen.
                var positions=History(tile)?.Positions;  // ↳ Punktplätze und versetzte Reihenwurzeln liegen bereits als relative Zentimeter vor.
                if(manualOnly&&positions==null)continue;  // ↳ Unveränderte Reihen bleiben untereinander wie bisher zulässig.
                var layout=Planting.For(tile);  // ↳ Nutzt die tatsächlich ausgesäte Anzahl und Dichte.
                nearby??=new(target);  // ↳ Speichert nur die Wurzeln im Grenzbereich.
                if((manualOnly||tile.SpotCount>0)&&positions!=null)nearby.Add(other,positions.Values,Clearance(layout));  // ↳ Bei Punktsaat ist die gespeicherte Platzliste vollständig.
                else nearby.Rows(shape,layout,positions);  // ↳ Bei Reihen sind nur die von Hand versetzten Pflanzen gespeichert.
            }else if(PlannedSowing(other.Id) is {} job){  // ↳ Eigene und übergebene Aufträge reservieren dieselben vorgesehenen Plätze.
                if(manualOnly&&job.SeedPoints==null)continue;  // ↳ Eine neue Reihe braucht nur ausdrücklich gesetzte Nachbarplätze zu prüfen.
                var layout=Planting.For(Content.Goods[job.K],job.Density).On(other.Area);  // ↳ Die bekannte Fläche legt die Zahl der Reihenpflanzen fest.
                nearby??=new(target);  // ↳ Reservierungen verwenden denselben Grenzbereich wie der Bestand.
                if(job.SeedPoints is {} pending)nearby.Add(other,pending,Clearance(layout));  // ↳ Persönliche Punktsaat gibt feste Positionen vor.
                else nearby.Rows(shape,layout,null);  // ↳ Ein Reihenauftrag bleibt auch nach Übergabe und Laden räumlich wirksam.
            }  // ↳ Ohne Pflanze oder Auftrag bleibt die Teilfläche frei.
        }  // ↳ Ende der gemeinsamen Beetfläche.
        return nearby;  // ↳ Ohne konkrete Nachbarpunkte bleibt die bisherige Prüfung unverändert.
    }  // ↳ Ende der Bestandsaufnahme.
    string? RowSpacing(Site site,Planting layout){  // ↳ Prüft den neuen Reihenauftrag gegen feste Plätze jenseits der Teilungsgrenze.
        if(site.Form is not {Slice:not null} shape||AdjacentSeeds(site,true) is not {} nearby)return null;  // ↳ Ohne manuelle Nachbarplätze entfällt die Berechnung der Wurzeln.
        int gap=Clearance(layout);  // ↳ Der Abstand richtet sich nach der tatsächlich gewählten Dichte.
        foreach(var root in shape.Roots(layout.Plants))  // ↳ Verwendet dieselben Positionen wie die fertige Reihe.
            if(nearby.Conflict(root.X*100d,root.Y*100d,gap) is >0 and var cm)  // ↳ Bruchteile von Zentimetern bleiben beim Vergleich erhalten.
                return $"Lass mindestens {cm} cm Abstand zur Pflanze im Nachbarbereich.";  // ↳ Derselbe Grund wie beim Setzen eines Einzelpunkts.
        return null;  // ↳ Alle vorgesehenen Reihenplätze sind frei.
    }  // ↳ Ende der Prüfung für die Reihensaat.
    string? NeighbourSpacing(Site site,string crop,IReadOnlyList<PlantOffset> points,int density=0){  // ↳ Verwendet denselben Sperrgrund für Vorschau, Bestätigung und Versetzen.
        if(AdjacentSeeds(site) is not {} nearby)return null;  // ↳ Ohne Nachbarpunkte gibt es keine zusätzliche Einschränkung.
        int gap=Clearance(Planting.For(Content.Goods[crop],density));  // ↳ Der Reihenabstand hängt von der Kultur und Dichte ab.
        foreach(var p in points)if(nearby.Conflict(site,p,gap) is >0 and var cm)  // ↳ Meldet den ersten Konflikt mit einem anderen Teilbereich.
            return $"Lass mindestens {cm} cm Abstand zur Pflanze im Nachbarbereich.";  // ↳ Benennt die erforderliche Korrektur direkt beim Setzen.
        return null;  // ↳ Alle neuen Punkte können an der Teilungsgrenze stehen.
    }  // ↳ Ende der Abstandsprüfung.
    static bool InsidePlot(Site site,Vector2 point){  // ↳ Prüft neben der Fläche auch den Abstand zum Rand.
        if(site.Form is not {} shape){  // ↳ Rechteckige Beete erhalten die Prüfung in ihren eigenen Achsen.
            double angle=site.Degrees*Math.PI/180;  // ↳ Setzpunkte sind relativ zur Beetmitte in Weltachsen gespeichert.
            double x=point.X*Math.Cos(angle)+point.Y*Math.Sin(angle);  // ↳ Dreht die Ostkomponente zurück.
            double z=point.Y*Math.Cos(angle)-point.X*Math.Sin(angle);  // ↳ Dreht die Südkomponente zurück.
            return Math.Abs(x)<=site.Width*.5-.04+1e-6&&Math.Abs(z)<=site.Depth*.5-.04+1e-6;  // ↳ Vier Zentimeter Rand bleiben auch bei einer Drehung frei.
        }  // ↳ Freie Formen verwenden bereits Weltkoordinaten.
        var p=shape.Centre+point;  // ↳ Verschiebt den Punkt zur Außenkontur in Weltkoordinaten.
        if(!shape.Contains(p.X,p.Y))return false;  // ↳ Verwirft Ziele außerhalb der eigenen Teilfläche.
        for(int i=0,j=shape.Rim.Count-1;i<shape.Rim.Count;j=i++){  // ↳ Untersucht auch den Übergang vom letzten zum ersten Randpunkt.
            var a=shape.Rim[j];  // ↳ Ermittelt a für InsidePlot.
            var d=shape.Rim[i]-a;  // ↳ Ermittelt d für InsidePlot.
            float t=d.LengthSquared()==0?0:Math.Clamp(Vector2.Dot(p-a,d)/d.LengthSquared(),0,1);  // ↳ Ermittelt den nächsten Punkt auf dem jeweiligen Randstück.
            if(Vector2.DistanceSquared(p,a+d*t)<.001599f)return false;  // ↳ Schützt auch schräge Ränder und innere Ecken eines L.
        }  // ↳ Ende von InsidePlot
        return true;  // ↳ Liefert true
    }  // ↳ Ende von InsidePlot
    static (int X,int Z) Bucket(Vector2 p,int cm)=>((int)MathF.Floor(p.X*100/cm),(int)MathF.Floor(p.Y*100/cm));  // ↳ Fasst bei der Ladeprüfung ausschließlich benachbarte Pflanzplätze zusammen.
    public Result DistributeSeeds(int bed,string crop,int count,out PlantOffset[] points){  // ↳ Erstellt eine unverbindliche Vorschau, ohne Saatgut oder Arbeit zu reservieren.
        points=[];  // ↳ Bei einem Fehlschlag bleibt keine kleinere Ersatzbestellung übrig.
        if(By(bed) is not {Kind:"bed",Owner:0} site||F.Find(bed) is not {Crop:""} tile)  // ↳ Nur freie eigene Freilandbeete kommen infrage.
            return No("Wähle ein eigenes leeres Freilandbeet.");  // ↳ Verhindert eine Verteilung über vorhandene Pflanzen.
        if(string.IsNullOrEmpty(crop)||!Content.Crop(crop))return No("Wähle zuerst eine Saat.");  // ↳ Die Kultur bestimmt Platzbedarf und Obergrenze.
        var layout=Planting.For(Content.Goods[crop]).On(tile.SquareMetres);  // ↳ Verwendet die normale Dichte auf der tatsächlichen Fläche.
        if(count<1||count>layout.Plants)return No($"Wähle eine Anzahl von 1 bis {layout.Plants}.");  // ↳ Prüft die gewünschte Zahl vor dem Anlegen des Musters.
        var draft=new PlantOffset[count];  // ↳ Übernimmt erst nach vollständiger Prüfung alle Plätze.
        var nearby=AdjacentSeeds(site);  // ↳ Ermittelt die belegten Nachbarpunkte einmal für alle Verteilungsversuche.
        if(site.Form is {} shape){  // ↳ Die Reihen der freien Form berücksichtigen alle einzelnen Abschnitte einer Zeile.
            var roots=shape.Roots(count);  // ↳ Verteilt die gewünschte Zahl nach der Breite der bepflanzbaren Bodenabschnitte.
            for(int i=0;i<count;i++)draft[i]=PlantOffset.At(roots[i]-shape.Centre);  // ↳ Rundet vor der Randprüfung auf die gespeicherten Zentimeter.
            RepairSeedRows(site,shape,layout,draft,nearby);  // ↳ Sucht bei zu knappen Rand- und Nachbarabständen innerhalb derselben Form Ersatz.
        }else{  // ↳ Teilt ein rechteckiges Beet in möglichst gleich große Pflanzplätze.
            int rows=Math.Clamp((int)Math.Round(Math.Sqrt(count*(double)site.Depth/site.Width)),1,count);  // ↳ Berücksichtigt das Seitenverhältnis vor der Drehung.
            var rotation=Matrix3x2.CreateRotation(site.Degrees*MathF.PI/180);  // ↳ Dreht das örtliche Muster um die Beetmitte.
            int first=0;  // ↳ Start der nächsten Reihe.
            for(int row=0;row<rows;row++){  // ↳ Verteilt auch Restplätze gleichmäßig über alle Reihen.
                int end=(int)Math.Round((row+1d)*count/rows);  // ↳ Begrenzt die Reihe ohne Verlust durch Rundung.
                float z=((row+.5f)/rows-.5f)*site.Depth;  // ↳ Hält einen halben Reihenabstand zum Rand.
                for(int i=first;i<end;i++){  // ↳ Nutzt in jeder Reihe die ganze Breite.
                    float x=((i-first+.5f)/(end-first)-.5f)*site.Width;  // ↳ Setzt die Wurzel mittig in ihren Abschnitt.
                    draft[i]=PlantOffset.At(Vector2.Transform(new Vector2(x,z),rotation));  // ↳ Speichert die gedrehte Position in Weltachsen.
                }  // ↳ Ende der Reihe
                first=end;  // ↳ Setzt hinter dem letzten Platz fort.
            }  // ↳ Ende des rechteckigen Musters
        }  // ↳ Ende der Formauswahl
        string problem=ValidSeedPoints(site,draft,layout);  // ↳ Für Vorschau und tatsächlichen Auftrag gelten dieselben Regeln.
        if(problem!="")return No($"Keine sichere Verteilung für {count} gefunden. {problem}");  // ↳ Nennt den Konflikt und behält die gewünschte Zahl bei.
        if(nearby!=null&&draft.Any(p=>nearby.Conflict(site,p,Clearance(layout))>0))  // ↳ Die begrenzte Ersatzsuche kann ohne geeignete freie Plätze enden.
            return No($"Für {count} Punkte fehlt der Abstand zum Nachbarbereich. Wähle weniger Punkte oder setze sie einzeln.");  // ↳ Verkürzt die gewünschte Anzahl niemals stillschweigend.
        points=draft;  // ↳ Übergibt nur ein vollständiges Muster.
        return Yes(count==1?"Ein Setzpunkt im Beet.":$"{count} Setzpunkte im Beet verteilt.");  // ↳ Erst die spätere Bestätigung löst die Aussaat aus.
    }  // ↳ Ende von DistributeSeeds
    static void RepairSeedRows(Site site,BedOutline shape,Planting layout,PlantOffset[] draft,SeedNeighbours? nearby){  // ↳ Behält gültige Punkte und ersetzt nur problematische Randlagen.
        int cm=Clearance(layout);  // ↳ Nutzt dieselbe Nachbarschaft wie die manuelle Platzierung.
        Dictionary<(int,int),Vector2> occupied=[];  // ↳ Unterteilt die Fläche so, dass pro Gruppe höchstens eine Wurzel Platz hat.
        int step=Math.Max(1,cm/2);  // ↳ Ein halber Mindestabstand begrenzt die Diagonale jeder Gruppe.
        bool Accept(PlantOffset spot){  // ↳ Prüft jeden Kandidaten gegen die bereits übernommenen Punkte.
            if(nearby?.Conflict(site,spot,cm)>0)return false;  // ↳ Sucht für zu enge Randpunkte einen freien Ersatz in derselben Teilfläche.
            var p=spot.Metres;  // ↳ Rechnet erst nach der Rundung in Meter um.
            var (x,z)=Bucket(p,step);  // ↳ Findet die unmittelbare Umgebung.
            for(int j=z-3;j<=z+3;j++)for(int k=x-3;k<=x+3;k++)  // ↳ Drei Gruppen reichen auch bei ungeradem Mindestabstand.
                if(occupied.TryGetValue((k,j),out var q)&&Vector2.DistanceSquared(p,q)*10000+.001f<cm*cm)return false;  // ↳ Verhindert zu enge Nachbarschaft.
            if(!InsidePlot(site,p))return false;  // ↳ Beachtet außer den Außenrändern auch Einbuchtungen.
            occupied.Add((x,z),p);  // ↳ Reserviert den Platz nur im lokalen Entwurf.
            return true;  // ↳ Die Pflanze kann hier stehen.
        }  // ↳ Ende der lokalen Prüfung
        Queue<int> gaps=new();  // ↳ Merkt nur die noch unbesetzten Nummern.
        for(int i=0;i<draft.Length;i++)if(!Accept(draft[i]))gaps.Enqueue(i);  // ↳ Erhält alle brauchbaren Reihenplätze.
        int budget=Math.Max(draft.Length,2_000_000/shape.Rim.Count);  // ↳ Begrenzt die Zusatzarbeit bei stark gegliederten Umrissen.
        for(int factor=4;gaps.Count>0&&factor<=16;factor*=4){  // ↳ Versucht höchstens zwei dichtere Muster.
            int size=Math.Min(budget,draft.Length*factor+factor*2);  // ↳ Erzeugt auch bei einem einzelnen Punkt mehrere Alternativen.
            var candidates=shape.Roots(size);  // ↳ Bleibt innerhalb der Abschnitte derselben Beetform.
            for(int pass=0;pass<factor&&gaps.Count>0;pass++)  // ↳ Verteilt Ersatzstellen zuerst über das ganze Beet.
                for(int i=(pass+factor/2)%factor;i<size&&gaps.Count>0;i+=factor){  // ↳ Füllt Lücken aus unterschiedlichen Abschnitten.
                    var next=PlantOffset.At(candidates[i]-shape.Centre);  // ↳ Prüft die tatsächlich speicherbare Lage.
                    if(Accept(next))draft[gaps.Dequeue()]=next;  // ↳ Verändert keinen bereits bestätigten Punkt.
                }  // ↳ Ende der Ersatzsuche
            if(size==budget)break;  // ↳ Ein erneuter Versuch mit derselben Zahl ergäbe dieselben Plätze.
        }  // ↳ Nicht geschlossene Lücken führen bei der abschließenden Prüfung zur Ablehnung.
    }  // ↳ Ende von RepairSeedRows
    public static string SeedNumber(int index,string section="")=>section+(index+1);  // ↳ Zählt immer innerhalb der jeweiligen Kultur, bei Einzelsaat ohne Kennbuchstaben.
    public static string ValidSeedPoints(Site site,IReadOnlyList<PlantOffset> points,Planting layout,string section=""){  // ↳ Der Bereich dient ausschließlich der Beschriftung von Hinweisen.
        if(site is not {Kind:"bed",Owner:0})return "Wähle ein eigenes Freilandbeet für die Setzpunkte.";  // ↳ Schließt fremde und überdachte Flächen aus.
        if(points.Count==0)return "Setze mindestens einen Punkt ins Beet.";  // ↳ Eine leere Auswahl darf keine Reihensaat auslösen.
        if(points.Count>layout.Plants)return $"Auf dieses Beet passen höchstens {layout.Plants} Setzpunkte.";  // ↳ Begrenzt die Zahl auf die normale Belegung.
        Dictionary<int,PlantOffset> positions=new(points.Count);  // ↳ Nummeriert die Wurzeln in der gewählten Reihenfolge.
        for(int i=0;i<points.Count;i++)positions.Add(i,points[i]);  // ↳ Jeder Punkt wird beim Laden unter derselben Nummer erwartet.
        return PositionProblem(site,layout,positions,positions.Count,0,section);  // ↳ Verwendet die angezeigte Bereichskennung bei Rand- und Abstandsfehlern.
    }  // ↳ Ende von ValidSeedPoints
    internal static bool ValidPositions(State state,Tile tile,Dictionary<int,PlantOffset>? moves){  // ↳ Unterscheidet vollständige Punktsaat von einzelnen versetzten Reihenpflanzen.
        if(moves==null)return tile.SpotCount==0;  // ↳ Punktsaat braucht immer die komplette Lage.
        if(state.Sites.Find(p=>p.Id==tile.Id) is not {Kind:"bed",Owner:0} site||!Planting.Valid(tile.Density)||!Content.Crop(tile.Crop))return false;  // ↳ Nur eigene Freilandkulturen haben versetzbare Wurzeln.
        var layout=Planting.For(Content.Goods[tile.Crop],tile.Density).On(tile.SquareMetres);  // ↳ Bestimmt die Kapazität unabhängig von der gespeicherten Anzahl.
        if(tile.SpotCount!=0&&(tile.Density!=0||tile.SpotCount!=moves.Count))return false;  // ↳ Alle frei gesetzten Punkte müssen erhalten bleiben.
        int count=tile.SpotCount==0?layout.Plants:tile.SpotCount;  // ↳ Nur Reihensaat kann weitere unveränderte Pflanzen haben.
        if(moves.Count==0||moves.Count>layout.Plants||moves.Keys.Any(k=>(uint)k>=count))return false;  // ↳ Gleiche Anzahl und eindeutige Indizes erzwingen eine lückenlose Punktfolge.
        return PositionProblem(site,layout,moves,count,state.Seed)=="";  // ↳ Wendet dieselben Abstände wie bei der Aussaat an.
    }  // ↳ Ende von ValidPositions
    static string PositionProblem(Site site,Planting layout,Dictionary<int,PlantOffset> moves,int count,uint seed,string section=""){  // ↳ Prüft freie Punkte und gespeicherte Pflanzen mit derselben Geometrie.
        int cm=Clearance(layout);  // ↳ Setzt cm auf Clearance(layout);
        Dictionary<(int,int),List<(int,Vector2)>> cells=[];  // ↳ Ermöglicht eine lokale Abstandsprüfung auch bei großen Flächen.
        foreach(var (id,offset) in moves){  // ↳ Ordnet jede verschobene Wurzel ihrer räumlichen Gruppe zu.
            var p=offset.Metres;  // ↳ Ermittelt p für die Abstandsprüfung.
            if(!InsidePlot(site,p))return $"Punkt {SeedNumber(id,section)} muss im Beet liegen, mindestens 4 cm vom Rand entfernt.";  // ↳ Bezeichnet den betroffenen Punkt wie auf dem Beet.
            var key=Bucket(p,cm);  // ↳ Ermittelt key für die Abstandsprüfung.
            if(!cells.TryGetValue(key,out var list))cells[key]=list=[];  // ↳ Prüft die Bedingung (!cells.TryGetValue(key,out var…
            list.Add((id,p));  // ↳ Ruft list.Add auf.
        }  // ↳ Ende der räumlichen Zuordnung
        for(int i=0;i<count;i++){  // ↳ Berücksichtigt alle und nur die tatsächlich vorhandenen Pflanzen.
            var p=Relative(site,layout,i,seed,moves);  // ↳ Nutzt bei alten Reihen auch die unveränderten Standorte.
            var (x,z)=Bucket(p,cm);  // ↳ Ermittelt (x,z) für die Abstandsprüfung.
            for(int j=z-1;j<=z+1;j++)for(int k=x-1;k<=x+1;k++){  // ↳ Untersucht die eigene Gruppe und ihre acht unmittelbaren Nachbarn.
                if(!cells.TryGetValue((k,j),out var neighbours))continue;  // ↳ Überspringt Flächen ohne verschobene Pflanzen.
                foreach(var (index,q) in neighbours)if(index!=i&&Vector2.DistanceSquared(p,q)*10000+.001f<cm*cm)  // ↳ Erfasst auch deckungsgleiche Setzpunkte.
                    return $"Punkt {SeedNumber(i,section)} und {SeedNumber(index,section)} stehen zu nah. Lass mindestens {cm} cm Platz.";  // ↳ Verbindet beide örtlichen Nummern mit dem Mindestabstand der Art.
            }  // ↳ Ende der Nachbarsuche
        }  // ↳ Ende der Prüfung aller Wurzeln
        return "";  // ↳ Alle geprüften Pflanzen haben Platz.
    }  // ↳ Ende von PositionProblem
    public SpacingReview ReviewPlace(int bed,int number,PlantOffset target){  // ↳ Berechnet für die Vorschau und die Bestätigung dieselben Bedingungen.
        SpacingReview Stop(string reason)=>new(reason,-1,0,0);  // ↳ Lehnt einen nicht prüfbaren Platz ohne erfundenen Nachbarn ab.
        if(By(bed) is not {Kind:"bed",Owner:0} site||F.Find(bed) is not {Crop.Length:>0} tile)return Stop("Wähle ein eigenes bepflanztes Freilandbeet.");  // ↳ Verlangt ein bepflanztes Beet auf dem eigenen Hof.
        var pattern=Planting.For(tile);  // ↳ Übernimmt die Pflanzzahl und den Abstand des gewählten Musters.
        if((uint)number>=pattern.Plants)return Stop("Wähle eine Pflanze aus dem Bestand.");  // ↳ Schützt die Einzelpflanzen vor einem ungültigen Index.
        if(tile.Ready||Specimen(tile,number).Dead)return Stop("Nur wachsende Pflanzen lassen sich versetzen.");  // ↳ Schützt die fertige Ernte und bereits abgestorbenes Gewebe.
        if(Busy)return Stop("Lass die laufenden Arbeiten zuerst abschließen.");  // ↳ Wartet mit dem Verschieben auf den Abschluss laufender Arbeiten.
        var goal=target.Metres;  // ↳ Rechnet das Eingabeziel in Meter um.
        if(!InsidePlot(site,goal))return Stop("Bleib im Beet und halte 4 cm Abstand zum Rand.");  // ↳ Benennt die notwendige Korrektur am Rand.
        if(NeighbourSpacing(site,tile.Crop,[target],tile.Density) is {} conflict)return Stop(conflict);  // ↳ Prüft nur den neuen Zielpunkt, damit sich Altbestände schrittweise korrigieren lassen.
        int near=-1,min=Clearance(pattern);  // ↳ Beginnt ohne Nachbarn mit dem vorgesehenen Mindestabstand.
        float distance=float.MaxValue;  // ↳ Hält zunächst jede andere Pflanze für näher.
        var moves=History(tile)?.Positions;  // ↳ Bezieht vorhandene freie Positionen in die Suche ein.
        for(int i=0;i<pattern.Plants;i++){  // ↳ Vergleicht alle Pflanzplätze dieses Beets.
            if(i==number)continue;  // ↳ Lässt die gerade versetzte Pflanze selbst außen vor.
            float gap=Vector2.DistanceSquared(goal,Relative(site,pattern,i,S.Seed,moves));  // ↳ Vergleicht die Abstände zunächst im Quadrat.
            if(gap<distance){near=i;distance=gap;}  // ↳ Merkt sich Nummer und Entfernung der nächstgelegenen Pflanze.
        }  // ↳ Beendet die Suche nach der nächsten Pflanze.
        int away=near<0?0:(int)MathF.Floor(MathF.Sqrt(distance)*100+.0001f);  // ↳ Rundet den Abstand vorsichtig auf ganze Zentimeter ab.
        return new(distance*10000+.001f<min*min?$"Zu nah an Nr. {near+1}. Lass mindestens {min} cm Platz.":"",near,away,min);  // ↳ Zeigt vor dem Bestätigen denselben Grenzwert wie die Ladeprüfung.
    }  // ↳ Schließt die Prüfung des gewünschten Platzes ab.
    public Result SetPlace(int bed,int number,PlantOffset target){  // ↳ Übernimmt die bestätigte Lage für diese Aussaat.
        var check=ReviewPlace(bed,number,target);  // ↳ Prüft den aktuellen Hof erneut vor der Änderung.
        if(!check.OK)return No(check.Reason);  // ↳ Lässt das Beet bei einem Fehler vollständig unverändert.
        var t=F.Find(bed)!;  // ↳ Verwendet das geprüfte Beet.
        var positions=PlantState(t).Positions??=[];  // ↳ Legt die Liste der Anpassungen erst bei der ersten Verschiebung an.
        positions[number]=target;  // ↳ Übernimmt nur diesen Platz, ohne Saat oder Ertrag zu verändern.
        Revision++;  // ↳ Macht den geänderten Pflanzplatz für die Weltansicht sichtbar.
        return Yes($"Pflanze {number+1} versetzt. Der Platz gilt bis zum Ende dieser Kultur.");  // ↳ Liefert Yes($"Pflanze {number+1} versetzt. Der Platz…
    }  // ↳ Ende von SetPlace
}  // ↳ Ende von SetPlace
