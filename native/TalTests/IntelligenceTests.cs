using Bloom;
using Tal;

internal static class IntelligenceTests
{
    internal static void Require(bool ok,string text){if(!ok)throw new Exception("Bloom Intelligence · "+text);}
    internal static (Valley world,Intention ask) Context(){
        var v=Valley.Create(263);v.F.Money=200;
        Require(v.Build("stand",new(0,5)).Ok,"Stand");
        v.F.Bag["apple"][1]+=3;
        v.S.Lots.Add(new(v.F.Next++,"apple",1,3,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));
        int id=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        return (v,new(NeighbourBid.Key,v.Bids(id,"apple",1,1,0).First(x=>x.Accepts).Person,id,"apple",1,1,199m));
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Drain(Valley v){
        for(int i=0;i<7000&&v.Busy;i++)v.Advance(.05);
        Require(!v.Busy,"Weg beendet");
    }
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}
        throw new Exception("Beschädigte Erinnerung akzeptiert");
    }
    public static void Run(){
        var (v,a)=Context();
        var before=ValleyStore.Encode(v);
        var first=v.Brain.Prepare(a)!;
        Require(first.Available&&first.Pick!.Unit>0&&first.Pick.Unit<a.Ask,"individuelles Gebot");
        Require(!v.Brain.Commit(first,"free").Ok,"Falsche Aktion");
        Require(!Reload(v).Brain.Commit(first,first.Selected).Ok,"Fremder Hof");
        var second=v.Brain.Counter(first,first.Pick!.Unit+.25m)!;
        Require(second.Available&&second.Pick!.Unit>=first.Pick.Unit&&!v.Brain.Commit(first,first.Selected).Ok,"Neue Runde");
        Require(ValleyStore.Encode(v).SequenceEqual(before),"Gespräch hat gebucht");
        var cash=v.F.Money;
        var wallet=v.S.People[a.Actor].Wallet;
        decimal agreed=second.Pick!.Total;
        Require(v.Brain.Commit(second,second.Selected).Ok&&v.Busy&&v.AvailableStock(a.Item,1)==2,"Ladung reserviert");
        Require(!v.Brain.Commit(second,second.Selected).Ok&&v.F.Money==cash&&v.Pantry(a.Actor)==0&&v.Experience(a.Actor)==null,"Doppelzusage");
        v.Advance(.22);v=Reload(v);
        Require(v.S.Intelligence!.Pending!.Total==agreed,"Zusage lebt nach Laden");
        Drain(v);
        Require(v.Stock==2&&v.Pantry(a.Actor)==1&&v.F.Money==cash+agreed&&v.S.People[a.Actor].Wallet==wallet-agreed,"Übergabe genau einmal");
        v=Reload(v);
        var mem=v.Experience(a.Actor)!;
        Require(mem.Sales==1&&mem.Recall(a.Item,v.F.Day)!.Total==agreed&&v.S.Intelligence!.Pending==null&&
            v.Buyers.Where(b=>b.Id!=a.Actor).All(x=>v.Experience(x.Id)==null),"Nur dieser Haushalt");
        Require(!v.Brain.Prepare(a with{Actor=0})!.Available&&Context().world.Experience(a.Actor)==null,"Keine Fremderinnerung");
        Console.WriteLine($"OK VERHANDLUNG · 2 Runden · {Euro.Show(agreed)} · Reservierung, unterwegs laden, beide Geldbestände, Vorrat, Übergabe und Haushaltserinnerung");
        var (halt,intent)=Context();
        var old=halt.Brain.Prepare(intent)!;
        halt.S.People[intent.Actor].Wallet=0;
        var stale=ValleyStore.Encode(halt);
        Require(!halt.Brain.Commit(old,old.Selected).Ok&&ValleyStore.Encode(halt).SequenceEqual(stale),"Etatschwund");
        (halt,intent)=Context();
        var plan=halt.Brain.Prepare(intent)!;
        halt.ConfigureMind("market",new(Assistance.Analysis));
        Require(!halt.Brain.Commit(plan,plan.Selected).Ok,"Entzug");
        halt.ConfigureMind("market",new(Assistance.Autonomous));
        plan=halt.Brain.Prepare(intent)!;
        Require(!halt.Brain.Approve(plan,plan.Pick!.Unit+.01m).Ok&&halt.Brain.Approve(plan,plan.Pick.Unit).Ok,"Preisgrenze");
        halt=Reload(halt);halt.Cancel();
        Require(halt.Experience(intent.Actor) is {Interrupted:1,Sales:0}&&halt.Stock==3&&!halt.Busy,"Abbruch ohne Erlös");
        for(int j=0;j<18;j++){
            var decline=halt.Brain.Prepare(intent)!;
            Require(halt.Brain.Decline(decline).Ok&&!halt.Brain.Decline(decline).Ok,"Ablehnung genau einmal");
        }
        halt=Reload(halt);
        Require(halt.Experience(intent.Actor) is {Recent.Count:12,Refusals:18,Interrupted:1},"Lang- und Kurzzeit");
        var invalid=Reload(halt);invalid.S.Intelligence!.Policies["market"]=new((Assistance)99);Reject(invalid);
        invalid=Reload(halt);invalid.Experience(intent.Actor)!.Recent[0]=invalid.Experience(intent.Actor)!.Recent[1];Reject(invalid);
        invalid=Reload(halt);invalid.S.Intelligence!.Pending=invalid.Experience(intent.Actor)!.Recent[0];Reject(invalid);
        Require(halt.ForgetTalks(intent.Actor).Ok&&Reload(halt).Experience(intent.Actor)==null,"Selektives Vergessen");
        halt.ConfigureMind("market",new(Assistance.Off));
        Require(!halt.Brain.Prepare(intent)!.Available&&halt.CompareStand(intent.Site,"apple",1,1,false,0).Deals.Count>0,"Klassischer Handel");
        Console.WriteLine("OK BLOOM VALIDATION · Freigabegrenze, Regelwechsel, fremder Hof, Abbruch, Dublette, 18 Absagen, 12 Erinnerungen, Löschung und 3 defekte Zustände");
        var owner=Context().world;
        foreach(var m in BloomDirectory.List){
            foreach(var s in ActionDirectory.Standard.In(m.Id).Where(s=>s.Right==Authority.Read)){
                var ticket=owner.Brain.Prepare(new(s.Id,0))!;
                Require(ticket.Available&&ticket.State.Condition!=""&&!owner.Brain.Commit(ticket,ticket.Selected).Ok,"Auskunft "+m.Id);
                Require(!owner.Brain.Prepare(new(s.Id,2))!.Available,"Kein Privatwissen "+m.Id);
            }
        }
        Require(BloomDirectory.List.Select(m=>m.System).Distinct().Count()==45,"Systemabschnitte");
        owner.ConfigureMind("finance",new(Assistance.Analysis));
        var ev=new WorldEvent(Pulse.Delivered,2,1,1,10);
        owner.Brain.Publish(ev);owner.Brain.Publish(ev);
        Require(owner.Brain.Queued==1&&owner.Brain.ProcessNotices()==1&&owner.Brain.Notice("finance")!=null&&owner.Brain.Events.Count==1,"Zusammenführung");
        owner.Brain.Publish(ev with{Cause=11});Require(owner.Brain.Queued==0,"Intervall");
        Console.WriteLine($"OK MODULREGISTER · {BloomDirectory.Modules.Count} Bereiche, 45 Systeme, {ActionDirectory.Standard.Count} Adapter, Ereignissperre, Intervall und Leserechte");
    }
}
