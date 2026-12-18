using Bloom;
using Godot;
using System.Globalization;
namespace Tal;

public partial class Hud
{
    static readonly CultureInfo WaterFormat=CultureInfo.GetCultureInfo("de-DE");
    static readonly string[] WaterNames=["Brunnen","Kanne","Tonne"];
    static string Fixed(decimal value,int digits=2)=>value.ToString("F"+digits,WaterFormat);
    static string Ph(double value,int digits=2)=>value.ToString("F"+digits,WaterFormat);
    bool waterBook,confirmDrain;
    int waterPage,readingPage,rootPage,samplePlace;
    bool lab;
    WaterRecipe formula=new(4.5m,0,false);
    BlendPlan? waterQuote;
    (Tile plot,decimal EC,decimal? limit)[] saltRows=[];

    void OpenWater(int tab=0,int focus=0){
        App.Open("help");journey=false;waterBook=true;readingPage=samplePlace=0;lab=false;
        var w=S.Water;
        formula=w.Quality?.Favourite??new(Math.Min(Math.Max(0,12-w.Can),4.5m),0,false);
        WaterPage(tab,focus);
    }
    void WaterPage(int tab,int focus=0){
        waterPage=tab;waterQuote=null;confirmDrain=false;rootPage=0;
        if(tab!=2||S.Water.Quality is not {} q)return;
        saltRows=F.Tiles.Select(t=>(plot:t,EC:q.SoilEc(t.Id),limit:WaterValues.CropLimit(t.Crop)))
            .OrderByDescending(x=>x.plot.Id==focus).ThenByDescending(x=>x.EC>x.limit).ThenByDescending(x=>x.EC).ThenBy(x=>x.plot.Id).ToArray();
    }
    void WaterWindow(){
        if(waterPage==4){WellSupply();return;}
        var w=S.Water;
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Wasserbuch");
        ReturnButton(1081,58);
        if(w.Quality is not {} q){
            Box(166,198,522,535,Pine,18);
            Icon("water",226,270,66);
            T("WASSER IM GARTEN",287,269,362,17,Ice);
            T("Einfach weitergießen",202,360,447,29,Milk,false,true);
            Hint("Regen bewässert offene Beete. Die Kanne holt fehlendes Wasser am Brunnen. Mit „Exakt bis Bedarf“ bleibt mehr für die nächste Reihe.",202,427,426,Sub,20,29);
            Button(202,620,450,59,"Zur Gießkanne",()=>App.SwitchTool("water"),false,true,true);
            T("Optional · Herkunft und Salzfracht",743,253,630,28,Ink,false,true);
            Hint("Mit der Bilanz kannst du am Brunnen dosieren, Regenwasser aus der Station beimischen und Wasserproben in Auftrag geben. Wasser und Kosten zählen erst bei der Entnahme.",743,322,621,Ink,19,27);
            Hint("Ab jetzt bleiben gelöste Salze im Beet. Bei aktiven Standorteffekten können zwei belastete Wachstumstage die Erntegüte senken. Regen wäscht einen Teil aus. Frühe Füllungen behalten die Kennzeichnung „unbekannt“.",743,465,621,Ink,18,26);
            T("Die Bilanz bleibt für diesen Hof aktiv. Beginn kostenlos.",743,630,631,16,Green);
            Button(743,666,489,57,"Wasserbilanz beginnen",()=>{if(App.Act(V.StartWaterBook(),true))OpenWater();},true,!V.Busy,advice:V.Busy?"Warte, bis die laufende Arbeit beendet ist.":"Neue Entnahmen mit Herkunft erfassen. Vorhandenes Wasser bleibt unbekannt.");
            if(V.Busy)T("Zuerst laufende Aufträge beenden.",743,754,618,16,Rust);
            return;
        }
        void Tab(int x,int n,string name)=>TabButton(x,94,186,45,name,()=>WaterPage(n),waterPage==n,size:17);
        Tab(543,0,"Mischen");Tab(741,1,"Proben");Tab(939,2,"Boden");Tab(1137,3,"Bilanz");
        Box(155,182,345,551,Pine,17);
        T("VORRÄTE",181,217,291,16,Sub);
        void StockLine(int y,string name,decimal litres,decimal capacity){
            T(name,181,y,148,18,Milk);
            T(Litres(litres),322,y,144,20,Ice,false,true,true);
            Meter(181,y+23,288,(double)(litres/capacity),Ice,true);
        }
        StockLine(267,"Brunnen",w.Well,w.WellCapacity);
        StockLine(341,"Kanne",w.Can,w.LitresPerCan);
        StockLine(416,"Tonne",w.Reserve,w.TankCapacity);
        T("HEUTE VERBRAUCHT",181,502,287,15,Sub);
        T(Litres(w.Daily),181,539,287,26,Milk,false,true);
        Button(181,589,293,46,"Gießen einstellen",()=>App.SwitchTool("water"),false,true,true);
        Button(181,646,293,46,V.Pump==null?"Regenstation planen":"Zur Regenstation",()=>App.Open("station"),false,true,true);
        if(waterPage==0)MixPage(q);
        else if(waterPage==1)SamplePage(q);
        else if(waterPage==2)SoilPage();
        else BalancePage(q);
    }

    void MixPage(WaterLedger q){
        T("Gießwasser zusammenstellen",543,205,838,26,Ink,false,true);
        T("Brunnen · gewünschte Füllmenge",545,259,437,17,Green);
        T("Aus der Regenstation",1010,259,390,17,Green);
        bool valid=MeasureField("blend.well",545,285,407,formula.Well,0,12,Unit.Litre,
            n=>formula=formula with{Well=n},"Menge in der Kanne nach einer eventuellen Aufbereitung.",.1m);
        valid&=MeasureField("blend.tank",1010,285,403,formula.Barrel,0,12,Unit.Litre,
            n=>formula=formula with{Barrel=n},"Tatsächliche Mischung aus der Tonne. Maximal 12 l insgesamt.",.1m);
        Toggle("blend.filter",545,341,561,"Mobile Umkehrosmose für den Brunnenanteil",formula.Filter,
            on=>formula=formula with{Filter=on},"Mobiler Dienst. Zwei Liter Brunnenwasser pro Liter in der Kanne. Energie im Preis enthalten.");
        void Apply(WaterRecipe recipe){
            DismissEdit();invalidMeasures.Remove("blend.well");invalidMeasures.Remove("blend.tank");formula=recipe;
        }
        Button(1117,339,139,38,"Merken",()=>App.Act(V.SaveRecipe(formula)),
            blocked:(valid&&formula.Valid)?null:"Gib eine gültige Mischung in Litern ein. Nutze höchstens eine Nachkommastelle.",size:16);
        Button(1267,339,145,38,"Mein Profil",()=>Apply(q.Favourite!),
            blocked:(q.Favourite!=null)?null:"Speichere zuerst eine gültige Mischung mit Merken.",size:16);
        if(waterQuote==null||waterQuote.Recipe!=formula||waterQuote.Revision!=V.Revision||waterQuote.Money!=F.Money)waterQuote=V.PlanBlend(formula);
        var p=waterQuote;
        Box(544,403,868,218,new("e4eee8"),15);
        if(!valid||!p.Ok){
            T("Mischung prüfen",567,439,816,22,Rust,false,true);
            Hint(!valid?"Bitte beide Mengen in Litern eingeben. Eine Stelle nach Komma oder Punkt ist möglich.":p.Error,567,492,803,Rust,19,26);
            T("Deine Bestände bleiben unverändert.",567,582,814,16,Fade);
        }else{
            T($"Danach in der Kanne    {Litres(p.After.Litres)}    ·    {Euro.Show(formula.Price)}    ·    ca. {Math.Ceiling(p.Minutes)} Min.",567,437,811,21,Green,false,true);
            T($"Brunnen  −{Litres(formula.Input)}    ·    Tonne  −{Litres(formula.Barrel)}    ·    Weg  {Measures.Show(Decimals.From(p.Metres),Unit.Metre)}",567,479,808,17,Ink);
            T(formula.Filter?$"Konzentrat  {Litres(formula.Brine)}    ·    Energie  {Measures.Show(formula.Energy,Unit.KilowattHour)}    ·    Dienst im Preis enthalten":
                "Ohne Aufbereitung. Ein Teil der Salze kann sich im Beet anreichern.",567,514,819,16,Ink);
            if(WaterValues.Mix(p.After,S.Seed) is {} values){
                T($"Schätzung    pH {Ph(values.Ph)}    ·    EC {Fixed(values.Ec)} mS/cm    ·    {Fixed(values.Salt*p.After.Litres)} g Salze",567,556,814,17,Ink);
                T($"Calcium {Fixed(values.Calcium,1)} mg/l    ·    Magnesium {Fixed(values.Magnesium,1)} mg/l    ·    Härte {Fixed(values.Hardness,1)} °dH",567,590,810,16,Fade);
            }else T("Qualität unbekannt · zuerst die alte Füllung verbrauchen.",567,564,811,17,Rust);
        }
        T("Bei Abbruch bleiben bereits abgeholtes Wasser und bezahlte Leistungen erhalten.",545,654,865,16,Fade);
        RiskButton(544,695,249,51,confirmDrain?"Wirklich ablassen?":"Kanne leeren",()=>{
            if(!confirmDrain){confirmDrain=true;App.Tell($"{Litres(S.Water.Can)} gehen verloren. Nochmals bestätigen.");return;}
            if(App.Act(V.EmptyCan()))App.Open("jobs");
        },
            blocked:(S.Water.Can>0&&!V.Busy)?null:V.Busy?"Warte bis zum Arbeitsende.":"Die Kanne ist leer.",armed:confirmDrain,size:17);
        Button(804,695,229,51,"Zurücksetzen",()=>Apply(new(0,0,false)),size:17);
        Button(1052,695,359,51,"Mischung beauftragen",()=>{
            if(App.Act(V.CommissionBlend(p)))App.Open("jobs");
        },
            blocked:(valid&&p.Ok)?null:valid?p.Error:"Gib beide Mengen in Litern mit höchstens einer Nachkommastelle an.",primary:true);
    }
    void SamplePage(WaterLedger q){
        T("Wasserprobe",544,208,464,27,Ink,false,true);
        Choice("probe.place",544,249,362,WaterNames,samplePlace,n=>samplePlace=n,"Eine Probe benötigt 0,1 l am Entnahmeort.");
        Toggle("probe.lab",923,249,447,"Labor statt Schnellmessung",lab,n=>lab=n,"Örtlicher Analysedienst mit zusätzlicher Mineralanalyse.");
        var origin=(WaterOrigin)samplePlace;
        string why=V.ProbeBlock(origin,lab);
        T(why!=""?why:lab?"pH, EC, Härte, Alkalinität, Calcium und Magnesium":"pH und Leitfähigkeit · gröbere Auflösung",544,322,848,17,why==""?Green:Rust);
        Button(544,354,521,48,$"Probe nehmen   ·   0,1 l   ·   {Euro.Show(Valley.ProbeFee(lab))}",()=>{
            if(App.Act(V.ProbeWater(origin,lab)))App.Open("jobs");
        },true,why=="",control:"Wasserprobe nehmen",advice:why!=""?why:"Die Probe verbraucht 0,1 Liter. Sie beschreibt nur die aktuelle Füllung.");
        T($"LETZTE MESSUNGEN    /    {q.Samples.Count} VON 24",544,445,848,16,Green);
        if(q.Samples.Count==0)Hint("Eine Probe beschreibt die Füllung bei der Entnahme. Nach dem Nachfüllen oder nach Regen kann sich die Zusammensetzung ändern.",544,504,800,Fade,19);
        int y=476;
        foreach(var sample in q.Samples.Skip(3*readingPage).Take(3)){
            int digits=sample.Lab?2:1;
            var value=WaterValues.Mix(sample.Sample,S.Seed)!.Value;
            Box(544,y,867,67,new("e5eee7"),10);
            T($"Tag {sample.Day}    ·    {WaterNames[(int)sample.Place]}    ·    {(sample.Lab?"Labor":"Schnelltest")}    ·    pH {Ph(value.Ph,digits)}    ·    EC {Fixed(value.Ec,digits)} mS/cm",559,y+20,835,17,Ink);
            T(sample.Lab?$"{Fixed(value.Hardness,1)} °dH   ·   Alk. {Fixed(value.Alkalinity)} mmol/l   ·   Ca {Fixed(value.Calcium,1)} mg/l   ·   Mg {Fixed(value.Magnesium,1)} mg/l":
                "Mineralien unbekannt. Für Einzelwerte eine Laborprobe wählen.",559,y+46,835,16,Fade);
            y+=74;
        }
        DataArrows(q.Samples.Count,3,readingPage,n=>readingPage=n);
    }
    void DataArrows(int total,int step,int current,Action<int> change){
        PageButton(544,718,162,43,"Zurück",()=>change(current-1),
            blocked:(current>0)?null:"Du bist am Anfang der Liste.");
        T($"{current+1} / {Math.Max(1,(total+step-1)/step)}",719,739,177,17,Ink,true);
        PageButton(910,718,162,43,"Weiter",()=>change(current+1),
            blocked:((current+1)*step<total)?null:"Es gibt keine weiteren Einträge.");
    }
    void SoilPage(){
        T("Salze im Wurzelraum",544,202,581,27,Ink,false,true);
        Button(1165,183,244,40,"Salzkarte",OpenSalinity,false,size:17);
        Hint("ECe ist eine Schätzung für den Boden. Hohe Salzfracht erschwert die Wasseraufnahme. Zwei belastete Wachstumstage senken die Güte einmalig. Unter Glas fehlt die Auswaschung durch Regen.",544,251,847,Ink,17,24);
        T(V.Diary.SiteEffects?"Standorteffekte aktiv    ·    nur für Kulturen mit Vergleichswert":"Standorteffekte pausiert    ·    keine zusätzliche Belastung",544,328,855,16,Green);
        if(saltRows.Length==0)T("Sobald du ein Beet anlegst, findest du es hier.",544,415,800,18,Fade);
        int y=358;
        foreach(var (tile,ec,limit) in saltRows.Skip(rootPage*4).Take(4)){
            bool risk=ec>limit;
            string name=tile.Crop==""?"Freies Beet":tile.Definition.Name;
            Box(544,y,865,76,new("e5eee7"));
            T($"{name}   ·   {tile.Id}     ECe ≈ {Fixed(ec)} dS/m"+(limit==null?"    ·    ohne Grenzwert":$"    ·    Richtwert {Fixed(limit.Value)} dS/m"),561,y+21,649,17,Ink);
            T((risk?"Erhöht · salzärmer gießen":"Bodenbilanz seit Aktivierung")+$"    ·    Standortstress {tile.Exposure}/2",561,y+51,637,16,risk?Rust:Green);
            NoticeButton(1222,y+15,166,45,"Zum Beet",()=>App.Inspect(tile.Id,true),risk,size:17,control:"Salzbeet "+tile.Id);
            y+=84;
        }
        DataArrows(saltRows.Length,4,rootPage,n=>rootPage=n);
        Button(1102,718,303,43,"Beetvergleich",()=>OpenStudies(),false);
    }
    void BalancePage(WaterLedger q){
        T($"Bilanz seit Tag {q.Since}",544,205,831,27,Ink,false,true);
        void Pair(int row,string label,string value){
            int y=263+row*40;
            T(label,548,y,491,18,Ink);
            T(value,1051,y,348,18,Green,false,false,true);
        }
        Pair(0,"Anfangsmenge · Herkunft unbekannt",Litres(q.InitialLegacy));
        Pair(1,"Entnahme am Brunnen",Litres(q.Withdrawn));
        Pair(2,"Aufgefangener Niederschlag",Litres(q.Caught));
        Pair(3,"Verbrauch einschließlich Proben und Ablassen",Litres(q.Used.Litres));
        Pair(4,"Abgeführtes Konzentrat",Litres(q.Rejected));
        Pair(5,"Kanne und Tonne",Litres(q.Can.Litres+q.Tank.Litres));
        Pair(6,"Salze aus bekannten Quellen",Fixed(q.TotalGrams())+" g");
        Pair(7,"Davon im Wurzelraum",Fixed(q.Root.Values.Sum())+" g");
        Pair(8,"Davon im Konzentrat",Fixed(q.BrineGrams())+" g");
        Pair(9,"In Vorräten / sonstiger Austrag",Fixed(WaterValues.SaltGrams(q.Can+q.Tank,S.Seed))+" g / "+Fixed(q.Out)+" g");
        Pair(10,"Aufbereitung · verrechnete Energie",Measures.Show(q.Rejected*.012m,Unit.KilowattHour));
        Pair(11,"Aufbereitung bezahlt / noch im Vorrat",Euro.Show(q.TreatmentPaid)+" / "+Euro.Show(Euro.Round(q.CanCost+q.TankCost)));
        T("Direkter Regen wirkt im Beet. Der Kostenanteil im Vorrat ist bereits bezahlt.",545,748,837,17,Fade);
    }
}
