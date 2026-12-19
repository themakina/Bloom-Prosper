using Bloom;  // ↳ Teilt die Geld- und Ergebnisregeln mit der Hausgestaltung.
using System.Text.Json.Serialization;  // ↳ Lässt unberührte Terrassen im bisherigen Format.
using static Bloom.Result;  // ↳ Gibt sichere Ablehnungen an die Vorschau zurück.
namespace Tal;  // ↳ Bindet die Farben an das bestehende Hofmodell.

public enum ChairPart { Sitzfläche, Gestell, Stoff, Mast }  // ↳ Die beiden Stühle und der Schirm teilen sich die Farbwahl der Terrasse.
public sealed record ChairFinish(int SeatOne=0xb78454,int FrameOne=0x304947,int SeatTwo=0xb78454,int FrameTwo=0x304947){  // ↳ Die Nummerierung folgt dem Aufbau am Tisch, auch nach Drehungen.
    public static readonly ChairFinish Original=new();  // ↳ Die ursprünglichen Brett- und Metallfarben gelten auch bei alten Höfen.
    public const int Parasol=0,OriginalPole=0x805438;  // ↳ Der Schirm hat keine Stuhlnummer. Sein Holzton entspricht dem bisherigen Mast.
    public static int OriginalCloth(int id)=>(id%3) switch{0=>0x32786f,1=>0xa45639,_=>0x4e647e};  // ↳ Dieselben drei Stoffvarianten wie beim Bau der Terrasse.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Cloth {get;init;}  // ↳ Alte Spielstände brauchen keinen Stoffeintrag.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? Pole {get;init;}  // ↳ Auch schwarzes Holz ist von der Ausgangsfarbe unterscheidbar.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public bool? SecondChair {get;init;}  // ↳ Nur der zweite Platz braucht einen Eintrag.
    static bool Valid(int value)=>value is >=0 and <=0xffffff;  // ↳ Nur deckende RGB-Werte sind erlaubt.
    internal bool Saved(int id)=>this!=Original&&SecondChair!=false&&Valid(SeatOne)&&Valid(FrameOne)&&Valid(SeatTwo)&&Valid(FrameTwo)&&  // ↳ Nur die Abweichung vom ersten Platz ist als Zusatzwert zulässig.
        (Cloth is not {} c||Valid(c)&&c!=OriginalCloth(id))&&(Pole is not {} p||Valid(p)&&p!=OriginalPole);  // ↳ Speichert nur echte Farbänderungen des jeweiligen Schirms.
    public int Sample(int number,ChairPart part,int site)=>(number,part) switch{  // ↳ Liest den ursprünglichen Stoffton aus der Kennung der Terrasse.
        (Parasol,ChairPart.Stoff)=>Cloth??OriginalCloth(site),(Parasol,ChairPart.Mast)=>Pole??OriginalPole,  // ↳ Ein unbehandeltes Teil behält seinen eigenen Farbton.
        (1,ChairPart.Sitzfläche)=>SeatOne,(1,ChairPart.Gestell)=>FrameOne,  // ↳ Der erste Stuhl ist der voreingestellte Pausenplatz.
        (2,ChairPart.Sitzfläche)=>SeatTwo,(2,ChairPart.Gestell)=>FrameTwo,  // ↳ Der zweite steht gegenüber.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Verhindert ein Ausweichen auf eine andere Oberfläche.
    };  // ↳ Beendet die Auswahl.
    internal ChairFinish Change(int number,ChairPart part,int rgb,int site)=>(number,part) switch{  // ↳ Ändert nur das ausdrücklich gewählte Teil.
        (Parasol,ChairPart.Stoff)=>this with{Cloth=rgb==OriginalCloth(site)?null:rgb},  // ↳ Bei Wiederherstellung verschwindet nur der Stoffeintrag.
        (Parasol,ChairPart.Mast)=>this with{Pole=rgb==OriginalPole?null:rgb},  // ↳ Beschläge und Streben werden nicht mitgestrichen.
        (1,ChairPart.Sitzfläche)=>this with{SeatOne=rgb},(1,ChairPart.Gestell)=>this with{FrameOne=rgb},  // ↳ Erhält die beiden Farben des zweiten Stuhls.
        (2,ChairPart.Sitzfläche)=>this with{SeatTwo=rgb},(2,ChairPart.Gestell)=>this with{FrameTwo=rgb},  // ↳ Erhält die beiden Farben des ersten Stuhls.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Unbekannte Flächen können keinen Auftrag erhalten.
    };  // ↳ Schließt die unverbindliche Änderung ab.
}  // ↳ Die Farben bleiben von der Kamera unabhängig.

public sealed partial record Site{  // ↳ Die Instanz trägt die Farben beider Stühle und des Schirms.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ChairFinish? Chairs {get;init;}  // ↳ Alte Höfe und neue Terrassen bleiben ohne Zusatzfeld.
    [JsonIgnore] public ChairFinish ChairColours=>Chairs??ChairFinish.Original;  // ↳ Stellt die ursprüngliche Einrichtung ohne Nachrüstung bereit.
}  // ↳ Die Gestaltung verändert weder Baupreis noch Grundriss.

public sealed record ChairOffer(Site Before,int Number,ChairPart Part,int Rgb,decimal Area,int Ml,decimal Price,string Reason){  // ↳ Bindet die Freigabe an den bisherigen Stand genau einer Terrasse.
    public string Target=>Number==ChairFinish.Parasol?"Schirm":$"Stuhl {Number}";  // ↳ Dieselbe Zielangabe in Vorschau, Hilfe und Zahlungsbestätigung.
    public string Material=>Part switch{ChairPart.Stoff=>"Textilfarbe",ChairPart.Gestell=>"Lack",_=>"Lasur"};  // ↳ Der Mast besteht wie die Sitzlatten aus Holz.
    public bool Ready=>Reason=="";  // ↳ Nur vollständig geprüfte Aufträge sind bezahlbar.
    public ChairFinish Preview=>Area>0?Before.ChairColours.Change(Number,Part,Rgb,Before.Id):Before.ChairColours;  // ↳ Auch bei Geldmangel bleibt der Farbvergleich möglich.
}  // ↳ Die Vorschau reserviert kein Geld.

public sealed partial class Valley{  // ↳ Nutzt dieselbe Kasse wie die Hauslasur.
    static readonly decimal ChairFrameArea=FrameSurface();  // ↳ Berechnet die Lackfläche einmal nach den Maßen des Gestells.
    static decimal FrameSurface(){  // ↳ Verwendet die Außenflächen aus BistroSeat ohne Füße, Verbindungsstifte und verdeckte Stirnflächen.
        static double Tube(double height,double depth,double a,double b)=>Math.PI*(a+b)*Math.Sqrt(height*height+depth*depth+(a-b)*(a-b));  // ↳ Mantel eines geraden oder verjüngten Stabs in Quadratmetern.
        double side=Tube(.421,.354,.014,.013)+Tube(.421,.355,.014,.014)+Tube(.464,.102,.014,.013)+Tube(0,.360,.015,.014);  // ↳ Zwei Beine, Lehnenträger und Sitzträger auf einer Seite.
        return Euro.Round(Decimals.From(2*side+Tube(0,.380,.010,.010)));  // ↳ Die Querstrebe zwischen den beiden Seiten zählt einmal.
    }  // ↳ Rundet erst die Gesamtfläche.
    public ChairOffer QuoteChair(Site seat,int number,ChairPart part,int rgb){  // ↳ Nur die gegenwärtige eigene Terrasse ist ein zulässiges Ziel.
        ChairOffer Stop(string reason)=>new(seat,number,part,rgb,0,0,0,reason);  // ↳ Sperrt unzulässige Vorschläge ohne Betrag.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return Stop("Wähle die eigene Gartenterrasse erneut.");  // ↳ Sperrt abgeräumte, versetzte und fremde Objekte.
        if(rgb is <0 or >0xffffff)return Stop("Wähle die Farbe erneut.");  // ↳ Auch unmittelbar übermittelte Farbwerte müssen gültig sein.
        decimal area=(number,part) switch{  // ↳ Schirmflächen lassen sich weder an einem Stuhl noch mit fremder Nummer bestellen.
            (1 or 2,ChairPart.Sitzfläche)=>Euro.Round(7*2*(.474m*.056m+.474m*.022m+.056m*.022m)),  // ↳ Die sieben Sitzlatten behalten ihre bisherigen Maße.
            (1 or 2,ChairPart.Gestell)=>ChairFrameArea,  // ↳ Unveränderter Lackbedarf des Gestells.
            (ChairFinish.Parasol,ChairPart.Stoff)=>2.80m,  // ↳ Fünf farbige Bahnen samt Volant, einseitig aus 180 Dreiecken am Modell gemessen.
            (ChairFinish.Parasol,ChairPart.Mast)=>.32m,  // ↳ Verjüngter Holzmast von 2,33 m mit Radien von 24 und 20 mm, ohne Beschläge.
            _=>0  // ↳ Eine fremde Zuordnung hat keine bezahlbare Fläche.
        };  // ↳ Die Bedienprobe gleicht die Flächen mit den tatsächlich gefärbten Dreiecken ab.
        if(area==0)return Stop("Wähle das Teil an der Terrasse erneut.");  // ↳ Kein Ersatzteil bei einer unzulässigen Auswahl.
        if(seat.ChairColours.Sample(number,part,seat.Id)==rgb)return new(seat,number,part,rgb,area,0,0,"Dieser Farbton ist bereits aufgetragen.");  // ↳ Verhindert Doppelzahlungen.
        int ml=(int)decimal.Ceiling(area*12.5m)*10;  // ↳ 125 ml pro Quadratmeter, auf volle 10 ml aufgerundet.
        decimal price=Euro.Round(area*.85m+ml*(part==ChairPart.Gestell ? .008m : .004m));  // ↳ Arbeit 85 Cent je Quadratmeter, Lasur und Textilfarbe 4 € je Liter, Lack 8 €.
        string reason=Busy?"Schließe zuerst laufende Arbeiten ab.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Prüft laufende Arbeit und Kasse unmittelbar vor der Freigabe.
            !Euro.Valid(F.Log.Cost+price)?"Buchungsgrenze erreicht.":"";  // ↳ Beachtet die Grenze der bestehenden Tagesabrechnung.
        return new(seat,number,part,rgb,area,ml,price,reason);  // ↳ Zeigt Menge und Endpreis auch bei gesperrtem Auftrag.
    }  // ↳ Beendet die Kalkulation.
    public string? PauseChairBlock(Site seat){  // ↳ Prüft die konkrete Terrasse für Anzeige und Bestätigung.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return "Wähle die eigene Gartenterrasse erneut.";  // ↳ Weist fremde und inzwischen veränderte Ziele ab.
        return Player.Jobs.Any(j=>j.Tool=="sit"&&j.Id==seat.Id)?"Beende zuerst die Pause an diesem Tisch.":null;  // ↳ Der Platz steht schon während des Hinwegs fest.
    }  // ↳ Die andere Terrasse bleibt unabhängig wählbar.
    public Result SetPauseChair(Site seat,int number){  // ↳ Wählt nur den Platz für die nächste Pause und startet keinen Weg.
        if(PauseChairBlock(seat) is {} reason)return No(reason);  // ↳ Prüft die Belegung auch nach einem Menüwechsel.
        if(number is not (1 or 2))return No("Wähle Stuhl 1 oder 2.");  // ↳ Schirm und unbekannte Stühle sind keine Sitzplätze.
        var next=seat.ChairColours with{SecondChair=number==2?true:null};  // ↳ Der erste Platz benötigt keinen Eintrag im Spielstand.
        if(next!=seat.ChairColours)UpdateChairs(seat,next);  // ↳ Eine wiederholte Auswahl verändert den Hof nicht.
        return Yes($"Pausenplatz · Stuhl {number}");  // ↳ Bestätigt die Wahl ohne Material und Kosten.
    }  // ↳ Der reguläre Pausenauftrag prüft weiterhin Wetter und Zugang.
    void UpdateChairs(Site seat,ChairFinish next){  // ↳ Erhält bei Farbauftrag und Platzwahl alle jeweils anderen Einstellungen.
        S.Sites[S.Sites.IndexOf(seat)]=seat with{Chairs=next==ChairFinish.Original?null:next};  // ↳ Behält Kennung, Ausrichtung, Zugänge und Vase.
        Revision++;  // ↳ Informiert die Ansicht über die neue Einrichtung.
    }  // ↳ Der unveränderte Ausgangszustand bleibt ohne Zusatzdaten.
    public Result ApplyChair(ChairOffer offer){  // ↳ Prüft die Freigabe unmittelbar vor der einzigen Zahlung.
        var q=QuoteChair(offer.Before,offer.Number,offer.Part,offer.Rgb);  // ↳ Liest Standort, Kasse und vorherigen Ton erneut.
        if(!q.Ready)return No(q.Reason);  // ↳ Auch ein wiederholter Auftrag scheitert vor der Buchung.
        if(q!=offer)return No("Prüfe den Anstrich erneut.");  // ↳ Weist veränderte Preise oder Mengen zurück.
        var next=q.Preview;  // ↳ Übernimmt genau die sichtbare Farbe.
        Pay("Instandhaltung",q.Price,q.Part switch{ChairPart.Gestell=>"lack",ChairPart.Stoff=>"textilfarbe",_=>"lasur"},site:q.Before.Id);  // ↳ Der Dienst enthält das Material ohne Lagerbewegung.
        UpdateChairs(q.Before,next);  // ↳ Die Farbe ändert keinen Pausenplatz.
        return Yes($"{q.Target} · {q.Part} #{q.Rgb:X6} · −{Euro.Show(q.Price)}");  // ↳ Bestätigt den tatsächlich abgerechneten Teil.
    }  // ↳ Schließt die Einzelzahlung ab.
}  // ↳ Farbauftrag und Pausenplatz bleiben voneinander unabhängig.
