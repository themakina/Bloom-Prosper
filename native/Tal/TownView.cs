using Godot;  // ↳ Nutzt Flächen, Linien und Farben von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-012.03 · Nachbardörfer und Kleinstadt auf der Landkarte. Ein erkundetes Dorf trägt ein Ladenzeichen und auf der
// nächsten Stufe seinen Namen, ein nur überblicktes zeigt sich blass als „Dächer in der Ferne“, die Kleinstadt steht als
// Gerücht schon im Nebel. Rechts beim gewählten Dorf stehen Art, Größe, Markttag, wonach es fragt und der Weg. „Ins Dorf“
// zeigt statt Steuerung, Legende und Gebiet die Dorfansicht: Geschichte, Läden mit ihren Leuten, die Waren aus dem Haus mit
// dem Preis dort und am Talmarkt, bis zu drei Waren mit Minus und Plus und „Losgehen“. Zahlen, Sperrgründe und Start
// stammen aus TownTrade.cs im Spielkern, das Fenster rechnet nichts selbst. BP-012.04 ergänzt den Wunsch der Woche: ein
// Streifen über der Warenliste nennt Menge, Person und Anlass, die Auswahl zeigt, ob sie ihn erfüllt, und auf der Karte trägt
// ein Dorf mit offenem Wunsch einen goldenen Punkt. BP-012.06 ergänzt das Gedächtnis der Orte: sobald eine Erinnerung an den
// Hof wirkt, steht die Stimmung als Wort neben dem Namen und in der Auswahl auf der Karte, am Zeiger mit Haltung und Wirkung
// auf die Preise. In Wochen ohne Wunsch zeigt der Streifen, woran sich der Ort erinnert und was eine Person dazu sagt.
// BP-012.07 ergänzt den Fuhrmann: Unten rechts wechselt eine Schaltfläche vom Gang zu Fuß zur Fuhre. Dann reicht die Auswahl
// bis 48 Stück, die Summe nennt den Fuhrlohn, die Zeile darunter Abfahrt und Rückkehr, und „Fuhre schicken“ startet sie.
// Solange er unterwegs ist, nennen Auswahl auf der Karte und Zeiger über dem Ort seine Rückkehr. BP-012.08 ergänzt die
// Mitbringsel: Über der Liste wechseln die Reiter „Heute gefragt“ und „Mitbringen“. Dort stehen die Artikel der Läden mit
// Laden, Vorrat, Preis im Ort und im Fachmarkt, Minus und Plus. Gang und Fuhre bringen sie mit, bezahlt wird bei der Rückkehr.
// Summe, Zeile darunter und Rat am Start nennen den Einkauf, der Zeiger am Laden seine Artikel.
public partial class Hud  // ↳ Ergänzt die Landkarte um die Nachbarorte.
{  // ↳ Beginn von Hud
    internal bool landTown;  // ↳ Rechts die Dorfansicht statt Steuerung, Legende und Gebiet.
    internal Tract townAt;  // ↳ Ort der gemerkten Auswahl. Ein anderer Ort beginnt mit leerer Auswahl.
    internal readonly List<TownPick> townPick=[];  // ↳ Gewählte Waren in der Reihenfolge der Wahl.
    internal int townPage;  // ↳ Seite der Warenliste.
    internal const int TownRows=5;  // ↳ Waren je Seite, darüber steht der Wunsch der Woche.
    internal bool townCart;  // ↳ Die Auswahl geht mit dem Fuhrmann statt mit der Hofperson (BP-012.07).
    internal const int TownSwitch=150;  // ↳ Breite der Schaltfläche, die zwischen Gang und Fuhre wechselt.
    internal readonly List<TownBuy> townBuy=[];  // ↳ Gewählte Mitbringsel in der Reihenfolge der Wahl (BP-012.08).
    internal bool townFetch;  // ↳ Die Liste zeigt „Mitbringen“ statt „Heute gefragt“.
    internal int townBuyPage;  // ↳ Seite der Liste „Mitbringen“.
    internal const int TownTab=150;  // ↳ Breite der beiden Reiter über der Liste.

    // Öffnet die Landkarte gleich mit der Dorfansicht eines Orts. Schild am Hofrand und Probe nutzen diesen Weg.
    internal void OpenTown(Tract at){OpenLandMap(at);ShowTown(at);}  // ↳ Karte mit dem Ort in der Mitte.
    // Hofsuche „Nachbardörfer“: das nächste erkundete Dorf mit seiner Ansicht, sonst das nächste aus der Ferne gesehene, sonst
    // die Stadt aus den Erzählungen im Dorf.
    internal void OpenNearestTown(){  // ↳ Ring für Ring vom Hof aus.
        var all=Townships.All(S.Seed).Values.OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).ToArray();  // ↳ Feste Reihenfolge.
        if(all.FirstOrDefault(V.TownKnown) is {} known){OpenTown(known.At);return;}  // ↳ Erkundet: gleich die Dorfansicht.
        OpenLandMap(all.FirstOrDefault(t=>V.LevelOf(t.At)==TractLevel.Seen)?.At??CityRumour);  // ↳ Aus der Ferne gesehen oder die Stadt im Nebel.
    }  // ↳ Ende von OpenNearestTown
    // Meldung nach einer Fuhre (BP-012.07): Stammt sie von heute, zeigt die Landkarte den Ort der Fahrt, sonst öffnet sie wie gewohnt.
    // Der Fuhrmann fährt höchstens einmal am Tag, der Tag der Meldung bestimmt also die Fahrt.
    internal void OpenCart(Bulletin n){if(V.S.Towns is {CartTo:{} at} book&&book.CartDay==n.Day&&Tract.Parse(at) is {} t)OpenTown(t);else OpenLandMap();}  // ↳ Dorfansicht oder Karte mit Vorschlag.
    // Wechselt rechts zur Dorfansicht. Auswahl, Mitbringsel und Reiter bleiben, solange es derselbe Ort ist.
    internal void ShowTown(Tract at){if(townAt!=at){townPick.Clear();townBuy.Clear();townPage=townBuyPage=0;townAt=at;townCart=townFetch=false;}landTown=true;landFinds=landPlot=false;}  // ↳ Neuer Ort: leere Auswahl zu Fuß unter „Heute gefragt“, ohne Fundstücke und Flächenansicht.
    // Gewählte Stück einer Ware.
    internal int Picked(string k,int q)=>townPick.FirstOrDefault(p=>p.K==k&&p.Q==q).N;  // ↳ Null, wenn nicht gewählt.
    // Auswahl mit geänderter Menge einer Ware, an ihrer bisherigen Stelle oder hinten. Null nimmt die Ware heraus.
    internal TownPick[] PickWith(string k,int q,int n){  // ↳ Für Plus, Minus und Probe.
        var list=townPick.Where(p=>p.K!=k||p.Q!=q).ToList();int at=townPick.FindIndex(p=>p.K==k&&p.Q==q);  // ↳ Übrige Waren und bisherige Stelle.
        if(n>0)list.Insert(at<0?list.Count:at,new(k,q,n));  // ↳ Neue Menge.
        return [..list];  // ↳ Neue Auswahl.
    }  // ↳ Ende von PickWith
    void SetPick(string k,int q,int n){var next=PickWith(k,q,n);townPick.Clear();townPick.AddRange(next);}  // ↳ Übernimmt die neue Auswahl.
    // Größte Menge einer Ware, die zur übrigen Auswahl passt: so viel frei ist, der Ort heute nimmt und die Hofperson trägt
    // oder auf den Wagen des Fuhrmanns passt.
    int MostPick(Tract t,TownWare w){  // ↳ Nur beim Klick auf die Mengenzahl gerechnet.
        for(int n=Math.Min(w.Free,townCart?Valley.CarterLimit:Valley.BarrowLimit);n>0;n--)if(V.TownPickIssue(t,PickWith(w.K,w.Q,n),townCart)=="")return n;  // ↳ Von oben nach unten, mit der Grenze der gewählten Lieferart.
        return 0;  // ↳ Nichts passt dazu.
    }  // ↳ Ende von MostPick
    // BP-012.08 · Gewählte Stück eines Artikels aus einem Laden.
    internal int Bought(string shop,string k)=>townBuy.FirstOrDefault(b=>b.Shop==shop&&b.K==k).N;  // ↳ Null, wenn nicht gewählt.
    // Mitbringsel mit geänderter Menge eines Artikels, an seiner bisherigen Stelle oder hinten. Null nimmt ihn heraus.
    internal TownBuy[] BuyWith(string shop,string k,int n){  // ↳ Für Plus, Minus und Probe.
        var list=townBuy.Where(b=>b.Shop!=shop||b.K!=k).ToList();int at=townBuy.FindIndex(b=>b.Shop==shop&&b.K==k);  // ↳ Übrige Artikel und bisherige Stelle.
        if(n>0)list.Insert(at<0?list.Count:at,new(shop,k,n));  // ↳ Neue Menge.
        return [..list];  // ↳ Neue Auswahl.
    }  // ↳ Ende von BuyWith
    void SetBuy(string shop,string k,int n){var next=BuyWith(shop,k,n);townBuy.Clear();townBuy.AddRange(next);}  // ↳ Übernimmt die neue Auswahl.
    // Größte Menge eines Artikels, die zur übrigen Auswahl passt: so viel der Laden heute abgibt, am Hof Platz hat und die
    // Hofperson trägt oder auf den Wagen des Fuhrmanns passt.
    int MostBuy(Tract t,TownGoodRow r){  // ↳ Nur beim Klick auf die Mengenzahl gerechnet.
        for(int n=r.Stock;n>0;n--)if(V.TownBuyIssue(t,BuyWith(r.Good.Shop,r.Good.Key,n),townCart)=="")return n;  // ↳ Von oben nach unten, mit der Grenze der gewählten Lieferart.
        return 0;  // ↳ Nichts passt dazu.
    }  // ↳ Ende von MostBuy
    // Stadt aus den Erzählungen im Dorf: ihr Gebiet, solange sie noch nicht erkundet ist, sonst null.
    Tract? CityRumour=>Townships.CityAt(S.Seed) is {} c&&V.TownIn(c) is {} city&&!V.TownKnown(city)?c:null;  // ↳ Für Karte, Zeiger und Auswahl.

    // Zeichen eines Orts auf der Karte und in der Legende: Ladenmarkise, die Stadt mit goldenem Ring, blass aus der Ferne. Auf dem
    // Fensterpapier von Legende und Auswahl (onPaper) hat die Markise die Farbe der Schrift daneben, hell auf dem dunklen Fenster der
    // Landkarte. Früher stand sie dort tannendunkel und war vor „Nachbardorf“, „Kleinstadt“ und dem Markttag kaum zu sehen.
    void TownSign(Vector2 c,float size,bool city,float alpha,bool wish=false,bool onPaper=false){  // ↳ Mitte und Kantenlänge, onPaper außerhalb der Kartenfläche.
        if(city)DrawArc(c,size*.62f,0,Mathf.Tau,32,new Color(Ochre,alpha),Math.Max(1.5f,size*.08f));  // ↳ Ring um die Stadt.
        Sign("shop",c.X,c.Y,size,onPaper?PaperSign(c,townSigns):new Color(alpha<1?Milk:Ink,alpha<1?Math.Max(alpha,.55f):1));  // ↳ Markise, auf der Karte dunkel auf dem Gebiet, aus der Ferne blass in Milchweiß.
        if(wish){var at=c+new Vector2(size*.5f,-size*.5f);float r=Math.Max(3,size*.14f);DrawCircle(at,r+1.5f,Ink);DrawCircle(at,r,Ochre);}  // ↳ Goldener Punkt oben rechts für einen offenen Wunsch der Woche (BP-012.04).
    }  // ↳ Ende von TownSign
    readonly List<(Color Tone,Color? Ground)> townSigns=[],plotSigns=[];  // ↳ Markisen und Fähnchen auf dem Fensterpapier dieses Bildes, nur in den Proben gefüllt, geleert in BeginFaces.
    internal IReadOnlyList<(Color Tone,Color? Ground)> TownSigns=>townSigns;  // ↳ Für die Probe der Nachbardörfer: Farbe und Papier darunter.
    internal IReadOnlyList<(Color Tone,Color? Ground)> PlotSigns=>plotSigns;  // ↳ Für die Probe der Außenflächen: Fähnchen zum Kauf auf dem Fensterpapier.
    // Farbe der Markise auf dem Fensterpapier: dieselbe wie die Schrift an ihrer Stelle, im Kontrastmodus weiß.
    Color PaperSign(Vector2 c,List<(Color Tone,Color? Ground)> marks){  // ↳ Für TownSign und PlotSign, marks nimmt Farbe und Papier für die Probe auf.
        var at=ScreenRect(new Rect2(c,Vector2.Zero)).Position;var tone=TextOn(at,Ink);  // ↳ Mitte im Bild und Farbe der Schrift dort.
        if(App is {Testing:true})marks.Add((tone,PaperAt(at)));  // ↳ Merkt Farbe und Papier für die Probe.
        return tone;  // ↳ Hell auf dunklem, dunkel auf hellem Papier.
    }  // ↳ Ende von PaperSign
    // Zeile am Zeiger über einem Gebiet mit Ort, sonst null.
    internal string? TownHover(TractView v)=>V.TownIn(v.Tract) is not {} town?null:v.Level switch{  // ↳ Je Wissensstand.
        TractLevel.Known=>$"{town.Name}   ·   {town.Title}   ·   Markttag {town.MarketName}"+(V.CarterRun is {} cart&&cart.At==town.Id?$"   ·   {V.Carter.Job} bis {Valley.Clock(cart.Back)} Uhr":V.OpenWish(town,F.Day)!=null?"   ·   Wunsch der Woche":""),  // ↳ Name, Art, Markttag und die Fuhre dorthin oder ein offener Wunsch.
        TractLevel.Seen=>town.Town?$"Unerkundet   ·   die Kleinstadt {town.Name}":$"Unerkundet   ·   aus der Ferne {v.Form!.Name} mit Dächern",  // ↳ Die Stadt kennt man vom Hörensagen.
        TractLevel.Fog when town.Town=>$"Im Nebel   ·   {LandRing(v.Tract)}   ·   dort soll die Kleinstadt {town.Name} liegen",  // ↳ Gerücht.
        _=>null};  // ↳ Im Nebel verrät die Karte kein Dorf.

    // Rechts beim gewählten Gebiet mit erkundetem Ort: Kopf, Geschichte, Markttag, Nachfrage, Besuche, Weg und „Ins Dorf“.
    void TownChoice(Township town){  // ↳ Anstelle der Zeilen eines gewöhnlichen Gebiets.
        var t=town.At;var gate=V.Gate(t);int walk=gate is {} g?Townships.Walk(t,g):0;bool market=Valley.TownMarket(town,F.Day);  // ↳ Weg und Markttag.
        T(town.Name,LandX,504,LandW,24,Ink,false,true);T(TownSub(town),LandX,530,LandW,15,Green);Paragraph(town.Story,LandX,554,LandW,Ink,2,15,20);  // ↳ Kopf und Geschichte.
        var mood=TownMood(town);  // ↳ Stimmung, sobald eine Erinnerung an den Hof wirkt (BP-012.06).
        TownSign(new(LandX+9,600),18,town.Town,1,onPaper:true);T(market?$"Heute ist Markttag in {town.Name}":$"Markttag am {town.MarketName}",LandX+24,600,LandW-24-(mood!=null?MoodRoom:0),17,Ink,false,true);  // ↳ Zeichen in der Farbe des Namens und Markttag, mit Stimmung etwas schmaler.
        if(mood is {} m){T(m.Word,LandX+LandW-MoodRoom,600,MoodRoom,15,m.Tone,false,false,true);hints.Add((new Rect2(LandX+LandW-MoodRoom,588,MoodRoom,24),"Stimmung im Ort",true,m.Tip));}  // ↳ Wort rechts, Haltung und Wirkung am Zeiger.
        int fetch=town.Shops.Count(s=>TownGoods.At(S.Seed,town,s).Length>0);  // ↳ Läden mit Mitbringseln (BP-012.08).
        Paragraph(TownAsks(town,fetch),LandX,622,LandW,Fade,2,14,18);  // ↳ Wonach der Ort fragt, welche Läden er hat und wie viele davon etwas für den Hof führen.
        var wares=V.TownWares(town);  // ↳ Passende Ware im Haus.
        T(V.CarterRun is {} cart&&cart.At==town.Id?$"{V.CarterSubject} bringt heute Ware nach {town.Name}, zurück gegen {Valley.Clock(cart.Back)} Uhr.":  // ↳ Die Fuhre des Tages (BP-012.07)
            V.CarterWent(town)?$"{V.CarterSubject} war heute schon in {town.Name}. Morgen wieder.":  // ↳ und nach ihrer Rückkehr.
            V.TownToday(town)?$"Heute warst du schon in {town.Name}. Morgen wieder.":wares.Count==0?$"Im Haus liegt nichts, wonach {town.Name} fragt.":  // ↳ Was heute geht.
            $"{Many(wares.Count,"Ware","Waren")} aus deinem Haus {(wares.Count==1?"passt":"passen")}, bis zu {Townships.Wares} je Gang",LandX,670,LandW,15,wares.Count>0&&!V.TownToday(town)?Green:Fade);  // ↳ Zahl der Waren.
        if(V.OpenWish(town,F.Day) is {} wish)T($"Wunsch der Woche: {WishWhat(wish)} bis Sonntag, je Stück 25 % mehr",LandX,692,LandW,14,Green);  // ↳ Offener Wunsch statt der bisherigen Gänge (BP-012.04).
        else T(TownVisits(town),LandX,692,LandW,14,Fade);  // ↳ Bisherige Gänge.
        T(gate==null?"Kein freier Weg zum Hofrand in dieser Richtung.":$"Im {LandBearing(t)}   ·   {walk} Min. hin über die Landstraße, {(town.Town?Townships.TownStay:Townships.Stay)} Min. dort, {walk} Min. zurück",LandX,714,LandW,14,Fade);  // ↳ Dauer des Gangs.
        Button(LandX,736,LandW,38,town.Town?"In die Stadt":"Ins Dorf",()=>ShowTown(t),size:17,primary:true,control:"Ins Dorf",  // ↳ Wechselt zur Dorfansicht.
            advice:$"Läden und Leute in {town.Name} ansehen und bis zu {Townships.Wares} Waren aus dem Haus zum Verkauf mitnehmen"+(fetch>0?" oder aus den Läden etwas mitbringen.":"."));  // ↳ Was die Ansicht bietet, mit den Mitbringseln.
    }  // ↳ Ende von TownChoice
    // Zweite Zeile: Art, Größe und Abstand, bei der Stadt ohne doppeltes „Kleinstadt“.
    internal static string TownSub(Township town)=>(town.Town?"":town.Title+"   ·   ")+town.Size+"   ·   "+LandRing(town.At);  // ↳ Etwa „Mühlendorf   ·   Dorf mit etwa 250 Einwohnern   ·   4 Gebiete vom Hof“.
    // Wofür der Ort am besten zahlt, wie viele Warengruppen er sonst nimmt und wie viele Läden er hat, seit BP-012.08 auch, wie
    // viele davon Mitbringsel führen. Die ganze Liste steht in der Dorfansicht.
    internal static string TownAsks(Township town,int fetch=0){  // ↳ Für Auswahl und Probe.
        var best=town.Groups.Where(g=>town.Factor(g,false)>=1.3m).ToArray();int more=town.Groups.Count()-best.Length;  // ↳ Gruppen der Ortsart und übrige.
        return $"Zahlt am besten für {Joined(best.Select(Townships.GroupName))}"+(more>0?$"   ·   {Many(more,"weitere Warengruppe","weitere Warengruppen")}":"")+$"   ·   {Many(town.Shops.Length,"Laden","Läden")}"+  // ↳ Etwa „Zahlt am besten für Eingemachtes   ·   4 weitere Warengruppen   ·   5 Läden“,
            (fetch>0?$", {fetch} mit Mitbringseln":"");  // ↳ dazu „, 2 mit Mitbringseln“.
    }  // ↳ Ende von TownAsks
    // Aufzählung mit „und“ vor dem letzten Glied.
    static string Joined(IEnumerable<string> items){var a=items.ToArray();return a.Length<=1?string.Concat(a):string.Join(", ",a[..^1])+" und "+a[^1];}  // ↳ Etwa „Gemüse, Eier und Honig“.
    // Menge und Gruppe eines Wunschs, etwa „8 Stück Eier“.
    internal static string WishWhat(TownWish w)=>$"{w.Units} Stück {Townships.GroupName(w.Group)}";  // ↳ Für Streifen, Auswahl und Probe.
    // Wunsch der Woche für den Streifen der Dorfansicht: Kopfzeile, zweite Zeile, Text am Zeiger und ob er schon erfüllt ist.
    internal (string Head,string Line,string Tip,bool Granted) TownWishText(Township town,bool fulfils)=>  // ↳ Stand aus dem Kern.
        V.TownWishOn(town,F.Day) is {} w?WishText(town,w,V.WishGranted(town,w),fulfils):WishText(town,null,false,false);  // ↳ Wunsch dieser Woche oder keiner.
    // Texte eines Wunschs, auch für die Probe ohne Spielstand. Die zweite Zeile nennt Vorname, Beruf und Anlass und lässt erst
    // den Beruf, dann den Vornamen weg, wenn sie zu breit wird.
    internal (string Head,string Line,string Tip,bool Granted) WishText(Township town,TownWish? w,bool done,bool fulfils){  // ↳ Reine Textregel.
        if(w==null)return ($"Diese Woche hat in {town.Name} niemand einen besonderen Wunsch.","Ab Montag fragt vielleicht wieder jemand nach etwas Bestimmtem.",  // ↳ Ohne Wunsch.
            "Jede Woche wünscht sich in manchen Orten jemand eine bestimmte Menge einer Ware. Bringst du sie bis Sonntag in einem Gang, gibt es für diese Stück ein Viertel mehr.",false);  // ↳ Regel am Zeiger.
        string first=w.Person.Name.Split(' ')[0];  // ↳ Vorname.
        string head=done?$"Wunsch der Woche erfüllt   ·   {WishWhat(w)} für {first}":  // ↳ Schon gebracht.
            fulfils?$"Wunsch der Woche   ·   deine Auswahl erfüllt ihn, {w.Units} Stück mit 25 % mehr":$"Wunsch der Woche   ·   {WishWhat(w)} bis Sonntag   ·   25 % mehr";  // ↳ Offen.
        string line=done?$"{first} dankt dir. Ab Montag fragt vielleicht wieder jemand.":$"{first}, {w.Person.Job}: „{w.Reason}“";  // ↳ Dank oder Anlass.
        if(SkyWidth(line,14)>LandW)line=$"{first}: „{w.Reason}“";if(SkyWidth(line,14)>LandW)line=$"„{w.Reason}“";  // ↳ Kürzer, wenn die Zeile nicht passt.
        string tip=$"{w.Person.Name}, {w.Person.Job}: „{w.Reason}“   ·   Bring bis Sonntag in einem Gang {WishWhat(w)}, dann zahlt {first} je Stück ein Viertel mehr.";  // ↳ Ganze Regel.
        return (head,line,tip,done);  // ↳ Für Streifen und Probe.
    }  // ↳ Ende von WishText
    // Bisherige Gänge in diesen Ort.
    string TownVisits(Township town)=>S.Towns?.Visits.GetValueOrDefault(town.Id) is {} v?  // ↳ Aus dem Buch der Handelsgänge.
        $"{Many(v.Trips,"Gang","Gänge")} dorthin, zuletzt am Tag {v.Last}, zusammen {Euro.Show(v.Revenue)}":"Noch nichts dorthin verkauft.";  // ↳ Noch kein Besuch.

    // Die Dorfansicht rechts: Kopf, Geschichte, Läden und Leute, Bedarf, Waren mit Minus und Plus, Summe und „Losgehen“.
    void TownView(){  // ↳ Anstelle von Steuerung, Legende und Gebiet.
        var t=townAt;  // ↳ Gemerkter Ort.
        if(V.TownIn(t) is not {} town||!V.TownKnown(town)){landTown=false;LandControls(LandSpans[landZoom]);LandLegend();LandChoice(V.TractInfo(landPick));return;}  // ↳ Ohne erkundeten Ort die gewöhnliche Seite.
        bool market=Valley.TownMarket(town,F.Day);  // ↳ Heute Markt?
        T(town.Name,LandX,234,LandW-190,24,Ink,false,true);  // ↳ Name.
        if(TownMood(town) is {} mood){  // ↳ Stimmung als Abzeichen gleich hinter dem Namen (BP-012.06).
            var box=MoodBadge(town.Name,mood.Word);DrawRect(box,new Color(mood.Tone,.16f));DrawRect(box,new Color(mood.Tone,.6f),false,1);  // ↳ Zarte Fläche in der Farbe der Haltung.
            T(mood.Word,box.Position.X,234,box.Size.X,14,mood.Tone,true);hints.Add((box,"Stimmung im Ort",true,mood.Tip));  // ↳ Wort in der Mitte, Haltung und Wirkung am Zeiger.
        }  // ↳ Ende des Abzeichens
        T(market?"Heute Markttag":$"Markttag am {town.MarketName}",LandX+LandW-190,234,190,15,market?Green:Fade,false,false,true);  // ↳ Markttag rechts.
        T(TownSub(town),LandX,260,LandW,15,Green);Paragraph(town.Story,LandX,286,LandW,Ink,2,14,18);  // ↳ Art, Größe, Abstand und Geschichte.
        foreach(var c in TownChips(town,i=>ShopTip(town,i))){  // ↳ Kärtchen der Läden und Leute in zwei Reihen, Läden am Zeiger mit ihren Mitbringseln.
            var box=new Rect2(LandX+c.X,328+c.Row*32,c.W,26);DrawRect(box,new Color(Mint,.22f));DrawRect(box,new Color(Ink,.3f),false,1);  // ↳ Zarte Fläche mit Rand.
            T(c.Text,box.Position.X,341+c.Row*32,c.W,14,Ink,true);hints.Add((box,c.Label,true,c.Tip));  // ↳ Text in der Mitte und Erklärung am Zeiger.
        }  // ↳ Ende der Kärtchen
        DrawLine(new(LandX,392),new(LandX+LandW,392),Line,1);  // ↳ Trennt Ort und Handel.
        var wares=V.TownWares(town);var goods=V.TownGoodsOf(town);  // ↳ Passende Ware im Haus und Artikel der Läden zum Mitbringen (BP-012.08).
        foreach(var p in townPick.ToArray())if(wares.FirstOrDefault(w=>w.K==p.K&&w.Q==p.Q) is not {} w)SetPick(p.K,p.Q,0);else if(p.N>w.Free)SetPick(p.K,p.Q,w.Free);  // ↳ Verkaufte oder gebundene Ware fällt heraus.
        foreach(var b in townBuy.ToArray())if(goods.FirstOrDefault(r=>r.Good.Shop==b.Shop&&r.Good.Key==b.K) is not {} r)SetBuy(b.Shop,b.K,0);else if(b.N>r.Stock)SetBuy(b.Shop,b.K,r.Stock);  // ↳ Was der Ort nicht führt, fällt heraus, mehr als der Vorrat auch.
        if(goods.Count==0)townFetch=false;  // ↳ Ohne Artikel nur die gefragte Ware.
        var quote=V.PreviewTown(t,[..townPick],[..townBuy]);  // ↳ Angebot aus dem Kern mit den Mitbringseln für Wunschstreifen, Summe und „Losgehen“. Klicks wirken erst nach dem Bild.
        var (head,line,tip,granted)=TownWishText(town,quote.Wished>0);string strip="Wunsch der Woche";  // ↳ Wunsch der Woche in zwei Zeilen.
        if(V.TownWishOn(town,F.Day)==null){  // ↳ Woche ohne Wunsch: Platz für das, was der Ort sich merkt (BP-012.06).
            if(V.TownVoice(town) is {} voice){(head,line,tip)=VoiceText(town,voice,V.TownEffect(town),V.TownRecollections(town).Where(x=>x.Active).OrderByDescending(x=>Math.Abs(x.Strength)).Take(3).Select(MemoryLineText));strip="Was man im Ort sagt";}  // ↳ Wirkung, Satz und die stärksten Erinnerungen.
            else if(V.TownRemembers(town)){line=$"Dein Besuch spricht sich bis morgen in {town.Name} herum.";tip+=" Was du heute gebracht hast, merken sich die Leute ab morgen.";}  // ↳ Erinnerungen von heute wirken erst morgen.
        }  // ↳ Ende der Woche ohne Wunsch
        T(head,LandX,405,LandW,15,granted||quote.Wished>0?Green:Ink,false,true);T(line,LandX,424,LandW,14,Fade);  // ↳ Menge und Aufschlag oder Wirkung, darunter Person und Anlass oder Satz.
        hints.Add((new Rect2(LandX,395,LandW,38),strip,true,tip));  // ↳ Ganzer Text am Zeiger.
        TabButton(LandX,437,TownTab,28,"Heute gefragt",()=>townFetch=false,!townFetch,size:16,control:"Dorf Heute gefragt",advice:$"Ware aus deinem Haus, nach der {town.Name} heute fragt.");  // ↳ Reiter für den Verkauf.
        TabButton(LandX+TownTab+6,437,TownTab,28,"Mitbringen",()=>townFetch=true,goods.Count>0?null:$"In {town.Name} führt kein Laden etwas für den Hof.",townFetch,size:16,control:"Dorf Mitbringen",  // ↳ Reiter für den Einkauf, ohne Artikel gesperrt mit Grund (BP-012.08).
            advice:$"Saatgut, Gläser oder Futter aus den Läden in {town.Name} mitbringen. Bezahlt wird bei der Rückkehr.");  // ↳ Was der Reiter zeigt.
        if(townFetch)FetchList(town,t,goods);else SaleList(town,t,wares);  // ↳ Liste des gewählten Reiters.
        if(townCart){CartFoot(town);return;}  // ↳ Mit dem Fuhrmann gelten Summe, Hinweis und Start der Fuhre (BP-012.07).
        int units=quote.Units,fetch=quote.Fetch;bool chosen=townPick.Count>0||townBuy.Count>0;var gate=V.Gate(t);int walk=gate is {} g?Townships.Walk(t,g):0;  // ↳ Stück hin und zurück, ob etwas gewählt ist, und Weg.
        T(chosen?TownSum(town.Name,units,quote.Total,quote.Home,fetch,quote.Spend,quote.Buys.Sum(b=>b.Market)):"Noch nichts gewählt",LandX,690,LandW,16,Ink,false,true);  // ↳ Summe mit den Mitbringseln (BP-012.08).
        bool told=chosen&&!quote.Ok||V.TownToday(town);  // ↳ Ein Sperrgrund, der zur Auswahl oder zum Tag gehört.
        T(told?quote.Problem:!chosen?(townFetch?FetchHowTo:$"Wähle mit + bis zu {Townships.Wares} Waren. Was mitgeht, bleibt bis zur Rückkehr gebunden."):  // ↳ Sperrgrund oder Anleitung des Reiters.
            $"{walk} Min. hin, {(town.Town?Townships.TownStay:Townships.Stay)} Min. dort, {walk} Min. zurück   ·   {Settled(units,fetch,"das Geld kommt mit dir zurück")}",LandX,713,LandW,14,told?Rust:Fade);  // ↳ Dauer des Gangs und wann abgerechnet wird.
        Button(LandX,736,LandW-TownSwitch-8,38,$"Losgehen{(quote.Minutes>0?$"   ·   {quote.Minutes} Min.":"")}",()=>{if(App.Act(V.GoToTown(quote),true)){townPick.Clear();townBuy.Clear();App.Open("");}},  // ↳ Startet genau das gezeigte Angebot, rechts bleibt Platz für den Wechsel zur Fuhre.
            blocked:quote.Ok?null:quote.Problem,primary:quote.Ok,size:17,control:"Ins Dorf losgehen",  // ↳ Sperrgrund aus dem Kern.
            advice:GoAdvice(town.Name,units,fetch));  // ↳ Was der Gang bringt, mit den Mitbringseln.
        Button(LandX+LandW-TownSwitch,736,TownSwitch,38,V.Carter.Job,()=>townCart=true,size:16,control:"Dorf Fuhrmann",  // ↳ Wechselt zur Fuhre, die Auswahl bleibt.
            advice:$"Ware dem Wagen mitgeben statt selbst zu gehen: bis zu {Valley.CarterLimit} Stück, Fuhrlohn vorab, zurück vor 21 Uhr, sonntags nicht.");  // ↳ Was die Fuhre anders macht.
    }  // ↳ Ende von TownView
    // Liste „Heute gefragt“: Bedarf des Orts und die Waren aus dem Haus mit Güte, Preis dort und im Tal, Minus und Plus.
    void SaleList(Township town,Tract t,IReadOnlyList<TownWare> wares){  // ↳ Unter dem Reiter „Heute gefragt“, bis BP-012.08 fester Teil von TownView.
        int pages=Math.Max(1,(wares.Count+TownRows-1)/TownRows);townPage=Math.Clamp(townPage,0,pages-1);  // ↳ Seiten der Liste.
        if(pages>1){  // ↳ Blättern nur bei mehr Waren als Zeilen.
            T($"{townPage+1} / {pages}",LandX+LandW-128,450,40,14,Fade,true);  // ↳ Seite.
            Button(LandX+LandW-80,438,36,28,"‹",()=>townPage--,blocked:townPage>0?null:"Das ist schon der Anfang der Liste.",control:"Dorf Waren zurück");  // ↳ Vorige Seite.
            Button(LandX+LandW-36,438,36,28,"›",()=>townPage++,blocked:townPage+1<pages?null:"Weitere Waren gibt es nicht.",control:"Dorf Waren weiter");  // ↳ Nächste Seite.
        }  // ↳ Ende des Blätterns
        Paragraph(TownDemand(town,g=>V.TownRoom(town,g,F.Day)),LandX,472,LandW,Fade,2,14,16);  // ↳ Bedarf je Gruppe heute, bei der Stadt in zwei Zeilen.
        if(wares.Count==0)Hint($"Im Haus liegt nichts, wonach {town.Name} fragt. Ernte, Vorräte und Funde erscheinen hier, sobald sie im Lager sind.",LandX,520,LandW,Fade,15,20);  // ↳ Ehrlich statt leer.
        float y=516;  // ↳ Mitte der ersten Zeile.
        foreach(var w in wares.Skip(townPage*TownRows).Take(TownRows)){  // ↳ Waren dieser Seite.
            int n=Picked(w.K,w.Q);string id=$"{w.K} {w.Q}";  // ↳ Gewählte Stück und Kennung für die Bedienung.
            Icon(w.K,LandX+16,y,28);T(w.Name,LandX+38,y-8,220,15,Ink);T($"Güte {Valley.Content.Quality[w.Q]}   ·   {w.Free} frei",LandX+38,y+10,220,13,Fade);  // ↳ Ware, Güte und freie Stück.
            T($"{Euro.Show(w.Price)} je Stück",LandX+262,y-8,170,15,w.Price>w.Home?Green:Ink);T(w.Home>0?$"Talmarkt {Euro.Show(w.Home)}":"ohne Talmarktpreis",LandX+262,y+10,170,13,Fade);  // ↳ Preis dort und im Tal.
            string? more=V.TownPickIssue(t,PickWith(w.K,w.Q,n+1),townCart) is {Length:>0} issue?issue:null;  // ↳ Grund aus dem Kern, warum kein weiteres Stück passt, mit der Grenze der gewählten Lieferart.
            Button(LandX+LandW-150,y-17,40,34,"−",()=>SetPick(w.K,w.Q,n-1),blocked:n>0?null:"Von dieser Ware ist nichts gewählt.",control:"Dorf weniger "+id);  // ↳ Ein Stück weniger.
            Button(LandX+LandW-104,y-17,58,34,n.ToString(),()=>SetPick(w.K,w.Q,n>0?0:MostPick(t,w)),size:16,control:"Dorf alle "+id,  // ↳ Wechselt zwischen nichts und so viel wie möglich.
                advice:townCart?"Wechselt zwischen nichts und so viel, wie frei ist, der Ort heute nimmt und auf den Wagen passt.":"Wechselt zwischen nichts und so viel, wie frei ist, der Ort heute nimmt und du tragen kannst.");  // ↳ Was der Klick tut.
            Button(LandX+LandW-40,y-17,40,34,"+",()=>SetPick(w.K,w.Q,n+1),blocked:more,control:"Dorf mehr "+id);  // ↳ Ein Stück mehr.
            y+=36;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Waren
    }  // ↳ Ende von SaleList
    // BP-012.08 · Liste „Mitbringen“: Artikel der Läden mit Laden, Vorrat, Preis im Ort und im Fachmarkt, Minus, Menge und Plus.
    // Der Zeiger über dem Namen nennt, wer den Laden führt, und den Satz zur Ware. Sperrgründe stammen aus TownBuyIssue.
    void FetchList(Township town,Tract t,IReadOnlyList<TownGoodRow> goods){  // ↳ Unter dem Reiter „Mitbringen“.
        int pages=Math.Max(1,(goods.Count+TownRows-1)/TownRows);townBuyPage=Math.Clamp(townBuyPage,0,pages-1);  // ↳ Seiten der Liste.
        if(pages>1){  // ↳ Blättern nur bei mehr Artikeln als Zeilen.
            T($"{townBuyPage+1} / {pages}",LandX+LandW-128,450,40,14,Fade,true);  // ↳ Seite.
            Button(LandX+LandW-80,438,36,28,"‹",()=>townBuyPage--,blocked:townBuyPage>0?null:"Das ist schon der Anfang der Liste.",control:"Dorf Mitbringsel zurück");  // ↳ Vorige Seite.
            Button(LandX+LandW-36,438,36,28,"›",()=>townBuyPage++,blocked:townBuyPage+1<pages?null:"Weitere Waren gibt es nicht.",control:"Dorf Mitbringsel weiter");  // ↳ Nächste Seite.
        }  // ↳ Ende des Blätterns
        Paragraph(FetchIntro(town.Name,goods.Select(r=>r.ShopName).Distinct(),V.TownShopPoints(town)),LandX,472,LandW,Fade,2,14,16);  // ↳ Läden, Bezahlung und Nachlass.
        float y=516;  // ↳ Mitte der ersten Zeile.
        foreach(var r in goods.Skip(townBuyPage*TownRows).Take(TownRows)){  // ↳ Artikel dieser Seite.
            var g=r.Good;int n=Bought(g.Shop,g.Key);string id=$"{g.Shop} {g.Key}";  // ↳ Gewählte Stück und Kennung für die Bedienung.
            Icon(ProductIcon(Valley.RangeGoods[g.Key]),LandX+16,y,28);T(r.Name,LandX+38,y-8,220,15,Ink);T($"{r.ShopName}   ·   {r.Stock} vorrätig",LandX+38,y+10,220,13,Fade);  // ↳ Artikel mit dem Bild des Fachmarkts, Laden und Vorrat des Tages.
            T($"{Euro.Show(r.Price)} je Stück",LandX+262,y-8,170,15,r.Price<r.Market?Green:Ink);T($"Fachmarkt {Euro.Show(r.Market)}",LandX+262,y+10,170,13,Fade);  // ↳ Preis im Ort, günstiger in Grün, und im Fachmarkt.
            hints.Add((new Rect2(LandX,y-18,258,36),"Mitbringsel "+id,true,FetchTip(town,r)));  // ↳ Wer den Laden führt und was sie zur Ware sagt.
            string? more=V.TownBuyIssue(t,BuyWith(g.Shop,g.Key,n+1),townCart) is {Length:>0} issue?issue:null;  // ↳ Grund aus dem Kern, warum kein weiteres Stück geht, mit der Grenze der gewählten Lieferart.
            Button(LandX+LandW-150,y-17,40,34,"−",()=>SetBuy(g.Shop,g.Key,n-1),blocked:n>0?null:"Von dieser Ware ist nichts gewählt.",control:"Dorf weniger mitbringen "+id);  // ↳ Ein Stück weniger.
            Button(LandX+LandW-104,y-17,58,34,n.ToString(),()=>SetBuy(g.Shop,g.Key,n>0?0:MostBuy(t,r)),size:16,control:"Dorf alle mitbringen "+id,  // ↳ Wechselt zwischen nichts und so viel wie möglich.
                advice:townCart?"Wechselt zwischen nichts und so viel, wie der Laden heute abgibt, am Hof Platz hat und auf den Wagen passt.":"Wechselt zwischen nichts und so viel, wie der Laden heute abgibt, am Hof Platz hat und du tragen kannst.");  // ↳ Was der Klick tut.
            Button(LandX+LandW-40,y-17,40,34,"+",()=>SetBuy(g.Shop,g.Key,n+1),blocked:more,control:"Dorf mehr mitbringen "+id);  // ↳ Ein Stück mehr.
            y+=36;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Artikel
    }  // ↳ Ende von FetchList
    // BP-012.07 · Unterer Teil der Dorfansicht mit dem Fuhrmann: Summe mit Fuhrlohn, Abfahrt und Rückkehr oder Sperrgrund,
    // „Fuhre schicken“ und der Weg zurück zum Gang. Zahlen und Sperrgründe stammen aus PreviewCarter im Spielkern. Seit
    // BP-012.08 nimmt die Fuhre die Mitbringsel als Rückfracht mit.
    void CartFoot(Township town){  // ↳ Anstelle von Summe, Hinweis und „Losgehen“.
        var cart=V.PreviewCarter(town.At,[..townPick],[..townBuy]);string who=$"{V.Carter.Job} {V.Carter.Name.Split(' ')[0]}";bool chosen=townPick.Count>0||townBuy.Count>0;  // ↳ Angebot aus dem Kern mit Rückfracht, wer fährt und ob etwas gewählt ist.
        T(chosen?CartSum(town.Name,cart.Units,cart.Total,cart.Fetch,cart.Spend,cart.Fee):$"{who} fährt für dich",LandX,690,LandW,16,Ink,false,true);  // ↳ Summe mit Rückfracht und Fuhrlohn.
        bool told=chosen&&!cart.Ok||V.CarterRun!=null||V.CarterToday||V.TownToday(town)||Valley.Weekday(F.Day)==Valley.CarterSunday;  // ↳ Ein Sperrgrund, der zur Auswahl oder zum Tag gehört.
        T(told?cart.Problem:!chosen?(townFetch?CartHowTo:$"Wähle bis zu {Townships.Wares} Waren mit zusammen {Valley.CarterLimit} Stück. Der Fuhrlohn wird bei der Abfahrt bezahlt."):  // ↳ Sperrgrund oder Anleitung des Reiters.
            $"Abfahrt jetzt, zurück gegen {Valley.Clock(cart.Back)} Uhr   ·   {Settled(cart.Units,cart.Fetch,"das Geld kommt mit dem Wagen")}",LandX,713,LandW,14,told?Rust:Fade);  // ↳ Abfahrt, Rückkehr und wann abgerechnet wird.
        Button(LandX,736,LandW-TownSwitch-8,38,chosen?$"Fuhre schicken   ·   {Euro.Show(cart.Fee)}":"Fuhre schicken",()=>{if(App.Act(V.SendCarter(cart),true)){townPick.Clear();townBuy.Clear();townCart=false;}},  // ↳ Schickt genau das gezeigte Angebot los, die Ansicht bleibt offen.
            blocked:cart.Ok?null:cart.Problem,primary:cart.Ok,size:17,control:"Fuhrmann schicken",  // ↳ Sperrgrund aus dem Kern.
            advice:CartAdvice(who,town.Name,cart.Units,cart.Fetch));  // ↳ Was die Fuhre bringt, mit der Rückfracht.
        Button(LandX+LandW-TownSwitch,736,TownSwitch,38,"Zu Fuß",()=>townCart=false,size:16,control:"Dorf zu Fuß",  // ↳ Zurück zum Gang zu Fuß, die Auswahl bleibt.
            advice:"Die Ware selbst mit Korb oder Schubkarre hinbringen, ohne Fuhrlohn.");  // ↳ Was der Gang anders macht.
    }  // ↳ Ende von CartFoot
    // BP-012.08 · Summe unter der Liste: der Verkauf mit dem Preis am Talmarkt, die Mitbringsel mit dem Preis im Fachmarkt,
    // beides zusammen kürzer. Auch für die Probe.
    internal static string TownSum(string town,int units,decimal total,decimal home,int fetch,decimal spend,decimal market)=>  // ↳ Reine Textregel.
        fetch==0?$"{units} Stück   ·   {Euro.Show(total)} in {town} statt {Euro.Show(home)} am Talmarkt":  // ↳ Nur Verkauf wie bisher.
        units==0?$"Mitbringen {fetch} Stück für {Euro.Show(spend)} statt {Euro.Show(market)} im Fachmarkt":  // ↳ Nur Einkauf.
        $"{units} Stück für {Euro.Show(total)}   ·   mitbringen {fetch} Stück für {Euro.Show(spend)}";  // ↳ Beides.
    // Summe der Fuhre mit Rückfracht und Fuhrlohn, auch für die Probe.
    internal static string CartSum(string town,int units,decimal total,int fetch,decimal spend,decimal fee)=>  // ↳ Reine Textregel.
        fetch==0?$"{units} Stück   ·   {Euro.Show(total)} in {town}   ·   Fuhrlohn {Euro.Show(fee)}":  // ↳ Nur Verkauf wie bisher.
        units==0?$"Rückfracht {fetch} Stück für {Euro.Show(spend)}   ·   Fuhrlohn {Euro.Show(fee)}":  // ↳ Nur Rückfracht.
        $"{units} Stück für {Euro.Show(total)}   ·   Rückfracht {fetch} für {Euro.Show(spend)}   ·   Fuhrlohn {Euro.Show(fee)}";  // ↳ Beides.
    // Wann abgerechnet wird: beim reinen Verkauf der Satz der Lieferart, mit Mitbringseln bei der Rückkehr.
    internal static string Settled(int units,int fetch,string sale)=>fetch==0?sale:units==0?"bezahlt wird bei der Rückkehr":"abgerechnet wird bei der Rückkehr";  // ↳ Für Gang und Fuhre.
    // Anleitung unter der leeren Liste „Mitbringen“ zu Fuß und mit dem Fuhrmann.
    internal static readonly string FetchHowTo=$"Wähle mit + bis zu {Townships.Wares} Waren zum Mitbringen. Bezahlt wird erst bei der Rückkehr.",  // ↳ Zu Fuß.
        CartHowTo=$"Wähle bis zu {Townships.Wares} Waren als Rückfracht. Fuhrlohn bei der Abfahrt, die Ware bei der Rückkehr.";  // ↳ Mit dem Fuhrmann.
    // Rat an „Losgehen“ je nach Auswahl.
    internal static string GoAdvice(string town,int units,int fetch)=>  // ↳ Reine Textregel.
        fetch==0?$"Mit {units} Stück nach {town} gehen und dort an die Läden verkaufen. Die Ware bleibt bis zur Rückkehr gebunden.":  // ↳ Wie bisher.
        units==0?$"Nach {town} gehen und {fetch} Stück aus den Läden mitbringen. Bezahlt wird bei der Rückkehr zum Preis von heute.":  // ↳ Nur Einkauf.
        $"Mit {units} Stück nach {town} gehen, dort verkaufen und {fetch} Stück mitbringen. Abgerechnet wird bei der Rückkehr.";  // ↳ Beides.
    // Rat an „Fuhre schicken“ je nach Auswahl.
    internal static string CartAdvice(string who,string town,int units,int fetch)=>  // ↳ Reine Textregel.
        fetch==0?$"{who} bringt {units} Stück nach {town} und verkauft sie dort. Der Fuhrlohn geht jetzt ab, das Geld kommt mit dem Wagen zurück.":  // ↳ Wie bisher.
        units==0?$"{who} holt {fetch} Stück aus {town}. Der Fuhrlohn geht jetzt ab, die Rückfracht bezahlst du bei der Rückkehr.":  // ↳ Nur Rückfracht.
        $"{who} bringt {units} Stück nach {town}, verkauft sie und bringt {fetch} Stück mit. Der Fuhrlohn geht jetzt ab, abgerechnet wird bei der Rückkehr.";  // ↳ Beides.
    // Zeile über der Liste „Mitbringen“: Läden mit Artikeln, wann bezahlt wird und ob der Ort nachlässt oder aufschlägt.
    internal static string FetchIntro(string town,IEnumerable<string> shops,int points)=>  // ↳ Auch für die Probe.
        $"Zum Mitbringen: {Joined(shops)}   ·   bezahlt wird bei der Rückkehr"+(points>0?$"   ·   {town} lässt dir {points} % nach":points<0?$"   ·   {town} schlägt {-points} % auf":"");  // ↳ Haltung des Orts wie beim Verkauf (BP-012.06).
    // Zeiger über einem Artikel: wer den Laden führt, der Satz zur Ware und die Regel für Vorrat und Bezahlung.
    internal static string FetchTip(Township town,TownGoodRow r){  // ↳ Auch für die Probe.
        var p=town.People[Array.FindIndex(town.Shops,s=>s.Key==r.Good.Shop)];  // ↳ Wer den Laden führt.
        return $"{p.Name}, {p.Job}: „{r.Good.Line}“   ·   {r.ShopName} gibt heute bis zu {r.Stock} Stück ab, bezahlt wird bei der Rückkehr zum Preis von heute.";  // ↳ Satz und Regel.
    }  // ↳ Ende von FetchTip
    // Zeiger an einem Laden: wer ihn führt und wonach er fragt, dazu seine Mitbringsel. Passen sie nicht mehr in vier Zeilen,
    // nennt der Zeiger nur ihre Zahl, die Liste „Mitbringen“ zeigt sie ganz.
    internal string ShopTip(Township town,int i,uint? seed=null){  // ↳ Für Kärtchen und Probe, ohne Startwert für den Hof im Spiel.
        string tip=TownShopTip(town.Shops[i],town.People[i]);var names=TownGoods.At(seed??S.Seed,town,town.Shops[i]).Select(g=>Valley.TownGoodName(g.Key)).ToArray();  // ↳ Grundtext und Artikel.
        if(names.Length==0)return tip;  // ↳ Laden ohne Mitbringsel.
        string full=$"{tip}   ·   zum Mitbringen {Joined(names)}";  // ↳ Mit allen Artikeln.
        return Rows(full,490,15).Count<=4?full:$"{tip}   ·   {Many(names.Length,"Ware","Waren")} zum Mitbringen";  // ↳ Sonst nur ihre Zahl.
    }  // ↳ Ende von ShopTip
    // BP-012.06 · Platz für das Wort der Stimmung rechts in der Markttagszeile der Auswahl auf der Karte.
    internal const int MoodRoom=120;  // ↳ Breiter als das längste Wort „enttäuscht“ in 15 Punkten.
    // Stimmung eines Orts, der sich an den Hof erinnert: Wort und Farbe wie in der Hofchronik, am Zeiger Haltung, Wirkung auf
    // die Preise und die Regel für Beginn und Verfall. Null, solange keine Erinnerung wirkt, also auch am Tag des ersten Gangs.
    internal (string Word,Color Tone,string Tip)? TownMood(Township town){  // ↳ Für Kopf der Dorfansicht, Auswahl auf der Karte und Probe.
        if(V.TownVoice(town)==null)return null;  // ↳ Erst ab dem Morgen nach dem ersten Gang.
        int a=V.TownAttitude(town);string word=Valley.MoodWord(a);  // ↳ Haltung und Wort.
        return (word,MemoryTone(a,true),MoodTip(town,word,a,V.TownEffect(town)));  // ↳ Wort, Farbe und Erklärung.
    }  // ↳ Ende von TownMood
    // Erklärung der Stimmung am Zeiger, auch für die Probe ohne Spielstand.
    internal static string MoodTip(Township town,string word,int attitude,string effect)=>  // ↳ Reine Textregel.
        $"Stimmung in {town.Name}: {word}, Haltung {MemoryPoints(attitude)}   ·   {effect}   ·   Neue Erinnerungen wirken ab dem nächsten Morgen "+  // ↳ Stand und Wirkung.
        "und verblassen mit der Zeit, die Preise im Ort ändern sich höchstens um 6 %.";  // ↳ Regel.
    // Fläche des Abzeichens hinter dem Namen in der Dorfansicht.
    internal Rect2 MoodBadge(string name,string word){float x=LandX+SkyWidth(name,24,true)+14,w=SkyWidth(word,14)+20;return new(x,222,w,24);}  // ↳ Gleich hinter dem Namen, für Ansicht und Probe.
    // Satz in Anführungszeichen, eingebettete Anführungszeichen werden zu einfachen.
    internal static string Quoted(string said)=>"„"+said.Replace('„','‚').Replace('“','‘')+"“";  // ↳ Etwa „Bei ‚Hühnerei‘ hattest du zuletzt beste Ware dabei.“
    // Streifen der Dorfansicht in Wochen ohne Wunsch, wenn der Ort sich erinnert: Kopf mit der Wirkung auf die Preise, darunter
    // der Satz der Person, die über die stärkste Erinnerung spricht, am Zeiger dazu bis zu drei Erinnerungen, so viele in vier
    // Zeilen passen. Zu breite Zeilen lassen erst den Beruf, dann den Vornamen weg, der Kopf erst „an deinen Hof“, dann den
    // Namen. Auch für die Probe.
    internal (string Head,string Line,string Tip) VoiceText(Township town,(Townsfolk Person,string Saying,string Line) voice,string effect,IEnumerable<string> lines){  // ↳ Reine Textregel.
        string head=$"{town.Name} erinnert sich an deinen Hof   ·   {effect}";  // ↳ Ort und Wirkung.
        if(SkyWidth(head,15,true)>LandW)head=$"{town.Name} erinnert sich   ·   {effect}";if(SkyWidth(head,15,true)>LandW)head=effect;  // ↳ Kürzer, wenn der Kopf nicht passt.
        string first=voice.Person.Name.Split(' ')[0],said=Quoted(voice.Saying),line=$"{first}, {voice.Person.Job}: {said}";  // ↳ Vorname, Beruf und Satz.
        if(SkyWidth(line,14)>LandW)line=$"{first}: {said}";if(SkyWidth(line,14)>LandW)line=said;  // ↳ Kürzer, wenn die Zeile nicht passt.
        var told=lines.ToList();string tip;  // ↳ Erinnerungen in Reihenfolge der Stärke.
        do{tip=$"{voice.Person.Name}, {voice.Person.Job}: {said}"+(told.Count>0?$"   ·   In Erinnerung: {string.Join("; ",told)}":"");if(told.Count>0)told.RemoveAt(told.Count-1);}  // ↳ Wer spricht und woran sich der Ort erinnert.
        while(Rows(tip,490,15).Count>4&&tip.Contains("In Erinnerung: ",StringComparison.Ordinal));  // ↳ Die schwächste fällt weg, bis der Text am Zeiger in vier Zeilen passt.
        return (head,line,tip);  // ↳ Für Streifen und Probe.
    }  // ↳ Ende von VoiceText
    // Kärtchen der Dorfansicht: erst die Läden, im Dorf dann die übrigen Leute mit Vorname und Beruf in der zweiten Reihe. Was über
    // zwei Reihen hinausginge, bekommt Reihe 2 und bleibt unsichtbar, die Probe lehnt das für jeden erzeugten Ort ab. Die
    // Dorfansicht gibt mit shopTip den Zeiger der Läden samt Mitbringseln vor (BP-012.08).
    internal (string Text,string Label,string Tip,int Row,float X,float W)[] TownChips(Township town,Func<int,string>? shopTip=null){  // ↳ Lage relativ zum linken Rand der Spalte.
        var chips=new List<(string,string,string,int,float,float)>();float x=0;int row=0;  // ↳ Kärtchen und Lage des nächsten.
        void Add(string text,string label,string tip,bool person,string? brief=null){  // ↳ Ein Kärtchen, bei Leuten zur Not nur mit Vornamen.
            if(person&&row==0){row++;x=0;}  // ↳ Die Leute beginnen in der zweiten Reihe.
            if(brief!=null&&x+SkyWidth(text,14)+20>LandW)text=brief;  // ↳ Passt Vorname mit Beruf nicht mehr, reicht der Vorname. Der Beruf steht am Zeiger.
            float w=SkyWidth(text,14)+20;  // ↳ Breite nach Text.
            if(x+w>LandW){row++;x=0;}  // ↳ Umbruch, sobald die Reihe voll ist.
            chips.Add((text,label,tip,Math.Min(row,2),x,w));x+=w+8;  // ↳ Mit Abstand zum nächsten.
        }  // ↳ Ende von Add
        for(int i=0;i<town.Shops.Length;i++)Add(town.Shops[i].Name,"Laden "+town.Shops[i].Name,shopTip?.Invoke(i)??TownShopTip(town.Shops[i],town.People[i]),false);  // ↳ Läden mit der Person, die sie führt, in der Dorfansicht mit ihren Mitbringseln.
        if(!town.Town)foreach(var p in town.People.Skip(town.Shops.Length))Add($"{p.Name.Split(' ')[0]}, {p.Job}","Person "+p.Name,$"{p.Name}, {p.Job}: „{p.Line}“",true,p.Name.Split(' ')[0]);  // ↳ Vorname und Beruf. In der Stadt füllen die Läden beide Reihen.
        return [..chips];  // ↳ In Lesereihenfolge.
    }  // ↳ Ende von TownChips
    // Erklärung eines Ladens: wer ihn führt, was die Person sagt und wonach der Laden fragt.
    internal static string TownShopTip(TownShop s,Townsfolk p)=>$"{p.Name}, {p.Job}: „{p.Line}“   ·   "+(s.Wants.Length>0?$"fragt nach {Joined(s.Wants.Select(Townships.GroupName))}":"kauft nichts vom Hof");  // ↳ Für Zeiger und Probe, ein Laden ohne Warengruppe ohne leeres „fragt nach“.
    // Was der Ort heute noch nimmt, je Gruppe, besonders gefragte zuerst. Die Probe misst die Zeile mit dem größten Bedarf.
    internal static string TownDemand(Township town,Func<string,int> room)=>"Nimmt heute noch:   "+string.Join("   ·   ",town.Groups.OrderByDescending(g=>town.Factor(g,false))  // ↳ Gruppe und Stück.
        .Select(g=>room(g) is var n&&n>0?$"{Townships.GroupName(g)}\u00A0{n}":$"{Townships.GroupName(g)}\u00A0satt"));  // ↳ Satt, wenn heute nichts mehr geht. Geschützte Leerzeichen halten Ware und Menge beim Umbruch zusammen (BP-105.06).
}  // ↳ Ende von Hud
