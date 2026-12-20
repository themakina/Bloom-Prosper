namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Die Sammlerinnen leben im Hofzustand. Sichtweite, Bildrate und Grafikeinstellungen
// ändern weder ihre Ziele noch die Wirkung auf ein blühendes Beet.
public readonly record struct WildBee(Cell Nest,int Days,int Food,int Brood)  // ↳ Hält Nistplatz, aktive Tage, Futter und Stand der Brut eines Tieres fest.
{  // ↳ Beginn von WildBees
    internal bool Valid=>Nest.Inside&&Days is >=0 and <=24&&Food is >=1 and <=6&&Brood is >=0 and <=3;  // ↳ Beschränkt die Werte auf erreichbare Altersstufen und Vorräte.
}  // ↳ Ende von WildBees
public readonly record struct BeeVisit(Cell Nest,Cell Flower,int Bed);  // ↳ Verknüpft einen Nistplatz mit einer Wiesenblüte oder einem konkreten Beet.

public sealed partial class Valley  // ↳ Ergänzt WildBees um public sealed partial class Valley
{  // ↳ Beginn von WildBees
    internal const int BeeLimit=24;  // ↳ Begrenzt den Bestand im Tal unabhängig von der Darstellungsstufe.
    static int Distance2(Cell a,Cell b)=>(a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z);  // ↳ Definiert die Aktion Distance2.
    static readonly WildBee[] Pioneers=[new(new(-4,-2),0,4,0),new(new(3,-2),0,4,0),new(new(-3,4),0,4,0),new(new(4,4),0,4,0)];  // ↳ Startet auch ältere Höfe ohne gespeicherten Bestand mit vier Sammlerinnen.
    IReadOnlyList<WildBee> Residents=>Diary.Nature?.Bees is {} bees?bees:Pioneers;  // ↳ Liest einen bestehenden Bestand ohne ihn beim Betrachten neu anzulegen.
    public int BeeCount=>Residents.Count;  // ↳ Zeigt aktive und ruhende Tiere am Hof zusammen.
    public bool FlyingDay=>F.Season!=3&&F.Weather is "sun" or "cloud";  // ↳ Verhindert Besuche bei Niederschlag und in der Winterruhe.
    bool Blooming(Cell c)=>c.Inside&&Land(c)?.Owner==0&&Climate.OpenGround(c)&&FloraAt(c) is {Flowers:>=60,Height:>=40};  // ↳ Prüft Boden, Blüten und Wuchshöhe vor der Wahl eines Flugziels.
    bool Shelter(Cell c)=>Blooming(c)&&FloraAt(c) is {Tracks:<90,Compaction:<90};  // ↳ Schließt verfestigte und stark betretene Stellen als Nistplatz aus.
    static IEnumerable<Cell> Nearby(Cell c,int reach){  // ↳ Beschränkt die Nachbarsuche auf einen Kreis um das Nest.
        for(int z=-reach;z<=reach;z++)for(int x=-reach;x<=reach;x++)  // ↳ Steuert die Schleife mit int z=-reach;z<=reach;z++)for(int…
            if(x*x+z*z<=reach*reach)yield return c.Offset(x,z);  // ↳ Prüft die Bedingung (x*x+z*z<=reach*reach)yield return…
    }  // ↳ Ende von Nearby

    // Gehe je Tier den kürzesten Weg zur Blüte. Teile die Tiere zwischen
    // benachbarten Beeten auf. Auf der Wiese zählt der erhaltene Blütenstand.
    public IReadOnlyList<BeeVisit> BeeFlights(){  // ↳ Wählt die Tagesziele ohne Änderungen am Hofzustand.
        if(!FlyingDay||BeeCount==0)return [];  // ↳ Prüft die Bedingung (!FlyingDay||BeeCount==0)return [];
        bool spring=F.Season==0&&Nature.Spread>=2;  // ↳ Dieselbe Trachtregel gilt für alle Sammlerinnen dieses Tages.
        List<(Cell Cell,int Id)> crops=[];  // ↳ Sammelt offene Blüten mit der zugehörigen Beetnummer.
        foreach(var tile in F.Tiles){  // ↳ Steuert die Schleife mit var tile in F.Tiles)
            if(tile.Crop==""||tile.Ready||tile.Age*2<tile.Definition.Days||By(tile.Id) is not {Kind:"bed"} bed||  // ↳ Prüft die Bedingung (tile.Crop==""||tile.Ready||tile.Age*2<tile.Defi…
               !PlantRange.For(Atlas.Profiles[tile.Crop]).Flowers)continue;  // ↳ Ergänzt Nearby um !PlantRange.For(Atlas.Profiles[tile.…
            var p=CentreOf(bed);  // ↳ Ermittelt p für Nearby.
            if(!bed.Has(p))p=bed.Cells().First();  // ↳ Findet auch bei konkaven Beeten ein Ziel innerhalb der echten Kontur.
            crops.Add((p,bed.Id));  // ↳ Ruft crops.Add auf.
        }  // ↳ Ende von Nearby
        List<BeeVisit> visits=[];  // ↳ Ergänzt Nearby um List<BeeVisit> visits=[];
        foreach(var bee in Residents){  // ↳ Steuert die Schleife mit var bee in Residents)
            Cell nest=bee.Nest;  // ↳ Ergänzt Nearby um Cell nest=bee.Nest;
            Cell? choice=null;  // ↳ Ergänzt Nearby um Cell? choice=null;
            int id=0,best=1000;  // ↳ Setzt id auf 0,best=1000;
            foreach(var (cell,bed) in crops){  // ↳ Steuert die Schleife mit var (cell,bed) in crops)
                int distance=Distance2(nest,cell);  // ↳ Setzt distance auf Distance2(nest,cell);
                if(distance>64)continue;  // ↳ Prüft die Bedingung (distance>64)continue;
                int score=distance+visits.Count(v=>v.Bed==bed)*30;  // ↳ Lenkt weitere Sammlerinnen zu weniger besuchten Beeten.
                if(score>=best||score>=90)continue;  // ↳ Begrenzt Besuche durch Entfernung und frühe Belegung auf höchstens drei je Beet.
                best=score;choice=cell;id=bed;  // ↳ Setzt best auf score;choice=cell;id=bed;
            }  // ↳ Ende von Nearby
            if(choice==null){  // ↳ Prüft die Bedingung (choice==null)
                foreach(var c in Nearby(nest,4)){  // ↳ Steuert die Schleife mit var c in Nearby(nest,4))
                    bool early=spring&&DandelionAt(c)&&Diary.Nature?.Land?.Dandelions?[c.Index]!=2;  // ↳ Frühtracht vor dem allgemeinen Blühbeginn, aber kein Nektar aus Samenständen.
                    if(!early&&!Blooming(c))continue;  // ↳ Ohne frühe Tracht ist die normale Blütengrenze erforderlich.
                    int score=Distance2(nest,c)*3-FloraAt(c).Flowers/3-(early?9:0);  // ↳ Gewichtet den kürzeren Anflug und das örtliche Blütenangebot.
                    if(score>=best)continue;  // ↳ Prüft die Bedingung (score>=best)continue;
                    best=score;choice=c;  // ↳ Setzt best auf score;choice=c;
                }  // ↳ Ende von Nearby
            }  // ↳ Ende von Nearby
            if(choice is Cell target)visits.Add(new(nest,target,id));  // ↳ Prüft die Bedingung (choice is Cell…
        }  // ↳ Ende von Nearby
        return visits.AsReadOnly();  // ↳ Liefert visits.AsReadOnly()
    }  // ↳ Ende von Nearby

    public int BeeBonus(int bed)=>Math.Min(9,BeeFlights().Count(v=>v.Bed==bed)*3);  // ↳ Zählt drei Punkte je Besuch bis zu neun Punkten am selben Beet.
    public int NestCount(IEnumerable<Cell> cells){  // ↳ Vergleicht eine geplante Mähfläche mit den aktuellen Nistplätzen.
        var field=cells.ToHashSet();  // ↳ Ermittelt field für NestCount.
        return Residents.Count(bee=>field.Contains(bee.Nest));  // ↳ Liefert Residents.Count(bee=>field.Contains(bee.Nest))
    }  // ↳ Ende von NestCount

    // Ein Blühsaum bietet zugleich Nahrung und Nistplätze. Im Winter ruhen die
    // Tiere. Eine freie blühende Stelle kann später erneut besiedelt werden.
    void SettleBees(){  // ↳ Aktualisiert den Bestand einmal je aktivem Tag, unabhängig vom Spielen der Animation.
        if(F.Season==3)return;  // ↳ Prüft die Bedingung (F.Season==3)return;
        var bees=Residents;  // ↳ Ermittelt bees für SettleBees.
        var fed=BeeFlights().Select(v=>v.Nest).ToHashSet();  // ↳ Merkt, welche Tiere auf der Wiese oder am Beet Nahrung gefunden haben.
        List<WildBee> next=[];  // ↳ Ergänzt SettleBees um List<WildBee> next=[];
        HashSet<Cell> busy=[];  // ↳ Ergänzt SettleBees um HashSet<Cell> busy=[];
        List<Cell> young=[];  // ↳ Ergänzt SettleBees um List<Cell> young=[];
        Cell? Room(Cell at,int reach){  // ↳ Sucht einen freien geschützten Platz in der Nähe des bisherigen Nests.
            foreach(var c in Nearby(at,reach).OrderBy(c=>Distance2(at,c)))  // ↳ Steuert die Schleife mit var c in…
                if(Shelter(c)&&busy.Add(c))return c;  // ↳ Prüft die Bedingung (Shelter(c)&&busy.Add(c))return c;
            return null;  // ↳ Liefert null
        }  // ↳ Ende von Room
        foreach(var bee in bees){  // ↳ Steuert die Schleife mit var bee in bees)
            bool food=fed.Contains(bee.Nest);  // ↳ Setzt food auf fed.Contains(bee.Nest);
            int reserve=Math.Min(6,bee.Food+(food?1:-1));  // ↳ Füllt nach einem Besuch den Vorrat auf oder verbraucht eine Einheit.
            if(reserve<=0||bee.Days>=24)continue;  // ↳ Prüft die Bedingung (reserve<=0||bee.Days>=24)continue;
            Cell? home=Room(bee.Nest,3);  // ↳ Ergänzt Room um Cell? home=Room(bee.Nest,3);
            if(home is not Cell nest)continue;  // ↳ Prüft die Bedingung (home is not Cell nest)continue;
            int brood=food?bee.Brood+1:Math.Max(0,bee.Brood-1);  // ↳ Entwickelt Nachwuchs an Futtertagen und verzögert ihn an Tagen ohne Nahrung.
            if(brood>=4){  // ↳ Prüft die Bedingung (brood>=4)
                young.Add(nest);brood=0;  // ↳ Ruft young.Add auf.
            }  // ↳ Ende von Room
            next.Add(new(nest,bee.Days+1,reserve,brood));  // ↳ Ruft next.Add auf.
        }  // ↳ Ende von Room
        foreach(var at in young){  // ↳ Steuert die Schleife mit var at in young)
            if(next.Count>=BeeLimit)break;  // ↳ Prüft die Bedingung (next.Count>=BeeLimit)break;
            if(Room(at,4) is Cell nest)next.Add(new(nest,0,3,0));  // ↳ Prüft die Bedingung (Room(at,4) is Cell…
        }  // ↳ Ende von Room
        if(next.Count==0&&FlyingDay){  // ↳ Erlaubt Wiederbesiedlung auf einer erholten Wiese innerhalb des eigenen Landes.
            foreach(var parcel in S.Land.Where(p=>p.Owner==0)){  // ↳ Steuert die Schleife mit var parcel in S.Land.Where(p=>p.Owner==0))
                Cell centre=new(parcel.Key.X*24,parcel.Key.Z*24);  // ↳ Ergänzt Room um Cell…
                if(Room(centre,17) is not Cell nest)continue;  // ↳ Prüft die Bedingung (Room(centre,17) is not Cell nest)continue;
                next.Add(new(nest,0,3,0));break;  // ↳ Ruft next.Add auf.
            }  // ↳ Ende von Room
        }  // ↳ Ende von Room
        EnvironmentBook().Bees=next;  // ↳ Ruft EnvironmentBook auf.
    }  // ↳ Ende von Room
}  // ↳ Ende von Room
