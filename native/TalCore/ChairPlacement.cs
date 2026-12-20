using Bloom;  // ↳ Übergibt Sperren und Bestätigungen über die normalen Hofmeldungen.
using System.Text.Json.Serialization;  // ↳ Nur ein versetzter Stuhl erhält ein zusätzliches Feld.
namespace Tal;  // ↳ Teilt die Geometrie zwischen dem Hof, der Vorschau und der Figur.

public sealed record ChairPose([property:JsonRequired] int Xmm,[property:JsonRequired] int Zmm,[property:JsonRequired] int Turn){  // ↳ Millimeter ab der Tischmitte, ganze Grad um die lokale Hochachse.
    public const int MinZ=-450,MaxZ=600;  // ↳ Der Antritt liegt vor den Sitzen auf der Zugangsseite.
    public static int MinX(int number)=>number switch{1=>-1100,2=>780,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Der erste Sitz bleibt links, der zweite rechts vom Tisch.
    public static int MaxX(int number)=>number switch{1=>-780,2=>1250,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Die rechte Seite bietet zwischen den Töpfen mehr Platz.
    public static int MinTurn(int number)=>number switch{1=>65,2=>-115,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Die Sitzrichtung kann bis zu 25 Grad von der Tischrichtung abweichen.
    public static int MaxTurn(int number)=>MinTurn(number)+50;  // ↳ Für beide Tischseiten gilt dieselbe Winkelspanne.
    internal bool Fits(int number)=>Xmm>=MinX(number)&&Xmm<=MaxX(number)&&Zmm is >=MinZ and <=MaxZ&&Turn>=MinTurn(number)&&Turn<=MaxTurn(number);  // ↳ Dieselben Grenzen gelten im Entwurf und beim Laden.
}  // ↳ Eine neue Lage enthält alle drei Werte.

public readonly record struct ChairPosition(double X,double Z,double Yaw){  // ↳ Der Modellbau und die Sitzbewegung verwenden Meter und Bogenmaß.
    public const double TableX=.14,TableZ=.073,HipBack=.04;  // ↳ Tisch ab Terrassenmitte und Hüfte hinter der Sitzmitte.
    public static double Side(int number)=>number switch{1=>-.56,2=>.56,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Beide Plätze werden von der Türseite betreten.
    public double HipX=>X-HipBack*Math.Sin(Yaw);  // ↳ Positive Drehung richtet die Vorderkante nach rechts.
    public double HipZ=>Z-HipBack*Math.Cos(Yaw);  // ↳ Der Rücken bleibt an der Lehne.
    public double BesideX(int number)=>HipX+Side(number)*Math.Cos(Yaw);  // ↳ Hier endet das gerade Wegstück von der Tür.
    public double BesideZ(int number)=>HipZ-Side(number)*Math.Sin(Yaw);  // ↳ Der gleiche Punkt beginnt den Rückweg.
}  // ↳ Die Weltrotation kommt erst beim Aufstellen der Terrasse hinzu.

public sealed partial record ChairFinish{  // ↳ Positionen gehören wie Anstrich und Platzwahl zur vorhandenen Terrasse.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ChairPose? PlaceOne {get;init;}  // ↳ Ohne Eintrag gilt der ursprüngliche linke Sitz.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ChairPose? PlaceTwo {get;init;}  // ↳ Der rechte Sitz kann unabhängig davon zurückgesetzt werden.
    public ChairPosition Position(int number){  // ↳ Nur neu eingestellte Winkel sind auf ganze Grad gerundet.
        var pose=number switch{1=>PlaceOne,2=>PlaceTwo,_=>throw new ArgumentOutOfRangeException(nameof(number))};  // ↳ Schirm und Terrasse sind keine Sitzplätze.
        if(pose!=null)return new(pose.Xmm/1000d,pose.Zmm/1000d,pose.Turn*(Math.PI/180));  // ↳ Die gespeicherte Lage einmal in Modellmaße umrechnen.
        return number==1?new(-.792,.055,1.77):new(.806,-.078,-1.38);  // ↳ Alte Höfe und Rückstellungen nutzen exakt die beiden bisherigen Ausgangslagen.
    }  // ↳ Beide Stühle bleiben an ihrer Nummer erkennbar.
}  // ↳ Bestehende Farbänderungen übernehmen beide Positionen.

internal static class ChairDeck{  // ↳ Prüft die belegte Fläche und den vollständigen Weg innerhalb einer festen Terrasse.
    const double Half=.25,Back=.29,Front=.22,Feet=.45,Body=.22;  // ↳ Halbe Breite, hintere Lehne, vorderer Sitzrand, Stiefelspitze und seitlicher Platz zum Gehen.
    const double Top=.54,Base=.32,Pot=.36;  // ↳ Platte einschließlich der äußeren Bretter, runder Tischfuß und Pflanzkübel mit Laub.
    readonly record struct Point(double X,double Z){  // ↳ Einheitliches Bezugssystem für Tisch, Stühle, Tür und Hindernisse.
        internal static Point FromDeck(double x,double z)=>new(x-ChairPosition.TableX,z-ChairPosition.TableZ);  // ↳ Vom Terrassenmittelpunkt in Tischkoordinaten wechseln.
        internal bool Inside(double margin){  // ↳ Links endet die begehbare Fläche vor dem langen Pflanzkasten.
            double x=X+ChairPosition.TableX,z=Z+ChairPosition.TableZ;  // ↳ Die Kanten des vier mal drei Meter großen Pflasters liegen um die Terrassenmitte.
            return x>=-1.30+margin&&x<=1.98-margin&&Math.Abs(z)<=1.48-margin;  // ↳ Unter den Füßen und beim Aufstehen ein wenig Rand frei lassen.
        }  // ↳ Der Zugang von außen darf über die vordere Kante führen.
        internal bool Near(Point a,Point b,double radius){  // ↳ Prüft die ganze Strecke einschließlich beider Enden gegen ein rundes Hindernis.
            double dx=b.X-a.X,dz=b.Z-a.Z,length=dx*dx+dz*dz;  // ↳ Die Richtung bleibt in Tischkoordinaten.
            double t=length==0?0:Math.Clamp(((X-a.X)*dx+(Z-a.Z)*dz)/length,0,1);  // ↳ Lot auf das tatsächlich begangene Teilstück beschränken.
            double x=X-a.X-t*dx,z=Z-a.Z-t*dz;  // ↳ Abstand zum nächsten Punkt auf dem Hin- oder Rückweg.
            return x*x+z*z<radius*radius;  // ↳ Berührung der Sicherheitsgrenze ist erlaubt.
        }  // ↳ Kein Abtasten, das bei kurzen Hindernissen Lücken lassen könnte.
    }  // ↳ Die Punkte werden nur für die Prüfung berechnet.
    static readonly Point[] pots=[Point.FromDeck(1.624,-.953),Point.FromDeck(1.603,.878),Point.FromDeck(-1.164,-1.053)];  // ↳ Ziergras und beide Hortensien aus dem Terrassenmodell.

    internal static string? Block(Site site,ChairFinish layout){  // ↳ Gilt für neue Vorschläge, Umzug der Terrasse, Laden und Pausen.
        if(layout.PlaceOne==null&&layout.PlaceTwo==null)return null;  // ↳ Der ursprüngliche Grundriss braucht keine neue Prüfung.
        if(layout.PlaceOne?.Fits(1)==false||layout.PlaceTwo?.Fits(2)==false)return "Prüfe Tischseite, Abstand und Drehung der Stühle.";  // ↳ Ungültige Eingaben vor jeder Geometrieberechnung abweisen.
        var door=site.Door;  // ↳ Die tatsächliche Türzelle hängt von Lage, Versatz und Drehung der Terrasse ab.
        var local=site.Shape.Local(door.X+.5,door.Z+.5);  // ↳ Die Figur steht in der Mitte der erreichten Zelle.
        var start=Point.FromDeck(local.Across,local.Forward);  // ↳ Auch bei einer schrägen Terrasse am tatsächlichen Zugangsweg beginnen.
        var first=layout.Position(1);var second=layout.Position(2);  // ↳ Der freie Stuhl darf auch den Weg zum besetzten Sitz nicht verstellen.
        return Obstacle(1,first,second,start,layout.PlaceOne==null,layout)??Obstacle(2,second,first,start,layout.PlaceTwo==null,layout);  // ↳ Bei der Rückkehr die Belegung beider Seiten erneut prüfen.
    }  // ↳ Die Außenwege bis zur Tür bleiben Aufgabe der Hofkarte.

    static string? Obstacle(int number,ChairPosition seat,ChairPosition other,Point start,bool original,ChairFinish layout){  // ↳ Den festen Zugang auch für vorgemerkte Stuhlplätze prüfen.
        double c=Math.Cos(seat.Yaw),s=Math.Sin(seat.Yaw);  // ↳ Die Vorwärtsrichtung entspricht der Z-Achse der gedrehten Sitzfläche.
        Point Local(Point p)=>new((p.X-seat.X)*c-(p.Z-seat.Z)*s,(p.X-seat.X)*s+(p.Z-seat.Z)*c);  // ↳ Hindernisse in die Achsen des Stuhls drehen.
        Point Corner(double x,double z)=>new(seat.X+x*c+z*s,seat.Z-x*s+z*c);  // ↳ Stuhlecken und Fußraum in Tischkoordinaten prüfen.
        bool Intersects(Point p,double radius,double end){  // ↳ Tischplatte und Sockel wirken in verschiedenen Höhen.
            var q=Local(p);  // ↳ Abstand des Kreismittelpunkts zur nächsten Stelle des Rechtecks.
            double x=q.X-Math.Clamp(q.X,-Half,Half),z=q.Z-Math.Clamp(q.Z,-Back,end);  // ↳ Bis zur Sitzkante oder einschließlich der Schuhe prüfen.
            return x*x+z*z<radius*radius;  // ↳ Auch ein Tischrand zwischen zwei Ecken zählt.
        }  // ↳ Die Füße dürfen unter die Tischplatte, solange der Sockel frei bleibt.
        var beside=new Point(seat.BesideX(number),seat.BesideZ(number));var hip=new Point(seat.HipX,seat.HipZ);  // ↳ Antritt und Sitzpunkt entsprechen der Pausenbewegung.
        bool Crosses(Point p,double radius)=>p.Near(start,beside,radius+Body)||p.Near(beside,hip,radius+Body);  // ↳ Die Figur benötigt auf beiden geraden Wegstücken Platz.
        if(!Corner(-Half,-Back).Inside(0)||!Corner(Half,-Back).Inside(0)||!Corner(-Half,Feet).Inside(0)||!Corner(Half,Feet).Inside(0))  // ↳ Lehne und Schuhe müssen auf dem Pflaster bleiben.
            return "Der Stuhl braucht mehr Platz am Rand oder am Pflanzkasten.";  // ↳ Den Stuhl zur Mitte rücken.
        if(Intersects(default,Top,Front)||Intersects(default,Base,Feet))return "Der Stuhl steht zu nah am Tisch. Vergrößere den Abstand.";  // ↳ Das Tischbein und die Platte getrennt freihalten.
        if(!beside.Inside(Body)||Crosses(default,Top))return "Der Weg zum Stuhl ist zu eng. Ändere die Lage oder Drehung.";  // ↳ Auch die Rückkehr zur Tür absichern.
        var entry=Local(start);  // ↳ Die Tür kann nach dem Drehen des ganzen Tisches seitlich versetzt liegen.
        double side=ChairPosition.Side(number),hipZ=-ChairPosition.HipBack;  // ↳ Vor dem Hinsetzen muss der Weg am eigenen Gestell vorbeiführen.
        double gap=Math.Abs(side)-Half-Body,approach=Math.Abs(side)-Math.Sign(side)*entry.X;  // ↳ Abstand vom Antritt bis zum seitlichen Schutzrand und Weg zur Tür quer zur Sitzrichtung.
        if(approach>gap){  // ↳ Nur eine Strecke, die den seitlichen Schutzrand erreicht, kann das Gestell schneiden.
            double crossing=hipZ+(entry.Z-hipZ)*(gap/approach);  // ↳ Vom Antritt in Richtung Tür den ersten Berührungspunkt bestimmen.
            if(crossing> -Back-Body&&crossing<Front+Body)return "Der Stuhl versperrt den Antritt. Drehe ihn etwas zurück.";  // ↳ Beim geraden Anlauf darf die Figur keine Stuhlbeine kreuzen.
        }  // ↳ Das seitliche Hinsetzen beschreibt anschließend die vorgesehene Sitzbewegung.
        const double rim=.26;  // ↳ Der größte feste Kübelrand misst 25,6 cm im Radius. Auf dem ursprünglichen Weg darf die Figur das Laub streifen.
        double clearance=original ? rim : Pot;  // ↳ Versetzte Plätze brauchen auch auf dem Weg die volle Breite samt Blättern.
        for(int i=0;i<pots.Length;i++){  // ↳ Die Reihenfolge entspricht Gräsern, violetter und heller Hortensie.
            if(!layout.OnDeck(number)||!layout.OnDeck(ChairFinish.Grass+i))continue;  // ↳ Nur ein tatsächlich aufgestelltes Paar kann zusammenstoßen.
            var pot=pots[i];  // ↳ Garten und Möbellager beanspruchen keinen Stellplatz am Tisch.
            if(Intersects(pot,Pot,Feet)||Crosses(pot,clearance))return "Am Kübel fehlt Platz für den Stuhl. Rücke ihn vom Kübel weg.";  // ↳ Die Pflanzen bleiben am Rand der Terrasse.
        }  // ↳ Alle drei Kübel sind fest mit der Terrasse verbunden.
        if(Crosses(new(other.X,other.Z),.39))return "Halte den Weg zum Stuhl am anderen Stuhl frei.";  // ↳ 39 cm umfassen die entfernteste Ecke des gegenüberliegenden Stuhls.
        return null;  // ↳ Die beiden Tischseiten sind weiter voneinander entfernt als beide Stühle einschließlich Fußraum zusammen.
    }  // ↳ Die gleiche Prüfung gilt für beide Sitznummern.
}  // ↳ Der Entwurf ändert weder Hofkarte noch Spielstand.

public sealed record ChairMove(Site Before,int Number,ChairPose? Pose,ChairFinish Preview,string Reason){  // ↳ Die Bestätigung bindet den Entwurf an die konkrete bisherige Terrasse.
    public bool Ready=>Reason.Length==0;  // ↳ Eine unveränderte oder gesperrte Lage kann nicht übernommen werden.
}  // ↳ Während der Vorschau bleiben beide gespeicherten Plätze unverändert.

public sealed partial class Valley{  // ↳ Verstellen und Rückstellen nutzen dieselbe Prüfung und dieselben Platznummern.
    public ChairMove QuoteChairMove(Site seat,int number,ChairPose? pose){  // ↳ Die Vorschau löst weder einen Bauauftrag noch eine Geldbewegung aus.
        var current=seat?.ChairColours??ChairFinish.Original;  // ↳ Bei unzulässigen Eingaben bleibt das vorhandene Modell stehen.
        ChairMove Stop(string why)=>new(seat!,number,pose,current,why);  // ↳ Ein besetzter Platz darf auch in der Vorschau nicht unter der Figur verrutschen.
        if(seat is not {Kind:"terrace",Owner:0}||!ReferenceEquals(By(seat.Id),seat))return Stop("Wähle die eigene Gartenterrasse erneut.");  // ↳ Auch eine identische Terrasse aus einem anderen Spielstand scheidet aus.
        if(number is not (1 or 2))return Stop("Klicke auf einen Stuhl.");  // ↳ Tisch und Schirm haben keine Sitzposition.
        if(!current.OnDeck(number))return Stop("Stelle diesen Stuhl zuerst zurück an den Tisch.");  // ↳ Die bisherige Lage bleibt für die Rückkehr frei und unverändert.
        if(number==OccupiedChair(seat)&&PauseChairBlock(seat) is {} reserved)return Stop(reserved);  // ↳ Der tatsächlich genutzte Stuhl bleibt ab dem Hinweg gesperrt. Der andere bleibt verschiebbar.
        if(pose?.Fits(number)==false)return Stop("Prüfe Tischseite, Abstand und Drehung des Stuhls.");  // ↳ Werte außerhalb der Reglergrenzen niemals zum Zeichnen übergeben.
        var next=number==1?current with{PlaceOne=pose}:current with{PlaceTwo=pose};  // ↳ Pausenwahl, Farben, Namen und alle anderen Teile bleiben am selben Platz.
        if(next==current)return Stop("Dieser Stuhl steht bereits so.");  // ↳ Auch das Zurücksetzen eines unberührten Platzes ist keine Änderung.
        return new(seat,number,pose,next,ChairDeck.Block(seat,next)??"");  // ↳ Bei einer Kollision kann die gesperrte Lage zur Korrektur angezeigt werden.
    }  // ↳ Nur der Auftrag zur Übernahme darf die Terrasse ändern.
    public Result ApplyChairMove(ChairMove offer){  // ↳ Bei jeder Freigabe Belegung, Standort und alle Abstände erneut prüfen.
        if(offer==null)return Result.No("Prüfe den Sitzplatz erneut.");  // ↳ Ohne Vorschau keinen Stuhl versetzen.
        var current=QuoteChairMove(offer.Before,offer.Number,offer.Pose);  // ↳ Ein zwischenzeitlich belegter Sitz hat Vorrang.
        if(!current.Ready)return Result.No(current.Reason);  // ↳ Sperrgrund für die gewählte Nummer anzeigen.
        if(current!=offer)return Result.No("Prüfe die neue Lage des Stuhls erneut.");  // ↳ Ein veränderter Entwurf darf keine anderen Teile überschreiben.
        UpdateChairs(current.Before,current.Preview);  // ↳ Nur die gewählte Position ändern, nach der letzten Rückstellung das optionale Feld entfernen.
        return Result.Yes("Der Stuhl steht am gewählten Platz.");  // ↳ Das vorhandene Möbel behält seinen Wert und seine Kennung.
    }  // ↳ Der Fortschritt einer laufenden Pause am Nachbarstuhl bleibt erhalten.
}  // ↳ Die Hilfe kann alle Risikohinweise aus derselben Vorschau lesen.
