using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public interface IWorldDirector { void Step(Game game,Report report); }  // ↳ Definiert die Schnittstelle IWorldDirector

// A physical client decides which units will still be usable on the new day.
// The director owns selection, price and the business account in both clients.
public interface IBuyerDelivery  // ↳ Definiert die Schnittstelle IBuyerDelivery
{  // ↳ Beginn von IBuyerDelivery
    (int Units,int Grade) SelectBatch(string key,int limit);  // ↳ Definiert SelectBatch mit Rückgabetyp (int Units,int Grade)
    bool AtCounter(Offer offer);  // ↳ Definiert AtCounter mit Rückgabetyp bool
}  // ↳ Ende von IBuyerDelivery

public sealed class ValleyDirector : IWorldDirector  // ↳ Definiert die Klasse ValleyDirector mit IWorldDirector
{  // ↳ Beginn von ValleyDirector
    public static void Note(Region w,string line)  // ↳ Definiert die Aktion Note
    {  // ↳ Beginn von Note
        w.Memory.Add(line);  // ↳ Ergänzt line in w.Memory
        if(w.Memory.Count>32)w.Memory.RemoveAt(0);  // ↳ Ruft w.Memory.RemoveAt mit 0 auf, falls w.Memory.Count>32
    }  // ↳ Ende von Note
    static double Draw(Region w)  // ↳ Definiert Draw mit Rückgabetyp double
    {  // ↳ Beginn von Draw
        w.Seed=unchecked(w.Seed*1664525u+1013904223u);  // ↳ Setzt w.Seed auf unchecked(w.Seed*1664525u+1013904223u)
        w.Draws++;return w.Seed/4294967296d;  // ↳ Erhöht w.Draws um eins
    }  // ↳ Ende von Draw
    public static int RewardFor(int price,int n,int grade,Buyer buyer,int relations)  // ↳ Definiert RewardFor mit Rückgabetyp int
    {  // ↳ Beginn von RewardFor
        int quality=grade switch {0=>80,2=>135,_=>100};  // ↳ Initialisiert quality mit den passenden Fall für grade
        long total=(long)price*n*quality*(100+buyer.Premium+Math.Min(relations,10));  // ↳ Initialisiert total mit (long)price*n*quality*(100+buyer.Premium…
        return checked((int)((total+9999)/10000));  // ↳ Liefert checked((int)((total+9999)/10000))
    }  // ↳ Ende von RewardFor
    public static decimal RewardFor(decimal gradedUnit,int n,Buyer buyer,int relations)=>  // ↳ Verwendet für neue Angebote den Marktpreis der geforderten Güte je Stück.
        Euro.Round(gradedUnit*(100+buyer.Premium+Math.Min(relations,10))/100)*n;  // ↳ Rundet nach Abnehmer und Beziehung auf Cent, bevor die Stückzahl eingeht.
    // Frühere Anfragen haben nur den gerundeten Normalpreis im Tagesabschluss. Ihre ursprüngliche Rechnung bleibt zur Prüfung erhalten.
    public static decimal RewardFor(decimal price,int n,int grade,Buyer buyer,int relations){  // ↳ Definiert RewardFor mit Rückgabetyp decimal
        decimal quality=grade switch {0=>.8m,2=>1.35m,_=>1m};  // ↳ Initialisiert quality mit den passenden Fall für grade
        return Euro.Round(price*n*quality*(100+buyer.Premium+Math.Min(relations,10))/100);  // ↳ Liefert den gerundeten Wert aus (price*n*quality*(100+buyer.Premium+Math…
    }  // ↳ Ende von RewardFor
    public void Step(Game game,Report r)  // ↳ Definiert die Aktion Step
    {  // ↳ Beginn von Step
        var s=game.S;var w=s.World;var book=game.Book;  // ↳ Initialisiert s mit game.S
        w.Trace.Clear();  // ↳ Leert w.Trace
        if(w.Open is {} old&&old.Until<s.Day){  // ↳ Führt den Zweig aus, wenn w.Open is {} old&&old.Until<s.Day
            Note(w,$"Tag {s.Day}: Anfrage von {book.Buyers[old.Buyer].Name} beendet.");  // ↳ Ruft Note auf
            w.Open=null;  // ↳ Setzt w.Open auf null
        }  // ↳ Ende von Bedingung w.Open is {} old&&old.Until<s…
        // Ein Teil der tatsächlich bezahlten Hofeinkäufe fließt an lokale Händler zurück.
        decimal pool=(r.Log.Expense.GetValueOrDefault("Saatgut")+r.Log.Expense.GetValueOrDefault("Hofbedarf")+  // ↳ Initialisiert pool mit (r.Log.Expense.GetValueOrDefault("Saatgut"…
            r.Log.Expense.GetValueOrDefault("Teichfutter")+r.Log.Expense.GetValueOrDefault("Teichbesatz")+r.Log.Expense.GetValueOrDefault("Gebinde"))/book.Buyers.Count;  // ↳ Ruft r.Log.Expense.GetValueOrDefault mit "Teichfutter" auf
        pool=game.Deliveries==null?Math.Truncate(pool):Math.Floor(pool*100)/100;  // ↳ Setzt pool auf je nach game.Deliveries==null entweder Math.Truncate… oder Math.Floor…
        foreach(var (id,b) in book.Buyers)  // ↳ Setzt Step fort
            w.Wallet[id]=Math.Min(b.Budget,w.Wallet.GetValueOrDefault(id,b.Budget)+pool);  // ↳ Setzt w.Wallet[id] auf den kleineren Wert aus (b.Budget,w.Wallet.GetValueOrDefault(id,b…
        if(s.Options.Opportunities&&w.Open==null){  // ↳ Führt den Zweig aus, wenn s.Options.Opportunities&&w.Open==null
            List<(Offer offer,int weight,decimal? basis)> options=[];  // ↳ Bewahrt für jeden Kandidaten die Kursbasis der Budgetprüfung.
            foreach(var (id,b) in book.Buyers){  // ↳ Setzt Step fort
                if(s.Day-w.Last.GetValueOrDefault(id,-100)<b.Cooldown){w.Trace.Add($"{b.Name} · Pause");continue;}  // ↳ Führt den Zweig aus, wenn s.Day-w.Last.GetValueOrDefault(id,-100…
                bool any=false;  // ↳ Initialisiert any mit false
                foreach(string k in b.Wants){  // ↳ Verarbeitet jedes k aus b.Wants
                    var (n,grade)=game.Deliveries?.SelectBatch(k,b.Limit)??(Math.Min(b.Limit,s.Amount(k)),-1);  // ↳ Setzt var (n,grade) auf game.Deliveries?… oder ersatzweise (Math.Min(b.Limit,s…
                    if(n<1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n<1
                    int count=w.Relations.GetValueOrDefault(id);  // ↳ Initialisiert count mit w.Relations.GetValueOrDefault(id)
                    decimal? basis=game.Deliveries==null?null:game.MarketBasis(k);  // ↳ Liest die ungerundete Grundlage nur einmal für Angebot und spätere Prüfung.
                    decimal cost=basis is {} raw?RewardFor(Game.GradedPrice(raw,grade),n,b,count):RewardFor((int)game.Price(k),n,grade,b,count);  // ↳ Prüft das Budget mit dem gesamten Angebot aus gerundeten Stückpreisen.
                    if(w.Wallet[id]<cost){w.Trace.Add($"{b.Name} · Budget reicht nicht für {k}");continue;}  // ↳ Führt den Zweig aus, wenn w.Wallet[id]<cost
                    int weight=b.Weight+Math.Min(3,r.Log.Harvest.GetValueOrDefault(k))+Math.Min(count,3);  // ↳ Initialisiert weight mit b.Weight+Math.Min(3,r.Log.Harvest…
                    options.Add((new(){Buyer=id,K=k,N=n,Grade=grade,Cents=basis!=null,Reward=cost,Until=s.Day+2},weight,basis));  // ↳ Hält Anfrage, Losgewicht und Eröffnungskurs zusammen.
                    w.Trace.Add($"{b.Name} · {book.Goods[k].Name} × {n} · Gewicht {weight}");  // ↳ Ergänzt $"{b.Name} · {book.Goods[k]… in w.Trace
                    any=true;  // ↳ Setzt any auf true
                }  // ↳ Ende von Schleife über b.Wants
                if(!any)w.Trace.Add(b.Name+" · keine passende Menge im Budget");  // ↳ Ergänzt b.Name+" · keine passende Menge… in w.Trace, falls !any
            }  // ↳ Ende von Bedingung s.Options.Opportunities&&w.Open=…
            if(options.Count>0){  // ↳ Führt den Zweig aus, wenn options.Count>0
                int total=options.Sum(p=>p.weight)+4;  // ↳ Initialisiert total mit options.Sum(p=>p.weight)+4
                int ticket=(int)(Draw(w)*total);  // ↳ Initialisiert ticket mit (int)(Draw(w)*total)
                w.Trace.Add($"Los {ticket+1} von {total} · 4 Lose ohne Anfrage");  // ↳ Ergänzt $"Los {ticket+1} von {total} · 4… in w.Trace
                foreach(var (o,weight,basis) in options){  // ↳ Prüft jedes Los mit seiner Preisgrundlage.
                    ticket-=weight;  // ↳ Zieht weight von ticket ab
                    if(ticket>=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls ticket>=0
                    r.RequestBasis=basis;  // ↳ Übernimmt genau den ungerundeten Kurs des gewählten Angebots in den Tagesabschluss.
                    w.Open=o;o.Id=s.Next++;w.Last[o.Buyer]=s.Day;  // ↳ Setzt w.Open auf o
                    Note(w,$"Tag {s.Day}: {book.Buyers[o.Buyer].Name} fragt nach {book.Goods[o.K].Name}.");  // ↳ Ruft Note auf
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung options.Count>0
            }  // ↳ Ende von Bedingung options.Count>0
        }else w.Trace.Add(w.Open==null?"Neue Anfragen aus":"Eine Anfrage ist noch offen");  // ↳ Ende von Bedingung s.Options.Opportunities&&w.Open=…
        w.News.Clear();  // ↳ Leert w.News
        if(!s.Options.News)return;  // ↳ Beendet den Aufruf, falls !s.Options.News
        var d=r.Delta.OrderByDescending(x=>Math.Abs(x.Value)).First();  // ↳ Initialisiert d mit r.Delta.OrderByDescending(x=>Math.Abs(x…
        if(d.Value!=0&&game.Deliveries!=null)w.News.Add($"{book.Goods[d.Key].Name} · {Euro.Show(game.Price(d.Key))} ({Euro.Show(d.Value,true)} zum Vortag)");  // ↳ Ergänzt $"{book.Goods[d.Key].Name} ·… in w.News, falls d.Value!=0&&game.Deliveries!=null
        else if(d.Value!=0)w.News.Add($"{book.Goods[d.Key].Name} · Preis {game.Price(d.Key)} Münzen ({d.Value:+0;-0} zum Vortag)");  // ↳ Sonst gilt die Bedingung d.Value!=0
        else w.News.Add("Die Marktpreise sind unverändert.");  // ↳ Führt den Alternativzweig aus
        if(r.Log.Made.Count>0)w.News.Add($"In der Hofküche fertig geworden: {book.Goods[r.Log.Made.Keys.First()].Name}.");  // ↳ Ergänzt $"In der Hofküche fertig… in w.News, falls r.Log.Made.Count>0
        int picked=r.Log.Harvest.Values.Sum();  // ↳ Zahl der gestern eingesammelten Produkte
        if(r.Log.Harvest.Count>0)w.News.Add(picked==1?"Auf dem Hof wurde gestern 1 Produkt eingesammelt.":$"Auf dem Hof wurden gestern {picked} Produkte eingesammelt.");  // ↳ Erntezeile in Einzahl oder Mehrzahl, falls gestern geerntet wurde
        w.News.Add($"Wetter · {book.Weather[s.Weather]}   /   Morgen · {book.Weather[s.Forecast]}");  // ↳ Ergänzt $"Wetter · {book.Weather[s… in w.News
    }  // ↳ Ende von Step
}  // ↳ Ende von ValleyDirector
public sealed partial class Game  // ↳ Definiert die Klasse Game
{  // ↳ Beginn von Game
    public IWorldDirector Director {get;init;}=new ValleyDirector();  // ↳ Definiert die Eigenschaft Director vom Typ IWorldDirector
    public IBuyerDelivery? Deliveries {get;init;}  // ↳ Definiert die Eigenschaft Deliveries vom Typ IBuyerDelivery?
    public Result Accept(int id)  // ↳ Definiert Accept mit Rückgabetyp Result
    {  // ↳ Beginn von Accept
        var w=S.World;  // ↳ Initialisiert w mit S.World
        if(w.Open is not {} o||o.Id!=id||o.Until<S.Day||w.Wallet.GetValueOrDefault(o.Buyer)<o.Reward)  // ↳ Meldet die Ablehnung „Anfrage nicht mehr verfügbar.“, falls w.Open is not {} o||o.Id!=id||o.Until<S…
            return No("Anfrage nicht mehr verfügbar.");  // ↳ Meldet die Ablehnung „Anfrage nicht mehr verfügbar.“
        if(S.Amount(o.K)<o.N)return No("Nicht mehr genug Vorrat.");  // ↳ Meldet die Ablehnung „Nicht mehr genug Vorrat.“, falls S.Amount(o.K)<o.N
        if(!Euro.Valid(o.Reward) || !Euro.Valid(S.Money + o.Reward) ||  // ↳ Meldet die Ablehnung „Zahlung würde den Buchungsrahmen überschreiten.“, falls !Euro.Valid(o.Reward) || !Euro.Valid(S…
           (Deliveries != null && !CanCreditSale(o.Reward, o.N)))  // ↳ Ergänzt die Bedingung !Euro.Valid(o.Reward) || !Euro.Valid(S…
            return No("Zahlung würde den Buchungsrahmen überschreiten.");  // ↳ Meldet die Ablehnung „Zahlung würde den Buchungsrahmen überschreiten.“
        if(Deliveries!=null){  // ↳ Führt den Zweig aus, wenn Deliveries!=null
            if(o.Grade is <0 or >2||S.Stock(o.K,o.Grade)<o.N||!Deliveries.AtCounter(o))  // ↳ Meldet die Ablehnung „Ware und Abholer müssen am Markt sein.“, falls o.Grade is <0 or >2||S.Stock(o.K,o.Grade…
                return No("Ware und Abholer müssen am Markt sein.");  // ↳ Meldet die Ablehnung „Ware und Abholer müssen am Markt sein.“
            Take(o.K,o.Grade,o.N);  // ↳ Ruft Take auf
            S.Stats["sold"]+=o.N;S.Stats["revenue"]+=o.Reward;  // ↳ Ergänzt S.Stats["sold"] um o.N
            if(S.Options.Market)S.Market[o.K].Supply+=o.N;  // ↳ Ergänzt S.Market[o.K].Supply um o.N, falls S.Options.Market
            CreditOrder(o.K,o.N,o.Reward);  // ↳ Ruft CreditOrder auf
        }else Fulfil(o.K,o.N,o.Reward);  // ↳ Ende von Bedingung Deliveries!=null
        w.Wallet[o.Buyer]-=o.Reward;w.Open=null;  // ↳ Zieht o.Reward von w.Wallet[o.Buyer] ab
        Add(w.Relations,o.Buyer,1);w.Deliveries++;  // ↳ Ruft Add auf
        ValleyDirector.Note(w,$"Tag {S.Day}: {Book.Buyers[o.Buyer].Name} erhält {o.N} × {Book.Goods[o.K].Name} für {(Deliveries!=null?Euro.Show(o.Reward):o.Reward.ToString())}.");  // ↳ Ruft ValleyDirector.Note auf
        return Yes(Deliveries==null?$"+{o.Reward} Münzen für deine Lieferung":Euro.Show(o.Reward,true)+" für deine Lieferung");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Accept
}  // ↳ Ende von Game
