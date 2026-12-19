using Bloom;  // ↳ Teilt die Geld- und Ergebnisregeln mit der Hausgestaltung.
using System.Text.Json.Serialization;  // ↳ Lässt unberührte Terrassen im bisherigen Format.
using static Bloom.Result;  // ↳ Gibt sichere Ablehnungen an die Vorschau zurück.
namespace Tal;  // ↳ Bindet die Farben an das bestehende Hofmodell.

public enum ChairPart { Sitzfläche, Gestell }  // ↳ Die Rückenlehne und Beschläge bleiben im Original.
public sealed record ChairFinish(int SeatOne=0xb78454,int FrameOne=0x304947,int SeatTwo=0xb78454,int FrameTwo=0x304947){  // ↳ Die Nummerierung folgt dem Aufbau am Tisch, auch nach Drehungen.
    public static readonly ChairFinish Original=new();  // ↳ Die ursprünglichen Brett- und Metallfarben gelten auch bei alten Höfen.
    static bool Valid(int value)=>value is >=0 and <=0xffffff;  // ↳ Nur deckende RGB-Werte sind erlaubt.
    internal bool Saved=>this!=Original&&Valid(SeatOne)&&Valid(FrameOne)&&Valid(SeatTwo)&&Valid(FrameTwo);  // ↳ Die Ausgangsfarben brauchen keinen eigenen Eintrag.
    public int Sample(int number,ChairPart part)=>(number,part) switch{  // ↳ Liest den Grundton ohne Schatten oder Holzmaserung.
        (1,ChairPart.Sitzfläche)=>SeatOne,(1,ChairPart.Gestell)=>FrameOne,  // ↳ Der erste Stuhl ist zugleich der bisherige Pausenplatz.
        (2,ChairPart.Sitzfläche)=>SeatTwo,(2,ChairPart.Gestell)=>FrameTwo,  // ↳ Der zweite steht gegenüber.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Verhindert ein Ausweichen auf eine andere Oberfläche.
    };  // ↳ Beendet die Auswahl.
    internal ChairFinish Change(int number,ChairPart part,int rgb)=>(number,part) switch{  // ↳ Ändert nur das ausdrücklich gewählte Teil.
        (1,ChairPart.Sitzfläche)=>this with{SeatOne=rgb},(1,ChairPart.Gestell)=>this with{FrameOne=rgb},  // ↳ Erhält die beiden Farben des zweiten Stuhls.
        (2,ChairPart.Sitzfläche)=>this with{SeatTwo=rgb},(2,ChairPart.Gestell)=>this with{FrameTwo=rgb},  // ↳ Erhält die beiden Farben des ersten Stuhls.
        _=>throw new ArgumentOutOfRangeException(nameof(number))  // ↳ Unbekannte Flächen können keinen Auftrag erhalten.
    };  // ↳ Schließt die unverbindliche Änderung ab.
}  // ↳ Die Farben bleiben von der Kamera unabhängig.

public sealed partial record Site{  // ↳ Die Instanz trägt beide Stühle mit sich.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ChairFinish? Chairs {get;init;}  // ↳ Alte Höfe und neue Terrassen bleiben ohne Zusatzfeld.
    [JsonIgnore] public ChairFinish ChairColours=>Chairs??ChairFinish.Original;  // ↳ Stellt die ursprüngliche Einrichtung ohne Nachrüstung bereit.
}  // ↳ Die Gestaltung verändert weder Baupreis noch Grundriss.

public sealed record ChairOffer(Site Before,int Number,ChairPart Part,int Rgb,decimal Area,int Ml,decimal Price,string Reason){  // ↳ Bindet die Freigabe an den bisherigen Stand genau einer Terrasse.
    public bool Ready=>Reason=="";  // ↳ Nur vollständig geprüfte Aufträge sind bezahlbar.
    public ChairFinish Preview=>Area>0?Before.ChairColours.Change(Number,Part,Rgb):Before.ChairColours;  // ↳ Auch bei Geldmangel bleibt der Farbvergleich möglich.
}  // ↳ Die Vorschau reserviert kein Geld.

public sealed partial class Valley{  // ↳ Nutzt dieselbe Kasse wie die Hauslasur.
    static readonly decimal ChairFrameArea=FrameSurface();  // ↳ Berechnet die Lackfläche einmal nach den Maßen des Gestells.
    static decimal FrameSurface(){  // ↳ Verwendet die Außenflächen aus BistroSeat ohne Füße, Verbindungsstifte und verdeckte Stirnflächen.
        static double Tube(double height,double depth,double a,double b)=>Math.PI*(a+b)*Math.Sqrt(height*height+depth*depth+(a-b)*(a-b));  // ↳ Mantel eines geraden oder verjüngten Stabs in Quadratmetern.
        double side=Tube(.421,.354,.014,.013)+Tube(.421,.355,.014,.014)+Tube(.464,.102,.014,.013)+Tube(0,.360,.015,.014);  // ↳ Zwei Beine, Lehnenträger und Sitzträger auf einer Seite.
        return Euro.Round(Decimals.From(2*side+Tube(0,.380,.010,.010)));  // ↳ Die Querstrebe zwischen den beiden Seiten zählt einmal.
    }  // ↳ Rundet erst die Gesamtfläche.
    public ChairOffer QuoteChair(Site seat,int number,ChairPart part,int rgb){  // ↳ Nur der gegenwärtige eigene Tisch ist ein zulässiges Ziel.
        ChairOffer Stop(string reason)=>new(seat,number,part,rgb,0,0,0,reason);  // ↳ Sperrt unzulässige Vorschläge ohne Betrag.
        if(seat is not {Kind:"terrace",Owner:0}||By(seat.Id)!=seat)return Stop("Wähle die eigene Gartenterrasse erneut.");  // ↳ Sperrt abgeräumte, versetzte und fremde Objekte.
        if(number is <1 or >2||!Enum.IsDefined(part)||rgb is <0 or >0xffffff)return Stop("Wähle Stuhl, Teil und Farbe erneut.");  // ↳ Prüft auch direkt übermittelte Aufträge.
        bool wood=part==ChairPart.Sitzfläche;  // ↳ Holz erhält Lasur und Metall Lack.
        // Je sieben Latten von 474 × 56 × 22 mm mit allen sechs Seiten vor der Kantenrundung.
        decimal area=wood?Euro.Round(7*2*(.474m*.056m+.474m*.022m+.056m*.022m)):ChairFrameArea;  // ↳ Rundet die bearbeitete Fläche auf Hundertstel Quadratmeter.
        if(seat.ChairColours.Sample(number,part)==rgb)return new(seat,number,part,rgb,area,0,0,"Dieser Farbton ist bereits aufgetragen.");  // ↳ Keine zweite Zahlung für denselben Anstrich.
        int ml=(int)decimal.Ceiling(area*12.5m)*10;  // ↳ Wie am Haus reichen 125 ml für einen Quadratmeter, hier in Schritten zu 10 ml.
        decimal price=Euro.Round(area*.85m+ml*(wood?.004m:.008m));  // ↳ Je Quadratmeter 85 Cent Arbeit zuzüglich 4 Euro je Liter Lasur oder 8 Euro je Liter Lack.
        string reason=Busy?"Schließe zuerst laufende Arbeiten ab.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Prüft laufende Arbeit und Kasse unmittelbar vor der Freigabe.
            !Euro.Valid(F.Log.Cost+price)?"Buchungsgrenze erreicht.":"";  // ↳ Beachtet die Grenze der bestehenden Tagesabrechnung.
        return new(seat,number,part,rgb,area,ml,price,reason);  // ↳ Zeigt Menge und Endpreis auch bei gesperrtem Auftrag.
    }  // ↳ Beendet die Kalkulation.
    public Result ApplyChair(ChairOffer offer){  // ↳ Prüft die Freigabe unmittelbar vor der einzigen Zahlung.
        var q=QuoteChair(offer.Before,offer.Number,offer.Part,offer.Rgb);  // ↳ Liest Standort, Kasse und vorherigen Ton erneut.
        if(!q.Ready)return No(q.Reason);  // ↳ Auch ein wiederholter Auftrag scheitert vor der Buchung.
        if(q!=offer)return No("Prüfe den Anstrich erneut.");  // ↳ Weist veränderte Preise oder Mengen zurück.
        var next=q.Preview;  // ↳ Übernimmt genau die sichtbare Farbe.
        Pay("Instandhaltung",q.Price,q.Part==ChairPart.Sitzfläche?"lasur":"lack",site:q.Before.Id);  // ↳ Der Dienst enthält das Material ohne Lagerbewegung.
        S.Sites[S.Sites.IndexOf(q.Before)]=q.Before with{Chairs=next==ChairFinish.Original?null:next};  // ↳ Erhält Kennung, Ausrichtung, Zugänge und Vase.
        Revision++;  // ↳ Informiert die Ansicht über den bezahlten Farbwechsel.
        return Yes($"Stuhl {q.Number} · {q.Part} #{q.Rgb:X6} · −{Euro.Show(q.Price)}");  // ↳ Bestätigt den tatsächlich abgerechneten Teil.
    }  // ↳ Schließt die Einzelzahlung ab.
}  // ↳ Keine zusätzliche Pflege oder Auswirkung auf die Pause.
