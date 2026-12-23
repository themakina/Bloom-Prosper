using Godot;  // ↳ Ausgabe der Marker
using Bloom;  // ↳ Ergebnisse, Chargen und Zutaten des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-094.21 · Mitbewerber und Sonderpreise der Dorfschau im Client. Die Probe spielt auf einem Hof mit siebentägigen
// Jahreszeiten bis zum Vorabend der Frühjahrsschau, liest die Karte zum Sonderpreis in der Hofpost, öffnet am Schautag
// über Hofbuch, Hofchronik und Dorfschau die Unterseite „Mitbewerber“ vor und nach der Einreichung in der Preisklasse,
// prüft Rückmeldung, Meldung, eine andere Klasse, Speichern und Laden und dass Lesen nichts bucht. Dazu misst sie jede
// mögliche Zeile der Unterseite und jede mögliche Karte im Fenster „Meldung“. Kurzlauf: --tal-mitbewerber.
public partial class Main  // ↳ Ergänzt die Bedienprobe
{  // ↳ Beginn von Main
    public IEnumerable<int> EntrantChecks(){  // ↳ Probe der Mitbewerber auf der Schauseite
        phase="Mitbewerber";  // ↳ Name des Abschnitts in den Meldungen
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost
        Bulletin[] Notes(string head)=>News.Where(n=>n.Kind==BulletinKind.Honour&&n.Day==V.F.Day&&n.Text.StartsWith(head,StringComparison.Ordinal)).ToArray();  // ↳ Heutige Ehrenmeldungen
        var farm=Valley.Create(263);farm.F.Options.Length=7;LoadWorld(farm);Open("");yield return 0;  // ↳ Hof mit siebentägigen Jahreszeiten wie in der Schauprobe
        while(V.F.Day<6)Night();  // ↳ Bis zum Vorabend der Frühjahrsschau
        var prize=V.ShowPrizeOn(7)!;var cls=ShowBook.Class(prize.Class)!;  // ↳ Sonderpreis der ersten Schau
        var eve=Notes("Dorfschau · Sonderpreis ").SingleOrDefault();  // ↳ Karte am Vorabend
        Must(eve!=null&&eve.Text.StartsWith($"Dorfschau · {prize.Title} · Morgen vergibt die Jury ihn {prize.Aim} in der Klasse {cls.Name}.",StringComparison.Ordinal)&&  // ↳ Stifter, Ziel und Klasse
            eve.Text.EndsWith(prize.Reason,StringComparison.Ordinal)&&Ui.NoteFits(eve.Text),"Karte am Vorabend · "+eve?.Text);  // ↳ Mit Anlass, ganz im Fenster „Meldung“
        // Jede mögliche Karte am Vorabend und die längste mögliche Meldung zur Wertung passen in das Fenster „Meldung“.
        int cards=0;  // ↳ Gemessene Karten
        foreach(var p in EntrantBook.Prizes){Must(Ui.NoteFits($"Dorfschau · {p.Title} · Morgen vergibt die Jury ihn {p.Aim} in der Klasse {ShowBook.Class(p.Class)!.Name}. {p.Need} {p.Reason}"),"Vorabend zu lang · "+p.Reason);cards++;}  // ↳ Alle 40 Preise
        string longGood=Valley.Content.Goods.Values.Select(g=>g.Name).MaxBy(n=>Ui.TextWidth(n,22))!,longClass=ShowBook.Classes.Select(c=>c.Name).MaxBy(n=>Ui.TextWidth(n,22))!;  // ↳ Breiteste Ware und Klasse
        string longName=EntrantBook.Entrants.Select(e=>e.Name).MaxBy(n=>Ui.TextWidth(n,22))!,longPrize=EntrantBook.Prizes.Select(p=>$"{p.Title} {p.Aim}").MaxBy(n=>Ui.TextWidth(n,22))!;  // ↳ Breitester Name und Preis
        string worst=$"Dorfschau · Teilnahme mit {longGood} · 100 von 100 Punkten in der Klasse {longClass}. Güte Premium (55) · Frische 100 % (30) · Saisonware (10) · Hofsorte {new string('W',24)} (5)."+  // ↳ Längste Wertung
            $" Platz 4 von 5. Die Klasse gewinnt {longName} ({longGood}, 100 Punkte). Den {longPrize} gewinnt {longName} ({longGood}, Frische 100 %).";  // ↳ Mit längstem Platz und Preis
        Must(Ui.NoteFits(worst),"Längste Meldung zur Wertung passt nicht");cards++;  // ↳ Elf Zeilen reichen
        Night();  // ↳ Schautag
        Must(V.ShowToday&&Notes("Dorfschau · Sonderpreis ").Length==0&&V.PrizeOutcome(7)==null,"Am Schautag keine zweite Karte, Vergabe offen");  // ↳ Erst nach der Einreichung
        var other=ShowBook.Classes.First(c=>c.Key!=cls.Key&&c.Items.Any(k=>ShowBook.InSeason(k,0)&&!EntrantBook.Nameable(k)));  // ↳ Eine zweite Klasse mit Saisonware
        foreach(var (c,grade) in new[]{(cls,2),(other,1)}){  // ↳ Je Klasse ein frisches Stück aus Saisonware
            string k=c.Items.First(i=>ShowBook.InSeason(i,0)&&!EntrantBook.Nameable(i));int id=V.F.Next++;var good=Valley.Content.Goods[k];  // ↳ Ware, Nummer und Eintrag im Katalog
            List<Ingredient>? inputs=Valley.Content.Recipe(k)?Enumerable.Range(0,good.Count).Select(_=>new Ingredient(id-1,1,good.Input,grade,1,V.F.Day,null)).ToList():null;  // ↳ Ein Glas trägt seine Zutaten
            V.F.Bag[k][grade]++;V.S.Lots.Add(new Lot(id,k,grade,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1){Source=1,Inputs=inputs});  // ↳ Bestand mit lückenloser Herkunft
        }  // ↳ Ende des Lagers
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;Hit("Schauklasse "+cls.Key);yield return 0;  // ↳ Der Weg des Spielers zur Preisklasse
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4&&Ui.HasAction("Mitbewerber"),"Weg zu den Mitbewerbern");Ui.AuditPremium();  // ↳ Verweis neben dem Klassennamen
        var before=ValleyStore.Encode(V);int draws=V.F.World.Draws;  // ↳ Spielstand und Zufallszüge vorher
        Hit("Mitbewerber");yield return 0;  // ↳ Unterseite öffnen
        var field=V.ShowField(7,cls.Key);  // ↳ Feld der Preisklasse
        Must(Ui.HasAction("Zurück zur Klasse")&&Ui.FieldView.Rows.Length==field.Count&&field.Count>=2&&  // ↳ Je Person eine Zeile
            Ui.FieldView.Rows.Zip(field).All(x=>x.First==$"{x.Second.Who!.Name} {x.Second.Who.From} · bringt {Valley.Content.Goods[x.Second.Item].Name}")&&  // ↳ Name, Herkunft und Ware, noch ohne Punkte
            Ui.FieldView.Prize=="Vergabe nach deiner Einreichung in dieser Klasse.","Unterseite vor der Einreichung · "+string.Join(" | ",Ui.FieldView.Rows));  // ↳ Preis noch offen
        Ui.AuditPremium();  // ↳ Keine Überlagerung auf der Unterseite
        Must(before.SequenceEqual(ValleyStore.Encode(V))&&V.F.World.Draws==draws,"Lesen der Mitbewerber ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
        Hit("Zurück zur Klasse");yield return 0;  // ↳ Zurück zur Wertung
        Must(!Ui.HasAction("Zurück zur Klasse")&&Ui.HasAction("Mitbewerber"),"Rückweg zur Klasse");  // ↳ Wieder die Empfehlung
        var best=V.ShowCandidates(cls.Key)[0];  // ↳ Das empfohlene Stück
        Ui.ForgetAnnouncements();Hit("Einreichen "+best.Lot.K);yield return 0;yield return 0;  // ↳ Einreichen über die Seite
        var entry=V.EnteredToday(cls.Key)!;var place=V.ShowPlaceOf(entry);var won=V.PrizeOutcome(7)!;  // ↳ Eintrag, Platz und Vergabe
        Must(Note.Contains($"   ·   {V.ShowScoreOf(entry).Total} Punkte",StringComparison.Ordinal)&&!Note.Contains("Platz",StringComparison.Ordinal),"Rückmeldung wie bisher · "+Note);  // ↳ Den Platz nennt die Hofpost, die Zeile im Tagebuch behält ihre Schrift
        var note=Notes("Dorfschau · ").Single(n=>n.Text.Contains(" in der Klasse "+cls.Name+".",StringComparison.Ordinal));  // ↳ Meldung der Preisklasse
        Must(note.Text.EndsWith(" "+Valley.PlaceText(place)+" "+Valley.PrizeText(won),StringComparison.Ordinal)&&Ui.NoteFits(note.Text),"Meldung ohne Platz oder Preis · "+note.Text);  // ↳ Platz und Sonderpreis hinter der Wertung
        Hit("Mitbewerber");yield return 0;  // ↳ Unterseite nach der Einreichung
        string expected=won.Winner switch{null=>"Diesmal nicht vergeben",{Farm:true}=>"Gewonnen von deinem Hof",{} w=>$"Gewonnen von {w.Who!.Name}   ·   {Valley.PrizeValue(prize.Rule,w)}"};  // ↳ Vergabe wie im Kern
        Must(Ui.FieldView.Rows.Length==field.Count+1&&Ui.FieldView.Rows[place.Place-1].StartsWith($"{place.Place}.   Dein Hof · ",StringComparison.Ordinal)&&  // ↳ Der Hof auf seinem Platz
            Ui.FieldView.Rows.Count(r=>r.Contains("Dein Hof",StringComparison.Ordinal))==1&&Ui.FieldView.Prize==expected,"Unterseite nach der Einreichung · "+string.Join(" | ",Ui.FieldView.Rows)+" · "+Ui.FieldView.Prize);  // ↳ Mit Vergabe
        Ui.AuditPremium();  // ↳ Keine Überlagerung mit Punkten und Vergabe
        Hit("Schauklasse "+other.Key);yield return 0;  // ↳ Andere Klasse auf derselben Unterseite
        Must(Ui.FieldView.Rows.Length==V.ShowField(7,other.Key).Count&&Ui.FieldView.Prize==$"Gilt in dieser Schau für {cls.Name}.","Andere Klasse nennt die Preisklasse · "+Ui.FieldView.Prize);  // ↳ Der Preis gilt in einer Klasse
        Ui.AuditPremium();  // ↳ Auch ohne Einreichung in dieser Klasse
        string[] shown=Ui.FieldView.Rows;var saved=ValleyStore.Encode(V);  // ↳ Für den Vergleich nach dem Laden
        LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Speichern und Laden
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;Hit("Schauklasse "+other.Key);yield return 0;Hit("Mitbewerber");yield return 0;  // ↳ Derselbe Weg
        Must(Ui.FieldView.Rows.SequenceEqual(shown),"Mitbewerber nach dem Laden anders");  // ↳ Fest je Hof, Tag und Klasse
        Open("");  // ↳ Fenster schließen
        // Jede mögliche Zeile der Unterseite passt in ihre Breite: Name und Herkunft fett, Ware mit Punkten und Medaille, Ziel
        // mit Klasse, Bedingung und Vergabe in einer Zeile, der Anlass in zwei. Der Klassenname passt neben den Verweis.
        int lines=0;  // ↳ Gemessene Zeilen
        void Fits(bool ok,string what){Must(ok,"Zu breit · "+what);lines++;}  // ↳ Zählt jede gemessene Zeile
        foreach(var e in EntrantBook.Entrants){  // ↳ Jede Person
            Fits(Ui.TextWidth($"5.   {e.Name} {e.From}",16,true)<=Hud.PrizeWidth,e.Name);  // ↳ Platz, Name und Herkunft
            foreach(var rule in EntrantBook.Aims.Keys)Fits(Ui.TextWidth($"Gewonnen von {e.Name}   ·   {Valley.PrizeValue(rule,new(e,e.Goods[0],new(2,100,true,true)))}",15)<=Hud.PrizeWidth,e.Name+" "+rule);  // ↳ Vergabe an diese Person
        }  // ↳ Ende der Leute
        foreach(var c in ShowBook.Classes){  // ↳ Jede Klasse
            Fits(Ui.TextWidth(c.Name,19,true)<=300&&Ui.TextWidth($"Gilt in dieser Schau für {c.Name}.",15)<=Hud.PrizeWidth,c.Name);  // ↳ Klassenname neben dem Verweis und Hinweis
            foreach(var k in c.Items)Fits(Ui.TextWidth($"{Valley.Content.Goods[k].Name}   ·   100 Punkte   ·   Teilnahme",14)<=Hud.PrizeWidth&&Ui.TextWidth($"Platz 5 von 5   ·   {Valley.Content.Goods[k].Name}   ·   100 Punkte",14)<=408,k);  // ↳ Zeile unter dem Namen und Karte links
        }  // ↳ Ende der Klassen
        foreach(var p in EntrantBook.Prizes){  // ↳ Jeder Preis
            Fits(Ui.TextWidth(p.Title,17,true)<=Hud.PrizeWidth&&Ui.TextWidth($"{char.ToUpperInvariant(p.Aim[0])}{p.Aim[1..]}   ·   {ShowBook.Class(p.Class)!.Name}",Hud.PrizeSize)<=Hud.PrizeWidth&&  // ↳ Stifter, Ziel und Klasse
                Ui.TextWidth(p.Need,Hud.PrizeSize)<=Hud.PrizeWidth&&Ui.Rows(p.Reason,Hud.PrizeWidth,Hud.PrizeSize).Count<=2,p.Reason);  // ↳ Bedingung und Anlass
        }  // ↳ Ende der Preise
        Fits(new[]{"Diesmal nicht vergeben","Gewonnen von deinem Hof","Vergabe nach deiner Einreichung in dieser Klasse."}.All(s=>Ui.TextWidth(s,15)<=Hud.PrizeWidth),"feste Sätze");  // ↳ Die übrigen Vergaben
        GD.Print($"OK MITBEWERBER 3D · Karte am Vorabend „{eve!.Text}“, Unterseite vor und nach der Einreichung in {cls.Name} mit {field.Count} Leuten, Platz {place.Place} von {place.Field}, "+  // ↳ Marker für das Register
            $"Vergabe „{expected}“, andere Klasse nennt die Preisklasse, Lesen ohne Buchung und Zufallszug, nach dem Laden gleich, {cards} Karten im Fenster „Meldung“ und {lines} Zeilen der Unterseite gemessen");  // ↳ Mit Belegen aus dem Lauf
    }  // ↳ Ende der Probe der Mitbewerber
}  // ↳ Ende von Main
