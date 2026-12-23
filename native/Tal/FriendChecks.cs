using Godot;  // ↳ Nutzt das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Modellanfragen des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Freundschaften.
{  // ↳ Beginn von Main
    // Freunde im Dorf (BP-058.01, 058.15 bis 058.17). Geprüft werden die Hofsuche, die stehende Zeit bei offenem Fenster,
    // die Wahl der Person, gesperrtes Plaudern und Schenken ohne Begegnung, „Hingehen“ mit Wiederöffnen bei der Person,
    // Plaudern über die Hauptschaltfläche, die Personenkarte mit Hingehen, Plaudern und Freundschaft, ein Geschenk aus dem
    // Hoflager mit Buchung wie Eigenverbrauch, der Brief der ersten Stufe in der Hofpost mit dem Weg zur Person, die
    // Modellwahl unter erlaubten Zeilen und „Nicht warten“, zuletzt der Weg vom Talboten zur Person mit Geburtstag. Ansehen
    // ohne Handlung ändert den Hof nicht. Während eines Arbeitsgangs sperren Fenster und Personenkarte „Hingehen“ schon beim
    // Zeigen mit dem Grund aus der Vorschau des Kerns.
    IEnumerable<int> FriendChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Freundschaft";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Freundschaften.
        int issues=Ui.FaceIssues.Count,regions=0;  // ↳ Befunde der Bedienregeln vor dieser Probe und geprüfte Flächen.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Bildschirmmitte für die Personenkarte.
        // Breitenprobe für Texte ohne Schaltfläche: Sie dürfen bei normaler Schrift nicht gekürzt werden.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.
        // Stellt die Hoffigur ohne Auftrag neben die Person, wie FriendTests.Meet im Kern.
        void Beside(int id){  // ↳ Ersetzt den Fußweg, wo die Probe ihn nicht prüft.
            var a=V.S.People[id];  // ↳ Die Person aus dem Dorf.
            var spot=V.Indoors(a)?V.AddressOf(id).Door:a.At;  // ↳ Haustür oder Standfeld.
            V.Player.Jobs.Clear();V.Player.Road.Clear();V.Player.Next=null;V.Player.Alpha=0;V.Player.At=spot;  // ↳ Ohne Auftrag am Ziel.
            Must(V.MeetBlock(id)=="","Begegnung mit "+a.Name);  // ↳ Danach gilt die Begegnung.
        }  // ↳ Ende von Beside
        // Merkt Mähen auf der ersten mähbaren Wiese um die Haustür vor. Danach lehnt der Kern jeden Gehauftrag ab (BP-058.01).
        void Mowing(){  // ↳ Ein eigener Arbeitsgang der Hoffigur.
            V.Cancel();  // ↳ Ein Rest des letzten Wegs würde das Mähen sonst sperren.
            var door=V.Home.Door;  // ↳ Mitte der Suche.
            var lawn=Enumerable.Range(-12,25).SelectMany(dx=>Enumerable.Range(-12,25).Select(dz=>new Cell(door.X+dx,door.Z+dz))).First(c=>V.CanTend("mow",c).Ok);  // ↳ Mähbare Wiese.
            var mow=V.Order("mow",lawn);  // ↳ Über denselben Auftragsweg wie die Leiste.
            Must(mow.Ok,"Mähen vorgemerkt · "+mow.Message);  // ↳ Nennt sonst den Grund des Kerns.
        }  // ↳ Ende von Mowing
        int walkLocks=0;  // ↳ Zahl der Stellen, an denen „Hingehen“ mit dem Grund des Kerns gesperrt war.
        for(int i=0;i<600&&V.F.Minutes<600;i++)V.Advance(1/Valley.ClockRate);  // ↳ Vormittag, alle Haushalte sind wach.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.

        // Hofsuche → Freunde im Dorf. Die Zeit steht, solange das Fenster offen ist.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Geschenk";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt einen Suchbegriff.
        Hit("Treffer Freunde im Dorf");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="friends"&&Frozen,"Hofsuche öffnet Freunde im Dorf, die Zeit steht");  // ↳ Seitenfenster offen, Spiel angehalten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Trefferflächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit("Freundschaft mit "+V.S.People[3].Name);yield return 0;  // ↳ Wählt den zweiten Haushalt.
        Must(Ui.FriendPick==3&&V.MeetBlock(3)!=""&&Ui.Locked("Freundschaft plaudern")&&Ui.Locked("Freundschaft schenken")&&Ui.HasAction("Freundschaft hingehen"),  // ↳ Ohne Begegnung gesperrt.
            "Ohne Begegnung kein Gespräch und kein Geschenk");  // ↳ Hingehen bleibt offen.
        foreach(var stage in Valley.FriendNames)Fits(stage,24,347,"Stufe",true);  // ↳ Jede Stufe passt in die Titelschrift.
        for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
            Fits($"{Valley.Occupation(id)}   ·   Stufe 5 von 5",15,347,"Haushalt");  // ↳ Haushalt und Stufe.
            Fits($"Lieblingsgeschenke   ·   {string.Join(", ",V.LovedNames(id))}",14,347*2,"Vorlieben");  // ↳ Höchstens zwei Zeilen.
        }  // ↳ Ende der Haushalte
        Fits($"{Valley.FriendSteps[5]-1} von {Valley.FriendSteps[5]} Punkten   ·   dann {Valley.FriendNames[5]}",14,347,"Punkte");  // ↳ Längste Punktezeile.
        Fits("Heute Geburtstag   ·   ein Geschenk zählt dreifach",14,347,"Geburtstag");  // ↳ Geburtstagszeile.
        Fits($"Geschenke in sieben Tagen   ·   {Valley.FriendGiftsPerWeek} von {Valley.FriendGiftsPerWeek}",14,347,"Wochenlimit");  // ↳ Zeile zum Wochenlimit.
        for(int level=1;level<=5;level++)Fits($"Ab {Valley.FriendNames[level]}   ·   {Valley.FriendPerk(level)}",14,347*2,"Nächste Stufe");  // ↳ Höchstens zwei Zeilen.
        foreach(var k in Valley.Content.Goods.Keys.Where(Valley.Produce))Fits($"{Valley.Content.Goods[k].Name}   ·   {Valley.Content.Quality[2]}",14,347-88,"Geschenk");  // ↳ Jede Ware mit längster Güte.
        int top=(Valley.GiftLoved+2*Valley.GiftGrade)*Valley.GiftBirthday;  // ↳ Höchste Punktzahl eines Geschenks.
        foreach(var taste in Valley.TasteNames)Fits($"{taste}   ·   +{top} Punkte",14,347-88,"Wirkung");  // ↳ Wirkungszeile jeder Vorliebe.
        Fits("Keine eigenen Erzeugnisse im Hoflager",14,347-88,"Wirkung");  // ↳ Hinweis ohne Ware.
        // Eigene Sätze beim Plaudern (BP-058.15): Mit den längsten Angaben und den Namen im Spielstand, beim Wetter mit der breitesten
        // Ansage für morgen, passt die Meldung nach dem Gespräch samt Punkten in die drei Zeilen unter der Begegnung.
        int voices=0;  // ↳ Geprüfte Sätze.
        string tomorrow=FriendCards.Tomorrow.Values.MaxBy(t=>Ui.SkyWidth(t,15,false))!;  // ↳ Breiteste Ansage für morgen.
        foreach(var c in FriendCards.All.Values)foreach(var (key,said) in c.Voice)foreach(var text in said){  // ↳ Jeder Satz jeder Person.
            string line=V.TaleText(FriendCards.Longest(text))+(key.StartsWith("weather|",StringComparison.Ordinal)?" "+tomorrow:"");voices++;  // ↳ Satz, wie ihn die Person sagen kann.
            string points=key=="feast|today"?$"+{2*Valley.FriendTalk} Freundschaft am Fest":$"+{Valley.FriendTalk} Freundschaft";  // ↳ Am Fest zählt das Gespräch doppelt.
            Must(Ui.Rows($"{V.S.People[c.Id].Name}: „{line}“   ·   {points}",347,15).Count<=3,$"Eigener Satz länger als drei Zeilen · {c.Id} {key} · {line}");  // ↳ Wie Paragraph im Fenster.
        }  // ↳ Ende der Sätze
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Ein laufender Arbeitsgang sperrt „Hingehen“ schon beim Zeigen, mit dem Grund, den der Kern sonst erst beim Klick nennt.
        Mowing();Ui.OpenFriend(3);yield return 0;  // ↳ Fenster bei Jonas, die Hoffigur soll mähen.
        string busy=V.MeetWalkBlock(3);  // ↳ Grund aus der Vorschau des Kerns.
        Must(busy!=""&&Ui.Locked("Freundschaft hingehen")&&Ui.TipFor("Freundschaft hingehen")==busy&&V.Player.Jobs.Count==1,  // ↳ Gesperrt, Mähen bleibt vorgemerkt.
            $"Hingehen während des Mähens gesperrt mit „{busy}“, angezeigt „{Ui.TipFor("Freundschaft hingehen")}“");walkLocks++;  // ↳ Nennt beide Texte.
        Open("");V.Cancel();yield return 0;  // ↳ Mähen abbrechen.
        Must(V.Player.Jobs.Count==0&&V.MeetWalkBlock(3)=="","Nach dem Abbrechen ist Hingehen wieder frei");  // ↳ Die Vorschau folgt der Arbeitsliste.

        // Hingehen: Das Fenster schließt, die Zeit läuft, bei der Person öffnet es sich wieder.
        int tries=0;  // ↳ Wege bis zur Begegnung.
        while(Panel!="friends"&&tries<3){  // ↳ Höchstens drei Wege, die Trefferquote misst die Kernprobe.
            Ui.OpenFriend(3);yield return 0;  // ↳ Fenster bei Jonas.
            Hit("Freundschaft hingehen");yield return 0;tries++;  // ↳ Schickt die Hoffigur los.
            Must(Panel==""&&Ui.FriendWalk==3&&V.Busy,"Hingehen schließt das Fenster und startet den Weg");  // ↳ Weg läuft.
            for(int i=0;i<6000&&V.Busy&&Panel!="friends";i++){V.Advance(.1/Valley.ClockRate);yield return 0;}  // ↳ Geht in Zehntelminuten, jedes Bild prüft die Begegnung.
            yield return 0;  // ↳ Ein Bild nach dem Ende des Wegs.
        }  // ↳ Ende der Wege
        Must(Panel=="friends"&&Ui.FriendPick==3&&V.MeetBlock(3)==""&&Ui.FriendWalk==0,"Hingehen öffnet das Fenster bei der Person");  // ↳ Begegnung erreicht.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster bei der Person.

        // Plaudern über die Hauptschaltfläche: feste Punkte, einmal am Tag, keine Spur im Entscheidungsprotokoll.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Gespräch.
        Hit("Freundschaft plaudern");yield return 0;yield return 0;  // ↳ Plaudert nach der Kernregel.
        Must(V.TalkedToday(3)&&V.FriendPoints(3)==Valley.FriendTalk&&Ui.FriendText.Contains($"+{Valley.FriendTalk} Freundschaft",StringComparison.Ordinal)&&  // ↳ Punkte und Rückmeldung.
            Ui.Locked("Freundschaft plaudern")&&V.F.Money==cash&&V.S.Intelligence?.Trail?.Any(d=>d.Action==FriendChat.Key)!=true,"Plaudern im Fenster");  // ↳ Einmal am Tag, ohne Kosten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster nach dem Gespräch.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Personenkarte: ohne Begegnung Hingehen und Freundschaft, neben der Person Plaudern.
        var ida=V.S.People[4];  // ↳ Café.
        Meet(ida,size*.5f);yield return 0;  // ↳ Karte der Person.
        Ui.AuditPerson(ida.Name,"Person folgen","Person nah","Person Wohnhaus","Person Dorfhandel",V.MeetBlock(4)==""?"Person Plaudern":"Person Hingehen","Person Freundschaft");  // ↳ Alle Zeilen genau einmal.
        if(V.MeetBlock(4)!=""){  // ↳ Ohne Begegnung bietet die Karte „Hingehen“.
            Must(!Ui.Locked("Person Hingehen"),"Hingehen auf der Personenkarte frei");  // ↳ Tagsüber ohne Arbeitsgang.
            Mowing();yield return 0;  // ↳ Die Hoffigur soll mähen, die Karte bleibt offen.
            string cardBlock=V.MeetWalkBlock(4);  // ↳ Grund aus der Vorschau des Kerns.
            Must(cardBlock!=""&&Ui.Locked("Person Hingehen")&&Ui.TipFor("Person Hingehen")==cardBlock,$"Personenkarte sperrt Hingehen mit „{cardBlock}“");walkLocks++;  // ↳ Derselbe Grund wie im Fenster.
            V.Cancel();yield return 0;  // ↳ Mähen abbrechen.
            Must(!Ui.Locked("Person Hingehen"),"Hingehen auf der Personenkarte wieder frei");  // ↳ Die Karte folgt der Arbeitsliste.
        }  // ↳ Ende der Karte ohne Begegnung
        Hit("Person Freundschaft");yield return 0;yield return 0;  // ↳ Weg zur Freundschaftsseite.
        Must(Panel=="friends"&&Ui.FriendPick==4,"Personenkarte öffnet die Freundschaft");  // ↳ Fenster bei Ida.
        Open("");yield return 0;Beside(4);  // ↳ Die Hoffigur steht neben Ida.
        Meet(ida,size*.5f);yield return 0;  // ↳ Wieder die Karte.
        Ui.AuditPerson(ida.Name,"Person folgen","Person nah","Person Wohnhaus","Person Dorfhandel","Person Plaudern","Person Freundschaft");  // ↳ Jetzt mit Plaudern.
        Hit("Person Plaudern");yield return 0;yield return 0;  // ↳ Plaudert über die Karte.
        Must(Panel=="friends"&&Ui.FriendPick==4&&V.TalkedToday(4)&&V.FriendPoints(4)==Valley.FriendTalk,"Plaudern aus der Personenkarte");  // ↳ Gespräch im Fenster.

        // Geschenk aus dem Hoflager: Wirkung zuerst unbekannt, Buchung wie Eigenverbrauch, danach ist die Vorliebe bekannt.
        Stock("apple",1);Stock("onion",1);  // ↳ Ein Apfel und eine Zwiebel im Hoflager.
        Open("");yield return 0;Ui.OpenFriend(4);yield return 0;  // ↳ Wieder das Fenster bei Ida.
        Must(Ui.FriendGiftShown!=null&&Ui.HasAction("Freundschaft schenken")&&!Ui.Locked("Nächstes Geschenk"),"Geschenkwahl");  // ↳ Mehrere Waren zur Wahl.
        // Stufe Fremd: kurze Platzhalter, wann beides bekannt wird, sagt nur die Stufenzeile darunter (BP-105.06).
        Must(Ui.FriendNotesShown is (var birthday,"Lieblingsgeschenke   ·   noch unbekannt")&&!birthday.Contains("Nachbarschaft",StringComparison.Ordinal),  // ↳ Keine Wiederholung von „ab Nachbarschaft“.
            $"Platzhalter in Freunde im Dorf · {Ui.FriendNotesShown}");  // ↳ Nennt die gezeigten Zeilen.
        string first=Ui.FriendGiftShown!.Item;  // ↳ Die erste Ware der Liste.
        Hit("Nächstes Geschenk");yield return 0;  // ↳ Blättert weiter.
        Must(Ui.FriendGiftShown?.Item!=first,"Nächstes Geschenk");  // ↳ Eine andere Ware.
        for(int i=0;i<40&&Ui.FriendGiftShown?.Item!="apple";i++){Hit("Nächstes Geschenk");yield return 0;}  // ↳ Blättert bis zum Apfel.
        Must(Ui.FriendGiftShown is {Item:"apple",Known:false,Block:""},"Apfel mit verdeckter Wirkung");  // ↳ Die Vorliebe ist auf Stufe 0 noch unbekannt.
        int apples=V.F.Bag["apple"][1]+V.F.House["apple"][1];var books=V.F.Log.Income.Values.Sum();  // ↳ Bestand und Einnahmen vor dem Geschenk.
        Hit("Freundschaft schenken");yield return 0;yield return 0;  // ↳ Schenkt einen Apfel.
        Must(V.F.Bag["apple"][1]+V.F.House["apple"][1]==apples-1&&V.F.Money==cash&&V.F.Log.Income.Values.Sum()==books&&  // ↳ Ein Apfel weniger, kein Erlös.
            V.FriendLevel(4)==1&&V.TasteKnown(4,"apple")&&Ui.FriendText.Contains("Neue Stufe: Nachbarschaft",StringComparison.Ordinal)&&  // ↳ Stufe 1 und Vorliebe bekannt.
            Ui.Locked("Freundschaft schenken")&&V.F.Log.Events.Any(e=>e.StartsWith("Geschenk · Apfel an "+ida.Name,StringComparison.Ordinal)),"Geschenk über das Fenster");  // ↳ Heute kein zweites Geschenk.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster nach dem Geschenk.

        // Der Brief der ersten Stufe steht in der Hofpost. Wie alle Hofmeldungen kommt er ohne Karte, sein Weg führt zu Ida.
        var letter=News.First(n=>n.Path=="friends");  // ↳ Brief in der Hofpost.
        Must(letter.Text.StartsWith("Brief von "+ida.Name,StringComparison.Ordinal)&&letter.Kind==BulletinKind.Farm&&V.By(letter.Site)?.Owner==4&&!letter.Read,"Brief in der Hofpost");  // ↳ Mit Wohnhaus als Ort.
        Ui.OpenFriend(2);yield return 0;Open("inbox");yield return 0;Choose("notice",0);yield return 0;yield return 0;  // ↳ Hofpost mit allen Meldungen.
        regions+=Ui.AuditPremium();  // ↳ Hofpost mit dem neuen Verweis.
        Hit("Zur Freundschaft");yield return 0;yield return 0;  // ↳ Weg aus der Hofpost.
        Must(Panel=="friends"&&Ui.FriendPick==4&&News.First(n=>n.Path=="friends").Read,"Hofpost führt zur Freundschaft");  // ↳ Wieder bei Ida, der Brief ist gelesen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // Modellwahl: Bloom Social darf entscheiden. Das Modell wählt eine erlaubte Zeile, die Punkte bleiben gleich.
        Must(V.ConfigureMind("relations",new(Assistance.Decision)).Ok,"Bloom Social mit Modellwahl");  // ↳ Das Modell darf wählen.
        var load=new MachineLoad(.1,4096,512,.1);  // ↳ Genug Speicher für die Probe.
        Ui.UseProbe(new ScriptedMind(q=>q.Ids[^1]),load);  // ↳ Wählt immer die letzte angebotene Zeile.
        Beside(5);var lines=V.ChatLines(5);  // ↳ Neben Leon, mit den heute erlaubten Zeilen.
        Ui.OpenFriend(5);yield return 0;  // ↳ Fenster bei Leon.
        Hit("Freundschaft plaudern");yield return 0;  // ↳ Fragt das Modell.
        for(int i=0;i<300&&Ui.FriendAsking;i++)yield return 0;  // ↳ Wartet auf die Antwort.
        Must(!Ui.FriendAsking&&V.TalkedToday(5)&&V.FriendPoints(5)==Valley.FriendTalk&&V.Friendship(5).Line==lines[^1].Text&&  // ↳ Die gewählte Zeile, gleiche Punkte.
            V.S.Intelligence!.Trail!.Count(d=>d.Action==FriendChat.Key)==1,"Modellwahl unter erlaubten Zeilen");  // ↳ Ein Eintrag im Entscheidungsprotokoll.
        Open("");yield return 0;int offered=lines.Count;  // ↳ Schließt das Fenster und merkt die Zahl der angebotenen Zeilen.
        // „Nicht warten“: Die Antwort bleibt aus, die Person antwortet mit der Zeile der festen Regel.
        var held=new AnswerProbe(System.Environment.CurrentManagedThreadId);Ui.UseProbe(held,load);  // ↳ Hält die Antwort zurück.
        Beside(2);lines=V.ChatLines(2);var native=V.NativeChat(2,lines);  // ↳ Neben Hanna, mit der Zeile der Kernregel.
        Ui.OpenFriend(2);yield return 0;  // ↳ Fenster bei Hanna.
        Hit("Freundschaft plaudern");yield return 0;  // ↳ Fragt das Modell.
        Must(Ui.FriendAsking&&Ui.HasAction("Freundschaft sofort")&&!V.TalkedToday(2),"Wartet auf das Modell");  // ↳ Noch kein Gespräch.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Fenster während der Modellwahl.
        Hit("Freundschaft sofort");yield return 0;yield return 0;  // ↳ Nicht länger warten.
        for(int i=0;i<120&&!held.Stopped;i++)yield return 0;  // ↳ Der Abbruch erreicht den Dienst auf seinem eigenen Faden.
        Must(!Ui.FriendAsking&&held.Stopped&&V.TalkedToday(2)&&V.Friendship(2).Line==native?.Text&&V.FriendPoints(2)==Valley.FriendTalk,"Nicht warten nutzt die Kernregel");  // ↳ Zeile der festen Regel.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Ui.EndProbe();Must(V.ConfigureMind("relations",new(Assistance.Classic)).Ok,"Bloom Social zurück");  // ↳ Zurück zur Grundeinstellung.

        // Talbote (BP-058.17): Ein bekannter Geburtstag ohne Termin im Dorfkalender steht als eigene Zeile und führt zur Person.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Frischer Hof ohne Dorfkalender.
        V.S.Friends=new();V.S.Friends.People.Add(new Friend{Id=2,Points=Valley.FriendSteps[1],Reached=1,Contact=V.F.Day});  // ↳ Hanna auf Stufe 1, ihr Geburtstag ist bekannt.
        for(int i=0;i<60&&!V.BirthdayToday(2);i++)Must(V.Finish().Ok,"Tagesabschluss bis zum Geburtstag");  // ↳ Bis zu Hannas Geburtstag.
        Open("paper");yield return 0;yield return 0;  // ↳ Der Talbote.
        var paper=V.VillageHeadline();  // ↳ Zeile zum Dorfleben aus dem Kern.
        Must(V.BirthdayToday(2)&&paper.Panel=="friends"&&paper.Head.EndsWith(V.S.People[2].Name+" Geburtstag",StringComparison.Ordinal)&&Ui.HasAction("Talbote Geburtstag"),  // ↳ Verweis im Talboten.
            "Talbote nennt den Geburtstag · "+paper.Head);  // ↳ Nennt die Zeile.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Talbote mit der Zeile zum Geburtstag.
        Hit("Talbote Geburtstag");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="friends"&&Ui.FriendPick==2,"Talbote führt zur Person mit Geburtstag");  // ↳ Freundschaftsseite bei Hanna.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK FREUNDE IM DORF · Hofsuche, Personenkarte und Hofpost führen hinein, die Zeit steht im Fenster · Hingehen öffnet das Fenster bei der Person nach {tries} Weg"+(tries==1?"":"en")+$", während des Mähens an {walkLocks} Stellen gesperrt mit dem Grund des Kerns · "+  // ↳ Meldet das Ergebnis.
            $"Plaudern im Fenster und aus der Personenkarte, Geschenk wie Eigenverbrauch mit Brief der ersten Stufe, Talbote führt zum Geburtstag · Modellwahl unter {offered} erlaubten Zeilen, Nicht warten mit der Kernregel · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung · "+  // ↳ Zählt die geprüften Flächen.
            $"{voices} eigene Sätze beim Plaudern samt Punkten in höchstens drei Zeilen");  // ↳ Breite der eigenen Stimme im Fenster.
    }  // ↳ Ende von FriendChecks
}  // ↳ Ende von Main
