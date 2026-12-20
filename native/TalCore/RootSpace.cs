using Bloom;  // ↳ Verwendet dieselbe Kultur und dasselbe Saatmuster wie die Aussaat.
using System.Numerics;  // ↳ Rechnet mit den tatsächlichen Pflanzorten in Metern.
namespace Tal;  // ↳ Hält die Berechnung unabhängig von der Darstellung.

// Anteil des Wurzelvolumens, den die nächste lebende Pflanze ebenfalls beansprucht.
// Alte und neue Position werden mit dem heutigen Durchmesser verglichen.
public readonly record struct RootContact(int Nearest,int Previous,int Proposed,int AtMaturity,int Diameter,int Mature,bool Shortage);  // ↳ Trennt die heutige Überlappung von der Aussicht bei vollem Wuchs.

public readonly record struct SeedSpacing(string Crop,int Count,double? ClosestCm,int MinimumCm,int SharedPercent);  // ↳ Beschreibt den engsten Abstand und die größte paarweise Wurzelüberschneidung bei vollem Wuchs.

public sealed partial class Valley  // ↳ Ergänzt die Standortprüfung um die einzelne Pflanze.
{  // ↳ Beginn der Regeln für den Wurzelraum.
    bool NutrientShortage(Tile t,Planting pattern)=>F.Options.Nutrients&&  // ↳ Bei abgeschalteter Regel bleibt selbst ein leerer Boden ohne Wirkung.
        (t.Soil.Deficit||t.Soil.N<pattern.N||t.Soil.P<pattern.P||t.Soil.K<pattern.K);  // ↳ Vergleicht den vorhandenen Vorrat mit dem Bedarf dieser Aussaat.
    static int MatureRootDiameter(string crop,Planting normal){  // ↳ Verwendet für Vorschau und Wachstum den gleichen natürlichen Platzbedarf.
        int width=Math.Min(normal.PitchCm,normal.RowCm);  // ↳ Nimmt die engere Achse des üblichen Kulturabstands.
        return (width*(95-5*Atlas.Profiles[crop].Root)+50)/100;  // ↳ Flache Wurzeln breiten sich im Spiel seitlich weiter aus.
    }  // ↳ Ende der gemeinsamen Reifegröße.
    (int Today,int Mature) RootDiameters(Tile tile){  // ↳ Liefert zwei Durchmesser in Zentimetern.
        int full=MatureRootDiameter(tile.Crop,Planting.For(tile.Definition));  // ↳ Engere Aussaat verkleinert den Platzbedarf der einzelnen Pflanze nicht.
        double stage=tile.Round>0?1:Math.Clamp((double)tile.Age/tile.Definition.Days,0,1);  // ↳ Beim Wiederaustrieb bleibt das Wurzelsystem erhalten.
        return ((int)Math.Round(full*(.7+.3*stage)),full);  // ↳ Die Wurzelzone wächst von 70 Prozent bis zur Reife.
    }  // ↳ Ende der Durchmesserberechnung.
    static int SharedVolume(float squaredMetres,int diameter){  // ↳ Bestimmt den gemeinsamen Volumenanteil zweier gleich großer Wurzelkörper.
        if(squaredMetres*10000>=diameter*diameter)return 0;  // ↳ Auch bei bloßer Berührung bleibt das gesamte Volumen frei.
        double x=Math.Sqrt(squaredMetres)*100/diameter;  // ↳ Bezieht den Mittelpunktabstand auf den Durchmesser.
        return (int)Math.Round(50*(2+x)*(1-x)*(1-x));  // ↳ Zwei Kugelkappen ergeben diesen Prozentanteil auch bei gleicher vertikaler Stauchung.
    }  // ↳ Ende der Volumenberechnung.
    public static SeedSpacing SeedSpacingFor(string crop,IReadOnlyList<PlantOffset> points){  // ↳ Vergleicht nur geprüfte Setzpunkte derselben Kultur im selben künftigen Beet.
        var normal=Planting.For(Content.Goods[crop]);  // ↳ Punktsaat verwendet immer die normale Dichte.
        int minimum=Clearance(normal);  // ↳ Der verbindliche Abstand stammt aus der Setzprüfung.
        if(points.Count<2)return new(crop,points.Count,null,minimum,0);  // ↳ Eine einzelne Pflanze hat keinen Nachbarn.
        var order=points.OrderBy(p=>p.East).ThenBy(p=>p.South).ToArray();  // ↳ Die Vorschau verändert die Reihenfolge der Aufträge nicht.
        SortedSet<(int South,int East)> active=[];  // ↳ Begrenzt die Suche auch bei langen, senkrechten Reihen.
        int left=0;double best=double.PositiveInfinity;  // ↳ Der kleinste quadratische Abstand bleibt bis zur Ausgabe in Zentimetern.
        float nearest=float.PositiveInfinity;  // ↳ Für den Wurzelanteil gilt dieselbe Meterrechnung wie bei den lebenden Pflanzen.
        foreach(var p in order){  // ↳ Jeder Punkt wird einmal zur rechten Grenze des Suchstreifens.
            double radius=Math.Sqrt(best);  // ↳ Gleich weit entfernte Paare bleiben auch bei Rundung der Meterwerte vergleichbar.
            while((double)p.East-order[left].East>radius){  // ↳ Weiter westlich kann kein näherer Nachbar mehr liegen.
                var old=order[left++];active.Remove((old.South,old.East));  // ↳ Entfernt jeden überholten Punkt genau einmal.
            }  // ↳ Ende der Eingrenzung in Ost-West-Richtung.
            int low=(int)Math.Max(int.MinValue,Math.Floor(p.South-radius));  // ↳ Beim ersten Punkt ist die untere Grenze noch offen.
            int high=(int)Math.Min(int.MaxValue,Math.Ceiling(p.South+radius));  // ↳ Bezieht beide Randreihen ein.
            foreach(var (south,east) in active.GetViewBetween((low,int.MinValue),(high,int.MaxValue))){  // ↳ Prüft nur Orte im benachbarten Streifen.
                double dx=(double)p.East-east,dz=(double)p.South-south;  // ↳ Nutzt die gespeicherten ganzen Zentimeter für die Anzeige.
                best=Math.Min(best,dx*dx+dz*dz);  // ↳ Merkt den kleinsten tatsächlichen Abstand ohne vorzeitige Rundung.
                nearest=Math.Min(nearest,Vector2.DistanceSquared(p.Metres,new PlantOffset(east,south).Metres));  // ↳ Übernimmt auch bei gleich engen Paaren den stärksten Kontakt.
            }  // ↳ Ende der Nachbarsuche dieses Punktes.
            active.Add((p.South,p.East));  // ↳ Erst nach der Suche einfügen, damit kein Selbstkontakt entsteht.
        }  // ↳ Ende des einmaligen Vergleichs für diesen Entwurf.
        int overlap=SharedVolume(nearest,MatureRootDiameter(crop,normal));  // ↳ Der geometrische Anteil sagt allein keinen Nährstoffmangel voraus.
        return new(crop,points.Count,Math.Sqrt(best),minimum,overlap);  // ↳ Keine Änderung an Boden, Vorräten oder Pflanzen.
    }  // ↳ Ende der Abstandsvorschau.
    public RootContact RootOverlap(Tile tile,int index,Vector2[] points,PlantOffset? target=null){  // ↳ Nutzt für Anzeige und Vorschau die bereits auf der Karte liegenden Punkte.
        var (today,mature)=RootDiameters(tile);  // ↳ Vergleicht die beiden Plätze im selben Wachstumsstadium.
        var data=History(tile)?.Shoots;  // ↳ Vor dem ersten Tag leben alle Pflanzen.
        if(data!=null&&Shoot.Read(data,index).Dead)return new(-1,0,0,0,today,mature,false);  // ↳ Abgestorbenes Gewebe konkurriert nicht mehr.
        var origin=points[index];  // ↳ Vermeidet Rundung des bisherigen Reihenplatzes.
        var goal=target is {} p&&p!=PlantOffset.At(origin)?p.Metres:origin;  // ↳ Beim Zurücksetzen gilt wieder der ungerundete Ausgangspunkt.
        float before=float.PositiveInfinity,after=float.PositiveInfinity;  // ↳ Ohne lebende Nachbarn bleibt der Wurzelraum frei.
        int nearest=-1;  // ↳ Ohne Nachbarn entfällt der zweite Kreis.
        for(int i=0;i<points.Length;i++){  // ↳ Vergleicht nur Pflanzen aus demselben Bestand.
            if(i==index||data!=null&&Shoot.Read(data,i).Dead)continue;  // ↳ Überspringt die eigene und alle abgestorbenen Pflanzen.
            before=Math.Min(before,Vector2.DistanceSquared(origin,points[i]));  // ↳ Merkt den stärksten bisherigen Kontakt.
            float d=Vector2.DistanceSquared(goal,points[i]);  // ↳ Berechnet den Abstand zum geplanten Ort.
            if(d<after){after=d;nearest=i;}  // ↳ Merkt die Nummer des am stärksten betroffenen Nachbarn.
        }  // ↳ Ende der Nachbarsuche.
        return new(nearest,SharedVolume(before,today),SharedVolume(after,today),SharedVolume(after,mature),today,mature,  // ↳ Liefert die drei Vergleichswerte ohne Änderung am Spielstand.
            !tile.Ready&&NutrientShortage(tile,Planting.For(tile)));  // ↳ Die Anzeige verwendet denselben Mangel wie die Nachtberechnung.
    }  // ↳ Ende der Vorschau.
    public PlantOffset? MoreRoom(Tile tile,int index,PlantOffset start){  // ↳ Sucht nur auf Wunsch nach einem nahen freien Platz, ohne ihn zu belegen.
        if(By(tile.Id) is not {Kind:"bed",Owner:0} site||tile.Crop==""||tile.Ready||Busy)return null;  // ↳ Nur eigene wachsende Freilandkulturen lassen sich versetzen.
        var layout=Planting.For(tile);  // ↳ Übernimmt den Mindestabstand der tatsächlichen Saatdichte.
        if((uint)index>=layout.Plants||Specimen(tile,index).Dead)return null;  // ↳ Für eine fehlende oder tote Pflanze gibt es keinen neuen Platz.
        var points=PlantPlaces(tile);  // ↳ Alle anderen Wurzeln bleiben beim Suchen unverändert.
        var data=History(tile)?.Shoots;  // ↳ Unterscheidet zwischen belegten und lebenden Plätzen.
        int span=RootDiameters(tile).Mature,min=Clearance(layout);  // ↳ Ziel ist Platz bis zur Reife, die Untergrenze bleibt verbindlich.
        var anchor=start.Metres;  // ↳ Die Suche beginnt am Kreuz auf der Karte.
        float reach=(3*span+1)/100f;  // ↳ Zwei Durchmesser Suchweg plus einer für den Kontakt samt Rundung.
        var nearby=Enumerable.Range(0,points.Length).Where(i=>i!=index&&Vector2.DistanceSquared(points[i],anchor)<=reach*reach).ToArray();  // ↳ Entfernt weit entfernte Plätze vor dem Prüfen der einzelnen Ziele.
        float Gap(Vector2 goal){  // ↳ Bewertet zulässige Positionen nach ihrem kleinsten Abstand zu lebenden Wurzeln.
            float free=span*span;  // ↳ Weiter als bis zur vollen Wurzelbreite muss das Ziel nicht entfernt sein.
            foreach(int i in nearby){  // ↳ Auch tote Pflanzen belegen ihren Platz bis zum Abräumen.
                float squared=Vector2.DistanceSquared(points[i],goal)*10000;  // ↳ Rechnet die Quadrate in Zentimeter um.
                if(squared+.001f<min*min)return -1;  // ↳ Verwendet dieselbe Rundungsgrenze wie die Übernahme.
                if(data==null||!Shoot.Read(data,i).Dead)free=Math.Min(free,squared);  // ↳ Nur lebende Wurzeln beanspruchen Nährstoffe.
            }  // ↳ Ende der Abstandsprüfung.
            return free;  // ↳ Liefert den kleinsten freien Abstand im Quadrat.
        }  // ↳ Ende der Platzbewertung.
        float best=InsidePlot(site,anchor)?Gap(anchor):-1;  // ↳ Verbessert den gewählten Platz oder sucht einen zulässigen Ersatz.
        PlantOffset? choice=null;  // ↳ Ohne Verbesserung bleibt der Entwurf stehen.
        for(int radius=2;radius<=2*span&&best<span*span;radius+=2){  // ↳ Beginnt mit kurzen Wegen und sucht höchstens zwei Wurzelbreiten weit.
            for(int step=0;step<24;step++){  // ↳ Prüft je Ring 24 Richtungen in fester Reihenfolge.
                float angle=step*MathF.PI/12;  // ↳ Verteilt die Prüfpunkte in Schritten von 15 Grad.
                var offset=PlantOffset.At(anchor+new Vector2(MathF.Cos(angle),MathF.Sin(angle))*(radius*.01f));  // ↳ Rundet vor allen Prüfungen auf einen übernehmbaren Zentimeterplatz.
                if(offset==PlantOffset.At(points[index])||!InsidePlot(site,offset.Metres))continue;  // ↳ Lässt die Ausgangsposition, Ränder und ausgesparte Wiesen frei.
                float gap=Gap(offset.Metres);  // ↳ Misst erst am tatsächlich einstellbaren Ziel.
                if(gap<=best+.001f)continue;  // ↳ Bei Gleichstand bleibt die kürzere Verschiebung erhalten.
                choice=offset;best=gap;  // ↳ Hält den besten zulässigen Vorschlag fest.
                if(best>=span*span)break;  // ↳ Die Wurzeln hätten bis zur Reife Platz.
            }  // ↳ Ende eines Suchrings.
        }  // ↳ Ende der Suche in der Nähe.
        return choice is {} found&&ReviewPlace(tile.Id,index,found).OK?choice:null;  // ↳ Die abschließende Prüfung verwendet alle Regeln der manuellen Platzwahl.
    }  // ↳ Ende des Vorschlags.
    int[] RootPressure(Tile tile,byte[] data){  // ↳ Ermittelt bei Nährstoffmangel den zusätzlichen Druck je Pflanze vor der Nacht.
        int span=RootDiameters(tile).Today;  // ↳ Ein Suchfeld ist genau einen heutigen Durchmesser breit.
        var points=PlantPlaces(tile);  // ↳ Berücksichtigt gedrehte Reihen, Pinselumrisse und einzeln verschobene Pflanzen.
        int[] stress=new int[points.Length];  // ↳ Beginnt an jedem Ort ohne Zusatzlast.
        Dictionary<(int,int),List<int>> cells=[];  // ↳ Begrenzt die Arbeit bei großen Beeten auf nahe Nachbarn.
        for(int i=0;i<points.Length;i++){  // ↳ Trägt jede lebende Pflanze erst nach dem Vergleich ein.
            if(Shoot.Read(data,i).Dead)continue;  // ↳ Abgestorbene Wurzeln werden nur über die Zersetzung abgerechnet.
            var (x,z)=Bucket(points[i],span);  // ↳ Die acht angrenzenden Felder decken auch Kontakte an Zellgrenzen ab.
            for(int j=z-1;j<=z+1;j++)for(int k=x-1;k<=x+1;k++){  // ↳ Sucht alle bereits eingetragenen Kandidaten im Umkreis.
                if(!cells.TryGetValue((k,j),out var neighbours))continue;  // ↳ Leere Suchfelder überspringen.
                foreach(int n in neighbours){  // ↳ Jedes Paar wirkt in beiden Richtungen genau einmal.
                    int share=SharedVolume(Vector2.DistanceSquared(points[i],points[n]),span);  // ↳ Die Vorschau und die Nacht verwenden dasselbe Volumen.
                    int extra=share==0?0:Math.Max(1,(share*16+50)/100);  // ↳ Eine sichtbare Überschneidung zählt bei Mangel mit einem bis 16 Druckpunkten.
                    stress[i]=Math.Max(stress[i],extra);  // ↳ Nur der stärkste Kontakt zählt, damit sich Überschneidungen nicht mehrfach addieren.
                    stress[n]=Math.Max(stress[n],extra);  // ↳ Der Nachbar erhält denselben Anteil, sofern sein bisheriger Kontakt kleiner war.
                }  // ↳ Ende des Paarvergleichs.
            }  // ↳ Ende der Suche in angrenzenden Feldern.
            if(!cells.TryGetValue((x,z),out var list))cells[(x,z)]=list=[];  // ↳ Eröffnet bei Bedarf das eigene Suchfeld.
            list.Add(i);  // ↳ Folgende Pflanzen finden diese Wurzel über ihre Nummer.
        }  // ↳ Ende der Momentaufnahme vor dem Wachstum.
        return stress;  // ↳ Ändert weder Vorräte noch gespeicherte Pflanzplätze.
    }  // ↳ Ende der Nachtberechnung.
}  // ↳ Ende der Regeln für den Wurzelraum.
