using Godot;  // ↳ Nutzt Farben von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-088.01 · Seitenfenster „Dorfkalender“: der heutige Termin im Dorf, die nächsten zwei Wochen und das nächste
// Jahreszeitenfest. Das Fenster rechnet nichts selbst. Termine, Herkunft, Gästetag und gefragte Waren stammen aus
// VillageEvents.cs. Einstiege: die Hofpost zu Markttag und Wanderhändler, die Zeile „Dorfleben“ im Talboten und die Hofsuche.
// BP-088.07 · Ohne Termin zeigt das Fenster den Ausblick auf das nächste Jahreszeitenfest (Valley.FeastLine), am Fest
// selbst nennen Herkunft und letzte Zeile die Form und ihren Anlass (VillageFeasts.cs).
public partial class Hud  // ↳ Ergänzt die Bedienung um den Dorfkalender.
{  // ↳ Beginn von Hud
    static readonly string[] dayShort=["Mo","Di","Mi","Do","Fr","Sa","So"];  // ↳ Kurznamen der Wochentage wie im Personalfenster.
    // Gemerkte Werte gelten je Hof, Hofstand, Tag und zehn Spielminuten, damit die Zahl der Haushalte beim Fest mitläuft.
    (Valley? World,int Revision,int Day,int Slot) calendarKey;  // ↳ Hofstand, zu dem die gemerkten Werte gehören.
    ValleyEventDate? calendarToday;  // ↳ Heutiger Termin oder null.
    IReadOnlyList<ValleyEventDate> calendarAhead=[];  // ↳ Kommende Termine in fester Folge, höchstens vier.
    int calendarGuests;  // ↳ Haushalte, die gerade beim heutigen Termin sind.
    internal IReadOnlyList<ValleyEventDate> CalendarRows=>calendarAhead;  // ↳ Für die Proben: die gezeigten kommenden Termine.
    string calendarOutlook="";  // ↳ Ausblick auf das nächste Jahreszeitenfest oder leer (BP-088.07).
    internal string CalendarOutlook=>calendarOutlook;  // ↳ Für die Proben: der gezeigte Ausblick.
    internal int CalendarOutlookLines=>Rows(calendarOutlook,Span,15).Count;  // ↳ Für die Proben: Zeilen des Ausblicks in der Breite des Fensters.
    // Hinweis ohne Termin und Platz darunter bis zur Trennlinie: Der Ausblick beginnt mit etwas Luft unter dem Hinweis.
    const string CalendarUse="Feste, Markttage und Besuche bringen Gäste von auswärts ins Dorf. Die Haushalte verdienen dann mehr und fragen bestimmte Waren stärker nach.";  // ↳ Nutzen der Termine.
    int OutlookTop=>304+Rows(CalendarUse,Span,15,true).Count*20+12;  // ↳ Erste Zeile des Ausblicks.
    internal int CalendarOutlookRoom=>Math.Max(1,(436-OutlookTop)/20+1);  // ↳ Zeilen bis zur Trennlinie, auch für die Proben.

    // Herkunft eines Termins in Worten.
    internal string EventOrigin(ValleyEventDate e)=>e.By switch{"fest"=>V.FeastOrigin(e),"leitung"=>"Geplant von der Spielleitung",_=>"Geplant vom Dorfrat"};  // ↳ Fest mit seiner Form (BP-088.07), Spielleitung oder Dorfrat.
    // BP-088.03 · Ein Termin der KI-Spielleitung nennt in der letzten Zeile ihren Anlass aus dem Verlauf statt des Schmucks.
    // BP-088.07 · Ein großes, stilles oder dankendes Fest nennt dort den Anlass seiner Form.
    internal string EventNote(ValleyEventDate e)=>e.By=="leitung"&&V.DirectorPlanned(e.Key,e.Start) is {} plan?"Anlass: "+plan.Reason:V.FeastNote(e)??e.Spec.Look;  // ↳ Ohne Eintrag, etwa nach einer älteren Planung, bleibt der Schmuck.
    // BP-088.03 · Fußzeile: wer plant und, bei der Spielleitung, was sie morgen früh einträgt.
    internal string CalendarPlanner(){  // ↳ Eine Zeile über den Rückwegen.
        if(!V.EventsLed)return $"Es plant der Dorfrat, jeden Morgen für {Valley.EventPlanAhead} Tage später.";  // ↳ Wie bisher.
        if(!V.DirectorOn||V.DirectorNext is not {} next)return "Es plant die Spielleitung.";  // ↳ Noch ohne Auswahl oder von außen geführt.
        string who=V.Director is {ByModel:true}?"Das lokale Modell":"Die Spielleitung";  // ↳ Nennt das Modell, wenn es die Kernwahl geändert hat.
        return next.Key==DirectorOption.None?who+" plant gerade keinen Termin.":  // ↳ Die Ruhe ist auch eine Wahl.
            $"{who} plant: {Valley.EventSpec(next.Key)!.Name} an Tag {next.Start}";  // ↳ Wahl des Tages, morgen früh im Kalender; das Modell darf sie bis dahin einmal ändern.
    }  // ↳ Ende von CalendarPlanner
    // Wochentag und Tag, etwa „Fr, Tag 19“.
    static string EventDay(int day)=>$"{dayShort[Valley.Weekday(day)]}, Tag {day}";  // ↳ Wochentag nach derselben Regel wie das Personal.
    // Zeitraum in Worten: „heute“, „morgen“, „in 3 Tagen“.
    string EventWhen(int day)=>day<=F.Day?"heute":day==F.Day+1?"morgen":$"in {day-F.Day} Tagen";  // ↳ Abstand zum heutigen Tag.
    // Breite eines Verweises, der links wie Fließtext beginnt: Pfeil, Beschriftung in der Schrift der Schaltflächen, etwas Luft.
    float LinkFit(string title,int size){  // ↳ Höchstens die Breite des Seitenfensters.
        int step=Botanical.LabelStep(size),shown=Math.Min(step+3,(int)Math.Round(step*StylePrefs.Text*.01f));  // ↳ Schriftgrad wie in Label.
        // Bei kleinerer Schrift bleibt die Breite für den Grundgrad, denn die Schaltfläche prüft den Platz des Pfeils in diesem Grad (BP-105.04).
        return Math.Min(Span,strong.GetStringSize(title,fontSize:Math.Max(step,shown)).X+29);  // ↳ 21 für den Pfeil und 8 Luft.
    }  // ↳ Ende von LinkFit
    // Öffnungszeit, etwa „8 bis 13 Uhr“.
    static string EventHours(VillageEventSpec s)=>$"{s.Open/60} bis {s.Close/60} Uhr";  // ↳ Alle Termine beginnen und enden zur vollen Stunde.
    static string Moved(ValleyEventDate e)=>e.Moved?"   ·   verlegt":"";  // ↳ Hinweis, wenn Regen den Termin verlegt hat (BP-088.04).

    void VillageCalendar(){  // ↳ Zeichnet das Seitenfenster.
        var key=((Valley?)V,V.Revision,F.Day,(int)F.Minutes/10);  // ↳ Hofstand dieses Bildes.
        if(calendarKey!=key){  // ↳ Neu lesen nur bei neuem Hofstand oder nach zehn Spielminuten.
            calendarKey=key;calendarToday=V.EventToday;  // ↳ Heutiger Termin.
            var ahead=V.EventsAhead(F.Day+1,F.Day+Valley.EventHorizon).Where(e=>e.Start>F.Day).ToList();  // ↳ Kommende Termine ohne den laufenden.
            if(ahead.Count<4&&V.NextFestival(F.Day+1) is {} fest&&ahead.All(e=>e.Start!=fest.Start))ahead.Add(fest);  // ↳ Das nächste Fest auch über zwei Wochen hinaus.
            calendarAhead=ahead.Take(4).ToArray();  // ↳ Höchstens vier Zeilen.
            calendarGuests=V.Buyers.Count(V.AtEvent);  // ↳ Dieselbe Auskunft wie im Inspektor.
            calendarOutlook=V.NextFestival(F.Day+1) is {} next?V.FeastLine(next.Start):"";  // ↳ Ausblick auf das nächste Fest (BP-088.07).
        }  // ↳ Ende von Bedingung calendarKey!=key
        Side($"Dorfleben   /   {EventDay(F.Day)}","Dorfkalender",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        if(!V.VillageLife){  // ↳ Ältere Ortsanlage ohne Dorfplatz.
            Hint("Feste, Markttage und Besuche gibt es auf Höfen mit dem neuen Dorfplatz. Beginne dafür einen neuen Hof.",Left,244,Span,Ink,17,23);  // ↳ Erklärt die Grenze.
            LinkButton(Left,676,Span,34,"Zum Talboten",()=>App.Open("paper"),size:15,control:"Zum Talboten");  // ↳ Rückweg zum Talboten.
            return;  // ↳ Mehr gibt es auf diesem Hof nicht.
        }  // ↳ Ende von Bedingung !V.VillageLife
        float project=LinkFit("Dorfprojekt",14),join=LinkFit("Mitmachen",14);  // ↳ Breite der Verweise mit Pfeil.
        T("Heute",Left,238,Span-project-join-16,15,Sub);  // ↳ Überschrift des heutigen Tages, rechts daneben die Wege zum Mitmachen und zum Dorfprojekt.
        LinkButton(Left+Span-project-8-join,219,join,28,"Mitmachen",()=>OpenFest(),size:14,control:"Zum Mitmachen",  // ↳ Weg zur Aufgabe des Jahreszeitenfests (BP-088.06), links neben dem Dorfprojekt.
            advice:V.FestToday is var (_,todayTask)?$"Heute beim {calendarToday?.Name}: {todayTask.Name}":V.FestNext is var (nextFeast,nextTask)?$"{nextFeast.Name} {EventWhen(nextFeast.Start)}: {nextTask.Name}":"Aufgaben an den Jahreszeitenfesten",across:true);  // ↳ Aufgabe vor dem Klick, ↗ hinüber.
        LinkButton(Left+Span-project,219,project,28,"Dorfprojekt",()=>OpenProject(),size:14,control:"Zum Dorfprojekt",  // ↳ Weg zu den Vorhaben des Dorfrats (BP-088.05), rechts über „Zeigen“.
            advice:V.ProjectNow is {} p?$"{p.Spec.Name}: {(p.Phase=="sammelt"?"Gaben vom Hof gesucht":p.Phase=="baut"?$"Einweihung an Tag {p.Ready}":$"Aufruf an Tag {p.Opens}")}":"Alle Vorhaben des Dorfrats sind eingeweiht.",across:true);  // ↳ Stand des Vorhabens vor dem Klick, ↗ hinüber.
        if(calendarToday is {} e){  // ↳ Heute ist ein Termin.
            T(e.Name,Left,270,Span-118,26,Ink,false,true);  // ↳ Name des Termins.
            var site=V.EventSite(e);  // ↳ Dorfplatz oder Gasthof.
            Button(Left+Span-112,253,112,34,"Zeigen",()=>App.Focus(site),size:16,control:"Termin zeigen",advice:$"Zeigt den {e.Spec.Spot} auf der Karte.");  // ↳ Führt die Kamera zum Ort, das Fenster bleibt offen. Platte ohne Pfeil, denn kein Weg in ein anderes Fenster (BP-105.05).
            string days=e.Spec.Days>1?$"   ·   Tag {F.Day-e.Start+1} von {e.Spec.Days}":"";  // ↳ Mehrtägige Termine nennen den laufenden Tag.
            T($"{e.Spec.Spot}   ·   {EventHours(e.Spec)}{days}{Moved(e)}",Left,300,Span,16,Ink);  // ↳ Ort, Zeiten und eine Verschiebung wegen Regen.
            T(EventOrigin(e),Left,322,Span,14,Fade);  // ↳ Herkunft des Termins.
            string wares=e.Wares.Count==0?"":$" Gefragt {(e.Wares.Count==1?"ist":"sind")} {Valley.WareList(e.Wares)}, Nachfrage {Valley.PushText(e.Spec.Push)}.";  // ↳ Gefragte Waren mit ihrem Schub.
            Paragraph($"Gäste von auswärts: Die Haushalte verdienen heute Abend {V.EventGuests(e.Spec)-100} % mehr.{wares}",Left,350,Span,Ink,3,15,20);  // ↳ Wirkung auf Lohn und Nachfrage in höchstens drei Zeilen, mit Blumenschmuck und Lichterketten der Dorfprojekte (BP-088.05).
            int minute=(int)F.Minutes;  // ↳ Uhrzeit für die Zeile zu den Gästen.
            string here=minute<e.Spec.Open?$"Die Haushalte kommen ab {e.Spec.Open/60} Uhr.":  // ↳ Vor Beginn.
                minute>=e.Spec.Close?"Für heute ist Schluss."+(F.Day<e.End?$" Morgen wieder ab {e.Spec.Open/60} Uhr.":""):  // ↳ Nach dem Ende, mehrtägige Termine nennen den nächsten Tag.
                $"{(F.Weather!="rain"?e.Spec.Place=="inn"?"Am Gasthof":"Auf dem Dorfplatz":V.Sheltered(e.Spec)?"Unter den Markthütten":"Wegen Regen im Gasthof")}: {calendarGuests} von {V.Buyers.Count()} Haushalten";  // ↳ Wer gerade da ist, bei Regen unter den Markthütten der Dorfprojekte statt im Gasthof (BP-088.05).
            T(here,Left,412,Span,15,Green);  // ↳ Laufende Lage beim Termin.
            T(EventNote(e),Left,432,Span,14,Fade);  // ↳ Schmuck und Stände, die man im Dorf sieht, oder der Anlass der Spielleitung.
        }else{  // ↳ Heute ist kein Termin.
            T("Heute ist kein Termin im Dorf.",Left,270,Span,19,Ink,false,true);  // ↳ Klare Auskunft.
            Hint(CalendarUse,Left,304,Span,Fade,15,20);  // ↳ Erklärt den Nutzen.
            if(calendarOutlook!="")Paragraph(calendarOutlook,Left,OutlookTop,Span,Ink,CalendarOutlookRoom,15,20);  // ↳ Ausblick auf das nächste Fest über der Trennlinie (BP-088.07).
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,450),new(Left+Span,450),Line,1);  // ↳ Trennt heute und die kommenden Termine.
        T("Nächste Termine",Left,470,Span,15,Sub);  // ↳ Überschrift der Liste.
        int y=496;  // ↳ Erste Zeile der Liste.
        foreach(var next in calendarAhead){  // ↳ Höchstens vier kommende Termine.
            T(EventDay(next.Start),Left,y,86,14,Sub);  // ↳ Wochentag und Tag.
            T(next.Name,Left+90,y,Span-180,17,Ink);  // ↳ Name des Termins.
            T(EventWhen(next.Start),Left+Span-90,y+2,90,14,Sub,right:true);  // ↳ Abstand rechtsbündig neben dem Namen.
            T($"{next.Spec.Spot}   ·   {EventHours(next.Spec)}{Moved(next)}",Left+90,y+19,Span-90,14,Fade);  // ↳ Ort, Zeiten und eine Verschiebung wegen Regen.
            y+=40;  // ↳ Nächste Zeile.
        }  // ↳ Ende von Schleife über calendarAhead
        if(calendarAhead.Count==0)Hint("In den nächsten zwei Wochen ist nichts geplant.",Left,y,Span,Fade,15,20);  // ↳ Leere Liste.
        T(CalendarPlanner(),Left,660,Span,14,Fade);  // ↳ Wer die wählbaren Termine plant und was als Nächstes kommt.
        LinkButton(Left,676,170,34,"Zum Talboten",()=>App.Open("paper"),size:15,control:"Zum Talboten");  // ↳ Rückweg zu Talbote und Marktbericht.
        LinkButton(Left+177,676,170,34,"Dorfschau",()=>OpenChronicle(4),size:15,control:"Dorfschau",advice:"Jedes Jahreszeitenfest beginnt mit der Dorfschau.");  // ↳ Weg zur Dorfschau in der Hofchronik.
    }  // ↳ Ende von VillageCalendar
}  // ↳ Ende von Hud
