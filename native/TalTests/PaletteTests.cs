using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

public static class PaletteTests  // ↳ Definiert die Klasse PaletteTests
{  // ↳ Beginn von PaletteTests
    static void Check(bool success,string item){  // ↳ Definiert die Aktion Check
        if(!success)throw new InvalidOperationException("Werkzeuge · "+item);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !success
    }  // ↳ Ende von Check
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var plan=new EarthPlan("target",new(0,0),new(0,0)){Radius=2,Target=2};  // ↳ Initialisiert plan mit ein neues Objekt vom Typ EarthPlan
        Check(v.Survey(plan).Ok&&v.Survey(plan with{Radius=1}).Fill<v.Survey(plan).Fill,"runde Fläche");  // ↳ Prüft „runde Fläche“
        Check(!v.Survey(plan with{Target=25}).Ok&&!v.Survey(plan with{Radius=6}).Ok,"ungültige Werte");  // ↳ Prüft „ungültige Werte“
        Check(v.OrderEarth(plan).Ok,"Zielhöhe");  // ↳ Prüft „Zielhöhe“
        v=Reload(v);v.Advance(40);  // ↳ Setzt v auf Reload(v)
        Check(v.Elevation(.5,.5)==.2&&v.Elevation(3.5,3.5)==0,"Pinsel und Rand");  // ↳ Prüft „Pinsel und Rand“
        var rectangle=new Cell[]{new(0,0),new(6,4)};  // ↳ Initialisiert rectangle mit new Cell[]{new(0,0),new(6,4)}
        Check(Shapes.Beds(rectangle,PlotStyle.Rectangle).Count==12&&  // ↳ Prüft „Abstände“
            Shapes.Beds(rectangle,PlotStyle.Rectangle,true,1,1).Count==6,"Abstände");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Shapes.Beds(rectangle,PlotStyle.Rectangle,true,5).Count==0&&  // ↳ Prüft „Richtung und Bereich“
            Shapes.Beds(rectangle,PlotStyle.Rectangle,true,0,2,true).Count==8,"Richtung und Bereich");  // ↳ Verknüpft die Teilausdrücke mit ==
        for(int dir=0;dir<4;dir++){  // ↳ Wiederholt den Schritt, solange dir<4
            var w=Valley.Create(263);w.F.Money=500;  // ↳ Initialisiert w mit Valley.Create(263)
            Check(!w.Build("coop",new(0,0),extension:1).Ok&&!w.Build("shed",new(0,0),extension:3).Ok,"Modultyp");  // ↳ Prüft „Modultyp“
            Check(w.Build("shed",new(0,0),dir,extension:1).Ok,"Doppelmodul");  // ↳ Prüft „Doppelmodul“
            var shed=w.At(new(0,0))!;  // ↳ Initialisiert shed mit w.At(new(0,0))!
            Check(shed.Cells().Count()==24&&w.Map.Free(shed.Door)&&w.Capacity==164&&w.F.Money==330,"Fundament, Zugang und Preis");  // ↳ Prüft „Fundament, Zugang und Preis“
            Check(!w.Build("lamp",shed.Cells().Last()).Ok,"erweiterte Kollision");  // ↳ Prüft „erweiterte Kollision“
            w=Reload(w);  // ↳ Setzt w auf Reload(w)
            Check(w.Build("shed",new(0,0),(dir+1)%4,shed.Id).Ok&&w.Capacity==164&&w.F.Money==330,"Modul bleibt beim Drehen");  // ↳ Prüft „Modul bleibt beim Drehen“
            Check(w.Dismantle(shed.Id).Ok&&Reload(w).Capacity==84,"kein Lagergewinn durch Abbau");  // ↳ Prüft „kein Lagergewinn durch Abbau“
        }  // ↳ Ende von Zählschleife
        var lane=Valley.Create(263);  // ↳ Initialisiert lane mit Valley.Create(263)
        Check(lane.CheckLine("path",[new(0,0),new(1,0)],0,true).Ok&&lane.F.Money==32,"Belagangebot");  // ↳ Prüft „Belagangebot“
        Check(lane.BuildLine("path",[new(0,0),new(1,0)],0,true).Ok&&lane.F.Money==26&&  // ↳ Prüft „Belagkosten und Wegzeit“
            Reload(lane).Map.Speed(new(1,0))==2.85&&lane.UndoLine().Ok&&lane.F.Money==32,"Belagkosten und Wegzeit");  // ↳ Verknüpft die Teilausdrücke mit ==
        var farm=Valley.Create(263);farm.F.Money=200;  // ↳ Initialisiert farm mit Valley.Create(263)
        Check(farm.CurrentStation()==null&&!farm.ProgramStation(new(1,true,10,5,50)).Ok,"ohne Technik");  // ↳ Prüft „ohne Technik“
        Check(farm.Build("pump",new(0,0)).Ok,"Anschaffung");  // ↳ Prüft „Anschaffung“
        Check(farm.Order("hoe",new(3,0)).Ok,"Beet neben Pumpe");  // ↳ Prüft „Beet neben Pumpe“
        farm.Advance(30);Check(farm.Order("sow",new(3,0),"radish").Ok,"Aussaat");farm.Advance(20);  // ↳ Rückt die Simulation um 30 vor
        var bed=farm.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus farm.F.Tiles
        bed.Soil.Moisture=0;bed.Water=false;  // ↳ Setzt bed.Soil.Moisture auf 0
        var water=farm.S.Water;water.Reserve=50;farm.F.Weather="sun";  // ↳ Initialisiert water mit farm.S.Water
        var config=farm.CurrentStation()!;  // ↳ Initialisiert config mit farm.CurrentStation()!
        Check(!farm.ProgramStation(config with{Quota=61}).Ok&&!farm.ProgramStation(config with{Limit=0}).Ok&&  // ↳ Prüft „Programm ungültig“
            !farm.ProgramStation(config with{Radius=7}).Ok,"Programm ungültig");  // ↳ Ergänzt die Argumente von Check
        var fine=Reload(farm);  // ↳ Initialisiert fine mit Reload(farm)
        Check(fine.ProgramStation(config with{Fine=true}).Ok,"Dosiermodus");  // ↳ Prüft „Dosiermodus“
        fine=Reload(fine);  // ↳ Setzt fine auf Reload(fine)
        Check(fine.Estimate(fine.CurrentStation()!).Litres==4.5m&&fine.S.Water.Reserve==50&&fine.Finish().Ok  // ↳ Prüft „Zehntelliter“
              &&fine.S.Water.Pumped==4.5m&&fine.S.Water.Total==4.5m,"Zehntelliter");  // ↳ Ergänzt die Argumente von Check
        fine=Reload(fine);  // ↳ Setzt fine auf Reload(fine)
        var balanceBefore=fine.S.Water.Total+fine.S.Water.Reserve;  // ↳ Initialisiert balanceBefore mit fine.S.Water.Total+fine.S.Water.Reserve
        Check(fine.EmptyStation(config.Site).Ok&&!fine.EmptyStation(config.Site).Ok&&Reload(fine).S.Water.Total==balanceBefore,"Restmenge");  // ↳ Prüft „Restmenge“
        Console.WriteLine("OK Feindosierung · 4,5 l laut Vorschau und Sensor, Restmenge gespeichert, Ablass einmal verbucht");  // ↳ Gibt "OK Feindosierung · 4,5 l laut… aus
        int expected=decimal.ToInt32(farm.Estimate(config).Litres);  // ↳ Initialisiert expected mit decimal.ToInt32(farm.Estimate(config)…
        Check(expected>1&&farm.Estimate(config with{Quota=1}).Litres==0&&  // ↳ Prüft „Verbrauchsvorschau ohne Abbuchung“
            farm.Estimate(config with{Auto=false}).Litres==0&&farm.Estimate(config with{Radius=2}).Covered==0  // ↳ Verknüpft die Teilausdrücke mit ==
            &&water.Reserve==50&&water.Pumped==0,"Verbrauchsvorschau ohne Abbuchung");  // ↳ Ergänzt die Argumente von Check
        Check(farm.ProgramStation(config with{Radius=4,Quota=expected}).Ok,"anwenden");  // ↳ Prüft „anwenden“
        farm=Reload(farm);  // ↳ Setzt farm auf Reload(farm)
        Check(farm.CurrentStation()!.Quota==expected&&farm.Finish().Ok&&farm.S.Water.Pumped==expected,"Plan entspricht Verbrauch");  // ↳ Prüft „Plan entspricht Verbrauch“
        water=farm.S.Water;  // ↳ Setzt water auf farm.S.Water
        water.Total=water.Pumped=240;  // ↳ Setzt water.Total auf water.Pumped=240
        decimal balance=farm.F.Money;  // ↳ Initialisiert balance mit farm.F.Money
        Check(!farm.ServiceStation(-1).Ok&&farm.ServiceStation(config.Site).Ok&&!farm.ServiceStation(config.Site).Ok&&  // ↳ Prüft „Filterkosten einmal“
            farm.F.Money==balance-Valley.ServiceFee&&Reload(farm).S.Water.Settings().ServicedAt==240,"Filterkosten einmal");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK Werkzeuglogik · Radius, Zielhöhe, Abstände, vier Modulrichtungen, Kollision, Tankprognose, Programm und Filter");  // ↳ Gibt "OK Werkzeuglogik · Radius,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von PaletteTests
