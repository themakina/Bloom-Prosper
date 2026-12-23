using Bloom;  // ↳ Nutzt Stimmen und Wochenblick aus dem Kern.
using Godot;  // ↳ Nutzt Farben und Linien von Godot.
namespace Tal;  // ↳ Ordnet die Anzeige dem Tal zu.

// Stimmen der Kundschaft im Client (BP-066.13). Die Sätze stehen an den Kundengeboten des Hofstands, in der
// Preisaufschlüsselung an der Haustür und im Dorfhandel unter dem Preisverlauf. Die Anzeige liest nur aus dem Kern
// und bucht nichts: Satz, Stimmung und Grund kommen aus derselben Rechnung wie Gebot und Haustürpreis.
public partial class Hud  // ↳ Ergänzt die Fenster um die Stimmen.
{  // ↳ Beginn von Hud
    bool voiceView;  // ↳ Reiter „Stimmen zum Preis“ im Dorfhandel statt der Meldungen aus dem Dorf.
    internal bool VoiceView=>voiceView;  // ↳ Für die Clientprobe.
    internal VoiceWeek? VoiceShown {get;private set;}  // ↳ Zuletzt gezeigter Wochenblick, für die Clientprobe.
    internal IReadOnlyList<string> VoiceRows {get;private set;}=[];  // ↳ Die gezeigten Zeilen mit Tag, Haushalt und Satz.
    internal CustomerVoice? DoorHeard {get;private set;}  // ↳ Satz an der Haustür zur gezeigten Charge, mit dem Preis neu gerechnet.

    // Farbe eines Satzes auf hellem Grund: zufrieden grün, knapp dunkel, zu teuer rostrot, ohne Bedarf blass.
    static Color VoiceInk(int group)=>group switch{0=>Green,1=>Ink,2=>Rust,_=>Fade};  // ↳ Dieselben Farben an Karte, Haustür und im Dorfhandel.

    // Öffnet den Dorfhandel mit dem Reiter „Stimmen zum Preis“, auf Wunsch für eine bestimmte Ware.
    internal void OpenVoices(string? k=null){  // ↳ Einstieg aus der Hofsuche und für die Clientprobe.
        App.Open("village");dealView=false;voiceView=true;  // ↳ Der Dorfhandel beginnt sonst mit den Meldungen aus dem Dorf.
        if(k!=null&&Valley.Produce(k))ChartGood(k);  // ↳ Preisverlauf und Stimmen zu derselben Ware.
    }  // ↳ Ende von OpenVoices

    // Zwei Reiter unter dem Preisverlauf, ersetzen die frühere Überschrift „Aus dem Dorf“.
    void VillageTabs(){  // ↳ Aufruf aus VillageMarket.
        ChoiceButton(841,569,166,40,"Aus dem Dorf",()=>voiceView=false,!voiceView,size:16,control:"Dorf Meldungen",  // ↳ Die bisherigen Meldungen.
            advice:"Die letzten Anfragen und Übergaben im Dorf.");  // ↳ Hinweis am Zeiger.
        ChoiceButton(1015,569,206,40,"Stimmen zum Preis",()=>voiceView=true,voiceView,size:16,control:"Dorf Stimmen",  // ↳ Was die Haushalte zur gewählten Ware sagten.
            advice:"Was die Haushalte in den letzten zwei Wochen am Hofstand und an der Haustür zum Preis dieser Ware sagten.");  // ↳ Hinweis am Zeiger.
    }  // ↳ Ende von VillageTabs

    // Wochenblick einer Ware: Zahl der Stimmen je Gruppe in dieser und der vorigen Woche, darunter die jüngsten Sätze.
    void VillageVoices(string k){  // ↳ Aufruf aus VillageMarket, wenn der Reiter gewählt ist.
        var week=V.VoicesOf(k);VoiceShown=week;  // ↳ Liest das Stimmenbuch, ändert nichts.
        if(week.Empty){  // ↳ Noch keine Stimme zu dieser Ware in den letzten zwei Wochen.
            VoiceRows=[];  // ↳ Keine Zeilen.
            Hint($"Noch keine Stimmen zu {Product(k)}. Verkaufe am Hofstand oder liefere an die Haustür. Dann sagen die Haushalte, was sie vom Preis halten.",841,640,510,Fade,17,24);  // ↳ Erklärt den Weg zur ersten Stimme.
            return;  // ↳ Ohne Tabelle.
        }  // ↳ Ende der leeren Ansicht
        const float cell=86;float[] cx=[1001,1091,1181,1271];  // ↳ Vier Spalten bis zum rechten Rand bei 1357.
        for(int g=0;g<VoiceTable.Groups.Length;g++)T(VoiceTable.Groups[g],cx[g],624,cell,14,Fade,true);  // ↳ Kopf: zufrieden, knapp, zu teuer, ohne Bedarf.
        T("Diese Woche",841,648,150,16,Ink);T("Vorige Woche",841,672,150,16,Fade);  // ↳ Die letzten sieben Tage und die sieben davor.
        for(int g=0;g<VoiceTable.Groups.Length;g++){  // ↳ Je Gruppe zwei Zahlen.
            T(week.Now[g].ToString(),cx[g],648,cell,17,week.Now[g]>0?VoiceInk(g):Fade,true);  // ↳ Diese Woche in der Farbe der Gruppe.
            T(week.Before[g].ToString(),cx[g],672,cell,16,Fade,true);  // ↳ Vorige Woche blass zum Vergleich.
        }  // ↳ Ende der Spalten
        DrawLine(new(841,688),new(1357,688),Line,1);  // ↳ Trennt Zahlen und Sätze.
        var rows=new List<string>();float y=708;  // ↳ Drei Sätze zu je 23 Punkten, der letzte endet vor 765.
        foreach(var (note,text) in week.Recent){  // ↳ Die jüngste Stimme zuerst.
            string row=$"Tag {note.Day} · {S.People[note.Household].Name}: „{text}“";  // ↳ Tag, Haushalt und Satz.
            T(row,841,y,516,15,VoiceInk(VoiceTable.Group(note.Mood)));rows.Add(row);y+=23;  // ↳ In der Farbe der Gruppe.
        }  // ↳ Ende der Sätze
        VoiceRows=rows;  // ↳ Für die Clientprobe.
    }  // ↳ Ende von VillageVoices
}  // ↳ Ende von Hud
