using Bloom;  // ↳ Verwendet die Kasse und die Rundung des Hofs.
using static Bloom.Result;  // ↳ Gibt dieselben Zusagen und Sperrgründe wie die übrigen Hofaufträge zurück.
namespace Tal;  // ↳ Hält den Anstrich unabhängig vom Grafikgerät.

// Die Reihenfolge folgt den vier lokalen Ansichten des Landhauses, vom Eingang aus gesehen.
public enum HouseSide { Eingang=0, Rechts=1, Rückseite=2, Links=3 }  // ↳ Die Zahlen bleiben auch nach dem Laden an derselben Wand.
public enum WoodTone { Original=0, Honig=1, Salbei=2, Fjord=3, Nuss=4, Kreide=5 }  // ↳ Original bezeichnet das Rot der jeweiligen Hausvariante.

public sealed record HouseFinish(int Site,WoodTone Front=0,WoodTone Right=0,WoodTone Back=0,WoodTone Left=0){  // ↳ Vier kleine Felder genügen für die feste Schalung des eigenen Hauses.
    internal bool Original=>Front==0&&Right==0&&Back==0&&Left==0;  // ↳ Ohne Sonderfarbe entfällt der gesamte Eintrag im Spielstand.
    internal bool Valid=>!Original&&Enum.IsDefined(Front)&&Enum.IsDefined(Right)&&Enum.IsDefined(Back)&&Enum.IsDefined(Left);  // ↳ Unbekannte Farbtöne oder leere Sonderanstriche sind keine gültigen Speicherdaten.
    public WoodTone At(HouseSide side)=>side switch{  // ↳ Liest den ursprünglichen Farbton unabhängig von Licht und Wetter aus.
        HouseSide.Eingang=>Front,HouseSide.Rechts=>Right,HouseSide.Rückseite=>Back,HouseSide.Links=>Left,  // ↳ Jede Seite besitzt einen eigenen Ton.
        _=>throw new ArgumentOutOfRangeException(nameof(side))  // ↳ Keine falsche Zuordnung bei einem ungültigen Wandindex.
    };  // ↳ Ende der Farbzuordnung.
    internal HouseFinish Change(HouseSide side,WoodTone tone)=>side switch{  // ↳ Der Entwurf lässt die gespeicherte Fassung unberührt.
        HouseSide.Eingang=>this with{Front=tone},HouseSide.Rechts=>this with{Right=tone},  // ↳ Eingang und rechte Giebelseite lassen sich einzeln lasieren.
        HouseSide.Rückseite=>this with{Back=tone},HouseSide.Links=>this with{Left=tone},  // ↳ Die gegenüberliegenden Wände bleiben unverändert.
        _=>throw new ArgumentOutOfRangeException(nameof(side))  // ↳ Ein fehlerhaftes Ziel darf keine Ersatzwand finden.
    };  // ↳ Ende des Entwurfs.
}  // ↳ Ende der gespeicherten Wände.

public sealed record StainOffer(HouseFinish Before,HouseSide Side,WoodTone Tone,decimal Area,decimal Litres,decimal Price,string Reason){  // ↳ Der Kostenvoranschlag enthält die Ausgangslage für die Bestätigung.
    public bool Ready=>Reason=="";  // ↳ Die Schaltfläche verwendet denselben Sperrgrund wie der Auftrag.
    public HouseFinish Preview=>Area>0?Before.Change(Side,Tone):Before;  // ↳ Auch mit zu wenig Geld bleibt die Vorschau kostenlos sichtbar.
}  // ↳ Ende der Vorschau.

public sealed partial class Valley  // ↳ Bucht den Direktauftrag mit enthaltener Lasur an der regulären Kasse.
{  // ↳ Beginn der Hausgestaltung.
    public HouseFinish HomeFinish=>S.Finish??new(Home.Id);  // ↳ Alte Höfe erhalten ohne Speicherung die ursprüngliche Schalung.
    // Maße aus VillageHouse und Entry in Metern. Die Fläche bis zur Traufe zählt einschließlich der überdeckten Bretter hinter Läden, abzüglich der Öffnungen.
    static decimal StainArea(HouseSide side){  // ↳ Rechnet die beiden Dachgiebel nur an den Schmalseiten hinzu.
        const decimal wall=5.03m*(2.79m+.35m-.31m);  // ↳ Die Schalung reicht im Modell bis unter die Dachkante.
        const decimal shoulder=2.79m+1.75m*(1m-1.755m/2.2275m)-.023m;  // ↳ Höhe des Giebelansatzes an der Seitenwand.
        const decimal gable=3.51m*((shoulder+2.79m+1.75m-.02m)/2m-.31m);  // ↳ Rechteck und Giebeldreieck bilden zusammen ein Trapez.
        return Euro.Round(side switch{  // ↳ Zeigt und berechnet die Wand auf zwei Dezimalstellen genau.
            HouseSide.Eingang=>wall-2m*1.085m*1.262m-1.172m*(2.3495m-.31m),  // ↳ Zwei Fenster und der Anteil der Haustür oberhalb des Sockels.
            HouseSide.Rückseite=>wall-1.741m*1.406m-.679m*.821m,  // ↳ Die Rückseite trägt ein großes und ein kleines Fenster.
            _=>gable-1.062m*1.285m-.817m*.881m  // ↳ Beide Schmalseiten haben je ein Fenster im Erdgeschoss und im Giebel.
        });  // ↳ Ende der Flächenberechnung.
    }  // ↳ Ende der Maßaufnahme.
    public StainOffer QuoteStain(int site,HouseSide side,WoodTone tone){  // ↳ Eine Anfrage beansprucht weder Lagerbestand noch Geld.
        var before=HomeFinish;  // ↳ Verankert den Auftrag an genau diesem Haus.
        if(site!=before.Site||!Enum.IsDefined(side)||!Enum.IsDefined(tone))return new(before,side,tone,0,0,0,"Wähle eine Seite und eine Lasur am eigenen Landhaus.");  // ↳ Fremde Gebäude und unbekannte Eingaben scheiden aus.
        decimal area=StainArea(side);  // ↳ Die Seite bestimmt die abzurechnende Fläche.
        if(before.At(side)==tone)return new(before,side,tone,area,0,0,"Dieser Farbton ist bereits aufgetragen.");  // ↳ Derselbe Anstrich kostet kein zweites Mal.
        decimal litres=decimal.Ceiling(area*1.25m)/10m;  // ↳ Spielannahme von acht Quadratmetern je Liter, auf volle Zehntelliter aufgerundet.
        decimal price=Euro.Round(litres*4m+area*.85m);  // ↳ Der Dienst berechnet vier Euro je Liter und 85 Cent je Quadratmeter Arbeit.
        string reason=Busy?"Schließe zuerst laufende Arbeiten ab.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Eine laufende Tätigkeit oder zu wenig Geld sperrt die Vergabe.
            !Euro.Valid(F.Log.Cost+price)?"Buchungsgrenze erreicht.":"";  // ↳ Vermeidet eine unbuchbare Tagesausgabe.
        return new(before,side,tone,area,litres,price,reason);  // ↳ Die Oberfläche zeigt denselben Preis wie die Kasse.
    }  // ↳ Ende der Preisermittlung.
    public Result ApplyStain(StainOffer offer){  // ↳ Nur die ausdrückliche Bestätigung beauftragt die Arbeit.
        var current=QuoteStain(offer.Before.Site,offer.Side,offer.Tone);  // ↳ Ermittelt Besitz, Verfügbarkeit und Preis nochmals aus dem aktuellen Hof.
        if(!current.Ready)return No(current.Reason);  // ↳ Ein gesperrter Auftrag berührt Kasse und Wände nicht.
        if(current!=offer)return No("Die Vorschau hat sich geändert. Prüfe den Anstrich erneut.");  // ↳ Eine alte Auswahl darf keinen zwischenzeitlichen Auftrag überschreiben.
        var next=current.Preview;  // ↳ Material und Lohn gehören zum selben einmaligen Direktauftrag.
        Pay("Instandhaltung",current.Price,"lasur",site:next.Site);  // ↳ Nutzt die bestehende Ausgabenbuchung ohne Kühlwartung oder Lagerentnahme.
        S.Finish=next.Original?null:next;Revision++;  // ↳ Nur die betroffene Ansicht erhält eine neue Farbgebung.
        return Yes($"{current.Side} · {current.Tone} lasiert · −{Euro.Show(current.Price)}");  // ↳ Nennt den bestätigten Preis und das Ziel.
    }  // ↳ Ende der Vergabe.
}  // ↳ Ende der Hausgestaltung.
