using Tal;
using Bloom;

static class ClockTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Zeit · "+detail);}
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    // Simulated seconds for a span of game minutes. The probes count in game time, independent of the day length.
    static double Sec(double minutes)=>minutes/Valley.ClockRate;
    static void Work(Valley v,Result r){
        Do(r);
        for(int i=0;i<2000&&v.Busy;i++)v.Advance(.1);
        Check(!v.Busy,"Arbeit unvollständig");
    }
    static void Invalid(Valley v,Action<Valley> damage){
        var copy=Reload(v);damage(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("Ungültige Weckzeit oder Körperwerte gespeichert");
    }
    static Valley Harvest()=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));
    static void TradeAtMidnight(bool staff){
        var v=Harvest();
        if(staff)Do(v.Hire());
        decimal before=v.F.Money;
        v.F.Minutes=1439;
        var item=v.S.Lots.Single();
        var offer=v.Offer(v.Market.Id,item.K,item.Q,1,staff)!;
        Do(v.Ship(offer));v.Advance(Sec(1));
        Check(v.F.Minutes==0&&v.Selling&&v.F.Money==before&&!v.Shift,"Wechsel im Marktauftrag");
        v=Reload(v);
        Check(!staff||!v.Hire().Ok,"Keine Überschreibung der laufenden Schicht");
        v.Advance(Sec(200));v=Reload(v);
        Check(!v.Selling&&v.F.Money==before+offer.Price&&v.F.Log.Gain==offer.Price&&v.Stock==0&&v.S.Trips==0,"Preis und Kasse über Mitternacht");
    }
    public static void Run(){
        var v=Valley.Create(263);
        v.F.Minutes=1439;
        v.Advance(Sec(.9));
        Check(v.F.Day==1&&v.F.Minutes<1440,"Vor Mitternacht");
        v=Reload(v);v.Advance(Sec(.1));
        Check(v.F.Day==2&&v.F.Minutes==0&&v.F.Reports.Count==1,"23:59 auf 00:00");
        v.Advance(Sec(2881.5));v=Reload(v);
        Check(v.F.Day==4&&Math.Abs(v.F.Minutes-1.5)<.00001&&v.F.Reports.Count==3,"Mehrere Tagesgrenzen und Übertrag");
        Check(!v.StartRest(4,0).Ok&&!v.StartRest(5,1440).Ok&&!v.StartRest(6,0).Ok&&!v.StartRest(4,1).Ok,"Weckzeitgrenzen");
        var snap=ValleyStore.Encode(v);
        var nap=v.PlanRest(4,90)!;
        Check(nap.Walk==0&&snap.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");
        Do(v.StartRest(4,90));v.Advance(Sec(800));
        Check(v.F.Day==4&&v.F.Minutes==90&&v.F.Reports.Count==3&&v.S.Body.Fatigue<100,"Mittagsruhe ohne Wachstum");
        v=Valley.Create(263,"Karl",true);
        v.Advance(Sec(540)); // 16:00
        var before=v.S.Body;
        var plan=v.PlanRest(2,395)!;
        Do(v.StartRest(2,395));
        Check(!v.Finish().Ok&&!v.Order("hoe",new(0,0)).Ok&&!v.Refresh("meal").Ok,"Keine Doppelarbeit");
        Invalid(v,x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{WakeDay=3});
        Invalid(v,x=>x.S.Body=new(120,12,25));
        v.Advance(Sec(480));v=Reload(v);
        Check(v.F.Minutes==0&&v.Sleeping&&v.F.Day==2&&v.F.Reports.Count==1,"Gespeicherte Nacht");
        v.Advance(Sec(600));v=Reload(v);
        Check(!v.Resting&&v.F.Minutes==395&&v.F.Reports.Count==1&&v.S.Body.Thirst>before.Thirst&&
            v.S.Body.Hunger>before.Hunger&&v.S.Body.Fatigue<before.Fatigue&&Math.Abs(plan.AtWake.Thirst-v.S.Body.Thirst)<.01,"06:35 mit Erholung, Hunger und Durst");
        Do(v.Refresh("meal"));v.Cancel();Check(v.F.Money==32,"Keine Berechnung bei Abbruch");
        Work(v,v.Refresh("meal"));Check(v.F.Money==29&&v.F.Log.Cost==3&&v.S.Body.Hunger<1,"Bezahlte Portion");
        decimal water=v.S.Water.Well;double thirst=v.S.Body.Thirst;
        Work(v,v.Refresh("drink"));Check(v.S.Water.Well==water-1&&v.S.Water.Total==1&&v.S.Body.Thirst<=thirst-55,"Brunnenverbrauch");
        Do(v.StartRest(2,850));v.Advance(.3);v=Reload(v);
        Check(v.Resting&&!v.Sleeping,"Unterwegs zum Haus");Do(v.Wake());
        Check(!v.Resting&&v.F.Minutes<850,"Abbruch ohne Zeitsprung");
        v=Harvest();v.Advance(Sec(200));
        Do(v.Refresh("snack"));v=Reload(v);
        Check(v.AvailableStock("radish",v.S.Lots.Single().Q)==1,"Reserviert bis zum Essen");
        v.Advance(Sec(140));v=Reload(v);
        Check(v.Stock==0&&v.F.Money==32&&v.S.Body.Hunger<9,"Eine eigene Portion");
        Console.WriteLine("OK Ruhezeit · Tagesgrenze, 06:35, Mittagsschlaf, Körperwerte, Essen, Trinken, Abbruch und Neustart");

        v=Valley.Create(263);
        var bed=new Cell(0,0);
        Work(v,v.Order("hoe",bed));Work(v,v.Order("sow",bed,"radish"));Work(v,v.Order("water",bed));
        v.F.Forecast="rain";Do(v.StartRest(2,0));v.Advance(Sec(1800));v=Reload(v);
        Check(!v.Resting&&v.F.Day==2&&v.F.Minutes==0&&v.F.Tiles.Single().Age==1&&
              v.F.Weather=="rain"&&v.F.Tiles.Single().Soil.Moisture==100,"Wachstum und Wetter im Schlaf");
        Do(v.StartRest(3,365));v.Advance(Sec(2600));
        Check(v.F.Tiles.Single().Ready&&v.F.Reports.Count==2&&v.F.Minutes==365,"Ernte nach zwei Nächten");
        v=Valley.Create(263);v.F.Minutes=1439;Do(v.Order("hoe",bed));v.Advance(Sec(1));v=Reload(v);
        Check(v.Busy&&v.F.Day==2,"Arbeit geht weiter");v.Advance(Sec(80));
        Work(v,v.Order("sow",bed,"radish"));v.F.Forecast="rain";v.F.Minutes=1439;
        Do(v.Order("water",bed));v.Advance(Sec(1));v=Reload(v);v.Advance(Sec(100));
        Check(v.F.Tiles.Single().Soil.Moisture==100&&!v.Busy&&v.S.Water.Total==0,"Regen ersetzt offenen Gießauftrag");
        TradeAtMidnight(false);TradeAtMidnight(true);
        var loss=Harvest();
        while(loss.F.Day<loss.S.Lots.Single().Until)Do(loss.Finish());
        var lot=loss.S.Lots.Single();
        Do(loss.Ship(loss.Offer(loss.Market.Id,lot.K,lot.Q,lot.N)!));
        for(int i=0;i<600&&loss.Player.Action!="carry";i++)loss.Advance(.05);
        Check(loss.Player.Action=="carry","Ware verladen");
        loss.F.Minutes=1439;loss.Advance(Sec(1));loss=Reload(loss);
        Check(!loss.Selling&&loss.Stock==0&&loss.S.Spoiled==1&&loss.F.Money==32,"Unterwegs verdorben, kein Erlös");
        Console.WriteLine("OK Mitternacht · Wachstum, Wetter, laufende Gartenarbeit, Selbstverkauf, Mira, Preisbindung und Verderb");
        DayLength();
    }
    // BP-004 · Longer days. A simulated second at 1x is Valley.ClockRate game minutes. The client sleeps at 300 and
    // rests at 8 game minutes per real second (Tal/Main.cs Simulate). The same first sale at 1x, 2x and 4x, frame by
    // frame like the client: game time and real time counted separately, identical result, one save over night.
    readonly record struct FirstSale(int Day,double Minute,decimal Money,double Awake,double Real,double Game);
    static FirstSale FirstSaleAt(int speed){
        var v=Valley.Create(263);
        var bed=new Cell(0,0);
        double real=0,awake=0,begin=v.F.Minutes;const double frame=1/60.0;
        void Frames(Func<bool> busy){
            for(int i=0;i<400000&&busy();i++){
                double pace=v.Sleeping?300/Valley.ClockRate:v.Resting?8/Valley.ClockRate:speed;
                if(!v.Resting)awake+=frame*speed;
                v.Advance(frame*pace);real+=frame;
            }
            Check(!busy(),"Tageslänge · Ablauf hängt bei "+speed+"×");
        }
        void Act(Result r){Do(r);Frames(()=>v.Busy);}
        Act(v.Order("hoe",bed));Act(v.Order("sow",bed,"radish"));Act(v.Order("water",bed));
        for(int night=0;night<6&&!v.F.Tiles.Single().Ready;night++){
            Do(v.StartRest(v.F.Day+1,420));
            Frames(()=>v.Resting);
            if(night==0)v=Reload(v);
            if(!v.F.Tiles.Single().Ready&&v.Order("water",bed) is {Ok:true})Frames(()=>v.Busy);
        }
        Act(v.Order("harvest",bed));
        var lot=v.S.Lots.Single();
        decimal before=v.F.Money;
        Do(v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));
        Frames(()=>v.Selling);
        Check(v.F.Money>before&&v.Stock==0,"Tageslänge · erster Verkauf bezahlt bei "+speed+"×");
        return new(v.F.Day,v.F.Minutes,v.F.Money,awake,real,(v.F.Day-1)*1440+v.F.Minutes-begin);
    }
    static void DayLength(){
        Check(Valley.ClockRate==1,"Eine Spielminute je Sekunde bei 1×");
        var v=Valley.Create(263);
        v.F.Minutes=420;double played=v.F.Played;
        while(v.F.Day==1)v.Advance(.05);
        double day=v.F.Played-played;
        Check(Math.Abs(day-1020/Valley.ClockRate)<.06,$"Wacher Tag von 07:00 bis Mitternacht dauert {day:0.0} s");
        var runs=new[]{1,2,4}.Select(FirstSaleAt).ToArray();
        var one=runs[0];
        Check(runs.All(r=>r.Day==one.Day&&r.Money==one.Money&&Math.Abs(r.Minute-one.Minute)<2&&Math.Abs(r.Awake-one.Awake)<2),
            "Tageslänge · gleicher erster Verkauf bei 1×, 2× und 4×: "+string.Join(" / ",runs.Select(r=>$"Tag {r.Day} {At(r.Minute)} {Euro.Show(r.Money)} {r.Awake:0} s")));
        Check(runs[1].Real<one.Real&&runs[2].Real<runs[1].Real,"Tageslänge · höheres Tempo braucht weniger echte Zeit");
        static string At(double minute)=>Valley.Clock((int)minute);
        static string Span(double seconds){int whole=(int)Math.Round(seconds);return $"{whole/60}:{whole%60:00} min";}
        Console.WriteLine($"OK TAGESLÄNGE · {Valley.ClockRate:0.##} Spielminute je Sekunde bei 1× · wacher Tag 07:00 bis Mitternacht {Span(day)} · "+
            $"erster Verkauf an Tag {one.Day} um {At(one.Minute)} Uhr nach {one.Game:0} Spielminuten und {one.Awake:0} s Arbeit und Weg · "+
            $"echte Zeit {Span(one.Real)} bei 1×, {Span(runs[1].Real)} bei 2×, {Span(runs[2].Real)} bei 4× · gleiche Ernte und Kasse {Euro.Show(one.Money)} bei allen Tempi · Laden über Nacht");
    }
}
