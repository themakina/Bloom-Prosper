using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro, Maße und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Bentonit.
{  // ↳ Beginn von Main
    // Bentonit auf sandigen Teilflächen (BP-040.07). Geprüft werden das Fenster „Bodenarten“ mit einem Beet über Sand und
    // Lehm nach der Teilung, der Weg aus dem Weltmenü der Sandfläche, die Sperre bei ausgeschaltetem Mikroklima, die Wahl
    // der Lehmfläche mit ihrem Sperrgrund, die Gabe auf die Sandfläche mit einer Buchung, die Liste danach, der Weg zu den
    // Naturregeln, die Hofsuche, die Breite aller Texte und die Regeln für Bedienelemente. Das Ansehen ohne Gabe ändert nichts.
    IEnumerable<int> BentoniteChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Bentonit";  // ↳ Benennt Fehlermeldungen dieser Probe.
        // Ein Beet über einer Bodengrenze wie in der Kernprobe: Gesucht wird ohne Bild auf dem eigenen Land ab Seed 263,
        // nebeneinander oder untereinander. Erst der gefundene Hof wird geladen.
        uint seed=0;Cell at=default;bool across=false;  // ↳ Hof, Ecke und Lage der Grenze.
        foreach(uint s in new uint[]{263}.Concat(Enumerable.Range(1,80).Select(i=>(uint)i))){  // ↳ Erst der übliche Prüfhof.
            var probe=Valley.Create(s);probe.F.Money=500;  // ↳ Hof nur im Kern.
            for(int x=-12;x<11&&seed==0;x++)for(int z=-12;z<11&&seed==0;z++)foreach(bool h in new[]{false,true}){  // ↳ Eigenes Land, beide Lagen.
                Cell a=new(x,z),b2=h?a.Offset(1,0):a.Offset(0,1),c=h?a.Offset(0,1):a.Offset(1,0),d=a.Offset(1,1);  // ↳ Sandhälfte a, b2 und Lehmhälfte c, d.
                if(seed!=0||probe.SoilAt(a)!=SoilKind.Sand||probe.SoilAt(b2)!=SoilKind.Sand||probe.SoilAt(c)!=SoilKind.Lehm||probe.SoilAt(d)!=SoilKind.Lehm)continue;  // ↳ Grenze zwischen Sand und Lehm.
                if(!probe.Order("hoe",a).Ok)continue;  // ↳ Platz frei und erreichbar.
                seed=s;at=a;across=h;  // ↳ Merkt die Stelle.
            }  // ↳ Ende der Felder
            if(seed!=0)break;  // ↳ Gefunden.
        }  // ↳ Ende der Höfe
        Must(seed!=0,"Hof mit einer Grenze von Sand und Lehm");  // ↳ Wie in der Kernprobe.
        LoadWorld(Valley.Create(seed));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Bentonit.
        V.F.Money=500;  // ↳ Geld für Beet, Saat und Bentonit.
        Must(V.Order("hoe",at).Ok,"Beet über Sand und Lehm");Drain();var bed=V.At(at);  // ↳ Legt das Beet an.
        Must(bed!=null&&V.SplitBed(bed.Id,across,1).Ok,"Beet über Sand und Lehm geteilt");Drain();  // ↳ Sandstreifen und Lehmstreifen.
        var sand=V.By(bed!.Id)!;var loam=V.S.Sites.Single(s=>s.Kind=="bed"&&s.Id!=sand.Id&&s.BedNumber==sand.Id);  // ↳ Beide Teilflächen.
        foreach(var plot in new[]{sand,loam}){Must(V.Order("sow",plot.At,"carrot").Ok,"Aussaat");Drain();}  // ↳ Gleiche Kultur.
        Open("");yield return 0;  // ↳ Ruhiger Hof.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe, geprüfte Bedienflächen.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text} · {Ui.SkyWidth(text,size,serif):0} px");  // ↳ Nennt Ort, Text und Breite.

        // Weltmenü: Die bepflanzte Sandfläche führt zu den Bodenarten, die Lehmfläche nicht (BP-040.07).
        var middle=GetViewport().GetVisibleRect().Size*.5f;  // ↳ Mitte des Fensters.
        Context(loam,middle);yield return 0;yield return 0;  // ↳ Rechtsklick auf die Lehmfläche.
        Must(Panel=="context"&&!V.SandyPlot(loam.Id)&&!Ui.HasAction(Hud.SoilLink),"Lehmfläche ohne Weg zu den Bodenarten");  // ↳ Lehm in der Mitte.
        Context(sand,middle);yield return 0;yield return 0;  // ↳ Rechtsklick auf die Sandfläche.
        Must(Panel=="context"&&V.SandyPlot(sand.Id)&&Ui.HasAction(Hud.SoilLink)&&Ui.TipFor(Hud.SoilLink).StartsWith("Sand trocknet schneller",StringComparison.Ordinal),  // ↳ Sand in der Mitte, Grund beim Zeigen.
            "Weg zu den Bodenarten im Weltmenü · "+Ui.TipFor(Hud.SoilLink));  // ↳ Nennt den Hinweis im Fehlerfall.
        Ui.AuditWorldMenu(V.ActionsAt(sand.Id,Crop,Density),"Weltmenü der Sandfläche");  // ↳ Zeilen, Sperren und Karte wie im Katalog, mit dem zusätzlichen Weg.
        Hit(Hud.SoilLink);yield return 0;yield return 0;  // ↳ Öffnet die Bodenarten.
        Must(Panel=="soil"&&Ui.SoilPick==sand.Id,$"Bodenarten mit der Sandfläche · {Panel} · {Ui.SoilPick}");  // ↳ Die Fläche aus dem Weltmenü ist gewählt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster nach dem Weg aus dem Weltmenü.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Weltmenü ändert den Hof nicht");  // ↳ Weg und Fenster legen nichts an.

        // Mikroklima aus: Das Fenster vergleicht die Böden, die Gabe ist mit dem Grund aus dem Kern gesperrt.
        Open("soil");yield return 0;yield return 0;  // ↳ Öffnet die Bodenarten.
        var plots=V.SoilPlots();  // ↳ Liste des Kerns.
        Must(Panel=="soil"&&plots[0].Id==sand.Id&&Ui.HasAction($"Boden Fläche {sand.Id}")&&Ui.HasAction($"Boden Fläche {loam.Id}")&&Ui.HasAction("Boden Naturregeln"),"Fenster mit beiden Teilflächen");  // ↳ Sand zuerst.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="bodenart","Hilfe zu den Bodenarten · "+Ui.GuideTopic);  // ↳ F1 erklärt Sand und Bentonit statt des Gießens (BP-136.01).
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="soil","Bodenarten nach der Hilfe");  // ↳ Escape schließt nur die Hilfe.
        Must(Ui.Locked("Bentonit einarbeiten")&&V.BentoniteOffer(sand.Id).Reason=="Die Naturregel „Mikroklima“ ist aus. Bentonit hätte im Beet keine Wirkung.","Gesperrt ohne Mikroklima");  // ↳ Sperrgrund aus dem Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Regel.
        foreach(var p in plots){Fits(Hud.SoilDetail(p),13,Hud.SoilDetailWidth,"Bodenzeile");Fits(p.Name,16,Hud.SoilNameWidth,"Fläche");}  // ↳ Jede Zeile passt in ihre Spalte der Listenzeile.
        foreach(var kind in Enum.GetValues<SoilKind>()){Fits(Hud.SoilDetail(new(999999,"",kind,99,98,97,100)),13,Hud.SoilDetailWidth,"Längste Bodenzeile "+kind);Fits(Hud.SoilDetail(new(999999,"",kind,99,99,97,100)),13,Hud.SoilDetailWidth,"Reiner Sand "+kind);}  // ↳ Große, teils behandelte Flächen.
        Fits("Wassermelone · Teilfläche 999999",16,Hud.SoilNameWidth,"Längster Name");  // ↳ Lange Kultur und hohe Nummer.
        Fits($"Bentonit {Measures.Show(999.5m,Unit.Kilogram)}   ·   {Euro.Show(1199.40m)}",17,320,"Schaltfläche");  // ↳ Sehr große Fläche.
        Fits("99 Sandflächen ohne Bentonit",24,347,"Zustand",true);Fits("Mikroklima ist aus",24,347,"Zustand",true);  // ↳ Beide Zustände.
        Fits($"Bentonit {Measures.Show(BentoniteSoil.Dose,Unit.Kilogram)} je m²   ·   {Euro.Show(BentoniteSoil.CellPrice)} je m²",15,347,"Preis");  // ↳ Menge und Preis.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Mikroklima an: Die Lehmfläche bleibt gesperrt, die Sandfläche bekommt das Bentonit.
        V.SetNature(V.Nature with{Climate=1});Open("soil");yield return 0;yield return 0;  // ↳ Verdunstung zählt im Beet.
        Hit($"Boden Fläche {loam.Id}");yield return 0;yield return 0;  // ↳ Wählt den Lehm.
        Must(Panel=="soil"&&Ui.SoilPick==loam.Id&&Selected==loam.Id&&Ui.Locked("Bentonit einarbeiten")&&  // ↳ Gewählt, gezeigt und gesperrt.
            V.BentoniteOffer(loam.Id).Reason=="Diese Fläche liegt auf Lehm. Bentonit gehört nur auf Sand.","Lehm gesperrt");  // ↳ Kein Sand.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit gewählter Lehmfläche.
        Hit($"Boden Fläche {sand.Id}");yield return 0;yield return 0;  // ↳ Wählt den Sand.
        Must(Ui.SoilPick==sand.Id&&Ui.HasAction("Bentonit einarbeiten")&&Ui.RoleOf("Bentonit einarbeiten")==FaceRole.Primary,"Gabe angeboten");  // ↳ Die Hauptschaltfläche ist frei.
        decimal cash=V.F.Money;  // ↳ Kasse davor.
        Hit("Bentonit einarbeiten");yield return 0;yield return 0;  // ↳ Bucht die Gabe.
        Must(V.F.Money==cash-1.20m&&V.F.Log.Expense["Bentonit"]==1.20m&&sand.Cells().All(V.Clay)&&!loam.Cells().Any(V.Clay),"Gabe nur auf dem Sand · "+V.Message);  // ↳ Eine Buchung, Lehm frei.
        Must(V.SoilPlots().Single(p=>p.Id==sand.Id) is {Soil:"Sand mit Bentonit",Treated:2}&&Ui.Locked("Bentonit einarbeiten")&&  // ↳ Liste und Sperre danach.
            V.BentoniteOffer(sand.Id).Reason=="Der Sand dieser Fläche hat schon Bentonit.","Liste nach der Gabe");  // ↳ Keine zweite Gabe.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster nach der Gabe.
        Hit("Boden Naturregeln");yield return 0;yield return 0;  // ↳ Weg zur Regel.
        Must(Panel=="nature","Weg zu den Naturregeln");  // ↳ Das Naturfenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Hofsuche: „Bentonit“ führt zu den Bodenarten.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Bentonit";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Bodenarten");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="soil","Hofsuche führt zu den Bodenarten");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK BENTONIT IM SPIEL · Hofsuche führt zu den Bodenarten · Weltmenü der bepflanzten Sandfläche führt zu den Bodenarten, die Lehmfläche nicht · Beet über Sand und Lehm geteilt, Gabe ohne Mikroklima gesperrt, Lehm gesperrt, "+  // ↳ Meldet das Ergebnis.
            $"Sand mit 1 kg für 1,20 € behandelt · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von BentoniteChecks
}  // ↳ Ende von Main
