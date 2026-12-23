using Bloom;  // ↳ Ergebnisse und Hofdaten des Kerns.
using Tal;  // ↳ Tal mit Talgeschichte, Meisterbrief und Hofpost.

// Meisterbrief des Tals (BP-094.15): Wahl der Frist, Briefe des Dorfrats zum Ende jedes Jahres der Geschichte, Prüfung
// nach Frist, verdienter Brief und Schutz gegen veränderte Spielstände. Die Punkte einer Nacht setzt die Probe über
// MasterProbe fest, damit Bestehen und Scheitern ohne drei Jahre gezieltes Spiel geprüft werden. Kapitel, Kalender,
// Briefe, Chronik und Speichern laufen dabei über die öffentlichen Befehle. Die Messung zeigt die echte Auswertung.
static partial class StoryTests  // ↳ Zweiter Teil der Kernprobe der Talgeschichte.
{  // ↳ Beginn von StoryTests
    // Sechs Bedingungen mit gewählten Punkten in der festen Folge von MasterBook.Keys.
    static MasterStanding Points(params int[] p)=>new([..p.Select((x,i)=>new MasterPart(MasterBook.Keys[i],MasterBook.Names[i],x,"Probe","Probe"))]);  // ↳ Ersetzt die Auswertung einer Nacht.
    static Bulletin[] Council(Valley v)=>v.Notices.Where(n=>n.Path=="story"&&n.Text.StartsWith("Meisterbrief · ")).ToArray();  // ↳ Briefe des Dorfrats, der neueste zuerst.
    // Schließt das offene Kapitel in der nächsten Nacht, wie ein Spieler, der jedes offene Anliegen überspringt.
    static void Close(Valley v){  // ↳ Ein Kapitel je Aufruf.
        int k=v.StoryOpened;  // ↳ Das offene Kapitel.
        foreach(var p in v.StoryChapter(k)!.Pleas.Where(p=>p.Open))Yes(v.SetPleaAside(p.Def.Id,true));  // ↳ Überspringt alles Offene.
        Night(v);  // ↳ Die Nacht schließt das Kapitel.
        Check(!v.StoryChapter(k)!.Open,"Kapitel "+k+" endet in der Nacht");  // ↳ Beantwortete Kapitel warten nicht.
    }  // ↳ Ende von Close
    static void After(Valley v,int k){while(v.StoryOpened==k)Night(v);}  // ↳ Wartet, bis das Kapitel nach k begonnen hat.

    public static void MasterRun(){  // ↳ Kurzlauf --meisterbrief, auch Teil von --geschichte.
        MasterRules();  // ↳ Schwellen, Auswertung und Wahl der Frist.
        var (even,hard,easy)=MasterFlow();  // ↳ Drei Jahre mit drei Fristen.
        MasterTampering(even,hard,easy);  // ↳ Schutz gegen veränderte Spielstände.
    }  // ↳ Ende von MasterRun

    // Feste Schwellen, Auswertung ohne Nebenwirkung und die Wahl der Frist vor dem ersten Kapitel.
    static void MasterRules(){  // ↳ Ohne Spielzeit.
        Check(MasterBook.ExamYear==3&&MasterBook.Keys.Length==6&&MasterBook.Names.Length==6&&MasterBook.Max==2*MasterBook.Keys.Length&&  // ↳ Sechs Bedingungen mit je zwei Punkten, Prüfung nach drei Jahren.
            MasterBook.Pass is >0 and <=MasterBook.Max&&MasterBook.PleaTwo<=StoryCatalogue.Pleas&&MasterBook.RuleNames.Length==3&&MasterBook.RuleTexts.Length==3&&  // ↳ Erreichbare Schwellen, drei Stufen.
            HonourBook.Ranks.Any(r=>r.Points==MasterBook.RankOne)&&HonourBook.Ranks.Any(r=>r.Points==MasterBook.RankTwo),"Schwellen und Namen");  // ↳ Beide Ränge gibt es in der Hofchronik.
        var low=MasterBook.Rate(MasterBook.RankOne-1,MasterBook.PleaOne-1,0,MasterBook.ResultOne-.01m,MasterBook.BuildOne-1,MasterBook.KindsOne-1);  // ↳ Knapp unter jeder Schwelle.
        var mid=MasterBook.Rate(MasterBook.RankOne,MasterBook.PleaOne,1,MasterBook.ResultOne,MasterBook.BuildOne,MasterBook.KindsOne);  // ↳ Genau an der unteren Schwelle.
        var top=MasterBook.Rate(MasterBook.RankTwo,MasterBook.PleaTwo,2,MasterBook.ResultTwo,MasterBook.BuildTwo,MasterBook.KindsTwo);  // ↳ Genau an der oberen Schwelle.
        Check(low.Points==0&&mid.Points==6&&!mid.Passed&&top.Points==12&&top.Passed&&top.Parts.All(p=>p.Next=="erfüllt"),"Punkte an den Schwellen");  // ↳ Die Grenze gehört zur höheren Stufe.
        Check(low.Parts.Select(p=>p.Next).SequenceEqual(["noch 1 bis Angesehener Betrieb","noch 1 Anliegen","noch eine Medaille","noch 0,01 €","noch 1 Anlage","noch 1 Ware"])&&  // ↳ Abstand zur unteren Stufe in der Einzahl.
            mid.Parts.Select(p=>p.Next).SequenceEqual([$"noch {MasterBook.RankTwo-MasterBook.RankOne} bis Musterhof","noch 9 Anliegen","noch eine Goldmedaille","noch 2.000,00 €","noch 2 Anlagen","noch 4 Waren"]),  // ↳ Abstand zur oberen Stufe.
            "Nächste Schritte");  // ↳ Texte der Seite Meisterbrief.
        var bare=Valley.Create(263);byte[] raw=ValleyStore.Encode(bare);  // ↳ Hof ohne Geschichte.
        var s=bare.MasterStanding();  // ↳ Auswertung ohne Chronik.
        Check(s.Parts.Select(p=>p.Key).SequenceEqual(MasterBook.Keys)&&s.Parts.Select(p=>p.Name).SequenceEqual(MasterBook.Names)&&  // ↳ Feste Folge und Namen.
            s.Parts.All(p=>p.Points is >=0 and <=2&&p.Now!=""&&p.Next!="")&&!s.Passed&&raw.SequenceEqual(ValleyStore.Encode(bare)),"Auswertung ohne Geschichte");  // ↳ Lesen schreibt nichts.
        Check(bare.SetMasterRule(MasterRule.Experte) is {Ok:false}&&bare.MasterRuleBlock()!=null&&bare.MasterRule==MasterRule.Ausgewogen&&  // ↳ Ohne Geschichte keine Wahl.
            raw.SequenceEqual(ValleyStore.Encode(bare)),"Ohne Geschichte keine Frist");  // ↳ Die Ablehnung schreibt nichts.
        var v=Valley.Create(263);v.BeginStory();byte[] on=ValleyStore.Encode(v);v.MasterStanding();  // ↳ Mit Geschichte, noch ohne Kapitel.
        Check(on.SequenceEqual(ValleyStore.Encode(v))&&v.MasterSchedule()=="Die Prüfung folgt, wenn Kapitel 12 endet, danach jedes Jahr wieder.","Auswertung mit Geschichte");  // ↳ Vorgabe Ausgewogen.
        Check(v.SetMasterRule(MasterRule.Ausgewogen) is {Ok:true,Message:"Meisterbrief · Ausgewogen gilt bereits."}&&on.SequenceEqual(ValleyStore.Encode(v))&&  // ↳ Die Vorgabe braucht kein Spielstandfeld.
            v.Annals.Story!.Master==null,"Vorgabe ohne Spielstandfeld");  // ↳ Bisherige Spielstände bleiben gleich.
        Check(v.SetMasterRule((MasterRule)7) is {Ok:false}&&on.SequenceEqual(ValleyStore.Encode(v)),"Unbekannte Frist");  // ↳ Nur drei Stufen.
        decimal cash=v.F.Money;  // ↳ Kasse vor der Wahl.
        Check(v.SetMasterRule(MasterRule.Experte).Message==$"Meisterbrief · Experte · {MasterBook.RuleTexts[2]}","Experte gewählt");  // ↳ Rückmeldung mit der Wirkung.
        v=Reload(v);  // ↳ Wahl speichern und laden.
        Check(v.MasterRule==MasterRule.Experte&&v.MasterTrials.Count==0&&v.MasterPassed==0&&v.MasterRuleBlock()==null&&v.F.Money==cash&&  // ↳ Gespeichert, frei, ohne Buchung.
            v.MasterSchedule()=="Die einzige Prüfung folgt, wenn Kapitel 12 endet.","Experte gespeichert");  // ↳ Frist im Fenster.
        Yes(v.SetMasterRule(MasterRule.Gemuetlich));v=Reload(v);  // ↳ Beliebig oft bis zur ersten Prüfung.
        Check(v.MasterRule==MasterRule.Gemuetlich&&v.MasterSchedule()==$"Ohne Frist: Der Brief kommt am Morgen, nachdem {MasterBook.Pass} Punkte erreicht sind.","Gemütlich gespeichert");  // ↳ Ohne Frist.
        MasterWays(v);  // ↳ Wege „Zeigen“ der Bedingungen.
        Console.WriteLine($"OK MEISTERBRIEF REGELN · sechs Bedingungen mit je zwei Punkten, verdient ab {MasterBook.Pass} von {MasterBook.Max} · Prüfung nach Jahr {MasterBook.ExamYear} · "+  // ↳ Ergebnis.
            "Frist Gemütlich, Ausgewogen oder Experte ohne Buchung wählbar, die Vorgabe ohne Spielstandfeld, ohne Geschichte keine Wahl · "+  // ↳ Was geprüft wurde.
            "Zeigen führt zu Hofchronik, Verkauf, Aussaat und zur günstigsten fehlenden Anlage");  // ↳ Wege der Bedingungen.
    }  // ↳ Ende von MasterRules

    // Wege „Zeigen“ der Bedingungen (BP-094.15): Ansehen, Jahresergebnis, Hofausbau und Vielfalt führen zu einem Eintrag
    // unter „Möglichkeiten am Hof“, Nachbarschaft und Dorfschau öffnet die Seite selbst. Der Hofausbau nennt die günstigste
    // fehlende Anlage und nach ihrem Bau die nächste. Lesen ändert den Hof nicht.
    static void MasterWays(Valley v){  // ↳ Hof mit Geschichte.
        byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Lesen.
        var tips=v.Possibilities().Select(o=>o.Key).ToHashSet();  // ↳ Einträge nach heutigem Stand.
        Check(MasterBook.Keys.All(k=>k is "anliegen" or "schau"?v.MasterWay(k)=="":tips.Contains(v.MasterWay(k)))&&  // ↳ Jeder Weg hat ein Ziel.
            v.MasterWay("ansehen")=="chronicle"&&v.MasterWay("ergebnis")=="sale"&&v.MasterWay("vielfalt")=="sow","Wege zu den Bedingungen");  // ↳ Hofchronik, Verkauf und Aussaat.
        string Kind(string way)=>way=="stuhl"?"terrace":way;  // ↳ Die Terrasse plant der Eintrag „stuhl“.
        bool Owned(string kind)=>v.S.Sites.Any(b=>b.Owner==0&&b.Kind==kind);  // ↳ Anlage des eigenen Hofs.
        string first=v.MasterWay("ausbau");  // ↳ Günstigste fehlende Anlage.
        Check(Chronicle.Facility(Kind(first))&&!Owned(Kind(first))&&  // ↳ Eine Anlage der Wertung, die fehlt.
            Spec.All.Where(e=>Chronicle.Facility(e.Key)&&e.Value.Price<Spec.All[Kind(first)].Price).All(e=>Owned(e.Key)),"Günstigste fehlende Anlage");  // ↳ Alle günstigeren stehen schon.
        Check(ValleyStore.Encode(v).SequenceEqual(before),"Wege ohne Wirkung");  // ↳ Nur gelesen.
        Work(v,v.Build(Kind(first),new(-4,1)));  // ↳ Baut die genannte Anlage auf einem freien Feld.
        Check(first=="apple"&&Owned("apple")&&v.MasterWay("ausbau")=="stuhl"&&v.MasterStanding().Parts[4].Now=="1 Anlage","Nächste Anlage nach dem Bau");  // ↳ Erst der Apfelbaum, dann die Terrasse.
    }  // ↳ Ende von MasterWays

    // Drei Jahre der Geschichte mit Jahreszeiten von sieben Tagen: Ankündigung, Zwischenzeugnisse, Prüfung nach Frist, der
    // verdiente Brief und danach Ruhe. Vom Morgen des zwölften Kapitels an spielen drei Höfe je eine Frist.
    static (Valley Even,Valley Hard,Valley Easy) MasterFlow(){  // ↳ Liefert die drei Höfe für die Schutzprobe.
        var v=Valley.Create(263);v.BeginStory();v.Game.SetLength(StoryCatalogue.Shortest);v.BeginObserving();  // ↳ Kurze Jahreszeiten.
        Sell(v,Valley.SeasonedSales);Night(v);  // ↳ Laufender Hof, am Morgen Kapitel 1.
        var intro=Council(v).Single();  // ↳ Die Ankündigung des Dorfrats.
        Check(intro.Kind==BulletinKind.Honour&&intro.Text.StartsWith($"Meisterbrief · Ein Ziel für drei Jahre · Der Dorfrat von {v.S.Village} schreibt: ")&&  // ↳ Absender und Dorf.
            intro.Text.Contains($"Ab {MasterBook.Pass} von {MasterBook.Max} Punkten ist der Brief verdient.")&&intro.Text.Contains("Geprüft wird nach dem dritten Jahr, danach jedes Jahr wieder.")&&  // ↳ Schwelle und Frist.
            Story(v)[0].Text.StartsWith("Talgeschichte · Ein neuer Hof im Tal · ")&&Story(v)[1]==intro,"Ankündigung unter dem ersten Brief");  // ↳ Der Brief des Kapitels liegt obenauf.
        Check(v.StoryOpened==1&&v.MasterTrials.Count==0&&v.Annals.Story!.Master==null,"Kapitel 1 ohne Spielstandfeld");  // ↳ Die Vorgabe braucht kein Feld.
        // Erstes Jahr: Mit dem vierten Kapitel endet es, der Dorfrat schreibt ein Zwischenzeugnis mit der echten Auswertung.
        for(int k=1;k<=4;k++){Close(v);if(k<4)After(v,k);}  // ↳ Vier Kapitel.
        var one=v.MasterTrials.Single();  // ↳ Der erste Brief.
        Check(one.Year==1&&one.Day==v.F.Day&&one.Parts.Length==6&&one.Points<MasterBook.Pass&&v.MasterPassed==0&&v.MasterRuleBlock()==null,"Zwischenzeugnis nach Jahr 1");  // ↳ Tag, Jahr und Punkte.
        Check(Council(v)[0].Text.StartsWith($"Meisterbrief · Zwischenzeugnis nach Jahr 1 · {one.Points} von 12 Punkten, verdient ab 7. Am meisten fehlt bei ")&&  // ↳ Punkte und Rat.
            Council(v)[0].Text.EndsWith("Die Prüfung folgt, wenn Kapitel 12 endet, danach jedes Jahr wieder."),"Brief nach Jahr 1");  // ↳ Mit der Frist.
        v=Reload(v);v.BeginObserving();After(v,4);  // ↳ Speichern und weiter.
        // Zweites Jahr: Auch neun Punkte bestehen vor der Prüfung nicht.
        for(int k=5;k<=8;k++){if(k==8)v.MasterProbe=Points(2,2,2,1,1,1);Close(v);if(k<8)After(v,k);}  // ↳ Neun Punkte in der Nacht nach Kapitel 8.
        Check(v.MasterTrials.Count==2&&v.MasterTrials[^1] is {Year:2,Points:9}&&v.MasterPassed==0&&  // ↳ Ein Brief, kein Meisterbrief.
            Council(v)[0].Text.StartsWith("Meisterbrief · Zwischenzeugnis nach Jahr 2 · 9 von 12 Punkten, verdient ab 7. "),"Zwischenzeugnis zählt nicht");  // ↳ Erst die Prüfung entscheidet.
        v=Reload(v);v.BeginObserving();After(v,8);  // ↳ Ein Brief mit genug Punkten vor der Prüfung ist speicherbar.
        for(int k=9;k<=11;k++){Close(v);After(v,k);}  // ↳ Bis zum Morgen von Kapitel 12.
        Check(v.StoryOpened==12&&v.StoryChapter(12)!.Open&&v.MasterRuleBlock()==null&&v.MasterTrials.Count==2,"Vor der Prüfung frei wählbar");  // ↳ Noch keine Prüfung.
        var hard=Reload(v);var easy=Reload(v);hard.BeginObserving();easy.BeginObserving();  // ↳ Drei Höfe vom selben Morgen.
        // Ausgewogen: Die Prüfung nach Jahr 3 scheitert mit sechs Punkten, ein Jahr später besteht der Hof mit sieben.
        v.MasterProbe=Points(1,1,1,1,1,1);Close(v);  // ↳ Kapitel 12 endet, der Dorfrat prüft.
        var exam=v.MasterTrials[^1];  // ↳ Die Prüfung.
        Check(v.StoryOpened==StoryCatalogue.FirstArc&&!v.StoryChapter(StoryCatalogue.FirstArc)!.Open&&!v.StoryFinished&&  // ↳ Kapitel 12 ist erzählt, das vierte Jahr folgt (BP-094.17).
            v.MasterTrials.Count==3&&exam is {Year:3,Points:6}&&exam.Day==v.F.Day&&v.MasterPassed==0&&  // ↳ Nicht bestanden.
            v.MasterRuleBlock()=="Seit dem Ende des dritten Jahres gilt die gewählte Frist."&&!v.SetMasterRule(MasterRule.Gemuetlich).Ok,"Prüfung nach Jahr 3, Frist fest");  // ↳ Kein Wechsel nach der Prüfung.
        Check(Council(v)[0].Text.StartsWith("Meisterbrief · Prüfung nicht bestanden · Der Dorfrat hat deinen Hof nach Jahr 3 geprüft: 6 von 12 Punkten, verdient ab 7. Am meisten fehlt bei Ansehen: ")&&  // ↳ Ergebnis und Rat.
            Council(v)[0].Text.EndsWith("Die nächste Prüfung ist in einem Jahr."),"Brief zur Prüfung");  // ↳ Wie es weitergeht.
        Check(v.ChronicleLines().Single(l=>l.Kind=="Meisterbrief") is {Title:"Meisterprüfung nach Jahr 3 nicht bestanden",Points:0,  // ↳ Eintrag in der Hofchronik ohne Ansehen.
            Text:"6 von 12 Punkten · Ansehen 1, Nachbarschaft 1, Dorfschau 1, Jahresergebnis 1, Hofausbau 1, Vielfalt 1"},"Chronik der Prüfung");  // ↳ Mit Punkten je Bedingung.
        int end=MasterBook.YearEnd(v.Annals.Story!,4);  // ↳ Jahreszeit der nächsten Prüfung.
        Check(end==v.Annals.Story!.Pages[StoryCatalogue.FirstArc-1].Season+5&&v.MasterSchedule()==$"Die nächste Prüfung folgt am ersten Morgen im {Valley.Content.Seasons[end%4]} von Jahr {end/4+1}.","Termin der nächsten Prüfung");  // ↳ Vier Jahreszeiten nach Kapitel 12.
        v.MasterProbe=Points(2,1,1,1,1,1);  // ↳ Sieben Punkte zwischen den Prüfungen.
        while(StoryCatalogue.SeasonIndex(v.F)<end){Check(v.MasterPassed==0&&v.MasterTrials.Count==3,"Ausgewogen nur mit Prüfung");Night(v);}  // ↳ Kein Brief vor dem Jahresende.
        Check(v.MasterTrials.Count==4&&v.MasterTrials[^1] is {Year:4,Points:7}&&v.MasterPassed==v.F.Day&&v.MasterTitle=="Meisterbetrieb des Tals"&&  // ↳ Bestanden am ersten Morgen des neuen Jahres.
            v.StoryLine()=="Kapitel 17   ·   0 von 3 Anliegen"&&v.StoryChapter(17)!.Open&&v.MasterLine()==$"Meisterbetrieb des Tals   ·   seit Tag {v.F.Day}","Bestanden nach Jahr 4");  // ↳ Titel und Zeilen, am selben Morgen beginnt das fünfte Jahr (BP-094.18).
        Check(Council(v)[0].Text==$"Meisterbrief · Meisterbetrieb des Tals · Der Dorfrat von {v.S.Village} schreibt: {v.S.Name}, mit 7 von 12 Punkten ist dein Hof ein Meisterbetrieb des Tals. "+  // ↳ Glückwunsch.
            "Der Meisterbrief steht ab heute in der Hofchronik. Das Spiel geht frei weiter.","Verdienter Brief");  // ↳ Kein Ende des Spiels.
        Check(v.ChronicleLines().Where(l=>l.Kind=="Meisterbrief").Select(l=>l.Title).Order().SequenceEqual(["Meisterbrief des Tals","Meisterprüfung nach Jahr 3 nicht bestanden"])&&  // ↳ Die gescheiterte Prüfung und der Brief.
            v.ChronicleLines().Single(l=>l.Title=="Meisterbrief des Tals").Text=="7 von 12 Punkten · Ansehen 2, Nachbarschaft 1, Dorfschau 1, Jahresergebnis 1, Hofausbau 1, Vielfalt 1","Chronik mit Brief");  // ↳ Punkte des Tages.
        int trials=v.MasterTrials.Count,passed=v.MasterPassed;v.MasterProbe=Points(0,0,0,0,0,0);  // ↳ Danach zählt nichts mehr.
        for(int i=0;i<10;i++)Night(v);  // ↳ Zehn weitere Tage.
        v=Reload(v);  // ↳ Der Stand bleibt gültig.
        Check(v.MasterTrials.Count==trials&&v.MasterPassed==passed&&v.SetMasterRule(MasterRule.Experte) is {Ok:false}&&  // ↳ Keine Briefe, keine Wahl mehr.
            v.MasterRuleBlock()=="Der Meisterbrief ist verdient. Die Frist bleibt, wie sie war."&&v.MasterSchedule()==$"Verdient an Tag {passed} mit 7 von 12 Punkten.","Nach dem Brief");  // ↳ Mit Grund.
        // Experte: eine einzige Prüfung. Danach bringen selbst volle Punkte keinen Brief.
        Yes(hard.SetMasterRule(MasterRule.Experte));hard.MasterProbe=Points(2,2,1,1,0,0);Close(hard);  // ↳ Sechs Punkte zur Prüfung.
        Check(hard.MasterTrials.Count==3&&hard.MasterTrials[^1] is {Year:3,Points:6}&&hard.MasterPassed==0&&  // ↳ Nicht bestanden.
            Council(hard)[0].Text.EndsWith("Im Modus Experte gibt es keine zweite Prüfung. Dein Hof spielt frei weiter.")&&  // ↳ Ohne zweite Prüfung.
            hard.MasterSchedule()=="Die einzige Prüfung ist vorbei. Dein Hof spielt frei weiter."&&!hard.SetMasterRule(MasterRule.Gemuetlich).Ok,"Experte: eine Prüfung");  // ↳ Kein Ausweg über die Frist.
        hard.MasterProbe=Points(2,2,2,2,2,2);int limit=StoryCatalogue.SeasonIndex(hard.F)+MasterBook.PerYear+1;  // ↳ Volle Punkte über mehr als ein Jahr.
        while(StoryCatalogue.SeasonIndex(hard.F)<limit)Night(hard);  // ↳ Spielt weiter.
        Check(hard.MasterTrials.Count==3&&hard.MasterPassed==0,"Experte ohne zweite Prüfung");  // ↳ Kein weiterer Brief.
        hard=Reload(hard);  // ↳ Der Stand bleibt gültig.
        // Gemütlich: ohne Frist. Der Brief kommt am Morgen, nachdem die Schwelle erreicht ist, auch mitten im Jahr.
        Yes(easy.SetMasterRule(MasterRule.Gemuetlich));easy.MasterProbe=Points(1,1,1,1,1,1);Night(easy);  // ↳ Sechs Punkte reichen nicht.
        Check(easy.MasterPassed==0&&easy.StoryChapter(12)!.Open,"Gemütlich unter der Schwelle");  // ↳ Kein Brief.
        easy.MasterProbe=Points(2,2,1,1,1,0);Night(easy);  // ↳ Sieben Punkte mitten im Kapitel.
        Check(easy.MasterPassed==easy.F.Day&&easy.MasterTrials.Count==2&&easy.StoryChapter(12)!.Open&&Council(easy)[0].Text.StartsWith("Meisterbrief · Meisterbetrieb des Tals · ")&&  // ↳ Verdient ohne Prüfung.
            easy.ChronicleLines().Single(l=>l.Kind=="Meisterbrief").Title=="Meisterbrief des Tals"&&easy.MasterRuleBlock()!=null,"Gemütlich ohne Frist");  // ↳ Eintrag und feste Frist.
        Close(easy);  // ↳ Das Ende von Jahr 3 bringt keinen weiteren Brief.
        Check(easy.MasterTrials.Count==2&&Council(easy).Count(n=>n.Text.StartsWith("Meisterbrief · Meisterbetrieb des Tals · "))==1,"Nach dem Brief kein Jahresbrief");  // ↳ Ein Glückwunsch.
        easy=Reload(easy);  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK MEISTERBRIEF ABLAUF · Ankündigung mit Kapitel 1, Zwischenzeugnisse nach Jahr 1 und 2 ohne Wirkung · Ausgewogen: Prüfung nach Jahr 3 nicht bestanden, nach Jahr 4 bestanden · "+  // ↳ Ergebnis.
            "Experte: eine Prüfung, danach kein Brief · Gemütlich: Brief mitten im Jahr · Hofpost, Hofchronik, Titel und Speichern an jeder Stelle");  // ↳ Was geprüft wurde.
        return (v,hard,easy);  // ↳ Für die Schutzprobe.
    }  // ↳ Ende von MasterFlow

    // Veränderte Spielstände: jede Regel der Prüfung mit einem Beispiel an einem der drei Höfe.
    static void MasterTampering(Valley even,Valley hard,Valley easy){  // ↳ Ausgewogen bestanden, Experte gescheitert, Gemütlich bestanden.
        int n=0;  // ↳ Zahl der abgewiesenen Stände.
        void No(Valley farm,string what,Action<StoryBook,MasterRecord> damage){Reject(farm,what,w=>{var b=w.Annals.Story!;damage(b,b.Master!);});n++;}  // ↳ Verändert nur den Meisterbrief.
        int today=even.F.Day;  // ↳ Heutiger Tag des ersten Hofs.
        No(even,"Unbekannte Frist",(b,m)=>m.Rule=(MasterRule)7);  // ↳ Nur drei Stufen.
        No(even,"Fehlende Liste",(b,m)=>m.Trials=null!);  // ↳ Unvollständiges Feld.
        No(even,"Leerer Brief",(b,m)=>m.Trials[0]=null!);  // ↳ Jeder Brief hat Tag, Jahr und Punkte.
        No(even,"Fünf Bedingungen",(b,m)=>m.Trials[0]=m.Trials[0] with{Parts=[1,1,1,1,1]});  // ↳ Genau sechs.
        No(even,"Drei Punkte für eine Bedingung",(b,m)=>m.Trials[0].Parts[0]=3);  // ↳ Höchstens zwei.
        No(even,"Negative Punkte",(b,m)=>m.Trials[1].Parts[5]=-1);  // ↳ Mindestens null.
        No(even,"Jahr null",(b,m)=>m.Trials[0]=m.Trials[0] with{Year=0});  // ↳ Jahre beginnen bei eins.
        No(even,"Zwei Briefe für ein Jahr",(b,m)=>m.Trials.Insert(1,m.Trials[0] with{Day=m.Trials[0].Day+1}));  // ↳ Höchstens ein Brief je Jahr.
        No(even,"Vertauschte Briefe",(b,m)=>(m.Trials[0],m.Trials[1])=(m.Trials[1],m.Trials[0]));  // ↳ Zeitliche Folge.
        No(even,"Jahr vor seinem vierten Kapitel",(b,m)=>m.Trials[0]=m.Trials[0] with{Day=b.Pages[3].Closed-1});  // ↳ Ein Jahr endet mit Kapitel 4.
        No(even,"Brief vor Kapitel 1",(b,m)=>m.Trials[0]=m.Trials[0] with{Day=b.Pages[0].Opened-1});  // ↳ Erst ab dem ersten Kapitel.
        No(even,"Jahr nach heute",(b,m)=>m.Trials[^1]=m.Trials[^1] with{Year=9});  // ↳ Kalender und Kapitel belegen höchstens das laufende Jahr.
        No(even,"Brief in der Zukunft",(b,m)=>{m.Trials[^1]=m.Trials[^1] with{Day=today+1};m.Passed=today+1;});  // ↳ Höchstens heute.
        No(even,"Viertes Jahr am Tag der dritten Prüfung",(b,m)=>m.Trials[3]=m.Trials[3] with{Day=b.Pages[StoryCatalogue.FirstArc-1].Closed});  // ↳ Spätere Jahre folgen Kapitel 12, auch wenn danach weitere Kapitel erzählt sind.
        No(even,"Verdient ohne Punkte",(b,m)=>m.Parts=null);  // ↳ Der Brief nennt seine Punkte.
        No(even,"Verdient unter der Schwelle",(b,m)=>{m.Parts=[1,1,1,1,1,1];m.Trials[^1]=m.Trials[^1] with{Parts=[1,1,1,1,1,1]};});  // ↳ Mindestens sieben Punkte.
        No(even,"Andere Punkte als die Prüfung",(b,m)=>m.Parts=[2,2,2,1,0,0]);  // ↳ Dieselben Punkte wie die bestandene Prüfung.
        No(even,"Verdient vor der Prüfung",(b,m)=>m.Passed--);  // ↳ Ausgewogen nur mit Prüfung.
        No(hard,"Zweite Prüfung im Modus Experte",(b,m)=>m.Trials.Add(new(hard.F.Day,4,[0,0,0,0,0,0])));  // ↳ Experte prüft einmal.
        No(hard,"Bestandene Prüfung ohne Brief",(b,m)=>m.Trials[^1]=m.Trials[^1] with{Parts=[2,2,2,2,2,2]});  // ↳ Genug Punkte bei der Prüfung heißt verdient.
        No(hard,"Punkte ohne verdienten Brief",(b,m)=>m.Parts=[2,2,2,2,2,2]);  // ↳ Punkte des Tages nur mit Brief.
        No(hard,"Verdient ohne Prüfung",(b,m)=>{m.Passed=hard.F.Day;m.Parts=[2,2,2,2,2,2];});  // ↳ Mit Frist nur über die Prüfung.
        No(easy,"Brief nach dem verdienten",(b,m)=>m.Trials.Add(new(easy.F.Day,3,[0,0,0,0,0,0])));  // ↳ Danach schreibt der Dorfrat nicht mehr.
        No(easy,"Verdient vor Kapitel 1",(b,m)=>{m.Trials.Clear();m.Passed=b.Pages[0].Opened-1;});  // ↳ Erst mit der Geschichte.
        Console.WriteLine($"OK MEISTERBRIEF SCHUTZ · {n} veränderte Spielstände abgewiesen · Frist, Jahre, Tage, Punkte und Prüfung gegen Kapitel und Kalender");  // ↳ Ergebnis.
    }  // ↳ Ende von MasterTampering

    // Meisterbrief (BP-094.15): spielt Höfe mit eingeschalteter Geschichte durchgehend und meldet die Briefe des Dorfrats
    // zum Ende jedes Jahres der Geschichte samt Punkten je Bedingung. Jede Spielweise läuft einmal ohne und einmal mit
    // Dorfschau, bei der der Hof am Schautag je Klasse seine beste Charge einreicht. Ohne Dorfschau nennt die Zeile auch,
    // wie viele Höfe mit einer Medaille bestanden hätten.
    public static void MeasureMaster(int worlds,int days){  // ↳ Grundlage für die Schwellen in MasterBook.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(worlds);  // ↳ Mindestens eine Welt.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);  // ↳ Mindestens ein Tag.
        foreach(var (way,grow,expand,careless) in new[]{("Wachstum",true,true,false),("Grundhof",false,false,false),("Nachlässig",false,false,true)})  // ↳ Hof mit Ausbau, ohne Ausbau und mit nachlässiger Pflege.
        foreach(bool show in new[]{false,true}){string variant=show?way+" mit Dorfschau":way;  // ↳ Erst ohne, dann mit Dorfschau.
            int passed=0,medal=0,exams=0;  // ↳ Bestandene Prüfungen, mit einer Medaille bestanden, geprüfte Höfe.
            for(int w=0;w<worlds;w++){  // ↳ Jede Welt.
                uint seed=unchecked(263u+2654435761u*(uint)w);  // ↳ Dieselbe Weltfolge wie die Balanceprobe.
                Valley? farm=null;  // ↳ Gespielter Hof.
                BalanceTrials.Play(seed,days,8,v=>{v.BeginStory();farm=v;},expand:expand,careless:careless,grow:grow,show:show);  // ↳ Durchgehend mit Talgeschichte und Vorgabe Ausgewogen.
                var f=farm!;var m=f.MasterStanding();  // ↳ Heutiger Stand.
                var exam=f.MasterTrials.FirstOrDefault(t=>t.Year==MasterBook.ExamYear);  // ↳ Die erste Prüfung, falls schon geschrieben.
                if(exam!=null){exams++;if(exam.Points>=MasterBook.Pass)passed++;else if(exam.Points+1>=MasterBook.Pass&&exam.Parts[2]==0)medal++;}  // ↳ Zählt Ausgang und knappe Fälle.
                Console.WriteLine($"MEISTERBRIEF {variant} · Welt {seed} · Tag {f.F.Day} · {f.StoryOpened} Kapitel · Briefe "+  // ↳ Briefe je Jahr.
                    (f.MasterTrials.Count==0?"keine":string.Join(", ",f.MasterTrials.Select(t=>$"Jahr {t.Year} {t.Points} ({string.Join("",t.Parts)})")))+  // ↳ Punkte je Brief und Bedingung.
                    $" · heute {m.Points} von {MasterBook.Max} · "+string.Join(" · ",m.Parts.Select(p=>$"{p.Name} {p.Points} ({p.Now})")));  // ↳ Stand je Bedingung.
            }  // ↳ Ende der Welten.
            Console.WriteLine($"OK MEISTERBRIEF MESSUNG · {variant} · {worlds} Welten · {days} Tage · {exams} geprüft · {passed} bestanden · {medal} mit einer Medaille");  // ↳ Zusammenfassung je Variante.
        }  // ↳ Ende der Varianten.
    }  // ↳ Ende von MeasureMaster
}  // ↳ Ende von StoryTests
