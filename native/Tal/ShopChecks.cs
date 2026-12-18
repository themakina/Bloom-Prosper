using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> SettleAndCarry(string back=""){  // ↳ Definiert SettleAndCarry mit Rückgabetyp IEnumerable<int>
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
        Must(V.PendingPurchase is {OnBoard:0,Delivered:0},"Ware muss am Markt warten");  // ↳ Prüft „Ware muss am Markt warten“
        Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        Must(V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Ware ins Haus");  // ↳ Prüft „Ware ins Haus“
        World.Follow=false;  // ↳ Setzt World.Follow auf false
        if(back!=""){Open(back);yield return 0;}  // ↳ Führt den Zweig aus, wenn back!=""
    }  // ↳ Ende von SettleAndCarry
    IEnumerable<int> ShopChecks(){  // ↳ Definiert ShopChecks mit Rückgabetyp IEnumerable<int>
        phase="Fachmarkt";  // ↳ Setzt phase auf "Fachmarkt"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
        var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("retail.search")
        search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");yield return 0;  // ↳ Setzt search.Text auf "Erbse"
        Hit("Artikel pea");yield return 0;Hit("Artikel merken");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
        Hit("Liste speichern");yield return 0;  // ↳ Löst „Liste speichern“ im Test aus
        Must(V.InStore("pea")==0&&V.F.Money==32&&V.S.Retail!.Stars.Contains("pea"),"Nur Liste");  // ↳ Prüft „Nur Liste“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Position pea");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Position pea“ im Test aus
        decimal balance=V.F.Money;  // ↳ Initialisiert balance mit V.F.Money
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.FreeSeed("pea")==0&&World.ParcelAt(V.Market.Id)&&!Ui.HasAction("Fachmarkt bezahlen"),"Übergabeort");  // ↳ Prüft „Übergabeort“
        Hit("Abholung starten");yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        for(int i=0;i<2000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.PendingPurchase is {OnBoard:0}
        V.Advance(.75);World.Display(V,0,true);  // ↳ Rückt die Simulation um .75 vor
        Must(V.PendingPurchase is {OnBoard:1}&&!World.ParcelAt(V.Market.Id)&&V.FreeSeed("pea")==0,"Einkauf in Bewegung");  // ↳ Prüft „Einkauf in Bewegung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.FreeSeed("pea")==1&&V.F.Money==balance&&V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Entladen nach Laden");  // ↳ Prüft „Entladen nach Laden“
        GD.Print("OK FACHMARKT 3D · Dorfplatz → Suche → Merken → gespeicherte Liste → Kasse → Paket am Schalter → Heimweg → Neuladen → Hauslager");  // ↳ Gibt "OK FACHMARKT 3D · Dorfplatz →… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Bauen");yield return 0;Hit("Hofleuchte");yield return 0;Hit("Bausatz planen");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry()
        Must(V.F.Money==20.80m&&V.InStore("lamp")==1,"Bausatzpreis");  // ↳ Prüft „Bausatzpreis“
        Must(V.Build("lamp",new(0,0)).Ok&&V.F.Money==20.80m,"Leuchtenmontage");  // ↳ Prüft „Leuchtenmontage“
        var lamp=V.At(new(0,0))!;  // ↳ Initialisiert lamp mit V.At(new(0,0))!
        V.F.Minutes=1320;World.Display(V,0,true);  // ↳ Setzt V.F.Minutes auf 1320
        Must(World.Bulb(lamp.Id),"Hoflicht fehlt");  // ↳ Prüft „Hoflicht fehlt“
        Inspect(lamp.Id,false);yield return 0;Hit("Leuchtenschalter");  // ↳ Ruft Inspect auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();World.Display(V,0,true);  // ↳ Ruft LoadWorld auf
        Must(!World.Bulb(lamp.Id)&&V.S.Lights,"Einzelschalter");  // ↳ Prüft „Einzelschalter“
        V.F.Money=200;Must(V.Build("pump",new(0,3)).Ok,"Station");  // ↳ Setzt V.F.Money auf 200
        int pump=V.Pump!.Id;  // ↳ Initialisiert pump mit V.Pump!.Id
        Inspect(pump,true);yield return 0;Hit("Regenzulauf");Drain();  // ↳ Ruft Inspect auf
        V.F.Forecast="rain";Must(V.Finish().Ok,"Tageswechsel");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(!V.Connected(pump)&&V.S.Water.Reserve==0&&World.TapAngle(pump)>1.5f,"Sperrventil und Hebelstellung");  // ↳ Prüft „Sperrventil und Hebelstellung“
        Must(V.SetFixture(pump,true).Ok,"Zulauf öffnen");Drain();  // ↳ Prüft „Zulauf öffnen“
        V.F.Forecast="rain";Must(V.Finish().Ok,"Regen");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.S.Water.Reserve==24&&World.TapAngle(pump)==0,"Fangmenge und Stellung");  // ↳ Prüft „Fangmenge und Stellung“
        GD.Print("OK OBJEKTE · Lampenbausatz 11,20 € · nach Laden einzeln ausgeschaltet · Ventil geschlossen 0 l, offen 24 l bei Regen");  // ↳ Gibt "OK OBJEKTE · Lampenbausatz 11… aus
    }  // ↳ Ende von ShopChecks
}  // ↳ Ende von Main
