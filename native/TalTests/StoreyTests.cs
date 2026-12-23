using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Speicherformat des Kerns.
using System.Text.Json;  // ↳ Liest und schreibt Grundrisse wie im Spielstand.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-021.31 · Obergeschosse mit Treppen, Stufe 5 des Hausbaus (ROADMAP „Zuhause ausbauen“).
// Ohne Hof: Erdgeschoss 8 × 6 m, darüber Schlafzimmer 5 × 6 m und Bad 3 × 6 m über einer geraden Treppe. Räume je Geschoss,
// Stufen, Treppenöffnung, Antritt und Austritt, Kosten für Neubau, Aufstockung und Abbau der Treppe, Flachdach über frei
// liegender Decke, zweites Obergeschoss über einer Wendeltreppe, Wege über beide Treppen, Gründe gegen Treppen, Möbel und
// Geschosse, Zugang nur treppauf, Speicherform und ungültige Grundrisse.
// Auf dem Hof aus Seed 263: Aufstockung genau zum Voranschlag, Regen und Stufen im Wegnetz, Umzug ins Bett oben, Schlaf mit
// dem Weg bis zum Antritt, Laden im Schlaf, Baden oben mit der Zeit für die Treppe, Laden mitten im Bad, Hingehen nur im
// Erdgeschoss, verdorbene Spielstände und Abbau.
public static class StoreyTests  // ↳ Bündelt die Proben der Geschosse.
{  // ↳ Beginn von StoreyTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Geschosse · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Gang samt Folgeauftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Gang muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<80000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work
    static double Clock(Valley v)=>v.F.Day*1440+v.F.Minutes;  // ↳ Fortlaufende Spielminute für Dauer und Wirkung.
    static string Code(string id){var p=FurnitureCatalog.Find(id)!;return FurnitureCatalog.Code(p,p.Shades[0]);}  // ↳ Erste Variante eines Stücks.

    // Erdgeschoss 8 × 6 m als ein Raum mit Haustür im Süden und Fenster im Westen.
    internal static HousePlan Ground(Cell a)=>HousePlan.Empty.WithRoom(a,a.Offset(7,5))  // ↳ Gemeinsamer Entwurf für diese Probe und den Preisschutz.
        .WithOpening(new(a.X+2,a.Z+6,true),HouseOpening.Door).WithOpening(new(a.X,a.Z+2,false),HouseOpening.Window);  // ↳ Haustür und ein Fenster.
    // Gerade Treppe an der Ostseite des Raums, Antritt im Süden, darüber Schlafzimmer und Bad mit Innentür und Fenster nach Norden.
    internal static HousePlan Shell(Cell a)  // ↳ Zwei Geschosse ohne Möbel.
    {  // ↳ Beginn von Shell
        var p=Ground(a).WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out string why);Check(why=="","Treppe · "+why);  // ↳ Stufen von 4,1 bis 4,4, Antritt auf 4,5.
        return p.WithRoom(a,a.Offset(7,5),1).WithWall((a.X+5,a.Z),(a.X+5,a.Z+6),1)  // ↳ Obergeschoss über dem ganzen Erdgeschoss, Trennwand bei x = 5.
            .WithOpening(new(a.X+5,a.Z+5,false),HouseOpening.Door,1).WithOpening(new(a.X+1,a.Z,true),HouseOpening.Window,1);  // ↳ Tür ins Bad und Fenster im Schlafzimmer.
    }  // ↳ Ende von Shell
    // Doppelbett in der Nordwestecke des Schlafzimmers, Badewanne an der Nordwand des Bads, Kennungen 1 und 2.
    internal static HousePlan Furnished(Cell a)  // ↳ Wohnhaus mit Schlafplatz und Bad oben.
    {  // ↳ Beginn von Furnished
        var p=Shell(a).WithItem(Code("doppelbett"),a,0,out string bed,1).WithItem(Code("badewanne"),a.Offset(6,0),0,out string tub,1);  // ↳ Beide Stücke im Obergeschoss.
        Check(bed==""&&tub=="",$"Einrichtung oben · {bed} · {tub}");return p;  // ↳ Beide passen.
    }  // ↳ Ende von Furnished
    internal const decimal ShellPrice=2164m,RaisePrice=1538m,SetPrice=112m;  // ↳ Neubau, Aufstockung auf das gebaute Erdgeschoss und die zwei Stücke (54 + 58 €).
    internal const int Bed=1,Tub=2;  // ↳ Kennungen der Stücke.
    // Nächster baufähiger Platz für das Wohnhaus, vom Eingang des Landhauses aus gesucht.
    internal static Cell? Lot(Valley v)  // ↳ Probiert die Lagen über den regulären Kostenvoranschlag.
    {  // ↳ Beginn von Lot
        var door=v.Home.Door;  // ↳ Mittelpunkt der Suche.
        var spots=from x in Enumerable.Range(-Cell.Half,2*Cell.Half) from z in Enumerable.Range(-Cell.Half,2*Cell.Half)  // ↳ Jede Lage auf dem Hofraster.
            orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z);  // ↳ Die nächste Lage zuerst.
        foreach(var a in spots)if(v.QuoteHome(Ground(a)).Ok&&v.QuoteHome(Furnished(a)).Ok)return a;  // ↳ Erdgeschoss und Wohnhaus baubereit.
        return null;  // ↳ Kein Platz auf dem eigenen Land.
    }  // ↳ Ende von Lot

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string plan=Plan();  // ↳ Geschosse, Kosten und Dächer ohne Hof.
        string paths=Paths();  // ↳ Wege über die Treppen ohne Hof.
        string faults=Faults();  // ↳ Gründe gegen Treppen, Möbel und Geschosse.
        string store=Store();  // ↳ Speicherform und ungültige Grundrisse.
        string farm=Farm();  // ↳ Bau, Schlaf und Bad oben auf dem Hof.
        Console.WriteLine($"OK GESCHOSSE · {plan} · {paths} · {faults} · {store} · {farm}");  // ↳ Meldet die geprüften Fälle.
    }  // ↳ Ende von Run

    // Prüffall BP-021.31: Räume je Geschoss, Stufen und Öffnung, Kosten für Decke und Treppe, Flachdach über frei liegender Decke.
    static string Plan()  // ↳ Nur der Grundriss, ohne Hof.
    {  // ↳ Beginn von Plan
        var a=new Cell(0,0);var p=Furnished(a);  // ↳ Wohnhaus an einer festen Stelle.
        Check(p.Problem==""&&p.Levels==2&&p.TopLevel==1&&p.RoomCount==3&&p.Area==96&&p.Cells.Count==48&&p.CellsOn(1).Count==48,$"Zwei Geschosse · {p.Problem} · {p.RoomCount} Räume");  // ↳ Ein Raum unten, zwei oben.
        int hall=p.RoomAt(a),sleep=p.RoomAt(a,1),bath=p.RoomAt(a.Offset(6,0),1);  // ↳ Räume über ihre Zellen und Geschosse.
        Check(new[]{hall,sleep,bath}.Distinct().Count()==3&&p.RoomLevel(hall)==0&&p.RoomLevel(sleep)==1&&p.RoomLevel(bath)==1&&p.Size(sleep)=="5 × 6 m"&&p.Size(bath)=="3 × 6 m",  // ↳ Raumnummern zählen über beide Geschosse.
            $"Räume je Geschoss · {p.Size(sleep)} · {p.Size(bath)}");  // ↳ Meldet die Abweichung.
        Check(p.RoomName(sleep)=="Schlafzimmer"&&p.RoomName(bath)=="Bad"&&p.UsesIn(sleep).Any(u=>u.Use==RoomUse.Sleep&&u.Ready),$"Nutzung oben · {p.RoomName(sleep)} · {p.RoomName(bath)}");  // ↳ Raumnutzung gilt auch oben.
        var st=p.StairAt(a.Offset(4,2),0)!;var steps=st.Cells().ToHashSet();  // ↳ Die Treppe und ihre Stufenfläche.
        Check(st.Label=="Gerade Treppe · Eiche"&&st.Foot==a.Offset(4,5)&&st.Exit==a.Offset(4,0)&&p.StairAt(a.Offset(4,2),1)==null&&steps.SetEquals([a.Offset(4,1),a.Offset(4,2),a.Offset(4,3),a.Offset(4,4)]),  // ↳ Vier Stufen, Antritt im Süden, Austritt oben im Norden.
            $"Treppe · {st.Label} · {st.Foot} · {st.Exit}");  // ↳ Meldet die Abweichung.
        Check(p.HolesOn(1).ToHashSet().SetEquals(steps)&&p.LandingsOn(0).SequenceEqual([st.Foot])&&p.LandingsOn(1).SequenceEqual([st.Exit])&&steps.All(p.BlockedOn(0).Contains)&&steps.All(p.BlockedOn(1).Contains)&&  // ↳ Unten Stufen, oben die Öffnung.
            steps.All(p.Blocked.Contains)&&!p.Blocked.Contains(st.Foot)&&!p.BlockedOn(1).Contains(st.Exit)&&p.HolesOn(0).Count==0,"Stufen, Öffnung und Antritt");  // ↳ Das Wegnetz liest das Erdgeschoss.
        // Kosten: neue Wände, Decke unter der neuen Wohnfläche, Treppe und Dach über dem obersten Geschoss.
        var bill=Shell(a).Bill(null);decimal floor=HouseCatalog.Find(HouseCatalog.Floors,HouseCatalog.Floor)!.Price,tile=HouseCatalog.Roofing(HouseCatalog.Roof)!.Price;  // ↳ Neubau und Preise je m².
        Check(bill is {Walls:62,Doors:2,Windows:2,FloorArea:96,SlabArea:48,Stairs:1,RoofArea:48,StairsRemoved:0}&&bill.SlabCost==48*HouseCatalog.SlabPrice&&bill.StairCost==120m&&  // ↳ Zwei Geschosse auf einmal.
            bill.FloorCost==96*floor&&bill.RoofCost==48*tile&&bill.Total==ShellPrice&&p.Bill(null).Total==ShellPrice+SetPrice,$"Neubau · {bill}");  // ↳ Dach nur einmal über dem Obergeschoss.
        var raise=Shell(a).Bill(Ground(a));  // ↳ Aufstockung auf das gebaute Erdgeschoss.
        Check(raise is {Walls:34,Removed:0,Doors:1,Windows:1,FloorArea:48,SlabArea:48,Stairs:1,RoofArea:48}&&raise.Total==RaisePrice&&!Shell(a).Bill(Shell(a)).Changes,$"Aufstockung · {raise}");  // ↳ Das Dach wandert nach oben und wird neu gedeckt.
        var unstair=Shell(a).WithoutStair(a.Offset(4,3),0);var gone=unstair.Bill(Shell(a));  // ↳ Treppe wieder abgebaut.
        Check(gone is {StairsRemoved:1,Stairs:0}&&gone.Total==0&&gone.Changes&&unstair.Flights.Count==0&&unstair.Problem=="Raum ohne Zugang im Obergeschoss (5 × 6 m). Stelle eine Treppe hinauf oder setze eine Tür zu einem Raum mit Treppe.",  // ↳ Abbau kostet nichts, oben fehlt dann der Zugang.
            $"Treppe abgebaut · {gone} · {unstair.Problem}");  // ↳ Meldet die Abweichung.
        // Obergeschoss nur über dem westlichen Teil: Flachdach mit Attika über der frei liegenden Decke des Erdgeschosses.
        var small=Ground(a).WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out _).WithRoom(a,a.Offset(4,5),1);var terrace=small.Roofs.Count>1?small.Roofs[1]:null;  // ↳ Obergeschoss 5 × 6 m.
        Check(small.Problem==""&&small.ExposedOn(0).Count==18&&small.ExposedOn(1).Count==0&&terrace is {Base:0}&&terrace.Form.Flat&&small.RoofModel.Base==HouseCatalog.Storey&&small.Roofs.Count==2&&  // ↳ Zwei Dachflächen.
            small.TerraceMaterial==HouseCatalog.FlatRoof&&small.WithRoofForm("flach").TerraceMaterial==small.WithRoofForm("flach").RoofMaterial,$"Flachdach unter dem Dach · {small.Problem}");  // ↳ Beim Flachdach dieselbe Deckung.
        float low=small.RoofHeight(a.X+6.5f,a.Z+2.5f),high=small.RoofHeight(a.X+2.5f,a.Z+2.5f),single=Ground(a).RoofHeight(a.X+2.5f,a.Z+2.5f);  // ↳ Höhe über Flachdach, Obergeschoss und einstöckigem Haus.
        Check(Math.Abs(low-HouseRoof.EaveHeight)<1e-4f&&Math.Abs(high-single-HouseCatalog.Storey)<1e-4f&&Ground(a).Roofs.Count==1,$"Dachhöhen · {low} · {high} · {single}");  // ↳ Terrasse auf Traufhöhe, 2,5 m vom Rand liegt das Dach genau ein Geschoss höher als beim einstöckigen Haus.
        decimal flat=decimal.Round(HouseCatalog.Roofing(HouseCatalog.FlatRoof)!.Price*RoofCatalog.Of(RoofCatalog.FlatId).Rate(0),2);var part=small.Bill(Ground(a));  // ↳ Preis der Flachdeckung je m².
        Check(part is {SlabArea:30,RoofArea:48}&&part.RoofCost==30*tile+18*flat&&small.Bill(small).RoofArea==0,$"Kosten mit Flachdach · {part}");  // ↳ 30 m² Steildach und 18 m² Flachdach.
        // Zweites Obergeschoss über einer Wendeltreppe aus dem Schlafzimmer.
        var tall=Tall(a);var spiral=tall.StairAt(a.Offset(0,3),1)!;  // ↳ Drei Geschosse.
        Check(tall.Problem==""&&tall.Levels==3&&tall.TopLevel==2&&tall.RoomCount==4&&tall.ExposedOn(1).Count==18&&tall.ExposedOn(0).Count==0&&tall.Roofs.Count==2&&tall.Roofs[1].Base==HouseCatalog.Storey&&  // ↳ Flachdach über dem Bad.
            tall.RoofModel.Base==2*HouseCatalog.Storey&&spiral.Foot==a.Offset(0,5)&&spiral.Exit==a.Offset(1,5)&&tall.HolesOn(2).Count==4&&tall.Bill(p).Stairs==1&&tall.Bill(p).StairCost==210m,$"Zweites Obergeschoss · {tall.Problem}");  // ↳ Wendeltreppe für 210 €.
        return $"Räume je Geschoss, Stufen und Öffnung, Neubau {Euro.Show(ShellPrice)} mit Decke {Euro.Show(bill.SlabCost)} und Treppe {Euro.Show(bill.StairCost)}, Aufstockung {Euro.Show(RaisePrice)}, Treppenabbau ohne Kosten, " +  // ↳ Kosten.
            $"Flachdach über {small.ExposedOn(0).Count} m² frei liegender Decke, zweites Obergeschoss über einer Wendeltreppe";  // ↳ Dächer und Geschosse.
    }  // ↳ Ende von Plan
    // Wohnhaus mit zweitem Obergeschoss 5 × 6 m über einer Wendeltreppe im Schlafzimmer und einem Ohrensessel darin.
    static HousePlan Tall(Cell a)  // ↳ Für Kosten und Wege.
    {  // ↳ Beginn von Tall
        var p=Furnished(a).WithStair("wendel.stahl",a.Offset(0,3),0,1,out string spiral).WithRoom(a,a.Offset(4,5),2).WithItem(Code("ohrensessel"),a.Offset(3,3),0,out string seat,2);  // ↳ Treppe, Raum und Sessel.
        Check(spiral==""&&seat=="",$"Drittes Geschoss · {spiral} · {seat}");return p;  // ↳ Beide passen.
    }  // ↳ Ende von Tall

    // Prüffall BP-021.31: Kürzeste Wege von der Haustür über die Treppen, Ziel im Erdgeschoss am Antritt mit den Laufmetern hinauf.
    static string Paths()  // ↳ Nur der Grundriss, ohne Hof.
    {  // ↳ Beginn von Paths
        var a=new Cell(0,0);var p=Furnished(a);var bed=p.Item(Bed)!;var tub=p.Item(Tub)!;var foot=a.Offset(4,5);  // ↳ Wohnhaus und Antritt.
        Check(p.Reachable(bed)&&p.Reachable(tub)&&p.UseSpot(bed)==a.Offset(2,0)&&p.UseSpot(tub)==a.Offset(6,1),$"Plätze oben · {p.UseSpot(bed)} · {p.UseSpot(tub)}");  // ↳ Neben dem Bett und vor der Wanne.
        Check(p.Approach(bed)==(foot,10)&&p.Approach(tub)==(foot,21),$"Laufmeter hinauf · {p.Approach(bed)} · {p.Approach(tub)}");  // ↳ 8 m Treppe plus 2 m zum Bett, 13 m durch die Badtür.
        var route=p.ClimbRoute(tub);  // ↳ Weg vom Antritt bis vor die Wanne.
        Check(route.Count==15&&route[0]==(0,foot)&&route[1]==(1,a.Offset(4,0))&&route[^1]==(1,a.Offset(6,1))&&Steps(p,route),$"Treppenweg zur Wanne · {string.Join(" ",route)}");  // ↳ Antritt, Austritt und zwölf Schritte oben.
        var hall=Ground(a).WithItem(Code("ohrensessel"),a.Offset(1,1),0,out string why);var chair=hall.Item(1)!;  // ↳ Sessel im Erdgeschoss.
        Check(why==""&&hall.Approach(chair)==(hall.UseSpot(chair)!.Value,0)&&hall.ClimbRoute(chair).Count==0,"Im Erdgeschoss ohne Treppe · "+why);  // ↳ Wie bisher am Platz selbst.
        var tall=Tall(a);var seat=tall.FurnitureOn(2).Single();var high=tall.ClimbRoute(seat);  // ↳ Sessel im zweiten Obergeschoss.
        Check(tall.Approach(seat)==(foot,27)&&high.Count==15&&high[0]==(0,foot)&&high[^1]==(2,a.Offset(3,4))&&high.Count(n=>n.Level==2)==4&&Steps(tall,high),$"Über zwei Treppen · {tall.Approach(seat)} · {string.Join(" ",high)}");  // ↳ 8 + 9 + 7 + 3 m.
        var shut=p.WithOpening(new(a.X+5,a.Z+5,false),HouseOpening.None,1);  // ↳ Ohne Tür ins Bad.
        Check(shut.Problem.StartsWith("Raum ohne Zugang im Obergeschoss (3 × 6 m).",StringComparison.Ordinal)&&shut.Approach(shut.Item(Tub)!)==null&&shut.Approach(shut.Item(Bed)!)==(foot,10),"Bad ohne Tür · "+shut.Problem);  // ↳ Das Bett bleibt erreichbar.
        return $"Bett {p.Approach(bed)!.Value.Climb} m und Wanne {p.Approach(tub)!.Value.Climb} m hinter dem Antritt, Sessel im zweiten Obergeschoss {tall.Approach(seat)!.Value.Climb} m über beide Treppen, im Erdgeschoss ohne Treppenweg, Bad ohne Tür gesperrt";  // ↳ Wege.
    }  // ↳ Ende von Paths
    // Jeder Schritt eines Treppenwegs geht einen Meter im selben Geschoss oder über eine Treppe vom Antritt zum Austritt.
    static bool Steps(HousePlan p,IReadOnlyList<(int Level,Cell Cell)> route)=>route.Zip(route.Skip(1)).All(s=>  // ↳ Paare aufeinanderfolgender Punkte.
        s.First.Level==s.Second.Level&&Math.Abs(s.First.Cell.X-s.Second.Cell.X)+Math.Abs(s.First.Cell.Z-s.Second.Cell.Z)==1&&!p.BlockedOn(s.Second.Level).Contains(s.Second.Cell)||  // ↳ Ein freier Schritt.
        s.Second.Level==s.First.Level+1&&p.StairsOn(s.First.Level).Any(st=>st.Foot==s.First.Cell&&st.Exit==s.Second.Cell));  // ↳ Oder eine Treppe hinauf.

    // Prüffall BP-021.31: Treppen, Möbel und Geschosse nennen den Grund, ungültige Schritte lassen den Entwurf unverändert.
    static string Faults()  // ↳ Nur der Grundriss, ohne Hof.
    {  // ↳ Beginn von Faults
        var a=new Cell(0,0);var g=Ground(a);var s=Shell(a);int cases=0;  // ↳ Erdgeschoss, Haus mit Treppe und Zähler.
        string Stair(HousePlan q,string code,Cell at,int facing,int level){var next=q.WithStair(code,at,facing,level,out string why);Check(ReferenceEquals(next,q)==(why!=""),"Ungültige Treppe ändert den Entwurf · "+why);return why;}  // ↳ Grund eines Treppenschritts.
        string Item(HousePlan q,string id,Cell at,int facing,int level){var next=q.WithItem(Code(id),at,facing,out string why,level);Check(ReferenceEquals(next,q)==(why!=""),"Ungültiges Stück ändert den Entwurf · "+why);return why;}  // ↳ Grund eines Möbelschritts.
        void Is(string name,string got,string want){Check(got==want,$"{name} · {got}");cases++;}  // ↳ Vergleicht einen Grund.
        var wide=g.WithWall((a.X+6,a.Z),(a.X+6,a.Z+6));  // ↳ Erdgeschoss mit Trennwand bei x = 6.
        var chest=g.WithItem(Code("kommode"),a.Offset(5,2),0,out _).WithItem(Code("kronleuchter"),a.Offset(2,2),0,out _);  // ↳ Kommode und Kronleuchter im Erdgeschoss.
        Is("Unbekannte Treppe",Stair(g,"leiter.eiche",a.Offset(4,1),0,0),"Diese Treppe gibt es nicht.");  // ↳ Nur Katalogtreppen.
        Is("Aus dem zweiten Obergeschoss",Stair(g,StairCatalog.Default,a.Offset(4,1),0,2),"Über dem obersten Geschoss gibt es kein weiteres.");  // ↳ Höchstens drei Geschosse.
        Is("Am Hofrand",Stair(g,StairCatalog.Default,new(Cell.Half-2,0),1,0),"Die Treppe steht nicht ganz auf dem Hof.");  // ↳ Stufen und Antritt auf dem Hof.
        Is("Im Freien",Stair(g,StairCatalog.Default,a.Offset(12,0),0,0),"Steht nicht ganz in einem Raum.");  // ↳ Nur auf der Wohnfläche.
        Is("Über einer Wand",Stair(wide,StairCatalog.Default,a.Offset(4,1),1,0),"Steht über einer Wand.");  // ↳ Quer über die Trennwand.
        Is("Antritt draußen",Stair(g,StairCatalog.Default,a.Offset(4,2),0,0),"Der Antritt liegt nicht frei im selben Raum. Dreh die Treppe oder rücke sie von der Wand ab.");  // ↳ Antritt jenseits der Südwand.
        Is("Zweite Treppe darüber",Stair(s,"wendel.eiche",a.Offset(3,2),0,0),"Hier steht schon eine Treppe.");  // ↳ Keine zwei Treppen auf einer Zelle.
        Is("Gleiche Treppe noch einmal",Stair(s,StairCatalog.Default,a.Offset(4,1),0,0),"Hier steht schon eine Treppe.");  // ↳ Auch nicht dieselbe.
        Is("Auf dem Antritt",Stair(s,"gerade.nuss",a.Offset(1,5),1,0),"Hier steht schon eine Treppe.");  // ↳ Der Antritt der ersten bleibt frei.
        Is("Auf einem Möbel",Stair(chest,StairCatalog.Default,a.Offset(5,0),0,0),"Hier steht Kommode.");  // ↳ Möbel weichen der Treppe.
        Is("Unter einer Leuchte",Stair(chest,StairCatalog.Default,a.Offset(2,0),0,0),"Darüber hängt Kronleuchter, die Decke ist dort offen.");  // ↳ Deckenstücke hängen nicht ins Loch.
        Is("Vor der Haustür",Stair(g,StairCatalog.Default,a.Offset(2,2),2,0),"Halte den Platz an der Tür frei.");  // ↳ Stufen auf dem Platz hinter der Haustür.
        Is("Über der Öffnung",Stair(s,"wendel.eiche",a.Offset(3,2),0,1),"Hier ist die Öffnung der Treppe darunter.");  // ↳ Oben über dem Treppenloch.
        Is("Auf dem Austritt",Stair(s,"gerade.eiche",a.Offset(1,0),3,1),"Hier ist der Austritt der Treppe darunter.");  // ↳ Wer oben ankommt, braucht Platz.
        // Gründe oben: Raum, Wand, Möbel, Tür und zweite Treppe über der Öffnung.
        string Top(HousePlan q)=>q.StairFault(q.StairAt(a.Offset(4,2),0)!);  // ↳ Grund der geraden Treppe.
        var stub=s.WithWall((a.X+4,a.Z+3),(a.X+5,a.Z+3),1);var lamp=g.WithRoom(a,a.Offset(7,5),1).WithItem(Code("stehlampe"),a.Offset(4,2),0,out _,1);  // ↳ Wandstück über der Öffnung, Stehlampe oben.
        var exitLamp=g.WithRoom(a,a.Offset(7,5),1).WithItem(Code("stehlampe"),a.Offset(4,0),0,out _,1);var door=s.WithOpening(new(a.X+5,a.Z+2,false),HouseOpening.Door,1);  // ↳ Lampe vor dem Austritt, Tür neben der Öffnung.
        Is("Ohne Obergeschoss",Top(g.WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out _)),"Über der Treppe fehlt ein Raum im Obergeschoss. Ziehe dort einen Raum über Treppe und Austritt auf.");  // ↳ Oben noch nichts.
        Is("Wand oben",Top(stub),"Über der Treppe steht eine Wand im Obergeschoss.");  // ↳ Wand zwischen zwei Zellen der Öffnung.
        Is("Möbel über der Öffnung",Top(lamp.WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out _)),"Stehlampe steht im Obergeschoss über der Treppe oder vor ihrem Austritt.");  // ↳ Zuerst die Lampe, dann die Treppe.
        Is("Möbel vor dem Austritt",Top(exitLamp.WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out _)),"Stehlampe steht im Obergeschoss über der Treppe oder vor ihrem Austritt.");  // ↳ Der Austritt bleibt frei.
        Is("Tür an der Öffnung",Top(door),"Vor einer Tür im Obergeschoss liegt die Treppenöffnung. Setze die Tür an eine andere Stelle.");  // ↳ Keine Tür schwenkt über das Loch.
        Is("Problem mit Geschoss",door.Problem,"Gerade Treppe im Erdgeschoss: Vor einer Tür im Obergeschoss liegt die Treppenöffnung. Setze die Tür an eine andere Stelle.");  // ↳ Der Entwurf nennt Treppe und Geschoss.
        // Möbel an Treppen: Stufen, Öffnung, Decke und freie Antritte.
        Is("Möbel auf den Stufen",Item(s,"stehlampe",a.Offset(4,2),0,0),"Stehlampe: Hier steht eine Treppe.");  // ↳ Auf den Stufen steht nichts.
        Is("Teppich auf den Stufen",Item(s,"wohnteppich",a.Offset(3,2),0,0),"Wohnteppich: Hier steht eine Treppe.");  // ↳ Auch kein Teppich.
        Is("Möbel über der Öffnung",Item(s,"stehlampe",a.Offset(4,2),0,1),"Stehlampe: Hier ist die Treppenöffnung.");  // ↳ Oben fehlt der Boden.
        Is("Teppich über der Öffnung",Item(s,"wohnteppich",a.Offset(3,2),0,1),"Wohnteppich: Hier ist die Treppenöffnung.");  // ↳ Auch für Teppiche.
        Is("Leuchte über den Stufen",Item(s,"kronleuchter",a.Offset(4,2),0,0),"Kronleuchter: Über der Treppe ist die Decke offen.");  // ↳ Deckenstücke unten über der Treppe.
        Is("Möbel auf dem Antritt",Item(s,"stehlampe",a.Offset(4,5),0,0),"Stehlampe: Halte Antritt und Austritt der Treppe frei.");  // ↳ Antritt frei.
        Is("Möbel auf dem Austritt",Item(s,"stehlampe",a.Offset(4,0),0,1),"Stehlampe: Halte Antritt und Austritt der Treppe frei.");  // ↳ Austritt frei.
        Is("Teppich am Antritt",Item(s,"kleinerteppich",a.Offset(4,5),0,0),"");  // ↳ Ein Teppich darf vor der Treppe liegen, man tritt darauf.
        Is("Ohne Geschoss",Item(s,"stehlampe",a.Offset(1,1),0,2),"In diesem Geschoss steht noch kein Raum.");  // ↳ Möbel nur in vorhandenen Geschossen.
        Is("Wanne oben ohne Wand",Item(s,"badewanne",a.Offset(1,2),0,1),"Badewanne: Der Wasseranschluss braucht eine Wand im Rücken.");  // ↳ Anschlüsse auch oben an der Wand.
        // Gründe des Entwurfs: Erdgeschoss zuerst, geschlossene Räume, Raum darunter, keine Tür ins Freie, Zugang treppauf.
        var twin=HousePlan.Empty.WithRoom(a,a.Offset(3,5)).WithRoom(a.Offset(4,0),a.Offset(7,5)).WithOpening(new(a.X+2,a.Z+6,true),HouseOpening.Door)  // ↳ Zwei Räume unten, nur der westliche mit Haustür.
            .WithStair(StairCatalog.Default,a.Offset(1,1),0,0,out _).WithStair(StairCatalog.Default,a.Offset(5,1),0,0,out _).WithRoom(a,a.Offset(7,5),1);  // ↳ Aus jedem eine Treppe in einen gemeinsamen Raum oben.
        Is("Nur oben",HousePlan.Empty.WithRoom(a,a.Offset(3,3),1).Problem,"Ziehe zuerst im Erdgeschoss einen Raum auf.");  // ↳ Ohne Erdgeschoss.
        Is("Offener Umriss oben",g.WithWall((a.X,a.Z),(a.X+4,a.Z),1).Problem,"Offener Umriss im Obergeschoss. Schließe die Wände zu einem Raum.");  // ↳ Eine Wand ohne Raum.
        Is("Wand allein oben",s.WithWall((a.X+2,a.Z+9),(a.X+4,a.Z+9),1).Problem,"Offener Umriss im Obergeschoss. Eine Wand steht allein. Schließe sie an einen Raum an oder reiße sie ab.");  // ↳ Abseits der Räume.
        Is("Über dem Freien",g.WithRoom(a,a.Offset(9,5),1).Problem,"Im Obergeschoss braucht jeder Meter einen Raum darunter. Baue nur über der Wohnfläche des Erdgeschosses.");  // ↳ Zwei Meter über den Rand.
        Is("Tür ins Freie oben",s.WithOpening(new(a.X+3,a.Z,true),HouseOpening.Door,1).Problem,"Eine Tür im Obergeschoss führt ins Freie. Setze dort ein Fenster.");  // ↳ Noch kein Balkon.
        Is("Ausgeräumt",Furnished(a).Without(Furnished(a).WallsOn(1),1).Problem,"Im Obergeschoss steht noch kein Raum. Ziehe dort einen Raum auf oder räume aus, was dort steht.");  // ↳ Möbel ohne Raum.
        Is("Zweites Obergeschoss ohne Treppe",s.WithRoom(a,a.Offset(3,3),2).Problem,"Raum ohne Zugang im zweiten Obergeschoss (4 × 4 m). Stelle eine Treppe hinauf oder setze eine Tür zu einem Raum mit Treppe.");  // ↳ Oben ohne Treppe.
        Is("Treppab gibt es keinen Zugang",twin.Problem,"Raum ohne Tür (4 × 6 m). Setze eine Tür in eine seiner Wände.");  // ↳ Der östliche Raum wäre nur über die Treppe von oben erreichbar.
        Check(twin.WithOpening(new(a.X+4,a.Z+3,false),HouseOpening.Door).Problem=="",$"Mit Innentür erreichbar · {twin.WithOpening(new(a.X+4,a.Z+3,false),HouseOpening.Door).Problem}");cases++;  // ↳ Die Gegenprobe prüft nur den Zugang.
        return $"{cases} Gründe gegen Treppen, Möbel und Geschosse, Zugang nur treppauf";  // ↳ Zusammenfassung.
    }  // ↳ Ende von Faults

    // Prüffall BP-021.31: Obergeschosse, Treppen und Geschoss der Möbel stehen nur im Spielstand, wenn es sie gibt.
    static string Store()  // ↳ Speicherform und ungültige Angaben.
    {  // ↳ Beginn von Store
        var a=new Cell(0,0);var tall=Tall(a);string json=JsonSerializer.Serialize(tall,Data.Json);var back=JsonSerializer.Deserialize<HousePlan>(json,Data.Json)!;  // ↳ Schreibweise des Spielstands.
        Check(json.Contains("\"upper\":[{\"walls\":[",StringComparison.Ordinal)&&json.Contains("{\"piece\":\"gerade.eiche\",\"x\":4,\"z\":1,\"facing\":0}",StringComparison.Ordinal)&&  // ↳ Treppe im Erdgeschoss ohne Geschossangabe.
            json.Contains("{\"piece\":\"wendel.stahl\",\"x\":0,\"z\":3,\"facing\":0,\"level\":1}",StringComparison.Ordinal)&&json.Contains("\"level\":2",StringComparison.Ordinal)&&  // ↳ Treppe und Sessel oben mit Geschoss.
            back.Same(tall)&&back.Problem==""&&back.Approach(back.FurnitureOn(2).Single())==tall.Approach(tall.FurnitureOn(2).Single()),"Speicherform · "+json);  // ↳ Gleiches Haus nach dem Lesen.
        string old=JsonSerializer.Serialize(Ground(a),Data.Json);  // ↳ Einstöckiges Haus wie bisher.
        Check(!old.Contains("upper",StringComparison.Ordinal)&&!old.Contains("stairs",StringComparison.Ordinal)&&!old.Contains("level",StringComparison.Ordinal)&&  // ↳ Weder Geschosse noch Treppen noch Geschossangaben.
            Ground(a).ShellSignature==string.Join("#",string.Join("|",Ground(a).Walls),string.Join("|",Ground(a).Doors!),string.Join("|",Ground(a).Windows!),"","","","","",""),"Einstöckig wie bisher · "+old);  // ↳ Kennung im bisherigen Format, das Hausmodell wird nicht neu gebaut.
        var f=Furnished(a);var u=f.Upper![0];string[] w=f.Walls;string[]? d=f.Doors,win=f.Windows;var st=f.Flights[0];var items=f.Furniture.ToArray();  // ↳ Gültige Teile.
        HousePlan Make(HouseStorey[]? up,HouseStair[]? stairs,HouseItem[]? placed=null,HouseItem[]? stored=null)=>new(w,d,win,items:placed,stored:stored,upper:up,stairs:stairs);  // ↳ Grundriss aus Teilen.
        var spoiled=new (string Name,HousePlan Plan)[]{  // ↳ Je ein Fehler in sonst gültigen Angaben.
            ("drei Obergeschosse",Make([u,u,u],[st])),("Obergeschoss ohne Wandliste",Make([new(null!)],[st])),("Wände oben ungeordnet",Make([u with{Walls=u.Walls.Reverse().ToArray()}],[st])),  // ↳ Geschosse.
            ("Tür oben ohne Wand",Make([u with{Doors=[new WallKey(3,3,true).Code]}],[st])),("leeres oberstes Geschoss",Make([u,new([])],[st])),  // ↳ Öffnungen und leere Geschosse.
            ("unbekannte Treppe",Make([u],[st with{Piece="leiter.eiche"}])),("Treppe gedreht",Make([u],[st with{Facing=4}])),("Treppe aus dem obersten Geschoss",Make([u,u],[st,st with{Level=2}])),  // ↳ Form, Richtung und Geschoss.
            ("Treppe ohne Geschoss darüber",Make(null,[st with{Level=1}])),("doppelte Treppe",Make([u],[st,st])),("Treppen ungeordnet",Make([u],[st,st with{X=1}])),  // ↳ Geschoss, Doppel und Reihenfolge.
            ("Treppe am Hofrand",Make([u],[st with{X=Cell.Half-1,Facing=1}])),("Möbel im fehlenden Geschoss",Make([u],[st],[items[0] with{Level=2}])),  // ↳ Hofrand und Möbelgeschoss.
            ("Möbel unter dem Erdgeschoss",Make([u],[st],[items[0] with{Level=-1}])),("Lagerstück aus Geschoss 3",Make([u],[st],stored:[items[0] with{Level=3}]))};  // ↳ Auch im Möbellager.
        foreach(var (name,bad) in spoiled)Check(bad.Problem=="Ungültiger Grundriss."&&bad.RoofModel.Empty,$"Gegenprobe {name} · {bad.Problem}");  // ↳ Jeder Fehler wird erkannt, ohne Dach.
        Check(Make([u],[st],items).Same(f)&&Make([u],[st],items).Problem==""&&Make([new([]),u],[st]).Problem.StartsWith("Im Obergeschoss steht noch kein Raum.",StringComparison.Ordinal),"Gültige Gegenstücke");  // ↳ Die Gegenproben prüfen nur die Fehler.
        return $"Obergeschosse, Treppen und Geschoss nur bei Bedarf gespeichert, einstöckige Häuser unverändert, {spoiled.Length} ungültige Angaben abgelehnt";  // ↳ Speicherform.
    }  // ↳ Ende von Store

    // Prüffall BP-021.31 auf dem Hof aus Seed 263.
    static string Farm()  // ↳ Aufstockung, Wegnetz, Schlaf und Bad oben, Spielstände.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=8000;  // ↳ Starthof mit Geld für zwei Geschosse.
        var lot=Lot(v);Check(lot!=null,"Kein Bauplatz für das Wohnhaus");var a=lot!.Value;var foot=a.Offset(4,5);  // ↳ Erste baubereite Lage und der Antritt.
        var ground=Ground(a);Check(v.BuildHome(ground,v.QuoteHome(ground)).Ok,"Erdgeschoss");  // ↳ Zuerst das einstöckige Haus.
        var plan=Furnished(a);var quote=v.QuoteHome(plan);decimal money=v.F.Money,spent=v.F.Log.Expense.GetValueOrDefault("Hofausbau");  // ↳ Voranschlag der Aufstockung samt Möbeln.
        Check(quote.Ok&&quote.Cost==RaisePrice+SetPrice&&quote.Bill.SlabArea==48&&quote.Bill.Stairs==1,$"Voranschlag Aufstockung · {quote.Reason} · {quote.Cost}");  // ↳ Wie ohne Hof.
        var built=v.BuildHome(plan,quote);var home=v.OwnHouse!;  // ↳ Baut das Obergeschoss.
        Check(built.Ok&&built.Message.StartsWith("Umbau fertig   ·   3 Räume",StringComparison.Ordinal)&&home.House!.Same(plan)&&v.F.Money==money-quote.Cost&&  // ↳ Genau der Voranschlag.
            v.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+quote.Cost,"Aufstockung · "+built.Message);  // ↳ Im Hofausbau gebucht.
        Check(v.Climate.Homes.Count==1&&v.Climate.RainShare(a.X+6.5,a.Z+2.5)==0&&v.Climate.RainShare(a.X+2.5,a.Z+4.5)==0,"Regenschatten unter dem Dach");  // ↳ Ein Dach über beiden Geschossen.
        Check(!v.Map.Free(a.Offset(4,2))&&!v.Map.Free(a.Offset(4,4))&&v.Map.Free(foot)&&v.Map.Free(a.Offset(3,2))&&v.Map.Free(a.Offset(4,0)),"Stufen im Wegnetz");  // ↳ Unter der Treppe kein Durchgang.
        var bed=home.House.Item(Bed)!;var visit=v.VisitPiece(Bed);  // ↳ Hingehen nur im Erdgeschoss.
        Check(!visit.Ok&&visit.Message==$"{bed.Label} steht im Obergeschoss. Hinauf geht es für eine Tätigkeit im Haus, etwa Schlafen, Lesen oder Baden.","Hingehen nach oben · "+visit.Message);  // ↳ Nennt die Tätigkeiten.

        // Umzug ins Bett oben: Die Hofperson schläft am Antritt ein und wacht dort auf, Komfort und Raumwirkung gelten wie unten.
        Work(v,v.Order("walk",foot));Check(v.Player.At==foot,$"Gang zum Antritt · {v.Player.At}");  // ↳ Die Figur steht am Antritt.
        var moved=v.MoveIn();  // ↳ Hier wohnen.
        int sleepBonus=v.RestBonus;Check(moved.Ok&&v.LivesInHome&&v.HomeBed?.Id==Bed&&sleepBonus==home.House.Bonus(bed)&&sleepBonus>0,$"Umzug nach oben · {moved.Message} · {sleepBonus}");  // ↳ Das Bett oben zählt mit Komfort und Raumwirkung.
        v.S.Body=new(40,40,80);  // ↳ Müde, aber weder hungrig noch durstig.
        int wake=(int)Math.Ceiling((v.F.Minutes+120)/5)*5,day=v.F.Day;if(wake>=1440){wake-=1440;day++;}  // ↳ Aufstehen nach gut zwei Stunden.
        var rest=v.PlanRest(day,wake)!;  // ↳ Vorhersage am Bett oben.
        Check(rest.Walk==0&&Math.Abs(rest.AtWake.Fatigue-(80-12.5*(1+v.RestBonus/100.0)*rest.Sleep/60))<1e-9,$"Ruhe oben · {rest.AtWake.Fatigue} · {v.RestBonus}");  // ↳ Erholung mit dem Bonus des Betts.
        var start=v.StartRest(day,wake);var job=v.Player.Jobs[0];  // ↳ Schlafen gehen.
        Check(start.Ok&&job==new TaskOrder("rest",foot,home.Id,Units:wake){WakeDay=day,Piece=Bed}&&job.Climb==0&&v.Sleeping,"Schlaf oben · "+start.Message);  // ↳ Ziel am Antritt, der Weg hinauf zählt zur Nacht.
        v.Advance(60/Valley.ClockRate);v=Reload(v);  // ↳ Laden mitten im Schlaf.
        Check(v.Sleeping&&v.Player.Jobs[0]==job,"Schlaf nach dem Laden");  // ↳ Derselbe Auftrag.
        for(int i=0;v.Resting;i++){Check(i<40000,"Schlaf endet nicht");v.Advance(1/Valley.ClockRate);}  // ↳ Bis zum Aufstehen.
        Check(v.Player.At==foot&&v.F.Minutes==wake&&Math.Abs(v.S.Body.Fatigue-rest.AtWake.Fatigue)<1e-6,$"Morgen am Antritt · {v.Player.At} · {v.S.Body.Fatigue}");  // ↳ Unten an der Treppe.
        home=v.OwnHouse!;plan=home.House!;var tub=plan.Item(Tub)!;  // ↳ Nach dem Laden neu greifen.

        // Baden oben: Der Auftrag trägt 21 m hinauf, die Wanne dauert samt Treppe hin und zurück 28 Minuten länger.
        v.S.Body=v.S.Body with{Fatigue=60};double t0=Clock(v);int bonus=plan.Bonus(tub);  // ↳ Müde vor dem Bad.
        string effect=v.HomeBreakEffect("bathe");var bath=v.HomeBreak("bathe");var order=v.Player.Jobs[0];int stair=(int)Math.Round(2*21/1.5*Valley.ClockRate);  // ↳ Vorschau und Auftrag.
        Check(bath.Ok&&order==new TaskOrder("bathe",foot,home.Id){Piece=Tub,Climb=21}&&Math.Abs(Valley.Length(order)-(HomeLife.Minutes("bathe")/Valley.ClockRate+2*21/1.5))<1e-9&&  // ↳ Ziel am Antritt mit den Laufmetern.
            effect.StartsWith($"Müdigkeit 60 → {Math.Round(60-HomeLife.Relief("bathe")*(1+bonus/100.0))} % nach {HomeLife.BathMinutes+stair} Minuten",StringComparison.Ordinal)&&effect.EndsWith(" · im Obergeschoss",StringComparison.Ordinal),  // ↳ Vorschau samt Treppe.
            $"Baden oben · {bath.Message} · {effect}");  // ↳ Meldet die Abweichung.
        v.Advance(20/Valley.ClockRate);v=Reload(v);  // ↳ Laden mitten im Bad.
        Check(v.Player.Jobs.FirstOrDefault()==order&&v.Player.Work>0,"Bad nach dem Laden");  // ↳ Derselbe Auftrag mit seiner Arbeitszeit.
        Work(v,Result.Yes(""));double took=Clock(v)-t0;  // ↳ Bis zum Ende des Bads.
        Check(Math.Abs(took-(HomeLife.BathMinutes+stair))<.1&&Math.Abs(v.S.Body.Fatigue-(60+5*took/60-HomeLife.Relief("bathe")*(1+bonus/100.0)))<1e-6&&v.Player.At==foot,  // ↳ Erholung wie unten, Zeit samt Treppe.
            $"Gebadet · {took} Minuten · Müdigkeit {v.S.Body.Fatigue}");  // ↳ Meldet die Werte.

        // Verdorbene Spielstände.
        int rejected=0;  // ↳ Zählt abgelehnte Spielstände.
        void Spoiled(string name,string rule,Action<Valley> spoil){  // ↳ Verdirbt eine Kopie und verlangt die Ablehnung.
            var copy=FarmFixtures.Reload(v);spoil(copy);string message="";  // ↳ Unabhängige Kopie.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException e){message=e.Message;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(message.Contains($"({rule})",StringComparison.Ordinal),$"Gegenprobe {name} · {message}");rejected++;  // ↳ Mit der passenden Regel.
        }  // ↳ Ende von Spoiled
        Spoiled("Gang mit Laufmetern","Treppenweg im Eigenheim",x=>x.Player.Jobs.Add(new("walk",x.Player.At,0){Climb=4}));  // ↳ Nur Tätigkeiten an einem Stück steigen hinauf.
        Spoiled("Schlaf mit Laufmetern","Treppenweg im Eigenheim",x=>x.Player.Jobs.Add(new("rest",foot,home.Id,Units:(wake+5)%1440){WakeDay=x.F.Day+1,Piece=Bed,Climb=10}));  // ↳ Der Weg ins Bett zählt zur Nacht.
        Spoiled("Bad mit falscher Länge","Pause im Eigenheim",x=>x.Player.Jobs.Add(new("bathe",foot,home.Id){Piece=Tub,Climb=3}));  // ↳ Genau der kürzeste Weg.
        Spoiled("Tür ins Freie oben","Bauobjekt",x=>{int i=x.S.Sites.FindIndex(s=>s.Kind==Valley.HouseKind);x.S.Sites[i]=x.S.Sites[i] with{House=plan.WithOpening(new(a.X+3,a.Z,true),HouseOpening.Door,1)};});  // ↳ Nur bewohnbare Grundrisse.

        // Auszug und Abbau: Möbel gehen zum halben Preis zurück, Decke und Treppe bringen nichts.
        var back=v.MoveOut();Check(back.Ok&&!v.LivesInHome,"Auszug · "+back.Message);money=v.F.Money;  // ↳ Zurück ins Landhaus.
        var gone=v.Dismantle(home.Id);  // ↳ Baut das Haus ab.
        Check(gone.Ok&&v.OwnHouse==null&&v.F.Money==money+SetPrice/2&&v.Map.Free(a.Offset(4,2)),"Abbau · "+gone.Message);  // ↳ Nur der Möbelrückkauf.
        return $"Aufstockung für {Euro.Show(RaisePrice+SetPrice)} im Hofausbau, Regenschatten und Stufen im Wegnetz, Hingehen oben abgelehnt, Schlaf im Bett oben ab dem Antritt mit {HomeLife.Signed(sleepBonus)}, Laden im Schlaf, " +  // ↳ Bau und Schlaf.
            $"Baden oben {stair} Minuten länger für 21 m Treppenweg, Laden mitten im Bad, {rejected} verdorbene Spielstände abgelehnt, Abbau mit Möbelrückkauf";  // ↳ Bad, Spielstände und Abbau.
    }  // ↳ Ende von Farm
}  // ↳ Ende von StoreyTests
