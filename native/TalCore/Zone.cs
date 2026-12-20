using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed class Zone  // ↳ Definiert die Klasse Zone
{  // ↳ Beginn von Zone
    public int Id;  // ↳ Legt Id vom Typ int an
    public string Crop="radish";  // ↳ Initialisiert Crop mit "radish"
    public List<int> Beds=[];  // ↳ Initialisiert Beds mit []
}  // ↳ Ende von Zone
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Result Group(IEnumerable<int> chosen,int change=0,string crop="radish"){  // ↳ Definiert Group mit Rückgabetyp Result
        var ids=chosen.Distinct().Order().ToList();  // ↳ Initialisiert ids mit eine Liste aus chosen.Distinct().Order()
        if(ids.Count==0)return No("Ziehe über mindestens ein Beet.");  // ↳ Meldet die Ablehnung „Ziehe über mindestens ein Beet.“, falls ids.Count==0
        if(!Valley.Content.Crop(crop)||ids.Any(id=>By(id) is not {Grows:true,Owner:0}))  // ↳ Meldet die Ablehnung „Nur eigene Beete und Gewächshäuser sind möglich.“, falls !Valley.Content.Crop(crop)||ids.Any(id…
            return No("Nur eigene Beete und Gewächshäuser sind möglich.");  // ↳ Meldet die Ablehnung „Nur eigene Beete und Gewächshäuser sind möglich.“
        if(S.Zones.Any(x=>x.Id!=change&&x.Beds.SequenceEqual(ids)))return No("Diese Gruppe besteht bereits.");  // ↳ Meldet die Ablehnung „Diese Gruppe besteht bereits.“, falls S.Zones.Any(x=>x.Id!=change&&x.Beds…
        if(change==0){  // ↳ Führt den Zweig aus, wenn change==0
            var zone=new Zone{Id=F.Next++,Crop=crop,Beds=ids};  // ↳ Initialisiert zone mit ein neues Objekt vom Typ Zone
            S.Zones.Add(zone);  // ↳ Ergänzt zone in S.Zones
        }else{  // ↳ Ende von Bedingung change==0
            var zone=S.Zones.Find(z=>z.Id==change);if(zone==null)return No("Diese Gruppe wurde aufgelöst.");  // ↳ Initialisiert zone mit S.Zones.Find(z=>z.Id==change)
            zone.Beds=ids;zone.Crop=crop;  // ↳ Setzt zone.Beds auf ids
        }  // ↳ Ende von Alternativzweig
        return Yes(ids.Count==1?"1 Beet als Gruppe gespeichert.":$"{ids.Count} Beete als Gruppe gespeichert.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Group
    public Result GroupOrder(int zoneId,string tool)=>GroupOrder(zoneId,tool,0);  // ↳ GroupOrder liefert GroupOrder(zoneId,tool,0)
    public Result GroupOrder(int zoneId,string tool,int density){  // ↳ Definiert GroupOrder mit Rückgabetyp Result
        var zone=S.Zones.Find(z=>z.Id==zoneId);  // ↳ Initialisiert zone mit S.Zones.Find(z=>z.Id==zoneId)
        if(zone==null||tool is not ("sow" or "water" or "feed" or "weed" or "harvest"))return No("Bitte Gruppe und Tätigkeit wählen.");  // ↳ Meldet die Ablehnung „Bitte Gruppe und Tätigkeit wählen.“, falls zone==null||tool is not ("sow" or…
        // Snake through rows to avoid repeated crossings. Actual paths still use the weighted road map.
        var rows=zone.Beds.Select(id=>By(id)!).GroupBy(b=>b.At.Z).OrderBy(g=>g.Key).ToList();  // ↳ Initialisiert rows mit eine Liste aus zone.Beds.Select(id=>By(id)!).GroupBy(b=>b…
        int count=0;string prompt="";  // ↳ Initialisiert count mit 0
        for(int i=0;i<rows.Count;i++)foreach(var b in rows[i].OrderBy(b=>i%2==0?b.At.X:-b.At.X)){  // ↳ Wiederholt den Schritt, solange i<rows.Count
            var r=Order(tool,b.At,zone.Crop,density);  // ↳ Initialisiert r mit Order(tool,b.At,zone.Crop,density)
            if(r.Ok)count++;else prompt=r.Message;  // ↳ Erhöht count um eins, falls r.Ok
        }  // ↳ Ende von Schleife über rows[i].OrderBy(b=>i%2==0?b…
        if(count==0)return No(prompt);  // ↳ Ruft No mit prompt auf, falls count==0
        return Yes($"{Label(tool)}   ·   {count} von {zone.Beds.Count} Beeten"+(count==zone.Beds.Count?"":"   ·   "+prompt));  // ↳ Ruft Yes auf
    }  // ↳ Ende von GroupOrder
}  // ↳ Ende von Valley
