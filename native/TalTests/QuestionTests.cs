using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Warum-Fragen über den Betrieb (BP-091.08): Jede Antwort beginnt bei ihrem Ausgangswert, jede Zeile ändert ihn um
// ihren Betrag, und die Summe endet auf den Cent bei dem Wert, den der Kern für diesen Bereich rechnet: Ergebnis wie
// im Hofbuch, Marktpreis wie im Handel, Ausgaben der Haushalte bei dir wie im Haushaltsbuch, freie Aufträge wie unter
// Personal, Wasserbilanz wie in der Übersicht, Vertragssaldo wie im Dorfhandel, freie Plätze wie im Lager und
// Kühlkosten wie in der Abrechnung. Jede Zeile nennt einen Rat, jeder Ort und jede Person gibt es wirklich. Die Fragen
// ändern den Spielstand nicht, und ein geladener Hof gibt dieselben Antworten. Läuft mit Tal.Tests --ursachen und im
// vollen Kernlauf nach CauseTests.
static class QuestionTests  // ↳ Definiert die Klasse QuestionTests
{  // ↳ Beginn von QuestionTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Warum-Fragen · "+detail);}  // ↳ Bricht mit dem Namen der Probe ab.
    static void Work(Valley v,Result r){  // ↳ Wartet einen angenommenen Auftrag ab.
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Rückt in kleinen Schritten vor, bis der Hof frei ist.
    }  // ↳ Ende von Work
    static int answers;  // ↳ Zahl der geprüften Antworten.
    static readonly HashSet<object> farms=new(ReferenceEqualityComparer.Instance);  // ↳ Befragte Höfe, jeder einmal gezählt.
    static readonly SortedSet<string> staffReasons=new(StringComparer.Ordinal);  // ↳ Gründe, die die Frage zum Personal genannt hat.
    static readonly SortedSet<string> coldStates=new(StringComparer.Ordinal);  // ↳ Zustände der Kühlzellen in den Antworten.
    static readonly SortedSet<string> directions=new(StringComparer.Ordinal);  // ↳ Richtungen der Ergebnisfrage.
    static readonly SortedSet<string> folds=new(StringComparer.Ordinal);  // ↳ Sammelzeilen, die mit Detail aufgegangen sind.
    static readonly SortedSet<string> customerStates=new(StringComparer.Ordinal);  // ↳ Was die Kundschaft gezeigt hat: Rückgang, Ruhe, Absage, Fachmarkt.

    // Alles, was eine Antwort zeigt, als ein Text. Zwei Antworten sind gleich, wenn ihr Text gleich ist.
    static string Text(FarmQuestion q)=>string.Join(" | ",new[]{q.Key,q.Title,q.Ask,q.Answer,$"{q.Level}",q.Unit,q.StartLabel,$"{q.Start}",q.TotalLabel,$"{q.Total}",  // ↳ Frage, Antwort, Ausgangswert und Ergebnis.
        q.Target,q.Value,q.Subject,string.Join(",",q.Subjects),$"{q.Site}",q.Person,q.Fix,$"{q.From}-{q.To}"}  // ↳ Ziel, Auswahl, Ort, Person, Rat und Zeitraum.
        .Concat(q.Parts.Select(p=>$"{p.Label}={p.Amount}@{p.Site}/{p.Person}:{p.Advice}[{string.Join(";",p.Detail.Select(d=>$"{d.Label}={d.Amount}"))}]")));  // ↳ Jede Zeile mit Betrag, Ort, Person, Rat und Detail.
    // Betrag einer Zeile, auch wenn sie in einer Sammelzeile steht.
    static decimal Line(FarmQuestion q,string label)=>q.Parts.Where(p=>p.Label==label).Sum(p=>p.Amount)+  // ↳ Eigene Zeile.
        q.Parts.Where(p=>p.Label.StartsWith("Übrige ",StringComparison.Ordinal)).SelectMany(p=>p.Detail).Where(d=>d.Label==label).Sum(d=>d.Amount);  // ↳ Oder im Detail der Sammelzeile.

    // Prüft eine Antwort gegen die Rechnung ihres Bereichs. span ist der Zeitraum der Ergebnisfrage.
    static void Answer(Valley v,FarmQuestion q,int span,string when){  // ↳ Definiert die Aktion Answer
        string at=$"{q.Key} {when}";  // ↳ Kennung für Fehlermeldungen.
        Check(q.Balanced,$"{at}: {q.Start} + {string.Join(" + ",q.Parts.Select(p=>p.Amount))} ergibt nicht {q.Total}");  // ↳ Die Zeilen gehen auf den Cent auf.
        Check(Valley.QuestionTarget(q.Target)&&q.Title!=""&&q.Ask.EndsWith('?')&&q.Answer!=""&&q.Value!=""&&q.Fix!=""&&q.TotalLabel!=""&&q.Level is >=0 and <=3,  // ↳ Frage, Antwort, Rat und Ziel sind vollständig.
            $"{at}: Frage, Antwort, Rat oder Ziel fehlt · {q.Ask} · {q.Target}");  // ↳ Nennt Frage und Ziel.
        Check(q.Start==0||q.StartLabel!="",$"{at}: Ausgangswert ohne Namen");  // ↳ Ein Ausgangswert trägt einen Namen.
        Check(q.Parts.Count<=6&&q.Parts.All(p=>p.Label!=""&&p.Advice!=""&&p.Detail.All(d=>d.Label!="")),$"{at}: Zeile ohne Namen oder Rat");  // ↳ Höchstens sechs Zeilen, jede mit Rat.
        bool Place(int site)=>site==0||v.By(site)!=null;  // ↳ Ein Ort existiert auf dem Hof.
        bool Someone(string key)=>key==""||v.Crew.Any(w=>w.Key==key);  // ↳ Eine Person arbeitet auf dem Hof.
        Check(Place(q.Site)&&q.Parts.All(p=>Place(p.Site)),$"{at}: Ort gibt es nicht");  // ↳ Jeder Sprung führt zu einem echten Ort.
        Check(Someone(q.Person)&&q.Parts.All(p=>Someone(p.Person)),$"{at}: Person gibt es nicht");  // ↳ Jede Person ist angestellt.
        Check(q.Subjects.Count==0?q.Subject=="":q.Subjects.Contains(q.Subject),$"{at}: Auswahl {q.Subject} nicht in der Liste");  // ↳ Die Auswahl stammt aus der Liste.
        if(q.Parts.Any(p=>p.Detail.Count>0&&(p.Label.StartsWith("Übrige ",StringComparison.Ordinal)||p.Label.Contains(" weitere ",StringComparison.Ordinal))))folds.Add(q.Key);  // ↳ Merkt die Frage mit Sammelzeile.
        switch(q.Key){  // ↳ Vergleich mit der Rechnung des Bereichs.
            case "result":{  // ↳ Ergebnis wie im Hofbuch.
                var now=v.Earnings(span);var both=v.Earnings(2*span);  // ↳ Zeitraum und beide Zeiträume.
                Check(q.Total==now.Result&&q.Start==both.Result-now.Result&&q.From==now.From&&q.To==now.To,$"{at}: {q.Start} → {q.Total} statt {both.Result-now.Result} → {now.Result}");  // ↳ Endet beim Ergebnis des Hofbuchs.
                decimal revenue=2*now.Revenue-both.Revenue;  // ↳ Änderung der Erlöse gegen die Vorperiode.
                Check(Line(q,"Erlöse aus Verkäufen")==revenue,$"{at}: Erlöse {Line(q,"Erlöse aus Verkäufen")} statt {revenue}");  // ↳ Die Zeile der Erlöse stimmt mit dem Bericht.
                Check(Line(q,"Lohn ohne Zuordnung")==-(2*now.IdleLabour-both.IdleLabour),$"{at}: Lohn ohne Zuordnung");  // ↳ Ebenso der Lohn ohne Ware.
                int from=Math.Max(v.BooksSince,v.F.Day-2*span+1),to=v.F.Day-span;  // ↳ Vorperiode, die mit dem Hofbuch beginnt.
                Check((q.StartLabel=="Ohne Vorperiode")==(to<from)&&q.Answer.Contains("Die Tage davor sind kürzer",StringComparison.Ordinal)==(to>=from&&to-from+1<span),$"{at}: Vorperiode {from} bis {to} · {q.Answer}");  // ↳ Eine kürzere Vorperiode wird genannt.
                directions.Add(q.Ask);break;  // ↳ Merkt die Richtung.
            }  // ↳ Ende des Ergebnisses
            case "price":{  // ↳ Marktpreis wie im Handel.
                var held=new Dictionary<string,int>();  // ↳ Stück je Ware und Güte mit Marktpreis.
                foreach(var store in new[]{v.F.Bag,v.F.House})foreach(var (k,n) in store)  // ↳ Korb und Haus.
                    if(Valley.Content.Goods.ContainsKey(k)&&v.F.Market.ContainsKey(k))for(int g=0;g<n.Length;g++)if(n[g]>0)held[$"{k}/{g}"]=held.GetValueOrDefault($"{k}/{g}")+n[g];  // ↳ Wie Stock, nur Waren mit Markt.
                Check(q.Subjects.Order(StringComparer.Ordinal).SequenceEqual(held.Keys.Order(StringComparer.Ordinal)),$"{at}: Auswahl {string.Join(",",q.Subjects)} statt {string.Join(",",held.Keys)}");  // ↳ Genau die Waren im Lager.
                if(held.Count==0){Check(q.Total==0&&q.Parts.Count==0,$"{at}: Preis ohne Ware");break;}  // ↳ Ohne Ware keine Rechnung.
                var parts=q.Subject.Split('/');string good=parts[0];int grade=int.Parse(parts[1]);  // ↳ Ware und Güte der Auswahl.
                Check(q.Total==v.Game.Price(good,grade)&&q.Answer.Contains($"Im Lager {(held[q.Subject]==1?"liegt":"liegen")} {held[q.Subject]} Stück"),$"{at}: {q.Total} statt {v.Game.Price(good,grade)} · {q.Answer}");  // ↳ Endet beim Marktpreis eines Stücks, das Verb folgt der Zahl.
                var worth=q.Subjects.Select(s=>{var x=s.Split('/');return v.Game.Price(x[0],int.Parse(x[1]))*held[s];}).ToList();  // ↳ Wert jeder Ware im Lager.
                Check(worth.Zip(worth.Skip(1)).All(p=>p.First>=p.Second),$"{at}: Waren nicht nach Wert geordnet");  // ↳ Die wertvollste Ware zuerst.
                break;  // ↳ Ende des Marktpreises
            }  // ↳ Ende des Marktpreises
            case "customers":{  // ↳ Ausgaben wie im Haushaltsbuch.
                var homes=v.Buyers.Where(a=>a.Id is >=2 and <=5).ToList();  // ↳ Die vier Haushalte des Haushaltsbuchs.
                decimal now=homes.Sum(a=>v.CompareBudget(a.Id).Current.Farm),before=homes.Sum(a=>v.CompareBudget(a.Id).Previous.Farm);  // ↳ Bei dir in beiden Wochen.
                Check(q.Total==now&&q.Start==before&&q.Parts.Count==homes.Count&&q.To==v.F.Day,$"{at}: {q.Start} → {q.Total} statt {before} → {now}");  // ↳ Beginnt bei der Woche davor und endet bei der letzten.
                foreach(var a in homes){  // ↳ Jeder Haushalt genau einmal.
                    var b=v.CompareBudget(a.Id);var row=q.Parts.Single(p=>v.By(p.Site)?.Owner==a.Id);  // ↳ Seine Zeile über sein Haus.
                    Check(row.Label==a.Name&&row.Amount==b.Current.Farm-b.Previous.Farm&&row.Advice.Contains(Euro.Show(b.Current.Shop)+" im Fachmarkt",StringComparison.Ordinal),  // ↳ Unterschied und Fachmarkt wie im Buch.
                        $"{at}: {a.Name} {row.Amount} statt {b.Current.Farm-b.Previous.Farm} · {row.Advice}");  // ↳ Nennt Haushalt und Beträge.
                    var patron=v.PatronOf(a.Id);  // ↳ Eintrag im Kundenbuch.
                    if(patron!=null&&patron.Tier(v.F.Day)<patron.Earned){Check(row.Advice.Contains(" ruht auf ",StringComparison.Ordinal),$"{at}: Ruhe von {a.Name}");customerStates.Add("Ruhe");}  // ↳ Eine ruhende Stufe steht im Rat.
                    if(patron is {Letdowns:>0}){Check(row.Advice.Contains("abgesagte Übergabe",StringComparison.Ordinal),$"{at}: Absage von {a.Name}");customerStates.Add("Absage");}  // ↳ Absagen stehen im Rat.
                    if(b.Current.Shop>0)customerStates.Add("Fachmarkt");  // ↳ Ein Einkauf im Fachmarkt kam vor.
                    if(row.Amount<0)customerStates.Add("Rückgang");  // ↳ Ein Haushalt kaufte weniger bei dir.
                }  // ↳ Ende von Schleife über die Haushalte
                bool lost=homes.Any(a=>v.PatronOf(a.Id) is {} p&&p.Earned>=2&&p.Tier(v.F.Day)<2);  // ↳ Ein Stammkunde ruht unter dieser Stufe.
                Check((q.Level==2)==lost&&(q.Ask=="Warum kauft das Dorf weniger bei dir?")==(now<before),$"{at}: Dringlichkeit {q.Level} · {q.Ask}");  // ↳ Nur ein ruhender Stammkunde ist wichtig.
                break;  // ↳ Ende der Kundschaft
            }  // ↳ Ende der Kundschaft
            case "staff":{  // ↳ Freie Aufträge wie unter Personal.
                var idle=v.Crew.Where(w=>w.OnDuty&&w.Body.Jobs.Count==0&&w.Body.Next==null).Select(w=>w.Key).ToList();  // ↳ Im Dienst ohne Arbeit.
                int open=v.OpenStaffTasks().Count(t=>t.Holder=="");  // ↳ Aufgaben, die niemand hält.
                if(idle.Count==0){Check(q.Total==0&&q.Parts.Count==0&&q.Subjects.Count==0&&q.Level==0,$"{at}: Stillstand ohne freie Person");break;}  // ↳ Niemand steht still.
                Check(q.Total==open&&q.Subjects.SequenceEqual(idle)&&q.Person==q.Subject&&q.Parts.All(p=>p.Person==q.Subject),$"{at}: {q.Total} von {open} freien Aufträgen für {q.Subject}");  // ↳ Zählt jede freie Aufgabe einmal.
                foreach(var p in q.Parts)staffReasons.Add(p.Label.Split(':')[0].StartsWith("Passt zu",StringComparison.Ordinal)?"Passt":p.Label.Split(':')[0]);  // ↳ Merkt die Art des Grundes.
                break;  // ↳ Ende des Personals
            }  // ↳ Ende des Personals
            case "water":{  // ↳ Wasserbilanz wie in der Übersicht.
                var (need,supply)=v.WaterBalance;  // ↳ Bedarf und Vorrat.
                Check(q.Total==supply-need&&(q.Level==2)==(need>supply),$"{at}: {q.Total} statt {supply-need}");  // ↳ Endet beim Saldo.
                int beds=v.F.Tiles.Count(t=>t.Crop!=""&&v.S.Water.Need(t)>0);  // ↳ Beete mit Bedarf.
                Check(q.Parts.Count(p=>p.Amount<0&&p.Site!=0)+q.Parts.Where(p=>p.Label.EndsWith(" weitere Beete",StringComparison.Ordinal)).Sum(p=>p.Detail.Count)==beds,$"{at}: nicht jedes Beet mit Bedarf genannt");  // ↳ Jedes Beet einmal.
                break;  // ↳ Ende der Wasserbilanz
            }  // ↳ Ende der Wasserbilanz
            case "deal":{  // ↳ Vertragssaldo wie im Dorfhandel.
                if(v.Deal==null||v.RemainingDealWeeks().Count==0){Check(q.Total==0&&q.Parts.Count==0&&q.Level==0,$"{at}: Vertrag ohne offene Abholung");break;}  // ↳ Nichts zu decken.
                var weeks=v.RemainingDealWeeks();  // ↳ Offene Abholabende.
                var week=weeks.FirstOrDefault(w=>w.Balance<0)??weeks.FirstOrDefault(w=>w.Stock<w.Required)??weeks[^1];  // ↳ Der erste gefährdete oder der letzte Abend.
                Check(q.Total==week.Balance&&q.Parts.Count==3&&q.Parts[0].Amount==week.Stock&&q.Parts[1].Amount==week.Growing&&q.Parts[2].Amount==-week.Required,  // ↳ Lager, Ernte und Zusage dieses Abends.
                    $"{at}: {q.Total} statt {week.Balance}");  // ↳ Nennt beide Salden.
                break;  // ↳ Ende des Vertrags
            }  // ↳ Ende des Vertrags
            case "store":  // ↳ Freie Plätze wie im Lager.
                Check(q.Start==v.Capacity&&q.Total==v.Capacity-v.Stock,$"{at}: {q.Start} → {q.Total} statt {v.Capacity} → {v.Capacity-v.Stock}");break;  // ↳ Beginnt bei allen Plätzen und endet bei den freien.
            case "energy":{  // ↳ Kühlkosten wie in der Abrechnung.
                var plan=v.CoolingPlan();  // ↳ Dieselbe Vorschau wie der Tagesabschluss.
                Check(q.Total==plan.Where(c=>c.Enabled).Sum(c=>c.Cost),$"{at}: {q.Total} statt {plan.Where(c=>c.Enabled).Sum(c=>c.Cost)}");  // ↳ Endet bei der Summe der Abrechnung.
                foreach(var c in plan.Where(c=>c.Enabled)){  // ↳ Jede kühlende Zelle.
                    var row=q.Parts.FirstOrDefault(p=>p.Site==c.Site);  // ↳ Ihre Zeile.
                    Check(row==null&&q.Parts.Count==6||row!=null&&row.Amount==c.Cost&&row.Detail.Sum(d=>d.Amount)==c.Cost,$"{at}: Zelle {c.Site} kostet {c.Cost}");  // ↳ Das Detail endet bei ihren Kosten.
                    coldStates.Add("kühlt");  // ↳ Merkt eine kühlende Zelle.
                }  // ↳ Ende von Schleife über kühlende Zellen
                foreach(var c in plan.Where(c=>!c.Enabled&&q.Parts.Any(p=>p.Site==c.Site)))coldStates.Add(c.Reason);  // ↳ Merkt den Grund einer Zelle ohne Kühlung.
                break;  // ↳ Ende der Kühlkosten
            }  // ↳ Ende der Kühlkosten
            default:Check(false,$"{at}: unbekannte Frage");break;  // ↳ Jede Frage hat ihre Probe.
        }  // ↳ Ende von Fallunterscheidung für q.Key
        answers++;  // ↳ Zählt die geprüfte Antwort.
    }  // ↳ Ende von Answer

    // Stellt alle Fragen, beide Zeiträume und bis zu drei weitere Auswahlen je Frage. Danach ist der Spielstand
    // bytegleich, und ein geladener Hof antwortet gleich. Liefert die Antworten mit der wichtigsten Auswahl.
    static Dictionary<string,FarmQuestion> Ask(Valley v,string when,bool reload=true){  // ↳ Definiert Ask mit Rückgabetyp Dictionary<string,FarmQuestion>
        farms.Add(v);v.FlushNotes();var before=ValleyStore.Encode(v);  // ↳ Zählt den Hof und hält den Spielstand vor den Fragen fest.
        var asked=new List<(string Key,string Subject,int Span,FarmQuestion Answer)>();  // ↳ Jede gestellte Frage mit ihrer Antwort.
        foreach(int span in Valley.QuestionSpans)asked.Add(("result","",span,v.AskFarm("result","",span)));  // ↳ Ergebnis über sieben und 28 Tage.
        foreach(var key in Valley.FarmQuestionKeys.Where(k=>k!="result")){  // ↳ Alle übrigen Fragen.
            var first=v.AskFarm(key);asked.Add((key,"",7,first));  // ↳ Mit der wichtigsten Auswahl.
            foreach(var s in first.Subjects.Skip(1).Take(3))asked.Add((key,s,7,v.AskFarm(key,s)));  // ↳ Und mit weiteren Waren oder Personen.
        }  // ↳ Ende von Schleife über Fragen
        foreach(var a in asked)Answer(v,a.Answer,a.Span,when);  // ↳ Prüft jede Antwort.
        var all=v.FarmQuestions();  // ↳ Die Liste der Seite Betrieb.
        Check(all.Select(q=>q.Key).SequenceEqual(Valley.FarmQuestionKeys)&&all.All(q=>Text(q)==Text(asked.First(a=>a.Key==q.Key&&a.Subject==""&&a.Span==7).Answer)),$"Liste der Fragen {when}");  // ↳ Dieselben Antworten wie einzeln.
        Check(asked.Where(a=>a.Subject!="").All(a=>a.Answer.Subject==a.Subject),$"Auswahl wird nicht übernommen {when}");  // ↳ Die gewählte Ware oder Person bleibt.
        v.FlushNotes();  // ↳ Schreibt Hinweise wie vor dem ersten Abzug.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),$"Fragen verändern den Hof {when}");  // ↳ Die Fragen buchen und speichern nichts.
        if(reload){  // ↳ Ein geladener Hof antwortet gleich.
            var again=ValleyStore.Decode(before);  // ↳ Lädt den Stand vor den Fragen.
            foreach(var a in asked){  // ↳ Dieselben Fragen noch einmal.
                var b=again.AskFarm(a.Key,a.Subject,a.Span);  // ↳ Antwort des geladenen Hofs.
                Check(Text(b)==Text(a.Answer),$"Nach dem Laden anders {when}: {Text(a.Answer)} → {Text(b)}");  // ↳ Text für Text gleich.
            }  // ↳ Ende von Schleife über asked
        }  // ↳ Ende von Bedingung reload
        return all.ToDictionary(q=>q.Key);  // ↳ Antworten nach Schlüssel.
    }  // ↳ Ende von Ask

    // Hackt und besät count Beete mit Radieschen und liefert sie.
    static List<Tile> Beds(Valley v,int count){  // ↳ Definiert Beds mit Rückgabetyp List<Tile>
        var beds=new List<Tile>();  // ↳ Die angelegten Beete.
        for(int z=0;z<=12&&beds.Count<count;z+=2)for(int x=-2;x<=12&&beds.Count<count;x+=2){  // ↳ Sucht freie Felder im Raster.
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Versucht, das Feld zu hacken.
            if(!r.Ok)continue;  // ↳ Belegte Felder überspringen.
            Work(v,r);  // ↳ Wartet das Hacken ab.
            if(v.F.Seeds.GetValueOrDefault("radish")<1)Work(v,v.Buy("radish",2));  // ↳ Kauft Saat nach.
            Work(v,v.Order("sow",c,"radish"));  // ↳ Sät Radieschen.
            beds.Add(v.F.Find(v.At(c)!.Id)!);  // ↳ Merkt das Beet.
        }  // ↳ Ende von Zählschleife
        Check(beds.Count==count&&beds.All(t=>t.Crop=="radish"),$"{count} Beete angelegt");  // ↳ Alle Beete sind besät.
        return beds;  // ↳ Liefert die Beete.
    }  // ↳ Ende von Beds

    // Ein frischer Hof: kein Hofbuch davor, niemand angestellt, kein Vertrag, keine Kühlzelle.
    static void Start(uint seed){  // ↳ Definiert die Aktion Start
        var v=Valley.Create(seed);  // ↳ Neuer Hof.
        var a=Ask(v,$"am Start von Hof {seed}");  // ↳ Alle Fragen am ersten Tag.
        Check(a["result"].Ask=="Woraus besteht das Ergebnis?"&&a["result"].StartLabel=="Ohne Vorperiode"&&a["result"].Start==0,$"Ergebnis am Start: {a["result"].Ask}");  // ↳ Ohne Vorperiode zählt alles ab null.
        Check(a["staff"].Value=="niemand angestellt"&&a["deal"].Value=="kein Vertrag"&&a["energy"].Value=="keine Kühlzelle",$"Start: {a["staff"].Value} · {a["deal"].Value} · {a["energy"].Value}");  // ↳ Antworten ohne Zeilen.
    }  // ↳ Ende von Start

    // Tomke im Dienst ohne Arbeit, während Beete Wasser brauchen: ohne Zuständigkeit, mit zurückgehaltenem Gießen und
    // ohne Selbstständigkeit nennt die Antwort jeweils den Grund und führt zur richtigen Seite. Mit Selbstständigkeit
    // übernimmt Tomke die Arbeit, und niemand steht mehr still.
    static string Team(){  // ↳ Definiert Team mit Rückgabetyp string
        var v=Valley.Create(264);v.F.Money=400;  // ↳ Hof mit Geld für Saat und Lohn.
        var beds=Beds(v,3);  // ↳ Drei Radieschenbeete.
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Bedarf}).Ok,"Pflegeplan mit Gießen");  // ↳ Gießen ist erwünscht.
        Check(v.Engage("tomke",Contract.Vollzeit).Ok&&v.SetDuties("tomke",0,true).Ok,"Tomke ohne Zuständigkeit eingestellt");  // ↳ Zunächst für nichts zuständig.
        var tomke=v.S.Staff!.Crew.First(w=>w.Key=="tomke");string first=tomke.Name.Split(' ')[0];  // ↳ Die Person und ihr Vorname.
        for(int i=0;i<400&&!(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&tomke.Body.Next==null);i++)v.Advance(10/Valley.ClockRate);  // ↳ Bis zum Dienstbeginn in Schritten von zehn Spielminuten.
        Check(tomke.OnDuty&&tomke.Body.Jobs.Count==0&&tomke.Body.Next==null,"Tomke im Dienst ohne Arbeit");  // ↳ Steht still.
        foreach(var t in beds)t.Soil.Moisture=5;  // ↳ Alle Beete trocken, Gießen ist offen.
        var none=Ask(v,"ohne Zuständigkeit",reload:false)["staff"];  // ↳ Laden rechnet die Feuchte neu, daher ohne Ladevergleich.
        Check(none.Subject=="tomke"&&none.Ask==$"Warum steht {first} still?"&&none.Level==1&&none.Target=="staff"&&  // ↳ Wartende Arbeit trotz freier Person.
            none.Parts.Any(p=>p.Label=="Nicht zuständig: "+Valley.Label("water")&&beds.Any(t=>t.Id==p.Site)),$"Ohne Zuständigkeit: {Text(none)}");  // ↳ Grund mit Beet.
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Aus}).Ok,"Pflegeplan ohne Gießen");  // ↳ Gießen zurückhalten.
        Check(v.SetDuties("tomke",(1<<Valley.StaffTools.Length)-1,true).Ok,"Tomke für alles zuständig");  // ↳ Jetzt zuständig, aber das Gießen ist zurückgehalten.
        var kept=Ask(v,"mit zurückgehaltenem Gießen",reload:false)["staff"];  // ↳ Stellt die Fragen ohne Zeitschritt.
        var worst=kept.Parts.FirstOrDefault(p=>!p.Label.StartsWith("Passt zu",StringComparison.Ordinal));  // ↳ Das häufigste Hindernis.
        Check(kept.Parts.Any(p=>p.Label.StartsWith("Zurückgehalten: ",StringComparison.Ordinal))&&  // ↳ Der Vorbehalt des Pflegeplans ist ein Grund.
            kept.Target==(worst?.Label.StartsWith("Zurückgehalten",StringComparison.Ordinal)==true?"tasks":"staff"),$"Zurückgehalten: {Text(kept)}");  // ↳ Führt zur Aufgabenliste, wenn der Vorbehalt überwiegt.
        Check(v.SaveMorningSettings(v.MorningSettings with{Water=CareWater.Bedarf}).Ok&&v.SetDuties("tomke",(1<<Valley.StaffTools.Length)-1,false).Ok,"Ohne Selbstständigkeit");  // ↳ Gießen wieder erlaubt, aber nur auf Zuteilung.
        var wait=Ask(v,"ohne Selbstständigkeit",reload:false)["staff"];  // ↳ Tomke wartet auf Zuteilung.
        Check(wait.Level==1&&wait.Target=="staff"&&wait.Answer==$"{first} arbeitet nicht selbstständig und wartet auf deine Zuteilung."&&  // ↳ Grund und Weg zur Behebung.
            wait.Fix.Contains("„Arbeitet selbstständig“",StringComparison.Ordinal),$"Ohne Selbstständigkeit: {Text(wait)}");  // ↳ Nennt den Schalter im Team.
        Check(v.SetDuties("tomke",(1<<Valley.StaffTools.Length)-1,true).Ok,"Selbstständig");  // ↳ Tomke darf selbst übernehmen.
        for(int i=0;i<24&&tomke.Body.Jobs.Count==0;i++){v.Advance(5/Valley.ClockRate);foreach(var t in beds)if(t.Crop!=""&&!t.Ready)t.Soil.Moisture=Math.Min(t.Soil.Moisture,5);}  // ↳ Bis zur nächsten Prüfung, Beete bleiben trocken.
        var busy=Ask(v,"mit Arbeit",reload:false)["staff"];  // ↳ Tomke arbeitet.
        Check(tomke.Body.Jobs.Count>0&&busy.Subjects.Count==0&&busy.Level==0&&busy.Answer.StartsWith("Niemand steht still.",StringComparison.Ordinal),$"Mit Arbeit: {Text(busy)}");  // ↳ Niemand steht still.
        return $"Personal still ohne Zuständigkeit, mit zurückgehaltenem Gießen und ohne Selbstständigkeit, danach beschäftigt";  // ↳ Beschreibt die Probe.
    }  // ↳ Ende von Team

    // Eine Kühlzelle mit Eiern: Die Kosten der Nacht zerlegen sich in Grundlast, Last je Stück und Kühlstufe bis auf den
    // Cent der Abrechnung. Ohne Geld oder mit zu kleinem Tageslimit kühlt sie nicht, und die Antwort nennt den Grund.
    // Mit Solardach zieht das Detail den Eigenstrom ab.
    static string Cold(){  // ↳ Definiert Cold mit Rückgabetyp string
        int Shed(Valley v,bool solar){  // ↳ Baut einen Schuppen mit Kühlzelle.
            Check(v.Build("shed",new(4,3)).Ok,"Schuppen");int id=v.At(new(4,3))!.Id;  // ↳ Schuppen an fester Stelle.
            Check(v.Install(id).Ok&&(!solar||v.Install(id,true).Ok)&&v.ConfigureCold(id,2,200).Ok,"Kühlzelle");  // ↳ Kühlzelle, Solardach und Stufe Intensiv.
            return id;  // ↳ Liefert den Schuppen.
        }  // ↳ Ende von Shed
        void Fill(Valley v,int id,string k,int n){  // ↳ Bringt Ware in die Kühlzelle.
            FarmFixtures.Stock(v,k,n);var m=v.PlanFreight(new(0,id,n));Check(m.CanStart,m.Reason);Work(v,v.Send(m));  // ↳ Über den echten Lieferweg.
        }  // ↳ Ende von Fill
        var v=Valley.Create(263);v.F.Money=500;int cell=Shed(v,false);  // ↳ Hof mit einer Kühlzelle.
        var empty=Ask(v,"mit leerer Kühlzelle")["energy"];  // ↳ Ohne Ware kein Kühlbedarf.
        Check(empty.Total==0&&empty.Parts.Count==0&&empty.Level==0,$"Leere Kühlzelle: {Text(empty)}");  // ↳ Nichts zu bezahlen.
        Fill(v,cell,"egg",6);  // ↳ Sechs Eier in die Zelle.
        var cool=Ask(v,"mit sechs Eiern")["energy"];var night=v.CoolingPlan().Single();  // ↳ Antwort und Abrechnung.
        Check(night.Enabled&&cool.Total==night.Cost&&cool.Total>0&&cool.Site==cell&&cool.Parts.Single().Detail.Any(d=>d.Label=="Intensiv +65 %")&&  // ↳ Kühlstufe als eigener Schritt.
            cool.Parts.Single().Detail[0].Label.StartsWith("Grundlast für ",StringComparison.Ordinal),$"Kühlzelle mit Eiern: {Text(cool)}");  // ↳ Beginnt bei der Grundlast.
        decimal money=v.F.Money;v.F.Money=0;  // ↳ Leere Kasse.
        var broke=Ask(v,"mit leerer Kasse")["energy"];  // ↳ Die Zelle kühlt nicht.
        Check(broke.Level==2&&broke.Total==0&&broke.Ask=="Warum kühlt eine Zelle nicht?"&&broke.Parts.Single().Label.EndsWith(" · Kasse reicht nicht",StringComparison.Ordinal),$"Leere Kasse: {Text(broke)}");  // ↳ Grund aus der Vorschau.
        v.F.Money=money;Check(v.ConfigureCold(cell,2,0).Ok,"Tageslimit null");  // ↳ Geld zurück, Limit auf null.
        var limit=Ask(v,"mit Tageslimit null")["energy"];  // ↳ Das Limit verhindert die Kühlung.
        Check(limit.Level==2&&limit.Parts.Single().Label.EndsWith(" · Limit überschritten",StringComparison.Ordinal),$"Limit: {Text(limit)}");  // ↳ Grund aus der Vorschau.
        Check(v.ConfigureCold(cell,1,200).Ok,"Sparsam");  // ↳ Niedrigere Kühlstufe.
        var gentle=Ask(v,"sparsam")["energy"];  // ↳ Kosten der niedrigeren Stufe.
        Check(gentle.Total==v.CoolingPlan().Single().Cost&&gentle.Total<cool.Total&&!gentle.Parts.Single().Detail.Any(d=>d.Label.StartsWith("Intensiv",StringComparison.Ordinal)),$"Sparsam: {Text(gentle)}");  // ↳ Ohne Aufschlag der Stufe.
        Check(v.Finish().Ok,"Nacht mit Kühlung");  // ↳ Der Tagesabschluss bezahlt den Kühlstrom.
        var morning=Ask(v,"am Morgen nach der Kühlung")["energy"];  // ↳ Neue Vorschau mit dem Vortag.
        Check(morning.Answer.Contains(", gestern ",StringComparison.Ordinal)||v.S.Flow!.Meter.All(m=>m.Day!=v.F.Day-1),$"Vortag fehlt: {morning.Answer}");  // ↳ Nennt den gestern gebuchten Betrag.
        var sun=Valley.Create(263);sun.F.Money=500;int roof=Shed(sun,true);Fill(sun,roof,"egg",6);  // ↳ Zweiter Hof mit Solardach.
        var solar=Ask(sun,"mit Solardach")["energy"];var lit=sun.CoolingPlan().Single();  // ↳ Antwort und Abrechnung.
        Check(lit.Sun==0||solar.Parts.Count==0&&lit.Cost==0||solar.Parts.Single().Detail.Any(d=>d.Label.StartsWith("Solardach −",StringComparison.Ordinal)),$"Solardach: {Text(solar)}");  // ↳ Eigenstrom als eigener Schritt.
        return "Kühlstrom mit Grundlast, Last je Stück, Kühlstufe und Solardach, Stillstand bei leerer Kasse und zu kleinem Limit";  // ↳ Beschreibt die Probe.
    }  // ↳ Ende von Cold

    // Ein Liefervertrag ohne Ware fehlt am ersten Abend ganz. Mit Ware für diesen Abend rückt die Lücke zum nächsten
    // Abend. Ein vollständig gedeckter Vertrag ist ruhig.
    static string Deal(){  // ↳ Definiert Deal mit Rückgabetyp string
        const string k="tomato";  // ↳ Vertragsware.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Hof wie in der Probe der Übersicht.
        var offer=v.DealQuote(k);Check(v.SignDeal(offer).Ok,"Vertrag");var d=v.Deal!;  // ↳ Vertrag ohne Ware im Haus.
        var first=v.RemainingDealWeeks()[0];  // ↳ Der erste Abholabend.
        var bare=Ask(v,"mit Vertrag ohne Ware")["deal"];  // ↳ Alles fehlt.
        Check(bare.Ask=="Warum ist der Liefervertrag gefährdet?"&&bare.Total==-d.Units&&bare.Level==(first.Day-v.F.Day<=3?2:1)&&bare.Answer.Contains($"fehlen {d.Units} von {d.Units} Stück"),$"Ohne Ware: {Text(bare)}");  // ↳ Der erste Abend fehlt ganz.
        FarmFixtures.Stock(v,k,d.Units,d.Grade);  // ↳ Ware für den ersten Abend.
        var next=Ask(v,"mit Ware für den ersten Abend")["deal"];  // ↳ Die Lücke rückt weiter.
        var later=v.RemainingDealWeeks().First(w=>w.Balance<0);  // ↳ Der nächste gefährdete Abend.
        Check(later.Week>first.Week&&next.Total==later.Balance&&next.Parts[2].Amount==-later.Required,$"Spätere Lücke: {Text(next)}");  // ↳ Zählt die Zusage bis zu diesem Abend.
        var pantry=Valley.Create(263);var jam=pantry.DealQuote("jam");FarmFixtures.Stock(pantry,"jam",jam.Need);  // ↳ Haltbare Konfitüre für alle Abende.
        Check(pantry.SignDeal(pantry.DealQuote("jam")).Ok,"Gedeckter Vertrag");  // ↳ Vertrag mit vollem Lager.
        var safe=Ask(pantry,"mit vollständiger Deckung")["deal"];  // ↳ Nichts fehlt.
        Check(safe.Level==0&&safe.Ask=="Ist der Liefervertrag gedeckt?"&&safe.Value=="gedeckt"&&safe.Total>=0,$"Gedeckt: {Text(safe)}");  // ↳ Ruhige Antwort.
        return "Liefervertrag ohne Ware, mit Ware für den ersten Abend und vollständig gedeckt";  // ↳ Beschreibt die Probe.
    }  // ↳ Ende von Deal

    // Kundschaft: Zwei Haushalte kaufen acht Tage lang je ein Radieschen am Hofstand, einer davon Premium und wird so
    // Stammkunde. Danach bietet der Hof elf Tage nichts an. Die Woche davor zeigt die Einkäufe, die letzte nichts mehr,
    // und der Stammkunde ruht eine Stufe tiefer. Eine abgesagte Übergabe steht danach im Rat ihres Haushalts.
    static string Customers(){  // ↳ Definiert Customers mit Rückgabetyp string
        var v=Valley.Create(263);v.F.Money=350;  // ↳ Hof mit Geld für den Hofstand.
        Check(v.Build("stand",new(0,5)).Ok,"Hofstand gebaut");  // ↳ Der Verkauf an einzelne Haushalte braucht den Stand.
        int stand=v.At(new(0,5))!.Id;const int plain=2,choosy=3;  // ↳ Stand und die beiden kaufenden Haushalte.
        void Sell(int person,int grade){  // ↳ Ein Stück an einen Haushalt zu seinem Gebot.
            FarmFixtures.Stock(v,"radish",1,grade);  // ↳ Eine Charge mit vollständiger Buchung.
            var bid=v.Bids(stand,"radish",grade,1,0).Single(b=>b.Person==person);  // ↳ Das Gebot dieses Haushalts.
            Check(bid.Accepts,"Gebot "+bid.Reason);  // ↳ Der Haushalt kauft.
            Work(v,v.Ship(v.PersonalOffer(stand,"radish",grade,1,false,bid.Limit,person)!));  // ↳ Übergabe am Stand.
        }  // ↳ Ende von Sell
        for(int day=0;day<8;day++){Sell(plain,1);Sell(choosy,2);Check(v.Finish().Ok,"Tagesabschluss");}  // ↳ Acht Kauftage, Premium zählt doppelt.
        var bought=Ask(v,"nach acht Kauftagen")["customers"];  // ↳ Antwort mit Einkäufen in der letzten Woche.
        Check(bought.Total>0&&v.PatronOf(choosy) is {Earned:2}&&v.PatronOf(plain) is {Earned:1},$"Acht Kauftage: {Text(bought)}");  // ↳ Stammkunde und Bekannter.
        for(int day=0;day<=Patron.Pause;day++)Check(v.Finish().Ok,"Tagesabschluss in der Pause");  // ↳ Elf Tage ohne Angebot.
        var paused=Ask(v,"nach elf Tagen Pause")["customers"];  // ↳ Antwort nach der Pause.
        var row=paused.Parts.Single(p=>v.By(p.Site)?.Owner==choosy);  // ↳ Zeile des Stammkunden.
        Check(paused.Level==2&&paused.Total<paused.Start&&row.Amount<0&&row.Advice.Contains("Stammkunde ruht auf Bekannt",StringComparison.Ordinal)&&  // ↳ Rückgang und ruhende Stufe.
            paused.Fix.Contains(v.S.People[choosy].Name,StringComparison.Ordinal)&&paused.Parts[0].Amount<=paused.Parts[^1].Amount,$"Pause: {Text(paused)}");  // ↳ Der Rat nennt den größten Rückgang zuerst.
        FarmFixtures.Stock(v,"radish",1);  // ↳ Ware für eine Übergabe, die abgesagt wird.
        var bid=v.Bids(stand,"radish",1,1,0).Single(b=>b.Person==plain);  // ↳ Gebot des anderen Haushalts.
        Check(v.Ship(v.PersonalOffer(stand,"radish",1,1,false,bid.Limit,plain)!).Ok,"Übergabe vereinbart");v.Cancel();  // ↳ Der Haushalt ist gerufen, dann sagt der Hof ab.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<4000,"Rückweg nach der Absage endet nicht");v.Advance(.4);}  // ↳ Die Ware wird zurückgetragen.
        var cancelled=Ask(v,"nach einer Absage")["customers"];  // ↳ Antwort mit Absage.
        Check(v.PatronOf(plain) is {Letdowns:1}&&cancelled.Parts.Single(p=>v.By(p.Site)?.Owner==plain).Advice.Contains("1 abgesagte Übergabe kostet 2 Vertrauen.",StringComparison.Ordinal),  // ↳ Der Rat nennt die Absage.
            $"Absage: {Text(cancelled)}");  // ↳ Nennt die Antwort.
        return "Stammkunde nach acht Kauftagen, elf Tage Pause mit Rückgang und ruhender Stufe, eine Absage";  // ↳ Beschreibt die Probe.
    }  // ↳ Ende von Customers

    // Ein Hof mit sieben Beeten, Regenstation und acht Waren im Lager, 30 Tage lang mit Verkäufen am Markt. Lager,
    // Bewässerung und Warenwert fassen lange Listen in einer Zeile mit Detail zusammen. Ab Tag 8 vergleicht das Ergebnis
    // mit den sieben Tagen davor, ab Tag 29 auch über 28 Tage.
    static int Month(){  // ↳ Definiert Month mit Rückgabetyp int
        var v=Valley.Create(265);v.F.Money=900;  // ↳ Hof mit Geld für Station und Saat.
        Cell[] spots=[new(4,3),new(6,3),new(2,3),new(4,4),new(4,8)];  // ↳ Mögliche Plätze der Station nahe den Beeten.
        Check(spots.Any(c=>v.Build("pump",c).Ok),"Regenstation gebaut");  // ↳ Der erste freie Platz.
        var beds=Beds(v,7);  // ↳ Sieben Radieschenbeete.
        var goods=Valley.Content.Goods.Keys.Where(k=>Valley.Content.Crop(k)&&v.F.Market.ContainsKey(k)&&v.F.Bag.ContainsKey(k)&&v.F.House.ContainsKey(k))  // ↳ Ernteware mit Marktpreis, ohne Gläser und Gebinde.
            .OrderBy(k=>k,StringComparer.Ordinal).Take(8).ToList();  // ↳ Acht feste Waren.
        int n=1;foreach(var k in goods)FarmFixtures.Stock(v,k,n++);  // ↳ Verschiedene Mengen, damit die Reihenfolge feststeht.
        foreach(var t in beds)t.Soil.Moisture=5;  // ↳ Alle Beete brauchen Wasser.
        var full=Ask(v,"mit acht Waren und sieben trockenen Beeten",reload:false);  // ↳ Laden rechnet die Feuchte neu.
        Check(full["store"].Parts.Count==6&&full["store"].Parts[^1].Label.EndsWith(" weitere Waren",StringComparison.Ordinal)&&full["price"].Subjects.Count>=goods.Count,$"Lager mit acht Waren: {Text(full["store"])}");  // ↳ Fünf Waren einzeln, der Rest zusammen.
        Check(full["water"].Parts.Any(p=>p.Label.EndsWith(" weitere Beete",StringComparison.Ordinal)&&p.Detail.Count>=2),$"Sieben Beete: {Text(full["water"])}");  // ↳ Die übrigen Beete teilen sich eine Zeile.
        int days=0,prior7=0,prior28=0;  // ↳ Tage und Antworten mit Vorperiode.
        for(int day=0;day<30;day++){  // ↳ 30 Tage Betrieb.
            if(v.S.Lots.FirstOrDefault(l=>v.F.Market.ContainsKey(l.K)&&v.Offer(v.Market.Id,l.K,l.Q,l.N)!=null) is {} lot)  // ↳ Eine verkäufliche Charge.
                Work(v,v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));  // ↳ Zum Markt bringen.
            var close=v.Finish();Check(close.Ok,close.Message);days++;  // ↳ Tagesabschluss.
            var a=Ask(v,$"am Tag {v.F.Day}",reload:day%5==4);  // ↳ Alle Fragen, jeden fünften Tag mit Ladevergleich.
            if(a["result"].StartLabel!="Ohne Vorperiode")prior7++;  // ↳ Vergleich mit den sieben Tagen davor.
            if(v.AskFarm("result","",28).StartLabel!="Ohne Vorperiode")prior28++;  // ↳ Vergleich über 28 Tage.
        }  // ↳ Ende von Zählschleife
        Check(prior7>=20&&prior28>=1,$"Vorperioden: {prior7} über sieben, {prior28} über 28 Tage");  // ↳ Beide Zeiträume mit Vorperiode erprobt.
        Check(v.Earnings(28).Revenue>0,"Verkäufe im Zeitraum");  // ↳ Die Erlöse stammen aus echten Verkäufen.
        return days;  // ↳ Liefert die Zahl der Tage.
    }  // ↳ Ende von Month

    public static void Run(){  // ↳ Definiert die Aktion Run
        answers=0;farms.Clear();staffReasons.Clear();coldStates.Clear();directions.Clear();folds.Clear();customerStates.Clear();  // ↳ Beginnt jeden Lauf leer.
        foreach(uint seed in new uint[]{263,264,265})Start(seed);  // ↳ Drei frische Höfe.
        string team=Team(),cold=Cold(),deal=Deal(),customers=Customers();  // ↳ Personal, Kühlung, Vertrag und Kundschaft.
        int days=Month();  // ↳ Ein Monat Betrieb.
        // Ein einzelnes Stück steht in der Einzahl (BP-105.06). Bis zum 23.12. hieß es „Im Lager liegen 1 Stück dieser Güte.“
        var lone=Valley.Create(263);lone.F.Bag.Remove("radish");lone.F.House["radish"]=new int[Valley.Content.Quality.Length];lone.F.House["radish"][1]=1;  // ↳ Genau ein Radieschen der mittleren Güte.
        var one=lone.AskFarm("price","radish/1");  // ↳ Die Frage zum Warenwert dieses Stücks.
        Check(one.Subject=="radish/1"&&one.Answer.EndsWith("Im Lager liegt 1 Stück dieser Güte.",StringComparison.Ordinal),"Ein Stück in der Einzahl · "+one.Answer);  // ↳ Satz wörtlich.
        Check(staffReasons.Contains("Nicht zuständig")&&staffReasons.Contains("Zurückgehalten"),$"Gründe beim Personal: {string.Join(", ",staffReasons)}");  // ↳ Beide Hindernisse erprobt.
        Check(coldStates.Contains("Kasse reicht nicht")&&coldStates.Contains("Limit überschritten")&&coldStates.Contains("kühlt"),$"Kühlzellen: {string.Join(", ",coldStates)}");  // ↳ Kühlung und Stillstand erprobt.
        Check(folds.Contains("store")&&folds.Contains("water"),$"Sammelzeilen: {string.Join(", ",folds)}");  // ↳ Lange Listen mit Detail.
        Check(new[]{"Absage","Rückgang","Ruhe"}.All(customerStates.Contains),$"Kundschaft: {string.Join(", ",customerStates)}");  // ↳ Rückgang, Ruhe und Absage erprobt.
        Console.WriteLine($"OK WARUM · {answers} Antworten auf {farms.Count} Höfen, davon einer über {days} Tage · jede Summe auf den Cent gleich der Rechnung des Kerns: Ergebnis des Hofbuchs, Marktpreis, Haushaltsbuch, freie Aufträge, Wasserbilanz, Vertragssaldo, freie Plätze und Kühlstrom · {team} · {cold} · {deal} · {customers} · Kundschaft: {string.Join(", ",customerStates)} · Ergebnis: {string.Join(", ",directions)} · Gründe beim Personal: {string.Join(", ",staffReasons)} · Kühlzellen: {string.Join(", ",coldStates)} · Sammelzeilen mit Detail: {string.Join(", ",folds)} · ohne Änderung am Spielstand · nach dem Laden gleich");  // ↳ Gibt das Ergebnis der Probe aus.
    }  // ↳ Ende von Run
}  // ↳ Ende von QuestionTests
