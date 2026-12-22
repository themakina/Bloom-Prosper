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
        int Stock=0,int PartSales=0,int PartUnits=0,decimal PartRevenue=0,int GlassYear1=0,int GlassYear2=0);  // ↳ Erfasst Restbestand, Teilverkäufe und die Häuser am Ende des ersten und zweiten Jahres.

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
    // show: Am Schautag reicht der Hof vor dem Verkauf je Schauklasse seine beste Charge ein (Messung des Meisterbriefs, BP-094.15).
    public static Pace Play(uint seed,int days=56,int maxBeds=8,Action<Valley>? setup=null,bool expand=false,bool careless=false,int world=0,bool grow=false,bool glass=false,bool allowParts=false,bool show=false)=>  // ↳ Erhält Schnittstelle und Vorgaben des bisherigen Versuchs.
        Simulate(seed,days,maxBeds,setup,expand,careless,world,grow,glass,allowParts,null,show);  // ↳ Die bisherigen Ausgaben erhalten keine zusätzlichen Messungen.
    static Pace Simulate(uint seed,int days,int maxBeds,Action<Valley>? setup,bool expand,bool careless,int world,bool grow,bool glass,bool allowParts,TrialBook? meter,bool show=false){  // ↳ Alle Varianten folgen denselben Ausbauentscheidungen.
        grow|=glass;expand|=grow;  // ↳ Ausbau schließt Wachstum und den Kauf angrenzender Parzellen ein.
        var v=meter?.World??Valley.Create(seed);  // ↳ Der Bilanzlauf verwendet eine eigene geladene Kopie jedes Startstands.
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
                decimal before=v.F.Money,price=v.NextPrice(kind);  // ↳ Erfasst die Kasse und den Preis samt Baugebühr vor dem Bau.
                if(!v.Build(kind,c).Ok)continue;  // ↳ Nur tatsächlich errichtete Gebäude zählen.
                Require(before-v.F.Money==price&&v.F.Money>=40,"Baukosten und Rücklage "+kind);  // ↳ Prüft Ausgaben und Restkasse getrennt.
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
            while(v.Busy){  // ↳ Auch im Messlauf gilt dieselbe Weggrenze wie bisher.
                Require(++guard<2400,"Weg");  // ↳ Hängende Aufträge melden statt ihre Zeit zu unterschlagen.
                if(meter==null)v.Advance(.25);else meter.Advance();  // ↳ Nur die Bilanz erfasst die eigentliche Auftragsdauer.
                if(meter!=null&&v.F.Day>days)return false;  // ↳ Der Messzeitraum endet am letzten Tageswechsel, auch bei einer laufenden Lieferung.
            }  // ↳ Ende dieses Auftrags.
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
        int glassYear1=0,glassYear2=0;  // ↳ Häuser am Ende des ersten und zweiten Spieljahres.
        int seasonHarvest=0,seasonSpoiled=0,spoiledBefore=0,today=0;  // ↳ Vergleicht Verderb und tatsächliche Ernte je Jahreszeit.
        void Tend(Cell pos,int id,int i,List<string> ranked){  // ↳ Pflegt Freiland und Gewächshaus mit derselben Arbeitsfolge.
            if(meter!=null&&v.F.Day!=today)return;  // ↳ Nach automatischem Tageswechsel erst den nächsten Tag planen.
            var bed=v.F.Tiles.FirstOrDefault(t=>t.Id==id);  // ↳ Sucht die Fläche über ihre dauerhafte Nummer.
            if(bed==null)return;  // ↳ Überspringt eine fehlende Fläche.
            if(bed.Ready){  // ↳ Zählt nur die tatsächlich im Bestand angekommene Ernte.
                int before=v.Stock;  // ↳ Trennt bereits vorhandene Ware von der neuen Ernte.
                if(Try(v.Order("harvest",pos))&&v.Stock>before){  // ↳ Ausgefallene Arbeiten liefern keine Ware.
                    harvests++;seasonHarvest+=v.Stock-before;  // ↳ Erfasst Vorgänge und Stückzahl getrennt.
                }  // ↳ Ende der Erntebuchung.
            }  // ↳ Ende der Reifeprüfung.
            if(meter!=null&&v.F.Day!=today)return;  // ↳ Ein Ernteweg nach Mitternacht darf keine Folgesaat im Vortag auslösen.
            if(bed.Crop==""&&ranked.Count>0){  // ↳ Führt den Zweig aus, wenn bed.Crop==""&&ranked.Count>0
                bool sown=false;  // ↳ Initialisiert sown mit false
                // Die drei besten Kulturen abwechseln, um das Angebot zu verteilen.
                foreach(var k in ranked.Skip(i%Math.Min(3,ranked.Count)).Concat(ranked)){  // ↳ Verarbeitet jedes k aus ranked.Skip(i%Math.Min(3,ranked.Count))…
                    if(v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost(k))Try(v.Buy(k));  // ↳ Ruft Try mit v.Buy(k) auf, falls v.F.Seeds[k]==0&&v.F.Money>=v.Game.Cost…
                    if(v.F.Seeds[k]>0&&Try(v.Order("sow",pos,k))){sown=true;break;}  // ↳ Führt den Zweig aus, wenn v.F.Seeds[k]>0&&Try(v.Order("sow",pos,k)…
                }  // ↳ Ende der Kulturwahl.
                if(!sown)stalled++;  // ↳ Erhöht stalled um eins, falls !sown
            }  // ↳ Ende der Aussaat.
            if(meter!=null&&v.F.Day!=today)return;  // ↳ Die Pflege nach später Aussaat gehört in die neue Tagesplanung.
            if(bed.Crop!=""&&careless){  // ↳ Führt den Zweig aus, wenn bed.Crop!=""&&careless
                if(today%2==0&&!v.Game.Wet(bed))Try(v.Order("water",pos));  // ↳ Die nachlässige Variante gießt nur jeden zweiten Tag.
            }else if(bed.Crop!=""){  // ↳ Ende von Bedingung bed.Crop!=""&&careless
                if(bed.Weed)Try(v.Order("weed",pos));  // ↳ Ruft Try mit v.Order("weed",pos) auf, falls bed.Weed
                if(meter!=null&&v.F.Day!=today)return;  // ↳ Nach einem nächtlichen Wechsel erst den Bedarf neu berechnen.
                if(!bed.Feed&&Math.Min(bed.Soil.N,Math.Min(bed.Soil.P,bed.Soil.K))<14){  // ↳ Führt den Zweig aus, wenn !bed.Feed&&Math.Min(bed.Soil.N,Math.Min…
                    if(v.F.Items["compost"]==0&&v.F.Money>=v.Game.Cost("compost")+10)Try(v.Buy("compost"));  // ↳ Ruft Try mit v.Buy("compost") auf, falls v.F.Items["compost"]==0&&v.F.Money>=v…
                    if(v.F.Items["compost"]>0)Try(v.Order("feed",pos));  // ↳ Ruft Try mit v.Order("feed",pos) auf, falls v.F.Items["compost"]>0
                }  // ↳ Ende der Düngung.
                if(meter!=null&&v.F.Day!=today)return;  // ↳ Keine Bewässerung auf Grundlage des vorigen Wetters starten.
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
            if(meter!=null&&v.F.Day==day&&meter.Rule!=null)meter.Decide(days,Try);  // ↳ Erst nach der Pflege vor der täglichen Marktrunde vergleichen.
            if(show&&v.F.Day==day&&v.ShowToday)foreach(var c in ShowBook.Classes)  // ↳ Am Schautag jede Klasse einmal, bevor die Ware verkauft wird.
                foreach(var lot in v.S.Lots.Where(l=>c.Items.Contains(l.K)).OrderByDescending(l=>l.Q).ToArray())  // ↳ Chargen der Klasse, beste Güte zuerst.
                    if(v.EnterShow(c.Key,lot.Id).Ok)break;  // ↳ Ein Stück je Klasse, abgelehnte Chargen überspringen.
            foreach(var lot in v.S.Lots.ToArray()){  // ↳ Verarbeitet jedes lot aus v.S.Lots.ToArray()
                if(meter!=null&&v.F.Day!=day)break;  // ↳ Nur Ware aus der noch aktuellen Tagesplanung anbieten.
                if(meter?.Rule is "wege" or "kontrolle"&&meter.Bundle(lot,Try))continue;  // ↳ Die kombinierte Regel und die Kontrolle bündeln gleiche Ware auf dem Marktweg.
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
                    if(built.Contains(kind)||v.F.Money<v.NextPrice(kind)+40)continue;  // ↳ Überspringt eine Bauart, die schon steht oder deren Preis samt Baugebühr und Rücklage fehlt.
                    if(Place(kind)){built.Add(kind);goalsDone++;boughtThisSeason++;}  // ↳ Führt den Zweig aus, wenn Place(kind)
                }  // ↳ Ende von Schleife über GoalKinds
                if(glass&&built.Contains("glass")&&soldOut&&houses.Count<GlassGoal&&boughtThisSeason==0&&  // ↳ Prüft die vorige Jahreszeit und begrenzt zusätzliche Bauten.
                   v.F.Money>=v.NextPrice("glass")+40&&Place("glass")){  // ↳ Nach dem Bau samt Baugebühr müssen mindestens vierzig Euro verfügbar bleiben.
                    goalsDone++;boughtThisSeason++;  // ↳ Erfasst das zusätzliche Haus und dessen Ausbauziel.
                }  // ↳ Ende der Erweiterung.
                if(allGoals==0&&OpenGoals()==0)allGoals=day;  // ↳ Setzt allGoals auf day, falls allGoals==0&&OpenGoals()==0
            }  // ↳ Ende von Bedingung grow&&v.F.Day==day
            if(v.F.Day!=day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.F.Day!=day
            // Clock time the plain player is done with the day (7:00 = 420 minutes).
            used.Add((int)Math.Round(v.F.Minutes));  // ↳ Ergänzt (int)Math.Round(v.F.Minutes) in used
            turnover[(day-1)/56]+=v.F.Log.Gain;  // ↳ Ordnet die Einnahmen dem laufenden Spieljahr zu.
            if(day==56)glassYear1=houses.Count;if(day==112)glassYear2=houses.Count;  // ↳ Hält fest, wie schnell die Ausbauprobe Häuser baut.
            Require(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            meter?.Closed();  // ↳ Erst nach Verderb, Buchung und Verarbeitung auswerten.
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
        if(meter!=null)sold=meter.Sales;  // ↳ Bei Mitternacht können auch Verluste den Bestand während einer Fahrt verringern.
        if(glass)Require(v.Diary.Picks.Values.Sum(x=>x.Units)==sold+v.S.Spoiled+v.Stock+(meter?.Converted??0),"Ernte, Absatz, Verderb und Bestand");  // ↳ Ergänzt verbrauchte Zutaten abzüglich der bereits mitgezählten Produkte.
        var fame=v.Standing();  // ↳ Übernimmt die tatsächliche Hofwertung.
        var order=used.OrderBy(x=>x).ToArray();  // ↳ Initialisiert order mit ein Array aus used.OrderBy(x=>x)
        return new(seed,firstSale,w1,w2,s1,s2,upgrade,beds.Count,harvests,sold,v.S.Flow?.Lost??0,stalled,minimum,v.F.Money,  // ↳ Liefert eine neue Instanz mit (seed,firstSale,w1,w2,s1,s2,upgrade,beds…
            order.Length==0?0:Measures.MedianOfSorted(order.Select(x=>(decimal)x).ToArray())-420,order.Length==0?0:order[^1],weather,parcels,landSpent,allLand,  // ↳ Ermittelt die mittlere Arbeitsdauer ab sieben Uhr und den spätesten Feierabend getrennt.
            v.Diary.Picks.Values.Sum(x=>x.Units),v.Neighbours.Sum(f=>f.Units),revised,goalsDone+parcels,allGoals,idle,v.F.Money,  // ↳ Verknüpft die Erntemengen mit dem erreichten Ausbau.
            turnover,v.S.Spoiled,houses.Count,fame.Points,fame.Rank,glassSpent,v.Stock,partSales,partUnits,partRevenue,glassYear1,glassYear2);  // ↳ Übernimmt die Messwerte für den Vergleich der Varianten.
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
    sealed class TrialBook  // ↳ Die Probe hält nur ihre eigenen Summen, alle Spielentscheidungen bleiben beim normalen Hof.
    {  // ↳ Beginn der Einzelbilanz.
        public readonly Valley World;  // ↳ Jede Wiederholung hat eine eigene Startkopie.
        readonly string label;  // ↳ Nennt im Fehlerfall Variante und Weltwert.
        readonly decimal opening;  // ↳ Anfangskasse vor dem ersten Spatenstich.
        readonly int oldWaste;  // ↳ Aus dem Startbestand übernommener Verderb ist kein neuer Verlust.
        readonly SortedDictionary<string,Article> articles=new(StringComparer.Ordinal);  // ↳ Feste Reihenfolge unabhängig von der Sprache des Rechners.
        public int Converted=>articles.Values.Sum(x=>x.Input-x.Made)+jars.Count;  // ↳ Nur die bereits abgeholten Produkte sind in Absatz, Verderb oder Lager enthalten.
        public string? Rule {get;init;}  // ↳ Ohne Regel bleibt der bisherige Versuch unverändert.
        public Action<int,Valley>? CompareDay {get;init;}  // ↳ Optional die unveränderte Spielwelt direkt nach jeder Tagesabrechnung prüfen.
        public int Views,Bundles,Pairs,Affordable,Prepared;  // ↳ Hält Sichtungen, Wegbündel, geeignete Paare, zahlungsfähige Nachfrage und wirkliche Ansätze auseinander.
        public Impact Measure()=>new(articles.Where(x=>!Valley.Content.Recipe(x.Key)).Sum(x=>x.Value.Lost),  // ↳ Rohverluste ohne Gerichte aus der Küche.
            articles.Where(x=>Valley.Content.Recipe(x.Key)).Sum(x=>x.Value.Lost),articles.Values.Sum(x=>x.Picked),  // ↳ Erfasst auch verdorbene Gläser im Abholfach.
            Math.Round((decimal)minutes,6),income,expense,articles.Values.Sum(x=>x.Input),articles.Values.Sum(x=>x.Made),  // ↳ Die Zeitauflösung liegt weit unter einem Simulationsschritt.
            articles.Where(x=>Valley.Content.Recipe(x.Key)).Sum(x=>x.Value.Sold),World.F.Kitchen.Count);  // ↳ Offene Ansätze und Abholungen nicht als Absatz werten.
        public void Decide(int end,Func<Result,bool> work){  // ↳ Nur in der Probe gibt es diese feste Küchenregel.
            var v=World;int day=v.F.Day;  // ↳ Die Sichtung bezieht sich auf den heutigen Vorrat.
            if(Rule is "paare" or "wege"){  // ↳ Nur die beiden Küchenregeln holen fertige Ansätze ab.
                foreach(var w in v.S.Workshops)foreach(int id in w.Ready.Keys.ToArray()){  // ↳ Schon fertige Ware braucht einen eigenen Weg.
                    if(v.Stock<v.Capacity&&!work(v.FetchJar(w.Id,id)))return;  // ↳ Volles Lager lässt das Glas im Abholfach.
                    if(v.F.Day!=day)return;  // ↳ Ein Tageswechsel beendet die Entscheidung.
                }  // ↳ Ende der Abholungen.
            }  // ↳ Ende der zusätzlichen Arbeit.
            foreach(var lot in v.S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id)){  // ↳ Die älteste verfügbare Rohware hat Vorrang.
                if(v.FreeForSale(lot)==0||Valley.Content.Recipe(lot.K))continue;  // ↳ Keine gebundenen, fremden oder fertigen Stücke verarbeiten.
                var view=v.CompareLot(lot.Id);Views++;  // ↳ B und C lesen dieselbe Spielvorschau mit echten Lager- und Preisgrenzen.
                if(Rule is "blick" or "kontrolle"||view.Cook is not {Block:"",Need:2} cook||cook.Ready>end||v.F.Kitchen.Count!=0)continue;  // ↳ Nur ein gemeinsamer, vor Prüfende abholbarer Ansatz zur Zeit.
                if(v.DealSale(lot.K,lot.Q,2).Reduced>0||cook.Lots.Count!=2||cook.Lots[0]!=lot.Id)continue;  // ↳ Kein Entzug zugesagter Ware und kein fremdes erstes Rohstück.
                if(lot.Until>day+1&&v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!=null)continue;  // ↳ Noch gut haltbare, als Posten verkäufliche Ware bleibt für den Markt.
                Pairs++;  // ↳ Zwei gleiche freie Stücke und alle Küchenmittel stehen bereit.
                if(!v.DoorShares(cook.Recipe,lot.Q).Any(x=>x.Units>0&&v.S.People[x.Household].Wallet>=x.Top))continue;  // ↳ Ein Haushalt muss heute Bedarf und Geld für das erste Stück haben.
                Affordable++;  // ↳ Das ist ein heutiges Signal und keine Zusage für den Abholtag.
                if(work(v.ConfirmLot(view,"cook"))&&v.F.Kitchen.Count>0)Prepared++;  // ↳ Zählt nur am Herd verbuchte Ansätze.
                return;  // ↳ Ein Haushaltsetat darf nicht gleichzeitig mehrere neue Ansätze begründen.
            }  // ↳ Ende der Auswahl vor der Marktrunde.
        }  // ↳ Ende der Verarbeitungsregel.
        public bool Bundle(Lot lot,Func<Result,bool> work){  // ↳ Verkauft zusammenpassende Posten auf einer gemeinsamen Fahrt.
            var v=World;  // ↳ Ein früherer Marktweg kann schon die ganze Charge erfasst haben.
            if(v.FindLot(lot.Id) is not {} current)return true;  // ↳ Keine zweite Fahrt für bereits verkaufte Stücke.
            int n=Math.Min(v.FreeForSale(lot.K,lot.Q),v.TransportLimit(false));  // ↳ Gleiches Produkt und gleiche Güte aus dem Haus.
            if(n<=current.N||v.Offer(v.Market.Id,lot.K,lot.Q,n) is not {} bid||bid.Units!=n)return false;  // ↳ Ohne zahlungsfähigen Käufer bleibt der gewöhnliche Einzelweg.
            if(work(v.Ship(bid)))Bundles++;  // ↳ Keine Zeitpauschale, der wirkliche Weg wird mitgemessen.
            return true;  // ↳ Die normale Marktrunde bearbeitet danach den nächsten Posten.
        }  // ↳ Ende der zusätzlichen Wegeregel.
        public int Sales=>articles.Values.Sum(row=>row.Sold);  // ↳ Liefert gebuchte Verkäufe für die bestehende Gesamtprüfung.
        readonly HashSet<int> batches=[];  // ↳ Eine verarbeitete Zutat gehört genau zu einem angesetzten Glas.
        readonly Dictionary<int,(string Key,int Until)> jars=[];  // ↳ Fertige Gläser in der Küche sind Bestand, auch vor der Abholung.
        decimal income,expense,capital,finance;  // ↳ Geldflüsse getrennt von Abschreibung und bewertetem Bestand erfassen.
        double minutes;  // ↳ Zeit der eigenen Aufträge einschließlich ihrer Wege.
        int days;  // ↳ Zählt gebuchte Tage statt durchlaufener Schleifen.
        sealed class Article  // ↳ Physische Mengen einer einzigen Ware.
        {  // ↳ Beginn einer Warenzeile.
            public int Start,Picked,Sold,Input,Made,Expired,JarLoss,Own,Left,Bound;  // ↳ Verfall in der Küche und aus dem Lager bleibt unterscheidbar.
            public int Lost=>Expired+JarLoss;  // ↳ Noch nicht abgeholte Gläser haben keine Lagercharge.
        }  // ↳ Ende einer Warenzeile.
        Article Row(string key){  // ↳ Weder Sorten noch Güten als zusätzliche Ernte zählen.
            if(!articles.TryGetValue(key,out var row))articles.Add(key,row=new());  // ↳ Übernimmt auch erst später auftretende Ware.
            return row;  // ↳ Liefert das laufende Artikelkonto.
        }  // ↳ Ende der Kontosuche.
        public TrialBook(Valley v,string name){  // ↳ Startet vor dem ersten Auftrag.
            World=v;label=$"{name} · Hof {v.S.Seed}";opening=v.F.Money;oldWaste=v.S.Spoiled;  // ↳ Beide Strategien starten nach dem Laden am selben Tag.
            Check(v.F.Day==1&&v.F.Kitchen.Count==0&&v.F.Log.Gain==0&&v.F.Log.Cost==0,"Start ohne Buchungen oder offene Küche");  // ↳ Keine Altfälle in den Messzeitraum mischen.
            foreach(var lot in v.S.Lots)Row(lot.K).Start+=lot.N;  // ↳ Die anfänglichen Chargen zählen nicht als Ernte.
        }  // ↳ Ende der Eröffnung.
        void Check(bool ok,string detail){  // ↳ Fehler enthalten den verantwortlichen Hof und Tag.
            if(!ok)throw new InvalidOperationException($"{label} · Tag {World.F.Day} · {detail}");  // ↳ Kein Erfolg bei fehlendem Beleg.
        }  // ↳ Ende der Sperrprüfung.
        public void Advance(){  // ↳ Teilt die normale Viertelminute wie der Spielkern in fünf Wachschritte.
            for(int i=0;i<5;i++){  // ↳ Der Spieltakt endet weiterhin nach einer Viertelminute.
                var f=World.F;int day=f.Day;double before=f.Played;  // ↳ Die durchlaufende Uhr enthält keinen Sprung beim Tagesabschluss.
                bool working=World.Player.Jobs.Count>0;  // ↳ Warten auf andere und die freie Zeit nach dem letzten Auftrag ausnehmen.
                int jar=working&&World.Player.Jobs[0].Tool=="jar"?World.Player.Jobs[0].Units:0;  // ↳ Nur die tatsächlich abgeholte Charge wechselt den Lagerort.
                World.Advance(.05);  // ↳ Der Kern entscheidet über Laufzeit, Geschwindigkeit und automatische Mitternacht.
                if(working)minutes+=(f.Played-before)*Valley.ClockRate;  // ↳ Auch der letzte Schritt vor Mitternacht zählt.
                if(jar>0&&World.Pot(jar)==null&&World.S.Lots.Any(x=>x.K==jars.GetValueOrDefault(jar).Key))jars.Remove(jar);  // ↳ Das abgeholte Glas liegt als reguläre Charge vor.
                if(f.Day!=day){Closed();return;}  // ↳ Automatische und manuelle Abschlüsse genau einmal abrechnen.
            }  // ↳ Ende der Zeitmessung dieses Abschnitts.
        }  // ↳ Ende der Wegmessung.
        void Kitchen(Daybook log){  // ↳ Tatsächliche Entnahmen von der Fertigstellung und Einlagerung unterscheiden.
            Dictionary<string,int> made=[];  // ↳ Die erstmals fertigen Gläser müssen dem Tagesbeleg entsprechen.
            foreach(var pot in World.F.Kitchen){  // ↳ Ein Ansatz braucht mindestens eine Nacht und bleibt bis zur Abholung in der Küche.
                if(batches.Add(pot.Id)){  // ↳ Die Eingänge zählen bereits beim Ansatz und nicht erneut am Fertigstellungstag.
                    if(World.S.Flow?.Inputs.GetValueOrDefault(pot.Id) is not {} used)throw new InvalidOperationException($"{label} · Zutatenbeleg fehlt");  // ↳ Keine Mengen aus einem fehlenden Beleg schätzen.
                    var recipe=Valley.Content.Goods[pot.K];  // ↳ Das Rezept prüft die zuvor eingelegten Chargen.
                    Check(used.All(x=>x.K==recipe.Input)&&used.Sum(x=>x.N)==recipe.Count,"Zutaten "+pot.K);  // ↳ Auch gemischte Herkunft muss dieselbe Menge ergeben.
                    foreach(var item in used)Row(item.K).Input+=item.N;  // ↳ Der Verbrauch mindert die Rohware.
                }  // ↳ Ende der Zutatenprüfung.
                if(pot.Left==0&&jars.TryAdd(pot.Id,(pot.K,World.F.Day+Valley.ShelfLife(pot.K))))  // ↳ Ein fertiges Glas entsteht einmal, nicht nochmals beim Abholen.
                    made[pot.K]=made.GetValueOrDefault(pot.K)+1;  // ↳ Auch parallele Ansätze derselben Sorte erfassen.
            }  // ↳ Ende der Küchenbestände.
            Check(made.Count==log.Made.Count&&made.All(x=>log.Made.GetValueOrDefault(x.Key)==x.Value),"Fertigprodukte");  // ↳ Gegen den eigenständigen Beleg des Tagesabschlusses prüfen.
            foreach(var (key,count) in made)Row(key).Made+=count;  // ↳ Keine Zählung beim bloßen Umlagern.
            foreach(var (id,jar) in jars.ToArray()){  // ↳ Abholung ersetzt die Küchenposition durch eine Lagercharge.
                if(World.Pot(id)!=null)continue;  // ↳ Noch nicht abgeholte Gläser bleiben im Bestand.
                if(World.F.Day>=jar.Until)Row(jar.Key).JarLoss++;  // ↳ Nur tatsächlich in der Küche verdorbene Gläser zusätzlich erfassen.
                jars.Remove(id);  // ↳ Alle anderen Bewegungen sind reine Umlagerungen.
            }  // ↳ Ende der Gläserprüfung.
        }  // ↳ Ende der Küchenbilanz.
        public void Closed(){  // ↳ Den letzten Beleg auswerten, bevor die auf 112 Tage begrenzte Historie ihn entfernt.
            var f=World.F;var r=f.Reports[^1];var log=r.Log;  // ↳ Der laufende Tag enthält bereits ein neues Kassenbuch.
            Check(r.Day==++days&&f.Day==days+1,"Abschluss fehlt oder ist doppelt");  // ↳ Kein stilles Überspringen eines Tages.
            CompareDay?.Invoke(days,World);  // ↳ Der Kontenvergleich allein erkennt keine versetzte Pflanze oder geänderte Reservierung.
            var costs=World.Books.Days.LastOrDefault(x=>x.Day==r.Day);  // ↳ Manche Tage benötigen keinen Kostenbeleg.
            decimal investments=costs?.Invested.Values.Sum()??0;  // ↳ Enthält auch Land, Korb und die übrigen Gebäude.
            Check(investments>=0&&investments<=log.Cost,"Investitionen außerhalb der Auszahlungen");  // ↳ Keine Abschreibungen als Auszahlung zählen.
            income+=log.Gain;expense+=log.Cost-investments;capital+=investments;finance+=log.Funding;  // ↳ Kredite und Tilgung sind keine Verkäufe oder laufenden Kosten.
            Check(opening+income-expense-capital+finance==r.Money,"Kasse stimmt nicht auf den Cent");  // ↳ Mit dem wirklichen Tagesendstand vergleichen.
            foreach(var (key,count) in log.Harvest)Row(key).Picked+=count;  // ↳ Gebuchte Ernte je Ware, keine Hochrechnung aus den Verkäufen.
            foreach(var (key,count) in log.Sales)Row(key).Sold+=count;  // ↳ Das Kassenbuch enthält Rohware und verkaufte Erzeugnisse.
            foreach(var (key,line) in World.Books.Totals){  // ↳ Die Nacht entfernt abgelaufene Chargen nach dem Datumswechsel und bucht den Verlust bereits am neuen Tag.
                var row=Row(key);  // ↳ Die Gesamtsummen gelten exakt für den Bestand nach dieser Nacht.
                Check(line.Lost>=row.Expired&&line.Own>=row.Own,"Rückläufige Abgänge "+key);  // ↳ Ein fehlender oder zurückgesetzter Beleg darf die Mengen nicht ausgleichen.
                row.Expired=line.Lost;row.Own=line.Own;  // ↳ Kumulative Stückzahlen ersetzen statt erneut addieren.
            }  // ↳ Ende der verbuchten Warenabgänge.
            if(World.F.Kitchen.Count>0||jars.Count>0||log.Made.Count>0)Kitchen(log);  // ↳ Auch die letzte Abholung eines Einzelglases ausbuchen.
            CheckStock();  // ↳ Keine spätere Gegenbewegung darf eine falsche Tagesbilanz verdecken.
        }  // ↳ Ende des Tagesabschlusses.
        void CheckStock(){  // ↳ Unabhängige Gegenrechnung aus Chargen, Lager und Korb.
            Check(World.ValidPayload()&&World.ValidTrip()&&World.ValidDispatch(),"Ladung oder Übergabe ohne passende Charge");  // ↳ Auch vorgemerkte Übergaben dürfen nur belegte Ware betreffen.
            foreach(var row in articles.Values)row.Left=row.Bound=0;  // ↳ Bestand und Bindung bei jeder Prüfung aus den aktuellen Chargen lesen.
            foreach(var lot in World.S.Lots){  // ↳ Haus, Kühlung, Handladung und Transport erscheinen jeweils nur einmal.
                int bound=lot.N-World.Uncommitted(lot);  // ↳ Vorgemerkte Verkäufe und Teilmengen auf dem Weg bleiben bis zur tatsächlichen Übergabe Bestand.
                Check(bound>=0&&bound<=lot.N,"Mehrfach gebundene Ware "+lot.K);  // ↳ Keine doppelte Belegung zulassen.
                var row=Row(lot.K);row.Left+=lot.N;row.Bound+=bound;  // ↳ Bindungen sind Teil des Endbestands, kein zusätzlicher Abgang.
            }  // ↳ Ende der Chargenprüfung.
            foreach(var (key,row) in articles){  // ↳ Abweichungen zwischen verschiedenen Waren dürfen sich nicht gegenseitig aufheben.
                Check(row.Left==World.F.Amount(key),"Chargen und Lager "+key);  // ↳ Die gespeicherten Einzelmengen müssen die Chargen decken.
                int ready=jars.Values.Count(x=>x.Key==key);  // ↳ Fertige Gläser warten bis zur Abholung außerhalb des Lagers.
                int expected=row.Start+row.Picked+row.Made-row.Sold-row.Input-row.Lost-row.Own;  // ↳ Erst echte Abgänge senken den Bestand.
                if(expected!=row.Left+ready)Check(false,$"Warenbilanz {key} · Ernte {row.Picked} · Absatz {row.Sold} · Verderb {row.Lost} · erwartet {expected} · Bestand {row.Left+ready} · gebunden {row.Bound}");  // ↳ Im Fehlerfall die betroffene Einzelbilanz ausweisen.
            }  // ↳ Ende der Artikelprüfung.
            Check(articles.Values.Sum(x=>x.Left)==World.Stock,"Gesamtlager");  // ↳ Erfasst auch unbekannte, nicht durch Chargen gedeckte Restmengen.
            Check(articles.Values.Sum(x=>x.Lost)==World.S.Spoiled-oldWaste,"Verderb");  // ↳ Prüft die Summe gegen die getrennte Verlustzählung des Hofes.
        }  // ↳ Ende der Bestandsprüfung.
        public string Statement(int expected){  // ↳ Prüft und druckt ausschließlich vollständige Zeiträume.
            Check(days==expected&&World.F.Day==days+1,"unvollständiger Zeitraum");  // ↳ Auch ein vorzeitiges Ende im unveränderten Versuch fällt auf.
            Check(opening+income-expense-capital+finance==World.F.Money,"ungeklärte Schlusskasse");  // ↳ Ein neuer Tag darf keine unbeobachtete Zahlung enthalten.
            CheckStock();  // ↳ Endbestand nach dem letzten Arbeitsschritt prüfen.
            var totals=World.Books.Totals;  // ↳ Die Summen reichen über den 112-Tage-Ausschnitt hinaus.
            int raw=0,finished=0;  // ↳ Verkäufe direkt vom Feld und nach der Verarbeitung trennen.
            var text=new System.Text.StringBuilder();  // ↳ Gleiche Eingabe muss bis zur einzelnen Ware denselben Bericht ergeben.
            foreach(var (key,row) in articles){  // ↳ Stabile Reihenfolge für die Wiederholungsprüfung.
                Check(row.Sold==(totals.GetValueOrDefault(key)?.Sold??0),"Absatz "+key);  // ↳ Verkaufsbelege gegen Erlöszuordnung je Ware prüfen.
                Check(row.Picked==(World.Diary.Picks.GetValueOrDefault(key)?.Units??0),"Ernte "+key);  // ↳ Erntebelege mit den Pflückrunden vergleichen.
                if(Valley.Content.Recipe(key))finished+=row.Sold;else raw+=row.Sold;  // ↳ Fertigware bleibt außerhalb des Rohabsatzes.
                int ready=jars.Values.Count(x=>x.Key==key);  // ↳ Die Abholung eines fertigen Glases erhöht nicht die Produktion.
                text.AppendLine($"ARTIKEL {label} · {key} · Anfang {row.Start} · Ernte {row.Picked} · verarbeitet {row.Input} · fertig {row.Made} · verkauft {row.Sold} · Eigenbedarf {row.Own} · verdorben {row.Lost} · Ende {row.Left+ready} · davon gebunden {row.Bound} · davon abholbereit {ready}");  // ↳ Zahlen für die Mengenbilanz einer Ware.
            }  // ↳ Ende der Einzelzeilen.
            var rows=articles.Values;  // ↳ Nur die ausgewiesenen Positionen zum Hof zusammenfassen.
            int start=rows.Sum(x=>x.Start),end=rows.Sum(x=>x.Left)+jars.Count;  // ↳ Fertige Gläser zählen genau einmal zum Warenbestand.
            text.AppendLine($"MENGEN {label} · {days} Tage · Anfang {start} · Ernte {rows.Sum(x=>x.Picked)} · Rohverkauf {raw} · verarbeitet {rows.Sum(x=>x.Input)} · Fertigprodukte {rows.Sum(x=>x.Made)} · Produktverkauf {finished} · Eigenbedarf {rows.Sum(x=>x.Own)} · Verderb {rows.Sum(x=>x.Lost)} · Änderung {end-start} · Ende {end}");  // ↳ Keine Verrechnung von Gläsern mit der ursprünglichen Erntemenge.
            text.AppendLine($"KASSE {label} · Start {opening:F2} € · Einnahmen {income:F2} € · laufende Auszahlungen {expense:F2} € · Investitionen {capital:F2} € · Finanzierung {finance:F2} € · Ende {World.F.Money:F2} € · eigene Arbeit mit Wegen {minutes:F2} min");  // ↳ Zeit in aktiven Spielminuten, Geld auf Cent.
            return text.ToString();  // ↳ Erst nach erfolgreicher Wiederholung ausgeben.
        }  // ↳ Ende des Berichts.
    }  // ↳ Ende der Bilanzmessung.
    static void CheckProcessing(){  // ↳ Prüft die Zählweise getrennt, ohne die Verkaufsstrategie beider Messhöfe zu ändern.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Der Küchenversuch ist kein zusätzliches Einkommen des Vergleichshofs.
        var good=Valley.Content.Goods["jam"];  // ↳ Reale Rezeptmenge und Dauer aus dem geladenen Inhalt.
        FarmFixtures.Stock(v,good.Input,good.Count);  // ↳ Der gesamte Rohstoff ist Anfangsbestand und keine fiktive Ernte.
        var meter=new TrialBook(v,"Küchenprobe");  // ↳ Die Investition erfolgt nach der Eröffnung.
        void Do(Result r){  // ↳ Dieselbe Zeitmessung und dieselben regulären Aufträge wie in der Hauptreihe.
            if(!r.Ok)throw new InvalidOperationException("Küchenprobe · "+r.Message);  // ↳ Keine fiktiven Verarbeitungsdaten bei verweigerter Arbeit.
            for(int i=0;i<2400&&v.Busy;i++)meter.Advance();  // ↳ Den tatsächlichen Arbeitsweg abwarten.
            if(v.Busy)throw new InvalidOperationException("Küchenprobe · Arbeitsweg");  // ↳ Einen blockierten Weg sichtbar melden.
        }  // ↳ Ende des Einzelauftrags.
        Do(v.Build("kitchen",new(4,1)));int id=v.S.Workshops.Single().Id;  // ↳ Standort wie in WorkshopTests.
        Do(v.Prepare(id,"jam",1));  // ↳ Das echte Rezept verbraucht alle vorbereiteten Beeren.
        for(int i=0;i<good.Nights;i++){Do(v.Finish());meter.Closed();}  // ↳ Die Fertigstellung zählt schon vor der Abholung.
        Do(v.FetchJar(id,v.F.Kitchen.Single().Id));  // ↳ Die Umlagerung darf kein zweites Glas erzeugen.
        Do(v.Finish());meter.Closed();  // ↳ Erst nach der Abholung abschließen.
        if(v.F.Amount(good.Input)!=0||v.F.Amount("jam")!=1)throw new InvalidOperationException("Küchenprobe · Einlagerung");  // ↳ Physische Prüfung unabhängig vom Bericht.
        Console.Write(meter.Statement(good.Nights+1));  // ↳ Getrennt ausgewiesener Kontrollhof, kein Teil des Variantenvergleichs.
    }  // ↳ Ende der Küchenprobe.
    public static void CompareBooks(int worlds,int days){  // ↳ Ein Hof prüft den Referenzfall, zwölf Höfe die bekannte Weltfolge.
        if(worlds is <1 or >12)throw new ArgumentOutOfRangeException(nameof(worlds));  // ↳ Keine stillschweigende Erweiterung der Vergleichsgruppe.
        if(days is <1 or >168)throw new ArgumentOutOfRangeException(nameof(days));  // ↳ Erlaubt kurze Gegenproben und drei volle Jahre.
        CheckProcessing();  // ↳ Eine Null bei der Verarbeitung in beiden Strategien genügt nicht als Nachweis.
        for(int index=0;index<worlds;index++){  // ↳ Die Weltfolge entspricht dem bisherigen Ausbauversuch.
            uint seed=WorldSeed(index);var start=ValleyStore.Encode(Valley.Create(seed));  // ↳ Je Hof eine einzige unveränderte Ausgangskopie.
            foreach(bool glass in new[]{false,true}){  // ↳ Jede Ausbauvariante beginnt mit demselben Bestand.
                string name=glass?"Ausbau":"Wachstum";  // ↳ Bezeichnungen aus dem bisherigen Versuch erhalten.
                string Once(){  // ↳ Auch die Wiederholung lädt einen unabhängigen Hof.
                    var v=ValleyStore.Decode(start);  // ↳ Keine Weiterverwendung der vorigen Kasse oder Auftragsliste.
                    if(!start.SequenceEqual(ValleyStore.Encode(v)))throw new InvalidOperationException($"Abweichender Start {seed}");  // ↳ Vergleich einschließlich der gespeicherten Weltwerte.
                    var meter=new TrialBook(v,name);  // ↳ Keine Summen zwischen Wiederholungen übernehmen.
                    Simulate(seed,days,8,null,true,false,0,true,glass,false,meter);  // ↳ Acht Freilandbeete, ganze Chargen und keine automatischen Welteingriffe.
                    return meter.Statement(days);  // ↳ Enthält jede Einzelware und die vollständige Kasse.
                }  // ↳ Ende eines Durchlaufs.
                string first=Once();  // ↳ Den aktuellen Ausgangswert neu erzeugen statt historische Medianwerte zu verwenden.
                if(first!=Once())throw new InvalidOperationException($"Abweichende Bilanz {seed} · {name}");  // ↳ Keine Toleranz bei Mengen, Cent oder ausgewiesener Zeit.
                Console.Write(first);  // ↳ Pro Variante und Hof nur eine bestätigte Bilanz drucken.
            }  // ↳ Ende des Variantenpaars.
        }  // ↳ Ende der Weltfolge.
        Console.WriteLine($"OK HOFBILANZ · {worlds} Höfe · {days} Tage · Wachstum und Ausbau je zweimal · Waren, Kasse und Küchenprobe");  // ↳ Erfolg erst nach allen Gegenprüfungen.
    }  // ↳ Ende der Vergleichsreihe.

    readonly record struct Impact(int Raw,int Finished,int Picked,decimal Minutes,decimal Income,decimal Expense,int Used,int Made,int Sold,int Open){  // ↳ Summen aus geprüften Tagesbüchern.
        public decimal Net=>Income-Expense;  // ↳ Investitionen und Finanzierung zählen nicht zum laufenden Überschuss.
        public static Impact operator +(Impact a,Impact b)=>new(a.Raw+b.Raw,a.Finished+b.Finished,a.Picked+b.Picked,  // ↳ Verlust und Ernte nach Stückzahl summieren.
            a.Minutes+b.Minutes,a.Income+b.Income,a.Expense+b.Expense,a.Used+b.Used,a.Made+b.Made,a.Sold+b.Sold,a.Open+b.Open);  // ↳ Die Schwellen gelten für die Summe aller Höfe.
        public string Show(int days)=>$"Rohverlust {Raw} · Fertigverlust {Finished} · Ernte {Picked} · Arbeit {Minutes:F2} min · täglich {Minutes/days:F3} min · Einnahmen {Income:F2} · Ausgaben {Expense:F2} · operativ {Net:F2} · Zutaten {Used} · fertig {Made} · Produktverkauf {Sold} · am Herd {Open}";  // ↳ Tägliche Arbeit schließt auch Tage ohne Auftrag ein.
    }  // ↳ Ende der vergleichbaren Kennzahlen.
    public static void CompareImpact(int worlds,int days,string rule){  // ↳ Läuft nur auf ausdrückliche Anforderung, außerhalb der Spielentscheidungen.
        if(worlds is <1 or >12||days is <1 or >168||rule is not ("paare" or "wege" or "kontrolle"))throw new ArgumentException("1 bis 12 Welten, 1 bis 168 Tage, paare, wege oder kontrolle");  // ↳ Beschränkt die Auswahl auf die vorgegebenen Weltwerte und Regeln.
        Console.WriteLine($"PRÜFREGEL {rule} · {worlds} Ausbauhöfe · {days} Tage · nur im Versuch");  // ↳ Trennt den Versuch vom Verhalten im Spiel.
        Impact a=default,c=default;int improved=0;  // ↳ Verwendet keine übernommenen Ausgangswerte aus einer anderen Messung.
        for(int index=0;index<worlds;index++){  // ↳ Beginnt jede Welt mit einem gemeinsamen Speicherbild.
            uint seed=WorldSeed(index);var start=ValleyStore.Encode(Valley.Create(seed));  // ↳ Es gibt keine zusätzliche Ausstattung oder Förderung.
            var states=new Queue<byte[]>();  // ↳ Tagesstände nur für den aktuellen Hof und bis zur jeweiligen Gegenprobe im Arbeitsspeicher halten.
            void SaveDay(int _,Valley v)=>states.Enqueue(ValleyStore.Encode(v));  // ↳ A liefert je abgeschlossenem Tag genau eine Referenz.
            void CheckDay(int day,Valley v){  // ↳ B ruft die Vorschau auf und führt ansonsten die identischen Handlungen aus.
                if(!states.TryDequeue(out var reference)||!reference.SequenceEqual(ValleyStore.Encode(v)))  // ↳ Auch unverhoffte Änderungen vor dem letzten Tag erkennen.
                    throw new InvalidOperationException($"Vorschau ändert Hof {seed} am Tag {day}");  // ↳ Den ersten betroffenen Tag im Fehlerbericht benennen.
            }  // ↳ Der geprüfte Vergleichsstand kann sofort freigegeben werden.
            (Impact Stats,byte[] State,string Book) Run(string path,string? policy){  // ↳ Nur die Prüfregel unterscheidet sich zwischen den Durchgängen.
                var v=ValleyStore.Decode(start);  // ↳ Der vorherige Durchgang hinterlässt keine Waren oder Aufträge.
                if(!ValleyStore.Encode(v).SequenceEqual(start))throw new InvalidOperationException($"Startabweichung {seed}");  // ↳ Alle drei Kopien müssen identisch sein.
                var meter=new TrialBook(v,"Ausbau"){Rule=policy,CompareDay=path=="A"?SaveDay:path=="B"?CheckDay:null};  // ↳ Nutzt dieselbe Buchprüfung wie die Ausgangsbilanz.
                Simulate(seed,days,8,null,true,false,0,true,true,false,meter);  // ↳ Ausbau mit Gewächshäusern und vollständigen Marktangeboten.
                string book=meter.Statement(days);var stats=meter.Measure();  // ↳ Prüft für jeden Pfad Bestand, Geschäftsbuch und Zeitraum.
                Console.WriteLine($"WIRKUNG {path} · Hof {seed} · {stats.Show(days)} · Vorschauen {meter.Views} · Paare {meter.Pairs} · bezahlbar {meter.Affordable} · angesetzt {meter.Prepared} · gebündelt {meter.Bundles}");  // ↳ Zeigt auch die tatsächliche Nutzung der Regel.
                return (stats,ValleyStore.Encode(v),book);  // ↳ Vergleicht den vollständigen speicherbaren Hof statt nur einzelner Summen.
            }  // ↳ Ende eines Durchgangs.
            var baseline=Run("A",null);var preview=Run("B","blick");  // ↳ B liest zusätzlich die unverbindlichen Vorschauen.
            if(states.Count>0||baseline.Stats!=preview.Stats||baseline.Book!=preview.Book||!baseline.State.SequenceEqual(preview.State))throw new InvalidOperationException($"Vorschau verändert Hof {seed}");  // ↳ Jede Abweichung der Entscheidungen oder des Speicherbilds bricht ab.
            var candidate=Run("C",rule);a+=baseline.Stats;c+=candidate.Stats;  // ↳ C wird mit derselben frisch gemessenen Basis verglichen.
            if(candidate.Stats.Raw<baseline.Stats.Raw)improved++;  // ↳ Gleichstand ist kein Erfolg.
            Console.WriteLine($"VERGLEICH {seed} · A und B identisch · Rohverlust C minus A {candidate.Stats.Raw-baseline.Stats.Raw}");  // ↳ Jede einzelne Welt bleibt nachvollziehbar.
        }  // ↳ Ende der Einzelvergleiche.
        Console.WriteLine($"SUMME A · {a.Show(days*worlds)}");Console.WriteLine($"SUMME C · {rule} · {c.Show(days*worlds)}");  // ↳ Zeigt die ungewichteten Gesamtsummen und Tagesmittel je Hof.
        bool work=c.Minutes<=a.Minutes,harvest=c.Picked*100L>=a.Picked*95L,loss=c.Finished<=a.Finished;  // ↳ Prüft Mehrarbeit und Produktverluste ohne Toleranz.
        bool cash=c.Net>=(a.Net>0?a.Net*.95m:a.Net);  // ↳ Kein zusätzliches Defizit bei neutralem oder negativem Ausgang.
        Console.WriteLine($"ZIELE · Rohverlust kleiner {improved}/{worlds} · Arbeit {work} · Ernte {harvest} · Fertigverlust {loss} · operativ {cash} · verarbeitet {c.Used>0}");  // ↳ Eine ungenutzte Regel ist kein Nachweis für die Küche.
        if(worlds!=12||days!=168){Console.WriteLine("TEILPROBE · kein Nachweis über zwölf Höfe und 168 Tage");return;}  // ↳ Ein einzelner Hof gilt nie als Abnahme.
        if(rule=="wege")Console.WriteLine("OK TAGESVERGLEICH · 12 Ausbauhöfe · 168 tägliche Zustände je Hof mit und ohne Vorschau identisch");  // ↳ Den Nachweis der täglichen Übereinstimmung getrennt von den wirtschaftlichen Zielen führen.
        else Console.WriteLine($"OK KONTROLLTAGE {rule} · 12 Ausbauhöfe · je 168 Zustände mit und ohne Vorschau identisch");  // ↳ Die beiden weiteren Reihen prüfen die Ausgangslage erneut.
        if(rule=="kontrolle"){  // ↳ Die Zusatzreihe misst ausschließlich die Wirkung gemeinsamer Wege.
            if(c.Used!=0||c.Made!=0)throw new InvalidOperationException("Kontrollreihe hat Zutaten verbraucht.");  // ↳ Unbeabsichtigte Verarbeitung macht die Trennung ungültig.
            Console.WriteLine("KONTROLLE · Marktwege ohne Küche · keine Bewertung der Küchenregel");return;  // ↳ Diese Reihe kann die Küchenregel nicht bestätigen.
        }  // ↳ Ende der getrennten Kontrolle.
        if(improved<8||!work||!harvest||!loss||!cash||c.Used==0){Console.WriteLine("OFFEN · Wirkungsziel nicht erreicht");return;}  // ↳ Ein rotes Messergebnis ist kein Abbruch oder Bilanzfehler.
        if(rule=="wege")Console.WriteLine("OK AUSBAUWIRKUNG · Küche und gebündelte Wege · zwölf Ausbauhöfe über 168 Tage erfüllen das Vergleichsziel");  // ↳ Die gemeinsam geprüften Maßnahmen ausdrücklich benennen.
        else Console.WriteLine("OK KÜCHENWIRKUNG · zwölf Ausbauhöfe über 168 Tage erfüllen das Vergleichsziel");  // ↳ Meldet erst nach allen Einzel- und Summenprüfungen Erfolg.
    }  // ↳ Ende der Wirkungsprüfung.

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
        RunGrowth(worlds,days);  // ↳ Wachstum und Ausbau wie in --balance-ausbau.
    }  // ↳ Ende von Run
    // Nur die beiden Varianten mit Zielen ab dem zweiten Jahr (Wachstum und Ausbau), etwa für Gäste im Tal (BP-094.13).
    public static void RunGrowth(int worlds,int days){  // ↳ Kürzerer Messlauf mit denselben Startwerten wie --balance.
        Run(worlds,days,"Wachstum",null,true,false,0,true);  // ↳ Ruft Run auf
        Run(worlds,days,"Ausbau",null,true,false,0,true,true);  // ↳ Misst zusätzlich die Nutzung eigener Gewächshäuser.
    }  // ↳ Ende von RunGrowth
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
            (glass?$" · Gewächshäuser {Median(all.Select(p=>(decimal)p.Glass))} (höchstens {all.Max(p=>p.Glass)}) · nach Jahr 1 und 2 {Median(all.Select(p=>(decimal)p.GlassYear1))} und {Median(all.Select(p=>(decimal)p.GlassYear2))} · Baukosten {Median(all.Select(p=>p.GlassSpent))} €":"")+  // ↳ Zeigt die bewirtschafteten Häuser, ihr Bautempo und ihre Baukosten samt Gebühr.
            (expand?$" · Parzellen {Median(all.Select(p=>(decimal)p.Parcels))} für {Median(all.Select(p=>p.LandSpent))} € · alle gekauft Tag {Median(all.Select(p=>(decimal)(p.AllLand==0?days+1:p.AllLand)))}":""));  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run
}  // ↳ Ende von BalanceTrials
