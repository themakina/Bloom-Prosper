using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> BearingChecks(){
        for(int i=1;i<=9;i++){
            int width=(1+(i-1)%3)*4,depth=(1+(i-1)/3)*3;
            var model=(MeshInstance3D)Architecture.Model("shed",i);
            var bb=model.GetAabb();
            model.Free();
            Must(bb.Position.X>=-width*.5f&&bb.End.X<=width*.5f&&bb.Position.Z>=-depth*.5f&&bb.End.Z<=depth*.5f
                &&bb.Size.X>width-.6f&&bb.Size.Z>depth-.6f&&bb.Size.Y>2.6f,"Hüllmaß "+i+" / "+bb);
        }
        GD.Print("OK Lagerhülle · neun 3D-Modelle, Dach und Fassade im gebuchten Grundriss");
        LoadWorld(Valley.Create(263));
        World.Focus(new(1,0,6),28);World.Pitch=1.22f;World.Yaw=0;
        yield return 0;yield return 0;
        Hit("Bauen");yield return 0;Hit("Geräteschuppen");yield return 0;
        Plot(1,7);yield return 0;
        Ui.Widget<HSlider>("bearing").Value=32;yield return 0;
        Must(Bearing==32&&Ui.Widget<SpinBox>("bearing.number").Value==32&&Ui.Widget<SpinBox>("bearing.number").GetLineEdit().Text=="32 °","Schieberegler");
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;
        Must(Bearing==19&&V.F.Money==32&&Approach is {Count:>0}&&!Ui.Named("Platzieren"),"Preisvorschau");
        Hit("+90°");yield return 0;
        Must(Bearing==109,"Vierteldrehung");KeyPress(Key.R);yield return 0;
        Must(Bearing==199,"Tastatur");
        var handle=TurnHandle()!.Value;
        var target=World.Eye.UnprojectPosition(new Vector3(5,0,7.5f));
        MouseAt(handle);
        QaInput=true;_Input(new InputEventMouseMotion{Position=target});QaInput=false;
        Must(Bearing==270,"Drehgriff greift");
        KeyPress(Key.Escape);yield return 0;
        Must(Bearing==199&&Anchor==new Cell(1,7),"Abbrechen hält Entwurf");
        MouseAt(handle);MouseAt(target,false);yield return 0;
        Must(Bearing==270&&Anchor==new Cell(1,7),"Drehen statt Umsetzen");
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;
        Hit("Vormerken");yield return 0;
        Must(V.PhaseCount==1&&V.F.Money==32&&V.At(new(1,7))==null,"Keine Vorabzahlung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));
        EarnGarden();
        var cap=V.Capacity;decimal cash=V.F.Money;
        yield return 0;Hit("Bauen");yield return 0;Hit("Phase öffnen");yield return 0;
        World.Focus(new(1,0,4),29);World.Pitch=1.12f;World.Yaw=0;
        yield return 0;yield return 0;
        Must(Bearing==19&&Approach is {Count:>0},"Geladener Entwurf");Shot("winkel");
        Hit("Platzieren");yield return 0;
        Must(Target is {Degrees:19,Modules:1}&&V.Capacity==cap+40&&V.F.Money==cash-85,"Bau mit Markterlösen");
        int id=Target!.Id;
        Hit("Lager ausbauen");yield return 0;
        Ui.Widget<HSlider>("bays").Value=2;yield return 0;
        Ui.Widget<SpinBox>("rows.shed.number").Value=2;yield return 0;
        Must(V.Capacity==cap+40&&V.F.Money==cash-85&&Moving==id&&Anchor==new Cell(1,7),"Voransicht");
        Ui.Widget<SpinBox>("rows.shed.number").Value=3;yield return 0;
        Must(!Ui.Named("Platzieren")&&V.F.Money==cash-85,"Grenze");
        Ui.Widget<HSlider>("rows.shed").Value=2;yield return 0;yield return 0;Shot("ausbau");
        Hit("Tor ausrichten");yield return 0;
        Must(Proposed(Anchor!.Value).Door==V.By(id)!.Door&&V.F.Money==cash-85,"Alten Zugang treffen");
        Hit("Zurücksetzen");yield return 0;
        Must(Bays==1&&DepthRows==1&&Bearing==19,"Ursprünglicher Bau");
        Ui.Widget<HSlider>("bays").Value=2;Ui.Widget<HSlider>("rows.shed").Value=2;yield return 0;
        Hit("Platzieren");yield return 0;
        Must(Target is {Degrees:19,Modules:4}&&Target.Id==id&&V.Capacity==cap+160&&V.F.Money==cash-340,"Zubau");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));
        var b=V.By(id)!;
        Must(b.Rows==2&&b.Bays==2&&b.Degrees==19&&V.Capacity==cap+160,"Lager lesen");
        World.Focus(WorldView.Locate(b),16);World.Pitch=.59f;World.Yaw=-.75f;
        yield return 0;yield return 0;
        var click=World.Eye.UnprojectPosition(WorldView.Locate(b)+Vector3.Up*1.6f);
        Must(World.Pick(V,click)==b.At,"Treffer im gedrehten Baukörper");
        MouseAt(click);MouseAt(click,false);yield return 0;
        Must(Target?.Id==id,"Inspektor");yield return 0;Shot("halle");
        Hit("Versetzen");yield return 0;
        Must(Proposed(b.Anchor)==(b with{Id=0}),"Maße und Lage übernommen");
        Hit("Platzieren");yield return 0;
        Must(V.By(id)==b&&V.F.Money==cash-340&&V.Capacity==cap+160,"Bautag bleibt erhalten, keine erneute Buchung");
        Hit("Zuweg planen");yield return 0;yield return 0;
        Must(Nodes&&RoadOK&&RoadPreview.Contains(V.Home.Door)&&RoadPreview.Contains(b.Door)&&
            RoadPreview.All(p=>V.At(p)==null)&&V.F.Money==cash-340,"Zuweg um alle Beete "+RoadHint);
        int n=RoadPreview.Count;
        Choose("paving",1);yield return 0;yield return 0;
        Shot("zuweg");
        Hit("Strecke bauen");yield return 0;
        Must(V.F.Money==cash-340-3*n&&V.At(b.Door)?.Pavers==true,"Geplanter Pflasterweg");
        Hit("Bau zurücknehmen");yield return 0;
        Must(V.F.Money==cash-340&&V.At(b.Door)==null,"Rücknahme des Zuwegs");
        GD.Print("OK Hausweg · Tür am alten Ort, Rücksetzen, automatischer Vorschlag um sechs Beete, Pflaster, Preis und Rücknahme");
        GD.Print("OK Baulage · Drehgriff, Esc, Tastatur, Regler, Zahl, Vorlage ohne Geld, echter Verkauf, Anbau, Hofgrenze, Treffer und Rücklesen");
    }
}
