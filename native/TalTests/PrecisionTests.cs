using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class PrecisionTests  // ↳ Definiert die Klasse PrecisionTests
{  // ↳ Beginn von PrecisionTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Dosierung · "+text);}  // ↳ Definiert die Aktion Check
    static void Finish(Valley v){  // ↳ Definiert die Aktion Finish
        for(int i=0;v.Busy&&i<20000;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange v.Busy&&i<20000
        Check(!v.Busy,"Auftrag blockiert");  // ↳ Prüft „Auftrag blockiert“
    }  // ↳ Ende von Finish
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);Check(false,"Fehlerhafter Spielstand angenommen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    public static void Run(){  // ↳ Definiert die Aktion Run
        foreach(var (txt,unit,value) in new[]{("3,50",Unit.Euro,3.50m),("0.05",Unit.Euro,.05m),  // ↳ Setzt Run fort
            ("0,99",Unit.Euro,.99m),("12.75",Unit.Euro,12.75m),("0,1",Unit.Litre,.1m),  // ↳ Setzt Run fort
            ("0.001",Unit.Kilogram,.001m),("-3,4",Unit.Celsius,-3.4m)})  // ↳ Setzt Run fort
            Check(Measures.TryRead(txt,unit,out decimal got)&&got==value&&Measures.TryRead(Measures.Entry(got,unit),unit,out got)&&got==value,txt);  // ↳ Prüft Measures.TryRead(txt,unit,out…
        Check(Measures.Symbol(Unit.Litre)=="l"&&Measures.Symbol(Unit.KilowattHour)=="kWh"&&Measures.Symbol(Unit.Euro)=="€","Einheit am Zahlenfeld");  // ↳ Prüft „Einheit am Zahlenfeld“
        foreach(var bad in new[]{"","-1","1,","1,234","4.1.1","1,2.1","3e2","NaN","1 0","1 000,0",".4"})  // ↳ Verarbeitet jedes bad aus new[]{"","-1","1,","1,234","4.1.1","1,2.1"…
            Check(!Measures.TryRead(bad,Unit.Litre,out _),"ungültige Eingabe "+bad);  // ↳ Prüft !Measures.TryRead(bad,Unit.Litre…

        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Cell a=new(7,4),b=new(-8,0);  // ↳ Legt a, b vom Typ Cell an
        foreach(var c in new[]{a,b})Good(v.Order("hoe",c));  // ↳ Verarbeitet jedes c aus new[]{a,b}
        Finish(v);  // ↳ Ruft Finish mit v auf
        foreach(var c in new[]{a,b})Good(v.Order("sow",c,"radish"));  // ↳ Verarbeitet jedes c aus new[]{a,b}
        Finish(v);  // ↳ Ruft Finish mit v auf
        var dry=ValleyStore.Encode(v);  // ↳ Initialisiert dry mit ValleyStore.Encode(v)
        var plot=v.F.Find(v.At(a)!.Id)!;  // ↳ Initialisiert plot mit v.F.Find(v.At(a)!.Id)!
        // Two different-sized doses, with a save at the half point.
        var fine=ValleyStore.Decode(dry);  // ↳ Initialisiert fine mit ValleyStore.Decode(dry)
        var field=fine.F.Find(plot.Id)!;  // ↳ Initialisiert field mit fine.F.Find(plot.Id)!
        var quarter=fine.ConsultBed(field.Id,.25m)!;  // ↳ Initialisiert quarter mit fine.ConsultBed(field.Id,.25m)!
        Check(quarter.CanPour&&quarter.Water.After==2.5m&&quarter.Water.Short==4.25m&&  // ↳ Prüft „Viertelliter-Vorschau“
            quarter.Water.CanAfter==11.75m,"Viertelliter-Vorschau");  // ↳ Verknüpft die Teilausdrücke mit ==
        Good(fine.ConfirmPour(quarter));  // ↳ Ruft Good auf
        Check(!fine.ConfirmPour(quarter).Ok,"Veraltete oder doppelte Bestätigung");  // ↳ Prüft „Veraltete oder doppelte Bestätigung“
        Finish(fine);  // ↳ Ruft Finish mit fine auf
        Check(field.Soil.ExactMoisture==2.5m&&fine.S.Water.Can==11.75m&&fine.S.Water.Total==.25m,"Viertelliter verbucht");  // ↳ Prüft „Viertelliter verbucht“
        var saved=ValleyStore.Encode(fine);  // ↳ Initialisiert saved mit ValleyStore.Encode(fine)
        fine=ValleyStore.Decode(saved);  // ↳ Setzt fine auf ValleyStore.Decode(saved)
        field=fine.F.Find(plot.Id)!;  // ↳ Setzt field auf fine.F.Find(plot.Id)!
        Check(field.Soil.Centilitres==5&&fine.ConsultBed(field.Id)!.Missing==4.25m&&  // ↳ Prüft „Rest und letzte Pflege nach Laden“
            fine.History(field)!.LastWater?.Litres==.25m,"Rest und letzte Pflege nach Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        var note=fine.History(field)!.LastWater!;  // ↳ Initialisiert note mit fine.History(field)!.LastWater!
        Check(note.Minute!=null&&note.SurfaceWater(fine.F.Day,fine.F.Minutes)>.9f&&  // ↳ Prüft „Gießstelle und Restbedarf“
            note.SurfaceWater(fine.F.Day,fine.F.Minutes+60)==0&&note.SurfaceWater(fine.F.Day+1,0)==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
            fine.ConsultBed(field.Id)!.Trend.Contains("4,25"),"Gießstelle und Restbedarf");  // ↳ Sucht "4,25" in fine.ConsultBed(field.Id…
        var invalid=ValleyStore.Decode(saved);  // ↳ Initialisiert invalid mit ValleyStore.Decode(saved)
        var track=invalid.History(invalid.F.Find(field.Id)!)!;  // ↳ Initialisiert track mit invalid.History(invalid.F.Find(field.Id)!…
        track.Care=note with{Minute=(int)invalid.F.Minutes+1};Reject(invalid);  // ↳ Setzt track.Care auf eine Kopie von note mit angepassten Werten
        track.Care=note with{Minute=-1};Reject(invalid);  // ↳ Setzt track.Care auf eine Kopie von note mit angepassten Werten
        track.Care=note with{Minute=null};  // ↳ Setzt track.Care auf eine Kopie von note mit angepassten Werten
        Check(ValleyStore.Decode(ValleyStore.Encode(invalid)).History(field)!.LastWater!.SurfaceWater(fine.F.Day,fine.F.Minutes)==0,  // ↳ Prüft „Keine erfundene Uhrzeit bei alten Gießvermerken“
            "Keine erfundene Uhrzeit bei alten Gießvermerken");  // ↳ Übergibt "Keine erfundene Uhrzeit bei alten…
        Console.WriteLine("OK GIESSZEIT · Teilgabe, abtrocknende Oberfläche, Restbedarf, Altstand und Zukunftsprüfung");  // ↳ Gibt "OK GIESSZEIT · Teilgabe,… aus
        var route=fine.S.Water.Preview(field,null,5.75m);  // ↳ Initialisiert route mit fine.S.Water.Preview(field,null,5.75m)
        Check(route.Before==2.5m&&route.After==60&&route.CanAfter==6&&route.Runoff==0,"Zweite Vorschau");  // ↳ Prüft „Zweite Vorschau“
        Good(fine.Irrigate(a,a,5.75m));fine.Cancel();  // ↳ Ruft Good auf
        Check(fine.S.Water.Total==.25m&&field.Soil.ExactMoisture==2.5m,"Abbruch");  // ↳ Prüft „Abbruch“
        Good(fine.Irrigate(a,a,5.75m));Finish(fine);  // ↳ Ruft Good auf
        Check(field.Soil.ExactMoisture==60&&field.Soil.Centilitres==0&&fine.S.Water.Total==6&&  // ↳ Prüft „Keine verlorenen oder doppelten Teilmengen“
            fine.S.Water.Can==6&&fine.S.Water.Well==60,"Keine verlorenen oder doppelten Teilmengen");  // ↳ Verknüpft die Teilausdrücke mit ==
        _=ValleyStore.Decode(ValleyStore.Encode(fine));  // ↳ Setzt _ auf ValleyStore.Decode(ValleyStore.Encode(fine…
        fine=ValleyStore.Decode(saved);  // ↳ Setzt fine auf ValleyStore.Decode(saved)
        Good(fine.Irrigate(a,a,0));Finish(fine);  // ↳ Ruft Good mit fine.Irrigate(a,a,0) auf
        Check(fine.F.Find(plot.Id)!.Soil.ExactMoisture==45&&fine.S.Water.Total==4.5m,"Restbedarf exakt");  // ↳ Prüft „Restbedarf exakt“
        fine.F.Find(plot.Id)!.Soil.Centilitres=10;Reject(fine);  // ↳ Setzt fine.F.Find(plot.Id)!.Soil… auf 10
        Console.WriteLine("OK CENTILITER · 0,25 + 5,75 l, halber Feuchtepunkt, Bedarfsgrenze, Abbruch, Doppelklick und Laden");  // ↳ Gibt "OK CENTILITER · 0,25 + 5,75 l,… aus
        var p=v.S.Water.Preview(plot,null,1.7m);  // ↳ Initialisiert p mit v.S.Water.Preview(plot,null,1.7m)
        Check(p.Before==0&&p.Goal==45&&p.After==17&&p.Short==2.8m&&p.Draw==12&&p.CanAfter==10.3m&&p.WellAfter==60,"Kanne und Wurzelbedarf");  // ↳ Prüft „Kanne und Wurzelbedarf“
        foreach(decimal d in new[]{-1m,10.1m,1.234m,decimal.MaxValue})  // ↳ Verarbeitet jedes d aus new[]{-1m,10.1m,1.234m,decimal.MaxValue}
            Check(!v.Irrigate(a,a,d).Ok,"ungültige Menge "+d);  // ↳ Prüft !v.Irrigate(a,a,d).Ok
        Check(ValleyStore.Encode(v).SequenceEqual(dry),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Good(v.Irrigate(a,a,1.7m));  // ↳ Ruft Good mit v.Irrigate(a,a,1.7m) auf
        v.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Finish(v);  // ↳ Ruft Finish mit v auf
        plot=v.F.Find(v.At(a)!.Id)!;  // ↳ Setzt plot auf v.F.Find(v.At(a)!.Id)!
        Check(plot.Soil.Moisture==17&&v.S.Water.Total==1.7m&&v.S.Water.Can==10.3m&&!v.Game.Wet(plot),"Teildosis trotz Ladepunkt");  // ↳ Prüft „Teildosis trotz Ladepunkt“
        Check(v.S.Water.Preview(plot,null,10m).Runoff==0&&v.S.Water.Preview(plot,100,null).Runoff==.7m,  // ↳ Prüft v.S.Water.Preview(plot,null,10m)…
            "Ergänzung um 8,3 l ohne Verlust oder 9 volle Liter mit 0,7 l Abfluss");  // ↳ Übergibt "Ergänzung um 8,3 l ohne Verlust oder 9…
        Good(v.Irrigate(a,a,0));  // ↳ Ruft Good mit v.Irrigate(a,a,0) auf
        Good(v.Irrigate(b,b,0));  // ↳ Ruft Good mit v.Irrigate(b,b,0) auf
        var run=GardenRun.Begin(v)!;  // ↳ Initialisiert run mit GardenRun.Begin(v)!
        Check(run.Supplied==2&&run.Stops.Sum(x=>x.Applied)==7.3m,"Restbedarf");  // ↳ Prüft „Restbedarf“
        Check(run.SetLitres(.1m,1)&&run.Supplied==1&&run.SetLitres(0)&&run.Supplied==2&&!run.SetLitres(.005m),"Dosis je Beet");  // ↳ Prüft „Dosis je Beet“
        Finish(v);  // ↳ Ruft Finish mit v auf
        Check(v.F.Tiles.All(t=>t.Soil.Moisture==45)&&v.S.Water.Total==9m&&v.S.Water.Can==3&&!v.Irrigate(a,a,.1m).Ok,"Bedarf und Sperre");  // ↳ Prüft „Bedarf und Sperre“
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        Good(v.Irrigate(a,b,0));  // ↳ Ruft Good mit v.Irrigate(a,b,0) auf
        run=GardenRun.Begin(v)!;  // ↳ Setzt run auf GardenRun.Begin(v)!
        Check(run.SetLitres(7.7m)&&run.SetLitres(5.2m,1)&&run.Stops.Sum(x=>x.Draw)==19.7m,"zweite Brunnenfahrt");  // ↳ Prüft „zweite Brunnenfahrt“
        Good(run.Apply(v));Check(!run.Apply(v).Ok,"doppelte Route");  // ↳ Ruft Good mit run.Apply(v) auf
        Finish(v);  // ↳ Ruft Finish mit v auf
        Check(v.S.Water.Total==12.9m&&v.S.Water.Well==52.3m&&v.S.Water.Can==6.8m,"Brunnen mit Restbestand");  // ↳ Prüft „Brunnen mit Restbestand“
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        v.S.Water.Well=4.5m;  // ↳ Setzt v.S.Water.Well auf 4.5m
        Good(v.Irrigate(a,b,0));  // ↳ Ruft Good mit v.Irrigate(a,b,0) auf
        run=GardenRun.Begin(v)!;  // ↳ Setzt run auf GardenRun.Begin(v)!
        Check(run.Missing==4.5m&&run.Ration()&&run.Stops.Count==1,"Wassermangel");  // ↳ Prüft „Wassermangel“
        Good(run.Apply(v));  // ↳ Ruft Good mit run.Apply(v) auf
        Finish(v);  // ↳ Ruft Finish mit v auf
        Check(v.S.Water.Total==4.5m&&v.S.Water.Can+v.S.Water.Well==0,"exakte Erschöpfung");  // ↳ Prüft „exakte Erschöpfung“
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        for(int i=0;i<45;i++){Good(v.Irrigate(a,a,.1m));Finish(v);}  // ↳ Wiederholt den Schritt, solange i<45
        Check(v.S.Water.Total==4.5m&&v.S.Water.Can==7.5m,"45 Buchungen");  // ↳ Prüft „45 Buchungen“
        v=ValleyStore.Decode(dry);  // ↳ Setzt v auf ValleyStore.Decode(dry)
        Good(v.Irrigate(a,a,0));  // ↳ Ruft Good mit v.Irrigate(a,a,0) auf
        var job=v.Player.Jobs.Single();  // ↳ Initialisiert job mit den eindeutigen Treffer aus v.Player.Jobs
        v.Player.Jobs[0]=job with{WaterTarget=0};Reject(v);  // ↳ Setzt v.Player.Jobs[0] auf eine Kopie von job mit angepassten Werten
        v.Player.Jobs[0]=job with{DoseLitres=.005m};Reject(v);  // ↳ Setzt v.Player.Jobs[0] auf eine Kopie von job mit angepassten Werten
        v.Player.Jobs[0]=job;v.S.Water.Can=.001m;Reject(v);  // ↳ Setzt v.Player.Jobs[0] auf job
        Console.WriteLine("OK Feindosierung · 1,7 + 2,8 l, 45 × 0,1 l, Teilfüllung, Sparrunde, Mischziele, Zahlenformate und Speicherschutz");  // ↳ Gibt "OK Feindosierung · 1,7 + 2,8 l,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von PrecisionTests
