using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> MindChecks(){  // ↳ Definiert MindChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        if(RequestedFormat() is {} requested)foreach(int frame in UseFormat(requested))yield return frame;  // ↳ Prüft die Gebotsansicht auf Wunsch auch in der kleinsten vorgesehenen Fenstergröße.
        phase="Bloom Intelligence";  // ↳ Setzt phase auf "Bloom Intelligence"
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Ruft Open mit "" auf
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        V.F.Bag["apple"][1]+=3;V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt V.F.Bag["apple"][1] um 3
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stall mit V.S.Sites.Single(x=>x.Kind=="stand").Id
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;  // ↳ Ruft Open mit "options" auf
        Hit("Lokales Modell");yield return 0;  // ↳ Löst „Lokales Modell“ im Test aus
        Must(Ui.Widget<LineEdit>("model.name").Text=="qwen4-35b-a3b"&&!Ui.Widget<CheckButton>("model.enabled").ButtonPressed,"Lokal nur auf Wunsch");  // ↳ Prüft „Lokal nur auf Wunsch“
        Choose("model.profile",2);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.Widget<LineEdit>("model.name").Text=="gemma-4-e2b-it","Kleines Modell des Startskripts");  // ↳ Prüft „Kleines Modell des Startskripts“
        Choose("model.profile",3);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.Widget<LineEdit>("model.name").Text=="","Eigenes Modell");  // ↳ Prüft „Eigenes Modell“
        Choose("model.profile",1);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.Widget<LineEdit>("model.name").Text=="gemma-4-12b-it","Modell wechseln");  // ↳ Prüft „Modell wechseln“
        Hit("Bereiche");yield return 0;Choose("mind.mode",3);yield return 0;  // ↳ Löst „Bereiche“ im Test aus
        Must(V.Policy("market").Mode==Assistance.Decision,"Marktrecht");  // ↳ Prüft „Marktrecht“
        Hit("Zum Handel");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Löst „Zum Handel“ im Test aus
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Wählt zwei Äpfel, um Stück- und Gesamtpreis zu unterscheiden.
        int partner=V.Bids(stall,"apple",1,2,0).First(b=>b.Accepts).Person;  // ↳ Nutzt einen Haushalt mit Bedarf für beide Stücke.
        var pristine=ValleyStore.Encode(V);  // ↳ Merkt Bestände, Kassen und Erinnerungen vor dem unverbindlichen Gespräch.
        Hit("Verhandeln "+partner);yield return 0;yield return 0;  // ↳ Öffnet die erste Gesprächsrunde ohne Modellzugriff.
        var draft=Ui.Widget<LineEdit>("talk.price");  // ↳ Bereitet einen noch nicht abgeschickten Wunschpreis vor.
        draft.Text="3,50";draft.EmitSignal(LineEdit.SignalName.TextChanged,draft.Text);yield return 0;  // ↳ Ändert nur das Eingabefeld.
        int controls=Ui.AuditPremium();  // ↳ Prüft die Schaltfläche neben dem Gesamtpreis.
        Hit("Preis erklären");yield return 0;yield return 0;  // ↳ Öffnet die Erklärung der noch unveränderten ersten Antwort.
        controls+=Ui.AuditPremium();  // ↳ Prüft die Rückwege bei ausgeblendeter Eingabe.
        var first=Ui.TalkPriceView;  // ↳ Liest die tatsächlich dargestellten Zeilen.
        Must(first.Count>1&&first[^1].Amount>3.50m&&first.Sum(p=>p.Amount)==2*first[^1].Amount&&!Ui.HasAction("Lieferung zusagen"),"Ungesendeter Entwurf ersetzt kein Gebot");  // ↳ Der Entwurf darf die Antwort weder ändern noch bestätigen.
        Hit("Zum Gespräch");yield return 0;yield return 0;  // ↳ Wechselt zurück in dieselbe Runde.
        Must(Ui.Widget<LineEdit>("talk.price").Text=="3,50","Preiswunsch bleibt beim Lesen erhalten");  // ↳ Schützt die noch nicht abgeschickte Eingabe.
        Hit("Gegenangebot");yield return 0;yield return 0;  // ↳ Übermittelt den Wunsch erst mit dem regulären Befehl.
        Hit("Preis erklären");yield return 0;yield return 0;  // ↳ Öffnet die neu ausgewählte Antwort.
        var next=Ui.TalkPriceView;  // ↳ Die Erklärung muss nun den vereinbarten Wunschpreis enthalten.
        Must(next.Count(p=>p.Label=="Wunschpreis")==1&&next[^1].Amount==3.50m&&next.Sum(p=>p.Amount)==7m,"Zwei Äpfel zu je 3,50 €");  // ↳ Verlangt den Wunschpreis genau einmal vor der weiteren Menge.
        Hit("Zurück zu den Geboten");yield return 0;yield return 0;  // ↳ Schließt das Gespräch ohne Zusage oder Absage.
        Must(Ui.TalkPriceView.Count==0&&pristine.SequenceEqual(ValleyStore.Encode(V)),"Preiszeilen ohne Buchung und ohne Erinnerung");  // ↳ Kontrolliert den unveränderten Hof und die geleerte Ansicht.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("bids… auf 1
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;  // ↳ Initialisiert who mit V.Bids(stall,"apple",1,1,0).First(b=>b…
        var cash=V.F.Money;var wallet=V.S.People[who].Wallet;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Verhandeln "+who);yield return 0;  // ↳ Ruft Hit mit "Verhandeln "+who auf
        Hit("Zurück zu den Geboten");yield return 0;Must(V.Experience(who)==null,"Unverbindliche Auskunft");  // ↳ Löst „Zurück zu den Geboten“ im Test aus
        Hit("Verhandeln "+who);yield return 0;  // ↳ Ruft Hit mit "Verhandeln "+who auf
        var edit=Ui.Widget<LineEdit>("talk.price");  // ↳ Initialisiert edit mit Ui.Widget<LineEdit>("talk.price")
        foreach(var text in new[]{"3,555","3,50"}){  // ↳ Verarbeitet jedes text aus new[]{"3,555","3,50"}
            edit.Text=text;edit.EmitSignal(LineEdit.SignalName.TextChanged,text);yield return 0;  // ↳ Setzt edit.Text auf text
            Must(Ui.Named("Gegenangebot")==(text=="3,50"),"Preisvalidierung");  // ↳ Prüft „Preisvalidierung“
        }  // ↳ Ende von Schleife über new[]{"3,555","3,50"}
        yield return 0;Hit("Preis erklären");yield return 0;yield return 0;  // ↳ Kontrolliert auch die Zusage für ein einzelnes Stück.
        Must(Ui.TalkPriceView.Sum(p=>p.Amount)==3.50m,"Einzelgebot in der Preisansicht");  // ↳ Vergleicht die angezeigte Summe mit der späteren Auszahlung.
        Hit("Zum Gespräch");yield return 0;Hit("Lieferung zusagen");yield return 0;  // ↳ Bestätigt die geprüfte Preiszusage erst nach der Rückkehr zur Verhandlung.
        Must(V.F.Money==cash&&V.S.Intelligence?.Pending?.Actor==who,"Keine vorzeitige Buchung");  // ↳ Prüft „Keine vorzeitige Buchung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Ruft LoadWorld auf
        Must(V.F.Money==cash+3.50m&&V.S.People[who].Wallet==wallet-3.50m&&V.Experience(who)?.Sales==1,"Preis, Zahlung, Erinnerung");  // ↳ Prüft „Preis, Zahlung, Erinnerung“
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;  // ↳ Ruft Open mit "options" auf
        Choose("memory.actor",who-2);yield return 0;Hit("Gespräche vergessen");yield return 0;Hit("Endgültig vergessen");yield return 0;  // ↳ Ruft Choose auf
        Must(V.Experience(who)==null&&V.F.Money==cash+3.50m,"Vergessen ohne Rückbuchung");  // ↳ Prüft „Vergessen ohne Rückbuchung“
        Hit("Tagesplanung");yield return 0;Hit("Dorfleben planen");yield return 0;  // ↳ Löst „Tagesplanung“ im Test aus
        Hit("Tagesplan übernehmen");yield return 0;Must(V.DayPlan!=null,"Dorfleben aktiviert");  // ↳ Löst „Tagesplan übernehmen“ im Test aus
        Hit("Pflegewege vergleichen");yield return 0;  // ↳ Löst „Pflegewege vergleichen“ im Test aus
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Löst „Zum Spielmenü“ im Test aus
        GD.Print("OK GESPRÄCHSPREIS 3D · Entwurf erhalten, 2 × 3,50 € ohne Buchung, ein Stück nach Laden bezahlt, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die eigenständige Prüfung der Anzeige und der abgerechneten Summe.
        GD.Print("OK GESPRÄCH 3D · Geräteauswahl, Freigabe, Rückkehr, Gegenangebot, Lieferung, Laden unterwegs, Haushalt, selektives Vergessen");  // ↳ Gibt "OK GESPRÄCH 3D · Geräteauswahl,… aus
    }  // ↳ Ende von MindChecks
}  // ↳ Ende von Main
