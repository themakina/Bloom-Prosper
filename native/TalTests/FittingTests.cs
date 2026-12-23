using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände und Lagerchargen.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Einbauten aus dem Baubuch (BP-021.32): Kistenregal und Traufrinne am Geräteschuppen.
// Alle Teile kommen über den Fachmarkt, jeder Einbau läuft über das Weltmenü und die echte Arbeitszeit.
static class FittingTests  // ↳ Probe der Einbauten im Kern
{  // ↳ Beginn von FittingTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Einbauten · "+detail);}  // ↳ Jede Abweichung nennt den Prüfschritt.
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Ein abgelehnter Befehl beendet die Probe mit seiner Meldung.
    static void Drain(Valley v){  // ↳ Wartet, bis alle Aufträge der Hofperson erledigt sind.
        for(int i=0;i<40000&&(v.Busy||v.Player.Next!=null);i++)v.Advance(.05);  // ↳ Kleine Schritte halten die Zeitmessung genau.
        Check(!v.Busy&&v.Player.Next==null,"Auftrag hängt · "+v.Message);  // ↳ Ein hängender Auftrag ist ein Fehler.
    }  // ↳ Ende von Drain
    static double Clock(Valley v)=>v.F.Day*1440d+v.F.Minutes;  // ↳ Spielminuten seit Spielbeginn.
    static WorldAction Row(Valley v,int site,string key)=>v.ActionsAt(site).Single(a=>a.Key==key);  // ↳ Genau eine Menüzeile je Schlüssel.
    static bool Has(Valley v,int site,string key)=>v.ActionsAt(site).Any(a=>a.Key==key);  // ↳ Ob das Menü die Zeile zeigt.
    const string Own="Einbauten, Regalplätze oder Bauteile",Queue="Baufortschritt oder reserviertes Material";  // ↳ Prüfregeln, die eine Fälschung erkennen sollen.
    static void Forged(Valley v,Action<Valley> forge,string what,string rule){  // ↳ Ein gefälschter Stand muss beim Speichern an der genannten Regel scheitern.
        var copy=Reload(v);forge(copy);  // ↳ Fälscht nur eine geladene Kopie.
        try{ValleyStore.Encode(copy);}catch(InvalidDataException e) when(e.Message.Contains(rule)){return;}  // ↳ Die erwartete Ladeprüfung lehnt ab.
        throw new Exception("Einbauten · gefälschter Stand nicht an der Regel „"+rule+"“ erkannt: "+what);  // ↳ Sonst ist die Prüfung lückenhaft.
    }  // ↳ Ende von Forged
    static Site Place(Valley v,int moving=0,int extension=0){  // ↳ Sucht in Ringen um die Hofmitte einen freien Platz für den Schuppen.
        int id=moving!=0?moving:v.F.Next;  // ↳ Ein neuer Schuppen bekommt die nächste freie Nummer.
        var old=v.By(moving)?.At;  // ↳ Beim Versetzen muss der neue Platz ein anderer sein.
        for(int ring=2;ring<=30;ring++)  // ↳ Von innen nach außen.
            for(int x=-ring;x<=ring;x++)  // ↳ Spalten im Ring.
                for(int z=-ring;z<=ring;z++)  // ↳ Zeilen im Ring.
                    if(Math.Max(Math.Abs(x),Math.Abs(z))==ring&&new Cell(x,z)!=old&&v.Build("shed",new(x,z),0,moving,extension).Ok)  // ↳ Der echte Baubefehl prüft Fläche, Weg und Geld.
                        return v.By(id)!;  // ↳ Liefert den aufgestellten oder versetzten Schuppen.
        throw new Exception("Einbauten · kein Platz für den Schuppen");  // ↳ Der Testhof bietet genug Fläche.
    }  // ↳ Ende von Place

    public static void Run(){  // ↳ Führt alle Prüfschritte aus.
        var v=Valley.Create(263);v.F.Money=900m;  // ↳ Bekannter Testhof mit Geld für Schuppen, Station und Teile.
        int pump=v.F.Next;Accept(v.Build("pump",new(-4,2)));  // ↳ Regenstation an der Stelle der Handgriffprobe.
        int start=v.F.Capacity(false);  // ↳ Lagerplätze vor dem Schuppen.
        var shed=Place(v,extension:1);  // ↳ Schuppen mit zwei Feldern Breite.
        Check(shed.Bays==2&&v.F.Capacity(false)==start+80,"Schuppen mit zwei Feldern");  // ↳ Zwei Felder ergeben 80 Plätze.
        int capacity=v.F.Capacity(false);  // ↳ Lagerplätze mit leerem Schuppen.

        // Ohne Teile zeigt das Menü den Einbau gesperrt mit dem Weg zum Fachmarkt.
        var rack=Row(v,shed.Id,"fit:innen.regal");var gutter=Row(v,shed.Id,"fit:modul.trauf");  // ↳ Beide Einbauten am Schuppen.
        Check(!rack.Ready&&rack.Reason=="Im Hauslager fehlen 2 × Lärchenleisten. Bauteile gibt es im Fachmarkt."&&  // ↳ Nennt Menge, Teil und Bezugsquelle.
            rack.Needs=="2 × Lärchenleisten · 1 × Stahlprofile"&&!gutter.Ready&&rack.Minutes==0&&  // ↳ Zeigt den Teilebedarf schon vorher.
            gutter.Reason=="Im Hauslager fehlt 1 × Rinnenset. Bauteile gibt es im Fachmarkt."&&!Has(v,shed.Id,"unfit:innen.regal"),  // ↳ Ein fehlendes Teil mit „fehlt“, vorher „fehlen 1 ×“. Ohne Einbau gibt es keinen Ausbau.
            "Menü ohne Teile · "+rack.Reason+" / "+gutter.Reason);  // ↳ Zeigt die tatsächlichen Texte bei einem Fehler.
        var cistern=Row(v,pump,"fit:netz.speicher");  // ↳ Zisterne an der Regenstation.
        Check(!cistern.Ready&&cistern.Reason=="Im Hauslager fehlen 2 × Faltspeicher. Bauteile gibt es im Fachmarkt."&&cistern.Needs=="2 × Faltspeicher · 1 × "+Valley.Library.Cards["netz.ventil"].Component!.Label,  // ↳ Gleicher Weg zum Fachmarkt wie am Schuppen.
            "Zisterne ohne Teile · "+cistern.Reason+" / "+cistern.Needs);  // ↳ Zeigt die tatsächlichen Texte.
        Check(!v.ActionsAt(v.Home.Id).Concat(v.ActionsAt(v.Well.Id)).Any(a=>a.Key.Contains("fit:"))&&  // ↳ Haus und Brunnen bleiben unverändert.
            v.ActionsAt(pump).Where(a=>a.Key.Contains("fit:")).Select(a=>a.Key).SequenceEqual(["fit:netz.speicher"]),"Einbauten nur an Schuppen und Station");  // ↳ An der Station nur die Zisterne.
        var wrong=v.Fit(shed.Id,"netz.speicher");  // ↳ Zisterne am Schuppen.
        Check(!v.Fit(pump,"innen.regal").Ok&&!v.Fit(shed.Id,"stoff.holz").Ok&&!v.Fit(shed.Id,"innen.regal",true).Ok&&  // ↳ Jede falsche Eingabe wird abgelehnt.
            wrong.Message=="Regenzisterne · nur an der eigenen Regenstation.","Fremde Hausart, Bauteil ohne Einbau, Ausbau ohne Einbau · "+wrong.Message);  // ↳ Artikel passt zur Hausart.
        Check(Valley.Library.Cards["innen.regal"] is {Playable:true,Evidence.Length:>0}&&Valley.Library.Cards["modul.trauf"] is {Playable:true,Evidence.Length:>0}&&  // ↳ Auch die Zisterne.
            Valley.Library.Cards["netz.speicher"] is {Playable:true,Evidence.Length:>0,Visual:"Baustelle · Einbau an der Regenstation · Faltspeicher"}&&  // ↳ Beide Einbaukarten haben Spielbezug und Testnachweis.
            Valley.Library.Cards["stoff.holz"].Evidence.Contains("FittingTests")&&Valley.Library.Cards["stoff.stahl"].Evidence.Contains("FittingTests"),"Katalog");  // ↳ Die Bauteile im Regal sind mitgeprüft.

        // Einkauf im Fachmarkt, die Teile liegen danach im Hauslager.
        var offer=v.QuoteBasket([new("stoff.holz",6),new("stoff.stahl",3),new("modul.trauf",3),new("netz.speicher",2),new("netz.ventil",1)]);  // ↳ Teile für drei Regale, drei Rinnen und eine Zisterne.
        Check(offer.Block=="","Angebot · "+offer.Block);  // ↳ Alle Teile sind vorrätig.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Kauf.
        Accept(v.Checkout(offer));Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Bezahlen, abholen und den Hof neu laden.
        Check(cash-v.F.Money==offer.Cost&&v.InStore("stoff.holz")==6&&v.InStore("stoff.stahl")==3&&v.InStore("modul.trauf")==3&&v.InStore("netz.speicher")==2&&v.InStore("netz.ventil")==1,"Teile im Hauslager");  // ↳ Gezahlter Betrag gleich Angebot.
        cash=v.F.Money;  // ↳ Ab hier fließt kein Geld mehr.
        var twin=Reload(v);  // ↳ Vergleichshof ohne Rinnen für die Regenprobe.

        // Einbau über das Weltmenü: Vorschau, zurückgelegte Teile, eigener Besuch, Laden mit offenem Auftrag.
        rack=Row(v,shed.Id,"fit:innen.regal");  // ↳ Menüzeile mit Teilen im Hauslager.
        Check(rack.Ready&&rack.Effect==$"+10 Lagerplätze · Lager {capacity} → {capacity+10} Plätze"&&rack.Money==0&&rack.Minutes>0,"Vorschau Kistenregal · "+rack.Effect);  // ↳ Wirkung, Kosten und Dauer.
        double before=Clock(v);  // ↳ Uhrzeit vor dem Auftrag.
        Accept(v.Perform(shed.Id,"fit:innen.regal"));  // ↳ Der Klick im Menü plant den Einbau.
        Check(v.InStore("stoff.holz")==4&&v.InStore("stoff.stahl")==2&&v.F.RackSpace==0,"Teile für den Einbau zurückgelegt");  // ↳ Vorgemerkte Teile stehen nicht mehr frei.
        Check(!v.Order("walk",v.Well.Door).Ok&&!v.Fit(shed.Id,"modul.trauf").Ok,"Einbau ist ein eigener Besuch");  // ↳ Keine zweite Arbeit während der Montage.
        v=Reload(v);Drain(v);  // ↳ Der offene Auftrag übersteht das Laden.
        Check(Math.Abs(Clock(v)-before-rack.Minutes)<=.5,$"Dauer {Clock(v)-before:0.00} statt {rack.Minutes:0.00} min");  // ↳ Weg und Arbeit wie angekündigt.
        Check(v.F.Capacity(false)==capacity+10&&v.F.RackSpace==10&&v.RackPlaces==10&&v.FittedCount(shed.Id,"innen.regal")==1&&v.F.Money==cash,"Kistenregal eingebaut");  // ↳ Zehn Plätze mehr, kein Geld.
        Check(Has(v,shed.Id,"fit:innen.regal")&&Row(v,shed.Id,"unfit:innen.regal").Ready,"Zweites Feld frei, Ausbau möglich");  // ↳ Ein Feld ist noch frei.

        // Zweites Regal, danach ist die Obergrenze von einem Regal je Feld erreicht.
        Accept(v.Fit(shed.Id,"innen.regal"));Drain(v);  // ↳ Zweites Regal einbauen.
        var full=v.Fit(shed.Id,"innen.regal");  // ↳ Ein drittes Regal passt nicht.
        Check(v.F.RackSpace==20&&v.InStore("stoff.holz")==2&&v.InStore("stoff.stahl")==1&&!Has(v,shed.Id,"fit:innen.regal")&&  // ↳ Teile für ein drittes Regal bleiben übrig, keine Einbauzeile mehr.
            !full.Ok&&full.Message=="Kistenregal · Alle 2 Felder sind schon ausgestattet.","Obergrenze je Feld · "+full.Message);  // ↳ Klare Meldung bei voller Ausstattung.

        // Traufrinnen: mehr Regenwasser in derselben Tonne, die Obergrenze der Tonne bleibt.
        gutter=Row(v,shed.Id,"fit:modul.trauf");  // ↳ Vorschau mit vorhandener Regenstation.
        Check(gutter.Ready&&gutter.Effect=="+12 l Regenwasser je Regentag in die Regenstation","Vorschau Traufrinne · "+gutter.Effect);  // ↳ Die Station steht schon.
        Accept(v.Perform(shed.Id,"fit:modul.trauf"));Drain(v);Accept(v.Fit(shed.Id,"modul.trauf"));Drain(v);  // ↳ Zwei Rinnen einbauen.
        Check(v.GutterLitres==24&&v.InStore("modul.trauf")==1&&v.F.RackSpace==20&&!Has(v,shed.Id,"fit:modul.trauf"),"Zwei Traufrinnen");  // ↳ Rinnen ändern keine Lagerplätze, die dritte passt nicht mehr.
        decimal tank=v.S.Water.Reserve;  // ↳ Inhalt der Tonne vor dem Regen.
        v.F.Forecast="rain";Accept(v.Finish());twin.F.Forecast="rain";Accept(twin.Finish());  // ↳ Beide Höfe erleben denselben Regentag.
        Check(v.F.Weather=="rain"&&twin.F.Weather=="rain"&&twin.S.Water.Reserve==tank+24&&v.S.Water.Reserve==tank+48,  // ↳ Station allein 24 l, mit zwei Rinnen 48 l.
            $"Regenwasser {v.S.Water.Reserve} mit Rinnen, {twin.S.Water.Reserve} ohne");  // ↳ Zeigt beide Mengen.
        v.F.Forecast="rain";Accept(v.Finish());  // ↳ Noch ein Regentag.
        Check(v.S.Water.Reserve==v.S.Water.TankCapacity&&v.S.Water.TankCapacity==60,"Tonne bleibt bei "+v.S.Water.TankCapacity+" Litern");  // ↳ Mehr fasst die Tonne ohne Zisterne nicht.

        // Regenzisterne: zwei Faltspeicher und ein Ventil an der Regenstation, die Tonne fasst 120 l mehr.
        cistern=Row(v,pump,"fit:netz.speicher");  // ↳ Menüzeile mit Teilen im Hauslager.
        Check(cistern.Ready&&cistern.Effect=="+120 l Speicher · Tonne 60 → 180 l"&&cistern.Money==0&&cistern.Minutes>0,"Vorschau Regenzisterne · "+cistern.Effect);  // ↳ Wirkung, Kosten und Dauer.
        before=Clock(v);Accept(v.Perform(pump,"fit:netz.speicher"));Drain(v);  // ↳ Einbau per Menü.
        Check(Math.Abs(Clock(v)-before-cistern.Minutes)<=.5&&v.S.Water.TankCapacity==180&&v.S.Water.Cistern==120&&v.CisternLitres==120&&  // ↳ Dauer wie angekündigt, Tonne größer.
            v.InStore("netz.speicher")==0&&v.InStore("netz.ventil")==0&&!Has(v,pump,"fit:netz.speicher")&&v.F.Money==cash&&v.Message=="Regenzisterne eingebaut · Die Tonne fasst jetzt 180 l.",  // ↳ Teile gebunden, kein Geld, eine je Station.
            "Regenzisterne eingebaut · "+v.Message);  // ↳ Zeigt die Meldung.
        v.F.Forecast="rain";Accept(v.Finish());  // ↳ Regentag mit Station, zwei Rinnen und Zisterne.
        Check(v.S.Water.Reserve==108,"Zisterne nimmt das Rinnenwasser auf · "+v.S.Water.Reserve);  // ↳ 60 l plus 24 l der Station und 24 l der Rinnen.
        var spill=Reload(v);var keep=spill.Fit(pump,"netz.speicher",true);var drop=Row(spill,pump,"unfit:netz.speicher");  // ↳ Ausbau bei voller Zisterne.
        Check(!keep.Ok&&keep.Message=="Ohne Zisterne fasst die Tonne nur 60 l. Erst Wasser verbrauchen oder die Station leeren."&&!drop.Ready&&drop.Reason==keep.Message,  // ↳ Gleicher Sperrgrund in Menü und Befehl.
            "Ausbau bei voller Zisterne · "+keep.Message);  // ↳ Zeigt die Meldung.
        v=CheckedReload(v,Check);  // ↳ Einbauten bleiben beim Laden bytegleich.

        // Ausbau braucht freie Lagerplätze, auch wenn das Lager erst nach dem Auftrag volllief.
        var crowded=Reload(v);  // ↳ Kopie für die Sperrprobe.
        Stock(crowded,"radish",crowded.F.Free(true)+crowded.F.Free(false)-5);  // ↳ Lässt nur fünf Plätze im Haus frei.
        var refusal=crowded.Fit(shed.Id,"innen.regal",true);var row=Row(crowded,shed.Id,"unfit:innen.regal");  // ↳ Befehl und Menüzeile.
        Check(!refusal.Ok&&refusal.Message=="Im Haus müssen 10 Plätze frei sein."&&!row.Ready&&row.Reason==refusal.Message,"Ausbau bei vollem Lager · "+refusal.Message);  // ↳ Gleicher Sperrgrund in Menü und Befehl.
        var late=Reload(v);Accept(late.Fit(shed.Id,"innen.regal",true));  // ↳ Ausbau vormerken, solange Platz ist.
        Stock(late,"radish",late.F.Free(true)+late.F.Free(false)-5);Drain(late);  // ↳ Vor der Ankunft läuft das Lager voll.
        Check(late.F.RackSpace==20&&late.FittedCount(shed.Id,"innen.regal")==2&&late.Message.Contains("Im Haus müssen 10 Plätze frei sein."),"Ausbau bei Ankunft abgelehnt");  // ↳ Das Regal bleibt, der Auftrag entfällt.
        late=Reload(late);  // ↳ Der Stand bleibt gültig.

        // Ein Haus mit Einbauten lässt sich weder abbauen noch zurückverkaufen, aber versetzen.
        var removal=v.CanRemoveSite(shed.Id);var sale=v.Buyback(shed.Id);  // ↳ Abbau und Rückkauf.
        var station=v.CanRemoveSite(pump);  // ↳ Auch die Station mit Zisterne bleibt stehen.
        Check(!station.Ok&&station.Message=="Erst die Einbauten ausbauen: Regenzisterne."&&!v.Buyback(pump).Ok,"Station mit Zisterne · "+station.Message);  // ↳ Nennt die Zisterne.
        Check(!removal.Ok&&removal.Message=="Erst die Einbauten ausbauen: Kistenregal, Traufrinne."&&!sale.Ok&&sale.Reason==removal.Message&&!v.Dismantle(shed.Id).Ok,  // ↳ Beide Wege nennen die Einbauten.
            "Abbau gesperrt · "+removal.Message);  // ↳ Zeigt die tatsächliche Meldung.
        var moved=Place(v,shed.Id);  // ↳ Versetzt den Schuppen an einen anderen Platz.
        Check(moved.Id==shed.Id&&moved.At!=shed.At&&v.FittedCount(shed.Id,"innen.regal")==2&&v.FittedCount(shed.Id,"modul.trauf")==2&&v.F.Money==cash,"Versetzen mit Einbauten");  // ↳ Einbauten wandern mit.
        v=CheckedReload(v,Check);shed=moved;  // ↳ Der versetzte Schuppen bleibt gültig.

        // Gefälschte Stände: Regalplätze ohne Regal, fremde Häuser, unbekannte Einbauten, zu viele, ungekaufte Teile.
        // Die übrigen Teile decken jeweils einen weiteren Einbau, so greift allein die Einbauregel.
        Forged(v,c=>c.F.RackSpace+=10,"Regalplätze ohne Regal",Own);  // ↳ Mehr Plätze als Regale.
        Forged(v,c=>{c.S.Retail!.Fitted![pump]=new(){["innen.regal"]=1};c.F.RackSpace+=10;},"Regal an der Regenstation",Own);  // ↳ Falsche Hausart.
        Forged(v,c=>c.S.Retail!.Fitted![987654]=new(){["modul.trauf"]=1},"Einbau an einem fehlenden Haus",Own);  // ↳ Unbekannte Hausnummer.
        Forged(v,c=>c.S.Retail!.Fitted![shed.Id]["innen.bank"]=1,"Werkbank ohne Einbauplan",Own);  // ↳ Karte ohne Einbau im Baubuch.
        Forged(v,c=>{c.S.Retail!.Fitted![shed.Id]["innen.regal"]=3;c.F.RackSpace=30;},"Drei Regale in zwei Feldern",Own);  // ↳ Obergrenze je Feld.
        Forged(v,c=>c.S.Retail!.Fitted![shed.Id]=[],"Leerer Eintrag",Own);  // ↳ Leere Einträge werden nie gespeichert.
        Forged(v,c=>c.Player.Jobs.Add(new("mount",shed.Door,shed.Id,"innen.regal",0,3)),"Drittes Regal als offener Auftrag",Queue);  // ↳ Auch vorgemerkte Einbauten folgen der Obergrenze.
        Forged(v,c=>c.S.Retail!.Shelves["modul.trauf"].Received=1,"Zwei Rinnen, nur eine gekauft","Ungültiger Tal-Spielstand");  // ↳ Eingebaute Teile müssen gekauft sein.
        Forged(v,c=>c.S.Water.Cistern=240,"Tonne größer als die Zisterne",Own);  // ↳ Mehr Platz, als eingebaut ist.
        Forged(v,c=>{c.S.Retail!.Fitted![pump]["netz.speicher"]=2;c.S.Water.Cistern=240;},"Zweite Zisterne ohne gekaufte Teile","Ungültiger Tal-Spielstand");  // ↳ Die Teilebilanz des Fachmarkts lehnt schon vor der Obergrenze ab.

        // Ausbau aller Einbauten: alle Teile zurück, Lager wie vorher, danach Abbau möglich.
        foreach(var id in new[]{"innen.regal","modul.trauf","innen.regal","modul.trauf"}){Accept(v.Fit(shed.Id,id,true));Drain(v);}  // ↳ Vier Ausbauten nacheinander.
        Accept(v.EmptyStation(pump));var today=v.Fit(pump,"netz.speicher",true);  // ↳ Station leeren, der Ausbau am selben Tag bleibt gesperrt.
        Check(!today.Ok&&today.Message=="Heute kam schon mehr Wasser aus der Tonne, als sie ohne Zisterne fasst. Ausbauen geht ab morgen.","Ausbau am Tag des Leerens · "+today.Message);  // ↳ Sonst wäre die Tagesbilanz beim Laden falsch.
        v=CheckedReload(v,Check);Accept(v.Finish());Accept(v.Fit(pump,"netz.speicher",true));Drain(v);  // ↳ Am nächsten Morgen ausbauen.
        if(v.S.Water.Reserve>0)Accept(v.EmptyStation(pump));  // ↳ Über Nacht kam Regen, eine Station mit Wasser bleibt ohnehin stehen.
        Check(v.F.RackSpace==0&&v.S.Retail!.Fitted==null&&v.GutterLitres==0&&v.S.Water.Cistern==0&&v.S.Water.TankCapacity==60&&v.F.Capacity(false)==capacity&&v.F.Money==cash&&  // ↳ Keine Rückstände im Spielstand.
            v.InStore("stoff.holz")==6&&v.InStore("stoff.stahl")==3&&v.InStore("modul.trauf")==3&&v.InStore("netz.speicher")==2&&v.InStore("netz.ventil")==1&&  // ↳ Alle Teile wieder frei.
            v.CanRemoveSite(shed.Id).Ok&&v.CanRemoveSite(pump).Ok,$"Ausbau gibt alle Teile zurück · Regal {v.F.RackSpace} Einbauten {v.S.Retail!.Fitted?.Count} Rinnen {v.GutterLitres} Zisterne {v.S.Water.Cistern} Tonne {v.S.Water.TankCapacity} Lager {v.F.Capacity(false)}/{capacity} Geld {v.F.Money-cash} Teile {v.InStore("stoff.holz")} {v.InStore("stoff.stahl")} {v.InStore("modul.trauf")} {v.InStore("netz.speicher")} {v.InStore("netz.ventil")} Abbau {v.CanRemoveSite(shed.Id).Message} / {v.CanRemoveSite(pump).Message}");  // ↳ Schuppen und Station wieder abbaubar, Werte im Fehlerfall.
        v=CheckedReload(v,Check);  // ↳ Der Hof ohne Einbauten speichert keine neuen Felder.
        Console.WriteLine("OK EINBAUTEN · Kistenregal +10 Lagerplätze je Feld, Traufrinne +12 l je Regentag, Regenzisterne +120 l in der Tonne der Regenstation · Teile aus dem Fachmarkt, Menü, Dauer, Reservierung, Laden, Obergrenze, Ausbau bei vollem Lager und voller Tonne, Abbausperre, Versetzen, 10 Fälschungen");  // ↳ Belegt die geprüften Regeln im Kernprotokoll.
    }  // ↳ Ende von Run
}  // ↳ Ende von FittingTests
