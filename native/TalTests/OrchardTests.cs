using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

internal static class OrchardTests  // ↳ Definiert die Klasse OrchardTests
{  // ↳ Beginn von OrchardTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Streuobst · "+detail);}  // ↳ Definiert die Aktion Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void Work(Valley v){  // ↳ Definiert die Aktion Work
        v.Advance(100);Check(!v.Busy,"Aufträge blockiert");  // ↳ Rückt die Simulation um 100 vor
    }  // ↳ Ende von Work
    static void RootWater(Valley orchard){  // ↳ Prüft die kleinste ausführbare Wassergabe im automatischen Dienst.
        var shift=FarmFixtures.Reload(orchard);  // ↳ Bewahrt den ursprünglichen Obsthof für die Ernteprobe.
        shift.S.Trees.Single().Moisture=0;  // ↳ Die Wurzeln bleiben auch nach einem Liter noch durstig.
        Ok(shift.Engage("tomke",Contract.Aushilfe));  // ↳ Stellt eine Kraft mit Gartenpflege ein.
        Ok(shift.SetDuties("tomke",1<<Array.IndexOf(Valley.StaffTools,"roots"),true));  // ↳ Lässt nur die Wurzelpflege selbstständig anlaufen.
        Ok(shift.BookShift("tomke",shift.F.Day,300,120));  // ↳ Bucht zwei Stunden, damit das Dienstende keine Wiederholung verdeckt.
        foreach(var (can,well) in new[]{(.50m,0m),(.50m,.49m),(.50m,.50m),(1.50m,0m)}){  // ↳ Prüft Rest, Untergrenze, gemeinsames Auffüllen und Rest nach der Gabe.
            var v=FarmFixtures.Reload(shift);  // ↳ Startet jede Variante mit demselben Dienstplan.
            v.S.Water.Can=can;v.S.Water.Well=well;  // ↳ Gibt nur die beiden verfügbaren Mengen vor.
            int litres=can+well>=1?1:0;  // ↳ Von den vorgegebenen Vorräten lässt sich höchstens ein ganzer Liter geben.
            v.Advance(60/Valley.ClockRate);  // ↳ Lässt eine Spielstunde mit automatischer Auftragswahl vergehen.
            v=FarmFixtures.Reload(v);  // ↳ Prüft nach dem Laden auch die Freigabe der Kanne.
            var worker=v.Employee("tomke")!;  // ↳ Liest die Kraft im fortgesetzten Dienst.
            Check(worker.OnDuty&&worker.Body.Jobs.Count==0&&v.CanHolder==null&&v.StaffTotals.Tasks==litres&&  // ↳ Kein Folgeauftrag darf die Kanne für einen Rest blockieren.
                (litres==0?worker.Busy==0:worker.Busy>0)&&v.S.Trees.Single().Moisture==litres&&  // ↳ Nur eine wirksame Gabe kostet Arbeitszeit.
                v.S.Water.Total==litres&&v.S.Water.Can+v.S.Water.Well==can+well-litres,  // ↳ Erhält jeden Rest in Kanne und Brunnen.
                $"Wurzelpflege mit {can} l in der Kanne und {well} l im Brunnen");  // ↳ Nennt den genauen Grenzfall.
        }  // ↳ Ende der vier Vorratsproben.
        Console.WriteLine("OK WURZELPFLEGE · unter 1 l kein Leerlaufauftrag · zwei halbe Liter gemeinsam genutzt · Rest und Kanne nach Laden frei");  // ↳ Kennzeichnet die Personalprobe am Baum.
    }  // ↳ Ende der Probe zur Wurzelpflege.
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(151,"Oskar",true);  // ↳ Initialisiert v mit Valley.Create(151,"Oskar",true)
        var original=ValleyStore.Encode(v);  // ↳ Initialisiert original mit ValleyStore.Encode(v)
        Cell tree=new(-4,1),pair=new(1,1);  // ↳ Legt tree, pair vom Typ Cell an
        Ok(v.Build("apple",tree));v.Advance(.4);  // ↳ Ruft Ok mit v.Build("apple",tree) auf
        Check(!v.Order("walk",tree).Ok&&!v.Order("hoe",tree.Offset(-1,0)).Ok,"Baustelle während Pflanzung gesperrt");  // ↳ Prüft „Baustelle während Pflanzung gesperrt“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.F.Money==32&&v.S.Trees.Count==0,"vorzeitige Pflanzkosten");  // ↳ Prüft „vorzeitige Pflanzkosten“
        v.Cancel();Work(v);  // ↳ Ruft v.Cancel auf
        Check(v.F.Money==32&&v.At(tree)==null,"Abbruch");  // ↳ Prüft „Abbruch“
        Ok(v.Build("apple",tree));v.Advance(.31);v=ValleyStore.Decode(ValleyStore.Encode(v));Work(v);  // ↳ Ruft Ok mit v.Build("apple",tree) auf
        Check(v.F.Money==8&&v.S.Trees.Count==1,"Pflanzen und Speichern");  // ↳ Prüft „Pflanzen und Speichern“
        RootWater(v);  // ↳ Prüft den ersten Baum auch im automatischen Dienst.
        var first=v.S.Trees.Single();  // ↳ Initialisiert first mit den eindeutigen Treffer aus v.S.Trees
        Check(!v.Build("apple",tree.Offset(2,0)).Ok&&!v.Build("apple",pair).Ok,"Abstandsregel und Kosten");  // ↳ Prüft „Abstandsregel und Kosten“
        for(int i=1;i<=16;i++){  // ↳ Wiederholt den Schritt, solange i<=16
            if(v.F.Weather!="rain"&&first.Moisture<4){Ok(v.Order("water",tree));Work(v);}  // ↳ Führt den Zweig aus, wenn v.F.Weather!="rain"&&first.Moisture<4
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(first.Fruit==4&&first.Stage==3,"Sommerertrag einzeln");  // ↳ Prüft „Sommerertrag einzeln“
        Ok(v.Order("harvest",tree));v.Advance(.5);v=ValleyStore.Decode(ValleyStore.Encode(v));Work(v);  // ↳ Ruft Ok auf
        Check(v.Stock==4&&v.F.Amount("apple")==4&&!v.Order("pick",tree).Ok,"Einmalige Ernte");  // ↳ Prüft „Einmalige Ernte“
        var sale=v.Offer(v.Market.Id,"apple",1,4)!;Ok(v.Ship(sale));Work(v);  // ↳ Initialisiert sale mit v.Offer(v.Market.Id,"apple",1,4)!
        Check(v.Stock==0&&v.F.Money==8+sale.Price&&v.F.Money>=24,"Apfelhandel");  // ↳ Prüft „Apfelhandel“
        Ok(v.Build("apple",pair));Work(v);  // ↳ Ruft Ok mit v.Build("apple",pair) auf
        var a=v.At(tree)!;var b=v.At(pair)!;  // ↳ Initialisiert a mit v.At(tree)!
        Check(!v.Build("apple",pair.Offset(0,4),0,b.Id).Ok,"Ortsbindung");  // ↳ Prüft „Ortsbindung“
        for(int i=0;i<70;i++){  // ↳ Wiederholt den Schritt, solange i<70
            foreach(var pos in new[]{tree,pair}){  // ↳ Verarbeitet jedes pos aus new[]{tree,pair}
                if(v.Fruit(v.At(pos)!.Id)!.Moisture<4&&v.F.Weather!="rain"){Ok(v.Order("roots",pos));Work(v);}  // ↳ Führt den Zweig aus, wenn v.Fruit(v.At(pos)!.Id)!.Moisture<4&&v.F…
            }  // ↳ Ende von Schleife über new[]{tree,pair}
            if(v.Fruit(b.Id)!.Fruit==6)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.Fruit(b.Id)!.Fruit==6
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(v.Fruit(b.Id)!.Fruit==6&&v.Pair(b)&&v.Pair(a),"Bestäubung");  // ↳ Prüft „Bestäubung“
        Ok(v.Order("pick",pair));Work(v);Check(v.Stock==6,"Ertrag");  // ↳ Ruft Ok mit v.Order("pick",pair) auf
        Check(!v.Build("path",pair).Ok,"Kollision");  // ↳ Prüft „Kollision“
        Ok(v.Dismantle(b.Id));Check(!v.Pair(a),"Wegfall der Bestäubung");  // ↳ Ruft Ok mit v.Dismantle(b.Id) auf
        for(int i=0;i<11;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<11
        Check(v.F.Amount("apple")==6,"Lager vor Frist");  // ↳ Prüft „Lager vor Frist“
        Ok(v.Finish());Check(v.F.Amount("apple")==0&&v.S.Spoiled==6,"Verderb");  // ↳ Ruft Ok mit v.Finish() auf
        Check(ValleyStore.Decode(ValleyStore.Encode(v)).S.Trees.Count==1,"Langlauf laden");  // ↳ Prüft „Langlauf laden“
        Check(ValleyStore.Decode(original).Stock==0,"Alten Stand unverändert lesen");  // ↳ Prüft „Alten Stand unverändert lesen“
        Console.WriteLine("OK Apfelbaum · Abbruch, Jahreszeit, Wasser, Bestäubung, Verkauf, Rodung und Verderb");  // ↳ Gibt "OK Apfelbaum · Abbruch,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von OrchardTests
