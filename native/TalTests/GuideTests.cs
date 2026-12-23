using Tal;  // ↳ Importiert Tal

static class GuideTests  // ↳ Definiert die Klasse GuideTests
{  // ↳ Beginn von GuideTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Möglichkeiten · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v){  // ↳ Definiert die Aktion Work
        for(int i=0;i<20000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<20000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
        v.Observe();  // ↳ Ruft v.Observe auf
    }  // ↳ Ende von Work
    static void Bed(Valley v){  // ↳ Definiert die Aktion Bed
        Check(v.Order("hoe",new(0,0)).Ok,"Beet vorbereiten");Work(v);  // ↳ Prüft „Beet vorbereiten“
    }  // ↳ Ende von Bed
    static void Invalid(Valley v,Action<Guidance> edit){  // ↳ Definiert die Aktion Invalid
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        edit(copy.S.Guide!);  // ↳ Ruft edit mit copy.S.Guide! auf
        try{ValleyStore.Encode(copy);Check(false,"Fehlerhafte Nachrichten gespeichert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Invalid
    static void SeedHints(){  // ↳ Vergleicht beide Hilfen mit dem Saatplan und dem tatsächlich ausführbaren Auftrag.
        const string crop="radish";  // ↳ Ein einziger Saatvorrat macht jede Abweichung sichtbar.
        int cases=0;  // ↳ Zählt nur vollständig abgeschlossene Kombinationen.
        foreach(int area in new[]{4,8,12}){  // ↳ Drei echte Einzelbeete statt künstlich geänderter Flächenwerte.
            var farm=Valley.Create(263);  // ↳ Hält Wetter und Baugrund über alle Fälle gleich.
            int x=area/2;  // ↳ Zwei Meter Breite und die jeweils nötige Länge.
            Check(farm.PrepareBeds([new(0,0),new(x,0),new(x,2),new(0,2)],PlotStyle.Polygon).Ok,"Saatfläche "+area);Work(farm);  // ↳ Schließt den regulären Bauauftrag ab.
            foreach(string k in farm.F.Seeds.Keys.ToArray())farm.F.Seeds[k]=0;  // ↳ Schließt ungewollte Ausweicharten aus.
            farm.F.DailySeed=true;  // ↳ Bei Fehlbestand soll genau die fehlende Menge zum Kauf angeboten werden.
            var saved=ValleyStore.Encode(farm);  // ↳ Ladetest für jeden Einzelversuch.
            foreach(int density in new[]{0,1})foreach(int delta in new[]{-1,0,1}){  // ↳ Normal und eng mit zu wenig, genau genügend und einer Portion mehr.
                int need=area/4*(density+1),stock=need+delta;  // ↳ Unabhängige Sollwerte ohne Aufruf der produktiven Flächenformel.
                string test=$"{area} m² · Dichte {density} · {stock} Portionen";  // ↳ Nennt im Fehlerfall die genaue Kombination.
                var v=ValleyStore.Decode(saved);v.F.Seeds[crop]=stock;  // ↳ Jeder Fall beginnt ohne Vorgängerauftrag.
                var bed=v.F.Tiles.Single();int id=bed.Id;  // ↳ Bestimmt das Ziel aus dem geladenen Hof.
                Check(bed.SquareMetres==area&&v.RememberSowing(id,crop,density).Ok,test+" · Bereich");  // ↳ Verwendet dieselbe Auswahl wie der Saatplan im Spiel.
                var before=ValleyStore.Encode(v);  // ↳ Abfragen und abgewiesene Aufträge müssen diesen Zustand bewahren.
                var review=v.ReviewSowing();  // ↳ Prüft die Freigabe am konkreten Ziel.
                Check(review.Demand?.Required==need&&review.Demand.Free==stock&&(review.Block=="")==(delta>=0),test+" · Saatplan");  // ↳ Die freie Menge allein reicht nicht als Kriterium.
                var daily=ValleyStore.Decode(before);daily.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Schaltet nur in der zweiten Kopie auf den laufenden Hof um.
                bool Correct(StartStep step)=>step.Site==id&&(delta<0?step is {Stage:StartStage.SeedShop,Item:crop,Units:1}:step is {Stage:StartStage.Seed,SowCrop:crop});  // ↳ Prüft Ziel, Kultur und die einzelne fehlende Portion.
                Check(Correct(v.NextStep(crop,density,id))&&daily.Established&&Correct(daily.NextStep(crop,density,id)),test+" · beide Hinweise");  // ↳ Beide Hofphasen müssen zur gleichen Handlung führen.
                if(density==0)Check(Correct(v.NextStep())&&Correct(daily.NextStep()),test+" · Standardabfrage");  // ↳ Prüft auch die bisherige Schnittstelle ohne explizite Auswahl.
                Check(before.SequenceEqual(ValleyStore.Encode(v)),test+" · Vorschau ohne Buchung");  // ↳ Die Beratung darf weder kaufen noch säen.
                var order=v.Order("sow",v.By(id)!.At,crop,density);  // ↳ Nutzt den echten Ausführungsweg statt eines zweiten Vorschauvergleichs.
                Check(order.Ok==(delta>=0)&&v.FreeSeed(crop)==(delta<0?stock:delta),test+" · Reservierung");  // ↳ Prüft auch den Überschuss bei einer zusätzlichen Portion.
                if(delta<0)Check(before.SequenceEqual(ValleyStore.Encode(v)),test+" · Ablehnung verändert den Hof");  // ↳ Ein fehlgeschlagener Auftrag hinterlässt keine Teilbuchung.
                else{  // ↳ Der erledigte Auftrag muss genau die zuvor reservierte Menge verbrauchen.
                    Check(v.NextStep().Stage==StartStage.SowWork,test+" · kein Doppelauftrag");Work(v);  // ↳ Verplante Beete werden nicht nochmals zum Säen angeboten.
                    Check(bed.Crop==crop&&v.F.Seeds[crop]==delta,test+" · Verbrauch");  // ↳ Prüft den tatsächlichen Bestand nach Abschluss.
                }  // ↳ Ende der Ausführung.
                cases++;  // ↳ Zählt auch die korrekt abgewiesenen Fälle.
            }  // ↳ Ende der Kombinationen pro Fläche.
            if(area!=8)continue;  // ↳ Eine zusätzliche Probe trennt freie Einzelpunkte vom Bedarf des ganzen Beets.
            var points=ValleyStore.Decode(saved);int site=points.F.Tiles.Single().Id;  // ↳ Wählt dasselbe echte Achtquadratmeterbeet.
            points.F.Seeds[crop]=1;points.F.Seeds["carrot"]=2;  // ↳ Die Alternative passt nur beim normalen Abstand.
            Check(points.NextStep(crop,0,site).SowCrop=="carrot"&&points.NextStep(crop,0,site,_=>1).Stage==StartStage.SeedShop,"Alternative und gespeicherter Abstand");  // ↳ Beim Wechsel gilt die Dichte der neuen Kultur.
            points.F.Seeds["carrot"]=0;  // ↳ Die verbleibende Portion reicht für einen Punkt, nicht für das ganze Beet.
            Check(points.DistributeSeeds(site,crop,1,out var one).Ok&&points.CheckSowPoints(site,crop,one).Ok&&points.FreeSeed(crop)==1,"Punktvorschau ohne Reservierung");  // ↳ Die Punktprüfung verwendet die tatsächlich gewählte Anzahl.
            Check(points.SowPoints(site,crop,one).Ok&&points.FreeSeed(crop)==0,"Punktsaat mit einer Portion");Work(points);  // ↳ Bestätigt den begrenzten Auftrag.
            Check(ValleyStore.Decode(ValleyStore.Encode(points)).F.Find(site)?.SpotCount==1,"Punkt nach Laden");  // ↳ Der Auftrag wird nicht zur vollständigen Belegung erweitert.
        }  // ↳ Ende der drei Flächengrößen.
        Check(cases==18,"Unvollständige Saatmatrix");  // ↳ Die Zahlen im Protokoll gelten erst nach allen Gegenproben.
        Console.WriteLine("OK SAATHINWEIS · 18 Fälle · 4/8/12 m² · normal und eng · Erstverkauf, Tageshinweis, Saatplan und Auftrag · Alternative und Punktsaat");  // ↳ Eindeutiger Nachweis für die Bereichsprüfung.
    }  // ↳ Ende der Saatproben.
    static void RowHints(){  // ↳ Der Saatplan liegt vor dem ersten Punkt im angrenzenden Abschnitt vor.
        var v=Valley.Create(263);v.F.Money=300;  // ↳ Die freie Fläche entspricht dem schmalen Streifen der Teilungsprobe.
        Check(v.PrepareBeds([new(84,0),new(200,0),new(200,400),new(84,400)],PlotStyle.InkBed).Ok,"Beet für Reihenhinweis");Work(v);  // ↳ Die linke Reihe liegt acht Zentimeter neben der Teilungsgrenze.
        int strip=v.F.Tiles.Single().Id;Check(v.SplitBed(strip,false,1).Ok,"Streifen für Saatplan");  // ↳ Die Reihengeometrie folgt dem echten Beet.
        int next=v.F.Tiles.Single(t=>t.Id!=strip).Id;  // ↳ Die Nachbarfläche wird erst nach dem Merken belegt.
        foreach(var key in v.F.Seeds.Keys.ToArray())v.F.Seeds[key]=0;  // ↳ Keine andere freie Kultur soll den Abstandsgrund verdecken.
        v.F.Seeds["radish"]=v.F.Seeds["carrot"]=1;  // ↳ Die Saatmenge bleibt für jedes Vorhaben ausreichend.
        Check(v.RememberSowing(strip,"radish",0).Ok,"Freie Reihe vormerken");var plan=v.Diary.Sowing!;  // ↳ Der Plan selbst erteilt keinen Auftrag.
        Check(v.SowingOutlet(plan)!=null&&v.SowPoints(next,"carrot",[new(-45,0)]).Ok,"Nachbarpunkt nach dem Plan");  // ↳ Die Möhre verkürzt den Abstand auf dreizehn Zentimeter.
        Check(v.ReviewSowing().Demand==null&&v.SowingOutlet(plan)==null,"Vorgemerkter Punkt sperrt die Vorausschau");Work(v);  // ↳ Auch die noch nicht ausgeführte Saat zählt.
        v.F.Find(next)!.Soil.SetMoisture(75);v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Ohne vorrangige Wasseraufgabe beide Hilfestufen nach Laden prüfen.
        var before=ValleyStore.Encode(v);var review=v.ReviewSowing();  // ↳ Kein Auftrag darf einen unbrauchbaren Entwurf verbrauchen.
        var daily=ValleyStore.Decode(before);daily.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Nur die zweite Kopie ist ein laufender Hof.
        foreach(var hint in new[]{v.NextStep("radish",0,strip),daily.NextStep()})  // ↳ Festes Ziel und allgemeine Empfehlung teilen die Abstandsregel.
            Check(hint.Waiting&&hint.Site==0&&hint.Detail.Contains("14 cm"),"Kein Zielpfeil zur gesperrten Reihe · "+hint.Title+" · "+hint.Detail);  // ↳ Ein Einkauf würde den Platzmangel nicht beheben.
        Check(review.Demand==null&&review.Block.Contains("14 cm")&&v.SowingOutlet(plan)==null&&v.PlanOpenSeed("radish",0).OpenBeds==0,"Kein Einkauf oder Erlös für die gesperrte Reihe");  // ↳ Die Ursache bleibt sichtbar.
        Check(!v.RememberSowing(strip,"radish",0).Ok&&!v.FinishSeedDraft(plan,true).Ok&&v.CheckSowPoints(strip,"radish",[new(0,100)]).Ok&&  // ↳ Ein gezielter Punkt abseits der Möhre bleibt möglich.
            before.SequenceEqual(ValleyStore.Encode(v)),"Abstandssperre ohne Buchung oder Planverlust");  // ↳ Alle Vorschauen und Ablehnungen bleiben folgenlos.
        Check(v.SetPlace(next,0,new(-44,0)).Ok&&v.ReviewSowing().Block==""&&v.SowingOutlet(plan)!=null&&  // ↳ Ein Zentimeter mehr genügt für die ursprüngliche Reihe.
            v.NextStep("radish",0,strip).Site==strip&&v.FinishSeedDraft(plan,true).Ok,"Freigabe am Mindestabstand");  // ↳ Nur die ausdrückliche Bestätigung vergibt den Auftrag.
        Work(v);Check(v.F.Find(strip)!.Crop=="radish"&&v.F.Seeds["radish"]==0&&v.Diary.Sowing==null,"Gemerkte Reihe einmal ausgeführt");  // ↳ Erst die Arbeit verbraucht die Saat.
        Console.WriteLine("OK REIHENHINWEIS · Nachbarpunkt, Laden, gesperrte Reihe ohne Absatz, freier Einzelpunkt und Freigabe bei 14 cm");  // ↳ Belegt die gemeinsame Prüfung von Tageshilfe und Plan.
    }  // ↳ Ende der Gegenprobe für gemerkte Reihen.
    static void FarmGoal(){  // ↳ Prüft die freiwillige Zielwahl unabhängig vom heutigen Angebot am Hof.
        var v=Valley.Create(263);  // ↳ Ohne angebautes Beet fehlen die Voraussetzungen für einen Sortenvergleich.
        v.StudyCourse("first");  // ↳ Ein laufender Lernweg darf beim Zielwechsel keinen Fortschritt verlieren.
        v.ConfigureGuide(v.HelpState with{Pinned="stock"});  // ↳ Auch ein angehefteter Hilfeartikel hat einen eigenen Speicherplatz.
        var old=System.Text.Json.JsonSerializer.SerializeToElement(v.HelpState,Bloom.Data.Json);  // ↳ Verwendet dieselben Feldnamen wie das Speicherformat des Spiels.
        Check(!old.TryGetProperty("goal",out _)&&!old.TryGetProperty("goalHidden",out _),"Feldfolge ohne Vorhaben");  // ↳ Beide neuen Felder fehlen wie in älteren Hilfeeinstellungen.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Lädt den Hof mit den bisherigen Hilfefeldern.
        Check(v.HelpState is {Goal:null,GoalHidden:false}&&v.VarietyPair()==null,"Kein Vorhaben ohne Wahl");  // ↳ Ein fehlendes Beet erzeugt kein Ersatzziel.
        var before=ValleyStore.Encode(v);  // ↳ Der abschließende Vergleich umfasst Aufträge, Zeit, Kasse und Lernfortschritt.
        foreach(string key in new[]{"trial","dispatch","balance"}){  // ↳ Jeder Wechsel ersetzt genau die vorige Wahl.
            v.ConfigureGuide(v.HelpState with{Goal=key,GoalHidden=false});  // ↳ Die Auswahl benötigt keine Freigabe für eine Spielhandlung.
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Eine Pause darf weder einen Auftrag auslösen noch das Ziel neu bestimmen.
            Check(v.HelpState is {GoalHidden:false,Pinned:"stock",Course:"first"}&&v.HelpState.Goal==key&&!v.Busy,"Wiederaufnahme "+key);  // ↳ Das Vorhaben bleibt vom Artikel und Lernweg getrennt.
            v.ConfigureGuide(v.HelpState with{GoalHidden=true});  // ↳ Nur die Markierung ausblenden.
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Auch nach dem Laden bleibt das ausgeblendete Ziel auffindbar.
            Check(v.HelpState.GoalHidden&&v.HelpState.Goal==key,"Ausgeblendetes Vorhaben "+key);  // ↳ Verhindert stillen Wechsel auf einen gerade verfügbaren Weg.
            v.ConfigureGuide(v.HelpState with{GoalHidden=false});  // ↳ Die Rückkehr erfordert keine erneute Auswahl.
            Check(!v.HelpState.GoalHidden&&v.HelpState.Goal==key,"Vorhaben wieder anzeigen "+key);  // ↳ Prüft die wieder sichtbare Kennung.
        }  // ↳ Ende der drei Vorhaben.
        foreach(var bad in new[]{v.HelpState with{Goal=""},v.HelpState with{Goal="garden"},v.HelpState with{Goal=null,GoalHidden=true}}){  // ↳ Auch ein gültiges Hilfethema ist kein weiteres Hofvorhaben.
            try{v.ConfigureGuide(bad);Check(false,"Ungültiges Vorhaben übernommen");}  // ↳ Die normale Einstellungsfunktion muss die Eingabe ablehnen.
            catch(ArgumentException){}  // ↳ Nur der erwartete Eingabefehler zählt als Ablehnung.
            Check(v.HelpState is {Goal:"balance",GoalHidden:false},"Bisherige Wahl nach Ablehnung");  // ↳ Eine abgewiesene Einstellung darf die echte Wahl nicht löschen.
            Invalid(v,g=>g.Help=bad);  // ↳ Auch die Spielstandprüfung muss manipulierte Hilfedaten erkennen.
        }  // ↳ Ende der Gegenproben.
        v.ConfigureGuide(v.HelpState with{Goal=null,GoalHidden=false});  // ↳ Freies Spielen wieder ohne Vorhaben fortsetzen.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Wahl, Wechsel und Laden ohne sonstige Änderung");  // ↳ Jede weitere gespeicherte Wirkung würde den Ausgangsstand verändern.
        Console.WriteLine("OK HOFVORHABEN · drei Ziele, Wechsel, Ausblenden und Laden ohne Buchung, ungültige Wahl gesperrt");  // ↳ Meldet nur die geprüfte Kernfunktion.
    }  // ↳ Ende der Prüfung der Hofvorhaben.
    // BP-066.14 · Jeder Anlass der Börse mit seiner Ware: jeder Satz aus Boersenanlaesse.psv mit jeder Ware, bei Lieferungen
    // mit jedem Nachbarhof. Seit BP-066.14 nennt die Hofpost die Ware nur noch im Anlass, nicht mehr hinter „Kurs“.
    static readonly Lazy<Dictionary<string,string>> Causes=new(()=>{  // ↳ Anlass zu Warenschlüssel, einmal je Lauf aufgebaut
        var all=new Dictionary<string,string>(StringComparer.Ordinal);  // ↳ Genaue Zeichenfolgen
        foreach(var r in MarketCauseBook.All)foreach(var (key,good) in Valley.Content.Goods)  // ↳ Jeder Satz mit jeder Ware
            foreach(var estate in r.Kind==MarketCauseBook.Delivery?Enumerable.Range(0,3).Select(Valley.EstateName):[""])  // ↳ Lieferungen mit jedem Nachbarhof
                Check(all.TryAdd(MarketCauseBook.Compose(r.Text,good.Name,estate),key),"Anlass zu zwei Waren · "+r.Text);  // ↳ Jeder Anlass gehört zu genau einer Ware
        return all;  // ↳ Fertiges Verzeichnis
    });  // ↳ Ende von Causes
    // BP-137.01 · Ware einer Marktmeldung aus ihrem festen Satzbau. Meldungen mit Ziel und ohne einzelne Ware liefern null.
    static string? PostGood(Bulletin b){  // ↳ Börse, Nachbarhof und Tagesnachfrage nennen die Ware an fester Stelle.
        if(b.Kind!=BulletinKind.Market||b.Path!="")return null;  // ↳ Fachmarkt, Rückgabe, Lager und Dorfkalender haben ein Ziel und eigene Regeln.
        var keys=Valley.Content.Goods.Where(g=>  // ↳ Waren an fester Stelle im Text.
            b.Text.Contains($" × {g.Value.Name} ",StringComparison.Ordinal)||b.Text.Contains($" × {g.Value.Name}.",StringComparison.Ordinal)||  // ↳ Nachbarhof: „4 × Möhre an den Regionalmarkt“ oder „3 × Kopfsalat.“.
            b.Text.StartsWith($"Heute gefragt · {g.Value.Name}. ",StringComparison.Ordinal)).Select(g=>g.Key).ToList();  // ↳ Tagesnachfrage am Hofstand.
        int at=b.Text.LastIndexOf(". Kurs ",StringComparison.Ordinal);  // ↳ Börse: „Börse · Anlass. Kurs −14,3 %.“
        if(b.Text.StartsWith("Börse · ",StringComparison.Ordinal)&&at>8&&Causes.Value.TryGetValue(b.Text[8..at],out var traded))keys.Add(traded);  // ↳ Ware aus dem Anlass.
        Check(keys.Count<=1,"Ware der Meldung eindeutig · "+b.Text);  // ↳ Zwei gleichnamige Waren würden die Probe verfälschen.
        return keys.FirstOrDefault();  // ↳ Weltmarkt und Dorfleben nennen keine einzelne Ware.
    }  // ↳ Ende von PostGood
    // BP-137.01 · Börse, Nachbarhöfe und Tagesnachfrage melden sich zu jeder Ware, neu zählt die Meldung nur zu eigener Ware.
    // Ein neuer Hof wie im Spiel ruht zwölf Nächte ohne Spielzug. Er hat nur Saat für Radieschen und Möhre im Haus.
    public static void MarketPost(){  // ↳ Hofpost ohne Marktrauschen, auch einzeln mit --hofpost.
        var v=Valley.NewFarm(4711);v.BeginObserving();  // ↳ Dieselbe Welt wie beim Durchspielen, mit Börse, Nachbarhöfen und Dorfleben.
        Valley Copy()=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Jede Regelprobe ändert genau eine Sache an einer Kopie.
        Check(v.OwnGood("radish")&&v.OwnGood("carrot")&&!v.OwnGood("lettuce")&&!v.OwnGood("apple"),"Startsaat ist eigene Ware, Kopfsalat und Apfel nicht");  // ↳ Ausgangslage des neuen Hofs.
        var c=Copy();c.F.Seeds["lettuce"]=1;Check(c.OwnGood("lettuce"),"Saat im Haus");  // ↳ Eine Portion genügt.
        c=Copy();c.F.Tiles.Add(new Bloom.Tile{Plan="lettuce"});Check(c.OwnGood("lettuce"),"Geplantes Beet");  // ↳ Der Beetplan zählt schon vor der Aussaat.
        c=Copy();c.F.Tiles.Add(new Bloom.Tile{Crop="lettuce"});Check(c.OwnGood("lettuce"),"Wachsendes Beet");  // ↳ Die gesäte Kultur zählt bis zur Ernte.
        c=Copy();c.S.Lots.Add(new Lot(1,"lettuce",1,0,c.F.Day,c.F.Day+3));Check(!c.OwnGood("lettuce"),"Leere Charge");  // ↳ Ein leerer Posten ist keine Ware.
        c.S.Lots[^1]=c.S.Lots[^1] with{N=2};Check(c.OwnGood("lettuce"),"Ware im Lager");  // ↳ Zwei Stück im Lager.
        c=Copy();c.S.Trees.Add(new FruitTree{Id=1});Check(c.OwnGood("apple"),"Eigener Obstbaum");  // ↳ Ein Baum ohne Sorte trägt Äpfel.
        c=Copy();c.F.Log.Made["lettuce"]=1;Check(c.OwnGood("lettuce"),"Heute hergestellt");  // ↳ Der laufende Tag zählt mit.
        c=Copy();c.F.Reports.Add(new Bloom.Report{Day=c.F.Day-Valley.OwnGoodDays,Log=new Bloom.Daybook{Sales={["lettuce"]=2}}});  // ↳ Verkauf genau vor 14 Tagen.
        Check(c.OwnGood("lettuce"),"Verkauf vor 14 Tagen");  // ↳ Die Grenze gehört noch dazu.
        c=Copy();c.F.Reports.Add(new Bloom.Report{Day=c.F.Day-Valley.OwnGoodDays-1,Log=new Bloom.Daybook{Harvest={["lettuce"]=2}}});  // ↳ Ernte vor 15 Tagen.
        Check(!c.OwnGood("lettuce"),"Ernte vor 15 Tagen");  // ↳ Ältere Tage zählen nicht mehr.
        // Zwölf Nächte ohne Spielzug. Jede Marktmeldung zu einer Ware steht im Verlauf, neu nur zu eigener Ware.
        int total=0,fresh=0,exchange=0;var states=new Dictionary<int,byte[]>();var heard=new List<(int Day,string Good,string Text)>();  // ↳ Zähler samt Börsenmeldungen, Stände vor jeder Nacht und gelesene Meldungen.
        for(int night=0;night<12;night++){  // ↳ Zwölf Nächte, so lange wie der Lernweg bis zum laufenden Hof.
            states[v.F.Day+1]=ValleyStore.Encode(v);  // ↳ Stand vor der Nacht für die Gegenprobe.
            Check(v.Finish().Ok,"Nacht "+night);v.Observe();  // ↳ Tagesabschluss wie mit „Ausruhen“, danach die Hofpost wie im Spiel.
            foreach(var b in v.Notices.Where(n=>n.Day==v.F.Day)){  // ↳ Alle Meldungen des neuen Morgens.
                if(PostGood(b) is not {} good)continue;  // ↳ Nur Meldungen zu einer einzelnen Ware.
                total++;if(b.Read)heard.Add((v.F.Day,good,b.Text));else fresh++;  // ↳ Zählt neue und gelesene Meldungen.
                if(b.Text.StartsWith("Börse · ",StringComparison.Ordinal))exchange++;  // ↳ Börsenmeldung mit Ware aus dem Anlass (BP-066.14).
                Check(b.Read==!v.OwnGood(good),$"Tag {v.F.Day} · {(b.Read?"gelesen":"neu")} · {b.Text}");  // ↳ Lesestand folgt allein der eigenen Ware.
            }  // ↳ Ende der Meldungen des Morgens.
        }  // ↳ Ende der Nächte.
        Check(heard.Count>0&&v.Notices.Count(n=>n.Kind==BulletinKind.Market&&!n.Read&&PostGood(n) is {} g&&!v.OwnGood(g))==0,"Fremde Ware nicht als neu");  // ↳ Keine einzige neue Meldung zu fremder Ware.
        Check(exchange>0&&v.Notices.Where(n=>n.Text.StartsWith("Börse · ",StringComparison.Ordinal)).All(n=>PostGood(n)!=null),"Börsenmeldung ohne erkannte Ware");  // ↳ Jede Börsenmeldung zählt mit, auch mit wechselndem Anlass.
        // Gegenprobe: derselbe Morgen mit einer Portion Saat der gemeldeten Kultur. Die gleiche Meldung zählt dann als neu.
        var probe=heard.FirstOrDefault(h=>Valley.Content.Crop(h.Good)&&h.Text.Contains(" × ",StringComparison.Ordinal));  // ↳ Bevorzugt eine Lieferung eines Nachbarhofs.
        if(probe.Text==null)probe=heard.FirstOrDefault(h=>Valley.Content.Crop(h.Good));  // ↳ Sonst eine Börsenmeldung zu einer Beetkultur.
        Check(probe.Text!=null,"Gelesene Meldung zu einer Beetkultur");  // ↳ Ohne Kultur gäbe es keine Saat für die Gegenprobe.
        var again=ValleyStore.Decode(states[probe.Day]);again.F.Seeds[probe.Good]=1;  // ↳ Einzige Änderung am Stand vor der Nacht.
        Check(again.Finish().Ok&&again.Notices.Any(n=>n.Day==probe.Day&&n.Text==probe.Text&&!n.Read)&&!again.Notices.Any(n=>n.Day==probe.Day&&n.Text==probe.Text&&n.Read),  // ↳ Gleiche Meldung, jetzt neu.
            "Gleiche Meldung mit eigener Saat neu · "+probe.Text);  // ↳ Nennt die Meldung bei einem Fehler.
        // Tagesnachfrage am Hofstand: fremde Ware gelesen, eigene Ware neu.
        c=Copy();  // ↳ Hof nach zwölf Nächten.
        Check(c.SetDemand("lettuce","Probe").Ok&&c.Notices[0] is {Kind:BulletinKind.Market,Read:true}&&c.Notices[0].Text.StartsWith("Heute gefragt · Kopfsalat. ",StringComparison.Ordinal),"Tagesnachfrage zu fremder Ware");  // ↳ Steht gelesen im Verlauf.
        Check(c.SetDemand("carrot","Probe").Ok&&c.Notices[0] is {Kind:BulletinKind.Market,Read:false}&&c.Notices[0].Text.StartsWith("Heute gefragt · Möhre. ",StringComparison.Ordinal),"Tagesnachfrage zu eigener Ware");  // ↳ Zählt als neu.
        var back=FarmFixtures.CheckedReload(v,Check);  // ↳ Lesestand übersteht Speichern und Laden bytegenau.
        Check(back.Notices.Count(n=>!n.Read)==v.Notices.Count(n=>!n.Read),"Ungelesene nach dem Laden");  // ↳ Gleicher Zähler auf „Mehr“ nach dem Laden.
        Console.WriteLine($"OK HOFPOST MARKT · Hof 4711 · 12 Nächte ohne Spielzug · {total} Meldungen zu einzelnen Waren, {fresh} neu zu eigener Ware, {heard.Count} gelesen im Verlauf · "+  // ↳ Zählt die Meldungen des Laufs.
            "Saat, Beetplan, Beet, Lager, Obstbaum, heute und 14 Tage zurück · gleiche Meldung mit eigener Saat neu · Tagesnachfrage · Laden");  // ↳ Nennt die geprüften Regeln.
    }  // ↳ Ende von MarketPost
    // BP-136.01 · Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe und Umland haben je ein Hilfethema mit eigenem Ziel,
    // seit BP-012.01 auch die Landkarte.
    // Vorher öffnete F1 in diesen Fenstern die allgemeine Hilfe. Talgeschichte und Dorfkalender nennen eine fehlende Voraussetzung.
    public static void WindowHelp(){  // ↳ Auch einzeln mit --fensterhilfe.
        string[] keys=["story","events","friends","boerse","rivals","umland","sky","rain","settlement","farm","karte","hausbau"];  // ↳ Hilfethemen, gleichnamig mit ihren Fenstern, seit Paket 9 auch Wetterstation, Regenmesser und Ortsentwicklung, seit Paket 11 die Betriebsübersicht, zuletzt die Landkarte (BP-012.01).
        Destination[] goals=[Destination.ShowStory,Destination.ShowCalendar,Destination.ShowFriends,Destination.ShowExchange,Destination.ShowRivals,Destination.ShowOutskirts,  // ↳ Je Thema ein eigenes Ziel.
            Destination.ShowSky,Destination.ShowRainGauges,Destination.ShowSettlement,Destination.Farm,Destination.ShowLandMap,Destination.ShowHouseBuild];  // ↳ Die vier neueren Fenster stehen jedem Hof offen, die Betriebsübersicht nutzt das Ziel „Zum Betrieb“ vom Dorfsee, die Landkarte ihr eigenes.
        static Opportunity Get(Valley v,string key)=>v.Possibilities().Single(e=>e.Key==key);  // ↳ Eintrag nach heutigem Stand des Hofs.
        var old=Valley.Create(263);var fresh=Valley.NewFarm(263);fresh.BeginStory();  // ↳ Ältere Ortsanlage ohne Dorfplatz und Geschichte, dazu ein neuer Hof wie im Spiel.
        byte[] before=ValleyStore.Encode(fresh);  // ↳ Stand vor dem Lesen.
        Check(keys.Select((k,i)=>Explanation.All.ContainsKey(k)&&Get(fresh,k).Go==goals[i]&&Get(old,k).Go==goals[i]).All(x=>x),"Hilfethema und Ziel je Fenster");  // ↳ Thema und Fenster gehören auf beiden Höfen zusammen.
        // Die Umland-Hilfe findet jeden Ort am Wanderweg, auch den Talhang (BP-093.04), der neben diesem Paket entstand.
        Check(new[]{"Wald","Bach","Hang"}.All(w=>Explanation.All["umland"].Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal)),"Umland-Hilfe kennt Wald, Bach und Hang");  // ↳ Die Hilfesuche nach „Hang“ führt zum Umland.
        Check(Get(old,"story").Block=="Die Talgeschichte ist auf diesem Hof nicht eingeschaltet."&&Get(old,"events").Block!=""&&  // ↳ Ohne Geschichte und Dorfplatz fehlt eine Voraussetzung.
            keys.Skip(2).All(k=>Get(old,k).Ready),"Ältere Ortsanlage");  // ↳ Freunde, Börse, Nachbarhöfe und Umland stehen auch dort offen.
        Check(Get(fresh,"story").Block=="Kapitel 1 beginnt am Morgen nach dem Hofaufbau."&&keys.Skip(1).All(k=>Get(fresh,k).Ready),"Neuer Hof vor dem Hofaufbau");  // ↳ Nur die Geschichte wartet auf den laufenden Hof.
        // Die Ego-Ansicht ist kein Fenster, hat aber ein eigenes Thema und einen Eintrag, der in die Ansicht wechselt.
        Check(Explanation.All.ContainsKey("ego")&&Get(fresh,"ego") is {Go:Destination.Ego,Ready:true,Link:"Zur Ego-Ansicht"}&&Get(old,"ego").Ready,"Ego-Ansicht mit eigenem Thema");  // ↳ Auf beiden Höfen offen.
        Check(ValleyStore.Encode(fresh).SequenceEqual(before),"Lesen ändert den Hof nicht");  // ↳ Die Hilfe bucht nichts.
        var told=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Schaugarten029.bloomtal")));told.BeginStory();  // ↳ Laufender Hof aus einem früheren Spielstand.
        Check(!Get(told,"story").Ready&&told.Finish().Ok&&told.StoryOpened==1&&Get(told,"story").Ready,"Kapitel 1 gibt den Eintrag frei");  // ↳ Am nächsten Morgen ist die Talgeschichte offen.
        // Mischkultur und Sitzplatzberatung: Die Mischkultur braucht ein leeres eigenes Beet, sonst führt der Eintrag zur Beetplanung.
        var plain=Valley.Create(263);  // ↳ Ältere Ortsanlage noch ohne Beet.
        Check(Explanation.All.ContainsKey("mixed")&&Explanation.All.ContainsKey("retreat")&&  // ↳ Beide Fenster haben ein gleichnamiges Thema.
            Get(plain,"mixed") is {Go:Destination.ShowMixed,Site:0,Block:"Lege zuerst ein Beet an.",Link:"Beete planen"}&&  // ↳ Ohne Beet der Weg zum Anlegen.
            Get(plain,"retreat") is {Go:Destination.ShowSeats,Ready:true},"Hof ohne Beet");  // ↳ Die Beratung ist kostenlos und steht jedem Hof offen.
        // Bodenarten: Das Fenster „soil“ hat das Thema „bodenart“, denn „soil“ erklärt im Wasserbuch die Salzbelastung.
        Check(Explanation.All.ContainsKey("bodenart")&&!plain.SoilPlotsExist&&  // ↳ Eigenes Thema, noch keine Fläche in der Liste.
            Get(plain,"bodenart") is {Go:Destination.ShowSoilTypes,Block:"Lege zuerst ein Beet im Freiland an.",Link:"Beete planen"},"Bodenarten ohne Beet");  // ↳ Ohne Freilandbeet der Weg zum Anlegen.
        Bed(plain);int bed=plain.F.Tiles.Single().Id;  // ↳ Ein frisch gegrabenes, leeres Beet.
        Check(plain.SoilPlotsExist&&plain.SoilPlots().Single().Id==bed&&Get(plain,"bodenart") is {Ready:true,Link:"Bodenarten öffnen"},"Bodenarten mit Freilandbeet");  // ↳ Ab dem ersten Beet öffnet der Eintrag die Liste mit genau diesem Beet.
        Check(Get(plain,"mixed") is {Ready:true,Link:"Mischkultur öffnen"} open&&open.Site==bed,"Leeres Beet für die Mischkultur");  // ↳ Das Ziel ist genau dieses Beet.
        foreach(string k in plain.F.Seeds.Keys.ToArray())plain.F.Seeds[k]=0;plain.F.Seeds["radish"]=1;  // ↳ Genau eine Portion für vier Quadratmeter.
        Check(plain.Order("sow",plain.By(bed)!.At,"radish",0).Ok,"Aussaat auf dem Beet");Work(plain);  // ↳ Über den echten Arbeitsgang.
        Check(Get(plain,"mixed") is {Ready:false,Site:0,Link:"Beete planen"} planted&&  // ↳ Ein bepflanztes Beet lässt sich nicht teilen.
            planted.Block=="Alle eigenen Beete sind bepflanzt. Teile ein Beet nach der Ernte oder lege ein neues an.","Bepflanztes Beet");  // ↳ Der Sperrgrund nennt beide Wege.
        Console.WriteLine("OK FENSTERHILFE · Talgeschichte, Dorfkalender, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, Bodenarten, "+  // ↳ Nennt die geprüften Fenster.
            "Ortsentwicklung, Betrieb, Landkarte und Hausbau je mit Hilfethema und eigenem Ziel, dazu die Ego-Ansicht · Talgeschichte ab Kapitel 1, Dorfkalender nur mit Dorfplatz, Mischkultur nur mit leerem Beet, Bodenarten nur mit Freilandbeet · "+  // ↳ Voraussetzungen der Einträge.
            "Lesen ändert den Hof nicht");  // ↳ Die Hilfe bucht nichts.
    }  // ↳ Ende von WindowHelp
    // Versicherung und Hofübergabe der Hofkasse haben eigene Hilfethemen. Bisher erklärten F1 und Kurzhilfe dort die Hofkasse mit dem Kredit (BP-136.01).
    public static void CashHelp(){  // ↳ Auch einzeln mit --kassenhilfe.
        var cover=Explanation.All["cover"];var hand=Explanation.All["takeover"];  // ↳ Die Themen der beiden Seiten.
        Check(cover.Path=="Öffne im Hofbuch die Hofkasse und wähle „Versicherung“."&&  // ↳ Weg wie in der Spielprobe.
            cover.Here.StartsWith("Unter „Police“ wählst du „Grunddeckung“ oder „Mit Spätfrost“",StringComparison.Ordinal)&&  // ↳ Erster Schritt auf der Seite mit ihren beiden Knöpfen.
            cover.First=="chain"&&cover.Second=="bank","Weg und Schritte der Versicherungshilfe · "+cover.Path);  // ↳ Querverweise zur Wirkungskette und zur Hofkasse.
        Check(cover.Risk.Contains($"{CropCover.Share*100:0} %",StringComparison.Ordinal)&&cover.Risk.Contains("Hagel bleibt ausgeschlossen",StringComparison.Ordinal),  // ↳ Ändert sich der Anteil der Police, fällt der alte Text auf.
            "Folgen mit dem Anteil der Police · "+cover.Risk);  // ↳ Nennt den Text im Fehlerfall.
        Check(hand.Path=="Öffne im Hofbuch die Hofkasse und wähle unter „Kassenstand“ die „Hofübergabe“."&&  // ↳ Weg wie in der Spielprobe.
            hand.Here.StartsWith("Trage den Namen der Person ein, die übernimmt",StringComparison.Ordinal)&&  // ↳ Erster Schritt auf der Seite.
            hand.First=="bank"&&hand.Second=="chronicle","Weg und Schritte der Übergabehilfe · "+hand.Path);  // ↳ Querverweise zur Hofkasse und zur Hofchronik.
        Check(hand.Risk.Contains("einmal am Tag",StringComparison.Ordinal)&&hand.Risk.Contains("laufende Arbeit",StringComparison.Ordinal),"Folgen mit den Sperren der Übergabe · "+hand.Risk);  // ↳ Dieselben Grenzen wie in TakeoverBlock.
        string[] insure=["Versicherung","Ernteversicherung","Police","Schadensbeleg","Grunddeckung"],succession=["Hofübergabe","Nachfolge","Hofleitung","Generationswechsel"];  // ↳ Wörter, unter denen die Hilfe die Seiten findet.
        Check(insure.All(w=>cover.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal))&&  // ↳ Die Hilfesuche führt zur Versicherung …
            succession.All(w=>hand.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal)),"Suchwörter der Kassenhilfe");  // ↳ … und zur Hofübergabe.
        var insured=Valley.Create(263);Check(insured.SetDryRule(3).Ok&&insured.TakeCover().Ok&&insured.Insured,"Police abgeschlossen");  // ↳ Hof mit laufender Police.
        foreach(var v in new[]{Valley.Create(263),Valley.NewFarm(263),insured}){  // ↳ Älterer Hof, neuer Hof und Hof mit Police.
            byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Lesen.
            var all=v.Possibilities().ToList();  // ↳ Einträge nach heutigem Stand des Hofs.
            Check(all.Single(o=>o.Key=="cover") is {Go:Destination.ShowCover,Ready:true,Area:GuideArea.Betrieb,Title:"Ernte gegen Wetter versichern",Link:"Versicherung öffnen"}&&  // ↳ Offen, auch mit laufender Police.
                all.Single(o=>o.Key=="takeover") is {Go:Destination.ShowTakeover,Ready:true,Area:GuideArea.Betrieb,Title:"Hof an eine andere Person übergeben",Link:"Hofübergabe öffnen"},  // ↳ Die Übergabe steht jedem Hof offen.
                "Einträge unter Möglichkeiten am Hof");  // ↳ Nennt den Schritt.
            Check(ValleyStore.Encode(v).SequenceEqual(before),"Lesen ändert den Hof nicht");  // ↳ Die Hilfe bucht nichts.
        }  // ↳ Ende der Höfe
        Console.WriteLine($"OK KASSENHILFE · Versicherung und Hofübergabe mit eigenem Thema, Weg in die Hofkasse und erstem Schritt auf der Seite · "+  // ↳ Nennt die geprüften Themen.
            $"Folgen mit {CropCover.Share*100:0} % Erstattung ohne Hagel und einer Übergabe am Tag nach abgeschlossener Arbeit · Suchwörter und Einträge unter Möglichkeiten auf drei Höfen · Lesen ändert den Hof nicht");  // ↳ Folgen, Suche und Einträge.
    }  // ↳ Ende von CashHelp
    // Betriebsübersicht, Betriebsregeln und Ursachen im Hofbuch haben eigene Hilfethemen. Bis zum 23.12. erklärten F1 und Kurzhilfe dort den Zeitvergleich (BP-136.01).
    public static void LedgerHelp(){  // ↳ Auch einzeln mit --hofbuchhilfe.
        var lage=Explanation.All["uebersicht"];var rule=Explanation.All["regeln"];var cause=Explanation.All["ursachen"];  // ↳ Die Themen der drei Seiten.
        Check(lage.Path=="Öffne im Hofbuch „Übersicht“."&&lage.Here.StartsWith("Prüfe zuerst die Zeilen mit „wichtig“ oder „dringend“",StringComparison.Ordinal)&&  // ↳ Weg über die Seitenleiste, dann der erste Schritt.
            lage.First=="regeln"&&lage.Second=="ursachen","Weg und Schritte der Übersichtshilfe · "+lage.Path);  // ↳ Querverweise zu den beiden Seiten hinter der Übersicht.
        Check(rule.Path=="Öffne im Hofbuch „Übersicht“ und wähle „Regeln“."&&rule.Here.StartsWith("Unter „Neue Regel“ wählst du Auslöser und Grenze",StringComparison.Ordinal)&&  // ↳ Weg wie in der Spielprobe.
            rule.First=="post"&&rule.Second=="uebersicht","Weg und Schritte der Regelhilfe · "+rule.Path);  // ↳ Querverweise zur Hofpost und zur Übersicht.
        Check(cause.Path=="Öffne im Hofbuch „Übersicht“ und wähle „Ursachen“."&&cause.Here.StartsWith("Wähle unter „Beete“ links ein Beet",StringComparison.Ordinal)&&  // ↳ Weg wie in der Spielprobe.
            cause.First=="nature"&&cause.Second=="chain","Weg und Schritte der Ursachenhilfe · "+cause.Path);  // ↳ Querverweise zum Pflanzenverlauf und zur Wirkungskette.
        var plain=Valley.Create(263);var rows=plain.Overview();  // ↳ Die Zeilen eines älteren Hofs.
        Check(rows.Count==9&&rows[0].Title=="Zahlungsfähigkeit"&&rows[^1].Title=="Wetterrisiko"&&lage.Here.Contains("neun Zeilen von „Zahlungsfähigkeit“ bis „Wetterrisiko“",StringComparison.Ordinal),  // ↳ Ändert sich die Übersicht, fällt der alte Text auf.
            "Neun Zeilen von der Zahlungsfähigkeit bis zum Wetterrisiko · "+lage.Here);  // ↳ Nennt den Text im Fehlerfall.
        Check(rule.Risk.Contains($"höchstens {RuleBook.MaxRules} Regeln",StringComparison.Ordinal)&&rule.Risk.Contains("„Kasse“ und „Vertrag“ melden nur",StringComparison.Ordinal)&&  // ↳ Dieselben Grenzen wie in RuleBook.
            RuleBook.ActionOf("cash")==null&&RuleBook.ActionOf("deal")==null,"Folgen mit den Grenzen der Regeln · "+rule.Risk);  // ↳ Kasse und Vertrag haben keine Handlung.
        Check(Valley.FarmQuestionKeys.Length==8&&cause.Here.Contains("acht Warum-Fragen",StringComparison.Ordinal),"Acht Warum-Fragen · "+cause.Here);  // ↳ Dieselbe Zahl wie unter „Betrieb“.
        string[] look=["Betriebsübersicht","Lage","Zahlungsfähigkeit","Wetterrisiko","Absatz"],act=["Betriebsregeln","Automatik","Auslöser","Kostenlimit","Vorschlag"],why=["Ursache","Güte","Ertrag","Warum","Wetterfolgen"];  // ↳ Wörter, unter denen die Hilfe die Seiten findet.
        Check(look.All(w=>lage.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal))&&act.All(w=>rule.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal))&&  // ↳ Die Hilfesuche führt zur Übersicht und zu den Regeln …
            why.All(w=>cause.Index.Contains(DiscoverySearch.Normalize(w),StringComparison.Ordinal)),"Suchwörter der Hofbuchhilfe");  // ↳ … und zu den Ursachen.
        var ruled=Valley.Create(263);Check(ruled.AddRule("dry",40,1,"ask").Ok&&ruled.FarmRules.Count==1,"Regel angelegt");  // ↳ Hof mit einer Betriebsregel.
        foreach(var v in new[]{plain,Valley.NewFarm(263),ruled}){  // ↳ Älterer Hof, neuer Hof und Hof mit Regel.
            byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Lesen.
            var all=v.Possibilities().ToList();  // ↳ Einträge nach heutigem Stand des Hofs.
            Check(all.Single(o=>o.Key=="uebersicht") is {Go:Destination.ShowFarmOverview,Ready:true,Area:GuideArea.Betrieb,Title:"Lage des Hofs auf einen Blick",Link:"Übersicht öffnen"}&&  // ↳ Die Übersicht steht jedem Hof offen.
                all.Single(o=>o.Key=="regeln") is {Go:Destination.ShowRules,Ready:true,Area:GuideArea.Betrieb,Title:"Betrieb mit Regeln entlasten",Link:"Regeln öffnen"}&&  // ↳ Auch mit angelegter Regel.
                all.Single(o=>o.Key=="ursachen") is {Go:Destination.ShowCauses,Ready:true,Area:GuideArea.Betrieb,Title:"Gründe für Güte und Ertrag",Link:"Ursachen öffnen"},  // ↳ Auch ohne Beet, dann mit den Warum-Fragen.
                "Einträge unter Möglichkeiten am Hof");  // ↳ Nennt den Schritt.
            Check(ValleyStore.Encode(v).SequenceEqual(before),"Lesen ändert den Hof nicht");  // ↳ Die Hilfe bucht nichts.
        }  // ↳ Ende der Höfe
        Console.WriteLine($"OK HOFBUCHHILFE · Betriebsübersicht, Betriebsregeln und Ursachen mit eigenem Thema, Weg über die Übersicht und erstem Schritt auf der Seite · "+  // ↳ Nennt die geprüften Themen.
            $"neun Zeilen von der Zahlungsfähigkeit bis zum Wetterrisiko, höchstens {RuleBook.MaxRules} Regeln, Kasse und Vertrag nur mit Meldung, {Valley.FarmQuestionKeys.Length} Warum-Fragen · Suchwörter und Einträge unter Möglichkeiten auf drei Höfen · Lesen ändert den Hof nicht");  // ↳ Zahlen, Suche und Einträge.
    }  // ↳ Ende von LedgerHelp
    public static void Run(){  // ↳ Ruft alle Prüfungen der Spielhilfe auf.
        MarketPost();  // ↳ Marktmeldungen nur zu eigener Ware als neu (BP-137.01), auch in der Qualitätsprobe.
        WindowHelp();  // ↳ Hilfethemen der Fenster seit 1.6 (BP-136.01), auch in der Qualitätsprobe.
        CashHelp();  // ↳ Versicherung und Hofübergabe der Hofkasse (BP-136.01), auch in der Qualitätsprobe.
        LedgerHelp();  // ↳ Betriebsübersicht, Betriebsregeln und Ursachen im Hofbuch (BP-136.01), auch in der Qualitätsprobe.
        FarmGoal();  // ↳ Prüft die Vorhaben in der Qualitätsprobe und im vollständigen Kernlauf.
        RowHints();  // ↳ Prüft Änderungen neben einer gemerkten Reihe getrennt von der Mengenmatrix.
        SeedHints();  // ↳ Prüft die Saatempfehlungen vor der bestehenden Entdeckungsprobe.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Opportunity Get(string key)=>v.Possibilities().Single(e=>e.Key==key);  // ↳ Definiert die lokale Funktion Get
        var all=v.Possibilities().ToList();  // ↳ Initialisiert all mit eine Liste aus v.Possibilities()
        Check(all.Count==all.DistinctBy(e=>e.Key).Count()&&all.All(e=>e.Link.Length>0&&e.Reason.Length>0),"Aktionsverzeichnis");  // ↳ Prüft „Aktionsverzeichnis“
        Check(!Get("sow").Ready&&Get("sow").Go==Destination.Bed&&!Get("tractor").Ready&&Get("tractor").Planned,"Sperre/Studie");  // ↳ Prüft „Sperre/Studie“
        Check(Get("garden").Ready&&Get("cool") is {Go:Destination.Build,Plan:"shed"},"Einstieg und Ausbau");  // ↳ Prüft „Einstieg und Ausbau“
        Check(ValleyStore.Encode(v).SequenceEqual(saved)&&v.Observe()==null,"Nur schauen verändert den Hof");  // ↳ Prüft „Nur schauen verändert den Hof“
        Bed(v);  // ↳ Ruft Bed mit v auf
        Check(Get("sow").Ready&&v.Notices.Single() is {Kind:BulletinKind.Discovery,Path:"sow",Read:false},"Erstkontakt");  // ↳ Prüft „Erstkontakt“
        v=ValleyStore.Decode(ValleyStore.Encode(v));v.BeginObserving();  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Notices.Single().Site==v.F.Tiles.Single().Id,"Zielobjekt nach Neustart");  // ↳ Prüft „Zielobjekt nach Neustart“
        v.Acknowledge(v.Notices[0]);  // ↳ Ruft v.Acknowledge mit v.Notices[0] auf
        Check(v.Dismantle(v.F.Tiles.Single().Id).Ok,"Rückbau");v.Observe();  // ↳ Prüft „Rückbau“
        Check(!Get("sow").Ready&&v.S.Guide!.Learned.Contains("sow"),"Verfügbarkeit verwechselt");  // ↳ Prüft „Verfügbarkeit verwechselt“
        Bed(v);  // ↳ Ruft Bed mit v auf
        Check(v.Notices.Single().Read&&v.By(v.Notices[0].Site)==null,"Keine zweite Meldung, altes Ziel gelöscht");  // ↳ Prüft „Keine zweite Meldung, altes Ziel gelöscht“
        var c=new Cell(0,0);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
        Check(v.Order("sow",c,"radish").Ok,"Saat");Work(v);  // ↳ Prüft „Saat“
        Check(Get("water").Ready&&v.Notices[0].Kind==BulletinKind.Supply,"Bedarf nach Saat");  // ↳ Prüft „Bedarf nach Saat“
        Check(v.Irrigate(c,c,10).Ok,"Gießen");Work(v);  // ↳ Prüft „Gießen“
        Check(!Get("water").Ready,"Ausreichend Feuchte");  // ↳ Prüft „Ausreichend Feuchte“
        for(int i=0;i<2;i++){Check(v.Finish().Ok,"Tagesabschluss");v.Observe();}  // ↳ Wiederholt den Schritt, solange i<2
        Check(v.Notices.Any(x=>x.Kind==BulletinKind.Harvest)&&Get("harvest").Ready,"Erntehinweis");  // ↳ Prüft „Erntehinweis“
        Check(v.Order("harvest",c).Ok,"Ernte");Work(v);  // ↳ Prüft „Ernte“
        Check(Get("stock").Ready&&Get("sale").Ready&&v.Notices.Any(n=>n.Path=="stock"),"Lager und Absatz");  // ↳ Prüft „Lager und Absatz“
        v.SetBulletins(BulletinKind.Farm,false);v.SetChime(false);  // ↳ Ruft v.SetBulletins auf
        Check(!v.AddNotice("Hinweis",BulletinKind.Farm),"Stummschaltung");  // ↳ Prüft „Stummschaltung“
        var unchanged=ValleyStore.Encode(v);  // ↳ Initialisiert unchanged mit ValleyStore.Encode(v)
        Check(v.AddNotice("Warnung",BulletinKind.Warning)&&v.AddNotice("Andere",BulletinKind.Warning)  // ↳ Prüft „Zusammenfassung“
            &&!v.AddNotice("Warnung",BulletinKind.Warning)&&v.Notices[0].Count==2&&v.Notices[0].Warning&&v.Notices.Any(n=>!n.Warning),"Zusammenfassung");  // ↳ Ergänzt die Argumente von Check
        Check(unchanged.SequenceEqual(ValleyStore.Encode(v)),"Rückfrage veränderte den Spielstand");  // ↳ Prüft „Rückfrage veränderte den Spielstand“
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Minutes=1440});  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Learned.Add("sow"));  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Path="../code"});  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Muted.Add((BulletinKind)100));  // ↳ Ruft Invalid auf
        for(int n=0;n<200;n++)v.AddNotice("Meldung "+n,BulletinKind.Warning);  // ↳ Wiederholt den Schritt, solange n<200
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(!v.BulletinEnabled(BulletinKind.Farm)&&v.S.Guide?.Chime==false&&v.Notices.Count==80&&v.Notices[^1].Text=="Meldung 120","Einstellungen und Grenze");  // ↳ Prüft „Einstellungen und Grenze“
        var muted=Valley.Create(263);muted.SetBulletins(BulletinKind.Discovery,false);muted.BeginObserving();Bed(muted);  // ↳ Initialisiert muted mit Valley.Create(263)
        Check(muted.Notices.Count==0&&muted.S.Guide!.Learned.Contains("sow"),"Stumm lernt weiter");  // ↳ Prüft „Stumm lernt weiter“
        Console.WriteLine($"OK Möglichkeiten · {all.Count} Einträge · freies Beet, Saat, Feuchte, Reife, Lager, Verkauf, Rückbau und erneuter Aufbau");  // ↳ Gibt $"OK Möglichkeiten · {all.Count}… aus
        Console.WriteLine("OK Hofpost · 80 Einträge, Bündelung, Lesen, Stummschaltung, Neuladen und vier unzulässige Änderungen");  // ↳ Gibt "OK Hofpost · 80 Einträge,… aus
        int Match(string text,string query){  // ↳ Definiert die lokale Funktion Match
            string normalized=DiscoverySearch.Normalize(text);  // ↳ Initialisiert normalized mit DiscoverySearch.Normalize(text)
            return DiscoverySearch.Rank(normalized,normalized,DiscoverySearch.Normalize(query).Split(' '));  // ↳ Liefert DiscoverySearch.Rank(normalized,normalized…
        }  // ↳ Ende von Match
        foreach(string term in new[]{"Giessen","giesen","Gießen","gießne","giessen blumen"})  // ↳ Verarbeitet jedes term aus new[]{"Giessen","giesen","Gießen","gießne"…
            Check(Match("Blumen gießen",term)>=0,"Suche "+term);  // ↳ Prüft Match("Blumen gießen",term)>=0
        Check(Match("Gießen","gießen")<Match("Gießen","gießenx")&&Match("Gießen","Besen")<0&&Match("Handel","Hof")<0,"Suchrang");  // ↳ Prüft „Suchrang“
        Console.WriteLine("OK Suche · Umlaute, ß, Wortfolge, Buchstabendreher, Löschung und Treffergewichtung");  // ↳ Gibt "OK Suche · Umlaute, ß,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von GuideTests
