using Godot;  // ↳ Modelle, Oberflächen und Auswahllisten.
using Bloom;  // ↳ Euro und Spielstand des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Dachformen.
{  // ↳ Beginn von Main
    // Dachformen im Spiel (BP-021.33). Ein Haus von 8 × 6 m mit Klinkerfassade bekommt im Werkzeug „Dach“ nacheinander
    // Satteldach mit 45°, Firstrichtung Nord–Süd, Pultdach mit hoher Seite West, Mansarde und Flachdach mit Gründach. Geprüft
    // werden die Auswahllisten je Form, Giebel im Fassadenbelag bis unter die Dachfläche, die Firsthöhe des Modells wie im Kern,
    // die Attika, der Voranschlag mit Giebeln, „Bauen“ mit Buchung, das gebaute Dach in der Welt, Laden und die Bedienregeln.
    IEnumerable<int> RoofChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Dachformen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        V.F.Money=5000;int issues=Ui.FaceIssues.Count;  // ↳ Geld für den Bau, Befunde der Bedienregeln vor dieser Probe.
        static HousePlan Box(Cell a){var room=HousePlan.Empty.WithRoom(a,a.Offset(7,5)).WithOpening(new(a.X+1,a.Z+6,true),HouseOpening.Door);return room.WithCovering(room.FacadeSides(),"klinker.rot");}  // ↳ Ein Raum 8 × 6 m mit Haustür und Klinker.
        var door=V.Home.Door;Cell? lot=null;  // ↳ Suche vom Landhaus aus.
        foreach(var c in from x in Enumerable.Range(-HouseRim,2*HouseRim-9) from z in Enumerable.Range(-HouseRim,2*HouseRim-7)  // ↳ Jede Lage mit Platz für das Haus.
                orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z))  // ↳ Die nächste Lage zuerst.
            if(V.QuoteHome(Box(c)).Ok){lot=c;break;}  // ↳ Baubar mit Walmdach.
        Must(lot!=null,"Kein Bauplatz für 8 × 6 m");var a=lot!.Value;var plan=Box(a);  // ↳ Nordwestecke und Grundriss.
        int Form(string id)=>Array.FindIndex(RoofCatalog.Forms,f=>f.Id==id);  // ↳ Stelle einer Form in der Liste.
        OptionButton List(string id)=>Ui.Widget<OptionButton>(id);  // ↳ Auswahlliste des Fensters.
        float Top(MeshInstance3D model,Material finish){  // ↳ Höchster Punkt einer Oberfläche im Modell über dem Boden.
            float top=float.MinValue;var mesh=model.Mesh;  // ↳ Netz des Modells.
            for(int i=0;i<mesh.GetSurfaceCount();i++)if(mesh.SurfaceGetMaterial(i)==finish)foreach(var p in mesh.SurfaceGetArrays(i)[(int)Mesh.ArrayType.Vertex].AsVector3Array())top=Math.Max(top,p.Y);  // ↳ Alle Ecken dieser Oberfläche.
            return top;  // ↳ Ohne Oberfläche kleiner als jeder Wert.
        }  // ↳ Ende von Top
        void Aside(){World.Focus(new(a.X+4,0,a.Z+3),19);World.Pitch=.5f;World.Yaw=.75f;World.Camera(V,0,true);ShowPlan();}  // ↳ Schrägblick von Südosten für die Bildprobe.
        var brick=Architecture.HomeFinish("klinker.rot");  // ↳ Oberfläche der Fassade.

        // 1 · Werkzeug „Dach“: Dachform, Neigung und Deckung, ohne Richtung beim Walmdach. Das Walmdach trägt keinen Giebel.
        StartMenu(HouseTool);yield return 0;yield return 0;  // ↳ Hausbau offen.
        EditHouse(plan);Hit("Dach");yield return 0;yield return 0;  // ↳ Entwurf mit Klinker und Dachwerkzeug.
        Must(Panel==HouseTool&&HouseMode=="dach"&&HouseShownView==HouseView.Full&&List("hausdachform") is {Visible:true,ItemCount:8,Selected:0}&&List("hausneigung") is {Visible:true,ItemCount:3,Selected:1}&&  // ↳ Acht Formen, mittlere Neigung.
            List("hausdach") is {Visible:true,ItemCount:3}&&!Ui.FieldShown("hausfirst")&&HouseQuote is {Ok:true,Bill.GableArea:0},"Dachwerkzeug mit Walmdach · "+HouseQuote.Reason);  // ↳ Drei Steildachdeckungen, keine Richtung.
        ShowPlan();Must(World.HomeDraftModel is {} hip&&Top(hip,brick) is var wall&&Mathf.Abs(wall-Architecture.HomeWall)<.01f&&Mathf.Abs(hip.GetAabb().End.Y-(HouseRoof.EaveHeight+1.86f))<.05f,"Walmdach ohne Giebel");  // ↳ Klinker endet an der Mauerkrone.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster beim Walmdach.

        // 2 · Satteldach mit 45°: Giebel im Westen und Osten, Klinker bis unter das Dach, First 3 m über der Traufe.
        Choose("hausdachform",Form("sattel"));yield return 0;yield return 0;  // ↳ Satteldach gewählt.
        Must(HouseDraft.RoofKind.Id=="sattel"&&List("hausfirst") is {Visible:true,ItemCount:3,Selected:0}&&HouseQuote is {Ok:true,Bill.GableArea:11.16m},"Satteldach mit Giebeln · "+HouseQuote.Bill);  // ↳ Richtung automatisch.
        Choose("hausneigung",2);yield return 0;yield return 0;  // ↳ Neigung 45°.
        var steep=HouseDraft.RoofModel;ShowPlan();var gable=World.HomeDraftModel;  // ↳ Dachmodell und Entwurf.
        Must(gable!=null&&HouseDraft.RoofStep==2&&steep.Gables.Count==12&&Mathf.Abs(Top(gable,brick)-(HouseRoof.EaveHeight-.1f+3))<.02f&&  // ↳ Giebel bis unter die Untersicht.
            Mathf.Abs(gable.GetAabb().End.Y-(HouseRoof.EaveHeight+steep.Top))<.05f,$"Giebel im Klinker · {(gable==null?0:Top(gable,brick))}");  // ↳ Firsthöhe wie im Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Aside();yield return 0;Shot("dachsattel");  // ↳ Fenster beim Satteldach, Bildprobe.
        Choose("hausfirst",2);yield return 0;  // ↳ First Nord–Süd.
        Must(HouseDraft.RoofRidge=="ns"&&HouseDraft.RoofModel.Gables.Keys.All(k=>k.Wall.AlongX),"Firstrichtung Nord–Süd");  // ↳ Giebel an Nord- und Südwand.
        KeyPress(Key.Z,true);yield return 0;Must(HouseDraft.RoofRidge=="auto"&&HouseDraft.RoofStep==2,"Strg + Z bei der Richtung");  // ↳ Jeder Schritt lässt sich zurücknehmen.

        // 3 · Pultdach mit hoher Seite West, Mansarde: Richtungen und Neigungen der Form, Giebel nur, wo die Fläche über der Wand liegt.
        Choose("hausdachform",Form("pult"));yield return 0;yield return 0;  // ↳ Pultdach.
        Must(List("hausfirst") is {Visible:true,ItemCount:4}&&List("hausfirst").GetItemText(0)=="Hohe Seite Süd"&&List("hausneigung").GetItemText(2)=="Neigung 15°"&&HouseDraft.RoofStep==2,"Pultdach behält die Stufe");  // ↳ Hohe Seite statt First.
        Choose("hausfirst",1);yield return 0;  // ↳ Hohe Seite West.
        var shed=HouseDraft.RoofModel;  // ↳ Pultdach nach Westen.
        Must(HouseDraft.RoofRidge=="w"&&shed.Gables.Keys.All(k=>!(k.Wall.X==a.X+8&&!k.Wall.AlongX))&&shed.Rise(a.X,a.Z+3)>shed.Rise(a.X+8,a.Z+3),"Pultdach steigt nach Westen");  // ↳ Die Ostwand bleibt Traufe.
        Choose("hausdachform",Form("mansard"));yield return 0;yield return 0;  // ↳ Mansarddach.
        Must(List("hausneigung").GetItemText(0)=="Neigung 15°"&&HouseDraft.RoofRidge=="auto"&&HouseDraft.RoofModel.Rise(a.X+4,a.Z+1)>2.1f,"Mansarde mit steilem Unterteil");  // ↳ Neue Art der Richtung beginnt bei der Vorgabe.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Aside();yield return 0;Shot("dachmansarde");  // ↳ Fenster bei der Mansarde, Bildprobe.

        // 4 · Flachdach: keine Neigung, eigene Deckungen, Attika ringsum im Klinker, Gründach als zweite Art.
        Choose("hausdachform",Form("flach"));yield return 0;yield return 0;  // ↳ Flachdach.
        Must(HouseDraft.RoofMaterial==HouseCatalog.FlatRoof&&!Ui.FieldShown("hausneigung")&&!Ui.FieldShown("hausfirst")&&List("hausdach") is {Visible:true,ItemCount:3}&&List("hausdach").GetItemText(1)=="Gründach","Flachdach ohne Neigung");  // ↳ Kies als Vorgabe.
        Choose("hausdach",1);yield return 0;ShowPlan();var flat=World.HomeDraftModel;  // ↳ Gründach.
        Must(flat!=null&&HouseDraft.RoofMaterial=="gruen.sedum"&&Mathf.Abs(Top(flat,brick)-(HouseRoof.EaveHeight+RoofCatalog.Parapet))<.01f&&Top(flat,Architecture.HomeRoofFinish("gruen.sedum"))>HouseRoof.EaveHeight-.01f,  // ↳ Attika im Klinker, Dachfläche auf Traufhöhe.
            $"Gründach hinter der Attika · {(flat==null?0:Top(flat,brick))}");  // ↳ Höhe der Attika.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Aside();yield return 0;Shot("dachflach");  // ↳ Fenster beim Flachdach, Bildprobe.

        // 5 · Bauen mit Satteldach: genau der Voranschlag, das Dach steht in der Welt und übersteht das Laden.
        Choose("hausdachform",Form("sattel"));yield return 0;Choose("hausneigung",2);yield return 0;  // ↳ Satteldach mit 45°.
        Must(HouseDraft.RoofMaterial==HouseCatalog.Roof&&HouseQuote.Ok,"Zurück zum Steildach mit Ziegeln · "+HouseQuote.Reason);  // ↳ Vorgabedeckung des Steildachs.
        var quote=HouseQuote;decimal money=V.F.Money;var built=HouseDraft;  // ↳ Stand vor dem Bau.
        Hit("Haus bauen");yield return 0;yield return 0;  // ↳ Baut.
        Must(V.OwnHouse is {House:{} h}&&h.Same(built)&&V.F.Money==money-quote.Cost&&quote.Bill.GableCost==163.8m,$"Gebaut mit Satteldach · {Euro.Show(quote.Cost)} · {quote.Bill}");  // ↳ 18 m² Giebel mit Mauerwerk und Klinker.
        Open("");World.Display(V,0,false);yield return 0;  // ↳ Fenster zu, Welt aktualisiert.
        Must(World.HomeModel is MeshInstance3D {Visible:true} shell&&Mathf.Abs(Top(shell,brick)-(HouseRoof.EaveHeight-.1f+3))<.02f,"Satteldach in der Welt");  // ↳ Gebautes Modell mit Giebeln.
        Aside();yield return 0;Shot("eigenheimsattel");  // ↳ Bildprobe des gebauten Hauses.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden.
        Must(V.OwnHouse is {House:{} again}&&again.Same(built)&&again.RoofKind.Id=="sattel"&&again.RoofStep==2,"Satteldach nach dem Laden");  // ↳ Form und Neigung im Spielstand.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK DACHFORMEN IM SPIEL · Werkzeug Dach mit 8 Formen, Neigung und Richtung je Form · Walmdach ohne Giebel, Satteldach mit 45° und Klinkergiebeln bis unter das Dach, First Nord–Süd und Strg + Z, ",  // ↳ Meldet das Ergebnis.
            $"Pultdach nach Westen, Mansarde, Flachdach mit Gründach hinter der Attika · gebaut für {Euro.Show(quote.Cost)} samt {Euro.Show(quote.Bill.GableCost)} Giebel, in der Welt und nach dem Laden · {regions} Bedienflächen ohne Überlagerung");  // ↳ Bau und Flächen.
    }  // ↳ Ende von RoofChecks
}  // ↳ Ende von Main
