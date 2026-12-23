using Godot;  // ↳ Figuren, Zeiger, Modelle und Tasten.
using Bloom;  // ↳ Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Obergeschosse.
{  // ↳ Beginn von Main
    // Obergeschosse im Spiel (BP-021.31). Auf dem gebauten Erdgeschoss 8 × 6 m der Kernprobe entsteht mit der Maus ein Obergeschoss
    // mit Schlafzimmer und Bad über einer geraden Treppe. Geprüft werden die Geschosswahl in allen drei Reitern, die Vorschau beim
    // Aufziehen oben, die Gründe des Kerns gegen einen Raum über dem Freien, eine Tür ins Freie und einen Raum ohne Zugang, das
    // Treppenwerkzeug mit Form, Ausführung, R und „Drehen“, Gründe am Rand und ohne Raum über dem Austritt, Abbau von unten und von
    // oben mit Strg + Z, die Aufstockung genau zum Voranschlag des Kerns, das Hausmodell je Geschoss mit niedrigen Wänden und Dach,
    // ein Bett oben mit der Maus, Hingehen nur im Erdgeschoss, die Möbel ein Geschoss höher, die Räume oben beim Wohnen, der Umzug
    // ins Bett oben, Baden oben mit Aufstieg, Laden auf der Treppe, Schnitt und Kamera im Geschoss der Figur und Lesen im Ohrensessel
    // oben samt Laden im Sitzen. Am Ende gelten die Bedienregeln.
    IEnumerable<int> StoreyChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Geschosse";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Derselbe Hof wie in der Kernprobe.
        V.F.Money=8000;int issues=Ui.FaceIssues.Count;const float S=HouseCatalog.Storey;  // ↳ Geld für Bau, Aufstockung und Möbel, Befunde vorher und Geschosshöhe.
        static string Code(string id){var p=FurnitureCatalog.Find(id)!;return FurnitureCatalog.Code(p,p.Shades[0]);}  // ↳ Erste Variante eines Stücks.
        // Erdgeschoss 8 × 6 m mit Haustür im Süden und Fenster im Westen, darüber Schlafzimmer 5 × 6 m und Bad 3 × 6 m wie in der Kernprobe.
        static HousePlan Ground(Cell a)=>HousePlan.Empty.WithRoom(a,a.Offset(7,5)).WithOpening(new(a.X+2,a.Z+6,true),HouseOpening.Door).WithOpening(new(a.X,a.Z+2,false),HouseOpening.Window);  // ↳ Ein Raum unten.
        static HousePlan Shell(Cell a)=>Ground(a).WithStair(StairCatalog.Default,a.Offset(4,1),0,0,out _).WithRoom(a,a.Offset(7,5),1).WithWall((a.X+5,a.Z),(a.X+5,a.Z+6),1)  // ↳ Gerade Treppe von 4,1 bis 4,4, oben ein Raum mit Trennwand.
            .WithOpening(new(a.X+5,a.Z+5,false),HouseOpening.Door,1).WithOpening(new(a.X+1,a.Z,true),HouseOpening.Window,1);  // ↳ Tür ins Bad und Fenster im Schlafzimmer.
        (string Piece,int X,int Z,int Facing)[] set=[("doppelbett",0,0,0),("badewanne",6,0,0),("ohrensessel",1,3,0),("buecherregal",0,3,0)];  // ↳ Kennungen 1 bis 4, alle im Obergeschoss.
        HousePlan Furnished(Cell a){var p=Shell(a);foreach(var s in set)p=p.WithItem(Code(s.Piece),a.Offset(s.X,s.Z),s.Facing,out _,1);return p;}  // ↳ Schlafplatz, Wanne und Leseecke oben.
        var door=V.Home.Door;Cell? lot=null;  // ↳ Suche vom Landhaus aus.
        foreach(var c in from x in Enumerable.Range(-HouseRim,2*HouseRim-9) from z in Enumerable.Range(-HouseRim,2*HouseRim-7)  // ↳ Jede Lage mit Platz für das Haus und einen Zug einen Meter daneben.
                orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z))  // ↳ Die nächste Lage zuerst.
            if(Furnished(c) is var f&&f.Furniture.Count==set.Length&&f.Flights.Count==1&&V.QuoteHome(Ground(c)).Ok&&V.QuoteHome(f).Ok){lot=c;break;}  // ↳ Erdgeschoss und Wohnhaus baubereit.
        Must(lot!=null,"Kein Bauplatz für das Haus mit Obergeschoss");var a=lot!.Value;  // ↳ Nordwestecke des Erdgeschosses.
        var ground=Ground(a);Must(V.BuildHome(ground,V.QuoteHome(ground)).Ok,"Erdgeschoss gebaut");int home=V.OwnHouse!.Id;  // ↳ Aufgestockt wird mit der Maus.
        float floor=(float)V.Elevation(V.OwnHouse.X,V.OwnHouse.Z);  // ↳ Höhe des Hausbodens im Hof.
        Vector2 At(float x,float z,float y=0)=>World.Eye.UnprojectPosition(World.OnGround(new(x,0,z))+Vector3.Up*y);  // ↳ Bildpunkt eines Hofpunkts in einer Höhe über dem Gelände.
        void Drag(Vector2 p,Vector2 q){Must(!Ui.Covered(p)&&!Ui.Covered(q),$"Zeiger verdeckt {p} {q}");MouseAt(p);MouseAt(q,false);}  // ↳ Drücken und Loslassen wie mit der Maus.
        void Click(Vector2 p)=>Drag(p,p);  // ↳ Klick an einer Stelle.
        void Aim(float x,float z,float y){var p=At(x,z,y);Must(!Ui.Covered(p),$"Ziel verdeckt {p}");AimHouse(p);}  // ↳ Zeiger über einem Punkt, gilt bis zum nächsten Bild.
        void Overhead(){World.Focus(new(a.X+7.5f,0,a.Z+3),18);World.Pitch=1.53f;World.Yaw=0;World.Camera(V,0,true);}  // ↳ Steil von oben, das Haus links vom Fenster.
        void Type(string id,string text){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Tippt in ein Eingabefeld.
        Aabb DraftBox(){ShowPlan();return World.HomeDraftModel!.GetAabb();}  // ↳ Hülle des gezeigten Entwurfs.
        float HomeTop()=>World.HomeModel is MeshInstance3D built?built.GetAabb().End.Y:float.NaN;  // ↳ Oberkante des gebauten Hauses im Hof, ohne Modell keine Zahl.
        void Until(Func<bool> done){for(int i=0;i<120000&&!done();i++)V.Advance(.02/Valley.ClockRate);Must(done(),"Zeitpunkt nicht erreicht");}  // ↳ Führt die Zeit in kleinen Schritten bis zum Zeitpunkt.

        // 1 · „Haus umbauen“ am Eigenheim. Die Geschosswahl steht unter den Reitern und beginnt im Erdgeschoss.
        Inspect(home,false);yield return 0;yield return 0;Hit("Haus umbauen");yield return 0;yield return 0;  // ↳ Umbau des gebauten Erdgeschosses.
        Must(Panel==HouseTool&&!HouseFurnish&&!HouseLiving&&HouseLevel==0&&HouseMode=="raum"&&!HouseChanged,"Umbau im Erdgeschoss");  // ↳ Raumwerkzeug unten.
        var levels=Ui.Widget<OptionButton>("hausgeschoss");  // ↳ Auswahlliste der Geschosse.
        Must(levels.ItemCount==3&&levels.GetItemText(0)=="Erdgeschoss"&&levels.GetItemText(1)=="Obergeschoss"&&levels.GetItemText(2)=="2. Obergeschoss"&&levels.Selected==0,"Drei Geschosse zur Wahl");  // ↳ Namen wie im Kern.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster mit Geschosswahl.
        Overhead();yield return 0;Choose("hausgeschoss",1);yield return 0;  // ↳ Obergeschoss gewählt.
        Must(HouseLevel==1&&Math.Abs(HouseLift-S)<1e-4f&&HouseCut==1,"Obergeschoss gewählt");  // ↳ Zielhöhe und Schnitt folgen der Wahl.

        // 2 · Oben nur über Räumen: Ein Raum, der einen Meter über das Erdgeschoss hinausragt, bleibt gesperrt. Dann der Raum über dem
        // ganzen Erdgeschoss mit Vorschau im Obergeschoss während des Zugs. Ohne Treppe fehlt ihm der Zugang.
        Drag(At(a.X+6,a.Z+1,S),At(a.X+9,a.Z+4,S));yield return 0;  // ↳ Zellen 6 bis 8, die östliche Spalte stünde über dem Freien.
        Must(HouseDraft.CellsOn(1).Count==9&&HouseDraft.CellsOn(0).Count==48&&HouseQuote.Reason=="Im Obergeschoss braucht jeder Meter einen Raum darunter. Baue nur über der Wohnfläche des Erdgeschosses."&&Ui.Locked("Haus bauen"),  // ↳ Grund des Kerns.
            $"Raum über dem Freien · {HouseDraft.CellsOn(1).Count} · {HouseQuote.Reason}");  // ↳ Meldet die Abweichung.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.CellsOn(1).Count==0&&!HouseChanged,"Strg + Z nimmt den Raum oben zurück");  // ↳ Wieder nur das Erdgeschoss.
        MouseAt(At(a.X,a.Z,S));Must(HouseFrom==(a.X,a.Z),"Zug oben begonnen");Aim(a.X+8,a.Z+6,S);  // ↳ Zug über das ganze Erdgeschoss.
        Must(HouseShown.CellsOn(1).Count==48&&HouseShown.CellsOn(0).Count==48,"Vorschau im Obergeschoss · "+HouseShown.CellsOn(1).Count);  // ↳ Der Zug zeigt den Raum oben, nicht im Erdgeschoss.
        MouseAt(At(a.X+8,a.Z+6,S),false);yield return 0;  // ↳ Loslassen zieht den Raum auf.
        Must(HouseDraft.CellsOn(1).Count==48&&HouseDraft.RoomCount==2&&HouseDraft.TopLevel==1&&HouseQuote.Reason=="Raum ohne Zugang im Obergeschoss (8 × 6 m). Stelle eine Treppe hinauf oder setze eine Tür zu einem Raum mit Treppe.",  // ↳ Zugang fehlt.
            "Raum oben ohne Treppe · "+HouseQuote.Reason);  // ↳ Meldet den Grund.

        // 3 · Trennwand, Tür ins Bad und Fenster oben mit der Maus auf der Höhe des Obergeschosses. Eine Tür ins Freie lehnt der Kern ab.
        Hit("Wand");yield return 0;Drag(At(a.X+5,a.Z,S),At(a.X+5,a.Z+6,S));yield return 0;  // ↳ Wand bei x = 5 über die ganze Tiefe.
        Must(HouseDraft.RoomCount==3&&HouseDraft.RoomAt(a,1)!=HouseDraft.RoomAt(a.Offset(6,0),1)&&HouseDraft.WallsOn(0).Count==V.OwnHouse!.House!.WallsOn(0).Count,"Trennwand oben, unten unverändert");  // ↳ Zwei Räume oben.
        Hit("Tür");yield return 0;var inner=new WallKey(a.X+5,a.Z+5,false);Aim(a.X+5,a.Z+5.5f,S+Architecture.HomeWall);  // ↳ Wandkrone der Trennwand im Süden.
        Must(HouseAim?.Wall==inner,"Ziel auf der Trennwand oben · "+HouseAim);Click(At(a.X+5,a.Z+5.5f,S+Architecture.HomeWall));yield return 0;  // ↳ Setzt die Tür.
        Must(HouseDraft.OpeningAt(inner,1)==HouseOpening.Door&&HouseDraft.OpeningAt(inner)==HouseOpening.None,"Tür oben, nicht unten");  // ↳ Im gewählten Geschoss.
        var outside=new WallKey(a.X+6,a.Z,true);Click(At(a.X+6.5f,a.Z,S+Architecture.HomeWall));yield return 0;  // ↳ Tür in die Nordwand des Bads.
        Must(HouseDraft.OpeningAt(outside,1)==HouseOpening.Door&&HouseQuote.Reason=="Eine Tür im Obergeschoss führt ins Freie. Setze dort ein Fenster.","Tür ins Freie oben · "+HouseQuote.Reason);  // ↳ Grund des Kerns.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.OpeningAt(outside,1)==HouseOpening.None,"Strg + Z nimmt die Tür ins Freie zurück");  // ↳ Wieder ohne.
        Hit("Fenster");yield return 0;var pane=new WallKey(a.X+1,a.Z,true);Click(At(a.X+1.5f,a.Z,S+Architecture.HomeWall));yield return 0;  // ↳ Fenster im Schlafzimmer nach Norden.
        Must(HouseDraft.OpeningAt(pane,1)==HouseOpening.Window,"Fenster oben");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster mit Sperrgrund.

        // 4 · Treppenwerkzeug im Erdgeschoss: Form und Ausführung, R und „Drehen“, ein Grund gegen die Lage am Rand, eine Treppe ohne
        // Raum über dem Austritt, Abbau per Klick und die Treppe an ihrem Platz. Die Abrechnung entspricht der Aufstockung im Kern.
        Choose("hausgeschoss",0);yield return 0;Hit("Treppe");yield return 0;  // ↳ Zurück ins Erdgeschoss, Werkzeug Treppe.
        Must(HouseLevel==0&&HouseMode=="treppe"&&HouseStair==StairCatalog.Default&&HouseStairFacing==0,"Treppenwerkzeug · "+HouseStair);  // ↳ Gerade Treppe aus Eiche, Antritt im Süden.
        Choose("haustreppe",3);yield return 0;Choose("haustreppeton",4);yield return 0;Must(HouseStair=="wendel.stahl","Wendeltreppe aus Stahl · "+HouseStair);  // ↳ Form und Ausführung.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Treppenkarte.
        Choose("haustreppe",0);yield return 0;Must(HouseStair=="gerade.stahl","Die Ausführung bleibt beim Formwechsel · "+HouseStair);  // ↳ Stahl bleibt.
        Choose("haustreppeton",0);yield return 0;Must(HouseStair==StairCatalog.Default,"Zurück zur Eiche · "+HouseStair);  // ↳ Vorgabetreppe.
        KeyPress(Key.R);yield return 0;Must(HouseStairFacing==1,"R dreht die Treppe");Hit("Treppe drehen");yield return 0;Must(HouseStairFacing==2,"„Drehen“ dreht weiter");  // ↳ Taste und Schaltfläche.
        KeyPress(Key.R);KeyPress(Key.R);yield return 0;Must(HouseStairFacing==0,"Nach vier Drehungen wieder wie zu Beginn");  // ↳ Volle Drehung.
        Overhead();yield return 0;Aim(a.X+4.5f,a.Z+4.5f,0);  // ↳ Zeiger am Südrand, die Stufen reichten aus dem Raum.
        Must(StairTarget?.At==a.Offset(4,3)&&StairTry.Reason=="Steht nicht ganz in einem Raum.","Treppe am Rand · "+StairTry.Reason);  // ↳ Grund des Kerns schon am Zeiger.
        Click(At(a.X+4.5f,a.Z+4.5f));yield return 0;Must(HouseDraft.Flights.Count==0&&Note=="Steht nicht ganz in einem Raum.","Treppe am Rand abgelehnt · "+Note);  // ↳ Nichts gesetzt, Grund im Statusbereich.
        Click(At(a.X+4.5f,a.Z+1.5f));yield return 0;  // ↳ Zeiger in der Nordhälfte: Stufen 0 bis 3, der Austritt läge oben vor der Nordwand im Freien.
        Must(HouseDraft.StairAt(a.Offset(4,0),0) is {} north&&north.Exit==a.Offset(4,-1)&&HouseQuote.Reason=="Gerade Treppe im Erdgeschoss: Über der Treppe fehlt ein Raum im Obergeschoss. Ziehe dort einen Raum über Treppe und Austritt auf.",  // ↳ Unten passt sie, oben fehlt der Raum.
            "Treppe ohne Raum am Austritt · "+HouseQuote.Reason);  // ↳ Meldet den Grund.
        Click(At(a.X+4.5f,a.Z+1.5f));yield return 0;Must(HouseDraft.Flights.Count==0&&Note=="Gerade Treppe · Eiche abgebaut. Abbau kostet nichts.","Klick auf die Treppe baut sie ab · "+Note);  // ↳ Abbau ohne Kosten.
        Aim(a.X+4.5f,a.Z+2.5f,0);Must(StairTarget?.At==a.Offset(4,1)&&StairTry.Reason==""&&HouseShown.Flights.Count==1,"Treppe passt am Zeiger · "+StairTry.Reason);  // ↳ Vorschau im Entwurf.
        Click(At(a.X+4.5f,a.Z+2.5f));yield return 0;  // ↳ Stufen 1 bis 4, Antritt auf 4,5 und Austritt oben auf 4,0.
        var raise=HouseQuote;var expected=V.QuoteHome(Shell(a));  // ↳ Voranschlag im Fenster und im Kern.
        Must(HouseDraft.Same(Shell(a))&&raise.Ok&&raise.Cost==expected.Cost&&raise.Bill is {Walls:34,Doors:1,Windows:1,FloorArea:48,SlabArea:48,Stairs:1,RoofArea:48}&&!Ui.Locked("Haus bauen"),  // ↳ Genau die Aufstockung der Kernprobe.
            $"Aufstockung mit der Maus · {raise.Reason} · {raise.Cost} statt {expected.Cost}");  // ↳ Meldet die Abweichung.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Abrechnung mit Decke und Treppe.

        // 5 · Von oben liegt über der Treppe die Öffnung. Ein Klick dort baut die Treppe darunter ab, Strg + Z holt sie zurück.
        Choose("hausgeschoss",1);yield return 0;Click(At(a.X+4.5f,a.Z+2.5f,S));yield return 0;  // ↳ Klick in die Treppenöffnung oben.
        Must(HouseDraft.Flights.Count==0&&Note=="Gerade Treppe · Eiche abgebaut. Abbau kostet nichts."&&HouseQuote.Reason.StartsWith("Raum ohne Zugang im Obergeschoss",StringComparison.Ordinal),  // ↳ Oben fehlt wieder der Zugang.
            "Abbau von oben · "+Note+" · "+HouseQuote.Reason);  // ↳ Meldet die Abweichung.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.Same(Shell(a)),"Strg + Z holt die Treppe zurück");  // ↳ Wieder die ganze Aufstockung.

        // 6 · Hausmodell je Geschoss: oben die Wände des Obergeschosses ohne Decke und Dach, niedrige Wände schneiden das gewählte
        // Geschoss, unten nur das Erdgeschoss mit der Treppe, beim Dach das ganze Haus.
        Hit("Raum");yield return 0;var upper=DraftBox();  // ↳ Obergeschoss gewählt.
        Must(upper.End.Y>S+Architecture.HomeWall-.05f&&upper.End.Y<S+Architecture.HomeWall+.2f,$"Modell bis zum Obergeschoss · {upper.End.Y}");  // ↳ Wände oben, keine Decke und kein Dach.
        Hit("Wandhöhe");yield return 0;var low=DraftBox();  // ↳ Niedrige Wände.
        Must(HouseShownView==HouseView.Low&&low.End.Y>S+Architecture.HomeLow-.1f&&low.End.Y<S+Architecture.HomeLow+.1f,$"Niedrige Wände oben · {low.End.Y}");  // ↳ Schnitt in Brüstungshöhe des Obergeschosses.
        Hit("Wandhöhe");yield return 0;Choose("hausgeschoss",0);yield return 0;var lower=DraftBox();  // ↳ Hohe Wände, Erdgeschoss gewählt.
        Must(lower.End.Y>Architecture.HomeWall&&lower.End.Y<S+1.2f,$"Nur das Erdgeschoss mit Treppe · {lower.End.Y}");  // ↳ Die Treppe ragt über die Wände, das Obergeschoss fehlt.
        void Aside(){World.Focus(new(a.X+4,0,a.Z+3),13);World.Pitch=.72f;World.Yaw=.55f;World.Camera(V,0,true);ShowPlan();}  // ↳ Schrägblick von Südosten für die Bildproben.
        Aside();yield return 0;Shot("geschosstreppe");  // ↳ Bildprobe der Treppe im Erdgeschoss ohne Obergeschoss.
        Hit("Dach");yield return 0;var roofed=DraftBox();  // ↳ Beim Dach das ganze Haus.
        Must(HouseShownView==HouseView.Full&&roofed.End.Y>S+HouseRoof.EaveHeight+.5f,$"Ganzes Haus mit Dach · {roofed.End.Y}");  // ↳ Dach über dem Obergeschoss.
        Aside();yield return 0;Shot("geschossdach");Overhead();yield return 0;  // ↳ Bildprobe des aufgestockten Entwurfs, dann wieder von oben.

        // 7 · „Haus bauen“ bucht genau den Voranschlag. Das gebaute Haus steht mit Dach über dem Obergeschoss im Hof.
        decimal money=V.F.Money,spent=V.F.Log.Expense.GetValueOrDefault("Hofausbau");Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Kasse vorher, dann der Bau.
        Must(V.OwnHouse?.Id==home&&V.OwnHouse.House is {TopLevel:1} built&&built.Flights.Count==1&&V.F.Money==money-raise.Cost&&V.F.Log.Expense.GetValueOrDefault("Hofausbau")==spent+raise.Cost,  // ↳ Genau der Voranschlag.
            $"Aufgestockt · {Note} · {money-V.F.Money} statt {raise.Cost}");  // ↳ Meldet die Abweichung.
        Open("");World.Display(V,0,false);yield return 0;  // ↳ Fenster zu, gebautes Haus im Hof.
        Must(HomeTop()>S+HouseRoof.EaveHeight+.5f&&World.HomeShownLevel==-1,$"Gebautes Haus mit Dach · {HomeTop()} · {World.HomeShownLevel}");  // ↳ Von außen mit Dach.

        // 8 · Einrichten oben: Doppelbett mit der Maus auf der Höhe des Obergeschosses, Kauf, Hingehen nur im Erdgeschoss.
        Inspect(home,false);yield return 0;yield return 0;Hit("Haus einrichten");yield return 0;yield return 0;  // ↳ Reiter „Einrichten“.
        Must(HouseFurnish&&HouseLevel==0,"Einrichten im zuletzt gewählten Erdgeschoss · "+HouseLevel);  // ↳ Die Wahl gilt für alle Reiter.
        Choose("hausgeschoss",1);yield return 0;Must(HouseLevel==1,"Einrichten oben");  // ↳ Dieselbe Geschosswahl wie beim Bauen.
        Type("einrichten.suche","Doppelbett");yield return 0;Ui.DismissEdit();Hit("Stück Doppelbett");yield return 0;  // ↳ Bett in die Hand.
        Must(FurnishHeld==Code("doppelbett")&&FurnishFacing==0,"Doppelbett in der Hand · "+FurnishHeld);  // ↳ Erste Variante.
        Overhead();yield return 0;Aim(a.X+.5f,a.Z+.5f,S);  // ↳ Nordwestecke des Schlafzimmers oben.
        Must(FurnishTarget is {Level:1} spot&&spot.At==a&&FurnishTry.Reason=="","Bett passt oben · "+FurnishTry.Reason);  // ↳ Im gewählten Geschoss.
        Click(At(a.X+.5f,a.Z+.5f,S));yield return 0;  // ↳ Aufstellen.
        Must(HouseDraft.Item(1) is {Level:1} bed&&bed.Piece==Code("doppelbett")&&bed.At==a&&FurnishPick==1,"Doppelbett oben aufgestellt");  // ↳ Danach gewählt.
        var bedKind=FurnitureCatalog.Find("doppelbett")!;money=V.F.Money;Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Kauf.
        Must(V.F.Money==money-bedKind.Price&&V.OwnHouse!.House!.Item(1) is {Level:1}&&FurnishPick==1,"Bett oben gekauft · "+Note);  // ↳ Katalogpreis.
        Must(Ui.Locked("Hingehen")&&Ui.TipFor("Hingehen")=="Steht im Obergeschoss. Hinauf geht es nur für eine Tätigkeit im Haus.","Hingehen oben gesperrt · "+Ui.TipFor("Hingehen"));  // ↳ Grund im Fenster.
        Must(V.VisitPiece(1).Message.StartsWith("Doppelbett steht im Obergeschoss.",StringComparison.Ordinal)&&!V.Busy,"Kein Gang nach oben · "+V.VisitPiece(1).Message);  // ↳ Grund im Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karte des Betts oben.
        Choose("hausgeschoss",0);yield return 0;Must(FurnishPick==0,"Der Geschosswechsel hebt die Wahl auf");  // ↳ Unten steht das Bett nicht.
        var full=Furnished(a);var rest=V.QuoteHome(full);Must(rest.Ok&&rest.Bill.Pieces==3&&V.BuildHome(full,rest).Ok,"Wanne und Leseecke oben · "+rest.Reason);  // ↳ Die übrigen drei Stücke über den Kern.
        Open("");World.Display(V,0,false);yield return 0;  // ↳ Gebautes Haus mit Möbeln.
        var inside=World.HomeModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung");  // ↳ Möbel im Hausmodell.
        Must(inside is {Mesh:{} pieces}&&pieces.GetAabb().Position.Y>S,"Möbel oben um ein Geschoss gehoben · "+inside?.Mesh?.GetAabb());  // ↳ Alle vier Stücke stehen auf dem Boden oben.

        // 9 · Wohnen: Räume oben nennen ihr Geschoss, die Wahl wechselt das Geschoss, der Umzug führt ins Bett oben.
        OpenLiving();yield return 0;yield return 0;var plan=V.OwnHouse!.House!;int bath=plan.RoomAt(a.Offset(6,0),1);  // ↳ Reiter „Wohnen“ am gebauten Haus.
        Must(plan.RoomName(plan.RoomAt(a,1))=="Schlafzimmer"&&plan.RoomName(bath)=="Bad"&&Ui.HasAction("Raum Bad")&&Ui.TipFor("Raum Schlafzimmer").Contains("   ·   Obergeschoss   ·   ",StringComparison.Ordinal),  // ↳ Name, Größe und Geschoss.
            "Räume oben · "+Ui.TipFor("Raum Schlafzimmer"));  // ↳ Meldet die Zeile.
        Hit("Raum Bad");yield return 0;Must(LivingRoom==bath&&HouseLevel==1,"Die Wahl des Bads wechselt ins Obergeschoss");  // ↳ Geschoss folgt dem Raum.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Raumkarte oben.
        Hit("Hier wohnen");yield return 0;Must(V.S.MovedIn&&V.HomeBed?.Id==1,"Umzug ins Bett oben · "+Note);  // ↳ Schlafplatz im Obergeschoss.

        // 10 · Baden oben: Gang zum Antritt, sichtbar die Treppe hinauf mit steigendem Boden, Schnitt und Kamera im Geschoss der Figur,
        // Laden mitten auf der Treppe, verborgen in der Wanne, sichtbar wieder hinab und unten der Schnitt im Erdgeschoss.
        Open("");V.S.Body=V.S.Body with{Fatigue=60};V.Advance(1/Valley.ClockRate);OpenLiving();yield return 0;yield return 0;  // ↳ Müde genug für eine Pause. Die Handgriffe gelten je Spielminute, darum eine Minute später.
        Must(!Ui.Locked("Im Haus baden")&&!Ui.Locked("Im Haus lesen"),"Pausen oben bereit · "+Ui.TipFor("Im Haus baden"));  // ↳ Wanne und Sessel oben erreichbar.
        Hit("Im Haus baden");yield return 0;Open("");Paused=true;  // ↳ Die Probe führt die Zeit selbst.
        var job=V.Player.Jobs.FirstOrDefault();var foot=a.Offset(4,5);  // ↳ Auftrag und Antritt der Treppe.
        Must(job is {Tool:"bathe",Piece:2,Climb:>0}&&job.Goal==foot&&plan.Approach(plan.Item(2)!)==(foot,job.Climb),$"Baden oben am Antritt vorgemerkt · {job?.Goal} · {job?.Climb}");  // ↳ Ziel im Erdgeschoss, Meter hinauf im Auftrag.
        double up=Valley.ClimbSeconds(job!),length=Valley.Length(job!);  // ↳ Zeit hinauf und ganze Dauer.
        World.Track(V.Player);World.Distance=14;World.Pitch=1.1f;  // ↳ Die Kamera folgt der Figur.
        // Im angehaltenen Spiel behält die Figur ihre letzte Drehung. Sie läuft darum vor jeder Messung eine halbe Spielminute
        // weiter und dreht sich dabei in Gehrichtung, gemessen wird danach im angehaltenen Bild.
        IEnumerable<int> Settle(){Paused=false;for(int i=0;i<30;i++)yield return 0;Paused=true;yield return 0;yield return 0;}  // ↳ Weiterlaufen, dann anhalten und messen.
        Until(()=>V.Player.Next==null&&V.Player.Action=="bathe"&&Person.Stairway(V,V.Player) is {Moving:true,Floor:>1.2f});foreach(var frame in Settle())yield return frame;  // ↳ Halb oben auf den Stufen, danach folgt noch der Weg oben zur Wanne.
        var actor=World.Actor(V.Player);var way=Person.Stairway(V,V.Player);  // ↳ Gezeichnete Figur und Lage auf der Treppe.
        Must(way is {Moving:true} rising&&rising.Floor>.3f&&rising.Floor<S-.3f&&actor.Visible&&actor.OnStairs&&actor.DrawnPose=="walk"&&actor.Basis.Z.Dot(Vector3.Forward)>.9f&&  // ↳ Geht nach Norden die Stufen hinauf.
            Math.Abs(actor.Position.Y-floor-rising.Floor-.02f)<.03f&&World.HomeShownLevel==0&&Math.Abs(World.Target.Y-World.Rise(World.Target.X,World.Target.Z)-rising.Floor)<.01f&&!World.HomeFaded(V),  // ↳ Höhe, Schnitt im Erdgeschoss, Kamera an der Figur und das offene Haus sichtbar.
            $"Auf der Treppe hinauf · {way} · sichtbar {actor.Visible} · {actor.DrawnPose} · Blick {actor.Basis.Z} · Höhe {actor.Position.Y-floor} · Schnitt {World.HomeShownLevel} · Kamera {World.Target} · Haus ausgeblendet {World.HomeFaded(V)}");  // ↳ Meldet die Lage.
        Shot("geschossaufstieg");  // ↳ Bildprobe der Figur auf den Stufen.
        var before=way!.Value;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Open("");World.Track(V.Player);for(int i=0;i<12;i++)yield return 0;  // ↳ Laden mitten auf der Treppe.
        actor=World.Actor(V.Player);way=Person.Stairway(V,V.Player);  // ↳ Neu gebaute Figur.
        Must(way is {Moving:true} loaded&&Math.Abs(loaded.Floor-before.Floor)<.01f&&loaded.Point.DistanceTo(before.Point)<.01f&&actor.Visible&&actor.OnStairs&&Math.Abs(actor.Position.Y-floor-before.Floor-.02f)<.03f,  // ↳ Dieselbe Stufe nach dem Laden.
            $"Nach dem Laden auf der Treppe · {way} statt {before} · Höhe {actor.Position.Y-floor}");  // ↳ Meldet die Lage.
        Until(()=>V.Player.Work>=up+1);for(int i=0;i<12;i++)yield return 0;actor=World.Actor(V.Player);float shell3d=HomeTop();  // ↳ Oben in der Wanne.
        Must(Person.Stairway(V,V.Player) is {Moving:false,Level:1} bathing&&Math.Abs(bathing.Floor-S)<1e-3f&&!actor.Visible&&World.HomeShownLevel==1&&shell3d<S+Architecture.HomeWall+.2f&&shell3d>S+Architecture.HomeWall-.05f&&  // ↳ Schnitt über dem Obergeschoss.
            World.HomeModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {Mesh:not null}&&Math.Abs(World.Target.Y-World.Rise(World.Target.X,World.Target.Z)-S)<.01f&&!World.HomeFaded(V),  // ↳ Möbel oben sichtbar, Kamera ein Geschoss höher, Haus nicht ausgeblendet.
            $"Oben in der Wanne · {Person.Stairway(V,V.Player)} · sichtbar {actor.Visible} · Schnitt {World.HomeShownLevel} · {shell3d} · Kamera {World.Target} · Haus ausgeblendet {World.HomeFaded(V)}");  // ↳ Meldet die Lage.
        Shot("geschossoben");  // ↳ Bildprobe des offenen Obergeschosses mit Möbeln.
        Until(()=>V.Player.Work>length-up&&Person.Stairway(V,V.Player) is {Moving:true,Floor:<1.7f});foreach(var frame in Settle())yield return frame;actor=World.Actor(V.Player);  // ↳ Nach dem Weg oben halb die Stufen hinab.
        Must(Person.Stairway(V,V.Player) is {Moving:true} falling&&falling.Floor>.3f&&falling.Floor<S-.3f&&actor.Visible&&actor.OnStairs&&actor.Basis.Z.Dot(Vector3.Back)>.9f,  // ↳ Geht nach Süden hinab.
            $"Auf der Treppe hinab · {Person.Stairway(V,V.Player)} · Blick {actor.Basis.Z}");  // ↳ Meldet die Lage.
        Paused=false;Drain();for(int i=0;i<12;i++)yield return 0;actor=World.Actor(V.Player);  // ↳ Bis zum Ende des Bads.
        Must(actor.Visible&&!actor.OnStairs&&V.Player.At==foot&&V.Message.StartsWith("Baden beendet",StringComparison.Ordinal)&&World.HomeShownLevel==0&&  // ↳ Unten am Antritt.
            World.HomeModel?.GetNodeOrNull<MeshInstance3D>("Einrichtung") is {Mesh:null}&&HomeTop()<S+1.2f&&!World.HomeFaded(V),  // ↳ Das Obergeschoss samt Möbeln ausgeblendet, das Erdgeschoss sichtbar.
            $"Unten nach dem Bad · {V.Message} · Schnitt {World.HomeShownLevel} · {HomeTop()} · Haus ausgeblendet {World.HomeFaded(V)}");  // ↳ Meldet die Lage.

        // 11 · Lesen im Ohrensessel oben: hinauf, Sitzen mit Blick nach Süden auf dem Boden oben, Laden im Sitzen, aufstehen und hinab.
        V.S.Body=V.S.Body with{Fatigue=60};V.Advance(1/Valley.ClockRate);OpenLiving();yield return 0;yield return 0;Hit("Im Haus lesen");yield return 0;Open("");  // ↳ Wieder müde, eine Spielminute später lesen.
        Must(V.Player.Jobs.FirstOrDefault() is {Tool:"read",Piece:3,Climb:>0} read&&read.Goal==foot,"Lesen oben am Antritt vorgemerkt");  // ↳ Ohrensessel oben.
        var armchair=plan.Item(3)!;  // ↳ Sessel im Schlafzimmer, Blick nach Süden.
        foreach(var frame in SeatCheck("Lesen oben","geschosslesen",new(armchair.X+.5f,0,armchair.Z+.5f),Vector3.Back,.51f,floor+S+.02f))yield return frame;  // ↳ Sitzhöhe und Boden oben, vor und nach dem Laden.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK GESCHOSSE IM SPIEL · Geschosswahl in drei Reitern · Raum oben mit Vorschau im Obergeschoss, Gründe gegen Raum über dem Freien, Tür ins Freie und fehlenden Zugang · ",  // ↳ Geschosse und Gründe.
            $"Trennwand, Tür und Fenster oben · Treppe in Form und Ausführung, R und Drehen, Gründe am Rand und ohne Raum am Austritt, Abbau von unten und von oben mit Strg + Z · ",  // ↳ Treppenwerkzeug.
            $"Aufstockung für {Euro.Show(raise.Cost)} genau zum Voranschlag · Modell je Geschoss mit niedrigen Wänden und Dach · Bett oben mit der Maus, Hingehen gesperrt, Möbel ein Geschoss höher · ",  // ↳ Bau und Einrichtung.
            $"Räume oben beim Wohnen, Umzug ins Bett oben · Baden oben mit Aufstieg, Laden auf der Treppe, Schnitt und Kamera im Geschoss der Figur · Lesen im Ohrensessel oben mit Laden · {regions} Bedienflächen ohne Überlagerung");  // ↳ Wohnen und Flächen.
    }  // ↳ Ende von StoreyChecks
}  // ↳ Ende von Main
