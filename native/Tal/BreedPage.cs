using Bloom;  // ↳ Euro und Maße für Preise und Mengen
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-051.03 · Seite „Rassen“ im Hühnerstall und im Offenstall. Links die kaufbaren Tiere im Vergleich und das Wesen des
// ganzen Stalls, rechts der Steckbrief aus rasse.json mit der Wirkung im Spiel und dem Kauf der gewählten Rasse.
// Werte, Preise und Sperrgründe kommen aus dem Kern (Flock.Hens, Pasture.Offers, PoultryCheck, PreviewHerding).
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Rassenseiten
{  // ↳ Beginn von Hud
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

    // Kopf der Vergleichsliste. Die Spalten beginnen bei 236, 470 und 590, die Zahl im Stall steht rechtsbündig bis 812.
    void BreedHead(string unit,string yield)  // ↳ Zeichnet Überschrift, Bezugsgröße und Spaltennamen
    {  // ↳ Beginn von BreedHead
        T("Rassen im Vergleich",168,215,300,26,Ink,false,true);  // ↳ Überschrift wie „Bestand“ auf der ersten Seite
        T(unit,480,216,345,17,Fade,right:true);  // ↳ Alle Mengen gelten für ein einzelnes Tier und eine Nacht oder einen Tag
        T("RASSE",236,252,220,13,Fade);  // ↳ Spaltenname
        T("FUTTER",470,252,110,13,Fade);  // ↳ Spaltenname der Futtermenge
        T(yield,590,252,120,13,Fade);  // ↳ Spaltenname des Ertrags
        T("IM STALL",712,252,100,13,Fade,right:true);  // ↳ Spaltenname der Tiere dieser Rasse im Stall
    }  // ↳ Ende von BreedHead

    // Eine wählbare Zeile der Vergleichsliste mit Bild, Namen, Preis und den Vergleichswerten.
    void BreedRow(int i,string icon,string name,string price,string feed,string yield,int held,bool picked,Action pick)  // ↳ Zeichnet eine Zeile
    {  // ↳ Beginn von BreedRow
        float y=268+i*64;  // ↳ Drei Zeilen enden über dem Kasten zum Stall
        var ink=RowFace(new(168,y,657,58),"Rasse "+name,pick,picked,tip:"Steckbrief und Kauf rechts");  // ↳ Wählt die Rasse für den Steckbrief
        Icon(icon,201,y+29,40);  // ↳ Bild der Art
        T(name,236,y+19,226,18,ink,false,true);  // ↳ Name der Rasse
        T(price,236,y+41,226,14,Fade);  // ↳ Kaufpreis
        T(feed,470,y+29,110,17,ink);  // ↳ Futter je Tier
        T(yield,590,y+29,120,17,ink);  // ↳ Legetakt oder Erzeugnis
        T(held==0?"–":held==1?"1 Tier":$"{held} Tiere",712,y+29,100,17,ink,right:true);  // ↳ Tiere dieser Rasse in diesem Stall
    }  // ↳ Ende von BreedRow

    // Wesen des ganzen Stalls, wie es die Nacht rechnet: Ruhe und Härte der empfindlichsten Rasse, Nässe der anfälligsten.
    void BreedMix(int count,(int Calm,int Hardy,int Wet) mix,string lack)  // ↳ Zeichnet den Kasten unter der Liste
    {  // ↳ Beginn von BreedMix
        Box(168,476,657,140,new("f4eddd"),11);  // ↳ Heller Kasten wie der Hofbedarf auf der ersten Seite
        T("DIESER STALL",185,498,300,14,Fade);  // ↳ Überschrift des Kastens
        T(count==0?"Noch keine Tiere":count==1?"1 Tier":$"{count} Tiere",500,498,308,14,Fade,right:true);  // ↳ Wie viele Tiere die Mischung bilden
        void Value(float x,string label,string value)  // ↳ Eine Kennzahl im Kasten
        {  // ↳ Beginn von Value
            T(label,x,525,200,13,Fade);  // ↳ Bezeichnung
            T(value,x,551,200,20,Ink,false,true);  // ↳ Wert
        }  // ↳ Ende von Value
        Value(185,"OHNE PFLEGE BIS",$"{Flock.PlainCap+mix.Calm} %");  // ↳ Grenze des Wohlbefindens ohne Pflege
        Value(405,lack,$"−{Flock.LackLoss-mix.Hardy} Punkte");  // ↳ Verlust einer Nacht ohne Futter oder Wasser
        Value(625,"REGEN UND SCHNEE",mix.Wet==0?"ohne Folgen":$"−{mix.Wet} Punkte");  // ↳ Verlust an nassen Tagen
        Hint("Ruhe und Härte zählen nur, wenn alle Tiere sie mitbringen. Nässe trifft den ganzen Stall schon bei einem Tier.",185,580,620,Ink,15,19);  // ↳ Erklärt die Mischung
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
            foreach(var row in Rows(text,417,16)){T(row,990,y,417,16,Milk);y+=21;}  // ↳ Text mit Umbruch, höchstens 90 Zeichen je Angabe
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
        BreedHead("Je Tier und Nacht","LEGT EIER");  // ↳ Spalten für Hühner
        for(int i=0;i<hens.Length;i++){  // ↳ Eine Zeile je Hühnerrasse
            var h=hens[i];int held=f.Birds.Count(b=>(b.Breed??"")==h.Key);  // ↳ Tiere dieser Rasse, Küken eingeschlossen
            BreedRow(i,"hen",h.Name,$"Henne {Euro.Show(h.Price)}   ·   Hahn {Euro.Show(h.Male)}",$"{h.Ration} g",$"{h.Lay} von {h.Lay+h.Rest} Tagen",held,h==pick,()=>coopBreed=h.Key);  // ↳ Vergleichswerte aus dem Profil
        }  // ↳ Ende von Zählschleife
        BreedMix(f.Birds.Count,f.Temper,"MANGELNACHT");  // ↳ Wesen dieses Stalls
        Box(168,632,657,66,new("e4eee6"),11);  // ↳ Hinweisfeld wie auf der ersten Seite
        Hint("Küken werden reinrassig, wenn Henne und Hahn derselben Rasse angehören. Sonst schlüpft ein Haushuhn.",185,653,620,Ink,17,23);  // ↳ Nachzucht nach PureBreed im Kern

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

    // Seite „Rassen“ im Offenstall: Hausschaf, Hausziege und die Rassen aus rasse.json mit Kauf der gewählten Rasse.
    void FoldBreedPage(Site stall,Herd herd)  // ↳ Zeichnet unter Kopfzeile und Reitern des Offenstalls
    {  // ↳ Beginn von FoldBreedPage
        var offers=Pasture.Offers;  // ↳ Arten zuerst, dann Rassen in Katalogfolge
        static string Key(AnimalProfile p)=>p.Breed??p.Key;  // ↳ Kaufschlüssel wie im Kern: Art oder Rasse
        var pick=Array.Find(offers,p=>Key(p)==foldBreed)??offers[0];  // ↳ Eine unbekannte Auswahl fällt auf die erste Zeile zurück
        var plain=Pasture.Profile(pick.Key);  // ↳ Hofform derselben Art als Maßstab
        string Yield(AnimalProfile p)=>p.Product=="milch"?$"{Measures.Show(p.Daily/(decimal)Pasture.MilkUnit,Unit.Litre)} Milch":$"{p.Daily} g Wolle";  // ↳ Erzeugnis am Tag
        BreedHead("Je Tier und Tag","ERTRAG");  // ↳ Spalten für Weidetiere
        for(int i=0;i<offers.Length;i++){  // ↳ Eine Zeile je Art und Rasse
            var p=offers[i];int held=herd.Animals.Count(a=>a.Kind==p.Key&&a.Breed==p.Breed);  // ↳ Tiere genau dieser Zeile
            BreedRow(i,p.Key,p.Name,$"{p.Female}   ·   {Euro.Show(p.Price)}",Pasture.Weight(p.Feed),Yield(p),held,p==pick,()=>foldBreed=Key(p));  // ↳ Vergleichswerte aus dem Profil
        }  // ↳ Ende von Zählschleife
        BreedMix(herd.Animals.Count,herd.Temper,"MANGELTAG");  // ↳ Wesen dieser Tiergruppe
        Box(168,632,657,66,new("e4eee6"),11);  // ↳ Hinweisfeld wie auf der ersten Seite
        Hint("Jede Rasse gibt das Erzeugnis ihrer Art. Futter, Wasser, Wintermilch und Wesen unterscheiden sich.",185,653,620,Ink,17,23);  // ↳ Was eine Rasse ändert

        var play=new List<string>{  // ↳ Wirkung der gewählten Rasse im Offenstall
            $"Frisst {Pasture.Weight(pick.Feed)} Gras oder Heu am Tag"+(pick==plain?"":$"   ·   {plain.Name} {Pasture.Weight(plain.Feed)}"),  // ↳ Futter je Tag
            $"Trinkt {pick.Water} l und gibt {Pasture.Weight(pick.Dung)} Mist am Tag",  // ↳ Wasser und Mist
            pick.Product=="milch"?$"Gibt bis {Yield(pick)} am Tag, im Winter {pick.Winter} %"+(pick==plain?"":$"   ·   {plain.Name} {plain.Winter} %"):$"Bildet {Yield(pick)} am Tag für die Schur"};  // ↳ Erzeugnis und Wintermilch
        play.AddRange(TemperLines(pick.Calm,pick.Hardy,pick.Wet,"Ein Mangeltag"));  // ↳ Wesen der Rasse
        BreedSheet(pick.Name,pick.Breed is {} breed?Valley.Library.Breeds[breed].Spec:null,  // ↳ Steckbrief rechts, Rassen stehen sicher im Katalog
            pick.Product=="milch"?"Hausziegen sind die Milchziegen ohne Rassestandard. An ihnen messen sich die Ziegenrassen.":"Hausschafe sind die Mutterschafe ohne Rassestandard. An ihnen messen sich die Schafrassen.",[..play]);  // ↳ Hofform ohne Profil
        var quote=V.PreviewHerding(stall.Id,"pas_buy",Key(pick));  // ↳ Dieselbe Vorschau wie beim Kauf
        Button(876,692,531,49,$"{pick.Female} kaufen   ·   {Euro.Show(pick.Price)}",()=>{if(App.Act(V.Herding(stall.Id,"pas_buy",Key(pick)))){foldGive=0;App.Open("");}},  // ↳ Vormerken und das Fenster schließen, damit die Figur losgeht
            blocked:quote.Ok?null:quote.Problem,primary:herd.Animals.Count==0,dark:true,size:17,control:"Tier dieser Rasse kaufen",advice:$"Kauft ein Tier der Rasse {pick.Name}.");  // ↳ Grund aus dem Kern
    }  // ↳ Ende von FoldBreedPage
}  // ↳ Ende von Hud
