using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Gemeinsame Ergebnisse und Geldanzeige.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Fenster der Räucherkammer (BP-047.13). Links die Fischarten mit dem frischen Fang im Haus und dem Räucherfisch im
// Lager, rechts der gewählte Gang mit Güte, Menge, Spänen, Frist, Marktwert und Weg. Der Gang wird wie am Ufer vorgemerkt
// und erst an der Kammer bezahlt. Ohne passenden Fisch führen Wege zum Dorfsee und ins Umland.
// BP-047.14 · Neun Fischarten passen als einzeilige Liste untereinander. Ohne Fang nennt die Tafel die Beißzeit der Art.
public partial class Hud  // ↳ Teil der Oberfläche.
{  // ↳ Beginn von Hud
    string smokeFish="carp";  // ↳ Gewählte Fischart im Fenster der Räucherkammer.
    int smokeGrade=-1,smokeUnits;  // ↳ Gewählte Güte und Menge. −1 und 0 übernehmen den Vorschlag des Kerns.
    int smokeWalkSite;double smokeWalk;  // ↳ Weg zur zuletzt gezeigten Kammer in Spielminuten, einmal je Kammer gerechnet.
    // Beim Öffnen steht die erste Fischart mit Fang im Haus vorn, sonst der Karpfen.
    internal void ResetSmoke(){  // ↳ Aufruf aus App.Open wie ResetFishing.
        smokeFish=V==null?"carp":Smokery.Goods.FirstOrDefault(g=>V.SmokeChoice(g.Fish).Units>0)?.Fish??"carp";  // ↳ Die erste räucherbare Art.
        smokeGrade=-1;smokeUnits=0;smokeWalkSite=0;  // ↳ Vorschlag des Kerns und neuer Weg.
    }  // ↳ Ende von ResetSmoke

    // Zeichen für Räucherkammer und Räucherfische. Die Fische haben den Umriss aus FishIcon, goldbraun geräuchert und mit
    // dem Faden, an dem sie in der Kammer hingen. Barsch mit Streifen, Forelle mit Tupfen, seit BP-047.14 Saibling mit
    // hellen Tupfen, Äsche mit Rückenfahne, Hecht mit Schnauze, Zander mit feinen Binden und Wels mit Barteln.
    void SmokeIcon(string key,float x,float y,float size){  // ↳ Aufruf aus Icon.
        float s=size/100;  // ↳ Alle Maße beziehen sich auf ein Feld von 100 Punkten.
        Vector2 At(float u,float v)=>new(x+s*u,y+s*v);  // ↳ Punkt relativ zur Mitte.
        void Part(float a,float b,float w,float h,string html,int corners=4)=>  // ↳ Ein abgerundetes Rechteck relativ zur Mitte.
            Box(x+a*s,y+b*s,w*s,h*s,new Color(html),Math.Max(1,(int)(s*corners)));  // ↳ Gleiche Zeichenweise wie Bienenstand und Glas.
        if(key==Smokery.Kind){  // ↳ Das Räucherhaus.
            Part(-34,-6,68,52,"9a5a40");  // ↳ Ziegelwand.
            for(int i=0;i<4;i++)DrawLine(At(-34,5+i*11),At(34,5+i*11),new Color("7a4230"),Math.Max(1,1.6f*s));  // ↳ Mörtelfugen.
            DrawColoredPolygon([At(-45,-3),At(0,-37),At(45,-3)],new Color("8c4a32"));  // ↳ Satteldach.
            DrawLine(At(-45,-3),At(45,-3),new Color("5e3324"),Math.Max(1,3*s));  // ↳ Traufkante.
            Part(-11,14,22,32,"6b5140",3);Part(-8,17,16,26,"7d604c",2);  // ↳ Bohlentür.
            Part(13,-45,13,17,"9a5a40",2);Part(10,-49,19,5,"2b2621",2);  // ↳ Abzug mit Haube.
            foreach(float dx in new[]{0f,9f}){  // ↳ Zwei Rauchfahnen.
                var curl=new Vector2[7];  // ↳ Geschwungene Linie nach oben.
                for(int i=0;i<7;i++)curl[i]=At(17+dx+6*Mathf.Sin(i*1.1f+dx),-52-i*6);  // ↳ Pendelt beim Aufsteigen.
                DrawPolyline(curl,new Color("c9c3b8b3"),Math.Max(1,3*s),true);  // ↳ Halbdurchsichtiger Rauch.
            }  // ↳ Ende der Rauchfahnen.
            return;  // ↳ Keine weiteren Teile.
        }  // ↳ Ende des Räucherhauses.
        var fish=Smokery.Find(key);  // ↳ Räucherware und ihr Fisch.
        Color back=new(key=="raeucherschleie"?"5f3a1c":"7a4a22"),belly=new("d29a48"),fin=new("5c3417");  // ↳ Goldbraun, die Schleie etwas dunkler.
        DrawLine(At(-43,-2),At(-43,-34),new Color("efe3c4"),Math.Max(1,2*s));DrawCircle(At(-43,-36),3*s,new Color("efe3c4"));  // ↳ Hängefaden mit Schlaufe.
        DrawColoredPolygon([At(-22,0),At(-46,-22),At(-41,0),At(-46,21)],fin);  // ↳ Schwanzflosse.
        if(fish?.Fish=="aesche")DrawColoredPolygon([At(-26,-12),At(-22,-38),At(-4,-42),At(12,-33),At(17,-15)],back);  // ↳ Große Rückenfahne der Äsche.
        else DrawColoredPolygon([At(-25,-13),At(3,-30),At(17,-15)],back);  // ↳ Rückenflosse.
        DrawColoredPolygon([At(-33,0),At(-15,-16),At(12,-21),At(34,-14),At(46,-1),At(37,6),At(17,16),At(-11,14)],back);  // ↳ Körper.
        DrawColoredPolygon([At(-30,0),At(-9,-7),At(24,-9),At(45,-1),At(30,13),At(9,18),At(-13,13)],belly);  // ↳ Goldener Bauch.
        DrawColoredPolygon([At(-15,20),At(-7,1),At(10,4)],fin);  // ↳ Bauchflosse.
        if(fish?.Fish=="barsch")for(int i=0;i<3;i++)DrawLine(At(-12+i*12,-16),At(-9+i*12,6),new Color("4a2a12"),Math.Max(1,3*s));  // ↳ Querstreifen des Barschs.
        if(fish?.Fish=="forelle")foreach(var (u,v) in new[]{(-10f,-8f),(2f,-12f),(14f,-7f),(-2f,2f)})DrawCircle(At(u,v),2.4f*s,new Color("8f2f1c"));  // ↳ Rote Tupfen der Forelle.
        switch(fish?.Fish){  // ↳ Merkmale der Fische aus Talbach und Auensee (BP-047.14).
            case "saibling":foreach(var (u,v) in new[]{(-12f,-10f),(0f,-14f),(12f,-10f),(-4f,-2f),(8f,-1f)})DrawCircle(At(u,v),2.2f*s,new Color("e2b46a"));break;  // ↳ Helle Tupfen.
            case "hecht":DrawColoredPolygon([At(43,-7),At(50,-3),At(50,2),At(43,5)],back);foreach(var (u,v) in new[]{(-12f,-7f),(0f,-9f),(12f,-8f),(-6f,1f),(6f,2f)})DrawCircle(At(u,v),2.2f*s,new Color("c79a52"));break;  // ↳ Lange Schnauze und helle Flecken.
            case "zander":for(int i=0;i<5;i++)DrawLine(At(-18+i*9,-15),At(-16+i*9,6),new Color("4a2a12"),Math.Max(1,2*s));break;  // ↳ Fünf feine Querbinden.
            case "wels":foreach(var (u,v) in new[]{(40f,14f),(30f,22f)})DrawLine(At(44,2),At(u,v),new Color("3a2414"),Math.Max(1,1.8f*s));break;  // ↳ Zwei Barteln am Maul.
        }  // ↳ Ende der Merkmale.
        DrawCircle(At(30,-5),5*s,new Color("3a2414"));  // ↳ Geräuchertes Auge.
    }  // ↳ Ende von SmokeIcon

    // Freie, noch verkäufliche Fische einer Art im Haus über alle drei Güten.
    int FreshFish(string fish)=>V.FreeIngredient(fish,0)+V.FreeIngredient(fish,1)+V.FreeIngredient(fish,2);  // ↳ Dieselbe Menge, die der Kern räuchern lässt.
    // Räucherfisch einer Ware in allen Chargen, auch gekühlt.
    int SmokedStock(string key)=>S.Lots.Where(l=>l.K==key).Sum(l=>l.N);  // ↳ Für Zeile und Fenster.

    // Kurzer Zustand für Weltmenü und Hofübersicht.
    string SmokeState(){  // ↳ Ein Satz für die Kammer.
        int fresh=Smokery.Goods.Sum(g=>FreshFish(g.Fish));  // ↳ Räucherbarer Fang im Haus.
        return (fresh==0?"Kein frischer Fisch im Haus":Many(fresh,"frischer Fisch","frische Fische")+" im Haus")+  // ↳ Was sich heute räuchern lässt.
            $" · Späne {Euro.Show(Smokery.Chips)} je Fisch · Räucherfisch hält {Smokery.Keep} Tage.";  // ↳ Kosten und Frist.
    }  // ↳ Ende von SmokeState

    // Zeile der Hofübersicht.
    void SmokeRow(Site b,int y){  // ↳ Aufruf aus FarmWindow.
        int fresh=Smokery.Goods.Sum(g=>FreshFish(g.Fish)),smoked=Smokery.Goods.Sum(g=>SmokedStock(g.Key));  // ↳ Fang und Räucherfisch.
        Box(208,y,751,76,new("edf0e7"),13);  // ↳ Hintergrund der Zeile.
        Icon(Smokery.Kind,248,y+38,53);  // ↳ Gezeichnetes Räucherhaus.
        T(b.Spec.Name+"   /   "+Many(smoked,"Räucherfisch","Räucherfische")+" im Lager",290,y+24,389,19,Ink);  // ↳ Name und Lager.
        T(fresh==0?"Kein frischer Fisch im Haus":Many(fresh,"frischer Fisch","frische Fische")+" im Haus   ·   räuchern",290,y+53,389,17,Green);  // ↳ Nächster Schritt.
        LinkButton(696,y+16,118,44,"Ansehen",()=>Visit(b),control:"Ansehen "+b.Id);  // ↳ Kamera zur Kammer.
        Button(824,y+16,120,44,"Öffnen",()=>{App.Open("fishery");App.Selected=b.Id;},false,control:"Betreten "+b.Id);  // ↳ Öffnet das Fenster der Kammer.
    }  // ↳ Ende von SmokeRow

    // Einstieg aus der Hofsuche: zur ersten eigenen Kammer, ohne Kammer gleich zur Planung.
    void OpenSmokehouse(){  // ↳ Wird von der Hofsuche aufgerufen.
        var first=S.Sites.Where(b=>b.Kind==Smokery.Kind&&b.Owner==0).OrderBy(b=>b.Id).FirstOrDefault();  // ↳ Niedrigste Nummer zuerst.
        if(first==null){App.StartBuilding(Smokery.Kind);App.Bays=App.DepthRows=1;return;}  // ↳ Wie die Baupläne der Hofübersicht.
        App.Open("fishery");App.Selected=first.Id;  // ↳ Dasselbe Fenster wie über die Zeile in der Hofübersicht.
    }  // ↳ Ende von OpenSmokehouse

    void SmokehouseWindow(Site site){  // ↳ Fenster einer eigenen Räucherkammer.
        int right=887;  // ↳ Linke Kante der rechten Tafel wie am Ufer.
        var houses=S.Sites.Where(b=>b.Kind==Smokery.Kind&&b.Owner==0).OrderBy(b=>b.Id).ToList();  // ↳ Alle eigenen Kammern.
        int number=houses.FindIndex(b=>b.Id==site.Id)+1;  // ↳ Laufende Nummer wie bei den Ställen.
        Modal(157,84,1286,716,$"{V.Owner(site.Owner)}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}",  // ↳ Ortszeile mit Tag und Kasse.
            (houses.Count>1?$"Räucherkammer {number}":"Räucherkammer")+$"   ·   {site.Width} × {site.Depth} m");  // ↳ Titel mit Größe.
        LinkButton(901,116,211,44,"Kammer ansehen",()=>{App.Open("");App.Focus(site);},control:"Kammer ansehen");  // ↳ Kamera zur Kammer.
        LinkButton(1122,116,225,44,"Betrieb",()=>App.Open("farm"));  // ↳ Zurück zur Hofübersicht, benannt wie „Betrieb“ in der Navigation. Bis zum 23.12. stand hier „Betriebsübersicht“ wie für die Seite im Hofbuch.
        int fresh=Smokery.Goods.Sum(g=>FreshFish(g.Fish));  // ↳ Räucherbarer Fang im Haus.
        T("Fang im Haus",197,220,300,25,Ink,false,true);  // ↳ Überschrift der Liste.
        T(fresh==0?"kein frischer Fisch":Many(fresh,"frischer Fisch","frische Fische"),501,221,338,18,Green,false,true,true);  // ↳ Summe rechts.
        int y=254;  // ↳ Erste Zeile.
        foreach(var g in Smokery.Goods){  // ↳ Je Fischart eine Zeile von 44 Punkten, neun passen bis zum Hinweis (BP-047.14).
            bool on=g.Fish==smokeFish;int free=FreshFish(g.Fish),stock=SmokedStock(g.Key);  // ↳ Auswahl, Fang und Lager.
            RowCard(new Rect2(195,y,646,44),"Fisch "+g.Fish,()=>{smokeFish=g.Fish;smokeGrade=-1;smokeUnits=0;},on,radius:Botanical.Sheet);  // ↳ Wählt die Fischart.
            Icon(g.Fish,225,y+22,38);  // ↳ Frischer Fisch aus Teich, Dorfsee oder Talbach.
            T(Valley.Content.Goods[g.Fish].Name,254,y+22,124,17,on?Milk:Ink,false,true);  // ↳ Name des Fischs.
            T($"ergibt {g.Name}   ·   {Euro.Show(Valley.Content.Goods[g.Key].Base)}",384,y+22,250,15,on?Ochre:Green);  // ↳ Räucherware und Grundpreis.
            T(free==0?"keiner im Haus":$"{free} im Haus",636,y+22,106,15,on?Milk:Ink,false,false,true);  // ↳ Frischer Fang.
            if(stock>0)T($"{stock} im Lager",748,y+22,82,14,on?Sub:Fade,false,false,true);  // ↳ Schon geräucherter Vorrat.
            y+=49;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Fischarten.
        Hint("Karpfen und Schleie aus Teich oder Dorfsee, die übrigen Fische vom Streifzug zum Talbach. Frischer Fisch hält nur bis zum folgenden Tag.",199,704,630,Fade,17,23);  // ↳ Woher der Fisch kommt.

        Box(866,202,538,561,Pine,19);  // ↳ Rechte Tafel.
        var product=Smokery.Of(smokeFish)!;var good=Valley.Content.Goods[product.Key];  // ↳ Räucherware der gewählten Art.
        SmokeIcon(product.Key,right+56,262,92);  // ↳ Großes Zeichen der Räucherware.
        T(product.Name,right+116,252,370,24,Milk,false,true);  // ↳ Name der Räucherware.
        T($"{Smokery.Keep} Tage haltbar   ·   {Euro.Show(good.Base)} Grundpreis",right+116,284,370,16,Sub);  // ↳ Frist und Preis.
        int[] grades=[V.FreeIngredient(smokeFish,0),V.FreeIngredient(smokeFish,1),V.FreeIngredient(smokeFish,2)];  // ↳ Freier Fang je Güte.
        var (best,most)=V.SmokeChoice(smokeFish);  // ↳ Vorschlag des Kerns.
        if(most==0){  // ↳ Von dieser Art liegt nichts im Haus.
            var wild=Outskirts.Find(smokeFish);bool she=smokeFish is "forelle" or "tench" or "aesche";  // ↳ Fisch aus dem Talbach oder null, weibliche Fischnamen.
            string name=Valley.Content.Goods[smokeFish].Name,none=she?$"keine frische {name}":$"kein frischer {name}";  // ↳ Artikel nach dem Geschlecht des Fischs.
            Hint($"Im Haus liegt {none}. "+(wild!=null?$"{(she?"Sie":"Er")} beißt am Talbach {Outskirts.BiteNote(wild)}.":"Karpfen und Schleie fängst du am Dorfsee oder im eigenen Teich.")+  // ↳ Woher der Fisch kommt, am Bach mit Beißzeit (BP-047.14).
                " Räuchere den Fang am Fangtag oder am Tag danach.",right+4,340,476,Sub,17,23);  // ↳ Frischer Fisch hält nur bis zum folgenden Tag.
            bool brook=wild!=null;  // ↳ Weg ins Umland statt zum Dorfsee.
            if(brook)LinkButton(right,460,220,44,"Ins Umland",()=>OpenOutskirts(),dark:true,control:"Ins Umland");  // ↳ Streifzug zum Talbach.
            else if(S.Sites.Find(x=>x.Kind=="lake") is {} lake)LinkButton(right,460,220,44,"Zum Dorfsee",()=>{App.Open("fishery");App.Selected=lake.Id;},dark:true,control:"Zum Dorfsee");  // ↳ Angeln am See.
            Button(right,684,493,55,"Fische räuchern",()=>{},blocked:"Im Haus liegt kein frischer Fisch dieser Art.",primary:true,dark:true,size:18,control:"Fische räuchern");  // ↳ Gesperrt mit Grund.
            return;  // ↳ Kein Gang möglich.
        }  // ↳ Ende ohne Fisch.
        if(smokeGrade<0||grades[smokeGrade]==0){smokeGrade=best;smokeUnits=0;}  // ↳ Vorschlag oder eine Güte mit Fang.
        int max=Math.Min(Smokery.MaxFish,grades[smokeGrade]);  // ↳ Höchstens sechs Fische je Gang.
        smokeUnits=smokeUnits<=0?max:Math.Clamp(smokeUnits,1,max);  // ↳ Ohne Wahl der ganze Vorschlag.
        T("Güte",right+4,352,200,18,Milk,false,true);  // ↳ Wahl der Güte.
        for(int q=0;q<3;q++){  // ↳ Drei Güten nebeneinander.
            int grade=q;  // ↳ Für den Knopf festgehalten.
            ChoiceButton(right+q*168,376,157,42,$"{Valley.Content.Quality[q]}   ·   {grades[q]}",()=>{smokeGrade=grade;smokeUnits=0;},  // ↳ Güte mit freiem Fang.
                grades[q]>0?null:"Keine Fische dieser Güte im Haus.",smokeGrade==q,true,17,"Güte "+Valley.Content.Quality[q]);  // ↳ Leere Güten gesperrt.
        }  // ↳ Ende der Güten.
        if(max>1)RangeField("smoking","Menge",right+4,438,476,smokeUnits,1,max,n=>smokeUnits=n,dark:true);  // ↳ Ein bis sechs Fische.
        else T("Ein Fisch dieser Güte im Haus",right+4,458,471,18,Sub);  // ↳ Keine Wahl nötig.
        int units=smokeUnits,grade0=smokeGrade;string fish=smokeFish;  // ↳ Für Vorschau und Knopf festgehalten.
        var quote=V.PreviewSmoke(site.Id,fish,grade0,units);  // ↳ Dieselbe Vorschau wie im Weltmenü.
        T($"Späne {Euro.Show(Smokery.Chips)} je Fisch   ·   zusammen {Euro.Show(quote.Cost)}",right+4,506,481,17,Sub);  // ↳ Kosten des Gangs.
        T($"{units} × {product.Name}   ·   Güte {Valley.Content.Quality[grade0]}   ·   bis Tag {F.Day+Smokery.Keep-1}",right+4,532,481,17,Milk);  // ↳ Ertrag und Frist.
        T($"Marktwert heute {Euro.Show(V.Game.Value(product.Key,grade0,units))}",right+4,560,481,19,Ochre);  // ↳ Was der Räucherfisch heute bringt.
        if(smokeWalkSite!=site.Id){smokeWalkSite=site.Id;smokeWalk=V.FishingWalk(quote.Order);}  // ↳ Weg einmal je Kammer rechnen.
        double duration=Valley.Length(quote.Order)*Valley.ClockRate;  // ↳ Arbeitszeit an der Kammer.
        bool onTime=smokeWalk>=0&&F.Minutes+smokeWalk+duration/.8+.2<1440;  // ↳ Dieselbe Grenze wie beim Vormerken.
        string why=!quote.Ok?quote.Problem:smokeWalk<0?"Kein Weg zur Räucherkammer.":!onTime?"Zu wenig Zeit für Weg und Arbeit vor Mitternacht.":  // ↳ Grund gegen den Gang.
            $"Hinweg {Math.Ceiling(smokeWalk)} Min.    ·    Arbeit ca. {Math.Ceiling(duration/V.Rate(V.Player,quote.Order))} Min.";  // ↳ Sonst Weg und Arbeitszeit.
        Hint(why,right+4,600,476,quote.Ok&&onTime?Milk:Coral,17,23);  // ↳ Grund oder Zeitbedarf.
        if(quote.Ok&&onTime)T("Abrechnung an der Kammer",right+4,654,470,16,Sub);  // ↳ Bezahlt wird erst dort.
        Button(right,684,493,55,$"Fische räuchern   ·   {Euro.Show(quote.Cost)}",()=>{  // ↳ Gang vormerken.
            if(App.Act(V.Smoke(site.Id,fish,grade0,units))){App.Open("");View.Track(V.Player);}  // ↳ Fenster schließen und der Figur folgen.
        },blocked:(quote.Ok&&onTime)?null:why,primary:true,dark:true,size:18,control:"Fische räuchern");  // ↳ Gesperrt mit Grund.
    }  // ↳ Ende von SmokehouseWindow
}  // ↳ Ende von Hud
