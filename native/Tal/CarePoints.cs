using Godot;
namespace Tal;

public partial class Hud
{
    const int PointTab=5;  // ↳ Die Auswahl bleibt in der angehaltenen Morgenrunde.
    readonly List<int> carePoints=[];  // ↳ Reihenfolge der Klicks für Anzeige und Rücknahme, getrennt von der Wegplanung.
    internal bool PickingCare=>App.Panel=="morning"&&careTab==PointTab&&morning?.BelongsTo(V)==true;  // ↳ Nie eine fremde Runde bearbeiten.

    void CareButton(float x,float y,float width,bool dark=false){  // ↳ Eröffnet einen eigenen Plan ohne Direktauftrag und ohne gespeicherte Zone.
        Button(x,y,width,38,"Punkte wählen",()=>{  // ↳ Nur die Arbeit des gewählten Werkzeugs vorwählen.
            var tool=App.Tool;var saved=V.MorningSettings;  // ↳ Vor dem Öffnen das aktive Werkzeug lesen.
            App.Open("morning");  // ↳ Hält die Hofzeit während der Vorschau an.
            care=new(tool=="water"?CareWater.Bedarf:CareWater.Aus,tool=="weed",  // ↳ Für die Runde gilt der tatsächliche Bedarf je gewähltem Bereich.
                tool=="feed"?CareCompost.Alle:CareCompost.Aus,tool=="harvest"?CareHarvest.Alles:CareHarvest.Stehenlassen,  // ↳ Jäten, Ernten und Kompost nur bei entsprechender Wahl.
                saved.Keep,saved.IncludeTrials);  // ↳ Rücklage und Versuchsschutz des Hofs übernehmen.
            PickEstimate(0);careIndex=0;BeginCarePoints([]);  // ↳ Ohne vorgewählte Ziele starten.
        },blocked:V.CanPlanMorning?null:"Schließe zuerst deine Arbeit ab.",dark:dark,size:16,control:"Pflegepunkte",  // ↳ Der Direktweg ist weiterhin verfügbar.
            advice:"Eigene Beetbereiche einzeln auswählen und gemeinsam in der Morgenrunde prüfen. Gießen nach Bedarf.");  // ↳ Der Literwert des direkten Gießens gilt hier nicht.
    }  // ↳ Ende des Direkteinstiegs.

    void BeginCarePoints(IEnumerable<int> ids){  // ↳ Bereits manuell ausgelassene Bereiche bleiben draußen.
        carePoints.Clear();carePoints.AddRange(ids.Distinct());excludedBeds.Clear();  // ↳ Pro Bereich genau ein Eintrag.
        careTab=PointTab;PreviewCarePoints();  // ↳ Vorschau aufbauen, ohne die Kamera zu versetzen.
    }  // ↳ Ende des Auswahlwechsels.
    void PreviewCarePoints(){  // ↳ Nur nach einer Auswahländerung rechnen.
        careArea=carePoints.ToArray();App.NoteTime=0;RefreshMorning(care);  // ↳ Dieselbe Fachrechnung wie bei der späteren Freigabe.
    }  // ↳ Ende der Kostenprüfung.
    internal void UndoCarePoint(){  // ↳ Strg+Z und Knopf behandeln das letzte noch markierte Ziel gleich.
        if(!PickingCare||carePoints.Count==0)return;  // ↳ Eine leere Auswahl ist kein Auftrag.
        carePoints.RemoveAt(carePoints.Count-1);PreviewCarePoints();  // ↳ Vorschau an die kleinere Menge anpassen.
    }  // ↳ Ende der Rücknahme.
    internal void CareClick(Vector2 position,bool remove){  // ↳ Die Karte liefert den ganzen Pflegebereich, auch bei einer Mischkultur.
        if(!PickingCare)return;  // ↳ Schützt einen schon geschlossenen Plan.
        if(App.ToCell(position) is not Cell cell||V.At(cell) is not {Grows:true,Owner:0} site){  // ↳ Keine Fremdflächen oder Zwischenräume übernehmen.
            App.Tell("Klicke in ein eigenes Beet oder Gewächshaus.");return;  // ↳ Die bestehende Auswahl bleibt erhalten.
        }  // ↳ Ende der Zielprüfung.
        if(!carePoints.Remove(site.Id)){  // ↳ Erneutes Anklicken entfernt den ganzen Bereich.
            if(remove){App.Tell("Hier ist noch kein Pflegepunkt gesetzt.");return;}  // ↳ Umschalt darf nie einen neuen Punkt hinzufügen.
            carePoints.Add(site.Id);  // ↳ Teilbeete behalten eigene Kennungen.
        }  // ↳ Ende der Änderung.
        PreviewCarePoints();  // ↳ Wasser, Lager und Kompost sofort aktualisieren.
    }  // ↳ Ende der Punktauswahl.

    void CareMarks(){  // ↳ Nummern folgen der Markierung, die Route folgt erst in der Prüfung.
        for(int i=0;i<carePoints.Count;i++)if(V.By(carePoints[i]) is {} site){  // ↳ Entfernte Ziele nicht darstellen.
            Outline(site,Ochre,.26f,3.8f);  // ↳ Exakte Teilfläche zeigen.
            Mark(WorldView.Locate(site),(i+1).ToString(),Pine,Milk,54);  // ↳ Auch ohne Farbe erkennbar.
        }  // ↳ Ende der Ziele.
    }  // ↳ Ende der Kartenmarkierungen.

    void CarePointPanel(MorningRound p){  // ↳ Der zweite Schritt zeigt die verbindliche Vorschau einschließlich möglicher Teilmengen.
        int n=carePoints.Count,active=p.Beds.Count(b=>b.Active);  // ↳ Auswahl und ausführbare Ziele getrennt zählen.
        Side("Morgenrunde   /   Pflege","Punkte wählen",581);  // ↳ Verwendet dieselbe Fensterposition wie die anschließende Prüfung.
        string[] tasks=[care.Water==CareWater.Aus?"":care.Water==CareWater.Bedarf?"Gießen nach Bedarf":"Auffüllen",  // ↳ Auch einen schon angepassten Plan benennen.
            care.Weed?"Jäten":"",care.Compost!=CareCompost.Aus?"Düngen":"",care.Harvest!=CareHarvest.Stehenlassen?"Ernten":""];  // ↳ Keine stillschweigende Zusatzarbeit.
        string chosen=string.Join(" · ",tasks.Where(t=>t!=""));  // ↳ Nur aktivierte Arbeiten anzeigen.
        Hint(chosen==""?"Wähle die Arbeiten in der nächsten Ansicht.":chosen,Left,236,Span,Ink,17,22);  // ↳ Bearbeitung des Profils bleibt möglich.
        Box(Left,285,Span,113,Pine,12);  // ↳ Kurzer Überblick vor jeder Bestätigung.
        T($"{n} gewählt   ·   {active} mit Arbeit",Left+12,309,Span-24,18,Milk);  // ↳ Gezielt bearbeitete Flächen.
        T($"{Litres(p.Water)} Wasser   ·   {p.Compost} × Kompost",Left+12,342,Span-24,16,Ice);  // ↳ Nur tatsächlich vorgesehene Gaben.
        T($"{p.Harvest} × Ernte   ·   ca. {Math.Ceiling(p.Minutes)} Min.",Left+12,375,Span-24,16,Ice);  // ↳ Mit Wegen und Transport.
        Hint("Klick wählt einen Beetbereich. Ein weiterer Klick entfernt ihn. Bei Mischkultur zählt nur der angeklickte Teil.",Left,428,Span,Ink,16,21);  // ↳ Macht die Reichweite für Mischkulturen deutlich.
        Button(Left,511,169,38,"Punkt zurück",UndoCarePoint,blocked:n==0?"Noch keine Auswahl.":null,size:16);  // ↳ Die letzte Markierung entfernen.
        Button(Left+177,511,170,38,"Alle entfernen",()=>BeginCarePoints([]),blocked:n==0?"Noch keine Auswahl.":null,size:16);  // ↳ Betrifft nur die Vorschau.
        Hint(n==0?"Markiere ein oder mehrere eigene Beete.":p.Block!=""?p.Block:"Die Vorschau startet keine Arbeit.",Left,576,Span,p.Block!=""&&n>0?Rust:Green,15,19);  // ↳ Keine Freigabe ohne weitere Prüfung.
        CancelButton(Left,628,118,43,"Abbrechen",()=>App.Open(""),size:16,control:"Punkte verwerfen");  // ↳ Es ist noch nichts reserviert.
        Button(Left+126,628,221,43,"Auswahl prüfen",()=>{careTab=0;RefreshMorning(care);},  // ↳ Freigabe, Profil und Teilmengen bleiben in der Morgenrunde gebündelt.
            blocked:n==0?"Markiere zuerst ein Beet.":p.Beds.Count==0?p.Block:null,primary:true,size:17);  // ↳ Auch eine Auswahl ohne Bedarf kann nachgeprüft werden.
    }  // ↳ Ende der Auswahl.
}
