using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> HarvestChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        phase="Ernteplanung";
        LoadWorld(Valley.Create(263));
        yield return 0;
        V.F.Money=200;
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4),new(4,4),new(-6,0),new(4,0),new(-6,4)];
        foreach(var c in beds)Must(V.Order("hoe",c).Ok,"Beet");
        Drain();
        Must(V.Buy("radish",6).Ok&&V.Buy("carrot",4).Ok,"Saat");
        for(int i=0;i<beds.Length;i++)
            Must(V.Order("sow",beds[i],i%2==0?"carrot":"radish",i==5?1:0).Ok,"säen");
        Drain();
        Must(V.Group(V.F.Tiles.Select(t=>t.Id)).Ok,"Gruppe");int id=V.S.Zones.Single().Id;
        for(int i=0;i<12&&V.F.Tiles.Any(t=>!t.Ready);i++){
            if(V.F.Tiles.Any(t=>t.Weed)){Must(V.GroupOrder(id,"weed").Ok,"Jäten");Drain();}
            if(V.F.Tiles.Any(t=>!V.Game.Wet(t)&&V.S.Water.Need(t)>0)){
                Must(V.GroupOrder(id,"water").Ok,"Gießen");Drain();
            }
            Must(V.Finish().Ok,"Wachstum");
        }
        foreach(var c in beds)Must(V.Order("harvest",c).Ok,"Ernte");
        byte[] before=ValleyStore.Encode(V);
        World.Yaw=.13f;
        yield return 0;
        Hit("Schnell jobs");yield return 0;
        Hit("Gartenroute");yield return 0;yield return 0;
        Must(Frozen&&Ui.ViewedCapacity==6,"Handkorb");
        Hit("Tour weiter");yield return 0;
        Must(Ui.ViewedStop==5,"zweite Tour beginnt vor dem Doppelbeet");
        Hit("Tour filtern");yield return 0;yield return 0;Shot("ernte-tour");
        Hit("Tour zurück");yield return 0;
        Hit("Transport 14");yield return 0;
        Must(Ui.ViewedCapacity==14&&!Ui.Named("Übernehmen"),"Vergleich ist keine Bestellung");
        Hit("Transport 24");yield return 0;yield return 0;
        Must(Ui.ViewedCapacity==24&&!Ui.Named("Auslassen")&&!Ui.Named("Kürzere Route suchen"),"kein Auftrag aus Fremdausrüstung");
        Shot("ernte-vergleich");
        Hit("Meine Ausrüstung zeigen");yield return 0;
        Hit("Kürzere Route suchen");yield return 0;yield return 0;Shot("ernte-plan");
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Welt und Kasse im Vergleich");
        Hit("Übernehmen");yield return 0;
        Must(!Frozen&&V.LoadLimit==6&&V.Player.Jobs.Count==8,"eigene Aufträge");
        var plan=GardenRun.Begin(V)!;
        double m=V.Player.Metres;
        Drain();
        Must(V.Stock==9&&Math.Abs(V.Player.Metres-m-plan.Metres)<1e-5&&V.InHand==0,"Ankunft");
        GD.Print("OK ERNTEWEGE · Tourenfilter, Gerätevergleich, Vorschau ohne Kauf, Übernahme, 9 Stück am Haus");
        foreach(bool wheel in new[]{false,true}){
            var field=ValleyStore.Decode(before);
            if(wheel){
                field.Cancel();
                Must(field.BuyBarrow().Ok,"Karre kaufen");
                foreach(var c in beds)Must(field.Order("harvest",c).Ok,"Rundgang");
            }
            LoadWorld(field);yield return 0;
            void Seek(bool returnTrip){
                for(int i=0;i<5000;i++){
                    if(returnTrip?V.Player.Next!=null&&V.Player.Jobs[0].Tool=="deliver":
                       V.InHand==2&&V.Player.Action=="harvest"&&V.Player.Work>=.72)break;
                    V.Advance(.05);
                }
                for(int i=0;i<10;i++)World.Display(V,.05f,false);
            }
            Seek(false);
            var worker=World.Actor(V.Player);
            World.CloseUp(V.Player);yield return 0;yield return 0;
            Must(worker.HandlingCrop&&worker.DrawnUnits==2&&worker.DrawnGood(0)=="carrot"&&worker.DrawnGood(1)=="radish","Ware am Beet");
            Shot(wheel?"ernte-karre":"ernte-hand");
            Seek(true);
            var halfway=ValleyStore.Encode(V);
            LoadWorld(ValleyStore.Decode(halfway));yield return 0;
            World.CloseUp(V.Player);yield return 0;yield return 0;
            worker=World.Actor(V.Player);
            Must(V.InHand==(wheel?9:5)&&worker.DrawnUnits==V.InHand&&worker.DrawnGood(0)=="carrot"&&worker.DrawnGood(1)=="radish","Ladung nach Neustart");
            Shot(wheel?"ernte-ladung":"ernte-korb");
            Drain();yield return 0;
            Must(worker.DrawnUnits==0&&V.Stock==9,"Korb am Ziel geleert");
        }
        GD.Print("OK ERNTEKORB · Mischware am Beet, Karre, Handgriff, Rückweg nach Laden, Entladen am Haus");
        var test=ValleyStore.Decode(before);
        for(int i=test.Capacity-4;i>0;i--){
            (test.F.Free(true)>0?test.F.Bag:test.F.House)["apple"][1]++;
            test.S.Lots.Add(new(test.F.Next++,"apple",1,1,test.F.Day,test.F.Day+Valley.ShelfLife("apple")-1));
        }
        LoadWorld(test);
        yield return 0;
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;
        Hit("Nächster Stopp");yield return 0;yield return 0;Shot("ernte-lager");
        Hit("Nur passende Ernten");yield return 0;
        Must(V.Player.Jobs.Count==8,"noch im Entwurf");
        Hit("Übernehmen");yield return 0;
        Must(V.Player.Jobs.Count==4,"nur vier Beete");
        Drain();yield return 0;
        Must(V.Stock==V.Capacity&&V.F.Tiles.Count(t=>t.Ready)==4,"Ernte erhalten");
        GD.Print("OK LAGERAUSWAHL · Platzwarnung, vier Beete bestätigt, vier reif geblieben");
    }
}
