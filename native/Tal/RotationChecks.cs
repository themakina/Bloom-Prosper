using Godot;  // ↳ Nutzt die Ausgabe von Godot.
using Bloom;  // ↳ Nutzt die Fruchtfolgeregeln des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Kohlpause.
{  // ↳ Beginn von Main
    // Kohlpause im Spiel (BP-040.04, BP-040.05). Geprüft werden das Beetfenster eines geräumten Romanesco-Beets mit Brokkoli
    // als gewählter Saat, der Hinweis mit Resttagen und Ausweichbeet ungekürzt auf der Seitenkarte, das Vergleichsbeet
    // ohne Hinweis, die Hinweise für Ölrettich und Phacelia, die Warnung im Zonenfenster vor dem Auftrag, die Warnung im
    // Saatplan vor der Freigabe, die Aussaat in der Pause, die Ursachen-Seite mit dem Abzug, das Laden und die Regeln für
    // Bedienelemente. Das Ansehen der Beetfenster ändert den Spielstand nicht.
    IEnumerable<int> RotationChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Kohlpause";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var start=Valley.Create(263);start.F.Options.Length=7;start.F.Money=500;  // ↳ Kurze Jahreszeiten und genug Geld für Saat.
        LoadWorld(start);Open("");yield return 0;  // ↳ Ein frischer Hof.
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Führt einen Befehl aus und wartet die Arbeit ab.
        Tile Bed(Cell at)=>V.F.Find(V.At(at)!.Id)!;  // ↳ Das Beet an dieser Stelle.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        // Breitenprobe für Texte ohne Schaltfläche: Der Hinweis muss bei kleinster Schrift ungekürzt passen.
        const float span=347,reason=467;  // ↳ Breite der Seitenkarte wie Span im Beetfenster, Breite einer Empfehlung auf der Ursachen-Seite.
        void Fits(string text,float width,string where)=>Must(Ui.SkyWidth(text,13)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Misst in der Schrift des Fensters.

        // Drei Beete, Romanesco auf dem ersten bis zur Ernte.
        var beds=new List<Cell>();  // ↳ Stellen der neuen Beete.
        for(int z=0;z<=12&&beds.Count<3;z+=2)for(int x=-2;x<=12&&beds.Count<3;x+=2){  // ↳ Probiert die Stellen im Raster.
            var c=new Cell(x,z);var r=V.Order("hoe",c);  // ↳ Hacken an dieser Stelle.
            if(!r.Ok)continue;  // ↳ Belegte Stellen überspringen.
            Do(r);beds.Add(V.By(V.At(c)!.Id)!.At);  // ↳ Merkt die Stelle des fertigen Beets.
        }  // ↳ Ende von Zählschleife
        Must(beds.Count==3,"Drei Beete");  // ↳ Genug Platz auf dem Hof.
        Cell roman=beds[0];  // ↳ Das belastete Beet.
        Do(V.Buy("romanesco"));Do(V.Order("sow",roman,"romanesco"));  // ↳ Saat aus dem Handel.
        for(int day=0;day<12&&!Bed(roman).Ready;day++){  // ↳ Gießen, jäten und Tag beenden bis zur Reife.
            var t=Bed(roman);  // ↳ Das Beet am Morgen.
            if(t.Weed)Do(V.Order("weed",roman));  // ↳ Unkraut entfernen.
            if(V.S.Water.Need(t)>0)Do(V.Order("water",roman));  // ↳ Gießen.
            var night=V.Finish();Must(night.Ok,night.Message);  // ↳ Schließt den Tag ab.
        }  // ↳ Ende von Zählschleife
        Do(V.Order("harvest",roman));var a=Bed(roman);  // ↳ Ernte räumt das Beet.
        Must(a.Crop==""&&a.CruciferDay==V.F.Day&&V.Game.PauseLeft(a)==V.Game.CabbageYear,"Romanesco geräumt");  // ↳ Die Pause beginnt.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Beetfenster mit Brokkoli als gewählter Saat: Resttage und Ausweichbeet stehen vorn und passen ungekürzt.
        Crop="broccoli";Density=0;Inspect(a.Id,false);yield return 0;yield return 0;  // ↳ Öffnet das Beet wie ein Klick.
        Must(Panel=="info"&&Selected==a.Id,"Beetfenster offen");  // ↳ Die Seitenkarte zeigt das Beet.
        var free=V.Game.PauseFree(a)!;  // ↳ Freies Beet ohne Pause.
        string head=$"Kohlpause noch {Game.PauseDays(V.Game.PauseLeft(a))}  ·  Beet {free.Id} ohne Pause";  // ↳ Der Teil vor dem Nährstoffhinweis.
        Must(V.Game.Advice(a,Crop,Density).StartsWith(head+"  ·  ",StringComparison.Ordinal),"Hinweis im Beetfenster · "+V.Game.Advice(a,Crop,Density));  // ↳ Dieselbe Zeile wie in der Seitenkarte.
        Fits(head,span,"Beetfenster Brokkoli");  // ↳ Resttage und Ausweichbeet bleiben lesbar.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Inspect(free.Id,false);yield return 0;yield return 0;  // ↳ Das genannte Ausweichbeet.
        Must(Selected==free.Id&&!V.Game.Advice(free,Crop,Density).Contains("Kohlpause"),"Ausweichbeet ohne Hinweis");  // ↳ Dort steht keine Warnung.
        // Zwischenfrüchte: Ölrettich unterbricht die Pause, Phacelia lässt sie laufen.
        Crop="oilradish";Inspect(a.Id,false);yield return 0;  // ↳ Ölrettich als gewählte Saat.
        string oil=V.Game.Advice(a,Crop,Density);  // ↳ Hinweis für Ölrettich.
        Must(oil.StartsWith("Kreuzblütler: Kohlpause beginnt nach Räumung neu  ·  ",StringComparison.Ordinal),"Hinweis Ölrettich · "+oil);  // ↳ Ölrettich ist selbst Wirt.
        Fits("Kreuzblütler: Kohlpause beginnt nach Räumung neu",span,"Beetfenster Ölrettich");  // ↳ Der Hinweis passt.
        Crop="phacelia";yield return 0;  // ↳ Phacelia als gewählte Saat.
        string bee=V.Game.Advice(a,Crop,Density);  // ↳ Hinweis für Phacelia.
        string run=$"Kohlpause läuft weiter, noch {Game.PauseDays(V.Game.PauseLeft(a))}";  // ↳ Der Teil vor dem Fruchtwechsel.
        Must(bee.StartsWith(run+"  ·  Familienwechsel  ·  ",StringComparison.Ordinal),"Hinweis Phacelia · "+bee);  // ↳ Phacelia setzt die Pause fort.
        Fits(run+"  ·  Familienwechsel",span,"Beetfenster Phacelia");  // ↳ Pause und Fruchtwechsel passen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Beetfenster mit den Zwischenfrüchten.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Hinweise legen nichts an.

        // Zonenfenster mit dem Beet in der Pause und dem Ausweichbeet: Die Warnung steht vor dem Auftrag unter der Saatwahl (BP-040.04).
        Open("zones");yield return 0;  // ↳ Öffnet die Mehrfachauswahl, ohne gespeicherte Zone mit leerer Auswahl.
        GroupIds=[a.Id,free.Id];GroupCrop="radish";yield return 0;yield return 0;  // ↳ Markiert beide Beete wie mit dem Rahmen, Radieschen sind kein Kohl.
        Must(Panel=="zones"&&Ui.ZoneWarning=="","Radieschen ohne Warnung");  // ↳ Radieschen zählen nicht als Kohl.
        var calm=Ui.Faces.First(f=>f.Id=="Zone speichern").Bounds;  // ↳ Lage der Speichertaste ohne Warnung.
        GroupCrop="broccoli";yield return 0;yield return 0;  // ↳ Brokkoli als Saat der Zone.
        string expect=$"Kohlpause auf Beet {a.Id}, dort eine Gütestufe weniger";  // ↳ Derselbe Wortlaut wie in der Meldung nach dem Auftrag.
        var moved=Ui.Faces.First(f=>f.Id=="Zone speichern").Bounds;  // ↳ Lage der Speichertaste unter der Warnung.
        Must(Ui.ZoneWarning==expect&&moved.Position.Y>calm.Position.Y+15,$"Warnung im Zonenfenster · {Ui.ZoneWarning} · Speichern bei {calm.Position.Y:0} und {moved.Position.Y:0}");  // ↳ Nur das Beet mit Pause, die Taste rückt darunter.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die tiefer gerückten Schaltflächen überlagern nichts.
        Hit("Zone speichern");yield return 0;yield return 0;  // ↳ Speichert Auswahl und Saat.
        Must(V.S.Zones.Count==1&&Ui.TipFor("Aussäen")==expect+".","Aussäen nennt die Kohlpause · "+Ui.TipFor("Aussäen"));  // ↳ Hinweis beim Zeigen auf den Auftrag.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Gespeicherte Zone mit Warnung.
        Hit("Gruppierung auflösen");yield return 0;yield return 0;  // ↳ Löst die Probezone über das Fenster wieder auf.
        Must(V.S.Zones.Count==0&&Ui.ZoneWarning=="",$"Zone aufgelöst · {V.S.Zones.Count} · {Ui.ZoneWarning}");  // ↳ Ohne Auswahl keine Warnung.
        Open("");yield return 0;  // ↳ Schließt das Zonenfenster.

        // Saatplan des Beets in der Pause: Brokkoli nennt die Kohlpause vor der Freigabe, Radieschen nicht (BP-040.04).
        Crop="radish";Must(V.RememberSowing(a.Id,"radish",0).Ok,"Saatplan Radieschen");  // ↳ Gemerkter Saatplan ohne Kohl.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;yield return 0;  // ↳ Normaler Weg zum gemerkten Beet.
        var still=Ui.Faces.First(f=>f.Id=="Aussaat freigeben").Bounds;  // ↳ Lage der Freigabe ohne Warnung.
        Must(Ui.PlanningSeed&&Ui.SeedPauseWarning==""&&!Ui.TipFor("Aussaat freigeben").Contains("Kohlpause",StringComparison.Ordinal),"Saatplan Radieschen ohne Warnung");  // ↳ Radieschen zählen nicht als Kohl.
        Open("");yield return 0;  // ↳ Schließt den Saatplan.
        Crop="broccoli";Do(V.Buy("broccoli"));Must(V.RememberSowing(a.Id,"broccoli",0).Ok,"Saatplan Brokkoli");  // ↳ Saat liegt bereit, derselbe Bereich mit Kohl ersetzt den Merkzettel.
        SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;yield return 0;  // ↳ Öffnet den Saatplan erneut.
        string sowing=$"Kohlpause noch {Game.PauseDays(V.Game.CabbageYear)}, Brokkoli verliert eine Gütestufe  ·  Beet {free.Id} ohne Pause";  // ↳ Restdauer, Folge und Ausweichbeet.
        var lower=Ui.Faces.First(f=>f.Id=="Aussaat freigeben").Bounds;  // ↳ Lage der Freigabe unter der Warnung.
        Must(Ui.PlanningSeed&&Ui.SeedPauseWarning==sowing&&V.SowingPause(V.Diary.Sowing!)==sowing&&!Ui.Locked("Aussaat freigeben")&&  // ↳ Fenster und Kern nennen dieselbe Warnung, die Freigabe bleibt möglich.
            Ui.TipFor("Aussaat freigeben").StartsWith(sowing+". ",StringComparison.Ordinal)&&lower.Position.Y>still.Position.Y+15,  // ↳ Hinweis an der Freigabe, die Taste rückt darunter.
            $"Warnung im Saatplan · {Ui.SeedPauseWarning} · Freigabe bei {still.Position.Y:0} und {lower.Position.Y:0} · {Ui.TipFor("Aussaat freigeben")}");  // ↳ Nennt Text, Lage und Hinweis im Fehlerfall.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die tiefer gerückten Schaltflächen überlagern nichts.
        Hit("Saatplan verwerfen");yield return 0;yield return 0;  // ↳ Entfernt den Merkzettel über das Fenster.
        Must(V.Diary.Sowing==null,"Saatplan verworfen");  // ↳ Kein Saatplan bleibt zurück.
        Open("");SwitchTool("look");yield return 0;  // ↳ Zurück zur neutralen Hofansicht.

        // Brokkoli trotz Warnung: Die Ursachen-Seite nennt die Kohlpause mit ihrem Abzug.
        Crop="broccoli";Do(V.Buy("broccoli"));Do(V.Order("sow",roman,"broccoli"));a=Bed(roman);  // ↳ Aussaat in der Pause.
        Must(a.CabbagePause==V.Game.CabbageYear&&V.Game.CabbagePenalty(a)==1,"Aussaat in der Pause");  // ↳ Noch am Erntetag gesät.
        Ui.OpenCauses();yield return 0;yield return 0;  // ↳ Hofbuch, Seite Ursachen.
        Must(Ui.HasAction($"Ursachen Beet {a.Id}"),"Beet in der Ursachenliste");  // ↳ Das Beet steht in der Liste.
        Hit($"Ursachen Beet {a.Id}");yield return 0;yield return 0;  // ↳ Wählt das Beet.
        var causes=V.CausesOf(a.Id)!;var cause=causes.Causes.Single(x=>x.Label=="Kohlpause");  // ↳ Einfluss aus derselben Rechnung.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.CausesTab&&cause.Grade==-1&&causes.Grade==V.Game.Grade(a)&&causes.GradeSum==causes.Grade,"Ursache Kohlpause");  // ↳ Abzug wie im Kern.
        Fits(cause.Advice,reason,"Ursachen-Seite");  // ↳ Die Empfehlung passt in die Zeile.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ursachen-Seite.
        Open("");yield return 0;  // ↳ Schließt das Hofbuch.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;a=Bed(roman);  // ↳ Speichern und Laden.
        Must(a.CabbagePause==V.Game.CabbageYear&&V.Game.CabbagePenalty(a)==1&&a.CruciferDay>0,"Pause nach dem Laden");  // ↳ Beide Felder bleiben erhalten.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK KOHLPAUSE IM SPIEL · Beetfenster nach Romanesco nennt für Brokkoli {Game.PauseDays(V.Game.CabbageYear)} und Beet {free.Id} ohne Pause, ungekürzt · "+  // ↳ Meldet das Ergebnis.
            $"Ausweichbeet ohne Hinweis · Ölrettich beginnt die Pause neu, Phacelia lässt sie laufen · Zonenfenster warnt vor dem Auftrag nur für Beet {a.Id}, auch beim Zeigen auf Aussäen · "+  // ↳ Hinweise im Beet- und Zonenfenster.
            $"Saatplan nennt für Brokkoli die Kohlpause vor der Freigabe, Radieschen ohne Warnung · "+  // ↳ Warnung im Saatplan.
            $"Ursachen-Seite mit Kohlpause und Abzug wie im Kern · "+  // ↳ Hinweise und Ursache.
            $"Ansehen ohne Änderung, Laden mit Pause · {regions} Bedienbereiche geprüft");  // ↳ Spielstand und Bedienregeln.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Hinterlässt einen frischen Hof für die nächste Probe.
    }  // ↳ Ende von RotationChecks
}  // ↳ Ende von Main
