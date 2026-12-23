using Godot;  // ↳ Zeiger, Sichtstrahl und Modelle.
using Bloom;  // ↳ Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um den Hausbau.
{  // ↳ Beginn von Main
    // Hausbau im Spiel (BP-021.25 bis 021.27, BP-014.03). Geprüft werden der Verweis „Eigenheim“ am Landhaus auch bei großer Schrift, das
    // Fenster mit zehn Werkzeugen samt Treppe, Raum, Tür und Fenster mit der Maus auf der Karte, Strg + Z und „Wiederholen“, Boden,
    // Wandbelag und Fassade für den ganzen Raum, die falsche Wandseite, das Dach, das Entwurfsmodell in drei Ansichten,
    // Esc während eines Zugs, „Bauen“ mit Buchung, das gebaute Haus in der Welt und beim Zielen, „Umbauen“ am Eigenheim
    // mit einem zweiten Raum, Speichern und Laden sowie die Hofsuche und die Hilfe F1. Am Ende gelten die Bedienregeln.
    IEnumerable<int> HouseChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Hausbau";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        V.F.Money=5000;  // ↳ Geld für Bau und Umbau.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.

        // Bauplatz: Wohnraum 4 × 3 m mit Haustür im Süden, später eine Küche 3 × 3 m im Osten mit Innentür.
        static HousePlan First(Cell a)=>HousePlan.Empty.WithRoom(a,a.Offset(3,2)).WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.Door);  // ↳ Erster Bau.
        static HousePlan Second(Cell a)=>First(a).WithRoom(a.Offset(4,0),a.Offset(6,2)).WithOpening(new(a.X+4,a.Z+2,false),HouseOpening.Door);  // ↳ Umbau.
        var door=V.Home.Door;Cell? lot=null;  // ↳ Suche vom Landhaus aus.
        foreach(var c in from x in Enumerable.Range(-HouseRim,2*HouseRim-8) from z in Enumerable.Range(-HouseRim,2*HouseRim-5)  // ↳ Jede Lage mit Platz für beide Räume.
                orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z))  // ↳ Die nächste Lage zuerst.
            if(V.QuoteHome(First(c)).Ok&&V.QuoteHome(Second(c)).Ok){lot=c;break;}  // ↳ Beide Stufen baubar.
        Must(lot!=null,"Kein Bauplatz für das Eigenheim");  // ↳ Der Starthof hat Platz.
        var a=lot!.Value;  // ↳ Nordwestecke des Wohnraums.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Planen.

        // 1 · Eigenes Landhaus → „Eigenheim“. Das Fenster beginnt leer, „Bauen“, „Rückgängig“ und „Verwerfen“ sind gesperrt.
        Inspect(V.Home.Id,false);yield return 0;yield return 0;  // ↳ Karte des eigenen Landhauses.
        Must(Ui.HasAction("Eigenheim")&&Ui.RoleOf("Eigenheim")!=FaceRole.Primary,"Verweis Eigenheim am Landhaus");  // ↳ Flacher Verweis neben „Gestalten“.
        int text=Desk.Text;Desk.Text=120;yield return 0;Ui.AuditPremium();Desk.Text=text;yield return 0;  // ↳ Auch bei größter Schrift ohne Überlagerung.
        Hit("Eigenheim");yield return 0;yield return 0;  // ↳ Öffnet den Hausbau.
        Must(Panel==HouseTool&&Tool==HouseTool&&HouseDraft.WallKeys.Count==0&&HouseMode=="raum","Hausbau offen");  // ↳ Fenster und Werkzeug.
        Must(Ui.Locked("Haus bauen")&&Ui.TipFor("Haus bauen")=="Ziehe zuerst einen Raum auf."&&Ui.Locked("Rückgängig")&&Ui.Locked("Verwerfen")&&Ui.HasAction("Zum Bauen"),"Leerer Entwurf · "+Ui.TipFor("Haus bauen"));  // ↳ Sperrgründe.
        foreach(var mode in HouseModes)Must(Ui.HasAction(mode switch{"raum"=>"Raum","wand"=>"Wand","abriss"=>"Abriss","tuer"=>"Tür","fenster"=>"Fenster","boden"=>"Boden","wandbelag"=>"Wandbelag","fassade"=>"Fassade","treppe"=>"Treppe",_=>"Dach"}),"Werkzeug "+mode);  // ↳ Zehn Werkzeuge samt Treppe (BP-021.31).
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das leere Fenster.

        // Kamera steil über dem Bauplatz, das Haus links vom Fenster.
        Overhead(6);yield return 0;  // ↳ Blick fast senkrecht von oben.
        Vector2 At(float x,float z,float y=0)=>World.Eye.UnprojectPosition(World.OnGround(new(x,0,z))+Vector3.Up*y);  // ↳ Bildpunkt eines Hofpunkts.
        void Drag(Vector2 p,Vector2 q){  // ↳ Drücken und Loslassen wie mit der Maus.
            Must(!Ui.Covered(p)&&!Ui.Covered(q),$"Zeiger verdeckt {p} {q}");  // ↳ Beide Punkte liegen auf der Karte.
            MouseAt(p);MouseAt(q,false);  // ↳ Druck und Loslassen.
        }  // ↳ Ende von Drag
        void Click(Vector2 p)=>Drag(p,p);  // ↳ Klick an einer Stelle.
        void Overhead(float east){World.Focus(new(a.X+east,0,a.Z+1.5f),16);World.Pitch=1.53f;World.Yaw=0;World.Camera(V,0,true);}  // ↳ Steil von oben, das Haus links vom Fenster.
        void Aside(){World.Focus(new(a.X+3.5f,0,a.Z+1.5f),15);World.Pitch=.62f;World.Yaw=.7f;World.Camera(V,0,true);ShowPlan();}  // ↳ Schrägblick von Südosten für die Bildprobe.

        // 2 · Raum von Ecke zu Ecke. Ein Zug ohne Fläche baut nichts, Esc bricht einen laufenden Zug ab.
        Drag(At(a.X,a.Z),At(a.X+4,a.Z));yield return 0;  // ↳ Nur eine Linie.
        Must(HouseDraft.WallKeys.Count==0&&Note.StartsWith("Ziehe den Raum von Ecke zu Ecke",StringComparison.Ordinal),"Raum ohne Fläche · "+Note);  // ↳ Hinweis statt Wand.
        MouseAt(At(a.X,a.Z));Must(HouseFrom==(a.X,a.Z),"Zug begonnen");KeyPress(Key.Escape);yield return 0;  // ↳ Esc mitten im Zug.
        Must(HouseFrom==null&&Panel==HouseTool,"Esc bricht nur den Zug ab");MouseAt(At(a.X+4,a.Z+3),false);yield return 0;  // ↳ Das Loslassen danach baut nichts.
        Must(HouseDraft.WallKeys.Count==0,"Loslassen nach Esc");  // ↳ Kein Raum.
        Drag(At(a.X,a.Z),At(a.X+4,a.Z+3));yield return 0;  // ↳ Wohnraum 4 × 3 m.
        Must(HouseDraft.RoomCount==1&&HouseDraft.Cells.Count==12&&HouseDraft.WallKeys.Count==14&&CanUndoHouse,"Raum gezogen");  // ↳ Vierzehn Meter Wand.
        Must(HouseQuote is {Ok:false,Reason:"Setze eine Haustür in eine Außenwand."}&&Ui.Locked("Haus bauen"),"Ohne Haustür gesperrt · "+HouseQuote.Reason);  // ↳ Sperrgrund aus dem Kern.
        ShowPlan();Must(World.HomeDraftModel is {} open&&open.Name=="Hausentwurf"&&open.GetAabb().End.Y<Architecture.HomeWall+.2f,"Offener Entwurf ohne Dach");  // ↳ Wände ohne Decke und Dach.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster mit Sperrgrund.

        // 3 · Tür und Fenster auf der Wandkrone. Ein zweiter Klick nimmt das Fenster wieder heraus, Strg + Z und „Wiederholen“.
        Hit("Tür");yield return 0;Must(HouseMode=="tuer","Werkzeug Tür");  // ↳ Wählt das Werkzeug.
        var south=At(a.X+1.5f,a.Z+3,Architecture.HomeWall);AimHouse(south);  // ↳ Mitte der Wandkrone im Süden.
        Must(HouseAim?.Wall==new WallKey(a.X+1,a.Z+3,true),"Ziel auf der Südwand · "+HouseAim);  // ↳ Das Wandstück unter dem Zeiger.
        Click(south);yield return 0;  // ↳ Setzt die Haustür.
        Must(HouseDraft.FrontDoor==new WallKey(a.X+1,a.Z+3,true)&&HouseQuote.Ok&&!Ui.Locked("Haus bauen"),"Haustür · "+HouseQuote.Reason);  // ↳ Jetzt baubar.
        Hit("Fenster");yield return 0;var east=At(a.X+4,a.Z+1.5f,Architecture.HomeWall);var pane=new WallKey(a.X+4,a.Z+1,false);  // ↳ Ostwand.
        Click(east);yield return 0;Must(HouseDraft.OpeningAt(pane)==HouseOpening.Window,"Fenster gesetzt");  // ↳ Fenster nach Osten.
        Click(east);yield return 0;Must(HouseDraft.OpeningAt(pane)==HouseOpening.None,"Fenster entfernt");  // ↳ Gleiches Werkzeug, gleiche Stelle.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.OpeningAt(pane)==HouseOpening.Window&&CanRedoHouse,"Strg + Z");  // ↳ Schritt zurück.
        Hit("Wiederholen");yield return 0;Must(HouseDraft.OpeningAt(pane)==HouseOpening.None,"Wiederholen");  // ↳ Schritt wieder vor.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.OpeningAt(pane)==HouseOpening.Window,"Fenster zurück");  // ↳ Mit Fenster weiter.

        // 4 · Beläge in Art und Farbton: taubenblaue Fliesen im ganzen Raum, Tapete in Salbei innen, Klinker außen.
        // Ein gleichnamiger Farbton bleibt beim Wechsel der Art erhalten. Die falsche Seite ändert nichts.
        int Kind(HouseRange[] list,string id)=>Array.FindIndex(list,r=>r.Id==id);  // ↳ Stelle einer Art in der linken Liste.
        int Tone(HouseRange[] list,string id){var r=list[HouseCatalog.RangeIndex(list,id)];return Array.FindIndex(r.Shades,s=>r.Id+"."+s.Id==id);}  // ↳ Stelle eines Farbtons in der rechten Liste.
        Hit("Boden");yield return 0;Choose("hausboden",Kind(HouseCatalog.FloorRanges,"fliesen"));yield return 0;  // ↳ Fliesen gewählt.
        Must(HouseFloor=="fliesen.sandstein","Fliesen im ersten Farbton · "+HouseFloor);  // ↳ Eiche gibt es als Fliese nicht.
        Choose("hausbodenton",Tone(HouseCatalog.FloorRanges,"fliesen.taubenblau"));yield return 0;  // ↳ Farbton Taubenblau.
        Click(At(a.X+2.5f,a.Z+1.5f));yield return 0;  // ↳ Klick in den Raum.
        Must(HouseDraft.Cells.All(c=>HouseDraft.FloorAt(c)=="fliesen.taubenblau"),"Taubenblaue Fliesen im ganzen Raum");  // ↳ Ganzer Raum.
        Hit("Wandbelag");yield return 0;Choose("hauswandton",Tone(HouseCatalog.CoveringRanges,"tapete.salbei"));yield return 0;  // ↳ Tapete in Salbei.
        Choose("hauswand",Kind(HouseCatalog.CoveringRanges,"farbputz"));yield return 0;Must(HouseCover=="farbputz.salbei","Salbei bleibt beim Wechsel zu Farbputz · "+HouseCover);  // ↳ Gleichnamiger Farbton.
        Choose("hauswand",Kind(HouseCatalog.CoveringRanges,"tapete"));yield return 0;Must(HouseCover=="tapete.salbei","Zurück zur Tapete in Salbei · "+HouseCover);  // ↳ Und zurück.
        var inner=At(a.X+2.5f,a.Z+2.8f);var outer=At(a.X+2.5f,a.Z+3.4f);  // ↳ Boden innen und außen neben der Südwand, außen so weit weg, dass der Strahl nicht über die Wandkrone geht.
        string before=HouseDraft.Signature;Click(outer);yield return 0;  // ↳ Wandbelag außen.
        Must(HouseDraft.Signature==before&&Note=="Das ist eine Außenseite. Wähle Fassade.","Wandbelag nicht außen · "+Note);  // ↳ Hinweis statt Belag.
        Click(inner);yield return 0;  // ↳ Innenseite.
        Must(HouseDraft.RoomSides(0).All(s=>HouseDraft.SideAt(s)=="tapete.salbei"),"Salbei an allen Innenseiten");  // ↳ Ganzer Raum.
        Hit("Fassade");yield return 0;Choose("hausfassade",Kind(HouseCatalog.CoveringRanges,"klinker"));yield return 0;  // ↳ Klinker gewählt.
        Click(outer);yield return 0;  // ↳ Außenseite.
        Must(HouseFacade=="klinker.rot"&&HouseDraft.FacadeSides().All(s=>HouseDraft.SideAt(s)=="klinker.rot"),"Klinker an der ganzen Fassade");  // ↳ Alle Außenseiten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster mit Belagwahl.

        // 5 · Dach und Ansichten: Schiefer gilt sofort, das Dach zeigt das ganze Haus, „Wände tief“ senkt die Wände.
        Hit("Dach");yield return 0;Choose("hausdach",Kind(HouseCatalog.RoofRanges,"schiefer"));yield return 0;  // ↳ Schiefer gewählt.
        Must(HouseDraft.RoofMaterial=="schiefer.grau"&&HouseShownView==HouseView.Full&&Ui.Locked("Wandhöhe"),"Schieferdach und ganze Ansicht");  // ↳ Dach ohne Klick.
        ShowPlan();Must(World.HomeDraftModel is {} full&&full.GetAabb().End.Y>Architecture.HomeWall+1,"Entwurf mit Dach");  // ↳ Dach über den Wänden.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster beim Dach.
        Aside();yield return 0;Shot("hausentwurf");Overhead(6);yield return 0;  // ↳ Bildprobe des Entwurfs mit Dach, danach wieder von oben.
        Hit("Raum");yield return 0;Hit("Wandhöhe");yield return 0;  // ↳ Niedrige Wände.
        Must(HouseLow&&HouseShownView==HouseView.Low,"Wände tief");ShowPlan();  // ↳ Ansicht gewechselt.
        Must(World.HomeDraftModel is {} low&&low.GetAabb().End.Y<Architecture.HomeLow+.2f,"Niedrige Wände");  // ↳ Wände auf Brusthöhe.
        Aside();yield return 0;Shot("hausoffen");Overhead(6);yield return 0;Hit("Wandhöhe");yield return 0;  // ↳ Bildprobe der tiefen Wände, dann zurück.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Planen ändert den Hof nicht");  // ↳ Nur der Entwurf ist neu.

        // 6 · Bauen: Der Betrag des Voranschlags geht in den Hofausbau, das Haus steht in der Welt und lässt sich anklicken.
        var quote=HouseQuote;decimal money=V.F.Money;var built=HouseDraft;  // ↳ Stand vor dem Bau.
        Must(Ui.HasAction("Haus bauen")&&Ui.RoleOf("Haus bauen")==FaceRole.Primary,"Bauen ist die Hauptschaltfläche");  // ↳ Die Hauptaktion.
        Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Baut.
        Must(V.OwnHouse is {House:{} h}&&h.Same(built)&&V.F.Money==money-quote.Cost&&Note==$"Eigenheim gebaut   ·   1 Raum   ·   −{Euro.Show(quote.Cost)}","Eigenheim gebaut · "+Note);  // ↳ Gebucht und gebaut.
        int home=V.OwnHouse!.Id;  // ↳ Nummer des Hauses.
        Must(Panel==HouseTool&&!HouseChanged&&HouseQuote.Reason=="Der Entwurf entspricht dem gebauten Haus."&&Ui.Locked("Haus bauen"),"Weiterbauen am neuen Haus");  // ↳ Das Fenster bleibt offen.
        Open("");World.Display(V,0,false);yield return 0;  // ↳ Fenster zu, Welt aktualisiert.
        Must(!World.HomeDrafting&&World.HomeDraftModel==null&&World.HomeModel is MeshInstance3D {Visible:true} shell&&shell.GetAabb().End.Y>Architecture.HomeWall+1,"Gebautes Haus in der Welt");  // ↳ Modell sichtbar.
        World.Pick(V,At(a.X+2.5f,a.Z+1.5f,1),out _,out var aimed);  // ↳ Zielen mitten auf das Haus.
        Must(aimed?.Id==home,"Haus unter dem Zeiger · "+aimed?.Kind);  // ↳ Der Sichtstrahl trifft das Eigenheim.

        // 7 · Umbauen am Eigenheim: Küche anbauen, Innentür setzen, nur Neues kostet.
        Inspect(home,false);yield return 0;yield return 0;  // ↳ Hauskarte.
        Must(Ui.HasAction("Haus umbauen"),"Umbauen am Eigenheim");Hit("Haus umbauen");yield return 0;yield return 0;  // ↳ Zurück in den Hausbau.
        Must(Panel==HouseTool&&HouseDraft.Same(built)&&!CanUndoHouse,"Umbau beginnt beim gebauten Haus");  // ↳ Kein alter Schritt.
        Hit("Raum");yield return 0;Overhead(7);yield return 0;  // ↳ Platz für den Anbau.
        Drag(At(a.X+4,a.Z),At(a.X+7,a.Z+3));yield return 0;  // ↳ Küche 3 × 3 m.
        Must(HouseDraft.RoomCount==2&&HouseQuote.Reason.StartsWith("Raum ohne Tür (3 × 3 m)",StringComparison.Ordinal),"Küche ohne Tür · "+HouseQuote.Reason);  // ↳ Jeder Raum braucht eine Tür.
        Hit("Tür");yield return 0;Click(At(a.X+4,a.Z+2.5f,Architecture.HomeWall));yield return 0;  // ↳ Innentür.
        var change=HouseQuote;  // ↳ Voranschlag des Umbaus.
        Must(change.Ok&&change.Bill.Walls==9&&change.Bill.Doors==1&&change.Bill.Windows==0&&change.Bill.FloorArea==9&&change.Cost<HouseDraft.Bill(null).Total,  // ↳ Neun Meter Wand, eine Tür und der Küchenboden.
            $"Nur Neues kostet · {change.Reason} · {change.Bill.Walls} m · {Euro.Show(change.Cost)}");  // ↳ Weniger als ein ganzer Neubau.
        money=V.F.Money;Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Umbauen.
        Must(V.OwnHouse is {House:{RoomCount:2}}&&V.OwnHouse.Id==home&&V.F.Money==money-change.Cost&&Note.StartsWith("Umbau fertig   ·   2 Räume",StringComparison.Ordinal),"Umbau · "+Note);  // ↳ Gleiche Nummer, zwei Räume.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster nach dem Umbau.
        Open("");World.Display(V,0,false);Aside();yield return 0;Shot("eigenheim");StartMenu(HouseTool);yield return 0;Overhead(7);yield return 0;  // ↳ Bildprobe des gebauten Hauses, dann zurück in den Hausbau.

        // 8 · Entwurf über Schließen und Öffnen behalten, Verwerfen mit Rücknahme, Speichern und Laden.
        Hit("Abriss");yield return 0;Click(At(a.X+5.5f,a.Z,Architecture.HomeWall));yield return 0;  // ↳ Ein Stück Nordwand der Küche.
        Must(HouseChanged&&HouseQuote.Reason.StartsWith("Offener Umriss",StringComparison.Ordinal),"Offener Umriss · "+HouseQuote.Reason);  // ↳ Der Raum ist offen.
        Open("");yield return 0;World.Display(V,0,false);Must(World.HomeModel is {Visible:true},"Ohne Fenster das gebaute Haus");  // ↳ Entwurf ausgeblendet.
        StartMenu(HouseTool);yield return 0;  // ↳ Wieder öffnen.
        Must(HouseChanged&&Note.StartsWith("Dein Entwurf ist noch da",StringComparison.Ordinal),"Entwurf behalten · "+Note);  // ↳ Hinweis auf den Entwurf.
        Hit("Verwerfen");yield return 0;Must(!HouseChanged&&CanUndoHouse,"Verwerfen");  // ↳ Zurück zum gebauten Haus.
        KeyPress(Key.Z,true);yield return 0;Must(HouseChanged,"Verwerfen lässt sich zurücknehmen");Hit("Verwerfen");yield return 0;  // ↳ Und wieder verworfen.
        var saved=V.OwnHouse!.House!;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden.
        Must(V.OwnHouse is {House:{} again}&&again.Same(saved)&&again.Signature==saved.Signature&&HouseDraft.WallKeys.Count==0,"Haus nach dem Laden");  // ↳ Grundriss, Beläge und Dach, kein alter Entwurf.

        // 9 · Hofsuche und Hilfe: Der Treffer öffnet den Hausbau, F1 erklärt ihn.
        Open("find");yield return 0;  // ↳ Hofsuche.
        var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="Grundriss";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Suchwort aus dem Hausbau.
        Hit("Treffer Hausbau");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel==HouseTool&&Tool==HouseTool,"Hofsuche führt in den Hausbau");  // ↳ Fenster offen.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic==HouseTool,"F1 im Hausbau · "+Ui.GuideTopic);  // ↳ Thema des Fensters.
        KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Hilfe und Fenster schließen.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK HAUSBAU IM SPIEL · Verweis am Landhaus auch bei 120 % Schrift · Raum, Tür und Fenster mit der Maus, Strg + Z und Wiederholen · Fliesen in Taubenblau, Tapete in Salbei über Farbputz und zurück, Klinker je für das Ganze, falsche Seite ohne Wirkung · ",  // ↳ Meldet das Ergebnis.
            $"Schieferdach, Entwurf offen, mit Dach und mit tiefen Wänden · gebaut für {Euro.Show(quote.Cost)}, in der Welt getroffen · Küche angebaut für {Euro.Show(change.Cost)} · ",  // ↳ Bau und Umbau.
            $"Entwurf behalten und verworfen, Laden · Hofsuche und F1 · {regions} Bedienflächen ohne Überlagerung");  // ↳ Wege und Flächen.
    }  // ↳ Ende von HouseChecks
}  // ↳ Ende von Main
