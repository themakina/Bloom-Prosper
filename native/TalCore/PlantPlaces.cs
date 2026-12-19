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
    static int Clearance(Planting pattern)=>Math.Clamp(Math.Min(pattern.PitchCm,pattern.RowCm)/3,5,20);  // ↳ Verlangt ein Drittel des kleineren Regelabstands, mindestens fünf und höchstens zwanzig Zentimeter.
    static bool InsidePlot(Site site,Vector2 point){  // ↳ Prüft neben der Fläche auch den Abstand zum Rand.
        if(site.Form is not {} shape)return Math.Abs(point.X)<=.96f&&Math.Abs(point.Y)<=.96f;  // ↳ Hält vier Zentimeter Abstand zu den Brettern eines gewöhnlichen Beets.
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
    internal static bool ValidPositions(State state,Tile tile,Dictionary<int,PlantOffset>? moves){  // ↳ Prüft gespeicherte Verschiebungen vor dem Laden des Hofs.
        if(moves==null)return true;  // ↳ Akzeptiert ältere Spielstände und unveränderte Saatmuster.
        if(state.Sites.Find(p=>p.Id==tile.Id) is not {Kind:"bed",Owner:0} site||!Planting.Valid(tile.Density)||!Content.Crop(tile.Crop))return false;  // ↳ Beschränkt eigene Plätze auf gültige Kulturen in eigenen Freilandbeeten.
        var layout=Planting.For(Content.Goods[tile.Crop],tile.Density).On(tile.SquareMetres);  // ↳ Verwendet vor der Bindung der Beetdaten den vollständigen Hofkatalog, auch für Erbsen und Bohnen.
        if(moves.Count==0||moves.Count>layout.Plants||moves.Keys.Any(k=>(uint)k>=layout.Plants))return false;  // ↳ Begrenzt die gespeicherten Positionen auf die vorhandenen Pflanzennummern.
        int cm=Clearance(layout);  // ↳ Setzt cm auf Clearance(layout);
        Dictionary<(int,int),List<(int,Vector2)>> cells=[];  // ↳ Ermöglicht eine lokale Abstandsprüfung auch bei großen Flächen.
        foreach(var (id,offset) in moves){  // ↳ Ordnet jede verschobene Wurzel ihrer räumlichen Gruppe zu.
            var p=offset.Metres;  // ↳ Ermittelt p für ValidPositions.
            if(!InsidePlot(site,p))return false;  // ↳ Lehnt beim Laden dieselben Randverletzungen ab wie im Editor.
            var key=Bucket(p,cm);  // ↳ Ermittelt key für ValidPositions.
            if(!cells.TryGetValue(key,out var list))cells[key]=list=[];  // ↳ Prüft die Bedingung (!cells.TryGetValue(key,out var…
            list.Add((id,p));  // ↳ Ruft list.Add auf.
        }  // ↳ Ende von ValidPositions
        for(int i=0;i<layout.Plants;i++){  // ↳ Vergleicht die tatsächlichen Positionen aller Pflanzen mit den Verschiebungen.
            var p=Relative(site,layout,i,state.Seed,moves);  // ↳ Ermittelt p für ValidPositions.
            var (x,z)=Bucket(p,cm);  // ↳ Ermittelt (x,z) für ValidPositions.
            for(int j=z-1;j<=z+1;j++)for(int k=x-1;k<=x+1;k++){  // ↳ Untersucht die eigene Gruppe und ihre acht unmittelbaren Nachbarn.
                if(!cells.TryGetValue((k,j),out var neighbours))continue;  // ↳ Überspringt Flächen ohne verschobene Pflanzen.
                foreach(var (index,q) in neighbours)if(index!=i&&Vector2.DistanceSquared(p,q)*10000+.001f<cm*cm)return false;  // ↳ Prüft jeden eigenen Platz auch gegen unveränderte Nachbarn.
            }  // ↳ Ende von ValidPositions
        }  // ↳ Ende von ValidPositions
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidPositions
    public SpacingReview ReviewPlace(int bed,int number,PlantOffset target){  // ↳ Berechnet für die Vorschau und die Bestätigung dieselben Bedingungen.
        SpacingReview Stop(string reason)=>new(reason,-1,0,0);  // ↳ Lehnt einen nicht prüfbaren Platz ohne erfundenen Nachbarn ab.
        if(By(bed) is not {Kind:"bed",Owner:0} site||F.Find(bed) is not {Crop.Length:>0} tile)return Stop("Wähle ein eigenes bepflanztes Freilandbeet.");  // ↳ Verlangt ein bepflanztes Beet auf dem eigenen Hof.
        var pattern=Planting.For(tile);  // ↳ Übernimmt die Pflanzzahl und den Abstand des gewählten Musters.
        if((uint)number>=pattern.Plants)return Stop("Wähle eine Pflanze aus dem Bestand.");  // ↳ Schützt die Einzelpflanzen vor einem ungültigen Index.
        if(tile.Ready||Specimen(tile,number).Dead)return Stop("Nur wachsende Pflanzen lassen sich versetzen.");  // ↳ Schützt die fertige Ernte und bereits abgestorbenes Gewebe.
        if(Busy)return Stop("Lass die laufenden Arbeiten zuerst abschließen.");  // ↳ Wartet mit dem Verschieben auf den Abschluss laufender Arbeiten.
        var goal=target.Metres;  // ↳ Rechnet das Eingabeziel in Meter um.
        if(!InsidePlot(site,goal))return Stop("Bleib im Beet und halte 4 cm Abstand zum Rand.");  // ↳ Benennt die notwendige Korrektur am Rand.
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
