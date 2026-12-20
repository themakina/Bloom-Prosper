using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    static void StarterBytes(){  // ↳ Prüft nur den Dateivergleich, keine Ausführung des Starters.
        using var source=typeof(ModelSetup).Assembly.GetManifestResourceStream("Tal.Start-Modell.ps1")??throw new InvalidOperationException("Modellstarter fehlt.");  // ↳ Original aus demselben Paket.
        using var copy=new MemoryStream();source.CopyTo(copy);var bytes=copy.ToArray();  // ↳ Keine Dateien auf dem Rechner anlegen oder ändern.
        static bool Accepted(byte[] data){using var stream=new MemoryStream(data,false);return ModelSetup.Package(stream);}  // ↳ Den identischen Vergleich wie beim Start verwenden.
        if(!Accepted(bytes)||Accepted(bytes[..^1])||Accepted([..bytes,0]))throw new InvalidOperationException("Paketlänge des Starters.");  // ↳ Vollständige Kopie erlauben, Verlängerung und Kürzung sperren.
        bytes[bytes.Length/2]^=1;  // ↳ Eine einzelne Abweichung bei gleicher Länge erzeugen.
        if(Accepted(bytes))throw new InvalidOperationException("Abweichende Skriptkopie akzeptiert.");  // ↳ Die Länge allein reicht nicht als Nachweis.
        GD.Print("OK STARTERKOPIE · eingebettetes Skript, Kürzung, Zusatzbyte und einzelne Bitänderung im Speicher ohne Ausführung");  // ↳ Plattformgrenzen der Probe benennen.
    }  // ↳ Ende der Prüfung der Startdatei.
    IEnumerable<int> SetupConsentChecks(){  // ↳ Prüft den letzten ausdrücklich gespeicherten Gerätewunsch ohne Modell oder Netz.
        phase="Gerätefreigabe";  // ↳ Ordnet eine verbliebene Übernahmeberechtigung der Einrichtung zu.
        StarterBytes();  // ↳ Der Paketvergleich benötigt weder eine Installation noch einen Dienst.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der erste Hof besitzt keine Freigabe für lokale Anfragen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Verwendet das erreichbare Verbindungsfenster.
        var original=Ui.Endpoint;var before=ValleyStore.Encode(V);  // ↳ Die Wahl ist geräteweit, die Fachrechte gehören zum Hof.
        Must(!original.Enabled&&!Ui.Widget<CheckButton>("model.enabled").ButtonPressed,"Ausgeschaltetes Startprofil");  // ↳ Eine ausdrücklich wiederholte Wahl muss ebenfalls zählen.
        var offered=original with{Enabled=true,Profile=InferenceProfile.Cpu,Name="gemma-4-e2b-it"};  // ↳ Ausschließlich die zur Übernahme vorgemerkte Profilkopie simulieren.
        var allowed=Ui.Widget<CheckButton>("model.enabled");Ui.ExpectSetupReply(offered);  // ↳ Ein bestätigter Start wartet noch auf die Rückmeldung des Dienstes.
        allowed.ButtonPressed=true;allowed.ButtonPressed=false;Ui.SendSetupReply(offered);  // ↳ Noch im selben Bild die vorläufige Freigabe zurücknehmen.
        Must(Ui.SetupChoiceKept(original),"Alte Einrichtung aktiviert lokale Anfragen nach Änderung und Rücknahme im Entwurf");  // ↳ Der unveränderte Endwert darf keine alte Zusage wiederbeleben.
        int text=Desk.Text;Desk.Text=120;Ui.Widget<HSlider>("model.port").Value=8091;yield return 0;  // ↳ Eine andere Verbindung vorbereiten, ohne das Profil zu speichern.
        Hit("Einrichtung");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Beide sicheren Auswege müssen auch mit großer Schrift erreichbar sein.
        Must(Ui.HasAction("Verbindung prüfen")&&Ui.HasAction("Geräteentwurf verwerfen")&&!Ui.HasAction("Einrichten und starten")&&!Ui.HasAction("Offline starten")&&!Ui.HasAction("Herunterladen und starten"),"Start mit abweichendem Port angeboten");  // ↳ Kein stiller Start am alten Port.
        Hit("Verbindung prüfen");yield return 0;yield return 0;  // ↳ Die Wahl zur Kontrolle erhalten.
        Must(Ui.Widget<HSlider>("model.port").Value==8091&&Ui.SetupChoiceKept(original),"Port vor dem Speichern verändert");  // ↳ Entwurf und wirksames Profil bleiben getrennt.
        Hit("Einrichtung");yield return 0;Hit("Geräteentwurf verwerfen");yield return 0;yield return 0;  // ↳ Erst die bewusste Rückkehr zum gespeicherten Wert schaltet die Einrichtung frei.
        Must(Ui.HasAction("Einrichten und starten")&&!Ui.HasAction("Herunterladen und starten")&&Ui.SetupChoiceKept(original),"Verwerfen darf keinen Download bestätigen");  // ↳ Noch keine Freigabe und kein Start.
        Hit("Verbindung");yield return 0;yield return 0;Desk.Text=text;  // ↳ Den bisherigen Pfad für die anschließenden Gegenproben wiederherstellen.
        Must(Ui.Widget<HSlider>("model.port").Value==original.Port&&before.SequenceEqual(ValleyStore.Encode(V)),"Port oder Hof nach Verwerfen verändert");  // ↳ Kein Eingriff in Hof und Modulrechte.
        Hit("Leistung und Test");yield return 0;Ui.ExpectSetupReply(offered);Choose("model.hardware",2);Ui.SendSetupReply(offered);  // ↳ Die neue Grafikwahl darf nicht durch den älteren CPU-Start ersetzt werden.
        Must(Ui.SetupChoiceKept(original),"CPU-Übernahme trotz bearbeiteter Hardware");  // ↳ Auch ein reiner Leistungsentwurf beendet den Auftrag zur Übernahme.
        Hit("Einrichtung");yield return 0;Must(Ui.HasAction("Leistung prüfen"),"Leistungsentwurf ohne passenden Rückweg");  // ↳ Nur die Leistungsseite muss kontrolliert werden.
        Hit("Leistung prüfen");yield return 0;yield return 0;  // ↳ Die Hardwarewahl muss erhalten bleiben.
        Must(Ui.Widget<OptionButton>("model.hardware").Selected==2,"Grafikwahl bei Rückkehr verloren");  // ↳ Keine wirkliche GPU ist für diese Einstellungsprobe nötig.
        Choose("model.hardware",0);yield return 0;Hit("Verbindung");yield return 0;  // ↳ Vor der Folgeprobe den unveränderten Anfangszustand herstellen.
        GD.Print("OK STARTENTWURF · geänderter Port, Rückweg und Verwerfen bei 120 % Schrift · simulierte späte Antwort nach Widerruf ohne Download");  // ↳ Keine echte Plattforminstallation behaupten.
        Ui.ExpectSetupReply(offered);Hit("Geräteprofil speichern");  // ↳ Noch vor dem nächsten Bild die unveränderte Sperre bestätigen.
        Ui.SendSetupReply(offered);  // ↳ Nach der bestätigten Sperre trifft die alte Erfolgsmeldung ein.
        bool cancelled=Ui.SetupChoiceKept(original);  // ↳ Keine alte Übernahme darf ausdrücklich ausgeschaltete Anfragen aktivieren.
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Speichern verändert keine Modulrechte");  // ↳ Das Geräteprofil wird außerhalb des Hofes gespeichert.
        Ui.ExpectSetupReply(offered);LoadWorld(Valley.Create(264));  // ↳ Der nächste Hof darf keinen offenen Übernahmewunsch erben.
        var second=ValleyStore.Encode(V);  // ↳ Der neue Hof bleibt einschließlich Fachrechten unangetastet.
        Ui.SendSetupReply(offered);  // ↳ Auch ein bestätigter Start des alten Hofes bleibt wirkungslos.
        bool switched=Ui.SetupChoiceKept(original);  // ↳ Noch vor einer weiteren Dienstabfrage auf eine veraltete Vormerkung prüfen.
        Must(cancelled&&switched,$"Gerätewahl überstimmt Einrichtung · Aus bestätigt {cancelled} · Hofwechsel {switched}");  // ↳ Nennt beide Ergebnisse bereits im fehlschlagenden Vorlauf.
        Must(second.SequenceEqual(ValleyStore.Encode(V)),"Einrichtung ohne fremde Hofänderung");  // ↳ Eine Geräteentscheidung erteilt keine Modulrechte.
        Ui.ExpectSetupReply(offered);Ui.SendSetupReply(null);  // ↳ Ein fehlgeschlagener Start lässt das Profil unangetastet.
        Must(Ui.SetupChoiceKept(original),"Keine Übernahme bei Ausfall");  // ↳ Auch die Vormerkung muss verfallen.
        Ui.ExpectSetupReply(offered);Ui.SendSetupReply(offered with{Port=9090});  // ↳ Eine andere Verbindung ist nicht die genehmigte.
        Must(Ui.SetupChoiceKept(original),"Kein anderer Port");  // ↳ Ein unpassender Dienst bleibt ohne Wirkung.
        Ui.ExpectSetupReply(offered);Ui.SendSetupReply(offered);  // ↳ Eine aktuelle, passende Antwort bleibt wirksam.
        Must(Ui.SetupChoiceKept(offered),"Bestätigtes Profil genau einmal übernommen");  // ↳ Die automatische Einrichtung erfüllt ihre eigentliche Aufgabe weiterhin.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Nun ein tatsächlich geändertes Profil speichern.
        Hit("Leistung und Test");yield return 0;  // ↳ Den bisherigen Dienst vor der Einrichtung selbst auswählen.
        foreach(var profile in new[]{InferenceProfile.Hybrid,InferenceProfile.Gpu}){  // ↳ Beide grafischen Profile mit derselben lokalen Modellkennung vergleichen.
            Choose("model.hardware",(int)profile);yield return 0;Hit("Geräteprofil speichern");yield return 0;  // ↳ Die wirkliche Gerätewahl übernehmen.
            var selected=offered with{Profile=profile};Ui.UseLoad(new(.1,4096,selected.VideoLimitMb+1,.1));  // ↳ Kontrollierte Überschreitung der Grafikgrenze ohne Hardwaremessung.
            Must(Ui.SetupChoiceKept(selected)&&Ui.GateText.Contains("Grafikspeicher"),"Grafikgrenze vor der Einrichtung "+profile);  // ↳ Keine Scheinprobe mit dem falschen Ausgangsprofil.
            Ui.ExpectSetupReply(offered);Ui.SendSetupReply(offered,owned:false);  // ↳ Der vorhandene Dienst stimmt in Kennung und Port mit dem CPU-Angebot überein.
            Must(Ui.SetupChoiceKept(selected)&&Ui.GateText.Contains("Grafikspeicher"),"Vorhandener Dienst verliert Grafikgrenze "+profile);  // ↳ Kennung allein belegt keine CPU-Ausführung.
        }  // ↳ Die Abfrage hat weder einen Prozess gestartet noch einen Download ausgelöst.
        Choose("model.hardware",0);yield return 0;Hit("Verbindung");yield return 0;  // ↳ Das normale Ausgangsprofil für den Widerruf vorbereiten.
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;Choose("model.profile",0);yield return 0;  // ↳ Das ursprüngliche Standardprofil wiederherstellen.
        Ui.ExpectSetupReply(offered);Hit("Geräteprofil speichern");Ui.SendSetupReply(offered);  // ↳ Die spätere Änderung schlägt auch einen nachlaufenden Erfolg.
        Must(Ui.SetupChoiceKept(original)&&second.SequenceEqual(ValleyStore.Encode(V)),"Geänderte Sperre und Fachrechte bleiben erhalten");  // ↳ Keine Modellanfrage und kein Schreibzugriff auf den Hof.
        Ui.ExpectSetupReply(offered);Ui.SendSetupReply(offered,owned:false);  // ↳ Der eigene Dienst kann weiterlaufen, während lokale Anfragen gesperrt bleiben.
        Must(Ui.SetupChoiceKept(original)&&second.SequenceEqual(ValleyStore.Encode(V)),"Vorhandener Dienst hebt Leseverbot auf");  // ↳ Eine gesperrte Verbindung bleibt gesperrt.
        Ui.EndProbe();  // ↳ Die reine Prüfgröße für den Grafikspeicher verwerfen.
        GD.Print("OK DIENSTHERKUNFT · bestehende Kennung und Port, Hybrid und GPU behalten die geprüfte Lastsperre, Aus bleibt Aus, simulierte Startmeldung");  // ↳ Keine Hardwaremessung behaupten.
        Open("");  // ↳ Das folgende Spiel beginnt ohne übernommenes Fenster.
        yield return 0;  // ↳ Vor der nächsten Probe alle alten Bedienelemente ausblenden.
        GD.Print("OK PROFILÜBERNAHME · ausgeschaltetes Profil erneut gespeichert, Hofwechsel ohne alte Übernahme, kein Download");  // ↳ Die Kontrolle benötigt keinen laufenden Dienst.
    }  // ↳ Ende der lokalen Gegenprobe.
    IEnumerable<int> ContractMemoryChecks(){  // ↳ Geprüfte Abholungen nach dem Laden über den Betrieb finden.
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=500;  // ↳ Der Prüfhof startet ohne Modell und ohne gespeicherte Erinnerung.
        var quote=V.DealQuote("radish",new(2,1),true);Must(V.SignDeal(quote).Ok,"Liefervertrag am Prüfhof");  // ↳ Eine Teilmenge und danach eine vollständige Lieferung.
        while(V.F.Day<quote.First)Must(V.Finish().Ok,"Tag vor Abholung");  // ↳ Echte Liefertermine abwarten.
        Stock(quote.K,3);Must(V.Finish().Ok,"Drei Stück abholen");  // ↳ Für die übrige Menge wird eine Strafe fällig.
        Stock(quote.K,quote.Units);Must(V.Finish().Ok,"Restlichen Termin erfüllen");  // ↳ Kein Bonus nach der Teilmenge.
        var data=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(data));yield return 0;  // ↳ Nach dem Vertragsende sind keine aktiven Abholungen mehr sichtbar.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;  // ↳ Den bestehenden Zugang verwenden.
        var keys=Valley.Content.Buyers.Keys.Order(StringComparer.Ordinal).ToList();  // ↳ Keine Abhängigkeit von der ursprünglichen Reihenfolge der Betriebe.
        int target=4+keys.IndexOf(quote.Buyer);Choose("memory.actor",target);yield return 0;  // ↳ Die Mühle anhand des Vertrags auswählen.
        Must(Ui.VisibleContracts.Count==2&&Ui.VisibleContracts[0].Paid==quote.Price,"Letzte Abholung und früherer Engpass");  // ↳ Die neueste vollständige Zahlung steht zuerst.
        var edit=Ui.Widget<LineEdit>("memory.search");edit.Text="Wann gab es zu wenig Radieschen?";edit.EmitSignal(LineEdit.SignalName.TextChanged,edit.Text);yield return 0;  // ↳ Die Frage nach Fehlmengen findet auch eine Teilabholung.
        Must(Ui.VisibleContracts.Single() is {Units:3,Fee:>0}&&ValleyStore.Encode(V).SequenceEqual(data),"Suche ohne Änderung des Hofs");  // ↳ Die Treffer enthalten keine fremde Zahlung.
        edit.Text="Ohne Vertragsstrafe";edit.EmitSignal(LineEdit.SignalName.TextChanged,edit.Text);yield return 0;  // ↳ Ausschluss und positive Suche wechseln ohne den Betrieb zu verlassen.
        Must(Ui.VisibleContracts.Single().Units==quote.Units,"Nur die vollständige Lieferung ohne Strafe");  // ↳ Auch nach einer Teilabholung die richtige Menge prüfen.
        edit.Text="Gasthaus mit Strafe";edit.EmitSignal(LineEdit.SignalName.TextChanged,edit.Text);yield return 0;  // ↳ In der Mühle nach einem anderen Käufer fragen.
        Must(Ui.VisibleContracts.Count==0,"Die Frage wechselt den Betrieb nicht");  // ↳ Keine automatische Preisgabe fremder Daten.
        edit.Text="Mit Strafe und bezahlt";edit.EmitSignal(LineEdit.SignalName.TextChanged,edit.Text);yield return 0;  // ↳ Zur anteiligen Zahlung zurückkehren.
        Must(Ui.VisibleContracts.Single().Units==3&&data.SequenceEqual(ValleyStore.Encode(V)),"Teilzahlung nach Ausschlussfrage");  // ↳ Keine gespeicherten Suchdaten.
        int controls=Ui.AuditPremium();Hit("Betrieb vergessen");yield return 0;  // ↳ Das erste Drücken darf nichts löschen.
        Choose("memory.actor",target==4?5:4);yield return 0;  // ↳ Den Betrieb bei laufender Bestätigung wechseln.
        Must(!Ui.HasAction("Betrieb endgültig vergessen")&&Ui.VisibleContracts.Count==0&&V.RecallContracts(quote.Buyer).Count==2,"Keine fremden Treffer und keine übertragene Bestätigung");  // ↳ Abbruch beim Wechsel.
        Choose("memory.actor",target);yield return 0;Must(Ui.VisibleContracts.Count==2,"Keine alte Suche beim Wechsel");  // ↳ Kein fremder Suchbegriff.
        decimal cash=V.F.Money;Hit("Betrieb vergessen");yield return 0;Hit("Betrieb endgültig vergessen");yield return 0;  // ↳ Beide Schritte ausdrücklich auslösen.
        Must(Ui.VisibleContracts.Count==0&&V.F.Money==cash&&ValleyStore.Decode(ValleyStore.Encode(V)).RecallContracts(quote.Buyer).Count==0,"Nur die Erinnerung vergessen");  // ↳ Die gebuchte Zahlung bleibt bestehen.
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Keine Spiegelung in den folgenden Prüfhof.
        GD.Print("OK ABHOLRÜCKBLICK · Vertrag mit Teilmenge, Abholung, Suche, Betriebswechsel, Vergessen und Laden · ",controls," Bedienflächen");  // ↳ Die Wirkung ohne Modell belegen.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> ContractBidChecks(){  // ↳ Beim Einzelgebot und beim Mitbieten die letzte Vertragsware absichern.
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Unabhängiger Hof mit einer fälligen Abholung.
        Must(V.Build("stand",new(0,5)).Ok,"Eigener Hofstand");Stock("radish",1);  // ↳ Genau ein vorhandenes Stück der vereinbarten Güte.
        Must(V.SignDeal(V.DealQuote("radish",new(1,7){Start=1},quantity:1,buyer:"mill")).Ok,"Radieschen zur Abholung");  // ↳ Die ganze Menge wird morgen gebraucht.
        int stand=V.S.Sites.Single(s=>s.Kind=="stand").Id;int who=V.Bids(stand,"radish",1,1,0).First(b=>b.Accepts).Person;  // ↳ Erreichbares Einzelgebot.
        Open("shop");yield return 0;Hit("Kundengebote");yield return 0;Hit("Verhandeln "+who);yield return 0;  // ↳ Ohne Modell zur regulären Zusage.
        var before=ValleyStore.Encode(V);Hit("Lieferung zusagen");yield return 0;  // ↳ Die vorgesehene Fahrt würde eine Lücke öffnen.
        Must(Ui.HasAction("Ware behalten")&&Ui.HasAction("Trotz Lücke verkaufen")&&!V.Busy,"Vertragswarnung im Gespräch");  // ↳ Noch kein Auftrag.
        Hit("Ware behalten");yield return 0;Must(before.SequenceEqual(ValleyStore.Encode(V)),"Zurück ohne Reservierung");  // ↳ Erstangebot bleibt verfügbar.
        Hit("Andere Gebote");yield return 0;var rival=Ui.OtherOffers!.First();Hit("Mitbieten "+rival.Actor);yield return 0;  // ↳ Derselbe Artikel für einen zweiten Käufer.
        var price=Ui.Widget<LineEdit>("pair.price");price.Text="199";price.EmitSignal(LineEdit.SignalName.TextChanged,price.Text);yield return 0;  // ↳ Alle tatsächlichen Haushaltsgrenzen gelten weiter.
        Hit("Beide fragen");yield return 0;var expected=Ui.BidPair!.Rival.Price.Total;Hit("Gespräch wählen "+rival.Actor);yield return 0;  // ↳ Eine Wahl allein reserviert keine Ware.
        Hit("Lieferung zusagen");yield return 0;Must(Ui.HasAction("Trotz Lücke verkaufen")&&before.SequenceEqual(ValleyStore.Encode(V)),"Auch Mitgebot vor Vertragslücke gesperrt");  // ↳ Kein zweiter Weg ohne Bestätigung.
        decimal cash=V.F.Money;Hit("Trotz Lücke verkaufen");yield return 0;Must(V.Busy&&V.S.Intelligence!.Pending?.Actor==rival.Actor,"Mitgebot bewusst angenommen");  // ↳ Auftrag gilt nur für den gewählten Haushalt.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Unterwegs neu laden.
        Must(V.F.Money==cash+expected&&V.Stock==0&&V.Experience(who)==null&&V.Experience(rival.Actor)?.Paid==expected,"Mitgebot nur einmal bezahlt");  // ↳ Keine Übergabe an den ursprünglichen Käufer.
        GD.Print("OK VERTRAGSGEBOT · erst zurück, dann Mitgebot trotz Lücke bestätigt, eine Zahlung nach Laden");  // ↳ Ohne Namen oder Modelltexte.
    }  // ↳ Der Abholvertrag selbst bleibt bestehen.
    IEnumerable<int> PriceAdviceChecks(){  // ↳ Einen unverbindlichen, nachgerechneten Preis über die echte Bedienung prüfen.
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Hof mit genügend Startkapital und eigener Lagerware.
        Must(V.Build("stand",new(0,5)).Ok,"Stand für die Preisberatung");Stock("apple",3);  // ↳ Drei freie Äpfel erlauben ein Gegenangebot mit Restbestand.
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Der Vergleich verwendet den tatsächlich gebauten Stand.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Bereiche");yield return 0;  // ↳ Den Markt im regulären Menü auswählen.
        Choose("mind.mode",5);yield return 0;Hit("Hofgrenzen");yield return 0;  // ↳ Die bisherigen fünf Auswahlplätze gelten weiterhin.
        Ui.Widget<HSlider>("market.day").Value=1000;yield return 0;Hit("Abbrechen");yield return 0;  // ↳ Der Entwurf darf den Rahmen noch nicht binden.
        Must(V.Policy("market") is {Mode:Assistance.Recommendation,Limits:null},"Grenzen nur im Entwurf");  // ↳ Das Marktprofil enthält allein den neuen Modus.
        Hit("Hofgrenzen");yield return 0;int controls=Ui.AuditPremium();  // ↳ Die Felder sind im selben Fenster erreichbar.
        var amount=Ui.Widget<LineEdit>("market.day.number");  // ↳ Centgenau über das normale Eingabefeld prüfen.
        foreach(string text in new[]{"1,234","100,00"}){  // ↳ Mehr als zwei Nachkommastellen dürfen nicht still gerundet werden.
            amount.Text=text;amount.EmitSignal(LineEdit.SignalName.TextChanged,text);yield return 0;  // ↳ Tatsächliche Eingabeprüfung auslösen.
            Must(Ui.HasAction("Grenzen speichern")==(text=="100,00"),"Tagesgrenze in Cent");  // ↳ Unzulässige Beträge sind gesperrt.
        }  // ↳ Die Freigabe bleibt bis zum Speichern unverändert.
        int permitted=V.Bids(stall,"apple",1,2,0).First(b=>b.Accepts).Person;  // ↳ Eine erlaubte Verhandlung für zwei Stück beibehalten.
        int denied=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts&&b.Person!=permitted).Person;  // ↳ Den zweiten Käufer gezielt ausschließen.
        Ui.Widget<CheckButton>("market.buyer."+denied).ButtonPressed=false;yield return 0;  // ↳ Der ausgeschlossene Kontakt bleibt als normaler Kunde sichtbar.
        Must(V.Policy("market").Limits==null,"Kein Speichern durch den einzelnen Schalter");  // ↳ Die Entwurfswahl allein genügt nicht.
        Ui.Widget<SpinBox>("market.keep.number").Value=1;yield return 0;Hit("Grenzen speichern");yield return 0;  // ↳ Ein Apfel muss verfügbar bleiben.
        Must(V.Policy("market").Limits is {Daily:100,Keep:1} limits&&!limits.Allows(denied)&&limits.Allows(permitted),"Grenzen und Haushaltswahl gemeinsam gespeichert");  // ↳ Beide Ebenen müssen nach dem Bestätigen wirksam sein.
        Hit("Hofgrenzen");yield return 0;Hit("Ohne Grenzen");yield return 0;  // ↳ Die ursprüngliche Erlaubnis nur im Entwurf anzeigen.
        Must(Ui.Widget<CheckButton>("market.buyer."+denied).ButtonPressed,"Freier Entwurf");  // ↳ Alle vier Käufer sind zunächst wieder sichtbar.
        Hit("Abbrechen");yield return 0;  // ↳ Die echte Sperre bleibt erhalten.
        Hit("Zum Handel");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Mit demselben Hof in den Verkauf wechseln.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;yield return 0;  // ↳ Für den ausgesperrten Verhandlungspartner ist eine Lieferung möglich.
        Must(!Ui.HasAction("Verhandeln "+denied)&&Ui.HasAction("Zusage "+denied)&&Ui.HasAction("Verhandeln "+permitted),"Gezielte Gesprächssperre ohne Eingriff in direkte Gebote");  // ↳ Keinen normalen Verkauf buchen.
        GD.Print("OK KUNDENFREIGABE · Gesprächssperre je Haushalt, direkte Zusage zugänglich, zurückgesetzter Entwurf abgebrochen");  // ↳ Die Oberflächenprobe nutzt die echten gesicherten Schalter.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Eine zulässige Menge lässt tatsächlich ein Stück frei.
        int partner=V.Bids(stall,"apple",1,2,0).First(b=>b.Accepts).Person;var saved=ValleyStore.Encode(V);  // ↳ Vor der ersten Anfrage den unveränderten Stand sichern.
        Hit("Verhandeln "+partner);yield return 0;yield return 0;  // ↳ Ohne lokalen Dienst liefert der Kern die Empfehlung.
        Must(Ui.HasAction("Preis einsetzen")&&!Ui.HasAction("Absagen")&&!Ui.HasAction("Lieferung zusagen"),"Reine Preisempfehlung");  // ↳ Keine Zusage oder Absage auf diesem Weg.
        controls+=Ui.AuditPremium();Hit("Preis einsetzen");yield return 0;  // ↳ Nur das Preisfeld soll sich ändern.
        Must(Bloom.Euro.TryUnit(Ui.Widget<LineEdit>("talk.price").Text,out var price)&&price>0&&Ui.HasAction("Gegenangebot"),"Vorgeschlagener Preis im Gegenangebot");  // ↳ Den vorgeschlagenen Betrag ausdrücklich absenden.
        Hit("Gegenangebot");yield return 0;yield return 0;Hit("Zurück zu den Geboten");yield return 0;  // ↳ Ein weiterer Preisvergleich ohne Auftrag.
        Must(saved.SequenceEqual(ValleyStore.Encode(V))&&!V.Busy,"Preisempfehlung ohne Buchung oder Erinnerung");  // ↳ Der ganze Hof muss unverändert sein.
        Open("");GD.Print("OK PREISEMPFEHLUNG · Tagesrahmen, freier Bestand, Centprüfung, Abbruch, Preis einsetzen und Gegenangebot ohne Buchung · ",controls," Bedienflächen");  // ↳ Getrennte Abnahme ohne echtes Modell.
    }  // ↳ Ende der Preisprobe.
    IEnumerable<int> RegionalChecks(){  // ↳ Mit bereits eingerichteten Preisversuchen eine neue Anbauregel wählen.
        for(int i=0;i<72&&(V.Neighbours[0].Book?.Sales.Count??0)<6;i++)Must(V.Finish().Ok,"Nachbarbetriebe verkaufen");  // ↳ Den vollen Platzbedarf mit realen Belegen prüfen.
        var save=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(save));yield return 0;  // ↳ Alle Anzeigen aus einem geladenen Hof gewinnen.
        int text=Desk.Text;Desk.Text=120;  // ↳ Die größte angebotene Schrift verwenden.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Talgeschehen");yield return 0;  // ↳ Der Weg ist ohne lokalen Dienst zugänglich.
        Hit("Preisversuche");yield return 0;Hit("Verkaufsbelege");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Den Zugang über die tatsächlichen Schaltflächen prüfen.
        Must(Ui.ShownFarm==0&&V.Neighbours[0].Book is {Sales.Count:6} book&&Ui.ShownSale==book.Sales[0],"Letzte eigene Abnahme nach Laden");  // ↳ Der jüngste Beleg steht oben.
        Choose("regional.farm",1);yield return 0;yield return 0;  // ↳ Den zweiten Betrieb ohne neue Lieferung auswählen.
        Must(Ui.ShownFarm==1&&Ui.ShownSale==V.Neighbours[1].Book!.Sales[0],"Keine Belege des vorigen Betriebs");  // ↳ Der erste Hof darf nicht weiter angezeigt werden.
        Hit("Region Anbau");yield return 0;Ui.AuditPremium();  // ↳ Die echte Rangfolge unter denselben Platzgrenzen aufrufen.
        Must(Ui.ShownCrop!=null&&Ui.ShownCrop==V.RegionalChoices(1).First()&&save.SequenceEqual(ValleyStore.Encode(V)),"Vergleich ohne Buchung");  // ↳ Eine Vorschau ändert weder Guthaben noch Lieferungen.
        var prior=V.Neighbours.Select(f=>f.Plan).ToArray();decimal money=V.F.Money,paid=V.Neighbours.Sum(f=>f.Earned);  // ↳ Auch laufende Pläne gegen rückwirkende Neuwahl sichern.
        Hit("Region Absatz");yield return 0;Hit("Zurück zu Preisversuchen");yield return 0;Hit("Zurück zum Protokoll");yield return 0;  // ↳ Die Anbauhilfe ausdrücklich freigeben.
        Hit("Zum Spielmenü");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Eingestellte Wahl neu laden.
        Must(V.Policy("world").SalesSignals&&prior.Any(p=>p!=null)&&prior.SequenceEqual(V.Neighbours.Select(f=>f.Plan))&&V.F.Money==money&&paid==V.Neighbours.Sum(f=>f.Earned),"Freigabe ohne rückwirkende Buchung");  // ↳ Erst eine neue Aussaat darf abweichen.
        for(int i=0;i<24&&!V.Neighbours.Any(f=>f.Plan is {SalesSignals:true});i++)Must(V.Finish().Ok,"Neue Anbaurunde");  // ↳ Die Tagesentscheidung abwarten.
        var chosen=V.Neighbours.First(f=>f.Plan is {SalesSignals:true});Must(chosen.Plan!.Crop==V.RegionalChoices(chosen.Id).First().Key,"Anbau nach Absatzvergleich");  // ↳ Den tatsächlich gewählten Vorschlag kontrollieren.
        Must(V.ConfigureMind("world",V.Policy("world") with{Permission=Authority.Read}).Ok,"Nur lesen");  // ↳ Das Recht zur automatischen Ausführung entziehen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Talgeschehen");yield return 0;  // ↳ Nach dem Widerruf bleibt der Nachweis zugänglich.
        Hit("Preisversuche");yield return 0;Hit("Verkaufsbelege");yield return 0;  // ↳ Erneut bis zum Schalter gehen.
        Must(Ui.ShownSale!=null&&!Ui.HasAction("Region Absatz"),"Ohne Tagesfreigabe nur eigene Belege lesen");  // ↳ Bei Leserecht ist keine neue Wahl möglich.
        Desk.Text=text;Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Die persönlichen Einstellungen für weitere Proben wiederherstellen.
        GD.Print("OK REGIONALWAHL · sechs Abnahmen, Betriebswechsel, Anbauvergleich, Freigabe ab nächster Aussaat, Laden und Leserecht");  // ↳ Den vollständigen Bedienweg melden.
    }  // ↳ Ende der regionalen Anbauprobe.
    IEnumerable<int> FarmOfferChecks(){  // ↳ Im normalen Weltbereich eigene Mindestpreise für die nächsten Ernten erlauben.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Neuer Hof ohne vorherige Freigabe.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;  // ↳ Gewöhnlicher Bereichseinstieg.
        foreach(int frame in Module("Bloom World","world"))yield return frame;  // ↳ Das vorhandene Suchfeld nutzen.
        Must(!Ui.Widget<CheckButton>("world.price").ButtonPressed,"Bisherige Lieferungen ohne Preisversuch");  // ↳ Kein still geänderter Standard.
        Choose("mind.mode",2);yield return 0;Ui.Widget<CheckButton>("world.price").ButtonPressed=true;yield return 0;Ui.AuditPremium();  // ↳ Freigabe und Preisversuch getrennt wählen.
        Hit("Zum Spielmenü");yield return 0;Open("");Must(V.Finish().Ok,"Anbau mit Preisplan");  // ↳ Erste reale Kultur am Folgetag.
        var farm=V.Neighbours.Single(f=>f.Plan!=null);var plan=farm.Plan!;  // ↳ Wirkliches Ziel im Saisonsortiment.
        Must(plan.OwnPrice&&V.Policy("world").PricePlans,"Preis beim Anbau gebunden");  // ↳ Kein Ersatz bestehender Lieferungen.
        while(V.F.Day<plan.Due-1)Must(V.Finish().Ok,"Bis zur ersten Preisrunde");  // ↳ Normale Tageswechsel.
        V.F.Market[plan.Crop].Supply=60;Must(V.Finish().Ok,"Überangebot");  // ↳ Gezieltes Überschussszenario wie in der Kernprobe.
        var before=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(before));yield return 0;  // ↳ Der Preisversuch muss durch Laden erhalten bleiben.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Talgeschehen");yield return 0;  // ↳ Im vorhandenen Nachbarbereich weitergehen.
        Hit("Preisversuche");yield return 0;Ui.AuditPremium();  // ↳ Keine verdeckten Tasten des Protokolls.
        Must(Ui.ShownOffer is {Left:>0,Rejected:1} shown&&shown==V.Neighbours[farm.Id].Answer&&shown.Ask<shown.Before,"Preis und Lager im Talgeschehen");  // ↳ Wirklich angezeigte Zahlen statt Nachberechnung.
        Hit("Zurück zum Protokoll");yield return 0;Must(Ui.ShownOffer==null&&before.SequenceEqual(ValleyStore.Encode(V)),"Lesen ohne erneute Abgabe");  // ↳ Keine Preis- oder Mengenänderung.
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Nächster Prüfhof.
        GD.Print("OK PREISKARTEN · freiwillige Preisgrenzen ab Anbau, Mindestpreis, Ablehnung und Lager nach Laden, zurück zum Protokoll");  // ↳ Nur die sichtbare Bedienung belegen.
        foreach(int frame in RegionalChecks())yield return frame;  // ↳ Nach der ersten Rückstellung bis zu echten Abnahmen weiterspielen.
    }  // ↳ Bestehende Standardlieferung bleibt gesondert geprüft.
    IEnumerable<int> HealthAccessChecks(){  // ↳ Eine ausgeschaltete Pflanzengesundheit an den echten Schaltflächen prüfen.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Mit einem frisch gegründeten Hof beginnen.
        Must(V.Order("hoe",new(0,0)).Ok,"Diagnosebeet");Drain();Must(V.Order("sow",new(0,0),"radish").Ok,"Radieschen");Drain();  // ↳ Eine eindeutig zugeordnete Beetakte anlegen.
        V.Diary.Nature!.Settings=HabitatSettings.Active;  // ↳ Die Befallssimulation im Prüfstand ausdrücklich aktivieren.
        var tile=V.F.Tiles.Single();var plot=V.By(tile.Id)!;tile.Soil.SetMoisture(67);V.History(tile)!.Insects=70;  // ↳ Ein befallenes Beet mit ausreichender Feuchte prüfen.
        var plant=V.UrgentPlant()!;string button="Beet "+plant.Id+" pflegen";  // ↳ Dasselbe Ziel vor und nach der Sperre verfolgen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Bereiche");yield return 0;  // ↳ Ohne Abkürzung zur Freigabe.
        foreach(int frame in Module("Bloom Botany","botany"))yield return frame;  // ↳ Die tatsächliche Ausgangslage prüfen.
        Choose("mind.mode",3);yield return 0;Must(Ui.HasAction(button),"Blattpflege verfügbar");  // ↳ Der belegte Befall erlaubt die Handlung.
        foreach(int frame in Module("Pflanzengesundheit","health"))yield return frame;  // ↳ Die gesonderte Diagnosewahl aufrufen.
        Choose("mind.mode",0);yield return 0;  // ↳ Nur dieses Modul ausschalten.
        foreach(int frame in Module("Bloom Botany","botany"))yield return frame;  // ↳ Ein erlaubtes Botanikmodul darf den Widerruf nicht umgehen.
        Must(!Ui.HasAction(button)&&V.Policy("botany").CanOrder,"Keine Kurzpflege ohne Diagnose");  // ↳ Die gesperrte Pflege ist nicht anklickbar.
        Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;  // ↳ Das Gerät unabhängig vom Hof vorbereiten.
        var model=new ScriptedMind(q=>q.Ids.Contains("nurse")?"nurse":"site");  // ↳ Der Prüfdienst zieht eine zulässige Blattpflege vor.
        Ui.ProbePlant(true);Ui.UseProbe(model,new MachineLoad(.1,4096));Ui.OpenCounsel(plot);yield return 0;yield return 0;  // ↳ Der Einzelrat bleibt unabhängig vom Kurzweg bedienbar.
        Must(Ui.HasAction("Lokalen Rat fragen")&&Ui.HasAction("Beetarbeit bestätigen")&&model.Calls==0,"Handpflege ohne automatischen Versand");  // ↳ Das Öffnen allein stellt keine Modellfrage.
        foreach(bool enabled in new[]{false,true,false}){  // ↳ Nach Freigabe erneut widerrufen und die Auswahl vergleichen.
            Must(V.ConfigureMind("health",new(enabled?Assistance.Classic:Assistance.Off)).Ok,"Diagnose bei offenem Rat ändern");yield return 0;yield return 0;  // ↳ Keine Gesprächsdaten durch die Umschaltung versenden.
            Must(Ui.ProposedCare==""&&Ui.HasAction("Lokalen Rat fragen"),"Alter Rat entfällt");  // ↳ Keine Empfehlung aus dem vorherigen Berechtigungsstand anzeigen.
            Hit("Lokalen Rat fragen");yield return 0;  // ↳ Nur der ausdrückliche Klick übermittelt die jeweils erlaubten Daten.
            for(int i=0;i<400&&Ui.WaitingForOpinion;i++)yield return 0;  // ↳ Asynchrone Antwort ohne blockierendes Warten entgegennehmen.
            Must(Ui.ProposedCare==(enabled?"nurse":"site")&&!V.Busy,"Erlaubter Auswahlumfang "+Ui.Response);  // ↳ Ohne Diagnose bleibt nur der Standortvorschlag.
        }  // ↳ Der letzte Durchgang kann die zuvor geprüfte eingeschränkte Antwort wiederverwenden.
        Hit("Beetarbeit bestätigen");yield return 0;yield return 0;  // ↳ Die Vorschau vor dem Rechtewechsel ist nicht mehr verbindlich.
        Must(!V.Busy&&Ui.HasAction("Beetarbeit bestätigen")&&Ui.ProposedCare=="","Erneute Vorschau nach Freigabewechsel");  // ↳ Nur die erneut geprüfte Arbeit ist bestätigbar.
        Hit("Beetarbeit bestätigen");yield return 0;Must(V.Player.Jobs.Count(j=>j.Tool=="nurse")==1,"Eine manuelle Pflege");  // ↳ Die Diagnosegrenze verhindert keine eigene Behandlung.
        Drain();Ui.EndProbe();Open("");yield return 0;  // ↳ Den vorbereiteten Dienst wieder freigeben.
        GD.Print("OK DIAGNOSEZUGANG · Kurzpflege gesperrt, Rat auf ausdrückliche Frage, Freigabewechsel, Standort statt Behandlung und eine Handpflege");  // ↳ Keine echte Modellinferenz behaupten.
    }  // ↳ Ende des Bedienwegs.
    IEnumerable<int> CarePermissionChecks(){  // ↳ Über echte Aufgaben und Steuerelemente auf den begrenzten Pflegeweg gelangen.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein eigener Hof ohne vorausgesetzte Freigabe.
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Pflegebeet anlegen");  // ↳ Drei getrennte Standorte erlauben mehrere Wegvarianten.
        Drain();foreach(var bed in V.F.Tiles)Must(V.Order("sow",V.By(bed.Id)!.At,"radish").Ok,"Radieschen für Pflegeweg");  // ↳ Eine Kultur mit bekanntem Wasserbedarf aussäen.
        Drain();foreach(var bed in V.F.Tiles)bed.Soil.SetMoisture(15);  // ↳ An allen drei Standorten ist die gleiche Einzelgabe erforderlich.
        var all=V.PlanMorning(V.MorningSettings);decimal each=all.Beds.First().Litres,stock=all.Supply;  // ↳ Messgrößen vor dem Öffnen unabhängig bestimmen.
        Must(each>0&&all.Water==3*each,"Drei gleich große Gießgaben");  // ↳ Die knappe Freigabe muss eine echte Teilentscheidung bewirken.
        Open("jobs");yield return 0;Hit("Morgenrunde");yield return 0;  // ↳ Erst die unabhängige Handplanung mit ihrer eigenen Gießauswahl öffnen.
        Must(Ui.Widget<OptionButton>("care.water").Selected==(int)CareWater.Bedarf&&Ui.HasAction("Runde starten"),"Handrunde vor den Grenzen");Open("");yield return 0;  // ↳ Die Auswahl behält ihr eigenes Bedienfeld.
        int text=Desk.Text;Desk.Text=120;Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;  // ↳ Mit größter Schrift und klassischem Entscheidungsweg starten.
        foreach(int frame in Module("Bloom Botany","botany"))yield return frame;  // ↳ Den Fachbereich über das Suchfeld finden.
        Hit("Pflegegrenzen");yield return 0;Ui.Widget<CheckButton>("route.cap").ButtonPressed=true;yield return 0;Ui.AuditPremium();  // ↳ Wassergrenze bewusst einschalten.
        void Litres(string value){var editor=Ui.Widget<LineEdit>("route.water.number");editor.Text=value;editor.EmitSignal(LineEdit.SignalName.TextChanged,value);}  // ↳ Die normale Eingabe samt deutscher Dezimalschreibweise nutzen.
        Litres("84,01");yield return 0;Must(!Ui.HasAction("Grenzen speichern")&&V.Policy("botany").Care==null,"Ungültige Liter sperren");  // ↳ Keine alte oder gerundete Menge übernehmen.
        Litres("0");yield return 0;Ui.Widget<SpinBox>("route.time.number").Value=60;yield return 0;Hit("Grenzen speichern");yield return 0;  // ↳ Die Gießwege zunächst vollständig sperren.
        Hit("Bereich zurücksetzen");yield return 0;Hit("Pflegegrenzen");yield return 0;Hit("Ohne Grenzen");yield return 0;Hit("Abbrechen");yield return 0;  // ↳ Ein verworfener Entwurf hebt den Rahmen nicht auf.
        Must(V.Policy("botany").Care is {Water:0,Minutes:60},"Pflegegrenzen überstehen Abbruch und Rücksetzen");  // ↳ Aktive Werte direkt am Hof ablesen.
        Hit("Zur Tagesplanung");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die sichtbare Begründung am tatsächlichen Einstieg prüfen.
        Must(Ui.Proposal is {Available:false} closed&&closed.State.Block.Contains("Pflegegrenzen")&&!Ui.HasAction("Pflegeweg starten")&&!V.Busy,"Kein Auftrag außerhalb der Pflegegrenzen");  // ↳ Keine gesperrte Auswahl bestätigen.
        Hit("Pflegegrenzen prüfen");yield return 0;Litres(Bloom.Measures.Entry(each,Bloom.Unit.Litre));yield return 0;Hit("Grenzen speichern");yield return 0;  // ↳ Genau eine Dosis über den direkten Rückweg freigeben.
        Hit("Zum Spielmenü");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Gespeicherte Grenze im neu eingelesenen Hof verwenden.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;Hit("Pflegewege vergleichen");yield return 0;yield return 0;  // ↳ Einen echten neuen Vergleich aufrufen.
        Must(V.Policy("botany").Care==new CareRouteLimits(each,60)&&Ui.Proposal is {Available:true} pick&&pick.State.Options.All(o=>o.Id!="all")&&!V.Busy,"Nur erlaubte Teilwege vor Bestätigung");  // ↳ Keine Gesamtrunde im Modell- oder Handvorschlag.
        Hit("Pflegeweg starten");yield return 0;Must(V.Player.Jobs.Count(j=>j.Tool=="water"&&j.NeedCap==each&&j.DoseLitres==0)==1,"Ein gebundener Gießauftrag");  // ↳ Die normale Zustimmung startet genau eine begrenzte Bedarfsaufgabe.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();Desk.Text=text;  // ↳ Den vollständigen Arbeitsweg nach dem Laden abschließen.
        Must(V.F.Tiles.Count(V.Game.Wet)==1&&stock-V.S.Water.Can-V.S.Water.Well==each,"Genau eine bestätigte Einzelgabe");  // ↳ Wasser und tatsächliche Versorgung am Ende abgleichen.
        Open("jobs");yield return 0;Hit("Morgenrunde");yield return 0;  // ↳ Auch bei gespeicherten Grenzen die übrigen Beete manuell bedienen.
        Must(Ui.Widget<OptionButton>("care.water").Selected==(int)CareWater.Bedarf&&Ui.HasAction("Runde starten"),"Handrunde nach den Grenzen");  // ↳ Das unabhängige Gießfeld bleibt nach der KI-Ansicht erreichbar.
        Hit("Runde starten");yield return 0;Drain();Must(V.F.Tiles.All(V.Game.Wet)&&stock-V.S.Water.Well-V.S.Water.Can==all.Water,"Manuelle Restpflege ohne zusätzliche Sperre");  // ↳ Die freie Restmenge vollständig und genau einmal verwenden.
        GD.Print("OK PFLEGEWEGRECHT · 120 % Schrift, ungültige Liter, Nullgrenze, Rückweg, Abbruch, Teilrunde und eine Gießgabe nach Laden");  // ↳ Einen eigenen sichtbaren Nachweis ausgeben.
    }  // ↳ Ende der Freigabeprobe.
    IEnumerable<int> TourPermissionChecks(){  // ↳ Im eigenen Hof über die Bedienelemente der Bereiche steuern.
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Frische Marktbedingungen.
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand für Tour");Stock("apple",3);Stock("radish",3);  // ↳ Zwei Waren für echte Dorfwege.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Bereiche");yield return 0;  // ↳ Kein Modell erforderlich.
        foreach(int frame in Module("Bloom Social","relations"))yield return frame;  // ↳ Zustimmung für die Aussprache sichtbar ändern.
        Choose("mind.right",0);yield return 0;Must(!V.Policy("relations").CanOrder,"Aussprache nur lesen");  // ↳ Keine Änderung der Beziehung.
        Choose("mind.right",2);yield return 0;Must(V.Policy("relations").CanOrder,"Aussprache wieder frei");  // ↳ Nur nach ausdrücklicher Wahl.
        foreach(int frame in Module("Bloom Logistics","logistics"))yield return frame;  // ↳ Eigenes Profil für Verkaufstouren.
        Hit("Tourgrenzen");yield return 0;Ui.AuditPremium();  // ↳ Vollständiger Zugriff ohne überlappende Schaltflächen.
        Ui.Widget<SpinBox>("tour.load.number").Value=1;yield return 0;  // ↳ Echte Mengenobergrenze.
        Ui.Widget<SpinBox>("tour.time.number").Value=180;yield return 0;  // ↳ Rückkehrbudget in Spielminuten.
        var minimum=Ui.Widget<LineEdit>("tour.minimum.number");minimum.Text="99999,00";minimum.EmitSignal(LineEdit.SignalName.TextChanged,minimum.Text);yield return 0;  // ↳ Den Eurobetrag eingeben, der Schieberegler zählt einzelne Cent.
        Ui.Widget<CheckButton>("tour.buyer.2").ButtonPressed=false;yield return 0;Hit("Grenzen speichern");yield return 0;  // ↳ Alles gemeinsam speichern.
        Must(V.Policy("logistics").Tour is {Units:1,Minutes:180,Minimum:99999,Excluded:1},"Alle Tourgrenzen gespeichert");  // ↳ Keine Übernahme im anderen Modul.
        Hit("Bereich zurücksetzen");yield return 0;Hit("Tourgrenzen");yield return 0;Hit("Ohne Grenzen");yield return 0;Hit("Abbrechen");yield return 0;  // ↳ Erhalt bei Rücksetzen und abgebrochenem Entwurf.
        Hit("Zur Tagesplanung");yield return 0;yield return 0;  // ↳ Aus demselben Profil direkt zur gesperrten Auswahl.
        Must(Ui.Proposal is {Available:false} denied&&denied.State.Block.Contains("Tourgrenzen")&&!Ui.HasAction("Tour starten"),"Tour ohne Freigabe");  // ↳ Sichtbarer Grund.
        Hit("Bereiche");yield return 0;Hit("Tourgrenzen");yield return 0;Hit("Ohne Grenzen");yield return 0;Hit("Grenzen speichern");yield return 0;  // ↳ Erst jetzt freigeben.
        Hit("Zur Tagesplanung");yield return 0;yield return 0;  // ↳ Erneut mit derselben Ware vergleichen.
        Must(Ui.HasAction("Tour starten")&&!V.Busy&&V.Stock==6&&V.Policy("logistics").Tour==null,"Keine automatische Fahrt");  // ↳ Handbestätigung bleibt nötig.
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Zum folgenden unabhängigen Hof zurückkehren.
        GD.Print("OK TOURRECHTE · Aussprache, Empfänger, Zeit und Erlös, Rücknahme, sichtbare Sperre und Auswahl ohne Buchung");  // ↳ Nutzerweg ohne private Angaben.
    }  // ↳ Unabhängige Freigabeprüfung.
    IEnumerable<int> MindChecks(){  // ↳ Definiert MindChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        if(RequestedFormat() is {} requested)foreach(int frame in UseFormat(requested))yield return frame;  // ↳ Prüft die Gebotsansicht auf Wunsch auch in der kleinsten vorgesehenen Fenstergröße.
        foreach(var step in ContractBidChecks())yield return step;  // ↳ Vor dem nächsten unabhängigen Marktgespräch den Abholbedarf prüfen.
        foreach(var step in SetupConsentChecks())yield return step;  // ↳ Beginnt vor der ersten Freigabe im eigenen Prüfverzeichnis.
        foreach(var step in ContractMemoryChecks())yield return step;  // ↳ Getrennter Betrieb ohne Modellzugriff.
        foreach(var step in FarmOfferChecks())yield return step;  // ↳ Den eigenständigen Preisweg im Talgeschehen vor den Logistikrechten prüfen.
        foreach(var step in TourPermissionChecks())yield return step;  // ↳ Tourgrenzen und Aussprache vor dem ersten Einzelgebot prüfen.
        foreach(var step in CarePermissionChecks())yield return step;  // ↳ Pflegeweg einschließlich Mengenwahl und echtem Auftrag im Spiel prüfen.
        foreach(var step in HealthAccessChecks())yield return step;  // ↳ Die Diagnosefreigabe über die Spieloberfläche prüfen.
        foreach(var step in PriceAdviceChecks())yield return step;  // ↳ Den Empfehlungsweg von der anschließenden verbindlichen Zusage trennen.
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
        var scripted=new ScriptedMind(_=>null);  // ↳ Wählt nur eine erlaubte Kennung aus der vorbereiteten Frage
        Ui.UseProbe(scripted,new MachineLoad(0,0));  // ↳ Sperrt den Testdienst bereits vor der Einreihung
        Hit("Verhandeln "+partner);yield return 0;  // ↳ Öffnet die reguläre Verhandlung mit absichtlich knapper Reserve
        for(int i=0;i<120&&Ui.SuggestionPending;i++)yield return 0;  // ↳ Wartet nur über weitere Spielbilder auf einen Abschluss
        Must(!Ui.SuggestionPending&&scripted.Calls==0&&Ui.TalkNote.StartsWith("Arbeitsspeicher knapp",StringComparison.Ordinal),"Lastsperre im Gespräch");  // ↳ Die gesetzte Grenze muss auch für das Gespräch gelten
        Hit("Zurück zu den Geboten");yield return 0;  // ↳ Verwirft die erste Runde ohne Buchung
        Ui.UseLoad(new(.1,4096,512,.1));  // ↳ Gibt nur dem Prüfdienst eine ausreichende Reserve
        Hit("Verhandeln "+partner);yield return 0;  // ↳ Öffnet bei unverändertem Hof dasselbe Angebot
        for(int i=0;i<120&&Ui.SuggestionPending;i++)yield return 0;  // ↳ Der Prüfdienst läuft wie im Spiel außerhalb des Eingabefadens
        Must(!Ui.SuggestionPending&&scripted.Calls==1&&Ui.TalkNote=="Lokales Modell · geprüft","Prüfdienst im Gespräch");  // ↳ Der reale Standarddienst darf keinen Auftrag erhalten
        Hit("Zurück zu den Geboten");yield return 0;Ui.EndProbe();  // ↳ Beendet die getrennte Probe vor der klassischen Preisprüfung
        Must(pristine.SequenceEqual(ValleyStore.Encode(V)),"Geprüfte Angebote ohne Buchung");  // ↳ Das Lesen beider Angebote ändert keine Hofdaten
        GD.Print("OK GESPRÄCHSDIENST · Lastsperre, ein Aufruf des Prüfdienstes, Rückkehr ohne Buchung");  // ↳ Markiert die isolierte Gegenprobe
        Hit("Verhandeln "+partner);yield return 0;yield return 0;  // ↳ Öffnet die erste Gesprächsrunde ohne Modellzugriff.
        var draft=Ui.Widget<LineEdit>("talk.price");  // ↳ Bereitet einen noch nicht abgeschickten Wunschpreis vor.
        draft.Text="3,50";draft.EmitSignal(LineEdit.SignalName.TextChanged,draft.Text);yield return 0;  // ↳ Ändert nur das Eingabefeld.
        int controls=Ui.AuditPremium();  // ↳ Prüft die Schaltfläche neben dem Gesamtpreis.
        Hit("Preis erklären");yield return 0;yield return 0;  // ↳ Öffnet die Erklärung der noch unveränderten ersten Antwort.
        controls+=Ui.AuditPremium();  // ↳ Prüft die Rückwege bei ausgeblendeter Eingabe.
        var first=Ui.TalkPriceView;  // ↳ Liest die tatsächlich dargestellten Zeilen.
        Must(first.Count>1&&first[^1].Amount>3.50m&&first.Sum(p=>p.Amount)==2*first[^1].Amount&&!Ui.HasAction("Lieferung zusagen"),"Ungesendeter Entwurf ersetzt kein Gebot");  // ↳ Der Entwurf darf die Antwort weder ändern noch bestätigen.
        Must(Ui.ProposedDifference==null,"Kein voriges Angebot in Runde eins");  // ↳ Die noch ungesendete Eingabe liefert keinen Vergleich.
        Hit("Zum Gespräch");yield return 0;yield return 0;  // ↳ Wechselt zurück in dieselbe Runde.
        Must(Ui.Widget<LineEdit>("talk.price").Text=="3,50","Preiswunsch bleibt beim Lesen erhalten");  // ↳ Schützt die noch nicht abgeschickte Eingabe.
        Hit("Gegenangebot");yield return 0;yield return 0;  // ↳ Übermittelt den Wunsch erst mit dem regulären Befehl.
        Hit("Preis erklären");yield return 0;yield return 0;  // ↳ Öffnet die neu ausgewählte Antwort.
        var next=Ui.TalkPriceView;  // ↳ Die Erklärung muss nun den vereinbarten Wunschpreis enthalten.
        Must(next.Count(p=>p.Label=="Wunschpreis")==1&&next[^1].Amount==3.50m&&next.Sum(p=>p.Amount)==7m,"Zwei Äpfel zu je 3,50 €");  // ↳ Verlangt den Wunschpreis genau einmal vor der weiteren Menge.
        Must(Ui.ProposedDifference==7m-first.Sum(p=>p.Amount)&&Ui.ProposedDifference<0&&V.Experience(partner)==null,"Unverbindliche Differenz für beide Stücke");  // ↳ Weder Zahlungen noch Gesprächsabschlüsse aus der Vorschau ableiten.
        Hit("Zurück zu den Geboten");yield return 0;yield return 0;  // ↳ Schließt das Gespräch ohne Zusage oder Absage.
        Must(Ui.TalkPriceView.Count==0&&pristine.SequenceEqual(ValleyStore.Encode(V)),"Preiszeilen ohne Buchung und ohne Erinnerung");  // ↳ Kontrolliert den unveränderten Hof und die geleerte Ansicht.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("bids… auf 1
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;  // ↳ Initialisiert who mit V.Bids(stall,"apple",1,1,0).First(b=>b…
        var cash=V.F.Money;var wallet=V.S.People[who].Wallet;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Verhandeln "+who);yield return 0;  // ↳ Ruft Hit mit "Verhandeln "+who auf
        var unchanged=ValleyStore.Encode(V);var field=Ui.Widget<LineEdit>("talk.price");  // ↳ Eine offene Eingabe von einem abgesendeten Wunsch unterscheiden.
        field.Text="0,01";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;  // ↳ Ein extrem niedriger ungesendeter Entwurf.
        Hit("Andere Gebote");yield return 0;controls+=Ui.AuditPremium();  // ↳ Alle sichtbaren Alternativen über die Bedienung prüfen.
        var competitor=Ui.OtherOffers!.First();  // ↳ Echte erreichbare Alternative aus der gezeichneten Reihenfolge.
        Must(competitor.Actor!=who&&competitor.Bid.Total>.01m&&!Ui.HasAction("Lieferung zusagen"),"Eigene Erstgebote ohne Entwurf");  // ↳ Das Feld hat noch keinen Einfluss.
        for(int visit=0;visit<2;visit++){  // ↳ Erst abbrechen und dann den zweiten Haushalt wählen.
            Hit("Mitbieten "+competitor.Actor);yield return 0;controls+=Ui.AuditPremium();  // ↳ Bedienung bei größerer Schrift prüfen.
            var amount=Ui.Widget<LineEdit>("pair.price");  // ↳ Eigenes Feld ohne Übernahme der ungesendeten Eingabe.
            Must(amount.Text==""&&!Ui.HasAction("Beide fragen"),"Leerer Wunschpreis beim Mitbieten");  // ↳ Kein heimlicher Preisversand.
            foreach(string value in new[]{"3,555","199"}){  // ↳ Ungültiger Bruchteil vor dem gültigen Preis.
                amount.Text=value;amount.EmitSignal(LineEdit.SignalName.TextChanged,value);yield return 0;  // ↳ Echte Änderung im Eingabefeld.
                Must(Ui.HasAction("Beide fragen")==(value=="199"),"Preis beim Mitbieten");  // ↳ Keine eigenmächtige Rundung.
            }  // ↳ Nur eine bestätigte Eingabe senden.
            Hit("Beide fragen");yield return 0;controls+=Ui.AuditPremium();  // ↳ Zwei unabhängig berechnete Antworten.
            var pair=Ui.BidPair!;  // ↳ Genau die sichtbaren Beträge weiterprüfen.
            Must(pair.Current.Request.Actor==who&&pair.Rival.Request.Actor==competitor.Actor&&pair.Rival.Request.Previous==competitor.Bid.Unit&&  // ↳ Bisheriger Preis des zweiten Käufers.
                !Ui.HasAction("Lieferung zusagen")&&unchanged.SequenceEqual(ValleyStore.Encode(V)),"Zwei unverbindliche Gebote");  // ↳ Keine Ware gebunden.
            if(visit==0){Hit("Vergleich schließen");yield return 0;Must(Ui.BidPair==null&&Ui.OtherOffers!=null,"Vergleich abgebrochen");continue;}  // ↳ Erneut aus den Erstgeboten wählen.
            Hit("Gespräch wählen "+competitor.Actor);yield return 0;Hit("Preis erklären");yield return 0;  // ↳ Gewählten Betrag im normalen Gespräch nachrechnen.
            Must(Ui.TalkPriceView.Sum(p=>p.Amount)==pair.Rival.Price.Total&&Ui.ProposedDifference==pair.Rival.Price.Total-competitor.Bid.Total&&  // ↳ Nur der eigene Vorpreis.
                unchanged.SequenceEqual(ValleyStore.Encode(V)),"Gewähltes Mitgebot ohne Buchung");  // ↳ Auch die Auswahl bleibt unverbindlich.
            Hit("Zurück zu den Geboten");yield return 0;Hit("Verhandeln "+who);yield return 0;  // ↳ Ursprünglichen Einzelvergleich neu beginnen.
            field=Ui.Widget<LineEdit>("talk.price");field.Text="0,01";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;  // ↳ Individueller Entwurf.
            Hit("Andere Gebote");yield return 0;  // ↳ Den vorhandenen Wechselweg weiterhin prüfen.
        }  // ↳ Die Eingabe bleibt von der direkten Zusage getrennt.
        GD.Print("OK MITGEBOT 3D · Centprüfung, Abbruch, zwei Haushalte, Auswahl und Preisnachweis ohne Lieferung");  // ↳ Keine persönlichen Daten ausgeben.
        Hit("Zum Gespräch");yield return 0;Must(Ui.Widget<LineEdit>("talk.price").Text=="0,01","Entwurf beim Vergleich erhalten");  // ↳ Auch ein Abbruch der Auswahl ist möglich.
        Hit("Andere Gebote");yield return 0;Hit("Haushalt wechseln "+competitor.Actor);yield return 0;yield return 0;  // ↳ Die gewünschte Gegenpartei ausdrücklich öffnen.
        Must(Ui.OtherOffers==null&&Ui.Widget<LineEdit>("talk.price").Text!="0,01","Sichtbarer Wechsel ohne fremden Preisentwurf");  // ↳ Die übermittelte Vorgabe bleibt maßgeblich.
        Hit("Preis erklären");yield return 0;  // ↳ Der neue Stückpreis muss nachvollziehbar bleiben.
        Must(Ui.TalkPriceView.Sum(p=>p.Amount)==competitor.Bid.Total&&unchanged.SequenceEqual(ValleyStore.Encode(V)),"Wechsel ohne Zusage und Buchung");  // ↳ Rechenweg am neuen Haushalt prüfen.
        GD.Print("OK GEBOTSVERGLEICH · Erstgebot, ungesendeter Preis, Rückkehr, gewählter Haushalt und Betrag ohne Buchung");  // ↳ Keine Bewohnerdaten ins Protokoll aufnehmen.
        Hit("Zurück zu den Geboten");yield return 0;Must(V.Experience(who)==null,"Unverbindliche Auskunft");  // ↳ Löst „Zurück zu den Geboten“ im Test aus
        Hit("Verhandeln "+who);yield return 0;  // ↳ Ruft Hit mit "Verhandeln "+who auf
        Hit("Preis erklären");yield return 0;var priorTotal=Ui.TalkPriceView.Sum(p=>p.Amount);  // ↳ Den tatsächlichen Vergleichsbetrag aus der Preisaufschlüsselung lesen.
        Hit("Zum Gespräch");yield return 0;  // ↳ Der einzelne Apfel hat eine eigene Vergleichsbasis.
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
        var refusal=V.Brain.Prepare(new(NeighbourBid.Key,who,stall,"apple",1,1,199m))!;  // ↳ Derselbe Haushalt bietet weniger als den ausdrücklich gewählten Wunschpreis.
        Must(refusal.Available&&V.Brain.Decline(refusal).Ok,"Eigene Absage ohne Übergabe");  // ↳ Eine echte Ablehnung statt einer unverbindlichen Vorschau merken.
        var receiptSave=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(receiptSave));yield return 0;  // ↳ Nach dem Laden die damaligen Beträge ohne neue Preiswahl anzeigen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;  // ↳ Ruft Open mit "options" auf
        Choose("memory.actor",who-2);yield return 0;controls+=Ui.AuditPremium();  // ↳ Prüft die Bedienflächen nach der Haushaltswahl.
        var recent=V.Experience(who)!.Recent;var paid=Hud.MemoryReceipt(recent[1]);var declined=Hud.MemoryReceipt(recent[0]);  // ↳ Die spätere Absage steht zuerst.
        Must(paid.Price.Contains("Wunsch 3,50 €")&&paid.Price.Contains("Gebot 3,50 €")&&paid.Result.Contains("Bezahlt")&&  // ↳ Unterscheidet Wunsch, gebotenen Stückpreis und Zahlung.
            paid.Result.EndsWith("Erlös 3,50 €")&&declined.Price.Contains("Wunsch 199,00 €")&&declined.Price.Contains("Gebot "+Bloom.Euro.Show(refusal.Pick!.Unit))&&  // ↳ Der nicht angenommene Betrag bleibt als Gebot sichtbar.
            declined.Result.EndsWith("Erlös 0,00 €")&&declined.Result.Contains("Von dir abgelehnt")&&receiptSave.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Lesen verändert weder Gedächtnis noch Kasse.
            "Preisvergleich mit eigener Absage ohne fiktiven Erlös");  // ↳ Belegt die tatsächliche Abfolge beider Verhandlungen.
        GD.Print("OK GEBOTSRÜCKBLICK · Wunsch und Gebot je Stück, Gesamtgebot, 3,50 € bezahlt, eigene Absage ohne Erlös, nach Laden ohne Änderung");  // ↳ Kennzeichnet die Preisprobe.
        Must(priorTotal>0&&recent[1].PaidDifference==3.50m-priorTotal&&Hud.PaidComparison(recent[1]).Contains(Bloom.Euro.Show(priorTotal))&&  // ↳ Den bezahlten Einzelverkauf mit dem vorherigen Gesamtgebot vergleichen.
            Hud.PaidComparison(recent[0])=="","Realer Preisvergleich nur für bezahlte Übergaben");  // ↳ Die separate Absage ist keine Einnahme.
        GD.Print("OK RUNDENVERGLEICH · Angebot für zwei Stück unbezahlt, Vergleich des Einzelverkaufs nach Übergabe und Laden, Absage ohne Erlös");  // ↳ Der Rückblick ist unabhängig von der Vorschau.
        var search=Ui.Widget<LineEdit>("memory.talks");  // ↳ Die neue Haushaltssuche über das sichtbare Eingabefeld bedienen.
        search.Text="Welche Äpfel wurden bezahlt?";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Eine Zahlung darf keine Absage zeigen.
        Must(Ui.VisibleTalks.Single()==recent[1],"Nur die tatsächlich bezahlte Übergabe");  // ↳ Den genauen Beleg prüfen.
        search.Text="Nicht abgelehnt";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Eine abgesagte Übergabe darf nicht erscheinen.
        Must(Ui.VisibleTalks.Single()==recent[1],"Verneinte Absage im Haushalt");  // ↳ Die gespeicherte Zahlung ist hier der einzige andere Ausgang.
        search.Text="Zeige mir meine abgelehnten Angebote für Äpfel";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Die andere Ergebnisgruppe ansprechen.
        Must(Ui.VisibleTalks.Single()==recent[0]&&receiptSave.SequenceEqual(ValleyStore.Encode(V)),"Absage ohne veränderten Hof");  // ↳ Die Suchfrage ist kein Spielinhalt.
        Choose("memory.actor",who==2?1:0);yield return 0;Must(Ui.VisibleTalks.Count==0&&search.Text=="","Kein Übertrag zum Nachbarn");  // ↳ Beim Wechsel sowohl Treffer als auch Suchtext prüfen.
        Choose("memory.actor",who-2);yield return 0;Must(Ui.VisibleTalks.SequenceEqual(recent),"Ungefilterte Rückkehr");  // ↳ Beide Belege sind noch vollständig.
        GD.Print("OK GESPRÄCHSSUCHE · bezahlte Äpfel oder eigene Absage, leeres Suchfeld beim Haushaltswechsel, keine Speicherung der Frage");  // ↳ Keine tatsächlichen Eingaben protokollieren.
        GD.Print("OK SUCHMERKMALE · Zahlung mit Strafe oder ohne, kein Wechsel durch fremde Käuferangabe, Haushalt ohne Absage");  // ↳ Die Fragen in beiden sichtbaren Ansichten nachweisen.
        Hit("Gespräche vergessen");yield return 0;Hit("Endgültig vergessen");yield return 0;  // ↳ Entfernt beide gespeicherten Gesprächsbelege.
        Must(V.Experience(who)==null&&V.F.Money==cash+3.50m,"Vergessen ohne Rückbuchung");  // ↳ Prüft „Vergessen ohne Rückbuchung“
        Hit("Tagesplanung");yield return 0;Hit("Dorfleben planen");yield return 0;  // ↳ Löst „Tagesplanung“ im Test aus
        Hit("Tagesplan übernehmen");yield return 0;Must(V.DayPlan!=null,"Dorfleben aktiviert");  // ↳ Löst „Tagesplan übernehmen“ im Test aus
        Hit("Pflegewege vergleichen");yield return 0;  // ↳ Löst „Pflegewege vergleichen“ im Test aus
        Hit("Zum Spielmenü");yield return 0;Open("");  // ↳ Löst „Zum Spielmenü“ im Test aus
        GD.Print("OK GESPRÄCHSPREIS 3D · Entwurf erhalten, 2 × 3,50 € ohne Buchung, ein Stück nach Laden bezahlt, ",controls," Bedienflächen ohne Überlagerung");  // ↳ Meldet die eigenständige Prüfung der Anzeige und der abgerechneten Summe.
        GD.Print("OK GESPRÄCH 3D · Geräteauswahl, Freigabe, Rückkehr, Gegenangebot, Lieferung, Laden unterwegs, Haushalt, selektives Vergessen");  // ↳ Gibt "OK GESPRÄCH 3D · Geräteauswahl,… aus
    }  // ↳ Ende von MindChecks
}  // ↳ Ende von Main

public partial class Hud  // ↳ Kontrolliert eine verspätete Profilübernahme ausschließlich im isolierten Prüfspiel.
{  // ↳ Beginn der Prüfzugriffe.
    internal void ExpectSetupReply(ModelEndpoint request){  // ↳ Simuliert nur die ausstehende Profilkopie nach dem Start.
        if(!App.Testing||setup.Busy||setup.Ready||setup.Owned)throw new InvalidOperationException("Nur ohne Dienst im Testhof.");  // ↳ Niemals einen echten Start oder fremden Dienst verändern.
        setupRequest=request;  // ↳ Kein Aufruf von Start, keine Modellanfrage und kein Download.
    }  // ↳ Ende der Vorgabe.
    internal void SendSetupReply(ModelEndpoint? reply,bool owned=true){  // ↳ Eine eigene oder schon vorhandene Dienstmeldung ohne Systemstart prüfen.
        if(!App.Testing)throw new InvalidOperationException();  // ↳ Kein Zugriff außerhalb der Bedienprobe.
        FinishSetup(reply,owned);  // ↳ Dieselbe Unterscheidung wie bei einer echten Startmeldung nutzen.
    }  // ↳ Ende der Ergebnisvorgabe.
    internal bool SetupChoiceKept(ModelEndpoint expected)=>setupRequest==null&&Device==expected&&ReadDevice()==expected;  // ↳ Vergleicht Sitzung, lokale Datei und die weiter bestehende Übernahmeberechtigung.
}  // ↳ Ende der Prüfzugriffe.
