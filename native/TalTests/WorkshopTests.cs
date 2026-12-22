using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände und Lagerchargen.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Focused cases inject a counted warehouse. The companion Godot playthrough
// earns its cash and grows the fruit for its kitchen from an empty starter lot.
public static class WorkshopTests  // ↳ Definiert die Klasse WorkshopTests
{  // ↳ Beginn von WorkshopTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Einkochküche · "+detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Wait(Valley v){  // ↳ Definiert die Aktion Wait
        for(int i=0;i<2000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&(v.Busy||v.Player.Next!=null||v…
        Check(!v.Busy,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Wait
    static void Bad(Valley v,Action<Valley> edit){  // ↳ Definiert die Aktion Bad
        var copy=Reload(v);edit(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Ungültige Küche akzeptiert.");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Bad
    static Valley Kitchen(){  // ↳ Definiert Kitchen mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Do(v.Build("kitchen",new(4,1)));return v;  // ↳ Ruft Do auf
    }  // ↳ Ende von Kitchen

    static void RecipeChecks(){  // ↳ Definiert die Aktion RecipeChecks
        int cases=0;  // ↳ Initialisiert cases mit 0
        var v=Kitchen();int id=v.S.Workshops.Single().Id;  // ↳ Initialisiert v mit Kitchen()
        foreach(var (key,g) in Valley.Content.Goods.Where(x=>Valley.Content.Recipe(x.Key))){  // ↳ Setzt RecipeChecks fort
            for(int q=0;q<3;q++){  // ↳ Wiederholt den Schritt, solange q<3
                var world=Reload(v);SkillTests.Learn(world,key);  // ↳ Hof aus dem Speicher, bei einem Hausrezept mit dessen Küchenstufe (BP-070.08).
                var before=ValleyStore.Encode(world);  // ↳ Initialisiert before mit ValleyStore.Encode(world)
                var empty=world.CheckCooking(id,key,q);  // ↳ Initialisiert empty mit world.CheckCooking(id,key,q)
                Check(empty.Block!=""&&empty.Free==0&&!world.Prepare(id,key,q).Ok&&before.SequenceEqual(ValleyStore.Encode(world)),"leer "+key);  // ↳ Prüft empty.Block!=""&&empty.Free=…
                Stock(world,g.Input,g.Count,q);  // ↳ Ruft Stock auf
                if(g.RequiresContainer){  // ↳ Führt den Zweig aus, wenn g.RequiresContainer
                    Check(world.CheckCooking(id,key,q).Empty==0,"fehlendes Gebinde");  // ↳ Prüft „fehlendes Gebinde“
                    Do(world.BuyPacks(Valley.Library.Recipes[key].Pack,1));  // ↳ Ruft Do auf
                }  // ↳ Ende von Bedingung g.RequiresContainer
                world.F.Money=g.Cost-.01m;  // ↳ Setzt world.F.Money auf g.Cost-.01m
                Check(world.CheckCooking(id,key,q).Shortfall==.01m&&!world.Prepare(id,key,q).Ok,"Kochkosten");  // ↳ Prüft „Kochkosten“
                world.F.Money=g.Cost;  // ↳ Setzt world.F.Money auf g.Cost
                var water=world.S.Water;water.Can=.5m;water.Well=1.49m;  // ↳ Initialisiert water mit world.S.Water
                Check(world.CheckCooking(id,key,q).Water==1.99m&&!world.Prepare(id,key,q).Ok,"Wasseranteil");  // ↳ Prüft „Wasseranteil“
                water.Well=1.5m;  // ↳ Setzt water.Well auf 1.5m
                var ready=world.CheckCooking(id,key,q);  // ↳ Initialisiert ready mit world.CheckCooking(id,key,q)
                Check(ready.Block==""&&ready.Free==g.Count&&ready.Slots==3,"Start "+key);  // ↳ Prüft ready.Block==""&&ready.Free==g…
                Do(world.Prepare(id,key,q));  // ↳ Ruft Do auf
                Check(world.CheckCooking(id,key,q).Block!=""&&!world.Prepare(id,key,q).Ok,"Doppelstart");  // ↳ Prüft „Doppelstart“
                world.Cancel();Wait(world);  // ↳ Ruft world.Cancel auf
                Check(world.F.Money==g.Cost&&world.Stock==g.Count&&world.CheckCooking(id,key,q)==ready,"Abbruch");  // ↳ Prüft „Abbruch“
                cases++;  // ↳ Erhöht cases um eins
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von RecipeChecks
        Stock(v,"berry",4);  // ↳ Ruft Stock auf
        v.S.Lots[0]=v.S.Lots[0] with{Store=999};  // ↳ Setzt v.S.Lots[0] auf eine Kopie von v.S.Lots[0] mit angepassten Werten
        v.S.Lots[1]=v.S.Lots[1] with{HeldSince=1};  // ↳ Setzt v.S.Lots[1] auf eine Kopie von v.S.Lots[1] mit angepassten Werten
        var mix=v.CheckCooking(id,"jam",1);  // ↳ Initialisiert mix mit v.CheckCooking(id,"jam",1)
        Check(mix is {Away:1,Bound:1,Free:2}&&mix.Free==v.FreeIngredient("berry",1),"nicht am Haus frei");  // ↳ Prüft „nicht am Haus frei“
        Check(v.CheckCooking(-1,"jam",1).Block!=""&&v.CheckCooking(id,"jam",3).Block!="","Ziel und Güte");  // ↳ Prüft „Ziel und Güte“
        Console.WriteLine($"OK REZEPTPRÜFUNG · {cases} Rezept-Güte-Paare, 1 Cent, 0,01 l, Gebinde, Bindung und Abbruch");  // ↳ Gibt $"OK REZEPTPRÜFUNG · {cases}… aus
    }  // ↳ Ende von RecipeChecks

    static void LotChoiceChecks(){  // ↳ Vergleicht die tatsächlichen Verwendungsmöglichkeiten je Charge.
        var v=Kitchen();Stock(v,"pea",1);  // ↳ Eine einzelne Erbse reicht für eine Lieferung, aber nicht für Suppe.
        int id=v.S.Lots.Single().Id;  // ↳ Alle Entscheidungen beziehen sich auf genau diese eine Erbse.
        Stock(v,"pea",1,2);  // ↳ Die zweite Erbse gehört zunächst einer anderen Güte an.
        Check(v.CompareLot(id).Cook is {Free:1,Need:2,Block.Length:>0},"Küche vermischt Güten");  // ↳ Der Herd darf die bessere Ware nicht ungefragt verwenden.
        Stock(v,"pea",1);  // ↳ Eine weitere Charge derselben Güte deckt den Bedarf.
        int other=v.S.Lots.Last().Id;  // ↳ Erwartet diese zweite Herkunft im fertigen Gericht.
        var raw=ValleyStore.Encode(v);var offer=v.CompareLot(id);  // ↳ Vergleicht auch Zeit, Geld und Aufträge vor und nach der Auskunft.
        Check(offer.Delivery is {CanStart:true,Count:1,Value:>0,Minutes:>0} plan&&plan.Lines.Single().Lot==id,"falsche Lieferung");  // ↳ Nur die gewählte Charge erhält ein konkretes Angebot.
        Check(offer.Cook is {Recipe:"peasoup",Need:2,WaterNeed:2,Slots:3,Nights:1,Keep:14,Cost:2.75m,Block:""} pot&&  // ↳ Prüft das Rezept ohne fiktiven Verkaufserlös.
            pot.Lots.SequenceEqual(new[]{id,other})&&pot.Ready==v.F.Day+1&&Valley.ShelfLife("pea")==3,"Rezept oder Herkunft");  // ↳ Der Herstellungstag ist der erste haltbare Tag.
        Check(offer.ColdBlock!=""&&raw.SequenceEqual(ValleyStore.Encode(v)),"Auskunft verändert den Hof");  // ↳ Ohne Anlage kann keine Fahrt angesetzt werden.
        var copy=Reload(v);Check(!copy.ConfirmLot(offer,"cook").Ok,"fremde Freigabe");  // ↳ Dieselben Nummern nach dem Laden erfordern eine neue Auswahl.
        var dry=copy.CompareLot(id);copy.S.Water.Can=0;copy.S.Water.Well=1.99m;  // ↳ Ein Hundertstel Liter fehlt erst nach der Auswahl.
        Check(copy.CompareLot(id).CookBlock.Contains("Wasser")&&!copy.ConfirmLot(dry,"cook").Ok&&!copy.Busy,"Wasser vor der Freigabe");  // ↳ Die Vorschau ist keine Reservierung.
        copy=Reload(v);var run=copy.CompareLot(id);  // ↳ Bei laufender Planung kann sich auch das Käuferbudget ändern.
        foreach(var buyer in copy.Buyers)buyer.Wallet=0;  // ↳ Jeder Haushalt hat weiterhin Bedarf, aber kein Geld.
        Check(copy.CompareLot(id).Delivery is {Block:FreightBlock.Budget,Value:0}&&!copy.ConfirmLot(run,"delivery").Ok&&copy.Trip==null,"fehlendes Budget");  // ↳ Keine Fahrt auf Kredit.
        copy=Reload(v);var sale=copy.CompareLot(id);decimal wallet=copy.F.Money;  // ↳ Die Haushalte dieses Hofs können die gezeigte Lieferung bezahlen.
        Do(copy.ConfirmLot(sale,"delivery"));Wait(copy);  // ↳ Durchläuft Abholung und echte Übergabe im Dorf.
        Check(copy.FindLot(id)==null&&copy.FindLot(other)!=null&&copy.F.Money==wallet+sale.Delivery!.Value,"Liefermenge und Erlös");  // ↳ Die zweite Erbse verbleibt im Lager.
        copy=Reload(v);Stock(copy,"pea",1);var late=copy.CompareLot(copy.S.Lots.Last().Id);  // ↳ Die dritte gleich gute Charge würde im ersten Topf nicht verbraucht.
        Check(late.CookBlock!=""&&!copy.ConfirmLot(late,"cook").Ok,"ausgewählte Erbse würde im Haus bleiben");  // ↳ Keine stille Ersetzung der Auswahl.
        copy=Reload(v);Stock(copy,"pea",6);  // ↳ Drei Ansätze und Vorrat für einen weiteren füllen den Herd.
        int stove=copy.S.Workshops.Single().Id;  // ↳ Alle Ansätze warten am selben Herd.
        for(int i=0;i<3;i++){Do(copy.Prepare(stove,"peasoup",1));Wait(copy);}  // ↳ Belegt alle Plätze durch reguläres Einkochen.
        var full=copy.CompareLot(copy.S.Lots.Last().Id);  // ↳ Auch zwei weitere passende Zutaten schaffen keinen vierten Platz.
        Check(full.Cook is {Slots:0}&&full.CookBlock.Contains("belegt")&&!copy.ConfirmLot(full,"cook").Ok,"voller Herd");  // ↳ Keine Umbuchung in eine andere Warteschlange.
        decimal money=v.F.Money;Do(v.ConfirmLot(offer,"cook"));  // ↳ Beauftragt den regulären Küchenweg.
        Check(v.F.Money==money&&v.Stock==3&&!v.ConfirmLot(offer,"delivery").Ok,"Doppelauftrag oder Vorabbuchung");  // ↳ Erst am Herd werden Mittel verbraucht.
        Wait(v);Check(v.F.Money==money-2.75m&&v.S.Water.Total==2&&v.Stock==1&&v.F.Kitchen.Single().Left==1,"Ansatzbilanz");  // ↳ Zieht genau zwei Erbsen und die Kochkosten ab.
        int batch=v.F.Kitchen.Single().Id;Do(v.Finish());v=Reload(v);  // ↳ Eine echte Nacht und erneutes Laden gehen der Abholung voraus.
        Do(v.FetchJar(v.S.Workshops.Single().Id,batch));Wait(v);  // ↳ Reguläre Ausgabe des fertigen Gerichts.
        var soup=v.S.Lots.Single(l=>l.K=="peasoup");  // ↳ Das Rezept darf nur eine Einheit erzeugen.
        Check(soup.N==1&&soup.Until-soup.Day==13&&v.S.Lots.Single(l=>l.K=="pea").Q==2&&  // ↳ Die fremde Güte bleibt unangetastet.
            soup.Inputs!.Select(i=>i.Lot).Order().SequenceEqual(new[]{id,other}),"Ausgabe oder Zutatenbeleg");  // ↳ Beide Quellen müssen im fertigen Gericht erhalten bleiben.
        var cold=Valley.Create(263);cold.F.Money=500;Do(cold.Build("shed",new(4,3)));  // ↳ Ein eigener Hof prüft die Kühlung ohne konkurrierende Aufträge.
        int room=cold.At(new(4,3))!.Id;Do(cold.Install(room));Do(cold.ConfigureCold(room,2,200));  // ↳ Verwendet einen aktiven Raum ohne Solarstrom.
        Stock(cold,"pea",2);int selected=cold.S.Lots.First().Id;  // ↳ Nur die erste der zwei Chargen soll einziehen.
        var move=cold.CompareLot(selected);  // ↳ Die Rechnung umfasst den erwarteten Zugang vor der Nacht.
        Check(move.Cold is {Block:"",Night.Eligible:1,Night.Cost:>0,Gain:0}&&cold.Stored(room)==0,"Kühlprognose");  // ↳ Die erste Nacht verlängert die Frist noch nicht.
        Do(cold.ConfirmLot(move,"cold"));Wait(cold);  // ↳ Die Ware fährt erst nach Bestätigung zur Kühlung.
        Check(cold.FindLot(selected)?.Store==room&&cold.Stored(room)==1&&cold.CoolingPlan().Single()==move.Cold!.Night,"Raumkosten nach Einlagerung");  // ↳ Vergleicht die vollständige Prognose mit der echten Belegung.
        Console.WriteLine("OK CHARGENVERGLEICH · Lieferung, Kühlraum und Erbsensuppe · Freigabe mit Herkunft");  // ↳ Meldet den Nachweis erst nach dem realen Verbrauch.
    }  // ↳ Ende der Chargenprobe.

    static void SeedToSoup(){  // ↳ Von der Aussaat bis zur Suppe entsteht jede Charge im Spiel.
        var v=Kitchen();const string crop="pea";  // ↳ Der bestehende Testhof startet mit Küche, aber ohne Erbsenware.
        void Work(Result action){Do(action);Wait(v);}  // ↳ Alle Wege bis zur wirklichen Ankunft durchlaufen.
        void Bed(int z){  // ↳ Zwölf Quadratmeter tragen bei normalem Abstand sechs Erbsen.
            Work(v.PrepareBeds([new(-8,z),new(-2,z),new(-2,z+2),new(-8,z+2)],PlotStyle.Polygon));  // ↳ Eigene Flächen mit getrennten Zugängen und Erntetagen.
        }  // ↳ Ende des Beetaufbaus.
        void Night(){  // ↳ Der Hof pflegt seine Beete vor dem regulären Tageswechsel.
            foreach(var tile in v.F.Tiles.Where(t=>t.Crop==crop&&!t.Ready).ToArray()){  // ↳ Nur stehende Pflanzen werden gepflegt.
                var at=v.By(tile.Id)!.At;  // ↳ Die Arbeitskraft muss jedes Beet tatsächlich erreichen.
                if(tile.Weed)Work(v.Order("weed",at));  // ↳ Keine künstliche Verbesserung der Güte.
                if(!v.Game.Wet(tile))Work(v.Order("water",at));  // ↳ Wasser kommt aus dem vorhandenen Vorrat oder dem Brunnen.
            }  // ↳ Ende der Pflege.
            Do(v.Finish());  // ↳ Führt Wachstum, Abholungen und Küche gemeinsam aus.
        }  // ↳ Ende des Spieltags.
        Bed(0);Bed(4);Work(v.Order("hoe",new(0,0)));  // ↳ Zwei große Beete und ein kleines liefern zusammen vierzehn Stück.
        int planned=v.At(new(-8,4))!.Id;decimal cost=v.Game.PurchasePrice(crop,7),cash=v.F.Money;  // ↳ Der reguläre Mengenpreis ist die Vergleichsgröße.
        Do(v.Buy(crop,7));Check(v.F.Money==cash-cost&&v.Stock==0,"Sieben Saatportionen bezahlt, noch keine Ernte");  // ↳ Keine zwischenzeitlich erzeugten Lagerbestände.
        Work(v.Order("sow",new(-8,0),crop));Night();  // ↳ Die erste der zwei Abholungen braucht den Vorsprung von einem Tag.
        Work(v.Order("sow",new(0,0),crop));Do(v.RememberSowing(planned,crop,0));  // ↳ Das kleine Beet deckt zwei Stück des zweiten Termins.
        var terms=v.DealQuote(crop,new(2,1));Do(v.SignDeal(terms));  // ↳ Sechs Erbsen an zwei aufeinanderfolgenden Abenden.
        var draft=v.Diary.Sowing!;var outlook=v.SowingOutlet(draft)!;  // ↳ Der Plan wird erst nach der Prognose ausgeführt.
        Check(outlook is {Units:6,Allocated:4,Unsecured:2}&&outlook.Pickups[0].Growing==6&&outlook.Pickups[1].Planned==4&&outlook.Earliest==terms.First+1,"Zweiter Termin braucht vier der sechs geplanten Erbsen");  // ↳ Der erste Abend darf die zweite Ernte nicht vorziehen.
        Do(v.FinishSeedDraft(draft,true));Check(v.FreeSeed(crop)==0&&v.Stock==0,"Saat gebunden, noch keine verkäufliche Ware");Wait(v);  // ↳ Erst die Saatbestätigung bindet die letzten Portionen.
        while(v.F.Day<terms.First)Night();  // ↳ Die erste Ernte wächst bis zur realen Vertragsfrist.
        Work(v.Order("harvest",new(-8,0)));Check(v.Stock==6,"Sechs Stück am ersten Abholtag");  // ↳ Vorgezogene Ware für den ersten Vertragstermin.
        cash=v.F.Money;Night();v=Reload(v);  // ↳ Der Dorfkäufer holt die erste Menge ab.
        Check(v.Stock==0&&v.Deal is {Done:1,Missed:0}&&v.F.Money==cash+terms.Price,"Erste Abholung bezahlt");  // ↳ Der Bonus steht erst am letzten Termin zu.
        Work(v.Order("harvest",new(0,0)));Work(v.Order("harvest",new(-8,4)));  // ↳ Das kleine Beet wird zuerst eingelagert.
        Check(v.Stock==8&&v.S.Lots.Where(l=>l.Source==planned).Sum(l=>l.N)==outlook.Units&&v.DealStock(crop,terms.Grade)==8,"Acht Stück erntereif und lieferbar");  // ↳ Tatsächliche Menge und Mindestgüte vor der Abholung.
        cash=v.F.Money;Do(v.Finish());v=Reload(v);  // ↳ Erst nach der echten Abholung ist der Rest sicher frei.
        Check(v.Deal==null&&v.Stock==2&&v.F.Money==cash+terms.Price+terms.Bonus,"Zweite Abholung mit Bonus, zwei Erbsen übrig");  // ↳ Weder Küche noch Vergleich dürfen Lieferware vorwegnehmen.
        var raw=v.S.Lots.Single();var choices=v.CompareLot(raw.Id);  // ↳ Betrachtet die übrig gebliebene Charge aus dem geplanten Beet.
        Check(raw.K==crop&&raw.Source==planned&&raw.N==outlook.Unsecured&&raw.Until-raw.Day==2&&choices.Delivery is {CanStart:true,Count:2,Value:>0,Minutes:>0},"Zwei echte Erbsen mit alternativem Lieferangebot");  // ↳ Eine mögliche Dorfrunde ist noch kein Erlös.
        Check(choices.Cook is {Recipe:"peasoup",Need:2,WaterNeed:2,Cost:2.75m,Nights:1,Keep:14,Block:""} pot&&pot.Lots.SequenceEqual(new[]{raw.Id,raw.Id}),"Beide Zutaten derselben Charge");  // ↳ Die Küche muss den vollen Überschuss verwenden.
        var route=Reload(v);var sale=route.CompareLot(raw.Id);decimal alt=route.F.Money;double start=route.F.Minutes;  // ↳ Eine unabhängige Fortsetzung vergleicht den angebotenen Absatz mit einer echten Dorfrunde.
        Do(route.ConfirmLot(sale,"delivery"));Check(route.F.Money==alt&&route.FreeForSale(route.FindLot(raw.Id)!)==0,"Gebundene Lieferung noch ohne Erlös");  // ↳ Der Start allein reicht für die Zahlung nicht.
        Wait(route);var sold=Reload(route);  // ↳ Die zweite Entscheidung bleibt ausschließlich auf dieser Kopie.
        Check(sold.Stock==0&&sold.F.Day==v.F.Day&&sold.F.Minutes>start&&sold.F.Money==alt+choices.Delivery!.Value&&v.Stock==2&&v.F.Money==alt,"Direktverkauf nur im Vergleichshof nach dem Weg bezahlt");  // ↳ Kein doppelter Erlös auf dem Küchenhof.
        decimal input=v.Books.Lots[raw.Origin].Value,water=v.S.Water.Total;cash=v.F.Money;int day=v.F.Day;double minute=v.F.Minutes;  // ↳ Die beiden Erbsen tragen bereits anteilige Herstellkosten.
        Do(v.ConfirmLot(choices,"cook"));  // ↳ Der Weg zur Küche ist noch keine Verarbeitung.
        Check(v.IngredientHeld(crop,raw.Q)&&v.FreeForSale(raw)==0&&!v.ConfirmLot(choices,"delivery").Ok&&v.F.Money==cash&&v.Stock==2,"Keine Doppelverwertung oder vorzeitige Abbuchung");  // ↳ Während der Bindung sind Verkauf und Lieferung ausgeschlossen.
        Wait(v);int batch=v.F.Kitchen.Single().Id;  // ↳ Erst am Herd werden Erbsen, Wasser und Verarbeitungskosten verbraucht.
        Check(v.Stock==0&&v.F.Day==day&&v.F.Minutes>minute&&v.F.Money==cash-2.75m&&v.S.Water.Total==water+2&&v.Pot(batch)!.Left==1,"Küchenweg, Ansatz und Wartezeit");  // ↳ Der Ansatz ist noch keine verkäufliche Suppe.
        Check(input>0&&v.Books.Centres[batch].Parts[Valley.InputPart]==input&&!v.Books.Lots.ContainsKey(raw.Origin),"Zutatenkosten vollständig im Ansatz");  // ↳ Der Rohposten bleibt nicht doppelt in der Bilanz.
        Do(v.Finish());v=Reload(v);Work(v.FetchJar(v.S.Workshops.Single().Id,batch));  // ↳ Eine volle Nacht und ein echter Weg zur Ausgabe.
        var soup=v.S.Lots.Single();var source=soup.Inputs!.Single();  // ↳ Der Herkunftsbeleg fasst die beiden Stücke derselben Charge zusammen.
        Check(soup.K=="peasoup"&&soup.N==1&&soup.Day==day+1&&soup.Until-soup.Day==13&&source.Lot==raw.Origin&&source.N==2&&source.Q==raw.Q,"Ein Glas mit vierzehn Tagen Haltbarkeit und belegter Herkunft");  // ↳ Es entsteht weder eine zweite Suppe noch eine andere Güte.
        Check(v.Books.Lots[soup.Origin].Value==input+2.75m&&v.F.Money==cash-2.75m&&v.F.Kitchen.Count==0,"Verarbeitung genau einmal und kein fiktiver Erlös");  // ↳ Das Glas bleibt im Lager, der Alternativverkauf wurde nicht ausgelöst.
        Console.WriteLine($"OK ERNTEKÜCHE · Tag {terms.First} und {terms.First+1} je sechs Erbsen für {Euro.Show(terms.Price)}, Bonus {Euro.Show(terms.Bonus)} · zwei Erbsen zu {Euro.Show(input)} Wareneinsatz, 2 l und 2,75 € · eine Suppe an Tag {soup.Day} im Lager · nur im Vergleichshof {Euro.Show(sold.F.Money-alt)} Direkterlös");  // ↳ Getrennte Angaben zu Verkäufen und noch unverkaufter Verarbeitung.
    }  // ↳ Ende der durchgehenden Ernteprobe.
    internal static void KitchenRemoval(){  // ↳ Prüft Abbau und Verkauf derselben Küche mit einem echten Teilrest.
        var v=Kitchen();int id=v.S.Workshops.Single().Id;  // ↳ Beginnt mit einer bezahlten, leeren Küche.
        var fruit=Valley.Content.Goods["apfelmus"];  // ↳ Das Weithalsglas spart mit Trichter 35 ml je Ansatz.
        Do(v.BuyKitchenTool(Valley.JarFunnel));Do(v.BuyPacks("pack.weit",2));  // ↳ Der Trichter gehört dem Hof und das zweite Glas bleibt im Regal.
        Stock(v,fruit.Input,fruit.Count);Do(v.Prepare(id,"apfelmus",1));Wait(v);  // ↳ Wasser, Zutaten und ein Glas werden tatsächlich verbraucht.
        Check(!v.Dismantle(id,v.KitchenLoss(id)).Ok&&!v.Buyback(id).Ok,"Laufende Charge trotz Restfreigabe geschützt");  // ↳ Die Warnung ist keine Ausnahme von der Belegung.
        for(int i=0;i<fruit.Nights;i++)Do(v.Finish());  // ↳ Der Ansatz muss erst fertig werden.
        int jar=v.Stove(id)!.Ready.Keys.Single();  // ↳ Genau dieses Glas wartet auf Abholung.
        Check(!v.CanRemoveSite(id).Ok,"Fertiges Glas noch am Herd");  // ↳ Auch ein fertiges Glas ist keine Restmenge.
        Do(v.FetchJar(id,jar));Wait(v);v=Reload(v);  // ↳ Das fertige Glas liegt unabhängig von der Küche im Haus.
        var loss=v.KitchenLoss(id)!;var offer=v.Buyback(id);  // ↳ Vergleicht die Grundlage von Abbau und Bauteilverkauf.
        Check(loss is {Ml:35,Full:0}&&offer is {Ok:true,Price:49.60m}&&offer.Loss==loss,"Verlust und Bauteilwert");  // ↳ Der Topf erhöht den Preis nicht.
        var unchanged=ValleyStore.Encode(v);  // ↳ Ablehnungen dürfen auch Nebenkonten und Wege nicht ändern.
        Check(!v.Dismantle(id).Ok&&!v.SellParts(offer with{Loss=null}).Ok&&!v.SellParts(offer with{Price=49.61m}).Ok&&  // ↳ Weder Verschweigen des Verlusts noch ein Cent Mehrerlös ist zulässig.
            unchanged.SequenceEqual(ValleyStore.Encode(v)),"Keine Freigabe ohne passende Warnung und Preis");  // ↳ Das gespeicherte Angebot allein ändert nichts.
        foreach(var change in new PotRest[]{new(){K="apfelmus",Q=1,Ml=70},new(){K="apfelmus",Q=2,Ml=35},new(){K="apfelgelee",Q=1,Ml=35}}){  // ↳ Tauscht jeweils nur eine Eigenschaft des Restes aus.
            var copy=Reload(v);copy.Stove(id)!.Rest=[change];var before=ValleyStore.Encode(copy);  // ↳ Preis, Geldbeutel und Tag bleiben identisch.
            Check(!copy.Dismantle(id,loss).Ok&&!copy.SellParts(offer).Ok&&before.SequenceEqual(ValleyStore.Encode(copy)),"Geänderte Topfreste erfordern neue Wahl");  // ↳ Beide Wege prüfen mehr als die Summe.
        }  // ↳ Ende der Änderungen zwischen Angebot und Bestätigung.
        var sold=Reload(v);decimal cash=v.F.Money,wallet=sold.Buyers.Sum(p=>p.Wallet);  // ↳ Wertgleiche Angebote gelten auch nach dem Laden.
        Do(sold.SellParts(offer));Check(!sold.SellParts(offer).Ok,"Kein doppelter Bauteilverkauf");  // ↳ Nur eine Übergabe und eine Zahlung.
        sold=Reload(sold);Check(sold.F.Money==cash+49.60m&&sold.Buyers.Sum(p=>p.Wallet)==wallet-49.60m&&sold.Stove(id)==null&&sold.F.Amount("apfelmus")==1,"Kasse und Gegenkonto nach Laden");  // ↳ Das abgeholte Glas bleibt erhalten.
        Do(v.Dismantle(id,loss));v=Reload(v);  // ↳ Ohne Käufer gibt es keinen Erlös für die entfernte Küche.
        Check(v.F.Money==cash&&v.S.Workshops.Count==0&&!v.Build("kitchen",new(4,1),moving:id).Ok,"Keine versetzbare Küche nach dem Abbau");  // ↳ Eine alte Nummer darf keinen freien Neubau ermöglichen.
        Do(v.Build("kitchen",new(4,1)));v=Reload(v);  // ↳ Der Neubau am selben Standort ist ein neuer Kauf.
        var fresh=v.S.Workshops.Single();  // ↳ Alle Topfreste gehören ausschließlich zur früheren Küche.
        Check(fresh.Id!=id&&fresh.Rest==null&&v.F.Money==cash-124m&&v.F.Amount("apfelmus")==1&&v.Packs.Has(Valley.JarFunnel)&&  // ↳ Die Geräteausstattung und das fertige Glas bleiben beim Hof.
            v.Packs.Used["pack.weit"]==1&&!v.PrepareRest(fresh.Id,"apfelmus",1).Ok,"Neubau bezahlt und leer, Trichter und Gebinde unverändert");  // ↳ Ohne Rest gibt es auch kein zusätzliches Glas.
        Console.WriteLine("OK TOPFVERLUST · 35 ml Apfelmus, neue Wahl bei Menge, Rezept oder Güte, Verkauf einmal 49,60 €, leerer Neubau 124 €");  // ↳ Eigener Nachweis für die beiden Abbauwege.
    }  // ↳ Ende der Prüfung auf Warenverlust und kostenlosen Wiederaufbau.
    public static void Run(){  // ↳ Definiert die Aktion Run
        KitchenRemoval();  // ↳ Belegt beide Abbauwege im Küchenlauf.
        SeedToSoup();  // ↳ Verbindet Saatplanung, bestätigte Abnahme und Verwertung vor den Einzelprüfungen.
        LotChoiceChecks();  // ↳ Prüft die Verwertung einer ausgewählten Charge vor den übrigen Rezeptfällen.
        RecipeChecks();  // ↳ Ruft RecipeChecks auf
        var v=Kitchen();  // ↳ Initialisiert v mit Kitchen()
        var a=v.S.Workshops[0].Id;  // ↳ Initialisiert a mit v.S.Workshops[0].Id
        Check(!v.Prepare(a,"jam",1).Ok&&!v.Prepare(a,"radish",0).Ok,"Rohstoff oder Rezept");  // ↳ Prüft „Rohstoff oder Rezept“
        Stock(v,"berry",1);Stock(v,"berry",1,2);  // ↳ Ruft Stock auf
        Check(!v.Prepare(a,"jam",1).Ok,"Güte vermischt");  // ↳ Prüft „Güte vermischt“
        Do(v.Finish());Stock(v,"berry",2);  // ↳ Ruft Do mit v.Finish() auf
        decimal start=v.F.Money;  // ↳ Initialisiert start mit v.F.Money
        Do(v.Prepare(a,"jam",1));v.Advance(.3);  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(!v.Finish().Ok&&v.F.Kitchen.Count==0&&v.F.Money==start&&v.Stock==4,"zu frühe Buchung");  // ↳ Prüft „zu frühe Buchung“
        v.Cancel();Wait(v);  // ↳ Ruft v.Cancel auf
        Check(v.F.Money==start&&v.Stock==4&&v.F.Kitchen.Count==0,"Abbruch");  // ↳ Prüft „Abbruch“
        Do(v.Prepare(a,"jam",1));v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(v.F.Money==start-5&&v.S.Water.Total==2&&v.F.Kitchen.Single().Left==2&&v.Stock==2&&  // ↳ Prüft „Einsatz oder Haltbarkeitsfolge“
              v.S.Lots.Single(l=>l.Q==1).Day==2&&v.F.Log.Expense["Verarbeitung"]==5,"Einsatz oder Haltbarkeitsfolge");  // ↳ Verknüpft die Teilausdrücke mit ==
        int jam=v.F.Kitchen[0].Id;  // ↳ Initialisiert jam mit v.F.Kitchen[0].Id
        Check(!v.FetchJar(a,jam).Ok&&!v.Dismantle(a).Ok,"vorzeitige Abholung oder Abriss");  // ↳ Prüft „vorzeitige Abholung oder Abriss“
        Do(v.Build("kitchen",new(-7,1),2));int b=v.S.Workshops.Last().Id;  // ↳ Ruft Do auf
        Stock(v,"tomato",9);  // ↳ Ruft Stock auf
        void Sauce(int id){Do(v.Prepare(id,"sauce",1));Wait(v);}  // ↳ Definiert die lokale Funktion Sauce
        Sauce(a);Sauce(b);Sauce(a);  // ↳ Ruft Sauce mit a auf
        Check(v.F.Kitchen.Count==4&&!v.Prepare(a,"sauce",1).Ok,"getrennte Kapazitäten");  // ↳ Prüft „getrennte Kapazitäten“
        Bad(v,w=>w.Stove(a)!.Batches.Add(jam));  // ↳ Ruft Bad auf
        Bad(v,w=>w.F.Kitchen[0].Left=99);  // ↳ Ruft Bad auf
        Bad(v,w=>w.Stove(a)!.Ready[jam]=1);  // ↳ Ruft Bad auf
        Bad(v,w=>w.F.Kitchen.RemoveAt(0));  // ↳ Ruft Bad auf
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        Check(v.Pot(jam)!.Left==1&&v.Stove(b)!.Ready.Count==1&&  // ↳ Prüft „Parallele Herde“
              v.Stove(a)!.Ready.Count==0&&v.F.Reports[^1].Log.Made["sauce"]==1,"Parallele Herde");  // ↳ Verknüpft die Teilausdrücke mit ==
        int ready=v.Stove(b)!.Ready.Keys.Single();  // ↳ Initialisiert ready mit den eindeutigen Treffer aus v.Stove(b)!.Ready.Keys
        Check(!v.FetchJar(a,ready).Ok,"Fremde Küche");  // ↳ Prüft „Fremde Küche“
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        Check(v.Stove(a)!.Ready[jam]==4&&v.F.Reports[^1].Log.Made["jam"]==1,"Rezeptdauer");  // ↳ Prüft „Rezeptdauer“
        Do(v.FetchJar(b,ready));v.Advance(.1);v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.FetchJar(b,ready) auf
        Check(v.S.Lots.Single(x=>x.K=="sauce").Day==3&&!v.FetchJar(b,ready).Ok,"Frische ab Herstellung, einmalige Ausgabe");  // ↳ Prüft „Frische ab Herstellung, einmalige Ausgabe“
        Do(v.Dismantle(b));Do(v.FetchJar(a,jam));Wait(v);  // ↳ Ruft Do mit v.Dismantle(b) auf
        Check(v.F.Stock("jam",1)==1&&v.S.Lots.Single(x=>x.K=="jam").Day==4,"Glas im Lager");  // ↳ Prüft „Glas im Lager“
        Trade offer=v.Offer(v.Market.Id,"jam",1,1)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,"jam",1,1)!
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Do(v.Ship(offer));v.Advance(.4);v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.Ship(offer) auf
        Check(v.F.Money==cash+offer.Price&&v.F.Stock("jam",1)==0,"Verkauf nach Neustart");  // ↳ Prüft „Verkauf nach Neustart“
        Proven.Mark(ContentProof.Cook,"rezept.jam","ware.jam");  // ↳ Konfitüre vom Ansatz bis zum Verkauf nach dem Laden.
        for(int i=0;i<34;i++)Do(v.Finish());  // ↳ Wiederholt den Schritt, solange i<34
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==0&&v.F.Kitchen.Count==0&&v.S.Spoiled==5,"Verderb im Lager und in der Küche");  // ↳ Prüft „Verderb im Lager und in der Küche“
        Proven.Mark(ContentProof.Cook,"rezept.sauce","ware.sauce");  // ↳ Soße an zwei Herden, Abholung, Lager und Verderb.
        Do(v.Dismantle(a));Check(Reload(v).F.Up["kitchen"]==0,"Abbau");  // ↳ Ruft Do mit v.Dismantle(a) auf
        ResourceConflicts();  // ↳ Ruft ResourceConflicts auf
        Console.WriteLine("OK Küche · parallele Herde, Güte, Verbrauch, Kosten, Verzögerung, Abbruch, Altdatum, Verderb und Verkauf");  // ↳ Gibt "OK Küche · parallele Herde,… aus
        Console.WriteLine($"OK TESTNACHWEIS KÜCHE · {Proven.Settle(ContentProof.Cook)} Katalogkarten mit Ansatz, Abholung, Lager, Verkauf und Verderb");  // ↳ Vergleicht Nachweis und Durchlauf.
    }  // ↳ Ende von Run

    static void ResourceConflicts(){  // ↳ Definiert die Aktion ResourceConflicts
        var v=Kitchen();int a=v.S.Workshops.Single().Id;  // ↳ Initialisiert v mit Kitchen()
        Stock(v,"berry",3);Do(v.Hire());  // ↳ Ruft Stock auf
        Do(v.Ship(v.Offer(v.Market.Id,"berry",1,2,true)!));  // ↳ Ruft Do auf
        Check(!v.Prepare(a,"jam",1).Ok,"Mira und Küche greifen zweimal zu");  // ↳ Prüft „Mira und Küche greifen zweimal zu“
        v.Cancel(true);Wait(v);  // ↳ Ruft v.Cancel mit true auf
        Do(v.Prepare(a,"jam",1));  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(v.Offer(v.Market.Id,"berry",1,3,true)==null,"Reservierung übergangen");  // ↳ Prüft „Reservierung übergangen“
        v=Reload(v);v.F.Money=0;Wait(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==3&&v.F.Kitchen.Count==0&&v.S.Water.Total==0,"Kostenlose Herstellung");  // ↳ Prüft „Kostenlose Herstellung“
        v.F.Money=20;v.S.Water.Well=0;v.S.Water.Can=0;  // ↳ Setzt v.F.Money auf 20
        Check(!v.Prepare(a,"jam",1).Ok,"kein Wasser");  // ↳ Prüft „kein Wasser“
        Do(v.Finish());Do(v.Prepare(a,"jam",1));Wait(v);  // ↳ Ruft Do mit v.Finish() auf
        Do(v.Finish());Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        int id=v.F.Kitchen.Single().Id;  // ↳ Initialisiert id mit v.F.Kitchen.Single().Id
        Stock(v,"radish",v.Capacity-v.Stock);  // ↳ Ruft Stock auf
        Check(!v.FetchJar(a,id).Ok&&Reload(v).Stove(a)!.Ready.ContainsKey(id),"Lager voll");  // ↳ Prüft „Lager voll“
    }  // ↳ Ende von ResourceConflicts
}  // ↳ Ende von WorkshopTests
