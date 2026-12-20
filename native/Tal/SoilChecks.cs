using Godot;  // ↳ Nutzt Ausgabe und Fenstermaße von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Bodentemperatur in Saattiefe.
{  // ↳ Beginn von Main
    // Bodentemperatur in Saattiefe (BP-103.15). Geprüft werden der Handgriff „Bodentemperatur messen“ im Weltmenü eines
    // freien Beets mit Tomatensaat und sein Fehlen bei Radieschen, die drei Bodenzeilen im Saatplan vor der Messung, die
    // Messung über die Taste „Messen“ im Saatplan mit Rückmeldung, die Warnung unter der Keimgrenze mit dem Hinweis an der
    // Freigabe, die Aussaat trotz Warnung mit Kälte im Befund, die Breite der Bodenzeilen für jede Beetkultur in jedem Fall
    // und die Regeln für Bedienelemente bei normaler und großer Schrift. Das Ansehen ohne Messung ändert den Hof nicht.
    IEnumerable<int> SoilChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Saattiefe";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");V.F.Money=500;yield return 0;  // ↳ Frischer Hof am kalten ersten Frühlingsmorgen.
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Führt einen Befehl aus und wartet die Arbeit ab.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Do(V.Order("hoe",new(0,0)));  // ↳ Legt ein Beet an.
        var bed=V.S.Sites.Single(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Das neue Beet.
        Must(V.Buy("tomato",8).Ok&&V.RememberSowing(bed.Id,"tomato",0).Ok,"Tomatensaat und Saatplan");  // ↳ Saat liegt bereit, die Fläche ist gemerkt.
        var plan=V.Diary.Sowing!;  // ↳ Der gemerkte Saatplan.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Breitenprobe: Bei normaler Schrift wird keine Bodenzeile gekürzt. Neben der Taste „Messen“ bleibt der ersten Zeile
        // die Kartenbreite 347 abzüglich Taste und Abstand (96 + 8).
        const float span=347,beside=span-104;  // ↳ Breite der Seitenkarte und der ersten Zeile neben der Taste.
        int texts=0;List<string> cramped=[];  // ↳ Zählt die gemessenen Zeilen und sammelt zu breite.
        void Fits(SowingSoil s,string where){  // ↳ Misst alle drei Zeilen in der Schrift des Fensters.
            bool button=s.Verdict is not (SoilVerdict.Sheltered or SoilVerdict.Hardy);  // ↳ Mit Taste nur bei messbaren Fällen.
            foreach(var (text,size,width) in new[]{(s.Headline,16,button?beside:span),(s.Facts,15,span),(s.Advice,15,span)}){  // ↳ Erste Zeile größer.
                if(Ui.SkyWidth(text,size)>width)cramped.Add($"{where} · {text} · {Ui.SkyWidth(text,size):0} von {width:0}");texts++;  // ↳ Sammelt Fall und Text.
            }  // ↳ Ende der drei Zeilen.
        }  // ↳ Ende der Breitenprobe.

        // Rechtsklick aufs freie Beet mit Tomatensaat: Der Handgriff nennt Kultur, Tiefe und Keimgrenze.
        Crop="tomato";Density=0;  // ↳ Tomatensaat in der Hand.
        var entries=V.ActionsAt(bed.Id,Crop,Density);  // ↳ Einträge aus dem Katalog.
        var offer=entries.Single(a=>a.Key=="soil_probe");  // ↳ Genau ein Messgriff.
        Must(offer.Ready&&offer.Effect=="Tomate · 1 cm tief · Keimgrenze 10 °C","Handgriff im Weltmenü · "+offer.Effect);  // ↳ Vorschau aus dem Kern.
        Context(bed,GetViewport().GetVisibleRect().Size*.5f);yield return 0;  // ↳ Öffnet das Weltmenü in der Mitte.
        Ui.AuditWorldMenu(entries,"Saattiefe Weltmenü");  // ↳ Zeile, Sperre und Text wie im Katalog.
        Must(Ui.HasAction("Bodentemperatur messen"),"Messgriff im Weltmenü");  // ↳ Die Zeile ist anklickbar.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Open("");yield return 0;Crop="radish";  // ↳ Schließt das Menü und nimmt Radieschensaat in die Hand.
        Must(!V.ActionsAt(bed.Id,Crop,Density).Any(a=>a.Key=="soil_probe"),"Kein Messgriff für Radieschen");  // ↳ Gemessen wird nur für Wärmekeimer.

        // Saatplan vor der Messung: Tiefe und Keimgrenze, Einladung zur Morgenmessung und die Taste „Messen“ daneben.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;yield return 0;  // ↳ Normaler Weg zum gemerkten Beet.
        var open=V.SowingSoil(plan)!;  // ↳ Was der Kern für den Plan liefert.
        Must(Ui.PlanningSeed&&Crop=="tomato"&&open.Verdict==SoilVerdict.Unmeasured&&Ui.DisplayedSoil==open&&  // ↳ Die gezeichneten Zeilen kommen aus dem Kern.
            Ui.HasAction("Bodentemperatur messen")&&Ui.HasAction("Aussaat freigeben")&&!Ui.TipFor("Aussaat freigeben").Contains("zu kalt",StringComparison.Ordinal),"Saatplan ohne Messung");  // ↳ Noch keine Warnung.
        Must(Ui.BriefOf("Bodentemperatur messen")?.Effect==offer.Effect,"Messen mit derselben Vorschau wie im Weltmenü");  // ↳ Ein Eintrag für beide Wege.
        Fits(open,"ungemessen");  // ↳ Die Zeilen vor der Messung passen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Saatplan vor der Messung.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Weltmenü und Saatplan legen nichts an.

        // Messen im Saatplan: Die Figur geht zum Beet und liest nach drei Spielminuten ab. Unter 10 °C warnt der Plan, die
        // Freigabe bleibt möglich und nennt die Folge.
        Hit("Bodentemperatur messen");int signals=V.Signals;Drain();yield return 0;yield return 0;  // ↳ Derselbe Handgriff wie im Weltmenü.
        var reading=V.LastSoil(bed.Id);  // ↳ Der neue Eintrag.
        Must(reading is {Day:1,Crop:"tomato",Depth:1,Morning:true}&&V.SoilLog!.Log.Count==1&&Ui.PlanningSeed,"Messung am Beet · "+V.Message);  // ↳ Ein Eintrag, der Saatplan bleibt offen.
        string said=$"Tomate · 1 cm tief · {Valley.Clock(reading!.Minute)} Uhr · {SoilDay.Degrees(reading.Value)} · Keimgrenze 10 °C";  // ↳ Rückmeldung mit Uhrzeit und Wert.
        Must(V.Message==said&&V.Signals>signals,"Rückmeldung nach der Messung · "+V.Message);  // ↳ Ein neues Signal, im Spiel zeigt Simulate es als Meldung.
        var warned=V.SowingSoil(plan)!;  // ↳ Aussage nach der Messung.
        Must(warned is {Verdict:SoilVerdict.Cold,Cold:true}&&reading.Value<100&&Ui.DisplayedSoil==warned&&!Ui.Locked("Aussaat freigeben")&&  // ↳ Warnung, aber keine Sperre.
            Ui.TipFor("Aussaat freigeben").Contains("Der Boden ist zu kalt, die Saat bekäme Kälte.",StringComparison.Ordinal),"Warnung im Saatplan · "+warned.Advice);  // ↳ Die Freigabe nennt die Folge.
        Must(Ui.BriefOf("Bodentemperatur messen")?.Effect==offer.Effect+$" · zuletzt {Valley.Clock(reading.Minute)} Uhr {SoilDay.Degrees(reading.Value)}","Messen nennt den heutigen Wert");  // ↳ Der Wert bleibt an der Taste sichtbar.
        Fits(warned,"kalt");  // ↳ Die Zeilen mit Messung passen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den Saatplan mit Warnung.
        int text=Desk.Text;Desk.Text=120;yield return 0;yield return 0;  // ↳ Große Schrift.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Taste und Freigabe bleiben getrennt und ungekürzt.
        Desk.Text=text;yield return 0;  // ↳ Stellt die Schrift zurück.

        // Jede Beetkultur in jedem Fall: ohne Messung, andere Tiefe, veraltet, kalt, später Wert und Morgenwert über der Grenze.
        // Gerechnet auf einer Kopie des Hofs mit Extremwerten, damit auch Frost unter null und späte Uhrzeiten geprüft sind.
        var lab=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Kopie des Hofs, die Probe ändert V nicht.
        foreach(string crop in SeedDepth.Known){  // ↳ Alle Beetkulturen.
            var d=SeedDepth.Of(crop)!.Value;var draft=new SeedDraft(bed.Id,null,crop,0);  // ↳ Ein Saatplan ohne Speicherung.
            SoilReading Read(int day,int minute,int depth,int value)=>new(day,minute,bed.Id,crop,depth,value,value,value);  // ↳ Messwert, Mittel und Oberfläche gleich.
            foreach(var (today,log) in new (int,SoilReading?)[]{(1,null),(1,Read(1,420,d.Depth==1?3:1,-SoilBook.Limit)),  // ↳ Ohne Messung und in anderer Tiefe.
                (999,Read(998,420,d.Depth,-SoilBook.Limit)),(1,Read(1,1439,d.Depth,-SoilBook.Limit)),  // ↳ Veraltet mit dreistelligem Tag, kalt um 23:59 Uhr.
                (1,Read(1,1439,d.Depth,SoilBook.Limit)),(1,Read(1,420,d.Depth,SoilBook.Limit))}){  // ↳ Später Wert und Morgenwert über der Grenze.
                lab.F.Day=today;lab.S.Soil=log==null?null:new SoilBook{Log=[log]};  // ↳ Genau eine Messung am Beet.
                var shown=lab.SowingSoil(draft)!;  // ↳ Aussage für diesen Fall.
                Fits(shown,$"{crop} · {shown.Verdict}");  // ↳ Alle drei Zeilen dieses Falls.
            }  // ↳ Ende der Fälle.
        }  // ↳ Ende der Kulturen.
        Must(cramped.Count==0,"Bodenzeilen passen nicht\n"+string.Join("\n",cramped));  // ↳ Nennt alle zu breiten Zeilen auf einmal.

        // Aussaat trotz Warnung: Die Freigabe sät, die Saat bekommt in der ersten Nacht Kälte, der Befund nennt sie schon jetzt.
        Hit("Aussaat freigeben");yield return 0;Drain();yield return 0;  // ↳ Die Entscheidung bleibt beim Spieler.
        var sown=V.F.Find(bed.Id)!;  // ↳ Das bepflanzte Beet.
        Must(sown.Crop=="tomato"&&V.Diary.Sowing==null&&!Ui.PlanningSeed&&V.InspectPlant(sown).Causes.HasFlag(Injury.Frost),"Aussaat trotz Warnung mit Kälte im Befund");  // ↳ Warnung und Wirkung stimmen.
        Must(!V.ActionsAt(bed.Id,"tomato",0).Any(a=>a.Key=="soil_probe"),"Kein Messgriff am bepflanzten Beet");  // ↳ Gemessen wird vor der Aussaat.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK SAATTIEFE IM SPIEL · Rechtsklick aufs freie Beet und „Messen“ im Saatplan führen denselben Handgriff aus, nur für Wärmekeimer · "+  // ↳ Meldet das Ergebnis.
            $"Saatplan vor und nach der Messung, Warnung bei {SoilDay.Degrees(reading.Value)} unter 10 °C mit Hinweis an der Freigabe · Aussaat trotz Warnung möglich, Kälte im Befund · "+  // ↳ Messwert dieses Morgens.
            $"{texts} Bodenzeilen für {SeedDepth.Known.Count} Beetkulturen passen · {regions} Bedienflächen ohne Überlagerung bei normaler und großer Schrift · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Zeilen und Flächen.
    }  // ↳ Ende von SoilChecks
}  // ↳ Ende von Main
