using Tal;
using Bloom;

internal static class ZoneTests
{
    static void Check(bool success,string detail){if(!success)throw new Exception("Zonen · "+detail);}
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static void Wait(Valley v){
        v.Advance(300);
        Check(!v.Busy,"Arbeit hängt");
    }
    public static void Run(){
        var v=Valley.Create(263);
        Do(v.Area("hoe",new(0,0),new(4,2)));Wait(v);
        var beds=v.F.Tiles;Check(beds.Count==6,"Fläche");
        int[] subset=[beds[0].Id,beds[2].Id,beds[4].Id];
        Do(v.Group(subset));Do(v.Group(beds.Select(t=>t.Id)));
        Check(!v.Group(subset.Reverse()).Ok&&!v.Group([777000]).Ok,"doppelt oder ungültig");
        int id=v.S.Zones[0].Id;
        Do(v.GroupOrder(id,"sow"));Check(!v.GroupOrder(id,"sow").Ok,"Doppelauftrag");
        v.Advance(.4);
        v=ValleyStore.Decode(ValleyStore.Encode(v));Wait(v);
        Check(v.F.Tiles.Count(t=>t.Crop=="radish")==3&&v.F.Seeds["radish"]==1,"Samen und Auswahl");
        Do(v.GroupOrder(id,"water"));Wait(v);
        Check(v.S.Water.Total==30&&v.S.Water.Can==2&&v.S.Water.Well==40,"Wasserbilanz");
        Do(v.Finish());Do(v.Finish());Do(v.GroupOrder(id,"harvest"));Wait(v);
        Check(v.Stock==3&&v.S.Lots.Count==3,"Ernte");
        foreach(int n in subset)Do(v.Dismantle(n));
        Check(v.S.Zones.Count==1&&v.S.Zones[0].Beds.Count==3,"Verknüpfungen bereinigen");
        id=v.S.Zones[0].Id;
        Do(v.GroupOrder(id,"sow"));
        Check(v.Player.Jobs.Count==1,"Saatmangel verhindert Überreservierung");
        Wait(v);
        Check(ValleyStore.Decode(ValleyStore.Encode(v)).F.Seeds["radish"]==0,"erneut laden");
        Console.WriteLine("OK Beetgruppen · Auswahl über Eck, Reservierung, Wasserwege, Ernte, Entfernen und Laden");
    }
}
