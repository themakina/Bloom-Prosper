using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    bool journey,noticeSettings;
    Bulletin? reading;
    Opportunity[] choices=[];
    string journeyKey="",journeyQuery="";
    int journeyFilter,journeyGroup,journeyPage;
    const int JourneyRows=6;
    static readonly string[] groupNames=["Alle Bereiche","Garten","Handel","Hofausbau","Betrieb"];
    static readonly string[] noticeNames=["Hof und Aufträge","Fehlermeldungen","Entdeckungen","Erntereife","Versorgung","Handel und Fristen","Auszeichnungen und Chronik"];

    void ResetJourney(){journey=noticeSettings=false;reading=null;choices=[];}
    void OpenJourney(string key="",bool settings=false){
        App.Open("help");journey=true;noticeSettings=settings;reading=null;
        journeyGroup=journeyFilter=0;journeyQuery="";
        choices=V.Possibilities().ToArray();
        journeyKey=key;
        if(key==""){
            var advisor=V.FarmAdvice();
            journeyKey=advisor.Menu switch{
                "finance"=>"bank","garden"=>"garden","supply"=>"stock",
                _ when advisor.Site!=0=>choices.FirstOrDefault(e=>e.Ready&&e.Site==advisor.Site)?.Key??"garden",_=>"garden"
            };
        }
        journeyPage=Math.Max(0,Array.FindIndex(choices,e=>e.Key==journeyKey))/JourneyRows;
    }
    void OpenNote(Bulletin note){OpenJourney(note.Path);reading=note;}
    bool Unread(string key)=>App.News.Any(n=>n.Path==key&&!n.Read&&n.Kind==BulletinKind.Discovery);
    void ReadDiscovery(string key){
        foreach(var n in App.News.Where(n=>n.Path==key&&!n.Read&&n.Kind==BulletinKind.Discovery).ToArray())
            App.UpdateGuidance(()=>V.Acknowledge(n));
    }
    void Launch(string key){
        // Re-evaluate the target after potentially stale notifications or purchases.
        if(V.Possibilities().FirstOrDefault(e=>e.Key==key) is not {} choice){OpenJourney();return;}
        ReadDiscovery(key);
        if(choice.Ready)App.UpdateGuidance(()=>V.Remember("topic/"+key,launch:true));
        Site? site=V.By(choice.Site);
        if(site!=null)App.Focus(site);
        switch(choice.Go){
            case Destination.Chain:OpenChain();break;
            case Destination.ShowNight:OpenReview(2);break;
            case Destination.ShowHistory:OpenReview(1);break;
            case Destination.ShowChronicle:OpenChronicle();break;
            case Destination.ShowEnterprise:OpenEnterprise();break;
            case Destination.ShowInventory:App.Open("supply");break;
            case Destination.ShowPlans:OpenFreight(6);break;
            case Destination.ShowBuyers:OpenFreight(4);break;
            case Destination.ShowDispatch:OpenFreight(7);break;
            case Destination.ShowSlips:OpenFreight(3);break;
            case Destination.ShowZones:App.Open("zones");break;
            case Destination.ShowProbe:OpenWater(1);break;
            case Destination.ShowSoil:OpenWater(2);break;
            case Destination.ShowBalance:OpenWater(3);break;
            case Destination.ShowSearch:App.Open("find");break;
            case Destination.ShowPaper:App.Open("paper");break;
            case Destination.ShowGraphics:App.Open("graphics");break;
            case Destination.ShowPots:OpenStore();break;
            case Destination.Till:case Destination.Dock:
                BeginVisit();App.Open("hall");SelectHall(choice.Go==Destination.Till?2:3);break;
            case Destination.BuildList:App.SwitchTool("build");break;
            case Destination.Compost:App.SwitchTool("feed");break;
            case Destination.Weed:App.SwitchTool("weed");break;
            case Destination.Camera:App.Open("camera");break;
            case Destination.Overview:App.Open("help");journey=waterBook=false;break;
            case Destination.Land:App.Open("land");break;
            case Destination.Ground:App.Open("terrain");break;
            case Destination.Settings:App.Open("desk");break;
            case Destination.Mail:App.Open("inbox");break;
            case Destination.Save:App.Open("profiles");break;
            case Destination.Bed:App.SwitchTool("hoe");break;
            case Destination.SeedPlan:
                App.SwitchTool("sow");planningSeed=true;desiredBeds=1;break;
            case Destination.ShoppingTour:ProjectTour(0,false);break;
            case Destination.Receipt:BeginVisit();App.Open("hall");SelectHall(3);break;
            case Destination.Seeds:
                if(V.FreeSeed(App.Crop)<=0)App.Crop=Main.CropsList.First(id=>Valley.Content.Crop(id)&&V.FreeSeed(id)>0);
                App.SwitchTool("sow");break;
            case Destination.Water:App.SwitchTool("water");break;
            case Destination.Harvest:App.SwitchTool("harvest");break;
            case Destination.Sleep:App.Open("day");break;
            case Destination.Goods:OpenFreight(2);break;
            case Destination.Quality:OpenFreight(8);break;
            case Destination.Shipment:OpenFreight();break;
            case Destination.Recycling:OpenFreight(5);break;
            case Destination.Cold:OpenFreight(1,choice.Site);break;
            case Destination.Hall:App.Open("hall");BeginVisit();SelectHall(0);break;
            case Destination.Store:OpenStore();break;
            case Destination.Market:App.Open("shop");break;
            case Destination.Study:OpenStudies();break;
            case Destination.WaterBook:OpenWater();break;
            case Destination.Morning:OpenMorning();break;
            case Destination.Nature:OpenNature();break;
            case Destination.ShowSeedBank:OpenSeedBank(bed:choice.Site);break;
            case Destination.Jobs:App.Open("jobs");break;
            case Destination.Station:App.Open("station");break;
            case Destination.Farm:App.Open("farm");break;
            case Destination.Staff:OpenStaff();break;
            case Destination.Finance:OpenFinance();break;
            case Destination.Village:App.Open("village");break;
            case Destination.Build:
                App.SwitchTool("build");App.Plan=choice.Plan;App.Bays=App.PathWidth=App.DepthRows=1;
                App.Pavers=false;App.Sapling=null;App.RefreshSite();break;
            case Destination.Map:App.Open("");App.Overlay=key=="water"?"water":"ready";break;
            case Destination.Inspect:App.Inspect(choice.Site,true);break;
            case Destination.Library:OpenPlant(Flora.Profiles["pea"].Ref);break;
            case Destination.Atlas:OpenCatalog(Db.Cards.Values.First(e=>e.Machine!=null).Id);break;
            case Destination.Kitchen:case Destination.Flock:case Destination.Fish:
                if(site==null){OpenJourney(key);return;}
                App.Selected=site.Id;
                App.Open(choice.Go==Destination.Kitchen?"preserves":choice.Go==Destination.Fish?"fishery":"flock");break;
        }
    }
    void JourneyWindow(){
        Modal(139,65,1322,745,$"Hofrat    /    Tag {F.Day}    /    {Euro.Show(F.Money)}",
            reading!=null?"Meldung":noticeSettings?"Hinweise anpassen":"Möglichkeiten am Hof");
        if(reading is {} note){
            T($"Tag {note.Day}   ·   {note.Minutes/60:00}:{note.Minutes%60:00}   ·   {noticeNames[(int)note.Kind]}   ·   {note.Count}×",208,229,1140,20,Green);
            Hint(note.Text,208,295,1100,Ink,22,32);
            Button(208,674,288,54,"Zurück zur Post",()=>App.Open("inbox"));
            if(note.Site>0&&V.By(note.Site)!=null)Button(518,674,266,54,"Zum Ort",()=>App.Inspect(note.Site,true));
            if(note.Kind==BulletinKind.Honour)Button(810,674,300,54,"Zur Hofchronik",()=>OpenChronicle(note),true);
            else if(note.Path!="")Button(810,674,300,54,"Möglichkeit ansehen",()=>OpenJourney(note.Path),true);
            return;
        }
        Button(946,103,198,45,"Post   ·   "+App.News.Count(n=>!n.Read)+" neu",()=>App.Open("inbox"));
        Button(1158,103,201,45,noticeSettings?"Zur Übersicht":"Hinweise anpassen",()=>noticeSettings=!noticeSettings,size:17);
        if(noticeSettings){
            T("Was soll in die Hofpost?",206,221,998,25,Ink,false,true);
            Hint("Deine Auswahl gilt für diesen Spielstand. Die direkte Rückmeldung am Werkzeug bleibt aktiv. Bisherige Einträge bleiben erhalten.",206,269,1090,Fade,18,24);
            foreach(var kind in Enum.GetValues<BulletinKind>()){
                int pos=(int)kind;
                Toggle("post."+kind,208+pos%2*554,358+pos/2*80,508,noticeNames[pos],V.BulletinEnabled(kind),
                    on=>App.UpdateGuidance(()=>V.SetBulletins(kind,on)),"Nur künftige Einträge dieser Kategorie.");
            }
            Toggle("post.chime",762,598,508,"Hinweiston",S.Guide?.Chime!=false,
                on=>App.UpdateGuidance(()=>V.SetChime(on)),"Nur bei aktivem Ton und ohne Ruhemodus.");
            Button(928,660,390,54,"Zurück zur Hofpost",()=>App.Open("inbox"),true);
            return;
        }
        SearchField("journey.find",178,192,456,journeyQuery,s=>{journeyQuery=s;journeyPage=0;},"Funktion, Gebäude, Voraussetzung");
        Choice("journey.area",651,193,338,groupNames,journeyGroup,n=>{journeyGroup=n;journeyPage=0;},"Nach Tätigkeit eingrenzen.");
        Choice("journey.filter",1005,193,411,["Alle Möglichkeiten","Jetzt verfügbar","Voraussetzung fehlt","Neu entdeckt","Geplant","Noch nicht nachgelesen","Gemerkt","Zuletzt gelesen","Unbekannt","Entdeckt","Schon geöffnet","Verfügbar und neu"],journeyFilter,
            n=>{journeyFilter=n;journeyPage=0;},"Bekannte Möglichkeiten können zeitweise gesperrt sein.");
        var tokens=DiscoverySearch.Prepare(journeyQuery);
        bool Included(Opportunity e){
            if(journeyGroup!=0&&journeyGroup!=(int)e.Area+1)return false;
            if(tokens.Length>0&&DiscoverySearch.Rank(DiscoverySearch.Normalize(e.Title),
                DiscoverySearch.Normalize(e.Title+" "+e.Reason+" "+e.Detail+" "+e.Block+" "+Explanation.All[e.Key].Index+" "+Glossary.Keywords(e.Key)),tokens)<0)return false;
            return journeyFilter switch{1=>e.Ready,2=>!e.Ready&&!e.Planned,3=>Unread(e.Key),4=>e.Planned,5=>!V.HelpState.Read.Contains(e.Key),6=>V.HelpState.Stars.Contains(e.Key),7=>V.HelpState.Read.Contains(e.Key),8=>V.Discovery(e)=="Unbekannt",9=>S.Guide?.Learned.Contains(e.Key)==true,10=>V.HelpState.Library?.Opened.Contains(e.Key)==true,11=>V.Discovery(e)=="Neu für dich",_=>true};
        }
        var rows=choices.Where(Included).ToArray();
        if(journeyFilter==7)Array.Sort(rows,(x,y)=>V.HelpState.Read.IndexOf(x.Key).CompareTo(V.HelpState.Read.IndexOf(y.Key)));
        journeyPage=Math.Min(journeyPage,Math.Max(0,(rows.Length-1)/JourneyRows));
        var page=rows.Skip(journeyPage*JourneyRows).Take(JourneyRows).ToList();
        if(page.Count==0){
            T("Keine passenden Einträge",205,336,920,28,Ink,false,true);
            Hint("Wähle einen anderen Bereich oder entferne einen Filter. Neu entdeckte Fähigkeiten bleiben auch nach dem Lesen in der Übersicht.",205,400,820,Fade,19);
            Button(205,544,340,50,"Alle Möglichkeiten zeigen",()=>OpenJourney(),true);return;
        }
        var chosen=page.Find(e=>e.Key==journeyKey)??page[0];
        journeyKey=chosen.Key;
        int y=256;
        foreach(var e in page){
            bool active=e==chosen;
            var bounds=new Rect2(178,y,518,67);
            Box(178,y,518,67,active?Pine:Hot(bounds)?Mint:new("e5eee7"),12);
            T(e.Title,195,y+22,377,19,active?Milk:Ink,false,true);
            string state=e.Planned?"Geplant":e.Ready?"Verfügbar":"Voraussetzung fehlt";
            T(groupNames[1+(int)e.Area]+"  /  "+state+(e.Planned?"":"  ·  "+V.Discovery(e)),195,y+47,376,15,active?Sub:Green);
            if(Unread(e.Key))T("NEU",571,y+32,77,16,active?Ochre:Green,true);
            T("›",645,y+32,39,23,active?Milk:Green,true);
            hits.Add((bounds,()=>journeyKey=e.Key,"Möglichkeit "+e.Key));
            y+=74;
        }
        Button(178,718,141,45,"Zurück",()=>journeyPage--,
            blocked:(journeyPage>0)?null:"Du bist am Anfang der Liste.",control:"Hof zurück");
        T($"{journeyPage+1} / {(rows.Length+JourneyRows-1)/JourneyRows}    ·    {rows.Length} Treffer",321,740,228,17,Ink,true);
        Button(554,718,142,45,"Weiter",()=>journeyPage++,
            blocked:((journeyPage+1)*JourneyRows<rows.Length)?null:"Es gibt keine weiteren Einträge.",control:"Hof weiter");
        Box(724,256,692,507,Pine,18);
        string status=chosen.Planned?"Geplant":chosen.Ready?"Jetzt verfügbar":S.Guide?.Learned.Contains(chosen.Key)==true?"Bekannt · derzeit gesperrt":"Noch nicht verfügbar";
        T(status.ToUpperInvariant(),756,291,612,16,chosen.Ready?Mint:Ochre);
        Button(1192,273,190,38,"So geht’s   ›",()=>Explain(chosen.Key),false,true,true,17,"Anleitung öffnen");
        T(chosen.Title,756,337,612,29,Milk,false,true);
        T(chosen.Reason,756,381,612,18,Sub);
        Hint(chosen.Detail,756,434,619,Milk,19,26);
        if(chosen.Block!="")Hint(chosen.Block,756,548,615,Ochre,18,24);
        else Hint("Öffnen zeigt dir das Werkzeug oder die passende Ansicht. Du entscheidest dort über den nächsten Schritt.",756,548,615,Sub,17,23);
        Button(756,647,412,56,chosen.Link,()=>Launch(chosen.Key),true,true,true,19,"Ziel "+chosen.Key);
        Button(1181,647,202,56,"Hofrat",()=>App.Open("paper"),false,true,true,18);
        if(chosen.Discover&&S.Guide?.Learned.Contains(chosen.Key)==true)
            T("Schon entdeckt · deine aktuelle Ausstattung entscheidet.",756,734,620,15,Sub);
    }
}
