using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-014.06 · Baugebühr für weitere Gewächshäuser und Geräteschuppen. Das erste Haus jeder Art kostet den Grundpreis.
// Jedes vorhandene Haus derselben Art samt abgesteckter Baustelle erhöht die Gebühr um die Hälfte des Grundpreises.
// Direktbau und Eigenbau zahlen dieselbe Gebühr, der Eigenbau beim Abstecken. Versetzen, Erweiterungsmodule und Rückkauf
// bleiben ohne Gebühr, andere Bauten ebenso. Die Gebühr gehört zum Anschaffungswert des Hauses im Anlagenbuch.
public static class BuildFeeTests  // ↳ Bündelt die Proben zur Baugebühr.
{  // ↳ Beginn von BuildFeeTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Baugebühr · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Erster freier Platz für eine Anlage in wachsenden Ringen um den Hof, gebaut mit dem übergebenen Befehl.
    static Cell Spot(Valley v,string kind,Func<Cell,Result> place){  // ↳ Liefert den Platz, an dem der Befehl angenommen wurde.
        for(int r=2;r<14;r++)for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++)  // ↳ Prüft nur den Rand jedes Rings.
            if((Math.Abs(x)==r||Math.Abs(z)==r)&&v.CheckSite(new Site(0,kind,new(x,z),0,0)).Ok&&place(new(x,z)).Ok)return new(x,z);  // ↳ Der erste angenommene Platz genügt.
        throw new InvalidOperationException("Baugebühr · kein Platz für "+kind);  // ↳ Ohne Platz ist die Probe nicht aussagekräftig.
    }  // ↳ Ende von Spot
    static decimal Asset(Valley v,int site)=>v.Books.Assets.Where(a=>a.Site==site&&a.Kind=="bau").Sum(a=>a.Cost);  // ↳ Anschaffungswert eines Hauses im Anlagenbuch.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        Rules();  // ↳ Rechenweg ohne Hof.
        var (glass,self,shed)=Farm();  // ↳ Gewöhnliches Bauen mit Direktbau, Eigenbau, Versetzen, Erweitern, Rückkauf und Laden.
        Console.WriteLine($"OK BAUGEBÜHR · {Valley.BuildStep*100:0} % des Grundpreises je vorhandenem Haus, Gewächshäuser {glass}, "+  // ↳ Nennt die geprüften Preise.
            $"Eigenbau beim Abstecken {self}, Schuppen {shed}, Versetzen, Erweiterung, Rückkauf und andere Bauten ohne Gebühr, Anlagenbuch und Laden");  // ↳ Fasst die Gegenproben zusammen.
    }  // ↳ Ende von Run

    static void Rules()  // ↳ Prüft die Gebühr ohne Hof.
    {  // ↳ Beginn von Rules
        Check(Valley.Fee("glass",0)==0&&Valley.Fee("glass",1)==69&&Valley.Fee("glass",3)==207,"Gewächshaus 0, 69 und 207 €");  // ↳ Hälfte des Grundpreises je vorhandenem Haus.
        Check(Valley.Fee("shed",1)==42.50m&&Valley.Fee("shed",2)==85,"Schuppen 42,50 und 85 €");  // ↳ Gilt für ein Modul als Grundpreis.
        foreach(var kind in Spec.Buildable.Where(k=>!Valley.FeeKinds.Contains(k)))Check(Valley.Fee(kind,5)==0,"keine Gebühr für "+kind);  // ↳ Hofstand, Stall, Küche und Teich bleiben unverändert.
        Check(Valley.FeeKinds.All(k=>Spec.Buildable.Contains(k)&&Valley.HasAssembly(k)),"Gebühr nur für baubare Häuser mit Eigenbau");  // ↳ Beide Bauwege müssen die Gebühr kennen.
    }  // ↳ Ende von Rules

    static (string Glass,string Self,string Shed) Farm()  // ↳ Spielt Bau, Abstecken und Rückkauf auf einem Hof.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=3000;  // ↳ Genug Geld für alle Proben, die Preise kommen aus dem Kern.
        Check(v.SameKind("glass")==0&&v.SameKind("shed")==0,"Start ohne Gewächshaus und Schuppen");  // ↳ Der neue Hof beginnt ohne beide Arten.
        Check(v.NextPrice("glass")==138&&v.FeeNote(new Site(0,"glass",new(0,0),0,0))=="","erstes Gewächshaus zum Grundpreis");  // ↳ Ohne Gebühr bleibt auch die Anzeige.
        // Erstes und zweites Gewächshaus im Direktbau.
        decimal before=v.F.Money;  // ↳ Kasse vor dem ersten Haus.
        var first=Spot(v,"glass",c=>v.Build("glass",c));int one=v.At(first)!.Id;  // ↳ Baut das erste Haus.
        Check(before-v.F.Money==138&&Asset(v,one)==138,"erstes Gewächshaus 138 € im Anlagenbuch");  // ↳ Grundpreis ohne Gebühr.
        var design=new Site(0,"glass",new(0,0),0,0);  // ↳ Unverbindlicher Entwurf für die Preisanzeige.
        Check(v.BuildCost(design,0)==207&&v.NextPrice("glass")==207&&v.SelfBuildPrice(design)==Valley.MaterialPrice(design)+69,"zweites Haus im Bauplan");  // ↳ Auftrag und Eigenbau nennen dieselbe Gebühr.
        Check(v.FeeNote(design)=="Baugebühr 69,00 € · 50 % des Grundpreises für jedes vorhandene Gewächshaus.","Erklärung im Bauplan");  // ↳ Genaue Zeile wie im Bauplan.
        decimal expense=v.F.Log.Expense.GetValueOrDefault("Hofausbau");before=v.F.Money;  // ↳ Hofausbau und Kasse vor dem zweiten Haus.
        var second=Spot(v,"glass",c=>v.Build("glass",c));int two=v.At(second)!.Id;  // ↳ Baut das zweite Haus.
        Check(before-v.F.Money==207&&v.F.Log.Expense["Hofausbau"]==expense+207&&Asset(v,two)==207,"zweites Haus mit Gebühr einmal gebucht");  // ↳ Die Gebühr gehört zum Anschaffungswert.
        // Versetzen kostet nichts, das versetzte Haus zählt sich nicht selbst.
        var moved=v.By(two)!;  // ↳ Das zweite Haus wird versetzt.
        Check(v.BuildCost(moved,two)==0,"Versetzen ohne Gebühr");  // ↳ Gleiches Haus, gleiche Modulzahl.
        // Drittes Haus im Eigenbau: Gebühr beim Abstecken, die Baustelle zählt mit.
        before=v.F.Money;  // ↳ Kasse vor dem Abstecken.
        var third=Spot(v,"glass",c=>v.Stake(new Site(0,"glass",c,0,0)));var yard=v.S.Sites.Single(b=>b.Kind=="yard");  // ↳ Steckt das dritte Haus ab.
        Check(before-v.F.Money==138&&Asset(v,yard.Id)==138&&v.SameKind("glass")==3,"Eigenbau zahlt 138 € beim Abstecken");  // ↳ Zwei vorhandene Häuser verdoppeln die Hälfte.
        var plan=v.ConstructionPlan(yard);  // ↳ Bauvergleich an der Baustelle.
        Check(plan.Fee==138&&plan.Turnkey==276&&plan.Saving==138-plan.Materials&&v.SelfBuildPrice(yard)==plan.Materials+138,"Bauvergleich mit gleicher Gebühr");  // ↳ Der Vorteil bleibt Grundpreis minus Material.
        Check(v.NextPrice("glass")==138+207,"viertes Haus zählt die Baustelle mit");  // ↳ Drei Häuser einschließlich Baustelle.
        v=Reload(v);  // ↳ Gebühr, Baustelle und Anlagenbuch überstehen Speichern und Laden.
        Check(v.NextPrice("glass")==345&&Asset(v,yard.Id)==138&&Asset(v,two)==207,"Preise nach dem Laden");  // ↳ Die Gebühr folgt allein dem Bestand.
        // Eine verworfene Baustelle erstattet nichts, das nächste Haus wird wieder günstiger.
        before=v.F.Money;  // ↳ Kasse vor dem Abbau der Baustelle.
        Yes(v.Dismantle(yard.Id));  // ↳ Noch ohne Material darf die Baustelle weg.
        Check(v.F.Money==before&&v.NextPrice("glass")==276,"keine Erstattung, Gebühr wieder für zwei Häuser");  // ↳ Wie beim Abbau eines fertigen Hauses.
        // Ohne Geld für die Gebühr entsteht keine Baustelle.
        v.F.Money=137.99m;int sites=v.S.Sites.Count;  // ↳ Ein Cent unter der Gebühr.
        var refused=v.Stake(new Site(0,"glass",third,0,0));  // ↳ Derselbe freie Platz.
        Check(!refused.Ok&&refused.Message=="Für die Baugebühr fehlen 0,01 €."&&v.S.Sites.Count==sites&&v.F.Money==137.99m,"Abstecken ohne Geld abgewiesen");  // ↳ Nichts gebucht, nichts abgesteckt.
        v.F.Money=3000;  // ↳ Wieder genug Geld für die Schuppen.
        // Rückkauf eines Hauses mit Gebühr bringt nur den Anteil am Grundpreis.
        var offer=v.Buyback(two);  // ↳ Das Dorf bietet für die Bauteile.
        Check(offer.Ok&&offer.Price==Valley.RecoveryPrice("glass",138)&&offer.Price<207,"Rückkauf ohne Gebühr");  // ↳ Die Gebühr bleibt verloren.
        // Schuppen: Gebühr je Gebäude, Erweiterungsmodule zum Modulpreis.
        before=v.F.Money;  // ↳ Kasse vor dem ersten Schuppen.
        var shedOne=Spot(v,"shed",c=>v.Build("shed",c));  // ↳ Erster Schuppen mit einem Modul.
        Check(before-v.F.Money==85,"erster Schuppen 85 €");  // ↳ Grundpreis.
        before=v.F.Money;  // ↳ Kasse vor dem zweiten Schuppen.
        var shedTwo=Spot(v,"shed",c=>v.Build("shed",c,extension:1));int big=v.At(shedTwo)!.Id;  // ↳ Zweiter Schuppen mit zwei Modulen.
        Check(before-v.F.Money==170+42.50m&&Asset(v,big)==212.50m,"zweiter Schuppen mit zwei Modulen und einer Gebühr");  // ↳ Die Gebühr gilt je Gebäude, nicht je Modul.
        var wider=v.By(big)! with{Extension=2};  // ↳ Ein drittes Modul am zweiten Schuppen.
        Check(v.BuildCost(wider,big)==85,"Erweiterung ohne Gebühr");  // ↳ Nur der Modulpreis.
        before=v.F.Money;  // ↳ Kasse vor einem Hofstand.
        Spot(v,"stand",c=>v.Build("stand",c));Spot(v,"stand",c=>v.Build("stand",c));  // ↳ Zwei Hofstände.
        Check(before-v.F.Money==2*68,"andere Bauten ohne Gebühr");  // ↳ Nur Gewächshaus und Schuppen sind gestaffelt.
        v=Reload(v);  // ↳ Der ganze Hof lädt wieder.
        Check(v.NextPrice("shed")==85+85&&v.NextPrice("glass")==276,"Preise nach dem zweiten Laden");  // ↳ Zwei Schuppen, zwei Häuser.
        return ("138 €, 207 € und als viertes 345 €","138 €","85 € und mit zwei Modulen 212,50 €");  // ↳ Text für die Ergebniszeile.
    }  // ↳ Ende von Farm
}  // ↳ Ende von BuildFeeTests
