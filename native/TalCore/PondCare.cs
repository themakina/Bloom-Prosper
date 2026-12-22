using System.Text.Json.Serialization;  // ↳ Neue Felder entfallen im Spielstand, solange sie leer sind. Ältere Stände bleiben lesbar.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Teichpflege an eigenen Teichen (BP-047.06, 047.09, 047.10 und 047.11). Der Dorfsee bleibt wie bisher.
// Das Wasser folgt dem Tagesmittel von Tag und Nacht mit Verzögerung. Die Wassertemperatur bestimmt die
// Fresslust der Fische, den Sauerstoffbedarf der Nacht und ob sich Eis bildet. Laub aus dem Wind landet
// auf dem Wasser, treibt zum Ufer unter dem Wind und sinkt nach zwei Tagen zu Schlamm ab.
public sealed record PondLeaf(int Cell,int N,int Day)  // ↳ Schwimmendes Laub: Feld im Teich, Menge in Laubeinheiten zu 10 g und Tag der Landung.
{  // ↳ Beginn von PondLeaf
    public static PondLeaf At(Tal.Cell at,int n,int day)=>new(at.Index,n,day);  // ↳ Laub auf einem Feld, etwa für Proben im Spielclient, der die Feldnummer nicht kennt.
}  // ↳ Ende von PondLeaf

// Die Rechnung einer Nacht. Das Fenster zeigt sie als Vorschau, die Nacht wendet dieselbe Rechnung an.
public readonly record struct PondNightPlan(double Water,double Day,int Low,double Hours,int Ice,double Saturation,  // ↳ Wasser, Tag und Nacht in °C, Nachtstunden und Eis am Morgen in mm.
    double Dusk,double Demand,double Without,double With,bool Air,bool Heat,int AirWh,int IceWh,decimal AirCost,decimal IceCost)  // ↳ Sauerstoff am Abend, Bedarf, Tiefstwert ohne und mit Belüftung, Gerätebedarf mit Strom und Kosten.
{  // ↳ Beginn von PondNightPlan
    public double Appetite=>PondCare.Appetite(Water);  // ↳ Fresslust bei der heutigen Wassertemperatur.
}  // ↳ Ende von PondNightPlan

public static class PondCare  // ↳ Bündelt die Kennwerte der Teichpflege an einer Stelle.
{  // ↳ Beginn von PondCare
    public const decimal AeratorPrice=49.90m,DeicerPrice=39.90m,Portion=.80m;  // ↳ Belüfter mit Membranpumpe, beheizter Eisfreihalter und eine Futterportion.
    public const int AirWatt=30,IceWatt=100,MaxIce=200,SinkNights=2;  // ↳ Belüfter je Teichteil von 5 × 4 m, Eisfreihalter je Teich, dickstes Eis in mm, Tage bis zum Absinken.
    public const double Reach=3,Lag=.35,AirLift=3,AirAuto=4,Stress=3,Lethal=1,Exchange=2,OpenArea=.3;  // ↳ Kescherreichweite in m, Trägheit, Belüfterwirkung und Schwellen in mg/l, offene Stelle in m².
    public const string Account="Teichstrom";  // ↳ Konto des Teichstroms in Tagesbuch und Kostenstelle des Teichs.
    // Sauerstoffsättigung von Süßwasser in mg/l, Näherung nach Benson und Krause für 0 bis 35 °C.
    public static double Saturation(double t)=>14.652-.41022*t+.007991*t*t-.000077774*t*t*t;  // ↳ Kaltes Wasser löst mehr Sauerstoff als warmes.
    // Karpfen und Schleie fressen unter 6 °C kaum, ab 20 °C die volle Ration. Ein Zehntel bleibt als Mindestbedarf.
    public static double Appetite(double t)=>Math.Clamp((t-6)/14,.1,1);  // ↳ Linear zwischen 6 und 20 °C.
    // Empfohlene Gabe in Zehnteln der vollen Ration, aufgerundet auf die Fresslust.
    public static int Advice(double t)=>Math.Clamp((int)Math.Ceiling(Appetite(t)*10-1e-9),1,10);  // ↳ Bei voller Fresslust die ganze Ration.
    public static string Tenths(int value)=>$"{value/10},{Math.Abs(value%10)}";  // ↳ Zeigt Zehntelwerte mit deutschem Komma.
    public static string Kilos(int units)=>Measures.Weight(units*10L);  // ↳ Eine Laubeinheit wiegt zehn Gramm. Ruhig abgerundet wie in den Ställen, etwa 350 g statt 0,35 kg (BP-105.06).
    // Ergebnis einer Gabe: gefressen wird höchstens der Bedarf, der Rest belastet das Wasser stärker. Ufer und Fenster rechnen gleich.
    public static (bool Fed,int Waste,int Load) FeedOutcome(int ration,double appetite,int q){  // ↳ Liefert Sättigung, Reste in Zehntelportionen und Belastung in Punkten.
        int dose=q==0?10:q;  // ↳ Ältere Aufträge ohne Angabe geben die volle Ration.
        double given=ration*dose/10.0,need=ration*appetite;  // ↳ Gabe und Bedarf in Portionen.
        double eaten=Math.Min(given,need),rest=given-eaten;  // ↳ Gefressen und übrig.
        return (eaten>=.8*need-1e-9,(int)Math.Round(rest*10),(int)Math.Round(3*eaten/ration+4*rest/ration));  // ↳ Satt ab vier Fünfteln des Bedarfs, volle Ration bei voller Fresslust belastet wie bisher mit drei Punkten.
    }  // ↳ Ende von FeedOutcome
}  // ↳ Ende von PondCare

public sealed partial class Pool  // ↳ Ergänzt den Teich um Wasser, Geräte und Laub.
{  // ↳ Beginn von Pool
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Warmth,Oxygen;  // ↳ Wassertemperatur in Zehntelgrad und Sauerstoff am Morgen in Zehntel mg/l. Leer bis zur ersten Nacht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Probed,Probe;  // ↳ Tag und Ergebnis der letzten Temperaturmessung in Zehntelgrad.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Dose,Rest,FeedLoad;  // ↳ Heutige Gabe in Zehnteln der Ration, Futterreste in Zehntelportionen und Belastung in Punkten.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Ice,Opening;  // ↳ Eisdicke in mm und offene Stelle am Eisfreihalter in Prozent.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Aerator,Deicer;  // ↳ 0 ohne Gerät. Belüfter 1 aus, 2 bei Bedarf, 3 jede Nacht. Eisfreihalter 1 aus, 2 an.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int AirWh,IceWh;  // ↳ Stromverbrauch der letzten Nacht in Wattstunden.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Power;  // ↳ Bezahlter Teichstrom der letzten Nacht.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Unpowered;  // ↳ Ein benötigtes Gerät bekam letzte Nacht keinen Strom.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sludge,LeafIn,LeafOut,LeafSunk;  // ↳ Schlamm und Laubbilanz in Laubeinheiten: gelandet, abgeschöpft und abgesunken.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<PondLeaf>? Leaves;  // ↳ Schwimmendes Laub nach Feld und Landetag.
    public bool FedToday=>Fed||Dose>0;  // ↳ Ältere Stände kennen nur Fed. Seit der Dosierung zählt auch eine Gabe ohne Sättigung.
    internal int FeedStrain=>Dose>0?FeedLoad:Fed?3:0;  // ↳ Belastung der heutigen Fütterung. Ältere Gaben behalten drei Punkte.
    public int Floating=>Leaves?.Sum(l=>l.N)??0;  // ↳ Laub auf dem Wasser in Laubeinheiten.
}  // ↳ Ende von Pool

public sealed partial class Valley  // ↳ Rechnet Wasser, Sauerstoff, Eis, Strom und Laub der eigenen Teiche.
{  // ↳ Beginn von Valley
    static bool OwnPond(Site b)=>b.Kind=="pond"&&b.Owner==0;  // ↳ Nur eigene Teiche haben Pflege und Geräte.
    // Tagesmittel am Teich aus Tageswert und Nacht. Darunter bildet sich Eis, das Wasser bleibt flüssig.
    double PondMean(Site b,out double day,out int low){  // ↳ Liefert das Tagesmittel und nennt Tag und Nacht.
        day=ClimateAt(b).Temperature;  // ↳ Tageswert am Standort des Teichs.
        low=SiteNight((float)day);  // ↳ Dieselbe Nacht wie für Beete am selben Platz.
        return Math.Clamp((day+low)/2,.5,35);  // ↳ Das Wasser kühlt höchstens bis knapp über null ab und bleibt unter 35 °C.
    }  // ↳ Ende von PondMean
    public double PondWater(Pool p,Site b)=>p.Warmth is int w?w/10.0:PondMean(b,out _,out _);  // ↳ Vor der ersten Nacht gilt das heutige Tagesmittel.
    // Sauerstoffbedarf einer Nacht in mg/l: Atmung der Fische nach Dichte, Trübung und Schlamm. Über 20 °C je zehn Grad
    // gut doppelt, darunter fällt er steiler, weil Fische und Bodenleben im kalten Wasser Winterruhe halten.
    static double PondDemand(Pool p,Site b,double water,int total){  // ↳ Rechnet den Bedarf bei gegebener Fischzahl.
        double fish=2.5*total/Math.Max(1,Pool.Limit(b));  // ↳ Voller Besatz veratmet bei 20 °C 2,5 mg/l in einer Nacht.
        double murk=4.0*(100-p.Quality)/100;  // ↳ Algen und Trübung zehren nachts bis zu vier mg/l.
        double mud=p.Sludge/(400.0*Math.Max(1,b.Modules));  // ↳ 4 kg Schlamm je Teichteil zehren ein mg/l.
        return (fish+murk+mud)*Math.Pow(water<20?1.12:1.09,water-20);  // ↳ Bei 25 °C das Anderthalbfache, bei 2 °C nur ein Achtel.
    }  // ↳ Ende von PondDemand
    public PondNightPlan PondPlan(Pool p,Site b){  // ↳ Rechnet die heutige Nacht ohne Wirkung auf den Spielstand.
        double mean=PondMean(b,out double day,out int low);  // ↳ Tag und Nacht am Teich.
        double water=p.Warmth is int w?w/10.0:mean;  // ↳ Wasser von heute.
        double hours=Math.Clamp(24-ClimateAt(b).DayLength,6,18);  // ↳ Die Geräte laufen von Abend bis Morgen.
        int melt=p.Ice>0?Math.Min(p.Ice,(int)Math.Round(5*Math.Max(0,day))):0;  // ↳ Jeder Grad über null taut tagsüber 5 mm.
        int dusk=p.Ice-melt;  // ↳ Eis am Abend.
        int grow=low<0&&water<=4?2*-low:0;  // ↳ Unter null gefriert kaltes Wasser um 2 mm je Grad Nachtfrost.
        int ice=Math.Min(PondCare.MaxIce,dusk+grow);  // ↳ Eis am Morgen.
        double full=.95*PondCare.Saturation(water);  // ↳ Offenes Wasser erreicht abends fast die Sättigung.
        double before=p.Oxygen is int o?o/10.0:full;  // ↳ Ohne frühere Nacht gilt offenes Wasser.
        double open=dusk==0?full:Math.Min(full,before+PondCare.Exchange*p.Opening/100);  // ↳ Unter Eis kommt Sauerstoff nur durch die offene Stelle.
        double demand=PondDemand(p,b,water,p.Total);  // ↳ Verbrauch der Nacht.
        double without=Math.Clamp(open-demand,0,full),with=Math.Clamp(open-demand+PondCare.AirLift,0,full);  // ↳ Tiefstwert ohne und mit Belüftung.
        bool air=p.Aerator==3||p.Aerator==2&&p.Total>0&&without<PondCare.AirAuto;  // ↳ Bei Bedarf nur mit Fischen und erwartetem Mangel.
        bool heat=p.Deicer==2&&ice>0;  // ↳ Der Thermostat schaltet nur bei Eis.
        int airWh=(int)Math.Round(PondCare.AirWatt*Math.Max(1,b.Modules)*hours),iceWh=(int)Math.Round(PondCare.IceWatt*hours);  // ↳ Leistung mal Nachtstunden.
        decimal tariff=Cooler.Tariff;  // ↳ Derselbe Strompreis wie für die Kühlung.
        return new(water,day,low,hours,ice,full,open,demand,without,with,air,heat,airWh,iceWh,  // ↳ Übergibt die Rechnung der Nacht.
            Euro.Round(airWh*tariff/1000m),Euro.Round(iceWh*tariff/1000m));  // ↳ Kosten auf den Cent gerundet.
    }  // ↳ Ende von PondPlan
    // Zahlt Teichstrom nur, wenn Kasse und Tagesrahmen reichen. Sonst bleibt das Gerät aus.
    bool PondPower(Pool p,decimal cost){  // ↳ Liefert, ob das Gerät laufen darf.
        if(cost<=0)return true;  // ↳ Ohne Verbrauch fällt keine Buchung an.
        if(cost>F.Money||!Euro.Valid(F.Log.Cost+cost))return false;  // ↳ Kasse und Buchungsrahmen vor dem Verbrauch prüfen.
        Pay(PondCare.Account,cost,site:p.Id);  // ↳ Über den gemeinsamen Buchungsweg in die Kostenstelle des Teichs.
        p.Power+=cost;  // ↳ Zeigt den Betrag der Nacht im Fenster.
        return true;  // ↳ Das Gerät läuft.
    }  // ↳ Ende von PondPower
    // Eine Nacht am eigenen Teich. Liefert Sauerstoffmangel und die Zahl verendeter Fische.
    (bool Stress,int Deaths) PondNight(Pool p,Site b){  // ↳ Wendet die Rechnung der Nacht an.
        var plan=PondPlan(p,b);  // ↳ Dieselbe Rechnung wie in der Vorschau.
        if(p.Leaves!=null){  // ↳ Laub, das lange genug schwimmt oder außerhalb des Teichs liegt, sinkt ab.
            foreach(var leaf in p.Leaves)if(F.Day-leaf.Day>=PondCare.SinkNights||!b.Has(Cell.At(leaf.Cell))){p.Sludge+=leaf.N;p.LeafSunk+=leaf.N;}  // ↳ Nach zwei Tagen auf dem Wasser liegt es als Schlamm am Grund.
            p.Leaves.RemoveAll(leaf=>F.Day-leaf.Day>=PondCare.SinkNights||!b.Has(Cell.At(leaf.Cell)));  // ↳ Entfernt das abgesunkene Laub von der Oberfläche.
            if(p.Leaves.Count==0)p.Leaves=null;  // ↳ Ohne Laub entfällt die Liste im Spielstand.
        }  // ↳ Ende von Bedingung p.Leaves!=null
        p.Power=0;p.AirWh=p.IceWh=0;  // ↳ Die Anzeige gilt immer für die letzte Nacht.
        bool heat=plan.Heat&&PondPower(p,plan.IceCost);  // ↳ Der Eisfreihalter hat Vorrang, er schützt den Gasaustausch.
        bool air=plan.Air&&PondPower(p,plan.AirCost);  // ↳ Danach der Belüfter.
        if(heat)p.IceWh=plan.IceWh;  // ↳ Verbrauch nur für tatsächlich versorgte Geräte.
        if(air)p.AirWh=plan.AirWh;  // ↳ Ebenso für den Belüfter.
        p.Unpowered=plan.Heat&&!heat||plan.Air&&!air;  // ↳ Kasse oder Tagesrahmen reichten nicht.
        bool closed=p.Ice==0&&plan.Ice>0;  // ↳ Die erste Eisnacht.
        p.Ice=plan.Ice;  // ↳ Eis am Morgen.
        p.Opening=p.Ice==0?0:heat?100:Math.Max(0,p.Opening-(20+5*Math.Max(0,-plan.Low)));  // ↳ Ohne Strom friert die offene Stelle in einigen Nächten zu.
        double low=air?plan.With:plan.Without;  // ↳ Tiefstwert der Nacht.
        p.Oxygen=(int)Math.Round(low*10);  // ↳ Bleibt für die nächste Nacht unter dem Eis erhalten.
        double mean=Math.Clamp((plan.Day+plan.Low)/2,.5,35);  // ↳ Tagesmittel für das Wasser von morgen.
        double next=plan.Water+PondCare.Lag*(mean-plan.Water);  // ↳ Das Wasser holt ein gutes Drittel des Abstands auf.
        if(p.Ice>0)next=Math.Clamp(next,2,4);  // ↳ Unter Eis hält sich das Wasser zwischen 2 und 4 °C.
        p.Warmth=(int)Math.Round(Math.Clamp(next,.5,35)*10);  // ↳ In Zehntelgrad gespeichert.
        if(plan.Water>=8&&p.Sludge>0)p.Sludge-=(p.Sludge+39)/40;  // ↳ Im warmen Wasser zersetzt sich Schlamm langsam.
        bool events=F.Log.Events.Count<500;  // ↳ Das Tagesbuch bleibt begrenzt.
        if(events&&closed&&p.Total>0)F.Log.Events.Add($"Teich {b.Id}   ·   Eisdecke   ·   "+(heat?"offene Stelle am Eisfreihalter":"kein Gasaustausch"));  // ↳ Meldet die erste Eisnacht.
        if(events&&p.Unpowered)F.Log.Events.Add($"Teich {b.Id}   ·   Teichtechnik ohne Strom   ·   Kasse oder Tagesrahmen reichen nicht");  // ↳ Nennt die Ursache für ausgefallene Geräte.
        bool stress=p.Total>0&&low<PondCare.Stress;  // ↳ Unter 3 mg/l stellen die Fische Wachstum und Fortpflanzung ein.
        if(events&&stress)F.Log.Events.Add($"Teich {b.Id}   ·   Sauerstoffmangel   ·   {PondCare.Tenths(p.Oxygen.Value)} mg/l");  // ↳ Meldet den Tiefstwert.
        return (stress,stress&&low<PondCare.Lethal?1:0);  // ↳ Unter 1 mg/l verendet ein Fisch je Nacht.
    }  // ↳ Ende von PondNight
    // Ein Fisch verendet: zuerst der kleinste Jungfisch, sonst ein Alttier der größeren Gruppe.
    void LoseFish(Pool p,Site b){  // ↳ Bucht Tier und Kostenanteil aus.
        StockGroup? group=null;int index=-1;  // ↳ Noch kein Fisch gewählt.
        foreach(var spec in Fishery.Species){  // ↳ Durchsucht beide Arten.
            var g=p.Group(spec.Key);  // ↳ Gruppe der Art.
            for(int i=0;i<g.Young.Count;i++)if(group==null||g.Young[i]<group.Young[index]){group=g;index=i;}  // ↳ Wählt den Jungfisch mit dem geringsten Wachstum.
        }  // ↳ Ende von Schleife über Fishery.Species
        group??=p.Carp.Adults>=p.Tench.Adults?p.Carp:p.Tench;  // ↳ Ohne Jungfische trifft es die größere Gruppe.
        int before=p.Total;  // ↳ Bestand vor dem Verlust für den Kostenanteil.
        if(index>=0)group.Young.RemoveAt(index);  // ↳ Entfernt den Jungfisch.
        else{group.Adults--;if(group.Adults<2)group.Clock=0;}  // ↳ Ohne Paar beginnt die Fortpflanzung neu.
        group.Died++;  // ↳ Die Bestandsbilanz kennt den Abgang.
        if(Books.Centres.TryGetValue(p.Id,out var centre)){  // ↳ Der Teich hatte Kosten für Besatz, Futter oder Strom.
            var gone=new CostPool{K=centre.K};  // ↳ Sammelt den Anteil des verendeten Fischs.
            MoveCost(centre,1,before,()=>gone);  // ↳ Ein Fisch trägt seinen Anteil an den Teichkosten.
            if(centre.Parts.Count==0)Books.Centres.Remove(p.Id);  // ↳ Eine leere Kostenstelle entfällt.
            WriteOff(gone);  // ↳ Als Verlust des Erzeugnisses ausgebucht.
        }  // ↳ Ende von Bedingung Books.Centres.TryGetValue…
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Teich {b.Id}   ·   Sauerstoffmangel   ·   ein Fisch verendet");  // ↳ Hält den Verlust im Tagesbuch fest.
    }  // ↳ Ende von LoseFish
    // Laub aus dem Wind landet auf einem eigenen Teich und treibt bis zum Ufer unter dem Wind.
    internal bool LeafOnPond(int cell,int load,Wind flow){  // ↳ Liefert true, wenn ein eigener Teich das Laub aufnimmt.
        if(load<=0||At(Cell.At(cell)) is not {} b||!OwnPond(b)||PoolAt(b.Id) is not {} p)return false;  // ↳ Dorfsee und fremde Gewässer nehmen kein Laub auf.
        var grid=Climate;var at=Cell.At(cell);  // ↳ Startfeld der Drift auf dem Wasser.
        for(int step=0;step<12;step++){  // ↳ Höchstens zwölf Felder bis zum Ufer.
            var (dx,dz)=grid.Step(at.Index,flow);  // ↳ Richtung der Luft über diesem Feld.
            var next=at.Offset(dx,dz);  // ↳ Nächstes Feld in Windrichtung.
            if(dx==0&&dz==0||!next.Inside||!b.Has(next))break;  // ↳ Am Ufer bleibt das Laub liegen.
            at=next;  // ↳ Treibt weiter.
        }  // ↳ Ende von Zählschleife
        p.Leaves??=[];  // ↳ Legt die Liste beim ersten Laub an.
        int i=p.Leaves.FindIndex(l=>l.Cell==at.Index&&l.Day==F.Day);  // ↳ Laub desselben Tages am selben Feld zusammenfassen.
        if(i<0)p.Leaves.Add(new(at.Index,load,F.Day));else p.Leaves[i]=p.Leaves[i] with{N=p.Leaves[i].N+load};  // ↳ Ergänzt die Menge.
        p.LeafIn+=load;  // ↳ Laubbilanz des Teichs.
        return true;  // ↳ Das Laub ist im Teich.
    }  // ↳ Ende von LeafOnPond
    static bool InReach(Site b,int cell){  // ↳ Erreicht der Kescher vom Steg aus dieses Feld?
        var c=Cell.At(cell);var d=b.Door;  // ↳ Feld und Steg.
        double dx=c.X-d.X,dz=c.Z-d.Z;  // ↳ Abstand zwischen den Feldmitten.
        return b.Has(c)&&dx*dx+dz*dz<=PondCare.Reach*PondCare.Reach+1e-9;  // ↳ Drei Meter Stiel.
    }  // ↳ Ende von InReach
    public int ReachableLeaves(int id)=>PoolAt(id) is {} p&&By(id) is {} b&&OwnPond(b)?p.Leaves?.Where(l=>InReach(b,l.Cell)).Sum(l=>l.N)??0:0;  // ↳ Laub in Reichweite des Stegs.
    // Abgeschöpftes Laub kommt auf freie Felder am Steg und verrottet dort wie anderes Falllaub zu Humus.
    // Felder bis drei Meter um den Steg, die nächsten zuerst. Nur eigener, freier Boden ohne Bauwerk, Steg oder Zugang.
    IEnumerable<Cell> LeafSpots(Site b){  // ↳ Liefert die Ablageplätze in fester Reihenfolge.
        var door=b.Door;  // ↳ Ausgangspunkt am Steg.
        foreach(var c in from dx in Enumerable.Range(-3,7) from dz in Enumerable.Range(-3,7) orderby dx*dx+dz*dz,dx,dz select door.Offset(dx,dz))  // ↳ Die nächsten Felder zuerst.
            if(c.Inside&&c!=door&&Land(c)?.Owner==0&&At(c)==null&&!S.Sites.Any(s=>s.Entrance&&s.Door==c))yield return c;  // ↳ Nur freier eigener Boden.
    }  // ↳ Ende von LeafSpots
    // Freier Platz für Laub am Steg in Laubeinheiten. Ein Feld trägt höchstens 255 Einheiten.
    int LeafRoom(Site b)=>LeafSpots(b).Sum(c=>255-(Diary.Nature?.Land?.Litter[c.Index]??0));  // ↳ Ohne Bodenkarte ist jedes Feld leer.
    void PileLeaves(Site b,int n){  // ↳ Verteilt höchstens so viel, wie LeafRoom zulässt.
        if(n<=0)return;  // ↳ Nichts abzulegen.
        var land=LandMemory();  // ↳ Legt die Bodenkarte bei Bedarf an.
        foreach(var c in LeafSpots(b)){  // ↳ Verteilt das Laub.
            int room=Math.Min(n,255-land.Litter[c.Index]);  // ↳ Platz auf diesem Feld.
            land.Litter[c.Index]=(byte)(land.Litter[c.Index]+room);n-=room;  // ↳ Legt das Laub ab.
            if(n==0)break;  // ↳ Alles verteilt.
        }  // ↳ Ende von Schleife über LeafSpots
        GroundRevision++;  // ↳ Die Bodenansicht zeigt das abgelegte Laub.
    }  // ↳ Ende von PileLeaves
    // Fütterung nach Fresslust bei der heutigen Wassertemperatur.
    void FeedPond(Pool p,Site b,int q){  // ↳ Rechnet Sättigung, Futterreste und Belastung der Gabe.
        var (fed,rest,load)=PondCare.FeedOutcome(p.Ration,PondCare.Appetite(PondWater(p,b)),q);  // ↳ Dieselbe Rechnung wie die Vorschau im Fenster.
        p.Dose=q==0?10:q;  // ↳ Heute gefüttert.
        p.Fed=fed;  // ↳ Satte Jungfische wachsen schneller.
        p.Rest=rest;  // ↳ Futterreste in Zehntelportionen.
        p.FeedLoad=load;  // ↳ Belastung des Wassers in Punkten.
    }  // ↳ Ende von FeedPond
    // Vorschau einer Gabe nach der heutigen Messung. Ohne Messung von heute bleibt die Fresslust unbekannt.
    public (bool Fed,int Waste,int Load)? FeedForecast(int id,int q)=>PoolAt(id) is {} p&&By(id) is {} b&&OwnPond(b)&&p.Probed>0&&p.Probed==F.Day&&p.Total>0?  // ↳ Nur mit gültiger Messung von heute.
        PondCare.FeedOutcome(p.Ration,PondCare.Appetite(p.Probe/10.0),q):null;  // ↳ Das Wasser ändert sich erst in der Nacht, die Messung gilt den ganzen Tag.
    public static decimal FeedCost(Pool p,int q)=>Euro.Round(PondCare.Portion*p.Ration*(q==0?10:q)/10m);  // ↳ Preis der Gabe, auf den Cent gerundet.
    // Sperrgrund für den Kauf eines Teichgeräts oder leer. Fenster und Kauf prüfen dieselben Bedingungen.
    public string PondDeviceBlock(int id,string device){  // ↳ Liefert den Grund mit nächstem Schritt.
        if(By(id) is not {} b||!OwnPond(b)||PoolAt(id) is not {} p)return "Wähle einen eigenen Teich.";  // ↳ Nur eigene Teiche.
        bool air=device=="aerator";  // ↳ Belüfter oder Eisfreihalter.
        if(!air&&device!="deicer")return "Unbekanntes Gerät.";  // ↳ Weitere Geräte gibt es nicht.
        if((air?p.Aerator:p.Deicer)>0)return air?"Der Teich hat bereits einen Belüfter.":"Der Teich hat bereits einen Eisfreihalter.";  // ↳ Je Teich ein Gerät jeder Art.
        decimal price=air?PondCare.AeratorPrice:PondCare.DeicerPrice;  // ↳ Kaufpreis.
        if(!Euro.Valid(F.Log.Cost+price))return "Heutiger Buchungsrahmen ausgeschöpft. Kaufe morgen.";  // ↳ Tagesrahmen der Buchung.
        if(F.Money<price)return $"Es fehlen {Euro.Show(price-F.Money)}. Prüfe die Hofkasse.";  // ↳ Kasse prüfen.
        return "";  // ↳ Der Kauf ist möglich.
    }  // ↳ Ende von PondDeviceBlock
    // Kauf eines Geräts für einen eigenen Teich. Es gehört zum Teich und wird mit ihm abgebaut.
    public Result BuyPondDevice(int id,string device){  // ↳ Kauft Belüfter oder Eisfreihalter.
        string block=PondDeviceBlock(id,device);  // ↳ Dieselbe Prüfung wie im Fenster.
        if(block!="")return No(block);  // ↳ Meldet den Grund ohne Buchung.
        var p=PoolAt(id)!;bool air=device=="aerator";  // ↳ Teich und Gerät sind geprüft.
        decimal price=air?PondCare.AeratorPrice:PondCare.DeicerPrice;  // ↳ Kaufpreis.
        Pay("Ausrüstung",price,device,site:id);  // ↳ Als Gerät des Teichs aktiviert.
        if(air)p.Aerator=2;else p.Deicer=2;  // ↳ Neue Geräte laufen bei Bedarf.
        Revision++;  // ↳ Fenster und Spielstand erkennen die Änderung.
        return Yes((air?"Belüfter angeschlossen   ·   läuft bei Bedarf":"Eisfreihalter eingesetzt   ·   heizt bei Eis")+$"   ·   −{Euro.Show(price)}");  // ↳ Meldet Kauf und Betriebsart.
    }  // ↳ Ende von BuyPondDevice
    // Betriebsart eines vorhandenen Geräts. Der Strom wird erst nachts für tatsächlichen Betrieb bezahlt.
    public Result SetPondDevice(int id,string device,int mode){  // ↳ Schaltet Belüfter oder Eisfreihalter.
        if(By(id) is not {} b||!OwnPond(b)||PoolAt(id) is not {} p)return No("Wähle einen eigenen Teich.");  // ↳ Nur eigene Teiche.
        bool air=device=="aerator";  // ↳ Gewähltes Gerät.
        if(!air&&device!="deicer"||(air?p.Aerator:p.Deicer)==0)return No("Das Gerät ist nicht vorhanden.");  // ↳ Erst kaufen, dann schalten.
        if(mode<1||mode>(air?3:2))return No("Unbekannte Betriebsart.");  // ↳ Zulässige Betriebsarten.
        if(air)p.Aerator=mode;else p.Deicer=mode;  // ↳ Übernimmt die Betriebsart.
        Revision++;  // ↳ Fenster und Spielstand erkennen die Änderung.
        return Yes(air?mode switch{1=>"Belüfter aus",2=>"Belüfter läuft bei Bedarf",_=>"Belüfter läuft jede Nacht"}:mode==1?"Eisfreihalter aus":"Eisfreihalter heizt bei Eis");  // ↳ Meldet die neue Betriebsart.
    }  // ↳ Ende von SetPondDevice
    // Neue Werte eines Teichs passen zu Gerät, Bestand und Laubbilanz.
    internal static bool ValidPondCare(Pool p,Site b,int day){  // ↳ Prüft die Teichpflege beim Laden.
        bool own=OwnPond(b);  // ↳ Der Dorfsee hat keine Teichpflege.
        if(!own)return p.Warmth==null&&p.Oxygen==null&&p.Probed==0&&p.Probe==0&&p.Dose==0&&p.Rest==0&&p.FeedLoad==0&&p.Ice==0&&  // ↳ Alle neuen Werte bleiben am See leer.
            p.Opening==0&&p.Aerator==0&&p.Deicer==0&&p.AirWh==0&&p.IceWh==0&&p.Power==0&&!p.Unpowered&&p.Sludge==0&&p.Leaves==null&&  // ↳ Ebenso Geräte, Strom und Laub.
            p.LeafIn==0&&p.LeafOut==0&&p.LeafSunk==0&&p.Carp.Died==0&&p.Tench.Died==0;  // ↳ Am See verendet kein Fisch.
        int ration=Math.Max(1,(Pool.Limit(b)+7)/8);  // ↳ Größte mögliche Ration dieses Teichs.
        long floating=0;  // ↳ Summe des schwimmenden Laubs.
        if(p.Leaves!=null){  // ↳ Prüft jedes Laubfeld.
            if(p.Leaves.Count is 0 or >Cell.Count*PondCare.SinkNights)return false;  // ↳ Eine leere Liste wird nicht gespeichert.
            foreach(var l in p.Leaves){  // ↳ Jedes Laubfeld einzeln.
                if(l==null||l.N<=0||l.Day<1||l.Day>day||l.Cell<0||l.Cell>=Cell.Count)return false;  // ↳ Menge, Tag und Feld.
                floating+=l.N;  // ↳ Summiert die Menge.
            }  // ↳ Ende von Schleife über p.Leaves
            if(p.Leaves.GroupBy(l=>(l.Cell,l.Day)).Any(g=>g.Count()>1))return false;  // ↳ Je Feld und Tag ein Eintrag.
        }  // ↳ Ende von Bedingung p.Leaves!=null
        return p.Warmth is null or >=5 and <=350&&p.Oxygen is null or >=0 and <=150&&  // ↳ Wasser zwischen 0,5 und 35 °C, Sauerstoff bis 15 mg/l.
            p.Probed>=0&&p.Probed<=day&&(p.Probed==0?p.Probe==0:p.Probe is >=5 and <=350)&&  // ↳ Messung mit Tag und Wert.
            p.Dose is >=0 and <=10&&(p.Dose>0||p.Rest==0&&p.FeedLoad==0)&&p.Rest>=0&&p.Rest<=10*ration&&p.FeedLoad is >=0 and <=4&&(p.Dose==0||p.Total>0)&&  // ↳ Gabe, Reste und Belastung.
            p.Ice is >=0 and <=PondCare.MaxIce&&p.Opening is >=0 and <=100&&(p.Ice>0||p.Opening==0)&&(p.Deicer>0||p.Opening==0)&&  // ↳ Offene Stelle nur bei Eis und mit Gerät.
            p.Aerator is >=0 and <=3&&p.Deicer is >=0 and <=2&&p.AirWh>=0&&p.AirWh<=PondCare.AirWatt*Math.Max(1,b.Modules)*18&&p.IceWh>=0&&p.IceWh<=PondCare.IceWatt*18&&  // ↳ Verbrauch höchstens eine lange Nacht.
            (p.Aerator>0||p.AirWh==0)&&(p.Deicer>0||p.IceWh==0)&&p.Power>=0&&p.Power<=100&&Euro.Valid(p.Power)&&(!p.Unpowered||p.Aerator>0||p.Deicer>0)&&  // ↳ Strom nur mit Gerät.
            p.Sludge>=0&&p.Sludge<=p.LeafSunk&&p.LeafIn>=0&&p.LeafOut>=0&&p.LeafSunk>=0&&(long)p.LeafIn==(long)p.LeafOut+p.LeafSunk+floating;  // ↳ Gelandetes Laub ist abgeschöpft, abgesunken oder schwimmt noch.
    }  // ↳ Ende von ValidPondCare
}  // ↳ Ende von Valley
