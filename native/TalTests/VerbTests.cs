using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.

// Verben nach einer Stückzahl (BP-105.06). „Stück“ bleibt gleich, das Verb folgt der Zahl: Einkauf, Vorbestellung,
// Abholung und Rückgabe im Fachmarkt, Lager, Hofrat, Betriebsübersicht, Hoffragen, Bloom Intelligence, Lieferverträge
// und Dorfgang bei genau einem Stück. Jeder Teil spielt einen eigenen Prüfhof mit echten Aufträgen und liest die Sätze,
// die das Spiel zeigt. Satzbausteine ohne einfachen Spielweg prüft die Probe direkt mit einem und mit mehreren Stück.
static class VerbTests  // ↳ Definiert die Klasse VerbTests
{  // ↳ Beginn von VerbTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Verb nach der Zahl · "+detail);}  // ↳ Bricht mit dem gelesenen Satz ab.
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine erfolgreiche Aktion.
    static void Wait(Valley v,Func<bool> until){  // ↳ Lässt die Spielzeit laufen, bis die Bedingung gilt.
        for(int i=0;i<20000&&!until();i++)v.Advance(.1);  // ↳ Höchstens 2.000 Spielsekunden in kleinen Schritten.
        Check(until(),"Auftrag hängt · "+v.Message);  // ↳ Ein hängender Weg bricht die Probe ab.
    }  // ↳ Ende von Wait
    static void Drain(Valley v)=>Wait(v,()=>!v.Busy&&v.Player.Next==null&&v.PendingPurchase==null);  // ↳ Bis Einkauf oder Rückgabe ganz abgeschlossen sind.
    static void Work(Valley v,Result r){Accept(r);Wait(v,()=>!v.Busy);}  // ↳ Einen Auftrag am Hof vollständig ausführen.
    static void Until(ref Valley v,int day){while(v.F.Day<day){Accept(v.Finish());v=Reload(v);}}  // ↳ Nächte bis zum Abholtag, jede über das Speicherformat.

    internal static void Run(){  // ↳ Alle Prüfhöfe, danach eine eigene Zeile im Protokoll.
        string shop=Shopping(),store=Storage(),advisor=Advisor(),deal=Contract(),rules=Commitments(),town=Town(),parts=Phrases();  // ↳ Unabhängige Höfe, kein Teil hängt vom anderen ab.
        Console.WriteLine($"OK VERB NACH DER ZAHL · {shop} · {store} · {advisor} · {deal} · {rules} · {town} · {parts}");  // ↳ Eigene Zeile für das Register.
    }  // ↳ Ende von Run

    // Fachmarkt: zwei Ladungen mit einem Rest, ein Stück im Regal, ein einzelner Kauf, eine Vorbestellung, Belege,
    // Kompost und Gläser mit einem freien Stück und eine Rückgabe, deren Rest im Hauslager wartet.
    static string Shopping(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        var v=Valley.Create(263);v.F.Money=3000;const string k="pea";  // ↳ Erbsensaat ist leicht und steht im Regal, die Kasse trägt alle Käufe.
        int load=0;  // ↳ Kleinste Menge, deren zweite Ladung genau ein Stück trägt.
        for(int n=2;n<=v.OnShelf(k)&&load==0;n++)if(v.EstimateHaul(v.QuoteBasket([new(k,n)]),false).Loads is [_,{Units:1}])load=n;  // ↳ Aus der echten Transportprognose.
        Check(load>0,"Keine Menge mit einem Stück auf der zweiten Ladung");  // ↳ Ohne zweite Ladung kein Rest.
        Accept(v.Checkout(v.QuoteBasket([new(k,load)])));Accept(v.CollectGoods());  // ↳ Bezahlen und die Abholung beginnen.
        Wait(v,()=>v.PendingPurchase is {OnBoard:0} o&&o.Delivered==load-1);string rest=v.Message;  // ↳ Satz nach dem ersten Entladen.
        Check(rest==$"{load-1} Stück entladen · 1 wartet am Abholort.","Rest am Abholort · "+rest);  // ↳ Vorher „1 warten am Abholort“.
        Drain(v);  // ↳ Die zweite Fahrt holt das letzte Stück.
        int shelf=v.OnShelf(k);  // ↳ Was nach dem ersten Einkauf im Regal steht.
        if(shelf>1){Accept(v.Checkout(v.QuoteBasket([new(k,shelf-1)])));Accept(v.CollectGoods());Drain(v);}  // ↳ Bis auf ein Stück leer kaufen.
        string display=v.QuotePreorder(k,1).Block;  // ↳ Ein Stück steht noch im Regal.
        Check(v.OnShelf(k)==1&&display=="1 Stück steht im Regal. Vorbestellen kannst du, was heute fehlt.","Ein Stück im Regal · "+display);  // ↳ Vorher „1 Stück stehen im Regal“.
        var one=v.Checkout(v.QuoteBasket([new(k,1)]));  // ↳ Das letzte Stück aus dem Regal.
        Check(one.Ok&&one.Message.EndsWith(" · 1 Stück wartet am Fachmarkt.",StringComparison.Ordinal),"Ein Stück bezahlt · "+one.Message);  // ↳ Vorher „1 Stück warten am Fachmarkt“.
        string fetch=v.FarmAdvice().Text;  // ↳ Was der Hofrat im Talboten zum bezahlten Stück sagt, solange niemand es holt.
        Check(fetch=="1 bezahlter Artikel wartet im Fachmarkt. Du kannst ihn selbst holen oder Mira beauftragen.","Ein Artikel wartet · "+fetch);  // ↳ Vorher „1 bezahlte Artikel warten … sie“.
        Accept(v.CollectGoods());Drain(v);string stored=v.Message;  // ↳ Satz nach dem Einlagern.
        Check(stored=="Einkauf eingelagert · 1 Stück ist jetzt nutzbar.","Ein Stück eingelagert · "+stored);  // ↳ Vorher „alle 1 Stück sind jetzt nutzbar“.
        Accept(v.PlacePreorder(v.QuotePreorder(k,1)));  // ↳ Das Regal ist leer, ein Stück kommt mit der nächsten Lieferung.
        for(int night=0;night<7&&v.PreorderOf(k) is {Ready:false};night++){Accept(v.Finish());v=Reload(v);}  // ↳ Bis die Vorbestellung an der Ausgabe liegt.
        var paid=v.PayPreorders(v.QuoteReady());  // ↳ An der Ausgabe bezahlen.
        Check(paid.Ok&&paid.Message.EndsWith(" · 1 Stück wartet an der Ausgabe.",StringComparison.Ordinal),"Vorbestellung bezahlt · "+paid.Message);  // ↳ Vorher „1 Stück warten an der Ausgabe“.
        Accept(v.CollectGoods());Drain(v);  // ↳ Die Vorbestellung nach Hause bringen.
        Accept(v.Checkout(v.QuoteBasket([new("compost",1)])));Accept(v.CollectGoods());Drain(v);  // ↳ Ein Sack Kompost auf dem Beleg.
        string receipt=v.QuoteReturn([new("compost",2)]).Block;  // ↳ Zwei zurück, nur einer steht auf dem Beleg.
        Check(receipt.EndsWith(" · nur 1 Stück steht auf Belegen der letzten 3 Tage.",StringComparison.Ordinal),"Ein Stück auf dem Beleg · "+receipt);  // ↳ Vorher „1 Stück stehen auf Belegen“.
        Accept(v.Checkout(v.QuoteBasket([new("compost",1)])));Accept(v.CollectGoods());Drain(v);  // ↳ Ein zweiter Sack auf einem Beleg.
        int bags=v.F.Items["compost"];v.F.Items["compost"]=1;  // ↳ Nur noch ein Sack ist unverbraucht, die Belege nennen zwei.
        string spare=v.QuoteReturn([new("compost",2)]).Block;v.F.Items["compost"]=bags;  // ↳ Vorschau ohne Buchung, danach der echte Bestand.
        Check(spare.EndsWith(" · nur 1 Stück liegt unverbraucht und frei im Hauslager.",StringComparison.Ordinal),"Ein freier Sack · "+spare);  // ↳ Vorher „1 Stück liegen unverbraucht“.
        const string jar="pack.klein";  // ↳ Kleine Gläser für die Einkochküche.
        Accept(v.Build("kitchen",new(4,3)));  // ↳ Gläser gibt es nur mit Einkochküche, Standort wie in den Inhaltsproben.
        Accept(v.Checkout(v.QuoteBasket([new(jar,2)])));Accept(v.CollectGoods());Drain(v);  // ↳ Zwei Gläser auf dem Beleg.
        var packs=v.S.Packs!;int used=packs.Used.GetValueOrDefault(jar);packs.Used[jar]=packs.Bought[jar]-1;  // ↳ Nur ein Glas ist noch leer.
        string glass=v.QuoteReturn([new(jar,2)]).Block;packs.Used[jar]=used;  // ↳ Vorschau ohne Buchung, danach der echte Bestand.
        Check(glass.EndsWith(" · nur 1 leeres Glas ist frei.",StringComparison.Ordinal),"Ein freies Glas · "+glass);  // ↳ Vorher „1 leere Gläser sind frei“.
        var started=v.StartReturn(v.QuoteReturn([new(k,1)]));  // ↳ Ein Stück geht zurück.
        Check(started.Ok&&started.Message.StartsWith("Rückgabe begonnen · 1 Stück geht zum Fachmarkt, ",StringComparison.Ordinal),"Rückgabe begonnen · "+started.Message);  // ↳ Vorher „1 Stück gehen zum Fachmarkt“.
        string way=v.Possibilities().Single(o=>o.Key=="supplies").Detail;  // ↳ Fachmarkt unter „Möglichkeiten am Hof“.
        Check(way=="1 Stück geht zurück an den Fachmarkt. Das Geld kommt bei der Abgabe.","Rückweg unter Möglichkeiten am Hof · "+way);  // ↳ Vorher „1 Stück gehen zurück“.
        Drain(v);  // ↳ Die Rückgabe abschließen.
        Accept(v.StartReturn(v.QuoteReturn([new(k,load)]),false,false));  // ↳ Zwei Wege zurück, nach dem ersten ohne Anschlussfahrt.
        Wait(v,()=>v.PendingPurchase is {OnBoard:0,Carrier:-1} o&&o.Delivered==load-1);string left=v.Message;  // ↳ Satz nach der ersten Abgabe.
        Check(left.StartsWith($"{load-1} Stück zurückgegeben · +",StringComparison.Ordinal)&&left.EndsWith(" · 1 wartet im Hauslager.",StringComparison.Ordinal),"Rest der Rückgabe · "+left);  // ↳ Vorher „1 warten im Hauslager“.
        string advice=v.FarmAdvice().Text;  // ↳ Was der Hofrat im Talboten zur wartenden Rückgabe sagt.
        Check(advice.StartsWith("1 Stück wartet im Hauslager auf den Weg zurück zum Fachmarkt.",StringComparison.Ordinal),"Rückgabe wartet · "+advice);  // ↳ Vorher „1 Stück warten im Hauslager“.
        return "Fachmarkt mit 1 wartet am Abholort, 1 Stück steht im Regal, 1 Stück wartet am Fachmarkt und an der Ausgabe, 1 bezahlter Artikel wartet, 1 Stück ist jetzt nutzbar, "+  // ↳ Erster Teil der Kurzfassung.
            "1 Stück steht auf Belegen, 1 Stück liegt unverbraucht, 1 leeres Glas ist frei, 1 Stück geht zum und zurück an den Fachmarkt, 1 wartet im Hauslager";  // ↳ Zweiter Teil der Kurzfassung.
    }  // ↳ Ende von Shopping

    // Lager und Beet: ein trockenes Beet, ein Radieschen, das heute verdirbt, und die Auskünfte, die es lesen.
    static string Storage(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        var v=Valley.Create(263);var p=new Cell(0,0);  // ↳ Frischer Prüfhof ohne Beet und ohne Ware.
        Work(v,v.Order("hoe",p));v.F.Seeds["radish"]=1;Work(v,v.Order("sow",p,"radish"));  // ↳ Genau ein Beet mit Radieschen.
        var bed=v.F.Tiles.Single(t=>t.Crop!="");bed.Water=false;bed.Soil.SetMoisture(0);  // ↳ Trocken, damit die Übersicht es nennt.
        var plants=v.Overview().Single(l=>l.Key=="plants");  // ↳ Zeile „Kritische Pflanzen“.
        Check(plants.Value=="1 Beet"&&plants.Cause.StartsWith("1 braucht Wasser",StringComparison.Ordinal),"Ein durstiges Beet · "+plants.Value+" · "+plants.Cause);  // ↳ Vorher „1 brauchen Wasser“.
        Stock(v,"radish",1);int at=v.S.Lots.FindIndex(l=>l.K=="radish");v.S.Lots[at]=v.S.Lots[at] with{Until=v.F.Day};  // ↳ Ein Radieschen erreicht heute das Ende seiner Haltbarkeit.
        string last=v.FarmAdvice().Text;  // ↳ Was der Hofrat im Talboten zum letzten Haltbarkeitstag sagt.
        Check(last=="1 Stück ist heute zum letzten Mal haltbar. Prüfe deinen Vorrat vor Mitternacht.","Letzter Haltbarkeitstag · "+last);  // ↳ Vorher „1 Stück sind heute“.
        var store=v.Overview().Single(l=>l.Key=="store");  // ↳ Zeile „Lager“ der Betriebsübersicht.
        Check(store.Cause=="1 Stück verdirbt heute Nacht. Verkaufen, verarbeiten oder kühlen rettet es.","Verderb in der Übersicht · "+store.Cause);  // ↳ Vorher „1 Stück verderben … rettet sie“.
        string answer=v.AskFarm("store").Answer;  // ↳ Frage „Wie voll ist das Lager?“.
        Check(answer.EndsWith(" 1 Stück verdirbt heute Nacht.",StringComparison.Ordinal),"Verderb in der Lagerfrage · "+answer);  // ↳ Vorher „1 Stück verderben heute Nacht“.
        var night=v.Counsel().Single(r=>r.Topic=="night");  // ↳ Rat „Verderb vor Mitternacht“.
        Check(night.Cause=="1 Stück erreicht heute das Ende seiner Haltbarkeit."&&night.Effect.StartsWith("Voraussichtlich geht 1 Stück verloren. ",StringComparison.Ordinal),  // ↳ Vorher „1 Stück erreichen … ihrer“ und „gehen 1 Stück verloren“.
            "Verderb im Hofrat · "+night.Cause+" · "+night.Effect);  // ↳ Nennt beide Sätze im Fehlerfall.
        string Read(string module)=>v.Brain.Prepare(new(module+".inspect",0))!.State.Condition;  // ↳ Auskunft der Bloom Intelligence wie im Hofbuch.
        string trace=Read("trace");  // ↳ Chargen und heute ablaufende Stücke.
        Check(trace==$"{Measures.Count(v.S.Lots.Count,"Charge","Chargen")}. 1 Stück läuft heute ab.","Rückverfolgung · "+trace);  // ↳ Vorher „1 Stück laufen heute ab“.
        bed.Age=bed.Definition.Days;string life=Read("lifecycle");  // ↳ Das Beet ist erntereif.
        Check(life.StartsWith("1 Beet erntereif.",StringComparison.Ordinal),"Erntereife · "+life);  // ↳ Vorher „1 Beete erntereif“.
        Stock(v,"radish",v.Capacity-v.Stock-1);string room=Read("logistics");  // ↳ Genau ein Lagerplatz bleibt frei.
        Check(room.EndsWith(" · 1 freier Platz.",StringComparison.Ordinal),"Logistik · "+room);  // ↳ Vorher „1 freie Plätze“.
        return "Lager mit 1 braucht Wasser, 1 Stück ist heute zum letzten Mal haltbar, 1 Stück verdirbt heute Nacht in Übersicht, Lagerfrage und Hofrat, 1 Stück läuft heute ab, 1 Beet erntereif und 1 freier Platz";  // ↳ Kurzfassung.
    }  // ↳ Ende von Storage

    // Bloom Intelligence: die übrigen Auskünfte der Feldberatung mit genau einem Objekt, einer Werkstatt, einem Bericht,
    // einer Tour, einem Tier, einem Gespräch, einem Ereignis und einem verdorbenen Stück. Der Prüfhof wird dafür gezielt
    // zurechtgestellt, die Auskünfte lesen ihn wie im Hofbuch.
    static string Advisor(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Eigener Prüfhof, die Kasse trägt einen Hofstand, die Eingriffe gelten nur hier.
        string Read(string module)=>v.Brain.Prepare(new(module+".inspect",0))!.State.Condition;  // ↳ Auskunft wie im Hofbuch.
        Accept(v.Build("stand",new(-4,4)));var keep=v.S.Sites.Single(s=>s.Owner==0&&s.Kind=="stand");  // ↳ Ein gebauter Hofstand, Standort wie in der Probe der Wirkungsketten.
        v.S.Sites.RemoveAll(s=>s.Owner==0&&s.Id!=keep.Id);  // ↳ Er bleibt das einzige eigene Objekt.
        string objects=Read("objects");  // ↳ Eigene Objekte und Hofstände.
        Check(objects=="1 eigenes Objekt · 1 Hofstand.","Objekte · "+objects);  // ↳ Vorher „1 eigene Objekte · 1 Hofstände“.
        v.S.Workshops.Clear();v.S.Workshops.Add(new(){Id=1});string production=Read("production");  // ↳ Eine Werkstatt.
        Check(production.StartsWith("1 Werkstatt. ",StringComparison.Ordinal),"Werkstätten · "+production);  // ↳ Vorher „1 Werkstätten“.
        v.F.Reports.Clear();v.F.Reports.Add(new());string analytics=Read("analytics");  // ↳ Ein Tagesbericht.
        Check(analytics.StartsWith("1 Tagesbericht vorhanden · ",StringComparison.Ordinal),"Tagesberichte · "+analytics);  // ↳ Vorher „1 Tagesberichte“.
        v.S.Shifts=v.F.Day;v.S.Trips=1;string workforce=Read("workforce");  // ↳ Mira im Dienst mit einer Tour.
        Check(workforce=="Mira ist im Dienst. 1 Tour heute.","Touren · "+workforce);  // ↳ Vorher „1 Touren heute“.
        v.S.Flocks.Clear();v.S.Flocks.Add(new(){Id=1,Birds=[new(){Id=1,Growth=Bird.Mature}]});string population=Read("population");  // ↳ Eine Henne ohne Futter.
        Check(population=="1 Tier. 1 Stall mit knappen Rationen.","Tiere · "+population);  // ↳ Vorher „1 Tiere. 1 Ställe“.
        var book=v.S.Intelligence??=new();book.Actors.Clear();  // ↳ Ein leeres Gedächtnis.
        book.Actors[1]=new(){Recent=[new(1,1,0,0,"radish",1,1,v.F.Day,1m,1m,"match",ConversationEnd.Delivered)]};string memory=Read("memory");  // ↳ Ein Gespräch.
        Check(memory.StartsWith("1 Gespräch im Kurzzeitverlauf.",StringComparison.Ordinal),"Gespräche · "+memory);  // ↳ Vorher „1 Gespräche“.
        if(v.Brain.Events.Count==0)v.Brain.Publish(new(Pulse.Open,0,0,v.F.Day,1));string dynamics=Read("dynamics");  // ↳ Ein Ereignis im laufenden Hofbesuch.
        Check(v.Brain.Events.Count==1&&dynamics=="1 Ereignis im laufenden Hofbesuch.","Ereignisse · "+dynamics);  // ↳ Vorher „1 Ereignisse“.
        v.S.Spoiled=1;string waste=Read("recycling");  // ↳ Ein verdorbenes Stück bisher.
        Check(waste.StartsWith("1 verdorbenes Stück bisher.",StringComparison.Ordinal),"Kreislauf · "+waste);  // ↳ Vorher „1 verdorbene Stücke“.
        return "Bloom Intelligence mit 1 eigenes Objekt, 1 Werkstatt, 1 Tagesbericht, 1 Tour, 1 Tier, 1 Stall, 1 Gespräch, 1 Ereignis und 1 verdorbenes Stück";  // ↳ Kurzfassung.
    }  // ↳ Ende von Advisor

    // Liefervertrag: Am Abholabend fehlt genau eine von sechs Tomaten.
    static string Contract(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        const string k="tomato";var v=Valley.Create(263);v.F.Money=400;  // ↳ Wie die Probe der Abholabende, die Kasse deckt die Strafe.
        var q=v.DealQuote(k,new(2,1));Accept(v.SignDeal(q));  // ↳ Zwei Abholabende mit demselben Stückpreis.
        Until(ref v,q.First);Stock(v,k,q.Units-1);  // ↳ Am ersten Abholtag eine Tomate zu wenig im Haus.
        var line=v.Overview().Single(l=>l.Key=="freight");  // ↳ Zeile „Lieferungen“ der Betriebsübersicht.
        Check(line.Cause.Contains($", 1 von {q.Units} fehlt.",StringComparison.Ordinal),"Lieferungen · "+line.Cause);  // ↳ Vorher „1 von 6 fehlen“.
        var ask=v.AskFarm("deal");  // ↳ Frage „Ist der Liefervertrag gedeckt?“.
        Check(ask.Answer.Contains($" fehlt 1 von {q.Units} Stück.",StringComparison.Ordinal)&&ask.Value=="1 Stück fehlt","Vertragsfrage · "+ask.Answer+" · "+ask.Value);  // ↳ Vorher „fehlen 1 von 6“ und „1 Stück fehlen“.
        Accept(v.Finish());  // ↳ Der Abholabend bucht den Ausfall.
        string missed=v.F.Reports[^1].Log.Events.FirstOrDefault(e=>e.StartsWith("Liefervertrag · ",StringComparison.Ordinal))??"";  // ↳ Satz im Tagesbericht.
        Check(missed.StartsWith("Liefervertrag · Es fehlt 1 × ",StringComparison.Ordinal),"Ausfall im Tagesbericht · "+missed);  // ↳ Vorher „Es fehlen 1 ×“.
        return $"Liefervertrag mit 1 von {q.Units} fehlt in Übersicht und Hoffrage, 1 Stück fehlt und Es fehlt 1 × im Tagesbericht";  // ↳ Kurzfassung.
    }  // ↳ Ende von Contract

    // Zwei Zusagen an einem Hof: eine neue Abholung nimmt einer älteren genau einen Kürbis weg, und eine Teilgrenze
    // lässt eine einzelne Tomate im Haus.
    static string Commitments(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        const string k="pumpkin";var v=Valley.Create(263);v.F.Money=200;  // ↳ Mühle und Gasthaus fragen beide Kürbisse, wie in der Fensterprobe.
        for(int i=0;i<5;i++){v.F.Bag[k][1]++;v.S.Lots.Add(new(v.F.Next++,k,1,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Fünf freie Kürbisse.
        var mill=v.DealQuote(k,new DealCycle(2,2),quantity:2,buyer:"mill");Accept(v.SignDeal(mill));  // ↳ Zwei Abholungen zu je zwei, ein Kürbis bleibt übrig.
        var inn=v.DealQuote(k,new DealCycle(1,Valley.DealEvery){Start=mill.First-v.F.Day-1},quantity:2,buyer:"inn");  // ↳ Das Gasthaus will zwei Kürbisse am Abend davor.
        var refused=v.SignDeal(inn);  // ↳ Ohne bestätigtes Risiko keine Unterschrift.
        Check(inn.DisplacedUnits==1&&!refused.Ok&&refused.Message==$"An Tag {inn.DisplacedDay} fehlt dann zusätzlich 1 Stück. Risiko ausdrücklich bestätigen.",  // ↳ Vorher „fehlen dann zusätzlich 1 Stück“.
            $"Verdrängung · {inn.DisplacedUnits} · {refused.Message}");  // ↳ Nennt Menge und Satz im Fehlerfall.
        const string t="tomato";var w=Valley.Create(263);w.F.Money=200;  // ↳ Wie die Probe der Teilgrenze.
        var cycle=new DealCycle(3,1){PartialFrom=4};var q=w.DealQuote(t,cycle,true);Accept(w.SignDeal(q));  // ↳ Sechs Tomaten je Abend, ab vier als Teilmenge.
        Until(ref w,q.First);Stock(w,t,1);Accept(w.Finish());  // ↳ Nur eine Tomate am ersten Abholabend.
        string note=w.F.World.Memory.LastOrDefault(m=>m.Contains(" braucht mindestens ",StringComparison.Ordinal))??"";  // ↳ Notiz im Dorf.
        Check(note.Contains(" braucht mindestens 4 Stück. 1 bleibt im Haus. Strafe ",StringComparison.Ordinal),"Teilgrenze · "+note);  // ↳ Vorher „1 bleiben im Haus“.
        return "Zusagen mit fehlt dann zusätzlich 1 Stück und braucht mindestens 4 Stück, 1 bleibt im Haus";  // ↳ Kurzfassung.
    }  // ↳ Ende von Commitments

    // Gang ins Dorf: von einer Güte liegt genau ein Ei frei, gewählt sind zwei.
    static string Town(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        var v=Valley.Create(263);v.S.Barrow=true;  // ↳ Wie die Probe der Nachbarorte.
        var target=Townships.All(263).Values.Where(t=>!t.Town&&t.Groups.Contains("eier")).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).First();  // ↳ Das nächste Dorf, das Eier kauft.
        TownTests.Explore(v,target.At);Stock(v,"egg",1);v=Reload(v);  // ↳ Weg erkundet, ein Ei im Haus.
        var q=v.PreviewTown(target.At,[new("egg",1,2)]);  // ↳ Zwei Eier gewählt, eins ist frei.
        Check(!q.Ok&&q.Problem.EndsWith(" ist nur 1 Stück frei.",StringComparison.Ordinal),"Dorfgang · "+q.Problem);  // ↳ Vorher „sind nur 1 Stück frei“.
        return "Dorfgang mit ist nur 1 Stück frei";  // ↳ Kurzfassung.
    }  // ↳ Ende von Town

    // Satzbausteine, die ein Spielweg nur mit großem Aufwand erreicht: Frost und Staunässe im Beet, offene Aufträge,
    // nur mit Ernte erfüllbare Fristen, die Gefahr der heutigen Nacht und fehlende Bauteile an Bau und Markt.
    static string Phrases(){  // ↳ Liefert die Kurzfassung für die OK-Zeile.
        Check(Valley.BedTrouble(1,1,1)=="1 braucht Wasser, 1 erfriert heute Nacht, 1 steht im Wasser."&&  // ↳ Je ein Beet mit Durst, Frost und Staunässe.
            Valley.BedTrouble(2,3,4)=="2 brauchen Wasser, 3 erfrieren heute Nacht, 4 stehen im Wasser."&&Valley.BedTrouble(0,1,0)=="1 erfriert heute Nacht.","Kritische Beete · "+Valley.BedTrouble(1,1,1));  // ↳ Vorher „1 erfrieren“ und „1 stehen“.
        Check(Valley.TaskTally(0,1,0)=="0 in Arbeit, 1 wartet, 0 blockiert"&&Valley.TaskTally(1,2,0)=="1 in Arbeit, 2 warten, 0 blockiert","Offene Aufträge · "+Valley.TaskTally(0,1,0));  // ↳ Vorher „1 warten“.
        Check(Valley.DealGap(1,6)=="1 von 6 fehlt"&&Valley.DealGap(2,6)=="2 von 6 fehlen","Abholabend · "+Valley.DealGap(1,6));  // ↳ Dieselbe Form mit und ohne Nachtgefahr.
        Check(Valley.StockShort(1,6)=="liegt erst 1 von 6 Stück im Lager"&&Valley.StockShort(2,6)=="liegen erst 2 von 6 Stück im Lager","Frist mit Ernte · "+Valley.StockShort(1,6));  // ↳ Vorher „liegen erst 1 von 6“.
        Check(Valley.NightThreat(false,1,"Woche 1")==" Heute Nacht gefährdet Frost 1 Stück für Woche 1."&&  // ↳ „Frost“ allein steht in der Einzahl.
            Valley.NightThreat(true,2,"Woche 1")==" Heute Nacht gefährden Frost und Durst 2 Stück für Woche 1.","Nachtgefahr · "+Valley.NightThreat(false,1,"Woche 1"));  // ↳ Vorher „gefährden Frost“.
        Check(Measures.Lack(1,"Rinnenset")=="fehlt 1 × Rinnenset"&&Measures.Lack(3,"Rinnenset")=="fehlen 3 × Rinnenset","Fehlende Bauteile · "+Measures.Lack(1,"Rinnenset"));  // ↳ Am Bau, im Markt, im Hauslager und im Vertrag.
        Check(Measures.Verb(1,"fehlt","fehlen")=="fehlt"&&Measures.Verb(0,"fehlt","fehlen")=="fehlen"&&Measures.Verb(2,"fehlt","fehlen")=="fehlen","Verb bei 0, 1 und 2");  // ↳ Null zählt in der Mehrzahl.
        return "Bausteine mit 1 erfriert, 1 steht im Wasser, 1 wartet, 1 von 6 fehlt, liegt erst 1 von 6, gefährdet Frost und fehlt 1 ×";  // ↳ Kurzfassung.
    }  // ↳ Ende von Phrases
}  // ↳ Ende von VerbTests
