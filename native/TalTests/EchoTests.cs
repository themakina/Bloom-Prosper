using Bloom;  // ↳ Gemeinsame Typen des Kerns
using Tal;  // ↳ Talsimulation mit Talbote, Lieferverträgen und Anfragen

// BP-087.03 · Echo der Lieferungen im Talboten. Die Probe prüft die Tabelle gegen Betriebe, gefragte Waren, Jahreszeiten,
// Jahre, Namen, Feste und gesperrte Wörter, die Gewichte der Wahl und echte Lieferungen auf einem neuen Hof: Abholungen
// aus Lieferverträgen und eine gelieferte Anfrage. Am Morgen danach steht das Echo an der Stelle der Nachricht aus dem
// Dorf, mit derselben Platzregel. Andere Warenbelege, ältere Lieferungen und Höfe ohne Dorfplatz bleiben ohne Echo.
// Lesen verbraucht keinen Zufallszug, bucht nichts und ergibt nach dem Laden dieselbe Zeile. Kurzlauf: Tal.Tests
// --lieferechos.
static class EchoTests  // ↳ Kernprobe der Echos der Lieferungen
{  // ↳ Beginn von EchoTests
    static void Check(bool ok,string context){  // ↳ Bricht mit dem Prüfpunkt ab
        if(!ok)throw new InvalidOperationException("Echo der Lieferungen · "+context);  // ↳ Meldung mit Kontext
    }  // ↳ Ende von Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine erfolgreiche Spielhandlung
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichern und Laden mit Bytevergleich
    static void Done(Valley v){  // ↳ Wartet, bis die Arbeit erledigt ist
        for(int steps=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;steps++){Check(steps<600,"Arbeit hängt");v.Advance(15/Valley.ClockRate);}  // ↳ Viertelstunden in Spielminuten
    }  // ↳ Ende von Done

    internal static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        var (rows,fewest)=Catalogue();  // ↳ Tabelle und Erreichbarkeit
        Weights();  // ↳ Wahl nach Gewicht
        var deal=Contracts();  // ↳ Abholungen aus Lieferverträgen
        var request=Request();  // ↳ Eine gelieferte Anfrage
        Console.WriteLine($"OK ECHO DER LIEFERUNGEN · {rows} Echos für {Valley.Content.Buyers.Count} Betriebe, neue bis ins {OccasionTable.LastYear}. Jahr, je Ware, Jahreszeit und Jahr mindestens {fewest} Sätze, jede Zeile erreichbar, "+  // ↳ Marker der Kernprobe, mit dem letzten Jahr neuer Echos
            $"nach {deal.Rounds} Abholungen an {deal.Shown} Morgen im Talboten ohne verdrängte Meldung, erste: „{deal.First}“, Jahreszeit vom Liefertag, "+  // ↳ Belege aus den Abholungen
            $"nach der Anfrage {request}, andere Belege ohne Echo, gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Jede Zeile gehört zu einem Betrieb mit Ort im Talboten, nennt keine Person, kein Fest und kein gesperrtes Wort und
    // kommt für eine gefragte Ware vor. Jede gefragte Ware hat in jeder Jahreszeit und jedem Jahr genug Echos, ab dem
    // zweiten Jahr auch eines aus dem laufenden Jahr. Die Abholer der Betriebe ergeben wieder ihren Betrieb.
    static (int Rows,int Fewest) Catalogue(){  // ↳ Zahl der Zeilen und kleinste Auswahl
        var all=EchoBook.All;  // ↳ Geprüfte Tabelle
        Check(all.Count>=200,$"zu wenige Echos: {all.Count}");  // ↳ Mindestumfang des Pakets
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit den Abholern der Betriebe
        List<string> owners=[..Valley.Content.Buyers.Values.Select(b=>b.Name)];  // ↳ Namen an den Betrieben, etwa beim Abholen
        foreach(var (id,_) in Valley.Content.Buyers){  // ↳ Jeder Betrieb
            Check(NewsBook.Places.Contains(EchoBook.Place(id)),"Betrieb ohne Ort im Talboten: "+id);  // ↳ Ort wie bei den Nachrichten aus dem Dorf
            Check(EchoBook.BuyerOf(v.Courier(new Offer{Buyer=id}).Id)==id,"Abholer gehört nicht zum Betrieb: "+id);  // ↳ Dieselbe Zuordnung wie beim Abholen
            Check(all.Count(r=>r.Buyer==id)>=35,"zu wenige Echos für "+id);  // ↳ Jeder Betrieb erzählt genug
        }  // ↳ Ende der Betriebe
        Check(EchoBook.BuyerOf(0)==null&&EchoBook.BuyerOf(1)==null&&EchoBook.Place("schmiede")=="","Hof und Hilfe sind kein Betrieb");  // ↳ Nur die vier Abholer
        foreach(var r in all){  // ↳ Jede Zeile
            string? why=NewsTests.Forbidden(r.Text)??owners.Where(n=>r.Text.Contains(n,StringComparison.Ordinal)).Select(n=>"nennt „"+n+"“").FirstOrDefault();  // ↳ Dieselbe Sperre wie für die Nachrichten, dazu die Namen der Betriebe
            Check(why==null,why+": "+r.Text);  // ↳ Keine Namen, Feste, Bauten, gesperrten Wörter oder Zahlen
            Check(!r.Text.StartsWith(EchoBook.Place(r.Buyer),StringComparison.Ordinal),"Ort doppelt: "+r.Text);  // ↳ Der Ort steht nur im Kopf
            Check(RequestBook.All.All(o=>o.Text!=r.Text),"Echo wiederholt einen Anlass: "+r.Text);  // ↳ Am Morgen danach steht nicht derselbe Satz wie unter der Anfrage
        }  // ↳ Ende der Zeilen
        HashSet<RequestOccasion> reached=[];  // ↳ Zeilen, die mindestens einmal in Frage kommen
        int fewest=int.MaxValue;  // ↳ Kleinste Auswahl
        foreach(var (id,buyer) in Valley.Content.Buyers)foreach(var k in buyer.Wants)for(int season=0;season<4;season++)for(int year=1;year<=OccasionTable.LastYear+2;year++){  // ↳ Betrieb, Ware, Jahreszeit, alle Jahre mit eigenen Echos und zwei danach
            var list=EchoBook.Candidates(id,k,season,year);  // ↳ Auswahl für diese Lieferung
            foreach(var (row,_) in list)reached.Add(row);  // ↳ Merkt erreichbare Zeilen
            string at=$"{id} · {k} · Jahreszeit {season} · Jahr {year}";  // ↳ Ort eines Fehlers
            Check(list.All(c=>c.Row.From<=year&&c.Row.Seasons.Contains(season)&&c.Row.Fit(k)>=0),"unpassendes Echo: "+at);  // ↳ Nur freigeschaltete und passende Zeilen
            Check(list.Count(c=>c.Row.Fit(k)==0)>=5,"weniger als fünf allgemeine Echos: "+at);  // ↳ Abwechslung auch für Waren ohne eigene Sätze
            if(year>1)Check(list.Any(c=>c.Row.From==Math.Min(year,OccasionTable.LastYear)),"ohne Echo des laufenden Jahres: "+at);  // ↳ Die Geschichte des Jahres ist immer dabei
            fewest=Math.Min(fewest,list.Count);  // ↳ Kleinste Auswahl
        }  // ↳ Ende von Betrieb, Ware, Jahreszeit und Jahr
        var lost=all.Where(r=>!reached.Contains(r)).Select(r=>r.Buyer+": "+r.Text).ToList();  // ↳ Zeilen, die nie erscheinen würden
        Check(lost.Count==0,"nie erreichbar: "+string.Join(" | ",lost));  // ↳ Tote Zeilen fallen auf
        Check(fewest>=5,$"zu wenig Abwechslung: {fewest}");  // ↳ Mindestens fünf Sätze in jeder Lage, auch für eine neue Ware ohne eigene Zeile
        return (all.Count,fewest);  // ↳ Belege für den Marker
    }  // ↳ Ende von Catalogue

    // Die Wahl folgt genau den Gewichten der Anlässe: genaue Zeilen vierfach, das laufende Jahr doppelt. Jede Stelle trifft
    // eine Zeile, jede Zeile so oft wie ihr Gewicht. Eine Ware mit eigenen Sätzen verdrängt die Sätze ihrer Klasse.
    static void Weights(){  // ↳ Prüft Gewicht und Verteilung
        foreach(var (id,k,season,year) in new[]{("mill","radish",0,1),("inn","carp",2,2),("market","lavender",1,3),("cafe","egg",0,4),("inn","pea",3,1)}){  // ↳ Typische Lieferungen
            var list=EchoBook.Candidates(id,k,season,year);  // ↳ Passende Echos
            int total=list.Sum(c=>c.Weight),story=Math.Min(year,OccasionTable.LastYear);  // ↳ Summe der Gewichte und doppelt zählendes Jahr
            foreach(var (row,weight) in list)  // ↳ Gewicht je Zeile
                Check(weight==(row.Fit(k)>0?OccasionTable.Precise:1)*(row.From==story?OccasionTable.Current:1),$"Gewicht {id} {k}: {row.Text}");  // ↳ Wie bei den Anlässen
            Dictionary<string,int> hits=[];  // ↳ Treffer je Satz
            for(uint roll=0;roll<total*3;roll++){string text=EchoBook.Pick(id,k,season,year,roll)!;hits[text]=hits.GetValueOrDefault(text)+1;}  // ↳ Drei volle Umläufe
            Check(list.All(c=>hits.GetValueOrDefault(c.Row.Text)==3*c.Weight),$"Verteilung {id} {k}");  // ↳ Jeder Satz genau nach Gewicht
        }  // ↳ Ende der Lieferungen
        Check(EchoBook.Candidates("mill","radish",0,1).All(c=>c.Row.Fit("radish")!=1)&&EchoBook.Candidates("mill","carrot",0,1).Any(c=>c.Row.Fit("carrot")==1),"Ware verdrängt die Klasse");  // ↳ Radieschen mit eigenen Sätzen, Möhren mit der Klasse
        Check(EchoBook.Pick("schmiede","radish",0,1,7)==null,"Echo für fremden Betrieb");  // ↳ Ein fremder Betrieb liefert keinen Satz
    }  // ↳ Ende von Weights

    // Nach jedem Morgen mit Echo: Das Echo kommt aus der Auswahl für Betrieb, Ware, Jahreszeit und Jahr des Liefertags,
    // steht an Stelle der Nachricht aus dem Dorf und genau dann im Talboten, wenn dort Platz ist. Liefert, ob es zu sehen ist.
    static bool Morning(Valley v,string buyer,string k,int day,int season,int year,string at){  // ↳ Gemeinsame Prüfung für Abholung und Anfrage
        Check(v.EchoDelivery()==(buyer,k,day),at+" · Lieferung nicht erkannt: "+v.EchoDelivery());  // ↳ Betrieb, Ware und Liefertag aus dem Beleg
        string echo=v.DeliveryEcho(),place=EchoBook.Place(buyer)+" · ";  // ↳ Zeile des Talboten und ihr Ort
        Check(echo.StartsWith(place,StringComparison.Ordinal)&&EchoBook.Candidates(buyer,k,season,year).Any(c=>place+c.Row.Text==echo),at+" · Echo passt nicht zur Lieferung: "+echo);  // ↳ Satz aus der Auswahl des Liefertags
        Check(v.VillageNews()==echo,at+" · Echo nicht an Stelle der Nachricht: "+v.VillageNews());  // ↳ Vorrang vor Wetter und Wetterlage
        var lines=v.Edition().ToList();int taken=NewsTests.Taken(v);  // ↳ Ausgabe und Zeilen darüber
        var core=v.F.World.News.Take(4).ToList();int crop=core.Any(Valley.HarvestLine)?1:0;int count=core.Count==0?2:core.Count;  // ↳ Meldungen des Kerns
        bool fits=taken+count-crop<4;  // ↳ Dieselbe Regel wie für die Nachricht aus dem Dorf
        Check(lines.Contains(echo)==fits&&(!fits||lines.IndexOf(echo)==taken),at+$" · Echo falsch platziert ({taken} Zeilen darüber, {count} Meldungen): "+string.Join(" | ",lines));  // ↳ Unter Kopfzeilen und Termin
        if(core.Count>0)Check(lines.Count==taken+(fits?1:0)+NewsTests.Trim(core,4-taken-(fits?1:0)).Count,at+" · Echo verdrängt eine Meldung: "+string.Join(" | ",lines));  // ↳ Höchstens die Erntezeile weicht, wie bei der Nachricht
        return fits;  // ↳ Im Talboten zu sehen
    }  // ↳ Ende von Morning

    // Sechs Einzelabholungen der Mühle nacheinander. Die erste liegt auf dem letzten Frühlingstag, ihr Echo steht am ersten
    // Sommermorgen und kommt aus den Frühlingssätzen. Am ersten Morgen prüft die Probe Lesen, Laden und Belege ohne Echo,
    // am Tag nach jedem Echo steht wieder eine Nachricht aus dem Dorf.
    static (int Rounds,int Shown,string First) Contracts(){  // ↳ Abholungen, sichtbare Echos und das erste Echo
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit Dorfplatz
        Check(v.VillageLife&&v.EchoDelivery()==null&&v.DeliveryEcho()=="","neuer Hof mit Echo");  // ↳ Ohne Lieferung kein Echo
        int rounds=6,shown=0;string first="";  // ↳ Zähler und Beleg
        for(int round=0;round<rounds;round++){  // ↳ Eine Abholung je Runde
            int lead=round==0?v.F.Options.Length-v.F.Date:2;  // ↳ Erste Abholung am letzten Frühlingstag, danach nach zwei Tagen
            var q=v.DealQuote("radish",new(1,Valley.DealEvery){Start=lead==Valley.DealLead?null:lead},quantity:2);  // ↳ Ein Termin mit zwei Radieschen
            Yes(v.SignDeal(q));  // ↳ Vertrag mit dem Betrieb, der Radieschen fragt
            while(v.F.Day<q.First)Yes(v.Finish());  // ↳ Bis zum Morgen des Abholtags
            FarmFixtures.Stock(v,"radish",q.Units);  // ↳ Frische Ware für den Abend
            int season=v.F.Season,year=v.F.Year;  // ↳ Jahreszeit und Jahr des Liefertags
            if(round==0)Check(v.F.Date==v.F.Options.Length&&season==0,"erste Abholung nicht am letzten Frühlingstag");  // ↳ Ausgangslage der Kalenderprobe
            Yes(v.Finish());  // ↳ Abholung am Abend, danach der nächste Morgen
            string at=$"Abholung {round+1} an Tag {q.First}";  // ↳ Ort eines Fehlers
            Check(v.S.Flow?.Receipts.FirstOrDefault(e=>e.Purpose=="Anfrage") is {} receipt&&receipt.Day==q.First&&receipt.Goods.Sum(g=>g.N)==q.Units,at+" · kein Warenbeleg der Abholung");  // ↳ Die Abholung wurde gebucht
            bool fits=Morning(v,q.Buyer,"radish",q.First,season,year,at);  // ↳ Echo am Morgen danach
            if(fits){shown++;if(first=="")first=v.DeliveryEcho();}  // ↳ Zählt sichtbare Echos
            if(round==0){  // ↳ Erster Sommermorgen mit dem Echo des Frühlings
                Check(v.F.Season==1&&EchoBook.Candidates(q.Buyer,"radish",0,year).Any(c=>v.DeliveryEcho().EndsWith(" · "+c.Row.Text,StringComparison.Ordinal)),"Echo nicht aus dem Frühling");  // ↳ Es gilt der Liefertag
                Ignored(v,q.First);  // ↳ Andere Belege bleiben ohne Echo
            }  // ↳ Ende des ersten Morgens
            Yes(v.Finish());  // ↳ Der Tag nach dem Echo
            string news=v.VillageNews();  // ↳ Wieder eine Nachricht aus dem Dorf
            Check(v.EchoDelivery()==null&&v.DeliveryEcho()==""&&NewsBook.All.Any(r=>r.Line==news),at+" · Echo am zweiten Morgen: "+news);  // ↳ Das Echo gilt nur einen Morgen
        }  // ↳ Ende der Runden
        Check(shown>0,$"kein Echo im Talboten nach {rounds} Abholungen");  // ↳ Mindestens ein sichtbares Echo
        return (rounds,shown,first);  // ↳ Belege für den Marker
    }  // ↳ Ende von Contracts

    // Lesen bucht nichts und zieht nichts, nach dem Laden steht dasselbe Echo da. Ein Beleg mit anderem Zweck, ohne Abholer
    // eines Betriebs, ohne Ware oder von vorgestern ergibt kein Echo. Ein Hof ohne Dorfplatz bekommt nie eines.
    static void Ignored(Valley v,int day){  // ↳ Prüft Lesen, Laden und fremde Belege
        var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;string echo=v.DeliveryEcho();  // ↳ Spielstand, Züge und Echo vorher
        _=v.Edition().ToList();_=v.VillageNews();_=v.EchoDelivery();  // ↳ Alles lesen
        Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,"Lesen ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
        var copy=Reload(v);  // ↳ Gespeichert und geladen
        Check(copy.DeliveryEcho()==echo&&copy.VillageNews()==echo&&copy.Edition().SequenceEqual(v.Edition()),"Echo nach dem Laden anders");  // ↳ Gleiche Zeilen
        var receipts=v.S.Flow!.Receipts;int at=receipts.FindIndex(e=>e.Purpose=="Anfrage"&&e.Day==day);var real=receipts[at];  // ↳ Der echte Beleg der Abholung
        foreach(var fake in new[]{real with{Purpose="Markt"},real with{Purpose="Hofstand"},real with{Purpose="Dorfrunde"},real with{Purpose="Verlust"},  // ↳ Andere Zwecke
            real with{Buyer=0},real with{Buyer=1},real with{Goods=[]},real with{Day=day-1}}){  // ↳ Kein Betrieb, keine Ware, zu alt
            receipts[at]=fake;  // ↳ Beleg vorübergehend ersetzen
            Check(v.EchoDelivery()==null&&v.DeliveryEcho()=="",$"Echo aus fremdem Beleg: {fake.Purpose} {fake.Buyer} {fake.Day}");  // ↳ Kein Echo
        }  // ↳ Ende der fremden Belege
        receipts[at]=real;  // ↳ Echter Beleg zurück
        Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.DeliveryEcho()==echo,"Belegprobe hinterlässt Spuren");  // ↳ Alles wie vorher
        var plain=Valley.Create(263);  // ↳ Probenhof ohne Dorfplatz
        plain.S.Flow=v.S.Flow;plain.F.Day=v.F.Day;  // ↳ Dieselben Belege am selben Tag
        Check(plain.DeliveryEcho()==""&&plain.EchoDelivery()==(EchoBook.BuyerOf(real.Buyer),real.Goods[0].K,day),"Hof ohne Dorfplatz mit Echo");  // ↳ Lieferung erkannt, aber kein Echo
    }  // ↳ Ende von Ignored

    // Eine echte Anfrage: Der Hof hat Ware, ein Betrieb fragt an, der Hof liefert, am nächsten Morgen steht das Echo des
    // Betriebs zu dieser Ware. Liefert Betrieb, Ware und Echo für den Marker.
    static string Request(){  // ↳ Lieferung einer Anfrage
        var v=Valley.NewFarm(263,"Probe",false);  // ↳ Neuer Hof mit Dorfplatz
        for(int i=0;i<40&&v.F.World.Open==null;i++){  // ↳ Höchstens vierzig Tage bis zu einer Anfrage
            if(v.F.Bag["radish"].Sum()+v.F.House["radish"].Sum()==0)FarmFixtures.Stock(v,"radish",2);  // ↳ Radieschen fragt die Mühle, die Äpfel des neuen Hofs fragt kein Betrieb
            Yes(v.Finish());  // ↳ Über Nacht kann ein Betrieb anfragen
        }  // ↳ Ende der Tage
        var o=v.F.World.Open??throw new InvalidOperationException("Echo der Lieferungen · keine Anfrage in vierzig Tagen");  // ↳ Die offene Anfrage
        Yes(v.Ship(v.RequestQuote()??throw new InvalidOperationException("Echo der Lieferungen · Anfrage ohne Angebot")));Done(v);  // ↳ Liefern wie über die Werkzeugleiste
        int day=v.F.Day,season=v.F.Season,year=v.F.Year;  // ↳ Liefertag
        Check(v.S.Flow?.Receipts.FirstOrDefault() is {Purpose:"Anfrage"} e&&e.Day==day&&EchoBook.BuyerOf(e.Buyer)==o.Buyer,"Anfrage ohne Warenbeleg des Betriebs");  // ↳ Beleg mit Abholer des Betriebs
        Yes(v.Finish());  // ↳ Nächster Morgen
        Morning(v,o.Buyer,o.K,day,season,year,"Anfrage");  // ↳ Echo am Morgen danach
        return $"({Valley.Content.Goods[o.K].Name}) „{v.DeliveryEcho()}“";  // ↳ Ware und Echo mit dem Ort des Betriebs
    }  // ↳ Ende von Request
}  // ↳ Ende von EchoTests
