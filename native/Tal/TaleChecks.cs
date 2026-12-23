using Godot;  // ↳ Nutzt die Bildschritte von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Speicherteile des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Geschichten der Dorfbewohner.
{  // ↳ Beginn von Main
    // Geschichten der Dorfbewohner im Fenster „Freunde im Dorf“ (BP-058.19). Geprüft werden zuerst alle Titel, Texte, Bitten
    // und Ankündigungen der vier Personen in der Schrift des Fensters. Danach im Spiel: der Umschalter „Geschichte“ vor der
    // ersten Stufe, die Marke am Umschalter bei fälligem Kapitel, das erste Kapitel über „Plaudern“ mit Wechsel auf die Seite,
    // das zweite Kapitel mit der Bitte „Tomaten schenken“, offen und nach dem Geschenk erfüllt, Blättern mit ‹ und ›, „Zurück“
    // zu Geburtstag und Vorlieben und der Wechsel der Person bei offener Seite. Ansehen und Blättern ändern den Hof nicht.
    IEnumerable<int> TaleChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Dorfgeschichten";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(58019));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Freundschaften.
        int issues=Ui.FaceIssues.Count,regions=0,texts=0,lines=0;  // ↳ Befunde vor dieser Probe, geprüfte Flächen, Kapiteltexte und Zeilen.
        const float Span=347,Title=Span-74;  // ↳ Breite des Fensters und des Titels neben den Pfeilen.
        void Fits(string text,float width,string where){Must(Ui.SkyWidth(text,14,false)<=width,$"Text passt nicht · {where} · {text}");lines++;}  // ↳ Eine Zeile in 14 Punkten.
        // Hebt eine Freundschaft auf eine Stufe, als wäre sie heute erreicht worden, wie TaleTests.Level im Kern.
        void Level(int id,int level){  // ↳ Kürzt lange Spielzeiten ab.
            var book=V.S.Friends??=new();  // ↳ Freundschaftsbuch des Hofs.
            if(book.People.Find(f=>f.Id==id) is not {} f){f=new Friend{Id=id};book.People.Add(f);book.People.Sort((a,b)=>a.Id.CompareTo(b.Id));}  // ↳ Neuer Eintrag in fester Folge.
            f.Points=Math.Max(f.Points,Valley.FriendSteps[level]);f.Reached=Valley.FriendLevelOf(f.Points);f.Contact=V.F.Day;  // ↳ Punkte, Stufe und Kontakt heute.
        }  // ↳ Ende von Level
        // Stellt die Hoffigur ohne Auftrag neben die Person, wie FriendTests.Meet im Kern.
        void Beside(int id){  // ↳ Ersetzt den Fußweg, den FriendChecks prüft.
            var a=V.S.People[id];  // ↳ Die Person aus dem Dorf.
            V.Player.Jobs.Clear();V.Player.Road.Clear();V.Player.Next=null;V.Player.Alpha=0;V.Player.At=V.Indoors(a)?V.AddressOf(id).Door:a.At;  // ↳ Ohne Auftrag an Haustür oder Standfeld.
            Must(V.MeetBlock(id)=="","Begegnung mit "+a.Name);  // ↳ Danach gilt die Begegnung.
        }  // ↳ Ende von Beside
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);}  // ↳ Tageswechsel über den gewöhnlichen Weg.
        void Morning(){for(int i=0;i<600&&V.F.Minutes<600;i++)V.Advance(1/Valley.ClockRate);}  // ↳ Vormittag, alle Haushalte sind wach.

        // Breiten: Jeder Titel passt neben die Pfeile, jede Bitte mit ihrem längsten Stand und jede Ankündigung in eine Zeile,
        // jeder Kapiteltext in drei Zeilen. Die Namen stammen aus dem Spielstand wie im Fenster.
        for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
            string who=V.S.People[id].Name;  // ↳ Name im Fenster.
            foreach(var chapter in FriendCards.Card(id).Tales)foreach(var row in chapter){  // ↳ Jede Fassung jedes Kapitels.
                Fits($"Kapitel {row.Number}   ·   {row.Title}",Title,"Titel");  // ↳ Nummer und Titel.
                string text=V.TaleText(row.Text);texts++;  // ↳ Text mit eingesetzten Namen.
                Must(Ui.Rows(text,Span,14).Count<=3,$"Kapiteltext länger als drei Zeilen · {who} {row.Number} {row.Variant}");  // ↳ Wie Paragraph im Fenster.
                if(row.Ask=="")continue;  // ↳ Ohne Bitte keine weitere Zeile.
                string worst=row.Wish[0].StartsWith("kauf:",StringComparison.Ordinal)&&int.Parse(row.Wish[0][5..]) is var n?$"{n-1} von {n}":"erfüllt";  // ↳ Längster Stand der Bitte.
                Fits($"Bitte: {V.TaleText(row.Ask)}   ·   {worst}",Span,"Bitte");  // ↳ Bitte mit Stand.
            }  // ↳ Ende der Fassungen
            for(int n=1;n<=FriendTales.Chapters;n++){  // ↳ Jede Ankündigung des Stands.
                Fits($"Kapitel {n} erzählt {who} beim nächsten Plaudern.",Span,"Fällig");  // ↳ Heute erzählbar.
                Fits($"Kapitel {n} folgt ab {Valley.FriendNames[FriendTales.Stage(n)]}.",Span,"Stufe");  // ↳ Stufe fehlt.
                Fits($"Kapitel {n} folgt in {FriendTales.Gap-1} Tagen.",Span,"Abstand");  // ↳ Abstand fehlt.
            }  // ↳ Ende der Ankündigungen
            Must(Ui.Rows($"{who} erzählt beim Plaudern eine Geschichte in {FriendTales.Chapters} Kapiteln. Was du für den Hof entscheidest, verändert sie.",Span,14).Count<=3,"Erklärung vor dem ersten Kapitel · "+who);  // ↳ Wie im Fenster.
        }  // ↳ Ende der Haushalte
        Fits($"Alle {FriendTales.Chapters} Kapitel erzählt.",Span,"Ende");  // ↳ Nach dem letzten Kapitel.

        // Vor der ersten Stufe: Der Umschalter zeigt die Erklärung und die nötige Stufe, ohne Marke.
        Morning();var untouched=ValleyStore.Encode(V);  // ↳ Vormittag, Spielstand vor dem Ansehen.
        Ui.OpenFriend(2);yield return 0;yield return 0;  // ↳ Fenster bei Hanna.
        string flip="Freundschaft Geschichte";var hanna=V.S.People[2];  // ↳ Kennung des Umschalters und die Person.
        Must(Ui.HasAction(flip)&&(Ui.ModeOf(flip)&FaceMode.Attention)==0&&!Ui.FriendTaleOpen,"Umschalter ohne Marke");  // ↳ Noch nichts fällig.
        Hit(flip);yield return 0;yield return 0;  // ↳ Öffnet die Geschichte.
        Must(Ui.FriendTaleOpen&&Ui.FriendTaleShown is ({Told:0,Due:false,Next:"Kapitel 1 folgt ab Nachbarschaft."},0,""),$"Geschichte vor der ersten Stufe · {Ui.FriendTaleShown.Tale?.Next}");  // ↳ Erklärung und Stufe.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Flächen ohne Überlagerung, Beschriftung ungekürzt.
        Hit(flip);yield return 0;  // ↳ „Zurück“.
        Must(!Ui.FriendTaleOpen&&Ui.FriendNotesShown.Birthday!="","Zurück zu Geburtstag und Vorlieben");  // ↳ Die gewohnten Zeilen.
        Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Nachbarschaft: Das erste Kapitel ist fällig, der Umschalter trägt die Marke, Plaudern erzählt es und zeigt die Seite.
        Level(2,1);Beside(2);Ui.OpenFriend(2);yield return 0;yield return 0;  // ↳ Hanna steht bei der Hoffigur.
        Must((Ui.ModeOf(flip)&FaceMode.Attention)!=0&&V.TaleReady(2),"Marke am Umschalter bei fälligem Kapitel");  // ↳ Hinweis ohne die Seite zu öffnen.
        var first=V.FriendTale(2);decimal cash=V.F.Money;  // ↳ Stand und Kasse vor dem Gespräch.
        Must(first.Next==$"Kapitel 1 erzählt {hanna.Name} beim nächsten Plaudern.",first.Next);  // ↳ Ankündigung im Kern.
        Hit("Freundschaft plaudern");yield return 0;yield return 0;  // ↳ Plaudert nach der Kernregel.
        var told=Ui.FriendTaleShown;  // ↳ Gezeichneter Stand nach dem Gespräch.
        Must(Ui.FriendTaleOpen&&told is ({Told:1,Due:false},1,"")&&told.Tale!.Chapters[0].Text==V.Friendship(2).Line&&V.F.Money==cash&&  // ↳ Seite mit dem ersten Kapitel, ohne Kosten.
            Ui.FriendText.StartsWith($"{hanna.Name} erzählt Kapitel 1 von {FriendTales.Chapters}: ",StringComparison.Ordinal)&&(Ui.ModeOf(flip)&FaceMode.Attention)==0,  // ↳ Rückmeldung mit Titel, Marke weg.
            $"Erstes Kapitel im Fenster · {Ui.FriendText}");  // ↳ Nennt die Rückmeldung.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Seite mit Kapitel.

        // Drei Tage später: das zweite Kapitel mit der Bitte „Tomaten schenken“, zuerst offen, nach dem Geschenk erfüllt.
        for(int d=0;d<FriendTales.Gap;d++)Night();Morning();Beside(2);  // ↳ Abstand abgewartet, wieder bei Hanna.
        Ui.OpenFriend(2);yield return 0;  // ↳ Fenster zeigt wieder Stufe und Geschenk.
        Must(!Ui.FriendTaleOpen&&(Ui.ModeOf(flip)&FaceMode.Attention)!=0,"Neuer Tag beginnt bei Stufe und Geschenk, die Marke zeigt das Kapitel");  // ↳ Marke statt Seite.
        Hit("Freundschaft plaudern");yield return 0;yield return 0;  // ↳ Zweites Gespräch.
        string ask=$"Bitte: {V.FriendTale(2).Chapters[^1].Ask}";  // ↳ Bitte mit eingesetzten Namen.
        Must(Ui.FriendTaleShown is ({Told:2,Granted:false},2,var open)&&open==ask+"   ·   offen"&&ask=="Bitte: Tomaten schenken",$"Zweites Kapitel mit offener Bitte · {Ui.FriendTaleShown.Wish}");  // ↳ Bitte offen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Seite mit Bitte.
        Stock("tomato",1);yield return 0;  // ↳ Eine Tomate im Hoflager.
        for(int i=0;i<40&&Ui.FriendGiftShown?.Item!="tomato";i++){Hit("Nächstes Geschenk");yield return 0;}  // ↳ Blättert bis zur Tomate.
        Must(Ui.FriendGiftShown?.Item=="tomato"&&Ui.FriendTaleOpen,"Tomate gewählt, die Geschichte bleibt offen");  // ↳ Geschenkwahl unter der Geschichte.
        Hit("Freundschaft schenken");yield return 0;yield return 0;  // ↳ Schenkt die Tomate.
        Must(Ui.FriendTaleOpen&&Ui.FriendTaleShown is ({Granted:true},2,var done)&&done==ask+"   ·   erfüllt",$"Bitte nach dem Geschenk erfüllt · {Ui.FriendTaleShown.Wish}");  // ↳ Grün und erfüllt.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Seite mit erfüllter Bitte.

        // Blättern: zurück zum ersten Kapitel und wieder vor. Ansehen ändert den Hof nicht.
        var before=ValleyStore.Encode(V);  // ↳ Stand vor dem Blättern.
        Must(Ui.Locked("Nächstes Kapitel")&&!Ui.Locked("Voriges Kapitel"),"Beim neuesten Kapitel nur zurück");  // ↳ Pfeile nach Lage.
        Hit("Voriges Kapitel");yield return 0;  // ↳ Erstes Kapitel.
        Must(Ui.FriendTaleShown is (_,1,"")&&Ui.Locked("Voriges Kapitel")&&!Ui.Locked("Nächstes Kapitel"),"Erstes Kapitel ohne Bitte");  // ↳ Älteres Kapitel.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Älteres Kapitel.
        Hit("Nächstes Kapitel");yield return 0;  // ↳ Wieder das neueste.
        Must(Ui.FriendTaleShown.Page==2&&ValleyStore.Encode(V).SequenceEqual(before),"Blättern ändert den Hof nicht");  // ↳ Nur Ansicht.

        // Andere Person: Die Seite „Geschichte“ bleibt offen und zeigt deren Geschichte, zurück bei Hanna das neueste Kapitel.
        Hit("Voriges Kapitel");yield return 0;  // ↳ Blättert bei Hanna zurück.
        Hit("Freundschaft mit "+V.S.People[4].Name);yield return 0;  // ↳ Ida.
        Must(Ui.FriendTaleOpen&&Ui.FriendTaleShown is ({Told:0},0,"")&&Ui.FriendTaleShown.Tale!.Next=="Kapitel 1 folgt ab Nachbarschaft.","Ida ohne Kapitel");  // ↳ Eigene Geschichte.
        Hit("Freundschaft mit "+hanna.Name);yield return 0;  // ↳ Zurück zu Hanna.
        Must(Ui.FriendTaleShown.Page==2,"Hanna beim neuesten Kapitel");  // ↳ Beginnt beim neuesten.
        Hit(flip);yield return 0;  // ↳ „Zurück“.
        Must(!Ui.FriendTaleOpen&&Ui.FriendTaleShown.Tale==null,"Zurück zu Stufe und Vorlieben");  // ↳ Gewohnte Ansicht.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln in der Geschichte · "+string.Join(" | ",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde.
        GD.Print($"OK DORFGESCHICHTEN IM FENSTER · {texts} Kapiteltexte in höchstens drei Zeilen und {lines} Titel, Bitten und Ankündigungen in einer Zeile, "+  // ↳ Ergebnis.
            $"Marke am Umschalter bei fälligem Kapitel, Plaudern öffnet die Seite mit Kapitel 1, Kapitel 2 mit „{ask}“ offen und nach dem Geschenk erfüllt, "+  // ↳ Ablauf.
            $"Blättern mit ‹ und › ohne Änderung am Hof, {regions} Flächen ohne Überlagerung");  // ↳ Bedienregeln.
    }  // ↳ Ende von TaleChecks
}  // ↳ Ende von Main
