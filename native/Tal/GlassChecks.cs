using Godot;  // ↳ Nutzt Bildschirmpunkte von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um Lüftung und Schattierung im Gewächshaus.
{  // ↳ Beginn von Main
    // Lüftung, Fensteröffner und Schattiergewebe im Gewächshaus (BP-045.06, BP-045.07, BP-045.01) im Spiel. Alle Schritte
    // laufen über das Rechtsklickmenü des Gewächshauses: Jeder Menüstand wird mit dem Katalog des Kerns verglichen und das
    // Öffnen des Menüs bucht nichts. Geprüft werden Lüften und Schließen von Hand, der Kauf von Öffner und Gewebe mit genau
    // einer Buchung, der Dachflügel nach der Lüftung aus dem Spielstand, die Teilöffnung des Öffners am Morgen, die Bahn
    // über genau den überspannten Reihen, Laden mit gleichem Bild, die Bildfolge im laufenden Spiel und die Bedienregeln.
    IEnumerable<int> GlassChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Gewächshauslüftung";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var farm=Valley.Create(263);farm.F.Money=3000;  // ↳ Hof 263 wie die Kernprobe, Geld für den Bau.
        Must(farm.Build("glass",new(4,4)).Ok,"Gewächshaus aufstellen");  // ↳ Das Gewächshaus steht sofort.
        while(farm.F.Season!=1||farm.F.Date<3){farm.Advance(1440/Valley.ClockRate);farm.F.Weather="sun";}  // ↳ Dritter Sommertag, sonnig.
        if(farm.F.Minutes<7*60)farm.Advance((7*60-farm.F.Minutes)/Valley.ClockRate);  // ↳ Morgens um sieben, der Öffner wäre noch zu.
        farm.F.Money=3000;  // ↳ Genug für Öffner und Gewebe.
        LoadWorld(farm);Open("");Paused=true;yield return 0;  // ↳ Stoppt die Uhr, die Probe lässt die Zeit selbst laufen.
        var glass=V.At(new(4,4))!;int id=glass.Id;  // ↳ Das Gewächshaus.
        Architecture.RoofVent Vent(){var vent=World.Vent(id);vent.Update(V);return vent;}  // ↳ Bild nach dem aktuellen Spielstand.
        int issues=Ui.FaceIssues.Count,menus=0;  // ↳ Befunde der Bedienregeln vor der Probe und geprüfte Menüstände.
        var middle=GetViewport().GetVisibleRect().Size*.5f;  // ↳ Das Menü öffnet in der Bildmitte.
        // Öffnet das Rechtsklickmenü, vergleicht jede Zeile mit dem Katalog und klickt die Zeile mit dem Schlüssel.
        IEnumerable<int> Pick(string key){  // ↳ Ein Handgriff über das Menü.
            var before=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Öffnen.
            var rows=V.ActionsAt(id,Crop,Density);  // ↳ Katalog des Kerns.
            var row=rows.Single(a=>a.Key==key);  // ↳ Genau eine passende Zeile.
            Context(V.By(id)!,middle);yield return 0;  // ↳ Zeigt das Menü.
            Ui.AuditWorldMenu(rows,"Gewächshaus · "+row.Label);menus++;  // ↳ Fläche, Text, Preis und Sperren je Zeile.
            Must(row.Ready&&before.SequenceEqual(ValleyStore.Encode(V)),row.Label+" ohne Vorabbuchung");  // ↳ Erst der Klick gibt den Auftrag.
            Mouse(Ui.MenuPoint(row.Label));yield return 0;  // ↳ Trifft die gezeichnete Zeile.
            Must(Panel==""&&V.Busy,row.Label+" als Auftrag");  // ↳ Das Menü schließt, die Figur geht zur Tür.
            Drain();  // ↳ Wartet, bis der Handgriff an der Tür erledigt ist.
        }  // ↳ Ende von Pick
        GlassRoom Room()=>V.GlassOf(id)!;  // ↳ Speicherteil nach dem ersten Handgriff.

        // Ohne Öffner und Gewebe: Lüften von Hand bewegt den Flügel ganz auf und wieder zu.
        var start=Vent();  // ↳ Bild nach dem Laden.
        Must(start.Angle==0&&!start.ClothShown&&!start.ClothFitted&&V.GlassOf(id)==null,"Geschlossenes Haus ohne Einbau");  // ↳ Bisheriges Haus.
        var offers=V.ActionsAt(id,Crop,Density);  // ↳ Angebote vor dem Kauf.
        Must(offers.Single(a=>a.Key=="fit_vent").Money==GlassRoom.OpenerPrice&&offers.Single(a=>a.Key=="fit_shade").Money==GlassRoom.ClothPrice,"Preise im Menü");  // ↳ Getrennte Preise.
        foreach(var s in Pick("vent_open"))yield return s;  // ↳ Dachfenster öffnen.
        Must(Room().Vent==GlassRoom.Open&&Vent().Angle==Architecture.RoofVent.Lift,"Von Hand ganz offen");  // ↳ Flügel steht ganz auf.
        foreach(var s in Pick("vent_shut"))yield return s;  // ↳ Dachfenster schließen.
        Must(Room().Vent==GlassRoom.Shut&&Vent().Angle==0,"Von Hand geschlossen");  // ↳ Flügel liegt wieder auf.

        // Fensteröffner: eine Buchung über den Ausbau, danach folgt der Flügel der Wärme im Haus.
        decimal cash=V.F.Money,built=V.F.Log.Expense.GetValueOrDefault("Ausbau");  // ↳ Kasse und Ausbau vor dem Kauf.
        foreach(var s in Pick("fit_vent"))yield return s;  // ↳ Fensteröffner einbauen.
        Must(cash-V.F.Money==GlassRoom.OpenerPrice&&V.F.Log.Expense["Ausbau"]==built+GlassRoom.OpenerPrice&&  // ↳ Einmal gebucht.
            Room().Opener==V.F.Day&&Room().Vent==GlassRoom.Auto,"Öffner gekauft und entriegelt");  // ↳ Arbeitet sofort.
        for(int i=0;i<300&&V.GlassOpening(id) is <.05f or >.95f;i++)V.Advance(5/Valley.ClockRate);  // ↳ Bis der Flügel halb steht.
        float share=V.GlassOpening(id),half=Vent().Angle;  // ↳ Teilöffnung am Morgen und ihr Winkel im Bild.
        Must(share is >.05f and <.95f&&Mathf.IsEqualApprox(half,Architecture.RoofVent.Opening(share)),$"Teilöffnung {share:0.00} im Bild");  // ↳ Bild wie Kern.
        for(int i=0;i<300&&V.GlassOpening(id)<.95f;i++)V.Advance(5/Valley.ClockRate);  // ↳ Weiter bis zur vollen Wärme.
        Must(Vent().Angle>half&&Vent().Angle>.95f*Architecture.RoofVent.Lift,"Öffner bei Wärme ganz auf");  // ↳ Der Flügel steigt mit der Wärme.
        string morning=Valley.Clock((int)V.F.Minutes);  // ↳ Uhrzeit der vollen Öffnung für die Meldung.

        // Schattiergewebe: Kauf zeigt die Kassette, halb und ganz ausgezogen deckt die Bahn genau die Reihen mit halbem Licht.
        cash=V.F.Money;built=V.F.Log.Expense["Ausbau"];  // ↳ Kasse vor dem Gewebe.
        foreach(var s in Pick("fit_shade"))yield return s;  // ↳ Schattiergewebe anbringen.
        Must(cash-V.F.Money==GlassRoom.ClothPrice&&V.F.Log.Expense["Ausbau"]==built+GlassRoom.ClothPrice&&Room().Cloth==V.F.Day&&  // ↳ Einmal gebucht.
            Vent().ClothFitted&&!Vent().ClothShown,"Gewebe gekauft, eingezogen in der Kassette");  // ↳ Kassette sichtbar, Bahn nicht.
        int rowsChecked=0;  // ↳ Zählt verglichene Reihen.
        void Rows(int quarters){  // ↳ Vergleicht Bahn und Licht je Reihe.
            var vent=Vent();int now=(int)V.F.Minutes;  // ↳ Bild und Minute.
            float front=vent.ClothBack+vent.ClothDepth;  // ↳ Vordere Kante der sichtbaren Bahn.
            Must(vent.Quarters==quarters&&vent.ClothShown&&vent.ClothBack< -.88f&&Mathf.IsEqualApprox(front,Architecture.RoofVent.ClothEdge(quarters)),$"Bahn auf {quarters} Vierteln");  // ↳ Von der Rückwand bis zur Kante.
            foreach(int rows in new[]{3,4,5,6,7,8}){  // ↳ Verschiedene Reihenzahlen.
                float open=Enumerable.Range(0,rows).Max(r=>V.RowLight(id,r,rows,now));  // ↳ Licht einer freien Reihe.
                Must(open>0,"Sonne am Vormittag");  // ↳ Sonst gäbe es keinen Unterschied.
                for(int r=0;r<rows;r++){  // ↳ Jede Reihe einzeln.
                    float centre=((r+.5f)/rows-.5f)*1.76f;  // ↳ Mitte der Reihe in Hauskoordinaten wie RootLocation.
                    float light=V.RowLight(id,r,rows,now);  // ↳ Einstrahlung dieser Reihe.
                    bool shaded=quarters==GlassRoom.Quarters?Mathf.IsEqualApprox(light,open):light<.75f*open;  // ↳ Ganz: alle gleich bedeckt, halb: halbes Licht.
                    Must((centre<front)==shaded,$"Reihe {r+1} von {rows} unter {quarters} Vierteln");  // ↳ Bild und Licht decken sich.
                    rowsChecked++;  // ↳ Zählt die Reihe.
                }  // ↳ Ende der Reihen.
            }  // ↳ Ende der Reihenzahlen.
        }  // ↳ Ende von Rows
        foreach(var s in Pick("shade_half"))yield return s;  // ↳ Hintere Hälfte überspannen.
        Rows(GlassRoom.Half);  // ↳ Zwei Viertel.
        foreach(var s in Pick("shade_full"))yield return s;  // ↳ Alle Reihen überspannen.
        Rows(GlassRoom.Quarters);  // ↳ Vier Viertel.

        // Laden: Flügel, Bahn und Kassette erscheinen im geladenen Spiel genauso.
        var saved=ValleyStore.Encode(V);var shown=Vent();float angle=shown.Angle;  // ↳ Stand vor dem Laden.
        LoadWorld(ValleyStore.Decode(saved));Paused=true;yield return 0;  // ↳ Lädt denselben Hof.
        var loaded=Vent();  // ↳ Neues Bild.
        Must(ValleyStore.Encode(V).SequenceEqual(saved)&&loaded!=shown&&Mathf.IsEqualApprox(loaded.Angle,angle)&&loaded.Quarters==GlassRoom.Quarters&&  // ↳ Gleiches Bild nach dem Laden.
            loaded.ClothShown&&loaded.ClothFitted,"Laden mit gleichem Flügel und gleicher Bahn");  // ↳ Bahn und Kassette.

        // Einziehen und Verriegeln, dann im laufenden Spiel: Der Bildschritt der Welt bewegt den entriegelten Flügel selbst.
        foreach(var s in Pick("shade_in"))yield return s;  // ↳ Schattierung einziehen.
        Must(!Vent().ClothShown&&Vent().ClothFitted&&Vent().Quarters==0,"Eingezogen in der Kassette");  // ↳ Bahn weg, Kassette bleibt.
        foreach(var s in Pick("vent_lock"))yield return s;  // ↳ Dachfenster verriegeln.
        Must(Room().Vent==GlassRoom.Shut&&Vent().Angle==0,"Verriegelt geschlossen");  // ↳ Flügel liegt auf.
        foreach(var s in Pick("vent_auto"))yield return s;  // ↳ Fensteröffner entriegeln, ohne Bildaufruf der Probe.
        Paused=false;yield return 0;yield return 0;Paused=true;  // ↳ Zwei Bilder im laufenden Spiel.
        var running=World.Vent(id);  // ↳ Bild ohne Zutun der Probe.
        Must(Room().Vent==GlassRoom.Auto&&running.Angle>0&&Mathf.IsEqualApprox(running.Angle,Architecture.RoofVent.Opening(V.GlassOpening(id))),"Welt bewegt den Flügel im laufenden Spiel");  // ↳ GardenHardware folgt dem Kern.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK GEWÄCHSHAUS IM SPIEL · {menus} Menüstände wie der Katalog, Öffnen bucht nichts · Dachflügel von Hand ganz auf und zu · "+  // ↳ Meldet das Ergebnis.
            $"Öffner für {Euro.Show(GlassRoom.OpenerPrice)} und Gewebe für {Euro.Show(GlassRoom.ClothPrice)} je einmal gebucht · Flügel folgt dem Öffner von {share*100:0} % bis ganz auf um {morning} · "+  // ↳ Kauf und Öffner.
            $"Bahn halb und ganz über {rowsChecked} Reihen wie das Licht im Kern · Laden mit gleichem Bild · Welt bewegt den Flügel im laufenden Spiel");  // ↳ Gewebe, Laden und Bildfolge.
    }  // ↳ Ende von GlassChecks
}  // ↳ Ende von Main
