using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Ernteversicherung. Eine freiwillige Police für Beete im Freiland gegen den Wetterschaden, den die
// Wirkungsketten Trockenheit und Dauerregen an der Ernte belegen: fehlende Stück und verlorene Güte
// durch Trockenstress oder Fäulnis aus Staunässe. Beitrag und Erstattung laufen über die gemeinsame
// Buchungsstelle. Ohne Police bleibt alles wie bisher.
public enum CoverCause { Drought, Wet, Both }
public sealed record CoverClaim(int Day,int Bed,string K,int Units,int Lost,int From,int To,decimal Damage,decimal Paid)
{
    // Ältere Belege kennen nur Trockenschaden.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public CoverCause Cause {get;init;}
}
public sealed class CropCover
{
    public const int Records=8;
    // Die Police erstattet diesen Anteil des belegten Schadens. Den Rest trägt der Hof selbst.
    public const decimal Share=.70m;
    public const string Premium="Versicherung",Payout="Entschädigung";
    // Beitrag je Nacht als Anteil am Versicherungswert eines Beetes, je Stufe der Regel Trockenperioden.
    static readonly decimal[] Rates=[0,.005m,.01m,.015m];
    public static decimal RateOf(int rule)=>rule is >=0 and <=3?Rates[rule]:0;
    // Gegen Staunässe derselbe Satz je Stufe der Regel Dauerregen, gewichtet nach der Toleranz des Beetes:
    // staut sich Wasser schon an nassen Tagen (Ton), zählt er anderthalbfach, ab Dauerregen einfach, erst
    // bei Land unter halb. Ein Beet, das gar kein Wasser staut, zahlt dafür nichts.
    public static decimal WetFactor(int tolerance)=>tolerance switch{<=0=>1.5m,1=>1m,2=>.5m,_=>0};
    public static decimal WetRateOf(int rule,int tolerance)=>RateOf(rule)*WetFactor(tolerance);

    // Beginn der laufenden oder letzten Police und Tag ihres Endes, 0 solange sie läuft.
    public int Since,Ended;
    // Summen seit der ersten Police. Sie stimmen mit dem rollenden Kassenbuch überein.
    public decimal Premiums,Claims;
    public int Cases;
    public List<CoverClaim> Recent=[];
    [JsonIgnore] public bool Running=>Since>0&&Ended==0;

    public static bool Valid(State s){
        var f=s.Farm;
        decimal paid=0,refunded=0;
        for(int i=f.Reports.Count;i>=0;i--){
            var log=i==f.Reports.Count?f.Log:f.Reports[i].Log;
            paid+=log.Expense.GetValueOrDefault(Premium);
            refunded+=log.Income.GetValueOrDefault(Payout);
        }
        if(s.Cover is not {} c)return paid==0&&refunded==0;
        if(c.Since<1||c.Since>f.Day||c.Ended!=0&&(c.Ended<c.Since||c.Ended>f.Day)||!Euro.Valid(c.Premiums)||!Euro.Valid(c.Claims)||
           c.Recent is not {Count:<=Records}||c.Cases<c.Recent.Count||paid>c.Premiums||refunded>c.Claims||
           f.Day<=113&&(paid!=c.Premiums||refunded!=c.Claims))return false;
        int last=0;decimal recent=0;
        foreach(var claim in c.Recent){
            if(claim==null||claim.Day<last||claim.Day>f.Day||claim.Bed<1||claim.K==null||!Valley.Content.Crop(claim.K)||claim.Units<1||
               claim.Lost is <0 or >100||claim.From is <0 or >2||claim.To<0||claim.To>claim.From||claim.Lost==0&&claim.To==claim.From||
               !Euro.Valid(claim.Damage)||claim.Damage<=0||claim.Paid<=0||claim.Paid!=Euro.Round(claim.Damage*Share)||!Enum.IsDefined(claim.Cause))return false;
            last=claim.Day;recent+=claim.Paid;
        }
        return recent<=c.Claims;
    }
}

public sealed partial class Valley
{
    public CropCover? Cover=>S.Cover;
    public bool Insured=>S.Cover is {Running:true};
    // Versicherungswert je Stück: der Grundpreis der Ware nach Güte. Tagespreis, Knappheit und
    // ein voller Markt ändern ihn nicht, damit die Erstattung vor der Ernte feststeht.
    public static decimal CoverPrice(string k,int q)=>Euro.Round(Content.Goods[k].Base*(q==0?.8m:q==1?1:1.35m));
    // Versichert ist eine Kulturrunde im Freiland, die nach dem Beginn der Police begann. So fällt
    // jede trockene Nacht dieser Ernte in die Laufzeit.
    public bool Covered(Tile t)=>S.Cover is {Running:true} c&&t.Crop!=""&&Outdoors(t)&&
        History(t) is {} r&&Math.Max(r.Started,r.LastCut)>=c.Since;
    public decimal CoverValue(Tile t)=>t.Crop==""?0:Planting.For(t).Yield*CoverPrice(t.Crop,1);
    // Beitrag einer Nacht. Nur ein wachsendes Beet kann in dieser Nacht Trockenstress oder Staunässe
    // erleiden. Der Teil gegen Staunässe folgt dem Boden: Ton zahlt am meisten, Sand am wenigsten, und
    // eine Drainage senkt ihn, weil sie das Beet zwei Nässestufen mehr vertragen lässt.
    public decimal CoverRate(Tile t)=>CropCover.RateOf(DryRule)+CropCover.WetRateOf(WetRule,DrainageOf(t));
    public decimal CoverPremium(Tile t){
        if(t.Ready||!Covered(t))return 0;
        decimal rate=CoverRate(t);
        return rate==0?0:Math.Max(.01m,Euro.Round(CoverValue(t)*rate));
    }
    public int CoveredBeds=>F.Tiles.Count(Covered);
    public decimal CoverTonight=>F.Tiles.Sum(CoverPremium);

    public string? CoverBlock()=>Insured?"Die Police läuft bereits.":
        DryRule==0&&WetRule==0?"Unter Trockenperioden und Dauerregen „Aus“ entsteht kein Wetterschaden.":
        DryRule>0&&DryStage>0?"Während trockener Tage nimmt die Versicherung keine neuen Verträge an.":
        WetRule>0&&WetStage>0?"Während nasser Tage nimmt die Versicherung keine neuen Verträge an.":null;
    public Result TakeCover(){
        if(CoverBlock() is {} reason)return No(reason);
        var c=S.Cover??=new();
        c.Since=F.Day;c.Ended=0;
        Revision++;
        return Yes($"Ernteversicherung ab Tag {F.Day} · Freilandbeete, die du ab jetzt säst, sind versichert.");
    }
    public Result EndCover(){
        if(S.Cover is not {Running:true} c)return No("Keine laufende Police.");
        c.Ended=F.Day;
        Revision++;
        return Yes("Police beendet · Ab heute Nacht kein Beitrag und keine Erstattung mehr.");
    }

    // Vor dem Trockenstress der Nacht. Reicht die Kasse nicht, endet die Police ohne Schulden.
    string CoverNight(){
        if(S.Cover is not {Running:true} c)return "";
        var beds=F.Tiles.Where(t=>CoverPremium(t)>0).ToArray();
        decimal premium=beds.Sum(CoverPremium);
        if(premium==0)return "";
        if(F.Money<premium||!Euro.Valid(c.Premiums+premium)){
            c.Ended=F.Day;
            return $"Ernteversicherung beendet · Beitrag {Euro.Show(premium)} nicht gedeckt";
        }
        Pay(CropCover.Premium,premium,"",beds.Length);
        c.Premiums+=premium;
        return "";
    }

    // Der belegte Wetterschaden, wenn das Beet jetzt geerntet würde. Fehlende Stück und Güte
    // stammen aus derselben Rechnung, die den Ertrag mindert. Verglichen wird mit derselben Ernte
    // ohne Trockennächte und ohne Fäulnisnächte: Trockenstress und Fäulnis treffen eine Ernte nur
    // einmal mit dem stärkeren Verlust, ein Dauerschaden bliebe auch ohne beide. Frost ist nicht versichert:
    // Er bliebe auch dann, also zählt nur, was Trockenheit und Fäulnis darüber hinaus gekostet haben.
    public CoverClaim? ClaimFor(Tile t){
        if(!Covered(t)||History(t) is not {} r)return null;
        var dry=DryToll(t);var rot=WetToll(t);var frost=FrostToll(t);var hail=HailToll(t);
        // Hagel ist wie Frost nicht versichert: Beide blieben auch ohne Trockenheit und Fäulnis.
        int unpaid=Math.Max(frost.Missing,hail.Missing),scar=Math.Min(frost.Grade,hail.Grade);
        bool dried=dry.Missing>0||dry.Grade<0,rotten=rot.Missing>0||rot.Grade<0;
        if(!dried&&!rotten)return null;
        int units=Game.HarvestUnits(t),lost=TollLoss(t,unpaid,Math.Max(dry.Missing,rot.Missing)),now=Game.Grade(t);
        int sound=Game.GradeWith(t,scar<0?scar:Nature.Damage>0?DamageGrade(t,r.GradeChange):0);
        if(lost==0&&sound<=now)return null;
        decimal full=CoverPrice(t.Crop,sound),damage=lost*full+units*(full-CoverPrice(t.Crop,now));
        decimal paid=Euro.Round(damage*CropCover.Share);
        return damage<=0||paid<=0?null:new(F.Day,t.Id,t.Crop,units,lost,sound,now,damage,paid)
            {Cause=dried&&rotten?CoverCause.Both:rotten?CoverCause.Wet:CoverCause.Drought};
    }
    public static string CauseName(CoverCause cause)=>cause switch{
        CoverCause.Wet=>"Staunässe",CoverCause.Both=>"Trockenheit und Staunässe",_=>"Trockenheit"};
    string SettleClaim(CoverClaim claim){
        if(S.Cover is not {Running:true} c||!Euro.Valid(F.Money+claim.Paid)||!Euro.Valid(c.Claims+claim.Paid))return "";
        Game.BookMoney(CropCover.Payout,claim.Paid,claim.K,claim.Units);
        c.Claims+=claim.Paid;c.Cases++;
        c.Recent.Add(claim);
        if(c.Recent.Count>CropCover.Records)c.Recent.RemoveRange(0,c.Recent.Count-CropCover.Records);
        string name=Content.Goods[claim.K].Name;
        F.Log.Events.Add($"Ernteversicherung · {name} von Beet {claim.Bed}: Schaden durch {CauseName(claim.Cause)} {Euro.Show(claim.Damage)}, Erstattung {Euro.Show(claim.Paid)}.");
        return $"Versicherung erstattet {Euro.Show(claim.Paid)}";
    }

    public static string CoverRule(int rule)=>CropCover.RateOf(rule) is var rate&&rate>0?
        $"{Measures.Number(rate*100,Unit.Percent)} % je Nacht":"kein Beitrag";
    // Beitragssatz in Worten: Trockenheit nach der Regel, Staunässe nach Regel und Boden der Beete.
    public string CoverRates(){
        decimal dry=CropCover.RateOf(DryRule),wet=CropCover.RateOf(WetRule);
        string Pct(decimal x)=>Measures.Number(x*100,Unit.Percent)+" %";
        return dry==0&&wet==0?"kein Beitrag":wet==0?Pct(dry)+" je Nacht":$"bis {Pct(dry+CropCover.WetRateOf(WetRule,0))} je Nacht";
    }
    public string ExplainClaim(CoverClaim c){
        string name=Content.Goods[c.K].Name;
        List<string> parts=[];
        if(c.Lost>0)parts.Add($"{Pieces(c.Lost)} {(c.Lost==1?"fehlte":"fehlten")} zu je {Euro.Show(CoverPrice(c.K,c.From))}");
        if(c.To<c.From)parts.Add($"{Pieces(c.Units)} {(c.Units==1?"kam":"kamen")} in Güte {Content.Quality[c.To]} statt {Content.Quality[c.From]}");
        return $"Tag {c.Day} · {name} von Beet {c.Bed} durch {CauseName(c.Cause)}: {string.Join(", ",parts)}. Schaden {Euro.Show(c.Damage)}, davon {Measures.Number(CropCover.Share*100,Unit.Percent)} % erstattet.";
    }
}
