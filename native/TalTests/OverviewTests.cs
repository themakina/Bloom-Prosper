using Tal;
using Bloom;

// Betriebsübersicht (BP-106.02): jede Zeile stammt aus der Rechnung ihres Bereichs, die Übersicht
// verändert nichts, und ein geladener Hof zeigt dieselben Zeilen.
static class OverviewTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsübersicht · "+detail);}

    static void Same(Valley v,string when){
        var lines=v.Overview();
        Check(lines.Select(l=>l.Key).SequenceEqual(new[]{"cash","water","plants","staff","tasks","freight","store","harvest","weather"}),"Zeilen "+when);
        Check(lines.All(l=>l.Level is >=0 and <=3&&l.Title!=""&&l.Value!=""&&l.Cause!=""&&Valley.OverviewTargets.Contains(l.Target)),"Stufe oder Ziel "+when);
        var by=lines.ToDictionary(l=>l.Key);
        Check(by["cash"].Value==Euro.Show(v.F.Money)&&(by["cash"].Level==3)==(v.Forecast().Short!=null),"Kasse "+when);
        var (need,supply)=v.WaterBalance;
        Check((by["water"].Level>0)==(need>supply),"Wasser "+when);
        Check(by["store"].Value==$"{v.Stock} von {v.Capacity} Plätzen belegt","Lager "+when);
        Check(by["tasks"].Value==$"{v.OpenStaffTasks().Count} offen","Aufträge "+when);
        Check(by["freight"].Level==(v.ShortageOn(v.F.Day)!=null?1:0)&&(v.OnTheRoad.Count==0)==(by["freight"].Value=="keine unterwegs"),"Lieferungen "+when);
        int ready=v.F.Tiles.Count(t=>t.Ready);
        Check(by["harvest"].Value==(ready==0?"kein Beet erntereif":$"{ready} Beete erntereif"),"Ernte "+when);
        Check(by["weather"].Target=="chain:"+v.LeadingChain,"Wetter "+when);
        // Nur lesen: der Spielstand ist danach bytegleich.
        v.FlushNotes();
        var before=ValleyStore.Encode(v);
        v.Overview();v.FlushNotes();
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Übersicht verändert den Hof "+when);
        // Ein geladener Hof zeigt dieselben Zeilen.
        Check(ValleyStore.Decode(before).Overview().SequenceEqual(lines),"Nach dem Laden anders "+when);
    }

    public static void Run(){
        var v=Valley.Create(263);
        Same(v,"am Start");
        int looks=1;
        // Zwei Tage mit Nacht, Morgen und Wetterwechsel, alle zwei Spielstunden ein Blick.
        for(int i=0;i<48;i++){
            v.Advance(30);
            if(i%2==1){Same(v,$"nach {(i+1)*30} s");looks++;}
        }
        var lines=v.Overview();
        Console.WriteLine($"OK BETRIEBSÜBERSICHT · {lines.Count} Zeilen von Kasse bis Wetter · {looks} Blicke über {v.F.Day} Tage · Werte aus Kassenprognose, Wasserbilanz, Lager, Aufträgen, Lieferungen und Wirkungsketten · ohne Änderung am Spielstand · nach dem Laden gleich");
    }
}
