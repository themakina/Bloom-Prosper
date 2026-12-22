using Bloom;  // ↳ Bindet Bloom; ein.
using System.Numerics;  // ↳ Bindet System.Numerics; ein.
using System.Text.Json.Serialization;  // ↳ Bindet System.Text.Json.Serialization; ein.

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Der Spielstand enthält die beiden Endpunkte, Breite, Radius und Seite oder den Kontrollpunkt.
// Dieselbe geschnittene Oberfläche bestimmt den Baugrund und die sichtbare Wegkante.
public readonly record struct PathEnds(FinePoint Start,FinePoint End);  // ↳ Speichert die beiden Abstände zu den Zellecken in ganzen Zentimetern.

public readonly record struct PathBend(Cell Cell,FinePoint Point);  // ↳ Verankert den Kontrollpunkt der freien Kurve zentimetergenau in seiner Zelle.

public sealed partial record CircularWalk(Cell Start,Cell End,int Radius,int Width,bool Reverse)  // ↳ Dieselbe Kurve versorgt Vorschau, Preis, Wegbelag und Spielstand.
{  // ↳ Beginn von CircularWalk
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PathEnds? Ends {get;init;}  // ↳ Ältere Wege beginnen und enden weiter genau in der Feldmitte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PathBend? Bend {get;init;}  // ↳ Schreibt nur bei frei geschwungenen Wegen einen Kontrollpunkt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public FreeTrace? Ink {get;init;}  // ↳ Bewahrt nur bei freien Linien die präzise Spur auf.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Cell? FenceDelta {get;init;}  // ↳ Nur versetzte Zaunlinien speichern den gesamten Versatz in Zentimetern.
    bool Straight=>Ink==null&&Bend==null&&Radius==0&&Ends!=null&&!Reverse;  // ↳ Zwei präzise Punkte ohne Krümmung beschreiben eine freie Gerade.
    bool ValidEnds=>Start.Inside&&End.Inside&&(Ends==null||Ends.Value.Start.InCell&&Ends.Value.End.InCell);  // ↳ Verwirft unzulässige Koordinaten vor dem Rechnen.
    double Chord(){  // ↳ Berechnet den Abstand ohne Rundungsfehler an der Grenze zum Halbkreis.
        double x=(End.X-Start.X)*100+(Ends?.End.X??50)-(Ends?.Start.X??50);  // ↳ Horizontale Strecke in Zentimetern.
        double z=(End.Z-Start.Z)*100+(Ends?.End.Z??50)-(Ends?.Start.Z??50);  // ↳ Tiefe der Sehne in Zentimetern.
        return Math.Sqrt(x*x+z*z)/100;  // ↳ Wandelt erst das Ergebnis in Meter um.
    }  // ↳ Ende der Abstandsberechnung.
    [JsonIgnore] public int Minimum=>!ValidEnds?1:Math.Max(Width/2+1,(int)Math.Ceiling(Chord()*.5));  // ↳ Der Durchmesser muss die tatsächlichen Endpunkte verbinden können.
    [JsonIgnore] public string Problem=>FenceDelta!=null?"Verschiebe den bestehenden Zaun im Inspektor.":  // ↳ Sperrt den Versatz für Neubau, Wege und Bauvorlagen.
        !ValidEnds||Ink==null&&Chord()==0?"Ziehe vom Anfang bis zum Ende des Wegs.":  // ↳ Auch zwei verschiedene Punkte derselben Zelle dürfen einen Weg bilden.
        Width is <1 or >5?"Wähle eine Breite von 1 bis 5 m.":  // ↳ Prüft die Breite unabhängig vom gewählten Verlauf.
        Ink!=null?(Bend!=null||Radius!=0||Reverse||Ends==null?"Wähle nur eine Linienart mit zwei genauen Enden.":InkProblem()):  // ↳ Hält freie Spuren von der Einzelkurve getrennt.
        Bend is {} control?BendProblem(control):Straight?"":  // ↳ Verhindert den Rückfall einer ungültigen Kurve auf Gerade oder Kreisbogen.
        Radius is <1 or >72?"Radius von 1 bis 72 m wählen.":  // ↳ Begrenzung für Kreiswege.
        Radius<Minimum?$"Mindestens {Minimum} m Radius. Erhöhe den Wert oder verkürze den Weg.":"";  // ↳ Nennt beim Ziehen den kleinsten möglichen Radius.
    static Vector2 Position(Cell c,FinePoint? p)=>new(c.X+(p?.X??50)/100f,c.Z+(p?.Z??50)/100f);  // ↳ Die Position liegt auch westlich der Nullachse in ihrer Ankerzelle.

    string BendProblem(PathBend control){  // ↳ Klärt die Eingaben, bevor eine Kurve vermessen oder geschnitten wird.
        if(Ends==null||Radius!=0||Reverse)return "Wähle zwei genaue Wegenden und einen Kontrollpunkt ohne Kreisradius.";  // ↳ Trennt die gespeicherten Bauarten.
        if(!control.Cell.Inside||!control.Point.InCell)return "Setze den Kontrollpunkt innerhalb der Karte.";  // ↳ Prüft die Zellgrenzen vor jeder Umrechnung.
        return Legs(control,Ends.Value).Problem(Width);  // ↳ Prüft die tatsächliche Form in Zentimetern.
    }  // ↳ Ende der Eingabeprüfung.

    Quadratic Legs(PathBend control,PathEnds ends)=>new(  // ↳ Bestimmt die beiden Schenkel der Bézier-Kurve in ganzen Zentimetern.
        (control.Cell.X-Start.X)*100+control.Point.X-ends.Start.X,  // ↳ Abstand zum Kontrollpunkt in Ost-West-Richtung.
        (control.Cell.Z-Start.Z)*100+control.Point.Z-ends.Start.Z,  // ↳ Abstand zum Kontrollpunkt in Nord-Süd-Richtung.
        (End.X-control.Cell.X)*100+ends.End.X-control.Point.X,  // ↳ Abstand zum Endpunkt in Ost-West-Richtung.
        (End.Z-control.Cell.Z)*100+ends.End.Z-control.Point.Z);  // ↳ Abstand zum Endpunkt in Nord-Süd-Richtung.

    readonly record struct Quadratic(double Ux,double Uz,double Vx,double Vz)  // ↳ Hält die Maße unabhängig von der Anzahl sichtbarer Wegstücke.
    {  // ↳ Beginn der Kurvenrechnung.
        double Cross=>Math.Abs(Ux*Vz-Uz*Vx);  // ↳ Bestimmt die Krümmung unabhängig von der Bogenseite.
        double U2=>Ux*Ux+Uz*Uz;  // ↳ Quadrat des ersten Schenkels.
        double V2=>Vx*Vx+Vz*Vz;  // ↳ Quadrat des zweiten Schenkels.
        double Dot=>Ux*Vx+Uz*Vz;  // ↳ Misst, wie stark die beiden Wegtangenten voneinander abweichen.
        double Delta2=>U2+V2-2*Dot;  // ↳ Quadrat der Differenz beider Schenkel.

        public string Problem(int width){  // ↳ Verlangt einen vorwärts gerichteten Weg ohne umschlagende Innenkante.
            if(U2==0||V2==0)return "Rücke den Kontrollpunkt vom Wegende ab.";  // ↳ Ein verschwindender Schenkel hat keine Endtangente.
            if(U2+Dot<0||V2+Dot<0)return "Setze den Kontrollpunkt zwischen Anfang und Ende, damit der Weg nicht zurückläuft.";  // ↳ Beide Tangenten müssen entlang der Verbindung vorwärts zeigen.
            if(Cross==0)return "Ziehe den Kontrollpunkt seitlich von der Geraden weg.";  // ↳ Verhindert eine Kurve ohne Biegung.
            double t=Math.Clamp((U2-Dot)/Delta2,0,1);  // ↳ Die kürzeste Tangente bestimmt den kleinsten Krümmungsradius.
            double x=Ux+(Vx-Ux)*t,z=Uz+(Vz-Uz)*t;  // ↳ Halbiert die Ableitung an der engsten Stelle.
            double radius=2*Math.Pow(x*x+z*z,1.5)/Cross;  // ↳ Berechnet den lokalen Radius in Zentimetern.
            return radius<=width*50+1e-8?"Die Kurve ist zu eng. Ziehe den Bogen flacher oder wähle einen schmaleren Weg.":"";  // ↳ Hält den inneren Rand strikt auf der richtigen Seite.
        }  // ↳ Ende der Formprüfung.

        public double Length(){  // ↳ Integriert die Länge der Ableitung über die ganze Kurve für die Preisberechnung.
            double delta=Math.Sqrt(Delta2),h=Cross/delta;  // ↳ Zerlegt die halbe Ableitung in Längsanteil und konstanten Querabstand.
            double Integral(double x)=>x*Math.Sqrt(x*x+h*h)+h*h*Math.Asinh(x/h);  // ↳ Stammfunktion der doppelten Tangentenlänge.
            return (Integral((V2-Dot)/delta)-Integral((Dot-U2)/delta))/(100*delta);  // ↳ Liefert die Bogenlänge in Metern ohne Rundung der einzelnen Segmente.
        }  // ↳ Ende der Bogenmessung.

        public int Pieces=>2*Math.Max(2,(int)Math.Ceiling(8*Math.Sqrt(Math.Max(U2,V2))/100));  // ↳ Begrenzt selbst am Außenrand die Schrittweite auf 25 cm und trifft die Mitte.
    }  // ↳ Ende der Kurvenrechnung.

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
        if(Problem==""){  // ↳ Schneidet ausschließlich geprüfte Flächen.
            if(Ink!=null)TraceInk(shape);  // ↳ Verarbeitet alle Punkte einer freien Spur.
            else Trace(shape);  // ↳ Baut Geraden, Kreisbögen oder eine quadratische Kurve auf.
        }  // ↳ Ende der gemeinsamen Flächenprüfung.
        evaluated=new(shape,Width);current=this;  // ↳ Setzt evaluated auf new(shape,Width);current=this;
        return evaluated;  // ↳ Liefert evaluated
    }  // ↳ Ende von Layout

    void Trace(Draft shape){  // ↳ Tastet den Bogen mit höchstens 25 cm Abstand am Außenrand ab.
        var start=Position(Start,Ends?.Start);var end=Position(End,Ends?.End);  // ↳ Benutzt die tatsächlichen Mauspunkte für beide Wegenden.
        if(Bend is {} control&&Ends is {} ends){  // ↳ Zeichnet die freie Kurve nur nach erfolgreicher Prüfung.
            TraceBend(shape,start,end,ends,Legs(control,ends));  // ↳ Verwendet dieselben geprüften Zentimetermaße für Belag und Preis.
            return;  // ↳ Verhindert die zusätzliche Erzeugung eines Kreisbogens.
        }  // ↳ Ende der freien Kurve.
        Vector2 chord=end-start;  // ↳ Ergänzt Trace um Vector2 chord=end-start;
        double half=Ends==null?chord.Length()*.5:Chord()*.5;  // ↳ Behält für alte Bögen die bekannte Flächenberechnung.
        int direction=Reverse?-1:1;  // ↳ Setzt direction auf Reverse?-1:1;
        double offset=Straight?0:Math.Sqrt(Math.Max(0,Radius*Radius-(Ends==null?chord.LengthSquared()*.25:half*half)));  // ↳ Eine Gerade hat keinen seitlichen Versatz.
        var normal=Vector2.Normalize(new Vector2(-chord.Y,chord.X));  // ↳ Ermittelt normal für Trace.
        var centre=shape.Centre=(start+end)*.5f+normal*(float)(direction*offset);  // ↳ Ermittelt centre für Trace.
        double sweep=Straight?0:2*Math.Asin(Math.Min(1,half/Radius));  // ↳ Bei der Geraden bleibt die Richtung vom Anfang bis zum Ende gleich.
        shape.Length=Straight?half*2:Radius*sweep;  // ↳ Der Preis folgt der gezeichneten Länge in Metern.
        double initial=Math.Atan2(start.Y-centre.Y,start.X-centre.X);  // ↳ Setzt initial auf Math.Atan2(start.Y-centre.Y,start.…
        int pieces=Math.Max(4,(int)Math.Ceiling((Straight?shape.Length:(Radius+Width*.5)*sweep)*4));  // ↳ Hält den Abstand der Höhenproben an der Außenkante unter einem Viertelmeter.
        Corner[]? before=null;  // ↳ Ergänzt Trace um Corner[]? before=null;
        for(int i=0;i<=pieces;i++){  // ↳ Steuert die Schleife mit int i=0;i<=pieces;i++)
            double angle=initial+direction*sweep*i/pieces;  // ↳ Setzt angle auf initial+direction*sweep*i/pieces;
            Vector2 across=Straight?-normal:new((float)Math.Cos(angle),(float)Math.Sin(angle));  // ↳ Beide geraden Ränder verlaufen parallel zur Mittellinie.
            var p=i==0?start:i==pieces?end:Straight?Vector2.Lerp(start,end,(float)i/pieces):centre+across*Radius;  // ↳ Trifft genau beide Endpunkte und örtliche Zwischenhöhen.
            before=Section(shape,p,across,before);  // ↳ Schneidet die neue Wegbreite wie bisher an jeder Zellgrenze.
        }  // ↳ Ende der Kreissegmente und Geraden.
    }  // ↳ Ende der Wegauswertung.

    void TraceBend(Draft shape,Vector2 start,Vector2 end,PathEnds ends,Quadratic legs){  // ↳ Zeichnet die quadratische Bézier-Kurve mit gleichbleibender Breite.
        shape.Length=legs.Length();  // ↳ Bepreist den Bogen unabhängig von der Darstellung.
        int pieces=legs.Pieces;  // ↳ Wählt die Auflösung entsprechend der größten Tangente.
        Corner[]? before=null;  // ↳ Der erste Querschnitt eröffnet den Weg.
        for(int i=0;i<=pieces;i++){  // ↳ Berücksichtigt Anfang, Mittelpunkt und Ende.
            double t=i/(double)pieces;  // ↳ Bestimmt die Lage auf der Kurve.
            double x=legs.Ux+(legs.Vx-legs.Ux)*t,z=legs.Uz+(legs.Vz-legs.Uz)*t;  // ↳ Die Tangente geht stetig vom ersten in den zweiten Schenkel über.
            var across=Vector2.Normalize(new Vector2((float)z,(float)-x));  // ↳ Die Querrichtung steht senkrecht zur Tangente.
            float Axis(int cell,int cm,double u,double v)=>(float)(cell+(cm+t*((2-t)*u+t*v))/100);  // ↳ Wertet die Quadratik vor der Umrechnung in Weltmeter aus.
            var p=i==0?start:i==pieces?end:new Vector2(Axis(Start.X,ends.Start.X,legs.Ux,legs.Vx),Axis(Start.Z,ends.Start.Z,legs.Uz,legs.Vz));  // ↳ Trifft die angegebenen Enden exakt.
            if(i==pieces/2)shape.Centre=p;  // ↳ Verwendet für freie Kurven den tatsächlichen mittleren Wegpunkt.
            before=Section(shape,p,across,before);  // ↳ Lässt Breite, Belag und Abrechnung durch dieselbe Flächenzerlegung laufen.
        }  // ↳ Ende der Kurvensegmente.
    }  // ↳ Ende der freien Wegform.

    Corner[] Section(Draft shape,Vector2 p,Vector2 across,Corner[]? before){  // ↳ Verbindet zwei Querschnitte aller präzisen Wegformen.
        shape.Spine.Add(p);  // ↳ Merkt die Mittellinie für die Anzeige.
        float halfWidth=Width*.5f;  // ↳ Verteilt die Breite gleichmäßig auf beide Seiten.
        Corner V(float span,float h,float cover)=>new(p+across*span,h,cover);  // ↳ Berechnet Lage und Höhe eines Profilpunkts.
        Corner[] section=[V(.022f-halfWidth,-.005f,0),V(.15f-halfWidth,.075f,1),  // ↳ Bildet über den Querschnitt beide Wegschultern und die Lauffläche ab.
            V(halfWidth-.15f,.075f,1),V(halfWidth-.022f,-.005f,0)];  // ↳ Schließt das Profil am zweiten Wegrand.
        if(before!=null)for(int j=0;j<3;j++)  // ↳ Verbindet die drei Profilstreifen mit dem vorherigen Querschnitt.
            Cut(shape,[before[j],before[j+1],section[j+1],section[j]]);  // ↳ Teilt den Belag für Bau, Kosten und Teilabriss nach Bodenmetern auf.
        return section;  // ↳ Bewahrt nur den aktuellen Querschnitt für das nächste Stück.
    }  // ↳ Ende des Querschnitts.

    // Schneide jedes schmale Wegstück an Feldgrenzen. Teilabriss entfernt nur
    // das ausgewählte Stück. Nachbarfelder haben an der Naht die gleiche Höhe.
    void Cut(Draft surface,Corner[] strip){  // ↳ Behält beim Zerlegen die Koordinatenart dieses Wegs bei.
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
    Corner[] Clip(Corner[] polygon,bool across,int boundary,bool greater){  // ↳ Begrenzt neue Wegenden und lässt die Flächen alter Speicherstände unverändert.
        if(polygon.Length==0)return [];  // ↳ Prüft die Bedingung (polygon.Length==0)return [];
        float Delta(Corner c)=>((across?c.At.X:c.At.Y)-boundary)*(greater?1:-1);  // ↳ Deklariert float Delta
        var prev=polygon[^1];float a=Delta(prev);  // ↳ Ermittelt prev für Delta.
        List<Corner> result=[];  // ↳ Ergänzt Delta um List<Corner> result=[];
        foreach(var next in polygon){  // ↳ Steuert die Schleife mit var next in polygon)
            float b=Delta(next);  // ↳ Setzt b auf Delta(next);
            if((a>=0)!=(b>=0)){  // ↳ Prüft die Bedingung ((a>=0)!=(b>=0))
                float t=a/(a-b);  // ↳ Setzt t auf a/(a-b);
                var p=Vector2.Lerp(prev.At,next.At,t);  // ↳ Schneidet den Wegstreifen an der Zellgrenze.
                if(Ends!=null)p=Vector2.Clamp(p,Vector2.Min(prev.At,next.At),Vector2.Max(prev.At,next.At));  // ↳ Hält neue Schnittpunkte auch bei Rundungsfehlern auf dem Ausgangssegment.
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
