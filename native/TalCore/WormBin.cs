using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
using static Bloom.Result;  // ↳ Kurzformen Yes und No für Ergebnisse
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-048.03 · Futterreste in der Wurmkiste prüfen.
// Die Wurmkiste steht neben dem Komposter und bekommt ihr Futter aus dessen Sammelbox. Die Wurmzahl bleibt gleich.
// Über Nacht verarbeiten die Würmer höchstens ihre Tagesration. Die Ration hängt von Jahreszeit und Feuchte ab.
// Bleibt mehr als eine Ration liegen, gärt das Futter und die Kiste wird nasser. Ohne Reste trocknet sie langsam ab.
// Trockenes Material aus Karton senkt die Feuchte. Vom verarbeiteten Futter bleibt ein fester Anteil als Wurmhumus.
public sealed record WormSpec(decimal Price,int Worms,int Appetite,int Residue,int Humus,int Portion);  // ↳ Preis, Besatz, Tagesration je 1000 Würmer, Gramm je Rest, Humusanteil in Prozent, Gramm je Gabe
public sealed record WormCheck(int Day,int Rest,int Wet,int Origin,string K);  // ↳ Kontrolle vor dem Nachfüllen: Tag, Reste in Gramm, Feuchte, Herkunft und Art des neuen Futters
public sealed class WormBox  // ↳ Zustand der Wurmkiste im Spielstand
{  // ↳ Beginn von WormBox
    public int Day,Worms,Fed,Eaten,Harvested,Layers;  // ↳ Besatztag, Wurmzahl, gefütterte Reste, verarbeitete Gramm, geerntete Gaben, Lagen Karton
    public int Wet=Valley.WormStart;  // ↳ Feuchte in Prozent, beim Besatz gut feucht
    public List<WormCheck> Checks=[];  // ↳ Die letzten Kontrollen vor dem Nachfüllen
    public int Rest=>Fed*Valley.Worming.Residue-Eaten;  // ↳ Unverarbeitete Reste in Gramm
    public int Humus=>(int)((long)Eaten*Valley.Worming.Humus/100)-Harvested*Valley.Worming.Portion;  // ↳ Wurmhumus in Gramm, der noch nicht geerntet ist
}  // ↳ Ende von WormBox

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Wurmkiste.
{  // ↳ Beginn von Valley
    public static WormSpec Worming=>Library.Cards["modul.wurm"].Worms!;  // ↳ Profil der Katalogkarte modul.wurm
    public const int WormStart=75,WormDry=15,WormLayerFrom=80,WormChecks=28;  // ↳ Startfeuchte, Wirkung einer Lage Karton, Feuchte ab der Karton hilft, gespeicherte Kontrollen
    public const string WormFeedJob="wurmfutter",WormLayerJob="wurmstreu",WormHarvestJob="wurmhumus";  // ↳ Schlüssel der Arbeiten an der Wurmkiste
    public WormBox? Worms=>Bin?.Worms;  // ↳ Wurmkiste des Hofs oder null
    // Tagesration in Gramm bei guter Feuchte: im Sommer anderthalbfach, im Winter halb so viel wie im Frühjahr und Herbst.
    public static int WormRation(WormBox w,int season)=>(int)((long)Worming.Appetite*w.Worms*CompostRate(season)/2000);  // ↳ Gleiche Jahreszeiten wie beim Komposter
    // Anteil der Ration, den die Würmer bei dieser Feuchte schaffen, in Prozent.
    public static int WormPace(int wet)=>wet>=90?25:wet>=86?50:wet>=60?100:wet>=50?50:25;  // ↳ Zu nass und zu trocken bremsen die Würmer.
    public static string WetWord(int wet)=>wet>=90?"zu nass":wet>=86?"sehr feucht":wet>=60?"gut feucht":wet>=50?"trocken":"zu trocken";  // ↳ Wort für die Feuchte in Fenstern und Meldungen
    public Result BuyWorms(){  // ↳ Kauft die Wurmkiste mit Besatz.
        var spec=Worming;  // ↳ Preis und Besatz aus dem Katalog
        if(Bin is not {} b)return No("Erst einen Komposter aufstellen. Die Würmer fressen aus seiner Sammelbox.");  // ↳ Futterquelle fehlt
        if(b.Worms!=null)return No("Neben dem Komposter steht bereits eine Wurmkiste.");  // ↳ Doppelkauf verhindern
        if(Busy)return No("Erst die laufende Arbeit abschließen.");  // ↳ Wie beim Aufstellen des Komposters
        if(F.Money<spec.Price||!Euro.Valid(F.Log.Cost+spec.Price))return No($"Eine Wurmkiste kostet {Euro.Show(spec.Price)}.");  // ↳ Kasse prüfen
        Pay("Ausrüstung",spec.Price,"worms");  // ↳ Bucht die Kiste über den gemeinsamen Buchungsweg ins Anlagenbuch.
        b.Worms=new(){Day=F.Day,Worms=spec.Worms};Revision++;  // ↳ Besetzt die Kiste mit der Wurmzahl aus dem Katalog.
        return Yes($"Wurmkiste mit {spec.Worms} Kompostwürmern neben dem Komposter   ·   −"+Euro.Show(spec.Price));  // ↳ Bestätigt den Kauf
    }  // ↳ Ende von BuyWorms
    // Grund, warum die Arbeit an der Wurmkiste nicht möglich ist, sonst null.
    public string? WormBlock(CompostBin b,string job)=>b.Worms is not {} w?"Am Komposter steht keine Wurmkiste.":job switch{  // ↳ Ohne Kiste keine Arbeit
        WormFeedJob=>b.Waiting<1?"In der Sammelbox liegen keine Pflanzenreste.":null,  // ↳ Futter kommt aus der Sammelbox.
        WormLayerJob=>w.Wet<WormLayerFrom?$"Die Kiste ist {WetWord(w.Wet)}. Karton erst ab {WormLayerFrom} % Feuchte einschichten.":null,  // ↳ Trockenes Material nur bei nassem Inhalt
        WormHarvestJob=>w.Humus<Worming.Portion?$"Für eine Gabe fehlen noch {Kg(Worming.Portion-w.Humus)} Wurmhumus.":null,  // ↳ Nur ganze Gaben ernten
        _=>"Unbekannte Arbeit an der Wurmkiste."};  // ↳ Andere Schlüssel abweisen
    internal bool ValidWormWork(CompostBin b,TaskOrder j)=>  // ↳ Prüft Auftrag und Werkzeug beim Laden und vor der Ausführung.
        (j.K is WormFeedJob or WormLayerJob&&j.Tool=="blend"||j.K==WormHarvestJob&&j.Tool=="sift")&&WormBlock(b,j.K)==null;  // ↳ Füttern und Einschichten wie Ansetzen, Ernten wie Sieben
    public Result WormWork(string job){  // ↳ Plant eine Arbeit an der Wurmkiste.
        if(Bin is not {} bin)return No("Am Haus fehlt ein Komposter.");  // ↳ Die Kiste steht am Komposter.
        if(Player.Jobs.Count>0||Player.Next!=null||Resting)return No("Beende zuerst deine Arbeit.");  // ↳ Wie bei den Arbeiten am Komposter
        if(WormBlock(bin,job) is {} reason)return No(reason);  // ↳ Nennt den konkreten Grund
        Player.Jobs.Add(new(job==WormHarvestJob?"sift":"blend",BinGoal(),bin.Id,job));Revision++;  // ↳ Arbeitet am selben Platz wie beim Mischen und Sieben.
        return Yes(job switch{WormFeedJob=>"Wurmkiste kontrollieren und einen Rest nachfüllen.",WormLayerJob=>"Trockenen Karton in die Wurmkiste schichten.",_=>"Wurmhumus aus der Kiste sieben."});  // ↳ Bestätigt den Auftrag
    }  // ↳ Ende von WormWork
    Result WorkWorms(CompostBin b,TaskOrder job){  // ↳ Führt die Arbeit an der Wurmkiste aus.
        var w=b.Worms!;var spec=Worming;  // ↳ Die Prüfung im Aufrufer stellt die Kiste sicher.
        switch(job.K){  // ↳ Wählt die Arbeit
            case WormFeedJob:{  // ↳ Kontrolle vor dem Nachfüllen und ein Rest aus der Sammelbox
                var first=b.Queue[0];  // ↳ Ältester Rest zuerst, wie beim Mischen
                w.Checks.Add(new(F.Day,w.Rest,w.Wet,first.Origin,first.K));  // ↳ Hält fest, was vor dem Nachfüllen in der Kiste lag.
                if(w.Checks.Count>WormChecks)w.Checks.RemoveAt(0);  // ↳ Behält nur die letzten Kontrollen
                if(first.N==1)b.Queue.RemoveAt(0);else b.Queue[0]=first with{N=first.N-1};  // ↳ Nimmt genau einen Rest aus der Box.
                w.Fed++;  // ↳ Der Rest liegt jetzt als Futter in der Kiste.
                var seen=w.Checks[^1];  // ↳ Ergebnis der Kontrolle für die Meldung
                return Yes($"Kontrolle   ·   {Kg(seen.Rest)} Reste, {seen.Wet} % Feuchte ({WetWord(seen.Wet)})   ·   {Kg(spec.Residue)} {ProductName(first.K)} nachgefüllt");  // ↳ Meldet Kontrolle und Futter
            }  // ↳ Ende des Fütterns
            case WormLayerJob:  // ↳ Trockenes Material einschichten
                w.Wet=Math.Max(30,w.Wet-WormDry);w.Layers++;  // ↳ Karton bindet Wasser, die Kiste wird trockener.
                return Yes($"Karton eingeschichtet   ·   Feuchte jetzt {w.Wet} % ({WetWord(w.Wet)})");  // ↳ Meldet die neue Feuchte
            default:{  // ↳ Wurmhumus ernten
                int n=w.Humus/spec.Portion;  // ↳ Nur ganze Gaben
                if(F.Items["compost"]>100_000_000-n)return No("Kompostlager voll.");  // ↳ Gleiche Obergrenze wie beim Sieben
                F.Items["compost"]+=n;w.Harvested+=n;  // ↳ Wurmhumus kommt in denselben Vorrat wie Reifkompost.
                return Yes($"{n} {(n==1?"Gabe":"Gaben")} Wurmhumus im Kompostvorrat"+(w.Humus>0?$"   ·   {Kg(w.Humus)} bleiben in der Kiste":""));  // ↳ Meldet Gaben und Rest
            }  // ↳ Ende der Ernte
        }  // ↳ Ende der Auswahl
    }  // ↳ Ende von WorkWorms
    // Eine Nacht in der Wurmkiste. Die Reihenfolge ist fest: erst fressen, dann ändert sich die Feuchte.
    void WormNight(CompostBin bin,int season){  // ↳ Wird in Ripen einmal je Mitternacht aufgerufen.
        if(bin.Worms is not {} w)return;  // ↳ Ohne Kiste nichts zu tun
        int ration=WormRation(w,season);  // ↳ Tagesration bei guter Feuchte
        w.Eaten+=Math.Min(w.Rest,ration*WormPace(w.Wet)/100);  // ↳ Die Würmer schaffen höchstens den Anteil, den die Feuchte erlaubt.
        int rest=w.Rest;  // ↳ Was nach der Nacht noch liegt
        w.Wet=Math.Clamp(w.Wet+(rest>ration?5:rest==0?-3:-1),30,98);  // ↳ Liegengebliebenes Futter gärt und nässt, eine leere Kiste trocknet.
    }  // ↳ Ende von WormNight
    // Prüft beim Laden Besatz, Futterbilanz, Humus, Feuchte und die Kontrollen.
    static bool ValidWorms(State s,CompostBin b,WormBox w){  // ↳ Teil von ValidBin
        var spec=Worming;int day=s.Farm.Day;  // ↳ Katalogprofil und heutiger Tag
        if(w.Day<b.Day||w.Day>day||w.Worms!=spec.Worms||w.Fed<0||w.Eaten<0||w.Harvested<0||w.Layers<0||  // ↳ Besatz und Zähler
            (long)w.Fed*spec.Residue>int.MaxValue||w.Rest<0||w.Humus<0||w.Wet is <30 or >98)return false;  // ↳ Nicht mehr gefressen als gefüttert, nicht mehr geerntet als entstanden
        if(w.Checks.Count>WormChecks||w.Checks.Count>w.Fed)return false;  // ↳ Höchstens eine Kontrolle je Nachfüllen
        int last=w.Day;  // ↳ Kontrollen in zeitlicher Reihenfolge
        foreach(var c in w.Checks){  // ↳ Prüft jede gespeicherte Kontrolle
            if(c.Day<last||c.Day>day||c.Rest<0||c.Wet is <30 or >98||c.Origin<=0||c.Origin>=s.Farm.Next||!Vegetable(c.K))return false;  // ↳ Tag, Messwerte und Herkunft
            last=c.Day;  // ↳ Nächste Kontrolle nicht früher
        }  // ↳ Ende der Kontrollen
        return true;  // ↳ Die Kiste ist stimmig.
    }  // ↳ Ende von ValidWorms
}  // ↳ Ende von Valley
