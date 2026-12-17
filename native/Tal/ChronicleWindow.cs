using Bloom;
using Godot;
namespace Tal;

// The farm chronicle is a view of the paused ledger. Every figure comes from the
// core. Nothing in this window books, awards or changes an entry.
public partial class Hud
{
    int chronicleTab,honourChoice,honourPage,chroniclePage,chronicleYear,yearPage,chronicleShown,showChoice,sealPage;
    string chronicleQuery="";
    // Read by the client probe.
    internal (int Tab,string Track,int Lines,int Year) ChronicleView=>
        (chronicleTab,HonourBook.Tracks[Math.Clamp(honourChoice,0,HonourBook.Tracks.Count-1)].Key,chronicleShown,chronicleYear);
    internal (int Page,string Class) ShowView=>(honourPage,ShowBook.Classes[Math.Clamp(showChoice,0,ShowBook.Classes.Count-1)].Key);
    static readonly string[] chronicleTabs=["Auszeichnungen","Chronik","Jahre","Stammkunden","Dorfschau","Schwerpunkte"];
    static readonly Color Leaf=new("e6eee7");
    // Two columns of nine fit beside the tiers of the chosen track.
    const int TracksPerPage=18,ShowTab=4,FocusTab=5;
    // The longest name of a track fits beside its count of tiers at this size.
    const int TrackNameWidth=152,TrackNameSize=15;

    void ResetChronicle(){
        chronicleTab=honourChoice=honourPage=chroniclePage=chronicleYear=yearPage=chronicleShown=showChoice=sealPage=0;chronicleQuery="";
    }
    void OpenChronicle(int tab=0,string honour=""){
        OpenReview(ChronicleTab);
        chronicleTab=tab;
        if(HonourBook.ById.TryGetValue(honour,out var def)){
            honourChoice=Math.Max(0,HonourBook.Tracks.ToList().IndexOf(def.Track));
            honourPage=honourChoice/TracksPerPage;
        }
    }
    // A notice leads to the page that holds its entry.
    internal void OpenChronicle(Bulletin note){
        var (head,title,_)=HonourNote(note);
        if(head=="Dorfschau")OpenChronicle(ShowTab);
        else if(head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==title) is {} def)OpenChronicle(0,def.Id);
        else OpenChronicle(title.StartsWith("Jahr ")?2:0);
    }
    // Headline, title and body of a chronicle notice. The catalogue guarantees titles without separators.
    static (string Head,string Title,string Body) HonourNote(Bulletin note){
        var part=note.Text.Split(" · ",3);
        if(part.Length==3&&part[0] is "Auszeichnung" or "Neuer Rang" or "Dorfschau")return (part[0],part[1],part[2]);
        return part.Length>1?("Hofchronik",part[0],note.Text[(part[0].Length+3)..]):("Hofchronik",noticeNames[(int)note.Kind],note.Text);
    }
    // What a chronicle card shows below its title: the entry and where the farm stands with it.
    (string Body,string Line) HonourCard((string Head,string Title,string Body) entry){
        var fame=V.Standing();
        if(entry.Head=="Auszeichnung"&&HonourBook.All.FirstOrDefault(h=>h.Title==entry.Title) is {} def)
            return (def.Text,$"+{def.Points} Ansehen   ·   {fame.Title}   ·   {fame.Points} von {HonourBook.Total}");
        if(entry.Head=="Neuer Rang")
            return (entry.Body,fame.Ceiling==0?"Höchster Rang im Tal":$"Nächster Rang   ·   {fame.Next} ab {fame.Ceiling} Ansehen");
        if(entry.Head=="Dorfschau")
            return (entry.Body,V.ShowMedals() is {Entries:>0} won?$"{won.Gold} Gold   ·   {won.Silver} Silber   ·   {won.Bronze} Bronze":"Bronze ab 55, Silber ab 70, Gold ab 85 Punkten");
        if(entry.Title.Split(' ') is ["Jahr",var number,..]&&int.TryParse(number,out int year)&&V.Annals.Years.Find(y=>y.Year==year) is {} p)
            return ($"{p.Harvest} Stück geerntet   ·   {p.Sold} verkauft   ·   Ergebnis {Cash(p.Result)}",
                p.Crop==""?"Die Jahresseite steht in der Hofchronik":$"Kultur des Jahres   ·   {Product(p.Crop)} mit {p.CropUnits} Stück");
        return (entry.Body,$"{fame.Title}   ·   Ansehen {fame.Points} von {HonourBook.Total}");
    }
    void ChronicleSection(int tab){
        chronicleTab=tab;chroniclePage=yearPage=sealPage=0;
    }
    void ChronicleWindow(){
        var fame=V.Standing();
        var book=V.Annals;
        var tracks=V.HonourTracks();
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Jahr {F.Year}","Hofchronik");
        ReturnButton(1081,58);
        // Six sections beside the title, each label with the same margin as before.
        int[] xs=[360,538,648,740,904,1034],ws=[170,102,84,156,122,154];
        for(int i=0;i<chronicleTabs.Length;i++){
            int tab=i;
            TabButton(xs[i],96,ws[i],42,chronicleTabs[i],()=>ChronicleSection(tab),chronicleTab==i,size:17);
        }
        LinkButton(1206,96,150,42,"Zum Hofbuch",()=>OpenReview(0),size:17);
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
        Row(402,"Auszeichnungen",$"{fame.Honours} von {fame.Total}");
        Row(432,"Abgeschlossene Jahre",book.Years.Count.ToString());
        Row(462,"Stammkunden",$"{V.Buyers.Count(a=>V.PatronOf(a.Id)?.Tier(F.Day)>=2)} von {V.Buyers.Count()}");
        Row(492,"Medaillen der Dorfschau",V.ShowMedals().Medals.ToString());
        Row(522,"Chronik seit",$"Tag {book.Since}");
        T("NÄCHSTES ZIEL",178,562,302,15,Ochre);
        if(tracks.Where(t=>t.Next!=null).MaxBy(t=>t.Progress) is {Next:{} next} goal){
            T(next.Title,178,593,302,19,Milk,false,true);
            T(goal.Track.Aim(goal.Value,next.Need),178,621,302,15,Sub);
            Meter(178,641,302,goal.Progress,Mint,true);
        }else T("Alle Auszeichnungen eingetragen",178,593,302,18,Milk,false,true);
        Hint("Ansehen bringt kein Geld und stellt keine Aufgaben.",178,678,300,Sub,15,20);
        Button(155,738,166,45,"Hofkasse",()=>OpenFinance());
        Button(331,738,171,45,"Haushalte",()=>OpenFreight(4));
        switch(chronicleTab){
            case 1:ChronicleList();break;
            case 2:YearBook(book);break;
            case 3:PatronBoard();break;
            case ShowTab:ShowBoard();break;
            case FocusTab:FocusBoard();break;
            default:HonourBoard(tracks,book);break;
        }
    }

    // Every name, title and text of the catalogue at its place on the board and in the left
    // column, measured with the fonts of the page at their set size. Returns the first text
    // that would have to be shrunk or cut, with the track or tier it belongs to.
    internal string HonourMisfit(){
        string found="";
        void Fit(string owner,string text,int width,int size,bool serif=false){
            if(found==""&&(serif?display:Body).GetStringSize(text,fontSize:size).X>width)found=$"{owner} · {text}";
        }
        foreach(var t in HonourBook.Tracks){
            var tiers=HonourBook.ByTrack[t.Key];
            Fit(t.Key,t.Name,TrackNameWidth,TrackNameSize,true);Fit(t.Key,t.Name.ToUpperInvariant(),250,15);Fit(t.Key,t.Show(tiers[^1].Need),392,27,true);
            foreach(var def in tiers){
                Fit(def.Id,def.Title,280,17,true);Fit(def.Id,def.Title,302,19,true);Fit(def.Id,def.Text,358,14);
                Fit(def.Id,$"Tag 9999   ·   Beleg {t.Show(def.Need)}",358,14);Fit(def.Id,$"Offen   ·   {t.Ratio(def.Need,def.Need)}",358,14);
                Fit(def.Id,$"Nächste Stufe   ·   {t.Ratio(def.Need,def.Need)}",392,15);Fit(def.Id,t.Aim(def.Need,def.Need),302,15);Fit(def.Id,t.Aim(0,def.Need),302,15);
            }
        }
        return found;
    }
    void HonourBoard(IReadOnlyList<TrackState> tracks,Chronicle book){
        honourChoice=Math.Clamp(honourChoice,0,tracks.Count-1);
        honourPage=Math.Clamp(honourPage,0,(tracks.Count-1)/TracksPerPage);
        PageBar("Wertungen",546,196,440,tracks.Count,honourPage,TracksPerPage,n=>honourPage=n);
        T($"{tracks.Sum(t=>t.Earned)} von {HonourBook.All.Count} Stufen eingetragen",1002,210,438,16,Green,false,false,true);
        for(int i=honourPage*TracksPerPage;i<Math.Min(tracks.Count,(honourPage+1)*TracksPerPage);i++){
            var t=tracks[i];
            int pos=i,slot=i-honourPage*TracksPerPage,x=546+slot%2*224,y=236+slot/2*56;
            bool active=i==honourChoice;
            // Wertungen sind eine Auswahl: gemeinsame Kachel mit Messingkontur für die gewählte.
            var ink=ChoiceCard(new(x,y,216,50),"Wertung "+t.Track.Key,()=>honourChoice=pos,active,radius:11);
            T(t.Track.Name,x+13,y+17,TrackNameWidth,TrackNameSize,ink,false,true);
            T($"{t.Earned} / {t.Tiers.Length}",x+168,y+17,36,15,active?Ochre:Mint,false,false,true);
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
            Sign(line.Kind switch{"Auszeichnung" or "Dorfschau"=>"star","Jahresseite"=>"book","Rekord"=>"grade","Hofsorte"=>"sow",_=>"home"},690,y+31,25,line.Kind=="Dorfschau"?Ochre:Green);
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
            int y=546+30*row++;
            T(name,568,y,188,16,Fade);
            T(key switch{"ernte" or "absatz"=>$"{mark.Value:0} Stück","schau"=>$"{mark.Value:0} Punkte","gewinn" or "jahr"=>Cash(mark.Value),_=>Euro.Show(mark.Value)},748,y,122,16,Ink,false,true,true);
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

    // Gold, Silber und Bronze aus den gemeinsamen Farbwerten. Text und Stern nennen die Medaille zusätzlich.
    Color MedalTone(int medal)=>medal switch{3=>Ochre,2=>Botanical.Silver,1=>Botanical.Bronze,_=>Fade};
    static string MedalText(ShowScore score)=>score.Medal==0?$"{ShowScore.Bronze-score.Total} bis Bronze":ShowBook.Medals[score.Medal];
    // One judged piece: product, points and medal, and where the points come from.
    void ShowCard(int y,string item,ShowScore score,bool counted){
        Box(1002,y,438,96,Leaf,12);
        Icon(item,1032,y+31,40);
        T(Product(item),1060,y+20,244,17,Ink,false,true);
        T($"{score.Total} Punkte",1312,y+20,106,16,counted?Ink:Fade,false,true,true);
        T($"Güte {Valley.Content.Quality[score.Grade]} ({score.Quality}) · Frische {score.Fresh} % ({score.Freshness})",1060,y+40,244,13,Fade);
        if(counted)T(MedalText(score),1312,y+40,106,14,MedalTone(score.Medal),false,false,true);
    }
    // A farm variety of the own breeding book is named as such, any other named variety by its kind.
    static string ShowBonus(ShowScore score,bool farm=false)=>(score.Season?$"Saisonware ({ShowScore.SeasonBonus})":"außer Saison (0)")+" · "+
        (score.Named?$"{(farm?"Hofsorte":"benannte Sorte")} ({ShowScore.NameBonus})":"ohne Sorte (0)");
    // The village show: classes on the left, the chosen class with its best lots on the
    // right. Only the button books anything, and only on the day of the show.
    void ShowBoard(){
        var classes=ShowBook.Classes;
        showChoice=Math.Clamp(showChoice,0,classes.Count-1);
        int day=V.NextShow,wait=day-F.Day,season=ShowBook.Season(day,F.Options.Length);
        bool today=wait==0;
        var won=V.ShowMedals();
        T(V.ShowName(day),546,208,250,23,Ink,false,true);
        T(today?$"Heute   ·   Tag {day}":wait==1?$"Morgen   ·   Tag {day}":$"Tag {day}   ·   in {wait} Tagen",800,210,186,16,today?Green:Fade,false,false,true);
        T(won.Entries==0?"Noch keine Wertung":$"{won.Gold} Gold   ·   {won.Silver} Silber   ·   {won.Bronze} Bronze",1002,210,438,16,Green,false,false,true);
        for(int i=0;i<classes.Count;i++){
            var c=classes[i];
            int pos=i,y=236+i*60;
            bool active=i==showChoice;
            // Schauklassen sind eine Auswahl wie die Wertungen: gemeinsame Kachel, Messingkontur für die gewählte.
            var ink=ChoiceCard(new(546,y,440,54),"Schauklasse "+c.Key,()=>showChoice=pos,active,radius:11);
            T(c.Name,562,y+18,290,17,ink,false,true);
            string state;
            if(V.EnteredToday(c.Key) is {} entered){
                var score=V.ShowScoreOf(entered);
                state=$"Eingereicht   ·   {Product(entered.Item)}   ·   {score.Total} Punkte";
            }else if(V.ShowCandidates(c.Key).FirstOrDefault() is {} best)
                state=best.Ready?$"{Product(best.Lot.K)}   ·   {(today?"heute":"voraussichtlich")} {best.Score.Total} Punkte":
                    $"{Product(best.Lot.K)}   ·   {(best.Lot.Until<day?"hält nicht bis zur Schau":"derzeit nicht frei")}";
            else state="Keine Ware dieser Klasse im Lager";
            T(state,562,y+39,408,14,Sub);
            // The best medal so far tells which classes still lack their gold.
            if(V.ClassMedal(c.Key) is >0 and var medal){
                Sign("star",960,y+18,19,MedalTone(medal));
                T("bisher "+ShowBook.Medals[medal],846,y+18,102,14,MedalTone(medal),false,false,true);
            }
        }
        Box(546,660,440,81,Leaf,12);
        T("Güte B 25, A 40, Premium 55   ·   Frische bis 30",562,681,408,14,Ink);
        T("Saisonware 10   ·   benannte Sorte oder Hofsorte 5",562,703,408,14,Ink);
        T("Bronze ab 55 Punkten   ·   Silber ab 70   ·   Gold ab 85",562,725,408,14,Green);

        var chosen=classes[showChoice];
        var seasonal=chosen.Items.Where(k=>ShowBook.InSeason(k,season)).Select(Product).ToArray();
        T(chosen.Name,1002,250,438,19,Ink,false,true);
        T(seasonal.Length==0?$"Zur {V.ShowName(day)} hat in dieser Klasse nichts Saison.":$"In Saison   ·   {string.Join(", ",seasonal)}",1002,274,438,14,Fade);
        if(V.EnteredToday(chosen.Key) is {} done){
            var score=V.ShowScoreOf(done);
            ShowCard(292,done.Item,score,true);
            T(ShowBonus(score,done.Line!=0),1060,348,358,13,Fade);
            T(score.Medal>0?$"Eingereicht   ·   Schausiegel ab morgen bis Tag {done.Day+4*F.Options.Length}":"Eingereicht   ·   ohne Medaille kein Schausiegel",1024,371,394,14,Green);
            Hint("In dieser Klasse ist heute eingereicht. Jede Klasse nimmt je Schau ein Stück an.",1002,418,438,Fade,15,21);
        }else{
            var picks=V.ShowCandidates(chosen.Key);
            if(picks.Count==0)Hint($"Keine Ware dieser Klasse im Lager. Zur Klasse gehören: {string.Join(", ",chosen.Items.Select(Product))}.",1002,310,438,Fade,16,23);
            int y=292;
            // Das beste freie Stück trägt die Haupthandlung, weitere Erzeugnisse bleiben Nebenaktionen.
            bool lead=true;
            foreach(var pick in picks.Take(3)){
                var lot=pick.Lot;
                ShowCard(y,lot.K,pick.Score,pick.Ready);
                if(!pick.Ready)Hint(pick.Blocked,1060,y+59,358,Rust,13,15);
                else{
                    T(ShowBonus(pick.Score,V.ShowLine(lot)!=0),1060,y+56,244,13,Fade);
                    if(today){
                        T($"Charge #{lot.Id}   ·   ein Stück von {lot.N}",1024,y+79,270,14,Fade);
                        Button(1312,y+58,106,30,"Einreichen",()=>App.Act(V.EnterShow(chosen.Key,lot.Id),true),lead,size:15,control:"Einreichen "+lot.K,
                            advice:$"{Product(lot.K)} · {pick.Score.Total} Punkte · {MedalText(pick.Score)}. Das Stück bleibt bei der Dorfschau und bringt kein Geld.");
                        lead=false;
                    }else T($"Charge #{lot.Id}   ·   Stand heute für den Schautag {day}",1024,y+79,394,14,Fade);
                }
                y+=102;
            }
            if(picks.Count>3)T(picks.Count==4?"und 1 weiteres Erzeugnis dieser Klasse im Lager":$"und {picks.Count-3} weitere Erzeugnisse dieser Klasse im Lager",1002,y-1,438,14,Fade);
        }
        var seals=V.ShowSeals();
        Box(1002,606,438,135,Leaf,14);
        sealPage=Math.Clamp(sealPage,0,Math.Max(0,(seals.Count-1)/3));
        PageBar(seals.Count==0?"Schausiegel":seals.Count==1?"1 Schausiegel":$"{seals.Count} Schausiegel",1024,612,394,seals.Count,sealPage,3,n=>sealPage=n);
        if(seals.Count==0)Hint("Eine Medaille gilt ab dem Tag nach der Schau ein Hofjahr lang als Schausiegel des Erzeugnisses.",1024,664,394,Fade,15,21);
        int row=0;
        foreach(var seal in seals.Skip(sealPage*3).Take(3)){
            int y=662+26*row++;
            T(Product(seal.Item),1024,y,170,15,Ink,false,true);
            T($"{ShowBook.Medals[seal.Medal]}   ·   +{seal.Medal} %",1200,y,110,15,MedalTone(seal.Medal));
            T($"bis Tag {seal.Until}",1316,y,102,14,Fade,false,false,true);
        }
        Hint("Je Klasse ein Stück aus dem Hoflager, mit lückenloser Herkunft. Es bleibt bei der Dorfschau und bringt kein Geld. Für prämierte Ware zahlen Haushalte am Hofstand und an der Haustür 1, 2 oder 3 % mehr.",546,752,894,Fade,15,20);
    }

    // The focus of the farm: one card per show class with its state and one action. Every
    // change counts from the next morning, so no price of the running day ever moves. The
    // page recommends no class, so none of its buttons carries the main action.
    void FocusBoard(){
        int places=V.FocusPlaces,used=V.FocusUsed,rank=V.Standing().Rank,next=FocusBook.NextRank(rank);
        T("Schwerpunkte des Hofs",546,208,440,23,Ink,false,true);
        T(places==0?$"Erster Platz ab dem Rang {HonourBook.Ranks[next].Title}":$"Plätze   ·   {used} von {places} belegt",1002,210,438,16,Green,false,false,true);
        var classes=ShowBook.Classes;
        for(int i=0;i<classes.Count;i++){
            var c=classes[i];
            int x=i<4?546:1002,y=236+i%4*106,w=i<4?440:438;
            Box(x,y,w,96,Leaf,12);
            Icon(c.Items[0],x+34,y+34,40);
            T(c.Name,x+64,y+26,w-200,17,Ink,false,true);
            int medal=V.ClassMedal(c.Key);
            T(medal>0?"bisher "+ShowBook.Medals[medal]:"ohne Medaille",x+w-146,y+26,126,14,medal>0?MedalTone(medal):Fade,false,false,true);
            T(c.Key=="glas"?$"{c.Items.Length} Gläser aus der Hofküche":string.Join(", ",c.Items.Select(Product)),x+64,y+48,w-84,13,Fade);
            var entry=V.FocusOf(c.Key);
            string block=V.FocusBlock(c.Key),bonus=$"+{FocusBook.Bonus} %";
            (string state,Color tone)=entry switch{
                {} e when e.From>F.Day=>($"Ab morgen   ·   {bonus}",Green),
                {Until:0} e=>($"Seit Tag {e.From}   ·   {bonus}",Green),
                {} e when e.Until==F.Day=>($"Letzter Tag   ·   {bonus}",Green),
                {} e=>($"Bis Tag {e.Until}   ·   {bonus}",Green),
                _ when medal==0=>("Braucht eine Medaille dieser Klasse",Fade),
                _ when places==0=>($"Erster Platz ab {HonourBook.Ranks[next].Title}",Fade),
                _ when block!=""=>("Alle Plätze belegt",Fade),
                _=>("Frei für einen Schwerpunkt",Ink)
            };
            T(state,x+22,y+79,w-182,14,tone);
            string key=c.Key,control="Schwerpunkt "+key;
            if(entry is {} wait&&wait.From>F.Day)
                Button(x+w-152,y+56,136,30,"Zurücknehmen",()=>App.Act(V.EndFocus(key),true),size:15,control:control,
                    advice:"Die Wahl für morgen zurücknehmen. Der Platz bleibt frei.");
            else if(entry is {Until:0} run){
                int end=Math.Max(F.Day,FocusBook.Earliest(run,F.Options.Length));
                Button(x+w-152,y+56,136,30,"Beenden",()=>App.Act(V.EndFocus(key),true),size:15,control:control,
                    advice:end==F.Day?"Gilt heute zum letzten Mal. Ab morgen ist der Platz frei.":$"Gilt noch bis Tag {end}, eine Jahreszeit nach dem Beginn. Danach ist der Platz frei.");
            }else if(entry is {} ending&&ending.Until>F.Day)
                Button(x+w-152,y+56,136,30,"Beenden",()=>{},blocked:$"Endet bereits nach Tag {ending.Until}.",size:15,control:control);
            else Button(x+w-152,y+56,136,30,"Wählen",()=>App.Act(V.ChooseFocus(key),true),blocked:block==""?null:block,size:15,control:control,
                advice:$"Ab morgen zahlen Haushalte für {(c.Items.Length==1?"dieses Erzeugnis":$"die {c.Items.Length} Erzeugnisse dieser Klasse")} am Hofstand und an der Haustür {FocusBook.Bonus} % mehr.");
        }
        // The places by rank, read from the same table as the rule.
        var opens=Enumerable.Range(1,HonourBook.Ranks.Length-1).Where(r=>FocusBook.Places(r)>FocusBook.Places(r-1))
            .Select(r=>$"{FocusBook.Places(r)} ab {HonourBook.Ranks[r].Title}").ToArray();
        Box(1002,554,438,96,Leaf,12);
        T("Plätze nach Rang",1024,578,394,15,Ink,false,true);
        T(string.Join("   ·   ",opens.Take(2)),1024,602,394,14,Ink);
        T(string.Join("   ·   ",opens.Skip(2)),1024,624,394,14,Ink);
        Hint($"Wähle Schauklassen, in denen dein Hof schon eine Medaille der Dorfschau gewonnen hat. Ab dem nächsten Morgen zahlen Haushalte am Hofstand und an der Haustür für jedes Erzeugnis der Klasse {FocusBook.Bonus} % mehr. "+
            "Ein Schwerpunkt läuft mindestens eine Jahreszeit. Jede Verbindung ist möglich, keine ist nötig.",546,692,894,Fade,15,20);
    }
}
