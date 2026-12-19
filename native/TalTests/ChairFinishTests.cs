using Tal;  // ↳ Prüft die Gestaltung direkt gegen die Hofregeln.

static class ChairFinishTests{  // ↳ Trennt die Möbelprobe von den Hauswänden.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Stuhlfarbe · "+detail);}  // ↳ Meldet die genaue verletzte Zusage.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Nutzt den üblichen Speicherweg.
    static void Reject(Valley source,Site forged){  // ↳ Prüft die Daten auch außerhalb der Bedienoberfläche.
        var v=Reload(source);v.S.Sites[v.S.Sites.FindIndex(x=>x.Id==forged.Id)]=forged;  // ↳ Tauscht genau ein Objekt in der Kopie.
        try{SnapshotRules.Validate(v.S,loading:true);}catch(InvalidDataException){return;}  // ↳ Eine ungültige Zuordnung darf nicht geladen werden.
        Check(false,"Ungültige Stuhlfarben angenommen");  // ↳ Markiert fehlende Ladeprüfungen.
    }  // ↳ Beendet die Negativprobe.
    public static void Run(){  // ↳ Prüft zwei Tische mit insgesamt vier Stühlen.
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
