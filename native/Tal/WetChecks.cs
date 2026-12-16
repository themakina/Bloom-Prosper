using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Wirkungskette Dauerregen im Client. Vier vorgegebene Regentage führen bis „Land unter“, danach
    // trocknet der Boden ab. Geprüft werden der Umschalter im Fenster, jedes Glied, die Drainage mit
    // Prüfschritt, Regel, Hofpost, Talbote, Pflanzenverlauf, Regelseite, Hilfe, Speichern und der
    // Abschluss im Hofbuch. Die Häufigkeit im echten Wetter prüft die Mehrjahresprobe im Kern.
    IEnumerable<int> WetChecks(){
        phase="Dauerregen";
        // Ein Hof mit Ton, mittlerem Boden und Sand auf eigenem Land. Nicht jeder Startwert hat alle drei.
        uint seed=0;
        Cell[] cells=[];
        foreach(uint candidate in new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10,11,12}){
            var scout=Valley.Create(candidate);
            List<(Cell At,string Soil)> land=[];
            for(int z=-12;z<=12&&land.Count<40;z+=2)for(int x=-12;x<=12&&land.Count<40;x+=2){
                var c=new Cell(x,z);
                if(!c.Inside||!scout.Order("hoe",c).Ok)continue;
                for(int i=0;i<4000&&scout.Busy;i++)scout.Advance(.4);
                land.Add((c,scout.BedSoil(scout.F.Find(scout.At(c)!.Id)!)));
            }
            var heavy=land.Where(p=>p.Soil=="Ton").Select(p=>p.At).Take(2).ToList();
            var medium=land.Where(p=>p.Soil is "Lehm" or "Humus").Select(p=>p.At).Take(2).ToList();
            var light=land.Where(p=>p.Soil=="Sand").Select(p=>p.At).Take(1).ToList();
            if(heavy.Count<2||medium.Count<2||light.Count<1)continue;
            // Reihenfolge der Beete: Möhre auf Ton, Salat auf Lehm, Tomate auf Ton, Möhre auf Lehm, Möhre auf Sand.
            seed=candidate;cells=[heavy[0],medium[0],heavy[1],medium[1],light[0]];
            break;
        }
        Must(seed!=0,"Kein Hof mit Ton, Lehm und Sand");
        string[] crops=["carrot","lettuce","tomato","carrot","carrot"];
        LoadWorld(Valley.Create(seed));V.F.Money=400;Open("");yield return 0;
        void Do(Result r){Must(r.Ok,r.Message);Drain();}
        Tile Bed(int i)=>V.F.Find(V.At(cells[i])!.Id)!;
        int Rot(int i)=>V.History(Bed(i))?.Rot??0;
        void Night(string sky){V.F.Forecast=sky;Must(Act(V.Finish()),"Tagesabschluss");}
        string[] levels=["Aus","Leicht","Mittel","Stark"];
        var quiet=ValleyStore.Encode(V);

        // Ruhige Lage: Das Fenster öffnet mit der Trockenheit, der Umschalter zeigt die zweite Kette.
        Open("ledger");yield return 0;yield return 0;
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen"),"Umschalter im Fenster");
        Hit("Kette Dauerregen");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.ChainName=="wet"&&Ui.ChainFocus=="weather"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&
            Ui.HasAction("Kette handeln")&&!Ui.HasAction("Drainage legen")&&!Ui.HasAction("Drainage mehr")&&!Ui.HasAction("Wasser liefern")&&
            levels.All(n=>Ui.HasAction("Dauerregen "+n)&&!Ui.HasAction("Trockenperioden "+n)),"Ruhige Kette Dauerregen");
        int regions=Ui.AuditPremium();
        Must(V.WetChain().Links.All(Ui.ChainFits),"Ruhige Kette ungekürzt");
        Shot("regen-ruhig");
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="chain","Hilfe zum Fenster");
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;
        Hit("Kette Trockenheit");yield return 0;
        Must(Ui.ChainName=="drought"&&levels.All(n=>Ui.HasAction("Trockenperioden "+n)&&!Ui.HasAction("Dauerregen "+n)),"Zurück zur Trockenheit");
        Open("");yield return 0;
        Must(V.S.Wet==null&&V.S.Dry==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");

        // Fünf Beete im Freiland. Der Boden bestimmt, ab welcher Stufe sich Wasser staut.
        foreach(var c in cells)Do(V.Order("hoe",c));
        for(int i=0;i<cells.Length;i++){Do(V.Buy(crops[i]));Do(V.Order("sow",cells[i],crops[i]));Do(V.Order("water",cells[i]));}
        int[] hold=Enumerable.Range(0,5).Select(i=>V.DrainageOf(Bed(i))).ToArray();
        Must(hold.SequenceEqual(new[]{0,0,0,1,2})&&V.BedSoil(Bed(0))=="Ton"&&V.BedSoil(Bed(4))=="Sand","Verträglichkeit "+string.Join(",",hold));
        int first=Bed(0).Id,second=Bed(1).Id,tomato=Bed(2).Id;

        // Regel über das Fenster wählen. Die Kette, die zuletzt gezeigt wurde, lässt sich gezielt öffnen.
        Ui.OpenChain("","wet");yield return 0;
        Hit("Dauerregen Mittel");yield return 0;
        Must(V.WetRule==2&&V.DryRule==DryLedger.DefaultRule&&ValleyStore.Decode(ValleyStore.Encode(V)).WetRule==2&&Ui.HasAction("Drainage legen"),"Regel aus dem Fenster gespeichert");
        Open("");yield return 0;

        // Erster Regentag: Der Boden nimmt das Wasser noch auf.
        Night("rain");yield return 0;
        Must(V.F.Weather=="rain"&&V.Soak==3&&V.WetStage==0&&V.Notices.All(n=>n.Path!="chain")&&V.LeadingChain=="drought","Erster Regentag");

        // Zweiter Regentag: nasse Tage. Hofpost und Talbote melden sie, Ton staut Wasser.
        Night("rain");yield return 0;
        Must(V.Soak==6&&V.WetStage==1&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} damp&&
            damp.Text.StartsWith("Nasse Tage",StringComparison.Ordinal)&&V.LeadingChain=="wet","Nasse Tage in der Hofpost");
        Must(Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))==(hold[i]<1)),"Staunässe an nassen Tagen nur auf Ton und unter Salat");
        Open("paper");yield return 0;
        Must(V.Edition().First()==V.WetHeadline()&&V.WetHeadline().StartsWith("Nasse Tage",StringComparison.Ordinal),"Talbote nennt die nassen Tage zuerst");
        regions+=Ui.AuditPremium();
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="wet","Talbote öffnet die laufende Kette");
        Open("");yield return 0;

        // Dritter Regentag: Dauerregen. Auch Lehm staut Wasser, verderbliche Ware wird knapp.
        Night("rain");yield return 0;
        Must(V.Soak==9&&V.WetStage==2&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} rain&&
            rain.Text.StartsWith("Dauerregen",StringComparison.Ordinal),"Dauerregen in der Hofpost");
        Must(Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))==(hold[i]<2))&&Enumerable.Range(0,5).All(i=>Rot(i)==(hold[i]<1?1:0))&&
            V.RegionalShortage>0&&V.Scarcity("lettuce")>V.Scarcity("carrot"),
            $"Folgen am ersten Tag Dauerregen · Fäulnis {string.Join(",",Enumerable.Range(0,5).Select(Rot))} · Lücke {V.RegionalShortage}");
        Open("paper");yield return 0;
        var edition=V.Edition().ToList();
        Must(edition.Count<=4&&edition[0]==V.ChainHeadline()&&edition[0].StartsWith("Dauerregen",StringComparison.Ordinal)&&
            edition[^1].Contains("Morgen",StringComparison.Ordinal),"Talbote mit Schlagzeile und Wetter");
        Shot("regen-talbote");
        Hit("Wirkungskette");yield return 0;
        var chain=V.WetChain();
        int worst=chain.Links.Max(l=>l.Level);
        Must(Panel=="ledger"&&Ui.ChainName=="wet"&&chain.Stage==2&&worst>=2&&chain.Links.First(l=>l.Level==worst).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");
        regions+=Ui.AuditPremium();
        Shot("regen-kette");

        // Jedes Glied wählen. Jedes hat einen Ort zum Eingreifen.
        for(int i=0;i<12;i++){
            Hit("Glied "+(i+1));yield return 0;
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));
            regions+=Ui.AuditPremium();
        }

        // Drainage: Vorschlag, Untergrenze, Prüfschritt, Abbruch ohne Buchung.
        Hit("Glied 4");yield return 0;
        int room=V.DrainOffer(1).Room;
        Must(room==5&&Ui.ChainBeds==4,"Vorschlag: so viele Beete, wie jetzt im Wasser stehen");
        while(Ui.ChainBeds>1){Hit("Drainage weniger");yield return 0;}
        Must(!Ui.HasAction("Drainage weniger"),"Untergrenze");
        var one=V.DrainOffer(1);
        decimal money=V.F.Money;
        Must(one is {Ok:true,Cost:WetLedger.Fee}&&one.Sites.Single()==first,"Angebot beginnt beim schwersten Boden");
        Hit("Drainage legen");yield return 0;
        Must(Ui.DrainReviewing&&Ui.HasAction("Drainage bestätigen")&&Ui.HasAction("Drainage abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor der Buchung");
        regions+=Ui.AuditPremium();
        Shot("regen-pruefen");
        Hit("Drainage abbrechen");yield return 0;
        Must(!Ui.DrainReviewing&&V.F.Money==money&&V.DrainagePaid==0&&!V.Drained(first)&&Ui.HasAction("Kette handeln"),"Abbruch ohne Buchung");

        // Ein geprüftes Angebot gilt nur, solange Beete und Kasse unverändert sind.
        Hit("Drainage legen");yield return 0;
        V.F.Money-=1;yield return 0;
        Must(Ui.DrainReviewing&&!Ui.HasAction("Drainage bestätigen")&&Ui.HasAction("Drainage abbrechen"),"Veraltetes Angebot lässt sich nicht buchen");
        V.F.Money+=1;yield return 0;
        Hit("Drainage bestätigen");yield return 0;
        Must(V.F.Money==money-one.Cost&&V.F.Log.Expense["Drainage"]==one.Cost&&V.DrainagePaid==one.Cost&&V.Drained(first)&&!V.Drained(second)&&
            V.DrainageOf(Bed(0))==2&&!V.Waterlogged(Bed(0))&&!Ui.DrainReviewing&&V.DrainOffer(1).Room==room-1,"Ein Beet mit Drainage gebucht");

        // Die Auswahl zu ändern verwirft die Prüfung. Gebucht wird danach nur, was neu geprüft wurde.
        Hit("Drainage mehr");yield return 0;
        Must(Ui.ChainBeds==2,"Zwei Beete gewählt");
        Hit("Drainage legen");yield return 0;
        Must(Ui.DrainReviewing,"Zwei Beete geprüft");
        Hit("Drainage weniger");yield return 0;
        Must(!Ui.DrainReviewing&&Ui.ChainBeds==1&&V.DrainagePaid==one.Cost,"Geänderte Auswahl verwirft die Prüfung");
        Hit("Drainage legen");yield return 0;
        Hit("Drainage bestätigen");yield return 0;
        decimal paid=V.DrainagePaid;
        Must(paid==2*WetLedger.Fee&&V.F.Money==money-paid&&V.F.Log.Expense["Drainage"]==paid&&V.Drained(second)&&!V.Drained(tomato),"Zweites Beet gebucht");
        while(Ui.HasAction("Drainage mehr")){Hit("Drainage mehr");yield return 0;}
        Must(Ui.ChainBeds==room-2,"Obergrenze sind die Beete ohne Drainage");
        regions+=Ui.AuditPremium();
        int gap=V.RegionalShortage;

        // Regel: Aus nimmt alle Folgen zurück, die Wahl bleibt im Spielstand.
        Hit("Dauerregen Aus");yield return 0;
        Must(V.WetRule==0&&V.RegionalShortage==0&&V.WetChain() is {Stage:0} off&&off.Links.All(l=>l.Level==0||l.Key is "weather" or "profit")&&
            !Ui.HasAction("Drainage legen")&&Enumerable.Range(0,5).All(i=>!V.Waterlogged(Bed(i))),"Regel Aus ohne Folgen");
        Hit("Dauerregen Mittel");yield return 0;
        Must(V.WetRule==2&&V.RegionalShortage==gap&&V.DrainagePaid==paid&&V.Waterlogged(Bed(2)),"Regel zurück auf Mittel");

        // Orte zum Eingreifen: Talbote, Ernte, Haushalte, Handel, Zeitvergleich und Pflanzenverlauf.
        Ui.OpenChain("weather","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="paper","Talbote aus der Kette");
        Ui.OpenChain("rot","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Tool=="harvest","Ernten aus der Kette");
        Ui.OpenChain("supply","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="freight","Haushalte aus der Kette");
        Ui.OpenChain("price","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="shop","Handel aus der Kette");
        Ui.OpenChain("profit","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Zeitraum 7"),"Zeitvergleich aus der Kette");
        Ui.OpenChain("roots");yield return 0;
        Must(Ui.ChainName=="wet"&&Ui.ChainFocus=="roots","Glied gezielt öffnen");
        Hit("Kette handeln");yield return 0;
        // Das Beet ohne Drainage auf dem schwersten Boden steht vorn.
        Must(Panel=="nature"&&Ui.MeasuredSite==tomato,"Pflanzenverlauf des Beets in Staunässe");
        regions+=Ui.AuditPremium();
        Shot("regen-verlauf");

        // Regelseite: neunte Zeile, jede Vorgabe stellt beide Wetterketten.
        Hit("Natur Spielregeln");yield return 0;
        regions+=Ui.AuditPremium();
        Shot("regen-regeln");
        Must(levels.All(n=>Ui.HasAction("Dauerregen "+n)&&Ui.HasAction("Trockenperioden "+n)),"Neun Regelzeilen");
        Hit("Dauerregen Stark");yield return 0;
        Must(V.WetRule==3&&V.DryRule==DryLedger.DefaultRule,"Regelseite stellt Dauerregen");
        Hit("Entspannt   ·   alles aus");yield return 0;
        Must(V.WetRule==0&&V.DryRule==0&&V.Nature==HabitatSettings.Relaxed,"Entspannt schaltet beide Ketten aus");
        Hit("Mit Folgen   ·   alles mittel");yield return 0;
        Must(V.WetRule==2&&V.DryRule==2&&V.Nature==HabitatSettings.Active,"Mit Folgen stellt beide auf Mittel");
        Hit("Standard   ·   sichtbar");yield return 0;
        Must(V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule&&V.Nature==HabitatSettings.Natural,"Standard");
        Hit("Dauerregen Mittel");yield return 0;
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&V.WetRule==2&&V.DryRule==DryLedger.DefaultRule&&Ui.ChainName=="wet"&&Ui.HasAction("Glied 12"),"Von der Regelseite zur laufenden Kette");

        // Hilfe und Möglichkeiten führen ins selbe Fenster.
        Open("");yield return 0;
        Ui.Explain("chain");yield return 0;Ui.AuditSheet();
        Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();
        Hit("Entscheidung öffnen");yield return 0;
        Must(!Ui.Explaining&&Panel=="ledger"&&Ui.ChainName=="wet"&&Ui.HasAction("Glied 1"),"Hilfeziel Wirkungskette");
        Open("");yield return 0;

        // Speichern und Laden mitten im Dauerregen.
        var saved=ValleyStore.Encode(V);
        var copy=ValleyStore.Decode(saved);
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.Soak==V.Soak&&copy.WetDays==V.WetDays&&copy.WetRule==2&&copy.DrainagePaid==paid&&
            copy.Drained(first)&&copy.Drained(second)&&!copy.Drained(tomato)&&
            copy.WetChain().Links.Select(l=>l.Value).SequenceEqual(V.WetChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");

        // Vierter Regentag: Land unter. Auch Sand und Beete mit Drainage stauen jetzt Wasser.
        Night("rain");yield return 0;
        Must(V.Soak==WetLedger.Top&&V.WetStage==3&&V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Supply} flood&&
            flood.Text.StartsWith("Land unter",StringComparison.Ordinal)&&Enumerable.Range(0,5).All(i=>V.Waterlogged(Bed(i))),"Land unter in der Hofpost");
        Must(Rot(0)==1&&Rot(1)==1&&Rot(2)==2&&Rot(3)==1&&Rot(4)==0,$"Fäulnisnächte nach dem Dauerregen · {string.Join(",",Enumerable.Range(0,5).Select(Rot))}");
        Ui.OpenChain();yield return 0;
        Must(Ui.ChainName=="wet"&&V.WetChain() is {Stage:3} high&&high.Links.All(Ui.ChainFits),"Kette bei Land unter");
        regions+=Ui.AuditPremium();
        Shot("regen-landunter");
        Open("");yield return 0;

        // Vier Tage ohne Regen. Der Boden trocknet ab, die nasse Phase steht danach im Hofbuch.
        for(int day=1;day<=4;day++){
            Must(V.WetHistory.Count==0,"Nasse Phase endet zu früh");
            Night("sun");yield return 0;
        }
        Must(V.WetStage==0&&V.Soak==3&&V.WetHistory.Count==1&&V.WetHistory[0] is {Peak:3,Days:6} past&&past.Start+past.Days==V.F.Day&&
            past.Rot==Enumerable.Range(0,5).Sum(Rot)&&past.Shortage>=gap,"Abgeschlossener Dauerregen im Hofbuch");
        // Ohne Drainage auf Ton: drei Nächte im Wasser kosten die Tomate bei Mittel eine Güteklasse und ein Stück.
        Must(Rot(0)==2&&Rot(1)==2&&Rot(2)==3&&Rot(3)==2&&Rot(4)==1&&V.WetToll(Bed(2))==(1,-1)&&V.WetToll(Bed(0))==(0,-1)&&V.WetToll(Bed(4))==(0,0),
            $"Fäulnisnächte am Ende · {string.Join(",",Enumerable.Range(0,5).Select(Rot))}");
        Ui.OpenChain("","wet");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="wet"&&V.WetChain().Links.All(Ui.ChainFits),"Kette nach dem Abtrocknen");
        regions+=Ui.AuditPremium();
        Shot("regen-danach");
        Ui.OpenChain("grade","wet");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==tomato,"Pflanzenverlauf der Tomate mit Fäulnisnächten");
        regions+=Ui.AuditPremium();
        Shot("regen-faeulnis");
        Open("");yield return 0;
        var record=V.WetHistory[0];
        GD.Print($"OK DAUERREGEN 3D · vorgegebene Regenfolge ab Tag 2 · 4 Regentage, {Valley.WetStageName(record.Peak)}, {record.Days} nasse Tage · ",
            $"Hofbuch mit Umschalter, Talbote, Hofpost, Hilfe, Pflanzenverlauf und Regelseite · 12 Glieder gewählt · ",
            $"Drainage in 2 Beeten für {Euro.Show(paid)} mit Prüfschritt, Abbruch und veraltetem Angebot · Fäulnisnächte Tomate auf Ton {Rot(2)}, mit Drainage {Rot(0)}, Sand {Rot(4)} · ",
            $"Regel Aus, Mittel, Stark und drei Vorgaben für beide Ketten · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");
    }
}
