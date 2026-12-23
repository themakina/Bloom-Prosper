using Bloom;  // ↳ Güten und Waren aus dem gemeinsamen Kern.
using Godot;  // ↳ Zeichenfunktionen der Spielansicht.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// BP-090.05 · Sammelbuch als eigene Seite des Hofbuchs, erreichbar aus der Hofchronik, über die Hofsuche, die Hilfe und die
// Meldung am Abend. Links stehen die sieben Schauklassen der Dorfschau und die Fundstücke der Landkarte, rechts die Kacheln
// des gewählten Abschnitts. Ein Erzeugnis, das schon einmal auf dem Hof entstand, zeigt Bild, Namen, den Tag des ersten Mals
// und die beste Güte. Ein fehlendes zeigt nur den Umriss mit Ort und Jahreszeit, sein Name bleibt bis zum ersten Mal
// verborgen. Alle Angaben kommen aus dem Kern (Valley.AlbumCards, Relics). Das Fenster bucht nichts und ändert nichts.
public partial class Hud  // ↳ Erweitert das Hofbuch um das Sammelbuch.
{  // ↳ Beginn des Sammelbuchs.
    internal const int AlbumTab=12;  // ↳ Seite des Hofbuchs hinter dem Ernteplan.
    const int AlbumColumns=5,AlbumRows=4,AlbumPageSize=AlbumColumns*AlbumRows;  // ↳ Zwanzig Kacheln je Seite, so passt auch der längste Name in eine Zeile.
    const int AlbumShelf=6;  // ↳ Sammlungen der Fundstücke je Seite, eine je Zeile.
    const int AlbumX=481,AlbumW=966,AlbumTop=240;  // ↳ Kachelfeld rechts neben den Abschnitten.
    internal const int AlbumTileW=182,AlbumTileH=122;  // ↳ Maße einer Kachel, die Probe misst Namen und Hinweise daran.
    const int AlbumGap=14,AlbumLine=8;  // ↳ Abstand der Spalten und der Zeilen.
    int albumSection,albumPage;  // ↳ Gewählter Abschnitt und Seite, sie leben nur im Fenster.
    static int AlbumFinds=>AlbumBook.Sections.Count;  // ↳ Die Fundstücke stehen als achter Abschnitt hinter den Schauklassen.
    static string AlbumKey(int section)=>section<AlbumFinds?AlbumBook.Sections[section].Key:AlbumBook.Finds;  // ↳ Schlüssel eines Abschnitts.
    static int AlbumPages(int section)=>section<AlbumFinds?Math.Max(1,(AlbumBook.Sections[section].Items.Length+AlbumPageSize-1)/AlbumPageSize):  // ↳ Seiten einer Schauklasse.
        (Relics.Sets.Length+AlbumShelf-1)/AlbumShelf;  // ↳ Seiten der Fundstücke mit je sechs Sammlungen.
    internal (string Section,int Page,int Pages) AlbumView=>(AlbumKey(albumSection),albumPage,AlbumPages(albumSection));  // ↳ Gezeigter Abschnitt und Seite für die Bedienprobe.
    // Zeilen, in die der Hinweis eines fehlenden Erzeugnisses in der Kachel umbricht. Die Probe verlangt höchstens zwei.
    internal int AlbumHintLines(string text)=>Flow(text,AlbumTileW-16,13).Lines.Count;  // ↳ Derselbe Umbruch wie beim Zeichnen.

    // Öffnet das Sammelbuch beim Abschnitt eines Erzeugnisses oder der Fundstücke und auf der Seite des Erzeugnisses, sonst beim
    // ersten Abschnitt. Wie jede Seite des Hofbuchs pausiert es die Hofansicht.
    internal void OpenAlbum(string? section=null,string? item=null){  // ↳ Aus Hofchronik, Hofsuche, Hilfe und Meldung.
        OpenReview(AlbumTab);  // ↳ Leert ältere Seiten des Hofbuchs und wählt das Sammelbuch.
        int index=AlbumBook.Sections.ToList().FindIndex(c=>c.Key==section);  // ↳ Schauklasse des Abschnitts oder -1.
        albumSection=section==AlbumBook.Finds?AlbumFinds:Math.Max(0,index);  // ↳ Fundstücke, die gewählte Klasse oder die erste.
        int at=albumSection<AlbumFinds&&item!=null?Array.IndexOf(AlbumBook.Sections[albumSection].Items,item):-1;  // ↳ Stelle des Erzeugnisses in seiner Klasse.
        albumPage=Math.Max(0,at)/AlbumPageSize;  // ↳ Seite mit dem Erzeugnis, ohne Erzeugnis die erste.
    }  // ↳ Ende von OpenAlbum
    // Die Meldung am Abend führt zum Erzeugnis in ihrem Titel. Bei mehreren neuen ist es das erste in der Folge des Buchs, das am
    // Tag der Meldung neu war. Die Meldung entsteht nach dem Tageswechsel, darum zählt zuerst der Vortag.
    void OpenAlbum(Bulletin note,string title){  // ↳ Aufruf aus OpenChronicle.
        string[] On(int day)=>[..AlbumBook.Sections.SelectMany(c=>c.Items).Where(k=>V.AlbumOf(k) is {Late:false} e&&e.First==day)];  // ↳ Erzeugnisse, die an diesem Tag zum ersten Mal entstanden.
        var news=On(note.Day-1) is {Length:>0} before?before:On(note.Day);  // ↳ Vortag der Meldung, sonst ihr eigener Tag.
        string? item=Array.Find(news,k=>Product(k)==title)??news.FirstOrDefault();  // ↳ Ein einzelnes neues Erzeugnis steht im Titel.
        OpenAlbum(ShowBook.ClassOf(item)?.Key,item);  // ↳ Ohne Treffer der erste Abschnitt.
    }  // ↳ Ende der Meldung

    // Erklärung einer Kachel am Zeiger und in der Hinweiszeile: Tag, Güte und Herkunft, vor dem ersten Mal nur die Herkunft.
    internal static string AlbumTip(AlbumCard c)=>c.Entry is {} e  // ↳ Bekannt oder noch offen.
        ?$"{c.Name}   ·   {(e.Late?$"spätestens an Tag {e.First}, aus älteren Belegen nachgetragen":$"zum ersten Mal an Tag {e.First}")}   ·   "+  // ↳ Tag des ersten Mals.
            $"{(e.Best<0?"Güte nicht belegt":"beste Güte "+Valley.Content.Quality[e.Best])}   ·   {c.Hint}"  // ↳ Beste Güte und wo das Erzeugnis entsteht.
        :$"Noch nicht auf deinem Hof   ·   {c.Hint}";  // ↳ Ohne Namen, nur Ort und Jahreszeit.
    // Erklärung eines Fundstücks wie auf der Landkarte, gefunden mit dem Tag des Funds.
    string AlbumRelicTip(Relic r)=>V.HasRelic(r.Key)?LandRelicTip(r,true)+(V.RelicDay(r.Key) is >0 and var day?$"   ·   gefunden an Tag {day}":""):LandRelicTip(r,false);  // ↳ Tag nur mit Beleg.
    // Jüngster Eintrag mit eigenem Tag. Nachgetragene Einträge haben nur eine obere Grenze und bleiben hier weg.
    internal AlbumCard? AlbumLatest(){  // ↳ Für die Fläche unten links und die Bedienprobe.
        string? key=null;int day=0;  // ↳ Bisher jüngster Eintrag.
        foreach(var c in AlbumBook.Sections)foreach(var k in c.Items)  // ↳ In der Folge des Buchs, bei gleichem Tag gilt das erste.
            if(V.AlbumOf(k) is {Late:false} e&&e.First>day){key=k;day=e.First;}  // ↳ Später als alle bisherigen.
        return key==null?null:new(key,Product(key),V.AlbumOf(key),AlbumBook.Hint(key));  // ↳ Kachel des jüngsten Eintrags oder nichts.
    }  // ↳ Ende von AlbumLatest

    void AlbumWindow(){  // ↳ Zeichnet das Sammelbuch im Rahmen der Hofchronik.
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Jahr {F.Year}","Sammelbuch");  // ↳ Ortszeile und Titel wie in der Hofchronik.
        float back=LinkFit("Zur Hofchronik",17);  // ↳ Breite des Rückwegs mit seinem Pfeil.
        LinkButton(1385-back,96,back,42,"Zur Hofchronik",()=>OpenChronicle(),size:17,control:"Zur Hofchronik");  // ↳ Rückweg rechts in der Kopfzeile, 16 Punkte vor dem Schließen wie „Zum Hofbuch“.
        T($"{V.AlbumCount} von {AlbumBook.Total} Erzeugnissen   ·   {V.RelicCount} von {Relics.Items.Length} Fundstücken",372,119,1385-back-16-372,17,Green);  // ↳ Stand des ganzen Buchs neben dem Titel.
        albumSection=Math.Clamp(albumSection,0,AlbumFinds);albumPage=Math.Clamp(albumPage,0,AlbumPages(albumSection)-1);  // ↳ Auswahl im gültigen Bereich, auch nach einem Hofwechsel.
        for(int i=0;i<=AlbumFinds;i++){  // ↳ Sieben Schauklassen und die Fundstücke.
            int pos=i,y=176+i*62;  // ↳ Index und Lage der Kachel.
            bool finds=i==AlbumFinds;  // ↳ Der letzte Abschnitt zählt Fundstücke statt Erzeugnisse.
            string name=finds?AlbumBook.FindsName:AlbumBook.Sections[i].Name;  // ↳ Name wie in der Dorfschau und auf der Landkarte.
            int got=finds?V.RelicCount:V.AlbumIn(AlbumBook.Sections[i].Key),all=finds?Relics.Items.Length:AlbumBook.Sections[i].Items.Length;  // ↳ Stand des Abschnitts.
            var ink=ChoiceCard(new(153,y,300,56),"Sammelbuch Abschnitt "+AlbumKey(i),()=>{albumSection=pos;albumPage=0;},i==albumSection,  // ↳ Wählt den Abschnitt auf seiner ersten Seite.
                tip:$"{got} von {all} {(finds?"Fundstücken":"Erzeugnissen")} im Sammelbuch.",radius:11);  // ↳ Stand am Zeiger.
            T(name,169,y+18,268,17,ink,false,true);  // ↳ Name des Abschnitts.
            Meter(169,y+38,190,all==0?0:(double)got/all,Mint,true);  // ↳ Anteil als Balken.
            T($"{got} von {all}",367,y+41,70,14,ink,false,false,true);  // ↳ Stand rechtsbündig neben dem Balken.
        }  // ↳ Ende der Abschnitte
        Box(153,682,300,104,Leaf,12);  // ↳ Fläche für den jüngsten Eintrag unter den Abschnitten.
        T("ZULETZT NEU",169,701,268,14,Green);  // ↳ Überschrift der Fläche.
        if(AlbumLatest() is {Entry:{} last} latest){  // ↳ Der jüngste Eintrag mit eigenem Tag.
            Icon(latest.Key,192,749,38);  // ↳ Bild der Ware.
            T(latest.Name,222,739,215,17,Ink,false,true);  // ↳ Name der Ware.
            T(AlbumBook.State(last),222,763,215,13,Fade);  // ↳ Tag und Güte wie in der Kachel.
        }else Hint("Was dein Hof zum ersten Mal erzeugt, nennt am Abend die Hofpost.",169,737,268,Fade,15,20);  // ↳ Vor dem ersten eigenen Eintrag.
        if(albumSection==AlbumFinds){AlbumShelfPage();return;}  // ↳ Fundstücke mit eigener Anordnung.
        var cls=AlbumBook.Sections[albumSection];var cards=V.AlbumCards(cls.Key);int known=cards.Count(c=>c.Known);  // ↳ Kacheln des Abschnitts aus dem Kern.
        PageBar(cls.Name,AlbumX,176,AlbumW,cards.Count,albumPage,AlbumPageSize,n=>albumPage=n);  // ↳ Name des Abschnitts, ab einundzwanzig Erzeugnissen mit Blättern.
        T(known==cards.Count?$"Vollständig   ·   alle {cards.Count} sind schon auf deinem Hof entstanden":  // ↳ Vollständige Klasse.
            $"{known} von {cards.Count} schon auf deinem Hof   ·   Umrisse nennen Ort und Jahreszeit der übrigen",AlbumX,222,AlbumW,15,known==cards.Count?Green:Fade);  // ↳ Stand und Lesart der Umrisse.
        for(int i=albumPage*AlbumPageSize;i<Math.Min(cards.Count,(albumPage+1)*AlbumPageSize);i++){  // ↳ Kacheln der gezeigten Seite.
            int slot=i-albumPage*AlbumPageSize;  // ↳ Stelle auf der Seite.
            AlbumTile(cards[i],AlbumX+slot%AlbumColumns*(AlbumTileW+AlbumGap),AlbumTop+slot/AlbumColumns*(AlbumTileH+AlbumLine));  // ↳ Fünf Spalten, vier Zeilen.
        }  // ↳ Ende der Kacheln
        Paragraph("Ein Erzeugnis kommt mit seinem ersten Mal ins Buch, eine bessere Güte ersetzt die bisherige. „Spätestens“ steht bei Tagen, die aus älteren Belegen nachgetragen sind.",  // ↳ Regeln des Buchs.
            AlbumX,774,AlbumW,Fade,2,15,20);  // ↳ Zwei Zeilen unter den Kacheln.
    }  // ↳ Ende von AlbumWindow

    // Kachel eines Erzeugnisses: bekannt mit Bild, Namen, erstem Tag und bester Güte, sonst nur der Umriss mit Ort und Jahreszeit.
    void AlbumTile(AlbumCard c,float x,float y){  // ↳ 182 mal 122 Punkte.
        var box=new Rect2(x,y,AlbumTileW,AlbumTileH);float mid=x+AlbumTileW/2f;  // ↳ Fläche und Mitte der Kachel.
        hints.Add((box,"Sammelbuch "+c.Key,true,AlbumTip(c)));  // ↳ Erklärung am Zeiger und in der Hinweiszeile.
        if(c.Entry is {} e){  // ↳ Schon einmal auf dem Hof entstanden.
            Box(x,y,AlbumTileW,AlbumTileH,Leaf,12);  // ↳ Fläche wie die Gaben der Dorfschau.
            Icon(c.Key,mid,y+30,42);  // ↳ Bild der Ware.
            T(c.Name,x+6,y+68,AlbumTileW-12,15,Ink,true,true);  // ↳ Name der Ware.
            T(e.Late?$"spätestens Tag {e.First}":$"Tag {e.First}",x+6,y+90,AlbumTileW-12,13,Fade,true);  // ↳ Tag des ersten Mals.
            if(e.Best>=0)T("Güte "+Valley.Content.Quality[e.Best],x+6,y+108,AlbumTileW-12,13,Green,true);  // ↳ Beste Güte, ohne Beleg bleibt die Zeile leer.
            return;  // ↳ Die bekannte Kachel ist fertig.
        }  // ↳ Ende der bekannten Kachel
        Frame(box,new Color(Line,.7f),12,1);  // ↳ Nur der Umriss.
        DrawArc(new(mid,y+30),17,0,Mathf.Tau,36,new Color(Line,.85f),1.5f,true);  // ↳ Leerer Kreis an der Stelle des Bilds.
        T("?",mid-10,y+30,20,19,Fade,true,true);  // ↳ Fragezeichen im Kreis.
        var (lines,shown)=Flow(c.Hint,AlbumTileW-16,13);  // ↳ Ort und Jahreszeit im gemeinsamen Umbruch.
        for(int i=0;i<Math.Min(2,lines.Count);i++)T(lines[i],x+8,y+72+i*18,AlbumTileW-16,shown,Fade,true,exact:true);  // ↳ Höchstens zwei Zeilen in der Mitte.
    }  // ↳ Ende von AlbumTile

    // Fundstücke der Landkarte: je Zeile eine Sammlung mit ihren Stücken, die Ausrüstung zuletzt.
    void AlbumShelfPage(){  // ↳ Achter Abschnitt.
        PageBar(AlbumBook.FindsName,AlbumX,176,AlbumW,Relics.Sets.Length,albumPage,AlbumShelf,n=>albumPage=n);  // ↳ Zwei Seiten mit je sechs Sammlungen.
        T($"{V.RelicCount} von {Relics.Items.Length} gefunden   ·   {V.SetsComplete} von {Relics.Collections} Sammlungen vollständig",AlbumX,222,AlbumW,15,Fade);  // ↳ Stand wie auf der Landkarte.
        float y=AlbumTop;  // ↳ Erste Sammlung der Seite.
        foreach(var set in Relics.Sets.Skip(albumPage*AlbumShelf).Take(AlbumShelf)){  // ↳ Sammlungen dieser Seite in Katalogreihenfolge.
            var own=Relics.In(set).ToArray();int got=own.Count(r=>V.HasRelic(r.Key));  // ↳ Stücke der Sammlung und gefundene.
            T(set.Name,AlbumX,y+9,AlbumW-130,17,Ink,false,true);  // ↳ Name der Sammlung.
            T($"{got} von {own.Length}",AlbumX+AlbumW-130,y+9,130,15,got==own.Length?Green:Fade,false,false,true);  // ↳ Stand rechtsbündig.
            if(!set.Gear)hints.Add((new(AlbumX,y,AlbumW,20),"Sammlung "+set.Name,true,LandSetTip(set,got,own.Length)));  // ↳ Wo die Stücke am ehesten liegen, wie auf der Landkarte.
            for(int k=0;k<own.Length;k++)AlbumRelic(own[k],AlbumX+k*163,y+22,151);  // ↳ Bis zu sechs Stücke in einer Reihe.
            y+=82;  // ↳ Nächste Sammlung.
        }  // ↳ Ende der Sammlungen
        Paragraph("Fundstücke bringst du von Gängen zu verlassenen Orten der Landkarte mit. Seltene und kostbare Stücke liegen weiter draußen.",AlbumX,774,AlbumW,Fade,2,15,20);  // ↳ Woher die Stücke kommen.
    }  // ↳ Ende von AlbumShelfPage
    // Kachel eines Fundstücks: gefunden in der Farbe seiner Seltenheit mit kurzem Namen und Tag des Funds, sonst nur der Rahmen.
    void AlbumRelic(Relic r,float x,float y,float w){  // ↳ 50 Punkte hoch.
        var box=new Rect2(x,y,w,50);bool got=V.HasRelic(r.Key);var tint=RarityTint(r.Rarity);int day=V.RelicDay(r.Key);  // ↳ Fläche, Besitz, Farbe und Tag.
        if(got)DrawRect(box,new Color(tint,.55f));DrawRect(box,tint,false,1.5f);  // ↳ Fläche nur nach dem Fund, Rahmen immer, wie auf der Landkarte.
        T(got?r.Short:"?",x,y+17,w,15,got?Ink:Fade,true);  // ↳ Kurzer Name oder Fragezeichen.
        T(got?(day>0?$"Tag {day}":"gefunden"):Relics.RarityName(r.Rarity),x,y+36,w,13,got?Ink:Fade,true);  // ↳ Tag des Funds oder vor dem Fund die Seltenheit.
        hints.Add((box,"Fundstück "+r.Name,true,AlbumRelicTip(r)));  // ↳ Erklärung am Zeiger und in der Hinweiszeile.
    }  // ↳ Ende von AlbumRelic
}  // ↳ Ende des Sammelbuchs.
