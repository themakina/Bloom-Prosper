using Bloom;  // ↳ Nutzt Ergebnisse, Geldbeträge und Freigaben des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-086.03 · Hoftor der Nachbarhöfe. Die Probe prüft den Verkauf eines Nachbarhofs an die Haushalte: Zug und Bindung
// jedes Haushalts unabhängig nachgerechnet (Preis gegen den Marktpreis, Lieblingsware, Abwesenheit, Vertrauen,
// Treueaufschlag und Erinnerungen an deinen Hof), die Reihenfolge der Käufe, die Buchung in Geldbörse, Haushaltsbuch, Vorrat, Tagesbedarf und Kasse des
// Hofs auf den Cent, eine unberührte Hofkasse mit Lager und Kundenbuch, einen treuen Haushalt, der bleibt, den
// Kundenwechsel mit Grund in der Hofpost und keine zweite Meldung in derselben Woche, Mahlzeiten mit Ware vom Hoftor, das
// Hofbuch „Kundschaft“ und das Haushaltsbuch, angehaltene und aufgegebene Höfe, Speichern und Laden und beschädigte Bücher.
// Auf einem zweiten Hof bringt eine schlechte Erinnerung eine Kundin zum Bachwiesenhof, eine gute hält eine andere (BP-083.05).
public static class RivalHomeTests  // ↳ Bündelt die Proben des Hoftors.
{  // ↳ Beginn von RivalHomeTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hoftor · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static void Night(Valley v,string what)=>Check(v.Finish().Ok,what);  // ↳ Eine Nacht ohne Spielzug.
    static int rejected;  // ↳ Abgelehnte beschädigte Spielstände.
    static void Reject(Valley v,string what){  // ↳ Ein beschädigter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Ladeprüfung lehnt ab.
        throw new InvalidOperationException("Hoftor · beschädigter Spielstand angenommen · "+what);  // ↳ Sonst scheitert die Probe.
    }  // ↳ Ende von Reject
    const string Carrot="carrot",Lettuce="lettuce";  // ↳ Möhre von Hof Lindenau, Salat vom Bachwiesenhof.

    // Kundenbuch eines Haushalts: Kauftage bis zum Tag last, mit passenden Besuchen und Verkäufen im Warenbuch.
    static void Customer(Valley v,int id,int last,int days=1){  // ↳ Wie nach Einkäufen bei dir.
        v.Annals.Patrons[id]=new Patron(last-days+1,last,days,days,0,0,0,2m*days,0);  // ↳ Zwei Euro je Kauftag.
        var a=v.S.People[id];a.Visits=Math.Max(a.Visits,days);  // ↳ Jeder Kauftag war ein Besuch.
        v.Ledger.Sales+=days;v.Ledger.Turnover+=2m*days;  // ↳ Die Verkäufe stehen im Warenbuch.
    }  // ↳ Ende von Customer

    // Erwartung für einen Haushalt, unabhängig vom Kern gerechnet: Zug, Bindung und stärkster Grund.
    sealed record Expect(int Id,int Pull,int Bond,string Reason);  // ↳ Nur für die Probe.
    static Expect Weigh(Valley v,int id,string k,decimal factor){  // ↳ Nach der Regel aus dem Register.
        decimal market=v.Game.Price(k,1),price=Math.Clamp(Euro.Round(market*factor),.01m,500m);  // ↳ Preis am Hoftor.
        int discount=(int)Math.Round((market-price)*100/market,MidpointRounding.AwayFromZero);  // ↳ Vorteil in ganzen Prozent.
        int favour=v.Favorite(id,k)?6:0;var patron=v.PatronOf(id);int away=patron==null?0:v.F.Day-patron.Last;  // ↳ Lieblingsware und letzter Einkauf bei dir.
        int neglect=patron==null||away>=3?10:0,trust=v.TrustBonus(id),memory=v.MemoryPoints(id,k);  // ↳ Abwesenheit, Vertrauen und Erinnerungen, deren Punkte die Probe des Gedächtnisses prüft.
        var parts=new List<(int Part,string Text)>{(neglect,patron==null?"noch nie bei dir eingekauft":$"seit {away} Tagen kein Einkauf bei dir"),  // ↳ Abwesenheit zuerst.
            (discount,$"{discount} % unter dem Marktpreis"),(favour,$"{Valley.Content.Goods[k].Name} ist Lieblingsware"),(-memory,Grudge(v,id)),(-trust,$"Vertrauen zu deinem Hof {Valley.TrustName(trust)}")};  // ↳ Dann Preis, Lieblingsware, schlechte Erinnerung und Vertrauen.
        string reason="";int best=0;foreach(var (part,text) in parts)if(part>best){best=part;reason=text;}  // ↳ Der erste größte Anteil.
        return new(id,discount+favour+neglect,5+trust+v.Loyalty(id)+memory,reason);  // ↳ Grundtreue 5 plus Vertrauen, Treueaufschlag und Erinnerungen.
    }  // ↳ Ende von Weigh
    // Stärkste wirksame schlechte Erinnerung eines Haushalts nach der Regel des Gedächtnisses, als Grund am Hoftor.
    static string Grudge(Valley v,int id){  // ↳ Unabhängig von GateGrudge gerechnet.
        var notes=v.S.Memory?.People.Find(p=>p.Circle==Valley.HomeCircle&&p.Who==id.ToString(System.Globalization.CultureInfo.InvariantCulture))?.Notes??[];  // ↳ Wissen dieses Haushalts.
        var n=notes.Where(x=>x.Weight<0&&x.Day<v.F.Day).OrderByDescending(x=>Math.Abs(Valley.Strength(x,v.F.Day))).ThenByDescending(x=>x.Day).ThenBy(x=>x.Kind,StringComparer.Ordinal).FirstOrDefault();  // ↳ Stärkste, bei Gleichstand die neuere.
        return n==null?"schlechte Erinnerung an deinen Hof":Recalled(n.Ware,MemoryCatalog.Kinds[n.Kind].Line);  // ↳ Satz wie in der Hofpost des Gedächtnisses.
    }  // ↳ Ende von Grudge
    static string Signed(int points)=>points.ToString("+0;−0;0",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Punkte mit Vorzeichen wie im Spiel.
    static string Recalled(string? ware,string line)=>$"erinnert sich an „{(ware==null?line:$"{Valley.Content.Goods[ware].Name}   ·   {line}")}“";  // ↳ Mit Ware vorn, sonst nur die Zeile.
    // Erwartete Käufe eines Hoftors: stärkster Zug zuerst, je Haushalt höchstens zwei Stück, Bedarf, Platz und Geld.
    static List<(int Id,int N,decimal Paid,string Reason)> Plan(Valley v,string k,decimal factor,int units){  // ↳ Vor dem Verkauf gerechnet.
        decimal price=Math.Clamp(Euro.Round(v.Game.Price(k,1)*factor),.01m,500m);int left=units/2;  // ↳ Preis und Hälfte der Ernte.
        var plan=new List<(int,int,decimal,string)>();  // ↳ Käufe in Reihenfolge.
        foreach(var x in v.Buyers.Select(a=>Weigh(v,a.Id,k,factor)).Where(x=>x.Pull>x.Bond).OrderByDescending(x=>x.Pull-x.Bond).ThenBy(x=>x.Id)){  // ↳ Stärkster Zug zuerst.
            if(left==0)break;  // ↳ Hälfte verkauft.
            int n=Math.Min(Math.Min(2,left),Math.Min(v.Demand(x.Id),(int)Math.Min(2,decimal.Floor(v.S.People[x.Id].Wallet/price))));  // ↳ Zwei Stück, Rest, Bedarf und Geld.
            if(n<1)continue;plan.Add((x.Id,n,price*n,x.Reason));left-=n;  // ↳ Kauf.
        }  // ↳ Ende der Haushalte
        return plan;  // ↳ Für den Vergleich.
    }  // ↳ Ende von Plan

    // Zweiter Hof, nur Bachwiesenhof mit Kopfsalat, 2 % unter dem Marktpreis: Hanna war gestern Kundin, bekam vorgestern
    // verdorbenen Salat und eine abgesagte Übergabe und hatte gestern eine Aussprache mit dem Hof. Die Aussprache ist ihre
    // stärkste Erinnerung, als Grund am Hoftor zählt aber die stärkste schlechte. Ida fehlt seit vier Tagen, vertraut dem
    // Hof ein wenig und erinnert sich an eine Aussprache, Premiumgüte und einen fairen Preis. Jonas ist treu. Leon kauft nie
    // bei dir, gestern wurde ihm eine Übergabe abgesagt: Diese kleine schlechte Erinnerung verdrängt nicht seinen größeren
    // Grund. Ohne Erinnerungen bliebe Hanna und Idas Zug wäre größer als ihre Bindung. Die Erinnerungen stehen mit den
    // Vortagen im Spielstand, wie nach Tagen mit diesen Ereignissen, und wirken damit heute.
    static (int Bad,int Good,int Longest) Memories(){  // ↳ Punkte beider Kundinnen und längster möglicher Grund.
        var v=Valley.NewFarm(263);Check(v.SetRivals(false).Ok,"Erinnerungen · Nachbarhöfe angehalten");  // ↳ Wie der erste Hof.
        for(int night=0;night<7;night++)Night(v,"Erinnerungen · Woche ohne Nachbarhöfe");  // ↳ Kundenbuch mit Tagen davor.
        Check(v.SetRivals(true).Ok&&v.SetDryRule(1).Ok,"Erinnerungen · Nachbarhöfe und Trockenregel");Night(v,"Erinnerungen · erster Morgen");  // ↳ Betriebsbücher ab heute.
        var brook=v.Neighbours[2];int today=v.F.Day;const int hanna=2,jonas=3,ida=4,leon=5;  // ↳ Bachwiesenhof und die vier Haushalte.
        Check(v.MemoryOn&&v.S.Memory==null&&brook.Firm is {Gate:null},"Erinnerungen · Dorfleben ohne Erinnerung und ohne Hoftor");  // ↳ Ausgangslage.
        Customer(v,hanna,today-1);Customer(v,jonas,today,5);v.S.Dry!.Trust[jonas-2]=9;Customer(v,ida,today-4);v.S.Dry!.Trust[ida-2]=1;  // ↳ Kundenbuch und Vertrauen.
        string home(int id)=>id.ToString(System.Globalization.CultureInfo.InvariantCulture);  // ↳ Kennung im Gedächtnis.
        v.S.Memory=new(){People=[  // ↳ Erinnerungen der beiden Vortage, nach Haushalt geordnet.
            new(){Circle=Valley.HomeCircle,Who=home(hanna),Notes=[new(today-2,"verdorben",-12){Ware=Lettuce},new(today-2,"abgesagt",-10){Ware=Lettuce},new(today-1,"aussprache",12)]},  // ↳ Zwei schlechte zum Salat und eine stärkere gute.
            new(){Circle=Valley.HomeCircle,Who=home(ida),Notes=[new(today-1,"aussprache",12),new(today-1,"premium",6){Ware=Lettuce},new(today-1,"guenstig",4){Ware=Lettuce}]},  // ↳ Drei gute.
            new(){Circle=Valley.HomeCircle,Who=home(leon),Notes=[new(today-1,"abgesagt",-5){Ware=Lettuce}]}]};  // ↳ Eine kleine schlechte.
        v=Reload(v);brook=v.Neighbours[2];  // ↳ Die Ladeprüfung nimmt die Erinnerungen an.
        var quiet=ValleyStore.Encode(v);var pull=v.Buyers.ToDictionary(a=>a.Id,a=>v.GatePullOf(brook,a.Id,Lettuce));  // ↳ Stand vor dem Ansehen und Zug je Haushalt.
        foreach(var a in v.Buyers){var p=pull[a.Id];var x=Weigh(v,a.Id,Lettuce,.98m);  // ↳ Kern und unabhängige Rechnung.
            Check(p.Pull==x.Pull&&p.Bond==x.Bond&&p.Memory==v.MemoryPoints(a.Id,Lettuce)&&p.Buys==(x.Pull>x.Bond)&&(!p.Buys||p.Reason==x.Reason),$"Erinnerungen · {a.Name} · Zug {p.Pull} gegen Bindung {p.Bond} statt {x.Pull} gegen {x.Bond} · {p.Reason}");}  // ↳ Gleiche Rechnung.
        Check(ValleyStore.Encode(v).SequenceEqual(quiet),"Erinnerungen · Ansehen ändert nichts");  // ↳ Reine Abfrage.
        var h=pull[hanna];var i=pull[ida];string grudge=Recalled(Lettuce,"gleich nach dem Kauf verdorben");  // ↳ Beide Kundinnen und der erwartete Grund.
        var marks=v.S.Memory!.People[0].Notes;  // ↳ Hannas Erinnerungen.
        Check(Math.Abs(Valley.Strength(marks[2],today))>Math.Abs(Valley.Strength(marks[0],today))&&Math.Abs(Valley.Strength(marks[0],today))>Math.Abs(Valley.Strength(marks[1],today)),"Erinnerungen · Aussprache stärker als verdorbener Salat, dieser stärker als die Absage");  // ↳ Die Probe unterscheidet stärkste und stärkste schlechte Erinnerung.
        Check(h.Memory<0&&h.Buys&&h.Pull<=h.Bond-h.Memory&&h.Reason==grudge,$"Erinnerungen · Hanna wechselt nur wegen ihrer Erinnerung · {h}");  // ↳ Ohne Erinnerung bliebe sie.
        Check(i.Memory>0&&!i.Buys&&i.Pull>i.Bond-i.Memory,$"Erinnerungen · Ida bleibt nur wegen ihrer Erinnerung · {i}");  // ↳ Ohne Erinnerung käme sie.
        Check(!pull[jonas].Buys&&pull[jonas].Memory==0&&pull[leon] is {Buys:true,Memory:<0,Neglect:>0}&&pull[leon].Neglect>-pull[leon].Memory&&pull[leon].Reason=="noch nie bei dir eingekauft",$"Erinnerungen · Jonas bleibt treu, Leon kommt mit seinem größten Grund · {pull[leon]}");  // ↳ Übrige Rollen.

        // Verkauf am Hoftor: Leon mit dem stärksten Zug zuerst, dann Hanna mit Kundenwechsel in der Hofpost.
        var plan=Plan(v,Lettuce,.98m,8);int notes=v.Notices.Count;  // ↳ Erwartete Käufe.
        int sold=v.RivalGate(brook,Lettuce,8);var gate=brook.Firm!.Gate??[];  // ↳ Der Kern verkauft.
        Check(sold==plan.Sum(p=>p.N)&&gate.Count==plan.Count&&gate.Zip(plan).All(x=>x.First.Household==x.Second.Id&&x.First.Units==x.Second.N&&x.First.Paid==x.Second.Paid&&x.First.Reason==x.Second.Reason)&&  // ↳ Wie erwartet.
            gate.Any(g=>g.Household==hanna&&g.Switch&&g.Reason==grudge)&&!gate.Any(g=>g.Household is ida or jonas),$"Erinnerungen · Hoftor {string.Join(", ",gate)}");  // ↳ Hanna wechselt, Ida und Jonas bleiben.
        string text=$"{v.S.People[hanna].Name} kauft {Valley.Content.Goods[Lettuce].Name} jetzt bei {Valley.EstateName(brook.Id)}: {grudge}.";  // ↳ Meldung mit Erinnerung.
        Check(v.Notices.Count==notes+1&&v.Notices.Count(b=>b.Text==text&&b.Day==today&&b.Path=="buyers")==1,"Erinnerungen · Hofpost nennt die Erinnerung · "+text);  // ↳ Genau eine Meldung.
        Reload(v);  // ↳ Beleg mit Erinnerung gespeichert und geladen.

        // Jeder mögliche Grund aus einer schlechten Erinnerung passt in den Beleg, auch mit der längsten Ware.
        int longest=0;  // ↳ Längster Grund.
        foreach(var kind in MemoryCatalog.Kinds.Values.Where(x=>x.Circle==Valley.HomeCircle&&x.Weight<0)){  // ↳ Schlechte Erinnerungen der Haushalte.
            string?[] wares=kind.Ware?[..Valley.Content.Goods.Keys]:[null];  // ↳ Jede Ware des Katalogs, ohne Ware nur die Zeile.
            foreach(var ware in wares)longest=Math.Max(longest,Recalled(ware,kind.Line).Length);}  // ↳ Längsten Satz merken.
        Check(longest<=80,$"Erinnerungen · Grund mit {longest} Zeichen länger als der Beleg");  // ↳ Grenze aus RivalFirm.GateValid.
        return (h.Memory,i.Memory,longest);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Memories

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        // Eine Woche ohne Nachbarhöfe, damit kein früherer Verkauf am Hoftor die Probe verändert. Die Trockenregel schaltet
        // das Vertrauen der Haushalte als Bindung zu.
        var v=Valley.NewFarm(263);Check(v.SetRivals(false).Ok,"Nachbarhöfe angehalten");  // ↳ Vor dem ersten Morgen.
        for(int night=0;night<7;night++)Night(v,"Woche ohne Nachbarhöfe");  // ↳ Kundenbuch mit Tagen davor möglich.
        Check(v.SetRivals(true).Ok&&v.SetDryRule(1).Ok,"Nachbarhöfe zugelassen, Trockenregel an");Night(v,"Erster Morgen der Nachbarhöfe");  // ↳ Betriebsbücher ab heute.
        var farm=v.Neighbours[0];var brook=v.Neighbours[2];var firm=farm.Firm!;int today=v.F.Day;  // ↳ Hof Lindenau und Bachwiesenhof.
        Check(v.RivalsOn&&firm.Gate==null&&firm.GateUnits==0&&v.Ledger.Neighbour==0&&firm.Stance!=RivalStance.Fight,"Noch kein Hoftor und kein Preiskampf");  // ↳ Ausgangslage.

        // Vier Haushalte: Stufe „Bekannt“ mit hohem Vertrauen und Einkauf heute, gestern dein Kunde, seit vier Tagen nicht bei
        // dir, nie bei dir.
        const int loyal=2,recent=3,absent=4,never=5;  // ↳ Rollen der Haushalte.
        Customer(v,loyal,today,5);v.S.Dry!.Trust[loyal-2]=9;Customer(v,recent,today-1);Customer(v,absent,today-4);  // ↳ Kundenbuch und Vertrauen.
        var quiet=ValleyStore.Encode(v);  // ↳ Stand vor dem Ansehen.
        foreach(var a in v.Buyers){  // ↳ Zug und Bindung jedes Haushalts.
            var p=v.GatePullOf(farm,a.Id,Carrot);var x=Weigh(v,a.Id,Carrot,.92m);  // ↳ Kern und unabhängige Rechnung.
            Check(p.Price==v.GatePrice(farm,Carrot)&&p.Price==Math.Clamp(Euro.Round(v.Game.Price(Carrot,1)*.92m),.01m,500m)&&p.Pull==x.Pull&&p.Bond==x.Bond&&p.Buys==(x.Pull>x.Bond)&&(!p.Buys||p.Reason==x.Reason),  // ↳ Gleiche Rechnung.
                $"{a.Name} · Zug {p.Pull} gegen Bindung {p.Bond} statt {x.Pull} gegen {x.Bond} · {p.Reason}");  // ↳ Nennt beide Rechnungen.
        }  // ↳ Ende der Haushalte
        Check(!v.GatePullOf(farm,loyal,Carrot).Buys&&v.GatePullOf(farm,never,Carrot).Reason=="noch nie bei dir eingekauft"&&  // ↳ Treue bleibt, Fremde kommen.
            v.GatePullOf(farm,absent,Carrot).Reason=="seit 4 Tagen kein Einkauf bei dir"&&v.GatePullOf(farm,recent,Carrot).Buys,"Treuer Haushalt bleibt, die anderen lockt das Hoftor");  // ↳ Drei Gründe.
        Check(ValleyStore.Encode(v).SequenceEqual(quiet),"Ansehen ändert nichts");  // ↳ Reine Abfrage.

        // Verkauf von Hof Lindenau: zwölf Stück Ernte, höchstens sechs am Hoftor.
        var wallets=v.Buyers.ToDictionary(a=>a.Id,a=>a.Wallet);var demand=v.Buyers.ToDictionary(a=>a.Id,a=>v.Demand(a.Id));  // ↳ Geldbörse und Bedarf vorher.
        var pantry=v.Buyers.ToDictionary(a=>a.Id,a=>v.Pantry(a.Id));var bought=v.Ledger.Bought.ToArray();var books=v.Buyers.ToDictionary(a=>a.Id,a=>v.BudgetWeek(a.Id));  // ↳ Vorrat, Tageskäufe und Haushaltsbuch.
        decimal money=v.F.Money,cash=Valley.RivalCash(farm);int stock=v.S.Lots.Sum(l=>l.N),purchases=v.Ledger.Purchases;var patrons=v.Annals.Patrons.ToDictionary();  // ↳ Hof und Kundenbuch vorher.
        var notes=v.Notices.Count;var plan=Plan(v,Carrot,.92m,12);decimal carrot=v.GatePrice(farm,Carrot);  // ↳ Hofpost, erwartete Käufe und Stückpreis.
        Check(pantry.Values.All(n=>n==0),"Leere Vorräte vor dem Hoftor, ohne Verkauf deines Hofs");  // ↳ Jede Mahlzeit danach kommt vom Hoftor.
        int sold=v.RivalGate(farm,Carrot,12);var gate=firm.Gate??[];  // ↳ Der Kern verkauft.
        Check(sold==plan.Sum(p=>p.N)&&sold>=1&&sold<=6&&gate.Count==plan.Count,$"{sold} Stück an {gate.Count} Haushalte statt {plan.Sum(p=>p.N)} an {plan.Count}");  // ↳ Menge und Käufer.
        int changes=0;  // ↳ Gemeldete Kundenwechsel.
        for(int i=0;i<plan.Count;i++){  // ↳ Jeder Kauf einzeln.
            var (id,n,paid,reason)=plan[i];var g=gate[i];var a=v.S.People[id];string who=a.Name;  // ↳ Erwartung und Beleg.
            bool change=patrons.TryGetValue(id,out var p)&&today-p.Last<=7;  // ↳ Dein Kunde der letzten Woche.
            Check(g.Day==today&&g.Household==id&&g.K==Carrot&&g.Units==n&&g.Paid==paid&&g.Reason==reason&&g.Switch==change,$"{who} · Beleg {g}");  // ↳ Reihenfolge, Menge, Betrag und Grund.
            Check(a.Wallet==wallets[id]-paid&&v.BudgetWeek(id).Rival==books[id].Rival+paid&&v.BudgetWeek(id).Farm==books[id].Farm&&v.BudgetWeek(id).Shop==books[id].Shop,who+" · Geldbörse und Haushaltsbuch");  // ↳ Auf den Cent.
            Check(v.Pantry(id)==pantry[id]+n&&v.Demand(id)==demand[id]-n&&v.Ledger.Bought[id-2]==bought[id-2]+n,who+" · Vorrat und Tagesbedarf");  // ↳ Weniger Bedarf für deinen Hof.
            Check(v.Ledger.Food.Count(f=>f.Household==id&&f.From==1&&f.Lot==0&&f.K==Carrot&&f.Q==1&&f.N==n&&f.Bought==today&&f.Until==today+Valley.ShelfLife(Carrot)-1)==1,who+" · Möhren im Vorrat ohne Charge deines Hofs");  // ↳ Frisch in Güte Standard.
            string text=$"{who} kauft Möhre jetzt bei Hof Lindenau: {reason}.";  // ↳ Meldung des Kundenwechsels.
            Check(v.Notices.Count(b=>b.Text==text&&b.Day==today&&!b.Read&&b.Site==v.AddressOf(id).Id&&b.Path=="buyers")==(change?1:0),who+" · Kundenwechsel in der Hofpost");  // ↳ Nur bei deinen Kunden der Woche.
            if(change)changes++;  // ↳ Für die Ergebniszeile.
        }  // ↳ Ende der Käufe
        Check(changes==2&&!gate.Any(g=>g.Household==loyal)&&gate.Any(g=>g.Household==never&&!g.Switch),"Zwei Kundenwechsel, der treue Haushalt kauft nicht, der fremde ohne Meldung");  // ↳ Alle Rollen.
        Check(v.Notices.Count==notes+changes,"Keine weitere Hofpost");  // ↳ Nur die Wechsel.
        Check(v.Ledger.Neighbour==sold&&v.Ledger.Purchases==purchases&&firm.GateUnits==sold&&firm.GateIncome==plan.Sum(p=>p.Paid)&&Valley.RivalCash(farm)==cash+firm.GateIncome,"Warenbuch und Kasse des Hofs");  // ↳ Geld beim Nachbarn.
        Check(v.F.Money==money&&v.S.Lots.Sum(l=>l.N)==stock&&v.Annals.Patrons.Count==patrons.Count&&patrons.All(x=>v.Annals.Patrons[x.Key]==x.Value),"Hofkasse, Lager und Kundenbuch deines Hofs unberührt");  // ↳ Nichts bei dir.
        Check(v.LastGate(gate[0].Household) is {Farm.Id:0} last&&last.Sale==gate[0]&&v.LastGate(loyal)==null,"Jüngster Einkauf am Hoftor");  // ↳ Für das Hofbuch.

        // Bachwiesenhof am selben Morgen: Salat knapp unter dem Marktpreis, kein zweiter Kundenwechsel in derselben Woche.
        var brookPlan=Plan(v,Lettuce,.98m,8);notes=v.Notices.Count;  // ↳ Erwartete Käufe.
        int brookSold=v.RivalGate(brook,Lettuce,8);var brookGate=brook.Firm!.Gate??[];  // ↳ Zweites Hoftor.
        Check(brookSold==brookPlan.Sum(p=>p.N)&&brookGate.Count==brookPlan.Count&&brookGate.Zip(brookPlan).All(x=>x.First.Household==x.Second.Id&&x.First.Units==x.Second.N&&x.First.Paid==x.Second.Paid&&!x.First.Switch),  // ↳ Wie erwartet, ohne Wechsel.
            $"Bachwiesenhof · {brookSold} Stück statt {brookPlan.Sum(p=>p.N)}");  // ↳ Nennt beide Mengen.
        Check(brookSold>=1&&v.Notices.Count==notes,"Keine zweite Meldung in derselben Woche");  // ↳ Höchstens eine Meldung je Haushalt und Woche.
        Check(v.RivalGate(farm,Carrot,1)==0,"Ein Stück geht ganz an den Regionalmarkt");  // ↳ Höchstens die Hälfte.
        Check(v.SetRivals(false).Ok&&v.RivalGate(farm,Carrot,12)==0&&v.SetRivals(true).Ok,"Angehaltene Höfe verkaufen nicht am Hoftor");  // ↳ Ohne Börse mit Nachbarhöfen kein Hoftor.
        firm.Closed=today;Check(v.RivalGate(farm,Carrot,12)==0,"Ein aufgegebener Hof verkauft nicht");firm.Closed=0;  // ↳ Nur ein wirtschaftender Hof.
        v=Reload(v);farm=v.Neighbours[0];brook=v.Neighbours[2];firm=farm.Firm!;  // ↳ Speichern und Laden mit Hoftor.

        // Abends essen die Haushalte, Ware vom Hoftor wie Ware von dir. Danach zeigen Hofbuch und Haushaltsbuch die Nachbarhöfe.
        int used=v.Ledger.Used,eaten=v.Buyers.Sum(a=>Math.Min(v.Consumption(a.Id),v.Pantry(a.Id))),gated=sold+brookSold;  // ↳ Mahlzeit nach Vorrat, alles vom Hoftor.
        Night(v,"Abend mit Ware vom Hoftor");  // ↳ Mahlzeiten und neuer Morgen.
        var l=v.Ledger;int kept=l.Food.Where(f=>f.From>0&&f.Bought==today).Sum(f=>f.N);  // ↳ Rest der Käufe am Probetag.
        Check(eaten>0&&l.Used-used==eaten&&kept<=gated-eaten&&l.Purchases+(long)l.Neighbour==(long)l.Used+l.Discarded+l.Forwarded+l.Food.Sum(f=>f.N),$"Mahlzeiten mit Ware vom Hoftor · {l.Used-used} statt {eaten} gegessen, {kept} von {gated} übrig");  // ↳ Gegessen, verdorben oder im Vorrat.
        decimal spent=v.Buyers.Sum(a=>v.CompareBudget(a.Id).Current.Rival),total=sold==0?0:v.Neighbours.Sum(f=>f.Firm?.Gate?.Where(g=>g.Day>v.F.Day-7).Sum(g=>g.Paid)??0);  // ↳ Haushaltsbuch gegen Hoftor.
        Check(spent==total&&spent>0,"Haushaltsbuch nennt die Ausgaben am Hoftor");  // ↳ Dieselbe Summe.
        var q=v.AskFarm("customers");decimal now=v.Buyers.Sum(a=>v.CompareBudget(a.Id).Current.Farm);  // ↳ Hofbuch „Kundschaft“.
        Check(q.Answer.Contains($"{Euro.Show(spent)} bei Nachbarhöfen aus",StringComparison.Ordinal)&&q.Value==$"{Euro.Show(now)} bei dir · {Euro.Show(spent)} Nachbarhöfe"&&q.Level>=1,"Hofbuch nennt die Nachbarhöfe · "+q.Answer);  // ↳ Antwort und kurzer Stand.
        foreach(var a in v.Buyers){  // ↳ Rat und Erklärung je Haushalt.
            var row=q.Parts.Single(p=>p.Label==a.Name);var week=v.CompareBudget(a.Id).Current;string text=v.ExplainBudget(a.Id);  // ↳ Zeile, Woche und Erklärung.
            if(v.LastGate(a.Id) is {} buy)Check(row.Advice.Contains($"Zuletzt kaufte {a.Name} {Valley.Content.Goods[buy.Sale.K].Name} bei {Valley.EstateName(buy.Farm.Id)}: {buy.Sale.Reason}.",StringComparison.Ordinal)&&  // ↳ Grund im Rat.
                text.Contains($"{Euro.Show(week.Shop+week.Rival)} anderswo ausgegeben.",StringComparison.Ordinal),$"{a.Name} · Rat und Erklärung nennen das Hoftor · {row.Advice} · {text}");  // ↳ Fachmarkt und Nachbarhöfe zusammen.
            else Check(!row.Advice.Contains("Zuletzt kaufte",StringComparison.Ordinal)&&text.Contains(" im Fachmarkt ausgegeben.",StringComparison.Ordinal),$"{a.Name} · ohne Hoftor wie bisher");  // ↳ Alte Sätze.
        }  // ↳ Ende der Haushalte

        // Beschädigte Bücher werden abgelehnt.
        firm=v.Neighbours[0].Firm!;var first=firm.Gate![0];ValleyStore.Encode(v);  // ↳ Gültiger Ausgangsstand.
        void Try(Action spoil,Action heal,string what){spoil();Reject(v,what);heal();ValleyStore.Encode(v);}  // ↳ Beschädigen, ablehnen, wiederherstellen.
        Try(()=>firm.Gate[0]=first with{Household=6},()=>firm.Gate[0]=first,"Verkauf an einen fremden Haushalt");  // ↳ Nur die vier Haushalte.
        Try(()=>firm.Gate[0]=first with{K="tomato"},()=>firm.Gate[0]=first,"Ware außerhalb des Sortiments");  // ↳ Lindenau baut keine Tomaten an.
        Try(()=>firm.Gate[0]=first with{Units=3,Paid=first.Paid/first.Units*3},()=>firm.Gate[0]=first,"drei Stück an einen Haushalt");  // ↳ Höchstens zwei.
        Try(()=>firm.Gate[0]=first with{Reason=""},()=>firm.Gate[0]=first,"Verkauf ohne Grund");  // ↳ Jeder Kauf hat einen Grund.
        Try(()=>firm.Gate[0]=first with{Day=v.F.Day+1},()=>firm.Gate[0]=first,"Verkauf in der Zukunft");  // ↳ Kein künftiger Tag.
        Try(()=>firm.GateUnits++,()=>firm.GateUnits--,"Stück am Hoftor ohne Vorrat im Dorf");  // ↳ Warenbuch der Haushalte.
        Try(()=>firm.GateIncome+=1,()=>firm.GateIncome-=1,"Erlös am Hoftor ohne Verkauf");  // ↳ In den ersten 28 Tagen genau die Liste.
        Try(()=>v.Ledger.Neighbour++,()=>v.Ledger.Neighbour--,"Zugang vom Hoftor ohne Verbleib");  // ↳ Warenbuch geht nicht auf.
        var day=v.S.Budgets!.Entries.First(e=>e.Rival>0);int at=v.S.Budgets.Entries.IndexOf(day);  // ↳ Ein Tag mit Einkauf am Hoftor.
        Try(()=>v.S.Budgets.Entries[at]=day with{Rival=0,Shop=day.Shop+day.Rival},()=>v.S.Budgets.Entries[at]=day,"Einkauf am Hoftor als Fachmarkt gebucht");  // ↳ Haushaltsbuch gegen Hoftor.
        if(v.Ledger.Food.FindIndex(f=>f.From>0) is int item and >=0){  // ↳ Ware vom Hoftor noch im Vorrat.
            var food=v.Ledger.Food[item];  // ↳ Ausgangsstand.
            Try(()=>v.Ledger.Food[item]=food with{From=0},()=>v.Ledger.Food[item]=food,"Ware vom Hoftor als Charge deines Hofs");  // ↳ Ohne Charge.
            Try(()=>v.Ledger.Food[item]=food with{From=4},()=>v.Ledger.Food[item]=food,"Ware von einem vierten Nachbarhof");  // ↳ Nur drei Höfe.
            Try(()=>v.Ledger.Food[item]=food with{From=food.From==1?2:1},()=>v.Ledger.Food[item]=food,"Ware von einem Hof ohne passenden Verkauf");  // ↳ Hoftor und Vorrat passen zusammen.
            Try(()=>v.Ledger.Food[item]=food with{Lot=1},()=>v.Ledger.Food[item]=food,"Ware vom Hoftor mit Charge");  // ↳ Keine Charge deines Hofs.
        }  // ↳ Ende des Vorrats
        Check(rejected==(v.Ledger.Food.Any(f=>f.From>0)?13:9),$"Nur {rejected} beschädigte Spielstände abgelehnt");  // ↳ Alle Beschädigungen erkannt.
        Reload(v);  // ↳ Gültiger Endstand.
        var (bad,good,longest)=Memories();  // ↳ Erinnerungen in der Bindung auf einem zweiten Hof.
        Console.WriteLine($"OK HOFTOR · Zug und Bindung von vier Haushalten nachgerechnet: Hof Lindenau verlangt {Euro.Show(carrot)} je Möhre, 8 % unter dem Marktpreis, Lieblingsware, Abwesenheit, Vertrauen und Treueaufschlag · "+  // ↳ Ergebniszeile.
            $"Hof Lindenau verkauft {sold} von 12 Stück an {gate.Count} Haushalte, der Bachwiesenhof {brookSold} von 8: Geldbörse, Haushaltsbuch, Vorrat, Tagesbedarf und Kasse des Hofs auf den Cent, Hofkasse, Lager und Kundenbuch unberührt · "+  // ↳ Buchungen.
            $"treuer Haushalt bleibt, {changes} Kundenwechsel mit Grund in der Hofpost, keine zweite Meldung in derselben Woche · Mahlzeiten mit Ware vom Hoftor · Hofbuch „Kundschaft“ und Haushaltsbuch nennen die Nachbarhöfe · "+  // ↳ Folgen.
            $"Erinnerungen in der Bindung: mit {Signed(bad)} Punkten wechselt eine Kundin zum Bachwiesenhof und die Hofpost nennt ihre stärkste schlechte Erinnerung, mit {Signed(good)} bleibt eine andere, Gründe höchstens {longest} von 80 Zeichen · "+  // ↳ BP-083.05 am Hoftor.
            $"ein Stück, angehaltene und aufgegebene Höfe ohne Hoftor · {rejected} beschädigte Spielstände abgelehnt · gespeichert und geladen");  // ↳ Grenzen und Ladeprüfung.
    }  // ↳ Ende von Run
}  // ↳ Ende von RivalHomeTests
