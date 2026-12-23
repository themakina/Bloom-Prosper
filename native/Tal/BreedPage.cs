using Bloom;  // ↳ Euro und Maße für Preise und Mengen
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-051.03 · Seite „Rassen“ im Hühnerstall und im Offenstall. Links die kaufbaren Tiere im Vergleich und das Wesen des
// ganzen Stalls, rechts der Steckbrief aus rasse.json mit der Wirkung im Spiel und dem Kauf der gewählten Rasse.
// Der Offenstall zeigt je Reiter eine Tierart, damit Wolle und Milch nicht in derselben Spalte stehen.
// Werte, Preise und Sperrgründe kommen aus dem Kern (Flock.Hens, Pasture.Offers, PoultryCheck, PreviewHerding).
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Rassenseiten
{  // ↳ Beginn von Hud
    internal const int BreedRows=5;  // ↳ Platz der Vergleichsliste: fünf Hühner oder die Tiere einer Weidetierart
    bool coopBreeds,foldBreeds;  // ↳ Zeigt im Hühnerstall oder im Offenstall die Seite „Rassen“ statt der Tiere
    string coopBreed="",foldBreed="";  // ↳ Gewählte Zeile: im Hühnerstall leer für das Haushuhn, im Offenstall leer für die erste Zeile
    internal bool CoopBreedsShown=>coopBreeds;  // ↳ Für die Proben: Ist im Hühnerstall die Seite „Rassen“ offen?
    internal bool FoldBreedsShown=>foldBreeds;  // ↳ Für die Proben: Ist im Offenstall die Seite „Rassen“ offen?
    internal string BreedPicked(bool coop)=>coop?coopBreed:foldBreed;  // ↳ Für die Proben: gewählter Schlüssel der Seite
    internal void PickBreed(bool coop,string key){if(coop)coopBreed=key;else foldBreed=key;}  // ↳ Für die Proben: setzt die Auswahl wie ein Klick in der Liste
    internal float BreedSheetBottom{get;private set;}  // ↳ Für die Proben: Unterkante der letzten Zeile im Steckbrief, die Kaufknöpfe beginnen bei 692

    // Weg aus dem Hofatlas: öffnet im ersten eigenen Stall der Art die Seite „Rassen“ mit dieser Rasse, ohne Stall die Bauplanung.
    void ShowBreed(AnimalBreed line)  // ↳ Wird aus der Karte einer Rasse aufgerufen
    {  // ↳ Beginn von ShowBreed
        bool hen=line.Species=="huhn";string kind=hen?"coop":Pasture.Kind;  // ↳ Hühnerstall oder Offenstall
        var stall=S.Sites.Where(b=>b.Kind==kind&&b.Owner==0).OrderBy(b=>b.Id).FirstOrDefault();  // ↳ Der erste eigene Stall dieser Art
        if(stall==null){App.StartBuilding(kind);App.RefreshSite();return;}  // ↳ Ohne Stall beginnt die Planung wie bei „Küche planen“
        App.Open("flock");App.Selected=stall.Id;  // ↳ Dasselbe Fenster wie über die Hofübersicht, der Wechsel setzt die Seiten zurück
        if(hen){coopBreed=line.Key;coopBreeds=true;}  // ↳ Danach die Seite „Rassen“ mit der Rasse wählen
        else{foldBreed=line.Key;foldBreeds=true;foldSite=stall.Id;}  // ↳ Der Offenstall gilt als schon gezeigt und behält die Seite
    }  // ↳ Ende von ShowBreed

    // Kopf der Vergleichsliste. Die Spalten beginnen bei 236, 540 und 614, die Zahl im Stall steht rechtsbündig bis 812.
    // Die Namensspalte fasst auch „Graue Gehörnte Heidschnucke“. unitEnd ist das rechte Ende der Bezugsgröße,
    // im Offenstall stehen rechts davon die Reiter der Tierarten.
    void BreedHead(string unit,string yield,float unitEnd)  // ↳ Zeichnet Überschrift, Bezugsgröße und Spaltennamen
    {  // ↳ Beginn von BreedHead
        T("Rassen im Vergleich",168,215,300,26,Ink,false,true);  // ↳ Überschrift wie „Bestand“ auf der ersten Seite
        T(unit,unitEnd-160,216,160,17,Fade,right:true);  // ↳ Alle Mengen gelten für ein einzelnes Tier und eine Nacht oder einen Tag
        T("RASSE",236,252,220,13,Fade);  // ↳ Spaltenname
        T("FUTTER",540,252,64,13,Fade);  // ↳ Spaltenname der Futtermenge
        T(yield,614,252,120,13,Fade);  // ↳ Spaltenname des Ertrags
        T("IM STALL",742,252,70,13,Fade,right:true);  // ↳ Spaltenname der Tiere dieser Rasse im Stall
    }  // ↳ Ende von BreedHead

    // Eine wählbare Zeile der Vergleichsliste mit Bild, Namen, Preis und den Vergleichswerten.
    void BreedRow(int i,string icon,string name,string price,string feed,string yield,int held,bool picked,Action pick)  // ↳ Zeichnet eine Zeile
    {  // ↳ Beginn von BreedRow
        float y=268+i*54;  // ↳ Fünf Zeilen zu 48 Pixeln enden bei 532 über dem Kasten zum Stall
        var ink=RowFace(new(168,y,657,48),"Rasse "+name,pick,picked,tip:"Steckbrief und Kauf rechts");  // ↳ Wählt die Rasse für den Steckbrief
        Icon(icon,201,y+24,40);  // ↳ Bild der Art
        T(name,236,y+15,296,18,ink,false,true);  // ↳ Name der Rasse
        T(price,236,y+34,296,14,Fade);  // ↳ Kaufpreis
        T(feed,540,y+24,64,17,ink);  // ↳ Futter je Tier
        T(yield,614,y+24,120,17,ink);  // ↳ Legetakt oder Erzeugnis
        T(held==0?"–":held==1?"1 Tier":$"{held} Tiere",742,y+24,70,17,ink,right:true);  // ↳ Tiere dieser Rasse in diesem Stall
    }  // ↳ Ende von BreedRow

    // Wesen des ganzen Stalls, wie es die Nacht rechnet: Ruhe und Härte der empfindlichsten Rasse, Nässe der anfälligsten.
    void BreedMix(int count,(int Calm,int Hardy,int Wet) mix,string lack)  // ↳ Zeichnet den Kasten unter der Liste
    {  // ↳ Beginn von BreedMix
        Box(168,544,657,140,new("f4eddd"),11);  // ↳ Heller Kasten wie der Hofbedarf auf der ersten Seite, unter fünf Zeilen
        T("DIESER STALL",185,566,300,14,Fade);  // ↳ Überschrift des Kastens
        T(count==0?"Noch keine Tiere":count==1?"1 Tier":$"{count} Tiere",500,566,308,14,Fade,right:true);  // ↳ Wie viele Tiere die Mischung bilden
        void Value(float x,string label,string value)  // ↳ Eine Kennzahl im Kasten
        {  // ↳ Beginn von Value
            T(label,x,593,200,13,Fade);  // ↳ Bezeichnung
            T(value,x,619,200,20,Ink,false,true);  // ↳ Wert
        }  // ↳ Ende von Value
        Value(185,"OHNE PFLEGE BIS",$"{Flock.PlainCap+mix.Calm} %");  // ↳ Grenze des Wohlbefindens ohne Pflege
        Value(405,lack,$"−{Flock.LackLoss-mix.Hardy} Punkte");  // ↳ Verlust einer Nacht ohne Futter oder Wasser
        Value(625,"REGEN UND SCHNEE",mix.Wet==0?"ohne Folgen":$"−{mix.Wet} Punkte");  // ↳ Verlust an nassen Tagen
        Hint("Ruhe und Härte zählen nur, wenn alle Tiere sie mitbringen. Nässe trifft den ganzen Stall schon bei einem Tier.",185,648,620,Ink,15,19);  // ↳ Erklärt die Mischung
    }  // ↳ Ende von BreedMix

    // Rechte Karte: Steckbrief aus rasse.json, ohne Rassenprofil ein Satz zur Hofform. Darunter die Wirkung im Spiel.
    void BreedSheet(string name,BreedSpec? spec,string plain,string[] play)  // ↳ Zeichnet Steckbrief und Wirkung
    {  // ↳ Beginn von BreedSheet
        Box(851,188,581,578,Pine,18);  // ↳ Dunkle Karte wie bei Versorgung und Ausstattung
        T(name,876,222,531,26,Milk,false,true);  // ↳ Name der gewählten Rasse
        float y=266;  // ↳ Mitte der ersten Zeile
        void Fact(string label,string text)  // ↳ Ein Absatz mit Bezeichnung links und Text rechts
        {  // ↳ Beginn von Fact
            T(label,876,y,110,13,Mint);  // ↳ Bezeichnung in der Farbe der Kartenköpfe
            var (lines,shown)=Flow(text,417,16);foreach(var line in lines){T(line,990,y,417,shown,Milk,exact:true);y+=21;}  // ↳ Text mit Umbruch in einem Grad, höchstens 90 Zeichen je Angabe
            y+=8;  // ↳ Abstand zum nächsten Absatz
        }  // ↳ Ende von Fact
        if(spec is {} s){Fact("HERKUNFT",s.Origin);Fact("ABSTAMMUNG",s.Lineage);Fact("WESEN",s.Temper);Fact("KLIMA",s.Climate);Fact("LEISTUNG",s.Range);}  // ↳ Fünf Angaben aus dem Katalog
        else Fact("HOFFORM",plain);  // ↳ Die Hofform hat keinen Rassestandard
        DrawLine(new(876,y),new(1407,y),Slate,2);  // ↳ Trennt Steckbrief und Wirkung
        T("IM SPIEL",876,y+24,300,13,Mint);  // ↳ Überschrift der Wirkung
        y+=49;  // ↳ Erste Zeile der Wirkung
        foreach(var line in play){T(line,876,y,531,16,Milk);y+=23;}  // ↳ Eine Zeile je Wirkung
        BreedSheetBottom=y-23+11;  // ↳ Mitte der letzten Zeile plus halbe Zeilenhöhe
    }  // ↳ Ende von BreedSheet

    // Wirkung von Härte, Ruhe und Nässe im Spiel, gleich für Hühner und Weidetiere.
    static IEnumerable<string> TemperLines(int calm,int hardy,int wet,string lack)  // ↳ Liefert nur die Werte, die von der Hofform abweichen
    {  // ↳ Beginn von TemperLines
        if(hardy>0)yield return $"{lack} kostet {Flock.LackLoss-hardy} statt {Flock.LackLoss} Punkte Wohlbefinden";  // ↳ Härte mildert den Mangel
        if(calm>0)yield return $"Ohne Pflege hält das Wohlbefinden bis {Flock.PlainCap+calm} statt {Flock.PlainCap} %";  // ↳ Ruhe hebt die Grenze
        if(wet>0)yield return $"Regen und Schnee kosten {wet} Punkte Wohlbefinden";  // ↳ Nässe kostet an nassen Tagen
    }  // ↳ Ende von TemperLines

    // Seite „Rassen“ im Hühnerstall: Haushuhn und Hühnerrassen, Kauf von Henne und Hahn der gewählten Rasse.
    void CoopBreedPage(Site coop,Flock f)  // ↳ Zeichnet unter Kopfzeile und Reitern des Stallfensters
    {  // ↳ Beginn von CoopBreedPage
        var hens=Flock.Hens;var house=Flock.House;  // ↳ Haushuhn zuerst, dann die Rassen in Katalogfolge
        var pick=Array.Find(hens,h=>h.Key==coopBreed)??house;  // ↳ Eine unbekannte Auswahl fällt auf das Haushuhn zurück
        BreedHead("Je Tier und Nacht","LEGT EIER",825);  // ↳ Spalten für Hühner, die Bezugsgröße steht rechts im Kopf
        for(int i=0;i<hens.Length;i++){  // ↳ Eine Zeile je Hühnerrasse
            var h=hens[i];int held=f.Birds.Count(b=>(b.Breed??"")==h.Key);  // ↳ Tiere dieser Rasse, Küken eingeschlossen
            BreedRow(i,"hen",h.Name,$"Henne {Euro.Show(h.Price)}   ·   Hahn {Euro.Show(h.Male)}",$"{h.Ration} g",$"{h.Lay} von {h.Lay+h.Rest} Tagen",held,h==pick,()=>coopBreed=h.Key);  // ↳ Vergleichswerte aus dem Profil
        }  // ↳ Ende von Zählschleife
        BreedMix(f.Birds.Count,f.Temper,"MANGELNACHT");  // ↳ Wesen dieses Stalls
        Box(168,700,657,66,new("e4eee6"),11);  // ↳ Hinweisfeld wie auf der ersten Seite, endet mit dem Steckbrief bei 766
        Hint("Küken werden reinrassig, wenn Henne und Hahn derselben Rasse angehören. Sonst schlüpft ein Haushuhn.",185,721,620,Ink,17,23);  // ↳ Nachzucht nach PureBreed im Kern

        var play=new List<string>{  // ↳ Wirkung der gewählten Rasse im Stall
            $"Frisst {pick.Ration} g Weizen je Nacht"+(pick==house?"":$"   ·   Haushuhn {house.Ration} g"),  // ↳ Ration je Tier
            $"Legt an {pick.Lay} von {pick.Lay+pick.Rest} Tagen ein Ei"+(pick==house?"":$"   ·   Haushuhn {house.Lay} von {house.Lay+house.Rest}")};  // ↳ Legetakt
        play.AddRange(TemperLines(pick.Calm,pick.Hardy,pick.Wet,"Eine Mangelnacht"));  // ↳ Wesen der Rasse
        BreedSheet(pick.Name,Valley.Library.Breeds.GetValueOrDefault(pick.Key)?.Spec,"Haushühner gibt es auf jedem Hof. Sie sind der Maßstab, an dem sich die Rassen messen.",[..play]);  // ↳ Steckbrief rechts

        void Buy(string action)  // ↳ Merkt den Kauf vor und schließt das Fenster wie die übrigen Stallgänge
        {  // ↳ Beginn von Buy
            if(App.Act(V.Poultry(coop.Id,action,pick.Key)))App.Open("");  // ↳ Der Kern prüft Rasse, Platz, Hahn und Kasse noch einmal
        }  // ↳ Ende von Buy
        string? Block(string action)=>V.PoultryCheck(coop.Id,action,pick.Key) is {Ok:false} no?no.Message:null;  // ↳ Sperrgrund aus dem Kern
        Button(876,692,257,49,$"Henne kaufen   ·   {Euro.Show(pick.Price)}",()=>Buy("hen"),blocked:Block("hen"),primary:f.Birds.Count==0,dark:true,size:17,  // ↳ Henne der gewählten Rasse
            control:"Henne dieser Rasse kaufen",advice:$"Kauft eine Henne der Rasse {pick.Name}.");  // ↳ Kennung und Erklärung
        Button(1150,692,257,49,$"Hahn kaufen   ·   {Euro.Show(pick.Male)}",()=>Buy("rooster"),blocked:Block("rooster"),dark:true,size:17,  // ↳ Hahn der gewählten Rasse
            control:"Hahn dieser Rasse kaufen",advice:$"Kauft einen Hahn der Rasse {pick.Name}. Ein Stall hält einen Hahn.");  // ↳ Kennung und Erklärung
    }  // ↳ Ende von CoopBreedPage

    // Unterzeile einer Weidetierzeile auf der Seite „Rassen“: Rufname des Tiers und Preis. Heißt das Tier wie seine Rasse, etwa
    // „Merinolandschaf“, steht der Rufname der Hofform, sonst stünde der Name der Zeile darunter ein zweites Mal (BP-051.03).
    internal static string GrazerLine(AnimalProfile p)=>$"{(p.Female==p.Name?Pasture.Profile(p.Key).Female:p.Female)}   ·   {Euro.Show(p.Price)}";  // ↳ Für FoldBreedPage und die Rassenprobe.

    // Beschriftung des Reiters einer Weidetierart. Eine Art ohne eigenen Eintrag trägt den Namen ihrer Hofform.
    internal static string Kinds(AnimalProfile kind)=>kind.Key switch{"schaf"=>"Schafe","ziege"=>"Ziegen","rind"=>"Rinder",_=>kind.Name};  // ↳ Mehrzahl der Art für die Reiter, seit BP-051.03 mit den Rindern

    // Seite „Rassen“ im Offenstall: je Reiter eine Art mit ihrer Hofform und den Rassen aus rasse.json, Kauf der gewählten Zeile.
    // Der Reiter folgt der Auswahl, ein Klick auf eine andere Art wählt deren Hofform.
    void FoldBreedPage(Site stall,Herd herd)  // ↳ Zeichnet unter Kopfzeile und Reitern des Offenstalls
    {  // ↳ Beginn von FoldBreedPage
        var offers=Pasture.Offers;  // ↳ Je Art die Hofform, dann ihre Rassen in Katalogfolge
        static string Key(AnimalProfile p)=>p.Breed??p.Key;  // ↳ Kaufschlüssel wie im Kern: Art oder Rasse
        var pick=Array.Find(offers,p=>Key(p)==foldBreed)??offers[0];  // ↳ Eine unbekannte Auswahl fällt auf die erste Zeile zurück
        var plain=Pasture.Profile(pick.Key);  // ↳ Hofform derselben Art als Maßstab
        var shown=Array.FindAll(offers,p=>p.Key==pick.Key);  // ↳ Nur die Art der Auswahl, damit Wolle und Milch nicht in einer Spalte stehen
        string Yield(AnimalProfile p)=>Pasture.Dairy(p.Key)?$"{Measures.Show(p.Daily/(decimal)Pasture.MilkUnit,Unit.Litre)} Milch":$"{p.Daily} g Wolle";  // ↳ Erzeugnis am Tag, Ziegen und Kühe geben Milch
        // Reiter zu 84 Pixeln mit 6 Pixeln Abstand enden bei 825. Bei drei Arten beginnen sie bei 561, links davon bleibt Platz
        // für Überschrift und Bezugsgröße. Mit 94 Pixeln lag „Je Tier und Tag“ auf „Rassen im Vergleich“ (BP-051.03).
        float tab=831-Pasture.Profiles.Length*90;  // ↳ Linke Kante des ersten Reiters
        BreedHead("Je Tier und Tag","ERTRAG",tab-12);  // ↳ Spalten für Weidetiere, die Bezugsgröße steht links der Reiter
        foreach(var kind in Pasture.Profiles){  // ↳ Ein Reiter je Weidetierart
            string label=Kinds(kind);bool on=kind.Key==pick.Key;  // ↳ Beschriftung und Zustand des Reiters
            TabButton(tab,196,84,38,label,()=>{if(!on)foldBreed=kind.Key;},on,size:16,control:"Rassen "+label,  // ↳ Wählt die Hofform der Art, eine Rasse derselben Art bleibt gewählt
                advice:$"{kind.Name} und die Rassen dieser Art im Vergleich.");  // ↳ Erklärung am Zeiger
            tab+=90;  // ↳ Nächster Reiter rechts daneben
        }  // ↳ Ende der Reiter
        for(int i=0;i<shown.Length;i++){  // ↳ Eine Zeile je Rasse der gewählten Art, höchstens BreedRows
            var p=shown[i];int held=herd.Animals.Count(a=>a.Kind==p.Key&&a.Breed==p.Breed);  // ↳ Tiere genau dieser Zeile
            BreedRow(i,p.Key,p.Name,GrazerLine(p),Pasture.Weight(p.Feed),Yield(p),held,p==pick,()=>foldBreed=Key(p));  // ↳ Vergleichswerte aus dem Profil, darunter Rufname und Preis
        }  // ↳ Ende von Zählschleife
        BreedMix(herd.Animals.Count,herd.Temper,"MANGELTAG");  // ↳ Wesen dieser Tiergruppe über alle Arten
        Box(168,700,657,66,new("e4eee6"),11);  // ↳ Hinweisfeld wie auf der ersten Seite, endet mit dem Steckbrief bei 766
        Hint(pick.Key switch{  // ↳ Was eine Rasse dieser Art ändert
            "rind"=>herd.Valve?"Rinder geben Milch und belegen je zwei Plätze. Futter, Wasser, Milchmenge, Wintermilch und Wesen unterscheiden sich.":  // ↳ Was eine Rinderrasse ändert (BP-051.03)
                "Rinder geben Milch und belegen je zwei Plätze. Baue zuerst auf der Seite Tiere eine Weidetränke.",  // ↳ Ohne Weidetränke zuerst der Weg zum Bau
            "ziege"=>"Jede Ziegenrasse gibt Milch. Futter, Wasser, Milchmenge, Wintermilch und Wesen unterscheiden sich.",  // ↳ Was eine Ziegenrasse ändert
            _=>"Jede Schafrasse gibt Wolle. Futter, Wasser, Mist, Wollmenge und Wesen unterscheiden sich."},185,721,620,Ink,17,23);  // ↳ Was eine Schafrasse ändert

        var play=new List<string>{  // ↳ Wirkung der gewählten Rasse im Offenstall
            $"Frisst {Pasture.Weight(pick.Feed)} Gras oder Heu am Tag"+(pick==plain?"":$"   ·   {plain.Name} {Pasture.Weight(plain.Feed)}"),  // ↳ Futter je Tag
            $"Trinkt {pick.Water} l und gibt {Pasture.Weight(pick.Dung)} Mist am Tag",  // ↳ Wasser und Mist
            Pasture.Dairy(pick.Key)?$"Gibt bis {Yield(pick)} am Tag, im Winter {pick.Winter} %"+(pick==plain?"":$"   ·   {plain.Name} {plain.Winter} %"):$"Bildet {Yield(pick)} am Tag für die Schur"};  // ↳ Erzeugnis und Wintermilch
        if(pick.Room>1)play.Add($"Belegt zwei Plätze und trinkt an heißen Tagen bis {pick.Water+Pasture.Heat(pick)} l");  // ↳ Platz und Höchstbedarf eines Rinds, der die Weidetränke verlangt
        play.AddRange(TemperLines(pick.Calm,pick.Hardy,pick.Wet,"Ein Mangeltag"));  // ↳ Wesen der Rasse
        BreedSheet(pick.Name,pick.Breed is {} breed?Valley.Library.Breeds[breed].Spec:null,pick.Key switch{  // ↳ Steckbrief rechts, Rassen stehen sicher im Katalog
            "rind"=>"Hausrinder sind die Milchkühe ohne Rassestandard. An ihnen messen sich die Rinderrassen.",  // ↳ Hofform der Rinder ohne Profil
            "ziege"=>"Hausziegen sind die Milchziegen ohne Rassestandard. An ihnen messen sich die Ziegenrassen.",  // ↳ Hofform der Ziegen ohne Profil
            _=>"Hausschafe sind die Mutterschafe ohne Rassestandard. An ihnen messen sich die Schafrassen."},[..play]);  // ↳ Hofform der Schafe ohne Profil
        var quote=V.PreviewHerding(stall.Id,"pas_buy",Key(pick));  // ↳ Dieselbe Vorschau wie beim Kauf
        Button(876,692,531,49,$"{pick.Female} kaufen   ·   {Euro.Show(pick.Price)}",()=>{if(App.Act(V.Herding(stall.Id,"pas_buy",Key(pick)))){foldGive=0;App.Open("");}},  // ↳ Vormerken und das Fenster schließen, damit die Figur losgeht
            blocked:quote.Ok?null:quote.Problem,primary:herd.Animals.Count==0,dark:true,size:17,control:"Tier dieser Rasse kaufen",advice:$"Kauft ein Tier der Rasse {pick.Name}.");  // ↳ Grund aus dem Kern
    }  // ↳ Ende von FoldBreedPage
}  // ↳ Ende von Hud
