using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> WorkChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        phase="Arbeitsplan";
        LoadWorld(Valley.Create(263));
        yield return 0;
        var beds=new Cell[]{new(7,4),new(-8,0),new(6,0),new(-8,4)};
        foreach(var c in beds)Must(V.Order("hoe",c).Ok,"Beetplanung");
        var before=ValleyStore.Encode(V);
        yield return 0;
        Hit("Schnell jobs");yield return 0;
        Hit("Gartenroute");yield return 0;
        Must(Panel=="route"&&Frozen,"Planung hält an");Simulate(.5f);
        for(int n=1;n<=4;n++){Hit("Station "+n);yield return 0;}
        Hit("Station 2");yield return 0;
        Hit("Früher");yield return 0;
        Hit("Auslassen");yield return 0;
        Hit("Zurücksetzen");yield return 0;
        Hit("Kürzere Route suchen");yield return 0;yield return 0;Shot("gartenroute");
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau verändert Welt");
        Hit("Verwerfen");yield return 0;Must(!Frozen&&V.Player.Jobs[0].Goal==beds[0],"verwerfen");
        Hit("Gartenroute");yield return 0;Hit("Kürzere Route suchen");yield return 0;
        Hit("Übernehmen");yield return 0;
        Must(V.Player.Jobs.Count==4&&V.Player.Jobs[0].Goal==beds[1]&&!Frozen,"übernehmen");
        var point=World.Target;float oldYaw=World.Yaw,radius=World.Distance;
        GD.Print("OK GARTENROUTE · Pause, Kartenziel, Umstellen, Auslassen, Zurücksetzen, Verwerfen, Übernehmen");
        void Seek(string action,double fraction){
            for(int i=0;i<2000;i++){
                var a=V.Player;
                if(a.Action==action&&a.Work>=Valley.Length(a.Jobs[0])*fraction)return;
                V.Advance(.0125);
                World.Display(V,.0125f,false);
            }
            throw new InvalidOperationException("Arbeit nicht erreicht "+action);
        }
        Seek("hoe",.257);
        Hit("Nahansicht 0");yield return 0;yield return 0;
        var worker=World.Actor(V.Player);
        Must(World.InCloseUp&&World.Distance<5&&worker.Specks>0,"Nahansicht der Hacke");
        Shot("lockern");
        KeyPress(Shortcut("track"));yield return 0;
        Must(!World.Follow&&World.Target.DistanceTo(point)<.002f&&World.Distance==radius&&World.Yaw==oldYaw,"Ansicht wiederherstellen");
        Drain();
        Must(V.Order("sow",beds[2],"radish",1).Ok,"Dichte Saat");
        yield return 0;Seek("sow",.884);
        Hit("Folgen 0");yield return 0;yield return 0;
        Must(worker.Phase>.88f&&worker.Phase<.91f&&worker.Specks>0,"Aussaat folgt der Dichte");
        Shot("aussaat");
        Drain();yield return 0;
        var water=beds[2];
        Hit("Gießen");yield return 0;
        Hit("Nach Bedarf");yield return 0;
        Must(IrrigationGoal==0&&!V.Busy,"Vorgabe ist keine Buchung");
        Hit("Voll gießen");yield return 0;
        Must(IrrigationGoal==100,"Vorrat wiederherstellen");Open("");
        Must(V.Order("water",water).Ok,"Beet gießen");
        KeyPress(Shortcut("track"));yield return 0;
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;yield return 0;Shot("wasserweg");
        var planned=V.Player.Jobs.Single();
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;
        Must(planned==V.Player.Jobs.Single()&&V.S.Water.Total==0,"Unverbindliche Dosis");
        Hit("Zur Route");yield return 0;Hit("Zurücksetzen");yield return 0;
        Hit("Gießmenge");yield return 0;Hit("Nach Bedarf");yield return 0;Shot("giessplan");
        Hit("Übernehmen");yield return 0;
        Must(V.Player.Jobs.Single().WaterTarget==0&&V.WaterRequired(planned)>V.WaterRequired(V.Player.Jobs.Single()),"Sparsame Dosis");
        KeyPress(Key.Escape);yield return 0;Must(!Frozen&&Panel=="","Escape");
        Seek("water",.45);
        Hit("Folgen 0");yield return 0;yield return 0;
        Must(worker.Dose>0&&worker.Specks>=56&&worker.FirstDrop.IsFinite()&&worker.FirstDrop.Y>.15f,"Gießstrahl");
        decimal spent=worker.Dose;
        var drop=worker.FirstDrop;var pose=worker.Transform;
        World.Display(V,.21f,true);
        Must(drop.IsEqualApprox(worker.FirstDrop)&&pose.IsEqualApprox(worker.Transform),"Stillstand");
        Shot("giessen");V.Advance(.123);yield return 0;
        Must(drop.DistanceTo(worker.FirstDrop)>.01f,"bewegter Gießstrahl");
        var halfway=ValleyStore.Encode(V);
        LoadWorld(ValleyStore.Decode(halfway));yield return 0;
        Hit("Folgen 0");yield return 0;
        Must(World.Actor(V.Player).Specks>0,"nach Laden");
        Drain();yield return 0;
        Must(World.Actor(V.Player).Specks==0&&V.S.Water.Total==spent,"nur eine Entnahme");
        Must(V.Build("path",new(2,2)).Ok,"Weg anlegen");
        float max=0;
        for(int i=0;i<100;i++){
            float x=1.5f+i*.01f;
            max=Math.Max(max,Math.Abs(World.Contact(x+.01f,2.5f)-World.Contact(x,2.5f)));
        }
        Must(max<.004f&&World.Contact(2.5f,2.5f)>.07f&&World.Contact(1.5f,2.5f)==0,"Wegübergang");
        yield return 0;
        GD.Print("OK HANDARBEIT · Nahansicht, Rückkehr, Hacke, dichte Saat, Gießstrahl, Pause, Laden und 100 Wegproben");
    }
}
