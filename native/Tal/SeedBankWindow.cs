using Godot;
using Bloom;
namespace Tal;

// Seed bank and breeding book. The window reads the book and sends the same
// commands as the tools: choose a lot for sowing, name a line, order a cross.
// Heritable traits, the state of a seed lot and the care of a bed stay in
// separate blocks so that none of them is mistaken for another.
public partial class Hud
{
    static readonly string[] seedCrops=Main.CropsList.Where(Valley.SeedCrop).ToArray();
    static readonly string[] bankFilters=["Alle Linien","Mit Saat im Vorrat","Benannte Sorten","Zurzeit auf einem Beet"];
    static readonly string[] bankTabs=["Merkmale","Stammbaum","Zuchthistorie","Kreuzen"];
    static readonly Color bankRow=new("edf2ec");
    const int BankRows=9,LogRows=8,CrossRows=4;
    string bankCrop="pea",bankName="",bankNote="";
    bool bankLogFits=true,bankDiscard;
    int bankLine,bankTab,bankPage,bankFilter,bankOrder,bankLogPage,bankScope,bankMother,bankFather,bankMotherPage,bankFatherPage,bankDraft=-1;

    internal void ResetSeedBank(){
        bankCrop=seedCrops[0];bankName="";bankDraft=-1;bankDiscard=false;
        bankLine=bankTab=bankPage=bankFilter=bankOrder=bankLogPage=bankScope=bankMother=bankFather=bankMotherPage=bankFatherPage=0;
    }
    // Opens at a crop, a line or the line of a bed. A flowering bed leads to the crossing tab.
    internal void OpenSeedBank(string? crop=null,int line=0,int bed=0,int tab=-1){
        App.Open("seedbank");
        ResetSeedBank();
        if(bed!=0&&F.Find(bed) is {Crop.Length:>0} t&&Valley.SeedCrop(t.Crop)&&V.By(bed) is {Grows:true,Owner:0}){
            var strain=V.StrainOf(t);
            crop=t.Crop;line=strain.Trade?0:strain.Id;bankMother=bed;
            if(tab<0&&V.InBloom(t))tab=3;
        }
        if(line!=0&&V.Line(line) is {Founder:false} known)crop=known.Crop;else line=0;
        bankCrop=crop!=null&&Valley.SeedCrop(crop)?crop:seedCrops.FirstOrDefault(k=>V.SeedLines(k).Any())??seedCrops[0];
        bankLine=line;bankTab=Math.Clamp(tab,0,bankTabs.Length-1);
        bankPage=Math.Max(0,BankList().FindIndex(l=>!l.Trade&&l.Id==bankLine))/BankRows;
    }
    internal (string Crop,int Line,int Tab,int Mother,int Father) SeedBankView=>(bankCrop,bankLine,bankTab,bankMother,bankFather);
    // The weather stress line of the care block as drawn, and whether it fits its place without being cut.
    internal string SeedBankNote=>bankNote;
    internal bool SeedBankNoteFits=>Body.GetStringSize(bankNote,fontSize:13).X<=378;
    // Effects of trait levels that would not fit the column of the traits page at full size, with their width.
    internal string[] TraitEffectMisfits=>Enum.GetValues<Trait>().SelectMany(trait=>Enumerable.Range(0,5).Select(score=>Genome.Effect(trait,score)))
        .Select(text=>(text,width:Body.GetStringSize(text,fontSize:14).X)).Where(e=>e.width>329).Select(e=>$"{e.text} ({e.width:0} px)").ToArray();
    // True while every note of the breeding history drawn last stands in its row without being cut.
    internal bool SeedBankLogFits=>bankLogFits;
    // The reason shown at a locked control, for checks of the visible blocking reasons.
    internal string BlockReason(string control)=>hints.LastOrDefault(h=>h.label==control&&!h.allowed).tip??"";
    // The explanation an open control carries, for checks of what a click will do.
    internal string ControlTip(string control)=>hints.LastOrDefault(h=>h.label==control&&h.allowed).tip??"";
    // Caption of the traits block as drawn: it names the selection while one is chosen.
    string bankCaption="";
    internal string SeedBankCaption=>bankCaption;
    internal bool SeedBankCaptionFits=>Body.GetStringSize(bankCaption,fontSize:15).X<=330;
    // The hover line under the window holds one line of 1277 px. Text shrinks down to 13 px before it is cut.
    // The rank widens the selection (BP-038.10).
    internal string SelectionTip(string crop,Trait trait)=>$"Auslese auf {Genome.Traits[(int)trait]}: Beim Saatgewinnen von {Valley.Content.Goods[crop].Name} "+
        $"bleibt der beste von {V.SelectionPool} Nachkommen, dafür eine Saatportion weniger."+(V.SelectionOutlook() is {Length:>0} later?" "+later:"");
    internal bool SeedBankTipFits(string tip)=>Body.GetStringSize(tip,fontSize:13).X<=1277;
    void SelectLine(int id){bankLine=id;bankLogPage=0;bankDraft=-1;bankDiscard=false;}
    static string Portions(int n)=>n==1?"1 Portion":$"{n} Portionen";
    // What a lot has done so far. These are counts of the lot, not traits of the line.
    static string Tally(Strain line,bool brief=false)=>brief?$"Gewonnen {line.Saved}   ·   Aussaaten {line.Sown}   ·   Ernte {line.Picked} Stück":
        $"{Portions(line.Saved)} gewonnen   ·   {(line.Sown==1?"1 Aussaat":line.Sown+" Aussaaten")}   ·   Ernte {line.Picked} Stück";
    static string Spacing(int density)=>density switch{-2=>"Einzelpflanze",-1=>"weit",1=>"eng",_=>"normal"};

    // Trade seed first: it is the start of every line and always available as a choice.
    List<Strain> BankList(){
        var own=V.SeedLines(bankCrop);
        own=bankFilter switch{
            1=>own.Where(l=>l.Seeds>0),2=>own.Where(l=>l.Name!=null),3=>own.Where(l=>V.BedsOf(bankCrop,l.Id).Any()),_=>own
        };
        own=bankOrder switch{
            1=>own.OrderByDescending(l=>l.Seeds).ThenByDescending(l=>l.Id),
            2=>own.OrderByDescending(l=>l.Stability).ThenByDescending(l=>l.Id),
            3=>own.OrderByDescending(l=>l.Rarity).ThenByDescending(l=>l.Id),
            _=>own
        };
        return [V.TradeSeed(bankCrop),..own];
    }

    void SeedBankWindow(){
        if(!Valley.SeedCrop(bankCrop))bankCrop=seedCrops[0];
        var book=V.BreedingRecord();
        Modal(139,65,1322,745,$"Zuchtbuch    /    {F.Stamp}    /    {book.Lines} Linien   ·   {book.Named} Hofsorten","Saatgutbank");
        Button(1037,104,150,43,"Aussaat",()=>{App.Crop=bankCrop;App.SwitchTool("sow");},size:17,control:"Zur Aussaat",
            advice:"Öffnet das Saatmenü mit dieser Kultur. Der gewählte Saatposten gilt für das nächste Beet.");
        Button(1197,104,151,43,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[bankCrop].Ref),size:17);
        var crops=seedCrops.Select(k=>{
            int n=V.SeedLines(k).Count();
            return Valley.Content.Goods[k].Name+(n==0?"":n==1?"   ·   1 Linie":$"   ·   {n} Linien");
        }).ToArray();
        Choice("seedbank.crop",169,187,213,crops,Math.Max(0,Array.IndexOf(seedCrops,bankCrop)),i=>{
            bankCrop=seedCrops[i];bankPage=bankMother=bankFather=bankMotherPage=bankFatherPage=0;SelectLine(0);
        },"Kultur wählen. Züchten lassen sich bisher Erbse und Buschbohne.");
        Choice("seedbank.filter",392,187,215,bankFilters,bankFilter,i=>{bankFilter=i;bankPage=0;},"Linien eingrenzen. Handelssaat bleibt immer sichtbar.");
        var rows=BankList();
        Choice("seedbank.order",169,233,438,[$"{rows.Count-1} eigene Linien   ·   neueste zuerst","Größter Vorrat zuerst","Höchste Stabilität zuerst","Seltenste zuerst"],
            bankOrder,i=>{bankOrder=i;bankPage=0;},"Liste der eigenen Linien sortieren.");
        var line=bankLine!=0&&V.Line(bankLine) is {Founder:false} own&&own.Crop==bankCrop?own:V.TradeSeed(bankCrop);
        if(line.Trade)bankLine=0;
        bankPage=Math.Clamp(bankPage,0,Math.Max(0,(rows.Count-1)/BankRows));
        int chosen=V.ChosenSeed(bankCrop),row=0;
        foreach(var l in rows.Skip(bankPage*BankRows).Take(BankRows)){
            int y=281+row++*51,id=l.Trade?0:l.Id;
            bool selected=id==bankLine;
            var rect=new Rect2(169,y,438,47);
            RowCard(rect,"Saatposten "+id,()=>SelectLine(id),selected);
            Icon(bankCrop,197,y+24,36);
            T(V.StrainName(l),224,y+15,236,17,selected?Milk:Ink,false,true);
            T(Valley.Standing(l)+$"   ·   {l.Stability} %",224,y+35,250,14,selected?Sub:Fade);
            int stock=l.Trade?V.TradeStock(bankCrop):l.Seeds;
            T("× "+stock,470,y+15,122,17,selected?Ochre:stock>0?Ink:Fade,false,false,true);
            T(chosen==id?(l.Trade?"Nach Vorrat":"Aussaat gewählt"):l.Trade?"":Valley.RarityName(l.Rarity),478,y+35,114,14,selected?Ochre:Green,false,false,true);
        }
        PageButton(169,741,130,42,"Zurück",()=>bankPage--,blocked:bankPage>0?null:"Du bist am Anfang der Liste.",control:"Linien zurück");
        T($"{bankPage+1} / {Math.Max(1,(rows.Count+BankRows-1)/BankRows)}",308,761,151,17,Ink,true);
        PageButton(477,741,130,42,"Weiter",()=>bankPage++,blocked:(bankPage+1)*BankRows<rows.Count?null:"Es gibt keine weiteren Linien.",control:"Linien weiter");

        Box(639,187,788,137,Pine,19);
        Icon(bankCrop,701,254,89);
        T(V.StrainTitle(line),760,222,430,30,Milk,false,true);
        T(Valley.Standing(line)+(line.Trade?"":$"   ·   Generation {line.Generation}")+$"   ·   F{line.Filial}   ·   {line.Stability} % stabil",760,258,430,18,Sub);
        T("Herkunft   ·   "+V.Origin(line),760,293,641,15,Ochre);
        bool active=chosen==bankLine;
        int free=V.FreeOf(bankCrop,bankLine);
        // Der gewählte Saatposten ist eine dauerhafte Auswahl und trägt deshalb die Auswahlmarke, nicht die Farbe der Haupthandlung.
        ChoiceButton(1204,205,197,40,active?(line.Trade?"Aussaat nach Vorrat":"Für Aussaat gewählt"):line.Trade?"Nach Vorrat säen":"Für Aussaat wählen",
            ()=>App.Act(V.ChooseSeed(bankCrop,active?0:bankLine)),
            blocked:!line.Trade&&line.Seeds==0?$"Von {V.StrainName(line)} liegt keine Saat in der Saatgutbank. Saat gewinnst du an einem samenreifen Beet dieser Linie.":null,
            selected:active,dark:true,size:16,control:"Saat wählen",
            advice:line.Trade?"Ohne Wahl nimmt die Aussaat zuerst Handelssaat, danach den ältesten eigenen Saatposten.":
                active?"Ein weiterer Klick hebt die Wahl auf. Dann folgt die Aussaat wieder dem Vorrat.":"Das nächste Beet dieser Kultur wird mit diesem Saatposten bestellt.");
        if(line.Trade)T(Portions(free)+" frei",1204,262,197,15,Sub,true);
        else{
            // Eigene Saat, die keiner mehr braucht, verlässt die Saatgutbank nach einer Rückfrage. Die Linie bleibt im Zuchtbuch.
            var drop=V.CanDiscardSeed(bankLine);
            if(!drop.Ok)bankDiscard=false;
            RiskButton(1204,251,197,32,bankDiscard?"Ja, verwerfen":"Saat verwerfen",()=>{
                if(!bankDiscard){bankDiscard=true;return;}
                if(App.Act(V.DiscardSeed(bankLine)))bankDiscard=false;
            },drop.Ok?null:drop.Message,bankDiscard,true,15,"Saat verwerfen",drop.Message+" Ihr Saatwert wird als Verlust gebucht.");
        }
        for(int i=0;i<bankTabs.Length;i++){
            int tab=i;
            TabButton(639+i*199,336,191,40,bankTabs[i],()=>bankTab=tab,bankTab==i,size:17,control:"Zucht "+bankTabs[i]);
        }
        switch(bankTab){
            case 1:PedigreeTab(line);break;
            case 2:BreedingLogTab(line);break;
            case 3:CrossTab();break;
            default:TraitsTab(line,free);break;
        }
    }

    void TraitsTab(Strain line,int free){
        bankNote="";
        var selection=V.Selection(bankCrop);
        bankCaption=selection is {} chosen?$"ERBANLAGEN   ·   AUSLESE {Valley.TraitShort(chosen).ToUpperInvariant()}":"ERBANLAGEN   ·   WERDEN VERERBT";
        T(bankCaption,645,402,330,15,Green);
        T("Seltenheit   ·   "+Valley.RarityName(line.Rarity)+"   ·   "+Valley.RarityNote(line),985,402,436,14,line.Rarity>=2?Rust:Fade,false,false,true);
        int row=0;
        foreach(var trait in Enum.GetValues<Trait>()){
            int y=418+row++*36,score=line.Score(trait);
            // A row chooses the trait the seed of this crop is selected on when it is saved. A second click lifts it.
            bool on=selection==trait;
            var pick=trait;
            RowCard(new Rect2(639,y,788,32),"Auslese "+Genome.Traits[(int)trait],()=>App.Act(V.SetSelection(bankCrop,on?null:pick)),selected:on,
                tip:on?$"Auslese auf {Genome.Traits[(int)trait]} aufheben. Jede Saatgewinnung bringt dann wieder die volle Saat.":
                    SelectionTip(bankCrop,trait),radius:8);
            T(Genome.Traits[(int)trait],653,y+16,146,17,Ink,false,true);
            // The pips are too small for the surface mapping of boxes, so they take the bright state colours directly.
            for(int i=0;i<5;i++)Box(804+i*20,y+9,15,14,i<=score?(score>=3?Positive:score<=1?Fault:Ochre):Botanical.Hover,4);
            T($"{score+1} von 5   ·   {Genome.Level(score)}",912,y+16,172,15,Ink);
            T(Genome.Effect(trait,score),1092,y+16,329,14,Fade);
        }
        Box(639,564,788,72,new("f6eadb"),8);
        T("Aussehen   ·   "+Valley.Looks(line),653,580,762,15,Ink);
        int pure=Enumerable.Range(0,Genome.Loci).Count(i=>Genome.At(line.Genes,i)!=1);
        bool nameable=line.Stability>=SeedBank.NameStability;
        T($"Sortenstabilität {line.Stability} %   ·   {pure} von {Genome.Loci} Anlagen reinerbig"+(nameable||line.Trade?"":$"   ·   Sortenname ab {SeedBank.NameStability} %"),653,601,520,15,Ink);
        Meter(1187,598,228,line.Stability*.01,nameable?Positive:Ochre,true);
        T((line.Stability==100?"Nachbau sortenecht":"Nachbau ohne Kreuzung")+"   ·   "+Valley.Prospect(line,line)+"   (von 5)",653,622,762,14,line.Stability==100?Green:Fade);

        T("SAATPOSTEN   ·   ZUSTAND DER SAAT, NICHT VERERBT",645,656,378,14,Green);
        if(line.Trade){
            T($"Vorrat   {Portions(V.TradeStock(bankCrop))}   ·   {free} frei   ·   Saatgüte {Valley.Content.Quality[V.SeedGrade(bankCrop)]}",645,680,378,15,Ink);
            T("Zugekauft im Fachmarkt oder als Geschenk im Handel.",645,702,378,14,Fade);
            T("Jede eigene Saatgewinnung beginnt eine neue Linie.",645,722,378,14,Fade);
        }else{
            T($"Vorrat   {Portions(line.Seeds)}   ·   {free} frei   ·   Saatgüte {Valley.Content.Quality[line.SeedGrade]}",645,680,378,15,Ink);
            T(Tally(line,true),645,702,378,14,Fade);
            T("Die Saatgüte folgt der Pflege der Mutterpflanze.",645,722,378,14,Fade);
        }
        T("PFLEGE, ANBAU, ERNTEGÜTE   ·   NICHT VERERBT",1049,656,378,14,Green);
        var beds=V.BedsOf(bankCrop,bankLine).OrderBy(t=>t.Id).ToList();
        if(beds.Count==0){
            T("Dieser Saatposten steht zurzeit auf keinem Beet.",1049,680,378,15,Ink);
            T("Gießen, Jäten, Abstand und Standort bestimmen dort",1049,702,378,14,Fade);
            T("Güte und Verlust. Die Erbanlagen bleiben gleich.",1049,722,378,14,Fade);
        }else{
            int n=0;
            foreach(var t in beds.Take(2)){
                int y=668+n++*24,id=t.Id;
                var rect=new Rect2(1043,y,384,22);
                RowCard(rect,"Beet der Linie "+id,()=>App.Inspect(id,true),radius:6);
                T($"Beet {id}   ·   {Spacing(t.Density)}   ·   Feuchte {V.Game.Moisture(t)} %   ·   "+(t.Weed?"Unkraut   ·   ":"")+
                    (t.Exposure>0?$"Stress {t.Exposure}/2   ·   ":"")+"Güte "+Valley.Content.Quality[V.Game.Grade(t)],1051,y+11,368,14,Ink);
            }
            // In a dry or wet spell the line shows here how its hardiness counts the nights of its hardest hit bed.
            var hit=beds.Select(t=>(Bed:t,Dry:V.History(t)?.Thirst??0,Wet:V.History(t)?.Rot??0))
                .OrderByDescending(x=>Math.Max(x.Dry,x.Wet)).ThenBy(x=>x.Bed.Id).First();
            bool wet=hit.Wet>hit.Dry;
            int nights=wet?hit.Wet:hit.Dry,counted=V.StressNights(hit.Bed,nights);
            if(nights>0)bankNote=$"Beet {hit.Bed.Id}: {(wet?V.RotNote(hit.Bed):V.DryStressNote(hit.Bed))}.";
            if(bankNote!="")T(bankNote,1049,724,378,13,counted<nights?Green:counted>nights?Rust:Ink);
            else T((beds.Count>2?$"und {beds.Count-2} weitere Beete. ":"")+"Pflege, Abstand und Standort ändern die Erbanlagen nicht.",1049,724,378,13,Fade);
        }

        var naming=V.CanName(line);
        if(!naming.Ok){
            T(naming.Message,645,762,620,15,Fade);
            Button(1277,741,150,42,"Sorte benennen",()=>{},blocked:naming.Message,size:16,control:"Sorte benennen");
            return;
        }
        if(bankDraft!=line.Id){bankDraft=line.Id;bankName=line.Name??"";}
        SearchField("seedbank.name",645,742,430,bankName,s=>bankName=s,$"Sortenname   ·   höchstens {SeedBank.NameLength} Zeichen");
        string clean=Valley.CleanName(bankName);
        Button(1085,741,200,42,line.Name==null?"Sorte benennen":"Umbenennen",()=>{
            if(App.Act(V.NameLine(line.Id,bankName)))bankName=line.Name??"";
        },blocked:clean.Length<2?"Trage links einen Namen mit mindestens zwei Zeichen ein oder nutze den Vorschlag.":clean==line.Name?"Die Sorte trägt diesen Namen bereits.":null,
            primary:true,size:16,control:"Sorte benennen");
        Button(1295,741,132,42,"Vorschlag",()=>bankName=V.SuggestName(line),size:16,control:"Namensvorschlag",
            advice:"Schlägt einen Namen nach dem stärksten Merkmal und dem Aussehen vor.");
    }

    void PedigreeTab(Strain line){
        T("STAMMBAUM   ·   DREI GENERATIONEN ZURÜCK",645,402,360,15,Green);
        T("Gelbe Marke: Vater (Pollenspender)",1001,402,420,14,Fade,false,false,true);
        const float top=422,height=308;
        bool lost=false;
        int Leaves(Strain? s,int depth)=>s==null||depth==SeedBank.Ancestors||s.Dam==0?1:
            Leaves(V.Line(s.Dam),depth+1)+(s.Sire>0?Leaves(V.Line(s.Sire),depth+1):0);
        void Join(float x,float y,float next){
            DrawLine(new(x,y),new(x+6,y),Line,1.5f);DrawLine(new(x+6,y),new(x+6,next),Line,1.5f);DrawLine(new(x+6,next),new(x+12,next),Line,1.5f);
        }
        // role: 0 this line, 1 mother of a cross, 2 father, 3 mother of a selfing.
        void Node(Strain? s,int id,int depth,float from,float span,int role){
            float x=645+depth*197,mid=from+span/2;
            bool two=span>=54,root=depth==0,gone=s==null;
            lost|=gone;
            float h=two?46:Math.Min(32,span-4),y=mid-h/2;
            var rect=new Rect2(x,y,185,h);
            bool link=!root&&!gone;
            if(link)RowCard(rect,"Ahn "+id,()=>SelectLine(s!.Trade?0:s.Id),radius:8);
            else Box(x,y,185,h,root?Botanical.Hover:new("e2e6df"),8);
            Box(x+5,y+5,4,h-10,role==2?Ochre:Green,2);
            string name=gone?$"Linie {id}":V.StrainName(s!);
            if(two){
                // Role on the left, stability on the right. A selfing has one parent only.
                T(role switch{0=>"Diese Linie",1=>"Mutter",2=>"Vater",_=>"Selbstung aus"},x+16,y+14,100,13,root?Sub:Fade);
                T(gone?"ausgetragen":s!.Trade?"":$"{s.Stability} %",x+100,y+14,79,13,root?Sub:Fade,false,false,true);
                T(name,x+16,y+33,163,16,root?Milk:Ink,false,true);
            }else T(name,x+16,mid,163,15,root?Milk:gone?Fade:Ink,false,true);
            if(gone||depth==SeedBank.Ancestors||s!.Dam==0)return;
            var dam=V.Line(s.Dam);
            var sire=s.Sire>0?V.Line(s.Sire):null;
            int a=Leaves(dam,depth+1),b=s.Sire>0?Leaves(sire,depth+1):0;
            float cut=span*a/(a+b);
            Join(x+185,mid,from+cut/2);
            Node(dam,s.Dam,depth+1,from,cut,s.Sire>0?1:3);
            if(s.Sire==0)return;
            Join(x+185,mid,from+cut+(span-cut)/2);
            Node(sire,s.Sire,depth+1,from+cut,span-cut,2);
        }
        Node(line,line.Id,0,top,height,0);
        if(line.Trade){
            T("Handelssaat hat am Hof keinen Stammbaum",860,548,560,22,Ink,false,true);
            Hint("Sie ist eine Hybridsaat aus zwei reinen Elternlinien des Züchters. Mit der ersten eigenen Saat beginnt dein Zuchtbuch: Jede Linie merkt sich Mutter, Vater, Beet und Tag.",860,586,540,Fade,16,23);
        }
        T(line.Trade?"F1-Hybride aus dem Handel   ·   die Nachkommen spalten in allen vier Merkmalen auf":
            lost?"Ausgetragene Vorfahren stehen nicht mehr im Zuchtbuch. Ihr Platz im Stammbaum bleibt erhalten.":
            $"Generation {line.Generation} am Hof   ·   F{line.Filial} nach der letzten Kreuzung   ·   ein Klick auf einen Vorfahren öffnet dessen Linie",645,762,776,15,Fade);
    }

    void BreedingLogTab(Strain line){
        bool all=line.Trade||bankScope==1;
        T("ZUCHTHISTORIE",645,407,300,15,Green);
        Choice("seedbank.scope",1147,388,280,["Nur diese Linie","Ganzer Hof"],all?1:0,i=>{bankScope=i;bankLogPage=0;},
            "Einträge dieser Linie oder des ganzen Zuchtbuchs zeigen. Handelssaat führt keine eigenen Einträge.");
        var notes=V.BreedingLog(all?0:line.Id).Reverse().ToList();
        var book=V.BreedingRecord();
        T(all?$"{book.Lines} Linien gezogen   ·   {book.Crosses} Kreuzungen   ·   {book.Named} Hofsorten   ·   {book.Stable} samenfest   ·   höchste Generation {book.TopGeneration}   ·   {book.Rare} selten   ·   {book.Mutations} Mutationen":
            $"{V.StrainName(line)}   ·   {Tally(line)}",645,442,776,15,Ink);
        int pages=Math.Max(1,(notes.Count+LogRows-1)/LogRows);
        bankLogPage=Math.Clamp(bankLogPage,0,pages-1);
        if(notes.Count==0){
            T(all?"Noch keine Einträge":"Keine Einträge mehr zu dieser Linie",645,548,776,24,Ink,true,true);
            Hint(all?"Das Zuchtbuch beginnt mit der ersten eigenen Saat: reife Erbsen oder Buschbohnen zwei Nächte stehen lassen und am Beet die Saat nehmen.":
                $"Das Zuchtbuch behält die letzten {SeedBank.History} Einträge des ganzen Hofs. Ältere Notizen dieser Linie sind herausgefallen. Herkunft, Stammbaum und Erbanlagen bleiben erhalten.",795,590,480,Fade,17,24);
        }
        int row=0;
        bankLogFits=true;
        foreach(var note in notes.Skip(bankLogPage*LogRows).Take(LogRows)){
            int y=462+row++*34;
            bankLogFits&=Body.GetStringSize(note.Text,fontSize:13).X<=458;
            var rect=new Rect2(639,y,788,30);
            var target=V.Line(note.Line) is {Founder:false} known&&known.Id!=bankLine?known:null;
            if(target!=null)RowCard(rect,"Zuchtnotiz "+note.Line,()=>{bankCrop=target.Crop;SelectLine(target.Id);},radius:7);
            else Box(639,y,788,30,bankRow,7);
            T($"Tag {note.Day}",653,y+15,74,15,Green);
            T((note.Crop==""?"":Valley.Content.Goods[note.Crop].Name+" ")+note.Name,735,y+15,215,15,Ink,false,true);
            T(note.Text,960,y+15,458,14,Ink);
        }
        PageButton(645,741,150,42,"Neuere",()=>bankLogPage--,blocked:bankLogPage>0?null:"Das sind die neuesten Einträge.",size:16,control:"Zuchtnotizen neuer");
        PageButton(805,741,150,42,"Ältere",()=>bankLogPage++,blocked:bankLogPage+1<pages?null:"Es gibt keine älteren Einträge.",size:16,control:"Zuchtnotizen älter");
        T($"Seite {bankLogPage+1} von {pages}   ·   {(notes.Count==1?"1 Eintrag":notes.Count+" Einträge")}   ·   das Buch behält die letzten {SeedBank.History}",969,762,452,15,Fade,false,false,true);
    }

    void CrossTab(){
        string name=Valley.Content.Goods[bankCrop].Name;
        T("KREUZEN   ·   AM BLÜHTAG, EINEN TAG VOR DER REIFE",645,402,470,15,Green);
        var mothers=F.Tiles.Where(t=>t.Crop==bankCrop&&V.By(t.Id) is {Grows:true,Owner:0})
            .OrderBy(t=>V.InBloom(t)?0:t.Ready?2:1).ThenBy(t=>t.Definition.Days-t.Age).ThenBy(t=>t.Id).ToList();
        if(mothers.Count==0){
            T($"Zurzeit wächst keine {name} auf dem Hof",645,548,776,24,Ink,true,true);
            Hint("Säe zwei verschiedene Linien auf zwei Beete, sodass beide am selben Tag blühen. Gekreuzt wird einen Tag vor der Reife.",795,590,480,Fade,17,24);
            Button(1217,741,210,42,"Blüten kreuzen",()=>{},blocked:$"Auf dem Hof wächst zurzeit keine {name}.",primary:true,size:17,control:"Kreuzen");
            return;
        }
        if(mothers.All(t=>t.Id!=bankMother)){bankMother=(mothers.FirstOrDefault(V.InBloom)??mothers[0]).Id;bankFather=0;}
        var mother=mothers.First(t=>t.Id==bankMother);
        var dam=V.StrainOf(mother);
        var seed=V.CanMother(mother);
        var donors=V.PollenDonors(mother).OrderBy(d=>d.Check.Ok?0:d.Bed.Crop==bankCrop?1:2).ThenBy(d=>d.Bed.Id).ToList();
        if(donors.All(d=>d.Bed.Id!=bankFather))bankFather=0;
        void Pager(int x,int page,int count,Action<int> turn,string label){
            if(count<=CrossRows)return;
            PageButton(x,414,34,30,"‹",()=>turn(page-1),blocked:page>0?null:"Du bist am Anfang der Liste.",size:19,control:label+" zurück");
            PageButton(x+42,414,34,30,"›",()=>turn(page+1),blocked:(page+1)*CrossRows<count?null:"Es gibt keine weiteren Beete.",size:19,control:label+" weiter");
        }
        bankMotherPage=Math.Clamp(bankMotherPage,0,(mothers.Count-1)/CrossRows);
        bankFatherPage=Math.Clamp(bankFatherPage,0,Math.Max(0,(donors.Count-1)/CrossRows));
        T("Mutterbeet   ·   trägt später die Saat",645,430,296,16,Ink,false,true);
        Pager(947,bankMotherPage,mothers.Count,p=>bankMotherPage=p,"Mutterbeete");
        int row=0;
        foreach(var t in mothers.Skip(bankMotherPage*CrossRows).Take(CrossRows)){
            int y=448+row++*49,id=t.Id;
            bool selected=id==bankMother,bloom=V.CanMother(t).Ok;
            var rect=new Rect2(639,y,384,45);
            RowCard(rect,"Mutterbeet "+id,()=>{bankMother=id;bankFather=bankFatherPage=0;},selected);
            T($"Beet {id}   ·   {V.StrainName(V.StrainOf(t))}",653,y+14,356,16,selected?Milk:Ink,false,true);
            T(V.BloomState(t),653,y+33,356,14,selected?(bloom?Ochre:Sub):bloom?Green:Fade);
        }
        T("Pollenspender   ·   zweites Beet derselben Art",1049,430,296,16,Ink,false,true);
        Pager(1351,bankFatherPage,donors.Count,p=>bankFatherPage=p,"Pollenspender");
        if(donors.Count==0)Hint("Es gibt kein zweites Beet mit Erbse oder Buschbohne. Zum Kreuzen brauchst du zwei Beete mit verschiedenen Linien derselben Art.",1049,474,372,Fade,16,22);
        row=0;
        foreach(var (bed,check) in donors.Skip(bankFatherPage*CrossRows).Take(CrossRows)){
            int y=448+row++*49,id=bed.Id;
            bool selected=id==bankFather;
            var sire=V.StrainOf(bed);
            var rect=new Rect2(1043,y,384,45);
            RowCard(rect,"Pollenbeet "+id,()=>bankFather=id,selected);
            T($"Beet {id}   ·   {Valley.Content.Goods[bed.Crop].Name} {V.StrainName(sire)}",1057,y+14,356,16,selected?Milk:Ink,false,true);
            // While the mother is not in flower every pair fails for her reason. Show what the donor itself would allow.
            string note=seed.Ok?(check.Ok?"Blüht heute   ·   als Pollenspender möglich":check.Message):
                bed.Crop!=bankCrop?"Andere Art   ·   kreuzt sich nicht":sire.Trade==dam.Trade&&(sire.Trade||sire.Id==dam.Id)?"Dieselbe Linie wie die Mutter":V.BloomState(bed);
            T(note,1057,y+33,356,14,seed.Ok&&check.Ok?(selected?Ochre:Green):selected?Sub:seed.Ok?Rust:Fade);
        }
        var pair=bankFather==0?default:V.CanCross(mother,bankFather);
        string? blocked=!seed.Ok?seed.Message:bankFather==0?"Wähle rechts einen Pollenspender, der heute blüht.":pair.Ok?null:pair.Message;
        // Both parents side by side with what their seed can become, so that the choice of the pair is a decision.
        var father=bankFather==0?null:V.StrainOf(F.Find(bankFather)!);
        Box(639,648,788,86,bankRow,8);
        foreach(var trait in Enum.GetValues<Trait>())T(Genome.Traits[(int)trait],947+(int)trait*120,661,116,13,Fade,true);
        void Levels(string label,float y,Func<Trait,string> level,Color color){
            T(label,653,y,286,15,color);
            foreach(var trait in Enum.GetValues<Trait>())T(level(trait),947+(int)trait*120,y,116,15,color,true);
        }
        Levels("Mutter   ·   "+V.StrainName(dam),681,t=>$"{dam.Score(t)+1}",Ink);
        if(father==null)T("Vater   ·   noch kein Pollenspender gewählt",653,701,760,15,Fade);
        else{
            Levels("Vater   ·   "+V.StrainName(father),701,t=>$"{father.Score(t)+1}",Ink);
            Levels("Nachkommen   ·   Stufen von 1 bis 5",721,t=>{
                var (low,high)=Genome.Range(dam.Genes,father.Genes,t);
                return low==high?$"{low+1}":$"{low+1}–{high+1}";
            },pair.Ok?Ochre:Fade);
        }
        if(blocked!=null)Paragraph(blocked,645,753,556,Rust,2,15,20);
        else{
            T(pair.Message,645,752,556,15,Green);
            T("Die Saat der Mutter trägt danach die Anlagen beider Eltern.",645,773,556,14,Fade);
        }
        Button(1217,741,210,42,"Blüten kreuzen",()=>{
            if(App.Act(V.Cross(V.By(mother.Id)!.At,bankFather)))App.Open("");
        },blocked:blocked,primary:true,size:17,control:"Kreuzen",
            advice:"Die Hofperson geht zum Mutterbeet und bestäubt die Blüten. Danach die Hülsen ausreifen lassen und die Saat nehmen.");
    }
}
