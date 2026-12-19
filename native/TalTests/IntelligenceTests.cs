using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

internal static class IntelligenceTests  // ↳ Definiert die Klasse IntelligenceTests
{  // ↳ Beginn von IntelligenceTests
    internal static void Require(bool ok,string text){if(!ok)throw new Exception("Bloom Intelligence · "+text);}  // ↳ Definiert die Aktion Require
    internal static (Valley world,Intention ask) Context(){  // ↳ Definiert Context mit Rückgabetyp (Valley world,Intention ask)
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Require(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        v.F.Bag["apple"][1]+=3;  // ↳ Ergänzt v.F.Bag["apple"][1] um 3
        v.S.Lots.Add(new(v.F.Next++,"apple",1,3,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(v.F.Next++,"apple",1,3,v.F… in v.S.Lots
        int id=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert id mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        return (v,new(NeighbourBid.Key,v.Bids(id,"apple",1,1,0).First(x=>x.Accepts).Person,id,"apple",1,1,199m));  // ↳ Liefert (v,new(NeighbourBid.Key,v.Bids(id,"apple"…
    }  // ↳ Ende von Context
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<7000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<7000&&v.Busy
        Require(!v.Busy,"Weg beendet");  // ↳ Prüft „Weg beendet“
    }  // ↳ Ende von Drain
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Beschädigte Erinnerung akzeptiert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Reject
    static void ChangedBid(){  // ↳ Eine abgewiesene Preisänderung darf keine Gesprächszusage festhalten.
        foreach(bool cancel in new[]{false,true}){  // ↳ Prüft die Rückgabe am Stand und den Abbruch vor dem Beladen.
            var (v,ask)=Context();var ticket=v.Brain.Prepare(ask)!;  // ↳ Nutzt das klassische Gebot und dessen tatsächliche Preisgrenze.
            Require(v.Brain.Commit(ticket,ticket.Selected).Ok,"Verhandlung für die Rückgabe");  // ↳ Bindet genau eine Zusage an die Ware.
            v=Reload(v);var pending=v.S.Intelligence!.Pending!;  // ↳ Die ursprüngliche Entscheidung bleibt auch nach dem Laden maßgeblich.
            var jobs=v.Player.Jobs;var buyer=v.S.People[ask.Actor];  // ↳ Die Preisänderung betrifft beide Aufträge.
            decimal cash=v.F.Money,wallet=buyer.Wallet,lower=pending.Unit-.01m;  // ↳ Ein Cent weniger liegt weiterhin innerhalb des Budgets.
            jobs[^1]=jobs[^1] with{UnitPrice=lower};buyer.Jobs[0]=buyer.Jobs[0] with{UnitPrice=lower};  // ↳ Der gespeicherte Gesprächspreis bleibt unverändert.
            Reject(v);if(cancel)v.Cancel();Drain(v);  // ↳ Speichern abweisen und die Ware regulär freigeben.
            Require(v.S.Intelligence.Pending==null&&v.Experience(ask.Actor) is {Interrupted:1,Sales:0,Refusals:0,Paid:0} memory&&  // ↳ Nur der Abbruch gehört ins Gedächtnis.
                memory.Recent.Single()==(pending with{Outcome=ConversationEnd.Cancelled}),"Ursprüngliches Gebot nicht als Abbruch abgeschlossen");  // ↳ Der niedrigere Betrag darf nicht übernommen werden.
            v=Reload(v);Require(v.F.Money==cash&&v.S.People[ask.Actor].Wallet==wallet&&v.AvailableStock(ask.Item,ask.Grade)==3&&  // ↳ Nach dem Abbruch ist der Hof wieder speicherbar.
                v.Brain.Prepare(ask) is {Available:true},"Erneute Verhandlung nach Rückgabe ohne Zahlung");  // ↳ Ein neues Preisgespräch ist wieder möglich.
        }  // ↳ Beide Abbruchwege geben die ursprüngliche Zusage frei.
        Console.WriteLine("OK GEBOTSABBRUCH · geänderter Stückpreis nach Laden, Rückgabe und Abbruch ohne Zahlung, ursprüngliches Gebot und neues Gespräch");  // ↳ Kennzeichnet die Preisbindungsprobe.
    }  // ↳ Ende der Probe zur Gesprächszusage.
    public static void Run(){  // ↳ Definiert die Aktion Run
        ChangedBid();  // ↳ Prüft den Fehlerweg vor der regulären Zahlung.
        var (v,a)=Context();  // ↳ Setzt var (v,a) auf Context()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var first=v.Brain.Prepare(a)!;  // ↳ Initialisiert first mit v.Brain.Prepare(a)!
        Require(first.Available&&first.Pick!.Unit>0&&first.Pick.Unit<a.Ask,"individuelles Gebot");  // ↳ Prüft „individuelles Gebot“
        Require(!v.Brain.Commit(first,"free").Ok,"Falsche Aktion");  // ↳ Prüft „Falsche Aktion“
        Require(!Reload(v).Brain.Commit(first,first.Selected).Ok,"Fremder Hof");  // ↳ Prüft „Fremder Hof“
        var second=v.Brain.Counter(first,first.Pick!.Unit+.25m)!;  // ↳ Initialisiert second mit v.Brain.Counter(first,first.Pick!.Unit+…
        Require(second.Available&&second.Pick!.Unit>=first.Pick.Unit&&!v.Brain.Commit(first,first.Selected).Ok,"Neue Runde");  // ↳ Prüft „Neue Runde“
        Require(ValleyStore.Encode(v).SequenceEqual(before),"Gespräch hat gebucht");  // ↳ Prüft „Gespräch hat gebucht“
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var wallet=v.S.People[a.Actor].Wallet;  // ↳ Initialisiert wallet mit v.S.People[a.Actor].Wallet
        decimal agreed=second.Pick!.Total;  // ↳ Initialisiert agreed mit second.Pick!.Total
        Require(v.Brain.Commit(second,second.Selected).Ok&&v.Busy&&v.AvailableStock(a.Item,1)==2,"Ladung reserviert");  // ↳ Prüft „Ladung reserviert“
        Require(!v.Brain.Commit(second,second.Selected).Ok&&v.F.Money==cash&&v.Pantry(a.Actor)==0&&v.Experience(a.Actor)==null,"Doppelzusage");  // ↳ Prüft „Doppelzusage“
        v.Advance(.22);v=Reload(v);  // ↳ Rückt die Simulation um .22 vor
        Require(v.S.Intelligence!.Pending!.Total==agreed,"Zusage lebt nach Laden");  // ↳ Prüft „Zusage lebt nach Laden“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Require(v.Stock==2&&v.Pantry(a.Actor)==1&&v.F.Money==cash+agreed&&v.S.People[a.Actor].Wallet==wallet-agreed,"Übergabe genau einmal");  // ↳ Prüft „Übergabe genau einmal“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var mem=v.Experience(a.Actor)!;  // ↳ Initialisiert mem mit v.Experience(a.Actor)!
        Require(mem.Sales==1&&mem.Recall(a.Item,v.F.Day)!.Total==agreed&&v.S.Intelligence!.Pending==null&&  // ↳ Prüft „Nur dieser Haushalt“
            v.Buyers.Where(b=>b.Id!=a.Actor).All(x=>v.Experience(x.Id)==null),"Nur dieser Haushalt");  // ↳ Ruft All auf
        Require(!v.Brain.Prepare(a with{Actor=0})!.Available&&Context().world.Experience(a.Actor)==null,"Keine Fremderinnerung");  // ↳ Prüft „Keine Fremderinnerung“
        Console.WriteLine($"OK VERHANDLUNG · 2 Runden · {Euro.Show(agreed)} · Reservierung, unterwegs laden, beide Geldbestände, Vorrat, Übergabe und Haushaltserinnerung");  // ↳ Gibt $"OK VERHANDLUNG · 2 Runden ·… aus
        var (halt,intent)=Context();  // ↳ Setzt var (halt,intent) auf Context()
        var old=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert old mit halt.Brain.Prepare(intent)!
        halt.S.People[intent.Actor].Wallet=0;  // ↳ Setzt halt.S.People[intent.Actor]… auf 0
        var stale=ValleyStore.Encode(halt);  // ↳ Initialisiert stale mit ValleyStore.Encode(halt)
        Require(!halt.Brain.Commit(old,old.Selected).Ok&&ValleyStore.Encode(halt).SequenceEqual(stale),"Etatschwund");  // ↳ Prüft „Etatschwund“
        (halt,intent)=Context();  // ↳ Setzt (halt,intent) auf Context()
        var plan=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert plan mit halt.Brain.Prepare(intent)!
        halt.ConfigureMind("market",new(Assistance.Analysis));  // ↳ Ruft halt.ConfigureMind auf
        Require(!halt.Brain.Commit(plan,plan.Selected).Ok,"Entzug");  // ↳ Prüft „Entzug“
        halt.ConfigureMind("market",new(Assistance.Autonomous));  // ↳ Ruft halt.ConfigureMind auf
        plan=halt.Brain.Prepare(intent)!;  // ↳ Setzt plan auf halt.Brain.Prepare(intent)!
        Require(!halt.Brain.Approve(plan,plan.Pick!.Unit+.01m).Ok&&halt.Brain.Approve(plan,plan.Pick.Unit).Ok,"Preisgrenze");  // ↳ Prüft „Preisgrenze“
        halt=Reload(halt);halt.Cancel();  // ↳ Setzt halt auf Reload(halt)
        Require(halt.Experience(intent.Actor) is {Interrupted:1,Sales:0}&&halt.Stock==3&&!halt.Busy,"Abbruch ohne Erlös");  // ↳ Prüft „Abbruch ohne Erlös“
        for(int j=0;j<18;j++){  // ↳ Wiederholt den Schritt, solange j<18
            var decline=halt.Brain.Prepare(intent)!;  // ↳ Initialisiert decline mit halt.Brain.Prepare(intent)!
            Require(halt.Brain.Decline(decline).Ok&&!halt.Brain.Decline(decline).Ok,"Ablehnung genau einmal");  // ↳ Prüft „Ablehnung genau einmal“
        }  // ↳ Ende von Zählschleife
        halt=Reload(halt);  // ↳ Setzt halt auf Reload(halt)
        Require(halt.Experience(intent.Actor) is {Recent.Count:12,Refusals:18,Interrupted:1},"Lang- und Kurzzeit");  // ↳ Prüft „Lang- und Kurzzeit“
        var invalid=Reload(halt);invalid.S.Intelligence!.Policies["market"]=new((Assistance)99);Reject(invalid);  // ↳ Initialisiert invalid mit Reload(halt)
        invalid=Reload(halt);invalid.Experience(intent.Actor)!.Recent[0]=invalid.Experience(intent.Actor)!.Recent[1];Reject(invalid);  // ↳ Setzt invalid auf Reload(halt)
        invalid=Reload(halt);invalid.S.Intelligence!.Pending=invalid.Experience(intent.Actor)!.Recent[0];Reject(invalid);  // ↳ Setzt invalid auf Reload(halt)
        Require(halt.ForgetTalks(intent.Actor).Ok&&Reload(halt).Experience(intent.Actor)==null,"Selektives Vergessen");  // ↳ Prüft „Selektives Vergessen“
        halt.ConfigureMind("market",new(Assistance.Off));  // ↳ Ruft halt.ConfigureMind auf
        Require(!halt.Brain.Prepare(intent)!.Available&&halt.CompareStand(intent.Site,"apple",1,1,false,0).Deals.Count>0,"Klassischer Handel");  // ↳ Prüft „Klassischer Handel“
        Console.WriteLine("OK BLOOM VALIDATION · Freigabegrenze, Regelwechsel, fremder Hof, Abbruch, Dublette, 18 Absagen, 12 Erinnerungen, Löschung und 3 defekte Zustände");  // ↳ Gibt "OK BLOOM VALIDATION ·… aus
        var owner=Context().world;  // ↳ Initialisiert owner mit Context().world
        foreach(var m in BloomDirectory.List){  // ↳ Verarbeitet jedes m aus BloomDirectory.List
            foreach(var s in ActionDirectory.Standard.In(m.Id).Where(s=>s.Right==Authority.Read)){  // ↳ Verarbeitet jedes s aus ActionDirectory.Standard.In(m.Id).Where(s…
                var ticket=owner.Brain.Prepare(new(s.Id,0))!;  // ↳ Initialisiert ticket mit owner.Brain.Prepare(new(s.Id,0))!
                Require(ticket.Available&&ticket.State.Condition!=""&&!owner.Brain.Commit(ticket,ticket.Selected).Ok,"Auskunft "+m.Id);  // ↳ Prüft ticket.Available&&ticket.State…
                Require(!owner.Brain.Prepare(new(s.Id,2))!.Available,"Kein Privatwissen "+m.Id);  // ↳ Prüft !owner.Brain.Prepare(new(s.Id,2)…
            }  // ↳ Ende von Schleife über ActionDirectory.Standard.In…
        }  // ↳ Ende von Schleife über BloomDirectory.List
        Require(BloomDirectory.List.Select(m=>m.System).Distinct().Count()==45,"Systemabschnitte");  // ↳ Prüft „Systemabschnitte“
        owner.ConfigureMind("finance",new(Assistance.Analysis));  // ↳ Ruft owner.ConfigureMind auf
        var ev=new WorldEvent(Pulse.Delivered,2,1,1,10);  // ↳ Initialisiert ev mit ein neues Objekt vom Typ WorldEvent
        owner.Brain.Publish(ev);owner.Brain.Publish(ev);  // ↳ Ruft owner.Brain.Publish mit ev auf
        Require(owner.Brain.Queued==1&&owner.Brain.ProcessNotices()==1&&owner.Brain.Notice("finance")!=null&&owner.Brain.Events.Count==1,"Zusammenführung");  // ↳ Prüft „Zusammenführung“
        owner.Brain.Publish(ev with{Cause=11});Require(owner.Brain.Queued==0,"Intervall");  // ↳ Ruft owner.Brain.Publish mit ev with{Cause=11} auf
        Console.WriteLine($"OK MODULREGISTER · {BloomDirectory.Modules.Count} Bereiche, 45 Systeme, {ActionDirectory.Standard.Count} Adapter, Ereignissperre, Intervall und Leserechte");  // ↳ Gibt $"OK MODULREGISTER ·… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von IntelligenceTests
