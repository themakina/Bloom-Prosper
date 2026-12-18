using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Dauerregen. Eine erzwungene Regenfolge prüft jedes Glied gegen einen Vergleichshof
// mit abgeschalteter Regel. Die Mehrjahresprüfung beider Wetterketten steht in ChainTests.
public static class WetTests  // ↳ Definiert die Klasse WetTests
{  // ↳ Beginn von WetTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dauerregen · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)  // ↳ Definiert Reload mit Rückgabetyp Valley
    {  // ↳ Beginn von Reload
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        var copy=ValleyStore.Decode(data);  // ↳ Initialisiert copy mit ValleyStore.Decode(data)
        Check(data.SequenceEqual(ValleyStore.Encode(copy)),$"Tag {v.F.Day} · Spielstand nach dem Laden verändert");  // ↳ Prüft data.SequenceEqual(ValleyStore…
        return copy;  // ↳ Liefert copy
    }  // ↳ Ende von Reload
    static Tile Bed(Valley v,Cell c)=>v.F.Find(v.At(c)!.Id)!;  // ↳ Bed liefert v.F.Find(v.At(c)!.Id)!
    static bool Perishable(string crop)=>Valley.ShelfLife(crop)<=5;  // ↳ Perishable liefert Valley.ShelfLife(crop)<=5
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.ContainsKey(good)?(Valley.ShelfLife(good)<=5?150:Valley.ShelfLife(good)<=9?100:50):  // ↳ Sensitivity liefert je nach Valley.Atlas.Profiles… entweder (Valley.ShelfLife… oder Valley.Content…
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;  // ↳ Ruft Valley.Content.Recipe mit good auf
    // Unabhängig nachgerechnet: Stufen, die ein Beet verträgt.
    static int Stages(SoilKind kind,bool compact,bool perishable,bool drained)=>  // ↳ Stages liefert den kleineren Wert aus (3,Math.Max(0,(kind==SoilKind.Sand?2:kind=…
        Math.Min(3,Math.Max(0,(kind==SoilKind.Sand?2:kind==SoilKind.Ton?0:1)-(compact?1:0)-(perishable?1:0))+(drained?2:0));  // ↳ Ruft Math.Min auf
    static (int Missing,int Grade) Toll(int rule,int rot)=>rule switch{  // ↳ Toll liefert den passenden Fall für rule
        1=>(rot>=4?1:0,rot>=2?-1:0),  // ↳ Für 1 gilt (rot>=4?1:0,rot>=2?-1:0)
        2=>(rot>=5?2:rot>=3?1:0,rot>=2?-1:0),  // ↳ Für 2 gilt (rot>=5?2:rot>=3?1:0,rot>=2?-1:0)
        3=>(rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0),  // ↳ Für 3 gilt (rot>=6?3:rot>=4?2:rot>=2?1:0,rot>=1?-1:0)
        _=>(0,0)};  // ↳ Für _ gilt (0,0)

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        Untouched();  // ↳ Ruft Untouched auf
        Links();  // ↳ Ruft Links auf
        Binding();  // ↳ Ruft Binding auf
        Combined();  // ↳ Ruft Combined auf
    }  // ↳ Ende von Run

    static int DrySensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Root<=1?150:p.Root==2?100:50):  // ↳ DrySensitivity liefert je nach Valley.Atlas.Profiles… entweder (p.Root<=1?150:p… oder Valley.Content…
        Valley.Content.Recipe(good)?DrySensitivity(Valley.Content.Goods[good].Input)/2:0;  // ↳ Ruft Valley.Content.Recipe mit good auf

    // Fünf Regentage, eine Dürre und wieder fünf Regentage: Beide Lücken stehen nebeneinander und jede wirkt auf
    // die Waren, die ihr zuerst fehlen.
    static void Combined()  // ↳ Definiert die Aktion Combined
    {  // ↳ Beginn von Combined
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Check(v.SetDryRule(3).Ok&&v.SetWetRule(3).Ok,"Regeln");  // ↳ Prüft „Regeln“
        int dry=0,wet=0,soak=0,days=0,top=0,both=0,most=0;  // ↳ Legt dry, wet, soak, days, top, both, most vom Typ int an
        string[] heads=new string[4];  // ↳ Initialisiert heads mit new string[4]
        for(int day=1;day<=28;day++){  // ↳ Wiederholt den Schritt, solange day<=28
            bool wanted=day is <=5 or (>=19 and <=23);  // ↳ Initialisiert wanted mit day is <=5 or (>=19 and <=23)
            v.F.Forecast=wanted?"rain":day<19?"sun":"cloud";  // ↳ Setzt v.F.Forecast auf je nach wanted entweder "rain" oder day<19?"sun":"clo…
            Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            bool rain=v.F.Weather=="rain";  // ↳ Initialisiert rain mit v.F.Weather=="rain"
            Check(rain==wanted,"Wetterfolge");  // ↳ Prüft „Wetterfolge“
            days=rain?0:days+1;  // ↳ Setzt days auf je nach rain entweder 0 oder days+1
            int stage=DryLedger.StageOf(days);  // ↳ Initialisiert stage mit DryLedger.StageOf(days)
            dry=stage>=2?Math.Min(45,dry+3*stage):Math.Max(0,dry-3);  // ↳ Setzt dry auf je nach stage>=2 entweder Math.Min(45,dry… oder Math.Max(0,dry-3)
            soak=Math.Clamp(soak+(rain?3:-2),0,11);  // ↳ Setzt soak auf den begrenzten Wert aus (soak+(rain?3:-2),0,11)
            int level=soak<5?0:soak<8?1:soak<11?2:3;  // ↳ Initialisiert level mit je nach soak<5 entweder 0 oder soak<8?1:soak<11?…
            wet=level>=2?Math.Min(45,wet+3*level):Math.Max(0,wet-3);  // ↳ Setzt wet auf je nach level>=2 entweder Math.Min(45,wet… oder Math.Max(0,wet-3)
            Check(v.DryStage==stage&&v.WetStage==level&&v.S.Dry!.Gap==dry&&v.S.Wet!.Gap==wet&&v.RegionalShortage==Math.Min(45,dry+wet)&&(stage==0||level==0),  // ↳ Prüft v.DryStage==stage&&v.WetStage=…
                $"Tag {v.F.Day} · Trockenheit {v.DryStage}/{stage} mit {v.S.Dry!.Gap}/{dry} %, Nässe {v.WetStage}/{level} mit {v.S.Wet!.Gap}/{wet} %");  // ↳ Übergibt $"Tag {v.F.Day} · Trockenheit {v…
            foreach(var k in Valley.Content.Goods.Keys){  // ↳ Verarbeitet jedes k aus Valley.Content.Goods.Keys
                int extra=Math.Min(67,dry*DrySensitivity(k)/100+wet*Sensitivity(k)/100);  // ↳ Initialisiert extra mit den kleineren Wert aus (67,dry*DrySensitivity(k)/100…
                Check(v.Scarcity(k)==extra,$"Tag {v.F.Day} · Aufschlag {k} {v.Scarcity(k)}/{extra}");  // ↳ Prüft v.Scarcity(k)==extra
                top=Math.Max(top,extra);  // ↳ Setzt top auf den größeren Wert aus (top,extra)
            }  // ↳ Ende von Schleife über Valley.Content.Goods.Keys
            if(dry>0&&wet>0){both++;most=Math.Max(most,dry+wet);}  // ↳ Führt den Zweig aus, wenn dry>0&&wet>0
            // Talbote: Eine laufende Trockenperiode oder ein laufender Dauerregen steht vorn, sonst die größere Lücke.
            // Trockene oder nasse Tage wiegen wie eine Lücke von 10 %.
            string head=v.ChainHeadline(),first=v.Edition().First();  // ↳ Legt head, first vom Typ string an
            bool dryLine=stage>0||dry>0||v.WellYield<100,wetLine=level>0||wet>0;  // ↳ Legt dryLine, wetLine vom Typ bool an
            int ds=stage>=2?100+stage:stage==1?Math.Max(dry,10):Math.Max(dry,1),ws=level>=2?100+level:level==1?Math.Max(wet,10):Math.Max(wet,1);  // ↳ Legt ds, ws vom Typ int an
            string dryHead=stage>0?Valley.DryStageName(stage):"Nach der Trockenheit",wetHead=level>0?Valley.WetStageName(level):"Nach dem Dauerregen";  // ↳ Legt dryHead, wetHead vom Typ string an
            string expected=!dryLine&&!wetLine?"":!wetLine?dryHead:!dryLine?wetHead:ws>ds||ws==ds&&level>0?wetHead:dryHead;  // ↳ Initialisiert expected mit je nach !dryLine&&!wetLine entweder "" oder !wetLine?dryHead:…
            Check((expected==""?head=="":head.StartsWith(expected,StringComparison.Ordinal))&&(head==""||first==head),$"Tag {v.F.Day} · Talbote {head} · erwartet {expected}");  // ↳ Prüft (expected==""?head=="":head…
            int kind=head==""?-1:head.StartsWith("Nach dem Dauerregen",StringComparison.Ordinal)?2:head.StartsWith("Nach der Trockenheit",StringComparison.Ordinal)?3:level>0?0:1;  // ↳ Initialisiert kind mit je nach head=="" entweder -1 oder head.StartsWith…
            if(kind>=0)heads[kind]??=head;  // ↳ Setzt heads[kind] nur dann auf head, wenn der Wert fehlt, falls kind>=0
            if(day%9==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls day%9==0
        }  // ↳ Ende von Zählschleife
        Check(both>=8&&most>45&&top==67&&heads.All(h=>h!=null),$"Beide Lücken zugleich an {both} Tagen, zusammen bis {most} %, Aufschlag bis {top} % · {string.Join(" / ",heads)}");  // ↳ Prüft both>=8&&most>45&&top==67&&heads…
        Console.WriteLine($"OK WETTERKETTEN ZUSAMMEN · 5 Regentage, Dürre und wieder 5 Regentage auf Stufe Stark · beide Lücken an {both} Tagen zugleich, im Tal zusammen höchstens −45 %, Aufschlag je Ware höchstens +{top} % · "+  // ↳ Gibt $"OK WETTERKETTEN ZUSAMMEN · 5… aus
            $"Talbote nennt je Tag die gewichtigere Lage: {string.Join(" / ",heads.Select(h=>h.Split(" · ")[0]))}");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Combined

    // Eine zugesagte Übergabe behält ihren Preis: Während des Verkaufs lässt sich die Regel nicht umstellen.
    static void Binding()  // ↳ Definiert die Aktion Binding
    {  // ↳ Beginn von Binding
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=350;  // ↳ Setzt v.F.Money auf 350
        Check(v.Build("stand",new(0,5)).Ok&&v.SetDryRule(0).Ok&&v.SetWetRule(2).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        for(int i=0;i<4;i++){v.F.Forecast="rain";Check(v.Finish().Ok,"Regentag");}  // ↳ Wiederholt den Schritt, solange i<4
        Check(v.WetStage==3&&v.RegionalShortage==10&&v.Scarcity("lettuce")==15,$"Lücke {v.RegionalShortage} bei Stufe {v.WetStage}");  // ↳ Prüft v.WetStage==3&&v…
        WorldDecisionTests.Stock(v,"lettuce",1);  // ↳ Ruft Stock auf
        const int person=2;  // ↳ Initialisiert person mit 2
        var bid=v.Bids(stand,"lettuce",1,1,0).Single(x=>x.Person==person);  // ↳ Initialisiert bid mit den eindeutigen Treffer aus v.Bids(stand,"lettuce",1,1,0…
        var deal=v.PersonalOffer(stand,"lettuce",1,1,false,bid.Limit,person);  // ↳ Initialisiert deal mit v.PersonalOffer(stand,"lettuce",1,1,false…
        Check(deal!=null&&v.Ship(deal).Ok&&v.Selling,"Zusage am Hofstand");  // ↳ Prüft „Zusage am Hofstand“
        var held=ValleyStore.Encode(v);  // ↳ Initialisiert held mit ValleyStore.Encode(v)
        Check(!v.SetWetRule(0).Ok&&!v.SetWetRule(3).Ok&&held.SequenceEqual(ValleyStore.Encode(v))&&Reload(v).WetRule==2,"Preisbindung während der Zusage");  // ↳ Prüft „Preisbindung während der Zusage“
        // Eine Vorgabe für beide Wetterregeln gilt ganz oder gar nicht: Die freie Trockenregel bleibt stehen, solange der Dauerregen gebunden ist.
        Check(v.LeadingChain=="wet"&&v.SetDryRule(0).Ok&&!v.SetChainRules(2,0,1).Ok&&!v.SetChainRules(0,3,1).Ok&&!v.SetChainRules(2,4,1).Ok&&  // ↳ Prüft „Vorgabe während der Zusage“
            v.DryRule==0&&v.WetRule==2&&held.SequenceEqual(ValleyStore.Encode(v)),"Vorgabe während der Zusage");  // ↳ Verknüpft die Teilausdrücke mit ==
        WorldDecisionTests.Drain(v);  // ↳ Ruft Drain mit v auf
        Check(!v.Selling&&v.SetWetRule(0).Ok&&v.RegionalShortage==0&&v.SetWetRule(2).Ok&&v.RegionalShortage==10,"Regelwechsel nach der Übergabe");  // ↳ Prüft „Regelwechsel nach der Übergabe“
        var later=Reload(v);  // ↳ Initialisiert later mit Reload(v)
        Check(later.SetChainRules(2,3,1).Ok&&later.DryRule==2&&later.WetRule==3&&Reload(later).WetRule==3&&later.SetChainRules(0,0,0).Ok&&later.RegionalShortage==0,"Vorgabe nach der Übergabe");  // ↳ Prüft „Vorgabe nach der Übergabe“
        Console.WriteLine($"OK DAUERREGEN ZUSAGE · Salat +{v.Scarcity("lettuce")} % am Hofstand zugesagt, Regel bis zur Übergabe gesperrt, danach frei");  // ↳ Gibt $"OK DAUERREGEN ZUSAGE · Salat… aus
    }  // ↳ Ende von Binding

    // Lesen, Vorschau und Beschreibung dürfen weder ein Hauptbuch anlegen noch den Spielstand ändern.
    static void Untouched()  // ↳ Definiert die Aktion Untouched
    {  // ↳ Beginn von Untouched
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        Check(v.S.Wet==null&&v.WetRule==1&&v.WetStage==0&&v.Soak==0&&v.WetDays==0&&v.WetHistory.Count==0&&v.DrainagePaid==0&&!v.WetAftermath,"Ausgangslage");  // ↳ Prüft „Ausgangslage“
        var chain=v.WetChain();  // ↳ Initialisiert chain mit v.WetChain()
        Check(v.Chains().Count==5&&v.Chains()[0].Key=="drought"&&v.Chains()[1].Key=="wet"&&v.Chains()[2].Key=="frost"&&v.Chains()[3].Key=="heat"&&v.Chains()[4].Key=="downpour"&&chain.Links.Count==12&&chain.Stage==0&&  // ↳ Prüft „Ruhige Kette“
            chain.Links.All(l=>l.Level==0&&l.Title!=""&&l.Value!=""&&l.Figure!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""),"Ruhige Kette");  // ↳ Ruft chain.Links.All auf
        Check(string.Join(",",chain.Links.Select(l=>l.Key))=="weather,ground,roots,drain,rot,grade,yield,supply,price,mood,profit,relations","Reihenfolge der Glieder");  // ↳ Prüft „Reihenfolge der Glieder“
        Check(!v.DrainOffer(1).Ok&&!v.LayDrainage(1).Ok&&v.WetHeadline()==""&&v.ChainHeadline()==""&&v.Scarcity("lettuce")==0&&v.WetResult()==(0,0,0),"Vorschau ohne Beet und ohne Regen");  // ↳ Prüft „Vorschau ohne Beet und ohne Regen“
        Check(v.LeadingChain=="drought"&&v.Chain("wet").Key=="wet"&&v.Chain("drought").Key=="drought"&&v.Chain("frost").Key=="frost"&&v.Chain("").Key=="drought"&&  // ↳ Prüft „Ketten nach Namen und Vorgabe ohne Änderung“
            v.SetChainRules(DryLedger.DefaultRule,WetLedger.DefaultRule,FrostLedger.DefaultRule).Ok&&!v.SetChainRules(4,0,0).Ok&&!v.SetChainRules(0,-1,0).Ok&&!v.SetChainRules(0,0,4).Ok,  // ↳ Ruft v.SetChainRules auf
            "Ketten nach Namen und Vorgabe ohne Änderung");  // ↳ Übergibt "Ketten nach Namen und Vorgabe ohne…
        Check(v.S.Wet==null&&v.S.Dry==null&&v.S.Frost==null&&saved.SequenceEqual(ValleyStore.Encode(v)),"Nur lesen verändert den Hof");  // ↳ Prüft „Nur lesen verändert den Hof“
        Check(v.SetWetRule(1).Ok&&v.S.Wet==null&&!v.SetWetRule(4).Ok&&!v.SetWetRule(-1).Ok,"Regelgrenzen");  // ↳ Prüft „Regelgrenzen“
        Check(v.SetWetRule(3).Ok&&v.WetRule==3&&Reload(v).WetRule==3&&v.SetWetRule(0).Ok&&Reload(v).WetRule==0&&v.DryRule==1,"Regel bleibt gespeichert");  // ↳ Prüft „Regel bleibt gespeichert“
        void Broken(Action<WetLedger> edit,string what){  // ↳ Definiert die lokale Funktion Broken
            var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
            edit(copy.S.Wet!);  // ↳ Ruft edit mit copy.S.Wet! auf
            try{ValleyStore.Encode(copy);Check(false,"Beschädigtes Hauptbuch gespeichert · "+what);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        }  // ↳ Ende von Broken
        Broken(w=>w.Soak=12,"Nässe");Broken(w=>w.Days=1,"Tage ohne Stufe");Broken(w=>{w.Soak=5;},"Stufe ohne Tage");  // ↳ Ruft Broken auf
        Broken(w=>w.Shortage=46,"Angebot");Broken(w=>w.Rule=4,"Regel");Broken(w=>w.Peak=4,"Höchststufe");  // ↳ Ruft Broken auf
        Broken(w=>w.Drained.AddRange([1,1]),"doppelte Drainage");Broken(w=>w.Drained.Add(v.F.Next),"fremde Drainage");  // ↳ Ruft Broken auf
        Broken(w=>w.Paid=.001m,"Kosten");Broken(w=>w.Risen=v.F.Day+1,"Stufentag");  // ↳ Ruft Broken auf
        Broken(w=>w.Past.Add(new(1,3,1,0,0,0,0)),"Verlauf");Broken(w=>w.Rot=-1,"Fäulnisnächte");  // ↳ Ruft Broken auf
    }  // ↳ Ende von Untouched

    // Erzwungene Wetterfolge: fünf Regentage bis „Land unter“, danach Wolken und Sonne bis zur Erholung.
    static void Links()  // ↳ Definiert die Aktion Links
    {  // ↳ Beginn von Links
        const int rule=2;  // ↳ Initialisiert rule mit 2
        Valley a=null!,b=null!;  // ↳ Legt a, b vom Typ Valley an
        Cell clay=default,wall=default,loam=default,sand=default,leaf=default;  // ↳ Legt clay, wall, loam, sand, leaf vom Typ Cell an
        // Der Hof braucht Ton, Lehm oder Humus und Sand auf eigenem Land. Nicht jeder Startwert hat alle drei.
        uint seed=0;  // ↳ Initialisiert seed mit 0
        foreach(uint candidate in new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10,11,12}){  // ↳ Verarbeitet jedes candidate aus new uint[]{263,9331,1,2,3,4,5,6,7,8,9,10…
            var probe=Valley.Create(candidate);  // ↳ Initialisiert probe mit Valley.Create(candidate)
            List<(Cell At,SoilKind Kind)> land=[];  // ↳ Initialisiert land mit []
            for(int z=-12;z<=12;z+=2)for(int x=-12;x<=12;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12
                var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(c.Inside&&probe.Order("hoe",c) is {Ok:true} r){Work(probe,r);land.Add((c,ClimateGrid.GroundAt(probe.S.Seed,c)));}  // ↳ Führt den Zweig aus, wenn c.Inside&&probe.Order("hoe",c) is…
                if(land.Count>=40)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls land.Count>=40
            }  // ↳ Ende von Zählschleife
            var heavy=land.Where(p=>p.Kind==SoilKind.Ton).Select(p=>p.At).Take(2).ToList();  // ↳ Initialisiert heavy mit eine Liste aus land.Where(p=>p.Kind==SoilKind.Ton).Select…
            var medium=land.Where(p=>p.Kind is SoilKind.Lehm or SoilKind.Humus).Select(p=>p.At).Take(2).ToList();  // ↳ Initialisiert medium mit eine Liste aus land.Where(p=>p.Kind is SoilKind.Lehm or…
            var light=land.Where(p=>p.Kind==SoilKind.Sand).Select(p=>p.At).Take(1).ToList();  // ↳ Initialisiert light mit eine Liste aus land.Where(p=>p.Kind==SoilKind.Sand)…
            if(heavy.Count<2||medium.Count<2||light.Count<1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls heavy.Count<2||medium.Count<2||light…
            seed=candidate;clay=heavy[0];wall=heavy[1];loam=medium[0];leaf=medium[1];sand=light[0];  // ↳ Setzt seed auf candidate
            break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
        }  // ↳ Ende von Schleife über new uint[]{263,9331,1,2,3,4…
        Check(seed!=0,"Kein Hof mit Ton, Lehm und Sand gefunden");  // ↳ Prüft „Kein Hof mit Ton, Lehm und Sand gefunden“
        a=Valley.Create(seed);b=Valley.Create(seed);  // ↳ Setzt a auf Valley.Create(seed)
        a.F.Money=b.F.Money=400;  // ↳ Setzt a.F.Money auf b.F.Money=400
        Check(a.SetDryRule(0).Ok&&b.SetDryRule(0).Ok&&a.SetWetRule(rule).Ok&&b.SetWetRule(0).Ok&&a.SetFrostRule(0).Ok&&b.SetFrostRule(0).Ok,"Regel");  // ↳ Prüft „Regel“
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}  // ↳ Definiert die lokale Funktion Both
        var cells=new[]{clay,wall,loam,sand,leaf};  // ↳ Initialisiert cells mit new[]{clay,wall,loam,sand,leaf}
        string[] crops=["carrot","tomato","carrot","carrot","lettuce"];  // ↳ Initialisiert crops mit ["carrot","tomato","carrot","carrot"…
        foreach(var c in cells)Both(v=>v.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells
        for(int i=0;i<cells.Length;i++){  // ↳ Wiederholt den Schritt, solange i<cells.Length
            var c=cells[i];string crop=crops[i];  // ↳ Initialisiert c mit cells[i]
            Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));Both(v=>v.Order("water",c));  // ↳ Ruft Both mit v=>v.Buy(crop) auf
        }  // ↳ Ende von Zählschleife
        SoilKind Kind(Cell c)=>ClimateGrid.GroundAt(a.S.Seed,c);  // ↳ Definiert die lokale Funktion Kind
        Check(Kind(clay)==SoilKind.Ton&&Kind(wall)==SoilKind.Ton&&Kind(sand)==SoilKind.Sand&&Kind(loam) is SoilKind.Lehm or SoilKind.Humus&&  // ↳ Prüft „Bodenarten, Haltbarkeit und Ertrag laut Katalog“
            Kind(leaf) is SoilKind.Lehm or SoilKind.Humus&&!Perishable("carrot")&&Perishable("lettuce")&&Perishable("tomato")&&  // ↳ Ruft Kind mit leaf auf
            Planting.For(Bed(a,wall)).Yield>=2&&a.BedSoil(Bed(a,clay))=="Ton"&&a.BedSoil(Bed(a,sand))=="Sand"&&a.BedSoil(Bed(a,loam)) is "Lehm" or "Humus","Bodenarten, Haltbarkeit und Ertrag laut Katalog");  // ↳ Verknüpft die Teilausdrücke mit >=
        HashSet<Cell> drained=[];  // ↳ Initialisiert drained mit []
        int Expect(Cell c)=>Stages(Kind(c),a.FloraAt(c).Compaction>74,Perishable(Bed(a,c).Crop),drained.Contains(c));  // ↳ Definiert die lokale Funktion Expect
        Check(cells.All(c=>a.DrainageOf(Bed(a,c))==Expect(c)&&b.DrainageOf(Bed(b,c))==Expect(c))&&Expect(clay)==0&&Expect(wall)==0&&Expect(loam)==1&&Expect(sand)==2&&Expect(leaf)==0,  // ↳ Prüft cells.All(c=>a.DrainageOf(Bed(a…
            $"Verträglichkeit {string.Join(",",cells.Select(c=>a.DrainageOf(Bed(a,c))))}");  // ↳ Übergibt $"Verträglichkeit {string.Join(",",cells…

        // Tag 2 Sonne, Tag 3 bis 7 Regen, Tag 8 Wolken, danach Sonne.
        string Sky(int day)=>day is >=3 and <=7?"rain":day==8?"cloud":"sun";  // ↳ Definiert die lokale Funktion Sky
        int soak=0,stage=0,spell=0,peak=0,gap=0,most=0,notes=0,nights=0,start=0;  // ↳ Legt soak, stage, spell, peak, gap, most, notes, nights, start vom Typ int an
        int[] trust=[0,0,0,0];  // ↳ Initialisiert trust mit [0,0,0,0]
        Dictionary<Cell,int> rot=cells.ToDictionary(c=>c,_=>0);  // ↳ Initialisiert rot mit cells.ToDictionary(c=>c,_=>0)
        bool bought=false,demand=false,switched=false;  // ↳ Legt bought, demand, switched vom Typ bool an
        decimal paid=0;  // ↳ Initialisiert paid mit 0
        a.BeginObserving();b.BeginObserving();  // ↳ Ruft a.BeginObserving auf
        for(int day=1;day<=16;day++){  // ↳ Wiederholt den Schritt, solange day<=16
            Check(a.F.Day==day&&b.F.Day==day,"Kalender");  // ↳ Prüft „Kalender“
            // Beide Höfe gießen gleich. An Regentagen versorgt der Regen das Freiland.
            foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
                if(Bed(a,c).Crop!=""&&!Bed(a,c).Ready&&a.S.Water.Need(Bed(a,c))>0&&a.F.Weather!="rain"){  // ↳ Führt den Zweig aus, wenn Bed(a,c).Crop!=""&&!Bed(a,c).Ready&&a.S…
                    Work(a,a.Order("water",c));Work(b,b.Order("water",c));  // ↳ Ruft Work auf
                }  // ↳ Ende von Bedingung Bed(a,c).Crop!=""&&!Bed(a,c)…
            }  // ↳ Ende von Schleife über cells

            // Glied 1: Zählung, Stufe und Sichtbarkeit in Hofpost und Talbote.
            a.Observe();b.Observe();  // ↳ Ruft a.Observe auf
            Check(a.Soak==soak&&b.Soak==soak&&a.WetStage==stage&&b.WetStage==stage&&a.WetDays==spell&&b.WetDays==spell,  // ↳ Prüft a.Soak==soak&&b.Soak==soak&&a…
                $"Tag {day} · Nässe {a.Soak}/{soak} Stufe {a.WetStage}/{stage} Tage {a.WetDays}/{spell}");  // ↳ Übergibt $"Tag {day} · Nässe {a.Soak}/{soak} Stufe…
            if(stage>0&&a.S.Wet!.Risen==day){  // ↳ Führt den Zweig aus, wenn stage>0&&a.S.Wet!.Risen==day
                notes++;  // ↳ Erhöht notes um eins
                Check(a.Notices.First(n=>n.Path=="chain") is {Kind:BulletinKind.Supply} note&&note.Day==day&&  // ↳ Prüft a.Notices.First(n=>n.Path=…
                    note.Text.StartsWith(Valley.WetStageName(stage),StringComparison.Ordinal),$"Tag {day} · Hofpost zur neuen Stufe");  // ↳ Ruft note.Text.StartsWith auf
            }  // ↳ Ende von Bedingung stage>0&&a.S.Wet!.Risen==day
            Check(a.Notices.Count(n=>n.Path=="chain")==notes&&b.Notices.All(n=>n.Path!="chain"),$"Tag {day} · {a.Notices.Count(n=>n.Path=="chain")} statt {notes} Meldungen");  // ↳ Prüft a.Notices.Count(n=>n.Path=…
            string head=a.WetHeadline();  // ↳ Initialisiert head mit a.WetHeadline()
            var paper=a.Edition().ToList();  // ↳ Initialisiert paper mit eine Liste aus a.Edition()
            // Ohne Regel Trockenperioden bleibt deren Zeile bloße Zählung. Sie erscheint erst, wenn die Nässe nichts mehr zu melden hat.
            Check((stage>0)==head.StartsWith(Valley.WetStageName(stage),StringComparison.Ordinal)&&a.ChainHeadline()==(head!=""?head:a.DryHeadline())&&paper.Count<=4&&(head==""||paper[0]==head)&&  // ↳ Prüft (stage>0)==head.StartsWith…
                a.Possibilities().Single(o=>o.Key=="chain") is {Ready:true} way&&(head==""||way.Detail.StartsWith(head,StringComparison.Ordinal)),$"Tag {day} · Talbote und Einstieg · {head}");  // ↳ Ruft a.Possibilities().Single mit o=>o.Key=="chain" auf
            Check(b.WetHeadline()==(stage>0?$"{Valley.WetStageName(stage)} · Tag {spell} der Nässe":"")&&b.Edition().Count()<=4,$"Tag {day} · Talbote ohne Regel");  // ↳ Prüft b.WetHeadline()==…
            var chain=a.WetChain();  // ↳ Initialisiert chain mit a.WetChain()
            Check(chain.Stage==stage&&chain.Links[0].Level==stage&&b.WetChain() is {Stage:0} calm&&calm.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),$"Tag {day} · Kette {chain.Stage}");  // ↳ Prüft chain.Stage==stage&&chain.Links…

            // Glied 3 und 4: Staunässe nach Bodenart, Drainage mit gleicher Vorschau und Buchung.
            foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
                bool logged=stage>Expect(c)&&a.Game.Moisture(Bed(a,c))>=93;  // ↳ Initialisiert logged mit stage>Expect(c)&&a.Game.Moisture(Bed(a,c)…
                Check(a.Waterlogged(Bed(a,c))==logged&&!b.Waterlogged(Bed(b,c))&&a.DrainageOf(Bed(a,c))==Expect(c),$"Tag {day} · Staunässe {c}");  // ↳ Prüft a.Waterlogged(Bed(a,c))=…
            }  // ↳ Ende von Schleife über cells
            if(stage==2&&!bought){  // ↳ Führt den Zweig aus, wenn stage==2&&!bought
                int room=cells.Length;  // ↳ Initialisiert room mit cells.Length
                var offer=a.DrainOffer(1);  // ↳ Initialisiert offer mit a.DrainOffer(1)
                // Das gefährdetste Beet zuerst: geringste Verträglichkeit, dann die kleinste Nummer.
                int first=cells.OrderBy(Expect).ThenBy(c=>Bed(a,c).Id).Select(c=>Bed(a,c).Id).First();  // ↳ Initialisiert first mit cells.OrderBy(Expect).ThenBy(c=>Bed(a,c)…
                Check(offer is {Ok:true,Cost:8,Room:5}&&offer.Sites.Single()==first&&!b.DrainOffer(1).Ok&&!b.LayDrainage(1).Ok,$"Tag {day} · Angebot {offer.Reason} {offer.Room}");  // ↳ Prüft offer is {Ok:true,Cost:8…
                decimal money=a.F.Money;  // ↳ Initialisiert money mit a.F.Money
                Check(!a.LayDrainage(room+1).Ok&&!a.LayDrainage(0).Ok&&a.F.Money==money&&a.DrainagePaid==0,"Übergroßer Auftrag");  // ↳ Prüft „Übergroßer Auftrag“
                // Ein veraltetes Angebot wird nicht gebucht: Die Kasse hat sich seit der Prüfung geändert.
                var stale=Reload(a);  // ↳ Initialisiert stale mit Reload(a)
                var old=stale.DrainOffer(1);  // ↳ Initialisiert old mit stale.DrainOffer(1)
                stale.F.Money-=1;  // ↳ Zieht 1 von stale.F.Money ab
                Check(!stale.ConfirmDrainage(old).Ok&&stale.DrainagePaid==0&&!stale.Drained(first)&&!stale.ConfirmDrainage(null!).Ok,"Veraltetes Angebot");  // ↳ Prüft „Veraltetes Angebot“
                Check(a.ConfirmDrainage(offer).Ok&&a.F.Money==money-8&&a.F.Log.Expense["Drainage"]==8&&a.DrainagePaid==8&&a.Drained(first)&&a.DrainOffer(1).Room==room-1,"Drainage gebucht");  // ↳ Prüft „Drainage gebucht“
                var once=ValleyStore.Encode(a);  // ↳ Initialisiert once mit ValleyStore.Encode(a)
                Check(!a.ConfirmDrainage(offer).Ok&&once.SequenceEqual(ValleyStore.Encode(a)),"Zweiter Klick bucht nicht noch einmal");  // ↳ Prüft „Zweiter Klick bucht nicht noch einmal“
                var target=cells.Single(c=>Bed(a,c).Id==first);  // ↳ Initialisiert target mit den eindeutigen Treffer aus cells
                drained.Add(target);  // ↳ Ergänzt target in drained
                Check(a.DrainageOf(Bed(a,target))==2&&!a.Waterlogged(Bed(a,target))&&Reload(a).Drained(first)&&!a.Drained(Bed(a,sand).Id),"Drainage wirkt und bleibt gespeichert");  // ↳ Prüft „Drainage wirkt und bleibt gespeichert“
                paid=8;bought=true;  // ↳ Setzt paid auf 8
            }  // ↳ Ende von Bedingung stage==2&&!bought

            // Glied 8 und 9: Angebot, Bedarf und Preise gegen den Vergleichshof.
            Check(a.RegionalShortage==gap&&b.RegionalShortage==0&&a.TightSupply==(gap>=DryLedger.Tight),$"Tag {day} · Angebot {a.RegionalShortage}/{gap}");  // ↳ Prüft a.RegionalShortage==gap&&b…
            foreach(var k in Valley.Content.Goods.Keys){  // ↳ Verarbeitet jedes k aus Valley.Content.Goods.Keys
                int extra=gap*Sensitivity(k)/100;  // ↳ Initialisiert extra mit gap*Sensitivity(k)/100
                Check(a.Scarcity(k)==extra&&b.Scarcity(k)==0,$"Tag {day} · Aufschlag {k} {a.Scarcity(k)}/{extra}");  // ↳ Prüft a.Scarcity(k)==extra&&b.Scarcity…
                decimal low=b.Game.Price(k),high=a.Game.Price(k);  // ↳ Legt low, high vom Typ decimal an
                Check(Math.Abs(high-low*(100+extra)/100)<=.011m&&(extra>0?high>low:high==low),$"Tag {day} · Preis {k} {low} → {high} bei +{extra} %");  // ↳ Prüft Math.Abs(high-low*(100+extra…
            }  // ↳ Ende von Schleife über Valley.Content.Goods.Keys
            if(gap>=DryLedger.Scarce){  // ↳ Führt den Zweig aus, wenn gap>=DryLedger.Scarce
                Check(Enumerable.Range(2,4).All(id=>a.Demand(id)==b.Demand(id)+1),$"Tag {day} · Mehrbedarf");  // ↳ Prüft Enumerable.Range(2,4).All(id=>a…
                demand=true;  // ↳ Setzt demand auf true
            }  // ↳ Ende von Bedingung gap>=DryLedger.Scarce
            // Glied 10 und 12: Das Vertrauen folgt der Knappheit, auch wenn sie aus der Nässe kommt.
            Check(Enumerable.Range(2,4).All(id=>a.Trust(id)==trust[id-2]&&a.TrustBonus(id)==trust[id-2]&&b.Trust(id)==0&&b.TrustBonus(id)==0),  // ↳ Prüft Enumerable.Range(2,4).All(id=>a…
                $"Tag {day} · Vertrauen {string.Join(",",Enumerable.Range(2,4).Select(a.Trust))} statt {string.Join(",",trust)}");  // ↳ Übergibt $"Tag {day} · Vertrauen {string.Join(","…
            foreach(int id in Enumerable.Range(2,4)){  // ↳ Verarbeitet jedes id aus Enumerable.Range(2,4)
                int usual=a.Favorite(id,"radish")?18:4;  // ↳ Initialisiert usual mit je nach a.Favorite(id,"radish") entweder 18 oder 4
                Check(b.DoorPremium(id,"radish")==usual&&a.DoorPremium(id,"radish")==Math.Max(0,usual+trust[id-2]),$"Tag {day} · Haustür {id}");  // ↳ Prüft b.DoorPremium(id,"radish")=…
                Check(b.Mood(id)=="ausgeglichen"&&(a.Mood(id)=="ausgeglichen")==(gap<DryLedger.Tight),$"Tag {day} · Stimmung {a.Mood(id)}");  // ↳ Prüft b.Mood(id)=="ausgeglichen"&&(a…
            }  // ↳ Ende von Schleife über Enumerable.Range(2,4)

            if(stage==3&&!switched){  // ↳ Führt den Zweig aus, wenn stage==3&&!switched
                // Regelwechsel am selben Tag: Aus nimmt die Folgen zurück, Ein stellt sie wieder her, Leicht begrenzt sofort.
                var c=Reload(a);  // ↳ Initialisiert c mit Reload(a)
                var tolls=cells.Select(x=>c.WetToll(Bed(c,x))).ToList();  // ↳ Initialisiert tolls mit eine Liste aus cells.Select(x=>c.WetToll(Bed(c,x)))
                Check(gap>0&&c.SetWetRule(0).Ok&&c.RegionalShortage==0&&c.Scarcity("lettuce")==0&&!c.DrainOffer(1).Ok&&cells.All(x=>c.WetToll(Bed(c,x))==(0,0)&&!c.Waterlogged(Bed(c,x)))&&  // ↳ Prüft „Regel Aus nimmt alle Folgen zurück“
                    c.WetChain() is {Stage:0} quiet&&quiet.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),"Regel Aus nimmt alle Folgen zurück");  // ↳ Ruft c.WetChain auf
                Check(c.SetWetRule(rule).Ok&&c.RegionalShortage==gap&&cells.Select(x=>c.WetToll(Bed(c,x))).SequenceEqual(tolls),"Regel wieder Ein ohne Verlust");  // ↳ Prüft „Regel wieder Ein ohne Verlust“
                Check(c.SetWetRule(3).Ok&&c.SetWetRule(1).Ok&&c.RegionalShortage==Math.Min(18,gap)&&Reload(c).RegionalShortage==Math.Min(18,gap),"Leicht begrenzt die Lücke sofort");  // ↳ Prüft „Leicht begrenzt die Lücke sofort“
                switched=true;  // ↳ Setzt switched auf true
            }  // ↳ Ende von Bedingung stage==3&&!switched
            if(day is 4 or 6 or 9 or 12){a=Reload(a);b=Reload(b);a.BeginObserving();b.BeginObserving();}  // ↳ Führt den Zweig aus, wenn day is 4 or 6 or 9 or 12

            // Erwartung für die Nacht: Ein Beet im Wasser zählt eine Fäulnisnacht.
            foreach(var c in cells)if(stage>Expect(c)&&a.Game.Moisture(Bed(a,c))>=93){rot[c]++;nights++;}  // ↳ Verarbeitet jedes c aus cells
            a.F.Forecast=b.F.Forecast=Sky(day+1);  // ↳ Setzt a.F.Forecast auf b.F.Forecast=Sky(day+1)
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“

            // Erwartung für den neuen Morgen nach derselben Regel wie im Spiel, hier unabhängig nachgerechnet.
            string sky=a.F.Weather;  // ↳ Initialisiert sky mit a.F.Weather
            Check(sky==Sky(day+1)&&b.F.Weather==sky,"Wetterfolge");  // ↳ Prüft „Wetterfolge“
            soak=Math.Clamp(soak+(sky=="rain"?3:sky=="snow"?-1:-2),0,11);  // ↳ Setzt soak auf den begrenzten Wert aus (soak+(sky=="rain"?3:sky=="snow"?-1:-2),0…
            int now=soak<5?0:soak<8?1:soak<11?2:3;  // ↳ Initialisiert now mit je nach soak<5 entweder 0 oder soak<8?1:soak<11?…
            if(now>0){  // ↳ Führt den Zweig aus, wenn now>0
                if(spell==0){peak=0;most=gap;start=day+1;}  // ↳ Führt den Zweig aus, wenn spell==0
                spell++;peak=Math.Max(peak,now);  // ↳ Erhöht spell um eins
            }else if(spell>0){  // ↳ Ende von Bedingung now>0
                var past=a.WetHistory[0];  // ↳ Initialisiert past mit a.WetHistory[0]
                Check(a.WetHistory.Count==1&&past.Start==start&&past.Days==spell&&past.Peak==peak&&past.Shortage==most&&past.Rot==nights&&  // ↳ Prüft a.WetHistory.Count==1&&past…
                    b.WetHistory.Single() is {Rot:0,Shortage:0} plain&&plain.Days==spell,$"Verlauf {past} · erwartet Start {start}, {spell} Tage, Stufe {peak}, Lücke {most}, {nights} Nächte");  // ↳ Ruft b.WetHistory.Single auf
                spell=0;  // ↳ Setzt spell auf 0
            }  // ↳ Ende von Bedingung spell>0
            gap=now>=2?Math.Min(30,gap+rule*now):Math.Max(0,gap-3);  // ↳ Setzt gap auf je nach now>=2 entweder Math.Min(30,gap… oder Math.Max(0,gap-3)
            if(spell>0)most=Math.Max(most,gap);  // ↳ Setzt most auf den größeren Wert aus (most,gap), falls spell>0
            stage=now;  // ↳ Setzt stage auf now
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                if(gap>=DryLedger.Tight){  // ↳ Führt den Zweig aus, wenn gap>=DryLedger.Tight
                    if(a.Pantry(i+2)==0&&trust[i]>-5)trust[i]--;  // ↳ Verringert trust[i] um eins, falls a.Pantry(i+2)==0&&trust[i]>-5
                }else if(trust[i]!=0&&a.F.Day%5==0)trust[i]-=Math.Sign(trust[i]);  // ↳ Ende von Bedingung gap>=DryLedger.Tight
                trust[i]=Math.Clamp(trust[i],-10,10);  // ↳ Setzt trust[i] auf den begrenzten Wert aus (trust[i],-10,10)
            }  // ↳ Ende von Zählschleife
            // Glied 5 bis 7: Fäulnisnächte, Güte und Menge gegen denselben Bestand ohne Regel.
            foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
                var victim=Bed(a,c);var control=Bed(b,c);  // ↳ Initialisiert victim mit Bed(a,c)
                var toll=Toll(rule,rot[c]);  // ↳ Initialisiert toll mit Toll(rule,rot[c])
                Check((a.History(victim)?.Rot??0)==rot[c]&&(b.History(control)?.Rot??0)==0&&victim.Age==control.Age,$"Tag {day} · Fäulnisnächte {c} {a.History(victim)?.Rot}/{rot[c]}");  // ↳ Prüft (a.History(victim)?.Rot??0)==rot…
                Check(a.WetToll(victim)==toll&&b.WetToll(control)==(0,0)&&b.WetLoss(control)==0&&a.DryLoss(victim)==0&&  // ↳ Prüft a.WetToll(victim)==toll&&b…
                    a.WetLoss(victim)==b.Game.HarvestUnits(control)-a.Game.HarvestUnits(victim)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    a.Game.Grade(victim)==Math.Max(0,b.Game.Grade(control)+toll.Grade)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    a.Game.HarvestUnits(victim)==Math.Max(1,b.Game.HarvestUnits(control)-toll.Missing),$"Tag {day} · Folge am Beet {c}");  // ↳ Verknüpft die Teilausdrücke mit ==
            }  // ↳ Ende von Schleife über cells
        }  // ↳ Ende von Zählschleife
        Check(bought&&demand&&switched&&notes==3&&peak==3&&most>=18&&rot[sand]>0&&rot[loam]>rot[sand]&&rot[wall]>rot[loam]&&rot[clay]<rot[wall]&&trust.Any(t=>t<0),  // ↳ Prüft bought&&demand&&switched&&notes=…
            $"Alle Glieder berührt · {bought} {demand} {switched} {notes} {peak} {most} · {string.Join(",",cells.Select(c=>rot[c]))} · {string.Join(",",trust)}");  // ↳ Übergibt $"Alle Glieder berührt · {bought} {demand}…
        Check(a.Soak==0&&a.RegionalShortage==0&&!a.WetAftermath&&a.WetHeadline()==""&&Valley.Content.Goods.Keys.All(k=>a.Scarcity(k)==0),"Vollständige Erholung");  // ↳ Prüft „Vollständige Erholung“
        var end=a.WetChain();  // ↳ Initialisiert end mit a.WetChain()
        Check(end.Stage==0&&end.Links.Single(l=>l.Key=="profit").Value.StartsWith("Letzte nasse Phase",StringComparison.Ordinal)&&  // ↳ Prüft „Kette nach der Erholung“
            end.Links.Where(l=>l.Key is "weather" or "ground" or "roots" or "supply" or "price").All(l=>l.Level==0)&&  // ↳ Ruft All mit l=>l.Level==0 auf
            end.Links.Single(l=>l.Key=="rot").Level>0&&end.Links.Single(l=>l.Key=="grade").Level>0,"Kette nach der Erholung");  // ↳ Verknüpft die Teilausdrücke mit >

        // Ernte nach der Nässe: geringere Güte und Menge werden wirklich gebucht, ein Stück bleibt immer.
        int lost=0;  // ↳ Initialisiert lost mit 0
        foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
            for(int i=0;i<24&&!Bed(a,c).Ready;i++){  // ↳ Wiederholt den Schritt, solange i<24&&!Bed(a,c).Ready
                foreach(var x in cells)if(Bed(a,x).Crop!=""&&!Bed(a,x).Ready&&a.S.Water.Need(Bed(a,x))>0)Both(v=>v.Order("water",x));  // ↳ Verarbeitet jedes x aus cells
                a.F.Forecast=b.F.Forecast="cloud";  // ↳ Setzt a.F.Forecast auf b.F.Forecast="cloud"
                Check(a.Finish().Ok&&b.Finish().Ok,"Nachreife");  // ↳ Prüft „Nachreife“
            }  // ↳ Ende von Zählschleife
            Check(Bed(a,c).Ready&&Bed(b,c).Ready,"Nachreife");  // ↳ Prüft „Nachreife“
            var toll=Toll(rule,rot[c]);  // ↳ Initialisiert toll mit Toll(rule,rot[c])
            int counted=a.S.Wet!.Lost;  // ↳ Initialisiert counted mit a.S.Wet!.Lost
            Both(v=>v.Order("harvest",c));  // ↳ Ruft Both auf
            var weak=a.S.Lots.Last();var full=b.S.Lots.Last();  // ↳ Initialisiert weak mit a.S.Lots.Last()
            int missing=Math.Min(toll.Missing,full.N-1);  // ↳ Initialisiert missing mit den kleineren Wert aus (toll.Missing,full.N-1)
            Check(weak.K==full.K&&weak.N==full.N-missing&&weak.N>=1&&weak.Q==Math.Max(0,full.Q+toll.Grade)&&a.S.Wet.Lost==counted+missing&&  // ↳ Prüft weak.K==full.K&&weak.N==full…
                a.History(Bed(a,c))?.Rot is null or 0,$"Ernte {weak.K} nach {rot[c]} Fäulnisnächten · {weak.N}/{full.N} Stück, Güte {weak.Q}/{full.Q}");  // ↳ Ruft a.History mit Bed(a,c) auf
            lost+=missing;  // ↳ Ergänzt lost um missing
        }  // ↳ Ende von Schleife über cells
        Check(lost>0&&a.S.Wet!.Lost==lost&&b.S.Wet!.Lost==0&&a.DrainagePaid==paid&&Reload(a).S.Wet!.Lost==lost,"Einbuße gezählt");  // ↳ Prüft „Einbuße gezählt“
        Console.WriteLine($"OK DAUERREGEN · 12 Glieder in Reihenfolge · 5 Regentage, Land unter und Erholung · Fäulnisnächte Ton {rot[wall]}, Lehm {rot[loam]}, Sand {rot[sand]}, Ton mit Drainage {rot[clay]} · "+  // ↳ Gibt $"OK DAUERREGEN · 12 Glieder in… aus
            $"Drainage {paid.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € · Angebot bis −{most} % · {lost} Stück verfault, ein Stück bleibt · Vertrauen {string.Join("/",trust)} · Vergleichshof ohne Regel unverändert");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Links
}  // ↳ Ende von WetTests
