using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Heritable traits travel with the seed. Care, spacing and the harvest grade
// stay on the bed, the plant history and the lot: breeding never rewrites them.
public enum Trait { Yield, Taste, Pace, Hardiness }  // ↳ Definiert die Aufzählung Trait

// Ten independent loci with two bits each: the number of favourable or
// dominant alleles (0, 1, 2). Two loci add up to one trait level from 0 to 4,
// the last two loci are visible Mendelian markers. One heterozygous locus
// segregates in the offspring, a homozygous one breeds true.
public static class Genome  // ↳ Definiert die Klasse Genome
{  // ↳ Beginn von Genome
    public const int Loci=10,TraitLoci=8,MutationOdds=24;  // ↳ Legt Loci, TraitLoci, MutationOdds vom Typ int an
    public static readonly string[] Traits=["Ertrag","Geschmack","Wuchstempo","Widerstandskraft"];  // ↳ Initialisiert Traits mit ["Ertrag","Geschmack","Wuchstempo"…
    public static int At(int genes,int locus)=>(genes>>(2*locus))&3;  // ↳ At liefert (genes>>(2*locus))&3
    public static int With(int genes,int locus,int alleles)=>(genes&~(3<<(2*locus)))|(alleles<<(2*locus));  // ↳ With liefert (genes&~(3<<(2*locus)))|(alleles<<(2*locus…
    public static bool Valid(int genes){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(genes<0||genes>=1<<(2*Loci))return false;  // ↳ Liefert false, falls genes<0||genes>=1<<(2*Loci)
        for(int i=0;i<Loci;i++)if(At(genes,i)==3)return false;  // ↳ Wiederholt den Schritt, solange i<Loci
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
    public static int Score(int genes,Trait trait)=>At(genes,2*(int)trait)+At(genes,2*(int)trait+1);  // ↳ Score liefert At(genes,2*(int)trait)+At(genes,2*(int…
    public static int Stability(int genes){  // ↳ Definiert Stability mit Rückgabetyp int
        int stable=0;  // ↳ Initialisiert stable mit 0
        for(int i=0;i<Loci;i++)if(At(genes,i)!=1)stable++;  // ↳ Wiederholt den Schritt, solange i<Loci
        return stable*100/Loci;  // ↳ Liefert stable*100/Loci
    }  // ↳ Ende von Stability
    public static bool Recessive(int genes,int marker)=>At(genes,TraitLoci+marker)==0;  // ↳ Recessive liefert At(genes,TraitLoci+marker)==0
    public static bool Carrier(int genes,int marker)=>At(genes,TraitLoci+marker)==1;  // ↳ Carrier liefert At(genes,TraitLoci+marker)==1
    // A look or a top level that trade seed never shows. Stability is a separate value.
    public static int Rarity(int genes,bool mutant){  // ↳ Definiert Rarity mit Rückgabetyp int
        int points=mutant?1:0,top=0;  // ↳ Legt points, top vom Typ int an
        for(int m=0;m<Loci-TraitLoci;m++)if(Recessive(genes,m))points++;  // ↳ Wiederholt den Schritt, solange m<Loci-TraitLoci
        foreach(var trait in Enum.GetValues<Trait>())if(Score(genes,trait)==4)top++;  // ↳ Verarbeitet jedes trait aus Enum.GetValues<Trait>()
        if(top>0)points++;  // ↳ Erhöht points um eins, falls top>0
        if(top>2)points++;  // ↳ Erhöht points um eins, falls top>2
        return Math.Min(3,points);  // ↳ Liefert den kleineren Wert aus (3,points)
    }  // ↳ Ende von Rarity
    public static (string Part,string Common,string Rare) Marker(string crop,int marker)=>(crop,marker) switch{  // ↳ Marker liefert den passenden Fall für (crop,marker)
        ("pea",0)=>("Blüte","violett","weiß"),  // ↳ Für ("pea",0) gilt ("Blüte","violett","weiß")
        ("pea",_)=>("Hülse","grün","gelb"),  // ↳ Für ("pea",_) gilt ("Hülse","grün","gelb")
        ("pumpkin",0)=>("Kern","beschalt","schalenlos"),  // ↳ Schalenlose Kerne wie beim Ölkürbis vererben sich rezessiv (BP-038.20).
        ("pumpkin",_)=>("Blatt","silbrig gefleckt","einfarbig"),  // ↳ Die silbrige Blattzeichnung setzt sich durch, einfarbige Blätter bleiben verdeckt.
        (_,0)=>("Hülse","grün","wachsgelb"),  // ↳ Für (_,0) gilt ("Hülse","grün","wachsgelb")
        _=>("Korn","dunkel","weiß")  // ↳ Für _ gilt ("Korn","dunkel","weiß")
    };  // ↳ Ende von Marker
    public static string Look(string crop,int genes,int marker){  // ↳ Definiert Look mit Rückgabetyp string
        var (part,common,rare)=Marker(crop,marker);  // ↳ Setzt var (part,common,rare) auf Marker(crop,marker)
        return part+" "+(Recessive(genes,marker)?rare:common);  // ↳ Liefert part+" "+(Recessive(genes,marker…
    }  // ↳ Ende von Look
    public static string Level(int score)=>score switch{0=>"sehr gering",1=>"gering",2=>"mittel",3=>"hoch",_=>"sehr hoch"};  // ↳ Level liefert den passenden Fall für score
    public static string Effect(Trait trait,int score)=>trait switch{  // ↳ Effect liefert den passenden Fall für trait
        Trait.Yield=>score switch{4=>"+1 Stück bei jeder Ernte",3=>"+1 Stück bei der ersten Ernte",1=>"−1 Stück bei der Nachernte",0=>"−1 Stück bei jeder Ernte",_=>"Ertrag wie Handelssaat"},  // ↳ Für Trait.Yield gilt den passenden Fall für score
        Trait.Taste=>score switch{4=>"Ausgezeichnet · +10 % auf der Dorfrunde",3=>"Fein · +5 % auf der Dorfrunde",1=>"Flach · −5 % auf der Dorfrunde",0=>"Fade · −10 % auf der Dorfrunde",_=>"Geschmack wie Handelssaat"},  // ↳ Für Trait.Taste gilt den passenden Fall für score
        Trait.Pace=>score switch{4=>"Reift einen Tag früher, auch beim Nachwachsen",3=>"Reift einen Tag früher",1=>"Reift eine Nacht später",0=>"Reift eine Nacht später, auch beim Nachwachsen",_=>"Reifezeit wie Handelssaat"},  // ↳ Für Trait.Pace gilt den passenden Fall für score
        _=>score switch{4=>"Belastung −30 %, hält zwei Nächte länger stand",3=>"Belastung −15 %, hält eine Nacht länger stand",  // ↳ Für _ gilt den passenden Fall für score
            1=>"Belastung +15 %",0=>"Belastung +30 %, gibt eine Nacht früher nach",_=>"Belastbar wie Handelssaat"}  // ↳ Für 1 gilt "Belastung +15 %"
    };  // ↳ Ende von Effect
    // Harvest units against the spacing forecast. Even rounds are first cuts.
    public static int YieldShift(int score,int round)=>score switch{4=>1,3=>round%2==0?1:0,1=>round%2==1?-1:0,0=>-1,_=>0};  // ↳ YieldShift liefert den passenden Fall für score
    // One day ahead (+1) or one night more (−1). First growth and regrowth differ on purpose.
    public static int Head(int pace,bool regrowth)=>regrowth?(pace==4?1:pace==0?-1:0):(pace>=3?1:pace<=1?-1:0);  // ↳ Head liefert je nach regrowth entweder (pace==4?1:pace=… oder (pace>=3?1:pace<…
    public static int Burden(int burden,int hardiness)=>(burden*(100+15*(2-hardiness))+50)/100;  // ↳ Burden liefert (burden*(100+15*(2-hardiness))+50)/100
    public static int Spare(int hardiness)=>Math.Max(0,hardiness-2);  // ↳ Spare liefert den größeren Wert aus (0,hardiness-2)
    // Stress nights of a weather chain a line shrugs off before they count. Tender lines suffer one night early.
    public static int Tolerance(int hardiness)=>hardiness==0?-1:Spare(hardiness);  // ↳ Tolerance liefert je nach hardiness==0 entweder -1 oder Spare(hardiness)
    // Hardy lines stand firmer in the wind: 4 % per night of tolerance on the gusts that lay or break the shoots.
    public static float Firmness(int hardiness)=>1+.04f*Tolerance(hardiness);  // ↳ Firmness liefert 1+.04f*Tolerance(hardiness)
    // Share of the door price for taste, agreed with Economy (BP-038.09): 5 % per step from the trade standard.
    public static int TasteShift(int taste)=>5*(taste-2);  // ↳ TasteShift liefert 5*(taste-2)

    static ulong Mix(ulong x){  // ↳ Definiert Mix mit Rückgabetyp ulong
        unchecked{  // ↳ Setzt Mix fort
            x+=0x9E3779B97F4A7C15UL;  // ↳ Ergänzt x um 0x9E3779B97F4A7C15UL
            x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;  // ↳ Setzt x auf (x^(x>>30))*0xBF58476D1CE4E5B9UL
            x=(x^(x>>27))*0x94D049BB133111EBUL;  // ↳ Setzt x auf (x^(x>>27))*0x94D049BB133111EBUL
            return x^(x>>31);  // ↳ Liefert x^(x>>31)
        }  // ↳ Ende von Mix
    }  // ↳ Ende von Mix
    // string.GetHashCode differs per process. Saves need the same draw everywhere.
    static ulong Text(string key){  // ↳ Definiert Text mit Rückgabetyp ulong
        unchecked{  // ↳ Setzt Text fort
            ulong hash=14695981039346656037UL;  // ↳ Initialisiert hash mit 14695981039346656037UL
            foreach(char c in key){hash^=c;hash*=1099511628211UL;}  // ↳ Verarbeitet jedes c aus key
            return hash;  // ↳ Liefert hash
        }  // ↳ Ende von Text
    }  // ↳ Ende von Text
    // Trade seed is a hybrid: every trait at the middle level, but mixed at
    // each trait locus. It hides the first rare look and, in half of the
    // worlds, the second one too.
    public static int Founder(uint seed,string crop){  // ↳ Definiert Founder mit Rückgabetyp int
        int genes=0;  // ↳ Initialisiert genes mit 0
        for(int i=0;i<=TraitLoci;i++)genes=With(genes,i,1);  // ↳ Wiederholt den Schritt, solange i<=TraitLoci
        return With(genes,TraitLoci+1,(Mix(seed^Text(crop))&1)==0?2:1);  // ↳ Liefert With(genes,TraitLoci+1,(Mix(seed^Text(crop…
    }  // ↳ Ende von Founder
    // Lowest and highest level a child of these parents can show without a mutation.
    public static (int Low,int High) Range(int dam,int sire,Trait trait){  // ↳ Definiert Range mit Rückgabetyp (int Low,int High)
        int low=0,high=0;  // ↳ Legt low, high vom Typ int an
        for(int i=2*(int)trait;i<2*(int)trait+2;i++){  // ↳ Wiederholt den Schritt, solange i<2*(int)trait+2
            int a=At(dam,i),b=At(sire,i);  // ↳ Legt a, b vom Typ int an
            low+=(a==2?1:0)+(b==2?1:0);high+=(a==0?0:1)+(b==0?0:1);  // ↳ Ergänzt low um (a==2?1:0)+(b==2?1:0)
        }  // ↳ Ende von Zählschleife
        return (low,high);  // ↳ Liefert (low,high)
    }  // ↳ Ende von Range
    static int Gamete(int alleles,bool pick)=>alleles==2?1:alleles==0?0:pick?1:0;  // ↳ Gamete liefert je nach alleles==2 entweder 1 oder alleles=…
    // Same parents, same world and same brood number always give the same
    // child. Reloading before saving seed cannot reroll a family.
    public static (int Genes,bool Mutant) Offspring(uint seed,string crop,int dam,int sire,int brood){  // ↳ Definiert Offspring mit Rückgabetyp (int Genes,bool Mutant)
        ulong draw=Mix(Mix(Mix(seed^Text(crop))^((ulong)(uint)dam<<24)^(uint)sire)^(uint)brood);  // ↳ Initialisiert draw mit Mix(Mix(Mix(seed^Text(crop))^((ulong)(uint…
        int child=0;  // ↳ Initialisiert child mit 0
        for(int i=0;i<Loci;i++)  // ↳ Wiederholt den Schritt, solange i<Loci
            child=With(child,i,Gamete(At(dam,i),(draw>>(2*i)&1)!=0)+Gamete(At(sire,i),(draw>>(2*i+1)&1)!=0));  // ↳ Setzt child auf With(child,i,Gamete(At(dam,i),(draw>>(2*i…
        ulong chance=Mix(draw^0xA5A5A5A5UL);  // ↳ Initialisiert chance mit Mix(draw^0xA5A5A5A5UL)
        if(chance%MutationOdds!=0)return (child,false);  // ↳ Liefert (child,false), falls chance%MutationOdds!=0
        int locus=(int)((chance>>8)%Loci),old=At(child,locus);  // ↳ Legt locus, old vom Typ int an
        return (With(child,locus,old!=1?1:(chance>>20&1)==0?0:2),true);  // ↳ Liefert (With(child,locus,old!=1?1:(chance>>20&1)=…
    }  // ↳ Ende von Offspring
    // Zur Auslese stehen drei Nachkommen zur Wahl, ab dem Rang Geschätzter Hof vier
    // und ab Musterhof fünf (BP-038.10). Der erste entspricht dem Ergebnis ohne Auslese.
    // Zusätzliche Kandidaten können das Ergebnis nur verbessern. Bei Gleichstand zählt
    // der frühere Nachkomme. Eigene, weit entfernte Folgenummern halten die Auswahl reproduzierbar.
    public const int Choice=3;  // ↳ Initialisiert Choice mit 3
    public static readonly int[] Pools=[3,3,4,4,5,5,5];  // ↳ Initialisiert Pools mit [3,3,4,4,5,5,5]
    public static int PoolAt(int rank)=>Pools[Math.Clamp(rank,0,Pools.Length-1)];  // ↳ PoolAt liefert Pools[Math.Clamp(rank,0,Pools.Length-1)]
    public static (int Genes,bool Mutant) Selected(uint seed,string crop,int dam,int sire,int brood,Trait trait,int choice=Choice){  // ↳ Definiert Selected mit Rückgabetyp (int Genes,bool Mutant)
        var best=Offspring(seed,crop,dam,sire,brood);  // ↳ Initialisiert best mit Offspring(seed,crop,dam,sire,brood)
        for(int k=1;k<choice;k++){  // ↳ Wiederholt den Schritt, solange k<choice
            var other=Offspring(seed,crop,dam,sire,brood|k<<24);  // ↳ Initialisiert other mit Offspring(seed,crop,dam,sire,brood|k<<24)
            if(Score(other.Genes,trait)>Score(best.Genes,trait))best=other;  // ↳ Setzt best auf other, falls Score(other.Genes,trait)>Score(best…
        }  // ↳ Ende von Zählschleife
        return best;  // ↳ Liefert best
    }  // ↳ Ende von Selected
}  // ↳ Ende von Genome

// One line of the breeding book and at the same time its seed lot.
public sealed class Strain  // ↳ Definiert die Klasse Strain
{  // ↳ Beginn von Strain
    public int Id;  // ↳ Legt Id vom Typ int an
    public string Crop="";  // ↳ Initialisiert Crop mit ""
    public int Genes,Generation,Filial,Born;  // ↳ Legt Genes, Generation, Filial, Born vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Dam,Sire,Bed,Last;  // ↳ Legt Dam, Sire, Bed, Last vom Typ int an
    // Seeds in stock, the sum of their vitality grades and lifetime counts.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Seeds,Grade,Saved,Sown,Picked;  // ↳ Legt Seeds, Grade, Saved, Sown, Picked vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Name;  // ↳ Legt Name vom Typ string? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int NamedOn;  // ↳ Legt NamedOn vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Founder,Mutant;  // ↳ Legt Founder, Mutant vom Typ bool an
    // The trait this line was selected on when its seed was saved, as trait number + 1. 0 without selection.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Selected;  // ↳ Legt Selected vom Typ int an
    // Kürbis: Nummer der geöffneten Frucht auf dem Mutterbeet Bed, 0 bei Saat ganzer Beete (BP-038.20).
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Fruit;  // ↳ Hält die Zuordnung des Saatpostens zu seiner Frucht über Speichern und Laden fest.
    public int Score(Trait trait)=>Genome.Score(Genes,trait);  // ↳ Score liefert Genome.Score(Genes,trait)
    [JsonIgnore] public int Stability=>Genome.Stability(Genes);  // ↳ Stability liefert Genome.Stability(Genes)
    [JsonIgnore] public int Rarity=>Genome.Rarity(Genes,Mutant);  // ↳ Rarity liefert Genome.Rarity(Genes,Mutant)
    [JsonIgnore] public bool Trade=>Founder||Id==0;  // ↳ Trade liefert Founder||Id==0
    [JsonIgnore] public bool Crossbred=>Sire>0;  // ↳ Crossbred liefert Sire>0
    // Vitality of the stored seed. A state of the lot, never inherited.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long Storage;  // ↳ Summierte Lagerzeit aller vorhandenen Portionen in 112 Teilen je Spieljahr.
    [JsonIgnore] public int StoredSeasons=>Seeds==0?0:(int)(Storage/Seeds/28);  // ↳ Bei gemeinsamem Nachbau zählt das mittlere Alter der noch vorhandenen Saat.
    [JsonIgnore] public int Wear=>Math.Min(2,StoredSeasons/4);  // ↳ Nach einem ganzen Lagerjahr sinkt die Keimkraft um eine Stufe, nach zwei Jahren um die zweite.
    [JsonIgnore] public int SowingGrade=>Math.Max(0,SeedGrade-Wear);  // ↳ Erst bei Aussaat zählt die verminderte Güte. Die Muttergüte bleibt im Posten nachvollziehbar.
    internal void Take(int portions){  // ↳ Aussaat und Verwerfen teilen dieselbe Bestandsrechnung.
        int left=Seeds-portions,grade=SeedGrade;  // ↳ Der Abgang verwendet die ursprüngliche Güte und das mittlere Lageralter.
        Storage=Storage/Seeds*left+(Storage%Seeds*left+Seeds/2)/Seeds;  // ↳ Erst den ganzzahligen Teil abspalten, damit sich auch große Bestände sicher teilen lassen.
        Seeds=left;Grade=Math.Clamp(Grade-portions*grade,0,2*left);  // ↳ Die letzte Portion hinterlässt weder Lagerzeit noch Gütepunkte.
    }  // ↳ Ende der anteiligen Entnahme.
    [JsonIgnore] public int SeedGrade=>Seeds==0?1:Math.Clamp((Grade+Seeds/2)/Seeds,0,2);  // ↳ SeedGrade liefert je nach Seeds==0 entweder 1 oder Math.Clamp((Grade…
    // Handelssorte aus dem Fachmarkt nach ihrer Karte in sort.json (BP-036.04). Fehlt bei Handelssaat und eigenen Linien.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Variety;  // ↳ Kartenkennung wie sort.saxa, nur in der Sortenliste der Saatgutbank.
}  // ↳ Ende von Strain

public enum BreedingEvent { Line=1, Seed, Cross, Name, Mutation, Trial, Discard, Fruit }  // ↳ Fruit hält eine von Hand bestäubte und gekennzeichnete Kürbisblüte fest (BP-038.20).
public sealed record BreedingEntry(int Day,BreedingEvent Kind,int Line,int Other=0,int Count=0);  // ↳ Definiert den Datensatz BreedingEntry
// What a variety trial measured, packed into the count of its log entry: pieces, grade
// and nights to ripeness, the line's own values first, then those of the other bed.
public readonly record struct TrialMark(int Units,int Rival,int Grade,int RivalGrade,int Ripe,int RivalRipe)  // ↳ Definiert den Datensatz TrialMark
{  // ↳ Beginn von TrialMark
    public int Code=>Units|Rival<<6|Grade<<12|RivalGrade<<14|Ripe<<16|RivalRipe<<22;  // ↳ Code liefert Units|Rival<<6|Grade<<12|RivalGrade<<14|Ri…
    public static TrialMark Of(int code)=>new(code&63,code>>6&63,code>>12&3,code>>14&3,code>>16&63,code>>22&63);  // ↳ Of liefert eine neue Instanz mit (code&63,code>>6&63,code>>12&3,code>>14&3…
    public static TrialMark Of(TrialRow own,TrialRow rival)=>new(Math.Min(63,own.Harvest!.Units),Math.Min(63,rival.Harvest!.Units),  // ↳ Of liefert eine neue Instanz mit (Math.Min(63,own.Harvest!.Units),Math.Min…
        own.Harvest.Grade,rival.Harvest.Grade,Math.Clamp(own.Ripe,0,63),Math.Clamp(rival.Ripe,0,63));  // ↳ Übergibt own.Harvest.Grade
    internal static bool Valid(int code)=>code>>28==0&&Of(code) is {Units:>0,Rival:>0,Grade:<=2,RivalGrade:<=2};  // ↳ Valid liefert code>>28==0&&Of(code) is {Units:>0…
}  // ↳ Ende von TrialMark

public sealed class SeedBank  // ↳ Definiert die Klasse SeedBank
{  // ↳ Beginn von SeedBank
    public const int Room=240,Tidy=120,History=80,NameLength=28,NameStability=80,Ancestors=3;  // ↳ Legt Room, Tidy, History, NameLength, NameStability, Ancestors vom Typ int an
    // Höchstens acht gekennzeichnete Früchte je Beet und acht offene Blühpläne (BP-038.20, BP-038.22).
    public const int FruitTags=8,PlanRoom=8;  // ↳ Begrenzt Etiketten und Pläne, damit Spielstand und Zuchtbuch überschaubar bleiben.
    public int Next=1;  // ↳ Initialisiert Next mit 1
    public List<Strain> Lines=[];  // ↳ Initialisiert Lines mit []
    // Chosen seed lot per crop. No entry means: trade seed first, then own lots.
    public Dictionary<string,int> Sow=[];  // ↳ Initialisiert Sow mit []
    // Families already drawn per pair of parents, keyed "mother:father", father 0 for selfing.
    public Dictionary<string,int> Broods=[];  // ↳ Initialisiert Broods mit []
    public List<BreedingEntry> Log=[];  // ↳ Initialisiert Log mit []
    // Gekaufte Handelssorten mit festen Erbanlagen, je Sorte eine Linie (BP-036.04). Sie zählen nicht als Zuchtlinien
    // und belegen keinen Platz im Zuchtbuch. Fehlt, bis die erste Sorte geliefert wird.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<Strain>? Sorts;  // ↳ Nummern aus derselben Folge wie die Zuchtlinien.
    // Lifetime counts. They never fall, not even when old lines leave the book.
    public int Bred,Crossed,Named,Stable,Top,Rare,Mutations;  // ↳ Legt Bred, Crossed, Named, Stable, Top, Rare, Mutations vom Typ int an
    // Finished variety trials. Absent in books written before trials knew the seed of their beds.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Trials;  // ↳ Legt Trials vom Typ int an
    // Trait each crop is selected on when its seed is saved, as trait number + 1. Absent without selection.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Select;  // ↳ Legt Select vom Typ Dictionary<string,int>? an
    // Abgestimmte Aussaaten für eine gemeinsame Blüte (BP-038.22). Fehlt ohne Plan.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<BloomPlan>? Blooms;  // ↳ Ältere Zuchtbücher ohne Blühplan behalten ihre Feldfolge.

    internal static string Pair(int dam,int sire)=>$"{dam}:{sire}";  // ↳ Pair liefert $"{dam}:{sire}"
    static bool Pair(string key,out int dam,out int sire){  // ↳ Definiert Pair mit Rückgabetyp bool
        dam=sire=0;  // ↳ Setzt dam auf sire=0
        int cut=key.IndexOf(':');  // ↳ Initialisiert cut mit key.IndexOf(':')
        return cut>0&&int.TryParse(key.AsSpan(0,cut),out dam)&&int.TryParse(key.AsSpan(cut+1),out sire)&&key==Pair(dam,sire);  // ↳ Liefert cut>0&&int.TryParse(key.AsSpan(0,cut),out…
    }  // ↳ Ende von Pair
    internal bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        if(Next<1||Lines==null||Sow==null||Broods==null||Log==null||Lines.Count>Room||Lines.Count>=Next||Log.Count>History||  // ↳ Liefert false, falls Next<1||Lines==null||Sow==null||Broods=…
            Bred<0||Crossed<0||Named<0||Stable<0||Top<0||Rare<0||Mutations<0||Trials<0)return false;  // ↳ Verknüpft die Teilausdrücke mit <
        var known=new Dictionary<int,Strain>();  // ↳ Initialisiert known mit ein neues Objekt vom Typ Dictionary<int,Strain>
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);  // ↳ Initialisiert names mit ein neues Objekt vom Typ HashSet<string>
        var stock=new Dictionary<string,int>();  // ↳ Initialisiert stock mit ein neues Objekt vom Typ Dictionary<string,int>
        int last=0;  // ↳ Initialisiert last mit 0
        foreach(var l in Lines){  // ↳ Verarbeitet jedes l aus Lines
            if(l==null||l.Id<=last||l.Id>=Next||l.Crop==null||!Valley.BreedCrop(l.Crop)||!Genome.Valid(l.Genes)||  // ↳ Linien gibt es für Hülsen ganzer Beete und für Kürbis je Frucht.
                (Valley.FruitSeedCrop(l.Crop)?l.Founder?l.Fruit!=0:l.Fruit is <1 or >FruitTags||l.Bed<1:l.Fruit!=0)||  // ↳ Jede eigene Kürbislinie stammt aus genau einer nummerierten Frucht eines Beets.
                l.Born<1||l.Born>f.Day||l.Last<0||l.Last>f.Day||l.Last!=0&&l.Last<l.Born||l.Bed<0||l.Bed>=f.Next||  // ↳ Verknüpft die Teilausdrücke mit <
                l.Seeds<0||l.Seeds>100_000_000||l.Storage<0||l.Storage>4L*(f.Day-l.Born)*l.Seeds||  // ↳ Höchstens vier Zeiteinheiten je Portion und Nacht seit Entstehung der Linie.
                l.Grade<0||l.Grade>2*l.Seeds||l.Saved<l.Seeds||l.Sown<0||l.Picked<0||  // ↳ Verknüpft die Teilausdrücke mit <
                l.Dam<0||l.Dam>=l.Id||l.Sire<0||l.Sire>=l.Id||l.Sire!=0&&l.Sire==l.Dam||l.Selected is <0 or >Genome.TraitLoci/2)return false;  // ↳ Verknüpft die Teilausdrücke mit <
            if(l.Founder){  // ↳ Führt den Zweig aus, wenn l.Founder
                if(l.Dam!=0||l.Sire!=0||l.Generation!=0||l.Filial!=1||l.Seeds!=0||l.Saved!=0||l.Name!=null||l.Mutant||l.Bed!=0||l.Selected!=0||  // ↳ Liefert false, falls l.Dam!=0||l.Sire!=0||l.Generation!=0||l…
                    l.Genes!=Genome.Founder(s.Seed,l.Crop)||known.Values.Any(o=>o.Founder&&o.Crop==l.Crop))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
            }else if(l.Dam==0||l.Generation<1||l.Generation>=l.Id||l.Filial<1||l.Filial>l.Generation+1||l.Crossbred&&l.Filial!=1||  // ↳ Ende von Bedingung l.Founder
                l.Saved<1||l.Last==0||known.TryGetValue(l.Dam,out var dam)&&dam.Crop!=l.Crop||  // ↳ Verknüpft die Teilausdrücke mit <
                known.TryGetValue(l.Sire,out var sire)&&sire.Crop!=l.Crop)return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            if(l.Name==null?l.NamedOn!=0:l.NamedOn<l.Born||l.NamedOn>f.Day||l.Name!=Valley.CleanName(l.Name)||l.Name.Length<2||  // ↳ Liefert false, falls l.Name==null?l.NamedOn!=0:l.NamedOn<l…
                l.Stability<NameStability||!names.Add(l.Name))return false;  // ↳ Verknüpft die Teilausdrücke mit <
            known.Add(l.Id,l);last=l.Id;  // ↳ Ergänzt l.Id in known
            stock[l.Crop]=stock.GetValueOrDefault(l.Crop)+l.Seeds;  // ↳ Setzt stock[l.Crop] auf stock.GetValueOrDefault(l.Crop)+l.Seeds
        }  // ↳ Ende von Schleife über Lines
        if(Lines.Any(l=>l.Variety!=null)||!ValidSorts(f,known,stock))return false;  // ↳ Handelssorten stehen nur in ihrer eigenen Liste (BP-036.04).
        if(stock.Any(x=>x.Value>f.Seeds[x.Key])||  // ↳ Liefert false, falls stock.Any(x=>x.Value>f.Seeds[x.Key])||…
            Bred<Lines.Count(l=>!l.Founder)||Named<names.Count||Top<Lines.Select(l=>l.Generation).DefaultIfEmpty().Max()||  // ↳ Verknüpft die Teilausdrücke mit <
            Mutations<Lines.Count(l=>l.Mutant)||Stable>Bred||Rare>Bred||Named>Bred||Mutations>Bred)return false;  // ↳ Verknüpft die Teilausdrücke mit <
        if(Sow.Any(x=>x.Key==null||!known.TryGetValue(x.Value,out var line)||line.Founder||line.Crop!=x.Key))return false;  // ↳ Liefert false, falls Sow.Any(x=>x.Key==null||!known…
        if(Select!=null&&(Select.Count==0||Select.Any(x=>x.Key==null||!Valley.SeedCrop(x.Key)||x.Value is <1 or >Genome.TraitLoci/2)))return false;  // ↳ Liefert false, falls Select!=null&&(Select.Count==0||Select…
        foreach(var (key,count) in Broods)  // ↳ Setzt Valid fort
            if(key==null||count<1||count>1_000_000||!Pair(key,out int dam,out int sire)||!known.ContainsKey(dam)||  // ↳ Liefert false, falls key==null||count<1||count>1_000_000||!Pa…
                sire!=0&&(sire==dam||!known.ContainsKey(sire)))return false;  // ↳ Verknüpft die Teilausdrücke mit &&
        int day=1;  // ↳ Initialisiert day mit 1
        foreach(var e in Log){  // ↳ Verarbeitet jedes e aus Log
            if(e==null||e.Day<day||e.Day>f.Day||!Enum.IsDefined(e.Kind)||e.Line<1||e.Line>=Next||e.Other<0||e.Count<0)return false;  // ↳ Liefert false, falls e==null||e.Day<day||e.Day>f.Day||!Enum…
            if(e.Kind==BreedingEvent.Trial&&(e.Other>=Next||e.Other==e.Line||!TrialMark.Valid(e.Count)))return false;  // ↳ Liefert false, falls e.Kind==BreedingEvent.Trial&&(e.Other>…
            if(e.Kind==BreedingEvent.Fruit&&(e.Other>=Next||e.Other==e.Line||e.Count<1||e.Count>=f.Next))return false;  // ↳ Ein Etikett nennt einen fremden Vater oder 0 und das Mutterbeet.
            day=e.Day;  // ↳ Setzt day auf e.Day
        }  // ↳ Ende von Schleife über Log
        // Each finished trial leaves at most one note per bed.
        if(Log.Count(e=>e.Kind==BreedingEvent.Trial)>2L*Trials)return false;  // ↳ Liefert false, falls Log.Count(e=>e.Kind==BreedingEvent.Trial…
        foreach(var lot in s.Lots)  // ↳ Verarbeitet jedes lot aus s.Lots
            if(lot.Line!=0&&(!known.TryGetValue(lot.Line,out var line)||line.Crop!=lot.K||line.Founder))return false;  // ↳ Liefert false, falls lot.Line!=0&&(!known.TryGetValue(lot…
        foreach(var r in s.Diary?.Nature?.Beds.Values.AsEnumerable()??[]){  // ↳ Verarbeitet jedes r aus s.Diary?.Nature?.Beds.Values.AsEnumerable(…
            if(r==null)return false;  // ↳ Liefert false, falls r==null
            if(r.Line!=0&&(!known.TryGetValue(r.Line,out var line)||line.Crop!=r.Crop||line.Founder))return false;  // ↳ Liefert false, falls r.Line!=0&&(!known.TryGetValue(r.Line…
            if(r.Sire!=0&&(!known.TryGetValue(r.Sire,out var sire)||sire.Crop!=r.Crop||  // ↳ Liefert false, falls r.Sire!=0&&(!known.TryGetValue(r.Sire…
                sire.Id==(r.Line!=0?r.Line:Lines.Find(l=>l.Founder&&l.Crop==r.Crop)?.Id??0)))return false;  // ↳ Verknüpft die Teilausdrücke mit ==
            if(r.Fruits is {} tags){  // ↳ Gekennzeichnete Kürbisfrüchte verweisen nur auf bekannte Väter derselben Art (BP-038.20).
                int mother=r.Line!=0?r.Line:Lines.Find(l=>l.Founder&&l.Crop==r.Crop)?.Id??0;  // ↳ Die Handelssaat als Mutter ist mit dem ersten Etikett im Zuchtbuch eingetragen.
                if(!Valley.FruitSeedCrop(r.Crop)||mother==0||  // ↳ Etiketten gibt es nur auf Kürbisbeeten mit eingetragener Mutterlinie.
                    tags.Any(t=>t.Sire!=0&&(t.Sire==mother||!known.TryGetValue(t.Sire,out var father)||father.Crop!=r.Crop)))return false;  // ↳ Eigener Pollen steht als 0, nie als Nummer der Mutterlinie.
            }  // ↳ Ende der Etikettprüfung.
        }  // ↳ Ende von Schleife über s.Diary?.Nature?.Beds.Values…
        if(Blooms!=null){  // ↳ Prüft gespeicherte Blühpläne gegen Hof, Tag und Zuchtbuch (BP-038.22).
            if(Blooms.Count is 0 or >PlanRoom)return false;  // ↳ Ein leerer Plan wird nicht gespeichert, mehr als acht sind nicht vorgesehen.
            var beds=new HashSet<int>();  // ↳ Ein Beet trägt höchstens einen geplanten Elternbestand.
            foreach(var p in Blooms)  // ↳ Verarbeitet jeden gespeicherten Plan.
                if(p==null||p.Crop==null||!Valley.BreedCrop(p.Crop)||!Valley.Content.Goods.TryGetValue(p.Crop,out var g)||  // ↳ Nur züchtbare Arten haben einen Blühplan.
                    p.Mother<1||p.Mother>=f.Next||p.Bed<1||p.Bed>=f.Next||p.Mother==p.Bed||!beds.Add(p.Bed)||  // ↳ Mutter und Elternbestand stehen auf zwei verschiedenen Beeten.
                    p.Made<1||p.Made>f.Day||p.Started<1||p.Started>p.Made||p.Sow<p.Made||p.Checked==0&&p.Bloom<p.Sow||  // ↳ Geplant wird am oder nach dem Aussaattag der Mutter, gesät frühestens am Planungstag. Nach der Korrektur ist Sow die tatsächliche Aussaat, ein verspäteter Elternbestand liegt dann hinter dem alten Blühtag.
                    p.Bloom>Math.Max(p.Made,p.Checked)+g.Days+1||p.Checked!=0&&(p.Checked<p.Made||p.Checked>f.Day)||  // ↳ Der angekündigte Blühtag liegt höchstens eine Wachstumsrunde nach Planung oder Korrektur.
                    p.Line<0||p.Line>0&&(!known.TryGetValue(p.Line,out var parent)||parent.Founder||parent.Crop!=p.Crop))return false;  // ↳ Geplant wird Handelssaat oder eine eigene Linie derselben Art.
        }  // ↳ Ende der Planprüfung.
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
    // Handelssorten tragen die festen Erbanlagen ihrer Karte, keinen Stammbaum und keinen Namen. Je Sorte gibt es
    // eine Linie. Ihre Nummern teilen die Folge der Zuchtlinien, ihr Vorrat zählt zum Saatlager der Kultur.
    bool ValidSorts(Farm f,Dictionary<int,Strain> known,Dictionary<string,int> stock){  // ↳ Prüft die Sortenliste beim Laden und nach jeder Änderung.
        var seen=new HashSet<string>();  // ↳ Merkt die bereits geprüften Kartenkennungen.
        foreach(var l in Sorts??[]){  // ↳ Prüft jede gelieferte Sorte.
            if(l==null||l.Variety==null||!seen.Add(l.Variety)||!Valley.Library.TradeVarieties.TryGetValue(l.Variety,out var sort)||  // ↳ Nur bekannte Sorten, jede höchstens einmal.
                l.Crop!=sort.Crop||l.Genes!=Valley.VarietyGenes(sort)||l.Id<1||l.Id>=Next||l.Born<1||l.Born>f.Day||  // ↳ Erbanlagen und Kultur folgen allein der Karte.
                l.Last<0||l.Last>f.Day||l.Last!=0&&l.Last<l.Born||l.Seeds<0||l.Seeds>100_000_000||l.Grade<0||l.Grade>2*l.Seeds||  // ↳ Dieselben Grenzen wie bei Zuchtlinien.
                l.Saved<l.Seeds||l.Sown<0||l.Picked<0||l.Dam!=0||l.Sire!=0||l.Bed!=0||l.Generation!=0||l.Filial!=1||  // ↳ Kein Stammbaum und kein Herkunftsbeet am Hof.
                l.Name!=null||l.NamedOn!=0||l.Founder||l.Mutant||l.Selected!=0||!known.TryAdd(l.Id,l))return false;  // ↳ Keine Nummer doppelt mit einer Zuchtlinie.
            stock[l.Crop]=stock.GetValueOrDefault(l.Crop)+l.Seeds;  // ↳ Der Sortenvorrat ist Teil des Saatlagers der Kultur.
        }  // ↳ Ende der Sortenliste.
        return true;  // ↳ Alle Sorten sind gültig.
    }  // ↳ Ende von ValidSorts
    // Saves without a breeding book may not carry any reference to one.
    internal static bool Unused(State s)=>s.Lots.All(l=>l.Line==0)&&  // ↳ Unused liefert s.Lots.All(l=>l.Line==0)&& (s.Diary?…
        (s.Diary?.Nature?.Beds.Values.All(r=>r is {Line:0,Sire:0,Fruits:null})??true);  // ↳ Ohne Zuchtbuch gibt es auch keine gekennzeichneten Kürbisfrüchte.
}  // ↳ Ende von SeedBank

public sealed record VarietyTraits(int Line,string Crop,string Name,int Generation,int Yield,int Taste,int Pace,int Hardiness,  // ↳ Definiert den Datensatz VarietyTraits
    int Stability,int Rarity,bool Named,bool Own)  // ↳ Übernimmt Stability vom Typ int
{  // ↳ Beginn von VarietyTraits
    public int TasteScore=>Taste*25;  // ↳ TasteScore liefert Taste*25
    // Neutral input for pricing: taste around the trade standard plus one step for a real rarity.
    public int Appeal=>Math.Clamp(Taste-2+(Rarity>=2?1:0),-2,3);  // ↳ Appeal liefert den begrenzten Wert aus (Taste-2+(Rarity>=2?1:0),-2,3)
}  // ↳ Ende von VarietyTraits
public sealed record SeedSource(bool Ok,int Line,string Name,int Free,string Reason);  // ↳ Definiert den Datensatz SeedSource
public sealed record Ancestor(int Depth,string Role,int Id,Strain? Line);  // ↳ Definiert den Datensatz Ancestor
public sealed record BreedingTally(int Lines,int Crosses,int Named,int Stable,int TopGeneration,int Rare,int Mutations,int Trials=0);  // ↳ Definiert den Datensatz BreedingTally
public sealed record BreedingNote(int Day,BreedingEvent Kind,int Line,string Crop,string Name,string Text);  // ↳ Definiert den Datensatz BreedingNote

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    internal const string BookFull="Das Zuchtbuch ist voll. Säe ältere Saatposten aus, damit Linien frei werden.";  // ↳ Initialisiert BookFull mit "Das Zuchtbuch ist voll. Säe ältere…
    Dictionary<int,Strain>? strains;  // ↳ Legt strains vom Typ Dictionary<int,Strain>? an
    SeedBank Seedbook()=>Diary.Bank??=new();  // ↳ Seedbook liefert Diary.Bank??=new()

    public Strain? Line(int id){  // ↳ Definiert Line mit Rückgabetyp Strain?
        if(id<=0||Diary.Bank is not {} bank)return null;  // ↳ Liefert null, falls id<=0||Diary.Bank is not {} bank
        if(strains==null||strains.Count!=bank.Lines.Count+(bank.Sorts?.Count??0))strains=bank.Lines.Concat(bank.Sorts??[]).ToDictionary(l=>l.Id);  // ↳ Zuchtlinien und Handelssorten teilen eine Nummernfolge.
        return strains.GetValueOrDefault(id);  // ↳ Liefert strains.GetValueOrDefault(id)
    }  // ↳ Ende von Line
    // Own lines, newest first. Trade seed is not a line of the farm.
    public IEnumerable<Strain> SeedLines(string? crop=null)=>  // ↳ SeedLines liefert (Diary.Bank?.Lines??[]).Where(l=>!l…
        (Diary.Bank?.Lines??[]).Where(l=>!l.Founder&&(crop==null||l.Crop==crop)).OrderByDescending(l=>l.Id);  // ↳ Ruft OrderByDescending mit l=>l.Id auf
    // Reading never registers the hybrid. Only seed saving and crossing do.
    public Strain TradeSeed(string crop)=>Diary.Bank?.Lines.Find(l=>l.Founder&&l.Crop==crop)??  // ↳ TradeSeed liefert Diary.Bank?.Lines… oder ersatzweise new(){Crop=crop…
        new(){Crop=crop,Genes=Genome.Founder(S.Seed,crop),Founder=true,Filial=1,Born=1};  // ↳ Ergänzt die Deklaration von TradeSeed
    Strain Founder(string crop){  // ↳ Definiert Founder mit Rückgabetyp Strain
        var bank=Seedbook();  // ↳ Initialisiert bank mit Seedbook()
        if(bank.Lines.Find(l=>l.Founder&&l.Crop==crop) is {} known)return known;  // ↳ Liefert known, falls bank.Lines.Find(l=>l.Founder&&l.Crop=…
        var line=new Strain{Id=bank.Next++,Crop=crop,Genes=Genome.Founder(S.Seed,crop),Founder=true,Filial=1,Born=F.Day};  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
        bank.Lines.Add(line);strains=null;  // ↳ Ergänzt line in bank.Lines
        return line;  // ↳ Liefert line
    }  // ↳ Ende von Founder
    Strain? Bred(Tile t)=>History(t) is {Line:>0} r?Line(r.Line):null;  // ↳ Bred liefert je nach History(t) is {Line:>0} r entweder Line(r.Line) oder null
    public Strain StrainOf(Tile t)=>Bred(t)??TradeSeed(t.Crop);  // ↳ StrainOf liefert Bred(t) oder ersatzweise TradeSeed(t.Crop)
    // Seed line of a stand by number. 0 is trade seed, also for crops without own lines.
    public int LineOf(Tile t)=>History(t)?.Line??0;  // ↳ LineOf liefert History(t)?.Line oder ersatzweise 0
    public Strain? PollenOf(Tile t)=>t.RemainingCrop==0&&History(t) is {Sire:>0} r?Line(r.Sire):null;  // ↳ Nach dem ersten Pflücken ist der Spender nur noch ein historischer Verweis, auch in älteren Höfen.
    public string StrainName(Strain line)=>line.Name!=null?$"„{line.Name}“":line.Variety!=null?$"„{SortName(line)}“":line.Trade?"Handelssaat":$"Linie {line.Id}";  // ↳ Eine Handelssorte trägt ihren Namen aus dem Handel.
    public string StrainName(int id)=>Line(id) is {} line?StrainName(line):id==0?"Handelssaat":$"Linie {id}";  // ↳ StrainName liefert je nach Line(id) is {} line entweder StrainName(line) oder id==0?"Handelssaa…
    public string StrainTitle(Strain line)=>Content.Goods[line.Crop].Name+" "+StrainName(line);  // ↳ StrainTitle liefert Content.Goods[line.Crop].Name+" "…
    public static string Standing(Strain line)=>line.Variety!=null?line.Stability==100?"Samenfeste Handelssorte":"F1-Hybride aus dem Handel":  // ↳ Handelssorten nach ihrer Herkunft.
        line.Trade?"Hybridsaat aus dem Handel":  // ↳ Standing liefert je nach line.Trade entweder "Hybridsaat aus… oder line.Name!…
        line.Name!=null?line.Stability==100?"Samenfeste Hofsorte":"Hofsorte":  // ↳ Verknüpft die Teilausdrücke mit !=
        line.Stability==100?"Samenfeste Linie":line.Stability>=SeedBank.NameStability?"Stabile Linie":"Zuchtlinie";  // ↳ Verknüpft die Teilausdrücke mit ==
    public static string RarityName(int rarity)=>rarity switch{0=>"Verbreitet",1=>"Besonders",2=>"Selten",_=>"Rarität"};  // ↳ RarityName liefert den passenden Fall für rarity
    public static string Brief(Strain line)=>string.Join(" · ",Enum.GetValues<Trait>().Select(t=>  // ↳ Brief liefert string.Join(" · ",Enum.GetValues<Trait>()…
        $"{(t==Trait.Hardiness?"Widerstand":Genome.Traits[(int)t])} {line.Score(t)+1}"))+" von 5";  // ↳ Ergänzt die Argumente von Enum.GetValues<Trait>()…
    public string Origin(Strain line)=>line.Variety!=null?VarietyOrigin(line):line.Trade?"Aus dem Handel. Hybridsaat: Der Nachbau spaltet in den Merkmalen auf.":  // ↳ Handelssorten nennen den Fachmarkt statt eines Beets.
        (line.Crossbred?$"Kreuzung · Mutter {StrainName(line.Dam)} × Vater {StrainName(line.Sire)}":$"Selbstung · Mutter {StrainName(line.Dam)}")+  // ↳ Verknüpft die Teilausdrücke mit +
        $" · entstanden an Tag {line.Born} "+(line.Fruit>0?$"aus Frucht {line.Fruit} von Beet {line.Bed}":$"auf Beet {line.Bed}")+  // ↳ Ein Kürbisposten bleibt seiner geöffneten Frucht zugeordnet (BP-038.20).
        (line.Last>line.Born?$" · zuletzt gewonnen an Tag {line.Last}":"");  // ↳ Ergänzt die Deklaration von Origin

    public VarietyTraits? TraitsOf(int line)=>Line(line) is {} strain?Describe(strain):null;  // ↳ TraitsOf liefert je nach Line(line) is {} strain entweder Describe(strain) oder null
    // Trade standard for line 0 and for crops without breeding. Never null for a bed crop.
    public VarietyTraits TraitsOf(string crop,int line=0)=>Line(line) is {} strain&&strain.Crop==crop?Describe(strain):  // ↳ TraitsOf liefert je nach Line(line) is {}… entweder Describe(strain) oder SeedCrop(crop…
        SeedCrop(crop)?Describe(TradeSeed(crop)):new(0,crop,"Handelssaat",0,2,2,2,2,0,0,false,false);  // ↳ Ruft SeedCrop mit crop auf
    public VarietyTraits? TraitsOf(Lot lot)=>Content.Crop(lot.K)?TraitsOf(lot.K,lot.Line):null;  // ↳ TraitsOf liefert je nach Content.Crop(lot.K) entweder TraitsOf(lot.K… oder null
    // Taste on the door round: only own lines of the lot's crop, trade seed and other produce stay neutral.
    // The door price adds it to the household premium and rounds once per piece (Freight.PriceAtDoor).
    public int TastePercent(Lot lot)=>lot.Line>0&&Line(lot.Line) is {Trade:false} strain&&strain.Crop==lot.K?  // ↳ TastePercent liefert je nach lot.Line>0&&Line(lot.Line… entweder Genome.TasteShift… oder 0
        Genome.TasteShift(strain.Score(Trait.Taste)):0;  // ↳ Ruft Genome.TasteShift auf
    VarietyTraits Describe(Strain l)=>new(l.Trade?0:l.Id,l.Crop,StrainName(l),l.Generation,l.Score(Trait.Yield),l.Score(Trait.Taste),  // ↳ Describe liefert eine neue Instanz mit (l.Trade?0:l.Id,l.Crop,StrainName(l),l…
        l.Score(Trait.Pace),l.Score(Trait.Hardiness),l.Stability,l.Rarity,l.Name!=null,!l.Trade);  // ↳ Übergibt l.Score(Trait.Pace)

    public BreedingTally BreedingRecord()=>Diary.Bank is {} b?new(b.Bred,b.Crossed,b.Named,b.Stable,b.Top,b.Rare,b.Mutations,b.Trials):new(0,0,0,0,0,0,0);  // ↳ BreedingRecord liefert je nach Diary.Bank is {} b entweder new(b.Bred,b… oder new(0,0,0,0,0,0,0…
    public IReadOnlyList<BreedingNote> BreedingLog(int line=0){  // ↳ Definiert BreedingLog mit Rückgabetyp IReadOnlyList<BreedingNote>
        var notes=new List<BreedingNote>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<BreedingNote>
        foreach(var e in Diary.Bank?.Log??[]){  // ↳ Verarbeitet jedes e aus Diary.Bank?.Log??[]
            if(line!=0&&e.Line!=line&&!(e.Kind is BreedingEvent.Cross or BreedingEvent.Fruit&&e.Other==line))continue;  // ↳ Auch der Vater einer gekennzeichneten Kürbisfrucht sieht den Eintrag.
            var strain=Line(e.Line);  // ↳ Initialisiert strain mit Line(e.Line)
            string text=e.Kind switch{  // ↳ Initialisiert text mit den passenden Fall für e.Kind
                BreedingEvent.Line=>(strain is {Selected:>0} chosen?$"Neue Linie (Auslese {TraitShort((Trait)(chosen.Selected-1))})":  // ↳ Für BreedingEvent.Line gilt (strain is {Selected:>0} chosen?$"Neue…
                    $"Neue Linie aus {(strain is {Crossbred:true}?"Kreuzung":"Selbstung")}")+$" · {Portions(e.Count)} von Beet {e.Other}"+  // ↳ Ergänzt den Wert für text
                    (strain is {Fruit:>0} fruit?$" · Frucht {fruit.Fruit} einzeln geöffnet":""),  // ↳ Ein Kürbisposten nennt die Frucht, aus der er stammt (BP-038.20).
                BreedingEvent.Seed=>$"{Portions(e.Count)} sortenecht nachgezogen · Beet {e.Other}",  // ↳ Für BreedingEvent.Seed gilt $"{Portions(e.Count)} sortenecht…
                BreedingEvent.Cross=>$"Blüten mit Pollen von {StrainName(e.Other)} bestäubt · Beet {e.Count}",  // ↳ Für BreedingEvent.Cross gilt $"Blüten mit Pollen von {StrainName(e…
                BreedingEvent.Name=>"Als Hofsorte benannt",  // ↳ Für BreedingEvent.Name gilt "Als Hofsorte benannt"
                BreedingEvent.Trial=>TrialText(StrainName(e.Other),TrialMark.Of(e.Count)),  // ↳ Für BreedingEvent.Trial gilt TrialText(StrainName(e.Other),TrialMark.Of…
                BreedingEvent.Discard=>$"{Portions(e.Count)} verworfen",  // ↳ Für BreedingEvent.Discard gilt $"{Portions(e.Count)} verworfen"
                BreedingEvent.Fruit=>(e.Other>0?$"Blüte mit Pollen von {StrainName(e.Other)}":"Blüte mit Pollen der eigenen Linie")+$" von Hand bestäubt und gekennzeichnet · Beet {e.Count}",  // ↳ Hält Vater und Mutterbeet der gekennzeichneten Kürbisfrucht fest.
                _=>"Spontane Mutation entdeckt"  // ↳ Für _ gilt "Spontane Mutation entdeckt"
            };  // ↳ Ende von Schleife über Diary.Bank?.Log??[]
            notes.Add(new(e.Day,e.Kind,e.Line,strain?.Crop??"",StrainName(e.Line),text));  // ↳ Ergänzt new(e.Day,e.Kind,e.Line,strain?… in notes
        }  // ↳ Ende von Schleife über Diary.Bank?.Log??[]
        return notes;  // ↳ Liefert notes
    }  // ↳ Ende von BreedingLog
    static string Portions(int n)=>n==1?"1 Saatportion":$"{n} Saatportionen";  // ↳ Portions liefert je nach n==1 entweder "1 Saatportion" oder $"{n} Saatportion…
    // One line for the breeding book: only what the line did differently from the other bed.
    static string TrialText(string rival,TrialMark m){  // ↳ Definiert TrialText mit Rückgabetyp string
        var parts=new List<string>();  // ↳ Initialisiert parts mit ein neues Objekt vom Typ List<string>
        int units=m.Units-m.Rival,grade=m.Grade-m.RivalGrade,nights=m.Ripe-m.RivalRipe;  // ↳ Legt units, grade, nights vom Typ int an
        if(units!=0)parts.Add($"{(units>0?"+":"−")}{Math.Abs(units)} Stück");  // ↳ Ergänzt $"{(units>0?"+":"−")}{Math.Abs… in parts, falls units!=0
        if(grade!=0)parts.Add(grade>0?"bessere Güte":"geringere Güte");  // ↳ Ergänzt grade>0?"bessere… in parts, falls grade!=0
        if(m.Ripe>0&&m.RivalRipe>0&&nights!=0)parts.Add($"{Math.Abs(nights)} {(Math.Abs(nights)==1?"Nacht":"Nächte")} {(nights<0?"früher":"später")} reif");  // ↳ Ergänzt $"{Math.Abs(nights)} {(Math.Abs… in parts, falls m.Ripe>0&&m.RivalRipe>0&&nights!=0
        return $"Versuch gegen {rival}: "+(parts.Count==0?"kein Unterschied":string.Join(", ",parts));  // ↳ Liefert $"Versuch gegen {rival}: "+(parts.Count=…
    }  // ↳ Ende von TrialText

    // Mother first, then the father of a cross. Older ancestors may have left the book.
    public IReadOnlyList<Ancestor> Pedigree(int id,int depth=SeedBank.Ancestors){  // ↳ Definiert Pedigree mit Rückgabetyp IReadOnlyList<Ancestor>
        var rows=new List<Ancestor>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<Ancestor>
        void Walk(int line,int level,string role){  // ↳ Definiert die lokale Funktion Walk
            var strain=Line(line);  // ↳ Initialisiert strain mit Line(line)
            rows.Add(new(level,role,line,strain));  // ↳ Ergänzt new(level,role,line,strain) in rows
            if(strain==null||level>=depth)return;  // ↳ Beendet den Aufruf, falls strain==null||level>=depth
            if(strain.Dam>0)Walk(strain.Dam,level+1,strain.Crossbred?"Mutter":"Mutter (Selbstung)");  // ↳ Ruft Walk auf, falls strain.Dam>0
            if(strain.Sire>0)Walk(strain.Sire,level+1,"Vater");  // ↳ Ruft Walk auf, falls strain.Sire>0
        }  // ↳ Ende von Walk
        Walk(id,0,"Linie");  // ↳ Ruft Walk auf
        return rows;  // ↳ Liefert rows
    }  // ↳ Ende von Pedigree

    // ---- Seed lots ----------------------------------------------------
    public int OwnSeed(string crop)=>Diary.Bank?.Lines.Concat(Diary.Bank.Sorts??[]).Where(l=>l.Crop==crop).Sum(l=>l.Seeds)??0;  // ↳ Eigene Linien und gekaufte Handelssorten zählen nicht zur Handelssaat.
    public int TradeStock(string crop)=>F.Seeds[crop]-OwnSeed(crop);  // ↳ TradeStock liefert F.Seeds[crop]-OwnSeed(crop)
    static int Queued(IEnumerable<TaskOrder> jobs,string crop,int line)=>jobs.Where(j=>j.Tool=="sow"&&j.K==crop&&j.Line==line).Sum(j=>j.SeedCost);  // ↳ Queued liefert die Summe für jobs.Where(j=>j.Tool=="sow"&&j.K==crop&&j…
    public int FreeOf(string crop,int line)=>FreeOf(crop,line,Player.Jobs);  // ↳ FreeOf liefert FreeOf(crop,line,Player.Jobs)
    // Sowings handed to the staff keep their seed as well.
    int FreeOf(string crop,int line,List<TaskOrder> jobs)=>SeedStock(crop,line)-Queued(jobs.Concat(StaffSowing),crop,line);  // ↳ FreeOf liefert SeedStock(crop,line)-Queued(jobs.Concat…
    int SeedStock(string crop,int line)=>line==0?TradeStock(crop):Line(line) is {} strain&&strain.Crop==crop?strain.Seeds:0;  // ↳ SeedStock liefert je nach line==0 entweder TradeStock(crop) oder Line(line) is {}…
    public int ChosenSeed(string crop)=>Diary.Bank?.Sow.GetValueOrDefault(crop)??0;  // ↳ ChosenSeed liefert Diary.Bank?.Sow… oder ersatzweise 0
    public SeedSource SeedPlan(string crop,int density,double area)=>  // ↳ SeedPlan liefert Source(crop,Planting.For(Content.Goods…
        Source(crop,Planting.For(Content.Goods[crop],density).On(area).Portions,Player.Jobs);  // ↳ Ruft Source auf
    public SeedSource SeedPlan(string crop,int density)=>  // ↳ SeedPlan liefert Source(crop,Planting.For(Content.Goods…
        Source(crop,Planting.For(Content.Goods[crop],density).Portions,Player.Jobs);  // ↳ Ruft Source auf
    // One bed takes its seed from one lot. A chosen lot is never replaced silently.
    SeedSource Source(string crop,int portions,List<TaskOrder> jobs){  // ↳ Definiert Source mit Rückgabetyp SeedSource
        int choice=ChosenSeed(crop);  // ↳ Initialisiert choice mit ChosenSeed(crop)
        if(choice!=0){  // ↳ Führt den Zweig aus, wenn choice!=0
            int left=FreeOf(crop,choice,jobs);  // ↳ Initialisiert left mit FreeOf(crop,choice,jobs)
            string name=StrainName(choice);  // ↳ Initialisiert name mit StrainName(choice)
            return left>=portions?new(true,choice,name,left,""):new(false,choice,name,left,  // ↳ Liefert je nach left>=portions entweder new(true,choice… oder new(false,choice…
                $"Von {name} {(left==1?"ist nur noch 1 Portion":$"sind nur noch {left} Portionen")} frei. In der Saatgutbank eine andere Saat wählen.");  // ↳ Übergibt $"Von {name} {(left==1?"ist nur noch 1…
        }  // ↳ Ende von Bedingung choice!=0
        int trade=FreeOf(crop,0,jobs);  // ↳ Initialisiert trade mit FreeOf(crop,0,jobs)
        if(trade>=portions)return new(true,0,"Handelssaat",trade,"");  // ↳ Liefert eine neue Instanz mit (true,0,"Handelssaat",trade,""), falls trade>=portions
        foreach(var line in (Diary.Bank?.Sorts??[]).Concat(Diary.Bank?.Lines??[]).Where(l=>l.Crop==crop&&l.Seeds>0)){  // ↳ Nach der Handelssaat zuerst gekaufte Sorten, dann eigene Saatposten.
            int left=FreeOf(crop,line.Id,jobs);  // ↳ Initialisiert left mit FreeOf(crop,line.Id,jobs)
            if(left>=portions)return new(true,line.Id,StrainName(line),left,"");  // ↳ Liefert eine neue Instanz mit (true,line.Id,StrainName(line),left,""), falls left>=portions
        }  // ↳ Ende von Schleife über (Diary.Bank?.Lines??[])…
        return new(false,0,"Handelssaat",trade,"Die freien Portionen liegen in verschiedenen Saatposten. Ein Beet braucht Saat aus einem Posten.");  // ↳ Liefert eine neue Instanz mit (false,0,"Handelssaat",trade,"Die freien…
    }  // ↳ Ende von Source
    public Result ChooseSeed(string crop,int line){  // ↳ Definiert ChooseSeed mit Rückgabetyp Result
        if(!Content.Crop(crop))return No("Keine Beetkultur.");  // ↳ Meldet die Ablehnung „Keine Beetkultur.“, falls !Content.Crop(crop)
        string name=Content.Goods[crop].Name;  // ↳ Initialisiert name mit Content.Goods[crop].Name
        if(line==0){  // ↳ Führt den Zweig aus, wenn line==0
            if(Diary.Bank?.Sow.Remove(crop)==true)Revision++;  // ↳ Erhöht Revision um eins, falls Diary.Bank?.Sow.Remove(crop)==true
            return Yes($"{name} · Aussaat nach Vorrat: zuerst Handelssaat, dann eigene Saatposten.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung line==0
        if(Line(line) is not {Founder:false} strain||strain.Crop!=crop)return No("Diese Linie steht nicht im Zuchtbuch.");  // ↳ Meldet die Ablehnung „Diese Linie steht nicht im Zuchtbuch.“, falls Line(line) is not {Founder:false}…
        if(strain.Seeds==0)return No($"Von {StrainName(strain)} liegt keine Saat in der Saatgutbank.");  // ↳ Ruft No auf, falls strain.Seeds==0
        Seedbook().Sow[crop]=line;Revision++;  // ↳ Setzt Seedbook().Sow[crop] auf line
        return Yes($"{name} · nächste Aussaat mit {StrainName(strain)} ({Portions(strain.Seeds)}).");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ChooseSeed
    // Nur ungebundene Saatportionen dürfen verfallen. Die Linie bleibt mit ihren Zählern
    // und der ganzen Geschichte im Zuchtbuch. Der Saatwert geht als Verlust in die Betriebsrechnung ein.
    public Result CanDiscardSeed(int line){  // ↳ Definiert CanDiscardSeed mit Rückgabetyp Result
        if(Line(line) is not {Founder:false} strain)return No("Verwerfen lassen sich nur eigene Saatposten, keine Handelssaat.");  // ↳ Ruft No auf, falls Line(line) is not {Founder:false} strain
        if(strain.Seeds==0)return No($"Von {StrainName(strain)} liegt keine Saat in der Saatgutbank.");  // ↳ Ruft No auf, falls strain.Seeds==0
        int free=FreeOf(strain.Crop,line),held=strain.Seeds-free;  // ↳ Legt free, held vom Typ int an
        if(free<=0)return No($"{StrainName(strain)}: "+(strain.Seeds==1?"Die einzige Portion ist für eine geplante Aussaat vorgemerkt.":$"Alle {Portions(strain.Seeds)} sind für geplante Aussaaten vorgemerkt.")+" Erst die Aussaat streichen.");  // ↳ Ohne freie Saat der Linie keine Abgabe, eine einzelne Portion ohne „Alle“.
        return Yes($"{Portions(free)} von {StrainName(strain)} verwerfen. "+  // ↳ Ruft Yes auf
            (held>0?$"{Portions(held)} {(held==1?"bleibt":"bleiben")} für geplante Aussaaten. ":"")+"Die Linie bleibt im Zuchtbuch.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von CanDiscardSeed
    public Result DiscardSeed(int line){  // ↳ Verwirft nur ungebundene Saat und erhält die Zuchtlinie im Stammbaum.
        var check=CanDiscardSeed(line);  // ↳ Initialisiert check mit CanDiscardSeed(line)
        if(!check.Ok)return check;  // ↳ Liefert check, falls !check.Ok
        var strain=Line(line)!;  // ↳ Initialisiert strain mit Line(line)!
        string crop=strain.Crop;  // ↳ Initialisiert crop mit strain.Crop
        _=Books; // Vor dem Abgang den bisherigen Bestand bewerten.  // ↳ Setzt _ auf Books
        int free=FreeOf(crop,line),before=Supply(crop);  // ↳ Reservierte Portionen bleiben im Posten.
        strain.Take(free);F.Seeds[crop]-=free;  // ↳ Lagerzeit und Güte anteilig ausbuchen.
        if(strain.Seeds==0&&ChosenSeed(crop)==line)Diary.Bank!.Sow.Remove(crop);  // ↳ Entfernt crop aus Diary.Bank!.Sow, falls strain.Seeds==0&&ChosenSeed(crop)==line
        DropInput(crop,before);  // ↳ Ruft DropInput auf
        Note(BreedingEvent.Discard,line,0,free);  // ↳ Ruft Note auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{Portions(free)} von {StrainName(strain)} verworfen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ChooseSeed
    internal bool ValidSeedOrders(){  // ↳ Definiert ValidSeedOrders mit Rückgabetyp bool
        foreach(var j in Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow")){  // ↳ Verarbeitet jedes j aus Player.Jobs.Concat(StaffSowing).Where(j=>j…
            if(F.Find(j.Id) is not {} bed||!Content.Crop(j.K)||!Planting.Valid(j.Density)||  // ↳ Liefert false, falls F.Find(j.Id) is not {} bed||!Content…
               (j.SeedPoints!=null||j.SpotCount!=0?!Player.Jobs.Contains(j)||!ValidPointOrder(j):  // ↳ Bei Punktsaat gelten die geprüfte Punktzahl und die tatsächlich reservierten Portionen.
                j.SeedCost!=Planting.For(Content.Goods[j.K],j.Density).On(bed.SquareMetres).Portions))return false;  // ↳ Für Reihen bleibt das vollständige Saatmuster maßgeblich.
        }  // ↳ Ende von Schleife über Player.Jobs.Concat…
        foreach(var lot in Player.Jobs.Concat(StaffSowing).Where(j=>j.Tool=="sow").GroupBy(j=>(j.K,j.Line))){  // ↳ Verarbeitet jedes lot aus Player.Jobs.Concat(StaffSowing).Where(j=>j…
            if(lot.Key.Line!=0&&Line(lot.Key.Line) is not {Founder:false} strain)return false;  // ↳ Liefert false, falls lot.Key.Line!=0&&Line(lot.Key.Line) is…
            if(FreeOf(lot.Key.K,lot.Key.Line,Player.Jobs)<0)return false;  // ↳ Liefert false, falls FreeOf(lot.Key.K,lot.Key.Line,Player…
        }  // ↳ Ende von Schleife über Player.Jobs.Concat…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidSeedOrders
    bool SeedAtHand(TaskOrder j)=>SeedStock(j.K,j.Line)>=j.SeedCost;  // ↳ SeedAtHand liefert SeedStock(j.K,j.Line)>=j.SeedCost
    void SeedIn(Strain line,int portions,int grade,Tile bed){  // ↳ Definiert die Aktion SeedIn
        line.Seeds+=portions;line.Grade+=portions*grade;line.Saved+=portions;line.Last=F.Day;  // ↳ Ergänzt line.Seeds um portions
    }  // ↳ Ende von SeedIn
    void SeedOut(string crop,int line,int portions){  // ↳ Definiert die Aktion SeedOut
        if(Line(line) is not {} strain)return; // Trade seed is the rest of F.Seeds.  // ↳ Beendet den Aufruf, falls Line(line) is not {} strain
        strain.Take(portions);strain.Sown++;  // ↳ Nur der auf dem Beet verwendete Anteil verlässt die Saatgutbank.
        if(strain.Seeds==0&&ChosenSeed(crop)==line)Diary.Bank!.Sow.Remove(crop);  // ↳ Entfernt crop aus Diary.Bank!.Sow, falls strain.Seeds==0&&ChosenSeed(crop)==line
    }  // ↳ Ende von SeedOut

    // ---- Lines ---------------------------------------------------------
    void Note(BreedingEvent kind,int line,int other=0,int count=0){  // ↳ Definiert die Aktion Note
        var log=Seedbook().Log;  // ↳ Initialisiert log mit Seedbook().Log
        log.Add(new(F.Day,kind,line,other,count));  // ↳ Ergänzt new(F.Day,kind,line,other,count) in log
        if(log.Count>SeedBank.History)log.RemoveAt(0);  // ↳ Ruft log.RemoveAt mit 0 auf, falls log.Count>SeedBank.History
    }  // ↳ Ende von Note
    HashSet<int> LinesInUse(){  // ↳ Definiert LinesInUse mit Rückgabetyp HashSet<int>
        var bank=Diary.Bank!;  // ↳ Initialisiert bank mit Diary.Bank!
        var keep=new HashSet<int>();  // ↳ Initialisiert keep mit ein neues Objekt vom Typ HashSet<int>
        foreach(var l in bank.Lines)if(l.Founder||l.Seeds>0||l.Name!=null)keep.Add(l.Id);  // ↳ Verarbeitet jedes l aus bank.Lines
        foreach(var r in Diary.Nature?.Beds.Values.AsEnumerable()??[]){  // ↳ Verarbeitet jedes r aus Diary.Nature?.Beds.Values.AsEnumerable()??…
            if(r.Line>0)keep.Add(r.Line);  // ↳ Ergänzt r.Line in keep, falls r.Line>0
            if(r.Sire>0)keep.Add(r.Sire);  // ↳ Ergänzt r.Sire in keep, falls r.Sire>0
            foreach(var tag in r.Fruits??[])if(tag.Sire>0)keep.Add(tag.Sire);  // ↳ Väter gekennzeichneter Kürbisfrüchte bleiben bis zum Öffnen im Zuchtbuch.
        }  // ↳ Ende von Schleife über Diary.Nature?.Beds.Values…
        foreach(var plan in bank.Blooms??[])if(plan.Line>0)keep.Add(plan.Line);  // ↳ Eine für einen Blühplan vorgesehene Linie bleibt im Zuchtbuch.
        foreach(var lot in S.Lots)if(lot.Line>0)keep.Add(lot.Line);  // ↳ Verarbeitet jedes lot aus S.Lots
        foreach(var j in Player.Jobs)if(j.Line>0)keep.Add(j.Line);  // ↳ Verarbeitet jedes j aus Player.Jobs
        foreach(int id in bank.Sow.Values)keep.Add(id);  // ↳ Verarbeitet jedes id aus bank.Sow.Values
        var frontier=keep.ToList();  // ↳ Initialisiert frontier mit eine Liste aus keep
        for(int depth=0;depth<SeedBank.Ancestors&&frontier.Count>0;depth++){  // ↳ Wiederholt den Schritt, solange depth<SeedBank.Ancestors&&frontier.Count>0
            var next=new List<int>();  // ↳ Initialisiert next mit ein neues Objekt vom Typ List<int>
            foreach(int id in frontier){  // ↳ Verarbeitet jedes id aus frontier
                if(Line(id) is not {} l)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Line(id) is not {} l
                if(l.Dam>0&&keep.Add(l.Dam))next.Add(l.Dam);  // ↳ Ergänzt l.Dam in next, falls l.Dam>0&&keep.Add(l.Dam)
                if(l.Sire>0&&keep.Add(l.Sire))next.Add(l.Sire);  // ↳ Ergänzt l.Sire in next, falls l.Sire>0&&keep.Add(l.Sire)
            }  // ↳ Ende von Schleife über frontier
            frontier=next;  // ↳ Setzt frontier auf next
        }  // ↳ Ende von Zählschleife
        return keep;  // ↳ Liefert keep
    }  // ↳ Ende von LinesInUse
    // Used-up lines without a name leave the book, oldest first. Lines in
    // stock, on a bed, in a stored lot or within three generations stay.
    void TidyBook(int target){  // ↳ Definiert die Aktion TidyBook
        var bank=Diary.Bank!;  // ↳ Initialisiert bank mit Diary.Bank!
        if(bank.Lines.Count<=target)return;  // ↳ Beendet den Aufruf, falls bank.Lines.Count<=target
        var keep=LinesInUse();  // ↳ Initialisiert keep mit LinesInUse()
        int spare=bank.Lines.Count-target;  // ↳ Initialisiert spare mit bank.Lines.Count-target
        var gone=bank.Lines.Where(l=>!keep.Contains(l.Id)).Take(spare).Select(l=>l.Id).ToHashSet();  // ↳ Initialisiert gone mit bank.Lines.Where(l=>!keep.Contains(l.Id))…
        if(gone.Count==0)return;  // ↳ Beendet den Aufruf, falls gone.Count==0
        bank.Lines.RemoveAll(l=>gone.Contains(l.Id));strains=null;  // ↳ Ruft bank.Lines.RemoveAll mit l=>gone.Contains(l.Id) auf
        foreach(string key in bank.Broods.Keys.ToArray()){  // ↳ Verarbeitet jedes key aus bank.Broods.Keys.ToArray()
            int cut=key.IndexOf(':');  // ↳ Initialisiert cut mit key.IndexOf(':')
            if(gone.Contains(int.Parse(key.AsSpan(0,cut)))||gone.Contains(int.Parse(key.AsSpan(cut+1))))bank.Broods.Remove(key);  // ↳ Entfernt key aus bank.Broods, falls gone.Contains(int.Parse(key.AsSpan(0,cut…
        }  // ↳ Ende von Schleife über bank.Broods.Keys.ToArray()
    }  // ↳ Ende von TidyBook
    // A family needs at most the registered hybrid and one new line. Asking
    // changes nothing: only seed saving and crossing tidy the book.
    // Geöffnete Kürbisfrüchte brauchen eine neue Linie je Frucht (lines).
    bool BookRoom(bool tidy=false,int lines=1){  // ↳ Definiert BookRoom mit Rückgabetyp bool
        if(Diary.Bank is not {} bank||bank.Lines.Count+1+lines<=SeedBank.Room)return true;  // ↳ Platz für die eingetragene Handelssaat und alle neuen Linien.
        if(tidy){TidyBook(SeedBank.Tidy);return bank.Lines.Count+1+lines<=SeedBank.Room;}  // ↳ Erst das Aufräumen entscheidet bei vollem Buch.
        var keep=LinesInUse();  // ↳ Initialisiert keep mit LinesInUse()
        return bank.Lines.Any(l=>!keep.Contains(l.Id));  // ↳ Liefert ob es einen Treffer in bank.Lines gibt
    }  // ↳ Ende von BookRoom
    // ---- Selection --------------------------------------------------------
    // The trait seed of a crop is selected on, or none. Kept in the seed bank, changed only by the player.
    public Trait? Selection(string crop)=>Diary.Bank?.Select?.GetValueOrDefault(crop) is int k and >0?(Trait)(k-1):null;  // ↳ Selection liefert je nach Diary.Bank?.Select?… entweder (Trait)(k-1) oder null
    public static string TraitShort(Trait t)=>t==Trait.Hardiness?"Widerstand":Genome.Traits[(int)t];  // ↳ TraitShort liefert je nach t==Trait.Hardiness entweder "Widerstand" oder Genome.Traits[…
    public Result SetSelection(string crop,Trait? trait){  // ↳ Definiert SetSelection mit Rückgabetyp Result
        if(!SeedCrop(crop))return No($"{(Content.Goods.TryGetValue(crop,out var g)?g.Name:crop)} bildet hier kein Saatgut. Auslesen kannst du Erbse und Buschbohne.");  // ↳ Ruft No auf, falls !SeedCrop(crop)
        if(Selection(crop)==trait)return No(trait==null?"Für diese Art ist keine Auslese gewählt.":"Diese Auslese ist bereits gewählt.");  // ↳ Ruft No auf, falls Selection(crop)==trait
        var bank=Seedbook();  // ↳ Initialisiert bank mit Seedbook()
        string name=Content.Goods[crop].Name;  // ↳ Initialisiert name mit Content.Goods[crop].Name
        if(trait is {} chosen)(bank.Select??=[])[crop]=(int)chosen+1;  // ↳ Setzt (bank.Select??=[])[crop] auf (int)chosen+1, falls trait is {} chosen
        else if(bank.Select!=null&&bank.Select.Remove(crop)&&bank.Select.Count==0)bank.Select=null;  // ↳ Sonst gilt die Bedingung bank.Select!=null&&bank.Select.Remove(crop…
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes(trait is {} on?$"Auslese für {name} auf {Genome.Traits[(int)on]}. Beim Saatgewinnen bleibt der beste von {SelectionPool} Nachkommen, dafür eine Saatportion weniger."+  // ↳ Ruft Yes auf
            (SelectionOutlook() is {Length:>0} later?" "+later:""):  // ↳ Ergänzt die Argumente von Yes
            $"Auslese für {name} aufgehoben. Jede Saatgewinnung bringt wieder die volle Saat.");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von SetSelection
    // Bleibende Auszeichnungen in der Chronik sorgen dafür, dass die Auswahl nicht kleiner wird.
    public int SelectionPool=>Math.Max(Genome.PoolAt(Standing().Rank),SkillPool);  // ↳ Rang oder Gärtnern-Stufe, der größere Wert gilt (BP-038.10, BP-094.07).
    // Gibt den nächsten Rang mit größerer Auswahl zurück, am höchsten Rang −1.
    public int SelectionRank(){  // ↳ Definiert SelectionRank mit Rückgabetyp int
        int rank=Standing().Rank;  // ↳ Initialisiert rank mit Standing().Rank
        for(int r=rank+1;r<HonourBook.Ranks.Length;r++)if(Genome.PoolAt(r)>SelectionPool)return r;  // ↳ Nur ein Rang, der mehr als die heutige Auswahl bietet, auch wenn das Gärtnern sie schon vergrößert hat.
        return -1;  // ↳ Liefert -1
    }  // ↳ Ende von SelectionRank
    public string SelectionOutlook()=>SelectionRank() is var next&&next>=0?$"Ab dem Rang {HonourBook.Ranks[next].Title} von {Genome.PoolAt(next)}.":"";  // ↳ SelectionOutlook liefert je nach SelectionRank() is var… entweder $"Ab dem Rang… oder ""
    // Selection on this stand: chosen for its crop and something to choose from. A selfed line that
    // breeds true gives the same child three times, so it keeps its full seed. A stand with a single
    // seed portion has nothing to spare and gives it without selection.
    public Trait? Selecting(Tile t)=>Selection(t.Crop) is {} trait&&Game.HarvestUnits(t)>=2&&  // ↳ Selecting liefert je nach Selection(t.Crop) is {}… entweder trait oder null
        (History(t) is {Sire:>0}||StrainOf(t).Stability<100)?trait:null;  // ↳ Ergänzt die Deklaration von Selecting
    // Seed portions a stand gives. Selection discards the weaker plants: one portion less.
    // Kürbis gibt je gekennzeichneter Frucht eine Portion (BP-038.20).
    public int SeedPortions(Tile t)=>FruitSeedBed(t)?History(t)!.Fruits!.Count:Game.HarvestUnits(t)-(Selecting(t)!=null?1:0);  // ↳ SeedPortions liefert Game.HarvestUnits(t)-(Selecting(t)!…
    public Result CanSaveSeed(Tile t){  // ↳ Definiert CanSaveSeed mit Rückgabetyp Result
        if(t.Crop=="")return No("Auf diesem Beet wächst nichts.");  // ↳ Meldet die Ablehnung „Auf diesem Beet wächst nichts.“, falls t.Crop==""
        if(FruitSeedCrop(t.Crop))return CanOpenFruits(t);  // ↳ Kürbissaat entsteht nur aus gekennzeichneten Früchten (BP-038.20).
        if(!SeedCrop(t.Crop))return No($"{Content.Goods[t.Crop].Name} bildet hier kein Saatgut. Eigene Saat gewinnst du bisher von Erbse und Buschbohne.");  // ↳ Ruft No auf, falls !SeedCrop(t.Crop)
        if(!t.Ready)return No("Erst reifen lassen. Danach bleiben die Hülsen zwei Nächte für die Saat stehen.");  // ↳ Ruft No auf, falls !t.Ready
        if(t.RemainingCrop>0)return No("Nach der Teilernte ist keine Saatgewinnung mehr möglich. Ernte die übrigen Hülsen frisch.");  // ↳ Warten oder mehr Platz im Saatlager können die Entscheidung nicht rückgängig machen.
        if(t.Ripening<2)return No(t.Ripening==1?"Reife Hülsen noch eine Nacht stehen lassen.":"Reife Hülsen zwei Nächte stehen lassen.");  // ↳ Ruft No auf, falls t.Ripening<2
        if(!SeedReady(t))return No("Das Saatlager ist voll.");  // ↳ Meldet die Ablehnung „Das Saatlager ist voll.“, falls !SeedReady(t)
        if(!BookRoom())return No(BookFull);  // ↳ Ruft No mit BookFull auf, falls !BookRoom()
        return Yes($"{Portions(SeedPortions(t))} statt Frischernte"+(Selecting(t) is {} chosen?$" · Auslese {TraitShort(chosen)}":""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von CanSaveSeed
    Strain Progeny(Tile t,int pool,out bool fresh){  // ↳ Definiert Progeny mit Rückgabetyp Strain
        var record=History(t);  // ↳ Initialisiert record mit History(t)
        var dam=Bred(t)??Founder(t.Crop);  // ↳ Initialisiert dam mit Bred(t) oder ersatzweise Founder(t.Crop)
        var sire=record is {Sire:>0}?Line(record.Sire):null;  // ↳ Initialisiert sire mit je nach record is {Sire:>0} entweder Line(record.Sire) oder null
        var bank=Seedbook();  // ↳ Initialisiert bank mit Seedbook()
        var choice=Selecting(t);  // ↳ Initialisiert choice mit Selecting(t)
        var child=Draw(t.Crop,dam,sire,choice,pool);  // ↳ Zieht die nächste Familie dieses Elternpaars.
        fresh=false;  // ↳ Setzt fresh auf false
        if(bank.Lines.Count>SeedBank.Tidy)TidyBook(SeedBank.Tidy);  // ↳ Ruft TidyBook mit SeedBank.Tidy auf, falls bank.Lines.Count>SeedBank.Tidy
        // A selfed child with the mother's genes is the mother's line: it breeds true.
        if(sire==null&&!dam.Founder&&child.Genes==dam.Genes)return dam;  // ↳ Liefert dam, falls sire==null&&!dam.Founder&&genes==dam…
        if(bank.Lines.Find(l=>l.Dam==dam.Id&&l.Sire==(sire?.Id??0)&&l.Genes==child.Genes) is {} sibling)return sibling;  // ↳ Liefert sibling, falls bank.Lines.Find(l=>l.Dam==dam.Id&&l.Sire…
        fresh=true;  // ↳ Erst jetzt entsteht eine neue Linie.
        return NewLine(t,dam,sire,child,choice);  // ↳ Trägt die neue Linie mit Stammbaum ein.
    }  // ↳ Ende von Progeny
    // Gleiche Eltern, Welt und Folgenummer geben dasselbe Kind, auch nach dem Laden.
    (int Genes,bool Mutant) Draw(string crop,Strain dam,Strain? sire,Trait? choice,int pool){  // ↳ Gemeinsamer Zug für Saat ganzer Beete und einzelner Kürbisfrüchte.
        var bank=Seedbook();  // ↳ Die Folgenummern stehen im Zuchtbuch.
        string pair=SeedBank.Pair(dam.Id,sire?.Id??0);  // ↳ Initialisiert pair mit SeedBank.Pair(dam.Id,sire?.Id??0)
        int brood=bank.Broods.GetValueOrDefault(pair);  // ↳ Initialisiert brood mit bank.Broods.GetValueOrDefault(pair)
        bank.Broods[pair]=brood+1;  // ↳ Setzt bank.Broods[pair] auf brood+1
        return choice is {} trait?Genome.Selected(S.Seed,crop,dam.Genes,(sire??dam).Genes,brood,trait,pool):  // ↳ Mit Auslese bleibt der beste Nachkomme.
            Genome.Offspring(S.Seed,crop,dam.Genes,(sire??dam).Genes,brood);  // ↳ Ruft Genome.Offspring auf
    }  // ↳ Ende von Draw
    // Neue Linie mit Mutter, Vater, Generation und Herkunftsbeet. Die Lebenszähler steigen nur hier.
    Strain NewLine(Tile t,Strain dam,Strain? sire,(int Genes,bool Mutant) child,Trait? choice,int fruit=0){  // ↳ Gemeinsamer Eintrag für Saatgewinnung und geöffnete Früchte.
        var bank=Seedbook();  // ↳ Initialisiert bank mit Seedbook()
        var line=new Strain{Id=bank.Next++,Crop=t.Crop,Genes=child.Genes,Dam=dam.Id,Sire=sire?.Id??0,  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
            Generation=Math.Max(dam.Generation,sire?.Generation??0)+1,Filial=sire!=null?1:dam.Filial+1,  // ↳ Setzt Generation auf Math.Max(dam.Generation,sire?…
            Born=F.Day,Bed=t.Id,Mutant=child.Mutant,Selected=choice is {} chosen?(int)chosen+1:0,Fruit=fruit};  // ↳ Kürbisposten tragen die Nummer ihrer Frucht.
        bank.Lines.Add(line);strains=null;  // ↳ Ergänzt line in bank.Lines
        bank.Bred++;bank.Top=Math.Max(bank.Top,line.Generation);  // ↳ Erhöht bank.Bred um eins
        if(line.Stability==100)bank.Stable++;  // ↳ Erhöht bank.Stable um eins, falls line.Stability==100
        if(line.Rarity>=2)bank.Rare++;  // ↳ Erhöht bank.Rare um eins, falls line.Rarity>=2
        if(child.Mutant)bank.Mutations++;  // ↳ Erhöht bank.Mutations um eins, falls mutant
        return line;  // ↳ Liefert line
    }  // ↳ Ende von NewLine

    // ---- Names ----------------------------------------------------------
    public static string CleanName(string text)=>string.Join(' ',string.Concat(text.Where(c=>  // ↳ CleanName liefert je nach string.Join(' ',string… entweder joined[..SeedBank… oder joined
        !char.IsControl(c)&&!char.IsSurrogate(c)&&c is not ('„' or '“' or '”' or '"' or '|'))).Split(' ',StringSplitOptions.RemoveEmptyEntries))  // ↳ Verknüpft die Teilausdrücke mit &&
        is var joined&&joined.Length>SeedBank.NameLength?joined[..SeedBank.NameLength].TrimEnd():joined;  // ↳ Ergänzt die Deklaration von CleanName
    public Result CanName(Strain line)=>line.Variety!=null?No("Eine Handelssorte trägt ihren Namen aus dem Handel. Benennen lässt sich nur eigene Saat."):  // ↳ Der Sortenname aus dem Fachmarkt bleibt.
        line.Trade?No("Handelssaat lässt sich nicht benennen."+(SeedCrop(line.Crop)?" Gewinne zuerst eigenes Saatgut.":"")):  // ↳ Eigenes Saatgut gibt es nur bei Erbse und Buschbohne.
        line.Stability<SeedBank.NameStability?No($"Ein Sortenname braucht {SeedBank.NameStability} % Stabilität, diese Linie hat {line.Stability} %. Weiter auslesen und Saat gewinnen."):  // ↳ Verknüpft die Teilausdrücke mit <
        Yes("");  // ↳ Ruft Yes mit "" auf
    public Result NameLine(int id,string name){  // ↳ Definiert NameLine mit Rückgabetyp Result
        if(Line(id) is not {} line)return No("Diese Linie steht nicht im Zuchtbuch.");  // ↳ Meldet die Ablehnung „Diese Linie steht nicht im Zuchtbuch.“, falls Line(id) is not {} line
        var allowed=CanName(line);  // ↳ Initialisiert allowed mit CanName(line)
        if(!allowed.Ok)return allowed;  // ↳ Liefert allowed, falls !allowed.Ok
        string clean=CleanName(name);  // ↳ Initialisiert clean mit CleanName(name)
        if(clean.Length<2)return No("Der Sortenname braucht mindestens zwei Zeichen.");  // ↳ Meldet die Ablehnung „Der Sortenname braucht mindestens zwei Zeichen.“, falls clean.Length<2
        if(line.Name==clean)return No("Die Sorte trägt diesen Namen bereits.");  // ↳ Meldet die Ablehnung „Die Sorte trägt diesen Namen bereits.“, falls line.Name==clean
        var bank=Diary.Bank!;  // ↳ Initialisiert bank mit Diary.Bank!
        if(bank.Lines.Any(l=>l!=line&&string.Equals(l.Name,clean,StringComparison.OrdinalIgnoreCase)))  // ↳ Meldet die Ablehnung „Diesen Namen trägt bereits eine andere Sorte.“, falls bank.Lines.Any(l=>l!=line&&string.Equals…
            return No("Diesen Namen trägt bereits eine andere Sorte.");  // ↳ Meldet die Ablehnung „Diesen Namen trägt bereits eine andere Sorte.“
        bool first=line.Name==null;  // ↳ Initialisiert first mit line.Name==null
        line.Name=clean;  // ↳ Setzt line.Name auf clean
        if(first){line.NamedOn=F.Day;bank.Named++;Note(BreedingEvent.Name,line.Id);}  // ↳ Führt den Zweig aus, wenn first
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{StrainTitle(line)} · {Standing(line)}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von NameLine
    public string SuggestName(Strain line){  // ↳ Definiert SuggestName mit Rückgabetyp string
        var best=Enum.GetValues<Trait>().MaxBy(t=>line.Score(t)*4+3-(int)t);  // ↳ Initialisiert best mit Enum.GetValues<Trait>().MaxBy(t=>line…
        string lead=best switch{Trait.Yield=>"Reiche",Trait.Taste=>"Süße",Trait.Pace=>"Frühe",_=>"Robuste"};  // ↳ Initialisiert lead mit den passenden Fall für best
        bool first=Genome.Recessive(line.Genes,0),second=Genome.Recessive(line.Genes,1);  // ↳ Legt first, second vom Typ bool an
        string noun=line.Crop=="pea"?second?"Goldschote":first?"Schneeblüte":line.Id%2==0?"Hofperle":"Talerbse":  // ↳ Initialisiert noun mit je nach line.Crop=="pea" entweder second?"Goldschot… oder first?"Butterbohn…
            line.Crop=="pumpkin"?first?"Ölkürbis":second?"Glattblatt":line.Id%2==0?"Hofkürbis":"Talkürbis":  // ↳ Kürbislinien heißen nach Kern, Blatt oder Hof.
            first?"Butterbohne":second?"Perlbohne":line.Id%2==0?"Hofbohne":"Talbohne";  // ↳ Ergänzt den Wert für noun
        string name=lead+" "+noun;  // ↳ Initialisiert name mit lead+" "+noun
        string[] ranks=[""," II"," III"," IV"," V"," VI"," VII"," VIII"];  // ↳ Initialisiert ranks mit [""," II"," III"," IV"," V"," VI"," VII","…
        foreach(string rank in ranks)  // ↳ Verarbeitet jedes rank aus ranks
            if(!(Diary.Bank?.Lines.Any(l=>l!=line&&string.Equals(l.Name,name+rank,StringComparison.OrdinalIgnoreCase))??false))return name+rank;  // ↳ Liefert name+rank, falls !(Diary.Bank?.Lines.Any(l=>l!…
        return $"{name} {line.Id}";  // ↳ Liefert $"{name} {line.Id}"
    }  // ↳ Ende von SuggestName

    // ---- Crossing ---------------------------------------------------------
    public bool InBloom(Tile t)=>t.Crop!=""&&!t.Ready&&t.Age==Content.Goods[t.Crop].Days-1;  // ↳ InBloom liefert t.Crop!=""&&!t.Ready&&t.Age==Content.Goods…
    static string BloomHint(Tile t,string who){  // ↳ Definiert BloomHint mit Rückgabetyp string
        if(t.Ready)return $"{who} ist verblüht. Gekreuzt wird nur am Blühtag, einen Tag vor der Reife.";  // ↳ Liefert $"{who} ist verblüht. Gekreuzt wird nur am…, falls t.Ready
        int nights=Content.Goods[t.Crop].Days-1-t.Age;  // ↳ Initialisiert nights mit Content.Goods[t.Crop].Days-1-t.Age
        return $"{who} blüht noch nicht. Bei ausreichend Wasser in {(nights==1?"einer Nacht":nights+" Nächten")}.";  // ↳ Liefert $"{who} blüht noch nicht. Bei ausreichend…
    }  // ↳ Ende von BloomHint
    // The seed parent: an own flowering bed of a breedable crop that is not pollinated yet.
    public Result CanMother(Tile mother){  // ↳ Definiert CanMother mit Rückgabetyp Result
        if(By(mother.Id) is not {Grows:true,Owner:0})return No("Wähle ein eigenes Beet als Mutter.");  // ↳ Meldet die Ablehnung „Wähle ein eigenes Beet als Mutter.“, falls By(mother.Id) is not {Grows:true…
        if(mother.Crop=="")return No("Auf dem Mutterbeet wächst nichts.");  // ↳ Meldet die Ablehnung „Auf dem Mutterbeet wächst nichts.“, falls mother.Crop==""
        string name=Content.Goods[mother.Crop].Name;  // ↳ Initialisiert name mit Content.Goods[mother.Crop].Name
        if(!SeedCrop(mother.Crop))return No($"{name} lässt sich noch nicht züchten. Bisher gelingt das mit Erbse und Buschbohne.");  // ↳ Ruft No auf, falls !SeedCrop(mother.Crop)
        if(!InBloom(mother))return No(BloomHint(mother,"Die Mutterpflanze"));  // ↳ Ruft No mit BloomHint(mother,"Die… auf, falls !InBloom(mother)
        if(History(mother) is {Sire:>0})return No("Dieses Beet ist bereits bestäubt. Hülsen ausreifen lassen und Saat gewinnen.");  // ↳ Ruft No auf, falls History(mother) is {Sire:>0}
        return Yes($"{name} · blüht heute");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CanMother
    public Result CanCross(Tile mother,int fatherBed){  // ↳ Definiert CanCross mit Rückgabetyp Result
        if(FruitSeedCrop(mother.Crop))return CanTagFruit(mother,fatherBed);  // ↳ Beim Kürbis bestäubt der Kreuzungsauftrag eine einzelne Blüte (BP-038.20).
        var seed=CanMother(mother);  // ↳ Initialisiert seed mit CanMother(mother)
        if(!seed.Ok)return seed;  // ↳ Liefert seed, falls !seed.Ok
        string name=Content.Goods[mother.Crop].Name;  // ↳ Initialisiert name mit Content.Goods[mother.Crop].Name
        if(fatherBed==mother.Id||F.Find(fatherBed) is not {} father||By(fatherBed) is not {Grows:true,Owner:0})  // ↳ Meldet die Ablehnung „Wähle ein zweites eigenes Beet als Pollenspender.“, falls fatherBed==mother.Id||F.Find(fatherBed)…
            return No("Wähle ein zweites eigenes Beet als Pollenspender.");  // ↳ Meldet die Ablehnung „Wähle ein zweites eigenes Beet als Pollenspender.“
        if(father.Crop=="")return No("Auf dem Beet des Pollenspenders wächst nichts.");  // ↳ Meldet die Ablehnung „Auf dem Beet des Pollenspenders wächst nichts.“, falls father.Crop==""
        if(father.Crop!=mother.Crop)return No($"{name} und {Content.Goods[father.Crop].Name} kreuzen sich nicht. Beide Eltern brauchen dieselbe Art.");  // ↳ Ruft No auf, falls father.Crop!=mother.Crop
        if(!InBloom(father))return No(BloomHint(father,"Der Pollenspender"));  // ↳ Ruft No mit BloomHint(father,"Der… auf, falls !InBloom(father)
        int dam=History(mother)?.Line??0,sire=History(father)?.Line??0;  // ↳ Legt dam, sire vom Typ int an
        if(dam==sire)return No(dam==0?"Beide Beete tragen Handelssaat. Zum Kreuzen brauchst du zwei verschiedene Linien: Gewinne zuerst eigenes Saatgut."  // ↳ Ruft No auf, falls dam==sire
            :"Beide Beete tragen dieselbe Linie. Eine Selbstung entsteht ohnehin bei der Saatgewinnung.");  // ↳ Ergänzt die Argumente von No
        return Yes($"{name} · {StrainName(dam)} × {StrainName(sire)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CanCross
    public Result Cross(Cell mother,int fatherBed)=>StageTask(Player.Jobs,"cross",mother,"",0,100,null,fatherBed);  // ↳ Cross liefert StageTask(Player.Jobs,"cross",mother,"",0…
    // Own beds of the same kind of crop with the reason why they can or cannot give pollen.
    public IEnumerable<(Tile Bed,Result Check)> PollenDonors(Tile mother)=>F.Tiles  // ↳ PollenDonors liefert F.Tiles .Where(t=>t.Id!=mother.Id&&t.Crop!…
        .Where(t=>t.Id!=mother.Id&&t.Crop!=""&&SeedCrop(t.Crop)&&By(t.Id) is {Grows:true,Owner:0})  // ↳ Ergänzt die Argumente von F.Tiles .Where
        .Select(t=>(t,CanCross(mother,t.Id)));  // ↳ Ergänzt die Argumente von F.Tiles .Where(t=>t.Id!…
    Result Pollinate(Tile mother,int fatherBed){  // ↳ Definiert Pollinate mit Rückgabetyp Result
        if(FruitSeedCrop(mother.Crop))return TagFruit(mother,fatherBed);  // ↳ Der fertige Kreuzungsauftrag kennzeichnet beim Kürbis eine Frucht.
        var check=CanCross(mother,fatherBed);  // ↳ Initialisiert check mit CanCross(mother,fatherBed)
        if(!check.Ok)return check;  // ↳ Liefert check, falls !check.Ok
        if(!BookRoom(true))return No(BookFull);  // ↳ Ruft No mit BookFull auf, falls !BookRoom(true)
        var father=F.Find(fatherBed)!;  // ↳ Initialisiert father mit F.Find(fatherBed)!
        var dam=Bred(mother)??Founder(mother.Crop);  // ↳ Initialisiert dam mit Bred(mother) oder ersatzweise Founder(mother.Crop)
        var sire=Bred(father)??Founder(father.Crop);  // ↳ Initialisiert sire mit Bred(father) oder ersatzweise Founder(father.Crop)
        PlantState(mother).Sire=sire.Id;  // ↳ Setzt PlantState(mother).Sire auf sire.Id
        Seedbook().Crossed++;  // ↳ Erhöht Seedbook().Crossed um eins
        Note(BreedingEvent.Cross,dam.Id,sire.Id,mother.Id);  // ↳ Ruft Note auf
        return Yes($"{Content.Goods[mother.Crop].Name} · Blüten mit Pollen von {StrainName(sire)} bestäubt. Hülsen ausreifen lassen und Saat gewinnen, eine Frischernte verwirft die Kreuzung.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Pollinate

    // ---- Readings for the bed panel and the seed bank --------------------
    // Yield of the line against the spacing forecast in the current growth phase.
    public int LineYield(Tile t)=>History(t) is {} r?BredYield(t,r):0;  // ↳ LineYield liefert je nach History(t) is {} r entweder BredYield(t,r) oder 0
    // Own beds that carry a lot. Line 0 is trade seed.
    public IEnumerable<Tile> BedsOf(string crop,int line)=>F.Tiles.Where(t=>t.Crop==crop&&  // ↳ BedsOf liefert die Auswahl nach (t=>t.Crop==crop&& By(t.Id) is {Grows:true…
        By(t.Id) is {Grows:true,Owner:0}&&(History(t)?.Line??0)==line);  // ↳ Ruft By mit t.Id auf
    public string BloomState(Tile t){  // ↳ Definiert BloomState mit Rückgabetyp string
        if(t.Crop==""||!SeedCrop(t.Crop))return "";  // ↳ Liefert "", falls t.Crop==""||!SeedCrop(t.Crop)
        if(t.RemainingCrop>0)return "Teilernte · nur Frischware";  // ↳ Die restlichen Hülsen können keine Nachkommen mehr hervorbringen.
        if(History(t) is {Sire:>0} r)return $"Bestäubt mit Pollen von {StrainName(r.Sire)}";  // ↳ Liefert $"Bestäubt mit Pollen von {StrainName(r…, falls History(t) is {Sire:>0} r
        if(InBloom(t))return "Blüht heute";  // ↳ Liefert "Blüht heute", falls InBloom(t)
        if(t.Ready)return "Verblüht";  // ↳ Liefert "Verblüht", falls t.Ready
        int nights=Content.Goods[t.Crop].Days-1-t.Age;  // ↳ Initialisiert nights mit Content.Goods[t.Crop].Days-1-t.Age
        return nights==1?"Blüht frühestens nach einer Nacht":$"Blüht frühestens nach {nights} Nächten";  // ↳ Liefert je nach nights==1 entweder "Blüht frühestens… oder $"Blüht frühesten…
    }  // ↳ Ende von BloomState
    // Why a line is rare: looks and top levels that trade seed never shows.
    public static string RarityNote(Strain line){  // ↳ Definiert RarityNote mit Rückgabetyp string
        var notes=new List<string>();  // ↳ Initialisiert notes mit ein neues Objekt vom Typ List<string>
        for(int m=0;m<Genome.Loci-Genome.TraitLoci;m++)if(Genome.Recessive(line.Genes,m))notes.Add(Genome.Look(line.Crop,line.Genes,m));  // ↳ Wiederholt den Schritt, solange m<Genome.Loci-Genome.TraitLoci
        foreach(var trait in Enum.GetValues<Trait>())if(line.Score(trait)==4)notes.Add("Höchststufe "+Genome.Traits[(int)trait]);  // ↳ Verarbeitet jedes trait aus Enum.GetValues<Trait>()
        if(line.Mutant)notes.Add("spontane Mutation");  // ↳ Ergänzt "spontane Mutation" in notes, falls line.Mutant
        return notes.Count==0?"keine Besonderheit gegenüber Handelssaat":string.Join(" · ",notes);  // ↳ Liefert je nach notes.Count==0 entweder "keine Besonderhe… oder string.Join(" · "…
    }  // ↳ Ende von RarityNote
    // What seed of these parents can become. For a selfing both parents are the same line.
    public static string Prospect(Strain dam,Strain sire)=>string.Join("   ·   ",Enum.GetValues<Trait>().Select(t=>{  // ↳ Prospect liefert string.Join(" · ",Enum.GetValues<Trait>()…
        var (low,high)=Genome.Range(dam.Genes,sire.Genes,t);  // ↳ Setzt var (low,high) auf Genome.Range(dam.Genes,sire.Genes,t)
        return Genome.Traits[(int)t]+" "+(low==high?$"{low+1}":$"{low+1}–{high+1}");  // ↳ Liefert Genome.Traits[(int)t]+" "+(low=…
    }));  // ↳ Ende von anonyme Funktion
    // Looks of the plant with a hidden rare variant named, as a breeder would note it.
    public static string Looks(Strain line)=>string.Join("   ·   ",Enumerable.Range(0,Genome.Loci-Genome.TraitLoci).Select(m=>  // ↳ Looks liefert string.Join(" · ",Enumerable.Range(0…
        Genome.Look(line.Crop,line.Genes,m)+(Genome.Carrier(line.Genes,m)?$" (trägt {Genome.Marker(line.Crop,m).Rare} verdeckt)":"")));  // ↳ Verknüpft die Teilausdrücke mit +

    // ---- Trait effects ----------------------------------------------------
    internal static int YieldRoom(string crop)=>SeedCrop(crop)?1:0;  // ↳ YieldRoom liefert je nach SeedCrop(crop) entweder 1 oder 0
    // Ein Mehrertrag braucht Platz in den Chargengrenzen (YieldRoom). Kürbislinien können daher nur weniger tragen.
    int BredYield(Tile t,PlantHistory r)=>r.Line>0&&t.Density!=-2&&Line(r.Line) is {} line&&Planting.For(t).Yield>=2?  // ↳ BredYield liefert je nach r.Line>0&&t.Density!… entweder Genome.YieldShift… oder 0
        Math.Min(YieldRoom(t.Crop),Genome.YieldShift(line.Score(Trait.Yield),t.Round)):0;  // ↳ Erbse und Buschbohne behalten ihr Plus, ein Kürbisbeet trägt nie über die Chargengrenze.
    // Sowing and each cut start a growth phase. Quick lines begin one day ahead.
    void Quicken(Tile t,bool regrowth){  // ↳ Definiert die Aktion Quicken
        if(t.Crop==""||Bred(t) is not {} line||Genome.Head(line.Score(Trait.Pace),regrowth)<=0)return;  // ↳ Beendet den Aufruf, falls t.Crop==""||Bred(t) is not {}…
        t.Age=Math.Min(t.Definition.Days-1,t.Age+1);  // ↳ Setzt t.Age auf den kleineren Wert aus (t.Definition.Days-1,t.Age+1)
    }  // ↳ Ende von Quicken
    // Slow lines stand still for one watered night per phase. The pause is
    // booked once and only when the bed would otherwise have grown.
    bool SlowNight(Tile t,PlantHistory r)=>HoldAhead(t,r)&&Game.Wet(t);  // ↳ Die Pause fällt nur in eine Nacht, in der das Beet sonst gewachsen wäre.
    // Die Pause einer langsamen Linie steht in dieser Wachstumsphase noch aus. Auch die Blühvorhersage rechnet damit.
    bool HoldAhead(Tile t,PlantHistory r){  // ↳ Gemeinsame Regel für Wachstum und Blühplan (BP-038.22).
        if(t.Ready||r.Line<=0||Line(r.Line) is not {} line||Genome.Head(line.Score(Trait.Pace),t.Round>0)>=0)return false;  // ↳ Liefert false, falls t.Ready||r.Line<=0||Line(r.Line) is not…
        bool served=t.Round==0?r.Held!=0:r.Held>=r.LastCut;  // ↳ Initialisiert served mit je nach t.Round==0 entweder r.Held!=0 oder r.Held>=r.LastCut
        return !served;  // ↳ Noch nicht angehalten.
    }  // ↳ Ende von HoldAhead
    // ---- Variety trials -----------------------------------------------------
    // The bed comparison of the farm book asks the fourth question here: two seed lots under the same care.
    // One day of age that a quick line brought into its growth phase. Trials deduct it when they compare the start.
    internal int Lead(Tile t)=>Bred(t) is {} line&&Genome.Head(line.Score(Trait.Pace),t.Round>0)>0?Math.Min(1,t.Age):0;  // ↳ Lead liefert je nach Bred(t) is {}… entweder Math.Min(1,t.Age) oder 0
    string VarietyBlock(Tile a,Tile b){  // ↳ Definiert VarietyBlock mit Rückgabetyp string
        if(!LineCrop(a.Crop))return $"Von {Content.Goods[a.Crop].Name} gibt es nur Handelssaat. Ein Sortenversuch gelingt bisher mit Erbse, Buschbohne und Kulturen mit Handelssorten im Fachmarkt.";  // ↳ Ohne eigene Linie und ohne kaufbare Sorte gibt es nichts zu vergleichen.
        if(LineOf(a)==LineOf(b))  // ↳ Liefert $"Beide Beete tragen {StrainName(StrainOf…, falls LineOf(a)==LineOf(b)
            return $"Beide Beete tragen {StrainName(StrainOf(a))}. Ein Sortenversuch braucht zwei verschiedene Saatposten, etwa "+  // ↳ Nennt ein erreichbares Beispiel für diese Kultur.
                (SeedCrop(a.Crop)?"eine eigene Linie":"eine Handelssorte aus dem Fachmarkt")+" neben Handelssaat.";  // ↳ Ohne Saatgewinnung bleibt nur die gekaufte Sorte.
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von VarietyBlock
    // Two growing beds of one crop with different seed that no comparison watches yet. Trade seed stands first as the reference.
    public (Tile A,Tile B)? VarietyPair(){  // ↳ Definiert VarietyPair mit Rückgabetyp (Tile A,Tile B)?
        foreach(var beds in StudyBeds().Where(t=>LineCrop(t.Crop)&&By(t.Id)?.Owner==0).GroupBy(t=>t.Crop)){  // ↳ Auch Beete mit einer Handelssorte neben Handelssaat bilden ein Paar.
            var first=beds.OrderBy(LineOf).ThenBy(t=>t.Id).First();  // ↳ Initialisiert first mit beds.OrderBy(LineOf).ThenBy(t=>t.Id).First…
            if(beds.Where(t=>LineOf(t)!=LineOf(first)).OrderBy(t=>t.Id).FirstOrDefault() is {} other)return (first,other);  // ↳ Liefert (first,other), falls beds.Where(t=>LineOf(t)!=LineOf(first))…
        }  // ↳ Ende von Schleife über StudyBeds().Where(t…
        return null;  // ↳ Liefert null
    }  // ↳ Ende von VarietyPair
    // Seed of a trial bed by name. Empty for crops without own lines, where every bed carries trade seed.
    public string TrialSeed(FieldTrial trial,TrialRow row)=>SeedCrop(trial.Crop)||trial.A.Line>0||trial.B.Line>0?StrainName(row.Line):"";  // ↳ Mit einer Handelssorte nennt auch das Handelssaatbeet seine Saat.
    // A row may only name a line of a crop that has own lines, and a variety trial needs two different seed lots.
    internal static bool ValidTrialSeed(State s,FieldTrial t){  // ↳ Definiert ValidTrialSeed mit Rückgabetyp bool
        int next=s.Diary?.Bank?.Next??1;  // ↳ Initialisiert next mit s.Diary?.Bank?.Next oder ersatzweise 1
        bool Known(TrialRow r)=>r.Line==0||(BreedCrop(t.Crop)||s.Diary?.Bank?.Sorts?.Exists(l=>l.Id==r.Line&&l.Crop==t.Crop)==true)&&r.Line<next;  // ↳ Eigene Linien gibt es bei Hülsen und bei Kürbis aus gekennzeichneter Frucht (BP-038.20), andere Kulturen kennen nur die Linie ihrer Handelssorte (BP-036.04).
        return Known(t.A)&&Known(t.B)&&(t.Question!=TrialQuestion.Variety||!t.SameSeed);  // ↳ Liefert Known(t.A)&&Known(t.B)&&(t.Question!…
    }  // ↳ Ende von ValidTrialSeed
    // A finished variety trial goes into the book of each own line that took part.
    void VarietyResult(FieldTrial trial){  // ↳ Definiert die Aktion VarietyResult
        Seedbook().Trials++;  // ↳ Erhöht Seedbook().Trials um eins
        if(trial.A.Line>0)Note(BreedingEvent.Trial,trial.A.Line,trial.B.Line,TrialMark.Of(trial.A,trial.B).Code);  // ↳ Ruft Note auf, falls trial.A.Line>0
        if(trial.B.Line>0)Note(BreedingEvent.Trial,trial.B.Line,trial.A.Line,TrialMark.Of(trial.B,trial.A).Code);  // ↳ Ruft Note auf, falls trial.B.Line>0
    }  // ↳ Ende von VarietyResult

    // Nights a weather chain charges to this stand. Trade seed counts every night, the raw count stays with the chain.
    public int StressNights(Tile t,int nights)=>nights<=0?0:Bred(t) is {} line?Math.Max(0,nights-Genome.Tolerance(line.Score(Trait.Hardiness))):nights;  // ↳ StressNights liefert je nach nights<=0 entweder 0 oder Bred(t) is {}…
    // Pest and fungus pressure a stand gains in one night. Own lines reach the damage threshold as many nights
    // later as they shrug off stress nights of a weather chain, tender ones one night early. Trade seed and
    // lines of average hardiness keep the gain of the rule.
    public const int Outbreak=26;  // ↳ Initialisiert Outbreak mit 26
    public int Spread(Tile t,int gain){  // ↳ Definiert Spread mit Rückgabetyp int
        if(gain<=0||Bred(t) is not {} line)return gain;  // ↳ Liefert gain, falls gain<=0||Bred(t) is not {} line
        int tolerance=Genome.Tolerance(line.Score(Trait.Hardiness));  // ↳ Initialisiert tolerance mit Genome.Tolerance(line.Score(Trait…
        if(tolerance==0)return gain;  // ↳ Liefert gain, falls tolerance==0
        int nights=Math.Max(1,(Outbreak+gain-1)/gain+tolerance),spread=(Outbreak+nights-1)/nights;  // ↳ Legt nights, spread vom Typ int an
        return tolerance>0?Math.Min(gain,spread):Math.Max(gain,spread);  // ↳ Liefert je nach tolerance>0 entweder Math.Min(gain… oder Math.Max(gain…
    }  // ↳ Ende von Spread
    // Firmness of a stand in the wind as its line brings it along. Trade seed and lines of average hardiness stay at 1.
    public float LineFirmness(Tile t)=>Bred(t) is {} line?Genome.Firmness(line.Score(Trait.Hardiness)):1;  // ↳ LineFirmness liefert je nach Bred(t) is {} line entweder Genome.Firmness… oder 1
    // True once the farm owns a line that counts stress nights differently from trade seed. The chains then say so.
    public bool LinesDiffer=>SeedLines().Any(l=>Genome.Tolerance(l.Score(Trait.Hardiness))!=0);  // ↳ LinesDiffer liefert ob es einen Treffer in SeedLines() gibt
    // The same nights in words where the line counts them differently. Empty for trade seed and lines of average hardiness.
    public string StressNote(Tile t,int nights){  // ↳ Definiert StressNote mit Rückgabetyp string
        int counted=StressNights(t,nights);  // ↳ Initialisiert counted mit StressNights(t,nights)
        return counted==nights?"":counted==0?"zählt bei dieser Linie nicht":$"zählt bei dieser Linie wie {counted}";  // ↳ Liefert je nach counted==nights entweder "" oder counted==0?"zählt…
    }  // ↳ Ende von StressNote
    // Dry stress of a stand as the chain counts it and as its line carries it, for the plant page and the seed bank.
    public string DryStressNote(Tile t){  // ↳ Definiert DryStressNote mit Rückgabetyp string
        int nights=History(t)?.Thirst??0;  // ↳ Initialisiert nights mit History(t)?.Thirst oder ersatzweise 0
        if(nights==0)return "";  // ↳ Liefert "", falls nights==0
        string line=StressNote(t,nights);  // ↳ Initialisiert line mit StressNote(t,nights)
        return $"Trockenstress {nights} {(nights==1?"Tag":"Tage")}"+(line==""?"":", "+line);  // ↳ Liefert $"Trockenstress {nights} {(nights=…
    }  // ↳ Ende von DryStressNote
    // The same count in two words for the figures line of the plant page. Empty where the line counts every night.
    public string CountedNote(Tile t,int nights){  // ↳ Definiert CountedNote mit Rückgabetyp string
        int counted=StressNights(t,nights);  // ↳ Initialisiert counted mit StressNights(t,nights)
        return counted==nights?"":counted==0?" (zählt nicht)":$" (zählt wie {counted})";  // ↳ Liefert je nach counted==nights entweder "" oder counted==0?"…
    }  // ↳ Ende von CountedNote
    // Rot nights of a stand in a wet spell as the chain counts them and as its line carries them.
    public string RotNote(Tile t){  // ↳ Definiert RotNote mit Rückgabetyp string
        int nights=History(t)?.Rot??0;  // ↳ Initialisiert nights mit History(t)?.Rot oder ersatzweise 0
        if(nights==0)return "";  // ↳ Liefert "", falls nights==0
        string line=StressNote(t,nights);  // ↳ Initialisiert line mit StressNote(t,nights)
        return $"Fäulnis {nights} {(nights==1?"Nacht":"Nächte")}"+(line==""?"":", "+line);  // ↳ Liefert $"Fäulnis {nights} {(nights=…
    }  // ↳ Ende von RotNote
    // Hardy lines shrug off the first stress days of a phase, tender ones lose the grade at once.
    int SiteStress(Tile t){  // ↳ Definiert SiteStress mit Rückgabetyp int
        if(History(t) is not {Line:>0} r||Line(r.Line) is not {} line)return 1;  // ↳ Liefert 1, falls History(t) is not {Line:>0} r||Line(r…
        int hardiness=line.Score(Trait.Hardiness);  // ↳ Initialisiert hardiness mit line.Score(Trait.Hardiness)
        if(r.Spared<Genome.Spare(hardiness)){r.Spared++;return 0;}  // ↳ Führt den Zweig aus, wenn r.Spared<Genome.Spare(hardiness)
        return hardiness==0?2:1;  // ↳ Liefert je nach hardiness==0 entweder 2 oder 1
    }  // ↳ Ende von SiteStress

    // ---- Kürbissaat je Frucht (BP-038.20) ---------------------------------
    // Kürbis gibt Saat nur aus einzeln gekennzeichneten Früchten. Erbse und Buschbohne geben Saat ganzer Beete.
    public static bool FruitSeedCrop(string key)=>key is "pumpkin";  // ↳ Weitere Fruchtkulturen lassen sich hier ergänzen.
    // Arten mit eigenen Linien im Zuchtbuch.
    public static bool BreedCrop(string key)=>SeedCrop(key)||FruitSeedCrop(key);  // ↳ Zuchtbuch, Gartenbuch und Blühplan nehmen beide Wege an.
    // Jede Pflanze trägt höchstens eine gekennzeichnete Frucht, ein Beet höchstens acht.
    public static int FruitRoom(Tile t)=>Math.Min(SeedBank.FruitTags,Planting.For(t).Plants);  // ↳ Eine Einzelpflanze trägt genau eine, ein Normalbeet mit vier Pflanzen vier.
    // Etiketten des Bestands in der Reihenfolge der Kennzeichnung. Die Fruchtnummer ist die Stelle plus eins.
    public IReadOnlyList<FruitTag> FruitsOf(Tile t)=>History(t)?.Fruits??[];  // ↳ Leer ohne Kennzeichnung und nach einem Kulturwechsel.
    // Ein Kürbisbeet mit gekennzeichneter Frucht reift für die Saat zwei Nächte nach.
    internal bool FruitSeedBed(Tile t)=>FruitSeedCrop(t.Crop)&&History(t) is {Fruits.Count:>0};  // ↳ Unmarkierte Kürbisbeete bleiben reine Frischware.
    internal static bool FruitSeedBed(State s,Tile t)=>FruitSeedCrop(t.Crop)&&  // ↳ Dieselbe Regel für die Ladeprüfung ohne laufendes Tal.
        s.Diary?.Nature?.Beds.GetValueOrDefault(t.Id) is {Fruits.Count:>0} r&&r.Crop==t.Crop;  // ↳ Nur der Verlauf der aktuellen Kultur zählt.
    // Hülsen reifen auf jedem Beet nach, Kürbis nur mit gekennzeichneter Frucht.
    internal bool SeedRipening(Tile t)=>SeedCrop(t.Crop)||FruitSeedBed(t);  // ↳ Gemeinsame Bedingung für Nachreife, Saatreife und Ernteauskunft.
    static string FruitCount(int n)=>n==1?"1 gekennzeichnete Frucht":$"{n} gekennzeichnete Früchte";  // ↳ Einzahl und Mehrzahl für Meldungen.
    // Eine Kürbisblüte von Hand bestäuben und kennzeichnen. Pollen der eigenen Linie ist erlaubt, auch vom selben Beet.
    // Beide Blüten müssen am selben Tag offen sein, sonst gibt es keine Bestäubung.
    Result CanTagFruit(Tile mother,int donorBed){  // ↳ Prüft den Kreuzungsauftrag an einem Kürbisbeet.
        if(By(mother.Id) is not {Grows:true,Owner:0})return No("Wähle ein eigenes Beet als Mutter.");  // ↳ Fremde Flächen und Wege tragen keine Etiketten.
        string name=Content.Goods[mother.Crop].Name;  // ↳ Name der Art für die Meldungen.
        if(!InBloom(mother))return No(BloomHint(mother,"Die Mutterpflanze"));  // ↳ Gekennzeichnet wird nur am Blühtag.
        int tagged=FruitsOf(mother).Count,room=FruitRoom(mother);  // ↳ Bereits gekennzeichnete und mögliche Früchte.
        if(tagged>=room)return No($"Auf diesem Beet {(room==1?"ist schon eine Frucht":$"sind schon {room} Früchte")} gekennzeichnet. Jede Pflanze trägt höchstens eine, ein Beet höchstens {SeedBank.FruitTags}.");  // ↳ Mehr Etiketten als Pflanzen gibt es nicht.
        if(F.Find(donorBed) is not {} donor||By(donorBed) is not {Grows:true,Owner:0})return No("Wähle ein eigenes Beet als Pollenspender.");  // ↳ Das Mutterbeet selbst ist als Spender erlaubt.
        if(donor.Crop=="")return No("Auf dem Beet des Pollenspenders wächst nichts.");  // ↳ Ohne Pflanze kein Pollen.
        if(donor.Crop!=mother.Crop)return No($"{name} und {Content.Goods[donor.Crop].Name} kreuzen sich nicht. Beide Eltern brauchen dieselbe Art.");  // ↳ Artgrenze wie bei Erbse und Buschbohne.
        if(!InBloom(donor))return No(BloomHint(donor,"Der Pollenspender"));  // ↳ Ohne gleichzeitig geöffnete Blüten keine Bestäubung.
        if(!BookRoom())return No(BookFull);  // ↳ Handelssaat als Elternteil braucht einen Eintrag im Zuchtbuch.
        int dam=LineOf(mother),sire=LineOf(donor);  // ↳ Linien beider Eltern, 0 für Handelssaat.
        return Yes($"{name} · Frucht {tagged+1}: "+(dam==sire?$"{StrainName(dam)} mit eigenem Pollen":$"{StrainName(dam)} × {StrainName(sire)}"));  // ↳ Nennt die künftige Fruchtnummer und den dokumentierten Vater.
    }  // ↳ Ende von CanTagFruit
    Result TagFruit(Tile mother,int donorBed){  // ↳ Führt den Kreuzungsauftrag am Kürbisbeet aus.
        var check=CanTagFruit(mother,donorBed);  // ↳ Dieselbe Prüfung wie bei der Vormerkung, nun am Beet.
        if(!check.Ok)return check;  // ↳ Ein inzwischen verblühter Spender bricht ab.
        if(!BookRoom(true))return No(BookFull);  // ↳ Räumt bei Bedarf alte Linien aus dem Zuchtbuch.
        var dam=Bred(mother)??Founder(mother.Crop);  // ↳ Handelssaat als Mutter wird als Hybride eingetragen.
        var sire=Bred(F.Find(donorBed)!)??Founder(mother.Crop);  // ↳ Ebenso der Vater.
        int father=sire.Id==dam.Id?0:sire.Id;  // ↳ Pollen der eigenen Linie zählt als Selbstung.
        var record=PlantState(mother);  // ↳ Die Etiketten gehören zum Verlauf dieser Kultur.
        (record.Fruits??=[]).Add(new(father,F.Day));  // ↳ Die neue Frucht erhält die nächste Nummer.
        if(father>0)Seedbook().Crossed++;  // ↳ Nur eine echte Kreuzung zählt in der Chronik.
        Note(BreedingEvent.Fruit,dam.Id,father,mother.Id);  // ↳ Das Zuchtbuch nennt Vater und Mutterbeet.
        return Yes($"{Content.Goods[mother.Crop].Name} · Frucht {record.Fruits.Count} auf Beet {mother.Id} "+(father>0?$"mit Pollen von {StrainName(sire)}":"mit Pollen der eigenen Linie")+  // ↳ Bestätigt Frucht und Vater.
            " bestäubt und gekennzeichnet. Nach der Reife zwei Nächte nachreifen lassen, dann jede Frucht einzeln öffnen.");  // ↳ Nennt den weiteren Weg zur Saat.
    }  // ↳ Ende von TagFruit
    // Saat aus gekennzeichneten Früchten: reif, zwei Nächte nachgereift, Platz im Saatlager und im Zuchtbuch.
    Result CanOpenFruits(Tile t){  // ↳ Prüft die Saatgewinnung an einem Kürbisbeet.
        int tagged=FruitsOf(t).Count;  // ↳ Je Etikett entsteht ein Saatposten.
        if(tagged==0)return No("Kürbissaat gewinnst du je gekennzeichneter Frucht. Bestäube dazu am Blühtag einzelne Blüten von Hand.");  // ↳ Ohne Etikett ist der Vater unbekannt.
        if(!t.Ready)return No("Erst reifen lassen. Danach bleiben die gekennzeichneten Früchte zwei Nächte zum Nachreifen stehen.");  // ↳ Unreife Kerne keimen nicht.
        if(t.RemainingCrop>0)return No("Nach der Teilernte ist keine Saatgewinnung mehr möglich. Ernte die übrigen Früchte frisch.");  // ↳ Wie bei Hülsen bleibt eine angefangene Ernte Frischware.
        if(t.Ripening<2)return No(t.Ripening==1?"Gekennzeichnete Früchte noch eine Nacht nachreifen lassen.":"Gekennzeichnete Früchte zwei Nächte nachreifen lassen.");  // ↳ Zwei Nächte Nachreife wie bei Hülsen.
        if(!SeedReady(t)||F.Seeds[t.Crop]>100_000_000-tagged)return No("Das Saatlager ist voll.");  // ↳ Jede Frucht braucht Platz für eine Portion.
        if(!BookRoom(false,tagged))return No(BookFull);  // ↳ Jede Frucht wird eine eigene Linie.
        return Yes($"{FruitCount(tagged)} einzeln öffnen · je Frucht ein Saatposten statt Frischernte");  // ↳ Die übrigen Früchte gehen wie bei Hülsen mit dem Beet.
    }  // ↳ Ende von CanOpenFruits
    // Jede Frucht wird für sich geöffnet und ergibt einen eigenen Saatposten mit ihrer Nummer, auch bei gleichem Vater.
    // Die übrigen Früchte gehen wie bei Erbse und Buschbohne mit dem Beet: Saat statt Frischernte.
    Result OpenFruits(Tile t){  // ↳ Führt die Saatgewinnung an einem gekennzeichneten Kürbisbeet aus.
        var tags=FruitsOf(t).ToArray();  // ↳ Liest die Etiketten, bevor der Verlauf des Beets endet.
        string key=t.Crop;  // ↳ Art der Saat.
        if(F.Seeds[key]>100_000_000-tags.Length)return No("Das Saatlager ist voll.");  // ↳ Dieselbe Grenze wie bei der Vormerkung.
        if(!BookRoom(true,tags.Length))return No(BookFull);  // ↳ Räumt vor den neuen Linien auf, danach nicht mehr.
        SeedTrialEnds(t);  // ↳ Ein laufender Beetvergleich endet ohne Frischergebnis.
        var dam=Bred(t)??Founder(key);  // ↳ Mutterlinie des Beets.
        var lines=tags.Select((tag,i)=>{  // ↳ Zieht für jede Frucht eine eigene Familie.
            var sire=tag.Sire>0?Line(tag.Sire):null;  // ↳ 0 steht für Pollen der eigenen Linie.
            return NewLine(t,dam,sire,Draw(key,dam,sire,null,0),null,i+1);  // ↳ Kein Zusammenlegen mit Geschwistern: Jede Frucht bleibt ein Posten.
        }).ToArray();  // ↳ Alle Linien stehen vor dem Ende des Verlaufs fest.
        int grade=RememberSeed(t);  // ↳ Die Saatgüte folgt dem Zustand des Bestands.
        foreach(var line in lines){  // ↳ Bucht jede Frucht einzeln.
            SeedIn(line,1,grade,t);  // ↳ Eine Portion je Frucht.
            Note(BreedingEvent.Line,line.Id,t.Id,1);  // ↳ Das Zuchtbuch nennt Beet und Frucht.
            if(line.Mutant){  // ↳ Eine Mutation zeigt sich wie bei Hülsen sofort.
                Note(BreedingEvent.Mutation,line.Id);  // ↳ Hält die Mutation im Zuchtbuch fest.
                AddNotice($"{StrainTitle(line)} · spontane Mutation im Saatgut. Merkmale in der Saatgutbank prüfen.",BulletinKind.Harvest,t.Id,"breeding");  // ↳ Meldet sie in der Hofpost.
            }  // ↳ Ende der Mutationsmeldung.
        }  // ↳ Ende der Buchung je Frucht.
        F.Seeds[key]+=lines.Length;  // ↳ Die Portionen liegen im Saatlager.
        Diary.OwnSeeds[key]=Diary.OwnSeeds.GetValueOrDefault(key)+lines.Length;  // ↳ Zählt die eigene Saat im Gartenbuch.
        ClearPlant(t);  // ↳ Das Beet ist geräumt.
        Revision++;  // ↳ Aktualisiert Anzeigen und Speicherstand.
        return Yes($"{Content.Goods[key].Name} · {FruitCount(lines.Length)} einzeln geöffnet, {lines.Length} Saatposten, Beet geräumt. "+  // ↳ Fasst die Gewinnung zusammen.
            string.Join(" · ",lines.Select(l=>$"Frucht {l.Fruit}: {StrainName(l)} aus "+(l.Crossbred?$"Kreuzung mit {StrainName(l.Sire)}":"Selbstung")))+".");  // ↳ Nennt jede Frucht mit ihrem Posten und Vater.
    }  // ↳ Ende von OpenFruits

    // ---- Blühplan (BP-038.22) -------------------------------------------
    // Blühtag bei Wasser in jeder Nacht: heute, wenn der Bestand blüht. null ohne Kultur oder nach der Blüte.
    // Eine langsame Linie hält einmal an. Trockene Nächte und Wachstumspausen sind nicht vorhersehbar.
    public int? BloomDay(Tile t){  // ↳ Vorhersage für einen wachsenden Bestand.
        if(t.Crop==""||t.Ready||!Content.Goods.TryGetValue(t.Crop,out var g))return null;  // ↳ Reife Bestände blühen nicht mehr.
        int nights=Math.Max(0,g.Days-1-t.Age);  // ↳ Jede nasse Nacht bringt einen Tag Wachstum.
        if(nights>0&&History(t) is {} r&&HoldAhead(t,r))nights++;  // ↳ Die ausstehende Pause einer langsamen Linie verschiebt die Blüte um eine Nacht.
        return F.Day+nights;  // ↳ Tag der ersten offenen Blüten.
    }  // ↳ Ende von BloomDay
    // Blühtag einer Aussaat dieser Linie am Tag sow. Schnelle Linien starten einen Tag voraus, langsame halten einmal an, unter Glas beginnt jede Saat mit einem Wachstumstag.
    public int SownBloomDay(string crop,int line,int sow,bool glass=false){  // ↳ Vorhersage für eine geplante Aussaat, glass für ein Beet im Gewächshaus.
        var g=Content.Goods[crop];  // ↳ Wachstumstage der Art.
        int head=Line(line) is {Founder:false} strain&&strain.Crop==crop?Genome.Head(strain.Score(Trait.Pace),false):0;  // ↳ Handelssaat wächst ohne Vorsprung und Pause.
        int nights=Math.Max(0,g.Days-1-Math.Min(g.Days-1,(glass?1:0)+(head>0?1:0)));  // ↳ Alter nach der Aussaat wie in Activity (Glas) und Quicken (schnelle Linie), höchstens bis zur Blüte.
        return sow+nights+(head<0&&nights>0?1:0);  // ↳ Die langsame Linie hält einmal an, solange noch eine Wachstumsnacht aussteht, wie in BloomDay.
    }  // ↳ Ende von SownBloomDay
    // Aufgegangen: Der Bestand ist seit der Aussaat mindestens eine Nacht gewachsen. Der Vorsprung schneller Linien zählt nicht.
    public bool Emerged(Tile t)=>t.Crop!=""&&t.Age-Lead(t)>=1;  // ↳ Erst danach ist die Entwicklung des Elternbestands sichtbar.
    // Ein Elternbestand soll mit der Mutter blühen: Mutterbeet wächst, das zweite Beet ist frei, die Linie ist eine andere.
    public Result CanPlanBloom(Tile mother,int bed,int line){  // ↳ Prüft einen Blühplan und nennt den Aussaattag.
        if(By(mother.Id) is not {Grows:true,Owner:0})return No("Wähle ein eigenes Beet als Mutter.");  // ↳ Nur eigene Beete.
        if(mother.Crop=="")return No("Auf dem Mutterbeet wächst nichts.");  // ↳ Geplant wird gegen eine wachsende Mutter.
        string name=Content.Goods[mother.Crop].Name;  // ↳ Name der Art für die Meldungen.
        if(!BreedCrop(mother.Crop))return No($"{name} lässt sich nicht kreuzen. Blühpläne gibt es für Erbse, Buschbohne und Kürbis.");  // ↳ Nur züchtbare Arten.
        if(BloomDay(mother) is not int bloom)return No("Die Mutterpflanze ist schon verblüht.");  // ↳ Nach der Reife gibt es keine Blüte mehr.
        if(History(mother) is {Sire:>0}||FruitSeedCrop(mother.Crop)&&FruitsOf(mother).Count>=FruitRoom(mother))return No("Die Mutterpflanze ist bereits bestäubt.");  // ↳ Ein bestäubtes Beet braucht keinen Vater mehr.
        if(bed==mother.Id||F.Find(bed) is not {} plot||By(bed) is not {Grows:true,Owner:0})return No("Wähle ein zweites eigenes Beet für den Elternbestand.");  // ↳ Der Elternbestand steht auf einem eigenen Beet.
        if(plot.Crop!="")return No($"Auf Beet {bed} wächst schon {plot.Definition.Name}. Der Elternbestand braucht ein freies Beet.");  // ↳ Geplant wird eine neue Aussaat.
        if(line!=0&&(Line(line) is not {Founder:false} strain||strain.Crop!=mother.Crop))return No($"Diese Linie gehört nicht zu {name} im Zuchtbuch.");  // ↳ Handelssaat oder eine eigene Linie derselben Art.
        if(line==LineOf(mother))return No(line==0?"Beide Bestände trügen Handelssaat. Für eine Kreuzung braucht ein Elternteil eine eigene Linie.":"Der Elternbestand trüge dieselbe Linie wie die Mutter.");  // ↳ Wie beim Kreuzen braucht es zwei Linien.
        bool glass=By(bed)!.Kind=="glass";  // ↳ Im Gewächshaus beginnt der Elternbestand mit einem Wachstumstag Vorsprung.
        int sow=bloom-SownBloomDay(mother.Crop,line,0,glass);  // ↳ Rechnet vom Blühtag der Mutter auf den Aussaattag zurück.
        if(sow<F.Day)return No($"Zu spät für eine gemeinsame Blüte: Die Mutter blüht an Tag {bloom}. Bei Aussaat heute blüht {StrainName(line)} erst an Tag {SownBloomDay(mother.Crop,line,F.Day,glass)}.");  // ↳ Eine verpasste Aussaat lässt sich nicht nachholen.
        if((Diary.Bank?.Blooms??[]).Count(p=>p.Bed!=bed&&!StaleBloom(p))>=SeedBank.PlanRoom)return No($"Es laufen schon {SeedBank.PlanRoom} Blühpläne. Erst einen streichen.");  // ↳ Höchstens acht offene Pläne.
        return Yes((sow==F.Day?$"{StrainName(line)} heute":$"{StrainName(line)} an Tag {sow}")+$" auf Beet {bed} säen · gemeinsame Blüte mit Beet {mother.Id} an Tag {bloom}");  // ↳ Nennt Aussaattag und angekündigte Blüte.
    }  // ↳ Ende von CanPlanBloom
    // Merkt den Aussaattag eines Elternbestands. Ein Plan für dasselbe Beet wird ersetzt, vorbei geblühte Pläne fallen weg.
    public Result PlanBloom(int mother,int bed,int line){  // ↳ Legt einen Blühplan an.
        if(F.Find(mother) is not {} dam)return No("Wähle ein eigenes Beet als Mutter.");  // ↳ Unbekanntes Beet.
        var check=CanPlanBloom(dam,bed,line);  // ↳ Dieselbe Prüfung wie bei der Vorschau.
        if(!check.Ok)return check;  // ↳ Eine Ablehnung ändert nichts.
        int bloom=BloomDay(dam)!.Value;  // ↳ Angekündigter gemeinsamer Blühtag.
        var plans=Seedbook().Blooms??=[];  // ↳ Die Pläne stehen im Zuchtbuch.
        plans.RemoveAll(p=>p.Bed==bed||StaleBloom(p));  // ↳ Ersetzt den alten Plan für dieses Beet und räumt erledigte Pläne ab.
        plans.Add(new(){Crop=dam.Crop,Mother=mother,Started=PlantState(dam).Started,Bed=bed,Line=line,  // ↳ Bindet den Plan an die aktuelle Aussaat der Mutter.
            Sow=bloom-SownBloomDay(dam.Crop,line,0,By(bed)!.Kind=="glass"),Bloom=bloom,Made=F.Day});  // ↳ Aussaattag, Blühtag und Planungstag.
        Revision++;  // ↳ Aktualisiert Anzeigen und Speicherstand.
        return Yes("Blühplan · "+check.Message);  // ↳ Bestätigt den Plan.
    }  // ↳ Ende von PlanBloom
    // Erledigt: Beide Bestände sind verblüht oder die Mutter steht nicht mehr.
    bool StaleBloom(BloomPlan p)=>BloomCheck(p) is {Stage:BloomStage.Over} or {Stage:BloomStage.Broken,Mother:0};  // ↳ Solche Pläne räumt die nächste Planung ab.
    // Stand eines Plans, jedes Mal neu aus beiden Beeten berechnet. Eine unerwartete Verzögerung hebt die angekündigte Überschneidung auf.
    public BloomOutlook BloomCheck(BloomPlan p){  // ↳ Liest den Plan gegen den aktuellen Hof.
        var mother=F.Find(p.Mother);  // ↳ Mutterbeet des Plans.
        if(mother==null||mother.Crop!=p.Crop||History(mother)?.Started!=p.Started)  // ↳ Ein neu bestelltes Mutterbeet gehört nicht mehr zum Plan.
            return new(BloomStage.Broken,0,0,$"Beet {p.Mother} trägt nicht mehr die geplante Mutter.");  // ↳ Der Plan ist hinfällig.
        int dam=BloomDay(mother)??0;  // ↳ Blühtag der Mutter, 0 nach der Blüte.
        string name=StrainName(p.Line);  // ↳ Geplante Saat.
        if(F.Find(p.Bed) is not {} plot)return new(BloomStage.Broken,dam,0,$"Beet {p.Bed} gibt es nicht mehr.");  // ↳ Ein umgebautes Beet trägt keinen Plan.
        if(plot.Crop==""){  // ↳ Der Elternbestand ist noch nicht gesät.
            if(dam==0)return new(BloomStage.Over,0,0,"Die Mutter ist verblüht.");  // ↳ Zu spät für jede Aussaat.
            if(F.Day>p.Sow)return new(BloomStage.Broken,dam,0,$"Aussaattag {p.Sow} verpasst. Bei Aussaat heute blüht {name} erst an Tag {SownBloomDay(p.Crop,p.Line,F.Day,By(p.Bed)?.Kind=="glass")}, die Mutter an Tag {dam}.");  // ↳ Der Elternbestand käme zu spät.
            if(dam!=p.Bloom)return new(BloomStage.Broken,dam,0,$"Die Mutter blüht jetzt an Tag {dam} statt an Tag {p.Bloom}. Neu planen.");  // ↳ Die Mutter hat sich vor der Aussaat verzögert.
            return new(BloomStage.Planned,dam,p.Bloom,(p.Sow==F.Day?$"Heute {name} auf Beet {p.Bed} säen":$"{name} an Tag {p.Sow} auf Beet {p.Bed} säen")+$" · gemeinsame Blüte an Tag {p.Bloom}");  // ↳ Wartet auf die Aussaat.
        }  // ↳ Ende des ungesäten Plans.
        if(plot.Crop!=p.Crop)return new(BloomStage.Broken,dam,0,$"Auf Beet {p.Bed} wächst {plot.Definition.Name} statt {Content.Goods[p.Crop].Name}.");  // ↳ Eine andere Art kreuzt sich nicht.
        int parent=BloomDay(plot)??0;  // ↳ Blühtag des Elternbestands, 0 nach der Blüte.
        if(dam==0||parent==0)return new(BloomStage.Over,dam,parent,dam==0&&parent==0?"Beide Bestände sind verblüht.":dam==0?"Die Mutter ist verblüht.":"Der Elternbestand ist verblüht.");  // ↳ Die Blüte ist vorbei.
        if(!Emerged(plot))return new(BloomStage.Sown,dam,parent,$"Gesät, Aufgang abwarten · Mutter blüht an Tag {dam}, Elternbestand voraussichtlich an Tag {parent}");  // ↳ Vor dem Aufgang bleibt die Vorhersage vorläufig.
        if(p.Checked==0)return new(BloomStage.Emerged,dam,parent,$"Aufgegangen · Planung jetzt korrigieren. Mutter blüht an Tag {dam}, Elternbestand an Tag {parent}");  // ↳ Der Aufgang zeigt die tatsächliche Entwicklung.
        if(dam==parent)return dam==p.Bloom?new(BloomStage.Announced,dam,parent,dam==F.Day?"Beide blühen heute · jetzt kreuzen":$"Gemeinsame Blüte an Tag {p.Bloom}"):  // ↳ Die angekündigte Überschneidung hält.
            new(BloomStage.Moved,dam,parent,$"Gemeinsame Blüte verschoben auf Tag {dam} statt Tag {p.Bloom}");  // ↳ Beide haben sich gleich verzögert.
        string late=dam==p.Bloom&&parent>p.Bloom?$" Der Elternbestand hängt {NightCount(parent-p.Bloom)} zurück.":  // ↳ Nennt den verzögerten Bestand.
            parent==p.Bloom&&dam>p.Bloom?$" Die Mutter hängt {NightCount(dam-p.Bloom)} zurück.":"";  // ↳ Oder die verzögerte Mutter.
        return new(BloomStage.Broken,dam,parent,$"Überschneidung aufgehoben · Mutter blüht an Tag {dam}, Elternbestand an Tag {parent}."+late);  // ↳ Ohne gleichzeitig offene Blüten keine Kreuzung.
    }  // ↳ Ende von BloomCheck
    static string NightCount(int n)=>n==1?"eine Nacht":$"{n} Nächte";  // ↳ Einzahl und Mehrzahl für Meldungen.
    // Alle Pläne mit ihrem Stand, in der Reihenfolge der Planung.
    public IReadOnlyList<(BloomPlan Plan,BloomOutlook State)> BloomPlans()=>(Diary.Bank?.Blooms??[]).Select(p=>(p,BloomCheck(p))).ToList();  // ↳ Lesen ändert nichts.
    // Nach dem Aufgang rechnet der Plan mit dem tatsächlichen Stand beider Bestände und kündigt den gemeinsamen Blühtag neu an.
    public Result CorrectBloom(int bed){  // ↳ Korrigiert einen Plan nach dem Aufgang.
        if(Diary.Bank?.Blooms?.Find(p=>p.Bed==bed) is not {} plan)return No("Für dieses Beet gibt es keinen Blühplan.");  // ↳ Unbekannter Plan.
        var now=BloomCheck(plan);  // ↳ Aktueller Stand beider Bestände.
        if(now.Stage==BloomStage.Planned)return No($"Erst an Tag {plan.Sow} säen. Nach dem Aufgang lässt sich der Plan korrigieren.");  // ↳ Noch nichts zu korrigieren.
        if(now.Stage==BloomStage.Sown)return No("Der Elternbestand ist noch nicht aufgegangen. Nach der ersten Wachstumsnacht korrigieren.");  // ↳ Vor dem Aufgang fehlt die Grundlage.
        if(now.Mother==0||now.Parent==0)return No(now.Text);  // ↳ Hinfällige oder vorbei geblühte Pläne bleiben, wie sie sind.
        plan.Checked=F.Day;plan.Sow=History(F.Find(bed)!)?.Started??plan.Sow;  // ↳ Hält den Tag der Korrektur und die tatsächliche Aussaat fest.
        if(now.Mother==now.Parent)plan.Bloom=now.Mother;  // ↳ Kündigt den gemeinsamen Blühtag neu an.
        Revision++;  // ↳ Aktualisiert Anzeigen und Speicherstand.
        return Yes(now.Mother==now.Parent?$"Blühplan korrigiert · gemeinsame Blüte an Tag {plan.Bloom}":  // ↳ Die Überschneidung hält.
            $"Blühplan korrigiert · keine gemeinsame Blüte: Mutter an Tag {now.Mother}, Elternbestand an Tag {now.Parent}. Für eine Kreuzung einen weiteren Elternbestand planen.");  // ↳ Nennt die Lücke ehrlich.
    }  // ↳ Ende von CorrectBloom
    public Result DropBloom(int bed){  // ↳ Streicht einen Blühplan.
        if(Diary.Bank is not {Blooms:{} plans}||plans.RemoveAll(p=>p.Bed==bed)==0)return No("Für dieses Beet gibt es keinen Blühplan.");  // ↳ Unbekannter Plan.
        if(plans.Count==0)Diary.Bank.Blooms=null;  // ↳ Ein leeres Feld wird nicht gespeichert.
        Revision++;  // ↳ Aktualisiert Anzeigen und Speicherstand.
        return Yes("Blühplan gestrichen.");  // ↳ Bestätigt das Streichen.
    }  // ↳ Ende von DropBloom
}  // ↳ Ende von Valley

// Ein Elternbestand wird so gesät, dass er mit dem Mutterbeet blüht (BP-038.22). Gespeichert im Zuchtbuch.
public sealed class BloomPlan  // ↳ Hält einen abgestimmten Aussaattag fest.
{  // ↳ Beginn von BloomPlan
    public string Crop="";  // ↳ Art beider Bestände.
    public int Mother,Started,Bed;  // ↳ Mutterbeet, dessen Aussaattag und Beet des Elternbestands.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line;  // ↳ Geplante Linie, 0 steht für Handelssaat.
    public int Sow,Bloom,Made;  // ↳ Aussaattag, angekündigte gemeinsame Blüte und Planungstag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Checked;  // ↳ Tag der Korrektur nach dem Aufgang, 0 davor.
}  // ↳ Ende von BloomPlan
// Planned: noch nicht gesät. Sown: gesät, nicht aufgegangen. Emerged: aufgegangen, Korrektur ausstehend.
// Announced: gemeinsame Blüte wie angekündigt. Moved: gemeinsam, aber verschoben. Broken: Überschneidung aufgehoben. Over: verblüht.
public enum BloomStage { Planned, Sown, Emerged, Announced, Moved, Broken, Over }  // ↳ Stand eines Blühplans.
public sealed record BloomOutlook(BloomStage Stage,int Mother,int Parent,string Text);  // ↳ Stand mit beiden Blühtagen, 0 für keinen.
