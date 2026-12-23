using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Wirkungskette im Client. Der Hof läuft mit dem echten Wetter des Startwerts, bis eine
    // Trockenperiode beginnt. Geprüft werden die Wege ins Fenster, jedes Glied, Lieferung und Regel
    // über die Schaltflächen, Hilfe, Hofpost, Talbote, Regelseite und der Abschluss nach dem Regen.
    IEnumerable<int> ChainChecks(){  // ↳ Definiert ChainChecks mit Rückgabetyp IEnumerable<int>
        phase="Wirkungskette";  // ↳ Setzt phase auf "Wirkungskette"
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Do
        int Level(string key)=>V.DroughtChain().Links.Single(l=>l.Key==key).Level;  // ↳ Definiert die lokale Funktion Level
        var quiet=ValleyStore.Encode(V);  // ↳ Initialisiert quiet mit ValleyStore.Encode(V)

        // Ruhige Lage: Hofbuch, zwölf Glieder, Hilfe. Lesen legt kein Hauptbuch an.
        Open("ledger");yield return 0;yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(new[]{"Zeitvergleich","Heute Nacht","Hofkasse","Beetvergleich","Dorfhandel","Der Talbote","Hofchronik","Wirkungskette"}.All(Ui.HasAction),"Hofbuch mit Wirkungskette");  // ↳ Prüft „Hofbuch mit Wirkungskette“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&Frozen&&Ui.ChainName=="drought"&&Ui.ChainFocus=="weather"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&  // ↳ Prüft „Ruhige Kette im Hofbuch“
            Ui.HasAction("Kette handeln")&&!Ui.HasAction("Wasser liefern")&&!Ui.HasAction("Lieferung mehr")&&  // ↳ Ruft Ui.HasAction mit "Kette handeln" auf
            Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen")&&!Ui.HasAction("Drainage legen"),"Ruhige Kette im Hofbuch");  // ↳ Ruft Ui.HasAction mit "Kette Trockenheit" auf
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        // Kein Abschnitt wird gekürzt, auch nicht mit vier eng verbundenen treuen Stammkunden.
        var widest=V.DroughtChain().Links[^1] with{Value=string.Join(" · ",V.Buyers.Select(a=>$"{a.Name} {Valley.TrustName(DryLedger.TrustLimit)} +{DryLedger.TrustLimit} %, {Patron.Names[^1]} +{Patron.Step*Patron.Steps.Length} %"))};  // ↳ Initialisiert widest mit eine Kopie von V.DroughtChain().Links[^1] mit angepassten Werten
        Must(V.DroughtChain().Links.All(Ui.ChainFits)&&Ui.ChainFits(widest),"Ruhige Kette ungekürzt");  // ↳ Prüft „Ruhige Kette ungekürzt“
        Shot("kette-ruhig");  // ↳ Ruft Shot mit "kette-ruhig" auf
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="chain","Hilfe zum Fenster");  // ↳ Prüft „Hilfe zum Fenster“
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Ruft Ui.AuditSheet auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.S.Dry==null&&V.S.Wet==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“

        // Regel über das Fenster wählen. Mittel zeigt alle Folgen, auch den Vertrauensverlust.
        Ui.OpenChain();yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Hit("Trockenperioden Mittel");yield return 0;  // ↳ Löst „Trockenperioden Mittel“ im Test aus
        Must(V.DryRule==2&&ValleyStore.Decode(ValleyStore.Encode(V)).DryRule==2,"Regel aus dem Fenster gespeichert");  // ↳ Prüft „Regel aus dem Fenster gespeichert“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Hofalltag mit echtem Wetter: Ein Beet wird nur bei der Aussaat gegossen, in trockenen Phasen gar nicht.
        Do(V.Area("hoe",new(-8,0),new(2,0)));  // ↳ Ruft Do auf
        int thirsty=V.F.Tiles[0].Id,notices=0,spell=0;  // ↳ Legt thirsty, notices, spell vom Typ int an
        for(int day=1;day<=112&&V.DryStage<2;day++){  // ↳ Wiederholt den Schritt, solange day<=112&&V.DryStage<2
            foreach(var b in V.F.Tiles.Where(b=>b.Ready).ToList())Do(V.Order("harvest",V.By(b.Id)!.At));  // ↳ Verarbeitet jedes b aus V.F.Tiles.Where(b=>b.Ready).ToList()
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){  // ↳ Verarbeitet jedes group aus V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);  // ↳ Initialisiert offer mit V.Offer(V.Market.Id,group.Key.K,group.Key…
                if(offer!=null)Do(V.Ship(offer));  // ↳ Ruft Do mit V.Ship(offer) auf, falls offer!=null
            }  // ↳ Ende von Schleife über V.S.Lots.GroupBy(l=>(l.K,l.Q…
            foreach(var b in V.F.Tiles){  // ↳ Verarbeitet jedes b aus V.F.Tiles
                Cell at=V.By(b.Id)!.At;  // ↳ Initialisiert at mit V.By(b.Id)!.At
                bool sown=b.Crop=="";  // ↳ Initialisiert sown mit b.Crop==""
                if(b.Weed)Do(V.Order("weed",at));  // ↳ Ruft Do mit V.Order("weed",at) auf, falls b.Weed
                if(sown){  // ↳ Führt den Zweig aus, wenn sown
                    if(V.F.Seeds["radish"]==0)Do(V.Buy("radish"));  // ↳ Ruft Do mit V.Buy("radish") auf, falls V.F.Seeds["radish"]==0
                    Do(V.Order("sow",at,"radish"));  // ↳ Ruft Do auf
                }  // ↳ Ende von Bedingung sown
                if(!V.Game.Wet(b)&&(b.Id!=thirsty||sown&&V.DryDays==0))Do(V.Order("water",at));  // ↳ Ruft Do mit V.Order("water",at) auf, falls !V.Game.Wet(b)&&(b.Id!=thirsty||sown&&V…
            }  // ↳ Ende von Schleife über V.F.Tiles
            Must(Act(V.Finish()),"Tagesabschluss");yield return 0;  // ↳ Prüft „Tagesabschluss“
            // Hofpost meldet den Beginn jeder Stufe am selben Morgen, auch wenn Regen eine frühere Phase beendet hat.
            if(V.DryDays is DryLedger.Spell or DryLedger.Drought){  // ↳ Führt den Zweig aus, wenn V.DryDays is DryLedger.Spell or…
                var note=V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day);  // ↳ Initialisiert note mit den ersten Treffer oder den Standardwert aus V.Notices
                Must(note is {Kind:BulletinKind.Supply}&&note.Text.StartsWith(V.DryDays==DryLedger.Spell?"Trockene Tage":"Trockenperiode",StringComparison.Ordinal),  // ↳ Prüft note is {Kind:BulletinKind…
                    $"Hofpost an Tag {V.F.Day} mit {V.DryDays} trockenen Tagen");  // ↳ Übergibt $"Hofpost an Tag {V.F.Day} mit {V.DryDays}…
                notices++;  // ↳ Erhöht notices um eins
                if(V.DryDays==DryLedger.Spell)spell++;  // ↳ Erhöht spell um eins, falls V.DryDays==DryLedger.Spell
            }  // ↳ Ende von Bedingung V.DryDays is DryLedger.Spell or…
        }  // ↳ Ende von Zählschleife
        Must(V.DryStage==2&&V.DryDays==DryLedger.Drought&&spell>0&&notices>spell&&V.WellYield<100&&V.RegionalShortage>0,  // ↳ Prüft V.DryStage==2&&V.DryDays=…
            $"Trockenperiode aus dem echten Wetter · Tag {V.F.Day} · {V.DryDays} Tage · {notices} Meldungen · Brunnen {V.WellYield} % · Lücke {V.RegionalShortage}");  // ↳ Übergibt $"Trockenperiode aus dem echten Wetter ·…
        int began=V.F.Day,stress=V.History(V.F.Find(thirsty)!)?.Thirst??0;  // ↳ Legt began, stress vom Typ int an
        Must(stress>0&&Level("stress")>0&&Level("store")>0&&Level("supply")>0&&Level("price")>0,  // ↳ Prüft stress>0&&Level("stress"…
            $"Folgen in der Kette · {stress} Stresstage · Stufen {string.Join(",",V.DroughtChain().Links.Select(l=>l.Level))}");  // ↳ Übergibt $"Folgen in der Kette · {stress}…

        // Talbote: Schlagzeile zuerst, höchstens vier Zeilen, Schaltfläche führt zum auffälligsten Glied.
        Open("paper");yield return 0;  // ↳ Ruft Open mit "paper" auf
        var edition=V.Edition().ToList();  // ↳ Initialisiert edition mit eine Liste aus V.Edition()
        Must(edition.Count<=4&&edition[0]==V.DryHeadline()&&edition[0].StartsWith("Trockenperiode",StringComparison.Ordinal)&&  // ↳ Prüft „Talbote mit Schlagzeile und Wetter“
            edition[^1].Contains("Morgen",StringComparison.Ordinal)&&V.LeadingChain=="drought","Talbote mit Schlagzeile und Wetter");  // ↳ Sucht "Morgen" in edition[^1]
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("kette-talbote");  // ↳ Ruft Shot mit "kette-talbote" auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        var chain=V.DroughtChain();  // ↳ Initialisiert chain mit V.DroughtChain()
        int worst=chain.Links.Max(l=>l.Level);  // ↳ Initialisiert worst mit chain.Links.Max(l=>l.Level)
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&chain.Stage==2&&chain.Links.First(l=>l.Level==worst).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");  // ↳ Prüft „Auffälligstes Glied zuerst“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("kette-trocken");  // ↳ Ruft Shot mit "kette-trocken" auf

        // Jedes Glied wählen. Jedes hat einen Ort zum Eingreifen.
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            Hit("Glied "+(i+1));yield return 0;  // ↳ Ruft Hit mit "Glied "+(i+1) auf
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));  // ↳ Prüft Ui.ChainFocus==chain.Links[i]…
            regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        }  // ↳ Ende von Zählschleife

        // Lieferung: Vorschau gleich Buchung, Teilmenge, Rest, Tagesgrenze.
        Hit("Glied 4");yield return 0;  // ↳ Löst „Glied 4“ im Test aus
        int room=V.WaterOffer(1).Room;  // ↳ Initialisiert room mit V.WaterOffer(1).Room
        Must(room>=2&&Ui.ChainLitres>=1&&Ui.ChainLitres<=room,"Lieferangebot im Fenster");  // ↳ Prüft „Lieferangebot im Fenster“
        while(Ui.ChainLitres>1){Hit("Lieferung weniger");yield return 0;}  // ↳ Wiederholt den Block, solange Ui.ChainLitres>1
        Must(!Ui.HasAction("Lieferung weniger"),"Untergrenze");  // ↳ Prüft „Untergrenze“
        var one=V.WaterOffer(1);  // ↳ Initialisiert one mit V.WaterOffer(1)
        decimal money=V.F.Money,well=V.S.Water.Well;  // ↳ Legt money, well vom Typ decimal an
        Hit("Wasser liefern");yield return 0;  // ↳ Löst „Wasser liefern“ im Test aus
        Hit("Lieferung abbrechen");yield return 0;  // ↳ Löst „Lieferung abbrechen“ im Test aus
        Must(V.F.Money==money&&V.S.Water.Well==well&&Ui.ChainLitres==1&&Ui.ChainName=="drought","Abbruch führt ohne Buchung zur Kette zurück");  // ↳ Prüft „Abbruch führt ohne Buchung zur Kette zurück“
        Hit("Wasser liefern");yield return 0;  // ↳ Löst „Wasser liefern“ im Test aus
        // Ändert sich die Kasse während der Prüfung, ist das Angebot veraltet. Die Bestätigung bleibt gesperrt und nennt den Grund (BP-042.04).
        V.F.Money-=1;yield return 0;  // ↳ Verändert nur die Kasse um einen Euro, Brunnen und Preis bleiben gleich.
        Must(!Ui.HasAction("Lieferung bestätigen")&&Ui.BlockReason("Lieferung bestätigen")==Hud.StaleDelivery&&V.S.Water.Well==well,  // ↳ Keine Buchung auf ein veraltetes Angebot.
            "Veraltete Lieferung nennt ihren Grund · "+Ui.BlockReason("Lieferung bestätigen"));  // ↳ Nennt bei Abweichung den tatsächlich gezeigten Grund.
        V.F.Money+=1;yield return 0;  // ↳ Mit der ursprünglichen Kasse gilt das Angebot wieder.
        Hit("Lieferung bestätigen");yield return 0;  // ↳ Löst „Lieferung bestätigen“ im Test aus
        Must(V.F.Money==money-one.Cost&&V.S.Water.Well==well+1&&V.F.Log.Expense["Wasserlieferung"]==one.Cost&&V.WaterPaid==one.Cost&&  // ↳ Prüft „Ein Liter geliefert und gebucht“
            V.WaterOffer(1).Room==room-1,"Ein Liter geliefert und gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        while(Ui.HasAction("Lieferung mehr")){Hit("Lieferung mehr");yield return 0;}  // ↳ Wiederholt den Block, solange Ui.HasAction("Lieferung mehr")
        Must(Ui.ChainLitres==room-1,"Obergrenze ist die heutige Fehlmenge");  // ↳ Prüft „Obergrenze ist die heutige Fehlmenge“
        var rest=V.WaterOffer(room-1);  // ↳ Initialisiert rest mit V.WaterOffer(room-1)
        Hit("Wasser liefern");yield return 0;  // ↳ Löst „Wasser liefern“ im Test aus
        Hit("Lieferung bestätigen");yield return 0;  // ↳ Löst „Lieferung bestätigen“ im Test aus
        Must(V.F.Money==money-one.Cost-rest.Cost&&V.S.Water.Well==well+room&&V.WaterOffer(1).Room==0&&  // ↳ Prüft „Restmenge und Tagesgrenze“
            !Ui.HasAction("Wasser liefern")&&!Ui.HasAction("Lieferung mehr"),"Restmenge und Tagesgrenze");  // ↳ Ergänzt die Argumente von Must
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        decimal paid=V.WaterPaid;  // ↳ Initialisiert paid mit V.WaterPaid
        int gap=V.RegionalShortage,yield=V.WellYield;  // ↳ Legt gap, yield vom Typ int an

        // Regel: Aus nimmt alle Folgen zurück, die Wahl bleibt im Spielstand.
        Hit("Trockenperioden Aus");yield return 0;  // ↳ Löst „Trockenperioden Aus“ im Test aus
        // Das Wetter und der Vergleich der Tagesergebnisse bleiben Tatsachen, alle Folgen ruhen. Im Tal bleibt
        // höchstens die Lücke, die ein früherer Dauerregen hinterlassen hat.
        Must(V.DryRule==0&&V.RegionalShortage==(V.S.Wet?.Gap??0)&&V.WellYield==100&&V.DroughtChain() is {Stage:0} off&&  // ↳ Prüft „Regel Aus ohne Folgen“
            off.Links.All(l=>l.Level==0||l.Key is "weather" or "profit")&&!Ui.HasAction("Wasser liefern"),"Regel Aus ohne Folgen");  // ↳ Ruft off.Links.All auf
        Hit("Trockenperioden Mittel");yield return 0;  // ↳ Löst „Trockenperioden Mittel“ im Test aus
        Must(V.DryRule==2&&V.RegionalShortage==gap&&V.WellYield==yield&&V.WaterPaid==paid,"Regel zurück auf Mittel");  // ↳ Prüft „Regel zurück auf Mittel“

        // Orte zum Eingreifen: Zeitvergleich, Haushalte, Pflanzenverlauf.
        Hit("Glied 11");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Löst „Glied 11“ im Test aus
        Must(Panel=="ledger"&&Ui.HasAction("Zeitraum 7"),"Zeitvergleich aus der Kette");  // ↳ Prüft „Zeitvergleich aus der Kette“
        Ui.OpenChain("relations");yield return 0;  // ↳ Ruft Ui.OpenChain mit "relations" auf
        Must(Ui.ChainFocus=="relations","Glied gezielt öffnen");  // ↳ Prüft „Glied gezielt öffnen“
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        Must(Panel=="freight","Haushalte aus der Kette");  // ↳ Prüft „Haushalte aus der Kette“
        Ui.OpenChain("grade");yield return 0;  // ↳ Ruft Ui.OpenChain mit "grade" auf
        Shot("kette-guete");  // ↳ Ruft Shot mit "kette-guete" auf
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        Must(Panel=="nature"&&Ui.MeasuredSite==thirsty,"Pflanzenverlauf des belasteten Beets");  // ↳ Prüft „Pflanzenverlauf des belasteten Beets“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("kette-verlauf");  // ↳ Ruft Shot mit "kette-verlauf" auf

        // Regelseite: Zeilen für beide Wetterketten, jede Vorgabe stellt beide Regeln.
        Hit("Natur Spielregeln");yield return 0;  // ↳ Löst „Natur Spielregeln“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("kette-regeln");  // ↳ Ruft Shot mit "kette-regeln" auf
        Hit("Trockenperioden Stark");yield return 0;  // ↳ Löst „Trockenperioden Stark“ im Test aus
        Must(V.DryRule==3&&V.WetRule==WetLedger.DefaultRule,"Regelseite stellt Trockenperioden");  // ↳ Prüft „Regelseite stellt Trockenperioden“
        Hit("Entspannt   ·   alles aus");yield return 0;  // ↳ Löst „Entspannt  ·  alles aus“ im Test aus
        Must(V.DryRule==0&&V.WetRule==0&&V.Nature==HabitatSettings.Relaxed,"Entspannt schaltet beide Ketten aus");  // ↳ Prüft „Entspannt schaltet beide Ketten aus“
        Hit("Mit Folgen   ·   alles mittel");yield return 0;  // ↳ Löst „Mit Folgen  ·  alles mittel“ im Test aus
        Must(V.DryRule==2&&V.WetRule==2&&V.Nature==HabitatSettings.Active,"Mit Folgen stellt Mittel");  // ↳ Prüft „Mit Folgen stellt Mittel“
        Hit("Standard   ·   sichtbar");yield return 0;  // ↳ Löst „Standard  ·  sichtbar“ im Test aus
        Must(V.DryRule==DryLedger.DefaultRule&&V.WetRule==WetLedger.DefaultRule&&V.Nature==HabitatSettings.Natural,"Standard");  // ↳ Prüft „Standard“
        Hit("Trockenperioden Mittel");yield return 0;  // ↳ Löst „Trockenperioden Mittel“ im Test aus
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&V.DryRule==2&&Ui.HasAction("Glied 12"),"Von der Regelseite zur Kette");  // ↳ Prüft „Von der Regelseite zur Kette“

        // Hilfe und Möglichkeiten führen ins selbe Fenster.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.Explain("chain");yield return 0;Ui.AuditSheet();  // ↳ Ruft Ui.Explain mit "chain" auf
        Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Folgen prüfen“ im Test aus
        Hit("Entscheidung öffnen");yield return 0;  // ↳ Löst „Entscheidung öffnen“ im Test aus
        Must(!Ui.Explaining&&Panel=="ledger"&&Ui.HasAction("Glied 1"),"Hilfeziel Wirkungskette");  // ↳ Prüft „Hilfeziel Wirkungskette“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Speichern und Laden mitten in der Trockenperiode.
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        var copy=ValleyStore.Decode(saved);  // ↳ Initialisiert copy mit ValleyStore.Decode(saved)
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.DryDays==V.DryDays&&copy.WaterPaid==paid&&copy.DryRule==2&&  // ↳ Prüft „Kette nach dem Laden gleich“
            copy.DroughtChain().Links.Select(l=>l.Value).SequenceEqual(V.DroughtChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");  // ↳ Ruft SequenceEqual auf

        // Weiter mit echtem Wetter bis zum Regen. Die Trockenperiode steht danach im Hofbuch.
        int longest=V.DryDays;  // ↳ Initialisiert longest mit V.DryDays
        for(int day=1;day<=60&&V.DryHistory.Count==0;day++){  // ↳ Wiederholt den Schritt, solange day<=60&&V.DryHistory.Count==0
            foreach(var b in V.F.Tiles.Where(b=>b.Ready).ToList())Do(V.Order("harvest",V.By(b.Id)!.At));  // ↳ Verarbeitet jedes b aus V.F.Tiles.Where(b=>b.Ready).ToList()
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){  // ↳ Verarbeitet jedes group aus V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);  // ↳ Initialisiert offer mit V.Offer(V.Market.Id,group.Key.K,group.Key…
                if(offer!=null)Do(V.Ship(offer));  // ↳ Ruft Do mit V.Ship(offer) auf, falls offer!=null
            }  // ↳ Ende von Schleife über V.S.Lots.GroupBy(l=>(l.K,l.Q…
            foreach(var b in V.F.Tiles){  // ↳ Verarbeitet jedes b aus V.F.Tiles
                Cell at=V.By(b.Id)!.At;  // ↳ Initialisiert at mit V.By(b.Id)!.At
                if(b.Crop==""&&V.F.Seeds["radish"]==0&&V.F.Money>=V.Game.PurchasePrice("radish",1))Do(V.Buy("radish"));  // ↳ Ruft Do mit V.Buy("radish") auf, falls b.Crop==""&&V.F.Seeds["radish"]==0&&V.F…
                if(b.Crop==""&&V.F.Seeds["radish"]>0)Do(V.Order("sow",at,"radish"));  // ↳ Ruft Do auf, falls b.Crop==""&&V.F.Seeds["radish"]>0
                if(b.Crop!=""&&!V.Game.Wet(b)&&b.Id!=thirsty&&V.S.Water.Can+V.S.Water.Well>=V.S.Water.Need(b))Do(V.Order("water",at));  // ↳ Ruft Do mit V.Order("water",at) auf, falls b.Crop!=""&&!V.Game.Wet(b)&&b.Id!…
            }  // ↳ Ende von Schleife über V.F.Tiles
            longest=Math.Max(longest,V.DryDays);  // ↳ Setzt longest auf den größeren Wert aus (longest,V.DryDays)
            Must(Act(V.Finish()),"Tagesabschluss");yield return 0;  // ↳ Prüft „Tagesabschluss“
        }  // ↳ Ende von Zählschleife
        Must(V.DryHistory.Count==1&&V.DryDays==0&&V.DryHistory[0] is {} past&&past.Start+past.Days==V.F.Day&&past.Days==longest&&  // ↳ Prüft „Abgeschlossene Trockenperiode im Hofbuch“
            past.Water==paid&&past.Peak>=2&&past.Thirst>=stress,"Abgeschlossene Trockenperiode im Hofbuch");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ui.OpenChain("","drought");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&V.DroughtChain().State!=""&&V.DroughtChain().Links.All(Ui.ChainFits),$"Kette nach dem Regen");  // ↳ Prüft Panel=="ledger"&&Ui.ChainName=…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("kette-danach");  // ↳ Ruft Shot mit "kette-danach" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var record=V.DryHistory[0];  // ↳ Initialisiert record mit V.DryHistory[0]
        GD.Print($"OK WIRKUNGSKETTE 3D · echtes Wetter ab Tag {began-DryLedger.Drought+1} · {record.Days} trockene Tage, {Valley.DryStageName(record.Peak)} · ",  // ↳ Gibt $"OK WIRKUNGSKETTE 3D · echtes… aus
            $"Hofbuch, Talbote, Hofpost, Hilfe und Regelseite · 12 Glieder gewählt · {room} l Lieferung für {Euro.Show(paid)} über die Schaltfläche · ",  // ↳ Übergibt $"Hofbuch, Talbote, Hofpost, Hilfe und…
            $"Regel Aus, Mittel, Stark und drei Vorgaben · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");  // ↳ Übergibt $"Regel Aus, Mittel, Stark und drei…
    }  // ↳ Ende von ChainChecks
}  // ↳ Ende von Main
