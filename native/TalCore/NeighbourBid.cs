using Bloom;
using static Bloom.Result;

namespace Tal;

// A counter-offer is a price per unit, not a sale. Every option has passed the same
// walk, demand, quantity and wallet checks as a manual personal bid.
public sealed class NeighbourBid : IBloomAdapter
{
    public const string Key="market.counter";
    public ActionSpec Spec {get;}=new(Key,"market",Pulse.Offer,Authority.Dispatch,
        "Eigener Stand, freie Ware und erreichbarer Haushalt","Weg und Arbeitszeit vor Zahlung",
        "Individuelles Gebot mit Übergabe","Storno und Ablauf vor Ankunft","PersonalOffer und Ship",
        ["households","quality","logistics","relations","memory","validation"],Priority:8);
    static decimal Floor(decimal x)=>decimal.Floor(x*100)/100;
    static string Cause(StandBid b)=>b.Reason switch{
        "Kein Zugang"=>"Der Weg zum Stand ist blockiert.",
        "Vorrat reicht"=>"Mein Vorrat reicht. Ich brauche höchstens "+b.Units+" Stück.",
        _=>"Für diese Menge habe ich heute kein Budget."};
    public Snapshot Read(Valley v,Intention i){
        if(!v.Policy("households").CanRead)return Snapshot.Refuse("Haushaltsgespräche sind ausgeschaltet.","Unter Bloom Intelligence → Haushalte einschalten.");
        if(i.Actor is <2 or >5||i.Item==null||!Valley.Produce(i.Item)||i.Grade is <0 or >2||i.Count is <1 or >24||
            !Euro.Valid(i.Ask)||i.Round is <0 or >2||!Euro.Valid(i.Previous)||i.Round==0&&i.Previous!=0||
            v.By(i.Site) is not {Owner:0,Kind:"stand"})return Snapshot.Refuse("Anfrage ungültig.","Ware, Stand und Wunschpreis prüfen.");
        if(v.S.Intelligence is {Pending:not null} or {Serial:>=1_000_000_000})
            return Snapshot.Refuse("Eine Zusage ist noch unterwegs oder das Journal ist voll.","Erst die Übergabe abwarten.");
        int free=v.AvailableStock(i.Item,i.Grade);
        if(free<i.Count)return Snapshot.Refuse($"Nur {free} Stück verfügbar.","Prüfsperre, Reservierung und Menge kontrollieren.");
        if(v.TransportLimit(i.Helper)<i.Count)return Snapshot.Refuse("Ladung zu groß.","Kleinere Menge wählen.");
        var sheet=v.CompareStand(i.Site,i.Item,i.Grade,i.Count,i.Helper,0);
        var bid=sheet.Bids.FirstOrDefault(b=>b.Person==i.Actor);
        if(bid==null)return Snapshot.Refuse("Die Ware ist gebunden.","Lager und Reservierungen prüfen.");
        if(!bid.Accepts||bid.Limit<=0)return Snapshot.Refuse(Cause(bid),"Weniger Stück oder einen anderen Haushalt wählen.");
        if(!sheet.Deals.TryGetValue(i.Actor,out var deal))
            return Snapshot.Refuse("Übergabe zurzeit nicht möglich.","Schicht, laufenden Auftrag und Weg prüfen.");
        var trust=v.Policy("relations").CanRead?v.Experience(i.Actor)?.Confidence??0:0;
        int caution=i.Actor switch{2=>8,3=>14,4=>6,_=>11};
        int step=v.Policy("market").Strength;
        var max=bid.Limit;
        var limit=i.Ask>0?Math.Min(i.Ask,max):max;
        decimal Price(int delta){
            int discount=Math.Clamp(caution+delta-trust*step/2-i.Round*(2+step)-(bid.Likes>0?2:0),0,28);
            decimal offer=Math.Max(.01m,Floor(max*(100-discount)/100));
            return Math.Min(limit,Math.Max(i.Previous,offer));
        }
        List<OptionNote> choices=[];
        void Offer(string key,decimal unit){
            if(choices.Any(x=>x.Unit==unit))return;
            choices.Add(new(key,unit==i.Ask?"Einverstanden":"Gegenangebot",unit,unit*i.Count,deal.Minutes,deal.Metres));
        }
        if(i.Ask>0&&i.Ask<=Price(0))Offer("match",i.Ask);
        else{
            Offer("middle",Price(0));
            Offer("careful",Price(4));
            Offer("limit",Price(-3-step));
        }
        string verdict=bid.Likes>0?"Die Ware passt zu meiner Küche.":bid.Supplies>0?"Ich habe davon noch etwas im Haus.":
            bid.Fresh<65?"Ich muss die Ware bald verbrauchen.":"Für meinen Vorrat kommt das infrage.";
        string facts=$"{Valley.Occupation(i.Actor)} · {bid.Units} Bedarf · {bid.Supplies} vorrätig · {bid.Fresh} % Frische · {bid.Metres:0.0} m Fußweg";
        string lots=string.Join(",",v.Allocate(i.Item,i.Grade,i.Count));
        string hash=FormattableString.Invariant($"{v.S.People[i.Actor].Wallet}/{free}/{lots}/{max}/{bid.Units}/{bid.Supplies}/{bid.Fresh}/{bid.Metres:R}/{trust}/{deal.Minutes:R}/{i.Ask}/{i.Round}/{i.Previous}");
        return new(facts,"",hash,choices,choices[0].Id,verdict,i.Round==2?"Letzte Runde. Annehmen oder ohne Verkauf schließen.":"Anderen Stückpreis nennen oder zusagen.");
    }
    public Result Check(Valley v,Intention i,OptionNote choice){
        var q=v.PersonalOffer(i.Site,i.Item,i.Grade,i.Count,i.Helper,choice.Unit,i.Actor);
        return q!=null&&q.Price==choice.Total&&q.Buyer==i.Actor&&q.Units==i.Count&&q.Metres==choice.Metres&&q.Minutes==choice.Minutes
            ?Yes("Ware, Etat und Übergabe geprüft."):No("Gebot nicht mehr lieferbar.");
    }
    public Result Execute(Valley v,Intention i,OptionNote choice){
        if(!v.Policy("logistics").CanOrder)return No("Logistik erlaubt keine Aufträge. Einzelgebote im Handel bleiben verfügbar.");
        var q=v.PersonalOffer(i.Site,i.Item,i.Grade,i.Count,i.Helper,choice.Unit,i.Actor);
        if(q==null||q.Price!=choice.Total)return No("Das Gebot ist abgelaufen.");
        var result=v.Ship(q);
        if(result.Ok)v.RememberDeal(i,choice,false);
        return result;
    }
}
public sealed partial class BloomHub
{
    public BloomTicket? Counter(BloomTicket previous,decimal unit){
        if(previous.Spec.Id!=NeighbourBid.Key||previous.Ask.Round>=2||unit<=0||!Euro.Valid(unit)||
           !Validate(previous,previous.Selected,false).Ok)return null;
        var ask=previous.Ask with{Round=previous.Ask.Round+1,Previous=previous.Pick!.Unit,Ask=unit};
        var next=Prepare(ask);
        if(next==null||!next.Available)return null;
        previous.Consumed=true;valid.Remove(previous.Code);
        return next;
    }
    public Result Decline(BloomTicket ticket){
        if(ticket.Spec.Id!=NeighbourBid.Key||!world.Policy("market").CanOrder)return Result.No("Nur Auskunft.");
        var check=Validate(ticket,ticket.Selected,false);
        if(!check.Ok)return check;
        ticket.Consumed=true;valid.Remove(ticket.Code);
        world.RememberDeal(ticket.Ask,ticket.Pick!,true);
        return Result.Yes("Angebot abgelehnt. Keine Ware reserviert.");
    }
    public Result Approve(BloomTicket ticket,decimal floor){
        if(ticket.Spec.Id!=NeighbourBid.Key||world.Policy("market").Mode!=Assistance.Autonomous||!Euro.Valid(floor)||floor<=0)
            return Result.No("Einmalige Preisfreigabe fehlt.");
        if(ticket.Pick==null||ticket.Pick.Unit<floor)return Result.No("Unter der Preisgrenze. Es wurde nichts versendet.");
        return Commit(ticket,ticket.Selected);
    }
}
