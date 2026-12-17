using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Wirkungskette Spätfrost, drittes Paket von Abschnitt 4. Dieser erste Teil erkennt und bucht Frostnächte:
// am Hof und je Freilandbeet, und mindert Güte und Menge erfrorener Beete. Knappheit, Schutz durch Vlies und
// das Fenster folgen im nächsten Schritt. Nur ganze Zahlen, keine eigene Zufallszahl:
// Die Nacht folgt dem Tagesklima des Hofes, unter klarem Himmel fällt sie am tiefsten. Spät heißt hier: im
// Frühling, wenn die Saat schon im Boden ist. Die Stufen folgen den Frostgrenzen der Kulturen.
public sealed record FrostEpisode(int Start,int Nights,int Peak,int Low,int Bitten)
{
    internal bool Valid(int day)=>Start>=1&&Start<=day&&Nights is >=1 and <=FrostLedger.Count&&Peak is 2 or 3&&
        Low is >=FrostLedger.Floor and <0&&Bitten is >=0 and <=DryLedger.Counter;
}

public sealed class FrostLedger
{
    // Ab Common Grad sind übliche Kulturen gefährdet, ab Severe auch abgehärtete. Eine Frostnacht bestimmt
    // Kept Tage lang die Lage im Tal.
    public const int DefaultRule=1,Records=8,Count=99,Floor=-30,Common=-2,Severe=-5,Kept=3;

    public int Rule=DefaultRule;
    // Erster Tag des laufenden Frühlings (0 außerhalb), Frostnächte, Tag und Stufe der letzten Frostnacht,
    // tiefste Nacht in Grad, höchste Stufe, Beetnächte mit Frost und erfrorene Stück bei der Ernte im laufenden
    // oder letzten Frühling. Die Ernte erfrorener Beete fällt oft erst in den Sommer und zählt noch dazu.
    public int Begin,Nights,Last,Level,Low,Peak,Bitten,Lost;
    public List<FrostEpisode> Past=[];

    public static int StageOf(int low)=>low>=0?0:low<=Severe?3:low<=Common?2:1;
    public int StageOn(int day)=>Last>0&&day-Last<Kept?Level:0;
    // Eine Frostnacht trifft junge Triebe sofort: Die Güte sinkt schon mit der ersten, Stück fehlen ab der zweiten.
    public (int Missing,int Grade) Toll(int frost)=>Rule switch{
        1=>(frost>=2?1:0,frost>=1?-1:0),
        2=>(frost>=3?2:frost>=2?1:0,frost>=1?-1:0),
        3=>(frost>=3?3:frost>=2?2:frost>=1?1:0,frost>=1?-1:0),
        _=>(0,0)
    };

    internal bool Valid(int day)
    {
        if(Rule is <0 or >3||Begin<0||Begin>day||Nights is <0 or >Count||Last<0||Last>day||
           Level is <0 or >3||(Last==0)!=(Level==0)||Low<Floor||Low>0||(Nights==0)!=(Low==0)||
           Peak is <0 or >3||(Nights==0)!=(Peak==0)||Nights>0&&Peak<Level||
           Bitten is <0 or >DryLedger.Counter||Lost is <0 or >DryLedger.Counter||Past is not {Count:<=Records})return false;
        int last=day+1;
        foreach(var e in Past){
            if(e==null||!e.Valid(day)||e.Start>=last)return false;
            last=e.Start;
        }
        return Begin==0||Past.Count==0||Past[0].Start<Begin;
    }
}

public sealed partial class Valley
{
    public static string FrostStageName(int stage)=>stage switch{1=>"Frostnacht",2=>"Spätfrost",3=>"Strenger Spätfrost",_=>"Frostfrei"};
    public int FrostRule=>S.Frost?.Rule??FrostLedger.DefaultRule;
    public int FrostStage=>S.Frost?.StageOn(F.Day)??0;
    public int FrostNights=>S.Frost?.Nights??0;
    public int FrostLow=>S.Frost?.Low??0;
    public IReadOnlyList<FrostEpisode> FrostHistory=>S.Frost?.Past??(IReadOnlyList<FrostEpisode>)Array.Empty<FrostEpisode>();

    // Die Nacht nach einem Tag: Klarer Himmel strahlt die meiste Wärme ab, Wolken, Regen und Dunst halten sie.
    public static int NightLow(float day,string weather)=>(int)Math.Floor(day-weather switch{"sun"=>9f,"cloud"=>5f,_=>3f});
    // Grenze der Kultur für die Nacht: Abgehärtete Kulturen erfrieren erst ab Severe, übliche ab Common,
    // wärmeliebende schon in der ersten Frostnacht.
    public static int FrostLimit(PlantRange range)=>range.Low<0?FrostLedger.Severe+1:range.Low>0?1:FrostLedger.Common+1;

    public Result SetFrostRule(int level)
    {
        if(level is <0 or >3)return No("Unbekannte Regelstufe.");
        if(level==FrostRule)return Yes("Spätfrost · "+DryRuleNames[level]);
        var f=S.Frost??=new();
        f.Rule=level;
        Revision++;
        return Yes("Spätfrost · "+DryRuleNames[level]+(level==0?" · ohne Folgen für Hof und Markt":""));
    }

    // Ein Freilandbeet erfriert in einer Frostnacht, wenn seine eigene Nacht unter die Grenze der Kultur fällt.
    // Reife Ernte und Beete unter Glas bleiben unberührt. Der erste Frühling eines Hofes ist Schonzeit: Das Spiel
    // beginnt am ersten Frühlingstag, und die erste Saat soll den ersten Verkauf erreichen.
    public bool FrostGrace=>F.Year==1;
    public bool FrostBite(Tile t,LocalClimate site,PlantRange range)=>S.Frost is {Rule:>0} f&&f.Last==F.Day&&!FrostGrace&&
        t.Crop!=""&&!t.Ready&&Outdoors(t)&&NightLow(site.Temperature,F.Weather)<FrostLimit(range);

    // Wie bei Trockenheit und Nässe zählt eine widerstandsfähige Hofsorte weniger Nächte.
    public (int Missing,int Grade) FrostToll(Tile t)=>History(t) is {Frost:>0} r&&S.Frost is {Rule:>0} f?f.Toll(StressNights(t,r.Frost)):(0,0);
    // Erfrorene Stück, soweit sie über Trockenstress und Fäulnis derselben Ernte hinausgehen.
    public int FrostLoss(Tile t)=>TollLoss(t,Math.Max(DryToll(t).Missing,WetToll(t).Missing),FrostToll(t).Missing);

    // Vor den Beeten: die Nacht nach dem heutigen Tag im Freiland am Hof. Liest nur das Klima des Tages.
    void FrostEvening()
    {
        var f=S.Frost??=new();
        if(F.Season!=0){
            if(f.Begin==0)return;
            if(f.Peak>=2){
                f.Past.Insert(0,new(f.Begin,f.Nights,f.Peak,f.Low,f.Bitten));
                if(f.Past.Count>FrostLedger.Records)f.Past.RemoveAt(FrostLedger.Records);
            }
            f.Begin=0;
            return;
        }
        if(f.Begin==0){f.Begin=F.Day;f.Nights=f.Low=f.Peak=f.Bitten=f.Lost=0;}
        int low=Math.Max(FrostLedger.Floor,NightLow(ClimateAt(Home).Temperature,F.Weather));
        int stage=FrostLedger.StageOf(low);
        if(stage==0)return;
        f.Nights=Math.Min(FrostLedger.Count,f.Nights+1);
        f.Last=F.Day;f.Level=stage;
        f.Low=Math.Min(f.Low,low);f.Peak=Math.Max(f.Peak,stage);
        F.Log.Events.Add(f.Rule==0?$"{FrostStageName(stage)} · {low} °C in der Nacht am Hof.":stage switch{
            1=>$"Frostnacht · {low} °C am Hof. Im Freiland sind wärmeliebende Kulturen gefährdet.",
            2=>$"Spätfrost · {low} °C am Hof. Im Freiland sind auch übliche Kulturen und Blüten gefährdet.",
            _=>$"Strenger Spätfrost · {low} °C am Hof. Im Freiland sind auch abgehärtete Kulturen gefährdet."});
    }
}
