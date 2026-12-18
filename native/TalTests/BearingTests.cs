using Tal;  // ↳ Importiert Tal
static class BearingTests  // ↳ Definiert die Klasse BearingTests
{  // ↳ Beginn von BearingTests
    static Site Model(string kind,int degrees, Cell anchor,int bays=1,int rows=1)=>  // ↳ Model liefert new Site(0,kind,anchor,degrees/90,0){Skew…
        new Site(0,kind,anchor,degrees/90,0){Skew=degrees%90,Extension=bays-1,ExtraRows=rows-1}.Centred(anchor);  // ↳ Ruft Centred mit anchor auf
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Winkel · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    public static void Run(){  // ↳ Definiert die Aktion Run
        Cell anchor=new(1,3);  // ↳ Initialisiert anchor mit eine neue Instanz mit (1,3)
        foreach(var kind in Spec.Buildable.Where(Site.Rotatable))  // ↳ Verarbeitet jedes kind aus Spec.Buildable.Where(Site.Rotatable)
        for(int angle=0;angle<360;angle++){  // ↳ Wiederholt den Schritt, solange angle<360
            var b=Model(kind,angle,anchor,kind=="shed"?3:1,kind=="shed"?2:1);  // ↳ Initialisiert b mit Model(kind,angle,anchor,kind=="shed"?3:1…
            var cells=b.Cells().ToHashSet();  // ↳ Initialisiert cells mit b.Cells().ToHashSet()
            var f=b.Shape;  // ↳ Initialisiert f mit b.Shape
            Check(cells.Contains(anchor)&&cells.Contains(b.At)&&!cells.Contains(b.Door)&&  // ↳ Prüft cells.Contains(anchor)&&cells…
                cells.Any(c=>Math.Max(Math.Abs(c.X-b.Door.X),Math.Abs(c.Z-b.Door.Z))==1),$"{kind} {angle}° Tor");  // ↳ Ruft cells.Any auf
            Check(f.Local(b.Door.X+.5,b.Door.Z+.5).Forward>=b.Depth*.5,$"{kind} {angle}° Außenwand");  // ↳ Prüft f.Local(b.Door.X+.5,b.Door.Z+.5)…
            Check(cells.SetEquals(f.Touched())&&cells.SetEquals(Model(kind,(angle+180)%360,anchor,b.Bays,b.Rows).Cells()),"Umkehr");  // ↳ Prüft „Umkehr“
            // Independent interior sampling verifies that occupied area is never cut off at a diagonal.
            for(double x=-b.Width*.5+.07;x<b.Width*.5;x+=.31)  // ↳ Wiederholt den Schritt, solange x<b.Width*.5
                for(double z=-b.Depth*.5+.06;z<b.Depth*.5;z+=.27){  // ↳ Wiederholt den Schritt, solange z<b.Depth*.5
                    double a=angle*Math.PI/180;  // ↳ Initialisiert a mit angle*Math.PI/180
                    Cell p=new((int)Math.Floor(b.X+x*Math.Cos(a)-z*Math.Sin(a)),(int)Math.Floor(b.Z+z*Math.Cos(a)+x*Math.Sin(a)));  // ↳ Initialisiert p mit eine neue Instanz mit ((int)Math.Floor(b.X+x*Math.Cos(a)-z*Math…
                    Check(cells.Contains(p)&&b.Has(p),"Überhang");  // ↳ Prüft „Überhang“
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var small=Model("shed",31,anchor);  // ↳ Initialisiert small mit Model("shed",31,anchor)
        var big=Model("shed",31,anchor,2,2);  // ↳ Initialisiert big mit Model("shed",31,anchor,2,2)
        int cap=v.Capacity;  // ↳ Initialisiert cap mit v.Capacity
        var edge=Model("shed",0,new(4,10));  // ↳ Initialisiert edge mit Model("shed",0,new(4,10))
        Check(edge.Cells().All(c=>v.Land(c)?.Owner==0)&&!v.CheckSite(edge).Ok,"Tür auf fremdem Grund");  // ↳ Prüft „Tür auf fremdem Grund“
        var relief=new Relief();  // ↳ Initialisiert relief mit ein neues Objekt vom Typ Relief
        var corner=big.Cells().First();  // ↳ Initialisiert corner mit big.Cells().First()
        relief.Nodes[corner.X+36+(corner.Z+36)*73]=1;  // ↳ Setzt relief.Nodes[corner.X+36+… auf 1
        Check(!relief.Flat(big),"Ecke auf Böschung");  // ↳ Prüft „Ecke auf Böschung“
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        Check(v.Survey(big,0,true,true,out var route).Ok&&route is {Count:>0}&&route.Last()==big.Door&&!route.Any(big.Has),"Zugang");  // ↳ Prüft „Zugang“
        Check(!v.BuildSite(big).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Ohne Geld keine Buchung");  // ↳ Prüft „Ohne Geld keine Buchung“
        Check(v.SavePhase(new("shed",[anchor],Modules:2){Skew=31,ExtraRows=1}).Ok,"Vorplanung");  // ↳ Prüft „Vorplanung“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Phase(0)!.MoveTo(new(1,1),1) is {Direction:1,Skew:31,ExtraRows:1,Modules:2},"Phasendrehung");  // ↳ Prüft „Phasendrehung“
        v.F.Money=500.99m;  // ↳ Setzt v.F.Money auf 500.99m
        Check(v.BuildSite(small).Ok&&v.Capacity==cap+40&&v.F.Money==415.99m,"Kauf");  // ↳ Prüft „Kauf“
        int id=v.At(anchor)!.Id;  // ↳ Initialisiert id mit v.At(anchor)!.Id
        Check(v.BuildCost(big,id)==255&&v.BuildSite(big,id).Ok&&v.Capacity==cap+160&&v.F.Money==160.99m,"Erweiterung");  // ↳ Prüft „Erweiterung“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.By(id)==(big with{Id=id})&&big.Cells().All(c=>v.At(c)?.Id==id&&!v.Map.Free(c))&&v.Map.Free(big.Door),"Identität, Kollision und Eingang");  // ↳ Prüft „Identität, Kollision und Eingang“
        Check(v.Map.Find(v.Home.Door,big.Door)!.SequenceEqual(route!),"Weg wie Vorschau");  // ↳ Prüft „Weg wie Vorschau“
        before=ValleyStore.Encode(v);  // ↳ Setzt before auf ValleyStore.Encode(v)
        Check(!v.Build("fence",big.Door).Ok&&!v.Build("path",big.Cells().First()).Ok&&  // ↳ Prüft „Unzulässige Eingriffe“
            !v.BuildSite(small,id).Ok&&!v.BuildSite(big).Ok&&!v.BuildSite(big with{Skew=90},id).Ok&&  // ↳ Ergänzt die Argumente von Check
            !v.BuildSite(big with{ExtraRows=-1},id).Ok&&!v.BuildSite(big.Centred(new(9,8)),id).Ok&&  // ↳ Ergänzt die Argumente von Check
            !v.BuildSite(big with{Owner=2},id).Ok&&!v.BuildSite(big,99999).Ok,"Unzulässige Eingriffe");  // ↳ Ergänzt die Argumente von Check
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Kein Nebeneffekt");  // ↳ Prüft „Kein Nebeneffekt“
        foreach(var degrees in new[]{0,12,90,137,180,270,359}){  // ↳ Verarbeitet jedes degrees aus new[]{0,12,90,137,180,270,359}
            var proposal=Model("shed",degrees,anchor,3,2);  // ↳ Initialisiert proposal mit Model("shed",degrees,anchor,3,2)
            Check(proposal.Centred(proposal.AnchorForDoor(big.Door)).Door==big.Door,"Zugang halten");  // ↳ Prüft „Zugang halten“
        }  // ↳ Ende von Schleife über new[]{0,12,90,137,180,270…
        Check(v.ApproachPlan(id,out var lane).Ok&&lane!=null&&v.ApproachPlan(v.Market.Id,out _).Ok==false,"Nur eigener Zuweg");  // ↳ Prüft „Nur eigener Zuweg“
        var stroke=Shapes.Trail(lane!.Points,1).ToList();  // ↳ Initialisiert stroke mit eine Liste aus Shapes.Trail(lane!.Points,1)
        Check(stroke.Contains(v.Home.Door)&&stroke.Contains(big.Door)&&stroke.All(c=>v.At(c)==null),"Tür zu Tür");  // ↳ Prüft „Tür zu Tür“
        Check(v.Build("path",v.Home.Door).Ok,"Vorhandener Abschnitt");  // ↳ Prüft „Vorhandener Abschnitt“
        decimal balance=v.F.Money;  // ↳ Initialisiert balance mit v.F.Money
        Check(v.BuildLine("path",stroke).Ok&&v.F.Money==balance-stroke.Count+1,"Anschluss nur für neue Meter");  // ↳ Prüft „Anschluss nur für neue Meter“
        Check(!v.ApproachPlan(id,out _).Ok&&v.UndoLine().Ok&&v.F.Money==balance,"Kein Wiederkauf und Rücknahme");  // ↳ Prüft „Kein Wiederkauf und Rücknahme“
        Check(v.Dismantle(v.At(v.Home.Door)!.Id).Ok,"Weg entfernen");  // ↳ Prüft „Weg entfernen“
        balance=v.F.Money;  // ↳ Setzt balance auf v.F.Money
        var turn=Model("shed",137,new(0,2),2,2);  // ↳ Initialisiert turn mit Model("shed",137,new(0,2),2,2)
        Check(v.BuildSite(turn,id).Ok&&v.F.Money==balance&&v.Capacity==cap+160&&v.By(id)!.Degrees==137,"Versetzen");  // ↳ Prüft „Versetzen“
        Check(v.Dismantle(id).Ok&&v.Capacity==cap,"Abbau");  // ↳ Prüft „Abbau“
        var glass=Model("glass",45,new(0,2));  // ↳ Initialisiert glass mit Model("glass",45,new(0,2))
        Check(v.BuildSite(glass).Ok&&v.Order("sow",glass.At,"radish").Ok,"Unter Glas");  // ↳ Prüft „Unter Glas“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        v.Advance(60);  // ↳ Rückt die Simulation um 60 vor
        Check(!v.Busy&&v.F.Find(v.At(glass.At)!.Id)!.Crop=="radish","Arbeit an gedrehter Tür");  // ↳ Prüft „Arbeit an gedrehter Tür“
        Check(!v.SavePhase(new("apple",[anchor]){Skew=1}).Ok&&!v.SavePhase(new("glass",[anchor]){ExtraRows=1}).Ok,"Ungültige Parameter");  // ↳ Prüft „Ungültige Parameter“
        Console.WriteLine("OK Zuweg · Zugang halten, fremde Grundstücke sperren, Altbelag ausnehmen und neue Abschnitte zurücknehmen");  // ↳ Gibt "OK Zuweg · Zugang halten,… aus
        Console.WriteLine("OK Winkel · 6 Gebäudetypen × 360°, Außenkanten, Türweg, Planung, Ausbau, Cent, Abbau, Saat und Rücklesen");  // ↳ Gibt "OK Winkel · 6 Gebäudetypen ×… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von BearingTests
