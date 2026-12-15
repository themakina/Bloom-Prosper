using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> SettleAndCarry(string back=""){
        Hit("Fachmarkt bezahlen");yield return 0;
        Must(V.PendingPurchase is {OnBoard:0,Delivered:0},"Ware muss am Markt warten");
        Hit("Abholung starten");Drain();yield return 0;
        Must(V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Ware ins Haus");
        World.Follow=false;
        if(back!=""){Open(back);yield return 0;}
    }
    IEnumerable<int> ShopChecks(){
        phase="Fachmarkt";
        LoadWorld(Valley.Create(263));yield return 0;
        Inspect(V.Market.Id,true);yield return 0;
        Hit("Fachmarkt");yield return 0;
        var search=Ui.Widget<LineEdit>("retail.search");
        search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");yield return 0;
        Hit("Artikel pea");yield return 0;Hit("Artikel merken");yield return 0;Hit("Auf die Liste");yield return 0;
        Hit("Liste speichern");yield return 0;
        Must(V.InStore("pea")==0&&V.F.Money==32&&V.S.Retail!.Stars.Contains("pea"),"Nur Liste");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;
        Hit("Position pea");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;
        decimal balance=V.F.Money;
        World.Display(V,0,true);
        Must(V.FreeSeed("pea")==0&&World.ParcelAt(V.Market.Id)&&!Ui.HasAction("Fachmarkt bezahlen"),"Übergabeort");
        Hit("Abholung starten");yield return 0;
        for(int i=0;i<2000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);
        V.Advance(.75);World.Display(V,0,true);
        Must(V.PendingPurchase is {OnBoard:1}&&!World.ParcelAt(V.Market.Id)&&V.FreeSeed("pea")==0,"Einkauf in Bewegung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Drain();yield return 0;
        Must(V.FreeSeed("pea")==1&&V.F.Money==balance&&V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Entladen nach Laden");
        GD.Print("OK FACHMARKT 3D · Dorfplatz → Suche → Merken → gespeicherte Liste → Kasse → Paket am Schalter → Heimweg → Neuladen → Hauslager");
        LoadWorld(Valley.Create(263));yield return 0;
        Hit("Bauen");yield return 0;Hit("Hofleuchte");yield return 0;Hit("Bausatz planen");yield return 0;
        foreach(var frame in SettleAndCarry())yield return frame;
        Must(V.F.Money==20.80m&&V.InStore("lamp")==1,"Bausatzpreis");
        Must(V.Build("lamp",new(0,0)).Ok&&V.F.Money==20.80m,"Leuchtenmontage");
        var lamp=V.At(new(0,0))!;
        V.F.Minutes=1320;World.Display(V,0,true);
        Must(World.Bulb(lamp.Id),"Hoflicht fehlt");
        Inspect(lamp.Id,false);yield return 0;Hit("Leuchtenschalter");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();World.Display(V,0,true);
        Must(!World.Bulb(lamp.Id)&&V.S.Lights,"Einzelschalter");
        V.F.Money=200;Must(V.Build("pump",new(0,3)).Ok,"Station");
        int pump=V.Pump!.Id;
        Inspect(pump,true);yield return 0;Hit("Regenzulauf");Drain();
        V.F.Forecast="rain";Must(V.Finish().Ok,"Tageswechsel");
        World.Display(V,0,true);
        Must(!V.Connected(pump)&&V.S.Water.Reserve==0&&World.TapAngle(pump)>1.5f,"Sperrventil und Hebelstellung");
        Must(V.SetFixture(pump,true).Ok,"Zulauf öffnen");Drain();
        V.F.Forecast="rain";Must(V.Finish().Ok,"Regen");
        World.Display(V,0,true);
        Must(V.S.Water.Reserve==24&&World.TapAngle(pump)==0,"Fangmenge und Stellung");
        GD.Print("OK OBJEKTE · Lampenbausatz 11,20 € · nach Laden einzeln ausgeschaltet · Ventil geschlossen 0 l, offen 24 l bei Regen");
    }
}
