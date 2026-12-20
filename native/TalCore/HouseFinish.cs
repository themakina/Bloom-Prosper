using System.Text.Json.Serialization;  // ↳ Alte Spielstände brauchen keine zusätzlichen Farbwerte.
using Bloom;  // ↳ Verwendet die Kasse und die Rundung des Hofs.
using static Bloom.Result;  // ↳ Gibt dieselben Zusagen und Sperrgründe wie die übrigen Hofaufträge zurück.
namespace Tal;  // ↳ Hält den Anstrich unabhängig vom Grafikgerät.

// Die Reihenfolge folgt den vier lokalen Ansichten des Landhauses, vom Eingang aus gesehen.
public enum HouseSide { Eingang=0, Rechts=1, Rückseite=2, Links=3 }  // ↳ Die Zahlen bleiben auch nach dem Laden an derselben Wand.
public enum FacadePart { Holz, Putz, Rahmen }  // ↳ Wandbelag und Fensterrahmen werden je Hausseite getrennt gewählt.
public enum WoodTone { Original=0, Honig=1, Salbei=2, Fjord=3, Nuss=4, Kreide=5, Gemischt=6 }  // ↳ Original bezeichnet das Rot der jeweiligen Hausvariante.

public sealed record HouseFinish(int Site,WoodTone Front=0,WoodTone Right=0,WoodTone Back=0,WoodTone Left=0){  // ↳ Vier kleine Felder genügen für die feste Schalung des eigenen Hauses.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? FrontRgb {get;init;}  // ↳ Nur eine wirklich freie Eingangsfarbe erhält einen Zahlenwert.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? RightRgb {get;init;}  // ↳ Die rechte Giebelseite bleibt getrennt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? BackRgb {get;init;}  // ↳ Ein fehlender Wert verwendet ein bekanntes Farbfeld.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? LeftRgb {get;init;}  // ↳ Auch Schwarz mit dem Zahlenwert null ist ein gültiger Farbton.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public byte Plaster {get;init;}  // ↳ Je ein Bit pro Wand. Ohne Eintrag bleibt die ursprüngliche Holzschalung.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? FrontTrim {get;init;}  // ↳ Nur abweichende Rahmenfarben speichern.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? RightTrim {get;init;}  // ↳ Die rechte Giebelseite bleibt unabhängig.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? BackTrim {get;init;}  // ↳ Die beiden hinteren Fenster gehören zu dieser Wand.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? LeftTrim {get;init;}  // ↳ Ein alter Hof besitzt graphitfarbene Fensterrahmen.
    internal bool Original=>Front==0&&Right==0&&Back==0&&Left==0&&Plaster==0&&FrontTrim==null&&RightTrim==null&&BackTrim==null&&LeftTrim==null;
    public FacadePart Wall(HouseSide side)=>(Plaster&(1<<(int)side))!=0?FacadePart.Putz:FacadePart.Holz;  // ↳ Belag der tatsächlich bestätigten Wandseite.
    public const int Graphite=0x34444f;  // ↳ Ausgangsfarbe der umlaufenden Metallrahmen im Hausmodell.
    public int Frame(HouseSide side)=>(side switch{HouseSide.Eingang=>FrontTrim,HouseSide.Rechts=>RightTrim,HouseSide.Rückseite=>BackTrim,HouseSide.Links=>LeftTrim,  // ↳ An der tatsächlichen Fensterseite messen.
        _=>throw new ArgumentOutOfRangeException(nameof(side))})??Graphite;  // ↳ Der Standard wird nur beim Lesen ergänzt.
    static readonly int[] originalRed=[0x963f2e,0x823327,0x9c4434,0x923a2c,0x873a31];  // ↳ Bewahrt die früher im Hausmodell hinterlegten fünf Rottöne.
    static readonly WoodTone[] presets=[WoodTone.Original,WoodTone.Honig,WoodTone.Salbei,WoodTone.Fjord,WoodTone.Nuss,WoodTone.Kreide];  // ↳ Ein Farbton kann auch durch Eingabe seiner drei Mischwerte entstehen.
    public static ReadOnlySpan<WoodTone> Presets=>presets;  // ↳ Die Ansicht benutzt dieselbe Reihenfolge wie die Erkennung einer vorhandenen Farbe.
    public static int Pigment(int variant,WoodTone tone,FacadePart part=FacadePart.Holz)=>tone switch{
        WoodTone.Original when part==FacadePart.Putz=>0xe9dfc9,WoodTone.Original when part==FacadePart.Rahmen=>Graphite,  // ↳ Der Grundton richtet sich nach dem Material.
        WoodTone.Original=>originalRed[variant],WoodTone.Honig=>0xc48639,WoodTone.Salbei=>0x859b74,  // ↳ Die voreingestellten Farbfelder behalten ihre bisherigen Werte.
        WoodTone.Fjord=>0x3c7183,WoodTone.Nuss=>0x684736,WoodTone.Kreide=>0xe6dac4,  // ↳ Die Zahl besteht aus je acht Bit Rot, Grün und Blau.
        _=>throw new ArgumentOutOfRangeException(nameof(tone))  // ↳ Ein freier Ton braucht seinen eigenen Zahlenwert.
    };  // ↳ Ende der Farbkarte.
    internal static WoodTone Match(int variant,int rgb,FacadePart part=FacadePart.Holz){  // ↳ Eine bekannte Mischung erfordert keinen neuen Speichereintrag.
        foreach(var sample in presets)if(Pigment(variant,sample,part)==rgb)return sample;  // ↳ Erfasst das ursprüngliche Rot genau dieses Hauses.
        return WoodTone.Gemischt;  // ↳ Alle übrigen Farben behalten die genaue Mischung.
    }  // ↳ Ende des Farbabgleichs.
    internal bool Valid(int variant){  // ↳ Farbfelder und freie Tonwerte dürfen nicht im Widerspruch stehen.
        if(Original||Plaster>15)return false;  // ↳ Ausschließlich vier echte Wandseiten zulassen.
        foreach(var side in Enum.GetValues<HouseSide>()){  // ↳ Bei jeder Wand gegen ihren eigenen Grundton prüfen.
            var tone=At(side);var rgb=Mix(side);  // ↳ Alte Holztöne und individuelle Mischungen bleiben erhalten.
            if(tone==WoodTone.Gemischt?rgb is not (>=0 and <=0xffffff)||Match(variant,rgb.Value,Wall(side))!=tone:rgb!=null||!Enum.IsDefined(tone))return false;  // ↳ Mischungen nie zusätzlich als Voreinstellung ablegen.
        }  // ↳ Eine einzelne unzulässige Farbe macht den gesamten Entwurf unbrauchbar.
        static bool Trim(int? rgb)=>rgb==null||rgb is >=0 and <=0xffffff and not Graphite;  // ↳ Graphit bleibt der gemeinsame Standardwert.
        return Trim(FrontTrim)&&Trim(BackTrim)&&Trim(LeftTrim)&&Trim(RightTrim);  // ↳ Schwarz ist ein gültiger Anstrich.
    }  // ↳ Ende der Laderegel.
    internal int? Mix(HouseSide side)=>side switch{  // ↳ Stellt den gespeicherten Wert für genau eine Hausseite bereit.
        HouseSide.Eingang=>FrontRgb,HouseSide.Rechts=>RightRgb,HouseSide.Rückseite=>BackRgb,HouseSide.Links=>LeftRgb,  // ↳ Bei einem festen Farbfeld ist der Zusatz leer.
        _=>throw new ArgumentOutOfRangeException(nameof(side))  // ↳ Verhindert stillen Zugriff auf eine andere Seite.
    };  // ↳ Ende des Zugriffs.
    public int Sample(HouseSide side,int variant,FacadePart? part=null)=>part==FacadePart.Rahmen?Frame(side):Mix(side)??Pigment(variant,At(side),Wall(side));  // ↳ Pipette und Hausmodell lesen denselben unbeleuchteten Farbwert.
    public WoodTone At(HouseSide side)=>side switch{  // ↳ Liest den ursprünglichen Farbton unabhängig von Licht und Wetter aus.
        HouseSide.Eingang=>Front,HouseSide.Rechts=>Right,HouseSide.Rückseite=>Back,HouseSide.Links=>Left,  // ↳ Jede Seite besitzt einen eigenen Ton.
        _=>throw new ArgumentOutOfRangeException(nameof(side))  // ↳ Keine falsche Zuordnung bei einem ungültigen Wandindex.
    };  // ↳ Ende der Farbzuordnung.
    internal HouseFinish Change(HouseSide side,WoodTone tone,int? rgb,FacadePart part){  // ↳ Nur den in der Vorschau bezeichneten Teil ersetzen.
        if(part==FacadePart.Rahmen){  // ↳ Die Wand bleibt einschließlich ihrer Struktur und ihres Anstrichs unberührt.
            int? trim=tone==WoodTone.Original?null:rgb??Pigment(0,tone,part);  // ↳ Beim Zurücksetzen keine zweite Darstellung des Originaltons speichern.
            return side switch{HouseSide.Eingang=>this with{FrontTrim=trim},HouseSide.Rechts=>this with{RightTrim=trim},  // ↳ Vorderseite und rechte Fenster.
                HouseSide.Rückseite=>this with{BackTrim=trim},HouseSide.Links=>this with{LeftTrim=trim},_=>throw new ArgumentOutOfRangeException(nameof(side))};  // ↳ Rückseite und linke Fenster.
        }  // ↳ Die Rahmenfarbe ist unabhängig vom nachfolgenden Belagwechsel.
        int bit=1<<(int)side;  // ↳ Andere Hausseiten dürfen beim Wechsel nicht verändert werden.
        return Recoat(side,tone,rgb) with{Plaster=(byte)(part==FacadePart.Putz?Plaster|bit:Plaster&~bit)};  // ↳ Erst die bestätigte Vorschau wechselt das Material.
    }  // ↳ Farbe, Oberfläche und Rahmen bilden zusammen den Vergleichswert für die Freigabe.
    HouseFinish Recoat(HouseSide side,WoodTone tone,int? rgb)=>side switch{  // ↳ Der Entwurf lässt die gespeicherte Fassung unberührt.
        HouseSide.Eingang=>this with{Front=tone,FrontRgb=rgb},HouseSide.Rechts=>this with{Right=tone,RightRgb=rgb},  // ↳ Eingang und rechte Giebelseite lassen sich einzeln lasieren.
        HouseSide.Rückseite=>this with{Back=tone,BackRgb=rgb},HouseSide.Links=>this with{Left=tone,LeftRgb=rgb},  // ↳ Die gegenüberliegenden Wände bleiben unverändert.
        _=>throw new ArgumentOutOfRangeException(nameof(side))  // ↳ Ein fehlerhaftes Ziel darf keine Ersatzwand finden.
    };  // ↳ Ende des Entwurfs.
}  // ↳ Ende der gespeicherten Wände.

public sealed record StainOffer(HouseFinish Before,HouseSide Side,WoodTone Tone,decimal Area,decimal Litres,decimal Price,string Reason,int? Rgb=null){  // ↳ Der Kostenvoranschlag enthält die Ausgangslage für die Bestätigung.
    public bool Ready=>Reason=="";  // ↳ Die Schaltfläche verwendet denselben Sperrgrund wie der Auftrag.
    public FacadePart Part {get;init;}  // ↳ Der konkrete Teil gehört zur Preisbindung.
    public decimal Cladding {get;init;}  // ↳ Ein Wechsel des Wandbelags wird einzeln ausgewiesen.
    public HouseFinish Preview=>Area>0?Before.Change(Side,Tone,Rgb,Part):Before;  // ↳ Auch mit zu wenig Geld bleibt die Vorschau kostenlos sichtbar.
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
    static decimal FrameArea(HouseSide side){  // ↳ Nennfläche der lackierten Stirnseiten von Fensterrahmen und Mittelstegen.
        static decimal Rim(decimal w,decimal h,int panes)=>(w+.1m)*(h+.1m)-(w-panes*.044m)*h;  // ↳ Außenkante abzüglich der tatsächlichen Glasfelder aus Glazing.
        return Euro.Round(side switch{HouseSide.Eingang=>2*Rim(1.085m,1.262m,2),  // ↳ Zwei große Frontfenster. Tür, Läden und Blumenkästen bleiben erhalten.
            HouseSide.Rückseite=>Rim(1.741m,1.406m,2)+Rim(.679m,.821m,1),  // ↳ Rückwärtiges Hauptfenster und kleines Nebenfenster.
            _=>Rim(1.062m,1.285m,2)+Rim(.817m,.881m,2)});  // ↳ An den schmalen Seiten den Giebel mitrechnen.
    }  // ↳ Erst die Summe auf Hundertstel Quadratmeter runden.
    public StainOffer QuoteStain(int site,HouseSide side,WoodTone tone,int? rgb=null,FacadePart? surface=null){  // ↳ Eine Anfrage beansprucht weder Lagerbestand noch Geld.
        var before=HomeFinish;  // ↳ Verankert den Auftrag an genau diesem Haus.
        var part=surface??before.Wall(side);  // ↳ Bestehende Bedienwege ändern nur die Farbe der gewählten Wand.
        if(site!=before.Site||!Enum.IsDefined(side)||!Enum.IsDefined(tone)||!Enum.IsDefined(part))return new(before,side,tone,0,0,0,"Wähle eine Seite und eine Lasur am eigenen Landhaus.");  // ↳ Fremde Gebäude und unbekannte Eingaben scheiden aus.
        if(tone==WoodTone.Gemischt&&rgb is >=0 and <=0xffffff){  // ↳ Drei vollständige Farbkanäle ohne Transparenz.
            tone=HouseFinish.Match(AddressOf(Home).Finish,rgb.Value,part);  // ↳ Mischt jemand einen bekannten Ton, gilt dessen vorhandene Kennung.
            if(tone!=WoodTone.Gemischt)rgb=null;  // ↳ Gleiche Farben sind auch zwischen Pipette, Regler und Farbfeld identisch.
        }else if(tone==WoodTone.Gemischt||rgb!=null)return new(before,side,tone,0,0,0,"Wähle für Rot, Grün und Blau jeweils 0 bis 255.");  // ↳ Weist unvollständige oder überzählige Daten zurück.
        bool frame=part==FacadePart.Rahmen;  // ↳ Die Metallflächen und die Wand werden niemals gemeinsam abgerechnet.
        decimal area=frame?FrameArea(side):StainArea(side);  // ↳ Beide Werte beruhen auf den Öffnungen genau dieser Seite.
        bool change=!frame&&part!=before.Wall(side);  // ↳ Ein reiner Farbwechsel benötigt keinen neuen Belag.
        if(!change&&before.Sample(side,AddressOf(Home).Finish,part)==(rgb??HouseFinish.Pigment(AddressOf(Home).Finish,tone,part)))  // ↳ Gleiche Farbe auf gleichem Material ist kein Auftrag.
            return new(before,side,tone,area,0,0,"Dieser Farbton ist bereits aufgetragen.",rgb){Part=part};  // ↳ Im Entwurf weiterhin das richtige Bauteil anzeigen.
        decimal litres=decimal.Ceiling(area*1.25m)/10m;  // ↳ Spielannahme von acht Quadratmetern je Liter, auf volle Zehntelliter aufgerundet.
        decimal cladding=change?Euro.Round(area*4m):0;  // ↳ Einmalig 4 € je Quadratmeter für das Umkleiden der Fassade.
        decimal price=Euro.Round(litres*4m+area*.85m)+cladding;  // ↳ Der Dienst berechnet vier Euro je Liter und 85 Cent je Quadratmeter Arbeit.
        string reason=Busy?"Schließe zuerst laufende Arbeiten ab.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Eine laufende Tätigkeit oder zu wenig Geld sperrt die Vergabe.
            !Euro.Valid(F.Log.Cost+price)?"Buchungsgrenze erreicht.":"";  // ↳ Vermeidet eine unbuchbare Tagesausgabe.
        return new(before,side,tone,area,litres,price,reason,rgb){Part=part,Cladding=cladding};  // ↳ Die Oberfläche zeigt denselben Preis wie die Kasse.
    }  // ↳ Ende der Preisermittlung.
    public Result ApplyStain(StainOffer offer){  // ↳ Nur die ausdrückliche Bestätigung beauftragt die Arbeit.
        var current=QuoteStain(offer.Before.Site,offer.Side,offer.Tone,offer.Rgb,offer.Part);  // ↳ Ermittelt Besitz, Verfügbarkeit und Preis nochmals aus dem aktuellen Hof.
        if(!current.Ready)return No(current.Reason);  // ↳ Ein gesperrter Auftrag berührt Kasse und Wände nicht.
        if(current!=offer)return No("Die Vorschau hat sich geändert. Prüfe den Anstrich erneut.");  // ↳ Eine alte Auswahl darf keinen zwischenzeitlichen Auftrag überschreiben.
        var next=current.Preview;  // ↳ Material und Lohn gehören zum selben einmaligen Direktauftrag.
        Pay("Instandhaltung",current.Price,"lasur",site:next.Site);  // ↳ Nutzt die bestehende Ausgabenbuchung ohne Kühlwartung oder Lagerentnahme.
        S.Finish=next.Original?null:next;Revision++;  // ↳ Nur die betroffene Ansicht erhält eine neue Farbgebung.
        string colour=current.Rgb is {} rgb?$"#{rgb:X6}":current.Tone.ToString();  // ↳ Eigene Mischungen bleiben mit ihrer genauen Kennung erkennbar.
        return Yes($"{current.Side} · {current.Part} · {colour} gestrichen · −{Euro.Show(current.Price)}");  // ↳ Nennt den bestätigten Preis und das Ziel.
    }  // ↳ Ende der Vergabe.
}  // ↳ Ende der Hausgestaltung.
