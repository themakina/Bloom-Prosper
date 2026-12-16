using Godot;
namespace Tal;

public partial class Main
{
    void ForageChecks()
    {
        var birds=new BirdView();
        try{
            var flock=new Flock{Id=1,Feed=3,Water=3};
            for(int i=1;i<=6;i++)flock.Birds.Add(new(){Id=i,Male=i==6,Age=11,Growth=Bird.Mature});
            int grain=0,sips=0,contacts=0;
            for(int i=0;i<3600;i++){
                birds.Display(flock,.025f,false,i>2400);
                var state=birds.ActivityCheck();
                Must(state.Sound&&state.Water<=1&&state.Food<=1,"Gefieder und Platz am Trog");
                grain+=state.Food;sips+=state.Water;contacts+=birds.Contacts();
            }
            Must(grain>0&&sips>0&&contacts>0&&flock.Feed==3&&flock.Water==3,"Fressen und Trinken ohne Doppelbuchung");
            for(int i=0;i<480;i++)birds.Display(flock,.025f,true);
            Must(birds.ActivityCheck().Asleep==6,"Nachtruhe");
            flock.Feed=flock.Water=0;
            for(int i=0;i<1120;i++){
                birds.Display(flock,.025f);
                var awake=birds.ActivityCheck();
                Must(awake.Sound&&awake.Food+awake.Water==0,"Leerer Trog");
            }
            Must(birds.ActivityCheck().Asleep==0,"Tagesanbruch");
            GD.Print($"OK AUSLAUF · sechs Tiere, {contacts} Kontaktphasen am Trog, belegte und leere Tröge, Regen, Ruhe und Aufwachen ohne Bestandsänderung");
        }finally{birds.Free();}
    }
    void SceneryChecks(Valley trial)
    {
        var one=new Landscape();var two=new Landscape();var other=new Landscape();
        try{
            var original=ValleyStore.Encode(trial);
            one.Build(263);two.Build(263);other.Build(264);
            Must(one.Horizon!=null&&one.Horizon==two.Horizon&&two.Horizon!=other.Horizon,
                "Umgebungsdaten mit anderem Seed geteilt");
            Must(one.Field!=two.Field&&two.Field!=other.Field,"Bodenmaske über Weltwechsel geteilt");
            one.Sync(trial);two.Sync(trial);
            one.Density(0);two.Density(3);
            Must(one.DrawnGrass>0&&one.DrawnGrass<two.DrawnGrass,"Instanzdaten geteilt");
            for(int level=0;level<4;level++){
                one.Density(level);
                Must(one.ContinuousSod()&&two.ContinuousSod(),"Lücken in der Grasnarbe bei Stufe "+level);
            }
            GD.Print("OK GRASNARBE · alle freien Wiesenmeter in vier Dichten, Beete, Gebäude und Wege ausgespart");
            one.Density(0);
            one.CullMeadow(new(0,3,0));
            int active=one.SectorCount;
            one.CullMeadow(new(0,79,0));
            Must(active>0&&one.SectorCount==0,"Entfernte Wiesen noch aktiv");
            one.CullMeadow(new(0,3,0));
            Must(one.SectorCount==active&&ValleyStore.Encode(trial).SequenceEqual(original),"Rückkehr aus der Vogelperspektive");
            GD.Print($"OK TALRAND · Welt 263 zweimal, 264 getrennt, Wiesenabschnitte {active} → 0 → {one.SectorCount}");
        }finally{one.Free();two.Free();other.Free();}
    }

    IEnumerable<int> WeatherChecks()
    {
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        var climate=V.ClimateAt(V.Home) with {
            Temperature=16, DayLength=15, Humidity=62, Evaporation=14, Breeze=2
        };
        var humid=BloomAtmosphere.Evaluate(climate,6,.12f,.75f,0,0,0);
        var dry=BloomAtmosphere.Evaluate(climate,6,.12f,0,0,0,0);
        var late=BloomAtmosphere.Evaluate(climate,16,.47f,.75f,0,0,0);
        var frost=BloomAtmosphere.Evaluate(climate with {Temperature=0},6,.12f,.75f,0,0,0);
        var shower=BloomAtmosphere.Evaluate(climate,16,.47f,0,.9f,0,1);
        Must(humid.X>.56f&&dry.X<.01f&&humid.W>dry.W&&late.X<.03f,"Tau, Luftfeuchte und Sonne");
        Must(humid.Y>late.Y+.3f&&shower.Y>=.9f&&frost.Z>.6f&&frost.X==0,"Nässe, Verdunstung und Reif");
        GD.Print("OK BLOOM ATMOSPHERE · Trockener und feuchter Morgen, Schauer, Abtrocknen und Reif");

        var winter=Valley.Create(263);
        winter.F.Weather="snow";winter.F.Minutes=420;
        float dawn=winter.SnowCover;
        winter.F.Minutes=910;
        float afternoon=winter.SnowCover;
        Must(afternoon>dawn&&dawn>0&&winter.Finish().Ok,"Schnee im Tagesverlauf");
        winter.F.Weather="sun";winter.F.Minutes=0;
        var carry=ValleyStore.Decode(ValleyStore.Encode(winter));
        Must(carry.SnowCover>=afternoon&&carry.SnowCover==winter.SnowCover,"Schneedecke nach Laden");
        carry.F.Minutes=1040;
        Must(carry.SnowCover<winter.SnowCover&&carry.S.Water.Total==0&&carry.S.Water.Reserve==0,"Tauwetter");
        GD.Print("OK TAUWETTER · Schneedecke wächst, überdauert den Tageswechsel und taut ohne Tankgutschrift");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Must(V.Order("hoe",new(0,0)).Ok,"Pflegetest Beet");Drain();
        if(V.F.Seeds["tomato"]==0)Must(V.Buy("tomato").Ok,"Saat fehlt");
        Must(V.Order("sow",new(0,0),"tomato").Ok,"Pflegetest Aussaat");Drain();
        V.SetNature(HabitatSettings.Relaxed with{Damage=3});
        var t=V.F.Tiles.Single();
        for(int day=0;day<4;day++){
            t.Soil.Moisture=0;V.F.Weather="sun";Must(V.Finish().Ok,"Pflegetest Dürre");
        }
        yield return 0;
        Must(V.Counsel().First() is {Topic:"nature",Urgency:0},"Akute Dürre");
        Ui.Explain("nature",5);yield return 0;
        Hit("Rat ausführen");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==t.Id,"Betroffenes Beet");
        Hit("Naturarbeit nurse");yield return 0;Drain();
        Must(Panel==""&&V.History(t)!.Stress<100&&V.History(t)!.Scar>0,"Pflegeauftrag und Narben");
        GD.Print("OK PFLANZENRAT · Trockenstress, Ort im Verlauf, Pflegeauftrag und bleibende Gewebeschäden");
        var wild=Valley.Create(263);
        SceneryChecks(wild);
        ForageChecks();
        wild.SetNature(HabitatSettings.Active);
        for(int i=0;i<12*wild.F.Options.Length;i++)Must(wild.Finish().Ok,"Brachfläche");
        wild.F.Weather="sun";wild.F.Minutes=720;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(wild)));Open("");
        yield return 0;
        int expected=V.Diary.Nature!.Land!.Wood.Count(x=>x>=10);
        Must(World.BrushCount>0&&World.BrushCount<=expected,"Gehölzaufwuchs");
        var measures=new int[4];
        var preferences=new VisualSettings();
        var before=ValleyStore.Encode(V);
        for(int i=0;i<4;i++){
            preferences.Select((int)VisualSettings.Key.Particles,i);
            World.ApplyVisuals(preferences);World.Display(V,.1f,false);
            measures[i]=World.AirDetails;
            Must(i==0?World.Perched==0:World.Perched>0,"Sperlinge am Dachfirst");
            Must(i==0?measures[i]==0:measures[i]>measures[i-1],"Dichte der Umgebungsdetails");
        }
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Partikeldichte veränderte Verlauf");
        V.F.Weather="rain";
        World.Display(V,.4f,false);
        var worker=World.Actor(V.Player);
        Must(worker.WetJacket&&World.AirDetails==0&&World.Perched==0,"Wetterschutz und Insektenflug");
        V.F.Weather="sun";
        World.ApplyVisuals(Graphics);World.Display(V,.2f,false);
        Must(!worker.WetJacket,"Regenjacke bei Sonne");
        foreach(bool inn in new[]{true,false})foreach(int side in new[]{1,-1}){
            for(int i=0;i<600;i++){
                var pose=RidgeBirds.Pose(inn,side,.37f,i*.079f,out float flap);
                var tile=Architecture.Perch(inn,pose.Origin.X);
                Must(pose.IsFinite()&&pose.Origin.Y>=tile.Y-.0001f&&flap is >=0 and <=1,"Firstkontakt");
                if(flap==0)Must(pose.Origin.DistanceTo(tile)<.001f,"Sperling schwebt");
                if(!inn){
                    var bird=RidgeBirds.OverRun(pose).Origin;
                    var roof=Architecture.CoopPerch(bird.X);
                    Must(bird.Y>=roof.Y-.0001f&&(flap>0||bird.DistanceTo(roof)<.001f),"Firstkontakt am Stall");
                }
            }
        }
        GD.Print("OK SPERLINGE · Hof, Hühnerstall und Gasthaus, Firstkontakt, Flug und Regenpause");
        float maxError=0;
        int gestures=0;
        foreach(var name in new[]{"mow","prune","nurse","hoe","fill","water","store","hen_water"}){
            for(int i=0;i<=48;i++){
                worker.Pose(17+gestures++*.04f,0,name,i/48f);
                Must(worker.PoseFinite&&(!(name is "mow" or "prune" or "nurse")||worker.CareToolActive),"Pflegehaltung "+name);
                maxError=Math.Max(maxError,worker.GripError(name));
                Must(maxError<.001f,$"Griff {name} Phase {i} Abstand {maxError} m");
            }
        }
        GD.Print($"OK GRIFFE · {gestures} Arbeitshaltungen · beide Hände · größte Abweichung {1000*maxError:F3} mm");
        GD.Print($"OK NACHWUCHS · drei Jahre · {World.BrushCount} Gehölze · Luftdetails {string.Join("/",measures)} · Wetterschutz und 147 Pflegehaltungen");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;
        Must(Tool=="mow"&&Panel=="","Mähwerkzeug direkt am Hof");
        Use(new(3,3),new(6,4));yield return 0;
        Must(V.Player.Jobs.Count==2&&V.Player.Jobs.SelectMany(Valley.MowingSquares).Count()==8,"Rasen in zwei Bahnen");
        for(int i=0;i<2500&&V.Player.Action!="mow";i++)V.Advance(.01);
        World.Display(V,.1f,false);
        Must(V.Player.Action=="mow"&&World.Actor(V.Player).CareToolActive,"Mähwerkzeug im Einsatz");
        for(int i=0;i<400&&V.Player.Jobs.Count==2;i++)V.Advance(.02);
        World.Display(V,.1f,false);
        Must(V.FloraAt(new(3,3)).Height==23&&V.FloraAt(new(6,4)).Height>23,"Schnitt folgt dem Weg");
        V.Cancel();
        Must(!V.Busy&&V.FloraAt(new(6,4)).Height>23,"Nach Stopp bleibt Gras stehen");
        GD.Print("OK RASENPFLEGE · Werkzeugleiste, acht Quadratmeter, Haltung, erste Bahn und Stopp");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Must(V.Order("fill",V.Well.At).Ok,"Wasser holen");
        for(int i=0;i<2500&&V.Player.Action!="fill";i++)V.Advance(.01);
        worker=World.Actor(V.Player);
        Must(V.Player.Action=="fill","Brunnen erreichen");
        V.Advance(.43*Valley.Length(V.Player.Jobs[0]));
        World.CloseUp(V.Player);World.Camera(V,0,true);World.Display(V,.2f,false);
        Must(worker.FillingCan&&worker.RenderedLitres>0&&worker.RenderedLitres<V.S.Water.LitresPerCan&&
            Math.Abs((1-World.WellHeight)*V.S.Water.WellCapacity-worker.RenderedLitres)<.0001f&&
            V.S.Water.Can==0&&worker.Specks>0,"Wasserstand und Strahl vor Buchung");
        V.Cancel();V.Advance(.4);
        World.Display(V,.2f,false);
        Must(V.S.Water.Can==0&&V.S.Water.Well==V.S.Water.WellCapacity&&World.WellHeight==1,"Verbrauch bei Abbruch");
        GD.Print("OK BRUNNENGLAS · Tagesvorrat folgt Teilfüllung und kehrt bei Abbruch zurück");
        GD.Print("OK FÜLLSTAND · Teilfüllung am Brunnen, Strahl und Abbruch ohne Entnahme");
    }
}

public partial class WorldView
{
    internal Shoot SignalAt(Site site,int i)=>signals.Probe(site,i);
    internal int BrushCount=>land.Thickets;
    internal int Ferns=>land.FernCount;
}

public partial class Person
{
    internal float GripError(string action)
    {
        float deviation=0;
        for(int i=0;i<2;i++){
            var arm=sides[i].Arm;
            var actual=arm.Transform*new Vector3(0,-.317f,0);
            deviation=Math.Max(deviation,actual.DistanceTo(WorkGrip(action,i*2-1)));
        }
        if(action is "prune" or "nurse"){
            var pivot=new Vector3(0,.033f,.042f);
            deviation=Math.Max(deviation,(implement.Transform*pivot).DistanceTo(accessory.Transform*pivot));
        }
        return deviation;
    }
    internal bool WetJacket=>weatherproof;
    internal bool CareToolActive=>implement.Visible&&implement.Mesh!=null;
    internal bool PoseFinite=>sides.All(side=>side.Grip.IsFinite()&&side.Boot.Transform.IsFinite()&&side.Arm.Transform.IsFinite());
}
