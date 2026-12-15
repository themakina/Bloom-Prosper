using Godot;
namespace Tal;

public partial class Main
{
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
        var wild=Valley.Create(263);
        SceneryChecks(wild);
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
            Must(i==0?measures[i]==0:measures[i]>measures[i-1],"Dichte der Umgebungsdetails");
        }
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Partikeldichte veränderte Verlauf");
        V.F.Weather="rain";
        World.Display(V,.4f,false);
        var worker=World.Actor(V.Player);
        Must(worker.WetJacket&&World.AirDetails==0,"Wetterschutz und Insektenflug");
        V.F.Weather="sun";
        World.ApplyVisuals(Graphics);World.Display(V,.2f,false);
        Must(!worker.WetJacket,"Regenjacke bei Sonne");
        foreach(var name in new[]{"mow","prune","nurse"}){
            for(int i=0;i<=48;i++){
                worker.Pose(17+i*.04f,0,name,i/48f);
                Must(worker.CareToolActive&&worker.PoseFinite,"Pflegehaltung "+name);
            }
        }
        GD.Print($"OK NACHWUCHS · drei Jahre · {World.BrushCount} Gehölze · Luftdetails {string.Join("/",measures)} · Wetterschutz und 147 Pflegehaltungen");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        Must(V.Order("fill",V.Well.At).Ok,"Wasser holen");
        for(int i=0;i<2500&&V.Player.Action!="fill";i++)V.Advance(.01);
        worker=World.Actor(V.Player);
        Must(V.Player.Action=="fill","Brunnen erreichen");
        V.Advance(.43*Valley.Length(V.Player.Jobs[0]));
        World.CloseUp(V.Player);World.Camera(V,0,true);World.Display(V,.2f,false);
        Must(worker.FillingCan&&worker.RenderedLitres>0&&worker.RenderedLitres<V.S.Water.LitresPerCan&&
            V.S.Water.Can==0&&worker.Specks>0,"Wasserstand und Strahl vor Buchung");
        V.Cancel();V.Advance(.4);
        Must(V.S.Water.Can==0&&V.S.Water.Well==V.S.Water.WellCapacity,"Verbrauch bei Abbruch");
        GD.Print("OK FÜLLSTAND · Teilfüllung am Brunnen, Strahl und Abbruch ohne Entnahme");
    }
}

public partial class WorldView
{
    internal Shoot SignalAt(Site site,int i)=>signals.Probe(site,i);
    internal int BrushCount=>land.Thickets;
}

public partial class Person
{
    internal bool WetJacket=>weatherproof;
    internal bool CareToolActive=>implement.Visible&&implement.Mesh!=null;
    internal bool PoseFinite=>sides.All(side=>side.Grip.IsFinite()&&side.Boot.Transform.IsFinite()&&side.Arm.Transform.IsFinite());
}
