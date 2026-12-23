using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Wirkungskette Spätfrost im Client. Das erste Jahr läuft unter Wolken durch, der zweite Frühling beginnt
    // mit klarem Himmel. Geprüft werden Schonzeit, Umschalter, jedes Glied, Vlies mit Prüfschritt, Regel,
    // Hofpost, Talbote, Pflanzenverlauf, Regelseite, Speichern und die Frostnacht selbst. Die Häufigkeit im
    // echten Wetter prüft die Mehrjahresprobe im Kern.
    IEnumerable<int> FrostChecks(){  // ↳ Definiert FrostChecks mit Rückgabetyp IEnumerable<int>
        phase="Spätfrost";  // ↳ Setzt phase auf "Spätfrost"
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Do
        void Night(string sky){V.F.Forecast=sky;Must(Act(V.Finish()),"Tagesabschluss");}  // ↳ Definiert die lokale Funktion Night
        string[] levels=["Aus","Leicht","Mittel","Stark"];  // ↳ Initialisiert levels mit ["Aus","Leicht","Mittel","Stark"]
        var quiet=ValleyStore.Encode(V);  // ↳ Initialisiert quiet mit ValleyStore.Encode(V)

        // Erster Frühling: Das Fenster zeigt die dritte Kette, Vlies ist gesperrt, Lesen legt nichts an.
        Open("ledger");yield return 0;yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen")&&Ui.HasAction("Kette Spätfrost")&&Ui.HasAction("Kette Hitze")&&Ui.HasAction("Kette Starkregen"),"Fünf Ketten im Fenster");  // ↳ Prüft „Fünf Ketten im Fenster“
        Hit("Kette Spätfrost");yield return 0;  // ↳ Löst „Kette Spätfrost“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="frost"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Vlies legen")&&  // ↳ Prüft „Schonzeit im ersten Frühling“
            levels.All(n=>Ui.HasAction("Spätfrost "+n)&&!Ui.HasAction("Dauerregen "+n))&&V.FrostChain().State.StartsWith("Erster Frühling",StringComparison.Ordinal),"Schonzeit im ersten Frühling");  // ↳ Ruft levels.All auf
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Must(V.FrostChain().Links.All(Ui.ChainFits),"Ruhige Kette ungekürzt");  // ↳ Prüft „Ruhige Kette ungekürzt“
        // Vierte Kette: Hitze. Sie liest nur vorhandene Werte, das Lesen legt kein Hauptbuch an.
        Hit("Kette Hitze");yield return 0;  // ↳ Löst „Kette Hitze“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="heat"&&Enumerable.Range(1,7).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Glied 8")&&  // ↳ Prüft „Kette Hitze ungekürzt“
            Ui.HasAction("Kette handeln")&&V.HeatChain().Links.All(Ui.ChainFits)&&V.S.Heat==null,"Kette Hitze ungekürzt");  // ↳ Ruft Ui.HasAction mit "Kette handeln" auf
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        // Das siebte Glied nennt den Kühlstrom und führt in den Kühlraum des Schuppens.
        Hit("Glied 7");yield return 0;  // ↳ Löst „Glied 7“ im Test aus
        Must(Ui.ChainFocus=="cooling"&&Ui.HasAction("Kette handeln"),"Glied Kühlstrom");  // ↳ Prüft „Glied Kühlstrom“
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        Must(Panel=="freight","Kühlraum aus der Kette Hitze");  // ↳ Prüft „Kühlraum aus der Kette Hitze“
        Open("ledger");yield return 0;yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        // Fünfte Kette: Starkregen. Sie zeigt die Drainage der Nässekette und legt beim Lesen kein Hauptbuch an.
        Hit("Kette Starkregen");yield return 0;  // ↳ Löst „Kette Starkregen“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="downpour"&&Enumerable.Range(1,8).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Glied 9")&&  // ↳ Prüft „Kette Starkregen und Hagel mit acht Gliedern“
            Ui.HasAction("Kette handeln")&&V.S.Downpour==null,"Kette Starkregen und Hagel mit acht Gliedern");  // ↳ Ruft Ui.HasAction mit "Kette handeln" auf
        Must(V.DownpourChain().Links.All(Ui.ChainFits),"Kette Starkregen ungekürzt · "+string.Join(", ",V.DownpourChain().Links.Where(l=>!Ui.ChainFits(l)).Select(l=>l.Key)));  // ↳ Prüft V.DownpourChain().Links.All(Ui…
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Kette Spätfrost");yield return 0;  // ↳ Löst „Kette Spätfrost“ im Test aus
        Must(Ui.ChainName=="frost","Zurück zur Frostkette");  // ↳ Prüft „Zurück zur Frostkette“
        Shot("frost-schonzeit");  // ↳ Ruft Shot mit "frost-schonzeit" auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.S.Frost==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“

        // Vier Freilandbeete, ein Jahr mit Regen an jedem dritten Tag, sonst Wolken: weder Trockenheit noch Nässe.
        // Danach beginnt der zweite Frühling mit klarem Himmel.
        Do(V.Area("hoe",new(-8,0),new(-2,0)));  // ↳ Ruft Do auf
        var beds=V.F.Tiles.Where(t=>V.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();  // ↳ Initialisiert beds mit ein Array aus V.F.Tiles.Where(t=>V.By(t.Id)?.Kind=="bed"…
        Must(beds.Length==4,"Vier Beete");  // ↳ Prüft „Vier Beete“
        while(V.F.Day<56){Night(V.F.Day%3==0?"rain":"cloud");yield return 0;}  // ↳ Wiederholt den Block, solange V.F.Day<56
        Night("sun");yield return 0;  // ↳ Ruft Night mit "sun" auf
        Must(V.F.Year==2&&V.F.Season==0&&V.F.Weather=="sun"&&!V.FrostGrace&&V.DryStage==0&&V.WetStage==0,"Zweiter Frühling");  // ↳ Prüft „Zweiter Frühling“
        string[] crops=["tomato","zucchini","carrot","lettuce"];  // ↳ Initialisiert crops mit ["tomato","zucchini","carrot","lettuce"]
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            var at=V.By(beds[i])!.At;  // ↳ Initialisiert at mit V.By(beds[i])!.At
            if(V.F.Find(beds[i])!.Weed)Do(V.Order("weed",at));  // ↳ Ruft Do mit V.Order("weed",at) auf, falls V.F.Find(beds[i])!.Weed
            Do(V.Buy(crops[i]));Do(V.Order("sow",at,crops[i]));  // ↳ Ruft Do mit V.Buy(crops[i]) auf
            if(!V.Game.Wet(V.F.Find(beds[i])!))Do(V.Order("water",at));  // ↳ Ruft Do mit V.Order("water",at) auf, falls !V.Game.Wet(V.F.Find(beds[i])!)
        }  // ↳ Ende von Zählschleife
        Tile Bed(int i)=>V.F.Find(beds[i])!;  // ↳ Definiert die lokale Funktion Bed
        var (low,tonight)=V.FrostTonight;  // ↳ Setzt var (low,tonight) auf V.FrostTonight
        int[] limit=crops.Select(Valley.FrostLimit).ToArray();  // ↳ Initialisiert limit mit ein Array aus crops.Select(Valley.FrostLimit)
        int threat=Enumerable.Range(0,4).Count(i=>V.FrostThreat(Bed(i)));  // ↳ Initialisiert threat mit Enumerable.Range(0,4).Count(i=>V…
        int[] night0=Enumerable.Range(0,4).Select(i=>V.BedNight(Bed(i))).ToArray();  // ↳ Initialisiert night0 mit ein Array aus Enumerable.Range(0,4).Select(i=>V.BedNight…
        Must(tonight>=2&&threat>=2&&V.FrostThreat(Bed(0))&&limit.SequenceEqual(new[]{0,0,-1,-4}),  // ↳ Prüft tonight>=2&&threat>=2&&V…
            $"Klare Nacht im zweiten Frühling · {low} °C, Stufe {tonight}, {threat} Beete gefährdet");  // ↳ Übergibt $"Klare Nacht im zweiten Frühling · {low}…
        Must(V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Warning} warning&&  // ↳ Prüft „Warnung in der Hofpost“
            warning.Text.StartsWith(Valley.FrostStageName(tonight)+" erwartet",StringComparison.Ordinal),"Warnung in der Hofpost");  // ↳ Ruft warning.Text.StartsWith auf
        // Auf dem laufenden Hof nennt „Heute am Hof“ die Frostnacht vor jeder anderen Arbeit. Der Knopf „Vlies legen“
        // öffnet die Kette beim Glied Vlies und bucht selbst nichts.
        V.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Setzt V.F.Stats["sold"] auf Valley.SeasonedSales
        NoteTime=0;Open("");SwitchTool("look");for(int k=0;k<4;k++)yield return 0;  // ↳ Setzt NoteTime auf 0
        if(Ui.HasAction("Aufbau schließen")){Hit("Aufbau schließen");for(int k=0;k<4;k++)yield return 0;}  // ↳ Führt den Zweig aus, wenn Ui.HasAction("Aufbau schließen")
        var today=V.NextStep();  // ↳ Initialisiert today mit V.NextStep()
        int saves=V.F.Tiles.Count(V.FleeceSaves);  // ↳ Initialisiert saves mit V.F.Tiles.Count(V.FleeceSaves)
        Must(V.Established&&saves>0&&today.Stage==StartStage.Frost&&today.Units==saves&&Ui.StartLine==today.Title&&Ui.StartHead=="HEUTE AM HOF"&&  // ↳ Prüft V.Established&&saves>0&&today…
            Ui.HasAction("Nächster Schritt")&&Ui.TipFor("Nächster Schritt")==today.Detail,$"Heute am Hof nennt die Frostnacht · {Ui.StartLine}");  // ↳ Ruft Ui.HasAction mit "Nächster Schritt" auf
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        decimal beforeFleece=V.F.Money;  // ↳ Initialisiert beforeFleece mit V.F.Money
        Hit("Nächster Schritt");yield return 0;yield return 0;  // ↳ Löst „Nächster Schritt“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="frost"&&Ui.ChainFocus=="fleece"&&V.F.Money==beforeFleece&&V.FleecePaid==0,"Vlies legen öffnet die Kette beim Vlies");  // ↳ Prüft „Vlies legen öffnet die Kette beim Vlies“
        Open("paper");yield return 0;  // ↳ Ruft Open mit "paper" auf
        Must(V.LeadingChain=="frost"&&V.Edition().First()==V.ChainHeadline()&&V.ChainHeadline().Contains($"{threat} Beete gefährdet",StringComparison.Ordinal),  // ↳ Prüft V.LeadingChain=="frost"&&V…
            $"Talbote nennt den Spätfrost zuerst · {V.LeadingChain} · {V.Edition().First()} · {V.ChainHeadline()}");  // ↳ Übergibt $"Talbote nennt den Spätfrost zuerst · {V…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Wirkungskette");yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        Must(Panel=="ledger"&&Ui.ChainName=="frost","Talbote öffnet die Frostkette");  // ↳ Prüft „Talbote öffnet die Frostkette“
        var chain=V.FrostChain();  // ↳ Initialisiert chain mit V.FrostChain()
        Must(chain.Stage==tonight&&chain.Links.First(l=>l.Level==chain.Links.Max(x=>x.Level)).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");  // ↳ Prüft „Auffälligstes Glied zuerst“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("frost-kette");  // ↳ Ruft Shot mit "frost-kette" auf
        for(int i=0;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
            Hit("Glied "+(i+1));yield return 0;  // ↳ Ruft Hit mit "Glied "+(i+1) auf
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));  // ↳ Prüft Ui.ChainFocus==chain.Links[i]…
            regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        }  // ↳ Ende von Zählschleife

        // Vlies: Vorschlag, Prüfschritt, Abbruch und veraltetes Angebot ohne Buchung.
        Ui.OpenChain("fleece","frost");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        int room=V.FleeceOffer(1).Room;  // ↳ Initialisiert room mit V.FleeceOffer(1).Room
        Must(Ui.ChainFocus=="fleece"&&room==4&&Ui.ChainBeds==threat&&Ui.HasAction("Vlies legen"),$"Vorschlag: so viele Beete, wie heute Nacht erfrieren · {Ui.ChainBeds}");  // ↳ Prüft Ui.ChainFocus=="fleece"&&room=…
        while(Ui.ChainBeds>1){Hit("Vlies weniger");yield return 0;}  // ↳ Wiederholt den Block, solange Ui.ChainBeds>1
        var one=V.FleeceOffer(1);  // ↳ Initialisiert one mit V.FleeceOffer(1)
        decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        Must(one is {Ok:true,Cost:FrostLedger.Fee}&&Valley.FrostLimit(V.F.Find(one.Sites[0])!.Crop)==FrostLedger.Tender,"Angebot beginnt bei Wärmeliebendem");  // ↳ Prüft „Angebot beginnt bei Wärmeliebendem“
        Hit("Vlies legen");yield return 0;  // ↳ Löst „Vlies legen“ im Test aus
        Must(Ui.FleeceReviewing&&Ui.HasAction("Vlies bestätigen")&&Ui.HasAction("Vlies abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor der Buchung");  // ↳ Prüft „Prüfschritt vor der Buchung“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("frost-vlies");  // ↳ Ruft Shot mit "frost-vlies" auf
        Hit("Vlies abbrechen");yield return 0;  // ↳ Löst „Vlies abbrechen“ im Test aus
        Must(!Ui.FleeceReviewing&&V.F.Money==money&&V.FleecePaid==0&&!V.Fleeced(one.Sites[0]),"Abbruch ohne Buchung");  // ↳ Prüft „Abbruch ohne Buchung“
        Hit("Vlies legen");yield return 0;  // ↳ Löst „Vlies legen“ im Test aus
        V.F.Money-=1;yield return 0;  // ↳ Zieht 1 von V.F.Money ab
        Must(Ui.FleeceReviewing&&!Ui.HasAction("Vlies bestätigen")&&Ui.BlockReason("Vlies bestätigen")==Hud.StaleOffer,  // ↳ Gesperrt und mit demselben Grund wie die Zeile darüber (BP-136.01).
            "Veraltetes Angebot lässt sich nicht buchen · "+Ui.BlockReason("Vlies bestätigen"));  // ↳ Nennt bei Abweichung den tatsächlichen Sperrgrund.
        V.F.Money+=1;yield return 0;  // ↳ Ergänzt V.F.Money um 1
        Hit("Vlies bestätigen");yield return 0;  // ↳ Löst „Vlies bestätigen“ im Test aus
        int covered=one.Sites[0];  // ↳ Initialisiert covered mit one.Sites[0]
        Must(V.F.Money==money-one.Cost&&V.F.Log.Expense["Vlies"]==one.Cost&&V.FleecePaid==one.Cost&&V.Fleeced(covered)&&V.FleeceOffer(1).Room==room-1&&  // ↳ Prüft „Ein Beet mit Vlies gebucht“
            V.BedNight(V.F.Find(covered)!)==night0[Array.IndexOf(beds,covered)]+FrostLedger.Cover,"Ein Beet mit Vlies gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()

        // Regel: Aus nimmt die Folgen zurück und sperrt das Vlies, Mittel stellt sie wieder her.
        Hit("Spätfrost Aus");yield return 0;  // ↳ Löst „Spätfrost Aus“ im Test aus
        Must(V.FrostRule==0&&!Ui.HasAction("Vlies legen")&&Enumerable.Range(0,4).All(i=>!V.FrostThreat(Bed(i)))&&V.FrostChain().Stage==0,"Regel Aus ohne Folgen");  // ↳ Prüft „Regel Aus ohne Folgen“
        Hit("Spätfrost Mittel");yield return 0;  // ↳ Löst „Spätfrost Mittel“ im Test aus
        Must(V.FrostRule==2&&V.FleecePaid==one.Cost&&V.Fleeced(covered),"Regel zurück auf Mittel");  // ↳ Prüft „Regel zurück auf Mittel“

        // Warnungen vor Hagel und Hitze öffnen über die Karte ihre eigene Kette, auch wenn eine andere Lage vorn steht.
        foreach(var (path,target,text) in new[]{("chain_downpour","downpour","Hagel angesagt · Probe der Kartenführung."),("chain_heat","heat","Hitzewelle · Probe der Kartenführung.")}){  // ↳ Setzt FrostChecks fort
            Must(V.AddNotice(text,BulletinKind.Warning,0,path)&&V.LeadingChain!=target,"Warnung "+target+" bei Führung "+V.LeadingChain);  // ↳ Prüft V.AddNotice(text,BulletinKind…
            Ui.ForgetAnnouncements();Ui.Present(V.Notices.First(n=>n.Path==path&&n.Text==text));  // ↳ Ruft Ui.ForgetAnnouncements auf
            Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
            Must(Ui.HasAction("Meldung ansehen"),"Karte zur Warnung "+target);  // ↳ Prüft Ui.HasAction("Meldung ansehen")
            Hit("Meldung ansehen");yield return 0;  // ↳ Löst „Meldung ansehen“ im Test aus
            Must(Panel=="ledger"&&Ui.ChainName==target&&V.Notices.First(n=>n.Path==path&&n.Text==text).Read,"Warnung öffnet die Kette "+target);  // ↳ Prüft Panel=="ledger"&&Ui.ChainName=…
        }  // ↳ Ende von FrostChecks

        // Hagelnetz: Beim Glied Hagelschlag führt „Prüfen“. Abbrechen bucht nichts, Bestätigen spannt ein Netz über das
        // gefährdetste Freilandbeet. Die Frostbeete stehen im Freiland.
        Ui.OpenChain("hail","downpour");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        int netted=Ui.NetBeds;  // ↳ Initialisiert netted mit Ui.NetBeds
        var net=V.HailNetOffer(netted);  // ↳ Initialisiert net mit V.HailNetOffer(netted)
        Must(Ui.ChainFocus=="hail"&&Ui.HasAction("Hagelnetz spannen")&&netted==V.HailBare&&net.Ok&&net.Cost==netted*DownpourLedger.Fee,"Hagelnetz für alle bepflanzten Freilandbeete im Angebot · "+net.Reason);  // ↳ Prüft Ui.ChainFocus=="hail"&&Ui…
        Hit("Hagelnetz spannen");yield return 0;  // ↳ Löst „Hagelnetz spannen“ im Test aus
        Must(Ui.NetReviewing&&Ui.HasAction("Hagelnetz bestätigen")&&Ui.HasAction("Hagelnetz abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor dem Hagelnetz");  // ↳ Prüft „Prüfschritt vor dem Hagelnetz“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Hagelnetz abbrechen");yield return 0;  // ↳ Löst „Hagelnetz abbrechen“ im Test aus
        Must(!Ui.NetReviewing&&V.HailNetPaid==0&&!V.HailNetted(net.Sites[0]),$"Abbruch ohne Hagelnetz · Prüfung {Ui.NetReviewing}, bezahlt {V.HailNetPaid}");  // ↳ Prüft !Ui.NetReviewing&&V.HailNetPaid=…
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Hagelnetz spannen");yield return 0;  // ↳ Löst „Hagelnetz spannen“ im Test aus
        // Wie bei Drainage und Vlies gilt das geprüfte Netz nur bei unveränderter Kasse. Bisher prüfte das hier niemand.
        V.F.Money-=1;yield return 0;  // ↳ Ein Euro weniger macht das Angebot ungültig.
        Must(Ui.NetReviewing&&!Ui.HasAction("Hagelnetz bestätigen")&&Ui.HasAction("Hagelnetz abbrechen")&&Ui.BlockReason("Hagelnetz bestätigen")==Hud.StaleOffer,  // ↳ Gesperrt mit Grund (BP-136.01).
            "Veraltetes Hagelnetz lässt sich nicht buchen · "+Ui.BlockReason("Hagelnetz bestätigen"));  // ↳ Nennt bei Abweichung den tatsächlichen Sperrgrund.
        V.F.Money+=1;yield return 0;  // ↳ Mit der alten Kasse gilt das Angebot wieder.
        Hit("Hagelnetz bestätigen");yield return 0;  // ↳ Löst „Hagelnetz bestätigen“ im Test aus
        Must(V.F.Money==cash-net.Cost&&V.F.Log.Expense["Hagelnetz"]==net.Cost&&V.HailNetted(net.Sites[0])&&V.HailNetPaid==net.Cost&&  // ↳ Prüft „Hagelnetze gespannt“
            V.HailNetOffer(1).Room==net.Room-netted&&V.HailBare==0,"Hagelnetze gespannt");  // ↳ Verknüpft die Teilausdrücke mit ==
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()

        // Orte zum Eingreifen: Talbote, Pflanzenverlauf des gefährdetsten Beets, Ernte, Haushalte.
        Ui.OpenChain("weather","frost");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="paper","Talbote aus der Kette");  // ↳ Prüft „Talbote aus der Kette“
        Ui.OpenChain("yield","frost");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Tool=="harvest","Ernten aus der Kette");  // ↳ Prüft „Ernten aus der Kette“
        Ui.OpenChain("supply","frost");yield return 0;Hit("Kette handeln");yield return 0;  // ↳ Ruft Ui.OpenChain auf
        Must(Panel=="freight","Haushalte aus der Kette");  // ↳ Prüft „Haushalte aus der Kette“
        Ui.OpenChain("risk");yield return 0;  // ↳ Ruft Ui.OpenChain mit "risk" auf
        Must(Ui.ChainName=="frost"&&Ui.ChainFocus=="risk","Glied gezielt öffnen");  // ↳ Prüft „Glied gezielt öffnen“
        int exposed=Enumerable.Range(0,4).Where(i=>V.FrostThreat(Bed(i))).OrderByDescending(i=>limit[i]).ThenBy(i=>beds[i]).First();  // ↳ Initialisiert exposed mit Enumerable.Range(0,4).Where(i=>V…
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        Must(Panel=="nature"&&Ui.MeasuredSite==beds[exposed],"Pflanzenverlauf des gefährdeten Beets");  // ↳ Prüft „Pflanzenverlauf des gefährdeten Beets“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()

        // Regelseite: zehnte Zeile, jede Vorgabe stellt alle drei Wetterketten.
        Hit("Natur Spielregeln");yield return 0;  // ↳ Löst „Natur Spielregeln“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("frost-regeln");  // ↳ Ruft Shot mit "frost-regeln" auf
        Must(levels.All(n=>Ui.HasAction("Spätfrost "+n)&&Ui.HasAction("Dauerregen "+n)&&Ui.HasAction("Trockenperioden "+n)),"Zehn Regelzeilen");  // ↳ Prüft „Zehn Regelzeilen“
        Hit("Spätfrost Stark");yield return 0;  // ↳ Löst „Spätfrost Stark“ im Test aus
        Must(V.FrostRule==3&&V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule,"Regelseite stellt Spätfrost");  // ↳ Prüft „Regelseite stellt Spätfrost“
        Hit("Entspannt   ·   alles aus");yield return 0;  // ↳ Löst „Entspannt  ·  alles aus“ im Test aus
        Must(V.FrostRule==0&&V.WetRule==0&&V.DryRule==0,"Entspannt schaltet alle Ketten aus");  // ↳ Prüft „Entspannt schaltet alle Ketten aus“
        Hit("Mit Folgen   ·   alles mittel");yield return 0;  // ↳ Löst „Mit Folgen  ·  alles mittel“ im Test aus
        Must(V.FrostRule==2&&V.WetRule==2&&V.DryRule==2,"Mit Folgen stellt alle auf Mittel");  // ↳ Prüft „Mit Folgen stellt alle auf Mittel“
        Hit("Standard   ·   sichtbar");yield return 0;  // ↳ Löst „Standard  ·  sichtbar“ im Test aus
        Must(V.FrostRule==FrostLedger.DefaultRule&&V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule,"Standard");  // ↳ Prüft „Standard“
        Hit("Spätfrost Mittel");yield return 0;  // ↳ Löst „Spätfrost Mittel“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // Speichern und Laden vor der Frostnacht.
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        var copy=ValleyStore.Decode(saved);  // ↳ Initialisiert copy mit ValleyStore.Decode(saved)
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.FrostRule==2&&copy.FleecePaid==one.Cost&&copy.Fleeced(covered)&&copy.HailNetted(net.Sites[0])&&  // ↳ Prüft „Kette nach dem Laden gleich“
            copy.FrostChain().Links.Select(l=>l.Value).SequenceEqual(V.FrostChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");  // ↳ Ruft SequenceEqual auf

        // Die Frostnacht: Jedes Beet erfriert genau dann, wenn seine Nacht unter die Grenze seiner Kultur fällt.
        int[] night=Enumerable.Range(0,4).Select(i=>V.BedNight(Bed(i))).ToArray();  // ↳ Initialisiert night mit ein Array aus Enumerable.Range(0,4).Select(i=>V.BedNight…
        int day=V.F.Day;  // ↳ Initialisiert day mit V.F.Day
        Night("cloud");yield return 0;  // ↳ Ruft Night mit "cloud" auf
        int[] frost=Enumerable.Range(0,4).Select(i=>V.History(Bed(i))?.Frost??0).ToArray();  // ↳ Initialisiert frost mit ein Array aus Enumerable.Range(0,4).Select(i=>V.History…
        Must(Enumerable.Range(0,4).All(i=>frost[i]==(night[i]<limit[i]?1:0))&&frost.Sum()>0&&V.FrostStage==tonight&&V.S.Frost!.Last==day,  // ↳ Prüft Enumerable.Range(0,4).All(i…
            $"Frost am Beet · Nächte {string.Join(",",night)} · Grenzen {string.Join(",",limit)} · Frost {string.Join(",",frost)}");  // ↳ Übergibt $"Frost am Beet · Nächte {string.Join(","…
        Must(V.Chain("frost").Links.Single(l=>l.Key=="bitten").Level>0&&Enumerable.Range(0,4).All(i=>(frost[i]>0)==(V.FrostToll(Bed(i))!=(0,0))),"Erfrorene Triebe in der Kette");  // ↳ Prüft „Erfrorene Triebe in der Kette“
        Ui.OpenChain("bitten");yield return 0;  // ↳ Ruft Ui.OpenChain mit "bitten" auf
        Must(Ui.ChainName=="frost"&&V.FrostChain().Links.All(Ui.ChainFits),"Kette nach der Frostnacht");  // ↳ Prüft „Kette nach der Frostnacht“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Shot("frost-danach");  // ↳ Ruft Shot mit "frost-danach" auf
        int worst=Enumerable.Range(0,4).OrderByDescending(i=>frost[i]).ThenByDescending(i=>V.FrostThreat(Bed(i))).ThenByDescending(i=>limit[i]).ThenBy(i=>beds[i]).First();  // ↳ Initialisiert worst mit Enumerable.Range(0,4).OrderByDescending(i…
        Hit("Kette handeln");yield return 0;  // ↳ Löst „Kette handeln“ im Test aus
        Must(Panel=="nature"&&Ui.MeasuredSite==beds[worst],"Pflanzenverlauf des erfrorenen Beets");  // ↳ Prüft „Pflanzenverlauf des erfrorenen Beets“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK SPÄTFROST 3D · erster Frühling als Schonzeit · zweiter Frühling mit klarem Himmel, {low} °C am Hof, {Valley.FrostStageName(tonight)} · ",  // ↳ Gibt $"OK SPÄTFROST 3D · erster… aus
            $"Hofbuch mit fünf Reitern, „Heute am Hof“ mit „Vlies legen“, Talbote, Hofpost, Pflanzenverlauf und Regelseite · 12 Glieder gewählt · ",  // ↳ Übergibt $"Hofbuch mit fünf Reitern, „Heute am Hof“…
            $"Vlies auf 1 Beet für {Euro.Show(one.Cost)} mit Prüfschritt, Abbruch und veraltetem Angebot · Hagelnetz auf {netted} Beeten für {Euro.Show(net.Cost)} mit Prüfschritt und Abbruch · Warnkarten zu Hagel und Hitze öffnen ihre Kette · Frostnächte am Beet {string.Join("/",frost)} bei Grenzen {string.Join("/",limit)} · ",  // ↳ Übergibt $"Vlies auf 1 Beet für {Euro.Show(one.Cost…
            $"Regel Aus, Mittel, Stark und drei Vorgaben für alle Ketten · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");  // ↳ Übergibt $"Regel Aus, Mittel, Stark und drei…
    }  // ↳ Ende von FrostChecks
}  // ↳ Ende von Main
