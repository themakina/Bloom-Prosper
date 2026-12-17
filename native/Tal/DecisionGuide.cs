using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    static readonly string[] urgencyNames=["VOR DEM NÄCHSTEN SCHRITT","HEUTE","BEI GELEGENHEIT","ZUM ENTDECKEN"];
    Recommendation[]? counsel;
    int advicePage;
    bool customize;
    string decision="",outcome="",remedy="",pinText="",pinKey="";
    float? lessonDistance,lessonYaw;
    void Paragraph(string text,float x,float y,float width,Color color,int max,int size=17,int step=23){
        string line="";
        foreach(var word in text.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            string next=line==""?word:line+" "+word;
            if(line!=""&&Body.GetStringSize(next,fontSize:size).X>width){
                if(--max==0){T(line+" …",x,y,width,size,color);return;}
                T(line,x,y,width,size,color);y+=step;line=word;
            }else line=next;
        }
        T(line,x,y,width,size,color);
    }
    string ObjectState(Site b){
        if(F.Find(b.Id) is {Crop.Length:>0} t){
            var p=Planting.For(t);
            return $"{Valley.Content.Goods[t.Crop].Name} · {(t.Ready?"erntereif":$"{t.Age} von {t.Definition.Days} Tagen")}. Feuchte {V.Game.Moisture(t)} % · Ziel ab {p.Water} % · bis zum Ziel {Measures.Show(S.Water.Required(t,null,0),Unit.Litre)}. "+
                (t.Weed?"Unkraut senkt die Güte. ":"")+$"Prognose {V.Game.HarvestUnits(t)} Stück, Güte {Valley.Content.Quality[V.Game.Grade(t)]}.";
        }
        if(b.Kind=="pump"&&V.CurrentStation() is {} a)return $"{(a.Auto?"Automatik":"Handbetrieb")} · Radius {a.Radius} m · Vorrat {S.Water.Reserve} l · Filterwechsel {Euro.Show(Valley.ServiceFee)}.";
        if(b.Kind=="shed")return $"{b.Modules*40} Lagerplätze. Am Hof sind insgesamt {V.Capacity-V.Stock} Plätze frei. Prüfe Restzeit und Strombedarf.";
        return b.Spec.Benefit;
    }
    decimal? Investment(){
        if(App.Panel=="build"&&!App.LaneTool)return V.BuildCost(App.Proposed(App.Anchor??App.Hover??new(0,0)),App.Moving);
        if(App.Panel=="shop"&&shopping&&checkout is {Cost:>0})return checkout.Cost;
        if(App.Panel=="hall"&&V.Cart!=null)return V.TillQuote().Cost;
        if(App.Panel=="help"&&waterBook&&waterPage==0)return formula.Price;
        return null;
    }
    string CurrentCosts(string key){
        if(key==ContextTopic()&&Investment() is {} cost)return V.Spending(cost);
        if(Spec.Buildable.Contains(key))return $"Direktbau ab {Euro.Show(Spec.All[key].Price)}. "+Spec.All[key].Benefit;
        return key switch{
            "bank" or "history"=>FinanceContext(),
            "garden" or "harvest" or "weed" or "water" or "feed" or "sow"=>
                $"Grundzeit je Arbeitsgang {Valley.Duration(key=="garden"?"hoe":key)*Valley.ClockRate:0.##} Spielminuten ohne Wege und Werkzeugbonus. "+
                (key=="sow"?SeedContext():key=="feed"?$"Kompost am Hof · {F.Items.GetValueOrDefault("compost")}.":$"Tragkraft {V.LoadLimit} Stück · {V.Capacity-V.Stock} Lagerplätze frei."),
            "probe" or "soil" or "balance" or "mixture"=>TermContext("mixture"),
            "plans" or "routes" or "slips" or "buyers" or "dispatch"=>TermContext("basket"),
            "zones" or "work"=>$"{F.Tiles.Count} Beete, {S.Zones.Count} Zonen und {V.Player.Jobs.Count} eigene Aufträge. Die Planung ist kostenlos.",
            "construction" or "lighting" or "paths"=>$"Kiesweg je Feld {Euro.Show(Spec.All["path"].Price)}, Leuchte {Euro.Show(Spec.All["lamp"].Price)}. Vor dem Bau Zugang und Endpreis prüfen.",
            "inventory" or "night" or "rest"=>TermContext("stock"),
            "supplies" or "checkout"=>TermContext("shopping_walk"),
            "camera"=>$"Zoom · {App.Shortcut("in")} / {App.Shortcut("out")}    Drehen · {App.Shortcut("ccw")} / {App.Shortcut("cw")}    Übersicht · {App.Shortcut("overview")}.",
            "chain"=>ChainCosts(),
            _=>TermContext(key)
        };
    }
    string ChainCosts(){
        var offer=V.WaterOffer(1);
        return "Lesen und Regelwahl kosten nichts und pausieren die Uhr. "+(offer.Room>0?
            $"Eine Wasserlieferung kostet heute {Euro.Show(offer.Rate)} je Liter, höchstens {offer.Room} l.":
            "Eine Wasserlieferung ist erst möglich, wenn der Brunnen nach trockenen Tagen weniger liefert.")+
            (V.DrainOffer(1).Room>0?$" Eine Drainage kostet einmalig {Euro.Show(WetLedger.Fee)} je Beet.":"");
    }
    string Projection(string key){
        if(key==ContextTopic()&&App.Panel is "info" or "context"&&App.Target is {} obj)return ObjectState(obj);
        if(key is "stock" or "cool" or "sale" or "night" or "rest" or "history" or "bank" or "inventory" or "dispatch"){
            var n=V.ForecastNight();
            return $"Prognose für heute Nacht · {n.Saved} Stück durch Kühlung gerettet, {n.Loss} gefährdet. Strom {Euro.Show(n.Cost)}. Nach Strom und nächster Rate blieben {Euro.Show(F.Money-n.Cost-V.RequiredCash)} ohne weitere Buchungen.";
        }
        if(key is "shopping_walk" or "supplies" or "checkout" or "pickup" or "receipt"){
            var q=App.Panel=="shop"&&shopping?haul:V.EstimateHaul(V.PendingPurchase==null?V.TillQuote():null,false);
            if(q!=null&&q.Loads.Length>0)return $"Transportprognose · {q.Loads.Length} Ladungen, {q.Metres:F0} m, etwa {q.Minutes:F1} Spielminuten. Je Weg höchstens {q.Capacity} Stück, {q.Kg} kg und {q.Litres} l. Verfügbar nach Entladung.";
            return TermContext("pickup");
        }
        if(key is "water" or "soil" or "probe" or "balance" or "mixture"){
            var r=App.Panel=="help"&&waterBook&&waterPage==0?formula:new WaterRecipe(1,0,true);
            return $"Mischbeispiel · {r.Input} l aus dem Brunnen, {r.Barrel} l Regenwasser, {r.Brine} l Abwasser, {Euro.Show(r.Price)}. In der Kanne {S.Water.Can} von {S.Water.LitresPerCan} l.";
        }
        if(key is "sow" or "seed_plan" or "book"&&Valley.Content.Crop(App.Crop))return HarvestOutlook(App.Crop);
        if(key is "garden" or "trial" or "harvest" or "feed" or "weed"){
            var found=F.Tiles.FirstOrDefault(t=>t.Crop!=""&&(key!="harvest"||t.Ready));
            if(found!=null&&V.By(found.Id) is {} bed)return $"Beispiel Nr. {found.Id} · "+ObjectState(bed);
            return SeedContext();
        }
        if(key=="chain")return V.Chain(V.LeadingChain).Summary;
        return Explanation.All[key].Risk;
    }
    static string NextFor(string text,string key){
        string s=DiscoverySearch.Normalize(text);
        if(s.Contains("lagerplatz")||s.Contains("platz im lager"))return "inventory";
        if(s.Contains("hofkasse")||s.Contains("geld")||s.Contains("guthaben")||s.Contains("kasse fehlt"))return "bank";
        if(s.Contains("schicht")||s.Contains("mira"))return "staff";
        if(s.Contains("abhol")||s.Contains("bezahlt"))return "pickup";
        if(s.Contains("saat"))return key=="seed_plan"?"supplies":"seed_plan";
        if(s.Contains("liefer")||s.Contains("ladung"))return "routes";
        if(s.Contains("wasser"))return "water";
        if(s.Contains("material")||s.Contains("kompost")||s.Contains("kauf"))return "supplies";
        if(s.Contains("arbeit")||s.Contains("auftrag"))return "work";
        return Explanation.All[key].First;
    }
    void DecisionCard(Opportunity e){
        string note=guideTrail.Count==0?guideNote:"";
        var info=Explanation.All[e.Key];
        var b=e.Key==ContextTopic()&&App.Panel is "context" or "info"?App.Target:null;
        T(b==null?e.Title:b.Spec.Name+"  ·  "+b.Id+"   /   "+V.Owner(b.Owner),184,229,725,29,Ink,false,true);
        void Row(int y,string label,string value){
            T(label,185,y,680,15,Green);
            Paragraph(value,185,y+33,680,Ink,4);
        }
        Row(287,"VORAUSSETZUNG UND BEDIENUNG",e.Reason.TrimEnd('.')+". "+info.Steps);
        Row(427,"KOSTEN, ZEIT UND MITTEL",decision);
        Row(566,"WIRKUNG UND AUSSICHT",outcome);
        Box(901,205,515,506,Pine,18);
        T(e.Planned?"GEPLANT":note!=""?"DEINE AUSWAHL":e.Ready?"MÖGLICHER NÄCHSTER SCHRITT":"VORAUSSETZUNG FEHLT",927,240,462,15,Mint);
        Paragraph(note!=""?note:e.Block!=""?e.Block:e.Detail,927,276,457,Milk,5);
        T("BEACHTE",927,415,453,15,Ochre);
        Paragraph(info.Risk,927,450,457,Milk,5);
        bool seedShop=e.Key is "sow" or "seed_plan"&&Valley.RangeGoods.ContainsKey(App.Crop)&&V.FreeSeed(App.Crop)==0&&F.Tiles.Any(t=>t.Crop=="");
        Button(927,589,461,44,seedShop?"Passende Saat im Fachmarkt   ›":e.Link+"  ›",()=>{
            if(seedShop)ShowProduct(Valley.RangeGoods[App.Crop]);else GoToTopic(e.Key);
        },true,true,true,17,"Entscheidung öffnen");
        Button(927,647,461,43,"Auch möglich  ·  "+articles[remedy].Title,()=>Explain(remedy),false,true,true,16,"Voraussetzung erklären");
        Button(184,745,220,48,"‹  Anleitung",()=>guideTab=0);
        Button(416,745,222,48,"Begriffe dazu",()=>{glossQuery=termKey="";termPage=0;guideTab=2;});
        Button(650,745,220,48,"Zum Hofrat",()=>guideTab=5);
        Button(901,745,515,48,articles[remedy].Link+"  ›",()=>GoToTopic(remedy),size:17,control:"Alternative öffnen");
    }
    void AdviceBoard(GuidanceOptions h){
        T("Hofrat",184,229,319,29,Ink,false,true);
        Button(1052,206,363,44,customize?"‹   Empfehlungen":"Hinweise anpassen",()=>customize=!customize,size:17);
        var library=h.Shelf;
        void Save(ReadingList list){
            Prefs(h with{Level=HelpLevel.Individuell,Library=list});
            counsel=null;advicePage=0;
        }
        if(customize){
            T("Wähle die Bereiche für deinen Hofrat. „Zurücksetzen“ zeigt auch verstandene Hinweise wieder.",184,277,1214,17,Fade);
            int i=0;
            foreach(var group in Enum.GetValues<AdviceGroup>()){
                int y=323+i++*60;
                bool off=library.Silent.Contains(group);
                SwitchButton(184,y,430,45,group+(off?"   ·   Aus":"   ·   An"),()=>{
                    var list=library.Copy();if(!list.Silent.Remove(group))list.Silent.Add(group);Save(list);
                },!off,control:"Hinweise "+group);
                T(group switch{
                    AdviceGroup.Geld=>"Raten und Liquidität nach einer Ausgabe",AdviceGroup.Wasser=>"Salzgehalt und Kosten der Aufbereitung",
                    AdviceGroup.Vorrat=>"Freie Plätze, Verderb und Kühlung",AdviceGroup.Transport=>"Tragkraft, Ladungen und Abholung",
                    AdviceGroup.Pflege=>"Pflanzengesundheit, Gießbedarf und Stall",_=>"Bislang ungeöffnete Funktionen am Hof"
                },655,y+22,739,17,Ink);
            }
            Button(184,732,518,48,"Hofrat zurücksetzen",()=>Save(library with{Silent=[],Understood=[]}));
            Button(715,732,700,48,"Alle Hilfestufen und Kurzinfos",()=>guideTab=3);
            return;
        }
        counsel??=V.Counsel(Investment()).ToArray();
        T(h.Advice?"Nach Dringlichkeit geordnet. Du entscheidest selbst.":"Automatische Hinweise aus. Hier kannst du jederzeit nachlesen.",184,272,1220,17,Fade);
        if(counsel.Length==0){
            T("Keine offenen Hinweise in den gewählten Bereichen.",185,398,1176,22,Ink);
            Button(184,479,440,48,"Wissen durchsuchen",()=>guideTab=4,true);return;
        }
        var a=counsel[advicePage];
        Box(184,313,720,399,Pine,16);
        T(urgencyNames[a.Urgency]+"     /     "+a.Group,210,351,662,16,Ochre);
        T(a.Title,210,400,666,26,Milk,false,true);
        Paragraph(a.Cause,210,453,661,Milk,4,18,23);
        T("MÖGLICHE FOLGE",210,555,663,15,Mint);
        Paragraph(a.Effect,210,596,661,Milk,4,18,23);
        T("DAS KANNST DU TUN",946,341,454,16,Green);
        Paragraph(a.Action,946,383,462,Ink,5,18,23);
        Button(945,507,470,44,articles[a.Topic].Link+"   ›",()=>{
            if(a is {Topic:"nature",Site:>0}&&V.By(a.Site) is {} plant){
                CloseGuide();OpenNature(plant);climateTab=1;
            }else GoToTopic(a.Topic);
        },true,control:"Rat ausführen");
        Button(945,561,470,44,"Erklären   ·   "+articles[a.Topic].Title,()=>Explain(a.Topic),size:16,control:"Rat erklären");
        Button(945,615,470,44,"Alternative   ·   "+articles[a.Alternative].Title,()=>Explain(a.Alternative),size:16);
        if(a.Site>0)Button(945,669,470,44,"Zum Ort   ·   "+a.Site,()=>{CloseGuide();App.Inspect(a.Site,true);});
        PageButton(184,744,218,49,"‹   Zurück",()=>advicePage--,enabled:advicePage>0,advice:advicePage==0?"Das ist der erste Hinweis.":"Vorheriger Hinweis.");
        T($"{advicePage+1} / {counsel.Length}",411,766,259,18,Ink,true);
        PageButton(684,744,220,49,"Weiter   ›",()=>advicePage++,enabled:advicePage+1<counsel.Length,advice:advicePage+1==counsel.Length?"Keine weiteren Hinweise.":"Nächster Hinweis.");
        Button(945,744,470,49,"Verstanden   ·   Thema ausblenden",()=>{
            var list=library.Copy();list.Understood.Add(a.Topic);Save(list);
        },size:17,control:"Hinweis verstanden");
    }
}
