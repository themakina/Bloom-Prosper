using Tal;  // ↳ Importiert Tal

// Same account and same perishable goods before the forecast and on waking.
public static partial class LogisticsTests  // ↳ Definiert die Klasse LogisticsTests
{  // ↳ Beginn von LogisticsTests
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
