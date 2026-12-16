using Bloom;
using Godot;
namespace Tal;

// The farm chronicle is a view of the paused ledger. Every figure comes from the
// core. Nothing in this window books, awards or changes an entry.
public partial class Hud
{
    int chronicleTab,honourChoice,chroniclePage,chronicleYear,yearPage,chronicleShown;
    string chronicleQuery="";
    // Read by the client probe.
    internal (int Tab,string Track,int Lines,int Year) ChronicleView=>
        (chronicleTab,HonourBook.Tracks[Math.Clamp(honourChoice,0,HonourBook.Tracks.Count-1)].Key,chronicleShown,chronicleYear);
    static readonly string[] chronicleTabs=["Auszeichnungen","Chronik","Jahre","Stammkunden"];
    static readonly Color Leaf=new("e6eee7");

    void ResetChronicle(){
        chronicleTab=honourChoice=chroniclePage=chronicleYear=yearPage=chronicleShown=0;chronicleQuery="";
    }
    void OpenChronicle(int tab=0,string honour=""){
        OpenReview(ChronicleTab);
        chronicleTab=tab;
        if(HonourBook.ById.TryGetValue(honour,out var def))
            honourChoice=Math.Max(0,HonourBook.Tracks.ToList().IndexOf(def.Track));
    }
    // A notice leads to the page that holds its entry.
    internal void OpenChronicle(Bulletin note){
        var (head,title,_)=HonourNote(note);
        if(head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==title) is {} def)OpenChronicle(0,def.Id);
        else OpenChronicle(title.StartsWith("Jahr ")?2:0);
    }
    // Headline, title and body of a chronicle notice. The catalogue guarantees titles without separators.
    static (string Head,string Title,string Body) HonourNote(Bulletin note){
        var part=note.Text.Split(" · ",3);
        if(part.Length==3&&part[0] is "Auszeichnung" or "Neuer Rang")return (part[0],part[1],part[2]);
        return part.Length>1?("Hofchronik",part[0],note.Text[(part[0].Length+3)..]):("Hofchronik",noticeNames[(int)note.Kind],note.Text);
    }
    // What a chronicle card shows below its title: the entry and where the farm stands with it.
    (string Body,string Line) HonourCard((string Head,string Title,string Body) entry){
        var fame=V.Standing();
        if(entry.Head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==entry.Title) is {} def)
            return (def.Text,$"+{def.Points} Ansehen   ·   {fame.Title}   ·   {fame.Points} von {HonourBook.Total}");
        if(entry.Head=="Neuer Rang")
            return (entry.Body,fame.Ceiling==0?"Höchster Rang im Tal":$"Nächster Rang   ·   {fame.Next} ab {fame.Ceiling} Ansehen");
        if(entry.Title.Split(' ') is ["Jahr",var number,..]&&int.TryParse(number,out int year)&&V.Annals.Years.Find(y=>y.Year==year) is {} p)
            return ($"{p.Harvest} Stück geerntet   ·   {p.Sold} verkauft   ·   Ergebnis {Cash(p.Result)}",
                p.Crop==""?"Die Jahresseite steht in der Hofchronik":$"Kultur des Jahres   ·   {Product(p.Crop)} mit {p.CropUnits} Stück");
        return (entry.Body,$"{fame.Title}   ·   Ansehen {fame.Points} von {HonourBook.Total}");
    }
    void ChronicleSection(int tab){
        chronicleTab=tab;chroniclePage=yearPage=0;
    }
    void ChronicleWindow(){
        var fame=V.Standing();
        var book=V.Annals;
        var tracks=V.HonourTracks();
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Jahr {F.Year}","Hofchronik");
        ReturnButton(1081,58);
        int[] xs=[452,648,798,936],ws=[186,140,128,181];
        for(int i=0;i<chronicleTabs.Length;i++){
            int tab=i;
            TabButton(xs[i],96,ws[i],42,chronicleTabs[i],()=>ChronicleSection(tab),chronicleTab==i,size:17);
        }
        Button(1127,96,205,42,"Zum Hofbuch",()=>OpenReview(0),size:17);
        Box(155,183,347,537,Pine,18);
        T("ANSEHEN",178,217,294,16,Sub);
        T(fame.Points.ToString(),178,263,150,38,Milk,false,true);
        T($"von {HonourBook.Total}",330,270,150,16,Sub,false,false,true);
        T(fame.Title,178,312,302,23,Ochre,false,true);
        Meter(178,336,302,fame.Ceiling==0?1:(double)(fame.Points-fame.Floor)/(fame.Ceiling-fame.Floor),Ochre,true);
        T(fame.Ceiling==0?"Höchster Rang erreicht":$"Nächster Rang   ·   {fame.Next} ab {fame.Ceiling}",178,362,302,15,Sub);
        void Row(int y,string label,string value){
            T(label,178,y,190,17,Sub);T(value,341,y,139,17,Milk,false,false,true);
        }
        Row(410,"Auszeichnungen",$"{fame.Honours} von {fame.Total}");
        Row(443,"Abgeschlossene Jahre",book.Years.Count.ToString());
        Row(476,"Stammkunden",$"{V.Buyers.Count(a=>V.PatronOf(a.Id)?.Tier(F.Day)>=2)} von {V.Buyers.Count()}");
        Row(509,"Chronik seit",$"Tag {book.Since}");
        T("NÄCHSTES ZIEL",178,562,302,15,Ochre);
        if(tracks.Where(t=>t.Next!=null).MaxBy(t=>t.Progress) is {Next:{} next} goal){
            T(next.Title,178,593,302,19,Milk,false,true);
            T($"{goal.Track.Name}   ·   {goal.Track.Ratio(goal.Value,next.Need)}",178,621,302,15,Sub);
            Meter(178,641,302,goal.Progress,Mint,true);
        }else T("Alle Auszeichnungen eingetragen",178,593,302,18,Milk,false,true);
        Hint("Ansehen bringt kein Geld und stellt keine Aufgaben.",178,678,300,Sub,15,20);
        Button(155,738,166,45,"Hofkasse",()=>OpenFinance());
        Button(331,738,171,45,"Haushalte",()=>OpenFreight(4));
        switch(chronicleTab){
            case 1:ChronicleList();break;
            case 2:YearBook(book);break;
            case 3:PatronBoard();break;
            default:HonourBoard(tracks,book);break;
        }
    }

    void HonourBoard(IReadOnlyList<TrackState> tracks,Chronicle book){
        T("Wertungen",546,208,300,23,Ink,false,true);
        T($"{tracks.Sum(t=>t.Earned)} von {HonourBook.All.Count} Stufen eingetragen",850,210,590,16,Green,false,false,true);
        honourChoice=Math.Clamp(honourChoice,0,tracks.Count-1);
        for(int i=0;i<tracks.Count;i++){
            var t=tracks[i];
            int pos=i,x=546+i%2*224,y=236+i/2*56;
            bool active=i==honourChoice;
            // Wertungen sind eine Auswahl: gemeinsame Optionsfläche mit Messingkontur für die gewählte.
            var ink=Face(FaceRole.Option,new(x,y,216,50),"Wertung "+t.Track.Key,()=>honourChoice=pos,active,radius:11);
            T(t.Track.Name,x+13,y+17,138,16,ink,false,true);
            T($"{t.Earned} / {t.Tiers.Length}",x+150,y+17,54,15,active?Ochre:Mint,false,false,true);
            Meter(x+13,y+34,190,t.Progress,t.Next==null?Ochre:Mint,true);
        }
        var chosen=tracks[honourChoice];
        Box(1002,236,438,498,Pine,18);
        T(chosen.Track.Name.ToUpperInvariant(),1026,268,250,15,Mint);
        T(chosen.Points>0?$"+{chosen.Points} Ansehen":"noch ohne Ansehen",1262,268,156,15,Ochre,false,false,true);
        T(chosen.Track.Show(chosen.Value),1026,307,392,27,Milk,false,true);
        T(chosen.Next is {} goal?$"Nächste Stufe   ·   {chosen.Track.Ratio(chosen.Value,goal.Need)}":"Alle Stufen eingetragen",1026,341,392,15,Sub);
        for(int i=0;i<chosen.Tiers.Length;i++){
            var def=chosen.Tiers[i];
            int y=376+i*70;
            bool earned=i<chosen.Earned,next=i==chosen.Earned;
            Sign("star",1038,y+12,21,earned?Ochre:Slate);
            T(def.Title,1060,y+12,280,17,earned?Milk:Sub,false,true);
            T($"+{def.Points}",1344,y+12,74,16,earned?Ochre:Sub,false,false,true);
            T(def.Text,1060,y+33,358,14,Sub);
            string state=earned&&book.Honours.Find(h=>h.Id==def.Id) is {} entry?$"Tag {entry.Day}   ·   Beleg {chosen.Track.Show(entry.Proof)}":
                next?$"Offen   ·   {chosen.Track.Ratio(chosen.Value,def.Need)}":$"Offen   ·   ab {chosen.Track.Show(def.Need)}";
            T(state,1060,y+52,358,14,earned?Mint:next?Ochre:Sub);
        }
        T("Jede Stufe wird einmal eingetragen, mit Tag und Beleg. Rückbau oder eine Pause nehmen nichts zurück.",546,766,894,16,Fade);
    }

    void ChronicleList(){
        string[] years=["Alle Jahre",..Enumerable.Range(1,F.Year).Select(y=>"Jahr "+y)];
        chronicleYear=Math.Clamp(chronicleYear,0,F.Year);
        SearchField("chronicle.find",546,203,396,chronicleQuery,s=>{chronicleQuery=s;chroniclePage=0;},"Titel, Art, Jahr oder Kultur");
        Choice("chronicle.year",956,204,200,years,chronicleYear,n=>{chronicleYear=n;chroniclePage=0;},"Einträge eines Hofjahres zeigen.");
        var lines=V.ChronicleLines(chronicleQuery,chronicleYear);
        chronicleShown=lines.Count;
        chroniclePage=Math.Min(chroniclePage,Math.Max(0,(lines.Count-1)/7));
        PageBar(lines.Count==1?"1 Eintrag":$"{lines.Count} Einträge",1176,206,264,lines.Count,chroniclePage,7,n=>chroniclePage=n);
        if(lines.Count==0){
            T("Keine passenden Einträge",546,316,800,27,Ink,false,true);
            Hint("Die Suche reicht über alle Jahre. Probiere „Jahresseite“, „Rekord“, den Titel einer Auszeichnung oder eine Kultur wie „Radieschen“.",546,372,760,Fade,19,27);
            Button(546,470,300,48,"Alle Einträge zeigen",()=>{chronicleQuery="";chronicleYear=0;chroniclePage=0;},true);
            return;
        }
        int y=262;
        foreach(var line in lines.Skip(chroniclePage*7).Take(7)){
            Box(546,y,894,62,Leaf,12);
            T($"Tag {line.Day}",568,y+21,96,17,Ink,false,true);
            T($"Jahr {line.Year}",568,y+44,96,14,Fade);
            Sign(line.Kind switch{"Auszeichnung"=>"star","Jahresseite"=>"book","Rekord"=>"grade",_=>"home"},690,y+31,25,Green);
            T(line.Title,718,y+21,470,17,Ink,false,true);
            T(line.Text,718,y+44,702,14,Fade);
            T(line.Points>0?$"{line.Kind}   ·   +{line.Points} Ansehen":line.Kind,1196,y+21,224,14,Green,false,false,true);
            y+=70;
        }
    }

    void YearBook(Chronicle book){
        int span=4*F.Options.Length,date=(F.Day-1)%span+1;
        var now=V.RunningYear();
        Box(546,203,430,268,Leaf,14);
        T($"LAUFENDES JAHR {F.Year}",568,232,220,15,Green);
        T($"Tag {date} von {span}",770,232,186,15,Fade,false,false,true);
        Meter(568,251,388,(double)date/span,Green);
        void Line(int y,string label,string value,Color? tone=null){
            T(label,568,y,190,17,Fade);T(value,740,y,216,17,tone??Ink,false,true,true);
        }
        Line(288,"Geerntet",$"{now.Harvest} Stück");
        Line(320,"Verkauft",$"{now.Sold} Stück");
        Line(352,"Einnahmen",Euro.Show(now.Income));
        Line(384,"Ausgaben",Euro.Show(now.Cost));
        Line(416,"Ergebnis",Cash(now.Result),now.Result<0?Rust:Green);
        Line(448,"Kultur des Jahres",now.Crop==""?"–":$"{Product(now.Crop)}   ·   {now.CropUnits}");
        Box(546,485,430,256,Leaf,14);
        T("REKORDE",568,514,388,15,Green);
        if(book.Records.Count==0)Hint("Mit dem ersten Tagesabschluss stehen hier dein bester Tag, die größte Ernte und der höchste Kassenstand.",568,552,388,Fade,16,22);
        int row=0;
        foreach(var (key,name) in Chronicle.RecordNames){
            if(!book.Records.TryGetValue(key,out var mark))continue;
            int y=549+34*row++;
            T(name,568,y,188,16,Fade);
            T(key switch{"ernte" or "absatz"=>$"{mark.Value:0} Stück","gewinn" or "jahr"=>Cash(mark.Value),_=>Euro.Show(mark.Value)},748,y,122,16,Ink,false,true,true);
            T(key=="jahr"?$"Jahr {mark.Day/span}":$"Tag {mark.Day}",876,y,80,14,Fade,false,false,true);
        }
        PageBar("Abgeschlossene Jahre",1000,206,440,book.Years.Count,yearPage,3,n=>yearPage=n);
        if(book.Years.Count==0){
            Hint($"Am Ende von Tag {F.Year*span} bindet die Chronik die erste Jahresseite aus deinen Tagesabschlüssen: Ernte, Verkauf, Ergebnis und die Kultur des Jahres.",1000,266,430,Fade,18,25);
            return;
        }
        yearPage=Math.Min(yearPage,(book.Years.Count-1)/3);
        int top=252;
        foreach(var p in Enumerable.Reverse(book.Years).Skip(yearPage*3).Take(3)){
            Box(1000,top,440,154,Pine,16);
            T($"Jahr {p.Year}",1022,top+31,190,23,Milk,false,true);
            T(Cash(p.Result),1222,top+31,196,21,p.Result<0?Coral:Mint,false,true,true);
            T($"{p.Harvest} geerntet   ·   {p.Sold} verkauft   ·   {p.Prime} Premium",1022,top+67,396,15,Sub);
            T($"Einnahmen {Euro.Show(p.Income)}   ·   Ausgaben {Euro.Show(p.Cost)}",1022,top+93,396,15,Sub);
            T(p.Crop==""?"Keine Ernte in diesem Jahr":$"Kultur des Jahres   ·   {Product(p.Crop)} mit {p.CropUnits} Stück",1022,top+124,396,16,Milk);
            top+=163;
        }
    }

    void PatronBoard(){
        foreach(var a in V.Buyers){
            int i=a.Id-2,x=546+i%2*452,y=203+i/2*268;
            var p=V.PatronOf(a.Id);
            int tier=p?.Tier(F.Day)??0,earned=p?.Earned??0;
            Box(x,y,442,256,Leaf,15);
            T(a.Name,x+22,y+33,200,23,Ink,false,true);
            T(Valley.Occupation(a.Id),x+22,y+61,200,15,Fade);
            T(Patron.Names[tier],x+226,y+33,194,19,tier>0?Green:Fade,false,true,true);
            T(tier>0?$"+{Patron.Step*tier} % an Hofstand und Haustür":"noch kein Treueaufschlag",x+196,y+61,224,15,tier>0?Green:Fade,false,false,true);
            if(p==null){
                Hint("Noch kein Einkauf. Verkaufe am Markt, am Hofstand oder bei einer Dorfrunde an diesen Haushalt.",x+22,y+112,398,Fade,17,24);
                continue;
            }
            int floor=earned==0?0:Patron.Steps[earned-1],ceiling=earned<Patron.Steps.Length?Patron.Steps[earned]:0;
            Meter(x+22,y+90,398,ceiling==0?1:(double)(p.Score-floor)/(ceiling-floor),Green);
            T(ceiling==0?$"Vertrauen {p.Score}   ·   höchste Stufe erreicht":$"Vertrauen {p.Score}   ·   {Patron.Names[earned+1]} ab {ceiling}",x+22,y+115,398,15,Green);
            T($"{p.Days} Kauftage   ·   davon {p.PrimeDays} mit Premium",x+22,y+149,398,16,Ink);
            T($"{p.Units} Stück gekauft   ·   {Euro.Show(p.Paid)} bezahlt",x+22,y+176,398,16,Ink);
            int pause=F.Day-p.Last;
            bool resting=tier<earned;
            T(resting?$"Seit {pause} Tagen kein Einkauf   ·   {Patron.Names[earned]} ruht":
                pause==0?"Heute eingekauft":pause==1?"Letzter Einkauf gestern":$"Letzter Einkauf vor {pause} Tagen",x+22,y+203,398,15,resting?Rust:Fade);
            if(p.Letdowns>0)T(p.Letdowns==1?"Eine Übergabe von dir abgesagt":$"{p.Letdowns} Übergaben von dir abgesagt",x+22,y+229,398,15,Rust);
        }
        Hint($"Ein Tag mit Einkauf zählt 1, mit Premium 2, eine von dir abgesagte Übergabe kostet 2. Ab {Patron.Known} bekannt (+{Patron.Step} %), ab {Patron.Regular} Stammkunde (+{2*Patron.Step} %), ab {Patron.Loyal} treu (+{3*Patron.Step} %). Nach {Patron.Pause} Tagen Pause ruht eine Stufe, nach {Patron.Away} zwei, bis zum nächsten Einkauf.",546,752,894,Fade,15,20);
    }
}
