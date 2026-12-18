using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> BearingChecks(){  // ↳ Definiert BearingChecks mit Rückgabetyp IEnumerable<int>
        for(int i=1;i<=9;i++){  // ↳ Wiederholt den Schritt, solange i<=9
            int width=(1+(i-1)%3)*4,depth=(1+(i-1)/3)*3;  // ↳ Legt width, depth vom Typ int an
            var model=(MeshInstance3D)Architecture.Model("shed",i);  // ↳ Initialisiert model mit (MeshInstance3D)Architecture.Model("shed"…
            var bb=model.GetAabb();  // ↳ Initialisiert bb mit model.GetAabb()
            model.Free();  // ↳ Ruft model.Free auf
            Must(bb.Position.X>=-width*.5f&&bb.End.X<=width*.5f&&bb.Position.Z>=-depth*.5f&&bb.End.Z<=depth*.5f  // ↳ Prüft bb.Position.X>=-width*.5f&&bb…
                &&bb.Size.X>width-.6f&&bb.Size.Z>depth-.6f&&bb.Size.Y>2.6f,"Hüllmaß "+i+" / "+bb);  // ↳ Ergänzt die Argumente von Must
        }  // ↳ Ende von Zählschleife
        GD.Print("OK Lagerhülle · neun 3D-Modelle, Dach und Fassade im gebuchten Grundriss");  // ↳ Gibt "OK Lagerhülle · neun 3D-Modelle… aus
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        World.Focus(new(1,0,6),28);World.Pitch=1.22f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Bauen");yield return 0;Hit("Geräteschuppen");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Plot(1,7);yield return 0;  // ↳ Ruft Plot auf
        Ui.Widget<HSlider>("bearing").Value=32;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("bearing")… auf 32
        Must(Bearing==32&&Ui.Widget<SpinBox>("bearing.number").Value==32&&Ui.Widget<SpinBox>("bearing.number").GetLineEdit().Text=="32 °","Schieberegler");  // ↳ Prüft „Schieberegler“
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("bearing… auf 19
        Must(Bearing==19&&V.F.Money==32&&Approach is {Count:>0}&&!Ui.Named("Platzieren"),"Preisvorschau");  // ↳ Prüft „Preisvorschau“
        Hit("+90°");yield return 0;  // ↳ Löst „+90°“ im Test aus
        Must(Bearing==109,"Vierteldrehung");KeyPress(Key.R);yield return 0;  // ↳ Prüft „Vierteldrehung“
        Must(Bearing==199,"Tastatur");  // ↳ Prüft „Tastatur“
        var handle=TurnHandle()!.Value;  // ↳ Initialisiert handle mit TurnHandle()!.Value
        var target=World.Eye.UnprojectPosition(new Vector3(5,0,7.5f));  // ↳ Initialisiert target mit World.Eye.UnprojectPosition(new Vector3(5…
        MouseAt(handle);  // ↳ Ruft MouseAt mit handle auf
        QaInput=true;_Input(new InputEventMouseMotion{Position=target});QaInput=false;  // ↳ Setzt QaInput auf true
        Must(Bearing==270,"Drehgriff greift");  // ↳ Prüft „Drehgriff greift“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(Bearing==199&&Anchor==new Cell(1,7),"Abbrechen hält Entwurf");  // ↳ Prüft „Abbrechen hält Entwurf“
        MouseAt(handle);MouseAt(target,false);yield return 0;  // ↳ Ruft MouseAt mit handle auf
        Must(Bearing==270&&Anchor==new Cell(1,7),"Drehen statt Umsetzen");  // ↳ Prüft „Drehen statt Umsetzen“
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("bearing… auf 19
        Hit("Vormerken");yield return 0;  // ↳ Löst „Vormerken“ im Test aus
        Must(V.PhaseCount==1&&V.F.Money==32&&V.At(new(1,7))==null,"Keine Vorabzahlung");  // ↳ Prüft „Keine Vorabzahlung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Ruft LoadWorld auf
        EarnGarden();  // ↳ Ruft EarnGarden auf
        var cap=V.Capacity;decimal cash=V.F.Money;  // ↳ Initialisiert cap mit V.Capacity
        yield return 0;Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        World.Focus(new(1,0,4),29);World.Pitch=1.12f;World.Yaw=0;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(Bearing==19&&Approach is {Count:>0},"Geladener Entwurf");Shot("winkel");  // ↳ Prüft „Geladener Entwurf“
        Hit("Platzieren");yield return 0;  // ↳ Löst „Platzieren“ im Test aus
        Must(Target is {Degrees:19,Modules:1}&&V.Capacity==cap+40&&V.F.Money==cash-85,"Bau mit Markterlösen");  // ↳ Prüft „Bau mit Markterlösen“
        int id=Target!.Id;  // ↳ Initialisiert id mit Target!.Id
        Hit("Lager ausbauen");yield return 0;  // ↳ Löst „Lager ausbauen“ im Test aus
        Ui.Widget<HSlider>("bays").Value=2;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("bays")… auf 2
        Ui.Widget<SpinBox>("rows.shed.number").Value=2;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("rows.shed… auf 2
        Must(V.Capacity==cap+40&&V.F.Money==cash-85&&Moving==id&&Anchor==new Cell(1,7),"Voransicht");  // ↳ Prüft „Voransicht“
        Ui.Widget<SpinBox>("rows.shed.number").Value=3;yield return 0;  // ↳ Setzt Ui.Widget<SpinBox>("rows.shed… auf 3
        Must(!Ui.Named("Platzieren")&&V.F.Money==cash-85,"Grenze");  // ↳ Prüft „Grenze“
        Ui.Widget<HSlider>("rows.shed").Value=2;yield return 0;yield return 0;Shot("ausbau");  // ↳ Setzt Ui.Widget<HSlider>("rows.shed"… auf 2
        Hit("Tor ausrichten");yield return 0;  // ↳ Löst „Tor ausrichten“ im Test aus
        Must(Proposed(Anchor!.Value).Door==V.By(id)!.Door&&V.F.Money==cash-85,"Alten Zugang treffen");  // ↳ Prüft „Alten Zugang treffen“
        Hit("Zurücksetzen");yield return 0;  // ↳ Löst „Zurücksetzen“ im Test aus
        Must(Bays==1&&DepthRows==1&&Bearing==19,"Ursprünglicher Bau");  // ↳ Prüft „Ursprünglicher Bau“
        Ui.Widget<HSlider>("bays").Value=2;Ui.Widget<HSlider>("rows.shed").Value=2;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("bays")… auf 2
        Hit("Platzieren");yield return 0;  // ↳ Löst „Platzieren“ im Test aus
        Must(Target is {Degrees:19,Modules:4}&&Target.Id==id&&V.Capacity==cap+160&&V.F.Money==cash-340,"Zubau");  // ↳ Prüft „Zubau“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));  // ↳ Ruft LoadWorld auf
        var b=V.By(id)!;  // ↳ Initialisiert b mit V.By(id)!
        Must(b.Rows==2&&b.Bays==2&&b.Degrees==19&&V.Capacity==cap+160,"Lager lesen");  // ↳ Prüft „Lager lesen“
        World.Focus(WorldView.Locate(b),16);World.Pitch=.59f;World.Yaw=-.75f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var click=World.Eye.UnprojectPosition(WorldView.Locate(b)+Vector3.Up*1.6f);  // ↳ Initialisiert click mit World.Eye.UnprojectPosition(WorldView…
        Must(World.Pick(V,click)==b.At,"Treffer im gedrehten Baukörper");  // ↳ Prüft „Treffer im gedrehten Baukörper“
        MouseAt(click);MouseAt(click,false);yield return 0;  // ↳ Ruft MouseAt mit click auf
        Must(Target?.Id==id,"Inspektor");yield return 0;Shot("halle");  // ↳ Prüft „Inspektor“
        Hit("Versetzen");yield return 0;  // ↳ Löst „Versetzen“ im Test aus
        Must(Proposed(b.Anchor)==(b with{Id=0}),"Maße und Lage übernommen");  // ↳ Prüft „Maße und Lage übernommen“
        Hit("Platzieren");yield return 0;  // ↳ Löst „Platzieren“ im Test aus
        Must(V.By(id)==b&&V.F.Money==cash-340&&V.Capacity==cap+160,"Bautag bleibt erhalten, keine erneute Buchung");  // ↳ Prüft „Bautag bleibt erhalten, keine erneute Buchung“
        Hit("Zuweg planen");yield return 0;yield return 0;  // ↳ Löst „Zuweg planen“ im Test aus
        Must(Nodes&&RoadOK&&RoadPreview.Contains(V.Home.Door)&&RoadPreview.Contains(b.Door)&&  // ↳ Prüft Nodes&&RoadOK&&RoadPreview…
            RoadPreview.All(p=>V.At(p)==null)&&V.F.Money==cash-340,"Zuweg um alle Beete "+RoadHint);  // ↳ Ruft RoadPreview.All mit p=>V.At(p)==null auf
        int n=RoadPreview.Count;  // ↳ Initialisiert n mit RoadPreview.Count
        Choose("paving",1);yield return 0;yield return 0;  // ↳ Ruft Choose auf
        Shot("zuweg");  // ↳ Ruft Shot mit "zuweg" auf
        Hit("Strecke bauen");yield return 0;  // ↳ Löst „Strecke bauen“ im Test aus
        Must(V.F.Money==cash-340-3*n&&V.At(b.Door)?.Pavers==true,"Geplanter Pflasterweg");  // ↳ Prüft „Geplanter Pflasterweg“
        Hit("Bau zurücknehmen");yield return 0;  // ↳ Löst „Bau zurücknehmen“ im Test aus
        Must(V.F.Money==cash-340&&V.At(b.Door)==null,"Rücknahme des Zuwegs");  // ↳ Prüft „Rücknahme des Zuwegs“
        GD.Print("OK Hausweg · Tür am alten Ort, Rücksetzen, automatischer Vorschlag um sechs Beete, Pflaster, Preis und Rücknahme");  // ↳ Gibt "OK Hausweg · Tür am alten Ort,… aus
        GD.Print("OK Baulage · Drehgriff, Esc, Tastatur, Regler, Zahl, Vorlage ohne Geld, echter Verkauf, Anbau, Hofgrenze, Treffer und Rücklesen");  // ↳ Gibt "OK Baulage · Drehgriff, Esc,… aus
    }  // ↳ Ende von BearingChecks
}  // ↳ Ende von Main
