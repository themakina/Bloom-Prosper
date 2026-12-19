using System.Collections.ObjectModel;
namespace Tal;

public sealed record QuarterHome(int Index,Site Site,Address Address,string Name);  // ↳ Ortsansicht und Wege teilen dieselbe Haustür, getrennt vom Besitz und den vier Handelskunden.

public sealed partial class Valley
{
    static readonly string[] neighbours=["Enno","Rosa","Yara","Malin","Lasse","Kenan","Nora","Emil","Alva","Robin","Tom","Sofia","Karla","Ben","Jasmin","Leo"];  // ↳ Jeder Wohnplatz hat eine eigene Person mit beständigem Rufnamen.
    ReadOnlyCollection<QuarterHome>? homesByStreet;  // ↳ Nur abgeleitete Ansichten, kein zusätzlicher Speicherzustand.
    readonly Dictionary<int,IReadOnlyList<Cell>> streetWalks=[];  // ↳ Ein Weg pro Tür, unabhängig von Tempo und Kamerastand.

    public IReadOnlyList<QuarterHome> QuarterHomes(){  // ↳ Derselbe Weltstart liefert bei Wachstum alle bisherigen Adressen unverändert.
        int n=QuarterSize;  // ↳ Die Nachfrage entscheidet über die Anzahl, nie über den Ort bestehender Häuser.
        if(homesByStreet?.Count==n)return homesByStreet;  // ↳ Unveränderte Viertel erfordern keine Allokation pro Bild.
        var homes=new QuarterHome[n];  // ↳ Die ersten Parzellen liegen nahe der Zufahrt, danach wächst die Siedlung entlang der Straßen.
        var plots=Enumerable.Range(0,16).OrderBy(i=>((i%4)+(i/8))*4+(int)(Mix(S.Seed,600+i)%6)).ThenBy(i=>Mix(S.Seed,800+i)).Take(n);  // ↳ Nahe Bauplätze können je nach Startwert die Reihenfolge tauschen.
        int index=0,first=(int)(Mix(S.Seed,742)%16);  // ↳ Eine andere Reihenfolge der Einzüge ohne doppelte Bewohner.
        foreach(int plot in plots){  // ↳ Jede Parzelle liegt außerhalb des bebaubaren Hofs und der Halle.
            int row=plot/4,col=plot%4;  // ↳ Je zwei Häuserreihen teilen sich eine Erschließungsstraße.
            uint style=Mix(S.Seed,910+plot);  // ↳ Eigene Zahlenfolge, damit die bestehende Welt unverändert bleibt.
            int x=41+8*col+(int)(style%2),z=(row%2==0?15:25)+20*(row/2)+(int)(style/2%2);  // ↳ Der Garten variiert, die Front bleibt zur Straße hin offen.
            var a=Hall.World(x,z);var b=Hall.World(x+5,z+5);  // ↳ Transformiert beide gegenüberliegenden Ecken mit der gemeinsamen Ortsdrehung.
            var corner=new Cell(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z));  // ↳ Nimmt die kleinste Weltkoordinate als Gebäudeanker.
            var house=new Site(-1-plot,"house",corner,(Hall.Turn+2*(row%2))%4,1);  // ↳ Negative Ansichtskennungen gelangen nie in die Liste der Hofobjekte.
            var form=(HouseForm)(style/4%3);  // ↳ Neubauten, Klinkergiebel und sanierte Häuser verwenden die vorhandenen Ortsmodelle.
            int year=form switch{HouseForm.New=>2019,HouseForm.BrickGable=>1890,_=>1956};  // ↳ Bauzeit des Gebäudetyps und Zuzug sind getrennte Angaben.
            var address=new Address(form,(int)(style/12%5),year+(int)(style/60%8),5+plot);  // ↳ Die Hausnummern eins bis vier gehören zum Ortskern.
            homes[index]=new(index,house,address,neighbours[(first+index*7)%16]);  // ↳ Der Schritt sieben durchläuft alle sechzehn Namen genau einmal.
            index++;  // ↳ Beim nächsten Ausbau bleibt diese Zuordnung bestehen.
        }  // ↳ Ende der Adressvergabe.
        return homesByStreet=Array.AsReadOnly(homes);  // ↳ Die Anzeige darf keine Adressen umsortieren.
    }  // ↳ Ende der Ortsansicht.

    public IReadOnlyList<Cell> QuarterRoute(int index){  // ↳ Führt von der Haustür zur begehbaren Südseite des Fachmarktvorplatzes.
        if((uint)index>=QuarterSize)throw new ArgumentOutOfRangeException(nameof(index));  // ↳ Keine Wege zu noch unbebauten Parzellen.
        if(streetWalks.TryGetValue(index,out var route))return route;  // ↳ Weitere Ausflüge nutzen dieselbe Erschließung.
        var door=Hall.Local(QuarterHomes()[index].Site.Door);  // ↳ Die Straße entsteht in den Koordinaten der Halle.
        int x=door.X,z=door.Z;var walk=new List<Cell>{Hall.World(x,z)};  // ↳ Die erste Position ist immer die Haustür.
        void ToRow(int end){  // ↳ Geht ohne diagonale Abkürzungen durch Vorgärten.
            while(z!=end){z+=Math.Sign(end-z);walk.Add(Hall.World(x,z));}  // ↳ Zellen lückenlos und nur einmal aufnehmen.
        }  // ↳ Ende des geraden Abschnitts.
        int street=z<32?22:42;ToRow(z>street?street+1:street);  // ↳ Von der richtigen Straßenseite auf die Querstraße treten.
        while(x>39)walk.Add(Hall.World(--x,z));  // ↳ Die Querstraße führt zur Marktallee.
        ToRow(13);  // ↳ Ab diesem Punkt übernimmt das normale Wegnetz des Fachmarkts.
        return streetWalks[index]=walk.AsReadOnly();  // ↳ Für den Heimweg dieselben Zellen rückwärts durchlaufen.
    }  // ↳ Ende des Anschlusswegs.
}
