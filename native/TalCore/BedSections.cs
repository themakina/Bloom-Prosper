using System.Numerics;  // ↳ Importiert System.Numerics
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record BedSlice(int Parent,int Left,int Top,int Right,int Bottom)  // ↳ Bindet den Ausschnitt über Parent an das gemeinsame Beet.
{  // ↳ Beginn von BedSlice
    [JsonIgnore] public bool Valid=>Parent>0&&Left>=-Cell.Half&&Top>=-Cell.Half&&Right<=Cell.Half&&Bottom<=Cell.Half&&Left<Right&&Top<Bottom;  // ↳ Valid liefert Parent>0&&Left>=-Cell.Half&&Top>=-Cell…
    internal bool Includes(Cell metre)=>metre.X>=Left&&metre.X<Right&&metre.Z>=Top&&metre.Z<Bottom;  // ↳ Weist jede Pixelspalte und jede Pixelzeile am Schnitt genau einer Seite zu.
    internal double InkArea(Cell[] points){  // ↳ Misst die geteilte Fläche am Zentimeteroriginal, nicht am gerundeten Darstellungsrand.
        decimal area=0;  // ↳ Summiert signierte Trapeze in Quadratzentimetern.
        for(int i=0;i<points.Length;i++){  // ↳ Betrachtet jede Kante mit ihrer ursprünglichen Orientierung.
            var a=points[i];var b=points[(i+1)%points.Length];  // ↳ Schließt auch die letzte Kante ein.
            int low=Math.Max(Top*100,Math.Min(a.Z,b.Z)),high=Math.Min(Bottom*100,Math.Max(a.Z,b.Z));  // ↳ Beschränkt die Höhe auf den Abschnitt der Teilfläche.
            if(low>=high)continue;  // ↳ Waagerechte und außerhalb liegende Kanten leisten keinen Flächenbeitrag.
            decimal X(int z)=>a.X+(decimal)(b.X-a.X)*(z-a.Z)/(b.Z-a.Z);  // ↳ Behält auch Bruchteile eines Zentimeters an einer schrägen Schnittkante.
            decimal from=X(low),to=X(high);  // ↳ Ein gerader Rand verläuft zwischen den beiden Schnittpunkten.
            decimal WidthFrom(int boundary){  // ↳ Bestimmt die mittlere nichtnegative Breite rechts einer Schnittlinie.
                decimal x=from-boundary*100,y=to-boundary*100;  // ↳ Bezieht die beiden Breiten auf dieselbe Schnittlinie.
                if(x<=0&&y<=0)return 0;  // ↳ Der Rand liegt vollständig links.
                if(x>=0&&y>=0)return (x+y)/2;  // ↳ Die mittlere Breite eines ganzen Trapezes ist der Mittelwert seiner Basen.
                decimal peak=Math.Max(x,y);  // ↳ Bei einem Schnitt bleibt nur ein Dreieck.
                return peak*peak/(2*Math.Abs(y-x));  // ↳ Berücksichtigt den tatsächlich rechts liegenden Höhenanteil.
            }  // ↳ Ende der Breitenbestimmung.
            area+=(WidthFrom(Left)-WidthFrom(Right))*(high-low)*Math.Sign(b.Z-a.Z);  // ↳ Nur der Streifen zwischen beiden Schnittlinien zählt.
        }  // ↳ Ende der Flächensumme.
        return (double)(Math.Abs(area)/10000);  // ↳ Liefert die Abschnittsfläche in Quadratmetern.
    }  // ↳ Ende der genauen Flächenmessung.

    internal Vector2[] Clip(Vector2[] rim){  // ↳ Schneidet den gebogenen oder eckigen Rand auf die Grenzen der Teilfläche zu.
        // Sutherland-Hodgman. Keep edges on the cut, omit repeated corner points.
        void Side(bool horizontal,float limit,bool greater){  // ↳ Definiert die lokale Funktion Side
            if(rim.Length==0)return;  // ↳ Beendet den Aufruf, falls rim.Length==0
            var result=new List<Vector2>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<Vector2>
            float Coord(Vector2 p)=>horizontal?p.Y:p.X;  // ↳ Definiert die lokale Funktion Coord
            bool Inside(Vector2 p)=>greater?Coord(p)>=limit:Coord(p)<=limit;  // ↳ Definiert die lokale Funktion Inside
            void Add(Vector2 p){  // ↳ Definiert die lokale Funktion Add
                if(result.Count==0||Vector2.DistanceSquared(result[^1],p)>1e-10f)result.Add(p);  // ↳ Ergänzt p in result, falls result.Count==0||Vector2.DistanceSquared…
            }  // ↳ Ende von Add
            var prev=rim[^1];  // ↳ Initialisiert prev mit rim[^1]
            foreach(var next in rim){  // ↳ Verarbeitet jedes next aus rim
                if(Inside(prev)!=Inside(next)){  // ↳ Ermittelt den Schnittpunkt nur beim Wechsel zwischen Innen- und Außenseite.
                    var hit=Vector2.Lerp(prev,next,(limit-Coord(prev))/(Coord(next)-Coord(prev)));  // ↳ Initialisiert hit mit Vector2.Lerp(prev,next,(limit-Coord(prev)…
                    Add(horizontal?new(hit.X,limit):new(limit,hit.Y));  // ↳ Ruft Add auf
                }  // ↳ Ende von Bedingung Inside(prev)!=Inside(next)
                if(Inside(next))Add(next);  // ↳ Ruft Add mit next auf, falls Inside(next)
                prev=next;  // ↳ Setzt prev auf next
            }  // ↳ Ende von Schleife über rim
            if(result.Count>1&&Vector2.DistanceSquared(result[0],result[^1])<1e-10f)result.RemoveAt(result.Count-1);  // ↳ Ruft result.RemoveAt mit result.Count-1 auf, falls result.Count>1&&Vector2.DistanceSquared…
            rim=result.ToArray();  // ↳ Setzt rim auf ein Array aus result
        }  // ↳ Ende von Side
        Side(false,Left,true);Side(false,Right,false);Side(true,Top,true);Side(true,Bottom,false);  // ↳ Ruft Side auf
        return rim;  // ↳ Liefert rim
    }  // ↳ Ende von Clip
}  // ↳ Ende von BedSlice

public sealed partial class BedOutline  // ↳ Definiert die Klasse BedOutline
{  // ↳ Beginn von BedOutline
    static double Surface(Vector2[] rim){  // ↳ Definiert Surface mit Rückgabetyp double
        double twice=0;  // ↳ Initialisiert twice mit 0
        for(int i=0;i<rim.Length;i++){  // ↳ Wiederholt den Schritt, solange i<rim.Length
            var a=rim[i];var b=rim[(i+1)%rim.Length];  // ↳ Initialisiert a mit rim[i]
            twice+=(double)a.X*b.Y-(double)a.Y*b.X;  // ↳ Ergänzt twice um (double)a.X*b.Y-(double)a.Y*b…
        }  // ↳ Ende von Zählschleife
        return Math.Abs(twice)*.5;  // ↳ Liefert Math.Abs(twice)*.5
    }  // ↳ Ende von Surface
    bool CoversSegment(Vector2 a,Vector2 b){  // ↳ Definiert CoversSegment mit Rückgabetyp bool
        var mid=(a+b)*.5f;  // ↳ Initialisiert mid mit (a+b)*.5f
        if(DistanceToRim(mid.X,mid.Y)<.0001f)return true;  // ↳ Liefert true, falls DistanceToRim(mid.X,mid.Y)<.0001f
        if(!Contains(mid.X,mid.Y))return false;  // ↳ Liefert false, falls !Contains(mid.X,mid.Y)
        // A new internal edge is horizontal or vertical. A crossing with
        // the original rim would join two islands with a zero-width bridge.
        bool x=a.X==b.X;  // ↳ Initialisiert x mit a.X==b.X
        float Along(Vector2 p)=>x?p.Y:p.X;  // ↳ Definiert die lokale Funktion Along
        float Perp(Vector2 p)=>x?p.X:p.Y;  // ↳ Definiert die lokale Funktion Perp
        float lo=Math.Min(Along(a),Along(b)),hi=Math.Max(Along(a),Along(b));  // ↳ Legt lo, hi vom Typ float an
        for(int i=0;i<Rim.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Rim.Count
            var u=Rim[i];var v=Rim[(i+1)%Rim.Count];  // ↳ Initialisiert u mit Rim[i]
            if(Perp(u)==Perp(v))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Perp(u)==Perp(v)
            float t=(Perp(a)-Perp(u))/(Perp(v)-Perp(u));  // ↳ Initialisiert t mit (Perp(a)-Perp(u))/(Perp(v)-Perp(u))
            if(t<0||t>1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t<0||t>1
            float cut=Along(Vector2.Lerp(u,v,t));  // ↳ Initialisiert cut mit Along(Vector2.Lerp(u,v,t))
            if(cut>lo+.0001f&&cut<hi-.0001f)return false;  // ↳ Liefert false, falls cut>lo+.0001f&&cut<hi-.0001f
        }  // ↳ Ende von Zählschleife
        return true;  // ↳ Liefert true
    }  // ↳ Ende von CoversSegment
    public bool OutsideEdge(int index){  // ↳ Definiert OutsideEdge mit Rückgabetyp bool
        if(Outer==null)return true;  // ↳ Liefert true, falls Outer==null
        var mid=(Rim[index]+Rim[(index+1)%Rim.Count])*.5f;  // ↳ Initialisiert mid mit (Rim[index]+Rim[(index+1)%Rim.Count])*.5f
        return Outer.DistanceToRim(mid.X,mid.Y)<.0001f;  // ↳ Liefert Outer.DistanceToRim(mid.X,mid.Y)<.0001f
    }  // ↳ Ende von OutsideEdge
    public BedOutline[] Divide(int parent,bool horizontal,int offset){  // ↳ Teilt die belegten Meterzellen entlang einer horizontalen oder vertikalen Linie.
        int left=Cells.Min(c=>c.X),top=Cells.Min(c=>c.Z);  // ↳ Legt left, top vom Typ int an
        var all=Slice??new(parent,left,top,Cells.Max(c=>c.X)+1,Cells.Max(c=>c.Z)+1);  // ↳ Initialisiert all mit Slice oder ersatzweise new(parent,left,top…
        int x=left+offset,z=top+offset;  // ↳ Legt x, z vom Typ int an
        var one=horizontal?all with{Bottom=z}:all with{Right=x};  // ↳ Initialisiert one mit je nach horizontal entweder all with{Bottom… oder all with{Right=x}
        var two=horizontal?all with{Top=z}:all with{Left=x};  // ↳ Initialisiert two mit je nach horizontal entweder all with{Top=z} oder all with{Left=x}
        if(!one.Valid||!two.Valid||offset<=0||offset>=(horizontal?Depth:Width))return [];  // ↳ Liefert [], falls !one.Valid||!two.Valid||offset<…
        var a=new BedOutline(Style,points,Turn,one);  // ↳ Initialisiert a mit ein neues Objekt vom Typ BedOutline
        var b=new BedOutline(Style,points,Turn,two);  // ↳ Initialisiert b mit ein neues Objekt vom Typ BedOutline
        if(a.Problem!=""||b.Problem!=""||Math.Abs(a.Area+b.Area-Area)>.0001||  // ↳ Verwirft ungültige Teile und prüft, ob die Gesamtfläche erhalten bleibt.
            !Cells.ToHashSet().SetEquals(a.Cells.Concat(b.Cells))||a.Cells.Count+b.Cells.Count!=Cells.Count)return [];  // ↳ Verlangt dieselben Zellen und schließt Doppelbelegung entlang der Trennlinie aus.
        return [a,b];  // ↳ Liefert [a,b]
    }  // ↳ Ende von Divide
}  // ↳ Ende von BedOutline

public sealed partial record Site  // ↳ Definiert den Datensatz Site
{  // ↳ Beginn von Site
    [JsonIgnore] public int BedNumber=>Form?.Slice?.Parent??Id;  // ↳ Gemeinsamer Schlüssel aller Teilflächen. Ungeteilte Beete verwenden die eigene ID.
    public BedOutline Field()=>Form??new(PlotStyle.Rectangle,[At,At.Offset(1,1)]);  // ↳ Ergänzt bei alten Standardbeeten den quadratischen Grundriss.
}  // ↳ Ende von Site

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal static bool ValidSections(State s){  // ↳ Prüft beim Laden Umriss, Höhe und Flächensumme jeder Gruppe.
        foreach(var pieces in s.Sites.Where(b=>b.Form?.Slice!=null).GroupBy(b=>b.BedNumber)){  // ↳ Verarbeitet jedes pieces aus s.Sites.Where(b=>b.Form?.Slice!=null)…
            var parent=pieces.FirstOrDefault(b=>b.Id==pieces.Key);  // ↳ Initialisiert parent mit den ersten Treffer oder den Standardwert aus pieces
            if(parent?.Form?.Outer is not {} outer||pieces.Count()<2)return false;  // ↳ Liefert false, falls parent?.Form?.Outer is not {}…
            if(pieces.Any(b=>b.Raised!=parent.Raised||b.Form!.Style!=outer.Style||b.Form.Turn!=outer.Turn||  // ↳ Liefert false, falls pieces.Any(b=>b.Raised!=parent.Raised||b…
                !b.Form.Points.SequenceEqual(outer.Points)))return false;  // ↳ Ergänzt die Argumente von pieces.Any
            if(!outer.Cells.ToHashSet().SetEquals(pieces.SelectMany(b=>b.Cells()))||  // ↳ Liefert false, falls !outer.Cells.ToHashSet().SetEquals…
                Math.Abs(pieces.Sum(b=>b.Area)-outer.Area)>.001)return false;  // ↳ Verknüpft die Teilausdrücke mit >
        }  // ↳ Ende von Schleife über s.Sites.Where(b=>b.Form?…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidSections

    bool SectionBusy(int id)=>F.Find(id) is not {Crop:""}||InTrial(id)||  // ↳ SectionBusy liefert F.Find(id) is not {Crop:""}||InTrial(id)||…
        S.Staff?.Crew.Any(w=>w.Body.Jobs.Any(j=>j.Id==id))==true;  // ↳ Verknüpft die Teilausdrücke mit ==
    public Result SplitBed(int id,bool horizontal,int offset){  // ↳ Teilt einen freien Abschnitt, ohne Nachbarkulturen oder Einfassung zu verändern.
        if(By(id) is not {Kind:"bed",Owner:0} site||Busy||SectionBusy(id))return No("Erst die Arbeit abschließen und den gewählten Bereich leeren.");  // ↳ Ruft No auf, falls By(id) is not {Kind:"bed",Owner:0}…
        var parts=site.Field().Divide(site.BedNumber,horizontal,offset);  // ↳ Initialisiert parts mit site.Field().Divide(site.BedNumber…
        if(parts.Length!=2||S.Sites.Count>=Cell.Count)return No("Wähle zwei zusammenhängende Bereiche mit je mindestens 0,5 m².");  // ↳ Ruft No auf, falls parts.Length!=2||S.Sites.Count>=Cell…
        if(!Map.Connected(Home.Door,parts.Select(p=>p.Anchor)))return No("Beide Bereiche müssen erreichbar sein.");  // ↳ Vermeidet Teilflächen, die vom Hof aus nicht mehr erreichbar sind.
        var first=site with{At=parts[0].Anchor,Form=parts[0]};  // ↳ Initialisiert first mit eine Kopie von site mit angepassten Werten
        if(F.Next>=999_999_999)return No("Keine weitere Beetkennung verfügbar.");  // ↳ Die nächste freie Nummer muss nach der Teilung im Speicherbereich bleiben.
        var second=site with{Id=F.Next,At=parts[1].Anchor,Form=parts[1]};  // ↳ Verwendet dieselbe vorläufige Kennung wie die beiden geplanten Saataufträge.
        if(!first.ValidBays||!second.ValidBays)return No("Die Teilbereiche passen nicht zur Lage des Beets.");  // ↳ Unzulässige Formen dürfen keine Kennung oder Bodenwerte verändern.
        F.Next++;  // ↳ Nur die zweite Fläche erhält jetzt eine neue Kennung.
        var t=F.Find(id)!;  // ↳ Initialisiert t mit F.Find(id)!
        var other=t.At(new(second.At.X,second.At.Z));  // ↳ Initialisiert other mit t.At(new(second.At.X,second.At.Z))
        other.Id=second.Id;other.SquareMetres=second.Area;  // ↳ Setzt other.Id auf second.Id
        var d=t.Soil;  // ↳ Initialisiert d mit t.Soil
        other.Soil=new(){N=d.N,P=d.P,K=d.K,Deficit=d.Deficit};  // ↳ Kopiert die Nährstoffwerte in einen unabhängigen Boden für den zweiten Teil.
        other.Soil.Layers=d.Layers;other.Soil.BufferPh=d.BufferPh;  // ↳ Beide Teilflächen übernehmen dieselben relativen Ausgangswerte ohne Literverdopplung.
        other.Soil.SetMoisture(d.ExactMoisture);  // ↳ Ruft other.Soil.SetMoisture mit d.ExactMoisture auf
        t.Pos=new(first.At.X,first.At.Z);t.SquareMetres=first.Area;  // ↳ Setzt t.Pos auf eine neue Instanz mit (first.At.X,first.At.Z)
        if(S.Water.Quality is {} q&&q.Root.TryGetValue(id,out var salt)){  // ↳ Führt den Zweig aus, wenn S.Water.Quality is {} q&&q.Root…
            var share=decimal.Round(salt*Decimals.From((second.Area/site.Area)),12);  // ↳ Teilt die vorhandene Salzmenge nach Fläche auf, ohne sie zu verdoppeln.
            if(share>0)q.Root[second.Id]=share;  // ↳ Setzt q.Root[second.Id] auf share, falls share>0
            if(share<salt)q.Root[id]=salt-share;else q.Root.Remove(id);  // ↳ Setzt q.Root[id] auf salt-share, falls share<salt
        }  // ↳ Ende von Bedingung S.Water.Quality is {} q&&q.Root…
        S.Sites[S.Sites.IndexOf(site)]=first;S.Sites.Add(second);F.Tiles.Add(other);  // ↳ Setzt S.Sites[S.Sites.IndexOf(site)] auf first
        foreach(var zone in S.Zones.Where(z=>z.Beds.Contains(id)))zone.Beds.Add(second.Id);  // ↳ Verarbeitet jedes zone aus S.Zones.Where(z=>z.Beds.Contains(id))
        climate=null;Rebuild();  // ↳ Setzt climate auf null
        return Yes($"Ein Beet · {first.Area:0.##} und {second.Area:0.##} m². Wähle für jeden Bereich eigenes Saatgut.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SplitBed

    public Result JoinBed(int id){  // ↳ Vereint die freien Teilflächen unter der ursprünglichen Beetnummer.
        if(By(id) is not {Kind:"bed",Owner:0,Form.Outer:{} outer} part)return No("Dieses Beet ist nicht unterteilt.");  // ↳ Meldet die Ablehnung „Dieses Beet ist nicht unterteilt.“, falls By(id) is not {Kind:"bed",Owner:0,Form…
        var group=S.Sites.Where(b=>b.BedNumber==part.BedNumber).ToArray();  // ↳ Initialisiert group mit ein Array aus S.Sites.Where(b=>b.BedNumber==part…
        if(Busy||group.Any(b=>SectionBusy(b.Id)))return No("Erst alle Bereiche leeren und Arbeiten abschließen.");  // ↳ Meldet die Ablehnung „Erst alle Bereiche leeren und Arbeiten abschließen.“, falls Busy||group.Any(b=>SectionBusy(b.Id))
        KeepEstablished();  // ↳ Weniger Teilflächen stufen einen laufenden Hof nicht zurück (BP-136.09).
        var main=By(part.BedNumber)!;  // ↳ Initialisiert main mit By(part.BedNumber)!
        var t=F.Find(main.Id)!;  // ↳ Initialisiert t mit F.Find(main.Id)!
        decimal Mean(Func<Tile,decimal> read)=>group.Sum(b=>read(F.Find(b.Id)!)*Decimals.From(b.Area))/Decimals.From(outer.Area);  // ↳ Gewichtet jeden Messwert mit der Teilfläche, damit kleine Bereiche das Ergebnis nicht verzerren.
        var soil=new Dirt{N=(int)Math.Round(Mean(x=>x.Soil.N)),P=(int)Math.Round(Mean(x=>x.Soil.P)),K=(int)Math.Round(Mean(x=>x.Soil.K))};  // ↳ Initialisiert soil mit ein neues Objekt vom Typ Dirt
        soil.SetMoisture(Math.Round(Mean(x=>x.Soil.ExactMoisture),1));  // ↳ Ruft soil.SetMoisture auf
        if(group.Any(b=>F.Find(b.Id)!.Soil.Layers!=null)){  // ↳ Beim Vereinigen die Füllstände flächengewichtet übernehmen und keine gemeinsame Vorgeschichte vortäuschen.
            int total=(int)(soil.ExactMoisture*10),top=Math.Clamp((int)Math.Round(Mean(x=>LayersOf(x).Upper)),Math.Max(0,total-600),Math.Min(400,total));  // ↳ Am Rand den Rundungsrest der geeigneten Schicht geben.
            soil.Layers=new(0,top,total-top,0,0,0,0,0,0,0);  // ↳ Die gemeinsame Bilanz beginnt heute.
        }  // ↳ Ende der Wasserübernahme.
        if(group.Any(b=>F.Find(b.Id)!.Soil.BufferPh!=null))soil.BufferPh=Math.Round(Mean(x=>x.Soil.BufferPh??7m),5);  // ↳ Das Pufferungsmodell bezieht unbewertete Teilflächen neutral ein.
        var site=main with{At=outer.Style==PlotStyle.Rectangle?outer.Points[0]:outer.Anchor,Form=outer.Style==PlotStyle.Rectangle?null:outer};  // ↳ Initialisiert site mit eine Kopie von main mit angepassten Werten
        S.Sites[S.Sites.IndexOf(main)]=site;  // ↳ Setzt S.Sites[S.Sites.IndexOf(main)] auf site
        t.SquareMetres=outer.Area;t.Soil=soil;t.Pos=new(site.At.X,site.At.Z);  // ↳ Setzt t.SquareMetres auf outer.Area
        t.CruciferDay=group.Max(b=>F.Find(b.Id)!.CruciferDay);  // ↳ Die Kohlpause bleibt im Boden: Der späteste Räumungstag eines Teils gilt für das ganze Beet (BP-040.04, 040.06).
        foreach(var b in group.Where(b=>b.Id!=main.Id)){  // ↳ Verarbeitet jedes b aus group.Where(b=>b.Id!=main.Id)
            if(S.Water.Quality is {} q&&q.Root.Remove(b.Id,out var salt))q.Root[main.Id]=q.Root.GetValueOrDefault(main.Id)+salt;  // ↳ Überträgt vorhandenes Salz auf das wieder vereinte Beet.
            foreach(var zone in S.Zones.Where(z=>z.Beds.Remove(b.Id))){  // ↳ Verarbeitet jedes zone aus S.Zones.Where(z=>z.Beds.Remove(b.Id))
                if(!zone.Beds.Contains(main.Id)){zone.Beds.Add(main.Id);zone.Beds.Sort();}  // ↳ Führt den Zweig aus, wenn !zone.Beds.Contains(main.Id)
            }  // ↳ Ende von Schleife über S.Zones.Where(z=>z.Beds…
            ClearMarks(m=>m.Site==b.Id);  // ↳ Beim Vereinen behält ausschließlich die weitergeführte Beetkennung ihren Namen.
            RemoveNature(b.Id);F.Tiles.RemoveAll(x=>x.Id==b.Id);S.Sites.Remove(b);  // ↳ Entfernt nur die abgelösten Teilflächen und ihre Standortdaten.
        }  // ↳ Ende von Schleife über group.Where(b=>b.Id!=main.Id…
        climate=null;Rebuild();  // ↳ Setzt climate auf null
        return Yes("Die Bereiche bilden wieder eine gemeinsame Anbaufläche."+(Game.PauseLeft(t) is >0 and var left?$" Kohlpause noch {Game.PauseDays(left)}.":""));  // ↳ Meldet den Erfolg, bei laufender Kohlpause mit ihren Resttagen.
    }  // ↳ Ende von JoinBed
}  // ↳ Ende von Valley
