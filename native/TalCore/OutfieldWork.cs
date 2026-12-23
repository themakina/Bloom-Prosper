using System.Text.Json.Serialization;  // ↳ Buch, das erst mit dem ersten Kauf entsteht.
using Bloom;  // ↳ Ergebnisse und Euro des Spielkerns.
using static Bloom.Result;  // ↳ Kurzform für Yes und No.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.05 · Spielstand und Ablauf der Außenflächen (Katalog in Outfields.cs). Gekauft wird eine Fläche in einem erkundeten
// Gebiet über dasselbe Buchungskonto wie jede Anlage: Der Preis steht als Grundstück in den Anlagen, zählt aber nicht zur
// Hoffläche. Den Weg dorthin richtet die Hofperson einmal gegen Geld her, danach geht der Gang um ein Drittel schneller. Zu
// einer selbst bewirtschafteten Fläche geht die Hofperson wie zu einem Gebiet der Landkarte über den Hofrand, einmal am Tag
// und zurück vor der Dämmerung. Je Jahreszeit hat eine Fläche einen festen Vorrat. Was nicht ins Lager passt, bleibt für den
// nächsten Gang. Heu kommt auf den Heuboden, den Rest kauft der Nachbarhof. Schafweide und Acker bringen Pacht am ersten
// Morgen ihrer Zahljahreszeit, ohne Gang.

// Spielstand der Außenflächen. Fehlt bis zum ersten Kauf.
public sealed class OutfieldBook  // ↳ Gekaufte Flächen und Summen.
{  // ↳ Beginn von OutfieldBook
    public int Since;  // ↳ Tag des ersten Kaufs.
    public decimal Paid,Rent,Hay;  // ↳ Gezahlt für Flächen und Wege, erhaltene Pacht und Erlös aus Heu, das der Nachbarhof nahm.
    public Dictionary<string,OutfieldPlot> Plots=[];  // ↳ Je Fläche, Schlüssel „x,z“ wie beim Gebiet.
}  // ↳ Ende von OutfieldBook
// Eine gekaufte Fläche.
public sealed class OutfieldPlot  // ↳ Je Fläche ein Eintrag.
{  // ↳ Beginn von OutfieldPlot
    public int Order,Bought,Path,Term,Last,Trips,Rents,HaySold;  // ↳ Nummer des Kaufs ab 0, Kauftag, Tag des Wegs oder 0, Jahreszeit der Entnahme, letzter Gang, Gänge, Pachtzahlungen, an den Nachbarhof abgegebenes Heu in kg.
    public decimal Price;  // ↳ Gezahlter Kaufpreis.
    public Dictionary<string,int> Taken=[];  // ↳ In der Jahreszeit Term entnommen je Ware, beim Heu 1 für den Schnitt.
    public Dictionary<string,int> Yield=[];  // ↳ Seit dem Kauf heimgebracht je Ware, Heu in kg.
}  // ↳ Ende von OutfieldPlot
// Kauf einer Fläche oder des Wegs dorthin: Gebiet, Name, Preis und erster Sperrgrund.
public sealed record OutfieldBuy(Tract At,string Name,decimal Price,string Problem)  // ↳ Wie das Angebot eines Grundstücks.
{  // ↳ Beginn von OutfieldBuy
    public bool Ok=>Problem=="";  // ↳ Ohne Sperrgrund kann gekauft werden.
}  // ↳ Ende von OutfieldBuy
// Gang zu einer eigenen Fläche: Auftrag, Name, heutiger Ertrag in Worten, Stück oder beim Heu kg, Dauer in Spielminuten und
// erster Sperrgrund.
public sealed record OutfieldQuote(TaskOrder Order,string Name,string Yield,int Units,int Minutes,string Problem)  // ↳ Wie das Angebot eines Streifzugs.
{  // ↳ Beginn von OutfieldQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Sperrgrund kann es losgehen.
}  // ↳ Ende von OutfieldQuote

public sealed partial class Valley  // ↳ Erweitert das Tal um die Außenflächen.
{  // ↳ Beginn von Valley
    // Fläche zum Verkauf in einem Gebiet oder null. Hof, Dorf und die Orte des Umlands bleiben frei.
    public Outfield? OutfieldIn(Tract t)=>FixedTracts().ContainsKey(t)?null:Outfields.At(S.Seed,t);  // ↳ Fest je Startwert.
    // Gekaufte Fläche in einem Gebiet oder null.
    public OutfieldPlot? PlotAt(Tract t)=>S.Outfields?.Plots.GetValueOrDefault(t.Id);  // ↳ Nur, was der Hof besitzt.
    // Zahl der gekauften Flächen.
    public int OutfieldsOwned=>S.Outfields?.Plots.Count??0;  // ↳ Für Preis und Grenze.
    // Gekaufte Flächen in der Reihenfolge des Kaufs.
    public IReadOnlyList<(Outfield Outfield,OutfieldPlot Plot)> OwnedOutfields()=>S.Outfields is not {} b?[]:  // ↳ Leer vor dem ersten Kauf.
        [..b.Plots.OrderBy(p=>p.Value.Order).Select(p=>(OutfieldIn(Tract.Parse(p.Key)!.Value)!,p.Value))];  // ↳ Für Fenster und Proben.
    // Name einer Fläche, etwa „Heuwiese am Erlengrund“.
    public string OutfieldName(Outfield h)=>Outfields.Name(S.Seed,h);  // ↳ Nutzung und Flurname.
    // Heutiger Preis einer Fläche nach der Zahl der schon gekauften.
    public decimal OutfieldPrice(Outfield h)=>PlotAt(h.At) is {} plot?plot.Price:Outfields.PriceFor(h.Base,OutfieldsOwned);  // ↳ Gekauft gilt der gezahlte Preis.

    // Vorschau des Kaufs einer Fläche. Sie ändert nichts am Hof.
    public OutfieldBuy PreviewBuyOutfield(Tract t){  // ↳ Für Karte, Kauf und Proben.
        var h=OutfieldIn(t);string name=h==null?"":OutfieldName(h);decimal price=h==null?0:OutfieldPrice(h);  // ↳ Angebot, Name und Preis.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Kauf.
            h==null?"Hier steht kein Land zum Verkauf.":  // ↳ Kein Angebot in diesem Gebiet.
            S.Survey?.Explored.ContainsKey(t.Id)!=true?"Erkunde zuerst das Gebiet, in dem die Fläche liegt.":  // ↳ Erst hingehen und umsehen.
            PlotAt(t)!=null?$"Die {Outfields.Asset} gehört schon dir.":  // ↳ Nur einmal kaufen.
            OutfieldsOwned>=Outfields.Most?$"Mehr als {Outfields.Most} Außenflächen kann dein Hof nicht bewirtschaften.":  // ↳ Grenze je Hof.
            !Euro.Valid(F.Log.Cost+price)?"Heutiger Buchungsrahmen ausgeschöpft.":  // ↳ Wie bei jeder Buchung.
            F.Money<price?$"Für die Fläche fehlen {Euro.Show(price-F.Money)}.":"";  // ↳ Genug Geld in der Kasse.
        return new(t,name,price,problem);  // ↳ Angebot mit Preis.
    }  // ↳ Ende von PreviewBuyOutfield
    // Kauft genau die gezeigte Fläche zum gezeigten Preis.
    public Result BuyOutfield(OutfieldBuy plan){  // ↳ Wie BuyLand für die Parzellen am Hof.
        var live=PreviewBuyOutfield(plan.At);  // ↳ Angebot zum jetzigen Stand.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(live!=plan)return No("Das Angebot hat sich geändert. Prüfe Fläche und Preis erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        Pay(Outfields.Account,live.Price,"flur");  // ↳ Gemeinsamer Buchungsweg, die Anlage steht unter Grundstücken.
        var book=S.Outfields??=new(){Since=F.Day};  // ↳ Der erste Kauf legt das Buch an.
        book.Plots[plan.At.Id]=new(){Order=book.Plots.Count,Bought=F.Day,Price=live.Price,Term=WildTerm};book.Paid+=live.Price;Revision++;  // ↳ Fläche mit Kauftag und Preis.
        return Yes($"{live.Name} gekauft   ·   −{Euro.Show(live.Price)}");  // ↳ Bestätigt Fläche und Preis.
    }  // ↳ Ende von BuyOutfield

    // Vorschau des Wegs zu einer eigenen Fläche. Ein Weg lohnt nur, wo die Hofperson selbst hingeht.
    public OutfieldBuy PreviewOutfieldPath(Tract t){  // ↳ Für Fenster, Kauf und Proben.
        var h=OutfieldIn(t);var plot=PlotAt(t);decimal price=Outfields.PathPrice(t);  // ↳ Fläche, Besitz und Preis.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Weg.
            h==null||plot==null?"Diese Fläche gehört dir noch nicht.":  // ↳ Nur zur eigenen Fläche.
            h.Use.Leased?"Zu einer verpachteten Fläche brauchst du keinen Weg.":  // ↳ Der Pächter kommt selbst hin.
            h.Lay.Key=="weg"?"Ein fester Weg führt schon bis an die Fläche.":  // ↳ Lage am Feldweg.
            plot.Path>0?"Der Weg ist schon hergerichtet.":  // ↳ Nur einmal.
            Player.Jobs.Count>0&&Outfields.FromKey(Player.Jobs[0].K)==t?"Richte den Weg her, wenn du von der Fläche zurück bist.":  // ↳ Die Länge des laufenden Gangs bleibt fest.
            !Euro.Valid(F.Log.Cost+price)?"Heutiger Buchungsrahmen ausgeschöpft.":  // ↳ Wie bei jeder Buchung.
            F.Money<price?$"Für den Weg fehlen {Euro.Show(price-F.Money)}.":"";  // ↳ Genug Geld in der Kasse.
        return new(t,h==null?"":OutfieldName(h),price,problem);  // ↳ Angebot mit Preis.
    }  // ↳ Ende von PreviewOutfieldPath
    // Richtet genau den gezeigten Weg her.
    public Result BuildOutfieldPath(OutfieldBuy plan){  // ↳ Einmal je Fläche.
        var live=PreviewOutfieldPath(plan.At);  // ↳ Angebot zum jetzigen Stand.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(live!=plan)return No("Das Angebot hat sich geändert. Prüfe den Weg erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        Pay(Outfields.Account,live.Price,"weg");  // ↳ Die Anlage steht unter Wegen, Zäunen und Leuchten.
        PlotAt(plan.At)!.Path=F.Day;S.Outfields!.Paid+=live.Price;Revision++;  // ↳ Weg mit Tag.
        return Yes($"Weg {OutfieldIn(plan.At)!.Use.To} {live.Name} hergerichtet   ·   −{Euro.Show(live.Price)}");  // ↳ Bestätigt Weg und Preis, etwa „zum Waldstück“.
    }  // ↳ Ende von BuildOutfieldPath

    // Gehzeit vom Ausgang am Hofrand bis zur Fläche: wie ins Gebiet, mit Zu- oder Abschlag der Lage und mit Weg kürzer.
    int OutfieldWalk(Outfield h,Cell gate){  // ↳ Gleiche Rechnung für Vorschau, Auftrag und Ladeprüfung.
        int walk=Countryside.Walk(h.At,gate,Stride==1)*(100+h.Lay.Walk);  // ↳ Gehzeit mal Lage in Hundertsteln.
        if(PlotAt(h.At) is {Path:>0})walk=walk*Outfields.PathShare/100;  // ↳ Mit Weg ein Drittel schneller.
        return Math.Max(1,(walk+99)/100);  // ↳ Aufgerundet, mindestens eine Minute.
    }  // ↳ Ende von OutfieldWalk
    // Arbeit vor Ort: je Nutzung fest, das Abfischen im Herbst dauert länger.
    static int OutfieldLabour(Outfield h,int season)=>h.Use.Key=="teich"&&season==2?Outfields.NetWork:h.Use.Work;  // ↳ Spielminuten vor Ort.
    // Gehzeit einer Richtung und Arbeit vor Ort für die Anzeige, null ohne Fläche oder ohne freien Ausgang.
    public (int Walk,int Work)? OutfieldLeg(Tract t)=>OutfieldIn(t) is {} h&&Gate(t) is {} gate?(OutfieldWalk(h,gate),OutfieldLabour(h,F.Season)):null;  // ↳ Für Flächenansicht und Probe, dieselbe Rechnung wie der Auftrag.
    // Dauer eines Gangs zur Fläche ab seinem Ausgang in Spielminuten, 0 bei jedem anderen Auftrag. Für ValidForay.
    int OutfieldMinutes(TaskOrder j)=>Outfields.FromKey(j.K) is {} t&&OutfieldIn(t) is {} h?2*OutfieldWalk(h,j.Goal)+OutfieldLabour(h,F.Season):0;  // ↳ Hin, dort und zurück.

    // Fester Wurf zu Tag, Fläche und Ware, eigene Folge neben den Funden im Gebiet.
    uint PlotRoll(Tract t,int good,int salt)=>TractRoll(t,good,salt+9600);  // ↳ Gleich bei Vorschau, Laden und Abrechnung.
    // Zuschlag der Lage auf eine Menge.
    static int Boost(Outfield h,int n)=>n*(100+h.Lay.Yield)/100;  // ↳ Südhang mehr, Kuppe weniger.
    // Vorrat einer Ware auf der Fläche in einer Jahreszeit, 0 wenn sie dort dann nicht wächst. Beim Heu 1 für den Schnitt.
    public int OutfieldStock(Outfield h,string key,int season){  // ↳ Für Ertrag und Ladeprüfung.
        switch(h.Use.Key){  // ↳ Je Nutzung eigene Regeln.
            case "heu":return key==Outfields.Hay&&season<3?1:0;  // ↳ Ein Schnitt im Frühling, Sommer und Herbst.
            case "obst":  // ↳ Früchte je Baum in den Jahreszeiten ihrer Art.
                int trees=h.Trees.Count(k=>k==key);  // ↳ Bäume dieser Art.
                return trees>0&&Valley.TreeFruits.First(f=>f.Key==key).Season.Contains(season)?Math.Max(trees,Boost(h,trees*Outfields.FruitsPerTree)):0;  // ↳ Mindestens eine Frucht je Baum.
            case "wald":  // ↳ Waren des Walds, mehr als im freien Gebiet.
                if(Outskirts.Find(key) is not {} g||!Countryside.FormAt(S.Seed,h.At).Goods[season].Contains(key))return 0;  // ↳ Wächst hier nicht.
                int stock=Countryside.Span(g).Stock;return Math.Max(stock,stock*h.Area*(100+h.Lay.Yield)/125000);  // ↳ Je 1.250 m² ein Vorrat wie im Gebiet.
            case "teich":  // ↳ Karpfen und Schleien.
                int n=h.Area*(100+h.Lay.Yield);  // ↳ Fläche mal Lage.
                return (key,season) switch{("carp",0 or 1)=>Math.Max(1,n/40000),("tench",0 or 1)=>n/60000,("carp",2)=>Math.Max(2,n/8000),("tench",2)=>n/24000,_=>0};  // ↳ Angeln im Frühling und Sommer, Abfischen im Herbst.
            default:return 0;  // ↳ Verpachtete Flächen bringen keine Ware.
        }  // ↳ Ende der Nutzungen
    }  // ↳ Ende von OutfieldStock
    // Was von einer Ware auf der Fläche in dieser Jahreszeit noch zu holen ist.
    public int OutfieldLeft(Outfield h,OutfieldPlot plot,string key)=>Math.Max(0,OutfieldStock(h,key,F.Season)-(plot.Term==WildTerm?plot.Taken.GetValueOrDefault(key):0));  // ↳ Neue Jahreszeit, voller Vorrat.
    // Heu eines Schnitts in kg: 100 g je m², mal Lage, im Herbst als Grummet weniger.
    public static int HayCut(Outfield h,int season)=>Boost(h,h.Area*Outfields.HayGrams/1000)*(season==2?Outfields.Grummet:100)/100;  // ↳ Ganze Kilogramm.

    // Ertrag eines Gangs heute: je Ware Schlüssel, Name, Menge und Güte, beim Heu die kg unter „heu“. why nennt den Grund,
    // wenn heute nichts zu holen ist.
    List<(string Key,string Name,int N,int Q)> OutfieldFinds(Outfield h,OutfieldPlot plot,out string why){  // ↳ Gleich für Vorschau und Abrechnung.
        var list=new List<(string,string,int,int)>();why="";int season=F.Season;  // ↳ Noch nichts.
        switch(h.Use.Key){  // ↳ Je Nutzung eigene Regeln.
            case "heu":  // ↳ Ein Schnitt je Jahreszeit bei trockenem Wetter.
                why=season==3?"Im Winter wächst hier kein Gras.":  // ↳ Winterruhe.
                    season==0&&SeasonPart<50?"Das Gras ist erst ab der Mitte des Frühlings hoch genug.":  // ↳ Erster Schnitt im späten Frühling.
                    season==2&&SeasonPart>=70?"Für das Grummet ist es in diesem Herbst zu spät.":  // ↳ Zweiter Aufwuchs nur bis in den Herbst.
                    OutfieldLeft(h,plot,Outfields.Hay)==0?"Die Wiese ist in dieser Jahreszeit schon gemäht.":  // ↳ Ein Schnitt je Jahreszeit.
                    !HayWeather?"Bei Regen und Schnee wird aus Gras kein Heu.":"";  // ↳ Wie bei der Mahd am Hof.
                if(why=="")list.Add((Outfields.Hay,"Heu",HayCut(h,season),0));  // ↳ Der ganze Schnitt.
                break;  // ↳ Ende der Heuwiese
            case "obst":  // ↳ Je Obstart der Rest der Jahreszeit.
                for(int i=0;i<Valley.TreeFruits.Length;i++){  // ↳ In der Reihenfolge des Katalogs.
                    var f=Valley.TreeFruits[i];int left=OutfieldLeft(h,plot,f.Key);if(left==0)continue;  // ↳ Diese Art trägt gerade nicht.
                    uint r=PlotRoll(h.At,i,11)%1000;list.Add((f.Key,f.Name,left,r<100?2:r<600?1:0));  // ↳ Premium zu 10 %, A zu 50 %, B zu 40 %.
                }  // ↳ Ende der Obstarten
                if(list.Count==0)why=season is 1 or 2?"Die Bäume sind in dieser Jahreszeit abgeerntet.":"Obst reift hier im Sommer und im Herbst.";  // ↳ Grund ohne Ertrag.
                break;  // ↳ Ende der Streuobstwiese
            case "wald":  // ↳ Je Ware des Walds eine Menge.
                for(int i=0;i<Outskirts.Goods.Length;i++){  // ↳ In der Reihenfolge des Katalogs.
                    var g=Outskirts.Goods[i];int left=OutfieldLeft(h,plot,g.Key);if(left==0)continue;  // ↳ Wächst gerade nicht oder schon gesammelt.
                    var (least,most,_)=Countryside.Span(g);  // ↳ Spanne wie im Gebiet.
                    int n=least+1+(int)(PlotRoll(h.At,i,12)%(uint)(most-least+2));  // ↳ Im eigenen Wald ein Stück mehr als im Gebiet, bis zu zwei.
                    if(g.Key=="marone"&&F.Weather is "rain" or "mist")n++;  // ↳ Nach Regen und bei Nebel mehr Pilze.
                    uint r=PlotRoll(h.At,i,13)%1000;list.Add((g.Key,g.Name,Math.Min(n,left),r<250?2:r<800?1:0));  // ↳ Premium zu 25 %, A zu 55 %, B zu 20 %.
                }  // ↳ Ende der Waren
                if(list.Count==0)why=Countryside.GoodsAt(Countryside.FormAt(S.Seed,h.At),season).Any()?"In diesem Wald ist in dieser Jahreszeit alles gesammelt.":"In dieser Jahreszeit wächst in diesem Wald nichts zum Sammeln.";  // ↳ Grund ohne Ertrag.
                break;  // ↳ Ende des Waldstücks
            case "teich":  // ↳ Angeln oder Abfischen.
                if(season==3){why="Der Weiher ist zugefroren.";break;}  // ↳ Winterruhe.
                int carp=OutfieldLeft(h,plot,"carp"),tench=OutfieldLeft(h,plot,"tench");  // ↳ Rest der Jahreszeit.
                if(season==2){  // ↳ Im Herbst wird der Weiher abgefischt.
                    if(carp>0)list.Add(("carp",Fishery.Species[0].Name,carp,PlotRoll(h.At,0,14)%1000<200?2:1));  // ↳ Alle Karpfen, Premium zu 20 %.
                    if(tench>0)list.Add(("tench",Fishery.Species[1].Name,tench,PlotRoll(h.At,1,14)%1000<200?2:1));  // ↳ Alle Schleien.
                    if(list.Count==0)why="Der Weiher ist in diesem Herbst schon abgefischt.";  // ↳ Grund ohne Ertrag.
                    break;  // ↳ Ende des Abfischens
                }  // ↳ Ende des Herbsts
                if(S.Fishery?.Rod!=true){why="Kaufe zuerst eine Angel. Es gibt sie am Teich oder am Dorfsee.";break;}  // ↳ Angeln nur mit eigener Angel.
                int bite=1+(int)(PlotRoll(h.At,0,15)%2);bool first=PlotRoll(h.At,1,15)%100<65;  // ↳ Ein oder zwei Fische, meist Karpfen.
                string kind=first&&carp>0||tench==0?"carp":"tench";int there=kind=="carp"?carp:tench;  // ↳ Die andere Art, wenn eine fehlt.
                if(there>0)list.Add((kind,Fishery.SpeciesOf(kind).Name,Math.Min(bite,there),PlotRoll(h.At,2,15)%1000<200?2:1));  // ↳ Premium zu 20 %.
                else why="Im Weiher beißt in dieser Jahreszeit nichts mehr. Im Herbst wird abgefischt.";  // ↳ Vorrat erschöpft.
                break;  // ↳ Ende des Angelns
        }  // ↳ Ende der Nutzungen
        return list;  // ↳ Fester Ertrag des Tages.
    }  // ↳ Ende von OutfieldFinds

    // Vorschau eines Gangs zur eigenen Fläche. Sie ändert nichts am Hof.
    public OutfieldQuote PreviewOutfield(Tract t){  // ↳ Dieselbe Form wie das Angebot eines Gangs ins Gebiet.
        var h=OutfieldIn(t);var plot=PlotAt(t);var gate=Gate(t);  // ↳ Fläche, Besitz und Ausgang am Hofrand.
        int minutes=h!=null&&gate is {} at?2*OutfieldWalk(h,at)+OutfieldLabour(h,F.Season):0;  // ↳ Hin, dort und zurück.
        var order=new TaskOrder(Outskirts.Tool,gate??default,0,Outfields.Prefix+t.Id,Units:minutes);  // ↳ Auftrag am Ausgang wie ein Streifzug, mit seiner Dauer.
        string why="";var finds=h!=null&&plot!=null&&!h.Use.Leased?OutfieldFinds(h,plot,out why):[];  // ↳ Ertrag des Tages.
        int goods=finds.Where(x=>x.Key!=Outfields.Hay).Sum(x=>x.N),units=finds.Sum(x=>x.N);  // ↳ Stück für das Lager und alles zusammen.
        string text=string.Join(", ",finds.Select(x=>x.Key==Outfields.Hay?$"{x.N} kg Heu":$"{x.N} × {x.Name}"));  // ↳ Ertrag in Worten.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Gang.
            h==null?"Hier liegt keine Außenfläche.":  // ↳ Kein Angebot in diesem Gebiet.
            plot==null?"Diese Fläche gehört dir noch nicht.":  // ↳ Erst kaufen.
            h.Use.Leased?$"{h.Tenant} bewirtschaftet {h.Use.The} {h.Use.Name} und zahlt dir Pacht.":  // ↳ Verpachtet, kein Gang nötig.
            plot.Last==F.Day?"Heute warst du schon dort. Morgen wieder.":  // ↳ Ein Gang je Fläche und Tag.
            why!=""?why:  // ↳ Jahreszeit, Wetter oder Vorrat.
            goods>0&&Math.Min(LoadLimit,Capacity-Stock)<=0?"Im Lager ist kein Platz für den Ertrag.":  // ↳ Was nicht passt, bleibt draußen, aber ganz ohne Platz lohnt der Weg nicht.
            gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":"";  // ↳ Der Rand ist in Richtung der Fläche verbaut.
        if(problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";  // ↳ Der Gang ist ein eigener Gang.
        if(problem==""&&TrailWalk(gate!.Value) is var walk&&(walk<0||F.Minutes+walk+minutes/.8+.2>=TractDusk))  // ↳ Mit dem Weg zum Ausgang vor der Dämmerung zurück, mit Sturmlaterne bis 22 Uhr.
            problem=walk<0?"Kein freier Weg zum Hofrand in dieser Richtung.":TractDusk==Outskirts.Dusk?"Vor der Dämmerung um 21 Uhr reicht die Zeit nicht mehr.":  // ↳ Nennt den Grund.
                "Auch mit der Sturmlaterne reicht die Zeit bis 22 Uhr nicht mehr.";  // ↳ Mit Laterne eine Stunde später.
        return new(order,h==null?"":OutfieldName(h),text,units,minutes,problem);  // ↳ Angebot mit Ertrag und Dauer.
    }  // ↳ Ende von PreviewOutfield
    // Bricht genau zum gezeigten Angebot auf.
    public Result GoToOutfield(OutfieldQuote plan){  // ↳ Wie Foray für ein Gebiet.
        if(Outfields.FromKey(plan.Order.K) is not {} t)return No("Wähle eine eigene Außenfläche.");  // ↳ Kein Ziel.
        var live=PreviewOutfield(t);  // ↳ Angebot zum jetzigen Stand.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(live!=plan)return No("Das Angebot hat sich geändert. Prüfe Fläche und Ertrag erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        Player.Jobs.Add(live.Order);Revision++;  // ↳ Die Hofperson geht zum Ausgang.
        return Yes($"Gang zur Außenfläche   ·   {live.Name}");  // ↳ Bestätigt das Ziel.
    }  // ↳ Ende von GoToOutfield
    // Ladeprüfung eines laufenden Gangs zur Fläche: eigene, selbst bewirtschaftete Fläche und Randfeld als Ausgang.
    bool ValidOutfieldOrder(TaskOrder j)=>Outfields.FromKey(j.K) is {} t&&OutfieldIn(t) is {Use.Leased:false}&&PlotAt(t)!=null&&Rim(j.Goal);  // ↳ Form und Dauer prüft ValidForay.

    // Rückkehr von der Fläche: Ertrag einlagern, Heu auf den Heuboden, Rest an den Nachbarhof, Buch fortschreiben. Aufruf aus
    // FinishForay.
    Result FinishOutfield(TaskOrder j,Tract t){  // ↳ Wie FinishTract für die eigene Fläche.
        if(Player.At!=j.Goal)return No("Hofrand nicht erreicht.");  // ↳ Nur die eigene Figur am Ausgang.
        if(OutfieldIn(t) is not {} h||PlotAt(t) is not {} plot||h.Use.Leased)return No("Diese Fläche bewirtschaftest du nicht selbst.");  // ↳ Kommt bei gültigem Stand nicht vor.
        if(plot.Last==F.Day)return No("Heute warst du schon dort.");  // ↳ Doppelte Gänge zählen nicht.
        if(plot.Term!=WildTerm){plot.Term=WildTerm;plot.Taken.Clear();}  // ↳ Neue Jahreszeit, neuer Vorrat.
        var finds=OutfieldFinds(h,plot,out string why);string name=OutfieldName(h);  // ↳ Ertrag des Tages.
        plot.Last=F.Day;plot.Trips++;Revision++;  // ↳ Zählt den Gang auch ohne Ertrag.
        void Count(string key,int n){plot.Taken[key]=plot.Taken.GetValueOrDefault(key)+n;plot.Yield[key]=plot.Yield.GetValueOrDefault(key)+n;}  // ↳ Vorrat der Jahreszeit und Summe seit dem Kauf.
        if(finds.Count==0)return Yes($"{name}   ·   {(why==""?"Heute nichts zu holen":why.TrimEnd('.'))}");  // ↳ Etwa das Wetter hat umgeschlagen.
        if(finds[0].Key==Outfields.Hay){  // ↳ Heu: Boden, dann Nachbarhof.
            int kg=finds[0].N,stored=StoreHay(kg*1000,Outfields.HayOrigin),kept=(stored+999)/1000,sold=kg-kept;  // ↳ Was auf die Heuböden passt, angefangene kg zählen dort.
            decimal money=sold*Outfields.HayRate;  // ↳ Ganze kg zum festen Preis.
            if(money>0&&(!Euro.Valid(F.Money+money)||!Euro.Valid(F.Log.Gain+money))){sold=0;money=0;}  // ↳ Lässt sich nicht buchen, dann bleibt der Rest als Mulch liegen.
            if(money>0){Game.BookMoney(Outfields.HayAccount,money);plot.HaySold+=sold;S.Outfields!.Hay+=money;}  // ↳ Gemeinsame Buchungsstelle.
            Count(Outfields.Hay,kept+sold);  // ↳ Ein Schnitt, in kg gezählt.
            plot.Taken[Outfields.Hay]=1;  // ↳ In dieser Jahreszeit gemäht.
            string where=stored>0?$"{Measures.Show(stored/1000m,Unit.Kilogram)} auf den Heuboden":"";  // ↳ Teil auf dem eigenen Boden.
            string rest=money>0?$"{sold} kg an den Nachbarhof {Euro.Show(money,true)}":kg>kept?"der Rest bleibt als Mulch liegen":"";  // ↳ Verkauf oder Rest.
            return Yes($"{name}   ·   {kg} kg Heu gemäht"+(where==""?"":"   ·   "+where)+(rest==""?"":"   ·   "+rest));  // ↳ Rückmeldung für Tagebuch und Meldung.
        }  // ↳ Ende des Heus
        string what=StoreGoods(finds,Count,out int left);  // ↳ Gemeinsamer Weg ins Lager wie die Funde im Gebiet.
        if(what=="")what="Im Lager war kein Platz";  // ↳ Kommt nur vor, wenn das Lager unterwegs voll wurde.
        return Yes($"{name}   ·   {what}"+(left>0?$"   ·   {left} bleiben für den nächsten Gang":""));  // ↳ Rückmeldung für Tagebuch und Meldung.
    }  // ↳ Ende von FinishOutfield

    // Am ersten Morgen einer Jahreszeit zahlen Schäfer und Bauern die Pacht ihrer Flächen. Aufruf aus CloseDate nach dem
    // Tageswechsel, für Flächen, die vor heute gekauft wurden.
    void OutfieldMorning(){  // ↳ Höchstens eine Zahlung je Fläche und Morgen.
        if(S.Outfields is not {} book||F.Date!=1)return;  // ↳ Nur am ersten Tag einer Jahreszeit.
        foreach(var (h,plot) in OwnedOutfields()){  // ↳ In der Reihenfolge des Kaufs.
            decimal rent=Outfields.RentOf(h);  // ↳ Pacht dieses Zahltags.
            if(!h.Use.Leased||!Outfields.RentDue(h.Use,F.Season)||plot.Bought>=F.Day||rent<=0||!Euro.Valid(F.Money+rent)||!Euro.Valid(F.Log.Gain+rent))continue;  // ↳ Kein Zahltag oder nicht buchbar.
            Game.BookMoney(Outfields.RentAccount,rent);plot.Rents++;book.Rent+=rent;Revision++;  // ↳ Gemeinsame Buchungsstelle.
            AddNotice($"Pacht · {h.Tenant} zahlt {Euro.Show(rent)} für {h.Use.The} {OutfieldName(h)}.",BulletinKind.Farm);  // ↳ Meldung in der Hofpost.
        }  // ↳ Ende der Flächen
    }  // ↳ Ende von OutfieldMorning
    // Nächster Zahltag einer verpachteten Fläche in Tagen ab heute, null bei selbst bewirtschafteten Flächen.
    public int? NextRent(Outfield h){  // ↳ Für die Flächenansicht.
        if(!h.Use.Leased)return null;  // ↳ Keine Pacht.
        int length=Math.Max(1,F.Options.Length),rest=length-F.Date+1;  // ↳ Tage bis zum nächsten Jahreszeitwechsel.
        for(int k=1;k<=4;k++)if(Outfields.RentDue(h.Use,(F.Season+k)%4))return rest+(k-1)*length;  // ↳ Erste Jahreszeit mit Zahltag.
        return null;  // ↳ Kommt nicht vor, jede Pacht hat einen Zahltag.
    }  // ↳ Ende von NextRent

    // Ladeprüfung der Außenflächen: Flächen nur in erkundeten Gebieten mit Angebot, Kauf in fester Folge zum Preis der Folge,
    // Wege nur zu selbst bewirtschafteten Flächen, Gänge, Pacht und Vorräte in ihren Grenzen, nie mehr Ertrag, als die
    // Hofchronik zählt, und Summen, die zu den Flächen passen. Ein Gang zur Fläche braucht seine Fläche.
    internal bool ValidOutfields(){  // ↳ Aufruf aus SnapshotRules.
        var job=Player.Jobs.FirstOrDefault();bool going=job!=null&&job.Tool==Outskirts.Tool&&Outfields.FromKey(job.K)!=null;  // ↳ Läuft ein Gang zur Fläche?
        if(S.Outfields is not {} b)return !going;  // ↳ Kein Gang ohne Buch.
        var f=F;var explored=S.Survey?.Explored;  // ↳ Hof und erkundete Gebiete.
        if(b.Since<1||b.Since>f.Day||b.Plots.Count is <1 or >Outfields.Most||!Euro.Valid(b.Paid)||!Euro.Valid(b.Rent)||!Euro.Valid(b.Hay)||b.Rent<0||b.Hay<0)return false;  // ↳ Tag, Zahl und Summen.
        decimal paid=0,rent=0,hay=0;var yields=new Dictionary<string,int>();  // ↳ Summen über die Flächen.
        var plots=b.Plots.OrderBy(p=>p.Value.Order).ToArray();  // ↳ In der Folge des Kaufs.
        for(int i=0;i<plots.Length;i++){  // ↳ Jede Fläche.
            var (key,p)=plots[i];  // ↳ Schlüssel und Eintrag.
            if(p==null||Tract.Parse(key) is not {} t||t.Id!=key||OutfieldIn(t) is not {} h||explored?.TryGetValue(key,out int seen)!=true||seen>p.Bought)return false;  // ↳ Erkundetes Gebiet mit Angebot, vor dem Kauf erkundet.
            if(p.Order!=i||p.Bought<b.Since||p.Bought>f.Day||i>0&&p.Bought<plots[i-1].Value.Bought||p.Price!=Outfields.PriceFor(h.Base,i))return false;  // ↳ Folge, Tag und Preis der Folge.
            if(p.Path!=0&&(h.Use.Leased||h.Lay.Key=="weg"||p.Path<p.Bought||p.Path>f.Day))return false;  // ↳ Weg nur zur selbst bewirtschafteten Fläche nach dem Kauf.
            if(p.Taken==null||p.Yield==null||p.Term<0||p.Term>WildTerm||p.Trips<0||p.Rents<0||p.HaySold<0)return false;  // ↳ Zähler vorhanden und nicht negativ.
            if(h.Use.Leased?p.Trips!=0||p.Last!=0||p.Taken.Count!=0||p.Yield.Count!=0||p.HaySold!=0||p.Rents>f.Day-p.Bought:  // ↳ Verpachtet: keine Gänge, höchstens eine Pacht je Tag nach dem Kauf.
                p.Rents!=0||(p.Trips==0?p.Last!=0:p.Last<p.Bought||p.Last>f.Day||p.Trips>p.Last-p.Bought+1))return false;  // ↳ Selbst bewirtschaftet: keine Pacht, ein Gang je Tag.
            foreach(var (k,n) in p.Taken)if(n<1||n>OutfieldStock(h,k,p.Term%4))return false;  // ↳ Höchstens der Vorrat der Jahreszeit.
            foreach(var (k,n) in p.Yield){  // ↳ Seit dem Kauf heimgebracht.
                if(n<1||k!=Outfields.Hay&&!Enumerable.Range(0,4).Any(s=>OutfieldStock(h,k,s)>0))return false;  // ↳ Nur Waren dieser Fläche.
                if(k==Outfields.Hay){if(p.HaySold>n||n>p.Trips*HayCut(h,0))return false;}  // ↳ Höchstens ein voller Schnitt je Gang.
                else yields[k]=yields.GetValueOrDefault(k)+n;  // ↳ Für den Abgleich mit der Hofchronik.
            }  // ↳ Ende des Ertrags
            if(p.HaySold>0&&!p.Yield.ContainsKey(Outfields.Hay))return false;  // ↳ Verkauftes Heu stammt aus einem Schnitt.
            paid+=p.Price+(p.Path>0?Outfields.PathPrice(t):0);rent+=p.Rents*Outfields.RentOf(h);hay+=p.HaySold*Outfields.HayRate;  // ↳ Summen aus den Flächen.
        }  // ↳ Ende der Flächen
        if(paid!=b.Paid||rent!=b.Rent||hay!=b.Hay)return false;  // ↳ Summen stimmen auf den Cent.
        foreach(var (k,n) in yields)  // ↳ Je Ware zusammen mit Gebieten und Umland.
            if(n+(Outskirts.IsGood(k)?(S.Survey?.Found.GetValueOrDefault(k)??0)+(S.Outskirts?.Found.GetValueOrDefault(k)??0):0)>f.Collection.GetValueOrDefault(k))return false;  // ↳ Nie mehr, als die Hofchronik zählt.
        return !going||ValidOutfieldOrder(job!);  // ↳ Ein laufender Gang braucht seine Fläche.
    }  // ↳ Ende von ValidOutfields
}  // ↳ Ende von Valley
