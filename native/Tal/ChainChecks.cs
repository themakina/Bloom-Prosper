using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Wirkungskette im Client. Der Hof läuft mit dem echten Wetter des Startwerts, bis eine
    // Trockenperiode beginnt. Geprüft werden die Wege ins Fenster, jedes Glied, Lieferung und Regel
    // über die Schaltflächen, Hilfe, Hofpost, Talbote, Regelseite und der Abschluss nach dem Regen.
    IEnumerable<int> ChainChecks(){
        phase="Wirkungskette";
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        void Do(Result r){Must(r.Ok,r.Message);Drain();}
        int Level(string key)=>V.DroughtChain().Links.Single(l=>l.Key==key).Level;
        var quiet=ValleyStore.Encode(V);

        // Ruhige Lage: Hofbuch, zwölf Glieder, Hilfe. Lesen legt kein Hauptbuch an.
        Open("ledger");yield return 0;yield return 0;
        Must(new[]{"Zeitvergleich","Heute Nacht","Hofkasse","Beetvergleich","Dorfhandel","Der Talbote","Hofchronik","Wirkungskette"}.All(Ui.HasAction),"Hofbuch mit Wirkungskette");
        Ui.AuditPremium();
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.ChainName=="drought"&&Ui.ChainFocus=="weather"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&
            Ui.HasAction("Kette handeln")&&!Ui.HasAction("Wasser liefern")&&!Ui.HasAction("Lieferung mehr")&&
            Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen")&&!Ui.HasAction("Drainage legen"),"Ruhige Kette im Hofbuch");
        int regions=Ui.AuditPremium();
        // Kein Abschnitt wird gekürzt, auch nicht mit vier eng verbundenen treuen Stammkunden.
        var widest=V.DroughtChain().Links[^1] with{Value=string.Join(" · ",V.Buyers.Select(a=>$"{a.Name} {Valley.TrustName(DryLedger.TrustLimit)} +{DryLedger.TrustLimit} %, {Patron.Names[^1]} +{Patron.Step*Patron.Steps.Length} %"))};
        Must(V.DroughtChain().Links.All(Ui.ChainFits)&&Ui.ChainFits(widest),"Ruhige Kette ungekürzt");
        Shot("kette-ruhig");
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="chain","Hilfe zum Fenster");
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;
        Open("");yield return 0;
        Must(V.S.Dry==null&&V.S.Wet==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");

        // Regel über das Fenster wählen. Mittel zeigt alle Folgen, auch den Vertrauensverlust.
        Ui.OpenChain();yield return 0;
        Hit("Trockenperioden Mittel");yield return 0;
        Must(V.DryRule==2&&ValleyStore.Decode(ValleyStore.Encode(V)).DryRule==2,"Regel aus dem Fenster gespeichert");
        Open("");yield return 0;

        // Hofalltag mit echtem Wetter: Ein Beet wird nur bei der Aussaat gegossen, in trockenen Phasen gar nicht.
        Do(V.Area("hoe",new(-8,0),new(2,0)));
        int thirsty=V.F.Tiles[0].Id,notices=0,spell=0;
        for(int day=1;day<=112&&V.DryStage<2;day++){
            foreach(var b in V.F.Tiles.Where(b=>b.Ready).ToList())Do(V.Order("harvest",V.By(b.Id)!.At));
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);
                if(offer!=null)Do(V.Ship(offer));
            }
            foreach(var b in V.F.Tiles){
                Cell at=V.By(b.Id)!.At;
                bool sown=b.Crop=="";
                if(b.Weed)Do(V.Order("weed",at));
                if(sown){
                    if(V.F.Seeds["radish"]==0)Do(V.Buy("radish"));
                    Do(V.Order("sow",at,"radish"));
                }
                if(!V.Game.Wet(b)&&(b.Id!=thirsty||sown&&V.DryDays==0))Do(V.Order("water",at));
            }
            Must(Act(V.Finish()),"Tagesabschluss");yield return 0;
            // Hofpost meldet den Beginn jeder Stufe am selben Morgen, auch wenn Regen eine frühere Phase beendet hat.
            if(V.DryDays is DryLedger.Spell or DryLedger.Drought){
                var note=V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day);
                Must(note is {Kind:BulletinKind.Supply}&&note.Text.StartsWith(V.DryDays==DryLedger.Spell?"Trockene Tage":"Trockenperiode",StringComparison.Ordinal),
                    $"Hofpost an Tag {V.F.Day} mit {V.DryDays} trockenen Tagen");
                notices++;
                if(V.DryDays==DryLedger.Spell)spell++;
            }
        }
        Must(V.DryStage==2&&V.DryDays==DryLedger.Drought&&spell>0&&notices>spell&&V.WellYield<100&&V.RegionalShortage>0,
            $"Trockenperiode aus dem echten Wetter · Tag {V.F.Day} · {V.DryDays} Tage · {notices} Meldungen · Brunnen {V.WellYield} % · Lücke {V.RegionalShortage}");
        int began=V.F.Day,stress=V.History(V.F.Find(thirsty)!)?.Thirst??0;
        Must(stress>0&&Level("stress")>0&&Level("store")>0&&Level("supply")>0&&Level("price")>0,
            $"Folgen in der Kette · {stress} Stresstage · Stufen {string.Join(",",V.DroughtChain().Links.Select(l=>l.Level))}");

        // Talbote: Schlagzeile zuerst, höchstens vier Zeilen, Schaltfläche führt zum auffälligsten Glied.
        Open("paper");yield return 0;
        var edition=V.Edition().ToList();
        Must(edition.Count<=4&&edition[0]==V.DryHeadline()&&edition[0].StartsWith("Trockenperiode",StringComparison.Ordinal)&&
            edition[^1].Contains("Morgen",StringComparison.Ordinal)&&V.LeadingChain=="drought","Talbote mit Schlagzeile und Wetter");
        regions+=Ui.AuditPremium();
        Shot("kette-talbote");
        Hit("Wirkungskette");yield return 0;
        var chain=V.DroughtChain();
        int worst=chain.Links.Max(l=>l.Level);
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&chain.Stage==2&&chain.Links.First(l=>l.Level==worst).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");
        regions+=Ui.AuditPremium();
        Shot("kette-trocken");

        // Jedes Glied wählen. Jedes hat einen Ort zum Eingreifen.
        for(int i=0;i<12;i++){
            Hit("Glied "+(i+1));yield return 0;
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));
            regions+=Ui.AuditPremium();
        }

        // Lieferung: Vorschau gleich Buchung, Teilmenge, Rest, Tagesgrenze.
        Hit("Glied 4");yield return 0;
        int room=V.WaterOffer(1).Room;
        Must(room>=2&&Ui.ChainLitres>=1&&Ui.ChainLitres<=room,"Lieferangebot im Fenster");
        while(Ui.ChainLitres>1){Hit("Lieferung weniger");yield return 0;}
        Must(!Ui.HasAction("Lieferung weniger"),"Untergrenze");
        var one=V.WaterOffer(1);
        decimal money=V.F.Money,well=V.S.Water.Well;
        Hit("Wasser liefern");yield return 0;
        Hit("Lieferung abbrechen");yield return 0;
        Must(V.F.Money==money&&V.S.Water.Well==well&&Ui.ChainLitres==1&&Ui.ChainName=="drought","Abbruch führt ohne Buchung zur Kette zurück");
        Hit("Wasser liefern");yield return 0;
        Hit("Lieferung bestätigen");yield return 0;
        Must(V.F.Money==money-one.Cost&&V.S.Water.Well==well+1&&V.F.Log.Expense["Wasserlieferung"]==one.Cost&&V.WaterPaid==one.Cost&&
            V.WaterOffer(1).Room==room-1,"Ein Liter geliefert und gebucht");
        while(Ui.HasAction("Lieferung mehr")){Hit("Lieferung mehr");yield return 0;}
        Must(Ui.ChainLitres==room-1,"Obergrenze ist die heutige Fehlmenge");
        var rest=V.WaterOffer(room-1);
        Hit("Wasser liefern");yield return 0;
        Hit("Lieferung bestätigen");yield return 0;
        Must(V.F.Money==money-one.Cost-rest.Cost&&V.S.Water.Well==well+room&&V.WaterOffer(1).Room==0&&
            !Ui.HasAction("Wasser liefern")&&!Ui.HasAction("Lieferung mehr"),"Restmenge und Tagesgrenze");
        regions+=Ui.AuditPremium();
        decimal paid=V.WaterPaid;
        int gap=V.RegionalShortage,yield=V.WellYield;

        // Regel: Aus nimmt alle Folgen zurück, die Wahl bleibt im Spielstand.
        Hit("Trockenperioden Aus");yield return 0;
        // Das Wetter und der Vergleich der Tagesergebnisse bleiben Tatsachen, alle Folgen ruhen. Im Tal bleibt
        // höchstens die Lücke, die ein früherer Dauerregen hinterlassen hat.
        Must(V.DryRule==0&&V.RegionalShortage==(V.S.Wet?.Gap??0)&&V.WellYield==100&&V.DroughtChain() is {Stage:0} off&&
            off.Links.All(l=>l.Level==0||l.Key is "weather" or "profit")&&!Ui.HasAction("Wasser liefern"),"Regel Aus ohne Folgen");
        Hit("Trockenperioden Mittel");yield return 0;
        Must(V.DryRule==2&&V.RegionalShortage==gap&&V.WellYield==yield&&V.WaterPaid==paid,"Regel zurück auf Mittel");

        // Orte zum Eingreifen: Zeitvergleich, Haushalte, Pflanzenverlauf.
        Hit("Glied 11");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="ledger"&&Ui.HasAction("Zeitraum 7"),"Zeitvergleich aus der Kette");
        Ui.OpenChain("relations");yield return 0;
        Must(Ui.ChainFocus=="relations","Glied gezielt öffnen");
        Hit("Kette handeln");yield return 0;
        Must(Panel=="freight","Haushalte aus der Kette");
        Ui.OpenChain("grade");yield return 0;
        Shot("kette-guete");
        Hit("Kette handeln");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==thirsty,"Pflanzenverlauf des belasteten Beets");
        regions+=Ui.AuditPremium();
        Shot("kette-verlauf");

        // Regelseite: Zeilen für beide Wetterketten, jede Vorgabe stellt beide Regeln.
        Hit("Natur Spielregeln");yield return 0;
        regions+=Ui.AuditPremium();
        Shot("kette-regeln");
        Hit("Trockenperioden Stark");yield return 0;
        Must(V.DryRule==3&&V.WetRule==WetLedger.DefaultRule,"Regelseite stellt Trockenperioden");
        Hit("Entspannt   ·   alles aus");yield return 0;
        Must(V.DryRule==0&&V.WetRule==0&&V.Nature==HabitatSettings.Relaxed,"Entspannt schaltet beide Ketten aus");
        Hit("Mit Folgen   ·   alles mittel");yield return 0;
        Must(V.DryRule==2&&V.WetRule==2&&V.Nature==HabitatSettings.Active,"Mit Folgen stellt Mittel");
        Hit("Standard   ·   sichtbar");yield return 0;
        Must(V.DryRule==DryLedger.DefaultRule&&V.WetRule==WetLedger.DefaultRule&&V.Nature==HabitatSettings.Natural,"Standard");
        Hit("Trockenperioden Mittel");yield return 0;
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&V.DryRule==2&&Ui.HasAction("Glied 12"),"Von der Regelseite zur Kette");

        // Hilfe und Möglichkeiten führen ins selbe Fenster.
        Open("");yield return 0;
        Ui.Explain("chain");yield return 0;Ui.AuditSheet();
        Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();
        Hit("Entscheidung öffnen");yield return 0;
        Must(!Ui.Explaining&&Panel=="ledger"&&Ui.HasAction("Glied 1"),"Hilfeziel Wirkungskette");
        Open("");yield return 0;

        // Speichern und Laden mitten in der Trockenperiode.
        var saved=ValleyStore.Encode(V);
        var copy=ValleyStore.Decode(saved);
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.DryDays==V.DryDays&&copy.WaterPaid==paid&&copy.DryRule==2&&
            copy.DroughtChain().Links.Select(l=>l.Value).SequenceEqual(V.DroughtChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");

        // Weiter mit echtem Wetter bis zum Regen. Die Trockenperiode steht danach im Hofbuch.
        int longest=V.DryDays;
        for(int day=1;day<=60&&V.DryHistory.Count==0;day++){
            foreach(var b in V.F.Tiles.Where(b=>b.Ready).ToList())Do(V.Order("harvest",V.By(b.Id)!.At));
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);
                if(offer!=null)Do(V.Ship(offer));
            }
            foreach(var b in V.F.Tiles){
                Cell at=V.By(b.Id)!.At;
                if(b.Crop==""&&V.F.Seeds["radish"]==0&&V.F.Money>=V.Game.PurchasePrice("radish",1))Do(V.Buy("radish"));
                if(b.Crop==""&&V.F.Seeds["radish"]>0)Do(V.Order("sow",at,"radish"));
                if(b.Crop!=""&&!V.Game.Wet(b)&&b.Id!=thirsty&&V.S.Water.Can+V.S.Water.Well>=V.S.Water.Need(b))Do(V.Order("water",at));
            }
            longest=Math.Max(longest,V.DryDays);
            Must(Act(V.Finish()),"Tagesabschluss");yield return 0;
        }
        Must(V.DryHistory.Count==1&&V.DryDays==0&&V.DryHistory[0] is {} past&&past.Start+past.Days==V.F.Day&&past.Days==longest&&
            past.Water==paid&&past.Peak>=2&&past.Thirst>=stress,"Abgeschlossene Trockenperiode im Hofbuch");
        Ui.OpenChain("","drought");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="drought"&&V.DroughtChain().State!=""&&V.DroughtChain().Links.All(Ui.ChainFits),$"Kette nach dem Regen");
        regions+=Ui.AuditPremium();
        Shot("kette-danach");
        Open("");yield return 0;
        var record=V.DryHistory[0];
        GD.Print($"OK WIRKUNGSKETTE 3D · echtes Wetter ab Tag {began-DryLedger.Drought+1} · {record.Days} trockene Tage, {Valley.DryStageName(record.Peak)} · ",
            $"Hofbuch, Talbote, Hofpost, Hilfe und Regelseite · 12 Glieder gewählt · {room} l Lieferung für {Euro.Show(paid)} über die Schaltfläche · ",
            $"Regel Aus, Mittel, Stark und drei Vorgaben · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");
    }
}
