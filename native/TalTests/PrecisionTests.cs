using Bloom;
using Tal;

static class PrecisionTests
{
    static void Check(bool ok,string text){if(!ok)throw new Exception("Dosierung · "+text);}
    static void Finish(Valley v){
        for(int i=0;v.Busy&&i<20000;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag blockiert");
    }
    static void Good(Result r)=>Check(r.Ok,r.Message);
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);Check(false,"Fehlerhafter Spielstand angenommen");}
        catch(InvalidDataException){}
    }
    public static void Run(){
        foreach(var (txt,unit,value) in new[]{("3,50",Unit.Euro,3.50m),("0.05",Unit.Euro,.05m),
            ("0,99",Unit.Euro,.99m),("12.75",Unit.Euro,12.75m),("0,1",Unit.Litre,.1m),
            ("0.001",Unit.Kilogram,.001m),("-3,4",Unit.Celsius,-3.4m)})
            Check(Measures.TryRead(txt,unit,out decimal got)&&got==value&&Measures.TryRead(Measures.Entry(got,unit),unit,out got)&&got==value,txt);
        Check(Measures.Symbol(Unit.Litre)=="l"&&Measures.Symbol(Unit.KilowattHour)=="kWh"&&Measures.Symbol(Unit.Euro)=="€","Einheit am Zahlenfeld");
        foreach(var bad in new[]{"","-1","1,","1,234","4.1.1","1,2.1","3e2","NaN","1 0","1 000,0",".4"})
            Check(!Measures.TryRead(bad,Unit.Litre,out _),"ungültige Eingabe "+bad);

        var v=Valley.Create(263);
        Cell a=new(7,4),b=new(-8,0);
        foreach(var c in new[]{a,b})Good(v.Order("hoe",c));
        Finish(v);
        foreach(var c in new[]{a,b})Good(v.Order("sow",c,"radish"));
        Finish(v);
        var dry=ValleyStore.Encode(v);
        var plot=v.F.Find(v.At(a)!.Id)!;
        // Two different-sized doses, with a save at the half point.
        var fine=ValleyStore.Decode(dry);
        var field=fine.F.Find(plot.Id)!;
        var quarter=fine.ConsultBed(field.Id,.25m)!;
        Check(quarter.CanPour&&quarter.Water.After==2.5m&&quarter.Water.Short==4.25m&&
            quarter.Water.CanAfter==11.75m,"Viertelliter-Vorschau");
        Good(fine.ConfirmPour(quarter));
        Check(!fine.ConfirmPour(quarter).Ok,"Veraltete oder doppelte Bestätigung");
        Finish(fine);
        Check(field.Soil.ExactMoisture==2.5m&&fine.S.Water.Can==11.75m&&fine.S.Water.Total==.25m,"Viertelliter verbucht");
        var saved=ValleyStore.Encode(fine);
        fine=ValleyStore.Decode(saved);
        field=fine.F.Find(plot.Id)!;
        Check(field.Soil.Centilitres==5&&fine.ConsultBed(field.Id)!.Missing==4.25m&&
            fine.History(field)!.LastWater?.Litres==.25m,"Rest und letzte Pflege nach Laden");
        var note=fine.History(field)!.LastWater!;
        Check(note.Minute!=null&&note.SurfaceWater(fine.F.Day,fine.F.Minutes)>.9f&&
            note.SurfaceWater(fine.F.Day,fine.F.Minutes+60)==0&&note.SurfaceWater(fine.F.Day+1,0)==0&&
            fine.ConsultBed(field.Id)!.Trend.Contains("4,25"),"Gießstelle und Restbedarf");
        var invalid=ValleyStore.Decode(saved);
        var track=invalid.History(invalid.F.Find(field.Id)!)!;
        track.Care=note with{Minute=(int)invalid.F.Minutes+1};Reject(invalid);
        track.Care=note with{Minute=-1};Reject(invalid);
        track.Care=note with{Minute=null};
        Check(ValleyStore.Decode(ValleyStore.Encode(invalid)).History(field)!.LastWater!.SurfaceWater(fine.F.Day,fine.F.Minutes)==0,
            "Keine erfundene Uhrzeit bei alten Gießvermerken");
        Console.WriteLine("OK GIESSZEIT · Teilgabe, abtrocknende Oberfläche, Restbedarf, Altstand und Zukunftsprüfung");
        var route=fine.S.Water.Preview(field,null,5.75m);
        Check(route.Before==2.5m&&route.After==60&&route.CanAfter==6&&route.Runoff==0,"Zweite Vorschau");
        Good(fine.Irrigate(a,a,5.75m));fine.Cancel();
        Check(fine.S.Water.Total==.25m&&field.Soil.ExactMoisture==2.5m,"Abbruch");
        Good(fine.Irrigate(a,a,5.75m));Finish(fine);
        Check(field.Soil.ExactMoisture==60&&field.Soil.Centilitres==0&&fine.S.Water.Total==6&&
            fine.S.Water.Can==6&&fine.S.Water.Well==60,"Keine verlorenen oder doppelten Teilmengen");
        _=ValleyStore.Decode(ValleyStore.Encode(fine));
        fine=ValleyStore.Decode(saved);
        Good(fine.Irrigate(a,a,0));Finish(fine);
        Check(fine.F.Find(plot.Id)!.Soil.ExactMoisture==45&&fine.S.Water.Total==4.5m,"Restbedarf exakt");
        fine.F.Find(plot.Id)!.Soil.Centilitres=10;Reject(fine);
        Console.WriteLine("OK CENTILITER · 0,25 + 5,75 l, halber Feuchtepunkt, Bedarfsgrenze, Abbruch, Doppelklick und Laden");
        var p=v.S.Water.Preview(plot,null,1.7m);
        Check(p.Before==0&&p.Goal==45&&p.After==17&&p.Short==2.8m&&p.Draw==12&&p.CanAfter==10.3m&&p.WellAfter==60,"Kanne und Wurzelbedarf");
        foreach(decimal d in new[]{-1m,10.1m,1.234m,decimal.MaxValue})
            Check(!v.Irrigate(a,a,d).Ok,"ungültige Menge "+d);
        Check(ValleyStore.Encode(v).SequenceEqual(dry),"Vorschau verändert Welt");
        Good(v.Irrigate(a,a,1.7m));
        v.Advance(.1);
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Finish(v);
        plot=v.F.Find(v.At(a)!.Id)!;
        Check(plot.Soil.Moisture==17&&v.S.Water.Total==1.7m&&v.S.Water.Can==10.3m&&!v.Game.Wet(plot),"Teildosis trotz Ladepunkt");
        Check(v.S.Water.Preview(plot,null,10m).Runoff==0&&v.S.Water.Preview(plot,100,null).Runoff==.7m,
            "Ergänzung um 8,3 l ohne Verlust oder 9 volle Liter mit 0,7 l Abfluss");
        Good(v.Irrigate(a,a,0));
        Good(v.Irrigate(b,b,0));
        var run=GardenRun.Begin(v)!;
        Check(run.Supplied==2&&run.Stops.Sum(x=>x.Applied)==7.3m,"Restbedarf");
        Check(run.SetLitres(.1m,1)&&run.Supplied==1&&run.SetLitres(0)&&run.Supplied==2&&!run.SetLitres(.005m),"Dosis je Beet");
        Finish(v);
        Check(v.F.Tiles.All(t=>t.Soil.Moisture==45)&&v.S.Water.Total==9m&&v.S.Water.Can==3&&!v.Irrigate(a,a,.1m).Ok,"Bedarf und Sperre");
        v=ValleyStore.Decode(dry);
        Good(v.Irrigate(a,b,0));
        run=GardenRun.Begin(v)!;
        Check(run.SetLitres(7.7m)&&run.SetLitres(5.2m,1)&&run.Stops.Sum(x=>x.Draw)==19.7m,"zweite Brunnenfahrt");
        Good(run.Apply(v));Check(!run.Apply(v).Ok,"doppelte Route");
        Finish(v);
        Check(v.S.Water.Total==12.9m&&v.S.Water.Well==52.3m&&v.S.Water.Can==6.8m,"Brunnen mit Restbestand");
        v=ValleyStore.Decode(dry);
        v.S.Water.Well=4.5m;
        Good(v.Irrigate(a,b,0));
        run=GardenRun.Begin(v)!;
        Check(run.Missing==4.5m&&run.Ration()&&run.Stops.Count==1,"Wassermangel");
        Good(run.Apply(v));
        Finish(v);
        Check(v.S.Water.Total==4.5m&&v.S.Water.Can+v.S.Water.Well==0,"exakte Erschöpfung");
        v=ValleyStore.Decode(dry);
        for(int i=0;i<45;i++){Good(v.Irrigate(a,a,.1m));Finish(v);}
        Check(v.S.Water.Total==4.5m&&v.S.Water.Can==7.5m,"45 Buchungen");
        v=ValleyStore.Decode(dry);
        Good(v.Irrigate(a,a,0));
        var job=v.Player.Jobs.Single();
        v.Player.Jobs[0]=job with{WaterTarget=0};Reject(v);
        v.Player.Jobs[0]=job with{DoseLitres=.005m};Reject(v);
        v.Player.Jobs[0]=job;v.S.Water.Can=.001m;Reject(v);
        Console.WriteLine("OK Feindosierung · 1,7 + 2,8 l, 45 × 0,1 l, Teilfüllung, Sparrunde, Mischziele, Zahlenformate und Speicherschutz");
    }
}
