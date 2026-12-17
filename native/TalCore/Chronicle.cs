using System.Globalization;
using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// A distinction is entered once, stamped by the simulation and tied to the measured
// value that justified it. Nothing here pays money, creates a duty or blocks an action.
public sealed record Honour(string Id,int Day,decimal Proof);
// One completed farm year, summed while every daily report of that year still exists.
public sealed record YearPage(int Year,int Harvest,int Sold,decimal Income,decimal Cost,int Prime,string Crop,int CropUnits,decimal BestDay)
{
    [JsonIgnore] public decimal Result=>Income-Cost;
}
public sealed record Mark(decimal Value,int Day);

// Purchase history of one household. Trust grows with each day of purchase, faster with
// Premium goods, and falls with cancelled handovers. A long pause rests the status
// without deleting the history. The next purchase restores it.
public sealed record Patron(int Since,int Last,int Days,int Units,int Prime,int PrimeDays,int PrimeLast,decimal Paid,int Letdowns)
{
    public const int Known=5,Regular=14,Loyal=32,Pause=10,Away=28,Step=2;
    public static readonly int[] Steps=[Known,Regular,Loyal];
    public static readonly string[] Names=["Laufkundschaft","Bekannt","Stammkunde","Treuer Stammkunde"];
    [JsonIgnore] public int Score=>Math.Max(0,Days+PrimeDays-2*Letdowns);
    [JsonIgnore] public int Earned=>Score>=Loyal?3:Score>=Regular?2:Score>=Known?1:0;
    public int Rested(int day)=>day-Last>Away?2:day-Last>Pause?1:0;
    public int Tier(int day)=>Math.Max(0,Earned-Rested(day));
    internal Patron Served(int day,int units,int prime,decimal paid)=>this with{
        Last=day,Days=Days+(Last==day?0:1),Units=Units+units,Prime=Prime+prime,
        PrimeDays=PrimeDays+(prime>0&&PrimeLast!=day?1:0),PrimeLast=prime>0?day:PrimeLast,Paid=Paid+paid};
    internal bool Valid(int day,int visits)=>Since>=1&&Since<=Last&&Last<=day&&Days>=1&&Days<=Last-Since+1&&Days<=visits&&
        Units>=Days&&Prime>=0&&Prime<=Units&&PrimeDays>=0&&PrimeDays<=Math.Min(Days,Prime)&&
        (PrimeLast==0?PrimeDays==0:PrimeDays>=1&&PrimeLast>=Since&&PrimeLast<=Last)&&
        Paid>0&&Euro.Valid(Paid)&&Letdowns is >=0 and <=1_000_000;
}

// A track with a limit counts a current state, such as regular customers. All other
// tracks are lifetime counters, so a stored proof can always be compared with the books.
// Base is what every farm starts with, so that progress begins at zero.
public sealed record HonourTrack(string Key,string Name,string Unit,string One="",bool Money=false,int Limit=0,int Base=0)
{
    public bool Lasting=>Limit==0;
    public string Show(decimal value)=>Money?Euro.Show(value):$"{value:0} {(value==1&&One!=""?One:Unit)}";
    public string Ratio(decimal value,decimal need)=>Money?$"{Euro.Show(value)} von {Euro.Show(need)}":$"{value:0} / {Show(need)}";
    // Progress towards a tier in one short line: the name of the track, unless the unit
    // already names it, and for money what is still missing.
    public string Aim(decimal value,decimal need)=>Money?$"{Name}   ·   noch {Euro.Show(Math.Max(0,need-value))}":
        Unit.Contains(Name,StringComparison.OrdinalIgnoreCase)?Ratio(value,need):$"{Name}   ·   {Ratio(value,need)}";
    // The measured value with the name of its track, unless the unit already names it.
    public string Proof(decimal value)=>Show(value) is var shown&&(shown.Contains(Name,StringComparison.OrdinalIgnoreCase)||
        value==1&&One!=""&&Name.StartsWith(One,StringComparison.OrdinalIgnoreCase))?shown:$"{Name} {shown}";
}
// Row is the place in the catalogue, which only ever grows at its end.
public sealed record HonourDef(string Id,HonourTrack Track,int Tier,decimal Need,int Points,string Title,string Text,int Row);

public static class HonourBook
{
    public static readonly IReadOnlyList<HonourTrack> Tracks=[
        new("ernte","Ernte","Ernten","Ernte"),
        new("absatz","Absatz","Stück verkauft"),
        new("umsatz","Warenumsatz","€",Money:true),
        new("vielfalt","Vielfalt","Erzeugnisse","Erzeugnis"),
        new("guete","Güte Premium","Stück"),
        new("auftrag","Dorfanfragen","Anfragen","Anfrage"),
        new("stamm","Stammkunden","Haushalte","Haushalt",Limit:4),
        new("treue","Treue Stammkunden","Haushalte","Haushalt",Limit:4),
        new("jahre","Hofjahre","Jahre","Jahr"),
        new("tag","Bester Tag","€",Money:true),
        new("land","Hofgröße","Flurstücke","Flurstück",Base:1),
        new("eier","Hühnerhaltung","Eier","Ei"),
        new("obst","Streuobst","Äpfel","Apfel"),
        new("fisch","Fischerei","Fische","Fisch"),
        new("glas","Einkochküche","Gläser","Glas"),
        new("saat","Eigenes Saatgut","Portionen","Portion"),
        new("tilgung","Kredit getilgt","€",Money:true),
        new("ausbau","Hofausbau","Anlagen","Anlage",Limit:9),
        new("schau","Dorfschau","Medaillen","Medaille"),
        new("gold","Goldmedaillen","Goldmedaillen","Goldmedaille"),
        new("klassen","Klassen mit Gold","Klassen mit Gold","Klasse mit Gold"),
        new("siegel","Schausiegel","Erzeugnisse","Erzeugnis",Limit:ShowBook.SealLimit),
        // Lifetime counters of the breeding book and of the staff book. Both only ever grow.
        new("linie","Zuchtbuch","Linien","Linie"),
        new("kreuzung","Kreuzungen","Kreuzungen","Kreuzung"),
        new("sorte","Hofsorten","Hofsorten","Hofsorte"),
        new("samenfest","Samenfeste Linien","samenfeste Linien","samenfeste Linie"),
        new("generation","Generationen","Generationen","Generation"),
        new("selten","Seltene Linien","seltene Linien","seltene Linie"),
        new("mutation","Mutationen","Mutationen","Mutation"),
        new("team","Personal","Einstellungen","Einstellung"),
        new("schicht","Schichten","Schichten","Schicht"),
        new("arbeit","Teamarbeit","Arbeiten","Arbeit"),
        new("kurs","Fortbildungen","Fortbildungen","Fortbildung")
    ];
    // Size of the catalogue in the versions whose saves did not record it yet.
    public const int Early=82;
    public static readonly IReadOnlyList<HonourDef> All=Read();
    public static readonly IReadOnlyDictionary<string,HonourDef> ById=All.ToDictionary(h=>h.Id);
    public static readonly IReadOnlyDictionary<string,HonourDef[]> ByTrack=Tracks.ToDictionary(t=>t.Key,t=>All.Where(h=>h.Track==t).ToArray());
    // Reputation is the sum of all entered distinctions. A rank is a title and opens places for the
    // focus of the farm, never a requirement for basic play.
    public static readonly (int Points,string Title)[] Ranks=[(0,"Neuer Hof"),(8,"Bekannter Garten"),(25,"Geschätzter Hof"),
        (60,"Angesehener Betrieb"),(110,"Musterhof"),(170,"Aushängeschild des Tals"),(250,"Legende des Tals")];
    public static readonly int Total=All.Sum(h=>h.Points);
    public static int Rank(int points){
        int rank=0;
        while(rank+1<Ranks.Length&&points>=Ranks[rank+1].Points)rank++;
        return rank;
    }
    static bool Id(string id)=>id is {Length:>0 and <=24}&&id.All(c=>char.IsAsciiLetterLower(c)||char.IsAsciiDigit(c)||c=='_');
    // A notice names a distinction by its title, so titles are unique and free of the separator.
    static List<HonourDef> Read(){
        using var stream=typeof(HonourBook).Assembly.GetManifestResourceStream("Ehrungen.psv")!;
        using var file=new StreamReader(stream);
        var tracks=Tracks.ToDictionary(t=>t.Key);
        List<HonourDef> list=[];
        HashSet<string> ids=[],titles=[];
        while(file.ReadLine() is {} line){
            if(line.Trim().Length==0)continue;
            var a=line.Split('|');
            if(a.Length!=6||a.Any(string.IsNullOrWhiteSpace)||!Id(a[0])||!ids.Add(a[0])||!tracks.TryGetValue(a[1],out var track)||
               !decimal.TryParse(a[2],NumberStyles.None,CultureInfo.InvariantCulture,out decimal need)||need<1||
               !int.TryParse(a[3],NumberStyles.None,CultureInfo.InvariantCulture,out int points)||points is <1 or >13||
               a[4].Length>40||a[5].Length>120||!titles.Add(a[4])||a[4].Contains('·')||a[5].Contains('·'))
                throw new InvalidDataException("Ehrungen · unvollständige oder doppelte Zeile "+a[0]);
            var prior=list.LastOrDefault(h=>h.Track==track);
            if(prior!=null&&(need<=prior.Need||points<prior.Points)||prior==null&&need<=track.Base||!track.Lasting&&need>track.Limit)
                throw new InvalidDataException("Ehrungen · Stufenfolge oder Obergrenze bei "+a[0]);
            list.Add(new(a[0],track,list.Count(h=>h.Track==track),need,points,a[4],a[5],list.Count));
        }
        if(tracks.Values.Any(t=>list.All(h=>h.Track!=t)))throw new InvalidDataException("Ehrungen · Wertung ohne Stufe.");
        return list;
    }
}

public sealed class Chronicle
{
    public int Since;
    // Lifetime totals that the daily reports forget after 112 days.
    public int Prime,Jars;
    public List<Honour> Honours=[];
    public List<YearPage> Years=[];
    public Dictionary<string,Mark> Records=[];
    public Dictionary<int,Patron> Patrons=[];
    // Every piece judged at a village show, in the order of entry. Absent until the first
    // entry, so that a save without shows keeps the exact fields it was written with.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<ShowEntry>? Shows;
    [JsonIgnore] internal IReadOnlyList<ShowEntry> Judged=>Shows??(IReadOnlyList<ShowEntry>)Array.Empty<ShowEntry>();
    // Rows of the catalogue this farm has been compared with. When a newer version knows
    // more, the tiers its books already prove are entered once without a notice.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Known;
    [JsonIgnore] internal int Seen=>Known==0?HonourBook.Early:Known;
    // The classes of the village show the farm puts its weight on, in the order chosen.
    // Absent until the first choice, so older saves keep their exact fields.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<FocusEntry>? Focus;

    public static readonly IReadOnlyDictionary<string,string> RecordNames=new Dictionary<string,string>{
        ["gewinn"]="Bestes Tagesergebnis",["ernte"]="Größte Tagesernte",["absatz"]="Stärkster Verkaufstag",
        ["kasse"]="Höchster Kassenstand",["verkauf"]="Größte Übergabe",["jahr"]="Bestes Hofjahr",["schau"]="Beste Dorfschau"};
    static readonly string[] daily=["gewinn","ernte","absatz","kasse"];
    static decimal Daily(string key,Report r)=>key switch{
        "gewinn"=>r.Profit,"ernte"=>r.Log.Harvest.Values.Sum(),"absatz"=>r.Log.Sales.Values.Sum(),_=>r.Money};
    internal static bool Facility(string kind)=>kind is "stand" or "shed" or "pump" or "glass" or "apple" or "coop" or "kitchen" or "pond" or "terrace";
    internal static int YearOf(Farm f,int day)=>(day-1)/(4*f.Options.Length)+1;

    internal static decimal Measure(State s,string track){
        var f=s.Farm;
        return track switch{
            "ernte"=>f.Stats["harvests"],
            "absatz"=>f.Stats["sold"],
            "umsatz"=>f.Stats["revenue"],
            "vielfalt"=>f.Collection.Count(e=>e.Value>0),
            "guete"=>(s.Chronicle?.Prime??0)+f.Log.Grades[2],
            "auftrag"=>f.Stats["orders"],
            "stamm"=>s.Chronicle?.Patrons.Values.Count(p=>p.Tier(f.Day)>=2)??0,
            "treue"=>s.Chronicle?.Patrons.Values.Count(p=>p.Tier(f.Day)>=3)??0,
            "jahre"=>f.Year-1,
            "tag"=>f.Record["profit"],
            "land"=>s.Land.Count(p=>p.Owner==0),
            "eier"=>f.Stats["eggs"],
            "obst"=>Valley.TreeFruits.Sum(t=>f.Collection.GetValueOrDefault(t.Key)),
            "fisch"=>f.Collection.Where(e=>Fishery.IsFish(e.Key)).Sum(e=>e.Value),
            "glas"=>s.Chronicle?.Jars??0,
            "saat"=>s.Diary?.OwnSeeds.Values.Sum()??0,
            "tilgung"=>s.Finance?.Repaid??0,
            "ausbau"=>s.Sites.Where(b=>b.Owner==0&&Facility(b.Kind)).Select(b=>b.Kind).Distinct().Count(),
            "schau"=>ShowBook.Count(s.Chronicle,1),
            "gold"=>ShowBook.Count(s.Chronicle,3),
            "klassen"=>ShowBook.GoldClasses(s.Chronicle),
            "siegel"=>Math.Min(ShowBook.SealLimit,ShowBook.Seals(s.Chronicle,f.Day,f.Options.Length).Count()),
            "linie"=>s.Diary?.Bank?.Bred??0,
            "kreuzung"=>s.Diary?.Bank?.Crossed??0,
            "sorte"=>s.Diary?.Bank?.Named??0,
            "samenfest"=>s.Diary?.Bank?.Stable??0,
            "generation"=>s.Diary?.Bank?.Top??0,
            "selten"=>s.Diary?.Bank?.Rare??0,
            "mutation"=>s.Diary?.Bank?.Mutations??0,
            "team"=>s.Staff?.Hires??0,
            "schicht"=>s.Staff?.Shifts??0,
            "arbeit"=>s.Staff?.Tasks??0,
            "kurs"=>s.Staff?.Courses??0,
            _=>throw new InvalidDataException("Unbekannte Wertung "+track)
        };
    }

    // Tiers of one track are entered in order. Several can fall on the same day,
    // for example when an older farm receives its first chronicle. With a first row,
    // only tiers from that row of the catalogue on are entered.
    internal static List<Honour> Award(State s,int from=0){
        var book=s.Chronicle!;
        List<Honour> fresh=[];
        Dictionary<string,int> earned=[];
        foreach(var h in book.Honours)
            if(HonourBook.ById.TryGetValue(h.Id,out var def))earned[def.Track.Key]=earned.GetValueOrDefault(def.Track.Key)+1;
        foreach(var (key,tiers) in HonourBook.ByTrack){
            int have=earned.GetValueOrDefault(key);
            if(have>=tiers.Length)continue;
            decimal value=Measure(s,key);
            for(int i=have;i<tiers.Length&&value>=tiers[i].Need&&tiers[i].Row>=from;i++){
                var entry=new Honour(tiers[i].Id,s.Farm.Day,value);
                book.Honours.Add(entry);fresh.Add(entry);
            }
        }
        return fresh;
    }

    internal void Note(Report r){
        foreach(string key in daily){
            decimal value=Daily(key,r);
            if(value>0&&value>(Records.GetValueOrDefault(key)?.Value??0))Records[key]=new(value,r.Day);
        }
    }
    internal void Bind(YearPage page,Farm f){
        Years.Add(page);
        if(page.Result>0&&page.Result>(Records.GetValueOrDefault("jahr")?.Value??0))
            Records["jahr"]=new(page.Result,page.Year*4*f.Options.Length);
    }
    internal void Handover(int day,decimal paid){
        if(paid>(Records.GetValueOrDefault("verkauf")?.Value??0))Records["verkauf"]=new(paid,day);
    }
    internal void Serve(int buyer,int day,int units,int prime,decimal paid)=>
        Patrons[buyer]=(Patrons.GetValueOrDefault(buyer)??new(day,0,0,0,0,0,0,0,0)).Served(day,units,prime,paid);
    // Trust can only be lost by a household that has bought before.
    internal bool Letdown(int buyer){
        if(!Patrons.TryGetValue(buyer,out var p))return false;
        Patrons[buyer]=p with{Letdowns=Math.Min(1_000_000,p.Letdowns+1)};
        return true;
    }

    internal static YearPage Sum(int year,IEnumerable<(Daybook Log,decimal Plus,decimal Minus)> days){
        int harvest=0,sold=0,prime=0;
        decimal income=0,cost=0;
        decimal? best=null;
        Dictionary<string,int> crops=[];
        foreach(var (log,plus,minus) in days){
            foreach(var (key,n) in log.Harvest){harvest+=n;crops[key]=crops.GetValueOrDefault(key)+n;}
            sold+=log.Sales.Values.Sum();prime+=log.Grades[2];income+=plus;cost+=minus;
            best=best is {} b?Math.Max(b,plus-minus):plus-minus;
        }
        var top=crops.Where(e=>e.Value>0).OrderByDescending(e=>e.Value).ThenBy(e=>e.Key,StringComparer.Ordinal).FirstOrDefault();
        return new(year,harvest,sold,income,cost,prime,top.Key??"",top.Value,best??0);
    }
    // Null unless every day of that year is still present in the rolling daily reports.
    internal static YearPage? Page(Farm f,int year){
        int span=4*f.Options.Length,first=(year-1)*span+1,oldest=f.Day-f.Reports.Count;
        if(year<1||first<oldest||year*span>=f.Day)return null;
        return Sum(year,f.Reports.Skip(first-oldest).Take(span).Select(r=>(r.Log,r.Plus,r.Minus)));
    }

    // An older farm starts with what its books can still prove: lifetime counters, the
    // rolling daily reports and the last receipts. Everything else stays unrecorded.
    internal static Chronicle Begin(State s){
        var f=s.Farm;
        var c=s.Chronicle=new(){Since=f.Day,Known=HonourBook.All.Count};
        // Never more than the harvest book carries. Below zero only where an early
        // version counted today's Premium without entering it in that book.
        long harvested=f.Collection.Values.Sum(n=>(long)n);
        c.Prime=(int)Math.Clamp(Math.Min(f.Reports.Sum(r=>(long)r.Log.Grades[2]),harvested-f.Log.Grades[2]),int.MinValue,int.MaxValue);
        c.Jars=f.Reports.Sum(r=>r.Log.Made.Values.Sum());
        foreach(var r in f.Reports)c.Note(r);
        for(int year=1;year<f.Year;year++)if(Page(f,year) is {} page)c.Bind(page,f);
        if(s.Flow is {} flow)foreach(var e in Enumerable.Reverse(flow.Receipts)){
            if(e.Purpose is not ("Markt" or "Hofstand" or "Dorfrunde" or "Anfrage"))continue;
            c.Handover(e.Day,e.Value);
            if(e.Purpose!="Anfrage")c.Serve(e.Buyer,e.Day,e.Goods.Sum(g=>g.N),e.Goods.Where(g=>g.Q==2).Sum(g=>g.N),e.Value);
        }
        // Receipts and reports of very old versions may predate today's counters. Keep what
        // reconciles. A chronicle without pages, records and customers is valid for every farm.
        if(!Valid(s)){c.Patrons.Clear();c.Records.Remove("verkauf");}
        if(!Valid(s)){c.Records.Clear();c.Years.Clear();c.Jars=0;}
        Award(s);
        return c;
    }

    internal static bool Valid(State s){
        if(s.Chronicle is not {} c)return true;
        var f=s.Farm;
        // Each rule below follows from how the entries are written, for every farm whose
        // other books are valid. A rule that could fail in honest play would block saving.
        long prime=(long)c.Prime+f.Log.Grades[2];
        if(c.Since<1||c.Since>f.Day||c.Known!=0&&c.Known<HonourBook.Early||c.Honours==null||c.Years==null||c.Records==null||c.Patrons==null||
            c.Honours.Count>HonourBook.All.Count||c.Jars<0||c.Jars>(long)f.Day*f.Next||
            prime<0||prime>f.Collection.Values.Sum(n=>(long)n))return false;
        // Before the distinctions, which count medals from these entries.
        if(!ShowBook.Valid(s,c))return false;
        Dictionary<string,int> tiers=[];
        int previous=c.Since;
        foreach(var h in c.Honours){
            if(h==null||h.Id==null||!HonourBook.ById.TryGetValue(h.Id,out var def)||h.Day<previous||h.Day>f.Day)return false;
            previous=h.Day;
            int tier=tiers.GetValueOrDefault(def.Track.Key);
            if(def.Tier!=tier||h.Proof<def.Need||h.Proof!=Euro.Round(h.Proof)||
                h.Proof>(def.Track.Lasting?Measure(s,def.Track.Key):def.Track.Limit))return false;
            tiers[def.Track.Key]=tier+1;
        }
        // After the distinctions, whose days open the places of a focus.
        if(!FocusBook.Valid(c,f))return false;
        int span=4*f.Options.Length,last=0;
        foreach(var y in c.Years){
            if(y==null||y.Year<=last||y.Year>=f.Year||y.Harvest<0||y.Sold<0||y.Prime<0||y.Income<0||y.Cost<0||
                y.Income!=Euro.Round(y.Income)||y.Cost!=Euro.Round(y.Cost)||y.BestDay!=Euro.Round(y.BestDay)||
                y.BestDay>y.Income||y.BestDay<-y.Cost||y.Crop==null||
                (y.Crop==""?y.CropUnits!=0:!Valley.Produce(y.Crop)||y.CropUnits<1||y.CropUnits>y.Harvest))return false;
            last=y.Year;
            if(Page(f,y.Year) is {} exact&&exact!=y)return false;
        }
        for(int year=YearOf(f,c.Since);year<f.Year;year++)if(c.Years.All(y=>y.Year!=year))return false;
        foreach(var (key,m) in c.Records){
            if(m==null||!RecordNames.ContainsKey(key)||m.Value<=0||m.Value!=Euro.Round(m.Value)||m.Day<1||m.Day>(key is "verkauf" or "schau"?f.Day:f.Day-1))return false;
            if(key=="verkauf"){
                if(s.Flow==null||m.Value>s.Flow.Turnover)return false;
            }else if(key=="schau"){
                // Compared with the entries of the shows below.
            }else if(key=="jahr"){
                if(m.Day%span!=0||c.Years.Find(y=>y.Year==m.Day/span) is not {} page||page.Result!=m.Value||
                    c.Years.Any(y=>y.Result>m.Value))return false;
            }else{
                if(key is "ernte" or "absatz"&&m.Value%1!=0||key=="gewinn"&&m.Value>f.Record["profit"])return false;
                // Every day closed since the chronicle began was compared with the record.
                foreach(var r in f.Reports){
                    decimal value=Daily(key,r);
                    if(r.Day>=c.Since&&value>m.Value||r.Day==m.Day&&value!=m.Value)return false;
                }
            }
        }
        long units=0;decimal paid=0;
        foreach(var (id,p) in c.Patrons){
            if(id is <2 or >5||p==null||!p.Valid(f.Day,s.People[id].Visits))return false;
            units+=p.Units;paid+=p.Paid;
        }
        return c.Patrons.Count==0||s.Flow!=null&&units<=s.Flow.Sales&&paid<=s.Flow.Turnover;
    }
}

public sealed record Standing(int Points,int Rank,string Title,int Floor,int Ceiling,string Next,int Honours,int Total);
public sealed record TrackState(HonourTrack Track,decimal Value,int Earned,HonourDef[] Tiers)
{
    public HonourDef? Next=>Earned<Tiers.Length?Tiers[Earned]:null;
    public HonourDef? Latest=>Earned>0?Tiers[Earned-1]:null;
    public int Points=>Tiers.Take(Earned).Sum(t=>t.Points);
    // Share of the way from the last entered tier to the next one.
    public double Progress{get{
        if(Next is not {} next)return 1;
        decimal floor=Latest?.Need??Track.Base;
        return (double)Math.Clamp((Value-floor)/(next.Need-floor),0,1);
    }}
}
public sealed record ChronicleLine(int Day,int Year,string Kind,string Title,string Text,int Points);

public sealed partial class Valley
{
    public Chronicle Annals=>S.Chronicle??Chronicle.Begin(S);
    public Patron? PatronOf(int id)=>S.Chronicle?.Patrons.GetValueOrDefault(id);
    // Percentage points a household adds to its own valuation at the farm stand and at its door.
    public int Loyalty(int id)=>PatronOf(id) is {} p?Patron.Step*p.Tier(F.Day):0;
    // An agreed price may outlive midnight, when a pause can rest the status. The earned
    // level only changes through a purchase or through cancelling that very agreement.
    internal int LoyaltyBound(int id)=>PatronOf(id) is {} p?Patron.Step*p.Earned:0;
    public Standing Standing(){
        var book=Annals;
        var ranks=HonourBook.Ranks;
        int points=book.Honours.Sum(h=>HonourBook.ById[h.Id].Points),rank=HonourBook.Rank(points);
        bool top=rank+1==ranks.Length;
        return new(points,rank,ranks[rank].Title,ranks[rank].Points,top?0:ranks[rank+1].Points,top?"":ranks[rank+1].Title,
            book.Honours.Count,HonourBook.All.Count);
    }
    public IReadOnlyList<TrackState> HonourTracks(){
        var book=Annals;
        var earned=book.Honours.GroupBy(h=>HonourBook.ById[h.Id].Track.Key).ToDictionary(g=>g.Key,g=>g.Count());
        return HonourBook.Tracks.Select(t=>new TrackState(t,Chronicle.Measure(S,t.Key),earned.GetValueOrDefault(t.Key),HonourBook.ByTrack[t.Key])).ToArray();
    }
    // The running year from the same daily books that will form its page.
    public YearPage RunningYear()=>Chronicle.Sum(F.Year,F.Reports.Where(r=>Chronicle.YearOf(F,r.Day)==F.Year)
        .Select(r=>(r.Log,r.Plus,r.Minus)).Append((F.Log,F.Log.Gain,F.Log.Cost)));
    public static string PageText(YearPage p)=>$"{p.Harvest} Stück geerntet · {p.Sold} verkauft · Ergebnis {Euro.Show(p.Result,true)}"+
        (p.Crop==""?".":$" · Kultur des Jahres {Content.Goods[p.Crop].Name} mit {p.CropUnits} Stück.");
    public static string RecordText(string key,Mark m)=>key switch{
        "gewinn"=>$"{Euro.Show(m.Value,true)} Ergebnis an einem Tag.",
        "ernte"=>$"{m.Value:0} Stück an einem Tag geerntet.",
        "absatz"=>$"{m.Value:0} Stück an einem Tag verkauft.",
        "kasse"=>$"{Euro.Show(m.Value)} am Abend in der Hofkasse.",
        "verkauf"=>$"{Euro.Show(m.Value)} bei einer einzelnen Übergabe.",
        "schau"=>$"{m.Value:0} Punkte bei einer Dorfschau.",
        _=>$"{Euro.Show(m.Value,true)} Jahresergebnis."
    };
    // Every permanent entry of the farm history, newest first. The search reaches all years.
    public IReadOnlyList<ChronicleLine> ChronicleLines(string query="",int year=0){
        var book=Annals;
        int span=4*F.Options.Length;
        int Year(int day)=>Chronicle.YearOf(F,day);
        List<ChronicleLine> lines=[new(book.Since,Year(book.Since),"Hof",book.Since==1?"Hof gegründet":"Hofchronik begonnen",
            book.Since==1?$"{S.Name} beginnt in {S.Village} mit einem Landhaus, einem Brunnen und sechs Saatportionen.":
            "Frühere Tage sind so weit eingetragen, wie Hofbuch und Belege sie noch nachweisen.",0)];
        foreach(var p in book.Years)lines.Add(new(p.Year*span,p.Year,"Jahresseite",$"Jahr {p.Year} abgeschlossen",PageText(p),0));
        foreach(var (key,m) in book.Records.OrderBy(e=>e.Value.Day).ThenBy(e=>e.Key,StringComparer.Ordinal))
            lines.Add(new(m.Day,Year(m.Day),"Rekord",Chronicle.RecordNames[key],RecordText(key,m),0));
        foreach(var h in book.Honours){
            var def=HonourBook.ById[h.Id];
            lines.Add(new(h.Day,Year(h.Day),"Auszeichnung",def.Title,$"{def.Text} Beleg · {def.Track.Proof(h.Proof)}.",def.Points));
        }
        foreach(var e in book.Judged){
            var score=ShowScoreOf(e);
            string name=Content.Goods[e.Item].Name;
            lines.Add(new(e.Day,Year(e.Day),"Dorfschau",(score.Medal==0?$"Teilnahme mit {name}":$"{ShowBook.Medals[score.Medal]} für {name}")+$" · {score.Total} Punkte",
                $"{ShowName(e.Day)} · {ShowBrief(e)} · Charge #{e.Lot}.",0));
        }
        foreach(var e in book.Focus??[]){
            if(e.From>F.Day)continue;
            var c=ShowBook.Class(e.Class)!;
            lines.Add(new(e.From,Year(e.From),"Schwerpunkt",$"Schwerpunkt {c.Name}",
                (e.Until==0?$"Seit Tag {e.From}":e.Until<F.Day?$"Von Tag {e.From} bis Tag {e.Until}":$"Seit Tag {e.From}, endet nach Tag {e.Until}")+
                $" · +{FocusBook.Bonus} % am Hofstand und an der Haustür für {c.Items.Length} Erzeugnisse.",0));
        }
        // A named line stays in the breeding book for good, so its entry needs no copy here.
        foreach(var line in S.Diary?.Bank?.Lines.Where(l=>l.Name!=null)??[])
            lines.Add(new(line.NamedOn,Year(line.NamedOn),"Hofsorte",$"{StrainTitle(line)} benannt",
                $"{Standing(line)} · Generation {line.Generation} am Hof · Sortenstabilität {line.Stability} % · Seltenheit {RarityName(line.Rarity)}.",0));
        var tokens=DiscoverySearch.Prepare(query);
        return lines.Select((line,index)=>(line,index))
            .Where(x=>(year==0||x.line.Year==year)&&(tokens.Length==0||DiscoverySearch.Rank(DiscoverySearch.Normalize(x.line.Title),
                DiscoverySearch.Normalize($"{x.line.Title} {x.line.Text} {x.line.Kind} Jahr {x.line.Year} Tag {x.line.Day}"),tokens)>=0))
            .OrderByDescending(x=>x.line.Day).ThenByDescending(x=>x.index).Select(x=>x.line).ToArray();
    }

    // Called after completed work, before and after each daily close. A command without
    // a work step, such as a land purchase, is entered with the next tick of the clock.
    int reviewed=-1;
    void ReviewHonours(){
        _=Annals;
        if(Chronicle.Award(S).Count>0)Revision++;
    }
    // A farm saved by an earlier version may already prove tiers that this catalogue adds.
    // They are entered under the day of loading, before the notices start to compare.
    void AdoptCatalogue(){
        var book=Annals;
        if(book.Seen>=HonourBook.All.Count)return;
        Chronicle.Award(S,book.Seen);
        book.Known=HonourBook.All.Count;
        Revision++;
    }
    void ReviewChanges(){
        if(reviewed==Revision)return;
        ReviewHonours();
        reviewed=Revision;
    }
    void ChronicleNight(Chronicle book,Report report){
        book.Prime+=report.Log.Grades[2];
        book.Jars+=report.Log.Made.Values.Sum();
        book.Note(report);
        int year=Chronicle.YearOf(F,report.Day);
        if(year!=F.Year&&book.Years.All(p=>p.Year!=year)&&Chronicle.Page(F,year) is {} page)book.Bind(page,F);
        Chronicle.Award(S);
    }
}
