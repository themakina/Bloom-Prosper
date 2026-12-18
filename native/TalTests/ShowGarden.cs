using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Rebuild the extended garden from the published 0.2.0.28 fixture via ordinary
// orders. Explicit paths only, never read a profile or replace a user's slot.
internal static class ShowGarden  // ↳ Definiert die Klasse ShowGarden
{  // ↳ Beginn von ShowGarden
    public static void Extend(string source,string target)  // ↳ Definiert die Aktion Extend
    {  // ↳ Beginn von Extend
        var v=ValleyStore.Decode(File.ReadAllBytes(source));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes…
        if(v.S.Seed!=263||v.F.Day!=38||v.F.Tiles.Count!=7)throw new InvalidDataException("Schaugarten 0.2.0.28 erwartet");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls v.S.Seed!=263||v.F.Day!=38||v.F.Tiles…
        void Act(Result r){  // ↳ Definiert die lokale Funktion Act
            if(!r.Ok)throw new InvalidOperationException($"Tag {v.F.Day} · {r.Message}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !r.Ok
            for(int n=0;v.Busy&&n<6000;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange v.Busy&&n<6000
            if(v.Busy)throw new TimeoutException("Laufender Auftrag");  // ↳ Lehnt die Eingabe mit TimeoutException ab, falls v.Busy
        }  // ↳ Ende von Act
        void Tend(){  // ↳ Definiert die lokale Funktion Tend
            foreach(var tree in v.S.Trees)  // ↳ Verarbeitet jedes tree aus v.S.Trees
                if(tree.Moisture<4&&v.F.Weather!="rain")Act(v.Order("roots",v.By(tree.Id)!.At));  // ↳ Ruft Act auf, falls tree.Moisture<4&&v.F.Weather!="rain"
        }  // ↳ Ende von Tend
        void Sow(string key,Tile t){  // ↳ Definiert die lokale Funktion Sow
            var at=v.By(t.Id)!.At;  // ↳ Initialisiert at mit v.By(t.Id)!.At
            if(t.Weed)Act(v.Order("weed",at));  // ↳ Ruft Act mit v.Order("weed",at) auf, falls t.Weed
            if(t.Crop==""){  // ↳ Führt den Zweig aus, wenn t.Crop==""
                if(v.F.Seeds[key]==0)Act(v.Buy(key));  // ↳ Ruft Act mit v.Buy(key) auf, falls v.F.Seeds[key]==0
                Act(v.Order("sow",at,key));  // ↳ Ruft Act mit v.Order("sow",at,key) auf
            }  // ↳ Ende von Bedingung t.Crop==""
            if(!v.Game.Wet(t))Act(v.Order("water",at));  // ↳ Ruft Act mit v.Order("water",at) auf, falls !v.Game.Wet(t)
        }  // ↳ Ende von Sow
        Act(v.Build("apple",new(10,0)));  // ↳ Ruft Act auf
        Act(v.Build("terrace",new(-9,-5)));  // ↳ Ruft Act auf
        Act(v.BuildLine("path",Enumerable.Range(-5,5).Select(z=>new Cell(-5,z)),pavers:true));  // ↳ Ruft Act auf
        Act(v.BuildLine("path",Enumerable.Range(-9,4).Select(x=>new Cell(x,-2))));  // ↳ Ruft Act auf
        for(int i=0;i<80;i++){  // ↳ Wiederholt den Schritt, solange i<80
            foreach(var t in v.F.Tiles.Where(b=>b.Ready))Act(v.Order("harvest",v.By(t.Id)!.At));  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(b=>b.Ready)
            foreach(var group in v.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){  // ↳ Verarbeitet jedes group aus v.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()
                var offer=v.Offer(v.Market.Id,group.Key.K,group.Key.Q,6);  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,group.Key.K,group.Key…
                if(offer!=null)Act(v.Ship(offer));  // ↳ Ruft Act mit v.Ship(offer) auf, falls offer!=null
            }  // ↳ Ende von Schleife über v.S.Lots.GroupBy(l=>(l.K,l.Q…
            if(v.F.Money>357&&v.Stock==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.F.Money>357&&v.Stock==0
            foreach(var t in v.F.Tiles.Where(t=>v.By(t.Id)!.Kind=="bed"))Sow("radish",t);  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>v.By(t.Id)!.Kind=="bed"…
            Tend();  // ↳ Ruft Tend auf
            Act(v.Finish());  // ↳ Ruft Act mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        // Keep the apple trees out of winter dormancy and let them develop a crown.
        for(int i=0;i<70&&(v.F.Season!=1||v.S.Trees.Any(t=>t.Stage<3));i++){  // ↳ Wiederholt den Schritt, solange i<70&&(v.F.Season!=1||v.S.Trees.Any(t=>t…
            // The late-spring sowings show fruit in the open while the younger
            // glasshouse tomato still needs care in the morning.
            if(v.F.Day>=69)Sow("pumpkin",v.F.Tiles[4]);  // ↳ Ruft Sow auf, falls v.F.Day>=69
            if(v.F.Day>=70)Sow("tomato",v.F.Tiles[5]);  // ↳ Ruft Sow auf, falls v.F.Day>=70
            Tend();  // ↳ Ruft Tend auf
            Act(v.Finish());  // ↳ Ruft Act mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Act(v.Build("pump",new(-3,-4)));  // ↳ Ruft Act auf
        Act(v.Build("coop",new(-3,6)));  // ↳ Ruft Act auf
        Act(v.BuildLine("fence",Enumerable.Range(-10,5).Select(z=>new Cell(-10,z))));  // ↳ Ruft Act auf
        Act(v.BuildLine("fence",Enumerable.Range(4,6).Select(x=>new Cell(x,11))));  // ↳ Ruft Act auf
        string[] species=["radish","lettuce","berry","radish","pumpkin","tomato","tomato"];  // ↳ Initialisiert species mit ["radish","lettuce","berry","radish"…
        for(int d=0;d<3;d++){  // ↳ Wiederholt den Schritt, solange d<3
            if(d==2&&v.F.Weather!="rain")throw new InvalidDataException("Regen am Vortag fehlt.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d==2&&v.F.Weather!="rain"
            if(d==1)Tend();  // ↳ Ruft Tend auf, falls d==1
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var t in v.F.Tiles){  // ↳ Verarbeitet jedes t aus v.F.Tiles
                string key=species[i++];  // ↳ Initialisiert key mit species[i++]
                if(d==0&&key=="lettuce"||d<2&&key=="berry"||d==1&&key=="pumpkin")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d==0&&key=="lettuce"||d<2&&key=…
                if(d==2&&v.By(t.Id)!.Kind=="glass")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d==2&&v.By(t.Id)!.Kind=="glass"
                if(!t.Ready)Sow(key,t);  // ↳ Ruft Sow auf, falls !t.Ready
            }  // ↳ Ende von Schleife über v.F.Tiles
            if(d==1)Sow("pumpkin",v.F.Tiles[4]);else Tend();  // ↳ Ruft Sow auf, falls d==1
            if(d==2){  // ↳ Führt den Zweig aus, wenn d==2
                // Finance a choice of new seating groups from yesterday's fruit.
                var tree=v.S.Trees.First(x=>x.Fruit>0);  // ↳ Initialisiert tree mit v.S.Trees.First(x=>x.Fruit>0)
                Act(v.Order("pick",v.By(tree.Id)!.At));  // ↳ Ruft Act auf
                var apples=v.S.Lots.First(l=>l.K=="apple");  // ↳ Initialisiert apples mit v.S.Lots.First(l=>l.K=="apple")
                Act(v.Ship(v.Offer(v.Market.Id,apples.K,apples.Q,apples.N)!));  // ↳ Ruft Act auf
            }  // ↳ Ende von Bedingung d==2
            Act(v.Finish());  // ↳ Ruft Act mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        // Leave the covered crop for the player. The exposed beds get a measured top-up.
        foreach(var t in v.F.Tiles.Where(t=>!t.Ready&&v.By(t.Id)!.Kind=="bed"&&v.S.Water.Need(t)>0)){  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>!t.Ready&&v.By(t.Id)!…
            var at=v.By(t.Id)!.At;  // ↳ Initialisiert at mit v.By(t.Id)!.At
            Act(v.Irrigate(at,at,0));  // ↳ Ruft Act mit v.Irrigate(at,at,0) auf
        }  // ↳ Ende von Schleife über v.F.Tiles.Where(t=>!t…
        int pen=v.S.Flocks.Single().Id;  // ↳ Initialisiert pen mit v.S.Flocks.Single().Id
        Act(v.Poultry(pen,"hen"));  // ↳ Ruft Act mit v.Poultry(pen,"hen") auf
        Act(v.Game.Buy("wheat"));  // ↳ Ruft Act mit v.Game.Buy("wheat") auf
        Act(v.Poultry(pen,"feed"));  // ↳ Ruft Act mit v.Poultry(pen,"feed") auf
        Act(v.Poultry(pen,"water"));  // ↳ Ruft Act mit v.Poultry(pen,"water") auf
        var tomato=v.F.Tiles.Single(t=>v.By(t.Id)!.Kind=="glass");  // ↳ Initialisiert tomato mit den eindeutigen Treffer aus v.F.Tiles
        if(v.F.Money<62||v.S.Water.Can!=4||v.F.Weather!="sun"||v.F.Minutes is <360 or >=600||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls v.F.Money<62||v.S.Water.Can!=4||v.F…
           !new[]{"tomato","pumpkin","lettuce"}.All(k=>v.F.Tiles.Any(t=>t.Crop==k&&t.Ready&&v.By(t.Id)!.Kind=="bed"))||  // ↳ Ergänzt die Bedingung v.F.Money<62||v.S.Water.Can!=4||v.F…
           v.F.Season!=1||v.S.Water.OpenGround!=75||tomato.Crop!="tomato"||  // ↳ Verknüpft die Teilausdrücke mit !=
           v.S.Water.Required(tomato,null,0)!=3.5m||v.F.Tiles.Count(t=>v.S.Water.Need(t)>0)!=1)  // ↳ Verknüpft die Teilausdrücke mit !=
            throw new InvalidDataException("Der Sommermorgen braucht feuchte Wiesen und eine trockene Tomate unter Glas.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        var copy=ValleyStore.Decode(data);  // ↳ Initialisiert copy mit ValleyStore.Decode(data)
        using var file=new FileStream(target,FileMode.CreateNew);  // ↳ Initialisiert file mit ein neues Objekt vom Typ FileStream
        file.Write(data);  // ↳ Gibt data aus
        Console.WriteLine($"OK SOMMERHOF · Tag {copy.F.Day} · {copy.F.Weather} · {copy.F.Minutes} · {copy.F.Money} €");  // ↳ Gibt $"OK SOMMERHOF · Tag {copy.F… aus
    }  // ↳ Ende von Extend
}  // ↳ Ende von ShowGarden
