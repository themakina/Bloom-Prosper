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
    static void FineTree(){  // ↳ Prüft die freie Stammposition mit einem Zugang zwei Felder weiter.
        var v=Valley.Create(151,"Oskar",true);  // ↳ Gleiche Bedingungen wie bei der Pflanzung im Meterraster.
        var plan=new Site(0,"apple",new(-4,1),0,0){Pivot=new FinePoint(3,65)};  // ↳ Der Stamm steht zwischen vier Bodenfeldern.
        Check(plan.Door==new Cell(-4,3)&&plan.Cells().Count()==4,"Fußabdruck und Zugang");  // ↳ Der Zugang darf keine berührte Fläche belegen.
        Ok(v.BuildSite(plan));v=FarmFixtures.CheckedReload(v,Check);  // ↳ Vor dem Eintreffen am Pflanzloch speichern.
        Check(v.F.Money==32&&v.S.Trees.Count==0&&v.Player.Jobs.Single().Goal==plan.Door,"Zugang ohne vorzeitige Zahlung");  // ↳ Noch kein Baum im Bestand.
        foreach(var point in new[]{new FinePoint(3,35),new FinePoint(100,65)}){  // ↳ Prüft einen falschen Zugang und eine Lage außerhalb der Ankerzelle.
            var bad=FarmFixtures.Reload(v);bool rejected=false;  // ↳ Die gültige Warteschlange bleibt erhalten.
            bad.Player.Jobs[0]=bad.Player.Jobs[0] with{TreeSpot=new SaplingSpot(plan.At,point)};  // ↳ Ändert nur den Stammort im Auftrag.
            try{FarmFixtures.Reload(bad);}catch(InvalidDataException){rejected=true;}  // ↳ Die Prüfsumme allein belegt keine gültige Pflanzung.
            Check(rejected,"Unpassender Pflanzort angenommen");  // ↳ Beide Abweichungen müssen auffallen.
        }
        Work(v);v=FarmFixtures.CheckedReload(v,Check);  // ↳ Den fertigen Baum ebenfalls neu einlesen.
        var tree=v.By(v.S.Trees.Single().Id)!;  // ↳ Nur eine Pflanzung und eine Buchung sind erlaubt.
        Check(tree.At==plan.At&&tree.Pivot==plan.Pivot&&tree.X==-3.97&&tree.Z==1.65&&tree.Door==plan.Door&&v.F.Money==8,"Stammmitte und Zahlung");  // ↳ Nicht vom Zugang auf die Lage schließen.
        Check(tree.Cells().Count(c=>!v.Climate.OpenGround(c))==1,"Nur ein Stamm im Kleinklima");  // ↳ Grenzüberstände erzeugen keine weiteren Stämme.
        var neben=new Site(0,"lamp",new(-5,1),0,0){Pivot=new FinePoint(3,65)};  // ↳ Die Leuchte grenzt genau an den Baum.
        Check(!tree.Intersects(neben)&&tree.Intersects(neben with{Pivot=new FinePoint(4,65)}),"Berührung und ein Zentimeter Überlappung");  // ↳ Keine Sperre der gesamten Meterzelle.
        var donor=plan with{At=plan.At.Offset(-4,0)};  // ↳ Von −7,97 m bis −3,97 m beträgt der Abstand genau vier Meter.
        Ok(v.CheckSite(donor));  // ↳ Bei exakt vier Metern ist die Pflanzung erlaubt.
        Check(!v.CheckSite(donor with{Pivot=new FinePoint(4,65)}).Ok,"3,99 m Baumabstand");  // ↳ Einen Zentimeter näher bleibt gesperrt.
        donor=plan with{At=plan.At.Offset(8,0)};  // ↳ Prüft die äußere Grenze der Bestäubung getrennt.
        Check(Valley.Compatible(tree,donor)&&!Valley.Compatible(tree,donor with{Pivot=new FinePoint(4,65)}),"8,00 und 8,01 m Bestäubung");  // ↳ Die Reichweite endet genau bei acht Metern.
        Check(!v.BuildSite(plan with{At=new(1,1)},tree.Id).Ok,"Verwurzelter Baum bleibt stehen");  // ↳ Der freie Pflanzort ist keine Umzugserlaubnis.
        Console.WriteLine("OK BAUMMITTE · Zugang und Stamm getrennt · Zentimetergrenze · Laden vor und nach dem Pflanzen");  // ↳ Kennzeichnet die vollständige Probe.
    }
    static void BranchHistory(Valley orchard,Cell pos){  // ↳ Zwei Zweige desselben Baums teilen Licht, Wind und Wurzelwasser.
        var v=FarmFixtures.Reload(orchard);  // ↳ Die Ernte des Haupttests bleibt unberührt.
        v.S.Trees.Single().BoughMemory=0;  // ↳ Bei einem Althof ist das neue Feld noch nicht gespeichert.
        v=FarmFixtures.Reload(v);  // ↳ Keine Lastdauer aus Alter oder Reife raten.
        var t=v.S.Trees.Single();  // ↳ Die ersten vier der sechs Fruchtansätze tragen Äpfel.
        Check(t.BoughBendMm(0)==65&&t.BoughBendMm(4)==0,"Direkte Fruchtlast am Althof");  // ↳ Der fünfte Ast bleibt frei.
        Ok(v.Finish());Ok(v.Finish());  // ↳ Zwei weitere Nächte am selben Standort.
        v=FarmFixtures.Reload(v);t=v.S.Trees.Single();  // ↳ Erst nach dem Laden vergleichen.
        Check(t.Fruit==4&&t.BoughBendMm(0)==79&&t.BoughBendMm(3)==79&&t.BoughBendMm(4)==0,"Zwei Nächte Fruchtlast");  // ↳ Kein Absinken der gesamten Krone.
        Ok(v.Order("harvest",pos));Work(v);  // ↳ Einmalig über den eigentlichen Pflanzenauftrag ernten.
        v=FarmFixtures.Reload(v);t=v.S.Trees.Single();  // ↳ Die Vorgeschichte überdauert das Pflücken.
        Check(v.F.Amount("apple")==4&&t.BoughBendMm(0)==14&&t.BoughBendMm(4)==0,"Restbiegung nach Ernte");  // ↳ Die direkte Last entfällt sofort.
        Ok(v.Finish());v=FarmFixtures.Reload(v);  // ↳ Auch die erste Entlastung muss erhalten bleiben.
        Check(v.S.Trees.Single().BoughBendMm(0)==7,"Schrittweise aufgerichtet");  // ↳ Das Holz entspannt sich von Nacht zu Nacht.
        Ok(v.Finish());t=v.S.Trees.Single();  // ↳ Zwei freie Nächte gleichen zwei belastete aus.
        Check(t.BoughMemory==0,"Erholung");  // ↳ Kein dauerhafter Versatz und keine unendliche Historie.
        t.BoughMemory=1<<(3*FruitTree.Spurs);  // ↳ Ein siebter Zweig existiert nicht.
        try{ValleyStore.Encode(v);Check(false,"Unzulässige Zweige gespeichert");}  // ↳ Eine manipulierte Belegung darf nicht in den Speicherstand gelangen.
        catch(InvalidDataException e)when(e.Message.Contains("Fruchtzweige")){}  // ↳ Nur die erwartete Ablehnung gilt.
        Console.WriteLine("OK ASTLAST · vier tragende, zwei freie Zweige · 65, 79, 14, 7 und 0 mm · Altstand, Ernte, Laden und ungültiger Zweig");  // ↳ Abfolge in der Kernprobe ausgeben.
    }  // ↳ Ende der Probe zur Erholung.
    public static void Run(){  // ↳ Definiert die Aktion Run
        FineTree();  // ↳ Stellt die freie Lage dem bisherigen Standort im Meterraster gegenüber.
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
        Check(v.F.Money==8&&v.S.Trees.Count==1&&v.By(v.S.Trees.Single().Id) is {Pivot:null} saved&&saved.At==tree,"Pflanzen und Speichern");  // ↳ Prüft „Pflanzen und Speichern“
        RootWater(v);  // ↳ Prüft den ersten Baum auch im automatischen Dienst.
        var first=v.S.Trees.Single();  // ↳ Initialisiert first mit den eindeutigen Treffer aus v.S.Trees
        Check(!v.Build("apple",tree.Offset(2,0)).Ok&&!v.Build("apple",pair).Ok,"Abstandsregel und Kosten");  // ↳ Prüft „Abstandsregel und Kosten“
        for(int i=1;i<=16;i++){  // ↳ Wiederholt den Schritt, solange i<=16
            if(v.F.Weather!="rain"&&first.Moisture<4){Ok(v.Order("water",tree));Work(v);}  // ↳ Führt den Zweig aus, wenn v.F.Weather!="rain"&&first.Moisture<4
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        BranchHistory(v,tree);  // ↳ Separater Hofstand für Fruchtbehang und Erholung.
        Check(first.Fruit==4&&first.Stage==3,"Sommerertrag einzeln");  // ↳ Prüft „Sommerertrag einzeln“
        Ok(v.Order("harvest",tree));v.Advance(.5);v=ValleyStore.Decode(ValleyStore.Encode(v));Work(v);  // ↳ Ruft Ok auf
        Check(v.Stock==4&&v.F.Amount("apple")==4&&!v.Order("pick",tree).Ok,"Einmalige Ernte");  // ↳ Prüft „Einmalige Ernte“
        Check(AlbumTests.Recorded(v,"apple",1,true),"Äpfel im Sammelbuch");  // ↳ Die erste Baumernte zählt mit Tag und Güte A (BP-090.05).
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
