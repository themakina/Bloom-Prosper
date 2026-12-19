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
    public static void Run(){  // ↳ Prüft zwei Tische mit insgesamt vier Stühlen.
        PauseChair();  // ↳ Prüft die Wahl auch im gezielten Lasurlauf.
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
