using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Imkerei (BP-052.01): Fenster am Bienenstand, Zeile in der Hofübersicht und gezeichnete Symbole.
// Jede Arbeit nutzt PreviewBees und Beekeeping aus dem Kern, das Fenster rechnet nichts selbst.
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Imkerei.
{  // ↳ Beginn von Hud
    // Symbole für Bienenstand, Honigglas, Wachsplatte und Stabkerzen. Mittelpunkt x, y, Kantenlänge size wie die Bildsymbole.
    void BeeIcon(string key,float x,float y,float size)  // ↳ Wird aus Icon für hive, honig, wachs und kerze aufgerufen.
    {  // ↳ Beginn von BeeIcon
        float s=size/100;  // ↳ Alle Maße beziehen sich auf ein Feld von 100 Punkten.
        void Part(float a,float b,float w,float h,string html,int corners=6)=>  // ↳ Ein abgerundetes Rechteck relativ zur Mitte.
            Box(x+a*s,y+b*s,w*s,h*s,new Color(html),Math.Max(1,(int)(s*corners)));  // ↳ Gleiche Zeichenweise wie das Einmachglas.
        void Comb(float cx,float cy,float r,Color c,float width){  // ↳ Eine sechseckige Wabe als Linienzug.
            var points=new Vector2[7];  // ↳ Sechs Ecken und der Rückweg zum Anfang.
            for(int i=0;i<7;i++)points[i]=new(x+(cx+r*Mathf.Cos(Mathf.Tau*i/6))*s,y+(cy+r*Mathf.Sin(Mathf.Tau*i/6))*s);  // ↳ Ecken im Abstand von 60 Grad.
            DrawPolyline(points,c,Math.Max(1,width*s),true);  // ↳ Weiche Kante auch bei kleinen Symbolen.
        }  // ↳ Ende von Comb
        if(key=="honig"){  // ↳ Sturzglas mit Blütenhonig.
            Part(-32,-33,64,78,"5d4a26",14);Part(-29,-30,58,72,"efe4c6",12);  // ↳ Glasrand und Glas.
            Part(-26,-22,52,61,"d9951c",10);  // ↳ Goldbrauner Honig.
            Part(-30,-46,60,16,"6b4a1c",5);Part(-30,-48,60,12,"e0b04a",4);  // ↳ Schraubdeckel mit Schatten.
            Part(-24,-8,48,32,"fff1cc",5);  // ↳ Etikett des Hofs.
            Comb(0,8,9,new Color("c1801a"),4);  // ↳ Wabe auf dem Etikett.
            Part(-22,-20,5,50,"fffbe691",2);return;  // ↳ Lichtkante am Glas.
        }  // ↳ Ende des Honigglases.
        if(key=="wachs"){  // ↳ Gegossene Wachsplatte mit Wabenmuster.
            Part(-42,-16,84,46,"a8781f",10);  // ↳ Unterkante und Schatten.
            Part(-40,-22,80,42,"eec552",9);  // ↳ Oberseite der Platte.
            foreach(var (cx,cy) in new[]{(-18f,-2f),(0f,-2f),(18f,-2f),(-9f,10f),(9f,10f)})Comb(cx,cy,8,new Color("c99a2e"),3);  // ↳ Waben aus der Gussform.
            Part(-34,-19,40,4,"fff3b691",2);return;  // ↳ Glanzlicht.
        }  // ↳ Ende der Wachsplatte.
        if(key=="kerze"){  // ↳ Drei gezogene Stabkerzen mit Banderole.
            foreach(var (cx,top) in new[]{(-19f,-30f),(0f,-40f),(19f,-30f)}){  // ↳ Die mittlere Kerze steht höher.
                Part(cx-8,top,16,80-top,"b98a2a",6);Part(cx-7,top+1,13,79-top,"eccb69",5);  // ↳ Schatten und Wachskörper.
                Part(cx-5,top+4,3,70-top,"fff3c491",2);  // ↳ Lichtkante am gezogenen Wachs.
                Part(cx-1,top-9,2,10,"3b2a1c",1);  // ↳ Baumwolldocht.
            }  // ↳ Ende der Kerzen.
            Part(-30,16,60,12,"6b4a1c",3);Part(-30,16,60,4,"9c7426",2);return;  // ↳ Banderole des Hofs mit Lichtkante.
        }  // ↳ Ende der Stabkerzen.
        Part(-31,30,8,22,"4f3a2b",2);Part(23,30,8,22,"4f3a2b",2);  // ↳ Beine des Bocks.
        Part(-40,24,80,9,"6e4c30",3);Part(-22,31,44,5,"8a6440",2);  // ↳ Boden und Anflugbrett.
        Part(-35,-6,70,31,"d6a23c",4);Part(-21,19,42,4,"2a2019",2);  // ↳ Brutraum mit Flugloch.
        Part(-35,-9,70,3,"7c5c22",1);  // ↳ Fuge zur oberen Zarge.
        Part(-35,-32,70,24,"e7c36a",4);  // ↳ Honigraum.
        Part(-27,4,13,5,"9c7426",2);Part(14,4,13,5,"9c7426",2);Part(-27,-23,13,4,"a98132",2);Part(14,-23,13,4,"a98132",2);  // ↳ Griffmulden.
        Part(-42,-44,84,14,"5f6f71",3);Part(-40,-44,80,4,"93a3a4",2);  // ↳ Blechdeckel mit Lichtkante.
        DrawCircle(new(x+33*s,y-54*s),4.5f*s,new Color("2a2019"));DrawCircle(new(x+37*s,y-55*s),3.8f*s,new Color("e0a526"));  // ↳ Eine Biene über dem Deckel.
    }  // ↳ Ende von BeeIcon

    // Die Kamera geht nah an den kleinen Stand heran, mit Blick auf das Flugloch.
    void VisitHive(Site b){  // ↳ Wie Visit in der Hofübersicht, nur näher.
        App.Open("");  // ↳ Fenster schließen.
        var front=Vector3.Back.Rotated(Vector3.Up,-Mathf.DegToRad(b.Degrees));  // ↳ Richtung des Fluglochs.
        View.Focus(WorldView.Locate(b)+front*.6f,4.6f);  // ↳ Etwas vor die Beute schauen.
        View.Pitch=.5f;View.Yaw=-Mathf.DegToRad(b.Degrees)+.24f;  // ↳ Schräg von vorn.
    }  // ↳ Ende von VisitHive

    // Einstieg aus der Hofsuche: der erste eigene Bienenstand, sonst die Hofübersicht mit dem Bau eines Stands.
    void OpenApiary(){  // ↳ Wird von der Hofsuche aufgerufen.
        var first=S.Sites.Where(b=>b.Kind=="hive"&&b.Owner==0).OrderBy(b=>b.Id).FirstOrDefault();  // ↳ Niedrigste Nummer zuerst wie im Fenster.
        if(first==null){App.Open("farm");return;}  // ↳ Ohne Stand führt der Weg zum Knopf „Bienenstand“ in der Hofübersicht.
        App.Open("flock");App.Selected=first.Id;  // ↳ Dasselbe Fenster wie über die Zeile in der Hofübersicht.
    }  // ↳ Ende von OpenApiary

    // Kurzer Zustand für Hofübersicht und Fenster.
    string HiveHint(Colony? h){  // ↳ Ein Satz je Volk.
        if(h is not {Empty:false})return F.Season==3?"Beute leer   ·   Ableger ab Frühling":"Beute leer   ·   Platz für ein Volk";  // ↳ Leere Beute.
        if(h.Hungry>0)return h.Hungry==1?"Das Futter reichte 1 Nacht nicht":$"Das Futter reichte {h.Hungry} Nächte nicht";  // ↳ Hunger zuerst.
        if(V.HiveShort(h))return $"Futter knapp   ·   {Apiary.Weight(h.Food)} für {Apiary.Weight(V.HiveNeed(h))} Zehrung";  // ↳ Der Vorrat reicht nicht für die Nacht, auch in der Winterruhe (BP-052.01).
        if(F.Season==3)return $"Winterruhe   ·   Vorrat {Apiary.Weight(h.Stores)}";  // ↳ Im Winter zählt nur der Vorrat.
        if(h.Honey>=Apiary.MinHarvest)return $"Erntereif   ·   {h.Honey/Apiary.JarGrams} Gläser im Honigraum";  // ↳ Ernte möglich.
        if(F.Season==2&&h.Food<Apiary.StoreTarget-Apiary.FeedGrams)return $"Wintervorrat {Apiary.Weight(h.Food)} von {Apiary.Weight(Apiary.StoreTarget)}";  // ↳ Herbst: Vorrat auffüllen.
        return $"Volk {Apiary.Strength(h.Bees)}   ·   {Apiary.Weight(h.Honey)} im Honigraum";  // ↳ Gewöhnlicher Stand.
    }  // ↳ Ende von HiveHint

    // Zeile eines Bienenstands in der Hofübersicht, gleich aufgebaut wie Stall, Küche und Teich.
    void HiveRow(Site b,int y){  // ↳ Aufruf aus FarmWindow.
        var h=V.Colony(b.Id);  // ↳ Das Volk dieses Stands.
        bool warning=h is {Empty:false}&&(h.Hungry>0||V.HiveShort(h));  // ↳ Dringend ist ein hungerndes Volk und eines, dessen Vorrat nicht für die Nacht reicht.
        Box(208,y,751,76,warning?new("fce8d3"):new("edf0e7"),13);  // ↳ Hintergrund der Zeile.
        Icon("hive",248,y+38,53);  // ↳ Gezeichneter Bienenstand.
        string summary=h is {Empty:false}?$"{Apiary.Count(h.Bees)} Bienen  ·  {Apiary.Weight(h.Honey)} Honig":"ohne Volk";  // ↳ Bestand in Kurzform.
        T(b.Spec.Name+"   /   "+summary,290,y+24,389,19,Ink);  // ↳ Name und Bestand.
        T(HiveHint(h),290,y+53,389,17,warning?Rust:Green);  // ↳ Nächster Schritt.
        LinkButton(696,y+16,118,44,"Ansehen",()=>VisitHive(b),control:"Ansehen "+b.Id);  // ↳ Kamera zum Stand.
        Button(824,y+16,120,44,"Öffnen",()=>{App.Open("flock");App.Selected=b.Id;},false,control:"Betreten "+b.Id);  // ↳ Öffnet das Fenster am Bienenstand.
    }  // ↳ Ende von HiveRow

    // Zeile unter „Honigernte“: Gläser, Wachsplatten und Güte der nächsten Ernte. Ein Glas und eine Platte stehen in der Einzahl,
    // vorher stand „1 Wachsplatten“ (BP-052.01, BP-105.06).
    internal static string HarvestText(HiveQuote harvest)=>harvest.Units>0?  // ↳ Etwas zu ernten?
        Many(harvest.Units,"Glas","Gläser")+(harvest.Plates>0?"   ·   "+Many(harvest.Plates,"Wachsplatte","Wachsplatten"):"")+$"   ·   Güte {Valley.Content.Quality[harvest.Grade]}":  // ↳ Menge, Platten und Güte.
        "Noch nichts zu ernten";  // ↳ Sonst der Hinweis.
    void ApiaryWindow(Site stand)  // ↳ Fenster der Tierhaltung für einen Bienenstand.
    {  // ↳ Beginn von ApiaryWindow
        if(V.Colony(stand.Id) is not {} h||S.Apiary is not {} a)return;  // ↳ Ohne Beute kein Fenster.
        var stands=S.Sites.Where(b=>b.Kind=="hive"&&b.Owner==0).OrderBy(b=>b.Id).ToList();  // ↳ Alle eigenen Bienenstände.
        int number=stands.FindIndex(b=>b.Id==stand.Id)+1;  // ↳ Laufende Nummer wie bei den Ställen.
        var forage=V.ShownForage();  // ↳ Tracht von heute für alle Völker.
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;  // ↳ Arbeiten nur bei freier Figur.
        HiveQuote buy=V.PreviewBees(stand.Id,"bee_buy"),check=V.PreviewBees(stand.Id,"bee_check"),  // ↳ Dieselbe Vorschau wie im Weltmenü.
            harvest=V.PreviewBees(stand.Id,"bee_harvest"),feed=V.PreviewBees(stand.Id,"bee_feed"),give=V.PreviewBees(stand.Id,"bee_give"),  // ↳ Für jede Arbeit Kosten, Menge und Hinderungsgrund.
            candle=V.PreviewBees(stand.Id,"bee_candle");  // ↳ Kerzen, Platten und Dochtkosten des nächsten Gangs.
        int visits=V.HiveVisits();  // ↳ Bestäubungspunkte aller starken Völker.
        decimal jar=Valley.Library.Packaging["pack.klein"].Container!.Price;  // ↳ Glaspreis aus dem Katalog.
        int living=a.Hives.Count(x=>!x.Empty);  // ↳ Völker, die sich die Tracht teilen.
        void Work(string tool){if(App.Act(V.Beekeeping(stand.Id,tool)))App.Open("");}  // ↳ Vormerken und das Fenster schließen, damit die Figur losgeht.
        void Metric(int x,string label,string value){  // ↳ Kennzahl im Fensterkopf wie im Hühnerstall.
            DrawLine(new(x-16,95),new(x-16,144),Line,1.5f);  // ↳ Trennstrich.
            T(label,x,103,121,14,Fade);T(value,x,134,121,22,Ink,false,true);  // ↳ Bezeichnung und Wert.
        }  // ↳ Ende von Metric
        Modal(137,66,1326,730,$"Tierhaltung    /    Tag {F.Day}",$"Bienenstand {number}");  // ↳ Gleiches Fenster wie der Hühnerstall.
        Metric(795,"KASSE",Euro.Show(F.Money));  // ↳ Hofkasse.
        Metric(942,"BIENEN",h.Empty?"keine":Apiary.Count(h.Bees));  // ↳ Volksstärke.
        Metric(1089,"HONIGRAUM",Apiary.Weight(h.Honey));  // ↳ Erntbarer Honig.
        Metric(1236,"WACHSREST",Apiary.Weight(a.Wax));  // ↳ Gemeinsamer Wachsrest aller Stände.
        LinkButton(560,112,190,40,"Imkerei erklärt",()=>Explain("hive"),control:"Hilfe Imkerei",advice:"Öffnet die Anleitung zu Volk, Ernte und Winterfutter.");  // ↳ Flacher Verweis im Fensterkopf zur Hilfe der Imkerei.

        // Linke Seite: Zustand des Volks, Tracht und ein Hinweis.
        T("Volk",168,215,132,26,Ink,false,true);  // ↳ Überschrift.
        T(h.Empty?"Beute leer":$"{Apiary.Strength(h.Bees)}   ·   seit Tag {h.Since}",296,216,529,17,Fade);  // ↳ Stärke und Einzug.
        if(h.Empty){  // ↳ Leere Beute: Einladung zum ersten Volk.
            Box(168,256,657,364,new("eef0e5"),15);  // ↳ Helle Fläche.
            Icon("hive",497,357,140);  // ↳ Großes Symbol.
            T("Dein erstes Bienenvolk",199,468,594,27,Ink,true,true);  // ↳ Titel.
            T($"Ein Ableger bringt {Apiary.Count(Apiary.StartBees)} Bienen und {Apiary.Weight(Apiary.StartStores)} Futter mit.",199,510,594,20,Green,true);  // ↳ Was der Kauf bringt.
            T("Bis zum Sommer wächst er zu einem starken Volk.",199,543,594,18,Fade,true);  // ↳ Was danach geschieht.
        }else{  // ↳ Besetzte Beute.
            void Bar(int y,string label,string value,float share,Color c,bool warn){  // ↳ Balken mit Bezeichnung und Wert.
                T(label,168,y,250,18,Ink);T(value,420,y,405,17,warn?Rust:Fade,right:true);  // ↳ Text über dem Balken.
                Box(168,y+16,657,10,Line,5);  // ↳ Leerer Balken.
                if(share>0)Box(168,y+16,Math.Max(10,657*Math.Min(1,share)),10,c,5);  // ↳ Gefüllter Teil.
            }  // ↳ Ende von Bar
            Bar(268,"Bienen",$"{Apiary.Count(h.Bees)}   ·   Ziel der Jahreszeit {Apiary.Count(Apiary.Target(F.Season,V.SeasonPart))}",  // ↳ Stärke gegen den Verlauf der Jahreszeit.
                h.Bees/(float)Apiary.Target(1,0),Green,h.Bees<Apiary.Weak);  // ↳ Voller Balken bei der Sommerstärke.
            Bar(326,"Futtervorrat im Brutraum",$"{Apiary.Weight(h.Stores)} von {Apiary.Weight(Apiary.StoreTarget)} für den Winter",  // ↳ Vorrat, den nie jemand erntet.
                h.Stores/(float)Apiary.StoreTarget,Ochre,h.Hungry>0||F.Season>=2&&h.Food<Apiary.StoreTarget-Apiary.FeedGrams);  // ↳ Warnung bei Hunger oder knappem Herbstvorrat.
            Bar(384,"Honigraum",h.Honey>=Apiary.MinHarvest?$"{Apiary.Weight(h.Honey)}   ·   {Many(h.Honey/Apiary.JarGrams,"Glas","Gläser")}":$"{Apiary.Weight(h.Honey)}   ·   Ernte ab {Apiary.Weight(Apiary.MinHarvest)}",  // ↳ Erntbarer Honig in Gläsern.
                h.Honey/(float)Apiary.SuperLimit,new Color("d9951c"),false);  // ↳ Voller Balken bei vollem Honigraum.
            string night=h.Since==F.Day?"Das Volk ist heute eingezogen.":$"Letzte Nacht +{Apiary.Weight(h.Gain)} Tracht, −{Apiary.Weight(h.Used)} Zehrung";  // ↳ Bilanz der letzten Nacht.
            T(night,168,446,657,17,h.Hungry>0?Rust:Ink);  // ↳ Zeile unter den Balken.
            string seen=h.Checked==0?"Noch nicht durchgesehen.":Apiary.Ripe(h,F.Day)?$"Durchgesehen an Tag {h.Checked}   ·   bis Tag {h.Checked+Apiary.RipeDays} erntest du in Güte {Valley.Content.Quality[2]}":$"Zuletzt durchgesehen an Tag {h.Checked}";  // ↳ Stand der Durchsicht.
            T(seen,168,474,657,17,Apiary.Ripe(h,F.Day)?Green:Fade);  // ↳ Zeile zur Durchsicht.
        }  // ↳ Ende der besetzten Beute.
        if(!h.Empty){  // ↳ Die Tracht gilt für alle Völker gemeinsam.
            Box(168,500,657,112,new("f4eddd"),11);  // ↳ Rahmen der Trachtangabe.
            T("TRACHT HEUTE FÜR ALLE VÖLKER",185,524,400,14,Fade);  // ↳ Überschrift.
            T(forage.Weather==0?(F.Season==3?"Winterruhe":"kein Flugwetter"):Apiary.Weight(forage.Total),590,524,218,17,Ink,right:true);  // ↳ Gesamte Tracht des Tages.
            T($"Tal {Apiary.Weight(forage.Valley)}   ·   Wiese {Apiary.Weight(forage.Meadow)}   ·   Beete {Apiary.Weight(forage.Beds)}   ·   Obstblüte {Apiary.Weight(forage.Blossom)}",185,556,623,16,Ink);  // ↳ Herkunft der Tracht.
            string pollen=visits>0?$"Bestäubung +{visits} {(visits==1?"Punkt":"Punkte")} für blühende Beete":"heute keine Bestäubung";  // ↳ Wirkung der Völker auf die Beete, „+1 Punkt“ in der Einzahl.
            T(living==1?$"Flugwetter {forage.Weather} %   ·   {pollen}":  // ↳ Ein Volk: Flug und Bestäubung.
                $"Flugwetter {forage.Weather} %   ·   {living} Völker   ·   {pollen}",185,586,623,16,Fade);  // ↳ Mehrere Völker teilen sich die Tracht.
        }  // ↳ Ende der Tracht.
        string tip=!free?"Deine Figur ist unterwegs. Schließe das Fenster, damit die Arbeit weitergeht.":  // ↳ Ein Hinweis nach Dringlichkeit.
            h.Empty?(F.Season==3?"Im Winter gibt es keine Ableger. Setze im Frühling ein Volk ein.":$"Das Volk kostet {Euro.Show(Apiary.ColonyPrice)}. Du zahlst erst am Bienenstand."):  // ↳ Leere Beute.
            h.Hungry>0?"Das Volk hungert. Gib heute Winterfutter, nach der dritten Hungernacht in Folge stirbt es.":  // ↳ Hunger: ohne Futter stirbt das Volk in der dritten Hungernacht (HiveNight).
            V.HiveShort(h)?"Der Vorrat im Stock reicht nicht für die Nacht. Gib heute Winterfutter, sonst verliert das Volk ein Fünftel seiner Bienen.":  // ↳ Vor der ersten Hungernacht, auch im Winter (BP-052.01).
            F.Season==3&&candle.Ok?"Winterruhe. Die Beute bleibt geschlossen, jetzt ist Zeit, aus deinen Wachsplatten Kerzen zu ziehen.":  // ↳ Winter mit Wachs im Haus.
            F.Season==3?"Winterruhe. Die Bienen zehren vom Vorrat im Brutraum, die Beute bleibt geschlossen.":  // ↳ Winter.
            harvest.Ok&&harvest.Grade<2?"Sieh das Volk vor der Ernte durch. Bis drei Tage danach bekommt der Honig die beste Güte.":  // ↳ Durchsicht vor der Ernte, sie gilt am selben und an den drei folgenden Tagen (Apiary.Ripe).
            harvest.Ok?"Der Honig ist reif geprüft. Ernte ihn in Gläser, Wachs sammelt sich für Platten.":  // ↳ Ernte.
            F.Season==2&&h.Food<Apiary.StoreTarget-Apiary.FeedGrams?"Im Herbst braucht das Volk etwa 14 kg Vorrat. Gib nach der letzten Ernte Winterfutter.":  // ↳ Herbstfütterung.
            "Blühende Wiesen, Beete und Obstbäume bringen mehr Tracht. Völker ab 8.000 Bienen bestäuben auch deine Beete.";  // ↳ Allgemeiner Hinweis, die Schwelle ist Apiary.Pollinators.
        Box(168,628,657,70,new("e4eee6"),11);  // ↳ Hinweisfeld.
        Hint(tip,185,651,620,Ink,17,23);  // ↳ Hinweistext.
        // Eine Haupthandlung je Fenster: zuerst einsetzen, bei knappem Vorrat füttern, dann durchsehen und ernten, im Herbst füttern.
        string lead=h.Empty?(buy.Ok?"bee_buy":""):feed.Ok&&V.HiveShort(h)?"bee_feed":  // ↳ Reicht der Vorrat nicht für die Nacht, geht das Futter vor. Bis zum 22.12. stand im Winter das Kerzenziehen vorn, während das Volk hungerte.
            harvest.Ok&&harvest.Grade==2?"bee_harvest":harvest.Ok&&check.Ok?"bee_check":harvest.Ok?"bee_harvest":  // ↳ Dringlichste Arbeit.
            feed.Ok&&F.Season==2&&h.Food<Apiary.StoreTarget-Apiary.FeedGrams?"bee_feed":"";  // ↳ Herbstfütterung als letzte Haupthandlung.
        if(lead==""&&candle.Ok&&F.Season==3)lead="bee_candle";  // ↳ Im Winter ist Kerzenziehen die Hauptarbeit, wie im Weltmenü.
        Button(168,712,322,54,$"Volk einsetzen   ·   {Euro.Show(Apiary.ColonyPrice)}",()=>Work("bee_buy"),  // ↳ Ableger kaufen und einsetzen.
            blocked:buy.Ok?null:buy.Problem,primary:lead=="bee_buy",control:"Volk einsetzen");  // ↳ Grund aus dem Kern.
        RiskButton(503,712,322,54,App.RemovePrompt?"Ja, Volk abgeben":"Volk abgeben",()=>{  // ↳ Zweistufige Abgabe wie der Abbau.
            if(!App.RemovePrompt){App.RemovePrompt=true;App.Tell("Das Volk geht mit Vorrat und Honig an den Imkerverein. Du erhältst dafür kein Geld.");return;}  // ↳ Erst nachfragen.
            App.RemovePrompt=false;Work("bee_give");  // ↳ Dann vormerken.
        },blocked:give.Ok?null:give.Problem,armed:App.RemovePrompt,control:App.RemovePrompt?"Abgabe bestätigen":"Volk abgeben");  // ↳ Leere Beuten lassen sich nicht abgeben.

        // Rechte Karte: die Arbeiten am Stand.
        Box(851,188,581,578,Pine,18);  // ↳ Dunkle Karte wie im Hühnerstall.
        T("Am Stand",876,222,302,26,Milk,false,true);  // ↳ Überschrift.
        T(!free?"Figur unterwegs":h.Empty?"Beute leer":HiveHint(h).Split("   ·   ")[0],1186,222,221,18,h.Hungry>0||V.HiveShort(h)?Ochre:Mint,right:true);  // ↳ Kurzer Zustand, Hunger und knappes Futter in Ocker.
        Icon("hive",900,281,48);  // ↳ Durchsicht.
        T("Durchsicht",937,269,251,19,Milk);  // ↳ Bezeichnung.
        T(h.Checked==F.Day?"Heute schon durchgesehen":"Brut, Vorrat und Reife prüfen",937,294,258,16,Sub);  // ↳ Wirkung.
        Button(1211,259,196,45,"Durchsehen",()=>Work("bee_check"),blocked:check.Ok?null:check.Problem,primary:lead=="bee_check",dark:true,control:"Volk durchsehen");  // ↳ Durchsicht vormerken.
        DrawLine(new(876,326),new(1407,326),Slate,2);  // ↳ Trennlinie.
        Icon("honig",903,377,51);  // ↳ Honigernte.
        T("Honigernte",943,362,271,23,Milk,false,true);  // ↳ Bezeichnung.
        T(HarvestText(harvest),943,390,464,17,Sub);  // ↳ Menge und Güte der nächsten Ernte.
        Hint($"Je Glas {Euro.Show(jar)} für Glas und Deckel. Honig hält {Valley.ShelfLife("honig")} Tage, die Wachsplatten ebenso.",877,428,528,Milk,16,22);  // ↳ Kosten und Haltbarkeit.
        Button(876,470,531,49,harvest.Units>0?$"Honig ernten   ·   {Euro.Show(harvest.Cost)}":"Honig ernten",()=>Work("bee_harvest"),  // ↳ Ernte vormerken.
            blocked:harvest.Ok?null:harvest.Problem,primary:lead=="bee_harvest",dark:true,control:"Honig ernten");  // ↳ Grund aus dem Kern.
        DrawLine(new(876,537),new(1407,537),Slate,2);  // ↳ Trennlinie.
        Icon("water",900,580,42);  // ↳ Zuckerlösung.
        T("Winterfutter",937,568,251,19,Milk);  // ↳ Bezeichnung.
        T($"{Apiary.Weight(Apiary.FeedGrams)} Zuckerlösung für {Euro.Show(Apiary.FeedPrice)}",937,593,258,16,Sub);  // ↳ Menge und Preis.
        Button(1211,558,196,45,h.Fed?"Gefüttert":"Füttern",()=>Work("bee_feed"),blocked:feed.Ok?null:feed.Problem,primary:lead=="bee_feed",dark:true,control:"Winterfutter geben");  // ↳ Futter vormerken.
        DrawLine(new(876,625),new(1407,625),Slate,2);  // ↳ Trennlinie.
        Icon("kerze",900,664,46);  // ↳ Stabkerzen aus eigenem Wachs.
        T("Kerzen ziehen",937,652,251,19,Milk);  // ↳ Bezeichnung.
        int plates=F.Stock("wachs",1);  // ↳ Wachsplatten im Haus und im Korb.
        T(candle.Units>0?(candle.Plates>0?Many(candle.Units,"Kerze","Kerzen")+" aus "+Many(candle.Plates,"Platte","Platten"):Many(candle.Units,"Kerze","Kerzen")+" aus dem Ziehtopf"):  // ↳ Ertrag des nächsten Gangs, Einzahl bei einer Kerze oder Platte.
            a.Drip>0?$"{a.Drip} g Restwachs im Ziehtopf":plates>0?Many(plates,"Wachsplatte","Wachsplatten")+" im Haus":"Platten aus der Honigernte",937,677,258,16,Sub);  // ↳ Sonst Restwachs oder Platten.
        Button(1211,642,196,45,candle.Units>0?$"Ziehen   ·   {Euro.Show(candle.Cost)}":"Ziehen",()=>Work("bee_candle"),  // ↳ Gang am Ziehrahmen vormerken.
            blocked:candle.Ok?null:candle.Problem,primary:lead=="bee_candle",dark:true,control:"Kerzen ziehen");  // ↳ Grund aus dem Kern.
        LinkButton(876,708,250,44,"Stand ansehen",()=>VisitHive(stand),false,true,true,16,"Stand ansehen");  // ↳ Kamera zum Stand.
        LinkButton(1157,708,250,44,"Versetzen oder abbauen",()=>{App.Open("info");App.Selected=stand.Id;},false,true,true,16,"Stand bearbeiten",  // ↳ Zur Gebäudekarte mit Versetzen und Abbau.
            "Öffnet die Karte des Bienenstands. Abbauen geht erst mit leerer Beute.");  // ↳ Hinweis am Verweis.
    }  // ↳ Ende von ApiaryWindow
}  // ↳ Ende von Hud
