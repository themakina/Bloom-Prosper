using Tal;  // ↳ Prüft die Gestaltung direkt gegen die Hofregeln.

static class ChairFinishTests{  // ↳ Trennt die Möbelprobe von den Hauswänden.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Stuhlfarbe · "+detail);}  // ↳ Meldet die genaue verletzte Zusage.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Nutzt den üblichen Speicherweg.
    static void Reject(Valley source,Site forged){  // ↳ Prüft die Daten auch außerhalb der Bedienoberfläche.
        var v=Reload(source);v.S.Sites[v.S.Sites.FindIndex(x=>x.Id==forged.Id)]=forged;  // ↳ Tauscht genau ein Objekt in der Kopie.
        try{SnapshotRules.Validate(v.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Eine ungültige Zuordnung darf nicht geladen werden.
        Check(false,"Ungültige Stuhlfarben angenommen");  // ↳ Markiert fehlende Ladeprüfungen.
    }  // ↳ Beendet die Negativprobe.
    static void ParasolFinish(){  // ↳ Prüft die neuen Teilaufträge unabhängig von der Anzeige und von der bisherigen Stuhlprobe.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Startet ohne besondere Oberflächen oder Freigaben.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Schirme");  // ↳ Die Nachbarterrasse bleibt unverändert.
        Site Table()=>v.By(id)!;  // ↳ Liest nach jedem Laden und Bezahlen die tatsächliche Instanz.
        const int shade=ChairFinish.Parasol,blue=0x346daa;  // ↳ Verwendet dieselbe Mischung wie die Bedienprobe.
        const ChairPart cloth=ChairPart.Stoff,pole=ChairPart.Mast;  // ↳ Der Schirm hat genau zwei färbbare Teile.
        ChairOffer Quote(ChairPart part,int rgb)=>v.QuoteChair(Table(),shade,part,rgb);  // ↳ Die Vorschau richtet sich an den vorhandenen Tisch.
        var cash=v.F.Money;int stock=v.Stock;  // ↳ Geld und Vorrat sind vor dem ersten Auftrag bekannt.
        int original=(id%3) switch{0=>0x32786f,1=>0xa45639,_=>0x4e647e};  // ↳ Prüft die bis zum Ausbau verwendete Farbfolge am tatsächlichen Objekt.
        Check(!Quote(cloth,original).Ready&&!Quote(pole,0x805438).Ready&&Reload(v).By(id)!.Chairs==null,"Unbehandelter Schirm ohne Zukauf");  // ↳ Die ursprüngliche Einrichtung verlangt keine Zahlung.
        Check(!v.QuoteChair(Table(),1,cloth,blue).Ready&&!Quote(ChairPart.Gestell,blue).Ready&&!v.QuoteChair(v.Home,shade,pole,blue).Ready,"Teil und Objekt müssen passen");  // ↳ Falsche Kombinationen dürfen keine Fläche erhalten.
        var fabric=Quote(cloth,blue);var stale=Quote(pole,0);  // ↳ Beide Angebote gehen vom unbehandelten Schirm aus.
        Check(fabric is {Ready:true,Area:2.80m,Ml:350,Price:3.78m}&&fabric.Preview==new ChairFinish{Cloth=blue},"Fünf Stoffbahnen mit Volant");  // ↳ Prüft Material und Arbeitsanteil vor jeder Buchung.
        Check(!v.ApplyChair(fabric with{Area=1}).Ok&&!v.ApplyChair(fabric with{Ml=340}).Ok&&!v.ApplyChair(fabric with{Price=3.77m}).Ok&&Table().Chairs==null&&v.F.Money==cash,"Geänderte Stoffabrechnung");  // ↳ Jede manipulierte Größe wird einzeln abgewiesen.
        v.F.Money=3.77m;Check(!v.ApplyChair(fabric).Ok&&v.F.Money==3.77m,"Ein Cent fehlt");v.F.Money=cash;  // ↳ Prüft die aktuelle Kasse nach der Vorschau.
        var pause=Reload(v);pause.S.Body=pause.S.Body with{Fatigue=40};  // ↳ Ermöglicht einen echten Pausenauftrag am Tisch.
        Check(pause.Pause(id).Ok&&!pause.ApplyChair(fabric).Ok&&Reload(pause).By(id)!.Chairs==null&&pause.F.Money==cash,"Keine Farbe während der Sitzpause");  // ↳ Auch ein passendes Angebot wartet auf den freien Platz.
        Check(v.ApplyChair(fabric).Ok&&!v.ApplyChair(fabric).Ok&&!v.ApplyChair(stale).Ok&&!Quote(cloth,blue).Ready,"Ein Stoffauftrag, keine alte Mastfreigabe");  // ↳ Die zweite Oberfläche braucht eine neue Vorschau.
        v=Reload(v);Check(Table().Chairs==fabric.Preview&&v.F.Money==cash-3.78m,"Nur die Stoffbahnen bezahlt");  // ↳ Auch ein Schirm ohne Stuhlanstrich wird gespeichert.
        var mast=Quote(pole,0);  // ↳ Schwarz ist ein zulässiger Grundton.
        Check(mast is {Ready:true,Area:.32m,Ml:40,Price:.43m}&&v.ApplyChair(mast).Ok,"Holzschaft mit 40 ml Lasur");  // ↳ Der Preis enthält keine zweite Stoffzahlung.
        var both=new ChairFinish{Cloth=blue,Pole=0};  // ↳ Die Stühle behalten die bisherigen Grundtöne.
        v=Reload(v);Check(Table().Chairs==both&&v.By(id+1)!.Chairs==null&&v.Stock==stock&&v.F.Money==cash-4.21m,"Eine Terrasse ohne Lagerabgang");  // ↳ Die Nachbarinstanz und der gesamte Vorrat bleiben erhalten.
        Reject(v,Table() with{Chairs=both with{Cloth=original}});Reject(v,Table() with{Chairs=both with{Pole=0x805438}});  // ↳ Rückkehr zur Ausgangsfarbe entfernt das jeweilige Zusatzfeld.
        Reject(v,Table() with{Chairs=both with{Cloth=-1}});Reject(v,Table() with{Chairs=both with{Pole=0x1000000}});  // ↳ Unzulässige RGB-Werte dürfen nicht geladen werden.
        Reject(v,v.Home with{Chairs=both});Check(!v.BuildSite(Table() with{Chairs=fabric.Preview},id).Ok,"Kein kostenloser Schirm durch Bauplan");  // ↳ Eine fremde Art und ein gefälschter Umbau scheitern.
        var restore=Quote(cloth,original);  // ↳ Diese Vorschau gehört nur zur bisherigen Ausrichtung.
        Check(v.BuildSite(Table() with{At=new(5,-3),Dir=0,Skew=22},id).Ok&&!v.ApplyChair(restore).Ok&&Reload(v).By(id)!.Chairs==both,"Bezahlter Schirm nach Drehung");  // ↳ Ein versetzter Tisch behält die Farben und verwirft veraltete Angebote.
        Check(v.ApplyChair(Quote(cloth,original)).Ok&&Reload(v).By(id)!.Chairs==new ChairFinish{Pole=0},"Nur Stoff zurückgesetzt");  // ↳ Der schwarze Mast bleibt unabhängig.
        Check(v.ApplyChair(Quote(pole,0x805438)).Ok&&Reload(v).By(id)!.Chairs==null&&v.F.Money==cash-8.42m,"Original ohne Zusatzfelder");  // ↳ Jeder Rückauftrag kostet einmal den jeweiligen Preis.
        Check(v.ApplyChair(Quote(cloth,blue)).Ok&&v.Dismantle(id).Ok&&v.Build("terrace",new(3,-4),1).Ok&&Reload(v).S.Sites.All(t=>t.Chairs==null),"Neuer Tisch mit eigenem Schirm");  // ↳ Der frühere Anstrich wird bei einem Neukauf nicht vererbt.
        Console.WriteLine("OK SCHIRMFARBE · 2,80 m² Stoff für 3,78 €, 0,32 m² Mast für 0,43 €, Einzelauftrag, Pause, Rücknahme zum Original, Laden und Abbau");  // ↳ Kennzeichnet die vollständige Fachprobe.
    }  // ↳ Ende der Schirmprüfung.
    static void FabricPrices(Valley v,int id){  // ↳ Für jede Kombination aus drei Mustern und vier Prüffarben alle Übergänge nachrechnen.
        const int cream=0xedddba;int original=ChairFinish.OriginalCloth(id);  // ↳ Beide Werkstöne sowie die RGB-Grenzen gehören zur Auswahl.
        int[] colours=[0,0xffffff,original,cream];  // ↳ Auch vertauschte Töne und einfarbige Schirme zulassen.
        ParasolPattern[] patterns=[ParasolPattern.Wechsel,ParasolPattern.Paare,ParasolPattern.Haelften];  // ↳ Der Test legt die Reihenfolge der drei Muster selbst fest.
        var styles=(from pattern in patterns from main in colours from second in colours select new ParasolStyle(pattern,main,second)).ToArray();  // ↳ Jeder der beiden Farbtöne ist frei wählbar.
        static string Mask(ParasolPattern pattern)=>pattern switch{  // ↳ Jede Ziffer steht für die entsprechende Bahn ab Nummer null.
            ParasolPattern.Wechsel=>"1010101010",ParasolPattern.Paare=>"1100110010",ParasolPattern.Haelften=>"1111100000",  // ↳ Auch beim Paarmuster sind genau fünf Bahnen in der Hauptfarbe.
            _=>throw new InvalidOperationException("Unbekanntes Schirmmuster")};  // ↳ Die Referenz hat keinen stillen Rückfall.
        static int Colour(ParasolStyle s,int i)=>Mask(s.Pattern)[i]=='1'?s.Cloth:s.Contrast;  // ↳ Den erwarteten Farbton unabhängig vom Kern und vom Modell bestimmen.
        int count=0;var amounts=new HashSet<int>();  // ↳ Sowohl die Anzahl der Vorschauen als auch die tatsächlich erreichten Bahnzahlen prüfen.
        foreach(var from in styles){  // ↳ Jeder Ausgangszustand entsteht durch eine echte bezahlte Änderung.
            Check(Enumerable.Range(0,10).All(i=>from.Primary(i)==(Mask(from.Pattern)[i]=='1')&&from.Colour(i)==Colour(from,i)),"Bahnfolge "+from.Pattern);  // ↳ Auch bei gleichen Farben die Zuordnung prüfen.
            var table=v.By(id)!;var current=table.ChairColours.Style(id);  // ↳ Als Vergleich zählt der tatsächliche vorherige Anstrich.
            int changed=Enumerable.Range(0,10).Count(i=>Colour(current,i)!=Colour(from,i));  // ↳ Für die bezahlten Übergänge ebenfalls die betroffenen Bahnen zählen.
            decimal bill=decimal.Round(changed*.756m,2,MidpointRounding.AwayFromZero),opening=v.F.Money;  // ↳ Den Betrag vor dem Auftrag unabhängig feststellen.
            var start=v.QuoteParasol(table,from);  // ↳ Aufeinanderfolgende Ausgangszustände haben verschiedene sichtbare Töne.
            Check(v.ApplyChair(start).Ok&&v.F.Money==opening-bill,"Ausgangsmuster auftragen und bezahlen");  // ↳ Kein direkter Eingriff in die Terrassendaten.
            var seat=v.By(id)!;decimal cash=v.F.Money,cost=v.F.Log.Cost;int revision=v.Revision;  // ↳ Keine Vorschau darf eine weitere Änderung bewirken.
            Check(seat.ChairColours.Style(id)==from,"Wirksames Muster auf der Terrasse");  // ↳ Gespeicherte Standardwerte und ausdrücklich gewählte Farben ergeben dieselbe sichtbare Fläche.
            foreach(var to in styles){  // ↳ Nur geänderte Farbtöne auf derselben Bahn zählen als Arbeit.
                int n=Enumerable.Range(0,10).Count(i=>Colour(from,i)!=Colour(to,i));  // ↳ Ein Wechsel von Muster und Farbe kann einander teilweise aufheben.
                var q=v.QuoteParasol(seat,to);  // ↳ Ein Angebot umfasst immer den ganzen gewünschten Schirm.
                decimal price=decimal.Round(n*.756m,2,MidpointRounding.AwayFromZero);  // ↳ 0,56 m² zu 0,85 Euro und 70 ml zu 0,004 Euro je Bahn erst zusammen auf Cent runden.
                Check(q.Style==to&&q.Rgb==to.Cloth&&q.Ready==(n>0)&&q.ChangedPanels==n&&q.Area==n*.56m&&q.Ml==n*70&&q.Price==price,  // ↳ Die Anzeige muss vom Flächenwert bis zur Gesamtsumme übereinstimmen.
                    $"Schirm {from} zu {to} · {n} Bahnen erwartet, {q.ChangedPanels} für {q.Price} Euro angeboten");  // ↳ Bei einer Abweichung die konkrete Farbkombination nennen.
                Check(q.Preview.Style(id)==(n==0?from:to),"Ohne sichtbare Änderung bleibt die Vorschau beim vorhandenen Stoff");  // ↳ Kein verdeckter Musterwechsel durch eine einfarbige Fläche.
                if(n==0)Check(!v.ApplyChair(q).Ok,"Unsichtbare Änderung bezahlt");  // ↳ Auch die Bestätigung darf keine leere Arbeit buchen.
                amounts.Add(n);count++;  // ↳ Jede geprüfte Kombination nur einmal zählen.
            }  // ↳ Ende der Zielauswahl.
            Check(v.By(id)==seat&&v.F.Money==cash&&v.F.Log.Cost==cost&&v.Revision==revision&&v.S.ParasolTemplate==null,"Vorschau ohne Kauf oder Vorlage");  // ↳ Ein neuer Ausgangszustand entsteht nur durch die nächste echte Freigabe.
        }  // ↳ Ende der unabhängigen Bahnvergleiche.
        Check(count==2304&&amounts.SetEquals([0,4,5,6,7,8,10]),"Erreichbare Anzahl geänderter Bahnen");  // ↳ Die Muster ermöglichen Teilflächen und den kompletten Wechsel.
    }  // ↳ Ende der Preisprüfung.
    static void ParasolStyles(){  // ↳ Zwei Terrassen teilen eine gespeicherte Vorlage und behalten getrennte Anstriche.
        var archive=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Der ältere Hof besitzt noch keine Schirmvorlage.
        Check(Reload(archive).S.ParasolTemplate==null,"Keine nachträgliche Vorlage im Althof");  // ↳ Das Laden ergänzt keine unbestellte Gestaltung.
        var v=Valley.Create(263);v.F.Money=1000;int id=v.F.Next;  // ↳ Genug Spielgeld für alle Ausgangsmuster der separaten Preisprobe bereitstellen.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei unabhängige Terrassen");  // ↳ Dieselben Plätze wie bei der bisherigen Einzelfarbe.
        Site First()=>v.By(id)!;Site Other()=>v.By(id+1)!;  // ↳ Beide Instanzen nach jedem Laden frisch ermitteln.
        FabricPrices(Reload(v),id);  // ↳ Die vielen Preisvergleiche lassen den eigentlichen Vorlagenhof unberührt.
        var original=new ParasolStyle(ParasolPattern.Wechsel,ChairFinish.OriginalCloth(id),0xedddba);  // ↳ Das bisherige Aussehen braucht keine neuen Felder.
        Check(First().ChairColours.Style(id)==original&&ParasolStyle.DefaultContrast==original.Contrast,"Ursprüngliche Schirmbahnen");  // ↳ Alte, bisher ungefärbte Schirme behalten auch ihren hellen Ton.
        var style=new ParasolStyle(ParasolPattern.Paare,0x346daa,0xf1a11f);  // ↳ Beide Farbtöne unterscheiden sich von sämtlichen Werksfarben.
        var q=v.QuoteParasol(First(),style);var before=ValleyStore.Encode(v);  // ↳ Auf beiden Tischen wären alle zehn Bahnen umzufärben.
        Check(q is {Ready:true,ChangedPanels:10,Price:7.56m,Area:5.60m,Ml:700},"Zwei neue Stofffarben");  // ↳ Auch bei zehn Bahnen zählt nur eine Rundung.
        Check(!v.ApplyChair(q with{Price=7.55m}).Ok&&!v.ApplyChair(q with{Ml=690}).Ok&&!v.ApplyChair(q with{Area=5.04m}).Ok&&  // ↳ Weder Preis noch Mengen können nach der Vorschau gesenkt werden.
            !v.ApplyChair(q with{Style=original}).Ok&&!v.ApplyChair(q with{Rgb=0}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Geänderte Schirmfreigabe ohne Wirkung");  // ↳ Ein abweichender Farbauftrag benötigt eine eigene Vorschau.
        v.F.Money=7.55m;var shortOffer=v.QuoteParasol(First(),style);  // ↳ Es fehlt genau ein Cent.
        Check(!shortOffer.Ready&&!v.ApplyChair(q).Ok&&v.SaveParasolTemplate(shortOffer).Ok,"Fehlbetrag sperrt nur die Färbung");  // ↳ Auch ohne Geld ist die persönliche Vorlage verfügbar.
        var saved=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Die Vorlage ist eine Einstellung und kein offener Kauf.
        Check(v.SaveParasolTemplate(shortOffer).Ok&&v.Revision==revision&&saved.SequenceEqual(ValleyStore.Encode(v)),"Gleiche Vorlage ohne zweite Änderung");  // ↳ Ein Doppelklick speichert keine zweite Vorlage.
        v=Reload(v);Check(v.S.ParasolTemplate==style&&v.F.Money==7.55m&&First().Chairs==null&&Other().Chairs==null,"Nur die Vorlage gespeichert");  // ↳ Ein gespeicherter Entwurf färbt auch nach dem Laden keinen Tisch.
        v.F.Money=7.56m;decimal cost=v.F.Log.Cost;  // ↳ Für genau eine Färbung reicht das Geld jetzt aus.
        var copy=v.QuoteParasol(Other(),v.S.ParasolTemplate!);  // ↳ Die andere Terrasse benötigt ihre eigene Freigabe.
        Check(copy.Price==7.56m&&v.ApplyChair(copy).Ok&&!v.ApplyChair(copy).Ok&&v.F.Money==0&&v.F.Log.Cost==cost+7.56m,"Vorlage genau einmal bezahlt");  // ↳ Der Rechnungsbetrag erscheint auch im Tagesbuch.
        v=Reload(v);var painted=Other();  // ↳ Den Zustand vor allen weiteren Änderungen sichern.
        Check(First().Chairs==null&&painted.ChairColours.Style(id+1)==style&&v.S.ParasolTemplate==style,"Ausschließlich das gewählte Ziel gestrichen");  // ↳ Die Vorlage und das Ergebnis bleiben getrennt bestehen.
        var next=v.QuoteParasol(First(),original);  // ↳ Auch den unveränderten Originalschirm als einzige neue Vorlage merken.
        Check(!next.Ready&&v.SaveParasolTemplate(next).Ok&&v.S.ParasolTemplate==original&&v.F.Money==0,"Kostenloser Ersatz der Vorlage");  // ↳ Das Ersetzen der vorigen Auswahl ist kein Anstrich.
        v=Reload(v);Check(Other()==painted&&v.S.ParasolTemplate==original&&v.F.Log.Cost==cost+7.56m,"Vorlagenwechsel ändert keine bezahlte Terrasse");  // ↳ Auch die einmalige Buchung besteht weiter.
        v.F.Money=50;var tone=v.QuoteChair(Other(),ChairFinish.Parasol,ChairPart.Stoff,0);  // ↳ Die bisherige Farbwahl ändert nur die fünf Hauptbahnen.
        Check(tone.Style==(style with{Cloth=0})&&tone.Price==3.78m&&v.ApplyChair(tone).Ok&&Other().ChairColours.Style(id+1)==tone.Style,"Einzelfarbe erhält Muster und Zweitfarbe");  // ↳ Der alte Bedienweg darf die neue Gestaltung nicht verwerfen.
        Check(!v.SaveParasolTemplate(copy).Ok&&v.S.ParasolTemplate==original,"Veraltete Vorlage nicht übernehmen");  // ↳ Die ursprüngliche Freigabe passt nicht mehr zu diesem Tisch.
        var badPattern=style with{Pattern=(ParasolPattern)99};  // ↳ Einen unbekannten Wert auch außerhalb der Auswahl erzwingen.
        foreach(var bad in new[]{badPattern,style with{Rotation=-1},style with{Rotation=10},style with{Cloth=-1},style with{Contrast=0x1000000}}){  // ↳ Eine defekte Vorlage darf weder beim Erwerb noch beim Laden gültig werden.
            var invalid=v.QuoteParasol(First(),bad);  // ↳ Unbekannte Muster und Farben vor dem Anwenden verwerfen.
            Check(!invalid.Ready&&!v.ApplyChair(invalid).Ok&&!v.SaveParasolTemplate(invalid).Ok,"Ungültige Schirmvorlage");  // ↳ Auch der kostenlose Speicherweg muss prüfen.
            var corrupt=Reload(v);corrupt.S.ParasolTemplate=bad;  // ↳ Nur die Hofvorlage auf einer getrennten Kopie verfälschen.
            try{SnapshotRules.Validate(corrupt.S,loading:true);Check(false,"Ungültige Vorlage geladen");}catch(InvalidDataException){}  // ↳ Ungültige Daten müssen den Ladevorgang stoppen.
        }  // ↳ Ende der Vorlagenfehler.
        foreach(var bad in new[]{new ChairFinish{Rotation=10},new ChairFinish{Rotation=-1},new ChairFinish{Pattern=badPattern.Pattern},new ChairFinish{Pattern=ParasolPattern.Wechsel},  // ↳ Werkseinstellungen brauchen keine zusätzlichen Felder.
            new ChairFinish{Contrast=-1},new ChairFinish{Contrast=ParasolStyle.DefaultContrast}})Reject(v,First() with{Chairs=bad});  // ↳ Die zweite Farbe am einzelnen Schirm unterliegt denselben Grenzen.
        Console.WriteLine("OK SCHIRMSTOFF · 2304 Vergleiche mit drei Mustern und vier Farbtönen · zehn Bahnen für 7,56 € · eine Vorlage, zwei Terrassen und Laden");  // ↳ Den Marker erst nach allen Fehlerproben ausgeben.
    }  // ↳ Ende des Anwendungs- und Speichernachweises.
    static void OriginalChairAccess(){  // ↳ Bei diesen Winkeln streift der Weg zum ursprünglichen Platz rechts das Laub der Hortensie.
        foreach(int skew in new[]{10,11})foreach(var pivot in new FinePoint?[]{null,new FinePoint(50,50)}){  // ↳ Dieselbe Mitte mit und ohne ausdrücklichen Versatz prüfen.
            var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Jede Lage beginnt auf einem eigenen Hof.
            var deck=new Site(0,"terrace",new(5,-3),0,0){Skew=skew,Pivot=pivot};  // ↳ Die gedrehte Terrasse bestimmt den Antritt über die Türzelle.
            Check(v.BuildSite(deck).Ok,$"Terrasse bei {skew} Grad und Mitte {pivot}");  // ↳ Beide Stühle stehen zuerst an den ursprünglichen Plätzen.
            Site Seat()=>v.By(id)!;  // ↳ Nach dem Laden immer die aktuelle Terrasse verwenden.
            void Place(int number,ChairPose? pose){  // ↳ Rückstellung und Versetzen durchlaufen dieselbe Vorschau.
                var offer=v.QuoteChairMove(Seat(),number,pose);  // ↳ Tatsächliche Tür und gegenüberliegenden Platz einbeziehen.
                Check(offer.Ready&&v.ApplyChairMove(offer).Ok,$"Stuhl {number} bei {skew} Grad und Mitte {pivot} mit Lage {pose} gesperrt. {offer.Reason}");  // ↳ Auch die erneute Prüfung bei der Freigabe muss gelingen.
                v=Reload(v);  // ↳ Jede Zwischenstellung muss für sich ladbar sein.
            }  // ↳ Die folgende Änderung beginnt mit dem geladenen Platzpaar.
            var left=new ChairPose(-900,100,90);var right=new ChairPose(820,100,-90);  // ↳ Beide neuen Zugänge halten die Pflanzen vollständig frei.
            Place(1,left);  // ↳ Der unveränderte rechte Weg darf das Versetzen links nicht sperren.
            var blocked=v.QuoteChairMove(Seat(),2,new(900,100,-90));  // ↳ Acht Zentimeter weiter rechts würde auch ein neuer Weg das Laub streifen.
            Check(!blocked.Ready&&blocked.Reason.Contains("Kübel")&&!v.ApplyChairMove(blocked).Ok,"Neuer Antritt unter der Hortensie");  // ↳ Die Ausnahme gilt nur für den ursprünglichen Platz.
            Place(2,right);Place(2,null);  // ↳ Den alten Zugang neben dem versetzten linken Stuhl wiederherstellen.
            Check(Seat().Chairs==new ChairFinish{PlaceOne=left},"Linker Nachbar nach Rückstellung rechts");  // ↳ Der linke Sitz bleibt am gewählten Platz.
            Place(2,right);Place(1,null);  // ↳ Die umgekehrte Reihenfolge unabhängig prüfen.
            Check(Seat().Chairs==new ChairFinish{PlaceTwo=right},"Rechter Nachbar nach Rückstellung links");  // ↳ Das Zurückstellen betrifft nur eine Nummer.
            Place(2,null);Check(Seat().Chairs==null,"Beide ursprünglichen Stühle nach Laden");  // ↳ Ohne Änderungen bleibt kein Lageeintrag zurück.
        }  // ↳ Alle vier Fälle verwenden den echten Speicherweg.
    }  // ↳ Der bestehende Nachweis zur Stuhllage umfasst die Engstelle.
    static void ChairPositions(){  // ↳ Prüft Lage und Pausenplatz getrennt von den kostenpflichtigen Anstrichen.
        OriginalChairAccess();  // ↳ Antritt an den ursprünglichen Plätzen bei schräg stehender Terrasse sichern.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Beide Terrassen erhalten ihre gewöhnlichen fortlaufenden Kennungen.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Tische für die Stellprobe");  // ↳ Der zweite Tisch bleibt die unveränderte Gegenprobe.
        Site Seat()=>v.By(id)!;ChairMove Move(int n,ChairPose? p)=>v.QuoteChairMove(Seat(),n,p);  // ↳ Angebote beziehen sich jeweils auf die aktuelle Fassung des Tisches.
        void Position(int n,double x,double z,double angle){  // ↳ Unabhängige Sollwerte in Metern und im Bogenmaß prüfen die Umrechnung.
            var p=Seat().ChairColours.Position(n);  // ↳ Die Angaben sind örtlich zum Tisch, auch nach dem Drehen der Terrasse.
            Check(Math.Abs(p.X-x)<1e-10&&Math.Abs(p.Z-z)<1e-10&&Math.Abs(p.Yaw-angle)<1e-10,$"Stuhl {n} bei {p.X}, {p.Z} und Winkel {p.Yaw}");  // ↳ Das Original darf nicht auf ganze Grad gerundet werden.
        }  // ↳ Ende des Lagevergleichs.
        v=Reload(v);var neighbour=v.By(id+1)!;decimal cash=v.F.Money;int stock=v.Stock;  // ↳ Alte Terrassen ohne gespeicherte Lage verwenden weiterhin ihre Ausgangsplätze.
        Position(1,-.792,.055,1.77);Position(2,.806,-.078,-1.38);  // ↳ Beide ursprünglichen Stühle haben unterschiedliche Drehwinkel.
        Check(v.SetMark(Seat(),1,"Lesestuhl",0x16827a,MarkShape.Raute,null).Ok,"Ersten Stuhl kennzeichnen");var mark=v.MarkOf(id,1);  // ↳ Kennzeichen folgen der Stuhlnummer und nicht der gewählten Sitzpause.
        var left=new ChairPose(-900,100,90);var right=new ChairPose(820,100,-90);  // ↳ Zwei erreichbare Plätze mit freiem Tisch und Durchgang zum rechten Kübel.
        var before=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Vorschau und Fehlversuche dürfen weder Geld noch Möbel oder Kennzeichen ändern.
        Check(!Move(0,left).Ready&&!Move(3,right).Ready&&!Move(1,null).Ready&&!v.QuoteChairMove(v.Home,1,left).Ready&&  // ↳ Weder Schirm noch Wohnhaus oder ein schon unveränderter Stuhl sind Stellziele.
            !v.QuoteChairMove(Seat() with{Owner=2},1,left).Ready,"Nummer, Art, Besitz und unveränderte Lage");  // ↳ Auch eine nachträglich veränderte Objektzuordnung wird verworfen.
        void Block(int n,ChairPose pose,string reason){  // ↳ Derselbe ungültige Wert darf weder per Bedienung noch beim Laden durchrutschen.
            var move=Move(n,pose);Check(!move.Ready&&!string.IsNullOrWhiteSpace(move.Reason)&&!v.ApplyChairMove(move).Ok,reason);  // ↳ Verlangt einen erklärten Sperrgrund vor dem Speichern.
            Reject(v,Seat() with{Chairs=n==1?new ChairFinish{PlaceOne=pose}:new ChairFinish{PlaceTwo=pose}});  // ↳ Prüft auch ohne den vorherigen Angebotsweg am gespeicherten Tisch.
        }  // ↳ Ende der gemeinsamen Kollisionsprobe.
        Block(1,new(-780,0,65),"Linker Stuhl am Tisch");Block(2,new(1250,600,-90),"Rechter Stuhl im Kübel");  // ↳ Beide Lagen liegen im Einstellbereich, verletzen aber die räumliche Trennung.
        Block(1,left with{Turn=116},"Zu weit gedreht");Block(2,right with{Zmm=601},"Außerhalb der Stellfläche");  // ↳ Je ein Schritt außerhalb der zulässigen Zahlenbereiche.
        var one=Move(1,left);var two=Move(2,right);var paint=v.QuoteChair(Seat(),1,ChairPart.Sitzfläche,0);  // ↳ Die drei Vorschauen gelten zunächst für dasselbe unberührte Möbelpaar.
        Check(one.Ready&&two.Ready&&paint.Ready&&one.Preview==new ChairFinish{PlaceOne=left}&&two.Preview==new ChairFinish{PlaceTwo=right},"Getrennte Vorschauen");  // ↳ Ein Entwurf darf den anderen Platz nicht mitnehmen.
        Check(!v.ApplyChairMove(one with{Preview=two.Preview}).Ok&&!v.ApplyChairMove(one with{Pose=null}).Ok&&  // ↳ Ausgetauschte Vorschau und falsche Rückstellung dürfen keine Freigabe erhalten.
            !v.BuildSite(Seat() with{Chairs=one.Preview},id).Ok&&revision==v.Revision&&before.SequenceEqual(ValleyStore.Encode(v)),"Keine versteckte Lageänderung");  // ↳ Auch über einen geänderten Bauplan ist kein Positionswechsel möglich.
        Check(v.ApplyChairMove(one).Ok&&!v.ApplyChairMove(one).Ok&&!v.ApplyChairMove(two).Ok&&!v.ApplyChair(paint).Ok&&  // ↳ Der zweite Klick sowie die veralteten Stell- und Farbangebote bleiben wirkungslos.
            Seat().Chairs==one.Preview&&!Move(1,left).Ready&&v.Revision==revision+1,"Genau eine Lage übernommen");  // ↳ Die erste Freigabe erzeugt nur eine Änderung der Einrichtung.
        var old=Move(2,right);Check(old.Ready&&v.SetPauseChair(Seat(),2).Ok&&!v.ApplyChairMove(old).Ok,"Platzwechsel entwertet das alte Angebot");  // ↳ Die ältere Vorschau darf den neuen Pausenplatz nicht überschreiben.
        Check(v.ApplyChairMove(Move(2,right)).Ok,"Zweiten Stuhl stellen");var pair=new ChairFinish{PlaceOne=left,PlaceTwo=right,SecondChair=true};  // ↳ Beim erneuten Anbieten bleiben erster Stuhl und Platzwahl erhalten.
        var reset=Move(2,null);Check(reset.Ready&&v.BuildSite(Seat() with{At=new(5,-3),Dir=0,Skew=22},id).Ok&&!v.ApplyChairMove(reset).Ok,"Anderer Standort erfordert neue Freigabe");  // ↳ Versetzen und Drehen verändern die örtlichen Abstände nicht.
        v=Reload(v);Position(1,-.9,.1,Math.PI/2);Position(2,.82,.1,-Math.PI/2);  // ↳ Beide Stühle stehen nach dem Laden am gedrehten Tisch.
        Check(Seat().Chairs==pair&&Seat().Degrees==22&&v.MarkOf(id,1)==mark&&v.MarkOf(id,2)==null&&v.By(id+1)==neighbour,"Platzwahl, Kennzeichen und Nachbartisch");  // ↳ Die Auswahl des zweiten Stuhls vertauscht keine Identitäten.
        var occupied=Move(2,null);v.S.Body=v.S.Body with{Fatigue=40};  // ↳ Die Rückstellung war bei freiem Platz noch möglich.
        Check(occupied.Ready&&v.Perform(id,"sit").Ok&&!Move(2,null).Ready&&!v.ApplyChairMove(occupied).Ok,"Sitzplatz ab dem Hinweg gesperrt");  // ↳ Auch ein vorher eingeholtes Angebot darf den Pausenstuhl nicht bewegen.
        for(int i=0;i<4000&&v.Player.Work<3;i++)v.Advance(.05);  // ↳ Erst während der tatsächlichen Pause neu laden.
        v=Reload(v);Check(v.Player.Work>=3&&v.Player.At==Seat().Door&&!Move(2,null).Ready&&v.ApplyChairMove(Move(1,null)).Ok,"Nur der besetzte Stuhl bleibt gesperrt");  // ↳ Den freien Stuhl einzeln zurückstellen.
        Check(Seat().Chairs==(pair with{PlaceOne=null})&&v.Busy&&!Move(2,null).Ready,"Pause trotz freier Nachbarposition");  // ↳ Der laufende Sitzauftrag bleibt am unveränderten zweiten Stuhl.
        v.Cancel();Check(v.ApplyChairMove(Move(2,null)).Ok&&v.SetPauseChair(Seat(),1).Ok,"Abbruch gibt den zweiten Stuhl frei");  // ↳ Die letzte Rückstellung beseitigt auch die abweichende Platzwahl.
        v=Reload(v);Position(1,-.792,.055,1.77);Position(2,.806,-.078,-1.38);  // ↳ Nach Rückstellung gelten wieder die exakten ursprünglichen Winkel.
        Check(Seat().Chairs==null&&mark!=null&&v.MarkOf(id,1)==mark&&v.By(id+1)==neighbour&&v.F.Money==cash&&v.Stock==stock,"Original ohne Zusatzlage, Kosten oder Warenverbrauch");  // ↳ Das Kennzeichen bleibt nach der Rückkehr zum Ausgangsplatz erhalten.
        Console.WriteLine("OK STUHLLAGE · zwei Stühle, Tisch und Kübel, Pausensperre, Kennzeichen, Drehung, Einzelfreigabe und Rückstellung nach Laden");  // ↳ Meldet die geprüften Kernregeln unabhängig von der sichtbaren Sitzhaltung.
    }  // ↳ Ende der Stellprobe.
    static void PauseChair(){  // ↳ Prüft die Platzwahl unabhängig von der Farbenprobe.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Startet ohne Platzvorwahl.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Pausenplätze");  // ↳ Der zweite Tisch bleibt zunächst unverändert.
        Site Seat()=>v.By(id)!;Site Other()=>v.By(id+1)!;  // ↳ Liest beide Terrassen nach dem Laden erneut.
        v=Reload(v);var first=Seat();var money=v.F.Money;  // ↳ Der ursprüngliche Stand hat keinen Stuhleintrag.
        Check(first.Chairs==null&&!v.SetPauseChair(v.Home,2).Ok&&!v.SetPauseChair(first with{Owner=2},2).Ok,"Eigene Terrasse erforderlich");  // ↳ Haus und fremder Tisch scheiden aus.
        Check(!v.SetPauseChair(first,0).Ok&&!v.SetPauseChair(first,3).Ok&&v.SetPauseChair(first,2).Ok&&!v.SetPauseChair(first,1).Ok,"Nummer und veraltete Auswahl");  // ↳ Nur die aktuelle Einrichtung darf geändert werden.
        v=Reload(v);var second=new ChairFinish{SecondChair=true};  // ↳ Keine Farbe ist für den Wechsel nötig.
        Check(Seat().Chairs==second&&Other().Chairs==null&&v.F.Money==money&&v.SetPauseChair(Seat(),1).Ok&&Reload(v).By(id)!.Chairs==null,"Kostenlose Rückkehr zum Original");  // ↳ Entfernt den letzten Zusatzwert.
        Reject(v,v.Home with{Chairs=second});Reject(v,Seat() with{Chairs=new ChairFinish(SeatOne:0){SecondChair=false}});  // ↳ Keine falsche Zuordnung oder mehrdeutige erste Wahl.
        Check(v.SetPauseChair(Seat(),2).Ok&&v.ApplyChair(v.QuoteChair(Seat(),1,ChairPart.Sitzfläche,0)).Ok,"Lasur nach Platzwahl");  // ↳ Der Farbauftrag darf die Wahl nicht aufheben.
        Check(v.BuildSite(Seat() with{At=new(5,-3),Dir=0,Skew=22},id).Ok,"Versetzen mit Platzwahl");  // ↳ Ändert auch die Richtung des zweiten Stuhls.
        v=Reload(v);v.S.Body=v.S.Body with{Fatigue=40};  // ↳ Die Pause beginnt am neuen Standort.
        Check(Seat().Chairs==(second with{SeatOne=0})&&Seat().Degrees==22&&v.Perform(id,"sit").Ok,"Zweiter Platz am gedrehten Tisch");  // ↳ Nutzt die reguläre Aktion.
        Check(!v.SetPauseChair(Seat(),1).Ok&&v.SetPauseChair(Other(),2).Ok,"Nur die vorgemerkte Terrasse ist belegt");  // ↳ Bereits der Hinweg hält den Platz fest.
        for(int i=0;i<4000&&v.Player.Work<3;i++)v.Advance(.05);  // ↳ Wartet auf echte Ankunft mit fortgeschrittener Pause.
        v=Reload(v);Check(v.Player.Work>=3&&v.Player.At==Seat().Door&&Seat().ChairColours.SecondChair==true&&!v.SetPauseChair(Seat(),1).Ok,"Platz nach Laden der Pause gesperrt");  // ↳ Belegung und Wahl gelten auch nach Wiederaufnahme.
        v.Cancel();Check(v.SetPauseChair(Seat(),1).Ok&&Seat().Chairs==new ChairFinish(SeatOne:0)&&Other().Chairs==second&&v.F.Money==money-.73m,"Abbruch gibt nur den Platz frei");  // ↳ Der einzige Geldabgang ist der Anstrich.
        Console.WriteLine("OK PAUSENPLATZ · zwei Terrassen, Wahl, Lasur, Versetzen, Hinweg, Laden in der Pause und Abbruch");  // ↳ Belegt das Zusammenspiel der beiden Einstellungen.
    }  // ↳ Die räumliche Sitzprobe läuft getrennt im Spiel.
    static void Invalid(Valley source,Action<Valley> alter,string reason){  // ↳ Ändert ausschließlich eine gültig geladene Kopie.
        var broken=Reload(source);alter(broken);  // ↳ Setzt die fehlerhafte Belegung erst nach dem regulären Laden ein.
        try{SnapshotRules.Validate(broken.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Die fachliche Ladeprüfung muss den Widerspruch benennen können.
        Check(false,"Ungültige Stuhlwahl angenommen · "+reason);  // ↳ Andere Ausnahmen gelten nicht als passende Ablehnung.
    }  // ↳ Ende der Ladegegenprobe.
    static void PauseHere(){  // ↳ Trennt den einmalig angeklickten Stuhl vom dauerhaft bevorzugten Platz.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Gleicher Hof wie bei der Prüfung der Stuhllage.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Terrassen für Hier sitzen");  // ↳ Dieselbe Stuhlnummer darf am anderen Tisch verfügbar bleiben.
        Site Seat()=>v.By(id)!;Site Other()=>v.By(id+1)!;  // ↳ Nach dem Laden immer die aktuellen Objekte verwenden.
        v.S.Body=v.S.Body with{Fatigue=40};var former=Seat();  // ↳ Ausreichend müde für beide Sitzarten.
        Check(v.SetPauseChair(former,2).Ok,"Zweiten Stuhl dauerhaft wählen");  // ↳ Die folgende Einzelwahl soll diese Einstellung überstimmen.
        decimal cash=v.F.Money,cost=v.F.Log.Cost;var neighbour=Other();  // ↳ Zahlungsstand und fremde Sitzgruppe festhalten.
        void Block(Site site,int number,string reason){  // ↳ Ein gesperrter Klick muss denselben Zustand hinterlassen.
            var data=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Bezieht auch angefangene Aufträge und Körperwerte ein.
            Check(!string.IsNullOrWhiteSpace(v.PauseHereBlock(site,number))&&!v.PauseHere(site,number).Ok&&  // ↳ Vorschau und Befehl müssen die Wahl ablehnen.
                v.Revision==revision&&data.SequenceEqual(ValleyStore.Encode(v)),reason);  // ↳ Weder neuer Auftrag noch versteckte Umbuchung.
        }  // ↳ Ende der Klicksperre.
        Block(v.Home,1,"Haus statt Terrasse");Block(Seat() with{Owner=2},1,"Fremder Tisch");Block(former,1,"Veraltete Terrasse");  // ↳ Art, Besitz und veralteter Auswahlstand.
        Block(Seat(),0,"Schirm");Block(Seat(),3,"Dritter Stuhl");  // ↳ Weder Mast noch erfundene Sitznummer sind Pausenziele.
        var walk=Reload(v);Check(walk.Order("walk",Seat().Door).Ok,"Gehauftrag zur gleichen Terrasse");  // ↳ Ein gültiger Weg ist noch keine Pause.
        Invalid(walk,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Chair=1},"Sitznummer am Gehauftrag");  // ↳ Auch gültige Nummern sind an anderen Aufträgen verboten.
        var before=ValleyStore.Encode(v);var move=v.QuoteChairMove(Seat(),1,new(-900,100,90));  // ↳ Ein zuvor freier Stuhl muss bei der Bestätigung erneut geprüft werden.
        Check(move.Ready&&v.PauseHereBlock(Seat(),1)==null&&v.PauseHereBlock(Seat(),2)==null&&v.OccupiedChair(Seat())==0&&  // ↳ Auch der bevorzugte Stuhl darf direkt gewählt werden.
            before.SequenceEqual(ValleyStore.Encode(v)),"Beide Stühle ohne Reservierung prüfen");  // ↳ Die reine Vorschau hält keinen Sitz frei.
        Check(v.PauseHere(Seat(),1).Ok&&!v.ApplyChairMove(move).Ok,"Ersten Stuhl einmal belegen und altes Stellangebot sperren");  // ↳ Sperrt die reale Wahl bereits vor dem ersten Schritt.
        Block(Seat(),1,"Doppelklick");Block(Other(),2,"Keine zweite Pause");  // ↳ Derselbe Spieler kann keinen weiteren Platz reservieren.
        void Occupied(){  // ↳ Gilt vor dem Losgehen, unterwegs und auf dem Sitz.
            Check(v.Player.Jobs.Single() is {Tool:"sit",Chair:1} job&&job.Id==id&&job.Goal==Seat().Door&&  // ↳ Die einmalige Nummer steht am Auftrag und gehört genau zu dieser Terrasse.
                v.OccupiedChair(Seat())==1&&v.OccupiedChair(Other())==0&&Seat().ChairColours.SecondChair==true&&  // ↳ Der zweite Platz bleibt voreingestellt.
                !v.QuoteChairMove(Seat(),1,new(-900,100,90)).Ready&&v.QuoteChairMove(Seat(),2,new(820,100,-90)).Ready&&  // ↳ Nur der tatsächlich beanspruchte Stuhl ist unbeweglich.
                !v.SetPauseChair(Seat(),1).Ok&&Other()==neighbour&&v.F.Money==cash&&v.F.Log.Cost==cost,"Einzelplatz und Voreinstellung getrennt");  // ↳ Die Pausenwahl und der Nachbartisch bleiben unberührt.
        }  // ↳ Ende der Belegungsprüfung.
        Occupied();v.Advance(.05);v=Reload(v);Occupied();  // ↳ Speichert den laufenden Hinweg mitsamt Sitzwahl.
        Check(v.Player.At!=Seat().Door&&v.Player.Next!=null,"Auf dem Weg zum ersten Stuhl geladen");  // ↳ Ein bereits erreichter Platz wäre keine Wegprobe.
        for(int i=0;i<4000&&v.Player.Work<3;i++)v.Advance(.05);  // ↳ Wartet bis zur tatsächlich begonnenen Pause.
        v=Reload(v);Occupied();Check(v.Player.At==Seat().Door&&v.Player.Work>=3,"Einmaliger Platz mitten in der Pause geladen");  // ↳ Auch die Arbeitszeit des Sitzens bleibt erhalten.
        foreach(int bad in new[]{-1,0,3,int.MaxValue})Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Chair=bad},$"Nummer {bad}");  // ↳ Null als Zahl ist kein alter Auftrag ohne Feld.
        Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{Id=id+1},"Anderer Tisch bei altem Eingang");  // ↳ Keine Umleitung einer laufenden Pause durch Änderung der Kennung.
        var crew=Reload(v);Check(crew.Hire().Ok,"Mira für die Gegenprobe regulär buchen");  // ↳ Ein fehlender Dienst soll den falschen Auftrag nicht verdecken.
        Invalid(crew,w=>{w.Helper.Jobs.Add(w.Player.Jobs[0]);w.Player.Jobs.Clear();w.Player.Work=0;},"Sitzauftrag bei Mira");  // ↳ Dieser Pausenauftrag gehört ausschließlich der Spielfigur.
        var early=Reload(v);early.Cancel();early=Reload(early);  // ↳ Abbruch und reguläres Ende unabhängig vom selben Zwischenstand aus prüfen.
        Check(!early.Busy&&early.OccupiedChair(early.By(id)!)==0&&early.S.Body.Fatigue>=40&&early.F.Money==cash&&  // ↳ Kein Erholungsbonus beim Abbruch.
            early.PauseHere(early.By(id)!,2).Ok&&early.Player.Jobs.Single().Chair==2&&early.OccupiedChair(early.By(id)!)==2,"Direkt auf dem bevorzugten Stuhl sitzen");  // ↳ Eine ausdrücklich angeklickte Zwei bleibt eine echte Einzelwahl.
        for(int i=0;i<4000&&v.Busy;i++)v.Advance(.05);  // ↳ Die erste Pause vollständig ausführen.
        v=Reload(v);Check(!v.Busy&&v.OccupiedChair(Seat())==0&&v.S.Body.Fatigue is >30 and <40&&Seat().ChairColours.SecondChair==true&&  // ↳ Nach der tatsächlichen Erholung ist Platz eins wieder frei.
            Other()==neighbour&&v.F.Money==cash&&v.F.Log.Cost==cost,"Erholung ohne Preis oder Wechsel der Vorgabe");  // ↳ Keine Wirkung auf Geld oder andere Terrassen.
        Check(v.Perform(id,"sit").Ok,"Normale Pause nach einmaliger Wahl");v=Reload(v);  // ↳ Der bestehende Pausenweg benutzt weiterhin die dauerhafte Einstellung.
        Check(v.Player.Jobs.Single().Chair==null&&v.OccupiedChair(Seat())==2,"Auftrag ohne Sitznummer nutzt wieder den zweiten Platz");  // ↳ Ältere Aufträge bleiben ohne zusätzliches Feld lesbar.
        Console.WriteLine("OK HIER SITZEN · Stuhl 1 statt Vorgabe 2, Hinweg und Sitzen nach Laden, Abbruch, Erholung, Sperren und Rückkehr zum bevorzugten Platz ohne Zahlung");  // ↳ Meldet erst die vollständige Folge.
    }  // ↳ Ende der vorübergehenden Stuhlwahl.
    static void GardenChairAccess(){  // ↳ Zwei verschiedene Stühle können sich denselben begehbaren Antritt teilen.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Die zweite Terrasse dient als gültige, aber unbeteiligte Gegenprobe.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Sitzgruppen für den gemeinsamen Antritt");  // ↳ Jeder Tisch besitzt seine eigenen zwei Plätze.
        Site Table()=>v.By(id)!;var north=new Site(0,"chair",new(0,3),0,0){Pivot=new FinePoint(50,50)};  // ↳ Der erste Stuhl blickt nach Süden.
        Check(v.PlaceGardenFurniture(Table(),1,north).Ok&&v.PlaceGardenFurniture(Table(),2,north with{At=new(0,5),Dir=2}).Ok,"Gegenüberliegende Stühle");  // ↳ Der zweite Stuhl blickt genau zum ersten.
        var first=v.FurnitureLocation(Table(),1);var second=v.FurnitureLocation(Table(),2);var door=new Cell(0,4);  // ↳ Die Tür ist für beide identisch und taugt allein nicht als Identitätsmerkmal.
        Check(first.Id!=second.Id&&first.Door==door&&second.Door==door,"Ein Antritt für zwei Standorte");  // ↳ Den Grenzfall schon vor dem ersten Auftrag sicherstellen.
        var swapped=Table() with{Chairs=Table().ChairColours with{GardenOne=second.Id,GardenTwo=first.Id}};  // ↳ Nur die Zuordnung tauschen, alle erreichbaren Zellen bleiben unverändert.
        var idle=Reload(v);idle.S.Sites[idle.S.Sites.FindIndex(b=>b.Id==id)]=swapped;idle=Reload(idle);  // ↳ Ohne vorgemerkte Pause darf der getauschte Stand geladen werden.
        Check(idle.FurnitureLocation(idle.By(id)!,1)==second&&idle.FurnitureLocation(idle.By(id)!,2)==first,"Freie Stühle nach Platztausch");  // ↳ Das Laden erhält beide Standorte.
        Check(idle.Order("walk",door).Ok,"Normaler Gehauftrag zum Antritt");  // ↳ Dieselbe Tür ist auch ohne Pause ein erlaubtes Ziel.
        Invalid(idle,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{GardenSeat=first.Id},"Gartenstuhl am Gehauftrag");  // ↳ Ein fremder Auftrag darf keine Sitzbindung einschleusen.
        v.S.Body=v.S.Body with{Fatigue=40};Check(v.PauseHere(Table(),1).Ok,"Einmalige Wahl des ersten Stuhls");  // ↳ Die Bindung muss schon vor dem ersten Schritt gelten.
        Reject(v,swapped);v=Reload(v);var job=v.Player.Jobs.Single();  // ↳ Bei laufender Pause genügt der gemeinsame Antritt nicht mehr.
        Check(job.Id==id&&job.Goal==door&&job.Chair==1&&job.GardenSeat==first.Id,"Erster Stuhl nach Laden");  // ↳ Tisch, Sitznummer, Zugang und Stellplatz gemeinsam bestätigen.
        foreach(int? bad in new int?[]{null,0,id,second.Id,int.MaxValue})  // ↳ Kein Standort, ungültige Nummer, Tisch, Nachbarstuhl und unbekannter Platz.
            Invalid(v,w=>w.Player.Jobs[0]=job with{GardenSeat=bad},"Falsche Standortkennung");  // ↳ Alle übrigen Auftragsdaten entsprechen dem Original.
        foreach(int bad in new[]{id+1,first.Id,int.MaxValue})  // ↳ Unbeteiligte Terrasse, Stuhl als Tisch und fehlender Tisch.
            Invalid(v,w=>w.Player.Jobs[0]=job with{Id=bad},"Falsche Terrasse trotz richtiger Standortkennung");  // ↳ Eine gültige Möbelkennung ersetzt den Eigentümer nicht.
        v.Cancel();Check(v.SetPauseChair(Table(),2).Ok&&v.Pause(id).Ok,"Reguläre Pause auf dem zweiten Stuhl");  // ↳ Auch die dauerhafte Vorgabe braucht eine eigene Standortbindung.
        v=Reload(v);Check(v.Player.Jobs.Single() is {Chair:null} regular&&regular.GardenSeat==second.Id&&regular.Goal==door,"Vorgabe mit Standortkennung");  // ↳ Die bisherige Vorgabe bleibt als solche erkennbar.
        Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{GardenSeat=first.Id},"Erster statt zweiter Stuhl bei gemeinsamer Tür");  // ↳ Die Bindung gilt unabhängig vom Einstieg.
        v.Cancel();Check(v.PlaceGardenFurniture(Table(),2,null).Ok&&v.Pause(id).Ok,"Vorgabe zurück am Tisch");  // ↳ Nach dem Zurückstellen hat der zweite Platz keine Standortkennung mehr.
        v=Reload(v);Check(v.Player.Jobs.Single().GardenSeat==null,"Tischpause im bisherigen Format");  // ↳ Auch neben einem ausgelagerten Stuhl bleibt die normale Tischpause lesbar.
        Invalid(v,w=>w.Player.Jobs[0]=w.Player.Jobs[0] with{GardenSeat=first.Id},"Fremder Standort an einer Tischpause");  // ↳ Eine Tischpause darf keine fremde Wiesenbelegung erhalten.
        Console.WriteLine("OK STUHLZUGRIFF · gemeinsame Tür, Einzelwahl und Vorgabe, Standortbindung vor und nach dem Laden, freier Tausch ohne Pause");  // ↳ Erst nach allen Gegenproben ausgeben.
    }  // ↳ Ende der Prüfung bei gleichem Zugang.
    static void GardenChair(){  // ↳ Ein gekaufter Stuhl wechselt zwischen Tisch und Wiese und bleibt derselben Terrasse zugeordnet.
        var archive=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Ein echter Althof kennt noch keine externen Stellplätze.
        Check(Reload(archive).S.Sites.All(b=>b.Kind!="chair"&&b.ChairColours.Garden(1)==null&&b.ChairColours.Garden(2)==null),"Althof ohne zusätzliche Stühle");  // ↳ Das Laden darf keine neuen Objekte erfinden.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Derselbe Hof wie bei der getrennten Stuhlgestaltung.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok&&v.F.Money==404,"Zwei Sitzgruppen zu je 48 €");  // ↳ Die vorhandenen Stühle sind bereits bezahlt.
        Site Table()=>v.By(id)!;Site Place(int n)=>v.FurnitureLocation(Table(),n);  // ↳ Nach jeder Änderung und jedem Laden wieder die aktuellen Objekte verwenden.
        Check(v.ApplyChairMove(v.QuoteChairMove(Table(),1,new(-900,100,90))).Ok&&v.SetPauseChair(Table(),2).Ok,"Erster Stuhl verschoben, zweiter bevorzugt");  // ↳ Das Zurückstellen muss die frühere Tischposition beachten.
        Check(v.ApplyChair(v.QuoteChair(Table(),1,ChairPart.Sitzfläche,0)).Ok&&v.SetMark(Table(),1,"Lesestuhl",0x16827a,MarkShape.Raute,null).Ok,"Farbe und Name");  // ↳ Beide Merkmale müssen den Umzug überstehen.
        v=Reload(v);var original=Table();var other=v.By(id+1)!;var mark=v.MarkOf(id,1);  // ↳ Die bisherige Tischgruppe ohne Gartenverweise bleibt gültig.
        int next=v.F.Next,count=v.S.Sites.Count,stock=v.Stock;decimal cash=v.F.Money,cost=v.F.Log.Cost;  // ↳ Geld, Kosten, Bestand und Kennungen unabhängig sichern.
        Check(cash==403.27m&&mark!=null&&Place(1)==original&&Place(2)==original,"Nur die Lasur kostet zusätzlich 73 Cent");  // ↳ Beide Plätze beginnen an derselben Terrasse.
        var first=new Site(0,"chair",new(2,2),0,0){Pivot=new FinePoint(50,50)};  // ↳ Die erste Lage hat einen geraden Einstieg genau einen Meter südlich.
        var second=first with{At=new(6,4),Dir=1,Skew=17,Pivot=new FinePoint(33,66)};  // ↳ Der zweite Entwurf prüft freie Drehung und Zentimeter unabhängig voneinander.
        void Refuse(int n,Site? target,string why){  // ↳ Dieselbe Ablehnung muss in Vorschau und Bestätigung gelten.
            var offer=v.SurveyGardenFurniture(Table(),n,target);  // ↳ Der Spieler braucht den Grund vor der Freigabe.
            Check(!offer.Ok&&!string.IsNullOrWhiteSpace(offer.Message)&&!v.PlaceGardenFurniture(Table(),n,target).Ok,why);  // ↳ Auch ein direkter Aufruf muss das Hindernis beachten.
        }  // ↳ Ende der abgewiesenen Stellversuche.
        void Unchanged(Action action,string detail){  // ↳ Nebenwirkungen einschließlich unbemerkter neuer Kennungen abfangen.
            var before=ValleyStore.Encode(v);int revision=v.Revision;action();  // ↳ Erst die Ausgangslage sichern, dann die versuchten Handlungen ausführen.
            Check(v.Revision==revision&&before.SequenceEqual(ValleyStore.Encode(v)),detail);  // ↳ Sowohl die laufende Ansicht als auch der Spielstand bleiben unverändert.
        }  // ↳ Ende des Vergleichs.
        Unchanged(()=>{  // ↳ Vorschau, Verwerfen und verbotene Zugänge mit identischem Hof prüfen.
            Check(v.SurveyGardenFurniture(Table(),1,first).Ok&&v.SurveyGardenFurniture(Table(),1,second).Ok,"Freie Wiesenplätze");  // ↳ Der erste Entwurf darf die zweite Vorschau nicht blockieren.
            Refuse(1,null,"Schon am Tisch");Refuse(3,first,"Kein dritter Stuhl");Refuse(1,first with{At=Table().At},"Terrassenfläche");  // ↳ Nur tatsächlich vorhandene Möbel auf freiem Boden bewegen.
            Refuse(1,first with{At=Table().Door},"Zugang der Terrasse");Refuse(1,first with{At=new(18,0)},"Fremder Grund");  // ↳ Die erste Sperre betrifft den Gehweg, die zweite das Eigentum.
            Refuse(1,first with{Pivot=null},"Fehlender Mittelpunkt");Refuse(1,first with{Id=id},"Fremde Kennung");  // ↳ Die Standortnummer wird ausschließlich beim Aufstellen vergeben.
            Check(!v.PlaceGardenFurniture(v.Home,1,first).Ok&&!v.PlaceGardenFurniture(Table() with{Owner=1},1,first).Ok,"Nur eigene Terrasse");  // ↳ Der Entwurf braucht eine gültige Quelle.
            Check(!v.Build("chair",first.At).Ok&&!v.BuildSite(first).Ok&&!v.Stake(first).Ok,"Kein gesonderter Kauf oder Eigenbau");  // ↳ Die Spezifikation mit Preis null darf keinen weiteren Stuhl liefern.
        },"Vorschau und Sperren ohne Buchung");  // ↳ Keine Fläche, Nummer oder Ware verbraucht.
        Check(v.PlaceGardenFurniture(Table(),1,first).Ok&&Place(1).Door==new Cell(2,3)&&!v.Map.Free(first.At),"Erster Standort mit eigenem Eingang");  // ↳ Der Körper belegt die Wiese, der Antritt bleibt frei.
        Unchanged(()=>{  // ↳ Alle Gegenversuche laufen vor dem ersten echten Umsetzen.
            Refuse(1,first,"Bereits am Ziel");Refuse(2,first,"Beide Stühle auf derselben Fläche");  // ↳ Weder Wiederholung noch ein zweites Möbel erzeugt einen Doppelplatz.
            Refuse(2,first with{At=Place(1).Door},"Versperrter Antritt");  // ↳ Der zweite Stuhl muss auch den Zugang zum ersten freilassen.
            Check(!v.PlaceGardenFurniture(original,1,second).Ok&&!v.BuildSite(second,next).Ok,"Alte Freigabe und allgemeines Versetzen");  // ↳ Keine Umgehung über den Bauplan.
            Check(!v.Dismantle(id).Ok&&!v.Dismantle(next).Ok&&!v.SetMark(Place(1),-1,"Kopie",0,MarkShape.Raute,null).Ok,"Kein verwaister Stuhl oder zweites Kennzeichen");  // ↳ Stuhl und Terrasse bleiben miteinander verbunden.
        },"Zuordnung trotz Kollision und Abbauversuchen unverändert");  // ↳ Auch die vergebene Nummer bleibt gleich.
        Check(v.PlaceGardenFurniture(Table(),1,second).Ok&&v.Map.Free(first.At),"Alter Wiesenplatz wieder frei");  // ↳ Nach der Bewegung gleich einen zweiten Stuhl dort aufstellen können.
        v=Reload(v);var moved=Place(1);  // ↳ Freie Lage und Bezug auf den gekauften Tisch gemeinsam laden.
        Check(moved==(second with{Id=next,BuiltDay=original.BuiltDay})&&moved.Degrees==107&&Math.Abs(moved.X-6.33)<1e-9&&Math.Abs(moved.Z-4.66)<1e-9,"Drehung und Mittelpunkt nach Laden");  // ↳ Unabhängiger Sollwert für die tatsächlichen Weltkoordinaten.
        Check(v.F.Next==next+1&&v.S.Sites.Count==count+1&&v.FurnitureOwner(next) is {} owner&&owner.Table==Table()&&owner.Number==1,"Ein Standort nach zwei Stellaufträgen");  // ↳ Derselbe Stuhl erhält bei einem weiteren Umzug keine neue Nummer.
        Check(v.MarkOf(id,1)==mark&&!v.QuoteChairMove(Table(),1,null).Ready&&Place(2)==Table(),"Name und Tischplatz bleiben getrennt");  // ↳ Der alte Tischregler darf den Gartenplatz nicht verändern.
        Reject(v,original);Reject(v,other with{Chairs=new ChairFinish{GardenTwo=next}});  // ↳ Ein verwaister Standort und zwei beanspruchende Terrassen müssen beim Laden scheitern.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenTwo=next}});Reject(v,moved with{Pivot=null});  // ↳ Doppelte Nummer am selben Tisch und eine Lage ohne Mittelpunkt ablehnen.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenOne=next+30}});Reject(v,moved with{BuiltDay=original.BuiltDay==0?1:0});  // ↳ Fehlendes Ziel und abweichender Kaufzeitpunkt.
        Check(v.PlaceGardenFurniture(Table(),2,first).Ok&&v.F.Next==next+2&&Place(2).Door==new Cell(2,3),"Zweiter Stuhl auf dem geräumten Platz");  // ↳ Zwei unterschiedliche Zugänge und ein gemeinsamer Tisch.
        v.S.Body=v.S.Body with{Fatigue=40};var weather=v.F.Weather;v.F.Weather="rain";  // ↳ Die Wetterregel gilt auch fern vom Tisch.
        Check(v.ActionsAt(next).Single(a=>a.Key=="sit") is {Ready:false,Reason.Length:>0}&&!v.Perform(next,"sit").Ok&&!v.Busy,"Regen sperrt die Gartenpause");  // ↳ Vorschau und Ausführung müssen beide ablehnen.
        v.F.Weather=weather;v=Reload(v);var door=Place(1).Door;  // ↳ Die folgenden Wege laufen bei regulärem Startwetter.
        Unchanged(()=>Check(v.ActionsAt(next).Single(a=>a.Key=="sit") is {Ready:true,Primary:true,Metres:>0,Minutes:>30,Money:0},"Vorschau mit Hinweg"),"Keine Vormerkung durch die Vorschau");  // ↳ Eine ruhige halbe Stunde kommt zum Gehweg hinzu.
        Check(v.Perform(next,"sit").Ok&&!v.Perform(next,"sit").Ok,"Direkte Wahl genau einmal");  // ↳ Die Karte des ersten Stuhls übersteuert die Vorgabe nur für diese Pause.
        void Occupied(){  // ↳ Vor und nach dem Laden dieselbe Bindung verlangen.
            Check(v.Player.Jobs.Single() is {Tool:"sit",Chair:1} job&&job.Id==id&&job.Goal==door&&v.OccupiedChair(Table())==1,"Weg zum richtigen Gartenstuhl");  // ↳ Eigentümer bleibt der Tisch, Ziel ist der freie Stuhl.
            Refuse(1,null,"Belegten Stuhl zurückholen");Refuse(1,first with{At=new(2,7)},"Belegten Stuhl versetzen");  // ↳ Die Belegung schützt sowohl den Hinweg als auch die Sitzzeit.
            Check(v.SurveyGardenFurniture(Table(),2,null).Ok&&Place(1)==moved&&Table().ChairColours.SecondChair==true,"Freier Nachbar und Vorgabe");  // ↳ Der zweite Stuhl bleibt verfügbar.
        }  // ↳ Ende der Reservierungsprobe.
        Occupied();v.Advance(.05/Valley.ClockRate);v=Reload(v);Occupied();  // ↳ Mitten auf der ersten Kante speichern und dieselbe Pause fortsetzen.
        Check(v.Player.Next!=null&&v.Player.At!=door,"Laufender Hinweg");  // ↳ Die Figur darf beim Laden nicht an den Sitz springen.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenOne=next+1,GardenTwo=next}});  // ↳ Beide Standorte existieren weiterhin, aber die laufende Pause hätte das falsche Ziel.
        for(int i=0;i<4000&&v.Player.Work<3/Valley.ClockRate;i++)v.Advance(.05/Valley.ClockRate);  // ↳ Bis drei Spielminuten in die Pause gehen.
        v=Reload(v);Occupied();Check(v.Player.At==door&&v.Player.Work>=3/Valley.ClockRate,"Im Garten sitzend geladen");  // ↳ Der Fortschritt gehört zum erreichten Stellplatz.
        var cancelled=Reload(v);cancelled.Cancel();cancelled=Reload(cancelled);  // ↳ Den Abbruch am selben Zwischenstand wie den vollständigen Ablauf prüfen.
        Check(!cancelled.Busy&&cancelled.S.Body.Fatigue>=40&&cancelled.PlaceGardenFurniture(cancelled.By(id)!,1,null).Ok,"Abbruch ohne Erholung gibt den Stuhl frei");  // ↳ Erst eine abgeschlossene Pause darf die Müdigkeit senken.
        for(int i=0;i<4000&&v.Busy;i++)v.Advance(.05/Valley.ClockRate);  // ↳ Die ursprüngliche Pause bis zur Rückkehr an den Antritt fortsetzen.
        v=Reload(v);Check(!v.Busy&&v.Player.At==door&&v.S.Body.Fatigue is >30 and <40&&v.OccupiedChair(Table())==0,"Einmalige Erholung am Gartenplatz");  // ↳ Die Figur bleibt nach dem Aufstehen an der richtigen Tür.
        Check(v.Pause(id).Ok&&v.Player.Jobs.Single() is {Chair:null} regular&&regular.Goal==Place(2).Door,"Nächste Pause am bevorzugten Gartenstuhl");  // ↳ Die Einzelwahl hat die Vorgabe nicht überschrieben.
        v.Cancel();Check(v.PlaceGardenFurniture(Table(),1,null).Ok&&v.By(next)==null&&!v.Dismantle(id).Ok,"Erste Rückstellung erhält den zweiten Platz");  // ↳ Ein verbleibender Gartenstuhl verhindert den Abbau.
        Check(v.PlaceGardenFurniture(Table(),2,null).Ok,"Auch den zweiten Stuhl zurückstellen");v=Reload(v);  // ↳ Die frühere Tischgruppe muss vollständig wiederhergestellt sein.
        Check(Table()==original&&v.By(id+1)==other&&v.MarkOf(id,1)==mark&&v.S.Sites.Count==count&&v.S.Sites.All(b=>b.Kind!="chair")&&v.FurnitureOwner(next)==null,"Lage, Lasur, Name und Nachbartisch nach Rückkehr");  // ↳ Ohne zusätzlichen Standorteintrag bleibt nur das gekaufte Möbel erhalten.
        Check(v.Dismantle(id).Ok&&Reload(v).By(id)==null&&v.F.Money==cash&&v.F.Log.Cost==cost&&v.Stock==stock,"Abbau erst nach Rückkehr ohne Erlös oder Warenbewegung");  // ↳ Die ursprüngliche Zahlung ist die einzige Ausgabe für diese Sitzgruppe und ihre Lasur.
        Console.WriteLine("OK GARTENSTUHL · zwei freie Plätze, Drehung, Zugang, Vorschau, Sperren, Laden auf dem Weg und im Sitzen, Abbruch und Rückstellung ohne Zusatzkosten");  // ↳ Erst die abgeschlossene Probe bestätigt den ganzen Ablauf.
    }  // ↳ Ende der freien Stuhlprobe.
    static void WindPressure(){  // ↳ Rechnet vorgegebene Böen am Schirm unabhängig von der Anzeige nach.
        static bool Near(double a,double b)=>Math.Abs(a-b)<.00001;  // ↳ Für Rundung der Gleitkommazahlen genügen zehn Millionstel.
        var still=ParasolLoad.At(0,false);var light=ParasolLoad.At(5,false);var gust=ParasolLoad.At(10,false);  // ↳ Windstille und Verdoppelung der Geschwindigkeit.
        var folded=ParasolLoad.At(10,true);  // ↳ Derselbe Wind trifft eine schmalere Silhouette.
        Check(still is {Force:0,Moment:0,OpenMoment:0,Recommended:false}&&Near(still.Limit,125.568),"Windstille, 40 kg und 32 cm Hebel");  // ↳ Das Standmoment hängt nicht vom Wetter ab.
        Check(Near(gust.Force,53.7138)&&Near(gust.Moment,111.724704)&&Near(light.Force*4,gust.Force)&&Near(light.Moment*4,gust.Moment),"Quadratischer Winddruck");  // ↳ 61,25 Pascal bei zehn Metern pro Sekunde.
        Check(Near(folded.Force,21.56)&&Near(folded.Moment,31.9088)&&Near(folded.OpenMoment,gust.Moment)&&!folded.Recommended,"Faltung ändert Querschnitt und Angriffshöhe");  // ↳ Die offene Vergleichslast bleibt erhalten.
        Check(!ParasolLoad.At(10.60f,false).Recommended&&ParasolLoad.At(10.61f,false).Recommended&&!ParasolLoad.At(10.61f,true).Recommended,"Grenze vor dem Runden prüfen");  // ↳ Beide Windstärken können in der Anzeige gleich aussehen.
        foreach(float value in new[]{-1f,float.NaN,float.PositiveInfinity,float.NegativeInfinity}){  // ↳ Ungültige Messwerte sind keine Windstille.
            try{ParasolLoad.At(value,false);Check(false,"Ungültige Böe angenommen");}catch(ArgumentOutOfRangeException){}  // ↳ Nur die erwartete Ablehnung gilt.
        }  // ↳ Ende der fehlerhaften Eingaben.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Gleiche Bedingungen wie bei der freien Platzierung.
        Check(v.Build("terrace",new(3,-4),1).Ok,"Sonnenschirm für die Windprobe");  // ↳ Das Standmoment wird nicht nochmals als Kauf verbucht.
        Site Table()=>v.By(id)!;var original=Table();decimal paid=v.F.Money;var old=ValleyStore.Encode(v);  // ↳ Auch der unveränderte Standard muss nach dem Öffnen identisch sein.
        var before=v.ParasolWind(original);  // ↳ Eine Abfrage darf weder Wetter noch Zeit fortschreiben.
        Check(!v.FoldParasol(original,false).Ok&&old.SequenceEqual(ValleyStore.Encode(v)),"Wiederholtes Aufspannen ohne Wirkung");  // ↳ Alte Höfe brauchen keinen Kauf und keinen Zusatzstatus.
        Check(v.FoldParasol(original,true).Ok&&Table().ChairColours.Folded,"Schirm am Tisch schließen");  // ↳ Der engere Querschnitt gilt unmittelbar.
        var closed=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Doppelklick und veraltete Freigabe müssen vollständig wirkungslos bleiben.
        Check(!v.FoldParasol(original,false).Ok&&!v.FoldParasol(Table(),true).Ok&&revision==v.Revision&&closed.SequenceEqual(ValleyStore.Encode(v)),"Veraltete oder doppelte Schirmwahl");  // ↳ Die alte Karte darf die Faltung nicht zurücknehmen.
        Check(v.ParasolWind(Table())==ParasolLoad.At(before.Gust,true),"Schirm beeinflusst seine eigene Windmessung am Tisch nicht");  // ↳ Der Wind auf Masthöhe muss unabhängig vom Tuch sein.
        Check(v.FoldParasol(Table(),false).Ok&&old.SequenceEqual(ValleyStore.Encode(v)),"Geöffneter Standard bleibt bytegleich");  // ↳ Das optionale Merkmal verschwindet wieder.
        var spot=new Site(0,"parasol",new(6,4),2,0){Pivot=new FinePoint(27,53),Skew=19};  // ↳ Weiter vom Tisch entfernter Messort.
        Check(v.FoldParasol(Table(),true).Ok&&v.PlaceGardenFurniture(Table(),0,spot).Ok,"Gefalteten Schirm umstellen");  // ↳ Die Faltung ist beim Umsetzen an das eigene Stück gebunden.
        var mast=v.FurnitureLocation(Table(),0);float measured=v.Climate.WindAt(spot.At,v.Airflow,mast.Id,height:Site.CanopyHeight).Gust;  // ↳ Liest den Wind am tatsächlichen Standfuß unabhängig von der Schirmkarte.
        v=Reload(v);var load=v.ParasolWind(Table());  // ↳ Die Last wird aus dem gespeicherten Wetter neu ermittelt.
        Check(Table().ChairColours.Folded&&load==ParasolLoad.At(measured,true)&&v.FoldParasol(Table(),false).Ok,"Böe und Faltung am neuen Standort nach Laden");  // ↳ Beim Öffnen ändert sich nur der Luftangriff.
        Check(v.ParasolWind(Table())==ParasolLoad.At(measured,false)&&v.PlaceGardenFurniture(Table(),0,null).Ok&&Table()==original&&v.F.Money==paid,"Rückkehr ohne Faltkosten");  // ↳ Vergleicht am Ende die gekaufte Tischgruppe.
        Console.WriteLine("OK SCHIRMLAST · 5 und 10 m/s, vierfache Kraft, 10,60 und 10,61 m/s, offener und gefalteter Schirm, lokaler Wind, Laden und Doppelwahl");  // ↳ Nachweis der mechanischen Annahmen im Spiel.
    }  // ↳ Ende der Lastprobe.
    static void GardenParasol(){  // ↳ Unabhängiger Standort des bereits bezahlten Schirms einschließlich seiner Stoffe und seines Masts.
        const int shade=ChairFinish.Parasol;  // ↳ Die Zuordnung bleibt am Tischteil, auch wenn der Schirm auf der Wiese steht.
        var archive=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Ein bestehender Hof ohne neue Standortfelder.
        Check(Reload(archive).S.Sites.All(b=>b.Kind!="parasol"&&b.ChairColours.Garden(shade)==null),"Althof ohne nachträgliche Schirmstandorte");  // ↳ Fehlende Felder müssen weiterhin die ursprüngliche Stellung am Tisch bedeuten.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Zwei getrennte Eigentümer der Schirme im eigenen Garten.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Terrassen für den Schirmwechsel");  // ↳ Der erste Tisch steht quer zum zweiten.
        Site Table()=>v.By(id)!;Site Other()=>v.By(id+1)!;Site Shade()=>v.FurnitureLocation(Table(),shade);  // ↳ Auch nach einem Ladevorgang stets die aktuelle Zuordnung benutzen.
        var fabric=new ParasolStyle(ParasolPattern.Paare,0x346daa,0xf1a11f);  // ↳ Beide Farben weichen auf allen zehn Bahnen vom Original ab.
        Check(v.ApplyChair(v.QuoteParasol(Table(),fabric)).Ok&&v.ApplyChair(v.QuoteChair(Table(),shade,ChairPart.Mast,0)).Ok,"Stoffpaar und Mast bezahlen");  // ↳ Die einzige Zahlung nach dem Terrassenkauf betrifft die Oberflächen.
        Check(v.SetMark(Table(),shade,"Sommerschatten",0x346daa,MarkShape.Raute,null).Ok,"Eigener Schirmname");  // ↳ Das Kennzeichen gehört auch unterwegs zu diesem Schirm.
        v=Reload(v);var original=Table();var neighbour=Other();var mark=v.MarkOf(id,shade);  // ↳ Ausgangsstand eines fertig gestalteten Schirms ohne externen Platz.
        int number=v.F.Next,count=v.S.Sites.Count,stock=v.Stock;decimal cash=v.F.Money,cost=v.F.Log.Cost;  // ↳ Platznummer und Konten vor jeder unverbindlichen Vorschau sichern.
        Check(cash==396.01m&&mark!=null&&Shade()==original&&original.ChairColours.Garden(shade)==null,"Zwei Tische, 7,56 € Stoff und 43 Cent Mast");  // ↳ Kein Aufpreis für die spätere freie Stellung.
        var baseSpot=new Site(0,"parasol",new(0,3),0,0){Pivot=new FinePoint(50,50)};  // ↳ Der quadratische Sockel reicht von X null bis eins.
        var turned=baseSpot with{At=new(6,4),Pivot=new FinePoint(27,53),Dir=2,Skew=19};  // ↳ Unregelmäßige Zentimeter und ein freier Drehwinkel verhindern eine unbemerkte Rasterung.
        void Block(Site table,Site? target,string why){  // ↳ Auch bei einer nachträglichen Sperre muss die Bestätigung vor der Buchung abbrechen.
            var before=ValleyStore.Encode(v);int revision=v.Revision;var plan=v.SurveyGardenFurniture(table,shade,target);  // ↳ Dieselbe Lage nacheinander in Vorschau und Befehl prüfen.
            Check(!plan.Ok&&!string.IsNullOrWhiteSpace(plan.Message)&&!v.PlaceGardenFurniture(table,shade,target).Ok&&  // ↳ Eine Ablehnung muss einen Grund haben.
                revision==v.Revision&&before.SequenceEqual(ValleyStore.Encode(v)),why);  // ↳ Schirm, Kosten und Standortnummer bleiben vollständig unverändert.
        }  // ↳ Ende der blockierten Stellversuche.
        var proposal=ValleyStore.Encode(v);int rev=v.Revision;  // ↳ Der Spieler darf die Vorschau schließen und an anderer Stelle neu beginnen.
        Check(v.SurveyGardenFurniture(Table(),shade,turned).Ok&&v.SurveyGardenFurniture(Table(),shade,baseSpot).Ok&&  // ↳ Zwei freie Entwürfe für einen Schirm.
            !v.Build("parasol",baseSpot.At).Ok&&!v.BuildSite(baseSpot).Ok&&!v.Stake(baseSpot).Ok&&  // ↳ Es gibt weder einen Einzelkauf zum Nullpreis noch einen zusätzlichen Bausatz.
            !v.PlaceGardenFurniture(Table(),1,baseSpot).Ok&&rev==v.Revision&&proposal.SequenceEqual(ValleyStore.Encode(v)),"Keine Buchung oder Umdeutung zum Stuhl");  // ↳ Ein Schirmstandort passt nur zum Schirmteil.
        Block(Table(),baseSpot with{Kind="chair"},"Kein Stuhl als Schirm");Block(Table(),baseSpot with{At=Table().Door},"Zugang der Terrasse");  // ↳ Auch ein Objekt ohne eigenen Eingang muss die übrigen Türen freihalten.
        var walk=Reload(v);Check(walk.Order("walk",baseSpot.At).Ok,"Zum späteren Sockel gehen");walk.Advance(30/Valley.ClockRate);  // ↳ Die Figur erreicht den freien Platz ohne künstliches Versetzen.
        Check(walk.Player.At==baseSpot.At&&!walk.Busy&&!walk.SurveyGardenFurniture(walk.By(id)!,shade,baseSpot).Ok&&  // ↳ Der Grund ist die Person auf der Wiese, kein laufender Auftrag.
            !walk.PlaceGardenFurniture(walk.By(id)!,shade,baseSpot).Ok,"Eigene Figur im Sockelbereich");  // ↳ Auch die Bestätigung darf die Figur nicht einschließen.
        var tall=new[]{new Site(0,"lamp",new(1,3),0,0),new Site(0,"shed",new(1,2),0,0)};  // ↳ Die Grundflächen berühren den Sockel nur am Rand, die hohen Teile ragen unter das Dach.
        foreach(var building in tall){  // ↳ Zuerst das Hindernis errichten und danach den Schirm prüfen.
            var copy=Reload(v);Check(!building.Intersects(baseSpot)&&copy.BuildSite(building).Ok,"Freie Grundfläche für "+building.Kind);  // ↳ Ein falscher Positivbefund durch eine ohnehin ungültige Baufläche wäre wertlos.
            Check(!copy.SurveyGardenFurniture(copy.By(id)!,shade,baseSpot).Ok&&!copy.PlaceGardenFurniture(copy.By(id)!,shade,baseSpot).Ok,"Schirmdach über "+building.Kind);  // ↳ Die Überlappung liegt ausschließlich in der Höhe.
        }  // ↳ Ende der ersten Baureihenfolge.
        Check(v.PlaceGardenFurniture(Table(),shade,baseSpot).Ok,"Schirm auf der Wiese");v=Reload(v);  // ↳ Auf dem unverstellten Hof ist dieselbe Fläche weiterhin zulässig.
        Check(Shade() is {Kind:"parasol",Entrance:false,W:1,D:1}&&Shade().Id==number&&!v.Map.Free(baseSpot.At)&&  // ↳ Der Sockel reserviert Boden ohne eigenen Türweg.
            v.FurnitureOwner(number) is {} owner&&owner.Table==Table()&&owner.Number==shade&&Table().ChairColours.Garden(shade)==number,"Eigener Standort mit eindeutiger Rückbindung");  // ↳ Beide Richtungen der Zuordnung prüfen.
        foreach(var building in tall)Check(!v.CheckSite(building).Ok&&!v.BuildSite(building).Ok,"Nachträglicher Dachkonflikt mit "+building.Kind);  // ↳ Auch die umgekehrte Baureihenfolge sperrt die Kollision.
        Check(!v.Dismantle(id).Ok&&!v.Dismantle(number).Ok&&!v.BuildSite(turned,number).Ok,"Kein getrennter Abbau oder Umweg über Bauen");  // ↳ Zu diesem Zeitpunkt steht ausschließlich der Schirm außerhalb der Terrasse.
        v.S.Body=v.S.Body with{Fatigue=40};  // ↳ Ein Stuhl wäre jetzt tatsächlich benutzbar.
        Check(v.ActionsAt(number).All(a=>a.Key!="sit")&&!v.Perform(number,"sit").Ok&&!v.PauseHere(Table(),shade).Ok&&!v.Busy,"Kein Sitzauftrag am Schirm");  // ↳ Die Kennung null für den Schirm darf nicht die normale Pausenwahl auslösen.
        Reject(v,original);Reject(v,neighbour with{Chairs=new ChairFinish{GardenParasol=number}});  // ↳ Fehlender Tischbezug und Doppelbelegung durch eine weitere Terrasse.
        Reject(v,Shade() with{Pivot=null});Reject(v,Shade() with{Kind="chair"});  // ↳ Derselbe Stellplatz benötigt einen Mittelpunkt und die richtige Objektart.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenParasol=number+20}});  // ↳ Fehlende Standorte dürfen beim Laden nicht auf die Terrasse zurückfallen.
        var near=baseSpot with{At=new(2,3),Pivot=new FinePoint(93,50)};var clear=near with{Pivot=new FinePoint(94,50)};  // ↳ Die beiden Dachradien von je 1,218 m erfordern mindestens 2,436 m.
        Block(Other(),near,"2,43 m zwischen zwei Schirmen");  // ↳ Die Sockel sind bereits getrennt, die Dächer schneiden sich noch.
        Check(v.PlaceGardenFurniture(Other(),shade,clear).Ok,"2,44 m zwischen zwei Schirmen");v=Reload(v);  // ↳ Der nächste erreichbare Zentimeter ist frei.
        Reject(v,v.FurnitureLocation(Other(),shade) with{Pivot=near.Pivot});  // ↳ Eine beim Laden um einen Zentimeter eingeschobene Überlappung abweisen.
        Check(v.PlaceGardenFurniture(Other(),shade,null).Ok&&Other()==neighbour,"Zweiten Schirm allein zurückholen");  // ↳ Der erste bleibt an seinem tatsächlichen Platz.
        var chair=baseSpot with{Kind="chair",At=new(0,4)};  // ↳ Dieser Stuhl steht einen Meter vom Mast entfernt unter dem Schirmrand.
        Check(v.PlaceGardenFurniture(Table(),1,chair).Ok&&v.PauseHere(Table(),1).Ok,"Freier Stuhl direkt am Schirm");  // ↳ Der niedrige Sitz bleibt tatsächlich nutzbar.
        var seatJob=v.Player.Jobs.Single();Check(v.PlaceGardenFurniture(Table(),shade,turned).Ok,"Unbelegten Schirm während des Hinwegs umstellen");  // ↳ Der versetzte Schirm schneidet den Weg zum Stuhl nicht.
        v=Reload(v);Check(v.Player.Jobs.Single()==seatJob&&v.OccupiedChair(Table())==1&&v.Map.Free(baseSpot.At),"Weg und Stuhlbindung bleiben erhalten");  // ↳ Der bisherige Mastplatz steht wieder zur Verfügung.
        v.Cancel();var placed=Shade();var chairId=v.FurnitureLocation(Table(),1).Id;  // ↳ Erst nach Freigabe des Sitzes darf auch der Stuhl verändert werden.
        Check(placed==(turned with{Id=number,BuiltDay=original.BuiltDay})&&placed.Degrees==199&&Math.Abs(placed.X-6.27)<1e-9&&Math.Abs(placed.Z-4.53)<1e-9,"Drehung, Standort und Alter");  // ↳ Ein Umzug erzeugt keinen neuen Schirm.
        Check(Table().ChairColours.Style(id)==fabric&&Table().ChairColours.Pole==0&&v.MarkOf(id,shade)==mark,"Beide Farben, Muster, Mast und Name am neuen Standort");  // ↳ Unabhängig von der Stellung bleibt alles am ursprünglichen Tischteil.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenOne=number,GardenParasol=chairId}});  // ↳ Die Anzahl der Standorte allein reicht zur Prüfung der Besitzverhältnisse nicht.
        Check(v.PlaceGardenFurniture(Table(),1,null).Ok,"Nachbarstuhl zurückstellen");  // ↳ Der Schirm bleibt allein auf der Wiese.
        var beside=baseSpot with{At=new(6,-2),Pivot=new FinePoint(70,14)};  // ↳ Der Sockel passt neben die gedrehte Terrasse, sein Dach überdeckt den ursprünglichen Tischplatz.
        Check(v.PlaceGardenFurniture(Other(),shade,beside).Ok,"Freie Stelle am Tisch ohne Schirm");v=Reload(v);  // ↳ Die Rückkehr des eigenen Schirms würde jetzt mit dem Nachbarschirm kollidieren.
        Block(Table(),null,"Zweiter Schirm über der Rückkehrposition");  // ↳ Der blockierte Schirm bleibt vollständig in der Wiese erhalten.
        Check(v.PlaceGardenFurniture(Other(),shade,null).Ok&&v.PlaceGardenFurniture(Table(),shade,null).Ok,"Erst den Nachbarschirm, dann den eigenen zurückholen");  // ↳ Nach Freigabe des Zielorts funktioniert derselbe Befehl wieder.
        v=Reload(v);Check(Table()==original&&Other()==neighbour&&v.MarkOf(id,shade)==mark&&v.By(number)==null&&v.FurnitureOwner(number)==null&&  // ↳ Wieder exakt zwei vollständige Tischgruppen ohne Überbleibsel.
            v.S.Sites.Count==count&&v.F.Money==cash&&v.F.Log.Cost==cost&&v.Stock==stock,"Rückkehr ohne Verlust, Zusatzkosten oder Erstattung");  // ↳ Der Hof hat weder neue Möbel noch ein zweites Mal bezahlte Stoffe.
        Check(v.Dismantle(id).Ok&&Reload(v).By(id+1)==neighbour&&v.F.Money==cash,"Erst jetzt die eigene Terrasse abbauen");  // ↳ Die andere Terrasse bleibt unabhängig erhalten.
        Console.WriteLine("OK WIESENSCHIRM · zwei Schirme, 2,43 und 2,44 m Abstand, hohe Hindernisse beidseitig, Sitzpause, Rückkehr und Laden ohne Zusatzkosten");  // ↳ Erst nach beiden Baureihenfolgen und der Wiederherstellung ausgeben.
    }  // ↳ Ende der Stellprobe für den Gartenschirm.
    static void PatioClearance(){  // ↳ Ein Kübel beansprucht seinen Platz nur auf der Terrasse.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Die bekannte Vierteldrehung lässt den Zugang von der Seite prüfen.
        Check(v.Build("terrace",new(3,-4),1).Ok,"Gedrehte Terrasse");  // ↳ Die Stelle wird in örtlichen Millimetern festgelegt.
        Site Table()=>v.By(id)!;  // ↳ Nach jedem Umstellen die neue Zuordnung lesen.
        var original=Table();var cash=v.F.Money;int count=v.S.Sites.Count;  // ↳ Ohne Nachkauf zum Ausgangszustand zurückkehren.
        const int pot=ChairFinish.Lilac;var pose=new ChairPose(1190,380,-90);  // ↳ Der Antritt des rechten Stuhls überdeckt den violetten Kübel.
        var blocked=v.QuoteChairMove(Table(),2,pose);  // ↳ Die bestehende Kollisionsprüfung bleibt erhalten.
        Check(!blocked.Ready&&blocked.Reason.Contains("Kübel"),"Echter Kübel im Weg · "+blocked.Reason);  // ↳ Der Tisch oder der Rand ist hier nicht das Hindernis.
        foreach(bool store in new[]{true,false}){  // ↳ Lager und freier Gartenplatz geben den früheren Platz frei.
            var target=new Site(0,"planter",new(2,2),0,0){Pivot=new(37,62),Skew=17};  // ↳ Ein Standort mit Zentimeterlage und freiem Winkel.
            Check((store?v.StoreFurniture(Table(),pot):v.PlaceGardenFurniture(Table(),pot,target)).Ok,"Kübel beiseitestellen");  // ↳ Einzig die Hortensie wechselt den Ort.
            var move=v.QuoteChairMove(Table(),2,pose);  // ↳ Auf dem geräumten Platz erneut planen.
            Check(move.Ready&&v.ApplyChairMove(move).Ok,"Platz nach Entfernen des Kübels · "+move.Reason);  // ↳ Keine unsichtbare Sperre behalten.
            v=Reload(v);var before=ValleyStore.Encode(v);  // ↳ Der Zwischenzustand darf beim Laden nicht verloren gehen.
            Check(Table().ChairColours.PlaceTwo==pose&&!v.SurveyGardenFurniture(Table(),pot,null).Ok&&!v.PlaceGardenFurniture(Table(),pot,null).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Rückweg belegt, nichts überschrieben");  // ↳ Die Rückkehr darf den Zugang nicht erneut versperren.
            if(store)Reject(v,Table() with{Chairs=Table().ChairColours with{Stored=0}});  // ↳ Auch beim Laden kein Kübel auf dem Antritt.
            Check(v.ApplyChairMove(v.QuoteChairMove(Table(),2,null)).Ok&&v.PlaceGardenFurniture(Table(),pot,null).Ok,"Stuhl zurück und freien Platz wieder nutzen");  // ↳ Beide Wege bleiben umkehrbar.
            v=Reload(v);Check(Table()==original&&v.F.Money==cash&&v.S.Sites.Count==count,"Unveränderter Besitz und Geldbetrag nach Rückkehr");  // ↳ Keine zweite Hortensie und keine doppelte Zahlung.
        }  // ↳ Ende der beiden Standortwechsel.
        Console.WriteLine("OK KÜBELABSTAND · freier Antritt nach Einlagern und Gartenplatz, Rückkehr, Ladekontrolle und unveränderte Kasse");  // ↳ Nur gültige und geprüfte Zustände melden.
    }  // ↳ Ende des Abstandsvergleichs.
    static void FurnitureStorage(){  // ↳ Alle sieben Teile einzeln im Lager, am alten Platz und auf der Wiese vergleichen.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Zwei sonst identische Terrassen.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Eigene Möbelgruppen");  // ↳ Die zweite Terrasse bleibt unverändert.
        Site Table()=>v.By(id)!;  // ↳ Nach jedem Laden die aktuelle Instanz verwenden.
        var neighbour=v.By(id+1);int count=v.S.Sites.Count,stock=v.Stock;  // ↳ Stellflächen und normale Vorräte getrennt überprüfen.
        var price=v.QuoteChair(Table(),1,ChairPart.Sitzfläche,0x552c41);  // ↳ Nur die erste Sitzfläche lackieren.
        Check(v.ApplyChair(price).Ok&&v.SetMark(Table(),1,"Gartenruhe",0x552c41,MarkShape.Kreis,null).Ok,"Einzelsitz vorbereiten");  // ↳ Nur dieser Anstrich kostet Geld.
        var cash=v.F.Money;var cost=v.F.Log.Cost;var original=Table();  // ↳ Die Lagerung verändert keinen bezahlten Teil.
        var mark=v.MarkOf(id,1);var stale=v.QuoteChair(original,1,ChairPart.Sitzfläche,0x004400);  // ↳ Ein alter Kostenvoranschlag darf nicht weiterwirken.
        Check(v.FoldParasol(Table(),true).Ok,"Vor dem Einlagern schließen");  // ↳ Der geschlossene Mast darf im Lager keinen Schatten werfen.
        for(int n=0;n<=ChairFinish.Last;n++){  // ↳ Einlagerung in allen sieben Rollen prüfen.
            var before=Table();var data=ValleyStore.Encode(v);  // ↳ Auch die Sperrprüfung verändert den Hof nicht.
            Check(v.StoreFurnitureBlock(before,n)==null&&data.SequenceEqual(ValleyStore.Encode(v)),"Vorschau unverbindlich");  // ↳ Kein Reservieren in der Ansicht.
            Check(v.StoreFurniture(before,n).Ok&&!v.StoreFurniture(before,n).Ok&&!v.StoreFurniture(Table(),n).Ok,"Keine doppelte Einlagerung");  // ↳ Veraltete und aktuelle Karte getrennt prüfen.
            v=Reload(v);Check(Table().ChairColours.InStore(n)&&!Table().ChairColours.OnDeck(n)&&v.By(id+1)==neighbour,"Genau dieses Stück bleibt im Lager");  // ↳ Andere Terrasse bleibt an Ort und Stelle.
        }
        Check(!v.Dismantle(id).Ok&&!v.ApplyChair(stale).Ok&&!v.FoldParasol(Table(),false).Ok&&!v.SetPauseChair(Table(),2).Ok,"Keine Benutzung aus dem Lager");  // ↳ Lagerung schützt vor implizitem Rückbau.
        Check(!v.QuoteChair(Table(),1,ChairPart.Sitzfläche,0x123456).Ready&&!v.PauseHere(Table(),1).Ok,"Kein neuer Anstrich und keine Pause");  // ↳ Die Vorschau stellt kein Stück auf.
        Reject(v,Table() with{Chairs=Table().ChairColours with{Stored=128}});  // ↳ Unbekannte Teile im Speicherstand ablehnen.
        var target=new Site(0,"chair",new(2,2),0,0){Pivot=new FinePoint(50,50)};  // ↳ Direkt aus dem Lager auf die Wiese.
        var blocked=target with{At=neighbour!.At};  // ↳ Unter der anderen Terrasse ist kein Platz.
        Check(!v.PlaceGardenFurniture(Table(),1,blocked).Ok&&Table().ChairColours.InStore(1),"Abgelehnte Entnahme bleibt im Lager");  // ↳ Keine verlorene Identität.
        Check(v.PlaceGardenFurniture(Table(),1,target).Ok,"Stuhl aus dem Lager auf die Wiese");  // ↳ Ein eigener Gartenplatz entsteht.
        v=Reload(v);int outside=v.FurnitureLocation(Table(),1).Id;  // ↳ Eine echte neue Weltposition, derselbe Eigentümer.
        Check(outside!=id&&v.S.Sites.Count==count+1&&v.MarkOf(id,1)==mark,"Kennzeichen am Gartenstuhl");  // ↳ Eigentum folgt dem Sitz statt der temporären Gartenkennung.
        Reject(v,Table() with{Chairs=Table().ChairColours with{Stored=127}});  // ↳ Ein Stuhl darf nicht zugleich auf der Wiese und im Lager sein.
        Check(v.StoreFurniture(Table(),1).Ok&&v.By(outside)==null&&v.S.Sites.Count==count,"Wiese wieder frei");  // ↳ Auch der frühere Stellplatz ist freigegeben.
        for(int n=ChairFinish.Last;n>=0;n--)Check(v.PlaceGardenFurniture(Table(),n,null).Ok,"Einzeln zurückstellen");  // ↳ Der Platz am Tisch bleibt erhalten.
        v=Reload(v);Check(Table().ChairColours.Folded&&v.FoldParasol(Table(),false).Ok,"Öffnungszustand bleibt erhalten");  // ↳ Schirm am früheren Ort öffnen.
        Check(Table()==original&&v.MarkOf(id,1)==mark&&v.F.Money==cash&&v.F.Log.Cost==cost&&v.Stock==stock,"Ort, Farbe und Kasse nach Laden");  // ↳ Kein Zweitkauf oder Materialgewinn.
        v.S.Body=v.S.Body with{Fatigue=40};  // ↳ Ein belegter Sitz ist für einen Umzug gesperrt.
        Check(v.PauseHere(Table(),1).Ok&&!v.StoreFurniture(Table(),1).Ok,"Stuhl auch auf dem Hinweg belegt");  // ↳ Ein anderer Sitz bleibt frei.
        Console.WriteLine("OK MÖBELLAGER · sieben Einzelteile, Gartenplatz, Kennzeichen, alte Karte, ungültige Lagerung, Pause und Buchungen nach Laden");  // ↳ Der vollständige Weg ist reproduzierbar.
    }
    static void PatioSet(){  // ↳ Alle frei stellbaren Tischteile mit gleichen Namen und eindeutiger Zuordnung prüfen.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Gekaufte Ausstattung gehört zu genau einer Terrasse.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei gleiche Gruppen");  // ↳ Der zweite Tisch bleibt unverändert.
        Site Table()=>v.By(id)!;  // ↳ Nach jedem Schritt den gültigen Stand verwenden.
        var neighbour=v.By(id+1);var cash=v.F.Money;int stock=v.Stock,places=v.S.Sites.Count;  // ↳ Unabhängige Ausgangsbilanz.
        var spot=new Site(0,"planter",new(2,2),0,0){Pivot=new FinePoint(50,50)};  // ↳ Vier freigegebene Wiesenstellen.
        Cell[] locations=[new(2,2),new(6,4),new(0,4),new(-2,3)];  // ↳ Kein Überlappen mit Terrasse oder Eingang.
        for(int i=0;i<locations.Length;i++){  // ↳ Tisch, Gräser und beide Hortensien.
            int n=ChairFinish.Table+i;var part=i==0?ChairPart.Platte:ChairPart.Keramik;  // ↳ Die Pflanzen werden nicht mitgefärbt.
            int colour=0x304100+i;var offer=v.QuoteChair(Table(),n,part,colour);  // ↳ Dieselbe Anzeige bei unterschiedlicher Farbe.
            Check(offer.Ready&&v.ApplyChair(offer).Ok&&!v.ApplyChair(offer).Ok,"Anstrich genau einmal");cash-=offer.Price;  // ↳ Der alte Auftrag ist verbraucht.
            Check(v.SetMark(Table(),n,"Sommer",colour,MarkShape.Kreis,null).Ok,"Kennzeichen je Stück");  // ↳ Gleichnamige Stücke haben getrennte Namen.
            var target=spot with{Kind=i==0?"bistro":"planter",At=locations[i]};var before=Table();  // ↳ Den aktuellen Platz nur als Vorschau verwenden.
            var bytes=ValleyStore.Encode(v);var survey=v.SurveyGardenFurniture(before,n,target);  // ↳ Die Platzprüfung selbst bleibt ohne Wirkung.
            Check(survey.Ok&&bytes.SequenceEqual(ValleyStore.Encode(v)),survey.Message);  // ↳ Auch die nächste Kennung bleibt frei.
            Check(v.PlaceGardenFurniture(before,n,target).Ok&&!v.PlaceGardenFurniture(before,n,target).Ok,"Keine doppelte Platzierung");  // ↳ Überholte Übergabe scheitert.
            v=Reload(v);var place=v.FurnitureLocation(Table(),n);  // ↳ Die Zuordnung kommt aus dem Spielstand.
            Check(place.Kind==target.Kind&&place.At==target.At&&v.FurnitureOwner(place.Id)?.Number==n,"Ein einziges freies Gegenstück");  // ↳ Auch der dritte Kübel ist einzeln auffindbar.
            Check(!v.BuildSite(target).Ok&&!v.Dismantle(place.Id).Ok&&!v.Dismantle(id).Ok&&!v.SetMark(place,-1,"Kopie",0,MarkShape.Kreis,null).Ok,"Kein Zweitkauf oder verwaistes Teil");  // ↳ Ein Standort ist kein eigenständiger Kauf.
            Check(v.MarkOf(id,n)?.Colour==colour&&Table().ChairColours.Sample(n,part,id)==colour&&v.By(id+1)==neighbour&&v.F.Money==cash&&v.Stock==stock,"Genau ein neuer Ton");  // ↳ Keine Änderung beim Nachbarn.
        }  // ↳ Alle drei Kübel stehen gleichzeitig frei.
        int other=Table().ChairColours.GardenWhite!.Value;var planter=v.By(other)!;  // ↳ Gleichartige Ziele dürfen nicht zusammenfallen.
        Check(!v.PlaceGardenFurniture(Table(),ChairFinish.Grass,spot with{At=planter.At}).Ok,"Bereits besetzter Gartenplatz");  // ↳ Ein gesperrtes Ziel bleibt frei von jeder Zusatzbuchung.
        Reject(v,Table() with{Chairs=Table().ChairColours with{GardenGrass=other}});  // ↳ Selbst bei derselben Bauart ist der Doppelverweis ungültig.
        Reject(v,Table() with{Chairs=Table().ChairColours with{LilacTint=0x1000000}});  // ↳ Ungültige Keramikfarben verhindern das Laden.
        for(int n=ChairFinish.Last;n>=ChairFinish.Table;n--)Check(v.PlaceGardenFurniture(Table(),n,null).Ok,"Einzeln zurückstellen");  // ↳ Freie Plätze werden ohne Erstattung geräumt.
        v=Reload(v);Check(v.S.Sites.Count==places&&v.By(id+1)==neighbour&&v.F.Money==cash&&v.Stock==stock&&v.S.Marks?.Count==4,"Namen, Bilanz und Rückkehr");  // ↳ Das Ensemble ist wieder vollständig.
        Console.WriteLine("OK TERRASSENSTÜCKE · Tisch, drei Kübel, vier Farben, gleiche Namen, Belegung, Rückkehr und Ladegrenzen");  // ↳ Einschließlich absichtlich vertauschter Verweise.
    }  // ↳ Gegenprobe vor den bisherigen Sitz- und Schirmproben.
    public static void Run(){
        PatioClearance();  // ↳ Die reale Belegung vor und nach dem Umstellen prüfen.
        FurnitureStorage();  // ↳ Einlagern und erneutes Aufstellen getrennt von den freien Umzügen prüfen.
        PatioSet();  // ↳ Unabhängiger Hof mit Tisch und drei Kübeln.  // ↳ Prüft zwei Tische mit insgesamt vier Stühlen.
        ChairPositions();  // ↳ Prüft die örtliche Lage beider Stühle im selben Kernlauf wie die Platzwahl.
        PauseChair();  // ↳ Prüft die Wahl auch im gezielten Lasurlauf.
        GardenChair();  // ↳ Prüft beide frei gesetzten Stühle über denselben Lasurlauf.
        WindPressure();  // ↳ Prüft die Windwirkung getrennt von Standort und Buchung.
        GardenParasol();  // ↳ Prüft die unabhängigen Schirme zusammen mit den frei stehenden Stühlen.
        GardenChairAccess();  // ↳ Prüft die Standortbindung auch bei zwei identischen Zugängen.
        PauseHere();  // ↳ Prüft den einmalig gewählten Stuhl unabhängig von der gespeicherten Vorgabe.
        ParasolStyles();  // ↳ Prüft Muster und Vorlage auch über die bestehende Preisschutzprobe.
        ParasolFinish();  // ↳ Prüft den eigenen Schirmweg auch im gemeinsamen Kernlauf.
        const ChairPart wood=ChairPart.Sitzfläche,metal=ChairPart.Gestell;const int blue=0x346daa;  // ↳ Vergleicht Rohfarben statt Bildschirmwerte.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Finanziert die beiden Bauten nur im Prüfstand.
        int id=v.F.Next;Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Aufbau");  // ↳ Nutzt zwei bestehende Bauplätze.
        Site Seat()=>v.By(id)!;  // ↳ Greift auch nach Versetzen und Laden über die dauerhafte Kennung zu.
        ChairOffer Quote(int n,ChairPart part,int rgb)=>v.QuoteChair(Seat(),n,part,rgb);  // ↳ Jede Vorschau liest den aktuellen Zustand.
        var old=Reload(v);var cash=v.F.Money;var stock=v.Stock;  // ↳ Merkt sich Kasse und Waren vor der Gestaltung.
        Check(old.By(id)!.Chairs==null&&old.By(id)!.ChairColours==ChairFinish.Original&&!Quote(1,wood,0xb78454).Ready,"Ausgangsfarben");  // ↳ Alte Stühle brauchen keinen Kauf.
        Check(!Quote(3,wood,0).Ready&&!Quote(1,(ChairPart)3,0).Ready&&!Quote(2,metal,-1).Ready&&!Quote(1,metal,0x1000000).Ready,"Bereichsgrenzen");  // ↳ Sperrt falsche Ziele und Farbwerte.
        Check(!v.QuoteChair(v.Home,1,wood,blue).Ready&&!v.QuoteChair(Seat() with{Owner=2},1,wood,blue).Ready,"Eigentum und Art");  // ↳ Kein fremdes Möbel als Ziel.
        var first=Quote(1,wood,blue);var second=Quote(2,wood,blue);  // ↳ Beide beziehen sich auf die noch unbezahlte Ausgangslage.
        Check(first is {Ready:true,Area:.53m,Ml:70,Price:.73m}&&first.Preview==new ChairFinish(SeatOne:blue),"Sieben Latten");  // ↳ Prüft den Preis aus der tatsächlichen Fläche.
        Check(!v.ApplyChair(first with{Price=0}).Ok&&!v.ApplyChair(first with{Ml=0}).Ok&&Seat().Chairs==null&&v.F.Money==cash,"Unverbindliche Vorschau");  // ↳ Keine Gratisfarbe oder Teilzahlung.
        v.F.Money=.72m;Check(!v.ApplyChair(first).Ok&&v.F.Money==.72m&&Seat().Chairs==null,"Fehlbetrag");v.F.Money=cash;  // ↳ Die letzte Prüfung liest die wirkliche Kasse.
        Check(v.ApplyChair(first).Ok&&!v.ApplyChair(first).Ok&&!v.ApplyChair(second).Ok&&!Quote(1,wood,blue).Ready,"Nur ein Auftrag");  // ↳ Sperrt auch veraltete Vorschauen.
        v=Reload(v);Check(Seat().Chairs==first.Preview&&v.By(id+1)!.Chairs==null&&v.F.Money==cash-.73m,"Instanz und Zahlung");  // ↳ Der andere Tisch bleibt unberührt.
        var back=Reload(v);var restore=back.QuoteChair(back.By(id)!,1,wood,ChairFinish.Original.SeatOne);  // ↳ Auch der ursprüngliche Ton ist eine eigene Arbeitsleistung.
        Check(back.ApplyChair(restore).Ok&&Reload(back).By(id)!.Chairs==null&&back.F.Money==cash-1.46m,"Rückkehr zur ursprünglichen Sitzfarbe");  // ↳ Kein überflüssiger Farbeintrag im alten Speicherformat.
        var pause=Reload(v);pause.S.Body=pause.S.Body with{Fatigue=40};  // ↳ Nutzt den bezahlten Sitz weiterhin für die Pause.
        var waiting=pause.QuoteChair(pause.By(id)!,1,metal,0xffffff);  // ↳ Simuliert die Auswahl vor Arbeitsbeginn.
        Check(pause.Pause(id).Ok&&!pause.ApplyChair(waiting).Ok&&Reload(pause).By(id)!.Chairs==first.Preview&&pause.F.Money==cash-.73m,"Keine Arbeit während der Pause");  // ↳ Die Freigabe wartet auf einen freien Stuhl.
        var frame=Quote(2,metal,0);Check(frame is {Ready:true,Area:.36m,Ml:50,Price:.71m}&&v.ApplyChair(frame).Ok,"Lack");  // ↳ Auch Schwarz ist ein gültiger Farbton.
        var pair=new ChairFinish(SeatOne:blue,FrameTwo:0);  // ↳ Zwei getrennte Teile, zwei Originaltöne.
        Check(Seat().Chairs==pair&&v.Stock==stock&&v.F.Money==cash-1.44m,"Direktauftrag ohne Lagerbewegung");  // ↳ Beide Dienstleistungen enthalten das Material.
        Reject(v,v.Home with{Chairs=pair});Reject(v,Seat() with{Chairs=ChairFinish.Original});Reject(v,Seat() with{Chairs=pair with{FrameTwo=-1}});  // ↳ Unzulässige Zuordnung, Leereintrag und Farbwert.
        var stale=Quote(1,metal,0xffffff);  // ↳ Der Auftrag gilt nur am angezeigten Standort.
        Check(!v.BuildSite(Seat() with{Chairs=first.Preview},id).Ok&&v.Build("terrace",new(3,-4),0,id).Ok,"Versetzen ohne Farbwechsel");  // ↳ Nur der bezahlte Zustand darf mit umziehen.
        Check(!v.ApplyChair(stale).Ok&&Seat().Chairs==pair&&Seat().Dir==0,"Drehung und alte Freigabe");  // ↳ Die Plätze folgen der Tischrichtung.
        var move=Seat() with{At=new(5,-3),Skew=22};  // ↳ Prüft zusätzlich eine freie Drehung.
        Check(v.BuildSite(move,id).Ok,"Schräg versetzen");v=Reload(v);  // ↳ Übernimmt die Farben in einen neu geladenen Hof.
        Check(Seat().Chairs==pair&&Seat().At==move.At&&Seat().Degrees==22&&v.F.Money==cash-1.44m,"Feste Plätze nach Laden");  // ↳ Keine erneute Zahlung beim Versetzen.
        Check(v.Dismantle(id).Ok&&v.F.Money==cash-1.44m&&!v.BuildSite(move).Ok,"Abbau ohne Gutschrift oder Farbkopie");  // ↳ Der Anstrich hat keinen Wiederverkaufspreis.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.F.Money==cash-49.44m&&Reload(v).S.Sites.All(s=>s.Chairs==null),"Neukauf im Originalzustand");  // ↳ Der neue Tisch erhält frische Kennungen und Ausgangsfarben.
        Console.WriteLine("OK STUHLFARBEN · zwei Terrassen, Holz und Metall, 1,44 €, Drehung, Versetzen, Fehlbetrag, Laden und Abbau");  // ↳ Macht den Einzelbefund im Protokoll erkennbar.
    }  // ↳ Beendet die Spielstandsprobe.
}  // ↳ Schließt die Stuhlprüfungen ab.
