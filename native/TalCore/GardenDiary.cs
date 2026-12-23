using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public readonly record struct BedHarvest(int Units,bool Crossed,int Nights,string Reason);  // ↳ Zeigt Ertrag und Schutz bis zur Saatreife, ohne einen Auftrag zu erteilen.

public sealed class GardenDiary  // ↳ Definiert die Klasse GardenDiary
{  // ↳ Beginn von GardenDiary
    public int Since;  // ↳ Legt Since vom Typ int an
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Nature vom Typ Habitat? an
    public Habitat? Nature;  // ↳ Ergänzt das Feld Nature
    public bool SiteEffects=true;  // ↳ Initialisiert SiteEffects mit true
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Trials vom Typ TrialBook? an
    public TrialBook? Trials;  // ↳ Ergänzt das Feld Trials
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Legt Morning vom Typ CareSettings? an
    public CareSettings? Morning;  // ↳ Ergänzt das Feld Morning
    public List<string> Stars=[];  // ↳ Initialisiert Stars mit []
    public Dictionary<string,string> Notes=[];  // ↳ Initialisiert Notes mit []
    public Dictionary<string,Picking> Picks=[];  // ↳ Initialisiert Picks mit []
    public Dictionary<string,int> OwnSeeds=[];  // ↳ Initialisiert OwnSeeds mit []
    // Breeding book and seed lots of own lines. Null until the first own seed or cross.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Lässt eine nicht angelegte Saatgutbank weiterhin aus.
    public SeedBank? Bank;  // ↳ Ergänzt das Feld Bank
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Alte Spielstände ohne Entwurf behalten ihre bisherige Feldfolge.
    public SeedDraft? Sowing;  // ↳ Merkt einen unverbindlichen Aussaatwunsch über Einkauf und Laden hinweg.
}  // ↳ Ende von GardenDiary
// Scenario, not a reservation. The same declining marginal prices as a
// single village sale apply. Quality, buyer, travel and later days remain open.
public sealed record CropBudget(int Units,int Days,int Grade,decimal Seeds,decimal Gross){  // ↳ Definiert den Datensatz CropBudget
    public decimal AfterSeed=>Gross-Seeds;  // ↳ AfterSeed liefert Gross-Seeds
}  // ↳ Ende von CropBudget
public sealed record Picking(int Last,int Units,int Rounds,int Best);  // ↳ Definiert den Datensatz Picking
public readonly record struct GardenSite(bool Cold,bool Heat,bool Shade,bool Crowded,bool Screen)  // ↳ Definiert den Datensatz GardenSite
{  // ↳ Beginn von GardenSite
    public bool Stress=>Cold||Heat||Shade||Crowded;  // ↳ Stress liefert Cold||Heat||Shade||Crowded
    public string Message=>Cold?"Kälte · unter Glas schützen":Heat?"Hitze · Schatten fehlt":  // ↳ Message liefert je nach Cold entweder "Kälte · unter… oder Heat?"Hitze ·…
        Shade?"Lichtmangel · hoher Nachbar":Crowded?"Wurzeldruck · Abstand erhöhen":  // ↳ Ergänzt die Deklaration von Message
        Screen?"Hoher Nachbar gibt Schatten":"Standort ohne Belastung";  // ↳ Ergänzt die Deklaration von Message
}  // ↳ Ende von GardenSite

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public GardenDiary Diary=>S.Diary!;  // ↳ Diary liefert S.Diary!
    internal static void StartGarden(State state,bool upgrade=false){  // ↳ Definiert die Aktion StartGarden
        var f=state.Farm;  // ↳ Initialisiert f mit state.Farm
        StockPasture(f);  // ↳ Preis, Korb und Lager für Wolle, Garn, Milch und Käse auf jedem Hof, auch ohne Offenstall.
        state.Diary=new(){Since=f.Day};  // ↳ Setzt state.Diary auf eine neue Instanz mit ()
        foreach(string key in Atlas.Freshness.Keys){  // ↳ Verarbeitet jedes key aus Atlas.Freshness.Keys
            if(upgrade&&Content.Crop(key))f.Seeds.Add(key,0);  // ↳ Ergänzt key in f.Seeds, falls upgrade&&Content.Crop(key)
            f.Market.Add(key,new());f.Bag.Add(key,new int[3]);f.House.Add(key,new int[3]);  // ↳ Ergänzt key in f.Market
        }  // ↳ Ende von Schleife über Atlas.Freshness.Keys
        // Baumfrüchte stehen nicht in Freshness, brauchen aber Preis und Lager wie jede Ware. Den Apfel kennt jeder Hof schon.
        // Dasselbe gilt für die Wiesenblumen der eigenen Wiese (Wildflowers.cs), die ohne Beet und Saat wachsen.
        foreach(string key in TreeFruits.Select(t=>t.Key).Append(Wildflower)){f.Market.TryAdd(key,new());f.Bag.TryAdd(key,new int[3]);f.House.TryAdd(key,new int[3]);}  // ↳ Legt Preis, Tasche und Hauslager je Baumfrucht und für die Wiesenblumen an.
        StockApiary(f);  // ↳ Preis und Lagerplätze für Honig und Wachs gibt es auf jedem Hof, auch ohne Bienenstand.
        Outskirts.Stock(f);  // ↳ Preis und Lagerplätze für die Waren aus dem Umland, auch vor dem ersten Streifzug (BP-093.01).
        Smokery.Stock(f);  // ↳ Preis und Lagerplätze für die Räucherwaren, auch ohne Räucherkammer (BP-047.13).
    }  // ↳ Ende von StartGarden
    // Crops and jars added to the catalogue after a save was written start empty in that save.
    internal static void AdoptCatalog(State state){  // ↳ Definiert die Aktion AdoptCatalog
        var f=state.Farm;  // ↳ Initialisiert f mit state.Farm
        StockPasture(f);  // ↳ Ältere Spielstände erhalten die Waren der Weidetiere leer und ohne Preisverlauf.
        // Baumfrüchte stehen nicht in Freshness, brauchen aber Preis und Lager wie jede Ware. Dasselbe gilt für neue Gläser
        // der Hofküche (Inhalte/rezept.json), sofern der Spielstand die Küche schon kennt; sonst legt StartPacks sie an.
        // Die Wiesenblumen (Wildflowers.cs) kommen ohne Beet und Saat hinzu.
        IEnumerable<string> jars=state.Packs==null?Array.Empty<string>():Library.Recipes.Keys;  // ↳ Initialisiert jars mit je nach state.Packs==null entweder Array.Empty<strin… oder Library.Recipes…
        foreach(string key in Atlas.Freshness.Keys.Concat(TreeFruits.Select(t=>t.Key)).Concat(jars).Append(Wildflower)){  // ↳ Verarbeitet jedes key aus Atlas.Freshness.Keys.Concat(TreeFruits…
            if(Content.Crop(key))f.Seeds.TryAdd(key,0);  // ↳ Ruft f.Seeds.TryAdd auf, falls Content.Crop(key)
            f.Market.TryAdd(key,new());f.Bag.TryAdd(key,new int[3]);f.House.TryAdd(key,new int[3]);  // ↳ Ruft f.Market.TryAdd auf
        }  // ↳ Ende von Schleife über Atlas.Freshness.Keys.Concat…
        StockApiary(f);  // ↳ Ältere Spielstände erhalten Honig und Wachs leer und ohne Preisverlauf.
        Outskirts.Stock(f);  // ↳ Ältere Spielstände erhalten die Waren aus dem Umland leer und ohne Preisverlauf (BP-093.01).
        Smokery.Stock(f);  // ↳ Ältere Spielstände erhalten die Räucherwaren leer und ohne Preisverlauf (BP-047.13).
    }  // ↳ Ende von AdoptCatalog
    internal static void CheckDiary(State s){  // ↳ Definiert die Aktion CheckDiary
        var d=s.Diary!;  // ↳ Initialisiert d mit s.Diary!
        if(d.Nature!=null&&!d.Nature.Valid(s))throw new InvalidDataException("Vegetationsdaten beschädigt.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d.Nature!=null&&!d.Nature.Valid(s)
        if(s.Farm.Tiles.Any(t=>t.SpotCount!=0&&d.Nature?.Beds.ContainsKey(t.Id)!=true))  // ↳ Frei gesetzte Pflanzen benötigen auch dann einen Verlauf, wenn der übrige Hof keine Naturdaten hat.
            throw new InvalidDataException("Setzpunkte im Pflanzenverlauf fehlen.");  // ↳ Verhindert unbemerkten Ersatz durch Standardreihen.
        if(d.Morning is {Valid:false})throw new InvalidDataException("Ungültiges Profil für die Morgenrunde.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d.Morning is {Valid:false}
        if(d.Trials!=null&&!d.Trials.Valid(s))throw new InvalidDataException("Versuchsarchiv ungültig.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d.Trials!=null&&!d.Trials.Valid(s)
        if(d.Sowing is {} plan&&!plan.Valid(s.Farm.Next))throw new InvalidDataException("Ungültiger Aussaatentwurf.");  // ↳ Eine später vereinte oder belegte Fläche bleibt als gesperrter Entwurf lesbar.
        if(d.Bank==null?!SeedBank.Unused(s):!d.Bank.Valid(s))throw new InvalidDataException("Zuchtbuch oder Saatgutbank beschädigt.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d.Bank==null?!SeedBank.Unused(s):!d.Bank…
        if(d.Since<1||d.Since>s.Farm.Day||d.Stars.Count!=d.Stars.Distinct().Count()||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls d.Since<1||d.Since>s.Farm.Day||d.Stars…
            !d.Stars.All(Atlas.Names.ContainsKey)||d.Notes.Any(n=>!Atlas.Names.ContainsKey(n.Key)||n.Value!=SafeNote(n.Value)||n.Value.Length==0)||  // ↳ Ergänzt die Bedingung d.Since<1||d.Since>s.Farm.Day||d.Stars…
            d.Picks.Any(x=>!Atlas.Profiles.ContainsKey(x.Key)||x.Value.Last<d.Since||x.Value.Last>s.Farm.Day||  // ↳ Ruft d.Picks.Any auf
                x.Value.Best is <0 or >2||x.Value.Rounds<1||x.Value.Units<x.Value.Rounds||x.Value.Units>s.Farm.Collection.GetValueOrDefault(x.Key))||  // ↳ Ergänzt die Argumente von d.Picks.Any
            d.OwnSeeds.Any(x=>!BreedCrop(x.Key)||x.Value<1))throw new InvalidDataException("Gartenbuch beschädigt.");  // ↳ Eigene Saat gibt es von Hülsen und von gekennzeichneten Kürbisfrüchten.
        foreach(var t in s.Farm.Tiles)if(t.Ripening!=0&&(!SeedCrop(t.Crop)&&!FruitSeedBed(s,t)||t.Ripening is <1 or >2||  // ↳ Nachreife gibt es bei Hülsen und bei Kürbis mit gekennzeichneter Frucht.
            t.Age!=Content.Goods[t.Crop].Days))throw new InvalidDataException("Ungültige Samenreife.");  // ↳ Verknüpft die Teilausdrücke mit !=
    }  // ↳ Ende von CheckDiary
    public CropBudget PlanHarvest(string key,int density){  // ↳ Definiert PlanHarvest mit Rückgabetyp CropBudget
        if(!Content.Crop(key))throw new ArgumentException("Keine Beetkultur",nameof(key));  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls !Content.Crop(key)
        var g=Content.Goods[key];  // ↳ Initialisiert g mit Content.Goods[key]
        var pattern=Planting.For(g,density);  // ↳ Initialisiert pattern mit Planting.For(g,density)
        int q=1-pattern.GradePenalty;  // ↳ Initialisiert q mit 1-pattern.GradePenalty
        return new(pattern.Yield,g.Days,q,Game.PurchasePrice(key,pattern.Portions),  // ↳ Liefert eine neue Instanz mit (pattern.Yield,g.Days,q,Game.PurchasePrice…
            Game.Value(key,q,pattern.Yield));  // ↳ Übergibt Game.Value(key,q,pattern.Yield)
    }  // ↳ Ende von PlanHarvest
    public void SetSiteEffects(bool enabled){  // ↳ Definiert die Aktion SetSiteEffects
        if(Diary.SiteEffects==enabled)return;  // ↳ Beendet den Aufruf, falls Diary.SiteEffects==enabled
        Diary.SiteEffects=enabled;  // ↳ Setzt Diary.SiteEffects auf enabled
        if(!enabled)foreach(var t in F.Tiles)if(!t.Ready)t.Exposure=0;  // ↳ Führt den Zweig aus, wenn !enabled
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von SetSiteEffects
    public bool Star(string id){  // ↳ Definiert Star mit Rückgabetyp bool
        if(!Atlas.Names.ContainsKey(id))return false;  // ↳ Liefert false, falls !Atlas.Names.ContainsKey(id)
        if(!Diary.Stars.Remove(id))Diary.Stars.Add(id);  // ↳ Ergänzt id in Diary.Stars, falls !Diary.Stars.Remove(id)
        Revision++;  // ↳ Erhöht Revision um eins
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Star
    static string SafeNote(string text)=>string.Concat(text.Where(c=>!char.IsControl(c)&&!char.IsSurrogate(c)).Take(64));  // ↳ SafeNote liefert string.Concat(text.Where(c=>!char…
    public void Observe(string id,string text){  // ↳ Definiert die Aktion Observe
        if(!Atlas.Names.ContainsKey(id))return;  // ↳ Beendet den Aufruf, falls !Atlas.Names.ContainsKey(id)
        var line=SafeNote(text);  // ↳ Initialisiert line mit SafeNote(text)
        if(line.Length==0)Diary.Notes.Remove(id);  // ↳ Entfernt id aus Diary.Notes, falls line.Length==0
        else Diary.Notes[id]=line;  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Observe
    void RecordHarvest(string key,int q,int units)=>RecordHarvest(key,q,units,true);  // ↳ RecordHarvest liefert RecordHarvest(key,q,units,true)
    void RecordHarvest(string key,int q,int units,bool first){  // ↳ Definiert die Aktion RecordHarvest
        if(units>0)Collect(key,q);  // ↳ Ernte, Pflücken und Fallobst kommen mit Tag und Güte ins Sammelbuch, vor dem Tagebuch als früherem Beleg (BP-090.05).
        var prior=Diary.Picks.GetValueOrDefault(key)??new(0,0,0,0);  // ↳ Initialisiert prior mit Diary.Picks… oder ersatzweise new(0,0,0,0)
        Diary.Picks[key]=new(F.Day,prior.Units+units,prior.Rounds+(first?1:0),Math.Max(q,prior.Best));  // ↳ Setzt Diary.Picks[key] auf eine neue Instanz mit (F.Day,prior.Units+units,prior.Rounds+…
    }  // ↳ Ende von RecordHarvest
    // Fields are indexed by their 2 m origin. Evaluate the preceding day's
    // canopy before any growth, so membership order cannot change exposure.
    GardenSite Evaluate(Tile t,PlantProfile p,bool roof,Func<int,int,Tile?> neighbour){  // ↳ Definiert Evaluate mit Rückgabetyp GardenSite
        if(!Diary.SiteEffects||roof||!p.Added)return default;  // ↳ Liefert default, falls !Diary.SiteEffects||roof||!p.Added
        bool shadow=false,crowded=false;  // ↳ Legt shadow, crowded vom Typ bool an
        for(int x=-2;x<=2;x++)for(int z=-2;z<=2;z++){  // ↳ Wiederholt den Schritt, solange x<=2
            if(x*x+z*z>5||x==0&&z==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls x*x+z*z>5||x==0&&z==0
            var b=neighbour(x,z);  // ↳ Initialisiert b mit neighbour(x,z)
            if(b==null||b.Crop==""||b.Age==0||b.Density==-2)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b==null||b.Crop==""||b.Age==0||b.Density…
            var other=Atlas.Profiles[b.Crop];  // ↳ Initialisiert other mit Atlas.Profiles[b.Crop]
            // Positive Z is south. Root overlap is a proxy for two dense,
            // adjoining rows using the same rooting band, not nutrient creation.
            if(z==2&&other.Height*b.Age/b.Definition.Days>=p.Height+40)shadow=true;  // ↳ Setzt shadow auf true, falls z==2&&other.Height*b.Age/b.Definition…
            if(t.Density>0&&b.Density>0&&p.Root==other.Root&&t.Age>0)crowded=true;  // ↳ Setzt crowded auf true, falls t.Density>0&&b.Density>0&&p.Root==other…
        }  // ↳ Ende von Zählschleife
        bool sunny=F.Weather=="sun";  // ↳ Initialisiert sunny mit F.Weather=="sun"
        return new(p.Climate=="warm"&&F.Season==3,p.Climate=="kühl"&&F.Season==1&&sunny&&!shadow,  // ↳ Liefert eine neue Instanz mit (p.Climate=="warm"&&F.Season==3,p.Climate=…
            shadow&&!p.Shade&&sunny,crowded&&F.Options.Nutrients,shadow);  // ↳ Übergibt shadow&&!p.Shade&&sunny
    }  // ↳ Ende von Evaluate
    public GardenSite Outlook(Tile t,string key,int density){  // ↳ Definiert Outlook mit Rückgabetyp GardenSite
        var sample=t.Crop==key?t:new Tile{Crop=key,Density=density};  // ↳ Initialisiert sample mit je nach t.Crop==key entweder t oder new Tile{Crop=key…
        return Evaluate(sample,Atlas.Profiles[key],By(t.Id)?.Kind=="glass",(x,z)=>  // ↳ Liefert Evaluate(sample,Atlas.Profiles[key],By(t…
            F.Tiles.FirstOrDefault(b=>b.X==t.X+x&&b.Y==t.Y+z&&By(b.Id)?.Kind!="glass"));  // ↳ Ruft F.Tiles.FirstOrDefault auf
    }  // ↳ Ende von Outlook
    void UpdateGarden(){  // ↳ Definiert die Aktion UpdateGarden
        foreach(var t in F.Tiles)  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Ready&&SeedRipening(t))t.Ripening=Math.Min(2,t.Ripening+1);  // ↳ Hülsen und gekennzeichnete Kürbisfrüchte reifen zwei Nächte für die Saat nach.
        int warnings=0;  // ↳ Initialisiert warnings mit 0
        var stressed=Locations().Where(x=>x.Site.Stress).Select(x=>x.Bed.Id).ToHashSet();  // ↳ Initialisiert stressed mit Locations().Where(x=>x.Site.Stress).Select…
        if(Diary.SiteEffects&&S.Water.Quality is {} q)  // ↳ Führt den Zweig aus, wenn Diary.SiteEffects&&S.Water.Quality is {}…
            foreach(var t in F.Tiles)  // ↳ Verarbeitet jedes t aus F.Tiles
                if(!t.Ready&&WaterValues.CropLimit(t.Crop) is {} limit&&q.SoilEc(t.Id)>limit)stressed.Add(t.Id);  // ↳ Ergänzt t.Id in stressed, falls !t.Ready&&WaterValues.CropLimit(t.Crop)…
        if(stressed.Count>0)foreach(var t in F.Tiles)  // ↳ Führt den Zweig aus, wenn stressed.Count>0
            if(stressed.Contains(t.Id)&&t.Exposure<2&&Game.Wet(t)&&SiteStress(t) is >0 and var days){  // ↳ Führt den Zweig aus, wenn stressed.Contains(t.Id)&&t…
                t.Exposure=Math.Min(2,t.Exposure+days);warnings++;  // ↳ Setzt t.Exposure auf den kleineren Wert aus (2,t.Exposure+days)
            }  // ↳ Ende von Bedingung stressed.Contains(t.Id)&&t…
        StudyNight(stressed);  // ↳ Ruft StudyNight mit stressed auf
        if(warnings>0)F.Log.Events.Add($"Standortstress auf {(warnings==1?"1 Beet":$"{warnings} Beeten")}. Ab zwei belasteten Wachstumstagen sinkt die Güte.");  // ↳ Meldet Standortstress mit passender Einzahl (BP-105.06).
    }  // ↳ Ende von UpdateGarden

    // One spatial index per walk, shared by advice and the daily stress calculation.
    internal IEnumerable<(Tile Bed,GardenSite Site)> Locations(){  // ↳ Definiert Locations mit Rückgabetyp IEnumerable<(Tile Bed,GardenSite Site)>
        if(!Diary.SiteEffects||!F.Tiles.Any(t=>t.Crop!=""&&!t.Ready&&Atlas.Profiles[t.Crop].Added))yield break;  // ↳ Beendet die Folge, falls !Diary.SiteEffects||!F.Tiles.Any(t=>t…
        var roof=S.Sites.Where(s=>s.Kind=="glass").Select(s=>s.Id).ToHashSet();  // ↳ Initialisiert roof mit S.Sites.Where(s=>s.Kind=="glass").Select(s…
        var index=F.Tiles.Where(t=>t.Crop!=""&&!roof.Contains(t.Id)).ToDictionary(t=>(t.X,t.Y));  // ↳ Initialisiert index mit F.Tiles.Where(t=>t.Crop!=""&&!roof…
        foreach(var t in index.Values){  // ↳ Verarbeitet jedes t aus index.Values
            if(t.Ready||!Atlas.Profiles[t.Crop].Added)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Ready||!Atlas.Profiles[t.Crop].Added
            yield return (t,Evaluate(t,Atlas.Profiles[t.Crop],false,(x,z)=>index.GetValueOrDefault((t.X+x,t.Y+z))));  // ↳ Gibt (t,Evaluate(t,Atlas.Profiles[t.Crop],false… als nächsten Wert aus
        }  // ↳ Ende von Schleife über index.Values
    }  // ↳ Ende von Locations

    public static bool SeedCrop(string key)=>key is "pea" or "bean";  // ↳ SeedCrop liefert key is "pea" or "bean"
    internal bool CrossProtected(Tile t)=>SeedCrop(t.Crop)&&PollenOf(t)!=null||FruitSeedBed(t)&&t.RemainingCrop==0;  // ↳ Nur die bestäubte Mutter trägt die Kreuzung, beim Kürbis jede gekennzeichnete Frucht.
    public BedHarvest HarvestInfo(Tile t){  // ↳ Liest Ertrag und Zuchtzustand beim Aufruf erneut, auch nach Abbruch und Laden.
        int units=Game.HarvestUnits(t),nights=NightsToRipe(t)+(SeedRipening(t)?2-t.Ripening:0);  // ↳ Die beiden Saatnächte beginnen erst nach der Erntereife.
        if(!CrossProtected(t))return new(units,false,nights,t.Crop==""?"Hier wächst nichts.":t.Ready?"":Unripe(t));  // ↳ Handelsware und unbestäubte Pflanzen erfordern keine Freigabe.
        string when=nights>1?$"Saatreife frühestens in {nights} Nächten.":nights==1?"Noch eine Nacht bis zur Saatreife.":  // ↳ Wachstum vor der Frischernte kann sich verzögern.
            CanSaveSeed(t) is {Ok:false} block?block.Message:"Jetzt Saat gewinnen.";  // ↳ Neben dem Saatlager kann auch das Zuchtbuch die Gewinnung sperren.
        return new(units,true,nights,$"Kreuzung auf Beet {t.Id} schützen. {when}");  // ↳ Benennt die konkrete Mutterpflanze bei mehreren parallelen Kreuzungen.
    }  // ↳ Ende der Ernteauskunft.
    StartStep? CrossStep(){  // ↳ Weist erst nach den freien Beeten auf die eigene Saat hin.
        if(Busy||InHand>0)return null;  // ↳ Laufende Arbeiten und Rücktransport behalten Vorrang.
        Tile? dam=null;StartStep? blocked=null;  // ↳ Eine zweite, auswählbare Mutter soll trotz eines vollen Saatlagers der ersten Kultur erreichbar sein.
        foreach(var t in F.Tiles){  // ↳ Bei gleicher Reife bleibt die Reihenfolge der Beete erhalten.
            if(!CrossProtected(t)||!AwaitingHarvest(t))continue;  // ↳ Vorgemerkte oder vergebene Arbeiten bleiben unangetastet.
            if(t.Ripening<2){  // ↳ Die letzte Nacht bleibt sichtbar, wenn noch keine Mutter saatbereit ist.
                if(dam==null||t.Ripening>dam.Ripening)dam=t;  // ↳ Die am weitesten gereifte Kreuzung steht zuerst an.
                continue;  // ↳ Vor der Saatreife wird keine Wahl angeboten.
            }  // ↳ Ende der Wartezeitprüfung.
            var choice=CanSaveSeed(t);  // ↳ Dieselbe Prüfung wie beim ausdrücklichen Saatauftrag liefert den genauen Sperrgrund.
            if(choice.Ok)return new(StartStage.Grow,"inspect",$"Saatreife auf Beet {t.Id}","Jetzt Saat gewinnen. Die Frischernte würde die Kreuzung aufgeben.",t.Id);  // ↳ Nur zum Beet führen, die Nutzung bleibt offen.
            blocked??=new(StartStage.Grow,"",$"Saatgewinnung auf Beet {t.Id} gesperrt",choice.Message,t.Id);  // ↳ Keine weitere Nacht empfehlen, wenn Platz fehlt.
        }  // ↳ Alle noch verfügbaren Kreuzungen sind berücksichtigt.
        return blocked??(dam==null?null:new StartStep(StartStage.Grow,"","Kreuzung für Saat stehen lassen",HarvestInfo(dam).Reason,dam.Id));  // ↳ Erst wenn keine Kreuzung ausgereift ist, bleiben Reifenächte abzuwarten.
    }  // ↳ Ende des Zuchthinweises.
    internal bool SeedReady(Tile t)=>t.RemainingCrop==0&&SeedRipening(t)&&t.Ready&&t.Ripening==2&&F.Seeds[t.Crop]<100_000_000;  // ↳ Gilt für Hülsen und für Kürbis mit gekennzeichneter Frucht.
    // The seed carrier gives as many portions as it would have borne units.
    // Each run is one family: a new line, or more seed of a line that breeds true.
    void ClearPlant(Tile t){  // ↳ Räumt das Beet beim Umbruch und bei der Saatguternte.
        Game.Vacate(t);  // ↳ Ein geräumter Kreuzblütler mit langer Standzeit beginnt die Kohlpause neu (BP-040.05).
        t.SpotCount=0;  // ↳ Räumt beim Umbruch und bei der Saatguternte auch die frühere Punktanzahl ab.
        t.Last=t.Crop;t.Crop="";t.RemainingCrop=t.PickedCrop=0;t.Round=t.Age=t.Density=t.Ripening=t.Exposure=t.Care=0;  // ↳ Setzt t.Last auf t.Crop
        t.Water=t.Feed=t.Weed=t.Soil.Deficit=false;  // ↳ Setzt t.Water auf t.Feed=t.Weed=t.Soil.Deficit=false
        climate=null;  // ↳ Auch ein Beet, das nachts eingeht, wirft danach keinen Schatten mehr (BP-046.01).
    }  // ↳ Ende von ClearPlant

    Result TakeSeed(Tile t){  // ↳ Definiert TakeSeed mit Rückgabetyp Result
        if(!SeedReady(t))return No("Kein ausgereiftes Saatgut.");  // ↳ Meldet die Ablehnung „Kein ausgereiftes Saatgut.“, falls !SeedReady(t)
        if(FruitSeedBed(t))return OpenFruits(t);  // ↳ Kürbis gibt je gekennzeichneter Frucht einen eigenen Posten (BP-038.20).
        if(!BookRoom(true))return No(BookFull);  // ↳ Ruft No mit BookFull auf, falls !BookRoom(true)
        string key=t.Crop;  // ↳ Initialisiert key mit t.Crop
        int portions=Math.Min(SeedPortions(t),100_000_000-F.Seeds[key]);  // ↳ Initialisiert portions mit den kleineren Wert aus (SeedPortions(t),100_000_000-F.Seeds[key])
        var choice=Selecting(t);  // ↳ Initialisiert choice mit Selecting(t)
        int pool=SelectionPool;  // ↳ Initialisiert pool mit SelectionPool
        SeedTrialEnds(t);  // ↳ Ein laufender Beetvergleich endet ohne Frischergebnis.
        int mother=History(t)?.Line??0;  // ↳ Initialisiert mother mit History(t)?.Line oder ersatzweise 0
        var line=Progeny(t,pool,out bool fresh);  // ↳ Initialisiert line mit Progeny(t,pool,out bool fresh)
        int grade=RememberSeed(t);  // ↳ Initialisiert grade mit RememberSeed(t)
        F.Seeds[key]+=portions;  // ↳ Ergänzt F.Seeds[key] um portions
        SeedIn(line,portions,grade,t);  // ↳ Ruft SeedIn auf
        Diary.OwnSeeds[key]=Diary.OwnSeeds.GetValueOrDefault(key)+portions;  // ↳ Setzt Diary.OwnSeeds[key] auf Diary.OwnSeeds.GetValueOrDefault(key)…
        Note(fresh?BreedingEvent.Line:BreedingEvent.Seed,line.Id,t.Id,portions);  // ↳ Ruft Note auf
        if(fresh&&line.Mutant){  // ↳ Führt den Zweig aus, wenn fresh&&line.Mutant
            Note(BreedingEvent.Mutation,line.Id);  // ↳ Ruft Note auf
            AddNotice($"{StrainTitle(line)} · spontane Mutation im Saatgut. Merkmale in der Saatgutbank prüfen.",BulletinKind.Harvest,t.Id,"breeding");  // ↳ Ruft AddNotice auf
        }  // ↳ Ende von Bedingung fresh&&line.Mutant
        ClearPlant(t);  // ↳ Ruft ClearPlant mit t auf
        Revision++;  // ↳ Erhöht Revision um eins
        string family=fresh?$"Neue {StrainName(line)} aus {(line.Crossbred?"Kreuzung":"Selbstung")}"+  // ↳ Initialisiert family mit je nach fresh entweder $"Neue {StrainNam… oder line.Id=…
            (choice is {} chosen?$", Auslese {TraitShort(chosen)} unter {pool} Nachkommen":"")+$" · {Brief(line)}":  // ↳ Ergänzt den Wert für family
            line.Id==mother?$"Sortenecht nachgezogen · {StrainName(line)}":$"Weitere Saat für {StrainName(line)}";  // ↳ Verknüpft die Teilausdrücke mit ==
        return Yes($"{Content.Goods[key].Name} · {Portions(portions)} gewonnen, Beet geräumt. {family}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von TakeSeed
    // Saat statt Ernte beendet einen laufenden Beetvergleich ohne Frischergebnis.
    void SeedTrialEnds(Tile t){  // ↳ Gemeinsam für Hülsen und geöffnete Kürbisfrüchte.
        if(Diary.Trials?.OpenAt(t.Id) is not {} trial)return;  // ↳ Ohne laufenden Vergleich ändert sich nichts.
        EndTrial(trial.Number);  // ↳ Ruft EndTrial mit trial.Number auf
        AddNotice("Saatgut statt Ernte · Vergleich ohne Frischergebnis archiviert.",BulletinKind.Harvest,t.Id,"trial");  // ↳ Ruft AddNotice auf
    }  // ↳ Ende von SeedTrialEnds
}  // ↳ Ende von Valley
