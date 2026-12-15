using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed class Zone
{
    public int Id;
    public string Crop="radish";
    public List<int> Beds=[];
}
public sealed partial class Valley
{
    public Result Group(IEnumerable<int> chosen,int change=0,string crop="radish"){
        var ids=chosen.Distinct().Order().ToList();
        if(ids.Count==0)return No("Ziehe über mindestens ein Beet.");
        if(!Valley.Content.Crop(crop)||ids.Any(id=>By(id) is not {Grows:true,Owner:0}))
            return No("Nur eigene Beete und Gewächshäuser sind möglich.");
        if(S.Zones.Any(x=>x.Id!=change&&x.Beds.SequenceEqual(ids)))return No("Diese Gruppe besteht bereits.");
        if(change==0){
            var zone=new Zone{Id=F.Next++,Crop=crop,Beds=ids};
            S.Zones.Add(zone);
        }else{
            var zone=S.Zones.Find(z=>z.Id==change);if(zone==null)return No("Diese Gruppe wurde aufgelöst.");
            zone.Beds=ids;zone.Crop=crop;
        }
        return Yes($"{ids.Count} Beete als Gruppe gespeichert.");
    }
    public Result GroupOrder(int zoneId,string tool)=>GroupOrder(zoneId,tool,0);
    public Result GroupOrder(int zoneId,string tool,int density){
        var zone=S.Zones.Find(z=>z.Id==zoneId);
        if(zone==null||tool is not ("sow" or "water" or "feed" or "weed" or "harvest"))return No("Bitte Gruppe und Tätigkeit wählen.");
        // Snake through rows to avoid repeated crossings. Actual paths still use the weighted road map.
        var rows=zone.Beds.Select(id=>By(id)!).GroupBy(b=>b.At.Z).OrderBy(g=>g.Key).ToList();
        int count=0;string prompt="";
        for(int i=0;i<rows.Count;i++)foreach(var b in rows[i].OrderBy(b=>i%2==0?b.At.X:-b.At.X)){
            var r=Order(tool,b.At,zone.Crop,density);
            if(r.Ok)count++;else prompt=r.Message;
        }
        if(count==0)return No(prompt);
        return Yes($"{Label(tool)}   ·   {count} von {zone.Beds.Count} Beeten"+(count==zone.Beds.Count?"":"   ·   "+prompt));
    }
}
