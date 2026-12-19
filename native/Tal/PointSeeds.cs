using Bloom;  // ↳ Verwendet die Portionen und den Ertrag des gemeinsamen Saatmusters.
using Godot;  // ↳ Wandelt den Klick im Hof in eine Position auf der Beetoberfläche um.
namespace Tal;  // ↳ Die Punktauswahl bleibt Teil des normalen Saatfensters.

public partial class Main  // ↳ Hält den flüchtigen Entwurf getrennt von bereits beauftragter Saat.
{  // ↳ Beginn der Punktauswahl.
    readonly List<PlantOffset> seedPoints=[];  // ↳ Die Reihenfolge entspricht den nummerierten Pflanzen.
    internal bool SeedByCount {get;private set;}  // ↳ Im Zahlenmodus wählt ein Weltklick nur das Ziel.
    internal string SeedCountText {get;private set;}="1";  // ↳ Hält auch eine ungültige Eingabe bis zur Korrektur sichtbar.
    internal bool SeedDistributed {get;private set;}  // ↳ Nur eine zur aktuellen Zahl passende Verteilung ist bestätigungsfähig.
    double? shortest;  // ↳ Berechnet den kleinsten Abstand nur nach Änderungen der Punkte.
    internal IReadOnlyList<PlantOffset> SeedPoints=>seedPoints;  // ↳ Gibt die bestätigungsfähigen Punkte für die Vorschau frei.
    internal int PointSeedBed {get;private set;}  // ↳ Ein Entwurf gehört immer nur zu einem Beet.
    internal string PointSeedCrop {get;private set;}="";  // ↳ Die Kultur bleibt für alle Punkte dieselbe.
    internal bool PointSeedsActive=>Panel=="seeds"&&PointSeedCrop!="";  // ↳ Andere Werkzeuge verwenden weiter die normale Flächenauswahl.
    internal string PointSeedIssue {get;private set;}="";  // ↳ Erklärt den letzten abgelehnten Klick am Entwurf.
    internal double ClosestSeeds(){  // ↳ Vergleicht nur Paare, deren Ostabstand kleiner als das bisherige Minimum ist.
        if(shortest is double found)return found;  // ↳ Kamerabewegungen ändern die Abstände nicht.
        var sorted=seedPoints.OrderBy(p=>p.East).ThenBy(p=>p.South).ToArray();  // ↳ Die nummerierte Reihenfolge im Entwurf bleibt erhalten.
        double best=double.PositiveInfinity;  // ↳ Die Karte fragt diesen Wert erst bei mindestens zwei Pflanzen ab.
        for(int i=1;i<sorted.Length;i++)for(int j=i-1;j>=0;j--){  // ↳ Durchsucht den noch relevanten Streifen links von jedem Punkt.
            double dx=sorted[i].East-sorted[j].East,dz=sorted[i].South-sorted[j].South;  // ↳ Misst in ganzen Zentimetern.
            if(dx*dx>=best)break;  // ↳ Alle früheren Kandidaten liegen in Ostrichtung mindestens genauso weit entfernt.
            best=Math.Min(best,dx*dx+dz*dz);  // ↳ Vergleicht die quadrierten Abstände.
        }  // ↳ Ende der Nachbarsuche.
        shortest=Math.Sqrt(best);return shortest.Value;  // ↳ Rundet erst bei der Ausgabe.
    }  // ↳ Ende von ClosestSeeds.

    void ClearSeedPositions(){  // ↳ Verwirft nur Positionen und lässt das ausgewählte Beet bestehen.
        seedPoints.Clear();SeedDistributed=false;shortest=null;PointSeedIssue="";  // ↳ Eine alte Menge darf nicht mehr gebucht werden.
    }  // ↳ Ende von ClearSeedPositions.

    void ClearPointSeeds(){  // ↳ Verwirft bei einem Werkzeugwechsel auch die Bindung an das alte Beet.
        ClearSeedPositions();PointSeedBed=0;PointSeedCrop="";SeedByCount=false;SeedCountText="1";  // ↳ Der Hofzustand bleibt unverändert.
    }  // ↳ Ende von ClearPointSeeds.

    internal void BeginPointSeeds(int bed,bool byCount=false){  // ↳ Übernimmt ein gezielt geöffnetes Beet oder wartet auf die erste Auswahl im Hof.
        ClearPointSeeds();PointSeedCrop=Crop;PointSeedBed=bed;SeedByCount=byCount;NoteTime=0;  // ↳ Verändert die zuvor gewählte Reihendichte nicht.
    }  // ↳ Ende von BeginPointSeeds.

    internal void SeedMode(bool byCount){  // ↳ Erhält die vorhandenen Punkte bis zur ausdrücklichen Neuverteilung oder Änderung der Zahl.
        if(SeedByCount==byCount)return;  // ↳ Ein weiterer Klick auf den aktiven Reiter verändert nichts.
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
        if(!PointSeedsActive||!SeedByCount||SeedDistributed||V.F.Find(PointSeedBed) is not {Crop:""} bed)return;  // ↳ Keine wiederholte Verteilung beim Doppelklick.
        int max=Planting.For(Valley.Content.Goods[PointSeedCrop],0).On(bed.SquareMetres).Plants;  // ↳ Dieselbe Kapazität begrenzt manuelle Klicks.
        if(!SeedCountValid(max,out int count))return;  // ↳ Ungültige Eingaben bleiben zur Korrektur im Feld.
        var result=V.DistributeSeeds(PointSeedBed,PointSeedCrop,count,out var points);  // ↳ Die Geometrie gehört dem Kern.
        if(result.Ok)result=V.CheckSowPoints(PointSeedBed,PointSeedCrop,points);  // ↳ Prüft die Saatquelle und Vorräte ohne Vorabbuchung.
        if(!result.Ok){PointSeedIssue=result.Message;return;}  // ↳ Erklärt eine fehlende Verteilung auf der Karte.
        ClearSeedPositions();seedPoints.AddRange(points);SeedDistributed=true;  // ↳ Ersetzt die bisherigen Punkte durch die genaue Vorschau.
    }  // ↳ Ende von DistributePointSeeds.

    void RemoveSeed(int index){  // ↳ Ermöglicht auch die gezielte Korrektur eines automatisch gesetzten Punkts.
        seedPoints.RemoveAt(index);shortest=null;PointSeedIssue="";SeedDistributed=false;  // ↳ Erhält alle übrigen Pflanzen in ihrer Reihenfolge.
        if(seedPoints.Count==0)PointSeedBed=0;  // ↳ Der nächste Klick darf wieder ein anderes Beet wählen.
    }  // ↳ Ende von RemoveSeed.

    internal void UndoPointSeed(){  // ↳ Nimmt nur den letzten gültigen Punkt zurück.
        if(!SeedByCount&&seedPoints.Count>0)RemoveSeed(seedPoints.Count-1);  // ↳ Im Zahlenmodus bleiben Menge und Verteilung zusammen.
    }  // ↳ Ende von UndoPointSeed.

    internal Vector2? SeedScreen(Site site,PlantOffset seed){  // ↳ Teilt die Position zwischen Anzeige und Auswahl einzelner Nummern.
        var offset=seed.Metres;  // ↳ Verwendet dieselbe Position wie die spätere Wurzel.
        var p=World.OnGround(new((float)site.X+offset.X,Architecture.BedLift(site)+.02f,(float)site.Z+offset.Y));  // ↳ Hebt die Nummer knapp über die Beetoberfläche.
        return World.Eye.IsPositionBehind(p)?null:World.Eye.UnprojectPosition(p);  // ↳ Blendet Pflanzen hinter der Kamera aus.
    }  // ↳ Ende von SeedScreen.

    void PointSeedClick(Vector2 screen,bool remove){  // ↳ Wertet pro Loslassen genau einen Ort auf der sichtbaren Beetfläche aus.
        if(remove&&!SeedByCount&&PointSeedBed!=0&&V.By(PointSeedBed) is {} target){  // ↳ Umschalt wählt die nächste sichtbare Nummer zum Entfernen.
            int index=-1;float best=float.PositiveInfinity;  // ↳ Ein Klick zwischen den Nummern darf keinen Punkt löschen.
            for(int i=0;i<seedPoints.Count;i++)if(SeedScreen(target,seedPoints[i]) is {} at){  // ↳ Berücksichtigt Zoom und Kameradrehung.
                float distance=at.DistanceSquaredTo(screen);  // ↳ Verwendet die Bildschirmfläche des nummerierten Kreises.
                if(distance<best&&distance<=(i<99?144:289)){best=distance;index=i;}  // ↳ Bei Überlagerung gilt der nächste Mittelpunkt.
            }  // ↳ Ende der Trefferauswahl.
            if(index>=0)RemoveSeed(index);else PointSeedIssue="Klicke zum Entfernen direkt auf eine Nummer.";  // ↳ Löscht nur den ausgewählten Punkt.
            return;  // ↳ Kein Nachsetzen durch dieselbe Eingabe.
        }  // ↳ Ende des Radierens.
        if(remove&&!SeedByCount){PointSeedIssue="Es gibt noch keinen Punkt zum Entfernen.";return;}  // ↳ Umschalt legt nie eine neue Pflanze an.
        if(ToCell(screen) is not Cell cell||V.At(cell) is not {Kind:"bed",Owner:0} site||V.F.Find(site.Id) is not {Crop:""}){  // ↳ Sperrt Wiese, Gewächshaus und bereits bepflanzte Flächen.
            PointSeedIssue="Klicke in ein eigenes leeres Freilandbeet.";return;  // ↳ Keine automatische Aussaat außerhalb des Entwurfs.
        }  // ↳ Ende der Standortprüfung.
        if(SeedByCount){  // ↳ Ein Klick bestimmt im Zahlenmodus nur die Fläche für den Regler.
            if(site.Id!=PointSeedBed){ClearSeedPositions();PointSeedBed=site.Id;SeedCountText="1";}  // ↳ Verhindert eine Übernahme von Punkten aus einem anderen Beet.
            PointSeedIssue="";return;  // ↳ Auch ein Doppelklick verteilt oder sät nichts.
        }  // ↳ Ende der Beetwahl.
        if(PointSeedBed!=0&&PointSeedBed!=site.Id){PointSeedIssue="Bleibe im ausgewählten Beet oder brich die Punktsaat ab.";return;}  // ↳ Kein Vermischen zweier Bereiche.
        if(World.Ground(screen,Architecture.BedLift(site)) is not {} hit){PointSeedIssue="Klicke auf die Beetfläche.";return;}  // ↳ Berücksichtigt den Höhenversatz eines Hochbeets.
        var next=PlantOffset.At(new(hit.X-(float)site.X,hit.Z-(float)site.Z));  // ↳ Rechnet wie beim Versetzen einer Pflanze ab der Beetmitte in Zentimetern.
        seedPoints.Add(next);  // ↳ Die Kernprobe sieht den vollständigen Entwurf einschließlich des neuen Punktes.
        var check=V.CheckSowPoints(site.Id,PointSeedCrop,seedPoints);  // ↳ Prüft Beetkante, Nachbarabstand, Saatquelle und Arbeitsplan ohne Reservierung.
        if(!check.Ok){seedPoints.RemoveAt(seedPoints.Count-1);PointSeedIssue=check.Message;return;}  // ↳ Behält alle vorherigen Positionen.
        PointSeedBed=site.Id;shortest=null;PointSeedIssue="";  // ↳ Erst ein gültiger Punkt bindet das Beet.
    }  // ↳ Ende von PointSeedClick.

    internal void ConfirmPointSeeds(){  // ↳ Der einzige Einstieg in den echten Saatauftrag.
        if(!PointSeedsActive||seedPoints.Count==0)return;  // ↳ Verhindert einen zweiten Auftrag aus einem früheren Fenster.
        if(SeedByCount&&(!SeedDistributed||!SeedCountValid(seedPoints.Count,out int count)||count!=seedPoints.Count))return;  // ↳ Selbst bei noch sichtbarem altem Knopf nur die neue Verteilung zulassen.
        var result=V.SowPoints(PointSeedBed,PointSeedCrop,seedPoints);  // ↳ Der Kern prüft die aktuelle Lage vor der Reservierung erneut.
        if(Act(result))Open("");else PointSeedIssue=result.Message;  // ↳ Bei einem Fehler bleiben die Punkte korrigierbar.
    }  // ↳ Ende von ConfirmPointSeeds.
}  // ↳ Ende der Eingabe für die Punktsaat.

public partial class Hud  // ↳ Zeichnet den Entwurf auf der Welt und seine Auswirkungen in der bestehenden Seitenkarte.
{  // ↳ Beginn der Anzeige.
    void PointSeedMarks(){  // ↳ Ersetzt die reguläre Reihenvorschau während der Punktsaat.
        var site=App.PointSeedBed>0?V.By(App.PointSeedBed):App.Hover is Cell cell?V.At(cell):null;  // ↳ Vor dem ersten Klick folgt die Umrandung dem Zeiger.
        if(site is not {Owner:0,Kind:"bed"}||F.Find(site.Id) is not {Crop:""})return;  // ↳ Keine Markierung einer fremden oder inzwischen belegten Fläche.
        Outline(site,Mint,.22f,3.8f);  // ↳ Verwendet auch für geschwungene Beete den wirklichen Rand.
        for(int i=0;i<App.SeedPoints.Count;i++){  // ↳ Die Nummer bleibt beim Hinzufügen weiterer Punkte erhalten.
            if(App.SeedScreen(site,App.SeedPoints[i]) is not {} at)continue;  // ↳ Verwendet denselben Mittelpunkt wie Umschalt und Klick.
            float r=i<99?12:17;  // ↳ Lässt Platz für mehrstellige Nummern.
            DrawCircle(at,r+1,Ochre);DrawCircle(at,r,Pine);  // ↳ Die helle Kontur trennt die Zahl von dunkler Erde.
            T((i+1).ToString(),at.X-r,at.Y,2*r,14,Milk,true);  // ↳ Nummeriert ab eins.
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

    void PointSeedPanel(){  // ↳ Zeigt stets nur den Bedarf der wirklich markierten Pflanzen.
        Side("Saatgut   /   Freiland","Punktsaat",590);  // ↳ Lässt die Beetfläche für Weltklicks frei.
        var crop=App.PointSeedCrop;var good=Valley.Content.Goods[crop];  // ↳ Nutzt die beim Start gewählte Kultur.
        int n=App.SeedPoints.Count,id=App.PointSeedBed;  // ↳ Liest die aktuelle Punktzahl einmal.
        bool auto=App.SeedByCount;  // ↳ Der Zahlenmodus plant erst auf ausdrückliche Anforderung.
        var bed=id>0?F.Find(id):null;  // ↳ Die Fläche stammt aus dem tatsächlichen Beet oder Teilbeet.
        Icon(crop,Left+15,234,28);T(good.Name,Left+36,234,187,19,Ink,false,true);  // ↳ Benennt die Kultur auch nach dem Wechsel aus der Saatliste.
        T($"Saat frei   ·   {V.FreeSeed(crop)}",Left+224,234,123,16,Green,right:true);  // ↳ Zeigt die noch nicht gebundenen Portionen.
        ChoiceButton(Left,259,169,38,"Einzeln",()=>App.SeedMode(false),!auto,size:17,advice:"Behalte die Punkte und korrigiere sie einzeln.");  // ↳ Macht automatisch verteilte Positionen bearbeitbar.
        ChoiceButton(Left+177,259,170,38,"Anzahl",()=>App.SeedMode(true),auto,size:17,advice:"Eine andere Zahl löscht die alten Positionen. Verteilen setzt sie neu.");  // ↳ Die Umstellung allein ändert keine Position.
        string guide=auto?id==0?"Klicke ins leere Freilandbeet. Wähle dann die Anzahl und drücke Verteilen.":"Wähle die Anzahl und drücke Verteilen. Mit Einzeln korrigierst du die Vorschau.":  // ↳ Trennt die Zielwahl vom Auslösen des Auftrags.
            "Ein Klick setzt eine Pflanze. Umschalt + Klick auf eine Nummer entfernt sie.";  // ↳ Erklärt die gezielte Korrektur.
        Hint(guide,Left,319,Span,Ink,16,20);  // ↳ Hält die Hilfe oberhalb der Mengenwahl.
        string? blocked=null,distribution=null;  // ↳ Die Verteilung und die verbindliche Aussaat haben eigene Freigaben.
        if(bed is {Crop:""}&&V.By(id) is {Kind:"bed",Owner:0}){  // ↳ Beschränkt den Vergleich auf das ausgewählte leere Beet.
            var layout=Planting.For(good,0).On(bed.SquareMetres);  // ↳ Die reguläre Dichte bestimmt die Obergrenze.
            T($"Beet {id}   ·   {bed.SquareMetres:0.##} m²   ·   bis {layout.Plants} Pflanzen",Left,377,Span,17,Ink);  // ↳ Die Fläche schließt ausgesparte Stellen aus.
            if(auto){  // ↳ Blendet die Zahlenwahl erst nach der Wahl des Beets ein.
                if(!SeedCountField(layout.Plants))distribution=blocked=$"Gib eine ganze Zahl von 1 bis {layout.Plants} ein.";  // ↳ Keine falsche Ersatzmenge eintragen.
                else if(!App.SeedDistributed)blocked="Prüfe die Anzahl und wähle Verteilen.";  // ↳ Die Verteilung ist ein eigener Schritt.
            }else T($"Pflanzpunkte   ·   {n} von {layout.Plants}",Left,415,Span,18,Green);  // ↳ Die Höchstzahl ist keine Mindestmenge.
            if(n>layout.Plants)blocked="Die Beetfläche hat sich geändert. Nimm Punkte zurück.";  // ↳ Verhindert eine ungültige Berechnung nach einer Änderung am Beet.
            else if(n>0&&blocked==null){  // ↳ Erst die tatsächliche Belegung liefert einen Ertrag.
                var used=layout.WithSpots(n);  // ↳ Übernimmt Verbrauch und Ertrag direkt aus der gemeinsamen Berechnung.
                string units=used.Portions==1?"1 Portion":$"{used.Portions} Portionen";  // ↳ Beschriftet auch einzelne Portionen verständlich.
                T($"Keimziel {Planting.StartWater(good,0)} % · Ertrag bis {used.Yield} · {units}",Left,456,Span,15,Green);  // ↳ Zeigt die Feuchteschwelle der ersten Wachstumsphase.
                T(n==1?"1 Pflanze":$"{n} Pflanzen   ·   kleinster Abstand {App.ClosestSeeds():0.#} cm",Left,483,Span,16,Ink);  // ↳ Zeigt den realen Abstand ohne zusätzlichen Dichtebonus.
                if(V.FreeSeed(crop)<used.Portions)blocked="Für die markierten Punkte fehlt freie Saat.";  // ↳ Hält die Anzeige bei geändertem Vorrat aktuell.
            }  // ↳ Ende der Berechnung für belegte Plätze.
        }else distribution=blocked=id==0?"Wähle ein eigenes leeres Freilandbeet.":"Das Beet ist nicht mehr frei. Brich die Punktsaat ab.";  // ↳ Eine bereits belegte Fläche bleibt geschützt.
        if(n==0)blocked??="Setze zuerst einen Punkt im Beet.";  // ↳ Ohne Punkte erscheint kein Bedarf des Standardmusters.
        string? message=App.PointSeedIssue.Length>0?App.PointSeedIssue:blocked;  // ↳ Zeigt eine ungültige Position, ohne gültige Punkte zu entfernen.
        Hint(message??"Erst „Punkte säen“ gibt den Auftrag frei.",Left,518,Span,message==null?Green:Rust,16,20);  // ↳ Hält den Hinweis vom Verbrauch getrennt.
        if(auto)Button(Left,596,169,38,"Verteilen",App.DistributePointSeeds,blocked:App.SeedDistributed?"Punkte sind verteilt.":distribution,size:16);  // ↳ Erzeugt nur die Vorschau.
        else Button(Left,596,169,38,"Punkt zurück",App.UndoPointSeed,blocked:n==0?"Noch kein Punkt gesetzt.":null,size:16);  // ↳ Ermöglicht die Korrektur ohne Neuanfang.
        Button(Left+177,596,170,38,"Abbrechen",()=>App.Open(""),size:16);  // ↳ Verwirft den gesamten Entwurf ohne Auftrag.
        Button(Left,645,Span,40,"Punkte säen",App.ConfirmPointSeeds,blocked:blocked,primary:true,size:18);  // ↳ Nur die Bestätigung übergibt die Punkte an den Hof.
    }  // ↳ Ende von PointSeedPanel.
}  // ↳ Ende der Anzeige.
