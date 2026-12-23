using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Wirkungskette Dauerregen im Client. Vier vorgegebene Regentage führen bis „Land unter“, danach
    // trocknet der Boden ab. Geprüft werden der Umschalter im Fenster, jedes Glied, die Drainage mit
    // Prüfschritt, Regel, Hofpost, Talbote, Pflanzenverlauf, Regelseite, Hilfe, Speichern und der
    // Abschluss im Hofbuch. Die Häufigkeit im echten Wetter prüft die Mehrjahresprobe im Kern.
    IEnumerable<int> WetChecks(){  // ↳ Definiert WetChecks mit Rückgabetyp IEnumerable<int>
        phase="Dauerregen";  // ↳ Setzt phase auf "Dauerregen"
        // Ein Hof mit Ton, mittlerem Boden und Sand auf eigenem Land. Nicht jeder Startwert hat alle drei.
        uint seed=0;  // ↳ Initialisiert seed mit 0
        Cell[] cells=[];  // ↳ Initialisiert cells mit []
        foreach(uint candidate in new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10,11,12}){  // ↳ Verarbeitet jedes candidate aus new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10…
            var scout=Valley.Create(candidate);  // ↳ Initialisiert scout mit Valley.Create(candidate)
            List<(Cell At,string Soil)> land=[];  // ↳ Initialisiert land mit []
            for(int z=-12;z<=12&&land.Count<40;z+=2)for(int x=-12;x<=12&&land.Count<40;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&land.Count<40
                var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(!c.Inside||!scout.Order("hoe",c).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !c.Inside||!scout.Order("hoe",c).Ok
                for(int i=0;i<4000&&scout.Busy;i++)scout.Advance(.4);  // ↳ Wiederholt den Schritt, solange i<4000&&scout.Busy
                land.Add((c,scout.BedSoil(scout.F.Find(scout.At(c)!.Id)!)));  // ↳ Ergänzt (c,scout.BedSoil(scout.F.Find… in land
            }  // ↳ Ende von Zählschleife
            var heavy=land.Where(p=>p.Soil=="Ton").Select(p=>p.At).Take(2).ToList();  // ↳ Initialisiert heavy mit eine Liste aus land.Where(p=>p.Soil=="Ton").Select(p=>p…
            var medium=land.Where(p=>p.Soil is "Lehm" or "Humus").Select(p=>p.At).Take(2).ToList();  // ↳ Initialisiert medium mit eine Liste aus land.Where(p=>p.Soil is "Lehm" or "Humus")…
            var light=land.Where(p=>p.Soil=="Sand").Select(p=>p.At).Take(1).ToList();  // ↳ Initialisiert light mit eine Liste aus land.Where(p=>p.Soil=="Sand").Select(p=>p…
            if(heavy.Count<2||medium.Count<2||light.Count<1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls heavy.Count<2||medium.Count<2||light…
            // Reihenfolge der Beete: Möhre auf Ton, Salat auf Lehm, Tomate auf Ton, Möhre auf Lehm, Möhre auf Sand.
            seed=candidate;cells=[heavy[0],medium[0],heavy[1],medium[1],light[0]];  // ↳ Setzt seed auf candidate
            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Schleife über new uint[]{263,9331,1,2,3,4…
        Must(seed!=0,"Kein Hof mit Ton, Lehm und Sand");  // ↳ Prüft „Kein Hof mit Ton, Lehm und Sand“
        string[] crops=["carrot","lettuce","tomato","carrot","carrot"];  // ↳ Initialisiert crops mit ["carrot","lettuce","tomato","carrot"…
        LoadWorld(Valley.Create(seed));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(seed) auf
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Do
        Tile Bed(int i)=>V.F.Find(V.At(cells[i])!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        int Rot(int i)=>V.History(Bed(i))?.Rot??0;  // ↳ Definiert die lokale Funktion Rot
        void Night(string sky){V.F.Forecast=sky;Must(Act(V.Finish()),"Tagesabschluss");}  // ↳ Definiert die lokale Funktion Night
        string[] levels=["Aus","Leicht","Mittel","Stark"];  // ↳ Initialisiert levels mit ["Aus","Leicht","Mittel","Stark"]
        var quiet=ValleyStore.Encode(V);  // ↳ Initialisiert quiet mit ValleyStore.Encode(V)

        // Ruhige Lage: Das Fenster öffnet mit der Trockenheit, der Umschalter zeigt die zweite Kette.
        Open("ledger");yield return 0;yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen"),"Umschalter im Fenster");  // ↳ Prüft „Umschalter im Fenster“
        Hit("Kette Dauerregen");yield return 0;  // ↳ Löst „Kette Dauerregen“ im Test aus
        Must(Panel=="ledger"&&Frozen&&Ui.ChainName=="wet"&&Ui.ChainFocus=="weather"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&  // ↳ Prüft „Ruhige Kette Dauerregen“
            Ui.HasAction("Kette handeln")&&!Ui.HasAction("Drainage legen")&&!Ui.HasAction("Drainage mehr")&&!Ui.HasAction("Wasser liefern")&&  // ↳ Ruft Ui.HasAction mit "Kette handeln" auf
            levels.All(n=>Ui.HasAction("Dauerregen "+n)&&!Ui.HasAction("Trockenperioden "+n)),"Ruhige Kette Dauerregen");  // ↳ Ruft levels.All auf
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Must(V.WetChain().Links.All(Ui.ChainFits),"Ruhige Kette ungekürzt");  // ↳ Prüft „Ruhige Kette ungekürzt“
        Shot("regen-ruhig");  // ↳ Ruft Shot mit "regen-ruhig" auf
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="chain","Hilfe zum Fenster");  // ↳ Prüft „Hilfe zum Fenster“
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Ruft Ui.AuditSheet auf
        Hit("Kette Trockenheit");yield return 0;  // ↳ Löst „Kette Trockenheit“ im Test aus
        Must(Ui.ChainName=="drought"&&levels.All(n=>Ui.HasAction("Trockenperioden "+n)&&!Ui.HasAction("Dauerregen "+n)),"Zurück zur Trockenheit");  // ↳ Prüft „Zurück zur Trockenheit“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.S.Wet==null&&V.S.Dry==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“

        // Fünf Beete im Freiland. Der Boden bestimmt, ab welcher Stufe sich Wasser staut.
        foreach(var c in cells)Do(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells
        for(int i=0;i<cells.Length;i++){Do(V.Buy(crops[i]));Do(V.Order("sow",cells[i],crops[i]));Do(V.Order("water",cells[i]));}  // ↳ Wiederholt den Schritt, solange i<cells.Length
        int[] hold=Enumerable.Range(0,5).Select(i=>V.DrainageOf(Bed(i))).ToArray();  // ↳ Initialisiert hold mit ein Array aus Enumerable.Range(0,5).Select(i=>V…
        Must(hold.SequenceEqual(new[]{0,0,0,1,2})&&V.BedSoil(Bed(0))=="Ton"&&V.BedSoil(Bed(4))=="Sand","Verträglichkeit "+string.Join(",",hold));  // ↳ Prüft hold.SequenceEqual(new[]{0,0,0,1…
        int first=Bed(0).Id,second=Bed(1).Id,tomato=Bed(2).Id;  // ↳ Legt first, second, tomato vom Typ int an

        // Regel über das Fenster wählen. Die Kette, die zuletzt gezeigt wurde, lässt sich gezielt öffnen.
        Ui.OpenChain("","wet");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Hit("Dauerregen Mittel");yield return 0;  // ↳ Löst „Dauerregen Mittel“ im Test aus
        Must(V.WetRule==2&&V.DryRule==DryLedger.DefaultRule&&ValleyStore.Decode(ValleyStore.Encode(V)).WetRule==2&&Ui.HasAction("Drainage legen"),"Regel aus dem Fenster gespeichert");  // ↳ Prüft „Regel aus dem Fenster gespeichert“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Erster Regentag: Der Boden nimmt das Wasser noch auf.
        Night("rain");yield return 0;  // ↳ Ruft Night mit "rain" auf
        Must(V.F.Weather=="rain"&&V.Soak==3&&V.WetStage==0&&V.Notices.All(n=>n.Path!="chain")&&V.LeadingChain=="drought","Erster Regentag");  // ↳ Prüft „Erster Regentag“

        // Zweiter Regentag: nasse Tage. Hofpost und Talbote melden sie, Ton staut Wasser.
        Night("rain");yield return 0;  // ↳ Ruft Night mit "rain" auf
        Must(V.Soak==6&&V.WetStage==1&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} damp&&  // ↳ Prüft „Nasse Tage in der Hofpost“
            damp.Text.StartsWith("Nasse Tage",StringComparison.Ordinal)&&V.LeadingChain=="wet","Nasse Tage in der Hofpost");  // ↳ Ruft damp.Text.StartsWith auf
        Must(Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))==(hold[i]<1)),"Staunässe an nassen Tagen nur auf Ton und unter Salat");  // ↳ Prüft „Staunässe an nassen Tagen nur auf Ton und unter Salat“
        Open("paper");yield return 0;  // ↳ Ruft Open mit "paper" auf
        Must(V.Edition().First()==V.WetHeadline()&&V.WetHeadline().StartsWith("Nasse Tage",StringComparison.Ordinal),"Talbote nennt die nassen Tage zuerst");  // ↳ Prüft „Talbote nennt die nassen Tage zuerst“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="wet","Talbote öffnet die laufende Kette");  // ↳ Prüft „Talbote öffnet die laufende Kette“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Dritter Regentag: Dauerregen. Auch Lehm staut Wasser, verderbliche Ware wird knapp.
        Night("rain");yield return 0;  // ↳ Ruft Night mit "rain" auf
        Must(V.Soak==9&&V.WetStage==2&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} rain&&  // ↳ Prüft „Dauerregen in der Hofpost“
            rain.Text.StartsWith("Dauerregen",StringComparison.Ordinal),"Dauerregen in der Hofpost");  // ↳ Ruft rain.Text.StartsWith auf
        Must(Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))==(hold[i]<2))&&Enumerable.Range(0,5).All(i=>Rot(i)==(hold[i]<1?1:0))&&  // ↳ Prüft Enumerable.Range(0,5).All(i=>V…
            V.RegionalShortage>0&&V.Scarcity("lettuce")>V.Scarcity("carrot"),  // ↳ Verknüpft die Teilausdrücke mit >
            $"Folgen am ersten Tag Dauerregen · Fäulnis {string.Join(",",Enumerable.Range(0,5).Select(Rot))} · Lücke {V.RegionalShortage}");  // ↳ Übergibt $"Folgen am ersten Tag Dauerregen ·…
        Open("paper");yield return 0;  // ↳ Ruft Open mit "paper" auf
        var edition=V.Edition().ToList();  // ↳ Initialisiert edition mit eine Liste aus V.Edition()
        Must(edition.Count<=4&&edition[0]==V.ChainHeadline()&&edition[0].StartsWith("Dauerregen",StringComparison.Ordinal)&&  // ↳ Prüft „Talbote mit Schlagzeile und Wetter“
            edition[^1].Contains("Morgen",StringComparison.Ordinal),"Talbote mit Schlagzeile und Wetter");  // ↳ Sucht "Morgen" in edition[^1]
        Shot("regen-talbote");  // ↳ Ruft Shot mit "regen-talbote" auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        var chain=V.WetChain();  // ↳ Initialisiert chain mit V.WetChain()
        int worst=chain.Links.Max(l=>l.Level);  // ↳ Initialisiert worst mit chain.Links.Max(l=>l.Level)
        Must(Panel=="ledger"&&Ui.ChainName=="wet"&&chain.Stage==2&&worst>=2&&chain.Links.First(l=>l.Level==worst).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");  // ↳ Prüft „Auffälligstes Glied zuerst“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-kette");  // ↳ Ruft Shot mit "regen-kette" auf

        // Jedes Glied wählen. Jedes hat einen Ort zum Eingreifen.
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            Hit("Glied "+(i+1));yield return 0;  // ↳ Ruft Hit mit "Glied "+(i+1) auf
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));  // ↳ Prüft Ui.ChainFocus==chain.Links[i]…
            regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        }  // ↳ Ende von Zählschleife

        // Drainage: Vorschlag, Untergrenze, Prüfschritt, Abbruch ohne Buchung.
        Hit("Glied 4");yield return 0;  // ↳ Löst „Glied 4“ im Test aus
        int room=V.DrainOffer(1).Room;  // ↳ Initialisiert room mit V.DrainOffer(1).Room
        Must(room==5&&Ui.ChainBeds==4,"Vorschlag: so viele Beete, wie jetzt im Wasser stehen");  // ↳ Prüft „Vorschlag: so viele Beete, wie jetzt im Wasser stehen“
        while(Ui.ChainBeds>1){Hit("Drainage weniger");yield return 0;}  // ↳ Wiederholt den Block, solange Ui.ChainBeds>1
        Must(!Ui.HasAction("Drainage weniger"),"Untergrenze");  // ↳ Prüft „Untergrenze“
        var one=V.DrainOffer(1);  // ↳ Initialisiert one mit V.DrainOffer(1)
        decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        Must(one is {Ok:true,Cost:WetLedger.Fee}&&one.Sites.Single()==first,"Angebot beginnt beim schwersten Boden");  // ↳ Prüft „Angebot beginnt beim schwersten Boden“
        Hit("Drainage legen");yield return 0;  // ↳ Löst „Drainage legen“ im Test aus
        Must(Ui.DrainReviewing&&Ui.HasAction("Drainage bestätigen")&&Ui.HasAction("Drainage abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor der Buchung");  // ↳ Prüft „Prüfschritt vor der Buchung“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-pruefen");  // ↳ Ruft Shot mit "regen-pruefen" auf
        Hit("Drainage abbrechen");yield return 0;  // ↳ Löst „Drainage abbrechen“ im Test aus
        Must(!Ui.DrainReviewing&&V.F.Money==money&&V.DrainagePaid==0&&!V.Drained(first)&&Ui.HasAction("Kette handeln"),"Abbruch ohne Buchung");  // ↳ Prüft „Abbruch ohne Buchung“

        // Ein geprüftes Angebot gilt nur, solange Beete und Kasse unverändert sind.
        Hit("Drainage legen");yield return 0;  // ↳ Löst „Drainage legen“ im Test aus
        V.F.Money-=1;yield return 0;  // ↳ Zieht 1 von V.F.Money ab
        Must(Ui.DrainReviewing&&!Ui.HasAction("Drainage bestätigen")&&Ui.HasAction("Drainage abbrechen")&&Ui.BlockReason("Drainage bestätigen")==Hud.StaleOffer,  // ↳ Gesperrt und mit demselben Grund wie die Zeile darüber (BP-136.01).
            "Veraltetes Angebot lässt sich nicht buchen · "+Ui.BlockReason("Drainage bestätigen"));  // ↳ Nennt bei Abweichung den tatsächlichen Sperrgrund.
        V.F.Money+=1;yield return 0;  // ↳ Ergänzt V.F.Money um 1
        Hit("Drainage bestätigen");yield return 0;  // ↳ Löst „Drainage bestätigen“ im Test aus
        Must(V.F.Money==money-one.Cost&&V.F.Log.Expense["Drainage"]==one.Cost&&V.DrainagePaid==one.Cost&&V.Drained(first)&&!V.Drained(second)&&  // ↳ Prüft „Ein Beet mit Drainage gebucht“
            V.DrainageOf(Bed(0))==2&&!V.Waterlogged(Bed(0))&&!Ui.DrainReviewing&&V.DrainOffer(1).Room==room-1,"Ein Beet mit Drainage gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Die Auswahl zu ändern verwirft die Prüfung. Gebucht wird danach nur, was neu geprüft wurde.
        Hit("Drainage mehr");yield return 0;  // ↳ Löst „Drainage mehr“ im Test aus
        Must(Ui.ChainBeds==2,"Zwei Beete gewählt");  // ↳ Prüft „Zwei Beete gewählt“
        Hit("Drainage legen");yield return 0;  // ↳ Löst „Drainage legen“ im Test aus
        Must(Ui.DrainReviewing,"Zwei Beete geprüft");  // ↳ Prüft „Zwei Beete geprüft“
        Hit("Drainage weniger");yield return 0;  // ↳ Löst „Drainage weniger“ im Test aus
        Must(!Ui.DrainReviewing&&Ui.ChainBeds==1&&V.DrainagePaid==one.Cost,"Geänderte Auswahl verwirft die Prüfung");  // ↳ Prüft „Geänderte Auswahl verwirft die Prüfung“
        Hit("Drainage legen");yield return 0;  // ↳ Löst „Drainage legen“ im Test aus
        Hit("Drainage bestätigen");yield return 0;  // ↳ Löst „Drainage bestätigen“ im Test aus
        decimal paid=V.DrainagePaid;  // ↳ Initialisiert paid mit V.DrainagePaid
        Must(paid==2*WetLedger.Fee&&V.F.Money==money-paid&&V.F.Log.Expense["Drainage"]==paid&&V.Drained(second)&&!V.Drained(tomato),"Zweites Beet gebucht");  // ↳ Prüft „Zweites Beet gebucht“
        while(Ui.HasAction("Drainage mehr")){Hit("Drainage mehr");yield return 0;}  // ↳ Wiederholt den Block, solange Ui.HasAction("Drainage mehr")
        Must(Ui.ChainBeds==room-2,"Obergrenze sind die Beete ohne Drainage");  // ↳ Prüft „Obergrenze sind die Beete ohne Drainage“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        int gap=V.RegionalShortage;  // ↳ Initialisiert gap mit V.RegionalShortage

        // Regel: Aus nimmt alle Folgen zurück, die Wahl bleibt im Spielstand.
        Hit("Dauerregen Aus");yield return 0;  // ↳ Löst „Dauerregen Aus“ im Test aus
        Must(V.WetRule==0&&V.RegionalShortage==0&&V.WetChain() is {Stage:0} off&&off.Links.All(l=>l.Level==0||l.Key is "weather" or "profit")&&  // ↳ Prüft „Regel Aus ohne Folgen“
            !Ui.HasAction("Drainage legen")&&Enumerable.Range(0,5).All(i=>!V.Waterlogged(Bed(i))),"Regel Aus ohne Folgen");  // ↳ Ergänzt die Argumente von Must
        Hit("Dauerregen Mittel");yield return 0;  // ↳ Löst „Dauerregen Mittel“ im Test aus
        Must(V.WetRule==2&&V.RegionalShortage==gap&&V.DrainagePaid==paid&&V.Waterlogged(Bed(2)),"Regel zurück auf Mittel");  // ↳ Prüft „Regel zurück auf Mittel“

        // Orte zum Eingreifen: Talbote, Ernte, Haushalte, Handel, Zeitvergleich und Pflanzenverlauf.
        Ui.OpenChain("weather","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="paper","Talbote aus der Kette");  // ↳ Prüft „Talbote aus der Kette“
        Ui.OpenChain("rot","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Tool=="harvest","Ernten aus der Kette");  // ↳ Prüft „Ernten aus der Kette“
        Ui.OpenChain("supply","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="freight","Haushalte aus der Kette");  // ↳ Prüft „Haushalte aus der Kette“
        Ui.OpenChain("price","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="shop","Handel aus der Kette");  // ↳ Prüft „Handel aus der Kette“
        Ui.OpenChain("profit","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="ledger"&&Ui.HasAction("Zeitraum 7"),"Zeitvergleich aus der Kette");  // ↳ Prüft „Zeitvergleich aus der Kette“
        Ui.OpenChain("roots");yield return 0;  // ↳ Ruft Ui.OpenChain mit "roots" auf
        Must(Ui.ChainName=="wet"&&Ui.ChainFocus=="roots","Glied gezielt öffnen");  // ↳ Prüft „Glied gezielt öffnen“
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        // Das Beet ohne Drainage auf dem schwersten Boden steht vorn.
        Must(Panel=="nature"&&Ui.MeasuredSite==tomato,"Pflanzenverlauf des Beets in Staunässe");  // ↳ Prüft „Pflanzenverlauf des Beets in Staunässe“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-verlauf");  // ↳ Ruft Shot mit "regen-verlauf" auf

        // Regelseite: neunte Zeile, jede Vorgabe stellt beide Wetterketten.
        Hit("Natur Spielregeln");yield return 0;  // ↳ Löst „Natur Spielregeln“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-regeln");  // ↳ Ruft Shot mit "regen-regeln" auf
        Must(levels.All(n=>Ui.HasAction("Dauerregen "+n)&&Ui.HasAction("Trockenperioden "+n)),"Neun Regelzeilen");  // ↳ Prüft „Neun Regelzeilen“
        Hit("Dauerregen Stark");yield return 0;  // ↳ Löst „Dauerregen Stark“ im Test aus
        Must(V.WetRule==3&&V.DryRule==DryLedger.DefaultRule,"Regelseite stellt Dauerregen");  // ↳ Prüft „Regelseite stellt Dauerregen“
        Hit("Entspannt   ·   alles aus");yield return 0;  // ↳ Löst „Entspannt  ·  alles aus“ im Test aus
        Must(V.WetRule==0&&V.DryRule==0&&V.Nature==HabitatSettings.Relaxed,"Entspannt schaltet beide Ketten aus");  // ↳ Prüft „Entspannt schaltet beide Ketten aus“
        Hit("Mit Folgen   ·   alles mittel");yield return 0;  // ↳ Löst „Mit Folgen  ·  alles mittel“ im Test aus
        Must(V.WetRule==2&&V.DryRule==2&&V.Nature==HabitatSettings.Active,"Mit Folgen stellt beide auf Mittel");  // ↳ Prüft „Mit Folgen stellt beide auf Mittel“
        Hit("Standard   ·   sichtbar");yield return 0;  // ↳ Löst „Standard  ·  sichtbar“ im Test aus
        Must(V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule&&V.Nature==HabitatSettings.Natural,"Standard");  // ↳ Prüft „Standard“
        Hit("Dauerregen Mittel");yield return 0;  // ↳ Löst „Dauerregen Mittel“ im Test aus
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&V.WetRule==2&&V.DryRule==DryLedger.DefaultRule&&Ui.ChainName=="wet"&&Ui.HasAction("Glied 12"),"Von der Regelseite zur laufenden Kette");  // ↳ Prüft „Von der Regelseite zur laufenden Kette“

        // Hilfe und Möglichkeiten führen ins selbe Fenster.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.Explain("chain");yield return 0;Ui.AuditSheet();  // ↳ Ruft Ui.Explain mit "chain" auf
        Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Folgen prüfen“ im Test aus
        Hit("Entscheidung öffnen");yield return 0;  // ↳ Löst „Entscheidung öffnen“ im Test aus
        Must(!Ui.Explaining&&Panel=="ledger"&&Ui.ChainName=="wet"&&Ui.HasAction("Glied 1"),"Hilfeziel Wirkungskette");  // ↳ Prüft „Hilfeziel Wirkungskette“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Speichern und Laden mitten im Dauerregen.
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        var copy=ValleyStore.Decode(saved);  // ↳ Initialisiert copy mit ValleyStore.Decode(saved)
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.Soak==V.Soak&&copy.WetDays==V.WetDays&&copy.WetRule==2&&copy.DrainagePaid==paid&&  // ↳ Prüft „Kette nach dem Laden gleich“
            copy.Drained(first)&&copy.Drained(second)&&!copy.Drained(tomato)&&  // ↳ Ruft copy.Drained mit first auf
            copy.WetChain().Links.Select(l=>l.Value).SequenceEqual(V.WetChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");  // ↳ Ruft SequenceEqual auf

        // Vierter Regentag: Land unter. Auch Sand und Beete mit Drainage stauen jetzt Wasser.
        Night("rain");yield return 0;  // ↳ Ruft Night mit "rain" auf
        Must(V.Soak==WetLedger.Top&&V.WetStage==3&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} flood&&  // ↳ Prüft „Land unter in der Hofpost“
            flood.Text.StartsWith("Land unter",StringComparison.Ordinal)&&Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))),"Land unter in der Hofpost");  // ↳ Ruft flood.Text.StartsWith auf
        Must(Rot(0)==1&&Rot(1)==1&&Rot(2)==2&&Rot(3)==1&&Rot(4)==0,$"Fäulnisnächte nach dem Dauerregen · {string.Join(",",Enumerable.Range(0,5).Select(Rot))}");  // ↳ Prüft Rot(0)==1&&Rot(1)==1&&Rot(2)=…
        Ui.OpenChain();yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Ui.ChainName=="wet"&&V.WetChain() is {Stage:3} high&&high.Links.All(Ui.ChainFits),"Kette bei Land unter");  // ↳ Prüft „Kette bei Land unter“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-landunter");  // ↳ Ruft Shot mit "regen-landunter" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Vier Tage ohne Regen. Der Boden trocknet ab, die nasse Phase steht danach im Hofbuch.
        for(int day=1;day<=4;day++){  // ↳ Wiederholt den Schritt, solange day<=4
            Must(V.WetHistory.Count==0,"Nasse Phase endet zu früh");  // ↳ Prüft „Nasse Phase endet zu früh“
            Night("sun");yield return 0;  // ↳ Ruft Night mit "sun" auf
        }  // ↳ Ende von Zählschleife
        Must(V.WetStage==0&&V.Soak==3&&V.WetHistory.Count==1&&V.WetHistory[0] is {Peak:3,Days:6} past&&past.Start+past.Days==V.F.Day&&  // ↳ Prüft „Abgeschlossener Dauerregen im Hofbuch“
            past.Rot==Enumerable.Range(0,5).Sum(Rot)&&past.Shortage>=gap,"Abgeschlossener Dauerregen im Hofbuch");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Ohne Drainage auf Ton: drei Nächte im Wasser kosten die Tomate bei Mittel eine Güteklasse und ein Stück.
        Must(Rot(0)==2&&Rot(1)==2&&Rot(2)==3&&Rot(3)==2&&Rot(4)==1&&V.WetToll(Bed(2))==(1,-1)&&V.WetToll(Bed(0))==(0,-1)&&V.WetToll(Bed(4))==(0,0),  // ↳ Prüft Rot(0)==2&&Rot(1)==2&&Rot(2)=…
            $"Fäulnisnächte am Ende · {string.Join(",",Enumerable.Range(0,5).Select(Rot))}");  // ↳ Übergibt $"Fäulnisnächte am Ende · {string.Join(","…
        Ui.OpenChain("","wet");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="ledger"&&Ui.ChainName=="wet"&&V.WetChain().Links.All(Ui.ChainFits),"Kette nach dem Abtrocknen");  // ↳ Prüft „Kette nach dem Abtrocknen“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-danach");  // ↳ Ruft Shot mit "regen-danach" auf
        Ui.OpenChain("grade","wet");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="nature"&&Ui.MeasuredSite==tomato,"Pflanzenverlauf der Tomate mit Fäulnisnächten");  // ↳ Prüft „Pflanzenverlauf der Tomate mit Fäulnisnächten“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("regen-faeulnis");  // ↳ Ruft Shot mit "regen-faeulnis" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var record=V.WetHistory[0];  // ↳ Initialisiert record mit V.WetHistory[0]
        GD.Print($"OK DAUERREGEN 3D · vorgegebene Regenfolge ab Tag 2 · 4 Regentage, {Valley.WetStageName(record.Peak)}, {record.Days} nasse Tage · ",  // ↳ Gibt $"OK DAUERREGEN 3D · vorgegebene… aus
            $"Hofbuch mit Umschalter, Talbote, Hofpost, Hilfe, Pflanzenverlauf und Regelseite · 12 Glieder gewählt · ",  // ↳ Übergibt $"Hofbuch mit Umschalter, Talbote, Hofpost…
            $"Drainage in 2 Beeten für {Euro.Show(paid)} mit Prüfschritt, Abbruch und veraltetem Angebot · Fäulnisnächte Tomate auf Ton {Rot(2)}, mit Drainage {Rot(0)}, Sand {Rot(4)} · ",  // ↳ Übergibt $"Drainage in 2 Beeten für {Euro.Show(paid…
            $"Regel Aus, Mittel, Stark und drei Vorgaben für beide Ketten · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");  // ↳ Übergibt $"Regel Aus, Mittel, Stark und drei…
    }  // ↳ Ende von WetChecks
}  // ↳ Ende von Main
