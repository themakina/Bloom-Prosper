namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The original generated lot, address and household stay together even after a reload.
// Architectural dates describe the fabric of the buildings, not a second game clock.
public enum HouseForm { New, BrickGable, Retrofit, Smallholding, Inn }  // ↳ Definiert die Aufzählung HouseForm
public readonly record struct Address(HouseForm Form,int Finish,int Year,int Number)  // ↳ Definiert den Datensatz Address
{  // ↳ Beginn von Address
    public int ModelKey => (int)Form*5+Finish;  // ↳ ModelKey liefert (int)Form*5+Finish
    public string InnName=>Finish switch{0=>"Zur Post",1=>"Zur Linde",2=>"Zum Markt",3=>"Zur Krone",_=>"Am Bach"};  // ↳ InnName liefert den passenden Fall für Finish
    public string Name=>Form switch{  // ↳ Name liefert den passenden Fall für Form
        HouseForm.New=>"Neubau", HouseForm.BrickGable=>"Klinkerhaus",HouseForm.Retrofit=>"Saniertes Wohnhaus",  // ↳ Für HouseForm.New gilt "Neubau"
        HouseForm.Smallholding=>"Kleines Landhaus",_=>"Gasthof "+InnName};  // ↳ Für HouseForm.Smallholding gilt "Kleines Landhaus"
    public string Detail=>Form switch{  // ↳ Detail liefert den passenden Fall für Form
        HouseForm.New=>Finish%2==0?"Holzfassade und Pultdach":"Staffelgeschoss mit Balkon",  // ↳ Für HouseForm.New gilt je nach Finish%2==0 entweder "Holzfassade und… oder "Staffelgeschoss…
        HouseForm.BrickGable=>"Sichtmauerwerk und Ziegelgiebel",  // ↳ Für HouseForm.BrickGable gilt "Sichtmauerwerk und Ziegelgiebel"
        HouseForm.Retrofit=>"Neue Fenster und Solardach",  // ↳ Für HouseForm.Retrofit gilt "Neue Fenster und Solardach"
        HouseForm.Smallholding=>"Ziegeldach und erneuerte Fenster",  // ↳ Für HouseForm.Smallholding gilt "Ziegeldach und erneuerte Fenster"
        _=>"Markisen und Dachgauben"};  // ↳ Für _ gilt "Markisen und Dachgauben"
    public string Street=>Number==0?"Am Feldrain 1":$"Dorfstraße {Number}";  // ↳ Street liefert je nach Number==0 entweder "Am Feldrain 1" oder $"Dorfstraße…
}  // ↳ Ende von Address

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Do not advance the economy, vegetation, weather or original layout random streams.
    static uint Mix(uint seed,int key){  // ↳ Definiert Mix mit Rückgabetyp uint
        unchecked {  // ↳ Setzt Mix fort
            uint z=seed+(uint)key*0x9e3779b9u;  // ↳ Initialisiert z mit seed+(uint)key*0x9e3779b9u
            z=(z^(z>>16))*0x7feb352d;  // ↳ Setzt z auf (z^(z>>16))*0x7feb352d
            z=(z^(z>>15))*0x846ca68b;  // ↳ Setzt z auf (z^(z>>15))*0x846ca68b
            return z^(z>>16);  // ↳ Liefert z^(z>>16)
        }  // ↳ Ende von Mix
    }  // ↳ Ende von Mix
    public Address AddressOf(Site site){  // ↳ Definiert AddressOf mit Rückgabetyp Address
        var permutation=Mix(S.Seed,31);  // ↳ Initialisiert permutation mit Mix(S.Seed,31)
        var form=site.Kind switch{  // ↳ Initialisiert form mit den passenden Fall für site.Kind
            "hut"=>HouseForm.Smallholding, "inn"=>HouseForm.Inn,  // ↳ Für "hut" gilt HouseForm.Smallholding
            "house" when site.Owner is >=3 and <=5 =>  // ↳ Für "house" gilt (HouseForm)((permutation%3+(site.Owner-3)*…
                (HouseForm)((permutation%3+(site.Owner-3)*(permutation%2+1))%3),  // ↳ Ergänzt den Wert für form
            _=>throw new ArgumentException("Keine Wohnadresse.",nameof(site))};  // ↳ Für _ gilt throw new ArgumentException("Keine…
        var variation=Mix(S.Seed,80+site.Owner);  // ↳ Initialisiert variation mit Mix(S.Seed,80+site.Owner)
        var (first,span)=form switch{  // ↳ Setzt var (first,span) auf den passenden Fall für form
            HouseForm.New=>(2019,8),HouseForm.BrickGable=>(1890,44),HouseForm.Retrofit=>(1956,25),  // ↳ Für HouseForm.New gilt (2019,8)
            HouseForm.Smallholding=>(1932,31),_=>(1860,51)};  // ↳ Für HouseForm.Smallholding gilt (1932,31)
        return new(form,(int)(variation%5),first+(int)(variation/5%span),  // ↳ Liefert eine neue Instanz mit (form,(int)(variation%5),first+(int)…
            site.Owner switch{2=>1,3=>3,4=>2,5=>4,_=>0});  // ↳ Übergibt site.Owner switch{2=>1,3=>3,4=>2,5=>4,_…
    }  // ↳ Ende von AddressOf

    // Public paths in the original village are present in every version of the save.
    // The positions below are offsets from the actual front doors, in their local axes.
    readonly Site?[] residences=new Site?[6];  // ↳ Initialisiert residences mit new Site?[6]
    Site Residence(int id)=>residences[id]??=S.Sites.First(b=>b.Owner==id&&b.Kind is "house" or "inn");  // ↳ Residence liefert residences[id]??=S.Sites.First(b=>b.Owner=…
    Site Centre=>residences[1]??=Market;  // ↳ Centre liefert residences[1]??=Market
    static Cell Outside(Site b,int along,int forward){  // ↳ Definiert Outside mit Rückgabetyp Cell
        for(int i=0;i<b.Dir;i++)(along,forward)=(-forward,along);  // ↳ Wiederholt den Schritt, solange i<b.Dir
        return b.Door.Offset(along,forward);  // ↳ Liefert b.Door.Offset(along,forward)
    }  // ↳ Ende von Outside
    public bool Indoors(Agent a)=>a.Id>=2&&a.Next==null&&a.Jobs.Count==0&&a.At==Residence(a.Id).Door;  // ↳ Indoors liefert a.Id>=2&&a.Next==null&&a.Jobs.Count==0&&a…
    public bool WindowsLit(Agent a)=>Indoors(a)&&AwakeAt(a,F.Minutes);  // ↳ Licht brennt nur zu Hause und zwischen Aufstehen und Schlafengehen
    // Ob ein Haushalt zu einer Spielminute wach ist. Auch die Freundschaft fragt so vorab, ob bei Ankunft noch Licht brennt.
    internal bool AwakeAt(Agent a,double minute){  // ↳ Wachzeit eines Haushalts
        int wake=329+(int)(Mix(S.Seed,a.Id+50)%84);  // ↳ Initialisiert wake mit 329+(int)(Mix(S.Seed,a.Id+50)%84)
        int lightsOut=1250+(int)(Mix(S.Seed,a.Id+60)%105)+(a.Id==2?40:0);  // ↳ Initialisiert lightsOut mit 1250+(int)(Mix(S.Seed,a.Id+60)%105)+(a.Id=…
        return minute>=wake&&minute<lightsOut;  // ↳ Zwischen Aufstehen und Löschen des Lichts
    }  // ↳ Ende von AwakeAt
    readonly record struct Stop(Cell At,string Reason);  // ↳ Definiert den Datensatz Stop
    Stop Routine(Agent a,double minute){  // ↳ Wählt ein Ziel anhand des Zeitpunkts der Entscheidung.
        int i=a.Id-2;  // ↳ Initialisiert i mit a.Id-2
        var home=new Stop(Residence(a.Id).Door,"Zu Hause");  // ↳ Initialisiert home mit ein neues Objekt vom Typ Stop
        if(GuestOf(a.Id) is {} guest)return GuestStop(a,guest);  // ↳ Liefert GuestStop(a,guest), falls GuestOf(a.Id) is {} guest
        if(a.Shopping!=null)return home;  // ↳ Liefert home, falls a.Shopping!=null
        int clock=(int)(minute+1e-8);  // ↳ Behandelt Rechenreste an vollen Minuten wie beim Tageswechsel.
        if(VillageLife)return Planned(a,clock).Stop;  // ↳ BP-058.18 · Mit Dorfplatz folgt jede Person nach Terminen und Dorfplanung ihrem eigenen Tagesplan (VillageDays.cs), ältere Dörfer dem gemeinsamen Ablauf darunter.
        if(clock<360||clock>=1220)return home;  // ↳ Zwischen Abendruhe und Morgen bleibt der Haushalt zu Hause.
        var day=Mix(S.Seed,unchecked(1009*F.Day+a.Id));  // ↳ Initialisiert day mit Mix(S.Seed,unchecked(1009*F.Day+a.Id))
        int time=clock-(int)(day%23);  // ↳ Der persönliche Tagesplan behält seine tägliche Verschiebung.
        bool free=(F.Day+a.Id)%7>=5;  // ↳ Initialisiert free mit (F.Day+a.Id)%7>=5
        bool rain=F.Weather=="rain";  // ↳ Initialisiert rain mit F.Weather=="rain"
        // Separate spots on the public lane leave the actual market counter clear.
        var market=new Stop(Outside(Centre,i<2?-1:1,1+i%2),"Am Markt");  // ↳ Initialisiert market mit ein neues Objekt vom Typ Stop
        // The small forecourt has room to stand in pairs. In older villages
        // use the historic path by the inn, as the surrounding lawn may be busy.
        var inn=new Stop(S.VillageEdition==0?Outside(Residence(2),0,1+i):  // ↳ Initialisiert inn mit ein neues Objekt vom Typ Stop
            Outside(Residence(2),i%2==0?-1:1,1+i/2*2),"Am Gasthof");  // ↳ Ruft Outside auf
        if(DailyOuting(a,time,home,market,inn) is {} today)return today;  // ↳ Liefert today, falls DailyOuting(a,time,home,market,inn) is…
        int start=375+i*17+(free?38:0);  // ↳ Initialisiert start mit 375+i*17+(free?38:0)
        if(time>=start&&time<start+(rain?25:57))return market;  // ↳ Liefert market, falls time>=start&&time<start+(rain?25:57)
        if(time>=681+i*11&&time<765+i*11)return inn;  // ↳ Liefert inn, falls time>=681+i*11&&time<765+i*11
        if(time>=905-i*8&&time<965-i*8&&(free||a.Id==5))return market;  // ↳ Liefert market, falls time>=905-i*8&&time<965-i*8&&(free||a.Id…
        if(rain)return home;  // ↳ Liefert home, falls rain
        int outing=1006+i*18+(free?-42:0);  // ↳ Initialisiert outing mit 1006+i*18+(free?-42:0)
        if(time>=outing&&time<outing+94){  // ↳ Führt den Zweig aus, wenn time>=outing&&time<outing+94
            // A short stroll visits three points and finishes near the centre of town.
            return Stroll(i,(time-outing)/32);  // ↳ Punkt der Runde je 32 Minuten, dieselben Zellen wie im eigenen Tagesplan (VillageDays.cs).
        }  // ↳ Ende von Bedingung time>=outing&&time<outing+94
        if(a.Id!=2&&time>=1126&&time<1183&&day%3==0)return inn;  // ↳ Liefert inn, falls a.Id!=2&&time>=1126&&time<1183&&day%3==0
        return home;  // ↳ Liefert home
    }  // ↳ Ende von Routine
    int MarketFrontX(){  // ↳ Definiert MarketFrontX mit Rückgabetyp int
        Cell c=Centre.Door;  // ↳ Initialisiert c mit Centre.Door
        for(int i=0;i<Centre.Dir;i++)c=new(c.Z,-1-c.X);  // ↳ Wiederholt den Schritt, solange i<Centre.Dir
        return c.X;  // ↳ Liefert c.X
    }  // ↳ Ende von MarketFrontX
    // A greeting is possible only when both neighbours have actually arrived.
    // Sales and walking take priority. There are no simulated sales or wages for a chat.
    public Agent? Companion(Agent a){  // ↳ Definiert Companion mit Rückgabetyp Agent?
        if(a.Id<2||!Standing(a))return null;  // ↳ Nur stehende Haushalte draußen grüßen.
        // BP-058.18 · Mit Dorfplatz grüßt jede Person den nächsten Nachbarn in ein bis zwei Metern, etwa Hanna Leon am Stand.
        // Ältere Dörfer behalten die festen Paare Hanna und Jonas, Ida und Leon.
        Agent? best=null;double near=double.MaxValue;  // ↳ Nächster passender Nachbar.
        foreach(var other in S.People.Skip(2)){  // ↳ Die vier Haushalte.
            if(other==a||!VillageLife&&other.Id!=(a.Id^1)||!Standing(other))continue;  // ↳ Ohne Dorfplatz nur das feste Paar.
            var dist=(a.X-other.X)*(a.X-other.X)+(a.Z-other.Z)*(a.Z-other.Z);  // ↳ Quadrat des Abstands.
            if(dist is >=1 and <=4&&dist<near){best=other;near=dist;}  // ↳ Bei Gleichstand bleibt die kleinere Nummer.
        }  // ↳ Ende von Schleife über Haushalte
        return best;  // ↳ Nachbar oder null.
    }  // ↳ Ende von Companion
    // Steht ein Haushalt draußen ohne Weg, Einkauf, Auftrag oder Besuch im Fachmarkt?
    bool Standing(Agent a)=>a.Shopping==null&&a.Next==null&&a.Jobs.Count==0&&!Indoors(a)&&GuestOf(a.Id)==null;  // ↳ Dieselben Bedingungen wie bisher für beide Seiten.
    public string Whereabouts(Agent a){  // ↳ Definiert Whereabouts mit Rückgabetyp string
        if(a.Id<2)throw new ArgumentException("Kein Dorfhaushalt.",nameof(a));  // ↳ Lehnt die Eingabe mit ArgumentException ab, falls a.Id<2
        if(a.Jobs.FirstOrDefault()?.Tool=="meet")return a.Next==null&&a.At==a.Jobs[0].Goal?"Bei der Übergabe":"Zur Abholung";  // ↳ Liefert je nach a.Next==null&&a.At==a… entweder "Bei der… oder "Zur Abholung", falls a.Jobs.FirstOrDefault()?.Tool=="meet"
        if(Indoors(a))return IndoorWhat(a);  // ↳ Zu Hause oder die Arbeit im Haus nach dem eigenen Tagesplan, etwa „In der Mühle“ (BP-058.18).
        if(GuestOf(a.Id) is {} guest){  // ↳ Führt den Zweig aus, wenn GuestOf(a.Id) is {} guest
            var spot=GuestStop(a,guest);  // ↳ Initialisiert spot mit GuestStop(a,guest)
            return guest.Leaving||a.Next==null&&a.At==spot.At?spot.Reason:guest.Paying?"Zur Kasse":"Zum Regal im Fachmarkt";  // ↳ Liefert je nach guest.Leaving||a.Next=… entweder spot.Reason oder guest.Paying?"Zur…
        }  // ↳ Ende von Bedingung GuestOf(a.Id) is {} guest
        if(a.Shopping!=null)return "Mit Einkauf heim";  // ↳ Liefert "Mit Einkauf heim", falls a.Shopping!=null
        var stop=Routine(a,F.Minutes);  // ↳ Die Anzeige beschreibt den gegenwärtigen Aufenthaltsort.
        if(a.Next!=null||a.At!=stop.At)return stop.At==Residence(a.Id).Door?"Auf dem Heimweg":CarriesFlour(a)?stop.Reason:"Unterwegs";  // ↳ Heimweg, Mehlrunde mit ihrem Ziel oder sonst unterwegs.
        return stop.Reason;  // ↳ Liefert stop.Reason
    }  // ↳ Ende von Whereabouts
    void PlanVisit(Agent a,double minute){  // ↳ Plant beim tatsächlichen Ende der Pause.
        if(a.At==Residence(a.Id).Door)a.Shopping=null;  // ↳ Setzt a.Shopping auf null, falls a.At==Residence(a.Id).Door
        var target=Routine(a,minute).At;  // ↳ Ein gerade erreichter Termin gilt auch mitten im Teilschritt.
        if(target==a.At){a.Rest=.5;return;}  // ↳ Führt den Zweig aus, wenn target==a.At
        a.Jobs.Add(new("visit",target));  // ↳ Ergänzt new("visit",target) in a.Jobs
    }  // ↳ Ende von PlanVisit
}  // ↳ Ende von Valley

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Add only to new villages. A legacy save may already have allocated the next
    // site IDs to a player's extension, or contain an active walk across this land.
    static void Square(State s,Func<Cell,Cell> rotate,int turn){  // ↳ Definiert die Aktion Square
        var occupied=s.Sites.SelectMany(b=>b.Cells()).ToHashSet();  // ↳ Initialisiert occupied mit s.Sites.SelectMany(b=>b.Cells()).ToHashSet…
        for(int i=0;i<s.Sites.Count;i++){  // ↳ Wiederholt den Schritt, solange i<s.Sites.Count
            var site=s.Sites[i];  // ↳ Initialisiert site mit s.Sites[i]
            if(site.Owner==1&&site.Kind=="path")s.Sites[i]=site with{Pavers=true};  // ↳ Setzt s.Sites[i] auf eine Kopie von site mit angepassten Werten, falls site.Owner==1&&site.Kind=="path"
        }  // ↳ Ende von Zählschleife
        void Add(string kind,int x,int z,int facing=0){  // ↳ Definiert die lokale Funktion Add
            var cell=rotate(new(x,z));  // ↳ Initialisiert cell mit rotate(new(x,z))
            if(!occupied.Add(cell))return;  // ↳ Beendet den Aufruf, falls !occupied.Add(cell)
            s.Sites.Add(new Site(s.Farm.Next++,kind,cell,(facing+turn)%4,1){Pavers=kind=="path"});  // ↳ Ergänzt new Site(s.Farm.Next++,kind,cell… in s.Sites
        }  // ↳ Ende von Add
        // Keep the 2 m through-route and the four established doorstep paths.
        Add("lantern",13,0);Add("lantern",33,0,2);Add("lantern",24,3,2);  // ↳ Ruft Add auf
        int shape=(int)(Mix(s.Seed,226)%3);  // ↳ Initialisiert shape mit (int)(Mix(s.Seed,226)%3)
        Add("wood",22+shape,4);  // ↳ Ruft Add auf
        for(int x=13;x<35;x++){  // ↳ Wiederholt den Schritt, solange x<35
            if(x<16||x>26+shape&&x<33)Add("border",x,0);  // ↳ Ruft Add auf, falls x<16||x>26+shape&&x<33
            if(x is 14 or 15 or 21 or 22 or 23 or 25 or 26 or 32 or 33)Add("border",x,3);  // ↳ Ruft Add auf, falls x is 14 or 15 or 21 or 22 or 23 or 25 or…
            if(shape==1&&x is >=19 and <=21)Add("border",x,4);  // ↳ Ruft Add auf, falls shape==1&&x is >=19 and <=21
            if(shape==2&&x is 27 or 28)Add("border",x,3);  // ↳ Ruft Add auf, falls shape==2&&x is 27 or 28
        }  // ↳ Ende von Zählschleife
        for(int z=-4;z<=0;z++){  // ↳ Wiederholt den Schritt, solange z<=0
            for(int x=14;x<=28;x++){  // ↳ Wiederholt den Schritt, solange x<=28
                if(z<-1&&x>18&&x<27)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls z<-1&&x>18&&x<27
                if(z<0&&x<15&&z>-4||shape==1&&x==18&&z==-2||shape==2&&x==28&&z==-2)Add("border",x,z);  // ↳ Ruft Add auf, falls z<0&&x<15&&z>-4||shape==1&&x==18&&z=…
                else Add("path",x,z);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        for(int x=13;x<=34;x++){  // ↳ Wiederholt den Schritt, solange x<=34
            if(x<15||x>32)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls x<15||x>32
            if(x<=19||x>=28)Add("path",x,4);  // ↳ Ruft Add auf, falls x<=19||x>=28
            if(x<=20||x>=27)Add("path",x,3);  // ↳ Ruft Add auf, falls x<=20||x>=27
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Square
}  // ↳ Ende von Valley
