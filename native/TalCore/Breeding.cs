using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;

namespace Tal;

// Heritable traits travel with the seed. Care, spacing and the harvest grade
// stay on the bed, the plant history and the lot: breeding never rewrites them.
public enum Trait { Yield, Taste, Pace, Hardiness }

// Ten independent loci with two bits each: the number of favourable or
// dominant alleles (0, 1, 2). Two loci add up to one trait level from 0 to 4,
// the last two loci are visible Mendelian markers. One heterozygous locus
// segregates in the offspring, a homozygous one breeds true.
public static class Genome
{
    public const int Loci=10,TraitLoci=8,MutationOdds=24;
    public static readonly string[] Traits=["Ertrag","Geschmack","Wuchstempo","Widerstandskraft"];
    public static int At(int genes,int locus)=>(genes>>(2*locus))&3;
    public static int With(int genes,int locus,int alleles)=>(genes&~(3<<(2*locus)))|(alleles<<(2*locus));
    public static bool Valid(int genes){
        if(genes<0||genes>=1<<(2*Loci))return false;
        for(int i=0;i<Loci;i++)if(At(genes,i)==3)return false;
        return true;
    }
    public static int Score(int genes,Trait trait)=>At(genes,2*(int)trait)+At(genes,2*(int)trait+1);
    public static int Stability(int genes){
        int stable=0;
        for(int i=0;i<Loci;i++)if(At(genes,i)!=1)stable++;
        return stable*100/Loci;
    }
    public static bool Recessive(int genes,int marker)=>At(genes,TraitLoci+marker)==0;
    public static bool Carrier(int genes,int marker)=>At(genes,TraitLoci+marker)==1;
    // A look or a top level that trade seed never shows. Stability is a separate value.
    public static int Rarity(int genes,bool mutant){
        int points=mutant?1:0,top=0;
        for(int m=0;m<Loci-TraitLoci;m++)if(Recessive(genes,m))points++;
        foreach(var trait in Enum.GetValues<Trait>())if(Score(genes,trait)==4)top++;
        if(top>0)points++;
        if(top>2)points++;
        return Math.Min(3,points);
    }
    public static (string Part,string Common,string Rare) Marker(string crop,int marker)=>(crop,marker) switch{
        ("pea",0)=>("Blüte","violett","weiß"),
        ("pea",_)=>("Hülse","grün","gelb"),
        (_,0)=>("Hülse","grün","wachsgelb"),
        _=>("Korn","dunkel","weiß")
    };
    public static string Look(string crop,int genes,int marker){
        var (part,common,rare)=Marker(crop,marker);
        return part+" "+(Recessive(genes,marker)?rare:common);
    }
    public static string Level(int score)=>score switch{0=>"sehr gering",1=>"gering",2=>"mittel",3=>"hoch",_=>"sehr hoch"};
    public static string Effect(Trait trait,int score)=>trait switch{
        Trait.Yield=>score switch{4=>"+1 Stück bei jeder Ernte",3=>"+1 Stück bei der ersten Ernte",1=>"−1 Stück bei der Nachernte",0=>"−1 Stück bei jeder Ernte",_=>"Ertrag wie Handelssaat"},
        Trait.Taste=>score switch{4=>"Ausgezeichnet · +10 % auf der Dorfrunde",3=>"Fein · +5 % auf der Dorfrunde",1=>"Flach · −5 % auf der Dorfrunde",0=>"Fade · −10 % auf der Dorfrunde",_=>"Geschmack wie Handelssaat"},
        Trait.Pace=>score switch{4=>"Reift einen Tag früher, auch beim Nachwachsen",3=>"Reift einen Tag früher",1=>"Reift eine Nacht später",0=>"Reift eine Nacht später, auch beim Nachwachsen",_=>"Reifezeit wie Handelssaat"},
        _=>score switch{4=>"Belastung −30 %, hält zwei Nächte länger stand",3=>"Belastung −15 %, hält eine Nacht länger stand",
            1=>"Belastung +15 %",0=>"Belastung +30 %, gibt eine Nacht früher nach",_=>"Belastbar wie Handelssaat"}
    };
    // Harvest units against the spacing forecast. Even rounds are first cuts.
    public static int YieldShift(int score,int round)=>score switch{4=>1,3=>round%2==0?1:0,1=>round%2==1?-1:0,0=>-1,_=>0};
    // One day ahead (+1) or one night more (−1). First growth and regrowth differ on purpose.
    public static int Head(int pace,bool regrowth)=>regrowth?(pace==4?1:pace==0?-1:0):(pace>=3?1:pace<=1?-1:0);
    public static int Burden(int burden,int hardiness)=>(burden*(100+15*(2-hardiness))+50)/100;
    public static int Spare(int hardiness)=>Math.Max(0,hardiness-2);
    // Stress nights of a weather chain a line shrugs off before they count. Tender lines suffer one night early.
    public static int Tolerance(int hardiness)=>hardiness==0?-1:Spare(hardiness);
    // Hardy lines stand firmer in the wind: 4 % per night of tolerance on the gusts that lay or break the shoots.
    public static float Firmness(int hardiness)=>1+.04f*Tolerance(hardiness);
    // Share of the door price for taste, agreed with Economy (BP-038.09): 5 % per step from the trade standard.
    public static int TasteShift(int taste)=>5*(taste-2);

    static ulong Mix(ulong x){
        unchecked{
            x+=0x9E3779B97F4A7C15UL;
            x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;
            x=(x^(x>>27))*0x94D049BB133111EBUL;
            return x^(x>>31);
        }
    }
    // string.GetHashCode differs per process. Saves need the same draw everywhere.
    static ulong Text(string key){
        unchecked{
            ulong hash=14695981039346656037UL;
            foreach(char c in key){hash^=c;hash*=1099511628211UL;}
            return hash;
        }
    }
    // Trade seed is a hybrid: every trait at the middle level, but mixed at
    // each trait locus. It hides the first rare look and, in half of the
    // worlds, the second one too.
    public static int Founder(uint seed,string crop){
        int genes=0;
        for(int i=0;i<=TraitLoci;i++)genes=With(genes,i,1);
        return With(genes,TraitLoci+1,(Mix(seed^Text(crop))&1)==0?2:1);
    }
    // Lowest and highest level a child of these parents can show without a mutation.
    public static (int Low,int High) Range(int dam,int sire,Trait trait){
        int low=0,high=0;
        for(int i=2*(int)trait;i<2*(int)trait+2;i++){
            int a=At(dam,i),b=At(sire,i);
            low+=(a==2?1:0)+(b==2?1:0);high+=(a==0?0:1)+(b==0?0:1);
        }
        return (low,high);
    }
    static int Gamete(int alleles,bool pick)=>alleles==2?1:alleles==0?0:pick?1:0;
    // Same parents, same world and same brood number always give the same
    // child. Reloading before saving seed cannot reroll a family.
    public static (int Genes,bool Mutant) Offspring(uint seed,string crop,int dam,int sire,int brood){
        ulong draw=Mix(Mix(Mix(seed^Text(crop))^((ulong)(uint)dam<<24)^(uint)sire)^(uint)brood);
        int child=0;
        for(int i=0;i<Loci;i++)
            child=With(child,i,Gamete(At(dam,i),(draw>>(2*i)&1)!=0)+Gamete(At(sire,i),(draw>>(2*i+1)&1)!=0));
        ulong chance=Mix(draw^0xA5A5A5A5UL);
        if(chance%MutationOdds!=0)return (child,false);
        int locus=(int)((chance>>8)%Loci),old=At(child,locus);
        return (With(child,locus,old!=1?1:(chance>>20&1)==0?0:2),true);
    }
    // Selection keeps the best of three children for one trait, of four from the rank Geschätzter Hof
    // and of five from Musterhof (BP-038.10). The first one is the child an unselected harvest gives,
    // and a wider choice only adds candidates, so selection never does worse on its trait. Ties keep
    // the earlier. The others use brood numbers far above any real brood and stay just as reproducible.
    public const int Choice=3;
    public static readonly int[] Pools=[3,3,4,4,5,5,5];
    public static int PoolAt(int rank)=>Pools[Math.Clamp(rank,0,Pools.Length-1)];
    public static (int Genes,bool Mutant) Selected(uint seed,string crop,int dam,int sire,int brood,Trait trait,int choice=Choice){
        var best=Offspring(seed,crop,dam,sire,brood);
        for(int k=1;k<choice;k++){
            var other=Offspring(seed,crop,dam,sire,brood|k<<24);
            if(Score(other.Genes,trait)>Score(best.Genes,trait))best=other;
        }
        return best;
    }
}

// One line of the breeding book and at the same time its seed lot.
public sealed class Strain
{
    public int Id;
    public string Crop="";
    public int Genes,Generation,Filial,Born;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Dam,Sire,Bed,Last;
    // Seeds in stock, the sum of their vitality grades and lifetime counts.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Seeds,Grade,Saved,Sown,Picked;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Name;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int NamedOn;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Founder,Mutant;
    // The trait this line was selected on when its seed was saved, as trait number + 1. 0 without selection.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Selected;
    public int Score(Trait trait)=>Genome.Score(Genes,trait);
    [JsonIgnore] public int Stability=>Genome.Stability(Genes);
    [JsonIgnore] public int Rarity=>Genome.Rarity(Genes,Mutant);
    [JsonIgnore] public bool Trade=>Founder||Id==0;
    [JsonIgnore] public bool Crossbred=>Sire>0;
    // Vitality of the stored seed. A state of the lot, never inherited.
    [JsonIgnore] public int SeedGrade=>Seeds==0?1:Math.Clamp((Grade+Seeds/2)/Seeds,0,2);
}

public enum BreedingEvent { Line=1, Seed, Cross, Name, Mutation, Trial, Discard }
public sealed record BreedingEntry(int Day,BreedingEvent Kind,int Line,int Other=0,int Count=0);
// What a variety trial measured, packed into the count of its log entry: pieces, grade
// and nights to ripeness, the line's own values first, then those of the other bed.
public readonly record struct TrialMark(int Units,int Rival,int Grade,int RivalGrade,int Ripe,int RivalRipe)
{
    public int Code=>Units|Rival<<6|Grade<<12|RivalGrade<<14|Ripe<<16|RivalRipe<<22;
    public static TrialMark Of(int code)=>new(code&63,code>>6&63,code>>12&3,code>>14&3,code>>16&63,code>>22&63);
    public static TrialMark Of(TrialRow own,TrialRow rival)=>new(Math.Min(63,own.Harvest!.Units),Math.Min(63,rival.Harvest!.Units),
        own.Harvest.Grade,rival.Harvest.Grade,Math.Clamp(own.Ripe,0,63),Math.Clamp(rival.Ripe,0,63));
    internal static bool Valid(int code)=>code>>28==0&&Of(code) is {Units:>0,Rival:>0,Grade:<=2,RivalGrade:<=2};
}

public sealed class SeedBank
{
    public const int Room=240,Tidy=120,History=80,NameLength=28,NameStability=80,Ancestors=3;
    public int Next=1;
    public List<Strain> Lines=[];
    // Chosen seed lot per crop. No entry means: trade seed first, then own lots.
    public Dictionary<string,int> Sow=[];
    // Families already drawn per pair of parents, keyed "mother:father", father 0 for selfing.
    public Dictionary<string,int> Broods=[];
    public List<BreedingEntry> Log=[];
    // Lifetime counts. They never fall, not even when old lines leave the book.
    public int Bred,Crossed,Named,Stable,Top,Rare,Mutations;
    // Finished variety trials. Absent in books written before trials knew the seed of their beds.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Trials;
    // Trait each crop is selected on when its seed is saved, as trait number + 1. Absent without selection.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Select;

    internal static string Pair(int dam,int sire)=>$"{dam}:{sire}";
    static bool Pair(string key,out int dam,out int sire){
        dam=sire=0;
        int cut=key.IndexOf(':');
        return cut>0&&int.TryParse(key.AsSpan(0,cut),out dam)&&int.TryParse(key.AsSpan(cut+1),out sire)&&key==Pair(dam,sire);
    }
    internal bool Valid(State s){
        var f=s.Farm;
        if(Next<1||Lines==null||Sow==null||Broods==null||Log==null||Lines.Count>Room||Lines.Count>=Next||Log.Count>History||
            Bred<0||Crossed<0||Named<0||Stable<0||Top<0||Rare<0||Mutations<0||Trials<0)return false;
        var known=new Dictionary<int,Strain>();
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var stock=new Dictionary<string,int>();
        int last=0;
        foreach(var l in Lines){
            if(l==null||l.Id<=last||l.Id>=Next||l.Crop==null||!Valley.SeedCrop(l.Crop)||!Genome.Valid(l.Genes)||
                l.Born<1||l.Born>f.Day||l.Last<0||l.Last>f.Day||l.Last!=0&&l.Last<l.Born||l.Bed<0||l.Bed>=f.Next||
                l.Seeds<0||l.Seeds>100_000_000||l.Grade<0||l.Grade>2*l.Seeds||l.Saved<l.Seeds||l.Sown<0||l.Picked<0||
                l.Dam<0||l.Dam>=l.Id||l.Sire<0||l.Sire>=l.Id||l.Sire!=0&&l.Sire==l.Dam||l.Selected is <0 or >Genome.TraitLoci/2)return false;
            if(l.Founder){
                if(l.Dam!=0||l.Sire!=0||l.Generation!=0||l.Filial!=1||l.Seeds!=0||l.Saved!=0||l.Name!=null||l.Mutant||l.Bed!=0||l.Selected!=0||
                    l.Genes!=Genome.Founder(s.Seed,l.Crop)||known.Values.Any(o=>o.Founder&&o.Crop==l.Crop))return false;
            }else if(l.Dam==0||l.Generation<1||l.Generation>=l.Id||l.Filial<1||l.Filial>l.Generation+1||l.Crossbred&&l.Filial!=1||
                l.Saved<1||l.Last==0||known.TryGetValue(l.Dam,out var dam)&&dam.Crop!=l.Crop||
                known.TryGetValue(l.Sire,out var sire)&&sire.Crop!=l.Crop)return false;
            if(l.Name==null?l.NamedOn!=0:l.NamedOn<l.Born||l.NamedOn>f.Day||l.Name!=Valley.CleanName(l.Name)||l.Name.Length<2||
                l.Stability<NameStability||!names.Add(l.Name))return false;
            known.Add(l.Id,l);last=l.Id;
            stock[l.Crop]=stock.GetValueOrDefault(l.Crop)+l.Seeds;
        }
        if(stock.Any(x=>x.Value>f.Seeds[x.Key])||
            Bred<Lines.Count(l=>!l.Founder)||Named<names.Count||Top<Lines.Select(l=>l.Generation).DefaultIfEmpty().Max()||
            Mutations<Lines.Count(l=>l.Mutant)||Stable>Bred||Rare>Bred||Named>Bred||Mutations>Bred)return false;
        if(Sow.Any(x=>x.Key==null||!known.TryGetValue(x.Value,out var line)||line.Founder||line.Crop!=x.Key))return false;
        if(Select!=null&&(Select.Count==0||Select.Any(x=>x.Key==null||!Valley.SeedCrop(x.Key)||x.Value is <1 or >Genome.TraitLoci/2)))return false;
        foreach(var (key,count) in Broods)
            if(key==null||count<1||count>1_000_000||!Pair(key,out int dam,out int sire)||!known.ContainsKey(dam)||
                sire!=0&&(sire==dam||!known.ContainsKey(sire)))return false;
        int day=1;
        foreach(var e in Log){
            if(e==null||e.Day<day||e.Day>f.Day||!Enum.IsDefined(e.Kind)||e.Line<1||e.Line>=Next||e.Other<0||e.Count<0)return false;
            if(e.Kind==BreedingEvent.Trial&&(e.Other>=Next||e.Other==e.Line||!TrialMark.Valid(e.Count)))return false;
            day=e.Day;
        }
        // Each finished trial leaves at most one note per bed.
        if(Log.Count(e=>e.Kind==BreedingEvent.Trial)>2L*Trials)return false;
        foreach(var lot in s.Lots)
            if(lot.Line!=0&&(!known.TryGetValue(lot.Line,out var line)||line.Crop!=lot.K||line.Founder))return false;
        foreach(var r in s.Diary?.Nature?.Beds.Values.AsEnumerable()??[]){
            if(r==null)return false;
            if(r.Line!=0&&(!known.TryGetValue(r.Line,out var line)||line.Crop!=r.Crop||line.Founder))return false;
            if(r.Sire!=0&&(!known.TryGetValue(r.Sire,out var sire)||sire.Crop!=r.Crop||
                sire.Id==(r.Line!=0?r.Line:Lines.Find(l=>l.Founder&&l.Crop==r.Crop)?.Id??0)))return false;
        }
        return true;
    }
    // Saves without a breeding book may not carry any reference to one.
    internal static bool Unused(State s)=>s.Lots.All(l=>l.Line==0)&&
        (s.Diary?.Nature?.Beds.Values.All(r=>r is {Line:0,Sire:0})??true);
}

public sealed record VarietyTraits(int Line,string Crop,string Name,int Generation,int Yield,int Taste,int Pace,int Hardiness,
    int Stability,int Rarity,bool Named,bool Own)
{
    public int TasteScore=>Taste*25;
    // Neutral input for pricing: taste around the trade standard plus one step for a real rarity.
    public int Appeal=>Math.Clamp(Taste-2+(Rarity>=2?1:0),-2,3);
}
public sealed record SeedSource(bool Ok,int Line,string Name,int Free,string Reason);
public sealed record Ancestor(int Depth,string Role,int Id,Strain? Line);
public sealed record BreedingTally(int Lines,int Crosses,int Named,int Stable,int TopGeneration,int Rare,int Mutations,int Trials=0);
public sealed record BreedingNote(int Day,BreedingEvent Kind,int Line,string Crop,string Name,string Text);

public sealed partial class Valley
{
    internal const string BookFull="Das Zuchtbuch ist voll. Säe ältere Saatposten aus, damit Linien frei werden.";
    Dictionary<int,Strain>? strains;
    SeedBank Seedbook()=>Diary.Bank??=new();

    public Strain? Line(int id){
        if(id<=0||Diary.Bank is not {} bank)return null;
        if(strains==null||strains.Count!=bank.Lines.Count)strains=bank.Lines.ToDictionary(l=>l.Id);
        return strains.GetValueOrDefault(id);
    }
    // Own lines, newest first. Trade seed is not a line of the farm.
    public IEnumerable<Strain> SeedLines(string? crop=null)=>
        (Diary.Bank?.Lines??[]).Where(l=>!l.Founder&&(crop==null||l.Crop==crop)).OrderByDescending(l=>l.Id);
    // Reading never registers the hybrid. Only seed saving and crossing do.
    public Strain TradeSeed(string crop)=>Diary.Bank?.Lines.Find(l=>l.Founder&&l.Crop==crop)??
        new(){Crop=crop,Genes=Genome.Founder(S.Seed,crop),Founder=true,Filial=1,Born=1};
    Strain Founder(string crop){
        var bank=Seedbook();
        if(bank.Lines.Find(l=>l.Founder&&l.Crop==crop) is {} known)return known;
        var line=new Strain{Id=bank.Next++,Crop=crop,Genes=Genome.Founder(S.Seed,crop),Founder=true,Filial=1,Born=F.Day};
        bank.Lines.Add(line);strains=null;
        return line;
    }
    Strain? Bred(Tile t)=>History(t) is {Line:>0} r?Line(r.Line):null;
    public Strain StrainOf(Tile t)=>Bred(t)??TradeSeed(t.Crop);
    // Seed line of a stand by number. 0 is trade seed, also for crops without own lines.
    public int LineOf(Tile t)=>History(t)?.Line??0;
    public Strain? PollenOf(Tile t)=>History(t) is {Sire:>0} r?Line(r.Sire):null;
    public string StrainName(Strain line)=>line.Name!=null?$"„{line.Name}“":line.Trade?"Handelssaat":$"Linie {line.Id}";
    public string StrainName(int id)=>Line(id) is {} line?StrainName(line):id==0?"Handelssaat":$"Linie {id}";
    public string StrainTitle(Strain line)=>Content.Goods[line.Crop].Name+" "+StrainName(line);
    public static string Standing(Strain line)=>line.Trade?"Hybridsaat aus dem Handel":
        line.Name!=null?line.Stability==100?"Samenfeste Hofsorte":"Hofsorte":
        line.Stability==100?"Samenfeste Linie":line.Stability>=SeedBank.NameStability?"Stabile Linie":"Zuchtlinie";
    public static string RarityName(int rarity)=>rarity switch{0=>"Verbreitet",1=>"Besonders",2=>"Selten",_=>"Rarität"};
    public static string Brief(Strain line)=>string.Join(" · ",Enum.GetValues<Trait>().Select(t=>
        $"{(t==Trait.Hardiness?"Widerstand":Genome.Traits[(int)t])} {line.Score(t)+1}"))+" von 5";
    public string Origin(Strain line)=>line.Trade?"Aus dem Handel. Hybridsaat: Der Nachbau spaltet in den Merkmalen auf.":
        (line.Crossbred?$"Kreuzung · Mutter {StrainName(line.Dam)} × Vater {StrainName(line.Sire)}":$"Selbstung · Mutter {StrainName(line.Dam)}")+
        $" · entstanden an Tag {line.Born} auf Beet {line.Bed}"+(line.Last>line.Born?$" · zuletzt gewonnen an Tag {line.Last}":"");

    public VarietyTraits? TraitsOf(int line)=>Line(line) is {} strain?Describe(strain):null;
    // Trade standard for line 0 and for crops without breeding. Never null for a bed crop.
    public VarietyTraits TraitsOf(string crop,int line=0)=>Line(line) is {} strain&&strain.Crop==crop?Describe(strain):
        SeedCrop(crop)?Describe(TradeSeed(crop)):new(0,crop,"Handelssaat",0,2,2,2,2,0,0,false,false);
    public VarietyTraits? TraitsOf(Lot lot)=>Content.Crop(lot.K)?TraitsOf(lot.K,lot.Line):null;
    // Taste on the door round: only own lines of the lot's crop, trade seed and other produce stay neutral.
    // The door price adds it to the household premium and rounds once per piece (Freight.PriceAtDoor).
    public int TastePercent(Lot lot)=>lot.Line>0&&Line(lot.Line) is {Trade:false} strain&&strain.Crop==lot.K?
        Genome.TasteShift(strain.Score(Trait.Taste)):0;
    VarietyTraits Describe(Strain l)=>new(l.Trade?0:l.Id,l.Crop,StrainName(l),l.Generation,l.Score(Trait.Yield),l.Score(Trait.Taste),
        l.Score(Trait.Pace),l.Score(Trait.Hardiness),l.Stability,l.Rarity,l.Name!=null,!l.Trade);

    public BreedingTally BreedingRecord()=>Diary.Bank is {} b?new(b.Bred,b.Crossed,b.Named,b.Stable,b.Top,b.Rare,b.Mutations,b.Trials):new(0,0,0,0,0,0,0);
    public IReadOnlyList<BreedingNote> BreedingLog(int line=0){
        var notes=new List<BreedingNote>();
        foreach(var e in Diary.Bank?.Log??[]){
            if(line!=0&&e.Line!=line&&!(e.Kind==BreedingEvent.Cross&&e.Other==line))continue;
            var strain=Line(e.Line);
            string text=e.Kind switch{
                BreedingEvent.Line=>(strain is {Selected:>0} chosen?$"Neue Linie (Auslese {TraitShort((Trait)(chosen.Selected-1))})":
                    $"Neue Linie aus {(strain is {Crossbred:true}?"Kreuzung":"Selbstung")}")+$" · {Portions(e.Count)} von Beet {e.Other}",
                BreedingEvent.Seed=>$"{Portions(e.Count)} sortenecht nachgezogen · Beet {e.Other}",
                BreedingEvent.Cross=>$"Blüten mit Pollen von {StrainName(e.Other)} bestäubt · Beet {e.Count}",
                BreedingEvent.Name=>"Als Hofsorte benannt",
                BreedingEvent.Trial=>TrialText(StrainName(e.Other),TrialMark.Of(e.Count)),
                BreedingEvent.Discard=>$"{Portions(e.Count)} verworfen",
                _=>"Spontane Mutation entdeckt"
            };
            notes.Add(new(e.Day,e.Kind,e.Line,strain?.Crop??"",StrainName(e.Line),text));
        }
        return notes;
    }
    static string Portions(int n)=>n==1?"1 Saatportion":$"{n} Saatportionen";
    // One line for the breeding book: only what the line did differently from the other bed.
    static string TrialText(string rival,TrialMark m){
        var parts=new List<string>();
        int units=m.Units-m.Rival,grade=m.Grade-m.RivalGrade,nights=m.Ripe-m.RivalRipe;
        if(units!=0)parts.Add($"{(units>0?"+":"−")}{Math.Abs(units)} Stück");
        if(grade!=0)parts.Add(grade>0?"bessere Güte":"geringere Güte");
        if(m.Ripe>0&&m.RivalRipe>0&&nights!=0)parts.Add($"{Math.Abs(nights)} {(Math.Abs(nights)==1?"Nacht":"Nächte")} {(nights<0?"früher":"später")} reif");
        return $"Versuch gegen {rival}: "+(parts.Count==0?"kein Unterschied":string.Join(", ",parts));
    }

    // Mother first, then the father of a cross. Older ancestors may have left the book.
    public IReadOnlyList<Ancestor> Pedigree(int id,int depth=SeedBank.Ancestors){
        var rows=new List<Ancestor>();
        void Walk(int line,int level,string role){
            var strain=Line(line);
            rows.Add(new(level,role,line,strain));
            if(strain==null||level>=depth)return;
            if(strain.Dam>0)Walk(strain.Dam,level+1,strain.Crossbred?"Mutter":"Mutter (Selbstung)");
            if(strain.Sire>0)Walk(strain.Sire,level+1,"Vater");
        }
        Walk(id,0,"Linie");
        return rows;
    }

    // ---- Seed lots ----------------------------------------------------
    public int OwnSeed(string crop)=>Diary.Bank?.Lines.Where(l=>l.Crop==crop).Sum(l=>l.Seeds)??0;
    public int TradeStock(string crop)=>F.Seeds[crop]-OwnSeed(crop);
    static int Queued(IEnumerable<TaskOrder> jobs,string crop,int line)=>jobs.Where(j=>j.Tool=="sow"&&j.K==crop&&j.Line==line).Sum(j=>j.SeedCost);
    public int FreeOf(string crop,int line)=>FreeOf(crop,line,Player.Jobs);
    // Sowings handed to the staff keep their seed as well.
    int FreeOf(string crop,int line,List<TaskOrder> jobs)=>SeedStock(crop,line)-Queued(jobs.Concat(StaffSowing),crop,line);
    int SeedStock(string crop,int line)=>line==0?TradeStock(crop):Line(line) is {} strain&&strain.Crop==crop?strain.Seeds:0;
    public int ChosenSeed(string crop)=>Diary.Bank?.Sow.GetValueOrDefault(crop)??0;
    public SeedSource SeedPlan(string crop,int density)=>
        Source(crop,Planting.For(Content.Goods[crop],density).Portions,Player.Jobs);
    // One bed takes its seed from one lot. A chosen lot is never replaced silently.
    SeedSource Source(string crop,int portions,List<TaskOrder> jobs){
        int choice=ChosenSeed(crop);
        if(choice!=0){
            int left=FreeOf(crop,choice,jobs);
            string name=StrainName(choice);
            return left>=portions?new(true,choice,name,left,""):new(false,choice,name,left,
                $"Von {name} {(left==1?"ist nur noch 1 Portion":$"sind nur noch {left} Portionen")} frei. In der Saatgutbank eine andere Saat wählen.");
        }
        int trade=FreeOf(crop,0,jobs);
        if(trade>=portions)return new(true,0,"Handelssaat",trade,"");
        foreach(var line in (Diary.Bank?.Lines??[]).Where(l=>l.Crop==crop&&l.Seeds>0)){
            int left=FreeOf(crop,line.Id,jobs);
            if(left>=portions)return new(true,line.Id,StrainName(line),left,"");
        }
        return new(false,0,"Handelssaat",trade,"Die freien Portionen liegen in verschiedenen Saatposten. Ein Beet braucht Saat aus einem Posten.");
    }
    public Result ChooseSeed(string crop,int line){
        if(!Content.Crop(crop))return No("Keine Beetkultur.");
        string name=Content.Goods[crop].Name;
        if(line==0){
            if(Diary.Bank?.Sow.Remove(crop)==true)Revision++;
            return Yes($"{name} · Aussaat nach Vorrat: zuerst Handelssaat, dann eigene Saatposten.");
        }
        if(Line(line) is not {Founder:false} strain||strain.Crop!=crop)return No("Diese Linie steht nicht im Zuchtbuch.");
        if(strain.Seeds==0)return No($"Von {StrainName(strain)} liegt keine Saat in der Saatgutbank.");
        Seedbook().Sow[crop]=line;Revision++;
        return Yes($"{name} · nächste Aussaat mit {StrainName(strain)} ({Portions(strain.Seeds)}).");
    }
    // Throwing away own seed: only the portions no planned sowing holds. The line stays in the book
    // with its counters and history. Betriebsrechnung: the seed value leaves the stock as a loss.
    public Result CanDiscardSeed(int line){
        if(Line(line) is not {Founder:false} strain)return No("Verwerfen lassen sich nur eigene Saatposten, keine Handelssaat.");
        if(strain.Seeds==0)return No($"Von {StrainName(strain)} liegt keine Saat in der Saatgutbank.");
        int free=FreeOf(strain.Crop,line),held=strain.Seeds-free;
        if(free<=0)return No($"{StrainName(strain)}: Alle {Portions(strain.Seeds)} sind für geplante Aussaaten vorgemerkt. Erst die Aussaat streichen.");
        return Yes($"{Portions(free)} von {StrainName(strain)} verwerfen. "+
            (held>0?$"{Portions(held)} {(held==1?"bleibt":"bleiben")} für geplante Aussaaten. ":"")+"Die Linie bleibt im Zuchtbuch.");
    }
    public Result DiscardSeed(int line){
        var check=CanDiscardSeed(line);
        if(!check.Ok)return check;
        var strain=Line(line)!;
        string crop=strain.Crop;
        _=Books; // The books open before the stock changes.
        int free=FreeOf(crop,line),before=Supply(crop),grade=strain.SeedGrade;
        strain.Seeds-=free;F.Seeds[crop]-=free;
        strain.Grade=strain.Seeds==0?0:Math.Clamp(strain.Grade-free*grade,0,2*strain.Seeds);
        if(strain.Seeds==0&&ChosenSeed(crop)==line)Diary.Bank!.Sow.Remove(crop);
        DropInput(crop,before);
        Note(BreedingEvent.Discard,line,0,free);
        Revision++;
        return Yes($"{Portions(free)} von {StrainName(strain)} verworfen.");
    }
    internal bool ValidSeedOrders(){
        foreach(var lot in Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow").GroupBy(j=>(j.K,j.Line))){
            if(lot.Key.Line!=0&&Line(lot.Key.Line) is not {Founder:false} strain)return false;
            if(FreeOf(lot.Key.K,lot.Key.Line,Player.Jobs)<0)return false;
        }
        return true;
    }
    bool SeedAtHand(TaskOrder j)=>SeedStock(j.K,j.Line)>=j.SeedCost;
    void SeedIn(Strain line,int portions,int grade,Tile bed){
        line.Seeds+=portions;line.Grade+=portions*grade;line.Saved+=portions;line.Last=F.Day;
    }
    void SeedOut(string crop,int line,int portions){
        if(Line(line) is not {} strain)return; // Trade seed is the rest of F.Seeds.
        int grade=strain.SeedGrade;
        strain.Seeds-=portions;strain.Sown++;
        strain.Grade=strain.Seeds==0?0:Math.Clamp(strain.Grade-portions*grade,0,2*strain.Seeds);
        if(strain.Seeds==0&&ChosenSeed(crop)==line)Diary.Bank!.Sow.Remove(crop);
    }

    // ---- Lines ---------------------------------------------------------
    void Note(BreedingEvent kind,int line,int other=0,int count=0){
        var log=Seedbook().Log;
        log.Add(new(F.Day,kind,line,other,count));
        if(log.Count>SeedBank.History)log.RemoveAt(0);
    }
    HashSet<int> LinesInUse(){
        var bank=Diary.Bank!;
        var keep=new HashSet<int>();
        foreach(var l in bank.Lines)if(l.Founder||l.Seeds>0||l.Name!=null)keep.Add(l.Id);
        foreach(var r in Diary.Nature?.Beds.Values.AsEnumerable()??[]){
            if(r.Line>0)keep.Add(r.Line);
            if(r.Sire>0)keep.Add(r.Sire);
        }
        foreach(var lot in S.Lots)if(lot.Line>0)keep.Add(lot.Line);
        foreach(var j in Player.Jobs)if(j.Line>0)keep.Add(j.Line);
        foreach(int id in bank.Sow.Values)keep.Add(id);
        var frontier=keep.ToList();
        for(int depth=0;depth<SeedBank.Ancestors&&frontier.Count>0;depth++){
            var next=new List<int>();
            foreach(int id in frontier){
                if(Line(id) is not {} l)continue;
                if(l.Dam>0&&keep.Add(l.Dam))next.Add(l.Dam);
                if(l.Sire>0&&keep.Add(l.Sire))next.Add(l.Sire);
            }
            frontier=next;
        }
        return keep;
    }
    // Used-up lines without a name leave the book, oldest first. Lines in
    // stock, on a bed, in a stored lot or within three generations stay.
    void TidyBook(int target){
        var bank=Diary.Bank!;
        if(bank.Lines.Count<=target)return;
        var keep=LinesInUse();
        int spare=bank.Lines.Count-target;
        var gone=bank.Lines.Where(l=>!keep.Contains(l.Id)).Take(spare).Select(l=>l.Id).ToHashSet();
        if(gone.Count==0)return;
        bank.Lines.RemoveAll(l=>gone.Contains(l.Id));strains=null;
        foreach(string key in bank.Broods.Keys.ToArray()){
            int cut=key.IndexOf(':');
            if(gone.Contains(int.Parse(key.AsSpan(0,cut)))||gone.Contains(int.Parse(key.AsSpan(cut+1))))bank.Broods.Remove(key);
        }
    }
    // A family needs at most the registered hybrid and one new line. Asking
    // changes nothing: only seed saving and crossing tidy the book.
    bool BookRoom(bool tidy=false){
        if(Diary.Bank is not {} bank||bank.Lines.Count+2<=SeedBank.Room)return true;
        if(tidy){TidyBook(SeedBank.Tidy);return bank.Lines.Count+2<=SeedBank.Room;}
        var keep=LinesInUse();
        return bank.Lines.Any(l=>!keep.Contains(l.Id));
    }
    // ---- Selection --------------------------------------------------------
    // The trait seed of a crop is selected on, or none. Kept in the seed bank, changed only by the player.
    public Trait? Selection(string crop)=>Diary.Bank?.Select?.GetValueOrDefault(crop) is int k and >0?(Trait)(k-1):null;
    public static string TraitShort(Trait t)=>t==Trait.Hardiness?"Widerstand":Genome.Traits[(int)t];
    public Result SetSelection(string crop,Trait? trait){
        if(!SeedCrop(crop))return No($"{(Content.Goods.TryGetValue(crop,out var g)?g.Name:crop)} bildet hier kein Saatgut. Auslesen kannst du Erbse und Buschbohne.");
        if(Selection(crop)==trait)return No(trait==null?"Für diese Art ist keine Auslese gewählt.":"Diese Auslese ist bereits gewählt.");
        var bank=Seedbook();
        string name=Content.Goods[crop].Name;
        if(trait is {} chosen)(bank.Select??=[])[crop]=(int)chosen+1;
        else if(bank.Select!=null&&bank.Select.Remove(crop)&&bank.Select.Count==0)bank.Select=null;
        Revision++;
        return Yes(trait is {} on?$"Auslese für {name} auf {Genome.Traits[(int)on]}. Beim Saatgewinnen bleibt der beste von {SelectionPool} Nachkommen, dafür eine Saatportion weniger."+
            (SelectionOutlook() is {Length:>0} later?" "+later:""):
            $"Auslese für {name} aufgehoben. Jede Saatgewinnung bringt wieder die volle Saat.");
    }
    // The standing of the farm widens the selection. Honours never leave the chronicle, so it never narrows.
    public int SelectionPool=>Genome.PoolAt(Standing().Rank);
    // The next rank with a wider selection, −1 at the top.
    public int SelectionRank(){
        int rank=Standing().Rank;
        for(int r=rank+1;r<HonourBook.Ranks.Length;r++)if(Genome.PoolAt(r)>Genome.PoolAt(rank))return r;
        return -1;
    }
    public string SelectionOutlook()=>SelectionRank() is var next&&next>=0?$"Ab dem Rang {HonourBook.Ranks[next].Title} von {Genome.PoolAt(next)}.":"";
    // Selection on this stand: chosen for its crop and something to choose from. A selfed line that
    // breeds true gives the same child three times, so it keeps its full seed. A stand with a single
    // seed portion has nothing to spare and gives it without selection.
    public Trait? Selecting(Tile t)=>Selection(t.Crop) is {} trait&&Game.HarvestUnits(t)>=2&&
        (History(t) is {Sire:>0}||StrainOf(t).Stability<100)?trait:null;
    // Seed portions a stand gives. Selection discards the weaker plants: one portion less.
    public int SeedPortions(Tile t)=>Game.HarvestUnits(t)-(Selecting(t)!=null?1:0);
    public Result CanSaveSeed(Tile t){
        if(t.Crop=="")return No("Auf diesem Beet wächst nichts.");
        if(!SeedCrop(t.Crop))return No($"{Content.Goods[t.Crop].Name} bildet hier kein Saatgut. Eigene Saat gewinnst du bisher von Erbse und Buschbohne.");
        if(!t.Ready)return No("Erst reifen lassen. Danach bleiben die Hülsen zwei Nächte für die Saat stehen.");
        if(t.Ripening<2)return No(t.Ripening==1?"Reife Hülsen noch eine Nacht stehen lassen.":"Reife Hülsen zwei Nächte stehen lassen.");
        if(!SeedReady(t))return No("Das Saatlager ist voll.");
        if(!BookRoom())return No(BookFull);
        return Yes($"{Portions(SeedPortions(t))} statt Frischernte"+(Selecting(t) is {} chosen?$" · Auslese {TraitShort(chosen)}":""));
    }
    Strain Progeny(Tile t,int pool,out bool fresh){
        var record=History(t);
        var dam=Bred(t)??Founder(t.Crop);
        var sire=record is {Sire:>0}?Line(record.Sire):null;
        var bank=Seedbook();
        string pair=SeedBank.Pair(dam.Id,sire?.Id??0);
        int brood=bank.Broods.GetValueOrDefault(pair);
        bank.Broods[pair]=brood+1;
        var choice=Selecting(t);
        var (genes,mutant)=choice is {} trait?Genome.Selected(S.Seed,t.Crop,dam.Genes,(sire??dam).Genes,brood,trait,pool):
            Genome.Offspring(S.Seed,t.Crop,dam.Genes,(sire??dam).Genes,brood);
        fresh=false;
        if(bank.Lines.Count>SeedBank.Tidy)TidyBook(SeedBank.Tidy);
        // A selfed child with the mother's genes is the mother's line: it breeds true.
        if(sire==null&&!dam.Founder&&genes==dam.Genes)return dam;
        if(bank.Lines.Find(l=>l.Dam==dam.Id&&l.Sire==(sire?.Id??0)&&l.Genes==genes) is {} sibling)return sibling;
        var line=new Strain{Id=bank.Next++,Crop=t.Crop,Genes=genes,Dam=dam.Id,Sire=sire?.Id??0,
            Generation=Math.Max(dam.Generation,sire?.Generation??0)+1,Filial=sire!=null?1:dam.Filial+1,
            Born=F.Day,Bed=t.Id,Mutant=mutant,Selected=choice is {} chosen?(int)chosen+1:0};
        bank.Lines.Add(line);strains=null;fresh=true;
        bank.Bred++;bank.Top=Math.Max(bank.Top,line.Generation);
        if(line.Stability==100)bank.Stable++;
        if(line.Rarity>=2)bank.Rare++;
        if(mutant)bank.Mutations++;
        return line;
    }

    // ---- Names ----------------------------------------------------------
    public static string CleanName(string text)=>string.Join(' ',string.Concat(text.Where(c=>
        !char.IsControl(c)&&!char.IsSurrogate(c)&&c is not ('„' or '“' or '”' or '"' or '|'))).Split(' ',StringSplitOptions.RemoveEmptyEntries))
        is var joined&&joined.Length>SeedBank.NameLength?joined[..SeedBank.NameLength].TrimEnd():joined;
    public Result CanName(Strain line)=>line.Trade?No("Handelssaat lässt sich nicht benennen. Gewinne zuerst eigenes Saatgut."):
        line.Stability<SeedBank.NameStability?No($"Ein Sortenname braucht {SeedBank.NameStability} % Stabilität, diese Linie hat {line.Stability} %. Weiter auslesen und Saat gewinnen."):
        Yes("");
    public Result NameLine(int id,string name){
        if(Line(id) is not {} line)return No("Diese Linie steht nicht im Zuchtbuch.");
        var allowed=CanName(line);
        if(!allowed.Ok)return allowed;
        string clean=CleanName(name);
        if(clean.Length<2)return No("Der Sortenname braucht mindestens zwei Zeichen.");
        if(line.Name==clean)return No("Die Sorte trägt diesen Namen bereits.");
        var bank=Diary.Bank!;
        if(bank.Lines.Any(l=>l!=line&&string.Equals(l.Name,clean,StringComparison.OrdinalIgnoreCase)))
            return No("Diesen Namen trägt bereits eine andere Sorte.");
        bool first=line.Name==null;
        line.Name=clean;
        if(first){line.NamedOn=F.Day;bank.Named++;Note(BreedingEvent.Name,line.Id);}
        Revision++;
        return Yes($"{StrainTitle(line)} · {Standing(line)}.");
    }
    public string SuggestName(Strain line){
        var best=Enum.GetValues<Trait>().MaxBy(t=>line.Score(t)*4+3-(int)t);
        string lead=best switch{Trait.Yield=>"Reiche",Trait.Taste=>"Süße",Trait.Pace=>"Frühe",_=>"Robuste"};
        bool first=Genome.Recessive(line.Genes,0),second=Genome.Recessive(line.Genes,1);
        string noun=line.Crop=="pea"?second?"Goldschote":first?"Schneeblüte":line.Id%2==0?"Hofperle":"Talerbse":
            first?"Butterbohne":second?"Perlbohne":line.Id%2==0?"Hofbohne":"Talbohne";
        string name=lead+" "+noun;
        string[] ranks=[""," II"," III"," IV"," V"," VI"," VII"," VIII"];
        foreach(string rank in ranks)
            if(!(Diary.Bank?.Lines.Any(l=>l!=line&&string.Equals(l.Name,name+rank,StringComparison.OrdinalIgnoreCase))??false))return name+rank;
        return $"{name} {line.Id}";
    }

    // ---- Crossing ---------------------------------------------------------
    public bool InBloom(Tile t)=>t.Crop!=""&&!t.Ready&&t.Age==Content.Goods[t.Crop].Days-1;
    static string BloomHint(Tile t,string who){
        if(t.Ready)return $"{who} ist verblüht. Gekreuzt wird nur am Blühtag, einen Tag vor der Reife.";
        int nights=Content.Goods[t.Crop].Days-1-t.Age;
        return $"{who} blüht noch nicht. Bei ausreichend Wasser in {(nights==1?"einer Nacht":nights+" Nächten")}.";
    }
    // The seed parent: an own flowering bed of a breedable crop that is not pollinated yet.
    public Result CanMother(Tile mother){
        if(By(mother.Id) is not {Grows:true,Owner:0})return No("Wähle ein eigenes Beet als Mutter.");
        if(mother.Crop=="")return No("Auf dem Mutterbeet wächst nichts.");
        string name=Content.Goods[mother.Crop].Name;
        if(!SeedCrop(mother.Crop))return No($"{name} lässt sich noch nicht züchten. Bisher gelingt das mit Erbse und Buschbohne.");
        if(!InBloom(mother))return No(BloomHint(mother,"Die Mutterpflanze"));
        if(History(mother) is {Sire:>0})return No("Dieses Beet ist bereits bestäubt. Hülsen ausreifen lassen und Saat gewinnen.");
        return Yes($"{name} · blüht heute");
    }
    public Result CanCross(Tile mother,int fatherBed){
        var seed=CanMother(mother);
        if(!seed.Ok)return seed;
        string name=Content.Goods[mother.Crop].Name;
        if(fatherBed==mother.Id||F.Find(fatherBed) is not {} father||By(fatherBed) is not {Grows:true,Owner:0})
            return No("Wähle ein zweites eigenes Beet als Pollenspender.");
        if(father.Crop=="")return No("Auf dem Beet des Pollenspenders wächst nichts.");
        if(father.Crop!=mother.Crop)return No($"{name} und {Content.Goods[father.Crop].Name} kreuzen sich nicht. Beide Eltern brauchen dieselbe Art.");
        if(!InBloom(father))return No(BloomHint(father,"Der Pollenspender"));
        int dam=History(mother)?.Line??0,sire=History(father)?.Line??0;
        if(dam==sire)return No(dam==0?"Beide Beete tragen Handelssaat. Zum Kreuzen brauchst du zwei verschiedene Linien: Gewinne zuerst eigenes Saatgut."
            :"Beide Beete tragen dieselbe Linie. Eine Selbstung entsteht ohnehin bei der Saatgewinnung.");
        return Yes($"{name} · {StrainName(dam)} × {StrainName(sire)}");
    }
    public Result Cross(Cell mother,int fatherBed)=>StageTask(Player.Jobs,"cross",mother,"",0,100,null,fatherBed);
    // Own beds of the same kind of crop with the reason why they can or cannot give pollen.
    public IEnumerable<(Tile Bed,Result Check)> PollenDonors(Tile mother)=>F.Tiles
        .Where(t=>t.Id!=mother.Id&&t.Crop!=""&&SeedCrop(t.Crop)&&By(t.Id) is {Grows:true,Owner:0})
        .Select(t=>(t,CanCross(mother,t.Id)));
    Result Pollinate(Tile mother,int fatherBed){
        var check=CanCross(mother,fatherBed);
        if(!check.Ok)return check;
        if(!BookRoom(true))return No(BookFull);
        var father=F.Find(fatherBed)!;
        var dam=Bred(mother)??Founder(mother.Crop);
        var sire=Bred(father)??Founder(father.Crop);
        PlantState(mother).Sire=sire.Id;
        Seedbook().Crossed++;
        Note(BreedingEvent.Cross,dam.Id,sire.Id,mother.Id);
        return Yes($"{Content.Goods[mother.Crop].Name} · Blüten mit Pollen von {StrainName(sire)} bestäubt. Hülsen ausreifen lassen und Saat gewinnen, eine Frischernte verwirft die Kreuzung.");
    }

    // ---- Readings for the bed panel and the seed bank --------------------
    // Yield of the line against the spacing forecast in the current growth phase.
    public int LineYield(Tile t)=>History(t) is {} r?BredYield(t,r):0;
    // Own beds that carry a lot. Line 0 is trade seed.
    public IEnumerable<Tile> BedsOf(string crop,int line)=>F.Tiles.Where(t=>t.Crop==crop&&
        By(t.Id) is {Grows:true,Owner:0}&&(History(t)?.Line??0)==line);
    public string BloomState(Tile t){
        if(t.Crop==""||!SeedCrop(t.Crop))return "";
        if(History(t) is {Sire:>0} r)return $"Bestäubt mit Pollen von {StrainName(r.Sire)}";
        if(InBloom(t))return "Blüht heute";
        if(t.Ready)return "Verblüht";
        int nights=Content.Goods[t.Crop].Days-1-t.Age;
        return nights==1?"Blüht frühestens nach einer Nacht":$"Blüht frühestens nach {nights} Nächten";
    }
    // Why a line is rare: looks and top levels that trade seed never shows.
    public static string RarityNote(Strain line){
        var notes=new List<string>();
        for(int m=0;m<Genome.Loci-Genome.TraitLoci;m++)if(Genome.Recessive(line.Genes,m))notes.Add(Genome.Look(line.Crop,line.Genes,m));
        foreach(var trait in Enum.GetValues<Trait>())if(line.Score(trait)==4)notes.Add("Höchststufe "+Genome.Traits[(int)trait]);
        if(line.Mutant)notes.Add("spontane Mutation");
        return notes.Count==0?"keine Besonderheit gegenüber Handelssaat":string.Join(" · ",notes);
    }
    // What seed of these parents can become. For a selfing both parents are the same line.
    public static string Prospect(Strain dam,Strain sire)=>string.Join("   ·   ",Enum.GetValues<Trait>().Select(t=>{
        var (low,high)=Genome.Range(dam.Genes,sire.Genes,t);
        return Genome.Traits[(int)t]+" "+(low==high?$"{low+1}":$"{low+1}–{high+1}");
    }));
    // Looks of the plant with a hidden rare variant named, as a breeder would note it.
    public static string Looks(Strain line)=>string.Join("   ·   ",Enumerable.Range(0,Genome.Loci-Genome.TraitLoci).Select(m=>
        Genome.Look(line.Crop,line.Genes,m)+(Genome.Carrier(line.Genes,m)?$" (trägt {Genome.Marker(line.Crop,m).Rare} verdeckt)":"")));

    // ---- Trait effects ----------------------------------------------------
    internal static int YieldRoom(string crop)=>SeedCrop(crop)?1:0;
    int BredYield(Tile t,PlantHistory r)=>r.Line>0&&t.Density!=-2&&Line(r.Line) is {} line&&Planting.For(t).Yield>=2?
        Genome.YieldShift(line.Score(Trait.Yield),t.Round):0;
    // Sowing and each cut start a growth phase. Quick lines begin one day ahead.
    void Quicken(Tile t,bool regrowth){
        if(t.Crop==""||Bred(t) is not {} line||Genome.Head(line.Score(Trait.Pace),regrowth)<=0)return;
        t.Age=Math.Min(t.Definition.Days-1,t.Age+1);
    }
    // Slow lines stand still for one watered night per phase. The pause is
    // booked once and only when the bed would otherwise have grown.
    bool SlowNight(Tile t,PlantHistory r){
        if(t.Ready||r.Line<=0||Line(r.Line) is not {} line||Genome.Head(line.Score(Trait.Pace),t.Round>0)>=0)return false;
        bool served=t.Round==0?r.Held!=0:r.Held>=r.LastCut;
        return !served&&Game.Wet(t);
    }
    // ---- Variety trials -----------------------------------------------------
    // The bed comparison of the farm book asks the fourth question here: two seed lots under the same care.
    // One day of age that a quick line brought into its growth phase. Trials deduct it when they compare the start.
    internal int Lead(Tile t)=>Bred(t) is {} line&&Genome.Head(line.Score(Trait.Pace),t.Round>0)>0?Math.Min(1,t.Age):0;
    string VarietyBlock(Tile a,Tile b){
        if(!SeedCrop(a.Crop))return $"Von {Content.Goods[a.Crop].Name} gibt es nur Handelssaat. Ein Sortenversuch gelingt bisher mit Erbse und Buschbohne.";
        if(LineOf(a)==LineOf(b))
            return $"Beide Beete tragen {StrainName(StrainOf(a))}. Ein Sortenversuch braucht zwei verschiedene Saatposten, etwa eine eigene Linie neben Handelssaat.";
        return "";
    }
    // Two growing beds of one crop with different seed that no comparison watches yet. Trade seed stands first as the reference.
    public (Tile A,Tile B)? VarietyPair(){
        foreach(var beds in StudyBeds().Where(t=>SeedCrop(t.Crop)&&By(t.Id)?.Owner==0).GroupBy(t=>t.Crop)){
            var first=beds.OrderBy(LineOf).ThenBy(t=>t.Id).First();
            if(beds.Where(t=>LineOf(t)!=LineOf(first)).OrderBy(t=>t.Id).FirstOrDefault() is {} other)return (first,other);
        }
        return null;
    }
    // Seed of a trial bed by name. Empty for crops without own lines, where every bed carries trade seed.
    public string TrialSeed(FieldTrial trial,TrialRow row)=>SeedCrop(trial.Crop)?StrainName(row.Line):"";
    // A row may only name a line of a crop that has own lines, and a variety trial needs two different seed lots.
    internal static bool ValidTrialSeed(State s,FieldTrial t){
        int next=s.Diary?.Bank?.Next??1;
        bool Known(TrialRow r)=>r.Line==0||SeedCrop(t.Crop)&&r.Line<next;
        return Known(t.A)&&Known(t.B)&&(t.Question!=TrialQuestion.Variety||!t.SameSeed);
    }
    // A finished variety trial goes into the book of each own line that took part.
    void VarietyResult(FieldTrial trial){
        Seedbook().Trials++;
        if(trial.A.Line>0)Note(BreedingEvent.Trial,trial.A.Line,trial.B.Line,TrialMark.Of(trial.A,trial.B).Code);
        if(trial.B.Line>0)Note(BreedingEvent.Trial,trial.B.Line,trial.A.Line,TrialMark.Of(trial.B,trial.A).Code);
    }

    // Nights a weather chain charges to this stand. Trade seed counts every night, the raw count stays with the chain.
    public int StressNights(Tile t,int nights)=>nights<=0?0:Bred(t) is {} line?Math.Max(0,nights-Genome.Tolerance(line.Score(Trait.Hardiness))):nights;
    // Pest and fungus pressure a stand gains in one night. Own lines reach the damage threshold as many nights
    // later as they shrug off stress nights of a weather chain, tender ones one night early. Trade seed and
    // lines of average hardiness keep the gain of the rule.
    public const int Outbreak=26;
    public int Spread(Tile t,int gain){
        if(gain<=0||Bred(t) is not {} line)return gain;
        int tolerance=Genome.Tolerance(line.Score(Trait.Hardiness));
        if(tolerance==0)return gain;
        int nights=Math.Max(1,(Outbreak+gain-1)/gain+tolerance),spread=(Outbreak+nights-1)/nights;
        return tolerance>0?Math.Min(gain,spread):Math.Max(gain,spread);
    }
    // Firmness of a stand in the wind as its line brings it along. Trade seed and lines of average hardiness stay at 1.
    public float LineFirmness(Tile t)=>Bred(t) is {} line?Genome.Firmness(line.Score(Trait.Hardiness)):1;
    // True once the farm owns a line that counts stress nights differently from trade seed. The chains then say so.
    public bool LinesDiffer=>SeedLines().Any(l=>Genome.Tolerance(l.Score(Trait.Hardiness))!=0);
    // The same nights in words where the line counts them differently. Empty for trade seed and lines of average hardiness.
    public string StressNote(Tile t,int nights){
        int counted=StressNights(t,nights);
        return counted==nights?"":counted==0?"zählt bei dieser Linie nicht":$"zählt bei dieser Linie wie {counted}";
    }
    // Dry stress of a stand as the chain counts it and as its line carries it, for the plant page and the seed bank.
    public string DryStressNote(Tile t){
        int nights=History(t)?.Thirst??0;
        if(nights==0)return "";
        string line=StressNote(t,nights);
        return $"Trockenstress {nights} {(nights==1?"Tag":"Tage")}"+(line==""?"":", "+line);
    }
    // The same count in two words for the figures line of the plant page. Empty where the line counts every night.
    public string CountedNote(Tile t,int nights){
        int counted=StressNights(t,nights);
        return counted==nights?"":counted==0?" (zählt nicht)":$" (zählt wie {counted})";
    }
    // Rot nights of a stand in a wet spell as the chain counts them and as its line carries them.
    public string RotNote(Tile t){
        int nights=History(t)?.Rot??0;
        if(nights==0)return "";
        string line=StressNote(t,nights);
        return $"Fäulnis {nights} {(nights==1?"Nacht":"Nächte")}"+(line==""?"":", "+line);
    }
    // Hardy lines shrug off the first stress days of a phase, tender ones lose the grade at once.
    int SiteStress(Tile t){
        if(History(t) is not {Line:>0} r||Line(r.Line) is not {} line)return 1;
        int hardiness=line.Score(Trait.Hardiness);
        if(r.Spared<Genome.Spare(hardiness)){r.Spared++;return 0;}
        return hardiness==0?2:1;
    }
}
