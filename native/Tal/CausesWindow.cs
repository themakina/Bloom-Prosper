using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Ursachen für Güte und Ertrag im Hofbuch (BP-091.07, erste Stufe). Links die bepflanzten Beete, die größten Verluste
// zuerst, rechts die Einflüsse des gewählten Beets mit Wirkung und Empfehlung. Alles stammt aus Valley.CausesOf, also
// aus derselben Rechnung wie Wachstum und Ernte. Die Seite zeigt nur und ändert nichts. Der Reiter Betrieb zeigt die
// Warum-Fragen zum ganzen Hof (BP-091.08, QuestionsWindow.cs).
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal const int CausesTab=10;  // ↳ Initialisiert CausesTab mit 10
    int causeBed;  // ↳ Legt causeBed vom Typ int an
    (int Revision,int Day,int Minute) causeStamp=(-1,0,0);  // ↳ Initialisiert causeStamp mit (-1,0,0)
    IReadOnlyList<BedCauses> causeList=[];  // ↳ Initialisiert causeList mit []
    BedCauses? weatherPage;  // ↳ Eine Wetterseite gehört nur zu dieser Berechnung des gewählten Beets.
    internal BedCauses? ShownWeather {get;private set;}  // ↳ Der tatsächlich gezeichnete Beleg bleibt für die Bedienprobe prüfbar.
    internal void OpenCauses(){OpenReview(CausesTab);causeMode=0;weatherPage=null;}  // ↳ Der normale Einstieg führt zur Summenrechnung.

    static string Signed(int n,string unit)=>(n>0?"+":"−")+Math.Abs(n)+" "+unit;  // ↳ Signed liefert (n>0?"+":"−")+Math.Abs(n)+" "+unit

    void WeatherCauses(BedCauses bed){  // ↳ Die gezählten Nächte und Treffer stammen aus dem Pflanzenverlauf.
        ShownWeather=bed;  // ↳ Die Bedienprobe vergleicht diese Rechnung mit dem Kern.
        static string Effect(int grade,int loss)=>$"Güte {grade}   ·   Stück {(-loss)}";  // ↳ Keine negativen Nullen für unveränderte Werte.
        float y=272;  // ↳ Vier Einflüsse finden auch bei vergrößerter Schrift Platz.
        T("Einzeln betrachtet",870,y,467,17,Green);  // ↳ Einzelschäden sind keine zusätzlichen Ernteabzüge.
        foreach(var w in bed.Weather){  // ↳ Höchstens vier belegte Witterungsfolgen.
            y+=35;T($"{w.Label} · {w.Count} {w.Measure}",870,y,467,17,Ink);  // ↳ Historische Zähler von einer aktuellen Diagnose trennen.
            T(Effect(w.Grade,w.Missing),870,y+24,467,16,Rust);  // ↳ Getrennte Werte erlauben auch reinen Güteverlust.
            T(w.Advice,870,y+47,467,15,Fade,false,true);y+=50;  // ↳ Kurze, vorbeugende Maßnahme am Eintrag.
        }  // ↳ Ende des Einzelvergleichs.
        y+=72;T("Angerechnet aus Wetter",870,y,467,17,Green);  // ↳ Die Hauptrechnung enthält nur diesen gemeinsamen Anteil.
        T(Effect(bed.WeatherGrade,bed.WeatherLoss),870,y+25,467,17,Ink);  // ↳ Stärkere Pflanzenschäden können den Mengenanteil verdrängen.
        T("Je Wert zählt nur der stärkste Abzug.",870,y+52,467,15,Fade);  // ↳ Gleichstand nicht als Summe lesen.
        if(bed.Weather.Any(w=>w.Missing>bed.WeatherLoss))T("Andere Pflanzenschäden kosten mehr Stück.",870,y+75,467,15,Fade,false,true);  // ↳ Die Null bei überlagerten Wetterfolgen erklären.
        T("Vor Zucht, Gütegrenzen, Mindest- und Teilernte. Schutz hilft nur bei künftigen Ereignissen.",263,786,1074,15,Fade);  // ↳ Die wirksame Endmenge steht weiterhin über der Rechnung.
    }  // ↳ Ende des Wettervergleichs.
    void CausesWindow()  // ↳ Definiert die Aktion CausesWindow
    {  // ↳ Beginn von CausesWindow
        ShownWeather=null;  // ↳ Ein neues Bild darf keine Belege aus einer anderen Ansicht melden.
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Ursachen");  // ↳ Ruft Modal auf
        bool business=causeMode==1&&!fromHarvestCalendar;  // ↳ Aus dem Ernteplan kommt immer ein Beet.
        TabButton(441,111,120,43,"Beete",()=>causeMode=0,!business,size:16,control:"Ursachen Beete",advice:"Was Güte und erwartete Ernte jedes Beets bestimmt.");  // ↳ Reiter der Beete.
        TabButton(567,111,120,43,"Betrieb",()=>{causeMode=1;fromHarvestCalendar=false;},business,size:16,control:"Ursachen Betrieb",  // ↳ Reiter der Warum-Fragen.
            advice:"Warum-Fragen zu Ergebnis, Warenwert, Kundschaft, Personal, Bewässerung, Liefervertrag, Lager und Kühlstrom.");  // ↳ Nennt die Fragen.
        if(fromHarvestCalendar)LinkButton(781,111,160,43,"Ernteplan",()=>{reviewTab=HarvestCalendarTab;fromHarvestCalendar=false;},control:"Zurück zum Ernteplan");  // ↳ Kehrt zum gewählten Tag und zur angezeigten Beetgruppe zurück.
        LinkButton(951,111,160,43,"Übersicht",()=>reviewTab=OverviewTab,control:"Ursachen Übersicht");  // ↳ Ruft LinkButton auf
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Ursachen Tagesbuch");  // ↳ Ruft LinkButton auf
        if(business){QuestionsWindow();return;}  // ↳ Die Fragen zum Betrieb haben eine eigene Seite.
        // Neu gerechnet nach jeder Änderung am Hof und jeder Spielminute, nicht in jedem Bild.
        var stamp=(V.Revision,F.Day,(int)F.Minutes);  // ↳ Initialisiert stamp mit (V.Revision,F.Day,(int)F.Minutes)
        if(stamp!=causeStamp){causeList=V.CropCauses();causeStamp=stamp;}  // ↳ Führt den Zweig aus, wenn stamp!=causeStamp
        var list=causeList;  // ↳ Initialisiert list mit causeList
        // Höchstens zehn Zeilen passen in die Liste. Bei mehr Beeten sagt der Kopf, dass die größten Verluste oben stehen.
        bool extra=list.Count>10&&causeBed>0&&list.Take(10).All(c=>c.Bed!=causeBed)&&list.Any(c=>c.Bed==causeBed);  // ↳ Hält ein aus dem Plan gewähltes Beet auch außerhalb der ersten zehn sichtbar.
        T(extra?"BEETE · 9 GRÖSSTE VERLUSTE UND AUSWAHL":list.Count>10?$"BEETE · 10 VON {list.Count}, DIE GRÖSSTEN VERLUSTE ZUERST":"BEETE",263,196,560,14,Green);  // ↳ Erläutert die zusätzliche Auswahl neben den größten Ertragsverlusten.
        if(list.Count==0){  // ↳ Führt den Zweig aus, wenn list.Count==0
            Hint("Noch kein Beet bepflanzt. Sobald etwas wächst, zeigt diese Seite, was Güte und Ernte jedes Beets bestimmt.",263,232,520,Fade,17,24);  // ↳ Ruft Hint auf
            T("Die Einflüsse stammen aus derselben Rechnung wie Wachstum und Ernte.",263,786,1074,15,Fade);  // ↳ Ruft T auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung list.Count==0
        BedCauses? chosen=null;  // ↳ Initialisiert chosen mit null
        foreach(var c in list)if(c.Bed==causeBed)chosen=c;  // ↳ Verarbeitet jedes c aus list
        chosen??=list[0];  // ↳ Setzt chosen nur dann auf list[0], wenn der Wert fehlt
        for(int k=0;k<Math.Min(10,list.Count);k++){  // ↳ Wiederholt den Schritt, solange k<Math.Min(10,list.Count)
            var c=extra&&k==9?chosen:list[k];  // ↳ Zeigt den gewählten Eintrag an letzter Stelle, wenn er sonst außerhalb der Liste läge.
            float y=220+k*54;  // ↳ Initialisiert y mit 220+k*54
            int bed=c.Bed;  // ↳ Initialisiert bed mit c.Bed
            ChoiceButton(263,y,150,44,$"Beet {bed}",()=>{causeBed=bed;weatherPage=null;},c==chosen,size:16,control:$"Ursachen Beet {bed}");  // ↳ Bei einer neuen Wahl zuerst die Rechnung zeigen.
            T($"{Valley.Content.Goods[c.Crop].Name} · Güte {Valley.Content.Quality[c.Grade]} · {c.Units} von {c.BaseUnits} Stück",427,y+13,390,16,Ink);  // ↳ Ruft T auf
            string worst="";  // ↳ Initialisiert worst mit ""
            foreach(var x in c.Causes)if(x.Grade<0||x.Units<0){worst=x.Label;break;}  // ↳ Verarbeitet jedes x aus c.Causes
            T(worst==""?"Kein Verlust":"Zuerst: "+worst,427,y+35,390,14,worst==""?Fade:Rust);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        DrawLine(new(840,190),new(840,770),Line,1.5f);  // ↳ Ruft DrawLine auf

        // Gewähltes Beet
        var name=Valley.Content.Goods[chosen.Crop].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[chosen.Crop].Name
        bool weather=ReferenceEquals(weatherPage,chosen);  // ↳ Nach einem Zustandswechsel keine veralteten Ursachen zeigen.
        if(chosen.Weather.Count>0){  // ↳ Die Auswahl erscheint nur für belegte Folgen.
            T($"BEET {chosen.Bed}",870,196,169,14,Green,false,true);  // ↳ Die Kultur steht weiterhin links am gewählten Beet.
            LinkButton(1050,184,117,40,weather?"Rechnung":"Wetter",()=>weatherPage=weather?null:chosen,size:16,control:"Ursachen Wetter",advice:"Wetterfolgen und ihre Anrechnung vergleichen.");  // ↳ Der gleiche Platz führt zur Rechnung zurück.
        }else T($"BEET {chosen.Bed} · {name.ToUpperInvariant()}",870,196,290,14,Green);  // ↳ Ohne Wetterfolgen bleibt der bisherige Titel stehen.
        int pick=chosen.Bed;  // ↳ Initialisiert pick mit chosen.Bed
        LinkButton(1177,184,160,40,"Pflanzenverlauf",()=>{OpenNature(V.By(pick));climateTab=1;},size:16,control:"Ursachen Pflanzenverlauf");  // ↳ Ruft LinkButton auf
        T($"Güte {Valley.Content.Quality[chosen.Grade]} · erwartete Ernte {chosen.Units} Stück",870,232,467,20,Ink,false,true);  // ↳ Ruft T auf
        if(weather){WeatherCauses(chosen);return;}  // ↳ Nur die rechte Spalte wechselt zur Einzelwirkung.
        float row=272;  // ↳ Initialisiert row mit 272
        // Platz bis zur Summenzeile: zwei Grundzeilen und je Einfluss eine Zeile, mit Empfehlung höher. Reicht er nicht,
        // behalten nur Verluste ihre Empfehlung, notfalls keine Zeile.
        int shown=0,losses=0;  // ↳ Legt shown, losses vom Typ int an
        foreach(var x in chosen.Causes){if(x.Grade!=0)shown++;if(x.Units!=0)shown++;if(x.Grade<0)losses++;if(x.Units<0)losses++;}  // ↳ Verarbeitet jedes x aus chosen.Causes
        const float room=752-272-68;  // ↳ Initialisiert room mit 752-272-68
        int advise=shown*46<=room?2:shown*30+losses*16<=room?1:0;  // ↳ Initialisiert advise mit je nach shown*46<=room entweder 2 oder shown*30…
        void Row(string label,string effect,string advice,Color tone,bool loss){  // ↳ Definiert die lokale Funktion Row
            T(label,870,row,300,17,Ink);  // ↳ Ruft T auf
            T(effect,1180,row,157,17,tone,false,false,true);  // ↳ Ruft T auf
            bool told=advice!=""&&(advise==2||advise==1&&loss);  // ↳ Initialisiert told mit advice!=""&&(advise==2||advise==1&&loss)
            if(told)T(advice,870,row+21,467,14,Fade);  // ↳ Ruft T auf, falls told
            row+=told?46:30;  // ↳ Ergänzt row um told?46:30
        }  // ↳ Ende von Row
        Row($"Grundgüte {Valley.Content.Quality[1]}","","",Ink,false);  // ↳ Ruft Row auf
        foreach(var x in chosen.Causes)if(x.Grade!=0)Row(x.Label,Signed(x.Grade,"Güte"),x.Advice,x.Grade<0?Rust:Green,x.Grade<0);  // ↳ Verarbeitet jedes x aus chosen.Causes
        row+=8;  // ↳ Ergänzt row um 8
        Row($"Grundertrag {chosen.BaseUnits} Stück","","",Ink,false);  // ↳ Ruft Row auf
        foreach(var x in chosen.Causes)if(x.Units!=0)Row(x.Label,Signed(x.Units,"Stück"),x.Advice,x.Units<0?Rust:Green,x.Units<0);  // ↳ Verarbeitet jedes x aus chosen.Causes
        T($"Ergibt Güte {Valley.Content.Quality[chosen.Grade]} und {chosen.Units} Stück, wie Wachstum und Ernte rechnen.",870,Math.Min(row+8,752),467,15,Fade);  // ↳ Ruft T auf
        T("Die Einflüsse stammen aus derselben Rechnung wie Wachstum und Ernte. Grenzen der Güte und die Mindesternte stehen als eigene Zeile.",263,786,1074,15,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von CausesWindow
}  // ↳ Ende von Hud
