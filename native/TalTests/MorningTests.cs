using Bloom;
using Tal;
using System.Diagnostics;

static class MorningTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Morgenrunde · "+detail);
    }
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Drain(Valley v){
        for(int i=0;i<30000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static Valley Sow(int count=3){
        var v=Valley.Create(263);
        for(int i=0;i<count;i++)Accept(v.Order("hoe",new(2*i,0)));
        Drain(v);
        foreach(var b in v.F.Tiles)Accept(v.Order("sow",v.By(b.Id)!.At,"radish"));
        Drain(v);
        return v;
    }
    static void ExactWater(){
        var v=Sow();
        var beds=v.F.Tiles;
        beds[0].Soil.Moisture=3;beds[1].Soil.Moisture=16;beds[2].Soil.Moisture=34;
        var settings=new CareSettings(Keep:68);
        var before=ValleyStore.Encode(v);
        var p=v.PlanMorning(settings);
        Check(p.Block==""&&p.Water==4m&&p.Supply==72&&p.Refill==1&&p.Stops.Count==2&&
            p.Beds.Select(b=>b.Litres).SequenceEqual(new[]{0m,2.9m,1.1m}),"Wasserverteilung 2,9 + 1,1 l");
        Check(!v.StartMorning(v.PlanMorning(settings with{Keep=72})).Ok&&
            !v.SaveMorningSettings(settings with{Keep=.001m}).Ok&&
            !v.StartMorning(v.PlanMorning(settings,[beds[0].Id,-1])).Ok&&
            !v.StartMorning(Reload(v).PlanMorning(settings)).Ok&&
            before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, fremde Welt oder Ablehnung schreibt Daten");
        Accept(v.SaveMorningSettings(settings));
        v=Reload(v);
        Check(v.MorningSettings==settings&&!v.Busy,"Profil enthält Arbeit");
        p=v.PlanMorning(v.MorningSettings);
        double walked=v.Player.Metres;
        Accept(v.StartMorning(p));
        Check(!v.StartMorning(p).Ok&&!v.PlanMorning(settings).Stops.Any(),"zweiter Start");
        v.Advance(.15);v=Reload(v);Drain(v);
        Check(v.S.Water.Total==4&&v.S.Water.Can+v.S.Water.Well==68&&
            v.F.Tiles.Select(t=>t.Soil.Moisture).SequenceEqual(new[]{3,45,45})&&
            Math.Abs(v.Player.Metres-walked-p.Metres)<1e-5,"Wassersaldo oder Restweg");
        var extra=v.PlanMorning(new(CareWater.Auffüllen,Keep:62.6m));
        Check(extra.Water==5.4m&&extra.Beds[0].Litres==5.4m,"Teilreserve");
        Accept(v.StartMorning(extra));Drain(v);
        Check(v.F.Tiles[0].Soil.Moisture==57&&v.S.Water.Total==9.4m,"Zehntelliter");
        var bad=Reload(v);bad.Diary.Morning=new((CareWater)54);
        try{ValleyStore.Encode(bad);Check(false,"ungültiges Profil gespeichert");}catch(InvalidDataException){}
        Console.WriteLine("OK MORGEN Wasser · 4,0 l für zwei Beete, 68 l Rest, Teileinsatz 5,4 l, Profil, Weg und Neuladen");
    }
    static void StaleRound(){
        var start=ValleyStore.Encode(Sow());
        void Reject(string reason,Action<Valley> change){
            var v=ValleyStore.Decode(start);
            var settings=new CareSettings();
            var plan=v.PlanMorning(settings);
            Check(plan.Block==""&&plan.Water>0&&plan.Stops.Count>1,"Ausgangsrunde");
            double time=v.F.Minutes;
            change(v);
            var before=ValleyStore.Encode(v);
            Check(v.F.Minutes==time&&!v.Busy,"Prüfung ohne Zeitfortschritt oder Fremdauftrag");
            for(int i=0;i<2;i++)
                Check(!v.StartMorning(plan).Ok&&!v.Busy&&v.Player.Jobs.Count==0&&
                    ValleyStore.Encode(v).SequenceEqual(before),"Veraltete Runde bucht Arbeit · "+reason);
            var fresh=v.PlanMorning(settings);
            decimal water=v.S.Water.Total;
            Accept(v.StartMorning(fresh));Drain(v);
            Check(Reload(v).S.Water.Total==water+fresh.Water,"Neue Runde · "+reason);
        }
        Reject("Wegenetz",v=>Accept(v.Build("path",new(0,3))));
        Reject("Brunnen",v=>v.S.Water.Well-=1);
        Reject("Lagerplatz",v=>{
            v.F.Bag["apple"][1]++;
            v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));
        });
        Console.WriteLine("OK MORGEN Bestätigung · Weg, Wasser und Lager getrennt geändert, je zwei Ablehnungen ohne Buchung und neue Runde");
    }

    internal static void LastSlot(){
        var v=Sow(2);
        for(int i=0;i<6&&v.F.Tiles.Any(b=>!b.Ready);i++){
            foreach(var b in v.F.Tiles.Where(b=>!v.Game.Wet(b)&&!b.Ready))
                Accept(v.Order("water",v.By(b.Id)!.At));
            Drain(v);Accept(v.Finish());
        }
        Check(v.F.Tiles.All(t=>t.Ready&&v.Game.HarvestUnits(t)==1),"Zwei einzelne erntereife Radieschen");
        // Use the ordinary two stores. Produce in the basket occupies a slot
        // immediately, whereas a paid bag of compost never uses a produce slot.
        int n=v.Capacity-v.Stock-1,bag=v.F.Free(true);
        v.F.Bag["apple"][1]+=bag;v.F.House["apple"][1]+=n-bag;
        for(int i=0;i<n;i++)v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));
        v=Reload(v);
        int stock=v.InStore("compost");
        Accept(v.Hire());Accept(v.Checkout(v.QuoteBasket([new("compost",1)])));
        Accept(v.CollectGoods(staff:true));
        var settings=new CareSettings(Harvest:CareHarvest.Alles);
        var plan=v.PlanMorning(settings);
        var ideas=v.MorningIdeas(plan,MorningPriority.Garden);
        Check(v.Helper.Jobs.Count==2&&plan.Space==1&&plan.Harvest==1&&ideas.Count==1,"Letzter Lagerplatz");
        Accept(v.StartStep(ideas[0]));
        for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.0125);
        Check(v.InHand==1&&v.Stock==v.Capacity&&v.Player.Jobs.First().Tool=="deliver","Letzte Lieferung im Korb");
        v=Reload(v);
        var frozen=ValleyStore.Encode(v);
        Check(!v.StartStep(ideas[0]).Ok&&!v.StartMorning(plan).Ok&&frozen.SequenceEqual(ValleyStore.Encode(v)),
            "Keine weitere Annahme mit voller Rückladung");
        Drain(v);v=Reload(v);
        Check(v.InHand==0&&v.InStore("compost")==stock+1&&v.PendingPurchase==null&&v.Stock==v.Capacity&&
            v.F.Tiles.Count(b=>b.Ready)==1&&v.PlanMorning(settings).Harvest==0,"Ware und Ernte am Ziel");
        Console.WriteLine("OK LAGERFACH · letzter Ernteplatz neben Miras Lieferung, Rückweg geladen, zweites Beet bleibt stehen");
    }

    static void Preferences(){
        var v=Sow();var beds=v.F.Tiles;
        var first=beds[0];var second=beds[1];
        first.Weed=true;first.Soil.N=0;
        v.F.Items["compost"]=1;
        var settings=new CareSettings(Compost:CareCompost.Mangel);
        var q=v.PlanMorning(settings,skip:[second.Id]);
        Check(q.Water==9&&q.Compost==1&&q.Beds[0].Weed&&q.Stops.Count==4,"Mischrunde");
        v.F.Items["compost"]=0;
        var original=ValleyStore.Encode(v);
        Check(!v.StartMorning(q).Ok&&original.SequenceEqual(ValleyStore.Encode(v)),"veralteter Vorrat");
        v.F.Items["compost"]=1;
        Accept(v.StartMorning(q));
        for(int i=0;i<2000&&v.S.Water.Total==0;i++)v.Advance(.05);
        v.Cancel();v.Advance(1);v=Reload(v);
        Check(v.F.Items["compost"]==1&&v.S.Water.Total==4.5m&&v.F.Tiles[0].Weed,"Teilarbeit bei Abbruch");
        var only=v.PlanMorning(settings,[first.Id,first.Id]);
        Check(only.Compost==1&&only.Water==0&&only.Stops.Count==2,"fehlende Pflege");
        Accept(v.StartMorning(only));Drain(v);
        Check(!v.F.Tiles[0].Weed&&v.F.Tiles[0].Feed&&v.F.Tiles[0].Soil.N==40&&
            v.F.Items["compost"]==0&&v.F.Tiles[1].Soil.Moisture==0,"Kompost und Handarbeit");
        Accept(v.BeginTrial(second.Id,beds[2].Id,TrialQuestion.Irrigation));
        Check(v.PlanMorning(settings).Stops.Count==0&&v.PlanMorning(settings with{IncludeTrials=true}).Water==9,"Versuchsschutz");
        v.F.Forecast="rain";Accept(v.Finish());
        Check(v.PlanMorning(settings with{IncludeTrials=true}).Water==0,"Regen ignoriert");
        Console.WriteLine("OK MORGEN Pflege · Teilfläche, Unkraut, Nährstoffmangel, Abbruch, Versuchsschutz, Regen und Ablehnung ohne Buchung");
    }
    static void Market(){
        var v=Valley.Create(263);
        Accept(v.Checkout(v.QuoteBasket([new("pea",1),new("compost",1)])));
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.F.Money==18.50m&&v.FreeSeed("pea")==1,"Einkauf");
        v.StudyCourse("morning");
        Accept(v.Order("hoe",new(0,0)));Drain(v);
        Accept(v.Order("sow",new(0,0),"pea"));Drain(v);
        Check(v.CheckLesson(),"Saat fehlt");
        var settings=new CareSettings(Compost:CareCompost.Alle,Harvest:CareHarvest.HülsenSchonen);
        int days=0;
        while(!v.F.Tiles[0].Ready&&days++<16){
            var plan=v.PlanMorning(settings);
            if(plan.Stops.Count>0){Accept(v.StartMorning(plan));Drain(v);}
            if(days==1)Check(v.CheckLesson(),"Startbeleg");
            v.F.Forecast="sun";
            Accept(v.StartRest(v.F.Day+1,390));v=Reload(v);v.Advance(2000/Valley.ClockRate);
            Check(v.F.Minutes==390&&!v.Resting,"Weckzeit");
        }
        Check(v.F.Tiles[0].Ready&&v.CheckLesson()&&v.PlanMorning(settings).Harvest==0,"Hülsen schützen");
        var seed=Reload(v);
        for(int n=0;n<2;n++)Accept(seed.Finish());
        Accept(seed.Order("save_seed",new(0,0)));Drain(seed);
        Check(seed.FreeSeed("pea")==2&&seed.SeedLines("pea").Single().Seeds==2&&seed.Stock==0,"Saat und Ware gleichzeitig");
        var pick=v.PlanMorning(settings with{Harvest=CareHarvest.Alles});
        Check(pick.Trips>0&&pick.Harvest>0&&v.Stock==0,"Rückweg");
        Accept(v.StartMorning(pick));
        for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.05);
        Check(v.InHand==pick.Harvest&&!v.CheckLesson(),"Ware zu früh verfügbar");
        v=Reload(v);Drain(v);
        Check(v.CheckLesson()&&v.Stock==pick.Harvest&&v.F.Money==18.5m,"Hauslager");
        var sales=v.CompareSales(new(0,Valley.Village,v.LoadLimit));
        var deal=sales.Options.First(d=>d.CounterSale!=null);
        Accept(v.TakeSale(deal));
        Check(!v.TakeSale(deal).Ok&&v.F.Money==18.50m,"vorzeitige Zahlung");
        v.Advance(.3);v=Reload(v);Drain(v);
        Check(v.F.Money==18.50m+deal.Value&&v.Stock==0&&v.CheckLesson()&&v.Lesson==null,"Verkauf oder Lernweg");
        Check(Reload(v).F.Money==v.F.Money,"Umsatz nach Laden");
        Console.WriteLine($"OK MORGEN Weg · 32,00 € → 18,50 € → {Euro.Show(v.F.Money)}, Erbse nach {days} Nächten, alternativ eigene Saat, Einzelzahlung");
    }
    public static void Run(){
        ExactWater();StaleRound();Preferences();Market();
    }
}
