using Bloom;
using static Bloom.Result;
namespace Tal;

public enum BouquetPhase { Binding, Bound, Transit }

// Ein Eintrag je Stiel. Bei einer Teilmenge können mehrere Stiele aus derselben Charge stammen.
public sealed record Bouquet(string K,int Q,int Day,int A,int B,int C,BouquetPhase Phase=BouquetPhase.Binding,int Sent=0)
{
    public const int Size=3;
    public int Count(int id)=>(A==id?1:0)+(B==id?1:0)+(C==id?1:0);
    public int[] Stems()=>[A,B,C];
}

public sealed partial class Valley
{
    public static bool CutFlower(string key)=>key is "lavender" or "sunflower";
    const string FlowerHold="Für den Strauß gebunden. Unter Handel → Floristik prüfen.";
    int BoundStems(int id)=>S.Bouquet is {Phase:not BouquetPhase.Transit} b?b.Count(id):0;
    TaskOrder Binding(Bouquet b)=>new("tie",Home.Door,Home.Id,b.K,b.Q,Bouquet.Size);

    public Bouquet? PlanBouquet(string key,int grade,out string reason){
        reason=S.Bouquet!=null?"Löse oder verkaufe zuerst den vorhandenen Strauß.":
            !CutFlower(key)||grade is <0 or >2?"Wähle Lavendel oder Sonnenblumen aus dem Hauslager.":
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
        return Yes("Dein Strauß ist gebunden. Im Handel kannst du ihn am Hofstand anbieten.");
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
        return RegionalOffer(stall,b.K,b.Q,Bouquet.Size,false,null) is {} quote?quote with{BoundFlowers=true}:null;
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

    void WiltBouquet(){
        if(S.Bouquet is not {} b||b.Stems().All(id=>FindLot(id) is {} l&&l.Until>F.Day))return;
        if(b.Phase==BouquetPhase.Binding)Halt(false,false);
        // Die normale Abschreibung entfernt nur die tatsächlich abgelaufenen Chargen.
        S.Bouquet=null;
    }

    internal bool ValidBouquet(){
        if(S.Bouquet is not {} b)return !Player.Jobs.Any(j=>j.Tool=="tie");
        if(!CutFlower(b.K)||b.Q is <0 or >2||b.Day<1||b.Day>F.Day)return false;
        foreach(int id in b.Stems()){
            if(FindLot(id) is not {Store:0,HeldSince:0} l||l.K!=b.K||l.Q!=b.Q||l.Day>b.Day||l.Until<F.Day||
                Carried(id)||CrewCarries(id)||Uncommitted(l)<0)return false;
        }
        if(b.Phase!=BouquetPhase.Transit&&b.Sent!=0)return false;
        if(b.Phase==BouquetPhase.Binding)return Player.Jobs.Count==1&&Player.Jobs[0]==Binding(b);
        if(Player.Jobs.Any(j=>j.Tool=="tie"))return false;
        if(b.Phase==BouquetPhase.Bound)return true;
        if(b.Phase!=BouquetPhase.Transit||b.Sent<b.Day||b.Sent>F.Day||Player.Dispatch is not {} ids||!ids.SequenceEqual(b.Stems()))return false;
        var job=Player.Jobs.FirstOrDefault(j=>j.Tool is "sell" or "return");
        return job!=null&&job.Units==Bouquet.Size&&job.K==b.K&&job.Q==b.Q&&
            (job.Tool=="return"||job is {RegionalPrice:true,Direct:false,Request:0,Cents:true,UnitPrice:0}&&(job.Agreed==0)==(b.Sent==F.Day)&&By(job.Id) is {Kind:"stand",Owner:0});
    }
}
