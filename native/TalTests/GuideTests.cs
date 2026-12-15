using Tal;

static class GuideTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Möglichkeiten · "+detail);}
    static void Work(Valley v){
        for(int i=0;i<20000&&v.Busy;i++)v.Advance(.05);
        Check(!v.Busy,"Auftrag nicht abgeschlossen");
        v.Observe();
    }
    static void Bed(Valley v){
        Check(v.Order("hoe",new(0,0)).Ok,"Beet vorbereiten");Work(v);
    }
    static void Invalid(Valley v,Action<Guidance> edit){
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        edit(copy.S.Guide!);
        try{ValleyStore.Encode(copy);Check(false,"Fehlerhafte Nachrichten gespeichert");}
        catch(InvalidDataException){}
    }
    public static void Run(){
        var v=Valley.Create(263);
        var saved=ValleyStore.Encode(v);
        v.BeginObserving();
        Opportunity Get(string key)=>v.Possibilities().Single(e=>e.Key==key);
        var all=v.Possibilities().ToList();
        Check(all.Count==all.DistinctBy(e=>e.Key).Count()&&all.All(e=>e.Link.Length>0&&e.Reason.Length>0),"Aktionsverzeichnis");
        Check(!Get("sow").Ready&&Get("sow").Go==Destination.Bed&&!Get("tractor").Ready&&Get("tractor").Planned,"Sperre/Studie");
        Check(Get("garden").Ready&&Get("cool") is {Go:Destination.Build,Plan:"shed"},"Einstieg und Ausbau");
        Check(ValleyStore.Encode(v).SequenceEqual(saved)&&v.Observe()==null,"Nur schauen verändert den Hof");
        Bed(v);
        Check(Get("sow").Ready&&v.Notices.Single() is {Kind:BulletinKind.Discovery,Path:"sow",Read:false},"Erstkontakt");
        v=ValleyStore.Decode(ValleyStore.Encode(v));v.BeginObserving();
        Check(v.Notices.Single().Site==v.F.Tiles.Single().Id,"Zielobjekt nach Neustart");
        v.Acknowledge(v.Notices[0]);
        Check(v.Dismantle(v.F.Tiles.Single().Id).Ok,"Rückbau");v.Observe();
        Check(!Get("sow").Ready&&v.S.Guide!.Learned.Contains("sow"),"Verfügbarkeit verwechselt");
        Bed(v);
        Check(v.Notices.Single().Read&&v.By(v.Notices[0].Site)==null,"Keine zweite Meldung, altes Ziel gelöscht");
        var c=new Cell(0,0);
        Check(v.Order("sow",c,"radish").Ok,"Saat");Work(v);
        Check(Get("water").Ready&&v.Notices[0].Kind==BulletinKind.Supply,"Bedarf nach Saat");
        Check(v.Irrigate(c,c,10).Ok,"Gießen");Work(v);
        Check(!Get("water").Ready,"Ausreichend Feuchte");
        for(int i=0;i<2;i++){Check(v.Finish().Ok,"Tagesabschluss");v.Observe();}
        Check(v.Notices.Any(x=>x.Kind==BulletinKind.Harvest)&&Get("harvest").Ready,"Erntehinweis");
        Check(v.Order("harvest",c).Ok,"Ernte");Work(v);
        Check(Get("stock").Ready&&Get("sale").Ready&&v.Notices.Any(n=>n.Path=="stock"),"Lager und Absatz");
        v.SetBulletins(BulletinKind.Farm,false);v.SetChime(false);
        Check(!v.AddNotice("Hinweis",BulletinKind.Farm),"Stummschaltung");
        var unchanged=ValleyStore.Encode(v);
        Check(v.AddNotice("Warnung",BulletinKind.Warning)&&v.AddNotice("Andere",BulletinKind.Warning)
            &&!v.AddNotice("Warnung",BulletinKind.Warning)&&v.Notices[0].Count==2&&v.Notices[0].Warning&&v.Notices.Any(n=>!n.Warning),"Zusammenfassung");
        Check(unchanged.SequenceEqual(ValleyStore.Encode(v)),"Rückfrage veränderte den Spielstand");
        v.FlushNotes();
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Minutes=1440});
        Invalid(v,g=>g.Learned.Add("sow"));
        Invalid(v,g=>g.Notes[0]=g.Notes[0] with{Path="../code"});
        Invalid(v,g=>g.Muted.Add((BulletinKind)100));
        for(int n=0;n<200;n++)v.AddNotice("Meldung "+n,BulletinKind.Warning);
        v.FlushNotes();
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(!v.BulletinEnabled(BulletinKind.Farm)&&v.S.Guide?.Chime==false&&v.Notices.Count==80&&v.Notices[^1].Text=="Meldung 120","Einstellungen und Grenze");
        var muted=Valley.Create(263);muted.SetBulletins(BulletinKind.Discovery,false);muted.BeginObserving();Bed(muted);
        Check(muted.Notices.Count==0&&muted.S.Guide!.Learned.Contains("sow"),"Stumm lernt weiter");
        Console.WriteLine($"OK Möglichkeiten · {all.Count} Einträge · freies Beet, Saat, Feuchte, Reife, Lager, Verkauf, Rückbau und erneuter Aufbau");
        Console.WriteLine("OK Hofpost · 80 Einträge, Bündelung, Lesen, Stummschaltung, Neuladen und vier unzulässige Änderungen");
        int Match(string text,string query){
            string normalized=DiscoverySearch.Normalize(text);
            return DiscoverySearch.Rank(normalized,normalized,DiscoverySearch.Normalize(query).Split(' '));
        }
        foreach(string term in new[]{"Giessen","giesen","Gießen","gießne","giessen blumen"})
            Check(Match("Blumen gießen",term)>=0,"Suche "+term);
        Check(Match("Gießen","gießen")<Match("Gießen","gießenx")&&Match("Gießen","Besen")<0&&Match("Handel","Hof")<0,"Suchrang");
        Console.WriteLine("OK Suche · Umlaute, ß, Wortfolge, Buchstabendreher, Löschung und Treffergewichtung");
    }
}
