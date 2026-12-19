using System.Numerics;  // ↳ Berechnet Tangenten und Wegkanten mit denselben Vektoren wie die übrigen Wege.
using System.Text.Json.Serialization;  // ↳ Rekonstruiert die Spur ausschließlich aus ihren Zentimeterpunkten.

namespace Tal;  // ↳ Verbindet die freie Spur mit der Hofplanung.

public sealed class FreeTrace : IEquatable<FreeTrace>  // ↳ Vergleicht auch nach dem Laden getrennt gespeicherte Wegstücke anhand ihrer gemeinsamen Spur.
{  // ↳ Beginn der unveränderlichen Spur.
    public const int Limit=512;  // ↳ Begrenzt die Zahl der Stützpunkte einschließlich Anfang und Ende.
    readonly Cell[] points;  // ↳ Bewahrt die Weltzentimeter vor Änderungen durch den Entwurf.
    readonly int hash;  // ↳ Ermittelt den Vergleichswert nur einmal je Spur.
    internal int Count=>points.Length;  // ↳ Prüft die Speichergrenze ohne Kopie der gespeicherten Linie.
    public Cell[] Points=>points.ToArray();  // ↳ Gibt eine unabhängige Kopie für das Bearbeiten und Speichern aus.

    [JsonConstructor]  // ↳ Behandelt geladene und neu gezeichnete Linien gleich.
    public FreeTrace(Cell[] points){  // ↳ Übernimmt ausschließlich eine begrenzte Punktliste.
        this.points=points is {Length:>=2 and <=Limit}?points.ToArray():[];  // ↳ Eine ungültige Länge bleibt als unbrauchbarer Entwurf erkennbar.
        const int edge=Cell.Half*100;  // ↳ Rechnet die Kartengrenze einmalig in Zentimeter um.
        Valid=this.points.Length>=2&&this.points.All(p=>p.X>=-edge&&p.Z>=-edge&&p.X<edge&&p.Z<edge);  // ↳ Verwirft unzulässige Koordinaten vor der ersten Umrechnung.
        HashCode code=new();  // ↳ Bezieht die Reihenfolge der Punkte in den Vergleich ein.
        foreach(var point in this.points)code.Add(point);  // ↳ Verwendet die ganzen Zentimeter ohne Rundung.
        hash=code.ToHashCode();  // ↳ Beschleunigt den Vergleich unterschiedlicher Spuren.
    }  // ↳ Ende der Übernahme.

    public bool Equals(FreeTrace? other)=>ReferenceEquals(this,other)||other is not null&&hash==other.hash&&points.AsSpan().SequenceEqual(other.points);  // ↳ Prüft bei gleicher Prüfsumme jeden Punkt.
    public override bool Equals(object? other)=>other is FreeTrace trace&&Equals(trace);  // ↳ Vergleicht ausschließlich gleichartige Spuren.
    public override int GetHashCode()=>hash;  // ↳ Verwendet denselben Wert in Wegstücken und Vorlagen.
    public static bool operator ==(FreeTrace? a,FreeTrace? b)=>ReferenceEquals(a,b)||a is not null&&a.Equals(b);  // ↳ Vergleicht auch optionale Linien nach Inhalt.
    public static bool operator !=(FreeTrace? a,FreeTrace? b)=>!(a==b);  // ↳ Hält beide Vergleichsrichtungen konsistent.

    internal bool Valid {get;}  // ↳ Verwendet die einmal geprüften Grenzen für alle Abschnitte dieser unveränderlichen Spur.
    public bool Genau(Cell start,FinePoint from,Cell end,FinePoint to)=>Valid&&  // ↳ Bindet die Linie an beide im Entwurf angegebenen Enden.
        FinePoint.Split(points[0].X,points[0].Z)==(start,from)&&FinePoint.Split(points[^1].X,points[^1].Z)==(end,to);  // ↳ Vergleicht auch die Zentimeter innerhalb derselben Zelle.

    public FreeTrace MoveTo(Cell start,FinePoint from,Cell anchor,int turns){  // ↳ Verschiebt und dreht die gesamte Spur um den genauen Anfangspunkt.
        if(!Valid||!start.Inside||!from.InCell||!anchor.Inside)return new([]);  // ↳ Belässt fehlerhafte Vorlagen ungültig.
        int n=(turns%4+4)%4;  // ↳ Normalisiert auch negative Drehungen.
        Cell Convert(Cell p){  // ↳ Überträgt jeden Weltpunkt einzeln in die neue Lage.
            int x=p.X-start.X*100-from.X,z=p.Z-start.Z*100-from.Z;  // ↳ Bestimmt den Versatz zum ersten Punkt.
            for(int i=0;i<n;i++)(x,z)=(-z,x);  // ↳ Dreht ohne Verlust von Zentimetern.
            return new(anchor.X*100+from.X+x,anchor.Z*100+from.Z+z);  // ↳ Behält den genauen Punkt innerhalb der Zielzelle bei.
        }  // ↳ Ende der Punktumrechnung.
        return new(points.Select(Convert).ToArray());  // ↳ Die ursprüngliche Bauphase bleibt unverändert.
    }  // ↳ Ende der Verschiebung.
}  // ↳ Ende der freien Spur.

public sealed partial record CircularWalk  // ↳ Verwendet für Freihandlinien und Punktfolgen dieselbe Wegoberfläche.
{  // ↳ Beginn der Streifenprüfung.
    sealed class InkPlan(Cell[] points)  // ↳ Berechnet die Lage jedes Querschnitts und die genaue Länge der Mittellinie.
    {  // ↳ Beginn des berechneten Verlaufs.
        internal readonly Vector2[] Line=points.Select(p=>new Vector2(p.X/100f,p.Z/100f)).ToArray();  // ↳ Wandelt die Stützpunkte erst für die Darstellung in Meter um.
        internal readonly Vector2[] Across=new Vector2[points.Length];  // ↳ Hält die Querrichtungen beider Wegränder zusammen.
        internal double Length;  // ↳ Summiert alle Teilstrecken vor der Preisrundung.
        internal string Measure(int width){  // ↳ Prüft zuerst alle Übergänge und anschließend den gesamten Umriss.
            var normals=new Vector2[points.Length-1];  // ↳ Bestimmt für jede Strecke eine normierte Querrichtung.
            for(int i=0;i<normals.Length;i++){  // ↳ Misst aufeinanderfolgende Punktpaare in Zentimetern.
                int x=points[i+1].X-points[i].X,z=points[i+1].Z-points[i].Z;  // ↳ Verwendet die ursprünglichen Punktabstände.
                if(x==0&&z==0)return "Entferne den doppelten Punkt aus der Linie.";  // ↳ Verhindert eine Tangente ohne Richtung.
                Length+=Math.Sqrt(x*x+z*z)/100;  // ↳ Addiert die exakte geometrische Länge in Metern.
                normals[i]=Vector2.Normalize(new Vector2(z,-x));  // ↳ Hält die Querrichtung entlang der gesamten Spur auf derselben Seite.
            }  // ↳ Ende der Streckenmessung.
            Across[0]=normals[0];Across[^1]=normals[^1];  // ↳ Schließt Anfang und Ende senkrecht zur Linie ab.
            for(int i=1;i<points.Length-1;i++){  // ↳ Stößt die Kanten am jeweiligen Winkel exakt zusammen.
                float scale=1+Vector2.Dot(normals[i-1],normals[i]);  // ↳ Berechnet die Projektion der Winkelsumme auf die Segmentnormale.
                if(scale<.5f)return "Die Linie knickt zu stark ab. Ziehe einen weiteren Bogen.";  // ↳ Begrenzt die äußere Ecke auf das Doppelte der halben Breite.
                Across[i]=(normals[i-1]+normals[i])/scale;  // ↳ Hält den senkrechten Abstand auf beiden angrenzenden Strecken gleich.
            }  // ↳ Ende der Eckverbindungen.
            Vector2[] rim=new Vector2[points.Length*2];  // ↳ Verfolgt einen Rand vorwärts und den anderen rückwärts.
            for(int i=0;i<points.Length;i++){  // ↳ Kontrolliert beide Seiten eines Abschnitts vor der Flächenberechnung.
                var offset=Across[i]*(width*.5f);  // ↳ Prüft die volle Breite einschließlich der Schultern.
                rim[i]=Line[i]+offset;rim[^(i+1)]=Line[i]-offset;  // ↳ Legt beide Randpunkte spiegelbildlich zur Mittellinie fest.
                if(i==0)continue;  // ↳ Ab dem zweiten Punkt liegt eine vollständige Strecke vor.
                var along=Line[i]-Line[i-1];  // ↳ Beide Kanten müssen der Richtung der Mittellinie folgen.
                if(Vector2.Dot(rim[i]-rim[i-1],along)<=0||Vector2.Dot(rim[^(i+1)]-rim[^i],along)<=0)  // ↳ Erkennt umgeschlagene oder verschwundene Innenkanten.
                    return "Die Punkte stehen für diese Breite zu eng. Vergrößere den Abstand oder verschmälere den Weg.";  // ↳ Verhindert überlappende Teilflächen am Knick.
            }  // ↳ Ende der örtlichen Prüfung.
            for(int i=0;i<rim.Length;i++)for(int j=i+2;j<rim.Length;j++){  // ↳ Vergleicht alle nicht benachbarten Randstücke einschließlich der Enden.
                if(i==0&&j==rim.Length-1)continue;  // ↳ Anfang und Ende des geschlossenen Umrisses teilen eine Ecke.
                if(Crosses(rim[i],rim[i+1],rim[j],rim[(j+1)%rim.Length]))return "Die Spur überschneidet sich. Lasse mehr Platz zwischen den Abschnitten.";  // ↳ Verhindert Schleifen und doppelt berechnete Wegstücke.
            }  // ↳ Ende der Schnittprüfung.
            return "";  // ↳ Der gesamte Streifen lässt sich ohne Überlagerung schneiden.
        }  // ↳ Ende der Messung.

        static bool Crosses(Vector2 a,Vector2 b,Vector2 c,Vector2 d){  // ↳ Prüft auch Berührungen und überlappende parallele Ränder.
            if(Math.Max(a.X,b.X)<Math.Min(c.X,d.X)||Math.Max(c.X,d.X)<Math.Min(a.X,b.X)||  // ↳ Schließt horizontal getrennte Strecken früh aus.
               Math.Max(a.Y,b.Y)<Math.Min(c.Y,d.Y)||Math.Max(c.Y,d.Y)<Math.Min(a.Y,b.Y))return false;  // ↳ Schließt vertikal getrennte Strecken aus.
            static double Side(Vector2 p,Vector2 q,Vector2 r)=>(double)(q.X-p.X)*(r.Y-p.Y)-(double)(q.Y-p.Y)*(r.X-p.X);  // ↳ Vergleicht die Lage eines Punkts zur gerichteten Strecke.
            return Side(a,b,c)*Side(a,b,d)<=0&&Side(c,d,a)*Side(c,d,b)<=0;  // ↳ Beide Strecken müssen die jeweils andere erreichen.
        }  // ↳ Ende der Randprüfung.
    }  // ↳ Ende des Verlaufs.

    [ThreadStatic] static (FreeTrace Trace,int Width,InkPlan Plan,string Problem)? lastInk;  // ↳ Teilt die letzte unveränderliche Geometrie zwischen gleichartigen Wegstücken desselben Threads.
    InkPlan MeasureInk(FreeTrace trace,out string problem){  // ↳ Prüft auch beim Laden dieselbe Spur je Breite nur einmal hintereinander.
        if(lastInk is not {} saved||saved.Width!=Width||saved.Trace!=trace){  // ↳ Erkennt geänderte Punkte sowie eine geänderte Wegbreite.
            var plan=new InkPlan(trace.Points);  // ↳ Liest eine unabhängige Kopie der geprüften Weltkoordinaten.
            saved=(trace,Width,plan,plan.Measure(Width));  // ↳ Verknüpft die Messung mit ihrem Sperrgrund.
            lastInk=saved;  // ↳ Hält höchstens eine Auswertung pro Thread.
        }  // ↳ Ende der Neuberechnung.
        problem=saved.Problem;  // ↳ Reicht den ersten Sperrgrund weiter.
        return saved.Plan;  // ↳ Liefert die zugehörigen Querschnitte.
    }  // ↳ Ende der Zwischenspeicherung.

    string InkProblem(){  // ↳ Schützt das Zeichnen und das Laden vor abweichenden Steuerpunkten.
        if(Ink is not {} trace||!trace.Valid)return "Setze zwei bis 512 Punkte innerhalb der Karte.";  // ↳ Prüft die gesamte Spur vor dem ersten Zugriff.
        if(Ends is not {} ends||!trace.Genau(Start,ends.Start,End,ends.End))return "Die Spur passt nicht zu ihren Endpunkten.";  // ↳ Verhindert getrennt veränderte Enden.
        MeasureInk(trace,out var problem);  // ↳ Prüft dieselbe Fläche, die anschließend gezeichnet wird.
        return problem;  // ↳ Die Anzeige nennt den konkreten Sperrgrund.
    }  // ↳ Ende der Eingabeprüfung.

    void TraceInk(Draft shape){  // ↳ Überträgt die gültige Spur in die gemeinsame Flächenzerlegung.
        var plan=MeasureInk(Ink!,out _);  // ↳ Übernimmt die bereits geprüften Übergänge.
        shape.Length=plan.Length;shape.Centre=plan.Line[plan.Line.Length/2];  // ↳ Verwendet die gemessene Linienlänge und einen Stützpunkt auf dem Verlauf.
        Corner[]? before=null;  // ↳ Am Anfang gibt es keinen vorherigen Querschnitt.
        for(int i=0;i<plan.Line.Length;i++)  // ↳ Übernimmt die eingegebenen Punkte ohne zusätzliche Glättung.
            before=Section(shape,plan.Line[i],plan.Across[i],before);  // ↳ Schneidet die Streifen wie bei Geraden und Bögen für Preis, Bau und Teilabriss.
    }  // ↳ Ende der gemeinsamen Wegdarstellung.
}  // ↳ Ende der freien Linien.
