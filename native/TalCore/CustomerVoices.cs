using System.Text.Json.Serialization;  // ↳ Pflichtfelder der gespeicherten Stimmen.
using Bloom;  // ↳ Waren, Marktwerte und Gebote stammen aus dem gemeinsamen Kern.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-066.13 · Stimmen der Kundschaft zum Preis. Am Hofstand und an der Haustür sagt jeder Haushalt in einem kurzen Satz,
// wie er den Preis findet. Stimmung und Grund folgen aus derselben Rechnung, die über Kauf oder Verzicht entscheidet: am
// Hofstand aus dem Gebot des Haushalts (StandBid) mit Grenze, Etat, Bedarf und Marktwert der Ladung, an der Haustür aus
// dem Aufschlag der Dorfrunde (DoorPremium). Die Schwellen sind dieselben wie beim Gedächtnis der Haushalte (BP-083.05):
// Wer höchstens den Marktwert zahlt, findet es günstig und merkt sich einen fairen Preis, ab dem Anderthalbfachen ist es
// happig und bleibt als teuer in Erinnerung. Der Grund ist der stärkste Zu- oder Abschlag im Gebot. Den Satz wählt das
// Spiel aus Kundenstimmen.psv, je Haus mit eigener Färbung, fest aus Weltzahl, Tag, Haushalt, Ware und Ort. Eine Stimme
// verbraucht keinen Zufallszug, ändert keinen Preis und bucht nichts. Gespeichert wird nur, was beim Zusagen am Hofstand
// und bei der Übergabe an der Haustür gesagt wurde (VoiceBook), je Haushalt, Ware, Ort und Tag die letzte Stimme. Das
// Hofbuch zeigt daraus im Dorfhandel je Ware die laufende und die vorige Woche.

// Eine Zeile aus Kundenstimmen.psv: Ort (stand, tuer oder beide), Stimmung, Grund oder „-“, Haus oder „alle“ und Satz.
public sealed record VoiceLine(string Way,string Mood,string Cause,string House,string Text);  // ↳ Feste Angaben eines Satzes.

// Eine Stimme: Haushalt, Ware, Ort, Stimmung, Grund und der gewählte Satz.
public sealed record CustomerVoice(int Household,string K,string Way,string Mood,string Cause,string Text)  // ↳ Unveränderliche Stimme.
{  // ↳ Beginn von CustomerVoice
    public int Group=>VoiceTable.Group(Mood);  // ↳ Gruppe im Wochenblick: zufrieden, knapp, zu teuer oder ohne Bedarf.
}  // ↳ Ende von CustomerVoice

// Eintrag im Stimmenbuch. Den Satz rechnet das Spiel aus Tag, Haushalt, Ware, Ort, Stimmung und Grund neu.
public sealed record VoiceNote([property:JsonRequired] int Day,[property:JsonRequired] int Household,[property:JsonRequired] string K,  // ↳ Tag, Haushalt und Ware.
    [property:JsonRequired] string Way,[property:JsonRequired] string Mood,[property:JsonRequired] string Cause);  // ↳ Ort, Stimmung und Grund.

// Speicherteil „Voices“, fehlt bis zur ersten Stimme.
public sealed class VoiceBook  // ↳ Stimmen der letzten Wochen.
{  // ↳ Beginn von VoiceBook
    public List<VoiceNote> Notes=[];  // ↳ Nach Tagen geordnet, je Haushalt, Ware, Ort und Tag höchstens eine Stimme.
}  // ↳ Ende von VoiceBook

// Wochenblick einer Ware: Stimmen je Gruppe in dieser und in der vorigen Woche, dazu die jüngsten Stimmen mit Satz.
public sealed record VoiceWeek(string K,int[] Now,int[] Before,IReadOnlyList<(VoiceNote Note,string Text)> Recent)  // ↳ Unveränderlicher Blick.
{  // ↳ Beginn von VoiceWeek
    public bool Empty=>Now.Sum()+Before.Sum()==0;  // ↳ Zu dieser Ware gab es in beiden Wochen keine Stimme.
}  // ↳ Ende von VoiceWeek

public static class VoiceTable  // ↳ Tabelle und feste Werte der Kundenstimmen.
{  // ↳ Beginn von VoiceTable
    public const string Stand="stand",Door="tuer",Both="beide",None="-",Everyone="alle";  // ↳ Orte, kein besonderer Grund und Sätze für alle Häuser.
    public const int Longest=60,Days=HouseholdBook.Days,Cap=512;  // ↳ Höchstlänge eines Satzes, zwei Wochen im Blick, Obergrenze der Einträge.
    public const int Fresh=85,Stale=50,Close=95;  // ↳ Frische in Prozent für „frisch“ und „alt“, Anteil der Grenze für „knapp“.
    public const double Far=32;  // ↳ Ab so vielen Metern Fußweg zählt der Weg als Grund.
    public static readonly string[] StandMoods=["gern","guenstig","knapp","happig","teuer","markt","wucher","etat","satt"];  // ↳ Stimmungen am Hofstand.
    public static readonly string[] DoorMoods=["gern","tuer","knapp","etat","satt"];  // ↳ Stimmungen an der Haustür.
    public static readonly string[] Lifts=["siegel","liebling","geschmack","stamm","vertrauen","frisch","nachfrage"];  // ↳ Zuschläge in fester Folge, bei Gleichstand zählt der frühere.
    public static readonly string[] Drags=["vorsicht","vorrat","alt","weg"];  // ↳ Abschläge in fester Folge.
    public static readonly string[] DoorLifts=["siegel","liebling","geschmack","stamm","vertrauen"];  // ↳ Zuschläge, die der Aufschlag der Dorfrunde kennt.
    public static readonly string[] Houses=["inn","mill","cafe","market"];  // ↳ Gasthof, Mühle, Café und Marktstand der Haushalte 2 bis 5.
    public static readonly string[] Groups=["zufrieden","knapp","zu teuer","ohne Bedarf"];  // ↳ Gruppen im Wochenblick.
    public static string HouseOf(int id)=>id is >=2 and <=5?Houses[id-2]:"";  // ↳ Haus zum Haushalt, leer für andere Personen.
    public static int Group(string mood)=>mood switch{  // ↳ Gruppe einer Stimmung.
        "gern" or "guenstig" or "tuer"=>0,"knapp" or "happig"=>1,"teuer" or "markt" or "wucher" or "etat"=>2,_=>3};  // ↳ Kauf gern, Kauf an der Grenze, zu teuer, kein Bedarf.
    public static IReadOnlyList<string> Moods(string way)=>way==Door?DoorMoods:StandMoods;  // ↳ Stimmungen eines Orts.
    // Gründe, die zu einer Stimmung passen. Ohne Eintrag gilt nur „-“.
    public static IReadOnlyList<string> Causes(string way,string mood)=>(way,mood) switch{  // ↳ Feste Zuordnung.
        (Stand,"gern" or "guenstig" or "happig")=>Lifts,  // ↳ Beim Kauf nennt der Haushalt den stärksten Zuschlag.
        (Stand,"knapp")=>[..Lifts,..Drags],  // ↳ An der Grenze den stärksten Zu- oder Abschlag.
        (Stand,"teuer" or "markt")=>Drags,  // ↳ Beim Verzicht den stärksten Abschlag.
        (Door,"gern" or "tuer")=>DoorLifts,  // ↳ An der Haustür die Zuschläge der Dorfrunde.
        (Door,"knapp")=>["vorsicht"],  // ↳ Ohne Aufschlag höchstens das Misstrauen.
        _=>[]};  // ↳ Wucher, Etat und Vorrat ohne eigenen Grund.
    static IReadOnlyList<VoiceLine>? all;  // ↳ Einmal gelesen, danach unverändert.
    public static IReadOnlyList<VoiceLine> All=>all??=Read();  // ↳ Alle Sätze in der Folge der Datei.
    // Sätze für Ort, Stimmung, Grund und Haus. Fehlt ein Satz für den Grund, gelten die Sätze ohne Grund.
    public static IReadOnlyList<VoiceLine> Candidates(string way,string mood,string cause,string house){  // ↳ Auswahl ohne Zufall.
        bool Fits(VoiceLine l,string c)=>(l.Way==way||l.Way==Both)&&l.Mood==mood&&l.Cause==c&&(l.House==house||l.House==Everyone);  // ↳ Passt die Zeile zur Lage?
        var lines=All.Where(l=>Fits(l,cause)).ToArray();  // ↳ Zuerst die Sätze mit Grund.
        return lines.Length>0||cause==None?lines:All.Where(l=>Fits(l,None)).ToArray();  // ↳ Sonst die Sätze ohne Grund.
    }  // ↳ Ende von Candidates
    // Wählt einen Satz nach dem festen Wurf. Die Tabelle hat für jeden Ort, jede Stimmung und jedes Haus Sätze ohne Grund.
    public static string Pick(string way,string mood,string cause,string house,uint roll){  // ↳ Satz zur Lage.
        var lines=Candidates(way,mood,cause,house);  // ↳ Passende Sätze.
        return lines.Count==0?"":lines[(int)(roll%(uint)lines.Count)].Text;  // ↳ Leer nur bei einer unbekannten Lage.
    }  // ↳ Ende von Pick
    // Liest Kundenstimmen.psv aus der Programmdatei und prüft jede Zeile. Ein Fehler hält das Spiel beim Start an.
    static List<VoiceLine> Read(){  // ↳ Tabelle in der Folge der Datei.
        using var stream=typeof(VoiceLine).Assembly.GetManifestResourceStream("Kundenstimmen.psv")!;  // ↳ Eingebettete Tabelle.
        using var file=new StreamReader(stream);  // ↳ Zeilenweise lesen.
        var list=new List<VoiceLine>();  // ↳ Gelesene Sätze.
        while(file.ReadLine() is {} raw){  // ↳ Jede Zeile der Tabelle.
            var line=raw.Trim();if(line.Length==0||line[0]=='#')continue;  // ↳ Leerzeilen und Erläuterungen überspringen.
            var a=line.Split('|');  // ↳ Felder der Zeile.
            if(a.Length!=5||a.Any(string.IsNullOrWhiteSpace))throw new InvalidDataException("Kundenstimmen · unvollständige Zeile "+line);  // ↳ Alle fünf Felder gefüllt.
            var row=new VoiceLine(a[0],a[1],a[2],a[3],a[4].Trim());  // ↳ Satz ohne Rand.
            if(!Valid(row))throw new InvalidDataException("Kundenstimmen · ungültige Zeile "+line);  // ↳ Ort, Stimmung, Grund, Haus und Satz prüfen.
            if(list.Any(l=>l.Text==row.Text))throw new InvalidDataException("Kundenstimmen · doppelter Satz "+row.Text);  // ↳ Jeder Satz kommt nur einmal vor.
            list.Add(row);  // ↳ Zeile übernehmen.
        }  // ↳ Ende der Zeilen
        foreach(var way in new[]{Stand,Door})foreach(var mood in Moods(way))foreach(var house in Houses)  // ↳ Jede Lage braucht Sätze ohne Grund.
            if(!list.Any(l=>(l.Way==way||l.Way==Both)&&l.Mood==mood&&l.Cause==None&&(l.House==house||l.House==Everyone)))  // ↳ Sonst bliebe die Stimme stumm.
                throw new InvalidDataException($"Kundenstimmen · kein Satz für {way} {mood} {house}");  // ↳ Fehlende Grundsätze halten den Start an.
        return list;  // ↳ Geprüfte Tabelle.
    }  // ↳ Ende von Read
    // Gültig sind bekannte Orte, Stimmungen, Gründe und Häuser und ein kurzer Satz ohne Ziffern, Euro und Anführungszeichen.
    static bool Valid(VoiceLine l){  // ↳ Prüfung einer Zeile.
        string[] ways=l.Way==Both?[Stand,Door]:[l.Way];  // ↳ Beide Orte oder einer.
        if(l.Way is not (Stand or Door or Both)||ways.Any(w=>!Moods(w).Contains(l.Mood)))return false;  // ↳ Die Stimmung gibt es an jedem genannten Ort.
        if(l.Cause!=None&&ways.Any(w=>!Causes(w,l.Mood).Contains(l.Cause)))return false;  // ↳ Der Grund passt an jedem genannten Ort zur Stimmung.
        if(l.House!=Everyone&&!Houses.Contains(l.House))return false;  // ↳ Bekanntes Haus.
        var t=l.Text;  // ↳ Der Satz selbst.
        return t.Length>=10&&t.Length<=Longest&&(t[^1] is '.' or '!' or '?')&&!t.Any(char.IsDigit)&&  // ↳ Kurz, mit Satzzeichen am Ende, ohne Ziffern.
            !t.Contains('€')&&!t.Contains('"')&&!t.Contains('„')&&!t.Contains('“');  // ↳ Ohne Eurozeichen und eigene Anführungszeichen, die setzt die Anzeige.
    }  // ↳ Ende von Valid
}  // ↳ Ende von VoiceTable

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Stimmen der Kundschaft.
{  // ↳ Beginn von Valley
    const int VoiceChannel=0x5354494D;  // ↳ Eigener Kanal „STIM“, damit keine andere Ziehung sich verschiebt.

    // Stimme eines Haushalts zu seinem Gebot am Hofstand. ask ist der Stückpreis des Hofs, 0 ohne Vorgabe: Dann zahlt jeder
    // Haushalt sein eigenes Gebot. Ohne Weg zum Stand sagt der Haushalt nichts.
    public CustomerVoice? StandVoice(StandBid bid,string k,int q,int n,decimal ask){  // ↳ Liest nur, bucht nichts.
        if(bid.Person is <2 or >5||bid.Reason=="Kein Zugang"||!Produce(k)||q is <0 or >2||n<1||ask<0)return null;  // ↳ Nur Haushalte mit Weg zum Stand.
        decimal price=ask>0?ask:bid.Limit,market=Game.Value(k,q,n),paid=price*n;  // ↳ Stückpreis, Marktwert und Betrag der ganzen Ladung.
        bool dear=market>0&&paid*100>=market*DearShare,fair=paid*100<=market*FairShare;  // ↳ Dieselben Schwellen wie beim Gedächtnis der Haushalte (BP-083.05).
        string mood=bid.Reason=="Vorrat reicht"?"satt":bid.Reason=="Etat zu klein"||price<=0?"etat":  // ↳ Kein Bedarf oder zu wenig Geld in der Kasse.
            bid.Reason!=""||price>bid.Limit?(dear?"wucher":paid>market?"markt":"teuer"):  // ↳ Verzicht, je nach Abstand zum Marktwert.
            dear?"happig":fair?"guenstig":price*100>=bid.Limit*VoiceTable.Close?"knapp":"gern";  // ↳ Kauf, je nach Marktwert und Abstand zur Grenze.
        var allowed=VoiceTable.Causes(VoiceTable.Stand,mood);  // ↳ Gründe, die zur Stimmung passen.
        string cause=Strongest(StandParts(bid).Where(p=>allowed.Contains(p.Cause)));  // ↳ Der stärkste davon.
        return new(bid.Person,k,VoiceTable.Stand,mood,cause,VoiceText(VoiceTable.Stand,mood,cause,bid.Person,k,F.Day));  // ↳ Stimme mit Satz.
    }  // ↳ Ende von StandVoice
    // Stimmen aller Haushalte zu einem Angebot am Hofstand, in der Folge der Gebote. Für Proben und die Anzeige.
    public IReadOnlyList<CustomerVoice> StandVoices(int id,string k,int q,int n,decimal ask)=>  // ↳ Dieselbe Gebotsrechnung wie der Preisvergleich.
        [..Bids(id,k,q,n,ask).Select(b=>StandVoice(b,k,q,n,ask)).OfType<CustomerVoice>()];  // ↳ Ohne Haushalte ohne Weg zum Stand.
    // Zu- und Abschläge eines Gebots in Prozentpunkten, aus denselben Werten und Formeln wie das Gebot selbst.
    static IEnumerable<(string Cause,int Points)> StandParts(StandBid b){  // ↳ Punkte je Grund, nur positive zählen.
        int Basic(int fresh,int stored,double metres)=>StandPricing.Basic(fresh,b.Likes,b.Units,stored,metres);  // ↳ Grundgebot mit geändertem Einfluss.
        int now=Basic(b.Fresh,b.Supplies,b.Metres);  // ↳ Das tatsächliche Grundgebot.
        yield return ("siegel",b.Seal+b.Focus);  // ↳ Schausiegel und Schwerpunkt des Hofs.
        yield return ("liebling",b.Likes);  // ↳ Aufschlag für die Lieblingsware.
        yield return ("geschmack",b.Taste);  // ↳ Geschmack einer eigenen Sorte.
        yield return ("stamm",b.Loyal);  // ↳ Stufe im Kundenbuch.
        yield return ("vertrauen",Math.Max(0,b.Trust)+Math.Max(0,b.Memory));  // ↳ Vertrauen und gute Erinnerungen.
        yield return ("frisch",b.Fresh>=VoiceTable.Fresh?now-Basic(0,b.Supplies,b.Metres):0);  // ↳ Was die Frische gegenüber welker Ware bringt.
        yield return ("nachfrage",b.DemandBoost);  // ↳ Heute gefragte Ware.
        yield return ("vorsicht",Math.Max(0,-b.Trust)+Math.Max(0,-b.Memory));  // ↳ Misstrauen und schlechte Erinnerungen.
        yield return ("vorrat",Basic(b.Fresh,0,b.Metres)-now);  // ↳ Abschlag für dieselbe Ware im Haus.
        yield return ("alt",b.Fresh<VoiceTable.Stale?Basic(100,b.Supplies,b.Metres)-now:0);  // ↳ Was gegenüber ganz frischer Ware fehlt.
        yield return ("weg",b.Metres>=VoiceTable.Far?Basic(b.Fresh,b.Supplies,0)-now:0);  // ↳ Abschlag für den Fußweg zum Stand.
    }  // ↳ Ende von StandParts
    // Der Grund mit den meisten Punkten, bei Gleichstand der frühere. Ohne Punkte gilt „-“.
    static string Strongest(IEnumerable<(string Cause,int Points)> parts)=>  // ↳ Feste Wahl ohne Zufall.
        parts.Where(p=>p.Points>0).OrderByDescending(p=>p.Points).Select(p=>p.Cause).FirstOrDefault()??VoiceTable.None;  // ↳ Die Sortierung behält bei Gleichstand die Folge.

    // Stimme eines Haushalts an der Haustür zu einer Charge. reason ist der Grund aus DoorShares, leer bei einer Übergabe.
    internal CustomerVoice? DoorVoice(int id,Lot lot,string reason){  // ↳ Liest nur, bucht nichts. Auch für die Kernprobe.
        if(id is <2 or >5||!Produce(lot.K))return null;  // ↳ Nur die vier Haushalte und Waren aus eigener Erzeugung.
        string k=lot.K;int trust=TrustBonus(id),memory=MemoryPoints(id,k),premium=DoorPremium(id,k);  // ↳ Dieselben Werte wie im Aufschlag der Dorfrunde.
        string mood=reason is "Vorrat voll" or "Bedarf für heute gedeckt"?"satt":reason=="Etat zu klein"?"etat":  // ↳ Kein Bedarf oder zu wenig Geld.
            premium==0?"knapp":premium>=DoorFavorite?"gern":"tuer";  // ↳ Nach der Höhe des Aufschlags.
        (string Cause,int Points)[] parts=[("siegel",Seal(k)+Focus(k)),("liebling",Favorite(id,k)?DoorFavorite-DoorPlain:0),  // ↳ Zuschläge der Dorfrunde.
            ("geschmack",TastePercent(lot)),("stamm",Loyalty(id)),("vertrauen",Math.Max(0,trust)+Math.Max(0,memory)),  // ↳ Sorte, Kundenbuch und Vertrauen.
            ("vorsicht",Math.Max(0,-trust)+Math.Max(0,-memory))];  // ↳ Dazu Misstrauen und schlechte Erinnerungen.
        var allowed=VoiceTable.Causes(VoiceTable.Door,mood);  // ↳ Gründe zur Stimmung.
        string cause=Strongest(parts.Where(p=>allowed.Contains(p.Cause)));  // ↳ Der stärkste davon.
        return new(id,k,VoiceTable.Door,mood,cause,VoiceText(VoiceTable.Door,mood,cause,id,k,F.Day));  // ↳ Stimme mit Satz.
    }  // ↳ Ende von DoorVoice
    // Stimme an der Haustür für die Preisaufschlüsselung im Haushaltsbuch, zur dort gezeigten Charge oder zum Beispielstück.
    public CustomerVoice? DoorVoice(int id,string k,Lot? source=null){  // ↳ Liest nur, bucht nichts.
        if(id is <2 or >5||!Produce(k)||source!=null&&source.K!=k)return null;  // ↳ Unbekannte Haushalte, Waren oder eine fremde Charge.
        string reason=DoorShares(k).FirstOrDefault(s=>s.Household==id)?.Reason??"";  // ↳ Bedarf und Etat wie in der Nachfrage im Dorf.
        return DoorVoice(id,source??DoorLot(k,1),reason);  // ↳ Dieselbe Charge wie die Preisaufschlüsselung.
    }  // ↳ Ende von DoorVoice
    // Satz zur Stimme, fest aus Weltzahl, Tag, Haushalt, Ware und Ort. Derselbe Tag ergibt nach dem Laden denselben Satz.
    string VoiceText(string way,string mood,string cause,int id,string k,int day)=>  // ↳ Verbraucht keinen Zufallszug.
        VoiceTable.Pick(way,mood,cause,VoiceTable.HouseOf(id),Mix(Mix(S.Seed,VoiceChannel),unchecked(day*977+id*131+NameHash(k)*7+(way==VoiceTable.Door?3:0))));  // ↳ Eigener Wurf je Ort.

    // Stimme des Käufers bei der Zusage am Hofstand, vor der Bindung der Ware gerechnet, mit demselben Gebot wie der
    // Preisvergleich. Markt, Anfragen und Sträuße ohne Haushaltsgebot haben keine Stimme.
    CustomerVoice? SaleVoice(Trade t){  // ↳ Aufruf zu Beginn von StartSale.
        if(t.Request!=0||t.UnitPrice<=0||t.Buyer is <2 or >5||By(t.Stall) is not {Kind:"stand",Owner:0})return null;  // ↳ Nur Haushaltsgebote am eigenen Hofstand.
        return Bids(t.Stall,t.K,t.Q,t.Units,t.UnitPrice).FirstOrDefault(b=>b.Person==t.Buyer) is {} bid?StandVoice(bid,t.K,t.Q,t.Units,t.UnitPrice):null;  // ↳ Das Gebot des Käufers zum vereinbarten Stückpreis.
    }  // ↳ Ende von SaleVoice
    // Stimme bei der Übergabe an der Haustür zur Ware mit dem höchsten Betrag. Jede übergebene Ware kommt ins Stimmenbuch.
    CustomerVoice? HandoverVoices(int id,IEnumerable<ParcelLine> lines){  // ↳ Aufruf aus FreightStep vor der Buchung.
        CustomerVoice? first=null;  // ↳ Satz für die Meldung.
        foreach(var ware in lines.GroupBy(l=>FindLot(l.Lot)!.K).OrderByDescending(g=>g.Sum(l=>l.Value)).ThenBy(g=>g.Key,StringComparer.Ordinal)){  // ↳ Je Ware, die teuerste zuerst.
            var voice=DoorVoice(id,FindLot(ware.First().Lot)!,"");  // ↳ Stimme zur ersten Charge dieser Ware.
            NoteVoice(voice);first??=voice;  // ↳ Ins Stimmenbuch, die erste für die Meldung.
        }  // ↳ Ende der Waren
        return first;  // ↳ Stimme zur teuersten Ware oder null.
    }  // ↳ Ende von HandoverVoices
    // Merkt eine Stimme: je Haushalt, Ware, Ort und Tag zählt die letzte. Was älter als zwei Wochen ist, fällt dabei heraus.
    void NoteVoice(CustomerVoice? v){  // ↳ Nach der Zusage am Hofstand und bei der Übergabe an der Haustür.
        if(v==null)return;  // ↳ Ohne Stimme nichts zu merken.
        var book=S.Voices??=new();  // ↳ Das Buch entsteht mit der ersten Stimme.
        book.Notes.RemoveAll(n=>n.Day<=F.Day-VoiceTable.Days||n.Day==F.Day&&n.Household==v.Household&&n.K==v.K&&n.Way==v.Way);  // ↳ Alte Wochen und die frühere Stimme desselben Tages.
        book.Notes.Add(new(F.Day,v.Household,v.K,v.Way,v.Mood,v.Cause));  // ↳ Neueste Stimme hinten.
        if(book.Notes.Count>VoiceTable.Cap)book.Notes.RemoveRange(0,book.Notes.Count-VoiceTable.Cap);  // ↳ Höchstens die jüngsten Einträge.
    }  // ↳ Ende von NoteVoice
    // Satz einer Stimme für eine Meldung, mit Abstand und Anführungszeichen, leer ohne Stimme.
    internal static string Quoted(CustomerVoice? v)=>v is {Text.Length:>0}?$"   „{v.Text}“":"";  // ↳ Hängt den Satz an die Meldung an.

    // Wochenblick einer Ware: diese Woche sind die letzten sieben Tage mit heute, die vorige die sieben davor.
    public VoiceWeek VoicesOf(string k,int recent=3){  // ↳ Für den Dorfhandel im Hofbuch.
        int[] now=new int[VoiceTable.Groups.Length],before=new int[VoiceTable.Groups.Length];  // ↳ Zähler je Gruppe.
        var notes=S.Voices?.Notes.Where(n=>n.K==k&&n.Day>F.Day-VoiceTable.Days).ToArray()??[];  // ↳ Stimmen der beiden Wochen.
        foreach(var n in notes)(n.Day>F.Day-HouseholdBook.Week?now:before)[VoiceTable.Group(n.Mood)]++;  // ↳ Nach Woche und Gruppe zählen.
        var lines=notes.AsEnumerable().Reverse().Take(recent).Select(n=>(n,VoiceText(n.Way,n.Mood,n.Cause,n.Household,n.K,n.Day))).ToArray();  // ↳ Die jüngsten Stimmen mit ihrem Satz.
        return new(k,now,before,lines);  // ↳ Unveränderlicher Blick.
    }  // ↳ Ende von VoicesOf
    // Prüft das Stimmenbuch beim Laden: bekannte Haushalte, Waren, Orte, Stimmungen und Gründe, Tage bis heute in ihrer
    // Folge, je Haushalt, Ware, Ort und Tag eine Stimme und höchstens die Obergrenze.
    internal static bool ValidVoices(VoiceBook book,int day){  // ↳ Aufruf aus SnapshotRules.
        if(book.Notes is not {Count:>=1 and <=VoiceTable.Cap} notes)return false;  // ↳ Ein leeres Buch wird nicht gespeichert.
        for(int i=0;i<notes.Count;i++){  // ↳ Jeder Eintrag.
            var n=notes[i];  // ↳ Eintrag.
            if(n==null||n.Day<1||n.Day>day||i>0&&n.Day<notes[i-1].Day||n.Household is <2 or >5||n.K==null||!Produce(n.K))return false;  // ↳ Tag, Folge, Haushalt und Ware.
            if(n.Way is not (VoiceTable.Stand or VoiceTable.Door)||n.Mood==null||!VoiceTable.Moods(n.Way).Contains(n.Mood))return false;  // ↳ Ort und Stimmung.
            if(n.Cause!=VoiceTable.None&&!VoiceTable.Causes(n.Way,n.Mood).Contains(n.Cause))return false;  // ↳ Der Grund passt zur Stimmung.
        }  // ↳ Ende der Einträge
        return notes.DistinctBy(n=>(n.Day,n.Household,n.K,n.Way)).Count()==notes.Count;  // ↳ Je Haushalt, Ware, Ort und Tag nur eine Stimme.
    }  // ↳ Ende von ValidVoices
}  // ↳ Ende von Valley
