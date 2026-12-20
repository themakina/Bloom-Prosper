using Tal;  // ↳ Importiert Tal

public static class ShapeTests  // ↳ Definiert die Klasse ShapeTests
{  // ↳ Beginn von ShapeTests
    static void Check(bool yes,string fact){if(!yes)throw new Exception("Planung · "+fact);}  // ↳ Definiert die Aktion Check
    static void SectionSpacing(){  // ↳ Vergleicht dieselben Weltpunkte bei gemeinsamer und getrennter Aussaat.
        const string a="radish",b="carrot";  // ↳ Beide Kulturen verlangen bei Normaldichte vierzehn Zentimeter.
        var v=Valley.Create(263);  // ↳ Beginnt auf freier Fläche mit einem Standardbeet.
        void FinishWork(){  // ↳ Wartet nur auf die tatsächlich eingeplanten Handgriffe.
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1/Valley.ClockRate);  // ↳ Arbeitet in Zehnteln einer Spielminute.
            Check(!v.Busy,"Arbeit an der Teilungsgrenze hängt");  // ↳ Eine blockierte Kette darf keine erfolgreiche Aussaat vortäuschen.
        }  // ↳ Ende der Arbeitskontrolle.
        Check(v.Order("hoe",new(0,0)).Ok,"Beet für Grenzabstand");FinishWork();  // ↳ Die spätere Schnittlinie liegt genau in der Mitte.
        v.F.Seeds[a]=v.F.Seeds[b]=1;  // ↳ Jeweils eine freie Portion deckt genau den geplanten Auftrag.
        int first=v.F.Tiles.Single().Id;var empty=ValleyStore.Encode(v);  // ↳ Beide Achsen erhalten dasselbe ungeteilte Ausgangsbeet.
        foreach(bool horizontal in new[]{false,true}){  // ↳ Prüft den Abstand in Ost- und Südrichtung.
            v=ValleyStore.Decode(empty);  // ↳ Entfernt alle Spuren der anderen Versuchsrichtung.
            PlantOffset P(int cm)=>horizontal?new(0,cm):new(cm,0);  // ↳ Misst in Zentimetern ab der jeweiligen Beetmitte.
            var reference=v.CheckMixedPoints(first,[a,b],[P(-5),P(5)],out _);  // ↳ Gemeinsame Punktsaat mit zehn Zentimetern Abstand.
            Check(!reference.Ok&&reference.Message.Contains("14 cm")&&v.CheckMixedPoints(first,[a,b],[P(-5),P(9)],out _).Ok,"Grenze der gemeinsamen Aussaat");  // ↳ Verankert Ablehnung und zulässige Gleichheit am vorhandenen Mischplan.
            Check(v.SplitBed(first,horizontal,1).Ok,"Manuelle Teilung durch die Mitte");  // ↳ Die neuen Mittelpunkte liegen je fünfzig Zentimeter vom Schnitt entfernt.
            int second=v.F.Tiles.Single(t=>t.Id!=first).Id;  // ↳ Die zweite Hälfte bekommt ein eigenes Arbeitsziel.
            Check(v.SowPoints(first,a,[P(45)]).Ok&&v.FreeSeed(a)==0,"Erster Punkt fünf Zentimeter vor der Grenze");  // ↳ Die erste Wurzel ist bereits vor dem Anwachsen vorgemerkt.
            void Neighbour(string stage){  // ↳ Prüft die zweite Seite sowohl neben geplantem als auch neben vorhandenem Bestand.
                var before=ValleyStore.Encode(v);  // ↳ Hält sämtliche Aufträge, Positionen und Saatmengen fest.
                var preview=v.CheckSowPoints(second,b,[P(-45)]);var order=v.SowPoints(second,b,[P(-45)]);  // ↳ Die zweite Wurzel läge nur zehn Zentimeter entfernt.
                Check(!preview.Ok&&!order.Ok&&preview.Message==order.Message&&preview.Message.Contains("14 cm"),  // ↳ Beide Befehle müssen den tatsächlich erforderlichen Mindestabstand nennen.
                    $"Teilabstand {stage} · waagerecht {horizontal} · Vorschau {preview.Message} · Auftrag {order.Message}");  // ↳ Macht die betroffene Achse und den falschen Bedienweg erkennbar.
                Check(v.CheckSowPoints(second,b,[P(-41)]).Ok&&v.DistributeSeeds(second,b,3,out var spread).Ok&&  // ↳ Genau vierzehn Zentimeter sowie die automatische Verteilung bleiben erlaubt.
                    v.CheckSowPoints(second,b,spread).Ok&&v.FreeSeed(b)==1&&before.SequenceEqual(ValleyStore.Encode(v)),stage+" · Vorschau hat den Hof verändert oder zulässige Punkte gesperrt");  // ↳ Eine abgelehnte Aussaat bindet keine zweite Portion.
            }  // ↳ Ende der Nachbarprüfung.
            Neighbour("vorgemerkt");v=ValleyStore.Decode(ValleyStore.Encode(v));Neighbour("Vormerkung geladen");  // ↳ Prüft das noch leere Nachbarbeet mit laufendem Auftrag.
            v.Cancel();  // ↳ Nimmt den ersten Auftrag vor Beginn zurück.
            Check(v.FreeSeed(a)==1&&v.CheckSowPoints(second,b,[P(-45)]).Ok,"Abbruch gibt den Nachbarpunkt frei");  // ↳ Keine unsichtbare Reservierung nach Rücknahme.
            Check(v.SowPoints(first,a,[P(45)]).Ok,"Ersten Punkt erneut setzen");FinishWork();  // ↳ Ersetzt den Auftrag durch die tatsächliche Pflanze.
            Neighbour("bepflanzt");v=ValleyStore.Decode(ValleyStore.Encode(v));Neighbour("Bestand geladen");  // ↳ Der Lagerzustand darf die Abstandsregel nicht verändern.
            Check(v.SowPoints(second,b,[P(-41)]).Ok,"Vierzehn Zentimeter gemeinsam zulässig");FinishWork();  // ↳ Führt den Grenzfall tatsächlich aus.
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft das Versetzen an den gespeicherten Pflanzen.
            var stable=ValleyStore.Encode(v);var review=v.ReviewPlace(second,0,P(-45));  // ↳ Vorschau auf eine nachträgliche Verschiebung zum Nachbarpunkt.
            Check(!review.OK&&review.Reason.Contains("14 cm")&&!v.SetPlace(second,0,P(-45)).Ok&&!v.SetPlace(first,0,P(46)).Ok&&  // ↳ Schützt beide Richtungen auch einen Zentimeter unter der Grenze.
                stable.SequenceEqual(ValleyStore.Encode(v)),"Verschieben über die Abstandsschranke");  // ↳ Beide Wurzeln bleiben am vorherigen Ort.
            var legacy=ValleyStore.Decode(stable);legacy.History(legacy.F.Find(second)!)!.Positions![0]=P(-45);  // ↳ Bildet den früher möglichen Abstand von zehn Zentimetern im Bestand nach.
            legacy=ValleyStore.Decode(ValleyStore.Encode(legacy));  // ↳ Alte gültige Pflanzen dürfen das Speichern und Laden nicht blockieren.
            Check(legacy.History(legacy.F.Find(second)!)!.Positions![0]==P(-45)&&legacy.SetPlace(second,0,P(-41)).Ok,"Alten Bestand unverändert laden und korrigieren");  // ↳ Der Spieler kann die Enge selbst auflösen.
            Check(v.Order("uproot",v.By(first)!.At).Ok,"Nachbarpflanze entfernen");FinishWork();  // ↳ Löst die Belegung über den üblichen Handgriff.
            Check(v.SetPlace(second,0,P(-45)).Ok&&v.F.Seeds[a]==0&&v.F.Seeds[b]==0,"Entfernen gibt Abstand ohne Saatgutschrift frei");  // ↳ Der vormals blockierte Punkt ist wieder nutzbar.
        }  // ↳ Ende der beiden Schnittachsen.
        foreach(bool horizontal in new[]{false,true}){  // ↳ Eine schmale Reihensaat kann dicht an beiden Arten von Teilungsgrenzen stehen.
            v=Valley.Create(263);v.F.Money=300;v.F.Seeds[a]=v.F.Seeds[b]=1;  // ↳ Richtet für jede Achse einen unabhängigen Hof mit zwei Portionen ein.
            Cell Corner(int x,int z)=>horizontal?new(z,x):new(x,z);  // ↳ Vertauscht die Achsen des gesamten Umrisses.
            PlantOffset P(int cm,int along=0)=>horizontal?new(along,cm):new(cm,along);  // ↳ Misst vom Mittelpunkt des jeweiligen Teilbereichs aus.
            Check(v.PrepareBeds([Corner(84,0),Corner(200,0),Corner(200,400),Corner(84,400)],PlotStyle.InkBed).Ok,"Freies Beet für Randreihe");FinishWork();  // ↳ Der erste Streifen belegt von der ersten Meterzelle nur 16 cm.
            int strip=v.F.Tiles.Single().Id;  // ↳ Der ursprüngliche Teil behält seine Kennung.
            Check(v.SplitBed(strip,horizontal,1).Ok&&v.F.Find(strip)!.SquareMetres==.64,"Randstreifen mit 0,64 m²");  // ↳ Der schmale Bereich bietet drei Radieschen Platz.
            int next=v.F.Tiles.Single(t=>t.Id!=strip).Id;  // ↳ Der angrenzende Meter bleibt für die Möhren frei.
            var blank=ValleyStore.Encode(v);var edge=v.By(strip)!.At;  // ↳ Nutzt denselben Randstreifen in umgekehrter Reihenfolge.
            void BlockRow(string stage){  // ↳ Die Möhre steht fünf Zentimeter jenseits der Grenze, die Radieschenreihe acht Zentimeter davor.
                var before=ValleyStore.Encode(v);  // ↳ Hält auch vorgemerkte Saat und die Folge der Arbeiten fest.
                var view=v.ActionsAt(strip,a).Single(action=>action.Key=="sow");  // ↳ Die Objektaktion darf keine ausführbare Reihe versprechen.
                var order=v.Order("sow",edge,a);  // ↳ Ein Klick auf den Streifen muss dieselbe Grenze beachten.
                var area=v.Area("sow",edge,edge,a);  // ↳ Auch der Flächenauftrag prüft den konkreten Reihenplatz.
                Check(!view.Ready&&view.Reason.Contains("14 cm")&&!order.Ok&&order.Message==view.Reason&&!area.Ok&&area.Message==view.Reason&&  // ↳ Prüft die strengere der beiden Kulturen.
                    v.FreeSeed(a)==1&&v.FreeSeed(b)==0&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Bei einer Sperre bleibt der Hof einschließlich des Nachbarpunkts unverändert.
                    $"Reihe nach Punkt · {stage} · waagerecht {horizontal} · 13 cm · {view.Reason} · {order.Message} · {area.Message}");  // ↳ Nennt den fehlerhaften Bedienweg schon vor der Korrektur.
            }  // ↳ Ende der Gegenprobe an der Grenze.
            Check(v.SowPoints(next,b,[P(-45)]).Ok,"Möhre vor der Randreihe vormerken");BlockRow("vorgemerkt");  // ↳ Prüft die neue Reservierung vor dem ersten Arbeitsschritt.
            v=ValleyStore.Decode(ValleyStore.Encode(v));BlockRow("Vormerkung geladen");  // ↳ Die noch nicht ausgeführte Saat sperrt auch nach dem Laden.
            v.Cancel();Check(v.Order("sow",edge,a).Ok,"Abgesagter Punkt blockiert die Reihe");v.Cancel();  // ↳ Ein abgebrochener Punkt bindet keinen Platz mehr.
            Check(v.SowPoints(next,b,[P(-45)]).Ok,"Möhre am Rand aussäen");FinishWork();  // ↳ Der tatsächliche Bestand ersetzt die Vormerkung.
            v=ValleyStore.Decode(ValleyStore.Encode(v));BlockRow("Bestand geladen");  // ↳ Prüft die belegte Wurzel statt des Auftrags.
            Check(v.SetPlace(next,0,P(-44)).Ok&&v.ActionsAt(strip,a).Single(action=>action.Key=="sow").Ready&&  // ↳ Ein Zentimeter mehr genügt auf beiden Achsen.
                v.Area("sow",edge,edge,a).Ok&&v.FreeSeed(a)==0,"Reihe bei 14 cm nicht freigegeben");FinishWork();  // ↳ Die Flächenauswahl darf den Streifen wieder bestellen.
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Kontrolliert beide tatsächlich ausgeführten Saaten.
            Check(v.F.Find(strip)!.Crop==a&&v.F.Find(next)!.Crop==b&&v.F.Seeds[a]==0&&v.F.Seeds[b]==0,"Reihe und Punkt nach Laden");  // ↳ Beide Portionen sind genau einmal verbraucht.
            v=ValleyStore.Decode(blank);  // ↳ Für die Gegenrichtung beginnt derselbe Lauf wieder mit beiden freien Teilflächen.
            Check(v.Engage("tomke",Contract.Aushilfe).Ok&&v.SetDuties("tomke",0,false).Ok&&v.BookShift("tomke",v.F.Day,300,240).Ok,"Schicht für Reihensaat");  // ↳ Die Aushilfe übernimmt ausschließlich den zugewiesenen Auftrag.
            void WaitUntil(Func<bool> ready,string why){  // ↳ Beobachtet den tatsächlichen Schichtverlauf auf beiden Achsen.
                for(int i=0;i<8000&&!ready();i++)v.Advance(.1/Valley.ClockRate);  // ↳ Geht in Zehnteln einer Spielminute vor.
                Check(ready(),why);  // ↳ Ein offen gebliebener Auftrag darf die Prüfung nicht bestehen.
            }  // ↳ Ende der Wartezeit.
            WaitUntil(()=>v.Crew.Single().OnDuty,"Schicht am Randstreifen");  // ↳ Beginnt vor der ersten Zuteilung.
            void RowGap(string phase){  // ↳ Die mittlere Radieschenwurzel steht acht Zentimeter vor dem Schnitt.
                var before=ValleyStore.Encode(v);  // ↳ Speichert Bindungen, Beetdaten und Geld für die Gegenprobe.
                var view=v.SketchSowPoints(next,b,[P(-45)]);var check=v.CheckSowPoints(next,b,[P(-45)]);  // ↳ Fünf Zentimeter jenseits des Schnitts ergeben dreizehn Zentimeter Abstand.
                var attempt=v.SowPoints(next,b,[P(-45)]);  // ↳ Versucht den Auftrag auch ohne Freigabe der Anzeige.
                Check(!view.Ok&&!check.Ok&&!attempt.Ok&&view.Message.Contains("14 cm")&&check.Message==view.Message&&attempt.Message==view.Message,  // ↳ Vorschau und eigentlicher Auftrag müssen die Reihenwurzel berücksichtigen.
                    $"Randreihe {phase} · waagerecht {horizontal} · 13 cm · {view.Message} · {attempt.Message}");  // ↳ Der Fehlertext unterscheidet Auftrag und Pflanzenbestand.
                Check(v.CheckSowPoints(next,b,[P(-44)]).Ok&&v.DistributeSeeds(next,b,3,out var spread).Ok&&v.CheckSowPoints(next,b,spread).Ok&&  // ↳ Sechs Zentimeter neben dem Schnitt sind exakt erlaubt, die automatische Wahl bleibt möglich.
                    before.SequenceEqual(ValleyStore.Encode(v)),phase+" · Abstand, Verteilung oder Bestand");  // ↳ Die Vorschau darf keine weitere Saat binden.
            }  // ↳ Ende der Prüfung auf denselben Weltpositionen.
            Check(v.Order("sow",v.By(strip)!.At,a).Ok,"Eigene Reihensaat am Rand");RowGap("vorgemerkt");  // ↳ Der Auftrag enthält noch keine einzeln gespeicherten Setzpunkte.
            Check(v.AssignStaff("tomke","sow",strip).Ok,"Reihe an Aushilfe übergeben");  // ↳ Das vorgesehene Pflanzmuster bleibt bei der Übergabe erhalten.
            v=ValleyStore.Decode(ValleyStore.Encode(v));RowGap("Personalauftrag geladen");  // ↳ Auch die vorgemerkte Personalreihe schützt die Mitte.
            WaitUntil(()=>v.StaffHolder("sow",strip)==null,"Randreihe ausgeführt");  // ↳ Wartet auf das Ende der tatsächlichen Aussaat.
            v=ValleyStore.Decode(ValleyStore.Encode(v));var row=v.F.Find(strip)!;  // ↳ Prüft die gewachsene Reihe nach erneutem Laden.
            var positions=v.PlantPlaces(row);  // ↳ Kontrolliert die verwendeten Weltpunkte unabhängig von der Vorschau.
            Check(row.Crop==a&&row.SpotCount==0&&positions.Length==3&&PlantOffset.At(positions[1])==P(0),"Radieschen in der Streifenmitte");  // ↳ Die Mittelwurzel liegt bei 92 cm und nicht am Rand des ganzen Meters.
            RowGap("Reihe geladen");  // ↳ Eine normale Reihe besitzt noch keine gespeicherten Änderungen an Einzelplätzen.
            Check(v.SetPlace(strip,0,P(0,-110)).Ok,"Äußere Pflanze der Reihe versetzen");RowGap("teilweise versetzt");  // ↳ Die Änderung einer Randpflanze darf die übrigen Plätze nicht unsichtbar machen.
            Check(v.SowPoints(next,b,[P(-44)]).Ok,"Möhre im Grenzabstand säen");FinishWork();  // ↳ Belegt tatsächlich den gerade noch zulässigen Standort.
            Check(!v.ReviewPlace(next,0,P(-45)).OK&&!v.SetPlace(next,0,P(-45)).Ok,"Versetzen zur unveränderten Reihenwurzel");  // ↳ Ein späterer Umzug darf den Abstand nicht unterschreiten.
            Check(v.SetPlace(strip,1,P(-3)).Ok&&v.SetPlace(next,0,P(-45)).Ok,"Alter Reihenplatz nach Umsetzen frei");  // ↳ Eine versetzte Wurzel ersetzt den ursprünglichen Platz vollständig.
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Lädt den Zustand mit zwei ausdrücklich veränderten Reihenplätzen.
            Check(v.F.Seeds[a]==0&&v.F.Seeds[b]==0&&PlantOffset.At(v.PlantPlaces(v.F.Find(next)!)[0])==P(-45),"Beide Saaten genau einmal verbraucht");  // ↳ Eine Portion je Kultur genügt auch nach der Korrektur.
        }  // ↳ Ende der Gegenprobe mit eigener, übergebener und teilweise versetzter Reihe.
        Console.WriteLine("OK RANDREIHE · Reihe nach vorgemerktem und gesetztem Punkt, beide Achsen, 13 cm gesperrt, 14 cm frei, Abbruch, Fläche und Laden");  // ↳ Bestätigt die umgekehrte Reihenfolge nach beiden Durchläufen.
        Console.WriteLine("OK TEILABSTAND · beide Achsen, 10 cm gesperrt, 14 cm erlaubt, Auftrag und Bestand nach Laden, Versetzen, Abbruch und Entfernen · Reihe und Personalauftrag bei 13 und 14 cm");  // ↳ Belegt die gleichen Regeln für beide Bedienwege.
    }  // ↳ Ende der Probe zur geteilten Punktsaat.

    static void MixedPoints(){  // ↳ Prüft die Zuordnung frei gesetzter Wurzeln zu zwei selbständig nutzbaren Kulturen.
        var v=Valley.Create(263);  // ↳ Legt einen reproduzierbaren Hof an.
        void Complete(){  // ↳ Lässt die Figur alle vorgemerkten Schritte ausführen.
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1);  // ↳ Begrenzt die Wartezeit bei fehlerhafter Wegeplanung.
            Check(!v.Busy,"Auftrag für Mischpunkte hängt");  // ↳ Verlangt einen abgeschlossenen Arbeitsgang.
        }  // ↳ Ende von Complete
        Check(v.PrepareBeds([new(0,0),new(400,0),new(400,400),new(0,400)],PlotStyle.InkBed).Ok,"Freies Beet zur Mischpunktsaat");Complete();  // ↳ Verwendet eine frei gezeichnete Außenfläche.
        var bed=v.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Alle Eingaben beziehen sich auf die bisherige Beetmitte.
        const string a="radish",b="carrot";  // ↳ Wählt zwei Kulturen mit unterschiedlicher Wachstumsdauer.
        string[] crops=[b,a,b,a];  // ↳ Der erste Klick gehört absichtlich zur rechten Fläche.
        PlantOffset[] sites=[new(83,117),new(-87,-73),new(71,-13),new(-37,71)];  // ↳ Nur die senkrechte Grenze bei zwei Metern trennt diese Gruppen.
        void Block(string[] keys,PlantOffset[] points,string reason){  // ↳ Vergleicht die Ablehnung in Vorschau und verbindlichem Auftrag.
            var before=ValleyStore.Encode(v);  // ↳ Erfasst auch die nächste freie Beetnummer und die Vorräte.
            Check(!v.CheckMixedPoints(bed.Id,keys,points,out _).Ok&&!v.SowMixedPoints(bed.Id,keys,points).Ok&&  // ↳ Ein unzulässiger Entwurf darf keinen einzelnen Auftrag durchlassen.
                before.SequenceEqual(ValleyStore.Encode(v)),reason);  // ↳ Bei Ablehnung bleibt auch die Außenfläche ungeteilt.
        }  // ↳ Ende von Block
        int radish=v.F.Seeds[a],carrot=v.F.Seeds.GetValueOrDefault(b);  // ↳ Merkt die ursprüngliche Zahl an Portionen.
        v.F.Seeds[b]=0;Block(crops,sites,"Fehlende zweite Saat ohne Teilbuchung");  // ↳ Auch die verfügbare erste Kultur darf nicht reserviert werden.
        v.F.Seeds[b]=Math.Max(1,carrot);carrot=v.F.Seeds[b];  // ↳ Stellt für die Geometrieproben ausreichend Saatgut bereit.
        Block([a,b,a,b],[new(-80,-80),new(80,-80),new(80,80),new(-80,80)],"Schachbrett nicht geradlinig teilbar");  // ↳ Keine Trennachse darf Pflanzen vertauschen.
        Block([a,b],[new(-1,0),new(1,0)],"Beidseits zu dicht an der Teilungsgrenze");  // ↳ Prüft den Mindestabstand zum inneren Rand.
        Block([a,b],[new(-80,-80),new(-30,-30)],"Keine Metergrenze zwischen beiden Kulturen");  // ↳ Verschiedene Punkte allein genügen nicht zur Teilung.
        Block(crops,[sites[0],sites[1],sites[0],sites[3]],"Doppelte Wurzel innerhalb einer Kultur");  // ↳ Gültige Trennung hebt die Abstandsregeln nicht auf.
        Block([a,"unbekannt"],[sites[1],sites[0]],"Unbekannte Kultur");  // ↳ Verhindert den Zugriff auf einen ungültigen Saatgutschlüssel.
        Block([a,b,"chive"],[sites[1],sites[0],sites[3]],"Dritte Kultur");  // ↳ Erlaubt nur zwei unabhängige Teilflächen.
        Block([a,b],sites,"Unterschiedliche Zahl von Pflanzen und Orten");  // ↳ Kein stilles Abschneiden der Eingabe.
        var empty=ValleyStore.Encode(v);  // ↳ Auch gültige Vorschauen dürfen noch nichts verändern.
        var rotated=sites.Select(p=>new PlantOffset(p.South,p.East)).ToArray();  // ↳ Tauscht die Achsen für eine eindeutige waagerechte Teilung.
        Check(v.CheckMixedPoints(bed.Id,crops,rotated,out var horizontal).Ok&&horizontal is {Horizontal:true,Offset:2},"Waagerechte Mischpunkte");  // ↳ Prüft beide möglichen Trennrichtungen.
        Check(v.CheckMixedPoints(bed.Id,crops,sites,out var plan).Ok&&plan is {Horizontal:false,Offset:2,FirstCrop:a,SecondCrop:b}&&  // ↳ Die räumliche Seite zählt unabhängig von der Eingabereihenfolge.
            plan.First.Area==8&&plan.Second.Area==8&&empty.SequenceEqual(ValleyStore.Encode(v)),"Zwei gleiche Teilflächen ohne Buchung");  // ↳ Verhindert eine vorzeitige Änderung.
        Check(v.SowMixedPoints(bed.Id,crops,sites).Ok&&v.Player.Jobs.Count==2&&v.FreeSeed(a)==radish-1&&v.FreeSeed(b)==carrot-1,"Beide Saaten gemeinsam reserviert");  // ↳ Bestätigt genau einen Auftrag pro Art.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Der geladene Hof muss die Zuordnung beider Aufträge tragen.
        var left=v.At(new(1,1))!;var right=v.At(new(2,1))!;  // ↳ Liest die tatsächlichen Bereiche anhand ihrer Weltlage.
        Check(left.BedNumber==bed.Id&&right.BedNumber==bed.Id&&left.Id!=right.Id,"Gemeinsamer Rahmen mit eigenen Kennungen");  // ↳ Keine unabhängigen Ersatzbeete.
        Complete();v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft beide fertig gesäten Kulturen nach einem zweiten Laden.
        bool Same(Site part,string key){  // ↳ Rechnet gespeicherte Wurzelorte in das ursprüngliche Bezugssystem zurück.
            var tile=v.F.Find(part.Id)!;  // ↳ Verwendet die aktuelle Kachel nach jedem Laden.
            var actual=v.PlantPlaces(tile).Select(p=>PlantOffset.At(p+part.Form!.Centre-bed.Form!.Centre));  // ↳ Die verschobene Teilmitte darf keine Wurzel versetzen.
            return tile.Crop==key&&tile.SpotCount==2&&actual.SequenceEqual(sites.Where((_,i)=>crops[i]==key));  // ↳ Auch die Reihenfolge innerhalb der Kultur bleibt erhalten.
        }  // ↳ Ende von Same
        Check(Same(left,a)&&Same(right,b)&&v.F.Seeds[a]==radish-1&&v.F.Seeds[b]==carrot-1,"Unveränderte Weltorte und genau eine Portion pro Art");  // ↳ Prüft Auswahl und Verbrauch.
        int dry=v.Game.Moisture(v.F.Find(right.Id)!);  // ↳ Erfasst die unberührte Vergleichsfläche.
        Check(v.Order("water",left.At).Ok,"Nur die Radieschen wässern");Complete();  // ↳ Pflegt die linke Fläche getrennt.
        Check(v.Game.Wet(v.F.Find(left.Id)!)&&v.Game.Moisture(v.F.Find(right.Id)!)==dry,"Gießen bleibt auf den linken Bereich begrenzt");  // ↳ Verhindert gemeinsamen Wasserverbrauch.
        void Grow(Site target){  // ↳ Wartet mit regulären Tageswechseln bis zur Reife der gewählten Kultur.
            for(int day=0;day<25&&!v.F.Find(target.Id)!.Ready;day++){  // ↳ Begrenzt die Wartezeit bei ausbleibendem Wachstum.
                foreach(var part in new[]{left,right}){  // ↳ Versorgt nur tatsächlich wachsende Pflanzen.
                    var t=v.F.Find(part.Id)!;  // ↳ Holt den Bestand der jeweiligen Teilfläche.
                    if(t.Crop==""||t.Ready||v.Game.Wet(t)||v.S.Water.Need(t)==0)continue;  // ↳ Überspringt geräumte oder versorgte Flächen.
                    Check(v.Order("water",part.At).Ok,"Mischkultur wässern");Complete();  // ↳ Pflegt jeden Bereich über einen eigenen Auftrag.
                }  // ↳ Ende der Pflege
                Check(v.Finish().Ok,"Wachstumsnacht der Mischkultur");  // ↳ Lässt beide Kulturen im selben Wetter wachsen.
            }  // ↳ Ende der Wachstumsphase
            Check(v.F.Find(target.Id)!.Ready,"Teilfläche erntereif");  // ↳ Die Probe setzt das Alter nicht von Hand.
        }  // ↳ Ende von Grow
        Grow(left);  // ↳ Erntet die schnellere Kultur zuerst.
        var neighbour=v.F.Find(right.Id)!;int age=neighbour.Age;var shoots=v.History(neighbour)!.Shoots!.ToArray();  // ↳ Hält den exakten Zustand der anderen Kultur fest.
        int stock=v.Stock,first=v.Game.HarvestUnits(v.F.Find(left.Id)!);  // ↳ Erwartet nur die tatsächlich reife Teilmenge.
        Check(v.Order("harvest",left.At).Ok,"Radieschen ernten");v=ValleyStore.Decode(ValleyStore.Encode(v));Complete();  // ↳ Unterbricht den ersten Ernteauftrag durch Laden.
        neighbour=v.F.Find(right.Id)!;  // ↳ Vergleicht den geladenen Nachbarbestand mit der vorherigen Aufnahme.
        Check(v.Stock==stock+first&&v.F.Find(left.Id) is {Crop:"",SpotCount:0}&&Same(right,b)&&neighbour.Age==age&&  // ↳ Die zweite Kultur bleibt vollständig bestehen.
            v.History(neighbour)!.Shoots!.SequenceEqual(shoots)&&!v.JoinBed(left.Id).Ok,"Ernte ohne Verlust der benachbarten Möhren");  // ↳ Das belegte Beet darf noch nicht vereinigt werden.
        Grow(right);stock=v.Stock;int second=v.Game.HarvestUnits(v.F.Find(right.Id)!);  // ↳ Ermittelt die zweite Ernte getrennt nach ihrem eigenen Wachstum.
        Check(v.Order("harvest",right.At).Ok,"Möhren ernten");Complete();  // ↳ Nutzt denselben Ernteweg an einer anderen Fläche.
        Check(v.Stock==stock+second&&v.JoinBed(right.Id).Ok&&v.By(bed.Id)!.Form!.Points.SequenceEqual(bed.Form!.Points),"Beide Ernten und ursprünglicher Rand");  // ↳ Erst nach vollständiger Räumung lassen sich die Flächen vereinen.
        Console.WriteLine("OK MISCHPUNKTE KERN · beide Achsen, Sperren ohne Teilbuchung, Weltorte, Einzelpflege und zwei Ernten nach Laden");  // ↳ Meldet den vollständigen Kernweg.
    }  // ↳ Ende von MixedPoints

    static void PointCuts(){  // ↳ Bei Minze auf acht Quadratmetern die Portionsgrenze und die Vollbelegung durchspielen.
        const string crop="mint";  // ↳ Neun Pflanzen je Portion und vier reguläre Ernten laut Kulturprofil.
        PlantOffset[] places=[new(-161,-72),new(-98,-58),new(-26,-64),new(24,-68),new(92,-57),new(171,-69),  // ↳ Die Zentimeterangaben beziehen sich auf die Mitte der freien Kontur.
            new(-153,8),new(-107,-4),new(-37,13),new(31,-6),new(102,7),new(158,-11),  // ↳ Der zehnte frei gewählte Punkt erfordert eine zweite Portion.
            new(-168,65),new(-97,73),new(-31,53),new(33,68),new(104,61),new(162,67)];  // ↳ Die letzte Teilreihe schöpft die Kapazität des gezeichneten Beets aus.
        foreach(var (count,packets,limit) in new[]{(9,1,1),(10,2,1),(18,2,2)}){  // ↳ Saatkosten und Grundertrag haben unterschiedliche Schwellen.
            var v=Valley.Create(263);  // ↳ Dieselbe Welt für jede Belegung von Anfang an spielen.
            void Complete(){  // ↳ Auch Wege zum Brunnen und zum Beet regulär ausführen.
                for(int tick=0;tick<8000&&v.Busy;tick++)v.Advance(.1/Valley.ClockRate);  // ↳ In Zehnteln einer Spielminute bis zum Abschluss fortschreiten.
                Check(!v.Busy,"Minze · Auftrag hängt");  // ↳ Ein liegen gebliebener Auftrag darf kein positiver Befund sein.
            }  // ↳ Ende der Auftragsausführung.
            Check(v.PrepareBeds([new(0,0),new(400,0),new(400,200),new(0,200)],PlotStyle.InkBed).Ok,"Minze · Kontur");Complete();  // ↳ Tatsächlich vier mal zwei Meter frei umschließen.
            var site=v.S.Sites.Single(s=>s.Kind=="bed");  // ↳ Nur die unveränderliche Kennung und Lage nach dem Laden wiederverwenden.
            var points=places[..count];  // ↳ Jede Variante setzt dieselben ersten neun Wurzeln.
            decimal cash=v.F.Money;  // ↳ Den Kauf vom übrigen Hofaufbau abgrenzen.
            Check(v.F.Seeds[crop]==0&&v.Buy(crop).Ok,"Minze · erste Handelssaat");  // ↳ Eine echte Portion über den üblichen Saatkauf beschaffen.
            if(packets==2){  // ↳ Beim Übergang über die erste Portion reichen neun Plätze weiterhin aus.
                var before=ValleyStore.Encode(v);  // ↳ Den gesamten Hof vor beiden Ablehnungen sichern.
                Check(v.CheckSowPoints(site.Id,crop,places[..9]).Ok&&!v.CheckSowPoints(site.Id,crop,points).Ok&&  // ↳ Die Vorschau muss die tatsächlich gewählte Pflanzenzahl berücksichtigen.
                    !v.SowPoints(site.Id,crop,points).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Minze · fehlende zweite Portion verändert den Hof");  // ↳ Weder Punkte noch Geld oder Saat vorzeitig buchen.
                Check(v.Buy(crop).Ok,"Minze · zweite Handelssaat");  // ↳ Die fehlende Portion genau einmal kaufen.
            }  // ↳ Für neun Punkte bleibt es beim ersten Kauf.
            Check(v.F.Money==cash-8.40m*packets&&v.F.Seeds[crop]==packets,"Minze · Kaufpreis je Portion");  // ↳ Mit dem Katalogwert und der unabhängig vorgegebenen Menge rechnen.
            decimal paid=v.F.Money;  // ↳ Aussaat und Schnitt verursachen keine weitere Kaufbuchung.
            Check(v.SowPoints(site.Id,crop,points).Ok&&v.FreeSeed(crop)==0&&v.F.Seeds[crop]==packets,"Minze · Saat reserviert");  // ↳ Die Vorratsbuchung folgt erst am Beet.
            v=FarmFixtures.CheckedReload(v,Check);Complete();  // ↳ Den geladenen Punktauftrag fertigstellen.
            void Roots(int round){  // ↳ Die belegten Plätze vor und nach jedem Schnitt unabhängig von der laufenden Nummer prüfen.
                var bed=v.F.Find(site.Id)!;var history=v.History(bed);  // ↳ Kein Verweis auf eine Pflanze aus dem alten Spielstand.
                Check(bed.Crop==crop&&bed.SquareMetres==8&&bed.Round==round&&bed.Density==0&&bed.SpotCount==count&&history?.SownSpots==count,"Minze · Belegung oder Runde");  // ↳ Die Punktsaat behält ihre eigene Anzahl bei normalem Grundabstand.
                var layout=Bloom.Planting.For(bed);  // ↳ Die wirksamen Werte am gepflanzten Beet prüfen.
                Check(layout.Plants==count&&layout.Portions==packets&&layout.Yield==limit&&v.F.Seeds[crop]==0&&v.FreeSeed(crop)==0,"Minze · neue Portion oder falscher Ertrag");  // ↳ Eine Folgeernte ist keine Neuaussaat.
                Check(v.PlantPlaces(bed).SequenceEqual(points.Select(p=>p.Metres)),"Minze · Reihenfolge oder Lage der Wurzeln verändert");  // ↳ Jede Pflanze muss am ursprünglichen Punkt bleiben.
                if(round>0)Check(history?.Shoots?.Length==4*count,"Minze · Einzelzustände fehlen");  // ↳ Nach dem Schnitt weiterhin vier Zustandswerte je Pflanze verlangen.
            }  // ↳ Ende der Ortsprüfung.
            Check(v.F.Money==paid&&!v.Order("cutback",site.At).Ok,"Minze · unreifer Rückschnitt");  // ↳ Ein zu früher Auftrag verändert weder Ertrag noch Kaufpreis.
            int total=0;  // ↳ Auch bereits verdorbene frühere Ernten gehören in die Erntechronik.
            for(int number=1;number<=5;number++){  // ↳ Vier Rückschnitte einschließlich der letzten regulären Runde und eine normale Schlussernte.
                int round=Math.Min(number-1,3);Roots(round);  // ↳ Rückschnitt hält die letzte produktive Runde offen.
                for(int night=0;night<20&&!v.F.Find(site.Id)!.Ready;night++){  // ↳ Reife über echte Nächte erreichen, ohne das Alter zu setzen.
                    var bed=v.F.Find(site.Id)!;  // ↳ Jede Nacht mit der wiederhergestellten Kultur beginnen.
                    if(!v.Game.Wet(bed)&&v.S.Water.Need(bed)>0){Check(v.Order("water",site.At).Ok,"Minze · gießen");Complete();}  // ↳ Trockenes Beet bei Bedarf tatsächlich versorgen.
                    Check(v.Finish().Ok,"Minze · Wachstumsnacht");v=FarmFixtures.CheckedReload(v,Check);Roots(round);  // ↳ Auch während des Neuaustriebs die Positionen erhalten.
                }  // ↳ Ende der Wachstumsphase.
                var ripe=v.F.Find(site.Id)!;bool keep=number<5;  // ↳ Erst die letzte gewöhnliche Ernte soll die Fläche räumen.
                int units=v.Game.HarvestUnits(ripe),stock=v.Stock;decimal money=v.F.Money;  // ↳ Die Wirkung dieser Ernte von früherem Verderb trennen.
                Check(ripe.Ready&&units>=1&&units<=limit&&v.Order(keep?"cutback":"harvest",site.At).Ok,"Minze · reifer Bestand und Mengengrenze");  // ↳ Der Standort darf den Grundertrag mindern.
                v=FarmFixtures.CheckedReload(v,Check);Roots(round);  // ↳ Der laufende Schnitt muss das Laden überstehen.
                Check(v.Player.Jobs.Single().CutBack==keep&&!v.Order("harvest",site.At).Ok,"Minze · Schnittart oder doppelter Auftrag");  // ↳ Dieselbe Ernte nicht zweimal buchen.
                Complete();v=FarmFixtures.CheckedReload(v,Check);total+=units;  // ↳ Das unmittelbare Ergebnis nochmals laden.
                Check(v.Stock==stock+units&&v.Diary.Picks[crop].Units==total&&v.Diary.Picks[crop].Rounds==number&&v.F.Money==money&&v.F.Seeds[crop]==0,"Minze · Erntemenge, Kasse oder Saat");  // ↳ Jede gemessene Ernte genau einmal in Vorrat und Chronik zählen.
                if(keep){Roots(Math.Min(number,3));Check(!v.F.Find(site.Id)!.Ready,"Minze · sofort erneut reif");}  // ↳ Die stehen gebliebenen Wurzeln müssen erst nachwachsen.
            }  // ↳ Ende der fünf tatsächlichen Ernten.
            Check(v.F.Find(site.Id) is {Crop:"",SpotCount:0,Round:0}&&v.Diary.Nature?.Beds.ContainsKey(site.Id)!=true,"Minze · Wurzeln nach Schlussernte");  // ↳ Frühere Punkte dürfen keine folgende Pflanzung belegen.
        }  // ↳ Ende der drei Belegungsfälle.
        Console.WriteLine("OK PUNKTSCHNITT · Minze auf 8 m² · 9, 10 und 18 Punkte · 1, 2 und 2 Portionen zu je 8,40 € · Grundertrag 1, 1 und 2 · je vier Rückschnitte und Schlussernte nach Laden");  // ↳ Nur nach allen Belegungen und Kontrollpunkten Erfolg melden.
    }  // ↳ Ende der Folgeernte bei Punktsaat.

    static void SeedSpacingChecks(){  // ↳ Trennt die Vorschau für freie Punkte von der Dichte einer Reihensaat.
        const string crop="radish";  // ↳ Bei Radieschen liegen vier Reihen mit je vier Pflanzen auf vier Quadratmetern.
        Check(Valley.SeedSpacingFor(crop,[]) is {Count:0,ClosestCm:null,MinimumCm:14,SharedPercent:0},"Leere Auswahl ohne erfundenen Abstand");  // ↳ Ohne Paar gibt es keinen Abstandswert.
        Check(Valley.SeedSpacingFor(crop,[new(19,-21)]) is {Count:1,ClosestCm:null,MinimumCm:14,SharedPercent:0},"Einzelpflanze ohne Konkurrenz");  // ↳ Eine einzelne Wurzel beansprucht keinen gemeinsamen Raum.
        void Compare(string key,PlantOffset[] points){  // ↳ Vergleicht die schnelle Suche mit einer unabhängigen vollständigen Paarprüfung.
            var original=points.ToArray();double best=double.PositiveInfinity;  // ↳ Der Entwurf darf beim Sortieren seine Reihenfolge nicht verlieren.
            for(int i=0;i<points.Length;i++)for(int j=0;j<i;j++){  // ↳ Das kleine Referenzfeld braucht weder Sortierung noch Suchfenster.
                double dx=points[i].East-points[j].East,dz=points[i].South-points[j].South;  // ↳ Verwendet die gewählten Zentimeter ohne Rundung auf Meter.
                best=Math.Min(best,Math.Sqrt(dx*dx+dz*dz));  // ↳ Auch diagonale Verbindungen können das engste Paar sein.
            }  // ↳ Ende des vollständigen Vergleichs.
            var preview=Valley.SeedSpacingFor(key,points);  // ↳ Dieselbe Berechnung verwendet die Spieloberfläche.
            Check(preview.Crop==key&&preview.Count==points.Length&&preview.ClosestCm is double cm&&Math.Abs(cm-best)<1e-9,"Paarabstand bei "+key);  // ↳ Bindet den Messwert an die richtige Kultur.
            Check(points.SequenceEqual(original)&&preview==Valley.SeedSpacingFor(key,points.Reverse().ToArray()),"Stabile Punktfolge und umkehrbare Eingabe");  // ↳ Eingabereihenfolge und Suchrichtung ändern das Ergebnis nicht.
        }  // ↳ Ende der unabhängigen Abstandsmessung.
        Compare(crop,[new(63,47),new(-81,54),new(58,-71),new(-75,-63),new(75,31)]);  // ↳ Das engste Paar bildet ein rechtwinkliges Dreieck mit 12 und 16 cm langen Katheten.
        Compare("carrot",[new(12,84),new(-70,-51),new(11,-82),new(43,13),new(-49,-26)]);  // ↳ Unregelmäßige Auswahl auf beiden Seiten der Beetmitte.
        var row=Enumerable.Range(-2048,4096).Select(i=>new PlantOffset(5,i*41)).ToArray();  // ↳ Rein geometrischer Belastungsfall ohne Behauptung einer solchen Beetgröße im Spiel.
        Check(Valley.SeedSpacingFor(crop,row) is {Count:4096,ClosestCm:41,SharedPercent:0},"Senkrechte Reihe ohne Überschneidung");  // ↳ Gleiche Ostkoordinaten und weit entfernte Nachbarn.
        var farm=Valley.Create(263);  // ↳ Die weiteren Proben verwenden reguläre Spielaufträge und reale Pflanzenorte.
        void Complete(){  // ↳ Wartet auf die Ausführung im Spielkern.
            for(int i=0;i<8000&&farm.Busy;i++)farm.Advance(.1);  // ↳ Schließt auch den Weg zum Beet ein.
            Check(!farm.Busy,"Wurzelvergleich wartet auf Auftrag");  // ↳ Eine blockierte Aufgabe ist kein erfolgreicher Vergleich.
        }  // ↳ Ende der begrenzten Wartezeit.
        Check(farm.PrepareBeds([new(0,0)],PlotStyle.Marks).Ok,"Beet für die Abstandsvorschau");Complete();  // ↳ Erstellt ein eigenes Beet von zwei mal zwei Metern.
        var site=farm.S.Sites.Single(b=>b.Kind=="bed");int id=site.Id;  // ↳ Verfolgt dasselbe Beet nach jedem Einlesen.
        farm.F.Seeds[crop]=4;var baseline=ValleyStore.Encode(farm);  // ↳ Hält auch die Menge für die dichteste Reihensaat bereit.
        foreach(int density in new[]{-2,-1,0,1}){  // ↳ Die regulären Reihen bilden vier Vergleichsfälle, freie Punkte bleiben bei Normaldichte.
            farm=ValleyStore.Decode(baseline);  // ↳ Beginnt jeden Vergleich im gleichen leeren Beet.
            Check(farm.Order("sow",site.At,crop,density).Ok,"Reihensaat zur Gegenprobe");Complete();  // ↳ Die gewählte Dichte beeinflusst die Zahl der Pflanzen.
            var rows=farm.F.Find(id)!;var places=farm.PlantPlaces(rows);  // ↳ Liest die tatsächlichen Positionen der Reihen.
            Check(rows.Density==density&&places.Length==Bloom.Planting.For(rows).Plants&&farm.RootOverlap(rows,0,places).Mature==40,"Natürlicher Wurzeldurchmesser bei Dichte "+density);  // ↳ Auch engere Reihen verkleinern die ausgewachsene Wurzel nicht.
        }  // ↳ Ende der Dichtevergleiche.
        farm=ValleyStore.Decode(baseline);var before=ValleyStore.Encode(farm);  // ↳ Freie Punktsaat erhält wieder das unbestellte Beet.
        PlantOffset[] pair=[new(-56,-39),new(-40,-39),new(47,51)];  // ↳ Zwei eng stehende Radieschen und eine unbeteiligte dritte Pflanze.
        Check(farm.CheckSowPoints(id,crop,[new(0,0),new(14,0)]).Ok&&!farm.CheckSowPoints(id,crop,[new(0,0),new(13,0)]).Ok,"Mindestmaß und ein Zentimeter darunter");  // ↳ Der verbindliche Abstand unterscheidet sich vom vollen Wurzelraum.
        var planned=Valley.SeedSpacingFor(crop,pair);  // ↳ Prüft die Vorhersage vor der eigentlichen Saat.
        Check(planned is {ClosestCm:16,MinimumCm:14,SharedPercent:43}&&before.SequenceEqual(ValleyStore.Encode(farm)),"16 cm erlaubt, bei Reife 43 Prozent gemeinsamer Wurzelraum");  // ↳ Der feste Referenzwert stammt aus dem Schnitt zweier Kugeln mit 20 cm Radius.
        Check(farm.SowPoints(id,crop,pair).Ok,"Setzpunkte freigeben");Complete();  // ↳ Führt den echten Auftrag erst nach der unverbindlichen Vorschau aus.
        for(int day=0;day<20&&!farm.F.Find(id)!.Ready;day++){  // ↳ Beobachtet tatsächliches Wachstum bis zur Reife.
            var current=farm.F.Find(id)!;  // ↳ Folgt der aktuellen Pflanzengeneration.
            if(!farm.Game.Wet(current)&&farm.S.Water.Need(current)>0){Check(farm.Order("water",site.At).Ok,"Paar versorgen");Complete();}  // ↳ Wässert nur bei Bedarf über den Spielerauftrag.
            Check(farm.Finish().Ok,"Wachstum der Wurzeln");  // ↳ Setzt weder Alter noch Reife von Hand.
        }  // ↳ Ende der Wachstumszeit.
        farm=ValleyStore.Decode(ValleyStore.Encode(farm));  // ↳ Auch nach Laden muss der berechnete Ort gelten.
        var ripe=farm.F.Find(id)!;var actual=farm.PlantPlaces(ripe);  // ↳ Verwendet die tatsächlich belegten Orte und den gespeicherten Zustand.
        Check(ripe.Ready&&actual.SequenceEqual(pair.Select(p=>p.Metres)),"Reife und Wurzelorte nach Laden");  // ↳ Keine verschobene Pflanze als Vergleich zulassen.
        var contact=farm.RootOverlap(ripe,0,actual);  // ↳ Der echte Wurzelkontakt enthält den Anteil am heutigen Wachstumstag.
        Check(contact.Nearest==1&&contact.Proposed==planned.SharedPercent&&contact.AtMaturity==contact.Proposed&&farm.RootOverlap(ripe,2,actual).Proposed==0,"Reifer Bestand bestätigt Paar und freie dritte Wurzel");  // ↳ Die maximale Überschneidung betrifft nur das engste Paar.
        Console.WriteLine("OK WURZELABSTAND · Paarvergleich, Einzelpflanze, senkrechte Reihe, vier Reihendichten und reife Punktsaat nach Laden");  // ↳ Meldet den Marker erst nach dem Vergleich mit dem tatsächlichen Wurzelraum.
    }  // ↳ Ende von SeedSpacingChecks.

    static void PointSeeds(){  // ↳ Verfolgt eine selbst gewählte Teilbelegung von der Vorschau bis zur Ernte.
        var v=Valley.Create(263);  // ↳ Verwendet dieselbe Wetterfolge für die gesamte Prüfung.
        void Complete(){  // ↳ Lässt die Figur alle Wege und Arbeiten tatsächlich ausführen.
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1);  // ↳ Begrenzt die Wartezeit bei fehlerhafter Wegfindung.
            Check(!v.Busy,"Auftrag für die Punktsaat hängt");  // ↳ Prüft die fertige Arbeit.
        }  // ↳ Ende von Complete
        static void Reject(byte[] source,Action<Valley> change,string reason){  // ↳ Verändert für jeden Gegenfall eine neue Kopie des gültigen Stands.
            var bad=ValleyStore.Decode(source);change(bad);  // ↳ Vermeidet gegenseitige Einflüsse der Fehlerfälle.
            try{ValleyStore.Encode(bad);}catch(InvalidDataException){return;}  // ↳ Erwartet die fachliche Ablehnung vor dem Schreiben.
            throw new Exception("Ungültige Punktsaat angenommen · "+reason);  // ↳ Meldet das fehlende Prüfkriterium.
        }  // ↳ Ende von Reject
        Cell[] rim=[new(0,0),new(400,0),new(400,200),new(0,200)];  // ↳ Erst auf acht Quadratmetern tragen Radieschen bei voller Belegung zwei Ernteeinheiten.
        Check(v.PrepareBeds(rim,PlotStyle.InkBed).Ok,"Freies Beet zur Punktsaat");Complete();  // ↳ Erstellt das Beet über die normale Auftragsfolge.
        var site=v.S.Sites.Single(s=>s.Kind=="bed");int id=site.Id;  // ↳ Verwendet die stabile Beetkennung auch nach dem Laden.
        PlantOffset[] points=[new(-73,-61),new(27,39),new(68,-49)];  // ↳ Drei unterschiedliche Orte abseits der Standardreihen.
        const string crop="radish";int seeds=v.F.Seeds[crop];  // ↳ Vergleicht Vorrat und Reservierung getrennt.
        var empty=ValleyStore.Encode(v);  // ↳ Hält den Zustand vor jeder Vorschau fest.
        Check(v.CheckSowPoints(id,crop,[points[0]]).Ok&&v.CheckSowPoints(id,crop,points).Ok,"Eine Pflanze oder Teilbelegung möglich");  // ↳ Die Auswahl muss keine volle Reihe ergeben.
        var all=(from z in new[]{-75,-25,25,75} from x in new[]{-175,-125,-75,-25,25,75,125,175} select new PlantOffset(x,z)).ToArray();  // ↳ Verteilt die ganze Normalbelegung mit sicheren Abständen.
        Check(v.CheckSowPoints(id,crop,all).Ok&&!v.CheckSowPoints(id,crop,[..all,new(0,0)]).Ok,"Obergrenze der freien Wahl");  // ↳ Auch ein geometrisch freier weiterer Platz darf die Beetkapazität nicht erhöhen.
        Check(!v.DistributeSeeds(id,crop,0,out _).Ok&&!v.DistributeSeeds(id,crop,all.Length+1,out _).Ok,"Unzulässige Anzahl nicht still ändern");  // ↳ Weder null noch Überbelegung darf eine andere Anzahl ergeben.
        foreach(int count in new[]{1,3,all.Length}){  // ↳ Vergleicht Einzelwahl, Teilbelegung und volle Kapazität.
            Check(v.DistributeSeeds(id,crop,count,out var auto).Ok&&auto.Length==count&&auto.Distinct().Count()==count&&v.CheckSowPoints(id,crop,auto).Ok,"Verteilung passt zum Beet und Auftrag");  // ↳ Auch die selbsttätige Verteilung unterliegt der normalen Lageprüfung.
            Check(v.DistributeSeeds(id,crop,count,out var again).Ok&&auto.SequenceEqual(again),"Wiederholbare Punkte in derselben Reihenfolge");  // ↳ Vorschauen verbrauchen keinen Zufallswert.
        }  // ↳ Ende der Anzahlprobe
        PlantOffset[][] invalid=[[],[points[0],points[0]],[new(0,0),new(1,1)],[new(199,0)],[new(202,0)],[new(int.MaxValue,0)]];  // ↳ Deckt Leere, Überlagerung, Abstand und Beetgrenze ab.
        foreach(var bad in invalid)Check(!v.CheckSowPoints(id,crop,bad).Ok&&!v.SowPoints(id,crop,bad).Ok,"Ungültige Punktlage blockiert");  // ↳ Vorschau und Ausführung müssen gleich entscheiden.
        Check(ValleyStore.Encode(v).SequenceEqual(empty),"Punktvorschau und Ablehnungen ohne Buchung");  // ↳ Prüft auch den unveränderten Zufallsstand.
        var chosen=points.ToArray();  // ↳ Übergibt bewusst ein veränderliches Eingabefeld.
        Check(v.SowPoints(id,crop,chosen).Ok,"Punktsaat beauftragt");chosen[0]=chosen[1];  // ↳ Simuliert eine spätere Änderung im geöffneten Werkzeug.
        var order=v.Player.Jobs.Single();  // ↳ Die drei Punkte ergeben genau einen Spielerauftrag.
        Check(order.SeedPoints!.SequenceEqual(points)&&order.SeedUnits==1&&v.FreeSeed(crop)==seeds-1&&v.F.Seeds[crop]==seeds,"Unabhängige Auswahl und eine Reservierung");  // ↳ Keine vorzeitige Ausgabe.
        v.Advance(.1);var pending=ValleyStore.Encode(v);  // ↳ Unterbricht einen bereits begonnenen Auftrag.
        Reject(pending,b=>b.Player.Jobs[0]=order with{SeedUnits=2},"Portionen");  // ↳ Verhindert Mehrverbrauch durch eine falsche Mengenangabe.
        Reject(pending,b=>b.Player.Jobs[0]=order with{Density=1},"Dichte");  // ↳ Schließt eine zweite Berechnung über Reihenabstände aus.
        Reject(pending,b=>b.Player.Jobs[0]=order with{SeedPoints=null},"fehlende Auswahl");  // ↳ Ein laufender Auftrag darf nicht zur Reihensaat werden.
        Reject(pending,b=>b.Player.Jobs[0]=order with{SeedPoints=points[..2]},"gekürzte Auswahl");  // ↳ Prüft die unabhängig gespeicherte Zahl der Pflanzen.
        Reject(pending,b=>b.Helper.Jobs.Add(order),"fremder Auftrag");  // ↳ Nur die Spielfigur darf diese konkrete Auswahl ausführen.
        Reject(pending,b=>b.Player.Jobs[0]=order with{SeedPoints=[points[0],points[0],points[2]]},"Doppelpunkt");  // ↳ Verhindert eine ungültige Ausführung nach dem Laden.
        v=ValleyStore.Decode(pending);v.Cancel();  // ↳ Bricht den geladenen Auftrag ausdrücklich ab.
        Check(!v.Busy&&v.F.Find(id)!.Crop==""&&v.FreeSeed(crop)==seeds,"Abbruch gibt die Portion ohne Aussaat frei");  // ↳ Prüft das leere Beet und den vollständigen Vorrat.
        Check(v.SowPoints(id,crop,points).Ok,"Neue Prüfung nach Abbruch");  // ↳ Erlaubt einen neuen Auftrag auf derselben Fläche.
        v=ValleyStore.Decode(ValleyStore.Encode(v));Complete();  // ↳ Führt ausschließlich die zweite Wahl aus.
        var planted=ValleyStore.Encode(v);v=ValleyStore.Decode(planted);  // ↳ Prüft die fertige Kultur unabhängig vom Arbeitsauftrag.
        var tile=v.F.Find(id)!;  // ↳ Holt den Bestand aus dem geladenen Hof.
        Check(tile.Crop==crop&&tile.SpotCount==3&&v.F.Seeds[crop]==seeds-1&&v.PlantPlaces(tile).SequenceEqual(points.Select(p=>p.Metres)),"Drei beständige Orte und einmaliger Saatverbrauch");  // ↳ Verifiziert alle Pflanzorte in ihrer Auswahlreihenfolge.
        Reject(planted,b=>b.F.Find(id)!.SpotCount=0,"gelöschte Punktzahl");  // ↳ Die bei der Aussaat gespeicherte Belegung muss weiterhin übereinstimmen.
        Reject(planted,b=>b.Diary.Nature=null,"fehlende Pflanzengeschichte");  // ↳ Ohne Standorte wäre nur eine falsche Reihenbelegung möglich.
        Reject(planted,b=>b.History(b.F.Find(id)!)!.Positions!.Remove(1),"fehlender Punkt");  // ↳ Verlangt eine vollständige Zuordnung.
        Reject(planted,b=>b.History(b.F.Find(id)!)!.Positions![1]=points[0],"doppelte Wurzel");  // ↳ Schützt die belegten Abstände auch im fertigen Beet.
        Reject(planted,b=>b.History(b.F.Find(id)!)!.Shoots=new byte[16],"falsche Anzahl Pflanzenzustände");  // ↳ Verhindert vier gespeicherte Zustände für drei Pflanzen.
        var full=Bloom.Planting.For(tile.Definition).On(tile.SquareMetres);  // ↳ Ermittelt die Vergleichsernte einer vollständigen Normalbelegung.
        int limit=Math.Max(1,full.Yield*points.Length/full.Plants);  // ↳ Leitet die Grenze unabhängig von der Berechnung für Teilbelegung ab.
        Check(Bloom.Planting.For(tile).Yield==limit&&limit<full.Yield,$"Ernte nach tatsächlicher Belegung begrenzt · {full.Yield} bei {full.Plants}, {Bloom.Planting.For(tile).Yield} statt {limit} bei {points.Length}");  // ↳ Schließt die volle Flächenernte aus.
        for(int day=0;day<20&&!tile.Ready;day++){  // ↳ Nutzt reguläres Wachstum statt das Alter vorzugeben.
            if(!v.Game.Wet(tile)&&v.S.Water.Need(tile)>0){var water=v.Order("water",site.At);Check(water.Ok,"Teilbelegung gießen · "+water.Message);Complete();}  // ↳ Verhindert Trockenstress während der Wachstumsprobe.
            Check(v.Finish().Ok,"Wachstumsnacht der Punktsaat");  // ↳ Berechnet auch den individuellen Pflanzenzustand.
            v=ValleyStore.Decode(ValleyStore.Encode(v));tile=v.F.Find(id)!;  // ↳ Wiederholt die Prüfung nach jeder Nacht am geladenen Bestand.
            Check(v.History(tile)?.Shoots?.Length==12&&v.PlantPlaces(tile).SequenceEqual(points.Select(p=>p.Metres)),"Drei Pflanzenzustände mit bleibenden Wurzeln");  // ↳ Vier Zustandswerte gehören jeweils zu einer Pflanze.
        }  // ↳ Ende der Wachstumsphase
        int units=v.Game.HarvestUnits(tile),stock=v.Stock;  // ↳ Berücksichtigt den tatsächlichen Standort bei der Erntemenge.
        Check(tile.Ready&&units>=1&&units<=limit&&v.Order("harvest",site.At).Ok,"Reife Teilernte abholen");Complete();  // ↳ Lässt die begrenzte Menge ins Lager bringen.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft den geräumten Bestand nach erneutem Laden.
        Check(v.Stock==stock+units&&v.F.Find(id) is {Crop:"",SpotCount:0}&&v.F.Seeds[crop]==seeds-1,"Begrenzte Ernte ohne Restbelegung und Doppelverbrauch");  // ↳ Das Beet steht wieder für eine neue Kultur frei.
        Console.WriteLine("OK PUNKTERNTE · Abbruch, Auftrag, sichere Punktlage, Wachstum und anteilige Ernte nach Laden");  // ↳ Meldet den vollständigen Kernweg.
    }  // ↳ Ende von PointSeeds

    static void InkBeds(){  // ↳ Prüft die freien Konturen ohne Umweg über eine Maske oder das Meterraster.
        var v=Valley.Create(263);  // ↳ Beginnt mit einem freien Hof und vier Saatportionen Radieschen.
        var before=ValleyStore.Encode(v);  // ↳ Prüft später alle Ablehnungen gegen dieselben Ausgangsdaten.
        Cell[] triangle=[new(-137,-82),new(36,-82),new(-137,43)];  // ↳ Rechtwinkliges Dreieck mit 173 cm Breite und 125 cm Höhe.
        var outline=new BedOutline(PlotStyle.InkBed,triangle);  // ↳ Verwendet die Originalpunkte im negativen Bereich und über beide Nullachsen.
        Check(outline.Problem==""&&outline.Area==1.08125&&outline.Rim.Count==3&&  // ↳ 21.625 halbe Quadratzentimeter bleiben ohne Rasterrundung erhalten.
            outline.Contains(-1.32f,.21f)&&!outline.Contains(.03f,.03f),"Dreieck ohne rechteckigen Ersatz");  // ↳ Die unbemalte Ecke bleibt frei.
        Check(outline.Cells.ToHashSet().SetEquals([new(-2,-1),new(-1,-1),new(0,-1),new(-2,0),new(-1,0)])&&  // ↳ Erfasst auch Meter ohne innenliegenden Mittelpunkt.
            v.InspectInk(triangle.Reverse().ToArray()).Area==outline.Area,"belegte Meter und umgekehrte Richtung");  // ↳ Die Flächenberechnung ist unabhängig vom Umlaufsinn.
        Cell[] edge=[new(1100,0),new(1200,0),new(1200,100),new(1100,100)];  // ↳ Reicht genau bis an die östliche Grundstücksgrenze.
        Check(v.InspectInk(edge) is {Hint:"",Ready.Count:1,Area:1},"Tangente an fremdem Land");  // ↳ Die Grenzlinie allein belegt kein Nachbarfeld.
        var spill=edge.ToArray();spill[1]=new(1201,0);  // ↳ Eine einzige Ecke reicht einen Zentimeter über das Grundstück.
        Check(v.InspectInk(spill) is {Ready.Count:0,Skipped.Count:1}&&  // ↳ Der fremde Meter wird trotz des schmalen Dreiecks erfasst.
            !v.PrepareBeds([..triangle,FieldBrush.Break,..spill],PlotStyle.InkBed).Ok,"keine Teilbuchung auf fremdem Grund");  // ↳ Die erste gültige Insel darf nicht vorab beginnen.
        Cell[] half=[new(0,0),new(100,0),new(100,50),new(0,50)];  // ↳ Die zulässige Mindestfläche liegt vollständig in einem Bodenmeter.
        Cell[] other=half.Select(c=>c.Offset(0,51)).ToArray();  // ↳ Einen Zentimeter Abstand zeichnen, aber denselben Bodenmeter belegen.
        Cell[] separate=[..half,FieldBrush.Break,..other.Select(c=>c.Offset(200,0))];  // ↳ Verschiebt die zweite Insel auf freie Bodenmeter.
        Check(FieldBrush.ValidContours(separate)&&v.InspectInk(separate) is {Area:1,Ready.Count:2,Hint:""},  // ↳ Beide Umrisse bleiben unabhängig.
            "getrennte Inseln ab jeweils 0,50 m²");  // ↳ Die Lücke zwischen den Beeten erhält keine Fläche.
        Cell[] small=[new(0,0),new(100,0),new(100,49),new(0,49)];  // ↳ Der begonnene Entwurf ist noch einen Zentimeter zu schmal.
        Check(v.InspectInk(small) is {Area:.49,Ready.Count:0,Hint.Length:>0},"Fläche vor Erreichen der Mindestgröße");  // ↳ Die Anzeige bleibt vor der Freigabe messbar.
        Check(FieldBrush.ValidContours([new(3500,3500),new(3600,3500),new(3600,3600),new(3500,3600)]),  // ↳ Am äußersten Rand sind Eckpunkte erlaubt, nicht aber weitere Bodenmeter.
            "letzter ganzer Meter der Karte");  // ↳ Die Vorlage bleibt unabhängig vom Eigentümer gültig.
        static Cell[] Strip(int count,int z)=>[..Enumerable.Range(0,count-2).Select(i=>new Cell(i-1024,z)),  // ↳ Viele echte Zentimeterpunkte auf einer geraden Beetkante.
            new(count-1027,z+100),new(-1024,z+100)];  // ↳ Schließt den Streifen über zwei weitere Ecken.
        var limit=Strip(2048,0);  // ↳ Die erste Insel schöpft die zulässige Länge genau aus.
        Check(FieldBrush.ValidContours([..limit,FieldBrush.Break,..Strip(2047,200)])&&  // ↳ Mit Trenner umfasst der Entwurf genau 4.096 Einträge.
            !FieldBrush.ValidContours([..limit,FieldBrush.Break,..Strip(2048,200)])&&!FieldBrush.ValidContours(Strip(2049,0)),  // ↳ Prüft die Grenze je Vorlage und je Insel getrennt.
            "Punktgrenzen der Beetzeichnung");  // ↳ Zulässige gerade Teilstücke gelten nicht als Selbstschnitt.
        Cell[][] invalid=[[],small,[..half,half[0]],[..half,FieldBrush.Break,..other],[..half,FieldBrush.Break],  // ↳ Ungültige Mindestgröße, doppelte Ecken, geteilte Meter und leere Kontur.
            [FieldBrush.Break,..half],[..half,FieldBrush.Break,FieldBrush.Break,..triangle],  // ↳ Trenner müssen zwischen zwei vollständigen Inseln liegen.
            [new(0,0),new(200,0),new(0,150),new(170,150)],  // ↳ Die Schlusskante kreuzt eine andere trotz nicht verschwindender Flächensumme.
            [new(0,0),new(200,0),new(100,0),new(100,100),new(0,100)],  // ↳ Eine überlappende Kehrtwende ist kein einfacher Rand.
            [new(-3601,0),new(0,0),new(0,100)],[new(int.MaxValue,0),new(0,0),new(0,100)]];  // ↳ Unzulässige Koordinaten vor der Flächenrechnung erkennen.
        foreach(var bad in invalid)Check(!FieldBrush.ValidContours(bad)&&!v.PrepareBeds(bad,PlotStyle.InkBed).Ok,"defekten Umriss angenommen");  // ↳ Vorlagen und Aufträge folgen denselben Regeln.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau und Sperren ohne Nebenwirkungen");  // ↳ Weder Geld noch Aufträge oder Speicher haben sich geändert.
        Cell[] wide=[new(-137,-82),new(63,-82),new(63,43),new(-137,43)];  // ↳ Der Schnitt bei null trennt 137 cm von 63 cm Breite.
        var parts=new BedOutline(PlotStyle.InkBed,wide).Divide(1,false,2);  // ↳ Prüft die Mischkultur am exakten ursprünglichen Umriss.
        Check(parts is [{Area:1.7125},{Area:.7875}],"Teilflächen aus den Zentimeterkanten");  // ↳ Das Rechteck bleibt zusammen 2,50 m² groß.
        Check(v.PrepareBeds(triangle,PlotStyle.InkBed).Ok&&!v.PrepareBeds(triangle,PlotStyle.InkBed).Ok,"freie Kontur nur einmal geplant");  // ↳ Prüft eine zweite Bestellung vor Abschluss.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Lädt die gespeicherte Arbeit vor dem ersten Spatenstich.
        Check(v.Player.Jobs.Single().Form?.Points.SequenceEqual(triangle)==true,"Zentimeterecken im Auftrag");  // ↳ Die Punktfolge bleibt unverändert.
        v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);  // ↳ Führt den Auftrag aus und vergleicht den fertigen Spielstand.
        var bed=v.At(outline.Anchor)!;  // ↳ Verwendet den tatsächlich belegten Meter des Dreiecks.
        Check(bed is {Area:1.08125,Form.Style:PlotStyle.InkBed}&&v.Order("sow",bed.At,"radish").Ok,"Aussaat auf freiem Umriss");  // ↳ Eine kleine Fläche benötigt eine ganze Portion.
        v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);  // ↳ Prüft die Pflanzen nach der Aussaat und einem erneuten Laden.
        var tile=v.F.Find(bed.Id)!;  // ↳ Ermittelt die Erdpflanzen über die gespeicherte Beetkennung.
        Check(tile.Crop=="radish"&&v.F.Seeds["radish"]==3&&Bloom.Planting.For(tile).Plants==4&&  // ↳ Fünf berührte Meter dürfen nicht die Aussaatmenge bestimmen.
            v.By(bed.Id)!.Form!.Roots(4).All(p=>outline.Contains(p.X,p.Y)),"vier Wurzeln im tatsächlichen Dreieck");  // ↳ Keine Pflanze liegt in der ausgesparten Ecke.
        Console.WriteLine("OK BEETKONTUR KERN · 1,08125 m², Grenzlinie, Inseln, Schnitt, Teilflächen, Laden und vier Radieschen");  // ↳ Meldet die vollständig geprüfte Bediengrundlage.
    }  // ↳ Ende der Probe zur freien Beetzeichnung.
    static void FineBeds(){  // ↳ Prüft die Zehntelmetermaske vom ersten Strich bis zu den gesäten Pflanzen.
        var v=Valley.Create(263);  // ↳ Beginnt mit einer freien Hofmitte und dem üblichen Saatvorrat.
        Check(FieldBrush.FineScale==10&&FieldBrush.FineLimit==4096,"Maßstab und Pixelgrenze");  // ↳ Zehn Schritte ergeben einen Meter.
        Check(FieldBrush.Metre(new(-1,-10))==new Cell(-1,-1)&&FieldBrush.Metre(new(-11,9))==new Cell(-2,0),  // ↳ Westlich und nördlich der Nullachse muss abgerundet werden.
            "negative Zehntelmeter im richtigen Bodenmeter");  // ↳ Prüft auch die genaue Metergrenze.
        Check(FieldBrush.FineInside(new(-360,359))&&!FieldBrush.FineInside(new(-361,359))&&  // ↳ Der negative Kartenrand gehört noch zur Karte.
            !FieldBrush.FineInside(new(0,360))&&FieldBrush.FineDisc(new(-360,359),1).Count()==3,"Rand der feinen Spur");  // ↳ Der Eckstempel darf nur drei Pixel setzen.
        var diagonal=FieldBrush.FineSweep(new(-42,-1),new(-38,3)).ToArray();  // ↳ Zeichnet außerhalb des Zahlenbereichs der groben Zellkoordinaten.
        Check(diagonal.Length==9&&diagonal.Reverse().SequenceEqual(FieldBrush.FineSweep(new(-38,3),new(-42,-1)))&&  // ↳ Hin- und Rückweg treffen dieselben Pixel.
            diagonal.Zip(diagonal.Skip(1)).All(p=>Math.Abs(p.First.X-p.Second.X)+Math.Abs(p.First.Z-p.Second.Z)==1),"zusammenhängende Diagonale");  // ↳ Eckkontakte allein verbinden keine Inseln.
        Cell[] half=Enumerable.Range(0,50).Select(i=>new Cell(-10+i%10,-8+i/10)).ToArray();  // ↳ Ein Meter Breite und fünfzig Zentimeter Tiefe im selben Bodenmeter.
        Cell[] near=half.Select(p=>p.Offset(0,6)).ToArray();  // ↳ Lässt eine Zeile frei, teilt aber noch den Bodenmeter.
        Cell[] far=half.Select(p=>p.Offset(20,0)).ToArray();  // ↳ Die zweite Insel steht mit Abstand auf eigenem Boden.
        Cell[] full=Enumerable.Range(0,4096).Select(i=>new Cell(i%64-32,i/64-32)).ToArray();  // ↳ Eine zusammenhängende Fläche an der erlaubten Obergrenze.
        var before=ValleyStore.Encode(v);  // ↳ Dient als vollständiger Vergleich nach Vorschauen und Ablehnungen.
        Check(v.InspectFinePaint(full) is {Hint:"",Area:40.96,Ready.Count:1},"4.096 Pixel an der Obergrenze");  // ↳ Die Fläche folgt der Pixelzahl und nicht den angeschnittenen Bodenmetern.
        Check(v.InspectFinePaint(near).Hint==""&&v.InspectFinePaint([..half,..far]) is {Hint:"",Area:1,Ready.Count:2},  // ↳ Beide Testinseln sind einzeln groß genug und getrennt nutzbar.
            "zwei unabhängige Halbquadratmeter");  // ↳ Die Kollision hat keine zu kleine Fläche als Ursache.
        Cell[][] invalid=[[],half[..49],[..half,..far[..49]],[..half,..near],[..half,half[0]],  // ↳ Prüft leere und zu kleine Inseln, geteilte Bodenmeter und doppelte Pixel.
            [..half,new(-361,0)],[..full,new(32,0)]];  // ↳ Prüft Kartenrand und eine zusammenhängende Fläche mit genau einem Pixel zu viel.
        foreach(var bad in invalid)Check(v.InspectFinePaint(bad).Hint!=""&&!v.PrepareBeds(bad,PlotStyle.FinePaint).Ok,"ungültige Pixelspur angenommen");  // ↳ Auch die gültige Hälfte eines gesperrten Auftrags bleibt unangetastet.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau und Ablehnungen ohne Teilbuchung");  // ↳ Prüft die gesamte Welt einschließlich Auftragsliste und Vorräten.
        var plan=v.InspectFinePaint(half);  // ↳ Prüft den ersten zulässigen Flächenwert vor der Buchung.
        Check(plan.Hint==""&&plan.Area==.5&&plan.Ready.SequenceEqual([new Cell(-1,-1)])&&  // ↳ Der genaue halbe Quadratmeter belegt nur einen Bodenmeter.
            plan.Painted is [var shape]&&shape.Contains(-.5f,-.5f)&&!shape.Contains(-.5f,-.1f),"feine Kontur im Bodenmeter");  // ↳ Ein Klick auf die unbemalte Hälfte liegt außerhalb des Beets.
        Check(v.PrepareBeds(half,PlotStyle.FinePaint).Ok&&!v.PrepareBeds(half,PlotStyle.FinePaint).Ok,"doppelte Bodenbelegung abweisen");  // ↳ Ein zweiter identischer Auftrag wäre eine Doppelbuchung.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Lädt den offenen Beetauftrag mit den ursprünglichen Pixeln.
        Check(v.Player.Jobs.Single().Form is {Style:PlotStyle.FinePaint,Area:.5} form&&form.Points.ToHashSet().SetEquals(half),"gespeicherte feine Spur");  // ↳ Prüft alle Koordinaten unabhängig von der Reihenfolge.
        v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);  // ↳ Bearbeitet das Beet und lädt die fertige Kontur erneut.
        var bed=v.At(new(-1,-1))!;  // ↳ Sucht das Beet in der Welt und nicht an der Pixeladresse.
        Check(!v.Busy&&v.F.Tiles.Count==1&&bed is {Area:.5,Form.Style:PlotStyle.FinePaint},"genau ein halber Quadratmeter angelegt");  // ↳ Der Auftrag darf sich beim Laden nicht vervielfachen.
        int seeds=v.F.Seeds["radish"];  // ↳ Ermittelt den Saatvorrat vor der Reservierung.
        Check(v.Order("sow",bed.At,"radish").Ok&&v.FreeSeed("radish")==seeds-1,"eine Portion reserviert");  // ↳ Auch für die Mindestfläche wird eine ganze Portion reserviert.
        v=FarmFixtures.CheckedReload(v,Check);v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);  // ↳ Lädt die Reservierung und nach der Aussaat die tatsächliche Abbuchung.
        var tile=v.F.Find(bed.Id)!;  // ↳ Verwendet die gespeicherte Identität der ersten Insel.
        Check(!v.Busy&&tile.Crop=="radish"&&v.F.Seeds["radish"]==seeds-1&&Bloom.Planting.For(tile).Plants==2,  // ↳ Für 0,50 m² ergeben sich zwei Pflanzen aus einer Saatportion.
            "flächenbezogene Aussaat nach dem Laden");  // ↳ Der volle Bodenmeter würde vier Pflanzen ergeben.
        Console.WriteLine("OK FEINPINSEL · 10 cm, 50 bis 4.096 Pixel, getrennte Inseln, Bodenbelegung, Laden und zwei Radieschen");  // ↳ Meldet nur die vollständig bestandene Probe.
    }  // ↳ Ende der Probe zur feinen Beetspur.
    static void TurnInkBed(){  // ↳ Prüft eine selbst gesetzte S-Kontur am Meterrand über den gewöhnlichen Bauplan.
        void Around(params Cell[] points){  // ↳ Derselbe Bezugspunkt muss bei jeder Vierteldrehung erhalten bleiben.
            var before=new Blueprint("bed",points,(int)PlotStyle.InkBed);var current=before;  // ↳ Keine fertigen Formen im Spiel hinterlegen.
            Check(before.Valid,"Kontur für Drehprobe");  // ↳ Nur zulässige Ausgangsformen untersuchen.
            for(int step=1;step<=4;step++){  // ↳ Einzeldrehungen jeweils mit der gesamten Drehung seit dem Start vergleichen.
                var direct=before.MoveTo(before.Anchor,step);current=current.MoveTo(current.Anchor,1)??throw new InvalidOperationException("Kontur kann nicht gedreht werden.");  // ↳ Die Bedienung nutzt den neu abgeleiteten Anker.
                Check(direct!=null&&current.Anchor==before.Anchor&&current.Points.SequenceEqual(direct.Points),"Anker und Umriss bei Vierteldrehung "+step);  // ↳ Keine Verschiebung um einen Bodenmeter zulassen.
            }  // ↳ Die letzte Fassung muss wieder exakt am Start liegen.
            Check(current.Points.SequenceEqual(points)&&current.Direction==before.Direction&&current.Across==before.Across,"Vollständige Drehung am selben Ort");  // ↳ Auch getrennte Umrisse und ihre Trennzeichen vergleichen.
        }  // ↳ Die äußeren Kartenränder und die Richtungen auf beiden Seiten der Null getrennt abdecken.
        int edge=Cell.Half*100;  // ↳ Kartenmaße direkt aus der Spielwelt übernehmen.
        foreach(int sign in new[]{-1,1}){  // ↳ Ein ganzes Randfeld lässt sich innerhalb seiner Grenzen drehen.
            int a=sign*edge,b=a-sign*100;  // ↳ Eckpunkt und gegenüberliegende Ecke auf der Karte.
            Around(new(a,a),new(b,a),new(b,b),new(a,b));  // ↳ Am positiven und negativen Kartenrand.
            Around(new(-100,57),new(-100,-17),new(-100+sign*72,-17),new(-100+sign*72,57));  // ↳ Nur eine Achse liegt genau auf einer Kante.
        }  // ↳ Aus der unveränderten Koordinate darf keine falsche Richtung abgeleitet werden.
        Around(new(0,0),new(0,-100),new(-100,-100),new(-100,0),FieldBrush.Break,new(138,92),new(238,92),new(238,192),new(138,192));  // ↳ Getrennte Bereiche behalten Abstand und Reihenfolge.
        var v=Valley.Create(263);decimal cash=v.F.Money;int seeds=v.F.Seeds["radish"];  // ↳ Handarbeit und Aussaat getrennt am Ausgangsbestand messen.
        Cell[] rim=[new(0,0),new(200,0),new(200,40),new(57,40),new(57,90),new(200,90),  // ↳ Rechts oben fehlen 143 mal 50 Zentimeter.
            new(200,240),new(0,240),new(0,190),new(129,190),new(129,140),new(0,140)];  // ↳ Links unten fehlen 129 mal 50 Zentimeter, zusammen bleiben 3,44 Quadratmeter.
        var original=new Blueprint("bed",rim,(int)PlotStyle.InkBed);  // ↳ Der erste Randpunkt liegt genau im Schnitt zweier Meterlinien.
        Check(v.InspectInk(rim) is {Area:3.44,Ready.Count:1}&&v.SavePhase(original).Ok,"Eigenes S vormerken");  // ↳ Vor dem Drehen muss die Zeichnung auf den Hof passen.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Öffnet denselben Entwurf aus dem Speicherstand.
        var start=v.Phase(0)!;var quarter=start.MoveTo(start.Anchor,1)!;  // ↳ Entspricht dem Knopf für eine Vierteldrehung um den aktuellen Anker.
        var moved=quarter.MoveTo(new(3,0),0)!;var tip=moved.Points[0];  // ↳ Anschließend einen anderen Bodenmeter für das gedrehte Beet wählen.
        var expected=rim.Select(p=>new Cell(tip.X-p.Z,tip.Z+p.X)).ToArray();  // ↳ Prüft die gedrehten Kanten unabhängig von der internen Umrechnung der Ankerzelle.
        Check(moved.Direction==1&&moved.Anchor==new Cell(3,0)&&moved.Points.SequenceEqual(expected)&&  // ↳ Kein Spiegeln, Runden oder Verschleifen der beiden Einbuchtungen.
            v.Phase(0)!.Points.SequenceEqual(rim)&&v.SavePhase(moved).Ok,"Original und gedrehte zweite Bauphase");  // ↳ Die erste Zeichnung bleibt erhalten.
        v=FarmFixtures.CheckedReload(v,Check);var saved=v.Phase(1)!;  // ↳ Vor der Bestätigung erneut aus dem zweiten Merkplatz öffnen.
        Check(saved.Points.SequenceEqual(expected)&&saved.Direction==1&&v.InspectInk(saved.Points) is {Area:3.44,Ready.Count:1}&&  // ↳ Der vorgezeichnete Umriss darf die Größe nicht ändern.
            !v.Busy&&v.F.Tiles.Count==0&&v.F.Money==cash,"Gedrehter Entwurf ohne Auftrag oder Kosten");  // ↳ Die Vorschau allein legt kein Beet an.
        Check(v.PrepareBeds(saved.Points,PlotStyle.InkBed,turn:saved.Direction).Ok,"Gedrehtes Beet anlegen");  // ↳ Der Auftrag erhält die bereits gedrehten Zentimeterpunkte.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Ein offener Auftrag darf die Ausrichtung beim Laden nicht erneut anwenden.
        Check(v.Player.Jobs.Single().Form!.Points.SequenceEqual(expected)&&v.F.Money==cash,"Kontur im geladenen Auftrag");  // ↳ Kein zweites Drehen oder Bezahlen.
        v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);var bed=v.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Das fertige Beet muss allein an der verschobenen Stelle liegen.
        Check(bed.Form!.Points.SequenceEqual(expected)&&bed.Area==3.44&&v.F.Money==cash&&v.F.Seeds["radish"]==seeds&&  // ↳ Handarbeit kostet null Euro und verbraucht kein Saatgut.
            v.Order("sow",bed.At,"radish").Ok,"Gedrehte Erde bestellen");  // ↳ Die ausgewählte Form muss auch im Spiel nutzbar sein.
        v.Advance(100);v=FarmFixtures.CheckedReload(v,Check);var tile=v.F.Find(bed.Id)!;  // ↳ Prüft die belegte Fläche nach der Aussaat erneut.
        var shape=v.By(bed.Id)!.Form!;var roots=shape.Roots(14);  // ↳ Auf 3,44 Quadratmetern ergeben vier Radieschen je Quadratmeter gerundet 14 Pflanzen.
        Check(tile.Crop=="radish"&&v.F.Seeds["radish"]==seeds-1&&Bloom.Planting.For(tile).Plants==14&&  // ↳ Das umgebende Rechteck von 4,80 Quadratmetern bräuchte eine zweite Portion.
            shape.Points.SequenceEqual(expected)&&roots.Distinct().Count()==14&&roots.All(p=>shape.Contains(p.X,p.Y)),"Eine Portion und 14 Wurzeln im S");  // ↳ Keine Wurzel darf in einer Aussparung stehen.
        var turn=v.Phase(0)!;  // ↳ Für die Gegenprobe die ursprüngliche ungedrehte Zeichnung erneut öffnen.
        for(int i=0;i<4;i++)turn=turn.MoveTo(turn.Anchor,1)!;  // ↳ Viermal dieselbe Taste ohne einen neuen Zielklick verwenden.
        Check(turn.Direction==0&&turn.Points.SequenceEqual(rim),$"Vier Vierteldrehungen verschieben das S von {rim[0]} nach {turn.Points[0]}");  // ↳ Die genaue Lage muss mit der ursprünglichen Kontur übereinstimmen.
        Console.WriteLine("OK DREHFORM · eigenes S, Vierteldrehung, Versetzen, zwei Bauphasen, Laden, 3,44 m², 0 €, 14 Radieschen und vier Drehungen am Ort");  // ↳ Erscheint erst nach dem vollständigen Rundlauf.
    }  // ↳ Ende der Gegenprobe für die freie Kontur.
    internal static void FreeBeds(){  // ↳ Definiert die Aktion FreeBeds
        SectionSpacing();  // ↳ Prüft den Abstand über beide Achsen eines geteilten Beetes.
        MixedPoints();  // ↳ Prüft die gemeinsame Wahl zweier Arten und ihren getrennten Verlauf.
        PointCuts();  // ↳ Frei gesetzte Wurzeln über mehrere Rückschnitte und Ladevorgänge begleiten.
        SeedSpacingChecks();  // ↳ Vergleicht Abstandsvorschau und tatsächlich gewachsene Wurzeln.
        PointSeeds();  // ↳ Prüft die begrenzte Ernte nach freier Einzelwahl.
        TurnInkBed();  // ↳ Verfolgt den selbst gezeichneten Umriss vom Drehen bis zur Aussaat.
        InkBeds();  // ↳ Prüft freie Konturen im gezielten und im vollständigen Kernlauf.
        FineBeds();  // ↳ Prüft feine Beetspuren auch im gezielten Lauf für Gartenformen.
        Cell[] corners=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];  // ↳ Initialisiert corners mit [new(0,0),new(6,0),new(6,2),new(2,2),new(2…
        foreach(var style in new[]{PlotStyle.Oval,PlotStyle.Triangle,PlotStyle.Polygon}){  // ↳ Verarbeitet jedes style aus new[]{PlotStyle.Oval,PlotStyle.Triangle…
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            Cell[] points=style==PlotStyle.Polygon?corners:[new(0,0),new(5,5)];  // ↳ Initialisiert points mit je nach style==PlotStyle.Polygon entweder corners oder [new(0,0),new(5,5…
            var shape=new BedOutline(style,points);  // ↳ Initialisiert shape mit ein neues Objekt vom Typ BedOutline
            double area=style switch{PlotStyle.Polygon=>20,PlotStyle.Oval=>9*Math.PI,_=>18};  // ↳ Initialisiert area mit den passenden Fall für style
            Check(shape.Problem==""&&Math.Abs(shape.Area-area)<.001&&(style==PlotStyle.Oval?!shape.Contains(.1f,.1f):shape.Cells.Count<36),"Form und Fläche "+style);  // ↳ Prüft shape.Problem==""&&Math.Abs…
            Check(v.SavePhase(new("bed",points,(int)style){Raised=true}).Ok,"Vorlage");  // ↳ Prüft „Vorlage“
            Check(v.PrepareBeds(points,style,raised:true).Ok&&v.Player.Jobs.Count==1,"ein Auftrag "+style);  // ↳ Prüft v.PrepareBeds(points,style…
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            Check(v.Phase(0)?.Style==(int)style&&v.Player.Jobs.Single().Form?.Area==shape.Area,"Auftrag laden");  // ↳ Prüft „Auftrag laden“
            for(int n=0;n<2000&&v.Busy;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange n<2000&&v.Busy
            var site=v.At(shape.Anchor)!;  // ↳ Initialisiert site mit v.At(shape.Anchor)!
            Check(site is {Raised:true}&&v.F.Tiles.Count==1&&site.Cells().SequenceEqual(shape.Cells),"Umriss angelegt");  // ↳ Prüft „Umriss angelegt“
            Check(!v.PrepareBeds(points,style).Ok&&v.ChangeBed(site.Id,false).Ok,"Belegung und Umbau");  // ↳ Prüft „Belegung und Umbau“
            if(style==PlotStyle.Polygon)  // ↳ Prüft „Weg in der Aussparung“, falls style==PlotStyle.Polygon
                Check(v.At(new(4,4))==null&&v.BuildLine("path",[new(4,4)]).Ok,"Weg in der Aussparung");  // ↳ Prüft „Weg in der Aussparung“
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            Check(v.By(site.Id) is {Raised:false,Form:not null} plot&&plot.Area==shape.Area&&  // ↳ Prüft „Freies Beet nach Neustart“
                plot.Cells().All(c=>v.At(c)==plot),"Freies Beet nach Neustart");  // ↳ Ruft plot.Cells().All mit c=>v.At(c)==plot auf
            int use=(int)Math.Ceiling(area/4);  // ↳ Initialisiert use mit (int)Math.Ceiling(area/4)
            Check(!v.Order("sow",site.At,"radish").Ok&&!v.Busy,"Zu wenig Saat "+style);  // ↳ Prüft !v.Order("sow",site.At,"radish")…
            Check(v.Buy("radish",use-v.F.Seeds["radish"]).Ok,"Saat nachkaufen");  // ↳ Prüft „Saat nachkaufen“
            Check(v.Order("sow",site.At,"radish").Ok&&v.FreeSeed("radish")==0,"Aussaat auf Kontur");  // ↳ Prüft „Aussaat auf Kontur“
            v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
            Check(v.Player.Jobs.Single().SeedCost==use,"Reservierte Saatmenge");  // ↳ Prüft „Reservierte Saatmenge“
            for(int n=0;n<2000&&v.Busy;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange n<2000&&v.Busy
            Check(ValleyStore.Decode(ValleyStore.Encode(v)).F.Find(site.Id)!.Crop=="radish"&&v.F.Seeds["radish"]==0,"Saat erhalten");  // ↳ Prüft „Saat erhalten“
            var tile=v.F.Find(site.Id)!;  // ↳ Initialisiert tile mit v.F.Find(site.Id)!
            int plants=Bloom.Planting.For(tile).Plants;  // ↳ Initialisiert plants mit Bloom.Planting.For(tile).Plants
            Check(plants==(int)Math.Round(16*area/4,MidpointRounding.AwayFromZero)&&  // ↳ Prüft „Anzahl und tatsächliche Kontur der Pflanzen“
                shape.Roots(plants).All(p=>shape.Contains(p.X,p.Y)),"Anzahl und tatsächliche Kontur der Pflanzen");  // ↳ Ruft All auf
            Check(v.Order("water",site.At).Ok,"Wasser holen");  // ↳ Prüft „Wasser holen“
            for(int n=0;n<10000&&v.Busy;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange n<10000&&v.Busy
            Check(!v.Busy&&v.Game.Moisture(tile)==100&&v.S.Water.Total==decimal.Ceiling(Bloom.Decimals.From(area)*250)/100,"Wasser je Fläche "+v.S.Water.Total);  // ↳ Prüft !v.Busy&&v.Game.Moisture(tile)=…
            Check(v.Finish().Ok,"Wachstumsnacht");v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft „Wachstumsnacht“
            Check(v.History(v.F.Find(site.Id)!)?.Shoots?.Length==plants*4,"Individuelle Pflanzengesundheit");  // ↳ Prüft „Individuelle Pflanzengesundheit“
            if(style==PlotStyle.Oval){  // ↳ Führt den Zweig aus, wenn style==PlotStyle.Oval
                tile=v.F.Find(site.Id)!;  // ↳ Setzt tile auf v.F.Find(site.Id)!
                tile.Age=tile.Definition.Days;  // ↳ Setzt tile.Age auf tile.Definition.Days
                var ready=v.PlanMorning(new(CareWater.Aus,Harvest:CareHarvest.Alles));  // ↳ Initialisiert ready mit v.PlanMorning(new(CareWater.Aus…
                Check(ready.Harvest==7&&ready.Trips==2&&v.StartMorning(ready).Ok,"7 Einheiten auf zwei Wegen");  // ↳ Prüft „7 Einheiten auf zwei Wegen“
                for(int n=0;n<8000&&v.Busy&&v.InHand<6;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange n<8000&&v.Busy&&v.InHand<6
                Check(v.InHand==6&&tile.RemainingCrop==1,"Voller Handkorb");  // ↳ Prüft „Voller Handkorb“
                v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
                for(int n=0;n<8000&&v.Busy;n++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange n<8000&&v.Busy
                Check(!v.Busy&&v.InHand==0&&v.Stock==7&&v.F.Find(site.Id)!.Crop=="","Zweite Lieferung");  // ↳ Prüft „Zweite Lieferung“
            }  // ↳ Ende von Bedingung style==PlotStyle.Oval
        }  // ↳ Ende von Schleife über new[]{PlotStyle.Oval…
        MixedPlanting();  // ↳ Ruft MixedPlanting auf
        var g=Valley.Create(263);  // ↳ Initialisiert g mit Valley.Create(263)
        var rotated=new Blueprint("bed",[new(0,0),new(2,4)],(int)PlotStyle.Triangle).MoveTo(new(4,0),1)!;  // ↳ Initialisiert rotated mit new Blueprint("bed",[new(0,0),new(2,4)],…
        Check(g.PrepareBeds(rotated.Points,PlotStyle.Triangle,turn:rotated.Direction).Ok,"Quer gedrehtes Dreieck");  // ↳ Prüft „Quer gedrehtes Dreieck“
        var triangle=ValleyStore.Decode(ValleyStore.Encode(g)).Player.Jobs.Single().Form!;  // ↳ Initialisiert triangle mit ValleyStore.Decode(ValleyStore.Encode(g))…
        Check(triangle.Turn==1&&triangle.Rim[0].X==5&&triangle.Rim[0].Y==1.5f&&triangle.Width==5&&triangle.Depth==3,"Spitze nach rechts und Neuladen");  // ↳ Prüft „Spitze nach rechts und Neuladen“
        g.Cancel();  // ↳ Ruft g.Cancel auf
        Check(!g.PrepareBeds([new(0,0),new(3,3),new(3,0),new(0,3)],PlotStyle.Polygon).Ok&&  // ↳ Prüft „Ungültige Konturen“
            !g.PrepareBeds([g.Home.At,g.Home.At],PlotStyle.Oval).Ok&&  // ↳ Ergänzt die Argumente von Check
            !g.PrepareBeds([new(10,10),new(22,22)],PlotStyle.Triangle).Ok&&!g.Busy,"Ungültige Konturen");  // ↳ Ergänzt die Argumente von Check
        Check(g.PrepareBeds([new(0,0),new(0,2),new(6,4)],PlotStyle.Marks).Ok&&g.Player.Jobs.Count==3,"Pinsel ohne Verbindung");  // ↳ Prüft „Pinsel ohne Verbindung“
        Console.WriteLine("OK FREIBEETE · Kreis, Dreieck und konkaves L, je ein Beet, Saat, zwei Erntewege am Kreis, Weg in der Aussparung, Umbau, Bauphase, Speichern, fremdes Land und Kreuzung");  // ↳ Gibt "OK FREIBEETE · Kreis, Dreieck… aus
    }  // ↳ Ende von FreeBeds
    static void PourAcrossMidnight(Valley start,int id){  // ↳ Den zwölf Quadratmeter großen Mischkulturbereich unabhängig von der normalen Morgenrunde gießen.
        static Valley Read(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Aufträge und Wasserstände müssen die Rückkehr aus dem Speicher unverändert überstehen.
        static void Until(Valley v,Func<bool> done){  // ↳ Echte Wege und Kannenwechsel mit begrenzter Wartezeit ausführen.
            for(int i=0;i<6000&&!done();i++)v.Advance(.05/Valley.ClockRate);  // ↳ Jede Spielminute in zwanzig Schritten prüfen.
            Check(done(),"Gießarbeit unvollständig · "+v.Message);  // ↳ Eine steckengebliebene Kanne als Fehler melden.
        }  // ↳ Ende des begrenzten Vorlaufs.
        var night=Read(start);  // ↳ Die erste Kanne auf trockenem Boden vor dem Tageswechsel ausbringen.
        Check(night.Order("water",night.By(id)!.At).Ok,"Auftrag für drei Kannen");  // ↳ Auf dem gesamten Bereich sind dreißig Liter nötig.
        Until(night,()=>night.S.Water.Total>0);  // ↳ Unmittelbar nach der ersten Gabe unterbrechen.
        night=Read(night);  // ↳ Den noch unveränderten Stand des Vortags prüfen.
        Check(night.S.Water.Total==12&&night.F.Find(id)!.Soil.ExactMoisture==40&&night.Player.Jobs[^1].PourLeft==18,"Gießrest vor der Nacht");  // ↳ Die erste Kanne deckt vierzig Prozent Bodenfeuchte.
        night.F.Minutes=1439.95;night.Advance(.05/Valley.ClockRate);  // ↳ Der letzte Zeitschritt des Tages läuft mit offenem Folgeweg.
        var morning=Read(night);  // ↳ Nach dem tatsächlichen Nachtverbrauch muss sich der Hof speichern und laden lassen.
        var water=morning.S.Water;  // ↳ Die Auffüllung des Brunnens gehört zum neuen Tag.
        decimal supply=water.Well+water.Can;  // ↳ Aus dem Brunnen entnommenes Restwasser bleibt in der Kanne.
        var bed=morning.F.Find(id)!;  // ↳ Bodenfeuchte am Morgen als Ausgangspunkt für die beiden Folgegaben verwenden.
        decimal goal=Irrigation.After(bed,18);  // ↳ Allein die verbliebenen achtzehn Liter stehen noch zur Verfügung.
        Check(morning.F.Day==start.F.Day+1&&goal<100&&morning.Player.Jobs[^1] is {PourLeft:18} rest&&rest.PourGoal==goal,"Trockener Morgen ohne altes Füllziel");  // ↳ Die Nacht hat dem Beet Feuchte entzogen.
        Until(morning,()=>!morning.Busy);Until(night,()=>!night.Busy);  // ↳ Beide Fortsetzungen mit denselben Zeitschritten ausführen.
        Check(water.Daily==18&&water.Total==30&&water.Well+water.Can==supply-18&&bed.Soil.ExactMoisture==goal,"Wasserbilanz nach der Nacht");  // ↳ Kein Wasser nachbuchen und keinen nächtlichen Verlust kostenlos ausgleichen.
        Check(ValleyStore.Encode(night).SequenceEqual(ValleyStore.Encode(morning)),"Identische Fortsetzung der Gießfolge");  // ↳ Der Kontrolllauf ohne Laden muss denselben Hof ergeben.

        var shift=Read(start);shift.F.Money=100;  // ↳ Tomke beginnt eine bezahlte Arbeitsschicht ohne automatische Beeteinteilung.
        Check(shift.Engage("tomke",Contract.Aushilfe).Ok&&shift.SetDuties("tomke",0,false).Ok&&shift.BookShift("tomke",shift.F.Day,300,240).Ok,"Gießschicht");  // ↳ Für die Übergabe muss Tomke verfügbar sein.
        Until(shift,()=>shift.Crew.Single().OnDuty);  // ↳ Dienstbeginn samt Lohnbuchung abwarten.
        foreach(decimal litres in new[]{11m,12m,12.01m}){  // ↳ Eine exakte Kanne und die benachbarten Mengen unterscheiden.
            var v=Read(shift);  // ↳ Jeder Versuch beginnt mit demselben freien Beet.
            Check(v.ConfirmPour(v.ConsultBed(id,litres)!).Ok,"Dosierte Gabe aus dem Pflanzenrat");  // ↳ Auch die größere Menge ist für die Hofperson zulässig.
            var original=ValleyStore.Encode(v);  // ↳ Eine abgewiesene Übergabe darf am eigenen Auftrag nichts ändern.
            if(litres>v.S.Water.LitresPerCan){  // ↳ Für die zweite Kanne bleibt die Hofperson zuständig.
                Check(!v.HandOver("tomke").Ok&&original.SequenceEqual(ValleyStore.Encode(v)),"Keine unvollständige Übergabe");  // ↳ Weder Menge noch Füllweg verlieren.
                Until(v,()=>v.S.Water.Total>0);  // ↳ Auch den Rest von einem Hundertstelliter nicht doppelt vergeben.
                original=ValleyStore.Encode(v);  // ↳ Den teilweise ausgeführten Auftrag separat sichern.
                Check(v.Player.Jobs[^1].PourLeft==.01m&&!v.HandOver("tomke").Ok&&original.SequenceEqual(ValleyStore.Encode(v)),"Angefangene Kanne bleibt bei dir");  // ↳ Der bereits ausgeführte erste Teil bindet auch die Restgabe.
                v=Read(v);Until(v,()=>!v.Busy);  // ↳ Den letzten Hundertstelliter im eigenen Auftrag ausbringen.
            }else{  // ↳ Die vollständige Einmalgabe darf den Besitzer wechseln.
                Check(v.HandOver("tomke").Ok&&v.CanHolder?.Key=="tomke"&&!v.Busy,"Kanne an Tomke");  // ↳ Ausschließlich Tomke darf den Auftrag ausführen.
                var wrong=Read(v);var queue=wrong.Employee("tomke")!.Body.Jobs;  // ↳ Eine veränderte Kopie darf den echten Auftrag nicht beeinflussen.
                queue[^1]=queue[^1] with{DoseLitres=12.01m};  // ↳ Die größere Menge wäre auf der Fläche möglich, passt aber nicht in eine Personalkanne.
                Check(!wrong.ValidStaff(),"Mehrere Kannen im Personalstand");  // ↳ Auch im gespeicherten Personalplan gilt die Kapazitätsgrenze.
                v=Read(v);Until(v,()=>v.CanHolder==null);  // ↳ Den Auftrag nach dem Laden ausführen und die Kanne wieder freigeben.
            }  // ↳ Ende der Übergabeprobe.
            Check(v.S.Water.Total==litres&&v.S.Water.Well+v.S.Water.Can==shift.S.Water.Well-v.S.Water.Daily,"Genau eine dosierte Gabe");  // ↳ Sowohl Verbrauch als auch Vorrat aus der tatsächlichen Wassermenge berechnen.
            Read(v);  // ↳ Auch den abgeschlossenen Auftrag auf Ladbarkeit prüfen.
        }  // ↳ Ende der drei Dosierungen.
        var large=Valley.Create(263);large.F.Seeds["radish"]=8;  // ↳ Auf 32 m² erhöht eine Kanne die Feuchte nur um fünfzehn Prozentpunkte.
        Check(large.PrepareBeds([new(0,0),new(8,0),new(8,4),new(0,4)],PlotStyle.Polygon).Ok,"Großes Beet");  // ↳ Einen zusammenhängenden Bereich auf der freien Wiese anlegen.
        Until(large,()=>!large.Busy);  // ↳ Erst auf der fertigen Fläche säen.
        var plot=large.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Die tatsächliche Beetnummer für den Pflanzenrat verwenden.
        Check(large.Order("sow",plot.At,"radish").Ok,"Großes Beet aussäen");  // ↳ Dieselbe Kultur wie im geteilten Beet säen.
        Until(large,()=>!large.Busy);  // ↳ Die Wurzelzone ist vor dem ersten Guss trocken.
        Check(large.ConfirmPour(large.ConsultBed(plot.Id,12.01m)!).Ok,"Kleinster Kannenrest");  // ↳ Ein Hundertstelliter erfordert einen zweiten Weg.
        Until(large,()=>large.S.Water.Total>0);  // ↳ Erst nach der ersten Kanne den Tag beenden.
        large.F.Minutes=1439.95;large.Advance(.05/Valley.ClockRate);  // ↳ Der nächtliche Verbrauch trocknet das Beet vollständig aus.
        large=Read(large);  // ↳ Der winzige Rest erhöht die messbare Feuchte der großen Fläche noch nicht.
        Check(large.Player.Jobs[^1] is {PourLeft:.01m,PourGoal:0},"Rest unterhalb der Feuchteauflösung");  // ↳ Trotz offenem Auftrag ist null das einzige fachlich passende Ziel.
        Until(large,()=>!large.Busy);  // ↳ Die Hofperson beendet den Auftrag mit einem zweiten Kannenweg.
        Check(large.S.Water.Daily==.01m&&large.S.Water.Total==12.01m&&large.F.Find(plot.Id)!.Soil.ExactMoisture==0,"Kein Feuchtegewinn durch Aufrunden");  // ↳ Wasser verbrauchen, den Bodenwert aber nicht künstlich anheben.
        Console.WriteLine($"OK GIESSREST · 12 m², vor Mitternacht 12 l, danach 18 l, Boden {goal} %, identisch mit und ohne Laden, Tomke übernimmt 11 und 12 l, 12,01 l und Rest bleiben bei dir");  // ↳ Die gemessene Endfeuchte neben den übergebenen Mengen ausgeben.
    }  // ↳ Ende der Gießprobe.

    static void MixedPlanting(){  // ↳ Definiert die Aktion MixedPlanting
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        void Do(Bloom.Result r){  // ↳ Definiert die lokale Funktion Do
            Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
            for(int i=0;i<8000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<8000&&v.Busy
            Check(!v.Busy,"Auftrag abgeschlossen");  // ↳ Prüft „Auftrag abgeschlossen“
        }  // ↳ Ende von Do
        Do(v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon,raised:true));  // ↳ Ruft Do auf
        var b=v.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Initialisiert b mit den eindeutigen Treffer aus v.S.Sites
        Do(v.SetMark(b,-1,"Hausgarten",0x508946,MarkShape.Quadrat,null));  // ↳ Markiert die gesamte gezeichnete Fläche vor der ersten Teilung.
        Do(v.SplitBed(b.Id,false,3));  // ↳ Ruft Do auf
        var right=v.At(new(3,0))!;  // ↳ Initialisiert right mit v.At(new(3,0))!
        var left=v.At(new(0,0))!;  // ↳ Initialisiert left mit v.At(new(0,0))!
        Check(left.Area==12&&right.Area==4&&right.BedNumber==left.Id&&right.Id!=left.Id,"Zwei Teile");  // ↳ Prüft „Zwei Teile“
        Check(v.MarkOf(left.Id)?.Name=="Hausgarten"&&v.MarkOf(right.Id)==null,"Beetname verbleibt bei der ursprünglichen Nummer");  // ↳ Der neue Abschnitt bekommt einen eigenen Namen erst auf Wunsch.
        Do(v.SetMark(right,-1,"Kräuter",0x562973,MarkShape.Kreis,null));  // ↳ Unterscheidet beide Teile im anschließenden Anbau.
        Check(v.PlanSeed("radish",0,2).Required==4&&v.PlanSeed("radish",1,2).Required==8,"Saatbedarf über beide Bereiche");  // ↳ Prüft „Saatbedarf über beide Bereiche“
        Do(v.Order("sow",left.At,"radish"));Do(v.Buy("chive"));Do(v.Order("sow",right.At,"chive"));  // ↳ Ruft Do auf
        Check(!v.JoinBed(right.Id).Ok&&!v.SplitBed(left.Id,false,1).Ok&&!v.Dismantle(right.Id).Ok,"Schutz vor Verlust");  // ↳ Prüft „Schutz vor Verlust“
        Check(v.MarkOf(right.Id)?.Name=="Kräuter"&&v.S.Marks?.Count==2,"Abgewiesener Umbau erhält beide Kennzeichen");  // ↳ Eine Sperre darf den Teilnamen nicht löschen.
        Do(v.ChangeBed(right.Id,false));  // ↳ Ruft Do auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        var t=v.F.Find(left.Id)!;  // ↳ Initialisiert t mit v.F.Find(left.Id)!
        Check(v.By(left.Id)?.Raised==false&&v.By(right.Id)?.Raised==false&&v.F.Find(right.Id)?.Crop=="chive","Rahmen und Kulturen");  // ↳ Prüft „Rahmen und Kulturen“
        PourAcrossMidnight(v,left.Id);  // ↳ Diesen Bereich vor der normalen Morgenrunde auch mit Tageswechsel und Übergabe prüfen.
        var morning=v.PlanMorning(new(CareWater.Auffüllen),[left.Id]);  // ↳ Initialisiert morning mit v.PlanMorning(new(CareWater.Auffüllen),…
        Check(morning.Block==""&&morning.Water==30&&morning.Refill==3,"Drei Kannen in Morgenrunde "+morning.Block);  // ↳ Prüft morning.Block==""&&morning.Water…
        Check(v.StartMorning(morning).Ok,"Runde starten");  // ↳ Prüft „Runde starten“
        for(int i=0;i<8000&&v.Busy&&v.S.Water.Total==0;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<8000&&v.Busy&&v.S.Water.Total==0
        Check(v.S.Water.Total==12&&v.Busy,"Erste Kanne");  // ↳ Prüft „Erste Kanne“
        v=ValleyStore.Decode(ValleyStore.Encode(v));t=v.F.Find(left.Id)!;  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Do(Bloom.Result.Yes(""));  // ↳ Ruft Do mit Bloom.Result.Yes("") auf
        Check(v.S.Water.Total==30&&v.Game.Moisture(t)==100&&v.Game.Moisture(v.F.Find(right.Id)!)==0,"Wasser getrennt");  // ↳ Prüft „Wasser getrennt“
        t.Age=t.Definition.Days;int units=v.Game.HarvestUnits(t);  // ↳ Setzt t.Age auf t.Definition.Days
        Check(units==3*t.Definition.Yield,"Dreifacher Ertrag");  // ↳ Prüft „Dreifacher Ertrag“
        var harvest=v.PlanMorning(new(CareWater.Aus,Harvest:CareHarvest.Alles),[left.Id]);  // ↳ Initialisiert harvest mit v.PlanMorning(new(CareWater.Aus…
        Check(harvest.Harvest==units&&harvest.Trips==1&&harvest.Block=="","Erntevorschau und Wege "+harvest.Block);  // ↳ Prüft harvest.Harvest==units&&harvest…
        Check(v.Order("harvest",left.At).Ok,"Ernte");  // ↳ Prüft „Ernte“
        for(int i=0;i<8000&&v.Busy&&v.Stock==0;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<8000&&v.Busy&&v.Stock==0
        Check(v.Stock>0&&v.Stock<units&&t.RemainingCrop+v.Stock==units,"Erste Ladung");  // ↳ Prüft „Erste Ladung“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Do(Bloom.Result.Yes(""));  // ↳ Ruft Do mit Bloom.Result.Yes("") auf
        Check(v.Stock==units&&v.F.Find(left.Id)!.Crop==""&&v.F.Find(right.Id)!.Crop=="chive","Kein Verlust, keine Doppelernte");  // ↳ Prüft „Kein Verlust, keine Doppelernte“
        Do(v.Order("uproot",right.At));Do(v.JoinBed(right.Id));  // ↳ Ruft Do auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.F.Tiles.Count==1&&v.By(b.Id)!.Area==16&&v.F.Find(b.Id)!.Soil.ExactMoisture==75,"Wieder vereint");  // ↳ Prüft „Wieder vereint“
        Check(v.MarkOf(b.Id)?.Name=="Hausgarten"&&v.MarkOf(right.Id)==null&&v.S.Marks?.Count==1,"Kennzeichen nach dem Vereinen");  // ↳ Das erneute Laden erhält nur das tatsächlich vorhandene Beet.
        Console.WriteLine("OK BEETKENNZEICHEN · 16 m² geteilt, zwei Namen bei belegten Teilen, Ernte und Zusammenlegen mit dem ursprünglichen Namen");  // ↳ Verbindet die Namensprobe mit echter Aussaat und Ernte.
        var c=Valley.Create(263);  // ↳ Initialisiert c mit Valley.Create(263)
        Check(c.PrepareBeds([new(0,0),new(1,1)],PlotStyle.Rectangle).Ok,"Altes Raster");  // ↳ Prüft „Altes Raster“
        while(c.Busy)c.Advance(.1);  // ↳ Wiederholt den Block, solange c.Busy
        Check(c.SplitBed(c.At(new(0,0))!.Id,true,1).Ok&&c.F.Tiles.All(p=>p.SquareMetres==2),"Standardbeet halbieren");  // ↳ Prüft „Standardbeet halbieren“
        Console.WriteLine("OK MISCHKULTUR · 12 und 4 m², zwei Kulturen, 30 l nur links, drei Kannen, Teilladung geladen, Umbau, Zusammenführen und Standardbeet");  // ↳ Gibt "OK MISCHKULTUR · 12 und 4 m²,… aus
    }  // ↳ Ende von MixedPlanting
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        FreeBeds();  // ↳ Ruft FreeBeds auf
        Cell a=new(-6,-4),b=new(6,4);  // ↳ Legt a, b vom Typ Cell an
        for(int w=1;w<=3;w++){  // ↳ Wiederholt den Schritt, solange w<=3
            var straight=Shapes.Trail([a,new(6,-4)],w);  // ↳ Initialisiert straight mit Shapes.Trail([a,new(6,-4)],w)
            Check(straight.Count==w*(12+w)&&straight.Distinct().Count()==straight.Count,"Breite und Mehrfachberechnung");  // ↳ Prüft „Breite und Mehrfachberechnung“
        }  // ↳ Ende von Zählschleife
        var curve=Shapes.Bend(a,new(-4,7),b);  // ↳ Initialisiert curve mit Shapes.Bend(a,new(-4,7),b)
        Check(curve.First()==a&&curve.Last()==b&&curve.Any(c=>c.Z>2&&c.X<=0),"Kurvenverlauf");  // ↳ Prüft „Kurvenverlauf“
        Check(Shapes.Trail(curve).ToHashSet().SetEquals(Shapes.Trail(curve.AsEnumerable().Reverse().ToArray())),"Gegenrichtung");  // ↳ Prüft „Gegenrichtung“
        for(int i=1;i<curve.Count;i++)  // ↳ Wiederholt den Schritt, solange i<curve.Count
            Check(Math.Abs(curve[i-1].Z-curve[i].Z)<=1&&Math.Abs(curve[i-1].X-curve[i].X)<=1,"Lücke");  // ↳ Prüft „Lücke“
        Check(Shapes.Trail([a,b,a]).Count==13,"doppelt gezeichnet");  // ↳ Prüft „doppelt gezeichnet“
        Check(Shapes.Trail([new(35,0)],3).Any(p=>!p.Inside),"Rand nicht still kürzen");  // ↳ Prüft „Rand nicht still kürzen“
        Check(Shapes.Trail([new(int.MaxValue,int.MinValue),a]).Count==0,"ungültige Position");  // ↳ Prüft „ungültige Position“

        Cell[] corners=[new(0,0),new(6,0),new(6,2),new(2,2),new(2,6),new(0,6)];  // ↳ Initialisiert corners mit [new(0,0),new(6,0),new(6,2),new(2,2),new(2…
        var plan=Shapes.Beds(corners,PlotStyle.Outline);  // ↳ Initialisiert plan mit Shapes.Beds(corners,PlotStyle.Outline)
        Check(plan.Count==12&&plan.Contains(new(0,4))&&!plan.Contains(new(4,4)),"konkaves L");  // ↳ Prüft „konkaves L“
        Check(plan.SequenceEqual(Shapes.Beds(corners.Reverse().ToArray(),PlotStyle.Outline)),"Richtung der Kontur");  // ↳ Prüft „Richtung der Kontur“
        Check(Shapes.Beds([new(-3,-3)],PlotStyle.Rectangle).Single()==new Cell(-4,-4),"negativ gerastert");  // ↳ Prüft „negativ gerastert“
        Check(Shapes.Beds([new(-3,-3)],PlotStyle.Rectangle,false).Single()==new Cell(-3,-3),"frei gesetzt");  // ↳ Prüft „frei gesetzt“
        Check(Shapes.Beds([new(-2,0),new(2,0),new(2,4)],PlotStyle.Stroke).Count==5,"Pinselstrich");  // ↳ Prüft „Pinselstrich“
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var original=ValleyStore.Encode(v);  // ↳ Initialisiert original mit ValleyStore.Encode(v)
        Check(!v.PrepareBeds([v.Home.At],PlotStyle.Rectangle).Ok&&  // ↳ Prüft „Schutz von Bau und Land“
            !v.PrepareBeds([new(14,14)],PlotStyle.Stroke).Ok&&  // ↳ Ergänzt die Argumente von Check
            !v.PrepareBeds([v.Home.Door],PlotStyle.Stroke,false).Ok,"Schutz von Bau und Land");  // ↳ Ergänzt die Argumente von Check
        Check(original.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Welt");  // ↳ Prüft „Vorschau verändert Welt“
        Check(v.PrepareBeds(corners,PlotStyle.Outline).Ok&&v.Player.Jobs.Count==12,"alle gültigen Aufträge");  // ↳ Prüft „alle gültigen Aufträge“
        Check(!v.PrepareBeds(corners,PlotStyle.Outline).Ok,"zweiter Auftrag");  // ↳ Prüft „zweiter Auftrag“
        v.Advance(.35);  // ↳ Rückt die Simulation um .35 vor
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        for(int n=0;n<1000&&v.Busy;n++)v.Advance(.2);  // ↳ Wiederholt den Schritt, solange n<1000&&v.Busy
        Check(!v.Busy&&v.F.Tiles.Count==12&&plan.All(p=>v.At(p)?.Kind=="bed")&&v.At(new(4,4))==null,"Form nach Laden");  // ↳ Prüft „Form nach Laden“
        var free=v.InspectBeds([new(-5,5),new(-4,5),new(14,5)]);  // ↳ Initialisiert free mit v.InspectBeds([new(-5,5),new(-4,5),new(14…
        Check(free.Area==4&&free.Skipped.Count==2,"Zusammenstoß und Grenze");  // ↳ Prüft „Zusammenstoß und Grenze“
        Check(v.PrepareBeds([new(-5,5)],PlotStyle.Stroke,false).Ok,"ungerade Meterposition");  // ↳ Prüft „ungerade Meterposition“
        v.Cancel();  // ↳ Ruft v.Cancel auf
        Check(v.At(new(-5,5))==null&&ValleyStore.Decode(ValleyStore.Encode(v)).F.Tiles.Count==12,"Stopp");  // ↳ Prüft „Stopp“
        Console.WriteLine("OK Beetplanung · Umriss, Pinsel, Meterpositionen, freie Lücke, Kollision, 12 Aufträge, Neustart und Abbruch");  // ↳ Gibt "OK Beetplanung · Umriss, Pinsel… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ShapeTests
