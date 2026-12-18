using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

internal static class ZoneTests  // ↳ Definiert die Klasse ZoneTests
{  // ↳ Beginn von ZoneTests
    static void Check(bool success,string detail){if(!success)throw new Exception("Zonen · "+detail);}  // ↳ Definiert die Aktion Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Wait(Valley v){  // ↳ Definiert die Aktion Wait
        v.Advance(300);  // ↳ Rückt die Simulation um 300 vor
        Check(!v.Busy,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Wait
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Do(v.Area("hoe",new(0,0),new(4,2)));Wait(v);  // ↳ Ruft Do auf
        var beds=v.F.Tiles;Check(beds.Count==6,"Fläche");  // ↳ Initialisiert beds mit v.F.Tiles
        int[] subset=[beds[0].Id,beds[2].Id,beds[4].Id];  // ↳ Initialisiert subset mit [beds[0].Id,beds[2].Id,beds[4].Id]
        Do(v.Group(subset));Do(v.Group(beds.Select(t=>t.Id)));  // ↳ Ruft Do mit v.Group(subset) auf
        Check(!v.Group(subset.Reverse()).Ok&&!v.Group([777000]).Ok,"doppelt oder ungültig");  // ↳ Prüft „doppelt oder ungültig“
        int id=v.S.Zones[0].Id;  // ↳ Initialisiert id mit v.S.Zones[0].Id
        Do(v.GroupOrder(id,"sow"));Check(!v.GroupOrder(id,"sow").Ok,"Doppelauftrag");  // ↳ Ruft Do mit v.GroupOrder(id,"sow") auf
        v.Advance(.4);  // ↳ Rückt die Simulation um .4 vor
        v=ValleyStore.Decode(ValleyStore.Encode(v));Wait(v);  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.F.Tiles.Count(t=>t.Crop=="radish")==3&&v.F.Seeds["radish"]==1,"Samen und Auswahl");  // ↳ Prüft „Samen und Auswahl“
        Do(v.GroupOrder(id,"water"));Wait(v);  // ↳ Ruft Do auf
        Check(v.S.Water.Total==30&&v.S.Water.Can==2&&v.S.Water.Well==40,"Wasserbilanz");  // ↳ Prüft „Wasserbilanz“
        Do(v.Finish());Do(v.Finish());Do(v.GroupOrder(id,"harvest"));Wait(v);  // ↳ Ruft Do mit v.Finish() auf
        Check(v.Stock==3&&v.S.Lots.Count==3,"Ernte");  // ↳ Prüft „Ernte“
        foreach(int n in subset)Do(v.Dismantle(n));  // ↳ Verarbeitet jedes n aus subset
        Check(v.S.Zones.Count==1&&v.S.Zones[0].Beds.Count==3,"Verknüpfungen bereinigen");  // ↳ Prüft „Verknüpfungen bereinigen“
        id=v.S.Zones[0].Id;  // ↳ Setzt id auf v.S.Zones[0].Id
        Do(v.GroupOrder(id,"sow"));  // ↳ Ruft Do mit v.GroupOrder(id,"sow") auf
        Check(v.Player.Jobs.Count==1,"Saatmangel verhindert Überreservierung");  // ↳ Prüft „Saatmangel verhindert Überreservierung“
        Wait(v);  // ↳ Ruft Wait mit v auf
        Check(ValleyStore.Decode(ValleyStore.Encode(v)).F.Seeds["radish"]==0,"erneut laden");  // ↳ Prüft „erneut laden“
        Console.WriteLine("OK Beetgruppen · Auswahl über Eck, Reservierung, Wasserwege, Ernte, Entfernen und Laden");  // ↳ Gibt "OK Beetgruppen · Auswahl über… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ZoneTests
