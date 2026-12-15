using Tal;
using Bloom;
using System.Globalization;

static class WaterBookTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Wasserbuch · "+detail);}
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Complete(Valley v){
        for(int i=0;v.Busy&&i<4000;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag blockiert");
        Balance(v);
    }
    static void Balance(Valley v){
        var w=v.S.Water;
        var q=w.Quality!;
        Check(q.Valid(w,v.F.Day,v.S.Seed),"Bilanz");
        decimal massIn=1.1m*q.Withdrawn+.032m*q.Caught;
        decimal massOut=q.Out+q.Root.Values.Sum()+2.09m*q.Rejected;
        foreach(var x in new[]{q.Can,q.Tank})massOut+=x.Well*1.1m+x.Pure*.11m+x.Rain*.032m;
        Check(Math.Abs(massIn-massOut)<.00000001m,"Salzfracht");
        Check(w.Can+w.Reserve+w.Total==q.InitialTotal+q.InitialLegacy+q.Caught+q.Withdrawn,"Mengenbilanz");
    }
    static void Morning(Valley v,string weather){
        v.F.Forecast=weather;Accept(v.Finish());Check(v.F.Weather==weather,"Wetter");Balance(v);
    }
    static void Reject(Valley v,Action<Valley> tamper){
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));tamper(copy);
        try{ValleyStore.Encode(copy);Check(false,"Fehlerhafte Speicherung zugelassen");}
        catch(InvalidDataException){}
    }
    static Valley Sample(){
        var v=Valley.Create(263);v.F.Money=500;
        Accept(v.StartWaterBook());
        Accept(v.Build("pump",new(-3,1)));
        Morning(v,"rain");
        return v;
    }
    public static void Run(){
        Mix();Transport();Control();Effects();Cycles();
    }
    static void Mix(){
        var raw=WaterValues.Mix(new(Well:4),263)!.Value;
        var rain=WaterValues.Mix(new(Rain:2),263)!.Value;
        var mix=WaterValues.Mix(new(Well:4,Rain:4),263)!.Value;
        Check(Math.Abs(raw.Ph-7.7)<1e-8&&Math.Abs(rain.Ph-5.8)<1e-8&&mix.Ph>7&&mix.Ph<7.7&&
            Math.Abs(mix.Ph-(rain.Ph+raw.Ph)/2)>.25&&mix.Salt==.566m&&mix.Alkalinity==2.22m,"Pufferung und Masse");
        Check(raw.Hardness>mix.Hardness&&mix.Hardness>rain.Hardness&&
            new WaterValues(0,0,7.14m,4.34m,0,7).Hardness==2,"Härtebeitrag beider Mineralstoffe");
        Check(WaterValues.Mix(default,263)==null&&WaterValues.Mix(new(Legacy:1),263)==null,"Unbekannte Werte");
        var random=new Random(811);
        for(int i=0;i<12000;i++){
            decimal Part()=>random.Next(0,100)*.1m;
            var a=new Blend(Part(),Part(),Part(),Part());
            decimal remove=random.Next((int)(10*a.Litres)+1)*.1m;
            var taken=a.Portion(remove);var left=a-taken;
            Check(taken.Valid&&left.Valid&&taken.Litres==remove&&left.Litres==a.Litres-remove&&left+taken==a,"Quellanteile");
        }
        Console.WriteLine(string.Format(CultureInfo.GetCultureInfo("de-DE"),"OK Wassermischung · 12.000 Teilungen · 4 + 4 l · pH 7,70 und 5,80 → {0:F2} · Salz 4,528 g",mix.Ph));
    }
    static void Transport(){
        var v=Sample();var w=v.S.Water;
        var recipe=new WaterRecipe(2.3m,1.8m,true);
        Accept(v.SaveRecipe(recipe));
        var before=ValleyStore.Encode(v);
        var plan=v.PlanBlend(recipe);
        Check(plan.Ok&&plan.After==new Blend(Rain:1.8m,Pure:2.3m)&&plan.Minutes>0&&plan.Metres>0&&plan.Recipe.Price==.53m&&
            plan.Recipe.Input==4.6m&&plan.Recipe.Brine==2.3m&&plan.Recipe.Energy==.0276m,"Vorschau der Teilmengen");
        Check(!v.PlanBlend(new(2.31m,0,false)).Ok&&!v.PlanBlend(new(10,3,false)).Ok&&
            !v.CommissionBlend(plan with{Money=0}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau oder Manipulation");
        decimal cash=v.F.Money;Accept(v.CommissionBlend(plan));
        Check(!v.CommissionBlend(plan).Ok&&!v.Order("fill",v.Well.At).Ok&&w.Can==0&&w.Reserve==24&&v.F.Money==cash,"Konflikt");
        Reject(v,c=>c.Player.Jobs.Reverse());Reject(v,c=>c.Player.Jobs[0]=c.Player.Jobs[0] with{Units=121});
        for(int i=0;i<4000&&v.Player.Jobs.Count==2;i++)v.Advance(.05);
        Check(v.Player.Jobs.Count==1&&w.Well==67.4m&&w.Can==2.3m&&w.Reserve==24&&w.Total==2.3m&&v.F.Money==cash-.53m,"Teilbuchung");
        var between=ValleyStore.Encode(v);v.Cancel(false);
        Check(w.Can==2.3m&&v.F.Money==cash-.53m&&w.Reserve==24,"Teilabbruch");
        v=ValleyStore.Decode(between);Complete(v);w=v.S.Water;
        Check(w.Can==4.1m&&w.Reserve==22.2m&&v.F.Money==cash-.53m&&w.Quality!.Can==plan.After&&w.Quality.Favourite==recipe,"Laden und Fortsetzen");
        var q=w.Quality!;
        Check(q.Rejected==2.3m&&q.BrineGrams()==4.807m&&v.F.Log.Expense["Wasseraufbereitung"]==.53m,"Konzentrat und Aufwand");
        Reject(v,c=>c.S.Water.Quality!.Rejected=1);
        Reject(v,c=>c.S.Water.Quality!.TreatmentPaid+=.01m);
        Reject(v,c=>c.S.Water.Quality!.CanCost=1m);
        Check(q.TreatmentPaid==.53m&&q.CanCost==.53m&&q.AppliedCost==0,"Noch nicht verwendete Aufbereitung");
        Reject(v,c=>c.S.Water.Quality!.Can=new(4.1m));
        Reject(v,c=>c.S.Water.Quality!.Root[90000]=8m);
        Accept(v.Order("store",v.Pump!.At));Complete(v);
        Check(q.Tank==new Blend(Rain:24,Pure:2.3m)&&w.Can==0,"Umfüllen");
        Accept(v.CommissionBlend(v.PlanBlend(new(1.7m,4.4m,false))));Complete(v);
        Check(w.Can==6.1m&&q.Can.Rain>4m&&q.Tank.Pure<2.3m,"Teilmischung aus der Tonne");
        Accept(v.EmptyStation(v.Pump!.Id));Balance(v);
        Check(q.Tank==default&&w.Reserve==0,"Entleerung");
        Console.WriteLine("OK Wasserweg · 4,6 l Brunnen → 2,3 l aufbereitet + 2,3 l Konzentrat · 1,8 l Regen · 0,53 € einmalig · Abbruch und Laden");
    }
    static void Control(){
        var v=Valley.Create(263);
        v.S.Water.Fill();Accept(v.StartWaterBook());
        Check(!v.ProbeWater(WaterOrigin.Can,true).Ok&&!v.StartWaterBook().Ok,"Altbestand");
        Accept(v.EmptyCan());Complete(v);
        Accept(v.Order("fill",v.Well.At));Complete(v);
        Accept(v.ProbeWater(WaterOrigin.Can,true));Complete(v);
        var w=v.S.Water;
        Check(w.Can==11.9m&&v.F.Money==30.05m&&w.Total==12.1m&&w.Quality!.Samples[0].Sample==new Blend(.1m),"Labor");
        for(int i=0;i<25;i++){Accept(v.ProbeWater(WaterOrigin.Well,false));Complete(v);}
        Check(w.Quality!.Samples.Count==24&&w.Quality.Samples.All(n=>!n.Lab)&&v.F.Money==21.30m,"Begrenzte Messreihe");
        Reject(v,c=>c.S.Water.Quality!.Samples[0]=c.S.Water.Quality!.Samples[0] with{Sample=new(2)});
        Check(!v.ProbeWater(WaterOrigin.Tank,false).Ok,"Keine Tonne");
        Console.WriteLine("OK Wasserproben · Altbestand ohne erfundene Herkunft · 26 Messungen · 24 archiviert · Menge und Laborgebühr");
    }
    static void Effects(){
        var start=Valley.Create(263);var c=new Cell(0,0);Accept(start.StartWaterBook());
        Accept(start.Order("hoe",c));Complete(start);
        Accept(start.Order("sow",c,"radish"));Complete(start);
        var snapshot=ValleyStore.Encode(start);
        (int grade,decimal value) Run(bool filtered){
            var v=ValleyStore.Decode(snapshot);
            Accept(v.CommissionBlend(v.PlanBlend(new(10,0,filtered))));Complete(v);
            Accept(v.Irrigate(c,c,10));Complete(v);
            Check(v.Counsel().Any(a=>a.Topic=="soil"&&a.Site==v.F.Tiles.Single().Id)!=filtered,"Salzberatung weicht von realer Mischung ab");
            Morning(v,"sun");Morning(v,"cloud");
            var t=v.F.Tiles.Single();
            Check(t.Ready&&t.Exposure==(filtered?0:2),"Standortbelastung");
            Accept(v.Order("harvest",c));Complete(v);
            var lot=v.S.Lots.Single();
            decimal price=v.Game.Value(lot.K,lot.Q,lot.N);
            var q=v.S.Water.Quality!;
            decimal mass=q.Root[t.Id];Morning(v,"rain");
            Check(q.Root[t.Id]==mass*.45m,"Auswaschung");
            Accept(v.Dismantle(t.Id));Balance(v);
            Check(q.Root.Count==0,"Rückbau");
            return (lot.Q,price);
        }
        var a=Run(false);var b=Run(true);
        Check(b.grade==a.grade+1&&a.value<b.value,"Güte beeinflusst Wert");
        Console.WriteLine($"OK Salzstress · gleicher Standort, 10 l · Rohwasser Güte {a.grade} / {Euro.Show(a.value)} · aufbereitet Güte {b.grade} / {Euro.Show(b.value)} · Regen und Rückbau");
    }
    static void Cycles(){
        var mix=new Irrigation{Quality=new(){Since=1,Seed=263}};
        var ledger=mix.Quality!;
        ledger.Fill(3,true);mix.Well-=6;mix.Can=3;mix.Daily=mix.Total=3;
        mix.Fill();mix.Store();
        Check(ledger.TreatmentPaid==.61m&&ledger.TankCost==.61m&&ledger.CanCost==0,"Aufbereitungsbetrag in Tonne");
        var uniform=ledger.Tank;
        for(int i=1;i<=120;i++){
            mix.Consume(.1m,WaterOrigin.Tank);
            Check(ledger.Valid(mix,1,263)&&Math.Abs(ledger.AppliedCost-.61m*i/120)<.000000001m,"Anteil bei Entnahme "+i);
        }
        Check(ledger.TankCost==0&&ledger.AppliedCost==.61m&&ledger.Used==uniform,"Keine Restkosten in leerem Behälter");
        Console.WriteLine("OK Mischkosten · 0,61 € in 12 l · Umfüllen und 120 Gaben · 0 Cent Rest am leeren Behälter");
        var w=new Irrigation{Quality=new(){Since=1,Seed=263}};
        var q=w.Quality!;
        for(int day=1;day<=11200;day++){
            if(day>1)w.Dawn(day%3==0);
            w.Fill();w.Consume(1.7m);
            if(w.Reserve<48)w.Store();
            if(w.Reserve>=4.2m)w.Consume(4.2m,WaterOrigin.Tank,7,.2m);
            if(day%3==0)q.Leach(7,.55m);
            Check(q.Valid(w,day,263),"Langzeit Tag "+day);
        }
        Console.WriteLine($"OK Wasserbilanz · 11.200 Tageswechsel im isolierten Speichermodell · {w.Total} l erfasst · keine Überschreitung der Stofftoleranz");
    }
}
