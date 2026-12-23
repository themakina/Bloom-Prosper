using Godot;  // ↳ Bindet die Tastaturprobe und das Spielprotokoll ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Main  // ↳ Erweitert den Spieldurchlauf um die Erntetermine.
{  // ↳ Beginn der Ernteplanprobe.
    IEnumerable<int> HarvestCalendarChecks(){  // ↳ Prüft die Erntetermine über die Bedienelemente des Hofbuchs.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Beginnt auf einem frischen Hof mit Geld für das Saatgut.
        Ui.OpenOverview();yield return 0;Hit("Ernteplan");yield return 0;  // ↳ Öffnet den Plan ohne bepflanzte Beete über die Betriebsübersicht.
        Must(Ui.ReviewTab==Hud.HarvestCalendarTab&&Ui.HasAction("Ernteplan Beete")&&V.HarvestCalendar().Count==0,"Leerer Plan mit Einstieg in den Beetpinsel");  // ↳ Prüft „Leerer Plan mit Einstieg in den Beetpinsel“.
        int regions=Ui.AuditPremium();  // ↳ Prüft die Bedienflächen bei fehlender Saat.
        Hit("Ernteplan Beete");yield return 0;  // ↳ Wählt „Ernteplan Beete“ und lässt die Ansicht aktualisieren.
        Must(Tool=="hoe","Von der leeren Übersicht zum Beetwerkzeug");  // ↳ Prüft „Von der leeren Übersicht zum Beetwerkzeug“.
        Open("");SwitchTool("look");yield return 0;  // ↳ Beendet das Werkzeug und kehrt zur neutralen Auswahl zurück.
        for(int z=0;z<=12&&V.F.Tiles.Count<12;z+=2)for(int x=-4;x<=12&&V.F.Tiles.Count<12;x+=2){  // ↳ Sucht freie Plätze für zwölf kleine Beete am Hof.
            var cell=new Cell(x,z);  // ↳ Sucht freie Beetflächen am Hof.
            if(!V.Order("hoe",cell).Ok)continue;  // ↳ Lässt Brunnen, Häuser und andere belegte Stellen stehen.
            Drain();  // ↳ Schließt das Anlegen der Fläche vor der Aussaat ab.
            if(V.F.Seeds["radish"]==0)Must(V.Buy("radish",1).Ok,"Saat nachkaufen");  // ↳ Prüft die Bedingung (V.F.Seeds["radish"]==0)Must(V.Buy("radish",1).O…
            Must(V.Order("sow",cell,"radish").Ok,"Radieschen in jedem neuen Beet säen");  // ↳ Prüft „Radieschen in jedem neuen Beet säen“.
            Drain();  // ↳ Lässt die Spielfigur die Saat vollständig ausbringen.
        }  // ↳ Ende der Aussaat der zwölf Prüfbeete.
        Must(V.F.Tiles.Count==12,"Mehr als eine Seite erntereifer Beete");  // ↳ Prüft „Mehr als eine Seite erntereifer Beete“.
        var tiles=V.F.Tiles.OrderBy(t=>t.Id).ToArray();  // ↳ Verwendet dieselbe Reihenfolge bei gleichen Erntetagen.
        for(int i=0;i<tiles.Length;i++)tiles[i].Age=tiles[i].Definition.Days-(i==0?0:i==1?2:1);  // ↳ Verteilt zwölf Beete auf heute, morgen und übermorgen.
        var original=ValleyStore.Encode(V);  // ↳ Behält für die echte Ernte einen Hof mit ausreichend Platz.
        int room=V.Game.HarvestUnits(tiles[0])+1;  // ↳ Nach der ersten Ernte bleibt morgen ein freier Platz.
        while(V.Capacity-V.Stock>room){  // ↳ Belegt Korb und Haus mit existierenden Stückchargen.
            (V.F.Free(true)>0?V.F.Bag:V.F.House)["radish"][1]++;  // ↳ Verwendet die echte Kapazität beider Vorräte.
            V.S.Lots.Add(new(V.F.Next++,"radish",1,1,V.F.Day,V.F.Day+Valley.ShelfLife("radish")-1));  // ↳ Jede Charge ist im Vorratsfenster sichtbar.
        }  // ↳ Ende der Vorbereitung.
        var before=ValleyStore.Encode(V);  // ↳ Hält den Zustand vor der reinen Leseansicht fest.
        var days=V.HarvestCalendar();  // ↳ Liest die vollständigen Tagesgruppen.
        int day=V.F.Day;  // ↳ Bindet die Referenz an den tatsächlichen Spieltag.
        Must(days.Select(d=>d.Day).SequenceEqual([day,day+1,day+2])&&days[1].Beds.Count==10,"Drei aufsteigende Termine mit zehn Beeten morgen");  // ↳ Prüft „Drei aufsteigende Termine mit zehn Beeten morgen“.
        Must(days.Sum(d=>d.Units)==V.CropCauses().Sum(c=>c.Units)&&days.SelectMany(d=>d.Beds).Select(b=>b.Crop.Bed).Distinct().Count()==12,"Mengen wie in der Ursachenliste, jedes Beet genau einmal");  // ↳ Prüft „Mengen wie in der Ursachenliste, jedes Beet genau einmal“.
        foreach(var d in days)foreach(var row in d.Beds){  // ↳ Vergleicht jede Tagesgruppe und jedes Beet mit dem Spielkern.
            var t=V.F.Find(row.Crop.Bed)!;  // ↳ Liest den ursprünglichen Bestand zur Gegenprobe.
            Must(d.Day==day+Valley.NightsToRipe(t)&&row.Crop.Units==V.Game.HarvestUnits(t)&&row.Crop.Grade==V.Game.Grade(t),"Tag, Menge und Güte wie bei der Ernte");  // ↳ Prüft „Tag, Menge und Güte wie bei der Ernte“.
        }  // ↳ Ende des Abgleichs für jedes einzelne Beet.
        Ui.OpenOverview();yield return 0;Hit("Ernteplan");yield return 0;  // ↳ Wechselt von der Betriebsübersicht zum Ernteplan mit dem großen Bestand.
        Must(Ui.HasAction("Erntebeet "+tiles[0].Id),"Reife Beete zuerst");  // ↳ Prüft „Reife Beete zuerst“.
        Hit("Erntetag "+(day+1));yield return 0;  // ↳ Wählt „Erntetag “ und lässt die Ansicht aktualisieren.
        regions+=Ui.AuditPremium();  // ↳ Prüft die volle Liste einschließlich Seitenwechsel.
        // Am Rand der Liste nennt der matte Knopf, warum es nicht weitergeht (BP-136.01).
        Must(Ui.BlockReason("Erntebeete zurück")==Hud.FirstHarvestBeds&&Ui.HasAction("Weitere Erntebeete"),"Erste Seite nennt den Grund · "+Ui.BlockReason("Erntebeete zurück"));  // ↳ Zurück matt mit Hinweis, Weitere frei.
        Hit("Weitere Erntebeete");yield return 0;  // ↳ Wählt „Weitere Erntebeete“ und lässt die Ansicht aktualisieren.
        Must(Ui.BlockReason("Weitere Erntebeete")==Hud.LastHarvestBeds&&Ui.HasAction("Erntebeete zurück"),"Letzte Seite nennt den Grund · "+Ui.BlockReason("Weitere Erntebeete"));  // ↳ Zehn Beete passen auf zwei Seiten.
        int target=days[1].Beds.Last().Crop.Bed;  // ↳ Wählt das letzte Beet der zweiten Seite.
        Must(Ui.HasAction("Erntebeet "+target),"Letztes Beet der zweiten Seite erreichbar");  // ↳ Prüft „Letztes Beet der zweiten Seite erreichbar“.
        Must(Ui.CalendarSpace.Contains($"{days[1].Units-1} zusätzlich nötig"),"Platzbedarf morgen nach der heutigen Ernte");  // ↳ Vergleicht die Anzeige mit dem tatsächlich verbleibenden Platz.
        Hit("Ernteplan Vorräte");yield return 0;  // ↳ Öffnet die Chargen der echten Vorräte.
        Must(Panel=="shop"&&Ui.HasAction("Charge radish 1")&&V.Capacity-V.Stock==room,"Ernteplan führt zu belegten Vorräten");  // ↳ Kein Reservieren der erwarteten Ware.
        regions+=Ui.AuditPremium();  // ↳ Prüft die Rückkehr neben den vorhandenen Bedienelementen.
        Hit("Zurück zum Ernteplan");yield return 0;  // ↳ Berechnet den Platz beim Rücksprung neu.
        Must(Ui.HasAction("Erntebeet "+target)&&Ui.CalendarSpace.Contains($"{days[1].Units-1} zusätzlich nötig"),"Rückkehr zur zweiten Seite am selben Erntetag");  // ↳ Lager und Ursachen verwenden denselben gewählten Termin.
        Hit("Ernteursachen "+target);yield return 0;  // ↳ Wählt „Ernteursachen “ und lässt die Ansicht aktualisieren.
        Must(Ui.ReviewTab==Hud.CausesTab&&Ui.FocusedCause==target&&Ui.HasAction("Ursachen Beet "+target),"Auch außerhalb der zehn größten Verluste ist das gewählte Beet sichtbar");  // ↳ Prüft „Auch außerhalb der zehn größten Verluste ist das gewählte Beet sichtbar“.
        regions+=Ui.AuditPremium();  // ↳ Prüft das zusätzliche Rücksprungziel im Ursachenfenster.
        Hit("Zurück zum Ernteplan");yield return 0;  // ↳ Wählt „Zurück zum Ernteplan“ und lässt die Ansicht aktualisieren.
        Must(Ui.HasAction("Erntebeet "+target),"Rückkehr zur richtigen Seite und zum richtigen Tag");  // ↳ Prüft „Rückkehr zur richtigen Seite und zum richtigen Tag“.
        KeyPress(Key.F1);yield return 0;  // ↳ Öffnet die kontextbezogene Hilfe zum Ernteplan.
        Must(Ui.GuideTopic=="harvest"&&Ui.ToolHelp("harvest").Risk.Contains("Wachstumspause"),"F1 erklärt die Unsicherheit des Datums");  // ↳ Prüft, ob die Hilfe auf die Unsicherheit der Erntetermine hinweist.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt die Anleitung ohne den Tag zu wechseln.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Der Plan verändert keine Arbeit und keine Ware");  // ↳ Vergleicht den gespeicherten Zustand vor und nach dem Lesen.
        Hit("Erntebeet "+target);yield return 0;  // ↳ Wählt das letzte Beet der zweiten Seite direkt aus.
        Must(Panel=="info"&&Selected==target,"Das richtige Beet in der Spielwelt öffnen");  // ↳ Prüft „Das richtige Beet in der Spielwelt öffnen“.
        LoadWorld(ValleyStore.Decode(original));yield return 0;  // ↳ Lädt den Zustand vor dem ersten Öffnen der Tagesgruppen.
        Must(V.HarvestCalendar().Select(d=>(d.Day,d.Units)).SequenceEqual(days.Select(d=>(d.Day,d.Units))),"Gleiche Erntetage nach dem Laden");  // ↳ Vergleicht Tag und Menge nach dem Laden für jede Gruppe.
        var ripe=V.By(tiles[0].Id)!;  // ↳ Verwendet die reife Fläche aus dem neu geladenen Hof.
        Must(V.Order("harvest",ripe.At).Ok,"Ernte am ersten Tag starten");  // ↳ Prüft „Ernte am ersten Tag starten“.
        Drain();  // ↳ Wartet die vollständige Abholung des ersten Beets ab.
        Must(V.HarvestCalendar() is {Count:2} remaining&&remaining[0].Day==day+1&&remaining.Sum(d=>d.Units)==days[1].Units+days[2].Units,"Die abgeholte Ernte entfällt beim erneuten Öffnen");  // ↳ Prüft „Die abgeholte Ernte entfällt beim erneuten Öffnen“.
        Ui.OpenOverview();yield return 0;Hit("Ernteplan");yield return 0;  // ↳ Ermittelt nach der Ernte die nächsten Termine erneut aus dem Hofbuch.
        Must(!Ui.HasAction("Erntetag "+day)&&Ui.HasAction("Erntetag "+(day+1)),"Keine alte Tagesgruppe nach erneuter Öffnung");  // ↳ Kontrolliert die sichtbare Terminliste nach der Abholung.
        Hit("Ernteplan Übersicht");yield return 0;Open("");yield return 0;  // ↳ Lässt die nachfolgenden Prüfungen mit geschlossenen Fenstern beginnen.
        GD.Print($"OK ERNTEPLAN · zwölf Beete, drei Reifetage, Mengensummen, Platzbedarf, Vorräte und zurück zur zweiten Seite, Ursachen, Rückkehr, Beet, Laden und Ernte · {regions} Bedienflächen");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende des Durchlaufs bis zur ersten Abholung.
}  // ↳ Ende der Ernteplanprobe.
