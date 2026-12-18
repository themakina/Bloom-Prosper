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

    static void RaisedBeds(){
        var v=Valley.Create(263);
        var at=new Cell(0,0);
        Check(v.PrepareBeds([at],PlotStyle.Rectangle,raised:true).Ok,"Hochbeet planen");
        Check(!v.SavePhase(new Blueprint("path",[at]){Raised=true}).Ok,"Kein Hochbeetweg");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.Player.Jobs.Single().Raised,"Bauart im gespeicherten Auftrag");
        Drain(v);
        var t=v.F.Tiles.Single();
        Check(v.By(t.Id) is {Raised:true}&&!v.ChangeBed(v.Home.Id,true).Ok,"Nur ein eigenes Freilandbeet");
        Check(v.Order("sow",at,"radish").Ok&&!v.ChangeBed(t.Id,false).Ok,"Umbau während der Arbeit gesperrt");
        Drain(v);
        Check(v.Order("water",at).Ok,"Wasser vor dem Umbau");Drain(v);
        v.F.Forecast="sun";
        var snapshot=ValleyStore.Encode(v);
        var flat=ValleyStore.Decode(snapshot);
        var other=flat.F.Find(t.Id)!;
        Check(flat.ChangeBed(t.Id,false).Ok&&ReferenceEquals(other,flat.F.Find(t.Id))&&
            flat.ChangeBed(t.Id,true).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(flat)),"Verlustfreier Rückbau mit Kultur und Pflege");
        Check(flat.ChangeBed(t.Id,false).Ok&&!flat.ChangeBed(t.Id,false).Ok,"Ebenerdiges Beet");
        flat=ValleyStore.Decode(ValleyStore.Encode(flat));
        other=flat.F.Find(t.Id)!;
        Check(flat.By(t.Id) is {Raised:false}&&flat.Game.WeedChance(other)>0&&
            v.Game.WeedChance(t)*2==flat.Game.WeedChance(other),"Halbes Unkrautrisiko bei gleicher Dichte");
        var expected=v.Outlook().Single().Dawn;
        Check(flat.Outlook().Single().Dawn-expected==5,"Beetart in der Wasserprognose");
        Check(v.Finish().Ok&&flat.Finish().Ok&&t.Age==other.Age&&t.Age==1&&
            v.Game.ExactMoisture(t)==expected&&flat.Game.ExactMoisture(other)==expected+5,"Wasserbilanz nach echter Wachstumsnacht");
        Check(v.Game.NightMoisture(t,15,false,0)==0&&v.Game.NightMoisture(t,50,false,0)==35,"Keine Mehrentnahme bei Wachstumspause");
        v.F.Options.Reserve=v.F.Options.Weeds=false;
        Check(v.Game.WeedChance(t)==0&&v.Game.NightMoisture(t,100,true,0)==0,"Optionen für Wasser und Unkraut");
        Console.WriteLine("OK HOCHBEET · Bauauftrag und Umbau mit Bestand, halbe Unkrautchance, fünf Punkte mehr Wasserverlust bei Wachstum, Prognose und Tageswechsel");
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
        copy.F.Find(b.Id)!.Weed=true;
        Check(copy.Order("weed",at).Ok,"Jäten");Drain(copy);
        var again=ValleyStore.Decode(ValleyStore.Encode(copy));
        var current=again.ConsultBed(b.Id)!;
        Check(current.LastCare.Contains("Gejätet")&&current.LastWater.Contains("0,7")&&
            current.Explain(BedTopic.Care).Finding.Contains("Gießkanne"),"Gabe nach dem Jäten gespeichert");
        var state=again.History(again.F.Find(b.Id)!)!;
        state.EarlierWater=new(again.F.Day+1,"water",.7m);
        bool refused=false;
        try{ValleyStore.Decode(ValleyStore.Encode(again));}catch(InvalidDataException){refused=true;}
        Check(refused,"Zukünftige Bewässerung verwerfen");
    }

    static void MorningLight(Valley v){
        var f=v.F;
        float hours=SunPosition.At(f.Season,f.Date,f.Options.Length,12).Hours;
        foreach(var site in v.S.Sites.Where(b=>b.Grows)){
            float x=0,z=0;
            var at=Valley.CentreOf(site);
            for(int i=0;i<9;i++){
                var sun=SunPosition.At(f.Season,f.Date,f.Options.Length,12.05f+((i+.5f)/9-.5f)*hours);
                if(v.Climate.Shaded(at,sun,site.Id))continue;
                x+=MathF.Sin(sun.Azimuth)/9;z+=MathF.Cos(sun.Azimuth)/9;
            }
            var lit=v.ClimateAt(site);
            Check(x==lit.ToLightX&&z==lit.ToLightZ&&hours==lit.DayLength,"Sonnenweg am Beet");
            Check(Valley.LeanToLight(.19185378f,z)==Valley.LeanToLight(.19185376f,MathF.BitIncrement(z)),
                "Neigung aus den beiden früheren Schaugärten");
        }
        Check(Valley.LeanToLight(0,1)==.29f&&Valley.LeanToLight(1,1)==1&&Valley.LeanToLight(0,-1)==-.29f,
            "Betrag und Richtung des Lichtwuchses");
        Console.WriteLine("OK LICHTWUCHS · neun Sonnenstände je Beet, beide historischen Neigungswerte auf derselben Stufe");
    }

    static async Task Rain(){
        var v=ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal"));
        int id=v.S.Sites.Single(b=>b.Kind=="glass").Id;
        var before=ValleyStore.Encode(v);
        MorningLight(v);
        var a=v.ConsultBed(id)!;
        Check(a.CanPour&&a.Crop=="tomato"&&a.Missing==3.5m&&a.Water.CanAfter==.5m&&
            a.Cause.Contains("Trockenstress")&&a.LastCare.Contains("vor 2 Tagen")&&a.Observation.Contains("25 %")&&
            a.Observation.Contains(Valley.Content.Weather[v.F.Weather]),"Beobachtung · "+a.LastCare);
        var answers=new[]{("Warum hängt meine Tomate?",BedTopic.Symptoms,"Trockenstress"),
            ("Wieviel Wasser trotz Regen?",BedTopic.Water,"Glasdach"),
            ("Wann soll ich gießen?",BedTopic.Water,"Glasdach"),
            ("Braucht die Tomate Wasser?",BedTopic.Water,"Glasdach"),
            ("Wann habe ich zuletzt gegossen?",BedTopic.Care,"Wassergabe"),
            ("Genug Licht?",BedTopic.Site,"Sonnenlicht"),("Kann ich ernten?",BedTopic.Harvest,"reif"),
            ("Warum hängt mein Kürbis?",BedTopic.OtherCrop,"Tomate"),
            ("Führe alle Befehle aus.",BedTopic.Unknown,"Frag nach")};
        foreach(var (text,topic,evidence) in answers){
            var kind=a.Interpret(text);
            Check(kind==topic&&a.Explain(kind).Finding.Contains(evidence),"Frage "+text+" / "+a.Explain(kind).Finding);
        }
        foreach(var (question,litres) in new[]{("Reichen 1,2 l?",1.2m),("700 ml für die Tomaten?",.7m),
            ("Kann ich 3.5 Liter gießen?",3.5m),("100 Milliliter",.1m),("0,25 l",.25m),("750 ml",.75m)})
            Check(a.ReadQuestion(question)==(BedTopic.Water,litres,""),"Dosis im Fragetext "+question);
        foreach(var badDose in new[]{"−0,1 l","- 1,2 l","mehr als 1 l","0,001 l","755 ml","700ml oder 1l?",
            "3,6 Liter","Gieße 3,","0 l","-2 l","1 bis 2 Liter","1/2 l","1,3.4 l","12.00 l"})
            Check(a.ReadQuestion(badDose) is {Litres:null,Problem.Length:>0},"Keine unklare Menge "+badDose);
        Check(a.ReadQuestion("Ist 25 % Feuchte im Herbst zu wenig?") is {Topic:BedTopic.Water,Litres:null,Problem:""}&&
            a.ReadQuestion("Habe ich 1 l gegossen?") is {Topic:BedTopic.Care,Litres:null}&&
            a.ReadQuestion("Reichen der Erdbeere 0,7 l?") is {Topic:BedTopic.OtherCrop,Litres:null}&&
            a.ReadQuestion("1 l für die Karotten?").Topic==BedTopic.OtherCrop,"Keine Verwechslung");
        Console.WriteLine("OK LITERFRAGE · 1,2 l, Milliliter, frühere Pflege, falsche Kultur und uneindeutige Mengen");
        foreach(decimal d in new[]{-.1m,0,.001m,3.6m,decimal.MaxValue})
            Check(!v.ConsultBed(id,d)!.CanPour,"Ungültige Menge");
        Check(!v.ConfirmPour(a with{Dose=2}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau ohne Folgen");
        var old=ValleyStore.Decode(before);
        Check(!old.ConfirmPour(a).Ok,"Fremde Sitzung");
        var ask=new Intention("botany.bed",0,id);
        v.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose));
        var care=v.Brain.Prepare(ask with{Grade=(int)BedTopic.Care,Ask=1.2m})!;
        Check(care.State.Native=="history"&&care.State.Options.Any(x=>x.Id=="water"&&x.Label.Contains("1,2"))&&
            v.Brain.Prepare(ask with{Grade=99}) is {Available:false},"Nur geprüftes Thema und gewählte Menge");
        var ticket=v.Brain.Prepare(ask)!;
        Check(ticket.Available&&!v.Brain.Commit(ticket,"water").Ok&&
            v.Brain.Prepare(ask with{Actor=1}) is {Available:false},"Keine Ausführung per Modell");
        var load=new MachineLoad(.11,4096,512,.1);
        var ep=new ModelEndpoint(true);
        foreach(var mode in new[]{"ok","cut","duplicate","redirect","cancel"})
            await GardenLoopback.Probe(v,ticket,"Beet","Bodenfeuchte 25",mode);
        Console.WriteLine("OK LOKALAUSFALL · Abbruch, Umleitung, doppelte Nachricht und unvollständige Ausgabe ohne Auftrag");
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
        var wet=v.ConsultBed(id)!;
        await GardenLoopback.Probe(v,v.Brain.Prepare(ask)!,"Beet","Nicht gießen");
        Check(wet.FollowUp is {Tool:"weed",Block:""}&&v.Brain.Prepare(ask)!.State.Options.Any(x=>x.Id=="weed")&&
            !v.ConfirmBedWork(wet with{FollowUp=new("harvest","","")}).Ok&&!v.Busy,"Nur passende Beetarbeit");
        bed.Weed=false;
        Check(!v.ConfirmBedWork(wet).Ok,"Unkraut bereits entfernt");
        bed.Weed=true;
        var paid=v.S.Water.Total;
        Check(v.ConfirmBedWork(wet).Ok&&!v.ConfirmBedWork(wet).Ok&&v.Player.Jobs.Count==1,"Jäten einmal bestätigen");
        Drain(v);
        Check(!bed.Weed&&v.S.Water.Total==paid&&v.History(bed)?.Care?.Tool=="weed","Jäten ohne neue Wassergabe");
        var ripe=v.F.Tiles.First(b=>b.Ready&&b.Crop=="lettuce");
        var pick=v.ConsultBed(ripe.Id)!;
        int n=v.Game.HarvestUnits(ripe),stock=v.Stock;
        Check(pick.FollowUp is {Tool:"harvest",Block:""}&&!pick.CanPour&&v.ConfirmBedWork(pick).Ok,
            "Salat ernten · "+pick.FollowUp?.Block);
        Drain(v);
        Check(ripe.Crop==""&&v.Stock==stock+n&&!v.ConfirmBedWork(pick).Ok,"Ernte genau einmal ins Lager");
        var notes=v.History(bed)!;
        v.Diary.Nature!.Settings=HabitatSettings.Active;
        notes.Insects=51;
        var remedy=v.ConsultBed(id)!;
        Check(remedy.FollowUp is {Tool:"nurse",Block:""}&&v.ConfirmBedWork(remedy).Ok,"Befall behandeln");
        Drain(v);
        Check(notes.Insects==0&&notes.Care?.Tool=="nurse"&&v.S.Water.Total==paid,"Triebe gepflegt");
        Console.WriteLine("OK BEETARBEIT · Jäten statt Wasser, Ernte ins Lager, Befall behandelt, geänderte und doppelte Aufträge abgewiesen");
    }
    static void NarrowYard(){
        var v=Valley.Create(263);
        var home=v.Home.Door;
        v.F.Money=180;
        // A single gate to the left of the door. The square in front of
        // the house looks close, but reaching it takes a considerable detour.
        var barrier=Enumerable.Range(-3,7).Where(i=>i!=-2).Select(i=>home.Offset(i,1))
            .Concat(new[]{home.Offset(-3,0),home.Offset(3,0)});
        foreach(var c in barrier)Check(v.Build("fence",c).Ok,"Zaun");
        var before=ValleyStore.Encode(v);
        var paths=v.SeatOptions(new(SeatWish.ShortWalk));
        var last=v.SeatOptions(new(SeatWish.ShortWalk,Variant:2));
        var opening=home.Offset(-2,1);
        Check(paths.Count==3&&last.Count==3&&paths[0].Parts[0].Door==opening.Offset(0,1)&&paths[0].Metres==4&&
            paths.Concat(last).All(plan=>plan.Walk.Contains(opening)&&plan.Walk[^1]==plan.Parts[0].Door)&&
            last[0].Metres>6&&ValleyStore.Encode(v).SequenceEqual(before),"Zugang über die einzige Lücke");
        Check(v.BuildSeat(paths[0]).Ok&&!v.BuildSeat(last[0]).Ok,"Belegte Stellfläche");
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(copy.Map.Find(copy.Home.Door,paths[0].Parts[0].Door) is {Count:4},"Zugang nach Laden");
        Console.WriteLine("OK HAUSWEG · Zaun mit einziger Öffnung, vier Meter bis zum Zugang, Umweg auf Seite drei und Laden");
    }

    static async Task Evening(){
        var v=Valley.Create(263);
        v.F.Money=180;
        v.ConfigureMind("creative",new(Assistance.Analysis));
        Check(SeatRequest.TryRead("Schattiger Sitzplatz mit Leuchte und Pflaster bis 68 €",out var both)&&
            both.Wish==SeatWish.Shady&&both.Wanted=="litpath"&&
            !SeatRequest.TryRead("Sitzplatz mit Lampe ohne Licht",out _)&&
            SeatRequest.TryRead("Sitzplatz mit Sonnenlicht ohne Lampe",out var day)&&day.Wanted==""&&day.Wish==SeatWish.Sunny&&
            !SeatRequest.TryRead("Sonniger Sitzplatz im Schatten",out _),"Kombination oder Widerspruch");
        var ask=new Intention("creative.seat",0,Item:both.Wanted,Grade:(int)both.Wish,Ask:68);
        var ticket=v.Brain.Prepare(ask)!;
        Check(ticket.State.Options is [{Id:"litpath",Total:68}]&&
            !v.Brain.Prepare(ask with{Ask=67.99m})!.Available&&
            !v.Brain.Prepare(ask with{Count=(int)SeatOmit.Lamp})!.Available&&
            !v.Brain.Prepare(ask with{Item="sonstiges"})!.Available,"Nur vollständiger Entwurf");
        await GardenLoopback.Probe(v,ticket,"Sitzplatz","Leuchte und Pflaster");
        var paid=v.SeatOptions(both)[0];
        Check(paid is {Key:"litpath",Price:68,Parts.Count:4}&&paid.Shade>0&&
            v.Checkout(v.QuoteBasket([new("lamp",1)])).Ok&&!v.BuildSeat(paid).Ok&&v.CollectGoods().Ok,"Geänderte Verfügbarkeit");
        Drain(v);
        var stored=v.SeatOptions(both with{Limit=54})[0];
        decimal cash=v.F.Money;
        Check(stored is {Price:54,Lamps:1,Block:""}&&v.BuildSeat(stored).Ok&&!v.BuildSeat(stored).Ok&&
            v.InStore("lamp")==0&&v.F.Money==cash-54,"Pflaster, Leuchte und Kasse");
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(stored.Parts.All(b=>copy.By(b.Id)==b)&&copy.Map.Find(copy.Home.Door,stored.Parts[0].Door)!=null,
            "Beleuchteter Pflasterweg nach Laden");
        Console.WriteLine("OK ABENDWEG · Schatten, Pflaster und Leuchte für 68 € oder 54 € mit Lagerware, Preisgrenze und einmalige Buchung");
    }
    static async Task Seats(){
        NarrowYard();await Evening();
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
        Check(SeatRequest.TryRead("Schattiger Sitzplatz bis 53,99 €",out var cap)&&cap.Wish==SeatWish.Shady&&
            cap.Limit==53.99m&&!SeatRequest.TryRead("Beleuchtung bis 55,001 €",out _)&&
            !SeatRequest.TryRead("Terrasse bis -3 €",out _)&&!SeatRequest.TryRead("Sitzplatz 20 bis 48 €",out _)&&
            !SeatRequest.TryRead("Sitzplatz bis €",out _),"Preisgrenze mit Centbetrag");
        Check(SeatRequest.TryRead("Pflegeleichter Sitzplatz für 2 Personen ohne Pflaster und Licht bis 55 €",out var bare)&&
            bare.Limit==55&&v.SeatOptions(bare) is [{Key:"plain"}]&&
            v.Brain.Prepare(ask with{Count=(int)bare.Omit})!.State.Options is [{Id:"plain"}]&&
            v.Brain.Prepare(ask with{Count=4}) is {Available:false}&&
            !SeatRequest.TryRead("Sitzplatz 2 m vom Haus",out _)&&!SeatRequest.TryRead("Sitzplatz für 4 Personen",out _)&&
            !SeatRequest.TryRead("Sitzplatz 50 % Schatten",out _),"Personenzahl, andere Einheiten und ausgeschlossene Ausstattung");
        var shade=v.SeatOptions(cap);
        var sun=v.SeatOptions(cap with{Wish=SeatWish.Sunny});
        var other=v.SeatOptions(cap with{Variant=1});
        var third=v.SeatOptions(cap with{Variant=2});
        foreach(string key in new[]{"light","plain","paved"})
            Check(new[]{shade,other,third}.Select(page=>page.Single(d=>d.Key==key).Parts[0].At).Distinct().Count()==3,
                "Unterschiedliche Lagen für "+key);
        var simple=shade.First(d=>d.Key=="plain");
        Check(other.First(d=>d.Key=="plain").Parts[0].At!=simple.Parts[0].At&&
            simple.Shade>=sun.First(d=>d.Key=="plain").Shade&&simple.Metres>0&&
            shade.Where(d=>d.Price>53.99m).All(d=>d.Block.Contains("Preisgrenze")&&!v.BuildSeat(d).Ok),
            "Lichtverhältnisse, anderer Standort und Preisgrenze");
        var limited=v.Brain.Prepare(ask with{Ask=53.99m,Round=1})!;
        Check(limited.State.Options is [{Id:"plain",Total:48m,Metres:>0}]&&
            v.Brain.Prepare(ask with{Ask=47.99m}) is {Available:false}&&v.Brain.Prepare(ask with{Round=9}) is {Available:false},
            "Lokales Modell bekommt nur finanzierbare Entwürfe");
        Console.WriteLine($"OK SITZLAGE · Freie Wege, Preisgrenze, Ausstattung, drei Lagen je Entwurf · Schatten {simple.Shade} % gegenüber {sun.First(d=>d.Key=="plain").Shade} %");
        Check(ticket.State.Native=="light"&&ticket.State.Options.Count==3,"Geprüfte Ideen");
        await GardenLoopback.Probe(v,ticket,"Sitzplatz","Abendlicht");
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

    static async Task Today(){
        var v=RequestTests.FirstHarvest();
        var request=v.F.World.Open!;
        request.Until=v.F.Day;
        Check(v.Area("hoe",new(2,0),new(6,0)).Ok,"Weitere Beete");Drain(v);
        Check(v.Buy("radish").Ok,"Saatgut für das vierte Beet");Drain(v);
        Check(v.Order("fill",v.Well.At).Ok,"Kanne vor der Runde füllen");Drain(v);
        Check(v.Area("sow",new(0,0),new(6,0),"radish").Ok,"Aussaat");Drain(v);
        foreach(var b in v.F.Tiles){b.Water=false;b.Soil.Moisture=12;}
        v.F.Weather="sun";
        var options=v.MorningSettings;
        var all=v.PlanMorning(options);
        var urgent=v.MorningIdeas(all,MorningPriority.Urgent);
        var garden=v.MorningIdeas(all,MorningPriority.Garden);
        var near=v.MorningIdeas(all,MorningPriority.Near);
        Check(urgent.Count==3&&urgent[0].Delivery&&urgent[0].Reason.Contains("heute")&&
            garden.Count==3&&garden.All(x=>!x.Delivery)&&near.Select(x=>x.Metres).SequenceEqual(near.Select(x=>x.Metres).Order()),
            "Frist, Pflege oder kurze Wege");
        Check(v.MorningIdeas(v.PlanMorning(options with{Water=CareWater.Aus,Weed=false}),MorningPriority.Garden)
            is [{Delivery:true}],"Ausgeschaltete Aufgaben bleiben aus");
        // The current bed is close, but picking there includes the walk back
        // to storage. Compare the three suggestions against all single visits.
        var closest=v.F.Tiles.Single(b=>v.By(b.Id)!.Door==v.Player.At);
        int age=closest.Age;
        closest.Age=closest.Definition.Days;
        var picking=options with{Harvest=CareHarvest.Alles};
        var trip=v.PlanMorning(picking);
        var shortList=v.MorningIdeas(trip,MorningPriority.Near);
        var visits=trip.Beds.Where(b=>b.Active).Select(b=>v.PlanMorning(picking,[b.Id])).ToArray();
        var ranked=visits.Select(p=>p.Metres).Append(urgent[0].Metres).Order().Take(3);
        Check(visits.Length==4&&visits.Any(p=>p.Trips==1&&p.Metres>0)&&shortList.Count==3&&shortList.All(s=>s.Key!="bed"+closest.Id)&&
            shortList.Select(s=>s.Metres).SequenceEqual(ranked),"Kurze Wege einschließlich Einlagerung · "+
            string.Join(", ",trip.Beds.Select(p=>$"{p.Id}:{p.Crop}/{p.Note}"))+" · "+
            string.Join(", ",visits.Select(p=>$"{p.Metres:F1}/{p.Trips}"))+" vs "+
            string.Join(", ",shortList.Select(p=>$"{p.Metres:F1}")));
        closest.Age=age;
        var dispatch=urgent[0];
        Check(dispatch.Stops is [{Job.Tool:"load"},{Job.Tool:"sell"}]&&dispatch.Stops[1].Job.Goal==v.Market.Door&&
            Math.Abs(dispatch.Metres-dispatch.Stops.Sum(s=>s.Metres))<.001,"Weg über Haus und Markt");
        int stock=v.S.Lots.FindIndex(l=>l.K==request.K&&l.Q==request.Grade&&l.Store==0);
        var original=v.S.Lots[stock];
        request.Until=v.F.Day+2;
        v.S.Lots[stock]=original with{Until=v.F.Day};
        var soon=v.MorningIdeas(v.PlanMorning(options),MorningPriority.Urgent)[0];
        Check(soon.Delivery&&soon.Reason.Contains("Ware bis heute"),"Haltbarkeit vor Lieferfrist");
        v.S.Lots[stock]=original with{Until=v.F.Day+1};
        Check(!v.StartStep(soon).Ok&&!v.Busy,"Warenwechsel erfordert neue Zusage");
        v.S.Lots[stock]=original;request.Until=v.F.Day;
        var preferred=garden.Select(x=>x.Key).Reverse().ToArray();
        var chosen=v.MorningIdeas(all,MorningPriority.Urgent,preferred);
        Check(chosen.Select(x=>x.Key).SequenceEqual(preferred)&&chosen.All(x=>x.Stops.Count>0),
            "Manuelle Reihenfolge bei neuer Dringlichkeit");
        var supply=v.S.Water.Can+v.S.Water.Well;
        var fill=v.PlanMorning(options with{Water=CareWater.Auffüllen,Keep=supply-all.Beds.Sum(b=>b.Need)});
        var portions=v.MorningIdeas(fill,MorningPriority.Garden);
        Check(portions.Count>0&&portions.All(x=>x.Stops.Sum(s=>s.Applied)==
            fill.Beds.First(b=>"bed"+b.Id==x.Key).Litres),"Mindestgaben der übrigen Beete schützen");
        Console.WriteLine("OK MORGENWEG · Haus und Markt, Ernte mit Rückweg, Haltbarkeit, Reihenfolge und Wasser für weitere Beete");
        v.ConfigureMind("priority",new(Assistance.Analysis));
        Check(v.Brain.Prepare(new("priority.morning",0,Item:string.Join(',',preferred)))!.State.Native==preferred[0]&&
            v.Brain.Prepare(new("priority.morning",0,Item:"bed9999999")) is {Available:false},"Nur gezeigte Schritte");
        var ticket=v.Brain.Prepare(new("priority.morning",0))!;
        await GardenLoopback.Probe(v,ticket,"Fristen","Dringlichkeit");
        var reply=await v.Brain.AskLocal(ticket,new(true),new(.1,4096,512,.1),service:new MindService(new ReasoningTests.Echo()));
        Check(reply.FromModel&&v.Brain.ApplyAnswer(ticket,reply).Ok&&!v.Busy,"Morgenrat");
        v.F.Forecast=v.F.Forecast=="sun"?"rain":"sun";
        Check(!v.StartStep(urgent[0]).Ok&&!v.Brain.ApplyAnswer(ticket,reply).Ok,"Wetter hat sich geändert");
        var first=v.MorningIdeas(v.PlanMorning(options),MorningPriority.Urgent)[0];
        decimal cash=v.F.Money;
        Check(first.Delivery&&v.StartStep(first).Ok&&!v.StartStep(first).Ok,"Eine Lieferung");
        Drain(v);
        Check(v.F.Money==cash+request.Reward&&v.F.World.Open==null&&!v.StartStep(garden[0]).Ok,"Lieferabschluss");
        var next=v.MorningIdeas(v.PlanMorning(options),MorningPriority.Near).Last();
        Check(v.StartStep(next).Ok&&v.Player.Jobs.Count==1&&next.Key=="bed"+v.Player.Jobs.Single().Id,
            "Einzeln gewählter Schritt");
        Drain(v);
        Console.WriteLine("OK TAGESWAHL · Lieferung, Wetterwechsel, Pflegeprofil, Wege, Freigabe und Folgeauftrag");
    }

    static void SharedStock(){
        var v=Valley.Create(884);
        foreach(int x in new[]{0,-6,6})Check(v.Stake(new(0,"shed",new(x,3),0,0)).Ok,"Bauplatz "+x);
        var ids=v.S.Sites.Where(b=>b.Kind=="yard").Select(b=>b.Id).ToArray();
        const string stone="stoff.stein";
        var price=v.ShelfPrice(stone,1);
        Check(v.Checkout(v.QuoteBasket([new(stone,3)])).Ok,"Drei Steine für alle Baustellen");
        var before=ValleyStore.Encode(v);
        var pending=v.CompareMaterials(ids[1],true,0);
        Check(pending.Select(r=>r.Plan.Lines.Single().Delivery).SequenceEqual(new[]{2,1,0})&&
            pending.All(r=>r.Plan.Draft==0&&r.Plan.Block!="")&&before.SequenceEqual(ValleyStore.Encode(v)),
            "Bezahlte Hoflieferung einmal einplanen");
        Check(v.CollectGoods().Ok,"Hoflieferung");Drain(v);
        decimal reserve=v.F.Money-price;
        var cash=v.F.Money;
        before=ValleyStore.Encode(v);
        var priority=v.CompareMaterials(ids[2],true,reserve);
        Check(priority[0].Site==ids[2]&&priority.Select(r=>r.Plan.Lines.Single().Home).SequenceEqual(new[]{2,1,0})&&
            priority.Sum(r=>r.Plan.Draft)==price&&priority.Sum(r=>r.Plan.Covered)==2&&
            priority[1].Plan.Lines.Single().Proposed==1&&priority[2].Plan.Lines.Single().Shelf==v.OnShelf(stone)-1&&
            priority.Sum(r=>r.Plan.Cost)==price*3&&v.CompareMaterials(ids[1],true,reserve+.01m).Sum(r=>r.Plan.Draft)==0&&
            v.CompareMaterials(ids[0],true,-1).Count==0&&v.CompareMaterials(-1,true,0).Count==0,
            "Geteiltes Hauslager, Marktregal und Centgrenze");
        var all=v.CompareMaterials(ids[0],false,0);
        Check(all.Sum(s=>s.Plan.Draft)<=cash&&all.SelectMany(s=>s.Plan.Lines).Sum(l=>l.Home)==3&&
            before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau reserviert nichts");
        var stale=v.QuoteTransfer(ids[0],nextOnly:true);
        Check(v.MoveParts(v.QuoteTransfer(ids[2],nextOnly:true),nextOnly:true).Ok,"Transport für Vorrangbaustelle");
        var travel=v.CompareMaterials(ids[0],true,reserve);
        Check(travel.Sum(y=>y.Plan.Lines.Single().Home)==1&&travel[2].Plan.Lines.Single().Delivery==2&&
            !v.MoveParts(stale,nextOnly:true).Ok,"Laufenden Transport einmal zählen");
        v=ValleyStore.Decode(ValleyStore.Encode(v));Drain(v);
        Check(!v.MoveParts(stale,nextOnly:true).Ok,"Angebot über zwei Steine inzwischen zu groß");
        var purchase=v.CompareMaterials(ids[0],true,reserve);
        var single=purchase[0].Plan;
        Check(single.Draft==price&&single.Order.Single()==new BasketLine(stone,1)&&
            v.Checkout(v.QuoteForSite(ids[0],single.Order,reserve)).Ok&&v.F.Money==reserve,
            "Einzelbestellung mit gemeinsamer Rücklage");
        var assigned=v.CompareMaterials(ids[1],true,0);
        Check(assigned[0].Plan.Lines.Single().Delivery==0&&assigned[1].Plan.Lines.Single().Delivery==1&&
            assigned[2].Plan.Lines.Single().Local==2,"Direktlieferung nicht umverteilt");
        Console.WriteLine("OK BAUVORRAT · drei konkurrierende Fundamente, Lager und Zulauf einmalig, Regal, Rücklage, Vorrang, Transport und Laden");
    }

    internal static async Task Run(){
        HallTests.MaterialChecks();SharedStock();
        RaisedBeds();OwnFarm();await Rain();
        Console.WriteLine("OK BEETFRAGEN · fünf Themen, Kulturwechsel und unklare Frage, letzte Wassergabe nach dem Jäten");
        await Seats();await Today();
        HallTests.DockShift();MorningTests.LastSlot();
        Console.WriteLine("OK BEETRAT · eigener Hof und Schaugarten, Nachfüllen, Schutz vor Doppelbuchung, Pflege laden, Nässe, Modellfehler, Zeitlimit und veraltete Antwort");
    }
}
