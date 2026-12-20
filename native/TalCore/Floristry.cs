using Bloom;
using static Bloom.Result;
namespace Tal;

public enum BouquetPhase { Binding, Bound, Transit, Fetching, Outbound, Vase, Collecting, Returning }

// Ein Eintrag je Stiel. Bei einer Teilmenge können mehrere Stiele aus derselben Charge stammen.
public sealed record Bouquet(string K,int Q,int Day,int A,int B,int C,BouquetPhase Phase=BouquetPhase.Binding,int Sent=0,int Terrace=0)
{
    public const int Size=3;
    public int Count(int id)=>id<=0?0:(A==id?1:0)+(B==id?1:0)+(C==id?1:0);
    [System.Text.Json.Serialization.JsonIgnore] public int Length=>C>0?3:B>0?2:1;
    public int[] Stems()=>C>0?[A,B,C]:B>0?[A,B]:[A];
}

public sealed partial class Valley
{
    // Schnittblumen mit eigener Blütenform in Beet, Vase, Korb und Hofstand. Eine neue Art braucht diese Formen,
    // bevor sie hier steht (BP-035.04). Die Probe --schnittblumen gleicht die Liste mit den Blütenkulturen im Atlas ab.
    public static readonly string[] CutFlowers=["lavender","sunflower","rose","lily","zinnia","cosmos",Wildflower];  // ↳ Sechs Beetkulturen und die Wiesenblumen der eigenen Wiese.
    public static bool CutFlower(string key)=>Array.IndexOf(CutFlowers,key)>=0;  // ↳ Nur diese Blumen lassen sich zu einem Strauß binden, die Wiesenblumen kommen aus Wildflowers.cs.
    const string FlowerHold="Für den Strauß gebunden. Unter Handel → Floristik prüfen.";
    int BoundStems(int id)=>S.Bouquet is {Phase:not BouquetPhase.Transit} b?b.Count(id):0;
    TaskOrder Binding(Bouquet b)=>new("tie",Home.Door,Home.Id,b.K,b.Q,Bouquet.Size);

    public Bouquet? PlanBouquet(string key,int grade,out string reason){
        reason=S.Bouquet!=null?"Prüfe den vorhandenen Strauß in der Floristik.":
            !CutFlower(key)||grade is <0 or >2?"Wähle Rosen, Lilien, Zinnien, Schmuckkörbchen, Lavendel, Sonnenblumen oder Wiesenblumen aus dem Hauslager.":
            FarmClosed||Player.Jobs.Count>0||Player.Next!=null||S.Earth!=null||S.Payload!=null?"Beende zuerst die laufende Arbeit.":
            FreeForSale(key,grade)<Bouquet.Size?"Drei freie Stiele derselben Güte im Haus werden gebraucht.":
            Map.Find(Player.At,Home.Door)==null?"Der Weg zum Haus ist gesperrt. Mache den Eingang frei.":"";
        if(reason!="")return null;
        var ids=Allocate(key,grade,Bouquet.Size);
        return new(key,grade,F.Day,ids[0],ids[1],ids[2]);
    }

    public Result TieBouquet(Bouquet plan){
        var current=PlanBouquet(plan.K,plan.Q,out var reason);
        if(current!=plan)return No(reason!=""?reason:"Die freien Stiele haben sich geändert. Prüfe den Entwurf erneut.");
        S.Bouquet=plan;
        Player.Jobs.Add(Binding(plan));
        Revision++;
        return Yes("Drei Stiele für deinen Strauß reserviert.");
    }

    Result FinishBouquet(){
        if(S.Bouquet is not {Phase:BouquetPhase.Binding} b||!ValidBouquet()){
            S.Bouquet=null;
            return No("Der Strauß konnte nicht gebunden werden. Die übrigen Stiele sind frei.");
        }
        S.Bouquet=b with{Phase=BouquetPhase.Bound};
        return Yes("Dein Strauß ist gebunden. Stelle ihn auf die Terrasse oder verkaufe ihn am Hofstand.");
    }

    public Result UntieBouquet(Bouquet b){
        if(S.Bouquet!=b||b.Phase!=BouquetPhase.Bound)return No("Dieser Strauß ist nicht mehr frei.");
        S.Bouquet=null;
        Revision++;
        return Yes("Drei Stiele sind wieder frei. Die Haltbarkeit bleibt unverändert.");
    }

    public Trade? BouquetOffer(int stallId){
        if(S.Bouquet is not {Phase:BouquetPhase.Bound} b||By(stallId) is not {Kind:"stand",Owner:0} stall||
            FarmClosed||!CanSell(Player,false)||!ValidBouquet())return null;
        return RegionalOffer(stall,b.K,b.Q,Bouquet.Size,false,null,b);  // ↳ Der angebotene Strauß darf nicht auf lose gleichpreisige Stiele ausweichen.
    }

    public Result SellBouquet(Bouquet b,Trade offer){
        if(S.Bouquet!=b||BouquetOffer(offer.Stall)!=offer)
            return No("Strauß oder Angebot geändert. Prüfe den Verkauf erneut.");
        // Ab jetzt besitzt der Transport die Stiele. Es entsteht keine zweite Reservierung.
        S.Bouquet=b with{Phase=BouquetPhase.Transit,Sent=F.Day};
        return StartSale(offer,[b.A,b.B,b.C]);
    }

    void ReturnBouquet(Agent seller){
        if(seller==Player&&S.Bouquet is {Phase:BouquetPhase.Transit} b)
            S.Bouquet=b with{Phase=BouquetPhase.Bound,Sent=0};
    }

    internal static bool VaseJob(string tool)=>tool is "vase_fetch" or "vase_set" or "vase_collect" or "vase_return";
    public string? TableFlowers(int terraceId)=>TableFlowers(terraceId,out _);
    public string? TableFlowers(int terraceId,out int count){
        if(S.Bouquet is {Phase:BouquetPhase.Vase or BouquetPhase.Collecting} b&&b.Terrace==terraceId){
            count=b.Length;
            return b.K;
        }
        count=0;
        return null;
    }
    bool HoldsVase(int id)=>id>0&&S.Bouquet?.Terrace==id;
    const string VaseInUse="Hole den Strauß zuerst von der Terrasse zurück ins Haus.";

    // Für Vorschau, Ausführung und Laden gilt derselbe vollständige Weg.
    TaskOrder[] VaseRoute(Bouquet b,Site seat){
        TaskOrder Step(string action,Site goal)=>new(action,goal.Door,goal.Id,b.K,b.Q,b.Length);
        return b.Phase switch{
            BouquetPhase.Fetching=>[Step("vase_fetch",Home),Step("vase_set",seat)],
            BouquetPhase.Outbound=>[Step("vase_set",seat)],
            BouquetPhase.Collecting=>[Step("vase_collect",seat),Step("vase_return",Home)],
            BouquetPhase.Returning=>[Step("vase_return",Home)],
            _=>[]
        };
    }

    public Result PlaceBouquet(int terraceId)=>PlanVase(terraceId,false);
    public Result CollectBouquet(int terraceId)=>PlanVase(terraceId,true);
    Result PlanVase(int id,bool collect){
        if(By(id) is not {Kind:"terrace",Owner:0} seat)return No("Wähle deine Gartenterrasse.");
        if(S.Bouquet is not {} b||b.Phase!=(collect?BouquetPhase.Vase:BouquetPhase.Bound)||collect&&b.Terrace!=id||!ValidBouquet())
            return No(collect?"Auf dieser Terrasse steht kein freier Strauß.":"Binde im Handel zuerst einen Strauß.");
        if(FarmClosed||Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null||S.Earth!=null)
            return No("Schließe zuerst die laufende Arbeit ab.");
        var planned=b with{Terrace=id,Phase=collect?BouquetPhase.Collecting:BouquetPhase.Fetching};
        var route=VaseRoute(planned,seat);
        var from=Player.Next??Player.At;
        foreach(var job in route){
            if(Map.Find(from,job.Goal)==null)return No(job.Id==id?"Mache den Zugang zur Terrasse frei.":"Mache den Hauszugang frei.");
            from=job.Goal;
        }
        S.Bouquet=planned;
        Player.Jobs.AddRange(route);
        Revision++;
        return Yes(collect?"Strauß vom Gartentisch zurückholen.":"Strauß zum Gartentisch bringen.");
    }

    static Bouquet? AtHome(Bouquet b)=>b.Length==Bouquet.Size?b with{Terrace=0,Phase=BouquetPhase.Bound}:null;
    Result FinishVase(){
        if(S.Bouquet is not {} b||!ValidBouquet())return No("Der Weg zur Vase hat sich geändert.");
        S.Bouquet=b.Phase switch{
            BouquetPhase.Fetching=>b with{Phase=BouquetPhase.Outbound},
            BouquetPhase.Outbound=>b with{Phase=BouquetPhase.Vase},
            BouquetPhase.Collecting=>b with{Phase=BouquetPhase.Returning},
            _=>AtHome(b)
        };
        return Yes(b.Phase switch{
            BouquetPhase.Outbound=>"Die Blumen stehen auf dem Gartentisch.",
            BouquetPhase.Returning=>S.Bouquet==null?"Die übrigen Stiele sind im Haus wieder frei.":"Der Strauß ist wieder im Haus.",
            _=>"Blumen aufgenommen."
        });
    }

    // Vor der Abholung bleibt der Strauß am Platz. Auf dem Arm muss er erst nach Hause.
    void StopVase(){
        var b=S.Bouquet!;
        if(b.Phase==BouquetPhase.Fetching)S.Bouquet=AtHome(b);
        else if(b.Phase==BouquetPhase.Collecting)S.Bouquet=b with{Phase=BouquetPhase.Vase};
        else {
            var returning=b with{Phase=BouquetPhase.Returning};
            S.Bouquet=returning;
            Player.Jobs.AddRange(VaseRoute(returning,By(b.Terrace)!));
        }
        Say(Player.Jobs.Count==0?"Blumen bleiben an ihrem Platz.":"Die Blumen werden zuerst zum Haus zurückgebracht.");
    }

    void WiltBouquet(){
        if(S.Bouquet is not {} b||b.Stems().All(id=>FindLot(id) is {} l&&l.Until>F.Day))return;
        if(b.Terrace!=0){
            // Die normale Verderbsbuchung bleibt allein bei CloseDate. Hier ändert sich nur die Bindung.
            var fresh=b.Stems().Where(id=>FindLot(id) is {} lot&&lot.Until>F.Day).ToArray();
            if(fresh.Length>0){
                S.Bouquet=b with{A=fresh[0],B=fresh.ElementAtOrDefault(1),C=0};
                if(b.Phase!=BouquetPhase.Vase)
                    for(int i=0;i<Player.Jobs.Count;i++)Player.Jobs[i]=Player.Jobs[i] with{Units=fresh.Length};
                Revision++;
                return;
            }
            if(b.Phase!=BouquetPhase.Vase){
                Player.Jobs.Clear();Player.Road.Clear();Player.Work=0;
            }
            Revision++;
        }
        if(b.Phase==BouquetPhase.Binding)Halt(false,false);
        // Die normale Abschreibung entfernt nur die tatsächlich abgelaufenen Chargen.
        S.Bouquet=null;
    }

    internal bool ValidBouquet(){
        bool moving=Player.Jobs.Exists(j=>VaseJob(j.Tool));
        if(S.Bouquet is not {} b)return !moving&&!Player.Jobs.Exists(j=>j.Tool=="tie");
        if(b.A<=0||b.B<0||b.C<0||b.B==0&&b.C!=0)return false;
        if(!CutFlower(b.K)||b.Q is <0 or >2||b.Day<1||b.Day>F.Day)return false;
        if(b.Day==F.Day&&b.Length<Bouquet.Size)return false;  // ↳ Vor dem ersten Tagesabschluss seit dem Binden kann noch kein Stiel verwelkt sein.
        foreach(int id in b.Stems()){
            if(FindLot(id) is not {Store:0,HeldSince:0} l||l.K!=b.K||l.Q!=b.Q||l.Day>b.Day||l.Until<F.Day||
                Carried(id)||CrewCarries(id)||Uncommitted(l)<0)return false;
        }
        if(b.Phase!=BouquetPhase.Transit&&b.Sent!=0)return false;
        if(b.Phase is BouquetPhase.Fetching or BouquetPhase.Outbound or BouquetPhase.Vase or BouquetPhase.Collecting or BouquetPhase.Returning){
            if(By(b.Terrace) is not {Kind:"terrace",Owner:0} seat||Player.Jobs.Exists(j=>j.Tool=="tie"))return false;
            if(b.Phase==BouquetPhase.Vase)return !moving;
            return Player.Dispatch==null&&S.Payload==null&&S.Earth==null&&Trip?.Actor!=0&&Player.Jobs.SequenceEqual(VaseRoute(b,seat));
        }
        if(moving||b.Terrace!=0||b.Length!=Bouquet.Size)return false;
        if(b.Phase==BouquetPhase.Binding)return Player.Jobs.Count==1&&Player.Jobs[0]==Binding(b);
        if(Player.Jobs.Any(j=>j.Tool=="tie"))return false;
        if(b.Phase==BouquetPhase.Bound)return true;
        if(b.Phase!=BouquetPhase.Transit||b.Sent<b.Day||b.Sent>F.Day||Player.Dispatch is not {} ids||!ids.SequenceEqual(b.Stems()))return false;
        var job=Player.Jobs.FirstOrDefault(j=>j.Tool is "sell" or "return");
        return job!=null&&job.Units==Bouquet.Size&&job.K==b.K&&job.Q==b.Q&&
            (job.Tool=="return"||job is {RegionalPrice:true,Direct:false,Request:0,Cents:true,UnitPrice:0}&&(job.Agreed==0)==(b.Sent==F.Day)&&By(job.Id) is {Kind:"stand",Owner:0});
    }
}
