using Godot;  // ↳ Zeichnet die Kennzeichen in denselben Koordinaten wie die Bedienelemente.
namespace Tal;  // ↳ Verwendet die gemeinsamen Objekt- und Teilkennungen des Hofs.

public partial class Hud{  // ↳ Der Entwurf bleibt innerhalb des bereits geöffneten Inspektors.
    static string PieceKind(int part)=>part switch{1 or 2=>"Gartenstuhl",0=>"Sonnenschirm",ChairFinish.Table=>"Gartentisch",ChairFinish.Grass=>"Gräserkübel",ChairFinish.Lilac or ChairFinish.White=>"Hortensienkübel",_=>"Gartenterrasse"};  // ↳ Spricht das einzelne Möbel ohne interne Nummer an.
    static string TableSide(int part)=>part switch{1=>"links",2=>"rechts",0=>"Mitte",ChairFinish.Table=>"Tisch",ChairFinish.Grass=>"Gräser",ChairFinish.Lilac=>"Violett",ChairFinish.White=>"Hell",_=>"Terrasse"};  // ↳ Unterscheidet gleiche Namen anhand der Tischseite.
    internal string PartLabel(Site site,int part)=>V.MarkOf(site.Id,part)?.Name??(site.Kind=="terrace"?PieceKind(part):site.Spec.Name);  // ↳ Bevorzugt den selbst vergebenen Namen am jeweiligen Stück.
    int CurrentPiece(Site site)=>site.Kind=="terrace"&&App.Panel=="info"&&App.Selected==site.Id?App.TerracePart:-1;  // ↳ Bindet die Auswahl an den gerade geöffneten Platz.
    static readonly (string Name,int Colour)[] markPalette=[("Blau",0x256599),("Grün",0x26724a),("Rot",0xb34738),("Gold",0xc98617)];  // ↳ Eigene Farbnamen machen die Auswahl auch ohne Farbsehen verständlich.
    Site? markTarget;  // ↳ Bindet die Bestätigung an den ursprünglichen Standort und Zustand.
    SiteMark? markBefore,markDraft;  // ↳ Vergleich und Entwurf sind getrennt vom gespeicherten Kennzeichen.
    internal int? MarkPart=>markDraft?.Part;  // ↳ Ohne Entwurf ist auch kein Teil ausgewählt.
    static string MarkColourName(int colour){  // ↳ Suche und Vorschau benennen dieselbe Farbe.
        foreach(var tone in markPalette)if(tone.Colour==colour)return tone.Name;  // ↳ Löst die üblichen Farbtöne ohne neue Liste auf.
        return $"#{colour:X6}";  // ↳ Auch ein bereits gespeicherter freier Farbton bleibt unverändert lesbar.
    }  // ↳ Ende der Farbbezeichnung.
    void MarkIcon(float x,float y,MarkShape shape,int colour){  // ↳ Die zwanzig Pixel breite Form bleibt auch ohne Farberkennung unterscheidbar.
        void Paint(float r,Color ink){  // ↳ Zeichnet dieselbe Silhouette für Rand und Füllung.
            if(shape==MarkShape.Kreis)DrawCircle(new(x,y),r,ink,true,-1,true);  // ↳ Rundes Zeichen mit geglättetem Rand.
            else if(shape==MarkShape.Raute)DrawColoredPolygon([new(x,y-r),new(x+r,y),new(x,y+r),new(x-r,y)],ink);  // ↳ Die Spitzen zeigen genau auf die vier Achsen.
            else DrawRect(new Rect2(x-r,y-r,2*r,2*r),ink);  // ↳ Das Quadrat bleibt an der Schrift ausgerichtet.
        }  // ↳ Ende der Formwahl.
        Paint(10,Ink);Paint(8,Architecture.BoardTone(colour));  // ↳ Ein dunkler Rand grenzt helle Füllungen vom Fenster ab.
    }  // ↳ Ende der gemeinsamen Zeichnung.
    void MarkHeading(Site site,string title){  // ↳ Zeigt den Namen zusätzlich zum fachlichen Gegenstand.
        var mark=V.MarkOf(site.Id);  // ↳ Ein Stuhlname ersetzt nicht den Namen der gesamten Terrasse.
        if(mark==null)PanelTitle(title,Left,181,208,25,20,Ink);  // ↳ Die zweite Hälfte der Zeile bleibt für den Zugang frei, ein langer Name steht in zwei Zeilen.
        else{  // ↳ Oberhalb des persönlichen Namens bleibt die fachliche Bezeichnung erhalten.
            T(title,Left,172,208,17,Ink,false,true);  // ↳ Nennt weiterhin etwa die laufende Kultur.
            MarkIcon(Left+10,195,mark.Shape,mark.Colour);T(mark.Name,Left+25,195,183,16,Green);  // ↳ Der vollständige Name steht im Eingabefeld und am Knopf.
        }  // ↳ Ende des benannten Titels.
        LinkButton(1422,165,132,36,"Kennzeichen",()=>OpenMark(site.Id),size:15,control:"Kennzeichen",  // ↳ Die Leiste zum Anheften und Schließen endet über diesem Zugang.
            advice:site.Kind=="terrace"?"Namen und Zeichen der Terrasse bearbeiten":$"{title} · Nr. {site.Id} · Name und farbiges Zeichen bearbeiten");  // ↳ Der Platz selbst behält einen eigenen Namen.
    }  // ↳ Beendet die Überschrift des Grundobjekts.
    internal void OpenMark(int site,int part=-1){  // ↳ Auch die Hofsuche kann ein konkretes Teil nach der Inspektion öffnen.
        if(App.Panel!="info"||App.Target is not {Owner:0} target||target.Id!=site||App.FreshChoice!=null||Designing)return;  // ↳ Eine fremde Auswahl oder offene Entscheidung wird nicht übergangen.
        if(part!=CurrentPiece(target)||part is <-1 or >ChairFinish.Last)return;  // ↳ Verwirft einen Aufruf von einer inzwischen verlassenen Einzelkarte.
        if(markTarget==target&&MarkPart==part)return;  // ↳ Erneute Auswahl desselben Teils erhält den Entwurf.
        DismissEdit();ClearCursor();markTarget=target;markBefore=V.MarkOf(site,part);  // ↳ Ein Wechsel beginnt beim gespeicherten Namen des neuen Teils.
        markDraft=markBefore??new(site,part,"",markPalette[0].Colour,MarkShape.Kreis);  // ↳ Das leere Namensfeld erzeugt noch keinen Eintrag.
    }  // ↳ Ende der Zielwahl.
    internal bool CloseMark(){  // ↳ Schließt nur diese Unteransicht und gibt den bisherigen Inspektor wieder frei.
        if(markDraft==null)return false;  // ↳ Ohne Eingabe bleibt die bisherige Tastaturbedienung unangetastet.
        markTarget=null;markBefore=markDraft=null;DismissEdit();ClearCursor();return true;  // ↳ Verwahrt weder Text noch Farbauswahl für einen anderen Gegenstand.
    }  // ↳ Ende des Verwerfens.
    bool MarkPanel(Site site){  // ↳ Verwendet den gemeinsamen Rahmen und die bestehende Texteingabe.
        if(markDraft is not {} draft)return false;  // ↳ Ohne offene Wahl zeichnet der normale Inspektor weiter.
        if(site!=markTarget||site.Owner!=0||draft.Part!=CurrentPiece(site)){CloseMark();return false;}  // ↳ Ein Wechsel des Stücks beendet den alten Entwurf.
        var previous=markBefore;bool terrace=site.Kind=="terrace";  // ↳ Behält das bisherige Zeichen für den Vergleich beim Speichern.
        Side(terrace?PieceKind(draft.Part):$"Objekt · Nr. {site.Id}","Kennzeichen",565);  // ↳ Der Editor gilt nur für das gewählte Stück.
        T(terrace?PartLabel(site,draft.Part):site.Spec.Name,Left,242,Span,19,Ink,false,true);  // ↳ Zeigt den bisherigen Namen während der Eingabe.
        T($"Name · bis {SiteMark.MaxLength} Zeichen",Left,284,Span,16,Green);  // ↳ Die gültige Länge bestimmt der Spielkern.
        SearchField("mark.name",Left,301,Span,draft.Name,text=>{  // ↳ Verwendet die vorhandene Eingabe samt Tastaturfokus und Löschtaste.
            if(markDraft is {} current&&current.Site==draft.Site&&current.Part==draft.Part)markDraft=current with{Name=text};  // ↳ Mehrere Eingaben pro Bild betreffen nur das geöffnete Teil.
        },"Eigener Name");  // ↳ Ein leerer Text wird nicht als Löschauftrag verstanden.
        void Shape(int col,MarkShape symbol){  // ↳ Bietet alle Formen ohne besondere Zeichensätze an.
            ChoiceButton(Left+118*col,356,110,37,symbol.ToString(),()=>{if(markDraft==draft)markDraft=draft with{Shape=symbol};},  // ↳ Die Formwahl verändert den Namen nicht.
                draft.Shape==symbol,size:16,control:"Zeichen "+symbol);  // ↳ Die gewählte Form ist auch am Text erkennbar.
        }  // ↳ Ende der Formauswahl.
        Shape(0,MarkShape.Kreis);Shape(1,MarkShape.Raute);Shape(2,MarkShape.Quadrat);  // ↳ Eine Zeile mit drei getrennten Trefferflächen.
        for(int i=0;i<markPalette.Length;i++){  // ↳ Vier kurze Farbnamen passen neben die anderen Bedienelemente.
            var tone=markPalette[i];  // ↳ Bindet die Wahl an genau diesen Farbton.
            ChoiceButton(Left+88*i,405,82,37,tone.Name,()=>{if(markDraft==draft)markDraft=draft with{Colour=tone.Colour};},  // ↳ Ändert nur den Entwurf, niemals das Material.
                draft.Colour==tone.Colour,size:16,control:"Farbe "+tone.Name);  // ↳ Die Auswahl funktioniert auch ohne Pipette oder Modell.
        }  // ↳ Ende der Farbwahl.
        string? name=SiteMark.Canonical(draft.Name);  // ↳ Vorschau und endgültige Freigabe verwenden dieselbe Schreibweise.
        MarkIcon(Left+13,470,draft.Shape,draft.Colour);  // ↳ Zeigt das persönliche Zeichen noch vor der Bestätigung.
        T($"{draft.Shape} · {MarkColourName(draft.Colour)}",Left+34,470,Span-34,17,Ink);  // ↳ Beschreibt auch bei vermindertem Farbsehen den aktuellen Entwurf.
        bool stale=V.MarkOf(site.Id,draft.Part)!=previous;  // ↳ Eine zwischenzeitliche Änderung erfordert einen neuen Blick.
        string? issue=stale?"Kennzeichen geändert. Öffne es erneut.":name==null?"Gib einen gültigen Namen ein.":  // ↳ Die Eingabe darf weder unzulässig noch leer sein.
            previous==(draft with{Name=name})?"Dieses Kennzeichen ist bereits gesetzt.":null;  // ↳ Gleiche Kennzeichen an anderen Objekten sind erlaubt.
        T(name??"Noch kein gültiger Name",Left,503,Span,18,Ink,false,true);  // ↳ Zeigt vor der Übernahme die bereinigte Schreibweise.
        T(issue??"Nur für dieses Stück · kostenlos",Left,535,Span,16,issue==null?Green:Fade);  // ↳ Eine Auswahl gilt nie für benachbarte Stücke.
        Button(Left,555,Span,38,"Kennzeichen entfernen",()=>{  // ↳ Nur die ausdrücklich gewählte Teilkennung entfernen.
            if(markDraft==draft&&previous!=null&&App.Act(V.RemoveMark(site,draft.Part,previous)))CloseMark();  // ↳ Der Kern prüft die ursprüngliche Kennzeichnung noch einmal.
        },blocked:stale?issue:previous==null?"Hier ist noch kein Kennzeichen gesetzt.":null,size:16,control:"Kennzeichen entfernen");  // ↳ Ohne gespeicherten Eintrag gibt es nichts zu entfernen.
        Button(Left,610,137,43,"Zurück",()=>CloseMark(),size:16,control:"Kennzeichen zurück",advice:"Verwirft die Vorschau und zeigt das Objekt.");  // ↳ Kehrt ohne Buchung zum Inspektor zurück.
        Button(Left+145,610,202,43,"Übernehmen",()=>{  // ↳ Bindet die Freigabe an die sichtbare Vorschau.
            if(markDraft==draft&&App.Act(V.SetMark(site,draft.Part,draft.Name,draft.Colour,draft.Shape,previous)))CloseMark();  // ↳ Nur eine erfolgreiche Prüfung beendet die Bearbeitung.
        },blocked:issue,primary:true,size:16,control:"Kennzeichen übernehmen");  // ↳ Stellt keine automatische Gruppenänderung bereit.
        return true;  // ↳ Die Grundansicht bleibt unter der Bearbeitung ausgeblendet.
    }  // ↳ Ende des Kennzeichenfensters.
}  // ↳ Ende der Inspektorerweiterung.
