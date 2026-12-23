using Bloom;  // ↳ Bindet die Euroanzeige im Hofbuch ein.
using Godot;  // ↳ Bindet die Zeichenfunktionen der Spielansicht ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Hud  // ↳ Erweitert das Hofbuch um die tägliche Ernteplanung.
{  // ↳ Beginn der Bedienelemente für den Ernteplan.
    internal const int HarvestCalendarTab=11;  // ↳ Ordnet die Erntetage im Hofbuch hinter der Ursachenseite ein.
    const int HarvestPageSize=7;  // ↳ Begrenzt die gleichzeitigen Zeilen links und rechts auf die verfügbare Fensterhöhe.
    internal const string FirstHarvestBeds="Du siehst die ersten Erntebeete dieses Tages.";  // ↳ Hinweis an „Zurück“ auf der ersten Seite, die Probe vergleicht damit.
    internal const string LastHarvestBeds="Du siehst die letzten Erntebeete dieses Tages.";  // ↳ Hinweis an „Weitere“ auf der letzten Seite.
    const string FirstHarvestDays="Du siehst die ersten Erntetage.";  // ↳ Hinweis an „Früher“ bei mehr als sieben Terminen auf der ersten Seite.
    const string LastHarvestDays="Du siehst die letzten Erntetage.";  // ↳ Hinweis an „Später“ auf der letzten Seite der Termine.
    IReadOnlyList<HarvestDay> harvestDays=[];  // ↳ Merkt sich die Tagesgruppen beim Öffnen im pausierten Hofbuch.
    bool fromHarvestCalendar;  // ↳ Bietet nach dem Blick auf die Ursachen den direkten Rückweg zum selben Tag an.
    int harvestDayIndex,harvestBedPage;  // ↳ Hält Auswahl und Seitennummer der Beete unabhängig voneinander.
    internal int FocusedCause=>causeBed;  // ↳ Gibt die tatsächlich ausgewählte Beetnummer der Ursachenansicht für die Prüfung frei.
    void OpenHarvestCalendar(){  // ↳ Öffnet eine unverbindliche Vorschau der kommenden Ernten.
        OpenReview(HarvestCalendarTab);  // ↳ Leert ältere Hofbuchdaten und pausiert die Hofansicht.
        harvestDays=V.HarvestCalendar();  // ↳ Bezieht Erntemengen und Reifetage aus dem laufenden Hof.
        PickHarvestDay(0);  // ↳ Beginnt mit der nächsten möglichen Ernte.
    }  // ↳ Ende des Öffnens der Tagesübersicht.
    void PickHarvestDay(int index){  // ↳ Schaltet die Beetliste auf den gewählten Erntetag um.
        harvestDayIndex=index;harvestBedPage=0;  // ↳ Beginnt für einen anderen Tag bei dessen erstem Beet.
    }  // ↳ Ende der Tagesauswahl.
    void CalendarCauses(int bed){  // ↳ Merkt sich den Rückweg zu einem Beet aus dem Ernteplan.
        causeBed=bed;fromHarvestCalendar=true;reviewTab=CausesTab;  // ↳ Öffnet die Ursachen dieses Beets und erhält den ausgewählten Tag samt Seite.
    }  // ↳ Ende der Verknüpfung mit der Ursachenansicht.
    void CalendarStock(){  // ↳ Öffnet die Vorräte und merkt sich nur die Auswahl.
        var farm=V;int day=harvestDays[harvestDayIndex].Day,page=harvestBedPage;  // ↳ Sichert Tag und Seite vor dem Menüwechsel.
        App.Open("shop");  // ↳ Nutzt die vorhandene Lagerliste mit den echten Chargen.
        detailReturn=(farm,"Zurück zum Ernteplan",()=>{  // ↳ Der normale Menüwechsel löscht den Rückweg.
            if(V!=farm)return;  // ↳ Vermeidet die Rückkehr auf einen anderen Hof.
            OpenHarvestCalendar();  // ↳ Ein inzwischen gekaufter Korb verändert den freien Platz.
            int index=harvestDays.ToList().FindIndex(d=>d.Day==day);  // ↳ Sucht den ausgewählten Termin im neuen Plan.
            if(index<0)return;  // ↳ Bei entfallenem Termin bleibt der früheste Tag ausgewählt.
            PickHarvestDay(index);  // ↳ Kehrt zum richtigen Erntetag zurück.
            harvestBedPage=Math.Min(page,(harvestDays[index].Beds.Count-1)/HarvestPageSize);  // ↳ Begrenzt die Seite auf die verbliebenen Beete.
        });  // ↳ Ende des Rückwegs.
    }  // ↳ Ende der Lageransicht aus dem Ernteplan.
    internal string CalendarSpace {get;private set;}="";  // ↳ Zeigt den unverbindlichen Platzvergleich am ausgewählten Tag.
    void HarvestCalendarWindow(){  // ↳ Zeigt Tagesmengen links und die einzelnen Beete der Auswahl rechts.
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Ernteplan");  // ↳ Nennt Dorf, aktuellen Tag und verfügbare Hofkasse.
        LinkButton(951,111,160,43,saleList==null?"Übersicht":"Absatz",()=>reviewTab=OverviewTab,control:"Ernteplan Übersicht");  // ↳ Führt zu den neun Bereichen der Betriebsübersicht zurück.
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Ernteplan Tagesbuch");  // ↳ Wechselt direkt ins Tagesbuch.
        if(harvestDays.Count==0){  // ↳ Bietet einem unbepflanzten Hof einen Zugang zum Beetwerkzeug.
            T("Noch wächst nichts auf deinen Beeten.",263,236,990,24,Ink,false,true);  // ↳ Erklärt die leere Ansicht auch vor der ersten Aussaat.
            Paragraph("Lege mit dem Pinsel ein Beet an und säe eine Kultur aus. Dann siehst du hier den frühesten Tag und die erwartete Menge für jedes Beet.",263,295,785,Fade,4,18,26);  // ↳ Beschreibt den Weg vom ersten Beet zur Ernteprognose.
            Button(263,428,302,47,"Beete anlegen",()=>App.SwitchTool("hoe"),true,control:"Ernteplan Beete");  // ↳ Aktiviert den Beetpinsel ohne einen Auftrag zu erteilen.
            return;  // ↳ Beendet die leere Ansicht ohne Zugriff auf eine Tagesgruppe.
        }  // ↳ Ende der Anleitung für den ersten Anbau.
        LinkButton(781,111,160,43,"Vorräte",CalendarStock,control:"Ernteplan Vorräte");  // ↳ Führt zu Bestand, Verkauf und zusätzlichem Korbplatz.
        var active=harvestDays[harvestDayIndex];  // ↳ Liest die ausgewählte Tagesgruppe samt allen zugehörigen Beeten.
        int dayStart=harvestDayIndex/HarvestPageSize*HarvestPageSize;  // ↳ Zeigt die Tage auf der Seite der aktuellen Auswahl.
        string When(HarvestDay d)=>d.Day==F.Day?"Heute":d.Day==F.Day+1?"Morgen":"Tag "+d.Day;  // ↳ Kennzeichnet heutige und morgige Ernten direkt.
        T("FRÜHESTE REIFE",263,204,296,16,Green);  // ↳ Kennzeichnet alle Tage als frühestmögliche Termine.
        T($"{When(active)}   ·   {active.Units} Stück aus {active.Beds.Count} {(active.Beds.Count==1?"Beet":"Beeten")}",602,204,731,21,Ink,false,true);  // ↳ Zeigt die erwartete Menge aller Beete des gewählten Tages.
        DrawLine(new(579,189),new(579,728),Line,1.5f);  // ↳ Trennt die Tageswahl von der Beetliste.
        for(int i=dayStart;i<Math.Min(dayStart+HarvestPageSize,harvestDays.Count);i++){  // ↳ Zeichnet bis zu sieben Tage auf der aktuellen Seite.
            int index=i;  // ↳ Bindet den Tagesknopf an den Index dieses Schleifendurchlaufs.
            var day=harvestDays[i];  // ↳ Jede Schaltfläche gehört zu genau einem möglichen Erntetag.
            ChoiceButton(263,237+(i-dayStart)*60,293,49,$"{When(day)}   ·   {day.Units} Stück"+(day.MissingSpace>0?"   ·   Platz fehlt":""),()=>PickHarvestDay(index),i==harvestDayIndex,size:17,control:"Erntetag "+day.Day);  // ↳ Wechselt anhand des Tages und der gesamten Stückzahl die Beetliste.
        }  // ↳ Ende der Liste möglicher Erntetage.
        int start=harvestBedPage*HarvestPageSize;  // ↳ Schneidet die Beetliste erst nach der Berechnung des ganzen Tages zu.
        for(int i=start;i<Math.Min(start+HarvestPageSize,active.Beds.Count);i++){  // ↳ Zeichnet nur die aktuell sichtbaren Beete des Tages.
            var row=active.Beds[i];  // ↳ Verwendet dieselbe Prognose wie die Summenzeile.
            var crop=row.Crop;int bed=crop.Bed;  // ↳ Bindet beide Sprünge an die dauerhafte Beetnummer.
            int y=235+(i-start)*60;  // ↳ Berechnet die Zeilenhöhe relativ zur aktuellen Seite.
            T($"Beet {bed}   ·   {Valley.Content.Goods[crop.Crop].Name}",601,y+13,418,18,Ink,false,true);  // ↳ Identifiziert jedes Beet durch seine Nummer und die Kultur.
            string state=!row.ForStorage?"anders verplant":row.Partial?"Rest nach Teilernte":active.Day==F.Day?"erntereif":row.Thirsty?"Wasser fehlt":crop.Losing?"Verlust prüfen":"im Wachstum";  // ↳ Unterscheidet Resternte, Reife und unmittelbaren Pflegebedarf.
            T($"{crop.Units} Stück   ·   Güte {Valley.Content.Quality[crop.Grade]}   ·   {state}",601,y+37,420,16,row.Thirsty||crop.Losing?Rust:Green);  // ↳ Zeigt Menge, Güte und die vordringliche Information zur Pflege.
            LinkButton(1035,y+5,139,43,"Ursachen",()=>CalendarCauses(bed),size:16,control:"Ernteursachen "+bed,advice:"Zeigt die Gründe für die Güte und die voraussichtliche Menge dieses Beets.");  // ↳ Verknüpft den Eintrag mit den tatsächlichen Einflüssen auf Güte und Menge.
            Button(1186,y+5,151,43,"Zum Beet",()=>App.Inspect(bed,true),size:16,control:"Erntebeet "+bed,advice:"Zeigt dieses Beet auf dem Hof. Du entscheidest dort über Pflege und Ernte.");  // ↳ Zentriert das richtige Beet und öffnet dessen Angaben ohne Ernteauftrag.
        }  // ↳ Ende der einzelnen Erntezeilen.
        if(harvestDays.Count>HarvestPageSize){  // ↳ Zeigt die Tagesnavigation nur bei mehr als sieben Terminen.
            // Auch die Termine blättern mit Mengentasten. Bisher blieben sie am Rand ohne Hinweis matt (BP-136.01).
            PageButton(263,672,142,40,"Früher",()=>PickHarvestDay(dayStart-HarvestPageSize),blocked:dayStart>0?null:FirstHarvestDays,size:16,control:"Frühere Ernten");  // ↳ Wählt den ersten Tag der vorigen Seite, auf der ersten Seite matt mit Hinweis.
            PageButton(414,672,142,40,"Später",()=>PickHarvestDay(dayStart+HarvestPageSize),blocked:dayStart+HarvestPageSize<harvestDays.Count?null:LastHarvestDays,size:16,control:"Spätere Ernten");  // ↳ Wählt den ersten Tag der nächsten Seite, auf der letzten Seite matt mit Hinweis.
        }  // ↳ Ende der Tagesnavigation.
        if(active.Beds.Count>HarvestPageSize){  // ↳ Bietet bei vollen Erntetagen weitere Beetseiten an.
            T($"Beete {start+1} bis {Math.Min(start+HarvestPageSize,active.Beds.Count)} von {active.Beds.Count}",601,693,406,17,Fade);  // ↳ Nennt die sichtbare Spanne und die Gesamtzahl der Beete.
            // Blättern ist eine Mengentaste wie in den übrigen Listen. Am Rand nennt sie, warum es nicht weitergeht (BP-136.01).
            PageButton(1035,672,139,40,"Zurück",()=>harvestBedPage--,blocked:start>0?null:FirstHarvestBeds,size:16,control:"Erntebeete zurück");  // ↳ Blättert nur innerhalb des gewählten Tages zurück.
            PageButton(1186,672,151,40,"Weitere",()=>harvestBedPage++,blocked:start+HarvestPageSize<active.Beds.Count?null:LastHarvestBeds,size:16,control:"Weitere Erntebeete");  // ↳ Zeigt die nächsten Beete, auf der letzten Seite matt mit Hinweis.
        }  // ↳ Ende der Beetnavigation.
        CalendarSpace=$"Tag {active.Day} ohne Abgänge   ·   nach früheren Ernten {Many(active.FreeBefore,"Platz","Plätze")} frei   ·   {active.StorageUnits} nötig"+  // ↳ Zeigt den Rest nach den früheren Ernten bei unverändertem Bestand.
            (active.MissingSpace>0?$"   ·   {active.MissingSpace} zusätzlich nötig":"   ·   Platz reicht");  // ↳ Bezieht den Mehrbedarf nur auf die gewählte Tagesernte.
        T(CalendarSpace,263,742,1074,17,active.MissingSpace>0?Rust:Green);  // ↳ Eine mögliche Lieferung wird nicht als sicherer Abgang verrechnet.
        string note=active.ContractDue>0&&V.Contracts.FirstOrDefault(d=>Valley.PickupDays(d).Contains(active.Day)) is {} deal  // ↳ Der Vertrag kann auch eine andere Ware als die Tagesernte betreffen.
            ?$"Erst abends fällig   ·   {active.ContractDue} × {Valley.Content.Goods[deal.K].Name} im Liefervertrag. Vorher bleibt der Platz belegt."  // ↳ Die Abholung setzt genügend Ware der richtigen Güte voraus.
            :"Pro Beet zählt die nächste Ernte. Fehlendes Wasser oder eine Wachstumspause können die Reife verzögern.";  // ↳ Erklärt den frühestmöglichen Termin.
        T(note,263,774,1074,16,Fade);  // ↳ Weist auf die Beschränkung auf eine Ernte und mögliche Wachstumsverzögerungen hin.
    }  // ↳ Ende der geöffneten Tagesansicht.
}  // ↳ Ende der Hofbucherweiterung.
