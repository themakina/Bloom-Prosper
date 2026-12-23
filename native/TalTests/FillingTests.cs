using static Tal.FarmFixtures;  // ↳ Gemeinsame Hofproben für Spielstände und Lagerchargen.
using System.Text.Json;  // ↳ Prüft, dass alte Spielstände ohne neue Felder bleiben.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Abfüllen in der Einkochküche: Glasheber und Abkühlfläche (BP-070.06), Einmachtrichter und
// Topfrest (BP-070.05), Flaschenbürste und Leergut (BP-070.04). Jede Probe vergleicht mit einem
// Hof ohne Zubehör, damit das bisherige Verhalten unverändert bleibt.
public static class FillingTests  // ↳ Kernproben für das Abfüllen.
{  // ↳ Beginn von FillingTests
    static void Check(bool ok,string detail){  // ↳ Bricht die Probe mit Bezug zum Abfüllen ab.
        if(!ok)throw new InvalidOperationException("Abfüllen · "+detail);  // ↳ Nennt den verletzten Prüffall.
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Ein abgelehnter Schritt beendet die Probe mit seiner Meldung.
    static void Wait(Valley v){  // ↳ Lässt alle vorgemerkten Arbeiten zu Ende laufen.
        for(int i=0;i<4000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Begrenzte Wartezeit in kleinen Schritten.
        Check(!v.Busy,"Arbeit hängt");  // ↳ Keine Arbeit darf liegen bleiben.
    }  // ↳ Ende von Wait
    static void Bad(Valley v,Action<Valley> edit,string why){  // ↳ Ein widersprüchlicher Spielstand muss beim Speichern scheitern.
        var copy=Reload(v);edit(copy);  // ↳ Verändert nur eine geladene Kopie.
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Erwartete Ablehnung.
        throw new InvalidOperationException("Abfüllen · ungültiger Spielstand angenommen · "+why);  // ↳ Die Prüfung hat eine Lücke.
    }  // ↳ Ende von Bad
    static Valley Kitchen(){  // ↳ Startet einen Hof mit eigener Einkochküche.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Genug Geld für Zubehör, Gebinde und Kochkosten.
        Do(v.Build("kitchen",new(4,1)));return v;  // ↳ Dieselbe Küche wie in den Küchenproben.
    }  // ↳ Ende von Kitchen
    static void Nights(Valley v,int n){for(int i=0;i<n;i++)Do(v.Finish());}  // ↳ Schließt mehrere Tage ab.
    static void Cook(Valley v,int kitchen,string recipe,int grade=1){Do(v.Prepare(kitchen,recipe,grade));Wait(v);}  // ↳ Setzt einen Ansatz am Herd an.
    static int Fetch(Valley v,int kitchen,int id){Do(v.FetchJar(kitchen,id));Wait(v);return id;}  // ↳ Holt ein fertiges Glas ins Lager.

    public static void Run(){  // ↳ Führt alle Abfüllproben aus.
        Tools();  // ↳ Kauf und Buchung des Zubehörs.
        Lifter();  // ↳ BP-070.06
        Funnel();  // ↳ BP-070.05
        RestLimit();  // ↳ Vergleicht den Gewinn im fast vollen und im bereits vollen Topf mit dem tatsächlichen Ansatz.
        Bottles();  // ↳ BP-070.04
        Guard();  // ↳ Kein Geld und keine Ware aus dem Nichts.
    }  // ↳ Ende von Run

    // Zubehör wird einmal je Hof gekauft, wie Erntekorb und Angel als Ausrüstung gebucht und bleibt beim Laden erhalten.
    static void Tools(){  // ↳ Kauf des Küchenzubehörs.
        var none=Valley.Create(263);decimal start=none.F.Money;  // ↳ Hof ohne Küche.
        Check(!none.BuyKitchenTool(Valley.GlassLifter).Ok&&none.F.Money==start&&none.Packs.Tools==null,"Zubehör ohne Küche");  // ↳ Kein Kauf ohne Einkochküche.
        var v=Kitchen();var raw=ValleyStore.Encode(v);  // ↳ Hof mit Küche und ohne Zubehör.
        string plain=JsonSerializer.Serialize(v.S.Packs,Data.Json)+JsonSerializer.Serialize(v.S.Workshops,Data.Json);  // ↳ Gebinde und Küchen ohne Zubehör.
        Check(!plain.Contains("\"tools\"")&&!plain.Contains("\"bottles\"")&&!plain.Contains("\"board\"")&&!plain.Contains("\"rest\""),"alter Spielstand bleibt gleich");  // ↳ Ohne Zubehör entstehen keine neuen Felder.
        Check(!v.BuyKitchenTool("schaumloeffel").Ok&&raw.SequenceEqual(ValleyStore.Encode(v)),"unbekanntes Zubehör");  // ↳ Nur die drei festen Teile.
        decimal money=v.F.Money;  // ↳ Kasse vor dem Kauf.
        foreach(var (key,tool) in Valley.KitchenTools){  // ↳ Kauft jedes Teil einmal.
            Do(v.BuyKitchenTool(key));  // ↳ Sofortkauf in der Küche.
            money-=tool.Price;  // ↳ Erwarteter Kassenstand.
            Check(v.F.Money==money&&v.Packs.Has(key)&&v.Packs.Tools![key]==v.F.Day&&!v.BuyKitchenTool(key).Ok&&v.F.Money==money,"Einmalkauf "+tool.Name);  // ↳ Kein Doppelkauf.
            Check(v.S.Books!.Assets.Any(a=>a.Kind=="geraet"&&a.Name==tool.Name&&a.Cost==tool.Price),"Anlage "+tool.Name);  // ↳ Erscheint unter Geräte und Werkzeug.
        }  // ↳ Ende der Käufe
        Check(v.F.Log.Expense["Ausrüstung"]==7.90m+4.90m+3.40m,"Ausrüstung im Haushaltsbuch");  // ↳ Gemeinsamer Buchungsweg.
        v=Reload(v);  // ↳ Laden über das echte Speicherformat.
        Check(Valley.KitchenTools.Keys.All(v.Packs.Has),"Zubehör nach dem Laden");  // ↳ Alles bleibt vorhanden.
        var poor=Kitchen();poor.F.Money=1;  // ↳ Hof ohne genug Geld.
        Check(!poor.BuyKitchenTool(Valley.JarFunnel).Ok&&poor.F.Money==1&&poor.Packs.Tools==null,"Kauf ohne Geld");  // ↳ Kein Kauf auf Kredit.
        Bad(v,w=>w.Packs.Tools!["schaumloeffel"]=1,"unbekanntes Zubehör");  // ↳ Nur bekannte Schlüssel.
        Bad(v,w=>w.Packs.Tools![Valley.JarFunnel]=w.F.Day+1,"Kauftag in der Zukunft");  // ↳ Kauftag höchstens heute.
        Bad(v,w=>w.Packs.Tools!.Clear(),"leere Zubehörliste");  // ↳ Leer heißt fehlend.
        Console.WriteLine("OK KÜCHENZUBEHÖR · Glasheber 7,90 € · Einmachtrichter 4,90 € · Flaschenbürste 3,40 € · Einmalkauf als Ausrüstung mit Anlage · ohne Küche oder Geld kein Kauf · alte Spielstände ohne neue Felder");  // ↳ Nachweiszeile.
    }  // ↳ Ende von Tools

    // BP-070.06: Der Glasheber setzt fertige Gläser vom vollen Herd auf die Abkühlfläche. Gläser im Wasserbad bleiben, bei voller Fläche bleibt der Herd belegt.
    static void Lifter(){  // ↳ Gläser in Etappen entnehmen.
        var v=Kitchen();int a=v.S.Workshops.Single().Id;  // ↳ Hof mit einer Küche.
        var g=Valley.Content.Goods["jam"];  // ↳ Konfitüre braucht mehrere Nächte im Wasserbad.
        Check(g.Nights>=2,"Rezeptdauer");  // ↳ Sonst ließe sich eine Verkürzung nicht erkennen.
        Stock(v,g.Input,g.Count*4,1);  // ↳ Beeren für vier Ansätze in den ersten Tagen.
        Cook(v,a,"jam");Cook(v,a,"jam");Cook(v,a,"jam");  // ↳ Der Herd ist voll.
        var w=v.Stove(a)!;int first=w.Batches[0];  // ↳ Das erste Glas wird zuerst fertig.
        Do(v.BuyKitchenTool(Valley.GlassLifter));  // ↳ Mit Glasheber.
        Nights(v,g.Nights-1);v=Reload(v);w=v.Stove(a)!;  // ↳ Das erste Glas ist noch im Wasserbad.
        var hot=v.CheckCooking(a,"jam",1);  // ↳ Der Glasheber hebt kein Glas vor dem Ende der Kochzeit.
        Check(hot.Slots==0&&hot.Block=="In dieser Küche sind alle drei Plätze belegt."&&v.Pot(first)!.Left>0&&!v.Prepare(a,"jam",1).Ok&&w.Board==null,"Erhitzung nicht verkürzt");  // ↳ Wasserbad läuft voll durch.
        Nights(v,1);v=Reload(v);w=v.Stove(a)!;  // ↳ Jetzt ist das erste Glas fertig.
        int readyDay=w.Ready[first];  // ↳ Tag der Fertigstellung.
        var plain=Reload(v);plain.Packs.Tools=null;  // ↳ Derselbe Hof ohne Glasheber.
        Check(plain.CheckCooking(a,"jam",1) is {Slots:0,Block:"In dieser Küche sind alle drei Plätze belegt."}&&!plain.Prepare(a,"jam",1).Ok,"ohne Glasheber wie bisher");  // ↳ Bestandsschutz.
        var full=Reload(v);Stock(full,"radish",full.Capacity-full.Stock);  // ↳ Volles Lager: Abholen geht nicht.
        Check(!full.FetchJar(a,first).Ok,"volles Lager");  // ↳ Ohne Glasheber müsste der Herd warten.
        Cook(full,a,"jam");  // ↳ Der Glasheber schafft trotzdem Platz.
        Check(full.Stove(a)!.Board!.Single()==first&&full.F.Kitchen.Count==4,"Wartezeit verkürzt");  // ↳ Der nächste Durchgang beginnt sofort.
        Check(v.CheckCooking(a,"jam",1) is {Slots:1,Block:""}&&v.CompareBatches(a,[new("jam",1)]) is {FreeSlots:1} plan&&!plan.Rows[0].NoSlot,"Glasheber schafft Platz");  // ↳ Prüfung, Kochplan und Ansatz stimmen überein.
        int next=w.Batches[1],nextLeft=v.Pot(next)!.Left;  // ↳ Das nächste Glas im Wasserbad.
        Cook(v,a,"jam");v=Reload(v);w=v.Stove(a)!;  // ↳ Setzt einen vierten Ansatz an.
        int fourth=w.Batches[^1];  // ↳ Der neue Ansatz steht hinten.
        Check(w.Board!.Single()==first&&w.Batches.Count==3&&!w.Batches.Contains(first)&&w.Ready[first]==readyDay&&v.Pot(first)!.Left==0,"Glas auf der Abkühlfläche");  // ↳ Abholtag bleibt.
        Check(v.Pot(next)!.Left==nextLeft&&v.Pot(fourth)!.Left==g.Nights&&v.F.Kitchen.Count==4,"volle Kochzeit für alle übrigen Gläser");  // ↳ Keine Verkürzung.
        Nights(v,g.Nights);v=Reload(v);w=v.Stove(a)!;  // ↳ Das zweite Glas ist fertig.
        Stock(v,g.Input,g.Count,1);  // ↳ Frische Beeren, die ersten sind inzwischen verdorben.
        Cook(v,a,"jam");v=Reload(v);w=v.Stove(a)!;  // ↳ Hebt auch das zweite Glas ab.
        Check(w.Cooled==Workshop.Cooling&&w.Batches.Count==3&&v.F.Kitchen.Count==Workshop.Slots+Workshop.Cooling,"zwei Gläser abgestellt");  // ↳ Fünf Gläser in einer Küche.
        Nights(v,g.Nights);v=Reload(v);w=v.Stove(a)!;  // ↳ Das dritte Glas ist fertig.
        var raw=ValleyStore.Encode(v);var busy=v.CheckCooking(a,"jam",1);  // ↳ Abkühlfläche voll.
        Check(busy.Slots==0&&busy.Block.Contains("Der Herd bleibt belegt")&&!v.Prepare(a,"jam",1).Ok&&raw.SequenceEqual(ValleyStore.Encode(v)),"volle Abkühlfläche");  // ↳ Herd bleibt belegt, nichts wird verbucht.
        Bad(v,x=>x.Stove(a)!.Board!.Add(x.Stove(a)!.Batches[^1]),"Glas im Wasserbad auf der Fläche");  // ↳ Nur fertige Gläser.
        Bad(v,x=>x.Stove(a)!.Board!.RemoveAt(0),"verlorenes Glas");  // ↳ Jedes Glas hat einen Platz.
        Bad(v,x=>x.Stove(a)!.Ready.Remove(first),"Glas ohne Abholtag");  // ↳ Abholtag bleibt Pflicht.
        Bad(v,x=>x.Packs.Tools!.Remove(Valley.GlassLifter),"Abkühlfläche ohne Glasheber");  // ↳ Nur mit Glasheber.
        Bad(v,x=>{var s=x.Stove(a)!;s.Board!.Add(s.Batches[0]);s.Batches.RemoveAt(0);},"dritte Fläche");  // ↳ Höchstens zwei Gläser.
        Check(!v.Dismantle(a).Ok,"Abbau mit Gläsern");  // ↳ Erst abholen.
        int lot=v.S.Lots.Count;  // ↳ Lagerchargen vor der Abholung.
        Fetch(v,a,first);v=Reload(v);w=v.Stove(a)!;  // ↳ Holt das erste Glas von der Fläche.
        Check(w.Cooled==1&&!w.Ready.ContainsKey(first)&&v.Pot(first)==null&&v.S.Lots.Count==lot+1&&v.S.Lots[^1] is {K:"jam",Day:var made}&&made==readyDay,"Abholung von der Fläche");  // ↳ Frische ab Herstellung.
        Check(v.CheckCooking(a,"jam",1).Slots==1,"Platz nach der Abholung");  // ↳ Die Fläche ist wieder frei.
        Console.WriteLine($"OK GLASHEBER · BP-070.06 · fertige Gläser vom vollen Herd auf {Workshop.Cooling} Abkühlplätze · nächster Ansatz trotz vollem Lager · Wasserbad nie verkürzt · volle Fläche lässt den Herd belegt · Abholung, Laden und fünf Prüffälle ungültiger Stände");  // ↳ Nachweiszeile.
        Spoil();  // ↳ Verderb auf der Abkühlfläche.
    }  // ↳ Ende von Lifter

    static void Spoil(){  // ↳ Gläser auf der Abkühlfläche verderben wie am Herd.
        var v=Kitchen();int a=v.S.Workshops.Single().Id;var g=Valley.Content.Goods["sauce"];  // ↳ Soße ist schnell fertig.
        Stock(v,g.Input,g.Count*4,1);Do(v.BuyKitchenTool(Valley.GlassLifter));  // ↳ Zutaten und Glasheber.
        Cook(v,a,"sauce");Cook(v,a,"sauce");Cook(v,a,"sauce");Nights(v,g.Nights);  // ↳ Herd voll, das erste Glas ist fertig.
        Cook(v,a,"sauce");  // ↳ Hebt das erste Glas ab.
        int jar=v.Stove(a)!.Board!.Single(),spoiled=v.S.Spoiled;  // ↳ Das abgestellte Glas.
        for(int i=0;i<Valley.ShelfLife("sauce")+4&&v.Stove(a)!.Board!=null;i++)Do(v.Finish());  // ↳ Wartet über die Haltbarkeit.
        v=Reload(v);  // ↳ Laden nach dem Verderb.
        Check(v.Stove(a)!.Board==null&&v.Pot(jar)==null&&!v.Stove(a)!.Ready.ContainsKey(jar)&&v.S.Spoiled>spoiled&&  // ↳ Das Glas ist verdorben und weg.
            v.F.Reports.Any(r=>r.Log.Events.Any(e=>e.Contains("Gläser verdorben")||e=="In den Küchen ist 1 Glas verdorben.")),"Verderb auf der Abkühlfläche");  // ↳ Mit Meldung, bei einem Glas in der Einzahl (BP-105.06).
    }  // ↳ Ende von Spoil

    // BP-070.05: Bei gleicher Ausgangsmenge verschüttet der passende Trichter weniger. Die Zahl voller Gläser folgt dem Restvolumen.
    static Valley Batches(bool funnel,int n,Action<Valley,int>? each=null){  // ↳ Kocht n Gläser Apfelmus mit oder ohne Trichter.
        var v=Kitchen();int a=v.S.Workshops.Single().Id;var g=Valley.Content.Goods["apfelmus"];v.F.Money=1000;  // ↳ Genug Geld für alle Ansätze.
        if(funnel)Do(v.BuyKitchenTool(Valley.JarFunnel));  // ↳ Nur der zweite Hof hat den Trichter.
        Do(v.BuyPacks("pack.weit",n+1));  // ↳ Gläser für alle Ansätze und ein Glas Reserve.
        for(int i=0;i<n;i++){  // ↳ Ein Ansatz je Tag.
            Stock(v,g.Input,g.Count,1);  // ↳ Gleiche Ausgangsmenge je Ansatz, frisch geerntet.
            Cook(v,a,"apfelmus");Nights(v,g.Nights);  // ↳ Ansetzen und fertig kochen.
            Fetch(v,a,v.Stove(a)!.Ready.Keys.Single());  // ↳ Glas ins Lager.
            each?.Invoke(v,i);  // ↳ Zwischenprüfung nach jedem Glas.
        }  // ↳ Ende der Ansätze
        return Reload(v);  // ↳ Laden nach allen Ansätzen.
    }  // ↳ Ende von Batches

    static void RestLimit(){  // ↳ Prüft die Bilanz des kleinen Sturzglases unabhängig von der am Herd verwendeten Formel.
        const string key="granatapfelgelee";  // ↳ Für 212 ml Gelee gehen mit Trichter 4 statt 21 ml verloren.
        var v=Kitchen();int id=v.S.Workshops.Single().Id;  // ↳ Eine neue Küche ohne andere Ansätze.
        Do(v.BuyKitchenTool(Valley.JarFunnel));Do(v.BuyPacks("pack.klein",2));  // ↳ Beide Füllungen brauchen ein eigenes Glas.
        Stock(v,"pomegranate",4);  // ↳ Zwei Granatäpfel gleicher Güte je Ansatz.
        var w=v.Stove(id)!;  // ↳ Die Vorschau liest die Reste der ausgewählten Küche.
        Check(Valley.RestYield(w,key,1)==(0,216,17,0,4)&&w.Rest==null,"Erste Füllung ohne vorzeitigen Topfrest");  // ↳ Der erste Aufruf erzeugt noch keinen Eintrag.
        w.Rest=[new(){K=key,Q=1,Ml=204},new(){K=key,Q=2,Ml=17}];  // ↳ Zwölf Füllungen normaler und eine Füllung höherer Güte.
        Check(Valley.RestYield(w,key,2)==(17,216,17,0,4)&&Valley.RestYield(w,"apfelgelee",1)==(0,216,17,0,4),"Güte und Rezept getrennt");  // ↳ Gleiche Gebinde dürfen die Restmengen nicht vermischen.
        Check(Valley.RestYield(w,"apfelsaft",1)==(0,0,0,0,0)&&Valley.RestYield(w,"jam",1)==(0,0,0,0,0),"Kein Trichtergewinn bei Flasche oder Rezept ohne Gebinde");  // ↳ Ungeeignete Füllungen haben keinen Topf.
        foreach(int before in new[]{204,216}){  // ↳ Der zweite Ansatz trifft auf den ersten, bereits bis zur Grenze gefüllten Rest.
            v=Reload(v);w=v.Stove(id)!;  // ↳ Vor jedem Vergleich die gespeicherten Mengen laden.
            var fill=Valley.RestYield(w,key,1);  // ↳ Das Rezept bezieht sich auf die Güte der Rohware.
            Check(fill==(before,216,before==204?12:0,before==204?5:17,4)&&fill.Added+fill.Overflow+fill.Spilled==21,"Bilanz mit "+before+" ml");  // ↳ Die 21 ml verteilen sich auf Zuwachs, Überhang und Verschütten.
            decimal cash=v.F.Money,water=v.S.Water.Total;int stock=v.F.Amount("pomegranate"),packs=v.Packs.Stored;  // ↳ Vergleichswerte ohne Buchungen aus der Vorschau.
            Do(v.Prepare(id,key,1));v=Reload(v);  // ↳ Auch ein gespeicherter Weg zum Herd darf keine vorzeitige Abfüllung auslösen.
            Check(Valley.RestOf(v.Stove(id)!,key,1)?.Ml==before&&v.F.Money==cash&&v.Packs.Stored==packs,"Vormerkung ohne Abfüllung");  // ↳ Erst die Ankunft am Herd ändert den Bestand.
            Wait(v);v=Reload(v);w=v.Stove(id)!;  // ↳ Nach dem Kochbeginn wird die echte Restmenge gespeichert.
            Check(Valley.RestOf(w,key,1)?.Ml==before+fill.Added&&Valley.RestOf(w,key,2)?.Ml==17&&w.Rest?.Count==2,"Restzuwachs nach Laden");  // ↳ Kein zweiter Topf für den Überschuss und kein Verlust anderer Güten.
            Check(v.F.Amount("pomegranate")==stock-2&&v.F.Money==cash-3.10m&&v.Packs.Stored==packs-1&&v.S.Water.Total==water+2.5m,"Je Ansatz zwei Früchte, ein Glas und einmal Spülen");  // ↳ Ein voller Topf ändert weder den Preis noch den Verbrauch des regulären Rezepts.
        }  // ↳ Ende der beiden tatsächlichen Abfüllungen.
        Console.WriteLine("OK TOPFGEWINN · Granatapfelgelee bei 204 und 216 ml · Zuwachs 12 und 0 ml · Überhang 5 und 17 ml · je 4 ml verschüttet · Güte, Verbrauch und Laden");  // ↳ Meldet erst nach dem zweiten Auftrag beide Mengenbilanzen.
    }  // ↳ Ende von RestLimit.

    static void Funnel(){  // ↳ Abfüllverluste mit Trichter begrenzen.
        const string mus="apfelmus";  // ↳ Mus im Weithalsglas mit 435 ml.
        Check(Valley.Spill(mus,false)==44&&Valley.Spill(mus,true)==9&&Valley.FunnelGain(mus)==35&&Valley.RestNeed(mus)==444,"Weithalsglas");  // ↳ Ein Zehntel gegen ein Fünfzigstel.
        Check(Valley.Spill("apfelgelee",false)==21&&Valley.Spill("apfelgelee",true)==4&&Valley.FunnelGain("apfelgelee")==17&&Valley.RestNeed("apfelgelee")==216,"Sturzglas");  // ↳ Kleines Glas mit 212 ml.
        Check(Valley.FunnelFits(mus)&&!Valley.FunnelFits("apfelsaft")&&!Valley.FunnelFits("jam"),"passender Trichter");  // ↳ Nicht für Flaschen und Rezepte ohne Gebinde.
        int a=0;const int n=13;  // ↳ 13 Füllungen ergeben mit Trichter einen vollen Topfrest.
        var g=Valley.Content.Goods[mus];  // ↳ Rezeptdaten.
        var without=Batches(false,n);a=without.S.Workshops.Single().Id;  // ↳ Hof ohne Trichter.
        Check(without.F.Amount(mus)==n&&without.Stove(a)!.Rest==null&&without.S.Water.Total==n*Valley.PotWater&&!without.PrepareRest(a,mus,1).Ok,"ohne Trichter wie bisher");  // ↳ Genau ein Glas je Ansatz.
        var with=Batches(true,n,(v,i)=>{  // ↳ Hof mit Trichter.
            var rest=Valley.RestOf(v.S.Workshops.Single(),mus,1)!;  // ↳ Rest nach jeder Füllung.
            Check(rest.Ml==Math.Min(Valley.RestNeed(mus),(i+1)*Valley.FunnelGain(mus)),"Topfrest nach Füllung "+(i+1));  // ↳ 35 ml je Füllung, höchstens ein Glas.
            if(i==n-2)Check(v.RestBlock(v.S.Workshops.Single().Id,mus,1)=="Der Topfrest reicht noch nicht für ein volles Glas.","nach zwölf Füllungen");  // ↳ 420 ml reichen nicht.
        });  // ↳ Ende der Füllungen
        Check(with.F.Amount(mus)==n&&with.F.Amount(g.Input)==0&&without.F.Amount(g.Input)==0,"gleiche Ausgangsmenge");  // ↳ Beide Höfe haben dieselbe Rohware verbraucht.
        Check(with.S.Water.Total==n*(Valley.PotWater+Valley.RinseWater),"Spülwasser");  // ↳ Der Trichter kostet Wasser.
        Check(n*Valley.Spill(mus,true)<n*Valley.Spill(mus,false),"weniger verschüttet");  // ↳ 117 ml statt 572 ml.
        Check(with.RestBlock(a,mus,1)==""&&with.RestBlock(a,mus,2)!="","Restglas bereit");  // ↳ Nur für die Güte, aus der der Rest stammt.
        decimal money=with.F.Money,process=with.F.Log.Expense.GetValueOrDefault("Verarbeitung");int used=with.Packs.Used["pack.weit"];  // ↳ Vorher.
        decimal water=with.S.Water.Total;  // ↳ Wasser vorher.
        Do(with.PrepareRest(a,mus,1));  // ↳ Restglas vormerken.
        Check(!with.IngredientHeld(g.Input,1)&&with.Player.Jobs.Any(j=>j is {Tool:"cook",Units:Valley.RestUnits}),"Restglas bindet keine Rohware");  // ↳ Keine Äpfel gesperrt.
        Wait(with);with=Reload(with);  // ↳ Ansatz am Herd.
        var w=with.Stove(a)!;var pot=with.F.Kitchen.Single();  // ↳ Das Restglas.
        Check(pot.K==mus&&pot.Q==1&&w.Rest==null&&with.F.Money==money&&with.F.Log.Expense.GetValueOrDefault("Verarbeitung")==process&&  // ↳ Keine Kochkosten.
            with.Packs.Used["pack.weit"]==used+1&&with.S.Water.Total==water+Valley.PotWater+Valley.RinseWater&&!with.Packs.Origins.ContainsKey(pot.Id),"Restglas ohne frische Ware");  // ↳ Ein Glas, Wasser, keine Sorte.
        Nights(with,g.Nights);Fetch(with,a,pot.Id);with=Reload(with);  // ↳ Fertig und abgeholt.
        Check(with.F.Amount(mus)==n+1&&with.S.Lots.Single(l=>l.K==mus&&l.Source==a&&l.Cultivar==null&&l.Day==with.F.Day) is {Q:1},"ein volles Glas mehr");  // ↳ 14 Gläser aus 13 Ansätzen.
        var preview=Batches(true,1);  // ↳ Zwei weitere Ansätze auf demselben Hof vergleichen.
        Stock(preview,g.Input,g.Count*2,1);  // ↳ Ausreichend Obst, aber ein gemeinsamer Wasservorrat.
        preview.S.Water.Well=0;preview.S.Water.Can=4.5m;  // ↳ Nur der erste Ansatz kann mit dem Trichter gespült werden.
        var two=preview.CompareBatches(a,[new(mus,1),new(mus,1)]);  // ↳ Rechnet in der gewählten Reihenfolge.
        Check(two.Water==4.5m&&two.Dry==0&&preview.S.Water.Can==4.5m,"Zwei Wasserbäder und einmal Spülen, keine Buchung");  // ↳ Kein doppeltes Spülwasser.
        foreach(decimal available in new[]{2.2m,2.5m}){  // ↳ Unter der Spülgrenze und genau auf der Grenze.
            var test=Reload(preview);test.S.Water.Can=available;  // ↳ Derselbe Hof für beide Fälle.
            decimal expected=available==2.5m?2.5m:2m;  // ↳ Unabhängige Sollmenge aus dem Wasserbad und dem halben Liter fürs Spülen.
            var plan=test.CompareBatches(a,[new(mus,1)]);  // ↳ Vorschau ohne Abbuchung.
            Check(plan.Water==expected&&plan.Enough&&test.S.Water.Can==available,"Vorschau mit und ohne Trichter");  // ↳ Kein unnötiges Nachfüllen.
            Do(test.Prepare(a,mus,1));Wait(test);test=Reload(test);  // ↳ Die tatsächliche Arbeit nach dem Plan abrechnen und laden.
            Check(test.S.Water.Can==available-expected&&Valley.RestOf(test.Stove(a)!,mus,1)!.Ml==(available==2.5m?70:35),"Wasser und Topfrest nach Laden");  // ↳ Nur die Füllung mit Trichter spart weitere 35 ml.
        }  // ↳ Ende der Wasserproben
        Console.WriteLine("OK SPÜLWASSER · 2,2 l ohne Trichter, 2,5 l mit Trichter, 4,5 l für zwei Ansätze, Verbrauch nach Laden geprüft");  // ↳ Messwerte der beiden Aufträge.
        var dry=Batches(true,1);a=dry.S.Workshops.Single().Id;  // ↳ Ein Ansatz zur Wasserprobe.
        Stock(dry,g.Input,g.Count,1);Do(dry.Prepare(a,mus,1));dry.S.Water.Can=2.2m;  // ↳ Die Kanne reicht nur fürs Wasserbad.
        Wait(dry);dry=Reload(dry);  // ↳ Ansatz ohne Spülwasser.
        Check(Valley.RestOf(dry.Stove(a)!,mus,1)!.Ml==Valley.FunnelGain(mus)&&dry.S.Water.Can==.2m,"ohne Spülwasser ohne Trichter");  // ↳ Nur Wasserbad, kein neuer Rest.
        Bad(with,x=>x.Stove(a)!.Rest=[new(){K=mus,Q=1,Ml=Valley.RestNeed(mus)+1}],"Rest über ein Glas");  // ↳ Der Topf fasst höchstens ein Glas.
        Bad(with,x=>x.Stove(a)!.Rest=[new(){K=mus,Q=1,Ml=0}],"leerer Rest");  // ↳ Leere Reste verschwinden.
        Bad(with,x=>x.Stove(a)!.Rest=[new(){K="apfelsaft",Q=1,Ml=10}],"Rest einer Flasche");  // ↳ Kein Trichter für Flaschen.
        Bad(with,x=>x.Stove(a)!.Rest=[new(){K=mus,Q=1,Ml=10},new(){K=mus,Q=1,Ml=20}],"doppelter Rest");  // ↳ Je Rezept und Güte ein Rest.
        Bad(with,x=>x.Stove(a)!.Rest=[new(){K=mus,Q=3,Ml=10}],"Güte außerhalb");  // ↳ Nur drei Güten.
        Bad(without,x=>x.Stove(a)!.Rest=[new(){K=mus,Q=1,Ml=10}],"Rest ohne Trichter");  // ↳ Nur mit Trichter.
        Console.WriteLine($"OK EINMACHTRICHTER · BP-070.05 · Weithalsglas 44 → 9 ml, Sturzglas 21 → 4 ml verschüttet · {n} Ansätze Apfelmus ergeben ohne Trichter {n} und mit Trichter {n+1} volle Gläser aus derselben Rohware · Restglas ohne Kochkosten und Sortenvorteil · 0,5 l Spülwasser, ohne Spülwasser ohne Trichter · sechs Prüffälle ungültiger Stände");  // ↳ Nachweiszeile.
    }  // ↳ Ende von Funnel

    // BP-070.04: Von je zwei verkauften Flaschen kommt eine leer zurück. Von drei gebürsteten sind zwei wieder verfügbar, eine wird ausgesondert.
    const string Juice="apfelsaft",Bottle="pack.saft";  // ↳ Apfelsaft in der Saftflasche.
    static void Bottled(Valley v,int n){  // ↳ Legt n gefüllte Flaschen ins Lager, wie nach Ansatz und Abholung.
        Do(v.BuyPacks(Bottle,n));v.Packs.Used[Bottle]=v.Packs.Used.GetValueOrDefault(Bottle)+n;Stock(v,Juice,n,1);  // ↳ Jede Flasche hat ihr verbrauchtes Gebinde.
    }  // ↳ Ende von Bottled
    static void Sell(Valley v,int n){  // ↳ Verkauft Flaschen am Markt.
        for(int left=n;left>0;left-=3){  // ↳ Höchstens drei Flaschen je Gang, ein Kunde zahlt nicht mehr als seine Geldbörse.
            var t=v.Offer(v.Market.Id,Juice,1,Math.Min(3,left));  // ↳ Marktangebot für diesen Gang.
            Check(t!=null,$"Angebot für {Math.Min(3,left)} Flaschen · frei {v.AvailableStock(Juice,1)} · Geldbörsen {string.Join(" ",v.Buyers.Select(b=>b.Wallet))}");  // ↳ Nennt den Grund, falls niemand kauft.
            Do(v.Ship(t!));Wait(v);  // ↳ Liefern und kassieren.
        }  // ↳ Ende der Gänge
    }  // ↳ Ende von Sell
    static void Bottles(){  // ↳ Flaschen bürsten und wiederbefüllen.
        var v=Kitchen();int a=v.S.Workshops.Single().Id;  // ↳ Hof mit Küche.
        var plain=Kitchen();Bottled(plain,6);Sell(plain,6);Nights(plain,1);plain=Reload(plain);  // ↳ Vergleichshof ohne Bürste.
        Check(plain.Packs.Bottles==null&&plain.F.Reports[^1].Log.Sales[Juice]==6&&plain.F.Reports[^1].Log.Events.All(e=>!e.StartsWith("Leergut")),"ohne Bürste wie bisher");  // ↳ Bestandsschutz.
        Do(v.BuyKitchenTool(Valley.BottleBrush));Bottled(v,6);v=Reload(v);  // ↳ Bürste und sechs Flaschen.
        Check(v.BottleBlock(a,Bottle,1)=="In der Leergutkiste liegen keine Flaschen.","leere Kiste");  // ↳ Noch nichts zurück.
        Sell(v,6);Nights(v,1);v=Reload(v);  // ↳ Verkauf und Rücklauf über Nacht.
        Check(v.EmptiesOf(Bottle) is {Handed:6,Back:3,Refused:0,Crate:3,Clean:0}&&v.F.Reports[^1].Log.Events.Any(e=>e.StartsWith("Leergut: 3")),"Rücklauf");  // ↳ Drei von sechs Flaschen kommen zurück.
        int bought=v.Packs.Bought[Bottle],left=v.Packs.Left(Bottle);decimal paid=v.Packs.Paid,water=v.S.Water.Total;int stored=v.Packs.Stored;  // ↳ Gebinde vor dem Bürsten.
        Check(!v.PrepareBottles(a,Bottle,0).Ok&&!v.PrepareBottles(a,Bottle,4).Ok&&!v.PrepareBottles(a,"pack.weit",1).Ok,"Bürstmenge");  // ↳ Nur vorhandene Flaschen.
        Do(v.PrepareBottles(a,Bottle,3));  // ↳ Drei Rückläufer bürsten.
        Check(!v.IngredientHeld("apple",1),"Bürsten bindet keine Rohware");  // ↳ Der Auftrag nennt ein Gebinde statt eines Rezepts.
        Wait(v);v=Reload(v);var e=v.EmptiesOf(Bottle)!;  // ↳ Nach dem Bürsten.
        Check(e is {Crate:0,Clean:2,Discarded:1,Refilled:0}&&v.Packs.Empty(Bottle)==left+2&&v.Packs.Stored==stored+2&&v.S.Water.Total==water+3*Valley.BottleWater,"zwei von drei Flaschen");  // ↳ Register-Prüffall.
        Check(v.Packs.Bought[Bottle]==bought&&v.Packs.Left(Bottle)==left&&v.Packs.Paid==paid,"keine neuen Kaufbelege");  // ↳ Gebürstete Flaschen lassen sich nicht als Kauf zurückgeben.
        var g=Valley.Content.Goods[Juice];Stock(v,g.Input,g.Count,1);  // ↳ Äpfel für einen Saft.
        var quote=v.ForecastBatch(Juice,1);  // ↳ Vorschau mit gebürsteter Flasche.
        Check(quote.Empty==2&&!quote.NeedPurchase&&quote.Cost==g.Cost&&v.MissingPackage(Juice)==null,"Flasche ohne Neukauf");  // ↳ Kein Gebindepreis.
        decimal money=v.F.Money;int used=v.Packs.Used[Bottle];  // ↳ Vorher.
        Cook(v,a,Juice);v=Reload(v);e=v.EmptiesOf(Bottle)!;  // ↳ Saft in eine gebürstete Flasche.
        Check(e is {Clean:1,Refilled:1,Discarded:1}&&v.Packs.Used[Bottle]==used&&v.F.Money==money-g.Cost,"wiederbefüllt");  // ↳ Nur Kochkosten.
        Nights(v,g.Nights);Fetch(v,a,v.Stove(a)!.Ready.Keys.Single());v=Reload(v);  // ↳ Saft im Lager, Spielstand gültig.
        Check(v.F.Amount(Juice)==1,"Saft aus der Flasche");  // ↳ Die Flasche trägt den neuen Saft.
        Bottled(v,6);Sell(v,6);Nights(v,1);  // ↳ Sechs weitere verkauft, drei zurück.
        Do(v.PrepareBottles(a,Bottle,2));Wait(v);  // ↳ Vierte und fünfte gebürstete Flasche sind heil.
        Check(v.EmptiesOf(Bottle) is {Crate:1,Clean:3,Discarded:1},"jede dritte Flasche");  // ↳ Keine Aussonderung.
        Do(v.PrepareBottles(a,Bottle,1));Wait(v);v=Reload(v);  // ↳ Die sechste ist beschädigt.
        Check(v.EmptiesOf(Bottle) is {Crate:0,Clean:3,Discarded:2,Refilled:1},"sechste Flasche ausgesondert");  // ↳ Zwei von sechs.
        var crate=Reload(v);crate.Packs.Bottles![Bottle]=new(){Handed=22,Back=11,Crate=11};  // ↳ Fast volle Kiste, sonst schlüssig.
        crate=Reload(crate);Bottled(crate,4);Sell(crate,4);Nights(crate,1);crate=Reload(crate);  // ↳ Zwei Flaschen kommen, eine passt.
        Check(crate.EmptiesOf(Bottle) is {Handed:26,Back:12,Refused:1,Crate:Valley.CrateSize}&&crate.F.Reports[^1].Log.Events.Any(x=>x.Contains("Die Kiste ist voll")),"volle Kiste");  // ↳ Zwölf Plätze.
        var rack=Reload(crate);Do(rack.BuyPacks("pack.weit",Valley.Rack-rack.Packs.Stored));  // ↳ Volles Gebinderegal.
        Check(rack.BottleBlock(a,Bottle,1)=="Im Gebinderegal fehlt 1 Platz für saubere Flaschen."&&!rack.PrepareBottles(a,Bottle,1).Ok,"volles Regal · "+rack.BottleBlock(a,Bottle,1));  // ↳ Saubere Flaschen brauchen Platz, ein fehlender Platz steht in der Einzahl (BP-105.06).
        Bad(crate,x=>x.Packs.Bottles![Bottle].Handed+=2,"Rücklauf ohne Verkauf");  // ↳ Je zwei verkaufte eine zurück.
        Bad(crate,x=>{var b=x.Packs.Bottles![Bottle];b.Crate-=1;b.Discarded+=1;},"Aussonderung außer der Reihe");  // ↳ Jede dritte gebürstete.
        Bad(crate,x=>{var b=x.Packs.Bottles![Bottle];b.Crate+=2;b.Back+=2;b.Handed+=4;},"Kiste über zwölf");  // ↳ Zwölf Plätze.
        Bad(crate,x=>x.Packs.Bottles!["pack.weit"]=new(),"Glas als Leergut");  // ↳ Nur Flaschen.
        Bad(crate,x=>x.Packs.Tools!.Remove(Valley.BottleBrush),"Leergut ohne Bürste");  // ↳ Nur mit Bürste.
        Bad(crate,x=>x.Packs.Bottles![Bottle].Clean=-1,"negative Flaschen");  // ↳ Keine negativen Zähler.
        Console.WriteLine("OK FLASCHENBÜRSTE · BP-070.04 · von je zwei verkauften Saftflaschen eine zurück in die Kiste mit 12 Plätzen · von drei gebürsteten zwei sauber im Regal, eine ausgesondert · Wiederbefüllung ohne Neukauf und ohne Rückgabebeleg · 0,5 l je Flasche · sechs Prüffälle ungültiger Stände");  // ↳ Nachweiszeile.
    }  // ↳ Ende von Bottles

    // Preisschutz: Zubehör hat feste Preise und keinen Rückkauf. Restglas und Wiederbefüllung schaffen weder Geld noch Gebinde aus dem Nichts.
    public static void Guard(){  // ↳ Auch im Kurzlauf gegen Preismanipulation.
        var v=Kitchen();int a=v.S.Workshops.Single().Id;decimal start=v.F.Money;  // ↳ Hof mit Küche.
        foreach(var key in Valley.KitchenTools.Keys){Do(v.BuyKitchenTool(key));Check(!v.BuyKitchenTool(key).Ok,"Doppelkauf "+key);}  // ↳ Je Teil genau ein Kauf.
        Check(v.F.Money==start-Valley.KitchenTools.Values.Sum(t=>t.Price)&&Reload(v).F.Money==v.F.Money,"feste Preise");  // ↳ Kein Laden ändert den Preis.
        Bottled(v,2);Sell(v,2);Nights(v,1);Do(v.PrepareBottles(a,Bottle,1));Wait(v);  // ↳ Eine Flasche zurück und gebürstet.
        Check(v.Returnables().All(r=>r.Key!=Bottle||r.Units<=v.Packs.Left(Bottle))&&v.InStore(Bottle)==v.Packs.Left(Bottle),"keine Rückgabe gebürsteter Flaschen");  // ↳ Rückgaben zählen nur gekaufte Gebinde.
        var rest=Batches(true,13);int k=rest.S.Workshops.Single().Id;  // ↳ Voller Topfrest.
        Do(rest.PrepareRest(k,"apfelmus",1));Wait(rest);  // ↳ Das Restglas steht am Herd.
        Check(rest.Stove(k)!.Rest==null&&rest.RestBlock(k,"apfelmus",1)=="Der Topfrest reicht noch nicht für ein volles Glas."&&!rest.PrepareRest(k,"apfelmus",1).Ok,"zweites Restglas");  // ↳ Ein Rest ergibt genau ein Glas.
        Console.WriteLine("OK ABFÜLLEN IM PREISSCHUTZ · Zubehör zu festen Preisen ohne Doppelkauf · gebürstete Flaschen ohne Rückgabebeleg · ein Topfrest ergibt genau ein Glas");  // ↳ Nachweiszeile.
    }  // ↳ Ende von Guard
}  // ↳ Ende von FillingTests
