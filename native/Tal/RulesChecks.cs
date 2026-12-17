using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Betriebsregeln im Hofbuch (BP-079.01, erste Stufe). Geprüft werden der Weg über die Übersicht, Anlegen
    // mit Auslöser, Grenze und Tageslimit, die gesperrte doppelte Regel, die Meldung zur vollen Stunde in
    // Hofpost und Verlauf, Ruhen und Entfernen, die Regeln für Bedienelemente und der Stand nach dem Laden.
    IEnumerable<int> RulesChecks(){
        phase="Betriebsregeln";
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;
        Ui.OpenOverview();yield return 0;yield return 0;
        Hit("Übersicht Regeln");yield return 0;yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.RulesTab&&V.FarmRules.Count==0&&V.S.Rules==null,"Leere Regelseite ohne Eintrag im Spielstand");
        int regions=Ui.AuditPremium();

        // Saatvorrat unter 10 Samen. Der Start hat sechs.
        Hit("Regel Saatvorrat");yield return 0;
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules.Count==1&&V.FarmRules[0] is {Trigger:"seeds",Limit:10,Daily:1,On:true},"Regel angelegt");
        Must(!Ui.HasAction("Regel anlegen"),"Doppelte Regel gesperrt");
        // Feuchte unter 40 % mit zwei Meldungen am Tag.
        Hit("Regel Feuchte");yield return 0;
        Hit("Regel Grenze größer");yield return 0;
        Hit("Regel Tag mehr");yield return 0;
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules.Count==2&&V.FarmRules[1] is {Trigger:"dry",Limit:40,Daily:2},"Grenze und Tageslimit");
        // Kasse unter 45 € aus der zweiten Reihe. Die Grenze setzt sich beim Wechsel auf den Vorschlag zurück.
        Hit("Regel Kasse");yield return 0;
        Hit("Regel Grenze kleiner");yield return 0;
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Trigger:"cash",Limit:45},"Kassenregel");
        regions+=Ui.AuditPremium();

        // Zur nächsten vollen Stunde meldet sich die Saatregel in Hofpost und Verlauf.
        int notes=V.Notices.Count;
        Open("");yield return 0;
        for(int i=0;i<31;i++)V.Advance(1);
        V.FlushNotes();
        Must(V.RuleLog.Count==1&&V.RuleLog[0].Rule=="r1"&&V.Notices.Count>notes,"Meldung zur vollen Stunde, die Kasse liegt über 45 €");
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regel r1 schalten");yield return 0;
        Must(!V.FarmRules[0].On,"Regel ruht");
        Hit("Regel r2 entfernen");yield return 0;
        Hit("Regel r3 entfernen");yield return 0;
        Must(V.FarmRules.Count==1&&V.RuleLog.Count==1,"Entfernt, Verlauf bleibt");
        regions+=Ui.AuditPremium();

        // Nach dem Laden stehen Regel und Verlauf wieder da.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Ui.OpenRules();yield return 0;yield return 0;
        Must(V.FarmRules.Count==1&&V.FarmRules[0] is {Id:"r1",On:false}&&V.RuleLog.Count==1&&Ui.HasAction("Regel r1 schalten"),"Nach dem Laden gleich");
        Hit("Regeln Übersicht");yield return 0;
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.OverviewTab,"Zurück zur Übersicht");
        Open("");yield return 0;
        GD.Print($"OK BETRIEBSREGELN IM HOFBUCH · anlegen mit Grenze und Tageslimit · doppelte Regel gesperrt · Meldung zur vollen Stunde in Hofpost und Verlauf · ruhen und entfernen · nach dem Laden gleich · {regions} Bedienflächen geprüft");
    }
}
