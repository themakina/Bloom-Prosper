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
    public static void Run(){  // ↳ Führt Vorschau, Abrechnung und Wiederaufnahme zusammen aus.
        ChairFinishTests.Run();  // ↳ Prüft auch die beiden Stühle im gemeinsamen Gestaltungswerkzeug.
        Transfer();  // ↳ Freie Mischungen ergänzen die bisherige Prüfung fester Farbfelder.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Nutzt einen tatsächlich früher gespeicherten Hof.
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
