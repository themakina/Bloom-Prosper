using Tal;
static class BearingTests
{
    static Site Model(string kind,int degrees, Cell anchor,int bays=1,int rows=1)=>
        new Site(0,kind,anchor,degrees/90,0){Skew=degrees%90,Extension=bays-1,ExtraRows=rows-1}.Centred(anchor);
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Winkel · "+detail);
    }
    public static void Run(){
        Cell anchor=new(1,3);
        foreach(var kind in Spec.Buildable.Where(Site.Rotatable))
        for(int angle=0;angle<360;angle++){
            var b=Model(kind,angle,anchor,kind=="shed"?3:1,kind=="shed"?2:1);
            var cells=b.Cells().ToHashSet();
            var f=b.Shape;
            Check(cells.Contains(anchor)&&cells.Contains(b.At)&&!cells.Contains(b.Door)&&
                cells.Any(c=>Math.Max(Math.Abs(c.X-b.Door.X),Math.Abs(c.Z-b.Door.Z))==1),$"{kind} {angle}° Tor");
            Check(f.Local(b.Door.X+.5,b.Door.Z+.5).Forward>=b.Depth*.5,$"{kind} {angle}° Außenwand");
            Check(cells.SetEquals(f.Touched())&&cells.SetEquals(Model(kind,(angle+180)%360,anchor,b.Bays,b.Rows).Cells()),"Umkehr");
            // Independent interior sampling verifies that occupied area is never cut off at a diagonal.
            for(double x=-b.Width*.5+.07;x<b.Width*.5;x+=.31)
                for(double z=-b.Depth*.5+.06;z<b.Depth*.5;z+=.27){
                    double a=angle*Math.PI/180;
                    Cell p=new((int)Math.Floor(b.X+x*Math.Cos(a)-z*Math.Sin(a)),(int)Math.Floor(b.Z+z*Math.Cos(a)+x*Math.Sin(a)));
                    Check(cells.Contains(p)&&b.Has(p),"Überhang");
                }
        }
        var v=Valley.Create(263);
        var small=Model("shed",31,anchor);
        var big=Model("shed",31,anchor,2,2);
        int cap=v.Capacity;
        var edge=Model("shed",0,new(4,10));
        Check(edge.Cells().All(c=>v.Land(c)?.Owner==0)&&!v.CheckSite(edge).Ok,"Tür auf fremdem Grund");
        var relief=new Relief();
        var corner=big.Cells().First();
        relief.Nodes[corner.X+36+(corner.Z+36)*73]=1;
        Check(!relief.Flat(big),"Ecke auf Böschung");
        var before=ValleyStore.Encode(v);
        Check(v.Survey(big,0,true,true,out var route).Ok&&route is {Count:>0}&&route.Last()==big.Door&&!route.Any(big.Has),"Zugang");
        Check(!v.BuildSite(big).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Ohne Geld keine Buchung");
        Check(v.SavePhase(new("shed",[anchor],Modules:2){Skew=31,ExtraRows=1}).Ok,"Vorplanung");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.Phase(0)!.MoveTo(new(1,1),1) is {Direction:1,Skew:31,ExtraRows:1,Modules:2},"Phasendrehung");
        v.F.Money=500.99m;
        Check(v.BuildSite(small).Ok&&v.Capacity==cap+40&&v.F.Money==415.99m,"Kauf");
        int id=v.At(anchor)!.Id;
        Check(v.BuildCost(big,id)==255&&v.BuildSite(big,id).Ok&&v.Capacity==cap+160&&v.F.Money==160.99m,"Erweiterung");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.By(id)==(big with{Id=id})&&big.Cells().All(c=>v.At(c)?.Id==id&&!v.Map.Free(c))&&v.Map.Free(big.Door),"Identität, Kollision und Eingang");
        Check(v.Map.Find(v.Home.Door,big.Door)!.SequenceEqual(route!),"Weg wie Vorschau");
        before=ValleyStore.Encode(v);
        Check(!v.Build("fence",big.Door).Ok&&!v.Build("path",big.Cells().First()).Ok&&
            !v.BuildSite(small,id).Ok&&!v.BuildSite(big).Ok&&!v.BuildSite(big with{Skew=90},id).Ok&&
            !v.BuildSite(big with{ExtraRows=-1},id).Ok&&!v.BuildSite(big.Centred(new(9,8)),id).Ok&&
            !v.BuildSite(big with{Owner=2},id).Ok&&!v.BuildSite(big,99999).Ok,"Unzulässige Eingriffe");
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Kein Nebeneffekt");
        foreach(var degrees in new[]{0,12,90,137,180,270,359}){
            var proposal=Model("shed",degrees,anchor,3,2);
            Check(proposal.Centred(proposal.AnchorForDoor(big.Door)).Door==big.Door,"Zugang halten");
        }
        Check(v.ApproachPlan(id,out var lane).Ok&&lane!=null&&v.ApproachPlan(v.Market.Id,out _).Ok==false,"Nur eigener Zuweg");
        var stroke=Shapes.Trail(lane!.Points,1).ToList();
        Check(stroke.Contains(v.Home.Door)&&stroke.Contains(big.Door)&&stroke.All(c=>v.At(c)==null),"Tür zu Tür");
        Check(v.Build("path",v.Home.Door).Ok,"Vorhandener Abschnitt");
        decimal balance=v.F.Money;
        Check(v.BuildLine("path",stroke).Ok&&v.F.Money==balance-stroke.Count+1,"Anschluss nur für neue Meter");
        Check(!v.ApproachPlan(id,out _).Ok&&v.UndoLine().Ok&&v.F.Money==balance,"Kein Wiederkauf und Rücknahme");
        Check(v.Dismantle(v.At(v.Home.Door)!.Id).Ok,"Weg entfernen");
        balance=v.F.Money;
        var turn=Model("shed",137,new(0,2),2,2);
        Check(v.BuildSite(turn,id).Ok&&v.F.Money==balance&&v.Capacity==cap+160&&v.By(id)!.Degrees==137,"Versetzen");
        Check(v.Dismantle(id).Ok&&v.Capacity==cap,"Abbau");
        var glass=Model("glass",45,new(0,2));
        Check(v.BuildSite(glass).Ok&&v.Order("sow",glass.At,"radish").Ok,"Unter Glas");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        v.Advance(60);
        Check(!v.Busy&&v.F.Find(v.At(glass.At)!.Id)!.Crop=="radish","Arbeit an gedrehter Tür");
        Check(!v.SavePhase(new("apple",[anchor]){Skew=1}).Ok&&!v.SavePhase(new("glass",[anchor]){ExtraRows=1}).Ok,"Ungültige Parameter");
        Console.WriteLine("OK Zuweg · Zugang halten, fremde Grundstücke sperren, Altbelag ausnehmen und neue Abschnitte zurücknehmen");
        Console.WriteLine("OK Winkel · 6 Gebäudetypen × 360°, Außenkanten, Türweg, Planung, Ausbau, Cent, Abbau, Saat und Rücklesen");
    }
}
