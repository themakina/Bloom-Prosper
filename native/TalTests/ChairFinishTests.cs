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
        foreach(var bad in new[]{badPattern,style with{Cloth=-1},style with{Contrast=0x1000000}}){  // ↳ Eine defekte Vorlage darf weder beim Erwerb noch beim Laden gültig werden.
            var invalid=v.QuoteParasol(First(),bad);  // ↳ Unbekannte Muster und Farben vor dem Anwenden verwerfen.
            Check(!invalid.Ready&&!v.ApplyChair(invalid).Ok&&!v.SaveParasolTemplate(invalid).Ok,"Ungültige Schirmvorlage");  // ↳ Auch der kostenlose Speicherweg muss prüfen.
            var corrupt=Reload(v);corrupt.S.ParasolTemplate=bad;  // ↳ Nur die Hofvorlage auf einer getrennten Kopie verfälschen.
            try{SnapshotRules.Validate(corrupt.S,loading:true);Check(false,"Ungültige Vorlage geladen");}catch(InvalidDataException){}  // ↳ Ungültige Daten müssen den Ladevorgang stoppen.
        }  // ↳ Ende der Vorlagenfehler.
        foreach(var bad in new[]{new ChairFinish{Pattern=badPattern.Pattern},new ChairFinish{Pattern=ParasolPattern.Wechsel},  // ↳ Werkseinstellungen brauchen keine zusätzlichen Felder.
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
        static void Invalid(Valley source,Action<Valley> alter,string reason){  // ↳ Ändert ausschließlich eine gültig geladene Kopie.
            var broken=Reload(source);alter(broken);  // ↳ Setzt die fehlerhafte Belegung erst nach dem regulären Laden ein.
            try{SnapshotRules.Validate(broken.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Die fachliche Ladeprüfung muss den Widerspruch benennen können.
            Check(false,"Ungültige Stuhlwahl angenommen · "+reason);  // ↳ Andere Ausnahmen gelten nicht als passende Ablehnung.
        }  // ↳ Ende der Ladegegenprobe.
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
    public static void Run(){  // ↳ Prüft zwei Tische mit insgesamt vier Stühlen.
        ChairPositions();  // ↳ Prüft die örtliche Lage beider Stühle im selben Kernlauf wie die Platzwahl.
        PauseChair();  // ↳ Prüft die Wahl auch im gezielten Lasurlauf.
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
