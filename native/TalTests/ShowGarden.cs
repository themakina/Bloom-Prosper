using Tal;
using Bloom;

// Rebuild the extended garden from the published 0.2.0.28 fixture via ordinary
// orders. Explicit paths only, never read a profile or replace a user's slot.
internal static class ShowGarden
{
    public static void Extend(string source,string target)
    {
        var v=ValleyStore.Decode(File.ReadAllBytes(source));
        if(v.S.Seed!=263||v.F.Day!=38||v.F.Tiles.Count!=7)throw new InvalidDataException("Schaugarten 0.2.0.28 erwartet");
        void Act(Result r){
            if(!r.Ok)throw new InvalidOperationException($"Tag {v.F.Day} · {r.Message}");
            for(int n=0;v.Busy&&n<6000;n++)v.Advance(.1);
            if(v.Busy)throw new TimeoutException("Laufender Auftrag");
        }
        void Tend(){
            foreach(var tree in v.S.Trees)
                if(tree.Moisture<4&&v.F.Weather!="rain")Act(v.Order("roots",v.By(tree.Id)!.At));
        }
        void Sow(string key,Tile t){
            var at=v.By(t.Id)!.At;
            if(t.Weed)Act(v.Order("weed",at));
            if(t.Crop==""){
                if(v.F.Seeds[key]==0)Act(v.Buy(key));
                Act(v.Order("sow",at,key));
            }
            if(!v.Game.Wet(t))Act(v.Order("water",at));
        }
        Act(v.Build("apple",new(10,0)));
        Act(v.Build("terrace",new(-9,-5)));
        Act(v.BuildLine("path",Enumerable.Range(-5,5).Select(z=>new Cell(-5,z)),pavers:true));
        Act(v.BuildLine("path",Enumerable.Range(-9,4).Select(x=>new Cell(x,-2))));
        for(int i=0;i<80;i++){
            foreach(var t in v.F.Tiles.Where(b=>b.Ready))Act(v.Order("harvest",v.By(t.Id)!.At));
            foreach(var group in v.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){
                var offer=v.Offer(v.Market.Id,group.Key.K,group.Key.Q,6);
                if(offer!=null)Act(v.Ship(offer));
            }
            if(v.F.Money>357&&v.Stock==0)break;
            foreach(var t in v.F.Tiles.Where(t=>v.By(t.Id)!.Kind=="bed"))Sow("radish",t);
            Tend();
            Act(v.Finish());
        }
        // Keep the apple trees out of winter dormancy and let them develop a crown.
        for(int i=0;i<70&&(v.F.Season!=1||v.S.Trees.Any(t=>t.Stage<3));i++){
            // The late-spring sowings show fruit in the open while the younger
            // glasshouse tomato still needs care in the morning.
            if(v.F.Day>=69)Sow("pumpkin",v.F.Tiles[4]);
            if(v.F.Day>=70)Sow("tomato",v.F.Tiles[5]);
            Tend();
            Act(v.Finish());
        }
        Act(v.Build("pump",new(-3,-4)));
        Act(v.Build("coop",new(-3,6)));
        Act(v.BuildLine("fence",Enumerable.Range(-10,5).Select(z=>new Cell(-10,z))));
        Act(v.BuildLine("fence",Enumerable.Range(4,6).Select(x=>new Cell(x,11))));
        string[] species=["radish","lettuce","berry","radish","pumpkin","tomato","tomato"];
        for(int d=0;d<3;d++){
            if(d==2&&v.F.Weather!="rain")throw new InvalidDataException("Regen am Vortag fehlt.");
            if(d==1)Tend();
            int i=0;
            foreach(var t in v.F.Tiles){
                string key=species[i++];
                if(d==0&&key=="lettuce"||d<2&&key=="berry"||d==1&&key=="pumpkin")continue;
                if(d==2&&v.By(t.Id)!.Kind=="glass")continue;
                if(!t.Ready)Sow(key,t);
            }
            if(d==1)Sow("pumpkin",v.F.Tiles[4]);else Tend();
            if(d==2){
                // Finance a choice of new seating groups from yesterday's fruit.
                var tree=v.S.Trees.First(x=>x.Fruit>0);
                Act(v.Order("pick",v.By(tree.Id)!.At));
                var apples=v.S.Lots.First(l=>l.K=="apple");
                Act(v.Ship(v.Offer(v.Market.Id,apples.K,apples.Q,apples.N)!));
            }
            Act(v.Finish());
        }
        // Leave the covered crop for the player. The exposed beds get a measured top-up.
        foreach(var t in v.F.Tiles.Where(t=>!t.Ready&&v.By(t.Id)!.Kind=="bed"&&v.S.Water.Need(t)>0)){
            var at=v.By(t.Id)!.At;
            Act(v.Irrigate(at,at,0));
        }
        int pen=v.S.Flocks.Single().Id;
        Act(v.Poultry(pen,"hen"));
        Act(v.Game.Buy("wheat"));
        Act(v.Poultry(pen,"feed"));
        Act(v.Poultry(pen,"water"));
        var tomato=v.F.Tiles.Single(t=>v.By(t.Id)!.Kind=="glass");
        if(v.F.Money<62||v.S.Water.Can!=4||v.F.Weather!="sun"||v.F.Minutes is <360 or >=600||
           !new[]{"tomato","pumpkin","lettuce"}.All(k=>v.F.Tiles.Any(t=>t.Crop==k&&t.Ready&&v.By(t.Id)!.Kind=="bed"))||
           v.F.Season!=1||v.S.Water.OpenGround!=75||tomato.Crop!="tomato"||
           v.S.Water.Required(tomato,null,0)!=3.5m||v.F.Tiles.Count(t=>v.S.Water.Need(t)>0)!=1)
            throw new InvalidDataException("Der Sommermorgen braucht feuchte Wiesen und eine trockene Tomate unter Glas.");
        var data=ValleyStore.Encode(v);
        var copy=ValleyStore.Decode(data);
        using var file=new FileStream(target,FileMode.CreateNew);
        file.Write(data);
        Console.WriteLine($"OK SOMMERHOF · Tag {copy.F.Day} · {copy.F.Weather} · {copy.F.Minutes} · {copy.F.Money} €");
    }
}
