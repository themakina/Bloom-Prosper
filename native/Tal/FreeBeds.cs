using Godot;  // ↳ Importiert Godot
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    internal static float GardenHeight(float x,float z,int variant)=>  // ↳ GardenHeight liefert Topsoil(x-2*MathF.Floor((x+1)*.5f)…
        Topsoil(x-2*MathF.Floor((x+1)*.5f),z-2*MathF.Floor((z+1)*.5f),variant);  // ↳ Ruft Topsoil auf

    internal static Node3D FreeBed(BedOutline form,string key,int stage,bool weeds,int variant,int density,bool raised)=>  // ↳ Definiert die Aktion FreeBed.
        PlantedOutline(form,key,stage,weeds,variant,density,raised,null);  // ↳ Behält ohne eigene Plätze die automatische Verteilung in der Kontur.
    internal static Node3D PlantedOutline(BedOutline form,string key,int stage,bool weeds,int variant,int density,bool raised,Vector2[]? placed)  // ↳ Definiert die Aktion PlantedOutline.
    {  // ↳ Beginn von FreeBed
        var bed=new Node3D{Name="Beet"};  // ↳ Initialisiert bed mit ein neues Objekt vom Typ Node3D
        var rim=form.Rim.Select(p=>new Vector2(p.X-form.Centre.X,p.Y-form.Centre.Y)).ToArray();  // ↳ Initialisiert rim mit ein Array aus form.Rim.Select(p=>new Vector2(p.X-form…
        int[] triangles=Geometry2D.TriangulatePolygon(rim);  // ↳ Initialisiert triangles mit Geometry2D.TriangulatePolygon(rim)
        if(triangles.Length<3)throw new InvalidOperationException("Ungültige Beetkontur");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls triangles.Length<3
        var bank=EarthRim(form,raised);  // ↳ Nur gezeichnete Flachbeete gehen ohne Holzbretter ins Gras über.
        var earth=new Geometry(variant){Bank=bank};  // ↳ Verwendet dieselbe Randkurve für Wurzeln und Krume.
        bed.AddChild(new MeshInstance3D{Name="Krume",Mesh=earth.FreeGround(rim,triangles)});  // ↳ Ein durchgehendes Netz wirft den Schatten der Böschung.
        if(bank==null)Architecture.FormBoards(bed,rim,variant,raised,form);  // ↳ Erhält insbesondere den tragenden Rahmen am Hochbeet.
        if(weeds){  // ↳ Führt den Zweig aus, wenn weeds
            var wildShape=new Geometry(variant){Bank=bank,Stations=RootsAlong(form,rim,triangles,9,variant+97)};  // ↳ Initialisiert wildShape mit ein neues Objekt vom Typ Geometry
            bed.AddChild(new MeshInstance3D{Name="Beikraut",Mesh=wildShape.Thistles(),ExtraCullMargin=.11f});  // ↳ Hängt new MeshInstance3D{Name… in den Szenenbaum ein
        }  // ↳ Ende von Bedingung weeds
        if(stage>0){  // ↳ Führt den Zweig aus, wenn stage>0
            var pattern=Bloom.Planting.For(Valley.Content.Goods[key],density).On(form.Area);  // ↳ Initialisiert pattern mit Bloom.Planting.For(Valley.Content.Goods…
            var shape=new Geometry(variant){Bank=bank,Field=form,Stations=placed??form.Roots(pattern.Plants).Select(p=>  // ↳ Verwendet die angepassten Punkte oder die ursprünglichen Reihen innerhalb des Beetrands.
                new Vector2(p.X-form.Centre.X,p.Y-form.Centre.Y)).ToArray()};  // ↳ Ergänzt die Argumente von form.Roots(pattern.Plants)…
            bed.AddChild(new MeshInstance3D{Name="Kultur",Mesh=shape.Grow(key,stage,pattern.Across,pattern.Rows),ExtraCullMargin=.12f});  // ↳ Hängt new MeshInstance3D{Name="Kultur"… in den Szenenbaum ein
        }  // ↳ Ende von Bedingung stage>0
        return bed;  // ↳ Liefert bed
    }  // ↳ Ende von FreeBed

    // Sample within the triangles, including thin and concave sections.
    // Farthest-point spacing balances distance from the edge and neighbours.
    // Neither growth stage nor moisture is part of the seed.
    internal static Vector2[] RootsAlong(BedOutline form,Vector2[] rim,int[] triangles,int count,int variant)  // ↳ Verteilt Pflanzen im tatsächlichen Umriss des gewählten Beetbereichs.
    {  // ↳ Beginn von RootsAlong
        var random=new Random(4711+variant*239);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        var candidates=new List<(Vector2 point,float clearance)>();  // ↳ Initialisiert candidates mit ein neues Objekt vom Typ List<(Vector2 point,float clearance)>
        for(int i=0;i<triangles.Length;i+=3){  // ↳ Wiederholt den Schritt, solange i<triangles.Length
            var a=rim[triangles[i]];var b=rim[triangles[i+1]];var c=rim[triangles[i+2]];  // ↳ Initialisiert a mit rim[triangles[i]]
            double area=Math.Abs((b-a).Cross(c-a))*.5;  // ↳ Initialisiert area mit Math.Abs((b-a).Cross(c-a))*.5
            int samples=1+(int)Math.Ceiling(area/form.Area*count*26);  // ↳ Initialisiert samples mit 1+(int)Math.Ceiling(area/form…
            for(int j=0;j<samples;j++){  // ↳ Wiederholt den Schritt, solange j<samples
                float u=random.NextSingle(),v=random.NextSingle();  // ↳ Legt u, v vom Typ float an
                if(u+v>1){u=1-u;v=1-v;}  // ↳ Führt den Zweig aus, wenn u+v>1
                var at=a+(b-a)*u+(c-a)*v;  // ↳ Initialisiert at mit a+(b-a)*u+(c-a)*v
                float clearance=form.DistanceToRim(at.X+form.Centre.X,at.Y+form.Centre.Y);  // ↳ Initialisiert clearance mit form.DistanceToRim(at.X+form.Centre.X,at.Y…
                candidates.Add((at,clearance*1.95f));  // ↳ Ergänzt (at,clearance*1.95f) in candidates
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        var result=new Vector2[count];  // ↳ Initialisiert result mit new Vector2[count]
        for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
            var best=candidates.MaxBy(p=>p.clearance);  // ↳ Initialisiert best mit candidates.MaxBy(p=>p.clearance)
            result[i]=best.point;  // ↳ Setzt result[i] auf best.point
            for(int j=0;j<candidates.Count;j++){  // ↳ Wiederholt den Schritt, solange j<candidates.Count
                var (p,clearance)=candidates[j];  // ↳ Setzt var (p,clearance) auf candidates[j]
                candidates[j]=(p,Math.Min(clearance,p.DistanceTo(best.point)));  // ↳ Setzt candidates[j] auf (p,Math.Min(clearance,p.DistanceTo(best…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return result;  // ↳ Liefert result
    }  // ↳ Ende von RootsAlong

    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BedOutline,EarthBank> banks=new();  // ↳ Gibt den Suchindex mit der letzten Referenz auf die Form wieder frei.
    internal static EarthBank? EarthRim(BedOutline form,bool raised)=>  // ↳ Beschränkt den Erdrand auf beide gezeichneten Flachbeete.
        !raised&&form.Style is (PlotStyle.InkBed or PlotStyle.FinePaint)?banks.GetValue(form,static f=>new EarthBank(f)):null;  // ↳ Nutzt das unveränderliche Profil auch bei der Fußprobe.
    internal sealed class EarthBank  // ↳ Misst zur ursprünglichen Silhouette, nie zur späteren Trennlinie zweier Kulturen.
    {  // ↳ Speichert nur Kantenstücke in Reichweite eines Randpunkts.
        readonly Dictionary<Vector2I,List<(Vector2 a,Vector2 d,float inv)>> edges=[];  // ↳ Kleine Suchfelder vermeiden vollständige Kontursuchen je Stützpunkt.
        readonly Vector2 origin;  // ↳ Verschiebt auch geteilte Beete in das gemeinsame Höhenfeld.
        readonly int? shared;  // ↳ Beide Seiten der Trennlinie verwenden dieselbe Schollenlage.
        internal EarthBank(BedOutline form){  // ↳ Bereitet die Suche einmal pro gezeichneter Form vor.
            var full=form.Outer??form;  // ↳ Lässt die Schnittkante im Gelände unsichtbar.
            origin=new(full.Centre.X-form.Centre.X,full.Centre.Y-form.Centre.Y);  // ↳ Bestimmt die alte Beetmitte im lokalen System.
            if(form.Outer!=null)shared=Variant(0,full.Anchor);  // ↳ Verhindert einen Höhenversatz bei unterschiedlichen Ankerzellen.
            Vector2 Local(int i)=>new(full.Rim[i].X-form.Centre.X,full.Rim[i].Y-form.Centre.Y);  // ↳ Rechnet Außenpunkte in die Koordinaten der Krume um.
            for(int i=0,j=full.Rim.Count-1;i<full.Rim.Count;j=i++){  // ↳ Erfasst auch die Schlusskante.
                var start=Local(j);var run=Local(i)-start;  // ↳ Misst die äußere Strecke unabhängig von ihrer Laufrichtung.
                int count=Math.Max(1,Mathf.CeilToInt(run.Length()*4));  // ↳ Begrenzt die Suchfläche langer schräger Abschnitte.
                var d=run/count;  // ↳ Unterteilt nur den Suchindex, die Geometrie bleibt exakt.
                if(d.LengthSquared()<1e-14f)continue;  // ↳ Überspringt zusammenfallende Eckpunkte.
                float inv=1/d.LengthSquared();  // ↳ Bereitet die Projektion auf die Strecke vor.
                for(int k=0;k<count;k++){  // ↳ Hinterlegt die Strecke in allen angrenzenden Suchfeldern.
                    var a=start+d*k;var b=a+d;  // ↳ Berücksichtigt den vollständigen Teilabschnitt.
                    for(int x=Bin(Math.Min(a.X,b.X)-.151f);x<=Bin(Math.Max(a.X,b.X)+.151f);x++)  // ↳ Erfasst die Böschung und den Übergang zur gröberen Innenfläche.
                    for(int z=Bin(Math.Min(a.Y,b.Y)-.151f);z<=Bin(Math.Max(a.Y,b.Y)+.151f);z++){  // ↳ Nutzt denselben Suchabstand in beiden Richtungen.
                        if(!edges.TryGetValue(new(x,z),out var list))edges[new(x,z)]=list=[];  // ↳ Legt nur tatsächlich benutzte Felder an.
                        list.Add((a,d,inv));  // ↳ Ermöglicht Abstandsmessungen auch an konkaven Bögen.
                    }  // ↳ Ende der Feldzuordnung.
                }  // ↳ Ende der Teilabschnitte.
            }  // ↳ Ende des Konturumlaufs.
        }  // ↳ Ende des Suchaufbaus.
        static int Bin(float x)=>Mathf.FloorToInt(x*5);  // ↳ Teilt den Raum in zwanzig Zentimeter breite Suchfelder.
        internal float Height(Vector2 p,int variant,out float distance,out float level){  // ↳ Liefert dieselbe Höhe für Pflanzen, Erde und Füße.
            float square=.15f*.15f;  // ↳ Im Inneren genügt die Entfernung bis zur vollen Netzweite.
            if(edges.TryGetValue(new(Bin(p.X),Bin(p.Y)),out var list))  // ↳ Prüft nur benachbarte Randstücke.
                foreach(var (a,d,inv) in list){  // ↳ Nimmt am Knick den näheren Abschnitt.
                    var v=p-a;  // ↳ Bestimmt die Lage zum Beginn der Kante.
                    square=Math.Min(square,(v-d*Math.Clamp(v.Dot(d)*inv,0,1)).LengthSquared());  // ↳ Begrenzt den Lotfuß auf den Abschnitt.
                }  // ↳ Ende der örtlichen Suche.
            distance=MathF.Sqrt(square);  // ↳ Misst die Randbreite in Metern.
            p-=origin;  // ↳ Hält die Zeichnung beim Aufteilen beiderseits deckungsgleich.
            float width=.071f+.011f*MathF.Sin(8*p.X+5*p.Y)+.007f*MathF.Sin(17*p.Y-11*p.X);  // ↳ Lässt die Breite weich zwischen 5,3 und 8,9 cm wechseln.
            float t=distance/width;  // ↳ Passt die Schultern an den örtlichen Randverlauf an.
            level=.26f*Mathf.SmoothStep(0,.37f,t)+.34f*Mathf.SmoothStep(.31f,.70f,t)+.40f*Mathf.SmoothStep(.64f,1,t);  // ↳ Rundet drei kleine Erdabsätze ohne senkrechte Wand ab.
            return Mathf.Lerp(-.001f,GardenHeight(p.X,p.Y,shared??variant),level);  // ↳ Taucht am Fuß einen Millimeter ins Gras ein.
        }  // ↳ Ende der Höhenprobe.
    }  // ↳ Ende des Erdprofils.

    sealed partial class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        public EarthBank? Bank;  // ↳ Bleibt bei Hochbeeten und herkömmlichen Beeten leer.
        ArrayMesh BankMesh(EarthBank bank,Vector2[] rim,int[] triangles){  // ↳ Verfeinert nur den Rand und lässt die Krume zusammenhängend.
            var cache=new Dictionary<Vector2,int>();  // ↳ Verbindet benachbarte Dreiecke an ihren gemeinsamen Punkten.
            int scale=1;  // ↳ Beginnt an jedem Beet mit der feinsten sichtbaren Böschung.
            const int limit=128000;  // ↳ Begrenzt auch stark gefaltete Ränder mit vielen langen Dreiecken.
            var step=new List<float>();  // ↳ Legt die Auflösung je Punkt unabhängig vom Nachbardreieck fest.
            int Sample(Vector2 p){  // ↳ Bewertet jeden Stützpunkt genau einmal.
                if(cache.TryGetValue(p,out int id))return id;  // ↳ Verwendet dieselbe Normale an beiden Seiten der Kante.
                float h=bank.Height(p,variant,out float distance,out float level);  // ↳ Bestimmt Randhöhe und Erdton aus dem gemeinsamen Verlauf.
                var tone=new Color("e6c6ab").Lerp(new Color("fffaf1"),level);  // ↳ Gibt dem äußeren Saum einen wärmeren Erdton.
                id=Add(new(p.X,h,p.Y),V.Up,Tint(tone,.76f+h*2.05f+.035f*MathF.Sin(15*level)));  // ↳ Beginnt aufwärts, damit die Dreiecke eindeutig gewickelt sind.
                step.Add(scale*.018f+.56f*Math.Max(0,distance-.066f));  // ↳ Auch bei gröberem Netz wächst die Schrittweite langsamer als der Randabstand.
                cache.Add(p,id);return id;  // ↳ Verknüpft Höhe und Netzdichte.
            }  // ↳ Ende der Stützpunktprobe.
            Vector2 Point(int i)=>new(positions[i].X,positions[i].Z);  // ↳ Betrachtet die Kantenlängen in der Beetebene.
            float Split(int i,int j){  // ↳ Entscheidet auf beiden Seiten einer Kante identisch gegen Risse.
                float length=Point(i).DistanceSquaredTo(Point(j)),limit=Math.Min(step[i],step[j]);  // ↳ Verwendet den feineren Endpunkt.
                return length>limit*limit?length:0;  // ↳ Null belässt die Kante ungeteilt.
            }  // ↳ Ende der Kantenprüfung.
            int Mid(int a,int b)=>Sample((Point(a)+Point(b))*.5f);  // ↳ Nutzt exakt den gleichen Mittelpunkt in beiden Richtungen.
            void Fill(int a,int b,int c,int depth=0){  // ↳ Unterteilt lange Kanten bis zur örtlich geforderten Auflösung.
                if(positions.Count>limit||near.Count>3*limit)return;  // ↳ Den gesamten Entwurf anschließend gleichmäßig gröber aufbauen, ohne Lücken zu zeichnen.
                if(a==b||b==c||c==a)return;  // ↳ Bei gleicher Position ist die Teilfläche leer.
                if(depth>=32){Face(a,b,c);return;}  // ↳ Beendet auch bei Rundungsgrenzen die Teilung und behält die Restfläche.
                float x=Split(a,b),y=Split(b,c),z=Split(c,a);  // ↳ Entscheidet allein anhand gemeinsamer Endpunkte.
                if(x+y+z==0){Face(a,b,c);return;}  // ↳ Übernimmt die fertige Teilfläche mit korrekter Schattenseite.
                if(x>0&&y>0&&z>0){  // ↳ Viertelt bei großen Innenflächen alle drei Kanten zugleich.
                    int ab=Mid(a,b),bc=Mid(b,c),ca=Mid(c,a);  // ↳ Teilt jede gemeinsame Strecke nur einmal.
                    Fill(a,ab,ca,depth+1);Fill(ab,b,bc,depth+1);Fill(ca,bc,c,depth+1);Fill(ab,bc,ca,depth+1);  // ↳ Schließt auch das mittlere Dreieck.
                    return;  // ↳ Verhindert eine doppelte Überdeckung.
                }  // ↳ Ende der gleichmäßigen Verfeinerung.
                if(y>x&&y>=z)(a,b,c)=(b,c,a);  // ↳ Bringt die längste noch zu teilende Kante nach vorn.
                else if(z>x&&z>y)(a,b,c)=(c,a,b);  // ↳ Beachtet auch die schließende Strecke.
                int m=Mid(a,b);  // ↳ Teilt bei unterschiedlichen Dichten nur die benötigte Kante.
                Fill(a,m,c,depth+1);Fill(m,b,c,depth+1);  // ↳ Behält schmale Spitzen und Buchten innerhalb der Kontur.
            }  // ↳ Ende der örtlichen Verfeinerung.
            for(;;scale*=2){  // ↳ Nur die Darstellungsauflösung ändert sich, alle Originalpunkte bleiben erhalten.
                for(int i=0;i<triangles.Length;i+=3)Fill(Sample(rim[triangles[i]]),Sample(rim[triangles[i+1]]),Sample(rim[triangles[i+2]]));  // ↳ Der Rand ist auf allen Stufen identisch.
                if(positions.Count<=limit&&near.Count<=3*limit)break;  // ↳ Kleine und normale Formen sind beim ersten Durchgang fertig.
                cache.Clear();step.Clear();positions.Clear();normals.Clear();colors.Clear();near.Clear();distant.Clear();  // ↳ Niemals ein teilweise erzeugtes Netz übernehmen.
            }  // ↳ Ende der größenabhängigen Verfeinerung.
            for(int i=0;i<normals.Count;i++)normals[i]=V.Zero;  // ↳ Ersetzt die Wickelhilfe durch tatsächliche Flächennormalen.
            for(int i=0;i<near.Count;i+=3){  // ↳ Gewichtet die Neigung nach Fläche für weiche Lichtübergänge.
                int a=near[i],b=near[i+1],c=near[i+2];  // ↳ Folgt der Reihenfolge des sichtbaren Netzes.
                var n=(positions[c]-positions[a]).Cross(positions[b]-positions[a]);  // ↳ Richtet die Normale aus der Krume heraus.
                normals[a]+=n;normals[b]+=n;normals[c]+=n;  // ↳ Verbindet das Licht an benachbarten Dreiecken.
            }  // ↳ Ende der Flächenauswertung.
            for(int i=0;i<normals.Count;i++)normals[i]=normals[i].Y>0?normals[i].Normalized():V.Up;  // ↳ Sichert auch entartete Spitzen ab.
            return Bake(Soil(false));  // ↳ Erhält die vorhandene Feuchtefärbung der Krume.
        }  // ↳ Ende der Erdböschung.
        public Vector2[]? Stations;  // ↳ Legt Stations vom Typ Vector2[]? an
        public BedOutline? Field;  // ↳ Legt Field vom Typ BedOutline? an
        // Two pairs of byte coordinates identify the area's condition and
        // the block of 42 individual plants. Both reference occupied cells.
        byte[] FieldBuffer(BedOutline field){  // ↳ Definiert FieldBuffer mit Rückgabetyp byte[]
            var bytes=new byte[positions.Count*4];  // ↳ Initialisiert bytes mit new byte[positions.Count*4]
            for(int i=0;i<roots.Count;i++){  // ↳ Wiederholt den Schritt, solange i<roots.Count
                var cell=field.Cells[i/PlantSignals.Block];  // ↳ Initialisiert cell mit field.Cells[i/PlantSignals.Block]
                int end=i+1<roots.Count?roots[i+1].first:positions.Count;  // ↳ Initialisiert end mit je nach i+1<roots.Count entweder roots[i+1].first oder positions.Count
                for(int j=roots[i].first;j<end;j++){  // ↳ Wiederholt den Schritt, solange j<end
                    bytes[4*j]=(byte)(field.Anchor.X+36);bytes[4*j+1]=(byte)(field.Anchor.Z+36);  // ↳ Setzt bytes[4*j] auf (byte)(field.Anchor.X+36)
                    bytes[4*j+2]=(byte)(cell.X+36);bytes[4*j+3]=(byte)(cell.Z+36);  // ↳ Setzt bytes[4*j+2] auf (byte)(cell.X+36)
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            return bytes;  // ↳ Liefert bytes
        }  // ↳ Ende von FieldBuffer
        public ArrayMesh FreeGround(Vector2[] rim,int[] triangles){  // ↳ Definiert FreeGround mit Rückgabetyp ArrayMesh
            if(Bank!=null)return BankMesh(Bank,rim,triangles);  // ↳ Verändert nur gezeichnete Beete ohne Hochbeetrahmen.
            var points=new Dictionary<Vector2,int>();  // ↳ Initialisiert points mit ein neues Objekt vom Typ Dictionary<Vector2,int>
            int Sample(Vector2 p){  // ↳ Definiert die lokale Funktion Sample
                if(points.TryGetValue(p,out int index))return index;  // ↳ Liefert index, falls points.TryGetValue(p,out int index)
                float x=p.X,z=p.Y,h=GardenHeight(x,z,variant);  // ↳ Legt x, z, h vom Typ float an
                float H(float a,float b)=>GardenHeight(a,b,variant);  // ↳ Definiert die lokale Funktion H
                var n=new V(H(x-.03f,z)-H(x+.03f,z),.065f,H(x,z-.03f)-H(x,z+.03f)).Normalized();  // ↳ Initialisiert n mit new V(H(x-.03f,z)-H(x+.03f,z),.065f,H(x,z-…
                index=Add(new(x,h,z),n,Tint(new("fffaf1"),.76f+h*2.05f));  // ↳ Setzt index auf Add(new(x,h,z),n,Tint(new("fffaf1"),.76f…
                points.Add(p,index);  // ↳ Ergänzt p in points
                return index;  // ↳ Liefert index
            }  // ↳ Ende von Sample
            // The same midpoint depth along shared edges avoids cracks.
            int depth=Math.Clamp((int)Math.Ceiling(Math.Log2(12*Math.Max(1,rim.Max(p=>p.Length())))),3,6);  // ↳ Initialisiert depth mit den begrenzten Wert aus ((int)Math.Ceiling(Math.Log2(12*Math.Max(1…
            while(depth>1&&triangles.Length/3*(1<<(2*depth))>64000)depth--;  // ↳ Wiederholt den Block, solange depth>1&&triangles.Length/3*(1<<(2*depth)…
            void Fill(Vector2 a,Vector2 b,Vector2 c,int n){  // ↳ Definiert die lokale Funktion Fill
                if(n==1)Face(Sample(a),Sample(b),Sample(c),false,true);  // ↳ Ruft Face auf, falls n==1
                if(n==0){Face(Sample(a),Sample(b),Sample(c),true,false);return;}  // ↳ Führt den Zweig aus, wenn n==0
                var ab=(a+b)*.5f;var bc=(b+c)*.5f;var ca=(c+a)*.5f;  // ↳ Initialisiert ab mit (a+b)*.5f
                Fill(a,ab,ca,n-1);Fill(ab,b,bc,n-1);Fill(ca,bc,c,n-1);Fill(ab,bc,ca,n-1);  // ↳ Ruft Fill auf
            }  // ↳ Ende von Fill
            for(int i=0;i<triangles.Length;i+=3)  // ↳ Wiederholt den Schritt, solange i<triangles.Length
                Fill(rim[triangles[i]],rim[triangles[i+1]],rim[triangles[i+2]],depth);  // ↳ Ruft Fill auf
            return Bake(Soil(false));  // ↳ Liefert Bake(Soil(false))
        }  // ↳ Ende von FreeGround
    }  // ↳ Ende von Geometry
}  // ↳ Ende von Crops

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    internal static void FormBoards(Node3D bed,Vector2[] rim,int variant,bool raised,BedOutline form){  // ↳ Führt die Bretter entlang der Außenkontur und lässt innere Trennlinien frei.
        var b=new Builder(317+variant*269);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        if(!Enumerable.Range(0,rim.Length).Any(form.OutsideEdge))return;  // ↳ Beendet den Aufruf, falls !Enumerable.Range(0,rim.Length).Any(form…
        b.FollowRim(rim,raised?FieldLift:0,form);  // ↳ Ruft b.FollowRim auf
        bed.AddChild(new MeshInstance3D{Mesh=b.Finish(),Name="Beetrand"});  // ↳ Hängt new MeshInstance3D{Mesh=b.Finish… in den Szenenbaum ein
    }  // ↳ Ende von FormBoards
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void FollowRim(Vector2[] rim,float lift,BedOutline form){  // ↳ Definiert die Aktion FollowRim
            float thickness=form.Style==PlotStyle.FinePaint?.5f:1f;  // ↳ Bei zehn Zentimetern Spurbreite lassen 2,8 cm starke Bretter die Erde zwischen beiden Rändern sichtbar.
            float halfPost=.044f*thickness;  // ↳ Die Pfosten passen zur Brettstärke. Ältere Beetformen behalten sämtliche Maße.
            float sincePost=2;  // ↳ Initialisiert sincePost mit 2
            for(int i=0;i<rim.Length;i++){  // ↳ Wiederholt den Schritt, solange i<rim.Length
                if(!form.OutsideEdge(i))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !form.OutsideEdge(i)
                var a=rim[i];var b=rim[(i+1)%rim.Length];  // ↳ Initialisiert a mit rim[i]
                var start=new Vector3(a.X,0,a.Y);  // ↳ Initialisiert start mit ein neues Objekt vom Typ Vector3
                var run=new Vector3(b.X-a.X,0,b.Y-a.Y);  // ↳ Initialisiert run mit ein neues Objekt vom Typ Vector3
                var normal=run.Normalized().Cross(Y);  // ↳ Initialisiert normal mit run.Normalized().Cross(Y)
                int boards=Math.Max(1,(int)Math.Ceiling(run.Length()/1.6f));  // ↳ Initialisiert boards mit den größeren Wert aus (1,(int)Math.Ceiling(run.Length()/1.6f))
                var step=run/boards;  // ↳ Initialisiert step mit run/boards
                for(int j=0;j<boards;j++){  // ↳ Wiederholt den Schritt, solange j<boards
                    var joint=start+step*j;  // ↳ Initialisiert joint mit start+step*j
                    var plank=Vary(new("9f7652"),.13f);  // ↳ Initialisiert plank mit Vary(new("9f7652"),.13f)
                    void Course(float y,float height,float width,float shade)=>  // ↳ Definiert die lokale Funktion Course
                        Prism(joint+step*.5f+Y*y,step*.5f+step.Normalized()*.006f,Y*(height*.5f),normal*(width*.5f*thickness),Tone(plank,shade),Coat.Timber);  // ↳ Ändert nur die Stärke quer zur Kontur, auch bei Hochbeeten.
                    Course(.041f,.154f,.056f,1);  // ↳ Ruft Course auf
                    Course(.118f,.009f,.048f,1.21f);  // ↳ Ruft Course auf
                    if(lift>0){  // ↳ Führt den Zweig aus, wenn lift>0
                        Course(-.097f,.13f,.054f,.86f);  // ↳ Ruft Course auf
                        Course(-.227f,.13f,.054f,.7f);  // ↳ Ruft Course auf
                        Course(-.162f,.009f,.058f,.47f);  // ↳ Ruft Course auf
                    }  // ↳ Ende von Bedingung lift>0
                    if(sincePost>.88f||step.Length()>.75f){  // ↳ Führt den Zweig aus, wenn sincePost>.88f||step.Length()>.75f
                        Prism(joint+Y*((.13f-lift)*.5f),normal*halfPost,Y*((.19f+lift)*.5f),step.Normalized()*halfPost,Tone(plank,.81f),Coat.Timber);  // ↳ Verankert den quadratischen Pfosten weiter auf dem Randpunkt.
                        sincePost=0;  // ↳ Setzt sincePost auf 0
                    }  // ↳ Ende von Bedingung sincePost>.88f||step.Length()>…
                    sincePost+=step.Length();  // ↳ Ergänzt sincePost um step.Length()
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von FollowRim
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

public partial class WorldView  // ↳ Prüft den eingebauten Boden direkt am gezeichneten Beet.
{  // ↳ Benötigt keine zusätzliche Testgeometrie.
    internal bool EarthRimChecks(int id){  // ↳ Kontrolliert den tatsächlichen Erdrand des Prüfmotivs.
        if(!topsoils.TryGetValue(id,out var soil)||soil.node.GetParent().HasNode("Beetrand"))return false;  // ↳ Verwirft fehlende Erde oder einen verbliebenen Holzrahmen.
        if(soil.node.CastShadow==GeometryInstance3D.ShadowCastingSetting.Off||soil.node.Mesh is not ArrayMesh mesh)return false;  // ↳ Erwartet ein schattenwerfendes Dreiecksnetz.
        var data=mesh.SurfaceGetArrays(0);  // ↳ Liest das sichtbare Netz ohne Ersatzmodell.
        var points=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Erfasst die tatsächlich eingebauten Höhen.
        var slopes=data[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Prüft auch die Lichtneigung des Hangs.
        return points.Any(p=>p.Y<=0)&&points.Any(p=>p.Y is >.005f and <.025f)&&points.Any(p=>p.Y is >.026f and <.045f)&&  // ↳ Fordert den Übergang vom Gras durch zwei flache Zwischenstufen.
            points.Any(p=>p.Y>.048f)&&slopes.Any(n=>n.Y is >0 and <.85f);  // ↳ Erwartet eine höher liegende Krume und sichtbare Neigung.
    }  // ↳ Ende der eingebauten Erdprobe.
}  // ↳ Ende der Weltprüfung.
