using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed class GardenDiary
{
    public int Since;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Habitat? Nature;
    public bool SiteEffects=true;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public TrialBook? Trials;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public CareSettings? Morning;
    public List<string> Stars=[];
    public Dictionary<string,string> Notes=[];
    public Dictionary<string,Picking> Picks=[];
    public Dictionary<string,int> OwnSeeds=[];
    // Breeding book and seed lots of own lines. Null until the first own seed or cross.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SeedBank? Bank;
}
// Scenario, not a reservation. The same declining marginal prices as a
// single village sale apply. Quality, buyer, travel and later days remain open.
public sealed record CropBudget(int Units,int Days,int Grade,decimal Seeds,decimal Gross){
    public decimal AfterSeed=>Gross-Seeds;
}
public sealed record Picking(int Last,int Units,int Rounds,int Best);
public readonly record struct GardenSite(bool Cold,bool Heat,bool Shade,bool Crowded,bool Screen)
{
    public bool Stress=>Cold||Heat||Shade||Crowded;
    public string Message=>Cold?"Kälte · unter Glas schützen":Heat?"Hitze · Schatten fehlt":
        Shade?"Lichtmangel · hoher Nachbar":Crowded?"Wurzeldruck · Abstand erhöhen":
        Screen?"Hoher Nachbar gibt Schatten":"Standort ohne Belastung";
}

public sealed partial class Valley
{
    public GardenDiary Diary=>S.Diary!;
    internal static void StartGarden(State state,bool upgrade=false){
        var f=state.Farm;
        state.Diary=new(){Since=f.Day};
        foreach(string key in Atlas.Freshness.Keys){
            if(upgrade&&Content.Crop(key))f.Seeds.Add(key,0);
            f.Market.Add(key,new());f.Bag.Add(key,new int[3]);f.House.Add(key,new int[3]);
        }
        // Baumfrüchte stehen nicht in Freshness, brauchen aber Preis und Lager wie jede Ware. Den Apfel kennt jeder Hof schon.
        foreach(var t in TreeFruits){f.Market.TryAdd(t.Key,new());f.Bag.TryAdd(t.Key,new int[3]);f.House.TryAdd(t.Key,new int[3]);}
    }
    // Crops and jars added to the catalogue after a save was written start empty in that save.
    internal static void AdoptCatalog(State state){
        var f=state.Farm;
        // Baumfrüchte stehen nicht in Freshness, brauchen aber Preis und Lager wie jede Ware. Dasselbe gilt für neue Gläser
        // der Hofküche (Inhalte/rezept.json), sofern der Spielstand die Küche schon kennt; sonst legt StartPacks sie an.
        IEnumerable<string> jars=state.Packs==null?Array.Empty<string>():Library.Recipes.Keys;
        foreach(string key in Atlas.Freshness.Keys.Concat(TreeFruits.Select(t=>t.Key)).Concat(jars)){
            if(Content.Crop(key))f.Seeds.TryAdd(key,0);
            f.Market.TryAdd(key,new());f.Bag.TryAdd(key,new int[3]);f.House.TryAdd(key,new int[3]);
        }
    }
    internal static void CheckDiary(State s){
        var d=s.Diary!;
        if(d.Nature!=null&&!d.Nature.Valid(s))throw new InvalidDataException("Vegetationsdaten beschädigt.");
        if(d.Morning is {Valid:false})throw new InvalidDataException("Ungültiges Profil für die Morgenrunde.");
        if(d.Trials!=null&&!d.Trials.Valid(s))throw new InvalidDataException("Versuchsarchiv ungültig.");
        if(d.Bank==null?!SeedBank.Unused(s):!d.Bank.Valid(s))throw new InvalidDataException("Zuchtbuch oder Saatgutbank beschädigt.");
        if(d.Since<1||d.Since>s.Farm.Day||d.Stars.Count!=d.Stars.Distinct().Count()||
            !d.Stars.All(Atlas.Names.ContainsKey)||d.Notes.Any(n=>!Atlas.Names.ContainsKey(n.Key)||n.Value!=SafeNote(n.Value)||n.Value.Length==0)||
            d.Picks.Any(x=>!Atlas.Profiles.ContainsKey(x.Key)||x.Value.Last<d.Since||x.Value.Last>s.Farm.Day||
                x.Value.Best is <0 or >2||x.Value.Rounds<1||x.Value.Units<x.Value.Rounds||x.Value.Units>s.Farm.Collection.GetValueOrDefault(x.Key))||
            d.OwnSeeds.Any(x=>!SeedCrop(x.Key)||x.Value<1))throw new InvalidDataException("Gartenbuch beschädigt.");
        foreach(var t in s.Farm.Tiles)if(t.Ripening!=0&&(!SeedCrop(t.Crop)||t.Ripening is <1 or >2||
            t.Age!=Content.Goods[t.Crop].Days))throw new InvalidDataException("Ungültige Samenreife.");
    }
    public CropBudget PlanHarvest(string key,int density){
        if(!Content.Crop(key))throw new ArgumentException("Keine Beetkultur",nameof(key));
        var g=Content.Goods[key];
        var pattern=Planting.For(g,density);
        int q=1-pattern.GradePenalty;
        return new(pattern.Yield,g.Days,q,Game.PurchasePrice(key,pattern.Portions),
            Game.Value(key,q,pattern.Yield));
    }
    public void SetSiteEffects(bool enabled){
        if(Diary.SiteEffects==enabled)return;
        Diary.SiteEffects=enabled;
        if(!enabled)foreach(var t in F.Tiles)if(!t.Ready)t.Exposure=0;
        Revision++;
    }
    public bool Star(string id){
        if(!Atlas.Names.ContainsKey(id))return false;
        if(!Diary.Stars.Remove(id))Diary.Stars.Add(id);
        Revision++;
        return true;
    }
    static string SafeNote(string text)=>string.Concat(text.Where(c=>!char.IsControl(c)&&!char.IsSurrogate(c)).Take(64));
    public void Observe(string id,string text){
        if(!Atlas.Names.ContainsKey(id))return;
        var line=SafeNote(text);
        if(line.Length==0)Diary.Notes.Remove(id);
        else Diary.Notes[id]=line;
    }
    void RecordHarvest(string key,int q,int units)=>RecordHarvest(key,q,units,true);
    void RecordHarvest(string key,int q,int units,bool first){
        var prior=Diary.Picks.GetValueOrDefault(key)??new(0,0,0,0);
        Diary.Picks[key]=new(F.Day,prior.Units+units,prior.Rounds+(first?1:0),Math.Max(q,prior.Best));
    }
    // Fields are indexed by their 2 m origin. Evaluate the preceding day's
    // canopy before any growth, so membership order cannot change exposure.
    GardenSite Evaluate(Tile t,PlantProfile p,bool roof,Func<int,int,Tile?> neighbour){
        if(!Diary.SiteEffects||roof||!p.Added)return default;
        bool shadow=false,crowded=false;
        for(int x=-2;x<=2;x++)for(int z=-2;z<=2;z++){
            if(x*x+z*z>5||x==0&&z==0)continue;
            var b=neighbour(x,z);
            if(b==null||b.Crop==""||b.Age==0||b.Density==-2)continue;
            var other=Atlas.Profiles[b.Crop];
            // Positive Z is south. Root overlap is a proxy for two dense,
            // adjoining rows using the same rooting band, not nutrient creation.
            if(z==2&&other.Height*b.Age/b.Definition.Days>=p.Height+40)shadow=true;
            if(t.Density>0&&b.Density>0&&p.Root==other.Root&&t.Age>0)crowded=true;
        }
        bool sunny=F.Weather=="sun";
        return new(p.Climate=="warm"&&F.Season==3,p.Climate=="kühl"&&F.Season==1&&sunny&&!shadow,
            shadow&&!p.Shade&&sunny,crowded&&F.Options.Nutrients,shadow);
    }
    public GardenSite Outlook(Tile t,string key,int density){
        var sample=t.Crop==key?t:new Tile{Crop=key,Density=density};
        return Evaluate(sample,Atlas.Profiles[key],By(t.Id)?.Kind=="glass",(x,z)=>
            F.Tiles.FirstOrDefault(b=>b.X==t.X+x&&b.Y==t.Y+z&&By(b.Id)?.Kind!="glass"));
    }
    void UpdateGarden(){
        foreach(var t in F.Tiles)
            if(t.Ready&&SeedCrop(t.Crop))t.Ripening=Math.Min(2,t.Ripening+1);
        int warnings=0;
        var stressed=Locations().Where(x=>x.Site.Stress).Select(x=>x.Bed.Id).ToHashSet();
        if(Diary.SiteEffects&&S.Water.Quality is {} q)
            foreach(var t in F.Tiles)
                if(!t.Ready&&WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit)stressed.Add(t.Id);
        if(stressed.Count>0)foreach(var t in F.Tiles)
            if(stressed.Contains(t.Id)&&t.Exposure<2&&Game.Wet(t)&&SiteStress(t) is >0 and var days){
                t.Exposure=Math.Min(2,t.Exposure+days);warnings++;
            }
        StudyNight(stressed);
        if(warnings>0)F.Log.Events.Add($"Standortstress auf {warnings} Beeten. Ab zwei belasteten Wachstumstagen sinkt die Güte.");
    }

    // One spatial index per walk, shared by advice and the daily stress calculation.
    internal IEnumerable<(Tile Bed,GardenSite Site)> Locations(){
        if(!Diary.SiteEffects||!F.Tiles.Any(t=>t.Crop!=""&&!t.Ready&&Atlas.Profiles[t.Crop].Added))yield break;
        var roof=S.Sites.Where(s=>s.Kind=="glass").Select(s=>s.Id).ToHashSet();
        var index=F.Tiles.Where(t=>t.Crop!=""&&!roof.Contains(t.Id)).ToDictionary(t=>(t.X,t.Y));
        foreach(var t in index.Values){
            if(t.Ready||!Atlas.Profiles[t.Crop].Added)continue;
            yield return (t,Evaluate(t,Atlas.Profiles[t.Crop],false,(x,z)=>index.GetValueOrDefault((t.X+x,t.Y+z))));
        }
    }

    public static bool SeedCrop(string key)=>key is "pea" or "bean";
    internal bool SeedReady(Tile t)=>t.RemainingCrop==0&&SeedCrop(t.Crop)&&t.Ready&&t.Ripening==2&&F.Seeds[t.Crop]<100_000_000;
    // The seed carrier gives as many portions as it would have borne units.
    // Each run is one family: a new line, or more seed of a line that breeds true.
    static void ClearPlant(Tile t){
        t.Last=t.Crop;t.Crop="";t.RemainingCrop=t.PickedCrop=0;t.Round=t.Age=t.Density=t.Ripening=t.Exposure=t.Care=0;
        t.Water=t.Feed=t.Weed=t.Soil.Deficit=false;
    }

    Result TakeSeed(Tile t){
        if(!SeedReady(t))return No("Kein ausgereiftes Saatgut.");
        if(!BookRoom(true))return No(BookFull);
        string key=t.Crop;
        int portions=Math.Min(SeedPortions(t),100_000_000-F.Seeds[key]);
        var choice=Selecting(t);
        if(Diary.Trials?.OpenAt(t.Id) is {} trial){
            EndTrial(trial.Number);
            AddNotice("Saatgut statt Ernte · Vergleich ohne Frischergebnis archiviert.",BulletinKind.Harvest,t.Id,"trial");
        }
        int mother=History(t)?.Line??0;
        var line=Progeny(t,out bool fresh);
        int grade=RememberSeed(t);
        F.Seeds[key]+=portions;
        SeedIn(line,portions,grade,t);
        Diary.OwnSeeds[key]=Diary.OwnSeeds.GetValueOrDefault(key)+portions;
        Note(fresh?BreedingEvent.Line:BreedingEvent.Seed,line.Id,t.Id,portions);
        if(fresh&&line.Mutant){
            Note(BreedingEvent.Mutation,line.Id);
            AddNotice($"{StrainTitle(line)} · spontane Mutation im Saatgut. Merkmale in der Saatgutbank prüfen.",BulletinKind.Harvest,t.Id,"breeding");
        }
        ClearPlant(t);
        Revision++;
        string family=fresh?$"Neue {StrainName(line)} aus {(line.Crossbred?"Kreuzung":"Selbstung")}"+
            (choice is {} chosen?$", Auslese {TraitShort(chosen)} unter {Genome.Choice} Nachkommen":"")+$" · {Brief(line)}":
            line.Id==mother?$"Sortenecht nachgezogen · {StrainName(line)}":$"Weitere Saat für {StrainName(line)}";
        return Yes($"{Content.Goods[key].Name} · {Portions(portions)} gewonnen, Beet geräumt. {family}.");
    }
}
