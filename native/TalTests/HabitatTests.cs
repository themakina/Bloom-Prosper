using Bloom;
using Tal;
using System.Diagnostics;

internal static class HabitatTests
{
    static void Check(bool ok,string why){if(!ok)throw new InvalidOperationException("Vegetation · "+why);}
    static void Accept(Result task)=>Check(task.Ok,task.Message);
    static void Work(Valley v,Result task)
    {
        Accept(task);
        for(int i=0;i<1000&&v.Busy;i++)v.Advance(.2);
        Check(!v.Busy,"Auftrag hängt");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static Valley Seed(string crop="tomato")
    {
        var v=Valley.Create(263);
        Work(v,v.Order("hoe",new(0,0)));
        if(v.F.Seeds[crop]==0)Accept(v.Buy(crop));
        Work(v,v.Order("sow",new(0,0),crop));
        v.F.Options.Weeds=false;
        return v;
    }
    internal static void Run()
    {
        WindReadings();
        Individuals();
        var original=Valley.Create(263);
        Check(original.Diary.Nature==null,"Der ältere Stand muss ohne Vegetationsblock funktionieren");
        Check(Reload(original).Diary.Nature==null,"Unerwartete Migration");
        var a=Seed();
        a.SetNature(HabitatSettings.Active with{Damage=3,Storm=0,Infestation=0});
        var b=Reload(a);
        var dry=b.F.Tiles.Single();var wet=a.F.Tiles.Single();
        for(int i=0;i<4;i++){
            a.F.Weather=b.F.Weather="sun";
            wet.Soil.Moisture=83;dry.Soil.Moisture=0;
            Accept(a.Finish());Accept(b.Finish());
        }
        var first=a.History(wet)!;var second=b.History(dry)!;
        Check(wet.Age>dry.Age&&first.Stress<second.Stress&&first.Vigor>second.Vigor&&second.Scar>0,"Trockenheitswirkung");
        int harm=second.Scar,pressure=second.Stress;
        var recovery=Reload(b);
        var plant=recovery.F.Tiles.Single();plant.Soil.Moisture=82;recovery.F.Weather="sun";
        Accept(recovery.Finish());
        Check(recovery.History(plant) is {} care&&care.Stress<pressure&&care.Scar==harm,"Erholung löscht Narben");
        for(int i=0;i<23&&(!dry.Ready||!wet.Ready);i++){
            a.F.Weather=b.F.Weather="sun";
            dry.Soil.Moisture=wet.Soil.Moisture=82;
            Accept(a.Finish());Accept(b.Finish());
        }
        Check(dry.Ready&&wet.Ready,"Dauerhaft blockiert");
        int u=a.Game.HarvestUnits(wet),d=b.Game.HarvestUnits(dry);
        Check(u>d&&d>=1,$"Ertrag {u}/{d} Stress {first.Stress}/{second.Stress} Narben {first.Scar}/{second.Scar}");
        int qa=a.Game.Grade(wet),qb=b.Game.Grade(dry);
        decimal ga=a.Game.Value(wet.Crop,qa,u),gb=b.Game.Value(dry.Crop,qb,d);
        Check(ga>gb,"Wert der Ernte");
        Work(b,b.Order("harvest",new(0,0)));
        Check(b.S.Lots.Single(l=>l.K=="tomato").N==d&&(dry.Crop==""?b.History(dry)==null:dry.Round>0&&b.History(dry)?.LastCut==b.F.Day),"Ernte weicht von Vorschau ab");
        Reload(b);
        Console.WriteLine($"OK PFLANZENKLIMA · Tomate gleiche Saat · Normal {u} Stück / {ga} € · vier trockene Tage {d} Stück / {gb} € · Preisprognose, reale Erntemenge und Regeneration geprüft");
        var soil=a.Climate;
        var wall=a.Home;
        var near=wall.Door;
        var sheltered=soil.Shelter(near,new Wind(0,1,7,11));
        Check(sheltered>.25f&&soil.At(near,0,true).Shelter>=.9f,"Windschutz");
        Check(soil.At(new(0,0)).SunHours>=0&&soil.At(near,0,true).Rain==0,"Strahlung und Glas");
        var sun=SunPosition.At(1,1,14,12);
        Check(sun.Hours>SunPosition.At(3,1,14,12).Hours,"Tageslänge");
        LawnTests();
        var g=Valley.Create(263);
        var c=new Cell(3,3);
        Accept(g.Order("mow",c));
        g.Advance(.14);g=Reload(g);g.Cancel();g.Advance(2);
        Check(g.FloraAt(c).Height==168,"Abbruch hat gemäht");
        Work(g,g.Order("mow",c));
        Check(g.FloraAt(c).Height==23&&!g.Order("mow",g.Home.Door).Ok,"Schnitt oder geschützter Eingang");
        var twin=Reload(g);
        for(int i=0;i<12;i++){Accept(g.Finish());Accept(twin.Finish());}
        Check(g.FloraAt(c).Height>23&&g.FloraAt(c).Humus>0,"Nachwuchs und Zersetzung");
        Check(ValleyStore.Encode(g).SequenceEqual(ValleyStore.Encode(twin)),"Neuladen oder Samenflug abweichend");
        Check(!g.Order("mow",g.Market.At).Ok,"Fremdes Grundstück gemäht");
        for(int i=0;i<14;i++)g.Traffic(g.Player,c);
        Check(g.FloraAt(c).Tracks>155&&g.FloraAt(c).Compaction==0,"Rein optische Trittspur");
        g.SetNature(HabitatSettings.Active);
        for(int i=0;i<14;i++)g.Traffic(g.Player,c);
        Check(Reload(g).FloraAt(c).Compaction>0,"Dauerhafte Belastung fehlt");
        var orchard=Valley.Create(151);
        Work(orchard,orchard.Build("apple",new(-4,1)));
        for(int i=0;i<6;i++){
            orchard.F.Weather="sun";
            orchard.S.Trees.Single().Moisture=3;
            Accept(orchard.Finish());
        }
        var id=orchard.S.Trees.Single().Id;
        Work(orchard,orchard.Order("prune",orchard.By(id)!.At));
        Check(!orchard.Order("prune",orchard.By(id)!.At).Ok&&Reload(orchard).SincePruning(id)==0,"Schnitt und Wartezeit");
        Console.WriteLine("OK LANDSCHAFT · Windschutz, Glas, Tageslänge, Mähen, Abbruch, fremde Flächen, Humus, Spuren, Verdichtung, Baumschnitt und deterministischer Neustart");
    }

    static void WindReadings()
    {
        string[] names=["N","NO","O","SO","S","SW","W","NW"];
        for(int i=0;i<8;i++){
            var wind=Wind.InSector(4+2*i);
            Check(wind.FromDegrees==45*i&&wind.FromCompass==names[i],"Windherkunft "+names[i]);
        }
        var farm=Valley.Create(263);
        var point=farm.Home.Door;
        var grid=farm.Climate;
        var bytes=ValleyStore.Encode(farm);
        var north=new Wind(0,1,7,11);
        var lee=grid.WindAt(point,north);
        var exposed=grid.WindAt(point,north,farm.Home.Id);
        Check(lee.Speed<exposed.Speed&&lee.Gust<exposed.Gust&&lee.Shelter>.25f,"Schutz hinter Haus");
        var glass=grid.WindAt(point,north,glass:true);
        Check(Math.Abs(glass.Speed-.35f)<.001f&&Math.Abs(glass.Gust-.55f)<.001f,"Unter Glas");
        var daily=grid.At(point);
        var reference=grid.WindAt(point,Wind.At(farm.S.Seed,farm.F.Day,farm.F.Weather,14));
        Check(daily.Breeze==reference.Speed&&daily.Gust==reference.Gust&&daily.Shelter==reference.Shelter,"Tagesmodell");
        var current=grid.WindAt(point,farm.Airflow);
        var restored=Reload(farm);
        Check(current!=reference&&current==restored.Climate.WindAt(point,restored.Airflow),"Ortswind nach Laden");
        Check(ValleyStore.Encode(farm).SequenceEqual(bytes),"Windabfrage veränderte Spielstand");
        Console.WriteLine("OK ORTSWIND · acht Richtungen, Windschatten, Böen, Glas, Tagesmodell und Laden");
    }

    static void LawnTests()
    {
        var g=Valley.Create(263);
        Work(g,g.Order("hoe",new(0,0)));
        var from=new Cell(5,4);var to=new Cell(-4,-2);
        var plot=g.Lawn(from,to).ToHashSet();
        Check(plot.Count>36&&plot.All(c=>g.At(c)==null&&g.MeadowAllowed(c)),"Beete und Zugänge freihalten");
        var cash=g.F.Money;
        Accept(g.Area("mow",from,to));
        var queue=g.Player.Jobs;
        var cut=queue.SelectMany(Valley.MowingSquares).ToArray();
        Check(plot.Count==cut.Length&&plot.SetEquals(cut)&&!g.Area("mow",from,to).Ok,"Auswahl und Doppelauftrag");
        var first=queue[0];
        queue[0]=first with{Cut=1024};
        bool rejected=false;
        try{ValleyStore.Encode(g);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"Ungültige Schnittmaske");
        queue[0]=first;
        int n=queue.Count;
        for(int i=0;i<2000&&queue.Count==n;i++)g.Advance(.05);
        Check(queue.Count==n-1,"Erste Bahn");
        var resumed=Reload(g);
        g.Cancel();
        var done=Valley.MowingSquares(first).ToHashSet();
        Check(plot.All(p=>done.Contains(p)==(g.FloraAt(p).Height==23)),"Abbruch mitten im Rasen");
        for(int i=0;i<12000&&resumed.Busy;i++)resumed.Advance(.1);
        Check(!resumed.Busy&&plot.All(p=>resumed.FloraAt(p).Height==23&&resumed.FloraAt(p).Litter>0)&&
            resumed.F.Money==cash&&resumed.FloraAt(new(6,4)).Height!=23,"Schnittgut, Flächengrenze oder Geld");
        Check(!resumed.Area("mow",from,to).Ok&&!resumed.Area("mow",g.Market.At,g.Market.At).Ok,"Doppelter oder fremder Schnitt");
        var one=Valley.Create(263);
        Work(one,one.Area("mow",new(3,3),new(3,3)));
        Check(one.FloraAt(new(3,3)).Height==23&&one.FloraAt(new(4,3)).Height==168,"Ein Quadratmeter");
        Console.WriteLine($"OK RASEN · Einzelklick und {plot.Count} m² über {n} Stopps, Beetrand, Rechte, Abbruch, Mulch, Laden und Fortsetzung");
    }
    static void Individuals()
    {
        var a=Seed();
        a.SetNature(HabitatSettings.Relaxed with{Damage=3});
        var t=a.F.Tiles.Single();
        int n=Planting.For(t).Plants;
        int[] places=Enumerable.Range(0,n).ToArray();
        for(int i=0;i<14;i++){
            a.F.Weather="sun";t.Soil.Moisture=0;
            var twin=Reload(a);
            _=a.InspectPlant(t);
            Accept(a.Finish());Accept(twin.Finish());
            Check(ValleyStore.Encode(a).SequenceEqual(ValleyStore.Encode(twin)),"Inspektion beeinflusst den Tag");
            if(i==3)Check(places.Select(k=>a.Specimen(t,k).Height).Distinct().Count()>1,"Einheitswuchs");
        }
        int[] lost=places.Where(k=>a.Specimen(t,k).Dead).ToArray();
        Check(lost.Length>0&&lost.Length<n&&a.Game.HarvestUnits(t)>=1,"Ausfall und Mindesternte");
        Check(lost.Any(k=>a.Specimen(t,k).Decay>1&&a.FloraAt(a.RootLocation(t,k)).Humus>0),"Kein Abbau zu Humus");
        var survivor=Reload(a);
        var plant=survivor.F.Tiles.Single();
        for(int i=0;i<4;i++){
            plant.Soil.Moisture=82;survivor.F.Weather="sun";Accept(survivor.Finish());
        }
        Check(lost.All(i=>survivor.Specimen(plant,i).Dead),"Abgestorbene Pflanze wiederbelebt");
        var r=a.History(t)!;
        void Reject(byte[] invalid){
            r.Shoots=invalid;
            try{ValleyStore.Encode(a);}catch(InvalidDataException){return;}
            throw new InvalidOperationException("Defekter Bestand angenommen");
        }
        Reject(new byte[4*n-1]);Reject(new byte[4*n]);
        Reject(places.SelectMany(_=>new byte[]{63,100,100,37}).ToArray());
        var outbreak=Seed();var bed=outbreak.F.Tiles.Single();
        outbreak.SetNature(HabitatSettings.Relaxed with{Infestation=3});
        bed.Density=1;
        for(int i=0;i<outbreak.F.Options.Length+4;i++){
            bed.Soil.Moisture=50;outbreak.F.Weather="rain";Accept(outbreak.Finish());
        }
        int infection=outbreak.History(bed)!.Infection;
        Check(infection>=26&&outbreak.InspectPlant(bed).Causes.HasFlag(Injury.Mildew),"Pilz bei dichter, nasser Aussaat");
        Check(outbreak.Counsel().Any(x=>x.Topic=="nature"&&x.Title.Contains("Blattbefall")&&x.Site==bed.Id),"Hofrat zum Befall");
        var pref=outbreak.HelpState;
        outbreak.ConfigureGuide(pref with{Library=pref.Shelf with{Understood=["nature"]}});
        Check(!Reload(outbreak).Counsel().Any(x=>x.Topic=="nature"),"Verstandene Empfehlung wiederholt");
        Work(outbreak,outbreak.Order("nurse",new(0,0)));
        Check(Reload(outbreak).History(bed)!.Infection==Math.Max(0,infection-54),"Pflanzenpflege");
        Console.WriteLine($"OK EINZELPFLANZEN · {lost.Length}/{n} nach Extremdürre abgestorben · Zersetzung, Mindesternte, Inspektion, Pilzpflege und drei defekte Raster geprüft");
    }

    internal static void Years(int years)
    {
        Check(years is >=1 and <=120,"Jahre");
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Active);
        int n=0;
        for(int y=-11;y<=9;y+=2)for(int x=-11;x<=9;x+=2){
            var p=new Cell(x,y);
            var r=v.Order("hoe",p);
            if(!r.Ok)continue;
            Work(v,r);n++;
        }
        Check(n>=85,"Zu wenige Beete");
        foreach(var t in v.F.Tiles){
            t.Crop="tomato";t.Age=1;
        }
        long start=GC.GetTotalMemory(true);
        var timer=Stopwatch.StartNew();
        int days=4*v.F.Options.Length*years;
        for(int i=0;i<days;i++){
            foreach(var t in v.F.Tiles)t.Soil.Moisture=i%2==0?0:76;
            Accept(v.Finish());
            if(i%56==0)v=Reload(v);
        }
        var snapshot=ValleyStore.Encode(v);
        Check(v.Diary.Nature!.Beds.Values.All(b=>b.Days.Count<=12),"Wachsende Chronik");
        var grass=Valley.Create(263);
        grass.SetNature(HabitatSettings.Active);
        for(int i=0;i<days;i++)Accept(grass.Finish());
        int shrubs=grass.Diary.Nature!.Land!.Wood.Count(x=>x>18);
        Check(shrubs>0,"Keine Ansiedlung");
        Check(Reload(grass).Diary.Nature!.Land!.Wood.SequenceEqual(grass.Diary.Nature.Land.Wood),"Gehölze verloren");
        Console.WriteLine($"OK DAUERBEWUCHS · {days} Tage · {n} Beete und Vergleichswiese · {shrubs} Gehölzzellen · {snapshot.Length} B gespeichert · {timer.Elapsed.TotalSeconds:F2} s · verwalteter Speicher {start} → {GC.GetTotalMemory(true)} B");
    }
}
