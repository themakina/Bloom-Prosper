using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class WorkforceTests  // ↳ Definiert die Klasse WorkforceTests
{  // ↳ Beginn von WorkforceTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Personal · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<30000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<30000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
    }  // ↳ Ende von Drain
    static void Until(Valley v,Func<bool> done,string what,int ticks=40000){  // ↳ Definiert die Aktion Until
        for(int i=0;i<ticks&&!done();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<ticks&&!done()
        Check(done(),what);  // ↳ Prüft done()
    }  // ↳ Ende von Until
    static void Clock(Valley v,int minute)=>Until(v,()=>v.F.Minutes>=minute,"Uhrzeit "+minute);  // ↳ Clock liefert Until(v,()=>v.F.Minutes>=minute,"Uhrzeit "…
    static decimal Wages(Valley v)=>v.F.Log.Expense.GetValueOrDefault("Löhne");  // ↳ Wages liefert v.F.Log.Expense.GetValueOrDefault("Löhne")
    static Valley Farm(int beds=6,bool dry=true,uint seed=263){  // ↳ Definiert Farm mit Rückgabetyp Valley
        var v=Valley.Create(seed);  // ↳ Die gleiche Hofanlage auch unter verschiedenen Weltzahlen vergleichen.
        v.F.Seeds["radish"]=40;  // ↳ Setzt v.F.Seeds["radish"] auf 40
        for(int i=0;i<beds;i++)Accept(v.Order("hoe",new(2*(i%6),4*(i/6))));  // ↳ Wiederholt den Schritt, solange i<beds
        Drain(v);  // ↳ Ruft Drain mit v auf
        foreach(var b in v.F.Tiles)Accept(v.Order("sow",v.By(b.Id)!.At,"radish"));  // ↳ Verarbeitet jedes b aus v.F.Tiles
        Drain(v);  // ↳ Ruft Drain mit v auf
        if(dry)foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Führt den Zweig aus, wenn dry
        v.F.Money=100;  // ↳ Setzt v.F.Money auf 100
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Farm
    static Cell At(Valley v,int bed)=>v.By(v.F.Tiles[bed].Id)!.At;  // ↳ At liefert v.By(v.F.Tiles[bed].Id)!.At

    static void ClaimOrder(Valley original){  // ↳ Zwei echte Auftragslisten trennen die Belegung eines Beetes von der Reservierung der Kanne.
        var v=Reload(original);  // ↳ Die übrige Schichtprobe ohne den zusätzlichen Auftrag weiterführen.
        int enno=v.Employee("enno")!.Body.Jobs.Single().Id;  // ↳ Der zweite Mitarbeiter jätet auf einem trockenen Beet.
        int free=v.F.Tiles.Single(t=>t.Weed&&v.StaffHolder("weed",t.Id)==null).Id;  // ↳ Ein weiteres Beet kann Tomke nach dem Gießen übernehmen.
        Accept(v.AssignStaff("tomke","weed",free));  // ↳ Die Kanne steht jetzt vor der späteren Beetbelegung in derselben Liste.
        var before=ValleyStore.Encode(v);v=ValleyStore.Decode(before);  // ↳ Die Auskünfte mit der gespeicherten Reihenfolge abfragen.
        Check(v.StaffHolder("water",free)?.Key=="tomke"&&v.StaffBlock("water",free)?.Contains("hier bereits eingeteilt (Jäten)") is true&&  // ↳ Bei derselben Person hat das Ziel Vorrang vor der früher aufgeführten Kanne.
            v.QuoteStaff("enno","water",free) is {Code:"taken",Ok:false,Reason:"Tomke Harms ist hier bereits eingeteilt."},"Ziel vor Kanne");  // ↳ Auch das Angebot muss die aktuelle Zuständigkeit nennen.
        Check(v.StaffHolder("water",enno)?.Key=="enno"&&v.StaffBlock("water",enno)?.StartsWith("Die Gießkanne ist für Tomke Harms reserviert") is true&&  // ↳ Die erste Kraft sperrt die Kanne für die Hofperson, das Beet gehört weiterhin Enno.
            v.QuoteStaff("tomke","water",enno) is {Code:"taken",Ok:false,Reason:"Enno Brandt ist hier bereits eingeteilt."},"Reihenfolge der Kräfte");  // ↳ Bei der Vergabe an Tomke ist allein das fremde Ziel ausschlaggebend.
        Check(v.StaffBlock("store",-1)?.Contains("Gießkanne") is true&&v.StaffBlock("walk",enno)==null&&  // ↳ Auch ohne Beet braucht das Umfüllen die Kanne, ein Weg bleibt dagegen frei.
            !v.Order("water",v.By(free)!.At).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Auskünfte und Ablehnung ohne Nebenwirkung");  // ↳ Erst ein erfolgreicher Auftrag darf den gespeicherten Hof ändern.
        Console.WriteLine("OK PERSONAL Belegung · Tomke gießt und jätet, Enno jätet · Ziel und Kanne nach Laden in derselben und in getrennten Auftragslisten · Weg frei und Ablehnung ohne Buchung");  // ↳ Die Prioritätsprobe unter eigenem Namen ausgeben.
    }  // ↳ Ende der Belegungsprobe.

    // Hire, book a shift, real work with one watering can, one wage, reload in between.
    static void FirstShift(){  // ↳ Definiert die Aktion FirstShift
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        v.F.Tiles[1].Weed=v.F.Tiles[4].Weed=true;  // ↳ Setzt v.F.Tiles[1].Weed auf v.F.Tiles[4].Weed=true
        Check(v.Applicants.SequenceEqual(Applicant.All.Take(6))&&v.HireBlock("niemand")!=""&&!v.Crew.Any()&&v.StaffTotals==default,"Bewerbungen");  // ↳ Zu Spielbeginn die sechs ersten Bewerbungen aus Personal.psv in ihrer Reihenfolge (BP-025.18).
        var empty=ValleyStore.Encode(v);  // ↳ Initialisiert empty mit ValleyStore.Encode(v)
        Check(!v.BookShift("tomke",v.F.Day,480,240).Ok&&!v.AssignStaff("tomke","water",v.F.Tiles[0].Id).Ok&&  // ↳ Prüft „Ablehnung ohne Einstellung schreibt Daten“
            ValleyStore.Encode(v).SequenceEqual(empty)&&v.S.Staff==null,"Ablehnung ohne Einstellung schreibt Daten");  // ↳ Ruft SequenceEqual mit empty auf
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Check(tomke.Rate==3.91m&&enno.Rate==3.34m&&!v.Engage("tomke",Contract.Teilzeit).Ok&&v.StaffTotals.Hires==2&&v.F.Money==100,"Vertrag und Stundenlohn");  // ↳ Prüft „Vertrag und Stundenlohn“
        Check(!v.BookShift("tomke",v.F.Day,480,60).Ok&&!v.BookShift("tomke",v.F.Day+2,480,240).Ok&&!v.SetRoster("tomke",21,480).Ok,"Schichtgrenzen");  // ↳ Prüft „Schichtgrenzen“
        Accept(v.BookShift("tomke",v.F.Day,300,240));Accept(v.BookShift("enno",v.F.Day,300,120));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,300…
        Check(!v.BookShift("enno",v.F.Day,300,120).Ok&&v.F.Money==100&&v.Payroll.Count==0,"Buchung ohne Vorkasse");  // ↳ Prüft „Buchung ohne Vorkasse“
        int start=tomke.Booked!.Start;  // ↳ Initialisiert start mit tomke.Booked!.Start
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>v.Crew.All(w=>w.OnDuty),"Schichtbeginn");  // ↳ Ruft Until auf
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(v.F.Money==77.68m&&Wages(v)==22.32m&&v.Payroll.Count==2&&v.Payroll[0]==new WageSlip(1,"tomke",240,15.64m,"Schicht")&&  // ↳ Prüft „Lohn beim Schichtbeginn“
            v.Payroll[1]==new WageSlip(1,"enno",120,6.68m,"Schicht")&&v.StaffTotals.Shifts==2&&tomke.Until==start+240&&enno.Until==start+120,"Lohn beim Schichtbeginn");  // ↳ Verknüpft die Teilausdrücke mit ==
        // One watering can. Tomke holds it, Enno weeds instead, the owner is told why.
        var watering=tomke.Body.Jobs.Single(j=>j.Tool=="water");  // ↳ Initialisiert watering mit den eindeutigen Treffer aus tomke.Body.Jobs
        int other=v.F.Tiles.First(t=>t.Id!=watering.Id&&!t.Weed).Id;  // ↳ Initialisiert other mit v.F.Tiles.First(t=>t.Id!=watering.Id&&!t…
        var refusal=v.QuoteStaff("enno","water",other);  // ↳ Initialisiert refusal mit v.QuoteStaff("enno","water",other)
        var mine=v.Order("water",v.By(other)!.At);  // ↳ Initialisiert mine mit v.Order("water",v.By(other)!.At)
        Check(v.CanHolder==tomke&&watering.DoseLitres==0&&v.StaffKit(tomke).Contains("Gießkanne")&&  // ↳ Prüft „Gießkanne und Ausweichaufgabe“
            enno.Body.Jobs.Single().Tool=="weed"&&!v.StaffKit(enno).Any(),"Gießkanne und Ausweichaufgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!refusal.Ok&&refusal.Reason.Contains("Gießkanne ist für Tomke Harms reserviert")&&refusal.Reason.Contains("bis")&&  // ↳ Prüft „Gerätekonflikt erklärt“
            !mine.Ok&&mine.Message.Contains("Gießkanne ist für Tomke Harms reserviert")&&v.Player.Jobs.Count==0,"Gerätekonflikt erklärt");  // ↳ Ergänzt die Argumente von Check
        var hand=v.ActionsAt(other).Single(x=>x.Key=="water");  // ↳ Initialisiert hand mit den eindeutigen Treffer aus v.ActionsAt(other)
        var step=v.NextStep();  // ↳ Initialisiert step mit v.NextStep()
        Check(!hand.Ready&&hand.Reason==mine.Message&&step.Stage==StartStage.WaterWork&&step.Waiting&&  // ↳ Prüft !hand.Ready&&hand.Reason==mine…
            step.Title.Contains(tomke.Name)&&!v.Perform(other,"water").Ok&&v.CanHolder==tomke,  // ↳ Sucht tomke.Name in step.Title
            "Wegweiser und Handgriff dürfen die reservierte Kanne nicht erneut vergeben");  // ↳ Übergibt "Wegweiser und Handgriff dürfen die…
        var weeding=v.Order("weed",v.By(enno.Body.Jobs[0].Id)!.At);  // ↳ Initialisiert weeding mit v.Order("weed",v.By(enno.Body.Jobs[0].Id)!…
        Check(!weeding.Ok&&weeding.Message.Contains("Enno Brandt ist hier bereits eingeteilt"),"Doppelte Vergabe am Beet");  // ↳ Prüft „Doppelte Vergabe am Beet“
        ClaimOrder(v);  // ↳ Die unveränderte Schicht für zwei konkurrierende Ziele verwenden.
        var conflict=Reload(v);  // ↳ Prüft die Belegung in einer eigenen Kopie mit beiden laufenden Schichten.
        conflict.Player.Jobs.Add(enno.Body.Jobs.Single());  // ↳ Trägt Ennos Jätauftrag zusätzlich beim Hofbesitzer ein.
        try{ValleyStore.Encode(conflict);Check(false,"Doppeltes Beet im Spielstand angenommen");}  // ↳ Auch die gemeinsame Speicherprüfung muss die Doppelvergabe abweisen.
        catch(InvalidDataException e) when(e.Message.Contains("Personal, Schicht oder Lohnzettel")){}  // ↳ Akzeptiert nur die Ablehnung durch die Personalprüfung.
        var open=v.OpenStaffTasks();  // ↳ Initialisiert open mit v.OpenStaffTasks()
        Check(open.Count==8&&open.Count(t=>t.Holder=="Tomke Harms")==1&&open.Count(t=>t.Holder=="Enno Brandt")==2&&  // ↳ Prüft „Offene Aufgaben und Angebot“
            v.QuoteStaff("enno","feed",other).Reason.Contains("nicht mehr offen")&&  // ↳ Sucht "nicht mehr offen" in v.QuoteStaff("enno"…
            v.QuoteStaff("tomke","water",other) is {Ok:true,Cost:>0,Kit:"Gießkanne"} quote&&quote.End>quote.Start&&quote.Start>=v.F.Minutes,"Offene Aufgaben und Angebot");  // ↳ Ruft v.QuoteStaff auf
        // Halfway through a step: reload, then stop. Nothing stays reserved.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="water","Gießen beginnt");  // ↳ Ruft Until auf
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        v=ValleyStore.Decode(saved);  // ↳ Setzt v auf ValleyStore.Decode(saved)
        Check(ValleyStore.Encode(v).SequenceEqual(saved),"Neuladen ändert den Stand");  // ↳ Prüft „Neuladen ändert den Stand“
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        decimal can=v.S.Water.Can;  // ↳ Initialisiert can mit v.S.Water.Can
        Accept(v.StopStaff("tomke"));  // ↳ Prüft den Erfolg von v.StopStaff("tomke")
        Check(v.CanHolder==null&&tomke.Body.Jobs.Count==0&&!tomke.Auto&&tomke.OnDuty&&v.S.Water.Can==can&&!v.StopStaff("tomke").Ok,"Abbruch gibt die Gießkanne frei");  // ↳ Prüft „Abbruch gibt die Gießkanne frei“
        Accept(v.Order("water",v.By(other)!.At));  // ↳ Prüft den Erfolg von v.Order("water",v.By(other)!.At)
        Check(!v.QuoteStaff("tomke","water",watering.Id).Ok&&v.QuoteStaff("tomke","water",watering.Id).Reason.Contains("bei dir im Einsatz"),"Kanne beim Spieler");  // ↳ Prüft „Kanne beim Spieler“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.Game.Wet(v.F.Find(other)!)&&v.F.Money==77.68m,"Eigener Gießauftrag");  // ↳ Prüft „Eigener Gießauftrag“
        Accept(v.SetDuties("tomke",tomke.Duties,true));  // ↳ Prüft den Erfolg von v.SetDuties("tomke",tomke.Duties…
        Clock(v,start+245);  // ↳ Ruft Clock auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(!tomke.OnDuty&&!enno.OnDuty&&v.CanHolder==null&&v.WheelHolder==null&&v.F.Tiles.All(t=>v.Game.Wet(t)&&!t.Weed)&&  // ↳ Prüft „Arbeit abgeschlossen“
            v.StaffTotals.Tasks==7&&tomke.Practice["care"]>=5&&enno.Practice["care"]==2,"Arbeit abgeschlossen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Wages(v)==22.32m&&v.F.Money==77.68m&&v.Payroll.Count==2&&!v.BookShift("enno",v.F.Day,300,120).Ok&&  // ↳ Prüft „Lohn genau einmal“
            v.BookingBlock("enno",v.F.Day,300,120).Contains("hatte heute schon eine Schicht")&&v.BookShift("enno",v.F.Day+1,480,120).Ok,"Lohn genau einmal");  // ↳ Sucht "hatte heute schon eine Schicht" in v.BookingBlock("enno",v.F…
        Console.WriteLine("OK PERSONAL Erste Schicht · Einstellung, Buchung, 22,32 € Lohn einmal, Gießkanne reserviert, Abbruch, Neuladen, 7 Arbeiten");  // ↳ Gibt "OK PERSONAL Erste Schicht ·… aus
    }  // ↳ Ende von FirstShift
    static void Ripen(Valley v){  // ↳ Definiert die Aktion Ripen
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days;t.Soil.Moisture=100;}  // ↳ Verarbeitet jedes t aus v.F.Tiles
    }  // ↳ Ende von Ripen
    static int Free(Valley v,string key)=>Enumerable.Range(0,3).Sum(q=>v.AvailableStock(key,q));  // ↳ Free liefert die Summe für Enumerable.Range(0,3)
    static int Lots(Valley v,string key)=>v.S.Lots.Where(l=>l.K==key).Sum(l=>l.N);  // ↳ Lots liefert die Summe für v.S.Lots.Where(l=>l.K==key)
    static bool Told(Valley v,string part)=>v.Notices.Any(n=>n.Text.Contains(part));  // ↳ Told liefert ob es einen Treffer in v.Notices gibt
    static Valley Night(Valley v){  // ↳ Definiert Night mit Rückgabetyp Valley
        Accept(v.Finish());v.FlushNotes();  // ↳ Prüft den Erfolg von v.Finish()
        return Reload(v);  // ↳ Liefert Reload(v)
    }  // ↳ Ende von Night
    // Dictionaries keep the order of their history. The comparison of two farms must not depend on it.
    static string Canon(Valley v){  // ↳ Definiert Canon mit Rückgabetyp string
        var text=new System.Text.StringBuilder();  // ↳ Initialisiert text mit ein neues Objekt vom Typ System.Text.StringBuilder
        void Write(System.Text.Json.Nodes.JsonNode? n){  // ↳ Definiert die lokale Funktion Write
            switch(n){  // ↳ Wählt den Fall für n
                case System.Text.Json.Nodes.JsonObject o:  // ↳ Ergänzt die Deklaration von Fallunterscheidung für n
                    text.Append('{');  // ↳ Hängt '{' an text an
                    foreach(var p in o.OrderBy(p=>p.Key,StringComparer.Ordinal)){text.Append(p.Key).Append(':');Write(p.Value);text.Append(',');}  // ↳ Verarbeitet jedes p aus o.OrderBy(p=>p.Key,StringComparer.Ordinal)
                    text.Append('}');break;  // ↳ Hängt '}' an text an
                case System.Text.Json.Nodes.JsonArray a:  // ↳ Ergänzt die Deklaration von Fallunterscheidung für n
                    text.Append('[');  // ↳ Hängt '[' an text an
                    foreach(var x in a){Write(x);text.Append(',');}  // ↳ Verarbeitet jedes x aus a
                    text.Append(']');break;  // ↳ Hängt ']' an text an
                default:text.Append(n?.ToJsonString()??"null");break;  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für n
        }  // ↳ Ende von Write
        Write(System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(v.S,Data.Json)));  // ↳ Gibt System.Text.Json.Nodes.JsonNode… aus
        foreach(var p in v.S.People)text.Append('|').Append(string.Join(';',p.Road));  // ↳ Verarbeitet jedes p aus v.S.People
        return text.ToString();  // ↳ Liefert text.ToString()
    }  // ↳ Ende von Canon
    static bool OneWageADay(Valley v)=>v.Payroll.Where(p=>p.Kind is "Schicht" or "Krank" or "Urlaub")  // ↳ OneWageADay liefert v.Payroll.Where(p=>p.Kind is "Schicht" or…
        .GroupBy(p=>(p.Day,p.Who)).All(g=>g.Count()==1);  // ↳ Ergänzt die Argumente von v.Payroll.Where(p=>p.Kind is…

    // The crate decides when goods go home. The barrow is one vehicle for the whole farm.
    static void WaterDeadline(){  // ↳ Prüft die Frist der nächsten Ernte hinter einer noch nicht gefüllten Kanne.
        var shift=Farm(2);  // ↳ Zwei Beete trennen die bisherige Aufgabe von der Folgearbeit.
        shift.F.Tiles[1].Age=shift.F.Tiles[1].Definition.Days;  // ↳ Nur das zweite Beet ist erntereif.
        shift.F.Tiles[1].Soil.Moisture=100;  // ↳ Hält den Ertrag unabhängig vom Gießdienst.
        shift.S.Barrow=true;  // ↳ Die Karre soll erst durch einen passenden Ernteauftrag belegt werden.
        Accept(shift.Engage("enno",Contract.Aushilfe));  // ↳ Die Kraft darf gießen und mit der Karre ernten.
        Accept(shift.SetDuties("enno",0,false));  // ↳ Wartet zunächst auf manuelle Zuteilung.
        Accept(shift.BookShift("enno",shift.F.Day,300,120));  // ↳ Bucht eine reguläre Schicht.
        Until(shift,()=>shift.Crew.Single().OnDuty,"Schicht für die Gießfrist");  // ↳ Nutzt den tatsächlichen Schichtbeginn.
        foreach(int minutes in new[]{20,21}){  // ↳ Die Rückfahrt passt erst im zweiten Fall in die Schicht.
            var v=CheckedReload(shift,Check);  // ↳ Beginnt beide Fälle mit derselben Ausrüstung.
            v.Advance((v.Crew.Single().Until-minutes-v.F.Minutes)/Valley.ClockRate);  // ↳ Wartet bis zur gewünschten Restzeit.
            int dry=v.F.Tiles[0].Id,ripe=v.F.Tiles[1].Id;  // ↳ Die Aufträge konkurrieren nur um die Arbeitszeit.
            var water=v.QuoteStaff("enno","water",dry);  // ↳ Der zugesagte Abschluss enthält den Weg zum Brunnen.
            Accept(v.AssignStaff("enno","water",dry));  // ↳ Bindet die leere Kanne vor dem ersten Schritt.
            Accept(v.SetDuties("enno",1<<Array.IndexOf(Valley.StaffTools,"harvest"),true));  // ↳ Künftig ist nur die automatische Ernte erlaubt.
            v=CheckedReload(v,Check);  // ↳ Die manuelle Zusage gilt nach dem Wechsel weiterhin.
            var before=ValleyStore.Encode(v);  // ↳ Die Vorschau darf weder Brunnen noch Geräte verändern.
            var harvest=v.QuoteStaff("enno","harvest",ripe);  // ↳ Prüft vor dem Einfügen des Füllauftrags.
            var moving=Reload(v);  // ↳ Lässt die Ausführung den Brunnenweg selbst bestimmen.
            moving.Advance(.05/Valley.ClockRate);  // ↳ Beginnt den Weg mit einer leeren Kanne.
            Check(moving.Crew.Single().Body.Jobs[0].Tool=="fill","Füllweg beim Arbeitsbeginn");  // ↳ Belegt den tatsächlich erforderlichen Umweg.
            var underway=moving.QuoteStaff("enno","harvest",ripe);  // ↳ Enthält den bereits eingereihten Brunnenweg genau einmal.
            Check(v.CanHolder==v.Crew.Single()&&v.WheelHolder==null&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert keine Reservierung");  // ↳ Nur die Kanne war vorgemerkt.
            if(minutes==20){  // ↳ Ernte samt Rückfahrt ist zu spät.
                Check(underway.Code=="time"&&!v.AssignStaff("enno","harvest",ripe).Ok&&harvest.Code=="time"&&  // ↳ Die Vergabe darf nicht vom ersten Zeitschritt abhängen.
                    before.SequenceEqual(ValleyStore.Encode(v)),"Zu späte Folgeernte bindet die Schubkarre vor dem Brunnenweg");  // ↳ Schützt die vorhandene Bewässerung.
            }else{  // ↳ Eine Minute mehr erlaubt die Ernte.
                Check(harvest.Ok&&underway.Ok&&Math.Abs(harvest.Start-water.End)<1e-6&&Math.Abs(harvest.End-underway.End)<1e-6,  // ↳ Vergleicht Angebot und bereits begonnenen Weg.
                    "Erntebeginn folgt direkt auf das zugesagte Gießende");  // ↳ Kein fehlender oder doppelt gerechneter Umweg.
                Accept(v.AssignStaff("enno","harvest",ripe));  // ↳ Übernimmt die gerade noch passende Ernte.
                Check(v.WheelHolder==v.CanHolder&&v.WheelHolder!=null,"Kanne und Karre einmal vorgemerkt");  // ↳ Die Geräte bleiben derselben Kraft zugeteilt.
            }  // ↳ Ende des Fristvergleichs.
            v=CheckedReload(v,Check);  // ↳ Setzt die bestätigten Reservierungen nach dem Laden fort.
            v.Advance((minutes+2)/Valley.ClockRate);  // ↳ Deckt das Ende der Schicht und die Abmeldung ab.
            moving.Advance((minutes+2-.05)/Valley.ClockRate);  // ↳ Im Vergleichshof entscheidet allein die automatische Ernteeinteilung nach dem Gießen.
            foreach(var farm in new[]{v,moving}){  // ↳ Vergleicht manuelle und automatische Folgevergabe am selben Schichtende.
                Check(!farm.Crew.Single().OnDuty&&farm.CanHolder==null&&farm.WheelHolder==null&&farm.Game.Wet(farm.F.Find(dry)!)&&  // ↳ Die ursprüngliche Gießarbeit ist in beiden Fällen abgeschlossen.
                    Free(farm,"radish")==minutes-20&&farm.F.Find(ripe)!.Ready==(minutes==20),"Ernte, Kanne und Karre nach der Schicht");  // ↳ Nur der pünktliche Auftrag brachte die Ernte ans Haus.
                Check(farm.S.Water.Total==moving.S.Water.Total&&farm.S.Water.Well+farm.S.Water.Can+farm.S.Water.Total==  // ↳ Beide Wege verwenden dieselbe Menge ohne Verluste.
                    shift.S.Water.Well+shift.S.Water.Can+shift.S.Water.Total,"Wasserbilanz bei Zuständigkeitswechsel");  // ↳ Schließt Wasserverbrauch durch die Auskunft aus.
            }  // ↳ Ende des Vergleichs.
        }  // ↳ Ende der beiden Restzeiten.
        Console.WriteLine("OK GIESSFRIST · manuell gießen, danach automatisch ernten, Brunnenweg vor und nach Laden einmal berücksichtigt, Ernte mit Rückfahrt bei 20 Minuten gesperrt und bei 21 möglich");  // ↳ Zeigt die geprüfte Zeitgrenze.
    }  // ↳ Ende der Fristprobe.

    static void StaffReturn(){  // ↳ Ein einziger Heimweg gehört zur wirklich getragenen Ernte.
        var v=Farm(2,false);Ripen(v);  // ↳ Zwei reife Beete ermöglichen eine Folgearbeit während des Heimwegs.
        v.F.Money+=Valley.BarrowPrice;Accept(v.BuyBarrow());  // ↳ Die Karre bleibt bis zur Einlagerung belegt.
        Accept(v.Engage("enno",Contract.Aushilfe));Accept(v.SetDuties("enno",0,false));  // ↳ Keine unbestellte zweite Ernte.
        Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Der Lohn fällt nur einmal an.
        Worker Enno()=>v.Employee("enno")!;  // ↳ Nach jedem Laden den aktuellen Träger abfragen.
        Until(v,()=>Enno().OnDuty,"Dienst für die Heimwegprobe");  // ↳ Enno ist am Haus und hat noch keine Ware.
        int practice=Enno().Practice["trade"];  // ↳ Nur das Abladen einer echten Ernte darf Handelspraxis bringen.
        var idle=CheckedReload(v,Check);  // ↳ Den leeren Ausgangszustand für die Gegenprobe sichern.
        Accept(v.AssignStaff("enno","harvest",v.F.Tiles[0].Id));  // ↳ Das erste Beet einzeln abernten lassen.
        Until(v,()=>Enno().Body.Jobs is [{Tool:"deliver"}]&&Enno().Body.Next!=null,"Heimfahrt mit Ernte");  // ↳ Tatsächlichen Transport zwischen zwei Schritten beobachten.
        v=CheckedReload(v,Check);  // ↳ Während der Fahrt bleibt dieselbe Charge vorgemerkt.
        var route=Enno().Body.Jobs.Single();  // ↳ Der Auftrag stammt vom regulären Rücktransport.
        Check(v.LoadUnits(Enno())==1&&Free(v,"radish")==0&&v.WheelHolder==Enno()&&Enno().Practice["trade"]==practice,"Verfügbarkeit auf dem Heimweg");  // ↳ Unterwegs gibt es noch keine Praxis.
        Accept(v.AssignStaff("enno","harvest",v.F.Tiles[1].Id));  // ↳ Eine neue Ernte darf hinter dem laufenden Heimweg stehen.
        v=CheckedReload(v,Check);  // ↳ Die neue Arbeit darf die erste Einlagerung nicht verdrängen.
        Check(Enno().Body.Jobs is [{Tool:"deliver"},{Tool:"harvest"}],"Zweite Ernte erst nach Einlagerung");  // ↳ Die Reihenfolge muss erhalten bleiben.
        var extra=Reload(v);extra.Crew.Single().Body.Jobs.Add(route);  // ↳ Ein zweiter Heimweg hinter der neuen Ernte wäre eine vorweggenommene Fahrt.
        var misplaced=Reload(v);misplaced.Crew.Single().Body.Jobs.Reverse();misplaced.Crew.Single().Way.Clear();  // ↳ Nur die Aufgabenfolge prüfen, ohne eine veraltete Route als Sperrgrund.
        Accept(v.StopStaff("enno"));v=CheckedReload(v,Check);  // ↳ Beim Abbruch darf die bereits erarbeitete Ladung nicht verloren gehen.
        Check(Enno().Body.Jobs is [{Tool:"deliver"}]&&v.WheelHolder==Enno(),"Abbruch muss den Heimweg erhalten");  // ↳ Nur die zweite Ernte entfällt.
        Accept(v.SendHome("enno"));v=CheckedReload(v,Check);  // ↳ Die Schicht endet vor dem Abladen.
        Until(v,()=>Enno().Body.Work>0,"Abladen nach Dienstende");v=CheckedReload(v,Check);  // ↳ Auch der begonnene Arbeitsschritt am Haus muss ladbar bleiben.
        Until(v,()=>!Enno().OnDuty,"Abschluss des Heimwegs");v=CheckedReload(v,Check);  // ↳ Die Rückkehr vollständig abrechnen.
        Check(v.WheelHolder==null&&Enno().Load==null&&Free(v,"radish")==1&&v.F.Tiles.Count(t=>t.Ready)==1&&  // ↳ Die zweite Ernte bleibt stehen.
            Enno().Practice["trade"]==practice+1&&v.Payroll.Count==1,"Ein Heimweg, eine Praxis, ein Lohn");  // ↳ Kein doppelter Ertrag aus Abbruch und Schichtende.
        idle.Crew.Single().Body.Jobs.Add(route);  // ↳ Derselbe Hausauftrag ohne jede Ladung muss beim Speichern scheitern.
        try{  // ↳ Im Fehlerfall zeigen, ob die leere Fahrt sogar Praxis einbringt.
            var empty=Reload(idle);empty.Advance(2);  // ↳ Am Haus reicht die Zeit für das vollständige Abladen.
            Check(false,$"Leerer Heimweg angenommen, Handelspraxis {practice} auf {empty.Crew.Single().Practice["trade"]}");  // ↳ Auch ohne Praxisgewinn wäre die leere Fahrt unzulässig.
        }catch(InvalidDataException e) when(e.Message.Contains("Personal, Schicht oder Lohnzettel")){}  // ↳ Nur die erwartete Ablehnung der Personalprüfung zählt.
        RejectStaff(extra,"Doppelter Heimweg mit derselben Ladung angenommen");  // ↳ Auch eine echte Charge deckt keine zweite Fahrt.
        RejectStaff(misplaced,"Heimweg erst hinter einer anderen Arbeit angenommen");  // ↳ Der Rückweg wird erst bei Bedarf an erster Stelle erzeugt.
        Console.WriteLine("OK PERSONALHEIMWEG · eine Ernte, ein Praxispunkt, Laden bei Fahrt und Abladen, Abbruch und Schichtende, leere, doppelte und nachgestellte Heimwege abgewiesen");  // ↳ Dieser Beleg ist von der Prüfung des letzten Lagerplatzes getrennt.
    }  // ↳ Ende der Heimwegprobe.
    static void LastSlot(){  // ↳ Zwei Ernteaufträge konkurrieren um den letzten Lagerplatz.
        var v=Farm(2,false);  // ↳ Beginnt mit zwei selbst angelegten Beeten.
        Ripen(v);  // ↳ Jedes Beet liefert ein Radieschen.
        v.F.Money+=Valley.BarrowPrice;  // ↳ Ergänzt das Startbudget um den Kaufpreis der Karre.
        Accept(v.BuyBarrow());  // ↳ Die Schubkarre darf erst nach der Rückkehr frei werden.
        Stock(v,"carrot",v.Capacity-v.Stock-1);  // ↳ Belegt das Lager bis auf ein Stück.
        Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Wählt eine Kraft mit Schubkarrenberechtigung.
        Accept(v.SetDuties("enno",0,false));  // ↳ Vermeidet weitere Aufträge nach der Übergabe.
        Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Lässt ausreichend Zeit für den Rücktransport.
        Worker Holder()=>v.Employee("enno")!;  // ↳ Liest die aktuelle Instanz auch nach dem Laden.
        Until(v,()=>Holder().OnDuty,"Schicht für den letzten Lagerplatz");  // ↳ Beginnt während einer regulären Schicht.
        Accept(v.Order("harvest",At(v,0)));  // ↳ Nimmt zuerst die erste Ernte auf.
        Accept(v.Order("harvest",At(v,1)));  // ↳ Das Lager reicht nicht mehr für das zweite Beet.
        Accept(v.HandOver("enno"));  // ↳ Übergibt beide Einzelaufträge vor Beginn.
        Check(v.WheelHolder==Holder()&&Holder().Body.Jobs.Count==2&&!v.Busy,"Beide Ernten mit Schubkarre übergeben");  // ↳ Prüft die tatsächlich zustande gekommene Konkurrenz.
        Until(v,()=>v.LoadUnits(Holder())==1&&!Holder().Body.Jobs.Any(j=>j.Tool=="harvest"),"Zweiter Ernteauftrag entfällt");  // ↳ Wartet auf die Ablehnung wegen Platzmangels.
        Check(Holder().Body.Jobs is [{Tool:"deliver"}],"Volles Lager lässt die Schubkarre ohne Heimweg stehen");  // ↳ Die bereits geerntete Ware muss zum Haus.
        v=CheckedReload(v,Check);  // ↳ Setzt die Rückkehr aus dem Speicherstand fort.
        Check(v.Stock==v.Capacity&&Free(v,"radish")==0&&v.F.Tiles.Count(t=>t.Ready)==1&&v.WheelHolder==Holder()&&v.LoadLimit==Valley.HandLimit,  // ↳ Schützt Ernte und Fahrzeug bis zur tatsächlichen Einlagerung.
            "Beladene Schubkarre vor der Rückkehr");  // ↳ Ein Beet bleibt erntereif.
        var closing=CheckedReload(v,Check);  // ↳ Beendet in einer unabhängigen Fortsetzung den Dienst vor der Einlagerung.
        Accept(closing.SendHome("enno"));  // ↳ Kürzt die laufende Schicht mit Ladung.
        closing=CheckedReload(closing,Check);  // ↳ Lädt den bereits beschlossenen Feierabend.
        Until(closing,()=>!closing.Crew.Single().OnDuty,"Rückkehr bei vorzeitigem Schichtende");  // ↳ Die Ladung muss auch jetzt zuerst ans Haus.
        Check(closing.WheelHolder==null&&Free(closing,"radish")==1&&closing.Stock==closing.Capacity&&closing.Payroll.Count==1,  // ↳ Keine doppelte Einlagerung oder Lohnzahlung.
            "Schichtende mit letztem Lagerplatz");  // ↳ Ordnet mögliche Fehler der verkürzten Schicht zu.
        Holder().Body.Jobs.Clear();  // ↳ Stellt den früher möglichen Speicherstand mit Ladung ohne Folgeauftrag nach.
        v=CheckedReload(v,Check);  // ↳ Darf diesen Altstand weiterhin laden.
        v.Advance(.05/Valley.ClockRate);  // ↳ Prüft die Wiederaufnahme bei der ersten Fortschreibung.
        Check(Holder().Body.Jobs is [{Tool:"deliver"}]&&v.WheelHolder==Holder()&&Free(v,"radish")==0,"Heimweg im Altstand wiederhergestellt");  // ↳ Keine vorzeitige Warenfreigabe.
        Until(v,()=>v.WheelHolder==null,"Schubkarre nach Rücktransport frei");  // ↳ Erwartet die Rückgabe während der Schicht.
        Check(Holder().OnDuty&&v.Stock==v.Capacity&&Free(v,"radish")==1&&v.F.Tiles.Count(t=>t.Ready)==1&&v.LoadLimit==Valley.BarrowLimit,  // ↳ Verhindert doppelten Ertrag und ein Warten bis Dienstende.
            "Erste Ernte noch im Dienst genau einmal eingelagert");  // ↳ Die Schubkarre ist jetzt wieder nutzbar.
        Console.WriteLine("OK ERNTERÜCKWEG · zwei Aufträge für einen Lagerplatz, eine Ernte im Haus, ein Beet reif und Schubkarre nach Laden noch im Dienst zurück");  // ↳ Belegt das Ende der Rückfahrt.
    }  // ↳ Ende der Konkurrenzprobe.

    static void HarvestRun(){  // ↳ Definiert die Aktion HarvestRun
        static (int peak,int runs,Valley v) Day(bool barrow,bool reload){  // ↳ Definiert die lokale Funktion Day
            var v=Farm(10,false);  // ↳ Initialisiert v mit Farm(10,false)
            Ripen(v);  // ↳ Ruft Ripen mit v auf
            v.S.Barrow=barrow;  // ↳ Setzt v.S.Barrow auf barrow
            Check(v.LoadLimit==(barrow?Valley.BarrowLimit:Valley.HandLimit),"Tragkraft");  // ↳ Prüft „Tragkraft“
            Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("enno",Contract…
            Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Prüft den Erfolg von v.BookShift("enno",v.F.Day,300…
            bool checkedLoad=false;  // ↳ Auch bei veränderten Zeitschritten darf der Grenzfall nicht unbemerkt fehlen.
            int peak=0,runs=0,last=0;bool saved=false;  // ↳ Legt peak, runs, last vom Typ int an
            for(int i=0;i<20000;i++){  // ↳ Wiederholt den Schritt, solange i<20000
                var enno=v.Employee("enno")!;  // ↳ Initialisiert enno mit v.Employee("enno")!
                int n=v.LoadUnits(enno);  // ↳ Initialisiert n mit v.LoadUnits(enno)
                if(n>0){  // ↳ Führt den Zweig aus, wenn n>0
                    // Goods in the crate hold their place in the store and are not for sale yet.
                    Check(Free(v,"radish")==Lots(v,"radish")-n&&v.Stock==Lots(v,"radish"),"Ware in der Erntekiste");  // ↳ Prüft „Ware in der Erntekiste“
                    Check((v.WheelHolder==enno)==barrow&&v.LoadLimit==Valley.HandLimit&&  // ↳ Prüft „Schubkarre im Einsatz“
                        v.StaffKit(enno).Contains("Schubkarre")==barrow,"Schubkarre im Einsatz");  // ↳ Verknüpft die Teilausdrücke mit ==
                }  // ↳ Ende von Bedingung n>0
                if(!reload&&n!=last&&n==(barrow?9:8)){  // ↳ Nutzt die erste echte Überladung der Handkiste und genau ihre erlaubte Obergrenze.
                    checkedLoad=true;var valid=CheckedReload(v,Check);var carrier=valid.Employee("enno")!;  // ↳ Die gültige Fahrt muss bytegleich ladbar sein.
                    Check(valid.LoadUnits(carrier)==n&&carrier.Wheel==barrow&&LogicAudit.CheckCarrier(valid,false),"Gültige Tragkraft nach Laden");  // ↳ Acht von Hand und neun auf der Karre bleiben erlaubt.
                    if(barrow){  // ↳ Ändert genau eine Angabe auf der getrennten Kopie der laufenden Ernte.
                        var stopped=Reload(valid);var stop=stopped.StopStaff("enno");  // ↳ Nur noch offene Ernteaufträge abbrechen, während neun Stück auf der Karre liegen.
                        Check(stop.Ok&&stop.Message.Contains("Schubkarre bleibt")&&stopped.WheelHolder!=null,"Rücktransport bleibt sichtbar belegt");  // ↳ Verhindert eine irreführende Freigabe.
                        carrier.Wheel=false;  // ↳ In der zweiten Kopie nur die Karre entziehen.
                        bool found=LogicAudit.CheckCarrier(valid,true);  // ↳ Die laufende Belegungsprüfung darf die zusätzliche Last nicht übersehen.
                        RejectStaff(valid,"Neun Radieschen ohne Schubkarre gespeichert");  // ↳ Auch die unabhängige Speicherprüfung muss die Fahrt blockieren.
                        Check(found,"Logikprüfung übersieht die überladene Erntekiste");  // ↳ Eine reine Speichersperre genügt nicht.
                    }  // ↳ Ende der veränderten Fahrt.
                }  // ↳ Der ursprüngliche Hof fährt ohne Eingriff weiter.
                if(last>0&&n==0)runs++;  // ↳ Erhöht runs um eins, falls last>0&&n==0
                peak=Math.Max(peak,n);last=n;  // ↳ Setzt peak auf den größeren Wert aus (peak,n)
                if(reload&&!saved&&n>=3&&enno.Body.Next!=null){v=Reload(v);saved=true;}  // ↳ Führt den Zweig aus, wenn reload&&!saved&&n>=3&&enno.Body.Next!…
                if(enno.Seen==v.F.Day&&(!enno.OnDuty||n==0&&!v.F.Tiles.Any(t=>t.Ready)&&enno.Body.Jobs.Count==0))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls enno.Seen==v.F.Day&&(!enno.OnDuty||n=…
                v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
            }  // ↳ Ende von Zählschleife
            Check(reload||checkedLoad,"Grenzladung während der Ernte erreicht");  // ↳ Die Fahrt mit Zwischenladen hat ihren eigenen Vergleich.
            Check(!reload||saved,"Zwischenstand mit Ladung");  // ↳ Prüft „Zwischenstand mit Ladung“
            return (peak,runs,v);  // ↳ Liefert (peak,runs,v)
        }  // ↳ Ende von Day
        var hand=Day(false,false);var cart=Day(true,false);var again=Day(true,true);  // ↳ Initialisiert hand mit Day(false,false)
        Check(hand.peak==8&&hand.runs==2&&cart.peak==10&&cart.runs==1&&hand.v.F.Minutes>cart.v.F.Minutes,  // ↳ Prüft hand.peak==8&&hand.runs==2&&cart…
            $"Erntekiste {hand.peak}/{hand.runs} · Schubkarre {cart.peak}/{cart.runs}");  // ↳ Übergibt $"Erntekiste {hand.peak}/{hand.runs} ·…
        Check(Free(hand.v,"radish")==10&&Free(cart.v,"radish")==10&&cart.v.WheelHolder==null&&  // ↳ Prüft „Ernte eingelagert, Schubkarre zurück“
            cart.v.LoadLimit==Valley.BarrowLimit&&cart.v.StaffTotals.Tasks==10,"Ernte eingelagert, Schubkarre zurück");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK TRAGKRAFT · Acht Radieschen von Hand, neun auf der Schubkarre, fehlende Karre in Logik und Speicher abgewiesen");  // ↳ Beide Erntewege haben ihre geplante Höchstladung erreicht.
        Check(ValleyStore.Encode(cart.v).SequenceEqual(ValleyStore.Encode(again.v)),"Neuladen mit Ladung ändert den Ablauf");  // ↳ Prüft „Neuladen mit Ladung ändert den Ablauf“

        // The shift ends early with goods in the barrow. They still go home, the rest stays in the bed.
        var v=Farm(10,false);  // ↳ Initialisiert v mit Farm(10,false)
        Ripen(v);  // ↳ Ruft Ripen mit v auf
        v.S.Barrow=true;  // ↳ Setzt v.S.Barrow auf true
        Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("enno",Contract…
        Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Prüft den Erfolg von v.BookShift("enno",v.F.Day,300…
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>=4&&v.Employee("enno")!.Body.Work>0,"Ladung in der Schubkarre");  // ↳ Ruft Until auf
        var worker=v.Employee("enno")!;  // ↳ Initialisiert worker mit v.Employee("enno")!
        int open=v.F.Tiles.First(t=>t.Ready&&worker.Body.Jobs.All(j=>j.Id!=t.Id)).Id,room=v.Capacity-v.Stock;  // ↳ Legt open, room vom Typ int an
        v.F.House["radish"][1]+=room;  // ↳ Ergänzt v.F.House["radish"][1] um room
        var full=v.QuoteStaff("enno","harvest",open);  // ↳ Initialisiert full mit v.QuoteStaff("enno","harvest",open)
        v.F.House["radish"][1]-=room;  // ↳ Zieht room von v.F.House["radish"][1] ab
        Check(!full.Ok&&full.Reason=="Im Lager fehlt 1 Platz."&&v.QuoteStaff("enno","harvest",open) is {Ok:true,Kit:"Schubkarre"},"Volles Lager vor der Vergabe");  // ↳ Prüft „Volles Lager vor der Vergabe“
        decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
        int carried=v.LoadUnits(worker);  // ↳ Initialisiert carried mit v.LoadUnits(worker)
        Accept(v.SendHome("enno"));  // ↳ Prüft den Erfolg von v.SendHome("enno")
        Check(!v.SendHome("enno").Ok,"Schichtende doppelt");  // ↳ Prüft „Schichtende doppelt“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>!v.Employee("enno")!.OnDuty,"Schichtende mit Ladung");  // ↳ Ruft Until auf
        worker=v.Employee("enno")!;  // ↳ Setzt worker auf v.Employee("enno")!
        Check(worker.Load==null&&v.WheelHolder==null&&v.LoadLimit==Valley.BarrowLimit&&Free(v,"radish")==carried+1&&  // ↳ Prüft „Vorzeitiges Schichtende“
            v.F.Tiles.Count(t=>t.Ready)==10-carried-1&&v.F.Money==money&&v.Payroll.Count==1&&Told(v,v.ShiftText("schichtende",worker))&&v.ShiftText("schichtende",worker).Contains("Enno Brandt"),  // ↳ Schichtende mit dem Satz des Tages und dem Namen (BP-137.03)
            "Vorzeitiges Schichtende");  // ↳ Übergibt "Vorzeitiges Schichtende"
        Console.WriteLine("OK PERSONAL Ernte · Erntekiste 8 Stück mit 2 Wegen, Schubkarre 10 Stück mit 1 Weg, Ware erst am Haus verkäuflich, Schichtende mit Ladung, Neuladen gleich");  // ↳ Gibt "OK PERSONAL Ernte · Erntekiste… aus
    }  // ↳ Ende von HarvestRun

    // One leaves, the other takes over. No bed is done twice and nobody is paid twice.
    static void ShiftChange(){  // ↳ Definiert die Aktion ShiftChange
        var v=Farm(12);  // ↳ Initialisiert v mit Farm(12)
        foreach(int i in (int[])[1,4,7,10])v.F.Tiles[i].Weed=true;  // ↳ Verarbeitet jedes i aus (int[])[1,4,7,10]
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,false));Accept(v.SetDuties("enno",v.Employee("enno")!.Duties,false));  // ↳ Prüft den Erfolg von v.SetDuties("tomke",v.Employee…
        int weedy=v.F.Tiles[1].Id;  // ↳ Initialisiert weedy mit v.F.Tiles[1].Id
        Check(v.QuoteStaff("enno","weed",weedy).Reason=="Enno ist nicht im Dienst · keine Schicht gebucht.","Verfügbarkeit ohne Buchung");  // ↳ Prüft „Verfügbarkeit ohne Buchung“
        Accept(v.BookShift("tomke",v.F.Day,300,120));Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,300…
        Until(v,()=>v.Crew.All(w=>w.OnDuty),"Schichtbeginn");  // ↳ Ruft Until auf
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        var dry=v.F.Tiles.Where(t=>!t.Weed).Take(4).Select(t=>t.Id).ToArray();  // ↳ Initialisiert dry mit ein Array aus v.F.Tiles.Where(t=>!t.Weed).Take(4).Select…
        foreach(int id in dry){  // ↳ Verarbeitet jedes id aus dry
            var assigned=v.AssignStaff("tomke","water",id);  // ↳ Initialisiert assigned mit v.AssignStaff("tomke","water",id)
            Check(assigned.Ok&&assigned.Message.Contains("Lohnanteil")&&assigned.Message.Contains("Gießkanne"),"Zuteilung · "+assigned.Message);  // ↳ Prüft assigned.Ok&&assigned.Message…
        }  // ↳ Ende von Schleife über dry
        Check(v.QuoteStaff("tomke","water",dry[1]).Reason=="Bereits vorgemerkt."&&  // ↳ Prüft „Vergabe mit Gerät und Zeit“
            v.QuoteStaff("enno","water",dry[1]).Reason=="Tomke Harms ist hier bereits eingeteilt."&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.QuoteStaff("enno","water",v.F.Tiles[11].Id).Reason.StartsWith("Die Gießkanne ist für Tomke Harms reserviert, voraussichtlich bis")&&  // ↳ Ruft StartsWith auf
            tomke.Body.Jobs.Count==4&&v.StaffStatus(tomke).StartsWith("Gießen · Radieschen · Beet ")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.StaffStatus(enno).StartsWith("wartet auf Arbeit · im Dienst bis "),"Vergabe mit Gerät und Zeit");  // ↳ Ruft StartsWith auf
        Accept(v.SetDuties("enno",enno.Duties,true));  // ↳ Prüft den Erfolg von v.SetDuties("enno",enno.Duties…
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="water","Gießen beginnt");  // ↳ Ruft Until auf
        int begun=tomke.Body.Jobs[0].Id;  // ↳ Initialisiert begun mit tomke.Body.Jobs[0].Id
        Accept(v.SendHome("tomke"));  // ↳ Prüft den Erfolg von v.SendHome("tomke")
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>!v.Employee("tomke")!.OnDuty,"Schichtende im Arbeitsschritt");  // ↳ Ruft Until auf
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(v.Game.Wet(v.F.Find(begun)!)&&dry.Count(id=>v.Game.Wet(v.F.Find(id)!))==1&&v.CanHolder!=tomke&&tomke.Body.Jobs.Count==0&&  // ↳ Prüft v.Game.Wet(v.F.Find(begun)!…
            v.Payroll.Count==2&&v.F.Money==100-7.82m-10.02m,$"Begonnener Schritt endet, Rest wieder offen · {v.Game.Wet(v.F.Find(begun)!)} {dry.Count(id=>v.Game.Wet(v.F.Find(id)!))} {v.CanHolder?.Name} {tomke.Body.Jobs.Count} {v.Payroll.Count} {v.F.Money}");  // ↳ Verknüpft die Teilausdrücke mit ==
        for(int i=0;i<30000&&v.F.Tiles.Any(t=>t.Weed||!v.Game.Wet(t));i++){  // ↳ Wiederholt den Schritt, solange i<30000&&v.F.Tiles.Any(t=>t.Weed||!v.Game…
            v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
            if(i%400==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls i%400==0
        }  // ↳ Ende von Zählschleife
        tomke=v.Employee("tomke")!;enno=v.Employee("enno")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(v.F.Tiles.All(t=>!t.Weed&&v.Game.Wet(t))&&v.StaffTotals.Tasks==16&&enno.OnDuty&&v.Payroll.Count==2&&OneWageADay(v)&&  // ↳ Prüft v.F.Tiles.All(t=>!t.Weed&&v.Game…
            v.F.Money==100-7.82m-10.02m&&v.BookingBlock("tomke",v.F.Day,300,120).Contains("hatte heute schon eine Schicht"),  // ↳ Verknüpft die Teilausdrücke mit ==
            $"Übernahme · {v.StaffTotals.Tasks} Arbeiten");  // ↳ Übergibt $"Übernahme · {v.StaffTotals.Tasks}…
        Console.WriteLine("OK PERSONAL Schichtwechsel · begonnener Schritt endet, 3 Aufträge wieder offen, Enno übernimmt Gießkanne, 16 Arbeiten je einmal, 2 Lohnzettel");  // ↳ Gibt "OK PERSONAL Schichtwechsel ·… aus
    }  // ↳ Ende von ShiftChange

    // Fixed contracts: weekly plan, sick pay, paid leave, a wage that cannot be paid, severance and resignation.
    static void Contracts(){  // ↳ Definiert die Aktion Contracts
        var v=Farm(2,false);  // ↳ Initialisiert v mit Farm(2,false)
        v.F.Money=400;  // ↳ Setzt v.F.Money auf 400
        Accept(v.Engage("selma",Contract.Vollzeit));Accept(v.Engage("tomke",Contract.Teilzeit));  // ↳ Prüft den Erfolg von v.Engage("selma",Contract…
        var selma=v.Employee("selma")!;var tomke=v.Employee("tomke")!;  // ↳ Initialisiert selma mit v.Employee("selma")!
        Check(v.F.Day==1&&Valley.Weekday(1)==0&&selma.Rate==2.94m&&tomke.Rate==3.40m&&selma.Content==65&&tomke.Content==65&&  // ↳ Prüft v.F.Day==1&&Valley.Weekday(1)=…
            v.PlanText(selma)=="Mo Di Mi Do Fr 08:00–16:00"&&v.PlanText(tomke)=="Mo Mi Fr 08:00–12:00"&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.NextShiftText(selma)=="nächste Schicht morgen 08:00–16:00"&&v.NextShiftText(tomke)=="nächste Schicht Mi, Tag 3 08:00–12:00",  // ↳ Verknüpft die Teilausdrücke mit ==
            $"Vertrag und Dienstplan · {v.NextShiftText(selma)} · {v.NextShiftText(tomke)}");  // ↳ Übergibt $"Vertrag und Dienstplan · {v…
        Check(!v.SetRoster("tomke",0b0011111,480).Ok&&!v.SetRoster("tomke",0b0010101,480).Ok&&!v.SetRoster("tomke",0b0101010,485).Ok&&  // ↳ Prüft „Dienstplangrenzen“
            !v.BookShift("tomke",v.F.Day,600,120).Ok&&!v.GrantLeave("selma",2).Ok,"Dienstplangrenzen");  // ↳ Ergänzt die Argumente von Check
        var change=v.SetRoster("tomke",0b0101010,480);  // ↳ Initialisiert change mit v.SetRoster("tomke",0b0101010,480)
        Check(change.Ok&&change.Message.Contains("Di Do Sa 08:00–12:00")&&change.Message.Contains("kurzfristige Änderung")&&tomke.Content==63,"Dienstplan ändern");  // ↳ Prüft „Dienstplan ändern“
        Clock(v,(int)v.F.Minutes+30);  // ↳ Ruft Clock auf
        Check(v.Payroll.Count==0&&!selma.OnDuty,"Kein Dienst am Tag der Einstellung");  // ↳ Prüft „Kein Dienst am Tag der Einstellung“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,485);  // ↳ Ruft Clock auf
        selma=v.Employee("selma")!;tomke=v.Employee("tomke")!;  // ↳ Setzt selma auf v.Employee("selma")!
        Check(v.F.Day==2&&selma.OnDuty&&tomke.OnDuty&&selma.Until==960&&tomke.Until==720&&v.Payroll.Count==2&&  // ↳ Prüft „Lohn nach Dienstplan“
            v.Payroll[0]==new WageSlip(2,"selma",480,23.52m,"Schicht")&&v.Payroll[1]==new WageSlip(2,"tomke",240,13.60m,"Schicht")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.F.Money==362.88m&&v.WagesToday==37.12m,"Lohn nach Dienstplan");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Clock(v,725);  // ↳ Ruft Clock auf
        Check(!v.Employee("tomke")!.OnDuty&&v.Employee("selma")!.OnDuty&&v.Payroll.Count==2,"Schichtende nach Plan");  // ↳ Prüft „Schichtende nach Plan“
        Clock(v,965);  // ↳ Ruft Clock auf
        Check(!v.Employee("selma")!.OnDuty&&v.Payroll.Count==2,"Ende der Vollzeitschicht");  // ↳ Prüft „Ende der Vollzeitschicht“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,485);  // ↳ Ruft Clock auf
        selma=v.Employee("selma")!;tomke=v.Employee("tomke")!;  // ↳ Setzt selma auf v.Employee("selma")!
        Check(v.Payroll.Count==3&&v.Payroll[2]==new WageSlip(3,"selma",480,23.52m,"Schicht")&&!tomke.OnDuty&&  // ↳ Prüft „Freier Tag in Teilzeit“
            v.StaffStatus(tomke)=="nächste Schicht morgen 08:00–12:00","Freier Tag in Teilzeit");  // ↳ Verknüpft die Teilausdrücke mit ==
        Clock(v,965);  // ↳ Ruft Clock auf
        // Sick tomorrow, paid leave the day after, and a wish for Saturday.
        selma.Sick=4;selma.Holidays=1;tomke.Holidays=1;tomke.Wish=6;  // ↳ Setzt selma.Sick auf 4
        Check(!v.GrantLeave("selma",3).Ok&&v.GrantLeave("selma",6).Message.Contains("ohnehin frei")&&!v.GrantLeave("enno",5).Ok,"Urlaubsgrenzen");  // ↳ Prüft „Urlaubsgrenzen“
        Accept(v.GrantLeave("selma",5));  // ↳ Prüft den Erfolg von v.GrantLeave("selma",5)
        Check(v.GrantLeave("selma",8).Message.Contains("keinen Urlaubstag mehr offen")&&selma.Holidays==0,"Urlaubskonto");  // ↳ Prüft „Urlaubskonto“
        var wish=v.DecideLeave("tomke",true);  // ↳ Initialisiert wish mit v.DecideLeave("tomke",true)
        Check(wish.Ok&&wish.Message=="Tomke Harms hat am Tag 6 bezahlten Urlaub."&&!v.DecideLeave("tomke",true).Ok&&tomke.Holidays==0,"Urlaubswunsch");  // ↳ Prüft „Urlaubswunsch“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,485);  // ↳ Ruft Clock auf
        Check(v.Payroll.Count==5&&v.Payroll[3]==new WageSlip(4,"selma",480,23.52m,"Krank")&&v.Payroll[4]==new WageSlip(4,"tomke",240,13.60m,"Schicht")&&  // ↳ Prüft „Lohnfortzahlung bei Krankheit“
            !v.Employee("selma")!.OnDuty&&v.Employee("tomke")!.OnDuty&&Told(v,"Selma Aydin · krank gemeldet · Lohnfortzahlung 23,52 €")&&  // ↳ Ergänzt die Argumente von Check
            v.StaffStatus(v.Employee("selma")!)=="krank bis Tag 4","Lohnfortzahlung bei Krankheit");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,485);  // ↳ Ruft Clock auf
        Check(v.Payroll.Count==6&&v.Payroll[5]==new WageSlip(5,"selma",480,23.52m,"Urlaub")&&v.Crew.All(w=>!w.OnDuty)&&  // ↳ Prüft „Bezahlter Urlaub“
            Told(v,"Selma Aydin · im Urlaub · Lohnfortzahlung 23,52 €"),"Bezahlter Urlaub");  // ↳ Ruft Told auf
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,485);  // ↳ Ruft Clock auf
        Check(v.Payroll.Count==7&&v.Payroll[6]==new WageSlip(6,"tomke",240,13.60m,"Urlaub")&&v.Crew.All(w=>!w.OnDuty),"Urlaub nach Wunsch am Samstag");  // ↳ Prüft „Urlaub nach Wunsch am Samstag“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,600);  // ↳ Ruft Clock auf
        Check(v.F.Day==7&&v.Payroll.Count==7&&v.F.Money==265.12m&&v.WagesToday==0,"Sonntag frei");  // ↳ Prüft „Sonntag frei“
        // Monday: the wage is not covered. Nobody works unpaid and nothing is booked later.
        v=Night(v);  // ↳ Setzt v auf Night(v)
        selma=v.Employee("selma")!;  // ↳ Setzt selma auf v.Employee("selma")!
        int content=selma.Content;  // ↳ Initialisiert content mit selma.Content
        v.F.Money=5;  // ↳ Setzt v.F.Money auf 5
        Clock(v,485);  // ↳ Ruft Clock auf
        Check(v.Payroll.Count==7&&!selma.OnDuty&&selma.Content==content-12&&v.F.Money==5&&  // ↳ Prüft „Lohn nicht gedeckt“
            Told(v,"Selma Aydin konnte die Schicht nicht antreten. Für den Lohn fehlten 18,52 €."),"Lohn nicht gedeckt");  // ↳ Ruft Told auf
        v.F.Money=40;  // ↳ Setzt v.F.Money auf 40
        Clock(v,520);  // ↳ Ruft Clock auf
        var early=v.Dismiss("selma");  // ↳ Initialisiert early mit v.Dismiss("selma")
        Check(v.Payroll.Count==7&&!selma.OnDuty&&!early.Ok&&early.Message=="Die Abfindung beträgt 47,04 €. Dafür fehlen 7,04 €.","Kein Nachholen, Abfindung nicht gedeckt");  // ↳ Prüft „Kein Nachholen, Abfindung nicht gedeckt“
        v.F.Money=265.12m;  // ↳ Setzt v.F.Money auf 265.12m
        Accept(v.Dismiss("selma"));  // ↳ Prüft den Erfolg von v.Dismiss("selma")
        Check(v.Payroll[7]==new WageSlip(8,"selma",0,47.04m,"Abfindung")&&v.Employee("selma")==null&&v.Crew.Count()==1&&  // ↳ Prüft „Kündigung mit Abfindung“
            v.F.Money==218.08m&&v.HireBlock("selma")=="Selma Aydin ist erst ab Tag 15 wieder offen für ein Angebot.","Kündigung mit Abfindung");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Trained, but the wage did not follow: three sour nights end in a resignation.
        tomke=v.Employee("tomke")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        tomke.Skill["care"]=4;tomke.Content=tomke.Mood=16;  // ↳ Setzt tomke.Skill["care"] auf 4
        Check(v.Expected(tomke)==3.55m,"Lohnerwartung nach Aufstieg");  // ↳ Prüft „Lohnerwartung nach Aufstieg“
        v=Night(v);v=Night(v);  // ↳ Setzt v auf Night(v)
        Check(v.Employee("tomke") is {Sour:2},"Unzufriedenheit");  // ↳ Prüft „Unzufriedenheit“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Check(v.F.Day==11&&v.Employee("tomke")==null&&!v.Crew.Any()&&Told(v,"Tomke Harms hat gekündigt")&&  // ↳ Prüft „Kündigung durch die Angestellte“
            !v.Payroll.Any(p=>p.Who=="tomke"&&p.Kind=="Abfindung")&&!v.Engage("tomke",Contract.Teilzeit).Ok,"Kündigung durch die Angestellte");  // ↳ Ergänzt die Argumente von Check
        for(int i=0;i<4;i++)v=Night(v);  // ↳ Wiederholt den Schritt, solange i<4
        Accept(v.Engage("selma",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("selma",Contract…
        Check(v.F.Day==15&&v.Employee("selma")!.Rate==3.68m&&v.StaffTotals.Hires==3&&OneWageADay(v)&&  // ↳ Prüft „Wiedereinstellung und Lohnsumme“
            v.Payroll.Sum(p=>p.Amount)==400-v.F.Money,"Wiedereinstellung und Lohnsumme");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK PERSONAL Verträge · Wochenplan Voll- und Teilzeit, Lohnfortzahlung Krankheit und Urlaub, ungedeckter Lohn, Abfindung 47,04 €, Kündigung, Lohnsumme {Euro.Show(v.Payroll.Sum(p=>p.Amount))}");  // ↳ Gibt $"OK PERSONAL Verträge ·… aus
    }  // ↳ Ende von Contracts

    // Qualification before the assignment, experience from work, courses, specialisation, raise and bonus.
    static void Training(){  // ↳ Definiert die Aktion Training
        // The barrow is the farm's vehicle: Enno may push it, Tomke needs a first course in transport.
        var yard=Farm(8,false);  // ↳ Initialisiert yard mit Farm(8,false)
        Ripen(yard);yard.S.Barrow=true;yard.F.Money=300;  // ↳ Ruft Ripen mit yard auf
        Accept(yard.Engage("tomke",Contract.Aushilfe));Accept(yard.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von yard.Engage("tomke",Contract…
        foreach(var person in yard.Crew.ToList())Accept(yard.SetDuties(person.Key,person.Duties,false));  // ↳ Verarbeitet jedes person aus yard.Crew.ToList()
        Check(Valley.StaffFields.All(f=>f=="trade"||Valley.StaffTools.Any(t=>Valley.Demand(t).Field==f))&&yard.CourseBlock("tomke","animals")==""&&  // ↳ Prüft „Jedes Fach hat Aufgaben und Kurse“
            yard.Specialise("tomke","animals").Message=="Eine Spezialisierung verlangt Stufe 3 (erfahren) in Tierpflege.","Jedes Fach hat Aufgaben und Kurse");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(yard.BookShift("tomke",yard.F.Day,300,240));Accept(yard.BookShift("enno",yard.F.Day,300,240));  // ↳ Prüft den Erfolg von yard.BookShift("tomke",yard.F…
        Until(yard,()=>yard.Crew.All(p=>p.OnDuty),"Schichtbeginn");  // ↳ Ruft Until auf
        int ripe=yard.F.Tiles[0].Id;  // ↳ Initialisiert ripe mit yard.F.Tiles[0].Id
        Check(yard.QuoteStaff("tomke","harvest",ripe) is {Ok:true,Kit:"Erntekiste"}&&yard.QuoteStaff("enno","harvest",ripe) is {Ok:true,Kit:"Schubkarre"}&&  // ↳ Prüft „Schubkarre verlangt Transport Stufe 1“
            !Valley.MayWheel(yard.Employee("tomke")!)&&Valley.MayWheel(yard.Employee("enno")!),"Schubkarre verlangt Transport Stufe 1");  // ↳ Ergänzt die Argumente von Check
        Accept(yard.AssignStaff("tomke","harvest",ripe));  // ↳ Prüft den Erfolg von yard.AssignStaff("tomke"…
        Check(yard.WheelHolder==null&&yard.StaffLimit(yard.Employee("tomke")!)==Valley.HandLimit,"Tomke trägt die Erntekiste");  // ↳ Prüft „Tomke trägt die Erntekiste“
        Accept(yard.StopStaff("tomke"));  // ↳ Prüft den Erfolg von yard.StopStaff("tomke")
        yard=Night(yard);  // ↳ Setzt yard auf Night(yard)
        Accept(yard.StartCourse("tomke","trade"));  // ↳ Prüft den Erfolg von yard.StartCourse("tomke","trade"…
        Check(yard.F.Money==300-7.82m*2-6.68m*2-18&&yard.Employee("tomke")!.Study is {Field:"trade"},"Kurs Transport für 18 €");  // ↳ Prüft „Kurs Transport für 18 €“
        yard=Night(yard);yard=Night(yard);  // ↳ Setzt yard auf Night(yard)
        Check(Valley.MayWheel(yard.Employee("tomke")!)&&yard.Employee("tomke")!.Study==null,"Tomke darf die Schubkarre schieben");  // ↳ Prüft „Tomke darf die Schubkarre schieben“

        var v=Farm(4);  // ↳ Initialisiert v mit Farm(4)
        v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;  // ↳ Setzt v.F.Tiles[0].Weed auf v.F.Tiles[1].Weed=true
        v.F.Items["compost"]=3;v.F.Money=300;  // ↳ Setzt v.F.Items["compost"] auf 3
        Accept(v.Engage("frieda",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("frieda",Contract…
        var frieda=v.Employee("frieda")!;  // ↳ Initialisiert frieda mit v.Employee("frieda")!
        int feed=Array.IndexOf(Valley.StaffTools,"feed"),pick=Array.IndexOf(Valley.StaffTools,"pick");  // ↳ Legt feed, pick vom Typ int an
        Check(frieda.Rate==2.53m&&frieda.Content==52&&(frieda.Duties>>feed&1)==0&&(frieda.Duties>>pick&1)==0&&Valley.Level(frieda,"care")==1,"Berufseinsteigerin");  // ↳ Prüft „Berufseinsteigerin“
        Accept(v.BookShift("frieda",v.F.Day,300,240));  // ↳ Prüft den Erfolg von v.BookShift("frieda",v.F.Day,300…
        Until(v,()=>frieda.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        int bed=v.F.Tiles[3].Id;  // ↳ Initialisiert bed mit v.F.Tiles[3].Id
        var refusal=v.QuoteStaff("frieda","feed",bed);  // ↳ Initialisiert refusal mit v.QuoteStaff("frieda","feed",bed)
        Check(!refusal.Ok&&refusal.Reason=="Düngen verlangt Gartenpflege Stufe 2 (geübt). Frieda hat Stufe 1 (angelernt). Eine Fortbildung hilft."&&  // ↳ Prüft „Qualifikation vor der Vergabe“
            !v.AssignStaff("frieda","feed",bed).Ok&&v.CourseBlock("frieda","care").Contains("ist im Dienst"),"Qualifikation vor der Vergabe");  // ↳ Ergänzt die Argumente von Check
        // Six jobs with double experience lead to the next level and to a new duty.
        Until(v,()=>Valley.Level(frieda,"care")==2,"Erfahrung durch Arbeit");  // ↳ Ruft Until auf
        Check(v.StaffTotals.Tasks==6&&frieda.Practice["care"]==0&&(frieda.Duties>>feed&1)==1&&Told(v,"Frieda Albrecht ist jetzt geübt in Gartenpflege"),"Aufstieg durch Erfahrung");  // ↳ Prüft „Aufstieg durch Erfahrung“
        Until(v,()=>frieda.Body.Jobs.Count==0&&frieda.Body.Next==null,"Leerlauf");  // ↳ Ruft Until auf
        Check(v.OpenStaffTasks().Count(t=>t.Tool=="feed"&&!t.Wanted)==4,"Kompost nur auf Zuteilung");  // ↳ Prüft „Kompost nur auf Zuteilung“
        var quote=v.QuoteStaff("frieda","feed",bed);  // ↳ Initialisiert quote mit v.QuoteStaff("frieda","feed",bed)
        Check(quote is {Ok:true,Kit:"Kompost",Cost:>0},"Angebot nach Aufstieg · "+quote.Reason);  // ↳ Prüft quote is {Ok:true,Kit:"Kompost"…
        Accept(v.AssignStaff("frieda","feed",bed));  // ↳ Prüft den Erfolg von v.AssignStaff("frieda","feed"…
        Until(v,()=>v.F.Find(bed)!.Feed,"Düngen");  // ↳ Ruft Until auf
        Check(v.F.Items["compost"]==2&&frieda.Practice["care"]==2&&v.StaffTotals.Tasks==7,"Kompost verbraucht");  // ↳ Prüft „Kompost verbraucht“
        Accept(v.SendHome("frieda"));  // ↳ Prüft den Erfolg von v.SendHome("frieda")
        Until(v,()=>!frieda.OnDuty,"Schichtende");  // ↳ Ruft Until auf
        // A course costs a fee and absence. The wage of the day stays untouched.
        Check(v.F.Money==300-10.12m&&!v.Specialise("frieda","care").Ok,"Stand vor der Fortbildung");  // ↳ Prüft „Stand vor der Fortbildung“
        var course=v.StartCourse("frieda","harvest");  // ↳ Initialisiert course mit v.StartCourse("frieda","harvest")
        Check(course.Ok&&course.Message.Contains("zurück ab Tag 3")&&v.F.Money==300-10.12m-36&&v.F.Log.Expense.GetValueOrDefault("Fortbildung")==36&&  // ↳ Prüft „Fortbildung gebucht“
            v.Payroll[^1]==new WageSlip(1,"frieda",0,36,"Fortbildung")&&!v.StartCourse("frieda","care").Ok&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.BookingBlock("frieda",2,480,120)=="Frieda Albrecht ist bis Tag 2 auf Fortbildung."&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.StaffStatus(frieda)=="Fortbildung Ernte bis Tag 2","Fortbildung gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Night(v);v=Night(v);  // ↳ Setzt v auf Night(v)
        frieda=v.Employee("frieda")!;  // ↳ Setzt frieda auf v.Employee("frieda")!
        Check(v.F.Day==3&&Valley.Level(frieda,"harvest")==2&&frieda.Study==null&&v.StaffTotals.Courses==1&&(frieda.Duties>>pick&1)==1&&  // ↳ Prüft „Fortbildung abgeschlossen“
            Told(v,"Frieda Albrecht hat die Fortbildung abgeschlossen · Ernte Stufe 2 (geübt)"),"Fortbildung abgeschlossen");  // ↳ Ruft Told auf
        Accept(v.StartCourse("frieda","care"));  // ↳ Prüft den Erfolg von v.StartCourse("frieda","care")
        v=Night(v);v=Night(v);  // ↳ Setzt v auf Night(v)
        frieda=v.Employee("frieda")!;  // ↳ Setzt frieda auf v.Employee("frieda")!
        Check(v.F.Day==5&&Valley.Level(frieda,"care")==3&&v.F.Money==300-10.12m-36-54&&v.Expected(frieda)==2.98m,"Zweite Fortbildung");  // ↳ Prüft „Zweite Fortbildung“
        // The wage expectation has grown with the skills. A specialist costs more and works faster.
        var job=new TaskOrder("water",v.By(bed)!.Door,bed);  // ↳ Initialisiert job mit ein neues Objekt vom Typ TaskOrder
        double before=v.StaffRate(frieda,job);  // ↳ Initialisiert before mit v.StaffRate(frieda,job)
        Accept(v.Specialise("frieda","care"));  // ↳ Prüft den Erfolg von v.Specialise("frieda","care")
        Check(frieda.Rate==2.93m&&frieda.Focus=="care"&&Math.Abs(v.StaffRate(frieda,job)/before-1.3/1.1)<1e-9&&  // ↳ Prüft „Spezialisierung“
            v.Expected(frieda)==3.38m&&!v.Specialise("frieda","care").Ok&&!v.Specialise("frieda","harvest").Ok,"Spezialisierung");  // ↳ Verknüpft die Teilausdrücke mit ==
        int content=frieda.Content;  // ↳ Initialisiert content mit frieda.Content
        Accept(v.GiveRaise("frieda"));Accept(v.GiveRaise("frieda"));Accept(v.GiveRaise("frieda"));  // ↳ Prüft den Erfolg von v.GiveRaise("frieda")
        Check(frieda.Rate==3.53m&&frieda.Content==Math.Min(100,content+24)&&frieda.Rate>=v.Expected(frieda),"Lohnerhöhung");  // ↳ Prüft „Lohnerhöhung“
        int mood=frieda.Mood;  // ↳ Initialisiert mood mit frieda.Mood
        Accept(v.PayBonus("frieda"));  // ↳ Prüft den Erfolg von v.PayBonus("frieda")
        var twice=v.PayBonus("frieda");  // ↳ Initialisiert twice mit v.PayBonus("frieda")
        Check(frieda.Mood==Math.Min(100,mood+15)&&!twice.Ok&&twice.Message.Contains("heute schon eine Prämie")&&  // ↳ Prüft „Prämie“
            v.Payroll[^1]==new WageSlip(5,"frieda",0,5,"Prämie")&&v.F.Money==300-10.12m-36-54-5,"Prämie");  // ↳ Verknüpft die Teilausdrücke mit ==
        while(v.GiveRaise("frieda").Ok){}  // ↳ Wiederholt den Block, solange v.GiveRaise("frieda").Ok
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        frieda=v.Employee("frieda")!;  // ↳ Setzt frieda auf v.Employee("frieda")!
        Check(frieda.Rate is >8.8m and <=9m&&frieda.Focus=="care"&&v.Payroll.Sum(p=>p.Amount)==300-v.F.Money,"Lohnobergrenze und Lohnbuch");  // ↳ Prüft „Lohnobergrenze und Lohnbuch“
        Console.WriteLine("OK PERSONAL Fortbildung · Schubkarre erst ab Transport Stufe 1, Kurse in allen vier Fächern, Qualifikation vor Vergabe, Aufstieg nach 6 Arbeiten, 2 Kurse für 90 €, Spezialisierung +20 % Tempo, Lohnerhöhung, Prämie");  // ↳ Gibt "OK PERSONAL Fortbildung ·… aus
    }  // ↳ Ende von Training

    // The owner's own list is the order book. Suitable orders change hands as they were placed.
    static void StudyReservations(){  // ↳ Ein neuer Versuch darf bereits zugesagte Aufträge nicht still verdrängen.
        var v=Farm(4);v.F.Tiles[0].Weed=true;v.F.Items["compost"]=1;  // ↳ Vier gleiche, noch wachsende Radieschenbeete vorbereiten.
        int a=v.F.Tiles[0].Id,b=v.F.Tiles[1].Id,c=v.F.Tiles[2].Id,d=v.F.Tiles[3].Id;  // ↳ Dieselben Beetnummern nach dem Laden verwenden.
        var removal=Reload(v);Accept(removal.Order("uproot",At(removal,0)));  // ↳ Eine zweite Kopie vor dem Räumen des ersten Beets anhalten.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetDuties("tomke",0,false));  // ↳ Keine automatische Ersatzarbeit nach der Übergabe.
        Accept(v.BookShift("tomke",v.F.Day,300,240));Until(v,()=>v.Employee("tomke")!.OnDuty,"Dienst für den Beetvergleich");  // ↳ Auf das echte Eintreffen warten.
        Accept(v.Order("weed",At(v,0)));Accept(v.Order("water",At(v,2)));Accept(v.Order("feed",At(v,2)));  // ↳ Das doppelt geplante dritte Beet bleibt in eigener Hand.
        Accept(v.HandOver("tomke"));  // ↳ Nur das Jäten auf dem ersten Beet übergeben.
        Check(v.Player.Jobs.Count==2&&v.Player.Jobs.All(j=>j.Id==c)&&v.StaffHolder("weed",a)?.Key=="tomke","Teilübergabe vor dem Vergleich");  // ↳ Beide Zuständigkeiten nachweisen.
        List<string> errors=[];  // ↳ Bei einer Regression beide Reihenfolgen und beide Ursachen melden.
        void Blocked(Valley source,int left,int right,string reason){  // ↳ Jede Ablehnung gegen denselben Ausgangsstand prüfen.
            var saved=ValleyStore.Encode(source);var copy=ValleyStore.Decode(saved);  // ↳ Die Übergabe oder Entfernung vor dem Versuch erneut laden.
            string hint=copy.StudyBlock(left,right,TrialQuestion.Site);  // ↳ Die Vorschau muss denselben Grund wie die Bestätigung liefern.
            var result=copy.BeginTrial(left,right,TrialQuestion.Site);  // ↳ Den echten Start auch bei gesperrter Vorschau anfordern.
            if(result.Ok){  // ↳ Im Fehlerfall die tatsächlichen Folgen des Vergleichs abwarten.
                Until(copy,()=>!copy.Busy&&copy.StaffHolder("weed",a)==null,"Ende der Vergleichsaufträge");  // ↳ Ein verworfener Auftrag zählt nicht als Ausführung.
                errors.Add($"{reason} bei {left}/{right} übergangen · Unkraut {copy.F.Find(a)!.Weed} · Kultur {copy.F.Find(a)!.Crop} · Personalaufgaben {copy.StaffTotals.Tasks}");  // ↳ Den fehlenden Arbeitsabschluss benennen.
            }else Check(hint.Contains(reason)&&result.Message==hint&&saved.SequenceEqual(ValleyStore.Encode(copy)),"Vergleichssperre ohne Änderung · "+reason);  // ↳ Weder Versuch noch Verbrauch oder Umplanung zulassen.
        }  // ↳ Ende der einzelnen Gegenprobe.
        foreach(var (left,right) in new[]{(a,b),(b,a)}){  // ↳ Dasselbe belegte Beet als Referenz und als Variante prüfen.
            Blocked(v,left,right,"Tomke");Blocked(removal,left,right,"entfernen");  // ↳ Vor dem Weg und ohne erste Arbeitssekunde testen.
        }  // ↳ Ende der beiden Anordnungen.
        Check(errors.Count==0,string.Join(" · ",errors));  // ↳ Keine unbeabsichtigte Aufgabe aus der Warteliste verlieren.
        var started=Reload(v);  // ↳ Eine bereits begonnene Handbewegung kommt regulär zum Abschluss.
        Until(started,()=>started.Employee("tomke")!.Body.Work>0,"Jäten begonnen");  // ↳ Den Unterschied zwischen Anfahrt und laufender Pflege absichern.
        Accept(started.BeginTrial(a,b,TrialQuestion.Site));started=Reload(started);  // ↳ Einen zulässigen Versuch mit laufender Arbeit laden.
        Until(started,()=>started.StaffHolder("weed",a)==null,"Jäten im Beetvergleich");  // ↳ Den Auftrag unter Beobachtung zu Ende führen.
        Check(!started.F.Find(a)!.Weed&&started.StaffTotals.Tasks==1,"Begonnene Arbeit einmal erledigt");  // ↳ Keine zweite Beauftragung erforderlich.
        Accept(v.BeginTrial(c,d,TrialQuestion.Irrigation));v=Reload(v);  // ↳ Eigene geplante Pflege bleibt möglich, die fremde Belegung liegt außerhalb.
        Until(v,()=>!v.Busy&&v.StaffHolder("weed",a)==null,"Eigene und übergebene Pflege");  // ↳ Beide Gruppen abarbeiten lassen.
        Check(!v.F.Find(a)!.Weed&&v.StaffTotals.Tasks==1&&v.Game.Wet(v.F.Find(c)!)&&v.F.Find(c)!.Feed&&v.F.Items["compost"]==0,"Jäten, Gießen und ein Kompost");  // ↳ Die bestätigten Arbeiten vollständig bilanzieren.
        Accept(v.BeginTrial(a,b,TrialQuestion.Site));Reload(v);  // ↳ Nach dem Jäten sind auch diese beiden Beete frei.
        Accept(removal.BeginTrial(b,c,TrialQuestion.Site));removal=Reload(removal);  // ↳ Die Entfernung sperrt andere Beete nicht.
        Drain(removal);Check(removal.F.Find(a)!.Crop=="","Vorgemerkte Entfernung ausgeführt");  // ↳ Die reservierte Räumung bleibt wirksam.
        Console.WriteLine("OK VERSUCHSSCHUTZ · Teilübergabe und Entfernung auf beiden Seiten geschützt · eigene und begonnene Pflege, Laden, Freigabe");  // ↳ Die fachlichen Grenzen des Versuchs ausgeben.
    }  // ↳ Ende der Belegungsprobe.
    static void Handover(){  // ↳ Definiert die Aktion Handover
        var v=Farm(6);  // ↳ Initialisiert v mit Farm(6)
        v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;  // ↳ Setzt v.F.Tiles[0].Weed auf v.F.Tiles[1].Weed=true
        v.F.Items["compost"]=2;  // ↳ Setzt v.F.Items["compost"] auf 2
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,false));  // ↳ Prüft den Erfolg von v.SetDuties("tomke",v.Employee…
        Accept(v.Order("water",At(v,2)));  // ↳ Prüft den Erfolg von v.Order("water",At(v,2))
        Check(v.HandOver("tomke").Message.StartsWith("Tomke Harms ist nicht im Dienst"),"Übergabe ohne Schicht");  // ↳ Prüft „Übergabe ohne Schicht“
        v.Cancel();  // ↳ Ruft v.Cancel auf
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,300…
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Until(v,()=>tomke.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        Accept(v.Order("water",At(v,2)));Accept(v.Order("water",At(v,3)));Accept(v.Order("weed",At(v,0)));Accept(v.Order("weed",At(v,1)));  // ↳ Prüft den Erfolg von v.Order("water",At(v,2))
        var planned=v.Player.Jobs.ToList();  // ↳ Initialisiert planned mit eine Liste aus v.Player.Jobs
        Check(planned.Count==4&&v.Player.Work==0&&tomke.OnDuty&&tomke.Body.Jobs.Count==0,"Eigene Auftragsliste · "+string.Join(",",planned.Select(j=>j.Tool)));  // ↳ Prüft planned.Count==4&&v.Player.Work=…
        var passed=v.HandOver("tomke");  // ↳ Initialisiert passed mit v.HandOver("tomke")
        Check(passed.Ok&&passed.Message=="4 Aufträge an Tomke Harms übergeben"&&v.Player.Jobs.Count==0&&tomke.Body.Jobs.SequenceEqual(planned)&&  // ↳ Prüft passed.Ok&&passed.Message=="4…
            v.CanHolder==tomke&&!v.Busy,"Übergabe · "+passed.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        tomke=v.Employee("tomke")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(!v.Order("water",At(v,4)).Ok&&!v.HandOver("tomke").Ok,"Kanne nach der Übergabe beim Personal");  // ↳ Prüft „Kanne nach der Übergabe beim Personal“
        Until(v,()=>tomke.Body.Jobs.Count==0,"Übergebene Aufträge");  // ↳ Ruft Until auf
        Check(v.StaffTotals.Tasks==4&&v.Game.Wet(v.F.Tiles[2])&&v.Game.Wet(v.F.Tiles[3])&&!v.F.Tiles[0].Weed&&!v.F.Tiles[1].Weed&&  // ↳ Prüft „Übergebene Aufträge erledigt“
            !v.Game.Wet(v.F.Tiles[4]),"Übergebene Aufträge erledigt");  // ↳ Ergänzt die Argumente von Check
        // Two orders at one bed stay in one hand, and the watering can only changes hands as a whole.
        Accept(v.Order("water",At(v,4)));Accept(v.Order("feed",At(v,4)));Accept(v.Order("water",At(v,5)));  // ↳ Prüft den Erfolg von v.Order("water",At(v,4))
        var mine=v.Player.Jobs.ToList();  // ↳ Initialisiert mine mit eine Liste aus v.Player.Jobs
        var kept=v.HandOver("tomke");  // ↳ Initialisiert kept mit v.HandOver("tomke")
        Check(!kept.Ok&&kept.Message=="Mehrere Aufträge am selben Ziel bleiben bei dir."&&v.Player.Jobs.SequenceEqual(mine)&&tomke.Body.Jobs.Count==0,"Übergabe am selben Beet · "+kept.Message);  // ↳ Prüft !kept.Ok&&kept.Message=="Mehrere…
        Until(v,()=>v.Player.Work>0,"Eigener Schritt beginnt");  // ↳ Ruft Until auf
        mine=v.Player.Jobs.ToList();  // ↳ Setzt mine auf eine Liste aus v.Player.Jobs
        double work=v.Player.Work;  // ↳ Initialisiert work mit v.Player.Work
        var late=v.HandOver("tomke");  // ↳ Initialisiert late mit v.HandOver("tomke")
        Check(!late.Ok&&v.Player.Jobs.SequenceEqual(mine)&&v.Player.Work==work&&tomke.Body.Jobs.Count==0,"Begonnener eigener Schritt bleibt · "+late.Message);  // ↳ Prüft !late.Ok&&v.Player.Jobs…
        Drain(v);  // ↳ Ruft Drain mit v auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Tiles.Skip(2).All(t=>v.Game.Wet(t))&&v.F.Tiles[4].Feed&&v.F.Items["compost"]==1&&v.StaffTotals.Tasks==4,"Eigene Arbeit abgeschlossen");  // ↳ Prüft „Eigene Arbeit abgeschlossen“
        Console.WriteLine("OK PERSONAL Übergabe · 4 eigene Aufträge unverändert an Tomke, Gießkanne wechselt geschlossen, Doppelziel und begonnener Schritt bleiben beim Spieler");  // ↳ Gibt "OK PERSONAL Übergabe · 4 eigene… aus
    }  // ↳ Ende von Handover

    // Two weeks of farm days with random orders, stops, early ends and building. Every state in between loads unchanged.
    static void TwoWeeks(){  // ↳ Definiert die Aktion TwoWeeks
        static (string data,string facts) Play(bool reload){  // ↳ Definiert die lokale Funktion Play
            var random=new Random(263);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
            var v=Farm(8,false);  // ↳ Initialisiert v mit Farm(8,false)
            v.F.Money=900;v.F.Seeds["radish"]=400;v.F.Items["compost"]=30;v.S.Barrow=true;  // ↳ Setzt v.F.Money auf 900
            Accept(v.Engage("tomke",Contract.Teilzeit));Accept(v.Engage("frieda",Contract.Vollzeit));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
            string[] keys=["tomke","frieda","enno"];  // ↳ Initialisiert keys mit ["tomke","frieda","enno"]
            int saves=0,stops=0,handed=0,built=0,early=0;  // ↳ Legt saves, stops, handed, built, early vom Typ int an
            for(int day=0;day<14;day++){  // ↳ Wiederholt den Schritt, solange day<14
                foreach(var t in v.F.Tiles){  // ↳ Verarbeitet jedes t aus v.F.Tiles
                    // A rainy day saturates open beds again after loading (RainOnSoil). Dry beds only on dry days.
                    if(random.Next(3)==0&&v.F.Weather!="rain")t.Soil.Moisture=10;  // ↳ Setzt t.Soil.Moisture auf 10, falls random.Next(3)==0&&v.F.Weather!="rain"
                    if(t.Crop!=""&&!t.Ready&&random.Next(4)==0)t.Weed=true;  // ↳ Setzt t.Weed auf true, falls t.Crop!=""&&!t.Ready&&random.Next(4)==0
                }  // ↳ Ende von Schleife über v.F.Tiles
                if(random.Next(2)==0)v.BookShift("enno",v.F.Day,300+5*random.Next(40),120+30*random.Next(9));  // ↳ Ruft v.BookShift auf, falls random.Next(2)==0
                while(v.F.Minutes<1050){  // ↳ Wiederholt den Block, solange v.F.Minutes<1050
                    v.Advance(1+random.Next(12));  // ↳ Rückt die Simulation um 1+random.Next(12) vor
                    string who=keys[random.Next(3)];  // ↳ Initialisiert who mit keys[random.Next(3)]
                    var tile=v.F.Tiles[random.Next(v.F.Tiles.Count)];  // ↳ Initialisiert tile mit v.F.Tiles[random.Next(v.F.Tiles.Count)]
                    var at=v.By(tile.Id)!.At;  // ↳ Initialisiert at mit v.By(tile.Id)!.At
                    switch(random.Next(16)){  // ↳ Wählt den Fall für random.Next(16)
                        case 0:v.Order("water",at);break;  // ↳ Behandelt den Wert 0
                        case 1:v.Order("weed",at);break;  // ↳ Behandelt den Wert 1
                        case 2:v.Order("harvest",at);break;  // ↳ Behandelt den Wert 2
                        case 3:v.Order("sow",at,"radish");break;  // ↳ Behandelt den Wert 3
                        case 4:v.Order("feed",at);break;  // ↳ Behandelt den Wert 4
                        case 5:v.Cancel();break;  // ↳ Behandelt den Wert 5
                        case 6:if(v.StopStaff(who).Ok)stops++;break;  // ↳ Behandelt den Wert 6
                        case 7:case 8:v.SetDuties(who,v.Employee(who)!.Duties,true);break;  // ↳ Behandelt den Wert 7
                        case 9:  // ↳ Behandelt den Wert 9
                            var free=v.OpenStaffTasks().Where(t=>t.Holder=="").ToList();  // ↳ Initialisiert free mit eine Liste aus v.OpenStaffTasks().Where(t=>t.Holder=="")
                            if(free.Count==0||v.Crew.FirstOrDefault(w=>w.OnDuty) is not {} present)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls free.Count==0||v.Crew.FirstOrDefault(w…
                            var task=free[random.Next(free.Count)];  // ↳ Initialisiert task mit free[random.Next(free.Count)]
                            v.Order(task.Tool,v.By(task.Site)!.At);  // ↳ Ruft v.Order auf
                            if(v.HandOver(present.Key).Ok)handed++;  // ↳ Erhöht handed um eins, falls v.HandOver(present.Key).Ok
                            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                        // The six tasks of garden and orchard. This farm keeps no animals.
                        case 10:v.AssignStaff(who,Valley.StaffTools[random.Next(6)],tile.Id);break;  // ↳ Behandelt den Wert 10
                        case 11:if(random.Next(4)==0&&v.SendHome(who).Ok)early++;break;  // ↳ Behandelt den Wert 11
                        case 12:if(random.Next(3)==0&&v.F.Tiles.Count<14&&v.Order("hoe",new(2*random.Next(6),4*random.Next(3))).Ok)built++;break;  // ↳ Behandelt den Wert 12
                        case 13:if(random.Next(6)==0&&v.F.Tiles.Count>6&&v.Dismantle(tile.Id).Ok)built++;break;  // ↳ Behandelt den Wert 13
                        case 14:if(random.Next(8)==0)v.PayBonus(who);break;  // ↳ Behandelt den Wert 14
                    }  // ↳ Ende von Fallunterscheidung für random.Next(16)
                    var claims=v.Crew.SelectMany(w=>w.Body.Jobs.Where(j=>Valley.StaffTools.Contains(j.Tool)).Select(j=>j.Id)).ToList();  // ↳ Initialisiert claims mit eine Liste aus v.Crew.SelectMany(w=>w.Body.Jobs.Where(j…
                    Check(claims.Distinct().Count()==claims.Count&&!claims.Any(id=>v.Player.Jobs.Any(j=>j.Id==id&&j.Tool!="walk")),"Zwei am selben Beet");  // ↳ Prüft „Zwei am selben Beet“
                    Check(v.Crew.Count(w=>v.StaffKit(w).Contains("Gießkanne"))<=1&&v.Crew.Count(w=>w.Wheel)<=1&&OneWageADay(v),"Gerät oder Lohn doppelt");  // ↳ Prüft „Gerät oder Lohn doppelt“
                    v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
                    bool save=random.Next(3)==0;  // ↳ Initialisiert save mit random.Next(3)==0
                    if(save&&reload){v=Reload(v);saves++;}  // ↳ Führt den Zweig aus, wenn save&&reload
                }  // ↳ Ende von while-Schleife
                v.Cancel();  // ↳ Ruft v.Cancel auf
                Until(v,()=>!v.Busy&&v.Player.Next==null,"Tagesende");  // ↳ Ruft Until auf
                Accept(v.Finish());v.FlushNotes();  // ↳ Prüft den Erfolg von v.Finish()
                if(reload)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls reload
            }  // ↳ Ende von Zählschleife
            var book=v.StaffTotals;  // ↳ Initialisiert book mit v.StaffTotals
            Check(v.Crew.Count()==3&&book.Shifts>=20&&book.Tasks>=60&&stops>0&&handed>0&&early>0&&built>0&&  // ↳ Prüft v.Crew.Count()==3&&book.Shifts>…
                v.Payroll.Count<Valley.PayrollLimit&&v.Payroll.Sum(p=>p.Amount)==900-v.F.Money,  // ↳ Verknüpft die Teilausdrücke mit <
                $"Zwei Wochen · {book.Shifts} Schichten · {book.Tasks} Arbeiten · {stops} Abbrüche · {handed} Übergaben · {early} vorzeitige Enden · {built} Umbauten · Löhne {v.Payroll.Sum(p=>p.Amount)} · Kasse {v.F.Money}");  // ↳ Übergibt $"Zwei Wochen · {book.Shifts} Schichten ·…
            return (Canon(v),$"{book.Shifts} Schichten · {book.Tasks} Arbeiten · {stops} Abbrüche · {handed} Übergaben · {early} vorzeitige Schichtenden · {built} Umbauten · {v.Payroll.Count} Lohnzettel"+(reload?$" · {saves} Zwischenstände":""));  // ↳ Liefert (Canon(v),$"{book.Shifts} Schichten ·…
        }  // ↳ Ende von Play
        var straight=Play(false);var loaded=Play(true);  // ↳ Initialisiert straight mit Play(false)
        Check(straight.data==loaded.data,"Speichern und Laden ändern den Verlauf");  // ↳ Prüft „Speichern und Laden ändern den Verlauf“
        Console.WriteLine("OK PERSONAL Zwei Wochen · "+loaded.facts+" · Verlauf mit und ohne Laden gleich");  // ↳ Gibt "OK PERSONAL Zwei Wochen · "… aus
    }  // ↳ Ende von TwoWeeks
    // The learning path follows real events. A warning reaches the player once and never again after loading.
    static void Guidance(){  // ↳ Definiert die Aktion Guidance
        var v=Farm(2);  // ↳ Initialisiert v mit Farm(2)
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        var course=Valley.Courses["crew"];  // ↳ Initialisiert course mit Valley.Courses["crew"]
        v.StudyCourse("crew",true);  // ↳ Ruft v.StudyCourse auf
        Check(v.Lesson==course.Steps[0]&&!v.CheckLesson()&&course.Steps.All(s=>s.Topic=="crew")&&Explanation.All.ContainsKey("crew")&&  // ↳ Prüft „Lernweg beginnt mit der Einstellung“
            v.Possibilities().Single(o=>o.Key=="crew") is {Go:Destination.Staff},"Lernweg beginnt mit der Einstellung");  // ↳ Ruft v.Possibilities().Single mit o=>o.Key=="crew" auf
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        Check(v.CheckLesson()&&v.Lesson==course.Steps[1]&&!v.CheckLesson(),"Einstellung erkannt");  // ↳ Prüft „Einstellung erkannt“
        // A shift that cannot be paid does not begin. The warning is handed out exactly once.
        Accept(v.BookShift("tomke",v.F.Day,480,120));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,480…
        decimal cash=v.F.Money;v.F.Money=0;  // ↳ Initialisiert cash mit v.F.Money
        Clock(v,481);  // ↳ Ruft Clock auf
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Check(!tomke.OnDuty&&tomke.Booked==null&&v.Payroll.Count==0&&v.StaffTotals.Shifts==0&&!v.CheckLesson(),"Unbezahlte Schicht beginnt nicht");  // ↳ Prüft „Unbezahlte Schicht beginnt nicht“
        var warned=v.NewStaffWarnings();  // ↳ Initialisiert warned mit v.NewStaffWarnings()
        Check(warned.Count==1&&warned[0] is {Kind:BulletinKind.Warning,Path:"crew",Read:false}&&warned[0].Text.Contains("konnte die Schicht nicht antreten")&&  // ↳ Prüft „Warnung genau einmal“
            warned[0].Text.Contains("7,82 €")&&v.NewStaffWarnings().Count==0,"Warnung genau einmal");  // ↳ Sucht "7,82 €" in warned[0].Text
        v.FlushNotes();v=Reload(v);v.BeginObserving();  // ↳ Ruft v.FlushNotes auf
        Check(v.NewStaffWarnings().Count==0&&Told(v,"konnte die Schicht nicht antreten"),"Geladener Hof beginnt still");  // ↳ Prüft „Geladener Hof beginnt still“
        // The next day the shift is paid, and the first finished job completes the path.
        v.F.Money=cash;v=Night(v);v.BeginObserving();  // ↳ Setzt v.F.Money auf cash
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        Accept(v.BookShift("tomke",v.F.Day,480,120));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,480…
        tomke=v.Employee("tomke")!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Until(v,()=>tomke.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        Check(v.CheckLesson()&&v.Lesson==course.Steps[2]&&v.F.Money==cash-7.82m,"Schichtbeginn erkannt");  // ↳ Prüft „Schichtbeginn erkannt“
        Until(v,()=>v.StaffTotals.Tasks>0,"Erste Arbeit");  // ↳ Ruft Until auf
        Check(v.CheckLesson()&&v.Lesson==null&&v.HelpState.Steps["crew"]==3&&v.NewStaffWarnings().Count==0,"Lernweg abgeschlossen");  // ↳ Prüft „Lernweg abgeschlossen“
        v.FlushNotes();v=Reload(v);  // ↳ Ruft v.FlushNotes auf
        Check(v.HelpState.Steps["crew"]==3&&v.Payroll.Count==1,"Lernweg nach dem Laden");  // ↳ Prüft „Lernweg nach dem Laden“
        Console.WriteLine("OK PERSONAL Hinweise · Lernweg in 3 Schritten aus Einstellung, Schichtbeginn und erster Arbeit · unbezahlte Schicht beginnt nicht, Warnung genau einmal, nach dem Laden still");  // ↳ Gibt "OK PERSONAL Hinweise · Lernweg… aus
    }  // ↳ Ende von Guidance

    // Peas kept for seed. A pollinated bed carries a cross that a fresh harvest would discard:
    // employees leave it alone on their own and take it only when the owner assigns it.
    static void SeedBeds(){  // ↳ Definiert die Aktion SeedBeds
        var v=Valley.Create(263);v.F.Money=200;v.F.Seeds["radish"]=40;  // ↳ Initialisiert v mit Valley.Create(263)
        int need=Planting.For(Valley.Content.Goods["pea"],0).Portions;  // ↳ Initialisiert need mit Planting.For(Valley.Content.Goods["pea"],0…
        var bank=v.Diary.Bank??=new();  // ↳ Initialisiert bank mit v.Diary.Bank??=new()
        var line=new Strain{Id=bank.Next+1,Crop="pea",Genes=Genome.Founder(v.S.Seed,"pea"),Dam=bank.Next,Generation=1,Filial=2,  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
            Born=v.F.Day,Last=v.F.Day,Seeds=need,Grade=need,Saved=need};  // ↳ Setzt Born auf v.F.Day
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);  // ↳ Ergänzt bank.Next um 2
        v.F.Seeds["pea"]+=need;  // ↳ Ergänzt v.F.Seeds["pea"] um need
        Cell mother=new(0,0),father=new(2,0),plain=new(4,0);  // ↳ Legt mother, father, plain vom Typ Cell an
        foreach(var at in new[]{mother,father,plain})Accept(v.Order("hoe",at));  // ↳ Verarbeitet jedes at aus new[]{mother,father,plain}
        Drain(v);  // ↳ Ruft Drain mit v auf
        Accept(v.ChooseSeed("pea",line.Id));Accept(v.Order("sow",father,"pea"));Drain(v);  // ↳ Prüft den Erfolg von v.ChooseSeed("pea",line.Id)
        Accept(v.ChooseSeed("pea",0));Accept(v.Buy("pea",need));Accept(v.Order("sow",mother,"pea"));Drain(v);  // ↳ Prüft den Erfolg von v.ChooseSeed("pea",0)
        Accept(v.Order("sow",plain,"radish"));Drain(v);  // ↳ Prüft den Erfolg von v.Order("sow",plain,"radish")
        Tile Bed(Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        Check(v.StrainOf(Bed(father)).Id==line.Id&&v.StrainOf(Bed(mother)).Trade&&Bed(plain).Crop=="radish","Aussaat aus Linie und Handelssaat");  // ↳ Prüft „Aussaat aus Linie und Handelssaat“
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}  // ↳ Verarbeitet jedes t aus v.F.Tiles
        Check(v.InBloom(Bed(mother))&&v.InBloom(Bed(father)),"Blühtag");  // ↳ Prüft „Blühtag“
        Accept(v.Cross(mother,Bed(father).Id));Drain(v);  // ↳ Prüft den Erfolg von v.Cross(mother,Bed(father).Id)
        Check(v.PollenOf(Bed(mother))?.Id==line.Id,"Bestäubung");  // ↳ Prüft „Bestäubung“
        Ripen(v);  // ↳ Ruft Ripen mit v auf
        int dam=Bed(mother).Id,sire=Bed(father).Id,rows=Bed(plain).Id;  // ↳ Legt dam, sire, rows vom Typ int an
        StaffTask Task(int bed)=>v.OpenStaffTasks().Single(t=>t.Tool=="harvest"&&t.Site==bed);  // ↳ Definiert die lokale Funktion Task
        Check(Task(dam) is {Wanted:false,Kept:Valley.CrossKept}&&Task(sire).Wanted&&Task(rows).Wanted,"Bestäubtes Beet nur auf Zuteilung");  // ↳ Prüft „Bestäubtes Beet nur auf Zuteilung“
        // The care plan of the morning round protects seed pods for employees as well.
        Accept(v.SaveMorningSettings(new CareSettings(Harvest:CareHarvest.HülsenSchonen)));  // ↳ Prüft den Erfolg von v.SaveMorningSettings(new…
        Check(Task(dam).Kept==Valley.CrossKept&&Task(sire) is {Wanted:false,Kept:"Saat reift"}&&Task(rows).Wanted,"Hülsen schonen gilt für das Personal");  // ↳ Prüft „Hülsen schonen gilt für das Personal“
        Accept(v.SaveMorningSettings(null));  // ↳ Prüft den Erfolg von v.SaveMorningSettings(null)
        Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("enno",Contract…
        Accept(v.BookShift("enno",v.F.Day,300,180));  // ↳ Prüft den Erfolg von v.BookShift("enno",v.F.Day,300…
        Until(v,()=>v.Employee("enno")!.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        Until(v,()=>v.LoadUnits(v.Employee("enno")!)>0,"Erste Ernte in der Kiste");  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>v.Employee("enno") is {} e&&e.Body.Jobs.Count==0&&e.Load==null&&e.Body.Next==null&&!Bed(father).Ready&&!Bed(plain).Ready,"Freie Beete geerntet");  // ↳ Ruft Until auf
        var enno=v.Employee("enno")!;  // ↳ Initialisiert enno mit v.Employee("enno")!
        Check(Bed(mother).Ready&&v.PollenOf(Bed(mother))?.Id==line.Id&&v.StaffTotals.Tasks==2&&enno.OnDuty&&Task(dam).Holder=="","Kreuzung bleibt stehen");  // ↳ Prüft „Kreuzung bleibt stehen“
        // Assigned by the owner, the bed is harvested like any other. The cross is lost with the fresh harvest.
        var quote=v.QuoteStaff("enno","harvest",dam);  // ↳ Initialisiert quote mit v.QuoteStaff("enno","harvest",dam)
        Check(quote.Ok,"Zuteilung möglich · "+quote.Reason);  // ↳ Prüft quote.Ok
        Accept(v.AssignStaff("enno","harvest",dam));  // ↳ Prüft den Erfolg von v.AssignStaff("enno","harvest"…
        Until(v,()=>!Bed(mother).Ready&&enno.Body.Jobs.Count==0&&enno.Load==null,"Zugeteilte Ernte");  // ↳ Ruft Until auf
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        Check(v.PollenOf(Bed(mother))==null&&v.StaffTotals.Tasks==3&&Told(v,"Die Kreuzung ist verworfen"),"Zuteilung erntet auch das bestäubte Beet");  // ↳ Prüft „Zuteilung erntet auch das bestäubte Beet“
        Console.WriteLine("OK PERSONAL Saatbeete · bestäubtes Beet bleibt für die Kreuzung stehen, „Hülsen schonen“ gilt auch für das Personal, 2 freie Beete selbstständig geerntet, Zuteilung bleibt möglich, Neuladen dazwischen");  // ↳ Gibt "OK PERSONAL Saatbeete ·… aus
    }  // ↳ Ende von SeedBeds

    // A stable with hens and a rooster, bought and supplied by the owner on the first day. The night brings the first eggs.
    const decimal StablePaidIn=568;  // ↳ Initialisiert StablePaidIn mit 568
    static (Valley v,int coop) Stable(int hens=2,bool rooster=true){  // ↳ Definiert Stable mit Rückgabetyp (Valley v,int coop)
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=32+StablePaidIn;  // ↳ Setzt v.F.Money auf 32+StablePaidIn
        Accept(v.Build("coop",new(-9,0)));  // ↳ Prüft den Erfolg von v.Build("coop",new(-9,0))
        int coop=v.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit v.S.Flocks.Single().Id
        for(int i=0;i<hens;i++){Accept(v.Poultry(coop,"hen"));Drain(v);}  // ↳ Wiederholt den Schritt, solange i<hens
        if(rooster){Accept(v.Poultry(coop,"rooster"));Drain(v);}  // ↳ Führt den Zweig aus, wenn rooster
        Accept(v.Game.Buy("wheat",40));  // ↳ Prüft den Erfolg von v.Game.Buy("wheat",40)
        Accept(v.Poultry(coop,"feed"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(coop,"feed")
        Accept(v.Poultry(coop,"water"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(coop,"water")
        return (Night(v),coop);  // ↳ Liefert (Night(v),coop)
    }  // ↳ Ende von Stable
    static int Duty(Worker w,string tool)=>w.Duties>>Array.IndexOf(Valley.StaffTools,tool)&1;  // ↳ Duty liefert w.Duties>>Array.IndexOf(Valley.StaffTools…
    static bool Stall(string tool)=>tool.StartsWith("hen_",StringComparison.Ordinal);  // ↳ Stall liefert tool.StartsWith("hen_",StringComparison…

    // One round at the stable: trough, feed and eggs once each, the watering can reserved, a reload inside every step.
    static void StableRound(){  // ↳ Definiert die Aktion StableRound
        var (v,coop)=Stable();  // ↳ Setzt var (v,coop) auf Stable()
        var flock=v.S.Flocks.Single();  // ↳ Initialisiert flock mit den eindeutigen Treffer aus v.S.Flocks
        Accept(v.Order("hoe",new(0,0)));Drain(v);  // ↳ Prüft den Erfolg von v.Order("hoe",new(0,0))
        v.F.Seeds["radish"]=4;  // ↳ Setzt v.F.Seeds["radish"] auf 4
        Accept(v.Order("sow",new(0,0),"radish"));Drain(v);  // ↳ Prüft den Erfolg von v.Order("sow",new(0,0),"radish")
        var bed=v.F.Tiles.Single();bed.Soil.Moisture=10;  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
        Check(v.F.Day==2&&flock is {Need:2,Feed:0,Water:0,CanBreed:true}&&flock.Eggs.Count==2&&v.F.Items["wheat"]==38,"Stall am zweiten Morgen");  // ↳ Prüft „Stall am zweiten Morgen“
        Accept(v.Engage("kalle",Contract.Aushilfe));Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("kalle",Contract…
        var kalle=v.Employee("kalle")!;var tomke=v.Employee("tomke")!;  // ↳ Initialisiert kalle mit v.Employee("kalle")!
        // The field decides: Kalle may water, feed and collect, grooming takes level 2, Tomke has never kept animals.
        Check(Duty(kalle,"hen_water")==1&&Duty(kalle,"hen_feed")==1&&Duty(kalle,"hen_collect")==1&&Duty(kalle,"hen_care")==0&&  // ↳ Prüft „Aufgaben nach Fach und Stufe“
            Valley.StaffTools.Where(Stall).All(tool=>Duty(tomke,tool)==0)&&Valley.StaffTools.Take(6).SequenceEqual(new[]{"water","roots","weed","feed","harvest","pick"}),"Aufgaben nach Fach und Stufe");  // ↳ Ruft All auf
        Check(v.QuoteStaff("tomke","hen_feed",coop) is {Ok:false,Code:"skill",Reason:"Hühner füttern verlangt Tierpflege Stufe 1 (angelernt). Tomke hat Stufe 0 (ungelernt). Eine Fortbildung hilft."}&&  // ↳ Prüft „Qualifikation vor der Vergabe“
            v.QuoteStaff("kalle","hen_care",coop) is {Ok:false,Code:"skill"} groom&&groom.Reason.StartsWith("Hühner pflegen verlangt Tierpflege Stufe 2 (geübt). Kalle hat Stufe 1")&&  // ↳ Ruft v.QuoteStaff auf
            v.QuoteStaff("kalle","hen_feed",coop) is {Ok:false,Code:"duty"}&&v.QuoteStaff("kalle","hen_feed",bed.Id) is {Ok:false,Code:"task"}&&  // ↳ Ruft v.QuoteStaff auf
            v.QuoteStaff("kalle","water",coop) is {Ok:false,Code:"task"}&&v.CourseBlock("tomke","animals")=="","Qualifikation vor der Vergabe");  // ↳ Ruft v.QuoteStaff auf
        var open=v.OpenStaffTasks();  // ↳ Initialisiert open mit v.OpenStaffTasks()
        Check(open.Select(t=>t.Tool).SequenceEqual(new[]{"hen_water","hen_feed","hen_care","hen_collect","water"})&&open.All(t=>t.Holder==""&&t.Wanted)&&  // ↳ Prüft open.Select(t=>t.Tool)…
            open[0].Title=="Tränke füllen · Hühnerstall"&&open[3] is {Title:"Eier sammeln · Hühnerstall",Units:1},"Offene Stallarbeit · "+string.Join(", ",open.Select(t=>t.Title)));  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.BookShift("kalle",v.F.Day,300,240));  // ↳ Prüft den Erfolg von v.BookShift("kalle",v.F.Day,300…
        Until(v,()=>kalle.Body.Jobs.Count>0,"Erste Stallarbeit");  // ↳ Ruft Until auf
        decimal wage=Valley.ShiftWage(kalle.Rate,240),water=v.S.Water.Total;  // ↳ Legt wage, water vom Typ decimal an
        // The trough needs the one watering can. The owner is told who holds it and may still do other work at the stable.
        var mine=v.Order("water",v.By(bed.Id)!.At);  // ↳ Initialisiert mine mit v.Order("water",v.By(bed.Id)!.At)
        var same=v.Poultry(coop,"water");  // ↳ Initialisiert same mit v.Poultry(coop,"water")
        var hand=v.ActionsAt(coop).Single(x=>x.Key=="hen_water");  // ↳ Initialisiert hand mit den eindeutigen Treffer aus v.ActionsAt(coop)
        Check(kalle.Body.Jobs.Single().Tool=="hen_water"&&v.CanHolder==kalle&&v.CanUse=="bei Kalle"&&v.StaffKit(kalle).SequenceEqual(new[]{"Gießkanne"})&&  // ↳ Prüft kalle.Body.Jobs.Single().Tool=…
            !mine.Ok&&mine.Message.StartsWith("Die Gießkanne ist für Kalle Voss reserviert (Tränke füllen · Hühnerstall).")&&  // ↳ Ergänzt die Argumente von Check
            !same.Ok&&same.Message.StartsWith("Kalle Voss ist für diese Stallarbeit bereits eingeteilt (Tränke füllen).")&&  // ↳ Ergänzt die Argumente von Check
            !hand.Ready&&hand.Reason==same.Message&&v.Player.Jobs.Count==0&&Wages(v)==wage,"Gerätekonflikt an der Tränke · "+mine.Message+" · "+same.Message);  // ↳ Ergänzt die Argumente von Check
        Check(v.QuoteStaff("kalle","hen_water",coop) is {Ok:false,Code:"taken",Reason:"Bereits vorgemerkt."}&&  // ↳ Prüft „Angebot für Futter und Eier“
            v.QuoteStaff("kalle","hen_feed",coop) is {Ok:true,Kit:"Hühnerfutter",Cost:>0} offer&&offer.Start>=v.F.Minutes&&offer.End>offer.Start&&  // ↳ Ruft v.QuoteStaff auf
            v.QuoteStaff("kalle","hen_collect",coop) is {Ok:true,Kit:"Erntekiste"},"Angebot für Futter und Eier");  // ↳ Ruft v.QuoteStaff auf
        Accept(v.Poultry(coop,"care"));  // ↳ Prüft den Erfolg von v.Poultry(coop,"care")
        var parallel=Reload(v);  // ↳ Lädt zwei rechtmäßige Tätigkeiten am selben Stall.
        Check(parallel.Player.Jobs.Single().Tool=="hen_care"&&parallel.Employee("kalle")!.Body.Jobs.Single().Tool=="hen_water","Stallpflege und Tränke bleiben getrennt");  // ↳ Die Tränke sperrt die Stallpflege auch nach dem Laden nicht.
        Check(v.OpenStaffTasks().Single(t=>t.Tool=="hen_care").Holder=="Du","Pflege beim Hofbesitzer");  // ↳ Prüft „Pflege beim Hofbesitzer“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(flock is {Cared:true,Joy:72},"Eigene Stallpflege neben dem Personal");  // ↳ Prüft „Eigene Stallpflege neben dem Personal“
        Valley Halfway(string tool){  // ↳ Definiert die lokale Funktion Halfway
            Until(v,()=>v.Employee("kalle") is {} k&&k.Body.Work>0&&k.Body.Jobs[0].Tool==tool,"Schritt "+tool);  // ↳ Ruft Until auf
            var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
            v=ValleyStore.Decode(saved);  // ↳ Setzt v auf ValleyStore.Decode(saved)
            Check(ValleyStore.Encode(v).SequenceEqual(saved),"Neuladen im Schritt "+tool);  // ↳ Prüft ValleyStore.Encode(v)…
            kalle=v.Employee("kalle")!;flock=v.S.Flocks.Single();  // ↳ Setzt kalle auf v.Employee("kalle")!
            Until(v,()=>kalle.Body.Jobs.FirstOrDefault()?.Tool!=tool,"Abschluss "+tool);  // ↳ Ruft Until auf
            return v;  // ↳ Liefert v
        }  // ↳ Ende von Halfway
        v=Halfway("hen_water");  // ↳ Setzt v auf Halfway("hen_water")
        Check(flock is {Water:2,Feed:0}&&v.S.Water.Total==water+2&&v.StaffTotals.Tasks==1&&v.CanHolder==null&&v.CanUse=="frei"&&v.Order("water",v.By(v.F.Tiles.Single().Id)!.At).Ok,"Tränke einmal gefüllt, Kanne wieder frei");  // ↳ Prüft „Tränke einmal gefüllt, Kanne wieder frei“
        v.Cancel();  // ↳ Ruft v.Cancel auf
        v=Halfway("hen_feed");  // ↳ Setzt v auf Halfway("hen_feed")
        Check(flock is {Water:2,Feed:2}&&v.F.Items["wheat"]==36&&v.StaffTotals.Tasks==2&&!v.Poultry(coop,"feed").Ok,"Futter einmal gebucht");  // ↳ Prüft „Futter einmal gebucht“
        // The newest fertile egg stays in the nest while a brood is possible. It is the owner's decision.
        v=Halfway("hen_collect");  // ↳ Setzt v auf Halfway("hen_collect")
        Check(flock.Eggs.Count==1&&flock.CanBreed&&flock.BreedingEgg==flock.Eggs[0]&&v.LoadUnits(kalle)==1&&v.F.Stats["eggs"]==1&&Lots(v,"egg")==1&&  // ↳ Prüft „Ein Ei in der Kiste, das Brutei bleibt“
            Free(v,"egg")==0&&v.StaffTotals.Tasks==3&&!v.OpenStaffTasks().Any(t=>t.Tool=="hen_collect")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.QuoteStaff("kalle","hen_collect",coop) is {Ok:false,Code:"task"},"Ein Ei in der Kiste, das Brutei bleibt");  // ↳ Ruft v.QuoteStaff auf
        Accept(v.Poultry(coop,"breed"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(coop,"breed")
        Until(v,()=>kalle.Load==null,"Eier am Haus");  // ↳ Ruft Until auf
        Check(flock is {Brood:Flock.BroodDays}&&flock.Eggs.Count==0&&Free(v,"egg")==1&&v.S.Lots.Single(l=>l.K=="egg") is {Source:var source,Day:2}&&source==coop,"Brut aus dem geschonten Ei, Ei im Lager");  // ↳ Prüft „Brut aus dem geschonten Ei, Ei im Lager“
        EnterpriseTests.Audit(v,StablePaidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        // The garden comes after the stable, with the same watering can.
        Until(v,()=>kalle.Body.Jobs.Count==0&&kalle.Body.Next==null&&v.StaffTotals.Tasks==4,"Gießen nach der Stallrunde");  // ↳ Ruft Until auf
        Accept(v.SendHome("kalle"));  // ↳ Prüft den Erfolg von v.SendHome("kalle")
        Until(v,()=>!kalle.OnDuty,"Schichtende");  // ↳ Ruft Until auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        kalle=v.Employee("kalle")!;flock=v.S.Flocks.Single();  // ↳ Setzt kalle auf v.Employee("kalle")!
        Check(Wages(v)==wage&&v.Payroll.Single()==new WageSlip(2,"kalle",240,wage,"Schicht")&&kalle.Practice["animals"]==3&&kalle.Practice["care"]==1&&  // ↳ Prüft „Lohn, Wasser und Futter je einmal“
            v.Game.Wet(v.F.Tiles.Single())&&v.OpenStaffTasks().Count==0&&flock is {Water:2,Feed:2,Cared:true}&&v.F.Items["wheat"]==36,"Lohn, Wasser und Futter je einmal");  // ↳ Ruft v.Game.Wet mit v.F.Tiles.Single() auf
        EnterpriseTests.Audit(v,StablePaidIn);  // ↳ Ruft EnterpriseTests.Audit auf
        Console.WriteLine($"OK PERSONAL Stallrunde · Tränke 2 l, Futter 2 Portionen und 1 Ei je einmal gebucht, Gießkanne für die Tränke reserviert, Brutei bleibt im Nest, Laden mitten in jedem der 3 Schritte, Lohn {Euro.Show(wage)} einmal");  // ↳ Gibt $"OK PERSONAL Stallrunde ·… aus
    }  // ↳ Ende von StableRound

    // Seven days in which nobody but the staff looks after the stable: Selma on her working days, a booked
    // temp at the weekend and whenever she is ill. Feed, water, eggs and wages once each, with and without loading alike.
    static void StableWeek(){  // ↳ Definiert die Aktion StableWeek
        static (string data,string facts) Play(bool reload){  // ↳ Definiert die lokale Funktion Play
            var random=new Random(263);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
            var (v,coop)=Stable();  // ↳ Setzt var (v,coop) auf Stable()
            Accept(v.Poultry(coop,"feed"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(coop,"feed")
            Accept(v.Poultry(coop,"water"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(coop,"water")
            Accept(v.Engage("selma",Contract.Vollzeit));Accept(v.Engage("kalle",Contract.Aushilfe));Accept(v.Engage("frieda",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("selma",Contract…
            Check(Valley.StaffTools.Where(Stall).All(tool=>Duty(v.Employee("selma")!,tool)==1)&&v.PlanText(v.Employee("selma")!)=="Mo Di Mi Do Fr 08:00–16:00","Tierwirtin mit allen Stallaufgaben");  // ↳ Prüft „Tierwirtin mit allen Stallaufgaben“
            v=Night(v);  // ↳ Setzt v auf Night(v)
            int wheat=v.F.Items["wheat"],saves=0,own=0,ill=0,rounds=0;  // ↳ Legt wheat, saves, own, ill, rounds vom Typ int an
            decimal cash=v.F.Money,used=v.S.Water.Total;  // ↳ Legt cash, used vom Typ decimal an
            List<string> cover=[];  // ↳ Initialisiert cover mit []
            for(int day=3;day<=9;day++){  // ↳ Wiederholt den Schritt, solange day<=9
                Check(v.F.Day==day&&v.S.Flocks.Single() is {Feed:0,Water:0,Cared:false},$"Morgen von Tag {day}");  // ↳ Prüft v.F.Day==day&&v.S.Flocks.Single(…
                // The contract decides who comes. A day off or a sick note is covered by a temp booked for two hours.
                var plan=v.PlannedShift(v.Employee("selma")!,day);  // ↳ Initialisiert plan mit v.PlannedShift(v.Employee("selma")!,day)
                string who=plan is {Kind:"Schicht"}?"selma":new[]{"kalle","frieda"}.First(key=>v.BookingBlock(key,day,480,120)=="");  // ↳ Initialisiert who mit je nach plan is {Kind:"Schicht"} entweder "selma" oder new[]{"kalle"…
                if(who=="selma")own++;  // ↳ Erhöht own um eins, falls who=="selma"
                else{  // ↳ Führt den Alternativzweig aus
                    Accept(v.BookShift(who,day,480,120));  // ↳ Prüft den Erfolg von v.BookShift(who,day,480,120)
                    cover.Add($"{Valley.WeekdayNames[Valley.Weekday(day)]} {v.Employee(who)!.Name.Split(' ')[0]}");  // ↳ Ergänzt $"{Valley.WeekdayNames[Valley… in cover
                    if(plan!=null)ill++;  // ↳ Erhöht ill um eins, falls plan!=null
                }  // ↳ Ende von Alternativzweig
                decimal nest=v.F.Stats["eggs"];  // ↳ Initialisiert nest mit v.F.Stats["eggs"]
                while(v.F.Minutes<1020){  // ↳ Wiederholt den Block, solange v.F.Minutes<1020
                    v.Advance(1+random.Next(12));  // ↳ Rückt die Simulation um 1+random.Next(12) vor
                    v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
                    bool save=random.Next(4)==0;  // ↳ Initialisiert save mit random.Next(4)==0
                    if(save&&reload){v=Reload(v);saves++;}  // ↳ Führt den Zweig aus, wenn save&&reload
                }  // ↳ Ende von while-Schleife
                var flock=v.S.Flocks.Single();  // ↳ Initialisiert flock mit den eindeutigen Treffer aus v.S.Flocks
                if(v.F.Stats["eggs"]>nest)rounds++;  // ↳ Erhöht rounds um eins, falls v.F.Stats["eggs"]>nest
                Check(flock.Feed==flock.Need&&flock.Water==flock.Need&&(flock.Cared||who!="selma")&&flock.Eggs.Count==1&&flock.CanBreed&&  // ↳ Prüft flock.Feed==flock.Need&&flock…
                    v.Player.Jobs.Count==0&&v.Crew.All(w=>!w.OnDuty&&w.Load==null)&&v.CanHolder==null&&OneWageADay(v)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    v.Payroll.Single(p=>p.Day==day&&p.Kind=="Schicht").Who==who,  // ↳ Verknüpft die Teilausdrücke mit ==
                    $"Abend von Tag {day} · {who} · Trog {flock.Feed}/{flock.Water} · gepflegt {flock.Cared} · Nest {flock.Eggs.Count} · Lohnzettel {string.Join(",",v.Payroll.Where(p=>p.Day==day).Select(p=>p.Who+" "+p.Kind))}");  // ↳ Übergibt $"Abend von Tag {day} · {who} · Trog…
                EnterpriseTests.Audit(v,StablePaidIn);  // ↳ Ruft EnterpriseTests.Audit auf
                if(day==9)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls day==9
                Accept(v.Finish());v.FlushNotes();  // ↳ Prüft den Erfolg von v.Finish()
                if(reload)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls reload
            }  // ↳ Ende von Zählschleife
            var stall=v.S.Flocks.Single();  // ↳ Initialisiert stall mit den eindeutigen Treffer aus v.S.Flocks
            int laid=v.F.Reports.Sum(r=>r.Log.Eggs),collected=(int)v.F.Stats["eggs"];  // ↳ Legt laid, collected vom Typ int an
            decimal wages=v.Payroll.Sum(p=>p.Amount);  // ↳ Initialisiert wages mit die Summe für v.Payroll
            var eggs=v.S.Lots.Where(l=>l.K=="egg").ToArray();  // ↳ Initialisiert eggs mit ein Array aus v.S.Lots.Where(l=>l.K=="egg")
            decimal labour=eggs.Sum(l=>v.Books.Lots.TryGetValue(l.Origin,out var pool)?pool.Parts.GetValueOrDefault(Valley.LabourPart):0)+  // ↳ Initialisiert labour mit eggs.Sum(l=>v.Books.Lots.TryGetValue(l…
                v.Books.Centres.Values.Sum(c=>c.Parts.GetValueOrDefault(Valley.LabourPart));  // ↳ Ruft Sum auf
            Check(v.F.Items["wheat"]==wheat-14&&v.S.Water.Total==used+14&&laid==collected+1&&eggs.Sum(l=>l.N)==collected&&eggs.All(l=>l.Source==coop)&&  // ↳ Prüft v.F.Items["wheat"]==wheat-14&&v…
                own+cover.Count==7&&own>=3&&cash-v.F.Money==wages&&v.StaffTotals.Shifts==7&&v.StaffTotals.Tasks==14+own+rounds&&stall.Joy>=85&&eggs.Any(l=>l.Q==2)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                labour>0&&labour<wages&&v.Earnings(7).IdleLabour==wages-labour,  // ↳ Verknüpft die Teilausdrücke mit >
                $"Woche · Weizen {wheat-v.F.Items["wheat"]} · Wasser {v.S.Water.Total-used} · gelegt {laid} · gesammelt {collected} · Chargen {eggs.Sum(l=>l.N)} · {v.StaffTotals} · eigene Tage {own} · Sammelgänge {rounds} · beste Güte {eggs.Where(l=>l.Q==2).Sum(l=>l.N)} · Löhne {wages} · Kasse {cash-v.F.Money} · Wohlbefinden {stall.Joy} · Lohn auf Eiern {labour} · ohne Zuordnung {v.Earnings(7).IdleLabour}");  // ↳ Übergibt $"Woche · Weizen {wheat-v.F.Items["wheat"…
            return (Canon(v),$"7 Tage ohne eigene Stallarbeit · Selma Aydin an {own} Tagen, Aushilfe an {cover.Count} ({string.Join(", ",cover)}{(ill>0?$", davon {ill} wegen Krankheit":"")}) · 14 Portionen Futter, 14 l Wasser · {collected} Eier gesammelt, davon {eggs.Where(l=>l.Q==2).Sum(l=>l.N)} in bester Güte · Wohlbefinden {stall.Joy} % · {v.StaffTotals.Tasks} Arbeiten · Löhne {Euro.Show(wages)}, davon {Euro.Show(labour)} auf Eiern und Stall"+(reload?$" · {saves} Zwischenstände":""));  // ↳ Liefert (Canon(v),$"7 Tage ohne eigene Stallarbeit…
        }  // ↳ Ende von Play
        var straight=Play(false);var loaded=Play(true);  // ↳ Initialisiert straight mit Play(false)
        Check(straight.data==loaded.data,"Speichern und Laden ändern die Stallwoche");  // ↳ Prüft „Speichern und Laden ändern die Stallwoche“
        Console.WriteLine("OK PERSONAL Stallwoche · "+loaded.facts+" · Verlauf mit und ohne Laden gleich");  // ↳ Gibt "OK PERSONAL Stallwoche · "… aus
    }  // ↳ Ende von StableWeek

    // An older staff book takes the stable on with the first step of the clock. Missing feed is said once a day.
    // Two stables share the grain and nothing is promised twice. The owner's own stable order changes hands.
    static void StableRules(){  // ↳ Definiert die Aktion StableRules
        var (v,coop)=Stable();  // ↳ Setzt var (v,coop) auf Stable()
        Accept(v.Engage("selma",Contract.Aushilfe));Accept(v.Engage("kalle",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("selma",Contract…
        int stable=Valley.StaffTools.Where(Stall).Sum(tool=>1<<Array.IndexOf(Valley.StaffTools,tool));  // ↳ Initialisiert stable mit die Summe für Valley.StaffTools.Where(Stall)
        foreach(var w in v.Crew)w.Duties&=~stable;  // ↳ Verarbeitet jedes w aus v.Crew
        v.S.Staff!.Rules=0;  // ↳ Setzt v.S.Staff!.Rules auf 0
        var old=ValleyStore.Encode(v);  // ↳ Initialisiert old mit ValleyStore.Encode(v)
        v=ValleyStore.Decode(old);  // ↳ Setzt v auf ValleyStore.Decode(old)
        Check(ValleyStore.Encode(v).SequenceEqual(old)&&v.S.Staff!.Rules==0&&v.Crew.All(w=>(w.Duties&stable)==0),"Älteres Personalbuch lädt unverändert");  // ↳ Prüft „Älteres Personalbuch lädt unverändert“
        v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
        var selma=v.Employee("selma")!;var kalle=v.Employee("kalle")!;  // ↳ Initialisiert selma mit v.Employee("selma")!
        Check(v.S.Staff!.Rules==Valley.StaffRules&&(selma.Duties&stable)==stable&&Duty(kalle,"hen_care")==0&&Duty(kalle,"hen_feed")==1&&  // ↳ Prüft „Stallaufgaben nach dem ersten Schritt“
            v.Notices.Count(n=>n.Text.StartsWith("Angestellte mit Tierpflege versorgen jetzt auch den Hühnerstall."))==1,"Stallaufgaben nach dem ersten Schritt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.SetDuties("kalle",kalle.Duties&~(1<<Array.IndexOf(Valley.StaffTools,"hen_feed")),true));  // ↳ Prüft den Erfolg von v.SetDuties("kalle",kalle…
        v=Reload(v);v.Advance(.05);  // ↳ Setzt v auf Reload(v)
        Check(Duty(v.Employee("kalle")!,"hen_feed")==0&&v.Notices.Count(n=>n.Text.StartsWith("Angestellte mit Tierpflege"))==1,"Abgeschaltete Aufgabe bleibt aus");  // ↳ Prüft „Abgeschaltete Aufgabe bleibt aus“
        var damaged=Reload(v);damaged.S.Staff!.Rules=Valley.StaffRules+1;  // ↳ Initialisiert damaged mit Reload(v)
        try{ValleyStore.Encode(damaged);Check(false,"Unbekannter Regelstand angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        // Not enough grain: Selma does the rest of the round and says it once. Bought feed is taken at once.
        v.F.Items["wheat"]=1;v.F.Money+=50;  // ↳ Setzt v.F.Items["wheat"] auf 1
        Accept(v.BookShift("selma",v.F.Day,v.F.Minutes>=480?(int)Math.Ceiling(v.F.Minutes/5)*5:480,240));  // ↳ Prüft den Erfolg von v.BookShift("selma",v.F.Day,v.F…
        selma=v.Employee("selma")!;  // ↳ Setzt selma auf v.Employee("selma")!
        var flock=v.S.Flocks.Single();  // ↳ Initialisiert flock mit den eindeutigen Treffer aus v.S.Flocks
        Until(v,()=>selma.OnDuty&&flock.Water==flock.Need&&flock.Cared&&selma.Load==null&&selma.Body.Jobs.Count==0&&selma.Body.Next==null,"Stallrunde ohne Futter");  // ↳ Ruft Until auf
        v.Advance(30);  // ↳ Rückt die Simulation um 30 vor
        string shortText="Für den Hühnerstall fehlt Hühnerfutter. Das Personal kann erst füttern, wenn du nachgekauft hast.";  // ↳ Initialisiert shortText mit "Für den Hühnerstall fehlt Hühnerfutter.…
        var warned=v.NewStaffWarnings();  // ↳ Initialisiert warned mit v.NewStaffWarnings()
        Check(flock.Feed==0&&v.F.Items["wheat"]==1&&warned.Count(n=>n.Text==shortText)==1&&v.Notices.Single(n=>n.Text==shortText) is {Count:1,Site:var site}&&site==coop&&  // ↳ Prüft „Fehlendes Futter einmal gemeldet“
            !v.OpenStaffTasks().Any(t=>t.Tool=="hen_feed")&&v.NewStaffWarnings().Count==0,"Fehlendes Futter einmal gemeldet");  // ↳ Ergänzt die Argumente von Check
        v.FlushNotes();v=Reload(v);v.BeginObserving();  // ↳ Ruft v.FlushNotes auf
        selma=v.Employee("selma")!;flock=v.S.Flocks.Single();  // ↳ Setzt selma auf v.Employee("selma")!
        v.Advance(30);  // ↳ Rückt die Simulation um 30 vor
        Check(v.Notices.Single(n=>n.Text==shortText).Count==1&&v.NewStaffWarnings().Count==0,"Nach dem Laden keine zweite Meldung");  // ↳ Prüft „Nach dem Laden keine zweite Meldung“
        Accept(v.Game.Buy("wheat",5));  // ↳ Prüft den Erfolg von v.Game.Buy("wheat",5)
        Until(v,()=>flock.Feed==flock.Need,"Fütterung nach dem Kauf");  // ↳ Ruft Until auf
        Check(v.F.Items["wheat"]==4&&v.Notices.Single(n=>n.Text==shortText).Count==1,"Gekauftes Futter genutzt");  // ↳ Prüft „Gekauftes Futter genutzt“
        // A second stable with one hen. Kalle has promised the last two portions to the first one.
        Accept(v.SendHome("selma"));  // ↳ Prüft den Erfolg von v.SendHome("selma")
        Until(v,()=>!selma.OnDuty,"Schichtende");  // ↳ Ruft Until auf
        Check(v.Build("coop",new(4,1)).Ok,"Zweiter Stall");  // ↳ Prüft „Zweiter Stall“
        int second=v.S.Flocks.Single(f=>f.Id!=coop).Id;  // ↳ Initialisiert second mit v.S.Flocks.Single(f=>f.Id!=coop).Id
        Accept(v.Poultry(second,"hen"));Drain(v);  // ↳ Prüft den Erfolg von v.Poultry(second,"hen")
        v=Night(v);  // ↳ Setzt v auf Night(v)
        kalle=v.Employee("kalle")!;selma=v.Employee("selma")!;  // ↳ Setzt kalle auf v.Employee("kalle")!
        v.F.Items["wheat"]=2;  // ↳ Setzt v.F.Items["wheat"] auf 2
        Accept(v.SetDuties("kalle",kalle.Duties|stable&~(1<<Array.IndexOf(Valley.StaffTools,"hen_care")),false));  // ↳ Prüft den Erfolg von v.SetDuties("kalle",kalle…
        Accept(v.SetDuties("selma",selma.Duties,false));  // ↳ Prüft den Erfolg von v.SetDuties("selma",selma.Duties…
        Accept(v.BookShift("kalle",v.F.Day,480,180));Accept(v.BookShift("selma",v.F.Day,480,180));  // ↳ Prüft den Erfolg von v.BookShift("kalle",v.F.Day,480…
        Until(v,()=>kalle.OnDuty&&selma.OnDuty,"Schichtbeginn zu zweit");  // ↳ Ruft Until auf
        var first=v.S.Flocks.Single(f=>f.Id==coop);var other=v.S.Flocks.Single(f=>f.Id==second);  // ↳ Initialisiert first mit den eindeutigen Treffer aus v.S.Flocks
        Check(first is {Need:2,Feed:0}&&other is {Need:1,Feed:0}&&v.OpenStaffTasks().Count(t=>t.Tool=="hen_feed")==2,"Zwei hungrige Ställe");  // ↳ Prüft „Zwei hungrige Ställe“
        Accept(v.AssignStaff("kalle","hen_feed",coop));  // ↳ Prüft den Erfolg von v.AssignStaff("kalle","hen_feed"…
        var refused=v.QuoteStaff("selma","hen_feed",second);  // ↳ Initialisiert refused mit v.QuoteStaff("selma","hen_feed",second)
        var mine=v.Poultry(second,"feed");  // ↳ Initialisiert mine mit v.Poultry(second,"feed")
        Check(refused is {Ok:false,Code:"fodder"}&&!mine.Ok&&mine.Message.StartsWith("Das letzte Hühnerfutter ist für das Personal vorgemerkt.")&&v.Player.Jobs.Count==0,  // ↳ Prüft refused is {Ok:false…
            "Futter nicht doppelt versprochen · "+refused.Reason+" · "+mine.Message);  // ↳ Übergibt "Futter nicht doppelt versprochen · "…
        Until(v,()=>first.Feed==2,"Fütterung im ersten Stall");  // ↳ Ruft Until auf
        Check(v.F.Items["wheat"]==0&&other.Feed==0,"Futter einmal verbraucht");  // ↳ Prüft „Futter einmal verbraucht“
        // The owner's own order changes hands as it was placed. Grooming stays where the level is missing.
        Accept(v.Game.Buy("wheat",2));  // ↳ Prüft den Erfolg von v.Game.Buy("wheat",2)
        Accept(v.Poultry(second,"feed"));  // ↳ Prüft den Erfolg von v.Poultry(second,"feed")
        var planned=v.Player.Jobs.ToList();  // ↳ Initialisiert planned mit eine Liste aus v.Player.Jobs
        var passed=v.HandOver("selma");  // ↳ Initialisiert passed mit v.HandOver("selma")
        Check(passed.Ok&&passed.Message=="1 Auftrag an Selma Aydin übergeben"&&v.Player.Jobs.Count==0&&selma.Body.Jobs.SequenceEqual(planned),"Eigener Stallauftrag übergeben · "+passed.Message);  // ↳ Prüft passed.Ok&&passed.Message=="1…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Until(v,()=>v.S.Flocks.Single(f=>f.Id==second).Feed==1,"Übergebene Fütterung");  // ↳ Ruft Until auf
        Accept(v.Poultry(coop,"care"));  // ↳ Prüft den Erfolg von v.Poultry(coop,"care")
        var kept=v.HandOver("kalle");  // ↳ Initialisiert kept mit v.HandOver("kalle")
        Check(!kept.Ok&&kept.Message.StartsWith("Hühner pflegen verlangt Tierpflege Stufe 2")&&v.Player.Jobs.Single().Tool=="hen_care","Pflege bleibt beim Besitzer · "+kept.Message);  // ↳ Prüft !kept.Ok&&kept.Message…
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.F.Items["wheat"]==1&&OneWageADay(v),"Futter und Lohn je einmal");  // ↳ Prüft „Futter und Lohn je einmal“
        EnterpriseTests.Audit(v,StablePaidIn+50);  // ↳ Ruft EnterpriseTests.Audit auf
        Console.WriteLine("OK PERSONAL Stallregeln · älteres Personalbuch übernimmt die Stallarbeit beim ersten Schritt, fehlendes Futter einmal gemeldet und nach dem Kauf genutzt, zwei Ställe ohne doppelt versprochenes Futter, eigener Stallauftrag übergeben, Pflege bleibt ohne Stufe 2 beim Besitzer");  // ↳ Gibt "OK PERSONAL Stallregeln ·… aus
    }  // ↳ Ende von StableRules

    // A seed line as the seed bank keeps it, without the generations before it.
    static Strain SeedLine(Valley v,string crop,int seeds){  // ↳ Definiert SeedLine mit Rückgabetyp Strain
        var bank=v.Diary.Bank??=new();  // ↳ Initialisiert bank mit v.Diary.Bank??=new()
        var line=new Strain{Id=bank.Next+1,Crop=crop,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
            Seeds=seeds,Grade=seeds,Saved=seeds};  // ↳ Setzt Seeds auf seeds
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);  // ↳ Ergänzt bank.Next um 2
        v.F.Seeds[crop]+=seeds;  // ↳ Ergänzt v.F.Seeds[crop] um seeds
        return line;  // ↳ Liefert line
    }  // ↳ Ende von SeedLine
    // Planned sowing changes hands with crop, spacing and seed lot. Its seed stays reserved and is used exactly once.
    static void SharedFrame(){  // ↳ Prüft die gemeinsame Bauart bei getrennten Aufträgen auf einem Beet.
        var v=Valley.Create(263);  // ↳ Startet ohne vorhandene Aufträge.
        v.F.Money=300;  // ↳ Deckt die Schichtkosten.
        Accept(v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon));  // ↳ Legt einen gemeinsamen Rahmen an.
        Drain(v);  // ↳ Wartet auf die fertige Fläche.
        Accept(v.SplitBed(v.At(new(0,0))!.Id,false,3));  // ↳ Trennt zwölf und vier Quadratmeter.
        int left=v.At(new(0,0))!.Id,right=v.At(new(3,0))!.Id;  // ↳ Die rechte Fläche erhält den Auftrag.
        Accept(v.Order("hoe",new(6,0)));  // ↳ Ein weiteres Beet darf unabhängig bleiben.
        Drain(v);  // ↳ Schließt das zweite Beet vor Schichtbeginn ab.
        int separate=v.At(new(6,0))!.Id;  // ↳ Merkt sich den unabhängigen Rahmen.
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Wählt eine für Aussaat qualifizierte Aushilfe.
        Accept(v.SetDuties("tomke",0,false));  // ↳ Verhindert zusätzliche selbst gewählte Arbeiten.
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Deckt beide Arbeiten mit derselben Schicht ab.
        Until(v,()=>v.Crew.Single().OnDuty,"Schicht am geteilten Beet");  // ↳ Wartet auf den tatsächlichen Dienstbeginn.
        Accept(v.Order("sow",v.By(right)!.At,"radish"));  // ↳ Belegt ausschließlich den kleinen Teil.
        int free=v.FreeSeed("radish");  // ↳ Die Reservierung darf beim Umbauversuch nicht verschwinden.
        Accept(v.AssignStaff("tomke","sow",right));  // ↳ Übergibt den einzigen eigenen Auftrag.
        void Blocked(string step){  // ↳ Prüft direkte Auswahl und Umweg über den freien Nachbarteil.
            Check(!v.Busy&&v.StaffHolder(step,right)!=null,step+" nur beim Personal");  // ↳ Schließt eine irrtümliche Sperre durch eigene Arbeit aus.
            var before=ValleyStore.Encode(v);  // ↳ Schließt Material, Boden und laufende Wege ein.
            int revision=v.Revision;  // ↳ Auch die Planung muss aktuell bleiben.
            bool direct=v.ChangeBed(right,true).Ok,viaLeft=v.ChangeBed(left,true).Ok;  // ↳ Beide Zugänge ändern denselben Rahmen.
            Check(!direct&&!viaLeft&&revision==v.Revision&&before.SequenceEqual(ValleyStore.Encode(v)),step+" · Rahmen trotz Personalauftrag geändert");  // ↳ Verlangt unveränderte Belegung und Bauart.
        }  // ↳ Ende der Rahmenprüfung.
        Blocked("sow");  // ↳ Die Warteschlange zählt schon auf dem Hinweg.
        Check(!v.JoinBed(left).Ok&&!v.SplitBed(right,true,2).Ok,"Teilung und Vereinigung während der Aussaat");  // ↳ Schützt die geplante Teilfläche.
        Cell[] stroke=[new(3,0),new(3,1),new(9,0)];  // ↳ Streicht über einen belegten Bereich und eine freie Insel.
        var draft=v.InspectPaint(stroke);  // ↳ Schließt eine Ablehnung wegen ungültiger Pinselform aus.
        Check(draft.Ready.SequenceEqual([new Cell(9,0)])&&draft.Skipped.Count==1&&!v.PrepareBeds(stroke,PlotStyle.Paint).Ok&&!v.Busy,  // ↳ Verlangt genau eine gültige Insel und keinen Teilauftrag.
            "Keine Teilbuchung bei Pinselüberschneidung");  // ↳ Auch das freie Stück bleibt unbebaut.
        Accept(v.ChangeBed(separate,true));  // ↳ Eine fremde Beetnummer bleibt umbaubar.
        v=CheckedReload(v,Check);  // ↳ Prüft Reservierung und Rahmen nach dem Laden.
        Blocked("sow");  // ↳ Der Schutz gilt weiterhin.
        Until(v,()=>v.StaffHolder("sow",right)==null,"Aussaat abgeschlossen");  // ↳ Wartet auf die Freigabe.
        Check(v.F.Find(right)!.Crop=="radish"&&v.F.Seeds["radish"]==free,"Saat einmal verbraucht");  // ↳ Prüft die verbrauchte und zuvor vorgemerkte Menge.
        Accept(v.AssignStaff("tomke","water",right));  // ↳ Beauftragt die Pflege derselben Teilfläche.
        Until(v,()=>v.Crew.Single().Body is {Work:>0} worker&&worker.Jobs[0].Tool=="water","Gießen begonnen");  // ↳ Wartet bis zur Arbeit am Beet.
        v=CheckedReload(v,Check);  // ↳ Setzt einen begonnenen Gießauftrag fort.
        Blocked("water");  // ↳ Der Rahmen bleibt während des Gießens gesperrt.
        Accept(v.StopStaff("tomke"));  // ↳ Bricht vor dem Verbrauch ab.
        Accept(v.ChangeBed(left,true));  // ↳ Nach Abbruch ist der Umbau über beide Teile wieder erlaubt.
        v=CheckedReload(v,Check);  // ↳ Prüft die dauerhaft gemeinsame Bauart.
        Check(v.By(left)!.Raised&&v.By(right)!.Raised&&v.F.Find(right)!.Crop=="radish"&&v.CanHolder==null,"Gemeinsamer Rahmen nach Abbruch");  // ↳ Die Kultur bleibt stehen und die Kanne ist frei.
        Console.WriteLine("OK BEETRAHMEN · Personalaussaat und Gießen sperren beide Teile, fremdes Beet frei, Pinselüberschneidung ohne Teilauftrag, Laden und Abbruch");  // ↳ Belegt den Bedienweg in der Kernprobe.
    }  // ↳ Ende der Umbauprobe.

    static void MoveDuringSowing(){  // ↳ Vergleicht denselben Gewächshauswechsel mit und ohne gebundene Aussaat.
        var v=Valley.Create(263);  // ↳ Verwendet den Hof der Gewächshausprobe.
        v.F.Money=5000;  // ↳ Deckt Bau und Aushilfe.
        Accept(v.Build("glass",new(4,4)));  // ↳ Baut einen echten Arbeitsplatz mit eigenem Eingang.
        var house=v.At(new(4,4))!;  // ↳ Merkt sich die ursprüngliche Lage.
        int id=house.Id;  // ↳ Das Beet behält beim Versetzen seine Kennung.
        int portions=Planting.For(Valley.Content.Goods["radish"],0).On(v.F.Find(id)!.SquareMetres).Portions;  // ↳ Berechnet die Aussaat auf der tatsächlichen Beetfläche.
        v.F.Seeds["radish"]=portions;  // ↳ Hält genau eine Aussaat bereit.
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Stellt eine Aushilfe ein.
        Accept(v.SetDuties("tomke",0,false));  // ↳ Verhindert automatische Folgearbeit.
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Bucht die reguläre Frühschicht.
        Until(v,()=>v.Crew.Single().OnDuty,"Schicht im Gewächshaus");  // ↳ Wartet auf den Dienstbeginn.
        Accept(v.Order("sow",house.At,"radish"));  // ↳ Bindet den Saatvorrat an das Gewächshaus.
        Accept(v.AssignStaff("tomke","sow",id));  // ↳ Übergibt die Aussaat vor dem ersten Arbeitsschritt.
        var waiting=Reload(v);  // ↳ Bewahrt den Auftrag vor der Ankunft für die zweite Probe.
        Until(v,()=>v.Crew.Single().Body.Work>0,"Aussaat im Gewächshaus begonnen");  // ↳ Lässt die Aushilfe tatsächlich mit der Arbeit beginnen.
        v=Reload(v);  // ↳ Prüft den Schutz auch nach dem Laden der laufenden Arbeit.
        Check(v.Crew.Single().Body.Work>0,"Aussaatfortschritt nach Laden");  // ↳ Schließt eine bloße Wegreservierung aus.
        var released=Reload(v);  // ↳ Hält die Ausgangslage für die ausdrückliche Freigabe identisch.
        Accept(released.StopStaff("tomke"));  // ↳ Beendet den Auftrag über die Personalsteuerung.
        Cell[] options=[new(3,4),new(5,4),new(4,3),new(-8,4),new(4,-8),new(-8,-8)];  // ↳ Prüft zunächst kurze Verschiebungen mit neuem Eingang.
        var target=options.Select(at=>house with{At=at}).First(x=>x.Door!=house.Door&&released.CheckSite(x,id).Ok);  // ↳ Wählt ausschließlich eine baulich zulässige Lage.
        Accept(released.BuildSite(target,id));  // ↳ Versetzt das Gewächshaus nach bewusster Freigabe.
        released=Reload(released);  // ↳ Kontrolliert die Speicherung der neuen Lage und der freien Saat.
        Check(released.By(id)!.Door==target.Door&&released.FreeSeed("radish")==portions,"Freigabe und neuer Eingang");  // ↳ Der Abbruch verbraucht keine Saat.
        foreach(var farm in new[]{v,waiting}){  // ↳ Schützt laufende und noch ausstehende Aussaat.
            var worker=farm.Crew.Single();  // ↳ Ermittelt die zuständige Person im jeweiligen Spielstand.
            Check(!farm.Busy&&farm.FreeSeed("radish")==0&&farm.CheckSite(house,id).Ok,"Unveränderter Eingang und gebundene Saat");  // ↳ Vermeidet eine pauschale Bausperre.
            var before=ValleyStore.Encode(farm);  // ↳ Hält Fortschritt, Weg, Kosten und Saatbindung fest.
            int revision=farm.Revision;  // ↳ Erkennt einen ungewollten Neuaufbau.
            var preview=farm.CheckSite(target,id);  // ↳ Prüft den Vorschauweg.
            var move=farm.BuildSite(target,id);  // ↳ Versucht dieselbe Lage direkt zu bauen.
            Check(!preview.Ok&&!move.Ok&&preview.Message==move.Message&&move.Message.Contains(worker.Name),  // ↳ Beide Wege müssen die zuständige Person nennen.
                $"Türwechsel bei Aussaat · Vorschau {preview.Ok} · Bau {move.Ok} · Aufträge {worker.Body.Jobs.Count} · freie Saat {farm.FreeSeed("radish")}");  // ↳ Macht einen stillen Auftragsverlust sichtbar.
            Check(revision==farm.Revision&&before.SequenceEqual(ValleyStore.Encode(farm)),"Versetzen verändert gebundene Aussaat");  // ↳ Ablehnung bleibt ohne Nebenwirkung.
        }  // ↳ Ende der beiden Auftragsphasen.
        Until(v,()=>v.StaffHolder("sow",id)==null,"Aussaat am bisherigen Eingang abgeschlossen");  // ↳ Lässt den geschützten Auftrag regulär abschließen.
        v=Reload(v);  // ↳ Sichert die tatsächliche Kultur am ursprünglichen Standort.
        Check(v.By(id)!.Door==house.Door&&v.F.Find(id)!.Crop=="radish"&&v.F.Seeds["radish"]==0,"Aussaat am ursprünglichen Ort");  // ↳ Prüft Standort und einmaligen Saatverbrauch.
        Console.WriteLine("OK GEWÄCHSHAUSWECHSEL · Auftrag und Saat geschützt · alter Eingang erhalten · neuer Eingang nach Abbruch");  // ↳ Kennzeichnet die Gegenprobe.
    }  // ↳ Ende der Versetzprobe.
    static void RemovalDuringSowing(){  // ↳ Prüft den Abbau bei einer an die Aushilfe übergebenen Aussaat.
        var v=Valley.Create(263);  // ↳ Beginnt mit einem neuen Hof ohne laufende Aufträge.
        v.F.Money=300;  // ↳ Deckt Anlage und Schicht ab.
        int portions=Planting.For(Valley.Content.Goods["radish"],0).Portions;  // ↳ Ermittelt den Bedarf eines normalen Beetes.
        v.F.Seeds["radish"]=2*portions;  // ↳ Hält exakt die Saat für zwei Aufträge vor.
        for(int i=0;i<3;i++)Accept(v.Order("hoe",new(2*i,0)));  // ↳ Lässt ein drittes Beet zum Vergleich frei.
        Drain(v);  // ↳ Schließt die Beetarbeiten vor der Übergabe ab.
        int[] beds=v.F.Tiles.Select(t=>t.Id).ToArray();  // ↳ Bewahrt die Kennungen über das Laden hinweg.
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Holt eine für Aussaat geeignete Kraft.
        Accept(v.SetDuties("tomke",0,false));  // ↳ Trennt die Übergabe von automatisch gewählten Tätigkeiten.
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Plant die Schicht am selben Tag.
        Until(v,()=>v.Crew.Single().OnDuty,"Schicht für Abbauprobe");  // ↳ Wartet bis zur möglichen Zuteilung.
        foreach(int id in beds.Take(2)){  // ↳ Reserviert sowohl das erste Ziel als auch einen Folgeauftrag.
            Accept(v.Order("sow",v.By(id)!.At,"radish"));  // ↳ Plant die Aussaat am leeren Beet.
            Accept(v.AssignStaff("tomke","sow",id));  // ↳ Übergibt den Auftrag mit der gebundenen Saat.
        }  // ↳ Beide Aufträge liegen jetzt bei der Aushilfe.
        Until(v,()=>v.Crew.Single().Body.Work>0,"Aussaat vor dem Abbau begonnen");  // ↳ Verlangt bereits geleistete Arbeit.
        var progress=v.Crew.Single().Body.Work;  // ↳ Hält den tatsächlichen Fortschritt für den Ladevergleich fest.
        void Protected(){  // ↳ Prüft vor und nach dem Laden dieselben Bedienwege.
            var body=v.Crew.Single().Body;  // ↳ Holt die Person aus der jeweils aktuellen Hofinstanz.
            Check(!v.Busy&&body.Work==progress&&body.Jobs.Select(j=>j.Id).SequenceEqual(beds.Take(2))&&  // ↳ Schließt eine Sperre durch eigene Arbeit aus.
                v.FreeSeed("radish")==0&&v.F.Seeds["radish"]==2*portions,"Aussaat, Fortschritt und Saatbindung");  // ↳ Die Saat ist noch vorhanden, aber nicht frei.
            var before=ValleyStore.Encode(v);  // ↳ Vergleicht auch den vollständigen Auftrag und die Saatbestände.
            int revision=v.Revision;  // ↳ Erkennt einen unnötigen Neuaufbau der Karte.
            foreach(int id in beds.Take(2)){  // ↳ Schützt laufende und vorgemerkte Aussaat gleichermaßen.
                var preview=v.CanRemoveSite(id);  // ↳ Fragt die Freigabe der Oberfläche ab.
                var removal=v.Dismantle(id);  // ↳ Versucht auch die bestätigte Entfernung direkt.
                Check(!preview.Ok&&!removal.Ok&&preview.Message==removal.Message&&preview.Message.Contains(v.Crew.Single().Name),  // ↳ Besteht auf einem übereinstimmenden Grund mit zuständiger Person.
                    $"Abbau trotz übergebener Aussaat auf Beet {id} · {preview.Message} · {removal.Message}");  // ↳ Nennt das betroffene Beet und den tatsächlichen Ausgang.
            }  // ↳ Beide belegten Ziele müssen erhalten bleiben.
            Check(v.CanRemoveSite(beds[2]).Ok&&revision==v.Revision&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Schließt eine pauschale Sperre und stillen Arbeitsverlust aus.
                "Fremdes Beet gesperrt oder Hof beim Abbauversuch verändert");  // ↳ Meldet ungewollte Nebenwirkungen.
        }  // ↳ Ende der wiederholbaren Abbauprobe.
        Protected();  // ↳ Prüft den laufenden Auftrag im Ausgangshof.
        v=Reload(v);  // ↳ Übernimmt die laufende Arbeit über den echten Spielstand.
        Protected();  // ↳ Verlangt denselben Schutz nach dem Laden.
        Accept(v.StopStaff("tomke"));  // ↳ Löst beide Aufträge ausdrücklich über den Personalweg.
        Check(v.FreeSeed("radish")==2*portions&&v.Crew.Single().Body.Jobs.Count==0,"Abbruch gibt beide Saatmengen frei");  // ↳ Die unverbrauchte Saat ist wieder verfügbar.
        foreach(int id in beds.Take(2))Accept(v.Dismantle(id));  // ↳ Beide zuvor geschützten Beete lassen sich nun abbauen.
        v=Reload(v);  // ↳ Prüft den endgültigen Zustand ohne verwaiste Aufträge.
        Check(beds.Take(2).All(id=>v.By(id)==null)&&v.By(beds[2])!=null&&v.FreeSeed("radish")==2*portions,"Abbau nach Freigabe");  // ↳ Erhält Vergleichsbeet und Saat.
        Console.WriteLine("OK BEETABBAU · laufende und folgende Aussaat vor und nach Laden geschützt · Abbruch gibt Saat und Abbau frei");  // ↳ Belegt den isolierten Schutz der Arbeitsziele.
    }  // ↳ Ende der Abbauprobe.

    static void Sowing(){  // ↳ Definiert die Aktion Sowing
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=300;v.F.Items["compost"]=1;  // ↳ Setzt v.F.Money auf 300
        for(int i=0;i<6;i++)Accept(v.Order("hoe",new(2*i,0)));  // ↳ Wiederholt den Schritt, solange i<6
        Drain(v);  // ↳ Ruft Drain mit v auf
        int radish=Planting.For(Valley.Content.Goods["radish"],0).Portions,pea=Planting.For(Valley.Content.Goods["pea"],0).Portions;  // ↳ Legt radish, pea vom Typ int an
        v.F.Seeds["radish"]=3*radish;  // ↳ Setzt v.F.Seeds["radish"] auf 3*radish
        var line=SeedLine(v,"pea",pea);  // ↳ Initialisiert line mit SeedLine(v,"pea",pea)
        Accept(v.ChooseSeed("pea",line.Id));  // ↳ Prüft den Erfolg von v.ChooseSeed("pea",line.Id)
        int[] bed=v.F.Tiles.Select(t=>t.Id).ToArray();  // ↳ Initialisiert bed mit ein Array aus v.F.Tiles.Select(t=>t.Id)
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        Accept(v.BookShift("tomke",v.F.Day,300,240));Accept(v.BookShift("enno",v.F.Day,300,240));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,300…
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Until(v,()=>tomke.OnDuty&&v.Employee("enno")!.OnDuty,"Schichtbeginn");  // ↳ Ruft Until auf
        decimal sown=v.F.Stats.GetValueOrDefault("sown");  // ↳ Initialisiert sown mit v.F.Stats.GetValueOrDefault("sown")
        Accept(v.Order("sow",At(v,0),"radish"));Accept(v.Order("sow",At(v,1),"radish"));Accept(v.Order("sow",At(v,2),"pea"));  // ↳ Prüft den Erfolg von v.Order("sow",At(v,0),"radish")
        Accept(v.Order("feed",At(v,3)));Accept(v.Order("sow",At(v,3),"radish"));  // ↳ Prüft den Erfolg von v.Order("feed",At(v,3))
        var planned=v.Player.Jobs.ToList();  // ↳ Initialisiert planned mit eine Liste aus v.Player.Jobs
        Check(planned[2].Line==line.Id&&v.FreeSeed("radish")==0&&v.FreeOf("pea",line.Id)==0&&v.Player.Work==0,"Eigene Aussaat geplant");  // ↳ Prüft „Eigene Aussaat geplant“
        // The rows of the task list and who may take them.
        var rows=v.OpenStaffTasks().Where(t=>t.Tool=="sow").ToList();  // ↳ Initialisiert rows mit eine Liste aus v.OpenStaffTasks().Where(t=>t.Tool=="sow")
        Check(rows.Count==4&&rows.All(t=>t.Holder=="Du")&&rows[2].Title=="Aussäen · Erbse · Beet "+bed[2],"Aussaat in der Aufgabenliste · "+string.Join(" | ",rows.Select(t=>t.Title+" "+t.Holder)));  // ↳ Prüft rows.Count==4&&rows.All(t=>t…
        var skill=v.QuoteStaff("enno","sow",bed[0]);  // ↳ Initialisiert skill mit v.QuoteStaff("enno","sow",bed[0])
        Check(!skill.Ok&&skill.Code=="skill"&&skill.Reason.StartsWith("Aussäen verlangt Gartenpflege Stufe 2"),"Aussaat erst ab Stufe 2 · "+skill.Reason);  // ↳ Prüft !skill.Ok&&skill.Code=…
        var quote=v.QuoteStaff("tomke","sow",bed[2]);  // ↳ Initialisiert quote mit v.QuoteStaff("tomke","sow",bed[2])
        Check(quote.Ok&&quote.Kit==$"{v.StrainName(line)} · {(pea==1?"1 Saatportion":$"{pea} Saatportionen")}","Saatposten im Angebot · "+quote.Kit);  // ↳ Prüft quote.Ok&&quote.Kit==$"{v…
        var shared=v.QuoteStaff("tomke","sow",bed[3]);  // ↳ Initialisiert shared mit v.QuoteStaff("tomke","sow",bed[3])
        Check(!shared.Ok&&shared.Code=="taken"&&shared.Reason.StartsWith("An diesem Beet stehen weitere Aufträge von dir"),"Ein Beet bleibt in einer Hand · "+shared.Reason);  // ↳ Prüft !shared.Ok&&shared.Code=…
        // One sowing from the list. The seed lot goes with it and stays reserved.
        Accept(v.AssignStaff("tomke","sow",bed[2]));  // ↳ Prüft den Erfolg von v.AssignStaff("tomke","sow",bed…
        Check(tomke.Body.Jobs.SequenceEqual([planned[2]])&&!v.Player.Jobs.Contains(planned[2])&&v.FreeOf("pea",line.Id)==0&&  // ↳ Prüft „Aussaat einzeln übergeben“
            v.OpenStaffTasks().Single(t=>t.Site==bed[2]).Holder=="Tomke Harms","Aussaat einzeln übergeben");  // ↳ Verknüpft die Teilausdrücke mit ==
        var claim=v.Order("sow",At(v,2),"radish");  // ↳ Initialisiert claim mit v.Order("sow",At(v,2),"radish")
        Check(!claim.Ok&&claim.Message.StartsWith("Tomke Harms ist hier bereits eingeteilt (Aussäen)"),"Beet beim Personal · "+claim.Message);  // ↳ Prüft !claim.Ok&&claim.Message…
        var spent=v.Order("sow",At(v,4),"pea");  // ↳ Initialisiert spent mit v.Order("sow",At(v,4),"pea")
        Check(!spent.Ok&&spent.Message.StartsWith("Zu wenig Saatgut"),"Saat beim Personal vorgemerkt · "+spent.Message);  // ↳ Prüft !spent.Ok&&spent.Message…
        // The rest of the plan through the order book. The bed with two orders stays with the player.
        var passed=v.HandOver("tomke");  // ↳ Initialisiert passed mit v.HandOver("tomke")
        Check(passed.Ok&&passed.Message.StartsWith("2 Aufträge an Tomke Harms übergeben")&&passed.Message.EndsWith("Mehrere Aufträge am selben Ziel bleiben bei dir.")&&  // ↳ Prüft passed.Ok&&passed.Message…
            tomke.Body.Jobs.SequenceEqual([planned[2],planned[0],planned[1]])&&v.Player.Jobs.SequenceEqual([planned[3],planned[4]])&&v.FreeSeed("radish")==0,  // ↳ Ruft tomke.Body.Jobs.SequenceEqual auf
            "Übergabe mit Aussaat · "+passed.Message);  // ↳ Übergibt "Übergabe mit Aussaat · "+passed.Message
        v=Reload(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Reload(v)
        Check(tomke.Body.Jobs.Count(j=>j.Tool=="sow")==3&&v.FreeSeed("radish")==0&&v.FreeOf("pea",line.Id)==0,"Vorgemerkte Saat nach dem Laden");  // ↳ Prüft „Vorgemerkte Saat nach dem Laden“
        // Saved in the middle of the first sowing.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="sow","Aussaat beginnt");  // ↳ Ruft Until auf
        string before=Canon(v);  // ↳ Initialisiert before mit Canon(v)
        v=Reload(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Reload(v)
        Check(Canon(v)==before&&tomke.Body.Work>0,"Mitten in der Aussaat gespeichert und geladen");  // ↳ Prüft „Mitten in der Aussaat gespeichert und geladen“
        Until(v,()=>tomke.Body.Jobs.Count==0&&!v.Busy,"Aussaat erledigt");  // ↳ Ruft Until auf
        var tiles=v.F.Tiles;  // ↳ Initialisiert tiles mit v.F.Tiles
        Check(tiles[0].Crop=="radish"&&tiles[1].Crop=="radish"&&tiles[2].Crop=="pea"&&tiles[3].Crop=="radish"&&tiles[3].Feed&&tiles[4].Crop==""&&  // ↳ Prüft tiles[0].Crop=="radish"&&tiles[1…
            v.StrainOf(tiles[2]).Id==line.Id&&v.StrainOf(tiles[0]).Trade&&v.Line(line.Id)!.Seeds==0&&v.F.Seeds["radish"]==0&&v.F.Seeds["pea"]==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.F.Stats["sown"]==sown+4&&v.StaffTotals.Tasks==3&&tomke.Practice["care"]==3,"Saat genau einmal verbraucht · Linie bleibt · "+  // ↳ Verknüpft die Teilausdrücke mit ==
            string.Join(",",tiles.Select(t=>t.Crop+(t.Feed?"+":"")))+$" · Linie {v.StrainOf(tiles[2]).Id}/{line.Id} · Saat {v.F.Seeds["radish"]} {v.F.Seeds["pea"]} · gesät {v.F.Stats["sown"]-sown} · Arbeiten {v.StaffTotals.Tasks} · Übung {tomke.Practice["care"]}");  // ↳ Ruft string.Join auf
        decimal labour=bed.Take(3).Sum(id=>v.Books.Centres.TryGetValue(id,out var pool)?pool.Parts.GetValueOrDefault(Valley.LabourPart):0);  // ↳ Initialisiert labour mit die Summe für bed.Take(3)
        Check(labour>0&&bed.Take(3).All(id=>v.Books.Centres[id].Parts.GetValueOrDefault(Valley.LabourPart)>0)&&v.Payroll.Count==2&&OneWageADay(v),"Lohnanteil auf den gesäten Beeten · "+labour);  // ↳ Prüft labour>0&&bed.Take(3).All(id=>v…
        // A sowing left at the end of the shift or by a stop is gone, and its seed is free again.
        v.F.Seeds["radish"]=2*radish;  // ↳ Setzt v.F.Seeds["radish"] auf 2*radish
        Accept(v.Order("sow",At(v,4),"radish"));Accept(v.Order("sow",At(v,5),"radish"));  // ↳ Prüft den Erfolg von v.Order("sow",At(v,4),"radish")
        Accept(v.AssignStaff("tomke","sow",bed[4]));Accept(v.AssignStaff("tomke","sow",bed[5]));  // ↳ Prüft den Erfolg von v.AssignStaff("tomke","sow",bed…
        Check(v.FreeSeed("radish")==0&&v.Player.Jobs.Count==0,"Zweite Übergabe");  // ↳ Prüft „Zweite Übergabe“
        var stop=v.StopStaff("tomke");  // ↳ Initialisiert stop mit v.StopStaff("tomke")
        Check(stop.Ok&&stop.Message.Contains("Die geplante Aussaat ist verworfen, die Saat ist wieder frei.")&&v.FreeSeed("radish")==2*radish&&  // ↳ Prüft stop.Ok&&stop.Message.Contains…
            tomke.Body.Jobs.Count==0,"Abbruch gibt die Saat frei · "+stop.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Order("sow",At(v,4),"radish"));Accept(v.Order("sow",At(v,5),"radish"));  // ↳ Prüft den Erfolg von v.Order("sow",At(v,4),"radish")
        Accept(v.AssignStaff("tomke","sow",bed[4]));Accept(v.AssignStaff("tomke","sow",bed[5]));  // ↳ Prüft den Erfolg von v.AssignStaff("tomke","sow",bed…
        Accept(v.SendHome("tomke"));  // ↳ Prüft den Erfolg von v.SendHome("tomke")
        Until(v,()=>!tomke.OnDuty,"Vorzeitiges Schichtende");  // ↳ Ruft Until auf
        Check(v.FreeSeed("radish")>=radish&&Told(v,"schafft die Aussaat an ")&&Told(v,"Die Saat ist wieder frei.")&&tiles[5].Crop=="","Schichtende meldet liegengebliebene Aussaat");  // ↳ Prüft „Schichtende meldet liegengebliebene Aussaat“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK PERSONAL Aussaat · Erbse aus {v.StrainName(line)} und 2 Beete Radieschen an Tomke übergeben, Saat vorgemerkt, mitten in der Aussaat gespeichert und geladen, Saat genau einmal verbraucht, Linie bleibt, Lohnanteil {Euro.Show(labour)} auf den Beeten, Aussaat ab Gartenpflege Stufe 2, Beet mit zwei Aufträgen bleibt beim Spieler, Abbruch und Schichtende geben die Saat frei");  // ↳ Gibt $"OK PERSONAL Aussaat · Erbse… aus
    }  // ↳ Ende von Sowing

    // A foreman hands the owner's planned work to the staff at the start of their shift: the colleagues first, the
    // foreman takes what is left or what needs a higher level. Once per shift, also across a reload.
    static void Foreman(){  // ↳ Definiert die Aktion Foreman
        static string Plan(Valley v)=>string.Join(";",v.Crew.Select(w=>w.Key+":"+string.Join(",",w.Body.Jobs.Select(j=>j.Tool+j.Id))))+  // ↳ Definiert die lokale Funktion Plan
            "|"+string.Join(",",v.Player.Jobs.Select(j=>j.Tool+j.Id));  // ↳ Ergänzt die Deklaration von Plan
        static Valley Day(bool reload){  // ↳ Definiert die lokale Funktion Day
            var v=Farm(6);  // ↳ Initialisiert v mit Farm(6)
            v.F.Money=400;v.F.Items["compost"]=2;  // ↳ Setzt v.F.Money auf 400
            Accept(v.Engage("tomke",Contract.Vollzeit));Accept(v.Engage("enno",Contract.Vollzeit));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
            Accept(v.Appoint("tomke"));  // ↳ Prüft den Erfolg von v.Appoint("tomke")
            v=Night(v);  // ↳ Setzt v auf Night(v)
            Clock(v,478);  // ↳ Ruft Clock auf
            v.F.Tiles[0].Weed=v.F.Tiles[1].Weed=true;  // ↳ Setzt v.F.Tiles[0].Weed auf v.F.Tiles[1].Weed=true
            foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Verarbeitet jedes t aus v.F.Tiles
            Accept(v.Order("water",At(v,2)));Accept(v.Order("water",At(v,3)));Accept(v.Order("weed",At(v,0)));  // ↳ Prüft den Erfolg von v.Order("water",At(v,2))
            Accept(v.Order("weed",At(v,1)));Accept(v.Order("feed",At(v,4)));  // ↳ Prüft den Erfolg von v.Order("weed",At(v,1))
            if(reload)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls reload
            Clock(v,482);  // ↳ Ruft Clock auf
            return v;  // ↳ Liefert v
        }  // ↳ Ende von Day
        var v=Day(false);var same=Day(true);  // ↳ Initialisiert v mit Day(false)
        Check(Plan(v)==Plan(same),"Verteilung mit und ohne Laden gleich · "+Plan(v)+" / "+Plan(same));  // ↳ Prüft Plan(v)==Plan(same)
        var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        var told=v.Notices.Where(n=>n.Text.Contains(" verteilt ")).Select(n=>n.Text).ToList();  // ↳ Initialisiert told mit eine Liste aus v.Notices.Where(n=>n.Text.Contains("…
        Check(told.Count==1&&told[0]=="Tomke Harms verteilt 5 Aufträge aus deinem Arbeitsplan · Enno 4, Tomke 1."&&  // ↳ Prüft told.Count==1&&told[0]=="Tomke…
            v.Player.Jobs.Count==0&&tomke.Body.Jobs.Count(j=>j.Tool=="feed")==1&&enno.Body.Jobs.Count(j=>j.Tool is "water" or "weed")==4,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Vorarbeit verteilt · "+string.Join(" | ",told)+" · "+Plan(v));  // ↳ Übergibt "Vorarbeit verteilt · "+string.Join(" | "…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Clock(v,540);  // ↳ Ruft Clock auf
        Check(v.Notices.Count(n=>n.Text.Contains(" verteilt "))==1,"Nach dem Laden nicht noch einmal verteilt");  // ↳ Prüft „Nach dem Laden nicht noch einmal verteilt“
        Until(v,()=>v.Crew.All(w=>w.Body.Jobs.Count==0),"Verteilte Aufträge");  // ↳ Ruft Until auf
        Check(!v.F.Tiles[0].Weed&&!v.F.Tiles[1].Weed&&v.Game.Wet(v.F.Tiles[2])&&v.Game.Wet(v.F.Tiles[3])&&v.F.Tiles[4].Feed&&  // ↳ Prüft „Verteilte Aufträge erledigt“
            v.F.Items["compost"]==1,"Verteilte Aufträge erledigt");  // ↳ Verknüpft die Teilausdrücke mit ==
        var again=v.Appoint("tomke");  // ↳ Initialisiert again mit v.Appoint("tomke")
        Check(!again.Ok&&again.Message=="Tomke Harms führt die Tagesplanung bereits.","Vorarbeit doppelt · "+again.Message);  // ↳ Prüft !again.Ok&&again.Message=="Tomke…
        Accept(v.Engage("frieda",Contract.Teilzeit));  // ↳ Prüft den Erfolg von v.Engage("frieda",Contract…
        var weak=v.Appoint("frieda");  // ↳ Initialisiert weak mit v.Appoint("frieda")
        Check(!weak.Ok&&weak.Message=="Frieda Albrecht braucht in einem Fach mindestens Stufe 3.","Vorarbeit ohne Stufe 3 · "+weak.Message);  // ↳ Prüft !weak.Ok&&weak.Message=="Frieda…
        Accept(v.Dismiss("frieda"));  // ↳ Prüft den Erfolg von v.Dismiss("frieda")
        Accept(v.Engage("kalle",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("kalle",Contract…
        var spare=v.Appoint("kalle");  // ↳ Initialisiert spare mit v.Appoint("kalle")
        Check(!spare.Ok&&spare.Message=="Die Tagesplanung führt nur, wer einen festen Vertrag hat.","Vorarbeit für Aushilfe · "+spare.Message);  // ↳ Prüft !spare.Ok&&spare.Message=="Die…
        Accept(v.Appoint("enno"));  // ↳ Prüft den Erfolg von v.Appoint("enno")
        Check(v.Foreman==v.Employee("enno")&&!v.Employee("tomke")!.Lead,"Vorarbeit wechselt");  // ↳ Prüft „Vorarbeit wechselt“
        Accept(v.Dismiss("enno"));  // ↳ Prüft den Erfolg von v.Dismiss("enno")
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Foreman==null&&v.Crew.All(w=>!w.Lead),"Kündigung beendet die Vorarbeit");  // ↳ Prüft „Kündigung beendet die Vorarbeit“
        // Without a foreman the plan stays with the owner.
        v=Night(v);  // ↳ Setzt v auf Night(v)
        Clock(v,478);  // ↳ Ruft Clock auf
        foreach(var t in v.F.Tiles)t.Soil.Moisture=10;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        Accept(v.Order("water",At(v,5)));  // ↳ Prüft den Erfolg von v.Order("water",At(v,5))
        Clock(v,482);  // ↳ Ruft Clock auf
        Check(v.Player.Jobs.Any(j=>j.Tool=="water"&&j.Id==v.F.Tiles[5].Id)&&v.Employee("tomke")!.OnDuty&&  // ↳ Prüft „Ohne Vorarbeit bleibt der Plan beim Spieler“
            !v.Employee("tomke")!.Body.Jobs.Any(j=>j.Id==v.F.Tiles[5].Id),"Ohne Vorarbeit bleibt der Plan beim Spieler");  // ↳ Ergänzt die Argumente von Check
        Console.WriteLine("OK PERSONAL Vorarbeit · Tomke verteilt zu Schichtbeginn 5 geplante Aufträge, Enno 4 und Düngen an Tomke, mit und ohne Laden gleich, "+  // ↳ Gibt "OK PERSONAL Vorarbeit · Tomke… aus
            "einmal je Schicht · Stufe 3 und fester Vertrag verlangt, Wechsel und Kündigung beenden die Vorarbeit");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Foreman

    // Mira on fixed weekdays: booked once on such a morning, across loading too, refused without money, ended by the owner.
    static void MiraDays(){  // ↳ Definiert die Aktion MiraDays
        // The farm log holds the current day.
        static decimal Casual(Valley v)=>v.F.Log.Expense.GetValueOrDefault("Aushilfe");  // ↳ Definiert die lokale Funktion Casual
        static int Told(Valley v,string start)=>v.Notices.Count(n=>n.Text.StartsWith(start));  // ↳ Definiert die lokale Funktion Told
        var v=Farm();  // ↳ Initialisiert v mit Farm()
        Check(v.F.Day==1&&Valley.Weekday(1)==0&&v.F.Minutes>=Valley.MiraMorning&&v.NextMiraDay==0&&v.MiraDays==0,"Montag nach dem Morgen");  // ↳ Prüft „Montag nach dem Morgen“
        var same=v.PlanMira(0);  // ↳ Initialisiert same mit v.PlanMira(0)
        Check(!same.Ok&&same.Message=="Die festen Tage sind unverändert."&&v.S.Staff==null,"Unverändert · "+same.Message);  // ↳ Prüft !same.Ok&&same.Message=="Die…
        var plan=v.PlanMira(1|4);  // ↳ Initialisiert plan mit v.PlanMira(1|4)
        Check(plan.Ok&&plan.Message=="Mira kommt fest am Mo, Mi. Der Hof bucht sie an diesen Tagen morgens für je 18,00 €, wenn die Kasse reicht. Erster fester Tag: Tag 3 (Mi).",  // ↳ Prüft plan.Ok&&plan.Message=="Mira…
            "Feste Tage · "+plan.Message);  // ↳ Übergibt "Feste Tage · "+plan.Message
        Check(v.MiraDue(1)==0&&v.MiraDue(2)==0&&v.MiraDue(3)==18&&v.MiraDue(8)==18&&v.MiraDue(10)==18,"Fällige feste Tage ab Mittwoch");  // ↳ Prüft „Fällige feste Tage ab Mittwoch“
        // The cash forecast counts the standing days as fixed payments and names them.
        var outlook=v.Forecast();  // ↳ Initialisiert outlook mit v.Forecast()
        Check(outlook.Days.Single(d=>d.Day==3).Wages==18&&outlook.Days.Where(d=>d.Day!=3).All(d=>d.Wages==0)&&outlook.Fixed==18&&  // ↳ Prüft outlook.Days.Single(d=>d.Day==3)…
            v.ExplainForecast(outlook).Any(t=>t.Contains("Löhne 18,00 €, davon Mira an festen Tagen 18,00 €")),  // ↳ Ruft Any auf
            "Prognose mit festen Tagen · "+string.Join(" | ",v.ExplainForecast(outlook).Take(2)));  // ↳ Übergibt "Prognose mit festen Tagen · "+string.Join…
        v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
        Check(!v.Shift&&Casual(v)==0&&v.NextMiraDay==3&&!v.Crew.Any(),"Der begonnene Montag bleibt ungebucht");  // ↳ Prüft „Der begonnene Montag bleibt ungebucht“
        v=Night(v);v.Advance(.05);  // ↳ Setzt v auf Night(v)
        Check(v.F.Day==2&&!v.Shift&&Casual(v)==0,"Dienstag ohne Buchung");  // ↳ Prüft „Dienstag ohne Buchung“
        v=Night(v);  // ↳ Setzt v auf Night(v)
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
        Check(v.F.Day==3&&v.Shift&&v.S.Trips==0&&Casual(v)==18&&v.F.Money==cash-18&&  // ↳ Prüft v.F.Day==3&&v.Shift&&v.S.Trips=…
            Told(v,"Mira ist heute fest gebucht und übernimmt bis zu vier Marktwege · −18,00 €.")==1,"Mittwoch gebucht · "+Casual(v));  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.MiraDue(3)==0&&v.MiraDue(8)==18,"Gebuchter Mittwoch ist nicht mehr fällig");  // ↳ Prüft „Gebuchter Mittwoch ist nicht mehr fällig“
        var twice=v.Hire();  // ↳ Initialisiert twice mit v.Hire()
        Check(!twice.Ok&&twice.Message=="Mira ist für heute bereits gebucht.","Keine zweite Buchung · "+twice.Message);  // ↳ Prüft !twice.Ok&&twice.Message=="Mira…
        v=Reload(v);Clock(v,600);  // ↳ Setzt v auf Reload(v)
        Check(v.Shift&&Casual(v)==18&&Told(v,"Mira ist heute fest gebucht")==1&&v.NextMiraDay==8,"Nach dem Laden genau einmal gebucht");  // ↳ Prüft „Nach dem Laden genau einmal gebucht“
        // Too little cash: the morning tells why and books nothing.
        v=Night(v);v.Advance(.05);  // ↳ Setzt v auf Night(v)
        var wednesday=v.ForecastChecks().Single(c=>c.Day==3);  // ↳ Initialisiert wednesday mit den eindeutigen Treffer aus v.ForecastChecks()
        Check(wednesday.Planned==18&&wednesday.Paid==18,$"Abgleich zählt Mira als feste Zahlung · geplant {wednesday.Planned}, bezahlt {wednesday.Paid}");  // ↳ Prüft wednesday.Planned==18&&wednesday…
        var friday=v.PlanMira(1|4|16);  // ↳ Initialisiert friday mit v.PlanMira(1|4|16)
        Check(v.F.Day==4&&friday.Message.EndsWith("Erster fester Tag: morgen (Fr).")&&v.NextMiraDay==5,"Freitag dazu · "+friday.Message);  // ↳ Prüft v.F.Day==4&&friday.Message…
        v.F.Money=10;  // ↳ Setzt v.F.Money auf 10
        v=Night(v);v.Advance(.05);  // ↳ Setzt v auf Night(v)
        Check(v.F.Day==5&&!v.Shift&&Casual(v)==0&&Told(v,"Mira ist heute nicht fest gebucht. Eine Schicht kostet 18,00 €.")==1,  // ↳ Prüft v.F.Day==5&&!v.Shift&&Casual(v)=…
            $"Ohne Geld keine Buchung · Tag {v.F.Day} Schicht {v.Shift} Aushilfe {Casual(v)} · "+string.Join(" | ",v.Notices.Select(n=>n.Text).Where(t=>t.StartsWith("Mira"))));  // ↳ Übergibt $"Ohne Geld keine Buchung · Tag {v.F.Day}…
        v=Reload(v);v.F.Money=100;v.Advance(.05);  // ↳ Setzt v auf Reload(v)
        Check(!v.Shift&&Casual(v)==0,"Ein abgelehnter Morgen bleibt abgelehnt");  // ↳ Prüft „Ein abgelehnter Morgen bleibt abgelehnt“
        // Played through the night: the booking comes at 06:00 of the next standing day.
        Accept(v.PlanMira(32));  // ↳ Prüft den Erfolg von v.PlanMira(32)
        Until(v,()=>v.F.Day==6&&v.F.Minutes>=Valley.MiraMorning-5,"Samstag kurz vor 06:00");  // ↳ Ruft Until auf
        Check(!v.Shift&&Casual(v)==0,"Vor 06:00 nicht gebucht");  // ↳ Prüft „Vor 06:00 nicht gebucht“
        Until(v,()=>v.F.Minutes>=Valley.MiraMorning+1,"Samstag 06:01");  // ↳ Ruft Until auf
        Check(v.Shift&&Casual(v)==18,"Um 06:00 gebucht · "+Casual(v));  // ↳ Prüft v.Shift&&Casual(v)==18
        var stop=v.PlanMira(0);  // ↳ Initialisiert stop mit v.PlanMira(0)
        Check(stop.Ok&&stop.Message=="Mira kommt nicht mehr an festen Tagen. Einzelne Tage buchst du im Handel."&&v.NextMiraDay==0,"Feste Tage beendet · "+stop.Message);  // ↳ Prüft stop.Ok&&stop.Message=="Mira…
        v=Night(v);v.Advance(.05);  // ↳ Setzt v auf Night(v)
        Check(v.F.Day==7&&!v.Shift&&Casual(v)==0,"Ohne feste Tage keine Buchung");  // ↳ Prüft „Ohne feste Tage keine Buchung“
        var damaged=Reload(v);damaged.S.Staff!.Mira=128;  // ↳ Initialisiert damaged mit Reload(v)
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Wochentage angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        damaged=Reload(v);damaged.S.Staff!.MiraDay=v.F.Day+1;  // ↳ Setzt damaged auf Reload(v)
        try{ValleyStore.Encode(damaged);Check(false,"Feste Buchung in der Zukunft angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK PERSONAL Mira feste Tage · Mo und Mi gebucht ab dem nächsten Morgen, einmal je Tag auch nach dem Laden, 18,00 € unter Aushilfe, "+  // ↳ Gibt "OK PERSONAL Mira feste Tage ·… aus
            "ohne Geld abgelehnt mit Grund, um 06:00 beim Durchspielen der Nacht, abbestellt ohne Buchung");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von MiraDays

    // An absence of a contract shift gets a proposal: the colleague on call who knows most of the duties, booked once.
    static void ContractCover(){  // ↳ Zwei identische Höfe unterscheiden sich nur durch die bewusst gebuchte Vertretung.
        var v=Farm(1);v.F.Money=300;Ripen(v);  // ↳ Ein reifes Beet bleibt ohne Arbeitskraft stehen.
        Accept(v.Engage("tomke",Contract.Teilzeit,0b0101010,480));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Dienst am Dienstag, Donnerstag und Samstag sowie eine verfügbare Aushilfe.
        v.Employee("tomke")!.Sick=2;Accept(v.SetEveningPriority(true));  // ↳ Die morgen eingeplante Kraft fällt aus.
        var deal=v.DealQuote("radish",new(1,7){Start=1},false,0,quantity:1);Accept(v.SignDeal(deal));  // ↳ Ein Stück ist am nächsten Abend verbindlich zugesagt.
        var before=ValleyStore.Encode(v);var offer=v.CoverFor(v.Employee("tomke")!)!;  // ↳ Dieselbe Vereinbarung und derselbe Ausfall für beide Verläufe.
        decimal sick=Valley.ShiftWage(v.Employee("tomke")!.Rate,240);  // ↳ Die Lohnfortzahlung bleibt auch bei Vertretung bestehen.
        foreach(bool replace in new[]{false,true}){  // ↳ Keine freie Hilfe ohne ausdrückliche Buchung.
            var test=ValleyStore.Decode(before);if(replace)Accept(test.StandIn("tomke"));  // ↳ Nur der Zweig mit Ersatz übernimmt den Dienst.
            Check(test.HarvestRoster(2).Sum(r=>r.Minutes)==(replace?240:0),"Vor der Nacht nur gebuchte Dienste");  // ↳ Der Vorschlag ist keine zweite Schicht.
            test=Night(test);Clock(test,600);test=Reload(test);  // ↳ Tatsächlicher Dienstbeginn, Zeit für die Ernte und beide Rückwege, dann Laden.
            Check(Wages(test)==sick+(replace?offer.Cost:0)&&OneWageADay(test),"Nur Lohnfortzahlung und tatsächlich gebuchte Vertretung");  // ↳ Erst am Arbeitsmorgen bezahlen.
            Check((test.DealStock("radish",0)>0)==replace,"Ernte erst nach echtem Rückweg der Vertretung");  // ↳ Ohne Personal und Spielerauftrag hat der Hof nichts im Lager.
            test=Night(test);var log=test.F.Reports[^1].Log;  // ↳ Am Abholabend allein zählt die eingebrachte Ware.
            Check(test.Deal==null&&log.Sales.GetValueOrDefault("radish")== (replace?1:0)&&log.Income.GetValueOrDefault("Lieferungen")== (replace?deal.Price:0)&&  // ↳ Verkauf und Einnahme stammen ausschließlich aus der erfolgreichen Ernte.
                log.Income.GetValueOrDefault("Vertragsbonus")== (replace?deal.Bonus:0)&&log.Expense.GetValueOrDefault("Vertragsstrafe")== (replace?0:deal.Penalty),"Abholung und Bonus oder ein echter Ausfall");  // ↳ Kein Ausfall aus der bloßen Vorschau.
        }  // ↳ Ende der beiden Vergleichshöfe.
        Console.WriteLine($"OK ERNTEERSATZ · Krankheit mit {Euro.Show(sick)} Lohnfortzahlung · ohne Ersatz {Euro.Show(deal.Penalty)} Strafe · mit Ersatz {Euro.Show(offer.Cost)} Zusatzlohn, {Euro.Show(deal.Price)} Erlös und {Euro.Show(deal.Bonus)} Bonus nach Laden");  // ↳ Fall D verbindet die Schicht mit der tatsächlich gelieferten Ware.
    }  // ↳ Ende der Prüfung bei Ausfall.
    static void StandIn(){  // ↳ Definiert die Aktion StandIn
        var v=Farm();v.F.Money=500;  // ↳ Initialisiert v mit Farm()
        Accept(v.Engage("tomke",Contract.Teilzeit));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        var none=v.StandIn("tomke");  // ↳ Initialisiert none mit v.StandIn("tomke")
        Check(v.CoverFor(tomke)==null&&v.CoverNote(tomke)==""&&!none.Ok&&none.Message=="Tomke Harms fehlt heute und morgen in keiner Schicht.","Kein Ausfall · "+none.Message);  // ↳ Prüft v.CoverFor(tomke)==null&&v…
        v=Night(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Night(v)
        tomke.Sick=3;  // ↳ Setzt tomke.Sick auf 3
        var alone=v.StandIn("tomke");  // ↳ Initialisiert alone mit v.StandIn("tomke")
        Check(v.F.Day==2&&v.MissedShift(tomke,3) is {Start:480,Minutes:240,Kind:"Krank"}&&v.CoverFor(tomke)==null&&!alone.Ok&&  // ↳ Prüft v.F.Day==2&&v.MissedShift(tomke…
            alone.Message=="Für Tomke steht keine Aushilfe auf Abruf bereit. Übergib Aufträge an das übrige Personal oder stelle eine Aushilfe ein.","Ohne Aushilfe · "+alone.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Engage("enno",Contract.Aushilfe));Accept(v.Engage("selma",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("enno",Contract…
        var missing=v.HarvestRoster(3);  // ↳ Mittwoch ist die feste Kraft krank und noch keine Aushilfe gebucht.
        Check(missing.Single(x=>x.Key=="tomke") is {State:"Krank",Minutes:0,Cover.Day:3}&&missing.Sum(x=>x.Minutes)==0,"Ersatzvorschlag ist keine gebuchte Erntezeit");  // ↳ Weder Krankheit noch Vorschlag machen Arbeitsstunden verfügbar.
        var plan=v.CoverFor(tomke)!;  // ↳ Initialisiert plan mit v.CoverFor(tomke)!
        var sub=v.Employee(plan.Key)!;  // ↳ Initialisiert sub mit v.Employee(plan.Key)!
        Check(plan is {Day:3,Start:480,Minutes:240,Why:"Krank"}&&plan.Cost==Valley.ShiftWage(sub.Rate,240)&&sub.Kind==Contract.Aushilfe&&  // ↳ Prüft plan is {Day:3,Start:480…
            v.CoverNote(tomke)==$"Vorschlag: {sub.Name} vertritt Tomke am Tag 3 (Mi) von 08:00 bis 12:00 Uhr für {Euro.Show(plan.Cost)}.",  // ↳ Verknüpft die Teilausdrücke mit ==
            "Vorschlag · "+v.CoverNote(tomke));  // ↳ Übergibt "Vorschlag · "+v.CoverNote(tomke)
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var booked=v.StandIn("tomke");  // ↳ Initialisiert booked mit v.StandIn("tomke")
        Check(booked.Ok&&booked.Message.StartsWith("Vertretung für Tomke   ·   "+sub.Name+" kommt morgen von 08:00 bis 12:00 Uhr")&&  // ↳ Prüft booked.Ok&&booked.Message…
            sub.Booked==new Booking(3,480,240)&&v.F.Money==cash,"Vertretung gebucht · "+booked.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        var twice=v.StandIn("tomke");  // ↳ Initialisiert twice mit v.StandIn("tomke")
        Check(v.StandInBy(tomke)==sub&&!twice.Ok&&twice.Message==$"{sub.Name} vertritt Tomke am Tag 3 (Mi) von 08:00 bis 12:00 Uhr."&&v.CoverFor(tomke)==null&&  // ↳ Prüft v.StandInBy(tomke)==sub&&!twice…
            v.Crew.Count(c=>c.Booked!=null)==1,"Kein zweiter Vorschlag · "+twice.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Reload(v)
        var next=v.HarvestRoster(3);var replacement=next.Single(r=>r.Key==plan.Key);  // ↳ Nur die wirkliche Vertretung am folgenden Tag berücksichtigen.
        Check(next.All(r=>r.Cover==null)&&replacement is {State:"Schicht",Start:480,End:720}&&next.Sum(r=>r.Minutes)==(replacement.Skilled?240:0),"Gebuchte Aushilfe nicht doppelt als Ersatz zählen");  // ↳ Eignung gesondert von der gebuchten Zeit belegen.
        Check(v.CoverNote(tomke)==twice.Message,"Nach dem Laden besetzt");  // ↳ Prüft „Nach dem Laden besetzt“
        v=Night(v);Clock(v,540);  // ↳ Setzt v auf Night(v)
        tomke=v.Employee("tomke")!;sub=v.Employee(plan.Key)!;  // ↳ Setzt tomke auf v.Employee("tomke")!
        Check(v.F.Day==3&&!tomke.OnDuty&&sub.OnDuty&&sub.Until==720&&OneWageADay(v)&&  // ↳ Prüft „Je Person ein Lohn am Mittwoch“
            v.Payroll.Count(p=>p.Day==3&&p.Who=="tomke"&&p.Kind=="Krank")==1&&v.Payroll.Count(p=>p.Day==3&&p.Who==plan.Key&&p.Kind=="Schicht")==1,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Je Person ein Lohn am Mittwoch");  // ↳ Übergibt "Je Person ein Lohn am Mittwoch"
        // Leave works the same. On the day itself only the rest of the shift is proposed.
        v=Night(v);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Night(v)
        tomke.Holidays=1;Accept(v.GrantLeave("tomke",5));  // ↳ Setzt tomke.Holidays auf 1
        Check(v.HarvestRoster(5).Single(r=>r.Key=="tomke") is {State:"Urlaub",Minutes:0,Cover.Day:5},"Am Urlaubstag kein Erntedienst");  // ↳ Geplante Abwesenheit darf keinen Arbeitsbeitrag liefern.
        Console.WriteLine("OK ERNTESCHICHT · Krankheit und Urlaub ohne Zeitgutschrift, Vorschlag und echte Vertretung nach Laden getrennt");  // ↳ Am selben Hof folgt die bisherige Probe der verbleibenden Schicht.
        Check(v.CoverFor(tomke) is {Day:5,Start:480,Minutes:240,Why:"Urlaub"},"Urlaub am Freitag");  // ↳ Prüft „Urlaub am Freitag“
        v=Night(v);Clock(v,540);tomke=v.Employee("tomke")!;  // ↳ Setzt v auf Night(v)
        var rest=v.CoverFor(tomke);  // ↳ Initialisiert rest mit v.CoverFor(tomke)
        Check(rest is {Day:5,Why:"Urlaub"}&&rest.Start>=540&&rest.Start%5==0&&rest.Start+rest.Minutes<=720&&rest.Minutes>=120&&rest.Minutes%30==0,  // ↳ Prüft rest is {Day:5,Why:"Urlaub"}&&re…
            $"Rest des Urlaubstags · {rest?.Start} {rest?.Minutes}");  // ↳ Übergibt $"Rest des Urlaubstags · {rest?.Start}…
        Accept(v.StandIn("tomke"));  // ↳ Prüft den Erfolg von v.StandIn("tomke")
        Check(v.Crew.Count(c=>c.Booked is {Day:5})==1&&v.CoverFor(tomke)==null,"Vertretung für den Rest des Tages");  // ↳ Prüft „Vertretung für den Rest des Tages“
        // The stand-in stays longer: one hour at a time, paid at once with a quarter on top, two hours a day at most.
        Until(v,()=>v.Crew.Any(c=>c.Booked==null&&c.OnDuty),"Vertretung im Dienst");  // ↳ Ruft Until auf
        var late=v.Crew.First(c=>c.OnDuty);  // ↳ Initialisiert late mit v.Crew.First(c=>c.OnDuty)
        int until=late.Until,content=late.Content;  // ↳ Legt until, content vom Typ int an
        decimal before=v.F.Money,hour=Valley.ShiftWage(late.Rate*1.25m,60);  // ↳ Legt before, hour vom Typ decimal an
        var more=v.Overtime(late.Key);  // ↳ Initialisiert more mit v.Overtime(late.Key)
        Check(more.Ok&&late.Until==until+60&&v.F.Money==before-hour&&v.OvertimeToday(late)==60&&late.Content<content&&  // ↳ Prüft more.Ok&&late.Until==until+60&&v…
            v.Payroll.Count(p=>p.Day==5&&p.Who==late.Key&&p.Kind=="Überstunden")==1&&OneWageADay(v),"Überstunde · "+more.Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Overtime(late.Key));  // ↳ Prüft den Erfolg von v.Overtime(late.Key)
        var third=v.Overtime(late.Key);  // ↳ Initialisiert third mit v.Overtime(late.Key)
        Check(!third.Ok&&third.Message.EndsWith("macht heute schon 2 Überstunden.")&&late.Until==until+120&&v.F.Money==before-2*hour,"Höchstens zwei Überstunden · "+third.Message);  // ↳ Prüft !third.Ok&&third.Message…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.OvertimeToday(v.Employee(late.Key)!)==120&&v.Employee(late.Key)!.Until==until+120,"Überstunden nach dem Laden");  // ↳ Prüft „Überstunden nach dem Laden“
        Until(v,()=>!v.Employee(late.Key)!.OnDuty,"Schichtende nach den Überstunden");  // ↳ Ruft Until auf
        Check(v.F.Minutes>=until+120,"Schicht endet erst nach den Überstunden");  // ↳ Prüft „Schicht endet erst nach den Überstunden“
        Console.WriteLine($"OK PERSONAL Vertretung · Krankheit am Mittwoch: Vorschlag {sub.Name.Split(' ')[0]} 08:00–12:00 für {Euro.Show(plan.Cost)}, "+  // ↳ Gibt $"OK PERSONAL Vertretung ·… aus
            "einmal gebucht, danach besetzt auch nach dem Laden, je Person ein Lohn · Urlaub am Freitag ab jetzt für den Rest der Schicht · ohne Aushilfe mit Grund · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"Überstunden: {late.Name.Split(' ')[0]} bleibt zweimal eine Stunde länger, je {Euro.Show(hour)} mit Zuschlag sofort gebucht, die dritte abgelehnt, nach dem Laden gleich");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von StandIn

    // Die Hofpost meldet nur dringende Arbeit und schlägt eine bezahlte Stunde vor.
    static void Urge(){  // ↳ Vergleicht normale und dringende Aufgaben gegen Schichtende.
        var v=Farm();v.F.Money=200;  // ↳ Ermittelt v mit Farm();v.F.Money=200
        foreach(var t in v.F.Tiles)t.Weed=true;  // ↳ Steuert die Schleife mit var t in v.F.Tiles)t.Weed=true;
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        Accept(v.BookShift("tomke",v.F.Day,480,120));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        var w=v.Employee("tomke")!;  // ↳ Ermittelt w mit v.Employee("tomke")!
        int Urged(Valley x)=>x.Notices.Count(n=>n.Text.StartsWith("Tomke Harms hat noch bis",StringComparison.Ordinal));  // ↳ Definiert Urged für WorkforceTests.
        Clock(v,575);  // ↳ Ruft Clock auf.
        Check(w.OnDuty&&v.UrgentFor(w)==0&&Urged(v)==0,"Ohne dringende Arbeit kein Vorschlag");  // ↳ Prüft w.OnDuty&&v.UrgentFor(w)==0&&Urged(v)==0,"Ohne dringende Arbeit…
        // Hoher Vorrang für die Pflege löst erst kurz vor Ende der Schicht einen Hinweis aus.
        var u=Farm(12);u.F.Money=200;  // ↳ Ermittelt u mit Farm(12);u.F.Money=200
        foreach(var t in u.F.Tiles)t.Weed=true;  // ↳ Steuert die Schleife mit var t in u.F.Tiles)t.Weed=true;
        Accept(u.Engage("tomke",Contract.Aushilfe));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        Accept(u.SetAreaRank("care",2));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        Accept(u.SetAreaRank("water",2));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        // Nach der Anlage von zwölf Beeten beginnt der Dienst zur nächsten halben Stunde.
        int start=((int)u.F.Minutes/30+1)*30;  // ↳ Ermittelt start mit ((int)u.F.Minutes/30+1)*30
        Accept(u.BookShift("tomke",u.F.Day,start,120));  // ↳ Ruft Accept auf und prüft das Ergebnis.
        var tomke=u.Employee("tomke")!;  // ↳ Ermittelt tomke mit u.Employee("tomke")!
        Clock(u,start+85);  // ↳ Ruft Clock auf.
        Check(tomke.OnDuty&&Urged(u)==0,"Vor der letzten halben Stunde still");  // ↳ Prüft tomke.OnDuty&&Urged(u)==0,"Vor der letzten halben Stunde…
        Clock(u,start+95);  // ↳ Ruft Clock auf.
        int urgent=u.UrgentFor(tomke);  // ↳ Ermittelt urgent mit u.UrgentFor(tomke)
        Check(urgent>0&&Urged(u)==1&&u.Notices.Single(n=>n.Text.StartsWith("Tomke Harms hat noch bis",StringComparison.Ordinal)) is {Path:"crew"} told&&  // ↳ Prüft urgent>0&&Urged(u)==1&&u.Notices.Single(n=>n.Text.StartsWith("To…
            told.Text.Contains($"Überstunde bis {Valley.Clock(start+180)} Uhr")&&tomke.Urged==u.F.Day,"Vorschlag einmal · "+urgent+" · "+u.OvertimeBlock(tomke));  // ↳ Ruft told.Text.Contains auf.
        var back=Reload(u);  // ↳ Ermittelt back mit Reload(u)
        Clock(back,start+115);  // ↳ Ruft Clock auf.
        Check(Urged(back)==1&&back.Employee("tomke")!.Urged==back.F.Day,"Nach dem Laden kein zweiter Vorschlag");  // ↳ Prüft Urged(back)==1&&back.Employee("tomke")!.Urged==back.F.Day,"Nach…
        var spoiled=Reload(u);spoiled.Employee("tomke")!.Urged=spoiled.F.Day+1;  // ↳ Ermittelt spoiled mit Reload(u);spoiled.Employee("tomke")!.Urged=spoil…
        try{ValleyStore.Encode(spoiled);Check(false,"Vorschlag in der Zukunft angenommen");}catch(InvalidDataException){}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        Console.WriteLine($"OK PERSONAL Überstunde vorgeschlagen · Jäten und Gießen auf Sehr hoch, eine halbe Stunde vor Schichtende {urgent} dringende Aufgaben offen, "+  // ↳ Ruft Console.WriteLine auf.
            $"die Hofpost schlägt eine Überstunde bis {Valley.Clock(start+180)} Uhr einmal vor, nach dem Laden nicht noch einmal · ohne dringende Arbeit kein Vorschlag");  // ↳ Ergänzt den angezeigten Text um die aktuellen Werte.
    }  // ↳ Ende von WorkforceTests

    // Six levels: a work area set higher goes first, a single task pinned Sofort before it, begun work runs to its end,
    // low work rises while it waits, everything survives a reload, damaged levels are refused.
    static void Ranks(){  // ↳ Definiert die Aktion Ranks
        var v=Farm();v.F.Money=200;  // ↳ Initialisiert v mit Farm()
        foreach(int i in (int[])[0,2,4])v.F.Tiles[i].Weed=true;  // ↳ Verarbeitet jedes i aus (int[])[0,2,4]
        Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von v.Engage("tomke",Contract…
        var open=v.OpenStaffTasks();  // ↳ Initialisiert open mit v.OpenStaffTasks()
        Check(open.All(t=>t.Rank==Valley.NormalRank&&t.Why=="")&&v.AreaRank("care")==Valley.NormalRank&&v.S.Staff!.Ranks==null,"Ohne Stufen alles Normal");  // ↳ Prüft „Ohne Stufen alles Normal“
        Accept(v.SetAreaRank("care",2));  // ↳ Prüft den Erfolg von v.SetAreaRank("care",2)
        open=v.OpenStaffTasks();  // ↳ Setzt open auf v.OpenStaffTasks()
        Check(open[0] is {Tool:"weed",Rank:2,Why:"Jäten und Kompost"}&&open.Where(t=>t.Tool=="water").All(t=>t.Rank==Valley.NormalRank),"Jäten zuerst · "+open[0].Title);  // ↳ Prüft open[0] is {Tool:"weed",Rank:2…
        var same=v.SetAreaRank("care",2);  // ↳ Initialisiert same mit v.SetAreaRank("care",2)
        Check(!same.Ok&&!v.SetAreaRank("garden",1).Ok&&!v.SetAreaRank("care",7).Ok,"Unveränderte und ungültige Stufe · "+same.Message);  // ↳ Prüft !same.Ok&&!v.SetAreaRank…
        var herd=v.SetAreaRank("animals",Valley.NormalRank);  // ↳ Die Tiere stehen schon auf Normal.
        Check(same.Message=="Der Bereich Jäten und Kompost hat bereits die Stufe Sehr hoch."&&!herd.Ok&&herd.Message=="Der Bereich Tiere hat bereits die Stufe Normal.",  // ↳ „Der Bereich“ trägt das Verb, bis zum 23.12. „Tiere hat bereits die Stufe Normal.“
            "Gleiche Stufe mit dem Bereich · "+herd.Message);  // ↳ Nennt den Grund bei einer Abweichung.
        int pinned=open.First(t=>t.Tool=="water"&&!v.F.Find(t.Site)!.Weed).Site;  // ↳ Initialisiert pinned mit open.First(t=>t.Tool=="water"&&!v.F.Find(t…
        Accept(v.PinTask("water",pinned,true));  // ↳ Prüft den Erfolg von v.PinTask("water",pinned,true)
        open=v.OpenStaffTasks();  // ↳ Setzt open auf v.OpenStaffTasks()
        Check(open[0] is {Tool:"water",Rank:1,Why:"vorgezogen"}&&open[0].Site==pinned&&!v.PinTask("water",pinned,true).Ok,"Einzeln vorgezogen");  // ↳ Prüft „Einzeln vorgezogen“
        Accept(v.BookShift("tomke",v.F.Day,480,360));  // ↳ Prüft den Erfolg von v.BookShift("tomke",v.F.Day,480…
        var tomke=v.Employee("tomke")!;  // ↳ Initialisiert tomke mit v.Employee("tomke")!
        Until(v,()=>tomke.Body.Jobs.Count>0,"Erster Auftrag");  // ↳ Ruft Until auf
        // Fetching water may come before the watering itself.
        Check(tomke.Body.Jobs.First(j=>j.Tool!="fill") is {Tool:"water"} first&&first.Id==pinned,"Sofort zuerst · "+string.Join(", ",tomke.Body.Jobs.Select(v.StaffJobTitle)));  // ↳ Prüft tomke.Body.Jobs.First(j=>j.Tool!…
        Until(v,()=>tomke.Body.Jobs.FirstOrDefault()?.Tool=="weed","Danach Jäten");  // ↳ Ruft Until auf
        int weeding=tomke.Body.Jobs[0].Id;  // ↳ Initialisiert weeding mit tomke.Body.Jobs[0].Id
        Until(v,()=>v.S.Staff!.Pins==null,"Erledigte Aufgabe verliert die Vorziehung");  // ↳ Ruft Until auf
        // Begun work runs to its end, even when another task is taken first now.
        Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs.FirstOrDefault()?.Tool=="weed","Jäten begonnen");  // ↳ Ruft Until auf
        weeding=tomke.Body.Jobs[0].Id;  // ↳ Setzt weeding auf tomke.Body.Jobs[0].Id
        int next=v.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder=="").Site;  // ↳ Initialisiert next mit v.OpenStaffTasks().First(t=>t.Tool=…
        Accept(v.PinTask("water",next,true));  // ↳ Prüft den Erfolg von v.PinTask("water",next,true)
        v.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
        Check(tomke.Body.Jobs.FirstOrDefault() is {Tool:"weed"} job&&job.Id==weeding&&tomke.Body.Work>0,"Begonnene Arbeit läuft weiter");  // ↳ Prüft „Begonnene Arbeit läuft weiter“
        Until(v,()=>tomke.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==next),"Dann die vorgezogene Aufgabe");  // ↳ Ruft Until auf
        Accept(v.PinTask("water",next,false));  // ↳ Prüft den Erfolg von v.PinTask("water",next,false)
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        Check(ValleyStore.Encode(Reload(v)).SequenceEqual(saved),"Neuladen mit Stufen");  // ↳ Prüft „Neuladen mit Stufen“
        // Low work rises one level per three hours on duty, never above Normal.
        var w2=Farm();w2.F.Money=200;  // ↳ Initialisiert w2 mit Farm()
        Accept(w2.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von w2.Engage("tomke",Contract…
        Accept(w2.SetAreaRank("water",6));  // ↳ Prüft den Erfolg von w2.SetAreaRank("water",6)
        Accept(w2.SetDuties("tomke",w2.Employee("tomke")!.Duties,false));  // ↳ Prüft den Erfolg von w2.SetDuties("tomke",w2.Employee…
        Accept(w2.BookShift("tomke",w2.F.Day,480,360));  // ↳ Prüft den Erfolg von w2.BookShift("tomke",w2.F.Day…
        var idle=w2.Employee("tomke")!;  // ↳ Initialisiert idle mit w2.Employee("tomke")!
        Until(w2,()=>idle.OnDuty,"Schicht ohne Selbstständigkeit");  // ↳ Ruft Until auf
        int from=(int)w2.F.Minutes,dry=w2.OpenStaffTasks().First(t=>t.Tool=="water").Site;  // ↳ Legt from, dry vom Typ int an
        Check(w2.TaskRank("water",dry)==(6,"Gießen"),"Freie Kapazität");  // ↳ Prüft „Freie Kapazität“
        Clock(w2,from+185);  // ↳ Ruft Clock auf
        Check(w2.TaskRank("water",dry) is (5,var why)&&why=="wartet seit 3 h","Nach drei Stunden eine Stufe höher · "+w2.TaskRank("water",dry));  // ↳ Prüft w2.TaskRank("water",dry) is (5…
        w2=Reload(w2);  // ↳ Setzt w2 auf Reload(w2)
        Check(w2.TaskRank("water",dry).Rank==5,"Wartezeit nach dem Laden");  // ↳ Prüft „Wartezeit nach dem Laden“
        Clock(w2,from+365);  // ↳ Ruft Clock auf
        Check(w2.TaskRank("water",dry).Rank==Valley.NormalRank,"Höchstens bis Normal · "+w2.TaskRank("water",dry));  // ↳ Prüft w2.TaskRank("water",dry).Rank=…
        Accept(w2.Order("water",w2.By(dry)!.At));  // ↳ Prüft den Erfolg von w2.Order("water",w2.By(dry)!.At)
        Drain(w2);  // ↳ Ruft Drain mit w2 auf
        for(int i=0;i<200;i++)w2.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<200
        Check(w2.S.Staff!.Waits?.ContainsKey("water "+dry)!=true,"Erledigt vergisst die Wartezeit");  // ↳ Prüft „Erledigt vergisst die Wartezeit“
        // A person's own level replaces the level of the farm for this person only.
        var w3=Farm();w3.F.Money=200;  // ↳ Initialisiert w3 mit Farm()
        foreach(int i in (int[])[0,2])w3.F.Tiles[i].Weed=true;  // ↳ Verarbeitet jedes i aus (int[])[0,2]
        Accept(w3.Engage("tomke",Contract.Aushilfe));  // ↳ Prüft den Erfolg von w3.Engage("tomke",Contract…
        Accept(w3.SetAreaRank("care",2));  // ↳ Prüft den Erfolg von w3.SetAreaRank("care",2)
        Accept(w3.SetPersonRank("tomke","water",1));  // ↳ Prüft den Erfolg von w3.SetPersonRank("tomke","water"…
        var own=w3.Employee("tomke")!;  // ↳ Initialisiert own mit w3.Employee("tomke")!
        Check(w3.AreaRank(own,"water")==1&&w3.AreaRank(own,"care")==2&&w3.AreaRank("water")==Valley.NormalRank&&  // ↳ Prüft „Eigene Stufe einmal und gültig“
            !w3.SetPersonRank("tomke","water",1).Ok&&!w3.SetPersonRank("tomke","garden",2).Ok&&!w3.SetPersonRank("tomke","water",7).Ok&&  // ↳ Ergänzt die Argumente von Check
            !w3.SetPersonRank("nobody","water",2).Ok,"Eigene Stufe einmal und gültig");  // ↳ Ergänzt die Argumente von Check
        Accept(w3.BookShift("tomke",w3.F.Day,480,360));  // ↳ Prüft den Erfolg von w3.BookShift("tomke",w3.F.Day…
        Until(w3,()=>own.Body.Jobs.Any(j=>j.Tool!="fill"),"Erster Auftrag mit eigener Stufe");  // ↳ Ruft Until auf
        Check(own.Body.Jobs.First(j=>j.Tool!="fill").Tool=="water","Eigene Stufe vor der des Hofs · "+string.Join(", ",own.Body.Jobs.Select(w3.StaffJobTitle)));  // ↳ Prüft own.Body.Jobs.First(j=>j.Tool!…
        Check(ValleyStore.Encode(Reload(w3)).SequenceEqual(ValleyStore.Encode(w3)),"Neuladen mit eigener Stufe");  // ↳ Prüft „Neuladen mit eigener Stufe“
        Accept(w3.SetPersonRank("tomke","water",0));  // ↳ Prüft den Erfolg von w3.SetPersonRank("tomke","water"…
        Check(own.Ranks==null&&w3.AreaRank(own,"water")==Valley.NormalRank&&!w3.SetPersonRank("tomke","water",0).Ok,"Wieder wie der Hof");  // ↳ Prüft „Wieder wie der Hof“
        var mixed=Reload(w3);mixed.Employee("tomke")!.Ranks=new(){["water"]=9};  // ↳ Initialisiert mixed mit Reload(w3)
        try{ValleyStore.Encode(mixed);Check(false,"Ungültige eigene Stufe angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        var damaged=Reload(v);damaged.S.Staff!.Ranks=new(){["care"]=7};  // ↳ Initialisiert damaged mit Reload(v)
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Stufe angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        damaged=Reload(v);damaged.S.Staff!.Pins=new(){["dig 3"]=1};  // ↳ Setzt damaged auf Reload(v)
        try{ValleyStore.Encode(damaged);Check(false,"Ungültige Vorziehung angenommen");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Console.WriteLine("OK PERSONAL Vorrang · Jäten auf Sehr hoch vor dem Gießen, ein Beet Sofort vor allem, begonnene Arbeit läuft zu Ende, "+  // ↳ Gibt "OK PERSONAL Vorrang · Jäten auf… aus
            "erledigt endet die Vorziehung · Gießen auf Freie Kapazität steigt nach drei Stunden im Dienst auf Niedrig und höchstens bis Normal, auch nach dem Laden · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "eigene Stufe Sofort für Gießen geht bei Tomke der Stufe des Hofs vor, wieder wie der Hof auf Wunsch · ungültige Stufen abgelehnt · gleiche Stufe mit „Der Bereich Tiere hat bereits die Stufe Normal.“");  // ↳ Schluss der Zeile mit dem Grund, der zu jedem Bereich passt.
    }  // ↳ Ende von Ranks

    static void EveningOrder(){  // ↳ Den Abendvorrang gegen echte Konkurrenz um die nächste Aufgabe prüfen.
        var farm=Farm(2);var ready=farm.F.Tiles[0];ready.Age=ready.Definition.Days;int dry=farm.F.Tiles[1].Id;  // ↳ Die reguläre Ernte käme vor der Gießarbeit.
        Accept(farm.Engage("tomke",Contract.Aushilfe));  // ↳ Dieselbe Person darf beide Aufgaben übernehmen.
        Check(!Reload(farm).EveningPriority&&farm.OpenStaffTasks()[0].Tool=="harvest","Unveränderte normale Vergabe");  // ↳ Ohne neue Einstellung bleibt der bisherige Weg erhalten.
        Accept(farm.SetEveningPriority(true));farm=Reload(farm);  // ↳ Die freiwillige Regel ist an den Hof gebunden.
        Check(farm.TaskRank("water",dry)==(3,"zu trocken")&&farm.OpenStaffTasks()[0].Site==dry,"Wasser vor normaler Ernte");  // ↳ Nur ein unversorgtes Beet erhält die Anhebung.
        var manual=Reload(farm);Accept(manual.SetAreaRank("water",5));Check(manual.TaskRank("water",dry).Rank==5,"Hofwunsch gilt");  // ↳ Die Regel überschreibt keine Bereichsstufe.
        Accept(manual.SetAreaRank("water",4));Accept(manual.Group([dry]));Accept(manual.SetZoneRank(manual.S.Zones[0].Id,6));  // ↳ Eine Zone soll warten.
        Check(manual.TaskRank("water",dry).Rank==6,"Zone bleibt maßgeblich");Accept(manual.SetPersonRank("tomke","water",5));  // ↳ Die persönliche Wahl bleibt noch stärker.
        Check(manual.RankFor(manual.Employee("tomke")!,manual.OpenStaffTasks().Single(t=>t.Tool=="water"))==5,"Persönlicher Vorrang");  // ↳ Die automatische Prüfung folgt der sichtbaren Rangfolge.
        Accept(manual.SetTaskDeadline("water",dry,30));Check(manual.TaskRank("water",dry).Rank==2,"Festes Zeitfenster");  // ↳ Die vereinbarte Frist darf die Grundstufe weiterhin anheben.
        Accept(farm.BookShift("tomke",farm.F.Day,300,240));Until(farm,()=>farm.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool=="water"),"Gießauftrag vor Ernte");  // ↳ Die Vergabe im Spiel abwarten.
        Accept(farm.SetEveningPriority(false));farm=Reload(farm);  // ↳ Abschalten darf eine begonnene Tätigkeit nicht abräumen.
        Check(farm.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==dry)&&!farm.EveningPriority,"Begonnene Arbeit bleibt");  // ↳ Beladung und Auftrag unverändert.
        Until(farm,()=>farm.Game.Wet(farm.F.Find(dry)!),"Wasser angekommen");Check(farm.Payroll.Count==1,"Nur ein Schichtlohn");  // ↳ Auch die geänderte Entscheidung kostet nichts.
        var tank=Farm(1);tank.F.Money=200;Accept(tank.Build("pump",new(3,0)));tank.S.Water.Reserve=50;  // ↳ Die gleiche Stationsprognose wie in der Tageshilfe verwenden.
        Accept(tank.ProgramStation(tank.CurrentStation()! with{Auto=true,Limit=55,Quota=50}));Accept(tank.SetEveningPriority(true));  // ↳ Die Station darf das Beet vollständig versorgen.
        int id=tank.F.Tiles.Single().Id;Check(tank.TaskRank("water",id).Rank==4,"Keine Anhebung für die Stationsgabe");  // ↳ Der erwartete Verbrauch bleibt der Station überlassen.
        Accept(tank.EmptyStation(tank.CurrentStation()!.Site));Check(tank.TaskRank("water",id).Rank==3,"Leere Tonne erhöht die Dringlichkeit wieder");  // ↳ Ein leerer Vorrat kann die geplante Gabe nicht mehr übernehmen.
        var hot=Farm(1);Accept(hot.SetEveningPriority(true));  // ↳ Die Trockenperiode mit echten Tageswechseln erzeugen.
        for(int i=0;i<DryLedger.Spell;i++){hot.F.Forecast="sun";Accept(hot.Finish());}  // ↳ Vier trockene Morgen statt eines vorgegebenen Schadens.
        hot=Reload(hot);var plant=hot.F.Tiles.Single();Check(hot.TaskRank("water",plant.Id)==(2,"Trockenzeit"),"Zusätzliches Trockenrisiko");  // ↳ Die Wetterregel wirkt nur auf ein betroffenes Freilandbeet.
        var saved=Reload(hot);Accept(saved.Order("water",At(saved,0)));Drain(saved);  // ↳ Nur der zweite Hof erhält Wasser.
        Accept(hot.Finish());Accept(saved.Finish());Check(hot.History(plant)!.Thirst==saved.History(saved.F.Tiles.Single())!.Thirst+1,"Genau eine vermiedene trockene Nacht");  // ↳ Den tatsächlichen Zähler der Nacht mit der Warnung vergleichen.
        foreach(bool partial in new[]{false,true}){  // ↳ Eine ganze und eine ausdrücklich erlaubte Teilabholung unterscheiden.
            var farmDeal=Farm(1);var terms=farmDeal.DealQuote("radish",new(1,7),partial,0);Accept(farmDeal.SignDeal(terms));Accept(farmDeal.SetEveningPriority(true));  // ↳ Heutige und spätere Zusagen nicht verwechseln.
            var bed=farmDeal.F.Tiles.Single();bed.Age=bed.Definition.Days;Check(farmDeal.TaskRank("harvest",bed.Id).Rank==4,"Kein Vorgriff");  // ↳ Der vereinbarte Abholtag ist noch nicht erreicht.
            while(farmDeal.F.Day<terms.First)Accept(farmDeal.Finish());farmDeal=Reload(farmDeal);  // ↳ Keine Zeit oder Frist im Vertrag manipulieren.
            Check(farmDeal.TaskRank("harvest",bed.Id).Rank==(partial?2:4),"Kleine Ernte nur für Teilabholung vorziehen");  // ↳ Ein einziges Beet genügt nicht für die volle Zusage.
            Stock(farmDeal,"radish",terms.Units);Check(farmDeal.TaskRank("harvest",bed.Id).Rank==4,"Vorrat deckt die heutige Abholung");  // ↳ Bei ausreichendem Hausbestand nichts unnötig vorziehen.
        }  // ↳ Ende des Vertragsvergleichs.
        var threshold=Farm(1);var offer=threshold.DealQuote("radish",new(1,7){Start=1,PartialFrom=7},true,0);  // ↳ Erst sieben von acht Radieschen erfüllen die vereinbarte Teilmenge.
        Accept(threshold.SignDeal(offer));Accept(threshold.SetEveningPriority(true));Accept(threshold.Finish());  // ↳ Den echten Abholtag mit aktiver Personalregel erreichen.
        var crop=threshold.F.Tiles.Single();crop.Age=crop.Definition.Days;int count=threshold.Game.HarvestUnits(crop);  // ↳ Die nötige Ergänzung aus dem wirklichen Ertrag des Beets ermitteln.
        Check(count is >0 and <7&&offer.Units==8,"Kleine Ernte vor der Teilschwelle");Stock(threshold,"radish",6-count);threshold=Reload(threshold);  // ↳ Einschließlich Ernte zusammen sechs Stück, mit vollständigen Chargen.
        Check(threshold.TaskRank("harvest",crop.Id).Rank==Valley.NormalRank&&threshold.RemainingDealWeeks()[0].Evening.ExpectedPickup==0,"Sechs Stück reichen nicht für eine Siebenerabholung");  // ↳ Die Ernte bleibt frei wählbar, erhält jedoch keinen automatischen Vorrang.
        Stock(threshold,"radish",1);threshold=Reload(threshold);  // ↳ Das siebte Stück erreicht die Grenze genau.
        Check(threshold.TaskRank("harvest",crop.Id).Why=="Abholung"&&threshold.RemainingDealWeeks()[0].Evening.ExpectedPickup==7,"Sieben Stück machen die Teilabholung möglich");  // ↳ Nur der jetzt wirksame zusätzliche Ertrag steigt in der Arbeitsliste auf.
        Accept(threshold.Order("harvest",At(threshold,0)));Drain(threshold);Accept(threshold.Finish());  // ↳ Tatsächliche Ernte und Abgabe statt einer reinen Planzahl.
        var bill=threshold.F.Reports[^1].Log;Check(bill.Sales.GetValueOrDefault("radish")==7&&bill.Expense.GetValueOrDefault("Vertragsstrafe")==offer.Penalty,"Sieben abgeholt, eine Strafe");  // ↳ Die vollständige Zusage ist dadurch noch nicht erfüllt.
        Console.WriteLine("OK ABHOLVORRANG PERSONAL · sechs Stück unter der Schwelle, sieben nach Laden vorgezogen und mit einer Strafe abgeholt");  // ↳ Abgleich von Personalentscheidung und realer Zahlung.
        Console.WriteLine("OK ABENDVORRANG · freiwillig, Station, trockene Nacht, Teilabholung, Laden und ein Schichtlohn");  // ↳ Den Kernweg im Prüfprotokoll belegen.
    }  // ↳ Ende des Vorrangs vor dem Tageswechsel.
    static void DeadlinePriority(){  // ↳ Einen späteren Wunsch gegen persönliche Stufe, Zonenwahl und Tagesgrenze abgleichen.
        var v=Farm(3);int target=v.F.Tiles[^1].Id,other=v.F.Tiles[0].Id;  // ↳ Die weiter entfernte Arbeit erhält den früheren Termin.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetPersonRank("tomke","water",6));  // ↳ Die Person würde Gießen sonst nur bei freier Kapazität übernehmen.
        Accept(v.Group([target]));Accept(v.SetZoneRank(v.S.Zones[0].Id,5));  // ↳ Auch die Hofliste würde dieses Ziel zurückstellen.
        Check(!v.SetTaskDeadline("sow",target,30).Ok&&!v.SetTaskDeadline("water",target,29).Ok,"Unzulässige Fristen");  // ↳ Nur freie Arbeit und unterstützte Abstände zulassen.
        Accept(v.SetTaskDeadline("water",target,120));int due=(int)v.F.Minutes+120;  // ↳ Den festen Zeitpunkt unabhängig von der Anzeige berechnen.
        StaffTask Task()=>v.OpenStaffTasks().Single(t=>t.Tool=="water"&&t.Site==target);  // ↳ Die tatsächliche Aufgabe nach jedem Laden neu auflösen.
        int Level()=>v.RankFor(v.Employee("tomke")!,Task());  // ↳ Die persönliche Priorität im tatsächlichen Betrieb prüfen.
        Check(Task().Due==due&&Task().Rank==5&&Level()==6&&!v.SetTaskDeadline("water",target,120).Ok,"Niedrige Stufe vor der letzten Stunde");  // ↳ Eine frühe Frist startet noch keine Tätigkeit.
        v.Advance(61);v=Reload(v);Check(Level()==2&&Task().Rank==2&&Task().Due==due,"Sehr hoch in der letzten Stunde nach Laden");  // ↳ Der Rest darf sich beim Laden nicht verlängern.
        Accept(v.SetTaskDeadline("water",other,60));v.Advance(45);  // ↳ Das zweite Ziel liegt eine Minute später.
        Check(Level()==1&&Task().Rank==1&&v.OpenStaffTasks()[0].Site==target,"Früheste Frist bei gleichem Rang");  // ↳ Beide liegen in den letzten 15 Minuten.
        Accept(v.PinTask("water",other,true));Check(v.OpenStaffTasks()[0].Site==other,"Einzelziel vor Frist");Accept(v.PinTask("water",other,false));  // ↳ Die bewusste Vorziehung bleibt möglich.
        var overnight=Reload(v);Accept(overnight.Finish());Check(Reload(overnight).S.Staff!.Deadlines==null,"Keine Fristen am Folgetag");  // ↳ Die Tagesgrenze darf keine alten Zusagen erben.
        var late=Reload(v);late.Advance(1440-late.F.Minutes-20);Check(!late.SetTaskDeadline("water",target,30).Ok,"Keine Frist über Mitternacht");  // ↳ Das letzte zulässige Fenster ist vorbei.
        var bad=Reload(v);bad.S.Staff!.Deadlines!["water "+target]=1440;  // ↳ Auch eine defekte Uhrzeit im gespeicherten Zustand erkennen.
        try{ValleyStore.Encode(bad);Check(false,"Frist nach Mitternacht gespeichert");}catch(InvalidDataException){}  // ↳ Beim Speichern ablehnen.
        Accept(v.SetTaskDeadline("water",other,0));Accept(v.Order("water",v.By(target)!.At));  // ↳ Handarbeit darf einen offenen Wunsch erfüllen.
        Check(!v.SetTaskDeadline("water",target,30).Ok,"Keine zweite Vergabe bei eigener Arbeit");Drain(v);  // ↳ Die persönliche Arbeit darf durch den Wunsch nicht doppelt ausgelöst werden.
        Check(Reload(v).S.Staff!.Deadlines==null,"Beide Fristen entfernt");  // ↳ Die erste Aufgabe wurde von Hand erledigt, die zweite Frist zurückgenommen.
        Console.WriteLine("OK ARBEITSFRIST · Wunschzeit, zwei Anhebungen, Gleichstand, Handarbeit, Tageswechsel und Laden");  // ↳ Die Terminprüfung als eigenen Nachweis ausweisen.
    }  // ↳ Ende der Fristenprobe.
    static void ZonePriority(){  // ↳ Den Vorrang zwischen Hof, Zone, Person und einzeln vorgezogener Aufgabe prüfen.
        var v=Farm(4);var ids=v.F.Tiles.Select(t=>t.Id).ToArray();  // ↳ Vier offene, noch nicht vergebene Gießarbeiten.
        Accept(v.Group([ids[0],ids[1]]));Accept(v.Group([ids[1],ids[2]]));  // ↳ Ein Beet liegt in beiden Zonen.
        int first=v.S.Zones[0].Id,second=v.S.Zones[1].Id;  // ↳ Die Kennungen bleiben beim Laden erhalten.
        v=Reload(v);Check(v.S.Zones.All(z=>z.Rank==0),"Alte Zonen folgen dem Hof");  // ↳ Der neue Wert fehlt bei der Hofvorgabe.
        Check(!v.SetZoneRank(first,-1).Ok&&!v.SetZoneRank(first,7).Ok&&!v.SetZoneRank(v.Home.Id,1).Ok,"Ungültige Auswahl verworfen");  // ↳ Ein Bauwerk ist keine Zone.
        Accept(v.SetZoneRank(first,6));Accept(v.SetZoneRank(second,2));  // ↳ Die höchste Stufe der überlappenden Zonen soll gelten.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetPersonRank("tomke","harvest",2));  // ↳ Eine persönliche Erntestufe betrifft das Gießen nicht.
        Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,false));Accept(v.BookShift("tomke",v.F.Day,480,360));  // ↳ Zunächst keine automatische Vergabe zulassen.
        Until(v,()=>v.Employee("tomke")!.OnDuty,"Dienst für die Zonen");v.Advance(185);v=Reload(v);  // ↳ Die niedrige Aufgabe muss nach drei Stunden aufsteigen.
        StaffTask Water(int index)=>v.OpenStaffTasks().Single(t=>t.Tool=="water"&&t.Site==ids[index]);  // ↳ Nach jeder Änderung mit der aktuellen Auswahl rechnen.
        int Tomke(int index)=>v.RankFor(v.Employee("tomke")!,Water(index));  // ↳ Die tatsächliche Personalstufe zur Prüfung heranziehen.
        Check(Tomke(0)==5&&Tomke(1)==2&&Tomke(2)==2&&Tomke(3)==4&&Water(1).Why=="Zone 2","Wartezeit, Überlappung und freie Hofstufe");  // ↳ Das gemeinsame Beet kommt nur einmal vor.
        Accept(v.SetPersonRank("tomke","water",3));Check(Tomke(1)==3,"Eigene Stufe vor der Zone");  // ↳ Die persönliche Vorgabe ersetzt die Zone.
        Accept(v.SetZoneRank(second,1));Accept(v.PinTask("water",ids[3],true));Check(Tomke(3)==1,"Einzelauftrag vor eigener Stufe");  // ↳ Eine Vorziehung bleibt wirksam.
        Accept(v.SetPersonRank("tomke","water",0));Accept(v.SetDuties("tomke",v.Employee("tomke")!.Duties,true));  // ↳ Jetzt gilt wieder die Zonenwahl.
        Until(v,()=>v.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool=="water"),"Zonenvergabe");  // ↳ Den ersten wirklichen Auftrag beobachten.
        Check(v.Employee("tomke")!.Body.Jobs.First(j=>j.Tool=="water").Id==ids[3],"Einzelauftrag vor Sofort-Zone");  // ↳ Ein einzelnes Ziel muss trotz gleichrangiger Zone zuerst kommen.
        Accept(v.SetZoneRank(second,0));Check(Tomke(1)==6&&Tomke(2)==4,"Zone folgt wieder der Hofstufe");  // ↳ Ohne Überschreibung bleibt am gemeinsamen Beet noch die erste Zone.
        foreach(int bad in new[]{-1,7}){  // ↳ Auch versteckte ungültige Vorgaben im Spielstand abweisen.
            var damaged=Reload(v);damaged.S.Zones[0].Rank=bad;  // ↳ Eine fremde Stufe simulieren.
            try{ValleyStore.Encode(damaged);Check(false,"Ungültige Zonenstufe im Spielstand");}catch(InvalidDataException){}  // ↳ Speichern muss vor der Übernahme scheitern.
        }  // ↳ Ende der ungültigen Stufen.
        Console.WriteLine("OK ZONENRANG · zwei überlappende Zonen, persönliche Stufe, Einzelziel, Wartezeit und Laden");  // ↳ Den echten Dienstbeginn und die Vergabe zusammen nachweisen.
    }  // ↳ Ende des Zonenvergleichs.
    static void FirstShiftProof(){  // ↳ Ein gemeinsamer Zeitschritt kann zwei Dienstbeginne enthalten.
        var farm=Farm(1);  // ↳ Zwei Aushilfen sollen an einem Tag starten.
        int minute=(int)Math.Ceiling(farm.F.Minutes/5)*5+5;  // ↳ Zwischen den Schichten liegen fünf Minuten.
        foreach(string key in new[]{"tomke","enno"}){  // ↳ Die erste Schicht beginnt vor der zweiten.
            Accept(farm.Engage(key,Contract.Aushilfe));Accept(farm.SetDuties(key,0,false));  // ↳ Keine Ernte darf die Chronik zwischenzeitlich auslösen.
            Accept(farm.BookShift(key,farm.F.Day,minute,120));minute+=5;  // ↳ Beide Löhne werden erst bei Dienstbeginn fällig.
        }  // ↳ Ende der Schichtplanung.
        decimal? spent=null;  // ↳ Die gesamte Auszahlung beider Schichten vergleichen.
        foreach(double dt in new[]{600d,1d,1d/15,1d/60}){  // ↳ Auch beide Schichten in einem Sprung antreten lassen.
            var v=Reload(farm);  // ↳ Beide Schichten sind noch vorgemerkt.
            for(double left=(minute-v.F.Minutes)/Valley.ClockRate;left>1e-8;){double span=Math.Min(left,dt);v.Advance(span);left-=span;}  // ↳ Bis fünf Minuten nach dem zweiten Dienstbeginn vorrücken.
            spent??=Wages(v);  // ↳ Die erste Schrittlänge dient als Vergleich.
            Check(v.Payroll.Count==2&&spent>0&&Wages(v)==spent&&v.F.Money==farm.F.Money-spent,"Beide Löhne beim Dienstantritt");  // ↳ Jeder Lohn ist genau einmal bezahlt.
            Check(v.Annals.Honours.SingleOrDefault(h=>h.Id=="schicht_1") is {Proof:1,Day:1},"Erste Schicht vor zweitem Dienstbeginn");  // ↳ Der zweite Dienstbeginn darf den ersten Beleg nicht verändern.
        }  // ↳ Ende des Vergleichs am selben Kalendertag.
    }  // ↳ Ende der Probe zum Ehrungszeitpunkt.
    static void SharedHomeWage(){  // ↳ Bei einer gemeinsamen Rückfahrt darf kein Cent doppelt auf zwei Ernten landen.
        int odd=0;  // ↳ Mindestens eine Fahrt muss einen unteilbaren Restcent aufweisen.
        foreach(string key in new[]{"enno","tomke"})foreach(bool backwards in new[]{false,true}){  // ↳ Unterschiedliche Stundenlöhne und Heimwege abdecken.
            var start=Farm(2,seed:key=="enno"?263u:67u);Ripen(start);  // ↳ Zwei echte Radieschenbeete in einer Ladung zum Haus bringen.
            Accept(start.Engage(key,Contract.Aushilfe));Accept(start.SetDuties(key,0,false));  // ↳ Nur die beiden ausgewählten Ernten erledigen lassen.
            Accept(start.BookShift(key,start.F.Day,300,120));Until(start,()=>start.Employee(key)!.OnDuty,"Sammelfahrt im Dienst");  // ↳ Die Schicht bezahlt den Lohn einmalig.
            foreach(var bed in start.F.Tiles.OrderBy(t=>backwards?-t.Id:t.Id))Accept(start.AssignStaff(key,"harvest",bed.Id));  // ↳ Die Reihenfolge bestimmt den letzten Abholort.
            decimal[]? wages=null;  // ↳ Die gesamten Lohnanteile beider Chargen nach der Heimfahrt vergleichen.
            foreach(double step in new[]{1d/60,1d/15,1,60}){  // ↳ Ein einziger Zeitaufruf kann beide Ernten enthalten.
                var shift=Reload(start);  // ↳ Die gleiche begonnene Schicht mit offenen Aufträgen laden.
                for(double left=60;left>1e-8;){double span=Math.Min(step,left);shift.Advance(span);left-=span;}  // ↳ Eine Stunde in unterschiedlichen Schritten verfolgen.
                var first=shift.Annals.Honours.SingleOrDefault(h=>h.Id=="ernte_1");  // ↳ Direkt nach Ablauf der Stunde prüfen, ohne einen weiteren Zeitschritt.
                Check(first is {Proof:1}&&first.Day==start.F.Day,$"Erste Ernte {key}, Schritt {step}, Beleg {first}");  // ↳ Auch im langen Schritt muss die erste Ernte den ersten Punkt auslösen.
                decimal[] costs=shift.Books.Lots.OrderBy(x=>x.Key).Select(x=>x.Value.Parts.GetValueOrDefault(Valley.LabourPart)).ToArray();  // ↳ Ernte und Rückweg je Charge einbeziehen.
                wages??=costs;Check(costs.Length==2&&costs.All(x=>x>0)&&costs.SequenceEqual(wages),"Lohn je Charge unabhängig vom Takt");  // ↳ Beide Chargen müssen ihren genauen Arbeitslohn tragen.
                Check(Reload(shift).Annals.Honours.Single(h=>h.Id=="ernte_1")==first,"Erste Ernte bleibt einmalig");  // ↳ Der gespeicherte Beleg bleibt erhalten.
            }  // ↳ Ende des gemeinsamen Vergleichs von Chronik und Arbeitslohn.
            decimal[]? reference=null;  // ↳ Die Centbeträge unter drei Schrittlängen vergleichen.
            foreach(double dt in new[]{.37,1d/15,1d/60}){  // ↳ Einen groben und zwei übliche Bildtakte verwenden.
                var v=Reload(start);Worker Person()=>v.Employee(key)!;  // ↳ Bei jedem Laden die aktuelle Arbeitskraft ermitteln.
                for(int i=0;i<6000&&Person().Body.Jobs.FirstOrDefault()?.Tool!="deliver";i++)v.Advance(dt);  // ↳ Bis zum echten Rücktransport arbeiten.
                Check(v.LoadUnits(Person())==2&&Person().Load?.Count==2,"Zwei Chargen auf dem Weg zum Haus");  // ↳ Eine einzelne Charge würde den Rundungsfall nicht prüfen.
                if(dt<.3)v=Reload(v);  // ↳ Den Transport auch unterwegs speichern und fortsetzen.
                var load=Person().Load!.ToArray();double before=Person().Busy;decimal cash=v.F.Money;  // ↳ Nur den Rückweg vom letzten Beet bis zum Haus messen.
                decimal Labour(int id)=>v.Books.Lots[id].Parts.GetValueOrDefault(Valley.LabourPart);  // ↳ Vom bestehenden Erntelohn jeder Charge ausgehen.
                var paid=load.Select(Labour).ToArray();decimal unused=v.Earnings(1).IdleLabour;  // ↳ Den noch nicht zugerechneten Schichtlohn festhalten.
                for(int i=0;i<6000&&Person().Load!=null;i++)v.Advance(dt);  // ↳ Den Transport ohne weitere Aufträge beenden.
                decimal amount=Euro.Round(Person().Rate*Decimals.From(Person().Busy-before)/60m);  // ↳ Die tatsächlich gearbeiteten Minuten einmal auf Cent runden.
                decimal[] split=load.Select((id,i)=>Labour(id)-paid[i]).ToArray();  // ↳ Den Zugang in beiden Chargen getrennt nachrechnen.
                Check(amount>0&&split.Sum()==amount&&Math.Abs(split[0]-split[1])<=.01m,$"Rückfahrt {key}, umgekehrt {backwards}, Lohn {amount}, verteilt {split[0]} und {split[1]}");  // ↳ Nur ein ungerader Cent darf die Chargen unterscheiden.
                Check(Person().Load==null&&v.F.Money==cash&&v.Payroll.Count==1&&v.Earnings(1).IdleLabour==unused-amount,"Einmaliger Lohn und Leerlauf nach Rückfahrt");  // ↳ Die Verteilung ist keine zweite Auszahlung.
                reference??=split;Check(split.SequenceEqual(reference),"Lohnanteile nach Laden und Bildwechsel");  // ↳ Keine Schwankung durch andere Zeitschritte dulden.
                decimal stored=load.Sum(Labour);  // ↳ Beide Chargen tragen den Lohn ihrer vollständigen Arbeitskette.
                Check(v.ProductResultOf("radish",1)?.StoredLabour==stored,"Lohn vor dem Tageswechsel");  // ↳ Für die neue Hofbuchzeile gelten die unveränderten Chargen.
                Accept(v.Finish());v=Reload(v);  // ↳ Den Dienst ohne weitere Aufgaben abschließen und am Folgetag laden.
                Check(v.Earnings(1).IdleLabour==0&&v.Earnings(2).IdleLabour==unused-amount&&v.ProductResultOf("radish",1)?.StoredLabour==stored,"Vortagslohn im Bestand, kein zweiter Schichtlohn");  // ↳ Die Tagesfilter dürfen die Buchung weder verschieben noch wiederholen.
                if(amount*100%2!=0)odd++;  // ↳ Den Rundungsfall explizit zählen.
            }  // ↳ Ende des Taktvergleichs.
        }  // ↳ Ende der verschiedenen Schichten.
        Check(odd>0,"Ungerader Cent beim Laden fehlt");  // ↳ Beim Ändern der Laufzeiten eine aussagekräftige Probe erhalten.
        Console.WriteLine("OK SAMMELLOHN · zwei Chargen, zwei Schichten, beide Heimwege, vier Bildtakte, erste Ernte, einmalige Centverteilung und Laden");  // ↳ Die Kontrolle separat im Nachweis aufführen.
    }  // ↳ Ende der Bestands- und Lohnprobe.
    static void WorkFrames(){  // ↳ BP-024.06 · Vergleicht dieselbe Bewässerung vom Schichtbeginn bis nach Dienstende.
        var farm=Farm(3);  // ↳ Drei trockene Beete erfordern mehrere Wege mit der Kanne.
        int start=(int)Math.Ceiling(farm.F.Minutes/5)*5+5;  // ↳ Wählt eine freie Schicht in wenigen Spielminuten.
        Accept(farm.Engage("enno",Contract.Aushilfe));Accept(farm.BookShift("enno",farm.F.Day,start,120));  // ↳ Ein einziger Lohnzettel für die gesamte Arbeit.
        farm.Advance((start-.51-farm.F.Minutes)/Valley.ClockRate);  // ↳ Der Beginn liegt nicht auf einer Bildgrenze.
        decimal wage=Valley.ShiftWage(farm.Employee("enno")!.Rate,120);  // ↳ Ermittelt den vertraglichen Lohn unabhängig von der Beschäftigungsdauer.
        static decimal Labour(Valley v,int site)=>v.Books.Centres.GetValueOrDefault(site)?.Parts.GetValueOrDefault(Valley.LabourPart)??0;  // ↳ Vor dem ersten Abschluss ist noch kein Lohnanteil fällig.
        static bool Same(double a,double b)=>Math.Abs(a-b)<1e-6;  // ↳ Lässt ausschließlich numerische Rechenreste zu.
        foreach(double step in new[]{1d/15,1d/60}){  // ↳ Vergleicht beide Bildraten mit größeren Zeitabschnitten.
            var expected=Reload(farm);var actual=Reload(farm);bool loaded=false,well=false;  // ↳ Beginnt an derselben Stelle des Tages.
            for(int i=1;i<=330;i++){  // ↳ 122,1 Minuten schließen das Ende der zweistündigen Schicht ein.
                expected.Advance(.37);  // ↳ Der Referenzhof erhält einen zusammenhängenden Abschnitt.
                for(double left=.37;left>1e-9;){double dt=Math.Min(step,left);actual.Advance(dt);left-=dt;}  // ↳ Verwendet dieselbe Gesamtdauer mit kleineren Bildern.
                var a=actual.Employee("enno")!;var b=expected.Employee("enno")!;  // ↳ Liest nach jedem Kontrollpunkt auch eine neu geladene Person.
                Check(a.OnDuty==b.OnDuty&&a.Until==b.Until&&Same(a.Busy,b.Busy)&&Same(a.Began,b.Began)&&a.Body.At==b.Body.At&&a.Body.Next==b.Body.Next&&  // ↳ Die Uhrzeit muss zum selben Arbeitsschritt führen.
                    Same(a.Body.Work,b.Body.Work)&&Same(a.Body.Alpha,b.Body.Alpha)&&a.Body.Jobs.SequenceEqual(b.Body.Jobs)&&actual.StaffTotals.Tasks==expected.StaffTotals.Tasks,  // ↳ Vergleicht Weg, Handarbeit und Übergang zur nächsten Aufgabe.
                    $"Gießdienst nach {i*.37} s bei Schritt {step} s");  // ↳ Nennt den ersten auseinanderlaufenden Zeitpunkt.
                Check(actual.F.Money==expected.F.Money&&Wages(actual)==Wages(expected)&&actual.S.Water.Can==expected.S.Water.Can&&  // ↳ Ein Dienst löst genau denselben Lohn und Wasserverbrauch aus.
                    actual.F.Tiles.All(t=>Labour(actual,t.Id)==Labour(expected,t.Id)),  // ↳ Die zugeordneten Lohnanteile müssen je Beet auf den Cent stimmen.
                    "Gießkosten je Beet bei unterschiedlicher Bildrate");  // ↳ Ein Ausgleich auf einem anderen Beet reicht nicht.
                well|=a.Body.Jobs.FirstOrDefault()?.Tool=="fill";  // ↳ Der Weg zum Brunnen ist Teil des Auftrags.
                if(i==2)Check(actual.Notices.Any(n=>n.Minutes==start&&n.Path=="crew"&&n.Text.EndsWith($"Lohn {Euro.Show(wage)} gebucht.",StringComparison.Ordinal)),"Dienstbeginn mit richtiger Minute in der Hofpost");  // ↳ Die erste Meldung gehört zur vereinbarten Schichtminute, ihr Satz wechselt (BP-137.03).
                if(!loaded&&a.Busy>0&&a.Body.Jobs.Count>0){actual=Reload(actual);loaded=true;}  // ↳ Unterbricht die Tätigkeit nach dem ersten Abschluss.
            }  // ↳ Ende der Zeitvergleiche.
            Check(loaded&&well&&actual.StaffTotals.Tasks==3&&actual.F.Tiles.All(t=>actual.Game.Wet(t)&&Labour(actual,t.Id)>0)&&actual.Employee("enno") is {OnDuty:false,Busy:>0}&&  // ↳ Schicht, Brunnenweg, alle drei Bewässerungen und Ende müssen erfolgt sein.
                Wages(actual)==wage&&actual.Payroll.Count==1&&actual.F.Money==farm.F.Money-wage,"Drei Beete, eine abgeschlossene Schicht, ein Lohn");  // ↳ Kein doppelter Lohn nach dem Laden.
        }  // ↳ Ende der beiden Bildraten.
        Console.WriteLine($"OK SCHICHTZEIT · drei Beete mit Brunnenweg und Laden · gleiche Aufträge, Wege und Lohnanteile bei 1/15 s und 1/60 s · einmal {Euro.Show(wage)}");  // ↳ Belegt das Zusammenspiel aus Arbeitszeit und Betriebsrechnung.
    }  // ↳ Ende der Zeitprobe für Angestellte.
    static void RejectStaff(Valley v,string detail){  // ↳ Akzeptiert nur einen Fehler in der Personalprüfung.
        try{ValleyStore.Encode(v);Check(false,detail);}  // ↳ Ein fehlerhafter Auftrag darf nicht gespeichert werden.
        catch(InvalidDataException e) when(e.Message.Contains("Personal, Schicht oder Lohnzettel")){}  // ↳ Andere Fehler bleiben sichtbar.
    }  // ↳ Schließt die Gegenprobe ab.
    static void ShiftLimit(){  // ↳ Dieselbe Grenze gilt für einzelne Aufgaben, Übergaben und laufende Hilfswege.
        var v=Valley.Create(263);v.F.Money=50000;  // ↳ Ermöglicht wie bei der Warteprobe den Kauf weiterer Parzellen.
        Accept(v.Engage("tomke",Contract.Vollzeit));Accept(v.SetDuties("tomke",0,false));  // ↳ Eine bezahlte Achtstundenschicht nur für die übergebenen Arbeiten.
        v=Night(v);  // ↳ Der feste Vertrag beginnt am nächsten Arbeitstag.
        while(v.S.Land.FirstOrDefault(p=>p.Owner==-1&&v.Adjacent(p)) is {} land)Accept(v.BuyLand(land.Key));  // ↳ Alle Ziele liegen auf eigenen Parzellen.
        for(int x=-Cell.Half;x<Cell.Half&&v.F.Tiles.Count<129;x+=2)for(int z=-Cell.Half;z<Cell.Half&&v.F.Tiles.Count<129;z+=2){  // ↳ Ein freies Ziel über der Grenze vorsehen.
            var site=new Site(v.F.Next,"bed",new(x,z),0,0);  // ↳ Vier Quadratmeter entsprechen der regulären Beetgröße.
            if(site.Cells().Any(c=>v.Land(c)?.Owner!=0)||v.S.Sites.Any(site.Intersects))continue;  // ↳ Keine Fremdflächen oder Überschneidungen.
            v.S.Sites.Add(site);v.F.Next++;  // ↳ Die Kennung eindeutig vergeben.
            v.F.Tiles.Add(new(){Id=site.Id,Pos=new(x,z),Crop="radish",Weed=true});  // ↳ Jedes Beet lässt sich unabhängig jäten.
        }  // ↳ Der weitere Ablauf nutzt reguläre Spielbefehle.
        var beds=v.F.Tiles.OrderBy(t=>t.Pos.X).ThenBy(t=>((int)t.Pos.X&2)==0?t.Pos.Y:-t.Pos.Y).ToArray();  // ↳ Kurze Wege in Schlangenlinien halten die Arbeit innerhalb der echten Schicht.
        Check(beds.Length==129&&Valley.WorkLimit==128,"Grenzhof mit einem zusätzlichen Ziel");  // ↳ Die Erwartungen sollen bei einer Änderung der Grenze auffallen.
        beds[0].Soil.SetMoisture(10);  // ↳ Das erste Beet braucht Wasser und die Kanne ist leer.
        Worker Person()=>v.Employee("tomke")!;  // ↳ Nach jedem Laden die aktuelle Person verwenden.
        v=Reload(v);Clock(v,481);  // ↳ Erst nach dem echten Schichtbeginn Aufträge einreihen.
        Check(Person().OnDuty&&Person().Until==960&&v.S.Water.Can==0&&v.Payroll.Count==1,"Schicht und leere Kanne");  // ↳ Keine künstliche Verlängerung der Schicht.
        var late=Reload(v);Clock(late,959);  // ↳ Eine freie Liste allein reicht kurz vor Feierabend nicht aus.
        Check(late.QuoteStaff("tomke","weed",beds[0].Id) is {Ok:false,Code:"time"},"Weg überschreitet Dienstzeit");  // ↳ Das entfernte Beet ist vor Schichtende nicht erreichbar.
        Accept(v.Order("water",v.By(beds[0].Id)!.At));  // ↳ Der Brunnenweg entsteht erst im laufenden Auftrag.
        foreach(var bed in beds[1..128])Accept(v.Order("weed",v.By(bed.Id)!.At));  // ↳ Weitere 127 Aufträge auf anderen Beeten.
        Check(!v.Order("weed",v.By(beds[128].Id)!.At).Ok&&v.Player.Jobs.Count==128,"Spielerliste bei 128 begrenzt");  // ↳ Der 129. Handauftrag muss beim Spieler scheitern.
        Accept(v.HandOver("tomke"));  // ↳ Alle 128 Aufgaben passen in die ausstehende Arbeitszeit.
        Check(!v.Busy&&Person().Body.Jobs.Count==128&&v.CanHolder==Person(),"Übergabe aller Aufgaben mit Kanne");  // ↳ Keine Reste oder still ausgelassenen Beete.
        v=CheckedReload(v,Check);  // ↳ Die volle Liste ist vor dem ersten Schritt gültig.
        var full=Reload(v);  // ↳ Weitere Vergaben unabhängig vom Brunnenweg prüfen.
        v.Advance(.05);  // ↳ Das Personal stellt den notwendigen Füllweg vor die Bewässerung.
        Check(Person().Body.Jobs is [{Tool:"fill"},{Tool:"water"},..]&&Person().Body.Jobs.Count==129,"Automatischer Brunnenweg fehlt");  // ↳ Der zusätzliche Eintrag ist kein weiterer Fachauftrag.
        v=CheckedReload(v,Check);  // ↳ Der Hof muss auch unterwegs speicherbar bleiben.
        Check(v.CanHolder==Person()&&!v.Order("water",v.By(beds[0].Id)!.At).Ok&&v.Payroll.Count==1,"Kanne, Beet und einmaliger Lohn nach Laden");  // ↳ Der Weg darf keine zweite Vergabe ermöglichen.
        var bad=Reload(v);bad.Crew.Single().Body.Jobs[1]=bad.Crew.Single().Body.Jobs[0];  // ↳ Einen zweiten Brunnenweg statt des Gießauftrags einsetzen.
        RejectStaff(bad,"Doppelter Hilfsweg akzeptiert");  // ↳ Die Ausnahme gilt nur für einen begründeten Weg.
        bad=Reload(v);bad.Crew.Single().Body.Jobs.Add(bad.Crew.Single().Body.Jobs[0]);  // ↳ Auch mit Füllweg sind 130 Einträge zu viel.
        RejectStaff(bad,"Zu lange Liste mit Hilfsweg akzeptiert");  // ↳ Kein zusätzlicher Platz nach dem Hilfsweg.
        int last=beds[128].Id;  // ↳ Das letzte noch unbesetzte Beet bleibt frei erreichbar.
        Check(full.QuoteStaff("tomke","weed",last) is {Ok:false,Code:"queue"}&&!full.AssignStaff("tomke","weed",last).Ok,"Direkte Zuteilung über 128");  // ↳ Vorschau und Ausführung melden dieselbe Grenze.
        Accept(full.Order("weed",v.By(beds[128].Id)!.At));  // ↳ Der Spieler kann das freie Beet weiterhin selbst bearbeiten.
        var before=ValleyStore.Encode(full);  // ↳ Die abgewiesene Übergabe muss beide Listen unverändert lassen.
        Check(!full.HandOver("tomke").Ok&&before.SequenceEqual(ValleyStore.Encode(full)),"Übergabe über 128 oder Auftrag verloren");  // ↳ Keine heimliche Buchung oder Umordnung.
        var wrong=Reload(full);wrong.Crew.Single().Body.Jobs.Add(wrong.Player.Jobs.Single());wrong.Player.Jobs.Clear();  // ↳ Ein eindeutiges weiteres Ziel ohne Doppelbelegung einschleusen.
        RejectStaff(wrong,"129 reguläre Aufträge akzeptiert");  // ↳ Die fachliche Grenze gilt auch beim Einlesen.
        Until(v,()=>Person().Body.Jobs.Count==127,"Erster Gießauftrag nicht abgeschlossen");  // ↳ Nach einer echten Arbeit ist wieder ein Platz frei.
        Accept(v.AssignStaff("tomke","weed",last));v=CheckedReload(v,Check);  // ↳ Die zuvor gesperrte Arbeit passt noch in die Schicht.
        Check(Person().Body.Jobs.Count==128&&v.CanHolder==null&&v.S.Water.Total>0&&v.Payroll.Count==1,"Platz nach Gießen, Kanne und Lohn");  // ↳ Die Gießkanne ist nach der einzigen Wassergabe frei.
        Console.WriteLine("OK SCHICHTGRENZE · 128 Handaufträge und 128 Personalaufträge, Brunnenweg mit Laden, 129. Arbeit gesperrt, Platz nach der ersten Gabe, Dienstzeit eingehalten");  // ↳ Die getrennten Grenzen im Protokoll ausweisen.
    }  // ↳ Ende der Schichtgrenze.
    static void ManyWaits(){  // ↳ Der erste Fünfminutenschritt nach Schichtbeginn darf keine offenen Aufgaben verlieren.
        var v=Valley.Create(263);v.F.Money=50000;  // ↳ Finanziert den Platzbedarf eines großen Prüfhofs.
        while(v.S.Land.FirstOrDefault(p=>p.Owner==-1&&v.Adjacent(p)) is {} land)Accept(v.BuyLand(land.Key));  // ↳ Nur eigene Parzellen nutzen.
        const int beds=257;  // ↳ Gießen und Jäten ergeben bei einem unkrautfreien Beet genau 513 Aufgaben.
        for(int x=-Cell.Half;x<Cell.Half&&v.F.Tiles.Count<beds;x+=2)for(int z=-Cell.Half;z<Cell.Half&&v.F.Tiles.Count<beds;z+=2){  // ↳ Verteilt reguläre Vierquadratmeterbeete.
            var site=new Site(v.F.Next,"bed",new(x,z),0,0);  // ↳ Bereitet die Ausgangslage vor dem ersten Speichern vor.
            if(site.Cells().Any(c=>v.Land(c)?.Owner!=0)||v.S.Sites.Any(site.Intersects))continue;  // ↳ Keine doppelte Belegung.
            v.S.Sites.Add(site);v.F.Next++;  // ↳ Ordnet jedem Beet eine eigene Kennung zu.
            v.F.Tiles.Add(new(){Id=site.Id,Pos=new(x,z),Crop="radish",Weed=v.F.Tiles.Count>0});  // ↳ Nur am ersten Beet fehlt der Jätauftrag.
        }  // ↳ Die Vorbereitung endet vor Schichtbeginn.
        Accept(v.Engage("enno",Contract.Aushilfe));Accept(v.SetDuties("enno",0,false));  // ↳ Kein automatisches Abräumen der Warteliste.
        Accept(v.BookShift("enno",v.F.Day,425,240));Accept(v.SetAreaRank("water",6));Accept(v.SetAreaRank("care",6));  // ↳ Die offene Arbeit wartet während des Dienstes.
        v=Reload(v);Clock(v,430);  // ↳ Lässt die Simulation selbst sämtliche Wartezeiten anlegen.
        var waits=v.S.Staff!.Waits!;Check(waits.Count==513&&waits.Values.All(n=>n==5),"513 Aufgaben seit Schichtbeginn");  // ↳ Erfasst auch den Eintrag oberhalb der früheren Grenze.
        var key=waits.Keys.First();waits[key]=100000;  // ↳ Ein älterer Hof kann die obere Minutengrenze bereits erreicht haben.
        v=Reload(v);Clock(v,435);v=Reload(v);  // ↳ Auch der nächste Fünfminutenschritt muss einen speicherbaren Hof hinterlassen.
        var after=v.S.Staff!.Waits!;  // ↳ Vergleicht jede Aufgabe nach dem zweiten Laden.
        Check(after.Count==513&&waits.Keys.All(k=>after[k]==(k==key?100000:10)),"Aufgaben, Zeiten und Obergrenze bleiben erhalten");  // ↳ Keine Verdrängung durch die Anzahl.
        after[key]=100001;RejectStaff(v,"Zu lange Wartezeit akzeptiert");  // ↳ Die Obergrenze gilt weiterhin für eingelesene Daten.
        after[key]=10;after["water "+v.F.Next]=5;RejectStaff(v,"Wartezeit für unvergebene Kennung akzeptiert");  // ↳ Eine erfundene Aufgabe erhält keinen Vorsprung.
        Console.WriteLine("OK PERSONAL Wartezeiten · 513 Aufgaben, 100000 Minuten, zwei Schichtschritte mit Laden und ungültige Einträge abgelehnt");  // ↳ Macht beide Grenzprüfungen einzeln auffindbar.
    }  // ↳ Schließt den großen Prüfhof ab.
    static void CutHandover(){  // ↳ Die letzte Ernte eines Schnittkrauts muss nach der Übergabe wieder austreiben können.
        var v=Valley.Create(263);var cell=new Cell(0,0);const string crop="chive";  // ↳ Baut ein echtes Schnittlauchbeet auf.
        Accept(v.Order("hoe",cell));Drain(v);if(v.F.Seeds[crop]==0)Accept(v.Buy(crop));  // ↳ Bereitet den Boden und die Saat vor.
        Accept(v.Order("sow",cell,crop));Drain(v);var bed=v.F.Tiles.Single();  // ↳ Die Zuordnung entsteht durch den gewöhnlichen Saatauftrag.
        bed.Round=bed.Definition.Cycles-1;bed.Age=bed.Definition.Days;v.F.Money=100;  // ↳ Auf dieser Stufe würde eine gewöhnliche Ernte die Pflanze entfernen.
        int units=v.Game.HarvestUnits(bed),seeds=v.F.Seeds[crop];  // ↳ Die Schicht darf keine zweite Ernte oder Neusaat auslösen.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetDuties("tomke",0,false));Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Die Arbeit wird nur durch Übergabe ausgelöst.
        Until(v,()=>v.Crew.Single().OnDuty,"Schicht für Rückschnitt");Accept(v.Order("cutback",cell));v=Reload(v);  // ↳ Prüft zuerst den eigenen Schnittauftrag.
        var job=v.Player.Jobs.Single();Accept(v.HandOver("tomke"));v=Reload(v);  // ↳ Lädt genau den übergebenen Auftrag.
        Check(job.CutBack&&v.Player.Jobs.Count==0&&v.Crew.Single().Body.Jobs.Single()==job&&!v.Order("harvest",cell).Ok,"Rückschnitt bleibt exklusiv");  // ↳ Die Kultur und das Werkzeug bleiben gebunden.
        foreach(var wrong in new[]{job with{K="mint"},job with{Tool="weed"},job with{Units=1}}){  // ↳ Verhindert den Austausch von Kultur, Tätigkeit und Menge.
            var test=Reload(v);test.Crew.Single().Body.Jobs[0]=wrong;RejectStaff(test,"Verfälschter Rückschnitt angenommen");  // ↳ Der echte Auftrag bleibt unverändert.
        }  // ↳ Die Gegenprobe endet vor dem Schnitt.
        Until(v,()=>v.Crew.Single().Body.Work>0,"Rückschnitt begonnen");v=Reload(v);  // ↳ Übersteht auch das Speichern mitten im Schnitt.
        Until(v,()=>v.Crew.Single().Body.Jobs.Count==0&&v.Crew.Single().Load==null,"Schnittgut eingelagert");v=Reload(v);  // ↳ Die Ernte erreicht das Haus.
        var cut=v.F.Tiles.Single();Check(cut.Crop==crop&&!cut.Ready&&cut.Round==bed.Round&&v.F.Seeds[crop]==seeds&&v.S.Lots.Where(l=>l.K==crop).Sum(l=>l.N)==units,"Kraut treibt nach einmaliger Ernte wieder aus");  // ↳ Eine gewöhnliche letzte Ernte würde dieses Ergebnis verfehlen.
        Console.WriteLine("OK PERSONAL Rückschnitt · Schnittlauch auf letzter Stufe, Übergabe, Laden im Auftrag und bei der Arbeit, einmalige Ernte mit Wurzeln");  // ↳ Belegt den realen Übergabeweg.
    }  // ↳ Schließt die Rückschnittprobe ab.
    static void CareComparison(){  // ↳ Vergleicht die Pflegewirkung, ohne Eingaben oder menschliche Bedienzeiten aus Kernaufrufen abzuleiten.
        var farm=Valley.Create(263);farm.F.Seeds["radish"]=6;  // ↳ Bereitet einen gemeinsamen Hof statt drei nur ähnlicher Starts vor.
        Accept(farm.Area("hoe",new(0,0),new(4,2)));Drain(farm);  // ↳ Legt sechs benachbarte Vierquadratmeterbeete an.
        Accept(farm.Area("sow",new(0,0),new(4,2),"radish"));Drain(farm);  // ↳ Auf jeder Fläche wächst dieselbe Handelssaat.
        var beds=farm.F.Tiles.OrderBy(t=>t.Id).ToArray();  // ↳ Die Kennungen bleiben auch auf den geladenen Höfen gleich.
        int[] moisture=[15,15,5,0,0,45];decimal[] need=[3,3,4,4.5m,4.5m,0];  // ↳ Ausgehend von 45 Prozent Bedarf entsprechen zehn Punkte genau einem Liter.
        Check(beds.Length==6&&farm.F.Day==1&&farm.F.Minutes<480,"Sechs Beete vor acht Uhr");  // ↳ Die Schichten beginnen erst nach der Vorbereitung.
        for(int i=0;i<beds.Length;i++){  // ↳ Hält die fünf trockenen Beete vom einzigen Unkrautauftrag getrennt.
            beds[i].Soil.SetMoisture(moisture[i]);beds[i].Weed=i==5;  // ↳ Das sechste Beet braucht kein Wasser.
            Check(farm.S.Water.Required(beds[i],null,0)==need[i],"Mindestgabe am Beet "+beds[i].Id);  // ↳ Prüft auch die beiden halben Liter unabhängig von der späteren Summe.
        }  // ↳ Ende der Messwerte.
        farm.F.Money=100;Accept(farm.SaveMorningSettings(new(Keep:52)));  // ↳ Von 72 Litern sind genau 20 zur Pflege frei.
        var original=ValleyStore.Encode(farm);int sixth=beds[5].Id;  // ↳ Der einzige Startpunkt aller drei Durchläufe.
        double RunCare(bool staff,bool morning){  // ↳ Spielminuten enden bei der fertigen Pflege, nicht beim späteren Schichtende.
            var v=ValleyStore.Decode(original);  // ↳ Trennt die Aufträge und Buchungen jeder Variante.
            if(staff){  // ↳ Beide qualifizierten Aushilfen arbeiten mit ihrer normalen automatischen Zuständigkeit.
                Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.Engage("enno",Contract.Aushilfe));  // ↳ Die Reihenfolge bestimmt die erste Kannenvergabe.
                Accept(v.BookShift("tomke",1,480,240));Accept(v.BookShift("enno",1,480,120));  // ↳ Gleicher Dienstbeginn, getrennte Dienstenden.
                Check(v.Crew.All(w=>w.Auto&&Valley.Level(w,"care")>=1)&&v.Payroll.Count==0&&v.F.Money==100,"Buchung ohne vorgezogenen Lohn");  // ↳ Prüft die Qualifikation vor Dienstbeginn.
            }  // ↳ Ende der Schichtvorbereitung.
            v=CheckedReload(v,Check);v.Advance((480-v.F.Minutes)/Valley.ClockRate);double start=v.F.Minutes;  // ↳ Derselbe Arbeitsbeginn gilt auch ohne Beschäftigte.
            Check(Math.Abs(start-480)<.00001&&v.F.Money==100&&v.Payroll.Count==0&&v.S.Water.Total==0&&v.S.Water.Well+v.S.Water.Can==72&&v.MorningSettings.Keep==52,"Vorrat vor der Pflege");  // ↳ Noch keine Gabe.
            if(staff){  // ↳ Die freie Kanne und der freie Jätauftrag sollen zwei Personen beschäftigen.
                Until(v,()=>v.Crew.All(w=>w.OnDuty),"Zwei aktive Schichten");  // ↳ Wartet nur bis zum tatsächlichen Dienstantritt.
                var tomke=v.Employee("tomke")!;var enno=v.Employee("enno")!;  // ↳ Holt die Personen aus dem geladenen Spiel.
                var first=tomke.Body.Jobs.Single(j=>j.Tool=="water");  // ↳ Ein vorgelagerter Füllweg ist erlaubt.
                Check(v.CanHolder==tomke&&first.DoseLitres==0&&enno.Body.Jobs.Single() is {Tool:"weed"} job&&job.Id==sixth,"Kanne bei Tomke, Jäten bei Enno");  // ↳ Die letzte Fläche ist schon belegt.
                int other=beds.Take(5).First(b=>b.Id!=first.Id).Id;var before=ValleyStore.Encode(v);  // ↳ Eine konkurrierende Gabe betrifft bewusst ein anderes Beet.
                Check(v.QuoteStaff("enno","water",other) is {Ok:false} refused&&refused.Reason.Contains("Gießkanne")&&!v.AssignStaff("enno","water",other).Ok&&!v.Irrigate(v.By(other)!.At,v.By(other)!.At,0).Ok,"Kanne doppelt vergeben");  // ↳ Personal und Spieler teilen eine Kanne.
                Check(!v.Order("weed",v.By(sixth)!.At).Ok&&!v.AssignStaff("tomke","weed",sixth).Ok&&v.PlanMorning(v.MorningSettings).Stops.Count==0,"Doppelter Pflegeauftrag");  // ↳ Auch eine Sammelrunde darf kein belegtes Ziel übernehmen.
                Check(before.SequenceEqual(ValleyStore.Encode(v)),"Konkurrenz verändert den Hof");  // ↳ Keine Reservierung und kein Aufwand bei Ablehnung.
                Until(v,()=>tomke.Body.Work>0&&tomke.Body.Jobs[0].Tool=="water","Erste Gabe begonnen");  // ↳ Sichert mitten in einer tatsächlichen Handlung.
                v=CheckedReload(v,Check);Check(v.CanHolder?.Key=="tomke"&&v.Payroll.Count==2,"Kanne und Lohn beim Laden");  // ↳ Kein zweiter Dienstbeginn.
                Until(v,()=>v.StaffTotals.Tasks>=6,"Fünf Gaben und einmal Jäten");  // ↳ Füllwege sind keine zusätzlichen Pflegeaufträge.
            }else{  // ↳ Die Hofperson erhält dieselben Mindestgaben auf zwei regulären Wegen.
                if(morning){  // ↳ Prüft auch die bereits verfügbare schnelle Sammelpflege.
                    var plan=v.PlanMorning(v.MorningSettings);  // ↳ Der Vergleich nutzt die gespeicherte Rücklage.
                    Check(plan.Water==19&&plan.Stops.Count==6&&plan.Beds.Single(b=>b.Weed).Id==sixth,"Morgenrunde aus fünf Gaben und einmal Jäten");  // ↳ Keine zusätzliche Gabe am feuchten Beet.
                    Accept(v.StartMorning(plan));Check(!v.StartMorning(plan).Ok,"Morgenrunde doppelt gestartet");  // ↳ Eine zweite Freigabe darf die Liste nicht verdoppeln.
                }else{  // ↳ Entspricht fünf Einzelklicks mit der Einstellung Exakt bis Bedarf und einmal Jäten.
                    foreach(var b in beds.Take(5)){var at=v.By(b.Id)!.At;Accept(v.Irrigate(at,at,0));}  // ↳ Die ältere Ganzlitergabe würde zwei halbe Liter aufrunden.
                    Accept(v.Order("weed",v.By(sixth)!.At));  // ↳ Dieselbe zusätzliche Pflege wie beim Personal.
                }  // ↳ Ende der Auftragswahl.
                Until(v,()=>v.Player.Work>0&&v.Player.Jobs.FirstOrDefault()?.Tool=="water","Eigene Gabe begonnen");  // ↳ Auch den Spielauftrag mitten im Gießen sichern.
                v=CheckedReload(v,Check);Drain(v);  // ↳ Beendet die ursprünglichen Aufträge ohne erneutes Anweisen.
            }  // ↳ Ende der Pflege.
            double minutes=v.F.Minutes-start;  // ↳ Persönliche Bedienzeit ist eine getrennte Größe der Spielprobe.
            void Balance(){  // ↳ Prüft den Zielzustand nach der Arbeit und nach beiden Dienstenden.
                Check(v.S.Water.Total==19&&v.S.Water.Well+v.S.Water.Can==53&&v.S.Water.Can+v.S.Water.Well-v.MorningSettings.Keep==1,"19 von 20 freien Litern");  // ↳ Das Umfüllen am Brunnen ist kein zweiter Verbrauch.
                Check(beds.All(b=>v.F.Find(b.Id) is {Crop:"radish",Weed:false} plant&&plant.Soil.ExactMoisture==45)&&!v.Busy&&v.CanHolder==null,"Gleiche Pflege aller sechs Beete");  // ↳ Die Belegung muss nach der letzten Gabe enden.
                decimal pay=staff?22.32m:0;  // ↳ Vier Stunden zu 3,91 Euro und zwei zu 3,34 Euro.
                Check(v.Payroll.Count==(staff?2:0)&&v.StaffTotals.Tasks==(staff?6:0)&&Wages(v)==pay&&v.F.Money==100-pay,"Aufgaben, Lohnbuch und Kasse");  // ↳ Personalkostenanteile nicht noch einmal abbuchen.
                if(staff)Check(v.Payroll.Contains(new WageSlip(1,"tomke",240,15.64m,"Schicht"))&&v.Payroll.Contains(new WageSlip(1,"enno",120,6.68m,"Schicht")),"Zwei korrekte Lohnbelege");  // ↳ Prüft die Aufteilung centgenau.
            }  // ↳ Ende des Bilanzvergleichs.
            Balance();Clock(v,601);  // ↳ Erster Schichtwechsel um zehn Uhr.
            if(staff)Check(v.Employee("tomke")!.OnDuty&&!v.Employee("enno")!.OnDuty,"Nur Tomke bis zwölf Uhr");  // ↳ Der zweite Dienst läuft weiter.
            Clock(v,721);v=CheckedReload(v,Check);Balance();  // ↳ Nach dem letzten Schichtende darf nichts erneut ausgeführt werden.
            Check(!v.Crew.Any(w=>w.OnDuty)&&v.F.Day==1,"Schichtende nach Laden");return minutes;  // ↳ Der Vergleich bleibt innerhalb desselben Spieltages.
        }  // ↳ Ende eines Durchlaufs.
        double hand=RunCare(false,false),round=RunCare(false,true),team=RunCare(true,false);  // ↳ Drei unabhängige Auftragswege auf demselben Hof.
        Console.WriteLine($"OK PFLEGEVERGLEICH · Welt 263 · Tag 1 · 5 Gaben, 19 von 20 l, 1 Beet gejätet · Spielminuten ab 08 Uhr einzeln {hand:F2}, Morgenrunde {round:F2}, Personal {team:F2} · Lohn 0 / 0 / 22,32 € · Kanne, Laden und beide Schichtenden");  // ↳ Berichtet Messwerte ohne Schluss auf den Bedienaufwand.
    }  // ↳ Ende des Pflegevergleichs.
    static void CareShifts(){  // ↳ Vom Dreitagesplan bis zu den tatsächlich ausgeführten Pflegeschichten.
        var v=Farm(1);  // ↳ Eigenes fertig gesätes Beet ohne offenen Spielerauftrag.
        Accept(v.Engage("tomke",Contract.Teilzeit,0b0001110,480));  // ↳ Dienstag bis Donnerstag ab acht Uhr.
        var w=v.Employee("tomke")!;  // ↳ Nur diese Person übernimmt Pflege.
        int mask=(1<<Array.IndexOf(Valley.StaffTools,"water"))|(1<<Array.IndexOf(Valley.StaffTools,"weed"));  // ↳ Keine anderen Pflichten.
        Accept(v.SetDuties(w.Key,mask,false));  // ↳ Bei manueller Zuteilung bleibt die Schicht bestehen.
        Check(v.PlannedCare(w,2) is {Plan.Start:480,Water:false,Weed:false},"Manuelle Schicht");  // ↳ Noch keine selbstständige Pflege.
        Accept(v.SetDuties(w.Key,mask,true));  // ↳ Jetzt täglich selbstständig prüfen.
        Accept(v.SaveMorningSettings(new(Water:CareWater.Aus)));  // ↳ Die Gießsperre gilt auch im Personalplan.
        Check(v.PlannedCare(w,2) is {Water:false,Weed:true},"Gießen gesperrt");  // ↳ Jäten bleibt möglich.
        Accept(v.SaveMorningSettings(new()));  // ↳ Normale bedarfsgerechte Wassermenge.
        var before=ValleyStore.Encode(v);  // ↳ Weder Arbeit noch Kosten allein durch Aufrufen.
        Check(Enumerable.Range(2,3).All(d=>v.PlannedCare(w,d) is {Plan:{Start:480,Minutes:240},Water:true,Weed:true})&&  // ↳ Drei echte Teilzeitschichten mit beiden Aufgaben.
            v.PlannedCare(w,8)==default&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau ohne Buchung");  // ↳ Außerhalb des Zeitraums kein Plan.
        w.Holidays=1;Accept(v.GrantLeave(w.Key,3));  // ↳ Mittlere Schicht nachträglich freigeben.
        for(int day=2;day<=4;day++){  // ↳ Gleiche Bedarfslage vor, während und nach dem Urlaub.
            v=Reload(v);w=v.Employee("tomke")!;  // ↳ Die nächste Schicht aus dem gespeicherten Plan neu bestimmen.
            var care=v.PlannedCare(w,day);  // ↳ Morgenprognose vor dem Tageswechsel.
            Check(care.Water==(day!=3)&&care.Weed==care.Water&&care.Plan?.Kind==(day==3?"Urlaub":"Schicht"),"Pflegedienst nach Laden");  // ↳ Urlaub sperrt beide Tätigkeiten.
            v.F.Forecast="sun";Accept(v.Finish());v.FlushNotes();  // ↳ Keine Hilfe durch Regen.
            var bed=v.F.Tiles.Single();bed.Soil.Moisture=10;bed.Weed=true;  // ↳ Vergleichbarer echter Bedarf am Morgen.
            Clock(v,725);  // ↳ Die Simulation arbeitet ohne Handauftrag bis nach Schichtende.
            Check(v.F.Day==day&&v.Game.Wet(bed)==care.Water&&bed.Weed!=care.Weed&&v.Payroll.Count==day-1&&  // ↳ Zwei aktive Tage und eine echte Lücke.
                v.Payroll.Last().Kind==care.Plan!.Kind&&v.CanHolder==null,"Pflege und Lohn an Tag "+day);  // ↳ Auch im Urlaub nur ein Lohn.
        }  // ↳ Ende des Dreitagesvergleichs.
        Console.WriteLine("OK PFLEGEDIENST · 3 Tage mit Laden, Gießen und Jäten vor und nach Urlaub, 3 Löhne, manuelle Zuteilung und Gießsperre");  // ↳ Eigener Nachweis für die Ausführung.
    }  // ↳ Ende der Schichtprobe.
    static void PersonalOrder(){  // ↳ Eine freie, eine blockierte und eine bereits begonnene Aufgabe derselben Person vergleichen.
        var v=Farm(3);v.F.Tiles[0].Weed=true;Accept(v.Engage("tomke",Contract.Aushilfe));  // ↳ Ein Standort eignet sich für Jäten und Gießen.
        var w=v.Employee("tomke")!;int duties=w.Duties;Accept(v.SetDuties(w.Key,duties,false));  // ↳ Die Prüfung selbst darf die Automatik nicht starten.
        Accept(v.SetPersonRank(w.Key,"water",1));Accept(v.SetAreaRank("care",2));  // ↳ Persönliche Stufe vor der Wahl des Hofs.
        Check(v.PreviewDuty(w.Key) is {Next:null,Block.Length:>0},"Keine Vergabe vor Schichtbeginn");  // ↳ Keine unverbindliche Rangliste als wirksame Schicht darstellen.
        Accept(v.BookShift(w.Key,v.F.Day,300,360));Until(v,()=>w.OnDuty,"Beginn der persönlichen Reihenfolge");  // ↳ Die Untersuchung verwendet eine echte Zusage und Lohnabrechnung.
        int dry=v.PreviewDuty(w.Key).Next!.Site;var saved=ValleyStore.Encode(v);  // ↳ Den freien Ausgangszustand für einen Vergleich festhalten.
        Check(v.PreviewDuty(w.Key) is {Next.Tool:"water",Rank:1,Why:"eigene Stufe",Skipped:null}&&saved.SequenceEqual(ValleyStore.Encode(v)),"Vorschau vergibt nichts");  // ↳ Die eigene Wahl ist weder zusätzlicher Lohn noch Auftrag.
        Accept(v.Order("water",At(v,2)));v=Reload(v);w=v.Employee("tomke")!;  // ↳ Die Kanne bleibt bei der Hofleitung, das erste Beet dagegen frei.
        var next=v.PreviewDuty(w.Key);Check(next is {Next.Tool:"weed",Rank:2,Why:"Hofstufe",Skipped.Tool:"water"}&&next.Block.Contains("Gießkanne"),"Kanne überspringen");  // ↳ Eine niedrigere freie Tätigkeit statt des blockierten Auftrags erklären.
        v.Cancel();Check(v.PreviewDuty(w.Key).Next?.Site==dry,"Freigegebene Kanne");  // ↳ Die Sperre muss unmittelbar nach Abbruch verschwinden.
        Accept(v.SetDuties(w.Key,0,true));Check(v.PreviewDuty(w.Key).Next==null,"Ohne Zuständigkeit keine Vergabe");  // ↳ Die Stufe allein genügt nicht.
        Accept(v.SetDuties(w.Key,duties,true));v=Reload(v);w=v.Employee("tomke")!;  // ↳ Erst jetzt die bestätigte Automatik arbeiten lassen.
        Until(v,()=>w.Body.Jobs.Any(j=>j.Tool=="water"),"Persönlicher Arbeitsbeginn");  // ↳ Die reguläre Suche zur nächsten vollen Fünf-Minuten-Grenze abwarten.
        Check(w.Body.Jobs.First(j=>j.Tool=="water").Id==dry&&v.PreviewDuty(w.Key) is {Next:null,Block.Length:>0}&&v.Payroll.Count==1,"Gewählte Vergabe, laufender Auftrag und ein Lohn");  // ↳ Keine neue Vergabe während der laufenden Arbeit.
        Console.WriteLine("OK PERSÖNLICHE FOLGE · persönliche Stufe, belegte Kanne, freie Pflege, Zuständigkeit, Abbruch und Laden");  // ↳ Vorschau und reguläre Vergabe sind über denselben Auftrag verbunden.
    }  // ↳ Der Ausgangshof benötigt keine zusätzlichen Speicherfelder.
    // BP-025.18 · Neue Bewerbungen über die Jahre. Echte Tageswechsel mit Jahreszeiten von sieben Tagen: Ankunft, Rückkehr und
    // Wegzug nach Personal.psv, jede Meldung genau einmal, Beschäftigte bleiben, Anlass im Urlaubswunsch, Laden und alter Spielstand.
    static void Newcomers(){  // ↳ Läuft vom ersten Frühling bis zum Herbst im dritten Jahr.
        string[] six=["tomke","enno","selma","kalle","frieda","bogdan"];  // ↳ Die Bewerbungen vor diesem Paket.
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=5000;  // ↳ Kurze Jahreszeiten und genug Geld für Löhne.
        Check(Applicant.All.Count==26&&Applicant.All.Take(6).Select(a=>a.Key).SequenceEqual(six)&&v.Applicants.Select(a=>a.Key).SequenceEqual(six)&&  // ↳ Die sechs ersten Zeilen bleiben unverändert vorn.
            Applicant.All.Take(6).All(a=>a is {Arrives:0,Seasons:15,Leaves:-1})&&Applicant.All.Skip(6).All(a=>a.Arrives>0)&&Applicant.All.All(a=>a.Reasons.Count>=3),"Sechs Bewerbungen zu Spielbeginn");  // ↳ Neue Personen kommen später, jede mit mindestens drei Anlässen.
        Check(v.HireBlock("jakob")=="Jakob Wendt ist noch nicht im Tal."&&!v.Engage("jakob",Contract.Aushilfe).Ok&&v.S.Staff==null,"Vor der Ankunft");  // ↳ Keine Einstellung vor der Ankunft, kein Personalbuch.
        var told=new List<(int Season,string Text)>();  // ↳ Alle Meldungen zu Bewerbungen, unabhängig von der Länge der Hofpost.
        int Season()=>v.F.Calendar/v.F.Options.Length;  // ↳ Jahreszeiten seit dem ersten Frühling.
        void Night(){  // ↳ Ein echter Tageswechsel über „Tag beenden“.
            Accept(v.Finish());  // ↳ Schließt den Tag mit allen Nachtschritten ab.
            foreach(var n in v.Notices.Where(n=>n.Day==v.F.Day&&n.Path=="crew"&&n.Kind==BulletinKind.Farm&&(n.Text.StartsWith("Neu im Tal: ")||n.Text.Contains(" ist wieder im Tal "))).Reverse())  // ↳ Nur die Meldungen dieses Morgens, in der Folge ihres Eintrags.
                told.Add((Season(),n.Text));  // ↳ Merkt Jahreszeit und Text.
        }  // ↳ Ende von Night
        void To(int season){while(Season()<season)Night();}  // ↳ Bis zum ersten Morgen der Jahreszeit.
        string Stay(string key)=>v.StayText(Applicant.Find(key)!);  // ↳ Zeile im Fenster Personal.
        To(1);  // ↳ Erster Sommer.
        Check(told.SequenceEqual([(1,"Neu im Tal: Svenja Petersen, Gartenbaustudentin, sucht Aushilfe auf Abruf. Sie bleibt bis zum Ende des Sommers und kommt bis Jahr 3 jedes Jahr wieder. Die Bewerbung liegt im Fenster Personal.")]),"Ankunft im ersten Sommer · "+string.Join(" / ",told));  // ↳ Genau eine Meldung.
        Check(v.Applicants.Count==7&&v.Applicants[0].Key=="svenja"&&Stay("svenja")=="Im Tal jeden Sommer bis Jahr 3   ·   diesmal bis Ende Sommer"&&Stay("tomke")=="Bleibt dauerhaft im Tal"&&  // ↳ Neueste Bewerbung zuerst mit ihrer Saison.
            v.Possibilities().Single(o=>o.Key=="crew").Detail.StartsWith("7 Bewerbungen liegen vor."),"Neueste Bewerbung zuerst · "+Stay("svenja"));  // ↳ Der Hofrat zählt die Personen im Tal.
        To(2);  // ↳ Herbst im ersten Jahr.
        Check(told.Count==2&&told[1]==(2,"Neu im Tal: Jakob Wendt, Wandernder Erntehelfer, sucht Aushilfe auf Abruf. Er zieht nach dem Herbst weiter. Die Bewerbung liegt im Fenster Personal.")&&  // ↳ Jakob bleibt nur diesen Herbst.
            v.HireBlock("svenja")=="Svenja Petersen ist erst im Sommer wieder im Tal."&&v.Applicants.All(a=>a.Key!="svenja")&&v.Applicants[0].Key=="jakob"&&  // ↳ Die Saison von Svenja ist vorbei.
            Stay("jakob")=="Im Tal bis Ende Herbst, Jahr 1   ·   zieht dann weiter","Jakob kommt, Svenja geht · "+string.Join(" / ",told));  // ↳ Wegzug in der Zeile.
        Accept(v.Engage("jakob",Contract.Aushilfe));  // ↳ Wer eingestellt ist, bleibt im Tal.
        To(3);  // ↳ Winter im ersten Jahr.
        Check(told.Count==3&&told[2].Text.StartsWith("Neu im Tal: Marta Kowalczyk, Tierpflegerin, sucht Teilzeit.")&&v.Employee("jakob")!=null&&  // ↳ Jakob arbeitet weiter.
            v.Applicants.Any(a=>a.Key=="jakob")&&Stay("jakob").StartsWith("Arbeitet seit Tag "),"Jakob bleibt auf dem Hof");  // ↳ In der Liste als Beschäftigter.
        v=CheckedReload(v,Check);  // ↳ Laden ändert die Liste nicht.
        Check(v.Applicants.Select(a=>a.Key).SequenceEqual(["marta","jakob",..six]),"Liste nach dem Laden · "+string.Join(" ",v.Applicants.Select(a=>a.Key)));  // ↳ Marta zuerst, Jakob als Beschäftigter.
        Accept(v.Dismiss("jakob"));  // ↳ Aushilfe ohne Abfindung.
        Check(v.Applicants.All(a=>a.Key!="jakob")&&v.HireBlock("jakob")=="Jakob Wendt hat das Tal verlassen."&&!v.Engage("jakob",Contract.Aushilfe).Ok,"Nach der Kündigung weitergezogen");  // ↳ Kein zweites Angebot nach dem Wegzug.
        Accept(v.Engage("marta",Contract.Teilzeit));  // ↳ Feste Stelle mit Urlaubsanspruch.
        To(5);  // ↳ Sommer im zweiten Jahr.
        Check(told.Skip(3).SequenceEqual([(4,"Neu im Tal: Torben Lüders, Junglandwirt, sucht Vollzeit. Die Bewerbung liegt im Fenster Personal."),  // ↳ Ganzjährig ohne Satz zur Dauer.
            (5,"Svenja Petersen ist wieder im Tal und sucht Aushilfe auf Abruf. Sie bleibt bis zum Ende des Sommers und kommt bis Jahr 3 jedes Jahr wieder. Die Bewerbung liegt im Fenster Personal."),  // ↳ Rückkehr.
            (5,"Neu im Tal: Ionela Marin, Saisonkraft, sucht Aushilfe auf Abruf. Sie bleibt bis zum Ende des Herbstes und kommt jedes Jahr wieder. Die Bewerbung liegt im Fenster Personal.")]),"Zweites Jahr · "+string.Join(" / ",told));  // ↳ Saisonkraft.
        Check(v.Applicants.Select(a=>a.Key).SequenceEqual(["svenja","ionela","torben","marta",..six]),"Neueste zuerst · "+string.Join(" ",v.Applicants.Select(a=>a.Key)));  // ↳ Gleiche Ankunft in der Reihenfolge der Datei.
        Accept(v.Engage("svenja",Contract.Aushilfe));  // ↳ Beschäftigte erhalten keine Meldung zur Rückkehr.
        var marta=Applicant.Find("marta")!;  // ↳ Anlässe aus Personal.psv.
        Bulletin? Wish()=>v.Notices.FirstOrDefault(n=>n.Text.StartsWith("Marta Kowalczyk wünscht sich am Tag "));  // ↳ Hofpost zum Urlaubswunsch.
        for(int i=0;i<200&&Wish()==null;i++)Night();  // ↳ Bis zum ersten Urlaubswunsch.
        Check(Wish() is {} wish&&marta.Reasons.Count(r=>wish.Text.Contains(" frei. "+r+" Entscheide im Fenster Personal."))==1&&Season()<=10,"Anlass im Urlaubswunsch · "+Wish()?.Text);  // ↳ Genau ein Anlass zwischen Wunsch und Hinweis.
        string wished=Wish()!.Text;  // ↳ Text bis zum Laden.
        To(10);  // ↳ Herbst im dritten Jahr.
        Check(told.Skip(6).Select(x=>(x.Season,x.Text.StartsWith("Neu im Tal: ")?x.Text[..x.Text.IndexOf(',')]:x.Text)).SequenceEqual([(6,"Neu im Tal: Gerd Tönnies"),(7,"Neu im Tal: Ulrike Sander"),(8,"Neu im Tal: Hauke Brandt"),  // ↳ Je Jahreszeit die neuen Personen.
            (8,"Neu im Tal: Merle Schulte"),(9,"Ionela Marin ist wieder im Tal und sucht Aushilfe auf Abruf. Sie bleibt bis zum Ende des Herbstes und kommt jedes Jahr wieder. Die Bewerbung liegt im Fenster Personal."),(9,"Neu im Tal: Clara Vogt"),(10,"Neu im Tal: Luis Ferreira")])&&  // ↳ Svenja ist eingestellt und meldet sich nicht.
            told.Count(x=>x.Text.StartsWith("Neu im Tal: Hauke Brandt, Waldarbeiter, sucht Teilzeit. Er bleibt bis zum Ende des Herbstes und kommt jedes Jahr wieder."))==1,"Drittes Jahr · "+string.Join(" / ",told.Skip(6)));  // ↳ Saison von Frühling bis Herbst.
        string[] list=["luis","ionela","hauke","merle","ulrike","gerd","torben","marta","svenja",..six];  // ↳ Neueste Ankunft zuerst, Svenja als Beschäftigte nach ihrer Ankunft.
        Check(v.Applicants.Select(a=>a.Key).SequenceEqual(list)&&Stay("hauke")=="Im Tal von Frühling bis Herbst   ·   diesmal bis Ende Herbst"&&Stay("luis")=="Im Tal seit Herbst, Jahr 3   ·   bleibt dauerhaft"&&  // ↳ Saison und Ankunft in der Zeile.
            v.HireBlock("clara")=="Clara Vogt hat das Tal verlassen."&&v.HireBlock("agnes")=="Agnes Kluge ist noch nicht im Tal.","Liste im dritten Jahr · "+string.Join(" ",v.Applicants.Select(a=>a.Key)));  // ↳ Wegzug und spätere Ankunft.
        v=CheckedReload(v,Check);  // ↳ Laden ohne Abweichung.
        Check(v.Applicants.Select(a=>a.Key).SequenceEqual(list)&&v.Notices.Count(n=>n.Text==wished)<=1&&told.Count==13,"Nach dem Laden");  // ↳ Keine neue Meldung beim Laden.
        var old=Valley.Create(263);old.F.Options.Length=7;old.SetBulletins(BulletinKind.Farm,false);  // ↳ Wie ein älterer Stand ohne Meldungen zu Bewerbungen.
        while(old.F.Calendar<70)Accept(old.Finish());  // ↳ Echte Tageswechsel bis zum Herbst im dritten Jahr.
        old.SetBulletins(BulletinKind.Farm,true);old=Reload(old);  // ↳ Über das echte Speicherformat, der Spielstand kennt keine eigene Angabe dazu.
        Check(old.Applicants.Select(a=>a.Key).SequenceEqual(["luis","ionela","hauke","merle","ulrike","gerd","torben","marta",..six])&&  // ↳ Alle Personen der Jahreszeit sofort in der Liste.
            !old.Notices.Any(n=>n.Path=="crew"),"Älterer Spielstand");  // ↳ Ohne Meldungen früherer Jahreszeiten.
        Console.WriteLine($"OK PERSONAL NEUE BEWERBUNGEN · 6 zu Spielbeginn, {told.Count} Meldungen in zehn Jahreszeiten je einmal · neueste zuerst, Saison, Rückkehr und Wegzug · Jakob bleibt eingestellt über den Herbst hinaus · Anlass im Urlaubswunsch · {list.Length} nach dem Laden · älterer Spielstand mit 14");  // ↳ Eigener Nachweis.
    }  // ↳ Ende von Newcomers

    public static void Run(){  // ↳ Definiert die Aktion Run
        FirstShiftProof();  // ↳ Den Beleg der ersten Schicht unabhängig von der Bildrate prüfen.
        PersonalOrder();  // ↳ Die individuelle Arbeitsfolge mit und ohne Freigabe prüfen.
        SharedHomeWage();  // ↳ Gemeinsame Arbeitszeit im Lager vor den übrigen Schichtproben prüfen.
        CareShifts();  // ↳ Vorschau und tatsächliche Diensttage abgleichen.
        StudyReservations();  // ↳ Prüft die Teilübergabe vor dem Start eines Beetvergleichs.
        CareComparison();  // ↳ Vergleicht denselben Saatbestand von Hand, in der Morgenrunde und mit zwei Aushilfen.
        CutHandover();  // ↳ Prüft die Übernahme eines Rückschnitts.
        ShiftLimit();  // ↳ Volle Aufgabenlisten vor und während des Brunnenwegs prüfen.
        ManyWaits();  // ↳ Prüft einen großen Hof bei laufender Schicht.
        WaterDeadline();  // ↳ Prüft zuerst den Wechsel zwischen Gießdienst und Ernte.
        StaffReturn();  // ↳ Abbruch und Schichtende mit genau einer belegten Heimfahrt prüfen.
        LastSlot();  // ↳ Prüft den Rückweg bei entfallenem Folgeauftrag.
        SharedFrame();  // ↳ Prüft zuerst den Umbau am geteilten Beet.
        WorkFrames();  // ↳ Prüft die Bildraten vor den übrigen Schichtfällen.
        FirstShift();  // ↳ Ruft FirstShift auf
        HarvestRun();  // ↳ Ruft HarvestRun auf
        ShiftChange();  // ↳ Ruft ShiftChange auf
        Contracts();  // ↳ Ruft Contracts auf
        Training();  // ↳ Ruft Training auf
        Handover();  // ↳ Ruft Handover auf
        TwoWeeks();  // ↳ Ruft TwoWeeks auf
        SeedBeds();  // ↳ Ruft SeedBeds auf
        Guidance();  // ↳ Ruft Guidance auf
        StableRound();  // ↳ Ruft StableRound auf
        StableWeek();  // ↳ Ruft StableWeek auf
        StableRules();  // ↳ Ruft StableRules auf
        MoveDuringSowing();  // ↳ Prüft den Wechsel des Eingangs vor und nach der Auftragsfreigabe.
        RemovalDuringSowing();  // ↳ Prüft den Abbau während einer übergebenen Aussaat.
        Sowing();  // ↳ Ruft Sowing auf
        Foreman();  // ↳ Ruft Foreman auf
        MiraDays();  // ↳ Ruft MiraDays auf
        ContractCover();  // ↳ Den Ausfall gegen die echte Vertragsbuchung stellen.
        StandIn();  // ↳ Ruft StandIn auf
        Ranks();  // ↳ Ruft Ranks auf
        ZonePriority();  // ↳ Die zusätzliche Zonenwahl nach der unveränderten Hof- und Personenprobe prüfen.
        DeadlinePriority();  // ↳ Die heutige Frist gegen eine unabhängige Zonenstufe prüfen.
        EveningOrder();  // ↳ Die Regel am eigenen Hof bleibt auf Wunsch abschaltbar.
        Urge();  // ↳ Prüft Überstundenvorschläge vor und nach dem Laden.
        Newcomers();  // ↳ Neue Bewerbungen über zehn Jahreszeiten mit Hofpost, Saison, Wegzug und Laden (BP-025.18).
    }  // ↳ Ende von Run
}  // ↳ Ende von WorkforceTests
