using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // Betriebsregeln im Hofbuch (BP-079.01). Geprüft werden der Weg über die Übersicht, Anlegen mit Auslöser,
    // Grenze und Tageslimit, die gesperrte doppelte Regel, die Meldung zur vollen Stunde in Hofpost und Verlauf,
    // Ruhen und Entfernen, der Stand nach dem Laden, Vorschlag und Bestätigung einer Wasserlieferung, der Wechsel
    // der Arbeitsweise, das Kostenlimit, die Vertretung bei Ausfall, die Saat auf der Einkaufsliste ohne Kauf, der Abbruch
    // eines überholten Vorschlags, das volle Lager mit Verkauf und Einkochen, angesagter Frost mit Vlies und die Regeln für
    // Bedienelemente in allen drei Reitern.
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
        // 62 Spielminuten in Schritten von zwei, gleich für jede Tageslänge.
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);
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

        // Zweite Stufe: In einer Trockenzeit fehlen dem Brunnen 15 l. Die Regel schlägt die Lieferung vor.
        var dry=V.S.Dry??=new DryLedger();
        dry.Rule=1;dry.Table=60;V.S.Water.Well=12m;
        Hit("Übersicht Regeln");yield return 0;yield return 0;
        Hit("Regel Brunnen");yield return 0;
        Hit("Regel Vorschlagen");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules.Count==2&&V.FarmRules[1] is {Id:"r4",Trigger:"well",Limit:20,Mode:"ask",Budget:0},"Vorschlagsregel angelegt");
        Open("");yield return 0;
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleOffers.Count==1&&V.RuleOffers[0] is {Action:"delivery",Litres:>0}&&V.S.Water.Well<20,"Vorschlag zur vollen Stunde");
        decimal cash=V.F.Money,cost=V.RuleOffers[0].Cost;
        Ui.OpenRules();yield return 0;yield return 0;
        Must(Ui.HasAction("Vorschlag delivery 0 ausführen")&&Ui.HasAction("Vorschlag delivery 0 verwerfen"),"Vorschläge vorn");
        regions+=Ui.AuditPremium();
        Hit("Vorschlag delivery 0 ausführen");yield return 0;yield return 0;
        Must(V.RuleOffers.Count==0&&V.RuleLog[^1].Act=="yes"&&V.S.Water.Well>20&&V.F.Money==cash-cost,"Lieferung bestätigt und bezahlt");
        // Arbeitsweise in der Liste: Vorschlag, dann selbst bis 10 €, dann wieder melden.
        Hit("Regel r4 Arbeitsweise");yield return 0;
        Must(V.FarmRules[1] is {Mode:"auto",Budget:10},"Selbst bis 10 €");
        Hit("Regel r4 Arbeitsweise");yield return 0;
        Must(V.FarmRules[1] is {Mode:null,Budget:0},"Zurück auf Melden");
        // Neue Regel, die selbst liefern lässt, mit höherem Kostenlimit.
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Selbst");yield return 0;
        Hit("Regel Grenze größer");yield return 0;
        Hit("Regel Kosten größer");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Id:"r5",Trigger:"well",Limit:25,Mode:"auto",Budget:15},"Selbst mit Kostenlimit");
        // Saatvorrat kann Saat auf die Einkaufsliste setzen, das Lager schlägt nur vor.
        Hit("Regel Saatvorrat");yield return 0;
        Must(Ui.HasAction("Regel Vorschlagen")&&Ui.HasAction("Regel Selbst"),"Saatvorrat mit Handlung");
        Hit("Regel Lager");yield return 0;
        Must(Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Lager schlägt nur vor");
        Hit("Regeln Verlauf");yield return 0;
        regions+=Ui.AuditPremium();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.FarmRules.Count==3&&V.FarmRules[2] is {Mode:"auto",Budget:15}&&V.RuleLog.Count(e=>e.Act=="yes")==1,"Arbeitsweisen nach dem Laden");
        Open("");yield return 0;

        // Ausfall im Team: Tomke ist morgen krank, Enno ist auf Abruf. Die Regel schlägt die Vertretung vor,
        // die das Fenster Personal vorschlägt, und bucht sie über denselben Befehl.
        var team=ValleyStore.Decode(ValleyStore.Encode(V));
        Must(team.Engage("tomke",Contract.Teilzeit).Ok&&team.Finish().Ok,"Tomke eingestellt, Nacht");
        team.FlushNotes();team=ValleyStore.Decode(ValleyStore.Encode(team));
        team.Employee("tomke")!.Sick=team.F.Day+1;
        Must(team.Engage("enno",Contract.Aushilfe).Ok,"Enno auf Abruf");
        LoadWorld(team);yield return 0;
        Must(V.CoverFor(V.Employee("tomke")!) is {Key:"enno"},"Vertretung möglich");
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Ausfall");yield return 0;
        for(int i=0;i<6;i++){Hit("Regel Grenze größer");yield return 0;}
        Hit("Regel Vorschlagen");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"absent",Limit:36,Mode:"ask",Budget:0},"Ausfallregel angelegt");
        Open("");yield return 0;
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleOffers.Count(o=>o.Action=="cover")==1&&V.RuleOffers.Single(o=>o.Action=="cover").Person=="tomke","Vertretung vorgeschlagen");
        Ui.OpenRules();yield return 0;yield return 0;
        Must(Ui.HasAction("Vorschlag cover tomke ausführen")&&Ui.HasAction("Vorschlag cover tomke verwerfen"),"Vertretung unter Vorschläge");
        regions+=Ui.AuditPremium();
        Hit("Vorschlag cover tomke ausführen");yield return 0;yield return 0;
        Must(V.StandInBy(V.Employee("tomke")!)?.Key=="enno"&&V.RuleOffers.All(o=>o.Action!="cover"),"Vertretung gebucht");
        Open("");yield return 0;

        // Liefervertrag über Tomaten, zwei Tage vor der ersten Lieferung und ohne Ware im Lager: Die Vertragsregel aus dem
        // Fenster meldet sich zur nächsten vollen Stunde, nur als Meldung und ohne Buchung.
        var trade=Valley.Create(263);trade.F.Money=200;
        Must(trade.SignDeal(trade.DealQuote("tomato")).Ok&&trade.Finish().Ok,"Liefervertrag, Nacht");
        trade.FlushNotes();trade=ValleyStore.Decode(ValleyStore.Encode(trade));
        LoadWorld(trade);yield return 0;
        Must(V.Deal!.Next-V.F.Day==2&&V.DealStock("tomato",V.Deal.Grade)<V.Deal.Units,"Lieferung in zwei Tagen ohne Ware");
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Vertrag");yield return 0;
        Must(!Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Vertragsregel meldet nur");
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"deal",Limit:2,Mode:null,Budget:0},"Vertragsregel angelegt");
        string dealRule=V.FarmRules[^1].Id;decimal till=V.F.Money;
        Open("");yield return 0;
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleLog.Any(e=>e.Rule==dealRule&&e.Day==V.F.Day&&e.Act==null&&e.Text.Contains("in 2 Tagen fällig",StringComparison.Ordinal))&&
            V.F.Money==till&&V.Deal.Done==0,"Fehlende Vertragsware gemeldet");
        Open("");yield return 0;

        // Saatvorrat mit Vorschlag: Ein Beet Radieschen und weniger als 10 Samen. Die Regel schlägt Radieschen für die
        // Einkaufsliste vor, „Ausführen“ schreibt sie dorthin, gekauft wird erst im Fachmarkt.
        var garden=Valley.Create(263);garden.F.Money=200;
        bool sown=false;
        for(int z=0;z<=12&&!sown;z+=2)for(int x=-2;x<=12&&!sown;x+=2){
            var c=new Cell(x,z);
            if(!garden.Order("hoe",c).Ok)continue;
            for(int i=0;garden.Busy&&i<4000;i++)garden.Advance(.4);
            Must(garden.Order("sow",c,"radish").Ok,"Radieschen gesät");
            for(int i=0;garden.Busy&&i<4000;i++)garden.Advance(.4);
            sown=true;
        }
        Must(sown&&garden.Finish().Ok,"Beet, Nacht");
        garden.FlushNotes();garden=ValleyStore.Decode(ValleyStore.Encode(garden));
        LoadWorld(garden);yield return 0;
        Must(V.F.Seeds.Values.Sum()<10&&(V.S.Retail?.List.Count??0)==0,"Weniger als 10 Samen, leere Einkaufsliste");
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Saatvorrat");yield return 0;
        Hit("Regel Vorschlagen");yield return 0;
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"seeds",Limit:10,Mode:"ask",Budget:0},"Saatregel mit Vorschlag angelegt");
        decimal purse=V.F.Money;int stock=V.F.Seeds.Values.Sum();
        Open("");yield return 0;
        for(int i=0;i<31;i++)V.Advance(2/Valley.ClockRate);
        var seedOffer=V.RuleOffers.SingleOrDefault(o=>o.Action=="list");
        Must(seedOffer is {Item:"radish",Units:>0,Cost:0},"Saat vorgeschlagen");
        Ui.OpenRules();yield return 0;yield return 0;
        Must(Ui.HasAction("Vorschlag list 0 ausführen")&&Ui.HasAction("Vorschlag list 0 verwerfen"),"Saatvorschlag unter Vorschläge");
        regions+=Ui.AuditPremium();
        Hit("Vorschlag list 0 ausführen");yield return 0;yield return 0;
        Must(V.S.Retail?.List.SingleOrDefault(l=>l.Key=="radish")?.Units==seedOffer!.Units&&V.F.Money==purse&&V.F.Seeds.Values.Sum()==stock&&
            V.RuleOffers.All(o=>o.Action!="list")&&V.RuleLog[^1].Act=="yes","Saat auf der Einkaufsliste, nichts gekauft");
        Open("");yield return 0;

        // Abbruch: Liegt inzwischen genug Saat im Vorrat, führt „Ausführen“ nichts aus, und zur nächsten vollen Stunde
        // entfällt der Vorschlag mit Eintrag im Verlauf.
        Must(V.SaveBasket([]).Ok&&V.AddRule("seeds",V.F.Seeds.Values.Sum()+2,1,"ask").Ok,"Zweite Saatregel, leere Liste");
        string late=V.FarmRules[^1].Id;int enough=V.FarmRules[^1].Limit;
        for(int i=0;i<31&&V.RuleOffers.All(o=>o.Rule!=late);i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="list") is {Item:"radish"} fresh&&fresh.Rule==late,"Neuer Saatvorschlag");
        while(V.F.Seeds.Values.Sum()<enough){
            Must(V.Buy("radish",1).Ok,"Saat von Hand gekauft");
            for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
        }
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Vorschlag list 0 ausführen");yield return 0;yield return 0;
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="list")?.Rule==late&&(V.S.Retail?.List.Count??0)==0,"Überholter Vorschlag nicht ausgeführt");
        Open("");yield return 0;
        for(int i=0;i<31&&V.RuleOffers.Any(o=>o.Rule==late);i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleOffers.All(o=>o.Rule!=late)&&V.RuleLog.Any(e=>e.Rule==late&&e.Act=="no"&&e.Text.StartsWith("Vorschlag entfällt: Im Vorrat liegen inzwischen",StringComparison.Ordinal)),
            "Überholter Vorschlag zur vollen Stunde entfallen");
        Open("");yield return 0;

        // Volles Lager: Gurken belegen über 90 %. Ohne Küche schlägt die Lagerregel vor, so viele zu verkaufen, wie ein Gang
        // trägt, und „Ausführen“ verkauft über denselben Weg wie von Hand zum genannten Preis. Selbst ist dort gesperrt.
        static void Fill(Valley v){
            int most=Planting.For(Valley.Content.Goods["cucumber"],1).Yield;
            while(v.Stock*100<92*v.Capacity){
                bool bag=v.F.Free(false)==0;int n=Math.Min(most,v.F.Free(bag));
                (bag?v.F.Bag:v.F.House)["cucumber"][1]+=n;
                v.S.Lots.Add(new(v.F.Next++,"cucumber",1,n,v.F.Day,v.F.Day+Valley.ShelfLife("cucumber")-1));
            }
        }
        var full=Valley.Create(263);full.F.Money=300;
        Fill(full);
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(full)));yield return 0;
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Lager");yield return 0;
        Must(Ui.HasAction("Regel Vorschlagen")&&!Ui.HasAction("Regel Selbst"),"Lager schlägt nur vor, Selbst gesperrt");
        Hit("Regel Vorschlagen");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"store",Limit:90,Mode:"ask",Budget:0},"Lagerregel mit Vorschlag angelegt");
        Open("");yield return 0;
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);
        var sale=V.RuleOffers.SingleOrDefault(o=>o.Action=="sell");
        Must(sale is {Item:"cucumber",Grade:1,Units:>1,Price:>0,Cost:0}&&sale.Site==V.Market.Id,"Verkauf vorgeschlagen");
        decimal earned=V.F.Money;int load=V.Stock;
        Ui.OpenRules();yield return 0;yield return 0;
        string sell=$"Vorschlag sell {V.Market.Id} ausführen";
        Must(Ui.HasAction(sell)&&Ui.HasAction($"Vorschlag sell {V.Market.Id} verwerfen"),"Verkauf unter Vorschläge");
        regions+=Ui.AuditPremium();
        Hit(sell);yield return 0;yield return 0;
        Must(V.RuleOffers.All(o=>o.Action!="sell")&&V.RuleLog[^1].Act=="yes"&&V.Player.Jobs.Any(j=>j.Tool=="sell"),"Verkauf bestätigt");
        Open("");yield return 0;
        for(int i=0;V.Busy&&i<4000;i++)V.Advance(.4);
        Must(V.F.Money==earned+sale!.Price&&V.Stock==load-sale.Units,"Verkauft zum genannten Preis");

        // Mit eigener Küche schlägt dieselbe Regel vor, Gurken einzukochen, über denselben Befehl wie die Einkochküche.
        var pot=Valley.Create(263);pot.F.Money=300;
        Must(pot.Build("kitchen",new(4,3)).Ok,"Küche gebaut");
        int kitchen=pot.S.Workshops.Single().Id;
        Fill(pot);
        Must(pot.AddRule("store",90,1,"ask").Ok,"Lagerregel in der Küche");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(pot)));yield return 0;
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleOffers.SingleOrDefault(o=>o.Action=="cook") is {Grade:1,Units:>0} cook&&cook.Site==kitchen,"Einkochen vorgeschlagen");
        Ui.OpenRules();yield return 0;yield return 0;
        regions+=Ui.AuditPremium();
        Hit($"Vorschlag cook {kitchen} ausführen");yield return 0;yield return 0;
        Must(V.RuleOffers.All(o=>o.Action!="cook")&&V.RuleLog[^1].Act=="yes"&&V.Player.Jobs.Any(j=>j.Tool=="cook"),"Einkochen vorgemerkt");
        Open("");yield return 0;

        // Angesagter Frost: Vier Freilandbeete wie in der Frostprobe, ein Jahr mit Regen und Wolken, dann klarer Himmel im
        // zweiten Frühling. Die Frostregel schlägt Vlies vor wie das Angebot der Wirkungskette oder legt es selbst bis zum Kostenlimit.
        static Valley? Cold(){
            var v=Valley.Create(263);v.F.Money=400;
            bool ok=true;
            void Work(Result r){ok&=r.Ok;for(int i=0;v.Busy&&i<4000;i++)v.Advance(.4);}
            Work(v.Area("hoe",new(-8,0),new(-2,0)));
            var beds=v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();
            while(v.F.Day<56){v.F.Forecast=v.F.Day%3==0?"rain":"cloud";ok&=v.Finish().Ok;}
            v.F.Forecast="sun";ok&=v.Finish().Ok;
            string[] crops=["tomato","zucchini","carrot","lettuce"];
            for(int i=0;i<beds.Length;i++){
                var at=v.By(beds[i])!.At;
                if(v.F.Find(beds[i])!.Weed)Work(v.Order("weed",at));
                Work(v.Buy(crops[i]));Work(v.Order("sow",at,crops[i]));
                if(!v.Game.Wet(v.F.Find(beds[i])!))Work(v.Order("water",at));
            }
            return ok&&beds.Length==4?v:null;
        }
        var cold=Cold();
        Must(cold!=null&&cold.F.Year==2&&cold.FrostTonight.Stage>=2&&cold.F.Tiles.Count(cold.FrostThreat)>=2,"Frost im zweiten Frühling");
        var frosty=ValleyStore.Encode(cold!);
        LoadWorld(ValleyStore.Decode(frosty));yield return 0;
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Frost");yield return 0;
        Must(Ui.HasAction("Regel Vorschlagen")&&Ui.HasAction("Regel Selbst"),"Frost mit Vorschlag und Selbst");
        Hit("Regel Vorschlagen");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"frost",Limit:1,Mode:"ask",Budget:0},"Frostregel mit Vorschlag angelegt");
        Open("");yield return 0;
        for(int i=0;i<31&&V.RuleOffers.Count==0;i++)V.Advance(2/Valley.ClockRate);
        var veil=V.RuleOffers.SingleOrDefault(o=>o.Action=="fleece");
        var quote=V.FleeceOffer(veil?.Units??1);
        Must(veil is {Site:0,Units:>=2}&&veil.Cost==quote.Cost&&quote.Ok,"Vlies vorgeschlagen wie in der Wirkungskette");
        decimal fleeceStart=V.F.Money;
        Ui.OpenRules();yield return 0;yield return 0;
        Must(Ui.HasAction("Vorschlag fleece 0 ausführen")&&Ui.HasAction("Vorschlag fleece 0 verwerfen"),"Vlies unter Vorschläge");
        regions+=Ui.AuditPremium();
        Hit("Vorschlag fleece 0 ausführen");yield return 0;yield return 0;
        Must(V.RuleOffers.Count==0&&V.RuleLog[^1].Act=="yes"&&V.F.Money==fleeceStart-quote.Cost&&quote.Sites.All(V.Fleeced)&&V.FleecePaid==quote.Cost,"Vlies gelegt");
        Open("");yield return 0;

        // Selbst: Das Kostenlimit beginnt bei 15 €. Mit 5 € am Tag legt die Regel Vlies über das gefährdetste Beet.
        LoadWorld(ValleyStore.Decode(frosty));yield return 0;
        Ui.OpenRules();yield return 0;yield return 0;
        Hit("Regeln Neue Regel");yield return 0;
        Hit("Regel Frost");yield return 0;
        Hit("Regel Selbst");yield return 0;
        Must(Ui.HasAction("Regel Kosten kleiner")&&Ui.HasAction("Regel Kosten größer"),"Kostenlimit für Vlies");
        regions+=Ui.AuditPremium();
        Hit("Regel Kosten kleiner");yield return 0;
        Hit("Regel Kosten kleiner");yield return 0;
        Hit("Regel anlegen");yield return 0;yield return 0;
        Must(V.FarmRules[^1] is {Trigger:"frost",Mode:"auto",Budget:5},"Frostregel selbst bis 5 €");
        regions+=Ui.AuditPremium();
        Open("");yield return 0;
        decimal selfStart=V.F.Money;int coldest=V.FleeceOffer(1).Sites[0];
        for(int i=0;i<31&&V.RuleLog.Count==0;i++)V.Advance(2/Valley.ClockRate);
        Must(V.RuleLog.Count>0&&V.RuleLog[^1] is {Act:"auto"} self&&self.Spent==FrostLedger.Fee&&V.F.Money==selfStart-FrostLedger.Fee&&V.Fleeced(coldest),
            "Selbst Vlies über das gefährdetste Beet bis zum Kostenlimit");
        GD.Print($"OK BETRIEBSREGELN IM HOFBUCH · anlegen mit Grenze und Tageslimit · doppelte Regel gesperrt · Meldung zur vollen Stunde in Hofpost und Verlauf · ruhen und entfernen · nach dem Laden gleich · Wasserlieferung vorgeschlagen und bestätigt · Arbeitsweise und Kostenlimit · Ausfall mit Vertretung vorgeschlagen und gebucht · fehlende Vertragsware gemeldet · Saat auf die Einkaufsliste vorgeschlagen und bestätigt, ohne Kauf · überholter Vorschlag nicht ausgeführt und entfallen · volles Lager schlägt Verkauf und Einkochen vor, Selbst gesperrt, verkauft zum genannten Preis · Vlies bei Frost vorgeschlagen und gelegt, selbst bis zum Kostenlimit · {regions} Bedienflächen geprüft");
    }
}
