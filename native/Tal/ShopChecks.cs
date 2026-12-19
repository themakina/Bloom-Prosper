using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> SettleAndCarry(string back=""){  // ↳ Definiert SettleAndCarry mit Rückgabetyp IEnumerable<int>
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Fachmarkt bezahlen“ im Test aus
        Must(V.PendingPurchase is {OnBoard:0,Delivered:0},"Ware muss am Markt warten");  // ↳ Prüft „Ware muss am Markt warten“
        Hit("Abholung starten");Drain();yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        Must(V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Ware ins Haus");  // ↳ Prüft „Ware ins Haus“
        World.Follow=false;  // ↳ Setzt World.Follow auf false
        if(back!=""){Open(back);yield return 0;}  // ↳ Führt den Zweig aus, wenn back!=""
    }  // ↳ Ende von SettleAndCarry
    IEnumerable<int> SeedReturnChecks(){  // ↳ Prüft die Rückkehr über die tatsächlichen Schaltflächen nach einem Einkauf.
        phase="Saatplan";LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Verwendet einen eigenen Testhof.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet anlegen");Drain();  // ↳ Bereitet zwei unterschiedlich große Bereiche vor.
        int left=V.At(new(0,0))!.Id;Must(V.SplitBed(left,false,1).Ok,"Beet teilen");  // ↳ Der kleinere Bereich erhält die erste Kennung.
        int right=V.At(new(3,0))!.Id;Crop="pea";Density=1;Inspect(right,true);yield return 0;  // ↳ Wählt den großen Bereich und das enge Muster.
        Hit("Saatgut wählen");yield return 0;Hit("Saatgut nachkaufen");yield return 0;  // ↳ Merkt den Bereich über den Beetinspektor.
        Must(V.Diary.Sowing?.Site==right&&!Ui.HasAction("Aussaat freigeben"),"Keine Saat am Hof");  // ↳ Ohne Vorrat darf kein Auftrag entstehen.
        Hit("Saatliste prüfen");yield return 0;  // ↳ Öffnet den passenden Sechserpack ohne Kauf.
        Must(V.PendingPurchase==null&&V.InStore("pea")==0,"Liste ist kein Auftrag");  // ↳ Kontrolliert den unverbindlichen Einkaufsentwurf.
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Bezahlt über die Kasse und holt die Saat ab.
        decimal balance=V.F.Money;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Startet nach der Entladung neu.
        Crop="radish";Density=0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Ein abweichender Menüzustand muss dem gemerkten Entwurf weichen.
        Must(Crop=="pea"&&Density==1&&Selected==right&&V.FreeSeed("pea")==6&&!V.Busy,"Rückkehr zur Teilfläche");  // ↳ Nur die Vorschau ist aktiv.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Gibt einmal den Auftrag für die ausgesuchte Teilfläche.
        Must(V.F.Find(right) is {Crop:"pea",Density:1}&&V.F.Find(left)?.Crop==""&&V.F.Money==balance&&V.Diary.Sowing==null,"Bereich und Kassenstand");  // ↳ Lässt die Nachbarfläche frei.
        GD.Print("OK SAATPLAN 3D · Bereich wählen, Sechserpack prüfen, bezahlen, abholen, laden, Saatplan öffnen und nur rechts dicht säen");  // ↳ Meldet die vollständige Bedienfolge.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> SeedPartChecks(){  // ↳ Prüft die Rückkehr über den Nutzungslink der noch ausstehenden Packung.
        phase="Saat nach Teilabholung";LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Verwendet einen eigenen Hof ohne gespeicherte Liste.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet für zwei Fahrten");Drain();  // ↳ Bereitet die Teilfläche vor.
        int left=V.At(new(0,0))!.Id;Must(V.SplitBed(left,false,1).Ok,"Teilung vor dem Einkauf");  // ↳ Links bleibt die kleinere Fläche frei.
        int right=V.At(new(3,0))!.Id;Must(V.RememberSowing(right,"pea",1).Ok,"Dichte Aussaat merken");  // ↳ Der rechte Bereich braucht sechs Portionen.
        var bill=V.QuoteBasket([new("pea",1),new("compost",3),new("bulk.pea",1)]);  // ↳ Die Handladung trennt Einzelportion und Großpackung.
        Must(V.Checkout(bill).Ok&&V.CollectGoods(repeat:false).Ok,"Erste Ladung abholen");Drain();  // ↳ Die zweite Ladung wartet bezahlt am Markt.
        decimal balance=V.F.Money;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ladestand und Zahlung müssen bestehen bleiben.
        Crop="radish";Density=0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Eine fremde Saatwahl darf den Merkzettel nicht ersetzen.
        Must(V.ReviewSowing().Demand is {Free:1,Ordered:6,Missing:0}&&!Ui.HasAction("Aussaat freigeben")&&!Ui.HasAction("Saatliste prüfen"),"Teilabholung vor Freigabe");  // ↳ Weder neu bestellen noch vorzeitig säen.
        Hit("Transport und Ausgabe");yield return 0;  // ↳ Öffnet den Fachmarkt über den gemerkten Saatplan.
        Must(Ui.HasAction("Nutzung bulk.pea")&&Ui.HasAction("Abholung starten"),"Noch offene Sechserpackung im Fachmarkt");  // ↳ Die Einzelportion ist bereits am Hof.
        Hit("Nutzung bulk.pea");yield return 0;  // ↳ Der Artikel muss unmittelbar zum richtigen Bereich zurückführen.
        Must(Selected==right&&Crop=="pea"&&Density==1&&V.F.Money==balance&&!V.Busy,"Rückweg ohne neue Zahlung oder Fahrt");  // ↳ Die Auswahl allein löst keine Buchung aus.
        Hit("Transport und Ausgabe");yield return 0;Hit("Abholung starten");Drain();yield return 0;  // ↳ Erst jetzt wird die Restabholung freigegeben.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;SwitchTool("sow");yield return 0;Hit("Saatplan öffnen");yield return 0;  // ↳ Nach dem zweiten Laden gibt es keine offene Fracht mehr.
        Must(V.PendingPurchase==null&&!Ui.HasAction("Transport und Ausgabe")&&V.FreeSeed("pea")==7,"Lieferung abgeschlossen");  // ↳ Veraltete Transportwege dürfen nicht angeboten werden.
        Hit("Aussaat freigeben");Drain();yield return 0;  // ↳ Der Handgriff beansprucht sechs Portionen im gewählten Bereich.
        Must(V.F.Find(right) is {Crop:"pea",Density:1}&&V.F.Find(left)?.Crop==""&&V.FreeSeed("pea")==1&&V.F.Money==balance,"Teilabholung und Saatrest");  // ↳ Die freie Einzelportion bleibt am Hof.
        GD.Print("OK SAATREST 3D · Einzelportion am Hof, offene Sechserpackung, Rückweg, zweite Abholung, zweimal geladen und nur rechts gesät");  // ↳ Kennzeichnet die vollständige Rückkehr.
    }  // ↳ Ende der Probe nach Teilabholung.
    IEnumerable<int> SmallerMarketChecks(){  // ↳ Prüft die Auswahl im echten Handelsfenster vor der Freigabe.
        phase="Teilmenge am Dorfmarkt";  // ↳ Ordnet mögliche Bedienfehler dem richtigen Fenster zu.
        foreach(int n in new[]{0,3,1,2}){  // ↳ Prüft fehlenden, vollen und knapp ausreichenden Etat.
            var farm=Valley.Create(263);  // ↳ Gleiche Ware und Preise bei wechselnden Geldbörsen verwenden.
            decimal price=farm.Game.Value("carrot",1,n);  // ↳ Ein Haushalt kann genau diese Anzahl bezahlen.
            foreach(var buyer in farm.Buyers)buyer.Wallet=buyer.Id==2?price:0;  // ↳ Ein Zusammenlegen der Etats ausschließen.
            farm.F.Bag["carrot"][1]=3;  // ↳ Drei frei verfügbare Möhren bereitstellen.
            for(int i=0;i<3;i++)farm.S.Lots.Add(new(farm.F.Next++,"carrot",1,1,1,Valley.ShelfLife("carrot")));  // ↳ Gültige einzelne Chargen anlegen.
            LoadWorld(farm);yield return 0;  // ↳ Der Wechsel muss alte Preisvorschläge verwerfen.
            Open("shop");yield return 0;Hit("Charge carrot 1");yield return 0;  // ↳ Die ganze Menge im Handel auswählen.
            Must(Amount==3&&Ui.HasAction("Teilmenge wählen")==(n is 1 or 2)&&Ui.HasAction("Zum Markt bringen")==(n==3),"Teilmenge passend zum Etat");  // ↳ Keine falsche Freigabe bei leerer oder voller Geldbörse.
            if(n is 0 or 3)continue;  // ↳ Nur die beiden Teillieferungen tatsächlich ausführen.
            var before=ValleyStore.Encode(V);decimal cash=V.F.Money;  // ↳ Geld und Vorrat vor der Auswahl sichern.
            Hit("Teilmenge wählen");yield return 0;  // ↳ Die angezeigte Menge übernehmen.
            Must(Amount==n&&Ui.HasAction("Zum Markt bringen")&&!Ui.HasAction("Teilmenge wählen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau ohne Auftrag");  // ↳ Nur der Regler darf sich ändern.
            Hit("Zum Markt bringen");yield return 0;  // ↳ Erst nach Bestätigung zum Markt aufbrechen.
            Must(V.Busy&&V.F.Money==cash&&V.Stock==3,"Keine Vorabzahlung");  // ↳ Die Übergabe abwarten.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Den Auftrag im geladenen Spiel abschließen.
            Must(V.Stock==3-n&&V.F.Money==cash+price&&V.S.People[2].Wallet==0&&V.BudgetOf(2).Single().Farm==price,"Restbestand und Gegenkonto");  // ↳ Nur die gewählte Menge darf bezahlt sein.
        }  // ↳ Ende der vier Etatgrenzen.
        GD.Print("OK TEILMENGE 3D · 0 bis 3 Stück · Auswahl ohne Buchung · Freigabe, Laden, Rest und Gegenkonto");  // ↳ Bestätigt die Bedienfolge.
    }  // ↳ Ende der Marktprobe.
    IEnumerable<int> FlowerChecks(){
        phase="Floristik";
        var farm=Valley.Create(263);
        farm.F.Money=250;
        Must(farm.Build("stand",new Cell(0,5)).Ok,"Eigener Hofstand");
        foreach(var buyer in farm.Buyers)buyer.Wallet=200;
        const string key="sunflower";
        farm.F.House[key][1]=3;
        for(int i=0;i<3;i++)farm.S.Lots.Add(new(farm.F.Next++,key,1,1,1,Valley.ShelfLife(key)));
        LoadWorld(farm);yield return 0;
        var before=ValleyStore.Encode(V);
        Open("shop");yield return 0;Hit("Charge sunflower 1");yield return 0;
        int controls=Ui.AuditPremium();
        Hit("Floristik");yield return 0;yield return 0;
        controls+=Ui.AuditPremium();
        Must(Ui.HasAction("Strauß binden")&&before.SequenceEqual(ValleyStore.Encode(V)),"Vorschau frei");
        KeyPress(Key.Escape);yield return 0;
        Must(Panel=="shop"&&Ui.HasAction("Floristik")&&before.SequenceEqual(ValleyStore.Encode(V)),"Zurück zur Auswahl");
        Hit("Floristik");yield return 0;Hit("Strauß binden");yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Binding}&&V.FreeForSale(key,1)==0,"Alle Stiele reserviert");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Bound},"Auftrag nach Laden ausgeführt");
        Open("shop");yield return 0;Hit("Floristik");yield return 0;yield return 0;
        controls+=Ui.AuditPremium();
        int stall=V.S.Sites.Single(site=>site.Kind=="stand").Id;
        var quote=V.BouquetOffer(stall)!;
        Must(quote!=null&&Ui.HasAction("Strauß verkaufen")&&Ui.HasAction("Strauß lösen"),"Verkauf oder Freigabe");
        decimal money=V.F.Money;
        Hit("Strauß verkaufen");yield return 0;
        Must(V.S.Bouquet is {Phase:BouquetPhase.Transit}&&money==V.F.Money,"Kein Vorschuss");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;
        Must(V.S.Bouquet==null&&V.Stock==0&&V.F.Money==money+quote!.Price&&V.Pantry(quote.Buyer)==0,"Blumen bezahlt und nicht verzehrt");
        GD.Print($"OK FLORISTIK 3D · drei Sonnenblumen, Vorschau, Esc, Binden und Verkauf nach Laden, {controls} Bedienflächen");
    }
    IEnumerable<int> RemainderChecks(){  // ↳ Prüft die Entscheidung zwischen einer kleinen Runde und einer größeren Auswahl.
        phase="Teilladung im Tourplan";  // ↳ Ordnet mögliche Bedienfehler der Vorschau zu.
        var farm=Valley.Create(263);  // ↳ Beginnt mit allen vier Haushalten.
        farm.F.Bag["carrot"][1]=6;  // ↳ Die Ware füllt eine Handladung.
        for(int i=0;i<6;i++)farm.S.Lots.Add(new(farm.F.Next++,"carrot",1,1,1,Valley.ShelfLife("carrot")));  // ↳ Jeder Zugang erhält seine eigene Herkunft.
        farm.S.People[2].Wallet=farm.PlanFreight(new(0,Valley.Village,1,Mask:1)).Value;  // ↳ Die erste Tür kann genau ein Stück abnehmen.
        LoadWorld(farm);yield return 0;  // ↳ Erneuert auch den vorherigen Entwurf.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;  // ↳ Der Handelsweg führt direkt zur Planung.
        var before=ValleyStore.Encode(V);  // ↳ Der Vergleich darf weder reservieren noch verkaufen.
        foreach(int id in new[]{3,4,5}){  // ↳ Schränkt die Vorschau auf eine Tür ein.
            Ui.Widget<CheckButton>("tour.b"+id).ButtonPressed=false;yield return 0;  // ↳ Verwendet dieselben Schalter wie im Spiel.
        }  // ↳ Ende der Haushaltswahl.
        Must(Ui.TourLimitNote=="Kaufkraft begrenzt · 5 Stück übrig"&&Ui.HasAction("Dorfrunde starten"),"Begründete, freigabefähige Teilladung");  // ↳ Der Ladeschein nennt keine einzelnen Geldbeträge.
        Ui.AuditPremium();Hit("Alle Haushalte prüfen");yield return 0;yield return 0;  // ↳ Aktiviert die übrigen Haushalte ohne die Fahrt zu starten.
        Must(Ui.TourLimitNote==""&&!Ui.HasAction("Alle Haushalte prüfen")&&Enumerable.Range(2,4).All(i=>Ui.Widget<CheckButton>("tour.b"+i).ButtonPressed)&&  // ↳ Nach der Erweiterung entfällt der alte Hinweis.
            before.SequenceEqual(ValleyStore.Encode(V)),"Geänderte Auswahl ohne Reservierung");  // ↳ Der gesamte Hof bleibt unverändert.
        Hit("Dorfrunde starten");yield return 0;  // ↳ Erst die ausdrückliche Bestätigung vergibt die Fahrt.
        Must(V.Trip is {Units:6},"Sechs Stück für die erweiterte Auswahl");  // ↳ Die alte Teilmenge darf nicht übernommen werden.
        Drain();yield return 0;  // ↳ Wartet alle tatsächlichen Übergaben ab.
        Must(V.Trip==null&&V.Stock==0,"Ware nach der Dorfrunde vollständig abgesetzt");  // ↳ Kontrolliert den realen Abgang.
        GD.Print("OK TEILLADUNG 3D · fünf Stück übrig, Haushalte erweitern, sechs Stück erst nach Freigabe ausliefern");  // ↳ Bestätigt die vollständige Bedienfolge.
    }  // ↳ Ende der Bedienprobe für Teilladungen.
    IEnumerable<int> ShopChecks(){  // ↳ Definiert ShopChecks mit Rückgabetyp IEnumerable<int>
        foreach(var frame in FlowerChecks())yield return frame;
        foreach(var frame in RemainderChecks())yield return frame;  // ↳ Prüft die alternative Abnahme über die Dorfrunde.
        foreach(var frame in SmallerMarketChecks())yield return frame;  // ↳ Prüft den Weg zur Teilmenge vor dem Fachmarkteinkauf.
        foreach(var frame in SeedPartChecks())yield return frame;  // ↳ Prüft den Rückweg bei gemischten Packungen.
        foreach(var frame in SeedReturnChecks())yield return frame;  // ↳ Prüft zunächst die unterbrochene Aussaat.
        phase="Fachmarkt";  // ↳ Setzt phase auf "Fachmarkt"
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Inspect(V.Market.Id,true);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
        var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("retail.search")
        search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");yield return 0;  // ↳ Setzt search.Text auf "Erbse"
        Hit("Artikel pea");yield return 0;Hit("Artikel merken");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
        Hit("Liste speichern");yield return 0;  // ↳ Löst „Liste speichern“ im Test aus
        Must(V.InStore("pea")==0&&V.F.Money==32&&V.S.Retail!.Stars.Contains("pea"),"Nur Liste");  // ↳ Prüft „Nur Liste“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Position pea");yield return 0;Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Löst „Position pea“ im Test aus
        decimal balance=V.F.Money;  // ↳ Initialisiert balance mit V.F.Money
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.FreeSeed("pea")==0&&World.ParcelAt(V.Market.Id)&&!Ui.HasAction("Fachmarkt bezahlen"),"Übergabeort");  // ↳ Prüft „Übergabeort“
        Hit("Abholung starten");yield return 0;  // ↳ Löst „Abholung starten“ im Test aus
        for(int i=0;i<2000&&V.PendingPurchase is {OnBoard:0};i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&V.PendingPurchase is {OnBoard:0}
        V.Advance(.75);World.Display(V,0,true);  // ↳ Rückt die Simulation um .75 vor
        Must(V.PendingPurchase is {OnBoard:1}&&!World.ParcelAt(V.Market.Id)&&V.FreeSeed("pea")==0,"Einkauf in Bewegung");  // ↳ Prüft „Einkauf in Bewegung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.FreeSeed("pea")==1&&V.F.Money==balance&&V.PendingPurchase==null&&V.Player.At==V.Home.Door,"Entladen nach Laden");  // ↳ Prüft „Entladen nach Laden“
        GD.Print("OK FACHMARKT 3D · Dorfplatz → Suche → Merken → gespeicherte Liste → Kasse → Paket am Schalter → Heimweg → Neuladen → Hauslager");  // ↳ Gibt "OK FACHMARKT 3D · Dorfplatz →… aus
        foreach(var frame in BasketPriceChecks())yield return frame;  // ↳ Kontrolliert die Preise vor dem Direktkauf.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Bauen");yield return 0;Hit("Hofleuchte");yield return 0;Hit("Bausatz planen");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry()
        Must(V.F.Money==20.80m&&V.InStore("lamp")==1,"Bausatzpreis");  // ↳ Prüft „Bausatzpreis“
        Must(V.Build("lamp",new(0,0)).Ok&&V.F.Money==20.80m,"Leuchtenmontage");  // ↳ Prüft „Leuchtenmontage“
        var lamp=V.At(new(0,0))!;  // ↳ Initialisiert lamp mit V.At(new(0,0))!
        V.F.Minutes=1320;World.Display(V,0,true);  // ↳ Setzt V.F.Minutes auf 1320
        Must(World.Bulb(lamp.Id),"Hoflicht fehlt");  // ↳ Prüft „Hoflicht fehlt“
        Inspect(lamp.Id,false);yield return 0;Hit("Leuchtenschalter");  // ↳ Ruft Inspect auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();World.Display(V,0,true);  // ↳ Ruft LoadWorld auf
        Must(!World.Bulb(lamp.Id)&&V.S.Lights,"Einzelschalter");  // ↳ Prüft „Einzelschalter“
        V.F.Money=200;Must(V.Build("pump",new(0,3)).Ok,"Station");  // ↳ Setzt V.F.Money auf 200
        int pump=V.Pump!.Id;  // ↳ Initialisiert pump mit V.Pump!.Id
        Inspect(pump,true);yield return 0;Hit("Regenzulauf");Drain();  // ↳ Ruft Inspect auf
        V.F.Forecast="rain";Must(V.Finish().Ok,"Tageswechsel");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(!V.Connected(pump)&&V.S.Water.Reserve==0&&World.TapAngle(pump)>1.5f,"Sperrventil und Hebelstellung");  // ↳ Prüft „Sperrventil und Hebelstellung“
        Must(V.SetFixture(pump,true).Ok,"Zulauf öffnen");Drain();  // ↳ Prüft „Zulauf öffnen“
        V.F.Forecast="rain";Must(V.Finish().Ok,"Regen");  // ↳ Setzt V.F.Forecast auf "rain"
        World.Display(V,0,true);  // ↳ Ruft World.Display auf
        Must(V.S.Water.Reserve==24&&World.TapAngle(pump)==0,"Fangmenge und Stellung");  // ↳ Prüft „Fangmenge und Stellung“
        GD.Print("OK OBJEKTE · Lampenbausatz 11,20 € · nach Laden einzeln ausgeschaltet · Ventil geschlossen 0 l, offen 24 l bei Regen");  // ↳ Gibt "OK OBJEKTE · Lampenbausatz 11… aus
    }  // ↳ Ende von ShopChecks
    IEnumerable<int> BasketPriceChecks(){  // ↳ Erwartet nachvollziehbare Preisanteile einer echten Bestellung.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Genug Guthaben auch für den Wechsel der Rabattstufe.
        Must(v.SaveBasket([new("carrot",5),new("lamp",1)]).Ok,"Fünf Portionen für die Preisprüfung");  // ↳ Nur die erste der beiden Positionen erreicht die Mengenstaffel.
        LoadWorld(v);yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;yield return 0;  // ↳ Öffnet die gespeicherte Liste über den Handel.
        Must(Ui.HasAction("Position carrot")&&Ui.HasAction("Fachmarkt bezahlen"),"Bestellbare Menge liegt im Warenkorb");  // ↳ Trennt den fehlenden Preisweg von einer Kaufsperre.
        Must(Ui.HasAction("Warenkorbpreise"),"Staffel und Angebotsabzug vor dem Kauf erklären");  // ↳ Die Gesamtsumme allein begründet noch keinen Abzug.
        var before=ValleyStore.Encode(V);  // ↳ Vor dem Kauf dürfen weder Ware noch Geld abgehen.
        int controls=Ui.AuditPremium();  // ↳ Der Preisverweis muss neben der Seitenauswahl erreichbar sein.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Öffnet die erste Position.
        Must(Ui.BasketPriceView==(5,33.25m,44.45m)&&!Ui.HasAction("Fachmarkt bezahlen"),"Fünferstaffel und Bausatz ohne Kauf");  // ↳ Beide Preise zusammen ergeben den angezeigten Warenkorb.
        controls+=Ui.AuditPremium();Hit("Preisposition lamp");yield return 0;  // ↳ Die Auswahl wechselt ohne Änderung der Liste.
        Must(Ui.BasketPriceView==(1,11.20m,44.45m),"Leuchte ohne Saatrabatt");  // ↳ Keine Übertragung der Preisstaffel auf einen anderen Artikel.
        Hit("Zurück zum Warenkorb");yield return 0;yield return 0;  // ↳ Die ursprüngliche Produktauswahl bleibt erhalten.
        Ui.Widget<HSlider>("retail.count").Value=10;yield return 0;yield return 0;  // ↳ Ändert zunächst nur die noch unbestätigte Menge.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Erklärt nur die im Warenkorb übernommene Menge.
        Must(Ui.BasketPriceView==(5,33.25m,44.45m),"Mengenentwurf ist keine Listenänderung");  // ↳ Der Regler allein darf die Rechnung nicht verändern.
        Hit("Zurück zum Warenkorb");yield return 0;yield return 0;Hit("Auf die Liste");yield return 0;yield return 0;  // ↳ Übernimmt zehn Portionen ausdrücklich.
        Hit("Warenkorbpreise");yield return 0;yield return 0;  // ↳ Prüft die geänderte Liste vor Bestätigung erneut.
        Must(Ui.BasketPriceView==(10,63m,74.20m)&&before.SequenceEqual(ValleyStore.Encode(V)),"Zehnerstaffel ohne Buchung");  // ↳ Der frühere Rabatt darf nicht zusätzlich abgezogen werden.
        V.F.Money=1;yield return 0;yield return 0;  // ↳ Entzieht vor Bestätigung die Deckung.
        Must(Ui.BasketPriceView==default&&!Ui.HasAction("Warenkorbpreise")&&!Ui.HasAction("Fachmarkt bezahlen"),"Kein gültiges Angebot nach Kassenänderung");  // ↳ Eine gesperrte Liste erhält keine veralteten Preise.
        V.F.Money=200;yield return 0;yield return 0;  // ↳ Stellt die Deckung für die aktuelle Bestellung wieder her.
        Hit("Fachmarkt bezahlen");yield return 0;  // ↳ Bezahlt nur über die ursprüngliche Bestellaktion.
        Must(V.F.Money==125.80m&&V.PendingPurchase?.Lines.Sum(l=>l.Price)==74.20m&&!Ui.HasAction("Warenkorbpreise"),"Genau die bestätigte Liste bezahlt");  // ↳ Der bezahlte Beleg wird nicht mit heutigen Preisen neu erklärt.
        LoadWorld(Valley.Create(263));yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Prüft den leeren Start ohne Übernahme alter Einzelpreise.
        Must(!Ui.HasAction("Warenkorbpreise")&&!Ui.HasAction("Fachmarkt bezahlen"),"Leerer Warenkorb ohne Bestellpreis");  // ↳ Kein Zugriff auf die vorige Liste.
        v=Valley.Create(263);v.F.Money=500;  // ↳ Öffnet eine mehrseitige Einkaufsliste am Vortag des ersten Saatangebots.
        var deal=Enumerable.Range(1,40).Select(v.OfferOfWindow).First(o=>o is {Supplier.Key:"saat"})!;  // ↳ Nutzt den bestehenden Kalender ohne eine Aktion zu erfinden.
        while(v.F.Day<deal.From-1)Must(v.Finish().Ok,"Tag vor dem Saatangebot");  // ↳ Erreicht den letzten Tag zum regulären Listenpreis.
        Must(v.SaveBasket([new("radish",1),new("lettuce",1),new("tomato",1),new("berry",1),new("pumpkin",1),new("lavender",1),new("carrot",5)]).Ok,"Sieben Preispositionen");  // ↳ Die letzte Position kombiniert beide Rabattarten.
        LoadWorld(v);yield return 0;Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Wählt die identische Liste vor und nach dem Angebot.
        Hit("Warenkorbpreise");yield return 0;yield return 0;controls+=Ui.AuditPremium();  // ↳ Prüft die zusätzlichen Flächen zum Blättern.
        Hit("Positionen weiter");yield return 0;Must(Ui.BasketPriceView.Price==33.25m,"Fünferstaffel vor Angebotsbeginn");  // ↳ Die zweite Seite enthält die fünf Saatportionen.
        Must(V.Finish().Ok,"Wechsel zum Angebotstag");ObserveHof();yield return 0;yield return 0;  // ↳ Eine offene Erklärung muss nach Mitternacht verfallen.
        Must(Ui.BasketPriceView==default&&Ui.HasAction("Warenkorbpreise"),"Preiswechsel schließt alte Erklärung");  // ↳ Die neue Rechnung ist erst nach erneuter Auswahl sichtbar.
        Hit("Warenkorbpreise");yield return 0;Hit("Positionen weiter");yield return 0;  // ↳ Öffnet dieselbe Position unter den neuen Bedingungen.
        Must(Ui.BasketPriceView.Price==Bloom.Euro.Round(33.25m*(100-deal.Percent)/100)&&Ui.BasketPriceView.Price<33.25m,"Tagesangebot nach der Staffel");  // ↳ Der Rabatt mindert die bereits gestaffelte Position.
        GD.Print("OK WARENKORBPREIS 3D · 5 auf 10 Portionen, 44,45 € auf 74,20 €, Kassenänderung, leere Liste, Angebot auf Seite 2, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die gültigen Bedienwege der Vorschau.
    }  // ↳ Ende der Probe zur Preisstaffel.
}  // ↳ Ende von Main
