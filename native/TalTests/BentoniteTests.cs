using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-040.07 · Bentonit auf sandigen Teilflächen. Geprüft werden ein Beet über einer Bodengrenze (links Sand, rechts Lehm),
// die Sperrgründe (Mitte auf Lehm, reiner Lehm, Naturregel „Mikroklima“ aus, zweite Gabe, veraltetes Angebot), die Gabe
// nur auf die Sandfelder der geteilten Fläche mit Buchung, die Verdunstung behandelter und unbehandelter Felder im
// Vergleich mit einem gleichen Hof ohne Gabe, die Feuchte nach gleicher Wassergabe über mehrere Nächte, Laden und
// verfälschte Speicherteile. Der Hof entsteht aus Seed 263 oder dem ersten Seed mit einer solchen Grenze auf eigenem Land.
public static class BentoniteTests  // ↳ Bündelt die Proben des Bentonits.
{  // ↳ Beginn von BentoniteTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Bentonit · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<40000,"Auftrag endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Ein Beet über einer Bodengrenze: Eine Hälfte liegt auf Sand, die andere auf Lehm. Gesucht wird auf dem eigenen Land
        // ab Seed 263, nebeneinander oder untereinander, bis ein solches Beet angelegt werden kann.
        Valley v=null!;Site? bed=null;bool across=false;uint seed=0;  // ↳ Hof, Beet und Lage der Grenze.
        foreach(uint s in new uint[]{263}.Concat(Enumerable.Range(1,80).Select(i=>(uint)i))){  // ↳ Erst der übliche Prüfhof.
            v=Valley.Create(s);v.F.Money=500;seed=s;  // ↳ Hof mit Geld für Beet, Saat und Bentonit.
            for(int x=-12;x<11&&bed==null;x++)for(int z=-12;z<11&&bed==null;z++)foreach(bool h in new[]{false,true}){  // ↳ Eigenes Land, beide Lagen.
                Cell a=new(x,z),b2=h?a.Offset(1,0):a.Offset(0,1),c=h?a.Offset(0,1):a.Offset(1,0),d=a.Offset(1,1);  // ↳ Sandhälfte a, b2 und Lehmhälfte c, d.
                if(bed!=null||v.SoilAt(a)!=SoilKind.Sand||v.SoilAt(b2)!=SoilKind.Sand||v.SoilAt(c)!=SoilKind.Lehm||v.SoilAt(d)!=SoilKind.Lehm)continue;  // ↳ Grenze zwischen Sand und Lehm.
                if(!v.Order("hoe",a).Ok)continue;  // ↳ Platz frei und erreichbar.
                Work(v,Result.Yes(""));bed=v.S.Sites.Single(t=>t.Kind=="bed"&&t.At==a);across=h;  // ↳ Legt das Beet an.
            }  // ↳ Ende der Felder
            if(bed!=null)break;  // ↳ Gefunden.
        }  // ↳ Ende der Höfe
        Check(bed!=null,"Beet über einer Grenze von Sand und Lehm");  // ↳ Ein Hof mit solcher Stelle.
        var cells=bed!.Cells().ToHashSet();var at=bed.At;  // ↳ Felder des Beets.
        Cell sand1=at,sand2=across?at.Offset(1,0):at.Offset(0,1),loam1=across?at.Offset(0,1):at.Offset(1,0),loam2=at.Offset(1,1);  // ↳ Die vier Felder.
        Check(cells.SetEquals([sand1,sand2,loam1,loam2]),"Beet mit vier Feldern");  // ↳ Zwei Sand, zwei Lehm.

        // Ohne Teilung liegt die Mitte auf Lehm: Das Mittel wäre im Beet wirkungslos.
        var whole=v.BentoniteOffer(bed.Id);  // ↳ Angebot für das ganze Beet.
        Check(!whole.Ok&&whole.Reason=="Die Mitte dieser Fläche liegt auf Lehm. Teile das Beet, damit der Sandstreifen eine eigene Teilfläche bekommt.",whole.Reason);  // ↳ Hinweis auf die Teilung.
        Check(v.SplitBed(bed.Id,across,1).Ok,"Teilung an der Bodengrenze");  // ↳ Sandspalte und Lehmspalte getrennt.
        var sandPlot=v.By(bed.Id)!;var loamPlot=v.S.Sites.Single(s=>s.Kind=="bed"&&s.Id!=bed.Id&&s.BedNumber==bed.Id);  // ↳ Beide Teilflächen.
        Check(sandPlot.Cells().ToHashSet().SetEquals([sand1,sand2])&&loamPlot.Cells().ToHashSet().SetEquals([loam1,loam2]),"Teilflächen nach Boden");  // ↳ Grenze wie die Bodenarten.
        var loamOffer=v.BentoniteOffer(loamPlot.Id);  // ↳ Angebot für den Lehm.
        Check(!loamOffer.Ok&&loamOffer.Reason=="Diese Fläche liegt auf Lehm. Bentonit gehört nur auf Sand.",loamOffer.Reason);  // ↳ Kein Sand, keine Gabe.
        var off=v.BentoniteOffer(sandPlot.Id);  // ↳ Naturregel „Mikroklima“ ist im Standard aus.
        Check(v.Nature.Climate==0&&!off.Ok&&off.Cells==2&&off.Reason=="Die Naturregel „Mikroklima“ ist aus. Bentonit hätte im Beet keine Wirkung.",off.Reason);  // ↳ Wie die Drainage bei Dauerregen „Aus“.
        v.SetNature(v.Nature with{Climate=2});  // ↳ Mikroklima „Mittel“: Verdunstung zählt im Beet.
        var plots=v.SoilPlots();  // ↳ Vergleichsliste.
        Check(plots[0].Id==sandPlot.Id&&plots[0] is {Centre:SoilKind.Sand,Area:2,Sand:2,Treated:0,Soil:"Sand"}&&  // ↳ Offener Sand zuerst.
            plots.Single(p=>p.Id==loamPlot.Id) is {Centre:SoilKind.Lehm,Sand:0,Soil:"Lehm"},"Vergleichsliste");  // ↳ Lehm ohne Sand.
        var seedBuy=v.Buy("potato",2);Check(seedBuy.Ok,"Kartoffelsaat · "+seedBuy.Message);  // ↳ Saatkartoffeln für beide Teilflächen.
        Work(v,v.Order("sow",sandPlot.At,"potato"));Work(v,v.Order("sow",loamPlot.At,"potato"));  // ↳ Gleiche lange Kultur auf beiden Teilflächen.
        var w=Reload(v);  // ↳ Gleicher Hof ohne Gabe als Kontrolle.

        // Gabe: zwei Sandfelder, ein Kilo, 1,20 €. Der Lehm bleibt unberührt.
        var offer=v.BentoniteOffer(sandPlot.Id);decimal cash=v.F.Money;  // ↳ Angebot und Kasse davor.
        Check(offer is {Ok:true,Cells:2,Kilos:1m,Cost:1.20m}&&w.BentoniteOffer(sandPlot.Id) is {Ok:true,Cells:2,Cost:1.20m},"Angebot 1 kg für 1,20 €");  // ↳ Halbes Kilo je Quadratmeter.
        var spread=v.SpreadBentonite(offer);  // ↳ Bucht und verteilt.
        Check(spread.Ok&&spread.Message.Contains("2 m² Sand")&&v.F.Money==cash-1.20m&&v.F.Log.Expense["Bentonit"]==1.20m,spread.Message);  // ↳ Buchung über das Hauptbuch.
        Check(v.Bentonite is {Paid:1.20m} b&&b.Cells.SequenceEqual(new[]{sand1.Index,sand2.Index}.Order())&&b.Since==v.F.Day&&  // ↳ Nur die Sandfelder.
            v.Clay(sand1)&&v.Clay(sand2)&&!v.Clay(loam1)&&!v.Clay(loam2),"Bentonit nur im Sand");  // ↳ Lehm unbehandelt.
        Check(v.SpreadBentonite(offer).Message=="Der Hof oder die Kasse haben sich geändert. Prüfe die Gabe erneut.","Kein zweites Buchen desselben Angebots");  // ↳ Veraltetes Angebot.
        Check(v.BentoniteOffer(sandPlot.Id).Reason=="Der Sand dieser Fläche hat schon Bentonit.","Keine zweite Gabe");  // ↳ Einmal je Feld.

        // Verdunstung: behandelter Sand um den Faktor 1,20/1,33 geringer als auf dem gleichen Hof ohne Gabe, Lehm gleich.
        float ev=v.Climate.At(sand1).Evaporation,control=w.Climate.At(sand1).Evaporation;  // ↳ Mit und ohne Bentonit.
        Check(control>0&&control<28&&Math.Abs(ev*1.33f-control*BentoniteSoil.SandFactor)<.001f,$"Verdunstung Sand {ev:0.00} statt {control:0.00}");  // ↳ Genau der Faktor.
        Check(v.Climate.At(loam1).Evaporation==w.Climate.At(loam1).Evaporation&&v.Climate.At(loam2)==w.Climate.At(loam2),"Lehm unverändert");  // ↳ Alle Werte gleich.
        Check(v.Climate.At(sand1).SoilName=="Sand mit Bentonit"&&w.Climate.At(sand1).SoilName=="Sand"&&v.ClimateAt(sandPlot).SoilName=="Sand mit Bentonit","Bodenname");  // ↳ Inspektor und Beet.
        Check(v.Climate.DryingReasons(sand1).Contains("Sand mit Bentonit")&&!w.Climate.DryingReasons(sand1).Contains("Sand mit Bentonit"),"Grund in der Feuchtekarte");  // ↳ Feuchtekarte nennt die Gabe.
        Check(v.SoilPlots().Single(p=>p.Id==sandPlot.Id) is {Treated:2,Soil:"Sand mit Bentonit"}&&w.SoilPlots().Single(p=>p.Id==sandPlot.Id) is {Treated:0,Soil:"Sand"},"Behandelte Fläche in der Liste");  // ↳ Mit und ohne Gabe.

        // Gleiche Wassergabe an jedem Morgen: Der behandelte Sand hält nach der Nacht mehr Wasser als derselbe Sand auf dem
        // Kontrollhof. Der Lehm daneben behält auf beiden Höfen dieselben Werte.
        int better=0,nights=0;decimal gain=0;  // ↳ Nächte mit Vorsprung und größter Vorsprung.
        for(int day=0;day<14;day++){  // ↳ Zwei Wochen.
            foreach(var x in new[]{v,w})foreach(var id in new[]{sandPlot.Id,loamPlot.Id})x.F.Find(id)!.Soil.SetMoisture(100);  // ↳ Gleiche Wassergabe.
            if(v.F.Find(sandPlot.Id)!.Ready)break;  // ↳ Reife Kartoffeln verdunsten nicht mehr.
            Check(v.Finish().Ok&&w.Finish().Ok&&v.F.Weather==w.F.Weather,"Tageswechsel");  // ↳ Gleiches Wetter auf beiden Höfen.
            decimal treated=v.F.Find(sandPlot.Id)!.Soil.ExactMoisture,untreated=w.F.Find(sandPlot.Id)!.Soil.ExactMoisture;  // ↳ Sand mit und ohne Gabe.
            Check(treated>=untreated,$"Nacht {day+1}: behandelter Sand {treated} unter Kontrolle {untreated}");  // ↳ Nie schlechter.
            Check(v.F.Find(loamPlot.Id)!.Soil.ExactMoisture==w.F.Find(loamPlot.Id)!.Soil.ExactMoisture,$"Nacht {day+1}: Lehm verändert");  // ↳ Ausgangswerte bleiben.
            nights++;if(treated>untreated){better++;gain=Math.Max(gain,treated-untreated);}  // ↳ Zählt den Vorsprung.
        }  // ↳ Ende der Nächte
        Check(better>0,$"Kein Vorsprung in {nights} Nächten");  // ↳ Die Gabe wirkt.

        // Laden und verfälschte Speicherteile.
        var loaded=Reload(v);  // ↳ Speichern und Laden.
        Check(loaded.Clay(sand1)&&loaded.Clay(sand2)&&!loaded.Clay(loam1)&&loaded.Bentonite!.Paid==1.20m&&loaded.Climate.At(sand1).SoilName=="Sand mit Bentonit","Laden");  // ↳ Gabe bleibt.
        int spoiled=0;  // ↳ Gezählte Gegenproben.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Fälle, die das Laden ablehnen muss.
            ("Lehmfeld",x=>{x.S.Bentonite!.Cells.Add(loam1.Index);x.S.Bentonite.Cells.Sort();x.S.Bentonite.Paid+=BentoniteSoil.CellPrice;}),  // ↳ Bentonit nur im Sand.
            ("Doppelfeld",x=>{x.S.Bentonite!.Cells.Add(sand2.Index);x.S.Bentonite.Cells.Sort();x.S.Bentonite.Paid+=BentoniteSoil.CellPrice;}),  // ↳ Jedes Feld einmal.
            ("Betrag",x=>x.S.Bentonite!.Paid=1m),("Zukunft",x=>x.S.Bentonite!.Since=x.F.Day+1),("Leer",x=>{x.S.Bentonite!.Cells.Clear();x.S.Bentonite.Paid=0;})}){  // ↳ Betrag, Tag und Inhalt.
            var copy=FarmFixtures.Reload(v);spoil(copy);bool refused=false;  // ↳ Unabhängige Kopie verderben.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Console.WriteLine($"OK BENTONIT · Beet über Sand und Lehm auf Hof {seed} geteilt, Gabe nur auf 2 m² Sand: 1 kg für 1,20 € · Verdunstung {ev:0.0} statt {control:0.0} · "+  // ↳ Meldet das Ergebnis.
            $"{better} von {nights} Nächten feuchter, bis {gain:0.#} {(gain==1?"Punkt":"Punkte")} · Lehm unverändert · Sperren für Mitte, Lehm, Mikroklima und zweite Gabe · {spoiled} Gegenproben");  // ↳ Zählt die Fälle.
    }  // ↳ Ende von Run
}  // ↳ Ende von BentoniteTests
