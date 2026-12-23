namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-087.03 · Echo der Lieferungen im Talboten. Am Morgen nach einer gelieferten Anfrage oder einer Abholung aus einem
// Liefervertrag erzählt der Talbote, was Gasthof, Mühle, Wiesencafé oder Wochenmarkt mit der Ware vom Hof gemacht
// haben. Die Sätze stehen in Lieferechos.psv, aufgebaut wie die Anlässe der Anfragen (BP-065.30): Betrieb, Ware oder
// Klasse, Jahreszeit und Spieljahr. Die Lieferung kommt aus den Warenbelegen des Vortags, die schon im Spielstand
// stehen. Das Echo nimmt den Platz der Nachricht aus dem Dorf ein (BP-087.01) und hat Vorrang vor Wetter und
// Wetterlage. Alles folgt aus Startwert und Liefertag, verbraucht keinen Zufallszug und bucht nichts.
public static class EchoBook  // ↳ Echos der Lieferungen aus Lieferechos.psv
{  // ↳ Beginn von EchoBook
    public const int Shortest=NewsBook.Shortest,Longest=NewsBook.Longest;  // ↳ Dieselbe Satzlänge wie die Nachrichten aus dem Dorf
    static readonly OccasionTable Table=new("Lieferechos.psv",Shortest,Longest,strict:true);  // ↳ Punkt am Ende, keine Ziffern und kein Eurobetrag
    public static IReadOnlyList<RequestOccasion> All=>Table.All;  // ↳ Wird beim ersten Zugriff gelesen und geprüft
    // Echos, die für Betrieb, Ware, Jahreszeit und Jahr in Frage kommen, mit denselben Gewichten wie die Anlässe.
    public static IReadOnlyList<(RequestOccasion Row,int Weight)> Candidates(string buyer,string k,int season,int year)=>Table.Candidates(buyer,k,season,year);  // ↳ Auswahl ohne Zufall
    // Wählt ein Echo nach Gewicht, der Wurf kommt aus Startwert und Liefertag.
    public static string? Pick(string buyer,string k,int season,int year,uint roll)=>Table.Pick(buyer,k,season,year,roll);  // ↳ Liefert null ohne passende Zeile
    // Ort im Talboten zum Betrieb, wie ihn die Nachrichten aus dem Dorf nennen.
    public static string Place(string buyer)=>buyer switch{"inn"=>"Gasthof","mill"=>"Mühle","cafe"=>"Wiesencafé","market"=>"Wochenmarkt",_=>""};  // ↳ Leer für einen unbekannten Betrieb
    // Betrieb zur Nummer seines Abholers, wie Valley.Courier sie vergibt.
    public static string? BuyerOf(int agent)=>agent switch{2=>"inn",3=>"mill",4=>"cafe",5=>"market",_=>null};  // ↳ Andere Personen sind keine Dorfbetriebe
}  // ↳ Ende von EchoBook

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Echos der Lieferungen
{  // ↳ Beginn von Valley
    const int EchoChannel=0x4543484F;  // ↳ Eigener Kanal „ECHO“, damit keine andere Ziehung sich verschiebt

    // Letzte Lieferung des Vortags an einen Dorfbetrieb: eine gelieferte Anfrage oder eine Abholung aus einem
    // Liefervertrag. Beide tragen im Warenbeleg den Zweck „Anfrage“ und den Abholer des Betriebs. Die Belege stehen
    // mit der neuesten Lieferung vorn, ein Hof ohne Belege hat kein Echo.
    public (string Buyer,string K,int Day)? EchoDelivery(){  // ↳ Liest nur, legt keine Belegliste an
        if(S.Flow?.Receipts is not {} receipts)return null;  // ↳ Ohne Warenfluss gab es keine Lieferung
        foreach(var e in receipts){  // ↳ Von der neuesten Lieferung an
            if(e.Day<F.Day-1)break;  // ↳ Ältere Belege kommen nicht mehr in Frage
            if(e.Day==F.Day-1&&e.Purpose=="Anfrage"&&EchoBook.BuyerOf(e.Buyer) is {} buyer&&e.Goods.Length>0)return (buyer,e.Goods[0].K,e.Day);  // ↳ Betrieb, Ware und Liefertag
        }  // ↳ Ende der Belege
        return null;  // ↳ Gestern ging keine Ware an einen Dorfbetrieb
    }  // ↳ Ende von EchoDelivery

    // Echo des Tages als Zeile des Talboten mit dem Betrieb als Ort, leer ohne Lieferung am Vortag. Jahreszeit und
    // Jahr gelten am Liefertag.
    public string DeliveryEcho(){  // ↳ Liest nur, bucht nichts
        if(!VillageLife||EchoDelivery() is not {} d)return "";  // ↳ Nur auf Höfen mit Dorfplatz und nach einer Lieferung
        int length=Math.Max(1,F.Options.Length);  // ↳ Tage je Jahreszeit
        int calendar=Math.Max(0,F.Calendar-(F.Day-d.Day));  // ↳ Kalendertag der Lieferung
        uint roll=Mix(Mix(S.Seed,EchoChannel),d.Day);  // ↳ Fester Wurf aus Startwert und Liefertag
        return EchoBook.Pick(d.Buyer,d.K,calendar/length%4,calendar/(4*length)+1,roll) is {} text?$"{EchoBook.Place(d.Buyer)} · {text}":"";  // ↳ Ort und Satz wie bei den Nachrichten
    }  // ↳ Ende von DeliveryEcho
}  // ↳ Ende von Valley
