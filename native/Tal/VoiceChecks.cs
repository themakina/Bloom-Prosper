using Godot;  // ↳ Nutzt Tasten und Szenenbaum von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Stimmen der Kundschaft.
{  // ↳ Beginn von Main
    // Stimmen der Kundschaft im Client (BP-066.13). Geprüft werden die festen Zeilen aller Sätze an Karte, Haustür und
    // Dorfhandel, die Sätze an den Kundengeboten ohne Vorgabe, über jeder Zahlungsbereitschaft und zum Marktwert wie im Kern, der Satz
    // an der Haustür im Haushaltsbuch, die Zusage mit dem Satz der Karte in der Meldung, der Reiter „Stimmen zum Preis“
    // im Dorfhandel mit Wochenblick vor und nach dem Laden, die Hofsuche als Einstieg, große Schrift und die Regeln für
    // Bedienelemente. Ansehen ändert den Spielstand nicht. Hof und Ware sind dieselben wie in der Kernprobe CustomerVoiceTests.
    IEnumerable<int> VoiceChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Stimmen der Kundschaft";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.NewFarm(263));Open("");yield return 0;  // ↳ Neuer Hof wie in der Kernprobe.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        void Fits(string text,int size,float width,string where)=>Must(Ui.SkyWidth(text,size)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Misst in der Schrift des Fensters.
        void Put(string k,int n){for(int i=0;i<n;i++){(V.F.Free(true)>0?V.F.Bag:V.F.House)[k][1]++;V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}}  // ↳ Je Stück eine Charge der Güte A, wie FarmFixtures.Stock.
        void Price(string text){var field=Ui.Widget<LineEdit>("bids.price");field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Preisfeld der Kundengebote.
        void Type(string id,string value){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);}  // ↳ Tippt in ein Suchfeld.
        string Rows()=>string.Join("|",Ui.VoiceRows);  // ↳ Die Zeilen des Wochenblicks als Vergleichswert.

        // Feste Zeilen: jeder Satz passt an die Karte, an die Haustür und in den Dorfhandel, auch mit dem breitesten Namen.
        string name=V.Buyers.Select(b=>b.Name).OrderByDescending(n=>Ui.SkyWidth(n,15)).First();  // ↳ Breitester Name der vier Haushalte.
        foreach(var line in VoiceTable.All){  // ↳ Alle Sätze der Tabelle.
            Fits($"„{line.Text}“",16,532,"Karte");Fits($"{name}: „{line.Text}“",15,582,"Haustür");  // ↳ Karte des Haushalts und Preisaufschlüsselung.
            Fits($"Tag 999 · {name}: „{line.Text}“",15,516,"Dorfhandel");  // ↳ Zeile im Wochenblick mit dreistelligem Tag.
        }  // ↳ Ende der Sätze
        foreach(var group in VoiceTable.Groups)Fits(group,14,86,"Spalte");Fits("Vorige Woche",16,150,"Zeile");  // ↳ Kopf und Zeilen des Wochenblicks.

        // Hof mit Stand, drei Tomaten und zwei Eiern wie in der Kernprobe, dann die Kundengebote ohne Vorgabe.
        V.F.Money+=400;Must(V.Build("stand",new(-4,4)).Ok,"Hofstand");  // ↳ Eigener Hofstand an derselben Stelle wie in der Kernprobe.
        int stand=V.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;Put("tomato",3);Put("egg",2);  // ↳ Ware ohne Buchung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Geladener Hof.
        Open("shop");yield return 0;Hit("Charge tomato 1");yield return 0;yield return 0;  // ↳ Wählt die Tomaten im Handel.
        Ui.Widget<HSlider>("quantity").Value=1;yield return 0;yield return 0;  // ↳ Ein Stück wie in der Kernprobe.
        Hit("Kundengebote");yield return 0;yield return 0;  // ↳ Öffnet den Preisvergleich am Hofstand.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        bool Heard(decimal ask)=>V.StandVoices(stand,"tomato",1,Amount,ask) is {Count:>0} all&&all.Count==Ui.StandHeard.Count&&  // ↳ Jede Karte mit Satz.
            all.All(x=>Ui.StandHeard.GetValueOrDefault(x.Household)==x);  // ↳ Dieselbe Stimme wie im Kern.
        Must(Amount==1&&Heard(0),"Sätze ohne Vorgabe wie im Kern · "+string.Join(" | ",Ui.StandHeard.Values.Select(x=>x.Mood+" "+x.Text)));  // ↳ Satz zum eigenen Gebot je Haushalt.
        var bids=V.Bids(stand,"tomato",1,1,0);  // ↳ Gebote ohne Vorgabe.
        Must(bids.Where(b=>b.Accepts).All(b=>Ui.StandHeard[b.Person].Group<=1),"Kauf zum eigenen Gebot klingt nie zu teuer");  // ↳ Zufrieden oder knapp.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karten mit Satz ohne Überlagerung.
        // Über jeder Zahlungsbereitschaft: kein Satz klingt zufrieden.
        decimal top=bids.Max(b=>b.Limit)+1;Price(Euro.Show(top).Replace(" €","",StringComparison.Ordinal));yield return 0;yield return 0;  // ↳ Ein Euro über dem höchsten Gebot.
        Must(Heard(top)&&Ui.StandHeard.Values.All(x=>x.Group>=2),$"Über der Zahlungsbereitschaft · {Euro.Show(top)} · "+string.Join(" | ",Ui.StandHeard.Values.Select(x=>x.Mood)));  // ↳ Zu teuer oder ohne Bedarf.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Dieselben Karten mit anderen Sätzen.
        // Zum Marktwert: wer kauft, findet den Preis günstig. Der Satz gilt dem gesetzten Preis, nicht dem eigenen Gebot des Haushalts.
        decimal worth=V.Game.Value("tomato",1,1);Price(Euro.Show(worth).Replace(" €","",StringComparison.Ordinal));yield return 0;yield return 0;  // ↳ Preis genau zum Marktwert der Ladung.
        var buying=V.Bids(stand,"tomato",1,1,worth).Where(b=>b.Accepts).Select(b=>b.Person).ToArray();  // ↳ Haushalte, die zu diesem Preis kaufen.
        Must(Heard(worth)&&buying.Length>0&&buying.All(id=>Ui.StandHeard[id].Mood=="guenstig"),$"Zum Marktwert günstig · {Euro.Show(worth)} · "+string.Join(" | ",Ui.StandHeard.Values.Select(x=>x.Mood)));  // ↳ Dieselbe Schwelle wie im Gedächtnis.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Karten mit günstigen Sätzen.
        int previous=Desk.Text;Desk.Text=120;yield return 0;yield return 0;  // ↳ Große Schrift an denselben Karten.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Desk.Text=previous;  // ↳ Kein Text über Text und keine Zeile in einer Fläche.
        Price("");yield return 0;yield return 0;  // ↳ Zurück zu den Einzelgeboten.
        Must(Heard(0)&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Ansehen der Karten ändert nichts");  // ↳ Keine Buchung, kein Gedächtnis, kein Stimmenbuch.

        // Haustür: der Name auf der Karte führt ins Haushaltsbuch, die Preisaufschlüsselung trägt den Satz des Haushalts.
        const int person=2;Hit("Gebotsbuch "+person);yield return 0;yield return 0;  // ↳ Haushaltsbuch der Gastwirtschaft.
        var demand=V.VillageDemand().Select(g=>g.K).Where(k=>Ui.HasAction("Preis "+k)).ToArray();  // ↳ Waren mit Preisaufschlüsselung.
        Must(demand.Length>0,"Nachfrage im Haushaltsbuch");  // ↳ Mindestens eine Ware.
        string ware=demand.Contains("egg")?"egg":demand[0];Hit("Preis "+ware);yield return 0;yield return 0;  // ↳ Eier sind Lieblingsware der Gastwirtschaft.
        var door=V.DoorVoice(person,ware,Ui.DoorChoice==0?null:V.FindLot(Ui.DoorChoice));  // ↳ Stimme des Kerns zur gezeigten Charge.
        Must(Ui.PriceView.Good==ware&&Ui.DoorWish==""&&door!=null&&Ui.DoorHeard==door,$"Satz an der Haustür · {ware} · {Ui.DoorHeard?.Text} / {door?.Text}");  // ↳ Derselbe Satz wie im Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Zeile unter der Aufschlüsselung ohne Überlagerung.
        Hit("Zurück zur Nachfrage");yield return 0;  // ↳ Rückweg im Haushaltsbuch.
        Must(untouched.SequenceEqual(ValleyStore.Encode(V)),"Ansehen der Haustür ändert nichts");  // ↳ Weiterhin ohne Wirkung.

        // Zusage: die Meldung trägt den Satz der Karte, das Stimmenbuch merkt genau diese Stimme.
        Open("shop");yield return 0;Hit("Charge tomato 1");yield return 0;yield return 0;  // ↳ Wieder im Handel.
        Ui.Widget<HSlider>("quantity").Value=1;yield return 0;yield return 0;Hit("Kundengebote");yield return 0;yield return 0;  // ↳ Ein Stück, Einzelgebote.
        int buyer=V.CompareStand(stand,"tomato",1,1,false,0).Deals.Where(d=>d.Value!=null).OrderByDescending(d=>d.Value!.Price).ThenBy(d=>d.Value!.Minutes).First().Key;  // ↳ Bestes Angebot wie unter „Bestes Angebot“.
        var said=Ui.StandHeard[buyer];Hit("Zusage "+buyer);yield return 0;  // ↳ Satz auf der Karte vor der Zusage.
        Must(!NoteFailed&&Note.EndsWith($"   „{said.Text}“",StringComparison.Ordinal),"Meldung der Zusage mit dem Satz der Karte · "+Note);  // ↳ Derselbe Satz.
        Must(V.S.Voices?.Notes is [{} note]&&note==new VoiceNote(V.F.Day,buyer,"tomato","stand",said.Mood,said.Cause),"Stimmenbuch nach der Zusage");  // ↳ Genau diese Stimme.
        Drain();Open("");yield return 0;  // ↳ Übergabe am Stand.

        // Dorfhandel: die Hofsuche führt zum Reiter „Stimmen zum Preis“, der Wochenblick zeigt die Stimme mit Tag und Name.
        Open("find");yield return 0;Type("global","Kundenstimmen");yield return 0;  // ↳ Hofsuche mit einem Wort der Spielerinnen.
        Hit("Treffer Stimmen der Kundschaft");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="village"&&Ui.VoiceView,"Hofsuche führt zu den Stimmen");  // ↳ Dorfhandel mit dem Reiter.
        Ui.ChartGood("tomato");yield return 0;yield return 0;  // ↳ Preisverlauf und Stimmen der Tomaten.
        var week=V.VoicesOf("tomato");string expected=$"Tag {V.F.Day} · {V.S.People[buyer].Name}: „{said.Text}“";  // ↳ Wochenblick des Kerns und erwartete Zeile.
        Must(Ui.VoiceShown is {} shown&&shown.Now.SequenceEqual(week.Now)&&shown.Before.SequenceEqual(week.Before)&&week.Now[said.Group]==1&&week.Now.Sum()==1&&  // ↳ Eine Stimme in dieser Woche.
            Rows()==expected,"Wochenblick im Dorfhandel · "+Rows());  // ↳ Zeile mit Tag, Name und Satz.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Reiter und Tabelle ohne Überlagerung.
        Desk.Text=120;yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();Desk.Text=previous;  // ↳ Große Schrift im Wochenblick.
        Hit("Dorf Meldungen");yield return 0;Must(!Ui.VoiceView,"Reiter Aus dem Dorf");  // ↳ Zurück zu den Meldungen aus dem Dorf.
        Hit("Dorf Stimmen");yield return 0;Must(Ui.VoiceView&&Rows()==expected,"Reiter Stimmen zum Preis");  // ↳ Wieder der Wochenblick.
        Ui.ChartGood("egg");yield return 0;yield return 0;Must(Ui.VoiceShown is {Empty:true}&&Ui.VoiceRows.Count==0,"Eier ohne Stimme");  // ↳ Der Blick gilt je Ware.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Leere Ansicht mit Hinweis.
        // Nach dem Laden dieselbe Zeile, ein neuer Besuch beginnt mit den Meldungen aus dem Dorf.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Ui.OpenVoices("tomato");yield return 0;yield return 0;  // ↳ Geladener Hof, Stimmen der Tomaten.
        Must(Panel=="village"&&Ui.VoiceView&&Rows()==expected,"Wochenblick nach dem Laden · "+Rows());  // ↳ Derselbe Satz nach dem Laden.
        Open("village");yield return 0;Must(!Ui.VoiceView,"Neuer Besuch beginnt mit den Meldungen");  // ↳ Jeder Besuch beginnt wie bisher.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK KUNDENSTIMMEN IM CLIENT · {VoiceTable.All.Count} Sätze passen an Karte, Haustür und Dorfhandel · Karten ohne Vorgabe, über der Zahlungsbereitschaft und zum Marktwert wie im Kern, "+  // ↳ Meldet das Ergebnis.
            $"Haustür bei {Valley.Content.Goods[ware].Name} „{door!.Text}“ · Zusage mit „{said.Text}“ in Meldung und Stimmenbuch · Hofsuche, Reiter und Wochenblick vor und nach dem Laden · große Schrift · Ansehen ohne Wirkung · {regions} Bedienflächen ohne Überlagerung");  // ↳ Zählt die Prüfungen.
    }  // ↳ Ende von VoiceChecks
}  // ↳ Ende von Main
