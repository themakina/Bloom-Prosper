using Bloom;  // ↳ Nutzt Ergebnisse und Euro des Kerns.
using System.Text.Json;  // ↳ Prüft, welche Felder der Komposter in den Spielstand schreibt.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-048.05 · Reifen Kompost direkt in die Schubkarre sieben. Ein reifer Ansatz liefert 4 kg Feinanteil und 1 kg Holz.
// Der Feinanteil fällt in die Karre, bis ihre Zuladung von 65 kg erreicht ist. Siebrest und Holz bleiben außerhalb der Karre
// nachweisbar, das Holz kommt in die nächste Rotte und lockert sie. Die Probe spielt Kauf, Siebgänge bis zur vollen Karre,
// Leeren, Siebrest, Speicherstand und Gegenproben mit verfälschten Mengen über die gewöhnlichen Befehle des Kerns.
// BP-048.03 · Futterreste in der Wurmkiste prüfen. Bei gleicher Wurmzahl wächst der Rückstand unter täglicher Überfütterung,
// die Kiste wird nass, Karton senkt die Feuchte, und in der Futterpause gehen die Reste mit messbarem Humuszuwachs zurück.
public static class CompostKitTests  // ↳ Bündelt die Proben für Sieb und Wurmkiste.
{  // ↳ Beginn von CompostKitTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Kompostecke · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Yes(r);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<6000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Corrupt(Valley v,Action<Valley> damage,string what)  // ↳ Ein verfälschter Spielstand muss abgelehnt werden.
    {  // ↳ Beginn von Corrupt
        var w=Reload(v);damage(w);  // ↳ Verändert eine geladene Kopie.
        try{ValleyStore.Encode(w);}catch(InvalidDataException){return;}  // ↳ Die Regeln des Spielstands lehnen die Kopie ab.
        throw new InvalidOperationException("Kompostecke · verfälschter Spielstand angenommen · "+what);  // ↳ Sonst ist die Bilanz nicht geschützt.
    }  // ↳ Ende von Corrupt
    static string Count(int n,string one,string many)=>$"{n} {(n==1?one:many)}";  // ↳ Einzahl und Mehrzahl in der Ergebniszeile
    static void Night(Valley v)=>Yes(v.Finish());  // ↳ Schließt den Tag ab, Mitternacht mit Komposter und Würmern.
    // Legt n Beeren an und wartet, bis sie abgelaufen und in der Sammelbox des Komposters sind.
    static void Residues(Valley v,int n)  // ↳ Echte Pflanzenreste statt gesetzter Zähler
    {  // ↳ Beginn von Residues
        int before=v.Bin!.Waiting;  // ↳ Inhalt der Sammelbox vorher
        FarmFixtures.Stock(v,"berry",n);  // ↳ Beeren mit vollständiger Chargenbuchung
        for(int d=0;d<=Valley.ShelfLife("berry")&&v.Bin.Waiting<before+n;d++)Night(v);  // ↳ Nach Ablauf holt die Mitternacht sie in die Box.
        Check(v.Bin.Waiting==before+n,"Reste in der Sammelbox");  // ↳ Alle Beeren sind angekommen.
    }  // ↳ Ende von Residues
    // Setzt einen Ansatz an und lässt ihn bis zur Reife liegen.
    static void Batch(Valley v)  // ↳ Mischen über den gewöhnlichen Befehl
    {  // ↳ Beginn von Batch
        Work(v,v.BinWork());  // ↳ Holt bei Bedarf Wasser und mischt vier Reste.
        Check(v.Bin!.Running,"Ansatz läuft");  // ↳ Der Ansatz hat begonnen.
        for(int d=0;d<12&&!v.Bin.Ready;d++)Night(v);  // ↳ Reift über Nacht
        Check(v.Bin.Ready,"Ansatz reif");  // ↳ Spätestens nach zwölf Nächten
    }  // ↳ Ende von Batch
    static Valley Farm()  // ↳ Starthof mit Kasse für Komposter, Sieb, Karre und Wurmkiste
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Gleicher Hof wie die übrigen Kompostproben
        Yes(v.SetDryRule(0));  // ↳ Trockenperioden lassen den Brunnen sonst zufällig leer laufen.
        return v;  // ↳ Hof ohne Komposter
    }  // ↳ Ende von Farm

    public static void Run()  // ↳ Führt beide Proben aus.
    {  // ↳ Beginn von Run
        Sieve();  // ↳ BP-048.05
        Worms();  // ↳ BP-048.03
    }  // ↳ Ende von Run

    static void Sieve()  // ↳ Sieb über der Schubkarre
    {  // ↳ Beginn von Sieve
        var spec=Valley.Composting;  // ↳ Feinanteil und Holz eines reifen Ansatzes aus dem Katalog
        Check(spec.Fines==4000&&spec.Wood==1000&&Valley.CartLimit==65000,"Katalogwerte 4 kg, 1 kg und 65 kg");  // ↳ Die Probe nutzt die Werte des Registers.
        // Registerbeispiel: drei Kilogramm freie Zuladung, vier Kilogramm Feinanteil, ein Kilogramm Holz.
        var cut=Valley.Sift(3000,4000,1000);  // ↳ Der Siebgang ohne Seiteneffekte
        Check(cut==new SieveResult(3000,1000,1000)&&cut.Outside==2000,"Registerbeispiel zwei Kilogramm außerhalb der Karre");  // ↳ 3 kg in der Karre, 1 kg Siebrest und 1 kg Holz
        Check(Valley.Sift(65000,4000,1000)==new SieveResult(4000,0,1000)&&Valley.Sift(0,4000,1000)==new SieveResult(0,4000,1000),"Leere und volle Karre");  // ↳ Grenzen des Auffangraums
        // Bestandsschutz: Ohne Sieb bleibt der Komposter unverändert und schreibt keine neuen Felder.
        var old=Farm();Yes(old.InstallBin());Residues(old,4);Batch(old);  // ↳ Gewöhnlicher Ansatz ohne Sieb
        int stock=old.F.Items["compost"];Check(!old.CartWork().Ok,"Siebgang ohne Sieb");  // ↳ Ohne Sieb kein Siebgang über der Karre
        Work(old,old.BinWork());old=Reload(old);  // ↳ Gewöhnliches Sieben
        Check(old.Bin is {Made:1,Sieved:0,Cart:0,Wood:0}&&old.F.Items["compost"]==stock+1,"Gewöhnliches Sieben bleibt eine Gabe");  // ↳ Unverändertes Ergebnis
        string plain=JsonSerializer.Serialize(old.Bin,Data.Json);  // ↳ Feldnamen des Komposters im Spielstand
        Check(!plain.Contains("\"sieve\"")&&!plain.Contains("\"cart\"")&&!plain.Contains("\"worms\"")&&!plain.Contains("\"structure\""),"Alter Spielstand ohne neue Felder");  // ↳ Alte Stände bleiben bytegleich.
        // Kauf des Siebs.
        var v=Farm();Check(!v.BuySieve().Ok,"Sieb ohne Komposter");Yes(v.InstallBin());  // ↳ Das Sieb gehört zur Kompostecke.
        decimal money=v.F.Money;Yes(v.BuySieve());  // ↳ Kauf über den gemeinsamen Buchungsweg
        Check(v.F.Money==money-Valley.Sieving.Price&&v.Bin!.Sieve&&!v.BuySieve().Ok,"Ein Sieb zum Katalogpreis");  // ↳ Einmalige Kosten
        Residues(v,16);Batch(v);  // ↳ Vier Ansätze in der Box, der erste ist reif.
        Check(v.CartWork().Message.Contains("Schubkarre"),"Siebgang ohne Schubkarre");  // ↳ Ohne Karre kein Auffangraum
        Yes(v.BuyBarrow());v=Reload(v);  // ↳ Die Karre kommt dazu.
        // Erster Siebgang über der Karre: 4 kg in die Karre, 1 kg Holz zurück, keine Gabe im Vorrat.
        stock=v.F.Items["compost"];Work(v,v.CartWork());v=Reload(v);  // ↳ Siebt am Komposter
        Check(v.Bin is {Cart:4000,Rest:0,Wood:1000,Sieved:1,Made:1,Running:false}&&v.F.Items["compost"]==stock,"Erster Siebgang in die Karre");  // ↳ Masse in der Karre, Holz am Komposter
        Check(!v.CartWork().Ok&&v.CartFree==61000,"Kein zweiter Siebgang ohne reifen Ansatz");  // ↳ Der nächste Ansatz fehlt noch.
        // Das Holz kommt in die nächste Rotte und lockert sie.
        Work(v,v.BinWork());  // ↳ Mischt den nächsten Ansatz
        Check(v.Bin is {Structure:1000,Mixed:1000,Wood:0},"Holz in der nächsten Rotte");  // ↳ Alles Holz ist eingemischt.
        int season=v.F.Season;Night(v);  // ↳ Erste Nacht des gelockerten Ansatzes
        Check(v.Bin!.Nights[0]==Math.Min(3,Valley.CompostRate(season)+1),"Holz beschleunigt die Reife");  // ↳ Ein Reifepunkt mehr, höchstens drei
        for(int d=0;d<12&&!v.Bin.Ready;d++)Night(v);  // ↳ Reift fertig
        // Leeren in den Vorrat: ganze Gaben, ein Rest unter einer Gabe bleibt in der Karre.
        Yes(v.TipCart());v=Reload(v);  // ↳ Vier Kilogramm ergeben genau eine Gabe.
        Check(v.Bin is {Cart:0,Tipped:1}&&v.F.Items["compost"]==stock+1&&!v.TipCart().Ok,"Karre geleert");  // ↳ Eine Gabe im Vorrat
        // Weitere Ansätze ohne Leeren, bis die Karre voll ist.
        int batches=1,outside=0;  // ↳ Zählt die Siebgänge dieser Füllung
        while(true){  // ↳ Siebt, bis der Auffangraum nicht mehr reicht.
            if(!v.Bin!.Ready){if(v.Bin.Waiting<spec.Portions)Residues(v,16-v.Bin.Waiting);Batch(v);}  // ↳ Neue Reste und neuer Ansatz bei Bedarf
            int free=v.CartFree,rest=v.Bin.Rest,wood=v.Bin.Wood;  // ↳ Zustand vor dem Siebgang
            Work(v,v.CartWork());batches++;  // ↳ Siebt den reifen Ansatz
            var expect=Valley.Sift(free,rest+spec.Fines,spec.Wood);  // ↳ Erwartete Aufteilung
            Check(v.Bin.Cart==Valley.CartLimit-free+expect.Cart&&v.Bin.Rest==expect.Rest&&v.Bin.Wood==wood+expect.Wood,$"Siebgang {batches}");  // ↳ Karre, Siebrest und Holz
            if(expect.Rest>0){outside=v.Bin.Rest+v.Bin.Wood;break;}  // ↳ Die Karre ist voll.
            Check(batches<40,"Karre wird nie voll");  // ↳ Begrenzt die Schleife
        }  // ↳ Ende der Füllung
        v=Reload(v);  // ↳ Volle Karre im Spielstand
        Check(v.Bin!.Cart==Valley.CartLimit&&v.CartFree==0&&v.CartWork().Message.Contains("voll")&&!v.RemoveBin().Ok,"Volle Karre");  // ↳ Kein Siebgang und kein Rückbau mit voller Karre
        Check(outside==v.Bin.Rest+v.Bin.Wood&&outside>v.Bin.Wood&&(long)v.Bin.Sieved*spec.Fines==(long)v.Bin.Cart+v.Bin.Rest+(long)v.Bin.Tipped*spec.Fines,"Masse außerhalb der Karre nachweisbar");  // ↳ Feinanteil vollständig verbucht
        // Gegenproben mit verfälschten Mengen.
        Corrupt(v,w=>w.Bin!.Cart-=100,"100 g aus der Karre verschwunden");  // ↳ Feinanteil fehlt
        Corrupt(v,w=>w.Bin!.Wood+=1000,"zusätzliches Holz");  // ↳ Holz aus dem Nichts
        Corrupt(v,w=>w.Bin!.Rest+=spec.Fines,"Siebrest größer als ein Ansatz");  // ↳ Siebrest über der Grenze
        Corrupt(v,w=>w.Bin!.Sieve=false,"Siebgänge ohne Sieb");  // ↳ Kein Sieb, aber Siebgänge
        Corrupt(v,w=>w.Bin!.Tipped++,"Gabe ohne Feinanteil");  // ↳ Gabe aus der Karre ohne Kompost
        // Leeren und Siebrest nachholen.
        stock=v.F.Items["compost"];int whole=v.Bin.Cart/spec.Fines,left=v.Bin.Cart%spec.Fines;  // ↳ Erwartete Gaben und Rest
        Yes(v.TipCart());  // ↳ Ganze Gaben in den Vorrat
        Check(v.F.Items["compost"]==stock+whole&&v.Bin.Cart==left,"Volle Karre geleert");  // ↳ Rest bleibt in der Karre
        int siebrest=v.Bin.Rest;Check(!v.Bin.Ready&&siebrest>0,"Siebrest ohne reifen Ansatz");  // ↳ Siebrest wartet am Komposter
        Work(v,v.CartWork());v=Reload(v);  // ↳ Siebrest in die Karre schaufeln
        Check(v.Bin!.Rest==0&&v.Bin.Cart==left+siebrest,"Siebrest in der Karre");  // ↳ Nichts geht verloren
        Console.WriteLine($"OK KOMPOSTSIEB · Registerbeispiel 3 kg in der Karre, 1 kg Siebrest und 1 kg Holz außerhalb · {batches} Siebgänge bis zur vollen Karre mit 65 kg, " +  // ↳ Meldet Ergebnis und Anzahl
            $"{Valley.Kg(outside)} außerhalb nachweisbar · Holz lockert die nächste Rotte · Leeren in ganze Gaben · Siebrest nachgeholt · gewöhnliches Sieben unverändert · 5 Gegenproben abgelehnt");  // ↳ Zusammenfassung der Prüfung
    }  // ↳ Ende von Sieve

    static void Worms()  // ↳ Wurmkiste am Komposter
    {  // ↳ Beginn von Worms
        var spec=Valley.Worming;  // ↳ Besatz, Ration und Humusanteil aus dem Katalog
        var v=Farm();Check(!v.BuyWorms().Ok,"Wurmkiste ohne Komposter");Yes(v.InstallBin());  // ↳ Futter kommt aus der Sammelbox.
        Check(!v.WormWork(Valley.WormFeedJob).Ok,"Füttern ohne Wurmkiste");  // ↳ Ohne Kiste keine Arbeit
        Residues(v,16);int recovered=v.Bin!.Recovered;  // ↳ Reste vor dem Besatz, damit nur die Würmer zählen
        decimal money=v.F.Money;Yes(v.BuyWorms());v=Reload(v);  // ↳ Kauf über den gemeinsamen Buchungsweg
        var w=v.Worms!;  // ↳ Die neue Kiste
        Check(v.F.Money==money-spec.Price&&w.Worms==spec.Worms&&w.Wet==Valley.WormStart&&w.Rest==0&&!v.BuyWorms().Ok,"Wurmkiste mit Besatz");  // ↳ Einmalige Kosten und gute Feuchte
        Check(!v.WormWork(Valley.WormHarvestJob).Ok&&!v.WormWork(Valley.WormLayerJob).Ok,"Keine Ernte und kein Karton ohne Anlass");  // ↳ Kein Humus und nicht nass
        // Tägliche Überfütterung: jeden Tag mehr Futter als die Tagesration.
        int ration,feed,last=0,days=0;  // ↳ Ration und Futter je Tag, Rückstand am Vortag, Zahl der Tage
        while(v.Worms!.Wet<86){  // ↳ Bis die Kiste sehr feucht ist
            ration=Valley.WormRation(v.Worms,v.F.Season);feed=ration/spec.Residue+1;  // ↳ Ration der aktuellen Jahreszeit
            for(int i=0;i<feed;i++){  // ↳ Mehr als die Ration nachfüllen
                int before=v.Worms.Rest,wet=v.Worms.Wet;  // ↳ Inhalt vor dem Nachfüllen
                Work(v,v.WormWork(Valley.WormFeedJob));  // ↳ Kontrolle und Nachfüllen über den Auftrag am Komposter
                var seen=v.Worms.Checks[^1];  // ↳ Die gespeicherte Kontrolle
                Check(seen.Day==v.F.Day&&seen.Rest==before&&seen.Wet==wet&&seen.K=="berry"&&v.Worms.Rest==before+spec.Residue,"Kontrolle vor dem Nachfüllen");  // ↳ Rest und Feuchte vor dem Nachfüllen festgehalten
            }  // ↳ Ende des Nachfüllens
            Check(v.Bin!.Waiting>=feed,"Genug Reste in der Sammelbox");  // ↳ Nachschub würde weitere Nächte kosten.
            int eat=Math.Min(v.Worms.Rest,ration*Valley.WormPace(v.Worms.Wet)/100),eaten=v.Worms.Eaten;  // ↳ Erwartete Nacht
            Night(v);days++;  // ↳ Eine Nacht in der Kiste
            Check(v.Worms.Eaten==eaten+eat&&v.Worms.Worms==spec.Worms,"Nacht unter Überfütterung");  // ↳ Höchstens die Ration, Wurmzahl gleich
            Check(v.Worms.Rest>last,$"Rückstand wächst an Tag {days}");  // ↳ Der Rückstand wächst täglich.
            last=v.Worms.Rest;Check(days<40,"Kiste wird nie nass");  // ↳ Begrenzt die Schleife
        }  // ↳ Ende der Überfütterung
        v=Reload(v);  // ↳ Nasse Kiste im Spielstand
        // Trockenes Material einschichten, bis die Feuchte wieder gut ist.
        int layers=0;  // ↳ Zählt die Lagen Karton
        while(v.Worms!.Wet>=86){int wet=v.Worms.Wet;Work(v,v.WormWork(Valley.WormLayerJob));layers++;Check(v.Worms.Wet==wet-Valley.WormDry,"Karton senkt die Feuchte");}  // ↳ Eine Lage je Auftrag
        Check(Valley.WormPace(v.Worms.Wet)==100,"Feuchte wieder gut");  // ↳ Würmer arbeiten wieder voll
        // Futterpause: bei geeigneter Feuchte gehen die Reste zurück und der Humus wächst.
        int humus=v.Worms.Humus,pause=0,start=v.Worms.Rest;last=start;  // ↳ Zustand zu Beginn der Pause
        while(v.Worms.Rest>0){  // ↳ Bis alle Reste verarbeitet sind
            if(v.Worms.Wet>=86){Work(v,v.WormWork(Valley.WormLayerJob));layers++;}  // ↳ Feuchte wieder senken, wenn Reste gären
            Check(Valley.WormPace(v.Worms.Wet)==100,"Geeignete Feuchte in der Pause");  // ↳ Die Würmer arbeiten mit voller Ration.
            int h=v.Worms.Humus;Night(v);pause++;  // ↳ Eine Nacht ohne Futter
            Check(v.Worms.Rest<last&&v.Worms.Humus>h&&v.Worms.Worms==spec.Worms,$"Pause Nacht {pause}");  // ↳ Rückstand sinkt, Humus wächst
            last=v.Worms.Rest;Check(pause<40,"Reste gehen nie zurück");  // ↳ Begrenzt die Schleife
        }  // ↳ Ende der Pause
        v=Reload(v);  // ↳ Leere Kiste im Spielstand
        Check(v.Worms!.Humus>humus&&v.Worms.Humus==(int)((long)v.Worms.Eaten*spec.Humus/100),"Messbarer Humuszuwachs");  // ↳ Vierzig Prozent des Gefressenen
        // Bis zur ersten ganzen Gabe mit gewöhnlicher Fütterung weiterarbeiten.
        for(int d=0;v.Worms.Humus<spec.Portion;d++){  // ↳ Füttert einen Rest je Tag
            Check(d<20&&v.Bin!.Waiting>0,"Humus reicht nie für eine Gabe");  // ↳ Begrenzt die Schleife
            if(v.Worms.Wet>=86)Work(v,v.WormWork(Valley.WormLayerJob));  // ↳ Feuchte gut halten
            Work(v,v.WormWork(Valley.WormFeedJob));Night(v);  // ↳ Ein Rest und eine Nacht
        }  // ↳ Ende der Fütterung
        v=Reload(v);  // ↳ Erntereife Kiste im Spielstand
        // Wurmhumus ernten: ganze Gaben in den Kompostvorrat.
        int stock=v.F.Items["compost"],gaben=v.Worms!.Humus/spec.Portion;Check(gaben>=1,"Eine Gabe Wurmhumus");  // ↳ Genug für mindestens eine Gabe
        Check(!v.RemoveBin().Ok,"Kein Rückbau vor der Humusernte");  // ↳ Erntereifer Humus geht nicht verloren.
        Work(v,v.WormWork(Valley.WormHarvestJob));v=Reload(v);  // ↳ Sieben am Komposter
        Check(v.F.Items["compost"]==stock+gaben&&v.Worms!.Harvested==gaben&&v.Worms.Humus<spec.Portion,"Wurmhumus geerntet");  // ↳ Ganze Gaben im Vorrat
        Check(v.Bin!.Recovered>=recovered&&v.Bin.Recovered==v.Bin.Waiting+(v.Bin.Made+(v.Bin.Running?1:0))*Valley.Composting.Portions+v.Worms!.Fed,"Restebilanz mit Würmern");  // ↳ Jeder Rest ist verbucht.
        // Gegenproben mit verfälschten Zählern.
        Corrupt(v,x=>x.Worms!.Eaten=x.Worms.Fed*spec.Residue+1,"mehr gefressen als gefüttert");  // ↳ Negativer Rückstand
        Corrupt(v,x=>x.Worms!.Worms--,"andere Wurmzahl");  // ↳ Die Wurmzahl bleibt gleich.
        Corrupt(v,x=>x.Worms!.Fed++,"Futter ohne Rest aus der Sammelbox");  // ↳ Restebilanz verletzt
        Corrupt(v,x=>x.Worms!.Harvested++,"Ernte ohne Humus");  // ↳ Mehr geerntet als entstanden
        Corrupt(v,x=>x.Worms!.Wet=99,"Feuchte außerhalb der Grenzen");  // ↳ Unmögliche Feuchte
        Corrupt(v,x=>x.Worms!.Checks[0]=x.Worms.Checks[0] with{Origin=0},"Kontrolle ohne Herkunft");  // ↳ Herkunft des Futters fehlt
        Console.WriteLine($"OK WURMKISTE · {spec.Worms} Würmer gleichbleibend · {days} Tage Überfütterung mit täglich wachsendem Rückstand bis {Valley.WetWord(86)} · " +  // ↳ Meldet die Überfütterung
            $"{Count(layers,"Lage","Lagen")} Karton · {Count(pause,"Nacht","Nächte")} Futterpause mit sinkendem Rückstand von {Valley.Kg(start)} auf 0 und wachsendem Humus · {Count(gaben,"Gabe","Gaben")} Wurmhumus im Vorrat · " +  // ↳ Meldet Pause und Ernte
            "Kontrolle vor jedem Nachfüllen gespeichert · 6 Gegenproben abgelehnt");  // ↳ Zusammenfassung der Prüfung
    }  // ↳ Ende von Worms
}  // ↳ Ende von CompostKitTests
