using System.Text.Json.Serialization;
using Bloom;
namespace Tal;

// Bloom Economy, Haushaltsbuch (BP-066.03). Jeder der vier Haushalte führt je Tag, was morgens
// in seiner Geldbörse lag, welchen Lohn er vom Vorabend bekam und was er beim Hof und im
// Fachmarkt ausgab. Die Geldbörse ändert sich nur über Earn und Spend, deshalb geht das Buch
// mit ihr auf den Cent auf. Es bucht nichts für den Hof und ersetzt keine Buchung des Hofes.
public sealed record BudgetDay(int Day,int Household,decimal Opening,decimal Local=0,decimal External=0,decimal Farm=0,decimal Shop=0)
{
    [JsonIgnore] public decimal Income=>Local+External;
    [JsonIgnore] public decimal Spent=>Farm+Shop;
    [JsonIgnore] public decimal Closing=>Opening+Income-Spent;
}
// Was ein Haushalt heute über die Dorfrunde von einer Ware abnähme, und warum nicht mehr.
// Top ist sein Preis für ein erstes Stück. Jedes weitere Stück der Runde kostet etwas weniger,
// und die Reihenfolge der Tour verschiebt, wer wie viel davon trägt. Value ist deshalb eine Schätzung.
public sealed record DoorShare(int Household,int Units,decimal Value,decimal Top,int Premium,string Reason);
// Eine Zeile der Preisaufschlüsselung: Einfluss mit Prozentsatz und sein Betrag in Euro.
public sealed record PricePart(string Label,decimal Amount);
public sealed record DoorDemand(string K,int Units,decimal Value,int Buyers,int Fans,IReadOnlyList<DoorShare> Shares)
{
    public decimal Top=>Shares.Where(s=>s.Units>0).Select(s=>s.Top).DefaultIfEmpty().Max();
}

public sealed class HouseholdBook
{
    public const int Days=14,Week=7;
    public const decimal Purse=200m;
    public List<BudgetDay> Entries=[];

    public static bool Valid(State s){
        if(s.Budgets is not {} book)return true;
        var f=s.Farm;
        if(book.Entries==null||book.Entries.Count>4*Days||book.Entries.Any(e=>e==null))return false;
        foreach(var group in book.Entries.GroupBy(e=>e.Household)){
            int id=group.Key;
            if(id is <2 or >5||id>=s.People.Count)return false;
            BudgetDay? last=null;
            foreach(var e in group){
                if(e.Day<1||e.Day>f.Day||e.Day<=f.Day-Days||last!=null&&e.Day<=last.Day||
                   !Euro.Valid(e.Opening)||!Euro.Valid(e.Local)||!Euro.Valid(e.External)||!Euro.Valid(e.Farm)||!Euro.Valid(e.Shop)||
                   e.Opening>Purse||e.Local>12m||e.External>39.50m||e.Closing<0||e.Closing>Purse)return false;
                // Der Abend eines Tages ist der Morgen des nächsten Eintrags, ohne Lücke im Geld.
                if(last!=null&&e.Opening!=last.Closing)return false;
                last=e;
            }
            var a=s.People[id];
            if(last!.Closing!=a.Wallet)return false;
            // Der Lohn eines Morgens ist genau der Lohnzettel des Vorabends.
            if(last.Day==f.Day&&group.Count()>1&&(a.LastPay is not {} pay||pay.Day!=f.Day-1||
               last.Local!=pay.Local||last.External!=pay.External))return false;
        }
        // Ein Haushalt zahlt dem Hof nur Geld, das der Hof am selben Tag als Einnahme gebucht hat.
        foreach(var day in book.Entries.GroupBy(e=>e.Day)){
            var log=day.Key==f.Day?f.Log:f.Reports.LastOrDefault(r=>r.Day==day.Key)?.Log;
            if(log!=null&&day.Sum(e=>e.Farm)>log.Income.Values.Sum())return false;
        }
        return true;
    }
}

public sealed partial class Valley
{
    HouseholdBook Budgets=>S.Budgets??=new();
    int BudgetLine(Agent a){
        var list=Budgets.Entries;
        int i=list.FindLastIndex(e=>e.Household==a.Id);
        if(i>=0&&list[i].Day==F.Day)return i;
        list.Add(new(F.Day,a.Id,a.Wallet));
        return list.Count-1;
    }
    // Jede Ausgabe eines Haushalts läuft hier durch: Kauf am Hof, Dorfrunde, Bauteile, Fachmarkt.
    void Spend(Agent a,decimal due,bool shop=false){
        if(a.Id is >=2 and <=5){
            int i=BudgetLine(a);
            var e=Budgets.Entries[i];
            Budgets.Entries[i]=shop?e with{Shop=e.Shop+due}:e with{Farm=e.Farm+due};
        }
        a.Wallet-=due;
    }
    // Der Lohn des Vorabends steht am Morgen des neuen Tages zur Verfügung.
    void Earn(Agent a,PaySlip pay){
        int i=BudgetLine(a);
        var e=Budgets.Entries[i];
        Budgets.Entries[i]=e with{Local=e.Local+pay.Local,External=e.External+pay.External};
        a.Wallet+=pay.Paid;
        Budgets.Entries.RemoveAll(x=>x.Day<=F.Day-HouseholdBook.Days);
    }

    public IReadOnlyList<BudgetDay> BudgetOf(int id)=>S.Budgets?.Entries.Where(e=>e.Household==id).ToArray()??[];
    // Summen der letzten sieben Tage einschließlich heute.
    public BudgetDay BudgetWeek(int id){
        var days=BudgetOf(id).Where(e=>e.Day>F.Day-HouseholdBook.Week).ToArray();
        return new(days.Length,id,days.FirstOrDefault()?.Opening??0,days.Sum(e=>e.Local),days.Sum(e=>e.External),
            days.Sum(e=>e.Farm),days.Sum(e=>e.Shop));
    }
    // Lohn von auswärts gibt es an fünf von sieben Abenden, wie in Income.
    public static bool PayDay(int id,int day)=>(day+id)%7<5;
    public string ExplainBudget(int id){
        if(id is <2 or >5)return "";
        var a=S.People[id];
        var week=BudgetWeek(id);
        string days=week.Day==1?"Heute":$"In {week.Day} Tagen";
        string earned=week.Day==0?"Noch keine Einträge im Haushaltsbuch.":
            $"{days} {(week.Income>0?$"{Euro.Show(week.Income)} Lohn":"kein Lohn")}, {Euro.Show(week.Farm)} bei dir und {Euro.Show(week.Shop)} im Fachmarkt ausgegeben.";
        string tonight=PayDay(id,F.Day)?$"Heute Abend kommt Lohn von auswärts hinzu, höchstens bis {Euro.Show(HouseholdBook.Purse)} Etat.":
            "Heute Abend gibt es keinen Lohn von auswärts, nur den Anteil an deinem Hofausbau.";
        return $"{earned} {tonight}";
    }

    // Woraus sich der Aufschlag an der Haustür zusammensetzt: Lieblingsware 18 %, andere Ware 4 %, dazu
    // Vertrauen aus der Knappheit und die Stufe im Kundenbuch. Genannt werden die Lieblingswaren unter
    // den Waren, nach denen das Dorf heute fragt. Schausiegel gelten je Ware für alle Haushalte.
    public string ExplainDoor(int id){
        if(id is <2 or >5)return "";
        var a=S.People[id];
        var today=DemandGoods().ToList();
        var liked=today.Where(k=>Favorite(id,k)).Select(k=>Content.Goods[k].Name).Order(StringComparer.Ordinal).ToList();
        string Words(IReadOnlyList<string> x)=>x.Count<=1?string.Concat(x):string.Join(", ",x.Take(x.Count-1))+" und "+x[^1];
        string likes=liked.Count==0?"Unter den Waren von heute hat "+a.Name+" keine Lieblingsware und zahlt an der Haustür 4 % mehr.":
            $"An der Haustür zahlt {a.Name} auf {Words(liked.Count>3?[..liked.Take(3),"weitere"]:liked)} 18 % mehr, auf andere Waren 4 %.";
        List<string> extra=[];
        int trust=TrustBonus(id),loyal=Loyalty(id);
        if(trust!=0)extra.Add($"Vertrauen {trust:+0;-0} %");
        if(loyal>0)extra.Add($"{Patron.Names[Math.Min(Patron.Names.Length-1,loyal/Patron.Step)]} +{loyal} %");
        // Schausiegel und Schwerpunkt gelten je Ware für alle Haushalte gleich, daher ein kurzer Satz mit dem höchsten Zuschlag.
        bool seal=today.Any(k=>Seal(k)>0),focus=today.Any(k=>Focus(k)>0);
        int most=today.Count==0?0:today.Max(k=>Seal(k)+Focus(k));
        string marks=(seal,focus) switch{
            (true,true)=>$" Schausiegel und Schwerpunkt geben je Ware bis zu {most} % dazu.",
            (true,false)=>$" Schausiegel geben je Ware bis zu {most} % dazu.",
            (false,true)=>$" Dein Schwerpunkt gibt auf seine Waren {FocusBook.Bonus} % dazu.",
            _=>""};
        return (extra.Count==0?likes:$"{likes} Dazu kommen {Words(extra)}.")+marks;
    }
    IEnumerable<string> DemandGoods()=>Content.Goods.Where(g=>Produce(g.Key)&&(Content.Crop(g.Key)&&g.Value.Season.Contains(F.Season)||
        S.Lots.Any(l=>l.K==g.Key&&l.N>0))).Select(g=>g.Key);

    // Wie die Dorfrunde: Haushalte mit dem höchsten Aufschlag zuerst, je Haushalt bis zu seinem
    // Bedarf und nur so viel, wie sein Etat zum fallenden Grenzpreis trägt. Ware ist hier
    // unbegrenzt gedacht, die Tour selbst teilt höchstens Ladung und Vorrat zu und rechnet die
    // Preise in der Reihenfolge ihrer Wege neu. Lagert die Ware auf dem Hof, rechnet die Vorhersage
    // mit der Charge, die die Dorfrunde zuerst nähme (kürzeste Haltbarkeit, dann höchster Preis),
    // also mit ihrer Güte und dem Geschmack einer eigenen Linie (BP-038.09). Sonst steht eine
    // frische Charge der Güte q ohne Linie für die Ware der Jahreszeit.
    public IReadOnlyList<DoorShare> DoorShares(string k,int q=1){
        if(!Produce(k)||q is <0 or >2)return [];
        var lot=DoorLot(k,q);
        var shares=new List<DoorShare>();
        int offset=0;
        foreach(var a in Buyers.OrderByDescending(x=>DoorPremium(x.Id,k)).ThenByDescending(x=>Demand(x.Id)).ThenBy(x=>x.Id)){
            int want=Demand(a.Id),amount=want;
            while(amount>0&&PriceAtDoor(lot,a.Id,offset,amount)>a.Wallet)amount--;
            string reason=want==0?(Pantry(a.Id)>=CupboardSize?"Vorrat voll":"Bedarf für heute gedeckt"):
                amount==0?"Etat zu klein":amount<want?$"Etat reicht für {amount} von {want}":"";
            shares.Add(new(a.Id,amount,amount>0?PriceAtDoor(lot,a.Id,offset,amount):0,PriceAtDoor(lot,a.Id,0,1),DoorPremium(a.Id,k),reason));
            offset+=amount;
        }
        return shares;
    }
    Lot DoorLot(string k,int q)=>S.Lots.Where(l=>l.K==k&&Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)).OrderBy(l=>l.Until)
        .ThenByDescending(l=>Game.Price(l.K,l.Q)).ThenBy(l=>l.Id).FirstOrDefault()??new Lot(0,k,q,1,F.Day,F.Day);

    // Preisaufschlüsselung an der Haustür (BP-066.05): woraus sich der Preis des ersten Stücks einer Ware
    // für einen Haushalt zusammensetzt, mit derselben Charge wie DoorShares. Erst die Faktoren des
    // Marktpreises (Game.PriceSteps), dann die Prozentpunkte des Haushalts und der Geschmack der Sorte
    // auf diesen Preis. Jede Zeile ist der Unterschied zweier auf den Cent gerundeter Zwischenpreise,
    // daher ergeben die Zeilen genau den Preis der Dorfrunde, und kein Einfluss zählt zweimal.
    public IReadOnlyList<PricePart> DoorPriceParts(int id,string k){
        if(id is <2 or >5||!Produce(k))return [];
        var lot=DoorLot(k,1);
        var steps=Game.PriceSteps(k,lot.Q).ToList();
        decimal market=steps[^1].Price;
        List<(string Label,int Points)> marks=[(Favorite(id,k)?"Lieblingsware":"Lieferung an die Haustür",Favorite(id,k)?18:4),
            ("Vertrauen",TrustBonus(id)),("Kundenbuch",Loyalty(id)),("Schausiegel",Seal(k)),("Schwerpunkt",Focus(k))];
        int raw=marks.Sum(x=>x.Points),premium=DoorPremium(id,k);
        if(raw!=premium)marks.Add(("Nie unter dem Marktpreis",premium-raw));
        marks.Add(("Geschmack der Sorte",TastePercent(lot)));
        int points=0;
        foreach(var (label,n) in marks){
            if(n==0)continue;
            points+=n;
            steps.Add(($"{label} {(n>0?"+":"−")}{Math.Abs(n)} %",market*(100+points)/100m));
        }
        steps[^1]=(steps[^1].Label,PriceAtDoor(lot,id,0,1));
        var parts=new List<PricePart>();
        decimal before=0;
        for(int i=0;i<steps.Count;i++){
            decimal now=i==steps.Count-1?steps[i].Price:Euro.Round(steps[i].Price);
            if(now!=before||i==0)parts.Add(new(steps[i].Label,now-before));
            before=now;
        }
        return parts;
    }

    // Nachfrage im Dorf je Ware: Erzeugnisse der Jahreszeit und alles, was auf dem Hof lagert.
    public IReadOnlyList<DoorDemand> VillageDemand(){
        return DemandGoods().Select(k=>{
            var shares=DoorShares(k);
            return new DoorDemand(k,shares.Sum(s=>s.Units),shares.Sum(s=>s.Value),shares.Count(s=>s.Units>0),
                Buyers.Count(a=>Favorite(a.Id,k)),shares);
        }).OrderByDescending(d=>d.Value).ThenBy(d=>d.K,StringComparer.Ordinal).ToArray();
    }
}
