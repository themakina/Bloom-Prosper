using Tal;
using Bloom;

static class TrialTests
{
    static readonly Cell West=new(0,0),East=new(3,0);
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Versuch · "+detail);}
    static void Work(Valley v,Result r){
        Check(r.Ok,r.Message);
        for(int i=0;i<8000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag blockiert");
    }
    static void Night(Valley v,string weather="sun"){
        v.F.Forecast=weather;Work(v,v.Finish());
    }
    static Valley Pair(bool station=false){
        var v=Valley.Create(263);
        if(station){v.F.Money=200;Work(v,v.Build("pump",new(0,3)));}
        Work(v,v.StartWaterBook());
        foreach(var c in new[]{West,East}){
            Work(v,v.Order("hoe",c));Work(v,v.Order("sow",c,"radish"));
        }
        Check(v.StudyBeds().Count()==2,"Zwei gleiche Aussaaten");
        return v;
    }
    static FieldTrial Current(Valley v)=>v.Diary.Trials!.Runs[0];
    static void Reject(Valley v,Action<FieldTrial> edit){
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));edit(Current(copy));
        try{ValleyStore.Encode(copy);Check(false,"Falscher Versuch zugelassen");}
        catch(InvalidDataException){}
    }
    public static void Run(){
        var v=Pair();
        var a=v.At(West)!.Id;var b=v.At(East)!.Id;
        var start=ValleyStore.Encode(v);
        Check(!v.BeginTrial(a,a,TrialQuestion.Site).Ok&&!v.BeginTrial(a,0,TrialQuestion.Site).Ok&&
            !v.BeginTrial(a,b,(TrialQuestion)77).Ok&&start.SequenceEqual(ValleyStore.Encode(v)),"Auswahlvalidierung");
        Work(v,v.BeginTrial(a,b,TrialQuestion.Irrigation));
        Check(!v.BeginTrial(b,a,TrialQuestion.Site).Ok&&Current(v).SameStart&&!v.StudyBeds().Any(),"Doppelte Beobachtung");
        Work(v,v.CommissionBlend(v.PlanBlend(new(10,0,false))));
        Work(v,v.Irrigate(West,West,10));
        Work(v,v.CommissionBlend(v.PlanBlend(new(10,0,true))));
        Work(v,v.Irrigate(East,East,10));
        Night(v);v=ValleyStore.Decode(ValleyStore.Encode(v));Night(v);
        // Same physical harvest on a second, fixed-price sandbox. One unit each,
        // base price 11 euros. Their 80% and 100% grades give an independent reference.
        var stable=ValleyStore.Decode(ValleyStore.Encode(v));
        stable.F.Options.Market=false;
        Work(stable,stable.Order("harvest",West));Work(stable,stable.Order("harvest",East));
        var fixedMarket=Current(stable);
        Check(fixedMarket.ValueA==8.80m&&fixedMarket.ValueB==11m&&fixedMarket.A.Inputs==4m&&
            fixedMarket.B.Inputs==5.45m&&fixedMarket.ValueB-fixedMarket.B.Inputs-fixedMarket.ValueA+fixedMarket.A.Inputs==.75m,
            "Festpreis 11 Euro, 20 Prozent Güteabschlag, bezahlt 1,45 Euro");
        Work(v,v.Order("harvest",West));
        var cash=v.F.Money;
        Check(Current(v).A.Harvest!=null&&Current(v).Running&&Current(v).ValueA==0,"Teilergebnis");
        Reject(v,r=>r.B.Water=-1);
        Reject(v,r=>r.B.Id=r.A.Id);
        Reject(v,r=>r.A.Harvest=r.A.Harvest! with{Grade=3});
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Work(v,v.Order("harvest",East));
        var trial=Current(v);
        Check(!trial.Running&&trial.Completed&&trial.A.Water==10&&trial.B.Water==10&&
            trial.A.Salt==11m&&trial.B.Salt==1.1m&&trial.A.StressDays==2&&trial.B.StressDays==0&&
            trial.A.Harvest!.Grade+1==trial.B.Harvest!.Grade,"Gemessene Unterschiede");
        Check(trial.ValueA<trial.ValueB&&v.F.Money==cash&&v.S.Lots.Count==2&&v.Notices.Single().Path=="trial","Vergleich ohne Buchung");
        Check(trial.A.Treatment==0&&trial.B.Treatment==1.45m&&trial.B.SeedReplacement==trial.A.SeedReplacement&&
            trial.A.SeedReplacement>0&&trial.B.UnitInputs==trial.B.Inputs/trial.B.Harvest!.Units,"Brunnengebühr je Ernte");
        decimal difference=(trial.ValueB-trial.B.Inputs)-(trial.ValueA-trial.A.Inputs);
        decimal villageA=v.Offer(v.Market.Id,"radish",0,1)!.Price;
        decimal villageB=v.Offer(v.Market.Id,"radish",1,1)!.Price;
        Check(trial.ValueA==villageA&&trial.ValueB==villageB&&difference==villageB-villageA-1.45m&&cash==30.55m,$"Bewertung nach variablen Teilkosten A={trial.ValueA}-{trial.A.Inputs}, B={trial.ValueB}-{trial.B.Inputs}, Δ={difference} Kasse={cash}");
        Reject(v,r=>r.A.Treatment=.01m);
        Reject(v,r=>r.B.SeedReplacement=-1);
        Check(Current(ValleyStore.Decode(ValleyStore.Encode(v))).Completed,"Archiv");
        Console.WriteLine($"OK Erntevergleich · nach Aufbereitung {Euro.Show(difference,true)} im Tagesmarkt, +0,75 € bei Festpreis · {Euro.Show(cash)} Kasse");
        Console.WriteLine("OK Beetvergleich · 2 × 10 l · 11,0 / 1,1 g Salz · 2 / 0 Belastungstage · Ernte und gleiche Preisbasis ohne Umsatz");
        var old=Pair();
        for(int i=0;i<28;i++){
            Work(old,old.BeginTrial(a,b,TrialQuestion.Spacing));
            Work(old,old.EndTrial(Current(old).Number));
        }
        Check(ValleyStore.Decode(ValleyStore.Encode(old)).Diary.Trials!.Runs.Count==24&&old.F.Money==32&&old.StudyBeds().Count()==2,"Abbruch und Grenze");
        var p=Pair(true);
        var design=p.CurrentStation()! with{Fine=true};
        Work(p,p.ProgramStation(design));
        Work(p,p.Order("fill",p.Well.At));Work(p,p.Order("store",p.Pump!.At));
        int left=p.At(West)!.Id,right=p.At(East)!.Id;
        Work(p,p.BeginTrial(left,right,TrialQuestion.Site));
        var preview=p.Estimate(design);
        Check(preview.Litres==9&&Current(p).A.Water==0,"Keine Messung durch Stationsvorschau");
        Night(p,"rain");
        Check(Current(p).A.Automatic==4.5m&&Current(p).B.Automatic==4.5m&&Current(p).A.RainDays==0,"Stationsbuchung");
        Night(p);Check(Current(p).A.RainDays==1&&Current(p).A.Water==4.5m,"Regen von der Station getrennt");
        Check(Current(ValleyStore.Decode(ValleyStore.Encode(p))).A.Nights==2,"Speichern während der Reife");
        Console.WriteLine("OK Feldversuch · 28 Abbrüche, 24 Berichte · 9 l Station + 1 Regentag · Vorschau ohne Messung");
    }
}
