using Bloom;  // ↳ Verwendet die Portionen und den Ertrag des gemeinsamen Saatmusters.
using Godot;  // ↳ Wandelt den Klick im Hof in eine Position auf der Beetoberfläche um.
namespace Tal;  // ↳ Die Punktauswahl bleibt Teil des normalen Saatfensters.

public partial class Main  // ↳ Hält den flüchtigen Entwurf getrennt von bereits beauftragter Saat.
{  // ↳ Beginn der Punktauswahl.
    internal Site? SeedHoverSite;  // ↳ Gilt nur für die Vorschau vor dem ersten Saatpunkt.
    readonly List<PlantOffset> seedPoints=[];  // ↳ Die Reihenfolge entspricht den nummerierten Pflanzen.
    readonly List<string> seedCultures=[];  // ↳ Behält für jeden gesetzten Punkt die beim Klick gewählte Kultur.
    internal IReadOnlyList<string> SeedCultures=>seedCultures;  // ↳ Ordnet die nummerierten Marken den beiden Pflegebereichen zu.
    internal MixedPointPlan? MixedPreview {get;private set;}  // ↳ Hält die geprüften Umrisse bis zum nächsten Eingriff fest.
    internal string? MixedBlock {get;private set;}  // ↳ Ein vorübergehender Mangel nach dem Entfernen lässt keine Teilbuchung zu.
    internal bool MixedSeeds=>MixedPreview!=null||MixedBlock!=null;  // ↳ Ein gemischter Entwurf bleibt auch ohne gültige Trennlinie gesperrt.
    internal string? CountBlock=>MixedSeeds?"Für zwei Kulturen setzt du die Punkte einzeln.":  // ↳ Anzahl darf keine der beiden Kulturen überschreiben.
        seedCultures.Count>0&&PointSeedCrop!=seedCultures[0]?"Wähle für Anzahl wieder die bereits gesetzte Kultur.":null;  // ↳ Schützt das erste Saatgut beim vorbereiteten Wechsel.
    sealed record SavedPoints(Site Target,string Next,bool Count,string[] Crops,PlantOffset[] Points);  // ↳ Beim Marktbesuch nur die gesetzten Punkte dieser Spielsitzung halten.
    SavedPoints? waitingPoints;  // ↳ Ein vorgemerkter Entwurf bindet weder Boden noch Saat.
    internal bool HasWaitingPoints=>waitingPoints!=null;  // ↳ Der Rückweg wird nur bei einem gemerkten Entwurf eingeblendet.
    internal bool RememberPoints(){  // ↳ Vor dem Fensterwechsel eine eigene Kopie der Listen anlegen.
        if(!PointSeedsActive||!PointSupplyOpen||seedPoints.Count==0||V.By(PointSeedBed) is not {} site)return false;  // ↳ Der Verweis muss noch zum aktuellen Entwurf gehören.
        waitingPoints=new(site,PointSeedCrop,SeedByCount,[..seedCultures],[..seedPoints]);return true;  // ↳ Kein Spielbefehl und keine Änderung am Speicherformat.
    }  // ↳ Ende der Übergabe an den Fachmarkt.
    internal void ResumePoints(){  // ↳ Den Entwurf nur auf derselben, weiterhin gültigen Fläche öffnen.
        if(waitingPoints is not {} draft||Panel!="seeds")return;  // ↳ Nie einen zweiten Hof oder eine andere Ansicht überschreiben.
        int id=draft.Target.Id;  // ↳ Die frühere Fläche anhand ihrer festen Kennung prüfen.
        if(V.By(id)!=draft.Target||V.F.Find(id) is not {Crop:""}){  // ↳ Kein stiller Wechsel des Ortes bei Umbau, Teilung oder Belegung.
            waitingPoints=null;Tell("Das Beet ist verändert oder belegt. Wähle eine neue Fläche.");return;  // ↳ Eine veraltete Auswahl nachvollziehbar aufheben.
        }  // ↳ Die Geometrie stimmt weiterhin mit den Punkten überein.
        MixedPointPlan? plan=null;  // ↳ Eine frühere Übersichtszeichnung ersetzt nicht die aktuelle Prüfung.
        var check=draft.Crops.Any(k=>k!=draft.Crops[0])?V.PlanMixedPoints(id,draft.Crops,draft.Points,out plan):  // ↳ Beide Zugänge und die aktuelle Belegung kontrollieren.
            V.SketchSowPoints(id,draft.Crops[0],draft.Points);  // ↳ Laufende Arbeiten und Nachbarpunkte erneut prüfen.
        if(!check.Ok){Tell(check.Message);return;}  // ↳ Bei einer vorläufigen Sperre einen weiteren Versuch erlauben.
        BeginPointSeeds(id,draft.Count);PointSeedCrop=draft.Next;  // ↳ Werkzeug und nächste Art wie vor dem Einkauf herstellen.
        seedCultures.AddRange(draft.Crops);seedPoints.AddRange(draft.Points);  // ↳ Reihenfolge und manuelle Positionen unverändert übernehmen.
        SeedCountText=seedPoints.Count.ToString();SeedDistributed=draft.Count;MixedPreview=plan;  // ↳ Bei einer Anzahl die angezeigte Verteilung beibehalten.
        waitingPoints=null;UpdateSeedSpacing();Focus(draft.Target);  // ↳ Den Spieler zum richtigen Beet führen. Die Anzeige liest nun den aktuellen Vorrat.
    }  // ↳ Ende der Rückkehr zur Punktsaat.

    internal bool PointSupplyOpen;  // ↳ Die Saatübersicht gehört zum laufenden Entwurf.
    internal bool SeedByCount {get;private set;}  // ↳ Im Zahlenmodus wählt ein Weltklick nur das Ziel.
    internal string SeedCountText {get;private set;}="1";  // ↳ Hält auch eine ungültige Eingabe bis zur Korrektur sichtbar.
    internal bool SeedDistributed {get;private set;}  // ↳ Nur eine zur aktuellen Zahl passende Verteilung ist bestätigungsfähig.
    internal SeedSpacing? SeedSpacingA {get;private set;}  // ↳ Enthält die Einzelkultur oder den ersten tatsächlichen Pflegebereich.
    internal SeedSpacing? SeedSpacingB {get;private set;}  // ↳ Der zweite Wert gehört nur zur gegenüberliegenden Teilfläche.
    internal bool SeedNutrients=>V.F.Options.Nutrients;  // ↳ Ohne Nährstoffregel bleibt gemeinsame Wurzelfläche ohne zusätzlichen Wachstumsstress.
    internal IReadOnlyList<PlantOffset> SeedPoints=>seedPoints;  // ↳ Gibt die bestätigungsfähigen Punkte für die Vorschau frei.
    internal int PointSeedBed {get;private set;}  // ↳ Ein Entwurf gehört immer nur zu einem Beet.
    internal string PointSeedCrop {get;private set;}="";  // ↳ Legt die Kultur des nächsten Klicks fest.
    internal bool PointSeedsActive=>Panel=="seeds"&&PointSeedCrop!="";  // ↳ Andere Werkzeuge verwenden weiter die normale Flächenauswahl.
    internal string PointSeedIssue {get;private set;}="";  // ↳ Erklärt den letzten abgelehnten Klick am Entwurf.
    void UpdateSeedSpacing(){  // ↳ Berechnet die Vorschau nur bei bestätigten Änderungen der Setzpunkte.
        SeedSpacingA=SeedSpacingB=null;  // ↳ Entfernt alte Angaben nach Rücknahme oder ungültig gewordener Teilung.
        if(seedPoints.Count==0||MixedBlock!=null)return;  // ↳ Kein Vergleich für leere oder derzeit gesperrte Flächen.
        if(MixedPreview is {} plan){  // ↳ Die Lage der Teilbeete bestimmt A und B unabhängig von der Klickfolge.
            SeedSpacingA=Valley.SeedSpacingFor(plan.FirstCrop,plan.FirstPoints);  // ↳ Vergleicht nur die tatsächlichen Positionen in Bereich A.
            SeedSpacingB=Valley.SeedSpacingFor(plan.SecondCrop,plan.SecondPoints);  // ↳ Eine Trennlinie erzeugt zwei getrennte Wurzelbestände.
        }else SeedSpacingA=Valley.SeedSpacingFor(seedCultures[0],seedPoints);  // ↳ Die nächste Werkzeugauswahl ändert die bereits gesetzte Art nicht.
    }  // ↳ Ende der Aktualisierung ohne Auftrag oder Speicherung.

    void ClearSeedPositions(){  // ↳ Verwirft nur Positionen und lässt das ausgewählte Beet bestehen.
        PointSupplyOpen=false;  // ↳ Eine neue Fläche beginnt in der Punktansicht.
        seedCultures.Clear();MixedPreview=null;MixedBlock=null;  // ↳ Vergisst die Aufteilung zusammen mit den Positionen.
        seedPoints.Clear();SeedDistributed=false;SeedSpacingA=SeedSpacingB=null;PointSeedIssue="";  // ↳ Eine alte Menge darf nicht mehr gebucht werden.
    }  // ↳ Ende von ClearSeedPositions.

    void ClearPointSeeds(){  // ↳ Verwirft bei einem Werkzeugwechsel auch die Bindung an das alte Beet.
        ClearSeedPositions();SeedHoverSite=null;PointSeedBed=0;PointSeedCrop="";SeedByCount=false;SeedCountText="1";  // ↳ Der Hofzustand bleibt unverändert.
    }  // ↳ Ende von ClearPointSeeds.

    internal void BeginPointSeeds(int bed,bool byCount=false){  // ↳ Übernimmt ein gezielt geöffnetes Beet oder wartet auf die erste Auswahl im Hof.
        ClearPointSeeds();PointSeedCrop=Crop;PointSeedBed=bed;SeedByCount=byCount;NoteTime=0;  // ↳ Verändert die zuvor gewählte Reihendichte nicht.
    }  // ↳ Ende von BeginPointSeeds.

    internal void PickPointCrop(int index){  // ↳ Wechselt die Saat für den nächsten Punkt ohne den bisherigen Entwurf zu verlassen.
        if(!PointSeedsActive||SeedByCount||(uint)index>=CropsList.Length)return;  // ↳ Ignoriert Eingaben eines bereits geschlossenen Menüs.
        PointSeedCrop=CropsList[index];PointSeedIssue=ThirdCrop??"";  // ↳ Informiert schon vor dem nächsten Klick über die Begrenzung.
    }  // ↳ Ende von PickPointCrop.

    string? ThirdCrop=>MixedSeeds&&!seedCultures.Contains(PointSeedCrop)?  // ↳ Prüft die Arten nur bei der Wahl oder beim Klick.
        "Höchstens zwei Kulturen. Wähle eine der beiden angezeigten Arten.":null;  // ↳ Lässt die bereits gültige Mischung unberührt.

    internal void SeedMode(bool byCount){  // ↳ Erhält die vorhandenen Punkte bis zur ausdrücklichen Neuverteilung oder Änderung der Zahl.
        if(SeedByCount==byCount||byCount&&CountBlock!=null)return;  // ↳ Ein weiterer Klick auf den aktiven Reiter verändert nichts.
        SeedByCount=byCount;PointSeedIssue="";SeedDistributed=false;  // ↳ Manuelle Punkte gelangen nur im Einzelmodus direkt in den Auftrag.
        if(byCount)SeedCountText=Math.Max(1,seedPoints.Count).ToString();  // ↳ Übernimmt die bisherige Zahl als Vorschlag.
    }  // ↳ Ende von SeedMode.

    internal void SetSeedCount(string text){  // ↳ Bindet Textfeld und Schieber an dieselbe Mengenwahl.
        if(!PointSeedsActive||!SeedByCount||text==SeedCountText)return;  // ↳ Ignoriert alte Steuerelemente beim Schließen der Karte.
        ClearSeedPositions();SeedCountText=text;  // ↳ Auch eine unvollständige Eingabe hebt die Verteilung sofort auf.
    }  // ↳ Ende von SetSeedCount.

    internal bool SeedCountValid(int limit,out int count)=>  // ↳ Lässt weder Bruchteile noch eine stillschweigende Begrenzung auf den alten Wert zu.
        int.TryParse(SeedCountText,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out count)&&count>=1&&count<=limit;  // ↳ Die Beetfläche bestimmt das Maximum.

    internal void DistributePointSeeds(){  // ↳ Führt die Verteilung ausschließlich auf ausdrücklichen Wunsch aus.
        if(!PointSeedsActive||!SeedByCount||SeedDistributed||CountBlock!=null||V.F.Find(PointSeedBed) is not {Crop:""} bed)return;  // ↳ Keine wiederholte Verteilung beim Doppelklick.
        int max=Planting.For(Valley.Content.Goods[PointSeedCrop],0).On(bed.SquareMetres).Plants;  // ↳ Dieselbe Kapazität begrenzt manuelle Klicks.
        if(!SeedCountValid(max,out int count))return;  // ↳ Ungültige Eingaben bleiben zur Korrektur im Feld.
        var result=V.DistributeSeeds(PointSeedBed,PointSeedCrop,count,out var points);  // ↳ Die Geometrie gehört dem Kern.
        if(result.Ok)result=V.SketchSowPoints(PointSeedBed,PointSeedCrop,points);  // ↳ Prüft die Saatquelle und Vorräte ohne Vorabbuchung.
        if(!result.Ok){PointSeedIssue=result.Message;return;}  // ↳ Erklärt eine fehlende Verteilung auf der Karte.
        ClearSeedPositions();seedCultures.AddRange(Enumerable.Repeat(PointSeedCrop,points.Length));  // ↳ Auch die verteilten Pflanzen behalten ihre Art beim anschließenden Wechsel zu Einzeln.
        seedPoints.AddRange(points);SeedDistributed=true;UpdateSeedSpacing();  // ↳ Ersetzt die bisherigen Punkte durch die genaue Vorschau.
    }  // ↳ Ende von DistributePointSeeds.

    void RemoveSeed(int index){  // ↳ Ermöglicht auch die gezielte Korrektur eines automatisch gesetzten Punkts.
        seedPoints.RemoveAt(index);PointSeedIssue="";SeedDistributed=false;  // ↳ Erhält alle übrigen Pflanzen in ihrer Reihenfolge.
        seedCultures.RemoveAt(index);MixedPreview=null;MixedBlock=null;  // ↳ Entfernt die zugehörige Art und verwirft den veralteten Schnitt.
        if(seedCultures.Count>1&&seedCultures.Any(c=>c!=seedCultures[0])){  // ↳ Nur zwei tatsächlich verbliebene Arten erfordern eine neue Trennung.
            var result=V.PlanMixedPoints(PointSeedBed,seedCultures,seedPoints,out var plan);  // ↳ Beim Entfernen darf sich die passende Metergrenze ändern.
            MixedPreview=plan;MixedBlock=result.Ok?null:result.Message;  // ↳ Behält die übrigen Positionen auch bei fehlender Saat zur Korrektur.
        }  // ↳ Ende der neuen Flächenprüfung.
        UpdateSeedSpacing();  // ↳ Erst nach der erneuten Prüfung der verbleibenden Teilflächen vergleichen.
        if(seedPoints.Count==0)PointSeedBed=0;  // ↳ Der nächste Klick darf wieder ein anderes Beet wählen.
    }  // ↳ Ende von RemoveSeed.

    internal void UndoPointSeed(){  // ↳ Nimmt nur den letzten gültigen Punkt zurück.
        if(!PointSupplyOpen&&!SeedByCount&&seedPoints.Count>0)RemoveSeed(seedPoints.Count-1);  // ↳ Im Zahlenmodus bleiben Menge und Verteilung zusammen.
    }  // ↳ Ende von UndoPointSeed.

    internal Vector2? SeedScreen(Site site,PlantOffset seed){  // ↳ Teilt die Position zwischen Anzeige und Auswahl einzelner Nummern.
        var offset=seed.Metres;  // ↳ Verwendet dieselbe Position wie die spätere Wurzel.
        var p=World.OnGround(new((float)site.X+offset.X,Architecture.BedLift(site)+.02f,(float)site.Z+offset.Y));  // ↳ Hebt die Nummer knapp über die Beetoberfläche.
        return World.Eye.IsPositionBehind(p)?null:World.Eye.UnprojectPosition(p);  // ↳ Blendet Pflanzen hinter der Kamera aus.
    }  // ↳ Ende von SeedScreen.

    internal float SeedRadius(int index)=>(index<99?12:17)+(MixedPreview==null?0:4);  // ↳ Hält Beschriftung und Trefferfläche auch bei einer Bereichskennung deckungsgleich.

    void PointSeedClick(Vector2 screen,bool remove){  // ↳ Wertet pro Loslassen genau einen Ort auf der sichtbaren Beetfläche aus.
        if(PointSupplyOpen)return;  // ↳ Klicks neben der Auskunft dürfen die Standorte nicht verändern.
        if(remove&&!SeedByCount&&PointSeedBed!=0&&V.By(PointSeedBed) is {} target){  // ↳ Umschalt wählt die nächste sichtbare Nummer zum Entfernen.
            int index=-1;float best=float.PositiveInfinity;  // ↳ Ein Klick zwischen den Nummern darf keinen Punkt löschen.
            for(int i=0;i<seedPoints.Count;i++)if(SeedScreen(target,seedPoints[i]) is {} at){  // ↳ Berücksichtigt Zoom und Kameradrehung.
                float distance=at.DistanceSquaredTo(screen);  // ↳ Verwendet die Bildschirmfläche des nummerierten Kreises.
                if(distance<best&&distance<=SeedRadius(i)*SeedRadius(i)){best=distance;index=i;}  // ↳ Bei Überlagerung gilt der nächste Mittelpunkt.
            }  // ↳ Ende der Trefferauswahl.
            if(index>=0)RemoveSeed(index);else PointSeedIssue="Klicke zum Entfernen direkt auf eine Nummer.";  // ↳ Löscht nur den ausgewählten Punkt.
            return;  // ↳ Kein Nachsetzen durch dieselbe Eingabe.
        }  // ↳ Ende des Radierens.
        if(remove&&!SeedByCount){PointSeedIssue="Es gibt noch keinen Punkt zum Entfernen.";return;}  // ↳ Umschalt legt nie eine neue Pflanze an.
        if(PointTarget(screen) is not {Kind:"bed",Owner:0} site||V.F.Find(site.Id) is not {Crop:""}){  // ↳ Sperrt Wiese, Gewächshaus und bereits bepflanzte Flächen.
            PointSeedIssue="Klicke in ein eigenes leeres Freilandbeet.";return;  // ↳ Keine automatische Aussaat außerhalb des Entwurfs.
        }  // ↳ Ende der Standortprüfung.
        if(SeedByCount){  // ↳ Ein Klick bestimmt im Zahlenmodus nur die Fläche für den Regler.
            if(site.Id!=PointSeedBed){ClearSeedPositions();PointSeedBed=site.Id;SeedCountText="1";}  // ↳ Verhindert eine Übernahme von Punkten aus einem anderen Beet.
            PointSeedIssue="";return;  // ↳ Auch ein Doppelklick verteilt oder sät nichts.
        }  // ↳ Ende der Beetwahl.
        if(PointSeedBed!=0&&PointSeedBed!=site.Id){PointSeedIssue="Bleibe im ausgewählten Beet oder brich die Punktsaat ab.";return;}  // ↳ Kein Vermischen zweier Bereiche.
        if(World.Ground(screen,Architecture.BedLift(site)) is not {} hit){PointSeedIssue="Klicke auf die Beetfläche.";return;}  // ↳ Berücksichtigt den Höhenversatz eines Hochbeets.
        var next=PlantOffset.At(new(hit.X-(float)site.X,hit.Z-(float)site.Z));  // ↳ Rechnet wie beim Versetzen einer Pflanze ab der Beetmitte in Zentimetern.
        if(ThirdCrop is {} issue){PointSeedIssue=issue;return;}  // ↳ Kein unbemerkter Ersatz der ausgewählten dritten Art.
        bool mixed=MixedSeeds||seedCultures.Count>0&&PointSeedCrop!=seedCultures[0];  // ↳ Der erste abweichende Punkt eröffnet die Mischkultur.
        seedPoints.Add(next);seedCultures.Add(PointSeedCrop);  // ↳ Position und Art werden stets gemeinsam geprüft.
        MixedPointPlan? plan=null;  // ↳ Eine fehlgeschlagene Probe darf die gültige Vorschau nicht ersetzen.
        var check=mixed?V.PlanMixedPoints(site.Id,seedCultures,seedPoints,out plan,MixedPreview):  // ↳ Bei Ablehnung gelten die Kennungen der weiterhin sichtbaren Teilbeete.
            V.SketchSowPoints(site.Id,PointSeedCrop,seedPoints);  // ↳ Für eine Kultur bleibt der bisherige Auftrag unverändert.
        if(!check.Ok){  // ↳ Ein untrennbarer oder nicht gedeckter Punkt ändert den bisherigen Entwurf nicht.
            seedPoints.RemoveAt(seedPoints.Count-1);seedCultures.RemoveAt(seedCultures.Count-1);  // ↳ Entfernt nur den gerade versuchten Zusatz.
            PointSeedIssue=check.Message;return;  // ↳ Gibt den Grund am geöffneten Saatfenster aus.
        }  // ↳ Ende der Ablehnung.
        MixedPreview=plan;MixedBlock=null;  // ↳ Speichert die zwei Pflegeflächen nur nach erfolgreicher Prüfung.
        PointSeedBed=site.Id;UpdateSeedSpacing();PointSeedIssue="";  // ↳ Erst ein gültiger Punkt bindet das Beet.
    }  // ↳ Ende von PointSeedClick.

    internal void ConfirmPointSeeds(){  // ↳ Der einzige Einstieg in den echten Saatauftrag.
        if(!PointSeedsActive||PointSupplyOpen||seedPoints.Count==0)return;  // ↳ Verhindert einen zweiten Auftrag aus einem früheren Fenster.
        if(SeedByCount&&(!SeedDistributed||!SeedCountValid(seedPoints.Count,out int count)||count!=seedPoints.Count))return;  // ↳ Selbst bei noch sichtbarem altem Knopf nur die neue Verteilung zulassen.
        if(MixedBlock!=null)return;  // ↳ Verhindert bei einer gesperrten Aufteilung den Rückfall auf eine einzelne Kultur.
        var result=MixedPreview!=null?V.SowMixedPoints(PointSeedBed,seedCultures,seedPoints):  // ↳ Die beiden Pflegebereiche erhalten eine gemeinsame verbindliche Freigabe.
            V.SowPoints(PointSeedBed,seedCultures[0],seedPoints);  // ↳ Die gesetzte Art zählt, auch wenn am Auswahlfeld bereits eine andere steht.
        if(Act(result))Open("");else PointSeedIssue=result.Message;  // ↳ Bei einem Fehler bleiben die Punkte korrigierbar.
    }  // ↳ Ende von ConfirmPointSeeds.
}  // ↳ Ende der Eingabe für die Punktsaat.

public partial class Hud  // ↳ Zeichnet den Entwurf auf der Welt und seine Auswirkungen in der bestehenden Seitenkarte.
{  // ↳ Beginn der Anzeige.
    void PointSeedMarks(){  // ↳ Ersetzt die reguläre Reihenvorschau während der Punktsaat.
        SeedLabels?.Clear();  // ↳ Die Bedienprobe liest nur die Zeichen des aktuellen Bildes.
        var site=App.PointSeedBed>0?V.By(App.PointSeedBed):App.SeedHoverSite;  // ↳ Vor dem ersten Klick folgt die Umrandung dem Zeiger.
        if(site is not {Owner:0,Kind:"bed"}||F.Find(site.Id) is not {Crop:""})return;  // ↳ Keine Markierung einer fremden oder inzwischen belegten Fläche.
        var split=App.MixedPreview;  // ↳ Die Suche nach einer Trennlinie läuft nur bei Änderungen des Entwurfs.
        if(split!=null){  // ↳ Hebt beide geprüften Ränder ohne erneute Triangulation hervor.
            Outline(split.First,Mint,0,4);  // ↳ Zeigt den ersten Pflegebereich passend zu den Marken A.
            Outline(split.Second,Ochre,0,4);  // ↳ Die zweite Kontur macht auch die gemeinsame Trennkante sichtbar.
        }else Outline(site,Mint,.22f,3.8f);  // ↳ Verwendet auch für geschwungene Beete den wirklichen Rand.
        int first=0,other=0;  // ↳ Beginnt für jede Teilfläche eine eigene Zählung.
        for(int i=0;i<App.SeedPoints.Count;i++){  // ↳ Behält die globale Klickfolge für Auswahl und Rücknahme bei.
            string section=split?.Section(App.SeedCultures[i])??"";  // ↳ Verwendet dieselbe Kennung wie die Abstandsprüfung.
            bool second=section=="B";  // ↳ Unterscheidet die beiden Farben auch bei umgekehrter Pflanzfolge.
            int index=second?other++:first++;  // ↳ Auch hinter der Kamera liegende Punkte behalten ihren Platz in der Folge.
            if(App.SeedScreen(site,App.SeedPoints[i]) is not {} at)continue;  // ↳ Verwendet denselben Mittelpunkt wie Umschalt und Klick.
            float r=App.SeedRadius(i);  // ↳ Verwendet dieselbe Größe wie beim gezielten Entfernen.
            string number=Valley.SeedNumber(index,section);  // ↳ Kennzeichnet jede sichtbare Pflanze mit ihrer Nummer im späteren Bestand.
            Color edge=split!=null&&!second?Mint:Ochre;  // ↳ Unterscheidet den ersten Bereich von der ungeteilten Vorschau.
            DrawCircle(at,r+1,edge);DrawCircle(at,r,second?Ochre:Pine);  // ↳ Zeichnet die Flächenfarben unter die neue Nummer.
            T(number,at.X-r,at.Y,2*r,14,second?Pine:Milk,true);  // ↳ Zeigt die Nummer der Pflanze innerhalb des zugehörigen Bereichs.
            SeedLabels?.Add(number);  // ↳ Vergleicht die echte Beschriftung mit der Meldung zum gesetzten Punkt.
            if(SeedSight!=null)SeedSightTrace(i+1,at.X-r,at.Y-r,2*r,2*r);  // ↳ Vergleicht die Nummer nach jeder Kamerabewegung mit ihrem aktuellen Trefferort.
        }  // ↳ Ende der Pflanzpunkte.
    }  // ↳ Ende von PointSeedMarks.

    bool SeedCountField(int limit){  // ↳ Lässt eine falsche Zahl zur Korrektur stehen, ohne sie auf eine andere Menge zu runden.
        const string key="seedcount";  // ↳ Hält Schieber und Eingabefeld über die Fensterwechsel hinweg eindeutig.
        string tip=$"Ganze Zahl von 1 bis {limit}. Erst Verteilen zeigt die neuen Positionen.";  // ↳ Erläutert die gemeinsame Grenze.
        bool valid=App.SeedCountValid(limit,out int count);  // ↳ Verwendet dieselbe Prüfung wie der Auftrag.
        var slider=Field(key,new(Left,397,Span-99,36),tip,()=>{  // ↳ Berücksichtigt die Skalierung der Seitenkarte.
            var bar=new HSlider{Scrollable=false};  // ↳ Das Mausrad bleibt für den Hof verfügbar.
            bar.ValueChanged+=v=>Change(key,(int)Math.Round(v));return bar;  // ↳ Erst ein Mengenwechsel löst die alte Verteilung.
        });  // ↳ Ende des Reglers.
        changes[key]=n=>App.SetSeedCount(n.ToString());  // ↳ Überträgt ganze Pflanzenzahlen in das Textfeld.
        setting=true;slider.MinValue=1;slider.MaxValue=limit;slider.Step=1;  // ↳ Anpassungen der Skala sind keine Eingabe.
        slider.SetValueNoSignal(valid?count:1);setting=false;  // ↳ Eine ungültige Zahl bleibt unverändert im Feld.
        SearchField(key+".number",Left+Span-89,395,89,App.SeedCountText,App.SetSeedCount,tip);  // ↳ Reagiert bereits beim Tippen und verwirft veraltete Positionen.
        return valid;  // ↳ Sperrt Verteilen bis zur Korrektur.
    }  // ↳ Ende von SeedCountField.

    string[]? pointCropNames;  // ↳ Behält die Namen in derselben Reihenfolge wie die Saatliste.
    static string? SeedBlock(string name,PointStock stock){  // ↳ Die gleiche kurze Rückmeldung für einzelne und gemischte Saatpunkte verwenden.
        if(stock.Ready)return null;  // ↳ Ein freier Posten deckt den Bedarf vollständig.
        if(stock.Lot.Line!=0)return $"{name} · Die gewählte Linie reicht nicht. Prüfe den Saatbedarf.";  // ↳ Eine fest gewählte Zuchtlinie niemals durch Handelssaat ersetzen.
        if(stock.Missing==0)return $"{name} · Die Saat liegt in mehreren Posten. Prüfe den Saatbedarf.";  // ↳ Ein Auftrag verwendet immer nur einen Posten.
        return name+(stock.Missing==1?" · 1 Portion fehlt.":$" · {stock.Missing} Portionen fehlen.")+" Siehe Saatbedarf.";  // ↳ Die fehlende Menge schon vor dem Öffnen nennen.
    }  // ↳ Ende der Auskunft zur Freigabe.

    void PointSupply(int count,Tile bed){  // ↳ Verwende die tatsächlich zugeordneten Punkte und die Fläche jedes Abschnitts.
        string? shortage=null;  // ↳ Für die Suche zuerst die tatsächlich fehlende Art verwenden.
        void Row(string label,string crop,double area,int n,int y,Color color){  // ↳ Vorrat und Posten in Saatportionen nebeneinander erklären.
            var good=Valley.Content.Goods[crop];  // ↳ Name und natürliche Pflanzdichte der jeweiligen Art.
            int need=Planting.For(good).On(area).WithSpots(n).Portions;  // ↳ Dieselbe Rundung wie bei der verbindlichen Aussaat.
            var stock=V.PointSeedStock(crop,need);  // ↳ Eine inzwischen vorgemerkte Arbeit oder Lieferung sofort berücksichtigen.
            Icon(crop,Left+13,y,26);T($"{label}{n} × {good.Name}",Left+34,y,Span-34,18,Ink,false,true);  // ↳ Abschnitt und Pflanzenzahl auch ohne Farberkennung zeigen.
            DrawLine(new(Left,y+19),new(Left+Span,y+19),color,2);  // ↳ Die Kennfarbe der Punkte im Beet aufnehmen.
            T($"Bedarf {need}   ·   Frei {stock.Free}   ·   Belegt {stock.Reserved}",Left,y+39,Span,16,Ink);  // ↳ Reservierte Portionen zählen nicht zum freien Bestand.
            var lot=stock.Lot;  // ↳ Die Saatgutbank bestimmt den verwendbaren Posten.
            T(lot.Name,Left,y+65,Span-97,16,Fade);  // ↳ Die gewählte Linie bleibt auch bei zu geringem Vorrat erkennbar.
            T($"{lot.Free} frei",Left+Span-94,y+65,94,16,lot.Ok?Green:Rust,right:true);  // ↳ Diese Teilmenge darf nicht zusätzlich zum freien Lager gezählt werden.
            int arriving=V.OrderedSeed(crop);  // ↳ Bezahlte, noch nicht abgeladene Portionen getrennt ausweisen.
            if(!stock.Ready&&lot.Line==0&&arriving<need-lot.Free)shortage??=crop;  // ↳ Bezahlte Ware und eigene Zuchtlinien nicht nochmals zum Kauf vorschlagen.
            T($"Noch abzuholen   ·   {arriving}",Left,y+90,Span,15,Fade);  // ↳ Abholung ist keine Freigabe.
            int missing=Math.Max(0,need-lot.Free);  // ↳ Zum Säen muss ein einzelner Posten die ganze Fläche decken.
            string gap=missing==1?"1 Portion fehlt":$"{missing} Portionen fehlen";  // ↳ Die konkrete Lücke des angezeigten Postens nennen.
            string help=stock.Ready?"Dieser Posten reicht aus.":lot.Line!=0?$"{gap}. Linie in der Saatgutbank prüfen.":  // ↳ Für gebundene Zuchtlinien hilft ein Kauf von Handelssaat allein nicht.
                arriving>=missing?$"{gap}. Bezahlte Saat abholen.":$"{gap}. Weniger Punkte setzen oder Saat im Fachmarkt besorgen.";  // ↳ Eine bezahlte Lieferung vor einem weiteren Kauf berücksichtigen.
            Hint(help,Left,y+116,Span,stock.Ready?Green:Rust,15,19);  // ↳ Auskunft ohne Bestellung und ohne Auftrag.
        }  // ↳ Ende eines Abschnitts.
        T("Alle Mengen in Saatportionen",Left,237,Span,16,Fade);  // ↳ Pflanzenzahl und Portionen auseinanderhalten.
        if(App.MixedPreview is {} split){  // ↳ A und B folgen der Vorschau, auch bei vertauschter Zeichenfolge.
            Row("A · ",split.FirstCrop,split.First.Area,split.FirstPoints.Length,273,Mint);  // ↳ Der erste Abschnitt bleibt unabhängig vom zweiten.
            Row("B · ",split.SecondCrop,split.Second.Area,split.SecondPoints.Length,451,Ochre);  // ↳ Jede Kultur muss für sich vollständig gedeckt sein.
        }else Row("",App.SeedCultures[0],bed.SquareMetres,count,273,Mint);  // ↳ Einzeln und automatisch verteilte Punkte haben dieselbe Berechnung.
        T("Rückweg in dieser Sitzung über Saatgut",Left,619,Span,15,Fade);  // ↳ Der Merkzettel gilt für diesen geöffneten Hof.
        Button(Left,645,169,40,App.HasWaitingPoints?"Plan ersetzen":"Zum Fachmarkt",()=>{  // ↳ Einen bestehenden Merkzettel nur mit ausgewiesener Ersetzung überschreiben.
            if(!App.RememberPoints())return;  // ↳ Vor dem Schließen des Fensters die Standorte sichern.
            OpenStore(pane:V.PendingPurchase==null?StorePane.Articles:StorePane.Basket);  // ↳ Einen offenen Einkauf zeigen, ohne die Einkaufsliste anzufassen.
            if(shortage!=null&&V.PendingPurchase==null){  // ↳ Die erste fehlende Handelssaat nur als Suchbegriff einsetzen.
                product=shortage;storeSearch=Valley.RangeGoods[shortage].Name;  // ↳ Keine Ware ungefragt in den Warenkorb legen.
                storeQty=shoppingList.Find(r=>r.Key==product)?.Units??1;  // ↳ Eine schon geplante Menge unverändert lassen.
            }  // ↳ Ohne Mangel bleibt der gesamte Katalog zugänglich.
        },size:16,advice:"Punkte für diese Sitzung merken und Fachmarkt öffnen. Zurück über Saatgut und Zum Entwurf.");  // ↳ Zurückkommen bleibt eine ausdrückliche Wahl.
        Button(Left+177,645,170,40,"Zum Entwurf",()=>App.PointSupplyOpen=false,primary:true,size:16,advice:"Punkte behalten und weiterplanen.");  // ↳ Die Liste selbst kann niemals eine Aussaat auslösen.
    }  // ↳ Ende des Vorratsvergleichs.

    string? MixedSeedSummary(MixedPointPlan plan){  // ↳ Verwendet die tatsächlich belegte Teilfläche jeder Kultur.
        string? blocked=App.MixedBlock;  // ↳ Die letzte Prüfung umfasst auch die beiden Saatquellen.
        void Portion(string label,string crop,Site area,int count,int y,Color color){  // ↳ Ordnet Anzahl, Aufwand und Ertrag dem jeweiligen Bereich zu.
            var good=Valley.Content.Goods[crop];  // ↳ Beide Kulturen können verschiedene Saatmuster benötigen.
            var used=Planting.For(good,0).On(area.Area).WithSpots(count);  // ↳ Folgt der Berechnung des Auftrags für genau diese Teilfläche.
            DrawCircle(new(Left+12,y),11,color);T(label,Left,y,24,15,Pine,true);  // ↳ Die Kennung entspricht den nummerierten Marken im Beet.
            Icon(crop,Left+43,y,25);T($"{count} × {good.Name}",Left+60,y,167,16,Ink);  // ↳ Trennt Pflanzenzahl von Portionen.
            string units=used.Portions==1?"1 Portion":$"{used.Portions} Portionen";  // ↳ Einzelne Pflanzen können eine Portion gemeinsam nutzen.
            var stock=V.PointSeedStock(crop,used.Portions);  // ↳ Erkennt eine zwischenzeitliche Reservierung ohne neue Teilungssuche.
            T(units,Left+229,y,118,16,stock.Ready?Green:Rust,right:true);  // ↳ Weist den Bedarf beider Kulturen getrennt aus.
            T($"{area.Area:0.##} m² · Keimziel {Planting.StartWater(good,0)} % · Ertrag bis {used.Yield}",Left+29,y+23,Span-29,15,Fade);  // ↳ Zeigt die Pflegeziele für beide Bereiche.
            blocked??=SeedBlock(good.Name,stock);  // ↳ Kein Teilauftrag bei fehlenden Portionen.
        }  // ↳ Ende der Kulturzeile.
        T($"Säen teilt Beet {plan.First.BedNumber} in A und B.",Left,375,Span,17,Ink);  // ↳ Beide Teilflächen vor der Bestätigung ankündigen.
        Portion("A",plan.FirstCrop,plan.First,plan.FirstPoints.Length,404,Mint);  // ↳ Die Lage im Beet bestimmt die Reihenfolge.
        Portion("B",plan.SecondCrop,plan.Second,plan.SecondPoints.Length,460,Ochre);  // ↳ Dieselbe Regel gilt für die zweite Kultur.
        return blocked;  // ↳ Die Bestätigung gibt beide Bereiche zusammen frei.
    }  // ↳ Ende von MixedSeedSummary.

    void SeedDistance(SeedSpacing sample,string area,int y){  // ↳ Die beiden Arten behalten ihren jeweils eigenen Mindestabstand.
        string pair=sample.ClosestCm is {} cm?$"Engstes Paar {cm:0.#} cm":"Einzelpflanze";  // ↳ Bei einer Pflanze ist der Abstand nicht messbar.
        T(area+pair,Left,y,224,15,Ink);  // ↳ Der Abstand der nächsten beiden Setzpunkte gilt im jeweiligen Pflegebereich.
        T($"Min. {sample.MinimumCm} cm",Left+226,y,121,15,Green,right:true);  // ↳ Die Grenze stammt aus der Platzprüfung der Aussaat.
    }  // ↳ Ende des Abstandsvergleichs.
    void SeedRootNote(SeedSpacing a,SeedSpacing? b){  // ↳ Bei Reife den größten gemeinsamen Anteil eines Paars je Teilfläche zeigen.
        static string Share(SeedSpacing value)=>value.Count<2?"einzeln":$"bis {value.SharedPercent} %";  // ↳ Eine einzelne Wurzel hat keinen Vergleichspartner.
        T("Geteilter Wurzelraum bei Reife",Left,518,Span,16,Ink,false,true);  // ↳ Die Vorschau sagt weder einen Ernteverlust noch einen aktuellen Mangel voraus.
        T(b is {} second?$"A {Share(a)}    ·    B {Share(second)}":$"Bis zu {a.SharedPercent} % beim engsten Paar",Left,540,Span,15,Green);  // ↳ Nur innerhalb der jeweiligen Kultur vergleichen.
        bool overlap=a.SharedPercent>0||b is {SharedPercent:>0};  // ↳ Eine rechnerische Überschneidung allein verursacht noch keinen Schaden.
        string effect=!overlap?"Keine messbare Überschneidung.":App.SeedNutrients?"Stress nur bei Nährstoffmangel.":"Nährstoffregel ausgeschaltet.";  // ↳ Deaktivierte Folgen nie als wirksam ausweisen.
        T(effect,Left,563,Span,15,Ink);  // ↳ Mit einem Punkt weniger lässt sich der Vergleich unmittelbar wiederholen.
    }  // ↳ Ende der Wurzelvorschau.
    void PointSeedPanel(){  // ↳ Zeigt stets nur den Bedarf der wirklich markierten Pflanzen.
        Side("Saatgut   /   Freiland",App.PointSupplyOpen?"Saatbedarf":"Punktsaat",590);  // ↳ Lässt die Beetfläche für Weltklicks frei.
        var crop=App.PointSeedCrop;var good=Valley.Content.Goods[crop];  // ↳ Nutzt die beim Start gewählte Kultur.
        int n=App.SeedPoints.Count,id=App.PointSeedBed;  // ↳ Liest die aktuelle Punktzahl einmal.
        bool auto=App.SeedByCount;  // ↳ Der Zahlenmodus plant erst auf ausdrückliche Anforderung.
        var bed=id>0?F.Find(id):null;  // ↳ Die Fläche stammt aus dem tatsächlichen Beet oder Teilbeet.
        bool overview=n>0&&bed is {Crop:""}&&App.MixedBlock==null;  // ↳ Bei ungültiger Teilung keine scheinbar genaue Vorratsrechnung anbieten.
        if(App.PointSupplyOpen&&overview){PointSupply(n,bed!);return;}  // ↳ Die gesetzten Punkte bleiben in der Welt sichtbar.
        App.PointSupplyOpen=false;  // ↳ Nach einer externen Änderung den Sperrgrund im Entwurf anzeigen.
        Icon(crop,Left+15,234,28);  // ↳ Zeigt das Saatgut für den nächsten Klick.
        if(auto)T(good.Name,Left+36,234,187,19,Ink,false,true);  // ↳ Eine Verteilung bezieht sich auf genau eine Kultur.
        else{  // ↳ Nur die Einzelwahl erlaubt einen Wechsel innerhalb der Zeichnung.
            pointCropNames??=Main.CropsList.Select(key=>Valley.Content.Goods[key].Name).ToArray();  // ↳ Kopiert den Katalog einmal beim ersten Öffnen.
            Choice("pointcrop",Left+34,215,193,pointCropNames,Array.IndexOf(Main.CropsList,crop),App.PickPointCrop,  // ↳ Der Wechsel lässt Beet und bisherige Positionen bestehen.
                "Saat für den nächsten Klick. Zwei Kulturen brauchen getrennte Bereiche entlang einer geraden Metergrenze.");  // ↳ Erklärt den Trennungsbedarf vor dem Zeichnen.
        }  // ↳ Ende der Saatwahl.
        T($"Saat frei   ·   {V.FreeSeed(crop)}",Left+231,234,116,16,Green,right:true);  // ↳ Zeigt die verfügbaren Portionen der ausgewählten Kultur.
        ChoiceButton(Left,259,169,38,"Einzeln",()=>App.SeedMode(false),!auto,size:17,advice:"Behalte die Punkte und korrigiere sie einzeln.");  // ↳ Macht automatisch verteilte Positionen bearbeitbar.
        ChoiceButton(Left+177,259,170,38,"Anzahl",()=>App.SeedMode(true),blocked:App.CountBlock,selected:auto,size:17,  // ↳ Eine Mengenwahl darf keine zweite Kultur verdrängen.
            advice:"Eine andere Zahl löscht die alten Positionen. Verteilen setzt sie neu.");  // ↳ Die Umstellung allein ändert keine Position.
        string guide=auto?id==0?"Klicke ins leere Freilandbeet. Wähle dann die Anzahl und drücke Verteilen.":"Wähle die Anzahl und drücke Verteilen. Mit Einzeln korrigierst du die Vorschau.":  // ↳ Trennt die Zielwahl vom Auslösen des Auftrags.
            App.MixedSeeds?"A und B werden getrennt gepflegt. Umschalt + Klick entfernt einen Punkt.":  // ↳ Benennt die beiden Bereiche vor der Freigabe.
            n==0?"Ein Klick setzt eine Pflanze. Für die nächste Pflanze kannst du oben die Art wechseln.":  // ↳ Weist gleich beim Einstieg auf die Kulturwahl hin.
            "Oben die nächste Kultur wählen. Umschalt + Klick entfernt einen Punkt.";  // ↳ Erklärt die gezielte Korrektur.
        if(App.SeedSpacingA is {} rowA&&App.SeedSpacingB is {} rowB){  // ↳ Für beide Kulturen denselben Platz wie den allgemeinen Eingabehinweis verwenden.
            T("Umschalt + Klick entfernt einen Punkt.",Left,310,Span,15,Fade);  // ↳ Auch während des Abstandsvergleichs bleibt die Einzelkorrektur sichtbar.
            SeedDistance(rowA,"A · ",332);SeedDistance(rowB,"B · ",354);  // ↳ Die Buchstaben entsprechen den Setzpunkten auf dem Beet.
        }else Hint(guide,Left,319,Span,Ink,16,20);  // ↳ Ohne vollständigen Mischentwurf bleibt die Anleitung sichtbar.
        string? blocked=null,distribution=null;  // ↳ Die Verteilung und die verbindliche Aussaat haben eigene Freigaben.
        if(bed is {Crop:""}&&V.By(id) is {Kind:"bed",Owner:0}){  // ↳ Beschränkt den Vergleich auf das ausgewählte leere Beet.
            if(App.MixedPreview is {} split)blocked=MixedSeedSummary(split);  // ↳ Teilt auch den angezeigten Bedarf auf die zwei realen Flächen auf.
            else if(App.MixedBlock!=null)blocked=App.MixedBlock;  // ↳ Zeigt keine falschen Werte einer vermeintlichen Einzelkultur.
            else{  // ↳ Auch nach dem Wechsel der Auswahl bleiben die gesetzten Punkte maßgeblich.
                string planted=n>0?App.SeedCultures[0]:crop;  // ↳ Vermeidet eine ungewollte Neuberechnung mit der nächsten Kultur.
                var current=Valley.Content.Goods[planted];  // ↳ Die offene Saatwahl kann vom bestehenden Entwurf abweichen.
                var layout=Planting.For(current,0).On(bed.SquareMetres);  // ↳ Die reguläre Dichte bestimmt die Obergrenze.
                T($"Beet {id}   ·   {bed.SquareMetres:0.##} m²   ·   bis {Many(layout.Plants,"Pflanze","Pflanzen")}",Left,377,Span,17,Ink);  // ↳ Die Fläche schließt ausgesparte Stellen aus.
                if(auto){  // ↳ Blendet die Zahlenwahl erst nach der Wahl des Beets ein.
                    if(!SeedCountField(layout.Plants))distribution=blocked=$"Gib eine ganze Zahl von 1 bis {layout.Plants} ein.";  // ↳ Keine falsche Ersatzmenge eintragen.
                    else if(!App.SeedDistributed)blocked="Prüfe die Anzahl und wähle Verteilen.";  // ↳ Die Verteilung ist ein eigener Schritt.
                }else T($"{current.Name}   ·   {n} von {layout.Plants}",Left,415,Span,18,Green);  // ↳ Die Höchstzahl ist keine Mindestmenge.
                if(n>layout.Plants)blocked="Die Beetfläche hat sich geändert. Nimm Punkte zurück.";  // ↳ Verhindert eine ungültige Berechnung nach einer Änderung am Beet.
                else if(n>0&&blocked==null){  // ↳ Erst die tatsächliche Belegung liefert einen Ertrag.
                    var used=layout.WithSpots(n);  // ↳ Übernimmt Verbrauch und Ertrag direkt aus der gemeinsamen Berechnung.
                    string units=used.Portions==1?"1 Portion":$"{used.Portions} Portionen";  // ↳ Beschriftet auch einzelne Portionen verständlich.
                    T($"Keimziel {Planting.StartWater(current,0)} % · Ertrag bis {used.Yield} · {units}",Left,456,Span,15,Green);  // ↳ Zeigt die Feuchteschwelle der ersten Wachstumsphase.
                    if(App.SeedSpacingA is {} spacing)SeedDistance(spacing,"",483);  // ↳ Die Berechnung wird bei der Eingabe aktualisiert und beim Zeichnen nur gelesen.
                    blocked=SeedBlock(current.Name,V.PointSeedStock(planted,used.Portions));  // ↳ Hält die Anzeige bei geändertem Vorrat aktuell.
                }  // ↳ Ende der Berechnung für belegte Plätze.
            }  // ↳ Ende des unveränderten Einzelmusters.
        }else distribution=blocked=id==0?"Wähle ein eigenes leeres Freilandbeet.":"Das Beet ist nicht mehr frei. Brich die Punktsaat ab.";  // ↳ Eine bereits belegte Fläche bleibt geschützt.
        if(n==0)blocked??="Setze zuerst einen Punkt im Beet.";  // ↳ Ohne Punkte erscheint kein Bedarf des Standardmusters.
        string? message=App.PointSeedIssue.Length>0?App.PointSeedIssue:blocked;  // ↳ Zeigt eine ungültige Position, ohne gültige Punkte zu entfernen.
        string ready=App.MixedSeeds?"„Punkte säen“ teilt das Beet und beauftragt beide Kulturen gemeinsam.":"Erst „Punkte säen“ gibt den Auftrag frei.";  // ↳ Nennt die Teilung als Folge der Bestätigung.
        if(message==null&&App.SeedSpacingA is {} a&&(a.Count>1||App.SeedSpacingB is {Count:>1}))SeedRootNote(a,App.SeedSpacingB);  // ↳ Eine Sperre oder ein fehlgeschlagener Klick hat Vorrang.
        else Hint(message??ready,Left,518,Span,message==null?Green:Rust,16,20);  // ↳ Kein Wurzelvergleich ohne ein Paar derselben Art.
        if(auto)Button(Left,596,169,38,"Verteilen",App.DistributePointSeeds,blocked:App.SeedDistributed?"Punkte sind verteilt.":distribution,size:16);  // ↳ Erzeugt nur die Vorschau.
        else Button(Left,596,169,38,"Punkt zurück",App.UndoPointSeed,blocked:n==0?"Noch kein Punkt gesetzt.":null,size:16);  // ↳ Ermöglicht die Korrektur ohne Neuanfang.
        Button(Left+177,596,170,38,"Abbrechen",()=>App.Open(""),size:16);  // ↳ Verwirft den gesamten Entwurf ohne Auftrag.
        Button(Left,645,169,40,"Saatbedarf",()=>App.PointSupplyOpen=true,blocked:overview?null:"Setze zuerst gültige Punkte.",size:16,advice:"Vorrat, Saatposten und ausstehende Abholung prüfen.");  // ↳ Bedarf auch bei leerem Lager anzeigen.
        Button(Left+177,645,170,40,"Punkte säen",App.ConfirmPointSeeds,blocked:blocked,primary:true,size:16,advice:ready);  // ↳ Die Abstands- und Wurzelvorschau gibt selbst keine Arbeit frei.
    }  // ↳ Ende von PointSeedPanel.
}  // ↳ Ende der Anzeige.
