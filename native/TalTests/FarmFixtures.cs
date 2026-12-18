using static IntelligenceTests;  // ↳ Verwendet dieselbe Fehlerkennung in beiden Planungsproben.
namespace Tal;  // ↳ Stellt die Hilfen im Testprojekt des Hofs bereit.

internal static class FarmFixtures  // ↳ Bündelt wiederkehrende Vorbereitungen der Kernproben.
{  // ↳ Die Proben arbeiten jeweils mit einem eigenen Hof.
    internal static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Erzeugt eine neue Hofinstanz über das echte Speicherformat.

    internal static Valley CheckedReload(Valley v,Action<bool,string> check){  // ↳ Wetterproben verlangen zusätzlich einen bytegenauen Vergleich.
        var data=ValleyStore.Encode(v);  // ↳ Behält die ursprüngliche Bytefolge für den Vergleich.
        var copy=ValleyStore.Decode(data);  // ↳ Lädt eine unabhängige Kopie des Hofs.
        check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");  // ↳ Prüft die erneute Ausgabe mit der jeweiligen Testkennung.
        return copy;  // ↳ Setzt die Probe auf dem geladenen Hof fort.
    }  // ↳ Ende des Speichervergleichs.

    internal static void Stock(Valley v,string k,int n,int quality=1){  // ↳ Küche und Handgriffe benötigen Ware mit vollständiger Chargenbuchung.
        for(int i=0;i<n;i++){  // ↳ Erzeugt je Einheit eine eigene Charge.
            (v.F.Free(true)>0?v.F.Bag:v.F.House)[k][quality]++;  // ↳ Nutzt zuerst die Tasche und danach das Haus.
            v.S.Lots.Add(new(v.F.Next++,k,quality,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Zählt den Erntetag zur Haltbarkeit und vergibt die nächste freie ID.
        }  // ↳ Menge und Chargenliste sind synchron.
    }  // ↳ Ende der Lagerbefüllung.

    internal static Valley RadishGarden(Action<Valley> drain){  // ↳ Beide Planungsproben erhalten denselben Hof mit ihren eigenen Wartebedingungen.
        var v=Valley.Create(263);  // ↳ Beginnt reproduzierbar mit dem gleichen Zufallsstart.
        foreach(int x in new[]{0,2,4})Require(v.Order("hoe",new(x,0)).Ok,"Fläche");  // ↳ Beauftragt drei benachbarte Beete.
        drain(v);  // ↳ Wartet vor der Saat auf die Bodenarbeiten.
        foreach(var bed in v.F.Tiles)Require(v.Order("sow",v.By(bed.Id)!.At,"radish").Ok,"Aussaat");  // ↳ Sät auf jedem Beet Radieschen.
        drain(v);  // ↳ Wartet bis zur fertigen Aussaat.
        int n=3;  // ↳ Beginnt beim trockensten Boden.
        foreach(var t in v.F.Tiles){t.Soil.Moisture=n;n+=10;}  // ↳ Erzeugt für die Routenwahl drei verschiedene Feuchtewerte.
        return v;  // ↳ Übergibt den vorbereiteten Hof an die jeweilige Planungsprobe.
    }  // ↳ Ende des Radieschenhofs.
}  // ↳ Ende der gemeinsamen Hofproben.
