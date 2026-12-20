using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
using System.Globalization;  // ↳ Importiert System.Globalization

static class WaterBookTests  // ↳ Definiert die Klasse WaterBookTests
{  // ↳ Beginn von WaterBookTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Wasserbuch · "+detail);}  // ↳ Definiert die Aktion Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Complete(Valley v){  // ↳ Definiert die Aktion Complete
        for(int i=0;v.Busy&&i<4000;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange v.Busy&&i<4000
        Check(!v.Busy,"Auftrag blockiert");  // ↳ Prüft „Auftrag blockiert“
        Balance(v);  // ↳ Ruft Balance mit v auf
    }  // ↳ Ende von Complete
    static void Balance(Valley v){  // ↳ Definiert die Aktion Balance
        var w=v.S.Water;  // ↳ Initialisiert w mit v.S.Water
        var q=w.Quality!;  // ↳ Initialisiert q mit w.Quality!
        Check(q.Valid(w,v.F.Day,v.S.Seed),"Bilanz");  // ↳ Prüft „Bilanz“
        decimal massIn=1.1m*q.Withdrawn+.032m*q.Caught;  // ↳ Initialisiert massIn mit 1.1m*q.Withdrawn+.032m*q.Caught
        decimal massOut=q.Out+q.Root.Values.Sum()+2.09m*q.Rejected;  // ↳ Initialisiert massOut mit q.Out+q.Root.Values.Sum()+2.09m*q.Rejected
        foreach(var x in new[]{q.Can,q.Tank})massOut+=x.Well*1.1m+x.Pure*.11m+x.Rain*.032m;  // ↳ Verarbeitet jedes x aus new[]{q.Can,q.Tank}
        Check(Math.Abs(massIn-massOut)<.00000001m,"Salzfracht");  // ↳ Prüft „Salzfracht“
        Check(w.Can+w.Reserve+w.Total==q.InitialTotal+q.InitialLegacy+q.Caught+q.Withdrawn,"Mengenbilanz");  // ↳ Prüft „Mengenbilanz“
    }  // ↳ Ende von Balance
    static void Morning(Valley v,string weather){  // ↳ Definiert die Aktion Morning
        v.F.Forecast=weather;Accept(v.Finish());Check(v.F.Weather==weather,"Wetter");Balance(v);  // ↳ Setzt v.F.Forecast auf weather
    }  // ↳ Ende von Morning
    static void Reject(Valley v,Action<Valley> tamper){  // ↳ Definiert die Aktion Reject
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));tamper(copy);  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        try{ValleyStore.Encode(copy);Check(false,"Fehlerhafte Speicherung zugelassen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    static Valley Sample(){  // ↳ Definiert Sample mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.StartWaterBook());  // ↳ Prüft den Erfolg von v.StartWaterBook()
        Accept(v.Build("pump",new(-3,1)));  // ↳ Prüft den Erfolg von v.Build("pump",new(-3,1))
        Morning(v,"rain");  // ↳ Ruft Morning auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Sample
    public static void Run(){  // ↳ Definiert die Aktion Run
        PumpSafeguards();  // ↳ Die unabhängige Anschlussprüfung vor den bisherigen Wasserproben ausführen.
        LogisticsTests.FilterNight();  // ↳ Den Tagesverbrauch mit der tatsächlichen Kühlung derselben Nacht vergleichen.
        Mix();Transport();Control();Effects();Cycles();  // ↳ Ruft Mix auf
    }  // ↳ Ende von Run
    static void PumpSafeguards(){  // ↳ Sichert die Verbindung und ihren Rückbau unabhängig vom Wasserbedarf einzelner Beete.
        var v=Sample();v.F.Money=1500;  // ↳ Der Hof besitzt bereits eine Station mit Regenwasser und ein aktives Wasserbuch.
        var basic=v.CurrentStation()! with{Radius=6,Quota=37,Fine=true};Accept(v.ProgramStation(basic));  // ↳ Eine vorhandene Dosierung soll jeden Wechsel der Stromquelle überstehen.
        Accept(v.Build("shed",new(4,3)));int id=v.At(new(4,3))!.Id;  // ↳ Schuppen und Station besitzen verschiedene Standortnummern.
        Accept(v.Install(id));Accept(v.Install(id,true));Morning(v,"cloud");  // ↳ Ein Solardach allein liefert noch keinen Speicheranschluss.
        var old=System.Text.Json.JsonSerializer.SerializeToElement(v.S.Water.Program,Data.Json);  // ↳ Die bisherigen Felder des Stationsprogramms bleiben ohne Anschluss unverändert.
        var meter=System.Text.Json.JsonSerializer.SerializeToElement(v.Ledger.Meter[0],Data.Json);  // ↳ Auch eine Nacht ohne Pumpenstrom benötigt keinen neuen Eintrag im Tagesbeleg.
        Check(!old.TryGetProperty("batterySite",out _)&&!old.TryGetProperty("keepWh",out _)&&!meter.TryGetProperty("pump",out _),"Altes Speicherformat ohne Anschluss");  // ↳ Nullwerte dürfen keine neuen Pflichtfelder erzeugen.
        var saved=ValleyStore.Encode(v);v=ValleyStore.Decode(saved);  // ↳ Den Stand ohne Verbindungsfelder tatsächlich laden.
        Check(v.CurrentStation()==basic&&saved.SequenceEqual(ValleyStore.Encode(v)),"Unveränderte Station nach Laden");  // ↳ Gleiche Dosierung und identische gespeicherte Daten.
        void Invalid(StationDraft draft){  // ↳ Dieselbe fehlerhafte Einstellung am Bedienweg und an der Speichergrenze prüfen.
            var before=ValleyStore.Encode(v);  // ↳ Eine Ablehnung darf keine Nebenwirkung haben.
            Check(!v.Estimate(draft).Ok&&!v.ProgramStation(draft).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Unzulässiges Pumpenprogramm "+draft);  // ↳ Weder als Vorschau noch als Auftrag zulassen.
            Reject(v,w=>w.S.Water.Program=w.S.Water.Settings() with{Radius=draft.Radius,BatterySite=draft.BatterySite,KeepWh=draft.KeepWh});  // ↳ Auch ein direkt verändertes Stationsprogramm muss scheitern.
        }  // ↳ Ende der gemeinsamen Gegenprobe.
        var linked=basic with{BatterySite=id,KeepWh=2400,Radius=9};  // ↳ Beide zugelassenen Obergrenzen gemeinsam ausschöpfen.
        Invalid(basic with{BatterySite=id});Accept(v.InstallBattery(id));  // ↳ Der Schuppen allein ist keine Batterie, auch bei nur sechs Metern.
        Invalid(basic with{Radius=7});Invalid(basic with{KeepWh=10});  // ↳ Ohne Verbindung weder zusätzliche Reichweite noch eine Reserve speichern.
        foreach(int wrong in new[]{-1,basic.Site,v.F.Next})Invalid(basic with{BatterySite=wrong});  // ↳ Negative, fachfremde und noch nicht vergebene Standorte abweisen.
        foreach(int amount in new[]{-10,11,2410})Invalid(linked with{KeepWh=amount});  // ↳ Untergrenze, Zehnerschritt und Höchstmenge getrennt prüfen.
        Invalid(linked with{Radius=10});Accept(v.ProgramStation(linked));  // ↳ Auch eine gültige Verbindung erweitert den Radius höchstens auf neun Meter.
        v=ValleyStore.Decode(ValleyStore.Encode(v));Check(v.CurrentStation()==linked,"Verbindung und volle Reserve nach Laden");  // ↳ Keine stille Rückkehr zum Grundradius.
        foreach(decimal wrong in new[]{-.01m,.001m,.02m})Reject(v,w=>w.Ledger.Meter[0]=w.Ledger.Meter[0] with{Pump=wrong});  // ↳ Tageswerte dürfen weder negativ noch gebrochen oder mehrfach angesetzt sein.
        var other=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Stationsabbau und Batterierückbau getrennt vom selben Zustand aus prüfen.
        Check(!other.Dismantle(basic.Site).Ok&&other.CurrentStation()==linked,"Volle Station schützt die Verbindung");  // ↳ Bei abgewiesenem Abbau bleibt das Programm erhalten.
        Accept(other.EmptyStation(basic.Site));Accept(other.Dismantle(basic.Site));other=ValleyStore.Decode(ValleyStore.Encode(other));  // ↳ Die leere Station darf mitsamt ihrem Programm verschwinden.
        Check(other.Pump==null&&other.S.Water.Program==null&&other.Cold(id)?.Battery!=null,"Nur die Station entfernt");  // ↳ Der Schuppen behält seine eigene Ausrüstung.
        Accept(other.Build("pump",new(-3,1)));Check(other.CurrentStation() is {BatterySite:0,KeepWh:0,Radius:6},"Neue Station ohne Altanschluss");  // ↳ Der Neubau erbt keine fremde Konfiguration.
        Accept(v.StripCold(id));v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Beim Verlust des Speichers muss der Hof unmittelbar wieder ladbar sein.
        Check(v.CurrentStation()==basic,"Rückbau trennt nur den Speicher und begrenzt die Reichweite");  // ↳ Mengenlimit, feine Dosierung und Automatik bleiben bestehen.
        Accept(v.Install(id));Accept(v.Install(id,true));Accept(v.InstallBattery(id));  // ↳ Eine neue Anlage an derselben Stelle ist keine stillschweigende Freigabe.
        Check(ValleyStore.Decode(ValleyStore.Encode(v)).CurrentStation()==basic,"Kein Wiederanschluss beim Umbau");  // ↳ Auch nach Laden bleibt die Wahl beim Spieler.
        Console.WriteLine("OK PUMPENSCHUTZ · Stationsprogramm und Tageszähler, Laden, Abbau beider Seiten und Neubau ohne Wiederanschluss");  // ↳ Meldet nur die geprüften Konfigurationsgrenzen.
    }  // ↳ Ende der Anschlussprüfung.
    static void Mix(){  // ↳ Definiert die Aktion Mix
        var raw=WaterValues.Mix(new(Well:4),263)!.Value;  // ↳ Initialisiert raw mit WaterValues.Mix(new(Well:4),263)!.Value
        var rain=WaterValues.Mix(new(Rain:2),263)!.Value;  // ↳ Initialisiert rain mit WaterValues.Mix(new(Rain:2),263)!.Value
        var mix=WaterValues.Mix(new(Well:4,Rain:4),263)!.Value;  // ↳ Initialisiert mix mit WaterValues.Mix(new(Well:4,Rain:4),263)!…
        Check(Math.Abs(raw.Ph-7.7)<1e-8&&Math.Abs(rain.Ph-5.8)<1e-8&&mix.Ph>7&&mix.Ph<7.7&&  // ↳ Prüft „Pufferung und Masse“
            Math.Abs(mix.Ph-(rain.Ph+raw.Ph)/2)>.25&&mix.Salt==.566m&&mix.Alkalinity==2.22m,"Pufferung und Masse");  // ↳ Verknüpft die Teilausdrücke mit >
        Check(raw.Hardness>mix.Hardness&&mix.Hardness>rain.Hardness&&  // ↳ Prüft „Härtebeitrag beider Mineralstoffe“
            new WaterValues(0,0,7.14m,4.34m,0,7).Hardness==2,"Härtebeitrag beider Mineralstoffe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(WaterValues.Mix(default,263)==null&&WaterValues.Mix(new(Legacy:1),263)==null,"Unbekannte Werte");  // ↳ Prüft „Unbekannte Werte“
        var random=new Random(811);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        for(int i=0;i<12000;i++){  // ↳ Wiederholt den Schritt, solange i<12000
            decimal Part()=>random.Next(0,100)*.1m;  // ↳ Definiert die lokale Funktion Part
            var a=new Blend(Part(),Part(),Part(),Part());  // ↳ Initialisiert a mit ein neues Objekt vom Typ Blend
            decimal remove=random.Next((int)(10*a.Litres)+1)*.1m;  // ↳ Initialisiert remove mit random.Next((int)(10*a.Litres)+1)*.1m
            var taken=a.Portion(remove);var left=a-taken;  // ↳ Initialisiert taken mit a.Portion(remove)
            Check(taken.Valid&&left.Valid&&taken.Litres==remove&&left.Litres==a.Litres-remove&&left+taken==a,"Quellanteile");  // ↳ Prüft „Quellanteile“
        }  // ↳ Ende von Zählschleife
        Console.WriteLine(string.Format(CultureInfo.GetCultureInfo("de-DE"),"OK Wassermischung · 12.000 Teilungen · 4 + 4 l · pH 7,70 und 5,80 → {0:F2} · Salz 4,528 g",mix.Ph));  // ↳ Gibt string.Format(CultureInfo… aus
    }  // ↳ Ende von Mix
    static void Transport(){  // ↳ Definiert die Aktion Transport
        var v=Sample();var w=v.S.Water;  // ↳ Initialisiert v mit Sample()
        var recipe=new WaterRecipe(2.3m,1.8m,true);  // ↳ Initialisiert recipe mit ein neues Objekt vom Typ WaterRecipe
        Accept(v.SaveRecipe(recipe));  // ↳ Prüft den Erfolg von v.SaveRecipe(recipe)
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var plan=v.PlanBlend(recipe);  // ↳ Initialisiert plan mit v.PlanBlend(recipe)
        Check(plan.Ok&&plan.After==new Blend(Rain:1.8m,Pure:2.3m)&&plan.Minutes>0&&plan.Metres>0&&plan.Recipe.Price==.53m&&  // ↳ Prüft „Vorschau der Teilmengen“
            plan.Recipe.Input==4.6m&&plan.Recipe.Brine==2.3m&&plan.Recipe.Energy==.0276m,"Vorschau der Teilmengen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!v.PlanBlend(new(2.31m,0,false)).Ok&&!v.PlanBlend(new(10,3,false)).Ok&&  // ↳ Prüft „Vorschau oder Manipulation“
            !v.CommissionBlend(plan with{Money=0}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau oder Manipulation");  // ↳ Ergänzt die Argumente von Check
        decimal cash=v.F.Money;Accept(v.CommissionBlend(plan));  // ↳ Initialisiert cash mit v.F.Money
        Check(!v.CommissionBlend(plan).Ok&&!v.Order("fill",v.Well.At).Ok&&w.Can==0&&w.Reserve==24&&v.F.Money==cash,"Konflikt");  // ↳ Prüft „Konflikt“
        Reject(v,c=>c.Player.Jobs.Reverse());Reject(v,c=>c.Player.Jobs[0]=c.Player.Jobs[0] with{Units=121});  // ↳ Ruft Reject auf
        for(int i=0;i<4000&&v.Player.Jobs.Count==2;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<4000&&v.Player.Jobs.Count==2
        Check(v.Player.Jobs.Count==1&&w.Well==67.4m&&w.Can==2.3m&&w.Reserve==24&&w.Total==2.3m&&v.F.Money==cash-.53m,"Teilbuchung");  // ↳ Prüft „Teilbuchung“
        var between=ValleyStore.Encode(v);v.Cancel(false);  // ↳ Initialisiert between mit ValleyStore.Encode(v)
        Check(w.Can==2.3m&&v.F.Money==cash-.53m&&w.Reserve==24,"Teilabbruch");  // ↳ Prüft „Teilabbruch“
        v=ValleyStore.Decode(between);Complete(v);w=v.S.Water;  // ↳ Setzt v auf ValleyStore.Decode(between)
        Check(w.Can==4.1m&&w.Reserve==22.2m&&v.F.Money==cash-.53m&&w.Quality!.Can==plan.After&&w.Quality.Favourite==recipe,"Laden und Fortsetzen");  // ↳ Prüft „Laden und Fortsetzen“
        var q=w.Quality!;  // ↳ Initialisiert q mit w.Quality!
        Check(q.Rejected==2.3m&&q.BrineGrams()==4.807m&&v.F.Log.Expense["Wasseraufbereitung"]==.53m,"Konzentrat und Aufwand");  // ↳ Prüft „Konzentrat und Aufwand“
        Reject(v,c=>c.S.Water.Quality!.Rejected=1);  // ↳ Ruft Reject auf
        Reject(v,c=>c.S.Water.Quality!.TreatmentPaid+=.01m);  // ↳ Ruft Reject auf
        Reject(v,c=>c.S.Water.Quality!.CanCost=1m);  // ↳ Ruft Reject auf
        Check(q.TreatmentPaid==.53m&&q.CanCost==.53m&&q.AppliedCost==0,"Noch nicht verwendete Aufbereitung");  // ↳ Prüft „Noch nicht verwendete Aufbereitung“
        Reject(v,c=>c.S.Water.Quality!.Can=new(4.1m));  // ↳ Ruft Reject auf
        Reject(v,c=>c.S.Water.Quality!.Root[90000]=8m);  // ↳ Ruft Reject auf
        Accept(v.Order("store",v.Pump!.At));Complete(v);  // ↳ Prüft den Erfolg von v.Order("store",v.Pump!.At)
        Check(q.Tank==new Blend(Rain:24,Pure:2.3m)&&w.Can==0,"Umfüllen");  // ↳ Prüft „Umfüllen“
        Accept(v.CommissionBlend(v.PlanBlend(new(1.7m,4.4m,false))));Complete(v);  // ↳ Prüft den Erfolg von v.CommissionBlend(v.PlanBlend…
        Check(w.Can==6.1m&&q.Can.Rain>4m&&q.Tank.Pure<2.3m,"Teilmischung aus der Tonne");  // ↳ Prüft „Teilmischung aus der Tonne“
        Accept(v.EmptyStation(v.Pump!.Id));Balance(v);  // ↳ Prüft den Erfolg von v.EmptyStation(v.Pump!.Id)
        Check(q.Tank==default&&w.Reserve==0,"Entleerung");  // ↳ Prüft „Entleerung“
        Console.WriteLine("OK Wasserweg · 4,6 l Brunnen → 2,3 l aufbereitet + 2,3 l Konzentrat · 1,8 l Regen · 0,53 € einmalig · Abbruch und Laden");  // ↳ Gibt "OK Wasserweg · 4,6 l Brunnen →… aus
    }  // ↳ Ende von Transport
    static void Control(){  // ↳ Definiert die Aktion Control
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.S.Water.Fill();Accept(v.StartWaterBook());  // ↳ Ruft v.S.Water.Fill auf
        Check(!v.ProbeWater(WaterOrigin.Can,true).Ok&&!v.StartWaterBook().Ok,"Altbestand");  // ↳ Prüft „Altbestand“
        Accept(v.EmptyCan());Complete(v);  // ↳ Prüft den Erfolg von v.EmptyCan()
        Accept(v.Order("fill",v.Well.At));Complete(v);  // ↳ Prüft den Erfolg von v.Order("fill",v.Well.At)
        Accept(v.ProbeWater(WaterOrigin.Can,true));Complete(v);  // ↳ Prüft den Erfolg von v.ProbeWater(WaterOrigin.Can…
        var w=v.S.Water;  // ↳ Initialisiert w mit v.S.Water
        Check(w.Can==11.9m&&v.F.Money==30.05m&&w.Total==12.1m&&w.Quality!.Samples[0].Sample==new Blend(.1m),"Labor");  // ↳ Prüft „Labor“
        for(int i=0;i<25;i++){Accept(v.ProbeWater(WaterOrigin.Well,false));Complete(v);}  // ↳ Wiederholt den Schritt, solange i<25
        Check(w.Quality!.Samples.Count==24&&w.Quality.Samples.All(n=>!n.Lab)&&v.F.Money==21.30m,"Begrenzte Messreihe");  // ↳ Prüft „Begrenzte Messreihe“
        Reject(v,c=>c.S.Water.Quality!.Samples[0]=c.S.Water.Quality!.Samples[0] with{Sample=new(2)});  // ↳ Ruft Reject auf
        Check(!v.ProbeWater(WaterOrigin.Tank,false).Ok,"Keine Tonne");  // ↳ Prüft „Keine Tonne“
        Console.WriteLine("OK Wasserproben · Altbestand ohne erfundene Herkunft · 26 Messungen · 24 archiviert · Menge und Laborgebühr");  // ↳ Gibt "OK Wasserproben · Altbestand… aus
    }  // ↳ Ende von Control
    static void Effects(){  // ↳ Definiert die Aktion Effects
        var start=Valley.Create(263);var c=new Cell(0,0);Accept(start.StartWaterBook());  // ↳ Initialisiert start mit Valley.Create(263)
        Accept(start.Order("hoe",c));Complete(start);  // ↳ Prüft den Erfolg von start.Order("hoe",c)
        Accept(start.Order("sow",c,"radish"));Complete(start);  // ↳ Prüft den Erfolg von start.Order("sow",c,"radish")
        var snapshot=ValleyStore.Encode(start);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(start)
        (int grade,decimal value) Run(bool filtered){  // ↳ Definiert die lokale Funktion Run
            var v=ValleyStore.Decode(snapshot);  // ↳ Initialisiert v mit ValleyStore.Decode(snapshot)
            Accept(v.CommissionBlend(v.PlanBlend(new(10,0,filtered))));Complete(v);  // ↳ Prüft den Erfolg von v.CommissionBlend(v.PlanBlend…
            Accept(v.Irrigate(c,c,10));Complete(v);  // ↳ Prüft den Erfolg von v.Irrigate(c,c,10)
            Check(v.Counsel().Any(a=>a.Topic=="soil"&&a.Site==v.F.Tiles.Single().Id)!=filtered,"Salzberatung weicht von realer Mischung ab");  // ↳ Prüft „Salzberatung weicht von realer Mischung ab“
            Morning(v,"sun");Morning(v,"cloud");  // ↳ Ruft Morning auf
            var t=v.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus v.F.Tiles
            Check(t.Ready&&t.Exposure==(filtered?0:2),"Standortbelastung");  // ↳ Prüft „Standortbelastung“
            Accept(v.Order("harvest",c));Complete(v);  // ↳ Prüft den Erfolg von v.Order("harvest",c)
            var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
            decimal price=v.Game.Value(lot.K,lot.Q,lot.N);  // ↳ Initialisiert price mit v.Game.Value(lot.K,lot.Q,lot.N)
            var q=v.S.Water.Quality!;  // ↳ Initialisiert q mit v.S.Water.Quality!
            decimal mass=q.Root[t.Id];Morning(v,"rain");  // ↳ Initialisiert mass mit q.Root[t.Id]
            Check(q.Root[t.Id]==mass*.45m,"Auswaschung");  // ↳ Prüft „Auswaschung“
            Accept(v.Dismantle(t.Id));Balance(v);  // ↳ Prüft den Erfolg von v.Dismantle(t.Id)
            Check(q.Root.Count==0,"Rückbau");  // ↳ Prüft „Rückbau“
            return (lot.Q,price);  // ↳ Liefert (lot.Q,price)
        }  // ↳ Ende von Run
        var a=Run(false);var b=Run(true);  // ↳ Initialisiert a mit Run(false)
        Check(b.grade==a.grade+1&&a.value<b.value,"Güte beeinflusst Wert");  // ↳ Prüft „Güte beeinflusst Wert“
        Console.WriteLine($"OK Salzstress · gleicher Standort, 10 l · Rohwasser Güte {a.grade} / {Euro.Show(a.value)} · aufbereitet Güte {b.grade} / {Euro.Show(b.value)} · Regen und Rückbau");  // ↳ Gibt $"OK Salzstress · gleicher… aus
    }  // ↳ Ende von Effects
    static void Cycles(){  // ↳ Definiert die Aktion Cycles
        var mix=new Irrigation{Quality=new(){Since=1,Seed=263}};  // ↳ Initialisiert mix mit ein neues Objekt vom Typ Irrigation
        var ledger=mix.Quality!;  // ↳ Initialisiert ledger mit mix.Quality!
        ledger.Fill(3,true);mix.Well-=6;mix.Can=3;mix.Daily=mix.Total=3;  // ↳ Ruft ledger.Fill auf
        mix.Fill();mix.Store();  // ↳ Ruft mix.Fill auf
        Check(ledger.TreatmentPaid==.61m&&ledger.TankCost==.61m&&ledger.CanCost==0,"Aufbereitungsbetrag in Tonne");  // ↳ Prüft „Aufbereitungsbetrag in Tonne“
        var uniform=ledger.Tank;  // ↳ Initialisiert uniform mit ledger.Tank
        for(int i=1;i<=120;i++){  // ↳ Wiederholt den Schritt, solange i<=120
            mix.Consume(.1m,WaterOrigin.Tank);  // ↳ Ruft mix.Consume auf
            Check(ledger.Valid(mix,1,263)&&Math.Abs(ledger.AppliedCost-.61m*i/120)<.000000001m,"Anteil bei Entnahme "+i);  // ↳ Prüft ledger.Valid(mix,1,263)&&Math…
        }  // ↳ Ende von Zählschleife
        Check(ledger.TankCost==0&&ledger.AppliedCost==.61m&&ledger.Used==uniform,"Keine Restkosten in leerem Behälter");  // ↳ Prüft „Keine Restkosten in leerem Behälter“
        Console.WriteLine("OK Mischkosten · 0,61 € in 12 l · Umfüllen und 120 Gaben · 0 Cent Rest am leeren Behälter");  // ↳ Gibt "OK Mischkosten · 0,61 € in 12 l… aus
        var w=new Irrigation{Quality=new(){Since=1,Seed=263}};  // ↳ Initialisiert w mit ein neues Objekt vom Typ Irrigation
        var q=w.Quality!;  // ↳ Initialisiert q mit w.Quality!
        for(int day=1;day<=11200;day++){  // ↳ Wiederholt den Schritt, solange day<=11200
            if(day>1)w.Dawn(day%3==0);  // ↳ Ruft w.Dawn mit day%3==0 auf, falls day>1
            w.Fill();w.Consume(1.7m);  // ↳ Ruft w.Fill auf
            if(w.Reserve<48)w.Store();  // ↳ Ruft w.Store auf, falls w.Reserve<48
            if(w.Reserve>=4.2m)w.Consume(4.2m,WaterOrigin.Tank,7,.2m);  // ↳ Ruft w.Consume auf, falls w.Reserve>=4.2m
            if(day%3==0)q.Leach(7,.55m);  // ↳ Ruft q.Leach auf, falls day%3==0
            Check(q.Valid(w,day,263),"Langzeit Tag "+day);  // ↳ Prüft q.Valid(w,day,263)
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK Wasserbilanz · 11.200 Tageswechsel im isolierten Speichermodell · {w.Total} l erfasst · keine Überschreitung der Stofftoleranz");  // ↳ Gibt $"OK Wasserbilanz · 11.200… aus
    }  // ↳ Ende von Cycles
}  // ↳ Ende von WaterBookTests
