using Godot;  // ↳ Nutzt Suchfeld und Ausgabe von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Erinnerungen im Tal.
{  // ↳ Beginn von Main
    // Erinnerungen im Tal (BP-083.05). Geprüft werden auf einem neuen Hof mit Erinnerungen in allen drei Kreisen die
    // Hofpost nach der Nacht, die zu den Erinnerungen führt, der Umschalter im Reiter Stammkunden, die acht Karten aus dem
    // Kern, die Breite jeder Zeile für jede Art und Ware, die Nachrichten mit dem Filter Handel, die Hofsuche, die Haltung
    // bei den Freunden im Dorf, der Abschnitt unter „Lohn und Entwicklung“ im Personal, das Löschen unter Bloom
    // Intelligence → Gespräche für einen Haushalt und einen Betrieb, ein bestehender Hof ohne Dorfleben und die Regeln für
    // Bedienelemente. Ansehen ändert nichts.
    IEnumerable<int> MemoryChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Erinnerungen im Tal";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var v=Valley.NewFarm(263);v.F.Money=3000;Must(v.Engage("tomke",Contract.Vollzeit).Ok,"Einstellung");int day=v.F.Day;  // ↳ Neuer Hof mit Dorfleben und einer Angestellten.
        Remembrance Person(string circle,string who,params Recollection[] notes)=>new(){Circle=circle,Who=who,Notes=[..notes]};  // ↳ Wissen einer Person.
        v.S.Memory=new(){People=[  // ↳ Erinnerungen von heute, wirksam ab dem nächsten Morgen.
            Person(Valley.HomeCircle,"4",new Recollection(day,"abgesagt",-10){Ware="carrot"},new Recollection(day,"verdorben",-12){Ware="egg"},new Recollection(day,"verdorben",-12){Ware="tomato"}),  // ↳ Ida wird verärgert.
            Person(Valley.HomeCircle,"2",new Recollection(day,"premium",6){Ware="egg"}),  // ↳ Hanna freut sich.
            Person(Valley.FirmCircle,"mill",new Recollection(day,"ausfall",-16){Ware="pea"},new Recollection(day,"ausfall",-16){Ware="potato"}),  // ↳ Johann sperrt neue Verträge.
            Person(Valley.FirmCircle,"inn",new Recollection(day,"lieferung",6){Ware="tomato"}),  // ↳ Emil ist zufrieden.
            Person(Valley.CrewCircle,"tomke",new Recollection(day,"praemie",8),new Recollection(day,"ueberstunde",-4))]};  // ↳ Tomke erinnert sich an Prämie und Überstunden.
        LoadWorld(v);Open("");yield return 0;  // ↳ Hof im Spiel.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        Must(Act(V.Finish()),"Nacht");yield return 0;  // ↳ Ab dem Morgen wirksam, die Hofpost meldet Ida und Johann.
        var notes=V.Notices.Where(n=>n.Path=="memory").ToArray();  // ↳ Meldungen der Erinnerungen.
        Must(V.Attitude(4)<=Valley.MemoryAngry&&V.FirmAttitude("mill")<=Valley.FirmGrudge&&notes.Length==2&&notes.All(n=>n.Kind==BulletinKind.Market)&&  // ↳ Unter Handel und Fristen.
            notes.Any(n=>n.Text.StartsWith("Erinnerung · Ida ist verärgert über „",StringComparison.Ordinal)&&n.Text.EndsWith("und kauft ab morgen eine Portion weniger.",StringComparison.Ordinal))&&  // ↳ Haushalt mit Folge.
            notes.Any(n=>n.Text.EndsWith("vorerst keinen neuen Liefervertrag.",StringComparison.Ordinal)),"Hofpost nach der Nacht · "+string.Join(" | ",notes.Select(n=>n.Text)));  // ↳ Betrieb mit Folge.

        // Hofpost: „Ansehen“ öffnet die Hofchronik bei den Erinnerungen.
        Ui.ForgetAnnouncements();Ui.Present(notes[0]);Open("");yield return 0;yield return 0;  // ↳ Nur diese Meldung als Karte.
        Must(Ui.HasAction("Meldung ansehen"),"Karte der Hofpost");int regions=Ui.AuditPremium();  // ↳ Karte sichtbar.
        Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Folgt der Meldung.
        Must(Panel=="ledger"&&Ui.MemoryShown&&Ui.HasAction("Erinnerungen"),"Hofpost führt zu den Erinnerungen");  // ↳ Reiter Stammkunden mit Umschalter.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karten und Schalter ohne Überlagerung.
        // Karten: alles aus dem Kern, jede Zeile passt in ihre Spalte.
        var cards=Ui.MemoryCards();  // ↳ Acht Karten.
        Must(cards.Count==8&&cards[2] is {Name:"Ida",Known:true}&&cards[2].Attitude==V.Attitude(4)&&cards[2].Effect==V.MemoryEffect(4)&&cards[2].Effect.Contains("kauft eine Portion weniger",StringComparison.Ordinal)&&  // ↳ Ida verärgert.
            cards[0] is {Name:"Hanna",Known:true}&&cards[1] is {Known:false}&&cards[3] is {Known:false}&&  // ↳ Jonas und Leon ohne Erinnerung.
            cards.Skip(4).Single(c=>c.Name==Valley.Content.Buyers["mill"].Name) is {Known:true,Effect:var block}&&block==$"kein neuer Liefervertrag vor Tag {V.FirmOpenDay("mill")}","Karten aus dem Kern");  // ↳ Johann gesperrt bis zum genannten Tag.
        void Fits(float width,float room,string where,string text)=>Must(width<=room,$"Text passt nicht · {where} · {text} · {width:0} von {room:0} Pixeln");  // ↳ Nennt Ort, Text und Breite.
        int lines=0;  // ↳ Geprüfte Zeilen.
        foreach(var c in cards){Fits(Ui.TextWidth(c.Name,18,true),200,"Name",c.Name);Fits(Ui.TextWidth(c.Role,13),270,"Rolle",c.Role);lines+=2;}  // ↳ Name und Rolle.
        foreach(int a in new[]{-50,-30,-12,-4,0,4,12,30,50}){Fits(Ui.TextWidth(Valley.MoodWord(a),16,true),194,"Haltung",Valley.MoodWord(a));Fits(Ui.TextWidth($"Haltung {Hud.MemoryPoints(a)}",13),124,"Punkte",a.ToString());lines+=2;}  // ↳ Jedes Wort.
        foreach(var kind in MemoryCatalog.Kinds.Values)foreach(string? k in kind.Ware?Valley.Content.Goods.Keys.Cast<string?>():new string?[]{null}){  // ↳ Jede Art mit jeder Ware.
            string text=Ui.MemoryLineText(new(day,kind.Key,k,kind.Weight,kind.Weight,true,""));int room=kind.Circle==Valley.CrewCircle?370:Hud.MemoryTextWidth;  // ↳ Zeile und Spalte.
            Fits(Ui.TextWidth(text,Ui.MemorySize(text,room)),room,"Erinnerung",text);lines++;  // ↳ Höchstens 12 Punkte statt gekürzt.
        }  // ↳ Ende der Arten
        string longest=Valley.Content.Goods.Values.Select(g=>g.Name).MaxBy(n=>Ui.TextWidth(n,14))!;  // ↳ Breitester Warenname.
        foreach(string effect in new[]{$"Gebote −8 %   ·   {longest} −10 %   ·   nimmt kleine Fehler nicht übel",$"Gebote +8 %   ·   {longest} +10 %   ·   kauft eine Portion weniger",cards[2].Effect}){  // ↳ Längste Wirkung eines Haushalts.
            Must(Ui.Rows(effect,398,14,true).Count<=2,"Wirkung in zwei Zeilen · "+effect);lines++;}  // ↳ Darunter steht die Erinnerung.
        Fits(Ui.TextWidth("kein neuer Liefervertrag vor Tag 99999",14),398,"Betrieb","Sperre");Fits(Ui.TextWidth("Zufriedenheit −1 je Nacht   ·   lehnt weitere Überstunden ab",15),445,"Personal","Wirkung");lines+=2;  // ↳ Betrieb und Personal.
        Must(Ui.Rows(Hud.MemoryNote,894,15,true).Count<=2,"Hinweis unter den Karten");  // ↳ Zwei Zeilen bis zum Rand.
        // Umschalter: zurück zur Treue und wieder zu den Erinnerungen.
        Hit("Erinnerungen");yield return 0;Must(Panel=="ledger"&&!Ui.MemoryShown&&Ui.ChronicleView.Tab==3,"Zurück zur Treue");regions+=Ui.AuditPremium();  // ↳ Stammkunden wie bisher.
        Hit("Erinnerungen");yield return 0;Must(Ui.MemoryShown,"Wieder bei den Erinnerungen");  // ↳ Derselbe Schalter.
        Hit("Chronik");yield return 0;Hit("Stammkunden");yield return 0;Must(!Ui.MemoryShown,"Reiterwechsel beginnt mit der Treue");  // ↳ Der Reiter beginnt wie bisher.
        // Nachrichten mit dem Filter Handel.
        Open("inbox");yield return 0;Choose("notice",5);yield return 0;  // ↳ Handel und Fristen.
        Must(Ui.HasAction("Zur Hofchronik"),"Verweis in den Nachrichten");regions+=Ui.AuditPremium();  // ↳ Verweis neben dem Text.
        Hit("Zur Hofchronik");yield return 0;Must(Panel=="ledger"&&Ui.MemoryShown,"Nachrichten führen zu den Erinnerungen");  // ↳ Gleiches Ziel wie die Hofpost.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand nach dem Lesen der Meldungen, das Ansehen danach ändert nichts.
        // Hofsuche.
        Open("find");yield return 0;var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Gedächtnis";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Erinnerungen im Tal");yield return 0;Must(Panel=="ledger"&&Ui.MemoryShown,"Hofsuche führt zu den Erinnerungen");  // ↳ Gleiches Ziel.
        // Freunde im Dorf: die Haltung rechts in der Stufenzeile.
        Open("friends");yield return 0;Hit("Freundschaft mit Ida");yield return 0;regions+=Ui.AuditPremium();  // ↳ Freundschaft mit Ida.
        foreach(string stage in Valley.FriendNames)foreach(int a in new[]{-50,-12,12,50})  // ↳ Jede Stufe mit langen Worten.
            Fits(Ui.TextWidth(stage,24,true)+16+Ui.TextWidth(Valley.MoodWord(a),15),347,"Stufenzeile",stage);  // ↳ Stufe links, Haltungswort rechts.
        // Personal: Abschnitt unter „Lohn und Entwicklung“.
        Ui.OpenStaff(0,"tomke");yield return 0;Hit("Team Lohn und Entwicklung");yield return 0;  // ↳ Entwicklung der Angestellten.
        Must(V.CrewRemembers("tomke")&&Valley.MoodWord(V.CrewAttitude("tomke"))!=""&&V.CrewEffect("tomke")!="",$"Tomke erinnert sich · {V.CrewEffect("tomke")}");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Haltung und Wirkung.
        Fits(Ui.TextWidth(V.CrewEffect("tomke"),15),445,"Personal",V.CrewEffect("tomke"));  // ↳ Tatsächliche Wirkung.
        Open("");yield return 0;Must(ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen verändert nichts.

        // Löschen unter Bloom Intelligence → Gespräche: Ida ohne Gesprächsbeleg, dann Johann.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;  // ↳ Wie im Spielmenü.
        Choose("memory.actor",2);yield return 0;  // ↳ Ida.
        Must(V.Experience(4)==null&&Ui.HasAction("Gespräche vergessen"),"Löschen ohne Gesprächsbeleg");regions+=Ui.AuditPremium();  // ↳ Der Knopf erscheint schon mit Erinnerungen.
        Hit("Gespräche vergessen");yield return 0;Must(V.Remembers(4),"Erster Klick löscht nichts");Hit("Endgültig vergessen");yield return 0;  // ↳ Zwei Schritte.
        Must(!V.Remembers(4)&&V.Remembers(2)&&Note.StartsWith("Gespräche und Erinnerungen dieses Haushalts vergessen.",StringComparison.Ordinal),"Ida vergisst allein · "+Note);  // ↳ Hanna erinnert sich weiter.
        Choose("memory.actor",4+Array.IndexOf(Valley.Content.Buyers.Keys.Order(StringComparer.Ordinal).ToArray(),"mill"));yield return 0;  // ↳ Johann.
        Must(Ui.HasAction("Betrieb vergessen"),"Betrieb mit Erinnerungen");Hit("Betrieb vergessen");yield return 0;Hit("Betrieb endgültig vergessen");yield return 0;  // ↳ Zwei Schritte.
        Must(!V.FirmRemembers("mill")&&V.FirmRemembers("inn")&&V.DealQuote(Valley.Content.Buyers["mill"].Wants[0],new(1,7){Start=1},quantity:1,buyer:"mill").Block.Contains("schließt nach",StringComparison.Ordinal)==false,  // ↳ Sperre endet.
            "Johann vergisst allein");  // ↳ Emil erinnert sich weiter.
        Open("");yield return 0;  // ↳ Schließt das Menü.

        // Ein bestehender Hof ohne Dorfleben: kein Umschalter, kein Treffer.
        LoadWorld(Valley.Create(263));Open("");yield return 0;Ui.OpenMemory();yield return 0;  // ↳ Probenhof wie bisher.
        Must(Panel=="ledger"&&!Ui.MemoryShown&&!Ui.HasAction("Erinnerungen")&&Ui.ChronicleView.Tab==3,"Bestehender Hof zeigt die Treue");regions+=Ui.AuditPremium();  // ↳ Wie bisher.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK ERINNERUNGEN FENSTER · Hofpost nach der Nacht für Ida und Johann führt zu den Erinnerungen, ebenso Nachrichten und Hofsuche · acht Karten aus dem Kern, {lines} Zeilen für alle Arten und Waren passen · "+  // ↳ Ergebnis in einer Zeile.
            $"Umschalter im Reiter Stammkunden, Haltung bei den Freunden, Abschnitt im Personal · Löschen je Haushalt und Betrieb unter Gespräche · bestehender Hof ohne Umschalter · {regions} Bedienflächen ohne Überlagerung");  // ↳ Zweiter Teil.
    }  // ↳ Ende von MemoryChecks
}  // ↳ Ende von Main
