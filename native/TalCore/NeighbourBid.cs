using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A counter-offer is a price per unit, not a sale. Every option has passed the same
// walk, demand, quantity and wallet checks as a manual personal bid.
public sealed class NeighbourBid : IBloomAdapter  // ↳ Definiert die Klasse NeighbourBid mit IBloomAdapter
{  // ↳ Beginn von NeighbourBid
    public const string Key="market.counter";  // ↳ Initialisiert Key mit "market.counter"
    public ActionSpec Spec {get;}=new(Key,"market",Pulse.Offer,Authority.Dispatch,  // ↳ Definiert die Eigenschaft Spec vom Typ ActionSpec
        "Eigener Stand, freie Ware und erreichbarer Haushalt","Weg und Arbeitszeit vor Zahlung",  // ↳ Übergibt "Eigener Stand, freie Ware und…
        "Individuelles Gebot mit Übergabe","Storno und Ablauf vor Ankunft","PersonalOffer und Ship",  // ↳ Übergibt "Individuelles Gebot mit Übergabe"
        ["households","quality","logistics","relations","memory","validation"],Priority:8);  // ↳ Übergibt ["households","quality","logistics"…
    static decimal Floor(decimal x)=>decimal.Floor(x*100)/100;  // ↳ Floor liefert decimal.Floor(x*100)/100
    static string Cause(StandBid b)=>b.Reason switch{  // ↳ Cause liefert den passenden Fall für b.Reason
        "Kein Zugang"=>"Der Weg zum Stand ist blockiert.",  // ↳ Für "Kein Zugang" gilt "Der Weg zum Stand ist blockiert."
        "Vorrat reicht"=>"Mein Vorrat reicht. Ich brauche höchstens "+b.Units+" Stück.",  // ↳ Für "Vorrat reicht" gilt "Mein Vorrat reicht. Ich brauche höchstens…
        _=>"Für diese Menge habe ich heute kein Budget."};  // ↳ Für _ gilt "Für diese Menge habe ich heute kein…
    public Snapshot Read(Valley v,Intention i){  // ↳ Definiert Read mit Rückgabetyp Snapshot
        if(!v.Policy("households").CanRead)return Snapshot.Refuse("Haushaltsgespräche sind ausgeschaltet.","Unter Bloom Intelligence → Haushalte einschalten.");  // ↳ Liefert Snapshot.Refuse("Haushaltsgespräche sind…, falls !v.Policy("households").CanRead
        if(i.Actor is <2 or >5||i.Item==null||!Valley.Produce(i.Item)||i.Grade is <0 or >2||i.Count is <1 or >24||  // ↳ Liefert Snapshot.Refuse("Anfrage ungültig.","Ware,…, falls i.Actor is <2 or >5||i.Item=…
            !Euro.Valid(i.Ask)||i.Round is <0 or >2||!Euro.Valid(i.Previous)||i.Round==0&&i.Previous!=0||  // ↳ Ergänzt die Bedingung i.Actor is <2 or >5||i.Item==null||!Valley…
            v.By(i.Site) is not {Owner:0,Kind:"stand"})return Snapshot.Refuse("Anfrage ungültig.","Ware, Stand und Wunschpreis prüfen.");  // ↳ Ruft v.By mit i.Site auf
        if(v.S.Intelligence is {Pending:not null} or {Serial:>=1_000_000_000})  // ↳ Liefert Snapshot.Refuse("Eine Zusage ist noch…, falls v.S.Intelligence is {Pending:not null}…
            return Snapshot.Refuse("Eine Zusage ist noch unterwegs oder das Journal ist voll.","Erst die Übergabe abwarten.");  // ↳ Liefert Snapshot.Refuse("Eine Zusage ist noch…
        int free=v.AvailableStock(i.Item,i.Grade);  // ↳ Initialisiert free mit v.AvailableStock(i.Item,i.Grade)
        if(free<i.Count)return Snapshot.Refuse($"Nur {free} Stück verfügbar.","Prüfsperre, Reservierung und Menge kontrollieren.");  // ↳ Liefert Snapshot.Refuse($"Nur {free} Stück…, falls free<i.Count
        if(v.TransportLimit(i.Helper)<i.Count)return Snapshot.Refuse("Ladung zu groß.","Kleinere Menge wählen.");  // ↳ Liefert Snapshot.Refuse("Ladung zu groß."…, falls v.TransportLimit(i.Helper)<i.Count
        var sheet=v.CompareStand(i.Site,i.Item,i.Grade,i.Count,i.Helper,0);  // ↳ Initialisiert sheet mit v.CompareStand(i.Site,i.Item,i.Grade,i…
        var bid=sheet.Bids.FirstOrDefault(b=>b.Person==i.Actor);  // ↳ Initialisiert bid mit den ersten Treffer oder den Standardwert aus sheet.Bids
        if(bid==null)return Snapshot.Refuse("Die Ware ist gebunden.","Lager und Reservierungen prüfen.");  // ↳ Liefert Snapshot.Refuse("Die Ware ist gebunden."…, falls bid==null
        if(!bid.Accepts||bid.Limit<=0)return Snapshot.Refuse(Cause(bid),"Weniger Stück oder einen anderen Haushalt wählen.");  // ↳ Liefert Snapshot.Refuse(Cause(bid),"Weniger Stück…, falls !bid.Accepts||bid.Limit<=0
        if(!sheet.Deals.TryGetValue(i.Actor,out var deal))  // ↳ Liefert Snapshot.Refuse("Übergabe zurzeit nicht…, falls !sheet.Deals.TryGetValue(i.Actor,out var…
            return Snapshot.Refuse("Übergabe zurzeit nicht möglich.","Schicht, laufenden Auftrag und Weg prüfen.");  // ↳ Liefert Snapshot.Refuse("Übergabe zurzeit nicht…
        var trust=v.Policy("relations").CanRead?v.Experience(i.Actor)?.Confidence??0:0;  // ↳ Initialisiert trust mit je nach v.Policy("relations")… entweder v.Experience(i… oder 0
        int caution=i.Actor switch{2=>8,3=>14,4=>6,_=>11};  // ↳ Initialisiert caution mit den passenden Fall für i.Actor
        int step=v.Policy("market").Strength;  // ↳ Initialisiert step mit v.Policy("market").Strength
        var max=bid.Limit;  // ↳ Initialisiert max mit bid.Limit
        var limit=i.Ask>0?Math.Min(i.Ask,max):max;  // ↳ Initialisiert limit mit je nach i.Ask>0 entweder Math.Min(i.Ask… oder max
        decimal Price(int delta){  // ↳ Definiert die lokale Funktion Price
            int discount=Math.Clamp(caution+delta-trust*step/2-i.Round*(2+step)-(bid.Likes>0?2:0),0,28);  // ↳ Initialisiert discount mit den begrenzten Wert aus (caution+delta-trust*step/2-i.Round*(2…
            decimal offer=Math.Max(.01m,Floor(max*(100-discount)/100));  // ↳ Initialisiert offer mit den größeren Wert aus (.01m,Floor(max*(100-discount)/100))
            return Math.Min(limit,Math.Max(i.Previous,offer));  // ↳ Liefert den kleineren Wert aus (limit,Math.Max(i.Previous,offer))
        }  // ↳ Ende von Price
        List<OptionNote> choices=[];  // ↳ Initialisiert choices mit []
        void Offer(string key,decimal unit){  // ↳ Definiert die lokale Funktion Offer
            if(choices.Any(x=>x.Unit==unit))return;  // ↳ Beendet den Aufruf, falls choices.Any(x=>x.Unit==unit)
            choices.Add(new(key,unit==i.Ask?"Einverstanden":"Gegenangebot",unit,unit*i.Count,deal.Minutes,deal.Metres));  // ↳ Ergänzt new(key,unit==i.Ask?"Einverstand… in choices
        }  // ↳ Ende von Offer
        if(i.Ask>0&&i.Ask<=Price(0))Offer("match",i.Ask);  // ↳ Ruft Offer auf, falls i.Ask>0&&i.Ask<=Price(0)
        else{  // ↳ Führt den Alternativzweig aus
            Offer("middle",Price(0));  // ↳ Ruft Offer auf
            Offer("careful",Price(4));  // ↳ Ruft Offer auf
            Offer("limit",Price(-3-step));  // ↳ Ruft Offer auf
        }  // ↳ Ende von Alternativzweig
        string verdict=bid.Likes>0?"Die Ware passt zu meiner Küche.":bid.Supplies>0?"Ich habe davon noch etwas im Haus.":  // ↳ Initialisiert verdict mit je nach bid.Likes>0 entweder "Die Ware passt… oder bid.Supplies>0?"I…
            bid.Fresh<65?"Ich muss die Ware bald verbrauchen.":"Für meinen Vorrat kommt das infrage.";  // ↳ Verknüpft die Teilausdrücke mit <
        string facts=$"{Valley.Occupation(i.Actor)} · {bid.Units} Bedarf · {bid.Supplies} vorrätig · {bid.Fresh} % Frische · {bid.Metres:0.0} m Fußweg";  // ↳ Initialisiert facts mit $"{Valley.Occupation(i.Actor)} · {bid…
        string lots=string.Join(",",v.Allocate(i.Item,i.Grade,i.Count));  // ↳ Initialisiert lots mit string.Join(",",v.Allocate(i.Item,i.Grade…
        string hash=FormattableString.Invariant($"{v.S.People[i.Actor].Wallet}/{free}/{lots}/{max}/{bid.Units}/{bid.Supplies}/{bid.Fresh}/{bid.Metres:R}/{trust}/{deal.Minutes:R}/{i.Ask}/{i.Round}/{i.Previous}");  // ↳ Initialisiert hash mit FormattableString.Invariant($"{v.S.People…
        return new(facts,"",hash,choices,choices[0].Id,verdict,i.Round==2?"Letzte Runde. Annehmen oder ohne Verkauf schließen.":"Anderen Stückpreis nennen oder zusagen.");  // ↳ Liefert eine neue Instanz mit (facts,"",hash,choices,choices[0].Id…
    }  // ↳ Ende von Read
    public Result Check(Valley v,Intention i,OptionNote choice){  // ↳ Definiert Check mit Rückgabetyp Result
        var q=v.PersonalOffer(i.Site,i.Item,i.Grade,i.Count,i.Helper,choice.Unit,i.Actor);  // ↳ Initialisiert q mit v.PersonalOffer(i.Site,i.Item,i.Grade,i…
        return q!=null&&q.Price==choice.Total&&q.Buyer==i.Actor&&q.Units==i.Count&&q.Metres==choice.Metres&&q.Minutes==choice.Minutes  // ↳ Liefert je nach q!=null&&q.Price==choice… entweder Yes("Ware, Etat… oder No("Gebot nicht…
            ?Yes("Ware, Etat und Übergabe geprüft."):No("Gebot nicht mehr lieferbar.");  // ↳ Vervollständigt den Rückgabewert von Check
    }  // ↳ Ende von Check
    public Result Execute(Valley v,Intention i,OptionNote choice){  // ↳ Definiert Execute mit Rückgabetyp Result
        if(!v.Policy("logistics").CanOrder)return No("Logistik erlaubt keine Aufträge. Einzelgebote im Handel bleiben verfügbar.");  // ↳ Ruft No auf, falls !v.Policy("logistics").CanOrder
        var q=v.PersonalOffer(i.Site,i.Item,i.Grade,i.Count,i.Helper,choice.Unit,i.Actor);  // ↳ Initialisiert q mit v.PersonalOffer(i.Site,i.Item,i.Grade,i…
        if(q==null||q.Price!=choice.Total)return No("Das Gebot ist abgelaufen.");  // ↳ Meldet die Ablehnung „Das Gebot ist abgelaufen.“, falls q==null||q.Price!=choice.Total
        var result=v.Ship(q);  // ↳ Initialisiert result mit v.Ship(q)
        if(result.Ok)v.RememberDeal(i,choice,false);  // ↳ Ruft v.RememberDeal auf, falls result.Ok
        return result;  // ↳ Liefert result
    }  // ↳ Ende von Execute
}  // ↳ Ende von NeighbourBid
public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    public BloomTicket? Counter(BloomTicket previous,decimal unit){  // ↳ Definiert Counter mit Rückgabetyp BloomTicket?
        if(previous.Spec.Id!=NeighbourBid.Key||previous.Ask.Round>=2||unit<=0||!Euro.Valid(unit)||  // ↳ Liefert null, falls previous.Spec.Id!=NeighbourBid…
           !Validate(previous,previous.Selected,false).Ok)return null;  // ↳ Ergänzt die Bedingung previous.Spec.Id!=NeighbourBid…
        var ask=previous.Ask with{Round=previous.Ask.Round+1,Previous=previous.Pick!.Unit,Ask=unit};  // ↳ Initialisiert ask mit eine Kopie von previous.Ask mit angepassten Werten
        var next=Prepare(ask);  // ↳ Initialisiert next mit Prepare(ask)
        if(next==null||!next.Available)return null;  // ↳ Liefert null, falls next==null||!next.Available
        previous.Consumed=true;valid.Remove(previous.Code);  // ↳ Setzt previous.Consumed auf true
        return next;  // ↳ Liefert next
    }  // ↳ Ende von Counter
    public Result Decline(BloomTicket ticket){  // ↳ Definiert Decline mit Rückgabetyp Result
        if(ticket.Spec.Id!=NeighbourBid.Key||!world.Policy("market").CanOrder)return Result.No("Nur Auskunft.");  // ↳ Liefert Result.No("Nur Auskunft."), falls ticket.Spec.Id!=NeighbourBid.Key||!world…
        var check=Validate(ticket,ticket.Selected,false);  // ↳ Initialisiert check mit Validate(ticket,ticket.Selected,false)
        if(!check.Ok)return check;  // ↳ Liefert check, falls !check.Ok
        ticket.Consumed=true;valid.Remove(ticket.Code);  // ↳ Setzt ticket.Consumed auf true
        world.RememberDeal(ticket.Ask,ticket.Pick!,true);  // ↳ Ruft world.RememberDeal auf
        return Result.Yes("Angebot abgelehnt. Keine Ware reserviert.");  // ↳ Liefert Result.Yes("Angebot abgelehnt. Keine Ware…
    }  // ↳ Ende von Decline
    public Result Approve(BloomTicket ticket,decimal floor){  // ↳ Definiert Approve mit Rückgabetyp Result
        if(ticket.Spec.Id!=NeighbourBid.Key||world.Policy("market").Mode!=Assistance.Autonomous||!Euro.Valid(floor)||floor<=0)  // ↳ Liefert Result.No("Einmalige Preisfreigabe fehlt."…, falls ticket.Spec.Id!=NeighbourBid.Key||world…
            return Result.No("Einmalige Preisfreigabe fehlt.");  // ↳ Liefert Result.No("Einmalige Preisfreigabe fehlt."…
        if(ticket.Pick==null||ticket.Pick.Unit<floor)return Result.No("Unter der Preisgrenze. Es wurde nichts versendet.");  // ↳ Liefert Result.No("Unter der Preisgrenze. Es wurde…, falls ticket.Pick==null||ticket.Pick…
        return Commit(ticket,ticket.Selected);  // ↳ Liefert Commit(ticket,ticket.Selected)
    }  // ↳ Ende von Approve
}  // ↳ Ende von BloomHub
