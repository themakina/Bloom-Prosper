using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool dosing,individual;  // ↳ Legt dosing, individual vom Typ bool an
    static string Litres(decimal amount)=>Measures.Show(amount,Unit.Litre);  // ↳ Litres liefert Measures.Show(amount,Unit.Litre)
    void WaterTool(){  // ↳ Definiert die Aktion WaterTool
        Side("Garten   /   Handarbeit","Gießkanne",593);  // ↳ Ruft Side auf
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        int target=App.IrrigationGoal;  // ↳ Initialisiert target mit App.IrrigationGoal
        decimal? dose=App.IrrigationLitres;  // ↳ Initialisiert dose mit App.IrrigationLitres
        bool fine=dose!=null;  // ↳ Initialisiert fine mit dose!=null
        Box(Left,222,Span,92,Pine,13);  // ↳ Ruft Box auf
        T($"Kanne   {Litres(w.Can)}     ·     Brunnen   {Litres(w.Well)}",Left+13,243,Span-26,17,Milk);  // ↳ Ruft T auf
        string note="Beet auswählen oder Fläche ziehen";  // ↳ Initialisiert note mit "Beet auswählen oder Fläche ziehen"
        string after="Die Kanne wird bei Bedarf aufgefüllt.";  // ↳ Initialisiert after mit "Die Kanne wird bei Bedarf aufgefüllt."
        if(App.Hover is Cell cell&&V.At(cell) is {Grows:true,Owner:0} b&&F.Find(b.Id) is {} bed){  // ↳ Führt den Zweig aus, wenn App.Hover is Cell cell&&V.At(cell) is…
            var p=w.Preview(bed,fine?null:target,dose);  // ↳ Initialisiert p mit w.Preview(bed,fine?null:target,dose)
            note=bed.Crop==""?"Keine Aussaat":bed.Ready?"Erntereif":p.Need==0?"Schon ausreichend feucht":  // ↳ Setzt note auf je nach bed.Crop=="" entweder "Keine Aussaat" oder bed.Ready?"Ernter…
                $"{bed.Definition.Name}   ·   {Measures.Number(p.Before,Unit.Percent)} → {Measures.Show(p.After,Unit.Percent)}   ·   {Litres(p.Given)}";  // ↳ Vervollständigt die Zuweisung an note
            if(p.Need>0)after=p.Short>0?$"Noch {Litres(p.Short)} bis zum Bedarf von {p.Goal} %":  // ↳ Setzt after auf je nach p.Short>0 entweder $"Noch {Litres(p… oder p.Runoff>0?$"{Lit…, falls p.Need>0
                p.Runoff>0?$"{Litres(p.Runoff)} Überschuss · Exakt spart Wasser":  // ↳ Verknüpft die Teilausdrücke mit >
                $"Danach  {Litres(p.CanAfter)} in Kanne  ·  {Litres(p.WellAfter)} im Brunnen";  // ↳ Vervollständigt die Zuweisung an after
        }  // ↳ Ende von Bedingung App.Hover is Cell cell&&V.At…
        bool invalid=fine&&InvalidAmount("water.litres");  // ↳ Initialisiert invalid mit fine&&InvalidAmount("water.litres")
        T(invalid?"Menge ungültig":note,Left+13,269,Span-26,16,Ice);  // ↳ Ruft T auf
        T(invalid?"Korrigieren oder mit + / − anpassen":after,Left+13,293,Span-26,15,Sub);  // ↳ Ruft T auf
        void Legacy(int n){App.IrrigationLitres=null;App.IrrigationGoal=n;}  // ↳ Definiert die lokale Funktion Legacy
        // Ruhiges Fenster (BP-105.05): Jede der vier Gießmengen erklärt sich beim Zeigen. Unter Regler und Mengenfeld steht
        // keine Fußzeile mehr. Ihre Sätze stehen im Hinweis des Reglers oder Felds, sichtbar bleibt nur eine ungültige Menge.
        ChoiceButton(Left,326,166,35,"Nach Bedarf",()=>Legacy(0),!fine&&target==0,size:16,  // ↳ Ziel 0 % gießt nur den Bedarf, in ganzen Litern.
            advice:"Gießt jedes Beet bis zu seinem Bedarf, auf ganze Liter aufgerundet.");  // ↳ Erklärt beim Zeigen den Unterschied zur exakten Gabe.
        ChoiceButton(Left+175,326,172,35,"Voll gießen",()=>Legacy(100),!fine&&target==100,size:16,  // ↳ Ziel 100 % füllt den Boden bis zur Sättigung.
            advice:"Gießt jedes Beet bis 100 % Feuchte. Der Boden hält dann einen Vorrat.");  // ↳ Nennt Ziel und Zweck der vollen Gabe.
        ChoiceButton(Left,369,166,35,"Exakt bis Bedarf",()=>App.IrrigationLitres=0,dose==0,size:16,  // ↳ Menge 0 l passt jede Gabe genau an den Bedarf an.
            advice:"Gießt genau bis zum Bedarf, auf 0,01 l genau. Das spart Wasser.");  // ↳ Ersetzt die frühere Fußzeile „0 = Bedarf je Beet“.
        ChoiceButton(Left+175,369,172,35,"Liter je Beet",()=>App.IrrigationLitres=1,dose>0,size:16,  // ↳ Feste Menge je Beet, zuerst 1 l.
            advice:"Gießt die eingestellte Menge je Beet, höchstens bis 100 % Feuchte.");  // ↳ Ersetzt die frühere Fußzeile „Bis 100 % Feuchte“.
        if(fine){  // ↳ Führt den Zweig aus, wenn fine
            bool valid=MeasureField("water.litres",Left,416,Span,dose!.Value,0,10,Unit.Litre,n=>App.IrrigationLitres=n,  // ↳ Initialisiert valid mit MeasureField("water.litres",Left,416,Span…
                "0 gießt genau bis zum Bedarf. Größere Werte gießen diese Menge je Beet, auch Teilmengen wie 1,5 l, höchstens bis 100 % Feuchte.");  // ↳ Die Erklärung steht im Hinweis des Felds statt darunter.
            if(!valid)T("Zulässig sind 0 bis 10 l mit bis zu zwei Dezimalstellen.",Left,475,Span,15,Rust);  // ↳ Nur eine ungültige Menge bekommt eine sichtbare Zeile.
        }else{  // ↳ Ende von Bedingung fine
            RangeField("water.can","Ziel ab",Left,416,Span,target,0,100,Legacy,"%",  // ↳ Ruft RangeField auf
                hint:"0 % deckt nur den Bedarf, höhere Werte bilden einen Vorrat. Auf ganze Liter aufgerundet. "+  // ↳ Früher als grüne Fußzeile unter dem Regler.
                    "Gilt für neue Aufträge mit der Kanne. Bäume behalten ihre eigene Wurzelgabe.");  // ↳ Der bisherige Hinweis bleibt erhalten.
        }  // ↳ Ende von Alternativzweig
        SwitchButton(Left,488,Span,32,App.Overlay=="water"?"Bodenfeuchte ausblenden":"Alle Beete vergleichen",()=>App.Overlay=App.Overlay=="water"?"":"water",App.Overlay=="water",size:16,control:"Gießvergleich",advice:"Zeigt Feuchte und geplante Liter je Beet. Bäume erhalten ihre eigene Wurzelgabe.");  // ↳ Ruft SwitchButton auf
        if(GardenRun.Suitable(V))Button(Left,528,Span,43,"Gartenroute prüfen",PlanGarden,true,size:17);  // ↳ Bietet „Gartenroute prüfen“ als Aktion an, falls GardenRun.Suitable(V)
        else Button(Left,528,Span,43,"Morgenrunde planen",()=>OpenMorning(),true,size:17,  // ↳ Führt den Alternativzweig aus
            advice:"Prüfe den Wasserbedarf aller Beete. Die Runde hat ein eigenes Gießziel.");  // ↳ Übergibt "Prüfe den Wasserbedarf aller Beete. Die…
        CareButton(Left,636,Span);  // ↳ Die Punktauswahl gießt im Rahmen der Morgenrunde nach Bedarf.
        // Das Wasserbuch ist ein eigenes Fenster: Verweis ohne Platte wie am Brunnen. Morgenrunde planen bleibt die Haupthandlung.
        LinkButton(Left,584,Span,43,"Wasserbuch · Mischen & Prüfen",()=>OpenWater(),size:17,control:"Wasserbuch");  // ↳ Öffnet das Wasserbuch, Pfeil ↗ zeigt den Weg hinüber.
    }  // ↳ Ende von WaterTool

    void OpenDosing(GardenRun run){  // ↳ Definiert die Aktion OpenDosing
        if(!run.CanDose(stop))stop=Enumerable.Range(0,run.Stops.Count).First(run.CanDose);  // ↳ Setzt stop auf Enumerable.Range(0,run.Stops.Count).First…, falls !run.CanDose(stop)
        dosing=true;individual=false;advice="";PickEstimate(0);  // ↳ Setzt dosing auf true
    }  // ↳ Ende von OpenDosing
    void DosePanel(GardenRun run){  // ↳ Definiert die Aktion DosePanel
        var rows=run.Stops;  // ↳ Initialisiert rows mit run.Stops
        var leg=rows[stop];  // ↳ Initialisiert leg mit rows[stop]
        int ready=run.Supplied,count=rows.Count(s=>s.Job.Tool=="water");  // ↳ Legt ready, count vom Typ int an
        bool one=individual||count==1;  // ↳ Initialisiert one mit individual||count==1
        Box(Left,222,Span,92,Pine,13);  // ↳ Ruft Box auf
        T($"{ready} von {count} Beeten versorgt",Left+14,244,Span-28,21,Milk);  // ↳ Ruft T auf
        T($"{Litres(rows.Sum(s=>s.Applied))} gießen   ·   {rows.Sum(s=>s.Refills-s.Hosed)} × zum Brunnen",Left+14,272,Span-28,16,Sub);  // ↳ Menge und Gänge zum Brunnen. Füllungen am Schlauch brauchen keinen (BP-042.09).
        T(run.WaterBlock!=null?run.WaterBlock:run.CrossesNight?"Nach Mitternacht kann der Bedarf steigen":  // ↳ Den Grund auch bei genügend Brunnenwasser anzeigen.
            run.Missing>0?$"{Litres(run.Missing)} fehlen bis zum Ziel":  // ↳ Verknüpft die Teilausdrücke mit >
            $"Noch {Litres(S.Water.Can+S.Water.Well-rows.Sum(s=>s.Applied))} übrig   ·   ca. {Math.Ceiling(run.Minutes)} min",  // ↳ Ergänzt die Argumente von T
            Left+14,296,Span-28,15,run.Missing>0?Coral:Ochre);  // ↳ Übergibt Left+14
        bool edit=run.CanDose(stop);  // ↳ Initialisiert edit mit run.CanDose(stop)
        if(leg.Job.Tool=="water"&&F.Find(leg.Job.Id) is {} tile){  // ↳ Führt den Zweig aus, wenn leg.Job.Tool=="water"&&F.Find(leg.Job.Id…
            int now=tile.Soil.Moisture,after=(int)Irrigation.After(tile,leg.Applied);  // ↳ Legt now, after vom Typ int an
            T($"{stop+1}   ·   {tile.Definition.Name}   ·   {now} → {after} %",Left,339,Span,18,Ink);  // ↳ Ruft T auf
            Meter(Left,356,Span,after*.01,Green);  // ↳ Ruft Meter auf
            T(leg.Job.NeedCap is decimal cap?$"Bedarf {Litres(run.MinimumLitres(stop))} · bis {Litres(cap)} frei":  // ↳ Die gespeicherte Obergrenze vom aktuellen Bedarf unterscheiden.
                $"Bedarf {Planting.For(tile).Water} %   ·   {Litres(leg.Applied)} geplant   ·   mind. {Litres(run.MinimumLitres(stop))}",Left,380,Span,16,Green);  // ↳ Manuelle Mengen und Ziele unverändert beschriften.
        }else T("Wähle ein Beet auf der Route.",Left,352,Span,17,Ink);  // ↳ Ende von Bedingung leg.Job.Tool=="water"&&F.Find…
        ChoiceButton(Left,400,166,35,"Offene Beete",()=>individual=false,  // ↳ Ruft ChoiceButton auf
            blocked:(count>1)?null:"Keine weiteren offenen Beete in diesem Auftrag.",selected:!one,size:16);  // ↳ Übergibt (count>1)?null:"Keine weiteren offenen…
        ChoiceButton(Left+175,400,172,35,"Nur dieses Beet",()=>individual=true,  // ↳ Ruft ChoiceButton auf
            blocked:(edit&&count>1)?null:"Wähle ein einzelnes Beet in einem Auftrag mit mehreren Beeten.",selected:one,size:16);  // ↳ Übergibt (edit&&count>1)?null:"Wähle ein einzelnes…
        void Set(int n){  // ↳ Definiert die lokale Funktion Set
            if(!run.SetWaterTarget(n,one?stop:null))return;  // ↳ Beendet den Aufruf, falls !run.SetWaterTarget(n,one?stop:null)
            advice="";  // ↳ Setzt advice auf ""
        }  // ↳ Ende von Set
        bool valid=true;  // ↳ Initialisiert valid mit true
        if(edit||!one){  // ↳ Führt den Zweig aus, wenn edit||!one
            var orders=rows.Where((s,i)=>run.CanDose(i)&&(!one||i==stop)).Select(s=>s.Job).ToArray();  // ↳ Initialisiert orders mit ein Array aus rows.Where((s,i)=>run.CanDose(i)&&(!one||i…
            var targets=orders.Select(s=>(s.WaterTarget,s.DoseLitres)).Distinct().Take(2).ToArray();  // ↳ Initialisiert targets mit ein Array aus orders.Select(s=>(s.WaterTarget,s…
            int target=targets.Length==1&&targets[0].DoseLitres==null?targets[0].WaterTarget??100:-1;  // ↳ Initialisiert target mit je nach targets.Length=… entweder targets[0]… oder -1
            decimal? fine=targets.Length==1?targets[0].DoseLitres:null;  // ↳ Initialisiert fine mit je nach targets.Length==1 entweder targets[0]… oder null
            void Exact(decimal n){if(run.SetLitres(n,one?stop:null))advice="";}  // ↳ Definiert die lokale Funktion Exact
            ChoiceButton(Left,442,166,32,"Nach Bedarf",()=>Set(0),target==0,size:16);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(Left+175,442,172,32,"Voll gießen",()=>Set(100),target==100,size:16);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(Left,480,166,32,"Exakt bis Bedarf",()=>Exact(0),fine==0,size:16);  // ↳ Ruft ChoiceButton auf
            ChoiceButton(Left+175,480,172,32,"Liter je Beet",()=>Exact(1),fine>0,size:16);  // ↳ Ruft ChoiceButton auf
            if(fine!=null)valid=MeasureField("route.litres",Left,519,Span,fine.Value,0,10,Unit.Litre,Exact,"0 = bis zum Bedarf.");  // ↳ Setzt valid auf MeasureField("route.litres",Left,519,Span…, falls fine!=null
            else if(target<0)T("Verschiedene Ziele · Vorgabe wählen",Left,537,Span,16,Ink);  // ↳ Sonst gilt die Bedingung target<0
            else RangeField("water.target","Ziel ab",Left,519,Span,target,0,100,Set,"%",  // ↳ Führt den Alternativzweig aus
                hint:"0 = nur den Pflanzenbedarf decken. Höhere Werte bilden einen Vorrat. Auf ganze Liter aufgerundet.");  // ↳ Übergibt "0 = nur den Pflanzenbedarf decken. Höhere…
        }else T("Laufende Arbeit bleibt unverändert.",Left,464,Span,16,Fade);  // ↳ Ende von Bedingung edit||!one
        if(run.CanRation)Button(Left,567,Span,38,"Sparrunde planen",()=>{  // ↳ Bietet „Sparrunde planen“ als Aktion an, falls run.CanRation
            int old=rows.Count;  // ↳ Initialisiert old mit rows.Count
            if(run.Ration()){  // ↳ Führt den Zweig aus, wenn run.Ration()
                stop=0;individual=false;  // ↳ Setzt stop auf 0
                advice=$"Bedarf gedeckt · {old-run.Stops.Count} ausgelassen";  // ↳ Setzt advice auf $"Bedarf gedeckt · {old-run.Stops.Count}…
            }else advice="Zu wenig Wasser für ein ganzes Beet.";  // ↳ Ende von Bedingung run.Ration()
        },false,size:16);  // ↳ Ende von anonyme Funktion
        else T($"Kanne {Litres(S.Water.Can)}   ·   Brunnen {Litres(S.Water.Well)}",Left,585,Span,16,Ink,true);  // ↳ Führt den Alternativzweig aus
        T(!valid?"Bitte 0 bis 10 l mit bis zu zwei Dezimalstellen.":advice!=""?advice:ready<count?"Ein Teil bleibt unter dem Pflanzenbedarf.":"Erst Übernehmen ändert den Auftrag.",Left,623,Span,15,!valid||ready<count?Rust:Green);  // ↳ Ruft T auf
        Button(Left,641,133,44,"Zur Route",()=>dosing=false,size:16);  // ↳ Bietet „Zur Route“ als Aktion an
        ConfirmButton(Left+143,641,204,44,"Übernehmen",()=>{  // ↳ Ruft ConfirmButton auf
            if(App.Act(run.Apply(V)))App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf, falls App.Act(run.Apply(V))
        },  // ↳ Ende von anonyme Funktion
            blocked:!valid?"Prüfe die Wassermenge.":run.WaterBlock??(run.Changed?null:"Die Menge entspricht schon dem Auftrag."),primary:true);  // ↳ Die offene Regel erst bei einer ausführbaren Menge ersetzen.
    }  // ↳ Ende von DosePanel
}  // ↳ Ende von Hud
