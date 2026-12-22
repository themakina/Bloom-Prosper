using Godot;  // ↳ Bindet die Prüfausgabe ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Spielprobe der Baugebühr (BP-014.06, Kernregel in TalCore/BuildFees.cs). Über den Bauplan entstehen drei Gewächshäuser:
// das erste im Auftrag zum Grundpreis, das zweite im Eigenbau mit der Gebühr beim Abstecken, das dritte im Auftrag mit
// der Gebühr für zwei vorhandene Häuser einschließlich der Baustelle. Bauplan, Schaltflächen und Bauvergleich nennen
// dieselbe Gebühr. Fehlt Geld für die Gebühr, sperrt der Bauplan den Eigenbau mit dem genauen Fehlbetrag.
public partial class Main  // ↳ Erweitert die laufende Spielprobe um die Baugebühr.
{  // ↳ Beginn der Probe.
    IEnumerable<int> BuildFeeChecks(){  // ↳ Spielt drei Gewächshäuser über die sichtbaren Bedienelemente.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der Testhof beginnt ohne Gewächshaus und ohne Schuppen.
        Must(Ui.FeeNoteMisfit()=="","Text der Baugebühr passt nicht · "+Ui.FeeNoteMisfit());  // ↳ Auch vierstellige Beträge passen in Bauplan und Bauvergleich.
        Must(V.SameKind("glass")==0&&V.NextPrice("glass")==Spec.All["glass"].Price,"Erstes Gewächshaus zum Grundpreis");  // ↳ Ausgangslage ohne Gebühr.
        V.F.Money=1000;  // ↳ Genug Geld für alle drei Häuser, die Preise kommen aus dem Kern.
        decimal Asset(int site)=>V.AssetRegister().Where(a=>a.Site==site&&a.Kind=="bau").Sum(a=>a.Cost);  // ↳ Anschaffungswert eines Hauses im Anlagenbuch, wie es das Hofbuch zeigt.
        // Öffnet nach Speichern und Laden den Bauplan für Gewächshäuser, noch ohne Platz.
        IEnumerable<int> OpenPlan(){  // ↳ Gemeinsamer Anfang für alle drei Häuser.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Leere Oberfläche und geprüfter Spielstand.
            Hit("Bauen");yield return 0;Hit("Gewächshaus");yield return 0;  // ↳ Baumenü und Bauart wie ein Spieler wählen.
        }  // ↳ Ende von OpenPlan
        // Sucht einen freien Platz in wachsenden Ringen und klickt ihn mit der Maus an.
        IEnumerable<int> Spot(){  // ↳ Gemeinsame Platzwahl.
            Cell? spot=null;  // ↳ Noch kein Platz gefunden.
            for(int r=2;r<14&&spot==null;r++)for(int x=-r;x<=r&&spot==null;x++)for(int z=-r;z<=r&&spot==null;z++)  // ↳ Prüft nur den Rand jedes Rings.
                if((Math.Abs(x)==r||Math.Abs(z)==r)&&SiteCheck(Proposed(new(x,z))).Ok)spot=new(x,z);  // ↳ Dieselbe Prüfung wie Vorschau und Schaltflächen.
            Must(spot!=null,"Freier Platz für ein Gewächshaus");  // ↳ Ohne Platz wäre die Probe nicht aussagekräftig.
            World.Focus(WorldView.Grid(spot!.Value),23);World.Pitch=1.15f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Ansicht auf den Platz aus.
            Plot(spot.Value.X,spot.Value.Z);yield return 0;yield return 0;  // ↳ Klickt den Platz an, der Bauplan zeichnet die Schaltflächen neu.
            Must(Anchor==spot&&Plan=="glass","Platz gewählt");  // ↳ Der Entwurf liegt auf dem gesuchten Platz.
        }  // ↳ Ende von Spot
        // Erstes Haus im Auftrag zum Grundpreis.
        foreach(var f in OpenPlan())yield return f;foreach(var f in Spot())yield return f;  // ↳ Wählt den ersten Platz.
        Must(!Ui.TipFor("Platzieren").Contains("Baugebühr")&&!Ui.Locked("Eigenbau"),"Erstes Haus ohne Gebühr im Bauplan");  // ↳ Ohne vorhandenes Haus bleibt die Anzeige wie bisher.
        Hit("Platzieren");yield return 0;  // ↳ Bestellt das erste Haus im Auftrag.
        var one=V.S.Sites.Single(b=>b.Kind=="glass");  // ↳ Das gebaute Haus.
        Must(V.F.Money==1000-138&&Asset(one.Id)==138,"Erstes Gewächshaus 138 €");  // ↳ Grundpreis im Anlagenbuch.
        // Zweites Haus: Bauplan und Bauvergleich nennen die Gebühr vor der Platzwahl.
        foreach(var f in OpenPlan())yield return f;  // ↳ Öffnet den Bauplan ohne Platz.
        string note=Valley.FeeText("glass",69);  // ↳ Erwarteter Satz für ein vorhandenes Haus.
        Must(V.FeeNote(Proposed(new(0,0)))==note&&Ui.BlockReason("Platzieren")==note&&Ui.BlockReason("Eigenbau")=="Wähle zuerst einen Standort.",  // ↳ Hinweis über den Schaltflächen und Sperrgrund des Auftrags.
            "Bauplan nennt die Baugebühr · "+Ui.BlockReason("Platzieren"));  // ↳ Zeigt den tatsächlichen Satz bei Abweichung.
        Hit("Bauvergleich");yield return 0;  // ↳ Öffnet den Vergleich vor der Platzwahl.
        var page=Ui.ReviewPage!;  // ↳ Die Zahlen des Vergleichs.
        Must(page.Plan is {Fee:69,Turnkey:207}&&page.Plan.Saving==138-page.Plan.Materials&&  // ↳ Auftrag und Eigenbau tragen dieselbe Gebühr.
            (page.Advice.Contains("gegen die Baugebühr")||page.Supply.Any(s=>s.Buy>s.Shelf)),  // ↳ Nur ein leeres Marktregal hat beim Rat Vorrang.
            "Bauvergleich mit Baugebühr · "+page.Advice);  // ↳ Zeigt den Rat bei Abweichung.
        Hit("Bauvergleich schließen");yield return 0;  // ↳ Zurück zum Grundriss.
        foreach(var f in Spot())yield return f;  // ↳ Wählt den zweiten Platz.
        // Ohne Geld für die Gebühr sperrt der Bauplan den Eigenbau mit dem Fehlbetrag, ohne etwas abzustecken.
        V.F.Money=68.99m;yield return 0;yield return 0;  // ↳ Ein Cent unter der Gebühr.
        Must(Ui.Locked("Eigenbau")&&Ui.BlockReason("Eigenbau")=="Für die Baugebühr fehlen 0,01 €."&&Ui.Locked("Platzieren")&&  // ↳ Beide Bauwege gesperrt, der Eigenbau mit dem Cent.
            V.S.Sites.All(b=>b.Kind!="yard"),"Eigenbau wartet auf die Gebühr · "+Ui.BlockReason("Eigenbau"));  // ↳ Nichts abgesteckt.
        V.F.Money=1000-138;yield return 0;yield return 0;  // ↳ Wieder der Stand nach dem ersten Haus.
        Must(!Ui.Locked("Eigenbau"),"Eigenbau wieder frei");  // ↳ Mit Geld ist der Eigenbau möglich.
        Hit("Eigenbau");yield return 0;  // ↳ Steckt das zweite Haus ab.
        var yard=V.S.Sites.Single(b=>b.Kind=="yard");  // ↳ Die neue Baustelle.
        Must(yard.BuildAs=="glass"&&V.F.Money==1000-138-69&&Asset(yard.Id)==69&&V.SameKind("glass")==2,"Eigenbau zahlt 69 € beim Abstecken");  // ↳ Gebühr als Anschaffung der Baustelle.
        // Der Vergleich an der Baustelle verlangt die bezahlte Gebühr nicht noch einmal.
        Hit("Bauvergleich");yield return 0;  // ↳ Öffnet den Vergleich am Inspektor der Baustelle.
        Must(Ui.ReviewPage is {Plan.Fee:69} site&&site.Plan.Turnkey==207&&!site.Advice.StartsWith("Zum Einkauf fehlen"),"Bauvergleich an der Baustelle · "+Ui.ReviewPage?.Advice);  // ↳ Die Baustelle zählt sich nicht selbst, die Gebühr ist bezahlt.
        Hit("Bauvergleich schließen");yield return 0;  // ↳ Zurück zur Baustelle.
        // Drittes Haus im Auftrag: Die Baustelle zählt mit.
        foreach(var f in OpenPlan())yield return f;  // ↳ Öffnet den Bauplan für das dritte Haus.
        Must(Ui.BlockReason("Platzieren")==Valley.FeeText("glass",138),"Baustelle zählt für die Gebühr mit · "+Ui.BlockReason("Platzieren"));  // ↳ Zwei vorhandene Häuser, eines davon im Bau.
        foreach(var f in Spot())yield return f;  // ↳ Wählt den dritten Platz.
        Must(!Ui.Locked("Platzieren"),"Auftrag nach der Platzwahl frei");  // ↳ Genug Geld für Grundpreis und Gebühr.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Auftrag.
        Must(V.BuildCost(Proposed(Anchor!.Value),0)==276,"Auftrag nennt 276 €");  // ↳ Grundpreis und Gebühr für zwei Häuser.
        Hit("Platzieren");yield return 0;  // ↳ Bestellt das dritte Haus.
        var three=V.S.Sites.Where(b=>b.Kind=="glass").MaxBy(b=>b.Id)!;  // ↳ Das neueste Haus.
        Must(V.F.Money==cash-276&&Asset(three.Id)==276,"Drittes Gewächshaus mit Gebühr für zwei Häuser");  // ↳ Gebühr im Anlagenbuch.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt den Hof.
        var design=new Site(0,"glass",new(0,0),0,0);  // ↳ Unverbindlicher Entwurf für die Preisanzeige.
        Must(V.NextPrice("glass")==345&&V.SelfBuildPrice(design)==Valley.MaterialPrice(design)+207,  // ↳ Drei Häuser einschließlich Baustelle.
            "Preise nach dem Laden");  // ↳ Die Gebühr folgt allein dem Bestand.
        GD.Print($"OK BAUGEBÜHR IM SPIEL · Bauplan, Bauvergleich und Schaltflächen nennen 69 €, Eigenbau gesperrt bis zur Gebühr, "+  // ↳ Protokolliert den bestandenen Abschnitt.
            $"Abstecken 69 €, Auftrag 276 € mit Baustelle, Anlagenbuch und Laden");  // ↳ Fasst die geprüften Beträge zusammen.
    }  // ↳ Ende von BuildFeeChecks
}  // ↳ Ende der Probe.
