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
        AirflowReadings();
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

    static void AirflowReadings()
    {
        var farm=Valley.Create(263);
        farm.F.Money=5000;
        Accept(farm.Build("shed",new(-6,2)));Accept(farm.Build("shed",new(1,2)));
        var bytes=ValleyStore.Encode(farm);
        var grid=farm.Climate;
        var north=new Wind(0,1,5,8);
        Cell field=new(9,20),slot=new(-1,3),wall=new(3,1),lee=new(-4,5);
        var open=grid.WindAt(field,north);
        Check(Math.Abs(open.Speed-5)<.05f&&Math.Abs(open.Gust-8)<.08f&&open.Shelter<.02f&&open.Deflection(north)==0
            &&open.Character==AirCharacter.Open,"Freies Feld");
        var gap=grid.WindAt(slot,north);
        Check(gap.Speed>5.75f&&gap.Gain>1.15f&&gap.Gust>8&&gap.Shelter==0&&gap.Character==AirCharacter.Jet,"Düse zwischen zwei Schuppen");
        var front=grid.WindAt(wall,north);
        var free=grid.WindAt(wall,north,farm.At(new(1,2))!.Id);
        Check(front.Speed<3&&front.Turbulence==0&&front.Character==AirCharacter.Stall&&free.Speed==5&&free.Gust==8,"Stau vor der Wand");
        int left=grid.WindAt(new(0,1),north).Deflection(north),right=grid.WindAt(new(5,1),north).Deflection(north);
        Check(left>=8&&right<=-8,$"Umlenkung {left}/{right}");
        var back=grid.WindAt(lee,north);
        var later=grid.WindAt(new(-4,12),north);
        var past=grid.WindAt(new(-4,20),north);
        Check(back.Z<0&&back.Speed<1.5f&&back.Gust<4&&back.Turbulence>.8f&&back.Character==AirCharacter.Eddy
            &&later.Z>0&&later.Speed>2*back.Speed&&later.Shelter>.2f&&Math.Abs(past.Speed-5)<.1f&&past.Turbulence==0,"Wirbel und Nachlauf");
        var inside=grid.WindAt(new(-5,3),north);
        var roof=grid.WindAt(new(-5,3),north,height:4);
        Check(inside.Shelter>=.95f&&inside.Speed<.3f&&roof.Shelter==0&&roof.Speed>5,"Innenraum und Dach");
        float[] levels=[.5f,1,2,4,7];
        var aloft=levels.Select(h=>grid.WindAt(field,north,height:h).Speed).ToArray();
        Check(ClimateGrid.Profile(ClimateGrid.Reference)==1&&aloft.Zip(aloft.Skip(1)).All(p=>p.First<p.Second)
            &&aloft[2]==open.Speed&&aloft[0]<.7f*open.Speed&&aloft[4]>1.25f*open.Speed,"Höhenprofil");
        var low=grid.WindAt(new(-4,6),north,height:.5f);
        var head=grid.WindAt(new(-4,6),north,height:2);
        var high=grid.WindAt(new(-4,6),north,height:7);
        Check(low.Z<0&&head.Z>0&&head.Speed>low.Speed&&head.Speed<aloft[2]&&high.Shelter==0&&high.Speed==aloft[4],"Windschatten endet über dem Dach");
        // An isolated tree: wide, permeable lee in leaf and little of it in winter.
        var winter=Valley.Create(263);
        winter.F.Calendar=3*winter.F.Options.Length;
        var bare=new ClimateGrid(winter);
        for(int x=-12;x<=-6;x++){
            float leaf=grid.WindAt(new(x,21),north).Shelter,twig=bare.WindAt(new(x,21),north).Shelter;
            Check(x is -12 or -6?leaf<.05f:leaf is >.2f and <.4f&&twig>.05f&&twig<.6f*leaf,$"Kronenschatten bei {x}: {leaf}/{twig}");
        }
        for(int sector=0;sector<16;sector++){
            var wind=Wind.InSector(sector) with{Speed=6,Gust=9};
            for(int i=0;i<Cell.Count;i++){
                var w=grid.WindAt(Cell.At(i),wind);
                Check(w.Speed>=0&&w.Gust>=w.Speed&&w.Shelter is >=0 and <=.95f&&w.Turbulence is >=0 and <=1&&w.Gain is >0 and <1.75f
                    &&Math.Abs(w.X*w.X+w.Z*w.Z-1)<.001f&&w.Speed<=6*1.75f,$"Wertebereich Sektor {sector} Feld {Cell.At(i)}");
            }
        }
        int solved=FlowField.Solved;
        var again=Reload(farm);
        Check(new[]{field,slot,wall,lee}.All(c=>again.Climate.WindAt(c,north)==grid.WindAt(c,north))&&FlowField.Solved==solved,"Strömung nach Laden");
        Check(ValleyStore.Encode(farm).SequenceEqual(bytes),"Strömungsabfrage veränderte Spielstand");
        bool outside=false,below=false;
        try{grid.WindAt(new(40,0),north);}catch(ArgumentOutOfRangeException){outside=true;}
        try{grid.WindAt(field,north,height:-1);}catch(ArgumentOutOfRangeException){below=true;}
        Check(outside&&below,"Ungültige Abfrage");
        var hill=Valley.Create(263);
        hill.F.Money=5000;
        float flat=hill.Climate.WindAt(new(6,6),north).Speed;
        Work(hill,hill.OrderEarth(new("raise",new(6,6),new(7,7),8)));
        var crest=hill.Climate.WindAt(new(6,6),north);
        Check(hill.S.Terrain!=null&&crest.Speed>flat*1.03f&&crest.Gain>1.03f,$"Kuppe {flat}/{crest.Speed}");
        Console.WriteLine($"OK STRÖMUNG · Düse +{(int)MathF.Round(100*(gap.Gain-1))} % zwischen zwei Schuppen · Stau, Umlenkung {left}°/{right}°, Rückströmung, Nachlauf, Höhenprofil, Dach, Laubkrone, Kuppe, 16 Richtungen und Laden");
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
