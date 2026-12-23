using Godot;  // ↳ Nutzt Tasten und Szenenbaum von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Mitmachen beim Fest.
{  // ↳ Beginn von Main
    // Mitmachen beim Jahreszeitenfest im Client (BP-088.06). Geprüft werden die festen Zeilen aller vier Aufgaben samt der
    // längsten möglichen Gabe, die Hofpost am Vorabend, das Fenster am Vorabend mit dem Sperrgrund und leerem Festbuch,
    // „Zeigen“, F1 mit dem eigenen Hilfethema und der Weg zur Freundschaft, am Festtag die Sperre vor Beginn und ohne Ware,
    // „Du gibst“ mit der Wahl des Kerns, der Gang zum Festplatz mit Buchung und Freundschaft ohne Geld, „Mitgemacht“ mit
    // der Zeile der Hofchronik, das Festbuch, Dorfkalender, Hofsuche und Hofrat als Einstiege und die Regeln für
    // Bedienelemente. Der Hof und die Ware sind dieselben wie in der Kernprobe FestivalTaskTests.
    IEnumerable<int> FestChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Mitmachen beim Fest";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(11,"Probe",false));Open("");yield return 0;  // ↳ Neuer Hof mit Dorfplatz wie in der Kernprobe.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost am Morgen.
        void Until(Func<bool> done,string what){for(int i=0;i<1200&&!done();i++)V.Advance(1/Valley.ClockRate);Must(done(),what);ObserveHof();}  // ↳ Spielt minutenweise, höchstens zwanzig Spielstunden.
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst eine Zeile in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        void Lines(string text,int size,int most,string where)=>Must(Ui.Rows(text,span,size).Count<=most,$"Mehr als {most} Zeilen · {where} · {text}");  // ↳ Absatz mit höchstens most Zeilen.
        // Legt Ware ins Hoflager wie FarmFixtures.Stock: je Stück eine Charge, zuerst in den Korb, dann ins Haus, ohne Buchung.
        void Put(string k,int n,int q){for(int i=0;i<n;i++){(V.F.Free(true)>0?V.F.Bag:V.F.House)[k][q]++;V.S.Lots.Add(new(V.F.Next++,k,q,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}}  // ↳ Menge und Chargen bleiben gleich.
        void Type(string id,string value){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);}  // ↳ Tippt in ein Suchfeld wie die Probe der Räucherkammer.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Must(V.VillageLife&&V.LeadEvents(true).Ok,"Spielleitung übernimmt den Dorfkalender");  // ↳ Kein Markttag dazwischen.

        // Feste Zeilen aller Aufgaben: Name neben „Zeigen“, Kopf, Ort, Aufruf, Bedarf, Wirkung, Festbuch und die längste Gabe.
        int widest=0;  // ↳ Zeichen der längsten Zeile im Festbuch, für die Ergebniszeile.
        foreach(var t in FestTasks.All){  // ↳ Alle vier Aufgaben.
            var spec=Valley.EventSpec(t.Feast)!;string who=V.FestText(t,"{wer}");  // ↳ Fest und ausrufender Haushalt.
            var day=new ValleyEventDate(spec,V.F.Day+99,"fest",[]);  // ↳ Fest in 99 Tagen an einem dreistelligen Tag für die längste Kopfzeile.
            Fits(t.Name,26,span,"Aufgabe",true);Fits(Ui.FestHead(day,true),15,span-118,"Kopf am Fest");Fits(Ui.FestHead(day,false),15,span-118,"Kopf vor dem Fest");  // ↳ Name und Kopfzeilen neben „Zeigen“.
            Fits($"{spec.Spot}   ·   Aufruf von {who}",15,span,"Ort");  // ↳ Ort und Haushalt.
            Lines(V.FestText(t,t.Call),15,2,"Aufruf");Lines(t.Need,16,2,"Bedarf");Lines(Ui.FestGain(t),14,2,"Wirkung");  // ↳ Absätze in ihren Zeilen.
            Fits($"Im Hoflager frei: 99   ·   {t.Minutes} Minuten am Festplatz",14,span,"Freie Ware");Fits($"{t.Name} am {spec.Name}",16,span,"Titel im Festbuch",true);  // ↳ Zeile unter dem Bedarf, Titel im Festbuch.
            Fits("Zu "+who,15,170-25,"Weg zur Freundschaft");  // ↳ Verweis mit Pfeil unten rechts.
            // Die längste Gabe: so viele verschiedene Waren mit langen Namen wie die Aufgabe Stück verlangt, Güte Premium, beim Kürbis das schwerste Stück.
            var wares=Valley.Content.Goods.Keys.Where(k=>Valley.Produce(k)&&t.Takes(k)).OrderByDescending(k=>Valley.Content.Goods[k].Name.Length).ThenBy(k=>k,StringComparer.Ordinal).Take(t.Count).ToList();  // ↳ Lange Namen zuerst.
            Must(wares.Count>0,"Ware für "+t.Key);  // ↳ Jede Aufgabe hat passende Hofware.
            var given=wares.ToDictionary(k=>k,_=>1);given[wares[0]]+=t.Count-wares.Count;  // ↳ Je Ware ein Stück, der Rest bei der ersten.
            string line=V.FestLineText(new(999,t.Key,2,given,t.Weighs?FestTasks.Heaviest:0));  // ↳ Text der Hofchronik mit dem Text des Kerns.
            Lines(Hud.FestBookText(new(999,99,"Fest","",line,0)),13,3,"Festbuch · "+t.Key);Lines(line,14,4,"Mitgemacht · "+t.Key);  // ↳ Drei Zeilen im Festbuch, vier unter „Mitgemacht“.
            Lines("Du gibst: "+Valley.FestWares(wares.Select(k=>(new Lot(0,k,2,given[k],1,1),given[k]))),14,3,"Du gibst · "+t.Key);  // ↳ Vorschau mit Güte aus dem Kern über der Schaltfläche.
            widest=Math.Max(widest,line.Length);  // ↳ Merkt die längste Zeile.
        }  // ↳ Ende von Schleife über die Aufgaben

        // Vorabend: Hofpost mit der Aufgabe, Fenster mit dem Sperrgrund, leeres Festbuch, Zeigen, F1 und Weg zur Freundschaft.
        int length=Math.Max(1,V.F.Options.Length);  // ↳ Tage je Jahreszeit.
        while(V.F.Day<length-1){Night();yield return 0;}  // ↳ Bis zum Vorabend des ersten Schautags.
        var eve=News.FirstOrDefault(n=>n.Day==V.F.Day&&n.Text.StartsWith("Dorfschau · Morgen",StringComparison.Ordinal));  // ↳ Ankündigung der Dorfschau.
        Must(eve!=null&&eve.Text.EndsWith(" Zum Mitmachen: Kranz für den Maibaum.",StringComparison.Ordinal),"Hofpost am Vorabend · "+eve?.Text);  // ↳ Die Aufgabe steht hinter dem Satz zum Fest.
        var untouched=ValleyStore.Encode(V);yield return 0;  // ↳ Spielstand vor dem Ansehen.
        Ui.OpenFest();yield return 0;yield return 0;  // ↳ Öffnet das Fenster.
        Must(Panel==FestTasks.Tool&&Ui.FestShown is {Ok:false,Problem:"Heute ist kein Fest. Das nächste ist Frühlingsfest morgen."}&&Ui.Locked("Fest Mitmachen")&&  // ↳ Aufgabe von morgen, gesperrt.
            Ui.TipFor("Fest Mitmachen")=="Frühlingsfest ist erst morgen."&&Ui.HasAction("Fest zeigen")&&Ui.HasAction("Fest Festbuch")&&Ui.HasAction("Zum Dorfkalender"),  // ↳ Sperrgrund vor dem Klick, Reiter und Rückweg.
            "Vorabend · "+Ui.TipFor("Fest Mitmachen"));  // ↳ Nennt den gezeigten Grund.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Fest Festbuch");yield return 0;yield return 0;  // ↳ Zweiter Reiter.
        Must(Ui.FestBookTab&&Ui.FestBookRows.Count==0&&!Ui.HasAction("Fest Hofchronik"),"Festbuch noch leer");  // ↳ Erklärung statt Zeilen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft den leeren Reiter.
        Hit("Fest Heute");yield return 0;yield return 0;  // ↳ Zurück zur Aufgabe.
        Must(!Ui.FestBookTab&&ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.
        Hit("Fest zeigen");yield return 0;  // ↳ Kamera zum Festplatz.
        Must(Panel==FestTasks.Tool&&Selected==V.Market.Id,"Zeigen führt zum Fachmarkt, das Fenster bleibt offen");  // ↳ Fenster und Wahl bleiben.
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic==FestTasks.Tool,"Hilfe zum Mitmachen · "+Ui.GuideTopic);  // ↳ F1 erklärt das Fenster.
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel==FestTasks.Tool,"Fenster nach der Hilfe");  // ↳ Escape schließt nur die Hilfe.
        Hit("Fest Freundschaft");yield return 0;yield return 0;  // ↳ Weg zum ausrufenden Haushalt.
        Must(Panel=="friends"&&Ui.FriendPick==FestTasks.ForSeason(0).Person,"Weg zur Freundschaft mit dem ausrufenden Haushalt");  // ↳ Die richtige Person ist gewählt.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Festtag: Sperre vor Beginn und ohne Ware, die Wahl des Kerns, der Gang zum Festplatz und „Mitgemacht“.
        Night();yield return 0;yield return 0;  // ↳ Morgen des Frühlingsfests.
        Must(V.FestToday is var (fest,task)&&fest.Key=="fruehlingsfest"&&task.Key=="kranz","Heute ist das Frühlingsfest");  // ↳ Schautag im Frühling.
        Ui.OpenFest();yield return 0;yield return 0;  // ↳ Fenster am Festmorgen.
        Must(Ui.Locked("Fest Mitmachen")&&Ui.TipFor("Fest Mitmachen")=="Das Fest beginnt um 14 Uhr.","Vor Beginn gesperrt · "+Ui.TipFor("Fest Mitmachen"));  // ↳ Grund des Kerns.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am Festmorgen.
        Until(()=>V.F.Minutes>=840,"Beginn des Fests");yield return 0;yield return 0;  // ↳ Zwei Uhr nachmittags, minutenweise gespielt.
        Must(Ui.Locked("Fest Mitmachen")&&Ui.TipFor("Fest Mitmachen")=="Im Hoflager fehlt Ware für Kranz für den Maibaum: 3 Stück Kräuter und Blüten."&&Ui.FestShownFree==0,  // ↳ Nennt Aufgabe und Bedarf.
            "Ohne Ware gesperrt · "+Ui.TipFor("Fest Mitmachen"));  // ↳ Nennt den gezeigten Grund.
        Put("chive",2,2);Put("parsley",1,1);V.Advance(10/Valley.ClockRate);ObserveHof();yield return 0;yield return 0;  // ↳ Ware ins Hoflager, zehn Minuten später zählt das Fenster neu.
        Must(!Ui.Locked("Fest Mitmachen")&&Ui.HasAction("Fest Mitmachen")&&Ui.FestShown is {Ok:true,Grade:1,Gain:25}&&Ui.FestShownFree==3&&  // ↳ Wahl und Punkte des Kerns.
            Valley.FestWares(Ui.FestShown.Pick)=="2 × Schnittlauch in Güte Premium und 1 × Petersilie in Güte A","Mit Ware bereit · "+Ui.TipFor("Fest Mitmachen"));  // ↳ „Du gibst“ wie im Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Ware.
        decimal cash=V.F.Money;int before=V.FriendPoints(4),chive=V.S.Lots.Where(l=>l.K=="chive").Sum(l=>l.N);  // ↳ Kasse, Freundschaft und Ware vorher.
        Hit("Fest Mitmachen");yield return 0;yield return 0;  // ↳ Die Hofperson geht los.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].Tool==FestTasks.Tool&&V.PreviewFest().Problem=="Die Hofperson ist schon auf dem Weg zum Fest.",  // ↳ Genau ein Auftrag, das Fenster ist zu.
            "Gang vorgemerkt · "+V.Message);  // ↳ Nennt die Rückmeldung.
        Until(()=>V.Player.Jobs.Count==0,"Gang und Arbeit am Festplatz");yield return 0;  // ↳ Weg und dreißig Minuten am Festplatz.
        var join=V.FestJoinOn(V.F.Day);  // ↳ Eintrag im Festbuch.
        Must(join is {Task:"kranz",Grade:1}&&V.F.Money==cash&&V.FriendPoints(4)-before==25&&V.S.Lots.Where(l=>l.K=="chive").Sum(l=>l.N)==chive-2,  // ↳ Ware wie ein Geschenk, Freundschaft, kein Geld.
            $"Mitgemacht · {V.Message}");  // ↳ Nennt die Rückmeldung.
        Ui.OpenFest();yield return 0;yield return 0;  // ↳ Fenster nach dem Mitmachen.
        var row=Ui.FestBookRows.FirstOrDefault();  // ↳ Neueste Zeile.
        Must(!Ui.HasAction("Fest Mitmachen")&&!Ui.Locked("Fest Mitmachen")&&row is {Title:"Kranz für den Maibaum am Frühlingsfest"}&&  // ↳ „Mitgemacht“ statt der Schaltfläche.
            row.Text=="2 × Schnittlauch und 1 × Petersilie · schwächste Güte A · Dein Kranz hängt jetzt am Maibaum.","Mitgemacht im Fenster · "+row?.Text);  // ↳ Zeile der Hofchronik.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster nach dem Mitmachen.
        Hit("Fest Festbuch");yield return 0;yield return 0;  // ↳ Zweiter Reiter.
        Must(Ui.FestBookTab&&Ui.FestBookRows.Count==1,"Festbuch mit einem Fest");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Eine Zeile.

        // Einstiege: Dorfkalender, Hofsuche und Hofrat führen ins Fenster.
        Open("events");yield return 0;yield return 0;  // ↳ Dorfkalender.
        Must(Ui.HasAction("Zum Mitmachen")&&Ui.TipFor("Zum Mitmachen")=="Heute beim Frühlingsfest: Kranz für den Maibaum","Dorfkalender mit Weg zum Mitmachen · "+Ui.TipFor("Zum Mitmachen"));  // ↳ Aufgabe vor dem Klick.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Kopf mit zwei Verweisen ohne Überlagerung.
        Hit("Zum Mitmachen");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel==FestTasks.Tool&&!Ui.FestBookTab,"Dorfkalender öffnet das Mitmachen mit der Aufgabe");  // ↳ Jeder Einstieg beginnt mit „Heute“.
        Hit("Zum Dorfkalender");yield return 0;yield return 0;  // ↳ Rückweg.
        Must(Panel=="events","Rückweg zum Dorfkalender");  // ↳ Der Kalender ist offen.
        Open("find");yield return 0;Type("global","Kürbiswiegen");yield return 0;  // ↳ Hofsuche mit dem Namen einer Aufgabe.
        Hit("Treffer Beim Fest mitmachen");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel==FestTasks.Tool,"Hofsuche führt zum Mitmachen");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Der Hofrat aus dem Hauptmenü.
        Type("journey.find","mitmachen");yield return 0;  // ↳ Suche im Hofrat.
        Must(Ui.HasAction("Ziel "+FestTasks.Tool),"Hofrat findet das Mitmachen");  // ↳ Der Eintrag „Beim Fest mitmachen“ ist gewählt.
        Hit("Ziel "+FestTasks.Tool);yield return 0;yield return 0;  // ↳ „Fest öffnen“.
        Must(Panel==FestTasks.Tool,"Hofrat öffnet das Mitmachen");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK MITMACHEN IM FENSTER · Zeilen aller vier Aufgaben bis {widest} Zeichen · Hofpost am Vorabend, Sperrgrund vor dem Fest, Festbuch leer, Zeigen, F1 und Weg zur Freundschaft · "+  // ↳ Meldet das Ergebnis.
            $"am Festtag gesperrt bis 14 Uhr und ohne Ware, Kranz mit {join!.Wares.Values.Sum()} Stück für +25 Freundschaft ohne Geld, Mitgemacht und Festbuch · Dorfkalender, Hofsuche und Hofrat führen hinein · {regions} Bedienflächen ohne Überlagerung");  // ↳ Zählt die Prüfungen.
    }  // ↳ Ende von FestChecks
}  // ↳ Ende von Main
