using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Betriebsregeln (BP-079.01): Auslöser, Grenzen, Tageslimit, volle Stunde, Verlauf, Abschalten, Entfernen, Speichern
// und Laden, Ablehnung ungültiger Spielstände, Vorschläge, Kostenlimit, Vertretung bei Ausfall, fehlende Vertragsware,
// das volle Lager mit Einkochen oder Verkauf und angesagter Frost mit Vlies.
static class RuleTests  // ↳ Definiert die Klasse RuleTests
{  // ↳ Beginn von RuleTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Betriebsregeln · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work

    static void WaterLimit(){  // ↳ Eine Regel teilt sich die verbrauchten Liter mit der gesamten Hofarbeit.
        var v=Valley.Create(263);var a=new Cell(0,0);var b=new Cell(2,0);var c=new Cell(4,0);  // ↳ Drei verschiedene reale Beete.
        Work(v,v.Area("hoe",a,c));Work(v,v.Area("sow",a,c,"radish"));  // ↳ Der Ausgangsbestand enthält keine künstlichen Aufträge.
        foreach(var t in v.F.Tiles)t.Soil.Moisture=t.Id==v.At(a)!.Id?0:10;  // ↳ Die erste Gabe braucht zehn Liter, die zweite neun.
        Work(v,v.Irrigate(c,c,1));int id=v.At(b)!.Id;  // ↳ Ein Liter zählt vor der ersten Prüfung als Hofverbrauch.
        Check(v.S.Water.Daily==1&&v.AddRule("dry",40,3,"ask").Ok,"Grundlage der Feuchteregel");  // ↳ Die Angebotszahl wird unabhängig vom Wasser gezählt.
        var old=ValleyStore.Encode(v);Check(!v.SetRuleWaterCap("r1",6).Ok&&v.SetRuleWaterCap("r1",10).Ok&&v.SetRuleWaterCap("r1",null).Ok&&old.SequenceEqual(ValleyStore.Encode(v)),"Unbegrenzter Altstand");  // ↳ Ohne Auswahl bleibt das Speicherformat unverändert.
        Check(v.SetRuleWaterCap("r1",10).Ok&&v.CheckRules()==1&&v.RuleOffers.Single() is {WaterDose:9} offer&&offer.Site==id,"Nur ganze passende Gabe");  // ↳ Eine größere Gabe wird übersprungen und nicht auf das Restbudget verkürzt.
        var stale=Reload(v);Work(stale,stale.Irrigate(c,c,1));Check(!stale.ConfirmRuleOffer("water",id).Ok&&stale.S.Water.Daily==2,"Handarbeit macht Angebot hinfällig");  // ↳ Vor Bestätigung den tatsächlichen Verbrauch prüfen.
        var bad=Reload(v);bad.S.Rules!.Offers![0]=bad.RuleOffers[0] with{WaterDose=11};  // ↳ Diese Gabe kann das Angebot nie decken.
        try{ValleyStore.Encode(bad);Check(false,"Angebot über dem Limit gespeichert");}catch(InvalidDataException){}  // ↳ Den ungültigen Betrag im Speicherpfad abweisen.
        v=Reload(v);Check(v.ConfirmRuleOffer("water",id).Ok&&v.Player.Jobs.Single().WaterCap==10&&v.S.Water.Daily==1,"Auftrag verbraucht nichts");  // ↳ Die Bestätigung bucht noch keine Liter.
        var turn=Reload(v);Check(turn.Order("water",a).Ok,"Handarbeit nach der Regel");  // ↳ Den freien Auftrag nach der begrenzten Gabe anfügen.
        var plan=GardenRun.Begin(turn)!;Check(plan.Stops.Sum(s=>s.Applied)==19&&plan.Swap(0,1),"Zehn freie Liter zuerst");  // ↳ Nach der geplanten Regel darf weiterhin von Hand gegossen werden.
        Check(plan.WaterBlock=="Hoflimit von 10 l reicht nicht"&&plan.Stops[1].WaterBlock==plan.WaterBlock,"Hoflimit am betroffenen Stopp");  // ↳ Grenze und bloßen Wassermangel unterscheiden.
        Check(plan.Stops[1] is {Applied:0,Missing:9}&&!plan.Apply(turn).Ok&&turn.Player.Jobs[0].Id==id&&turn.S.Water.Daily==1,"Vertauschte Folge überschreitet Hoflimit");  // ↳ Kein unmöglicher Vorschlag und kein stiller Eingriff.
        Check(plan.SetLitres(1,0)&&plan.Stops[1].Applied==0,"Ein Liter zusätzlich ist noch zu viel");  // ↳ Auch die neue Reihenfolge muss die frühere Handarbeit zählen.
        Check(plan.SetLitres(8,1)&&plan.Stops[1] is {Applied:8,Missing:0}&&plan.Apply(turn).Ok,"Acht Liter bewusst gewählt");  // ↳ Nur ausdrückliche Wahl erlaubt eine kleinere Gabe.
        turn=Reload(turn);for(int i=0;i<1000&&turn.Busy;i++)turn.Advance(.1);  // ↳ Den geänderten Plan vollständig abarbeiten lassen.
        Check(!turn.Busy&&turn.S.Water.Daily==10&&turn.F.Find(id)!.Soil.Moisture==90,"Reihenfolge und Menge nach Laden");  // ↳ Der Plan zählt 1 Liter vorher und 1 plus 8 Liter auf der Route.
        Console.WriteLine("OK GRENZROUTE · Freie Handarbeit, blockierter Tausch, gewählte Menge und Laden");  // ↳ Den Verbrauch auch nach dem Umplanen prüfen.
        var cancel=Reload(v);cancel.Cancel();Check(cancel.S.Water.Daily==1&&cancel.Player.Jobs.Count==0,"Abbruch verbraucht nichts");  // ↳ Auch nach Laden gilt die freie Menge.
        var reserve=Reload(v);Check(reserve.SaveMorningSettings(new(Keep:reserve.S.Water.Can+reserve.S.Water.Well-8)).Ok,"Geänderte Rücklage");  // ↳ Acht verfügbare Liter reichen nicht für neun.
        Check(GardenRun.Begin(reserve)!.WaterBlock=="Wasserrücklage zu knapp","Rücklage vor Beginn sichtbar");  // ↳ Die wirksame Schutzmenge muss vor dem Gießen erkennbar sein.
        for(int i=0;i<1000&&reserve.Busy;i++)reserve.Advance(.1);  // ↳ Bis zur tatsächlichen Ausführung warten.
        Check(!reserve.Busy&&reserve.S.Water.Daily==1&&!reserve.Game.Wet(reserve.F.Find(id)!),"Keine verdeckte Teilgabe");  // ↳ Weder eine unvollständige Gabe noch ein Hängenbleiben.
        bad=Reload(v);bad.Player.Jobs[0]=bad.Player.Jobs[0] with{WaterCap=11};  // ↳ Auch der übernommene Auftrag muss einen wählbaren Wert tragen.
        try{ValleyStore.Encode(bad);Check(false,"Ungültige Auftragsgrenze gespeichert");}catch(InvalidDataException){}  // ↳ Nicht nur die Regel selbst validieren.
        var hand=ValleyStore.Decode(old);Check(hand.Engage("tomke",Contract.Aushilfe).Ok&&hand.SetDuties("tomke",hand.Employee("tomke")!.Duties,false).Ok&&hand.BookShift("tomke",hand.F.Day,300,240).Ok,"Zuständige Person");  // ↳ Keine unaufgeforderte Zuteilung.
        for(int i=0;i<1000&&!hand.Employee("tomke")!.OnDuty;i++)hand.Advance(.1);  // ↳ Die Schicht beginnt vor dem Auftrag.
        Check(hand.SetRuleWaterCap("r1",10).Ok&&hand.CheckRules()==1&&hand.ConfirmRuleOffer("water",id).Ok,"Gabe vor der Übergabe");  // ↳ Die gleiche Gabe ohne Arbeitsfortschritt anbieten.
        var pass=hand.HandOver("tomke");Check(pass.Ok,"Gießauftrag übergeben · "+pass.Message);hand=Reload(hand);  // ↳ Die Grenze bleibt bei der Übergabe erhalten.
        Check(hand.Employee("tomke")!.Body.Jobs.Any(j=>j.WaterCap==10&&j.Id==id),"Dieselbe Grenze im Team");  // ↳ Auftrag und Ziel gehören zusammen.
        for(int i=0;i<1000&&hand.Employee("tomke")!.Body.Jobs.Count>0;i++)hand.Advance(.1);  // ↳ Nur der tatsächliche Einsatz zählt.
        Check(hand.S.Water.Daily==10&&hand.Game.Wet(hand.F.Find(id)!),"Genau neun Liter durch die Aushilfe");  // ↳ Der erste selbst verbrauchte Liter wird nicht vergessen.
        var auto=ValleyStore.Decode(old);Check(auto.SetRuleWaterCap("r1",10).Ok&&auto.SetRuleMode("r1","auto").Ok&&auto.CheckRules()==1&&auto.RuleLog[^1].Act=="auto","Selbst mit demselben Limit");  // ↳ Die freiwillige Selbstregel vergibt nur die passende Arbeit.
        auto=Reload(auto);for(int i=0;i<1000&&auto.Busy;i++)auto.Advance(.1);  // ↳ Der Spielerauftrag muss die Grenze beim Laden behalten.
        Check(auto.S.Water.Daily==10&&auto.Game.Wet(auto.F.Find(id)!)&&auto.CheckRules()==0,"Keine weitere automatische Gabe über dem Limit");  // ↳ Auch der nächste Prüfzeitpunkt liest die gesamte Tagesmenge.
        Work(auto,auto.Irrigate(a,a,1));Check(auto.S.Water.Daily==11,"Eigene Gabe trotz Automatikgrenze");  // ↳ Die Regel sperrt keine manuelle Entscheidung.
        Console.WriteLine("OK HOFVERBRAUCH · 1 l von Hand und 9 l per Regel, Rücklage, Abbruch, Übergabe, Laden und freie Handarbeit");  // ↳ Den geprüften Umfang im Protokoll kennzeichnen.
    }  // ↳ Ende der Gegenprobe zur Mengenbegrenzung.
    public static void Run()  // ↳ Alle Regeln einschließlich begrenzter Gaben prüfen.
    {  // ↳ Beginn von Run
        WaterLimit();  // ↳ Die Mengenbegrenzung unabhängig von den übrigen Regeln prüfen.
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.CheckRules()==0&&v.S.Rules==null,"Ohne Regel keine Meldung und kein Eintrag im Spielstand");  // ↳ Prüft „Ohne Regel keine Meldung und kein Eintrag im Spielstand“
        Check(!v.AddRule("rain",5).Ok&&!v.AddRule("dry",3).Ok&&!v.AddRule("dry",96).Ok&&!v.AddRule("dry",40,4).Ok&&!v.AddRule("seeds",0).Ok&&v.S.Rules==null,  // ↳ Prüft „Ungültige Regeln abgelehnt“
            "Ungültige Regeln abgelehnt");  // ↳ Übergibt "Ungültige Regeln abgelehnt"

        // Ein bepflanztes Beet aus dem Startsaatgut.
        Cell? at=null;  // ↳ Initialisiert at mit null
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=10&&at==null
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);at=c;  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(at!=null,"Kein Beet");  // ↳ Prüft „Kein Beet“
        Work(v,v.Order("sow",at!.Value,"radish"));  // ↳ Ruft Work auf
        var bed=v.F.Find(v.At(at.Value)!.Id)!;  // ↳ Initialisiert bed mit v.F.Find(v.At(at.Value)!.Id)!
        Check(bed.Crop=="radish","Saat auf dem Beet");  // ↳ Prüft „Saat auf dem Beet“

        Check(v.AddRule("dry",95).Ok&&v.AddRule("seeds",10).Ok&&v.AddRule("ripe",1,2).Ok,"Drei Regeln");  // ↳ Prüft „Drei Regeln“
        Check(!v.AddRule("dry",95).Ok&&v.FarmRules.Count==3,"Doppelte Regel abgelehnt");  // ↳ Prüft „Doppelte Regel abgelehnt“
        Check(v.FarmRules.Select(r=>r.Id).SequenceEqual(new[]{"r1","r2","r3"})&&v.FarmRules.All(r=>r.On),"Kennungen in Reihenfolge");  // ↳ Prüft „Kennungen in Reihenfolge“

        // Erste Prüfung: Die Erwartung kommt aus denselben Werten, die das Spiel zeigt.
        bool dry=v.Game.Moisture(bed)<95,few=v.F.Seeds.Values.Sum()<10,ripe=v.F.Tiles.Any(t=>t.Ready);  // ↳ Legt dry, few, ripe vom Typ bool an
        int notes=v.Notices.Count;  // ↳ Initialisiert notes mit v.Notices.Count
        int fired=v.CheckRules();  // ↳ Initialisiert fired mit v.CheckRules()
        Check(fired==(dry?1:0)+(few?1:0)+(ripe?1:0)&&fired>0,$"Erste Prüfung meldet {fired}");  // ↳ Prüft fired==(dry?1:0)+(few?1:0)+…
        Check(v.RuleLog.Count==fired&&v.RuleLog.All(e=>e.Day==v.F.Day&&e.Text.StartsWith("Regel: ",StringComparison.Ordinal)),"Verlauf der ersten Prüfung");  // ↳ Prüft „Verlauf der ersten Prüfung“
        Check(!dry||v.RuleLog.Any(e=>e.Rule=="r1"&&e.Site==bed.Id),"Trockenes Beet mit Ort");  // ↳ Prüft „Trockenes Beet mit Ort“
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        Check(v.Notices.Count>notes,"Meldungen in der Hofpost");  // ↳ Prüft „Meldungen in der Hofpost“

        // Gleicher Befund am selben Tag: keine zweite Meldung, kein Schleifenlauf.
        Check(v.CheckRules()==0&&v.RuleLog.Count==fired,"Tageslimit und gleicher Befund");  // ↳ Prüft „Tageslimit und gleicher Befund“

        // Neue Regel meldet sich zur nächsten vollen Stunde, nicht sofort.
        Check(v.AddRule("seeds",20).Ok,"Vierte Regel");  // ↳ Prüft „Vierte Regel“
        int log=v.RuleLog.Count;  // ↳ Initialisiert log mit v.RuleLog.Count
        for(int i=0;i<31;i++)v.Advance(2/Valley.ClockRate);  // ↳ Wiederholt den Schritt, solange i<31
        Check(v.RuleLog.Count==log+1&&v.RuleLog[^1].Rule=="r4"&&v.RuleLog[^1].Minute%60==0,"Volle Stunde");  // ↳ Prüft „Volle Stunde“

        // Abschalten und Entfernen. Der Verlauf bleibt.
        Check(v.SwitchRule("r2",false).Ok&&!v.SwitchRule("r2",false).Ok&&v.RemoveRule("r4").Ok&&!v.RemoveRule("r4").Ok&&  // ↳ Prüft „Abschalten und Entfernen“
            v.FarmRules.Count==3&&v.RuleLog.Any(e=>e.Rule=="r4"),"Abschalten und Entfernen");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Speichern und Laden ergeben dieselben Regeln, denselben Verlauf und dieselben Daten.
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        var copy=ValleyStore.Decode(data);  // ↳ Initialisiert copy mit ValleyStore.Decode(data)
        Check(ValleyStore.Encode(copy).SequenceEqual(data)&&copy.FarmRules.Count==3&&copy.RuleLog.Count==v.RuleLog.Count&&  // ↳ Prüft „Speichern und Laden“
            copy.FarmRules.Zip(v.FarmRules).All(p=>p.First.Id==p.Second.Id&&p.First.Trigger==p.Second.Trigger&&p.First.Limit==p.Second.Limit&&  // ↳ Ruft All auf
                p.First.Daily==p.Second.Daily&&p.First.On==p.Second.On),"Speichern und Laden");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Nächster Tag: Die ruhende Regel bleibt still, die anderen dürfen sich wieder melden.
        var close=v.Finish();Check(close.Ok,close.Message);  // ↳ Initialisiert close mit v.Finish()
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleLog.All(e=>e.Rule!="r2"||e.Day<v.F.Day),"Ruhende Regel meldet sich nicht");  // ↳ Prüft „Ruhende Regel meldet sich nicht“
        Check(v.AddRule("seeds",15).Ok&&v.FarmRules[^1].Id=="r5","Kennung wird nicht wiederverwendet");  // ↳ Prüft „Kennung wird nicht wiederverwendet“

        // Brunnen, Lager und Kasse: Erwartung aus denselben Werten, die das Spiel zeigt.
        Check(!v.AddRule("well",71).Ok&&!v.AddRule("store",45).Ok&&!v.AddRule("cash",1001).Ok,"Grenzen für Brunnen, Lager und Kasse");  // ↳ Prüft „Grenzen für Brunnen, Lager und Kasse“
        Check(v.AddRule("well",70).Ok&&v.AddRule("store",50).Ok&&v.AddRule("cash",1000).Ok,"Regeln für Brunnen, Lager und Kasse");  // ↳ Prüft „Regeln für Brunnen, Lager und Kasse“
        v.S.Water.Well=12m;  // ↳ Setzt v.S.Water.Well auf 12m
        bool lowWell=v.S.Water.Well<70,full=(v.Capacity>0?v.Stock*100/v.Capacity:100)>=50,poor=v.F.Money<1000;  // ↳ Legt lowWell, full, poor vom Typ bool an
        int before=v.RuleLog.Count(e=>e.Rule is "r6" or "r7" or "r8");  // ↳ Initialisiert before mit v.RuleLog.Count(e=>e.Rule is "r6" or "r7"…
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        var late=v.RuleLog.Where(e=>e.Rule is "r6" or "r7" or "r8").ToList();  // ↳ Initialisiert late mit eine Liste aus v.RuleLog.Where(e=>e.Rule is "r6" or "r7"…
        Check(late.Count-before==(lowWell?1:0)+(full?1:0)+(poor?1:0)&&poor&&late.Any(e=>e.Rule=="r8"&&e.Text.Contains(Euro.Show(v.F.Money)))&&  // ↳ Prüft late.Count-before==(lowWell?1:0)…
            late.Any(e=>e.Rule=="r6"&&e.Text.Contains(Measures.Show(12m,Unit.Litre))),  // ↳ Ruft late.Any auf
            $"Brunnen {lowWell}, Lager {full}, Kasse {poor}");  // ↳ Übergibt $"Brunnen {lowWell}, Lager {full}, Kasse…
        Check(Valley.RuleTitle(v.FarmRules[^1])=="Kasse unter 1000 €"&&Valley.RuleTitle(v.FarmRules[^2])=="Lager ab 50 % belegt"&&  // ↳ Prüft „Titel der neuen Regeln“
            Valley.RuleTitle(v.FarmRules[^3])=="Brunnen unter 70 l","Titel der neuen Regeln");  // ↳ Verknüpft die Teilausdrücke mit ==

        // Ein ungültiger Spielstand wird beim Laden abgelehnt.
        v.FarmRules[0].Limit=500;  // ↳ Setzt v.FarmRules[0].Limit auf 500
        bool refused=false;  // ↳ Initialisiert refused mit false
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(refused,"Ungültige Grenze beim Laden");  // ↳ Prüft „Ungültige Grenze beim Laden“
        v.FarmRules[0].Limit=95;  // ↳ Setzt v.FarmRules[0].Limit auf 95

        string acts=Actions();  // ↳ Initialisiert acts mit Actions()
        string cover=Cover();  // ↳ Initialisiert cover mit Cover()
        ContractFreshness();  // ↳ Freie Hausware muss auch an der tatsächlichen Frist noch haltbar sein.
        string deal=Deal();  // ↳ Initialisiert deal mit Deal()
        string day=FullDay();  // ↳ Initialisiert day mit FullDay()
        string list=SeedList();  // ↳ Initialisiert list mit SeedList()
        string stale=Stale();  // ↳ Initialisiert stale mit Stale()
        string room=Room();  // ↳ Initialisiert room mit Room()
        string frost=Frost(out var frostEve);  // ↳ Frostprobe, dazu ihr Ausgangsstand für die Probe des Abendgelds.
        Console.WriteLine($"OK BETRIEBSREGELN · {v.FarmRules.Count} Regeln · {v.RuleLog.Count} Einträge im Verlauf · Auslöser Feuchte, Saatvorrat, Ernte, Brunnen, Lager, Kasse, Ausfall, Vertrag und Frost · Tageslimit und volle Stunde · ruhend und entfernt · nach dem Laden gleich · ungültiger Spielstand abgelehnt · {acts} · {cover} · {deal} · {day} · {list} · {stale} · {room} · {frost}");  // ↳ Gibt $"OK BETRIEBSREGELN · {v… aus
        Console.WriteLine(SevereFrost());  // ↳ Strenge Frostnacht: Vlies nur über Beete, die es rettet (Codeprüfung vom 20.12.).
        Console.WriteLine(Evening(frostEve));  // ↳ Regeln, die selbst handeln, lassen das Geld des Abends in der Kasse (22.12.).
        Console.WriteLine(Pickup());  // ↳ Eine Vertragsstrafe zählt nur vor weiteren Zahlungen des Abends (23.12.).
    }  // ↳ Ende von Run

    // Befund der Codeprüfung vom 20.12.: Bei strengem Spätfrost erfrieren wärmeliebende Beete auch unter Vlies. Die Regel
    // zählte bis zum letzten gefährdeten Beet und legte im Selbstmodus Vlies auch über diese Beete. Jetzt zählt sie wie
    // „Heute am Hof“ nur Beete, die das Vlies heute Nacht rettet (FleeceSaves, BP-079.01, BP-042.06).
    static string SevereFrost(){  // ↳ Dieselben vier Kulturen wie in der Frostprobe, aber in einer strengen Frostnacht.
        var v=Valley.Create(11);v.F.Money=400;  // ↳ Startwert 11 bringt am ersten Tag des zweiten Frühlings unter klarem Himmel −6 °C.
        Work(v,v.Area("hoe",new(-8,0),new(-2,0)));  // ↳ Vier Freilandbeete nebeneinander.
        var beds=v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();  // ↳ Die Reihenfolge der Beete legt die Kulturen fest.
        Check(beds.Length==4,"Vier Beete für die strenge Frostnacht");  // ↳ Ohne vier Beete fehlt der Vergleich.
        while(v.F.Day<56){v.F.Forecast=v.F.Day%3==0?"rain":"cloud";var night=v.Finish();Check(night.Ok,night.Message);}  // ↳ Dasselbe Jahr wie in der Frostprobe.
        v.F.Forecast="sun";Check(v.Finish().Ok,"Klarer Himmel");  // ↳ Klare Nacht am Frühlingsbeginn.
        string[] crops=["tomato","zucchini","carrot","lettuce"];  // ↳ Wärmeliebend, wärmeliebend, üblich, abgehärtet.
        for(int i=0;i<4;i++){  // ↳ Aussaat und Wasser wie in der Frostprobe.
            var at=v.By(beds[i])!.At;  // ↳ Stelle des Beets.
            if(v.F.Find(beds[i])!.Weed)Work(v,v.Order("weed",at));  // ↳ Unkraut zuerst entfernen.
            Work(v,v.Buy(crops[i]));Work(v,v.Order("sow",at,crops[i]));  // ↳ Echte Aussaat mit gekaufter Saat.
            if(!v.Game.Wet(v.F.Find(beds[i])!))Work(v,v.Order("water",at));  // ↳ Trennt die Frostwirkung vom Wassermangel.
        }  // ↳ Ende der Aussaat.
        var (low,stage)=v.FrostTonight;  // ↳ Die angesagte Nacht am Hof.
        int threat=v.F.Tiles.Count(v.FrostThreat),saves=v.F.Tiles.Count(v.FleeceSaves);  // ↳ Gefährdet und durch Vlies zu retten.
        Check(stage==3&&saves>=1&&threat>saves,$"Strenger Frost, nicht jedes gefährdete Beet zu retten · {low} °C, {threat} gefährdet, {saves} zu retten");  // ↳ Nur dann unterscheiden sich die beiden Zählweisen.
        var lost=v.F.Tiles.Where(t=>v.FrostThreat(t)&&!v.FleeceSaves(t)).Select(t=>t.Id).ToArray();  // ↳ Diese Beete erfrieren auch unter Vlies.
        var before=Reload(v);  // ↳ Gemeinsamer Ausgangsstand für Vorschlag und Selbstmodus.
        Check(v.AddRule("frost",1,1,"ask").Ok&&v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"fleece"} offer&&  // ↳ Der Vorschlag nennt nur rettbare Beete.
            offer.Units==saves&&offer.Cost==saves*FrostLedger.Fee&&offer.Text==$"Vlies über {(saves==1?"1 Beet":$"{saves} Beete")} legen für {Euro.Show(saves*FrostLedger.Fee)}",  // ↳ Vor der Korrektur bot die Regel Vlies über alle vier Beete an.
            "Vorschlag nur für Beete, die Vlies rettet · "+string.Join(" ",v.RuleOffers.Select(o=>o.Text)));  // ↳ Zeigt das tatsächliche Angebot.
        var self=Reload(before);decimal cash=self.F.Money;  // ↳ Selbstmodus mit großzügigem Kostenlimit.
        Check(self.AddRule("frost",1,1,"auto",50).Ok&&self.CheckRules()==1&&self.FleecePaid==saves*FrostLedger.Fee&&self.F.Money==cash-saves*FrostLedger.Fee&&  // ↳ Bezahlt wird nur wirksames Vlies.
            lost.All(id=>!self.Fleeced(id))&&self.F.Tiles.Where(self.FleeceSaves).Count()==0&&self.RuleOffers.Count==0,  // ↳ Kein Rest als Vorschlag für Beete, die ohnehin erfrieren.
            $"Selbst nur wirksames Vlies · bezahlt {Euro.Show(self.FleecePaid)}");  // ↳ Vor der Korrektur kaufte die Regel 12 € Vlies.
        Check(Reload(self).FleecePaid==self.FleecePaid,"Vlies nach dem Laden");  // ↳ Die Abdeckung bleibt im Spielstand.
        return $"OK FROSTREGEL STRENG · {low} °C, {threat} Beete gefährdet, {saves} durch Vlies zu retten · Vorschlag und Selbstmodus legen nur dort Vlies, kein Rest für erfrierende Beete, Laden";  // ↳ Meldet die geprüfte Zählweise.
    }  // ↳ Ende der Probe zur strengen Frostnacht.

    // Angesagter Frost (Abschnitt 6: „Wenn Frost angekündigt ist, priorisiere empfindliche Pflanzen.“): Im zweiten Frühling
    // unter klarem Himmel meldet die Regel die gefährdeten Beete und schlägt Vlies vor, dieselben Beete zum selben Preis wie
    // das Angebot der Wirkungskette Spätfrost. Selbst legt sie nur so viel, wie das Kostenlimit bezahlt, der Rest wird ein
    // Vorschlag. Liegt inzwischen Vlies von Hand, entfällt der Vorschlag, statt mehr Vlies als nötig zu legen.
    static string Frost(out byte[] eve){  // ↳ eve ist die Frostnacht vor der ersten Regel, für Evening.
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.AddRule("frost",0).Ok&&!v.AddRule("frost",51).Ok&&v.S.Rules==null,"Grenzen für Frost");  // ↳ Prüft „Grenzen für Frost“
        // Vier Freilandbeete wie in der Frostprobe im Hofbuch, ein Jahr mit Regen an jedem dritten Tag, sonst Wolken.
        Work(v,v.Area("hoe",new(-8,0),new(-2,0)));  // ↳ Ruft Work auf
        var beds=v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed").Take(4).Select(t=>t.Id).ToArray();  // ↳ Initialisiert beds mit ein Array aus v.F.Tiles.Where(t=>v.By(t.Id)?.Kind=="bed"…
        Check(beds.Length==4,"Vier Beete für die Frostregel");  // ↳ Prüft „Vier Beete für die Frostregel“
        while(v.F.Day<56){v.F.Forecast=v.F.Day%3==0?"rain":"cloud";var night=v.Finish();Check(night.Ok,night.Message);}  // ↳ Wiederholt den Block, solange v.F.Day<56
        v.F.Forecast="sun";Check(v.Finish().Ok,"Klarer Himmel");  // ↳ Setzt v.F.Forecast auf "sun"
        Check(v.F.Year==2&&v.F.Season==0&&v.F.Weather=="sun"&&!v.FrostGrace,"Zweiter Frühling");  // ↳ Prüft „Zweiter Frühling“
        string[] crops=["tomato","zucchini","carrot","lettuce"];  // ↳ Initialisiert crops mit ["tomato","zucchini","carrot","lettuce"]
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            var at=v.By(beds[i])!.At;  // ↳ Initialisiert at mit v.By(beds[i])!.At
            if(v.F.Find(beds[i])!.Weed)Work(v,v.Order("weed",at));  // ↳ Ruft Work auf, falls v.F.Find(beds[i])!.Weed
            Work(v,v.Buy(crops[i]));Work(v,v.Order("sow",at,crops[i]));  // ↳ Ruft Work auf
            if(!v.Game.Wet(v.F.Find(beds[i])!))Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls !v.Game.Wet(v.F.Find(beds[i])!)
        }  // ↳ Ende von Zählschleife
        var (low,stage)=v.FrostTonight;  // ↳ Setzt var (low,stage) auf v.FrostTonight
        int threat=v.F.Tiles.Count(v.FrostThreat);  // ↳ Initialisiert threat mit v.F.Tiles.Count(v.FrostThreat)
        Check(stage>=2&&threat>=2&&v.FrostThreat(v.F.Find(beds[0])!),$"Frost angesagt · {low} °C, Stufe {stage}, {threat} Beete gefährdet");  // ↳ Prüft stage>=2&&threat>=2&&v…
        // Erwartung aus dem Angebot der Wirkungskette: so viele Beete in seiner Reihenfolge, dass jedes darunter liegt, das Vlies rettet.
        int Need(Valley f){  // ↳ Definiert die lokale Funktion Need
            var order=f.FleeceOffer(f.FleeceOffer(1).Room).Sites;int n=0;  // ↳ Initialisiert order mit f.FleeceOffer(f.FleeceOffer(1).Room).Sites
            for(int i=0;i<order.Count;i++)if(f.FleeceSaves(f.F.Find(order[i])!))n=i+1;  // ↳ Zählt wie die Regel nur Beete, die Vlies heute Nacht vor dem Erfrieren bewahrt.
            return n;  // ↳ Liefert n
        }  // ↳ Ende von Need
        int need=Need(v);  // ↳ Initialisiert need mit Need(v)
        var hand=v.FleeceOffer(need);  // ↳ Initialisiert hand mit v.FleeceOffer(need)
        int first=hand.Sites.First(id=>v.FrostThreat(v.F.Find(id)!));  // ↳ Initialisiert first mit hand.Sites.First(id=>v.FrostThreat(v.F…
        Check(need>=threat&&hand.Ok&&hand.Cost==need*FrostLedger.Fee,"Vlies von Hand möglich");  // ↳ Prüft „Vlies von Hand möglich“
        var before=Reload(v);  // ↳ Initialisiert before mit Reload(v)
        eve=ValleyStore.Encode(before);  // ↳ Dieselbe Frostnacht ohne Regel für die Probe des Abendgelds.
        Check(v.AddRule("frost",threat+1,1,"ask").Ok&&v.CheckRules()==0&&v.RemoveRule(v.FarmRules[^1].Id).Ok,"Weniger gefährdete Beete als die Grenze");  // ↳ Prüft „Weniger gefährdete Beete als die Grenze“
        Check(v.AddRule("frost",1,1,"ask").Ok&&Valley.RuleTitle(v.FarmRules[^1])=="Frost bedroht ein Beet","Frostregel mit Vorschlag");  // ↳ Prüft „Frostregel mit Vorschlag“
        string id=v.FarmRules[^1].Id;  // ↳ Initialisiert id mit v.FarmRules[^1].Id
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        Check(v.CheckRules()==1&&v.RuleLog[^1] is {Act:"ask"} ask&&ask.Rule==id&&ask.Site==first&&  // ↳ Prüft „Vlies vorgeschlagen wie in der Wirkungskette“
            ask.Text==$"Regel: {Valley.FrostStageName(stage)} erwartet, heute Nacht bis {low} °C. {threat} Beete fallen unter die Frostgrenze, zuerst {Valley.Content.Goods[v.F.Find(first)!.Crop].Name} auf Beet {first}."&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.RuleOffers.SingleOrDefault() is {Action:"fleece",Site:0,Item:null} offer&&offer.Units==need&&offer.Cost==hand.Cost&&  // ↳ Ruft v.RuleOffers.SingleOrDefault auf
            offer.Text==$"Vlies über {need} Beete legen für {Euro.Show(hand.Cost)}"&&v.F.Money==money&&v.FleecePaid==0,"Vlies vorgeschlagen wie in der Wirkungskette");  // ↳ Verknüpft die Teilausdrücke mit ==
        var fleece=v.RuleOffers.Single();  // ↳ Initialisiert fleece mit den eindeutigen Treffer aus v.RuleOffers
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Single()==fleece,"Vliesvorschlag nach dem Laden");  // ↳ Prüft „Vliesvorschlag nach dem Laden“
        var book=v.S.Rules!;  // ↳ Initialisiert book mit v.S.Rules!
        foreach(var bad in new[]{fleece with{Units=0},fleece with{Units=RuleBook.MaxFleece+1,Cost=Euro.Round((RuleBook.MaxFleece+1)*FrostLedger.Fee)},  // ↳ Verarbeitet jedes bad aus new[]{fleece with{Units=0},fleece…
            fleece with{Cost=fleece.Cost+1},fleece with{Site=first},fleece with{Item="tomato"},fleece with{Price=1},fleece with{Action="water"}}){  // ↳ Ergänzt die Deklaration von Schleife über new[]{fleece with{Units=0}…
            book.Offers![0]=bad;  // ↳ Setzt book.Offers![0] auf bad
            Check(Refused(v),"Beschädigter Vliesvorschlag beim Laden: "+bad);  // ↳ Prüft Refused(v)
        }  // ↳ Ende von Schleife über new[]{fleece with{Units=0}…
        book.Offers![0]=fleece;  // ↳ Setzt book.Offers![0] auf fleece
        Check(!Refused(v),"Gültiger Stand nach den Gegenproben");  // ↳ Prüft „Gültiger Stand nach den Gegenproben“

        // Liegt inzwischen Vlies von Hand, reicht weniger: Der Vorschlag wird nicht ausgeführt und entfällt zur vollen Stunde.
        var handy=Reload(v);  // ↳ Initialisiert handy mit Reload(v)
        Check(handy.LayFleece(1).Ok,"Vlies von Hand über das gefährdetste Beet");  // ↳ Prüft „Vlies von Hand über das gefährdetste Beet“
        int rest=Need(handy);  // ↳ Initialisiert rest mit Need(handy)
        decimal paid=handy.F.Money;  // ↳ Initialisiert paid mit handy.F.Money
        Check(rest<need&&handy.ConfirmRuleOffer("fleece",0) is {Ok:false} less&&  // ↳ Prüft „Überholter Vliesvorschlag nicht ausgeführt“
            less.Message==(rest==0?"Heute Nacht fällt kein Beet ohne Vlies mehr unter seine Frostgrenze. Der Vorschlag entfällt.":  // ↳ Verknüpft die Teilausdrücke mit ==
                $"Inzwischen reicht Vlies über {(rest==1?"1 Beet":$"{rest} Beete")}. Der Vorschlag entfällt.")&&handy.F.Money==paid,  // ↳ Ergänzt die Argumente von Check
            "Überholter Vliesvorschlag nicht ausgeführt");  // ↳ Übergibt "Überholter Vliesvorschlag nicht…
        handy.CheckRules();  // ↳ Ruft handy.CheckRules auf
        Check(handy.RuleOffers.Count==0&&handy.RuleLog[^1] is {Act:"no"} gone&&gone.Text.StartsWith("Vorschlag entfällt: ",StringComparison.Ordinal),"Überholter Vliesvorschlag entfallen");  // ↳ Prüft „Überholter Vliesvorschlag entfallen“

        // Bestätigt: dasselbe Vlies wie von Hand, alle gefährdeten Beete darunter, nicht doppelt.
        var yes=v.ConfirmRuleOffer("fleece",0);  // ↳ Initialisiert yes mit v.ConfirmRuleOffer("fleece",0)
        Check(yes.Ok&&v.F.Money==money-hand.Cost&&v.FleecePaid==hand.Cost&&v.F.Log.Expense["Vlies"]==hand.Cost&&  // ↳ Prüft „Vlies gelegt“
            hand.Sites.All(v.Fleeced)&&v.F.Tiles.All(t=>!v.FrostThreat(t)||v.Fleeced(t.Id))&&v.RuleOffers.Count==0&&  // ↳ Ruft hand.Sites.All mit v.Fleeced auf
            v.RuleLog[^1] is {Act:"yes"} done&&done.Spent==hand.Cost&&!v.ConfirmRuleOffer("fleece",0).Ok,"Vlies gelegt");  // ↳ Ergänzt die Argumente von Check

        // Selbst mit 3 € am Tag: Vlies über das gefährdetste Beet, der Rest wird ein Vorschlag.
        // Eine Meldung pro Tag ist die Voreinstellung. Der Rest muss schon darin zur Entscheidung stehen.
        var once=Reload(before);  // ↳ Initialisiert once mit Reload(before)
        decimal start=once.F.Money;  // ↳ Initialisiert start mit once.F.Money
        Check(once.AddRule("frost",1,1,"auto",5).Ok&&once.CheckRules()==1&&once.FleecePaid==3m&&  // ↳ Prüft „Rest bei nur einer Tagesmeldung“
            once.RuleOffers.SingleOrDefault() is {Action:"fleece",Units:>0} remainder&&remainder.Units==Need(once)&&  // ↳ Ruft once.RuleOffers.SingleOrDefault auf
            remainder.Cost==3m*Need(once)&&once.F.Money==start-3m,"Rest bei nur einer Tagesmeldung");  // ↳ Verknüpft die Teilausdrücke mit ==
        once=Reload(once);  // ↳ Setzt once auf Reload(once)
        Check(once.CheckRules()==0&&once.RuleLog.Count==1&&once.RuleOffers.Count==1&&  // ↳ Prüft „Abgelehnter Rest nach Laden ohne erneute Abbuchung“
            once.DropRuleOffer("fleece",0).Ok&&once.CheckRules()==0&&once.F.Money==start-3m&&  // ↳ Ruft once.DropRuleOffer auf
            once.RuleOffers.Count==0,"Abgelehnter Rest nach Laden ohne erneute Abbuchung");  // ↳ Verknüpft die Teilausdrücke mit ==
        var self=before;  // ↳ Initialisiert self mit before
        Check(self.AddRule("frost",1,2,"auto",3).Ok&&self.FarmRules[^1].Budget==3,"Frostregel selbst bis 3 €");  // ↳ Prüft „Frostregel selbst bis 3 €“
        decimal cash=self.F.Money;  // ↳ Initialisiert cash mit self.F.Money
        Check(self.CheckRules()==1&&self.RuleLog[^1] is {Act:"auto"} auto&&auto.Spent==FrostLedger.Fee&&self.F.Money==cash-FrostLedger.Fee&&  // ↳ Prüft „Selbst gelegt bis zum Kostenlimit“
            self.Fleeced(hand.Sites[0])&&self.FleecePaid==FrostLedger.Fee&&self.RuleOffers.Count==0,"Selbst gelegt bis zum Kostenlimit");  // ↳ Ruft self.Fleeced mit hand.Sites[0] auf
        int left=Need(self);  // ↳ Initialisiert left mit Need(self)
        Check(left>=1&&self.CheckRules()==1&&self.RuleLog[^1] is {Act:"ask"} next&&self.RuleOffers.SingleOrDefault() is {Action:"fleece"} more&&more.Units==left&&  // ↳ Prüft „Rest als Vorschlag, Kostenlimit gehalten“
            self.F.Money==cash-FrostLedger.Fee,"Rest als Vorschlag, Kostenlimit gehalten");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!Refused(self)&&Reload(self).RuleOffers.Single()==self.RuleOffers.Single(),"Selbst und Vorschlag nach dem Laden");  // ↳ Prüft „Selbst und Vorschlag nach dem Laden“
        return "Frost meldet gefährdete Beete und schlägt Vlies wie die Wirkungskette vor, selbst bis zum Kostenlimit, Rest bei einer oder zwei Tagesmeldungen als Vorschlag, überholt entfallen";  // ↳ Liefert "Frost meldet gefährdete Beete und schlägt…
    }  // ↳ Ende von Run

    static bool Refused(Valley v){  // ↳ Definiert Refused mit Rückgabetyp bool
        try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){return true;}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Refused
    // Füllt das Lager am Haus und im Korb mit Chargen einer Ware, bis es mindestens zu share Prozent belegt ist.
    // Eine Charge fasst höchstens die Ernte eines Beets.
    static void Fill(Valley v,string k,int q,int share){  // ↳ Definiert die Aktion Fill
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods[k],1)…
        while(v.Stock*100<share*v.Capacity){  // ↳ Wiederholt den Block, solange v.Stock*100<share*v.Capacity
            bool bag=v.F.Free(false)==0;  // ↳ Initialisiert bag mit v.F.Free(false)==0
            int n=Math.Min(most,v.F.Free(bag));  // ↳ Initialisiert n mit den kleineren Wert aus (most,v.F.Free(bag))
            Check(n>0,"Lager voll, bevor die Grenze erreicht ist");  // ↳ Prüft „Lager voll, bevor die Grenze erreicht ist“
            (bag?v.F.Bag:v.F.House)[k][q]+=n;  // ↳ Ergänzt (bag?v.F.Bag:v.F.House)[k][q] um n
            v.S.Lots.Add(new(v.F.Next++,k,q,n,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,q,n,v.F.Day,v.F… in v.S.Lots
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Fill

    // Volles Lager (Abschnitt 6 des Entwicklungsauftrags): Ab der Grenze schlägt die Regel vor, die Ware mit dem meisten
    // freien Vorrat in der eigenen Küche einzukochen, sonst sie auf dem Markt zu verkaufen, so viel wie ein Gang trägt
    // und zum Preis wie von Hand. Selbst handelt sie dabei nie. Ware für einen laufenden Liefervertrag bleibt liegen.
    static string Room(){  // ↳ Definiert Room mit Rückgabetyp string
        const string k="cucumber";const int q=1;  // ↳ Initialisiert k mit "cucumber"
        var name=Valley.Content.Goods[k].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[k].Name
        var v=Valley.Create(263);v.F.Money=300;  // ↳ Initialisiert v mit Valley.Create(263)
        Fill(v,k,q,92);  // ↳ Ruft Fill auf
        Check(v.AddRule("store",90,2,"auto") is {Ok:false} self&&self.Message.Contains("nur vor",StringComparison.Ordinal)&&v.S.Rules==null,  // ↳ Prüft „Selbst gibt es beim Lager nicht“
            "Selbst gibt es beim Lager nicht");  // ↳ Übergibt "Selbst gibt es beim Lager nicht"
        Check(v.AddRule("store",90,2,"ask").Ok&&!v.SetRuleMode(v.FarmRules[^1].Id,"auto").Ok,"Lagerregel mit Vorschlag");  // ↳ Prüft „Lagerregel mit Vorschlag“
        string id=v.FarmRules[^1].Id;  // ↳ Initialisiert id mit v.FarmRules[^1].Id
        int n=Math.Min(v.AvailableStock(k,q),v.TransportLimit(false));  // ↳ Initialisiert n mit den kleineren Wert aus (v.AvailableStock(k,q),v.TransportLimit…
        var hand=v.Offer(v.Market.Id,k,q,n);  // ↳ Initialisiert hand mit v.Offer(v.Market.Id,k,q,n)
        Check(hand!=null&&hand.Units==n&&n>1,"Verkauf von Hand möglich");  // ↳ Prüft „Verkauf von Hand möglich“
        Check(v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"sell",Item:k,Grade:q,Cost:0} sale&&sale.Site==v.Market.Id&&  // ↳ Prüft „Verkauf vorgeschlagen wie von Hand“
            sale.Units==n&&sale.Price==hand!.Price&&sale.Text==$"{n} × {name} in Güte A auf dem Markt verkaufen für {Euro.Show(hand.Price)}"&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.RuleLog[^1] is {Act:"ask"} ask&&ask.Rule==id&&v.Player.Jobs.Count==0,"Verkauf vorgeschlagen wie von Hand");  // ↳ Ergänzt die Argumente von Check
        var offer=v.RuleOffers.Single();  // ↳ Initialisiert offer mit den eindeutigen Treffer aus v.RuleOffers
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Single()==offer,"Verkaufsvorschlag nach dem Laden");  // ↳ Prüft „Verkaufsvorschlag nach dem Laden“
        var book=v.S.Rules!;  // ↳ Initialisiert book mit v.S.Rules!
        foreach(var bad in new[]{offer with{Price=0},offer with{Grade=3},offer with{Units=0},offer with{Cost=1},offer with{Action="cook"},offer with{Item="rain"}}){  // ↳ Verarbeitet jedes bad aus new[]{offer with{Price=0},offer with{Grade…
            book.Offers![0]=bad;  // ↳ Setzt book.Offers![0] auf bad
            Check(Refused(v),"Beschädigter Verkaufsvorschlag beim Laden: "+bad);  // ↳ Prüft Refused(v)
        }  // ↳ Ende von Schleife über new[]{offer with{Price=0}…
        book.Offers![0]=offer;  // ↳ Setzt book.Offers![0] auf offer
        v.FarmRules[^1].Mode="auto";  // ↳ Setzt v.FarmRules[^1].Mode auf "auto"
        Check(Refused(v),"Lagerregel mit Selbst beim Laden");  // ↳ Prüft „Lagerregel mit Selbst beim Laden“
        v.FarmRules[^1].Mode="ask";  // ↳ Setzt v.FarmRules[^1].Mode auf "ask"
        Check(!Refused(v),"Gültiger Stand nach den Gegenproben");  // ↳ Prüft „Gültiger Stand nach den Gegenproben“

        // Beschäftigt: Nichts wird verkauft, der Vorschlag bleibt.
        decimal money=v.F.Money;int stock=v.Stock;  // ↳ Initialisiert money mit v.F.Money
        Cell? at=null;  // ↳ Initialisiert at mit null
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2)if(v.Order("hoe",new(x,z)).Ok)at=new(x,z);  // ↳ Wiederholt den Schritt, solange z<=10&&at==null
        Check(at!=null&&v.ConfirmRuleOffer("sell",v.Market.Id) is {Ok:false} busy&&busy.Message=="Schließe zuerst deine Arbeit ab."&&  // ↳ Prüft „Beschäftigt nicht verkauft“
            v.RuleOffers.Single()==offer&&v.F.Money==money&&v.Stock==stock,"Beschäftigt nicht verkauft");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.Cancel();  // ↳ Ruft v.Cancel auf
        for(int i=0;v.Busy;i++){Check(i<4000,"Abbruch endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
        Check(v.Player.Jobs.Count==0&&v.RuleOffers.Single()==offer,"Arbeit abgebrochen, Vorschlag offen");  // ↳ Prüft „Arbeit abgebrochen, Vorschlag offen“

        var yes=v.ConfirmRuleOffer("sell",v.Market.Id);  // ↳ Initialisiert yes mit v.ConfirmRuleOffer("sell",v.Market.Id)
        Check(yes.Ok&&v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"yes",Spent:0} done&&done.Deed==offer.Text&&v.Player.Jobs.Any(j=>j.Tool=="sell")&&  // ↳ Prüft yes.Ok&&v.RuleOffers.Count==0&&v…
            !v.ConfirmRuleOffer("sell",v.Market.Id).Ok,"Bestätigt über den Verkauf von Hand: "+yes.Message);  // ↳ Ergänzt die Argumente von Check
        for(int i=0;v.Busy;i++){Check(i<4000,"Verkauf endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
        Check(v.F.Money==money+offer.Price&&v.Stock==stock-n,$"Verkauft zum genannten Preis ({v.F.Money} statt {money+offer.Price})");  // ↳ Prüft v.F.Money==money+offer.Price&&v…

        // Abbruch am nächsten Tag: Fällt das Lager unter die Grenze, wird nichts ausgeführt, und zur vollen Stunde entfällt der Vorschlag.
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Initialisiert close mit v.Finish()
        Fill(v,k,q,92);  // ↳ Ruft Fill auf
        Check(v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"sell"},"Neuer Verkaufsvorschlag");  // ↳ Prüft „Neuer Verkaufsvorschlag“
        offer=v.RuleOffers.Single();  // ↳ Setzt offer auf den eindeutigen Treffer aus v.RuleOffers
        while(v.Stock*100>=90*v.Capacity){  // ↳ Wiederholt den Block, solange v.Stock*100>=90*v.Capacity
            var trade=v.Offer(v.Market.Id,k,q,v.TransportLimit(false));  // ↳ Initialisiert trade mit v.Offer(v.Market.Id,k,q,v.TransportLimit…
            Check(trade!=null,"Von Hand verkaufen");  // ↳ Prüft „Von Hand verkaufen“
            Work(v,v.Ship(trade!));  // ↳ Ruft Work auf
        }  // ↳ Ende von while-Schleife
        money=v.F.Money;stock=v.Stock;  // ↳ Setzt money auf v.F.Money
        Check(v.ConfirmRuleOffer("sell",v.Market.Id) is {Ok:false} low&&low.Message.StartsWith("Das Lager ist inzwischen zu ",StringComparison.Ordinal)&&  // ↳ Prüft „Überholter Verkauf nicht ausgeführt“
            low.Message.EndsWith("die Grenze ist 90 %. Der Vorschlag entfällt.",StringComparison.Ordinal)&&v.F.Money==money&&v.Stock==stock&&v.Player.Jobs.Count==0,  // ↳ Ruft low.Message.EndsWith auf
            "Überholter Verkauf nicht ausgeführt");  // ↳ Übergibt "Überholter Verkauf nicht ausgeführt"
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no",Spent:0} gone&&gone.Deed==offer.Text&&  // ↳ Prüft „Überholter Verkauf entfällt“
            gone.Text.StartsWith("Vorschlag entfällt: Das Lager ist inzwischen zu ",StringComparison.Ordinal),"Überholter Verkauf entfällt");  // ↳ Ruft gone.Text.StartsWith auf

        // Eigene Küche: Die Regel schlägt vor, Gurken einzukochen, über denselben Befehl wie das Fenster Einkochküche.
        var c=Valley.Create(263);c.F.Money=300;  // ↳ Initialisiert c mit Valley.Create(263)
        Check(c.Build("kitchen",new(4,3)).Ok,"Küche gebaut");  // ↳ Prüft „Küche gebaut“
        int kitchen=c.S.Workshops.Single().Id;  // ↳ Initialisiert kitchen mit c.S.Workshops.Single().Id
        var jar=Valley.Atlas.Profiles[k].Process!;  // ↳ Initialisiert jar mit Valley.Atlas.Profiles[k].Process!
        var g=Valley.Content.Goods[jar.Key];  // ↳ Initialisiert g mit Valley.Content.Goods[jar.Key]
        Fill(c,k,q,92);  // ↳ Ruft Fill auf
        Check(c.AddRule("store",90,1,"ask").Ok&&c.CheckRules()==1&&c.RuleOffers.SingleOrDefault() is {Action:"cook",Grade:q,Price:0} cook&&  // ↳ Prüft „Einkochen vorgeschlagen“
            cook.Site==kitchen&&cook.Item==jar.Key&&cook.Units==g.Count&&cook.Cost==g.Cost&&  // ↳ Verknüpft die Teilausdrücke mit ==
            cook.Text==$"{g.Count} × {name} in Güte A zu {g.Name} einkochen für {Euro.Show(g.Cost)}","Einkochen vorgeschlagen");  // ↳ Verknüpft die Teilausdrücke mit ==
        offer=c.RuleOffers.Single();  // ↳ Setzt offer auf den eindeutigen Treffer aus c.RuleOffers
        c=Reload(c);  // ↳ Setzt c auf Reload(c)
        decimal till=c.F.Money;int free=c.AvailableStock(k,q);  // ↳ Initialisiert till mit c.F.Money
        var ok=c.ConfirmRuleOffer("cook",kitchen);  // ↳ Initialisiert ok mit c.ConfirmRuleOffer("cook",kitchen)
        Check(ok.Ok&&c.RuleOffers.Count==0&&c.Player.Jobs.Any(j=>j.Tool=="cook")&&c.RuleLog[^1] is {Act:"yes"} cooked&&cooked.Spent==g.Cost,  // ↳ Prüft ok.Ok&&c.RuleOffers.Count==0&&c…
            "Bestätigt über das Einkochen: "+ok.Message);  // ↳ Übergibt "Bestätigt über das Einkochen: "+ok…
        for(int i=0;c.Busy;i++){Check(i<4000,"Einkochen endet nicht");c.Advance(.4);}  // ↳ Wiederholt den Schritt, solange c.Busy
        Check(c.F.Kitchen.Count==1&&c.F.Kitchen[0].K==jar.Key&&c.F.Money==till-g.Cost&&c.AvailableStock(k,q)==free-g.Count,"Glas am Herd");  // ↳ Prüft „Glas am Herd“

        // Liefervertrag über dieselbe Ware in dieser Güte: Die Regel meldet sich, schlägt aber nichts dafür vor.
        var d=Valley.Create(263);d.F.Money=300;  // ↳ Initialisiert d mit Valley.Create(263)
        var terms=d.DealQuote(k);  // ↳ Initialisiert terms mit d.DealQuote(k)
        Check(terms.Grade<=q&&d.SignDeal(terms).Ok,"Liefervertrag über "+name);  // ↳ Prüft terms.Grade<=q&&d.SignDeal(terms…
        Fill(d,k,q,92);  // ↳ Ruft Fill auf
        Check(d.AddRule("store",90,1,"ask").Ok&&d.CheckRules()==1&&d.RuleOffers.Count==0&&d.RuleLog[^1].Act==null,"Vertragsware bleibt liegen");  // ↳ Prüft „Vertragsware bleibt liegen“
        return "volles Lager schlägt Verkauf zum Preis von Hand oder Einkochen vor, nie selbst, überholt entfallen, Vertragsware bleibt";  // ↳ Liefert "volles Lager schlägt Verkauf zum Preis…
    }  // ↳ Ende von Room

    // Saatvorrat mit Handlung: Die Regel setzt die Saat der Kultur auf den meisten Beeten bis zu ihrer Grenze auf die
    // Einkaufsliste des Fachmarkts, als Vorschlag oder selbst. Gekauft wird dabei nichts. Steht die Menge schon auf der
    // Liste oder wächst nichts, bleibt es bei der Meldung.
    // Abbruch: Ein Vorschlag, dessen Auslöser nicht mehr zutrifft, wird nicht ausgeführt und entfällt zur nächsten vollen Stunde.
    static string Stale()  // ↳ Definiert Stale mit Rückgabetyp string
    {  // ↳ Beginn von Stale
        var v=Valley.Create(264);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(264)
        Cell? at=null;  // ↳ Initialisiert at mit null
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=10&&at==null
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);at=c;  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(at!=null,"Kein Beet für den Abbruch");  // ↳ Prüft „Kein Beet für den Abbruch“
        Work(v,v.Order("sow",at!.Value,"radish"));  // ↳ Ruft Work auf
        var bed=v.F.Find(v.At(at.Value)!.Id)!;  // ↳ Initialisiert bed mit v.F.Find(v.At(at.Value)!.Id)!
        int wet=v.Game.Moisture(bed),limit=Math.Clamp(wet+5,5,95);  // ↳ Legt wet, limit vom Typ int an
        Check(wet<limit,$"Beet zu feucht für die Probe ({wet} %)");  // ↳ Prüft wet<limit
        Check(v.AddRule("dry",limit,1,"ask").Ok&&v.CheckRules()==1,"Gießregel meldet sich");  // ↳ Prüft „Gießregel meldet sich“
        var offer=v.RuleOffers.SingleOrDefault();  // ↳ Initialisiert offer mit v.RuleOffers.SingleOrDefault()
        Check(offer is {Action:"water"}&&offer.Site==bed.Id,"Gießvorschlag");  // ↳ Prüft „Gießvorschlag“
        // Von Hand gießen, bis das Beet über der Grenze liegt. Die Bestätigung führt dann nichts mehr aus.
        for(int n=0;v.Game.Moisture(bed)<limit;n++){Check(n<6,"Gießen von Hand hebt die Feuchte nicht");Work(v,v.Order("water",at.Value));}  // ↳ Wiederholt den Schritt, solange v.Game.Moisture(bed)<limit
        int moist=v.Game.Moisture(bed),jobs=v.Player.Jobs.Count,log=v.RuleLog.Count;decimal money=v.F.Money;  // ↳ Legt moist, jobs, log vom Typ int an
        var no=v.ConfirmRuleOffer("water",bed.Id);  // ↳ Initialisiert no mit v.ConfirmRuleOffer("water",bed.Id)
        Check(!no.Ok&&no.Message==$"Beet {bed.Id} hat inzwischen {moist} % Feuchte, die Grenze ist {limit} %. Der Vorschlag entfällt."&&  // ↳ Prüft !no.Ok&&no.Message==$"Beet {bed…
            v.RuleOffers.Count==1&&v.Player.Jobs.Count==jobs&&v.RuleLog.Count==log&&v.F.Money==money,$"Überholter Gießvorschlag nicht ausgeführt: {no.Message}");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Reload(v).ConfirmRuleOffer("water",bed.Id) is {Ok:false},"Auch nach dem Laden nicht ausgeführt");  // ↳ Prüft „Auch nach dem Laden nicht ausgeführt“
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no",Spent:0} gone&&gone.Deed==offer!.Text&&gone.Site==bed.Id&&  // ↳ Prüft „Entfällt zur vollen Stunde“
            gone.Text==$"Vorschlag entfällt: Beet {bed.Id} hat inzwischen {moist} % Feuchte, die Grenze ist {limit} %.","Entfällt zur vollen Stunde");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="no","Nach dem Laden entfallen");  // ↳ Prüft „Nach dem Laden entfallen“
        // Saatvorrat: Der Vorschlag für die Einkaufsliste entfällt, wenn inzwischen genug Saat gekauft ist.
        int seeds=v.F.Seeds.Values.Sum(),want=seeds+3;  // ↳ Legt seeds, want vom Typ int an
        Check(v.AddRule("seeds",want,1,"ask").Ok&&v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"list",Item:"radish"},"Saatvorschlag");  // ↳ Prüft „Saatvorschlag“
        // Gegenprobe: Solange der Auslöser zutrifft, bleibt der Vorschlag über die volle Stunde offen.
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==1&&v.RuleLog[^1].Act=="ask","Gültiger Vorschlag bleibt offen");  // ↳ Prüft „Gültiger Vorschlag bleibt offen“
        while(v.F.Seeds.Values.Sum()<want)Work(v,v.Buy("radish",1));  // ↳ Wiederholt den Block, solange v.F.Seeds.Values.Sum()<want
        var listed=v.S.Retail?.List.ToList()??[];  // ↳ Initialisiert listed mit v.S.Retail?.List… oder ersatzweise []
        var late=v.ConfirmRuleOffer("list",0);  // ↳ Initialisiert late mit v.ConfirmRuleOffer("list",0)
        Check(!late.Ok&&late.Message.StartsWith($"Im Vorrat liegen inzwischen {v.F.Seeds.Values.Sum()} Samen, die Grenze ist {want}.",StringComparison.Ordinal)&&  // ↳ Prüft !late.Ok&&late.Message…
            (v.S.Retail?.List??[]).SequenceEqual(listed)&&v.RuleOffers.Count==1,$"Überholter Saatvorschlag nicht ausgeführt: {late.Message}");  // ↳ Ruft SequenceEqual mit listed auf
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"no"} seedGone&&seedGone.Text.StartsWith("Vorschlag entfällt: Im Vorrat liegen inzwischen",StringComparison.Ordinal),  // ↳ Prüft „Saatvorschlag entfällt“
            "Saatvorschlag entfällt");  // ↳ Übergibt "Saatvorschlag entfällt"
        return "überholte Gieß- und Saatvorschläge nicht ausgeführt und zur vollen Stunde mit Eintrag entfallen, gültige bleiben";  // ↳ Liefert "überholte Gieß- und Saatvorschläge nicht…
    }  // ↳ Ende von Stale

    static string SeedList(){  // ↳ Definiert SeedList mit Rückgabetyp string
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.AddRule("seeds",10,1,"ask").Ok&&v.FarmRules[0].Mode=="ask","Saatregel mit Vorschlag");  // ↳ Prüft „Saatregel mit Vorschlag“
        foreach(var k in v.F.Seeds.Keys.ToList())v.F.Seeds[k]=0;  // ↳ Verarbeitet jedes k aus v.F.Seeds.Keys.ToList()
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleLog.Count==1&&v.RuleLog[0].Act==null&&v.RuleOffers.Count==0,"Ohne Beet nur die Meldung");  // ↳ Prüft „Ohne Beet nur die Meldung“
        // Zwei Beete Radieschen, eines Möhren: Die Liste bekommt Radieschen.
        var sown=new List<string>();  // ↳ Initialisiert sown mit ein neues Objekt vom Typ List<string>
        for(int z=0;z<=12&&sown.Count<3;z+=2)for(int x=-2;x<=12&&sown.Count<3;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&sown.Count<3
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);  // ↳ Ruft Work auf
            string k=sown.Count<2?"radish":"carrot";  // ↳ Initialisiert k mit je nach sown.Count<2 entweder "radish" oder "carrot"
            if(v.F.Seeds.GetValueOrDefault(k)<1)Work(v,v.Buy(k,1));  // ↳ Ruft Work auf, falls v.F.Seeds.GetValueOrDefault(k)<1
            Work(v,v.Order("sow",c,k));  // ↳ Ruft Work auf
            sown.Add(k);  // ↳ Ergänzt k in sown
        }  // ↳ Ende von Zählschleife
        Check(sown.Count==3,"Drei Beete gesät");  // ↳ Prüft „Drei Beete gesät“
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Initialisiert close mit v.Finish()
        decimal money=v.F.Money;int seeds=v.F.Seeds.Values.Sum(),want=10-seeds;  // ↳ Initialisiert money mit v.F.Money
        var listBefore=v.S.Retail?.List.ToList()??[];  // ↳ Initialisiert listBefore mit v.S.Retail?.List… oder ersatzweise []
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        var offer=v.RuleOffers.SingleOrDefault()??throw new InvalidOperationException("Radieschenvorschlag fehlt");  // ↳ Erkennt einen fehlenden Vorschlag vor der Prüfung seiner Menge.
        Check(seeds<10&&offer is {Action:"list",Item:"radish",Site:0,Cost:0}&&offer.Units==Math.Clamp(want,1,Valley.RangeGoods["radish"].Shelf)&&  // ↳ Verlangt eine kostenlose Liste mit passender Saatgutmenge.
            v.RuleLog[^1].Act=="ask"&&v.RuleLog[^1].Deed==offer.Text&&  // ↳ Verknüpft die Teilausdrücke mit ==
            (v.S.Retail?.List??[]).SequenceEqual(listBefore),$"Vorschlag für Radieschen: {offer.Text}");  // ↳ Ruft SequenceEqual mit listBefore auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.RuleOffers.SingleOrDefault() is {Item:"radish"} again&&again.Units==offer.Units,"Vorschlag übersteht das Laden");  // ↳ Prüft „Vorschlag übersteht das Laden“
        var yes=v.ConfirmRuleOffer("list",0);  // ↳ Initialisiert yes mit v.ConfirmRuleOffer("list",0)
        Check(yes.Ok&&v.S.Retail!.List.Single(l=>l.Key=="radish").Units==offer.Units&&v.F.Money==money&&v.F.Seeds.Values.Sum()==seeds&&  // ↳ Prüft „Bestätigt: auf der Liste, nichts gekauft“
            v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="yes","Bestätigt: auf der Liste, nichts gekauft");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!v.ConfirmRuleOffer("list",0).Ok,"Kein zweites Bestätigen");  // ↳ Prüft „Kein zweites Bestätigen“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Setzt close auf v.Finish()
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:null,Day:var d}&&d==v.F.Day,"Steht schon auf der Liste: nur die Meldung");  // ↳ Prüft „Steht schon auf der Liste: nur die Meldung“
        // Selbst: Ist die Liste wieder leer, schreibt die Regel sie ohne Rückfrage und ohne Kosten.
        Check(v.SaveBasket(Array.Empty<BasketLine>()).Ok&&v.SetRuleMode(v.FarmRules[0].Id,"auto").Ok,"Liste geleert, Regel handelt selbst");  // ↳ Prüft „Liste geleert, Regel handelt selbst“
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Setzt close auf v.Finish()
        money=v.F.Money;  // ↳ Setzt money auf v.F.Money
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"auto",Spent:0}&&v.S.Retail!.List.Single(l=>l.Key=="radish").Units>=1&&v.F.Money==money,  // ↳ Prüft „Selbst auf die Liste, ohne Kosten“
            "Selbst auf die Liste, ohne Kosten");  // ↳ Übergibt "Selbst auf die Liste, ohne Kosten"
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.S.Retail!.List.Any(l=>l.Key=="radish"),"Liste nach dem Laden");  // ↳ Prüft „Liste nach dem Laden“
        return $"Saat für {offer.Units} Samen auf die Einkaufsliste vorgeschlagen, bestätigt und selbst gesetzt, ohne Kauf, mit Liste nur gemeldet";  // ↳ Liefert $"Saat für {offer.Units} Samen auf die…
    }  // ↳ Ende von SeedList

    // Ein voller Tag im Verlauf: Gekürzt werden nur frühere Tage. Ein Eintrag von heute, der beim Kürzen herausfiele,
    // ließe eine Regel über ihr Tageslimit melden oder über ihr Kostenlimit zahlen (Hinweis aus der Logikprüfung).
    static string FullDay(){  // ↳ Definiert FullDay mit Rückgabetyp string
        var v=Valley.Create(263);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(RuleBook.MaxLog>=RuleBook.MaxRules*3*2,"Der Verlauf fasst einen vollen Tag");  // ↳ Prüft „Der Verlauf fasst einen vollen Tag“
        var close=v.Finish();Check(close.Ok,close.Message);  // ↳ Initialisiert close mit v.Finish()
        Check(v.AddRule("cash",1000).Ok&&v.AddRule("cash",900).Ok,"Zwei Kassenregeln");  // ↳ Prüft „Zwei Kassenregeln“
        var book=v.S.Rules!;int day=v.F.Day;  // ↳ Initialisiert book mit v.S.Rules!
        for(int i=0;i<5;i++)book.Log.Add(new(day-1,600+i,"r1","Gestern",0));  // ↳ Wiederholt den Schritt, solange i<5
        // Heute: die gezählte Meldung von r1 zuerst, danach Verwerfungen, zusammen ein Eintrag weniger als ein voller Tag.
        book.Log.Add(new(day,1,"r1","Regel: früh am Tag",0));  // ↳ Ergänzt new(day,1,"r1","Regel: früh am… in book.Log
        for(int i=0;i<RuleBook.MaxRules*3*2-2;i++)book.Log.Add(new(day,2+i,"r2","Vorschlag verworfen: Beet 1 gießen.",0){Act="no",Deed="Beet 1 gießen"});  // ↳ Wiederholt den Schritt, solange i<RuleBook.MaxRules*3*2-2
        int fired=v.CheckRules();  // ↳ Initialisiert fired mit v.CheckRules()
        Check(fired==1&&book.Log.Count==RuleBook.MaxRules*3*2&&book.Log.All(e=>e.Day==day)&&book.Log[0].Text=="Regel: früh am Tag"&&  // ↳ Prüft fired==1&&book.Log.Count=…
            book.Log[^1].Rule=="r2"&&book.Log[^1].Act==null,$"Nur frühere Tage gekürzt: {fired} gemeldet, {book.Log.Count} Einträge");  // ↳ Verknüpft die Teilausdrücke mit ==
        for(int h=0;h<3;h++){v.F.Money-=10;Check(v.CheckRules()==0,"Tageslimit bleibt nach dem Kürzen");}  // ↳ Wiederholt den Schritt, solange h<3
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.RuleLog.Count==RuleBook.MaxRules*3*2&&v.CheckRules()==0,"Voller Tag nach dem Laden");  // ↳ Prüft „Voller Tag nach dem Laden“
        return "voller Tag im Verlauf ohne Verlust heutiger Einträge";  // ↳ Liefert "voller Tag im Verlauf ohne Verlust…
    }  // ↳ Ende von FullDay

    // Liefervertrag (BP-066.06): Die Regel meldet die nächste Lieferung, sobald sie in höchstens so vielen Tagen fällig ist
    // und der freie Vorrat in der Vertragsgüte nicht reicht. Ohne Vertrag, zu früh und mit genug Ware bleibt sie still.
    // Sie meldet nur und bucht nichts: Kasse, Vorrat und Vertrag bleiben unberührt.
    static void ContractFreshness(){  // ↳ Die Grenze zwischen letzter haltbarer und erster zu später Abholung im laufenden Spiel prüfen.
        const string k="tomato";int until=Valley.ShelfLife(k);  // ↳ Eine Ernte an Tag eins ist einschließlich dieser Frist haltbar.
        Valley Prepare(int extra,bool cold=false){  // ↳ Beide Abende verwenden die gleiche Ware und die echte vorlaufende Vertragsfrist.
            var v=Valley.Create(263);v.F.Money=900;int n=v.DealQuote(k).Units;  // ↳ Genug Geld für eine Kühlzelle oder die ungekürzte Ausfallstrafe.
            Stock(v,k,n);  // ↳ Freie, nach Güte geeignete Hausware.
            int depot=0;  // ↳ Nur für die Gegenprobe wird die Ernte tatsächlich gekühlt.
            if(cold){  // ↳ Die haltbare Ware ist erst nach der Rückfahrt wieder für die Abholung frei.
                Check(v.Build("shed",new(4,3)).Ok,"Kühllager für Vertragsware");depot=v.At(new(4,3))!.Id;  // ↳ Die vorhandene Logistik verwendet einen eigenen Lagerort.
                Check(v.Install(depot).Ok&&v.ConfigureCold(depot,2,200).Ok,"Aktive Kühlzelle");  // ↳ Tatsächlich gekaufte Kühlung für mehrere Nächte.
                Work(v,v.Send(v.PlanFreight(new(0,depot,n))));  // ↳ Vollständige Menge ins Außenlager bringen.
            }  // ↳ Ende der Kühlvorbereitung.
            while(v.F.Day<until+extra-Valley.DealLead)v=Night(v);  // ↳ Der Abholtermin fällt auf die Haltbarkeitsgrenze oder einen Tag später.
            Check(v.SignDeal(v.DealQuote(k,new(1,7))).Ok,"Vertrag mit fester Frist");v=Night(v);  // ↳ Die Regel wird zwei Tage vorher geprüft.
            Check(v.Deal!.Next==until+extra&&v.Deal.Next-v.F.Day==2,"Gleicher Vorlauf vor beiden Terminen");  // ↳ Unterschiedliche Hinweise dürfen nur von der haltbaren Menge abhängen.
            if(cold){  // ↳ Ohne tatsächlichen Rückweg ist der Vorrat trotz verlängerter Haltbarkeit nicht im Haus.
                Check(v.RemainingDealWeeks().Single().Evening.Stock==0&&v.Stored(depot)==n,"Kühlzelle ist kein Hausbestand");  // ↳ Keine vorweggenommene Umlagerung.
                Work(v,v.Send(v.PlanFreight(new(depot,0,n))));  // ↳ Erst die abgeschlossene Fahrt macht die längere Haltbarkeit nutzbar.
            }  // ↳ Ende der Rückfahrt.
            Check(v.AddRule("deal",2).Ok&&v.DealStock(k,1)==n,"Freier Bestand heute");return Reload(v);  // ↳ Bei gleicher Anzahl heute hängt die Antwort vom Abend ab.
        }  // ↳ Ende der gemeinsamen Hofvorbereitung.
        var timely=Prepare(0);var late=Prepare(1);var cooled=Prepare(1,true);  // ↳ Normale, überzogene und durch echte Kühlung gerettete Frist.
        Check(timely.CheckRules()==0&&cooled.CheckRules()==0,"Am letzten haltbaren Abend und nach erfolgreicher Kühlung still");  // ↳ Haltbar bis einschließlich Abholung gilt als gedeckt.
        int need=late.Deal!.Units;decimal cash=late.F.Money,fee=late.Deal.Penalty;  // ↳ Die Warnung selbst darf keine Strafe buchen.
        var spare=Reload(late);Stock(spare,k,need,2);  // ↳ Ein freier Posten besserer Güte kann die alternde Ware ersetzen.
        Check(spare.CheckRules()==0,"Frischer Ersatz höherer Güte deckt den Termin");  // ↳ Keine Meldung trotz erwarteten Verderbs eines anderen Postens.
        var sale=spare.Offer(spare.Market.Id,k,2,1)??throw new Exception("Testverkauf fehlt");  // ↳ Einen einzigen der frischen Artikel für einen anderen Abnehmer reservieren.
        Check(spare.Ship(sale).Ok&&spare.CheckRules()==1&&spare.RemainingDealWeeks()[0].Evening.Missing==1,"Reservierte Ersatzware deckt den Abend nicht");  // ↳ Keine doppelte Verplanung innerhalb der Vertragsregel.
        var growing=Reload(late);growing.F.Seeds[k]++;  // ↳ Eine mögliche Ernte verringert die sichere Hauslücke erst nach Rückkehr.
        Work(growing,growing.Order("hoe",new(0,0)));Work(growing,growing.Order("sow",new(0,0),k));  // ↳ Eigenes Beet statt einer zweiten künstlichen Lagerbuchung.
        var bed=growing.F.Tiles.Single();bed.Age=bed.Definition.Days-1;bed.Soil.Moisture=100;  // ↳ Frühe Reife vor der vereinbarten Abholung.
        Check(growing.CheckRules()==1&&growing.RuleLog.Single().Text.Contains("Erwartete Ernte"),"Ernte als ungesicherte Aussicht");  // ↳ Die noch stehende Kultur ersetzt keine freie Charge.
        NextHour(late);late=Reload(late);NextHour(late);  // ↳ Die stündliche Prüfung darf nach Laden nicht zweimal melden.
        Check(late.RuleLog is [{Act:null,Spent:0} entry]&&entry.Text.Contains($"Bis Tag {until+1} halten ohne weitere Kühlung 0 von {need}")&&  // ↳ Grund und Bezugsfrist sind im Regelverlauf nachlesbar.
            late.F.Money==cash&&late.DealStock(k,1)==need&&late.Deal is {Done:0,Missed:0},"Warnung trotz vollem Haus ohne Reservierung oder Abbuchung");  // ↳ Die Betriebsregel ist ein reiner Hinweis.
        foreach(var farm in new[]{timely,late,cooled}){  // ↳ Den tatsächlichen Abend abwarten, statt eine Zahlung aus dem Plan zu berechnen.
            while(farm.Deal!=null)Check(farm.Finish().Ok,"Tagesabschluss für Fristprobe");  // ↳ Jeweils nur ein vereinbarter Termin.
            var log=farm.F.Reports[^1].Log;  // ↳ Nur das Tagesbuch belegt eine tatsächliche Abholung.
            Check(log.Expense.GetValueOrDefault("Vertragsstrafe")== (farm==late?fee:0)&&log.Sales.GetValueOrDefault(k)==(farm==late?0:need),  // ↳ Die Strafe betrifft ausschließlich die zu späte ungekühlte Ware.
                "Abholung entspricht der Vorwarnung");  // ↳ Der letzte haltbare und der gekühlte Posten wurden vollständig übernommen.
        }  // ↳ Ende der Gegenprüfung mit tatsächlichen Abholungen.
        Console.WriteLine("OK VERTRAGSFRISCHE · letzte haltbare Nacht, Verfall, Kühlfahrt, höhere Güte, Reservierung, Ernteprognose und Laden bis zur Abholung");  // ↳ Kennzeichnet die Fristprüfung der Betriebsregel.
    }  // ↳ Ende der Haltbarkeitsprobe.

    static string Deal(){  // ↳ Definiert Deal mit Rückgabetyp string
        const string k="tomato";  // ↳ Initialisiert k mit "tomato"
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.AddRule("deal",-1).Ok&&!v.AddRule("deal",7).Ok&&!v.AddRule("deal",2,1,"ask").Ok&&!v.AddRule("deal",2,1,"auto",10).Ok,  // ↳ Prüft „Ungültige Vertragsregeln“
            "Ungültige Vertragsregeln");  // ↳ Übergibt "Ungültige Vertragsregeln"
        Check(v.AddRule("deal",2).Ok&&Valley.RuleTitle(v.FarmRules[^1])=="Vertragsware fehlt 2 Tage vorher"&&  // ↳ Prüft „Vertragsregel“
            Valley.RuleTitle(new FarmRule{Trigger="deal",Limit=0})=="Vertragsware fehlt am Liefertag"&&  // ↳ Verknüpft die Teilausdrücke mit ==
            Valley.RuleTitle(new FarmRule{Trigger="deal",Limit=1})=="Vertragsware fehlt 1 Tag vorher","Vertragsregel");  // ↳ Verknüpft die Teilausdrücke mit ==
        string id=v.FarmRules[^1].Id;  // ↳ Initialisiert id mit v.FarmRules[^1].Id
        Check(v.CheckRules()==0,"Ohne Vertrag still");  // ↳ Prüft „Ohne Vertrag still“
        var q=v.DealQuote(k);  // ↳ Initialisiert q mit v.DealQuote(k)
        Check(v.SignDeal(q).Ok&&v.Deal!.Next-v.F.Day==Valley.DealLead&&v.CheckRules()==0,"Drei Tage vor der Lieferung still");  // ↳ Prüft „Drei Tage vor der Lieferung still“
        int Today(Valley x)=>x.RuleLog.Count(e=>e.Rule==id&&e.Day==x.F.Day);  // ↳ Definiert die lokale Funktion Today
        var close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Initialisiert close mit v.Finish()
        decimal money=v.F.Money;int stock=v.DealStock(k,q.Grade),next=v.Deal!.Next;  // ↳ Initialisiert money mit v.F.Money
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        var hit=v.RuleLog.LastOrDefault(e=>e.Rule==id);  // ↳ Initialisiert hit mit v.RuleLog.LastOrDefault(e=>e.Rule==id)
        Check(v.Deal.Next-v.F.Day==2&&Today(v)==1&&hit!=null&&hit.Day==v.F.Day&&hit.Act==null&&  // ↳ Prüft v.Deal.Next-v.F.Day==2&&Today(v)…
            hit.Text.Contains($"{q.Units} {Valley.Content.Goods[k].Name}",StringComparison.Ordinal)&&hit.Text.Contains("in 2 Tagen fällig, im Vorrat liegen nur 0.",StringComparison.Ordinal),  // ↳ Sucht $"{q.Units} {Valley.Content… in hit.Text
            "Meldung zwei Tage vorher: "+hit?.Text);  // ↳ Übergibt "Meldung zwei Tage vorher: "+hit?.Text
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(Today(v)==1&&v.F.Money==money&&v.DealStock(k,q.Grade)==stock&&v.Deal.Next==next&&v.Deal.Done==0,"Ein Befund je Tag, nichts gebucht");  // ↳ Prüft „Ein Befund je Tag, nichts gebucht“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FarmRules.Single(r=>r.Id==id) is {Trigger:"deal",Limit:2}&&Today(v)==1,"Nach dem Laden gleich");  // ↳ Prüft „Nach dem Laden gleich“
        // Genug Ware in der Vertragsgüte: Die Regel schweigt am Tag vor der Lieferung.
        var lots=Valley.Content.Goods[k];  // ↳ Initialisiert lots mit Valley.Content.Goods[k]
        int most=Planting.For(lots,1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(lots,1).Yield+Valley…
        for(int n=q.Units;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
            v.F.Bag[k][q.Grade]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][q.Grade] um Math.Min(most,n)
            v.S.Lots.Add(new(v.F.Next++,k,q.Grade,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,q.Grade,Math… in v.S.Lots
        }  // ↳ Ende von Zählschleife
        close=v.Finish();Check(close.Ok,close.Message);v=Reload(v);  // ↳ Setzt close auf v.Finish()
        v.CheckRules();  // ↳ Ruft v.CheckRules auf
        Check(v.Deal!.Next-v.F.Day==1&&v.DealStock(k,q.Grade)>=q.Units&&Today(v)==0,"Mit genug Ware still");  // ↳ Prüft „Mit genug Ware still“
        var daily=Valley.Create(263);  // ↳ Dieselbe Regel muss auch aufeinanderfolgende Abholabende unterscheiden.
        Check(daily.AddRule("deal",0).Ok,"Warnung am Abholtag");  // ↳ Auch bei täglicher Lieferung zählt erst der fällige Termin.
        var first=daily.DealQuote(k,new(2,1));  // ↳ Die erste Lieferung kann noch aus dem heutigen Vorrat bedient werden.
        FarmFixtures.Stock(daily,k,first.Units);  // ↳ Ein einziger Termin ist im Lager gedeckt.
        Check(daily.SignDeal(daily.DealQuote(k,first.Schedule)).Ok,"Zwei aufeinanderfolgende Abholungen");  // ↳ Nimmt die aktualisierte Vorschau nach Einlagerung an.
        while(daily.F.Day<first.First)Check(daily.Finish().Ok,"Tage vor der ersten Abholung");  // ↳ Im Vorlauf ist noch nichts fällig.
        Check(daily.CheckRules()==0&&daily.RuleLog.Count==0&&daily.Finish().Ok,"Erste Abholung ohne Warnung");  // ↳ Vorhandene Ware vermeidet die erste Meldung.
        daily=Reload(daily);daily.CheckRules();daily.CheckRules();  // ↳ Auch die erneute Prüfung darf keine zweite Meldung erzeugen.
        Check(daily.Deal is {Done:1} active&&active.Next==daily.F.Day&&daily.RuleLog.Count==1&&daily.RuleLog[0].Day==first.Last&&  // ↳ Nur der zweite Abend ist ungedeckt.
            daily.RuleLog[0].Text.Contains("heute Abend")&&daily.Finish().Ok,"Warnung am zweiten Abholabend");  // ↳ Der Hinweis lässt den echten Abschluss unverändert zu.
        Check(daily.Deal==null&&daily.CheckRules()==0&&daily.RuleLog.Count==1,"Keine Warnung nach Ablauf");  // ↳ Ab morgen ist keine Lieferzusage mehr offen.
        return "fehlende Vertragsware zwei Tage vorher und bei täglicher Abholung am zweiten Abend gemeldet, ohne Buchung, mit genug Ware still";  // ↳ Hält den Vergleich mit der täglichen Folge fest.
    }  // ↳ Ende von Deal
    static Valley Night(Valley v){Check(v.Finish().Ok,"Nacht");v.FlushNotes();return Reload(v);}  // ↳ Definiert Night mit Rückgabetyp Valley
    // Bis zur nächsten vollen Stunde. Danach hat jede Regel genau einmal geprüft.
    static void NextHour(Valley v){int hour=(int)(v.F.Minutes/60);for(int i=0;(int)(v.F.Minutes/60)==hour&&i<400;i++)v.Advance(1);}  // ↳ Definiert die Aktion NextHour

    // Ausfall im Team: Tomke (Teilzeit) ist morgen krank. Die Regel schlägt die Aushilfe vor, die das Fenster Personal
    // vorschlägt, bucht sie bis zum Kostenlimit selbst und bucht nichts doppelt.
    // Befund vom 22.12. (Spiellogik beim Durchspielen): Eine Regel, die selbst handelt, gab bis zu ihrem Kostenlimit aus,
    // auch wenn danach Löhne, Police, Rate oder Steuern des Abends nicht mehr gedeckt waren. Jetzt zieht sie diese Beträge
    // wie das Ruhefenster vorher ab. Fehlt danach Geld, wird der Auftrag ein Vorschlag mit Betrag, Posten und Fehlbetrag,
    // den der Spieler trotzdem ausführen kann. Vlies kauft sie nur für so viele Beete, wie Kostenlimit und Kasse nach dem
    // Abend bezahlen (BP-079.01, BP-071.10). eve ist die Frostnacht der Frostprobe.
    static string Evening(byte[] eve){  // ↳ Wasserlieferung, Vertretung und Vlies, je einen Cent darunter und genau darauf.
        // Wasserlieferung: eine Schicht heute Abend, ein versichertes Beet und die erste Rate eines kleinen Kredits.
        var v=Valley.Create(1);v.F.Money=5_000;  // ↳ Genug Geld für Police, Aussaat und Kredit.
        Check(v.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&v.TakeCover().Ok,"Police vor der Aussaat");  // ↳ Kreditregeln und Ernteversicherung.
        Work(v,v.PrepareBeds([new(0,0),new(4,0),new(4,2),new(0,2)],PlotStyle.Polygon));var site=v.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Ein Beet im Freien.
        if(v.F.Seeds["radish"]<2)Work(v,v.Buy("radish",2-v.F.Seeds["radish"]));Work(v,v.Order("sow",site.At,"radish"));  // ↳ Rettich für 8 m², versichert.
        Check(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,20,2)).Ok,"Kleiner Kredit");  // ↳ Die erste Rate wäre erst in einer Woche fällig.
        Check(v.Engage("enno",Contract.Aushilfe).Ok&&v.BookShift("enno",v.F.Day,1200,120).Ok,"Enno von 20 bis 22 Uhr");  // ↳ Der Lohn fällt heute Abend an.
        var dry=v.S.Dry??=new DryLedger();dry.Rule=1;dry.Table=60;v.S.Water.Well=12m;  // ↳ Trockenzeit wie in der Probe der Handlungen: Dem Brunnen fehlen Liter.
        Check(v.AddRule("well",70,1,"auto",RuleBook.MaxBudget).Ok,"Brunnenregel selbst bis 200 €");  // ↳ Das Kostenlimit hält nichts auf.
        var start=ValleyStore.Encode(v);  // ↳ Ausgangsstand für den zweiten Versuch, gespeichert vor der vorgezogenen Rate.
        decimal due=Valley.ShiftWage(v.Employee("enno")!.Rate,120)+v.CoverPremium(v.F.Find(site.Id)!)+Tonight(v);  // ↳ Lohn, Police und Rate des Abends.
        var quote=v.WaterOffer(v.WaterOffer(1).Room);  // ↳ Lieferung bis zur Fehlmenge des Brunnens.
        Check(quote.Ok&&quote.Cost>0&&v.TaxTonight==0&&Only(v,due),$"Lieferung für {quote.Cost}, Lohn, Police und Rate {due}");  // ↳ Sonst stimmen Betrag und Posten der Meldung nicht.
        v.F.Money=due+quote.Cost-.01m;  // ↳ Ein Cent fehlt, sobald die Lieferung bezahlt ist.
        string held=$"Selbst ging es nicht: Heute Abend braucht die Kasse {Euro.Show(due)} für Löhne, Police und Rate. Mit diesem Auftrag fehlten 0,01 €.";  // ↳ Grund in der Hofpost.
        Check(v.NightBill(0)==null&&v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"delivery"} wet&&wet.Cost==quote.Cost&&  // ↳ Ohne Lieferung wäre der Abend gedeckt.
            v.RuleLog.LastOrDefault()?.Act=="ask"&&v.Notices.Any(n=>n.Text.EndsWith(held,StringComparison.Ordinal))&&v.F.Money==due+quote.Cost-.01m&&v.S.Water.Well==12m,  // ↳ Nichts geliefert, nichts bezahlt.
            "Lieferung wartet auf das Geld des Abends · "+(v.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Zeigt die Meldung, falls sie abweicht.
        Check(v.ConfirmRuleOffer("delivery",0).Ok&&v.S.Water.Well>12m&&v.F.Money==due-.01m&&v.NightBill(0) is {} bill&&bill.Contains("fehlen 0,01 €",StringComparison.Ordinal),  // ↳ Der Spieler entscheidet selbst.
            "Von Hand trotzdem geliefert, das Ruhefenster nennt den Cent");  // ↳ Wie die Kassenprognose.
        v=ValleyStore.Decode(start);Tonight(v);v.F.Money=due+quote.Cost;  // ↳ Mit dem Cent reicht es genau.
        Check(v.CheckRules()==1&&v.RuleLog.LastOrDefault() is {Act:"auto"} auto&&auto.Spent==quote.Cost&&v.F.Money==due&&v.NightBill(0)==null&&v.RuleOffers.Count==0,  // ↳ Das Geld des Abends bleibt genau.
            "Selbst geliefert, Lohn, Police und Rate bleiben gedeckt");  // ↳ Übergibt den Prüfnamen.

        // Vertretung: Tomke ist krank, Enno springt morgen ein. Den Lohn zahlt der Hof zu Schichtbeginn, also nach diesem Abend.
        var c=Valley.Create(263);c.F.Money=500;  // ↳ Derselbe Hof wie in der Probe der Vertretung.
        Check(c.Engage("tomke",Contract.Teilzeit).Ok,"Tomke eingestellt");c=Night(c);  // ↳ Tomke arbeitet ab morgen.
        var tomke=c.Employee("tomke")!;tomke.Sick=3;  // ↳ Krank bis übermorgen.
        Check(c.Engage("enno",Contract.Aushilfe).Ok&&c.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&c.AcceptFinance(c.FinancePlan(CreditAction.Borrow,20,2)).Ok&&  // ↳ Aushilfe und Kredit.
            c.SetTaxRule(true).Ok,"Enno auf Abruf, ein Kredit und Steuerpflicht");  // ↳ Mit Steuerbuch.
        Check(c.AddRule("absent",36,1,"auto",RuleBook.MaxBudget).Ok,"Ausfallregel selbst bis 200 €");  // ↳ Das Kostenlimit hält nichts auf.
        var morning=ValleyStore.Encode(c);  // ↳ Ausgangsstand für den zweiten Versuch, gespeichert vor Rate und Steuern.
        decimal bank=Tonight(c,40m);var plan=c.CoverFor(tomke)!;  // ↳ Rate und 40 € Steuern heute Abend, die Vertretung wie im Fenster Personal.
        Check(plan.Cost>0&&c.TaxTonight==40m&&Only(c,bank),$"Vertretung für {plan.Cost}, Rate und Steuern {bank}");  // ↳ Heute Abend nur Rate und Steuern.
        c.F.Money=bank+plan.Cost-.01m;  // ↳ Nach Rate und Steuern fehlte morgen früh ein Cent für den Lohn.
        string short_=$"Selbst ging es nicht: Heute Abend braucht die Kasse {Euro.Show(bank)} für Rate und Steuern. Mit diesem Auftrag fehlten 0,01 €.";  // ↳ Zwei Posten.
        Check(c.CheckRules()==1&&c.RuleOffers.SingleOrDefault() is {Action:"cover",Person:"tomke"}&&c.StandInBy(tomke)==null&&  // ↳ Noch niemand gebucht.
            c.Notices.Any(n=>n.Text.EndsWith(short_,StringComparison.Ordinal)),"Vertretung wartet auf das Geld des Abends · "+(c.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Grund in der Hofpost.
        Check(c.ConfirmRuleOffer("cover",0,"tomke").Ok&&c.StandInBy(tomke)?.Key=="enno"&&c.F.Money==bank+plan.Cost-.01m,"Von Hand trotzdem gebucht");  // ↳ Der Spieler entscheidet selbst.
        c=ValleyStore.Decode(morning);Tonight(c,40m);c.F.Money=bank+plan.Cost;  // ↳ Mit dem Cent reicht es.
        Check(c.CheckRules()==1&&c.RuleLog.LastOrDefault()?.Act=="auto"&&c.StandInBy(c.Employee("tomke")!)?.Key=="enno"&&c.RuleOffers.Count==0,"Selbst gebucht, Rate und Steuern bleiben gedeckt");  // ↳ Wie bisher.

        // Vlies: Das Kostenlimit von 9 € reicht für drei Beete, die Kasse nach der Rate nur für eines.
        var f=ValleyStore.Decode(eve);  // ↳ Die Frostnacht der Frostprobe.
        Check(f.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&f.AcceptFinance(f.FinancePlan(CreditAction.Borrow,20,2)).Ok,"Kredit vor der Frostnacht");  // ↳ Kreditregeln und Kredit.
        var loaned=ValleyStore.Encode(f);  // ↳ Ausgangsstand für beide Versuche, gespeichert vor der vorgezogenen Rate.
        decimal frostRate=Tonight(f);  // ↳ Die erste Rate heute Abend.
        Check(f.TaxTonight==0&&Only(f,frostRate),$"In der Frostnacht nur die Rate {frostRate}");  // ↳ Keine Löhne, Police, Kühlung oder Steuern.
        f.F.Money=frostRate+FrostLedger.Fee+1;  // ↳ Nach der Rate blieben 4 €.
        Check(f.AddRule("frost",1,1,"auto",9).Ok&&f.CheckRules()==1,"Frostregel selbst bis 9 €");  // ↳ Die Regel prüft sofort.
        int more=f.RuleOffers.SingleOrDefault() is {Action:"fleece"} rest&&rest.Cost==rest.Units*FrostLedger.Fee?rest.Units:0;  // ↳ Beete im Vorschlag für den Rest.
        Check(f.FleecePaid==FrostLedger.Fee&&f.F.Money==frostRate+1&&f.RuleLog.LastOrDefault()?.Act=="auto"&&more>=1,  // ↳ Ein Beet bezahlt, der Rest wird ein Vorschlag.
            $"Vlies nur so weit, wie die Kasse nach der Rate reicht · {f.FleecePaid} € gelegt, {more} Beete als Vorschlag");  // ↳ Zeigt die Lage, falls sie abweicht.
        var z=ValleyStore.Decode(loaned);Tonight(z);z.F.Money=frostRate+2;  // ↳ Nach der Rate blieben 2 €, kein Beet.
        Check(z.AddRule("frost",1,1,"auto",5).Ok&&z.CheckRules()==1&&z.FleecePaid==0&&z.F.Money==frostRate+2&&  // ↳ Nichts gelegt, nichts bezahlt.
            z.RuleOffers.SingleOrDefault() is {Action:"fleece"} all&&all.Units==more+1&&  // ↳ Der ganze Bedarf wird ein Vorschlag.
            z.Notices.Any(n=>n.Text.EndsWith($"Selbst ging es nicht: Heute Abend braucht die Kasse {Euro.Show(frostRate)} für Rate. Mit diesem Auftrag fehlten {Euro.Show(all.Cost-2)}.",StringComparison.Ordinal)),  // ↳ Grund des Abends statt Kostenlimit.
            "Ohne Geld für ein Beet der ganze Bedarf mit dem Grund des Abends · "+(z.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Zeigt die Meldung, falls sie abweicht.
        return $"OK REGELABEND · Wasserlieferung für {Euro.Show(quote.Cost)} wartet als Vorschlag, solange danach Lohn, Police und Rate von {Euro.Show(due)} offen blieben, von Hand trotzdem ausführbar, "+  // ↳ Ergebnis der Probe.
            $"mit einem Cent mehr selbst geliefert · Vertretung für {Euro.Show(plan.Cost)} erst mit Rate und Steuern von {Euro.Show(bank)} in der Kasse selbst gebucht · "+  // ↳ Fortsetzung.
            $"Vlies selbst über 1 Beet, das die Kasse nach der Rate bezahlt, {more} weitere als Vorschlag, ohne Geld für ein Beet der ganze Bedarf mit dem Grund des Abends";  // ↳ Ende der Zeile.
    }  // ↳ Ende von Evening
    // Befund vom 23.12. (Spiellogik beim Durchspielen): Eine verpasste Vertragsabholung kostet am Abend nach Löhnen und
    // Kühlstrom eine Strafe, soweit die Kasse reicht, erst danach folgen Police, Rate und Steuern (DealsAtDusk). Eine Regel,
    // die selbst handelt, rechnet sie deshalb vor der Rate mit ein. Folgt nach der Strafe nichts mehr, hält sie kein Geld
    // zurück, denn die Strafe nimmt nur, was da ist. Vor einem Kauf nennt der Kostenhinweis die Police nach Lohn und
    // Kühlstrom (BP-079.01, BP-071.10, BP-131.01).
    static string Pickup(){  // ↳ Wasserlieferung an zwei Abholabenden ohne Ware, ohne und mit Rate, dazu die Police vor einem Kauf.
        var v=Valley.Create(263);  // ↳ Derselbe Hof wie in der Probe der Hofkasse.
        Check(v.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,24m,2)).Ok,"Kredit, erste Rate an Tag 8");  // ↳ Ohne Sanierung.
        Check(v.SignDeal(v.DealQuote("radish",new(2,4))).Ok,"Radieschen-Vertrag ohne Ware im Haus");int first=v.Deal!.Next;  // ↳ Erste Abholung vor der Rate.
        while(v.F.Day<first)Check(v.Finish().Ok,"Tage bis zur ersten Abholung");  // ↳ Der erste Abholabend.
        void Dry(Valley x){var dry=x.S.Dry??=new DryLedger();dry.Rule=1;dry.Table=60;x.S.Water.Well=12m;}  // ↳ Trockenzeit wie in der Abendprobe: Dem Brunnen fehlen Liter.
        Dry(v);Check(v.AddRule("well",70,1,"auto",RuleBook.MaxBudget).Ok,"Brunnenregel selbst bis 200 €");var before=ValleyStore.Encode(v);  // ↳ Ausgangsstand für den Ratentag.
        var early=v.WaterOffer(v.WaterOffer(1).Room);v.F.Money=early.Cost;  // ↳ Nach der Lieferung bliebe nichts für die Strafe.
        Check(first<8&&v.RateOn(v.F.Day)==0&&v.EveningCosts(0).Penalty==early.Cost&&v.TaxTonight==0&&early.Cost>0&&  // ↳ Heute nur die Strafe, gedeckelt auf die Kasse.
            v.CheckRules()==1&&v.RuleLog.LastOrDefault() is {Act:"auto"} free&&free.Spent==early.Cost&&v.F.Money==0&&v.RuleOffers.Count==0,  // ↳ Selbst geliefert, die Strafe geht leer aus.
            $"Strafe allein hält die Regel nicht auf · Abholung an Tag {first} · "+(v.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Zeigt die Lage im Fehlerfall.
        // Am Ratentag: Die Strafe geht vor der Rate ab. Fehlt nach Lieferung, Strafe und Rate ein Cent, wird die Lieferung ein Vorschlag.
        v=ValleyStore.Decode(before);while(v.F.Day<8)Check(v.Finish().Ok,"Tage bis zur Rate");Dry(v);  // ↳ Zweiter Abholabend mit Rate.
        decimal rate=v.RateOn(v.F.Day),fee=v.Deal!.Penalty;var quote=v.WaterOffer(v.WaterOffer(1).Room);var start=ValleyStore.Encode(v);  // ↳ Rate, volle Strafe und Lieferung.
        Check(v.Deal.Next==8&&rate>0&&quote.Ok&&quote.Cost>0&&v.TaxTonight==0&&v.ForecastNight().Cost==0,$"Ratentag mit Abholung · Rate {rate} · Strafe {fee}");  // ↳ Ohne Steuern und Kühlstrom.
        v.F.Money=fee+rate+quote.Cost-.01m;  // ↳ Ein Cent fehlt, sobald die Lieferung bezahlt ist.
        string held=$"Selbst ging es nicht: Heute Abend braucht die Kasse {Euro.Show(fee+rate)} für Vertragsstrafe und Rate. Mit diesem Auftrag fehlten 0,01 €.";  // ↳ Grund in der Hofpost.
        Check(v.CheckRules()==1&&v.RuleOffers.SingleOrDefault() is {Action:"delivery"}&&v.Notices.Any(n=>n.Text.EndsWith(held,StringComparison.Ordinal))&&  // ↳ Die Lieferung wartet.
            v.F.Money==fee+rate+quote.Cost-.01m&&v.S.Water.Well==12m,"Lieferung wartet auf Strafe und Rate · "+(v.Notices.FirstOrDefault()?.Text??"keine Meldung"));  // ↳ Nichts geliefert, nichts bezahlt.
        v=ValleyStore.Decode(start);Dry(v);v.F.Money=fee+rate+quote.Cost;  // ↳ Mit dem Cent reicht es genau.
        Check(v.CheckRules()==1&&v.RuleLog.LastOrDefault() is {Act:"auto"} auto&&auto.Spent==quote.Cost&&v.F.Money==fee+rate&&v.NightBill(0)==null,"Selbst geliefert, Strafe und Rate gedeckt");  // ↳ Das Geld des Abends bleibt genau.
        // Police vor einem Kauf: Ohne Lohn und Kühlstrom nennt der Kostenhinweis zuerst die Police.
        var p=Valley.Create(1);p.F.Money=5_000;Check(p.TakeCover().Ok,"Police vor der Aussaat");  // ↳ Ernteversicherung wie in der Abendprobe.
        Work(p,p.PrepareBeds([new(0,0),new(4,0),new(4,2),new(0,2)],PlotStyle.Polygon));var site=p.S.Sites.Single(x=>x.Kind=="bed");  // ↳ Ein Beet im Freien.
        if(p.F.Seeds["radish"]<2)Work(p,p.Buy("radish",2-p.F.Seeds["radish"]));Work(p,p.Order("sow",site.At,"radish"));  // ↳ Rettich, versichert.
        decimal premium=p.CoverPremium(p.F.Find(site.Id)!);p.F.Money=premium+10;  // ↳ Beitrag heute Nacht und 10 € frei.
        Check(premium>0&&p.EveningCosts(0)==(0m,0m,0m,premium)&&p.ForecastNight().Cost==0&&p.SpendingRisk(10)=="Danach "+Euro.Show(premium)&&  // ↳ Bis zum Beitrag still.
            p.SpendingRisk(10.01m)=="Police heute gefährdet","Kostenhinweis vor der Police · "+p.SpendingRisk(10.01m));  // ↳ Ein Cent darüber die Police.
        return $"OK REGELABHOLUNG · Am ersten Abholabend ohne Ware liefert die Brunnenregel selbst für {Euro.Show(early.Cost)}, die Strafe nimmt nur, was bleibt · "+  // ↳ Ergebnis der Probe.
            $"am Ratentag wartet die Lieferung als Vorschlag, solange danach Strafe {Euro.Show(fee)} und Rate {Euro.Show(rate)} offen blieben, mit einem Cent mehr selbst geliefert · "+  // ↳ Fortsetzung.
            $"vor einem Kauf nennt der Kostenhinweis die Police von {Euro.Show(premium)}";  // ↳ Ende der Zeile.
    }  // ↳ Ende von Pickup
    // Zieht die erste Rate des Kredits auf heute Abend vor und legt auf Wunsch eine Abschlusszahlung des Finanzamts auf
    // heute. Ein Spielstand mit dieser Rate wäre ungültig, deshalb speichern die Proben vorher und rufen Tonight nach jedem
    // Laden erneut auf. Liefert Rate und Steuern des Abends.
    static decimal Tonight(Valley v,decimal tax=0){  // ↳ Nur für Proben, wie in der Abendprobe der Steuern.
        v.S.Finance=v.Bank with{Loan=v.Bank.Loan! with{Due=v.F.Day}};  // ↳ Die Rate ist heute fällig.
        if(tax>0)v.S.Taxes!.Open.Add(new(v.F.Year,TaxClaim.Settlement,tax,v.F.Day));  // ↳ Eine Abschlusszahlung mit Frist heute.
        return v.RateOn(v.F.Day)+v.TaxTonight;  // ↳ Wie die Bank und das Finanzamt am Abend buchen.
    }  // ↳ Ende von Tonight
    // Heute Abend ist genau due fällig: Mit due in der Kasse schweigt das Ruhefenster, mit einem Cent weniger nennt es den
    // Fehlbetrag. Kühlstrom fällt nicht an, er stünde sonst in der Meldung der Regel, aber nicht in diesem Vergleich.
    static bool Only(Valley v,decimal due){  // ↳ Prüft den Bedarf des Abends über das Ruhefenster.
        decimal cash=v.F.Money;v.F.Money=due;bool enough=v.NightBill(0)==null;v.F.Money=due-.01m;bool short_=v.NightBill(0)!=null;v.F.Money=cash;  // ↳ Kasse danach zurück.
        return enough&&short_&&v.ForecastNight().Cost==0;  // ↳ Ohne Kühlstrom.
    }  // ↳ Ende von Only

    static string Cover()  // ↳ Definiert Cover mit Rückgabetyp string
    {  // ↳ Beginn von Cover
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.Engage("tomke",Contract.Teilzeit).Ok,"Tomke eingestellt");  // ↳ Prüft „Tomke eingestellt“
        Check(!v.AddRule("absent",1).Ok&&!v.AddRule("absent",37).Ok&&!v.AddRule("absent",24,1,"auto",201).Ok,"Ungültige Ausfallregeln");  // ↳ Prüft „Ungültige Ausfallregeln“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        var tomke=v.Employee("tomke")!;tomke.Sick=3;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Check(v.Engage("enno",Contract.Aushilfe).Ok,"Enno auf Abruf");  // ↳ Prüft „Enno auf Abruf“
        var start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        var plan=v.CoverFor(tomke)!;  // ↳ Initialisiert plan mit v.CoverFor(tomke)!
        Check(plan is {Day:3,Start:480,Why:"Krank"}&&plan.Key=="enno","Vorschlag des Fensters Personal");  // ↳ Prüft „Vorschlag des Fensters Personal“

        // Melden: die Meldung nennt den Vorschlag wie das Fenster Personal.
        Check(v.AddRule("absent",36).Ok,"Ausfallregel");  // ↳ Prüft „Ausfallregel“
        NextHour(v);  // ↳ Ruft NextHour mit v auf
        var told=v.Notices.FirstOrDefault(n=>n.Text.StartsWith("Regel: Tomke Harms fehlt morgen ab 08:00 Uhr (Krank)",StringComparison.Ordinal));  // ↳ Initialisiert told mit den ersten Treffer oder den Standardwert aus v.Notices
        Check(told!=null&&told.Text.EndsWith(v.CoverNote(tomke),StringComparison.Ordinal)&&v.RuleOffers.Count==0,"Meldung mit Vorschlag · "+(told?.Text??"keine"));  // ↳ Prüft told!=null&&told.Text.EndsWith(v…

        // Vorschlagen: ein Vorschlag je Person, auch mit zwei Regeln, über Speichern und Laden.
        v=ValleyStore.Decode(start);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf ValleyStore.Decode(start)
        Check(v.AddRule("absent",36,1,"ask").Ok&&v.AddRule("absent",30,1,"ask").Ok,"Zwei Vorschlagsregeln");  // ↳ Prüft „Zwei Vorschlagsregeln“
        NextHour(v);  // ↳ Ruft NextHour mit v auf
        var offer=v.RuleOffers.SingleOrDefault();  // ↳ Initialisiert offer mit v.RuleOffers.SingleOrDefault()
        Check(offer is {Action:"cover",Site:0,Person:"tomke"}&&offer.Cost==plan.Cost&&  // ↳ Prüft offer is {Action:"cover",Site:0…
            offer.Text==$"Enno vertritt Tomke am Mi von 08:00 bis 12:00 Uhr für {Euro.Show(plan.Cost)}","Ein Vorschlag · "+(offer?.Text??"keiner"));  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Reload(v)
        Check(v.RuleOffers.Single().Person=="tomke"&&!v.ConfirmRuleOffer("cover",0).Ok,"Vorschlag nach dem Laden, nur mit Person");  // ↳ Prüft „Vorschlag nach dem Laden, nur mit Person“
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var yes=v.ConfirmRuleOffer("cover",0,"tomke");  // ↳ Initialisiert yes mit v.ConfirmRuleOffer("cover",0,"tomke")
        Check(yes.Ok&&v.StandInBy(tomke)?.Key=="enno"&&v.Employee("enno")!.Booked==new Booking(3,480,plan.Minutes)&&v.F.Money==cash&&  // ↳ Prüft yes.Ok&&v.StandInBy(tomke)?.Key=…
            v.RuleOffers.Count==0&&v.RuleLog[^1] is {Act:"yes"} done&&done.Spent==plan.Cost,"Bestätigt und gebucht · "+yes.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        int before=v.RuleLog.Count;  // ↳ Initialisiert before mit v.RuleLog.Count
        NextHour(v);  // ↳ Ruft NextHour mit v auf
        Check(v.RuleLog.Count==before&&v.RuleOffers.Count==0,"Nach der Buchung meldet sich keine Regel mehr");  // ↳ Prüft „Nach der Buchung meldet sich keine Regel mehr“

        // Selbst: unter dem Kostenlimit wird es ein Vorschlag mit Grund, darüber bucht die Regel selbst, genau einmal.
        v=ValleyStore.Decode(start);  // ↳ Setzt v auf ValleyStore.Decode(start)
        Check(v.AddRule("absent",36,1,"auto",10).Ok,"Selbst bis 10 €");  // ↳ Prüft „Selbst bis 10 €“
        NextHour(v);  // ↳ Ruft NextHour mit v auf
        Check(v.RuleOffers.Count==1&&v.Notices.Any(n=>n.Text.Contains("Selbst ging es nicht: Das Kostenlimit von 10 € für heute reicht nicht.",StringComparison.Ordinal)),  // ↳ Prüft „Zu teuer wird ein Vorschlag“
            "Zu teuer wird ein Vorschlag");  // ↳ Übergibt "Zu teuer wird ein Vorschlag"
        v=ValleyStore.Decode(start);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf ValleyStore.Decode(start)
        Check(v.AddRule("absent",36,1,"auto",100).Ok&&v.AddRule("absent",30,1,"ask").Ok,"Selbst bis 100 € und eine zweite Regel");  // ↳ Prüft „Selbst bis 100 € und eine zweite Regel“
        NextHour(v);  // ↳ Ruft NextHour mit v auf
        Check(v.StandInBy(tomke)?.Key=="enno"&&v.RuleOffers.Count==0&&v.RuleLog.Count(e=>e.Act=="auto"&&e.Spent==plan.Cost)==1&&  // ↳ Prüft „Selbst gebucht, nichts doppelt“
            v.Crew.Count(c=>c.Booked!=null)==1,"Selbst gebucht, nichts doppelt");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.StandInBy(v.Employee("tomke")!)?.Key=="enno","Nach dem Laden gebucht");  // ↳ Prüft „Nach dem Laden gebucht“

        // Ein Vertretungsvorschlag ohne Person ist ungültig.
        var damaged=ValleyStore.Decode(start);  // ↳ Initialisiert damaged mit ValleyStore.Decode(start)
        Check(damaged.AddRule("absent",36,1,"ask").Ok,"Regel für die Probe");  // ↳ Prüft „Regel für die Probe“
        NextHour(damaged);  // ↳ Ruft NextHour mit damaged auf
        damaged.S.Rules!.Offers![0]=damaged.S.Rules.Offers[0] with{Person=null};  // ↳ Setzt damaged.S.Rules!.Offers![0] auf eine Kopie von damaged.S.Rules.Offers[0] mit angepassten Werten
        bool refused=false;  // ↳ Initialisiert refused mit false
        try{ValleyStore.Encode(damaged);}catch(InvalidDataException){refused=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(refused,"Vertretung ohne Person beim Speichern abgelehnt");  // ↳ Prüft „Vertretung ohne Person beim Speichern abgelehnt“
        return "Ausfall gemeldet, als Vertretung vorgeschlagen und bestätigt, selbst gebucht bis zum Kostenlimit, nichts doppelt";  // ↳ Liefert "Ausfall gemeldet, als Vertretung…
    }  // ↳ Ende von Cover

    // Zweite Stufe: Vorschlag mit Bestätigung, selbst ausgeführt bis zum Kostenlimit, nichts doppelt.
    static void Priority(Valley v,int bed){  // ↳ Zwei Feuchteregeln am gleichen Beet mit wechselnder Prüfreihenfolge vergleichen.
        byte[] original=ValleyStore.Encode(v);  // ↳ Bei Normal darf kein neues Feld im alten Hof entstehen.
        Check(!v.SetRuleRank("r2",0).Ok&&!v.SetRuleRank("r2",7).Ok&&!v.SetRuleRank("r3",1).Ok,"Falsche Reihenfolge abgewiesen");  // ↳ Nur vorhandene Regeln und gültige Stufen ändern.
        foreach(int rank in new[]{1,2,3,5,6,4})Check(v.SetRuleRank("r2",rank).Ok,"Sechs auswählbare Stufen");  // ↳ Am Ende wieder den Ausgangszustand herstellen.
        Check(ValleyStore.Encode(v).SequenceEqual(original),"Normal erhält den alten Stand");  // ↳ Keine Zahlung oder Meldung bei der Wahl.
        Check(v.SetRuleRank("r2",1).Ok&&!v.SetRuleRank("r2",1).Ok&&v.RuleLog.Count==0,"Keine Sofortbuchung bei Sofort");  // ↳ Die Ausführung bleibt bei der Stundenprüfung.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Auch nach dem Laden geht die später angelegte Regel vor.
        Check(v.CheckRules()==2&&v.RuleOffers.Single().Rule=="r2"&&v.RuleLog[0].Rule=="r2"&&v.Player.Jobs.Count==0,"Stufe vor Anlagefolge");  // ↳ Nur ein Vorschlag trotz zweier Auslöser.
        Check(v.SetRuleRank("r2",6).Ok&&v.CheckRules()==0&&v.RuleOffers.Single().Rule=="r2","Offener Vorschlag bleibt gültig");  // ↳ Kein Austausch bereits angebotener Arbeit.
        Check(v.ConfirmRuleOffer("water",bed).Ok&&!v.ConfirmRuleOffer("water",bed).Ok&&v.Player.Jobs.Count(j=>j.Tool=="water")==1,"Eine Gabe für dasselbe Beet");  // ↳ Nur eine Reservierung nach doppelter Bestätigung.
        foreach(int rank in new[]{0,7}){  // ↳ Das Laden ungültiger Stufen verhindern.
            var bad=ValleyStore.Decode(original);bad.FarmRules[1].Rank=rank;  // ↳ Ein vorhandenes Feld muss eine echte Stufe enthalten.
            try{ValleyStore.Encode(bad);Check(false,"Ungültige Regelstufe angenommen");}catch(InvalidDataException){}  // ↳ Schon beim Speichern muss die Fachprüfung greifen.
        }  // ↳ Ende der Gegenproben.
        Console.WriteLine("OK REGELRANG · sechs Stufen, zwei Auslöser, ein Gießauftrag, offene Freigabe und Laden");  // ↳ Das Zusammenspiel der beiden Feuchteregeln getrennt ausweisen.
    }  // ↳ Ende der Stufenprüfung.
    static string Actions()  // ↳ Definiert Actions mit Rückgabetyp string
    {  // ↳ Beginn von Actions
        var v=Valley.Create(264);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(264)
        Cell? at=null;  // ↳ Initialisiert at mit null
        for(int z=0;z<=10&&at==null;z+=2)for(int x=-2;x<=10&&at==null;x+=2){  // ↳ Wiederholt den Schritt, solange z<=10&&at==null
            var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);at=c;  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(at!=null,"Kein Beet für die Handlung");  // ↳ Prüft „Kein Beet für die Handlung“
        Work(v,v.Order("sow",at!.Value,"radish"));  // ↳ Ruft Work auf
        var bed=v.F.Find(v.At(at.Value)!.Id)!;  // ↳ Initialisiert bed mit v.F.Find(v.At(at.Value)!.Id)!
        int wet=v.Game.Moisture(bed);  // ↳ Initialisiert wet mit v.Game.Moisture(bed)
        Check(wet<90,$"Beet zu feucht für die Probe ({wet} %)");  // ↳ Prüft wet<90

        Check(!v.AddRule("cash",90,1,"ask").Ok&&!v.AddRule("store",90,1,"auto").Ok&&!v.AddRule("dry",90,1,"later").Ok&&!v.AddRule("dry",90,1,"ask",5).Ok&&  // ↳ Prüft „Ungültige Arbeitsweisen abgelehnt“
            !v.AddRule("well",20,1,"auto",201).Ok&&v.S.Rules==null,"Ungültige Arbeitsweisen abgelehnt");  // ↳ Ergänzt die Argumente von Check
        Check(v.AddRule("dry",95,1,"ask").Ok&&v.AddRule("dry",90,1,"ask").Ok,"Zwei Vorschlagsregeln für dasselbe Beet");  // ↳ Prüft „Zwei Vorschlagsregeln für dasselbe Beet“
        Priority(ValleyStore.Decode(ValleyStore.Encode(v)),bed.Id);  // ↳ Die unveränderte Hofreihenfolge danach im ursprünglichen Spielstand weiterprüfen.
        Check(v.CheckRules()==2&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Rule:"r1",Action:"water"} offer&&offer.Site==bed.Id&&  // ↳ Prüft „Ein Vorschlag, kein doppelter, noch kein Auftrag“
            v.RuleLog[0].Act=="ask"&&v.RuleLog[1].Act==null&&v.Player.Jobs.Count==0,"Ein Vorschlag, kein doppelter, noch kein Auftrag");  // ↳ Verknüpft die Teilausdrücke mit ==

        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data)&&ValleyStore.Decode(data).RuleOffers.Count==1,"Vorschlag nach dem Laden");  // ↳ Prüft „Vorschlag nach dem Laden“

        Check(v.ConfirmRuleOffer("water",bed.Id).Ok&&v.RuleOffers.Count==0&&v.Player.Jobs.Count>0&&v.RuleLog[^1].Act=="yes"&&  // ↳ Prüft „Bestätigt über den Gießbefehl“
            !v.ConfirmRuleOffer("water",bed.Id).Ok,"Bestätigt über den Gießbefehl");  // ↳ Ergänzt die Argumente von Check
        for(int i=0;v.Busy;i++){Check(i<4000,"Gießen endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
        Check(v.Game.Moisture(bed)>wet,"Beet gegossen");  // ↳ Prüft „Beet gegossen“

        // Brunnen in einer Trockenzeit: 15 l fehlen, die Lieferung kostet 4,50 €.
        var d=v.S.Dry??=new DryLedger();  // ↳ Initialisiert d mit v.S.Dry??=new DryLedger()
        d.Rule=1;d.Table=60;v.S.Water.Well=12m;  // ↳ Setzt d.Rule auf 1
        var quote=v.WaterOffer(v.WaterOffer(1).Room);  // ↳ Initialisiert quote mit v.WaterOffer(v.WaterOffer(1).Room)
        Check(quote is {Ok:true,Litres:15}&&quote.Cost==4.50m,$"Wasserangebot {quote.Litres} l {quote.Cost} {quote.Reason}");  // ↳ Prüft quote is {Ok:true…
        Check(v.AddRule("well",20,2,"auto",4).Ok&&v.CheckRules()==1&&v.RuleOffers.Count==1&&v.RuleOffers[0] is {Action:"delivery",Litres:15,Cost:4.50m}&&  // ↳ Prüft „Über dem Kostenlimit nur ein Vorschlag“
            v.RuleLog[^1].Act=="ask"&&v.S.Water.Well==12m,"Über dem Kostenlimit nur ein Vorschlag");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.DropRuleOffer("delivery",0).Ok&&v.RuleOffers.Count==0&&v.RuleLog[^1].Act=="no","Vorschlag verworfen");  // ↳ Prüft „Vorschlag verworfen“
        Check(v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","auto",10).Ok&&!v.SetRuleMode("r3","ask",10).Ok,"Kostenlimit angehoben");  // ↳ Prüft „Kostenlimit angehoben“
        decimal money=v.F.Money;v.S.Water.Well=10m;  // ↳ Initialisiert money mit v.F.Money
        Check(v.CheckRules()==1&&v.RuleLog[^1] is {Act:"auto",Spent:4.50m}&&v.S.Water.Well==25m&&v.F.Money==money-4.50m&&d.Bought==15,  // ↳ Prüft „Selbst geliefert bis zum Kostenlimit“
            "Selbst geliefert bis zum Kostenlimit");  // ↳ Übergibt "Selbst geliefert bis zum Kostenlimit"
        Check(v.AddRule("well",30,1,"auto",50).Ok&&v.CheckRules()==1&&v.RuleLog[^1].Act==null&&v.F.Money==money-4.50m&&d.Bought==15,  // ↳ Prüft „Zweite Regel liefert nicht doppelt“
            "Zweite Regel liefert nicht doppelt");  // ↳ Übergibt "Zweite Regel liefert nicht doppelt"
        Check(v.CheckRules()==0&&v.RuleLog.Count(e=>e.Act=="auto")==1,"Keine Schleife");  // ↳ Prüft „Keine Schleife“
        Check(v.SetRuleMode("r1",null).Ok&&v.FarmRules[0].Mode==null,"Zurück auf Melden");  // ↳ Prüft „Zurück auf Melden“

        data=ValleyStore.Encode(v);  // ↳ Setzt data auf ValleyStore.Encode(v)
        Check(ValleyStore.Encode(ValleyStore.Decode(data)).SequenceEqual(data),"Arbeitsweisen nach dem Laden");  // ↳ Prüft „Arbeitsweisen nach dem Laden“
        v.FarmRules[0].Budget=5;  // ↳ Setzt v.FarmRules[0].Budget auf 5
        bool refused=false;  // ↳ Initialisiert refused mit false
        try{ValleyStore.Decode(ValleyStore.Encode(v));}catch(InvalidDataException){refused=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(refused,"Kostenlimit ohne eigene Handlung beim Laden");  // ↳ Prüft „Kostenlimit ohne eigene Handlung beim Laden“
        v.FarmRules[0].Budget=0;  // ↳ Setzt v.FarmRules[0].Budget auf 0
        return "Vorschlag bestätigt und verworfen · selbst geliefert bis zum Kostenlimit · nichts doppelt";  // ↳ Liefert "Vorschlag bestätigt und verworfen ·…
    }  // ↳ Ende von Actions
}  // ↳ Ende von RuleTests
