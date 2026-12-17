using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Ernteversicherung. Eine freiwillige Police für Beete im Freiland gegen den Trockenschaden, den die
// Wirkungskette Trockenheit an der Ernte belegt: fehlende Stück und verlorene Güte. Beitrag und
// Erstattung laufen über die gemeinsame Buchungsstelle. Ohne Police bleibt alles wie bisher.
public sealed record CoverClaim(int Day,int Bed,string K,int Units,int Lost,int From,int To,decimal Damage,decimal Paid);
public sealed class CropCover
{
    public const int Records=8;
    // Die Police erstattet diesen Anteil des belegten Schadens. Den Rest trägt der Hof selbst.
    public const decimal Share=.70m;
    public const string Premium="Versicherung",Payout="Entschädigung";
    // Beitrag je Nacht als Anteil am Versicherungswert eines Beetes, je Stufe der Regel Trockenperioden.
    static readonly decimal[] Rates=[0,.005m,.01m,.015m];
    public static decimal RateOf(int rule)=>rule is >=0 and <=3?Rates[rule]:0;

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
               !Euro.Valid(claim.Damage)||claim.Damage<=0||claim.Paid<=0||claim.Paid!=Euro.Round(claim.Damage*Share))return false;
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
    // Beitrag einer Nacht. Nur ein wachsendes Beet kann in dieser Nacht Trockenstress erleiden.
    public decimal CoverPremium(Tile t){
        decimal rate=CropCover.RateOf(DryRule);
        return rate==0||t.Ready||!Covered(t)?0:Math.Max(.01m,Euro.Round(CoverValue(t)*rate));
    }
    public int CoveredBeds=>F.Tiles.Count(Covered);
    public decimal CoverTonight=>F.Tiles.Sum(CoverPremium);

    public string? CoverBlock()=>Insured?"Die Police läuft bereits.":
        DryRule==0?"Unter Trockenperioden „Aus“ entsteht kein Trockenschaden.":
        DryStage>0?"Während trockener Tage nimmt die Versicherung keine neuen Verträge an.":null;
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

    // Der belegte Trockenschaden, wenn das Beet jetzt geerntet würde. Fehlende Stück und Güte
    // stammen aus derselben Rechnung, die den Ertrag mindert. Verglichen wird mit derselben Ernte
    // ohne Trockennächte: Fäulnis aus Staunässe, Frost und Dauerschaden blieben auch dann, also zahlt
    // die Police nur, was die Trockenheit darüber hinaus gekostet hat.
    public CoverClaim? ClaimFor(Tile t){
        if(!Covered(t)||History(t) is not {} r)return null;
        var dry=DryToll(t);
        if(dry.Missing==0&&dry.Grade==0)return null;
        var rot=WetToll(t);var frost=FrostToll(t);
        int other=Math.Max(rot.Missing,frost.Missing),otherGrade=Math.Min(rot.Grade,frost.Grade);
        int units=Game.HarvestUnits(t),lost=TollLoss(t,other,dry.Missing),now=Game.Grade(t);
        int sound=Game.GradeWith(t,otherGrade<0?otherGrade:Nature.Damage>0?DamageGrade(t,r.GradeChange):0);
        if(lost==0&&sound<=now)return null;
        decimal full=CoverPrice(t.Crop,sound),damage=lost*full+units*(full-CoverPrice(t.Crop,now));
        decimal paid=Euro.Round(damage*CropCover.Share);
        return damage<=0||paid<=0?null:new(F.Day,t.Id,t.Crop,units,lost,sound,now,damage,paid);
    }
    string SettleClaim(CoverClaim claim){
        if(S.Cover is not {Running:true} c||!Euro.Valid(F.Money+claim.Paid)||!Euro.Valid(c.Claims+claim.Paid))return "";
        Game.BookMoney(CropCover.Payout,claim.Paid,claim.K,claim.Units);
        c.Claims+=claim.Paid;c.Cases++;
        c.Recent.Add(claim);
        if(c.Recent.Count>CropCover.Records)c.Recent.RemoveRange(0,c.Recent.Count-CropCover.Records);
        string name=Content.Goods[claim.K].Name;
        F.Log.Events.Add($"Ernteversicherung · {name} von Beet {claim.Bed}: Trockenschaden {Euro.Show(claim.Damage)}, Erstattung {Euro.Show(claim.Paid)}.");
        return $"Versicherung erstattet {Euro.Show(claim.Paid)}";
    }

    public static string CoverRule(int rule)=>CropCover.RateOf(rule) is var rate&&rate>0?
        $"{Measures.Number(rate*100,Unit.Percent)} % je Nacht":"kein Beitrag";
    public string ExplainClaim(CoverClaim c){
        string name=Content.Goods[c.K].Name;
        List<string> parts=[];
        if(c.Lost>0)parts.Add($"{Pieces(c.Lost)} {(c.Lost==1?"fehlte":"fehlten")} zu je {Euro.Show(CoverPrice(c.K,c.From))}");
        if(c.To<c.From)parts.Add($"{Pieces(c.Units)} {(c.Units==1?"kam":"kamen")} in Güte {Content.Quality[c.To]} statt {Content.Quality[c.From]}");
        return $"Tag {c.Day} · {name} von Beet {c.Bed}: {string.Join(", ",parts)}. Schaden {Euro.Show(c.Damage)}, davon {Measures.Number(CropCover.Share*100,Unit.Percent)} % erstattet.";
    }
}
