using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    bool lakePrompt;
    void LakePrompt(){
        Modal(379,223,842,451,"ORTSENTWICKLUNG","Dorfsee ergänzen");
        Hint("Dein älterer Spielstand hat keinen See. Die Gemeinde kann auf einer freien Fläche einen öffentlichen Angelplatz eröffnen. Das kostet dich nichts. Bäume, Gebäude und Eigentum bleiben erhalten.",423,362,736,Ink,22,32);
        T("Der See bleibt nach dem Speichern im Dorf.",423,528,736,20,Green,false,true);
        Button(419,573,258,58,"Zurück",()=>lakePrompt=false);
        Button(699,573,480,58,"Dorfsee dauerhaft anlegen",()=>{
            lakePrompt=false;
            if(!App.Act(V.AddVillageLake(),true))return;
            var b=V.By(V.Waters.LaterLake)!;
            App.Open("fishery");App.Focus(b);
        },true,control:"Dorfsee ergänzen");
    }
    int farmPage;
    const int FacilitiesPerPage=5;
    void Visit(Site b){
        App.Open("");
        bool birds=b.Kind=="coop";
        var front=Vector3.Back.Rotated(Vector3.Up,-Mathf.DegToRad(b.Degrees));
        View.Focus(WorldView.Locate(b)+front*(birds?1f:0f),birds?7.2f:12.4f);
        View.Pitch=birds?.54f:.52f;
        View.Yaw=-Mathf.DegToRad(b.Degrees)+.19f;
    }
    static string FlockHint(Flock f){
        if(f.Birds.Count==0)return f.Eggs.Count>0?"Noch Eier im Nest":"Platz für deine ersten Hühner";
        if(f.Feed<f.Need&&f.Water<f.Need)return "Futter und Wasser fehlen";
        if(f.Feed<f.Need)return $"Noch {f.Need-f.Feed} Portionen Futter nötig";
        if(f.Water<f.Need)return $"Noch {f.Need-f.Water} l Wasser nötig";
        if(f.Brood>0)return $"Brut läuft   ·   noch {f.Brood} Nächte";
        if(f.Eggs.Count==Flock.NestCapacity)return "Nest voll. Bitte Eier sammeln.";
        return $"Heute versorgt    ·    Wohlbefinden {f.Joy} %";
    }
    string StoveHint(Workshop w){
        if(w.Batches.Count==0)return "Bereit zum Einkochen";
        var batch=w.Batches.Select(V.Pot).FirstOrDefault(b=>b!.Left>0);
        if(batch==null)return "Gläser abholen und verkaufen";
        return Valley.Content.Goods[batch.K].Name+"   ·   "+Nights(batch.Left);
    }
    static string Nights(int value)=>value==1?"1 Nacht":value+" Nächte";
    // Statuszeile und Hinweisband lesen beide Zähler in jedem Bild. Schleifen statt LINQ weisen dabei nichts zu.
    int MissingCare{get{
        int n=0;
        foreach(var f in S.Flocks)if(f.Feed<f.Need||f.Water<f.Need)n++;
        return n;
    }}
    int DueToday{get{
        int n=0,day=F.Day;
        foreach(var l in S.Lots)if(l.Until==day)n=checked(n+l.N);
        if(S.Flocks.Count>0){
            int eggs=Valley.ShelfLife("egg");
            foreach(var f in S.Flocks)foreach(var e in f.Eggs)if(e.Day+eggs-1==day)n++;
        }
        foreach(var w in S.Workshops)foreach(var e in w.Ready)if(e.Value+Valley.ShelfLife(V.Pot(e.Key)!.K)-1==day)n++;
        return n;
    }}

    void FarmWindow(){
        if(lakePrompt){LakePrompt();return;}
        Modal(176,100,1248,697,$"Dein Betrieb    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Hofübersicht");
        T("Hoffläche   "+AreaText(FarmArea),570,157,221,20,Green,false,true,true);
        LinkButton(809,135,191,44,"Hof erweitern",()=>{
            App.Open("land");
        },false,control:"Hof erweitern");
        LinkButton(1010,135,155,44,"Hofbuch   J",()=>App.Open("ledger"));
        LinkButton(1175,135,153,44,"Handel   M",()=>App.Open("shop"));
        var sites=S.Sites.Where(b=>b.Kind is "coop" or "kitchen" or "pond").OrderBy(b=>b.Id).ToList();
        int last=Math.Max(0,(sites.Count-1)/FacilitiesPerPage);
        farmPage=Math.Clamp(farmPage,0,last);
        T("Betriebsbereiche",211,244,245,24,Ink,false,true);
        if(S.Sites.Find(x=>x.Kind=="lake") is {} lake)
            Button(474,222,204,37,"Am Dorfsee angeln",()=>{App.Open("fishery");App.Selected=lake.Id;},size:17,control:"Fischen am See");
        else Button(474,222,204,37,"Dorfsee ergänzen …",()=>lakePrompt=true,size:17,control:"See planen");
        if(last>0){
            Button(711,222,70,37,"‹",()=>farmPage--,
                blocked:(farmPage>0)?null:"Du bist am Anfang der Liste.");
            T($"{farmPage+1} / {last+1}",791,241,88,17,Green,true);
            Button(889,222,70,37,"›",()=>farmPage++,
                blocked:(farmPage<last)?null:"Es gibt keine weiteren Einträge.");
        }
        void Plan(string k){App.SwitchTool("build");App.Plan=k;App.Bays=App.DepthRows=1;}
        if(sites.Count==0){
            void Intro(string key,int y,string text){
                var spec=Spec.All[key];
                Box(208,y,751,148,new("edf0e7"),16);
                Icon(key,285,y+74,100);T(spec.Name,360,y+40,330,25,Ink,false,true);
                T($"{Euro.Show(spec.Price)}   ·   {spec.Width} × {spec.Depth} m",711,y+40,214,21,Green,false,true,true);
                Hint(text,360,y+81,556,Fade,18,24);
            }
            Intro("coop",276,"Henne ab 26 € zusätzlich. Versorge sie mit Futter und Wasser. Mit einem Hahn kannst du Küken aufziehen.");
            Intro("kitchen",440,"Verarbeite Erdbeeren, Tomaten oder frischen Fisch. Im Glas bleibt die Ware länger verkäuflich.");
            Hint("Du entscheidest, wie groß dein Hof wird. Ein kleiner Gemüsegarten bleibt ohne weitere Gebäude spielbar.",220,629,720,Green,18,25);
        }
        int row=0;
        foreach(var b in sites.Skip(farmPage*FacilitiesPerPage).Take(FacilitiesPerPage)){
            int y=270+85*row++;
            var f=S.Flocks.Find(f=>f.Id==b.Id);
            var w=V.Stove(b.Id);var pond=V.PoolAt(b.Id);
            bool warning=pond?.Quality<50||f!=null&&(f.Feed<f.Need||f.Water<f.Need||f.Eggs.Count==Flock.NestCapacity);
            Box(208,y,751,76,warning?new("fce8d3"):new("edf0e7"),13);
            Icon(b.Kind,248,y+38,53);
            string summary=pond!=null?$"{pond.Total} / {pond.Capacity(b)} Fische":f!=null?$"{f.Birds.Count} Tiere  ·  {f.Eggs.Count} Eier":$"{w!.Batches.Count} Gläser  ·  {w.Ready.Count} fertig";
            T(b.Spec.Name+"   /   "+summary,290,y+24,389,19,Ink);
            T(pond!=null?$"{pond.Adults} groß   ·   Wasserqualität {pond.Quality} %":f!=null?FlockHint(f):StoveHint(w!),290,y+53,389,17,warning?Rust:Green);
            LinkButton(696,y+16,118,44,"Ansehen",()=>Visit(b),control:"Ansehen "+b.Id);
            Button(824,y+16,120,44,"Öffnen",()=>{
                App.Open(pond!=null?"fishery":f==null?"preserves":"flock");App.Selected=b.Id;
            },false,control:"Betreten "+b.Id);
        }
        Button(208,712,256,50,"Hühnerstall   ·   96,00 €",()=>Plan("coop"),control:"Hühnerstall planen   ·   96,00 €");
        Button(474,712,230,50,"Küche   ·   124,00 €",()=>Plan("kitchen"));
        Button(714,712,245,50,"Teich ab 82,50 €",()=>Plan("pond"),control:"Teich planen");
        Box(985,222,406,540,Pine,18);
        T("Heute im Blick",1011,265,350,28,Milk,false,true);
        int dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!V.Game.Wet(t));
        int ripe=F.Tiles.Count(t=>t.Ready);
        int n=0;
        void Row(string label,int number,bool warning=false){
            int y=317+38*n++;
            T(label,1012,y,254,17,Sub);T(number.ToString(),1273,y,85,21,warning?Coral:number>0?Ochre:Milk,false,true,true);
        }
        Row("Trockene Beete",dry,dry>0);Row("Erntereife Beete",ripe);
        Row("Ställe ohne Versorgung",MissingCare,MissingCare>0);
        Row("Eier in den Nestern",S.Flocks.Sum(f=>f.Eggs.Count));
        Row("Abholbereite Gläser",S.Workshops.Sum(w=>w.Ready.Count));
        Row("Heute fällige Waren",DueToday,DueToday>0);
        DrawLine(new(1012,536),new(1360,536),Slate,2);
        T("HEUTIGER SALDO",1012,568,169,15,Sub);
        T(Cash(F.Log.Gain-F.Log.Cost),1180,568,181,24,Ochre,false,true,true);
        T("Wetter morgen",1012,608,189,17,Sub);
        T(Valley.Content.Weather[F.Forecast],1204,608,157,20,Milk,false,true,true);
        // Kartenansichten und andere Fenster sind Verweise, Ausruhen bleibt die Handlung der Spalte.
        LinkButton(1012,647,167,42,"Bewässerung",()=>{App.Open("");App.Overlay="water";App.GoHome();},false,true,true,16);
        LinkButton(1189,647,172,42,"Reife anzeigen",()=>{App.Open("");App.Overlay="ready";App.GoHome();},false,true,true,16);
        int hired=V.Crew.Count(),duty=V.Crew.Count(w=>w.OnDuty);
        LinkButton(1012,701,167,43,hired==0?"Personal":$"Personal   ·   {duty} / {hired}",()=>OpenStaff(),false,true,true,16,"Personal öffnen",
            hired==0?"Einstellen, Schichten planen und Hofarbeiten zuteilen.":$"{duty} von {hired} im Dienst. Schichten planen und Hofarbeiten zuteilen.");
        Button(1189,701,172,43,"Ausruhen",()=>App.Open("day"),true,true,true);
    }
}
