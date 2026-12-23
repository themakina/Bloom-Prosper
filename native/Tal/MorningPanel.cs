using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    MorningRound? morning;  // ↳ Legt morning vom Typ MorningRound? an
    CareSettings care=new();  // ↳ Initialisiert care mit eine neue Instanz mit ()
    int[]? careArea;  // ↳ Legt careArea vom Typ int[]? an
    readonly HashSet<int> excludedBeds=[];  // ↳ Initialisiert excludedBeds mit []
    int careTab,careIndex;  // ↳ Legt careTab, careIndex vom Typ int an

    void OpenMorning(IEnumerable<int>? area=null,CareSettings? profile=null){  // ↳ Erlaubt einen reinen Gießentwurf aus der Zone ohne das gespeicherte Pflegeprofil zu ändern.
        careArea=area?.ToArray();  // ↳ Setzt careArea auf area?.ToArray()
        App.Open("morning");  // ↳ Ruft App.Open mit "morning" auf
        care=profile??V.MorningSettings;  // ↳ Die allgemeine Runde behält die am Hof gewählten Vorgaben.
        excludedBeds.Clear();  // ↳ Leert excludedBeds
        careTab=careIndex=stop=0;  // ↳ Setzt careTab auf careIndex=stop=0
        PickEstimate(0);  // ↳ Ruft PickEstimate mit 0 auf
        App.NoteTime=0;  // ↳ Setzt App.NoteTime auf 0
        RefreshMorning(care);  // ↳ Ruft RefreshMorning mit care auf
        if(morning is {Stops.Count:>0})FrameStops(morning.Stops);  // ↳ Ruft FrameStops mit morning.Stops auf, falls morning is {Stops.Count:>0}
        else App.GoHome();  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von OpenMorning

    // Only recalculate paths when the draft changes. The simulation pauses
    // while this panel is open and revalidates the draft on confirmation.
    void RefreshMorning(CareSettings options){  // ↳ Definiert die Aktion RefreshMorning
        if(careTab==4)careTab=0;  // ↳ Ein erneuerter Entwurf braucht vor der Bestätigung seine eigene Mengenprüfung.
        care=options;  // ↳ Setzt care auf options
        morning=V.PlanMorning(care,careArea,excludedBeds);  // ↳ Setzt morning auf V.PlanMorning(care,careArea,excludedBeds)
        stop=0;  // ↳ Setzt stop auf 0
        if(morning.Beds.Count>0){  // ↳ Führt den Zweig aus, wenn morning.Beds.Count>0
            careIndex=Math.Clamp(careIndex,0,morning.Beds.Count-1);  // ↳ Setzt careIndex auf den begrenzten Wert aus (careIndex,0,morning.Beds.Count-1)
            if(careTab==1)ShowMorningBed(morning.Beds[careIndex].Id);  // ↳ Ruft ShowMorningBed auf, falls careTab==1
        }  // ↳ Ende von Bedingung morning.Beds.Count>0
    }  // ↳ Ende von RefreshMorning

    void ShowMorningBed(int id){  // ↳ Definiert die Aktion ShowMorningBed
        if(morning==null||InvalidAmount("care.keep"))return;  // ↳ Beendet den Aufruf, falls morning==null||InvalidAmount("care.keep"…
        careTab=1;  // ↳ Setzt careTab auf 1
        careIndex=morning.Beds.TakeWhile(b=>b.Id!=id).Count();  // ↳ Setzt careIndex auf morning.Beds.TakeWhile(b=>b.Id!=id).Count(…
        stop=morning.Stops.TakeWhile(s=>s.Job.Id!=id).Count();  // ↳ Setzt stop auf morning.Stops.TakeWhile(s=>s.Job.Id!=id)…
        if(stop==morning.Stops.Count)stop=0;  // ↳ Setzt stop auf 0, falls stop==morning.Stops.Count
    }  // ↳ Ende von ShowMorningBed

    WaterArea? waterArea;  // ↳ Der direkte Flächenentwurf gehört ausschließlich zur geöffneten Ansicht.
    internal void ShowWaterArea(WaterArea offer){  // ↳ Die Kanne hat noch keine Arbeit vergeben.
        App.Open("morning");waterArea=offer;careTab=stop=0;App.NoteTime=0;  // ↳ Die Uhr bleibt bis zur Entscheidung stehen.
        PickEstimate(0);if(offer.Stops.Count>0)FrameStops(offer.Stops);  // ↳ Den realen Weg einschließlich Brunnen zeigen.
    }  // ↳ Ende des Einstiegs ohne Zone.
    void WaterAreaPanel(WaterArea p){  // ↳ Vor dem ersten Gang mit der Kanne die vollständigen Gaben prüfen.
        Side("Gießkanne   /   Fläche","Wasser aufteilen",581);  // ↳ Mehrere Ziele in einer direkten Markierung.
        var ids=p.Stops.Select(s=>s.Job.Id).ToHashSet();  // ↳ Nur vollständig geplante Ziele zählen.
        decimal water=p.Stops.Sum(s=>s.Applied);  // ↳ Die Gartenvorschau enthält den tatsächlichen Einsatz.
        string mode=p.Dose switch{0=>"Exakt bis Bedarf",decimal n=>Litres(n)+" je Beet",_=>p.Target==0?"Nach Bedarf":$"Ziel {p.Target} %"};  // ↳ Die gewählte Menge bleibt sichtbar.
        Box(Left,222,Span,92,Pine,12);  // ↳ Bekannte Zusammenfassung der Morgenrunde.
        T($"{ids.Count} von {p.Goals.Count} Zielen   ·   {mode}",Left+12,242,Span-24,16,Milk);  // ↳ Bereits versorgte oder reservierte Ziele zählen nicht mit.
        T($"Gewählt {Litres(p.Goals.Sum(g=>g.Litres))}   ·   frei {Litres(p.Available)}",Left+12,269,Span-24,16,Ice);  // ↳ Alle Gaben der verfügbaren Menge gegenüberstellen.
        T($"Vorrat {Litres(p.Supply)}   ·   Rücklage {Litres(p.Keep)}"+(p.Trough>0?$"   ·   Tränke {Litres(p.Trough)}":""),Left+12,294,Span-24,16,Sub);  // ↳ Wasser in der Kanne zählt zum Hofvorrat, das Wasser für die Tränken bleibt wie die Rücklage (BP-052.02).
        T("Kleine Gaben zuerst",Left,347,Span,20,Ink);  // ↳ Die Auswahlregel vor der Bestätigung zeigen.
        T($"Einsatz {Litres(water)}   ·   Rest {Litres(p.Supply-water)}",Left,382,Span,17,Green);  // ↳ Der Rest enthält die Rücklage.
        var next=p.Goals.First(g=>!ids.Contains(g.Job.Id));  // ↳ Mindestens eine gewählte Gabe passt nicht in den Vorrat.
        T($"Offen {p.Goals.Count-ids.Count}   ·   Ziel #{next.Job.Id} braucht {Litres(next.Litres)}",Left,415,Span,16,Rust);  // ↳ Keine Teilbewässerung am letzten Ziel versprechen.
        if(p.Stops.ElementAtOrDefault(stop) is {} leg){  // ↳ Ein Klick auf die Wegnummer zeigt die vorgesehene Einzelgabe.
            string kind=leg.Job.Tool=="roots"?"Baum":"Beet";  // ↳ Bäume behalten die vorgegebene Wurzelgabe.
            T($"Halt {stop+1}   ·   {kind} #{leg.Job.Id}   ·   {Litres(leg.Applied)}",Left,452,Span,17,Ink);  // ↳ Die Auswahl auf der Karte dem tatsächlichen Auftrag zuordnen.
            T($"{p.Stops.Sum(s=>s.Refills)} × Brunnen   ·   ca. {Math.Ceiling(p.Stops.Sum(s=>s.Minutes))} Min.",Left,484,Span,16,Ink);  // ↳ Nachfüllwege und Dauer der kleineren Runde zeigen.
        }  // ↳ Ohne vollständige Gabe gibt es noch keinen Weg.
        T(p.Block==""?"Nur ganze Gaben werden vorgemerkt.":p.Block,Left,520,Span,16,p.Block==""?Green:Rust);  // ↳ Eine leere oder nicht machbare Route klar erklären.
        if(V.Player.Jobs.Count!=0){  // ↳ Eine erneute Geste darf die laufende Liste nicht überschreiben.
            T($"Schon vorgemerkt {Litres(p.Planned)}",Left,459,Span,16,Ink);  // ↳ Den für die neue Auswahl fehlenden Anteil beziffern.
            Button(Left,550,Span,42,"Zum Arbeitsplan",()=>App.Open("jobs"),size:16,advice:"Prüfe die laufenden Aufträge vor einer neuen Auswahl.");  // ↳ Ein Abbruch bleibt eine eigene Entscheidung.
        }else if(V.CanPlanMorning&&p.Goals.All(g=>g.Job.Tool=="water"))Button(Left,550,Span,42,"Bedarf neu planen",()=>{  // ↳ Während eines angefangenen Schritts ist die direkte Flächenauswahl möglich, die Morgenrunde erst danach.
            waterArea=null;OpenMorning(p.Goals.Select(g=>g.Job.Id),new(CareWater.Bedarf,Weed:false,Keep:p.Keep,IncludeTrials:V.MorningSettings.IncludeTrials));  // ↳ An die vorhandene Morgenrunde ohne weitere Tätigkeiten anschließen.
        },size:16,advice:"Exakten Pflanzenbedarf prüfen und Rücklage im Profil ändern.");  // ↳ Bäume haben keine passende Beetrunde.
        CancelButton(Left,628,110,43,"Zurück",()=>App.SwitchTool("water"),size:16,control:"Fläche verwerfen");  // ↳ Zum unveränderten Werkzeug zurückkehren.
        Button(Left+118,628,229,43,"Teilmenge starten",()=>{  // ↳ Die Zusammenstellung noch einmal mit dem Hof vergleichen.
            if(!App.Act(V.StartWaterArea(p)))return;  // ↳ Bei einer Abweichung nichts vormerken.
            App.Open("jobs");View.Track(V.Player);  // ↳ Den Auftrag im Arbeitsplan weiterverfolgen.
        },blocked:p.Block==""?null:p.Block,primary:true,size:17,control:"Fläche gießen");  // ↳ Ohne vollständige Gabe bleibt der Start gesperrt.
    }  // ↳ Ende der direkten Flächenvorschau.
    // Rest nach der Morgenrunde. Ein freier Lagerplatz steht in der Einzahl (BP-105.06), die Proben lesen denselben Satz.
    internal static string LeftOver(decimal water,int places)=>$"Übrig  {Litres(water)} Wasser   ·   {Many(places,"Lagerplatz","Lagerplätze")}";  // ↳ Etwa „Übrig 2,00 l Wasser · 1 Lagerplatz“.
    void MorningPanel(){  // ↳ Definiert die Aktion MorningPanel
        if(waterArea is {} area){WaterAreaPanel(area);return;}  // ↳ Die Markierung aus dem Gießwerkzeug benötigt keine gespeicherte Zone.
        if(morning==null||!morning.BelongsTo(V)){App.Open("jobs");return;}  // ↳ Führt den Zweig aus, wenn morning==null||!morning.BelongsTo(V)
        var p=morning;  // ↳ Initialisiert p mit morning
        if(PickingCare){CarePointPanel(p);return;}  // ↳ Der Auswahlmodus startet niemals selbst einen Auftrag.
        Side(careArea==null?"Alle Beete":"Eigene Auswahl","Morgenrunde",581);  // ↳ Ruft Side auf
        if(careTab==3){TodayPanel(p);return;}  // ↳ Führt den Zweig aus, wenn careTab==3
        if(p.Beds.Count==0){  // ↳ Führt den Zweig aus, wenn p.Beds.Count==0
            Hint(p.Block,Left,251,Span,Ink,19,24);  // ↳ Ruft Hint auf
            bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;  // ↳ Initialisiert busy mit V.Player.Jobs.Count>0||V.Player.Next!=null
            Button(Left,348,Span,44,busy?"Arbeitsplan öffnen":"Erstes Beet anlegen",()=>{  // ↳ Ruft Button auf
                if(busy)App.Open("jobs");else Launch("garden");  // ↳ Ruft App.Open mit "jobs" auf, falls busy
            },true);  // ↳ Ende von anonyme Funktion
            Button(Left,404,Span,44,"Anleitung öffnen",()=>Explain("morning"));  // ↳ Bietet „Anleitung öffnen“ als Aktion an
            if(V.RequestQuote()!=null)Button(Left,460,Span,44,"Heute · Lieferung",()=>TodayList(p),control:"Runde Heute");  // ↳ Bietet „Heute · Lieferung“ als Aktion an, falls V.RequestQuote()!=null
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung p.Beds.Count==0
        Box(Left,221,Span,92,Pine,12);  // ↳ Ruft Box auf
        int n=p.Beds.Count(b=>b.Active);  // ↳ Initialisiert n mit p.Beds.Count(b=>b.Active)
        T($"{n} von {p.Beds.Count} Beeten   ·   ca. {Math.Ceiling(p.Minutes)} Min.",Left+12,241,Span-24,19,Milk);  // ↳ Ruft T auf
        T($"{Litres(p.Water)} Wasser   ·   {p.Compost} × Kompost   ·   {p.Harvest} × Ernte",Left+12,268,Span-24,16,Ice);  // ↳ Ruft T auf
        T($"{Meters(p.Metres)}   ·   {p.Refill-p.Hosed} × Brunnen   ·   {p.Trips} × zum Haus",Left+12,294,Span-24,15,Sub);  // ↳ Weg und Gänge zu Brunnen und Haus. Füllungen am Schlauch zählen nicht als Gang (BP-042.09).
        bool valid=!InvalidAmount("care.keep");  // ↳ Initialisiert valid mit !InvalidAmount("care.keep")
        string[] labels=["Arbeiten","Beete","Profil","Heute"];  // ↳ Initialisiert labels mit ["Arbeiten","Beete","Profil","Heute"]
        for(int i=0;i<labels.Length;i++){  // ↳ Wiederholt den Schritt, solange i<labels.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(Left+88*i,322,83,35,labels[i],()=>{  // ↳ Ruft TabButton auf
                if(tab==3){TodayList(p);return;}  // ↳ Führt den Zweig aus, wenn tab==3
                careTab=tab;  // ↳ Setzt careTab auf tab
                if(tab==1)ShowMorningBed(p.Beds[careIndex].Id);  // ↳ Ruft ShowMorningBed mit p.Beds[careIndex].Id auf, falls tab==1
            },i==careTab,valid,size:16,control:"Runde "+labels[i],  // ↳ Ende von anonyme Funktion
                advice:valid?null:"Korrigiere zuerst den Literwert.");  // ↳ Übergibt valid?null:"Korrigiere zuerst den…
        }  // ↳ Ende von Zählschleife
        if(careTab==1)BedDetails(p);  // ↳ Ruft BedDetails mit p auf, falls careTab==1
        else if(careTab==2)valid=MorningProfile(p);  // ↳ Sonst gilt die Bedingung careTab==2
        else if(careTab==4)WaterSelection(p);  // ↳ Zeigt vor dem Teilauftrag den tatsächlichen Verbrauch und alle verbleibenden Mengen.
        else MorningTasks(p);  // ↳ Führt den Alternativzweig aus
        int open=p.Beds.Count(b=>b.Note!=""&&b.Crop!="");  // ↳ Initialisiert open mit p.Beds.Count(b=>b.Note!=""&&b.Crop!="")
        string note=!valid?"Gültige Literzahl eingeben.":p.Overnight?"Über Mitternacht · neuer Bedarf möglich.":  // ↳ Initialisiert note mit je nach !valid entweder "Gültige… oder p.Overnight?"Über…
            p.Block!=""?p.Block:open>0?$"{Many(open,"Beet","Beete")} mit Hinweisen · unter „Beete“ prüfen.":  // ↳ Ein einzelnes Beet steht in der Einzahl.
            LeftOver(p.Supply-p.Water,p.Space-p.Harvest);  // ↳ Wasser und freie Lagerplätze nach der Runde.
        T(note,Left,606,Span,16,valid&&p.Block==""&&!p.Overnight?Green:Rust);  // ↳ Ruft T auf
        CancelButton(Left,628,110,43,"Zurück",()=>App.Open("jobs"),size:16,control:"Runde verwerfen");  // ↳ Ruft CancelButton auf
        if(careTab!=4&&p.Beds.Any(b=>b.WaterPending)){  // ↳ Eine Teilmenge braucht eine eigene Entscheidung, auch wenn andere Pflegearbeiten möglich sind.
            Button(Left+118,628,229,43,"Teilmenge prüfen",()=>careTab=4,true,valid,size:17,  // ↳ Öffnet nur die Vorschau, auch wenn keine ganze Gabe mehr passt.
                advice:!valid?note:p.Trough>0?"Das Wasser reicht nicht für alle Beete, ein Teil bleibt für die Tränke. Fülle zuerst die Tränke im Offenstall.":  // ↳ Die Tränke als Grund nennen (BP-052.02).
                    "Das Wasser reicht nicht für alle Beete. Prüfe Bedarf und Rücklage.");  // ↳ Erläutert den zusätzlichen Schritt.
            return;  // ↳ An dieser Stelle kann noch kein Auftrag erteilt werden.
        }  // ↳ Ende der Weiterleitung zur Mengenprüfung.
        string start=careTab==4?"Teilmenge starten":"Runde starten";  // ↳ Kennzeichnet eine begrenzte Runde am auslösenden Knopf.
        Button(Left+118,628,229,43,App.Paused&&careTab!=4?"Im Pausenmodus planen":start,()=>{  // ↳ Bestätigt genau die zuvor angezeigte Runde.
            if(!App.Act(V.StartMorning(p))){RefreshMorning(care);return;}  // ↳ Führt den Zweig aus, wenn !App.Act(V.StartMorning(p))
            App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf
            View.Track(V.Player);  // ↳ Ruft View.Track mit V.Player auf
        },true,valid&&p.Block=="",size:17,control:start,  // ↳ Unterscheidet die ausdrückliche Teilfreigabe auch in der Bedienprobe.
            advice:valid&&p.Block==""?"Keine Gebühr. Erst bei Ausführung werden Wasser und Kompost verbraucht. Im Arbeitsplan kannst du die Folge ändern.":note);  // ↳ Übergibt valid&&p.Block==""?"Keine Gebühr. Erst bei…
    }  // ↳ Ende von MorningPanel

    void WaterSelection(MorningRound p){  // ↳ Erklärt den Engpass innerhalb der bestehenden Morgenrunde.
        var open=p.Beds.First(b=>b.WaterPending);  // ↳ Das erste aus Wassermangel offene Beet ist direkt erreichbar.
        int given=p.Beds.Count(b=>b.Litres>0),left=p.Beds.Count(b=>b.WaterPending);  // ↳ Ausgelassene und belegte Flächen zählen nicht als offene Gießziele.
        decimal need=p.Beds.Where(b=>b.Litres>0||b.WaterPending).Sum(b=>b.Need);  // ↳ Summiert die einzelnen Mindestgaben der zulässigen Ziele.
        decimal free=Math.Max(0,p.Supply-p.Settings.Keep-p.Trough);  // ↳ Eine hohe Rücklage lässt höchstens den vorhandenen Vorrat frei, das Wasser für die Tränken bleibt im Brunnen.
        T($"Gießen für {given} von {given+left} Beeten",Left,386,Span,20,Ink,false,true);  // ↳ Zählt nur den Gießanteil, die anderen Arbeiten stehen in der gemeinsamen Übersicht.
        T($"Bedarf {Litres(need)}   ·   frei {Litres(free)}",Left,419,Span,17,Ink);  // ↳ Stellt den Bedarf dem Wasser oberhalb der Rücklage gegenüber.
        T($"Rücklage {Litres(p.Settings.Keep)}"+(p.Trough>0?$"   ·   Tränke {Litres(p.Trough)}":"")+$"   ·   Einsatz {Litres(p.Water)}",Left,448,Span,17,Ink);  // ↳ Trennt die gewünschte Reserve und das Wasser für die Tränken von der geplanten Entnahme.
        T($"Danach {Litres(p.Supply-p.Water)}   ·   frei {Litres(free-p.Water)}",Left,477,Span,17,Green);  // ↳ Zeigt Gesamtbestand und verfügbaren Rest nach der Runde.
        T($"{left} noch trocken   ·   zuerst Beet #{open.Id}",Left,513,Span,16,Rust);  // ↳ Behält die offenen Ziele auch bei gleichzeitiger anderer Pflege sichtbar.
        Button(Left,544,Span,39,"Offenes Beet zeigen",()=>ShowMorningBed(open.Id),size:16,  // ↳ Die Beetauswahl lässt sich vor der Freigabe verändern.
            advice:"Unter Beete andere Gießziele auslassen oder im Profil die Rücklage ändern.");  // ↳ Verweist auf die beiden Möglichkeiten zur Neuverteilung.
    }  // ↳ Ende von WaterSelection.

    void MorningTasks(MorningRound p){  // ↳ Definiert die Aktion MorningTasks
        Choice("care.water",Left,369,Span,["Gießen · genau nach Bedarf","Gießen · Vorrat auffüllen","Gießen · aus"],(int)care.Water,  // ↳ Ruft Choice auf
            i=>RefreshMorning(care with{Water=(CareWater)i}),"Erst ganze Bedarfsgaben, kleinste zuerst. Auffüllen verteilt nur den Rest auf trockene Beete.");  // ↳ Übergibt i=>RefreshMorning(care with{Water=…
        Choice("care.feed",Left,413,Span,["Kompost · aus","Kompost · Nährstoffmangel","Kompost · alle ungedüngten Kulturen"],(int)care.Compost,  // ↳ Ruft Choice auf
            i=>RefreshMorning(care with{Compost=(CareCompost)i}),"Eine Portion pro wachsender Kultur. Mangel prüft die nächste Wachstumsnacht und bisherige Defizite.");  // ↳ Übergibt i=>RefreshMorning(care with{Compost=…
        Choice("care.pick",Left,457,Span,["Ernte · stehen lassen","Ernte · Erbsen und Bohnen schonen","Ernte · alle reifen Kulturen"],(int)care.Harvest,  // ↳ Ruft Choice auf
            i=>RefreshMorning(care with{Harvest=(CareHarvest)i}),"Erbsen und Bohnen können nach zwei weiteren Nächten Saat liefern. Nur ganze Ernten mit Lagerplatz werden mitgenommen.");  // ↳ Übergibt i=>RefreshMorning(care with{Harvest=…
        Button(Left+177,501,170,36,"Punkte wählen",()=>BeginCarePoints(p.Beds.Where(b=>!b.Skipped).Select(b=>b.Id)),size:16);  // ↳ Vorhandene Auswahl im Hof nachbearbeiten.
        Toggle("care.weed",Left,501,169,"Jäten",care.Weed,b=>RefreshMorning(care with{Weed=b}),"Vor der nächsten Wachstumsnacht jäten, um Pflegeverluste zu vermeiden.");  // ↳ Ruft Toggle auf
        Button(Left,548,168,36,"Weg einpassen",()=>FrameStops(p.Stops),false,p.Stops.Count>0,size:16,advice:p.Stops.Count==0?"Noch keine Arbeiten ausgewählt.":"Zeigt alle geplanten Laufwege.");  // ↳ Bietet „Weg einpassen“ als Aktion an
        Button(Left+178,548,169,36,"Absatz vergleichen",()=>{OpenFreight();CompareToday();},false,V.Stock>0,size:16,  // ↳ Bietet „Absatz vergleichen“ als Aktion an
            advice:V.Stock>0?"Bereits eingelagerte Ware prüfen. Das öffnet den Vergleich und verwirft den Entwurf.":"Bringe erst eine Ernte ins Lager.");  // ↳ Übergibt V.Stock>0?"Bereits eingelagerte Ware…
    }  // ↳ Ende von MorningTasks

    bool MorningProfile(MorningRound p){  // ↳ Definiert MorningProfile mit Rückgabetyp bool
        T("Wasser zurückhalten   ·   "+Litres(p.Supply)+" vorhanden",Left,382,Span,16,Green);  // ↳ Ruft T auf
        bool valid=MeasureField("care.keep",Left,400,Span,care.Keep,0,84,Unit.Litre,  // ↳ Initialisiert valid mit MeasureField("care.keep",Left,400,Span…
            value=>RefreshMorning(care with{Keep=value}),"Diese Menge in Kanne und Brunnen bleibt für andere Arbeiten übrig.");  // ↳ Übergibt value=>RefreshMorning(care with{Keep…
        Toggle("care.trials",Left,445,Span,"Versuchsbeete einbeziehen",care.IncludeTrials,  // ↳ Ruft Toggle auf
            b=>RefreshMorning(care with{IncludeTrials=b}),"Kann Ergebnisse eines laufenden Beetvergleichs verändern.");  // ↳ Übergibt b=>RefreshMorning(care with{IncludeTrials…
        Hint("Das Profil merkt die Pflegeauswahl für diesen Hof. Beetauswahl und Arbeitsaufträge bleiben separat.",Left,502,Span,Fade,15,18);  // ↳ Ruft Hint auf
        Button(Left,548,164,36,"Standard",()=>{  // ↳ Bietet „Standard“ als Aktion an
            invalidMeasures.Remove("care.keep");DismissEdit();  // ↳ Entfernt "care.keep" aus invalidMeasures
            if(App.Act(V.SaveMorningSettings(null)))RefreshMorning(V.MorningSettings);  // ↳ Ruft RefreshMorning mit V.MorningSettings auf, falls App.Act(V.SaveMorningSettings(null))
        },size:16,control:"Runde Standard",advice:"Setzt nur das gespeicherte Pflegeprofil zurück.");  // ↳ Ende von anonyme Funktion
        Button(Left+174,548,173,36,"Profil merken",()=>App.Act(V.SaveMorningSettings(care)),false,valid,size:16,  // ↳ Bietet „Profil merken“ als Aktion an
            advice:valid?"Übernimmt die Einstellungen im Spielstand. Keine automatische Ausführung.":"Literzahl korrigieren.");  // ↳ Übergibt valid?"Übernimmt die Einstellungen im…
        return valid;  // ↳ Liefert valid
    }  // ↳ Ende von MorningProfile

    void BedDetails(MorningRound p){  // ↳ Definiert die Aktion BedDetails
        var b=p.Beds[careIndex];  // ↳ Initialisiert b mit p.Beds[careIndex]
        var tile=F.Find(b.Id)!;  // ↳ Initialisiert tile mit F.Find(b.Id)!
        void Step(int direction){  // ↳ Definiert die lokale Funktion Step
            int index=(careIndex+direction+p.Beds.Count)%p.Beds.Count;  // ↳ Initialisiert index mit (careIndex+direction+p.Beds.Count)%p.Beds…
            ShowMorningBed(p.Beds[index].Id);  // ↳ Ruft ShowMorningBed mit p.Beds[index].Id auf
            if(V.By(p.Beds[index].Id) is {} plot)View.Show(WorldView.Locate(plot),17,.3f);  // ↳ Zeigt das vorhandene Beet, in der Ego-Ansicht dreht sich der Blick dorthin (BP-100.09).
        }  // ↳ Ende von Step
        Button(Left,370,42,36,"‹",()=>Step(-1),enabled:p.Beds.Count>1,control:"Pflege zurück",advice:"Vorheriges Beet dieser Auswahl.");  // ↳ Bietet „‹“ als Aktion an
        Button(Left+305,370,42,36,"›",()=>Step(1),enabled:p.Beds.Count>1,control:"Pflege weiter",advice:"Nächstes Beet dieser Auswahl.");  // ↳ Bietet „›“ als Aktion an
        string name=b.Crop==""?"Frei":Product(b.Crop);  // ↳ Initialisiert name mit je nach b.Crop=="" entweder "Frei" oder Product(b.Crop)
        Button(Left+49,370,249,36,$"{careIndex+1}/{p.Beds.Count}   {name}   ·   #{b.Id}",()=>Step(0),size:16,  // ↳ Bietet „Beet zeigen“ als Aktion an
            control:"Beet zeigen",advice:"Auf dieses Beet zoomen.");  // ↳ Übergibt "Beet zeigen"
        string condition=b.Crop==""?"Freie Erde":b.Ready?$"Reif · {Valley.Content.Quality[b.Grade]} · {V.Game.HarvestUnits(tile)} Stück":  // ↳ Initialisiert condition mit je nach b.Crop=="" entweder "Freie Erde" oder b.Ready?$"Reif ·…
            $"{Flora.Profiles[b.Crop].Stage(tile)} · Feuchte {Measures.Show(b.Moisture,Unit.Percent)} · Ziel {Planting.For(tile).Water} %";  // ↳ Ergänzt den Wert für condition
        T(condition,Left,430,Span,17,Ink);  // ↳ Ruft T auf
        List<string> steps=[];  // ↳ Initialisiert steps mit []
        if(b.Litres>0)steps.Add(Litres(b.Litres)+" gießen");  // ↳ Ergänzt Litres(b.Litres)+" gießen" in steps, falls b.Litres>0
        if(b.Weed)steps.Add("Jäten");  // ↳ Ergänzt "Jäten" in steps, falls b.Weed
        if(b.Feed)steps.Add("1 × Kompost");  // ↳ Ergänzt "1 × Kompost" in steps, falls b.Feed
        if(b.Picked>0)steps.Add($"{b.Picked} Stück ins Haus");  // ↳ Ergänzt $"{b.Picked} Stück ins Haus" in steps, falls b.Picked>0
        T(steps.Count==0?"Kein Auftrag":string.Join(" · ",steps),Left,459,Span,16,Green);  // ↳ Ruft T auf
        string why=b.Note!=""?b.Note:b.Ready?"Menge und Güte gelten für die aktuelle Ernte.":  // ↳ Initialisiert why mit je nach b.Note!="" entweder b.Note oder b.Ready?"Menge…
            b.Need>0?$"{Litres(b.Need)} bis zum nächsten Wachstumsschritt.":"Für die nächste Nacht ausreichend feucht.";  // ↳ Verknüpft die Teilausdrücke mit >
        Hint(why,Left,490,Span,b.Note!=""?Rust:Fade,15,18);  // ↳ Ruft Hint auf
        Button(Left,548,168,36,b.Skipped?"Einbeziehen":"Auslassen",()=>{  // ↳ Bietet „Pflege wechseln“ als Aktion an
            if(!excludedBeds.Add(b.Id))excludedBeds.Remove(b.Id);  // ↳ Entfernt b.Id aus excludedBeds, falls !excludedBeds.Add(b.Id)
            RefreshMorning(care);  // ↳ Ruft RefreshMorning mit care auf
        },false,!b.Trial&&b.Crop!="",size:16,control:"Pflege wechseln",advice:b.Trial?"Im Profil sind Versuchsbeete geschützt.":  // ↳ Ende von anonyme Funktion
            b.Crop==""?"Auf einem freien Beet zuerst säen.":"Nur diese Runde ändern. Wasser und Vorräte werden neu verteilt.");  // ↳ Verknüpft die Teilausdrücke mit ==
        if(b.Crop=="")Button(Left+178,548,169,36,"Saatgut wählen",()=>Launch("sow"),size:16);  // ↳ Bietet „Saatgut wählen“ als Aktion an, falls b.Crop==""
        else if(b.Trial)Button(Left+178,548,169,36,"Beetvergleich",()=>OpenStudies(),size:16);  // ↳ Sonst gilt die Bedingung b.Trial
        else if(!b.Ready&&care.Compost!=CareCompost.Aus&&!tile.Feed&&!b.Feed&&p.Bags==p.Compost)  // ↳ Sonst gilt die Bedingung !b.Ready&&care.Compost!=CareCompost…
            Button(Left+178,548,169,36,"Kompost suchen",()=>OpenStore("compost"),size:16,advice:"Öffnet einen Einkaufsentwurf. Kein Kauf.");  // ↳ Bietet „Kompost suchen“ als Aktion an
        else Button(Left+178,548,169,36,"Zum Inspektor",()=>App.Inspect(b.Id,true),size:16);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von BedDetails
}  // ↳ Ende von Hud
