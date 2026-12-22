using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
using System.Globalization;  // ↳ Importiert System.Globalization
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly CultureInfo WaterFormat=CultureInfo.GetCultureInfo("de-DE");  // ↳ Initialisiert WaterFormat mit CultureInfo.GetCultureInfo("de-DE")
    static readonly string[] WaterNames=["Brunnen","Kanne","Tonne"];  // ↳ Initialisiert WaterNames mit ["Brunnen","Kanne","Tonne"]
    static string Fixed(decimal value,int digits=2)=>value.ToString("F"+digits,WaterFormat);  // ↳ Fixed liefert value.ToString("F"+digits,WaterFormat)
    static string Ph(double value,int digits=2)=>value.ToString("F"+digits,WaterFormat);  // ↳ Ph liefert value.ToString("F"+digits,WaterFormat)
    bool waterBook,confirmDrain;  // ↳ Legt waterBook, confirmDrain vom Typ bool an
    int waterPage,readingPage,rootPage,samplePlace;  // ↳ Legt waterPage, readingPage, rootPage, samplePlace vom Typ int an
    bool lab;  // ↳ Legt lab vom Typ bool an
    WaterRecipe formula=new(4.5m,0,false);  // ↳ Initialisiert formula mit eine neue Instanz mit (4.5m,0,false)
    int blendSite,blendKeep;  // ↳ Nur der aktuelle Auftrag kann am Hofnetz angeschlossen werden.
    NightQuote? blendNight,blendBefore;  // ↳ Die Vergleichsnacht erst bei einer Änderung der Mischung neu rechnen.
    internal BlendPlan? FilterView=>waterQuote;  // ↳ Spielprobe und Kostenhilfe sehen dieselbe Ausgabe wie die Beauftragung.
    internal NightQuote? FilterNight=>blendNight;  // ↳ Den angezeigten Abendwert mit der späteren Nacht vergleichen.
    BlendPlan? waterQuote;  // ↳ Legt waterQuote vom Typ BlendPlan? an
    (Tile plot,decimal EC,decimal? limit)[] saltRows=[];  // ↳ Initialisiert saltRows mit []

    void OpenWater(int tab=0,int focus=0){  // ↳ Definiert die Aktion OpenWater
        App.Open("help");journey=false;waterBook=true;readingPage=samplePlace=0;lab=false;  // ↳ Ruft App.Open mit "help" auf
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        blendSite=blendKeep=0;  // ↳ Ein gespeichertes Mischprofil ist keine Dauervollmacht für den Speicher.
        formula=w.Quality?.Favourite??new(Math.Min(Math.Max(0,12-w.Can),4.5m),0,false);  // ↳ Setzt formula auf w.Quality?.Favourite oder ersatzweise new(Math.Min(Math…
        WaterPage(tab,focus);  // ↳ Ruft WaterPage auf
    }  // ↳ Ende von OpenWater
    void WaterPage(int tab,int focus=0){  // ↳ Definiert die Aktion WaterPage
        waterPage=tab;waterQuote=null;confirmDrain=false;rootPage=0;  // ↳ Setzt waterPage auf tab
        if(tab!=2||S.Water.Quality is not {} q)return;  // ↳ Beendet den Aufruf, falls tab!=2||S.Water.Quality is not {} q
        saltRows=F.Tiles.Select(t=>(plot:t,EC:q.SoilEc(t.Id),limit:WaterValues.CropLimit(t.Crop)))  // ↳ Setzt saltRows auf ein Array aus F.Tiles.Select(t=>(plot:t,EC:q.SoilEc(t.Id…
            .OrderByDescending(x=>x.plot.Id==focus).ThenByDescending(x=>x.EC>x.limit).ThenByDescending(x=>x.EC).ThenBy(x=>x.plot.Id).ToArray();  // ↳ Ergänzt die Argumente von F.Tiles.Select(t=>(plot:t…
    }  // ↳ Ende von WaterPage
    void WaterWindow(){  // ↳ Definiert die Aktion WaterWindow
        if(waterPage==4){WellSupply();return;}  // ↳ Führt den Zweig aus, wenn waterPage==4
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Wasserbuch");  // ↳ Ruft Modal auf
        ReturnButton(1081,58);  // ↳ Ruft ReturnButton auf
        if(w.Quality is not {} q){  // ↳ Führt den Zweig aus, wenn w.Quality is not {} q
            Box(166,198,522,535,Pine,18);  // ↳ Ruft Box auf
            Icon("water",226,270,66);  // ↳ Ruft Icon auf
            T("WASSER IM GARTEN",287,269,362,17,Ice);  // ↳ Zeichnet den Text „WASSER IM GARTEN“
            T("Einfach weitergießen",202,360,447,29,Milk,false,true);  // ↳ Zeichnet den Text „Einfach weitergießen“
            Hint("Regen bewässert offene Beete. Die Kanne holt fehlendes Wasser am Brunnen. Mit „Exakt bis Bedarf“ bleibt mehr für die nächste Reihe.",202,427,426,Sub,20,29);  // ↳ Ruft Hint auf
            Button(202,620,450,59,"Zur Gießkanne",()=>App.SwitchTool("water"),false,true,true);  // ↳ Bietet „Zur Gießkanne“ als Aktion an
            T("Optional · Herkunft und Salzfracht",743,253,630,28,Ink,false,true);  // ↳ Zeichnet den Text „Optional · Herkunft und Salzfracht“
            Hint("Mit der Bilanz kannst du am Brunnen dosieren, Regenwasser aus der Station beimischen und Wasserproben in Auftrag geben. Wasser und Kosten zählen erst bei der Entnahme.",743,322,621,Ink,19,27);  // ↳ Ruft Hint auf
            Hint("Ab jetzt bleiben gelöste Salze im Beet. Bei aktiven Standorteffekten können zwei belastete Wachstumstage die Erntegüte senken. Regen wäscht einen Teil aus. Frühe Füllungen behalten die Kennzeichnung „unbekannt“.",743,465,621,Ink,18,26);  // ↳ Ruft Hint auf
            T("Die Bilanz bleibt für diesen Hof aktiv. Beginn kostenlos.",743,630,631,16,Green);  // ↳ Zeichnet den Text „Die Bilanz bleibt für diesen Hof aktiv. Beginn kostenlos.“
            Button(743,666,489,57,"Wasserbilanz beginnen",()=>{if(App.Act(V.StartWaterBook(),true))OpenWater();},true,!V.Busy,advice:V.Busy?"Warte, bis die laufende Arbeit beendet ist.":"Neue Entnahmen mit Herkunft erfassen. Vorhandenes Wasser bleibt unbekannt.");  // ↳ Bietet „Wasserbilanz beginnen“ als Aktion an
            if(V.Busy)T("Zuerst laufende Aufträge beenden.",743,754,618,16,Rust);  // ↳ Zeichnet den Text „Zuerst laufende Aufträge beenden.“, falls V.Busy
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung w.Quality is not {} q
        void Tab(int x,int n,string name)=>TabButton(x,94,160,45,name,()=>WaterPage(n),waterPage==n,size:17);  // ↳ Alle fünf Seiten passen neben die Schließen-Taste.
        Tab(543,0,"Mischen");Tab(713,1,"Proben");Tab(883,2,"Boden");Tab(1053,3,"Bilanz");Tab(1223,5,"Hofstrom");  // ↳ Die bestehende Kennung vier gehört der gesonderten Wasserlieferung.
        Box(155,182,345,551,Pine,17);  // ↳ Ruft Box auf
        T("VORRÄTE",181,217,291,16,Sub);  // ↳ Zeichnet den Text „VORRÄTE“
        void StockLine(int y,string name,decimal litres,decimal capacity){  // ↳ Definiert die lokale Funktion StockLine
            T(name,181,y,148,18,Milk);  // ↳ Ruft T auf
            T(Litres(litres),322,y,144,20,Ice,false,true,true);  // ↳ Ruft T auf
            Meter(181,y+23,288,(double)(litres/capacity),Ice,true);  // ↳ Ruft Meter auf
        }  // ↳ Ende von StockLine
        StockLine(267,"Brunnen",w.Well,w.WellCapacity);  // ↳ Ruft StockLine auf
        StockLine(341,"Kanne",w.Can,w.LitresPerCan);  // ↳ Ruft StockLine auf
        StockLine(416,"Tonne",w.Reserve,w.TankCapacity);  // ↳ Ruft StockLine auf
        T("HEUTE VERBRAUCHT",181,502,287,15,Sub);  // ↳ Zeichnet den Text „HEUTE VERBRAUCHT“
        T(Litres(w.Daily),181,539,287,26,Milk,false,true);  // ↳ Ruft T auf
        Button(181,589,293,46,"Gießen einstellen",()=>App.SwitchTool("water"),false,true,true);  // ↳ Bietet „Gießen einstellen“ als Aktion an
        Button(181,646,293,46,V.Pump==null?"Regenstation planen":"Zur Regenstation",()=>App.Open("station"),false,true,true);  // ↳ Ruft Button auf
        if(waterPage==0)MixPage(q);  // ↳ Ruft MixPage mit q auf, falls waterPage==0
        else if(waterPage==1)SamplePage(q);  // ↳ Sonst gilt die Bedingung waterPage==1
        else if(waterPage==2)SoilPage();  // ↳ Sonst gilt die Bedingung waterPage==2
        else if(waterPage==5)FilterPage(q);  // ↳ Die Wahl ändert lediglich den laufenden Entwurf.
        else BalancePage(q);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von WaterWindow

    BlendPlan FilterQuote(){  // ↳ Den Tagesbezug und dieselbe Kühlung vor und nach der Wahl vergleichen.
        if(waterQuote!=null&&waterQuote.Recipe==formula&&waterQuote.Revision==V.Revision&&waterQuote.Money==F.Money&&waterQuote.Day==F.Day)return waterQuote;  // ↳ Kein erneuter Wegvergleich in jedem Bild.
        waterQuote=V.PlanBlend(formula,blendSite,blendKeep);  // ↳ Der Auftrag bewahrt die Wahl bis zum Brunnen.
        blendNight=V.AfterBlend(waterQuote);  // ↳ Den geschützten Nachtvorrat und die verbleibende Kasse berücksichtigen.
        blendBefore=blendNight==null?null:V.CoolingPlan().Single(row=>row.Site==blendSite);  // ↳ Die gleiche Zelle ohne die geplante Wasserentnahme zeigen.
        return waterQuote;  // ↳ Zum Bestätigen gilt nur dieses Angebot.
    }  // ↳ Eine geänderte Eingabe entwertet den Entwurf.
    static string FilterWh(decimal kwh)=>(kwh*1000).ToString("0.#",WaterFormat)+" Wh";  // ↳ Den Netzrest von Zehntelwattstunden nicht auf ganze Kilowattstunden runden.
    void FilterPage(WaterLedger ledger){  // ↳ Über den Netzanschluss entscheidet der Spieler je Aufbereitung neu.
        T("Strom für die Umkehrosmose",543,205,838,26,Ink,false,true);  // ↳ Die Wahl betrifft ausschließlich die mobile Wasseraufbereitung.
        var ids=S.Sites.Where(s=>s.Owner==0&&s.Kind=="shed"&&V.Cold(s.Id)?.Battery!=null).Select(s=>s.Id).Order().Prepend(0).ToList();  // ↳ Nur gekaufte eigene Speicher aufführen.
        if(!ids.Contains(blendSite))ids.Add(blendSite);  // ↳ Bei einem verschwundenen Speicher kein anderes Gerät einsetzen.
        string Label(int id)=>id==0?"Dienst inklusive Strom":V.Cold(id)?.Battery is {} battery?  // ↳ Ohne Anschluss gilt der bisherige Festpreis.
            $"{V.DepotName(id)} · {FilterWh(battery.Charge)}"+(battery.Hold?" · gesperrt":""):$"Speicher #{id} fehlt";  // ↳ Eine Sperre verhindert jede Entnahme, nicht den Netzbezug.
        if(formula.Filter){  // ↳ Erst bei tatsächlicher Umkehrosmose eine Auswahl anbieten.
            Choice("blend.power",545,242,865,ids.Select(Label).ToArray(),ids.IndexOf(blendSite),n=>{blendSite=ids[n];blendKeep=0;waterQuote=null;},  // ↳ Die erste Auswahl schließt die Entnahme aus.
                "Wähle einen Speicher für diese Mischung. Die Energie im Pauschalpreis entfällt, der übrige Strom kommt aus dem Netz.");  // ↳ Kosten erst am Brunnen.
            if(blendSite!=0)RangeField("blend.keep","Rest halten",545,303,865,blendKeep,0,(int)(Valley.Cooler.Capacity*1000),  // ↳ Für die Nacht eine Untergrenze wählen.
                n=>{blendKeep=n;waterQuote=null;},"Wh",step:10,hint:"So viel lässt die Aufbereitung im Speicher. Für die nächtliche Kühlung darf die Reserve verwendet werden.");  // ↳ Die Regel der Regenstation bleibt unabhängig.
        }else Hint("Wähle unter Mischen die mobile Umkehrosmose für den Brunnenanteil.",545,260,851,Ink,18);  // ↳ Normales Mischen verbraucht keinen Strom.
        var plan=FilterQuote();  // ↳ Die sichtbare Vorschau ist zugleich Grundlage für den Rückweg.
        Box(544,360,868,257,new("e4eee8"),15);  // ↳ Verbrauch, Rabatt und Nachtkosten gemeinsam darstellen.
        if(plan.Supply is {} supply&&blendNight is {} after&&blendBefore is {} before){  // ↳ Die Vergleichswerte gehören zum gleichen Standort.
            T($"{FilterWh(formula.Energy)} Bedarf   ·   Akku {FilterWh(supply.Battery)}   ·   Netz {FilterWh(supply.Grid)} für {Euro.Show(supply.GridCost)}",565,393,824,18,Ink);  // ↳ Auch den kleinsten Netzrest anzeigen.
            T($"Pauschale {Euro.Show(formula.Price)}   −   Nachlass {Euro.Show(supply.Discount)}   +   Netz {Euro.Show(supply.GridCost)}   =   {Euro.Show(plan.Price)}",565,432,824,18,Green,false,true);  // ↳ Den Netzpreis genau einmal in den Auftrag einrechnen.
            T($"Nach dem Filtern {FilterWh(supply.Charge-supply.Battery)} im Akku   ·   Dienst spart {Euro.Show(supply.Saving)}",565,471,824,17,Ink);  // ↳ Keine garantierte Ersparnis für den ganzen Tag versprechen.
            string State(NightQuote night)=>night.Enabled?$"{FilterWh(night.Grid)} für {Euro.Show(night.Cost)}":night.Reason;  // ↳ Bei Ausfall keinen erfolgreichen Betrieb behaupten.
            T($"Kühlung heute Nacht   ·   jetzt {State(before)}   →   mit Auftrag {State(after)}",565,510,824,17,after.Enabled||!before.Enabled?Ink:Rust);  // ↳ Den Mehrbezug bei derselben Zelleneinstellung ausweisen.
            Hint(supply.Held?"Der Speicher ist gesperrt. Der gesamte Bedarf kommt aus dem Netz.":"Der Dienst nutzt nur volle 10 Wh aus dem Akku. Die Nachtprognose gilt für die heutige Belegung und eine Entnahme vor Mitternacht.",565,552,824,Fade,16,23);  // ↳ Eine spätere Sperre löst keinen ungefragten Mehrbezug aus.
        }else Hint(!formula.Filter?"Ohne Aufbereitung brauchst du keinen Anschluss.":!plan.Ok?plan.Error:ids.Count==1?  // ↳ Den fehlenden Schritt direkt nennen.
            "Im Schuppen brauchst du eine Kühlzelle, ein Solardach und einen Speicher. Ohne Anschluss gilt der Pauschalpreis.":  // ↳ Bisheriger Dienst bleibt nutzbar.
            $"Strom für {FilterWh(formula.Energy)} ist in {Euro.Show(formula.Price)} enthalten. Wähle oben einen Speicher für den Vergleich.",565,413,824,Ink,18,26);  // ↳ Eine Auswahl allein bucht nichts.
        if(ledger.Power is {} meter)Hint($"Bisher mit Hofstrom   ·   Akku {FilterWh(meter.Battery)}   ·   Netz {FilterWh(meter.Grid)} für {Euro.Show(meter.GridCost)}   ·   gespart {Euro.Show(meter.Saved)}",545,646,856,Green,16,21);  // ↳ Die bezahlten früheren Entnahmen getrennt vom neuen Entwurf zeigen.
        Button(544,695,365,51,"Zur Mischung",()=>WaterPage(0),true,size:17);  // ↳ Erst auf der Mischseite kann der Spieler den Auftrag erteilen.
    }  // ↳ Die Verbindung endet mit diesem Wasserauftrag.
    void MixPage(WaterLedger q){  // ↳ Definiert die Aktion MixPage
        T("Gießwasser zusammenstellen",543,205,838,26,Ink,false,true);  // ↳ Zeichnet den Text „Gießwasser zusammenstellen“
        T("Brunnen · gewünschte Füllmenge",545,259,437,17,Green);  // ↳ Zeichnet den Text „Brunnen · gewünschte Füllmenge“
        T("Aus der Regenstation",1010,259,390,17,Green);  // ↳ Zeichnet den Text „Aus der Regenstation“
        bool valid=MeasureField("blend.well",545,285,407,formula.Well,0,12,Unit.Litre,  // ↳ Initialisiert valid mit MeasureField("blend.well",545,285,407…
            n=>formula=formula with{Well=n},"Menge in der Kanne nach einer eventuellen Aufbereitung.",.1m);  // ↳ Übergibt n=>formula=formula with{Well=n}
        valid&=MeasureField("blend.tank",1010,285,403,formula.Barrel,0,12,Unit.Litre,  // ↳ Aktualisiert valid über &= mit MeasureField("blend.tank",1010…
            n=>formula=formula with{Barrel=n},"Tatsächliche Mischung aus der Tonne. Maximal 12 l insgesamt.",.1m);  // ↳ Übergibt n=>formula=formula with{Barrel=n}
        Toggle("blend.filter",545,341,561,"Mobile Umkehrosmose für den Brunnenanteil",formula.Filter,  // ↳ Ruft Toggle auf
            on=>{formula=formula with{Filter=on};blendSite=blendKeep=0;waterQuote=null;},"Zwei Liter Brunnenwasser pro Liter in der Kanne. Unter Hofstrom kannst du den Anschluss für diesen Auftrag wählen.");  // ↳ Ein erneutes Einschalten startet ohne Entnahmefreigabe.
        void Apply(WaterRecipe recipe){  // ↳ Definiert die lokale Funktion Apply
            DismissEdit();invalidMeasures.Remove("blend.well");invalidMeasures.Remove("blend.tank");formula=recipe;  // ↳ Ruft DismissEdit auf
            blendSite=blendKeep=0;waterQuote=null;  // ↳ Beim Wechsel des Rezepts die Stromwahl erneut bestätigen lassen.
        }  // ↳ Ende von Apply
        Button(1117,339,139,38,"Merken",()=>App.Act(V.SaveRecipe(formula)),  // ↳ Bietet „Merken“ als Aktion an
            blocked:(valid&&formula.Valid)?null:"Gib eine gültige Mischung in Litern ein. Nutze höchstens eine Nachkommastelle.",size:16);  // ↳ Übergibt (valid&&formula.Valid)?null:"Gib eine…
        Button(1267,339,145,38,"Mein Profil",()=>Apply(q.Favourite!),  // ↳ Bietet „Mein Profil“ als Aktion an
            blocked:(q.Favourite!=null)?null:"Speichere zuerst eine gültige Mischung mit Merken.",size:16);  // ↳ Übergibt (q.Favourite!=null)?null:"Speichere zuerst…
        var p=FilterQuote();  // ↳ Beim Rückweg aus der Stromwahl die neue Gesamtsumme verwenden.
        Box(544,403,868,218,new("e4eee8"),15);  // ↳ Ruft Box auf
        if(!valid||!p.Ok){  // ↳ Führt den Zweig aus, wenn !valid||!p.Ok
            T("Mischung prüfen",567,439,816,22,Rust,false,true);  // ↳ Zeichnet den Text „Mischung prüfen“
            Hint(!valid?"Bitte beide Mengen in Litern eingeben. Eine Stelle nach Komma oder Punkt ist möglich.":p.Error,567,492,803,Rust,19,26);  // ↳ Ruft Hint auf
            T("Deine Bestände bleiben unverändert.",567,582,814,16,Fade);  // ↳ Zeichnet den Text „Deine Bestände bleiben unverändert.“
        }else{  // ↳ Ende von Bedingung !valid||!p.Ok
            T($"Danach in der Kanne    {Litres(p.After.Litres)}    ·    {Euro.Show(p.Price)}    ·    ca. {Math.Ceiling(p.Minutes)} Min.",567,437,811,21,Green,false,true);  // ↳ Ruft T auf
            T($"Brunnen  −{Litres(formula.Input)}    ·    Tonne  −{Litres(formula.Barrel)}    ·    Weg  {Measures.Show(Decimals.From(p.Metres),Unit.Metre)}",567,479,808,17,Ink);  // ↳ Ruft T auf
            T(p.Supply is {} power?$"Konzentrat {Litres(formula.Brine)}   ·   Akku {FilterWh(power.Battery)}   ·   Netz {FilterWh(power.Grid)}   ·   Nachlass {Euro.Show(power.Discount)}":  // ↳ Vor der Bestätigung die gewählte Aufteilung erneut anzeigen.
                formula.Filter?$"Konzentrat  {Litres(formula.Brine)}    ·    Energie  {FilterWh(formula.Energy)}    ·    Dienst im Preis enthalten":  // ↳ Der herkömmliche Preis enthält die mobile Versorgung.
                "Ohne Aufbereitung. Ein Teil der Salze kann sich im Beet anreichern.",567,514,819,16,Ink);  // ↳ Ergänzt die Argumente von T
            if(WaterValues.Mix(p.After,S.Seed) is {} values){  // ↳ Führt den Zweig aus, wenn WaterValues.Mix(p.After,S.Seed) is {}…
                T($"Schätzung    pH {Ph(values.Ph)}    ·    EC {Fixed(values.Ec)} mS/cm    ·    {Fixed(values.Salt*p.After.Litres)} g Salze",567,556,814,17,Ink);  // ↳ Ruft T auf
                T($"Calcium {Fixed(values.Calcium,1)} mg/l    ·    Magnesium {Fixed(values.Magnesium,1)} mg/l    ·    Härte {Fixed(values.Hardness,1)} °dH",567,590,810,16,Fade);  // ↳ Ruft T auf
            }else T("Qualität unbekannt · zuerst die alte Füllung verbrauchen.",567,564,811,17,Rust);  // ↳ Ende von Bedingung WaterValues.Mix(p.After,S.Seed)…
        }  // ↳ Ende von Alternativzweig
        T("Bei Abbruch bleiben bereits abgeholtes Wasser und bezahlte Leistungen erhalten.",545,654,865,16,Fade);  // ↳ Ruft T auf
        RiskButton(544,695,249,51,confirmDrain?"Wirklich ablassen?":"Kanne leeren",()=>{  // ↳ Ruft RiskButton auf
            if(!confirmDrain){confirmDrain=true;App.Tell($"{Litres(S.Water.Can)} gehen verloren. Nochmals bestätigen.");return;}  // ↳ Führt den Zweig aus, wenn !confirmDrain
            if(App.Act(V.EmptyCan()))App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf, falls App.Act(V.EmptyCan())
        },  // ↳ Ende von anonyme Funktion
            blocked:(S.Water.Can>0&&!V.Busy)?null:V.Busy?"Warte bis zum Arbeitsende.":"Die Kanne ist leer.",armed:confirmDrain,size:17);  // ↳ Übergibt (S.Water.Can>0&&!V.Busy)?null:V…
        Button(804,695,229,51,"Zurücksetzen",()=>Apply(new(0,0,false)),size:17);  // ↳ Bietet „Zurücksetzen“ als Aktion an
        Button(1052,695,359,51,"Mischung beauftragen",()=>{  // ↳ Bietet „Mischung beauftragen“ als Aktion an
            if(App.Act(V.CommissionBlend(p)))App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf, falls App.Act(V.CommissionBlend(p))
        },  // ↳ Ende von anonyme Funktion
            blocked:(valid&&p.Ok)?null:valid?p.Error:"Gib beide Mengen in Litern mit höchstens einer Nachkommastelle an.",primary:true);  // ↳ Übergibt (valid&&p.Ok)?null:valid?p.Error:"Gib…
    }  // ↳ Ende von MixPage
    void SamplePage(WaterLedger q){  // ↳ Definiert die Aktion SamplePage
        T("Wasserprobe",544,208,464,27,Ink,false,true);  // ↳ Zeichnet den Text „Wasserprobe“
        Choice("probe.place",544,249,362,WaterNames,samplePlace,n=>samplePlace=n,"Eine Probe benötigt 0,1 l am Entnahmeort.");  // ↳ Ruft Choice auf
        Toggle("probe.lab",923,249,447,"Labor statt Schnellmessung",lab,n=>lab=n,"Örtlicher Analysedienst mit zusätzlicher Mineralanalyse.");  // ↳ Ruft Toggle auf
        var origin=(WaterOrigin)samplePlace;  // ↳ Initialisiert origin mit (WaterOrigin)samplePlace
        string why=V.ProbeBlock(origin,lab);  // ↳ Initialisiert why mit V.ProbeBlock(origin,lab)
        T(why!=""?why:lab?"pH, EC, Härte, Alkalinität, Calcium und Magnesium":"pH und Leitfähigkeit · gröbere Auflösung",544,322,848,17,why==""?Green:Rust);  // ↳ Ruft T auf
        Button(544,354,521,48,$"Probe nehmen   ·   0,1 l   ·   {Euro.Show(Valley.ProbeFee(lab))}",()=>{  // ↳ Bietet „Wasserprobe nehmen“ als Aktion an
            if(App.Act(V.ProbeWater(origin,lab)))App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf, falls App.Act(V.ProbeWater(origin,lab))
        },true,why=="",control:"Wasserprobe nehmen",advice:why!=""?why:"Die Probe verbraucht 0,1 Liter. Sie beschreibt nur die aktuelle Füllung.");  // ↳ Ende von anonyme Funktion
        T($"LETZTE MESSUNGEN    /    {q.Samples.Count} VON 24",544,445,848,16,Green);  // ↳ Ruft T auf
        if(q.Samples.Count==0)Hint("Eine Probe beschreibt die Füllung bei der Entnahme. Nach dem Nachfüllen oder nach Regen kann sich die Zusammensetzung ändern.",544,504,800,Fade,19);  // ↳ Ruft Hint auf, falls q.Samples.Count==0
        int y=476;  // ↳ Initialisiert y mit 476
        foreach(var sample in q.Samples.Skip(3*readingPage).Take(3)){  // ↳ Verarbeitet jedes sample aus q.Samples.Skip(3*readingPage).Take(3)
            int digits=sample.Lab?2:1;  // ↳ Initialisiert digits mit je nach sample.Lab entweder 2 oder 1
            var value=WaterValues.Mix(sample.Sample,S.Seed)!.Value;  // ↳ Initialisiert value mit WaterValues.Mix(sample.Sample,S.Seed)!…
            Box(544,y,867,67,new("e5eee7"),10);  // ↳ Ruft Box auf
            T($"Tag {sample.Day}    ·    {WaterNames[(int)sample.Place]}    ·    {(sample.Lab?"Labor":"Schnelltest")}    ·    pH {Ph(value.Ph,digits)}    ·    EC {Fixed(value.Ec,digits)} mS/cm",559,y+20,835,17,Ink);  // ↳ Ruft T auf
            T(sample.Lab?$"{Fixed(value.Hardness,1)} °dH   ·   Alk. {Fixed(value.Alkalinity)} mmol/l   ·   Ca {Fixed(value.Calcium,1)} mg/l   ·   Mg {Fixed(value.Magnesium,1)} mg/l":  // ↳ Ruft T auf
                "Mineralien unbekannt. Für Einzelwerte eine Laborprobe wählen.",559,y+46,835,16,Fade);  // ↳ Ergänzt die Argumente von T
            y+=74;  // ↳ Ergänzt y um 74
        }  // ↳ Ende von Schleife über q.Samples.Skip(3*readingPage…
        DataArrows(q.Samples.Count,3,readingPage,n=>readingPage=n);  // ↳ Ruft DataArrows auf
    }  // ↳ Ende von SamplePage
    void DataArrows(int total,int step,int current,Action<int> change){  // ↳ Definiert die Aktion DataArrows
        PageButton(544,718,162,43,"Zurück",()=>change(current-1),  // ↳ Ruft PageButton auf
            blocked:(current>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (current>0)?null:"Du bist am Anfang der…
        T($"{current+1} / {Math.Max(1,(total+step-1)/step)}",719,739,177,17,Ink,true);  // ↳ Ruft T auf
        PageButton(910,718,162,43,"Weiter",()=>change(current+1),  // ↳ Ruft PageButton auf
            blocked:((current+1)*step<total)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt ((current+1)*step<total)?null:"Es gibt…
    }  // ↳ Ende von DataArrows
    void SoilPage(){  // ↳ Definiert die Aktion SoilPage
        T("Salze im Wurzelraum",544,202,581,27,Ink,false,true);  // ↳ Zeichnet den Text „Salze im Wurzelraum“
        Button(1165,183,244,40,"Salzkarte",OpenSalinity,false,size:17);  // ↳ Bietet „Salzkarte“ als Aktion an
        Hint("ECe ist eine Schätzung für den Boden. Hohe Salzfracht erschwert die Wasseraufnahme. Zwei belastete Wachstumstage senken die Güte einmalig. Unter Glas fehlt die Auswaschung durch Regen.",544,251,847,Ink,17,24);  // ↳ Ruft Hint auf
        T(V.Diary.SiteEffects?"Standorteffekte aktiv    ·    nur für Kulturen mit Vergleichswert":"Standorteffekte pausiert    ·    keine zusätzliche Belastung",544,328,855,16,Green);  // ↳ Ruft T auf
        if(saltRows.Length==0)T("Sobald du ein Beet anlegst, findest du es hier.",544,415,800,18,Fade);  // ↳ Zeichnet den Text „Sobald du ein Beet anlegst, findest du es hier.“, falls saltRows.Length==0
        int y=358;  // ↳ Initialisiert y mit 358
        foreach(var (tile,ec,limit) in saltRows.Skip(rootPage*4).Take(4)){  // ↳ Setzt SoilPage fort
            bool risk=ec>limit;  // ↳ Initialisiert risk mit ec>limit
            string name=tile.Crop==""?"Freies Beet":tile.Definition.Name;  // ↳ Initialisiert name mit je nach tile.Crop=="" entweder "Freies Beet" oder tile.Definition…
            Box(544,y,865,76,new("e5eee7"));  // ↳ Ruft Box auf
            T($"{name}   ·   {tile.Id}     ECe ≈ {Fixed(ec)} dS/m"+(limit==null?"    ·    ohne Grenzwert":$"    ·    Richtwert {Fixed(limit.Value)} dS/m"),561,y+21,649,17,Ink);  // ↳ Ruft T auf
            T((risk?"Erhöht · salzärmer gießen":"Bodenbilanz seit Aktivierung")+$"    ·    Standortstress {tile.Exposure}/2",561,y+51,637,16,risk?Rust:Green);  // ↳ Ruft T auf
            NoticeButton(1222,y+15,166,45,"Zum Beet",()=>App.Inspect(tile.Id,true),risk,size:17,control:"Salzbeet "+tile.Id);  // ↳ Ruft NoticeButton auf
            y+=84;  // ↳ Ergänzt y um 84
        }  // ↳ Ende von SoilPage
        DataArrows(saltRows.Length,4,rootPage,n=>rootPage=n);  // ↳ Ruft DataArrows auf
        Button(1102,718,303,43,"Beetvergleich",()=>OpenStudies(),false);  // ↳ Bietet „Beetvergleich“ als Aktion an
    }  // ↳ Ende von SoilPage
    void BalancePage(WaterLedger q){  // ↳ Definiert die Aktion BalancePage
        T($"Bilanz seit Tag {q.Since}",544,205,831,27,Ink,false,true);  // ↳ Ruft T auf
        void Pair(int row,string label,string value){  // ↳ Definiert die lokale Funktion Pair
            int y=263+row*40;  // ↳ Initialisiert y mit 263+row*40
            T(label,548,y,491,18,Ink);  // ↳ Ruft T auf
            T(value,1051,y,348,18,Green,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Pair
        Pair(0,"Anfangsmenge · Herkunft unbekannt",Litres(q.InitialLegacy));  // ↳ Ruft Pair auf
        Pair(1,"Entnahme am Brunnen",Litres(q.Withdrawn));  // ↳ Ruft Pair auf
        Pair(2,"Aufgefangener Niederschlag",Litres(q.Caught));  // ↳ Ruft Pair auf
        Pair(3,"Verbrauch einschließlich Proben und Ablassen",Litres(q.Used.Litres));  // ↳ Ruft Pair auf
        Pair(4,"Abgeführtes Konzentrat",Litres(q.Rejected));  // ↳ Ruft Pair auf
        Pair(5,"Kanne und Tonne",Litres(q.Can.Litres+q.Tank.Litres));  // ↳ Ruft Pair auf
        Pair(6,"Salze aus bekannten Quellen",Fixed(q.TotalGrams())+" g");  // ↳ Ruft Pair auf
        Pair(7,"Davon im Wurzelraum",Fixed(q.Root.Values.Sum())+" g");  // ↳ Ruft Pair auf
        Pair(8,"Davon im Konzentrat",Fixed(q.BrineGrams())+" g");  // ↳ Ruft Pair auf
        Pair(9,"In Vorräten / sonstiger Austrag",Fixed(WaterValues.SaltGrams(q.Can+q.Tank,S.Seed))+" g / "+Fixed(q.Out)+" g");  // ↳ Ruft Pair auf
        Pair(10,"Aufbereitung · verrechnete Energie",Measures.Show(q.Rejected*.012m,Unit.KilowattHour));  // ↳ Ruft Pair auf
        Pair(11,"Aufbereitung bezahlt / noch im Vorrat",Euro.Show(q.TreatmentPaid)+" / "+Euro.Show(Euro.Round(q.CanCost+q.TankCost)));  // ↳ Ruft Pair auf
        T("Direkter Regen wirkt im Beet. Der Kostenanteil im Vorrat ist bereits bezahlt.",545,748,837,17,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von BalancePage
}  // ↳ Ende von Hud
