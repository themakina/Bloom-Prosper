using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class GardenAdviceTests  // ↳ Definiert die Klasse GardenAdviceTests
{  // ↳ Beginn von GardenAdviceTests
    internal static void Check(bool success,string what){  // ↳ Definiert die Aktion Check
        if(!success)throw new InvalidOperationException("Sommermorgen · "+what);  // ↳ Bricht mit new InvalidOperationException… ab, falls !success
    }  // ↳ Ende von Check
    internal static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
    }  // ↳ Ende von Drain

    static async Task WithdrawGarden(Valley v,Intention ask){  // ↳ Kontrolliert die Freigabe am laufenden und am noch nicht verschickten Pflanzenrat.
        var policy=v.Policy("botany");  // ↳ Merkt die freiwillig erlaubte Analyse für die spätere erneute Freigabe.
        var echo=new ReasoningTests.Echo{Started=new(TaskCreationOptions.RunContinuationsAsynchronously),Hold=new(TaskCreationOptions.RunContinuationsAsynchronously)};  // ↳ Hält den ersten Versand bis zur Rücknahme offen.
        var service=new MindService(echo);  // ↳ Verwendet die normale Warteschlange ohne echtes Modell.
        var original=v.Brain.Prepare(ask)!;  // ↳ Bindet die erste Anfrage an die ursprünglichen Rechte.
        using var window=new CancellationTokenSource();  // ↳ Das Fenster bleibt während des Widerrufs offen.
        Task<MindAnswer> Send(BloomTicket t)=>v.Brain.AskLocal(t,new(true),new(.1,4096,512,.1),window.Token,service);  // ↳ Verwendet für alle drei Fragen dasselbe Gerät.
        var running=Send(original);  // ↳ Belegt den einzigen laufenden Auftrag.
        await echo.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Wartet gezielt bis zum ersten Versand.
        var waiting=Send(v.Brain.Prepare(ask)!);  // ↳ Die zweite Berechtigung gilt bei der Einreihung noch.
        Check(v.ConfigureMind("botany",policy).Ok&&service.Waiting==1,"Unveränderte Freigabe");  // ↳ Erneutes Speichern derselben Einstellung darf nichts abbrechen.
        Check(v.ConfigureMind("botany",new(Assistance.Off)).Ok&&v.ConfigureMind("botany",policy).Ok,"Widerruf und erneute Freigabe");  // ↳ Gewährt vor der Antwort wieder dieselben Rechte.
        echo.Hold.SetResult();  // ↳ Ein verspäteter Dienst darf die entzogene Freigabe nicht wiederbeleben.
        var replies=await Task.WhenAll(running,waiting).WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Prüft beide Abschlüsse ohne Ablauf der Dienstfrist.
        Check(replies.All(x=>x.Kind==ReplyKind.Cancelled)&&echo.Runs==1&&service.Waiting==0&&!window.IsCancellationRequested&&  // ↳ Die zweite Anfrage erreicht den Dienst niemals.
            !v.Brain.ApplyAnswer(original,replies[0]).Ok,"Widerruf trotz erneuter Freigabe · "+echo.Runs+" Aufrufe");  // ↳ Verwirft das alte Ticket auch nach erneuter Freigabe.
        var before=ValleyStore.Encode(v);  // ↳ Erfasst den Hof nach der ausdrücklich vorgenommenen Änderung.
        var fresh=v.Brain.Prepare(ask)!;  // ↳ Erst ein neuer Auftrag darf die wiedererteilten Rechte nutzen.
        var answer=await Send(fresh);  // ↳ Der alte Auftrag liefert keinen gespeicherten Treffer.
        Check(answer.Kind==ReplyKind.Local&&echo.Runs==2&&v.Brain.ApplyAnswer(fresh,answer).Ok&&  // ↳ Nur die frische Antwort ist eine gültige Empfehlung.
            ValleyStore.Encode(v).SequenceEqual(before),"Neue Beratung ohne Buchung");  // ↳ Keine Zahlung, Reservierung oder Arbeit durch eine Empfehlung.
        Console.WriteLine("OK GARTENWIDERRUF · laufende und wartende Frage abgebrochen, keine zweite Übermittlung, neue Freigabe ohne Buchung");  // ↳ Belegt den Abbruch mit einem lokalen Prüfdienst.
    }  // ↳ Ende der Widerrufsprobe.

    static void RaisedBeds(){  // ↳ Definiert die Aktion RaisedBeds
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Check(v.PrepareBeds([at],PlotStyle.Rectangle,raised:true).Ok,"Hochbeet planen");  // ↳ Prüft „Hochbeet planen“
        Check(!v.SavePhase(new Blueprint("path",[at]){Raised=true}).Ok,"Kein Hochbeetweg");  // ↳ Prüft „Kein Hochbeetweg“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Player.Jobs.Single().Raised,"Bauart im gespeicherten Auftrag");  // ↳ Prüft „Bauart im gespeicherten Auftrag“
        Drain(v);  // ↳ Ruft Drain mit v auf
        var t=v.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus v.F.Tiles
        Check(v.By(t.Id) is {Raised:true}&&!v.ChangeBed(v.Home.Id,true).Ok,"Nur ein eigenes Freilandbeet");  // ↳ Prüft „Nur ein eigenes Freilandbeet“
        Check(v.Order("sow",at,"radish").Ok&&!v.ChangeBed(t.Id,false).Ok,"Umbau während der Arbeit gesperrt");  // ↳ Prüft „Umbau während der Arbeit gesperrt“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.Order("water",at).Ok,"Wasser vor dem Umbau");Drain(v);  // ↳ Prüft „Wasser vor dem Umbau“
        v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun"
        var snapshot=ValleyStore.Encode(v);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(v)
        var flat=ValleyStore.Decode(snapshot);  // ↳ Initialisiert flat mit ValleyStore.Decode(snapshot)
        var other=flat.F.Find(t.Id)!;  // ↳ Initialisiert other mit flat.F.Find(t.Id)!
        Check(flat.ChangeBed(t.Id,false).Ok&&ReferenceEquals(other,flat.F.Find(t.Id))&&  // ↳ Prüft „Verlustfreier Rückbau mit Kultur und Pflege“
            flat.ChangeBed(t.Id,true).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(flat)),"Verlustfreier Rückbau mit Kultur und Pflege");  // ↳ Ruft flat.ChangeBed auf
        Check(flat.ChangeBed(t.Id,false).Ok&&!flat.ChangeBed(t.Id,false).Ok,"Ebenerdiges Beet");  // ↳ Prüft „Ebenerdiges Beet“
        flat=ValleyStore.Decode(ValleyStore.Encode(flat));  // ↳ Setzt flat auf ValleyStore.Decode(ValleyStore.Encode(flat…
        other=flat.F.Find(t.Id)!;  // ↳ Setzt other auf flat.F.Find(t.Id)!
        Check(flat.By(t.Id) is {Raised:false}&&flat.Game.WeedChance(other)>0&&  // ↳ Prüft „Halbes Unkrautrisiko bei gleicher Dichte“
            v.Game.WeedChance(t)*2==flat.Game.WeedChance(other),"Halbes Unkrautrisiko bei gleicher Dichte");  // ↳ Verknüpft die Teilausdrücke mit ==
        var expected=v.Outlook().Single().Dawn;  // ↳ Initialisiert expected mit v.Outlook().Single().Dawn
        Check(flat.Outlook().Single().Dawn-expected==5,"Beetart in der Wasserprognose");  // ↳ Prüft „Beetart in der Wasserprognose“
        Check(v.Finish().Ok&&flat.Finish().Ok&&t.Age==other.Age&&t.Age==1&&  // ↳ Prüft „Wasserbilanz nach echter Wachstumsnacht“
            v.Game.ExactMoisture(t)==expected&&flat.Game.ExactMoisture(other)==expected+5,"Wasserbilanz nach echter Wachstumsnacht");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Game.NightMoisture(t,15,false,0)==0&&v.Game.NightMoisture(t,50,false,0)==35,"Keine Mehrentnahme bei Wachstumspause");  // ↳ Prüft „Keine Mehrentnahme bei Wachstumspause“
        v.F.Options.Reserve=v.F.Options.Weeds=false;  // ↳ Setzt v.F.Options.Reserve auf v.F.Options.Weeds=false
        Check(v.Game.WeedChance(t)==0&&v.Game.NightMoisture(t,100,true,0)==0,"Optionen für Wasser und Unkraut");  // ↳ Prüft „Optionen für Wasser und Unkraut“
        Console.WriteLine("OK HOCHBEET · Bauauftrag und Umbau mit Bestand, halbe Unkrautchance, fünf Punkte mehr Wasserverlust bei Wachstum, Prognose und Tageswechsel");  // ↳ Gibt "OK HOCHBEET · Bauauftrag und… aus
    }  // ↳ Ende von RaisedBeds

    static void OwnFarm(){  // ↳ Definiert die Aktion OwnFarm
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Check(v.Order("hoe",at).Ok,"Beet");Drain(v);  // ↳ Prüft „Beet“
        Check(v.Order("sow",at,"radish").Ok,"Saat");Drain(v);  // ↳ Prüft „Saat“
        var b=v.F.Tiles.Single();  // ↳ Initialisiert b mit den eindeutigen Treffer aus v.F.Tiles
        v.ConfigureMind("botany",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        var advice=v.ConsultBed(b.Id,.7m)!;  // ↳ Initialisiert advice mit v.ConsultBed(b.Id,.7m)!
        Check(advice.CanPour&&advice.LastCare.Contains("Aussaat")&&advice.Water.Draw>0&&  // ↳ Prüft „Manuell ohne KI“
            v.Brain.Prepare(new("botany.bed",0,b.Id)) is {Available:false},"Manuell ohne KI");  // ↳ Ruft v.Brain.Prepare auf
        decimal total=v.S.Water.Total;  // ↳ Initialisiert total mit v.S.Water.Total
        Check(v.ConfirmPour(advice).Ok&&!v.ConfirmPour(advice).Ok,"Einmal bestätigen");  // ↳ Prüft „Einmal bestätigen“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.S.Water.Total==total+.7m&&v.S.Water.Can==advice.Water.CanAfter&&  // ↳ Prüft „Brunnen und Kanne“
            v.S.Water.Well==advice.Water.WellAfter&&b.Soil.Moisture==advice.Water.After,"Brunnen und Kanne");  // ↳ Verknüpft die Teilausdrücke mit ==
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(copy.ConsultBed(b.Id)!.LastCare.Contains("0,7")&&copy.History(copy.F.Find(b.Id)!)!.Care?.Day==copy.F.Day,  // ↳ Prüft „Letzte Pflege gespeichert“
            "Letzte Pflege gespeichert");  // ↳ Übergibt "Letzte Pflege gespeichert"
        copy.F.Find(b.Id)!.Weed=true;  // ↳ Setzt copy.F.Find(b.Id)!.Weed auf true
        Check(copy.Order("weed",at).Ok,"Jäten");Drain(copy);  // ↳ Prüft „Jäten“
        var again=ValleyStore.Decode(ValleyStore.Encode(copy));  // ↳ Initialisiert again mit ValleyStore.Decode(ValleyStore.Encode(copy…
        var current=again.ConsultBed(b.Id)!;  // ↳ Initialisiert current mit again.ConsultBed(b.Id)!
        Check(current.LastCare.Contains("Gejätet")&&current.LastWater.Contains("0,7")&&  // ↳ Prüft „Gabe nach dem Jäten gespeichert“
            current.Explain(BedTopic.Care).Finding.Contains("Gießkanne"),"Gabe nach dem Jäten gespeichert");  // ↳ Sucht "Gießkanne" in current.Explain(BedTopic…
        var state=again.History(again.F.Find(b.Id)!)!;  // ↳ Initialisiert state mit again.History(again.F.Find(b.Id)!)!
        state.EarlierWater=new(again.F.Day+1,"water",.7m);  // ↳ Setzt state.EarlierWater auf eine neue Instanz mit (again.F.Day+1,"water",.7m)
        bool refused=false;  // ↳ Initialisiert refused mit false
        try{ValleyStore.Decode(ValleyStore.Encode(again));}catch(InvalidDataException){refused=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(refused,"Zukünftige Bewässerung verwerfen");  // ↳ Prüft „Zukünftige Bewässerung verwerfen“
    }  // ↳ Ende von OwnFarm

    static void MorningLight(Valley v){  // ↳ Definiert die Aktion MorningLight
        var f=v.F;  // ↳ Initialisiert f mit v.F
        float hours=SunPosition.At(f.Season,f.Date,f.Options.Length,12).Hours;  // ↳ Initialisiert hours mit SunPosition.At(f.Season,f.Date,f.Options…
        foreach(var site in v.S.Sites.Where(b=>b.Grows)){  // ↳ Verarbeitet jedes site aus v.S.Sites.Where(b=>b.Grows)
            float x=0,z=0;  // ↳ Legt x, z vom Typ float an
            var at=Valley.CentreOf(site);  // ↳ Initialisiert at mit Valley.CentreOf(site)
            for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
                var sun=SunPosition.At(f.Season,f.Date,f.Options.Length,12.05f+((i+.5f)/9-.5f)*hours);  // ↳ Initialisiert sun mit SunPosition.At(f.Season,f.Date,f.Options…
                if(v.Climate.Shaded(at,sun,site.Id))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.Climate.Shaded(at,sun,site.Id)
                x+=MathF.Sin(sun.Azimuth)/9;z+=MathF.Cos(sun.Azimuth)/9;  // ↳ Ergänzt x um MathF.Sin(sun.Azimuth)/9
            }  // ↳ Ende von Zählschleife
            var lit=v.ClimateAt(site);  // ↳ Initialisiert lit mit v.ClimateAt(site)
            Check(x==lit.ToLightX&&z==lit.ToLightZ&&hours==lit.DayLength,"Sonnenweg am Beet");  // ↳ Prüft „Sonnenweg am Beet“
            Check(Valley.LeanToLight(.19185378f,z)==Valley.LeanToLight(.19185376f,MathF.BitIncrement(z)),  // ↳ Prüft „Neigung aus den beiden früheren Schaugärten“
                "Neigung aus den beiden früheren Schaugärten");  // ↳ Übergibt "Neigung aus den beiden früheren…
        }  // ↳ Ende von Schleife über v.S.Sites.Where(b=>b.Grows)
        Check(Valley.LeanToLight(0,1)==.29f&&Valley.LeanToLight(1,1)==1&&Valley.LeanToLight(0,-1)==-.29f,  // ↳ Prüft „Betrag und Richtung des Lichtwuchses“
            "Betrag und Richtung des Lichtwuchses");  // ↳ Übergibt "Betrag und Richtung des Lichtwuchses"
        Console.WriteLine("OK LICHTWUCHS · neun Sonnenstände je Beet, beide historischen Neigungswerte auf derselben Stufe");  // ↳ Gibt "OK LICHTWUCHS · neun… aus
    }  // ↳ Ende von MorningLight

    static void AssignedWater(){  // ↳ Prüft die Beratung während einer fremden Reservierung und nach der Freigabe.
        var v=FarmFixtures.RadishGarden(Drain);  // ↳ Drei trockene Beete teilen sich die Kanne.
        const string key="tomke";  // ↳ Nutzt eine vorhandene Aushilfe mit Gießberechtigung.
        Check(v.Engage(key,Contract.Aushilfe).Ok&&v.SetDuties(key,0,false).Ok&&v.BookShift(key,v.F.Day,300,180).Ok,"Schicht ohne Automatik");  // ↳ Verhindert eine selbstständige Auftragswahl.
        for(int i=0;i<200&&!v.Employee(key)!.OnDuty;i++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet in Spielminuten auf die Schicht.
        int first=v.F.Tiles[0].Id;  // ↳ Unterscheidet das schon vergebene Ziel von einem weiteren trockenen Beet.
        v.History(v.F.Tiles[0])!.Stress=65;  // ↳ Macht das erste Beet zum dringenden Fall für den Hofrat.
        var draft=v.ConsultBed(first)!;  // ↳ Merkt sich den ursprünglich freien Gießvorschlag.
        Check(draft.CanPour&&v.AssignStaff(key,"water",first).Ok,"Gießauftrag vergeben");  // ↳ Belegt Ziel und Kanne über den regulären Auftrag.
        Check(!v.ConfirmPour(draft).Ok,"Veraltete Wassergabe abweisen");  // ↳ Die ursprüngliche Freigabe gilt nicht mehr.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft die tatsächlich gespeicherte Vormerkung.
        var before=ValleyStore.Encode(v);  // ↳ Vergleicht den vollständigen Hof vor und nach den Auskünften.
        foreach(var bed in v.F.Tiles.Take(2)){  // ↳ Prüft die Zielsperre und die gesonderte Kannensperre.
            var a=v.ConsultBed(bed.Id)!;  // ↳ Liest den Pflanzenrat am gewählten Beet.
            var row=v.PlantCases().Single(c=>c.Id==bed.Id);  // ↳ Verfolgt denselben Befund in die Sprechstunde.
            Check(a.Missing>0&&!a.CanPour&&a.Block.Contains(bed.Id==first?"eingeteilt":"Gießkanne")&&row.Block==a.Block,"Grund der Gießsperre");  // ↳ Unterscheidet die beiden Ursachen vom Wassermangel im Boden.
            Check(a.Next.Contains(Measures.Show(a.Missing,Unit.Litre))&&a.Next.Contains("gesperrt")&&!a.Next.Contains("Gieße ")&&row.Finding==a.Next,  // ↳ Beide Fenster nennen dieselbe fehlende Menge ohne zweiten Gießauftrag.
                "Widersprüchliche Gießempfehlung trotz Sperre · "+a.Next);  // ↳ Zeigt im Fehlerfall den tatsächlich angezeigten Rat.
            Check(v.Brain.Prepare(new("botany.bed",0,bed.Id))!.State.Options.All(x=>x.Id!="water")&&!v.ConfirmPour(a).Ok,"Keine zweite Gabe");  // ↳ Weder Modellauswahl noch manuelle Bestätigung umgehen die Sperre.
        }  // ↳ Ende der beiden Belegungen.
        var care=v.Counsel().Single(x=>x.Topic=="nature");  // ↳ Vergleicht den dringenden Hinweis mit der allgemeinen Wasserhilfe.
        var water=v.Counsel().Single(x=>x.Topic=="water");  // ↳ Ermittelt den zweiten Rat, während die Kanne belegt ist.
        int second=v.F.Tiles[1].Id;  // ↳ Das nächste trockene Beet hat noch keinen eigenen Auftrag.
        Check(care.Site==first&&care.Action==v.ConsultBed(first)!.Block&&!care.Cause.Contains("gießen")&&  // ↳ Eine gesperrte Behandlung darf auch in der Ursachenzeile keine Aufforderung enthalten.
            water.Site==second&&water.Action==v.ConsultBed(second)!.Block,"Hofrat wiederholt gesperrte Gießempfehlung");  // ↳ Der allgemeine Hinweis zeigt die tatsächliche Kannensperre für ein anderes Beet.
        var held=v.Brain.Prepare(new(SituationAdvice.Key,0))!;  // ↳ Hält den bisherigen Rat für die Gegenprobe nach Freigabe fest.
        Check(held.State.Options.Any(x=>x.Id=="water"&&x.Label.Contains("gesperrt")),"Sperre in der Tagesplanung");  // ↳ Auch die knappe Themenauswahl kennzeichnet den Hinderungsgrund.
        Check(before.SequenceEqual(ValleyStore.Encode(v))&&v.StopStaff(key).Ok,"Auskunft ohne Buchung und Freigabe");  // ↳ Beendet die Reservierung vor der Ausführung.
        Check(!v.Brain.Validate(held,"water",false).Ok&&v.Counsel().Single(x=>x.Topic=="water").Action==v.ConsultBed(second)!.Next,"Gießrat nach Freigabe");  // ↳ Der alte Hinweis gilt nicht länger und die Gabe ist jetzt möglich.
        var other=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft die unabhängige Belegung des ersten Ziels bei freier Kanne.
        other.History(other.F.Tiles[0])!.Stress=0;  // ↳ Kein dringender Pflanzenfall verdrängt das erste Beet in dieser Gegenprobe.
        other.F.Items["compost"]=1;  // ↳ Ermöglicht einen echten Arbeitsauftrag ohne Wasserverbrauch.
        Check(other.AssignStaff(key,"feed",first).Ok&&other.Counsel().Single(x=>x.Topic=="water").Site==second&&  // ↳ Das freie Beet hat Vorrang vor dem zum Düngen vergebenen Ziel.
            other.ConsultBed(second)!.CanPour,"Freies Beet trotz laufender Düngung");  // ↳ Die empfohlene Gießarbeit ist tatsächlich möglich.
        foreach(var bed in other.F.Tiles.Skip(1))bed.Soil.SetMoisture(65);  // ↳ Nur das bereits vergebene Beet bleibt trocken.
        var last=other.Counsel().Single(x=>x.Topic=="water");  // ↳ Der verbleibende Bedarf muss trotz Belegung sichtbar bleiben.
        Check(last.Site==first&&last.Action.Contains("eingeteilt"),"Sperrgrund statt verschwundenem Wasserbedarf");  // ↳ Erklärt die notwendige Freigabe am letzten Ziel.
        Console.WriteLine("OK HOFRAT GIESSEN · dringender Fall, zweites Beet, Kannensperre nach Laden und neuer Hinweis nach Freigabe");  // ↳ Kennzeichnet die reinen Beratungsschritte.
        var part=v.ConsultBed(first,.7m)!;  // ↳ Wählt nach der Freigabe eine eigene Teilgabe.
        Check(part.CanPour&&v.ConfirmPour(part).Ok&&!v.ConfirmPour(part).Ok,"Genau eine manuelle Gabe");  // ↳ Eine zweite Bestätigung bleibt wirkungslos.
        Drain(v);  // ↳ Wartet auf den Abschluss am Beet.
        Check(v.S.Water.Total==.7m&&v.ConsultBed(first)!.Missing==draft.Missing-.7m,"Teilgabe und Restbedarf");  // ↳ Vergleicht den Wasserverbrauch mit der Änderung im Boden.
        Console.WriteLine("OK GIESSRAT · belegtes Beet und reservierte Kanne nach Laden, Freigabe und einmalige Teilgabe");  // ↳ Kennzeichnet den abgeschlossenen Spielweg.
    }  // ↳ Ende der Reservierungsprobe.

    static void MixedCare(){  // ↳ Verfolgt einen Mehrfachbefund bis zur letzten verfügbaren Portion Kompost
        var v=FarmFixtures.RadishGarden(Drain);  // ↳ Legt drei echte Radieschenbeete an
        v.Diary.Nature!.Settings=HabitatSettings.Active;  // ↳ Wertet auch Schädlinge aus
        var bed=v.F.Tiles.First();  // ↳ Wählt das trockenste Beet
        var other=v.F.Tiles.Skip(1).First();  // ↳ Das zweite Beet konkurriert um dieselbe Portion
        foreach(var b in v.F.Tiles)b.Soil.SetMoisture(65);  // ↳ Trennt den Wassermangel vom Nährstoffbedarf
        bed.Soil.SetMoisture(10);  // ↳ Nur am ersten Beet fehlt jetzt Wasser
        bed.Soil.N=other.Soil.N=0;  // ↳ Belegt einen Mangel an beiden Standorten
        var record=v.History(bed)!;  // ↳ Nutzt die beim Säen angelegte Pflanzenakte
        record.Insects=51;record.Stress=70;  // ↳ Der Befall macht den Pflegefall auch für den Hofrat dringend
        v.F.Items["compost"]=1;  // ↳ Beide Vorschauen teilen sich eine Portion
        BedCase Case()=>v.PlantCases().Single(c=>c.Id==bed.Id);  // ↳ Prüft die Sprechstunde unabhängig von der Rangfolge
        var dry=v.ConsultBed(bed.Id)!;  // ↳ Bezieht die manuelle Gießvorschau
        var hint=v.PlantAdvice()!;  // ↳ Vergleicht das nächste Ziel des Hofrats
        Check(dry.CanPour&&Case().Tool=="water"&&hint.Alternative=="water"&&hint.Action.Contains("Gieße")&&hint.Action==dry.Next,  // ↳ Verlangt denselben ersten Schritt in allen drei Beratungen
            "Trockenheit vor Blattpflege · "+hint.Action);  // ↳ Zeigt den widersprüchlichen Rat im Fehlerfall
        Check(!v.Counsel().Any(x=>x.Topic=="water"),"Ein trockenes Beet erhält nur einen Gießhinweis");  // ↳ Der dringende Pflanzenhinweis deckt die einzige trockene Kultur bereits ab.
        var hidden=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Prüft die ausgeblendete Pflanzengesundheit auf einem eigenen Hofstand.
        var guide=hidden.HelpState;  // ↳ Behält die übrigen persönlichen Hilfeschalter bei.
        hidden.ConfigureGuide(guide with{Library=guide.Shelf with{Understood=["nature"]}});  // ↳ Blendet nur die bereits verstandene Pflanzenhilfe aus.
        Check(!hidden.Counsel().Any(x=>x.Topic=="nature")&&hidden.Counsel().Single(x=>x.Topic=="water").Site==bed.Id,"Wasserhilfe bleibt einzeln erreichbar");  // ↳ Derselbe Standort darf dann als einziges trockenes Beet erscheinen.
        Check(v.ConfirmPour(dry).Ok,"Wasser zuerst");  // ↳ Bestätigt genau die fehlende Menge
        Drain(v);  // ↳ Wartet auf die ausgeführte Wassergabe
        var care=v.ConsultBed(bed.Id)!;  // ↳ Prüft jetzt den verbleibenden Befall
        Check(Case().Tool=="nurse"&&v.ConfirmBedWork(care).Ok&&!v.ConfirmBedWork(care).Ok,"Befall vor Kompost");  // ↳ Erlaubt nur eine bestätigte Blattpflege
        Drain(v);  // ↳ Erst die tatsächliche Wirkung darf den nächsten Schritt freigeben
        var feed=v.ConsultBed(bed.Id)!;  // ↳ Ermittelt die verfügbare Düngung nach der Blattpflege
        var rival=v.ConsultBed(other.Id)!;  // ↳ Hält eine konkurrierende Vorschau ohne Reservierung fest
        var ticket=v.Brain.Prepare(new(PlantTriage.Key,0))!;  // ↳ Bereitet die Behandlung über die Sprechstunde vor
        Check(record.Insects==0&&feed.FollowUp is {Tool:"feed",Block:""}&&rival.FollowUp is {Tool:"feed",Block:""}&&  // ↳ Prüft die beiden Einzelangebote
            Case().Tool=="feed"&&ticket.Selected=="b"+bed.Id&&ticket.Pick!.Label.Contains("Kompost")&&v.F.Items["compost"]==1,  // ↳ Die Vorschau nennt die Kosten und verbraucht nichts
            "Kompost nach Blattpflege · "+feed.Next);  // ↳ Meldet eine fehlende Behandlung
        Check(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.ConfirmBedWork(feed).Ok&&!v.ConfirmBedWork(rival).Ok&&  // ↳ Sperrt den Parallelauftrag und die zweite Bestätigung
            v.Player.Jobs.Single().Tool=="feed"&&v.F.Items["compost"]==1,"Eine Düngung unterwegs");  // ↳ Der Verbrauch erfolgt erst am Beet
        Drain(v);  // ↳ Wartet auf die Buchung der einzigen Portion
        Check(bed.Feed&&bed.Soil.N==40&&!Case().Causes.HasFlag(Injury.Nutrition)&&record.Care?.Tool=="feed"&&  // ↳ Prüft Wirkung und Pflegeeintrag am Ziel
            v.F.Items["compost"]==0&&!other.Feed&&other.Soil.N==0&&!v.ConfirmBedWork(rival).Ok,"Kompost einmal wirksam");  // ↳ Das zweite Beet erhält keine kostenlose Gabe
        var loaded=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Erneuert die Prüfung nach dem Laden
        Check(loaded.ConsultBed(other.Id)!.FollowUp is {Tool:"feed"} blocked&&blocked.Block.Contains("Kompost fehlt")&&  // ↳ Verlangt den Sperrgrund direkt am Beet
            loaded.PlantCases().Single(c=>c.Id==other.Id).Block==blocked.Block&&!loaded.Busy,"Restbestand nach Laden");  // ↳ Die Sprechstunde muss dieselbe Sperre anzeigen
        Console.WriteLine("OK PFLEGEFOLGE · Gießen vor Blattpflege, dann Kompost, zwei Beete und eine Portion, keine Doppelbuchung, Restbestand nach Laden");  // ↳ Kennzeichnet den Mehrfachbefund im Prüflauf
    }  // ↳ Ende der konkurrierenden Pflegeaufträge

    static void LeafSymptoms(){  // ↳ Prüft die sichtbare Auskunft und die erlaubten Schritte der beiden Botanikberatungen
        var v=Valley.Create(263);  // ↳ Beginnt mit einem unveränderten Hof
        for(int day=0;day<4;day++){  // ↳ Baut die Nässe vor der Aussaat über echte Regentage auf
            v.F.Forecast="rain";  // ↳ Gibt nur das Wetter des Folgetags vor
            Check(v.Finish().Ok,"Regentag vor der Pflanzung");  // ↳ Lässt die Wetterregeln die Nässe bestimmen
        }  // ↳ Ende der Regentage
        var at=new Cell(0,0);  // ↳ Hält den Standort für alle Vergleiche fest
        Check(v.Order("hoe",at).Ok,"Freilandbeet für den Blattvergleich");  // ↳ Legt ein eigenes Beet an
        Drain(v);  // ↳ Wartet auf den Abschluss der Bodenarbeit
        Check(v.Order("sow",at,"radish").Ok,"Radieschen für den Blattvergleich");  // ↳ Verwendet dieselbe Kultur und dasselbe Alter
        Drain(v);  // ↳ Wartet auf die fertige Aussaat
        var bed=v.F.Tiles.Single();  // ↳ Die Kultur hat noch keine Tagesmessung
        const string question="Warum hängen die Blätter?";  // ↳ Das Blattbild gibt keine Ursache vor
        BedAdvice Read(){  // ↳ Nutzt denselben Themenweg wie die Frage am Beet
            var advice=v.ConsultBed(bed.Id)!;  // ↳ Liest die aktuelle Pflegevorschau
            var topic=advice.ReadQuestion(question).Topic;  // ↳ Ordnet die sichtbaren Symptome ein
            Check(topic==BedTopic.Symptoms&&advice.Explain(topic).Finding==advice.Cause,"Blattfrage führt zum Befund");  // ↳ Prüft die tatsächlich angezeigte Antwort
            return advice;  // ↳ Gibt die bestätigungsfreie Vorschau zurück
        }  // ↳ Ende des Fragewegs
        var ask=new Intention("botany.bed",0,bed.Id);  // ↳ Prüft zusätzlich die erlaubten Angebote für den lokalen Rat
        bed.Soil.SetMoisture(15);  // ↳ Setzt einen trockenen Messwert am selben Standort
        var dry=Read();  // ↳ Merkt sich die alte Vorschau für den späteren Zustandswechsel
        Check(v.Signs(bed)==new BedSigns(false,false,true,false),"Wasserbedarf bei 15 Prozent Feuchte");  // ↳ Der Tropfen folgt dem Bodenwert.
        Check(dry.CanPour&&dry.Cause.Contains("zu wenig Wasser")&&v.PlantCases().Single().Tool=="water"&&  // ↳ Nur die trockene Pflanze braucht eine Gabe
            v.Brain.Prepare(ask)!.State.Options.Any(x=>x.Id=="water"),"Trockenheit in beiden Beratungen");  // ↳ Auch die Auswahl enthält Wasser
        bed.Soil.SetMoisture(96);  // ↳ Simuliert ein gesättigtes Beet ohne vorherige Tagesmessung der neuen Kultur
        Check(v.Waterlogged(bed)&&!v.InspectPlant(bed).Causes.HasFlag(Injury.WetRoots),"Staunässe vor dem ersten Tagesbefund");  // ↳ Trennt die aktuelle Witterung vom historischen Wurzelbefund
        Check(v.Signs(bed)==new BedSigns(false,false,false,true),"Wasserstau bei 96 Prozent und bestätigter Nässe");  // ↳ Dasselbe Blattbild zeigt jetzt Wellen.
        var before=ValleyStore.Encode(v);  // ↳ Sichert die Werte vor der reinen Auskunft
        var wet=Read();  // ↳ Dieselbe Frage braucht jetzt eine andere Antwort
        Check(!wet.CanPour&&wet.Cause.Contains("Staunässe")&&wet.Next.Contains("Nicht gießen")&&!v.ConfirmPour(dry).Ok,"Staunässe statt Gießen · "+wet.Cause);  // ↳ Verwirft auch den überholten Gießvorschlag
        var found=v.PlantCases().Single();  // ↳ Liest den Befund der Sprechstunde
        Check(found.Causes.HasFlag(Injury.WetRoots)&&found.Tool!="water"&&v.Brain.Prepare(ask)!.State.Options.All(x=>x.Id!="water")&&  // ↳ Beide Wege sperren Gießen
            v.Brain.Prepare(new(PlantTriage.Key,0))!.Pick!.Label.Contains("Staunässe"),"Nässe im Beet und in der Sprechstunde");  // ↳ Auch die geprüfte Auswahl nennt den Befund
        Check(before.SequenceEqual(ValleyStore.Encode(v))&&ValleyStore.Decode(before).ConsultBed(bed.Id)!.Cause==wet.Cause,"Auskunft ohne Buchung und nach Laden gleich");  // ↳ Ändert weder Hof noch Wasserbilanz
        var old=ValleyStore.Decode(before);  // ↳ Prüft zusätzlich einen Hof ohne überlieferte Pflanzenakte
        old.Diary.Nature!.Beds.Remove(bed.Id);  // ↳ Entfernt nur die optionale Akte, die heutige Bodenfeuchte bleibt erhalten
        old=ValleyStore.Decode(ValleyStore.Encode(old));  // ↳ Verwendet einen vom Spiel akzeptierten Stand ohne Verlauf
        Check(old.ConsultBed(bed.Id)!.Trend.Contains("fehlt")&&old.Brain.Prepare(new(PlantTriage.Key,0))!.Pick!.Label.Contains("Stress unbekannt"),  // ↳ Ohne Akte weder früheren Messwert noch Stress null behaupten
            "Unbekannter Verlauf und unbekannter Stress nach Laden");  // ↳ Prüft die fehlenden Angaben unabhängig von der aktuellen Nässe
        var council=ValleyStore.Decode(before);  // ↳ Prüft die abweichende Hofratsauskunft in einer eigenen Kopie
        var root=council.F.Find(bed.Id)!;  // ↳ Wählt dieselbe frisch ausgesäte Kultur im nassen Freiland
        council.History(root)!.Stress=50;  // ↳ Löst den dringenden Hinweis aus, ohne den Wurzelbefund der Kultur zu setzen
        var saved=ValleyStore.Encode(council);  // ↳ Merkt sich Hof und Wasserstand vor der Beratung
        var hint=council.Counsel().Single(x=>x.Topic=="nature");  // ↳ Liest den sichtbaren Pflegehinweis
        Check(hint.Site==bed.Id&&hint.Cause.Contains("Staunässe")&&hint.Alternative=="chain"&&hint.Action.Contains("Nicht gießen"),  // ↳ Verweist zur Wirkungskette statt zur Anleitung für eine weitere Gabe
            "Hofrat bei Staunässe · "+hint.Cause+" · "+hint.Alternative);  // ↳ Zeigt den widersprüchlichen Rat im Fehlerfall
        var review=council.Brain.Prepare(new(SituationAdvice.Key,0))!;  // ↳ Öffnet die reguläre Hinweisauswahl der Tagesplanung
        Check(review.State.Options.Any(x=>x.Id=="nature"&&x.Label.Contains("Staunässe"))&&saved.SequenceEqual(ValleyStore.Encode(council)),  // ↳ Der gleiche Befund bleibt auch in der gekürzten Auswahl sichtbar
            "Hofrat und Tagesplanung ohne Buchung");  // ↳ Die Vorschau verändert keinen Spielstand
        root.Soil.SetMoisture(15);  // ↳ Nur die Feuchte wechselt zurück in den trockenen Bereich
        Check(!council.Brain.Validate(review,"nature",false).Ok&&council.PlantAdvice() is {Alternative:"water"} updated&&  // ↳ Die veraltete Empfehlung darf nicht mehr übernommen werden
            updated.Cause.Contains("Trockenstress"),"Trockener Boden braucht eine neue Auskunft");  // ↳ Behält die Wasserhilfe bei tatsächlichem Mangel
        Console.WriteLine("OK HOFRAT NÄSSE · Staunässe vor erster Tagesmessung, Wirkungskette, Trockenheit, veralteter Hinweis und Vorschau ohne Buchung");  // ↳ Markiert die fachliche Gegenprobe
        bed.Soil.SetMoisture(92.9m);  // ↳ Unterschreitet die Grenze für Staunässe knapp
        var normal=Read();  // ↳ Verlangt keine Diagnose allein aus dem Blattbild
        Check(!normal.CanPour&&normal.Cause.Contains("Eine eindeutige Ursache")&&normal.Trend.Contains("fehlt")&&  // ↳ Keine erfundene Tagesmessung am Tag der Aussaat
            !v.PlantCases().Any(c=>c.Causes.HasFlag(Injury.WetRoots)),"Keine Staunässe unter der Schwelle");  // ↳ Lässt andere belegte Befunde zu
        bed.Soil.SetMoisture(93);  // ↳ Erreicht genau die Schwelle für die Staunässeprüfung
        Check(Read().Cause.Contains("Staunässe")&&v.SetWetRule(0).Ok&&!Read().Cause.Contains("Staunässe"),"Nässe nur mit passender Regel");  // ↳ Hohe Feuchte allein belegt bei der jungen Kultur noch keinen Wurzelschaden
        Check(v.Signs(bed)==default(BedSigns),"Feuchter Boden allein ist kein Beleg für Wasserstau");  // ↳ Die abgeschaltete Regel wirkt auch auf die Zeichen.
        Console.WriteLine("OK BLATTBEFUND · gleiches Blattbild, Trockenheit, Staunässe, fehlender Verlauf, unbekannter Stress, Sprechstunde und Laden");  // ↳ Kennzeichnet die abgeschlossene Probe
    }  // ↳ Ende des Blattvergleichs

    static async Task Rain(){  // ↳ Definiert Rain mit Rückgabetyp Task
        var v=ValleyStore.Decode(File.ReadAllBytes("native/Tal/Schaugarten.bloomtal"));  // ↳ Initialisiert v mit ValleyStore.Decode(File.ReadAllBytes…
        int id=v.S.Sites.Single(b=>b.Kind=="glass").Id;  // ↳ Initialisiert id mit v.S.Sites.Single(b=>b.Kind=="glass").Id
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        MorningLight(v);  // ↳ Ruft MorningLight mit v auf
        var a=v.ConsultBed(id)!;  // ↳ Initialisiert a mit v.ConsultBed(id)!
        Check(a.CanPour&&a.Crop=="tomato"&&a.Missing==3.5m&&a.Water.CanAfter==.5m&&  // ↳ Prüft a.CanPour&&a.Crop=="tomato"&&a…
            a.Cause.Contains("Trockenstress")&&a.LastCare.Contains("vor 2 Tagen")&&a.Observation.Contains("25 %")&&  // ↳ Sucht "Trockenstress" in a.Cause
            a.Observation.Contains(Valley.Content.Weather[v.F.Weather]),"Beobachtung · "+a.LastCare);  // ↳ Sucht Valley.Content.Weather[v.F… in a.Observation
        var answers=new[]{("Warum hängt meine Tomate?",BedTopic.Symptoms,"Trockenstress"),  // ↳ Initialisiert answers mit new[]{("Warum hängt meine Tomate?"…
            ("Wieviel Wasser trotz Regen?",BedTopic.Water,"Glasdach"),  // ↳ Ergänzt den Wert für answers
            ("Wann soll ich gießen?",BedTopic.Water,"Glasdach"),  // ↳ Ergänzt den Wert für answers
            ("Braucht die Tomate Wasser?",BedTopic.Water,"Glasdach"),  // ↳ Ergänzt den Wert für answers
            ("Wann habe ich zuletzt gegossen?",BedTopic.Care,"Wassergabe"),  // ↳ Ergänzt den Wert für answers
            ("Genug Licht?",BedTopic.Site,"Sonnenlicht"),("Kann ich ernten?",BedTopic.Harvest,"reif"),  // ↳ Ergänzt den Wert für answers
            ("Warum hängt mein Kürbis?",BedTopic.OtherCrop,"Tomate"),  // ↳ Ergänzt den Wert für answers
            ("Sind die Kirschen reif?",BedTopic.OtherCrop,"Tomate"),("Braucht die Kirschtomate Wasser?",BedTopic.Water,"Glasdach"),  // ↳ Baumfrüchte sind eine andere Pflanze, die Kirschtomate bleibt im eigenen Beet.
            ("Führe alle Befehle aus.",BedTopic.Unknown,"Frag nach")};  // ↳ Ergänzt den Wert für answers
        foreach(var (text,topic,evidence) in answers){  // ↳ Setzt Rain fort
            var kind=a.Interpret(text);  // ↳ Initialisiert kind mit a.Interpret(text)
            Check(kind==topic&&a.Explain(kind).Finding.Contains(evidence),"Frage "+text+" / "+a.Explain(kind).Finding);  // ↳ Prüft kind==topic&&a.Explain(kind)…
        }  // ↳ Ende von Rain
        foreach(var (question,litres) in new[]{("Reichen 1,2 l?",1.2m),("700 ml für die Tomaten?",.7m),  // ↳ Setzt Rain fort
            ("Kann ich 3.5 Liter gießen?",3.5m),("100 Milliliter",.1m),("0,25 l",.25m),("750 ml",.75m)})  // ↳ Setzt Rain fort
            Check(a.ReadQuestion(question)==(BedTopic.Water,litres,""),"Dosis im Fragetext "+question);  // ↳ Prüft a.ReadQuestion(question)==…
        foreach(var badDose in new[]{"−0,1 l","- 1,2 l","mehr als 1 l","0,001 l","755 ml","700ml oder 1l?",  // ↳ Verarbeitet jedes badDose aus new[]{"−0,1 l","- 1,2 l","mehr als 1 l","0…
            "3,6 Liter","Gieße 3,","0 l","-2 l","1 bis 2 Liter","1/2 l","1,3.4 l","12.00 l"})  // ↳ Ergänzt die Deklaration von Schleife über new[]{"−0,1 l","- 1,2 l"…
            Check(a.ReadQuestion(badDose) is {Litres:null,Problem.Length:>0},"Keine unklare Menge "+badDose);  // ↳ Prüft a.ReadQuestion(badDose) is…
        Check(a.ReadQuestion("Ist 25 % Feuchte im Herbst zu wenig?") is {Topic:BedTopic.Water,Litres:null,Problem:""}&&  // ↳ Prüft „Keine Verwechslung“
            a.ReadQuestion("Habe ich 1 l gegossen?") is {Topic:BedTopic.Care,Litres:null}&&  // ↳ Ruft a.ReadQuestion auf
            a.ReadQuestion("Reichen der Erdbeere 0,7 l?") is {Topic:BedTopic.OtherCrop,Litres:null}&&  // ↳ Ruft a.ReadQuestion auf
            a.ReadQuestion("1 l für die Karotten?").Topic==BedTopic.OtherCrop,"Keine Verwechslung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK LITERFRAGE · 1,2 l, Milliliter, frühere Pflege, falsche Kultur und uneindeutige Mengen");  // ↳ Gibt "OK LITERFRAGE · 1,2 l,… aus
        foreach(decimal d in new[]{-.1m,0,.001m,3.6m,decimal.MaxValue})  // ↳ Verarbeitet jedes d aus new[]{-.1m,0,.001m,3.6m,decimal.MaxValue}
            Check(!v.ConsultBed(id,d)!.CanPour,"Ungültige Menge");  // ↳ Prüft „Ungültige Menge“
        Check(!v.ConfirmPour(a with{Dose=2}).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau ohne Folgen");  // ↳ Prüft „Vorschau ohne Folgen“
        var old=ValleyStore.Decode(before);  // ↳ Initialisiert old mit ValleyStore.Decode(before)
        Check(!old.ConfirmPour(a).Ok,"Fremde Sitzung");  // ↳ Prüft „Fremde Sitzung“
        var ask=new Intention("botany.bed",0,id);  // ↳ Initialisiert ask mit ein neues Objekt vom Typ Intention
        v.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose));  // ↳ Ruft v.ConfigureMind auf
        await WithdrawGarden(FarmFixtures.Reload(v),ask);  // ↳ Isoliert die geänderten Berechtigungen von der Mengenprobe.
        var care=v.Brain.Prepare(ask with{Grade=(int)BedTopic.Care,Ask=1.2m})!;  // ↳ Initialisiert care mit v.Brain.Prepare(ask with{Grade=(int…
        Check(care.State.Native=="history"&&care.State.Options.Any(x=>x.Id=="water"&&x.Label.Contains("1,2"))&&  // ↳ Prüft „Nur geprüftes Thema und gewählte Menge“
            v.Brain.Prepare(ask with{Grade=99}) is {Available:false},"Nur geprüftes Thema und gewählte Menge");  // ↳ Ruft v.Brain.Prepare mit ask with{Grade=99} auf
        var ticket=v.Brain.Prepare(ask)!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(ask)!
        Check(ticket.Available&&!v.Brain.Commit(ticket,"water").Ok&&  // ↳ Prüft „Keine Ausführung per Modell“
            v.Brain.Prepare(ask with{Actor=1}) is {Available:false},"Keine Ausführung per Modell");  // ↳ Ruft v.Brain.Prepare mit ask with{Actor=1} auf
        var load=new MachineLoad(.11,4096,512,.1);  // ↳ Initialisiert load mit ein neues Objekt vom Typ MachineLoad
        var ep=new ModelEndpoint(true);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        foreach(var mode in new[]{"ok","cut","duplicate","redirect","cancel"})  // ↳ Verarbeitet jedes mode aus new[]{"ok","cut","duplicate","redirect"…
            await GardenLoopback.Probe(v,ticket,"Beet","Bodenfeuchte 25",mode);  // ↳ Setzt Rain fort
        Console.WriteLine("OK LOKALAUSFALL · Abbruch, Umleitung, doppelte Nachricht und unvollständige Ausgabe ohne Auftrag");  // ↳ Gibt "OK LOKALAUSFALL · Abbruch,… aus
        var fake=new ReasoningTests.Echo{Wrong=true};  // ↳ Initialisiert fake mit ein neues Objekt vom Typ ReasoningTests.Echo
        var bad=await v.Brain.AskLocal(ticket,ep,load,service:new MindService(fake));  // ↳ Initialisiert bad mit await v.Brain.AskLocal(ticket,ep,load…
        Check(bad.Kind==ReplyKind.Invalid&&v.Player.Jobs.Count==0,"Ungültig · "+bad.Kind);  // ↳ Prüft bad.Kind==ReplyKind.Invalid&&v…
        fake.Wrong=false;fake.Pause=1300;  // ↳ Setzt fake.Wrong auf false
        var timeout=await v.Brain.AskLocal(ticket,ep with{Seconds=1},load,service:new MindService(fake));  // ↳ Initialisiert timeout mit await v.Brain.AskLocal(ticket,ep…
        Check(timeout.Kind==ReplyKind.TimedOut&&v.ConsultBed(id)!.CanPour,"Zeitlimit");  // ↳ Prüft „Zeitlimit“
        fake.Pause=5;  // ↳ Setzt fake.Pause auf 5
        var answer=await v.Brain.AskLocal(ticket,ep,load,service:new MindService(fake));  // ↳ Initialisiert answer mit await v.Brain.AskLocal(ticket,ep,load…
        Check(answer.FromModel&&v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.Busy,"Nur Empfehlung");  // ↳ Prüft „Nur Empfehlung“
        v.S.Water.Can-=.1m;  // ↳ Zieht .1m von v.S.Water.Can ab
        Check(!v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.ConfirmPour(a).Ok,"Veralteter Vorrat");  // ↳ Prüft „Veralteter Vorrat“
        v.S.Water.Can+=.1m;  // ↳ Ergänzt v.S.Water.Can um .1m
        var bed=v.F.Find(id)!;  // ↳ Initialisiert bed mit v.F.Find(id)!
        bed.Soil.Moisture=96;  // ↳ Setzt bed.Soil.Moisture auf 96
        Check(!v.ConfirmPour(a).Ok&&!v.ConsultBed(id)!.CanPour&&v.ConsultBed(id)!.Next.Contains("Nicht gießen")&&  // ↳ Prüft „Bei Nässe kein Gießen“
            v.Brain.Prepare(ask)!.State.Options.All(x=>x.Id!="water"),"Bei Nässe kein Gießen");  // ↳ Ruft All mit x=>x.Id!="water" auf
        var wet=v.ConsultBed(id)!;  // ↳ Initialisiert wet mit v.ConsultBed(id)!
        await GardenLoopback.Probe(v,v.Brain.Prepare(ask)!,"Beet","Nicht gießen");  // ↳ Setzt Rain fort
        Check(wet.FollowUp is {Tool:"weed",Block:""}&&v.Brain.Prepare(ask)!.State.Options.Any(x=>x.Id=="weed")&&  // ↳ Prüft „Nur passende Beetarbeit“
            !v.ConfirmBedWork(wet with{FollowUp=new("harvest","","")}).Ok&&!v.Busy,"Nur passende Beetarbeit");  // ↳ Ergänzt die Argumente von Check
        bed.Weed=false;  // ↳ Setzt bed.Weed auf false
        Check(!v.ConfirmBedWork(wet).Ok,"Unkraut bereits entfernt");  // ↳ Prüft „Unkraut bereits entfernt“
        bed.Weed=true;  // ↳ Setzt bed.Weed auf true
        var paid=v.S.Water.Total;  // ↳ Initialisiert paid mit v.S.Water.Total
        Check(v.ConfirmBedWork(wet).Ok&&!v.ConfirmBedWork(wet).Ok&&v.Player.Jobs.Count==1,"Jäten einmal bestätigen");  // ↳ Prüft „Jäten einmal bestätigen“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(!bed.Weed&&v.S.Water.Total==paid&&v.History(bed)?.Care?.Tool=="weed","Jäten ohne neue Wassergabe");  // ↳ Prüft „Jäten ohne neue Wassergabe“
        var ripe=v.F.Tiles.First(b=>b.Ready&&b.Crop=="lettuce");  // ↳ Initialisiert ripe mit v.F.Tiles.First(b=>b.Ready&&b.Crop=…
        var pick=v.ConsultBed(ripe.Id)!;  // ↳ Initialisiert pick mit v.ConsultBed(ripe.Id)!
        int n=v.Game.HarvestUnits(ripe),stock=v.Stock;  // ↳ Legt n, stock vom Typ int an
        Check(pick.FollowUp is {Tool:"harvest",Block:""}&&!pick.CanPour&&v.ConfirmBedWork(pick).Ok,  // ↳ Prüft pick.FollowUp is {Tool:"harvest"…
            "Salat ernten · "+pick.FollowUp?.Block);  // ↳ Übergibt "Salat ernten · "+pick.FollowUp?.Block
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(ripe.Crop==""&&v.Stock==stock+n&&!v.ConfirmBedWork(pick).Ok,"Ernte genau einmal ins Lager");  // ↳ Prüft „Ernte genau einmal ins Lager“
        var notes=v.History(bed)!;  // ↳ Initialisiert notes mit v.History(bed)!
        v.Diary.Nature!.Settings=HabitatSettings.Active;  // ↳ Setzt v.Diary.Nature!.Settings auf HabitatSettings.Active
        notes.Insects=51;  // ↳ Setzt notes.Insects auf 51
        notes.Infection=84;  // ↳ Eine einzelne Pflege lässt einen messbaren Pilzbefall zurück.
        var remedy=v.ConsultBed(id)!;  // ↳ Initialisiert remedy mit v.ConsultBed(id)!
        Check(remedy.FollowUp is {} planned&&planned.Description.Contains("Insekten 51 → 0")&&planned.Description.Contains("Infektion 84 → 30")&&  // ↳ Zeigt Teilwirkung und vollständige Entlastung getrennt.
            planned.Description.Contains("0 l · 0 €")&&notes.Infection==84&&notes.Insects==51,"Wirkung vor der Bestätigung");  // ↳ Die Vorschau lässt Befall und Vorrat unangetastet.
        Check(remedy.FollowUp is {Tool:"nurse",Block:""}&&v.ConfirmBedWork(remedy).Ok,"Befall behandeln");  // ↳ Prüft „Befall behandeln“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(notes.Insects==0&&notes.Infection==30&&notes.Care?.Tool=="nurse"&&v.S.Water.Total==paid,"Triebe gepflegt");  // ↳ Vergleicht beide Restwerte mit der Vorschau und schließt eine Wassergabe aus.
        Console.WriteLine("OK BEETARBEIT · Jäten statt Wasser, Ernte ins Lager, Befall behandelt, geänderte und doppelte Aufträge abgewiesen");  // ↳ Gibt "OK BEETARBEIT · Jäten statt… aus
    }  // ↳ Ende von Rain
    static void NarrowYard(){  // ↳ Definiert die Aktion NarrowYard
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var home=v.Home.Door;  // ↳ Initialisiert home mit v.Home.Door
        v.F.Money=180;  // ↳ Setzt v.F.Money auf 180
        // A single gate to the left of the door. The square in front of
        // the house looks close, but reaching it takes a considerable detour.
        var barrier=Enumerable.Range(-3,7).Where(i=>i!=-2).Select(i=>home.Offset(i,1))  // ↳ Initialisiert barrier mit Enumerable.Range(-3,7).Where(i=>i!=-2)…
            .Concat(new[]{home.Offset(-3,0),home.Offset(3,0)});  // ↳ Ergänzt die Argumente von Enumerable.Range(-3,7).Where…
        foreach(var c in barrier)Check(v.Build("fence",c).Ok,"Zaun");  // ↳ Verarbeitet jedes c aus barrier
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var paths=v.SeatOptions(new(SeatWish.ShortWalk));  // ↳ Initialisiert paths mit v.SeatOptions(new(SeatWish.ShortWalk))
        var last=v.SeatOptions(new(SeatWish.ShortWalk,Variant:2));  // ↳ Initialisiert last mit v.SeatOptions(new(SeatWish.ShortWalk…
        var opening=home.Offset(-2,1);  // ↳ Initialisiert opening mit home.Offset(-2,1)
        Check(paths.Count==3&&last.Count==3&&paths[0].Parts[0].Door==opening.Offset(0,1)&&paths[0].Metres==4&&  // ↳ Prüft „Zugang über die einzige Lücke“
            paths.Concat(last).All(plan=>plan.Walk.Contains(opening)&&plan.Walk[^1]==plan.Parts[0].Door)&&  // ↳ Ruft All auf
            last[0].Metres>6&&ValleyStore.Encode(v).SequenceEqual(before),"Zugang über die einzige Lücke");  // ↳ Verknüpft die Teilausdrücke mit >
        Check(v.BuildSeat(paths[0]).Ok&&!v.BuildSeat(last[0]).Ok,"Belegte Stellfläche");  // ↳ Prüft „Belegte Stellfläche“
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(copy.Map.Find(copy.Home.Door,paths[0].Parts[0].Door) is {Count:4},"Zugang nach Laden");  // ↳ Prüft „Zugang nach Laden“
        Console.WriteLine("OK HAUSWEG · Zaun mit einziger Öffnung, vier Meter bis zum Zugang, Umweg auf Seite drei und Laden");  // ↳ Gibt "OK HAUSWEG · Zaun mit einziger… aus
    }  // ↳ Ende von NarrowYard

    static async Task Evening(){  // ↳ Definiert Evening mit Rückgabetyp Task
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=180;  // ↳ Setzt v.F.Money auf 180
        v.ConfigureMind("creative",new(Assistance.Analysis));  // ↳ Ruft v.ConfigureMind auf
        Check(SeatRequest.TryRead("Schattiger Sitzplatz mit Leuchte und Pflaster bis 68 €",out var both)&&  // ↳ Prüft „Kombination oder Widerspruch“
            both.Wish==SeatWish.Shady&&both.Wanted=="litpath"&&  // ↳ Verknüpft die Teilausdrücke mit ==
            !SeatRequest.TryRead("Sitzplatz mit Lampe ohne Licht",out _)&&  // ↳ Ergänzt die Argumente von Check
            SeatRequest.TryRead("Sitzplatz mit Sonnenlicht ohne Lampe",out var day)&&day.Wanted==""&&day.Wish==SeatWish.Sunny&&  // ↳ Ruft SeatRequest.TryRead auf
            !SeatRequest.TryRead("Sonniger Sitzplatz im Schatten",out _),"Kombination oder Widerspruch");  // ↳ Ergänzt die Argumente von Check
        var ask=new Intention("creative.seat",0,Item:both.Wanted,Grade:(int)both.Wish,Ask:68);  // ↳ Initialisiert ask mit ein neues Objekt vom Typ Intention
        var ticket=v.Brain.Prepare(ask)!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(ask)!
        Check(ticket.State.Options is [{Id:"litpath",Total:68}]&&  // ↳ Prüft „Nur vollständiger Entwurf“
            !v.Brain.Prepare(ask with{Ask=67.99m})!.Available&&  // ↳ Ergänzt die Argumente von Check
            !v.Brain.Prepare(ask with{Count=(int)SeatOmit.Lamp})!.Available&&  // ↳ Ergänzt die Argumente von Check
            !v.Brain.Prepare(ask with{Item="sonstiges"})!.Available,"Nur vollständiger Entwurf");  // ↳ Ergänzt die Argumente von Check
        await GardenLoopback.Probe(v,ticket,"Sitzplatz passend zum Wunsch. Abendlicht braucht eine Leuchte.","Leuchte und Pflaster");  // ↳ Setzt Evening fort
        var paid=v.SeatOptions(both)[0];  // ↳ Initialisiert paid mit v.SeatOptions(both)[0]
        Check(paid is {Key:"litpath",Price:68,Parts.Count:4}&&paid.Shade>0&&  // ↳ Prüft „Geänderte Verfügbarkeit“
            v.Checkout(v.QuoteBasket([new("lamp",1)])).Ok&&!v.BuildSeat(paid).Ok&&v.CollectGoods().Ok,"Geänderte Verfügbarkeit");  // ↳ Ruft v.Checkout auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        var stored=v.SeatOptions(both with{Limit=54})[0];  // ↳ Initialisiert stored mit v.SeatOptions(both with{Limit=54})[0]
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Check(stored is {Price:54,Lamps:1,Block:""}&&v.BuildSeat(stored).Ok&&!v.BuildSeat(stored).Ok&&  // ↳ Prüft „Pflaster, Leuchte und Kasse“
            v.InStore("lamp")==0&&v.F.Money==cash-54,"Pflaster, Leuchte und Kasse");  // ↳ Verknüpft die Teilausdrücke mit ==
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(stored.Parts.All(b=>copy.By(b.Id)==b)&&copy.Map.Find(copy.Home.Door,stored.Parts[0].Door)!=null,  // ↳ Prüft „Beleuchteter Pflasterweg nach Laden“
            "Beleuchteter Pflasterweg nach Laden");  // ↳ Übergibt "Beleuchteter Pflasterweg nach Laden"
        Console.WriteLine("OK ABENDWEG · Schatten, Pflaster und Leuchte für 68 € oder 54 € mit Lagerware, Preisgrenze und einmalige Buchung");  // ↳ Gibt "OK ABENDWEG · Schatten,… aus
    }  // ↳ Ende von Evening
    static async Task Seats(){  // ↳ Definiert Seats mit Rückgabetyp Task
        NarrowYard();await Evening();  // ↳ Ruft NarrowYard auf
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        string wish="pflegeleichter Sitzplatz";  // ↳ Initialisiert wish mit "pflegeleichter Sitzplatz"
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var easy=v.SeatChoices(Valley.SeatingWish(wish));  // ↳ Initialisiert easy mit v.SeatChoices(Valley.SeatingWish(wish))
        Check(easy.Count==3&&easy.First().Key=="plain"&&easy.All(x=>x.Walk.Count>0&&x.Block!="")&&  // ↳ Prüft „Vorschau gratis“
            !v.BuildSeat(easy[0]).Ok&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau gratis");  // ↳ Ergänzt die Argumente von Check
        v.F.Money=180;  // ↳ Setzt v.F.Money auf 180
        var ask=new Intention("creative.seat",0,Grade:(int)SeatWish.Evening);  // ↳ Initialisiert ask mit ein neues Objekt vom Typ Intention
        v.ConfigureMind("creative",new(Assistance.Decision));  // ↳ Ruft v.ConfigureMind auf
        var ticket=v.Brain.Prepare(ask)!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(ask)!
        Check(SeatRequest.TryRead("Schattiger Sitzplatz bis 53,99 €",out var cap)&&cap.Wish==SeatWish.Shady&&  // ↳ Prüft „Preisgrenze mit Centbetrag“
            cap.Limit==53.99m&&!SeatRequest.TryRead("Beleuchtung bis 55,001 €",out _)&&  // ↳ Verknüpft die Teilausdrücke mit ==
            !SeatRequest.TryRead("Terrasse bis -3 €",out _)&&!SeatRequest.TryRead("Sitzplatz 20 bis 48 €",out _)&&  // ↳ Ergänzt die Argumente von Check
            !SeatRequest.TryRead("Sitzplatz bis €",out _),"Preisgrenze mit Centbetrag");  // ↳ Ergänzt die Argumente von Check
        Check(SeatRequest.TryRead("Pflegeleichter Sitzplatz für 2 Personen ohne Pflaster und Licht bis 55 €",out var bare)&&  // ↳ Prüft SeatRequest.TryRead…
            bare.Limit==55&&v.SeatOptions(bare) is [{Key:"plain"}]&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.Brain.Prepare(ask with{Count=(int)bare.Omit})!.State.Options is [{Id:"plain"}]&&  // ↳ Ruft v.Brain.Prepare auf
            v.Brain.Prepare(ask with{Count=4}) is {Available:false}&&  // ↳ Ruft v.Brain.Prepare mit ask with{Count=4} auf
            !SeatRequest.TryRead("Sitzplatz 2 m vom Haus",out _)&&!SeatRequest.TryRead("Sitzplatz für 4 Personen",out _)&&  // ↳ Ergänzt die Argumente von Check
            !SeatRequest.TryRead("Sitzplatz 50 % Schatten",out _),"Personenzahl, andere Einheiten und ausgeschlossene Ausstattung");  // ↳ Ergänzt die Argumente von Check
        var shade=v.SeatOptions(cap);  // ↳ Initialisiert shade mit v.SeatOptions(cap)
        var sun=v.SeatOptions(cap with{Wish=SeatWish.Sunny});  // ↳ Initialisiert sun mit v.SeatOptions(cap with{Wish=SeatWish…
        var other=v.SeatOptions(cap with{Variant=1});  // ↳ Initialisiert other mit v.SeatOptions(cap with{Variant=1})
        var third=v.SeatOptions(cap with{Variant=2});  // ↳ Initialisiert third mit v.SeatOptions(cap with{Variant=2})
        foreach(string key in new[]{"light","plain","paved"})  // ↳ Verarbeitet jedes key aus new[]{"light","plain","paved"}
            Check(new[]{shade,other,third}.Select(page=>page.Single(d=>d.Key==key).Parts[0].At).Distinct().Count()==3,  // ↳ Prüft new[]{shade,other,third}.Select…
                "Unterschiedliche Lagen für "+key);  // ↳ Übergibt "Unterschiedliche Lagen für "+key
        var simple=shade.First(d=>d.Key=="plain");  // ↳ Initialisiert simple mit shade.First(d=>d.Key=="plain")
        Check(other.First(d=>d.Key=="plain").Parts[0].At!=simple.Parts[0].At&&  // ↳ Prüft „Lichtverhältnisse, anderer Standort und Preisgrenze“
            simple.Shade>=sun.First(d=>d.Key=="plain").Shade&&simple.Metres>0&&  // ↳ Verknüpft die Teilausdrücke mit >=
            shade.Where(d=>d.Price>53.99m).All(d=>d.Block.Contains("Preisgrenze")&&!v.BuildSeat(d).Ok),  // ↳ Ruft All mit d=>d.Block.Contains… auf
            "Lichtverhältnisse, anderer Standort und Preisgrenze");  // ↳ Übergibt "Lichtverhältnisse, anderer Standort und…
        var limited=v.Brain.Prepare(ask with{Ask=53.99m,Round=1})!;  // ↳ Initialisiert limited mit v.Brain.Prepare(ask with{Ask=53.99m,Round…
        Check(limited.State.Options is [{Id:"plain",Total:48m,Metres:>0}]&&  // ↳ Prüft „Lokales Modell bekommt nur finanzierbare Entwürfe“
            v.Brain.Prepare(ask with{Ask=47.99m}) is {Available:false}&&v.Brain.Prepare(ask with{Round=9}) is {Available:false},  // ↳ Ruft v.Brain.Prepare mit ask with{Ask=47.99m} auf
            "Lokales Modell bekommt nur finanzierbare Entwürfe");  // ↳ Übergibt "Lokales Modell bekommt nur finanzierbare…
        Console.WriteLine($"OK SITZLAGE · Freie Wege, Preisgrenze, Ausstattung, drei Lagen je Entwurf · Schatten {simple.Shade} % gegenüber {sun.First(d=>d.Key=="plain").Shade} %");  // ↳ Gibt $"OK SITZLAGE · Freie Wege,… aus
        Check(ticket.State.Native=="light"&&ticket.State.Options.Count==3,"Geprüfte Ideen");  // ↳ Prüft „Geprüfte Ideen“
        await GardenLoopback.Probe(v,ticket,"Sitzplatz","Abendlicht");  // ↳ Setzt Seats fort
        var answer=await v.Brain.AskLocal(ticket,new(true),new(.1,4096,512,.1),service:new MindService(new ReasoningTests.Echo()));  // ↳ Initialisiert answer mit await v.Brain.AskLocal(ticket,new(true)…
        Check(answer.FromModel&&v.Brain.ApplyAnswer(ticket,answer).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,  // ↳ Prüft „Modell darf nur vorschlagen“
            "Modell darf nur vorschlagen");  // ↳ Übergibt "Modell darf nur vorschlagen"
        var desired=v.SeatChoices(Valley.SeatingWish("kurzer Weg")).First();  // ↳ Initialisiert desired mit v.SeatChoices(Valley.SeatingWish("kurzer…
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(!copy.BuildSeat(desired).Ok&&desired.Key=="paved","Sitzungsbindung");  // ↳ Prüft „Sitzungsbindung“
        var first=desired.Parts[0];  // ↳ Initialisiert first mit desired.Parts[0]
        int count=v.S.Sites.Count;  // ↳ Initialisiert count mit v.S.Sites.Count
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        v.F.Money-=.1m;  // ↳ Zieht .1m von v.F.Money ab
        Check(!v.BuildSeat(desired).Ok&&v.S.Sites.Count==count&&!v.Brain.ApplyAnswer(ticket,answer).Ok,"Geänderte Kasse");  // ↳ Prüft „Geänderte Kasse“
        v.F.Money=cash;  // ↳ Setzt v.F.Money auf cash
        Check(v.BuildSeat(desired).Ok&&!v.BuildSeat(desired).Ok&&v.F.Money==cash-54&&  // ↳ Prüft „Sitzplatz mit Zugang einmal bauen“
            v.At(first.Door) is {Pavers:true}&&v.S.Sites.Count==count+3,"Sitzplatz mit Zugang einmal bauen");  // ↳ Ruft v.At mit first.Door auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.By(first.Id)==first&&v.Map.Find(v.Home.Door,first.Door)!=null,"Freier Zugang nach Laden");  // ↳ Prüft „Freier Zugang nach Laden“
        var lamp=v.SeatChoices(SeatWish.Evening).First();  // ↳ Initialisiert lamp mit v.SeatChoices(SeatWish.Evening).First()
        Check(lamp.Price==62&&v.Checkout(v.QuoteBasket([new("lamp",1)])).Ok&&!v.BuildSeat(lamp).Ok&&  // ↳ Prüft „Bezahlten Bausatz erst abholen“
            v.CollectGoods().Ok,"Bezahlten Bausatz erst abholen");  // ↳ Ruft v.CollectGoods auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        lamp=v.SeatChoices(SeatWish.Evening).First();  // ↳ Setzt lamp auf v.SeatChoices(SeatWish.Evening).First()
        Check(lamp.Lamps==1&&lamp.Price==48&&v.BuildSeat(lamp).Ok&&v.InStore("lamp")==0,"Material einmalig eingesetzt");  // ↳ Prüft „Material einmalig eingesetzt“
        var loaded=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert loaded mit ValleyStore.Decode(ValleyStore.Encode(v))
        Check(loaded.By(lamp.Parts[1].Id)?.Kind=="lamp","Hofleuchte nach Laden");  // ↳ Prüft „Hofleuchte nach Laden“
        Console.WriteLine("OK GESTALTUNG · KI-Auswahl, Rechte, Sitzung, Budget, freie Zugänge, Lampenbestand und Laden");  // ↳ Gibt "OK GESTALTUNG · KI-Auswahl,… aus
    }  // ↳ Ende von Seats

    static async Task Today(){  // ↳ Definiert Today mit Rückgabetyp Task
        var v=RequestTests.FirstHarvest();  // ↳ Initialisiert v mit RequestTests.FirstHarvest()
        var request=v.F.World.Open!;  // ↳ Initialisiert request mit v.F.World.Open!
        request.Until=v.F.Day;  // ↳ Stellt vor dem Start des Testhofs eine heute fällige Lieferung her.
        v=new Valley(v.S);  // ↳ Bindet die erste Prüfsituation an ihre eigenen Konditionen.
        Check(v.Area("hoe",new(2,0),new(6,0)).Ok,"Weitere Beete");Drain(v);  // ↳ Prüft „Weitere Beete“
        Check(v.Buy("radish").Ok,"Saatgut für das vierte Beet");Drain(v);  // ↳ Prüft „Saatgut für das vierte Beet“
        Check(v.Order("fill",v.Well.At).Ok,"Kanne vor der Runde füllen");Drain(v);  // ↳ Prüft „Kanne vor der Runde füllen“
        Check(v.Area("sow",new(0,0),new(6,0),"radish").Ok,"Aussaat");Drain(v);  // ↳ Prüft „Aussaat“
        foreach(var b in v.F.Tiles){b.Water=false;b.Soil.Moisture=12;}  // ↳ Verarbeitet jedes b aus v.F.Tiles
        v.F.Weather="sun";  // ↳ Setzt v.F.Weather auf "sun"
        var options=v.MorningSettings;  // ↳ Initialisiert options mit v.MorningSettings
        var all=v.PlanMorning(options);  // ↳ Initialisiert all mit v.PlanMorning(options)
        var urgent=v.MorningIdeas(all,MorningPriority.Urgent);  // ↳ Initialisiert urgent mit v.MorningIdeas(all,MorningPriority.Urgent)
        var garden=v.MorningIdeas(all,MorningPriority.Garden);  // ↳ Initialisiert garden mit v.MorningIdeas(all,MorningPriority.Garden)
        var near=v.MorningIdeas(all,MorningPriority.Near);  // ↳ Initialisiert near mit v.MorningIdeas(all,MorningPriority.Near)
        Check(urgent.Count==3&&urgent[0].Delivery&&urgent[0].Reason.Contains("heute")&&  // ↳ Prüft „Frist, Pflege oder kurze Wege“
            garden.Count==3&&garden.All(x=>!x.Delivery)&&near.Select(x=>x.Metres).SequenceEqual(near.Select(x=>x.Metres).Order()),  // ↳ Verknüpft die Teilausdrücke mit ==
            "Frist, Pflege oder kurze Wege");  // ↳ Übergibt "Frist, Pflege oder kurze Wege"
        Check(v.MorningIdeas(v.PlanMorning(options with{Water=CareWater.Aus,Weed=false}),MorningPriority.Garden)  // ↳ Prüft „Ausgeschaltete Aufgaben bleiben aus“
            is [{Delivery:true}],"Ausgeschaltete Aufgaben bleiben aus");  // ↳ Ergänzt die Argumente von Check
        // The current bed is close, but picking there includes the walk back
        // to storage. Compare the three suggestions against all single visits.
        var closest=v.F.Tiles.Single(b=>v.By(b.Id)!.Door==v.Player.At);  // ↳ Initialisiert closest mit den eindeutigen Treffer aus v.F.Tiles
        int age=closest.Age;  // ↳ Initialisiert age mit closest.Age
        closest.Age=closest.Definition.Days;  // ↳ Setzt closest.Age auf closest.Definition.Days
        var picking=options with{Harvest=CareHarvest.Alles};  // ↳ Initialisiert picking mit eine Kopie von options mit angepassten Werten
        var trip=v.PlanMorning(picking);  // ↳ Initialisiert trip mit v.PlanMorning(picking)
        var shortList=v.MorningIdeas(trip,MorningPriority.Near);  // ↳ Initialisiert shortList mit v.MorningIdeas(trip,MorningPriority.Near)
        var visits=trip.Beds.Where(b=>b.Active).Select(b=>v.PlanMorning(picking,[b.Id])).ToArray();  // ↳ Initialisiert visits mit ein Array aus trip.Beds.Where(b=>b.Active).Select(b=>v…
        var ranked=visits.Select(p=>p.Metres).Append(urgent[0].Metres).Order().Take(3);  // ↳ Initialisiert ranked mit visits.Select(p=>p.Metres).Append(urgent[0…
        Check(visits.Length==4&&visits.Any(p=>p.Trips==1&&p.Metres>0)&&shortList.Count==3&&shortList.All(s=>s.Key!="bed"+closest.Id)&&  // ↳ Prüft visits.Length==4&&visits.Any(p…
            shortList.Select(s=>s.Metres).SequenceEqual(ranked),"Kurze Wege einschließlich Einlagerung · "+  // ↳ Ruft SequenceEqual mit ranked auf
            string.Join(", ",trip.Beds.Select(p=>$"{p.Id}:{p.Crop}/{p.Note}"))+" · "+  // ↳ Ruft string.Join auf
            string.Join(", ",visits.Select(p=>$"{p.Metres:F1}/{p.Trips}"))+" vs "+  // ↳ Ruft string.Join auf
            string.Join(", ",shortList.Select(p=>$"{p.Metres:F1}")));  // ↳ Ruft string.Join auf
        closest.Age=age;  // ↳ Setzt closest.Age auf age
        var dispatch=urgent[0];  // ↳ Initialisiert dispatch mit urgent[0]
        Check(dispatch.Stops is [{Job.Tool:"load"},{Job.Tool:"sell"}]&&dispatch.Stops[1].Job.Goal==v.Market.Door&&  // ↳ Prüft „Weg über Haus und Markt“
            Math.Abs(dispatch.Metres-dispatch.Stops.Sum(s=>s.Metres))<.001,"Weg über Haus und Markt");  // ↳ Verknüpft die Teilausdrücke mit <
        int stock=v.S.Lots.FindIndex(l=>l.K==request.K&&l.Q==request.Grade&&l.Store==0);  // ↳ Initialisiert stock mit v.S.Lots.FindIndex(l=>l.K==request.K&&l.Q=…
        var original=v.S.Lots[stock];  // ↳ Initialisiert original mit v.S.Lots[stock]
        request.Until=v.F.Day+2;  // ↳ Die zweite Situation gibt der Ware eine kürzere Frist als der Lieferung.
        Check(v.RequestQuote()==null,"Fristwechsel in derselben Sitzung abweisen");  // ↳ Verlangt die Sperre auch bei unverändertem Geldbetrag.
        var later=new Valley(v.S);  // ↳ Stellt den abweichenden Vertrag nur in einer eigenen Sitzung bereit.
        later.S.Lots[stock]=original with{Until=later.F.Day};  // ↳ Die Ware ist nur heute lieferbar.
        var soon=later.MorningIdeas(later.PlanMorning(options),MorningPriority.Urgent)[0];  // ↳ Bestimmt die Priorität aus dem zweiten Vertrag.
        Check(soon.Delivery&&soon.Reason.Contains("Ware bis heute"),"Haltbarkeit vor Lieferfrist");  // ↳ Vergleicht Warenfrist und Zieltermin.
        later.S.Lots[stock]=original with{Until=later.F.Day+1};  // ↳ Verändert die Ware nach der Planung.
        Check(!later.StartStep(soon).Ok&&!later.Busy,"Warenwechsel erfordert neue Zusage");  // ↳ Verlangt eine neue Planung.
        v.S.Lots[stock]=original;request.Until=v.F.Day;  // ↳ Stellt den ursprünglichen Vertrag und die unveränderte Charge wieder her.
        var preferred=garden.Select(x=>x.Key).Reverse().ToArray();  // ↳ Initialisiert preferred mit ein Array aus garden.Select(x=>x.Key).Reverse()
        var chosen=v.MorningIdeas(all,MorningPriority.Urgent,preferred);  // ↳ Initialisiert chosen mit v.MorningIdeas(all,MorningPriority.Urgent…
        Check(chosen.Select(x=>x.Key).SequenceEqual(preferred)&&chosen.All(x=>x.Stops.Count>0),  // ↳ Prüft „Manuelle Reihenfolge bei neuer Dringlichkeit“
            "Manuelle Reihenfolge bei neuer Dringlichkeit");  // ↳ Übergibt "Manuelle Reihenfolge bei neuer…
        var supply=v.S.Water.Can+v.S.Water.Well;  // ↳ Initialisiert supply mit v.S.Water.Can+v.S.Water.Well
        var fill=v.PlanMorning(options with{Water=CareWater.Auffüllen,Keep=supply-all.Beds.Sum(b=>b.Need)});  // ↳ Initialisiert fill mit v.PlanMorning(options with{Water=CareWater…
        var portions=v.MorningIdeas(fill,MorningPriority.Garden);  // ↳ Initialisiert portions mit v.MorningIdeas(fill,MorningPriority.Garden…
        Check(portions.Count>0&&portions.All(x=>x.Stops.Sum(s=>s.Applied)==  // ↳ Prüft „Mindestgaben der übrigen Beete schützen“
            fill.Beds.First(b=>"bed"+b.Id==x.Key).Litres),"Mindestgaben der übrigen Beete schützen");  // ↳ Ruft fill.Beds.First mit b=>"bed"+b.Id==x.Key auf
        Console.WriteLine("OK MORGENWEG · Haus und Markt, Ernte mit Rückweg, Haltbarkeit, Reihenfolge und Wasser für weitere Beete");  // ↳ Gibt "OK MORGENWEG · Haus und Markt,… aus
        v.ConfigureMind("priority",new(Assistance.Analysis));  // ↳ Ruft v.ConfigureMind auf
        Check(v.Brain.Prepare(new("priority.morning",0,Item:string.Join(',',preferred)))!.State.Native==preferred[0]&&  // ↳ Prüft „Nur gezeigte Schritte“
            v.Brain.Prepare(new("priority.morning",0,Item:"bed9999999")) is {Available:false},"Nur gezeigte Schritte");  // ↳ Ruft v.Brain.Prepare auf
        var ticket=v.Brain.Prepare(new("priority.morning",0))!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(new("priority.morning",0)…
        await GardenLoopback.Probe(v,ticket,"Fristen","Dringlichkeit");  // ↳ Setzt Today fort
        var reply=await v.Brain.AskLocal(ticket,new(true),new(.1,4096,512,.1),service:new MindService(new ReasoningTests.Echo()));  // ↳ Initialisiert reply mit await v.Brain.AskLocal(ticket,new(true)…
        Check(reply.FromModel&&v.Brain.ApplyAnswer(ticket,reply).Ok&&!v.Busy,"Morgenrat");  // ↳ Prüft „Morgenrat“
        v.F.Forecast=v.F.Forecast=="sun"?"rain":"sun";  // ↳ Setzt v.F.Forecast auf je nach v.F.Forecast=="sun" entweder "rain" oder "sun"
        Check(!v.StartStep(urgent[0]).Ok&&!v.Brain.ApplyAnswer(ticket,reply).Ok,"Wetter hat sich geändert");  // ↳ Prüft „Wetter hat sich geändert“
        var first=v.MorningIdeas(v.PlanMorning(options),MorningPriority.Urgent)[0];  // ↳ Initialisiert first mit v.MorningIdeas(v.PlanMorning(options)…
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Check(first.Delivery&&v.StartStep(first).Ok&&!v.StartStep(first).Ok,"Eine Lieferung");  // ↳ Prüft „Eine Lieferung“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Check(v.F.Money==cash+request.Reward&&v.F.World.Open==null&&!v.StartStep(garden[0]).Ok,"Lieferabschluss");  // ↳ Prüft „Lieferabschluss“
        var next=v.MorningIdeas(v.PlanMorning(options),MorningPriority.Near).Last();  // ↳ Initialisiert next mit v.MorningIdeas(v.PlanMorning(options)…
        Check(v.StartStep(next).Ok&&v.Player.Jobs.Count==1&&next.Key=="bed"+v.Player.Jobs.Single().Id,  // ↳ Prüft „Einzeln gewählter Schritt“
            "Einzeln gewählter Schritt");  // ↳ Übergibt "Einzeln gewählter Schritt"
        Drain(v);  // ↳ Ruft Drain mit v auf
        Console.WriteLine("OK TAGESWAHL · Lieferung, Wetterwechsel, Pflegeprofil, Wege, Freigabe und Folgeauftrag");  // ↳ Gibt "OK TAGESWAHL · Lieferung,… aus
    }  // ↳ Ende von Today

    static void SharedStock(){  // ↳ Definiert die Aktion SharedStock
        var v=Valley.Create(884);  // ↳ Initialisiert v mit Valley.Create(884)
        v.F.Money+=Valley.Fee("shed",1)+Valley.Fee("shed",2);  // ↳ Deckt die Baugebühr der zweiten und dritten Baustelle (BP-014.06), danach steht die Kasse wie vor der Gebühr.
        foreach(int x in new[]{0,-6,6})Check(v.Stake(new(0,"shed",new(x,3),0,0)).Ok,"Bauplatz "+x);  // ↳ Verarbeitet jedes x aus new[]{0,-6,6}
        var ids=v.S.Sites.Where(b=>b.Kind=="yard").Select(b=>b.Id).ToArray();  // ↳ Initialisiert ids mit ein Array aus v.S.Sites.Where(b=>b.Kind=="yard").Select…
        const string stone="stoff.stein";  // ↳ Initialisiert stone mit "stoff.stein"
        var price=v.ShelfPrice(stone,1);  // ↳ Initialisiert price mit v.ShelfPrice(stone,1)
        Check(v.Checkout(v.QuoteBasket([new(stone,3)])).Ok,"Drei Steine für alle Baustellen");  // ↳ Prüft „Drei Steine für alle Baustellen“
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var pending=v.CompareMaterials(ids[1],true,0);  // ↳ Initialisiert pending mit v.CompareMaterials(ids[1],true,0)
        Check(pending.Select(r=>r.Plan.Lines.Single().Delivery).SequenceEqual(new[]{2,1,0})&&  // ↳ Prüft „Bezahlte Hoflieferung einmal einplanen“
            pending.All(r=>r.Plan.Draft==0&&r.Plan.Block!="")&&before.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Ruft pending.All auf
            "Bezahlte Hoflieferung einmal einplanen");  // ↳ Übergibt "Bezahlte Hoflieferung einmal einplanen"
        Check(v.CollectGoods().Ok,"Hoflieferung");Drain(v);  // ↳ Prüft „Hoflieferung“
        decimal reserve=v.F.Money-price;  // ↳ Initialisiert reserve mit v.F.Money-price
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        before=ValleyStore.Encode(v);  // ↳ Setzt before auf ValleyStore.Encode(v)
        var priority=v.CompareMaterials(ids[2],true,reserve);  // ↳ Initialisiert priority mit v.CompareMaterials(ids[2],true,reserve)
        Check(priority[0].Site==ids[2]&&priority.Select(r=>r.Plan.Lines.Single().Home).SequenceEqual(new[]{2,1,0})&&  // ↳ Prüft „Geteiltes Hauslager, Marktregal und Centgrenze“
            priority.Sum(r=>r.Plan.Draft)==price&&priority.Sum(r=>r.Plan.Covered)==2&&  // ↳ Verknüpft die Teilausdrücke mit ==
            priority[1].Plan.Lines.Single().Proposed==1&&priority[2].Plan.Lines.Single().Shelf==v.OnShelf(stone)-1&&  // ↳ Verknüpft die Teilausdrücke mit ==
            priority.Sum(r=>r.Plan.Cost)==price*3&&v.CompareMaterials(ids[1],true,reserve+.01m).Sum(r=>r.Plan.Draft)==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.CompareMaterials(ids[0],true,-1).Count==0&&v.CompareMaterials(-1,true,0).Count==0,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Geteiltes Hauslager, Marktregal und Centgrenze");  // ↳ Übergibt "Geteiltes Hauslager, Marktregal und…
        var all=v.CompareMaterials(ids[0],false,0);  // ↳ Initialisiert all mit v.CompareMaterials(ids[0],false,0)
        Check(all.Sum(s=>s.Plan.Draft)<=cash&&all.SelectMany(s=>s.Plan.Lines).Sum(l=>l.Home)==3&&  // ↳ Prüft „Vorschau reserviert nichts“
            before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau reserviert nichts");  // ↳ Ruft before.SequenceEqual mit ValleyStore.Encode(v) auf
        var stale=v.QuoteTransfer(ids[0],nextOnly:true);  // ↳ Initialisiert stale mit v.QuoteTransfer(ids[0],nextOnly:true)
        Check(v.MoveParts(v.QuoteTransfer(ids[2],nextOnly:true),nextOnly:true).Ok,"Transport für Vorrangbaustelle");  // ↳ Prüft „Transport für Vorrangbaustelle“
        var travel=v.CompareMaterials(ids[0],true,reserve);  // ↳ Initialisiert travel mit v.CompareMaterials(ids[0],true,reserve)
        Check(travel.Sum(y=>y.Plan.Lines.Single().Home)==1&&travel[2].Plan.Lines.Single().Delivery==2&&  // ↳ Prüft „Laufenden Transport einmal zählen“
            !v.MoveParts(stale,nextOnly:true).Ok,"Laufenden Transport einmal zählen");  // ↳ Ergänzt die Argumente von Check
        v=ValleyStore.Decode(ValleyStore.Encode(v));Drain(v);  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(!v.MoveParts(stale,nextOnly:true).Ok,"Angebot über zwei Steine inzwischen zu groß");  // ↳ Prüft „Angebot über zwei Steine inzwischen zu groß“
        var purchase=v.CompareMaterials(ids[0],true,reserve);  // ↳ Initialisiert purchase mit v.CompareMaterials(ids[0],true,reserve)
        var single=purchase[0].Plan;  // ↳ Initialisiert single mit purchase[0].Plan
        Check(single.Draft==price&&single.Order.Single()==new BasketLine(stone,1)&&  // ↳ Prüft „Einzelbestellung mit gemeinsamer Rücklage“
            v.Checkout(v.QuoteForSite(ids[0],single.Order,reserve)).Ok&&v.F.Money==reserve,  // ↳ Ruft v.Checkout auf
            "Einzelbestellung mit gemeinsamer Rücklage");  // ↳ Übergibt "Einzelbestellung mit gemeinsamer…
        var assigned=v.CompareMaterials(ids[1],true,0);  // ↳ Initialisiert assigned mit v.CompareMaterials(ids[1],true,0)
        Check(assigned[0].Plan.Lines.Single().Delivery==0&&assigned[1].Plan.Lines.Single().Delivery==1&&  // ↳ Prüft „Direktlieferung nicht umverteilt“
            assigned[2].Plan.Lines.Single().Local==2,"Direktlieferung nicht umverteilt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK BAUVORRAT · drei konkurrierende Fundamente, Lager und Zulauf einmalig, Regal, Rücklage, Vorrang, Transport und Laden");  // ↳ Gibt "OK BAUVORRAT · drei… aus
    }  // ↳ Ende von SharedStock

    internal static async Task Run(){  // ↳ Definiert Run mit Rückgabetyp Task
        HallTests.MaterialChecks();SharedStock();  // ↳ Ruft HallTests.MaterialChecks auf
        AssignedWater();  // ↳ Prüft die Gießempfehlung bei belegtem Ziel und reservierter Kanne.
        MixedCare();  // ↳ Prüft die Pflegefolge bei knappem Vorrat
        LeafSymptoms();  // ↳ Vergleicht dieselbe Frage bei Trockenheit, Staunässe und fehlendem Verlauf
        RaisedBeds();OwnFarm();await Rain();  // ↳ Ruft RaisedBeds auf
        Console.WriteLine("OK BEETFRAGEN · fünf Themen, Kulturwechsel und unklare Frage, letzte Wassergabe nach dem Jäten");  // ↳ Gibt "OK BEETFRAGEN · fünf Themen,… aus
        await Seats();await Today();  // ↳ Setzt Run fort
        HallTests.DockShift();MorningTests.LastSlot();  // ↳ Ruft HallTests.DockShift auf
        Console.WriteLine("OK BEETRAT · eigener Hof und Schaugarten, Nachfüllen, Schutz vor Doppelbuchung, Pflege laden, Nässe, Modellfehler, Zeitlimit und veraltete Antwort");  // ↳ Gibt "OK BEETRAT · eigener Hof und… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von GardenAdviceTests
