using static Tal.FarmFixtures;  // ↳ Neuladen und Vorrat über das echte Speicherformat.
using Tal;  // ↳ Spielkern des Tals mit Räucherkammer, Angeln und Lager.
using Bloom;  // ↳ Gemeinsame Ergebnisse, Waren und Katalog.

// Proben der Räucherkammer (BP-047.13). Sie prüfen Planung und Bau neben dem Baumenü, den Weg vom Fang am Dorfsee bis
// zum verkauften Räucherfisch, Kasse, Zeit und Kostenübertrag, das Weltmenü mit dem Vorschlag je Fischart, die Frist
// von zehn Tagen, die Prüfung des Spielstands, die Katalogkarten, Hofrat, Wegweiser, Hofausbau und einen Altstand.
// Seit BP-047.14 räuchert die Kammer auch Bachsaibling, Äsche, Hecht, Zander und Wels aus Talbach und Auensee.
// Einzeln mit `Tal.Tests --raeucherkammer`.
static class SmokeryTests  // ↳ Alle Kernproben der Räucherkammer.
{  // ↳ Beginn von SmokeryTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Räucherprobe · "+detail);}  // ↳ Jeder Verstoß beendet den Lauf mit Fundstelle.
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartete Zusage, sonst die Absage als Befund.
    static void Done(Valley v){  // ↳ Spielt laufende Arbeiten und Wege zu Ende.
        for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<3000,"Arbeit hängt");v.Advance(.5/Valley.ClockRate);}  // ↳ Höchstens 1 500 Spielminuten in halben Minuten.
    }  // ↳ Ende von Done
    static void Reject(Valley v,string what){  // ↳ Ein manipulierter Stand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Die Spielstandprüfung lehnt ab.
        throw new InvalidOperationException("Räucherprobe · ungültiger Stand gespeichert · "+what);  // ↳ Sonst hätte die Prüfung eine Lücke.
    }  // ↳ Ende von Reject
    // Sucht über den regulären Baubefehl den ersten freien Platz nahe am Hof, wie die Imkerei- und Preisschutzprobe.
    static int Room(Valley v){  // ↳ Liefert die Nummer der neuen Räucherkammer.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung.
            if(v.Build(Smokery.Kind,c).Ok)return v.At(c)!.Id;  // ↳ Der erste Platz, den der Bau annimmt.
        throw new InvalidOperationException("Räucherprobe · kein Platz für die Räucherkammer");  // ↳ Ohne Platz keine Probe.
    }  // ↳ Ende von Room
    // Verkauft eine Charge am Dorfmarkt in der größten Portion, die ein Haushalt auf einmal bezahlen kann.
    static Trade? Sell(Valley v,Lot l){  // ↳ Liefert den abgeschlossenen Handel oder nichts.
        for(int n=l.N;n>0;n--)  // ↳ Von der ganzen Charge abwärts.
            if(v.Offer(v.Market.Id,l.K,l.Q,n) is {} t){Do(v.Ship(t));Done(v);return t;}  // ↳ Erstes bezahlbares Angebot mit Weg.
        return null;  // ↳ Heute kein Käufer.
    }  // ↳ Ende von Sell
    static Lot Smoked(Valley v,string key)=>v.S.Lots.Single(l=>l.K==key);  // ↳ Die einzige Charge einer Räucherware.

    // Vom Fang zum Räucherfisch: Bau, Absagen, Vorschau ohne Wirkung, Sperren während des Gangs, Abbruch ohne Buchung,
    // derselbe Gang nach dem Laden, Späne erst an der Kammer, Kosten von Fang und Spänen auf dem Räucherfisch und der Verkauf.
    static void Start(){  // ↳ Erste Räucherkammer auf einem neuen Hof.
        var v=Valley.Create(61);v.F.Money=500;  // ↳ Genug Geld für Kammer, Angel und Späne.
        Check(!Spec.Buildable.Contains(Smokery.Kind)&&Valley.Plannable(Smokery.Kind)&&v.S.Sites.All(b=>b.Kind!=Smokery.Kind),"Planbar neben dem Baumenü");  // ↳ Wie Bienenstand und Offenstall.
        Check(Smokery.Goods.All(g=>v.F.Market.ContainsKey(g.Key)&&v.F.Bag[g.Key].Length==3&&v.F.House[g.Key].Sum()==0),"Preise und Lagerplätze");  // ↳ Leere Plätze für alle neun Räucherwaren.
        Check(v.PreviewSmoke(v.Home.Id,"carp",1,1).Problem=="Wähle eine eigene Räucherkammer.","Nur an der Räucherkammer");  // ↳ Das Wohnhaus räuchert nicht.
        int id=Room(v);  // ↳ Bau über den regulären Befehl.
        Check(v.F.Money==355&&v.By(id)!.Spec.Name=="Räucherkammer"&&v.ActionsAt(id).All(a=>!a.Key.StartsWith(Smokery.Tool+".",StringComparison.Ordinal)),"Räucherkammer für 145 €, ohne Fisch kein Handgriff");  // ↳ Bau gebucht, Weltmenü leer.
        foreach(var (fish,grade,units,problem) in new[]{  // ↳ Absagen vor jeder Buchung.
            ("apple",1,1,"Räuchern lassen sich nur frische Fische aus Teich, Dorfsee, Talbach und Auensee."),("carp",1,0,"Räuchere einen bis 6 Fische einer Güte."),  // ↳ Keine Fischart, keine Menge.
            ("carp",1,7,"Räuchere einen bis 6 Fische einer Güte."),("carp",3,1,"Räuchere einen bis 6 Fische einer Güte."),  // ↳ Zu viele Fische, keine gültige Güte.
            ("carp",1,1,"Im Haus fehlt ein frischer Fisch dieser Art und Güte."),("carp",1,4,"Im Haus fehlen 4 frische Fische dieser Art und Güte.")})  // ↳ Ohne Fang im Haus.
            Check(v.PreviewSmoke(id,fish,grade,units).Problem==problem&&v.Smoke(id,fish,grade,units).Message==problem&&v.Player.Jobs.Count==0,$"Absage {fish} {grade} {units}");  // ↳ Vorschau und Befehl nennen denselben Grund.
        var lake=v.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Der Dorfsee.
        Do(v.BuyRod());Do(v.Fish(v.PreviewFishing(lake.Id,"fish_catch","carp")));Done(v);  // ↳ Ein Karpfen vom Dorfsee wie im Spiel.
        var carp=v.S.Lots.Single(l=>l.K=="carp");int q=carp.Q,n=carp.N;decimal caught=v.CostOf(carp),goods=v.Balance().Goods;  // ↳ Fang, Güte, Menge und seine Kosten.
        Check(n is >=1 and <=Smokery.MaxFish&&caught>0&&v.SmokeChoice("carp")==(q,n),"Fang und Vorschlag");  // ↳ Der Vorschlag nimmt den ganzen Fang.
        byte[] before=ValleyStore.Encode(v);var quote=v.PreviewSmoke(id,"carp",q,n);  // ↳ Vorschau des Gangs.
        Check(quote is {Ok:true,Units:var u,Product.Key:"raeucherkarpfen"}&&u==n&&quote.Cost==Smokery.Chips*n&&ValleyStore.Encode(v).SequenceEqual(before),"Vorschau ohne Wirkung");  // ↳ Die Vorschau bucht nichts.
        int kitchen=v.SkillPoints("kueche");decimal cash=v.F.Money;  // ↳ Küchenerfahrung und Kasse vor dem Gang.
        Do(v.Smoke(id,"carp",q,n));  // ↳ Gang vormerken.
        Check(v.F.Money==cash&&v.Player.Jobs.Count==1&&v.FreeForSale("carp",q)==0&&v.PreviewSmoke(id,"carp",q,n).Problem=="Erst die laufende Arbeit abschließen."&&  // ↳ Erst an der Kammer bezahlt, der Fisch bleibt für den Gang reserviert.
            !v.Order("walk",v.Home.Door).Ok&&!v.Dismantle(id).Ok,"Gesperrt während des Gangs");  // ↳ Kein zweiter Auftrag, kein Abbau.
        v.Advance(.5/Valley.ClockRate);v.Cancel();Done(v);  // ↳ Auf dem Weg abbrechen.
        Check(v.F.Money==cash&&v.AvailableStock("carp",q)==n&&v.S.Lots.All(l=>!Smokery.IsGood(l.K)),"Abbruch ohne Buchung");  // ↳ Kein Geld, kein Räucherfisch.
        Do(v.Smoke(id,"carp",q,n));  // ↳ Neuer Versuch.
        for(int i=0;i<3000&&v.Player.Work==0;i++)v.Advance(.2/Valley.ClockRate);  // ↳ Bis die Figur an der Kammer arbeitet.
        Check(v.Player.Work>0&&v.F.Money==cash,"An der Kammer");  // ↳ Die Arbeit läuft, gebucht wird am Ende.
        var other=Reload(v);Done(v);Done(other);  // ↳ Derselbe Gang auf einer geladenen Kopie.
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(other)),"Gang nach dem Laden gleich");  // ↳ Bytegleicher Hof.
        var lot=Smoked(v,"raeucherkarpfen");  // ↳ Der neue Räucherfisch.
        Check(v.F.Money==cash-quote.Cost&&v.AvailableStock("carp",q)==0&&lot is {Q:var lq,N:var ln}&&lq==q&&ln==n&&lot.Until==v.F.Day+Smokery.Keep-1&&lot.Source==id,"Räucherfisch derselben Güte");  // ↳ Späne bezahlt, Fang verbraucht, zehn Tage Frist, Herkunft Kammer.
        Check(AlbumTests.Recorded(v,"raeucherkarpfen",lot.Q,true)&&AlbumTests.Recorded(v,"carp",lot.Q),"Räucherkarpfen im Sammelbuch");  // ↳ Räucherfisch mit Tag und Güte, der Fang davor ebenso (BP-090.05).
        Check(v.CostOf(lot)==caught+quote.Cost&&v.Balance().Goods==goods+quote.Cost&&v.Earnings(1).Running.All(x=>x.Name!="Verarbeitung"),  // ↳ Fang und Späne wandern wie am Herd in die Charge (Paket 10, vorher blieben die Späne laufender Aufwand).
            $"Fang und Späne liegen auf dem Räucherfisch · {v.CostOf(lot)} statt {caught+quote.Cost}");  // ↳ Nennt den gefundenen Wert.
        Check(v.SkillPoints("kueche")==kitchen+1,"Räuchern zählt zur Küche");  // ↳ Eigene Verarbeitung bringt Küchenerfahrung.
        Proven.Mark(ContentProof.Smoke,"bau."+Smokery.Kind);  // ↳ Kammer gebaut, erster Gang nach dem Laden gleich (BP-115.07).
        decimal money=v.F.Money;var sold=Sell(v,lot);  // ↳ Verkauf am Dorfmarkt.
        Check(sold!=null&&v.F.Money>money&&Reload(v).F.Money==v.F.Money,"Verkauf am Markt");  // ↳ Der Räucherfisch bringt Geld und bleibt speicherbar.
        Proven.Mark(ContentProof.Smoke,"ware.raeucherkarpfen");  // ↳ Gefangen, geräuchert, verkauft und geladen.
        Console.WriteLine($"OK RÄUCHERGANG · Kammer 145 € neben dem Baumenü, {n} Karpfen vom Dorfsee, Späne {Euro.Show(quote.Cost)} erst an der Kammer, Abbruch ohne Buchung, nach dem Laden gleich, Fang und Späne auf dem Räucherfisch, Küchenerfahrung, Verkauf am Markt");  // ↳ Nachweis im Kernlauf.
        Kinds(v,id);  // ↳ Weiter mit den übrigen Fischarten auf demselben Hof.
    }  // ↳ Ende von Start

    // Schleie, Bachforelle und Flussbarsch über das Weltmenü. Der Vorschlag nimmt die Güte mit den meisten freien Fischen,
    // bei Gleichstand die bessere, und höchstens sechs Fische. Räucherfisch hält zehn Tage, frischer Fisch nur zwei.
    static void Kinds(Valley v,int id){  // ↳ Hof mit Räucherkammer aus Start.
        Stock(v,"tench",2,1);Stock(v,"tench",2,2);Stock(v,"forelle",3,2);Stock(v,"barsch",7,0);v=Reload(v);  // ↳ Fische aus Teich, Dorfsee und Talbach im Haus.
        Check(v.SmokeChoice("tench")==(2,2)&&v.SmokeChoice("forelle")==(2,3)&&v.SmokeChoice("barsch")==(0,6)&&v.SmokeChoice("carp")==(0,0),"Vorschlag je Fischart");  // ↳ Gleichstand zur besseren Güte, höchstens sechs.
        var menu=v.ActionsAt(id).Where(a=>a.Key.StartsWith(Smokery.Tool+".",StringComparison.Ordinal)).ToList();  // ↳ Räuchergänge im Weltmenü.
        Check(menu.Select(a=>a.Key).SequenceEqual(["smoke.tench","smoke.forelle","smoke.barsch"])&&  // ↳ Je Fischart mit freiem Vorrat ein Handgriff, in der Reihenfolge der Räucherwaren.
            menu.Select(a=>a.Label).SequenceEqual(["Schleie räuchern","Bachforelle räuchern","Flussbarsch räuchern"])&&menu.All(a=>a.Ready)&&  // ↳ Namen aus dem Spiel.
            menu[2].Effect==$"+6 × Räucherbarsch · Güte {Valley.Content.Quality[0]} · 10 Tage haltbar"&&menu[2].Money==2.70m,"Weltmenü der Räucherkammer");  // ↳ Ertrag, Frist und Späne des Vorschlags.
        foreach(var (fish,key,grade,units) in new[]{("tench","raeucherschleie",2,2),("forelle","raeucherforelle",2,3),("barsch","raeucherbarsch",0,6)}){  // ↳ Jede Fischart über ihren Handgriff.
            decimal cash=v.F.Money;Do(v.Perform(id,Smokery.Tool+"."+fish));Done(v);v=Reload(v);  // ↳ Wie ein Klick im Weltmenü, danach geladen.
            var lot=Smoked(v,key);  // ↳ Die neue Charge.
            Check(lot.Q==grade&&lot.N==units&&lot.Until==v.F.Day+Smokery.Keep-1&&lot.Source==id&&v.F.Money==cash-Smokery.Chips*units,$"Räuchergang {fish}");  // ↳ Güte, Menge, Frist und Späne.
            Check(AlbumTests.Recorded(v,key,grade,true),$"{key} im Sammelbuch");  // ↳ Jede Räucherware zählt beim ersten Gang mit Tag und Güte (BP-090.05).
        }  // ↳ Ende der Fischarten.
        Check(v.SmokeChoice("barsch")==(0,1)&&v.SmokeChoice("tench")==(1,2),"Rest bleibt frisch");  // ↳ Ein Barsch und die Schleien der mittleren Güte warten.
        foreach(var key in new[]{"raeucherschleie","raeucherforelle","raeucherbarsch"}){  // ↳ Jede Räucherware am Markt.
            decimal money=v.F.Money;Check(Sell(v,Smoked(v,key))!=null&&v.F.Money>money,"Verkauf "+key);  // ↳ Verkauf bringt Geld.
            Proven.Mark(ContentProof.Smoke,"ware."+key);  // ↳ Eingelagert, geräuchert, verkauft und geladen.
        }  // ↳ Ende der Verkäufe.
        // Die Fische aus Talbach und Auensee (BP-047.14) über dieselben Handgriffe: je zwei der Güte A ergeben zwei
        // Räucherfische mit zehn Tagen Frist, die Späne kosten je Fisch dasselbe, der Dorfmarkt kauft sie.
        string[] fresh=["saibling","aesche","hecht","zander","wels"];  // ↳ Neue Fischarten in der Folge der Räucherwaren.
        foreach(var fish in fresh)Stock(v,fish,2,1);v=Reload(v);  // ↳ Je zwei Fische im Haus.
        var more=v.ActionsAt(id).Where(a=>a.Key.StartsWith(Smokery.Tool+".",StringComparison.Ordinal)).ToList();  // ↳ Räuchergänge im Weltmenü.
        Check(more.Select(a=>a.Key).SequenceEqual(new[]{"tench","barsch"}.Concat(fresh).Select(f=>Smokery.Tool+"."+f))&&more.All(a=>a.Ready)&&  // ↳ Rest von Schleie und Barsch, dann die neuen Arten.
            more.Select(a=>a.Label).Skip(2).SequenceEqual(["Bachsaibling räuchern","Äsche räuchern","Hecht räuchern","Zander räuchern","Wels räuchern"]),"Weltmenü mit den neuen Fischarten · "+string.Join(", ",more.Select(a=>a.Key)));  // ↳ Namen aus dem Spiel.
        foreach(var fish in fresh){  // ↳ Jede neue Art räuchern und verkaufen.
            var ware=Smokery.Of(fish)!;decimal cash=v.F.Money;Do(v.Perform(id,Smokery.Tool+"."+fish));Done(v);v=Reload(v);  // ↳ Wie ein Klick im Weltmenü, danach geladen.
            var lot=Smoked(v,ware.Key);  // ↳ Die neue Charge.
            Check(lot.Q==1&&lot.N==2&&lot.Until==v.F.Day+Smokery.Keep-1&&lot.Source==id&&v.F.Money==cash-Smokery.Chips*2&&v.SmokeChoice(fish)==(0,0),$"Räuchergang {fish}");  // ↳ Güte, Menge, Frist, Späne, kein Rest.
            decimal money=v.F.Money;Check(Sell(v,lot)!=null&&v.F.Money>money,"Verkauf "+ware.Key);  // ↳ Verkauf bringt Geld.
            Proven.Mark(ContentProof.Smoke,"ware."+ware.Key);  // ↳ Eingelagert, geräuchert, verkauft und geladen.
        }  // ↳ Ende der neuen Arten.
        v=Reload(v);  // ↳ Der Hof bleibt speicherbar.
        Stock(v,"carp",1);Do(v.Smoke(id,"carp",1,1));Done(v);Stock(v,"carp",1);  // ↳ Ein geräucherter und ein frischer Karpfen vom selben Tag.
        int day=v.F.Day;  // ↳ Tag des Räucherns.
        for(int night=1;night<=Smokery.Keep;night++){  // ↳ Zehn Nächte.
            Do(v.Finish());v=Reload(v);  // ↳ Schlafen und laden.
            Check(v.S.Lots.Any(l=>l.K=="carp")==(night<Valley.ShelfLife("carp"))&&v.S.Lots.Any(l=>l.K=="raeucherkarpfen")==(night<Smokery.Keep),$"Frist nach Nacht {night}");  // ↳ Frischer Karpfen nach zwei, Räucherkarpfen nach zehn Nächten fort.
        }  // ↳ Ende der Nächte.
        Check(v.F.Day==day+Smokery.Keep,"Zehn Tage");  // ↳ Die Nächte sind vergangen.
        Console.WriteLine("OK RÄUCHERWAREN · Schleie, Bachforelle, Flussbarsch, Bachsaibling, Äsche, Hecht, Zander und Wels über das Weltmenü, Vorschlag mit den meisten Fischen und bei Gleichstand der besseren Güte, höchstens sechs je Gang, Verkauf am Markt, zehn Tage Frist statt zwei");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Kinds

    // Spielstand: Ein vorgemerkter Gang gilt nur in genau seiner Form, allein und für die Spielfigur. Räucherchargen halten
    // Menge und Frist ein. Eine leere Kasse bei Ankunft bucht nichts, der Abbau wartet auf das Ende des Gangs.
    static void Rules(){  // ↳ Manipulierte Stände und Ankunft ohne Geld.
        var v=Valley.Create(61);v.F.Money=500;int id=Room(v);  // ↳ Hof mit Räucherkammer.
        Stock(v,"carp",4);Do(v.Smoke(id,"carp",1,4));  // ↳ Vier Karpfen der mittleren Güte, Gang vorgemerkt.
        var bytes=ValleyStore.Encode(v);int rejected=0;  // ↳ Gemeinsamer Ausgangsstand.
        void Bad(string what,Action<Valley> spoil){var c=ValleyStore.Decode(bytes);spoil(c);Reject(c,what);rejected++;}  // ↳ Jede Manipulation auf frischer Kopie.
        void Job(Valley c,Func<TaskOrder,TaskOrder> change)=>c.Player.Jobs[0]=change(c.Player.Jobs[0]);  // ↳ Ändert den vorgemerkten Gang.
        void Add(Valley c,int n,int until){c.F.House["raeucherkarpfen"][1]+=n;c.S.Lots.Add(new(c.F.Next++,"raeucherkarpfen",1,n,c.F.Day,until){Source=id});}  // ↳ Räucherkarpfen mit passendem Hausbestand.
        Bad("sieben Fische",c=>Job(c,j=>j with{Units=7}));Bad("kein Fisch",c=>Job(c,j=>j with{Units=0}));  // ↳ Menge außerhalb von 1 bis 6.
        Bad("Güte",c=>Job(c,j=>j with{Q=3}));Bad("fremde Ware",c=>Job(c,j=>j with{K="apple"}));  // ↳ Nur Güten 0 bis 2 und Fische mit Räucherware.
        Bad("Wohnhaus",c=>Job(c,j=>j with{Id=c.Home.Id}));Bad("fremde Tür",c=>Job(c,j=>j with{Goal=c.Home.Door}));  // ↳ Nur an der eigenen Kammer und ihrer Tür.
        Bad("zweiter Auftrag",c=>c.Player.Jobs.Add(new("walk",c.Home.Door)));  // ↳ Der Gang bleibt allein.
        Bad("Hilfskraft",c=>{c.Helper.Jobs.Add(c.Player.Jobs[0]);c.Player.Jobs.Clear();});  // ↳ Nur die Spielfigur räuchert.
        Bad("übervolle Charge",c=>Add(c,Smokery.MaxFish+1,c.F.Day+Smokery.Keep-1));  // ↳ Höchstens ein Gang je Charge.
        Bad("verlängerte Frist",c=>Add(c,2,c.F.Day+Smokery.Keep+5));  // ↳ Keine Frist über zehn Tage ohne Kühlung.
        var good=ValleyStore.Decode(bytes);Add(good,Smokery.MaxFish,good.F.Day+Smokery.Keep-1);  // ↳ Gegenprobe mit einer gültigen Charge.
        Check(Reload(good).S.Lots.Count(l=>l.K=="raeucherkarpfen")==1,"Gültige Räucherkarpfen gespeichert");  // ↳ Die Prüfung lehnt nicht pauschal ab.
        var poor=ValleyStore.Decode(bytes);poor.F.Money=1;Done(poor);  // ↳ Die Kasse ist bei Ankunft fast leer.
        Check(poor.F.Money==1&&poor.AvailableStock("carp",1)==4&&poor.S.Lots.All(l=>!Smokery.IsGood(l.K))&&Reload(poor).F.Money==1,"Leere Kasse bucht nichts");  // ↳ Weder Späne noch Fisch verbraucht.
        Check(!v.Dismantle(id).Ok,"Kein Abbau während des Gangs");Done(v);  // ↳ Erst den Gang beenden.
        Check(Smoked(v,"raeucherkarpfen").N==4&&v.Dismantle(id).Ok&&v.PreviewSmoke(id,"carp",1,1).Problem=="Wähle eine eigene Räucherkammer."&&  // ↳ Danach Abbau, der Räucherfisch bleibt im Lager.
            Smoked(Reload(v),"raeucherkarpfen").N==4,"Abbau nach dem Gang");  // ↳ Und nach dem Laden.
        v=Valley.Create(61);v.F.Money=500;id=Room(v);Stock(v,"carp",1);  // ↳ Neuer Hof für die Zeitgrenzen.
        v.F.Minutes=1432;Check(v.PreviewSmoke(id,"carp",1,1).Ok&&v.Smoke(id,"carp",1,1).Message=="Mit dem Weg zur Räucherkammer reicht die Zeit heute nicht mehr."&&v.Player.Jobs.Count==0,"Weg vor Mitternacht");  // ↳ Weg und Arbeit zählen beim Vormerken.
        v.F.Minutes=1433;Check(v.PreviewSmoke(id,"carp",1,1).Problem=="Zu wenig Zeit vor Mitternacht.","Mitternacht");  // ↳ Schon die Vorschau lehnt ab.
        v.F.Minutes=600;v.F.Money=.44m;Check(v.PreviewSmoke(id,"carp",1,1).Problem=="Es fehlen 0,01 €.","Späne ohne Geld");  // ↳ Die Kasse trägt die Späne nicht.
        Console.WriteLine($"OK RÄUCHERKAMMER IM SPIELSTAND · {rejected} Eingriffe in Gang und Chargen abgelehnt, gültige Charge gespeichert, leere Kasse bucht nichts, Abbau erst nach dem Gang, Zeit und Kasse vor dem Vormerken");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Rules

    // Katalog, Hofrat, Wegweiser, Hofausbau und ein Spielstand aus 0.2.0.14 ohne Räucherkammer.
    static void Catalog(){  // ↳ Karten und Altbestand.
        var register=ResourceRegister.Entries(Valley.Library,Valley.Content);  // ↳ Ressourcenregister des Spiels.
        ResourceEntry Card(string id)=>register.Single(e=>e.Id==id);  // ↳ Eine Karte nach Kennung.
        Check(Card("bau."+Smokery.Kind).Level>=6,"Baukarte");  // ↳ Planbar, spielbar und getestet.
        foreach(var g in Smokery.Goods){  // ↳ Jede Räucherware.
            var c=Card("ware."+g.Key);var good=Valley.Content.Goods[g.Key];  // ↳ Karte und Ware.
            Check(c.Level>=6&&c.Origins.SequenceEqual(["Räucherkammer"])&&c.Sinks.Contains("Markt")&&c.Sinks.Contains("Abnehmer")&&  // ↳ Herkunft Kammer, Absatz Markt und Abnehmer.
                good is {Family:"Räucherfisch",Yield:Smokery.MaxFish,WeeklyDemand:true}&&good.Base>Valley.Content.Goods[g.Fish].Base+Smokery.Chips&&  // ↳ Mehr wert als Fisch und Späne.
                Valley.Content.Buyers[g.Buyer].Wants.Contains(g.Key)&&Valley.ShelfLife(g.Key)==Smokery.Keep&&Valley.ShelfLife(g.Fish)<Smokery.Keep,"Karte "+g.Name);  // ↳ Gasthaus oder Wochenmarkt fragt, längere Frist als der Fisch.
        }  // ↳ Ende der Räucherwaren.
        var v=Valley.Create(61);v.F.Money=100;  // ↳ Hof ohne Räucherkammer und mit zu wenig Geld.
        Opportunity Way(Valley x)=>x.Possibilities().Single(o=>o.Key==Smokery.Kind);  // ↳ Eintrag im Hofrat.
        Check(Way(v) is {Go:Destination.Build,Plan:Smokery.Kind,Link:"Standort planen",Block:"Räucherkammer fehlt. Für den Grundpreis fehlen 45,00 €."},"Hofrat ohne Räucherkammer");  // ↳ Der Weg führt zur Planung.
        v.F.Money=500;int id=Room(v);  // ↳ Kammer gebaut.
        Check(Way(v) is {Go:Destination.Fish,Link:"Räucherkammer öffnen",Block:""}&&Way(v).Site==id,"Hofrat mit Räucherkammer");  // ↳ Der Weg führt ins Fenster der Kammer.
        Check(Chronicle.Facility(Smokery.Kind)&&Explanation.All.ContainsKey(Smokery.Kind)&&v.HonourTracks().Single(t=>t.Track.Key=="ausbau").Track.Limit==12,"Hofausbau und Wegweiser");  // ↳ Zwölfte Anlage, eigenes Thema im Wegweiser.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(Smokery.Goods.All(g=>old.F.Market.ContainsKey(g.Key)&&old.F.House[g.Key].Sum()==0)&&old.S.Sites.All(b=>b.Kind!=Smokery.Kind)&&Reload(old).F.Money==old.F.Money,"Altbestand");  // ↳ Leere Preise und Plätze, keine Kammer.
        Console.WriteLine("OK RÄUCHERKARTEN · neun Räucherwaren spielbar mit Herkunft Räucherkammer und Absatz an Markt und Abnehmer, Hofrat mit Planung und Fenster, Wegweiser, zwölfte Anlage im Hofausbau, Altstand 0.2.0.14 ohne Räucherkammer");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Catalog

    public static void Run(){  // ↳ Alle Proben der Räucherkammer.
        Start();  // ↳ Vom Fang zum verkauften Räucherfisch, danach die übrigen Fischarten.
        Rules();  // ↳ Spielstand, Kasse und Zeit.
        Catalog();  // ↳ Karten, Hofrat und Altbestand.
        Console.WriteLine($"OK TESTNACHWEIS RÄUCHERKAMMER · {Proven.Settle(ContentProof.Smoke)} Katalogkarten mit Bau, Räuchern, Frist, Verkauf und Laden");  // ↳ Vergleicht Nachweis und Durchlauf der Räucherkammer.
    }  // ↳ Ende von Run
}  // ↳ Ende von SmokeryTests
