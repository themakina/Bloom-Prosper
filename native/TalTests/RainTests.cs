using Tal;
using Bloom;

public static class RainTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Regen · "+detail);
    }
    static void Act(Valley v,string tool,Cell place,string seed=""){
        var result=v.Order(tool,place,seed);
        Check(result.Ok,result.Message);
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);
        Check(!v.Busy,tool);
    }
    static void Morning(Valley v,string weather){
        v.F.Forecast=weather;
        var end=v.Finish();
        Check(end.Ok&&v.F.Weather==weather,"Wetterwechsel "+end.Message);
    }
    static Tile Bed(Valley v,Cell p)=>v.F.Find(v.At(p)!.Id)!;
    public static void Run(){
        Cell planted=new(0,0),empty=new(3,0),fresh=new(-3,0);
        var v=Valley.Create(263);
        Act(v,"hoe",planted);Act(v,"hoe",empty);Act(v,"sow",planted,"radish");
        v.F.Forecast="rain";
        Check(!v.Game.Wet(Bed(v,planted))&&v.S.Water.OpenGround==0,"Vorhersage gießt nicht");
        Morning(v,"rain");
        Check(Bed(v,planted).Soil.Moisture==100&&Bed(v,empty).Soil.Moisture==100&&
            v.Game.Wet(Bed(v,planted))&&v.S.Water.OpenGround==100,"Regen bis in die Bodenreserve");
        Check(!v.Order("water",planted).Ok&&!v.Busy&&v.S.Water is {Well:72,Can:0,Reserve:0,Daily:0,Total:0},"keine Handarbeit und kein Tank ohne Gerät");
        Act(v,"hoe",fresh);
        Check(Bed(v,fresh).Soil.Moisture==100,"Neues Beet bei Regen");
        var wet=ValleyStore.Encode(v);
        v=ValleyStore.Decode(wet);
        Check(wet.SequenceEqual(ValleyStore.Encode(v)),"wiederholbares Laden im Regen");
        Morning(v,"sun");
        int left=100-Data.Book.Goods["radish"].Water;
        Check(Bed(v,planted).Age==1&&Bed(v,planted).Soil.Moisture==left&&
            Bed(v,empty).Soil.Moisture==75&&v.S.Water.OpenGround==75,"Verbrauch statt Wetterbonus");
        Cell after=new(0,4);Act(v,"hoe",after);
        Check(Bed(v,after).Soil.Moisture==75,"Restfeuchte auf neuem Beet");
        Morning(v,"cloud");
        Check(Bed(v,planted).Ready&&v.S.Water.Total==0&&v.S.Water.OpenGround==50,"Wachstum allein aus der Reserve");
        Morning(v,"mist");Morning(v,"sun");
        Check(Bed(v,fresh).Soil.Moisture==0&&v.S.Water.OpenGround==0,"Verdunstung endet bei null");
        v.S.Water.OpenGround=101;
        bool rejected=false;
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"ungültige Bodenreserve");

        var g=Valley.Create(263);g.F.Money=500;
        Cell inside=new(0,0),outside=new(-4,-2);
        Check(g.Build("glass",inside).Ok&&g.Build("pump",new(-3,1)).Ok,"Versuchsaufbau");
        Act(g,"hoe",outside);Morning(g,"rain");
        Act(g,"sow",inside,"radish");Act(g,"sow",outside,"radish");
        var plan=g.CurrentStation()!;
        Check(!g.Game.Wet(Bed(g,inside))&&g.Game.Wet(Bed(g,outside))&&
            g.S.Water.Reserve==24&&g.S.Water.Total==0,"Dach und Tonne");
        var quote=g.Estimate(plan);
        Check(quote is {Ok:true,Litres:5}&&g.S.Water.Reserve==24,"nur geschütztes Beet braucht Wasser");
        var bytes=ValleyStore.Encode(g);
        g=ValleyStore.Decode(bytes);
        Check(g.S.Water.Reserve==24&&g.Estimate(plan)==quote&&bytes.SequenceEqual(ValleyStore.Encode(g)),"kein doppelter Zulauf nach Laden");
        var manual=ValleyStore.Decode(bytes);
        Check(manual.ProgramStation(plan with{Auto=false}).Ok,"Steuerung");
        Act(manual,"water",inside);
        Check(manual.S.Water.Total==10&&manual.S.Water.Reserve==24,"gezielte Handarbeit unter Glas");
        Morning(g,"rain");
        Check(g.S.Water is {Reserve:43,Total:5,Pumped:5}&&Bed(g,inside).Ready&&
            Bed(g,outside).Age==1&&Bed(g,outside).Soil.Moisture==100,"Zulauf getrennt von tatsächlichem Durchfluss");
        Morning(g,"rain");Morning(g,"rain");
        Check(g.S.Water is {Reserve:60,Total:5,Pumped:5}&&g.Estimate(g.CurrentStation()!).Litres==0,"Tankgrenze und kein Doppelgießen");
        Console.WriteLine("OK Regen · Freiland 100 %, Folgetag 75 %, Verbrauch 45 Punkte, unbedeckte Neuanlage, trockenes Dach, 5 l unter Glas, Tankgrenze, Laden und Verdunstung");
    }
}
