namespace Tal;  // ↳ Ordnet den Aufbau der Termine dem Tal zu.

// BP-088.01 · Aufbau eines Termins im Bild. Feste schmücken den Dorfplatz mit Girlanden zwischen den Dorflaternen und
// einem Mittelstück (Maibaum, Erntekrone oder Tanne), der Markttag stellt kleine Marktstände auf, der Wanderhändler
// parkt seinen Planwagen am Gasthof. Der Kern wählt die Stellplätze, damit Wege, Türen und die Plätze der Haushalte
// frei bleiben und eine Probe das ohne Bild prüfen kann. Der Aufbau ist reine Darstellung: Er sperrt keine Wege,
// belegt keine Zellen und ändert keinen Spielstand. Gleiche Höfe zeigen denselben Aufbau, ohne Zufall.
// BP-088.07 · Ein großes Fest stellt neben das Mittelstück eine Festtafel mit Bänken, ein stilles Fest hängt keine
// Girlanden auf.

// Ein Teil des Aufbaus: Art ("mast", "tafel", "stand" oder "wagen"), Mitte in Weltmetern und Blickrichtung in Grad wie bei
// Bauten (0 = +Z, 90 = −X, 180 = −Z, 270 = +X). Der Stand blickt zum Weg, der Wagen mit der offenen Seite zur Kundschaft.
public readonly record struct EventProp(string Kind,double X,double Z,int Degrees);  // ↳ Unveränderlicher Stellplatz.

public sealed partial class Valley  // ↳ Ergänzt das Tal um den Aufbau der Termine.
{  // ↳ Beginn von Valley
    // Abstände in Metern: Bäume, Laternen und Girlanden halten Krone, Mast und Markisen frei.
    internal const double StageTree=3,StageLantern=2,StageGarland=1.2,StageHouse=1.7,StallTree=1.5,StallGarland=1;  // ↳ Feste Mindestabstände, auch für die Kernprobe.
    internal const double TableTree=2,TableLantern=1.5,TableMast=2.5;  // ↳ Abstände der Festtafel zu Kronen, Masten und Mittelstück (BP-088.07).

    // Girlanden eines Termins auf dem Dorfplatz: Paare benachbarter Dorflaternen, der Reihe nach entlang der Front des
    // Fachmarkts. Termine am Gasthof, stille Feste und Höfe ohne Dorfleben haben keine.
    public IReadOnlyList<(Site From,Site To)> EventGarlands(ValleyEventDate e)=>  // ↳ Laternenpaare von links nach rechts.
        !VillageLife||e.Spec.Place!="square"||e.Spec.Form=="still"?[]:SquareGarlands();  // ↳ Nur der Dorfplatz wird geschmückt, ein stilles Fest ohne Girlanden (BP-088.07).
    // Laternenpaare am Dorfplatz unabhängig vom Termin. Das Mittelstück hält von ihnen in jeder Form Abstand, so steht es
    // auch beim stillen Fest am gewohnten Platz. Die Lichterketten der Dorfprojekte (BP-088.05) hängen an denselben Paaren.
    IReadOnlyList<(Site From,Site To)> SquareGarlands(){  // ↳ Paare benachbarter Dorflaternen.
        var lamps=S.Sites.Where(s=>s.Owner==1&&s.Kind=="lantern").OrderBy(s=>Frame(Centre,s.At).Along).ThenBy(s=>s.Id).ToArray();  // ↳ Dorflaternen nach ihrer Lage an der Front.
        var pairs=new List<(Site,Site)>();  // ↳ Gefundene Paare.
        for(int i=1;i<lamps.Length;i++)  // ↳ Je zwei benachbarte Laternen.
            if(Math.Sqrt(Square(lamps[i].X-lamps[i-1].X)+Square(lamps[i].Z-lamps[i-1].Z))<=14)pairs.Add((lamps[i-1],lamps[i]));  // ↳ Höchstens 14 Meter Spannweite.
        return pairs;  // ↳ Paare für das Bild.
    }  // ↳ Ende von SquareGarlands

    // Stellplätze eines Termins. Feste bekommen ein Mittelstück in einem Pflanzbeet des Platzes, große Feste dazu eine
    // Festtafel, der Markttag bis zu drei Stände auf Rasen neben einem Weg, der Wanderhändler einen Wagen auf drei
    // Rasenzellen vor dem Gasthof. Stehen die Markthütten des Dorfprojekts (BP-088.05), verkaufen sie am Markttag an
    // Stelle der Stände, und die Festtafel hält Abstand von ihnen.
    public IReadOnlyList<EventProp> EventStage(ValleyEventDate e){  // ↳ Leer ohne Dorfleben oder ohne passenden Platz.
        if(!VillageLife)return [];  // ↳ Alte Höfe ohne Dorfplatz.
        var anchor=EventSite(e);  // ↳ Fachmarkt oder Gasthof.
        var sites=new Dictionary<Cell,Site>();  // ↳ Belegte Zellen mit ihrem Bau.
        foreach(var s in S.Sites)foreach(var c in s.Cells())sites.TryAdd(c,s);  // ↳ Erster Bau je Zelle.
        var blocked=StageBlocked(anchor);  // ↳ Türen und Plätze der Haushalte.
        if(e.Spec.Fixed){  // ↳ Jahreszeitenfest.
            var mast=Mast(sites,blocked,SquareGarlands());  // ↳ Mittelstück eines Festes, in jeder Form am selben Platz.
            if(e.Spec.Form!="gross")return mast;  // ↳ Nur ein großes Fest deckt dazu die Festtafel (BP-088.07).
            foreach(var hut in ProjectProps().Where(p=>p.Kind=="huette"))  // ↳ Stehen die Markthütten des Dorfprojekts (BP-088.05), …
                foreach(var c in CellsNear(hut.X,hut.Z,1.5))blocked.Add(c);  // ↳ … bleiben ihre Zellen und die Nachbarn frei, die Tafel rückt weiter oder entfällt.
            return [..mast,..Table(sites,blocked,mast)];  // ↳ Mittelstück und Festtafel.
        }  // ↳ Ende von Bedingung e.Spec.Fixed
        return e.Key switch{  // ↳ Wählbare Termine nach Art.
            "markttag"=>ProjectOpened("marktdach")?[]:Stalls(anchor,sites,blocked,EventGarlands(e)),  // ↳ Marktstände, nach dem Dorfprojekt verkaufen die Markthütten an ihrer Stelle (BP-088.05).
            "haendler"=>Wagon(anchor,sites,blocked),  // ↳ Planwagen.
            _=>[]  // ↳ Unbekannte Arten zeigen nichts.
        };  // ↳ Ende der Auswahl
    }  // ↳ Ende von EventStage

    // Lage einer Zelle in den Achsen eines Baus: Along quer zur Tür, Forward von der Tür weg. Umkehrung von Outside.
    static (int Along,int Forward) Frame(Site b,Cell c){  // ↳ Rechnet Weltzellen in die Achsen des Baus.
        int along=c.X-b.Door.X,forward=c.Z-b.Door.Z;  // ↳ Versatz zur Tür.
        for(int i=0;i<b.Dir;i++)(along,forward)=(forward,-along);  // ↳ Dreht Dir-mal zurück.
        return (along,forward);  // ↳ Achsen des Baus.
    }  // ↳ Ende von Frame
    static double Square(double x)=>x*x;  // ↳ Quadrat für Abstände.
    static double Gap(double x,double z,Cell c)=>Math.Sqrt(Square(x-c.X-.5)+Square(z-c.Z-.5));  // ↳ Abstand eines Punkts zur Mitte einer Zelle.
    static double Gap(double x,double z,(Site From,Site To) g){  // ↳ Abstand eines Punkts zu einer Girlande im Grundriss.
        double ax=g.From.X,az=g.From.Z,dx=g.To.X-ax,dz=g.To.Z-az;  // ↳ Strecke zwischen den Laternen.
        double t=Math.Clamp(((x-ax)*dx+(z-az)*dz)/(dx*dx+dz*dz),0,1);  // ↳ Nächster Punkt auf der Strecke.
        return Math.Sqrt(Square(x-ax-t*dx)+Square(z-az-t*dz));  // ↳ Abstand zu diesem Punkt.
    }  // ↳ Ende von Gap
    double Nearest(double x,double z,Func<Site,bool> kind)=>  // ↳ Kleinster Abstand zu den Zellen bestimmter Bauten.
        S.Sites.Where(kind).SelectMany(s=>s.Cells()).Select(c=>Gap(x,z,c)).DefaultIfEmpty(double.MaxValue).Min();  // ↳ Unendlich, falls keiner da ist.
    static bool Tree(Site s)=>s.Kind is "wood" or "apple";  // ↳ Bäume mit Krone.
    static bool Lantern(Site s)=>s.Kind is "lantern" or "lamp";  // ↳ Laternen mit Mast.
    static bool Building(Site s)=>s.Solid&&(s.W>1||s.D>1)&&!Tree(s);  // ↳ Gebäude mit Wänden.

    // Zellen, die der Aufbau frei lässt: jede Tür eines Baus samt Nachbarn und alle Plätze, die ein Termin den
    // Haushalten am Ort anbietet (FestiveOffers), auch wenn ein Haushalt heute einen anderen bekommt.
    HashSet<Cell> StageBlocked(Site anchor){  // ↳ Gesperrte Zellen für Stände und Wagen.
        var blocked=new HashSet<Cell>();  // ↳ Gesammelte Zellen.
        foreach(var s in S.Sites.Where(s=>s.Solid&&(s.W>1||s.D>1))){  // ↳ Gebäude mit Tür.
            var d=s.Door;blocked.Add(d);  // ↳ Die Tür selbst.
            blocked.Add(d.Offset(1,0));blocked.Add(d.Offset(-1,0));blocked.Add(d.Offset(0,1));blocked.Add(d.Offset(0,-1));  // ↳ Zugang von allen Seiten.
        }  // ↳ Ende von Schleife über Gebäude
        for(int i=0;i<4;i++)blocked.UnionWith(FestiveOffers(anchor,i));  // ↳ Jeder Platz, den ein Termin den vier Haushalten anbietet.
        return blocked;  // ↳ Freizuhaltende Zellen.
    }  // ↳ Ende von StageBlocked

    // Mittelstück eines Festes: ein Pflanzbeet des Dorfplatzes möglichst nah an der Straßenmitte vor dem Fachmarkt,
    // fern von Baumkronen, Laternen, Wänden und Girlanden. Ohne passendes Beet ein freier Rasenplatz, sonst nichts. Die
    // Vorderseite zeigt zur Straße, dort stehen bei der Erntekrone Strohballen und Kürbisse.
    IReadOnlyList<EventProp> Mast(Dictionary<Cell,Site> sites,HashSet<Cell> blocked,IReadOnlyList<(Site From,Site To)> garlands){  // ↳ Höchstens ein Mittelstück.
        foreach(bool bed in new[]{true,false}){  // ↳ Erst Beete, dann Rasen.
            EventProp? best=null;double score=double.MaxValue;  // ↳ Bester Platz bisher.
            for(int forward=-3;forward<=5;forward++)for(int along=-9;along<=9;along++){  // ↳ Fenster um den Platz.
                var c=Outside(Centre,along,forward);  // ↳ Zelle in den Achsen des Fachmarkts.
                if(!c.Inside||blocked.Contains(c))continue;  // ↳ Nur freie Zellen im Tal.
                var here=sites.GetValueOrDefault(c);  // ↳ Bau an der Zelle.
                if(bed?here is not {Kind:"border",Owner:1}:here!=null||!Map.Free(c))continue;  // ↳ Beet des Dorfs oder freier Rasen.
                double x=c.X+.5,z=c.Z+.5;  // ↳ Mitte der Zelle.
                if(Nearest(x,z,Tree)<StageTree||Nearest(x,z,Lantern)<StageLantern||Nearest(x,z,Building)<StageHouse)continue;  // ↳ Abstand zu Kronen, Masten und Wänden.
                if(garlands.Any(g=>Gap(x,z,g)<StageGarland))continue;  // ↳ Nicht unter einer Girlande.
                double near=Square(along)+Square(forward-2.5);  // ↳ Nähe zur Straßenmitte vor der Tür.
                int facing=forward>2?(Centre.Dir*90+180)%360:Centre.Dir*90;  // ↳ Vorderseite zur Straße vor dem Fachmarkt.
                if(near<score){score=near;best=new("mast",x,z,facing);}  // ↳ Erster Platz bei Gleichstand bleibt.
            }  // ↳ Ende von Schleife über das Fenster
            if(best is {} found)return [found];  // ↳ Ein Mittelstück.
        }  // ↳ Ende von Schleife über Beet und Rasen
        return [];  // ↳ Kein Platz frei.
    }  // ↳ Ende von Mast

    // BP-088.07 · Festtafel eines großen Fests: sechs freie Rasenzellen, drei entlang der Front des Fachmarkts und zwei in
    // die Tiefe, ohne Weg, Tür oder Platz eines Haushalts, fern von Baumkronen und Laternen und mindestens TableMast Meter
    // vom Mittelstück, unter allen solchen Plätzen der nächste daran. Die Tafel liegt längs zur Front, die Bänke stehen
    // auf beiden Seiten. Ohne freien Platz entfällt sie.
    IReadOnlyList<EventProp> Table(Dictionary<Cell,Site> sites,HashSet<Cell> blocked,IReadOnlyList<EventProp> mast){  // ↳ Höchstens eine Tafel.
        bool Lawn(Cell c)=>c.Inside&&!blocked.Contains(c)&&!sites.ContainsKey(c)&&Map.Free(c);  // ↳ Freier Rasen.
        EventProp? best=null;double score=double.MaxValue;  // ↳ Bester Platz bisher.
        for(int forward=-3;forward<=5;forward++)for(int along=-10;along<=8;along++){  // ↳ Fenster um den Platz.
            var cells=new Cell[6];  // ↳ Drei Zellen längs, zwei in die Tiefe.
            for(int i=0;i<6;i++)cells[i]=Outside(Centre,along+i%3,forward+i/3);  // ↳ Zellen in den Achsen des Fachmarkts.
            if(!cells.All(Lawn))continue;  // ↳ Nur freier Rasen.
            double x=cells.Average(c=>c.X+.5),z=cells.Average(c=>c.Z+.5);  // ↳ Mitte der sechs Zellen.
            if(Nearest(x,z,Tree)<TableTree||Nearest(x,z,Lantern)<TableLantern)continue;  // ↳ Abstand zu Kronen und Masten.
            double far=mast.Count>0?Math.Sqrt(Square(x-mast[0].X)+Square(z-mast[0].Z)):TableMast;  // ↳ Abstand zum Mittelstück.
            if(far<TableMast)continue;  // ↳ Platz um das Mittelstück frei.
            if(far<score){score=far;best=new("tafel",x,z,Centre.Dir*90);}  // ↳ Erster Platz bei Gleichstand bleibt, längs zur Front.
        }  // ↳ Ende von Schleife über das Fenster
        return best is {} table?[table]:[];  // ↳ Eine Tafel oder keine.
    }  // ↳ Ende von Table

    // Marktstände: bis zu drei Rasenzellen am Dorfplatz mit einem Weg als Nachbarn, dem der Stand zugewandt ist,
    // nächstgelegene zuerst. Bäume, Girlanden, Türen und die Plätze der Haushalte bleiben frei.
    IReadOnlyList<EventProp> Stalls(Site anchor,Dictionary<Cell,Site> sites,HashSet<Cell> blocked,IReadOnlyList<(Site From,Site To)> garlands)=>  // ↳ Stände nach Nähe zum Fachmarkt.
        StallPlaces(anchor,sites,blocked,garlands).Take(3).ToArray();  // ↳ Die drei nächsten.
    // Alle Plätze für einen Stand in der Folge der Nähe, auch für die Markthütten des Dorfprojekts (BP-088.05).
    IEnumerable<EventProp> StallPlaces(Site anchor,Dictionary<Cell,Site> sites,HashSet<Cell> blocked,IReadOnlyList<(Site From,Site To)> garlands){  // ↳ Nächster Platz zuerst.
        var found=new List<(double Near,EventProp Prop)>();  // ↳ Mögliche Stände.
        for(int forward=-3;forward<=4;forward++)for(int along=-12;along<=12;along++){  // ↳ Fenster um den Platz.
            var c=Outside(anchor,along,forward);  // ↳ Zelle in den Achsen des Fachmarkts.
            if(!c.Inside||blocked.Contains(c)||sites.ContainsKey(c)||!Map.Free(c))continue;  // ↳ Nur freier Rasen.
            double x=c.X+.5,z=c.Z+.5;  // ↳ Mitte der Zelle.
            if(Nearest(x,z,Tree)<StallTree||Nearest(x,z,Lantern)<StallTree||garlands.Any(g=>Gap(x,z,g)<StallGarland))continue;  // ↳ Markise frei von Kronen, Masten und Girlanden.
            int? facing=null;  // ↳ Blickrichtung zum Weg.
            foreach(var (dx,dz,deg) in new[]{(0,1,0),(-1,0,90),(0,-1,180),(1,0,270)})  // ↳ Vier Nachbarn mit Blickrichtung.
                if(sites.GetValueOrDefault(c.Offset(dx,dz)) is {Kind:"path"}&&(facing==null||Toward(anchor,deg)))facing=deg;  // ↳ Ein Weg davor, der zum Platz zeigt, hat Vorrang.
            if(facing is int turn)found.Add((Square(along)+Square(forward),new("stand",x,z,turn)));  // ↳ Nähe zur Tür des Fachmarkts.
        }  // ↳ Ende von Schleife über das Fenster
        return found.OrderBy(f=>f.Near).Select(f=>f.Prop);  // ↳ Bei gleicher Nähe in der Folge des Fensters.
    }  // ↳ Ende von StallPlaces
    // Zeigt die Blickrichtung von der Fassade weg, also zum Platz vor dem Bau?
    static bool Toward(Site anchor,int degrees)=>degrees==anchor.Dir*90;  // ↳ Gleiche Richtung wie die Tür.

    // Planwagen: drei Rasenzellen in einer Reihe vor dem Gasthof, zwei für den Wagen, eine für die Deichsel. Die offene
    // Seite liegt quer zur Reihe. Vorrang haben Plätze, an deren offener Seite Haushalte stehen, dann die Nähe zur Tür.
    IReadOnlyList<EventProp> Wagon(Site anchor,Dictionary<Cell,Site> sites,HashSet<Cell> blocked){  // ↳ Höchstens ein Wagen.
        bool Lawn(Cell c)=>c.Inside&&!blocked.Contains(c)&&!sites.ContainsKey(c)&&Map.Free(c);  // ↳ Freier Rasen.
        var spots=new HashSet<Cell>();  // ↳ Plätze der Haushalte am Gasthof.
        for(int i=0;i<4;i++)spots.UnionWith(FestiveOffers(anchor,i));  // ↳ Dieselben Plätze wie in StageBlocked.
        double Door(double x,double z)=>Square(x-anchor.Door.X-.5)+Square(z-anchor.Door.Z-.5);  // ↳ Quadrat des Abstands zur Tür.
        EventProp? best=null;(int,double,double)? rank=null;  // ↳ Bester Platz bisher und seine Rangfolge.
        for(int forward=0;forward<=5;forward++)for(int along=-8;along<=8;along++){  // ↳ Fenster vor dem Gasthof.
            var c=Outside(anchor,along,forward);  // ↳ Erste Wagenzelle.
            foreach(var (dx,dz) in new[]{(1,0),(0,1),(-1,0),(0,-1)}){  // ↳ Reihe in jede Richtung, Deichsel am Ende.
                Cell b=c.Offset(dx,dz),shaft=c.Offset(2*dx,2*dz);  // ↳ Zweite Wagenzelle und Deichsel.
                if(!Lawn(c)||!Lawn(b)||!Lawn(shaft))continue;  // ↳ Alle drei Zellen frei.
                double x=c.X+.5+dx*.5,z=c.Z+.5+dz*.5;  // ↳ Mitte des Wagens zwischen seinen beiden Zellen.
                if(Nearest(x,z,Tree)<2||Nearest(x,z,Lantern)<1.5)continue;  // ↳ Plane frei von Kronen und Masten.
                int degrees=(-dx,-dz) switch{(1,0)=>0,(0,1)=>90,(-1,0)=>180,_=>270};  // ↳ Das lokale +X zeigt von der Deichsel weg, sie liegt bei −X.
                var (nx,nz)=degrees switch{0=>(0,1),90=>(-1,0),180=>(0,-1),_=>(1,0)};  // ↳ Offene Seite, das lokale +Z.
                var here=(-new[]{c,b}.Count(w=>spots.Contains(w.Offset(nx,nz))),Door(x,z),Door(x+nx,z+nz));  // ↳ Haushalte an der offenen Seite, Nähe, offene Seite zur Tür.
                if(rank==null||here.CompareTo(rank.Value)<0){rank=here;best=new("wagen",x,z,degrees);}  // ↳ Erster Platz bei Gleichstand bleibt.
            }  // ↳ Ende von Schleife über Richtungen
        }  // ↳ Ende von Schleife über das Fenster
        return best is {} wagon?[wagon]:[];  // ↳ Ein Wagen oder keiner.
    }  // ↳ Ende von Wagon
}  // ↳ Ende von Valley
