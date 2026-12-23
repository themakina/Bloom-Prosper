using Bloom;  // ↳ Ergebnisse, Euro und Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-066.13 · Stimmen der Kundschaft zum Preis. Die Probe prüft die Satztabelle, jede Stimmung und jeden Grund an gebauten
// Geboten, eine Preisreihe an echten Geboten (über der Zahlungsbereitschaft nie zufrieden, darunter nie zu teuer), die
// Schwellen gegen das Gedächtnis der Haushalte, dass Stimmen weder Gebot noch Spielstand ändern und nach dem Laden gleich
// bleiben, die Stimme bei der Zusage am Hofstand und bei der Übergabe an der Haustür, den Wochenblick über zwei Wochen und
// abgewiesene Manipulationen im Stimmenbuch.
public static class CustomerVoiceTests  // ↳ Bündelt die Proben der Kundenstimmen.
{  // ↳ Beginn von CustomerVoiceTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Kundenstimmen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r,string what)=>Check(r.Ok,what+" · "+r.Message);  // ↳ Verlangt eine gelungene Handlung.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Night(Valley v){Yes(v.Finish(),"Nacht");v.FlushNotes();return Reload(v);}  // ↳ Tagesabschluss mit Laden.
    static void Until(Valley v,Func<bool> done,string what){for(int i=0;i<40000&&!done();i++)v.Advance(.05/Valley.ClockRate);Check(done(),what);}  // ↳ Wege in Spielminuten, höchstens rund 33 Spielstunden.
    static Valley Wait(Valley v){Until(v,()=>!v.Busy&&v.Player.Next==null,"Arbeit abgeschlossen · "+v.Message);return Reload(v);}  // ↳ Erst den ruhenden Hof weiter prüfen.
    static int Stand(Valley v){v.F.Money+=200;Yes(v.Build("stand",new(-4,4)),"Hofstand");return v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;}  // ↳ Eigener Hofstand an derselben Stelle wie in der Probe des Gedächtnisses.
    static string[] Kinds(Valley v,int id)=>[..v.Recollections(id).Select(x=>x.Kind+"/"+x.Ware)];  // ↳ Art und Ware jeder Erinnerung eines Haushalts.
    static string Bytes(Valley v)=>Convert.ToBase64String(ValleyStore.Encode(v));  // ↳ Der ganze Spielstand als Vergleichswert.
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.
    // Ein verändertes Stimmenbuch muss beim Speichern mit dem Grund „Stimmen der Kundschaft“ scheitern.
    static void Rejected(Valley v,string what,Action<Valley> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains("Stimmen der Kundschaft"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Kundenstimmen · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        string table=Table();  // ↳ Sätze, Lagen und Beispiele.
        string rules=Rules();  // ↳ Stimmungen und Gründe an gebauten Geboten.
        string series=Series();  // ↳ Preisreihe an echten Geboten, Gedächtnis, Anzeige ohne Wirkung.
        string sale=Sale();  // ↳ Zusage am Hofstand.
        string door=Door();  // ↳ Vorschau und Übergabe an der Haustür.
        string weeks=Weeks();  // ↳ Wochenblick und Gegenproben.
        Console.WriteLine($"OK KUNDENSTIMMEN · {table} · {rules} · {series} · {sale} · {door} · {weeks} · {rejected} Gegenproben beim Laden abgewiesen");  // ↳ Ergebnis in einer Zeile.
    }  // ↳ Ende von Run

    // Jede Lage hat Sätze ohne Grund, jeder erlaubte Grund findet einen Satz, kein Satz doppelt, die Beispiele des Registers.
    static string Table()  // ↳ Prüft die Satztabelle ohne Hof.
    {  // ↳ Beginn von Table
        var all=VoiceTable.All;  // ↳ Alle Sätze.
        foreach(var way in new[]{VoiceTable.Stand,VoiceTable.Door})foreach(var mood in VoiceTable.Moods(way))foreach(var house in VoiceTable.Houses){  // ↳ Jede Lage.
            Check(VoiceTable.Candidates(way,mood,VoiceTable.None,house).Count>=2,$"weniger als zwei Sätze für {way} {mood} {house}");  // ↳ Abwechslung auch ohne Grund.
            foreach(var cause in VoiceTable.Causes(way,mood))Check(VoiceTable.Candidates(way,mood,cause,house).Count>0,$"kein Satz für {way} {mood} {cause} {house}");  // ↳ Jeder Grund wird hörbar.
        }  // ↳ Ende der Lagen
        Check(all.Select(l=>l.Text).Distinct().Count()==all.Count&&all.All(l=>l.Text.Length<=VoiceTable.Longest),"doppelte oder zu lange Sätze");  // ↳ Kurz und einmalig.
        Check(all.Any(l=>l is {Mood:"gern",Cause:"frisch",Text:"Fair für so frische Ware."})&&all.Any(l=>l is {Mood:"markt",Cause:"-",Text:"Dafür kaufe ich lieber auf dem Markt."}),"Beispiele des Registers");  // ↳ Die beiden Sätze aus BP-066.13.
        Check(VoiceTable.Pick(VoiceTable.Stand,"wucher","weg","inn",7)==VoiceTable.Pick(VoiceTable.Stand,"wucher",VoiceTable.None,"inn",7),"ohne passenden Grund die Sätze ohne Grund");  // ↳ Rückfall auf die Grundsätze.
        int stand=all.Count(l=>l.Way is VoiceTable.Stand or VoiceTable.Both),door=all.Count(l=>l.Way is VoiceTable.Door or VoiceTable.Both);  // ↳ Sätze je Ort.
        return $"{all.Count} Sätze, {stand} am Hofstand, {door} an der Haustür, {all.Count(l=>l.House!=VoiceTable.Everyone)} mit eigener Färbung des Hauses";  // ↳ Kurzbefund.
    }  // ↳ Ende von Table

    // Gebaute Gebote zeigen jede Stimmung am Hofstand und jeden Grund mit seiner Rangfolge.
    static string Rules()  // ↳ Stimmungen und Gründe ohne Zufall.
    {  // ↳ Beginn von Rules
        var v=Valley.NewFarm(263);const string k="tomato";decimal m=v.Game.Value(k,1,1);  // ↳ Hof und Marktwert einer Tomate.
        decimal P(decimal share)=>decimal.Ceiling(m*share*100)/100;  // ↳ Preis als Anteil des Marktwerts, auf den Cent aufgerundet, damit jede Schwelle sicher erreicht ist.
        StandBid Bid(decimal share,string reason="",int likes=0,int fresh=70,int stored=0,double metres=10,int trust=0,int memory=0,int seal=0,int loyal=0)=>  // ↳ Gebot der Gastwirtschaft.
            new(2,3,P(share),metres,fresh,likes,stored,reason){Trust=trust,Memory=memory,Seal=seal,Loyal=loyal};  // ↳ Nur die genannten Einflüsse.
        CustomerVoice Voice(StandBid b,decimal ask){var x=v.StandVoice(b,k,1,1,ask);Check(x!=null&&x.Text!="","keine Stimme");return x!;}  // ↳ Stimme mit Satz.
        string Mood(StandBid b,decimal ask)=>Voice(b,ask).Mood;  // ↳ Stimmung allein.
        string Cause(StandBid b,decimal ask)=>Voice(b,ask).Cause;  // ↳ Grund allein.
        (string Got,string Want)[] moods=[  // ↳ Jede Stimmung am Hofstand.
            (Mood(Bid(2),P(1.2m)),"gern"),(Mood(Bid(2),m),"guenstig"),(Mood(Bid(2),P(.5m)),"guenstig"),(Mood(Bid(1.2m),P(1.16m)),"knapp"),  // ↳ Kauf über, unter und an der Grenze.
            (Mood(Bid(2),P(1.5m)),"happig"),(Mood(Bid(.8m,"Preis zu hoch"),P(.9m)),"teuer"),(Mood(Bid(1.2m,"Preis zu hoch"),P(1.3m)),"markt"),  // ↳ Anderthalbfaches und Verzicht.
            (Mood(Bid(1.2m,"Preis zu hoch"),P(1.5m)),"wucher"),(Mood(Bid(1.2m,"Etat zu klein"),P(1.1m)),"etat"),(Mood(Bid(1.2m,"Vorrat reicht"),P(1.1m)),"satt"),  // ↳ Wucher, Etat, Vorrat.
            (Mood(Bid(1.2m),0),"knapp"),(Mood(Bid(1),0),"guenstig"),(Mood(Bid(1.6m),0),"happig")];  // ↳ Ohne eigenen Preis zahlt jeder Haushalt sein Gebot.
        foreach(var (got,want) in moods)Check(got==want,$"Stimmung {got} statt {want}");  // ↳ Jede Lage.
        Check(v.StandVoice(Bid(1.2m,"Kein Zugang"),k,1,1,P(1.1m))==null&&v.StandVoice(Bid(1.2m),"nichts",1,1,P(1.1m))==null,"ohne Weg oder Ware stumm");  // ↳ Kein Satz ohne Weg zum Stand.
        (string Got,string Want)[] causes=[  // ↳ Rangfolge der Gründe.
            (Cause(Bid(2,likes:21,fresh:90),P(1.2m)),"liebling"),(Cause(Bid(2,fresh:90),P(1.2m)),"frisch"),(Cause(Bid(2),P(1.2m)),"-"),  // ↳ Lieblingsware vor Frische, ohne Grund.
            (Cause(Bid(2,seal:12,fresh:90),P(1.2m)),"siegel"),(Cause(Bid(2,seal:10,fresh:90),P(1.2m)),"siegel"),(Cause(Bid(2,loyal:6,trust:3,memory:4),P(1.2m)),"vertrauen"),  // ↳ Gleichstand für den früheren Grund.
            (Cause(Bid(.8m,"Preis zu hoch",stored:2,metres:44),P(.9m)),"weg"),(Cause(Bid(.8m,"Preis zu hoch",stored:3,metres:40),P(.9m)),"vorrat"),  // ↳ Fußweg und Vorrat.
            (Cause(Bid(.8m,"Preis zu hoch",fresh:30),P(.9m)),"alt"),(Cause(Bid(.8m,"Preis zu hoch",trust:-2,memory:-4),P(.9m)),"vorsicht"),  // ↳ Alte Ware und Misstrauen.
            (Cause(Bid(1.2m,likes:21,stored:3),P(1.16m)),"liebling"),(Cause(Bid(1.2m,stored:3),P(1.16m)),"vorrat"),(Cause(Bid(1.2m,"Preis zu hoch",likes:21),P(1.5m)),"-")];  // ↳ An der Grenze beides, Wucher ohne Grund.
        foreach(var (got,want) in causes)Check(got==want,$"Grund {got} statt {want}");  // ↳ Jeder Grund.
        Check(Voice(Bid(2,likes:21),P(1.2m)).Text==Voice(Bid(2,likes:21),P(1.2m)).Text&&VoiceTable.All.Any(l=>l.Text==Voice(Bid(2,fresh:90),P(1.2m)).Text&&l.Cause=="frisch"),"Satz passt zum Grund");  // ↳ Fester Satz zum Grund.
        // An der Haustür nach dem Aufschlag der Dorfrunde: Lieblingsware, gewöhnliche Lieferung, kein Bedarf und zu wenig Geld.
        var lot=new Lot(0,"egg",1,1,v.F.Day,v.F.Day);string plain=Valley.Content.Goods.Keys.First(x=>Valley.Produce(x)&&!v.Favorite(2,x)&&v.Seal(x)+v.Focus(x)==0);  // ↳ Beispielstück und eine Ware ohne Vorliebe.
        Check(v.DoorVoice(2,lot,"") is {Mood:"gern",Cause:"liebling"}&&v.DoorVoice(2,new Lot(0,plain,1,1,v.F.Day,v.F.Day),"") is {Mood:"tuer"}&&  // ↳ Mit und ohne Vorliebe.
            v.DoorVoice(2,lot,"Bedarf für heute gedeckt") is {Mood:"satt"}&&v.DoorVoice(2,lot,"Vorrat voll") is {Mood:"satt"}&&v.DoorVoice(2,lot,"Etat zu klein") is {Mood:"etat"},"an der Haustür");  // ↳ Bedarf und Etat.
        return $"{moods.Length} Lagen, {causes.Length} Gründe, Haustür nach Aufschlag";  // ↳ Kurzbefund.
    }  // ↳ Ende von Rules

    // Echte Gebote am Hofstand: Jeder Preis über der Zahlungsbereitschaft bleibt zu teuer, jeder darunter bringt einen Kauf.
    // Die Schwellen stimmen mit dem Gedächtnis überein, und Stimmen ändern weder Gebot noch Spielstand.
    static string Series()  // ↳ Preisreihe an einem neuen Hof.
    {  // ↳ Beginn von Series
        var v=Valley.NewFarm(263);int stand=Stand(v);FarmFixtures.Stock(v,"tomato",3);FarmFixtures.Stock(v,"egg",3);v=Reload(v);  // ↳ Hof mit Stand, Tomaten und Eiern.
        string before=Bytes(v);int asked=0;var seen=new HashSet<string>();  // ↳ Spielstand vor allen Anfragen.
        foreach(var (k,n) in new[]{("tomato",1),("tomato",3),("egg",2)}){  // ↳ Zwei Waren, mehrere Mengen.
            decimal market=v.Game.Value(k,1,n);var free=v.Bids(stand,k,1,n,0);  // ↳ Marktwert und Gebote ohne Vorgabe.
            Check(free.Count==4,"vier Gebote · "+k);  // ↳ Jeder Haushalt bietet.
            foreach(var b in free){  // ↳ Jeder Haushalt.
                for(int step=1;step<=40;step++){  // ↳ Vierzig Preise bis zum Dreifachen des Gebots.
                    decimal ask=Math.Max(.01m,Euro.Round(Math.Max(b.Limit,.2m)*step/(decimal)13.3));asked++;  // ↳ Stückpreis der Reihe.
                    var bid=v.Bids(stand,k,1,n,ask).Single(x=>x.Person==b.Person);var voice=v.StandVoice(bid,k,1,n,ask);  // ↳ Gebot und Stimme zu diesem Preis.
                    if(bid.Reason=="Kein Zugang"){Check(voice==null,"stumm ohne Weg");continue;}  // ↳ Ohne Weg kein Satz.
                    Check(voice!=null&&bid.Limit==b.Limit,$"Gebot hängt nicht vom Preis ab · {k} {b.Person}");  // ↳ Die Grenze bleibt dieselbe.
                    seen.Add(voice!.Mood);  // ↳ Gehörte Stimmung.
                    if(ask>bid.Limit)Check(voice.Group>=2,$"über der Zahlungsbereitschaft {voice.Mood} · {Euro.Show(ask)} > {Euro.Show(bid.Limit)}");  // ↳ Nie zufrieden, nie knapp.
                    if(bid.Accepts)Check(voice.Group<=1,$"Kauf als {voice.Mood} · {Euro.Show(ask)}");  // ↳ Ein Kauf ist nie zu teuer.
                    bool fair=ask*n*100<=market*Valley.FairShare,dear=ask*n*100>=market*Valley.DearShare;  // ↳ Schwellen des Gedächtnisses.
                    if(bid.Accepts)Check(voice.Mood=="guenstig"==fair&&voice.Mood=="happig"==dear,$"Schwellen des Gedächtnisses · {voice.Mood} · {Euro.Show(ask*n)} zu {Euro.Show(market)}");  // ↳ Dieselben Grenzen.
                }  // ↳ Ende der Preise
            }  // ↳ Ende der Haushalte
        }  // ↳ Ende der Waren
        Check(Bytes(v)==before,"Stimmen ändern den Spielstand");  // ↳ Anfragen buchen nichts.
        // Gedächtnis: Eine günstige Stimme wird zur Erinnerung „fairer Preis“, eine happige zu „sehr viel bezahlt“.
        foreach(var (paid,kind) in new[]{(1.00m,"guenstig"),(1.50m,"teuer")}){  // ↳ Genau an beiden Schwellen.
            var x=ValleyStore.Decode(ValleyStore.Encode(v));decimal worth=x.Game.Value("tomato",1,1),price=decimal.Ceiling(worth*paid*100)/100;  // ↳ Marktwert und Preis an der Schwelle.
            x.MemorizePrice(3,"tomato",worth,price);  // ↳ Wie nach einem Verkauf am Hofstand.
            var b=new StandBid(3,3,worth*2,10,70,0,0,"");string mood=x.StandVoice(b,"tomato",1,1,price)!.Mood;  // ↳ Stimme zu demselben Preis.
            Check(Kinds(x,3).Contains(kind+"/tomato")&&mood==(kind=="guenstig"?"guenstig":"happig"),$"Gedächtnis und Stimme · {kind} · {mood}");  // ↳ Stimme und Erinnerung gehören zusammen.
        }  // ↳ Ende der Schwellen
        // Nach dem Laden dieselben Sätze, die Anzeige bleibt ohne Wirkung auf Gebote.
        var again=Reload(v);string Said(Valley x)=>string.Join("|",x.StandVoices(stand,"tomato",1,1,.5m).Select(s=>s.Household+s.Mood+s.Cause+s.Text));  // ↳ Alle Stimmen zu einem Preis.
        Check(Said(again)==Said(v)&&Said(v)!="","nach dem Laden andere Sätze");  // ↳ Dieselbe Lage, derselbe Satz.
        Check(again.Bids(stand,"tomato",1,1,.5m).SequenceEqual(v.Bids(stand,"tomato",1,1,.5m)),"Gebote nach dem Laden");  // ↳ Unveränderte Gebote.
        return $"{asked} Preise, {seen.Count} Stimmungen, Schwellen wie im Gedächtnis, Spielstand unverändert";  // ↳ Kurzbefund.
    }  // ↳ Ende von Series

    // Zusage am Hofstand: die Meldung trägt den Satz, das Stimmenbuch merkt die Stimme, je Tag und Ware die letzte.
    static string Sale()  // ↳ Zwei Zusagen an einem Tag.
    {  // ↳ Beginn von Sale
        var v=Valley.NewFarm(263);int stand=Stand(v);v.F.Money+=200;FarmFixtures.Stock(v,"tomato",3);v=Reload(v);  // ↳ Hof mit Stand und drei Tomaten.
        var bid=v.Bids(stand,"tomato",1,1,0).First(b=>b.Accepts);decimal worth=v.Game.Value("tomato",1,1),ask=Math.Min(bid.Limit,worth);  // ↳ Höchstens der Marktwert.
        Check(bid.Limit>worth*1.05m,$"höchstes Gebot über dem Marktwert · {Euro.Show(bid.Limit)} zu {Euro.Show(worth)}");  // ↳ Sonst klängen beide Zusagen gleich.
        var heard=v.StandVoices(stand,"tomato",1,1,ask).Single(x=>x.Household==bid.Person);  // ↳ Stimme wie auf der Karte des Haushalts.
        var t=v.PersonalOffer(stand,"tomato",1,1,false,ask,bid.Person)!;var r=v.Ship(t);Yes(r,"Zusage");  // ↳ Zusage an diesen Haushalt.
        Check(heard.Mood=="guenstig"&&r.Message.EndsWith($"   „{heard.Text}“",StringComparison.Ordinal),"Satz in der Meldung · "+r.Message);  // ↳ Die Meldung trägt den Satz.
        Check(v.S.Voices?.Notes is [{} note]&&note==new VoiceNote(v.F.Day,bid.Person,"tomato","stand",heard.Mood,heard.Cause),"Stimmenbuch nach der Zusage");  // ↳ Genau eine Stimme.
        v=Wait(v);  // ↳ Übergabe am Stand.
        Check(Kinds(v,bid.Person).Contains("guenstig/tomato"),"günstige Stimme ohne fairen Preis im Gedächtnis");  // ↳ Stimme und Erinnerung stimmen überein.
        var second=v.Bids(stand,"tomato",1,1,0).Single(b=>b.Person==bid.Person);Check(second.Accepts,"zweites Gebot · "+second.Reason);  // ↳ Derselbe Haushalt bietet noch.
        var u=v.PersonalOffer(stand,"tomato",1,1,false,second.Limit,bid.Person)!;var r2=v.Ship(u);Yes(r2,"zweite Zusage");  // ↳ Diesmal zum eigenen Gebot.
        var last=v.S.Voices!.Notes.Single();  // ↳ Je Tag, Haushalt, Ware und Ort zählt die letzte Stimme.
        Check(last.Mood!=heard.Mood&&last.Mood is "knapp" or "guenstig" or "happig"&&r2.Message.Contains('„'),"zweite Stimme ersetzt die erste · "+last.Mood);  // ↳ Neue Stimme an derselben Stelle.
        v=Wait(v);Check(Reload(v).S.Voices!.Notes.Single()==last,"Stimmenbuch nach dem Laden");  // ↳ Bytegenau gespeichert.
        // Markt und Sträuße ohne Haushaltsgebot sprechen nicht.
        var market=v.S.Sites.First(s=>s.Kind=="market");FarmFixtures.Stock(v,"tomato",1);  // ↳ Fachmarkt im Dorf und eine Tomate.
        if(v.Offer(market.Id,"tomato",1,1) is {} m){var rm=v.Ship(m);Yes(rm,"Markt");Check(!rm.Message.Contains('„')&&v.S.Voices!.Notes.Count==1,"Markt ohne Stimme");v=Wait(v);}  // ↳ Kein Satz und kein Eintrag.
        return $"Zusage mit Satz „{heard.Text}“, zweite Zusage {last.Mood}, Markt ohne Stimme";  // ↳ Kurzbefund.
    }  // ↳ Ende von Sale

    // Haustür: die Vorschau im Haushaltsbuch nennt dieselbe Stimme wie die Übergabe, die Meldung im Tagebuch trägt den Satz.
    static string Door()  // ↳ Eine Dorfrunde zur Gastwirtschaft.
    {  // ↳ Beginn von Door
        var v=Valley.NewFarm(263);const int person=2;FarmFixtures.Stock(v,"egg",2);v=Reload(v);  // ↳ Eier sind Lieblingsware der Gastwirtschaft.
        var lot=v.DoorLots("egg").First();var preview=v.DoorVoice(person,"egg",lot);  // ↳ Vorschau zur Charge der Dorfrunde.
        Check(preview is {Mood:"gern",Cause:"liebling",Way:"tuer"}&&v.DoorVoice(person,"egg")==preview,"Vorschau an der Haustür · "+preview?.Mood);  // ↳ Lieblingsware mit Aufschlag.
        Check(v.DoorVoice(person,"tomato",lot)==null&&v.DoorVoice(7,"egg")==null,"fremde Charge oder Person");  // ↳ Keine Stimme zu einer fremden Charge.
        var plan=v.PlanFreight(new(0,Valley.Village,1,Lot:lot.Id,Mask:1<<(person-2)));Check(plan.CanStart,"Dorfrunde · "+plan.Reason);  // ↳ Ein Ei für die Gastwirtschaft.
        Yes(v.Send(plan),"Dorfrunde");Until(v,()=>v.S.Voices?.Notes.Any(n=>n.Way=="tuer")==true,"Übergabe an der Haustür");  // ↳ Bis zur Übergabe.
        var note=v.S.Voices!.Notes.Single(n=>n.Way=="tuer");  // ↳ Stimme der Übergabe.
        Check(note==new VoiceNote(v.F.Day,person,"egg","tuer",preview!.Mood,preview.Cause),"Stimme bei der Übergabe");  // ↳ Dieselbe Stimme wie in der Vorschau.
        Check(v.S.Journal.Any(j=>j.Contains("Stück übergeben",StringComparison.Ordinal)&&j.EndsWith($"„{preview.Text}“",StringComparison.Ordinal)),"Satz im Tagebuch");  // ↳ Die Meldung der Übergabe trägt den Satz.
        v=Wait(v);  // ↳ Rückweg zum Hof.
        return $"Haustür „{preview.Text}“ in Vorschau und Übergabe";  // ↳ Kurzbefund.
    }  // ↳ Ende von Door

    // Wochenblick: diese Woche, vorige Woche, nach zwei Wochen leer, ältere Stimmen fallen beim nächsten Eintrag heraus.
    static string Weeks()  // ↳ Zwei Wochen mit einem Hof.
    {  // ↳ Beginn von Weeks
        var v=Valley.NewFarm(263);int stand=Stand(v);v.F.Money+=200;FarmFixtures.Stock(v,"tomato",2);v=Reload(v);  // ↳ Hof mit Stand.
        Check(v.VoicesOf("tomato").Empty&&v.S.Voices==null,"leerer Wochenblick");  // ↳ Vor der ersten Stimme fehlt das Buch.
        var bid=v.Bids(stand,"tomato",1,1,0).First(b=>b.Accepts);Yes(v.Ship(v.PersonalOffer(stand,"tomato",1,1,false,bid.Limit,bid.Person)!),"Zusage");v=Wait(v);  // ↳ Eine Zusage zum Gebot.
        var first=v.VoicesOf("tomato");int group=VoiceTable.Group(v.S.Voices!.Notes[0].Mood);  // ↳ Wochenblick nach der Zusage.
        Check(first.Now[group]==1&&first.Now.Sum()==1&&first.Before.Sum()==0&&first.Recent.Count==1&&first.Recent[0].Text!="","diese Woche");  // ↳ Eine Stimme in dieser Woche.
        Check(v.VoicesOf("egg").Empty,"andere Ware ohne Stimme");  // ↳ Der Blick gilt je Ware.
        for(int i=0;i<HouseholdBook.Week;i++)v=Night(v);  // ↳ Eine Woche später.
        var later=v.VoicesOf("tomato");Check(later.Now.Sum()==0&&later.Before[group]==1&&later.Recent[0].Text==first.Recent[0].Text,"vorige Woche");  // ↳ Derselbe Satz eine Woche später.
        for(int i=0;i<HouseholdBook.Week;i++)v=Night(v);  // ↳ Zwei Wochen später.
        Check(v.VoicesOf("tomato").Empty&&v.S.Voices!.Notes.Count==1,"nach zwei Wochen leer");  // ↳ Der Eintrag bleibt bis zur nächsten Stimme.
        FarmFixtures.Stock(v,"tomato",1);var again=v.Bids(stand,"tomato",1,1,0).First(b=>b.Accepts);  // ↳ Neue Ware, neues Gebot.
        Yes(v.Ship(v.PersonalOffer(stand,"tomato",1,1,false,again.Limit,again.Person)!),"neue Zusage");v=Wait(v);  // ↳ Neue Stimme.
        Check(v.S.Voices!.Notes is [{} fresh]&&fresh.Day==v.F.Day,"alte Stimmen fallen heraus");  // ↳ Nur die neue bleibt.
        // Gegenproben im Stimmenbuch.
        var good=v.S.Voices.Notes[0];  // ↳ Gültiger Eintrag als Vorlage.
        void Damage(string what,Func<VoiceNote,VoiceNote> change)=>Rejected(v,what,w=>w.S.Voices!.Notes[0]=change(w.S.Voices!.Notes[0]));  // ↳ Ein veränderter Eintrag.
        Damage("unbekannte Stimmung",n=>n with{Mood="begeistert"});  // ↳ Unbekannte Stimmung.
        Damage("Stimmung der Haustür am Hofstand",n=>n with{Way="stand",Mood="tuer"});  // ↳ Stimmung gehört zum anderen Ort.
        Damage("Grund passt nicht",n=>n with{Mood="gern",Cause="weg"});  // ↳ Abschlag bei einem gern gemachten Kauf.
        Damage("fremde Person",n=>n with{Household=7});  // ↳ Kein Haushalt.
        Damage("Tag in der Zukunft",n=>n with{Day=v.F.Day+1});  // ↳ Noch nicht gesagt.
        Damage("unbekannte Ware",n=>n with{K="gold"});  // ↳ Keine Ware des Hofs.
        Damage("unbekannter Ort",n=>n with{Way="markt"});  // ↳ Weder Hofstand noch Haustür.
        Rejected(v,"doppelte Stimme",w=>w.S.Voices!.Notes.Add(w.S.Voices.Notes[0]));  // ↳ Zweimal dieselbe Stelle.
        Rejected(v,"ungeordnete Tage",w=>w.S.Voices!.Notes.Add(w.S.Voices.Notes[0] with{Day=1,Household=w.S.Voices.Notes[0].Household==2?3:2}));  // ↳ Älterer Tag hinter einem jüngeren.
        Rejected(v,"leeres Buch",w=>w.S.Voices!.Notes.Clear());  // ↳ Ein leeres Buch wird nie gespeichert.
        string[] wares=[..Valley.Content.Goods.Keys.Where(Valley.Produce)];  // ↳ Alle Waren des Hofs für viele verschiedene Einträge.
        Rejected(v,"über der Obergrenze",w=>{w.S.Voices!.Notes.Clear();foreach(var k in wares)for(int id=2;id<=5;id++)foreach(var way in new[]{"stand","tuer"})w.S.Voices.Notes.Add(good with{K=k,Household=id,Way=way,Mood="satt",Cause="-"});});  // ↳ Mehr als 512 Einträge.
        Check(wares.Length*8>VoiceTable.Cap,"zu wenige Waren für die Obergrenze");  // ↳ Die Gegenprobe überschreitet die Grenze wirklich.
        return $"Wochenblick über zwei Wochen, alte Stimmen fallen heraus";  // ↳ Kurzbefund.
    }  // ↳ Ende von Weeks
}  // ↳ Ende von CustomerVoiceTests
