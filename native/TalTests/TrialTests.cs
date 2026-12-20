using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

static class TrialTests  // ↳ Definiert die Klasse TrialTests
{  // ↳ Beginn von TrialTests
    static readonly Cell West=new(0,0),East=new(3,0);  // ↳ Legt West, East vom Typ Cell an
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Versuch · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;i<8000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<8000&&v.Busy
        Check(!v.Busy,"Auftrag blockiert");  // ↳ Prüft „Auftrag blockiert“
    }  // ↳ Ende von Work
    static void Night(Valley v,string weather="sun"){  // ↳ Definiert die Aktion Night
        v.F.Forecast=weather;Work(v,v.Finish());  // ↳ Setzt v.F.Forecast auf weather
    }  // ↳ Ende von Night
    static Valley Pair(bool station=false){  // ↳ Definiert Pair mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        if(station){v.F.Money=200;Work(v,v.Build("pump",new(0,3)));}  // ↳ Führt den Zweig aus, wenn station
        Work(v,v.StartWaterBook());  // ↳ Ruft Work auf
        foreach(var c in new[]{West,East}){  // ↳ Verarbeitet jedes c aus new[]{West,East}
            Work(v,v.Order("hoe",c));Work(v,v.Order("sow",c,"radish"));  // ↳ Ruft Work auf
        }  // ↳ Ende von Schleife über new[]{West,East}
        Check(v.StudyBeds().Count()==2,"Zwei gleiche Aussaaten");  // ↳ Prüft „Zwei gleiche Aussaaten“
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Pair
    static FieldTrial Current(Valley v)=>v.Diary.Trials!.Runs[0];  // ↳ Current liefert v.Diary.Trials!.Runs[0]
    static void Reject(Valley v,Action<FieldTrial> edit){  // ↳ Definiert die Aktion Reject
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));edit(Current(copy));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        try{ValleyStore.Encode(copy);Check(false,"Falscher Versuch zugelassen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    static void PointTrial(){  // ↳ Zwei gleich große Flächen tragen dieselbe Kultur mit unterschiedlicher Belegung.
        var v=Valley.Create(263);  // ↳ Der erste Hof enthält genug Radieschensaat für beide Beete.
        const string crop="radish";  // ↳ Das reguläre Muster ergibt vier Pflanzen je Quadratmeter.
        foreach(int x in new[]{0,2})Work(v,v.PrepareBeds([new(x,0),new(x+2,0),new(x+2,4),new(x,4)],PlotStyle.Polygon));  // ↳ Legt zwei freie Beete mit jeweils acht Quadratmetern an.
        var beds=v.S.Sites.Where(b=>b.Kind=="bed").OrderBy(b=>b.Id).ToArray();  // ↳ Verwendet die echten Anker der freien Konturen.
        int seeds=v.F.Seeds[crop];  // ↳ Vergleicht die Buchung mit dem späteren Bericht.
        Work(v,v.SowPoints(beds[0].Id,crop,[new(-50,-100),new(30,0),new(-20,110)]));  // ↳ Die drei Punkte benötigen zusammen eine Portion.
        Work(v,v.Order("sow",beds[1].At,crop));  // ↳ Für die volle zweite Fläche werden zwei Portionen benötigt.
        Check(v.F.Seeds[crop]==seeds-3,"Saatverbrauch beider Testflächen");  // ↳ Belegt, dass nicht zweimal das volle Beet abgerechnet wurde.
        Work(v,v.BeginTrial(beds[0].Id,beds[1].Id,TrialQuestion.Spacing));  // ↳ Beobachtet den Abstand ohne Änderung der Aussaat.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft die Verbindung zum laufenden Pflanzenbestand.
        var trial=Current(v);  // ↳ Die Daten stammen aus dem geladenen Versuch.
        Check(!trial.SameStart&&trial.A.SpotCount==3&&trial.B.SpotCount==0&&  // ↳ Gleiche Dichte im Saatwerkzeug bedeutet noch keine gleiche Belegung.
            trial.A.Layout(crop) is {Plants:3,Portions:1}&&trial.B.Layout(crop) is {Plants:32,Portions:2}&&  // ↳ Prüft die beiden im Hofbuch verwendeten Mengen.
            trial.A.SeedReplacement==v.Game.PurchasePrice(crop,1)&&trial.B.SeedReplacement==v.Game.PurchasePrice(crop,2),"Teilbelegung und Vergleichspreise");  // ↳ Der Saatwert folgt den tatsächlich verbrauchten Portionen.
        Reject(v,r=>r.A.SpotCount=0);Reject(v,r=>r.B.SpotCount=1);  // ↳ Ein laufender Versuch darf weder freie Punkte verlieren noch eine Reihe umdeuten.
        for(int day=0;day<20&&v.F.Tiles.Any(t=>!t.Ready);day++){  // ↳ Wartet mit regulärer Pflege auf die Reife beider Kulturen.
            foreach(var site in beds){  // ↳ Versorgt nur das jeweils bedürftige Beet.
                var t=v.F.Find(site.Id)!;  // ↳ Die Pflanzenzahl bleibt während des Wachstums am Beet.
                if(!t.Ready&&t.Weed)Work(v,v.Order("weed",site.At));  // ↳ Lässt Beikraut die Vergleichsprobe nicht blockieren.
                if(!t.Ready&&!v.Game.Wet(t)&&v.S.Water.Need(t)>0&&v.S.Water.Can+v.S.Water.Well>0)Work(v,v.Order("water",site.At));  // ↳ Nutzt nur verfügbares Wasser.
            }  // ↳ Abschluss der Pflege.
            Night(v,"rain");  // ↳ Regen sichert die Bodenfeuchte für den folgenden Versuchstag.
        }  // ↳ Abschluss der Reifezeit.
        foreach(var site in beds){  // ↳ Die große Reihenfläche kann mehrere Körbe benötigen.
            do{  // ↳ Der Vergleich endet erst mit der letzten tatsächlichen Abholung.
                int stock=v.Stock;Work(v,v.Order("harvest",site.At));  // ↳ Erntet und lagert die tragbare Teilmenge ein.
                Check(v.Stock>stock,"Erntegang ohne Einlagerung");  // ↳ Beendet die Probe bei einer blockierten Rückfahrt.
            }while(v.F.Find(site.Id)!.RemainingCrop>0);  // ↳ Holt den Rest desselben Erntedurchgangs ab.
        }  // ↳ Beide Beete sind vollständig abgeerntet.
        v=ValleyStore.Decode(ValleyStore.Encode(v));trial=Current(v);  // ↳ Auch nach dem Räumen der Beete bleiben beide Aussaaten unterscheidbar.
        Check(trial.Completed&&trial.A.Layout(crop).Plants==3&&trial.B.Layout(crop).Portions==2,"Belegung im Versuchsarchiv");  // ↳ Das Archiv leitet die Belegung nicht aus dem inzwischen freien Beet ab.
        Reject(v,r=>r.A.Harvest=r.A.Harvest! with{Units=r.B.Layout(crop).Yield});  // ↳ Einträge einer vollen Ernte auf der teilbelegten Fläche sind unzulässig.
        Console.WriteLine("OK PUNKTVERSUCH · 8 m² je Beet · 3 und 32 Radieschen · 1 und 2 Saatportionen · Laden, Ernte und Archiv");  // ↳ Meldet ausschließlich den abgeschlossenen Vergleich.
    }  // ↳ Ende der Probe zur Punktsaat im Beetvergleich.
    static void PeaComparison(bool water){  // ↳ Begleitet beide vorbereiteten Gärten bis zur letzten echten Marktübergabe.
        var v=Valley.PeaGarden(water);  // ↳ Nutzt denselben Einstieg wie der freie Schaugarten.
        void Reload(){v=ValleyStore.Decode(ValleyStore.Encode(v));}  // ↳ Liest nach jedem wichtigen Übergang alle Verknüpfungen erneut ein.
        Reload();var start=Current(v);  // ↳ Prüft die tatsächlich speicherbare Ausgangslage.
        Check(!v.Busy&&v.Stock==0&&start.Running&&start.Crop=="pea"&&start.SameStart&&start.A.Fed==start.B.Fed&&  // ↳ Schließt mitgebrachte Ernte und unterschiedliche Düngung aus.
            start.Question==(water?TrialQuestion.Irrigation:TrialQuestion.Variety)&&start.SameSeed==water&&start.A.Line==0,"Erbsen mit passender Kontrollgruppe");  // ↳ Der Unterschied der Linie gehört allein zum Sortenversuch.
        Check(start.A.Water==10&&start.B.Water==10&&start.A.Salt==11m&&start.B.Salt==(water?1.1m:11m)&&  // ↳ Kontrolliert die Herkunft beider Kannen am festen Brunnen.
            start.A.Treatment==0&&start.B.Treatment==(water?1.45m:0)&&start.A.SeedReplacement==start.B.SeedReplacement,"Salzfracht und Aufbereitungskosten");  // ↳ Der Saatersatzwert ist keine zweite Zahlung.
        for(int day=0;day<12&&v.F.Tiles.Any(t=>!t.Ready);day++){  // ↳ Wartet nur bis zur tatsächlichen Reife beider Kulturen.
            foreach(var at in new[]{West,East}){  // ↳ Pflegt beide Flächen nach denselben Regeln.
                var t=v.F.Find(v.At(at)!.Id)!;  // ↳ Holt den aktuellen Zustand der gewählten Seite.
                if(t.Weed)Work(v,v.Order("weed",at));  // ↳ Entfernt aufkommendes Unkraut über den Spielerauftrag.
                if(!t.Ready&&!v.Game.Wet(t)&&v.S.Water.Need(t)>0)Work(v,v.Order("water",at));  // ↳ Behebt einen tatsächlichen Wassermangel ohne Eingriff in die Messwerte.
            }  // ↳ Ende der beidseitigen Pflege.
            Night(v,"rain");  // ↳ Hält das Wetter der Gegenprobe über beide Beete hinweg vergleichbar.
        }  // ↳ Ende der begrenzten Wachstumsphase.
        Check(v.F.Tiles.All(t=>t.Ready),"Beide Erbsenbeete reif");  // ↳ Überspringt bei ausbleibender Reife keine Ernte.
        decimal cash=v.F.Money;Work(v,v.Order("harvest",West));Reload();  // ↳ Unterbricht nach der ersten Ernteeinlagerung.
        Check(Current(v) is {Running:true,A.Harvest:not null,B.Harvest:null}&&v.F.Money==cash,"Erste Erbsenernte ohne Gutschrift");  // ↳ Eine halbe Beobachtung löst keinen Verkauf aus.
        Work(v,v.Order("harvest",East));Reload();var trial=Current(v);  // ↳ Beide Ergebnisse werden nach erneutem Laden beurteilt.
        Check(trial.Completed&&v.F.Money==cash&&trial.A.Salt>=trial.B.Salt&&  // ↳ Schätzwerte dürfen nicht als Umsatz erscheinen.
            (water?trial.B.Treatment>trial.A.Treatment:trial.B.Ripe<trial.A.Ripe),"Abgeschlossener Erbsenvergleich mit messbarem Unterschied");  // ↳ Fordert bei Erbsen keine erfundene Gütewirkung von Salzen.
        foreach(var row in new[]{trial.A,trial.B}){  // ↳ Folgt bei gleicher Güte der Reihenfolge der beiden Chargen.
            var harvest=row.Harvest!;var lot=v.FindLot(harvest.Lot);  // ↳ Ordnet Güte und Stückzahl der tatsächlichen Ernte zu.
            Check(lot!=null&&lot.K=="pea"&&lot.Q==harvest.Grade&&lot.N==harvest.Units&&lot.Line==row.Line,"Erbsencharge stimmt mit Beobachtung überein");  // ↳ Schließt vertauschte Linien aus.
            var offer=v.Offer(v.Market.Id,"pea",harvest.Grade,harvest.Units)??throw new InvalidOperationException("Erbsenangebot fehlt");  // ↳ Ermittelt den jetzt bezahlbaren Preis ohne Mustererlös.
            decimal wallet=v.S.People[offer.Buyer].Wallet;  // ↳ Sichert die Gegenbuchung beim tatsächlichen Käufer.
            Work(v,v.Ship(offer));cash+=offer.Price;Reload();  // ↳ Führt den echten Marktweg aus und lädt anschließend erneut.
            Check(v.F.Money==cash&&v.S.People[offer.Buyer].Wallet==wallet-offer.Price&&v.FindLot(harvest.Lot)==null,"Erbsenverkauf mit Geld und Gegenbuchung");  // ↳ Die verkaufte Charge darf nicht zurückkehren.
            Console.WriteLine($"Erbsenbeet {row.Id} · {harvest.Units} Stück · Güte {Valley.Content.Quality[harvest.Grade]} · {row.Water} l · Saatersatz und Aufbereitung {Euro.Show(row.Inputs)} · Verkauf {Euro.Show(offer.Price)}");  // ↳ Trennt die variablen Teilkosten vom realen Erlös.
        }  // ↳ Ende der beiden Verkaufswege.
        Check(v.Stock==0&&Current(v).Completed&&Current(v).A.Harvest==trial.A.Harvest&&Current(v).B.Harvest==trial.B.Harvest,"Erbsenbericht nach Abverkauf");  // ↳ Die Beobachtungen bleiben unabhängig vom leeren Lager erhalten.
    }  // ↳ Ende der frei spielbaren Vergleichsprobe.

    public static void Run(){  // ↳ Definiert die Aktion Run
        PeaComparison(false);PeaComparison(true);  // ↳ Prüft die Linie und die unabhängige Wassergegenprobe vor den weiteren Feldversuchen.
        Console.WriteLine("OK ERBSENGARTEN · Sorte und gleiche Saat mit zwei Wasserprofilen · Kosten, Güte, Laden und vier echte Marktübergaben");  // ↳ Meldet beide Versuche erst nach vier vollständigen Buchungen.
        PointTrial();  // ↳ Prüft die Punktwahl auch im gezielten Qualitätslauf.
        var v=Pair();  // ↳ Initialisiert v mit Pair()
        var a=v.At(West)!.Id;var b=v.At(East)!.Id;  // ↳ Initialisiert a mit v.At(West)!.Id
        var start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        Check(!v.BeginTrial(a,a,TrialQuestion.Site).Ok&&!v.BeginTrial(a,0,TrialQuestion.Site).Ok&&  // ↳ Prüft „Auswahlvalidierung“
            !v.BeginTrial(a,b,(TrialQuestion)77).Ok&&start.SequenceEqual(ValleyStore.Encode(v)),"Auswahlvalidierung");  // ↳ Ergänzt die Argumente von Check
        Work(v,v.BeginTrial(a,b,TrialQuestion.Irrigation));  // ↳ Ruft Work auf
        Check(!v.BeginTrial(b,a,TrialQuestion.Site).Ok&&Current(v).SameStart&&!v.StudyBeds().Any(),"Doppelte Beobachtung");  // ↳ Prüft „Doppelte Beobachtung“
        Work(v,v.CommissionBlend(v.PlanBlend(new(10,0,false))));  // ↳ Ruft Work auf
        Work(v,v.Irrigate(West,West,10));  // ↳ Ruft Work auf
        Work(v,v.CommissionBlend(v.PlanBlend(new(10,0,true))));  // ↳ Ruft Work auf
        Work(v,v.Irrigate(East,East,10));  // ↳ Ruft Work auf
        Night(v);v=ValleyStore.Decode(ValleyStore.Encode(v));Night(v);  // ↳ Ruft Night mit v auf
        // Same physical harvest on a second, fixed-price sandbox. One unit each,
        // base price 11 euros. Their 80% and 100% grades give an independent reference.
        var stable=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert stable mit ValleyStore.Decode(ValleyStore.Encode(v))
        stable.F.Options.Market=false;  // ↳ Setzt stable.F.Options.Market auf false
        Work(stable,stable.Order("harvest",West));Work(stable,stable.Order("harvest",East));  // ↳ Ruft Work auf
        var fixedMarket=Current(stable);  // ↳ Initialisiert fixedMarket mit Current(stable)
        Check(fixedMarket.ValueA==8.80m&&fixedMarket.ValueB==11m&&fixedMarket.A.Inputs==4m&&  // ↳ Prüft fixedMarket.ValueA==8…
            fixedMarket.B.Inputs==5.45m&&fixedMarket.ValueB-fixedMarket.B.Inputs-fixedMarket.ValueA+fixedMarket.A.Inputs==.75m,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Festpreis 11 Euro, 20 Prozent Güteabschlag, bezahlt 1,45 Euro");  // ↳ Übergibt "Festpreis 11 Euro, 20 Prozent…
        Work(v,v.Order("harvest",West));  // ↳ Ruft Work auf
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Check(Current(v).A.Harvest!=null&&Current(v).Running&&Current(v).ValueA==0,"Teilergebnis");  // ↳ Prüft „Teilergebnis“
        Reject(v,r=>r.B.Water=-1);  // ↳ Ruft Reject auf
        Reject(v,r=>r.B.Id=r.A.Id);  // ↳ Ruft Reject auf
        Reject(v,r=>r.A.Harvest=r.A.Harvest! with{Grade=3});  // ↳ Ruft Reject auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Work(v,v.Order("harvest",East));  // ↳ Ruft Work auf
        var trial=Current(v);  // ↳ Initialisiert trial mit Current(v)
        Check(!trial.Running&&trial.Completed&&trial.A.Water==10&&trial.B.Water==10&&  // ↳ Prüft „Gemessene Unterschiede“
            trial.A.Salt==11m&&trial.B.Salt==1.1m&&trial.A.StressDays==2&&trial.B.StressDays==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
            trial.A.Harvest!.Grade+1==trial.B.Harvest!.Grade,"Gemessene Unterschiede");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(trial.ValueA<trial.ValueB&&v.F.Money==cash&&v.S.Lots.Count==2&&v.Notices.Single().Path=="trial","Vergleich ohne Buchung");  // ↳ Prüft „Vergleich ohne Buchung“
        Check(trial.A.Treatment==0&&trial.B.Treatment==1.45m&&trial.B.SeedReplacement==trial.A.SeedReplacement&&  // ↳ Prüft „Brunnengebühr je Ernte“
            trial.A.SeedReplacement>0&&trial.B.UnitInputs==trial.B.Inputs/trial.B.Harvest!.Units,"Brunnengebühr je Ernte");  // ↳ Verknüpft die Teilausdrücke mit >
        decimal difference=(trial.ValueB-trial.B.Inputs)-(trial.ValueA-trial.A.Inputs);  // ↳ Initialisiert difference mit (trial.ValueB-trial.B.Inputs)-(trial…
        decimal villageA=v.Offer(v.Market.Id,"radish",0,1)!.Price;  // ↳ Initialisiert villageA mit v.Offer(v.Market.Id,"radish",0,1)!.Price
        decimal villageB=v.Offer(v.Market.Id,"radish",1,1)!.Price;  // ↳ Initialisiert villageB mit v.Offer(v.Market.Id,"radish",1,1)!.Price
        Check(trial.ValueA==villageA&&trial.ValueB==villageB&&difference==villageB-villageA-1.45m&&cash==30.55m,$"Bewertung nach variablen Teilkosten A={trial.ValueA}-{trial.A.Inputs}, B={trial.ValueB}-{trial.B.Inputs}, Δ={difference} Kasse={cash}");  // ↳ Prüft trial.ValueA==villageA&&trial…
        Reject(v,r=>r.A.Treatment=.01m);  // ↳ Ruft Reject auf
        Reject(v,r=>r.B.SeedReplacement=-1);  // ↳ Ruft Reject auf
        Check(Current(ValleyStore.Decode(ValleyStore.Encode(v))).Completed,"Archiv");  // ↳ Prüft „Archiv“
        Console.WriteLine($"OK Erntevergleich · nach Aufbereitung {Euro.Show(difference,true)} im Tagesmarkt, +0,75 € bei Festpreis · {Euro.Show(cash)} Kasse");  // ↳ Gibt $"OK Erntevergleich · nach… aus
        Console.WriteLine("OK Beetvergleich · 2 × 10 l · 11,0 / 1,1 g Salz · 2 / 0 Belastungstage · Ernte und gleiche Preisbasis ohne Umsatz");  // ↳ Gibt "OK Beetvergleich · 2 × 10 l ·… aus
        var old=Pair();  // ↳ Initialisiert old mit Pair()
        for(int i=0;i<28;i++){  // ↳ Wiederholt den Schritt, solange i<28
            Work(old,old.BeginTrial(a,b,TrialQuestion.Spacing));  // ↳ Ruft Work auf
            Work(old,old.EndTrial(Current(old).Number));  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(ValleyStore.Decode(ValleyStore.Encode(old)).Diary.Trials!.Runs.Count==24&&old.F.Money==32&&old.StudyBeds().Count()==2,"Abbruch und Grenze");  // ↳ Prüft „Abbruch und Grenze“
        var p=Pair(true);  // ↳ Initialisiert p mit Pair(true)
        var design=p.CurrentStation()! with{Fine=true};  // ↳ Initialisiert design mit eine Kopie von p.CurrentStation()! mit angepassten Werten
        Work(p,p.ProgramStation(design));  // ↳ Ruft Work auf
        Work(p,p.Order("fill",p.Well.At));Work(p,p.Order("store",p.Pump!.At));  // ↳ Ruft Work auf
        int left=p.At(West)!.Id,right=p.At(East)!.Id;  // ↳ Legt left, right vom Typ int an
        Work(p,p.BeginTrial(left,right,TrialQuestion.Site));  // ↳ Ruft Work auf
        var preview=p.Estimate(design);  // ↳ Initialisiert preview mit p.Estimate(design)
        Check(preview.Litres==9&&Current(p).A.Water==0,"Keine Messung durch Stationsvorschau");  // ↳ Prüft „Keine Messung durch Stationsvorschau“
        Night(p,"rain");  // ↳ Ruft Night auf
        Check(Current(p).A.Automatic==4.5m&&Current(p).B.Automatic==4.5m&&Current(p).A.RainDays==0,"Stationsbuchung");  // ↳ Prüft „Stationsbuchung“
        Night(p);Check(Current(p).A.RainDays==1&&Current(p).A.Water==4.5m,"Regen von der Station getrennt");  // ↳ Ruft Night mit p auf
        Check(Current(ValleyStore.Decode(ValleyStore.Encode(p))).A.Nights==2,"Speichern während der Reife");  // ↳ Prüft „Speichern während der Reife“
        Console.WriteLine("OK Feldversuch · 28 Abbrüche, 24 Berichte · 9 l Station + 1 Regentag · Vorschau ohne Messung");  // ↳ Gibt "OK Feldversuch · 28 Abbrüche,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von TrialTests
