using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Weidetiere (BP-052.02, BP-052.04, BP-054.01, BP-048.02): Fenster am Offenstall, Zeile in der Hofübersicht und gezeichnete Symbole.
// Jede Arbeit nutzt PreviewHerding und Herding aus dem Kern, das Fenster rechnet nichts selbst.
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Weidetiere.
{  // ↳ Beginn von Hud
    bool foldProducts;  // ↳ Zeigt im Offenstall die Seite „Verarbeitung“ statt „Tiere“.
    int foldGive,foldSite;  // ↳ Tier, dessen Abgabe gerade bestätigt werden soll, und der zuletzt gezeigte Stall.
    internal bool FoldProductsShown=>foldProducts;  // ↳ Für die Proben: Ist die Seite „Verarbeitung“ offen?
    internal const string FoldLink="Tiere versorgen";  // ↳ Verweis der Weltkarte am Offenstall, auch für die Prüfung des Menüs.

    // Symbole für Offenstall, Schaf, Ziege, Rind, Heu und die Waren. Mittelpunkt x, y, Kantenlänge size wie die Bildsymbole.
    void FoldIcon(string key,float x,float y,float size)  // ↳ Wird aus Icon aufgerufen.
    {  // ↳ Beginn von FoldIcon
        float s=size/100;  // ↳ Alle Maße beziehen sich auf ein Feld von 100 Punkten.
        void Part(float a,float b,float w,float h,string html,int corners=6)=>  // ↳ Ein abgerundetes Rechteck relativ zur Mitte.
            Box(x+a*s,y+b*s,w*s,h*s,new Color(html),Math.Max(1,(int)(s*corners)));  // ↳ Gleiche Zeichenweise wie das Einmachglas.
        void Dot(float a,float b,float r,string html)=>DrawCircle(new(x+a*s,y+b*s),r*s,new Color(html));  // ↳ Ein Kreis relativ zur Mitte.
        switch(key){  // ↳ Je Schlüssel ein eigenes Bild.
            case "schaf":  // ↳ Wolliges Schaf mit dunklem Kopf.
                foreach(float lx in new[]{-24f,-10f,10f,22f})Part(lx,14,6,26,"2f2925",2);  // ↳ Vier Beine.
                foreach(var (a,b,r) in new[]{(-22f,-2f,20f),(-4f,-10f,22f),(14f,-2f,20f),(-6f,8f,20f),(10f,8f,18f)})Dot(a,b,r,"e9e3d3");  // ↳ Wollwolke.
                Part(26,-24,20,24,"2f2925",8);Part(22,-24,8,8,"2f2925",3);  // ↳ Kopf und Ohr.
                Dot(36,-16,2.5f,"f6f1e1");return;  // ↳ Auge.
            case "ziege":  // ↳ Rehbraune Ziege mit Hörnern und Bart.
                foreach(float lx in new[]{-26f,-12f,10f,22f})Part(lx,10,6,32,"5b4330",2);  // ↳ Vier Beine.
                Part(-32,-14,62,30,"b9875a",12);  // ↳ Rumpf.
                Part(20,-38,12,28,"b9875a",4);Part(24,-48,24,16,"b9875a",6);  // ↳ Hals und Kopf.
                DrawLine(new(x+28*s,y-48*s),new(x+18*s,y-62*s),new Color("3b2f25"),3*s,true);  // ↳ Horn.
                Part(40,-34,4,10,"5b4330",1);Dot(38,-44,2.5f,"1d1712");return;  // ↳ Bart und Auge.
            case "rind":  // ↳ Rotbunte Kuh mit weißem Kopf, kurzen Hörnern und Euter (BP-051.03).
                foreach(float lx in new[]{-36f,-24f,14f,24f})Part(lx,10,7,28,"5b3a28",2);  // ↳ Vier kräftige Beine.
                Part(-40,-18,72,32,"a5532e",12);Part(-20,-14,18,14,"f1ece0",6);Part(4,-2,14,12,"f1ece0",5);  // ↳ Rumpf mit zwei weißen Flecken.
                Dot(-8,16,7,"e8b4a8");  // ↳ Euter.
                Part(22,-22,12,18,"a5532e",5);Part(28,-30,20,26,"f1ece0",7);Part(36,-12,14,10,"d9a99a",4);  // ↳ Hals, weißer Kopf und Flotzmaul.
                DrawLine(new(x+32*s,y-30*s),new(x+26*s,y-40*s),new Color("efe6cf"),3*s,true);DrawLine(new(x+44*s,y-30*s),new(x+50*s,y-40*s),new Color("efe6cf"),3*s,true);  // ↳ Zwei kurze Hörner.
                DrawLine(new(x-40*s,y-14*s),new(x-46*s,y+8*s),new Color("5b3a28"),2.5f*s,true);Dot(-46,10,3,"5b3a28");  // ↳ Schwanz mit Quaste.
                Dot(40,-20,2.5f,"1d1712");return;  // ↳ Auge.
            case Pasture.CowMilk:  // ↳ Milchkanne aus Blech für die Kuhmilch, die Ziegenmilch steht in der Flasche.
                Part(-28,-10,6,16,"8d979c",3);Part(22,-10,6,16,"8d979c",3);  // ↳ Zwei Griffe.
                Part(-22,-14,44,52,"b7c0c4",10);Part(-16,-26,32,14,"b7c0c4",6);Part(-10,-34,20,10,"a3adb2",3);Part(-13,-40,26,7,"8d979c",3);  // ↳ Kanne, Schulter, Hals und Deckel.
                Part(-22,4,44,5,"a3adb2",2);Part(-12,12,24,14,"f8f6ee",3);Dot(-4,18,3,"2f2925");Dot(5,21,2,"2f2925");return;  // ↳ Reif und Etikett mit Kuhflecken.
            case "heu":  // ↳ Kleinballen mit zwei Schnüren.
                Part(-40,-22,80,48,"b9a55c",8);Part(-40,-22,80,10,"cdbb72",6);  // ↳ Ballen mit heller Oberseite.
                Part(-22,-22,5,48,"8b6a3c",2);Part(18,-22,5,48,"8b6a3c",2);return;  // ↳ Bindegarn.
            case "milch":  // ↳ Milchflasche mit rotem Verschluss.
                Part(-16,-30,32,66,"cfd8d4",12);Part(-13,-24,26,58,"f8f6ee",10);  // ↳ Glas und Milch.
                Part(-8,-44,16,16,"cfd8d4",5);Part(-9,-50,18,8,"c0392b",3);  // ↳ Hals und Verschluss.
                Part(-12,0,24,16,"9fc1d0",3);return;  // ↳ Etikett.
            case "kaese":  // ↳ Runder Frischkäse mit Anschnitt.
                Part(-40,-10,80,34,"e8dcc0",14);Part(-36,-16,72,30,"f6f1e1",14);  // ↳ Papier und Laib.
                Part(-6,-16,26,30,"fffaf0",6);Dot(-20,-2,3,"e0d4b8");Dot(26,4,3,"e0d4b8");return;  // ↳ Anschnitt und Kräuter.
            case "joghurt":  // ↳ Joghurtglas mit Deckel.
                Part(-20,-24,40,54,"cfd8d4",10);Part(-17,-18,34,45,"fbf8f0",8);  // ↳ Glas und Joghurt.
                Part(-22,-32,44,10,"6f8796",3);Part(-14,2,28,13,"e8dcc0",3);return;  // ↳ Deckel und Etikett.
            case "wolle":  // ↳ Lockerer Wollballen.
                foreach(var (a,b,r) in new[]{(-18f,6f,22f),(6f,-6f,24f),(20f,10f,18f),(-4f,16f,18f)})Dot(a,b,r,"ece6d6");  // ↳ Vlieswolke.
                Dot(-8,-4,8,"f8f4ea");return;  // ↳ Lichtpunkt.
            case "garn":  // ↳ Garnstrang mit Banderole.
                Part(-40,-16,80,32,"8fa7b8",16);for(int i=-3;i<=3;i++)DrawLine(new(x+(i*10-6)*s,y-16*s),new(x+(i*10+6)*s,y+16*s),new Color("6f8796"),2*s,true);  // ↳ Gedrehter Strang.
                Part(-8,-19,16,38,"f2ede0",3);return;  // ↳ Banderole.
        }  // ↳ Ende der Waren und Tiere.
        // Offenstall: Pultdach, dunkle Rückwand, Zaun und ein Schaf davor.
        Part(-46,-30,92,10,"66706f",3);Part(-42,-22,84,40,"7a5233",4);Part(-38,-16,76,30,"3b2a1d",3);  // ↳ Dach, Wände und offener Innenraum.
        Part(-30,-4,40,10,"b9a55c",3);  // ↳ Heu in der Raufe.
        Part(-48,24,96,5,"8a6a48",2);Part(-48,34,96,5,"8a6a48",2);  // ↳ Zaunlatten.
        foreach(var (a,b,r) in new[]{(14f,12f,10f),(24f,8f,11f),(32f,12f,9f)})Dot(a,b,r,"e9e3d3");  // ↳ Ein Schaf im Auslauf.
        Part(36,0,8,9,"2f2925",3);  // ↳ Kopf des Schafs.
    }  // ↳ Ende von FoldIcon

    // Die Kamera geht nah an den Stall heran, mit Blick in den Auslauf.
    void VisitFold(Site b){  // ↳ Wie Visit in der Hofübersicht.
        App.Open("");  // ↳ Fenster schließen.
        var front=Vector3.Back.Rotated(Vector3.Up,-Mathf.DegToRad(b.Degrees));  // ↳ Richtung des Tors.
        View.Focus(WorldView.Locate(b)+front*1.4f,9f);  // ↳ Etwas vor den Stall schauen.
        View.Pitch=.55f;View.Yaw=-Mathf.DegToRad(b.Degrees)+.3f;  // ↳ Schräg von vorn.
    }  // ↳ Ende von VisitFold

    // Einstieg aus der Hofsuche: der erste eigene Offenstall, sonst gleich die Planung eines Standorts.
    void OpenPasture(){  // ↳ Wird von der Hofsuche aufgerufen.
        var first=S.Sites.Where(b=>b.Kind==Pasture.Kind&&b.Owner==0).OrderBy(b=>b.Id).FirstOrDefault();  // ↳ Niedrigste Nummer zuerst wie im Fenster.
        if(first==null){App.StartBuilding(Pasture.Kind);App.Bays=App.DepthRows=1;return;}  // ↳ Ohne Stall beginnt gleich die Planung des Standorts.
        App.Open("flock");App.Selected=first.Id;  // ↳ Dasselbe Fenster wie über die Zeile in der Hofübersicht.
    }  // ↳ Ende von OpenPasture

    // Lage der Zeile „Pflege und Einstreu“ am Stall (BP-105.05). Passt die Wirkung in eine Zeile, bleiben Titel und Wirkung, wo sie
    // waren. Braucht sie zwei, rückt der Titel acht Punkte höher, und ihre erste Zeile steht 23 Punkte unter ihm, fast so weit wie die
    // Unterzeilen von Heuboden und Tränke (25). Vorher waren es 17,5 Punkte. Fold misst wie Twofold beim Zeichnen.
    internal (float Title,float Effect,bool Two) CareRows(string effect)=>Fold(effect,205,BriefSize(15)).rest==null?(431,458,false):(423,446,true);  // ↳ Für PastureWindow und die Weidetierprobe.

    // Kurzer Zustand für Hofübersicht und Fenster, das Dringendste zuerst.
    internal string FoldHint(Herd h,FoldView view){  // ↳ Ein Satz je Stall. Die Weidetierprobe liest ihn bei Sommerhitze und Regen.
        if(h.Animals.Count==0)return h.Dung>0?"Leer   ·   Einstreu ausmisten":"Leer   ·   Platz für vier Tiere";  // ↳ Leerer Stall.
        if(h.Short>0)return "Zu wenig Futter in der letzten Nacht";  // ↳ Hunger zuerst.
        if(h.Thirst>0||V.Dry(h)>0)return "Tränke nachfüllen";  // ↳ Durst oder zu wenig Wasser für die nächste Nacht, mit Sommerhitze und Regen wie im Stallhinweis (BP-052.02). Die Weidetränke zählt das Brunnenwasser ihres Ventils mit (BP-051.03).
        if(view.HayDays is >=0 and <3&&F.Season>=2)return view.HayDays==1?"Heu für 1 Tag":$"Heu für {view.HayDays} Tage";  // ↳ Wintervorrat.
        if(h.Dirty)return "Einstreu verschmutzt";  // ↳ Ausmisten.
        return $"Wohlbefinden {h.Joy} %   ·   Weide {Pasture.Weight(view.Grass)}";  // ↳ Gewöhnlicher Stand.
    }  // ↳ Ende von FoldHint
    // Dringender Stand eines Stalls: Hunger, Durst, Schmutz oder zu wenig Wasser für die Nacht. Hofübersicht und Fenster warnen gleich (BP-105.05).
    // Wasser fehlt wie im Stallhinweis und in „Heute am Hof“ nach V.Dry, also mit Sommerhitze und Regen der Nacht (BP-052.02)
    // und bei einer Weidetränke mit dem Brunnenwasser, das ihr Ventil nachts noch holt (BP-051.03).
    internal bool FoldAlarm(Herd h)=>h.Animals.Count>0&&(h.Short>0||h.Thirst>0||h.Dirty||V.Dry(h)>0);  // ↳ Vorher nannte das Fenster „Einstreu verschmutzt“ in Grün, und an heißen Sommertagen warnte nur der Stallhinweis.
    // Stand des Misthaufens in einer Zeile. Ohne Mist steht „Haufen leer“ statt „0 kg reif von 0 kg“ (BP-105.06).
    internal static string HeapLine(FoldView view)=>view.Heap==0?"Haufen leer":$"{Pasture.Weight(view.Ripe)} reif von {Pasture.Weight(view.Heap)}";  // ↳ Reifer Anteil und ganzer Haufen, beide ruhig abgerundet.

    // Zeile eines Offenstalls in der Hofübersicht, gleich aufgebaut wie Stall, Küche und Teich.
    void FoldRow(Site b,int y){  // ↳ Aufruf aus FarmWindow.
        if(V.HerdAt(b.Id) is not {} h||V.ViewFold(b.Id) is not {} view)return;  // ↳ Nur eigene Offenställe.
        bool warning=FoldAlarm(h);  // ↳ Hunger, Durst, Schmutz oder zu wenig Wasser sind dringend.
        Box(208,y,751,76,warning?new("fce8d3"):new("edf0e7"),13);  // ↳ Hintergrund der Zeile.
        Icon(Pasture.Kind,248,y+38,53);  // ↳ Gezeichneter Offenstall.
        int sheep=h.Animals.Count(a=>a.Kind=="schaf"),cows=h.Animals.Count(a=>a.Kind=="rind"),goats=h.Animals.Count-sheep-cows;  // ↳ Tiere nach Art, Rinder getrennt gezählt (BP-051.03).
        string herd=cows==0?$"{sheep} {(sheep==1?"Schaf":"Schafe")}  ·  {goats} {(goats==1?"Ziege":"Ziegen")}":  // ↳ Ohne Rind wie bisher mit Schafen und Ziegen.
            string.Join("  ·  ",new[]{(cows,cows==1?"Rind":"Rinder"),(sheep,sheep==1?"Schaf":"Schafe"),(goats,goats==1?"Ziege":"Ziegen")}.Where(p=>p.Item1>0).Select(p=>$"{p.Item1} {p.Item2}"));  // ↳ Mit Rind nur die vorhandenen Arten, damit die Zeile kurz bleibt.
        T(b.Spec.Name+"   /   "+(h.Animals.Count==0?"ohne Tiere":herd),290,y+24,389,19,Ink);  // ↳ Name und Bestand.
        T(FoldHint(h,view),290,y+53,389,17,warning?Rust:Green);  // ↳ Nächster Schritt.
        LinkButton(696,y+16,118,44,"Ansehen",()=>VisitFold(b),control:"Ansehen "+b.Id);  // ↳ Kamera zum Stall.
        Button(824,y+16,120,44,"Öffnen",()=>{App.Open("flock");App.Selected=b.Id;},false,control:"Betreten "+b.Id);  // ↳ Öffnet das Fenster am Offenstall.
    }  // ↳ Ende von FoldRow

    // Beschriftung beim Scheren mit dem Ertrag des Gangs. Eine einzelne Portion steht in der Einzahl (BP-105.06).
    internal static string ShearLabel(int units)=>units>0?$"Scheren   ·   {Many(units,"Portion","Portionen")}":"Scheren";  // ↳ Ohne Wolle nur die Arbeit.
    void PastureWindow(Site stall)  // ↳ Fenster der Tierhaltung für einen Offenstall.
    {  // ↳ Beginn von PastureWindow
        if(V.HerdAt(stall.Id) is not {} h||S.Pasture is not {} p||V.ViewFold(stall.Id) is not {} view)return;  // ↳ Ohne Tiergruppe kein Fenster.
        if(foldSite!=stall.Id){foldSite=stall.Id;foldGive=0;foldProducts=false;foldBreeds=false;}  // ↳ Jeder neue Stall beginnt auf der Seite „Tiere“ ohne offene Abgabe.
        var stalls=S.Sites.Where(b=>b.Kind==Pasture.Kind&&b.Owner==0).OrderBy(b=>b.Id).ToList();  // ↳ Alle eigenen Offenställe.
        int number=stalls.FindIndex(b=>b.Id==stall.Id)+1;  // ↳ Laufende Nummer wie bei den Ställen.
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;  // ↳ Arbeiten nur bei freier Figur.
        void Work(int site,string tool,string key="",int grade=0,int units=0){if(App.Act(V.Herding(site,tool,key,grade,units))){foldGive=0;App.Open("");}}  // ↳ Vormerken und das Fenster schließen, damit die Figur losgeht.
        HerdQuote Ask(string tool,string key="",int units=0)=>V.PreviewHerding(stall.Id,tool,key,0,units);  // ↳ Dieselbe Vorschau wie im Kern.
        string? Block(HerdQuote q)=>q.Ok?null:q.Problem;  // ↳ Grund aus dem Kern oder frei.
        void Metric(int x,string label,string value){  // ↳ Kennzahl im Fensterkopf wie im Hühnerstall.
            DrawLine(new(x-16,95),new(x-16,144),Line,1.5f);  // ↳ Trennstrich.
            T(label,x,103,121,14,Fade);T(value,x,134,121,22,Ink,false,true);  // ↳ Bezeichnung und Wert.
        }  // ↳ Ende von Metric
        Modal(137,66,1326,730,$"Tierhaltung    /    Tag {F.Day}",$"Offenstall {number}");  // ↳ Gleiches Fenster wie der Hühnerstall.
        Metric(795,"KASSE",Euro.Show(F.Money));  // ↳ Hofkasse.
        Metric(942,"HEU",Pasture.Weight(view.Usable));  // ↳ Fütterbares Heu aller Heuböden.
        Metric(1089,"KANNE",$"{S.Water.Can} / {S.Water.LitresPerCan} l");  // ↳ Wasser für die Tränke.
        Metric(1236,"BRUNNEN",$"{S.Water.Well} l");  // ↳ Tageskontingent des Brunnens.
        TabButton(413,111,104,43,"Tiere",()=>{foldProducts=false;foldBreeds=false;},!foldProducts&&!foldBreeds,size:16,control:"Seite Tiere",  // ↳ Wechselt zur Seite „Tiere“.
            advice:"Schafe, Ziegen und Rinder, Weide, Heu, Tränke, Pflege, Schur und Melken.");  // ↳ Übergibt die Erklärung, seit BP-051.03 mit den Rindern.
        TabButton(523,111,150,43,"Verarbeitung",()=>{foldProducts=true;foldBreeds=false;},foldProducts,size:16,control:"Seite Verarbeitung",  // ↳ Wechselt zur Seite „Verarbeitung“.
            advice:"Vorrat im Haus, Wolle spinnen, Frischkäse und Joghurt im Landhaus.");  // ↳ Übergibt die Erklärung, die Seite zeigt auch den Vorrat an Kuhmilch.
        TabButton(679,111,94,43,"Rassen",()=>{foldBreeds=true;foldProducts=false;},foldBreeds,size:16,control:"Seite Rassen",  // ↳ Wechselt zur Seite „Rassen“ (BP-051.03).
            advice:"Hausschaf, Hausziege, Hausrind und ihre Rassen im Vergleich, Herkunft und Kauf.");  // ↳ Übergibt die Erklärung, seit BP-051.03 mit den Rindern.
        if(foldProducts){FoldProducts(free);return;}  // ↳ Zeichnet statt der Tiere die Verarbeitung.
        if(foldBreeds){FoldBreedPage(stall,h);return;}  // ↳ Zeichnet statt der Tiere die Rassen.
        HerdQuote sheep=Ask("pas_buy","schaf"),goat=Ask("pas_buy","ziege"),cow=Ask("pas_buy","rind"),trough=Ask("pas_trough"),one=Ask("pas_hay",units:1),four=Ask("pas_hay",units:Pasture.MaxBales),  // ↳ Vorschau aller Arbeiten aus dem Kern, mit Rind und Weidetränke (BP-051.03).
            water=Ask("pas_water"),care=Ask("pas_care"),muck=Ask("pas_muck"),shear=Ask("pas_shear"),milk=Ask("pas_milk"),compost=Ask("pas_compost"),sort=Ask("pas_sort");  // ↳ Menge, Güte und Hinderungsgrund je Arbeit.
        int thirst=V.NightDrink(h);  // ↳ Höchster Wasserbedarf der Nacht in Litern, mit Sommerhitze, wie ihn auch „Heute am Hof“ und das Personal rechnen. Der Tränkenbalken nennt ihn.
        int dry=V.Dry(h);  // ↳ Liter, die nach Regen und Ventil der Weidetränke wirklich fehlen. Ohne Weidetränke dieselbe Zahl wie bisher.
        // Genau eine Haupthandlung im Fenster: erst Tiere, dann Wasser, Futter und Einstreu, danach Schur und Melken.
        string lead=h.Animals.Count==0?"Schaf kaufen":water.Ok&&dry>0?"Weidetränke füllen":h.Short>0&&one.Ok?"Heuballen kaufen":  // ↳ Versorgung vor Ertrag.
            h.Dirty&&muck.Ok?"Offenstall ausmisten":shear.Ok?"Schafe scheren":milk.Ok?"Melken":"";  // ↳ Name der Bedienfläche, die hervorgehoben wird. Melken gilt für Ziegen und Kühe.

        // Linke Seite: Tiere mit Gesundheit und Ertrag, darunter Weide und Einstreu.
        int n=h.Animals.Count;  // ↳ Zahl der Tiere, ein Rind ist ein Tier auf zwei Plätzen.
        T("Tiere",168,215,132,26,Ink,false,true);  // ↳ Überschrift.
        T($"{h.Room} von {Pasture.Places} Plätzen"+(n>0?$"   ·   Wohlbefinden {h.Joy} %":""),296,216,529,17,h.Joy<45&&n>0?Rust:Fade);  // ↳ Belegte Plätze und Wohlbefinden. Ohne Rind gleich der Zahl der Tiere.
        if(n==0){  // ↳ Leerer Stall: Einladung zu den ersten Tieren.
            Box(168,256,657,216,new("eef0e5"),15);  // ↳ Helle Fläche.
            Icon(Pasture.Kind,497,322,110);  // ↳ Großes Symbol.
            T("Deine ersten Weidetiere",199,404,594,27,Ink,true,true);  // ↳ Titel.
            T("Schafe geben Wolle, Ziegen und Kühe geben Milch.",199,440,594,19,Green,true);  // ↳ Was die Tiere bringen, seit BP-051.03 mit den Kühen.
        }  // ↳ Ende des leeren Stalls.
        for(int i=0;i<n;i++){  // ↳ Eine Zeile je Tier.
            var a=h.Animals[i];  // ↳ Das Tier.
            int y=256+i*54;  // ↳ Zeilenhöhe 54 Punkte.
            Box(168,y,657,48,i%2==0?new("edf0e7"):new("f4f3e9"),11);  // ↳ Hintergrund im Wechsel.
            Icon(a.Kind,201,y+24,40);  // ↳ Schaf, Ziege oder Rind.
            T(a.Title,236,y+16,190,18,Ink);  // ↳ Rufname.
            T($"seit Tag {a.Since}",236,y+37,190,14,Fade);  // ↳ Einzug.
            T(a.Health>=80?$"Gesund   ·   {a.Health} %":$"Geschwächt   ·   {a.Health} %",430,y+24,150,16,a.Health<50?Rust:a.Health<80?Ochre:Green);  // ↳ Gesundheit.
            T(a.Kind=="schaf"?$"Vlies {Pasture.Weight(a.Wool)}":$"Euter {Measures.Show(a.Udder/100/10m,Unit.Litre)}",585,y+24,96,16,Ink);  // ↳ Ertrag bis zur nächsten Schur oder zum Melken, die Milch auf 0,1 l abgerundet.
            bool armed=foldGive==a.Id;  // ↳ Zweiter Klick bestätigt die Abgabe.
            RiskButton(690,y+5,122,38,armed?"Ja, abgeben":"Abgeben",()=>{  // ↳ Zweistufige Abgabe wie der Abbau.
                if(!armed){foldGive=a.Id;App.Tell($"{a.Title} zieht ohne Erlös auf einen Nachbarhof. Klicke noch einmal zum Bestätigen.");return;}  // ↳ Erst nachfragen.
                Work(stall.Id,"pas_give",a.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Dann vormerken.
            },blocked:free?null:"Warte bis zum Arbeitsende.",armed:armed,size:16,control:"Abgeben "+a.Id);  // ↳ Name der Bedienfläche mit Tiernummer.
        }  // ↳ Ende der Tiere.
        void Bar(int y,string label,string value,float share,Color c,bool warn){  // ↳ Balken mit Bezeichnung und Wert.
            T(label,168,y,250,18,Ink);T(value,420,y,405,16,warn?Rust:Fade,right:true);  // ↳ Text über dem Balken.
            Box(168,y+14,657,9,Line,4);  // ↳ Leerer Balken.
            if(share>0)Box(168,y+14,Math.Max(9,657*Math.Min(1,share)),9,c,4);  // ↳ Gefüllter Teil.
        }  // ↳ Ende von Bar
        int full=Math.Max(1,view.Cells*(255-Pasture.GrassFloor)*Pasture.GrassGrams);  // ↳ Höchster Grasstand der Weidefläche in Gramm.
        Bar(486,"Weide",$"{Pasture.Weight(view.Grass)} Gras auf {view.Cells} m²"+(F.Season==3?"   ·   im Winter kein Weidegang":""),view.Grass/(float)full,Green,F.Season!=3&&n>0&&view.Grass<h.Need);  // ↳ Futter auf der eigenen Wiese.
        int dirty=Math.Max(Pasture.DirtyGrams,h.DirtyLimit);  // ↳ Ab hier gilt die Einstreu als verschmutzt: je Tier 4 kg, bei einem Rind zwei Tage seines Mists. Leer wie ein Tier.
        Bar(530,"Einstreu",$"{Pasture.Weight(h.Dung)} Mist"+(h.Dirty?"   ·   verschmutzt":""),h.Dung/(float)dirty,new Color("8a6442"),h.Dirty);  // ↳ Mist im Stall.
        // Bedarf und Warnung wie in Stallhinweis und „Heute am Hof“: Höchstbedarf der kommenden Nacht, Regen des Tages füllt nach (BP-052.02).
        // Die Weidetränke fasst 120 statt 24 l und zählt das Wasser mit, das ihr Ventil nachts aus dem Brunnen holt (BP-051.03).
        Bar(574,h.Valve?"Weidetränke":"Tränke",$"{h.Trough} von {h.Size} l   ·   Bedarf {thirst} l heute Nacht",h.Trough/(float)h.Size,new Color("5f8f9a"),n>0&&dry>0);  // ↳ Vorher nannte der Balken den Bedarf ohne Sommerhitze und warnte auch an Regentagen.
        string tip=!free?"Deine Figur ist unterwegs. Schließe das Fenster, damit die Arbeit weitergeht.":  // ↳ Ein Hinweis nach Dringlichkeit.
            n==0?$"Ein Schaf kostet {Euro.Show(Pasture.Profile("schaf").Price)}, eine Ziege {Euro.Show(Pasture.Profile("ziege").Price)}, ein Rind {Euro.Show(Pasture.Profile("rind").Price)}. Rinder brauchen eine Weidetränke. Du zahlst erst am Stall.":  // ↳ Leerer Stall mit allen drei Arten.
            h.Short>0?"Die Tiere hatten zu wenig Futter. Kaufe Heu, wenn die Weide nicht mehr reicht.":  // ↳ Hunger.
            n>0&&dry>0?(h.Valve?"Brunnen und Weidetränke reichen nicht für die Nacht. Fülle die Tränke mit der Kanne, Regen hilft nach.":  // ↳ Weidetränke, deren Ventil heute zu wenig Brunnenwasser findet.
                "Die Tränke reicht nicht für die Nacht. Fülle sie mit der Kanne, Regen hilft nach."):  // ↳ Durst nach derselben Rechnung wie Balken und Stallhinweis.
            F.Season>=2&&view.HayDays is >=0 and <7?"Im Winter wächst kein Gras. Lege rechtzeitig Heu auf den Heuboden.":  // ↳ Wintervorrat.
            h.Dirty?"Verschmutzte Einstreu drückt das Wohlbefinden. Miste aus, der Mist reift auf dem Haufen zu Kompost.":  // ↳ Schmutz.
            h.Joy<45?"Pflege hebt das Wohlbefinden und damit die Güte von Wolle und Milch.":  // ↳ Wohlbefinden.
            n>0&&V.Lacking(h)>0?"Die Weidetränke füllt sich heute Nacht aus dem Brunnen nach. Gießt du vorher viel, bleibt ihr weniger.":  // ↳ Nur bei Weidetränke: ohne Ventil hätte der Durst oben gewarnt.
            F.Season<=1&&view.Stored<view.Loft/2?"Mähe die Wiese an trockenen Tagen. Das Schnittgut kommt als Heu auf den Heuboden.":  // ↳ Frühling und Sommer mit halb leerem Heuboden: eigenes Heu statt Ballen (BP-052.05).
            "Die Tiere fressen zuerst Gras im Umkreis von sechs Metern und danach Heu.";  // ↳ Allgemeiner Hinweis.
        Box(168,618,657,80,new("e4eee6"),11);  // ↳ Hinweisfeld.
        Hint(tip,185,645,620,Ink,17,23);  // ↳ Hinweistext.
        // Drei Kaufknöpfe in einer Reihe. Der dritte baut zuerst die Weidetränke, danach kauft er ein Rind (BP-051.03).
        Button(168,712,211,54,$"Schaf kaufen   ·   {Euro.Show(Pasture.Profile("schaf").Price)}",()=>Work(stall.Id,"pas_buy","schaf"),  // ↳ Mutterschaf kaufen.
            blocked:Block(sheep),primary:lead=="Schaf kaufen",size:16,control:"Schaf kaufen");  // ↳ Grund aus dem Kern, Schrift wie die übrigen Stallgänge.
        Button(391,712,211,54,$"Ziege kaufen   ·   {Euro.Show(Pasture.Profile("ziege").Price)}",()=>Work(stall.Id,"pas_buy","ziege"),  // ↳ Milchziege kaufen.
            blocked:Block(goat),size:16,control:"Ziege kaufen");  // ↳ Grund aus dem Kern.
        if(h.Valve)Button(614,712,211,54,$"Rind kaufen   ·   {Euro.Show(Pasture.Profile("rind").Price)}",()=>Work(stall.Id,"pas_buy","rind"),  // ↳ Milchkuh kaufen, sobald die Weidetränke steht.
            blocked:Block(cow),size:16,control:"Rind kaufen",advice:"Eine Kuh belegt zwei Plätze, frisst Gras und Heu und gibt Kuhmilch.");  // ↳ Grund aus dem Kern, etwa zu wenig Platz.
        else Button(614,712,211,54,$"Weidetränke bauen   ·   {Euro.Show(Pasture.ValvePrice)}",()=>Work(stall.Id,"pas_trough"),  // ↳ Die Weidetränke kommt vor dem ersten Rind.
            blocked:Block(trough),size:16,control:"Weidetränke bauen",  // ↳ Grund aus dem Kern, etwa die Kasse.
            advice:$"Rinder trinken mehr, als die kleine Tränke fasst. Die Weidetränke fasst {Pasture.ValveLitres} l und füllt sich nachts aus dem Wasser, das der Brunnen noch hat. Danach kaufst du hier ein Rind.");  // ↳ Erklärt den Bau und den nächsten Schritt.

        // Rechte Karte: die Arbeiten am Stall.
        Box(851,188,581,578,Pine,18);  // ↳ Dunkle Karte wie im Hühnerstall.
        T("Am Stall",876,222,302,26,Milk,false,true);  // ↳ Überschrift.
        T(!free?"Figur unterwegs":n==0?"Stall leer":FoldHint(h,view).Split("   ·   ")[0],1186,222,221,18,FoldAlarm(h)?Ochre:Mint,right:true);  // ↳ Kurzer Zustand, dringend in Ocker wie die Zeile der Hofübersicht.
        Icon("heu",900,281,46);  // ↳ Heuboden.
        T("Heuboden",937,269,205,19,Milk);  // ↳ Bezeichnung.
        T($"{Pasture.Weight(view.Usable)} von {Pasture.Weight(view.Loft)}"+(view.HayDays>=0?$"   ·   {view.HayDays} {(view.HayDays==1?"Tag":"Tage")}":""),937,294,205,16,view.Waste>0?Ochre:Sub);  // ↳ Vorrat und Reichweite.
        Button(1150,259,124,45,$"+1   ·   {Euro.Show(Pasture.BalePrice)}",()=>Work(stall.Id,"pas_hay",units:1),blocked:Block(one),primary:lead=="Heuballen kaufen",dark:true,size:16,control:"Heuballen kaufen");  // ↳ Ein Ballen mit 15 kg.
        Button(1283,259,124,45,$"+{Pasture.MaxBales}   ·   {Euro.Show(Pasture.BalePrice*Pasture.MaxBales)}",()=>Work(stall.Id,"pas_hay",units:Pasture.MaxBales),blocked:Block(four),dark:true,size:16,control:"Heuvorrat kaufen");  // ↳ Vier Ballen auf einmal.
        DrawLine(new(876,322),new(1407,322),Slate,2);  // ↳ Trennlinie.
        Icon("water",900,362,40);  // ↳ Tränke.
        T(h.Valve?"Weidetränke":"Tränke",937,350,251,19,Milk);  // ↳ Bezeichnung, nach dem Bau die Weidetränke (BP-051.03).
        T(water.Ok?$"+{water.Amount} l aus Kanne und Brunnen":h.Valve?$"{h.Trough} von {h.Size} l   ·   Ventil am Brunnen":$"{h.Trough} von {h.Size} l",937,375,258,16,Sub);  // ↳ Menge des nächsten Gangs, sonst Stand und bei der Weidetränke ihr Ventil.
        Button(1211,340,196,45,"Tränke füllen",()=>Work(stall.Id,"pas_water"),blocked:Block(water),primary:lead=="Weidetränke füllen",dark:true,control:"Weidetränke füllen");  // ↳ Wasser in die Tränke.
        DrawLine(new(876,403),new(1407,403),Slate,2);  // ↳ Trennlinie.
        Icon("hand",900,443,40);  // ↳ Pflege.
        string effect=h.Cared?"Heute gepflegt":$"Wohlbefinden +8   ·   Mist {Pasture.Weight(h.Dung)}";var place=CareRows(effect);  // ↳ Wirkung von Pflege und Ausmisten und ihre Lage.
        T("Pflege und Einstreu",937,place.Title,205,19,Milk);  // ↳ Bezeichnung, bei zwei Zeilen Wirkung acht Punkte höher.
        Twofold(effect,937,place.Effect,205,16,h.Dirty?Ochre:Sub,lift:0);  // ↳ Bei Enge in zwei Zeilen zu 15 Punkten statt in einer zu 13 (BP-105.06), die zweite unter der ersten.
        Button(1150,421,124,45,h.Cared?"Gepflegt":"Pflegen",()=>Work(stall.Id,"pas_care"),blocked:Block(care),dark:true,size:16,control:"Weidetiere pflegen");  // ↳ Klauen, Fell und Euter pflegen.
        Button(1283,421,124,45,"Ausmisten",()=>Work(stall.Id,"pas_muck"),blocked:Block(muck),primary:lead=="Offenstall ausmisten",dark:true,size:16,control:"Offenstall ausmisten");  // ↳ Einstreu auf den Misthaufen.
        DrawLine(new(876,484),new(1407,484),Slate,2);  // ↳ Trennlinie.
        Icon("wolle",900,524,44);  // ↳ Schur und Milch, mittig unter den Zeichen darüber.
        T("Schur und Melken",937,512,470,19,Milk);  // ↳ Bezeichnung, bündig mit Heuboden, Tränke und Pflege.
        string shown=shear.Units>0?$"{shear.Units} × Wolle":h.Animals.Any(a=>a.Kind=="schaf")?"Vlies wächst":"keine Schafe";  // ↳ Wolle der nächsten Schur.
        string milked=milk.Units>0?$"{milk.Units} l Milch":h.Animals.Any(a=>Pasture.Dairy(a.Kind))?"Euter füllen sich":"keine Ziegen oder Kühe";  // ↳ Milch des nächsten Melkens. Ziegen und Kühe geben Milch (BP-051.03).
        T($"{shown}   ·   {milked}"+(n>0?$"   ·   Güte {Valley.Content.Quality[h.Grade]}":""),937,537,470,16,Sub);  // ↳ Mengen und Güte nach dem Wohlbefinden, bündig mit dem Titel.
        Button(876,556,257,45,ShearLabel(shear.Units),()=>Work(stall.Id,"pas_shear"),blocked:Block(shear),primary:lead=="Schafe scheren",dark:true,size:17,control:"Schafe scheren");  // ↳ Ganze Vliese ab einem Kilogramm, die Beschriftung nennt den Ertrag in passender Zahl.
        Button(1150,556,257,45,milk.Units>0?$"Melken   ·   {milk.Units} l":"Melken",()=>Work(stall.Id,"pas_milk"),blocked:Block(milk),primary:lead=="Melken",dark:true,size:17,control:"Melken");  // ↳ Ganze Liter von Ziegen und Kühen in einem Gang, Kennung seit BP-051.03 „Melken“.
        DrawLine(new(876,619),new(1407,619),Slate,2);  // ↳ Trennlinie.
        T("Misthaufen",876,646,160,19,Milk);  // ↳ Bezeichnung.
        T(HeapLine(view),876,671,260,16,Sub);  // ↳ Reifer Mist für Kompost, ohne Mist „Haufen leer“.
        Button(1150,636,124,45,compost.Units>0?$"Kompost +{compost.Units}":"Kompost",()=>Work(stall.Id,"pas_compost"),blocked:Block(compost),dark:true,size:16,control:"Mist zu Kompost");  // ↳ Reifen Mist für die Beete umsetzen.
        Button(1283,636,124,45,"Heu sortieren",()=>Work(stall.Id,"pas_sort"),blocked:Block(sort),dark:true,size:16,control:"Verdorbenes Heu aussortieren");  // ↳ Verdorbenes Heu auf den Misthaufen.
        LinkButton(876,712,250,44,"Stall ansehen",()=>VisitFold(stall),false,true,true,16,"Offenstall ansehen");  // ↳ Kamera zum Stall.
        LinkButton(1157,712,250,44,"Versetzen oder abbauen",()=>{App.Open("info");App.Selected=stall.Id;},false,true,true,16,"Offenstall bearbeiten",  // ↳ Zur Gebäudekarte mit Versetzen und Abbau.
            "Öffnet die Karte des Offenstalls. Abbauen geht erst ohne Tiere und mit sauberer Einstreu.");  // ↳ Hinweis am Verweis.
    }  // ↳ Ende von PastureWindow

    // Seite „Verarbeitung“: Vorrat der sechs Waren und die Arbeiten im Landhaus. Kuhmilch wird frisch verkauft (BP-051.03).
    void FoldProducts(bool free)  // ↳ Aufruf aus PastureWindow.
    {  // ↳ Beginn von FoldProducts
        int Best(string k,int need)=>Enumerable.Range(0,3).Reverse().FirstOrDefault(q=>V.FreeIngredient(k,q)>=need,-1);  // ↳ Beste Güte mit genug freier Ware im Haus.
        void Work(string tool,int grade,int units){if(App.Act(V.Herding(V.Home.Id,tool,"",grade,units)))App.Open("");}  // ↳ Vormerken im Landhaus und das Fenster schließen.
        T("Vorrat im Haus",168,215,300,26,Ink,false,true);  // ↳ Überschrift.
        T("Freie Ware nach Güte",470,216,355,17,Fade,right:true);  // ↳ Erklärung der Spalten.
        for(int i=0;i<Pasture.Goods.Length;i++){  // ↳ Eine Zeile je Ware.
            string k=Pasture.Goods[i];var good=Valley.Content.Goods[k];int y=250+i*50;  // ↳ Ware, Katalogeintrag und Zeile, sechs Zeilen zu 46 Punkten bis 546 (vorher fünf zu 50 bis 524).
            Box(168,y,657,46,i%2==0?new("edf0e7"):new("f4f3e9"),11);  // ↳ Hintergrund im Wechsel.
            Icon(k,203,y+23,38);  // ↳ Symbol der Ware.
            T(good.Name,240,y+15,210,18,Ink);  // ↳ Name der Ware.
            T($"{Valley.ShelfLife(k)} Tage haltbar",240,y+34,210,14,Fade);  // ↳ Haltbarkeit ab Herstellung.
            for(int q=0;q<3;q++)T($"{Valley.Content.Quality[q]}  {V.FreeIngredient(k,q)}",470+q*120,y+24,112,17,V.FreeIngredient(k,q)>0?Ink:Fade,right:true);  // ↳ Freie Menge je Güte.
        }  // ↳ Ende der Waren.
        Box(168,556,657,96,new("f4eddd"),11);  // ↳ Rahmen der Erläuterung, drei Zeilen unter der sechsten Ware.
        Hint($"Eine Portion Wolle ergibt {Pasture.YarnPerWool} Stränge Garn. Ein Frischkäse braucht {Pasture.MilkPerCheese} Liter Ziegenmilch einer Güte, Lab und Salz kosten {Euro.Show(Pasture.CheeseCost)}. "+  // ↳ Rezepte für Garn und Käse.
            $"Ein Liter Ziegenmilch ergibt {Pasture.JarsPerLitre} Gläser Joghurt, Kultur und Glas kosten {Euro.Show(Pasture.YogurtCost)} je Glas.",185,580,620,Ink,17,23);  // ↳ Und für Joghurt, der wie der Käse nur aus Ziegenmilch entsteht.
        Box(168,662,657,104,new("e4eee6"),11);  // ↳ Hinweisfeld mit Abnehmern.
        Hint(free?"Kuhmilch verkaufst du frisch an Café und Gasthaus. Das Café nimmt auch Ziegenmilch und Joghurt, das Gasthaus Käse. Der Wochenmarkt nimmt Wolle, Garn, Käse und Joghurt, Wolle und Garn vor allem im Herbst und Winter.":  // ↳ Wer die Waren kauft, wie in den Wünschen der Abnehmer, mit der Kuhmilch (BP-051.03).
            "Deine Figur ist unterwegs. Schließe das Fenster, damit die Arbeit weitergeht.",185,686,620,Ink,17,23);  // ↳ Wo die Arbeit geschieht.

        // Rechte Karte: Spinnen, Käsen und Joghurt mit der besten freien Güte.
        Box(851,188,581,578,Pine,18);  // ↳ Dunkle Karte wie im Hühnerstall.
        T("Im Landhaus",876,222,302,26,Milk,false,true);  // ↳ Überschrift.
        int wool=Best("wolle",1),milk=Best("milch",Pasture.MilkPerCheese),cup=Best("milch",1);  // ↳ Güte der nächsten Verarbeitung oder -1, Joghurt braucht nur einen Liter.
        HerdQuote Ask(string tool,int grade,int units)=>V.PreviewHerding(V.Home.Id,tool,"",Math.Max(0,grade),units);  // ↳ Vorschau im Landhaus.
        string? Block(HerdQuote q,int grade,string none)=>grade<0?none:q.Ok?null:q.Problem;  // ↳ Grund aus dem Kern oder fehlende Zutat.
        // Genau eine Haupthandlung: zuerst die haltbare Wolle spinnen, sonst die frische Milch verkäsen, sonst einen einzelnen Liter als Joghurt ansetzen.
        string lead=wool>=0&&Ask("pas_spin",wool,1).Ok?"Wolle spinnen 1":milk>=0&&Ask("pas_cheese",milk,1).Ok?"Frischkäse 1":cup>=0&&Ask("pas_yogurt",cup,1).Ok?"Joghurt 1":"";  // ↳ Name der hervorgehobenen Bedienfläche.
        Icon("garn",900,290,46);  // ↳ Spinnen.
        T("Wolle spinnen",937,278,450,19,Milk);  // ↳ Bezeichnung.
        T(wool<0?"Keine freie Wolle im Haus":$"Güte {Valley.Content.Quality[wool]}   ·   {FreePortions(V.FreeIngredient("wolle",wool))}",937,303,450,16,Sub);  // ↳ Freie Wolle dieser Güte, eine Portion in der Einzahl.
        for(int u=1;u<=Pasture.MaxSpin;u++){  // ↳ Eine oder zwei Portionen.
            int units=u;var q=Ask("pas_spin",wool,units);  // ↳ Vorschau dieser Menge.
            Button(876+(u-1)*274,330,257,45,$"{units} {(units==1?"Portion":"Portionen")}   ·   {units*Pasture.YarnPerWool} Stränge",()=>Work("pas_spin",wool,units),  // ↳ Spinnen vormerken.
                blocked:Block(q,wool,"Schere zuerst ein Schaf."),primary:lead==$"Wolle spinnen {units}",dark:true,size:16,control:$"Wolle spinnen {units}");  // ↳ Grund aus dem Kern.
        }  // ↳ Ende der Mengen.
        DrawLine(new(876,404),new(1407,404),Slate,2);  // ↳ Trennlinie.
        Icon("kaese",900,446,46);  // ↳ Käsen.
        T("Frischkäse herstellen",937,434,450,19,Milk);  // ↳ Bezeichnung.
        T(milk<0?$"Keine {Pasture.MilkPerCheese} Liter freie Milch einer Güte":$"Güte {Valley.Content.Quality[milk]}   ·   {V.FreeIngredient("milch",milk)} l frei",937,459,450,16,Sub);  // ↳ Zutat.
        for(int u=1;u<=2;u++){  // ↳ Ein oder zwei Käse.
            int units=u;var q=Ask("pas_cheese",milk,units);  // ↳ Vorschau dieser Menge.
            Button(876+(u-1)*274,486,257,45,$"{units} Käse   ·   {Euro.Show(Pasture.CheeseCost*units)}",()=>Work("pas_cheese",milk,units),  // ↳ Käsen vormerken.
                blocked:Block(q,milk,"Melke zuerst eine Ziege."),primary:lead==$"Frischkäse {units}",dark:true,size:16,control:$"Frischkäse {units}");  // ↳ Grund aus dem Kern.
        }  // ↳ Ende der Mengen.
        DrawLine(new(876,560),new(1407,560),Slate,2);  // ↳ Trennlinie.
        Icon("joghurt",900,602,46);  // ↳ Joghurt ansetzen.
        T("Joghurt ansetzen",937,590,450,19,Milk);  // ↳ Bezeichnung.
        T(cup<0?"Kein Liter freie Milch im Haus":$"Güte {Valley.Content.Quality[cup]}   ·   {V.FreeIngredient("milch",cup)} l frei",937,615,450,16,Sub);  // ↳ Zutat.
        for(int u=1;u<=Pasture.MaxYogurt;u++){  // ↳ Ein oder zwei Liter.
            int litres=u;var q=Ask("pas_yogurt",cup,litres);  // ↳ Vorschau dieser Menge.
            Button(876+(u-1)*274,642,257,45,$"{litres} l   ·   {litres*Pasture.JarsPerLitre} Gläser   ·   {Euro.Show(Pasture.YogurtCost*litres*Pasture.JarsPerLitre)}",()=>Work("pas_yogurt",cup,litres),  // ↳ Joghurt vormerken.
                blocked:Block(q,cup,"Melke zuerst eine Ziege."),primary:lead==$"Joghurt {litres}",dark:true,size:16,control:$"Joghurt {litres}");  // ↳ Grund aus dem Kern.
        }  // ↳ Ende der Mengen.
        LinkButton(876,712,250,44,"Handel öffnen",()=>App.Open("shop"),false,true,true,16,"Handel öffnen");  // ↳ Zum Verkauf.
    }  // ↳ Ende von FoldProducts
}  // ↳ Ende von Hud
