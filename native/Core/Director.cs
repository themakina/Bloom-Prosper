using static Bloom.Result;
namespace Bloom;

public interface IWorldDirector { void Step(Game game,Report report); }

// A physical client decides which units will still be usable on the new day.
// The director owns selection, price and the business account in both clients.
public interface IBuyerDelivery
{
    (int Units,int Grade) SelectBatch(string key,int limit);
    bool AtCounter(Offer offer);
}

public sealed class ValleyDirector : IWorldDirector
{
    public static void Note(Region w,string line)
    {
        w.Memory.Add(line);
        if(w.Memory.Count>32)w.Memory.RemoveAt(0);
    }
    static double Draw(Region w)
    {
        w.Seed=unchecked(w.Seed*1664525u+1013904223u);
        w.Draws++;return w.Seed/4294967296d;
    }
    public static int RewardFor(int price,int n,int grade,Buyer buyer,int relations)
    {
        int quality=grade switch {0=>80,2=>135,_=>100};
        long total=(long)price*n*quality*(100+buyer.Premium+Math.Min(relations,10));
        return checked((int)((total+9999)/10000));
    }
    public static decimal RewardFor(decimal price,int n,int grade,Buyer buyer,int relations){
        decimal quality=grade switch {0=>.8m,2=>1.35m,_=>1m};
        return Euro.Round(price*n*quality*(100+buyer.Premium+Math.Min(relations,10))/100);
    }
    public void Step(Game game,Report r)
    {
        var s=game.S;var w=s.World;var book=game.Book;
        w.Trace.Clear();
        if(w.Open is {} old&&old.Until<s.Day){
            Note(w,$"Tag {s.Day}: Anfrage von {book.Buyers[old.Buyer].Name} beendet.");
            w.Open=null;
        }
        // Ein Teil der tatsächlich bezahlten Hofeinkäufe fließt an lokale Händler zurück.
        decimal pool=(r.Log.Expense.GetValueOrDefault("Saatgut")+r.Log.Expense.GetValueOrDefault("Hofbedarf")+
            r.Log.Expense.GetValueOrDefault("Teichfutter")+r.Log.Expense.GetValueOrDefault("Teichbesatz")+r.Log.Expense.GetValueOrDefault("Gebinde"))/book.Buyers.Count;
        pool=game.Deliveries==null?Math.Truncate(pool):Math.Floor(pool*100)/100;
        foreach(var (id,b) in book.Buyers)
            w.Wallet[id]=Math.Min(b.Budget,w.Wallet.GetValueOrDefault(id,b.Budget)+pool);
        if(s.Options.Opportunities&&w.Open==null){
            List<(Offer offer,int weight)> options=[];
            foreach(var (id,b) in book.Buyers){
                if(s.Day-w.Last.GetValueOrDefault(id,-100)<b.Cooldown){w.Trace.Add($"{b.Name} · Pause");continue;}
                bool any=false;
                foreach(string k in b.Wants){
                    var (n,grade)=game.Deliveries?.SelectBatch(k,b.Limit)??(Math.Min(b.Limit,s.Amount(k)),-1);
                    if(n<1)continue;
                    int count=w.Relations.GetValueOrDefault(id);
                    decimal cost=game.Deliveries==null?RewardFor((int)game.Price(k),n,grade,b,count):RewardFor(game.Price(k),n,grade,b,count);
                    if(w.Wallet[id]<cost){w.Trace.Add($"{b.Name} · Budget reicht nicht für {k}");continue;}
                    int weight=b.Weight+Math.Min(3,r.Log.Harvest.GetValueOrDefault(k))+Math.Min(count,3);
                    options.Add((new(){Buyer=id,K=k,N=n,Grade=grade,Cents=game.Deliveries!=null,Reward=cost,Until=s.Day+2},weight));
                    w.Trace.Add($"{b.Name} · {book.Goods[k].Name} × {n} · Gewicht {weight}");
                    any=true;
                }
                if(!any)w.Trace.Add(b.Name+" · keine passende Menge im Budget");
            }
            if(options.Count>0){
                int total=options.Sum(p=>p.weight)+4;
                int ticket=(int)(Draw(w)*total);
                w.Trace.Add($"Los {ticket+1} von {total} · 4 Lose ohne Anfrage");
                foreach(var (o,weight) in options){
                    ticket-=weight;
                    if(ticket>=0)continue;
                    w.Open=o;o.Id=s.Next++;w.Last[o.Buyer]=s.Day;
                    Note(w,$"Tag {s.Day}: {book.Buyers[o.Buyer].Name} fragt nach {book.Goods[o.K].Name}.");
                    break;
                }
            }
        }else w.Trace.Add(w.Open==null?"Neue Anfragen aus":"Eine Anfrage ist noch offen");
        w.News.Clear();
        if(!s.Options.News)return;
        var d=r.Delta.OrderByDescending(x=>Math.Abs(x.Value)).First();
        if(d.Value!=0&&game.Deliveries!=null)w.News.Add($"{book.Goods[d.Key].Name} · {Euro.Show(game.Price(d.Key))} ({Euro.Show(d.Value,true)} zum Vortag)");
        else if(d.Value!=0)w.News.Add($"{book.Goods[d.Key].Name} · Preis {game.Price(d.Key)} Münzen ({d.Value:+0;-0} zum Vortag)");
        else w.News.Add("Die Marktpreise sind unverändert.");
        if(r.Log.Made.Count>0)w.News.Add($"In der Hofküche fertig geworden: {book.Goods[r.Log.Made.Keys.First()].Name}.");
        if(r.Log.Harvest.Count>0)w.News.Add($"Auf dem Hof wurden gestern {r.Log.Harvest.Values.Sum()} Produkte eingesammelt.");
        w.News.Add($"Wetter · {book.Weather[s.Weather]}   /   Morgen · {book.Weather[s.Forecast]}");
    }
}
public sealed partial class Game
{
    public IWorldDirector Director {get;init;}=new ValleyDirector();
    public IBuyerDelivery? Deliveries {get;init;}
    public Result Accept(int id)
    {
        var w=S.World;
        if(w.Open is not {} o||o.Id!=id||o.Until<S.Day||w.Wallet.GetValueOrDefault(o.Buyer)<o.Reward)
            return No("Anfrage nicht mehr verfügbar.");
        if(S.Amount(o.K)<o.N)return No("Nicht mehr genug Vorrat.");
        if(!Euro.Valid(o.Reward) || !Euro.Valid(S.Money + o.Reward) ||
           (Deliveries != null && !CanCreditSale(o.Reward, o.N)))
            return No("Zahlung würde den Buchungsrahmen überschreiten.");
        if(Deliveries!=null){
            if(o.Grade is <0 or >2||S.Stock(o.K,o.Grade)<o.N||!Deliveries.AtCounter(o))
                return No("Ware und Abholer müssen am Markt sein.");
            Take(o.K,o.Grade,o.N);
            S.Stats["sold"]+=o.N;S.Stats["revenue"]+=o.Reward;
            if(S.Options.Market)S.Market[o.K].Supply+=o.N;
            CreditOrder(o.K,o.N,o.Reward);
        }else Fulfil(o.K,o.N,o.Reward);
        w.Wallet[o.Buyer]-=o.Reward;w.Open=null;
        Add(w.Relations,o.Buyer,1);w.Deliveries++;
        ValleyDirector.Note(w,$"Tag {S.Day}: {Book.Buyers[o.Buyer].Name} erhält {o.N} × {Book.Goods[o.K].Name} für {(Deliveries!=null?Euro.Show(o.Reward):o.Reward.ToString())}.");
        return Yes(Deliveries==null?$"+{o.Reward} Münzen für deine Lieferung":Euro.Show(o.Reward,true)+" für deine Lieferung");
    }
}
