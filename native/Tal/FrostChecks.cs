using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Wirkungskette Spätfrost im Client. Das erste Jahr läuft unter Wolken durch, der zweite Frühling beginnt
    // mit klarem Himmel. Geprüft werden Schonzeit, Umschalter, jedes Glied, Vlies mit Prüfschritt, Regel,
    // Hofpost, Talbote, Pflanzenverlauf, Regelseite, Speichern und die Frostnacht selbst. Die Häufigkeit im
    // echten Wetter prüft die Mehrjahresprobe im Kern.
    IEnumerable<int> FrostChecks(){
        phase="Spätfrost";
        LoadWorld(Valley.Create(263));V.F.Money=400;Open("");yield return 0;
        void Do(Result r){Must(r.Ok,r.Message);Drain();}
        void Night(string sky){V.F.Forecast=sky;Must(Act(V.Finish()),"Tagesabschluss");}
        string[] levels=["Aus","Leicht","Mittel","Stark"];
        var quiet=ValleyStore.Encode(V);

        // Erster Frühling: Das Fenster zeigt die dritte Kette, Vlies ist gesperrt, Lesen legt nichts an.
        Open("ledger");yield return 0;yield return 0;
        Hit("Wirkungskette");yield return 0;
        Must(Ui.HasAction("Kette Trockenheit")&&Ui.HasAction("Kette Dauerregen")&&Ui.HasAction("Kette Spätfrost")&&Ui.HasAction("Kette Hitze")&&Ui.HasAction("Kette Starkregen"),"Fünf Ketten im Fenster");
        Hit("Kette Spätfrost");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="frost"&&Enumerable.Range(1,12).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Vlies legen")&&
            levels.All(n=>Ui.HasAction("Spätfrost "+n)&&!Ui.HasAction("Dauerregen "+n))&&V.FrostChain().State.StartsWith("Erster Frühling",StringComparison.Ordinal),"Schonzeit im ersten Frühling");
        int regions=Ui.AuditPremium();
        Must(V.FrostChain().Links.All(Ui.ChainFits),"Ruhige Kette ungekürzt");
        // Vierte Kette: Hitze. Sie liest nur vorhandene Werte, das Lesen legt kein Hauptbuch an.
        Hit("Kette Hitze");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="heat"&&Enumerable.Range(1,7).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Glied 8")&&
            Ui.HasAction("Kette handeln")&&V.HeatChain().Links.All(Ui.ChainFits)&&V.S.Heat==null,"Kette Hitze ungekürzt");
        Ui.AuditPremium();
        // Das siebte Glied nennt den Kühlstrom und führt in den Kühlraum des Schuppens.
        Hit("Glied 7");yield return 0;
        Must(Ui.ChainFocus=="cooling"&&Ui.HasAction("Kette handeln"),"Glied Kühlstrom");
        Hit("Kette handeln");yield return 0;
        Must(Panel=="freight","Kühlraum aus der Kette Hitze");
        Open("ledger");yield return 0;yield return 0;
        Hit("Wirkungskette");yield return 0;
        // Fünfte Kette: Starkregen. Sie zeigt die Drainage der Nässekette und legt beim Lesen kein Hauptbuch an.
        Hit("Kette Starkregen");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="downpour"&&Enumerable.Range(1,8).All(i=>Ui.HasAction("Glied "+i))&&!Ui.HasAction("Glied 9")&&
            Ui.HasAction("Kette handeln")&&V.S.Downpour==null,"Kette Starkregen und Hagel mit acht Gliedern");
        Must(V.DownpourChain().Links.All(Ui.ChainFits),"Kette Starkregen ungekürzt · "+string.Join(", ",V.DownpourChain().Links.Where(l=>!Ui.ChainFits(l)).Select(l=>l.Key)));
        Ui.AuditPremium();
        Hit("Kette Spätfrost");yield return 0;
        Must(Ui.ChainName=="frost","Zurück zur Frostkette");
        Shot("frost-schonzeit");
        Open("");yield return 0;
        Must(V.S.Frost==null&&ValleyStore.Encode(V).SequenceEqual(quiet),"Lesen änderte den Hof");

        // Vier Freilandbeete, ein Jahr mit Regen an jedem dritten Tag, sonst Wolken: weder Trockenheit noch Nässe.
        // Danach beginnt der zweite Frühling mit klarem Himmel.
        Do(V.Area("hoe",new(-8,0),new(-2,0)));
        var beds=V.F.Tiles.Where(t=>V.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();
        Must(beds.Length==4,"Vier Beete");
        while(V.F.Day<56){Night(V.F.Day%3==0?"rain":"cloud");yield return 0;}
        Night("sun");yield return 0;
        Must(V.F.Year==2&&V.F.Season==0&&V.F.Weather=="sun"&&!V.FrostGrace&&V.DryStage==0&&V.WetStage==0,"Zweiter Frühling");
        string[] crops=["tomato","zucchini","carrot","lettuce"];
        for(int i=0;i<4;i++){
            var at=V.By(beds[i])!.At;
            if(V.F.Find(beds[i])!.Weed)Do(V.Order("weed",at));
            Do(V.Buy(crops[i]));Do(V.Order("sow",at,crops[i]));
            if(!V.Game.Wet(V.F.Find(beds[i])!))Do(V.Order("water",at));
        }
        Tile Bed(int i)=>V.F.Find(beds[i])!;
        var (low,tonight)=V.FrostTonight;
        int[] limit=crops.Select(Valley.FrostLimit).ToArray();
        int threat=Enumerable.Range(0,4).Count(i=>V.FrostThreat(Bed(i)));
        int[] night0=Enumerable.Range(0,4).Select(i=>V.BedNight(Bed(i))).ToArray();
        Must(tonight>=2&&threat>=2&&V.FrostThreat(Bed(0))&&limit.SequenceEqual(new[]{0,0,-1,-4}),
            $"Klare Nacht im zweiten Frühling · {low} °C, Stufe {tonight}, {threat} Beete gefährdet");
        Must(V.Notices.FirstOrDefault(n=>n.Path=="chain"&&n.Day==V.F.Day) is {Kind:BulletinKind.Warning} warning&&
            warning.Text.StartsWith(Valley.FrostStageName(tonight)+" erwartet",StringComparison.Ordinal),"Warnung in der Hofpost");
        Open("paper");yield return 0;
        Must(V.LeadingChain=="frost"&&V.Edition().First()==V.ChainHeadline()&&V.ChainHeadline().Contains($"{threat} Beete gefährdet",StringComparison.Ordinal),
            $"Talbote nennt den Spätfrost zuerst · {V.LeadingChain} · {V.Edition().First()} · {V.ChainHeadline()}");
        regions+=Ui.AuditPremium();
        Hit("Wirkungskette");yield return 0;
        Must(Panel=="ledger"&&Ui.ChainName=="frost","Talbote öffnet die Frostkette");
        var chain=V.FrostChain();
        Must(chain.Stage==tonight&&chain.Links.First(l=>l.Level==chain.Links.Max(x=>x.Level)).Key==Ui.ChainFocus,"Auffälligstes Glied zuerst");
        regions+=Ui.AuditPremium();
        Shot("frost-kette");
        for(int i=0;i<12;i++){
            Hit("Glied "+(i+1));yield return 0;
            Must(Ui.ChainFocus==chain.Links[i].Key&&Ui.HasAction("Kette handeln")&&Ui.ChainFits(chain.Links[i]),"Glied "+(i+1));
            regions+=Ui.AuditPremium();
        }

        // Vlies: Vorschlag, Prüfschritt, Abbruch und veraltetes Angebot ohne Buchung.
        Ui.OpenChain("fleece","frost");yield return 0;
        int room=V.FleeceOffer(1).Room;
        Must(Ui.ChainFocus=="fleece"&&room==4&&Ui.ChainBeds==threat&&Ui.HasAction("Vlies legen"),$"Vorschlag: so viele Beete, wie heute Nacht erfrieren · {Ui.ChainBeds}");
        while(Ui.ChainBeds>1){Hit("Vlies weniger");yield return 0;}
        var one=V.FleeceOffer(1);
        decimal money=V.F.Money;
        Must(one is {Ok:true,Cost:FrostLedger.Fee}&&Valley.FrostLimit(V.F.Find(one.Sites[0])!.Crop)==FrostLedger.Tender,"Angebot beginnt bei Wärmeliebendem");
        Hit("Vlies legen");yield return 0;
        Must(Ui.FleeceReviewing&&Ui.HasAction("Vlies bestätigen")&&Ui.HasAction("Vlies abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor der Buchung");
        regions+=Ui.AuditPremium();
        Shot("frost-vlies");
        Hit("Vlies abbrechen");yield return 0;
        Must(!Ui.FleeceReviewing&&V.F.Money==money&&V.FleecePaid==0&&!V.Fleeced(one.Sites[0]),"Abbruch ohne Buchung");
        Hit("Vlies legen");yield return 0;
        V.F.Money-=1;yield return 0;
        Must(Ui.FleeceReviewing&&!Ui.HasAction("Vlies bestätigen"),"Veraltetes Angebot lässt sich nicht buchen");
        V.F.Money+=1;yield return 0;
        Hit("Vlies bestätigen");yield return 0;
        int covered=one.Sites[0];
        Must(V.F.Money==money-one.Cost&&V.F.Log.Expense["Vlies"]==one.Cost&&V.FleecePaid==one.Cost&&V.Fleeced(covered)&&V.FleeceOffer(1).Room==room-1&&
            V.BedNight(V.F.Find(covered)!)==night0[Array.IndexOf(beds,covered)]+FrostLedger.Cover,"Ein Beet mit Vlies gebucht");
        regions+=Ui.AuditPremium();

        // Regel: Aus nimmt die Folgen zurück und sperrt das Vlies, Mittel stellt sie wieder her.
        Hit("Spätfrost Aus");yield return 0;
        Must(V.FrostRule==0&&!Ui.HasAction("Vlies legen")&&Enumerable.Range(0,4).All(i=>!V.FrostThreat(Bed(i)))&&V.FrostChain().Stage==0,"Regel Aus ohne Folgen");
        Hit("Spätfrost Mittel");yield return 0;
        Must(V.FrostRule==2&&V.FleecePaid==one.Cost&&V.Fleeced(covered),"Regel zurück auf Mittel");

        // Warnungen vor Hagel und Hitze öffnen über die Karte ihre eigene Kette, auch wenn eine andere Lage vorn steht.
        foreach(var (path,target,text) in new[]{("chain_downpour","downpour","Hagel angesagt · Probe der Kartenführung."),("chain_heat","heat","Hitzewelle · Probe der Kartenführung.")}){
            Must(V.AddNotice(text,BulletinKind.Warning,0,path)&&V.LeadingChain!=target,"Warnung "+target+" bei Führung "+V.LeadingChain);
            Ui.ForgetAnnouncements();Ui.Present(V.Notices.First(n=>n.Path==path&&n.Text==text));
            Open("");yield return 0;yield return 0;
            Must(Ui.HasAction("Meldung ansehen"),"Karte zur Warnung "+target);
            Hit("Meldung ansehen");yield return 0;
            Must(Panel=="ledger"&&Ui.ChainName==target&&V.Notices.First(n=>n.Path==path&&n.Text==text).Read,"Warnung öffnet die Kette "+target);
        }

        // Hagelnetz: Beim Glied Hagelschlag führt „Prüfen“. Abbrechen bucht nichts, Bestätigen spannt ein Netz über das
        // gefährdetste Freilandbeet. Die Frostbeete stehen im Freiland.
        Ui.OpenChain("hail","downpour");yield return 0;
        int netted=Ui.NetBeds;
        var net=V.HailNetOffer(netted);
        Must(Ui.ChainFocus=="hail"&&Ui.HasAction("Hagelnetz spannen")&&netted==V.HailBare&&net.Ok&&net.Cost==netted*DownpourLedger.Fee,"Hagelnetz für alle bepflanzten Freilandbeete im Angebot · "+net.Reason);
        Hit("Hagelnetz spannen");yield return 0;
        Must(Ui.NetReviewing&&Ui.HasAction("Hagelnetz bestätigen")&&Ui.HasAction("Hagelnetz abbrechen")&&!Ui.HasAction("Kette handeln"),"Prüfschritt vor dem Hagelnetz");
        Ui.AuditPremium();
        Hit("Hagelnetz abbrechen");yield return 0;
        Must(!Ui.NetReviewing&&V.HailNetPaid==0&&!V.HailNetted(net.Sites[0]),$"Abbruch ohne Hagelnetz · Prüfung {Ui.NetReviewing}, bezahlt {V.HailNetPaid}");
        decimal cash=V.F.Money;
        Hit("Hagelnetz spannen");yield return 0;
        Hit("Hagelnetz bestätigen");yield return 0;
        Must(V.F.Money==cash-net.Cost&&V.F.Log.Expense["Hagelnetz"]==net.Cost&&V.HailNetted(net.Sites[0])&&V.HailNetPaid==net.Cost&&
            V.HailNetOffer(1).Room==net.Room-netted&&V.HailBare==0,"Hagelnetze gespannt");
        regions+=Ui.AuditPremium();

        // Orte zum Eingreifen: Talbote, Pflanzenverlauf des gefährdetsten Beets, Ernte, Haushalte.
        Ui.OpenChain("weather","frost");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="paper","Talbote aus der Kette");
        Ui.OpenChain("yield","frost");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Tool=="harvest","Ernten aus der Kette");
        Ui.OpenChain("supply","frost");yield return 0;Hit("Kette handeln");yield return 0;
        Must(Panel=="freight","Haushalte aus der Kette");
        Ui.OpenChain("risk");yield return 0;
        Must(Ui.ChainName=="frost"&&Ui.ChainFocus=="risk","Glied gezielt öffnen");
        int exposed=Enumerable.Range(0,4).Where(i=>V.FrostThreat(Bed(i))).OrderByDescending(i=>limit[i]).ThenBy(i=>beds[i]).First();
        Hit("Kette handeln");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==beds[exposed],"Pflanzenverlauf des gefährdeten Beets");
        regions+=Ui.AuditPremium();

        // Regelseite: zehnte Zeile, jede Vorgabe stellt alle drei Wetterketten.
        Hit("Natur Spielregeln");yield return 0;
        regions+=Ui.AuditPremium();
        Shot("frost-regeln");
        Must(levels.All(n=>Ui.HasAction("Spätfrost "+n)&&Ui.HasAction("Dauerregen "+n)&&Ui.HasAction("Trockenperioden "+n)),"Zehn Regelzeilen");
        Hit("Spätfrost Stark");yield return 0;
        Must(V.FrostRule==3&&V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule,"Regelseite stellt Spätfrost");
        Hit("Entspannt   ·   alles aus");yield return 0;
        Must(V.FrostRule==0&&V.WetRule==0&&V.DryRule==0,"Entspannt schaltet alle Ketten aus");
        Hit("Mit Folgen   ·   alles mittel");yield return 0;
        Must(V.FrostRule==2&&V.WetRule==2&&V.DryRule==2,"Mit Folgen stellt alle auf Mittel");
        Hit("Standard   ·   sichtbar");yield return 0;
        Must(V.FrostRule==FrostLedger.DefaultRule&&V.WetRule==WetLedger.DefaultRule&&V.DryRule==DryLedger.DefaultRule,"Standard");
        Hit("Spätfrost Mittel");yield return 0;
        Open("");yield return 0;

        // Speichern und Laden vor der Frostnacht.
        var saved=ValleyStore.Encode(V);
        var copy=ValleyStore.Decode(saved);
        Must(saved.SequenceEqual(ValleyStore.Encode(copy))&&copy.FrostRule==2&&copy.FleecePaid==one.Cost&&copy.Fleeced(covered)&&copy.HailNetted(net.Sites[0])&&
            copy.FrostChain().Links.Select(l=>l.Value).SequenceEqual(V.FrostChain().Links.Select(l=>l.Value)),"Kette nach dem Laden gleich");

        // Die Frostnacht: Jedes Beet erfriert genau dann, wenn seine Nacht unter die Grenze seiner Kultur fällt.
        int[] night=Enumerable.Range(0,4).Select(i=>V.BedNight(Bed(i))).ToArray();
        int day=V.F.Day;
        Night("cloud");yield return 0;
        int[] frost=Enumerable.Range(0,4).Select(i=>V.History(Bed(i))?.Frost??0).ToArray();
        Must(Enumerable.Range(0,4).All(i=>frost[i]==(night[i]<limit[i]?1:0))&&frost.Sum()>0&&V.FrostStage==tonight&&V.S.Frost!.Last==day,
            $"Frost am Beet · Nächte {string.Join(",",night)} · Grenzen {string.Join(",",limit)} · Frost {string.Join(",",frost)}");
        Must(V.Chain("frost").Links.Single(l=>l.Key=="bitten").Level>0&&Enumerable.Range(0,4).All(i=>(frost[i]>0)==(V.FrostToll(Bed(i))!=(0,0))),"Erfrorene Triebe in der Kette");
        Ui.OpenChain("bitten");yield return 0;
        Must(Ui.ChainName=="frost"&&V.FrostChain().Links.All(Ui.ChainFits),"Kette nach der Frostnacht");
        regions+=Ui.AuditPremium();
        Shot("frost-danach");
        int worst=Enumerable.Range(0,4).OrderByDescending(i=>frost[i]).ThenByDescending(i=>V.FrostThreat(Bed(i))).ThenByDescending(i=>limit[i]).ThenBy(i=>beds[i]).First();
        Hit("Kette handeln");yield return 0;
        Must(Panel=="nature"&&Ui.MeasuredSite==beds[worst],"Pflanzenverlauf des erfrorenen Beets");
        regions+=Ui.AuditPremium();
        Open("");yield return 0;
        GD.Print($"OK SPÄTFROST 3D · erster Frühling als Schonzeit · zweiter Frühling mit klarem Himmel, {low} °C am Hof, {Valley.FrostStageName(tonight)} · ",
            $"Hofbuch mit fünf Reitern, Talbote, Hofpost, Pflanzenverlauf und Regelseite · 12 Glieder gewählt · ",
            $"Vlies auf 1 Beet für {Euro.Show(one.Cost)} mit Prüfschritt, Abbruch und veraltetem Angebot · Hagelnetz auf {netted} Beeten für {Euro.Show(net.Cost)} mit Prüfschritt und Abbruch · Warnkarten zu Hagel und Hitze öffnen ihre Kette · Frostnächte am Beet {string.Join("/",frost)} bei Grenzen {string.Join("/",limit)} · ",
            $"Regel Aus, Mittel, Stark und drei Vorgaben für alle Ketten · Laden unverändert · {regions} Bedienfelder ohne Überlagerung");
    }
}
