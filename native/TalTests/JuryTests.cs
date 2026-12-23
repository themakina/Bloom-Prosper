using Bloom;  // ↳ Gemeinsame Typen des Kerns
using Tal;  // ↳ Talsimulation mit Dorfschau und Jury

// BP-094.20 · Urteile der Jury bei der Dorfschau. Die Probe rechnet die Ansicht einer Wertung nach, prüft die Tabelle mit
// allen erreichbaren Wertungen jeder Ware, die Gewichte und die Versprechen der Sätze mit Wertung und Hebel. Dazu bleibt
// das Urteil einer echten Wertung fest, bucht nichts und ist nach dem Laden gleich. Kurzlauf: Tal.Tests --jury.
static class JuryTests  // ↳ Kernprobe der Urteile
{  // ↳ Beginn von JuryTests
    static void Check(bool ok,string context){  // ↳ Bricht mit dem Prüfpunkt ab
        if(!ok)throw new InvalidOperationException("Urteile der Jury · "+context);  // ↳ Meldung mit Kontext
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine erfolgreiche Spielhandlung
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichern und Laden mit Bytevergleich

    internal static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        Views();  // ↳ Zustand, Wertung und Hebel an Beispielen
        var (rows,fewest,longest)=Catalogue();  // ↳ Tabelle gegen alle erreichbaren Wertungen
        Weights();  // ↳ Wahl genau nach Gewicht
        string first=FirstVerdict();  // ↳ Urteil einer echten Wertung
        Console.WriteLine($"OK JURYURTEILE · {rows} Sätze für {ShowBook.Classes.Count} Schauklassen, je Ware, Zustand und Wertung mindestens {fewest} zur Wahl, "+  // ↳ Marker der Kernprobe
            $"jede Zeile erreichbar, Versprechen nachgerechnet, höchstens {longest} Zeichen, erste Wertung: „{first}“, gleich nach dem Laden, ohne Zufallszug und Buchung");  // ↳ Mit dem ersten Urteil als Beleg
    }  // ↳ Ende von Run

    // Zustand, Wertung, Hebel, Abstand und nächste Medaille an festen Punkten der Wertungsregel.
    static void Views(){  // ↳ Ansicht einer Wertung nachrechnen
        Check(JuryBook.View(new(2,100,true,true),true)==new JuryView("pracht","hundert","",0,""),"volle Punktzahl");  // ↳ 55+30+10+5
        Check(JuryBook.View(new(2,100,true,false),true)==new JuryView("pracht","gold","",0,""),"Gold ohne Hebel");  // ↳ 95 Punkte
        Check(JuryBook.View(new(1,100,true,false),true)==new JuryView("gut","silber","guete",5,"Gold"),"Silber mit Güte als Hebel");  // ↳ 80 Punkte, Güte fehlt mit 15
        Check(JuryBook.View(new(2,60,false,false),true)==new JuryView("gut","silber","frische",10,"Gold"),"Gleichstand von Frische und Saison");  // ↳ 75 Punkte, Frische geht vor
        Check(JuryBook.View(new(2,70,false,false),true)==new JuryView("gut","silber","saison",7,"Gold"),"Saison als Hebel");  // ↳ 78 Punkte, Saison fehlt mit 10
        Check(JuryBook.View(new(2,70,false,false),false)==new JuryView("gut","silber","frische",7,"Gold"),"Ware ohne Saison");  // ↳ Saisonpunkte sind nicht erreichbar
        Check(JuryBook.View(new(0,40,true,false),true)==new JuryView("alt","teilnahme","guete",7,"Bronze"),"alte Ware der Güte B");  // ↳ 48 Punkte
        Check(JuryBook.View(new(0,60,true,false),true)==new JuryView("einfach","bronze","guete",15,"Silber"),"einfache Ware");  // ↳ 55 Punkte
        Check(JuryBook.View(new(2,84,true,false),true).State=="gut"&&JuryBook.View(new(2,85,true,false),true).State=="pracht","Grenze zur Pracht");  // ↳ Ab 85 % Frische
        Check(JuryBook.View(new(2,49,true,false),true).State=="alt"&&JuryBook.View(new(0,50,true,false),true).State=="einfach","Grenze zum alten Stück");  // ↳ Unter 50 % Frische
        var one=new JuryView("gut","silber","guete",1,"Gold");  // ↳ Ein fehlender Punkt
        Check(JuryBook.Fill("Bis {naechste} fehlten {punkte}.",one)=="Bis Gold fehlten 1 Punkt."&&  // ↳ Einzahl
              JuryBook.Fill("{punkte}",one with{Missing=12})=="12 Punkte","Platzhalter");  // ↳ Mehrzahl
    }  // ↳ Ende von Views

    // Jede Ware jeder Klasse mit jeder erreichbaren Wertung: Güte, Frische von 1 bis 100 %, Saison, falls die Ware eine hat,
    // und benannte Sorte. Je Ansicht braucht es drei Befunde, davon einen zu Klasse oder Ware, und drei Urteile. Jede Zeile
    // muss vorkommen. Ein Satz mit Wertung und Hebel verspricht die nächste Medaille, wenn nur dieser Teil besser wäre:
    // eine Gütestufe mehr bei Silber und Bronze, Premium bei Teilnahme, volle Frische oder Saisonware.
    static (int Rows,int Fewest,int Longest) Catalogue(){  // ↳ Tabelle gegen alle Wertungen
        var all=JuryBook.All;  // ↳ Alle Sätze
        Check(all.Count>=200,$"zu wenige Sätze: {all.Count}");  // ↳ Mindestumfang des Pakets
        HashSet<JuryLine> reached=[];  // ↳ Zeilen, die eine Wertung trifft
        int fewest=int.MaxValue,longest=0;  // ↳ Kleinste Auswahl und längstes Urteil
        foreach(var c in ShowBook.Classes)foreach(string k in c.Items){  // ↳ Jede Ware jeder Klasse
            bool seasonal=Valley.Content.Goods[k].Season.Length>0;  // ↳ Saisonware ist nur mit Saison möglich
            Dictionary<(string,string,string),JuryView> views=[];  // ↳ Verschiedene Ansichten der Ware
            for(int grade=0;grade<3;grade++)for(int fresh=1;fresh<=100;fresh++)  // ↳ Güte und Frische
                foreach(bool season in seasonal?new[]{false,true}:[false])foreach(bool named in new[]{false,true}){  // ↳ Saison und Sorte
                    var score=new ShowScore(grade,fresh,season,named);  // ↳ Mögliche Wertung
                    var view=JuryBook.View(score,seasonal);  // ↳ Was die Jury abliest
                    views.TryAdd((view.State,view.Medal,view.Lever),view);  // ↳ Je Ansicht ein Beispiel
                    if(view.Lever=="")continue;  // ↳ Gold verspricht nichts
                    foreach(var (row,_) in JuryBook.Candidates(JuryPart.Urteil,k,c.Key,view))  // ↳ Urteile dieser Wertung
                        if(row.Conditions.Contains(view.Medal+":"+view.Lever))  // ↳ Satz mit Wertung und Hebel
                            Check(Better(score,view.Medal,view.Lever).Medal>score.Medal,$"Versprechen gebrochen: {k} · {grade}/{fresh}/{season}/{named} · {row.Text}");  // ↳ Nur dieser Teil besser ergibt die nächste Medaille
                }  // ↳ Ende der Wertungen
            foreach(var view in views.Values){  // ↳ Jede Ansicht der Ware
                var findings=JuryBook.Candidates(JuryPart.Befund,k,c.Key,view);  // ↳ Mögliche Befunde
                var verdicts=JuryBook.Candidates(JuryPart.Urteil,k,c.Key,view);  // ↳ Mögliche Urteile
                string at=$"{c.Key} · {k} · {view.State} · {view.Medal} · {view.Lever}";  // ↳ Ort für die Meldung
                Check(findings.Count>=3&&findings.Any(f=>f.Row.Fit(k,c.Key)>0),"zu wenige Befunde: "+at);  // ↳ Drei Befunde, einer zu Klasse oder Ware
                Check(verdicts.Count>=3,"zu wenige Urteile: "+at);  // ↳ Drei Urteile
                foreach(var (row,_) in findings.Concat(verdicts))reached.Add(row);  // ↳ Getroffene Zeilen merken
                fewest=Math.Min(fewest,Math.Min(findings.Count,verdicts.Count));  // ↳ Kleinste Auswahl
                longest=Math.Max(longest,findings.Max(f=>f.Row.Text.Length)+1+verdicts.Max(u=>JuryBook.Fill(u.Row.Text,view).Length));  // ↳ Längster Absatz aus Befund und Urteil
            }  // ↳ Ende der Ansichten
        }  // ↳ Ende der Waren
        var lost=all.Where(r=>!reached.Contains(r)).Select(r=>r.Text).ToList();  // ↳ Zeilen ohne passende Wertung
        Check(lost.Count==0,"nie erreichbar: "+string.Join(" | ",lost));  // ↳ Jede Zeile kommt vor
        Check(longest<=JuryBook.Longest*2+1,$"Absatz zu lang: {longest}");  // ↳ Zwei Sätze mit Leerzeichen
        return (all.Count,fewest,longest);  // ↳ Zahlen für den Marker
    }  // ↳ Ende von Catalogue
    // Dieselbe Wertung, wenn nur der Hebel besser wäre, so wie es die Sätze mit Wertung und Hebel sagen.
    static ShowScore Better(ShowScore s,string medal,string lever)=>lever switch{  // ↳ Verbesserte Wertung
        "guete"=>s with{Grade=medal=="teilnahme"?2:s.Grade+1},  // ↳ Premium bei Teilnahme, sonst eine Stufe
        "frische"=>s with{Fresh=100},  // ↳ Ganz frisch
        _=>s with{Season=true}};  // ↳ Als Saisonware

    // Die Wahl folgt genau den Gewichten: Jede Stelle von 0 bis zur Summe trifft eine Zeile, jede Zeile so oft wie ihr Gewicht.
    static void Weights(){  // ↳ Gewichte und Verteilung
        foreach(var (cls,k,score) in new[]{("wurzel","radish",new ShowScore(2,100,true,false)),("frucht","tomato",new ShowScore(1,100,true,false)),  // ↳ Gold und Silber
            ("kraut","lavender",new ShowScore(0,57,false,false)),("glas","jam",new ShowScore(2,95,true,false)),("tier","wolle",new ShowScore(1,30,true,false))})  // ↳ Einfach, Gold im Glas, alte Wolle
            foreach(var part in new[]{JuryPart.Befund,JuryPart.Urteil}){  // ↳ Beide Teile
                var view=JuryBook.View(score,Valley.Content.Goods[k].Season.Length>0);  // ↳ Ansicht der Wertung
                var list=JuryBook.Candidates(part,k,cls,view);  // ↳ Passende Sätze mit Gewicht
                foreach(var (row,weight) in list){  // ↳ Gewicht jeder Zeile
                    int fit=row.Fit(k,cls);  // ↳ Ware, Klasse oder allgemein
                    Check(weight==(fit==2?JuryBook.Precise:fit==1?JuryBook.Classed:1)*JuryBook.Condition(row,view),$"Gewicht {k}: {row.Text}");  // ↳ Ware vierfach, Klasse doppelt, mal Bedingung
                }  // ↳ Ende der Zeilen
                int total=list.Sum(c=>c.Weight);  // ↳ Summe der Gewichte
                Dictionary<string,int> hits=[];  // ↳ Treffer je Satz
                for(uint roll=0;roll<total*3;roll++){  // ↳ Drei volle Durchläufe
                    string text=JuryBook.Pick(part,k,cls,view,roll)!.Text;  // ↳ Gewählter Satz
                    hits[text]=hits.GetValueOrDefault(text)+1;  // ↳ Zählen
                }  // ↳ Ende der Würfe
                Check(list.All(c=>hits.GetValueOrDefault(c.Row.Text)==3*c.Weight),$"Verteilung {k} {part}");  // ↳ Genau nach Gewicht
            }  // ↳ Ende der Teile
        var gold=JuryBook.View(new ShowScore(2,100,true,false),true);  // ↳ Gold ohne Hebel
        Check(JuryBook.Candidates(JuryPart.Urteil,"carrot","wurzel",gold).All(c=>c.Row.Conditions.Contains("gold")),"nur Goldsätze bei Gold");  // ↳ Keine Sätze über fehlende Punkte
        var full=JuryBook.View(new ShowScore(2,100,true,true),true);  // ↳ Volle Punktzahl
        Check(JuryBook.Candidates(JuryPart.Urteil,"carrot","wurzel",full).All(c=>c.Row.Conditions.Contains("hundert")),"volle Punktzahl hat eigene Sätze");  // ↳ Kein gewöhnliches Gold
        Check(JuryBook.Candidates(JuryPart.Befund,"carrot","wurzel",gold).Any(c=>c.Row.Fit("carrot","wurzel")==2)&&  // ↳ Satz zur Möhre
              JuryBook.Candidates(JuryPart.Befund,"carrot","wurzel",gold).Any(c=>c.Row.Fit("carrot","wurzel")==1),"Ware verdrängt die Klasse nicht");  // ↳ Klassensätze bleiben wählbar
    }  // ↳ Ende von Weights

    // Die erste Medaille eines Hofs bekommt ein Urteil aus passenden Sätzen. Das Lesen ändert nichts am Spielstand,
    // verbraucht keinen Zufallszug und ergibt nach Speichern und Laden denselben Absatz. Über viele Schautage erscheint
    // jeder passende Befund und jedes passende Urteil.
    static string FirstVerdict(){  // ↳ Urteil einer echten Wertung
        var v=ShowTests.Farm(7);  // ↳ Hof am ersten Schautag
        Ok(v.EnterShow("wurzel",ShowTests.Supply(v,"radish",2)));  // ↳ Frische Radieschen der Güte Premium einreichen
        var e=v.ShowEntries.Single();  // ↳ Die Wertung
        var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;  // ↳ Spielstand und Zufallszüge vorher
        string text=v.JuryVerdict(e);  // ↳ Urteil lesen
        Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,"Lesen ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
        var view=JuryBook.View(v.ShowScoreOf(e),true);  // ↳ Gold mit frischer Ware
        var findings=JuryBook.Candidates(JuryPart.Befund,"radish","wurzel",view).Select(c=>c.Row.Text).ToList();  // ↳ Passende Befunde
        var verdicts=JuryBook.Candidates(JuryPart.Urteil,"radish","wurzel",view).Select(c=>JuryBook.Fill(c.Row.Text,view)).ToList();  // ↳ Passende Urteile
        Check(view.Medal=="gold"&&findings.Any(f=>verdicts.Any(u=>text==f+" "+u)),"Urteil passt nicht zur Wertung: "+text);  // ↳ Befund und Urteil aus der Tabelle
        Check(Reload(v).JuryVerdict(e)==text&&v.JuryVerdict(e)==text,"Urteil nach dem Laden anders");  // ↳ Fest je Hof, Tag und Klasse
        HashSet<string> seen=[];  // ↳ Gezeigte Absätze
        for(int day=7;day<=7*400;day+=7)seen.Add(v.JuryVerdict(e with{Day=day}));  // ↳ Dieselbe Wertung an 400 Schautagen
        Check(findings.All(f=>seen.Any(s=>s.StartsWith(f+" ",StringComparison.Ordinal)))&&verdicts.All(u=>seen.Any(s=>s.EndsWith(" "+u,StringComparison.Ordinal))),  // ↳ Jeder Satz kommt vor
            "nicht alle Sätze erscheinen");  // ↳ Meldung
        Check(v.JuryVerdict(e with{Class="preis"})==""&&v.JuryVerdict(e with{Item="unbekannt"})=="","Unbekannte Klasse oder Ware");  // ↳ Ohne Urteil statt Fehler
        return text;  // ↳ Beleg für den Marker
    }  // ↳ Ende von FirstVerdict
}  // ↳ Ende von JuryTests
