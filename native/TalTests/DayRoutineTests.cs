using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-058.18 · Eigener Tagesablauf je Person. Die Probe prüft auf vier Höfen mit Dorfplatz (Startwerte 263, 1, 3 und 7, auch
// gedrehte Dorfplätze) einen trockenen Arbeitstag aller vier: Leon am Stand mit Hanna als Kundin, Jonas' Mehlrunde mit Korb,
// Idas Café mit Bedienung vor der Tür und Hannas Mittagstisch. Die Auskunft der Figuren folgt dem angezeigten Plan, jeder
// Zehn-Minuten-Stand lässt sich speichern, nach dem Laden gelten dieselben Pläne. Dazu kommen Ruhetage, Regen, Schnee und
// Winter, Markttag, Wanderhändler und ein freigegebener Tagesplan der Dorfplanung mit ihren Gesprächszeilen sowie ältere
// Dörfer ohne Dorfplatz, die keinen eigenen Plan zeigen. Sechs Wochen im Gespräch zeigen den Wechsel zwischen Plan und
// eigenen Sätzen zu Arbeit und Ruhetag, ein Winter die Sätze zur Arbeit im Winter. Der Tagesablauf bucht nichts, Geld und
// Ware bleiben unberührt.
public static class DayRoutineTests  // ↳ Bündelt die Proben zum Tagesablauf.
{  // ↳ Beginn von DayRoutineTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Tagesablauf · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Gewöhnlicher Tageswechsel.
    static int saves;  // ↳ Zählt die geprüften Speicherstände für die Ergebniszeile.
    // Spielt Minute für Minute bis zur Uhrzeit und speichert alle zehn Minuten. Speichern prüft die Ziele der Haushalte.
    static void At(Valley v,int minute){  // ↳ Uhrzeit in Spielminuten.
        while(v.F.Minutes<minute){v.Advance(1/Valley.ClockRate);if((int)(v.F.Minutes+1e-8)%10==0){ValleyStore.Encode(v);saves++;}}  // ↳ Eine Spielminute je Schritt.
    }  // ↳ Ende von At
    static PlanStep Step(Valley v,int id,string what)=>v.TodayPlan(id).FirstOrDefault(s=>s.What==what);  // ↳ Erster Abschnitt dieser Tätigkeit oder leer.
    static bool Has(Valley v,int id,string what)=>v.TodayPlan(id).Any(s=>s.What==what);  // ↳ Kommt die Tätigkeit heute vor?
    static string Talk(Valley v,int id)=>v.ChatLines(id).FirstOrDefault(l=>l.Id=="neighbour")?.Text??"";  // ↳ Zeile über den heutigen Tag.
    static string Plan(Valley v,int id)=>v.PlanTalk(id)??"";  // ↳ Satz zum Tagesplan, auch an Tagen mit eigenem Satz.
    static bool PlanDay(Valley v,int id)=>v.EventToday!=null||(v.F.Day+id)%2==0;  // ↳ Termin oder jeder zweite Tag: der Plan.
    static string Key(Valley v,int id)=>v.OffDuty(id)?"neighbour|rest":v.F.Season==3?"neighbour|winter":"neighbour|work";  // ↳ Anlass wie in DayTalk.
    // Eigene Sätze der Person zu einem Anlass ihres Tags, mit den Namen im Spielstand.
    static HashSet<string> Own(Valley v,int id,string key)=>FriendCards.Card(id).Voice[key].Select(v.TaleText).ToHashSet();  // ↳ Aus Freundschaft.psv.
    static bool AllWork(Valley v)=>!Enumerable.Range(2,4).Any(v.OffDuty);  // ↳ Niemand hat Ruhetag.
    // Morgen eines Tages ohne Termin, an dem der Test passt.
    static void Day(Valley v,Func<Valley,bool> fits,string what){  // ↳ Höchstens zwei Wochen weiter.
        for(int d=0;d<14&&!(fits(v)&&v.EventToday==null);d++)Night(v);  // ↳ Nächster passender Tag.
        Check(fits(v)&&v.EventToday==null,$"{what} · Tag {v.F.Day}");  // ↳ Sonst fehlt der Ausgangspunkt.
    }  // ↳ Ende von Day

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        saves=0;int matched=0,sampled=0,met=0;var stalls=new List<string>();  // ↳ Zähler für die Ergebniszeile.
        foreach(uint seed in new uint[]{263,1,3,7}){  // ↳ Vier Dörfer, auch mit gedrehtem Dorfplatz.
            var v=Valley.NewFarm(seed,"Probe",false);Yes(v.LeadEvents(true));  // ↳ Ohne zufällige Termine des Dorfrats.
            Day(v,AllWork,$"Arbeitstag aller vier · {seed}");v.F.Weather="sun";  // ↳ Trockener Frühlingstag.
            WorkingDay(v,seed,ref matched,ref sampled,ref met,stalls);  // ↳ Berufe, Auskunft, Speichern und Laden.
        }  // ↳ Ende der Dörfer
        Check(met>=2,$"Hanna kauft bei Leon und grüßt ihn · {met} von 4");  // ↳ Die Nachbarn begegnen sich am Stand.
        Check(matched*10>=sampled*9,$"Auskunft folgt dem Plan · {matched} von {sampled}");  // ↳ Höchstens jeder zehnte Blick weicht ab, etwa auf dem Weg zum Fachmarkt.
        var w=Valley.NewFarm(263,"Probe",false);Yes(w.LeadEvents(true));  // ↳ Ein Dorf für Wetter, Ruhetage und Termine.
        string events=Events(w);  // ↳ Markttag und Wanderhändler, zuerst, damit kein Jahreszeitenfest dazwischen liegt.
        Weather(w);  // ↳ Regen und Schnee.
        RestDay(w);  // ↳ Leons Ruhetag.
        Planning(w);  // ↳ Freigegebener Tagesplan der Dorfplanung.
        int winter=Winter(w);  // ↳ Ein Wintertag und zwei Winterwochen im Gespräch.
        Older();  // ↳ Dörfer ohne Dorfplatz.
        string turns=Alternation();  // ↳ Sechs Wochen Plan und eigene Sätze im Wechsel.
        Console.WriteLine($"OK TAGESABLAUF · vier Dörfer mit eigenem Plan je Person, Stand {string.Join(", ",stalls)}, Hanna trifft Leon am Stand in {met} Dörfern, Auskunft folgt dem Plan in {matched} von {sampled} Blicken, Regen, Schnee und Ruhetag, {events}, Winter am Tag {winter} mit eigenen Sätzen zur Arbeit im Winter, {turns}, Dorfplanung geht vor, ältere Dörfer ohne Plan, {saves} Speicherstände");  // ↳ Ergebnis der Probe.
    }  // ↳ Ende von Run

    // Ein Arbeitstag aller vier bei Sonne.
    static void WorkingDay(Valley v,uint seed,ref int matched,ref int sampled,ref int met,List<string> stalls){  // ↳ Prüft den ganzen Tag.
        var hours=v.StallHours();var cafe=v.CafeHours();  // ↳ Öffnungszeiten.
        Check(hours is {}&&cafe is {}&&v.DailyStall is {},$"Stand und Café offen · {seed}");  // ↳ Beides hat am Arbeitstag geöffnet.
        stalls.Add($"{v.DailyStall!.Value.X:0.#}/{v.DailyStall.Value.Z:0.#}");  // ↳ Mitte des Stands für die Ergebniszeile.
        var stand=Step(v,5,"Am Marktstand");  // ↳ Leon hinter dem Stand.
        Check(stand.From==hours!.Value.From&&stand.To==hours.Value.To&&stand.Place=="Marktstand",$"Leon am Stand · {seed} · {v.PlanLine(5)}");  // ↳ Genau die Öffnungszeit.
        Check(Has(v,3,"Bringt Mehl zum Gasthof")&&Has(v,3,"Bringt Mehl ins Café")&&Has(v,3,"In der Mühle"),$"Mehlrunde · {seed} · {v.PlanLine(3)}");  // ↳ Mühle und Runde.
        Check(Has(v,4,"Im Café")&&v.TodayPlan(4).Count(s=>s.What=="Bedient vor dem Café")==2,$"Café mit Bedienung draußen · {seed} · {v.PlanLine(4)}");  // ↳ Vormittags und nachmittags draußen.
        Check(Has(v,2,"Einkauf bei Leon")&&Has(v,2,"In der Gasthofküche")&&Has(v,2,"Mittagstisch am Gasthof")&&Has(v,2,"Abendgäste am Gasthof"),$"Gasthof · {seed} · {v.PlanLine(2)}");  // ↳ Hannas Tag.
        var lines=Enumerable.Range(2,4).Select(v.PlanLine).ToArray();  // ↳ Pläne aller vier.
        Check(lines.Distinct().Count()==4&&lines.All(l=>l.StartsWith("Heute   ·   ",StringComparison.Ordinal)),"Vier verschiedene Pläne · "+string.Join(" | ",lines));  // ↳ Jeder hat seinen eigenen Tag.
        Check(Plan(v,5).StartsWith("Bis ",StringComparison.Ordinal)&&Plan(v,3).StartsWith("Morgens bringe ich Mehl zu ",StringComparison.Ordinal)&&  // ↳ Leon und Jonas nennen ihren Plan.
            Plan(v,4).StartsWith("Das Café hat heute bis ",StringComparison.Ordinal)&&Plan(v,2).StartsWith("Früh kaufe ich ein",StringComparison.Ordinal),  // ↳ Ida und Hanna auch.
            "Gesprächszeilen zum Tag · "+string.Join(" | ",Enumerable.Range(2,4).Select(id=>Plan(v,id))));  // ↳ Nennt alle Zeilen.
        var buy=Step(v,2,"Einkauf bei Leon");var flour=Step(v,3,"Bringt Mehl zum Gasthof");  // ↳ Zwei Begegnungen am Vormittag.
        // Der Morgen beginnt nach dem Schlafen um sieben, alle gehen dann erst los. Deshalb kurz vor Ende von Hannas Einkauf.
        At(v,buy.To-8);if(v.Companion(v.S.People[2])==v.S.People[5])met++;  // ↳ Hanna steht neben Leon am Stand.
        At(v,(flour.From+flour.To)/2);  // ↳ Mitte des ersten Gangs der Mehlrunde.
        Check(v.Whereabouts(v.S.People[3])=="Bringt Mehl zum Gasthof"&&v.CarriesFlour(v.S.People[3]),$"Jonas mit Mehl am Gasthof · {seed} · {v.Whereabouts(v.S.People[3])}");  // ↳ Korb bei der Übergabe.
        var before=Enumerable.Range(2,4).Select(v.PlanLine).ToArray();  // ↳ Pläne vor dem Laden.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Bytegenau gleich nach dem Laden.
        Check(Enumerable.Range(2,4).Select(v.PlanLine).SequenceEqual(before),"Gleiche Pläne nach dem Laden");  // ↳ Der Plan ist zustandslos.
        while(v.F.Minutes<1200){  // ↳ Bis zum Abend.
            At(v,(int)(v.F.Minutes+1e-8)+10);  // ↳ Zehn Minuten weiter.
            int now=(int)(v.F.Minutes+1e-8);  // ↳ Aktuelle Spielminute.
            foreach(var a in v.S.People.Skip(2)){  // ↳ Die vier Haushalte.
                var step=v.TodayPlan(a.Id).FirstOrDefault(s=>now>=s.From&&now<s.To);  // ↳ Abschnitt zu dieser Minute.
                if(step.What==null||now-step.From<30||a.Next!=null||a.Jobs.Count>0&&!v.Indoors(a))continue;  // ↳ Nur wer angekommen ist und seit einer halben Stunde dort sein soll.
                sampled++;if(v.Whereabouts(a)==step.What)matched++;  // ↳ Auskunft und Plan stimmen überein.
            }  // ↳ Ende der Haushalte
            if(now>=hours.Value.To+30)Check(v.DailyStall==null,$"Stand nach Ladenschluss abgebaut · {seed}");  // ↳ Eine halbe Stunde nach Schluss weg.
        }  // ↳ Ende des Tages
    }  // ↳ Ende von WorkingDay

    // Regen und Schnee am selben Arbeitstag.
    static void Weather(Valley v){  // ↳ Wetter verändert Stand, Café und Abendgäste.
        Day(v,AllWork,"Arbeitstag für das Wetter");  // ↳ Alle vier arbeiten.
        v.F.Weather="rain";  // ↳ Regentag.
        Check(v.StallHours() is {} rain&&rain.To-rain.From==270&&!Has(v,4,"Bedient vor dem Café")&&Has(v,2,"In der Gaststube")&&!Has(v,2,"Abendgäste am Gasthof"),  // ↳ Früher einpacken, drinnen bedienen.
            $"Regen · {v.PlanLine(5)} · {v.PlanLine(4)} · {v.PlanLine(2)}");  // ↳ Nennt die Pläne.
        Check(Plan(v,4).EndsWith("Drinnen ist es heute gemütlicher.",StringComparison.Ordinal)&&Plan(v,2).EndsWith("abends drinnen.",StringComparison.Ordinal),"Regen im Gespräch · "+Plan(v,4));  // ↳ Die Zeilen folgen dem Wetter.
        v.F.Weather="snow";  // ↳ Schnee.
        Check(v.StallHours() is {} snow&&snow.To-snow.From==240&&!Has(v,4,"Bedient vor dem Café"),$"Schnee · {v.PlanLine(5)}");  // ↳ Später öffnen, früher schließen.
        v.F.Weather="sun";  // ↳ Zurück zur Sonne.
    }  // ↳ Ende von Weather
    // Ein sonniger Wintertag: Das Mühlrad steht, der Stand öffnet spät, das Café bleibt drinnen. Danach bis zu zwei Wochen
    // Winter im Gespräch.
    static int Winter(Valley v){  // ↳ Spielt bis in den Winter und liefert den ersten geprüften Wintertag.
        for(int d=0;d<60&&!(v.F.Season==3&&!v.OffDuty(3)&&!v.OffDuty(4)&&!v.OffDuty(5)&&v.EventToday==null);d++)Night(v);  // ↳ Höchstens zwei Jahreszeiten weiter.
        v.F.Weather="sun";  // ↳ Klarer Wintertag.
        Check(v.F.Season==3&&Has(v,3,"Schnitzt Löffel")&&!Has(v,3,"In der Mühle")&&v.StallHours() is {} cold&&cold.To-cold.From==240&&!Has(v,4,"Bedient vor dem Café"),  // ↳ Kurzer Stand, Café drinnen.
            $"Winter · {v.PlanLine(3)} · {v.PlanLine(5)}");  // ↳ Nennt die Pläne.
        Check(Plan(v,3).StartsWith("Im Winter steht das Rad still.",StringComparison.Ordinal),"Winter im Gespräch · "+Plan(v,3));  // ↳ Jonas erzählt davon.
        int first=v.F.Day;  // ↳ Für die Ergebniszeile.
        // An den Tagen ohne Plan erzählt jede Person von ihrer Arbeit im Winter, nie mit einem Satz aus dem übrigen Jahr.
        var heard=new HashSet<int>();  // ↳ Personen mit einem Satz zur Arbeit im Winter.
        for(int d=0;d<14;d++){  // ↳ Zwei Winterwochen.
            if(d>0)Night(v);  // ↳ Nächster Tag.
            if(v.F.Season!=3)break;  // ↳ Der Winter ist vorbei.
            for(int id=2;id<=5;id++){  // ↳ Die vier Haushalte.
                if(PlanDay(v,id)){Check(Talk(v,id)==Plan(v,id),$"Plan im Winter · {id} · {Talk(v,id)}");continue;}  // ↳ Wie im übrigen Jahr.
                Check(Own(v,id,Key(v,id)).Contains(Talk(v,id))&&!Own(v,id,"neighbour|work").Contains(Talk(v,id)),$"Eigener Satz im Winter · {id} · {Talk(v,id)}");  // ↳ Kein Satz aus dem übrigen Jahr.
                if(!v.OffDuty(id))heard.Add(id);  // ↳ Satz zur Arbeit im Winter gehört.
            }  // ↳ Ende der Haushalte
        }  // ↳ Ende der Wintertage
        Check(heard.Count==4,$"Alle vier erzählen vom Winter · {heard.Count} · Tag {first} bis {v.F.Day}, Datum {v.F.Date}");  // ↳ Jede Person mindestens einmal.
        return first;  // ↳ Erster geprüfter Wintertag.
    }  // ↳ Ende von Winter

    // Sechs Wochen ab dem ersten Tag: An Termintagen und an jedem zweiten Tag sagt jede Person ihren Plan, sonst einen eigenen
    // Satz zu Arbeit oder Ruhetag aus Freundschaft.psv (BP-058.15). Die Sätze zur Arbeit wechseln je zweiten Tag, die zum
    // Ruhetag je Woche, so hört man von jeder Person alle. Nach dem Laden gilt derselbe Satz. Mit Kurze Wege nennt jede den Plan.
    static string Alternation(){  // ↳ Liefert eine Zusammenfassung.
        var v=Valley.NewFarm(263,"Probe",false);Yes(v.LeadEvents(true));  // ↳ Ein Dorf ohne zufällige Termine des Dorfrats.
        var heard=new Dictionary<(int Id,string Key),HashSet<string>>();int own=0,plans=0;bool reloaded=false;  // ↳ Gehörte eigene Sätze und Zähler.
        for(int day=0;day<42;day++){  // ↳ Sechs Wochen, noch vor dem Winter.
            if(day>0)Night(v);  // ↳ Nächster Tag.
            for(int id=2;id<=5;id++){  // ↳ Die vier Haushalte.
                string talk=Talk(v,id),key=Key(v,id);  // ↳ Zeile im Gespräch und Anlass.
                if(PlanDay(v,id)){Check(talk==Plan(v,id)&&talk!="",$"Plantag · {id} · Tag {v.F.Day} · {talk}");plans++;continue;}  // ↳ Termin oder Plantag.
                Check(Own(v,id,key).Contains(talk),$"Eigener Satz · {id} · Tag {v.F.Day} · {key} · {talk}");  // ↳ Ein Satz aus Freundschaft.psv.
                if(!heard.TryGetValue((id,key),out var set))heard[(id,key)]=set=[];  // ↳ Erster Satz zu diesem Anlass.
                set.Add(talk);own++;  // ↳ Zählt den Satz.
            }  // ↳ Ende der Haushalte
            if(reloaded||own==0)continue;  // ↳ Geladen wird einmal, am ersten Tag mit eigenem Satz.
            var before=Enumerable.Range(2,4).Select(id=>Talk(v,id)).ToArray();  // ↳ Zeilen vor dem Laden.
            v=FarmFixtures.CheckedReload(v,Check);reloaded=true;  // ↳ Bytegenau gleich nach dem Laden.
            Check(Enumerable.Range(2,4).Select(id=>Talk(v,id)).SequenceEqual(before),"Gleiche Sätze nach dem Laden");  // ↳ Der Satz hängt nur an Tag und Person.
        }  // ↳ Ende der Tage
        for(int id=2;id<=5;id++)foreach(var key in new[]{"neighbour|work","neighbour|rest"})  // ↳ Je Person Arbeit und Ruhetag.
            Check(heard.TryGetValue((id,key),out var set)&&set.SetEquals(Own(v,id,key)),$"Alle Sätze gehört · {id} · {key} · {set?.Count}");  // ↳ Die Reihe läuft ganz durch.
        // Mit Kurze Wege bleiben alle tagsüber zu Hause. Der Tag ist ungewohnt, deshalb sagt jede Person ihren Plan.
        Night(v);Day(v,_=>true,"Tag ohne Termin für Kurze Wege");v.F.Weather="sun";  // ↳ Trockener Tag ohne Termin.
        Check(Enumerable.Range(2,4).Any(id=>Talk(v,id)!=Plan(v,id)),"Eigener Satz vor Kurze Wege");  // ↳ Ohne Dorfplan spricht jemand vom eigenen Tag.
        Yes(v.PlanVillage("shelter"));  // ↳ Freigegebener Tagesplan Kurze Wege.
        Check(Enumerable.Range(2,4).All(id=>Talk(v,id)==Plan(v,id)),"Kurze Wege behält den Plan · "+string.Join(" | ",Enumerable.Range(2,4).Select(id=>Talk(v,id))));  // ↳ Kein eigener Satz an diesem Tag.
        return $"{own} eigene Sätze und {plans} Pläne in sechs Wochen im Wechsel, nach dem Laden gleich, alle Sätze zu Arbeit und Ruhetag gehört, mit Kurze Wege der Plan";  // ↳ Zusammenfassung.
    }  // ↳ Ende von Alternation

    // Leons Ruhetag: kein Stand, Markt, Mittag und Café als Gast.
    static void RestDay(Valley v){  // ↳ Zwei Ruhetage je Woche wie beim Lohn.
        Day(v,w=>w.OffDuty(5),"Leons Ruhetag");v.F.Weather="sun";  // ↳ Trocken.
        Check(v.StallHours()==null&&v.DailyStall==null&&v.PlanLine(5).StartsWith("Heute Ruhetag   ·   ",StringComparison.Ordinal)&&v.TodayPlan(5).Any(s=>s.Place=="Markt")&&v.TodayPlan(5).Any(s=>s.Place=="Gasthof"),  // ↳ Selbst Kundschaft am Markt.
            "Ruhetag · "+v.PlanLine(5));  // ↳ Nennt den Plan.
        Check(Plan(v,5).StartsWith("Heute ist mein Ruhetag. Der Stand bleibt zu",StringComparison.Ordinal),"Ruhetag im Gespräch · "+Plan(v,5));  // ↳ Leon erzählt davon.
        if(!v.OffDuty(2))Check(Has(v,2,"Einkauf am Markt")&&!Has(v,2,"Einkauf bei Leon"),"Hanna kauft ohne Stand am Markt · "+v.PlanLine(2));  // ↳ Ohne Stand der Platz vor dem Fachmarkt.
    }  // ↳ Ende von RestDay

    // Markttag und Wanderhändler: Der Termin geht vor, Stand, Café und Mehlrunde weichen ihm aus.
    static string Events(Valley v){  // ↳ Liefert eine Zusammenfassung.
        Yes(v.ScheduleEvent("markttag",v.F.Day+2));Yes(v.ScheduleEvent("haendler",v.F.Day+5));  // ↳ Mit Vorlauf wie in der Clientprobe, über dieselbe Schnittstelle wie die Spielleitung.
        for(int d=0;d<8&&v.EventToday?.Spec.Key!="markttag";d++)Night(v);v.F.Weather="sun";  // ↳ Regen verschiebt den Markttag, deshalb bis zum Termin selbst.
        Check(v.EventToday is {Name:"Markttag"}&&v.StallHours()==null&&v.DailyStall==null,"Am Markttag kein eigener Stand");  // ↳ Der Dorfplatz gehört dem Markt.
        for(int id=2;id<=5;id++)Check(v.TodayPlan(id).Any(s=>s.Place=="Markttag")&&Talk(v,id).StartsWith("Heute ist Markttag. ",StringComparison.Ordinal),$"Markttag · {v.PlanLine(id)} · {Talk(v,id)}");  // ↳ Alle gehen hin und erzählen davon.
        if(!v.OffDuty(4)&&v.CafeHours() is {} cafe)Check(cafe.From>=Step(v,4,"Markttag auf dem Dorfplatz").To,$"Café erst nach dem Markt · {v.PlanLine(4)}");  // ↳ Ida öffnet danach.
        if(!v.OffDuty(3))Check(Step(v,3,"Bringt Mehl zum Gasthof").To<=Step(v,3,"Markttag auf dem Dorfplatz").From,$"Mehl vor dem Markt · {v.PlanLine(3)}");  // ↳ Jonas liefert vorher.
        At(v,1200);  // ↳ Den ganzen Markttag speichern.
        for(int d=0;d<8&&v.EventToday?.Spec.Key!="haendler";d++)Night(v);v.F.Weather="sun";  // ↳ Erster Tag des Wanderhändlers.
        Check(v.EventToday is {Name:"Wanderhändler"},"Wanderhändler da");  // ↳ Am Gasthof.
        for(int id=2;id<=5;id++)Check(Talk(v,id).StartsWith("Heute ist der Wanderhändler da. ",StringComparison.Ordinal),$"Wanderhändler im Gespräch · {Talk(v,id)}");  // ↳ Eigene Zeile für den Händler.
        Check(Talk(v,2).Contains("vor meinem Gasthof",StringComparison.Ordinal),"Hanna empfängt den Händler · "+Talk(v,2));  // ↳ Er steht vor ihrem Haus.
        string stall="ohne Stand am Händlertag";  // ↳ Leon kann Ruhetag haben.
        if(v.StallHours() is {} hours){  // ↳ Leon arbeitet.
            Check(hours.To==Step(v,5,"Wanderhändler am Gasthof").From,$"Leon packt vor dem Händler ein · {v.PlanLine(5)}");  // ↳ Der Stand schließt, wenn er geht.
            stall=$"Stand am Händlertag bis {hours.To/60}:{hours.To%60:00}";  // ↳ Für die Ergebniszeile.
        }  // ↳ Ende des Stands
        if(!v.OffDuty(4)&&v.CafeHours() is {} open)Check(open.To==Step(v,4,"Wanderhändler am Gasthof").From,$"Café schließt vor dem Händler · {v.PlanLine(4)}");  // ↳ Ida geht dann hin.
        At(v,1200);  // ↳ Den ganzen Händlertag speichern.
        return $"Markttag und Wanderhändler mit eigener Zeile, {stall}";  // ↳ Zusammenfassung.
    }  // ↳ Ende von Events

    // Ein freigegebener Tagesplan der Dorfplanung geht dem eigenen Plan vor und steht in der Übersicht.
    static void Planning(Valley v){  // ↳ Bloom Intelligence, Modul Dorfdynamik.
        Night(v);v.F.Weather="sun";var before=v.PlanLine(4);  // ↳ Neuer Tag ohne Plan.
        Yes(v.PlanVillage("social"));  // ↳ Treffen am Gasthof am Nachmittag.
        Check(v.PlanLine(4).Contains(", Dorfplan Treffen am Gasthof",StringComparison.Ordinal)&&v.PlanLine(4)!=before&&v.TodayPlan(4).Any(s=>s.What=="Am Gasthof"),  // ↳ Ida geht zum Treffen.
            $"Dorfplanung geht vor · {before} · {v.PlanLine(4)}");  // ↳ Nennt beide Pläne.
    }  // ↳ Ende von Planning

    // Ältere Dörfer ohne Dorfplatz behalten den gemeinsamen Ablauf und zeigen keinen eigenen Plan.
    static void Older(){  // ↳ Valley.Create wie in den bisherigen Proben.
        var v=Valley.Create(263);  // ↳ Ein Probenhof ohne Dorfleben.
        Check(!v.VillageLife&&v.PlanLine(5)==""&&v.TodayPlan(5).Count==0&&v.NowLine(5)==""&&v.NextStep(5)==""&&v.StallHours()==null&&v.CafeHours()==null&&v.DailyStall==null,  // ↳ Nichts Neues.
            "Ältere Dörfer ohne eigenen Plan");  // ↳ Der gemeinsame Ablauf bleibt.
    }  // ↳ Ende von Older
}  // ↳ Ende von DayRoutineTests
