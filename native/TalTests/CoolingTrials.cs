using Tal;  // ↳ Importiert Tal

// Same account and same perishable goods before the forecast and on waking.
public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
    internal static void FilterNight(){  // ↳ Den Dienst zuerst ohne Anschluss und danach an genau einem Schuppen prüfen.
        var v=Valley.Create(263);v.F.Money=600;int id=Build(v,new(4,3),true);  // ↳ Kühltechnik und Dach regulär bezahlen.
        v.F.Forecast="cloud";Yes(v.Finish());Yes(v.InstallBattery(id));v.F.Forecast="rain";Yes(v.Finish());  // ↳ Eine Kilowattstunde am bewölkten Vortag laden.
        Supply(v,"apple",12);Send(v,new(0,id,6));Send(v,new(0,id,6));Yes(v.StartWaterBook());  // ↳ Ein realer Kühlbedarf entsteht durch die eingelagerten Chargen.
        Check(v.Cold(id)!.Battery!.Charge==1&&v.CoolingPlan().Single() is {Cost:.16m,Grid:.48m},"Ausgangslage mit 1 kWh");  // ↳ Der Regen liefert dem Kühlraum heute eine halbe Kilowattstunde.
        var r=new WaterRecipe(8.5m,0,true);decimal cash=v.F.Money;var old=ValleyStore.Encode(v);  // ↳ Für beide Abrechnungen denselben Stand verwenden.
        var draft=v.PlanBlend(r,id,930);var night=v.AfterBlend(draft);  // ↳ Vom ganzen Akku 930 Wh für die Nacht schützen.
        Check(draft is {Ok:true,Price:1.25m,Supply:{Battery:.07m,Grid:.032m,GridCost:.01m,Saving:.02m,Discount:.03m,Service:1.24m}}&&  // ↳ Die 32 Wh dürfen weder entfallen noch als voller Netzbedarf gelten.
            night is {Grid:.55m,Discharge:.93m,Cost:.19m,After:0}&&old.SequenceEqual(ValleyStore.Encode(v)),"Vorschau und Folgekosten");  // ↳ Ein günstigerer Dienst kann am Abend teurer werden.
        Check(!v.PlanBlend(r,id,931).Ok&&!v.PlanBlend(r,v.Well.Id,0).Ok&&!v.PlanBlend(r with{Filter=false},id,0).Ok,"Ungültige Stromwahl");  // ↳ Kein stilles Runden und keine Verbindung mit einem fremden Verbraucher.
        var ordinary=Reload(v);Work(ordinary,ordinary.CommissionBlend(ordinary.PlanBlend(r)));  // ↳ Der bisherige mobile Dienst benötigt weder Hausstrom noch Zähler.
        Check(ordinary.S.Water.Quality!.Power==null&&ordinary.F.Money==cash-1.27m&&ordinary.Cold(id)!.Battery!.Charge==1,"Pauschale ohne Anschluss");  // ↳ Kein Preisnachlass allein durch einen vorhandenen Akku.
        var hold=Reload(v);Yes(hold.SetBatteryHold(id,true));Check(!hold.CommissionBlend(draft).Ok,"Veraltetes Angebot");  // ↳ Eine zwischenzeitlich gesperrte Ladung nicht einplanen.
        Check(hold.PlanBlend(r,id,0) is {Price:1.27m,Supply:{Battery:0,Grid:.102m,GridCost:.03m}},"Halten lässt den Gesamtpreis unverändert");  // ↳ Der Dienst gibt nur den Netzanteil ab.
        Check(v.PlanBlend(new(1.5m,0,true),id,0) is {Price:.43m,Supply:{Battery:.01m,Grid:.008m,Saving:0}},"Rundung erfindet keinen Cent");  // ↳ Die Grenze zwischen zwei gerundeten Teilbeträgen erzeugt keine Ersparnis.
        var series=Reload(v);for(int i=0;i<3;i++){  // ↳ Auch mehrere Aufträge halten gemeinsam dieselbe Reserve.
            Work(series,series.CommissionBlend(series.PlanBlend(new(4,0,true),id,930)));series=Reload(series);  // ↳ Nacheinander 40, 30 und 0 Wh entnehmen.
        }  // ↳ Die volle Kanne muss jetzt 12 Liter enthalten.
        Check(series.S.Water.Quality!.Power is {Litres:12,Battery:.07m,Grid:.074m}&&series.Cold(id)!.Battery!.Charge==.93m,"Mehrere Entnahmen unter gemeinsamer Grenze");  // ↳ Bei der letzten Gabe stammen alle 48 Wh aus dem Netz.
        Yes(v.CommissionBlend(draft));Check(!v.CommissionBlend(draft).Ok&&v.F.Money==cash,"Keine doppelte Zusage");  // ↳ Die Entnahme ist erst am Brunnen kostenpflichtig.
        Corrupt(v,s=>s.Player.Jobs[0]=s.Player.Jobs[0] with{Supply=draft.Supply! with{Well=1}});  // ↳ Auftrag und Angebot dürfen nicht auseinanderfallen.
        var interrupted=Reload(v);interrupted.Cancel();Check(interrupted.S.Water.Quality!.Power==null&&interrupted.Cold(id)!.Battery!.Charge==1,"Abbruch");  // ↳ Beim Abbruch weder Strom noch Wasser verbrauchen.
        var stopped=Reload(v);Yes(stopped.SetBatteryHold(id,true));Until(stopped,()=>!stopped.Busy);  // ↳ Erst nach Bestätigung wird die Reserve gesperrt.
        Check(stopped.S.Water.Can==0&&stopped.F.Money==cash&&stopped.Cold(id)!.Battery!.Charge==1,"Kein ungefragter Netzersatz");  // ↳ Eine teurere Leistung benötigt eine neue Zustimmung.
        v=Reload(v);Until(v,()=>!v.Busy);v=Reload(v);var water=v.S.Water.Quality!;  // ↳ Nach der wirklichen Entnahme den Zähler aus dem Spielstand lesen.
        Check(water.Power is {Litres:8.5m,Battery:.07m,Grid:.032m,GridCost:.01m,Saved:.02m}&&water.TreatmentPaid==1.25m&&water.CanCost==1.25m&&  // ↳ Die verbleibende Kanne trägt exakt den bezahlten Dienstpreis.
            v.F.Money==cash-1.25m&&v.Cold(id)!.Battery!.Charge==.93m&&v.CoolingPlan().Single()==night,"Aufbereitung einmalig am Brunnen");  // ↳ Die ursprüngliche Prognose zählt die Entnahme nicht noch einmal.
        Corrupt(v,s=>s.S.Water.Quality!.Power=water.Power! with{Battery=.11m});  // ↳ Eine größere Entnahme als der Gesamtbedarf muss scheitern.
        Yes(v.Finish());v=Reload(v);Check(v.Ledger.Meter[0] is {FromBattery:.93m,Cost:.19m}&&v.Cold(id)!.Battery!.Charge==0&&v.F.Money==cash-1.44m,"Nachtreserve nur einmal entladen");  // ↳ Der Kühlzähler enthält keine Aufbereitung.
        Console.WriteLine("OK FILTERSTROM · 102 Wh, 70 aus dem Akku und 32 vom Netz, 930 Wh Nachtreserve, 1,25 € Dienst samt Reststrom und 0,19 € Kühlung");  // ↳ Die Nacht kann den Preisvorteil überwiegen.
    }  // ↳ Alle Versuche bleiben auf demselben Testhof.
    static void PumpReserve(){  // ↳ Prüft die gemeinsame Abendabrechnung von Kühlraum, Pumpe und Regentonne.
        var start=Valley.Create(263);start.F.Money=600;  // ↳ Finanziert die Anschaffungen im Prüfhof.
        Check(Valley.BaseReach==6&&Valley.SolarReach==9&&Valley.PumpKwh==.01m,"Grundradius und Solarunterstützung");  // ↳ Hält die vereinbarten Grenzwerte unabhängig von der Verbrauchsrechnung fest.
        Yes(start.Build("pump",new(0,0)));int store=Build(start,new(4,3),true);  // ↳ Ein Schuppen mit Solardach versorgt eine eigene Station.
        start.F.Forecast="sun";Yes(start.Finish());Yes(start.InstallBattery(store));  // ↳ Vor dem Kauf darf keine Sonnenenergie im neuen Speicher liegen.
        var full=Reload(start);full.F.Forecast="sun";Yes(full.Finish());full.F.Forecast="cloud";Yes(full.Finish());  // ↳ Zwei sonnige Abende laden die Reserve regulär bis zur Obergrenze.
        Check(full.Cold(store)!.Battery!.Charge==2.40m&&full.F.Weather=="cloud","Voller Speicher vor dem bewölkten Pumpentag");  // ↳ Die Dachleistung am Prüftag beträgt 1,12 kWh.
        Valley Garden(Valley source){  // ↳ Legt frische Beete erst nach den Ladetagen an.
            var v=Reload(source);v.F.Forecast="sun";v.F.Seeds["radish"]=3;  // ↳ Am nächsten Morgen darf kein Regen den Verbrauch verdecken.
            foreach(int x in new[]{3,8,-8}){  // ↳ Das erste Beet erhält bei knapper Menge zuerst Wasser.
                var at=new Cell(x,0);Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));  // ↳ Nutzt den normalen Arbeitsweg für alle drei Beete.
                var bed=v.F.Find(v.At(at)!.Id)!;bed.Soil.Moisture=0;bed.Water=false;  // ↳ Jedes trockene Beet braucht bei Feindosierung 4,5 Liter.
                Check(Valley.Range(v.At(at)!,v.Pump!)==Math.Abs(x),"Entfernung zum Stationsmittelpunkt");  // ↳ Die beiden äußeren Ziele liegen jenseits des Grundradius.
            }  // ↳ Ende des Beetaufbaus.
            Yes(v.StartWaterBook());  // ↳ Erfasst den Brunnen als tatsächliche Herkunft aller Gaben.
            for(int i=0;i<2;i++){Work(v,v.Order("fill",v.Well.At));Work(v,v.Order("store",v.Pump!.At));}  // ↳ Füllt zweimal zwölf Liter über die Kanne ein.
            Yes(v.ProgramStation(v.CurrentStation()! with{Fine=true,Radius=9,BatterySite=store}));  // ↳ Verbindet die Station über das normale Programm mit dem Speicher.
            return Reload(v);  // ↳ Die Verbindung muss einen Neustart überstehen.
        }  // ↳ Ende des gemeinsamen Aufbaus.
        void Night(Valley source,string test,int served,decimal after,decimal recharge,int? radius=null,decimal? available=null,decimal cooling=0){  // ↳ Vergleicht die unverbindliche Anzeige mit einem echten Abend.
            var v=Reload(source);var program=v.CurrentStation()!;var water=v.S.Water;  // ↳ Jede Variante beginnt mit dem gespeicherten Programm.
            Check(program==source.CurrentStation()&&program.BatterySite==store&&program.Radius==9&&program.Fine,test+" · Programm geladen");  // ↳ Ein Rückfall darf das gewählte Fernziel nicht löschen.
            decimal tank=water.Reserve,total=water.Total,money=v.F.Money,litres=served*4.5m,pump=served>1 ? .01m : 0;  // ↳ Auch zwei ferne Gaben benötigen zusammen nur eine Entnahme.
            var before=ValleyStore.Encode(v);var estimate=v.Estimate(program);var quote=v.CoolingPlan().Single();  // ↳ Beide Ansichten müssen denselben Energiebedarf zeigen.
            Check(estimate.Ok&&estimate.Served==served&&estimate.Distant==Math.Max(0,served-1)&&estimate.Litres==litres&&  // ↳ Erreichbarkeit allein zählt noch nicht als Wassergabe.
                (radius==null||estimate.EffectiveRadius==radius)&&(available==null||estimate.Available==available)&&  // ↳ Die verfügbare Ladung stammt ausschließlich vom Vortag nach der Kühlung.
                (radius!=6||!string.IsNullOrWhiteSpace(estimate.PowerReason))&&estimate.PumpEnergy==pump,test+" · Stationsvorschau "+estimate);  // ↳ Eine verkürzte Reichweite braucht einen sichtbaren Grund.
            Check(quote.Pump==pump&&quote.Discharge==cooling&&quote.Recharge==recharge&&quote.After==after&&quote.Cost==0&&  // ↳ Die Pumpenenergie erscheint getrennt von der Kühlentnahme.
                before.SequenceEqual(ValleyStore.Encode(v)),test+" · Energievorschau "+quote);  // ↳ Erst der Tageswechsel darf die Buchungen auslösen.
            Yes(v.Finish());v=Reload(v);water=v.S.Water;var book=water.Quality!;  // ↳ Liest nur die tatsächlich gespeicherten Verbrauchswerte.
            Check(water.Reserve==tank-litres&&water.Pumped==litres&&water.Total==total+litres&&book.Withdrawn==24&&  // ↳ Das Ablassen einer Tonne darf nicht als Bewässerung zählen.
                book.Tank.Well==water.Reserve&&book.Used.Well==water.Total&&water.Total+water.Reserve==24,test+" · Tank und Wasserbuch");  // ↳ Das gesamte eingefüllte Brunnenwasser bleibt nachweisbar.
            foreach(var bed in v.F.Tiles){  // ↳ Die beiden fernen Beete dürfen keine Gabe aus dem Grundradius erhalten.
                bool wet=served>1||served==1&&bed.Id==v.At(new(3,0))!.Id;  // ↳ Im Nahbetrieb wird nur das erste Beet bedient.
                Check((book.LastDose?.GetValueOrDefault(bed.Id).Well??0)==(wet?4.5m:0),test+" · Wassergabe an Beet "+bed.Id);  // ↳ Prüft die tatsächliche Herkunft je Beet.
            }  // ↳ Ende der Einzelgaben.
            var meter=v.Ledger.Meter[0];decimal load=cooling>0?1.98m:0;  // ↳ Nur die letzte Vergleichsgruppe kühlt zwölf Äpfel.
            Check(meter.Pump==pump&&meter.FromBattery==cooling&&meter.Usage==load&&meter.Solar==load&&meter.Cost==0&&  // ↳ Die Pumpe erhöht den Kühlverbrauch nicht.
                v.Ledger.Energy==load&&v.Ledger.SelfUsed==load&&v.Cold(store)!.Battery!.Charge==after&&v.F.Money==money,test+" · Strombilanz "+meter);  // ↳ Weder Netzbezug noch eine zweite Entnahme sind zulässig.
        }  // ↳ Ende der gemeinsamen Abendprobe.
        Night(Garden(start),"Erster Ladetag",1,1.62m,1.62m,6,0);  // ↳ Die frische Sonne steht erst morgen für die Pumpe bereit.
        var ready=Garden(full);Night(ready,"Voll mit Überschuss",3,2.40m,.01m,9,2.40m);  // ↳ Der Platz für die Nachladung entsteht erst durch das Pumpen.
        var held=Reload(ready);Yes(held.SetBatteryHold(store,true));Night(held,"Reserve gehalten",1,2.40m,0,6);  // ↳ Die nahe Station arbeitet trotz gesperrtem Speicher.
        var empty=Reload(ready);Yes(empty.EmptyStation(empty.Pump!.Id));Night(empty,"Tonne leer",0,2.40m,0);  // ↳ Ohne Wasser entfällt die Pumpenentnahme.
        var off=Reload(ready);Yes(off.ProgramStation(off.CurrentStation()! with{Auto=false}));Night(off,"Automatik aus",0,2.40m,0);  // ↳ Eine gespeicherte Verbindung löst allein nichts aus.
        var near=Reload(ready);Yes(near.ProgramStation(near.CurrentStation()! with{Quota=5}));Night(near,"Nur nahe Gabe",1,2.40m,0);  // ↳ Fernziele ohne ausreichendes Restbudget kosten keinen Strom.
        Supply(ready,"apple",12);Send(ready,new(0,store,6));Send(ready,new(0,store,6));  // ↳ Die Kühlung beansprucht zuerst 1,98 minus 1,12 kWh.
        Yes(ready.ProgramStation(ready.CurrentStation()! with{KeepWh=1540}));Night(ready,"Geschützte Restladung",1,1.54m,0,6,1.54m,.86m);  // ↳ Die Kühlung lässt genau die geschützte Menge übrig.
        Yes(ready.ProgramStation(ready.CurrentStation()! with{KeepWh=1530}));  // ↳ Der heutige Stromspielraum genügt genau für die Pumpe.
        var beforePlan=ValleyStore.Encode(ready);  // ↳ Ein Blick in den Kassenplan verändert die reale Ladung nicht.
        Check(ready.Forecast(3).Days is [{Cooling:0},{Cooling:0},{Cooling:.06m}]&&beforePlan.SequenceEqual(ValleyStore.Encode(ready)),  // ↳ Dreimal 0,86 kWh abzüglich 2,39 kWh ergibt Netzbezug von 0,19 kWh ohne weitere angenommene Pumpengänge.
            "Pumpe und Kühlung im Kassenplan");  // ↳ Ein zweiter Pumpenlauf würde die Rechnung auf sieben Cent erhöhen.
        Night(ready,"Letzte freie 10 Wh",3,1.53m,0,9,1.54m,.86m);  // ↳ Die letzte freie Einheit genügt für beide entfernten Gaben.
        Console.WriteLine("OK PUMPENRESERVE · 3 und 8 m, 24 l Brunnenwasser, Kühlung zuerst, 10 Wh einmal, Halten, leere Tonne, Aus, Begrenzung und Nachladung");  // ↳ Bestätigt die vollständige Prüfung nach dem Laden.
    }  // ↳ Ende der Pumpenprobe.
    static void SolarReserve(){  // ↳ Vergleicht Anschaffung, Speicherstand und tatsächlich abgerechneten Netzbezug.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Finanziert einen Schuppen, ein Dach und einen Speicher.
        int id=Build(v,new(4,3));var bare=ValleyStore.Encode(v);  // ↳ Die Kühlung allein liefert keinen eigenen Strom.
        Check(!v.InstallBattery(id).Ok&&bare.SequenceEqual(ValleyStore.Encode(v)),"Speicher ohne Solardach");  // ↳ Ohne Dach scheitert der Einbau ohne Abbuchung.
        Yes(v.Install(id,true));v.F.Forecast="cloud";Yes(v.Finish());v=Reload(v);  // ↳ Ein Hof mit bisherigem Solardach bleibt zunächst ohne Speicher.
        var buyer=Reload(v);buyer.F.Forecast="rain";Yes(buyer.Finish());  // ↳ Ein Regentag mit wenig Dachstrom und einer gerade bezahlbaren Anschaffung.
        Supply(buyer,"apple",6);Send(buyer,new(0,id,6));Yes(buyer.ConfigureCold(id,1,200));  // ↳ Sechs Äpfel brauchen über das Dach hinaus 34 Hundertstel kWh.
        buyer.F.Money=39.62m;Check(buyer.CoolingDetails(id) is {Stops:0,Purchase.Stored:0},"Speicher und Strom auf den Cent gedeckt");  // ↳ Bei voller Deckung darf keine Warnung erscheinen.
        buyer.F.Money=39.50m;var snapshot=ValleyStore.Encode(buyer);var offer=buyer.CoolingDetails(id);  // ↳ Der Speicher alleine verbraucht nun die letzte Rücklage.
        Check(offer is {Stops:1,Night.Enabled:true,Night.Cost:.12m,Purchase.Stored:.45m}&&snapshot.SequenceEqual(ValleyStore.Encode(buyer)),"Vorschau erkennt Ausfall nach Kauf ohne Abbuchung");  // ↳ Der ausgefallene Verbrauch lässt das Dach den Speicher laden.
        Yes(buyer.InstallBattery(id));Yes(buyer.Finish());  // ↳ Mit dem realen nächsten Tagesabschluss vergleichen.
        Check(buyer.F.Money==0&&buyer.Cold(id)!.Battery!.Charge==offer.Purchase.Stored&&buyer.Ledger.Meter[0] is {Stopped:1,Cost:0},"Solarkauf und Ausfall");  // ↳ Kein ungebuchter Kredit bei leerer Kasse.
        decimal cash=v.F.Money;v.F.Money=39.49m;var poor=ValleyStore.Encode(v);  // ↳ Ein fehlender Cent verhindert den Kauf.
        Check(!v.InstallBattery(id).Ok&&poor.SequenceEqual(ValleyStore.Encode(v)),"Solarreserve trotz fehlendem Cent");  // ↳ Keine Teilzahlung oder kostenlose Erweiterung.
        v.F.Money=cash;Yes(v.InstallBattery(id));var installed=ValleyStore.Encode(v);  // ↳ Kauft den Speicher über den regulären Einbau.
        Check(Valley.Cooler.Battery==39.50m&&Valley.Cooler.Capacity==2.40m&&v.F.Money==cash-39.50m&&  // ↳ Prüft Katalogpreis und Kapazität unabhängig vom Kassenbeleg.
            v.F.Log.Expense.GetValueOrDefault("Hofausbau")==39.50m&&v.Cold(id)!.Battery is {Charge:0,Hold:false}&&  // ↳ Bezahlt genau einen leeren Speicher.
            !v.InstallBattery(id).Ok&&installed.SequenceEqual(ValleyStore.Encode(v)),"Speicherpreis, Anfangsladung oder Doppelkauf");  // ↳ Ein zweiter Klick darf weder kaufen noch aufladen.
        Corrupt(v,w=>w.Cold(id)!.Solar=false);  // ↳ Ein Speicher ohne Dach ist kein gültiger Spielstand.
        Corrupt(v,w=>w.Cold(id)!.Battery!.Charge=2.41m);  // ↳ Auch ein Hundertstel über der Kapazität zurückweisen.
        Corrupt(v,w=>w.Cold(id)!.Battery!.Charge=-.01m);  // ↳ Ein negativer Speicherstand darf keinen Strom erzeugen.
        Corrupt(v,w=>w.Cold(id)!.Battery!.Charge=.001m);  // ↳ Unterhalb der kleinsten gespeicherten Einheit dürfen keine Reste stehen.
        Check(Valley.SolarCharge(1m,0) is {Stored:.90m,Loss:.10m,Unused:0,GridValue:.31m}&&  // ↳ Eine Kilowattstunde Überschuss ist nach dem Laden neun Zehntel nutzbar.
            Valley.SolarCharge(1m,2.31m) is {Stored:.09m,Loss:.01m,Unused:.90m}&&  // ↳ Fast voller Speicher trennt Ladeverlust und nicht nutzbaren Überschuss.
            Valley.SolarCharge(1m,2.4m) is {Stored:0,Loss:0,Unused:1m},"Ladebilanz beim Kauf und bei knappem Platz");  // ↳ Ein voller Speicher lädt verlustfrei gar nichts.
        Yes(v.ConfigureCold(id,0,0));v.F.Forecast="rain";  // ↳ Das ausgeschaltete Kühlgerät lässt die gesamte Dachleistung zum Laden frei.
        var idle=v.CoolingPlan().Single();  // ↳ Bei Wolken liefern 1,8 kWh mal 62 Prozent gerundet 1,12 kWh.
        Check(idle is {Enabled:false,Production:1.12m,Load:0,Sun:0,Recharge:1m,After:1m,Cost:0}&&v.Cold(id)!.Battery is {Charge:0},"Ladeverlust abrunden ohne Vorgriff");  // ↳ Von 1,008 kWh kommen nur ganze Hundertstel an.
        var full=Reload(v);full.F.Forecast="sun";Yes(full.Finish());Yes(full.Finish());  // ↳ Ein weiterer sonniger Tag würde den Ladestand auf 2,62 kWh treiben.
        Check(Reload(full).Cold(id)!.Battery is {Charge:2.40m}&&full.Ledger.SelfUsed==0,"Volle Reserve ist kein Verbrauch");  // ↳ Nur die nutzbare Kapazität bleibt gespeichert.
        Yes(v.Finish());v=Reload(v);  // ↳ Der Hauptversuch startet mit genau einer Kilowattstunde in einen Regentag.
        Check(v.Cold(id)!.Battery is {Charge:1m}&&v.Ledger.Meter[0] is {Usage:0,Solar:0,FromBattery:0,Cost:0},"Laden bei ausgeschalteter Kühlung");  // ↳ Ohne Entladung entsteht keine Eigenverbrauchsgutschrift.
        var fish=Reload(v);Yes(fish.ConfigureCold(id,2,200));fish.F.Forecast="rain";  // ↳ Zwei Regentage mit leicht verderblicher Ware und nur einer Ladung.
        Supply(fish,"carp",12);Send(fish,new(0,id,6));Send(fish,new(0,id,6));  // ↳ Die zwölf Karpfen laufen am Ende des zweiten Tages ab.
        fish.F.Money=.50m;var risk=fish.Forecast(2);  // ↳ Die zweite Nacht kostet 50 Cent, nach der ersten bleiben nur 34.
        Check(risk.Low==-.16m&&risk.Short?.Day==fish.F.Day+1&&risk.CoolingShortDay==fish.F.Day+1&&risk.Expiring==12,"Fehlender Netzstrom darf die Haltbarkeit nicht verlängern");  // ↳ Der Finanzierungsbedarf bleibt sichtbar, der Kühlbonus fällt aus.
        Yes(fish.Finish());fish=Reload(fish);Yes(fish.Finish());  // ↳ Die Warnung mit der tatsächlichen Abrechnung vergleichen.
        Check(fish.F.Money==.34m&&fish.S.Spoiled==12&&fish.Cold(id)!.Battery!.Charge==.45m,"Verdorbene Ware oder gespeicherter Überschuss bei Geldmangel");  // ↳ Ohne weitere Zahlung bleibt die Reserve für später erhalten.
        Console.WriteLine("OK STROMDECKUNG · Kauf und 12 Cent Netzstrom, Warnung bei leerer Kasse, 12 Karpfen am zweiten Abend ohne Deckung, Abrechnung und Restladung");  // ↳ Die beiden Folgen einer knappen Kasse getrennt belegen.
        Supply(v,"apple",12);Send(v,new(0,id,6));Send(v,new(0,id,6));  // ↳ Zwei echte Transporte befüllen ein Regal vollständig.
        Yes(v.ConfigureCold(id,2,200));v.F.Forecast="rain";  // ↳ Vergleicht zwei aufeinanderfolgende Regentage bei gleicher Last.
        var before=ValleyStore.Encode(v);var quote=v.CoolingPlan().Single();  // ↳ Last 1,98 kWh, davon 0,50 vom Dach, 1,00 aus der Reserve und 0,48 aus dem Netz.
        Check(quote is {Enabled:true,Load:1.98m,Production:.50m,Sun:.50m,Discharge:1m,Recharge:0,After:0,Grid:.48m,Cost:.16m}&&  // ↳ Der Tarif von 34 Cent gilt nur für den Rest aus dem Netz.
            v.CompareCooling(id,200)[2].Room==quote&&v.Forecast(2).Days is [{Cooling:.16m},{Cooling:.50m}]&&before.SequenceEqual(ValleyStore.Encode(v)),"Reserve oder Netz doppelt in der Vorschau");  // ↳ Auch der Stufenvergleich darf den Speicher nicht entladen.
        var limited=Reload(v);Yes(limited.ConfigureCold(id,2,16));  // ↳ Der erste Abend ist gerade noch gedeckt, am zweiten ist der Speicher leer.
        Check(limited.Forecast(2).Days is [{Cooling:.16m},{Cooling:0}]&&limited.ForecastNight() is {Demand:1.98m,Sun:1.50m,Cost:.16m},"Kassenplan am Stromlimit");  // ↳ Nur der wirklich laufende Abend belastet die Kasse.
        Yes(limited.Finish());limited=Reload(limited);  // ↳ Die Entladung muss auch nach dem Laden Bestand haben.
        Check(limited.CoolingPlan().Single() is {Enabled:false,Reason:"Limit überschritten",After:.45m},"Entleerte Reserve und Stromlimit");  // ↳ Der ausgefallene zweite Abend muss den ungenutzten Ertrag speichern.
        Yes(limited.Finish());Check(limited.Ledger.Meter[0] is {Stopped:1,Cost:0}&&limited.Cold(id)!.Battery!.Charge==.45m,"Zweiter Abend am Limit");  // ↳ Bei Stillstand entsteht keine zweite Zahlung.
        var held=Reload(v);Yes(held.SetBatteryHold(id,true));held=Reload(held);  // ↳ Eine bewusst gesperrte Reserve bleibt auch nach Laden geschützt.
        Check(held.CoolingPlan().Single() is {Discharge:0,After:1m,Grid:1.48m,Cost:.50m},"Gehaltene Reserve als Netzersatz gerechnet");  // ↳ Ohne Akku muss das Netz die übrigen 1,48 kWh decken.
        Yes(held.Finish());Check(held.Cold(id)!.Battery is {Hold:true,Charge:1m}&&held.Ledger.Meter[0] is {FromBattery:0,Cost:.50m},"Gehaltene Reserve abgerechnet");  // ↳ Der Ladevorrat bleibt für später erhalten.
        var shortfall=Reload(v);shortfall.F.Money=.15m;var stopped=shortfall.CoolingPlan().Single();  // ↳ Ein Cent unter dem Restbetrag darf den Speicher nicht leeren.
        Check(!stopped.Enabled&&stopped.Cost==.16m&&stopped.Discharge==1m&&stopped.After==1.45m,"Ausfall darf nur die ungenutzte Dachleistung speichern");  // ↳ Aus 0,50 kWh werden bei Stillstand weitere 0,45 kWh.
        static string Hint(Valley farm)=>farm.HeatChain().Links.Single(l=>l.Key=="cooling").Advice;  // ↳ Den tatsächlich sichtbaren Rat der Hitzekette lesen.
        string shortage=Hint(shortfall);  // ↳ Bei zwei Euro Tageslimit fehlt ausschließlich Geld in der Kasse.
        Check(shortage.Contains("Kasse")&&shortage.Contains(Bloom.Euro.Show(.01m))&&!shortage.Contains("Limit"),"Fehlender Cent in der Kühlkasse");  // ↳ Mehr Stromlimit kann den fehlenden Cent nicht ersetzen.
        var reserve=Reload(v);Yes(reserve.SetBatteryHold(id,true));Yes(reserve.ConfigureCold(id,2,15));  // ↳ Selbst mit Freigabe kostet die Nacht noch sechzehn Cent.
        Check(!Hint(reserve).Contains("Reserve nutzen"),"Reserve allein reicht nicht");  // ↳ Bei zu knappem Limit keine wirkungslose Freigabe nahelegen.
        Yes(reserve.ConfigureCold(id,2,16));var unchanged=ValleyStore.Encode(reserve);string tip=Hint(reserve);  // ↳ Ein Cent mehr erlaubt die Freigabe bei unverändertem Wetter.
        Check(tip.Contains("Reserve nutzen")&&tip.Contains(Bloom.Euro.Show(.16m))&&tip.Contains(Bloom.Euro.Show(.50m))&&  // ↳ Preis mit und ohne Entladung im Spielerhinweis vergleichen.
            unchanged.SequenceEqual(ValleyStore.Encode(reserve)),"Kühlrat zur Reserve ohne Vorgriff");  // ↳ Die Hitzekette löst weder Zahlung noch Umschaltung aus.
        Yes(reserve.SetBatteryHold(id,false));Check(reserve.CoolingPlan().Single()==quote,"Empfohlene Reserve deckt das Limit");  // ↳ Erst die manuelle Wahl ermöglicht den bereits geprüften Betrieb.
        Yes(shortfall.Finish());shortfall=Reload(shortfall);  // ↳ Kontrolliert die nicht ausgeführte Kühlung nach dem Tageswechsel.
        Check(shortfall.F.Money==.15m&&shortfall.Cold(id)!.Battery!.Charge==stopped.After&&shortfall.Ledger.Meter[0] is {Usage:0,FromBattery:0,Cost:0,Stopped:1},"Entladung oder Zahlung trotz Stillstand");  // ↳ Nur der mögliche Bedarf steht in der abgelehnten Vorschau.
        decimal money=v.F.Money;Yes(v.Finish());v=Reload(v);  // ↳ Rechnet im unveränderten Hauptversuch die erste aktive Nacht ab.
        Check(v.Ledger.Meter[0] is {Usage:1.98m,Solar:1.50m,FromBattery:1m,Cost:.16m}&&v.Cold(id)!.Battery is {Charge:0}&&  // ↳ Der Eigenverbrauch enthält den entnommenen Akkustrom genau einmal.
            v.F.Money==money-.16m&&v.F.Reports[^1].Log.Expense.GetValueOrDefault("Kühlstrom")==.16m,"Tagesbeleg und Kasse der Solarreserve");  // ↳ Vergleicht Kostenstelle und tatsächlichen Abgang.
        Corrupt(v,w=>w.Ledger.Meter[0]=w.Ledger.Meter[0] with{FromBattery=1.51m});  // ↳ Der Zähler darf keine höhere Entladung als den Eigenstrom ausweisen.
        Console.WriteLine("OK LADEBILANZ · 1 kWh Überschuss, 0,90 kWh gespeichert, 0,10 kWh Verlust, 0,31 Euro Netzwert, Kapazitätsgrenze, 16 Cent Tageslimit und ungültige Ladungen");  // ↳ Die Vergleichsprobe und ihre Grenzen sind im Protokoll einzeln auffindbar.
        Check(v.CoolingPlan().Single() is {Discharge:0,Grid:1.48m,Cost:.50m},"Entleerte Reserve erneut angeboten");  // ↳ Am zweiten Regentag steht nur der Direktstrom zur Verfügung.
        Yes(v.Finish());v=Reload(v);  // ↳ Bestätigt die zweite Rechnung nach Speichern und Laden.
        Check(v.Ledger.Meter[0] is {FromBattery:0,Solar:.50m,Cost:.50m}&&v.F.Money==money-.66m&&  // ↳ Summiert getrennt gerundete Tagesrechnungen.
            v.Cold(id)!.Paid==.66m&&v.Ledger.Energy==3.96m&&v.Ledger.SelfUsed==2m&&v.Ledger.Paid==.66m,"Zwei Nächte mit nur einer Entladung");  // ↳ Prüft die kumulierten Werte zusätzlich zum jüngsten Beleg.
        Console.WriteLine("OK SOLARRESERVE · Kauf, Ladeverlust, Kapazität, Halten, fehlender Cent, einmalige Entladung, 0,16 und 0,50 Euro nach Laden");  // ↳ Meldet nur vollständig abgerechnete Gegenproben.
    }  // ↳ Ende der Speicherprüfung.
    static void CoolingChoices(){  // ↳ Definiert die Aktion CoolingChoices
        PumpReserve();  // ↳ Prüft den Abend mit angeschlossener Pumpe vor den reinen Kühlfällen.
        SolarReserve();  // ↳ Prüft die Stromquelle vor dem Vergleich der Kühlstufen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));  // ↳ Legt a, b vom Typ int an
        Check(v.CompareCooling(-4,200).Length==0&&v.CompareCooling(a,2001).Length==0,"Unbekannter Raum oder falsches Limit");  // ↳ Prüft „Unbekannter Raum oder falsches Limit“
        Supply(v,"carp",8);Send(v,new(0,a,4));Send(v,new(0,b,4));Yes(v.Finish());  // ↳ Ruft Supply auf
        Yes(v.ConfigureCold(a,0,0));v=Reload(v);  // ↳ Ruft Yes mit v.ConfigureCold(a,0,0) auf
        var pair=Reload(v);Yes(pair.ConfigureCold(a,2,0));Yes(pair.ConfigureCold(b,2,0));  // ↳ Zwei belegte Räume stoßen gemeinsam an ihre jeweiligen Tageslimits.
        string advice=pair.HeatChain().Links.Single(l=>l.Key=="cooling").Advice;  // ↳ Ein Rat darf nicht die Behebung beider Stopps versprechen.
        Check(advice.Contains("2 Stopps")&&advice.Contains(pair.DepotName(a)),"Ersten von zwei Kühlstopps nennen");  // ↳ Der zuerst gebaute Schuppen kommt in der Abrechnung zuerst.
        var trial=v.CompareCooling(a,200);  // ↳ Initialisiert trial mit v.CompareCooling(a,200)
        Check(trial.Length==3&&trial[2].Room.Cost>0&&trial[0].Room.Load==0,"Drei Stufen");  // ↳ Prüft „Drei Stufen“
        decimal need=trial[2].Room.Cost;  // ↳ Initialisiert need mit trial[2].Room.Cost
        int cents=(int)(need*100);  // ↳ Initialisiert cents mit (int)(need*100)
        v.F.Money=need;  // ↳ Setzt v.F.Money auf need
        byte[] before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var blocked=v.CompareCooling(a,cents-1)[2];  // ↳ Initialisiert blocked mit v.CompareCooling(a,cents-1)[2]
        var on=v.CompareCooling(a,cents)[2];  // ↳ Initialisiert on mit v.CompareCooling(a,cents)[2]
        Check(!blocked.Room.Enabled&&blocked.OtherStops==0&&blocked.Room.Saved==0,"Ein Cent unter Limit");  // ↳ Prüft „Ein Cent unter Limit“
        Check(on.Room.Enabled&&on.Room.Saved==4&&on.OtherStops==1&&on.Total==need,"Gemeinsame Kasse in Standortfolge");  // ↳ Prüft „Gemeinsame Kasse in Standortfolge“
        Check(v.CompareCooling(a,cents)[0].Total==need&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein Vorgriff");  // ↳ Prüft „Kein Vorgriff“
        v.F.Money=need-.01m;  // ↳ Setzt v.F.Money auf need-.01m
        Check(!v.CompareCooling(a,cents)[2].Room.Enabled,"Fehlender Cent in der Kasse");  // ↳ Prüft „Fehlender Cent in der Kasse“
        v.F.Money=need;  // ↳ Setzt v.F.Money auf need
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            var copy=Reload(v);var option=copy.CompareCooling(a,cents)[i];  // ↳ Initialisiert copy mit Reload(v)
            Yes(copy.ConfigureCold(a,i,cents));  // ↳ Ruft Yes auf
            Check(option.Room==copy.CoolingPlan().Single(r=>r.Site==a),"Gleiche Berechnung");  // ↳ Prüft „Gleiche Berechnung“
            Yes(copy.Finish());copy=Reload(copy);  // ↳ Ruft Yes mit copy.Finish() auf
            Check(copy.F.Money==need-option.Total&&copy.Stored(a)==option.Room.Saved&&  // ↳ Prüft „Nacht, Kasse und gerettete Ware“
                copy.S.Flow!.Meter[0].Stopped==option.OtherStops,"Nacht, Kasse und gerettete Ware");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
        Console.WriteLine("OK KÜHLVERGLEICH · zwei Schuppen, drei Stufen, Grenze auf einen Cent, Kassenfolge, Nacht und Neuladen");  // ↳ Gibt "OK KÜHLVERGLEICH · zwei… aus
    }  // ↳ Ende von CoolingChoices
    static void PartialDelivery(){  // ↳ Prüft die Restmenge einer möglichen Dorfrunde mit den echten Planungsregeln.
        var v=Valley.Create(263);  // ↳ Beginnt vor jedem Einkauf des Tages.
        FarmFixtures.Stock(v,"carrot",6);  // ↳ Sechs einzelne Chargen gleicher Güte sind frei verfügbar.
        var single=new Shipment(0,Valley.Village,6,Mask:1);  // ↳ Zunächst nur die erste Haustür besuchen.
        int need=v.Demand(2);  // ↳ Bestimmt den heutigen Bedarf unabhängig von den Preisen.
        var full=v.PlanFreight(single);  // ↳ Im Ausgangszustand genügt das Geld für den ganzen Bedarf.
        Check(need is >0 and <6&&full.CanStart&&full.Count==need&&full.Remainder==new SaleRemainder(6-need,FreightBlock.Demand),"Bedarf trotz weiterer Ware gedeckt");  // ↳ Eine Teilladung bleibt freigabefähig.
        var first=v.PlanFreight(single with{Limit=1});  // ↳ Eine bewusst begrenzte Menge ist keine Kaufkraftgrenze.
        Check(first is {CanStart:true,Count:1,Remainder:null},"Eigene Mengengrenze");  // ↳ Der Hinweis entfällt bei erfüllter Wunschmenge.
        v.S.People[2].Wallet=first.Value;  // ↳ Das Geld reicht genau für ein Stück an der ersten Tür.
        v=Reload(v);  // ↳ Die lokale Planung nach dem Laden neu ermitteln.
        var before=ValleyStore.Encode(v);  // ↳ Buchungen und Reservierungen vor den Vorschauen festhalten.
        var small=v.PlanFreight(single);  // ↳ Der Preis begrenzt die Ladung vor dem Bedarf.
        Check(small is {CanStart:true,Count:1,Block:FreightBlock.None}&&small.Remainder==new SaleRemainder(5,FreightBlock.Budget),"Preis lässt fünf freie Stück zurück");  // ↳ Der Engpass ist keine Startsperre.
        var focus=v.PlanFreight(single with{Lot=v.S.Lots[0].Id});  // ↳ Die freie Menge einer Einzelcharge getrennt prüfen.
        Check(focus is {Count:1,Remainder:null},"Andere Chargen zählen nicht zur Auswahl");  // ↳ Keine Restwarnung für außerhalb der Auswahl liegende Ware.
        var all=v.PlanFreight(single with{Mask=15});  // ↳ Andere Haushalte können die übrige Ware abnehmen.
        Check(all is {CanStart:true,Count:6,Remainder:null}&&before.SequenceEqual(ValleyStore.Encode(v)),"Neue Auswahl ohne Buchung");  // ↳ Die zusätzliche Abnahme braucht eine eigene Bestätigung.
        var dear=Reload(v);  // ↳ Hält Haushalt, Bedarf und Kassenstand für dieselbe Ware konstant.
        dear.F.Market["carrot"].Interest=1.18;  // ↳ Prüft die obere reguläre Marktnachfrage im getrennten Testhof.
        var dearState=ValleyStore.Encode(dear);  // ↳ Der alte Preis darf keinen Auftrag mehr auslösen.
        Check(dear.Demand(2)==need&&dear.PlanFreight(single).Block==FreightBlock.Budget&&!dear.Send(small).Ok&&  // ↳ Für die bisherige Güte reicht der gleiche Etat nun nicht mehr.
            dearState.SequenceEqual(ValleyStore.Encode(dear)),"Preiswechsel ohne ungewollte Freigabe");  // ↳ Eine Ablehnung bucht keine Ware.
        FarmFixtures.Stock(dear,"carrot",1,quality:0);  // ↳ Nur eine günstigere Güte kommt hinzu.
        var substitute=dear.PlanFreight(single with{Revenue=true});  // ↳ Prüft die teurere Ware zuerst und lässt die günstigere als Ersatz zu.
        Check(substitute is {CanStart:true,Count:1,Remainder.Units:6}&&dear.FindLot(substitute.Lines.Single().Lot)?.Q==0&&  // ↳ Die sechs ursprünglichen Stücke bleiben im Lager.
            substitute.Value<first.Value&&dear.Demand(2)==need,"Günstigere Güte bei gleichem Bedarf");  // ↳ Die Alternative muss aus dem bisherigen Etat bezahlbar sein.
        Work(dear,dear.Send(substitute));dear=Reload(dear);  // ↳ Bestätigt die Alternative und lädt nach der Bezahlung.
        Check(dear.Stock==6&&dear.FreeForSale("carrot",1)==6&&dear.S.People[2].Wallet==first.Value-substitute.Value&&  // ↳ Prüft die Restware und den verbleibenden Etat.
            dear.Pantry(2)==1&&dear.Demand(2)==need-1,"Ersatzkauf, Vorrat und Tagesbedarf");  // ↳ Der Kauf geht einmal in den tatsächlichen Vorrat ein.
        var held=Reload(v);  // ↳ Sperrt eine Charge nur in der Gegenprobe.
        Yes(held.CommitReview(held.PlanReview(held.S.Lots[^1].Id,1)));  // ↳ Eine echte Prüfsperre verhindert die Verladung.
        Check(held.PlanFreight(single).Remainder==new SaleRemainder(4,FreightBlock.Budget),"Gesperrte Ware aus dem Rest ausgeschlossen");  // ↳ Nur freie Stücke gehören zum Hinweis.
        Work(v,v.Send(small));v=Reload(v);  // ↳ Die kleinere Möglichkeit bleibt trotz weiterer Vorschauen ausführbar.
        Check(v.Stock==5&&v.S.People[2].Wallet==0&&v.BudgetOf(2).Single().Farm==small.Value,"Tatsächlicher Rest und Gegenkonto");  // ↳ Die angezeigte Menge muss dem späteren Lager entsprechen.
        Console.WriteLine("OK TEILLADUNG · Bedarf, Kaufkraft, teurere Ware abgelehnt, günstigere Güte geliefert, freie Restmenge nach Laden");  // ↳ Bestätigt die unterschiedlichen Gründe.
    }  // ↳ Ende der Teilladungsprobe.
    static void DispatchChoices(){  // ↳ Definiert die Aktion DispatchChoices
        PartialDelivery();  // ↳ Prüft zunächst mögliche Fahrten mit begrenzter Abnahmemenge.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        var sale=new Shipment(0,Valley.Village,3);  // ↳ Initialisiert sale mit ein neues Objekt vom Typ Shipment
        Check(v.PlanFreight(sale).Block==FreightBlock.Stock&&v.OtherLoads(sale).Length==0,"Keine Ware erfinden");  // ↳ Prüft „Keine Ware erfinden“
        int a=Build(v,new(4,3)),b=Build(v,new(-6,4));  // ↳ Legt a, b vom Typ int an
        int fish=Supply(v,"carp",13);  // ↳ Initialisiert fish mit Supply(v,"carp",13)
        var move=sale with{Target=a,Lot=fish};  // ↳ Initialisiert move mit eine Kopie von sale mit angepassten Werten
        Send(v,move with{Limit=6});Send(v,move with{Limit=6});  // ↳ Ruft Send auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        byte[] start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        var full=v.PlanFreight(move);  // ↳ Initialisiert full mit v.PlanFreight(move)
        var alt=v.OtherLoads(move);  // ↳ Initialisiert alt mit v.OtherLoads(move)
        Check(full.Block==FreightBlock.Full&&alt.Length>0&&alt.All(row=>row.Plan.CanStart),"Volle Zelle");  // ↳ Prüft „Volle Zelle“
        var toB=alt.Single(row=>row.Plan.Options.Target==b).Plan;  // ↳ Initialisiert toB mit alt.Single(row=>row.Plan.Options.Target==b…
        Check(toB.Options==move with{Target=b}&&toB.Count==1&&start.SequenceEqual(ValleyStore.Encode(v)),"Genau die freie Teilcharge");  // ↳ Prüft „Genau die freie Teilcharge“
        var none=sale with{Mask=0};  // ↳ Initialisiert none mit eine Kopie von sale mit angepassten Werten
        Check(v.PlanFreight(none).Block==FreightBlock.Households&&v.OtherLoads(none).Any(o=>o.Plan.Options==sale),"Auswahl bleibt bis Übernahme leer");  // ↳ Prüft „Auswahl bleibt bis Übernahme leer“
        Yes(v.CommitReview(v.PlanReview(fish,1)!));  // ↳ Ruft Yes auf
        var held=ValleyStore.Encode(v);  // ↳ Initialisiert held mit ValleyStore.Encode(v)
        Check(v.PlanFreight(toB.Options).Block==FreightBlock.Inspection&&!v.Send(toB).Ok&&held.SequenceEqual(ValleyStore.Encode(v)),"Prüfsperre nach Angebot");  // ↳ Prüft „Prüfsperre nach Angebot“
        int jar=Supply(v,"apfelmus");  // ↳ Initialisiert jar mit Supply(v,"apfelmus")
        string pack=Valley.Library.Recipes["apfelmus"].Pack!;  // ↳ Initialisiert pack mit Valley.Library.Recipes["apfelmus"].Pack!
        v.Packs.Used[pack]=v.Packs.Bought[pack]=1;v.Packs.Paid=Valley.PackQuote(pack,1);  // ↳ Setzt v.Packs.Used[pack] auf v.Packs.Bought[pack]=1
        Check(v.PlanFreight(move with{Target=b,Lot=jar}).Block==FreightBlock.Unfit,"Glas ohne Kühlgewinn");  // ↳ Prüft „Glas ohne Kühlgewinn“
        var poor=Reload(v);  // ↳ Initialisiert poor mit Reload(v)
        foreach(var buyer in poor.Buyers)buyer.Wallet=0;  // ↳ Verarbeitet jedes buyer aus poor.Buyers
        Check(poor.PlanFreight(sale).Block==FreightBlock.Budget,"Kaufkraft");  // ↳ Prüft „Kaufkraft“
        var satisfied=Reload(v);  // ↳ Initialisiert satisfied mit Reload(v)
        Array.Fill(satisfied.S.Flow!.Bought,5);  // ↳ Ruft Array.Fill auf
        Check(satisfied.PlanFreight(sale).Block==FreightBlock.Demand,"Kein Bedarf");  // ↳ Prüft „Kein Bedarf“
        var saved=ValleyStore.Decode(start);  // ↳ Initialisiert saved mit ValleyStore.Decode(start)
        Work(saved,saved.Send(toB));saved=Reload(saved);  // ↳ Ruft Work auf
        Check(saved.Stored(a)==12&&saved.Stored(b)==1&&saved.Stock==13&&!saved.Send(toB).Ok,"Geprüfter Umweg genau einmal");  // ↳ Prüft „Geprüfter Umweg genau einmal“
        Console.WriteLine("OK TOURALTERNATIVEN · volle Zelle, Teilcharge, Prüfsperre, Kühlbedarf, Nachfrage, Kaufkraft und echte Umlagerung");  // ↳ Gibt "OK TOURALTERNATIVEN · volle… aus
    }  // ↳ Ende von DispatchChoices
}  // ↳ Ende von LogisticsTests
