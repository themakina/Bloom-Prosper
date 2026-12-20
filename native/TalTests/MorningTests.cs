using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics

static class MorningTests  // ↳ Definiert die Klasse MorningTests
{  // ↳ Beginn von MorningTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Morgenrunde · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<30000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<30000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
    }  // ↳ Ende von Drain
    static Valley Sow(int count=3){  // ↳ Definiert Sow mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        for(int i=0;i<count;i++)Accept(v.Order("hoe",new(2*i,0)));  // ↳ Wiederholt den Schritt, solange i<count
        Drain(v);  // ↳ Ruft Drain mit v auf
        foreach(var b in v.F.Tiles)Accept(v.Order("sow",v.By(b.Id)!.At,"radish"));  // ↳ Verarbeitet jedes b aus v.F.Tiles
        Drain(v);  // ↳ Ruft Drain mit v auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Sow
    static void DrawnWater(){  // ↳ Drei Beete ohne Zone direkt mit der Kanne markieren.
        var v=Sow();var beds=v.F.Tiles;Cell a=new(0,0),b=new(5,1);  // ↳ Die letzte Zelle berührt noch das dritte Beet.
        beds[0].Soil.Moisture=3;beds[1].Soil.Moisture=16;beds[2].Soil.Moisture=34;  // ↳ Exakter Bedarf 4,20 plus 2,90 plus 1,10 Liter.
        Check(v.PlanWaterArea(a,b,0,0)==null,"Bei ausreichendem Wasser ohne Zwischenfrage");  // ↳ Den bisherigen Direktweg erhalten.
        Accept(v.SaveMorningSettings(new(Keep:68)));  // ↳ Vier Liter stehen frei zur Verfügung.
        var before=ValleyStore.Encode(v);var cash=v.F.Money;  // ↳ Die reine Vorschau darf nichts verändern.
        var p=v.PlanWaterArea(b,a,100,0)!;  // ↳ Gegen die übliche Auswahlrichtung ziehen.
        Check(p.Block==""&&p.Available==4&&p.Goals.Count==3&&p.Stops.Select(s=>s.Applied).SequenceEqual(new[]{1.1m,2.9m}),"Kleine vollständige Bedarfsgaben zuerst");  // ↳ Die beiden kleineren Ziele passen genau.
        var fixedDose=v.PlanWaterArea(a,b,0,1.7m)!;  // ↳ Die Literwahl hat Vorrang vor einem früheren Prozentwert.
        Check(fixedDose.Stops.Count==2&&fixedDose.Stops.All(s=>s.Job.DoseLitres==1.7m&&s.Applied==1.7m),"Liter nicht heimlich auf den Bedarf ändern");  // ↳ Eine kleine Teilgabe bleibt eine Teilgabe.
        var target=v.PlanWaterArea(a,b,0,null)!;  // ↳ Das Prozentziel rechnet bei vier Quadratmetern ganze Liter.
        Check(target.Stops.Count==1&&target.Stops[0].Applied==2&&target.Stops[0].Job.WaterTarget==0,"Ganzliterziel erhalten");  // ↳ Die nächste Gabe von drei Litern passt nicht mehr.
        Check(v.PlanWaterArea(a,a,100,null)==null&&!Reload(v).StartWaterArea(p).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Einzelklick, Hofwechsel oder Vorschau");  // ↳ Auch ein identisch geladener Hof braucht einen neuen Auftrag.
        Accept(v.SaveMorningSettings(new(Keep:72)));  // ↳ Eine nachträglich erhöhte Rücklage sperrt den alten Entwurf.
        Check(!v.StartWaterArea(p).Ok&&!v.StartWaterArea(v.PlanWaterArea(a,b,0,0)!).Ok&&!v.Busy,"Keine Gabe trotz voller Rücklage");  // ↳ Nichts unbemerkt einteilen.
        Accept(v.SaveMorningSettings(new(Keep:68)));  // ↳ Eine frische Auswahl wieder ermöglichen.
        Accept(v.StartWaterArea(v.PlanWaterArea(a,b,100,0)!));  // ↳ Die zwei kleinsten Gaben erteilen.
        Check(!v.StartWaterArea(p).Ok&&v.Player.Jobs.Count==2,"Kein doppelter Start");  // ↳ Ein zweiter Klick darf die Warteschlange nicht erweitern.
        v.Advance(.15);v=Reload(v);Drain(v);  // ↳ Den begonnenen Brunnenweg nach dem Laden fortsetzen.
        Check(v.F.Money==cash&&v.S.Water.Total==4&&v.S.Water.Well+v.S.Water.Can==68&&v.F.Tiles.Select(t=>t.Soil.Moisture).SequenceEqual(new[]{3,45,45}),"Boden und Rücklage nach Laden");  // ↳ Genau vier Liter und zwei versorgte Beete.
        Console.WriteLine("OK FLÄCHENGABE · Bedarf, Liter, Prozentziel, Rücklage, Hofwechsel, Doppelstart und Laden");  // ↳ Die Teilmenge ohne Zone getrennt nachweisen.
    }  // ↳ Ende der direkten Flächenprobe.
    static void ResumeWater(){  // ↳ Eine erneut gezogene Fläche darf die bestätigte Teilmenge nicht erweitern.
        var v=Sow();Cell a=new(0,0),b=new(5,1);  // ↳ Drei über dasselbe Rechteck erreichbare Beete.
        Accept(v.Order("walk",v.Home.Door));Drain(v);  // ↳ Der erste Auftrag muss tatsächlich einen Hinweg haben.
        var beds=v.F.Tiles;beds[0].Soil.Moisture=3;beds[1].Soil.Moisture=16;beds[2].Soil.Moisture=34;  // ↳ Bedarf 4,2 sowie 2,9 und 1,1 Liter.
        Accept(v.SaveMorningSettings(new(Keep:68)));var cash=v.F.Money;  // ↳ Von 72 Litern bleiben genau vier Liter frei.
        var initial=v.PlanWaterArea(a,b,100,0)!;Accept(v.StartWaterArea(initial));  // ↳ Nur die zwei kleineren Ziele freigeben.
        for(int i=0;i<32&&v.Player.Next==null;i++)v.Advance(.05);  // ↳ Ein gegebenenfalls vorangestellter Füllauftrag beginnt erst im nächsten Schritt.
        var step=v.Player.Next;double alpha=v.Player.Alpha;  // ↳ Mitten im ersten Schritt die Steuerung wieder übernehmen.
        Check(step!=null&&alpha is >0 and <1&&v.S.Water.Total==0,"Teilrunde auf dem Hinweg");  // ↳ Noch keine Gabe verbraucht.
        var before=ValleyStore.Encode(v);var repeat=v.PlanWaterArea(b,a,100,0);  // ↳ Dieselbe Fläche vor Ende erneut markieren.
        Check(repeat is {Planned:4,Available:0,Goals.Count:1}&&repeat.Block!=""&&!v.StartWaterArea(repeat).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Keine weitere Gabe neben der laufenden Teilrunde");  // ↳ Die aktiven Ziele nicht doppelt als neuen Bedarf rechnen.
        var other=v.PlanWaterArea(a,b,100,1);  // ↳ Ein Liter am übrigen Beet würde allein passen, mit der laufenden Runde aber nicht.
        Check(other is {Planned:4,Available:0}&&other.Block!=""&&other.Goals.Single().Litres==1,"Laufende Gaben binden die vier freien Liter");  // ↳ Auch ein Mengenwechsel darf die Rücklage nicht aufbrauchen.
        v.Cancel();v=CheckedReload(v,Check);  // ↳ Die Aufträge werden verworfen, der halbe Schritt bleibt erhalten.
        Check(v.Player.Jobs.Count==0&&v.Player.Next==step&&v.Player.Alpha==alpha&&v.S.Water.Total==0,"Leere Liste nach Abbruch und Laden");  // ↳ Weder Zeit noch Wasser vorwegnehmen.
        var next=v.PlanWaterArea(a,b,100,0)!;  // ↳ Noch vor dem nächsten Spielschritt erneut ziehen.
        Check(next is {Block:"",Planned:0,Available:4,Stops.Count:2}&&next.Stops[0].Steps.First()==step&&next.Stops.Sum(s=>s.Applied)==4,"Restschritt und Gaben vor der Bestätigung");  // ↳ Die offene Kante führt zum ersten Halt oder zum Brunnen.
        double metres=v.Player.Metres;Accept(v.StartWaterArea(next));v=Reload(v);Drain(v);  // ↳ Nach erneuter Freigabe auch die gespeicherte Ausführung prüfen.
        Check(Math.Abs(v.Player.Metres-metres-next.Stops.Sum(s=>s.Metres))<.00001&&v.F.Money==cash,"Restweg einmal gelaufen");  // ↳ Ein zurückgesetzter oder doppelt gezählter Schritt fiele hier auf.
        Check(v.S.Water.Total==4&&v.S.Water.Can+v.S.Water.Well==68&&v.F.Tiles.Select(t=>t.Soil.Moisture).SequenceEqual(new[]{3,45,45}),"Rücklage trotz Abbruch und Neuwahl");  // ↳ Das größte Ziel bleibt wie bestätigt offen.
        Console.WriteLine("OK GIESSFORTSETZUNG · erneutes Ziehen gesperrt · abgebrochener Schritt nach Laden einmal gelaufen · 4 l verbraucht, 68 l Rücklage");  // ↳ Nur nach vollständiger Ausführung bestätigen.
    }  // ↳ Ende der erneuten Gießauswahl.
    static void ExactWater(){  // ↳ Definiert die Aktion ExactWater
        var v=Sow();  // ↳ Initialisiert v mit Sow()
        var beds=v.F.Tiles;  // ↳ Initialisiert beds mit v.F.Tiles
        beds[0].Soil.Moisture=3;beds[1].Soil.Moisture=16;beds[2].Soil.Moisture=34;  // ↳ Setzt beds[0].Soil.Moisture auf 3
        var settings=new CareSettings(Keep:68);  // ↳ Initialisiert settings mit ein neues Objekt vom Typ CareSettings
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var p=v.PlanMorning(settings);  // ↳ Initialisiert p mit v.PlanMorning(settings)
        Check(p.Block==""&&p.Water==4m&&p.Supply==72&&p.Refill==1&&p.Stops.Count==2&&  // ↳ Prüft „Wasserverteilung 2,9 + 1,1 l“
            p.Beds.Select(b=>b.Litres).SequenceEqual(new[]{0m,2.9m,1.1m}),"Wasserverteilung 2,9 + 1,1 l");  // ↳ Ruft SequenceEqual mit new[]{0m,2.9m,1.1m} auf
        Check(!v.StartMorning(v.PlanMorning(settings with{Keep=72})).Ok&&  // ↳ Prüft „Vorschau, fremde Welt oder Ablehnung schreibt Daten“
            !v.SaveMorningSettings(settings with{Keep=.001m}).Ok&&  // ↳ Ergänzt die Argumente von Check
            !v.StartMorning(v.PlanMorning(settings,[beds[0].Id,-1])).Ok&&  // ↳ Ergänzt die Argumente von Check
            !v.StartMorning(Reload(v).PlanMorning(settings)).Ok&&  // ↳ Ergänzt die Argumente von Check
            before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, fremde Welt oder Ablehnung schreibt Daten");  // ↳ Ruft before.SequenceEqual mit ValleyStore.Encode(v) auf
        Accept(v.SaveMorningSettings(settings));  // ↳ Prüft den Erfolg von v.SaveMorningSettings(settings)
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.MorningSettings==settings&&!v.Busy,"Profil enthält Arbeit");  // ↳ Prüft „Profil enthält Arbeit“
        p=v.PlanMorning(v.MorningSettings);  // ↳ Setzt p auf v.PlanMorning(v.MorningSettings)
        double walked=v.Player.Metres;  // ↳ Initialisiert walked mit v.Player.Metres
        Accept(v.StartMorning(p));  // ↳ Prüft den Erfolg von v.StartMorning(p)
        Check(!v.StartMorning(p).Ok&&!v.PlanMorning(settings).Stops.Any(),"zweiter Start");  // ↳ Prüft „zweiter Start“
        v.Advance(.15);v=Reload(v);Drain(v);  // ↳ Rückt die Simulation um .15 vor
        Check(v.S.Water.Total==4&&v.S.Water.Can+v.S.Water.Well==68&&  // ↳ Prüft „Wassersaldo oder Restweg“
            v.F.Tiles.Select(t=>t.Soil.Moisture).SequenceEqual(new[]{3,45,45})&&  // ↳ Ruft SequenceEqual mit new[]{3,45,45} auf
            Math.Abs(v.Player.Metres-walked-p.Metres)<1e-5,"Wassersaldo oder Restweg");  // ↳ Verknüpft die Teilausdrücke mit <
        var extra=v.PlanMorning(new(CareWater.Auffüllen,Keep:62.6m));  // ↳ Initialisiert extra mit v.PlanMorning(new(CareWater.Auffüllen…
        Check(extra.Water==5.4m&&extra.Beds[0].Litres==5.4m,"Teilreserve");  // ↳ Prüft „Teilreserve“
        Accept(v.StartMorning(extra));Drain(v);  // ↳ Prüft den Erfolg von v.StartMorning(extra)
        Check(v.F.Tiles[0].Soil.Moisture==57&&v.S.Water.Total==9.4m,"Zehntelliter");  // ↳ Prüft „Zehntelliter“
        var bad=Reload(v);bad.Diary.Morning=new((CareWater)54);  // ↳ Initialisiert bad mit Reload(v)
        try{ValleyStore.Encode(bad);Check(false,"ungültiges Profil gespeichert");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK MORGEN Wasser · 4,0 l für zwei Beete, 68 l Rest, Teileinsatz 5,4 l, Profil, Weg und Neuladen");  // ↳ Gibt "OK MORGEN Wasser · 4,0 l für… aus
    }  // ↳ Ende von ExactWater
    static void StaleRound(){  // ↳ Definiert die Aktion StaleRound
        var start=ValleyStore.Encode(Sow());  // ↳ Initialisiert start mit ValleyStore.Encode(Sow())
        void Reject(string reason,Action<Valley> change){  // ↳ Definiert die lokale Funktion Reject
            var v=ValleyStore.Decode(start);  // ↳ Initialisiert v mit ValleyStore.Decode(start)
            var settings=new CareSettings();  // ↳ Initialisiert settings mit ein neues Objekt vom Typ CareSettings
            var plan=v.PlanMorning(settings);  // ↳ Initialisiert plan mit v.PlanMorning(settings)
            Check(plan.Block==""&&plan.Water>0&&plan.Stops.Count>1,"Ausgangsrunde");  // ↳ Prüft „Ausgangsrunde“
            double time=v.F.Minutes;  // ↳ Initialisiert time mit v.F.Minutes
            change(v);  // ↳ Ruft change mit v auf
            var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
            Check(v.F.Minutes==time&&!v.Busy,"Prüfung ohne Zeitfortschritt oder Fremdauftrag");  // ↳ Prüft „Prüfung ohne Zeitfortschritt oder Fremdauftrag“
            for(int i=0;i<2;i++)  // ↳ Wiederholt den Schritt, solange i<2
                Check(!v.StartMorning(plan).Ok&&!v.Busy&&v.Player.Jobs.Count==0&&  // ↳ Prüft !v.StartMorning(plan).Ok&&!v…
                    ValleyStore.Encode(v).SequenceEqual(before),"Veraltete Runde bucht Arbeit · "+reason);  // ↳ Ruft SequenceEqual mit before auf
            var fresh=v.PlanMorning(settings);  // ↳ Initialisiert fresh mit v.PlanMorning(settings)
            decimal water=v.S.Water.Total;  // ↳ Initialisiert water mit v.S.Water.Total
            Accept(v.StartMorning(fresh));Drain(v);  // ↳ Prüft den Erfolg von v.StartMorning(fresh)
            Check(Reload(v).S.Water.Total==water+fresh.Water,"Neue Runde · "+reason);  // ↳ Prüft Reload(v).S.Water.Total==water…
        }  // ↳ Ende von Reject
        Reject("Wegenetz",v=>Accept(v.Build("path",new(0,3))));  // ↳ Ruft Reject auf
        Reject("Brunnen",v=>v.S.Water.Well-=1);  // ↳ Ruft Reject auf
        Reject("Lagerplatz",v=>{  // ↳ Ruft Reject auf
            v.F.Bag["apple"][1]++;  // ↳ Erhöht v.F.Bag["apple"][1] um eins
            v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(v.F.Next++,"apple",1,1,v.F… in v.S.Lots
        });  // ↳ Ende von anonyme Funktion
        Console.WriteLine("OK MORGEN Bestätigung · Weg, Wasser und Lager getrennt geändert, je zwei Ablehnungen ohne Buchung und neue Runde");  // ↳ Gibt "OK MORGEN Bestätigung · Weg,… aus
    }  // ↳ Ende von StaleRound

    internal static void LastSlot(){  // ↳ Definiert die Aktion LastSlot
        var v=Sow(2);  // ↳ Initialisiert v mit Sow(2)
        for(int i=0;i<6&&v.F.Tiles.Any(b=>!b.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<6&&v.F.Tiles.Any(b=>!b.Ready)
            foreach(var b in v.F.Tiles.Where(b=>!v.Game.Wet(b)&&!b.Ready))  // ↳ Verarbeitet jedes b aus v.F.Tiles.Where(b=>!v.Game.Wet(b)&&!b…
                Accept(v.Order("water",v.By(b.Id)!.At));  // ↳ Prüft den Erfolg von v.Order("water",v.By(b.Id)!.At)
            Drain(v);Accept(v.Finish());  // ↳ Ruft Drain mit v auf
        }  // ↳ Ende von Zählschleife
        Check(v.F.Tiles.All(t=>t.Ready&&v.Game.HarvestUnits(t)==1),"Zwei einzelne erntereife Radieschen");  // ↳ Prüft „Zwei einzelne erntereife Radieschen“
        // Use the ordinary two stores. Produce in the basket occupies a slot
        // immediately, whereas a paid bag of compost never uses a produce slot.
        int n=v.Capacity-v.Stock-1,bag=v.F.Free(true);  // ↳ Legt n, bag vom Typ int an
        v.F.Bag["apple"][1]+=bag;v.F.House["apple"][1]+=n-bag;  // ↳ Ergänzt v.F.Bag["apple"][1] um bag
        for(int i=0;i<n;i++)v.S.Lots.Add(new(v.F.Next++,"apple",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Wiederholt den Schritt, solange i<n
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int stock=v.InStore("compost");  // ↳ Initialisiert stock mit v.InStore("compost")
        Accept(v.Hire());Accept(v.Checkout(v.QuoteBasket([new("compost",1)])));  // ↳ Prüft den Erfolg von v.Hire()
        Accept(v.CollectGoods(staff:true));  // ↳ Prüft den Erfolg von v.CollectGoods(staff:true)
        var settings=new CareSettings(Harvest:CareHarvest.Alles);  // ↳ Initialisiert settings mit ein neues Objekt vom Typ CareSettings
        var plan=v.PlanMorning(settings);  // ↳ Initialisiert plan mit v.PlanMorning(settings)
        var ideas=v.MorningIdeas(plan,MorningPriority.Garden);  // ↳ Initialisiert ideas mit v.MorningIdeas(plan,MorningPriority.Garden…
        Check(v.Helper.Jobs.Count==2&&plan.Space==1&&plan.Harvest==1&&ideas.Count==1,"Letzter Lagerplatz");  // ↳ Prüft „Letzter Lagerplatz“
        Accept(v.StartStep(ideas[0]));  // ↳ Prüft den Erfolg von v.StartStep(ideas[0])
        for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.0125);  // ↳ Wiederholt den Schritt, solange i<2000&&v.InHand==0
        Check(v.InHand==1&&v.Stock==v.Capacity&&v.Player.Jobs.First().Tool=="deliver","Letzte Lieferung im Korb");  // ↳ Prüft „Letzte Lieferung im Korb“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var frozen=ValleyStore.Encode(v);  // ↳ Initialisiert frozen mit ValleyStore.Encode(v)
        Check(!v.StartStep(ideas[0]).Ok&&!v.StartMorning(plan).Ok&&frozen.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Prüft „Keine weitere Annahme mit voller Rückladung“
            "Keine weitere Annahme mit voller Rückladung");  // ↳ Übergibt "Keine weitere Annahme mit voller…
        Drain(v);v=Reload(v);  // ↳ Ruft Drain mit v auf
        Check(v.InHand==0&&v.InStore("compost")==stock+1&&v.PendingPurchase==null&&v.Stock==v.Capacity&&  // ↳ Prüft „Ware und Ernte am Ziel“
            v.F.Tiles.Count(b=>b.Ready)==1&&v.PlanMorning(settings).Harvest==0,"Ware und Ernte am Ziel");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK LAGERFACH · letzter Ernteplatz neben Miras Lieferung, Rückweg geladen, zweites Beet bleibt stehen");  // ↳ Gibt "OK LAGERFACH · letzter… aus
    }  // ↳ Ende von LastSlot

    static void SharedBeds(){  // ↳ Prüft Beet, Kompost und knappes Wasser beim Umplanen zwischen Hof und Personal.
        var v=Sow();  // ↳ Drei Radieschenbeete benötigen je 4,5 Liter.
        v.F.Items["compost"]=1;  // ↳ Die letzte Portion darf nur einer Person zugesagt sein.
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Tomke ist zum Düngen qualifiziert.
        Accept(v.SetDuties("tomke",0,false));  // ↳ Alle folgenden Aufträge werden ausdrücklich erteilt.
        Accept(v.BookShift("tomke",v.F.Day,300,180));  // ↳ Nutzt eine reguläre Schicht auf dem Ausgangshof.
        for(int i=0;i<200&&!v.Employee("tomke")!.OnDuty;i++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf den Dienstbeginn.
        int a=v.F.Tiles[0].Id,b=v.F.Tiles[1].Id,c=v.F.Tiles[2].Id;  // ↳ Die Kennungen bleiben auch nach dem Laden erhalten.
        int[] area=[a,b,b,c,a];  // ↳ Ein überlappender Strich trifft zwei Beete mehrfach.
        var settings=new CareSettings(Compost:CareCompost.Alle,Keep:67.5m);  // ↳ Außer der Rücklage reicht das Wasser für genau ein Beet.
        decimal paid=v.F.Money;double began=v.F.Played;int wages=v.Payroll.Count;  // ↳ Der Dienst wurde schon bezahlt, aber noch keine Pflege ausgeführt.
        Check(v.Employee("tomke")!.OnDuty&&wages>0,"Schicht vor der Umplanung");  // ↳ Tatsächliche Beschäftigung vor der ersten Reservierung belegen.
        var draft=v.PlanMorning(settings,area);  // ↳ Vor der Fremdvergabe würde das erste Beet beide Mittel erhalten.
        Check(draft.Beds.Count==3&&draft.Beds[0] is {Litres:4.5m,Feed:true},"Doppelte Beetkennungen in der Vorschau");  // ↳ Zählt die Auswahl unabhängig von der Anzahl der Treffer.
        Accept(v.AssignStaff("tomke","feed",a));  // ↳ Belegt das erste Beet samt Kompost, ohne die Kanne zu nehmen.
        var before=ValleyStore.Encode(v);  // ↳ Die alte Bestätigung darf keinen anderen Teilauftrag starten.
        Check(!v.StartMorning(draft).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Veraltete Belegung startet Teilauftrag");  // ↳ Auch Vorrat und Arbeitszeit bleiben unverändert.
        v=Reload(v);  // ↳ Prüft die Reservierung auch auf dem wiederhergestellten Hof.
        var now=v.PlanMorning(settings,area);  // ↳ Nur der zweite Treffer kann die gesamte freie Wassermenge nutzen.
        Check(now.Stops.Count==1&&now.Stops[0].Job.Id==b&&now.Water==4.5m&&now.Compost==0&&  // ↳ Ein fremd belegtes Beet darf keinen Wasseranteil blockieren.
            now.Beds[0].Note.Contains("Tomke")&&now.Beds[1].Note.Contains("Personal")&&now.Beds[2].Note.Contains("Rücklage"),  // ↳ Der Hinweis trennt Beetbelegung, gebundenen Kompost und Wassermangel.
            "Knappes Wasser für das erste freie Beet · "+string.Join(" / ",now.Beds.Select(x=>x.Note)));  // ↳ Gibt bei Abweichung die sichtbaren Begründungen aus.
        var subset=v.PlanMorning(settings,area,[b]);  // ↳ Der Spieler lässt das zweite Beet ausdrücklich aus.
        Check(subset.Stops.Single().Job.Id==c&&subset.Beds[1].Skipped&&!v.Busy,"Teilmenge ohne Bestätigung");  // ↳ Der Entwurf behält auch die ausgelassene Fläche.
        Accept(v.StartMorning(subset));  // ↳ Erst die eigene Entscheidung belegt das dritte Beet.
        Check(v.QuoteStaff("tomke","water",c).Code=="taken"&&v.Player.Jobs.Single().Id==c,"Beet bleibt beim Spieler");  // ↳ Die eigene Reservierung bleibt bis zum Abbruch bestehen.
        v.Cancel();Accept(v.StopStaff("tomke"));v=Reload(v);  // ↳ Beide Abbrüche vor der Ausführung müssen alle Vormerkungen freigeben.
        Check(v.S.Water.Total==0&&v.F.Items["compost"]==1&&!v.Busy&&v.CanHolder==null,"Abbruch hat Vorrat verbraucht");  // ↳ Prüft den Zustand vor der erneuten Vergabe.
        Accept(v.AssignStaff("tomke","water",a));  // ↳ Im Gegenfall ist die Gießkanne für das Personal gebunden.
        var busy=v.PlanMorning(settings with{Compost=CareCompost.Aus},area);  // ↳ Keine andere Arbeit kann den Konflikt verdecken.
        Check(busy.Water==0&&busy.Stops.Count==0&&busy.Beds[1].Note.Contains("Gießkanne")&&busy.Beds[2].Note.Contains("Gießkanne"),  // ↳ Selbst bei knappem Vorrat erklärt die belegte Kanne die Sperre aller übrigen Beete.
            "Gebundene Gießkanne als Wassermangel gemeldet");  // ↳ Prüft die für die Entscheidung sichtbare Ursache.
        Accept(v.StopStaff("tomke"));  // ↳ Gibt die Kanne für die neue Runde frei.
        Check(!v.StopStaff("tomke").Ok&&v.CanHolder==null&&v.F.Money==paid&&v.F.Played==began&&  // ↳ Mehrfaches Stoppen verändert weder Zeit noch Lohn.
            v.Payroll.Count==wages&&v.F.Items["compost"]==1&&v.S.Water.Total==0,"Umplanung vor Arbeitsbeginn");  // ↳ Solange kein Schritt ausgeführt wurde, bleibt das Material unangetastet.
        var direct=Reload(v);Accept(direct.StartMorning(direct.PlanMorning(settings,area)));Drain(direct);  // ↳ Referenz ohne Abbruch mit denselben Wegen und Vorräten.
        Accept(v.StartMorning(v.PlanMorning(settings,area)));  // ↳ Das erste Beet bekommt wieder Wasser und Kompost.
        for(int i=0;i<300&&v.S.Water.Total==0;i++)v.Advance(.05/Valley.ClockRate);  // ↳ Wartet bis zur ersten ausgeführten Gießgabe.
        Check(v.S.Water.Total==4.5m&&v.Player.Jobs.Single().Tool=="feed","Nur Kompost ist noch offen");  // ↳ Grenzt den Abbruch zwischen den beiden Handgriffen ein.
        double watered=v.F.Played;  // ↳ Die abgeschlossene Wassergabe hat reale Arbeit gekostet.
        Check(watered>began&&v.F.Money==paid&&v.Player.Jobs.Single().Id==a,"Zeit und Reservierung vor Abbruch");  // ↳ Nur die letzte Kompostportion ist noch offen.
        v.Cancel();v=Reload(v);  // ↳ Erhält die Feuchtigkeit und hebt nur den ausstehenden Kompostauftrag auf.
        Check(v.F.Played==watered&&!v.Busy&&v.F.Money==paid&&v.Payroll.Count==wages&&v.CanHolder==null,"Abbruch nach der Wassergabe");  // ↳ Abbruch und Wiederladen schreiben weder Zeit noch Geld gut.
        var rest=v.PlanMorning(settings,area);  // ↳ Die übrigen Beete bleiben wegen der Rücklage trocken.
        Check(rest.Water==0&&rest.Compost==1&&rest.Stops.Single().Job.Id==a&&v.F.Items["compost"]==1,"Offene Pflege nach Abbruch");  // ↳ Die erneute Vorschau darf keine zweite Wassergabe einplanen.
        var old=ValleyStore.Encode(v);  // ↳ Ein zweiter Start der alten Runde darf die bereits vergossenen Liter nicht wiederholen.
        Check(!v.StartMorning(subset).Ok&&old.SequenceEqual(ValleyStore.Encode(v)),"Alte Teilrunde nach Abbruch");  // ↳ Nur die neu berechnete Restliste ist zulässig.
        Accept(v.StartMorning(rest));Drain(v);v=Reload(v);  // ↳ Führt nur den neu bestätigten Restauftrag aus.
        Check(v.F.Find(a)!.Feed&&v.F.Find(a)!.Soil.Moisture==45&&v.F.Items["compost"]==0&&v.S.Water.Total==4.5m&&  // ↳ Eine einzige Portion und eine einzige Bedarfsgabe sind verbraucht.
            v.F.Tiles.Where(t=>t.Id!=a).All(t=>!t.Feed&&t.Soil.Moisture==0),"Doppelte Pflege beim Neuplanen");  // ↳ Alle anderen Beete sind weiterhin offen.
        Check(v.F.Played>watered&&v.F.Played==direct.F.Played&&v.F.Minutes==direct.F.Minutes&&  // ↳ Ohne weitere Schritte zwischen Abbruch und Freigabe ist die Arbeitszeit dieselbe.
            v.F.Money==paid&&v.Payroll.Count==wages&&v.CanHolder==null&&!v.Busy&&  // ↳ Keine Zusatzkosten und keine gebliebene Bindung.
            v.S.Water.Total==direct.S.Water.Total&&v.F.Items["compost"]==direct.F.Items["compost"],"Pflege nach Umplanung");  // ↳ Mit dem ununterbrochenen Vergleichshof abgleichen.
        Console.WriteLine("OK PFLEGEBILANZ · Schicht, zwei Abbrüche und Restpflege · gleiche Arbeitszeit und Mengen wie ohne Unterbrechung");  // ↳ Den Zeitvergleich als eigenen Nachweis führen.
        Console.WriteLine("OK MORGEN Belegung · Doppelwahl, Personalbeet, letzte Kompostportion, 4,5 l für ein freies Beet, Abbruch und Neuvergabe");  // ↳ Meldet die vollständig geprüfte Belegungsfolge.
    }  // ↳ Ende von SharedBeds.

    static void Preferences(){  // ↳ Definiert die Aktion Preferences
        var v=Sow();var beds=v.F.Tiles;  // ↳ Initialisiert v mit Sow()
        var first=beds[0];var second=beds[1];  // ↳ Initialisiert first mit beds[0]
        first.Weed=true;first.Soil.N=0;  // ↳ Setzt first.Weed auf true
        v.F.Items["compost"]=1;  // ↳ Setzt v.F.Items["compost"] auf 1
        var settings=new CareSettings(Compost:CareCompost.Mangel);  // ↳ Initialisiert settings mit ein neues Objekt vom Typ CareSettings
        var q=v.PlanMorning(settings,skip:[second.Id]);  // ↳ Initialisiert q mit v.PlanMorning(settings,skip:[second.Id])
        Check(q.Water==9&&q.Compost==1&&q.Beds[0].Weed&&q.Stops.Count==4,"Mischrunde");  // ↳ Prüft „Mischrunde“
        v.F.Items["compost"]=0;  // ↳ Setzt v.F.Items["compost"] auf 0
        var original=ValleyStore.Encode(v);  // ↳ Initialisiert original mit ValleyStore.Encode(v)
        Check(!v.StartMorning(q).Ok&&original.SequenceEqual(ValleyStore.Encode(v)),"veralteter Vorrat");  // ↳ Prüft „veralteter Vorrat“
        v.F.Items["compost"]=1;  // ↳ Setzt v.F.Items["compost"] auf 1
        Accept(v.StartMorning(q));  // ↳ Prüft den Erfolg von v.StartMorning(q)
        for(int i=0;i<2000&&v.S.Water.Total==0;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&v.S.Water.Total==0
        v.Cancel();v.Advance(1);v=Reload(v);  // ↳ Ruft v.Cancel auf
        Check(v.F.Items["compost"]==1&&v.S.Water.Total==4.5m&&v.F.Tiles[0].Weed,"Teilarbeit bei Abbruch");  // ↳ Prüft „Teilarbeit bei Abbruch“
        var only=v.PlanMorning(settings,[first.Id,first.Id]);  // ↳ Initialisiert only mit v.PlanMorning(settings,[first.Id,first.Id]…
        Check(only.Compost==1&&only.Water==0&&only.Stops.Count==2,"fehlende Pflege");  // ↳ Prüft „fehlende Pflege“
        Accept(v.StartMorning(only));Drain(v);  // ↳ Prüft den Erfolg von v.StartMorning(only)
        Check(!v.F.Tiles[0].Weed&&v.F.Tiles[0].Feed&&v.F.Tiles[0].Soil.N==40&&  // ↳ Prüft „Kompost und Handarbeit“
            v.F.Items["compost"]==0&&v.F.Tiles[1].Soil.Moisture==0,"Kompost und Handarbeit");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.BeginTrial(second.Id,beds[2].Id,TrialQuestion.Irrigation));  // ↳ Prüft den Erfolg von v.BeginTrial(second.Id,beds[2]…
        Check(v.PlanMorning(settings).Stops.Count==0&&v.PlanMorning(settings with{IncludeTrials=true}).Water==9,"Versuchsschutz");  // ↳ Prüft „Versuchsschutz“
        v.F.Forecast="rain";Accept(v.Finish());  // ↳ Setzt v.F.Forecast auf "rain"
        Check(v.PlanMorning(settings with{IncludeTrials=true}).Water==0,"Regen ignoriert");  // ↳ Prüft „Regen ignoriert“
        Console.WriteLine("OK MORGEN Pflege · Teilfläche, Unkraut, Nährstoffmangel, Abbruch, Versuchsschutz, Regen und Ablehnung ohne Buchung");  // ↳ Gibt "OK MORGEN Pflege · Teilfläche,… aus
    }  // ↳ Ende von Preferences
    static void Market(){  // ↳ Definiert die Aktion Market
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Accept(v.Checkout(v.QuoteBasket([new("pea",1),new("compost",1)])));  // ↳ Prüft den Erfolg von v.Checkout(v.QuoteBasket([new…
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.F.Money==18.50m&&v.FreeSeed("pea")==1,"Einkauf");  // ↳ Prüft „Einkauf“
        v.StudyCourse("morning");  // ↳ Ruft v.StudyCourse mit "morning" auf
        Accept(v.Order("hoe",new(0,0)));Drain(v);  // ↳ Prüft den Erfolg von v.Order("hoe",new(0,0))
        Accept(v.Order("sow",new(0,0),"pea"));Drain(v);  // ↳ Prüft den Erfolg von v.Order("sow",new(0,0),"pea")
        Check(v.CheckLesson(),"Saat fehlt");  // ↳ Prüft „Saat fehlt“
        var settings=new CareSettings(Compost:CareCompost.Alle,Harvest:CareHarvest.HülsenSchonen);  // ↳ Initialisiert settings mit ein neues Objekt vom Typ CareSettings
        int days=0;  // ↳ Initialisiert days mit 0
        while(!v.F.Tiles[0].Ready&&days++<16){  // ↳ Wiederholt den Block, solange !v.F.Tiles[0].Ready&&days++<16
            var plan=v.PlanMorning(settings);  // ↳ Initialisiert plan mit v.PlanMorning(settings)
            if(plan.Stops.Count>0){Accept(v.StartMorning(plan));Drain(v);}  // ↳ Führt den Zweig aus, wenn plan.Stops.Count>0
            if(days==1)Check(v.CheckLesson(),"Startbeleg");  // ↳ Prüft „Startbeleg“, falls days==1
            v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun"
            Accept(v.StartRest(v.F.Day+1,390));v=Reload(v);v.Advance(2000/Valley.ClockRate);  // ↳ Prüft den Erfolg von v.StartRest(v.F.Day+1,390)
            Check(v.F.Minutes==390&&!v.Resting,"Weckzeit");  // ↳ Prüft „Weckzeit“
        }  // ↳ Ende von while-Schleife
        Check(v.F.Tiles[0].Ready&&v.CheckLesson()&&v.PlanMorning(settings).Harvest==0,"Hülsen schützen");  // ↳ Prüft „Hülsen schützen“
        var seed=Reload(v);  // ↳ Initialisiert seed mit Reload(v)
        for(int n=0;n<2;n++)Accept(seed.Finish());  // ↳ Wiederholt den Schritt, solange n<2
        Accept(seed.Order("save_seed",new(0,0)));Drain(seed);  // ↳ Prüft den Erfolg von seed.Order("save_seed",new(0,0))
        Check(seed.FreeSeed("pea")==2&&seed.SeedLines("pea").Single().Seeds==2&&seed.Stock==0,"Saat und Ware gleichzeitig");  // ↳ Prüft „Saat und Ware gleichzeitig“
        var pick=v.PlanMorning(settings with{Harvest=CareHarvest.Alles});  // ↳ Initialisiert pick mit v.PlanMorning(settings with{Harvest…
        Check(pick.Trips>0&&pick.Harvest>0&&v.Stock==0,"Rückweg");  // ↳ Prüft „Rückweg“
        Accept(v.StartMorning(pick));  // ↳ Prüft den Erfolg von v.StartMorning(pick)
        for(int i=0;i<2000&&v.InHand==0;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&v.InHand==0
        Check(v.InHand==pick.Harvest&&!v.CheckLesson(),"Ware zu früh verfügbar");  // ↳ Prüft „Ware zu früh verfügbar“
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        Check(v.CheckLesson()&&v.Stock==pick.Harvest&&v.F.Money==18.5m,"Hauslager");  // ↳ Prüft „Hauslager“
        var sales=v.CompareSales(new(0,Valley.Village,v.LoadLimit));  // ↳ Initialisiert sales mit v.CompareSales(new(0,Valley.Village,v…
        var deal=sales.Options.First(d=>d.CounterSale!=null);  // ↳ Initialisiert deal mit sales.Options.First(d=>d.CounterSale!=null…
        Accept(v.TakeSale(deal));  // ↳ Prüft den Erfolg von v.TakeSale(deal)
        Check(!v.TakeSale(deal).Ok&&v.F.Money==18.50m,"vorzeitige Zahlung");  // ↳ Prüft „vorzeitige Zahlung“
        v.Advance(.3);v=Reload(v);Drain(v);  // ↳ Rückt die Simulation um .3 vor
        Check(v.F.Money==18.50m+deal.Value&&v.Stock==0&&v.CheckLesson()&&v.Lesson==null,"Verkauf oder Lernweg");  // ↳ Prüft „Verkauf oder Lernweg“
        Check(Reload(v).F.Money==v.F.Money,"Umsatz nach Laden");  // ↳ Prüft „Umsatz nach Laden“
        Console.WriteLine($"OK MORGEN Weg · 32,00 € → 18,50 € → {Euro.Show(v.F.Money)}, Erbse nach {days} Nächten, alternativ eigene Saat, Einzelzahlung");  // ↳ Gibt $"OK MORGEN Weg · 32,00 € → 18… aus
    }  // ↳ Ende von Market
    public static void Run(){  // ↳ Definiert die Aktion Run
        SharedBeds();  // ↳ Prüft die Belegung vor, während und nach der Pflegeplanung.
        DrawnWater();  // ↳ Das Gießwerkzeug unabhängig von gespeicherten Zonen prüfen.
        ResumeWater();  // ↳ Auswahl bei laufendem Auftrag und nach Abbruch mit einem Restschritt prüfen.
        ExactWater();StaleRound();Preferences();Market();  // ↳ Ruft ExactWater auf
    }  // ↳ Ende von Run
}  // ↳ Ende von MorningTests
