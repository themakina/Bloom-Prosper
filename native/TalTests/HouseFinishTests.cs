using Tal;  // ↳ Prüft die gemeinsame Hoflogik ohne Grafikgerät.

static class HouseFinishTests  // ↳ BP-018.07 betrifft zunächst nur die feste Holzfassade des eigenen Hauses.
{  // ↳ Beginn der Fachprobe.
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Hauslasur · "+text);}  // ↳ Ordnet Fehler dem betroffenen Schritt zu.
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Nimmt denselben Weg wie ein gespeicherter Hof.
    static void Invalid(Valley source,HouseFinish invalid){  // ↳ Prüft die Grenzen des optionalen Speicherfelds.
        var v=Reload(source);v.S.Finish=invalid;  // ↳ Bearbeitet nur eine getrennte Kopie.
        try{ValleyStore.Encode(v);Check(false,"Ungültige Wanddaten angenommen");}  // ↳ Ein fehlerhafter Eintrag darf nicht in die Sicherung gelangen.
        catch(InvalidDataException e){Check(e.Message.Contains("Lasur"),"Falscher Ablehnungsgrund");}  // ↳ Nur die erwartete Fachregel zählt.
    }  // ↳ Ende der Speichergrenzen.
    static void Transfer(){  // ↳ BP-018.08 prüft die Pipette an den vier Seiten desselben Hauses.
        var v=Valley.Create(263);int id=v.Home.Id,variant=v.AddressOf(v.Home).Finish;  // ↳ Benutzt die vorhandene rote Hausvariante.
        int original=HouseFinish.Pigment(variant,WoodTone.Original);  // ↳ Die unbeleuchtete Farbe ist verbindlich.
        const int blue=0x346daa;decimal cash=v.F.Money;  // ↳ Die Mischung stammt aus den drei Kanälen 52, 109 und 170.
        StainOffer Quote(HouseSide side,int rgb)=>v.QuoteStain(id,side,WoodTone.Gemischt,rgb);  // ↳ Derselbe Eingang wie bei der freien Farbwahl.
        Check(!Quote(HouseSide.Eingang,original).Ready&&Quote(HouseSide.Eingang,original).Price==0,"Original über Regler ohne neue Kosten");  // ↳ Keine Doppelzahlung bei übereinstimmenden Farbwerten.
        Check(Quote(HouseSide.Links,0).Ready&&Quote(HouseSide.Links,0xffffff).Ready&&!Quote(HouseSide.Links,-1).Ready&&!Quote(HouseSide.Links,0x1000000).Ready,"Schwarz, Weiß und Bereichsgrenzen");  // ↳ Erlaubt alle drei Farbkanäle und keine Transparenz.
        Check(!v.QuoteStain(id,HouseSide.Links,WoodTone.Gemischt).Ready&&!v.QuoteStain(id,HouseSide.Links,WoodTone.Honig,blue).Ready,"Keine fehlenden oder widersprüchlichen Mischungen");  // ↳ Fehlerhafte Eingaben dürfen keinen Auftrag erzeugen.
        foreach(var tone in HouseFinish.Presets)Check(Quote(HouseSide.Rechts,HouseFinish.Pigment(variant,tone))==v.QuoteStain(id,HouseSide.Rechts,tone),"Bekanntes Farbfeld "+tone);  // ↳ Eine manuelle Nachmischung verwendet dieselbe Kennung.
        var first=Quote(HouseSide.Eingang,blue);  // ↳ Der Eingang wird zuerst bezahlt.
        Check(first is {Ready:true,Rgb:blue,Price:12.54m}&&v.ApplyStain(first).Ok&&!v.ApplyStain(first).Ok,"Freier Ton und Doppelbestätigung");  // ↳ Der zweite Klick ist wirkungslos.
        v=Reload(v);int sample=v.HomeFinish.Sample(HouseSide.Eingang,variant);  // ↳ Die Pipette liest den gespeicherten Grundton.
        Check(sample==blue&&v.F.Money==cash-12.54m&&!Quote(HouseSide.Eingang,sample).Ready,"Farbwert nach dem Laden");  // ↳ Die identische Wand erhält keine weitere Lasur.
        var before=ValleyStore.Encode(v);var next=Quote(HouseSide.Rechts,sample);  // ↳ Erfasst das neue Angebot unabhängig vom Preis der Quelle.
        Check(next is {Ready:true,Price:13.93m,Area:10.27m,Litres:1.3m}&&ValleyStore.Encode(v).SequenceEqual(before),"Zielmenge und Abbruch ohne Reservierung");  // ↳ Nur die Fläche des rechten Giebels zählt.
        v.F.Money=13.92m;Check(!v.ApplyStain(next).Ok&&v.HomeFinish.Right==WoodTone.Original&&v.F.Money==13.92m,"Kasse vor der Übernahme erneut prüfen");  // ↳ Ein Cent zu wenig sperrt die Übertragung.
        v=ValleyStore.Decode(before);Check(v.ApplyStain(next).Ok&&!v.ApplyStain(next).Ok,"Übertragung genau einmal");  // ↳ Der bestätigte Zielpreis darf nicht mehrfach anfallen.
        v=Reload(v);var actual=v.HomeFinish;  // ↳ Vergleicht beide bezahlten Wände und die zwei unveränderten Seiten.
        Check(actual.FrontRgb==blue&&actual.RightRgb==blue&&actual.BackRgb==null&&actual.LeftRgb==null&&actual.Left==0&&actual.Back==0&&v.F.Money==cash-26.47m,"Zwei gleiche und zwei ursprüngliche Wände");  // ↳ Das Lager und die übrigen Seiten gehören nicht zum Ziel.
        Invalid(v,actual with{FrontRgb=null});Invalid(v,actual with{FrontRgb=original});Invalid(v,actual with{RightRgb=0x1000000});Invalid(v,actual with{LeftRgb=blue});  // ↳ Weist unvollständige, doppelte und unzulässige Farben zurück.
        Console.WriteLine("OK LASURPIPETTE · RGB, Originalton, vier Farbgrenzen, freie Wahl, Zielmenge, Fehlbetrag, Einzelzahlung und Laden");  // ↳ Eigenständiger Nachweis für die Erweiterung.
    }  // ↳ Ende der Übertragungsprobe.
    static void SiteMarks(Valley archive){  // ↳ BP-134.05 prüft dauerhafte Kennzeichen getrennt von gekauften Anstrichen.
        Check(archive.S.Marks==null&&Reload(archive).MarkOf(archive.Home.Id)==null,"Alter Hof ohne Kennzeichen");  // ↳ Dem echten Altstand keine Namen oder Symbole nachtragen.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Zwei gleiche Objekte erhalten unterschiedliche dauerhafte Kennungen.
        Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("terrace",new(-7,6)).Ok,"Zwei Terrassen für die Kennzeichen");  // ↳ Die Plätze sind auch für den späteren Standortwechsel geeignet.
        Site First()=>v.By(id)!;Site Other()=>v.By(id+1)!;  // ↳ Nach dem Laden immer das aktuelle Objekt auswählen.
        var blank=ValleyStore.Encode(v);int revision=v.Revision;decimal money=v.F.Money,costs=v.F.Log.Cost;  // ↳ Die Ablehnungen müssen auch die Änderungsnummer unverändert lassen.
        const MarkShape circle=MarkShape.Kreis,diamond=MarkShape.Raute,square=MarkShape.Quadrat;  // ↳ Die drei Symbolformen mit voneinander unabhängigen Farben prüfen.
        string limit=new string('a',23)+"\U0001F331";  // ↳ Der Keimling belegt zwei UTF-16-Einheiten und ist genau ein Unicode-Skalar.
        Check(SiteMark.MaxLength==24&&SiteMark.Canonical(limit)==limit,"24 Zeichen einschließlich Keimling");  // ↳ Ein gültiges Zeichenpaar am Ende nicht abschneiden.
        foreach(string input in new[]{"","   ","A|B","A\nB","A\tB","A\u2028B","A\u2029B","A\u202eB","A\u200bB","A\ud800","B\udfff",limit+"z"})  // ↳ Leere Texte, Trenner, unsichtbare Steuerung, defekte Zeichenpaare und Überlänge.
            Check(SiteMark.Canonical(input)==null&&!v.SetMark(v.Home,-1,input,0,circle,null).Ok,"Ungültiger Objektname");  // ↳ Vor dem Speichern ablehnen statt still umzudeuten.
        foreach(var (site,part) in new[]{(v.Market,-1),(v.Market with{Owner=0},-1),(v.Home,0),(v.Well,1),(First(),-2),(First(),ChairFinish.Last+1)})  // ↳ Nur die eigene Terrasse hat Schirm und zwei Stühle.
            Check(!v.SetMark(site,part,"Abendrot",0,circle,null).Ok,"Fremdes oder nicht vorhandenes Ziel");  // ↳ Auch das Fälschen der übergebenen Eigentümernummer darf nicht helfen.
        Check(!v.SetMark(v.Home,-1,"Haus",-1,circle,null).Ok&&!v.SetMark(v.Home,-1,"Haus",0x1000000,circle,null).Ok&&  // ↳ Beide Grenzen des RGB-Bereichs überschreiten.
            !v.SetMark(v.Home,-1,"Haus",0,(MarkShape)99,null).Ok&&revision==v.Revision&&blank.SequenceEqual(ValleyStore.Encode(v)),"Ablehnungen ohne Wirkung");  // ↳ Eine unbekannte Form erhält kein Ersatzsymbol.
        Check(v.SetMark(v.Home,-1,"  Gru\u0308ner   Hof  ",0,circle,null).Ok&&v.SetMark(v.Well,-1,limit,0xffffff,square,null).Ok,"Haus und Brunnen markieren");  // ↳ Zwei eigene Startobjekte mit Schwarz und Weiß kennzeichnen.
        var house=new SiteMark(v.Home.Id,-1,"Grüner Hof",0,circle);  // ↳ Getrennte Akzente zusammenführen und mehrfache Leerzeichen bündeln.
        Check(v.MarkOf(v.Home.Id)==house&&v.MarkOf(v.Well.Id)?.Name==limit,"Normalisierte Startnamen");  // ↳ Die Suche ohne Teilnummer liefert das ganze Objekt.
        Check(v.RemoveMark(v.Home,-1,house).Ok&&v.RemoveMark(v.Well,-1,v.MarkOf(v.Well.Id)!).Ok&&v.S.Marks==null&&  // ↳ Nach der letzten Löschung entfällt das optionale Feld.
            blank.SequenceEqual(ValleyStore.Encode(v)),"Rückkehr zum bisherigen Speicherformat ohne Kosten");  // ↳ Kein Rest in Kasse, Arbeitsaufträgen oder Lager.
        Check(v.SetMark(v.Home,-1,house.Name,0,circle,null).Ok&&v.SetMark(v.Well,-1,limit,0xffffff,square,null).Ok,"Startobjekte erneut bezeichnen");  // ↳ Beide Bezeichnungen auch mit eingerichteter Terrasse laden.
        SiteMark[] parts=[new(id,-1,"Sonnenplatz",0x123456,diamond),new(id,0,"Schirm",0xffffff,circle),  // ↳ Das ganze Möbel und sein Schirm sind getrennte Ziele.
            new(id,1,"Sonnenplatz",0,square),new(id,2,"Sonnenplatz",0x123456,diamond)];  // ↳ Auch exakt gleiche Namen, Farben und Formen dürfen mehrere Teile tragen.
        foreach(var m in parts)Check(v.SetMark(First(),m.Part,m.Name,m.Colour,m.Shape,null).Ok,"Teil kennzeichnen "+m.Part);  // ↳ Jeder freie Platz erhält sein eigenes Kennzeichen.
        var sibling=parts[0] with{Site=id+1};  // ↳ Dieselbe Bezeichnung auf einer zweiten Terrasse darf die erste nicht überschreiben.
        Check(v.SetMark(Other(),-1,sibling.Name,sibling.Colour,sibling.Shape,null).Ok,"Gleichnamiges Nachbarobjekt");  // ↳ Die Zielkennung und nicht der Text unterscheidet die Einträge.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Erneutes Speichern muss dieselben Bytes ergeben.
        Check(v.MarkOf(v.Home.Id)==house&&v.MarkOf(v.Well.Id)?.Name==limit&&v.MarkOf(id+1)==sibling&&  // ↳ Haus, Brunnen und zweite Terrasse müssen erhalten bleiben.
            parts.All(m=>v.MarkOf(id,m.Part)==m)&&v.S.Marks?.Count==7,"Alle sieben Kennzeichen geladen");  // ↳ Kein Terrassenteil darf ein anderes Ziel verdrängen.
        var tagged=ValleyStore.Encode(v);var old=parts[2];var renamed=old with{Name="Fensterplatz",Shape=diamond,Colour=0x8090aa};  // ↳ Die Eingabe für Stuhl eins an die vorherige Auswahl binden.
        Check(!v.SetMark(First(),1,old.Name,old.Colour,old.Shape,old).Ok&&!v.RemoveMark(First(),2,parts[0]).Ok&&  // ↳ Eine Wiederholung und ein gleich aussehendes fremdes Kennzeichen ablehnen.
            !v.SetMark(First(),1,renamed.Name,renamed.Colour,renamed.Shape,null).Ok&&tagged.SequenceEqual(ValleyStore.Encode(v)),"Vorhandenes Kennzeichen benötigt seine bisherige Fassung");  // ↳ Eine veraltete leere Auswahl ist keine Erlaubnis zum Überschreiben.
        Check(v.SetMark(First(),1,renamed.Name,renamed.Colour,renamed.Shape,old).Ok,"Nur Stuhl eins umbenennen");  // ↳ Text, Symbol und Farbe gemeinsam ersetzen.
        var changed=ValleyStore.Encode(v);  // ↳ Der neue Stand ist gegen alte Bearbeitungsfenster geschützt.
        Check(!v.SetMark(First(),1,"Veraltet",0,circle,old).Ok&&!v.RemoveMark(First(),1,old).Ok&&changed.SequenceEqual(ValleyStore.Encode(v)),"Veraltetes Ersetzen und Löschen abgewiesen");  // ↳ Keine heimliche Rücknahme der jüngsten Eingabe.
        var prior=First();Check(v.F.Money==money&&v.F.Log.Cost==costs,"Kennzeichnung ohne Buchung");  // ↳ Anschließend nur Lage und Drehung verändern.
        Check(v.BuildSite(prior with{At=new(5,-3),Dir=0,Skew=22},id).Ok,"Markierte Terrasse versetzen");v=FarmFixtures.CheckedReload(v,Check);  // ↳ Die dauerhafte Objektkennung überdauert den Umzug.
        Check(!v.RemoveMark(prior,1,renamed).Ok&&!v.SetMark(prior,1,"Alter Ort",0,circle,renamed).Ok&&  // ↳ Eine Vorschau vom früheren Standort ist nicht mehr aktuell.
            v.MarkOf(id,1)==renamed&&v.MarkOf(id,2)==parts[3]&&v.MarkOf(id,0)==parts[1]&&v.MarkOf(id)==parts[0]&&v.MarkOf(id+1)==sibling,"Teile nach Drehung getrennt");  // ↳ Der Name bleibt beim Stuhl und wandert nicht mit seiner alten Weltposition.
        void Reject(SiteMark invalid){  // ↳ Gegenproben an der Ladeprüfung ohne den Eingabefilter der Oberfläche.
            var bad=Reload(v);bad.S.Marks!.Add(invalid);  // ↳ Jede Abweichung auf einer unabhängigen Kopie prüfen.
            try{SnapshotRules.Validate(bad.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Auch ältere oder veränderte Dateien müssen fachlich geprüft werden.
            Check(false,"Ungültige gespeicherte Kennzeichnung angenommen");  // ↳ Eine unbekannte Zuordnung darf nicht still übernommen werden.
        }  // ↳ Ende der Negativprobe.
        var unused=sibling with{Part=2};  // ↳ Die nachfolgenden Einzeltests nutzen eine ansonsten freie Kombination.
        Reject(renamed);Reject(unused with{Site=v.F.Next,Part=-1});Reject(unused with{Site=v.Market.Id,Part=-1});Reject(unused with{Site=v.Well.Id});  // ↳ Doppelte, fehlende, fremde oder nicht passende Ziele.
        Reject(unused with{Name=" Zwei  Worte "});Reject(unused with{Name="A\u202eB"});Reject(unused with{Colour=-1});Reject(unused with{Shape=(MarkShape)99});  // ↳ Auch geladene Namen, Farben und Formen müssen gültig sein.
        Check(v.RemoveMark(First(),1,renamed).Ok&&!v.RemoveMark(First(),1,renamed).Ok&&v.MarkOf(id,1)==null&&v.MarkOf(id,2)==parts[3],"Einzelnes Kennzeichen einmal löschen");  // ↳ Der zweite Stuhl bleibt am Tisch.
        Check(v.Dismantle(id).Ok&&v.F.Money==money&&v.F.Log.Cost==costs,"Abbau ohne Gutschrift oder Zusatzkosten");  // ↳ Die Kennzeichnung ist kein kostenpflichtiger Anstrich.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Beim Abbau dürfen keine unauflösbaren Verweise entstehen.
        Check(v.S.Marks?.Count==3&&v.MarkOf(id+1)==sibling&&v.MarkOf(v.Home.Id)==house&&v.MarkOf(v.Well.Id)?.Name==limit&&  // ↳ Nur die drei Ziele außerhalb der abgebauten Terrasse bleiben übrig.
            parts.All(m=>v.MarkOf(id,m.Part)==null)&&!v.RemoveMark(prior,-1,parts[0]).Ok,"Abgebautes Objekt samt Teilen entfernt");  // ↳ Ein alter Löschauftrag kann keine gleichnamige Nachbarterrasse treffen.
        Console.WriteLine("OK HOFKENNZEICHEN · 24 Unicode-Zeichen, alter Hof, Haus, Brunnen und zwei Terrassen · vier getrennte Ziele, Versetzen, Löschen, Abbau und Laden");  // ↳ Meldet ausschließlich bestandene Fachproben.
    }  // ↳ Ende der Prüfung von Objekt- und Teilkennzeichen.
    static void Facade(){  // ↳ Zwei unterschiedliche Baustoffe und die Rahmen derselben Wand aus einer gemeinsamen Ausgangslage prüfen.
        const HouseSide front=HouseSide.Eingang;  // ↳ Zwei gleich große Fenster, die Eingangstür zählt separat.
        var v=Valley.Create(263);v.F.Money=500;int home=v.Home.Id,variant=v.AddressOf(v.Home).Finish;  // ↳ Originaltöne der bestätigten Hausvariante.
        StainOffer Quote(FacadePart part,WoodTone tone,int? rgb=null)=>v.QuoteStain(home,front,tone,rgb,part);  // ↳ Dieselbe Preisrechnung wie im Objektfenster verwenden.
        var before=ValleyStore.Encode(v);var trim=Quote(FacadePart.Rahmen,WoodTone.Gemischt,0x337744);  // ↳ Eine eigene Rahmenfarbe unabhängig von der Schalung wählen.
        var plaster=Quote(FacadePart.Putz,WoodTone.Original);  // ↳ Der erste Materialwechsel schließt den Grundanstrich ein.
        Check(trim is {Ready:true,Area:.71m,Litres:.1m,Price:1m,Cladding:0}&&plaster.Ready&&plaster.Price==12.54m+plaster.Area*4m,"Flächen des Fensterrahmens und abweichender Wandbelag");  // ↳ Die Nennfläche enthält keinen Glaspreis.
        Check(!v.ApplyStain(plaster with{Cladding=0}).Ok&&!v.ApplyStain(trim with{Part=FacadePart.Holz}).Ok&&!Quote((FacadePart)33,WoodTone.Fjord).Ready&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, verändertes Material und unterdrückte Kosten");  // ↳ Keine Vorabbuchung.
        Check(v.ApplyStain(trim).Ok&&!v.ApplyStain(plaster).Ok&&!v.ApplyStain(trim).Ok,"Vorherige Wandvorschau und Doppelauftrag gesperrt");  // ↳ Die Bemusterung hat sich seit der ursprünglichen Wahl geändert.
        v=Reload(v);Check(v.HomeFinish.Frame(front)==0x337744&&v.HomeFinish.Wall(front)==FacadePart.Holz&&v.HomeFinish.At(front)==WoodTone.Original,"Nur Metallrahmen geladen");  // ↳ Die bisherige Holzstruktur bleibt erhalten.
        var next=Quote(FacadePart.Putz,WoodTone.Gemischt,0x8cbeae);  // ↳ Freie Farbe am Putz.
        v.F.Money=next.Price-.01m;Check(!v.ApplyStain(next).Ok,"Kasse nach Freigabe prüfen");v.F.Money=499;  // ↳ Ein Cent reicht als Unterschied.
        Check(v.ApplyStain(next).Ok,"Verputzen mit freiem Anstrich");v=Reload(v);  // ↳ Bezahlter Belag über den Spielstand hinweg.
        Check(v.HomeFinish.Frame(front)==0x337744&&v.HomeFinish.Sample(front,variant)==0x8cbeae&&v.HomeFinish.Wall(front)==FacadePart.Putz&&v.F.Money==499-next.Price,"Beide Anstriche und genau eine Umkleidung");  // ↳ Der Rahmen bleibt getrennt.
        foreach(var side in Enum.GetValues<HouseSide>().Where(s=>s!=front))Check(v.HomeFinish.Frame(side)==HouseFinish.Graphite&&v.HomeFinish.Wall(side)==FacadePart.Holz&&v.HomeFinish.At(side)==WoodTone.Original,"Nachbarseite unverändert");  // ↳ Auch die gegenüberliegende Wand bleibt unverändert.
        Check(Quote(FacadePart.Putz,WoodTone.Kreide) is {Price:12.54m,Cladding:0}&&!Quote(FacadePart.Putz,WoodTone.Gemischt,0x8cbeae).Ready,"Reiner Anstrich ohne erneutes Verputzen");  // ↳ Körper und Material im Angebot abgleichen.
        Invalid(v,v.HomeFinish with{Plaster=16});Invalid(v,v.HomeFinish with{LeftTrim=0x1000000});Invalid(v,v.HomeFinish with{BackTrim=HouseFinish.Graphite});  // ↳ Unzulässige Belagbits, Farbe und nichtkanonische Rahmendaten.
        Check(v.ApplyStain(Quote(FacadePart.Holz,WoodTone.Original)).Ok&&v.HomeFinish.Frame(front)==0x337744&&v.ApplyStain(Quote(FacadePart.Rahmen,WoodTone.Original)).Ok&&Reload(v).S.Finish==null,"Zurücksetzen entfernt nur die jeweiligen Zusatzdaten");  // ↳ Die ursprüngliche Fassade braucht keine neue gespeicherte Kennung.
        Console.WriteLine("OK HAUSTEILE · Rahmen 0,71 m² für 1,00 €, Putz, Holzwechsel, ein Cent zu wenig, alte Vorschau, drei unberührte Seiten, Ladegrenzen und Rückbau");  // ↳ Materialwechsel und Rahmen als eine zusammenhängende Abnahme.
    }
    public static void Run(){
        Facade();  // ↳ Die zusätzlichen Oberflächen vor der herkömmlichen Lasur prüfen.
        ChairFinishTests.Run();  // ↳ Prüft auch die beiden Stühle im gemeinsamen Gestaltungswerkzeug.
        Transfer();  // ↳ Freie Mischungen ergänzen die bisherige Prüfung fester Farbfelder.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Nutzt einen tatsächlich früher gespeicherten Hof.
        SiteMarks(old);  // ↳ Auch in der Lasur- und Preisschutzprüfung gelten die Objektkennungen des alten Hofs.
        Check(old.S.Finish==null&&old.S.Sites.All(s=>s.Chairs==null)&&Reload(old).HomeFinish.Original,"Althof ohne Sonderfarben");  // ↳ Ein alter Hof behält seine Bauvariante.
        var v=Valley.Create(263);int id=v.Home.Id,other=v.S.Sites.First(s=>s.Kind=="house").Id;  // ↳ Unterscheidet das eigene Haus vom Nachbargebäude.
        var original=ValleyStore.Encode(v);int revision=v.Revision;  // ↳ Die Formatprüfung erfasst auch Lager und Buchungen.
        var entrance=v.QuoteStain(id,HouseSide.Eingang,WoodTone.Honig);  // ↳ Einmal vorn lasieren.
        var front=v.QuoteStain(id,HouseSide.Eingang,WoodTone.Salbei);  // ↳ Alte zweite Auswahl für die Gegenprobe.
        var back=v.QuoteStain(id,HouseSide.Rückseite,WoodTone.Kreide);  // ↳ Zwei unterschiedliche Fenster auf der Rückseite.
        var side=v.QuoteStain(id,HouseSide.Rechts,WoodTone.Fjord);  // ↳ Der Giebel gehört zur Wand.
        Check(entrance is {Ready:true,Area:9.11m,Litres:1.2m,Price:12.54m}&&back is {Area:11.23m,Litres:1.5m,Price:15.55m}&&side is {Area:10.27m,Litres:1.3m,Price:13.93m},"Fläche, Lasur und Arbeitskosten");  // ↳ Rechnet alle drei Flächenarten unabhängig nach.
        Check(side.Price==v.QuoteStain(id,HouseSide.Links,WoodTone.Nuss).Price,"Symmetrische Giebel");  // ↳ Auf beiden Seiten gelten dieselben Preise.
        Check(!v.QuoteStain(other,HouseSide.Links,WoodTone.Nuss).Ready&&!v.QuoteStain(id,(HouseSide)9,WoodTone.Honig).Ready&&!v.QuoteStain(id,HouseSide.Links,(WoodTone)99).Ready,"Besitz und gültige Auswahl");  // ↳ Sperrt fremde Häuser und unbekannte Daten.
        Check(!v.ApplyStain(entrance with{Price=0}).Ok&&!v.ApplyStain(entrance with{Before=new(other)}).Ok,"Kein Gratisauftrag oder fremdes Haus");  // ↳ Bestätigung verlässt sich nicht auf den gelieferten Preis.
        Check(v.Revision==revision&&ValleyStore.Encode(v).SequenceEqual(original),"Kostenfreie Vorschau und Ablehnungen");  // ↳ Unveränderter Hof bei unverbindlicher Auswahl.
        var active=Reload(v);Check(active.Order("hoe",new(0,0)).Ok&&active.Busy,"Arbeit vor dem Auftrag");  // ↳ Belegt die Figur zwischen Entwurf und Bestätigung.
        var working=ValleyStore.Encode(active);Check(!active.ApplyStain(entrance).Ok&&working.SequenceEqual(ValleyStore.Encode(active)),"Laufende Arbeit bleibt unberührt");  // ↳ Der Direktauftrag verdrängt keine begonnene Tätigkeit.
        v.F.Money=12.53m;Check(!v.ApplyStain(entrance).Ok&&v.F.Money==12.53m&&v.S.Finish==null,"Ein Cent fehlt nach der Vorschau");  // ↳ Kontrolliert die Kasse unmittelbar vor Vergabe.
        v.F.Money=12.54m;Check(v.ApplyStain(entrance).Ok&&v.F.Money==0,"Passend bezahlt");  // ↳ Ein genau gedeckter Auftrag ist zulässig.
        Check(v.F.Log.Expense.GetValueOrDefault("Instandhaltung")==12.54m&&v.S.Upkeep==null,"Eine Zahlung ohne Kühlwartung");  // ↳ Die Buchung schaltet keine Zusatzregel ein.
        v=Reload(v);v.F.Money=100;  // ↳ Der Kontostand darf den Schutz vor Wiederholung nicht ersetzen.
        Check(v.HomeFinish==new HouseFinish(id,WoodTone.Honig)&&!v.ApplyStain(entrance).Ok&&!v.ApplyStain(front).Ok&&!v.ApplyStain(side).Ok&&v.F.Money==100,"Doppelauftrag und überholte Auswahl");  // ↳ Kein zweiter Abzug nach Laden.
        Invalid(v,new(other,WoodTone.Fjord));Invalid(v,new(id,(WoodTone)91));Invalid(v,new(id));  // ↳ Fremde Kennung, unzulässiger Ton und leere Sonderdaten.
        foreach(var wall in new[]{HouseSide.Rechts,HouseSide.Rückseite,HouseSide.Links}){  // ↳ Drei unterschiedliche Farben auf die restlichen Wände.
            Check(v.ApplyStain(v.QuoteStain(id,wall,(WoodTone)((int)wall+1))).Ok,"Weitere Hausseite");  // ↳ Der neu gelesene Entwurf kennt den vorhandenen Anstrich.
        }  // ↳ Ende der vier Einzelvergaben.
        v=Reload(v);Check(v.HomeFinish==new HouseFinish(id,WoodTone.Honig,WoodTone.Salbei,WoodTone.Fjord,WoodTone.Nuss),"Vier Wände nach dem Laden");  // ↳ Alle Seiten und Farbtöne bleiben getrennt.
        foreach(var wall in Enum.GetValues<HouseSide>())Check(v.ApplyStain(v.QuoteStain(id,wall,WoodTone.Original)).Ok,"Rückkehr zur ursprünglichen Lasur");  // ↳ Auch das Wiederherstellen verbraucht Material.
        Check(v.F.Money==100-4*13.93m-2*15.55m-12.54m&&Reload(v).S.Finish==null,"Ursprung ohne Sonderfeld und alle Beträge genau einmal");  // ↳ Zwei Paare von Giebeln, zweimal hinten und einmal vorne.
        Console.WriteLine("OK HAUSLASUR · vier Hausseiten, Altstand, Fläche, Verbrauch, Kosten, Fehlbetrag, Nachbar, Doppelauftrag, Laden und Original");  // ↳ Eindeutiger Nachweis für das Register.
    }  // ↳ Ende der Fachprobe.
}  // ↳ Ende der Hausprüfung.
