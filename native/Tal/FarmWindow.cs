using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool lakePrompt;  // ↳ Legt lakePrompt vom Typ bool an
    void LakePrompt(){  // ↳ Definiert die Aktion LakePrompt
        Modal(379,223,842,451,"ORTSENTWICKLUNG","Dorfsee ergänzen");  // ↳ Ruft Modal auf
        Hint("Dein älterer Spielstand hat keinen See. Die Gemeinde kann auf einer freien Fläche einen öffentlichen Angelplatz eröffnen. Das kostet dich nichts. Bäume, Gebäude und Eigentum bleiben erhalten.",423,362,736,Ink,22,32);  // ↳ Ruft Hint auf
        T("Der See bleibt nach dem Speichern im Dorf.",423,528,736,20,Green,false,true);  // ↳ Zeichnet den Text „Der See bleibt nach dem Speichern im Dorf.“
        Button(419,573,258,58,"Zurück",()=>lakePrompt=false);  // ↳ Bietet „Zurück“ als Aktion an
        Button(699,573,480,58,"Dorfsee dauerhaft anlegen",()=>{  // ↳ Bietet „Dorfsee dauerhaft anlegen“ als Aktion an
            lakePrompt=false;  // ↳ Setzt lakePrompt auf false
            if(!App.Act(V.AddVillageLake(),true))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.AddVillageLake(),true)
            var b=V.By(V.Waters.LaterLake)!;  // ↳ Initialisiert b mit V.By(V.Waters.LaterLake)!
            App.Open("fishery");App.Focus(b);  // ↳ Ruft App.Open mit "fishery" auf
        },true,control:"Dorfsee ergänzen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von LakePrompt
    int farmPage;  // ↳ Legt farmPage vom Typ int an
    const int FacilitiesPerPage=5;  // ↳ Initialisiert FacilitiesPerPage mit 5
    void Visit(Site b){  // ↳ Definiert die Aktion Visit
        App.Open("");  // ↳ Ruft App.Open mit "" auf
        if(View.EgoFace(b))return;  // ↳ In der Ego-Ansicht dreht sich der Blick zum Stall in Sichtweite, statt von außen zu rahmen (BP-100.09).
        bool birds=b.Kind=="coop";  // ↳ Initialisiert birds mit b.Kind=="coop"
        var front=Vector3.Back.Rotated(Vector3.Up,-Mathf.DegToRad(b.Degrees));  // ↳ Initialisiert front mit Vector3.Back.Rotated(Vector3.Up,-Mathf…
        View.Focus(WorldView.Locate(b)+front*(birds?1f:0f),birds?7.2f:12.4f);  // ↳ Ruft View.Focus auf
        View.Pitch=birds?.54f:.52f;  // ↳ Setzt View.Pitch auf je nach birds entweder .54f oder .52f
        View.Yaw=-Mathf.DegToRad(b.Degrees)+.19f;  // ↳ Setzt View.Yaw auf -Mathf.DegToRad(b.Degrees)+.19f
    }  // ↳ Ende von Visit
    internal static string FlockHint(Flock f){  // ↳ Kurzer Zustand des Hühnerstalls, auch für die Zählprobe (BP-105.06).
        if(f.Birds.Count==0)return f.Eggs.Count>0?"Noch Eier im Nest":"Platz für deine ersten Hühner";  // ↳ Liefert je nach f.Eggs.Count>0 entweder "Noch Eier im… oder "Platz für deine…, falls f.Birds.Count==0
        if(f.Drinker is {Shut:true})return "Tränke gesperrt   ·   Zulauf öffnen";  // ↳ Nach der Reinigung trinken die Hühner erst wieder bei offenem Zulauf
        if(f.Feed<f.Need&&f.Water<f.Need)return "Futter und Wasser fehlen";  // ↳ Liefert "Futter und Wasser fehlen", falls f.Feed<f.Need&&f.Water<f.Need
        if(f.Feed<f.Need)return $"Noch {Many(f.Need-f.Feed,"Portion","Portionen")} Futter nötig";  // ↳ Fehlendes Futter, eine Portion in der Einzahl.
        if(f.Water<f.Need)return $"Noch {f.Need-f.Water} l Wasser nötig";  // ↳ Liefert $"Noch {f.Need-f.Water} l Wasser nötig", falls f.Water<f.Need
        if(f.Brood>0)return $"Brut läuft   ·   noch {Many(f.Brood,"Nacht","Nächte")}";  // ↳ Verbleibende Brutnächte, die letzte in der Einzahl.
        if(f.Nest!=null)return f.Clutch==1?"Brutnest   ·   1 Brutei":$"Brutnest   ·   {f.Clutch} Bruteier";  // ↳ Die Glucke brütet im Brutnest
        if(f.Eggs.Count==Flock.NestCapacity)return "Nest voll. Bitte Eier sammeln.";  // ↳ Liefert "Nest voll. Bitte Eier sammeln.", falls f.Eggs.Count==Flock.NestCapacity
        if(f.Litter is {Soaked:true})return "Einstreu unter der Tränke nass";  // ↳ Nasse Einstreu senkt das Wohlbefinden
        if(f.Drinker is {Dirty:true})return "Tränkrinne verschmutzt";  // ↳ Eine verschmutzte Rinne senkt das Wohlbefinden
        return $"Heute versorgt    ·    Wohlbefinden {f.Joy} %";  // ↳ Liefert $"Heute versorgt · Wohlbefinden {f.Joy} %"
    }  // ↳ Ende von FlockHint
    string StoveHint(Workshop w){  // ↳ Definiert StoveHint mit Rückgabetyp string
        if(w.Batches.Count==0)return "Bereit zum Einkochen";  // ↳ Liefert "Bereit zum Einkochen", falls w.Batches.Count==0
        var batch=w.Batches.Select(V.Pot).FirstOrDefault(b=>b!.Left>0);  // ↳ Initialisiert batch mit den ersten Treffer oder den Standardwert aus w.Batches.Select(V.Pot)
        if(batch==null)return "Gläser abholen und verkaufen";  // ↳ Liefert "Gläser abholen und verkaufen", falls batch==null
        return Valley.Content.Goods[batch.K].Name+"   ·   "+Nights(batch.Left);  // ↳ Liefert Valley.Content.Goods[batch.K].Name+" · "…
    }  // ↳ Ende von StoveHint
    static string Nights(int value)=>value==1?"1 Nacht":value+" Nächte";  // ↳ Nights liefert je nach value==1 entweder "1 Nacht" oder value+" Nächte"
    // Statuszeile und Hinweisband lesen beide Zähler in jedem Bild. Schleifen statt LINQ weisen dabei nichts zu.
    internal int MissingCare{get{  // ↳ Hühnerställe und Offenställe ohne Versorgung. Die Weidetierprobe liest den Wert.
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var f in S.Flocks)if(f.Feed<f.Need||f.Water<f.Need)n++;  // ↳ Verarbeitet jedes f aus S.Flocks
        n+=V.FoldsShort;  // ↳ Dazu Offenställe, denen für die Nacht Wasser oder Heu fehlt (BP-052.02).
        return n;  // ↳ Liefert n
    }}  // ↳ Ende von get
    int DueToday{get{  // ↳ Definiert die Eigenschaft DueToday vom Typ int
        int n=0,day=F.Day;  // ↳ Legt n, day vom Typ int an
        foreach(var l in S.Lots)if(l.Until==day)n=checked(n+l.N);  // ↳ Verarbeitet jedes l aus S.Lots
        if(S.Flocks.Count>0){  // ↳ Führt den Zweig aus, wenn S.Flocks.Count>0
            int eggs=Valley.ShelfLife("egg");  // ↳ Initialisiert eggs mit Valley.ShelfLife("egg")
            foreach(var f in S.Flocks)foreach(var e in f.Eggs)if(e.Day+eggs-1==day)n++;  // ↳ Verarbeitet jedes f aus S.Flocks
        }  // ↳ Ende von Bedingung S.Flocks.Count>0
        foreach(var w in S.Workshops)foreach(var e in w.Ready)if(e.Value+Valley.ShelfLife(V.Pot(e.Key)!.K)-1==day)n++;  // ↳ Verarbeitet jedes w aus S.Workshops
        return n;  // ↳ Liefert n
    }}  // ↳ Ende von get

    void FarmWindow(){  // ↳ Definiert die Aktion FarmWindow
        if(lakePrompt){LakePrompt();return;}  // ↳ Führt den Zweig aus, wenn lakePrompt
        Modal(176,100,1248,697,$"Dein Betrieb    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Hofübersicht");  // ↳ Ruft Modal auf
        T("Hoffläche   "+AreaText(FarmArea),570,157,221,20,Green,false,true,true);  // ↳ Ruft T auf
        LinkButton(809,135,191,44,"Hof erweitern",()=>{  // ↳ Ruft LinkButton auf
            App.Open("land");  // ↳ Ruft App.Open mit "land" auf
        },false,control:"Hof erweitern");  // ↳ Ende von anonyme Funktion
        LinkButton(1010,135,155,44,"Hofbuch   J",()=>App.Open("ledger"));  // ↳ Ruft LinkButton auf
        LinkButton(1175,135,153,44,"Handel   M",()=>App.Open("shop"));  // ↳ Ruft LinkButton auf
        var sites=S.Sites.Where(b=>b.Kind is "coop" or "kitchen" or "pond" or "hive" or Pasture.Kind or Smokery.Kind).OrderBy(b=>b.Id).ToList();  // ↳ Ställe, Küchen, Teiche, Bienenstände, Offenställe und Räucherkammern in Bauordnung.
        int last=Math.Max(0,(sites.Count-1)/FacilitiesPerPage);  // ↳ Initialisiert last mit den größeren Wert aus (0,(sites.Count-1)/FacilitiesPerPage)
        farmPage=Math.Clamp(farmPage,0,last);  // ↳ Setzt farmPage auf den begrenzten Wert aus (farmPage,0,last)
        T("Betriebsbereiche",211,244,245,24,Ink,false,true);  // ↳ Zeichnet den Text „Betriebsbereiche“
        if(S.Sites.Find(x=>x.Kind=="lake") is {} lake)  // ↳ Bietet „Am Dorfsee angeln“ als Aktion an, falls S.Sites.Find(x=>x.Kind=="lake") is {}…
            Button(474,222,204,37,"Am Dorfsee angeln",()=>{App.Open("fishery");App.Selected=lake.Id;},size:17,control:"Fischen am See");  // ↳ Bietet „Am Dorfsee angeln“ als Aktion an
        else Button(474,222,204,37,"Dorfsee ergänzen …",()=>lakePrompt=true,size:17,control:"See planen");  // ↳ Führt den Alternativzweig aus
        if(last>0){  // ↳ Führt den Zweig aus, wenn last>0
            Button(711,222,70,37,"‹",()=>farmPage--,  // ↳ Bietet „‹“ als Aktion an
                blocked:(farmPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (farmPage>0)?null:"Du bist am Anfang der…
            T($"{farmPage+1} / {last+1}",791,241,88,17,Green,true);  // ↳ Ruft T auf
            Button(889,222,70,37,"›",()=>farmPage++,  // ↳ Bietet „›“ als Aktion an
                blocked:(farmPage<last)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt (farmPage<last)?null:"Es gibt keine…
        }  // ↳ Ende von Bedingung last>0
        void Plan(string k){App.StartBuilding(k);App.Bays=App.DepthRows=1;}  // ↳ Definiert die lokale Funktion Plan
        if(sites.Count==0){  // ↳ Führt den Zweig aus, wenn sites.Count==0
            void Intro(string key,int y,string text){  // ↳ Definiert die lokale Funktion Intro
                var spec=Spec.All[key];  // ↳ Initialisiert spec mit Spec.All[key]
                Box(208,y,751,148,new("edf0e7"),16);  // ↳ Ruft Box auf
                Icon(key,285,y+74,100);T(spec.Name,360,y+40,330,25,Ink,false,true);  // ↳ Ruft Icon auf
                T($"{Euro.Show(spec.Price)}   ·   {spec.Width} × {spec.Depth} m",711,y+40,214,21,Green,false,true,true);  // ↳ Ruft T auf
                Hint(text,360,y+81,556,Fade,18,24);  // ↳ Ruft Hint auf
            }  // ↳ Ende von Intro
            Intro("coop",276,"Henne ab 26 € zusätzlich. Versorge sie mit Futter und Wasser. Mit einem Hahn kannst du Küken aufziehen.");  // ↳ Ruft Intro auf
            Intro("kitchen",440,"Verarbeite Erdbeeren, Tomaten oder frischen Fisch. Im Glas bleibt die Ware länger verkäuflich.");  // ↳ Ruft Intro auf
            Hint("Du entscheidest, wie groß dein Hof wird. Ein kleiner Gemüsegarten bleibt ohne weitere Gebäude spielbar.",220,629,720,Green,18,25);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung sites.Count==0
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var b in sites.Skip(farmPage*FacilitiesPerPage).Take(FacilitiesPerPage)){  // ↳ Verarbeitet jedes b aus sites.Skip(farmPage*FacilitiesPerPage)…
            int y=270+85*row++;  // ↳ Initialisiert y mit 270+85*row++
            if(b.Kind=="hive"){HiveRow(b,y);continue;}  // ↳ Bienenstände haben ihre eigene Zeile in ApiaryWindow.cs.
            if(b.Kind==Smokery.Kind){SmokeRow(b,y);continue;}  // ↳ Räucherkammern haben ihre eigene Zeile in SmokehouseWindow.cs.
            var f=S.Flocks.Find(f=>f.Id==b.Id);  // ↳ Initialisiert f mit S.Flocks.Find(f=>f.Id==b.Id)
            if(b.Kind==Pasture.Kind){FoldRow(b,y);continue;}  // ↳ Offenställe haben ihre eigene Zeile in PastureWindow.cs.
            var w=V.Stove(b.Id);var pond=V.PoolAt(b.Id);  // ↳ Initialisiert w mit V.Stove(b.Id)
            bool warning=pond?.Quality<50||f!=null&&(f.Feed<f.Need||f.Water<f.Need||f.Eggs.Count==Flock.NestCapacity||  // ↳ Initialisiert warning mit pond?.Quality<50||f!=null&&(f.Feed<f…
                f.Drinker is {Shut:true} or {Dirty:true}||f.Litter is {Soaked:true});  // ↳ Gesperrte oder verschmutzte Tränke und nasse Einstreu färben den Hinweis wie fehlende Versorgung
            Box(208,y,751,76,warning?new("fce8d3"):new("edf0e7"),13);  // ↳ Ruft Box auf
            Icon(b.Kind,248,y+38,53);  // ↳ Ruft Icon auf
            string summary=pond!=null?$"{pond.Total} / {pond.Capacity(b)} Fische":f!=null?Many(f.Birds.Count,"Tier","Tiere")+"  ·  "+Many(f.Eggs.Count,"Ei","Eier"):Many(w!.Batches.Count+w.Cooled,"Glas","Gläser")+$"  ·  {w.Ready.Count} fertig";  // ↳ Teich, Stall oder Küche mit passender Einzahl (BP-105.06); in der Küche zählen Gläser am Herd und auf der Abkühlfläche.
            T(b.Spec.Name+"   /   "+summary,290,y+24,389,19,Ink);  // ↳ Ruft T auf
            T(pond!=null?$"{pond.Adults} groß   ·   Wasserqualität {pond.Quality} %":f!=null?FlockHint(f):StoveHint(w!),290,y+53,389,17,warning?Rust:Green);  // ↳ Ruft T auf
            LinkButton(696,y+16,118,44,"Ansehen",()=>Visit(b),control:"Ansehen "+b.Id);  // ↳ Ruft LinkButton auf
            Button(824,y+16,120,44,"Öffnen",()=>{  // ↳ Bietet „Öffnen“ als Aktion an
                App.Open(pond!=null?"fishery":f==null?"preserves":"flock");App.Selected=b.Id;  // ↳ Ruft App.Open auf
            },false,control:"Betreten "+b.Id);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Schleife über sites.Skip(farmPage*Faciliti…
        Button(208,712,144,50,"Hühnerstall   ·   96,00 €",()=>Plan("coop"),size:16,control:"Hühnerstall planen   ·   96,00 €");  // ↳ Fünf Baupläne teilen sich die Zeile, lange Beschriftungen stehen in zwei Zeilen, der Name der Bedienfläche bleibt.
        Button(359,712,144,50,"Einkochküche   ·   124,00 €",()=>Plan("kitchen"),size:16);  // ↳ Name wie in der Liste darüber, so stehen alle fünf Baupläne gleich in zwei Zeilen (BP-105.06).
        Button(510,712,144,50,"Fischteich   ·   ab 82,50 €",()=>Plan("pond"),size:16,control:"Teich planen");  // ↳ Name und Preis wie bei den übrigen Bauplänen, der Preis gilt ab dem kleinsten Teich.
        Button(661,712,144,50,$"Bienenstand   ·   {Euro.Show(Spec.All["hive"].Price)}",()=>Plan("hive"),size:16,control:"Bienenstand planen");  // ↳ Imkerei (BP-052.01), das Volk kauft man am Stand.
        Button(812,712,147,50,$"Offenstall   ·   {Euro.Show(Spec.All[Pasture.Kind].Price)}",()=>Plan(Pasture.Kind),size:16,control:"Offenstall planen");  // ↳ Weidetiere (BP-052.02), Schafe, Ziegen und Rinder (BP-051.03) kauft man am Stall.
        Box(985,222,406,540,Pine,18);  // ↳ Ruft Box auf
        T("Heute im Blick",1011,265,350,28,Milk,false,true);  // ↳ Zeichnet den Text „Heute im Blick“
        int dry=F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!V.Game.Wet(t));  // ↳ Initialisiert dry mit F.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!V…
        int ripe=F.Tiles.Count(t=>t.Ready);  // ↳ Initialisiert ripe mit F.Tiles.Count(t=>t.Ready)
        int n=0;  // ↳ Initialisiert n mit 0
        void Row(string label,int number,bool warning=false){  // ↳ Definiert die lokale Funktion Row
            int y=317+38*n++;  // ↳ Initialisiert y mit 317+38*n++
            T(label,1012,y,254,17,Sub);T(number.ToString(),1273,y,85,21,warning?Coral:number>0?Ochre:Milk,false,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        Row("Trockene Beete",dry,dry>0);Row("Erntereife Beete",ripe);  // ↳ Ruft Row auf
        Row("Ställe ohne Versorgung",MissingCare,MissingCare>0);  // ↳ Ruft Row auf
        Row("Eier in den Nestern",S.Flocks.Sum(f=>f.Eggs.Count));  // ↳ Ruft Row auf
        Row("Abholbereite Gläser",S.Workshops.Sum(w=>w.Ready.Count));  // ↳ Ruft Row auf
        Row("Heute fällige Waren",DueToday,DueToday>0);  // ↳ Ruft Row auf
        DrawLine(new(1012,536),new(1360,536),Slate,2);  // ↳ Ruft DrawLine auf
        T("HEUTIGER SALDO",1012,568,169,15,Sub);  // ↳ Zeichnet den Text „HEUTIGER SALDO“
        T(Cash(F.Log.Gain-F.Log.Cost),1180,568,181,24,Ochre,false,true,true);  // ↳ Ruft T auf
        T("Wetter morgen",1012,608,112,17,Sub);  // ↳ Zeichnet den Text „Wetter morgen“, schmal genug für den breiten Verweis daneben.
        // Wetter und Talprognose für morgen. Der Verweis öffnet die Wetterstation (BP-103.17).
        LinkButton(1130,590,231,36,$"{Valley.Content.Weather[F.Forecast]}   ·   {V.ForecastTomorrow} °C",()=>App.Open("sky"),false,true,true,16,"Wetterstation",  // ↳ Zeigt die Ansage und führt zur eigenen Messung.
            "Talprognose für morgen. Eine eigene Wetterstation zeigt, wie stark sie am Hof abweicht.");  // ↳ Hinweis am Verweis.
        // Kartenansichten und andere Fenster sind Verweise, Ausruhen bleibt die Handlung der Spalte.
        LinkButton(1012,647,167,42,"Bewässerung",()=>{App.Open("");App.Overlay="water";App.GoHome();},false,true,true,16);  // ↳ Ruft LinkButton auf
        LinkButton(1189,647,172,42,"Reife anzeigen",()=>{App.Open("");App.Overlay="ready";App.GoHome();},false,true,true,16);  // ↳ Ruft LinkButton auf
        int hired=V.Crew.Count(),duty=V.Crew.Count(w=>w.OnDuty);  // ↳ Legt hired, duty vom Typ int an
        LinkButton(1012,701,167,43,hired==0?"Personal":$"Personal   ·   {duty} / {hired}",()=>OpenStaff(),false,true,true,16,"Personal öffnen",  // ↳ Ruft LinkButton auf
            hired==0?"Einstellen, Schichten planen und Hofarbeiten zuteilen.":$"{duty} von {hired} im Dienst. Schichten planen und Hofarbeiten zuteilen.");  // ↳ Übergibt hired==0?"Einstellen, Schichten planen und…
        Button(1189,701,172,43,"Ausruhen",()=>App.Open("day"),true,true,true);  // ↳ Bietet „Ausruhen“ als Aktion an
    }  // ↳ Ende von FarmWindow
}  // ↳ Ende von Hud
