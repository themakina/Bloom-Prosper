using Bloom;
using System.Text.Json.Serialization;
using static Bloom.Result;
namespace Tal;

public enum TrialQuestion { Irrigation, Spacing, Site, Variety }
public sealed record TrialYield(int Day,int Lot,int Units,int Grade,int Exposure);
public sealed class TrialRow
{
    public int Id,Density,Age,Round,StartMoisture,N,P,K;
    public double SquareMetres=4;
    public bool Roof,Fed;
    public int Nights,DryDays,RainDays,StressDays;
    // Seed line of the bed (0 = trade seed), the day of age a quick line brought along and
    // the nights until the stand was ripe (-1 while it grows). Trials of older saves carry none of them.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Line,Lead,Ripe;
    public decimal Water,Automatic,Untraced,Salt;
    public decimal Treatment,SeedReplacement;
    [JsonIgnore] public decimal Inputs=>Treatment+SeedReplacement;
    [JsonIgnore] public decimal? UnitInputs=>Harvest==null?null:Inputs/Harvest.Units;
    public TrialYield? Harvest;
    internal bool Valid(Farm farm,string key,int start,int ended){
        if(!double.IsFinite(SquareMetres)||SquareMetres<=0||SquareMetres>Cell.Count||Id<1||Id>=farm.Next||!Planting.Valid(Density)||Age<0||Age>=Valley.Content.Goods[key].Days||
            Round<0||Round>=Valley.Content.Goods[key].Cycles||StartMoisture is <0 or >100||
            N is <0 or >100||P is <0 or >100||K is <0 or >100||DryDays<0||DryDays>Nights||
            RainDays<0||RainDays>Nights||Roof&&RainDays>0||StressDays<0||StressDays>Nights||
            Water<0||Water>144m*farm.Day||Water%.01m!=0||Automatic<0||Automatic>Water||Automatic%.01m!=0||
            !Euro.Valid(SeedReplacement)||Treatment<0||Treatment>Water*2.7m||
            Untraced<0||Untraced>Water||Salt<0||Salt>Water*1.1m||
            Line<0||Lead is <0 or >1||Lead>Age||Lead>0&&Line==0||Ripe<-1||Ripe>Nights||Ripe<0&&Harvest!=null)return false;
        int last=ended==0?farm.Day:ended;
        if(Harvest is {} h)return h.Day>=start&&h.Day<=last&&Nights==h.Day-start&&h.Grade is >=0 and <=2&&
            h.Exposure is >=0 and <=2&&h.Units>0&&h.Units<=Planting.For(Valley.Content.Goods[key],Density).On(SquareMetres).Yield+Valley.YieldRoom(key)&&h.Lot>Id&&h.Lot<farm.Next;
        return Nights==last-start&&(ended>0||farm.Find(Id) is {} t&&t.Crop==key&&t.Density==Density&&t.Round==Round&&t.Age>=Age);
    }
}
public sealed record FieldTrial(int Number,int Day,string Crop,TrialQuestion Question,TrialRow A,TrialRow B)
{
    public int Closed;
    public decimal ValueA,ValueB;
    [JsonIgnore] public bool Completed=>A.Harvest!=null&&B.Harvest!=null;
    [JsonIgnore] public bool Running=>Closed==0;
    [JsonIgnore] public bool SameSeed=>A.Line==B.Line;
    // A variety trial compares two seed lots on purpose. Every other question needs the same seed on both beds.
    [JsonIgnore] public bool SameStart=>A.Age-A.Lead==B.Age-B.Lead&&A.Round==B.Round&&A.StartMoisture==B.StartMoisture&&
        A.N==B.N&&A.P==B.P&&A.K==B.K&&A.Roof==B.Roof&&A.Density==B.Density&&(SameSeed||Question==TrialQuestion.Variety);
    internal TrialRow? Match(int id)=>!Running?null:A.Id==id&&A.Harvest==null?A:B.Id==id&&B.Harvest==null?B:null;
}
public sealed class TrialBook
{
    public int Serial;
    public List<FieldTrial> Runs=[];
    internal bool Valid(State state){
        var f=state.Farm;
        if(Runs==null||Serial<0||Runs.Count>f.Tiles.Count+24||Runs.Any(t=>t==null)||
           Runs.DistinctBy(t=>t.Number).Count()!=Runs.Count||Runs.Count(t=>!t.Running)>24)return false;
        var plots=new HashSet<int>();
        foreach(var t in Runs){
            if(t.Number<1||t.Number>Serial||t.Day<1||t.Day>f.Day||!Enum.IsDefined(t.Question)||
               t.Crop==null||!Valley.Content.Crop(t.Crop)||t.A==null||t.B==null||t.A.Id==t.B.Id||
               t.Closed!=0&&(t.Closed<t.Day||t.Closed>f.Day)||!Euro.Valid(t.ValueA)||!Euro.Valid(t.ValueB)||
               !t.A.Valid(f,t.Crop,t.Day,t.Closed)||!t.B.Valid(f,t.Crop,t.Day,t.Closed)||
               !Valley.ValidTrialSeed(state,t))return false;
            if(t.Completed){
                if(t.Closed!=Math.Max(t.A.Harvest!.Day,t.B.Harvest!.Day)||t.A.Harvest.Lot==t.B.Harvest.Lot)return false;
            }else if(t.ValueA!=0||t.ValueB!=0)return false;
            if(!t.Running)continue;
            if(t.A.Harvest==null&&!plots.Add(t.A.Id)||t.B.Harvest==null&&!plots.Add(t.B.Id))return false;
        }
        return Runs.Sum(t=>t.A.Treatment+t.B.Treatment)<=(state.Water.Quality?.AppliedCost??0);
    }
    public FieldTrial? OpenAt(int bed)=>Runs.Find(t=>t.Match(bed)!=null);
    internal void Watered(int bed,decimal amount,bool automatic,Blend? mix,uint seed,decimal treatment){
        if(OpenAt(bed)?.Match(bed) is not {} row)return;
        row.Water+=amount;row.Treatment+=treatment;
        if(automatic)row.Automatic+=amount;
        row.Untraced+=mix?.Legacy??amount;
        if(mix is {} known)row.Salt+=WaterValues.SaltGrams(known,seed);
    }
    internal void Trim(){
        int done=0;
        Runs.RemoveAll(t=>!t.Running&&++done>24);
    }
}

public sealed partial class Valley
{
    public IEnumerable<Tile> StudyBeds(){
        // Scan running experiments once per selection rather than once per field.
        HashSet<int>? occupied=null;
        if(Diary.Trials is {} book){
            foreach(var trial in book.Runs){
                if(!trial.Running)continue;
                occupied??=new();
                if(trial.A.Harvest==null)occupied.Add(trial.A.Id);
                if(trial.B.Harvest==null)occupied.Add(trial.B.Id);
            }
        }
        foreach(var t in F.Tiles)
            if(t.Crop!=""&&!t.Ready&&occupied?.Contains(t.Id)!=true)yield return t;
    }
    internal bool CanStudy(){
        if(Diary.Trials?.Runs.Count>0)return true;
        HashSet<string>? crops=null;
        foreach(var t in StudyBeds())if(!(crops??=new()).Add(t.Crop))return true;
        return false;
    }
    public string StudyBlock(int first,int second){
        if(first<=0||second<=0||first==second)return "Wähle zwei verschiedene, noch wachsende Beete derselben Kultur.";
        if(F.Find(first) is not {} a||F.Find(second) is not {} b||a.Crop==""||a.Ready||b.Ready||a.Crop!=b.Crop||
            By(first)?.Owner!=0||By(second)?.Owner!=0)return "Die beiden Beete brauchen dieselbe wachsende Kultur.";
        if(Diary.Trials?.OpenAt(first)!=null||Diary.Trials?.OpenAt(second)!=null)return "Eines der Beete wird schon beobachtet.";
        if(Diary.Trials?.Serial==int.MaxValue)return "Nummernkreis der Versuche erschöpft.";
        return "";
    }
    // The question "Sorte" needs two different seed lots on top of the common conditions.
    public string StudyBlock(int first,int second,TrialQuestion question){
        string error=StudyBlock(first,second);
        return error!=""||question!=TrialQuestion.Variety?error:VarietyBlock(F.Find(first)!,F.Find(second)!);
    }
    public Result BeginTrial(int first,int second,TrialQuestion question){
        if(!Enum.IsDefined(question))return No("Unbekannte Versuchsfrage.");
        var error=StudyBlock(first,second,question);
        if(error!="")return No(error);
        TrialRow Start(Tile t)=>new(){Id=t.Id,SquareMetres=t.SquareMetres,Density=t.Density,Age=t.Age,Round=t.Round,StartMoisture=t.Soil.Moisture,
            N=t.Soil.N,P=t.Soil.P,K=t.Soil.K,Fed=t.Feed,Roof=By(t.Id)!.Kind=="glass",Line=LineOf(t),Lead=Lead(t),Ripe=-1,
            SeedReplacement=t.Round==0?Game.PurchasePrice(t.Crop,Planting.For(t).Portions):0};
        var log=Diary.Trials??=new();
        var a=F.Find(first)!;var b=F.Find(second)!;
        log.Runs.Insert(0,new(++log.Serial,F.Day,a.Crop,question,Start(a),Start(b)));
        Revision++;
        return Yes("Vergleich gestartet. Die Beobachtung verändert keine Pflege und belegt keine Ware.");
    }
    public Result EndTrial(int number){
        if(Diary.Trials is not {} log||log.Runs.Find(t=>t.Number==number&&t.Running) is not {} trial)
            return No("Der Versuch läuft nicht mehr.");
        trial.Closed=F.Day;log.Trim();Revision++;
        return Yes("Beobachtung beendet. Die bisherigen Werte bleiben im Versuchsarchiv.");
    }
    void StudyNight(HashSet<int> stressed){
        if(Diary.Trials is not {} log)return;
        void Record(TrialRow row){
            if(row.Harvest!=null||F.Find(row.Id) is not {} t)return;
            row.Nights++;
            // The growth of this night follows the entry. A stand found ripe here became so in the night before.
            if(row.Ripe<0&&t.Ready)row.Ripe=row.Nights-1;
            if(!t.Ready){
                if(!Game.Wet(t))row.DryDays++;
                else if(stressed.Contains(t.Id))row.StressDays++;
            }
            if(F.Weather=="rain"&&!row.Roof)row.RainDays++;
            row.Fed|=t.Feed;
        }
        foreach(var t in log.Runs)if(t.Running){Record(t.A);Record(t.B);}
    }
    void TrialPicking(Lot lot,int exposure,bool fed){
        if(Diary.Trials is not {} log||log.OpenAt(lot.Source) is not {} trial)return;
        var row=trial.Match(lot.Source)!;
        if(row.Ripe<0)row.Ripe=row.Nights;
        row.Harvest=new(F.Day,lot.Id,lot.N,lot.Q,exposure);row.Fed|=fed;
        if(!trial.Completed)return;
        trial.Closed=F.Day;
        // Reprice both crops at one and the same spot market. No sale, money or reservation.
        decimal Value(TrialYield y)=>Game.Value(trial.Crop,y.Grade,y.Units);
        trial.ValueA=Value(trial.A.Harvest!);trial.ValueB=Value(trial.B.Harvest!);
        if(trial.Question==TrialQuestion.Variety)VarietyResult(trial);
        log.Trim();
        AddNotice($"Versuch {trial.Number} abgeschlossen · beide Ernten liegen vor.",BulletinKind.Harvest,lot.Source,"trial");
    }
}
