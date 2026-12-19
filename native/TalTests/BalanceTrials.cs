using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Text.Json;  // ↳ Importiert System.Text.Json

// Pacing probe for the balance pass (GAME_BALANCE.md). A plain player without staff:
// digs beds as long as money and time allow, sows the best affordable crop of the
// season, waters, weeds, feeds and sells everything at the market every day.
// No free money, no test deliveries. The run reports the pacing values that the
// balance pass compares with other farming games: first sale, cash after the first
// week and season, the day the first upgrade is affordable, and the deepest dip.
internal static class BalanceTrials  // ↳ Definiert die Klasse BalanceTrials
{  // ↳ Beginn von BalanceTrials
    public sealed record Pace(uint Seed,int FirstSale,decimal Week1,decimal Week2,decimal Season1,decimal Season2,  // ↳ Definiert den Datensatz Pace
        int Upgrade,int Beds,int Harvests,int Sold,int Lost,int Stalled,decimal Minimum,decimal End,decimal WorkMinutes,int LatestEnd,int WeatherLost,int Parcels=0,decimal LandSpent=0,int AllLand=0,int Units=0,long Neighbours=0,int Revised=0,int GoalsDone=0,int AllGoals=0,int Idle=0,decimal Unspent=0,  // ↳ Bewahrt halbe Arbeitsminuten beim Vergleich mehrerer Höfe.
        decimal[]? Turnover=null,int Spoiled=0,int Glass=0,int Points=0,int Rank=0,decimal GlassSpent=0,  // ↳ Behält die bisherigen Kennzahlen der Ausbauprobe bei.
        int Stock=0,int PartSales=0,int PartUnits=0,decimal PartRevenue=0);  // ↳ Erfasst den Restbestand sowie Zahl, Menge und Umsatz der Teilverkäufe.

    // World decisions in the mode "Täglich automatisch" (Bloom Economy, World, Dynamics). world 1: the core decides
    // every morning, as without a model. world 2: a stand-in for a local model that picks against the player wherever
    // it may: the neighbour grows the crop on most of the player's beds, the village asks for nothing in particular.
    // A model can only choose among the alternatives the core offers; world 2 plays the most hostile of them.
    sealed class Spite(Valley v):ILocalInference  // ↳ Definiert die Klasse Spite mit ILocalInference
    {  // ↳ Beginn von Spite
        public Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            string pick=q.Action==NeighbourSeason.Key?q.Ids.OrderByDescending(id=>v.F.Tiles.Count(t=>t.Crop==id)).First():  // ↳ Initialisiert pick mit je nach q.Action==NeighbourSeason… entweder q.Ids.OrderByDesc… oder q.Ids.Contains…
                q.Ids.Contains(DemandFocus.None)?DemandFocus.None:q.Ids[0];  // ↳ Sucht DemandFocus.None in q.Ids
            return Task.FromResult(JsonSerializer.Serialize(new{choice=pick,tone="direct"}));  // ↳ Liefert Task.FromResult(JsonSerializer.Serialize…
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Spite
    static readonly string[] WorldModules=["economy","world","dynamics"];  // ↳ Initialisiert WorldModules mit ["economy","world","dynamics"]
    // Goals of a growing farm (BP-094.08): the basket, one of each farm building with a use, and every parcel for sale.
    static readonly string[] GoalKinds=["stand","shed","pump","glass","coop","kitchen","pond"];  // ↳ Initialisiert GoalKinds mit ["stand","shed","pump","glass","coop"…

    const int GlassGoal=12;  // ↳ Die Messvariante betreibt höchstens zwölf Gewächshäuser.

    // expand: the player also buys the cheapest adjacent parcel whenever 40 € stay in the till afterwards.
    // careless: the player waters only every second day and never weeds or feeds the beds.
    public static Pace Play(uint seed,int days=56,int maxBeds=8,Action<Valley>? setup=null,bool expand=false,bool careless=false,int world=0,bool grow=false,bool glass=false,bool allowParts=false){  // ↳ Simuliert die gewählte Strategie ohne zusätzliche Spielregeln.
        grow|=glass;expand|=grow;  // ↳ Ausbau schließt Wachstum und den Kauf angrenzender Parzellen ein.
        var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
        setup?.Invoke(v);  // ↳ Setzt Play fort
        if(world>0)foreach(var module in WorldModules)Require(v.ConfigureMind(module,new(Assistance.Autonomous)).Ok,"KI-Einstellung "+module);  // ↳ Führt den Zweig aus, wenn world>0
        var service=world==2?new MindService(new Spite(v)):null;  // ↳ Initialisiert service mit je nach world==2 entweder new MindService… oder null
        var device=new ModelEndpoint(true);var load=new MachineLoad(.11,4096,512,.1);  // ↳ Initialisiert device mit ein neues Objekt vom Typ ModelEndpoint
        int revised=0;  // ↳ Initialisiert revised mit 0
        var built=new HashSet<string>();  // ↳ Initialisiert built mit ein neues Objekt vom Typ HashSet<string>
        int goalsDone=0,allGoals=0,idle=0,boughtThisSeason=0;  // ↳ Legt goalsDone, allGoals, idle, boughtThisSeason vom Typ int an
        decimal glassSpent=0;  // ↳ Summiert die tatsächlich bezahlten Gewächshäuser der Ausbauprobe.
        var houses=new List<int>();  // ↳ Nur in der Ausbauprobe werden die Gewächshäuser bewirtschaftet.
        bool soldOut=true;  // ↳ Vor der ersten Auswertung ist der Ausbau zulässig.
        int OpenGoals()=>(v.F.Up["bag"]==0?1:0)+GoalKinds.Count(k=>!built.Contains(k))+v.S.Land.Count(p=>p.Owner==-1)+  // ↳ Zählt noch offene feste Ziele und Grundstücke.
            (glass&&built.Contains("glass")&&soldOut&&houses.Count<GlassGoal?1:0);  // ↳ Berücksichtigt ein weiteres Haus nur bei geringem Verderb.
        bool Place(string kind){  // ↳ Definiert die lokale Funktion Place
            for(int i=0;i<3600;i++){  // ↳ Wiederholt den Schritt, solange i<3600
                var c=new Cell(i%60-30,i/60-30);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(!v.CheckSite(new Site(0,kind,c,0,0)).Ok)continue;  // ↳ Prüft die Fläche ohne Buchung.
                decimal before=v.F.Money;  // ↳ Erfasst die Kasse vor dem Bau.
                if(!v.Build(kind,c).Ok)continue;  // ↳ Nur tatsächlich errichtete Gebäude zählen.
                Require(before-v.F.Money==Spec.All[kind].Price&&v.F.Money>=40,"Baukosten und Rücklage "+kind);  // ↳ Prüft Ausgaben und Restkasse getrennt.
                if(kind=="glass"&&glass){  // ↳ Verknüpft die Kosten mit dem wirklich errichteten Gewächshaus.
                    houses.Add(v.At(c)!.Id);glassSpent+=before-v.F.Money;  // ↳ Erfasst die konkrete Fläche und ihre Zahlung.
                }  // ↳ Ende der Gebäudebuchung.
                return true;  // ↳ Beendet die Platzsuche.
            }  // ↳ Ende von Zählschleife
            return false;  // ↳ Liefert false
        }  // ↳ Ende von Place
        var beds=new List<Cell>();var ids=new List<int>();  // ↳ Initialisiert beds mit ein neues Objekt vom Typ List<Cell>
        int work=0;  // ↳ Initialisiert work mit 0
        void Require(bool ok,string what){if(!ok)throw new InvalidOperationException($"Balance · Start {seed} · Tag {v.F.Day} · {what}");}  // ↳ Definiert die lokale Funktion Require
        bool Try(Result r){  // ↳ Definiert die lokale Funktion Try
            if(!r.Ok)return false;  // ↳ Liefert false, falls !r.Ok
            work++;int guard=0;  // ↳ Erhöht work um eins
            while(v.Busy){Require(++guard<2400,"Weg");v.Advance(.25);}  // ↳ Wiederholt den Block, solange v.Busy
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Try
        bool Dig(){  // ↳ Definiert die lokale Funktion Dig
            for(int i=0;i<400;i++){  // ↳ Wiederholt den Schritt, solange i<400
                var c=new Cell(i%20-10,i/20-10);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(beds.Contains(c)||!v.CheckSite(new Site(0,"bed",c,0,0)).Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls beds.Contains(c)||!v.CheckSite(new Site…
                var known=v.F.Tiles.Select(t=>t.Id).ToHashSet();  // ↳ Initialisiert known mit v.F.Tiles.Select(t=>t.Id).ToHashSet()
                if(Try(v.Order("hoe",c))&&v.F.Tiles.FirstOrDefault(t=>!known.Contains(t.Id)) is {} made){beds.Add(c);ids.Add(made.Id);return true;}  // ↳ Führt den Zweig aus, wenn Try(v.Order("hoe",c))&&v.F.Tiles…
            }  // ↳ Ende von Zählschleife
            return false;  // ↳ Liefert false
        }  // ↳ Ende von Dig
        double PerDay(string k){  // ↳ Definiert die lokale Funktion PerDay
            var g=Valley.Content.Goods[k];  // ↳ Initialisiert g mit Valley.Content.Goods[k]
            int span=g.Days+Math.Max(0,g.Cycles-1)*g.Regrow;  // ↳ Initialisiert span mit g.Days+Math.Max(0,g.Cycles-1)*g.Regrow
            return (double)(g.Base*g.Yield*g.Cycles-g.Seed)/Math.Max(1,span);  // ↳ Liefert (double)(g.Base*g.Yield*g.Cycles-g.Seed…
        }  // ↳ Ende von PerDay
        Dig();Dig();  // ↳ Ruft Dig auf
        int partSales=0,partUnits=0;decimal partRevenue=0;  // ↳ Trennt tatsächlich abgeschlossene Teilverkäufe vom gesamten Absatz.
        int firstSale=0,upgrade=0,harvests=0,sold=0,stalled=0;  // ↳ Legt firstSale, upgrade, harvests, sold, stalled vom Typ int an
        decimal w1=0,w2=0,s1=0,s2=0,minimum=v.F.Money,landSpent=0;  // ↳ Legt w1, w2, s1, s2, minimum, landSpent vom Typ decimal an
        int parcels=0,allLand=0;  // ↳ Legt parcels, allLand vom Typ int an
        var used=new List<int>();  // ↳ Initialisiert used mit ein neues Objekt vom Typ List<int>
        // Units lost to drought, wet spells and late frost. The ledgers count per episode, so a drop starts a new one.
        int weather=0,lastLoss=0;  // ↳ Legt weather, lastLoss vom Typ int an
        int LossNow()=>(v.S.Dry?.Lost??0)+(v.S.Wet?.Lost??0)+(v.S.Frost?.Lost??0);  // ↳ Definiert die lokale Funktion LossNow
        var turnover=new decimal[(days+55)/56];  // ↳ Ordnet den Umsatz auch für angebrochene Jahre zu.
        int seasonHarvest=0,seasonSpoiled=0,spoiledBefore=0,today=0;  // ↳ Vergleicht Verderb und tatsächliche Ernte je Jahreszeit.
        void Tend(Cell pos,int id,int i,List<string> ranked){  // ↳ Pflegt Freiland und Gewächshaus mit derselben Arbeitsfolge.
            var bed=v.F.Tiles.FirstOrDefault(t=>t.Id==id);  // ↳ Sucht die Fläche über ihre dauerhafte Nummer.
            if(bed==null)return;  // ↳ Überspringt eine fehlende Fläche.
            if(bed.Ready){  // ↳ Zählt nur die tatsächlich im Bestand angekommene Ernte.
                int before=v.Stock;  // ↳ Trennt bereits vorhandene Ware von der neuen Ernte.
                if(Try(v.Order("harvest",pos))&&v.Stock>before){  // ↳ Ausgefallene Arbeiten liefern keine Ware.
                    harvests++;seasonHarvest+=v.Stock-before;  // ↳ Erfasst Vorgänge und Stückzahl getrennt.
                }  // ↳ Ende der Erntebuchung.
            }  // ↳ Ende der Reifeprüfung.
            if(bed.Crop==""&&ranked.Count>0){  // ↳ Führt den Zweig aus, wenn bed.Crop==""&&ranked.Count>0
                bool sown=false;  // ↳ Initialisiert sown mit false
                // Die drei besten Kulturen abwechseln, um das Angebot zu verteilen.
                foreach(var k in ranked.Skip(i%Math.Min(3,ranked.Count)).Concat(ranked)){  // ↳ Verarbeitet jedes k aus ranked.Skip(i%Math.Min(3,ranked.Count))…
                    if(v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost(k))Try(v.Buy(k));  // ↳ Ruft Try mit v.Buy(k) auf, falls v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost…
                    if(v.F.Seeds[k]>0&&Try(v.Order("sow",pos,k))){sown=true;break;}  // ↳ Führt den Zweig aus, wenn v.F.Seeds[k]>0&&Try(v.Order("sow",pos,k)…
                }  // ↳ Ende der Kulturwahl.
                if(!sown)stalled++;  // ↳ Erhöht stalled um eins, falls !sown
            }  // ↳ Ende der Aussaat.
            if(bed.Crop!=""&&careless){  // ↳ Führt den Zweig aus, wenn bed.Crop!=""&&careless
                if(today%2==0&&!v.Game.Wet(bed))Try(v.Order("water",pos));  // ↳ Die nachlässige Variante gießt nur jeden zweiten Tag.
            }else if(bed.Crop!=""){  // ↳ Ende von Bedingung bed.Crop!=""&&careless
                if(bed.Weed)Try(v.Order("weed",pos));  // ↳ Ruft Try mit v.Order("weed",pos) auf, falls bed.Weed
                if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14){  // ↳ Führt den Zweig aus, wenn !bed.Feed&&Math.Min(bed.Soil.N,Math.Min…
                    if(v.F.Items["compost"]==0&&v.F.Money>=v.Game.Cost("compost")+10)Try(v.Buy("compost"));  // ↳ Ruft Try mit v.Buy("compost") auf, falls v.F.Items["compost"]==0&&v.F.Money>=v…
                    if(v.F.Items["compost"]>0)Try(v.Order("feed",pos));  // ↳ Ruft Try mit v.Order("feed",pos) auf, falls v.F.Items["compost"]>0
                }  // ↳ Ende der Düngung.
                if(!v.Game.Wet(bed))Try(v.Order("water",pos));  // ↳ Ruft Try mit v.Order("water",pos) auf, falls !v.Game.Wet(bed)
            }  // ↳ Ende der Pflege.
        }  // ↳ Ende der gemeinsamen Pflege.
        for(int day=1;day<=days;day++){  // ↳ Wiederholt den Schritt, solange day<=days
            if(v.F.Day!=day)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls v.F.Day!=day
            today=day;  // ↳ Hält den aktuellen Pflegetag fest.
            // Upgrade threshold: the large basket, the first upgrade of the 3D farm (the 2D catalog's backpack is not sold there).
            if(upgrade==0&&v.F.Money>=Valley.BasketCost)upgrade=day;  // ↳ Setzt upgrade auf day, falls upgrade==0&&v.F.Money>=Valley.BasketCost
            if(beds.Count<maxBeds&&v.F.Money>=25+12*beds.Count)Dig();  // ↳ Ruft Dig auf, falls beds.Count<maxBeds&&v.F.Money>=25…
            int season=v.F.Season;  // ↳ Initialisiert season mit v.F.Season
            var ranked=v.F.Tiles.Count==0?[]:Valley.Content.Goods.Keys.Where(k=>Valley.Content.Crop(k)&&Valley.Content.Goods[k].Season.Contains(season))  // ↳ Initialisiert ranked mit je nach v.F.Tiles.Count==0 entweder [] oder Valley.Content…
                .OrderByDescending(PerDay).ToList();  // ↳ Ergänzt die Argumente von Valley.Content.Goods.Keys…
            for(int i=0;i<beds.Count;i++)Tend(beds[i],ids[i],i,ranked);  // ↳ Bewirtschaftet die Beete nach Jahreszeit.
            if(houses.Count>0){  // ↳ Für jedes bewirtschaftete Gewächshaus gilt die freie Kulturwahl.
                var any=Valley.Content.Goods.Keys.Where(Valley.Content.Crop).OrderByDescending(PerDay).ToList();  // ↳ Ordnet alle Kulturen nach dem erwarteten Tagesertrag.
                for(int i=0;i<houses.Count&&v.F.Day==day;i++)Tend(v.By(houses[i])!.At,houses[i],i,any);  // ↳ Berücksichtigt den Tageswechsel auch unter Glas.
            }  // ↳ Ende von Zählschleife
            foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
                var offer=v.Offer(v.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)
                if(offer!=null){  // ↳ Bei einem regulären Angebot handeln beide Varianten gleich.
                    int before=v.Stock;  // ↳ Die Marktmenge kann kleiner als die ursprüngliche Charge sein.
                    if(Try(v.Ship(offer)))sold+=before-v.Stock;  // ↳ Zählt den tatsächlichen Abgang.
                    continue;  // ↳ Keine zweite Fahrt für denselben Listeneintrag einplanen.
                }  // ↳ Ende des bisherigen Verkaufswegs.
                if(!allowParts||lot.N<2)continue;  // ↳ Die Gegenprobe ändert nur den Umgang mit abgelehnten Mehrstückangeboten.
                int free=v.FreeForSale(lot.K,lot.Q);  // ↳ Abgänge aus vorherigen Fahrten derselben Güte berücksichtigen.
                int wanted=Math.Min(lot.N,Math.Min(free,v.TransportLimit(false)));  // ↳ Wie im Verkaufsfenster auf freie Menge und Traglast begrenzen.
                decimal budget=v.Buyers.Max(a=>a.Wallet);  // ↳ Es muss ein einzelner Haushalt bezahlen können.
                if(wanted<2||v.Game.Value(lot.K,lot.Q,wanted)<=budget)continue;  // ↳ Keine Teilfahrt bei anderem Ablehnungsgrund.
                int count=wanted-1;  // ↳ Die größtmögliche Teilmenge unabhängig von der Anzeige von oben suchen.
                while(count>0&&v.Game.Value(lot.K,lot.Q,count)>budget)count--;  // ↳ Die Preisstaffel bei jeder Menge neu anwenden.
                if(count==0||v.Offer(v.Market.Id,lot.K,lot.Q,count) is not {} part)continue;  // ↳ Auch Weg und Käufer müssen tatsächlich verfügbar sein.
                var buyer=v.S.People[part.Buyer];  // ↳ Das Gegenkonto der konkreten Abnahme verfolgen.
                decimal cash=v.F.Money,wallet=buyer.Wallet;  // ↳ Beide Geldbestände unmittelbar vor der Fahrt sichern.
                Require(part.Units==count&&Try(v.Ship(part)),"Teilmenge zum Markt bringen");  // ↳ Verwendet die reguläre Freigabe und wartet die Übergabe ab.
                Require(v.FreeForSale(lot.K,lot.Q)==free-count&&v.F.Money==cash+part.Price&&  // ↳ Die übrige Ware muss frei bleiben und der Erlös eingehen.
                    buyer.Wallet==wallet-part.Price,"Teilmenge, Rest und Gegenkonto");  // ↳ Prüft die Zahlung unabhängig von der Hofkasse.
                sold+=count;partSales++;partUnits+=count;partRevenue+=part.Price;  // ↳ Erst nach erfolgter Übergabe erfassen.
            }  // ↳ Ende von Schleife über v.S.Lots.ToArray()
            if(firstSale==0&&v.F.Log.Gain>0)firstSale=day;  // ↳ Setzt firstSale auf day, falls firstSale==0&&v.F.Log.Gain>0
            if(expand&&v.F.Day==day&&v.S.Land.Where(p=>p.Owner==-1&&v.Adjacent(p)).OrderBy(v.LandPrice).FirstOrDefault() is {} plot&&  // ↳ Führt den Zweig aus, wenn expand&&v.F.Day==day&&v.S.Land.Where(p…
                v.F.Money>=v.LandPrice(plot)+40){  // ↳ Verknüpft die Teilausdrücke mit >=
                decimal before=v.F.Money;  // ↳ Initialisiert before mit v.F.Money
                Require(v.BuyLand(plot.Key).Ok,"Landkauf");  // ↳ Prüft „Landkauf“
                landSpent+=before-v.F.Money;parcels++;  // ↳ Ergänzt landSpent um before-v.F.Money
                if(!v.S.Land.Any(p=>p.Owner==-1))allLand=day;  // ↳ Setzt allLand auf day, falls !v.S.Land.Any(p=>p.Owner==-1)
            }  // ↳ Ende von Bedingung expand&&v.F.Day==day&&v.S.Land…
            if(grow&&v.F.Day==day){  // ↳ Führt den Zweig aus, wenn grow&&v.F.Day==day
                if(v.F.Up["bag"]==0&&v.F.Money>=Valley.BasketCost+40&&v.Upgrade().Ok){goalsDone++;boughtThisSeason++;}  // ↳ Führt den Zweig aus, wenn v.F.Up["bag"]==0&&v.F.Money>=Valley…
                foreach(var kind in GoalKinds){  // ↳ Verarbeitet jedes kind aus GoalKinds
                    if(built.Contains(kind)||v.F.Money<Spec.All[kind].Price+40)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls built.Contains(kind)||v.F.Money<Spec.All…
                    if(Place(kind)){built.Add(kind);goalsDone++;boughtThisSeason++;}  // ↳ Führt den Zweig aus, wenn Place(kind)
                }  // ↳ Ende von Schleife über GoalKinds
                if(glass&&built.Contains("glass")&&soldOut&&houses.Count<GlassGoal&&boughtThisSeason==0&&  // ↳ Prüft die vorige Jahreszeit und begrenzt zusätzliche Bauten.
                   v.F.Money>=Spec.All["glass"].Price+40&&Place("glass")){  // ↳ Nach dem Bau müssen mindestens vierzig Euro verfügbar bleiben.
                    goalsDone++;boughtThisSeason++;  // ↳ Erfasst das zusätzliche Haus und dessen Ausbauziel.
                }  // ↳ Ende der Erweiterung.
                if(allGoals==0&&OpenGoals()==0)allGoals=day;  // ↳ Setzt allGoals auf day, falls allGoals==0&&OpenGoals()==0
            }  // ↳ Ende von Bedingung grow&&v.F.Day==day
            if(v.F.Day!=day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.F.Day!=day
            // Clock time the plain player is done with the day (7:00 = 420 minutes).
            used.Add((int)Math.Round(v.F.Minutes));  // ↳ Ergänzt (int)Math.Round(v.F.Minutes) in used
            turnover[(day-1)/56]+=v.F.Log.Gain;  // ↳ Ordnet die Einnahmen dem laufenden Spieljahr zu.
            Require(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            // The core has booked its morning decisions. A model may revise each of them once.
            while(service!=null&&v.Brain.NextDaily() is {} ticket){  // ↳ Wiederholt den Block, solange service!=null&&v.Brain.NextDaily() is {}…
                string native=ticket.Selected;  // ↳ Initialisiert native mit ticket.Selected
                var answer=v.Brain.AskLocal(ticket,device,load,service:service).GetAwaiter().GetResult();  // ↳ Initialisiert answer mit v.Brain.AskLocal(ticket,device,load…
                Require(answer.FromModel&&v.Brain.Revise(ticket,answer).Ok,"Rückfrage "+ticket.Spec.Id);  // ↳ Prüft answer.FromModel&&v.Brain.Revise…
                if(ticket.Selected!=native)revised++;  // ↳ Erhöht revised um eins, falls ticket.Selected!=native
            }  // ↳ Ende von while-Schleife
            int loss=LossNow();weather+=loss>=lastLoss?loss-lastLoss:loss;lastLoss=loss;  // ↳ Initialisiert loss mit LossNow()
            minimum=Math.Min(minimum,v.F.Money);  // ↳ Setzt minimum auf den kleineren Wert aus (minimum,v.F.Money)
            if(day==7)w1=v.F.Money;  // ↳ Setzt w1 auf v.F.Money, falls day==7
            if(day==14)w2=v.F.Money;  // ↳ Setzt w2 auf v.F.Money, falls day==14
            if(day==14)s1=v.F.Money;  // ↳ Setzt s1 auf v.F.Money, falls day==14
            if(day==28)s2=v.F.Money;  // ↳ Setzt s2 auf v.F.Money, falls day==28
            // A season without a purchase and without an open goal left is a season without a goal.
            if(grow&&day%14==0){  // ↳ Bewertet jeweils vierzehn abgeschlossene Tage.
                seasonSpoiled=v.S.Spoiled-spoiledBefore;spoiledBefore=v.S.Spoiled;  // ↳ Ermittelt den neu eingetretenen Verderb.
                soldOut=seasonSpoiled*20<=Math.Max(seasonHarvest,1);seasonHarvest=0;  // ↳ Erlaubt höchstens ein verdorbenes Stück je zwanzig geernteten Einheiten.
                if(boughtThisSeason==0&&OpenGoals()==0)idle++;boughtThisSeason=0;  // ↳ Zählt Jahreszeiten ohne Kauf und ohne offenes Ziel.
            }  // ↳ Ende der Auswertung einer Jahreszeit.
        }  // ↳ Ende von Zählschleife
        if(glass)Require(v.Diary.Picks.Values.Sum(x=>x.Units)==sold+v.S.Spoiled+v.Stock,"Ernte, Absatz, Verderb und Bestand");  // ↳ Prüft die Mengenbilanz der Ausbauprobe.
        var fame=v.Standing();  // ↳ Übernimmt die tatsächliche Hofwertung.
        var order=used.OrderBy(x=>x).ToArray();  // ↳ Initialisiert order mit ein Array aus used.OrderBy(x=>x)
        return new(seed,firstSale,w1,w2,s1,s2,upgrade,beds.Count,harvests,sold,v.S.Flow?.Lost??0,stalled,minimum,v.F.Money,  // ↳ Liefert eine neue Instanz mit (seed,firstSale,w1,w2,s1,s2,upgrade,beds…
            order.Length==0?0:Measures.MedianOfSorted(order.Select(x=>(decimal)x).ToArray())-420,order.Length==0?0:order[^1],weather,parcels,landSpent,allLand,  // ↳ Ermittelt die mittlere Arbeitsdauer ab sieben Uhr und den spätesten Feierabend getrennt.
            v.Diary.Picks.Values.Sum(x=>x.Units),v.Neighbours.Sum(f=>f.Units),revised,goalsDone+parcels,allGoals,idle,v.F.Money,  // ↳ Verknüpft die Erntemengen mit dem erreichten Ausbau.
            turnover,v.S.Spoiled,houses.Count,fame.Points,fame.Rank,glassSpent,v.Stock,partSales,partUnits,partRevenue);  // ↳ Übernimmt die Messwerte für den Vergleich der Varianten.
    }  // ↳ Ende von Play

    // Variants change only the starting state of the probe, never the game rules.
    static readonly (string Name,Action<Valley>? Setup,bool Expand,bool Careless,int World)[] Variants=[  // ↳ Initialisiert Variants mit [ ("Stand",null,false,false,0),…
        ("Stand",null,false,false,0),  // ↳ Ergänzt das Feld Variants
        ("Saatpaket",v=>{v.F.Seeds["radish"]=6;v.F.Seeds["lettuce"]=2;},false,false,0),  // ↳ Ergänzt das Feld Variants
        ("Startgeld 45",v=>v.F.Money=45,false,false,0),  // ↳ Ergänzt das Feld Variants
        ("Landkauf",null,true,false,0),  // ↳ Ergänzt das Feld Variants
        ("Nachlässig",null,false,true,0),  // ↳ Ergänzt das Feld Variants
        ("Talgeschehen",null,false,false,1),  // ↳ Ergänzt das Feld Variants
        ("Talgeschehen mit Gegenmodell",null,false,false,2),  // ↳ Ergänzt das Feld Variants
    ];  // ↳ Ergänzt das Feld Variants
    static uint WorldSeed(int index)=>unchecked(263u+2654435761u*(uint)index);  // ↳ Nutzt in allen Reihen dieselbe reproduzierbare Weltfolge.
    public static void CompareParts(int worlds,int days){  // ↳ Misst nur das Ausbaupaar, ohne die reguläre Balanceprobe zu verlängern.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(worlds);  // ↳ Eine leere Reihe kann keine Wirkung belegen.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);  // ↳ Mindestens einen Spieltag beobachten.
        int sales=0,units=0,less=0,equal=0;  // ↳ Vergleicht die Richtung des Verderbs paarweise je Welt.
        string Summary(Pace p)=>  // ↳ Getrennte Endwerte zeigen auch spätere Folgen unterschiedlicher Investitionen.
            $"{p.Glass} Häuser für {p.GlassSpent:F2} € · {p.Units} geerntet · {p.Sold} verkauft · {p.Spoiled} verdorben · {p.Stock} Rest"+  // ↳ Alle Einheiten müssen am Ende erklärt sein.
            $" · Umsatz {p.Turnover!.Sum():F2} € · Kasse {p.End:F2} € · Arbeit {p.WorkMinutes} min pro Tag im Median";  // ↳ Umsätze nicht mit der Kasse gleichsetzen.
        for(int i=0;i<worlds;i++){  // ↳ Beide Strategien nacheinander am gleichen Startwert spielen.
            uint seed=WorldSeed(i);byte[] start=[];  // ↳ Nur die Ausgangslage des aktuellen Paares vorhalten.
            var full=Play(seed,days,setup:v=>start=ValleyStore.Encode(v),glass:true);  // ↳ Zuerst die bisherige Ausbauvariante messen.
            var split=Play(seed,days,setup:v=>{  // ↳ Bis zur ersten bewussten Teilfreigabe gilt dieselbe Strategie.
                if(!start.SequenceEqual(ValleyStore.Encode(v)))throw new InvalidOperationException($"Abweichender Start {seed}");  // ↳ Die Ausgangslage bytegenau prüfen.
            },glass:true,allowParts:true);  // ↳ Nur die zweite Spielweise nimmt kleinere Marktangebote an.
            if(split.PartSales==0&&(!full.Turnover!.SequenceEqual(split.Turnover!)||  // ↳ Ohne Eingriff müssen alle Jahresumsätze centgenau übereinstimmen.
                full!=(split with{Turnover=full.Turnover})))throw new InvalidOperationException($"Abweichung ohne Teilverkauf {seed}");  // ↳ Vergleicht auch alle übrigen Kennzahlen, unabhängig von der Textausgabe.
            sales+=split.PartSales;units+=split.PartUnits;  // ↳ Die Zahl realer Übergaben und Stücke getrennt zählen.
            if(split.Spoiled<full.Spoiled)less++;else if(split.Spoiled==full.Spoiled)equal++;  // ↳ Auch unveränderten oder höheren Verderb zulassen.
            Console.WriteLine($"AUSBAU {seed} · {days} Tage · {Summary(full)}");  // ↳ Gibt die Referenz für diese Welt aus.
            Console.WriteLine($"TEILMENGEN {seed} · {split.PartSales} Teilverkäufe mit {split.PartUnits} Stück für {split.PartRevenue:F2} € · {Summary(split)}");  // ↳ Der Teilumsatz ist im Gesamtumsatz enthalten.
        }  // ↳ Ende der paarweisen Messung.
        Console.WriteLine($"OK AUSBAUVERGLEICH · {worlds} {(worlds==1?"Welt":"Welten")} · {sales} Teilverkäufe mit {units} Stück · Verderb in {less} geringer, {equal} gleich, {worlds-less-equal} höher");  // ↳ Vermeidet die Behauptung, Teilverkäufe würden stets weniger Verderb bewirken.
    }  // ↳ Ende der Teilmengenprobe.
    public static void Run(int worlds,int days){  // ↳ Definiert die Aktion Run
        foreach(var (name,setup,expand,careless,world) in Variants)Run(worlds,days,name,setup,expand,careless,world);  // ↳ Setzt Run fort
        Run(worlds,days,"Wachstum",null,true,false,0,true);  // ↳ Ruft Run auf
        Run(worlds,days,"Ausbau",null,true,false,0,true,true);  // ↳ Misst zusätzlich die Nutzung eigener Gewächshäuser.
    }  // ↳ Ende von Run
    static void Run(int worlds,int days,string variant,Action<Valley>? setup,bool expand,bool careless,int world,bool grow=false,bool glass=false){  // ↳ Führt jede Variante mit denselben Startwerten aus.
        var all=new List<Pace>();  // ↳ Initialisiert all mit ein neues Objekt vom Typ List<Pace>
        for(int s=0;s<worlds;s++){  // ↳ Wiederholt den Schritt, solange s<worlds
            uint seed=WorldSeed(s);  // ↳ Startet aus derselben Weltfolge wie der Teilmengenvergleich.
            var p=Play(seed,days,8,setup,expand,careless,world,grow,glass);all.Add(p);  // ↳ Spielt die gewählte Strategie bis zum Messende.
        }  // ↳ Ende von Zählschleife
        static string Clock(decimal m)=>$"{(int)m/60}:{(int)m%60:00}"+(m%1==0?"":":30");  // ↳ Zeigt eine halbe Minute beim Median zweier ganzzahliger Feierabendzeiten als 30 Sekunden.
        static decimal Median(IEnumerable<decimal> xs){var a=xs.OrderBy(x=>x).ToArray();return a.Length==0?0:Measures.MedianOfSorted(a);}  // ↳ Mittelt auch über eine gerade Anzahl von Welten beide mittleren Werte.
        Console.WriteLine($"BALANCE {variant} · {worlds} Welten · {days} Tage · erster Verkauf Tag {Median(all.Select(p=>(decimal)p.FirstSale))} · Woche 1 {Median(all.Select(p=>p.Week1))} € · Tag 28 {Median(all.Select(p=>p.Season2))} € · Ende {Median(all.Select(p=>p.End))} € · erster Ausbau bezahlbar Tag {Median(all.Select(p=>(decimal)p.Upgrade))} · tiefster Stand {Median(all.Select(p=>p.Minimum))} € · Ernten {Median(all.Select(p=>(decimal)p.Harvests))} mit {Median(all.Select(p=>(decimal)p.Units))} Stück · Tag 14 {Median(all.Select(p=>p.Week2))} € · Arbeitszeit je Tag {Median(all.Select(p=>p.WorkMinutes))} min · spätester Feierabend {Clock(Median(all.Select(p=>(decimal)p.LatestEnd)))} Uhr · Wetterverlust {Median(all.Select(p=>(decimal)p.WeatherLost))} Stück (höchstens {all.Max(p=>p.WeatherLost)}) · Beete {Median(all.Select(p=>(decimal)p.Beds))} · Leerlauf {Median(all.Select(p=>(decimal)p.Stalled))}"+  // ↳ Gibt den Weltenvergleich ohne vorzeitiges Abschneiden der halben Feierabendminute aus.
            (world>0?$" · Nachbarlieferungen {Median(all.Select(p=>(decimal)p.Neighbours))} Stück · Modell änderte {Median(all.Select(p=>(decimal)p.Revised))} Entscheidungen":"")+  // ↳ Ergänzt die Argumente von Console.WriteLine
            (grow?$" · Ziele erreicht {Median(all.Select(p=>(decimal)p.GoalsDone))} · alle Ziele Tag {Median(all.Select(p=>(decimal)(p.AllGoals==0?days+1:p.AllGoals)))} · Jahreszeiten ohne Ziel {Median(all.Select(p=>(decimal)p.Idle))} von {days/14} · Kasse ohne Verwendung {Median(all.Select(p=>p.Unspent))} €"+  // ↳ Fasst Investitionen und Leerlauf zusammen.
                $" · Umsatz je Jahr {string.Join(" / ",Enumerable.Range(0,(days+55)/56).Select(y=>Median(all.Select(p=>p.Turnover![y]))+" €"))} · verdorben {Median(all.Select(p=>(decimal)p.Spoiled))} Stück · Ansehen {Median(all.Select(p=>(decimal)p.Points))} (Rang {Median(all.Select(p=>(decimal)p.Rank+1))})":"")+  // ↳ Vergleicht Umsatz, Verluste und Ansehen der Höfe.
            (glass?$" · Gewächshäuser {Median(all.Select(p=>(decimal)p.Glass))} (höchstens {all.Max(p=>p.Glass)}) · Baukosten {Median(all.Select(p=>p.GlassSpent))} €":"")+  // ↳ Zeigt die bewirtschafteten Häuser und deren Baukosten.
            (expand?$" · Parzellen {Median(all.Select(p=>(decimal)p.Parcels))} für {Median(all.Select(p=>p.LandSpent))} € · alle gekauft Tag {Median(all.Select(p=>(decimal)(p.AllLand==0?days+1:p.AllLand)))}":""));  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run
}  // ↳ Ende von BalanceTrials
