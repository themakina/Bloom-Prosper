using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.05 · Außenflächen kaufen. Geprüft werden der Katalog der Nutzungen, Lagen und Verkäufer, die feste Erzeugung je
// Startwert nur in freien Gebieten mit genug Auswahl in der Nähe, der Kauf erst nach dem Erkunden mit steigendem Preis und
// Grenze je Hof, die Buchung als Grundstück ohne Hoffläche, der Weg, dann je Nutzung ein Gang: Heu an den Nachbarhof und auf
// den Heuboden, Obst je Baum, Beeren im eigenen Wald, Angeln und Abfischen am Weiher, die Pacht von Acker und Schafweide am
// ersten Morgen ihrer Jahreszeit, Speichern unterwegs, Sperrgründe und falsche Speicherteile. Die Höfe entstehen aus Seed 263
// wie in den Proben der Landkarte, der Weiher aus Seed 11.
public static class OutfieldTests  // ↳ Kurzlauf Tal.Tests --aussenflaechen
{  // ↳ Beginn von OutfieldTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Außenflächen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<400000,"Gang endet nicht · "+v.Message);v.Advance((v.Roaming?1:.05)/Valley.ClockRate);}  // ↳ Unterwegs ganze Spielminuten, am Hof feine Schritte.
    }  // ↳ Ende von Drain
    static int Lots(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k).Sum(l=>l.N);  // ↳ Menge einer Ware in den Chargen.
    // Schläft Nacht für Nacht, bis die Bedingung gilt, höchstens ein Jahr.
    static void Until(Valley v,Func<Valley,bool> goal,string what){  // ↳ Echte Tagesabschlüsse, kein Sprung im Kalender.
        for(int i=0;i<60&&!goal(v);i++)Check(v.Finish().Ok,"Tagesabschluss · "+what);  // ↳ Nächster Morgen.
        Check(goal(v),what);  // ↳ Die Probe braucht diesen Tag.
    }  // ↳ Ende von Until
    // Nächste Fläche einer Nutzung bis sechs Gebiete weit, fest nach Abstand und Lage.
    static Tract Nearest(Valley v,string use,Tract? not=null){  // ↳ Ziel einer Teilprobe.
        var all=from x in Enumerable.Range(-6,13) from z in Enumerable.Range(-6,13) let t=new Tract(x,z) where t!=not&&v.OutfieldIn(t)?.Use.Key==use orderby t.Ring,t.X,t.Z select t;  // ↳ Kandidaten.
        Check(all.Any(),$"Keine {use}-Fläche in der Nähe");return all.First();  // ↳ Die nächste.
    }  // ↳ Ende von Nearest
    // Baut einen Offenstall über den regulären Baubefehl, wie in der Probe gegen Preismanipulation.
    static bool Barn(Valley v){  // ↳ Für den Heuboden.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))if(v.Build(Pasture.Kind,c).Ok)return true;  // ↳ Erster freier Platz.
        return false;  // ↳ Kein Platz.
    }  // ↳ Ende von Barn
    static int refused;  // ↳ Abgewiesene Aufträge während der Gänge dieser Probe.
    // Während des Gangs nimmt die Hofperson keinen weiteren Auftrag an, wie beim Gang in ein Gebiet.
    static void Alone(Valley v,string when){  // ↳ Jeder Versuch auf einer eigenen Kopie.
        var bytes=ValleyStore.Encode(v);var door=v.Home.Door;  // ↳ Gemeinsamer Ausgangsstand.
        foreach(var (name,act) in new (string,Func<Valley,Result>)[]{("Gehen zur Haustür",c=>c.Order("walk",door)),("Hacken",c=>c.Order("hoe",door.Offset(3,-5))),  // ↳ Laufweg und Beetarbeit.
            ("Talwald",c=>c.Foray(c.PreviewForay(Outskirts.Forest)))}){  // ↳ Auch kein Streifzug.
            var c=ValleyStore.Decode(bytes);var r=act(c);  // ↳ Frische Kopie, dann der Befehl.
            Check(!r.Ok&&c.Player.Jobs.Count==1&&c.Player.Jobs[0].Tool==Outskirts.Tool,$"{when} · {name} angenommen · {r.Message}");  // ↳ Abgewiesen, der Gang bleibt allein.
            refused++;  // ↳ Ein Versuch mehr.
        }  // ↳ Ende der Versuche
    }  // ↳ Ende von Alone
    // Ein ganzer Gang zur Fläche: Vorschau, Start, Ausgang, Speichern unterwegs, Rückkehr, Heimweg. Liefert den Hof danach,
    // das Angebot und das Tagebuch von heute.
    static (Valley V,OutfieldQuote Quote,string Said) Go(Valley v,Tract t){  // ↳ Für jede Nutzung gleich.
        var quote=v.PreviewOutfield(t);Check(quote.Ok,$"{t.Id} · {quote.Problem}");  // ↳ Der Gang ist möglich.
        var gate=v.Gate(t)!.Value;Check(quote.Order.Goal==gate&&quote.Order.K==Outfields.Prefix+t.Id&&quote.Order.Units==quote.Minutes&&v.PreviewOutfield(t)==quote,"Auftrag am Ausgang mit Dauer");  // ↳ Vorschau stabil.
        var started=v.GoToOutfield(quote);Check(started.Ok&&started.Message.Contains(quote.Name),started.Message);  // ↳ Start zum gezeigten Angebot.
        Check(!v.GoToOutfield(quote).Ok,"Kein zweiter Aufbruch");  // ↳ Die Hofperson ist schon unterwegs.
        v.Advance(1/Valley.ClockRate);Alone(v,"Auf dem Weg zum Hofrand");  // ↳ Schon auf dem Hinweg kein zweiter Auftrag.
        for(int i=0;!v.Roaming;i++){Check(i<40000,"Hofrand nicht erreicht");v.Advance(.05/Valley.ClockRate);}  // ↳ Weg bis zum Ausgang.
        Check(v.ForayBack is int back&&back>=v.F.Minutes+quote.Minutes-1&&v.ForayName(quote.Order.K)==quote.Name,$"Rückkehr nach {quote.Minutes} Minuten");  // ↳ Dauer und Name.
        v.Advance(5/Valley.ClockRate);Alone(v,"Unterwegs");v=Reload(v);Check(v.Roaming,"Nach dem Laden weiter unterwegs");  // ↳ Speichern mitten im Gang.
        Drain(v);v=Reload(v);  // ↳ Rückkehr und Heimweg.
        string said=string.Join(" | ",v.S.Journal.TakeWhile(e=>e.StartsWith($"Tag {v.F.Day}  ·  ",StringComparison.Ordinal)));  // ↳ Tagebuch von heute.
        Check(v.InHand==0&&v.S.Payload==null&&said.Contains(quote.Name),$"Heimweg mit Einlagerung · {said}");  // ↳ Die Ware liegt im Haus.
        return (v,quote,said);  // ↳ Hof nach dem Gang.
    }  // ↳ Ende von Go

    public static void Run(){  // ↳ Führt die Probe aus.
        refused=0;  // ↳ Zähler für die Ergebniszeile.
        // Katalog: sechs Nutzungen, zwölf Lagen, vierzehn Verkäufer, je Landschaft eine Nutzung und je Nutzung Auswahl an Lagen.
        Check(Outfields.Uses.Length==6&&Outfields.Uses.Select(u=>u.Key).Distinct().Count()==6&&Outfields.Lays.Length==12&&Outfields.Lays.Select(l=>l.Key).Distinct().Count()==12&&  // ↳ Eindeutige Schlüssel.
            Outfields.Sellers.Length==14&&Outfields.Sellers.Select(s=>s.Name).Distinct().Count()==14,"Katalog");  // ↳ Verschiedene Verkäufer.
        foreach(var u in Outfields.Uses)  // ↳ Jede Nutzung.
            Check(u.Forms.Length>0&&u.Forms.All(f=>Countryside.Form(f)!=null)&&u.Least>=400&&u.Most>u.Least&&(u.Most-u.Least)%100==0&&u.Rate>0&&(u.Work>0)!=u.Leased&&  // ↳ Landschaft, Größe, Preis und Arbeit.
                u.Note.Length>=60&&u.Genus is 'f' or 'm' or 'n'&&Outfields.Sellers.Count(s=>s.Uses.Length==0||s.Uses.Contains(u.Key))>=10,$"Nutzung {u.Name}");  // ↳ Text, Artikel und Verkäufer.
        foreach(var form in Countryside.Landforms){  // ↳ Jede Landschaft.
            var fit=Outfields.Uses.Where(u=>u.Forms.Contains(form.Key)).ToArray();Check(fit.Length>=1,$"{form.Name} hat eine Nutzung");  // ↳ Überall Land zum Kauf.
            foreach(var u in fit)Check(Outfields.Lays.Count(l=>(l.Forms.Length==0||l.Forms.Contains(form.Key))&&(l.Uses.Length==0||l.Uses.Contains(u.Key)))>=4,$"{u.Name} in {form.Name} mit Auswahl an Lagen");  // ↳ Mindestens vier Lagen.
        }  // ↳ Ende der Landschaften
        Check(Outfields.Lays.All(l=>l.Note.Length>=30&&l.Note.EndsWith('.')&&l.Forms.All(f=>Countryside.Form(f)!=null)&&l.Uses.All(k=>Outfields.Use(k)!=null))&&  // ↳ Lagen mit Text.
            Outfields.Sellers.All(s=>s.Story.Length>=40&&s.Story.EndsWith('.')&&s.Uses.All(k=>Outfields.Use(k)!=null)),"Lagen und Verkäufer");  // ↳ Verkäufer mit Geschichte.
        Check(Outfields.FromKey("flur:3,-2")==new Tract(3,-2)&&Outfields.FromKey("3,-2")==null&&Outfields.FromKey("flur:+3,-2")==null&&Outfields.FromKey("flur:gebiet:3,-2")==null&&  // ↳ Genau eine Schreibweise.
            Outfields.FromKey("gebiet:3,-2")==null&&Outfields.FromKey("flur:3,-41")==null,"Schreibweise");  // ↳ Auch nicht jenseits der Reichweite.
        Check(Outfields.Near("Fuchsleite")=="an der Fuchsleite"&&Outfields.Near("Erlengrund")=="am Erlengrund"&&Outfields.PriceFor(100,0)==100&&Outfields.PriceFor(100,2)==150&&  // ↳ Artikel und Preisfolge.
            Outfields.PathPrice(new(4,1))==40&&Outfields.Distance(new(2,0))==1&&Outfields.Distance(new(30,0))==.5m&&Outfields.Use("acker") is {The:"den",To:"zum"}&&Outfields.Use("heu") is {The:"die",To:"zur"},"Rechenregeln");  // ↳ Weg, Entfernung und Artikel.

        // Erzeugung: fest je Startwert, nur in freien Gebieten, mit Auswahl in der Nähe und allen Nutzungen und Lagen.
        int offers=0,near=0;var uses=new HashSet<string>();var lays=new HashSet<string>();var sellers=new HashSet<string>();  // ↳ Zählung über fünf Startwerte.
        foreach(uint seed in new uint[]{263,11,4711,1,7}){  // ↳ Fünf Gegenden.
            var w=Valley.Create(seed);int close=0;var closeUses=new HashSet<string>();  // ↳ Hof dieser Gegend.
            for(int x=-Countryside.Reach;x<=Countryside.Reach;x++)for(int z=-Countryside.Reach;z<=Countryside.Reach;z++){  // ↳ Jedes Gebiet bis zur Reichweite.
                var t=new Tract(x,z);var h=w.OutfieldIn(t);if(h==null)continue;offers++;string form=Countryside.FormAt(seed,t).Key;  // ↳ Fläche und Landschaft.
                Check(t.Ring>=Outfields.First&&Countryside.SightAt(seed,t)==null&&Relics.SiteAt(seed,t)==null&&Townships.At(seed,t)==null&&w.LevelOf(t) is not (TractLevel.Farm or TractLevel.Village or TractLevel.Outskirts),$"{t.Id} frei");  // ↳ Nichts Bekanntes wandert.
                Check(h.At==t&&h.Use.Forms.Contains(form)&&(h.Lay.Forms.Length==0||h.Lay.Forms.Contains(form))&&(h.Lay.Uses.Length==0||h.Lay.Uses.Contains(h.Use.Key))&&  // ↳ Nutzung und Lage passen.
                    h.Area>=h.Use.Least&&h.Area<=h.Use.Most&&h.Area%100==0&&(h.Seller.Uses.Length==0||h.Seller.Uses.Contains(h.Use.Key))&&(h.Tenant!="")==h.Use.Leased&&  // ↳ Größe, Verkäufer und Pächter.
                    (h.Use.Key=="obst"?h.Trees.Length is >=4 and <=10:h.Trees.Length==0)&&h.Base==Math.Max(10,Euro.Round(h.Area*h.Use.Rate*(100+h.Lay.Price)/100m*Outfields.Distance(t))),$"{t.Id} {w.OutfieldName(h)}");  // ↳ Bäume und Grundpreis.
                var again=Outfields.At(seed,t)!;  // ↳ Zweiter Aufruf.
                Check(again.Use==h.Use&&again.Lay==h.Lay&&again.Area==h.Area&&again.Seller==h.Seller&&again.Tenant==h.Tenant&&again.Trees.SequenceEqual(h.Trees)&&again.Base==h.Base,$"{t.Id} fest");  // ↳ Gleicher Wurf.
                if(t.Ring<=10){uses.Add(h.Use.Key);lays.Add(h.Lay.Key);sellers.Add(h.Seller.Name);}  // ↳ Vielfalt in Tagesreichweite.
                if(t.Ring<=6){close++;closeUses.Add(h.Use.Key);}  // ↳ Auswahl in der Nähe.
            }  // ↳ Ende der Gebiete
            Check(close>=10&&closeUses.Count>=4,$"Auswahl in der Nähe bei Startwert {seed} · {close} Flächen, {closeUses.Count} Nutzungen");near+=close;  // ↳ Genug Ziele für die ersten Wochen.
            Check(w.OutfieldIn(new(0,0))==null&&Outfields.At(seed,new(1,0))==null&&Outfields.At(seed,new(0,-1))==null,"Nicht am Hof und nicht im ersten Ring");  // ↳ Erst ab dem zweiten Ring.
        }  // ↳ Ende der Startwerte
        Check(uses.Count==6&&lays.Count==12&&sellers.Count>=12,$"Vielfalt · {uses.Count} Nutzungen, {lays.Count} Lagen, {sellers.Count} Verkäufer");  // ↳ Alles kommt vor.

        // Kauf: erst nach dem Erkunden, Preis wie angezeigt, als Grundstück ohne Hoffläche, nur einmal.
        var v=Valley.Create(263);v.F.Money=3000;v.S.Barrow=true;  // ↳ Genug Geld und bis zu 24 Stück je Gang.
        var hay=Nearest(v,"heu");var meadow=v.OutfieldIn(hay)!;  // ↳ Die nächste Heuwiese.
        Check(v.S.Outfields==null&&v.PreviewBuyOutfield(hay).Problem.StartsWith("Erkunde zuerst",StringComparison.Ordinal),"Vor dem Erkunden kein Kauf");  // ↳ Erst hingehen.
        Check(v.PreviewBuyOutfield(new Tract(0,0)).Problem=="Hier steht kein Land zum Verkauf."&&v.PreviewOutfield(hay).Problem=="Diese Fläche gehört dir noch nicht."&&  // ↳ Kein Angebot am Hof, kein Gang vor dem Kauf.
            v.PreviewOutfieldPath(hay).Problem=="Diese Fläche gehört dir noch nicht.","Ohne Kauf weder Gang noch Weg");  // ↳ Weg nur zur eigenen Fläche.
        TownTests.Explore(v,hay);v=Reload(v);  // ↳ Weg und Gebiet erkundet.
        int? area=v.Earnings(1).FarmSquareMetres;decimal cash=v.F.Money;  // ↳ Hoffläche und Kasse vorher.
        var buy=v.PreviewBuyOutfield(hay);  // ↳ Angebot.
        Check(buy.Ok&&buy.Price==meadow.Base&&buy.Name==v.OutfieldName(meadow)&&buy.Name.StartsWith("Heuwiese ",StringComparison.Ordinal)&&v.PreviewBuyOutfield(hay)==buy,$"Angebot · {buy.Problem}");  // ↳ Grundpreis bei der ersten Fläche.
        var bought=v.BuyOutfield(buy);  // ↳ Kauf.
        Check(bought.Ok&&v.F.Money==cash-buy.Price&&v.S.Outfields is {} book&&book.Plots[hay.Id] is {Order:0} plot&&plot.Price==buy.Price&&plot.Bought==v.F.Day&&book.Paid==buy.Price&&book.Since==v.F.Day,$"Kauf · {bought.Message}");  // ↳ Buch angelegt.
        Check(v.Books.Assets.Any(a=>a.Kind=="land"&&a.Name==Outfields.Asset&&a.Cost==buy.Price&&a.Life==0)&&v.Earnings(1).FarmSquareMetres==area&&v.F.Log.Expense.GetValueOrDefault(Outfields.Account)==buy.Price,  // ↳ Anlage ohne Abschreibung, Hoffläche unverändert.
            $"Grundstück in den Anlagen ohne Hoffläche · {area} gegen {v.Earnings(1).FarmSquareMetres}");  // ↳ Nennt die Flächen.
        Check(v.TakeoverPlan("Anna",false).Lines.Any(l=>l.Topic=="Eigentum"&&l.Before.Contains("1 Außenfläche")),"Außenfläche bei der Hofübergabe");  // ↳ Bleibt beim Hof.
        v=Reload(v);Check(v.PreviewBuyOutfield(hay).Problem=="Die Außenfläche gehört schon dir."&&!v.BuyOutfield(buy).Ok,"Nur einmal kaufen");  // ↳ Kein zweiter Kauf.

        // Weg: einmal gegen Geld, danach ist der Gang kürzer.
        int slow=v.PreviewOutfield(hay).Minutes;var path=v.PreviewOutfieldPath(hay);  // ↳ Dauer ohne Weg und Angebot.
        Check(path.Ok&&path.Price==Outfields.PathPrice(hay),$"Weg · {path.Problem}");cash=v.F.Money;  // ↳ Preis nach Entfernung.
        var built=v.BuildOutfieldPath(path);  // ↳ Weg herrichten.
        Check(built.Ok&&built.Message.StartsWith("Weg zur Heuwiese",StringComparison.Ordinal)&&v.F.Money==cash-path.Price&&v.S.Outfields!.Plots[hay.Id].Path==v.F.Day&&v.S.Outfields.Paid==buy.Price+path.Price,$"Weg hergerichtet · {built.Message}");  // ↳ Buch und Kasse.
        int fast=v.PreviewOutfield(hay).Minutes;  // ↳ Dauer mit Weg.
        Check(fast<slow&&v.PreviewOutfieldPath(hay).Problem=="Der Weg ist schon hergerichtet."&&v.Books.Assets.Any(a=>a.Kind=="wege"),$"Mit Weg schneller · {slow} gegen {fast} Minuten");  // ↳ Kürzer und in den Anlagen.
        Check(v.PreviewOutfield(hay).Problem=="Das Gras ist erst ab der Mitte des Frühlings hoch genug.","Früher Frühling ohne Schnitt");  // ↳ Erster Schnitt später.
        v=Reload(v);  // ↳ Gültiger Stand.

        // Heu im späten Frühling: ohne Offenstall kauft der Nachbarhof alles, mit Offenstall füllt es zuerst den Heuboden.
        Until(v,x=>x.F.Season==0&&x.SeasonPart>=50,"Später Frühling");v.F.Weather="sun";v=Reload(v);  // ↳ Ein trockener Tag.
        int kg=Valley.HayCut(meadow,0);var cut=v.PreviewOutfield(hay);  // ↳ Menge des Schnitts.
        Check(cut.Ok&&cut.Units==kg&&cut.Yield==$"{kg} kg Heu"&&kg==meadow.Area*Outfields.HayGrams/1000*(100+meadow.Lay.Yield)/100,$"Heu im Angebot · {cut.Yield} · {cut.Problem}");  // ↳ 100 g je m² mal Lage.
        var barn=FarmFixtures.Reload(v);  // ↳ Derselbe Tag auf einem Hof mit Offenstall.
        var wet=FarmFixtures.Reload(v);wet.F.Weather="rain";Check(wet.PreviewOutfield(hay).Problem=="Bei Regen und Schnee wird aus Gras kein Heu.","Kein Heu bei Regen");  // ↳ Wie bei der Mahd.
        cash=v.F.Money;var (after,_,said)=Go(v,hay);v=after;  // ↳ Der ganze Gang.
        decimal hayMoney=kg*Outfields.HayRate;  // ↳ Alles an den Nachbarhof.
        Check(v.F.Money==cash+hayMoney&&v.S.Outfields!.Hay==hayMoney&&v.S.Outfields.Plots[hay.Id] is {HaySold:var sold,Trips:1}&&sold==kg&&v.S.Outfields.Plots[hay.Id].Yield[Outfields.Hay]==kg&&  // ↳ Geld und Buch.
            v.F.Log.Income.GetValueOrDefault(Outfields.HayAccount)==hayMoney&&said.Contains($"{kg} kg an den Nachbarhof"),$"Heu an den Nachbarhof · {said}");  // ↳ Einnahme und Rückmeldung.
        Check(v.PreviewOutfield(hay).Problem=="Heute warst du schon dort. Morgen wieder.","Ein Gang je Fläche und Tag");  // ↳ Morgen wieder.
        Check(Barn(barn),"Offenstall gebaut");barn.F.Weather="sun";barn=Reload(barn);int room=barn.HayRoom;  // ↳ Heuboden mit Platz.
        cash=barn.F.Money;var (stall,_,loft)=Go(barn,hay);  // ↳ Derselbe Schnitt mit Heuboden.
        int stored=Math.Min(kg*1000,room),toNeighbour=kg-(stored+999)/1000;  // ↳ Erwartete Teilung.
        Check(stall.S.Pasture!.Stored==stored&&stall.S.Pasture.Hay.Any(x=>x.Origin==Outfields.HayOrigin&&x.Grams==stored)&&stall.S.Pasture.Purchased==0&&  // ↳ Heuboden ohne Buchwert.
            stall.F.Money==cash+toNeighbour*Outfields.HayRate&&stall.S.Outfields!.Plots[hay.Id].HaySold==toNeighbour&&loft.Contains("auf den Heuboden"),$"Heu auf den Heuboden · {loft}");  // ↳ Nur der Rest an den Nachbarhof.
        Check(v.Finish().Ok,"Tagesabschluss");v=Reload(v);  // ↳ Nächster Morgen.
        Check(v.F.Season!=0||v.PreviewOutfield(hay).Problem=="Die Wiese ist in dieser Jahreszeit schon gemäht.","Ein Schnitt je Jahreszeit");  // ↳ Erst im Sommer wieder.

        // Zweite Fläche: Streuobstwiese, ein Viertel teurer. Obst reift im Sommer, je Baum ein fester Vorrat.
        var orchard=Nearest(v,"obst");var trees=v.OutfieldIn(orchard)!;TownTests.Explore(v,orchard);v=Reload(v);  // ↳ Erkundet.
        var second=v.PreviewBuyOutfield(orchard);  // ↳ Angebot der zweiten Fläche.
        Check(second.Ok&&second.Price==Outfields.PriceFor(trees.Base,1)&&second.Price>trees.Base&&v.BuyOutfield(second).Ok&&v.S.Outfields!.Plots[orchard.Id].Order==1,$"Zweite Fläche ein Viertel teurer · {second.Price} gegen {trees.Base}");  // ↳ Preisfolge.
        Until(v,x=>x.F.Season==1,"Sommer");v.F.Weather="sun";v=Reload(v);  // ↳ Erster Sommertag.
        var ripe=Valley.TreeFruits.Where(f=>f.Season.Contains(1)&&trees.Trees.Contains(f.Key)).Select(f=>(f.Key,N:Math.Max(trees.Trees.Count(k=>k==f.Key),trees.Trees.Count(k=>k==f.Key)*Outfields.FruitsPerTree*(100+trees.Lay.Yield)/100))).ToArray();  // ↳ Vorrat je Obstart im Sommer.
        Check(ripe.Length>0,"Sommerobst auf der Wiese");var fruitDay=v.PreviewOutfield(orchard);  // ↳ Mindestens eine Art trägt.
        Check(fruitDay.Ok&&fruitDay.Units==ripe.Sum(r=>r.N),$"Obst im Angebot · {fruitDay.Yield} · {fruitDay.Problem}");  // ↳ Der ganze Vorrat.
        var fruitBefore=ripe.ToDictionary(r=>r.Key,r=>(Lots(v,r.Key),v.F.Collection.GetValueOrDefault(r.Key)));int fruitRoom=Math.Min(v.LoadLimit,v.Capacity-v.Stock);  // ↳ Chargen, Hofchronik und Platz vorher.
        var (picked,_,fruitSaid)=Go(v,orchard);v=picked;  // ↳ Der ganze Gang.
        int brought=ripe.Sum(r=>Lots(v,r.Key)-fruitBefore[r.Key].Item1);  // ↳ Heimgebrachte Früchte.
        Check(brought==Math.Min(ripe.Sum(r=>r.N),fruitRoom)&&ripe.All(r=>v.F.Collection.GetValueOrDefault(r.Key)-fruitBefore[r.Key].Item2==v.S.Outfields!.Plots[orchard.Id].Taken.GetValueOrDefault(r.Key))&&  // ↳ Hofchronik zählt genau mit.
            (brought==ripe.Sum(r=>r.N))!=fruitSaid.Contains("bleiben für den nächsten Gang"),$"Obst je Baum · {brought} · {fruitSaid}");  // ↳ Was nicht passt, bleibt.
        Check(v.S.Lots.Where(l=>ripe.Any(r=>r.Key==l.K)&&l.Day==v.F.Day).All(l=>l.Until==l.Day+Valley.ShelfLife(l.K)-1&&l.Q is >=0 and <=2),"Obst mit eigener Frist");  // ↳ Wie Funde im Gebiet.

        // Dritte Fläche: Waldstück. Am Feldweg braucht es keinen Weg, der eigene Wald hat mehr Vorrat als das Gebiet.
        var wood=Nearest(v,"wald");var forest=v.OutfieldIn(wood)!;TownTests.Explore(v,wood);v=Reload(v);  // ↳ Erkundet.
        var third=v.PreviewBuyOutfield(wood);Check(third.Ok&&third.Price==Outfields.PriceFor(forest.Base,2)&&v.BuyOutfield(third).Ok,"Dritte Fläche");  // ↳ Die Hälfte mehr.
        if(forest.Lay.Key=="weg")Check(v.PreviewOutfieldPath(wood).Problem=="Ein fester Weg führt schon bis an die Fläche.","Am Feldweg kein Weg nötig");  // ↳ Lage mit Weg.
        var berries=Countryside.GoodsAt(Countryside.FormAt(v.S.Seed,wood),v.F.Season).ToArray();  // ↳ Waren des Walds im Sommer.
        Check(berries.All(g=>v.OutfieldStock(forest,g.Key,v.F.Season)>=Countryside.Span(g).Stock),"Eigener Wald mit mindestens dem Vorrat des Gebiets");  // ↳ Mehr als frei.
        var woodDay=v.PreviewOutfield(wood);  // ↳ Angebot im Wald.
        if(berries.Length>0){  // ↳ Laub- und Nadelwald tragen im Sommer Heidelbeeren.
            Check(woodDay.Ok,$"Wald im Sommer · {woodDay.Problem}");var berryBefore=berries.ToDictionary(g=>g.Key,g=>Lots(v,g.Key));  // ↳ Chargen vorher.
            var (gathered,_,woodSaid)=Go(v,wood);v=gathered;  // ↳ Der ganze Gang.
            foreach(var g in berries){var (least,most,_)=Countryside.Span(g);int n=Lots(v,g.Key)-berryBefore[g.Key];Check(n>=Math.Min(least+1,v.OutfieldStock(forest,g.Key,v.F.Season))&&n<=most+3,$"{g.Name} im eigenen Wald · {n} · {woodSaid}");}  // ↳ Ein Stück mehr als im Gebiet.
        }  // ↳ Ende des Walds

        // Verpachtet: Acker und Schafweide brauchen keinen Gang, die Pacht kommt am ersten Morgen ihrer Jahreszeit.
        var field=Nearest(v,"acker");var acre=v.OutfieldIn(field)!;var pasture=Nearest(v,"weide");var sheep=v.OutfieldIn(pasture)!;  // ↳ Je eine Fläche.
        TownTests.Explore(v,field);TownTests.Explore(v,pasture);v=Reload(v);  // ↳ Beide erkundet.
        Check(v.BuyOutfield(v.PreviewBuyOutfield(field)).Ok&&v.BuyOutfield(v.PreviewBuyOutfield(pasture)).Ok&&v.OutfieldsOwned==5,"Acker und Schafweide gekauft");  // ↳ Fünf Flächen.
        Check(v.PreviewOutfield(field).Problem==$"{acre.Tenant} bewirtschaftet den Acker und zahlt dir Pacht."&&v.PreviewOutfieldPath(field).Problem=="Zu einer verpachteten Fläche brauchst du keinen Weg."&&  // ↳ Kein Gang und kein Weg.
            v.NextRent(acre)==v.F.Options.Length-v.F.Date+1&&v.NextRent(sheep)==v.F.Options.Length-v.F.Date+1&&v.NextRent(meadow)==null,$"Nächster Zahltag · {v.NextRent(acre)}");  // ↳ Beide zahlen im Herbst.
        decimal rents=Outfields.RentOf(acre)+Outfields.RentOf(sheep);  // ↳ Pacht beider Flächen.
        Check(Outfields.RentOf(acre)==Euro.Round(acre.Base*acre.Use.Rent/1000m)&&Outfields.RentOf(sheep)>0&&Outfields.RentDue(sheep.Use,0)&&Outfields.RentDue(sheep.Use,1)&&!Outfields.RentDue(sheep.Use,3)&&  // ↳ Schäfer zahlt dreimal im Jahr.
            Outfields.RentDue(acre.Use,2)&&!Outfields.RentDue(acre.Use,1),"Zahltage");  // ↳ Bauer nach der Ernte.
        Until(v,x=>x.F.Season==2,"Herbst");v=Reload(v);  // ↳ Erster Herbstmorgen.
        Check(v.S.Outfields!.Rent==rents&&v.S.Outfields.Plots[field.Id].Rents==1&&v.S.Outfields.Plots[pasture.Id].Rents==1&&v.F.Log.Income.GetValueOrDefault(Outfields.RentAccount)==rents&&  // ↳ Buch und Tagesbuch.
            v.Notices.Count(n=>n.Day==v.F.Day&&n.Text.StartsWith("Pacht · ",StringComparison.Ordinal))==2&&v.Notices.Any(n=>n.Text.Contains(acre.Tenant)&&n.Text.Contains("für den Acker")),$"Pacht am ersten Herbstmorgen · {v.S.Outfields.Rent} gegen {rents}");  // ↳ Hofpost.
        Check(v.Finish().Ok,"Tagesabschluss");v=Reload(v);Check(v.S.Outfields!.Rent==rents,"Pacht nur am ersten Morgen");  // ↳ Am zweiten Tag nichts.

        // Grenze: höchstens acht Flächen je Hof, jede zum Preis ihrer Stelle in der Folge.
        var rich=FarmFixtures.Reload(v);rich.F.Money=20000;  // ↳ Genug Geld für alle.
        var more=(from x in Enumerable.Range(-6,13) from z in Enumerable.Range(-6,13) let t=new Tract(x,z) where rich.OutfieldIn(t)!=null&&rich.PlotAt(t)==null orderby t.Ring,t.X,t.Z select t).Take(4).ToArray();  // ↳ Vier weitere Flächen.
        foreach(var t in more)TownTests.Explore(rich,t);rich=Reload(rich);  // ↳ Alle erkundet.
        foreach(var t in more.Take(3)){var offer=rich.PreviewBuyOutfield(t);Check(offer.Ok&&offer.Price==Outfields.PriceFor(rich.OutfieldIn(t)!.Base,rich.OutfieldsOwned)&&rich.BuyOutfield(offer).Ok,$"Fläche {rich.OutfieldsOwned+1}");}  // ↳ Sechs bis acht.
        Check(rich.OutfieldsOwned==Outfields.Most&&rich.PreviewBuyOutfield(more[3]).Problem==$"Mehr als {Outfields.Most} Außenflächen kann dein Hof nicht bewirtschaften.","Höchstens acht Flächen");rich=Reload(rich);  // ↳ Grenze je Hof.

        // Weiher: Angeln nur mit Angel im Frühling und Sommer, Abfischen im Herbst, im Winter zugefroren.
        var p=Valley.Create(11);p.F.Money=3000;p.S.Barrow=true;var pond=Nearest(p,"teich");var weiher=p.OutfieldIn(pond)!;  // ↳ Hof mit nahem Weiher.
        TownTests.Explore(p,pond);p=Reload(p);Check(p.BuyOutfield(p.PreviewBuyOutfield(pond)).Ok,"Weiher gekauft");  // ↳ Erste Fläche.
        Check(p.PreviewOutfield(pond).Problem=="Kaufe zuerst eine Angel. Es gibt sie am Teich oder am Dorfsee.","Ohne Angel kein Fang");  // ↳ Die Angel gehört zum Hof.
        Check(p.BuyRod().Ok,"Angel gekauft");p.F.Weather="sun";p=Reload(p);var spring=p.PreviewOutfield(pond);  // ↳ Mit Angel.
        int fishBefore=Lots(p,"carp")+Lots(p,"tench");var (angled,_,angleSaid)=Go(p,pond);p=angled;int caught=Lots(p,"carp")+Lots(p,"tench")-fishBefore;  // ↳ Ein Gang mit der Angel.
        Check(spring.Ok&&caught is 1 or 2&&caught==spring.Units&&p.S.Outfields!.Plots[pond.Id].Yield.Values.Sum()==caught,$"Angeln am eigenen Weiher · {caught} · {angleSaid}");  // ↳ Ein oder zwei Fische.
        Until(p,x=>x.F.Season==2,"Herbst am Weiher");p.F.Weather="sun";p=Reload(p);  // ↳ Zeit zum Abfischen.
        int carp=p.OutfieldStock(weiher,"carp",2),tench=p.OutfieldStock(weiher,"tench",2);var net=p.PreviewOutfield(pond);  // ↳ Bestand des Herbsts.
        Check(net.Ok&&net.Units==carp+tench&&net.Minutes-spring.Minutes==Outfields.NetWork-weiher.Use.Work&&carp>=2,$"Abfischen im Herbst · {net.Yield} · {net.Minutes} gegen {spring.Minutes} Minuten");  // ↳ Länger und mehr.
        fishBefore=Lots(p,"carp")+Lots(p,"tench");var (netted,_,netSaid)=Go(p,pond);p=netted;int haul=Lots(p,"carp")+Lots(p,"tench")-fishBefore;  // ↳ Der ganze Gang.
        Check(haul==Math.Min(carp+tench,p.LoadLimit)&&netSaid.Contains("Karpfen"),$"Abgefischt · {haul} · {netSaid}");  // ↳ Was passt, kommt mit.
        Until(p,x=>x.F.Season==3,"Winter am Weiher");p=Reload(p);Check(p.PreviewOutfield(pond).Problem=="Der Weiher ist zugefroren.","Im Winter zugefroren");  // ↳ Winterruhe.

        // Ältere Spielstände laden ohne Speicherteil, falsche Speicherteile werden abgelehnt.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Outfields==null,"Hof ohne Außenfläche lädt ohne Speicherteil");  // ↳ Feld entfällt.
        var gate=v.Gate(field)!.Value;var foggy=(from x in Enumerable.Range(-12,25) from z in Enumerable.Range(-12,25) let t=new Tract(x,z) where v.OutfieldIn(t)!=null&&!v.Explored(t) orderby t.Ring,t.X,t.Z select t).First();  // ↳ Ein Angebot im Nebel.
        int spoiled=0;decimal fogPrice=Outfields.PriceFor(v.OutfieldIn(foggy)!.Base,5);  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Fläche im Nebel",x=>{x.S.Outfields!.Plots[foggy.Id]=new(){Order=5,Bought=x.F.Day,Price=fogPrice,Term=x.F.Calendar/x.F.Options.Length};x.S.Outfields.Paid+=fogPrice;}),  // ↳ Nur erkundete Gebiete.
            ("Preis außerhalb der Folge",x=>{x.S.Outfields!.Plots[hay.Id].Price+=1;x.S.Outfields.Paid+=1;}),("Summe stimmt nicht",x=>x.S.Outfields!.Paid+=1),  // ↳ Preise und Summen.
            ("Weg zum Acker",x=>{x.S.Outfields!.Plots[field.Id].Path=x.F.Day;x.S.Outfields.Paid+=Outfields.PathPrice(field);}),  // ↳ Kein Weg zur verpachteten Fläche.
            ("Pacht zu oft",x=>{x.S.Outfields!.Plots[field.Id].Rents+=999;x.S.Outfields.Rent+=999*Outfields.RentOf(acre);}),  // ↳ Höchstens eine Pacht je Tag.
            ("Heu ohne Erlös",x=>x.S.Outfields!.Plots[hay.Id].HaySold+=1),("Mehr Obst als die Hofchronik",x=>{var o=x.S.Outfields!.Plots[orchard.Id];o.Yield[o.Yield.Keys.First()]+=999;}),  // ↳ Erlös und Hofchronik.
            ("Vorrat überzogen",x=>{var o=x.S.Outfields!.Plots[orchard.Id];o.Term=x.F.Calendar/x.F.Options.Length;o.Taken[ripe[0].Key]=999;}),("Kauf in der Zukunft",x=>x.S.Outfields!.Plots[pasture.Id].Bought=x.F.Day+1),  // ↳ Vorrat und Tag.
            ("Gang ohne Buch",x=>{x.S.Outfields=null;x.Player.Jobs.Add(new(Outskirts.Tool,x.Gate(hay)!.Value,0,Outfields.Prefix+hay.Id,Units:fast));}),  // ↳ Auftrag ohne Fläche.
            ("Gang zum Acker",x=>x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,Outfields.Prefix+field.Id,Units:60))),  // ↳ Verpachtet, kein Gang.
            ("Gang mit falscher Dauer",x=>x.Player.Jobs.Add(new(Outskirts.Tool,x.Gate(hay)!.Value,0,Outfields.Prefix+hay.Id,Units:5)))}){  // ↳ Dauer im Auftrag.
            var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Eine verdorbene Kopie.
            bool refusedLoad=false;try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refusedLoad=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refusedLoad,"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        var valid=FarmFixtures.Reload(v);valid.Player.Jobs.Add(new(Outskirts.Tool,valid.Gate(hay)!.Value,0,Outfields.Prefix+hay.Id,Units:valid.PreviewOutfield(hay).Minutes));  // ↳ Gültiger Gang zum Vergleich.
        Check(ValleyStore.Decode(ValleyStore.Encode(valid)).Player.Jobs.Count==1,"Gültiger Gang lädt");  // ↳ Die Gegenproben prüfen nur Fehler.

        Console.WriteLine($"OK AUSSENFLÄCHEN · {Outfields.Uses.Length} Nutzungen, {Outfields.Lays.Length} Lagen, {Outfields.Sellers.Length} Verkäufer · 5 Gegenden mit {offers} Flächen, davon {near} bis 6 Gebiete weit, nur in freien Gebieten · "+  // ↳ Meldet die Probe.
            $"Kauf nach dem Erkunden für {Euro.Show(buy.Price)} als Grundstück ohne Hoffläche, zweite Fläche ein Viertel teurer, höchstens {Outfields.Most} · Weg für {Euro.Show(path.Price)} kürzt den Gang von {slow} auf {fast} Minuten · "+  // ↳ Kauf und Weg.
            $"{kg} kg Heu im späten Frühling an den Nachbarhof für {Euro.Show(hayMoney)}, mit Offenstall {stored/1000} kg auf den Heuboden · {brought} Früchte von {trees.Trees.Length} Bäumen · "+  // ↳ Heu und Obst.
            $"Pacht {Euro.Show(rents)} am ersten Herbstmorgen · Weiher {caught} Fische mit der Angel, {haul} beim Abfischen, im Winter zu · {refused} Aufträge unterwegs abgewiesen · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Pacht, Weiher und Gegenproben.
    }  // ↳ Ende von Run
}  // ↳ Ende von OutfieldTests
