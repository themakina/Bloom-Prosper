using Bloom;  // ↳ Bindet Bloom; ein.
using System.Numerics;  // ↳ Bindet System.Numerics; ein.
using System.Text.Json.Serialization;  // ↳ Bindet System.Text.Json.Serialization; ein.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Der Spielstand enthält nur die beiden Endpunkte, Radius, Seite und Breite.
// Dieselbe geschnittene Oberfläche bestimmt den Baugrund und die sichtbare Wegkante.
public sealed record CircularWalk(Cell Start,Cell End,int Radius,int Width,bool Reverse)  // ↳ Speichert die Strecke ohne abgeleitete Schnittflächen oder Preise.
{  // ↳ Beginn von CircularWalk
    [JsonIgnore] public int Minimum=>!Start.Inside||!End.Inside?1:Math.Max(Width/2+1,(int)Math.Ceiling(Vector2.Distance(Middle(Start),Middle(End))*.5));  // ↳ Der Bogen muss beide Endpunkte erreichen und innen Platz für die Wegbreite lassen.
    [JsonIgnore] public string Problem=>!Start.Inside||!End.Inside||Start==End?"Ziehe vom Anfang bis zum Ende des Wegs.":  // ↳ Weist unvollständige oder außerhalb der Karte begonnene Bögen vor der Geometrie ab.
        Width is <1 or >5||Radius is <1 or >72?"Breite 1 bis 5 m und Radius 1 bis 72 m wählen.":  // ↳ Begrenzt die Breite und den Radius des Wegs in Metern.
        Radius<Minimum?$"Mindestens {Minimum} m Radius. Erhöhe den Wert oder verkürze den Weg.":"";  // ↳ Nennt beim Ziehen den kleinsten möglichen Radius.
    static Vector2 Middle(Cell c)=>new(c.X+.5f,c.Z+.5f);  // ↳ Benutzt die Zellmitte für Anfang und Ende.
    public readonly record struct Corner(Vector2 At,float Height,float Cover);  // ↳ Koppelt die Lage an die Höhe und Deckung des Wegrands.

    internal sealed class Draft  // ↳ Sammelt Polygonstücke und Flächen, bis der Bogen vollständig ist.
    {  // ↳ Beginn von Middle
        public readonly Dictionary<Cell,List<IReadOnlyList<Corner>>> Tiles=[];  // ↳ Ordnet jede geschnittene Kontur genau einem Feld zu.
        public readonly List<Vector2> Spine=[];  // ↳ Hält die Stützpunkte der Mittellinie in Zugrichtung.
        public readonly Dictionary<Cell,double> Slice=[];  // ↳ Addiert die Anteile des Wegs in jedem betroffenen Feld.
        public double Length;  // ↳ Misst die Länge auf dem Kreis in Weltmetern.
        public Vector2 Centre;  // ↳ Speichert den Mittelpunkt auf der gewählten Seite der Sehne.
    }  // ↳ Ende von Middle

    public sealed class Surface  // ↳ Stellt dieselbe unveränderliche Geometrie für Preis, Bau und 3D-Ansicht bereit.
    {  // ↳ Beginn von Middle
        public IReadOnlyDictionary<Cell,IReadOnlyList<IReadOnlyList<Corner>>> Tiles {get;}  // ↳ Erlaubt der Ansicht nur Lesezugriff auf die fertigen Wegstücke.
        public IReadOnlyList<Vector2> Spine {get;}  // ↳ Gibt der Vorschau die Mittellinie ohne die Möglichkeit einer Änderung.
        public double Length {get;}  // ↳ Misst die Länge auf dem Kreis in Weltmetern.
        public Vector2 Centre {get;}  // ↳ Speichert den Mittelpunkt auf der gewählten Seite der Sehne.
        public bool Inside {get;}  // ↳ Meldet auch über den Kartenrand ragende Wegschultern.
        readonly Dictionary<Cell,decimal> shares=[],gravel=[],paved=[];  // ↳ Trennt Flächen und die Kosten der beiden Beläge.
        public decimal Area(Cell tile)=>shares.GetValueOrDefault(tile);  // ↳ Liefert den Anteil des Felds an der mathematischen Bogenfläche.
        public decimal Price(Cell tile,bool pavers)=>(pavers?paved:gravel).GetValueOrDefault(tile);  // ↳ Liefert den bereits auf Cent verteilten Betrag.
        internal Surface(Draft draft,int width){  // ↳ Schließt die Schnittdaten ab und berechnet die Anteile beider Beläge.
            Tiles=new System.Collections.ObjectModel.ReadOnlyDictionary<Cell,IReadOnlyList<IReadOnlyList<Corner>>>(  // ↳ Setzt Tiles auf new…
                draft.Tiles.ToDictionary(k=>k.Key,k=>(IReadOnlyList<IReadOnlyList<Corner>>)k.Value.AsReadOnly()));  // ↳ Ruft draft.Tiles.ToDictionary auf.
            Spine=draft.Spine.AsReadOnly();  // ↳ Setzt Spine auf draft.Spine.AsReadOnly();
            Length=draft.Length;Centre=draft.Centre;  // ↳ Setzt Length auf draft.Length;Centre=draft.Centre;
            Inside=Tiles.Count>0&&Tiles.Keys.All(c=>c.Inside);  // ↳ Setzt Inside auf Tiles.Count>0&&Tiles.Keys.All(c=>c…
            if(Tiles.Count==0)return;  // ↳ Prüft die Bedingung (Tiles.Count==0)return;
            decimal area=Decimals.From(Length)*width;  // ↳ Verwendet Bogenlänge mal Breite anstelle der Zahl berührter Felder.
            double sum=draft.Slice.Values.Sum();  // ↳ Ermittelt die Bezugsfläche aller Dreiecke zusammen.
            foreach(var (tile,weight) in draft.Slice)shares[tile]=area*Decimals.From(weight/sum);  // ↳ Verteilt die exakte Wegfläche anteilig auf die geschnittenen Teilstücke.
            Allocate(gravel,area,1);  // ↳ Ruft Allocate auf.
            Allocate(paved,area,3);  // ↳ Ruft Allocate auf.
        }  // ↳ Ende von Middle

        // Runde nur die Gesamtsumme des Kreisstreifens. Selbst ein schmaler Rand
        // erhält einen Cent. Die größten Teilflächen gleichen Centdifferenzen aus.
        void Allocate(Dictionary<Cell,decimal> ledger,decimal area,int rate){  // ↳ Bewahrt die Gesamtsumme des gewählten Belags auf den Cent genau.
            foreach(var (tile,part) in shares)ledger[tile]=Math.Max(.01m,Euro.Round(part*rate));  // ↳ Steuert die Schleife mit var (tile,part) in…
            decimal error=Euro.Round(area*rate)-ledger.Values.Sum();  // ↳ Ergänzt Allocate um decimal…
            foreach(var tile in shares.OrderByDescending(p=>p.Value).Select(p=>p.Key)){  // ↳ Steuert die Schleife mit var tile in…
                if(error==0)break;  // ↳ Prüft die Bedingung (error==0)break;
                decimal shift=Math.Max(.01m-ledger[tile],error);  // ↳ Begrenzt den Ausgleich auf den verfügbaren Betrag des Teilstücks.
                ledger[tile]+=shift;error-=shift;  // ↳ Aktualisiert ledger[tile] über += mit shift;error-=shift;
            }  // ↳ Ende von Allocate
        }  // ↳ Ende von Allocate
    }  // ↳ Ende von Allocate

    // Beim Laden besitzen die einzelnen Wegstücke wertgleiche Parameter.
    // Halte genau die letzte Auswertung pro Thread, ohne veränderliche Spielstände zu speichern.
    [ThreadStatic] static CircularWalk? current;  // ↳ Hält die zuletzt verwendeten Bogenparameter je ausführendem Thread.
    [ThreadStatic] static Surface? evaluated;  // ↳ Verwendet zu diesen Parametern ausschließlich fertige Schnittdaten.
    public Surface Layout(){  // ↳ Berechnet einen geladenen Bogen bei gleichen Parametern nur einmal.
        if(current==this&&evaluated!=null)return evaluated;  // ↳ Prüft die Bedingung (current==this&&evaluated!=null)return…
        var shape=new Draft();  // ↳ Ermittelt shape für Layout.
        if(Problem=="")Trace(shape);  // ↳ Prüft die Bedingung (Problem=="")Trace(shape);
        evaluated=new(shape,Width);current=this;  // ↳ Setzt evaluated auf new(shape,Width);current=this;
        return evaluated;  // ↳ Liefert evaluated
    }  // ↳ Ende von Layout

    void Trace(Draft shape){  // ↳ Tastet den Bogen mit höchstens 25 cm Abstand am Außenrand ab.
        var start=Middle(Start);var end=Middle(End);  // ↳ Ermittelt start für Trace.
        Vector2 chord=end-start;  // ↳ Ergänzt Trace um Vector2 chord=end-start;
        double half=chord.Length()*.5;  // ↳ Setzt half auf chord.Length()*.5;
        int direction=Reverse?-1:1;  // ↳ Setzt direction auf Reverse?-1:1;
        double offset=Math.Sqrt(Math.Max(0,Radius*Radius-chord.LengthSquared()*.25));  // ↳ Bestimmt aus Sehne und Radius den Abstand zum Kreismittelpunkt.
        var normal=Vector2.Normalize(new Vector2(-chord.Y,chord.X));  // ↳ Ermittelt normal für Trace.
        var centre=shape.Centre=(start+end)*.5f+normal*(float)(direction*offset);  // ↳ Ermittelt centre für Trace.
        double sweep=2*Math.Asin(Math.Min(1,half/Radius));  // ↳ Berechnet den überstrichenen Winkel im Bogenmaß.
        shape.Length=Radius*sweep;  // ↳ Setzt shape.Length auf Radius*sweep;
        double initial=Math.Atan2(start.Y-centre.Y,start.X-centre.X);  // ↳ Setzt initial auf Math.Atan2(start.Y-centre.Y,start.…
        int pieces=Math.Max(4,(int)Math.Ceiling((Radius+Width*.5)*sweep*4));  // ↳ Setzt pieces auf Math.Max(4,(int)Math.Ceiling((Radi…
        float halfWidth=Width*.5f;  // ↳ Setzt halfWidth auf Width*.5f;
        Corner[]? before=null;  // ↳ Ergänzt Trace um Corner[]? before=null;
        for(int i=0;i<=pieces;i++){  // ↳ Steuert die Schleife mit int i=0;i<=pieces;i++)
            double angle=initial+direction*sweep*i/pieces;  // ↳ Setzt angle auf initial+direction*sweep*i/pieces;
            Vector2 across=new((float)Math.Cos(angle),(float)Math.Sin(angle));  // ↳ Ergänzt Trace um Vector2…
            var p=i==0?start:i==pieces?end:centre+across*Radius;  // ↳ Ermittelt p für Trace.
            shape.Spine.Add(p);  // ↳ Ruft shape.Spine.Add auf.
            Corner V(float span,float h,float cover)=>new(p+across*span,h,cover);  // ↳ Ergänzt V um Corner V(float span,float h,float…
            Corner[] section=[V(.022f-halfWidth,-.005f,0),V(.15f-halfWidth,.075f,1),  // ↳ Bildet über den Querschnitt beide Wegschultern und die Lauffläche ab.
                V(halfWidth-.15f,.075f,1),V(halfWidth-.022f,-.005f,0)];  // ↳ Ruft V auf.
            if(before!=null)for(int j=0;j<3;j++)  // ↳ Prüft die Bedingung (before!=null)for(int j=0;j<3;j++)
                Cut(shape,[before[j],before[j+1],section[j+1],section[j]]);  // ↳ Ruft Cut auf.
            before=section;  // ↳ Setzt before auf section;
        }  // ↳ Ende von V
    }  // ↳ Ende von V

    // Schneide jedes schmale Wegstück an Feldgrenzen. Teilabriss entfernt nur
    // das ausgewählte Stück. Nachbarfelder haben an der Naht die gleiche Höhe.
    static void Cut(Draft surface,Corner[] strip){  // ↳ Zerlegt einen Wegstreifen an den Grenzen der berührten Felder.
        var lo=strip.Select(p=>p.At).Aggregate(Vector2.Min);  // ↳ Ermittelt lo für Cut.
        var hi=strip.Select(p=>p.At).Aggregate(Vector2.Max);  // ↳ Ermittelt hi für Cut.
        for(int z=(int)Math.Floor(lo.Y);z<hi.Y;z++)  // ↳ Steuert die Schleife mit int z=(int)Math.Floor(lo.Y);z<hi.Y;z++)
            for(int x=(int)Math.Floor(lo.X);x<hi.X;x++){  // ↳ Steuert die Schleife mit int x=(int)Math.Floor(lo.X);x<hi.X;x++)
                var poly=Clip(Clip(Clip(Clip(strip,true,x,true),true,x+1,false),false,z,true),false,z+1,false);  // ↳ Ermittelt poly für Cut.
                if(poly.Length<3)continue;  // ↳ Prüft die Bedingung (poly.Length<3)continue;
                double area=0;  // ↳ Setzt area auf 0;
                for(int i=2;i<poly.Length;i++){  // ↳ Steuert die Schleife mit int i=2;i<poly.Length;i++)
                    var a=poly[i-1].At-poly[0].At;var b=poly[i].At-poly[0].At;  // ↳ Ermittelt a für Cut.
                    area+=Math.Abs(a.X*b.Y-b.X*a.Y);  // ↳ Aktualisiert area über += mit Math.Abs(a.X*b.Y-b.X*a.Y);
                }  // ↳ Ende von Cut
                if(area<.000002)continue;  // ↳ Vermeidet leere Dreiecke an punktuellen Berührungen.
                Cell key=new(x,z);  // ↳ Ergänzt Cut um Cell key=new(x,z);
                if(!surface.Tiles.TryGetValue(key,out var list))surface.Tiles[key]=list=[];  // ↳ Prüft die Bedingung (!surface.Tiles.TryGetValue(key,out var…
                surface.Slice[key]=surface.Slice.GetValueOrDefault(key)+area*.5;  // ↳ Setzt surface.Slice[key] auf surface.Slice.GetValueOrDefault(ke…
                list.Add(Array.AsReadOnly(poly));  // ↳ Ruft list.Add auf.
            }  // ↳ Ende von Cut
    }  // ↳ Ende von Cut
    static Corner[] Clip(Corner[] polygon,bool across,int boundary,bool greater){  // ↳ Schneidet eine Kontur an einer Feldkante und erhält das Höhenprofil.
        if(polygon.Length==0)return [];  // ↳ Prüft die Bedingung (polygon.Length==0)return [];
        float Delta(Corner c)=>((across?c.At.X:c.At.Y)-boundary)*(greater?1:-1);  // ↳ Deklariert float Delta
        var prev=polygon[^1];float a=Delta(prev);  // ↳ Ermittelt prev für Delta.
        List<Corner> result=[];  // ↳ Ergänzt Delta um List<Corner> result=[];
        foreach(var next in polygon){  // ↳ Steuert die Schleife mit var next in polygon)
            float b=Delta(next);  // ↳ Setzt b auf Delta(next);
            if((a>=0)!=(b>=0)){  // ↳ Prüft die Bedingung ((a>=0)!=(b>=0))
                float t=a/(a-b);  // ↳ Setzt t auf a/(a-b);
                var p=Vector2.Lerp(prev.At,next.At,t);  // ↳ Ermittelt p für Delta.
                if(across)p.X=boundary;else p.Y=boundary;  // ↳ Prüft die Bedingung (across)p.X=boundary;else p.Y=boundary;
                result.Add(new(p,prev.Height+t*(next.Height-prev.Height),prev.Cover+t*(next.Cover-prev.Cover)));  // ↳ Ruft result.Add auf.
            }  // ↳ Ende von Delta
            if(b>=0)result.Add(next);  // ↳ Prüft die Bedingung (b>=0)result.Add(next);
            prev=next;a=b;  // ↳ Setzt prev auf next;a=b;
        }  // ↳ Ende von Delta
        return result.ToArray();  // ↳ Liefert result.ToArray()
    }  // ↳ Ende von Delta
}  // ↳ Ende von Delta

public sealed partial record Site  // ↳ Ergänzt Delta um public sealed partial record Site
{  // ↳ Beginn von Delta
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CircularWalk? Arc {get;init;}  // ↳ Ergänzt Delta um [JsonIgnore(Condition=JsonIgnoreCond…
    internal bool ValidArc=>Arc==null||Kind=="path"&&Owner==0&&Arc.Problem==""&&Arc.Layout().Inside&&Arc.Layout().Tiles.ContainsKey(At);  // ↳ Akzeptiert nur eigene Wegstücke am tatsächlichen Ort des Bogens.
}  // ↳ Ende von Delta
