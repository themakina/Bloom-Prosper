using static Bloom.Result;
namespace Bloom;

public readonly record struct Job(string Tool,Point Point,int Id=0,string Choice="",bool Diag=false){public int Density {get;init;} public int Carry {get;init;}}
// Optional site model for spatial clients. All crop accounting stays in Game.
public readonly record struct GrowthImpact(int Missing,int Grade,int Evaporation,bool Paused);

public sealed partial class Game
{
    // Spatial farms apply rainfall to exposed soil at dawn. The original flat farm
    // retains its weather shortcut and sprinkler rules.
    public bool RainStoredInSoil {get;init;}
    public Func<Tile,bool>? RaisedBed {get;init;}
    public const int RaisedDrain=5;
    public Func<Tile,GrowthImpact>? Conditions {get;init;}
    // Optional regional chain for spatial clients. Daybreak runs once per closed day, after the
    // weather has changed and before the price change is recorded. Scarcity is a surcharge in
    // percent. Neither hook may draw from the farm's random sequence.
    public Action<Report>? Daybreak {get;init;}
    public Func<string,int>? Scarcity {get;init;}
    GrowthImpact Impact(Tile t)=>Conditions?.Invoke(t)??default;
    public int Moisture(Tile t)=>t.Water||!RainStoredInSoil&&(S.Weather=="rain"||S.Tiles.Any(o=>o.Kind=="sprinkler"&&(o.Pos-t.Pos).Cells<=1.55))
        ?100:S.Options.Reserve?t.Soil.Moisture:0;
    public decimal ExactMoisture(Tile t){
        int wet=Moisture(t);
        return S.Options.Reserve&&wet<100?t.Soil.ExactMoisture:wet;
    }
    public bool Wet(Tile t)=>Moisture(t)>=(t.Crop==""?100:Planting.For(t).Water);
    public bool Rotation(Tile t,string crop)=>t.Last!=""&&Book.Goods[t.Last].Family!=Book.Goods[crop].Family;
    // Estimate through the next harvest assuming no further fertiliser. At maturity
    // only the real deficit recorded by Grow matters. Never lose the basic harvest.
    public int HarvestUnits(Tile t)=>t.Crop==""?0:ProjectedYield(t,Impact(t).Missing);

    // Gleiche Pflanzdichte, Nährstoffgrenze und Mindesternte auch für den
    // Vergleich mit einem anderen Standortverlust. Keine Bestandsänderung.
    public int ProjectedYield(Tile t,int local){
        if(t.Crop=="")return 0;
        if(t.RemainingCrop>0)return t.RemainingCrop;
        var pattern=Planting.For(t);
        if(t.Density<=0||!S.Options.Nutrients)return Math.Max(1,pattern.Yield-local);
        var s=t.Soil;
        int left=Math.Max(0,Book.Goods[t.Crop].Days-t.Age);
        bool shortfall=s.Deficit||s.N<pattern.N*left||s.P<pattern.P*left||s.K<pattern.K*left;
        return Math.Max(1,pattern.Yield-local-(shortfall?1:0));
    }
    public double WeedChance(Tile t){
        if(!S.Options.Weeds||t.Crop==""||t.Weed||t.Ready)return 0;
        // More exposed soil between rows leaves more space for weeds. Keep
        // the same random draw and original probability at normal spacing.
        var g=Book.Goods[t.Crop];
        double chance=t.Density==-2?.20:.115*((double)g.Across/(g.Across+t.Density));
        return RaisedBed?.Invoke(t)==true?chance*.5:chance;
    }
    // Both the forecast and the actual growth step use this water balance.
    public decimal NightMoisture(Tile t,decimal stored,bool grows,int evaporation){
        if(!S.Options.Reserve)return 0;
        int use=grows?Planting.For(t).Water:t.Crop==""?25:15;
        if(grows&&RaisedBed?.Invoke(t)==true)use+=RaisedDrain;
        return Math.Max(0,stored-use-evaporation);
    }
    public int Grade(Tile t)=>GradeWith(t,Impact(t).Grade);
    // Dieselbe Güte bei einem anderen Standorteinfluss, etwa ohne einen belegten Schaden. Keine Bestandsänderung.
    public int GradeWith(Tile t,int site)=>Math.Clamp(1-(t.Crop==""?0:Planting.For(t).GradePenalty)+(t.Feed?1:0)+(Rotation(t,t.Crop)?1:0)-Math.Min(t.Care,2)
        -(S.Options.Nutrients&&t.Soil.Deficit?1:0)-(t.Exposure>=2?1:0)+site,0,2);
    public string Advice(Tile t,string crop)=>Advice(t,crop,0);
    public string Advice(Tile t,string crop,int density){
        var a=Book.Goods[crop];var soil=t.Soil;
        var first=t.Crop==""?null:Book.Goods[t.Crop];
        int remaining=first==null?0:first.Days-t.Age+first.Regrow*(first.Cycles-t.Round-1);
        int n=a.Days+a.Regrow*(a.Cycles-1);
        var future=Planting.For(a,density);
        var present=first==null?default:Planting.For(first,t.Density);
        List<string> low=[];
        if(soil.N-present.N*remaining<n*future.N)low.Add("Stickstoff");
        if(soil.P-present.P*remaining<n*future.P)low.Add("Phosphor");
        if(soil.K-present.K*remaining<n*future.K)low.Add("Kalium");
        string last=t.Crop!=""?t.Crop:t.Last;
        string bonus=last!=""&&Book.Goods[last].Family!=a.Family?"Familienwechsel  ·  ":"";
        return bonus+(!S.Options.Nutrients?"Bodenregel aus":low.Count==0?"Nährstoffe reichen":"Knapp: "+string.Join(", ",low));
    }
    void Work(int xp=1){S.Xp+=xp;if(S.Options.Health)S.Health=Math.Max(15,S.Health-1);}
    public static bool PerennialHerb(string crop)=>crop is "chive" or "lavender" or "mint";
    public Result Apply(Job job)
    {
        var tool=job.Tool;var c=job.Choice;
        if(tool=="walk")return Yes("");
        if(tool is "hoe" or "build"){
            var k=tool=="hoe"?"bed":c;
            if(k!="bed"&&!Book.Decor.ContainsKey(k))return No("Objekt fehlt.");
            var tile=new Tile{Kind=k,Pos=job.Point,Diag=job.Diag};
            decimal cost=k=="bed"?0:Book.Decor[k].Cost;
            if(!CanPlace(tile)||S.Tiles.Count>=200)return No("An diesem Platz ist kein Bau möglich.");
            if(S.Money<cost)return No("Zu wenig Münzen.");
            tile.Id=S.Next++;S.Tiles.Add(tile);
            if(cost>0)BookMoney("Gestaltung",-cost);
            S.Stats[tile.Bed?"dug":"built"]++;Remember(new(){Add=tile.Id,Cost=cost});
            Work(0);return Yes(tile.Bed?"Neues Beet":Book.Decor[k].Name+"  ·  −"+cost);
        }
        var t=S.Find(job.Id);
        if(t==null)return No("Der Platz hat sich geändert.");
        if(tool=="remove"){
            if(t.Crop!="")return No("Ernte zuerst die Pflanze.");
            S.Tiles.Remove(t);Remember(new(){Removed=t});return Yes("Abgeräumt");
        }
        if(!t.Bed){
            if(t.Kind=="bench"&&tool=="hand"){S.Health=100;return Yes("Ausgeruht");}
            return No(Book.Decor[t.Kind].Name+"  ·  V versetzt, der Spaten entfernt");
        }
        if(tool=="hand"&&t.Weed){t.Weed=false;Work();return Yes("Gejätet");}
        if(tool=="cutback"&&!PerennialHerb(t.Crop))return No("Kein ausdauerndes Schnittkraut.");
        if(tool is "basket" or "cutback"||tool=="hand"&&t.Ready){
            if(!t.Ready)return No("Hier ist noch nichts reif.");
            string k=t.Crop;var g=Book.Goods[k];int q=Grade(t), units=HarvestUnits(t);
            int total=units;
            if(job.Carry>0)units=Math.Min(units,job.Carry);
            if(!Put(k,q,units))return No("Beide Lager sind voll.");
            Add(S.Collection,k,units);Add(S.Log.Harvest,k,units);S.Log.Grades[q]+=units;
            if(units<total){
                t.RemainingCrop=total-units;t.PickedCrop+=units;
                return Yes($"+{units} {g.Name} · noch {t.RemainingCrop} auf dem Beet");
            }
            t.RemainingCrop=t.PickedCrop=0;
            S.Stats["harvests"]++;Work(3);t.Last=k;t.Round++;
            // A deliberate cut leaves mature roots in the last productive
            // cycle. A regular final harvest can still clear the stand.
            if(tool=="cutback")t.Round=Math.Min(t.Round,g.Cycles-1);
            if(t.Round<g.Cycles)t.Age=g.Days-g.Regrow;
            else{t.Density=0;t.Crop="";t.Age=0;t.Round=0;}
            t.Water=t.Feed=t.Weed=t.Soil.Deficit=false;t.Care=0;t.Exposure=t.Ripening=0;
            return Yes($"+{units} {g.Name}  ·  {Book.Quality[q]}");
        }
        if(tool=="seed"){
            if(t.Crop!="")return No("Hier wächst schon etwas.");
            if(!Book.Crop(c)||!Planting.Valid(job.Density))return No("Ungültige Aussaat.");
            int portions=Planting.For(Book.Goods[c],job.Density).On(t.SquareMetres).Portions;
            if(S.Seeds[c]<portions)return No("Saatgut fehlt. Mit M zum Markt.");
            t.LocalBook=Book;t.Exposure=t.Ripening=0;S.Seeds[c]-=portions;t.Density=job.Density;S.Stats["sown"]++;t.Crop=c;t.Age=t.Round=0;
            if(t.Plan==c)t.Plan="";
            Work();return Yes(Book.Goods[c].Name+" gesät");
        }
        if(t.Ready)return No("Ernte zuerst die Pflanze.");
        if(tool=="compost"){
            if(t.Feed||S.Items["compost"]<1)return No(t.Feed?"Bereits gedüngt.":"Kompost gibt es am Markt.");
            if(S.Options.Nutrients){
                var d=t.Soil;
                d.N=Math.Min(100,d.N+40);d.P=Math.Min(100,d.P+30);d.K=Math.Min(100,d.K+40);d.Deficit=false;
            }
            t.Feed=true;S.Items["compost"]--;Work();return Yes("Gedüngt");
        }
        if(tool is "water" or "hand"){
            int count=0;
            foreach(var o in S.Tiles)if(o.Bed&&!o.Ready&&(o==t||S.Up["water"]>0&&(o.Pos-t.Pos).Cells<=1.05)&&!Wet(o)){
                o.Water=true;count++;
            }
            if(count==0)return No("Schon feucht.");
            Work();return Yes(count==1?"Gegossen":$"{count} Beete gegossen");
        }
        return No("Wähle ein Werkzeug.");
    }
    public void SetLength(int length)
    {
        if(length is not (7 or 14 or 28))return;
        S.Calendar=S.Calendar/S.Options.Length*length+Math.Min(S.Date-1,length-1);
        S.Options.Length=length;
    }
    void Grow()
    {
        int thirsty=0,weeds=0,low=0;
        foreach(var t in S.Tiles.Where(o=>o.Bed)){
            var d=t.Soil;int water=Moisture(t);
            var g=Book.Goods.GetValueOrDefault(t.Crop);
            var use=g==null?default:Planting.For(t);
            var site=g!=null&&!t.Ready?Impact(t):default;
            bool grows=g!=null&&!t.Ready&&water>=use.Water&&!site.Paused;
            decimal stored=water==100?100:d.ExactMoisture;
            d.SetMoisture(NightMoisture(t,stored,grows,site.Evaporation));
            t.Water=false;
            if(g==null){
                int Rest(int n)=>n<70?Math.Min(n+6,70):n;
                if(S.Options.Nutrients){d.N=Rest(d.N);d.P=Rest(d.P);d.K=Rest(d.K);}
                continue;
            }
            if(t.Ready)continue;
            if(!grows){if(!site.Paused)thirsty++;continue;}
            if(S.Options.Nutrients){
                d.Deficit|=d.N<use.N||d.P<use.P||d.K<use.K;
                d.N=Math.Max(0,d.N-use.N);d.P=Math.Max(0,d.P-use.P);d.K=Math.Max(0,d.K-use.K);
                if(d.Deficit)low++;
            }
            t.Age++;S.Log.Grown++;
            if(S.Options.Weeds&&t.Weed)t.Care++;
            if(!t.Ready&&S.Options.Weeds&&!t.Weed&&Rand()<WeedChance(t)){t.Weed=true;weeds++;}
        }
        if(thirsty>0)S.Log.Events.Add($"{thirsty} trockene Beete haben eine Wachstumspause eingelegt.");
        if(low>0)S.Log.Events.Add($"Nährstoffmangel auf {low} Beeten. Kompost oder eine Anbaupause hilft.");
        if(weeds>0)S.Log.Events.Add($"Neues Unkraut auf {weeds} Beet{(weeds>1?"en":"")}. Mit der Hand jäten.");
    }
    public Report Finish()=>Finish(true,null);

    // In a spatial farm each stove runs its own first unfinished batch.
    // The legacy client has one implicit stove and a pair of starter hens.
    public Report Finish(bool starterHens,IReadOnlySet<int>? activeBatches)
    {
        Grow();
        var l=S.Log;
        if(starterHens)AdvanceStarterHens(l);
        var cooking=S.Kitchen.Where(b=>b.Left>0);
        foreach(var job in activeBatches==null?cooking.Take(1):cooking.Where(b=>activeBatches.Contains(b.Id))){
            if(--job.Left!=0)continue;
            Add(l.Made,job.K,1);
            l.Events.Add(Book.Goods[job.K].Name+" ist fertig. Hole dein Glas in der Küche ab.");
        }
        return CloseDay(l);
    }
    void AdvanceStarterHens(Daybook l)
    {
        var c=S.Chickens;
        c.Joy=Math.Clamp(c.Joy+(c.Fed?6:-10),0,100);
        l.Eggs=c.Fed?Math.Min(6-c.Eggs,c.Joy>=50?2:1):0;c.Eggs+=l.Eggs;
        l.Events.Add(!c.Fed?"Ohne Futter haben die Hennen keine neuen Eier gelegt.":l.Eggs==0?"Das Nest ist voll.":$"Im Nest liegen {l.Eggs} neue Eier.");
        c.Fed=c.Pet=false;
    }
    Report CloseDay(Daybook l)
    {
        var r=new Report{Day=S.Day,Date=S.Date,Season=S.Season,Year=S.Year,Health=S.Health,Xp=S.Xp,Fame=S.Fame,
            Used=S.Used(true)+S.Used(false),Capacity=S.Capacity(true)+S.Capacity(false),Log=l,
            Plus=l.Gain,Minus=l.Cost,Profit=l.Gain-l.Cost,Money=S.Money};
        S.Record["profit"]=Math.Max(S.Record["profit"],r.Profit);
        Add(S.Record,"gain",r.Plus);Add(S.Record,"cost",r.Minus);
        foreach(var (k,g) in Book.Goods){
            var m=S.Market[k];m.History.Add(Price(k));
            if(m.History.Count>28)m.History.RemoveAt(0);
            m.Supply=Math.Max(0,(int)(m.Supply*.65)-1);
            // Weekday demand uses no random draw. Adding a local special must never change weather or seed rolls.
            m.Interest=Book.Recipe(k)?S.Market[g.Input].Interest:
                g.WeeklyDemand?(S.Day%7 is 4 or 5?1.12:S.Day%7==0?.92:1):Math.Clamp(.65*m.Interest+.35*(.73+.54*Rand()),.82,1.18);
        }
        S.Day++;S.Calendar++;S.Minutes=420;S.Weather=S.Forecast;S.DailySeed=false;
        var w=Rand();bool winter=(S.Calendar+1)/S.Options.Length%4==3;
        S.Forecast=w<.26?(winter?"snow":"rain"):w<.48?"cloud":w<.55?"mist":winter&&w>.83?"snow":"sun";
        Daybreak?.Invoke(r);
        foreach(var k in Book.Goods.Keys)r.Delta[k]=Price(k)-S.Market[k].History[^1];
        if(S.Season!=r.Season)l.Events.Add("Die neue Jahreszeit hat begonnen.");
        S.Health=Math.Min(100,S.Health+60);S.Log=new();S.Undo.Clear();
        S.Reports.Add(r);if(S.Reports.Count>112)S.Reports.RemoveAt(0);
        TopUpOrders();
        Director.Step(this,r);
        return r;
    }
}
