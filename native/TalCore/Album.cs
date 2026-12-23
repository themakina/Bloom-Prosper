using System.Text.Json.Serialization;  // ↳ Pflichtfelder und Auslassungen des gespeicherten Sammelbuchs.
using Bloom;  // ↳ Waren, Güten und Jahreszeiten stammen aus dem gemeinsamen Kern.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-090.05 · Sammelbuch der Hofchronik. Je Erzeugnis des Hofs stehen dort der Tag des ersten Mals und die beste Güte.
// Die Abschnitte sind die sieben Schauklassen der Dorfschau (ShowBook.Classes). Sie enthalten zusammen genau die 135
// Erzeugnisse, für die Valley.Produce gilt: jede Kultur, jedes Glas, jeden Fisch, jedes Tiererzeugnis und jeden Fund des
// Umlands. Die Fundstücke der Landkarte (BP-012.02) bilden einen achten Abschnitt und kommen aus ihrem eigenen Buch.
// Jede Stelle, an der eine Charge entsteht, trägt mit Collect ein: Ernte, Pflücken und Fallobst über RecordHarvest,
// außerdem Hühnerstall, Bienenstand, Offenstall mit Räucherkammer, Teich, Umland, Wiese und die Abholung eines Glases.
// Ein Eintrag wird nie entfernt, die beste Güte steigt nur. Ältere Spielstände füllen das Buch beim ersten Erzeugnis nach
// dem Laden oder in der nächsten Nacht aus Hofchronik, Erntezählern, Gartentagebuch, Tagesberichten, Lager und
// Lieferbelegen nach. Bis dahin zeigt das Fenster dieselben Belege als Vorschau, Laden und Beobachten schreiben nichts.
// Nachgetragene Einträge tragen Late, ihr Tag ist der früheste Beleg, die Güte ist unbekannt (-1), solange kein Beleg sie
// nennt. Das Buch vergibt keine Auszeichnung, bucht nichts und ändert keinen Preis. Die Hofpost nennt am Abend, was an
// diesem Tag zum ersten Mal entstand.

// Ein Eintrag: Tag des ersten Mals, beste Güte und ob der Tag nur aus späteren Belegen nachgetragen ist.
public sealed record AlbumEntry([property:JsonRequired] int First,[property:JsonRequired] int Best,  // ↳ Tag und Güte von 0 (B) bis 2 (Premium), nachgetragen auch -1.
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] bool Late=false);  // ↳ Fehlt im Spielstand bei gewöhnlichen Einträgen.

// Eine Kachel des Sammelbuchs: Erzeugnis, Name, Eintrag oder null und der Hinweis für den Umriss.
public sealed record AlbumCard(string Key,string Name,AlbumEntry? Entry,string Hint)  // ↳ Für Fenster und Proben.
{  // ↳ Beginn von AlbumCard
    public bool Known=>Entry!=null;  // ↳ Schon einmal auf dem Hof entstanden.
}  // ↳ Ende von AlbumCard

public static class AlbumBook  // ↳ Feste Angaben des Sammelbuchs ohne Spielstand.
{  // ↳ Beginn von AlbumBook
    public const string Topic="sammelbuch";  // ↳ Hilfethema und Weg der Meldungen.
    public const string Finds="fund";  // ↳ Schlüssel des Abschnitts Fundstücke, keine Schauklasse trägt ihn.
    public const string FindsName="Fundstücke";  // ↳ Name des Abschnitts wie in der Landkarte.
    public static IReadOnlyList<ShowClass> Sections=>ShowBook.Classes;  // ↳ Die sieben Schauklassen in ihrer Folge.
    static readonly Lazy<int> total=new(()=>ShowBook.Classes.Sum(c=>c.Items.Length));  // ↳ Einmal gezählt, sobald der Katalog steht.
    public static int Total=>total.Value;  // ↳ Alle Erzeugnisse, heute 135.
    public static bool Holds(string? k)=>k!=null&&ShowBook.ClassOf(k)!=null;  // ↳ Nur Erzeugnisse der Schauklassen kommen ins Buch.

    // Jahreszeiten in Worten: „im Sommer“, „im Frühling und Herbst“, „von Frühling bis Herbst“ oder „ganzjährig“.
    public static string When(IEnumerable<int> seasons){  // ↳ Auch Lücken im Jahreskreis bleiben richtig.
        var s=seasons.Where(i=>i is >=0 and <=3).Distinct().Order().ToArray();  // ↳ Jede Jahreszeit einmal, in der Folge des Jahres.
        string N(int i)=>Valley.Content.Seasons[i];  // ↳ Name aus dem Katalog.
        if(s.Length is 0 or 4)return "ganzjährig";  // ↳ Ohne Angabe oder alle vier.
        if(s.Length==1)return "im "+N(s[0]);  // ↳ Eine Jahreszeit.
        if(s.Length==2)return s is [0,3]?$"im {N(3)} und {N(0)}":$"im {N(s[0])} und {N(s[1])}";  // ↳ Winter und Frühling folgen im Jahreskreis aufeinander.
        int gap=Enumerable.Range(0,4).First(i=>!s.Contains(i));  // ↳ Die fehlende Jahreszeit.
        return $"von {N((gap+1)%4)} bis {N((gap+3)%4)}";  // ↳ Drei Jahreszeiten liegen im Kreis immer zusammen.
    }  // ↳ Ende von When

    // Wo und wann ein Erzeugnis entsteht, für den Umriss eines noch fehlenden Eintrags. Der Name bleibt bis zum ersten Mal
    // verborgen, Ort, Jahreszeit und Zutat führen zu ihm.
    public static string Hint(string k){  // ↳ Kurz genug für zwei Zeilen einer Kachel.
        var g=Valley.Content.Goods[k];  // ↳ Katalogangaben der Ware.
        if(Outskirts.Find(k) is {} w)return $"{(w.Family=="Seefische"?"Auensee":Outskirts.Place(w.Place)!.Short)} {When(w.Seasons)}";  // ↳ Wald, Hang, Bach oder See mit der Jahreszeit.
        if(Smokery.Find(k) is {} smoked)return "Räucherkammer aus "+Valley.Content.Goods[smoked.Fish].Name;  // ↳ Frischer Fisch als Zutat.
        if(Fishery.IsFish(k))return "Teich oder Dorfsee";  // ↳ Karpfen und Schleie.
        if(k=="egg")return "Hühnerstall";  // ↳ Eier legen die Hühner.
        if(Apiary.IsGood(k))return k=="kerze"?"Bienenstand aus Wachs":"Bienenstand";  // ↳ Honig, Wachs und Kerzen.
        if(Pasture.IsGood(k))return k switch{"wolle"=>"Offenstall mit Schafen","garn"=>"Offenstall aus Wolle","milch"=>"Offenstall mit Ziegen",  // ↳ Tiere und Zutat am Offenstall.
            Pasture.CowMilk=>"Offenstall mit Rind",_=>"Offenstall aus Ziegenmilch"};  // ↳ Käse und Joghurt.
        if(k==Valley.Wildflower)return "Blumenwiese "+When(g.Season);  // ↳ Wiesenblumen aus der eigenen Wiese.
        if(Valley.TreeFruitKey(k))return "Obstbaum, Ernte "+When(Array.Find(Valley.TreeFruits,t=>t.Key==k)!.Season);  // ↳ Erntezeit am Baum.
        if(Valley.Content.Recipe(k))return "Hofküche aus "+(Valley.Content.Goods.TryGetValue(g.Input,out var input)?input.Name:g.Ingredient);  // ↳ Zutat des Glases, ersatzweise ihr Name im Rezept.
        return "Beet "+When(g.Season);  // ↳ Kulturen im Beet mit ihrer Saison.
    }  // ↳ Ende von Hint

    // Tag und Güte eines Eintrags in Worten, etwa „Tag 12 · Güte A“ oder bei nachgetragenen Einträgen „spätestens Tag 57“.
    public static string State(AlbumEntry e)=>(e.Late?$"spätestens Tag {e.First}":$"Tag {e.First}")+  // ↳ Nachgetragene Tage sind obere Grenzen.
        (e.Best<0?"":$"   ·   Güte {Valley.Content.Quality[e.Best]}");  // ↳ Ohne Beleg bleibt die Güte weg.

    // Prüft das Sammelbuch beim Laden und Speichern. Jeder Eintrag folgt aus Collect oder dem Nachtrag: ein Erzeugnis der
    // Schauklassen, ein Tag bis heute, eine Güte von B bis Premium und bei gewöhnlichen Einträgen ein Tag seit Beginn der
    // Hofchronik. Ein leeres Sammelbuch steht nicht im Spielstand.
    internal static bool Valid(State s,Chronicle c){  // ↳ Aufruf aus Chronicle.Valid.
        if(c.Album is not {} book)return true;  // ↳ Vor dem ersten Erzeugnis nichts zu prüfen.
        if(book.Count==0||book.Count>Total)return false;  // ↳ Höchstens ein Eintrag je Erzeugnis.
        foreach(var (k,e) in book){  // ↳ Jeder Eintrag für sich.
            if(!Holds(k)||e==null||e.First<1||e.First>s.Farm.Day)return false;  // ↳ Bekanntes Erzeugnis und ein Tag bis heute.
            if(e.Late?e.Best is <-1 or >2:e.Best is <0 or >2||e.First<c.Since)return false;  // ↳ Nachgetragene Einträge dürfen die Güte offenlassen und vor der Chronik liegen.
        }  // ↳ Ende von Schleife über book
        return true;  // ↳ Das Sammelbuch ist stimmig.
    }  // ↳ Ende von Valid
}  // ↳ Ende von AlbumBook

public sealed partial class Valley  // ↳ Sammelbuch als Teil des Tals.
{  // ↳ Beginn von Valley
    // Das Buch im Spielstand. Ein älterer Hof ohne Buch zeigt bis zu seinem ersten Erzeugnis oder zur nächsten Nacht, was
    // Erntebuch, Lager, Tagesberichte und Hofchronik schon belegen. Laden und Beobachten schreiben dafür nichts.
    public IReadOnlyDictionary<string,AlbumEntry> Album=>S.Chronicle?.Album??PendingAlbum();  // ↳ Liest nur, legt keine Chronik an.
    (int Day,int Revision,int Lots) pendingAt=(-1,-1,-1);  // ↳ Stand, für den die Vorschau gilt.
    IReadOnlyDictionary<string,AlbumEntry>? pending;  // ↳ Vorschau des Nachtrags, nicht im Spielstand.
    IReadOnlyDictionary<string,AlbumEntry> PendingAlbum(){  // ↳ Rechnet die Belege höchstens einmal je Stand.
        var at=(F.Day,Revision,S.Lots.Count);  // ↳ Tag, Änderungszähler und Lager.
        if(pending==null||pendingAt!=at){pending=AlbumEvidence(S,true,null);pendingAt=at;}  // ↳ Neu rechnen, wenn sich der Hof geändert hat.
        return pending;  // ↳ Dieselbe Vorschau wie im Nachtrag.
    }  // ↳ Ende von PendingAlbum
    public AlbumEntry? AlbumOf(string k)=>Album.GetValueOrDefault(k);  // ↳ Eintrag oder null.
    public int AlbumCount=>Album.Count;  // ↳ Erzeugnisse im Buch.
    public int AlbumIn(string section)=>ShowBook.Class(section)?.Items.Count(Album.ContainsKey)??0;  // ↳ Einträge eines Abschnitts.
    // Kacheln eines Abschnitts in der Folge der Schauklasse.
    public IReadOnlyList<AlbumCard> AlbumCards(string section)=>  // ↳ Ohne passende Klasse eine leere Liste.
        ShowBook.Class(section)?.Items.Select(k=>new AlbumCard(k,Content.Goods[k].Name,AlbumOf(k),AlbumBook.Hint(k))).ToArray()??[];  // ↳ Name, Eintrag und Hinweis.
    // Stand des Buchs in einem Satz für Hofchronik, Hofpost und Hinweiszeile.
    public string AlbumLine()=>$"{AlbumCount} von {AlbumBook.Total} Erzeugnissen und {RelicCount} von {Relics.Items.Length} Fundstücken im Sammelbuch.";  // ↳ Zahlen wie im Fenster.
    // Tag eines Fundstücks der Landkarte: der Tag, an dem sein Behältnis durchsucht wurde, ohne Fund 0.
    public int RelicDay(string key)=>S.Survey is {Relics:{} found,Searched:{} searched}&&found.TryGetValue(key,out var box)&&  // ↳ Behältnis des Fundstücks.
        searched.TryGetValue(box,out int day)?day:0;  // ↳ Tag der Durchsuchung, SurveyBook.Valid verlangt ihn zu jedem Fund.

    // Trägt ein Erzeugnis ein, bevor seine Charge entsteht. Der erste Tag bleibt, die beste Güte steigt nur. Ein Glas zählt
    // mit dem Tag, an dem es aus der Küche ins Lager kommt. Hat der Hof noch kein Buch, trägt Collect zuerst alles nach, was
    // vor diesem Erzeugnis belegt ist. So wird die erste Möhre nach dem Laden eines älteren Hofs nicht zur Neuheit.
    internal void Collect(string k,int q){  // ↳ Aufruf an jeder Erzeugungsstelle.
        if(!AlbumBook.Holds(k)||q is <0 or >2)return;  // ↳ Vorräte, Saatgut und Bauteile gehören nicht ins Buch.
        var annals=Annals;  // ↳ Legt die Chronik bei Bedarf an.
        if(annals.Album==null)AdoptAlbum(S,true,k);  // ↳ Erstes Erzeugnis seit dem Laden: frühere Belege zuerst.
        var book=annals.Album??=[];  // ↳ Buch bei Bedarf anlegen.
        if(book.TryGetValue(k,out var e)){if(q>e.Best)book[k]=e with{Best=q};return;}  // ↳ Bekannt: nur eine bessere Güte zählt.
        book[k]=new(F.Day,q);  // ↳ Neuer Eintrag mit dem heutigen Tag.
    }  // ↳ Ende von Collect

    // Belege für Erzeugnisse, die im Buch fehlen, als nachgetragene Einträge in der Folge des Buchs. Mit all zählen auch
    // Gartentagebuch, Tagesberichte der letzten 112 Tage mit Ernte, Küche und Verkauf, Lieferbelege, Dorfschau und
    // Jahreszeitenfeste, sonst nur Erntezähler, Lager und die Zähler des Offenstalls. Für das Erzeugnis, das Collect gerade
    // einträgt (fresh), gelten nur Belege von früheren Tagen.
    internal static Dictionary<string,AlbumEntry> AlbumEvidence(State s,bool all,string? fresh){  // ↳ Ändert nichts am Spielstand.
        var f=s.Farm;  // ↳ Kurzname des Hofs.
        var book=s.Chronicle?.Album;  // ↳ Bisheriges Buch oder null.
        Dictionary<string,(int Day,int Best)> seen=[];  // ↳ Früheste Belege und beste Güte je fehlendem Erzeugnis.
        void Saw(string? k,int day,int q,bool dated=true){  // ↳ Ein Beleg mit Tag und Güte, -1 ohne Güte.
            if(!AlbumBook.Holds(k)||book?.ContainsKey(k!)==true)return;  // ↳ Nur fehlende Erzeugnisse.
            if(k==fresh&&(!dated||day>=f.Day))return;  // ↳ Was heute entstand, ist kein früherer Beleg.
            day=Math.Clamp(day,1,Math.Max(1,f.Day));q=Math.Clamp(q,-1,2);  // ↳ Belege liegen zwischen dem ersten Tag und heute.
            seen[k!]=seen.TryGetValue(k!,out var x)?(Math.Min(x.Day,day),Math.Max(x.Best,q)):(day,q);  // ↳ Frühester Tag, beste Güte.
        }  // ↳ Ende von Saw
        foreach(var (k,n) in f.Collection)if(n>0)Saw(k,f.Day,-1,false);  // ↳ Erntezähler: schon einmal geerntet, Tag unbekannt.
        foreach(var l in s.Lots){Saw(l.K,l.Day,l.Q);foreach(var i in l.Inputs??[])Saw(i.K,i.Day,i.Q);}  // ↳ Lager mit Herstelltag und Zutaten der Gläser.
        if(s.Pasture is {} p){if(p.Yarn>0)Saw("garn",f.Day,-1,false);if(p.Cheese>0)Saw("kaese",f.Day,-1,false);if(p.Yogurt>0)Saw("joghurt",f.Day,-1,false);}  // ↳ Verarbeitetes vom Offenstall.
        if(all){  // ↳ Beim Beginn des Buchs auch die Belege mit Datum.
            foreach(var (k,pick) in s.Diary?.Picks??[])Saw(k,pick.Last>0?pick.Last:f.Day,pick.Best,pick.Last>0);  // ↳ Gartentagebuch: beste Güte, zuletzt geerntet.
            foreach(var r in f.Reports.Append(new Report{Day=f.Day,Log=f.Log}))  // ↳ Tagesberichte der letzten 112 Tage und der laufende Tag.
                foreach(var (k,n) in r.Log.Harvest.Concat(r.Log.Made).Concat(r.Log.Sales))if(n>0)Saw(k,r.Day,-1);  // ↳ Ernte, Küche und Verkauf.
            if(s.Flow is {} flow){  // ↳ Lieferbelege und Zutatenbelege, falls der Hof sie schon führt.
                foreach(var e in flow.Receipts)foreach(var g in e.Goods.Concat(e.Inputs))Saw(g.K,g.Day,g.Q);  // ↳ Gelieferte Ware mit Herstelltag und Güte.
                foreach(var list in flow.Inputs.Values)foreach(var g in list)Saw(g.K,g.Day,g.Q);  // ↳ Zutaten der Gläser am Herd.
            }  // ↳ Ende der Belege der Lieferungen
            foreach(var e in s.Chronicle?.Judged??[])Saw(e.Item,e.Day,e.Grade);  // ↳ Schaustücke der Dorfschau.
            foreach(var j in s.Chronicle?.Joined??[])foreach(var k in j.Wares.Keys)Saw(k,j.Day,j.Grade);  // ↳ Gaben beim Jahreszeitenfest.
        }  // ↳ Ende der Belege mit Datum
        Dictionary<string,AlbumEntry> found=[];  // ↳ Nachgetragene Einträge.
        foreach(var c in AlbumBook.Sections)foreach(var k in c.Items)  // ↳ In der Folge des Buchs.
            if(seen.TryGetValue(k,out var x))found[k]=new(x.Day,x.Best,true);  // ↳ Frühester Beleg als obere Grenze.
        return found;  // ↳ Leer, wenn nichts fehlt.
    }  // ↳ Ende von AlbumEvidence

    // Trägt die Belege ins Buch ein. Vorhandene Einträge bleiben, wie sie sind. Ein Nachtrag meldet sich nicht.
    internal static bool AdoptAlbum(State s,bool all,string? fresh=null){  // ↳ Liefert, ob ein Eintrag dazukam.
        var found=AlbumEvidence(s,all,fresh);  // ↳ Fehlende Erzeugnisse mit Beleg.
        if(found.Count==0)return false;  // ↳ Nichts nachzutragen, das Buch bleibt, wie es ist.
        var target=(s.Chronicle??Chronicle.Begin(s)).Album??=[];  // ↳ Chronik und Buch bei Bedarf anlegen.
        foreach(var (k,e) in found)target[k]=e;  // ↳ Hinter die vorhandenen Einträge.
        return true;  // ↳ Es kam etwas dazu.
    }  // ↳ Ende von AdoptAlbum

    // Am Abend: Beginn des Buchs mit allen Belegen oder Nachtrag aus Erntezählern und Lager, dann eine Meldung für alles,
    // was heute zum ersten Mal entstand. Küche und Tagesberichte zählen nur beim Beginn, denn ein Glas kommt erst mit der
    // Abholung ins Buch.
    void AlbumNight(Chronicle book,int day){  // ↳ Aufruf aus ChronicleNight.
        if(AdoptAlbum(S,book.Album==null))Revision++;  // ↳ Ein fehlender Eintrag erscheint ohne Meldung.
        if(book.Album is not {} album)return;  // ↳ Noch kein Erzeugnis.
        var fresh=album.Where(x=>x.Value.First==day&&!x.Value.Late).Select(x=>x.Key).ToArray();  // ↳ Heute zum ersten Mal, in der Folge des Eintragens.
        if(fresh.Length==0)return;  // ↳ Nichts Neues.
        // Höchstens sechs Namen, bei mehr die ersten fünf und die Zahl der übrigen. So bleibt die Meldung unter der Grenze von
        // 512 Zeichen der Hofpost und endet nie mitten in einem Namen, auch wenn ein Tag viele neue Gläser bringt.
        const int Named=5;  // ↳ Namen vor „und n weitere“.
        var parts=fresh.Take(fresh.Length>Named+1?Named:fresh.Length).Select(k=>$"{Content.Goods[k].Name} in Güte {Content.Quality[album[k].Best]}").ToArray();  // ↳ Name und beste Güte des Tages.
        string list=fresh.Length>parts.Length?string.Join(", ",parts)+$" und {fresh.Length-parts.Length} weitere":  // ↳ Viele neue Einträge an einem Tag.
            parts.Length==1?parts[0]:string.Join(", ",parts[..^1])+" und "+parts[^1];  // ↳ Aufzählung mit „und“ vor dem letzten.
        string title=fresh.Length==1?Content.Goods[fresh[0]].Name:$"{fresh.Length} neue Einträge";  // ↳ Titel der Karte ohne Trennzeichen.
        AddNotice($"Sammelbuch · {title} · Heute zum ersten Mal auf deinem Hof: {list}.",BulletinKind.Honour,path:AlbumBook.Topic);  // ↳ Eine Meldung je Abend.
    }  // ↳ Ende von AlbumNight
}  // ↳ Ende von Valley
