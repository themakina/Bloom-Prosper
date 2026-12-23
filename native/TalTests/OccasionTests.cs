using Bloom;  // ↳ Importiert Bloom für Angebot und Spielstand
using Tal;  // ↳ Importiert Tal für Tal, Katalog und Anlässe

// BP-065.30 · Anlässe der Anfragen. Die Probe prüft die Tabelle, die Gewichte, die feste Wahl je Anfrage ohne Buchung
// und dass Jahreszeit und Jahr am Ausgabetag gelten. Kurzlauf: Tal.Tests --anlaesse.
static class OccasionTests  // ↳ Probe der Anlässe unter den Anfragen
{  // ↳ Beginn von OccasionTests
    static void Check(bool ok,string context){  // ↳ Bricht mit Grund ab, wenn eine Erwartung nicht stimmt
        if(!ok)throw new InvalidOperationException("Anlässe der Anfragen · "+context);  // ↳ Meldung mit Kennung der Probe
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ein abgelehnter Spielbefehl bricht die Probe ab
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes

    internal static void Run(){  // ↳ Alle Teile der Probe nacheinander
        var (rows,texts)=Catalogue();  // ↳ Tabelle und Abdeckung
        Weights();  // ↳ Gewichte und Wahl
        string harvest=Harvest();  // ↳ Anlass der ersten echten Anfrage
        Calendar();  // ↳ Ausgabetag und Spieljahr
        Console.WriteLine($"OK ANLÄSSE DER ANFRAGEN · {rows} Anlässe für {Valley.Content.Buyers.Count} Betriebe, je Ware und Jahreszeit mindestens {texts} Sätze, "+  // ↳ Marker für das Register
            $"erste Ernte: „{harvest}“, gleich nach dem Laden, ohne Zufallszug und Buchung, Jahreszeit und Jahr vom Ausgabetag");  // ↳ Nennt den gezeigten Satz
    }  // ↳ Ende von Run

    // Jede Zeile ist erreichbar, jede gefragte Ware hat in jeder Jahreszeit und jedem Jahr genaue und allgemeine Anlässe,
    // Anlässe späterer Jahre bleiben bis dahin verborgen und ab dem zweiten Jahr erzählt jede Anfrage auch das neue Jahr.
    static (int Rows,int Texts) Catalogue(){  // ↳ Liefert Zahl der Zeilen und die kleinste Auswahl
        var all=RequestBook.All;  // ↳ Geprüfte Tabelle
        Check(all.Count>=160,$"zu wenige Anlässe: {all.Count}");  // ↳ Untergrenze des Bestands aus diesem Paket
        HashSet<RequestOccasion> reached=[];  // ↳ Zeilen, die mindestens einmal in Frage kommen
        int fewest=int.MaxValue;  // ↳ Kleinste Zahl verschiedener Sätze je Ware, Jahreszeit und Jahr
        foreach(var (id,buyer) in Valley.Content.Buyers){  // ↳ Jeder Betrieb
            for(int year=1;year<=RequestBook.LastYear;year++){  // ↳ Jedes Jahr mit eigenen Anlässen
                Check(all.Count(r=>r.Buyer==id&&r.From==year&&r.Fit("")==0)>=2,$"{id} hat im Jahr {year} keine zwei allgemeinen Anlässe");  // ↳ Abwechslung auch für Waren ohne eigenen Satz
            }  // ↳ Ende der Jahre
            foreach(var k in buyer.Wants)for(int season=0;season<4;season++)for(int year=1;year<=RequestBook.LastYear+2;year++){  // ↳ Ware, Jahreszeit und fünf Jahre
                var list=RequestBook.Candidates(id,k,season,year);  // ↳ Auswahl für diese Lage
                foreach(var (row,_) in list)reached.Add(row);  // ↳ Merkt erreichbare Zeilen
                string at=$"{id} · {k} · Jahreszeit {season} · Jahr {year}";  // ↳ Ort eines Fehlers
                Check(list.Any(c=>c.Row.Fit(k)>0),"ohne genauen Anlass: "+at);  // ↳ Mindestens ein Satz für Ware oder Klasse
                Check(list.Count(c=>c.Row.Fit(k)==0)>=2,"ohne zwei allgemeine Anlässe: "+at);  // ↳ Mindestens zwei allgemeine Sätze
                Check(list.All(c=>c.Row.From<=year&&c.Row.Seasons.Contains(season)&&c.Row.Fit(k)>=0),"unpassender Anlass: "+at);  // ↳ Nur freigeschaltete und passende Zeilen
                Check(list.Select(c=>c.Row.Text).Distinct().Count()==list.Count,"Satz doppelt in der Auswahl: "+at);  // ↳ Jeder Satz einmal
                if(year>1)Check(list.Any(c=>c.Row.From==Math.Min(year,RequestBook.LastYear)),"ohne Anlass des laufenden Jahres: "+at);  // ↳ Die Geschichte des Jahres ist immer dabei
                fewest=Math.Min(fewest,list.Count);  // ↳ Kleinste Auswahl
            }  // ↳ Ende von Ware, Jahreszeit und Jahr
        }  // ↳ Ende der Betriebe
        var lost=all.Where(r=>!reached.Contains(r)).Select(r=>r.Buyer+": "+r.Text).ToList();  // ↳ Zeilen, die nie gezeigt würden
        Check(lost.Count==0,"nie erreichbar: "+string.Join(" | ",lost));  // ↳ Tote Zeilen fallen auf
        Check(fewest>=3,$"zu wenig Abwechslung: {fewest}");  // ↳ Mindestens drei Sätze in jeder Lage
        return (all.Count,fewest);  // ↳ Zahlen für den Marker
    }  // ↳ Ende von Catalogue

    // Die Wahl folgt genau den Gewichten: Jede Stelle von 0 bis zur Summe trifft eine Zeile, jede Zeile so oft wie ihr Gewicht.
    static void Weights(){  // ↳ Prüft Gewicht und Verteilung
        foreach(var (id,k,season,year) in new[]{("mill","radish",0,1),("mill","radish",2,2),("market","lavender",1,3),("cafe","berry",0,4),("inn","kale",3,2)}){  // ↳ Typische Lagen
            var list=RequestBook.Candidates(id,k,season,year);  // ↳ Passende Anlässe
            int total=list.Sum(c=>c.Weight);  // ↳ Summe der Gewichte
            int story=Math.Min(year,RequestBook.LastYear);  // ↳ Jahr, das doppelt zählt
            foreach(var (row,weight) in list)  // ↳ Gewicht je Zeile
                Check(weight==(row.Fit(k)>0?RequestBook.Precise:1)*(row.From==story?RequestBook.Current:1),$"Gewicht {id} {k}: {row.Text}");  // ↳ Genaue Zeilen vierfach, laufendes Jahr doppelt
            var hits=new Dictionary<string,int>();  // ↳ Treffer je Satz
            for(uint roll=0;roll<total*3;roll++){  // ↳ Drei volle Umläufe der Gewichtsfolge
                string text=RequestBook.Pick(id,k,season,year,roll)!;  // ↳ Wahl für diesen Wurf
                hits[text]=hits.GetValueOrDefault(text)+1;  // ↳ Zählt den Satz
            }  // ↳ Ende der Würfe
            Check(list.All(c=>hits.GetValueOrDefault(c.Row.Text)==3*c.Weight),$"Verteilung {id} {k}");  // ↳ Jeder Satz genau nach Gewicht
        }  // ↳ Ende der Lagen
        Check(RequestBook.Pick("schmiede","radish",0,1,7)==null,"Anlass für fremden Betrieb");  // ↳ Ein fremder Betrieb liefert keinen Satz
        Check(RequestBook.Candidates("mill","lavender",0,1).All(c=>c.Row.Fit("lavender")==0),"genauer Anlass für fremde Ware");  // ↳ Nicht gefragte Ware bekommt nur allgemeine Sätze
        var radish=RequestBook.Candidates("mill","radish",0,1);  // ↳ Radieschen im Frühling des ersten Jahres
        Check(radish.Single(c=>c.Row.Fit("radish")==2).Row.Text=="Zur Brotzeit der Müller gehören frische Radieschen."&&  // ↳ Der genaue Satz zur Ware
              radish.All(c=>c.Row.Fit("radish")!=1),"Ware verdrängt die Klasse");  // ↳ Mit eigenem Satz entfallen die Sätze der Klasse
    }  // ↳ Ende von Weights

    // Die erste echte Anfrage der Mühle nach Radieschen bekommt einen passenden Anlass. Das Lesen ändert nichts am Spielstand,
    // verbraucht keinen Zufallszug und ergibt nach Speichern und Laden denselben Satz.
    static string Harvest(){  // ↳ Liefert den Anlass der ersten Anfrage
        var v=RequestTests.FirstHarvest();  // ↳ Hof mit erster Ernte und offener Anfrage der Mühle
        var o=v.F.World.Open!;  // ↳ Die offene Anfrage
        var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;  // ↳ Stand vor dem Lesen
        string text=v.RequestOccasion(o);  // ↳ Anlass der Anfrage
        Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,"Lesen ändert den Spielstand");  // ↳ Nur lesen, nichts buchen, nicht ziehen
        Check(RequestBook.Candidates("mill","radish",v.F.Season,v.F.Year).Any(c=>c.Row.Text==text),"Anlass passt nicht zur Anfrage: "+text);  // ↳ Satz aus der passenden Auswahl
        Check(text!=Valley.Content.Buyers["mill"].Story||RequestBook.All.Any(r=>r.Text==text),"nur der alte Satz des Betriebs");  // ↳ Satz kommt aus der Tabelle
        Check(Reload(v).RequestOccasion(o)==text&&v.RequestOccasion(o)==text,"Anlass nach dem Laden anders");  // ↳ Gleich nach Laden und bei erneutem Lesen
        HashSet<string> shown=[];  // ↳ Sätze verschiedener Anfragen derselben Lage
        for(int id=1;id<=200;id++)shown.Add(v.RequestOccasion(new Offer{Id=id,N=1,Buyer="mill",K="radish",Until=o.Until}));  // ↳ Zweihundert Nummern
        Check(shown.SetEquals(RequestBook.Candidates("mill","radish",v.F.Season,v.F.Year).Select(c=>c.Row.Text)),"nicht alle Anlässe erscheinen");  // ↳ Jeder passende Satz kommt vor
        Check(v.RequestOccasion(new Offer{Id=1,N=1,Buyer="unbekannt",K="radish",Until=o.Until})=="","Unbekannter Betrieb");  // ↳ Ohne Betrieb kein Anlass
        return text;  // ↳ Für den Marker
    }  // ↳ Ende von Harvest

    // Eine Anfrage vom letzten Sommertag behält ihren Sommeranlass, auch wenn am nächsten Morgen der Herbst beginnt.
    // Im zweiten Jahr kommen die Anlässe des Mühlenladens dazu.
    static void Calendar(){  // ↳ Ausgabetag und Spieljahr
        var v=Valley.Create(263);  // ↳ Neuer Hof
        int length=v.F.Options.Length;  // ↳ Tage je Jahreszeit
        for(int i=0;i<4*length&&!(v.F.Season==1&&v.F.Date==length);i++)Ok(v.Finish());  // ↳ Bis zum letzten Sommertag
        Check(v.F.Season==1&&v.F.Date==length,"letzter Sommertag nicht erreicht");  // ↳ Ausgangslage
        string summer="Zur Brotzeit der Müller gehören frische Radieschen.";  // ↳ Gilt nur im Frühling und Sommer
        Offer? late=null;  // ↳ Anfrage mit dem Sommersatz
        for(int id=1;id<=400&&late==null;id++){  // ↳ Sucht eine Nummer mit diesem Satz
            var o=new Offer{Id=id,N=1,Buyer="mill",K="radish",Until=v.F.Day+2};  // ↳ Heute ausgegeben
            if(v.RequestOccasion(o)==summer)late=o;  // ↳ Gefunden
        }  // ↳ Ende der Suche
        Check(late!=null,"kein Sommeranlass für Radieschen");  // ↳ Satz kommt im Sommer vor
        Ok(v.Finish());  // ↳ Nacht zum ersten Herbsttag
        Check(v.F.Season==2&&v.F.Date==1,"Herbst beginnt nicht");  // ↳ Jahreszeit gewechselt
        Check(v.RequestOccasion(late!)==summer,"Anlass wechselt mit der Jahreszeit");  // ↳ Ausgabetag bleibt maßgeblich
        Check(RequestBook.Candidates("mill","radish",2,1).All(c=>c.Row.Text!=summer),"Sommeranlass im Herbst");  // ↳ Neue Anfragen bekommen Herbstanlässe
        for(int i=0;i<4*length&&v.F.Year<2;i++)Ok(v.Finish());  // ↳ Bis zum ersten Tag des zweiten Jahres
        Check(v.F.Year==2,"zweites Jahr nicht erreicht");  // ↳ Neues Jahr
        HashSet<int> years=[];  // ↳ Jahre der gezeigten Anlässe
        for(int id=1;id<=200;id++){  // ↳ Zweihundert Anfragen
            string text=v.RequestOccasion(new Offer{Id=id,N=1,Buyer="mill",K="radish",Until=v.F.Day+2});  // ↳ Heute ausgegeben
            years.Add(RequestBook.All.Single(r=>r.Buyer=="mill"&&r.Text==text).From);  // ↳ Jahr des Anlasses
        }  // ↳ Ende der Anfragen
        Check(years.SetEquals([1,2]),"im zweiten Jahr fehlen alte oder neue Anlässe: "+string.Join(",",years));  // ↳ Neue Anlässe kommen dazu, alte bleiben
        var copy=Reload(v);  // ↳ Spielstand nach dem Laden
        var probe=new Offer{Id=17,N=1,Buyer="mill",K="radish",Until=v.F.Day+2};  // ↳ Beliebige Anfrage
        Check(copy.RequestOccasion(probe)==v.RequestOccasion(probe),"Anlass nach dem Laden im zweiten Jahr anders");  // ↳ Gleich nach dem Laden
    }  // ↳ Ende von Calendar
}  // ↳ Ende von OccasionTests
