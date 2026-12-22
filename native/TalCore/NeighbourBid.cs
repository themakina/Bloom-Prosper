using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A counter-offer is a price per unit, not a sale. Every option has passed the same
// walk, demand, quantity and wallet checks as a manual personal bid.
public sealed record MarketLimits(decimal Daily=0,decimal Weekly=0,decimal Cash=0,decimal Floor=0,int Keep=0,int Deviation=100){  // ↳ Freiwillige Hofgrenzen ausschließlich für das Verhandlungsfenster.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int Excluded {get;init;}  // ↳ Ohne gespeicherte Ausnahmen bleiben wie bisher alle vier Haushalte erreichbar.
    public bool Allows(int actor)=>actor is >=2 and <=5&&(Excluded&(1<<(actor-2)))==0;  // ↳ Nur die vier bekannten Hofstandkontakte abfragen.
    public MarketLimits WithBuyer(int actor,bool allow){  // ↳ Die Auswahl ist ein Entwurf bis zum Speichern der Hofgrenzen.
        if(actor is <2 or >5)throw new ArgumentOutOfRangeException(nameof(actor));  // ↳ Keinen ungültigen Haushalt auf einen bekannten Platz abbilden.
        int bit=1<<(actor-2);return this with{Excluded=allow?Excluded&~bit:Excluded|bit};  // ↳ Nur die gewählte Person umschalten.
    }  // ↳ Keine Preisvorgaben oder alten Lieferungen ändern.
    public bool Valid()=>Excluded is >=0 and <=15&&Daily<=99999&&Weekly<=99999&&Cash<=99999&&Floor<=200&&Keep is >=0 and <=999&&Deviation is >=0 and <=100&&  // ↳ Unbekannte Schalter und Beträge abweisen.
        Euro.Valid(Daily)&&Euro.Valid(Weekly)&&Euro.Valid(Cash)&&Euro.Valid(Floor);  // ↳ Keine Bruchteile von Cent oder negative Beträge.
}  // ↳ Null bei Tages- oder Wochenwert hebt das jeweilige Limit auf.
public sealed record MarketVolume(int Day,decimal Today,decimal Week){  // ↳ Vom kürzbaren Gesprächsverlauf unabhängige Beträge je Hof.
    internal bool Valid(int day,long serial)=>Day>0&&Day<=day&&Today>0&&Week>=Today&&Week<=200m*serial&&  // ↳ Das gesamte Volumen kann die Summe aller maximalen Gebote nicht übersteigen.
        Today==Euro.Round(Today)&&Week==Euro.Round(Week)&&((Day-1)%7!=0||Today==Week);  // ↳ Am ersten Tag der Woche stimmen beide Beträge überein.
}  // ↳ Keine Namen oder Daten einzelner Haushalte speichern.
public sealed partial class Valley{  // ↳ Der Verbrauch gehört zu den Hofregeln, nicht zu den Geräteoptionen.
    public MarketVolume NegotiatedVolume(){  // ↳ Beim Lesen weder Spielstand noch Kalender ändern.
        var last=S.Intelligence?.Volume;int day=F.Day;  // ↳ Ältere Höfe beginnen ohne nachträglich geschätzten Umsatz.
        if(last==null||(last.Day-1)/7!=(day-1)/7)return new(day,0,0);  // ↳ Wochen beginnen an Tag eins, acht und jedem weiteren siebten Tag.
        return last.Day==day?last:new(day,0,last.Week);  // ↳ Den Wochenbetrag über Mitternacht mitnehmen.
    }  // ↳ Diese Werte gelten unabhängig vom gewählten Modus.
}  // ↳ Keine zweite Buchführung für Waren oder Zahlungen.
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
    public Snapshot Read(Valley v,Intention i)=>Quote(v,i,null,null);  // ↳ Ermittelt die Gebote ohne zusätzliche Preiszeilen.
    public IReadOnlyList<PricePart> Parts(Valley v,Intention i,string option){  // ↳ Erklärt den Gesamtbetrag einer aktuell verfügbaren Verhandlungsoption.
        if(i.Action!=Key||!v.Policy("market").CanRead)return [];  // ↳ Beachtet die Zuständigkeit und die Leserechte des Handels.
        List<PricePart> parts=[];  // ↳ Bei Ablehnung oder unbekannter Option bleibt die Liste leer.
        Quote(v,i,option,parts);  // ↳ Nutzt dieselben Grenzen und Rundungen wie das Gespräch.
        return parts;  // ↳ Gibt die Preisunterschiede ohne Zusage oder Reservierung zurück.
    }  // ↳ Ende der Preisvorschau.
    static Snapshot Quote(Valley v,Intention i,string? explain,List<PricePart>? parts){  // ↳ Berechnet das Gespräch und bei Bedarf den Preisweg einer Option.
        if(!v.Policy("households").CanRead)return Snapshot.Refuse("Haushaltsgespräche sind ausgeschaltet.","Unter Bloom Intelligence → Haushalte einschalten.");  // ↳ Liefert Snapshot.Refuse("Haushaltsgespräche sind…, falls !v.Policy("households").CanRead
        if(i.Actor is <2 or >5||i.Item==null||!Valley.Produce(i.Item)||i.Grade is <0 or >2||i.Count is <1 or >24||  // ↳ Liefert Snapshot.Refuse("Anfrage ungültig.","Ware,…, falls i.Actor is <2 or >5||i.Item=…
            !Euro.Valid(i.Ask)||i.Round is <0 or >2||!Euro.Valid(i.Previous)||i.Round==0&&i.Previous!=0||  // ↳ Ergänzt die Bedingung i.Actor is <2 or >5||i.Item==null||!Valley…
            v.By(i.Site) is not {Owner:0,Kind:"stand"})return Snapshot.Refuse("Anfrage ungültig.","Ware, Stand und Wunschpreis prüfen.");  // ↳ Ruft v.By mit i.Site auf
        if(v.Policy("market").Limits?.Allows(i.Actor)==false)return Snapshot.Refuse("Verhandlungen für diesen Haushalt sind gesperrt.",  // ↳ Den Sperrgrund vor Preis, persönlicher Vorgeschichte und Modellzugriff ermitteln.
            "Unter Bloom Intelligence → Bereiche → Bloom Market → Hofgrenzen freigeben. Einzelgebote bleiben möglich.");  // ↳ Der gewöhnliche Handverkauf bleibt erreichbar.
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
        (decimal Offer,decimal Unit) Price(int delta){  // ↳ Behält das abgerundete Gebot vor Anwendung der Verhandlungsgrenzen.
            int discount=Math.Clamp(caution+delta-trust*step/2-i.Round*(2+step)-(bid.Likes>0?2:0),0,28);  // ↳ Initialisiert discount mit den begrenzten Wert aus (caution+delta-trust*step/2-i.Round*(2…
            decimal offer=Math.Max(.01m,Floor(max*(100-discount)/100));  // ↳ Initialisiert offer mit den größeren Wert aus (.01m,Floor(max*(100-discount)/100))
            return (offer,Math.Min(limit,Math.Max(i.Previous,offer)));  // ↳ Achtet zuerst das frühere Gebot und zuletzt den niedrigeren Wunsch- oder Höchstpreis.
        }  // ↳ Ende der Stückpreisberechnung.
        List<OptionNote> choices=[];  // ↳ Sammelt nur unterschiedliche Stückpreise.
        void Offer(string key,(decimal Offer,decimal Unit) price){  // ↳ Fügt eine wählbare Variante hinzu.
            decimal unit=price.Unit;  // ↳ Der endgültige Stückpreis gilt für die gesamte Menge.
            if(choices.Any(x=>x.Unit==unit))return;  // ↳ Beendet den Aufruf, falls choices.Any(x=>x.Unit==unit)
            choices.Add(new(key,unit==i.Ask?"Einverstanden":"Gegenangebot",unit,unit*i.Count,deal.Minutes,deal.Metres));  // ↳ Ergänzt new(key,unit==i.Ask?"Einverstand… in choices
            if(parts==null||key!=explain)return;  // ↳ Schlüsselt nur die gewählte, tatsächlich angebotene Variante auf.
            parts.AddRange(v.StandBidParts(i.Site,i.Item,i.Grade,i.Count,i.Actor));  // ↳ Übernimmt den vollständigen Weg vom Marktpreis zum Höchstgebot je Stück.
            if(price.Offer!=max)parts.Add(new("Verhandlungsabschlag",price.Offer-max));  // ↳ Enthält die Abrundung auf volle Cent.
            decimal held=Math.Max(i.Previous,price.Offer);  // ↳ In weiteren Runden bleibt mindestens das bisherige Gebot bestehen, soweit zulässig.
            if(held>price.Offer)parts.Add(new("Bisheriges Gebot",held-price.Offer));  // ↳ Zeigt die Anhebung gegenüber dem neuen Gebot.
            if(unit<held)parts.Add(new(limit<max?"Wunschpreis":"Höchstgebot",unit-held));  // ↳ Zeigt die wirksame Obergrenze.
            if(i.Count>1)parts.Add(new(i.Count==2?"Ein weiteres Stück":$"Weitere {i.Count-1} Stück",unit*(i.Count-1)));  // ↳ Ergänzt die restliche Menge zum vereinbarten Stückpreis.
        }  // ↳ Ende der Gebotsvariante.
        var middle=Price(0);  // ↳ Verwendet dieselbe Rechnung für die direkte Einigung und den mittleren Vorschlag.
        if(i.Ask>0&&i.Ask<=middle.Unit)Offer("match",middle);  // ↳ Der akzeptierte Wunschpreis ist bereits als Obergrenze enthalten.
        else{  // ↳ Stellt die Alternativen zur Wahl.
            Offer("middle",middle);  // ↳ Beginnt mit dem üblichen Gebot.
            Offer("careful",Price(4));  // ↳ Berücksichtigt den vorsichtigeren Abschlag.
            Offer("limit",Price(-3-step));  // ↳ Nähert sich dem Höchstgebot.
        }  // ↳ Ende der Auswahl.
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
public sealed record HouseholdStep(Intention Request,OptionNote Price);  // ↳ Voriges Stückgebot und Folgerunde genau eines Haushalts.
public sealed record ComparedBids(HouseholdStep Current,HouseholdStep Rival,OptionNote Opening);  // ↳ Nur Lesedaten ohne ausführbaren Auftrag.
public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    public string? MarketBlock(BloomTicket ticket,OptionNote offer){  // ↳ Die angezeigte Grenze wird beim Buchen anhand desselben Angebots erneut geprüft.
        if(ticket.Owner!=this||ticket.Spec.Id!=NeighbourBid.Key||!ticket.State.Options.Contains(offer))return "Bitte das Gebot erneut öffnen.";  // ↳ Keine Auskunft über fremde Höfe.
        return MarketBlock(ticket.Ask,ticket.State,offer);  // ↳ Für Vergleich und Bestätigung dieselben Grenzen verwenden.
    }  // ↳ Der Vergleich erzeugt keine weiteren Buchungsfreigaben.
    string? MarketBlock(Intention ask,Snapshot state,OptionNote offer){  // ↳ Nur fachlich geprüfte Varianten bewerten.
        if(world.Policy("market").Limits is not {} limits)return null;  // ↳ Bestehende Höfe ohne eigene Grenzwerte unverändert behandeln.
        if(!limits.Allows(ask.Actor))return "Dieser Haushalt ist in den Hofgrenzen gesperrt.";  // ↳ Auch kurz vor der verbindlichen Übergabezusage prüfen.
        var used=world.NegotiatedVolume();  // ↳ Bereits bezahlte Beträge des aktuellen Hofs verwenden.
        if(offer.Unit<limits.Floor)return $"Mindestpreis {Euro.Show(limits.Floor)} je Stück unterschritten.";  // ↳ Der Preis stammt aus dem geprüften Gebot.
        if(limits.Deviation<100){  // ↳ Hundert steht für eine ausgeschaltete Abweichungsgrenze.
            decimal baseline=state.Options.Single(x=>x.Id==state.Native).Unit;  // ↳ Jeder Haushalt besitzt ein eigenes klassisches Gebot.
            if(Math.Abs(offer.Unit-baseline)*100>baseline*limits.Deviation)return $"Mehr als {limits.Deviation} % vom klassischen Gebot {Euro.Show(baseline)} entfernt.";  // ↳ Die Grenze ohne Rundung am Prozentwert prüfen.
        }  // ↳ Ein anderer Gegenpreis erzeugt eine eigene geprüfte Runde.
        if(limits.Keep>0&&world.AvailableStock(ask.Item,ask.Grade)-ask.Count<limits.Keep)return $"Für diese Güte müssen {limits.Keep} Stück frei bleiben.";  // ↳ Reservierte Ware nicht als freien Rest zählen.
        if(limits.Cash>0&&world.F.Money<limits.Cash)return $"Mindestens {Euro.Show(limits.Cash)} müssen vor der Zusage in der Kasse sein.";  // ↳ Keine noch nicht erhaltenen Einnahmen vorwegnehmen.
        if(limits.Daily>0&&used.Today+offer.Total>limits.Daily)return $"Tagesrahmen reicht nicht. Frei sind {Euro.Show(Math.Max(0,limits.Daily-used.Today))}.";  // ↳ Nur echte Übergaben belasten den Rahmen.
        if(limits.Weekly>0&&used.Week+offer.Total>limits.Weekly)return $"Wochenrahmen reicht nicht. Frei sind {Euro.Show(Math.Max(0,limits.Weekly-used.Week))}.";  // ↳ Auch nach Kürzung oder Löschen der Erinnerung wirksam.
        return null;  // ↳ Die anschließende Fachprüfung prüft Weg und Ware.
    }  // ↳ Eine Warnung sperrt nur die betreffende Verhandlungszusage.
    static Intention FirstOffer(Intention ask,int actor)=>ask with{Actor=actor,Round=0,Previous=0};  // ↳ Nur den vom Spieler genannten Wunsch weiterverwenden.
    public IReadOnlyList<(int Actor,OptionNote Bid)>? OtherBids(BloomTicket ticket){  // ↳ Ein Klick fragt weitere erreichbare Haushalte zu denselben Waren.
        if(ticket.Spec.Id!=NeighbourBid.Key||!Validate(ticket,ticket.Selected,false).Ok||catalog.Find(ticket.Spec.Id) is not NeighbourBid adapter)return null;  // ↳ Ein abgelaufenes Gespräch liefert keinen neuen Preisvergleich.
        List<(int Actor,OptionNote Bid)> bids=[];  // ↳ Vergleichswerte ohne Reservierung und ohne weitere Vorgänge im Freigabespeicher.
        for(int actor=2;actor<=5;actor++){  // ↳ Dieselben vier Haushalte wie im persönlichen Handel.
            if(actor==ticket.Ask.Actor)continue;  // ↳ Den eigenen Haushalt nicht als Konkurrenz zählen.
            var ask=FirstOffer(ticket.Ask,actor);var view=adapter.Read(world,ask);  // ↳ Jede Gegenpartei beginnt ohne fremde Preisvorgeschichte.
            if(view.Block!=""||view.Options.FirstOrDefault(o=>o.Id==view.Native) is not {} offer)continue;  // ↳ Nur tatsächlich angebotene Preise anzeigen.
            if(MarketBlock(ask,view,offer)==null&&adapter.Check(world,ask,offer).Ok)bids.Add((actor,offer));  // ↳ Menge, Weg, Geld und Hofgrenzen prüfen.
        }  // ↳ Nur erreichbare Alternativen aufnehmen.
        return bids.OrderByDescending(b=>b.Bid.Total).ThenBy(b=>b.Bid.Minutes).ToArray();  // ↳ Bei gleichem Erlös zuerst die kürzere Lieferung zeigen.
    }  // ↳ Eine leere Liste unterscheidet sich von einem ungültigen Ausgangsgebot.
    ComparedBids? ReadCounters(BloomTicket ticket,int actor,OptionNote seen,decimal unit){  // ↳ Ein gemeinsamer Preiswunsch, zwei getrennte Haushaltsrechnungen.
        if(ticket.Ask.Round>=2||unit<=0||!Euro.Valid(unit)||OtherBids(ticket)?.Contains((actor,seen))!=true||  // ↳ Das Erstgebot muss weiterhin gültig und freigegeben sein.
           catalog.Find(NeighbourBid.Key) is not NeighbourBid adapter)return null;  // ↳ Nur die geprüfte Marktentscheidung zulassen.
        HouseholdStep? Next(Intention previous,OptionNote own){  // ↳ Vom anderen Haushalt weder Wissen noch Gebot übernehmen.
            var request=previous with{Round=previous.Round+1,Previous=own.Unit,Ask=unit};  // ↳ Dieselbe Ware und Menge, eigenes vorheriges Gebot.
            var view=adapter.Read(world,request);  // ↳ Verbrauch, Vorlieben, Geld und Vertrauen für diese Person prüfen.
            if(view.Block!=""||view.Options.FirstOrDefault(o=>o.Id==view.Native) is not {} price)return null;  // ↳ Nur reale klassische Gebote.
            return MarketBlock(request,view,price)==null&&adapter.Check(world,request,price).Ok?new(request,price):null;  // ↳ Nur lieferbare Beträge innerhalb der Hofgrenzen.
        }  // ↳ Erst beide Rechnungen prüfen, dann den Vergleich anzeigen.
        if(Next(ticket.Ask,ticket.Pick!) is not {} current||Next(FirstOffer(ticket.Ask,actor),seen) is not {} rival)return null;  // ↳ Keine Teilzusage.
        return new(current,rival,seen);  // ↳ Noch keine Ware gebunden und kein Gedächtniseintrag.
    }  // ↳ Beide Haushalte bleiben unabhängig.
    public ComparedBids? CompareCounters(BloomTicket ticket,int actor,OptionNote seen,decimal unit){  // ↳ Genau ein offener Vergleich pro Gespräch.
        if(ticket.Comparison!=null)return null;  // ↳ Kein Überschreiben aus einem zweiten Fenster.
        return ticket.Comparison=ReadCounters(ticket,actor,seen,unit);  // ↳ Nur vorübergehend am laufenden Gespräch halten.
    }  // ↳ Kein Spielstandsfeld erforderlich.
    public void CancelComparison(BloomTicket ticket,ComparedBids bids){  // ↳ Zum ursprünglichen Gespräch zurückkehren.
        if(ticket.Owner==this&&ReferenceEquals(ticket.Comparison,bids))ticket.Comparison=null;  // ↳ Ein alter Rückweg darf keinen neuen Vergleich schließen.
    }  // ↳ Weder Absage noch Reservierung.
    public BloomTicket? ChooseCompared(BloomTicket ticket,ComparedBids bids,int actor){  // ↳ Einen Gesprächspartner ausdrücklich weiterführen.
        if(!ReferenceEquals(ticket.Comparison,bids)||ReadCounters(ticket,bids.Rival.Request.Actor,bids.Opening,bids.Current.Request.Ask)!=bids)return null;  // ↳ Beide Beträge und Lieferwege erneut prüfen.
        var chosen=actor==bids.Current.Request.Actor?bids.Current:bids.Rival;  // ↳ Nur eine Folgerunde vorbereiten.
        if(actor!=chosen.Request.Actor||Prepare(chosen.Request) is not {} next||next.Pick!=chosen.Price)return null;  // ↳ Nur ein unverändertes Gebot.
        next.PriorUnit=chosen.Request.Previous;next.MarketAnswered=true;  // ↳ Eigenen Erlösvergleich erhalten und spätere Modellwahl sperren.
        ticket.Consumed=true;valid.Remove(ticket.Code);ticket.Comparison=null;  // ↳ Alte Gebote können keine zweite Zusage erzeugen.
        return next;  // ↳ Nur die normale ausdrückliche Zusage bindet die Ware.
    }  // ↳ Kein Auftrag aus der Wahl des Haushalts.
    public BloomTicket? SwitchBuyer(BloomTicket current,int actor,OptionNote seen){  // ↳ Erst nach einem bewussten Wechsel die neue Runde eröffnen.
        if(current.Comparison!=null)return null;  // ↳ Das Vergleichsfenster hält das Ausgangsgespräch offen.
        if(current.Spec.Id!=NeighbourBid.Key||actor==current.Ask.Actor||actor is <2 or >5||!Validate(current,current.Selected,false).Ok)return null;  // ↳ Kein fremder oder bereits geschlossener Vorgang.
        var next=Prepare(FirstOffer(current.Ask,actor));  // ↳ Die aktuellen Werte des gewählten Haushalts erneut berechnen.
        if(next?.Pick is not {} offer||seen!=offer||MarketBlock(next,offer)!=null||!Validate(next,next.Selected,false).Ok)return null;  // ↳ Geänderte Beträge oder Wege nicht still übernehmen.
        current.Consumed=true;valid.Remove(current.Code);return next;  // ↳ Keine Absage buchen und nur das alte Gespräch beenden.
    }  // ↳ Der neue Haushalt wartet auf eine gesonderte Entscheidung.
    public OptionNote? RecommendBid(BloomTicket ticket,string? local=null){  // ↳ Eine Empfehlung ist ein Vorschlag zum Weiterverhandeln ohne Festlegung des Haushalts.
        if(ticket.Spec.Id!=NeighbourBid.Key||world.Policy("market") is not {Mode:Assistance.Recommendation,Permission:>=Authority.Propose}||  // ↳ Reine Leserechte reichen für eine Empfehlung nicht aus.
            !Validate(ticket,ticket.State.Native,false).Ok)return null;  // ↳ Veraltete Preisstände nicht empfehlen.
        return ticket.State.Options.Where(o=>MarketBlock(ticket,o)==null).OrderByDescending(o=>o.Id==local).ThenByDescending(o=>o.Unit).FirstOrDefault();  // ↳ Bei unzulässigem oder fehlendem Modellvorschlag den höchsten erlaubten Preis der Runde nehmen.
    }  // ↳ Weder eine Auswahl noch eine Preiszusage verändern.
    public IReadOnlyList<PricePart> CounterParts(BloomTicket ticket){  // ↳ Erklärt nur die aktuell ausgewählte Antwort dieses Hofs.
        if(ticket.Spec.Id!=NeighbourBid.Key||catalog.Find(ticket.Spec.Id) is not NeighbourBid adapter||  // ↳ Verwendet den registrierten Adapter der laufenden Verhandlung.
           !Validate(ticket,ticket.Selected,false).Ok)return [];  // ↳ Verwirft abgelaufene Runden oder Änderungen an Etat, Menge und Lieferweg ohne Bestellung.
        return adapter.Parts(world,ticket.Ask,ticket.Selected);  // ↳ Die ursprüngliche Preisrechnung liefert Stückanteile und gegebenenfalls die weitere Menge.
    }  // ↳ Ende der Gebotsprüfung für die Ansicht.
    public BloomTicket? Counter(BloomTicket previous,decimal unit){  // ↳ Definiert Counter mit Rückgabetyp BloomTicket?
        if(previous.Comparison!=null)return null;  // ↳ Das Vergleichsfenster hält das Ausgangsgespräch offen.
        if(previous.Spec.Id!=NeighbourBid.Key||previous.Ask.Round>=2||unit<=0||!Euro.Valid(unit)||  // ↳ Liefert null, falls previous.Spec.Id!=NeighbourBid…
           !Validate(previous,previous.Selected,false).Ok)return null;  // ↳ Ergänzt die Bedingung previous.Spec.Id!=NeighbourBid…
        var ask=previous.Ask with{Round=previous.Ask.Round+1,Previous=previous.Pick!.Unit,Ask=unit};  // ↳ Initialisiert ask mit eine Kopie von previous.Ask mit angepassten Werten
        var next=Prepare(ask);  // ↳ Initialisiert next mit Prepare(ask)
        if(next==null||!next.Available)return null;  // ↳ Liefert null, falls next==null||!next.Available
        next.PriorUnit=previous.Pick!.Unit;  // ↳ Den geprüften Stückpreis der Vorstufe behalten, bei Haushaltswechsel beginnt eine neue Folge.
        previous.Consumed=true;valid.Remove(previous.Code);  // ↳ Setzt previous.Consumed auf true
        return next;  // ↳ Liefert next
    }  // ↳ Ende von Counter
    public Result Decline(BloomTicket ticket){  // ↳ Definiert Decline mit Rückgabetyp Result
        if(ticket.Comparison!=null)return Result.No("Zuerst den Vergleich schließen.");  // ↳ Das Vergleichsfenster hält das Ausgangsgespräch offen.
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
