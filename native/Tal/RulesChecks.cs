using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Betriebsregeln im Hofbuch (BP-079.01). Geprüft werden der Weg über die Übersicht, Anlegen mit Auslöser,
    // Grenze und Tageslimit, die gesperrte doppelte Regel, die Meldung zur vollen Stunde in Hofpost und Verlauf,
    // Ruhen und Entfernen, der Stand nach dem Laden, Vorschlag und Bestätigung einer Wasserlieferung, der Wechsel
    // der Arbeitsweise, das Kostenlimit, die Vertretung bei Ausfall, die Saat auf der Einkaufsliste ohne Kauf, der Abbruch
    // eines überholten Vorschlags, das volle Lager mit Verkauf und Einkochen, angesagter Frost mit Vlies und die Regeln für
    // Bedienelemente in allen drei Reitern.
    IEnumerable<int> RulesChecks(){  // ↳ Definiert RulesChecks mit Rückgabetyp IEnumerable<int>
        phase="Betriebsregeln";  // ↳ Setzt phase auf "Betriebsregeln"
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenOverview auf
        Hit("Übersicht Regeln");yield return 0;yield return 0;  // ↳ Löst „Übersicht Regeln“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.RulesTab&&V.FarmRules.Count==0&&V.S.Rules==null,"Leere Regelseite ohne Eintrag im Spielstand");  // ↳ Prüft „Leere Regelseite ohne Eintrag im Spielstand“
        // F1 und Kurzhilfe erklären die Betriebsregeln. Bis zum 23.12. kam dort der Zeitvergleich (BP-136.01).
        Must(Ui.ContextKey=="regeln"&&Ui.ContextTip==Explanation.All["regeln"].Here.Split(". ")[0],"Kurzhilfe der Betriebsregeln · "+Ui.ContextTip);  // ↳ Der erste Schritt unter „Neue Regel“.
        KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zur offenen Seite.
        Must(Ui.Explaining&&Ui.GuideTopic=="regeln","F1 auf den Betriebsregeln · "+Ui.GuideTopic);  // ↳ Das Thema der Regeln.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Hilfe.
        Must(Panel=="ledger"&&!Ui.Explaining&&Ui.ReviewTab==Hud.RulesTab&&Ui.HasAction("Regel anlegen"),"Esc lässt die Betriebsregeln offen");  // ↳ Zurück unter „Neue Regel“.
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()

        // Saatvorrat unter 10 Samen. Der Start hat sechs.
        Hit("Regel Saatvorrat");yield return 0;  // ↳ Löst „Regel Saatvorrat“ im Test aus
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules.Count==1&&V.FarmRules[0] is {Trigger:"seeds",Limit:10,Daily:1,On:true},"Regel angelegt");  // ↳ Prüft „Regel angelegt“
        Must(!Ui.HasAction("Regel anlegen"),"Doppelte Regel gesperrt");  // ↳ Prüft „Doppelte Regel gesperrt“
        // Feuchte unter 40 % mit zwei Meldungen am Tag.
        Hit("Regel Feuchte");yield return 0;  // ↳ Löst „Regel Feuchte“ im Test aus
        Hit("Regel Grenze größer");yield return 0;  // ↳ Löst „Regel Grenze größer“ im Test aus
        Hit("Regel Tag mehr");yield return 0;  // ↳ Löst „Regel Tag mehr“ im Test aus
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules.Count==2&&V.FarmRules[1] is {Trigger:"dry",Limit:40,Daily:2},"Grenze und Tageslimit");  // ↳ Prüft „Grenze und Tageslimit“
        // Kasse unter 45 € aus der zweiten Reihe. Die Grenze setzt sich beim Wechsel auf den Vorschlag zurück.
        Hit("Regel Kasse");yield return 0;  // ↳ Löst „Regel Kasse“ im Test aus
        Hit("Regel Grenze kleiner");yield return 0;  // ↳ Löst „Regel Grenze kleiner“ im Test aus
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Trigger:"cash",Limit:45},"Kassenregel");  // ↳ Prüft „Kassenregel“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()

        // Zur nächsten vollen Stunde meldet sich die Saatregel in Hofpost und Verlauf.
        int notes=V.Notices.Count;  // ↳ Initialisiert notes mit V.Notices.Count
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        // 62 Spielminuten in Schritten von zwei, gleich für jede Tageslänge.
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        V.FlushNotes();  // ↳ Ruft V.FlushNotes auf
        Must(V.RuleLog.Count==1&&V.RuleLog[0].Rule=="r1"&&V.Notices.Count>notes,"Meldung zur vollen Stunde, die Kasse liegt über 45 €");  // ↳ Prüft „Meldung zur vollen Stunde, die Kasse liegt über 45 €“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regel r1 schalten");yield return 0;  // ↳ Löst „Regel r1 schalten“ im Test aus
        Must(!V.FarmRules[0].On,"Regel ruht");  // ↳ Prüft „Regel ruht“
        Hit("Regel r2 entfernen");yield return 0;  // ↳ Löst „Regel r2 entfernen“ im Test aus
        Hit("Regel r3 entfernen");yield return 0;  // ↳ Löst „Regel r3 entfernen“ im Test aus
        Must(V.FarmRules.Count==1&&V.RuleLog.Count==1,"Entfernt, Verlauf bleibt");  // ↳ Prüft „Entfernt, Verlauf bleibt“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()

        // Nach dem Laden stehen Regel und Verlauf wieder da.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Must(V.FarmRules.Count==1&&V.FarmRules[0] is {Id:"r1",On:false}&&V.RuleLog.Count==1&&Ui.HasAction("Regel r1 schalten"),"Nach dem Laden gleich");  // ↳ Prüft „Nach dem Laden gleich“
        Hit("Regeln Übersicht");yield return 0;  // ↳ Löst „Regeln Übersicht“ im Test aus
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab,"Zurück zur Übersicht");  // ↳ Prüft „Zurück zur Übersicht“

        // Zweite Stufe: In einer Trockenzeit fehlen dem Brunnen 15 l. Die Regel schlägt die Lieferung vor.
        var dry=V.S.Dry??=new DryLedger();  // ↳ Initialisiert dry mit V.S.Dry??=new DryLedger()
        dry.Rule=1;dry.Table=60;V.S.Water.Well=12m;  // ↳ Setzt dry.Rule auf 1
        Hit("Übersicht Regeln");yield return 0;yield return 0;  // ↳ Löst „Übersicht Regeln“ im Test aus
        Hit("Regel Brunnen");yield return 0;  // ↳ Löst „Regel Brunnen“ im Test aus
        Hit("Regel Vorschlagen");yield return 0;  // ↳ Löst „Regel Vorschlagen“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules.Count==2&&V.FarmRules[1] is {Id:"r4",Trigger:"well",Limit:20,Mode:"ask",Budget:0},"Vorschlagsregel angelegt");  // ↳ Prüft „Vorschlagsregel angelegt“
        var firstWell=ValleyStore.Encode(V);  // ↳ Die ursprüngliche Vorschlagsprobe danach im gleichen Hof fortsetzen.
        Must(V.AddRule("well",25,1,"auto",10).Ok,"Zweite Brunnenregel mit Kostenlimit");yield return 0;  // ↳ Beide Auslöser treffen zur nächsten vollen Stunde zu.
        decimal beforeWell=V.F.Money;  // ↳ Die Wahl der Reihenfolge muss kostenlos bleiben.
        Hit("Regeln Vorrang");yield return 0;Hit("Vorrang Regel r5");yield return 0;  // ↳ Die jüngere Regel über ihre eigene Zeile auswählen.
        Hit("Regelstufe Sofort");yield return 0;Ui.AuditPremium();  // ↳ Eine spätere Regel bei der nächsten Prüfung zuerst berücksichtigen.
        Must(V.OrderedRules().First().Id=="r5"&&V.F.Money==beforeWell&&V.S.Water.Well==12&&V.RuleOffers.Count==0,"Reihenfolge ohne Sofortkauf");  // ↳ Keine Handlung beim Umstellen der Stufe.
        Hit("Regelstufe Normal");yield return 0;Must(V.OrderedRules().First().Id=="r4","Gleichstand nach Anlagefolge");  // ↳ Die ältere ruhende Regel bleibt außen vor.
        Hit("Regelstufe Hoch");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Den neuen Vorrang vor der Stundenprüfung laden.
        V.Advance(62/Valley.ClockRate);  // ↳ Genau die nächste volle Stunde auslösen.
        Must(V.RuleLog.Last() is {Rule:"r5",Act:"auto",Spent:4.50m}&&V.RuleOffers.Count==0&&V.S.Water.Well==27&&V.F.Money==beforeWell-4.50m,"Eine Lieferung statt zweier Zusagen");  // ↳ Erst den neuen Brunnenstand für die ältere Regel prüfen.
        Ui.OpenRules();yield return 0;Hit("Regeln Verlauf");yield return 0;Ui.AuditPremium();  // ↳ Die ausgeführte Regel im Verlauf zugänglich halten.
        GD.Print("OK REGELRANG 3D · Stufe zurückgenommen, nach Laden zuerst 15 l für 4,50 €, kein zweiter Vorschlag");  // ↳ Die tatsächliche Freigabe und Bezahlung getrennt belegen.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Den Wasservergleich ohne laufende Brunnenregel beginnen.
        var large=new Cell(0,0);var small=new Cell(2,0);var manual=new Cell(4,0);  // ↳ Zwei Ziele und eine unabhängige Handarbeit.
        Must(V.Area("hoe",large,manual).Ok,"Drei Ziele");Drain();Must(V.Area("sow",large,manual,"radish").Ok,"Radieschen");Drain();  // ↳ Den Anspruch aus den eigenen Kulturen berechnen.
        foreach(var tile in V.F.Tiles)tile.Soil.Moisture=tile.Id==V.At(large)!.Id?0:10;  // ↳ Das trockenste Ziel würde zehn Liter benötigen.
        Must(V.Irrigate(manual,manual,1).Ok,"Einen Liter vorab gießen");Drain();var chosen=V.At(small)!.Id;  // ↳ Eine persönliche Gabe bleibt im Tageszähler.
        Must(V.AddRule("dry",40,2,"ask").Ok,"Feuchte ohne Mengenlimit");Ui.OpenRules();yield return 0;Hit("Regeln Vorrang");yield return 0;  // ↳ Über die bestehende Regelseite zum Tageslimit gelangen.
        Hit("Hoflimit 5 l");yield return 0;Ui.AuditPremium();Must(V.CheckRules()==0&&V.S.Water.Daily==1,"Keine verkürzte Gabe");  // ↳ Vier Liter Rest reichen für kein Ziel vollständig.
        Hit("Hoflimit Frei");yield return 0;Must(V.FarmRules.Single().WaterCap==null,"Zurück zum alten Verhalten");  // ↳ Die Wahl lässt sich ohne Buchung zurücknehmen.
        Hit("Hoflimit 10 l");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Den wirksamen Grenzwert vor der ersten Prüfung laden.
        V.Advance((60-V.F.Minutes%60+.1)/Valley.ClockRate);Ui.OpenRules();yield return 0;  // ↳ Bis zur echten nächsten vollen Stunde laufen lassen.
        Must(V.RuleOffers.Single() is {WaterDose:9} waterOffer&&waterOffer.Site==chosen&&V.S.Water.Daily==1,"Neun Liter ohne Buchung anbieten");  // ↳ Die volle kleinere Gabe muss trotz des noch trockeneren Nachbarbeets erreichbar sein.
        Hit($"Vorschlag water {chosen} ausführen");yield return 0;Open("");var originalRoute=ValleyStore.Encode(V);  // ↳ Den bestätigten Auftrag vor dem Tausch sichern.
        LoadWorld(ValleyStore.Decode(originalRoute));Must(V.Order("water",large).Ok,"Handarbeit nach der Regel");Open("jobs");yield return 0;  // ↳ Die zweite Gabe bleibt frei.
        Hit("Gartenroute");yield return 0;Hit("Später");yield return 0;Ui.AuditPremium();  // ↳ Der freie Auftrag vor der Regel überschreitet die Tagesgrenze.
        Must(Ui.BlockReason("Übernehmen")=="Hoflimit von 10 l reicht nicht"&&V.Player.Jobs[0].Id==chosen,"Tausch mit gesperrter Regel");  // ↳ Originale Reihenfolge behalten.
        Hit("Gießmenge");yield return 0;Ui.AuditPremium();  // ↳ Die gleiche Begründung im Mengenfenster zeigen.
        Must(Ui.BlockReason("Übernehmen")=="Hoflimit von 10 l reicht nicht","Hoflimit vor der Mengenwahl");  // ↳ Keinen Brunnenmangel vortäuschen.
        Hit("Liter je Beet");yield return 0;Hit("Übernehmen");yield return 0;  // ↳ Erst die bewusste Wahl gießt später je einen Liter.
        Must(V.Player.Jobs is [{DoseLitres:1,WaterCap:null},{DoseLitres:1,WaterCap:10}]&&V.S.Water.Daily==1,"Grenze am richtigen Stopp");  // ↳ Bestätigung allein verbraucht kein Wasser.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Den geänderten Entwurf aus dem Spielstand abarbeiten.
        Must(V.S.Water.Daily==3,"Beide gewählten Liter statt der übergroßen Gabe");  // ↳ Beide Aufträge einzeln abrechnen.
        GD.Print("OK GRENZROUTE 3D · Tausch und Gießmenge mit Hoflimit, bewusst je ein Liter und Laden");  // ↳ Diese Bedienprobe ergänzt den unberührten Vergleich.
        Open("");LoadWorld(ValleyStore.Decode(originalRoute));yield return 0;Drain();  // ↳ Die ursprüngliche Reihenfolge getrennt prüfen.
        Must(V.S.Water.Daily==10&&V.Game.Wet(V.F.Find(chosen)!)&&!V.Game.Wet(V.F.Find(V.At(large)!.Id)!),"Ganze Gabe innerhalb des Hoflimits");  // ↳ Nur das bestätigte Ziel erhält die neun Liter.
        GD.Print("OK HOFVERBRAUCH 3D · 5 l ohne Teilgabe, freie Rückwahl, 10 l nach Laden mit 1 l von Hand und 9 l aus Vorschlag");  // ↳ Die Bedienprobe von der Kernprobe unterscheiden.
        Open("");LoadWorld(ValleyStore.Decode(firstWell));yield return 0;  // ↳ Die bestehende Abfolge mit Vorschlag und Bestätigung wiederholen.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        Must(V.RuleOffers.Count==1&&V.RuleOffers[0] is {Action:"delivery",Litres:>0}&&V.S.Water.Well<20,"Vorschlag zur vollen Stunde");  // ↳ Prüft „Vorschlag zur vollen Stunde“
        decimal cash=V.F.Money,cost=V.RuleOffers[0].Cost;  // ↳ Legt cash, cost vom Typ decimal an
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Must(Ui.HasAction("Vorschlag delivery 0 ausführen")&&Ui.HasAction("Vorschlag delivery 0 verwerfen"),"Vorschläge vorn");  // ↳ Prüft „Vorschläge vorn“
        Must(Ui.ContextKey=="regeln"&&Ui.ContextTip=="Bestätige einen Vorschlag mit „Ausführen“ oder verwirf ihn mit „×“","Kurzhilfe unter Vorschläge · "+Ui.ContextTip);  // ↳ Mit offenem Vorschlag der Schritt dort (BP-136.01).
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Vorschlag delivery 0 ausführen");yield return 0;yield return 0;  // ↳ Löst „Vorschlag delivery 0 ausführen“ im Test aus
        Must(V.RuleOffers.Count==0&&V.RuleLog[^1].Act=="yes"&&V.S.Water.Well>20&&V.F.Money==cash-cost,"Lieferung bestätigt und bezahlt");  // ↳ Prüft „Lieferung bestätigt und bezahlt“
        // Arbeitsweise in der Liste: Vorschlag, dann selbst bis 10 €, dann wieder melden.
        Hit("Regel r4 Arbeitsweise");yield return 0;  // ↳ Löst „Regel r4 Arbeitsweise“ im Test aus
        Must(V.FarmRules[1] is {Mode:"auto",Budget:10},"Selbst bis 10 €");  // ↳ Prüft „Selbst bis 10 €“
        Hit("Regel r4 Arbeitsweise");yield return 0;  // ↳ Löst „Regel r4 Arbeitsweise“ im Test aus
        Must(V.FarmRules[1] is {Mode:null,Budget:0},"Zurück auf Melden");  // ↳ Prüft „Zurück auf Melden“
        // Neue Regel, die selbst liefern lässt, mit höherem Kostenlimit.
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Selbst");yield return 0;  // ↳ Löst „Regel Selbst“ im Test aus
        Hit("Regel Grenze größer");yield return 0;  // ↳ Löst „Regel Grenze größer“ im Test aus
        Hit("Regel Kosten größer");yield return 0;  // ↳ Löst „Regel Kosten größer“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Id:"r5",Trigger:"well",Limit:25,Mode:"auto",Budget:15},"Selbst mit Kostenlimit");  // ↳ Prüft „Selbst mit Kostenlimit“
        // Saatvorrat kann Saat auf die Einkaufsliste setzen, das Lager schlägt nur vor.
        Hit("Regel Saatvorrat");yield return 0;  // ↳ Löst „Regel Saatvorrat“ im Test aus
        Must(Ui.HasAction("Regel Vorschlagen")&&Ui.HasAction("Regel Selbst"),"Saatvorrat mit Handlung");  // ↳ Prüft „Saatvorrat mit Handlung“
        Hit("Regel Lager");yield return 0;  // ↳ Löst „Regel Lager“ im Test aus
        Must(Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Lager schlägt nur vor");  // ↳ Prüft „Lager schlägt nur vor“
        Hit("Regeln Verlauf");yield return 0;  // ↳ Löst „Regeln Verlauf“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Mode:"auto",Budget:15}&&V.RuleLog.Count(e=>e.Act=="yes")==1,"Arbeitsweisen nach dem Laden");  // ↳ Prüft „Arbeitsweisen nach dem Laden“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Ausfall im Team: Tomke ist morgen krank, Enno ist auf Abruf. Die Regel schlägt die Vertretung vor,
        // die das Fenster Personal vorschlägt, und bucht sie über denselben Befehl.
        var team=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert team mit ValleyStore.Decode(ValleyStore.Encode(V))
        Must(team.Engage("tomke",Contract.Teilzeit).Ok&&team.Finish().Ok,"Tomke eingestellt, Nacht");  // ↳ Prüft „Tomke eingestellt, Nacht“
        team.FlushNotes();team=ValleyStore.Decode(ValleyStore.Encode(team));  // ↳ Ruft team.FlushNotes auf
        team.Employee("tomke")!.Sick=team.F.Day+1;  // ↳ Setzt team.Employee("tomke")!.Sick auf team.F.Day+1
        Must(team.Engage("enno",Contract.Aushilfe).Ok,"Enno auf Abruf");  // ↳ Prüft „Enno auf Abruf“
        LoadWorld(team);yield return 0;  // ↳ Ruft LoadWorld mit team auf
        Must(V.CoverFor(V.Employee("tomke")!) is {Key:"enno"},"Vertretung möglich");  // ↳ Prüft „Vertretung möglich“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Ausfall");yield return 0;  // ↳ Löst „Regel Ausfall“ im Test aus
        for(int i=0;i<6;i++){Hit("Regel Grenze größer");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<6
        Hit("Regel Vorschlagen");yield return 0;  // ↳ Löst „Regel Vorschlagen“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"absent",Limit:36,Mode:"ask",Budget:0},"Ausfallregel angelegt");  // ↳ Prüft „Ausfallregel angelegt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        Must(V.RuleOffers.Count(o=>o.Action=="cover")==1&&V.RuleOffers.Single(o=>o.Action=="cover").Person=="tomke","Vertretung vorgeschlagen");  // ↳ Prüft „Vertretung vorgeschlagen“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Must(Ui.HasAction("Vorschlag cover tomke ausführen")&&Ui.HasAction("Vorschlag cover tomke verwerfen"),"Vertretung unter Vorschläge");  // ↳ Prüft „Vertretung unter Vorschläge“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Vorschlag cover tomke ausführen");yield return 0;yield return 0;  // ↳ Löst „Vorschlag cover tomke ausführen“ im Test aus
        Must(V.StandInBy(V.Employee("tomke")!)?.Key=="enno"&&V.RuleOffers.All(o=>o.Action!="cover"),"Vertretung gebucht");  // ↳ Prüft „Vertretung gebucht“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Liefervertrag über Tomaten, zwei Tage vor der ersten Lieferung und ohne Ware im Lager: Die Vertragsregel aus dem
        // Fenster meldet sich zur nächsten vollen Stunde, nur als Meldung und ohne Buchung.
        var trade=Valley.Create(263);trade.F.Money=200;  // ↳ Initialisiert trade mit Valley.Create(263)
        Must(trade.SignDeal(trade.DealQuote("tomato")).Ok&&trade.Finish().Ok,"Liefervertrag, Nacht");  // ↳ Prüft „Liefervertrag, Nacht“
        trade.FlushNotes();trade=ValleyStore.Decode(ValleyStore.Encode(trade));  // ↳ Ruft trade.FlushNotes auf
        LoadWorld(trade);yield return 0;  // ↳ Ruft LoadWorld mit trade auf
        Must(V.Deal!.Next-V.F.Day==2&&V.DealStock("tomato",V.Deal.Grade)<V.Deal.Units,"Lieferung in zwei Tagen ohne Ware");  // ↳ Prüft „Lieferung in zwei Tagen ohne Ware“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Vertrag");yield return 0;  // ↳ Löst „Regel Vertrag“ im Test aus
        Must(!Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Vertragsregel meldet nur");  // ↳ Prüft „Vertragsregel meldet nur“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"deal",Limit:2,Mode:null,Budget:0},"Vertragsregel angelegt");  // ↳ Prüft „Vertragsregel angelegt“
        string dealRule=V.FarmRules[^1].Id;decimal till=V.F.Money;  // ↳ Initialisiert dealRule mit V.FarmRules[^1].Id
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        Must(V.RuleLog.Any(e=>e.Rule==dealRule&&e.Day==V.F.Day&&e.Act==null&&e.Text.Contains("in 2 Tagen fällig",StringComparison.Ordinal))&&  // ↳ Prüft „Fehlende Vertragsware gemeldet“
            V.F.Money==till&&V.Deal.Done==0,"Fehlende Vertragsware gemeldet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        var expiring=Valley.Create(263);expiring.F.Money=200;  // ↳ Die Ware ist heute vollständig da, hält aber nicht bis zur Abholung.
        const string crop="tomato";int until=Valley.ShelfLife(crop);  // ↳ Ab Tag eins endet die normale Haltbarkeit an diesem Tag.
        int wanted=expiring.DealQuote(crop).Units;  // ↳ Die echte vereinbarte Menge vorhalten.
        for(int i=0;i<wanted;i++){  // ↳ Freie Hauschargen in der geforderten Güte.
            expiring.F.Bag[crop][1]++;  // ↳ Jede Tomate im Haus wird durch eine Charge belegt.
            expiring.S.Lots.Add(new(expiring.F.Next++,crop,1,1,1,until));  // ↳ Kein Lagerplatz und kein Stück werden doppelt gezählt.
        }  // ↳ Ende der ersten Ernte.
        while(expiring.F.Day<until+1-Valley.DealLead)Must(expiring.Finish().Ok,"Tag vor Vertragsbeginn");  // ↳ Die Abholung liegt genau einen Tag nach dem Verfall.
        Must(expiring.SignDeal(expiring.DealQuote(crop,new(1,7))).Ok&&expiring.Finish().Ok,"Zwei Tage bis zum Verfallstermin im Vertrag");  // ↳ Den regulären Vorlauf der Regel erreichen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(expiring)));yield return 0;  // ↳ Die Haltbarkeit muss auch nach Laden gelten.
        Ui.OpenRules();yield return 0;yield return 0;Hit("Regeln Neue Regel");yield return 0;  // ↳ Über das Fenster eine reine Meldung anlegen.
        Hit("Regel Vertrag");yield return 0;Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Den vorgeschlagenen Vorlauf von zwei Tagen übernehmen.
        Open("");yield return 0;for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Die nächste volle Stunde löst die echte Regel aus.
        Must(V.DealStock(crop,1)==wanted&&V.RuleLog.Count==1&&V.RuleLog.Single().Text.Contains($"Bis Tag {until+1} halten ohne weitere Kühlung 0 von {wanted}"),  // ↳ Geprüft wird die terminbezogene Meldung trotz vollständig vorhandenem Vorrat.
            "Haltbarkeit vor dem Abholabend in der Vertragsregel");  // ↳ Der Tagesbestand allein darf den Hinweis nicht unterdrücken.
        var contractView=ValleyStore.Encode(V);Ui.OpenOverview();yield return 0;yield return 0;  // ↳ Ohne weitere Buchung zum Fristenplan wechseln.
        Hit("Übersicht Lieferungen");yield return 0;yield return 0;Hit("Vertrag je Abend");yield return 0;  // ↳ Der Sprung führt zur selben fehlenden Lieferung.
        Must(Ui.DealByEvening&&Ui.DealRows.Single().Evening.Missing==wanted&&contractView.SequenceEqual(ValleyStore.Encode(V)),  // ↳ Der Hinweis verändert weder Waren, Vertrag noch Geld.
            "Abendplan und Vorwarnung stimmen nach Laden überein");  // ↳ Kein Unterschied zwischen Regel und Spielansicht.
        regions+=Ui.AuditPremium();Open("");yield return 0;  // ↳ Abschließend die Bedienflächen des Vertragssprungs kontrollieren.
        GD.Print("OK VERTRAGSFRISCHE IM SPIEL · 6 im Haus, 0 bis zum Abholabend haltbar · Regel im Fenster, volle Stunde, Sprung zum Abendplan");  // ↳ Kennzeichnet die vollständige Bedienprobe.

        // Saatvorrat mit Vorschlag: Ein Beet Radieschen und weniger als 10 Samen. Die Regel schlägt Radieschen für die
        // Einkaufsliste vor, „Ausführen“ schreibt sie dorthin, gekauft wird erst im Fachmarkt.
        var garden=Valley.Create(263);garden.F.Money=200;  // ↳ Initialisiert garden mit Valley.Create(263)
        bool sown=false;  // ↳ Initialisiert sown mit false
        for(int z=0;z<=12&&!sown;z+=2)for(int x=-2;x<=12&&!sown;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&!sown
            var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!garden.Order("hoe",c).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !garden.Order("hoe",c).Ok
            for(int i=0;garden.Busy&&i<4000;i++)garden.Advance(.4);  // ↳ Wiederholt den Schritt, solange garden.Busy&&i<4000
            Must(garden.Order("sow",c,"radish").Ok,"Radieschen gesät");  // ↳ Prüft „Radieschen gesät“
            for(int i=0;garden.Busy&&i<4000;i++)garden.Advance(.4);  // ↳ Wiederholt den Schritt, solange garden.Busy&&i<4000
            sown=true;  // ↳ Setzt sown auf true
        }  // ↳ Ende von Zählschleife
        Must(sown&&garden.Finish().Ok,"Beet, Nacht");  // ↳ Prüft „Beet, Nacht“
        garden.FlushNotes();garden=ValleyStore.Decode(ValleyStore.Encode(garden));  // ↳ Ruft garden.FlushNotes auf
        LoadWorld(garden);yield return 0;  // ↳ Ruft LoadWorld mit garden auf
        Must(V.F.Seeds.Values.Sum()<10&&(V.S.Retail?.List.Count??0)==0,"Weniger als 10 Samen, leere Einkaufsliste");  // ↳ Prüft „Weniger als 10 Samen, leere Einkaufsliste“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Saatvorrat");yield return 0;  // ↳ Löst „Regel Saatvorrat“ im Test aus
        Hit("Regel Vorschlagen");yield return 0;  // ↳ Löst „Regel Vorschlagen“ im Test aus
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"seeds",Limit:10,Mode:"ask",Budget:0},"Saatregel mit Vorschlag angelegt");  // ↳ Prüft „Saatregel mit Vorschlag angelegt“
        decimal purse=V.F.Money;int stock=V.F.Seeds.Values.Sum();  // ↳ Initialisiert purse mit V.F.Money
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        var seedOffer=V.RuleOffers.SingleOrDefault(o=>o.Action=="list");  // ↳ Initialisiert seedOffer mit V.RuleOffers.SingleOrDefault(o=>o.Action=…
        Must(seedOffer is {Item:"radish",Units:>0,Cost:0},"Saat vorgeschlagen");  // ↳ Prüft „Saat vorgeschlagen“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Must(Ui.HasAction("Vorschlag list 0 ausführen")&&Ui.HasAction("Vorschlag list 0 verwerfen"),"Saatvorschlag unter Vorschläge");  // ↳ Prüft „Saatvorschlag unter Vorschläge“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Vorschlag list 0 ausführen");yield return 0;yield return 0;  // ↳ Löst „Vorschlag list 0 ausführen“ im Test aus
        Must(V.S.Retail?.List.SingleOrDefault(l=>l.Key=="radish")?.Units==seedOffer!.Units&&V.F.Money==purse&&V.F.Seeds.Values.Sum()==stock&&  // ↳ Prüft „Saat auf der Einkaufsliste, nichts gekauft“
            V.RuleOffers.All(o=>o.Action!="list")&&V.RuleLog[^1].Act=="yes","Saat auf der Einkaufsliste, nichts gekauft");  // ↳ Ruft V.RuleOffers.All mit o=>o.Action!="list" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Abbruch: Liegt inzwischen genug Saat im Vorrat, führt „Ausführen“ nichts aus, und zur nächsten vollen Stunde
        // entfällt der Vorschlag mit Eintrag im Verlauf.
        Must(V.SaveBasket([]).Ok&&V.AddRule("seeds",V.F.Seeds.Values.Sum()+2,1,"ask").Ok,"Zweite Saatregel, leere Liste");  // ↳ Prüft „Zweite Saatregel, leere Liste“
        string late=V.FarmRules[^1].Id;int enough=V.FarmRules[^1].Limit;  // ↳ Initialisiert late mit V.FarmRules[^1].Id
        for(int i=0;i<31&&V.RuleOffers.All(o=>o.Rule!=late);i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleOffers.All(o=>o.Rule!=late)
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="list") is {Item:"radish"} fresh&&fresh.Rule==late,"Neuer Saatvorschlag");  // ↳ Prüft „Neuer Saatvorschlag“
        while(V.F.Seeds.Values.Sum()<enough){  // ↳ Wiederholt den Block, solange V.F.Seeds.Values.Sum()<enough
            Must(V.Buy("radish",1).Ok,"Saat von Hand gekauft");  // ↳ Prüft „Saat von Hand gekauft“
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
        }  // ↳ Ende von while-Schleife
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Vorschlag list 0 ausführen");yield return 0;yield return 0;  // ↳ Löst „Vorschlag list 0 ausführen“ im Test aus
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="list")?.Rule==late&&(V.S.Retail?.List.Count??0)==0,"Überholter Vorschlag nicht ausgeführt");  // ↳ Prüft „Überholter Vorschlag nicht ausgeführt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31&&V.RuleOffers.Any(o=>o.Rule==late);i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleOffers.Any(o=>o.Rule==late)
        Must(V.RuleOffers.All(o=>o.Rule!=late)&&V.RuleLog.Any(e=>e.Rule==late&&e.Act=="no"&&e.Text.StartsWith("Vorschlag entfällt: Im Vorrat liegen inzwischen",StringComparison.Ordinal)),  // ↳ Prüft „Überholter Vorschlag zur vollen Stunde entfallen“
            "Überholter Vorschlag zur vollen Stunde entfallen");  // ↳ Übergibt "Überholter Vorschlag zur vollen Stunde…
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Volles Lager: Gurken belegen über 90 %. Ohne Küche schlägt die Lagerregel vor, so viele zu verkaufen, wie ein Gang
        // trägt, und „Ausführen“ verkauft über denselben Weg wie von Hand zum genannten Preis. Selbst ist dort gesperrt.
        static void Fill(Valley v){  // ↳ Definiert die lokale Funktion Fill
            int most=Planting.For(Valley.Content.Goods["cucumber"],1).Yield;  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods…
            while(v.Stock*100<92*v.Capacity){  // ↳ Wiederholt den Block, solange v.Stock*100<92*v.Capacity
                bool bag=v.F.Free(false)==0;int n=Math.Min(most,v.F.Free(bag));  // ↳ Initialisiert bag mit v.F.Free(false)==0
                (bag?v.F.Bag:v.F.House)["cucumber"][1]+=n;  // ↳ Ergänzt (bag?v.F.Bag:v.F.House)… um n
                v.S.Lots.Add(new(v.F.Next++,"cucumber",1,n,v.F.Day,v.F.Day+Valley.ShelfLife("cucumber")-1));  // ↳ Ergänzt new(v.F.Next++,"cucumber",1,n,v… in v.S.Lots
            }  // ↳ Ende von while-Schleife
        }  // ↳ Ende von Fill
        var full=Valley.Create(263);full.F.Money=300;  // ↳ Initialisiert full mit Valley.Create(263)
        Fill(full);  // ↳ Ruft Fill mit full auf
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(full)));yield return 0;  // ↳ Ruft LoadWorld auf
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Lager");yield return 0;  // ↳ Löst „Regel Lager“ im Test aus
        Must(Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Lager schlägt nur vor, Selbst gesperrt");  // ↳ Prüft „Lager schlägt nur vor, Selbst gesperrt“
        Hit("Regel Vorschlagen");yield return 0;  // ↳ Löst „Regel Vorschlagen“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"store",Limit:90,Mode:"ask",Budget:0},"Lagerregel mit Vorschlag angelegt");  // ↳ Prüft „Lagerregel mit Vorschlag angelegt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleOffers.Count==0
        var sale=V.RuleOffers.SingleOrDefault(o=>o.Action=="sell");  // ↳ Initialisiert sale mit V.RuleOffers.SingleOrDefault(o=>o.Action=…
        Must(sale is {Item:"cucumber",Grade:1,Units:>1,Price:>0,Cost:0}&&sale.Site==V.Market.Id,"Verkauf vorgeschlagen");  // ↳ Prüft „Verkauf vorgeschlagen“
        decimal earned=V.F.Money;int load=V.Stock;  // ↳ Initialisiert earned mit V.F.Money
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        string sell=$"Vorschlag sell {V.Market.Id} ausführen";  // ↳ Initialisiert sell mit $"Vorschlag sell {V.Market.Id} ausführen"
        Must(Ui.HasAction(sell)&&Ui.HasAction($"Vorschlag sell {V.Market.Id} verwerfen"),"Verkauf unter Vorschläge");  // ↳ Prüft „Verkauf unter Vorschläge“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit(sell);yield return 0;yield return 0;  // ↳ Ruft Hit mit sell auf
        Must(V.RuleOffers.All(o=>o.Action!="sell")&&V.RuleLog[^1].Act=="yes"&&V.Player.Jobs.Any(j=>j.Tool=="sell"),"Verkauf bestätigt");  // ↳ Prüft „Verkauf bestätigt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);  // ↳ Wiederholt den Schritt, solange V.Busy&&i<4000
        Must(V.F.Money==earned+sale!.Price&&V.Stock==load-sale.Units,"Verkauft zum genannten Preis");  // ↳ Prüft „Verkauft zum genannten Preis“

        // Mit eigener Küche schlägt dieselbe Regel vor, Gurken einzukochen, über denselben Befehl wie die Einkochküche.
        var pot=Valley.Create(263);pot.F.Money=300;  // ↳ Initialisiert pot mit Valley.Create(263)
        Must(pot.Build("kitchen",new(4,3)).Ok,"Küche gebaut");  // ↳ Prüft „Küche gebaut“
        int kitchen=pot.S.Workshops.Single().Id;  // ↳ Initialisiert kitchen mit pot.S.Workshops.Single().Id
        Fill(pot);  // ↳ Ruft Fill mit pot auf
        Must(pot.AddRule("store",90,1,"ask").Ok,"Lagerregel in der Küche");  // ↳ Prüft „Lagerregel in der Küche“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(pot)));yield return 0;  // ↳ Ruft LoadWorld auf
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleOffers.Count==0
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="cook") is {Grade:1,Units:>0} cook&&cook.Site==kitchen,"Einkochen vorgeschlagen");  // ↳ Prüft „Einkochen vorgeschlagen“
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit($"Vorschlag cook {kitchen} ausführen");yield return 0;yield return 0;  // ↳ Ruft Hit auf
        Must(V.RuleOffers.All(o=>o.Action!="cook")&&V.RuleLog[^1].Act=="yes"&&V.Player.Jobs.Any(j=>j.Tool=="cook"),"Einkochen vorgemerkt");  // ↳ Prüft „Einkochen vorgemerkt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Angesagter Frost: Vier Freilandbeete wie in der Frostprobe, ein Jahr mit Regen und Wolken, dann klarer Himmel im
        // zweiten Frühling. Die Frostregel schlägt Vlies vor wie das Angebot der Wirkungskette oder legt es selbst bis zum Kostenlimit.
        static Valley? Cold(){  // ↳ Definiert die lokale Funktion Cold
            var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
            bool ok=true;  // ↳ Initialisiert ok mit true
            void Work(Result r){ok&=r.Ok;for(int i=0;v.Busy&&i<4000;i++)v.Advance(.4);}  // ↳ Definiert die lokale Funktion Work
            Work(v.Area("hoe",new(-8,0),new(-2,0)));  // ↳ Ruft Work auf
            var beds=v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();  // ↳ Initialisiert beds mit ein Array aus v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed"…
            while(v.F.Day<56){v.F.Forecast=v.F.Day%3==0?"rain":"cloud";ok&=v.Finish().Ok;}  // ↳ Wiederholt den Block, solange v.F.Day<56
            v.F.Forecast="sun";ok&=v.Finish().Ok;  // ↳ Setzt v.F.Forecast auf "sun"
            string[] crops=["tomato","zucchini","carrot","lettuce"];  // ↳ Initialisiert crops mit ["tomato","zucchini","carrot","lettuce"]
            for(int i=0;i<beds.Length;i++){  // ↳ Wiederholt den Schritt, solange i<beds.Length
                var at=v.By(beds[i])!.At;  // ↳ Initialisiert at mit v.By(beds[i])!.At
                if(v.F.Find(beds[i])!.Weed)Work(v.Order("weed",at));  // ↳ Ruft Work mit v.Order("weed",at) auf, falls v.F.Find(beds[i])!.Weed
                Work(v.Buy(crops[i]));Work(v.Order("sow",at,crops[i]));  // ↳ Ruft Work mit v.Buy(crops[i]) auf
                if(!v.Game.Wet(v.F.Find(beds[i])!))Work(v.Order("water",at));  // ↳ Ruft Work mit v.Order("water",at) auf, falls !v.Game.Wet(v.F.Find(beds[i])!)
            }  // ↳ Ende von Zählschleife
            return ok&&beds.Length==4?v:null;  // ↳ Liefert je nach ok&&beds.Length==4 entweder v oder null
        }  // ↳ Ende von Cold
        var cold=Cold();  // ↳ Initialisiert cold mit Cold()
        Must(cold!=null&&cold.F.Year==2&&cold.FrostTonight.Stage>=2&&cold.F.Tiles.Count(cold.FrostThreat)>=2,"Frost im zweiten Frühling");  // ↳ Prüft „Frost im zweiten Frühling“
        var frosty=ValleyStore.Encode(cold!);  // ↳ Initialisiert frosty mit ValleyStore.Encode(cold!)
        LoadWorld(ValleyStore.Decode(frosty));yield return 0;  // ↳ Ruft LoadWorld auf
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Frost");yield return 0;  // ↳ Löst „Regel Frost“ im Test aus
        Must(Ui.HasAction("Regel Vorschlagen")&&Ui.HasAction("Regel Selbst"),"Frost mit Vorschlag und Selbst");  // ↳ Prüft „Frost mit Vorschlag und Selbst“
        Hit("Regel Vorschlagen");yield return 0;  // ↳ Löst „Regel Vorschlagen“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"frost",Limit:1,Mode:"ask",Budget:0},"Frostregel mit Vorschlag angelegt");  // ↳ Prüft „Frostregel mit Vorschlag angelegt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleOffers.Count==0
        var veil=V.RuleOffers.SingleOrDefault(o=>o.Action=="fleece");  // ↳ Initialisiert veil mit V.RuleOffers.SingleOrDefault(o=>o.Action=…
        var quote=V.FleeceOffer(veil?.Units??1);  // ↳ Initialisiert quote mit V.FleeceOffer(veil?.Units??1)
        Must(veil is {Site:0,Units:>=2}&&veil.Cost==quote.Cost&&quote.Ok,"Vlies vorgeschlagen wie in der Wirkungskette");  // ↳ Prüft „Vlies vorgeschlagen wie in der Wirkungskette“
        decimal fleeceStart=V.F.Money;  // ↳ Initialisiert fleeceStart mit V.F.Money
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Must(Ui.HasAction("Vorschlag fleece 0 ausführen")&&Ui.HasAction("Vorschlag fleece 0 verwerfen"),"Vlies unter Vorschläge");  // ↳ Prüft „Vlies unter Vorschläge“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Vorschlag fleece 0 ausführen");yield return 0;yield return 0;  // ↳ Löst „Vorschlag fleece 0 ausführen“ im Test aus
        Must(V.RuleOffers.Count==0&&V.RuleLog[^1].Act=="yes"&&V.F.Money==fleeceStart-quote.Cost&&quote.Sites.All(V.Fleeced)&&V.FleecePaid==quote.Cost,"Vlies gelegt");  // ↳ Prüft „Vlies gelegt“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Selbst: Das Kostenlimit beginnt bei 15 €. Mit 5 € am Tag legt die Regel Vlies über das gefährdetste Beet.
        LoadWorld(ValleyStore.Decode(frosty));yield return 0;  // ↳ Ruft LoadWorld auf
        Ui.OpenRules();yield return 0;yield return 0;  // ↳ Ruft Ui.OpenRules auf
        Hit("Regeln Neue Regel");yield return 0;  // ↳ Löst „Regeln Neue Regel“ im Test aus
        Hit("Regel Frost");yield return 0;  // ↳ Löst „Regel Frost“ im Test aus
        Hit("Regel Selbst");yield return 0;  // ↳ Löst „Regel Selbst“ im Test aus
        Must(Ui.HasAction("Regel Kosten kleiner")&&Ui.HasAction("Regel Kosten größer"),"Kostenlimit für Vlies");  // ↳ Prüft „Kostenlimit für Vlies“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Regel Kosten kleiner");yield return 0;  // ↳ Löst „Regel Kosten kleiner“ im Test aus
        Hit("Regel Kosten kleiner");yield return 0;  // ↳ Löst „Regel Kosten kleiner“ im Test aus
        Hit("Regel anlegen");yield return 0;yield return 0;  // ↳ Löst „Regel anlegen“ im Test aus
        Must(V.FarmRules[^1] is {Trigger:"frost",Mode:"auto",Budget:5},"Frostregel selbst bis 5 €");  // ↳ Prüft „Frostregel selbst bis 5 €“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        decimal selfStart=V.F.Money;int coldest=V.FleeceOffer(1).Sites[0];  // ↳ Initialisiert selfStart mit V.F.Money
        for(int i=0;i<31&&V.RuleLog.Count==0;i++)V.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31&&V.RuleLog.Count==0
        Must(V.RuleLog.Count>0&&V.RuleLog[^1] is {Act:"auto"} self&&self.Spent==FrostLedger.Fee&&V.F.Money==selfStart-FrostLedger.Fee&&V.Fleeced(coldest),  // ↳ Prüft V.RuleLog.Count>0&&V.RuleLog[^1]…
            "Selbst Vlies über das gefährdetste Beet bis zum Kostenlimit");  // ↳ Übergibt "Selbst Vlies über das gefährdetste Beet…
        GD.Print($"OK BETRIEBSREGELN IM HOFBUCH · F1 und Kurzhilfe erklären Regeln und Vorschläge · anlegen mit Grenze und Tageslimit · doppelte Regel gesperrt · Meldung zur vollen Stunde in Hofpost und Verlauf · ruhen und entfernen · nach dem Laden gleich · Wasserlieferung vorgeschlagen und bestätigt · Arbeitsweise und Kostenlimit · Ausfall mit Vertretung vorgeschlagen und gebucht · fehlende Vertragsware gemeldet · Saat auf die Einkaufsliste vorgeschlagen und bestätigt, ohne Kauf · überholter Vorschlag nicht ausgeführt und entfallen · volles Lager schlägt Verkauf und Einkochen vor, Selbst gesperrt, verkauft zum genannten Preis · Vlies bei Frost vorgeschlagen und gelegt, selbst bis zum Kostenlimit · {regions} Bedienflächen geprüft");  // ↳ Gibt $"OK BETRIEBSREGELN IM HOFBUCH ·… aus
    }  // ↳ Ende von RulesChecks
}  // ↳ Ende von Main
