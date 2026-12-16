using Bloom;
using Tal;

static class GardenAdviceTests
{
    internal static void Check(bool success,string what){
        if(!success)throw new InvalidOperationException("Sommermorgen · "+what);
    }
    internal static void Drain(Valley v){
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen");
    }

    static void OwnFarm(){
        var v=Valley.Create(263);
        var at=new Cell(0,0);
        Check(v.Order("hoe",at).Ok,"Beet");Drain(v);
        Check(v.Order("sow",at,"radish").Ok,"Saat");Drain(v);
        var b=v.F.Tiles.Single();
        v.ConfigureMind("botany",new(Assistance.Off));
        var advice=v.ConsultBed(b.Id,.7m)!;
        Check(advice.CanPour&&advice.LastCare.Contains("Aussaat")&&advice.Water.Draw>0&&
            v.Brain.Prepare(new("botany.bed",0,b.Id)) is {Available:false},"Manuell ohne KI");
        decimal total=v.S.Water.Total;
        Check(v.ConfirmPour(advice).Ok&&!v.ConfirmPour(advice).Ok,"Einmal bestätigen");
        Drain(v);
        Check(v.S.Water.Total==total+.7m&&v.S.Water.Can==advice.Water.CanAfter&&
            v.S.Water.Well==advice.Water.WellAfter&&b.Soil.Moisture==advice.Water.After,"Brunnen und Kanne");
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(copy.ConsultBed(b.Id)!.LastCare.Contains("0,7")&&copy.History(copy.F.Find(b.Id)!)!.Care?.Day==copy.F.Day,
            "Letzte Pflege gespeichert");
    }

    static async Task Rain(){
        var v=ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal"));
        int id=v.S.Sites.Single(b=>b.Kind=="glass").Id;
        var before=ValleyStore.Encode(v);
        var a=v.ConsultBed(id)!;
        Check(a.CanPour&&a.Crop=="tomato"&&a.Missing==3.5m&&a.Water.CanAfter==.5m&&
            a.Cause.Contains("Trockenstress")&&a.LastCare.Contains("vor 2 Tagen")&&a.Observation.Contains("25 %")&&
            a.Observation.Contains(Valley.Content.Weather[v.F.Weather]),"Beobachtung · "+a.LastCare);
        foreach(decimal d in new[]{-.1m,0,.01m,3.6m,decimal.MaxValue})
            Check(!v.ConsultBed(id,d)!.CanPour,"Ungültige Menge");
        Check(!v.ConfirmPour(a with{Dose=2}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau ohne Folgen");
        var old=ValleyStore.Decode(before);
        Check(!old.ConfirmPour(a).Ok,"Fremde Sitzung");
        var ask=new Intention("botany.bed",0,id);
        v.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose));
        var ticket=v.Brain.Prepare(ask)!;
        Check(ticket.Available&&!v.Brain.Commit(ticket,"water").Ok&&
            v.Brain.Prepare(ask with{Actor=1}) is {Available:false},"Keine Ausführung per Modell");
        var load=new MachineLoad(.11,4096,512,.1);
        var ep=new ModelEndpoint(true);
        var fake=new ReasoningTests.Echo{Wrong=true};
        var bad=await v.Brain.AskLocal(ticket,ep,load,service:new MindService(fake));
        Check(bad.Kind==ReplyKind.Invalid&&v.Player.Jobs.Count==0,"Ungültig · "+bad.Kind);
        fake.Wrong=false;fake.Pause=1300;
        var timeout=await v.Brain.AskLocal(ticket,ep with{Seconds=1},load,service:new MindService(fake));
        Check(timeout.Kind==ReplyKind.TimedOut&&v.ConsultBed(id)!.CanPour,"Zeitlimit");
        fake.Pause=5;
        var answer=await v.Brain.AskLocal(ticket,ep,load,service:new MindService(fake));
        Check(answer.FromModel&&v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.Busy,"Nur Empfehlung");
        v.S.Water.Can-=.1m;
        Check(!v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.ConfirmPour(a).Ok,"Veralteter Vorrat");
        v.S.Water.Can+=.1m;
        var bed=v.F.Find(id)!;
        bed.Soil.Moisture=96;
        Check(!v.ConfirmPour(a).Ok&&!v.ConsultBed(id)!.CanPour&&v.ConsultBed(id)!.Next.Contains("Nicht gießen")&&
            v.Brain.Prepare(ask)!.State.Options.All(x=>x.Id!="water"),"Bei Nässe kein Gießen");
    }
    static async Task Seats(){
        var v=Valley.Create(263);
        string wish="pflegeleichter Sitzplatz";
        var before=ValleyStore.Encode(v);
        var easy=v.SeatChoices(Valley.SeatingWish(wish));
        Check(easy.Count==3&&easy.First().Key=="plain"&&easy.All(x=>x.Walk.Count>0&&x.Block!="")&&
            !v.BuildSeat(easy[0]).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau gratis");
        v.F.Money=180;
        var ask=new Intention("creative.seat",0,Grade:(int)SeatWish.Evening);
        v.ConfigureMind("creative",new(Assistance.Decision));
        var ticket=v.Brain.Prepare(ask)!;
        Check(ticket.State.Native=="light"&&ticket.State.Options.Count==3,"Geprüfte Ideen");
        var answer=await v.Brain.AskLocal(ticket,new(true),new(.1,4096,512,.1),service:new MindService(new ReasoningTests.Echo()));
        Check(answer.FromModel&&v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,
            "Modell darf nur vorschlagen");
        var desired=v.SeatChoices(Valley.SeatingWish("kurzer Weg")).First();
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(!copy.BuildSeat(desired).Ok&&desired.Key=="paved","Sitzungsbindung");
        var first=desired.Parts[0];
        int count=v.S.Sites.Count;
        decimal cash=v.F.Money;
        v.F.Money-=.1m;
        Check(!v.BuildSeat(desired).Ok&&v.S.Sites.Count==count&&!v.Brain.ApplyAnswer(ticket,answer).Ok,"Geänderte Kasse");
        v.F.Money=cash;
        Check(v.BuildSeat(desired).Ok&&!v.BuildSeat(desired).Ok&&v.F.Money==cash-54&&
            v.At(first.Door) is {Pavers:true}&&v.S.Sites.Count==count+3,"Sitzplatz mit Zugang einmal bauen");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.By(first.Id)==first&&v.Map.Find(v.Home.Door,first.Door)!=null,"Freier Zugang nach Laden");
        var lamp=v.SeatChoices(SeatWish.Evening).First();
        Check(lamp.Price==62&&v.Checkout(v.QuoteBasket([new("lamp",1)])).Ok&&!v.BuildSeat(lamp).Ok&&
            v.CollectGoods().Ok,"Bezahlten Bausatz erst abholen");
        Drain(v);
        lamp=v.SeatChoices(SeatWish.Evening).First();
        Check(lamp.Lamps==1&&lamp.Price==48&&v.BuildSeat(lamp).Ok&&v.InStore("lamp")==0,"Material einmalig eingesetzt");
        var loaded=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(loaded.By(lamp.Parts[1].Id)?.Kind=="lamp","Hofleuchte nach Laden");
        Console.WriteLine("OK GESTALTUNG · KI-Auswahl, Rechte, Sitzung, Budget, freie Zugänge, Lampenbestand und Laden");
    }

    internal static async Task Run(){
        OwnFarm();await Rain();await Seats();
        Console.WriteLine("OK BEETRAT · eigener Hof und Schaugarten, Nachfüllen, Schutz vor Doppelbuchung, Pflege laden, Nässe, Modellfehler, Zeitlimit und veraltete Antwort");
    }
}
