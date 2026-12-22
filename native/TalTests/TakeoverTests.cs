using System.Text.Json.Nodes;  // ↳ Vergleicht Spielstände ohne die Felder der Hofleitung.
using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Hofübergabe (BP-072.04): Vorschau ohne Wirkung, Sperren, Bestätigung genau einmal, Laden, manipulierte Spielstände
// und ein ausgebauter Hof, der nach der Übergabe bis auf Name und Figur der Leitung gleich bleibt und gleich weiterläuft.
static class TakeoverTests  // ↳ Bündelt die Kernproben der Hofübergabe.
{  // ↳ Beginn von TakeoverTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Hofübergabe · "+text);}  // ↳ Meldet den ersten Fehler mit Bereich.
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Verlangt eine erfolgreiche Aktion.
    static void Refused(Result r,string start,string what)=>Check(!r.Ok&&r.Message.StartsWith(start),what+" · "+r.Message);  // ↳ Verlangt eine Ablehnung mit dem erwarteten Grund.
    static void Reject(Valley v,string what){  // ↳ Ein manipulierter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);Check(false,"Manipulation angenommen · "+what);}  // ↳ Das Speichern muss scheitern.
        catch(InvalidDataException){}  // ↳ Die Spielstandprüfung lehnt ab.
    }  // ↳ Ende von Reject
    static void Drain(Valley v){  // ↳ Wartet, bis die Hofperson ihre Aufträge erledigt hat.
        for(int i=0;i<30000&&(v.Busy||v.Player.Next!=null);i++)v.Advance(.05);  // ↳ Kleine Schritte wie in den übrigen Kernproben.
        Check(!v.Busy&&v.Player.Next==null,"Auftrag hängt");  // ↳ Ohne fertige Arbeit keine Übergabe.
    }  // ↳ Ende von Drain
    static void Until(Valley v,int day){while(v.F.Day<day)Good(v.Finish());}  // ↳ Beendet Tage bis zum gewünschten Tag.
    // Der Spielstand ohne Name und Figur der Hofleitung und ohne die Liste der Übergaben.
    static string Rest(Valley v){  // ↳ Alles, was eine Übergabe nicht verändern darf.
        var node=JsonNode.Parse(LogicAudit.Raw(v))!;  // ↳ Derselbe Spielstand wie beim Speichern.
        var world=node["world"]!.AsObject();  // ↳ Der eigentliche Hof.
        foreach(var key in new[]{"name","male","takeovers"})world.Remove(key);  // ↳ Nur diese Felder ändert die Übergabe.
        world["people"]![0]!.AsObject().Remove("name");  // ↳ Die Figur der Hofleitung trägt denselben Namen.
        return node.ToJsonString();  // ↳ Vergleichbare Zeichenfolge.
    }  // ↳ Ende von Rest

    public static void Run(){  // ↳ Führt alle Proben der Hofübergabe aus.
        Blocks();  // ↳ Sperren, Vorschau ohne Wirkung und veraltete Vorschauen.
        Confirm();  // ↳ Bestätigung, Chronik, Rückgabe und Laden.
        Manipulated();  // ↳ Manipulierte Spielstände.
        Whole();  // ↳ Ausgebauter Hof bleibt gleich und läuft gleich weiter.
        Animals();  // ↳ Weidetiere und Bienenvölker im Eigentum.
        Taxes();  // ↳ Steuern unter den Verpflichtungen.
    }  // ↳ Ende von Run

    static void Blocks(){  // ↳ Jede Sperre nennt ihren Grund und ändert nichts.
        var v=Valley.Create(263);  // ↳ Derselbe Starthof wie in den Finanzproben.
        string first=v.S.Name,mira=v.S.People[1].Name,applicant=Applicant.All[0].Name.Split(' ')[0].ToUpperInvariant();  // ↳ Gründung, Helferin und Vorname einer Bewerbung.
        var before=ValleyStore.Encode(v);  // ↳ Bytefolge vor allen Vorschauen.
        (string Name,string Reason)[] cases=[  // ↳ Eingabe und erwarteter Anfang des Sperrgrunds.
            ("","Trage den Namen"),("   ","Trage den Namen"),(first.ToLowerInvariant(),$"{first} leitet den Hof bereits."),  // ↳ Leer und dieselbe Person.
            (mira,$"{mira} lebt schon im Tal"),(applicant,$"{applicant} lebt schon im Tal"),(v.S.Village,$"{v.S.Village} lebt schon im Tal"),  // ↳ Namen im Tal und auf der Bewerbungsliste.
            (new string('A',23),"Der Name ist zu lang."),("Jo\u0007na","Der Name enthält Zeichen")];  // ↳ Grenzen der Schreibweise wie beim Gründen.
        foreach(var (name,reason) in cases){  // ↳ Prüft jede Sperre einzeln.
            var blocked=v.TakeoverPlan(name,true);  // ↳ Vorschau mit gesperrtem Namen.
            Check(!blocked.Ok&&blocked.Reason.StartsWith(reason)&&blocked.Lines.Count==6,$"Sperre „{name}“ · {blocked.Reason}");  // ↳ Grund und vollständige Gegenüberstellung.
            Refused(v.ConfirmTakeover(blocked),reason,"Bestätigung trotz Sperre");  // ↳ Die Bestätigung nennt denselben Grund.
        }  // ↳ Ende der Sperrfälle
        Refused(v.ConfirmTakeover(null),"Die Vorschau fehlt.","Ohne Vorschau");  // ↳ Ohne Gegenüberstellung keine Übergabe.
        Check(v.TakeoverPlan("",false).Lines[0].After=="Noch kein Name eingetragen","Leere Eingabe");  // ↳ Vor der Eingabe steht kein erfundener Name.
        var open=v.TakeoverPlan("Jale",false);  // ↳ Eine bestätigbare Vorschau, die nicht bestätigt wird.
        Check(open.Ok&&before.SequenceEqual(ValleyStore.Encode(v))&&v.S.Name==first&&v.Takeovers.Count==0,"Vorschau oder Ablehnung verändert den Hof");  // ↳ „Nicht übergeben“ verwirft nur die Vorschau.
        Good(v.Order("hoe",new(0,0)));  // ↳ Die Hofperson bekommt Arbeit.
        var busy=v.TakeoverPlan("Jale",false);  // ↳ Vorschau während der Arbeit.
        Check(busy.Reason=="Erst die laufende Arbeit abschließen.","Laufende Arbeit · "+busy.Reason);  // ↳ Übergabe erst mit freien Händen.
        Refused(v.ConfirmTakeover(open),"Der Hof hat sich seit der Vorschau verändert.","Vorschau vor dem Auftrag");  // ↳ Die alte Vorschau kennt die Arbeit nicht.
        Drain(v);  // ↳ Die Arbeit ist fertig.
        var plan=v.TakeoverPlan("Jale",false);  // ↳ Neue Vorschau mit freien Händen.
        Check(plan.Ok,"Nach der Arbeit · "+plan.Reason);  // ↳ Jetzt ist die Übergabe möglich.
        Good(v.Finish());  // ↳ Ein neuer Tag beginnt.
        Refused(v.ConfirmTakeover(plan),"Der Hof hat sich seit der Vorschau verändert.","Vorschau vom Vortag");  // ↳ Keine Übergabe auf alter Grundlage.
        plan=v.TakeoverPlan("Jale",false);  // ↳ Vorschau für den neuen Tag.
        var loaded=Reload(v);  // ↳ Der Spielstand wird vor der Bestätigung geladen.
        Refused(loaded.ConfirmTakeover(plan),"Die Vorschau gehört zu einem anderen Spielstand.","Laden vor der Bestätigung");  // ↳ Die geladene Hofinstanz übernimmt keine fremde Vorschau.
        Check(loaded.S.Name==first&&loaded.Takeovers.Count==0&&v.S.Name==first,"Leitung nach abgelehnter Bestätigung");  // ↳ Beide Instanzen bleiben unverändert.
        Console.WriteLine($"OK HOFUEBERGABE SPERREN · {cases.Length} Sperrgründe ohne Wirkung · Vorschau ändert keinen Byte des Spielstands · veraltete Vorschau nach Arbeit und Tageswechsel abgelehnt · Laden vor der Bestätigung lässt {first} im Amt");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Blocks

    static void Confirm(){  // ↳ Bestätigung, Gegenüberstellung, Chronik und Laden.
        var v=Valley.Create(263);  // ↳ Starthof.
        string first=v.S.Name;  // ↳ Die gründende Person.
        Until(v,3);  // ↳ Die Übergabe folgt nicht am Gründungstag.
        var sheet=v.Balance();decimal money=v.F.Money;  // ↳ Bilanz und Kasse wie im Hofbuch.
        var before=ValleyStore.Encode(v);  // ↳ Bytefolge vor der Vorschau.
        var plan=v.TakeoverPlan(" Jale ",false);  // ↳ Leerzeichen am Rand zählen nicht.
        Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert den Hof");  // ↳ Die Vorschau bucht und reserviert nichts.
        Check(plan is {Ok:true,To:"Jale",Since:1,Day:3}&&plan.From==first&&plan.Balance.Total==sheet.Total&&plan.Balance.Debt==sheet.Debt,"Vorschau · "+plan.Reason);  // ↳ Personen, Beginn der Leitung und Bilanz.
        Check(plan.Lines.Select(l=>l.Topic).SequenceEqual(["Personen","Eigentum","Kasse und Bilanz","Verpflichtungen","Zuständigkeiten","Private Mittel"]),"Themen der Gegenüberstellung");  // ↳ Feste Reihenfolge der Anzeige.
        Check(plan.Lines[0].Before==$"{first} · Bäuerin · leitet den Hof seit Tag 1"&&plan.Lines[0].After=="Jale · Bäuerin · leitet den Hof ab Tag 3","Personen · "+plan.Lines[0].After);  // ↳ Beide Personen mit Rolle.
        Check(plan.Lines[2].Before==$"Kasse {Euro.Show(money)} · Vermögen {Euro.Show(sheet.Total)} · Schulden {Euro.Show(0)}"&&plan.Lines[2].After.EndsWith($"Eigenkapital {Euro.Show(sheet.Equity)}"),"Kasse und Bilanz · "+plan.Lines[2].Before);  // ↳ Dieselben Beträge wie in der Bilanz.
        Check(plan.Lines[3].Before=="Keine offenen Verpflichtungen."&&plan.Lines[3].After=="Keine.","Verpflichtungen eines neuen Hofs · "+plan.Lines[3].Before);  // ↳ Starthof ohne Kredit, Vertrag und Personal.
        Check(plan.Lines[4].Before==$"Hofleitung {first} · Tagesplanung bei der Hofleitung"&&plan.Lines[4].After=="Hofleitung Jale · Tagesplanung bei der Hofleitung"&&  // ↳ Nur die Leitung wechselt.
            plan.Lines[5].Before==$"Bleiben bei {first}, sie gehören nicht zum Hof."&&plan.Lines[5].After=="Wechseln nur mit eigener Vereinbarung.","Zuständigkeiten · "+plan.Lines[4].Before);  // ↳ Private Mittel wechseln nicht.
        string rest=Rest(v);  // ↳ Alles außer der Hofleitung.
        Good(v.ConfirmTakeover(plan));  // ↳ Bestätigt die Übergabe.
        var entry=new Takeover(3,first,"Jale",Euro.Round(sheet.Total),Euro.Round(sheet.Debt),money);  // ↳ Erwartete Übergabebilanz.
        Check(v.S.Name=="Jale"&&v.Player.Name=="Jale"&&!v.S.Male&&v.Takeovers.SequenceEqual([entry])&&v.F.Money==money,"Übergabe eingetragen");  // ↳ Neue Leitung, gleiche Kasse.
        Check(Rest(v)==rest,"Übergabe ändert mehr als die Leitung · "+LogicAudit.Diff(rest,Rest(v)));  // ↳ Hof, Kasse und Personen sonst gleich.
        Refused(v.ConfirmTakeover(plan),"Die Übergabe an Jale ist bereits bestätigt.","Doppelte Bestätigung");  // ↳ Eine Vorschau wirkt genau einmal.
        Check(v.TakeoverPlan("Ole",true).Reason.StartsWith("Heute wurde der Hof bereits übergeben.")&&v.TakeoverPlan(first,false).Reason.StartsWith("Heute"),"Zweite Übergabe am selben Tag");  // ↳ Eine Übergabe je Tag.
        var lines=v.ChronicleLines();  // ↳ Alle Zeilen der Hofchronik.
        Check(lines.Count(l=>l is {Kind:"Hofübergabe",Day:3,Title:"Hofübergabe an Jale"}&&l.Text==Valley.TakeoverText(entry))==1&&  // ↳ Die Übergabe genau einmal mit ihrer Bilanz.
            lines.Single(l=>l.Kind=="Hof").Text.StartsWith($"{first} beginnt in "),"Hofchronik");  // ↳ Die Gründung nennt weiter die erste Leitung.
        Check(v.ChronicleLines("Jale").Any(l=>l.Kind=="Hofübergabe")&&v.ChronicleLines(first).Any(l=>l.Kind=="Hof"),"Suche in der Chronik");  // ↳ Die Suche findet beide Personen.
        var r=CheckedReload(v,Check);  // ↳ Speichern und Laden ohne Abweichung.
        Check(r.S.Name=="Jale"&&r.Takeovers.SequenceEqual(v.Takeovers)&&r.FirstLeader==first&&r.LeaderSince==3,"Nach dem Laden");  // ↳ Die Übergabe bleibt im Spielstand.
        Until(r,4);  // ↳ Am nächsten Tag ist eine weitere Übergabe möglich.
        var back=r.TakeoverPlan(first,false);  // ↳ Die erste Leitung übernimmt wieder.
        Check(back.Ok&&back.Since==3&&back.Lines[0].Before=="Jale · Bäuerin · leitet den Hof seit Tag 3","Rückgabe · "+back.Reason);  // ↳ Eine Rückgabe ist eine gewöhnliche Übergabe.
        Refused(Reload(r).ConfirmTakeover(back),"Die Vorschau gehört zu einem anderen Spielstand.","Vorschau aus anderem Spielstand");  // ↳ Laden vor der Bestätigung.
        Good(r.PlanMira(1|4));  // ↳ Der Hof bucht Mira an festen Tagen.
        Refused(r.ConfirmTakeover(back),"Der Hof hat sich seit der Vorschau verändert.","Vorschau vor der festen Buchung");  // ↳ Die Verpflichtungen haben sich geändert.
        back=r.TakeoverPlan(first,true);  // ↳ Neue Vorschau, diesmal als Bauer.
        Check(back.Ok&&back.Lines[3].Before.StartsWith("Mira an festen Tagen, Löhne ")&&back.Lines[3].After==$"Gehen unverändert an {first}, mit denselben Terminen, Raten und Preisen.","Feste Tage als Verpflichtung · "+back.Lines[3].Before);  // ↳ Mira bleibt beim Hof.
        Good(r.ConfirmTakeover(back));  // ↳ Zweite Übergabe.
        Check(r.S.Name==first&&r.S.Male&&r.Takeovers.Count==2&&r.FirstLeader==first&&r.LeaderSince==4,"Zweite Übergabe");  // ↳ Rückgabe mit neuer Figur.
        r=CheckedReload(r,Check);  // ↳ Beide Übergaben im Spielstand.
        Check(r.ChronicleLines().Count(l=>l.Kind=="Hofübergabe")==2&&r.Takeovers[1].From=="Jale","Zwei Chronikzeilen");  // ↳ Jede Übergabe genau einmal.
        Console.WriteLine($"OK HOFUEBERGABE BESTAETIGUNG · {first} übergibt an Tag 3 an Jale mit Vermögen {Euro.Show(entry.Assets)} und Kasse {Euro.Show(entry.Cash)} · Kasse und übriger Spielstand unverändert · zweite Bestätigung und zweite Übergabe am selben Tag abgelehnt · Chronik, Suche und Laden · Rückgabe an Tag 4 als Bauer");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Confirm

    static void Manipulated(){  // ↳ Die Spielstandprüfung lehnt unmögliche Übergaben ab.
        var v=Valley.Create(263);Until(v,2);  // ↳ Hof am zweiten Tag.
        Good(v.ConfirmTakeover(v.TakeoverPlan("Jale",false)));  // ↳ Eine echte Übergabe.
        var list=v.S.Takeovers!;var good=list[0];  // ↳ Die gültige Eintragung.
        (Takeover Bad,string What)[] cases=[  // ↳ Je eine unmögliche Angabe.
            (good with{Day=3},"Tag in der Zukunft"),(good with{Day=0},"Tag null"),(good with{To=""},"ohne Namen"),  // ↳ Tage und Namen.
            (good with{To=good.From.ToLowerInvariant()},"gleiche Person"),(good with{From=" "+good.From},"ungültige Schreibweise"),(good with{To=new string('B',23)},"zu langer Name"),  // ↳ Schreibweise wie beim Gründen.
            (good with{Assets=-1},"negatives Vermögen"),(good with{Debt=200.01m},"Schulden über dem Kreditrahmen"),(good with{Cash=0.001m},"Bruchteil eines Cents")];  // ↳ Beträge in Cent.
        foreach(var (bad,what) in cases){list[0]=bad;Reject(v,what);}  // ↳ Keiner dieser Stände darf gespeichert werden.
        list[0]=good;list.Add(good);Reject(v,"zwei Übergaben am selben Tag");  // ↳ Eine Übergabe je Tag.
        list.Clear();Reject(v,"leere Liste");  // ↳ Höfe ohne Übergabe speichern das Feld nicht.
        list.Add(good);var r=CheckedReload(v,Check);  // ↳ Der echte Stand bleibt gültig.
        Check(r.Takeovers.SequenceEqual([good]),"Gültige Übergabe nach den Proben");  // ↳ Die Proben hinterlassen keine Spuren.
        Console.WriteLine($"OK HOFUEBERGABE SPIELSTAND · {cases.Length+2} manipulierte Übergaben abgelehnt (Tage, Namen, Centbeträge, Kreditrahmen, Doppelung, leere Liste) · gültige Übergabe lädt bytegleich");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Manipulated

    static void Whole(){  // ↳ Ein ausgebauter Hof wechselt nur die Leitung.
        var v=Valley.Create(783);v.F.Money=800;  // ↳ Derselbe Hof wie in den Tierproben, mit Geld für den Ausbau.
        Good(v.Build("coop",new(-9,0)));int coop=v.S.Flocks.Single().Id;  // ↳ Hühnerstall auf dem Hof.
        Good(v.Poultry(coop,"hen"));Drain(v);  // ↳ Ein Huhn zieht ein.
        Good(v.Order("hoe",new(0,0)));Drain(v);  // ↳ Ein Beet für den Liefervertrag.
        Good(v.RememberSowing(v.F.Tiles.Single().Id,"pea",0));Good(v.SignDeal(v.DealQuote("pea",new(3,1),true)));  // ↳ Liefervertrag über Erbsen.
        Good(v.Engage("tomke",Contract.Teilzeit));Good(v.Appoint("tomke"));  // ↳ Personal mit Tagesplanung.
        Good(v.PlanMira(1|4));Good(v.AddRule("dry",95));  // ↳ Mira an festen Tagen und eine Betriebsregel.
        Good(v.SetMoneyRules(new(CreditRisk.Normal,true,false,false)));Good(v.AcceptFinance(v.FinancePlan(CreditAction.Borrow,25,2)));  // ↳ Kredit beim Fonds.
        Good(v.TakeCover());Stock(v,"radish",3);  // ↳ Ernteversicherung und Ware im Lager.
        string from=v.S.Name,lead=v.Foreman!.Name;int parcels=v.S.Land.Count(p=>p.Owner==0);  // ↳ Leitung, Vorarbeit und eigene Fläche.
        var plan=v.TakeoverPlan("Jale",true);  // ↳ Vorschau auf dem ausgebauten Hof.
        string owns=plan.Lines[1].Before,duties=plan.Lines[3].Before,charge=plan.Lines[4].Before;  // ↳ Eigentum, Verpflichtungen und Zuständigkeiten.
        Check(plan.Ok,"Ausgebauter Hof · "+plan.Reason);  // ↳ Personal, Kredit und Vertrag sperren die Übergabe nicht.
        Check(owns.StartsWith($"{parcels} Flurst")&&owns.Contains(" · 1 Beet")&&owns.Contains(" · 1 Huhn")&&owns.Contains($" · {v.Stock} Stück Ware"),"Eigentum · "+owns);  // ↳ Fläche, Beet, Tier und Lager.
        Check(duties.StartsWith("Kredit beim Fonds 25,00 €, Rate ")&&duties.Contains(" · Liefervertrag mit ")&&  // ↳ Gläubiger und Abnehmer.
            duties.Contains(" · Ernteversicherung · 1 Arbeitsvertrag und Mira an festen Tagen, Löhne "),"Verpflichtungen · "+duties);  // ↳ Police, Personal und feste Tage.
        Check(charge==$"Hofleitung {from} · Tagesplanung {lead} · 1 Betriebsregel"&&plan.Lines[4].After==$"Hofleitung Jale · Tagesplanung {lead} · 1 Betriebsregel","Zuständigkeiten · "+charge);  // ↳ Nur die Leitung wechselt.
        var before=ValleyStore.Encode(v);string rest=Rest(v);  // ↳ Stand vor der Bestätigung.
        Good(v.ConfirmTakeover(plan));  // ↳ Übergabe an Jale.
        Check(Rest(v)==rest,"Ausgebauter Hof verändert · "+LogicAudit.Diff(rest,Rest(v)));  // ↳ Nur Name und Figur wechseln.
        var twin=ValleyStore.Decode(before);  // ↳ Derselbe Hof ohne Übergabe.
        for(int day=0;day<3;day++){  // ↳ Drei weitere Tage mit Löhnen, Tieren, Vertrag und Kredit.
            Good(v.Finish());Good(twin.Finish());  // ↳ Beide Höfe schlafen eine Nacht.
            Check(Rest(v)==Rest(twin),$"Tag {v.F.Day} · Übergabe wirkt auf den Hofverlauf · "+LogicAudit.Diff(Rest(twin),Rest(v)));  // ↳ Alles läuft gleich weiter.
        }  // ↳ Ende des Zwillingsvergleichs
        v=CheckedReload(v,Check);  // ↳ Laden nach mehreren Tagen.
        Check(v.S.Name=="Jale"&&v.S.Male&&v.Takeovers.Count==1&&v.Bank.Loan!=null&&v.S.Deal!=null&&v.Foreman?.Name==lead,"Nach dem Laden");  // ↳ Kredit, Vertrag und Vorarbeit bestehen weiter.
        Console.WriteLine($"OK HOFUEBERGABE BETRIEB · Kredit, Liefervertrag, Police, Teilzeitkraft mit Tagesplanung, Mira, Regel, Stall und Lager gehen unverändert an Jale · Spielstand außer Name und Figur gleich · Zwilling ohne Übergabe nach drei Tagen gleich");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Whole

    // Weidetiere im Offenstall und Bienenvölker stehen wie die Hühner unter Eigentum (BP-052.02, BP-052.01). Eine leere
    // Beute zählt nur als Bau. Die Übergabe lässt Tiere und Volk unverändert beim Hof.
    static void Animals(){  // ↳ Offenstall mit zwei Schafen und einer Ziege, Bienenstand mit Volk.
        var v=Valley.Create(61);v.F.Money=3_000;  // ↳ Der Hof der Imkereiprobe mit Geld für Stall, Tiere, Stand und Volk.
        int stall=0,stand=0;  // ↳ Offenstall und Bienenstand.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Feste Plätze wie in der Weidetierprobe.
            if(v.Build(Pasture.Kind,c).Ok){stall=v.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id;break;}  // ↳ Der erste freie Platz.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Suchordnung der Imkereiprobe.
            if(v.Build("hive",c).Ok){stand=v.At(c)!.Id;break;}  // ↳ Der erste freie Platz.
        Check(stall!=0&&stand!=0,"Platz für Offenstall und Bienenstand");  // ↳ Beide Bauten stehen.
        string empty=v.TakeoverPlan("Jale",true).Lines[1].Before;  // ↳ Eigentum vor dem Einzug der Tiere.
        Check(!empty.Contains("Schaf")&&!empty.Contains("Ziege")&&!empty.Contains("Bienenvol"),"Leere Ställe und Beute · "+empty);  // ↳ Bauten ohne Tiere.
        foreach(var kind in new[]{"schaf","schaf","ziege"}){Good(v.Herding(stall,"pas_buy",kind));Drain(v);}  // ↳ Zwei Schafe und eine Ziege ziehen ein.
        Good(v.Beekeeping(stand,"bee_buy"));Drain(v);  // ↳ Ein Volk zieht in die Beute.
        var plan=v.TakeoverPlan("Jale",true);string owns=plan.Lines[1].Before;  // ↳ Vorschau mit Tieren.
        Check(plan.Ok&&owns.Contains(" · 2 Schafe · 1 Ziege · 1 Bienenvolk"),"Eigentum mit Weidetieren und Volk · "+owns);  // ↳ Art und Zahl wie im Fenster.
        string rest=Rest(v);Good(v.ConfirmTakeover(plan));  // ↳ Übergabe an Jale.
        Check(Rest(v)==rest,"Tiere verändert · "+LogicAudit.Diff(rest,Rest(v)));  // ↳ Nur die Leitung wechselt.
        v=CheckedReload(v,Check);  // ↳ Laden nach der Übergabe.
        Check(v.S.Pasture!.Animals==3&&v.Colony(stand) is {Empty:false},"Tiere nach dem Laden");  // ↳ Stall und Beute bleiben belegt.
        Good(v.Beekeeping(stand,"bee_give"));Drain(v);  // ↳ Das Volk geht an den Imkerverein.
        string after=v.TakeoverPlan("Mina",false).Lines[1].Before;  // ↳ Eigentum mit leerer Beute.
        Check(after.Contains(" · 2 Schafe · 1 Ziege")&&!after.Contains("Bienenvol"),"Leere Beute ohne Volk · "+after);  // ↳ Nur Beuten mit Volk zählen.
        Console.WriteLine($"OK HOFUEBERGABE TIERE · Eigentum nennt 2 Schafe, 1 Ziege und 1 Bienenvolk, leere Ställe und eine leere Beute keine Tiere · die Übergabe lässt Tiere und Volk beim Hof, auch nach dem Laden");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Animals

    // Steuern stehen unter den Verpflichtungen (BP-071.10): die laufende Pflicht, die Erklärung mit Frist, der Bescheid am
    // Abend der Abgabe, offene Beträge mit ihrem frühesten Termin und nach dem Ende der Pflicht die Erklärung für das Jahr.
    static void Taxes(){  // ↳ Ein Steuerjahr auf dem Hof der Steuerprobe.
        var v=Valley.Create(263);v.F.Money=5_000;  // ↳ Derselbe Hof wie im Steuerjahreslauf.
        string Duty()=>v.TakeoverPlan("Jale",true).Lines[3].Before;  // ↳ Zeile der Verpflichtungen.
        Check(Duty()=="Keine offenen Verpflichtungen.","Ohne Steuerbuch · "+Duty());  // ↳ Neuer Hof ohne Pflicht.
        Good(v.SetTaxRule(true));Check(Duty()=="Steuerpflicht beim Finanzamt","Laufende Pflicht · "+Duty());  // ↳ Die Pflicht allein.
        Until(v,58);var y1=v.PendingTaxYear!;  // ↳ Jahr 1 ist abgeschlossen, die Frist läuft bis Ende Frühling.
        Check(Duty()=="Steuerpflicht beim Finanzamt, Erklärung für Jahr 1 bis Tag 70","Erklärung mit Frist · "+Duty());  // ↳ Wie auf der Seite Steuern.
        y1.Revenue=6_000;y1.Sales=5_000;y1.Expenses=2_500;y1.Depreciation=400;Good(v.FileTaxReturn(v.TaxReturn()!));  // ↳ 3.100 € Gewinn wie in der Steuerprobe.
        Check(Duty()=="Steuerpflicht beim Finanzamt, Bescheid für Jahr 1 heute Abend","Bescheid am Abend · "+Duty());  // ↳ Nach der Abgabe.
        Until(v,59);Check(Duty()=="Steuerpflicht beim Finanzamt, 214,64 € fällig an Tag 63","Nachzahlung mit Termin · "+Duty());  // ↳ Ein Monat Frist.
        Until(v,63);Check(Duty()=="Steuerpflicht beim Finanzamt, 214,64 € heute fällig","Heute fällig · "+Duty());  // ↳ Der Fälligkeitsabend.
        v.F.Money=100;Until(v,64);decimal open=v.TaxOpen;  // ↳ Die Kasse reicht nicht, die Forderung bleibt offen.
        Check(open>=214.64m&&Duty()==$"Steuerpflicht beim Finanzamt, {Euro.Show(open)} fällig seit Tag 63","Überfällig · "+Duty());  // ↳ Betrag mit allen Zuschlägen bis heute.
        Good(v.SetTaxRule(false));  // ↳ Ende der Pflicht mit gezählten Tagen in Jahr 2.
        Check(Duty()==$"Steuern beim Finanzamt, {Euro.Show(open)} fällig seit Tag 63, Erklärung für Jahr 2 nach dem Jahresende","Nach dem Ende · "+Duty());  // ↳ Forderung und Erklärung bleiben.
        var plan=v.TakeoverPlan("Jale",true);  // ↳ Die Übergabe nennt die Verpflichtung für beide Seiten.
        Check(plan.Lines[3].After=="Gehen unverändert an Jale, mit denselben Terminen, Raten und Preisen.","Steuern gehen an die neue Leitung");  // ↳ Kein „Keine.“.
        var fresh=Valley.Create(263);Good(fresh.SetTaxRule(true));Good(fresh.SetTaxRule(false));  // ↳ Beginn und Ende am selben Tag ohne gezählten Tag.
        Check(fresh.TakeoverPlan("Jale",true).Lines[3].Before=="Keine offenen Verpflichtungen.","Beendete Pflicht ohne Rest · "+fresh.TakeoverPlan("Jale",true).Lines[3].Before);  // ↳ Nichts mehr zu tun.
        Console.WriteLine($"OK HOFUEBERGABE STEUERN · Verpflichtungen nennen Steuerpflicht, Erklärung bis Tag 70, Bescheid am Abend, 214,64 € fällig an Tag 63, heute fällig und {Euro.Show(open)} seit Tag 63 · nach dem Ende Forderung und Erklärung für Jahr 2, ohne Rest nichts");  // ↳ Beleg für den Prüflauf.
    }  // ↳ Ende von Taxes
}  // ↳ Ende von TakeoverTests
