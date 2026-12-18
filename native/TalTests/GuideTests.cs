using Tal;  // ↳ Importiert Tal

static class GuideTests  // ↳ Definiert die Klasse GuideTests
{  // ↳ Beginn von GuideTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Möglichkeiten · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v){  // ↳ Definiert die Aktion Work
        for(int i=0;i<20000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<20000&&v.Busy
        Check(!v.Busy,"Auftrag nicht abgeschlossen");  // ↳ Prüft „Auftrag nicht abgeschlossen“
        v.Observe();  // ↳ Ruft v.Observe auf
    }  // ↳ Ende von Work
    static void Bed(Valley v){  // ↳ Definiert die Aktion Bed
        Check(v.Order("hoe",new(0,0)).Ok,"Beet vorbereiten");Work(v);  // ↳ Prüft „Beet vorbereiten“
    }  // ↳ Ende von Bed
    static void Invalid(Valley v,Action<Guidance> edit){  // ↳ Definiert die Aktion Invalid
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
        edit(copy.S.Guide!);  // ↳ Ruft edit mit copy.S.Guide! auf
        try{ValleyStore.Encode(copy);Check(false,"Fehlerhafte Nachrichten gespeichert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Invalid
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Opportunity Get(string key)=>v.Possibilities().Single(e=>e.Key==key);  // ↳ Definiert die lokale Funktion Get
        var all=v.Possibilities().ToList();  // ↳ Initialisiert all mit eine Liste aus v.Possibilities()
        Check(all.Count==all.DistinctBy(e=>e.Key).Count()&&all.All(e=>e.Link.Length>0&&e.Reason.Length>0),"Aktionsverzeichnis");  // ↳ Prüft „Aktionsverzeichnis“
        Check(!Get("sow").Ready&&Get("sow").Go==Destination.Bed&&!Get("tractor").Ready&&Get("tractor").Planned,"Sperre/Studie");  // ↳ Prüft „Sperre/Studie“
        Check(Get("garden").Ready&&Get("cool") is {Go:Destination.Build,Plan:"shed"},"Einstieg und Ausbau");  // ↳ Prüft „Einstieg und Ausbau“
        Check(ValleyStore.Encode(v).SequenceEqual(saved)&&v.Observe()==null,"Nur schauen verändert den Hof");  // ↳ Prüft „Nur schauen verändert den Hof“
        Bed(v);  // ↳ Ruft Bed mit v auf
        Check(Get("sow").Ready&&v.Notices.Single() is {Kind:BulletinKind.Discovery,Path:"sow",Read:false},"Erstkontakt");  // ↳ Prüft „Erstkontakt“
        v=ValleyStore.Decode(ValleyStore.Encode(v));v.BeginObserving();  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(v.Notices.Single().Site==v.F.Tiles.Single().Id,"Zielobjekt nach Neustart");  // ↳ Prüft „Zielobjekt nach Neustart“
        v.Acknowledge(v.Notices[0]);  // ↳ Ruft v.Acknowledge mit v.Notices[0] auf
        Check(v.Dismantle(v.F.Tiles.Single().Id).Ok,"Rückbau");v.Observe();  // ↳ Prüft „Rückbau“
        Check(!Get("sow").Ready&&v.S.Guide!.Learned.Contains("sow"),"Verfügbarkeit verwechselt");  // ↳ Prüft „Verfügbarkeit verwechselt“
        Bed(v);  // ↳ Ruft Bed mit v auf
        Check(v.Notices.Single().Read&&v.By(v.Notices[0].Site)==null,"Keine zweite Meldung, altes Ziel gelöscht");  // ↳ Prüft „Keine zweite Meldung, altes Ziel gelöscht“
        var c=new Cell(0,0);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
        Check(v.Order("sow",c,"radish").Ok,"Saat");Work(v);  // ↳ Prüft „Saat“
        Check(Get("water").Ready&&v.Notices[0].Kind==BulletinKind.Supply,"Bedarf nach Saat");  // ↳ Prüft „Bedarf nach Saat“
        Check(v.Irrigate(c,c,10).Ok,"Gießen");Work(v);  // ↳ Prüft „Gießen“
        Check(!Get("water").Ready,"Ausreichend Feuchte");  // ↳ Prüft „Ausreichend Feuchte“
        for(int i=0;i<2;i++){Check(v.Finish().Ok,"Tagesabschluss");v.Observe();}  // ↳ Wiederholt den Schritt, solange i<2
        Check(v.Notices.Any(x=>x.Kind==BulletinKind.Harvest)&&Get("harvest").Ready,"Erntehinweis");  // ↳ Prüft „Erntehinweis“
        Check(v.Order("harvest",c).Ok,"Ernte");Work(v);  // ↳ Prüft „Ernte“
        Check(Get("stock").Ready&&Get("sale").Ready&&v.Notices.Any(n=>n.Path=="stock"),"Lager und Absatz");  // ↳ Prüft „Lager und Absatz“
        v.SetBulletins(BulletinKind.Farm,false);v.SetChime(false);  // ↳ Ruft v.SetBulletins auf
        Check(!v.AddNotice("Hinweis",BulletinKind.Farm),"Stummschaltung");  // ↳ Prüft „Stummschaltung“
        var unchanged=ValleyStore.Encode(v);  // ↳ Initialisiert unchanged mit ValleyStore.Encode(v)
        Check(v.AddNotice("Warnung",BulletinKind.Warning)&&v.AddNotice("Andere",BulletinKind.Warning)  // ↳ Prüft „Zusammenfassung“
            &&!v.AddNotice("Warnung",BulletinKind.Warning)&&v.Notices[0].Count==2&&v.Notices[0].Warning&&v.Notices.Any(n=>!n.Warning),"Zusammenfassung");  // ↳ Ergänzt die Argumente von Check
        Check(unchanged.SequenceEqual(ValleyStore.Encode(v)),"Rückfrage veränderte den Spielstand");  // ↳ Prüft „Rückfrage veränderte den Spielstand“
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Minutes=1440});  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Learned.Add("sow"));  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Path="../code"});  // ↳ Ruft Invalid auf
        Invalid(v,g=>g.Muted.Add((BulletinKind)100));  // ↳ Ruft Invalid auf
        for(int n=0;n<200;n++)v.AddNotice("Meldung "+n,BulletinKind.Warning);  // ↳ Wiederholt den Schritt, solange n<200
        v.FlushNotes();  // ↳ Ruft v.FlushNotes auf
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        Check(!v.BulletinEnabled(BulletinKind.Farm)&&v.S.Guide?.Chime==false&&v.Notices.Count==80&&v.Notices[^1].Text=="Meldung 120","Einstellungen und Grenze");  // ↳ Prüft „Einstellungen und Grenze“
        var muted=Valley.Create(263);muted.SetBulletins(BulletinKind.Discovery,false);muted.BeginObserving();Bed(muted);  // ↳ Initialisiert muted mit Valley.Create(263)
        Check(muted.Notices.Count==0&&muted.S.Guide!.Learned.Contains("sow"),"Stumm lernt weiter");  // ↳ Prüft „Stumm lernt weiter“
        Console.WriteLine($"OK Möglichkeiten · {all.Count} Einträge · freies Beet, Saat, Feuchte, Reife, Lager, Verkauf, Rückbau und erneuter Aufbau");  // ↳ Gibt $"OK Möglichkeiten · {all.Count}… aus
        Console.WriteLine("OK Hofpost · 80 Einträge, Bündelung, Lesen, Stummschaltung, Neuladen und vier unzulässige Änderungen");  // ↳ Gibt "OK Hofpost · 80 Einträge,… aus
        int Match(string text,string query){  // ↳ Definiert die lokale Funktion Match
            string normalized=DiscoverySearch.Normalize(text);  // ↳ Initialisiert normalized mit DiscoverySearch.Normalize(text)
            return DiscoverySearch.Rank(normalized,normalized,DiscoverySearch.Normalize(query).Split(' '));  // ↳ Liefert DiscoverySearch.Rank(normalized,normalized…
        }  // ↳ Ende von Match
        foreach(string term in new[]{"Giessen","giesen","Gießen","gießne","giessen blumen"})  // ↳ Verarbeitet jedes term aus new[]{"Giessen","giesen","Gießen","gießne"…
            Check(Match("Blumen gießen",term)>=0,"Suche "+term);  // ↳ Prüft Match("Blumen gießen",term)>=0
        Check(Match("Gießen","gießen")<Match("Gießen","gießenx")&&Match("Gießen","Besen")<0&&Match("Handel","Hof")<0,"Suchrang");  // ↳ Prüft „Suchrang“
        Console.WriteLine("OK Suche · Umlaute, ß, Wortfolge, Buchstabendreher, Löschung und Treffergewichtung");  // ↳ Gibt "OK Suche · Umlaute, ß,… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von GuideTests
