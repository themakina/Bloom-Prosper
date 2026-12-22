using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Verhaltensprobe für den Hoftag aus der Ego-Ansicht (BP-100.03, BP-100.04): Beet anlegen, säen, gießen, ruhen, ernten
// und verkaufen, ohne die Ego-Ansicht zu verlassen. Werkzeuge mit Fenster geben den Zeiger frei, Ernten wirkt am Fadenkreuz.
public partial class Main  // ↳ Ergänzt die Clientproben um den Hoftag in der Ego-Ansicht
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoFarmChecks()  // ↳ Clientprobe für einen ganzen Hoftag aus der Ego-Ansicht
    {  // ↳ Beginn von EgoFarmChecks
        if(!Testing)throw new InvalidOperationException("Hofprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egohof";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Taste Y schaltet in die Ego-Ansicht.
        Must(w.Ego&&EgoLook,"Ego-Ansicht mit Mausblick");  // ↳ Ausgangslage wie beim Spielen mit der Maus.
        bool kept=true;  // ↳ Die Ego-Ansicht bleibt in jedem Bild erhalten.
        void Frame(){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);kept&=w.Ego;}  // ↳ Ein Bild Spielzeit mit Figur und Kamera.
        var spot=V.BedSpot()??throw new InvalidOperationException("Kein freies Beetfeld im Probehof.");  // ↳ Dasselbe freie Feld wie in der Einstiegshilfe.
        // Blick auf ein Feld richten, wie mit Maus oder Pfeiltasten: Drehen und Neigen über denselben Weg.
        void Aim(Cell c){  // ↳ Richtet das Fadenkreuz auf die Mitte des Felds.
            for(int i=0;i<3;i++){  // ↳ Das Auge sitzt vor dem Kopf und wandert beim Drehen ein wenig mit.
                w.Camera(V,h,true);  // ↳ Auge an der aktuellen Stelle.
                var d=w.OnGround(WorldView.Grid(c) with{Y=0})-w.Eye.GlobalPosition;  // ↳ Vom Auge zum Boden des Felds.
                float yaw=Mathf.Atan2(-d.X,-d.Z),pitch=Mathf.Atan2(d.Y,new Vector2(d.X,d.Z).Length());  // ↳ Nötige Himmelsrichtung und Neigung.
                w.Turn(Mathf.RadToDeg(Mathf.Wrap(w.Yaw-yaw,-Mathf.Pi,Mathf.Pi)),Mathf.RadToDeg(w.EgoPitch-pitch));  // ↳ Eigenes Drehen hat Vorrang vor der Blickführung.
            }  // ↳ Ende der Annäherung
            w.Camera(V,h,true);  // ↳ Bild mit dem neuen Blick.
        }  // ↳ Ende von Aim
        float Gap()=>new Vector2(V.Player.At.X-spot.X,V.Player.At.Z-spot.Z).Length();  // ↳ Abstand der Hofperson zum Beetplatz in Feldern.
        // Erst ein paar Schritte vom Beetplatz weg, dann mit W hin. Der Blick wird wie mit der Maus nachgeführt.
        float start=Gap();int walked=0;  // ↳ Ausgangsabstand und gehaltene Bilder.
        var at=V.Player.At;  // ↳ Standort zu Beginn, meist vor der Haustür.
        var off=new[]{(1,0),(-1,0),(0,1),(0,-1)}.Where(d=>Enumerable.Range(1,4).All(i=>V.Map.Free(new(at.X+d.Item1*i,at.Z+d.Item2*i))))  // ↳ Vier freie Felder in gerader Linie.
            .OrderByDescending(d=>new Vector2(at.X+d.Item1*4-spot.X,at.Z+d.Item2*4-spot.Z).Length()).First();  // ↳ Die Richtung, die am weitesten vom Beetplatz wegführt.
        Aim(new(at.X+off.Item1*4,at.Z+off.Item2*4));for(int i=0;i<90;i++){w.Move(new Vector2(0,-1),h);Frame();}  // ↳ In diese Richtung blicken und W halten.
        for(int i=0;i<240&&(i==0||V.Player.Jobs.Count>0);i++){w.Move(Vector2.Zero,h);Frame();}  // ↳ Loslassen und anhalten.
        float away=Gap();  // ↳ Abstand nach den Schritten weg.
        Must(away>=start+1.5f&&kept,$"Mit W vom Beetplatz weg, {start:0.0} → {away:0.0} Felder");  // ↳ Schritte über denselben Gehbefehl.
        for(int i=0;i<4800&&Gap()>3.2f;i++){if(i%15==0)Aim(spot);w.Move(new Vector2(0,-1),h);Frame();walked++;}  // ↳ Taste vor halten.
        for(int i=0;i<240&&(i==0||V.Player.Jobs.Count>0);i++){w.Move(Vector2.Zero,h);Frame();}  // ↳ Loslassen und anhalten.
        float near=Gap();  // ↳ Abstand nach dem Gehen.
        Must(near<=3.6f&&walked>0&&kept,$"Mit W zum Beetplatz, Abstand {near:0.0} statt {away:0.0}");  // ↳ Nur Schritte über den Gehbefehl.
        // Beet anlegen: Das Werkzeug öffnet sein Fenster, der Zeiger ist frei und wirkt wie in der Hofansicht.
        var before=V.F.Tiles.ToList();  // ↳ Beete vor der Probe.
        Hit("Beete");yield return 0;UpdateEgoLook();  // ↳ Werkzeug in der Leiste.
        Must(w.Ego&&!EgoLook&&Panel=="garden","Werkzeugfenster gibt den Zeiger frei");  // ↳ Klicks wirken am Zeiger.
        Hit("Beetgruppe");yield return 0;Hit("Rechteck");yield return 0;  // ↳ Klassisches Vier-Quadratmeter-Beet.
        Aim(spot);Plot(spot.X,spot.Z);yield return 0;Hit("Beete anlegen");  // ↳ Klick auf die Wiese vor der Hofperson.
        int hoe=0;for(int i=0;i<900&&V.Busy;i++){Frame();hoe++;}Drain();for(int i=0;i<30;i++)Frame();  // ↳ Hingehen und Hacken, danach im Schnelllauf.
        var bed=V.F.Tiles.Except(before).ToList();  // ↳ Neu angelegte Beete.
        Must(bed.Count==1&&bed[0].Bed&&kept,"Beet aus der Ego-Ansicht angelegt");  // ↳ Ein Beet, Ego-Ansicht durchgehend.
        // Säen und Gießen über die Fenster der Werkzeuge.
        yield return 0;Hit("Saatgut");yield return 0;Hit("Radieschen");yield return 0;  // ↳ Saat wählen, nachdem die Leiste neu gezeichnet ist.
        Aim(spot);Plot(spot.X,spot.Z);Drain();for(int i=0;i<30;i++)Frame();yield return 0;  // ↳ Klick auf das neue Beet.
        Must(bed[0].Crop=="radish"&&kept,"Radieschen gesät");  // ↳ Aussaat am Zeiger.
        decimal wet=bed[0].Soil.ExactMoisture;  // ↳ Bodenfeuchte vor dem Gießen.
        Hit("Gießen");yield return 0;  // ↳ Gießen wählen.
        Aim(spot);Plot(spot.X,spot.Z);V.Advance(.7);yield return 0;Drain();for(int i=0;i<30;i++)Frame();yield return 0;  // ↳ Klick auf das Beet.
        Must(bed[0].Soil.ExactMoisture>wet&&kept,"Beet gegossen");  // ↳ Feuchter Boden im Beet.
        // Ruhen bis zur Ernte.
        for(int i=0;i<4&&!bed[0].Ready;i++){Hit("Ausruhen");yield return 0;Hit("Ruhe beginnen");Drain();yield return 0;}  // ↳ Ruhe wie im ersten Hoftag.
        for(int i=0;i<30;i++)Frame();  // ↳ Kamera nach dem Schnelllauf.
        Must(bed[0].Ready&&w.Ego,"Radieschen reif, Ego-Ansicht nach der Ruhe");  // ↳ Die Ruhe verlässt die Ansicht nicht.
        // Ernten ohne Fenster: Der Mausblick fängt den Zeiger, der Klick wirkt am Fadenkreuz.
        Open("");yield return 0;Hit("Ernten");yield return 0;UpdateEgoLook();  // ↳ Werkzeug ohne eigenes Fenster.
        Must(Panel==""&&EgoLook,"Ernten mit Mausblick");  // ↳ Zeiger gefangen.
        decimal stock=V.Stock;  // ↳ Vorrat vor der Ernte.
        Aim(spot);Plot(spot.X,spot.Z);yield return 0;  // ↳ Linksklick am Fadenkreuz.
        Must(V.Busy,"Ernteauftrag am Fadenkreuz");  // ↳ Der Klick erteilt den Auftrag.
        Drain();for(int i=0;i<30;i++)Frame();yield return 0;  // ↳ Hingehen und ernten.
        Must(V.Stock>stock&&kept,"Ernte im Vorrat");  // ↳ Ware im Lager.
        // Verkaufen: Das Handelsfenster schickt die Hofperson zum Markt, die Kamera bleibt in ihren Augen.
        decimal cash=V.F.Money;  // ↳ Geld vor dem Verkauf.
        Hit("Handel");yield return 0;yield return 0;Hit("Zum Markt bringen");yield return 0;  // ↳ Wie im ersten Hoftag.
        Must(w.Ego&&V.Busy,"Verkaufsweg in der Ego-Ansicht");  // ↳ Kein Sprung zur Verfolgung von oben.
        int sale=0;for(int i=0;i<600&&V.Busy;i++){Frame();sale++;}Drain();for(int i=0;i<30;i++)Frame();yield return 0;  // ↳ Unterwegs, dann im Schnelllauf.
        Must(V.F.Money>cash&&kept,"Verkauft, die Ego-Ansicht blieb");  // ↳ Erlös gebucht.
        KeyPress(Key.Y);yield return 0;UpdateEgoLook();  // ↳ Zurück zur Hofansicht.
        Must(!w.Ego&&!EgoLook,"Rückkehr in die Hofansicht");  // ↳ Zeiger frei.
        Open("");  // ↳ Fenster schließen.
        GD.Print($"OK EGOHOF · mit W ein paar Schritte weg ({start:0.0} → {away:0.0} Felder) und zurück zum Beetplatz ({walked} Bilder, {near:0.0} Felder), Beet anlegen, Radieschen säen und gießen mit freiem Zeiger im Werkzeugfenster, Ruhe bis zur Reife, Ernten am Fadenkreuz, Verkauf auf dem Marktweg mit {Euro.Show(V.F.Money-cash)} Erlös, durchgehend in der Ego-Ansicht");  // ↳ Ergebnis der Probe.
    }  // ↳ Ende von EgoFarmChecks
}  // ↳ Ende von Main
