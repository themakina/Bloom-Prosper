using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Seed bank and breeding book. The window reads the book and sends the same
// commands as the tools: choose a lot for sowing, name a line, order a cross.
// Heritable traits, the state of a seed lot and the care of a bed stay in
// separate blocks so that none of them is mistaken for another.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] seedCrops=Main.CropsList.Where(Valley.SeedCrop).ToArray();  // ↳ Initialisiert seedCrops mit ein Array aus Main.CropsList.Where(Valley.SeedCrop)
    // Kulturen der Saatgutbank: Erbse und Buschbohne immer, andere Kulturen ab der ersten gelieferten Handelssorte (BP-036.04).
    string[] BankCrops()=>[..seedCrops,..Main.CropsList.Where(k=>!Valley.SeedCrop(k)&&V.BankCrop(k))];  // ↳ Dieselbe Regel wie Saatplan und Beetinspektor. Eine Kultur bleibt in der Liste, auch wenn ihre Sorte aufgebraucht ist.
    static string SortCount(int n)=>n==1?"1 Handelssorte":$"{n} Handelssorten";  // ↳ Zählt gekaufte Sorten getrennt von eigenen Linien.
    static readonly string[] bankFilters=["Alle Linien","Mit Saat im Vorrat","Benannte Sorten","Zurzeit auf einem Beet"];  // ↳ Initialisiert bankFilters mit ["Alle Linien","Mit Saat im Vorrat"…
    static readonly string[] bankTabs=["Merkmale","Stammbaum","Zuchthistorie","Kreuzen"];  // ↳ Initialisiert bankTabs mit ["Merkmale","Stammbaum","Zuchthistorie"…
    static readonly Color bankRow=new("edf2ec");  // ↳ Initialisiert bankRow mit eine neue Instanz mit ("edf2ec")
    const int BankRows=9,LogRows=8,CrossRows=4;  // ↳ Legt BankRows, LogRows, CrossRows vom Typ int an
    string bankCrop="pea",bankName="",bankNote="";  // ↳ Legt bankCrop, bankName, bankNote vom Typ string an
    bool bankLogFits=true,bankDiscard;  // ↳ Legt bankLogFits, bankDiscard vom Typ bool an
    int bankLine,bankTab,bankPage,bankFilter,bankOrder,bankLogPage,bankScope,bankMother,bankFather,bankMotherPage,bankFatherPage,bankDraft=-1;  // ↳ Legt bankLine, bankTab, bankPage, bankFilter, bankOrder, bankLogPage, bankScope, bankMother, bankFather, bankMotherPage, bankFatherPage, bankDraft vom Typ int an

    internal void ResetSeedBank(){  // ↳ Definiert die Aktion ResetSeedBank
        bankCrop=seedCrops[0];bankName="";bankDraft=-1;bankDiscard=false;  // ↳ Setzt bankCrop auf seedCrops[0]
        bankLine=bankTab=bankPage=bankFilter=bankOrder=bankLogPage=bankScope=bankMother=bankFather=bankMotherPage=bankFatherPage=0;  // ↳ Setzt bankLine auf bankTab=bankPage=bankFilter=bankOrder…
    }  // ↳ Ende von ResetSeedBank
    // Opens at a crop, a line or the line of a bed. A flowering bed leads to the crossing tab.
    internal void OpenSeedBank(string? crop=null,int line=0,int bed=0,int tab=-1){  // ↳ Definiert die Aktion OpenSeedBank
        App.Open("seedbank");  // ↳ Ruft App.Open mit "seedbank" auf
        ResetSeedBank();  // ↳ Ruft ResetSeedBank auf
        if(bed!=0&&F.Find(bed) is {Crop.Length:>0} t&&Valley.LineCrop(t.Crop)&&V.By(bed) is {Grows:true,Owner:0}){  // ↳ Auch Beete mit einer Handelssorte öffnen ihre Saat.
            var strain=V.StrainOf(t);  // ↳ Initialisiert strain mit V.StrainOf(t)
            crop=t.Crop;line=strain.Trade?0:strain.Id;bankMother=bed;  // ↳ Setzt crop auf t.Crop
            if(tab<0&&Valley.SeedCrop(t.Crop)&&V.InBloom(t))tab=3;  // ↳ Zum Kreuzen nur bei Erbse und Buschbohne.
        }  // ↳ Ende von Bedingung bed!=0&&F.Find(bed) is {Crop…
        if(line!=0&&V.Line(line) is {Founder:false} known)crop=known.Crop;else line=0;  // ↳ Setzt crop auf known.Crop, falls line!=0&&V.Line(line) is {Founder:false}…
        bankCrop=crop!=null&&BankCrops().Contains(crop)?crop:seedCrops.FirstOrDefault(k=>V.SeedLines(k).Any())??seedCrops[0];  // ↳ Kulturen ohne Linie und ohne gelieferte Sorte öffnen bei der ersten Kultur mit Linien.
        bankLine=line;bankTab=Math.Clamp(tab,0,bankTabs.Length-1);  // ↳ Setzt bankLine auf line
        bankPage=Math.Max(0,BankList().FindIndex(l=>!l.Trade&&l.Id==bankLine))/BankRows;  // ↳ Setzt bankPage auf Math.Max(0,BankList().FindIndex(l=>!l…
    }  // ↳ Ende von OpenSeedBank
    internal (string Crop,int Line,int Tab,int Mother,int Father) SeedBankView=>(bankCrop,bankLine,bankTab,bankMother,bankFather);  // ↳ SeedBankView liefert (bankCrop,bankLine,bankTab,bankMother…
    // The weather stress line of the care block as drawn, and whether it fits its place without being cut.
    internal string SeedCondition {get;private set;}="";  // ↳ Sichtbaren Keimkrafthinweis der ausgewählten Linie für die Bedienprobe festhalten.
    internal string SeedBankNote=>bankNote;  // ↳ SeedBankNote liefert bankNote
    internal bool SeedBankNoteFits=>Body.GetStringSize(bankNote,fontSize:13).X<=378;  // ↳ SeedBankNoteFits liefert Body.GetStringSize(bankNote,fontSize:13)…
    // Effects of trait levels that would not fit the column of the traits page at full size, with their width.
    internal string[] TraitEffectMisfits=>Enum.GetValues<Trait>().SelectMany(trait=>Enumerable.Range(0,5).Select(score=>Genome.Effect(trait,score)))  // ↳ TraitEffectMisfits liefert ein Array aus Enum.GetValues<Trait>().SelectMany(trait…
        .Select(text=>(text,width:Body.GetStringSize(text,fontSize:14).X)).Where(e=>e.width>329).Select(e=>$"{e.text} ({e.width:0} px)").ToArray();  // ↳ Ergänzt die Argumente von Enum.GetValues<Trait>()…
    // True while every note of the breeding history drawn last stands in its row without being cut.
    internal bool SeedBankLogFits=>bankLogFits;  // ↳ SeedBankLogFits liefert bankLogFits
    // The reason shown at a locked control, for checks of the visible blocking reasons.
    internal string BlockReason(string control)=>hints.LastOrDefault(h=>h.label==control&&!h.allowed).tip??"";  // ↳ BlockReason liefert hints.LastOrDefault… oder ersatzweise ""
    // The explanation an open control carries, for checks of what a click will do.
    internal string ControlTip(string control)=>hints.LastOrDefault(h=>h.label==control&&h.allowed).tip??"";  // ↳ ControlTip liefert hints.LastOrDefault… oder ersatzweise ""
    // Caption of the traits block as drawn: it names the selection while one is chosen.
    string bankCaption="";  // ↳ Initialisiert bankCaption mit ""
    internal string SeedBankCaption=>bankCaption;  // ↳ SeedBankCaption liefert bankCaption
    internal bool SeedBankCaptionFits=>Body.GetStringSize(bankCaption,fontSize:15).X<=330;  // ↳ SeedBankCaptionFits liefert Body.GetStringSize(bankCaption,fontSize:15…
    // Die Hinweiszeile hat 1277 Pixel Platz. Vor einer Kürzung kann die Schrift bis auf 13 Pixel schrumpfen.
    // Der Hofrang vergrößert die Auslese (BP-038.10).
    internal string SelectionTip(string crop,Trait trait)=>$"Auslese auf {Genome.Traits[(int)trait]}: Beim Saatgewinnen von {Valley.Content.Goods[crop].Name} "+  // ↳ SelectionTip liefert $"Auslese auf {Genome.Traits[(int)trait]}:…
        $"bleibt der beste von {V.SelectionPool} Nachkommen, dafür eine Saatportion weniger."+(V.SelectionOutlook() is {Length:>0} later?" "+later:"");  // ↳ Ergänzt die Deklaration von SelectionTip
    internal bool SeedBankTipFits(string tip)=>Body.GetStringSize(tip,fontSize:13).X<=1277;  // ↳ SeedBankTipFits liefert Body.GetStringSize(tip,fontSize:13).X<…
    void SelectLine(int id){bankLine=id;bankLogPage=0;bankDraft=-1;bankDiscard=false;}  // ↳ Definiert die Aktion SelectLine
    static string Portions(int n)=>n==1?"1 Portion":$"{n} Portionen";  // ↳ Portions liefert je nach n==1 entweder "1 Portion" oder $"{n} Portionen"
    // What a lot has done so far. These are counts of the lot, not traits of the line.
    static string Tally(Strain line,bool brief=false)=>brief?$"{(line.Variety!=null?"Erhalten":"Gewonnen")} {line.Saved}   ·   Aussaaten {line.Sown}   ·   Ernte {line.Picked} Stück":  // ↳ Eine Handelssorte zählt gelieferte und nachgezogene Portionen.
        $"{Portions(line.Saved)} {(line.Variety!=null?"erhalten":"gewonnen")}   ·   {(line.Sown==1?"1 Aussaat":line.Sown+" Aussaaten")}   ·   Ernte {line.Picked} Stück";  // ↳ Ergänzt die Deklaration von Tally
    static string Spacing(int density)=>density switch{-2=>"Einzelpflanze",-1=>"weit",1=>"eng",_=>"normal"};  // ↳ Spacing liefert den passenden Fall für density

    // Trade seed first: it is the start of every line and always available as a choice.
    List<Strain> BankList(){  // ↳ Definiert BankList mit Rückgabetyp List<Strain>
        IEnumerable<Strain> own=[..V.SortLines(bankCrop),..V.SeedLines(bankCrop)];  // ↳ Gekaufte Handelssorten stehen mit den eigenen Linien in der Liste.
        own=bankFilter switch{  // ↳ Setzt own auf den passenden Fall für bankFilter
            1=>own.Where(l=>l.Seeds>0),2=>own.Where(l=>l.Name!=null),3=>own.Where(l=>V.BedsOf(bankCrop,l.Id).Any()),_=>own  // ↳ Für 1 gilt die Auswahl nach (l=>l.Seeds>0)
        };  // ↳ Ende von BankList
        own=bankOrder switch{  // ↳ Setzt own auf den passenden Fall für bankOrder
            1=>own.OrderByDescending(l=>l.Seeds).ThenByDescending(l=>l.Id),  // ↳ Für 1 gilt own.OrderByDescending(l=>l.Seeds)…
            2=>own.OrderByDescending(l=>l.Stability).ThenByDescending(l=>l.Id),  // ↳ Für 2 gilt own.OrderByDescending(l=>l.Stability)…
            3=>own.OrderByDescending(l=>l.Rarity).ThenByDescending(l=>l.Id),  // ↳ Für 3 gilt own.OrderByDescending(l=>l.Rarity)…
            _=>own.OrderByDescending(l=>l.Id)  // ↳ Neueste zuerst, Sorten nach ihrer ersten Lieferung.
        };  // ↳ Ende von BankList
        return [V.TradeSeed(bankCrop),..own];  // ↳ Liefert [V.TradeSeed(bankCrop),..own]
    }  // ↳ Ende von BankList

    // Zahlen des Zuchtbuchs im Titel und in der Übersicht. Eine Linie, Kreuzung, Hofsorte oder Mutation steht in der
    // Einzahl (BP-105.06), die Proben lesen dieselben Sätze.
    internal static string BookCount(BreedingTally book)=>$"{Many(book.Lines,"Linie","Linien")}   ·   {Many(book.Named,"Hofsorte","Hofsorten")}";  // ↳ Etwa „1 Linie · 0 Hofsorten“.
    internal static string BookSummary(BreedingTally book)=>$"{Many(book.Lines,"Linie","Linien")} gezogen   ·   {Many(book.Crosses,"Kreuzung","Kreuzungen")}   ·   {Many(book.Named,"Hofsorte","Hofsorten")}   ·   "+  // ↳ Linien, Kreuzungen und Hofsorten.
        $"{book.Stable} samenfest   ·   höchste Generation {book.TopGeneration}   ·   {book.Rare} selten   ·   {Many(book.Mutations,"Mutation","Mutationen")}";  // ↳ Stand der Zucht, „samenfest“ und „selten“ ohne Hauptwort.
    void SeedBankWindow(){  // ↳ Definiert die Aktion SeedBankWindow
        var bankCrops=BankCrops();  // ↳ Erbse, Buschbohne und Kulturen mit gelieferten Handelssorten.
        if(!bankCrops.Contains(bankCrop))bankCrop=seedCrops[0];  // ↳ Eine unbekannte Kultur fällt auf die erste Saatkultur zurück.
        var book=V.BreedingRecord();  // ↳ Initialisiert book mit V.BreedingRecord()
        Modal(139,65,1322,745,$"Zuchtbuch    /    {F.Stamp}    /    {BookCount(book)}","Saatgutbank");  // ↳ Titel mit Linien und Hofsorten.
        LinkButton(1037,104,150,43,"Aussaat",()=>{App.Crop=bankCrop;App.SwitchTool("sow");},size:17,control:"Zur Aussaat",  // ↳ Ruft LinkButton auf
            advice:"Öffnet das Saatmenü mit dieser Kultur. Der gewählte Saatposten gilt für das nächste Beet.");  // ↳ Übergibt "Öffnet das Saatmenü mit dieser Kultur.…
        LinkButton(1197,104,151,43,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[bankCrop].Ref),size:17);  // ↳ Ruft LinkButton auf
        var crops=bankCrops.Select(k=>{  // ↳ Beschriftet jede Kultur mit ihren Linien und Sorten.
            int n=V.SeedLines(k).Count(),m=V.SortLines(k).Count();  // ↳ Eigene Linien und gekaufte Sorten getrennt zählen.
            string lines=n==0?"":n==1?"1 Linie":$"{n} Linien",sorts=m==0?"":m==1?"1 Sorte":$"{m} Sorten";  // ↳ Leere Teile entfallen.
            return Valley.Content.Goods[k].Name+(n+m==0?"":"   ·   "+string.Join(", ",new[]{lines,sorts}.Where(x=>x!="")));  // ↳ Ohne Linie und Sorte nur der Name.
        }).ToArray();  // ↳ Ende von anonyme Funktion
        Choice("seedbank.crop",169,187,213,crops,Math.Max(0,Array.IndexOf(bankCrops,bankCrop)),i=>{  // ↳ Ruft Choice auf
            bankCrop=bankCrops[i];bankPage=bankMother=bankFather=bankMotherPage=bankFatherPage=0;SelectLine(0);  // ↳ Wechselt die Kultur und beginnt bei der Handelssaat.
        },"Kultur wählen. Züchten lassen sich bisher Erbse und Buschbohne. Gekaufte Handelssorten stehen bei ihrer Kultur.");  // ↳ Ende von anonyme Funktion
        Choice("seedbank.filter",392,187,215,bankFilters,bankFilter,i=>{bankFilter=i;bankPage=0;},"Linien eingrenzen. Handelssaat bleibt immer sichtbar.");  // ↳ Ruft Choice auf
        var rows=BankList();  // ↳ Initialisiert rows mit BankList()
        int sortRows=rows.Count(l=>l.Variety!=null);  // ↳ Gekaufte Sorten in der Liste.
        string listed=Valley.SeedCrop(bankCrop)?$"{rows.Count-1-sortRows} eigene Linien"+(sortRows==0?"":", "+SortCount(sortRows)):SortCount(sortRows);  // ↳ Ohne Saatgewinnung gibt es keine eigenen Linien.
        Choice("seedbank.order",169,233,438,[$"{listed}   ·   neueste zuerst","Größter Vorrat zuerst","Höchste Stabilität zuerst","Seltenste zuerst"],  // ↳ Ruft Choice auf
            bankOrder,i=>{bankOrder=i;bankPage=0;},"Liste der eigenen Linien sortieren.");  // ↳ Übergibt bankOrder
        var line=bankLine!=0&&V.Line(bankLine) is {Founder:false} own&&own.Crop==bankCrop?own:V.TradeSeed(bankCrop);  // ↳ Initialisiert line mit je nach bankLine!=0&&V.Line… entweder own oder V.TradeSeed…
        if(line.Trade)bankLine=0;  // ↳ Setzt bankLine auf 0, falls line.Trade
        if(bankLine!=0&&V.InnLetter(bankLine) is {} letter)LinkButton(830,104,197,43,"Zum Gasthaus",()=>ReturnToInn(letter.Line),size:17,control:"Zuchtbuch Einladung");  // ↳ Kehrt aus der gewählten Hofsorte zur zugehörigen Einladung zurück.
        bankPage=Math.Clamp(bankPage,0,Math.Max(0,(rows.Count-1)/BankRows));  // ↳ Setzt bankPage auf den begrenzten Wert aus (bankPage,0,Math.Max(0,(rows.Count-1…
        int chosen=V.ChosenSeed(bankCrop),row=0;  // ↳ Legt chosen, row vom Typ int an
        foreach(var l in rows.Skip(bankPage*BankRows).Take(BankRows)){  // ↳ Verarbeitet jedes l aus rows.Skip(bankPage*BankRows).Take(BankRows…
            int y=281+row++*51,id=l.Trade?0:l.Id;  // ↳ Legt y, id vom Typ int an
            bool selected=id==bankLine;  // ↳ Initialisiert selected mit id==bankLine
            var rect=new Rect2(169,y,438,47);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Saatposten "+id,()=>SelectLine(id),selected);  // ↳ Ruft RowCard auf
            Icon(bankCrop,197,y+24,36);  // ↳ Ruft Icon auf
            T(V.StrainName(l),224,y+15,236,17,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(Valley.Standing(l)+$"   ·   {l.Stability} %",224,y+35,250,14,selected?Sub:Fade);  // ↳ Ruft T auf
            int stock=l.Trade?V.TradeStock(bankCrop):l.Seeds;  // ↳ Initialisiert stock mit je nach l.Trade entweder V.TradeStock… oder l.Seeds
            T("× "+stock,470,y+15,122,17,selected?Ochre:stock>0?Ink:Fade,false,false,true);  // ↳ Ruft T auf
            T(chosen==id?(l.Trade?"Nach Vorrat":"Aussaat gewählt"):l.Trade?"":Valley.RarityName(l.Rarity),478,y+35,114,14,selected?Ochre:Green,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über rows.Skip(bankPage*BankRows)…
        PageButton(169,741,130,42,"Zurück",()=>bankPage--,blocked:bankPage>0?null:"Du bist am Anfang der Liste.",control:"Linien zurück");  // ↳ Ruft PageButton auf
        T($"{bankPage+1} / {Math.Max(1,(rows.Count+BankRows-1)/BankRows)}",308,761,151,17,Ink,true);  // ↳ Ruft T auf
        PageButton(477,741,130,42,"Weiter",()=>bankPage++,blocked:(bankPage+1)*BankRows<rows.Count?null:"Es gibt keine weiteren Linien.",control:"Linien weiter");  // ↳ Ruft PageButton auf

        Box(639,187,788,137,Pine,19);  // ↳ Ruft Box auf
        Icon(bankCrop,701,254,89);  // ↳ Ruft Icon auf
        T(V.StrainTitle(line),760,222,430,30,Milk,false,true);  // ↳ Ruft T auf
        T(Valley.Standing(line)+(line.Trade||line.Variety!=null?"":$"   ·   Generation {line.Generation}")+(line.Variety!=null?"":$"   ·   F{line.Filial}")+$"   ·   {line.Stability} % stabil",760,258,430,18,Sub);  // ↳ Eine Handelssorte hat am Hof keine Generationen.
        T("Herkunft   ·   "+V.Origin(line),760,293,641,15,Ochre);  // ↳ Ruft T auf
        bool active=chosen==bankLine;  // ↳ Initialisiert active mit chosen==bankLine
        int free=V.FreeOf(bankCrop,bankLine);  // ↳ Initialisiert free mit V.FreeOf(bankCrop,bankLine)
        // Der gewählte Saatposten ist eine dauerhafte Auswahl und trägt deshalb die Auswahlmarke, nicht die Farbe der Haupthandlung.
        ChoiceButton(1204,205,197,40,active?(line.Trade?"Aussaat nach Vorrat":"Für Aussaat gewählt"):line.Trade?"Nach Vorrat säen":"Für Aussaat wählen",  // ↳ Ruft ChoiceButton auf
            ()=>App.Act(V.ChooseSeed(bankCrop,active?0:bankLine)),  // ↳ Übergibt ()=>App.Act(V.ChooseSeed(bankCrop…
            blocked:!line.Trade&&line.Seeds==0?$"Von {V.StrainName(line)} liegt keine Saat in der Saatgutbank. "+(line.Variety==null?"Saat gewinnst du an einem samenreifen Beet dieser Linie.":  // ↳ Eigene Linien wachsen nur am Beet nach.
                Valley.SeedCrop(bankCrop)?"Neue Saat gibt es im Fachmarkt oder an einem samenreifen Beet dieser Sorte.":"Neue Saat dieser Sorte gibt es im Fachmarkt."):null,  // ↳ Handelssorten kommen aus dem Fachmarkt.
            selected:active,dark:true,size:16,control:"Saat wählen",  // ↳ Übergibt active
            advice:line.Trade?(!Valley.SeedCrop(bankCrop)?"Ohne Wahl nimmt die Aussaat zuerst Handelssaat, danach gekaufte Sorten.":  // ↳ Ohne Saatgewinnung gibt es keine eigenen Posten.
                V.SortLines(bankCrop).Any()?"Ohne Wahl nimmt die Aussaat zuerst Handelssaat, danach gekaufte Sorten, dann eigene Saatposten.":  // ↳ Reihenfolge wie im Kern.
                "Ohne Wahl nimmt die Aussaat zuerst Handelssaat, danach den ältesten eigenen Saatposten."):  // ↳ Übergibt line.Trade?"Ohne Wahl nimmt die Aussaat…
                active?"Ein weiterer Klick hebt die Wahl auf. Dann folgt die Aussaat wieder dem Vorrat.":"Das nächste Beet dieser Kultur wird mit diesem Saatposten bestellt.");  // ↳ Ergänzt die Argumente von ChoiceButton
        if(line.Trade)T(Portions(free)+" frei",1204,262,197,15,Sub,true);  // ↳ Ruft T auf, falls line.Trade
        else{  // ↳ Führt den Alternativzweig aus
            // Eigene Saat, die keiner mehr braucht, verlässt die Saatgutbank nach einer Rückfrage. Die Linie bleibt im Zuchtbuch.
            var drop=V.CanDiscardSeed(bankLine);  // ↳ Initialisiert drop mit V.CanDiscardSeed(bankLine)
            if(!drop.Ok)bankDiscard=false;  // ↳ Setzt bankDiscard auf false, falls !drop.Ok
            RiskButton(1204,251,197,32,bankDiscard?"Ja, verwerfen":"Saat verwerfen",()=>{  // ↳ Ruft RiskButton auf
                if(!bankDiscard){bankDiscard=true;return;}  // ↳ Führt den Zweig aus, wenn !bankDiscard
                if(App.Act(V.DiscardSeed(bankLine)))bankDiscard=false;  // ↳ Setzt bankDiscard auf false, falls App.Act(V.DiscardSeed(bankLine))
            },drop.Ok?null:drop.Message,bankDiscard,true,15,"Saat verwerfen",drop.Message+" Ihr Saatwert wird als Verlust gebucht.");  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Alternativzweig
        for(int i=0;i<bankTabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<bankTabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(639+i*199,336,191,40,bankTabs[i],()=>bankTab=tab,bankTab==i,size:17,control:"Zucht "+bankTabs[i]);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        switch(bankTab){  // ↳ Wählt den Fall für bankTab
            case 1:PedigreeTab(line);break;  // ↳ Behandelt den Wert 1
            case 2:BreedingLogTab(line);break;  // ↳ Behandelt den Wert 2
            case 3:CrossTab();break;  // ↳ Behandelt den Wert 3
            default:TraitsTab(line,free);break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für bankTab
    }  // ↳ Ende von SeedBankWindow

    void TraitsTab(Strain line,int free){  // ↳ Definiert die Aktion TraitsTab
        bankNote="";  // ↳ Setzt bankNote auf ""
        var selection=V.Selection(bankCrop);  // ↳ Initialisiert selection mit V.Selection(bankCrop)
        bool breeds=Valley.SeedCrop(bankCrop);  // ↳ Nur Erbse und Buschbohne geben Saat und damit Anlagen weiter.
        bankCaption=!breeds?"ERBANLAGEN   ·   AUS DEM HANDEL":selection is {} chosen?$"ERBANLAGEN   ·   AUSLESE {Valley.TraitShort(chosen).ToUpperInvariant()}":"ERBANLAGEN   ·   WERDEN VERERBT";  // ↳ Ohne Saatgewinnung gibt es keine Auslese.
        T(bankCaption,645,402,330,15,Green);  // ↳ Ruft T auf
        Gist("Seltenheit   ·   "+Valley.RarityName(line.Rarity)+"   ·   "+Valley.RarityNote(line),985,402,436,14,line.Rarity>=2?Rust:Fade,true);  // ↳ Viele Besonderheiten enden vor einem „ · “, der volle Text steht am Zeiger (BP-105.05).
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var trait in Enum.GetValues<Trait>()){  // ↳ Verarbeitet jedes trait aus Enum.GetValues<Trait>()
            int y=418+row++*36,score=line.Score(trait);  // ↳ Legt y, score vom Typ int an
            // A row chooses the trait the seed of this crop is selected on when it is saved. A second click lifts it.
            bool on=selection==trait;  // ↳ Initialisiert on mit selection==trait
            var pick=trait;  // ↳ Initialisiert pick mit trait
            if(!breeds)Box(639,y,788,32,bankRow,8);  // ↳ Ohne Saatgewinnung ist die Zeile nur eine Anzeige.
            else RowCard(new Rect2(639,y,788,32),"Auslese "+Genome.Traits[(int)trait],()=>App.Act(V.SetSelection(bankCrop,on?null:pick)),selected:on,  // ↳ Ruft RowCard auf
                tip:on?$"Auslese auf {Genome.Traits[(int)trait]} aufheben. Jede Saatgewinnung bringt dann wieder die volle Saat.":  // ↳ Übergibt on?$"Auslese auf {Genome.Traits[(int)trait…
                    SelectionTip(bankCrop,trait),radius:8);  // ↳ Ruft SelectionTip auf
            T(Genome.Traits[(int)trait],653,y+16,146,17,Ink,false,true);  // ↳ Ruft T auf
            // The pips are too small for the surface mapping of boxes, so they take the bright state colours directly.
            for(int i=0;i<5;i++)Box(804+i*20,y+9,15,14,i<=score?(score>=3?Positive:score<=1?Fault:Ochre):Botanical.Hover,4);  // ↳ Wiederholt den Schritt, solange i<5
            T($"{score+1} von 5   ·   {Genome.Level(score)}",912,y+16,172,15,Ink);  // ↳ Ruft T auf
            T(Genome.Effect(trait,score),1092,y+16,329,14,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über Enum.GetValues<Trait>()
        Box(639,564,788,72,new("f6eadb"),8);  // ↳ Ruft Box auf
        T("Aussehen   ·   "+Valley.Looks(line),653,580,762,15,Ink);  // ↳ Ruft T auf
        int pure=Enumerable.Range(0,Genome.Loci).Count(i=>Genome.At(line.Genes,i)!=1);  // ↳ Initialisiert pure mit Enumerable.Range(0,Genome.Loci).Count(i…
        bool nameable=line.Stability>=SeedBank.NameStability;  // ↳ Initialisiert nameable mit line.Stability>=SeedBank.NameStability
        T($"Sortenstabilität {line.Stability} %   ·   {pure} von {Genome.Loci} Anlagen reinerbig"+(nameable||line.Trade||line.Variety!=null?"":$"   ·   Sortenname ab {SeedBank.NameStability} %"),653,601,520,15,Ink);  // ↳ Handelssorten tragen ihren Namen bereits.
        Meter(1187,598,228,line.Stability*.01,nameable?Positive:Ochre,true);  // ↳ Ruft Meter auf
        if(!breeds)T("Kein Nachbau   ·   Saat dieser Kultur gibt es nur im Fachmarkt",653,622,762,14,Fade);  // ↳ Ohne Saatgewinnung gibt es keine Nachkommen.
        else T((line.Stability==100?"Nachbau sortenecht":"Nachbau ohne Kreuzung")+"   ·   "+Valley.Prospect(line,line)+"   (von 5)",653,622,762,14,line.Stability==100?Green:Fade);  // ↳ Ruft T auf

        T("SAATPOSTEN   ·   ZUSTAND DER SAAT, NICHT VERERBT",645,656,378,14,Green);  // ↳ Zeichnet den Text „SAATPOSTEN  ·  ZUSTAND DER SAAT, NICHT VERERBT“
        if(line.Trade){  // ↳ Führt den Zweig aus, wenn line.Trade
            T($"Vorrat   {Portions(V.TradeStock(bankCrop))}   ·   {free} frei   ·   Saatgüte {Valley.Content.Quality[V.SeedGrade(bankCrop)]}",645,680,378,15,Ink);  // ↳ Ruft T auf
            T("Zugekauft im Fachmarkt oder als Geschenk im Handel.",645,702,378,14,Fade);  // ↳ Zeichnet den Text „Zugekauft im Fachmarkt oder als Geschenk im Handel.“
            SeedCondition=breeds?"Jede eigene Saatgewinnung beginnt eine neue Linie.":"Von dieser Kultur gewinnst du keine eigene Saat.";  // ↳ Handelssaat trägt keine Lagerzeit einer eigenen Linie. Nur züchtbare Kulturen beginnen eigene Linien.
        }else if(line.Variety!=null){  // ↳ Gekaufte Handelssorte (BP-036.04).
            T($"Vorrat   {Portions(line.Seeds)}   ·   {free} frei   ·   Saatgüte {Valley.Content.Quality[line.SeedGrade]}",645,680,378,15,Ink);  // ↳ Vorrat dieser Sorte im Saatlager.
            T(Tally(line,true),645,702,378,14,Fade);  // ↳ Gelieferte und nachgezogene Portionen.
            SeedCondition=breeds?"Gekauft im Fachmarkt, eigene Saat bleibt hier.":"Gekauft im Fachmarkt, wie Handelssaat gelagert.";  // ↳ Nennt, woher Nachschub kommt. Wie Handelssaat ohne Lagerzeit.
        }else{  // ↳ Ende von Bedingung line.Trade
            T($"Vorrat   {Portions(line.Seeds)}   ·   {free} frei   ·   Saatgüte {Valley.Content.Quality[line.SeedGrade]}",645,680,378,15,Ink);  // ↳ Ruft T auf
            T(Tally(line,true),645,702,378,14,Fade);  // ↳ Ruft T auf
            SeedCondition=line.Seeds==0?"Keine Portion auf Lager":$"Ø {line.StoredSeasons} Saisons · Keimkraft {line.Wear switch{0=>"voll",1=>"reduziert",_=>"schwach"}} · Saat {Valley.Content.Quality[line.SowingGrade]}";  // ↳ Vorratsalter und wirksame Güte vor dem Wählen nennen.
        }  // ↳ Ende von Alternativzweig
        T(SeedCondition,645,722,378,14,Fade);  // ↳ Die ursprüngliche Güte bleibt zwei Zeilen darüber sichtbar.
        T("PFLEGE, ANBAU, ERNTEGÜTE   ·   NICHT VERERBT",1049,656,378,14,Green);  // ↳ Zeichnet den Text „PFLEGE, ANBAU, ERNTEGÜTE  ·  NICHT VERERBT“
        var beds=V.BedsOf(bankCrop,bankLine).OrderBy(t=>t.Id).ToList();  // ↳ Initialisiert beds mit eine Liste aus V.BedsOf(bankCrop,bankLine).OrderBy(t=>t…
        if(beds.Count==0){  // ↳ Führt den Zweig aus, wenn beds.Count==0
            T("Dieser Saatposten steht zurzeit auf keinem Beet.",1049,680,378,15,Ink);  // ↳ Zeichnet den Text „Dieser Saatposten steht zurzeit auf keinem Beet.“
            T("Gießen, Jäten, Abstand und Standort bestimmen dort",1049,702,378,14,Fade);  // ↳ Zeichnet den Text „Gießen, Jäten, Abstand und Standort bestimmen dort“
            T("Güte und Verlust. Die Erbanlagen bleiben gleich.",1049,722,378,14,Fade);  // ↳ Zeichnet den Text „Güte und Verlust. Die Erbanlagen bleiben gleich.“
        }else{  // ↳ Ende von Bedingung beds.Count==0
            int n=0;  // ↳ Initialisiert n mit 0
            foreach(var t in beds.Take(2)){  // ↳ Verarbeitet jedes t aus beds.Take(2)
                int y=668+n++*24,id=t.Id;  // ↳ Legt y, id vom Typ int an
                var rect=new Rect2(1043,y,384,22);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
                RowCard(rect,"Beet der Linie "+id,()=>App.Inspect(id,true),radius:6);  // ↳ Ruft RowCard auf
                T($"Beet {id}   ·   {Spacing(t.Density)}   ·   Feuchte {V.Game.Moisture(t)} %   ·   "+(t.Weed?"Unkraut   ·   ":"")+  // ↳ Ruft T auf
                    (t.Exposure>0?$"Stress {t.Exposure}/2   ·   ":"")+"Güte "+Valley.Content.Quality[V.Game.Grade(t)],1051,y+11,368,14,Ink);  // ↳ Ergänzt die Argumente von T
            }  // ↳ Ende von Schleife über beds.Take(2)
            // In a dry or wet spell the line shows here how its hardiness counts the nights of its hardest hit bed.
            var hit=beds.Select(t=>(Bed:t,Dry:V.History(t)?.Thirst??0,Wet:V.History(t)?.Rot??0))  // ↳ Initialisiert hit mit beds.Select(t=>(Bed:t,Dry:V.History(t)?…
                .OrderByDescending(x=>Math.Max(x.Dry,x.Wet)).ThenBy(x=>x.Bed.Id).First();  // ↳ Ergänzt die Argumente von beds.Select(t=>(Bed:t,Dry:V…
            bool wet=hit.Wet>hit.Dry;  // ↳ Initialisiert wet mit hit.Wet>hit.Dry
            int nights=wet?hit.Wet:hit.Dry,counted=V.StressNights(hit.Bed,nights);  // ↳ Legt nights, counted vom Typ int an
            if(nights>0)bankNote=$"Beet {hit.Bed.Id}: {(wet?V.RotNote(hit.Bed):V.DryStressNote(hit.Bed))}.";  // ↳ Setzt bankNote auf $"Beet {hit.Bed.Id}: {(wet?V.RotNote(hit…, falls nights>0
            if(bankNote!="")T(bankNote,1049,724,378,13,counted<nights?Green:counted>nights?Rust:Ink);  // ↳ Ruft T auf, falls bankNote!=""
            else T((beds.Count>2?$"und {beds.Count-2} weitere Beete. ":"")+"Pflege, Abstand und Standort ändern die Erbanlagen nicht.",1049,724,378,13,Fade);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Alternativzweig

        var naming=V.CanName(line);  // ↳ Initialisiert naming mit V.CanName(line)
        if(!naming.Ok){  // ↳ Führt den Zweig aus, wenn !naming.Ok
            T(naming.Message,645,762,620,15,Fade);  // ↳ Ruft T auf
            Button(1277,741,150,42,"Sorte benennen",()=>{},blocked:naming.Message,size:16,control:"Sorte benennen");  // ↳ Bietet „Sorte benennen“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !naming.Ok
        if(bankDraft!=line.Id){bankDraft=line.Id;bankName=line.Name??"";}  // ↳ Führt den Zweig aus, wenn bankDraft!=line.Id
        SearchField("seedbank.name",645,742,430,bankName,s=>bankName=s,$"Sortenname   ·   höchstens {SeedBank.NameLength} Zeichen");  // ↳ Ruft SearchField auf
        string clean=Valley.CleanName(bankName);  // ↳ Initialisiert clean mit Valley.CleanName(bankName)
        Button(1085,741,200,42,line.Name==null?"Sorte benennen":"Umbenennen",()=>{  // ↳ Bietet „Sorte benennen“ als Aktion an
            if(App.Act(V.NameLine(line.Id,bankName)))bankName=line.Name??"";  // ↳ Setzt bankName auf line.Name oder ersatzweise "", falls App.Act(V.NameLine(line.Id,bankName))
        },blocked:clean.Length<2?"Trage links einen Namen mit mindestens zwei Zeichen ein oder nutze den Vorschlag.":clean==line.Name?"Die Sorte trägt diesen Namen bereits.":null,  // ↳ Ende von anonyme Funktion
            primary:true,size:16,control:"Sorte benennen");  // ↳ Übergibt true
        Button(1295,741,132,42,"Vorschlag",()=>bankName=V.SuggestName(line),size:16,control:"Namensvorschlag",  // ↳ Bietet „Vorschlag“ als Aktion an
            advice:"Schlägt einen Namen nach dem stärksten Merkmal und dem Aussehen vor.");  // ↳ Übergibt "Schlägt einen Namen nach dem stärksten…
    }  // ↳ Ende von TraitsTab

    void PedigreeTab(Strain line){  // ↳ Definiert die Aktion PedigreeTab
        T("STAMMBAUM   ·   DREI GENERATIONEN ZURÜCK",645,402,360,15,Green);  // ↳ Zeichnet den Text „STAMMBAUM  ·  DREI GENERATIONEN ZURÜCK“
        T("Gelbe Marke: Vater (Pollenspender)",1001,402,420,14,Fade,false,false,true);  // ↳ Zeichnet den Text „Gelbe Marke: Vater (Pollenspender)“
        const float top=422,height=308;  // ↳ Legt top, height vom Typ float an
        bool lost=false;  // ↳ Initialisiert lost mit false
        int Leaves(Strain? s,int depth)=>s==null||depth==SeedBank.Ancestors||s.Dam==0?1:  // ↳ Definiert die lokale Funktion Leaves
            Leaves(V.Line(s.Dam),depth+1)+(s.Sire>0?Leaves(V.Line(s.Sire),depth+1):0);  // ↳ Verknüpft die Teilausdrücke mit +
        void Join(float x,float y,float next){  // ↳ Definiert die lokale Funktion Join
            DrawLine(new(x,y),new(x+6,y),Line,1.5f);DrawLine(new(x+6,y),new(x+6,next),Line,1.5f);DrawLine(new(x+6,next),new(x+12,next),Line,1.5f);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Join
        // role: 0 this line, 1 mother of a cross, 2 father, 3 mother of a selfing.
        void Node(Strain? s,int id,int depth,float from,float span,int role){  // ↳ Definiert die lokale Funktion Node
            float x=645+depth*197,mid=from+span/2;  // ↳ Legt x, mid vom Typ float an
            bool two=span>=54,root=depth==0,gone=s==null;  // ↳ Legt two, root, gone vom Typ bool an
            lost|=gone;  // ↳ Aktualisiert lost über |= mit gone
            float h=two?46:Math.Min(32,span-4),y=mid-h/2;  // ↳ Legt h, y vom Typ float an
            var rect=new Rect2(x,y,185,h);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            bool link=!root&&!gone;  // ↳ Initialisiert link mit !root&&!gone
            if(link)RowCard(rect,"Ahn "+id,()=>SelectLine(s!.Trade?0:s.Id),radius:8);  // ↳ Ruft RowCard auf, falls link
            else Box(x,y,185,h,root?Botanical.Hover:new("e2e6df"),8);  // ↳ Führt den Alternativzweig aus
            Box(x+5,y+5,4,h-10,role==2?Ochre:Green,2);  // ↳ Ruft Box auf
            string name=gone?$"Linie {id}":V.StrainName(s!);  // ↳ Initialisiert name mit je nach gone entweder $"Linie {id}" oder V.StrainName(s!)
            if(two){  // ↳ Führt den Zweig aus, wenn two
                // Role on the left, stability on the right. A selfing has one parent only.
                T(role switch{0=>"Diese Linie",1=>"Mutter",2=>"Vater",_=>"Selbstung aus"},x+16,y+14,100,13,root?Sub:Fade);  // ↳ Ruft T auf
                T(gone?"ausgetragen":s!.Trade?"":$"{s.Stability} %",x+100,y+14,79,13,root?Sub:Fade,false,false,true);  // ↳ Ruft T auf
                T(name,x+16,y+33,163,16,root?Milk:Ink,false,true);  // ↳ Ruft T auf
            }else T(name,x+16,mid,163,15,root?Milk:gone?Fade:Ink,false,true);  // ↳ Ende von Bedingung two
            if(gone||depth==SeedBank.Ancestors||s!.Dam==0)return;  // ↳ Beendet den Aufruf, falls gone||depth==SeedBank.Ancestors||s!.Dam=…
            var dam=V.Line(s.Dam);  // ↳ Initialisiert dam mit V.Line(s.Dam)
            var sire=s.Sire>0?V.Line(s.Sire):null;  // ↳ Initialisiert sire mit je nach s.Sire>0 entweder V.Line(s.Sire) oder null
            int a=Leaves(dam,depth+1),b=s.Sire>0?Leaves(sire,depth+1):0;  // ↳ Legt a, b vom Typ int an
            float cut=span*a/(a+b);  // ↳ Initialisiert cut mit span*a/(a+b)
            Join(x+185,mid,from+cut/2);  // ↳ Ruft Join auf
            Node(dam,s.Dam,depth+1,from,cut,s.Sire>0?1:3);  // ↳ Ruft Node auf
            if(s.Sire==0)return;  // ↳ Beendet den Aufruf, falls s.Sire==0
            Join(x+185,mid,from+cut+(span-cut)/2);  // ↳ Ruft Join auf
            Node(sire,s.Sire,depth+1,from+cut,span-cut,2);  // ↳ Ruft Node auf
        }  // ↳ Ende von Node
        Node(line,line.Id,0,top,height,0);  // ↳ Ruft Node auf
        bool breeds=Valley.SeedCrop(line.Crop);  // ↳ Nur Erbse und Buschbohne geben Saat weiter.
        if(line.Trade){  // ↳ Führt den Zweig aus, wenn line.Trade
            T("Handelssaat hat am Hof keinen Stammbaum",860,548,560,22,Ink,false,true);  // ↳ Zeichnet den Text „Handelssaat hat am Hof keinen Stammbaum“
            Hint("Sie ist eine Hybridsaat aus zwei reinen Elternlinien des Züchters. "+(breeds?"Mit der ersten eigenen Saat beginnt dein Zuchtbuch: Jede Linie merkt sich Mutter, Vater, Beet und Tag.":"Eigene Saat gewinnst du von dieser Kultur nicht."),860,586,540,Fade,16,23);  // ↳ Ohne Saatgewinnung gibt es kein eigenes Zuchtbuch.
        }else if(line.Variety!=null){  // ↳ Gekaufte Handelssorte (BP-036.04).
            T("Handelssorten haben am Hof keinen Stammbaum",860,548,560,22,Ink,false,true);  // ↳ Die Sorte kommt fertig vom Züchter.
            Hint("Der Züchter hält die Sorte rein und liefert sie mit festen Erbanlagen in den Fachmarkt. "+(!breeds?"Saat dieser Kultur gibt es nur dort.":  // ↳ Ohne Saatgewinnung bleibt nur der Nachkauf.
                line.Stability==100?"Eigene Saat bleibt in dieser Linie.":"Eigene Saat beginnt eine neue Linie mit dieser Sorte als Mutter."),860,586,540,Fade,16,23);  // ↳ Samenfeste Sorten bleiben sortenecht, Hybriden spalten auf.
        }  // ↳ Ende von Bedingung line.Trade
        T(line.Trade?"F1-Hybride aus dem Handel   ·   die Nachkommen spalten in allen vier Merkmalen auf":  // ↳ Ruft T auf
            line.Variety!=null?(line.Stability==100?"Samenfeste Sorte aus dem Handel   ·   alle Anlagen reinerbig":"F1-Hybride aus dem Handel   ·   die Nachkommen spalten in allen vier Merkmalen auf"):  // ↳ Beschreibt die Handelssorte ohne Generationen am Hof.
            lost?"Ausgetragene Vorfahren stehen nicht mehr im Zuchtbuch. Ihr Platz im Stammbaum bleibt erhalten.":  // ↳ Ergänzt die Argumente von T
            $"Generation {line.Generation} am Hof   ·   F{line.Filial} nach der letzten Kreuzung   ·   ein Klick auf einen Vorfahren öffnet dessen Linie",645,762,776,15,Fade);  // ↳ Ergänzt die Argumente von T
    }  // ↳ Ende von PedigreeTab

    void BreedingLogTab(Strain line){  // ↳ Definiert die Aktion BreedingLogTab
        bool all=line.Trade||bankScope==1;  // ↳ Initialisiert all mit line.Trade||bankScope==1
        T("ZUCHTHISTORIE",645,407,300,15,Green);  // ↳ Zeichnet den Text „ZUCHTHISTORIE“
        Choice("seedbank.scope",1147,388,280,["Nur diese Linie","Ganzer Hof"],all?1:0,i=>{bankScope=i;bankLogPage=0;},  // ↳ Ruft Choice auf
            "Einträge dieser Linie oder des ganzen Zuchtbuchs zeigen. Handelssaat führt keine eigenen Einträge.");  // ↳ Übergibt "Einträge dieser Linie oder des ganzen…
        var notes=V.BreedingLog(all?0:line.Id).Reverse().ToList();  // ↳ Initialisiert notes mit eine Liste aus V.BreedingLog(all?0:line.Id).Reverse()
        var book=V.BreedingRecord();  // ↳ Initialisiert book mit V.BreedingRecord()
        T(all?BookSummary(book):  // ↳ Übersicht des ganzen Zuchtbuchs oder Stand der gewählten Linie.
            $"{V.StrainName(line)}   ·   {Tally(line)}",645,442,776,15,Ink);  // ↳ Ergänzt die Argumente von T
        int pages=Math.Max(1,(notes.Count+LogRows-1)/LogRows);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(notes.Count+LogRows-1)/LogRows)
        bankLogPage=Math.Clamp(bankLogPage,0,pages-1);  // ↳ Setzt bankLogPage auf den begrenzten Wert aus (bankLogPage,0,pages-1)
        if(notes.Count==0){  // ↳ Führt den Zweig aus, wenn notes.Count==0
            T(all?"Noch keine Einträge":"Keine Einträge mehr zu dieser Linie",645,548,776,24,Ink,true,true);  // ↳ Ruft T auf
            Hint(all?"Das Zuchtbuch beginnt mit der ersten eigenen Saat: reife Erbsen oder Buschbohnen zwei Nächte stehen lassen und am Beet die Saat nehmen.":  // ↳ Ruft Hint auf
                $"Das Zuchtbuch behält die letzten {SeedBank.History} Einträge des ganzen Hofs. Ältere Notizen dieser Linie sind herausgefallen. Herkunft, Stammbaum und Erbanlagen bleiben erhalten.",795,590,480,Fade,17,24);  // ↳ Ergänzt die Argumente von Hint
        }  // ↳ Ende von Bedingung notes.Count==0
        int row=0;  // ↳ Initialisiert row mit 0
        bankLogFits=true;  // ↳ Setzt bankLogFits auf true
        foreach(var note in notes.Skip(bankLogPage*LogRows).Take(LogRows)){  // ↳ Verarbeitet jedes note aus notes.Skip(bankLogPage*LogRows).Take…
            int y=462+row++*34;  // ↳ Initialisiert y mit 462+row++*34
            bankLogFits&=Body.GetStringSize(note.Text,fontSize:13).X<=458;  // ↳ Aktualisiert bankLogFits über &= mit Body.GetStringSize(note.Text…
            var rect=new Rect2(639,y,788,30);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            var target=V.Line(note.Line) is {Founder:false} known&&known.Id!=bankLine?known:null;  // ↳ Initialisiert target mit je nach V.Line(note.Line) is… entweder known oder null
            if(target!=null)RowCard(rect,"Zuchtnotiz "+note.Line,()=>{bankCrop=target.Crop;SelectLine(target.Id);},radius:7);  // ↳ Ruft RowCard auf, falls target!=null
            else Box(639,y,788,30,bankRow,7);  // ↳ Führt den Alternativzweig aus
            T($"Tag {note.Day}",653,y+15,74,15,Green);  // ↳ Ruft T auf
            T((note.Crop==""?"":Valley.Content.Goods[note.Crop].Name+" ")+note.Name,735,y+15,215,15,Ink,false,true);  // ↳ Ruft T auf
            T(note.Text,960,y+15,458,14,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über notes.Skip(bankLogPage*LogRo…
        PageButton(645,741,150,42,"Neuere",()=>bankLogPage--,blocked:bankLogPage>0?null:"Das sind die neuesten Einträge.",size:16,control:"Zuchtnotizen neuer");  // ↳ Ruft PageButton auf
        PageButton(805,741,150,42,"Ältere",()=>bankLogPage++,blocked:bankLogPage+1<pages?null:"Es gibt keine älteren Einträge.",size:16,control:"Zuchtnotizen älter");  // ↳ Ruft PageButton auf
        T($"Seite {bankLogPage+1} von {pages}   ·   {(notes.Count==1?"1 Eintrag":notes.Count+" Einträge")}   ·   das Buch behält die letzten {SeedBank.History}",969,762,452,15,Fade,false,false,true);  // ↳ Ruft T auf
    }  // ↳ Ende von BreedingLogTab

    void CrossTab(){  // ↳ Definiert die Aktion CrossTab
        string name=Valley.Content.Goods[bankCrop].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[bankCrop].Name
        T("KREUZEN   ·   AM BLÜHTAG, EINEN TAG VOR DER REIFE",645,402,470,15,Green);  // ↳ Zeichnet den Text „KREUZEN  ·  AM BLÜHTAG, EINEN TAG VOR DER REIFE“
        if(!Valley.SeedCrop(bankCrop)){  // ↳ Kulturen mit Handelssorten, aber ohne Saatgewinnung (BP-036.04).
            T($"{name} lässt sich nicht kreuzen",645,548,776,24,Ink,true,true);  // ↳ Nennt die Grenze statt leerer Listen.
            Hint("Kreuzen und eigene Saat gelingen bisher mit Erbse und Buschbohne. Sorten dieser Kultur kaufst du im Fachmarkt.",795,590,480,Fade,17,24);  // ↳ Zeigt den Weg zu anderen Sorten.
            Button(1217,741,210,42,"Blüten kreuzen",()=>{},blocked:$"{name} lässt sich noch nicht züchten. Bisher gelingt das mit Erbse und Buschbohne.",primary:true,size:17,control:"Kreuzen");  // ↳ Derselbe Grund wie im Kern.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende der Grenze für Kulturen ohne Saatgewinnung.
        var mothers=F.Tiles.Where(t=>t.Crop==bankCrop&&V.By(t.Id) is {Grows:true,Owner:0})  // ↳ Initialisiert mothers mit eine Liste aus F.Tiles.Where(t=>t.Crop==bankCrop&&V.By(t…
            .OrderBy(t=>V.InBloom(t)?0:t.Ready?2:1).ThenBy(t=>t.Definition.Days-t.Age).ThenBy(t=>t.Id).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop=…
        if(mothers.Count==0){  // ↳ Führt den Zweig aus, wenn mothers.Count==0
            T($"Zurzeit wächst keine {name} auf dem Hof",645,548,776,24,Ink,true,true);  // ↳ Ruft T auf
            Hint("Säe zwei verschiedene Linien auf zwei Beete, sodass beide am selben Tag blühen. Gekreuzt wird einen Tag vor der Reife.",795,590,480,Fade,17,24);  // ↳ Ruft Hint auf
            Button(1217,741,210,42,"Blüten kreuzen",()=>{},blocked:$"Auf dem Hof wächst zurzeit keine {name}.",primary:true,size:17,control:"Kreuzen");  // ↳ Bietet „Blüten kreuzen“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung mothers.Count==0
        if(mothers.All(t=>t.Id!=bankMother)){bankMother=(mothers.FirstOrDefault(V.InBloom)??mothers[0]).Id;bankFather=0;}  // ↳ Führt den Zweig aus, wenn mothers.All(t=>t.Id!=bankMother)
        var mother=mothers.First(t=>t.Id==bankMother);  // ↳ Initialisiert mother mit mothers.First(t=>t.Id==bankMother)
        var dam=V.StrainOf(mother);  // ↳ Initialisiert dam mit V.StrainOf(mother)
        var seed=V.CanMother(mother);  // ↳ Initialisiert seed mit V.CanMother(mother)
        var donors=V.PollenDonors(mother).OrderBy(d=>d.Check.Ok?0:d.Bed.Crop==bankCrop?1:2).ThenBy(d=>d.Bed.Id).ToList();  // ↳ Initialisiert donors mit eine Liste aus V.PollenDonors(mother).OrderBy(d=>d.Check…
        if(donors.All(d=>d.Bed.Id!=bankFather))bankFather=0;  // ↳ Setzt bankFather auf 0, falls donors.All(d=>d.Bed.Id!=bankFather)
        void Pager(int x,int page,int count,Action<int> turn,string label){  // ↳ Definiert die lokale Funktion Pager
            if(count<=CrossRows)return;  // ↳ Beendet den Aufruf, falls count<=CrossRows
            PageButton(x,414,34,30,"‹",()=>turn(page-1),blocked:page>0?null:"Du bist am Anfang der Liste.",size:19,control:label+" zurück");  // ↳ Ruft PageButton auf
            PageButton(x+42,414,34,30,"›",()=>turn(page+1),blocked:(page+1)*CrossRows<count?null:"Es gibt keine weiteren Beete.",size:19,control:label+" weiter");  // ↳ Ruft PageButton auf
        }  // ↳ Ende von Pager
        bankMotherPage=Math.Clamp(bankMotherPage,0,(mothers.Count-1)/CrossRows);  // ↳ Setzt bankMotherPage auf den begrenzten Wert aus (bankMotherPage,0,(mothers.Count-1…
        bankFatherPage=Math.Clamp(bankFatherPage,0,Math.Max(0,(donors.Count-1)/CrossRows));  // ↳ Setzt bankFatherPage auf den begrenzten Wert aus (bankFatherPage,0,Math.Max(0,(donors…
        T("Mutterbeet   ·   trägt später die Saat",645,430,296,16,Ink,false,true);  // ↳ Zeichnet den Text „Mutterbeet  ·  trägt später die Saat“
        Pager(947,bankMotherPage,mothers.Count,p=>bankMotherPage=p,"Mutterbeete");  // ↳ Ruft Pager auf
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var t in mothers.Skip(bankMotherPage*CrossRows).Take(CrossRows)){  // ↳ Verarbeitet jedes t aus mothers.Skip(bankMotherPage*CrossRows)…
            int y=448+row++*49,id=t.Id;  // ↳ Legt y, id vom Typ int an
            bool selected=id==bankMother,bloom=V.CanMother(t).Ok;  // ↳ Legt selected, bloom vom Typ bool an
            var rect=new Rect2(639,y,384,45);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Mutterbeet "+id,()=>{bankMother=id;bankFather=bankFatherPage=0;},selected);  // ↳ Ruft RowCard auf
            T($"Beet {id}   ·   {V.StrainName(V.StrainOf(t))}",653,y+14,356,16,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(V.BloomState(t),653,y+33,356,14,selected?(bloom?Ochre:Sub):bloom?Green:Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über mothers.Skip(bankMotherPage*…
        T("Pollenspender   ·   zweites Beet derselben Art",1049,430,296,16,Ink,false,true);  // ↳ Zeichnet den Text „Pollenspender  ·  zweites Beet derselben Art“
        Pager(1351,bankFatherPage,donors.Count,p=>bankFatherPage=p,"Pollenspender");  // ↳ Ruft Pager auf
        if(donors.Count==0)Hint("Es gibt kein zweites Beet mit Erbse oder Buschbohne. Zum Kreuzen brauchst du zwei Beete mit verschiedenen Linien derselben Art.",1049,474,372,Fade,16,22);  // ↳ Ruft Hint auf, falls donors.Count==0
        row=0;  // ↳ Setzt row auf 0
        foreach(var (bed,check) in donors.Skip(bankFatherPage*CrossRows).Take(CrossRows)){  // ↳ Setzt CrossTab fort
            int y=448+row++*49,id=bed.Id;  // ↳ Legt y, id vom Typ int an
            bool selected=id==bankFather;  // ↳ Initialisiert selected mit id==bankFather
            var sire=V.StrainOf(bed);  // ↳ Initialisiert sire mit V.StrainOf(bed)
            var rect=new Rect2(1043,y,384,45);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Pollenbeet "+id,()=>bankFather=id,selected);  // ↳ Ruft RowCard auf
            T($"Beet {id}   ·   {Valley.Content.Goods[bed.Crop].Name} {V.StrainName(sire)}",1057,y+14,356,16,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            // While the mother is not in flower every pair fails for her reason. Show what the donor itself would allow.
            string note=seed.Ok?(check.Ok?"Blüht heute   ·   als Pollenspender möglich":check.Message):  // ↳ Initialisiert note mit je nach seed.Ok entweder (check.Ok?"Blüht… oder bed.Crop!…
                bed.Crop!=bankCrop?"Andere Art   ·   kreuzt sich nicht":sire.Trade==dam.Trade&&(sire.Trade||sire.Id==dam.Id)?"Dieselbe Linie wie die Mutter":V.BloomState(bed);  // ↳ Verknüpft die Teilausdrücke mit !=
            T(note,1057,y+33,356,14,seed.Ok&&check.Ok?(selected?Ochre:Green):selected?Sub:seed.Ok?Rust:Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von CrossTab
        var pair=bankFather==0?default:V.CanCross(mother,bankFather);  // ↳ Initialisiert pair mit je nach bankFather==0 entweder default oder V.CanCross(mother…
        string? blocked=!seed.Ok?seed.Message:bankFather==0?"Wähle rechts einen Pollenspender, der heute blüht.":pair.Ok?null:pair.Message;  // ↳ Initialisiert blocked mit je nach !seed.Ok entweder seed.Message oder bankFather=…
        // Both parents side by side with what their seed can become, so that the choice of the pair is a decision.
        var father=bankFather==0?null:V.StrainOf(F.Find(bankFather)!);  // ↳ Initialisiert father mit je nach bankFather==0 entweder null oder V.StrainOf(F.Find…
        Box(639,648,788,86,bankRow,8);  // ↳ Ruft Box auf
        foreach(var trait in Enum.GetValues<Trait>())T(Genome.Traits[(int)trait],947+(int)trait*120,661,116,13,Fade,true);  // ↳ Verarbeitet jedes trait aus Enum.GetValues<Trait>()
        void Levels(string label,float y,Func<Trait,string> level,Color color){  // ↳ Definiert die lokale Funktion Levels
            T(label,653,y,286,15,color);  // ↳ Ruft T auf
            foreach(var trait in Enum.GetValues<Trait>())T(level(trait),947+(int)trait*120,y,116,15,color,true);  // ↳ Verarbeitet jedes trait aus Enum.GetValues<Trait>()
        }  // ↳ Ende von Levels
        Levels("Mutter   ·   "+V.StrainName(dam),681,t=>$"{dam.Score(t)+1}",Ink);  // ↳ Ruft Levels auf
        if(father==null)T("Vater   ·   noch kein Pollenspender gewählt",653,701,760,15,Fade);  // ↳ Zeichnet den Text „Vater  ·  noch kein Pollenspender gewählt“, falls father==null
        else{  // ↳ Führt den Alternativzweig aus
            Levels("Vater   ·   "+V.StrainName(father),701,t=>$"{father.Score(t)+1}",Ink);  // ↳ Ruft Levels auf
            Levels("Nachkommen   ·   Stufen von 1 bis 5",721,t=>{  // ↳ Ruft Levels auf
                var (low,high)=Genome.Range(dam.Genes,father.Genes,t);  // ↳ Setzt var (low,high) auf Genome.Range(dam.Genes,father.Genes,t)
                return low==high?$"{low+1}":$"{low+1}–{high+1}";  // ↳ Liefert je nach low==high entweder $"{low+1}" oder $"{low+1}–{high…
            },pair.Ok?Ochre:Fade);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Alternativzweig
        if(blocked!=null)Paragraph(blocked,645,753,556,Rust,2,15,20);  // ↳ Ruft Paragraph auf, falls blocked!=null
        else{  // ↳ Führt den Alternativzweig aus
            T(pair.Message,645,752,556,15,Green);  // ↳ Ruft T auf
            T("Die Saat der Mutter trägt danach die Anlagen beider Eltern.",645,773,556,14,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        Button(1217,741,210,42,"Blüten kreuzen",()=>{  // ↳ Bietet „Blüten kreuzen“ als Aktion an
            if(App.Act(V.Cross(V.By(mother.Id)!.At,bankFather)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Cross(V.By(mother.Id)!.At…
        },blocked:blocked,primary:true,size:17,control:"Kreuzen",  // ↳ Ende von anonyme Funktion
            advice:"Die Hofperson geht zum Mutterbeet und bestäubt die Blüten. Danach die Hülsen ausreifen lassen und die Saat nehmen.");  // ↳ Übergibt "Die Hofperson geht zum Mutterbeet und…
    }  // ↳ Ende von CrossTab
}  // ↳ Ende von Hud
