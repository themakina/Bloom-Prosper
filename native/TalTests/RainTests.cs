using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

public static class RainTests  // ↳ Definiert die Klasse RainTests
{  // ↳ Beginn von RainTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Regen · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Act(Valley v,string tool,Cell place,string seed=""){  // ↳ Definiert die Aktion Act
        var result=v.Order(tool,place,seed);  // ↳ Initialisiert result mit v.Order(tool,place,seed)
        Check(result.Ok,result.Message);  // ↳ Prüft result.Ok
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&v.Busy
        Check(!v.Busy,tool);  // ↳ Prüft !v.Busy
    }  // ↳ Ende von Act
    static void Morning(Valley v,string weather){  // ↳ Definiert die Aktion Morning
        v.F.Forecast=weather;  // ↳ Setzt v.F.Forecast auf weather
        var end=v.Finish();  // ↳ Initialisiert end mit v.Finish()
        Check(end.Ok&&v.F.Weather==weather,"Wetterwechsel "+end.Message);  // ↳ Prüft end.Ok&&v.F.Weather==weather
    }  // ↳ Ende von Morning
    static Tile Bed(Valley v,Cell p)=>v.F.Find(v.At(p)!.Id)!;  // ↳ Bed liefert v.F.Find(v.At(p)!.Id)!
    public static void Run(){  // ↳ Definiert die Aktion Run
        Cell planted=new(0,0),empty=new(3,0),fresh=new(-3,0);  // ↳ Legt planted, empty, fresh vom Typ Cell an
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Act(v,"hoe",planted);Act(v,"hoe",empty);Act(v,"sow",planted,"radish");  // ↳ Ruft Act auf
        v.F.Forecast="rain";  // ↳ Setzt v.F.Forecast auf "rain"
        Check(!v.Game.Wet(Bed(v,planted))&&v.S.Water.OpenGround==0,"Vorhersage gießt nicht");  // ↳ Prüft „Vorhersage gießt nicht“
        Morning(v,"rain");  // ↳ Ruft Morning auf
        Check(Bed(v,planted).Soil.Moisture==100&&Bed(v,empty).Soil.Moisture==100&&  // ↳ Prüft „Regen bis in die Bodenreserve“
            v.Game.Wet(Bed(v,planted))&&v.S.Water.OpenGround==100,"Regen bis in die Bodenreserve");  // ↳ Ruft v.Game.Wet mit Bed(v,planted) auf
        Check(!v.Order("water",planted).Ok&&!v.Busy&&v.S.Water is {Well:72,Can:0,Reserve:0,Daily:0,Total:0},"keine Handarbeit und kein Tank ohne Gerät");  // ↳ Prüft „keine Handarbeit und kein Tank ohne Gerät“
        Act(v,"hoe",fresh);  // ↳ Ruft Act auf
        Check(Bed(v,fresh).Soil.Moisture==100,"Neues Beet bei Regen");  // ↳ Prüft „Neues Beet bei Regen“
        var wet=ValleyStore.Encode(v);  // ↳ Initialisiert wet mit ValleyStore.Encode(v)
        v=ValleyStore.Decode(wet);  // ↳ Setzt v auf ValleyStore.Decode(wet)
        Check(wet.SequenceEqual(ValleyStore.Encode(v)),"wiederholbares Laden im Regen");  // ↳ Prüft „wiederholbares Laden im Regen“
        Morning(v,"sun");  // ↳ Ruft Morning auf
        int left=100-Data.Book.Goods["radish"].Water;  // ↳ Initialisiert left mit 100-Data.Book.Goods["radish"].Water
        Check(Bed(v,planted).Age==1&&Bed(v,planted).Soil.Moisture==left&&  // ↳ Prüft „Verbrauch statt Wetterbonus“
            Bed(v,empty).Soil.Moisture==75&&v.S.Water.OpenGround==75,"Verbrauch statt Wetterbonus");  // ↳ Verknüpft die Teilausdrücke mit ==
        Cell after=new(0,4);Act(v,"hoe",after);  // ↳ Initialisiert after mit eine neue Instanz mit (0,4)
        Check(Bed(v,after).Soil.Moisture==75,"Restfeuchte auf neuem Beet");  // ↳ Prüft „Restfeuchte auf neuem Beet“
        Morning(v,"cloud");  // ↳ Ruft Morning auf
        Check(Bed(v,planted).Ready&&v.S.Water.Total==0&&v.S.Water.OpenGround==50,"Wachstum allein aus der Reserve");  // ↳ Prüft „Wachstum allein aus der Reserve“
        Morning(v,"mist");Morning(v,"sun");  // ↳ Ruft Morning auf
        Check(Bed(v,fresh).Soil.Moisture==0&&v.S.Water.OpenGround==0,"Verdunstung endet bei null");  // ↳ Prüft „Verdunstung endet bei null“
        v.S.Water.OpenGround=101;  // ↳ Setzt v.S.Water.OpenGround auf 101
        bool rejected=false;  // ↳ Initialisiert rejected mit false
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(rejected,"ungültige Bodenreserve");  // ↳ Prüft „ungültige Bodenreserve“

        var g=Valley.Create(263);g.F.Money=500;  // ↳ Initialisiert g mit Valley.Create(263)
        Cell inside=new(0,0),outside=new(-4,-2);  // ↳ Legt inside, outside vom Typ Cell an
        Check(g.Build("glass",inside).Ok&&g.Build("pump",new(-3,1)).Ok,"Versuchsaufbau");  // ↳ Prüft „Versuchsaufbau“
        Act(g,"hoe",outside);Morning(g,"rain");  // ↳ Ruft Act auf
        Act(g,"sow",inside,"radish");Act(g,"sow",outside,"radish");  // ↳ Ruft Act auf
        var plan=g.CurrentStation()!;  // ↳ Initialisiert plan mit g.CurrentStation()!
        Check(!g.Game.Wet(Bed(g,inside))&&g.Game.Wet(Bed(g,outside))&&  // ↳ Prüft „Dach und Tonne“
            g.S.Water.Reserve==24&&g.S.Water.Total==0,"Dach und Tonne");  // ↳ Verknüpft die Teilausdrücke mit ==
        var quote=g.Estimate(plan);  // ↳ Initialisiert quote mit g.Estimate(plan)
        Check(quote is {Ok:true,Litres:5}&&g.S.Water.Reserve==24,"nur geschütztes Beet braucht Wasser");  // ↳ Prüft „nur geschütztes Beet braucht Wasser“
        var bytes=ValleyStore.Encode(g);  // ↳ Initialisiert bytes mit ValleyStore.Encode(g)
        g=ValleyStore.Decode(bytes);  // ↳ Setzt g auf ValleyStore.Decode(bytes)
        Check(g.S.Water.Reserve==24&&g.Estimate(plan)==quote&&bytes.SequenceEqual(ValleyStore.Encode(g)),"kein doppelter Zulauf nach Laden");  // ↳ Prüft „kein doppelter Zulauf nach Laden“
        var manual=ValleyStore.Decode(bytes);  // ↳ Initialisiert manual mit ValleyStore.Decode(bytes)
        Check(manual.ProgramStation(plan with{Auto=false}).Ok,"Steuerung");  // ↳ Prüft „Steuerung“
        Act(manual,"water",inside);  // ↳ Ruft Act auf
        Check(manual.S.Water.Total==10&&manual.S.Water.Reserve==24,"gezielte Handarbeit unter Glas");  // ↳ Prüft „gezielte Handarbeit unter Glas“
        Morning(g,"rain");  // ↳ Ruft Morning auf
        Check(g.S.Water is {Reserve:43,Total:5,Pumped:5}&&Bed(g,inside).Ready&&  // ↳ Prüft „Zulauf getrennt von tatsächlichem Durchfluss“
            Bed(g,outside).Age==1&&Bed(g,outside).Soil.Moisture==100,"Zulauf getrennt von tatsächlichem Durchfluss");  // ↳ Verknüpft die Teilausdrücke mit ==
        Morning(g,"rain");Morning(g,"rain");  // ↳ Ruft Morning auf
        Check(g.S.Water is {Reserve:60,Total:5,Pumped:5}&&g.Estimate(g.CurrentStation()!).Litres==0,"Tankgrenze und kein Doppelgießen");  // ↳ Prüft „Tankgrenze und kein Doppelgießen“
        Console.WriteLine("OK Regen · Freiland 100 %, Folgetag 75 %, Verbrauch 45 Punkte, unbedeckte Neuanlage, trockenes Dach, 5 l unter Glas, Tankgrenze, Laden und Verdunstung");  // ↳ Gibt "OK Regen · Freiland 100 %,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von RainTests
