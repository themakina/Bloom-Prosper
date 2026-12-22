using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Geschenke an Dorfhaushalte (BP-058.16). Ein Geschenk ist ein Stück aus dem Hoflager. Es verlässt den Bestand wie ein
// Stück für die Dorfschau: Der Anteil am Einkaufswert der Charge wandert in den Eigenverbrauch, kein Haushalt zahlt.
// Die Wirkung hängt von den Vorlieben der Person ab und bleibt eine private Freundschaftssache ohne Preis- oder Vertrauenswirkung.

// Ein Stück aus dem Hoflager, das sich verschenken ließe, mit seiner Wirkung, soweit die Hoffigur sie kennt.
public sealed record GiftChoice(int Lot,string Item,string Name,int Grade,int Free,int Until,GiftTaste Taste,bool Known,int Points,string Block);  // ↳ Zeile der Geschenkauswahl

// Vorschau eines Geschenks. Bucht nichts. Taste und Points zeigt die Bedienung nur, wenn Known gilt.
public sealed record GiftPlan(int Person,int Lot,string Item,int Grade,GiftTaste Taste,bool Known,int Points,bool Birthday,string Block)  // ↳ Geplantes Geschenk
{  // ↳ Beginn von GiftPlan
    public bool Ok=>Block=="";  // ↳ Das Geschenk ist möglich
}  // ↳ Ende von GiftPlan

public sealed partial class Valley  // ↳ Ergänzt das Tal um Geschenke
{  // ↳ Beginn von Valley
    public const int GiftLoved=45,GiftLiked=20,GiftNeutral=10,GiftDisliked=-20,GiftGrade=5,GiftBirthday=3,GiftWeek=7;  // ↳ Punkte je Vorliebe, Zuschlag je Güte, Geburtstagsfaktor und Wochenlänge
    public static readonly string[] TasteNames=["Mag es nicht","Neutral","Mag es","Lieblingsgeschenk"];  // ↳ Anzeigenamen der Vorlieben in der Reihenfolge von GiftTaste

    // Vorliebe einer Person für eine Ware: Abneigung vor Lieblingsgeschenk. „Mag es“ gilt für Waren, die der Haushalt an der
    // Haustür bevorzugt kauft (Favorite), und für Waren derselben Schauklasse wie ein Lieblingsgeschenk. Eingemachtes aus einer
    // abgelehnten Ware lehnt die Person dabei ebenso ab, etwa Zwiebelconfit im Café, sonst widerspräche „Mag es“ dem Grund der
    // Abneigung. Was ihr Haushalt selbst gern kauft, wie Karpfenfond am Marktstand, bleibt beliebt. Alles andere ist neutral.
    public GiftTaste Taste(int id,string k){  // ↳ Wirkung einer Ware als Geschenk
        if(id is <2 or >5||!Content.Goods.ContainsKey(k))return GiftTaste.Neutral;  // ↳ Unbekannte Personen und Waren bleiben neutral
        var card=FriendCards.Card(id);  // ↳ Feste Angaben der Person
        if(card.Dislikes.Contains(k))return GiftTaste.Disliked;  // ↳ Die feste Abneigung der Person
        if(card.Loves.Contains(k))return GiftTaste.Loved;  // ↳ Eines der wenigen Lieblingsgeschenke
        if(Favorite(id,k))return GiftTaste.Liked;  // ↳ Was der Haushalt an der Haustür gern kauft, mag er auch geschenkt
        if(Content.Recipe(k)&&card.Dislikes.Contains(Content.Goods[k].Input))return GiftTaste.Disliked;  // ↳ Sonst Eingemachtes aus der abgelehnten Ware, mit demselben Grund beim Schenken.
        var kind=ShowBook.ClassOf(k);  // ↳ Schauklasse der Ware
        return kind!=null&&kind.Items.Any(x=>x!=k&&card.Loves.Contains(x))?GiftTaste.Liked:GiftTaste.Neutral;  // ↳ Verwandte Waren eines Lieblingsgeschenks mag die Person ebenfalls
    }  // ↳ Ende von Taste
    // Bekannt ist eine Vorliebe ab Gute Nachbarschaft, eine Lieblingsware schon ab Nachbarschaft, sonst nach dem ersten Geschenk dieser Ware.
    public bool TasteKnown(int id,string k)=>FriendLevel(id)>=2||FriendLevel(id)>=1&&Taste(id,k)==GiftTaste.Loved||FriendOf(id)?.Learned.Contains(k)==true;  // ↳ Darf die Bedienung die Wirkung nennen
    public IReadOnlyList<string> Loved(int id)=>id is <2 or >5?[]:Content.Goods.Keys.Where(k=>Produce(k)&&Taste(id,k)==GiftTaste.Loved)  // ↳ Lieblingswaren einer Person
        .OrderBy(k=>Content.Goods[k].Name,StringComparer.Ordinal).ToArray();  // ↳ Nach Namen geordnet
    public IReadOnlyList<string> LovedNames(int id)=>Loved(id).Select(k=>Content.Goods[k].Name).ToArray();  // ↳ Namen der Lieblingswaren für Brief und Anzeige
    public static int GiftPoints(GiftTaste taste,int grade,bool birthday){  // ↳ Punkte eines Geschenks
        int points=taste switch{GiftTaste.Loved=>GiftLoved+GiftGrade*grade,GiftTaste.Liked=>GiftLiked+GiftGrade*grade,  // ↳ Lieblingsware und verwandte Ware steigen mit der Güte
            GiftTaste.Disliked=>GiftDisliked,_=>GiftNeutral};  // ↳ Abneigung kostet Punkte, Neutrales bringt wenig
        return birthday&&points>0?points*GiftBirthday:points;  // ↳ Am Geburtstag zählt ein gutes Geschenk dreifach
    }  // ↳ Ende von GiftPoints

    // Gründe gegen ein Geschenk, die nicht von der Ware abhängen: Begegnung, heute schon beschenkt, Wochenlimit.
    public string GiftBlock(int id){  // ↳ Grund gegen ein Geschenk an die Person, leer wenn möglich
        string meet=MeetBlock(id);  // ↳ Zuerst die Begegnung
        if(meet!="")return meet;  // ↳ Ohne Begegnung kein Geschenk
        var f=FriendOf(id);  // ↳ Bisherige Freundschaft
        if(f!=null&&(f.Gifts.Contains(F.Day)||f.BirthdayGift==F.Day))return $"{Who(id)} hat heute schon ein Geschenk von dir bekommen.";  // ↳ Höchstens ein Geschenk je Tag
        if(BirthdayToday(id))return "";  // ↳ Das Geburtstagsgeschenk zählt nicht zum Wochenlimit
        var week=f?.Gifts.Where(d=>d>F.Day-GiftWeek).Order().ToList()??[];  // ↳ Geschenke der letzten sieben Tage
        return week.Count>=FriendGiftsPerWeek?$"{Who(id)} hat diese Woche schon zwei Geschenke bekommen. Ab Tag {week[0]+GiftWeek} wieder.":"";  // ↳ Nennt den Tag, ab dem wieder ein Geschenk geht
    }  // ↳ Ende von GiftBlock
    // Gründe gegen eine bestimmte Charge, wie bei der Dorfschau ohne Herkunftsnachweis.
    string GiftLotBlock(Lot lot){  // ↳ Grund gegen die Charge, leer wenn möglich
        if(!Produce(lot.K))return "Verschenken lassen sich nur eigene Erzeugnisse.";  // ↳ Nur Hoferzeugnisse
        if(lot.Until<F.Day)return "Die Charge ist verdorben.";  // ↳ Verdorbenes verschenkt niemand
        if(lot.HeldSince>0)return "Die Charge ist im Prüfplan gesperrt.";  // ↳ Gesperrte Ware bleibt im Lager
        if(lot.Store!=0)return $"Die Charge liegt in {DepotName(lot.Store)}. Geschenke kommen aus dem Hoflager.";  // ↳ Wie bei der Dorfschau nur aus dem Hoflager
        if(Carried(lot.Id))return "Erst die Ernte einlagern.";  // ↳ Ware im Transport ist noch nicht im Lager
        if(IngredientHeld(lot.K,lot.Q))return "Diese Güte ist für die Küche oder einen Imbiss eingeplant.";  // ↳ Eingeplante Zutaten bleiben reserviert
        if(Uncommitted(lot)<1)return BoundStems(lot.Id)>0?FlowerHold:"Die Charge ist für einen Verkauf oder Transport verplant.";  // ↳ Verplante Ware bleibt reserviert
        if(!F.Bag.TryGetValue(lot.K,out var bag)||!F.House.TryGetValue(lot.K,out var house)||bag[lot.Q]+house[lot.Q]<1)return "Im Hoflager liegt kein Stück dieser Güte.";  // ↳ Der Bestand muss das Stück tragen
        return "";  // ↳ Die Charge ist frei
    }  // ↳ Ende von GiftLotBlock
    // Vorschau eines Geschenks aus einer bestimmten Charge. Bucht nichts.
    public GiftPlan GiftPreview(int id,int lotId){  // ↳ Wirkung und Sperrgrund eines Geschenks
        var lot=FindLot(lotId);  // ↳ Gewählte Charge
        string item=lot?.K??"";int grade=lot?.Q??0;  // ↳ Ware und Güte der Charge
        var taste=id is >=2 and <=5&&lot!=null?Taste(id,item):GiftTaste.Neutral;  // ↳ Vorliebe der Person
        bool birthday=id is >=2 and <=5&&BirthdayToday(id);  // ↳ Geburtstag heute
        string block=id is <2 or >5||id>=S.People.Count?"Wähle eine Person aus dem Dorf.":lot==null?"Diese Charge gibt es nicht mehr.":GiftBlock(id) is {Length:>0} who?who:GiftLotBlock(lot);  // ↳ Erst Person, dann Charge
        bool known=id is >=2 and <=5&&lot!=null&&TasteKnown(id,item);  // ↳ Wirkung nur nennen, wenn die Hoffigur sie kennt
        return new(id,lotId,item,grade,taste,known,GiftPoints(taste,grade,birthday),birthday,block);  // ↳ Vollständige Vorschau
    }  // ↳ Ende von GiftPreview
    // Alle Hoferzeugnisse im Hoflager, die als Geschenk in Frage kommen, mit Vorliebe soweit bekannt.
    public IReadOnlyList<GiftChoice> GiftChoices(int id){  // ↳ Auswahlliste für die Freundschaftsseite
        if(id is <2 or >5||id>=S.People.Count)return [];  // ↳ Nur die vier Dorfhaushalte
        bool birthday=BirthdayNoticed(id);  // ↳ Dreifache Punkte nur bei bekanntem Geburtstag, sonst verriete die Liste einen fremden Geburtstag aus der Ferne. Bei Begegnung gleich der Vorschau.
        return S.Lots.Where(l=>Produce(l.K)&&l.Store==0&&l.Until>=F.Day&&l.HeldSince==0&&Content.Goods.ContainsKey(l.K))  // ↳ Frische Erzeugnisse im Hoflager
            .Select(l=>(l,taste:Taste(id,l.K),known:TasteKnown(id,l.K)))  // ↳ Vorliebe je Charge
            .Select(x=>new GiftChoice(x.l.Id,x.l.K,Content.Goods[x.l.K].Name,x.l.Q,Math.Max(0,Uncommitted(x.l)),x.l.Until,  // ↳ Ware, Güte, freie Menge und Haltbarkeit
                x.known?x.taste:GiftTaste.Neutral,x.known,x.known?GiftPoints(x.taste,x.l.Q,birthday):0,GiftLotBlock(x.l)))  // ↳ Unbekannte Vorlieben bleiben verdeckt
            .OrderBy(c=>c.Block!=""?1:0).ThenByDescending(c=>c.Known?(int)c.Taste:0).ThenBy(c=>c.Name,StringComparer.Ordinal)  // ↳ Freie und beliebte Ware zuerst
            .ThenByDescending(c=>c.Grade).ThenBy(c=>c.Until).ThenBy(c=>c.Lot).ToArray();  // ↳ Bessere Güte und kürzere Haltbarkeit zuerst
    }  // ↳ Ende von GiftChoices
    // Schenkt ein Stück der Charge. Buchung wie ein Stück für die Dorfschau, Punkte nach Vorliebe.
    public Result GiveGift(int id,int lotId){  // ↳ Bucht ein Geschenk
        var plan=GiftPreview(id,lotId);  // ↳ Dieselbe Prüfung wie die Vorschau
        if(!plan.Ok)return No(plan.Block);  // ↳ Nennt den Sperrgrund
        var lot=FindLot(lotId)!;  // ↳ Die geprüfte Charge
        int bag=Math.Min(F.Bag[lot.K][lot.Q],1);  // ↳ Zuerst aus dem Korb, sonst aus dem Hoflager
        F.Bag[lot.K][lot.Q]-=bag;F.House[lot.K][lot.Q]-=1-bag;  // ↳ Ein Stück verlässt den Bestand
        ShowCost(lot);  // ↳ Einkaufswert in den Eigenverbrauch wie bei der Dorfschau
        Consume([lot.Id]);  // ↳ Die Charge wird um ein Stück kleiner
        var f=Befriend(id);  // ↳ Speicherteil anlegen oder fortsetzen
        int before=f.Reached;  // ↳ Stufe vor dem Geschenk
        Gain(f,plan.Points);  // ↳ Punkte nach Vorliebe, Güte und Geburtstag
        if(plan.Birthday)f.BirthdayGift=F.Day;  // ↳ Das Geburtstagsgeschenk zählt gesondert
        else{f.Gifts.RemoveAll(d=>d<=F.Day-GiftWeek);f.Gifts.Add(F.Day);}  // ↳ Wochenlimit mit den Geschenken der letzten sieben Tage
        bool fresh=!f.Learned.Contains(lot.K);  // ↳ Die Wirkung dieser Ware war bisher unbekannt
        if(fresh&&f.Learned.Count<FriendLearned)f.Learned.Add(lot.K);  // ↳ Die Hoffigur merkt sich die Reaktion
        string name=Who(id),good=Content.Goods[lot.K].Name;  // ↳ Namen für Meldung und Tagesbuch
        if(F.Log.Events.Count<500)F.Log.Events.Add($"Geschenk · {good} an {name} · {TasteNames[(int)plan.Taste]}");  // ↳ Vermerk im Tagesbuch
        string reaction=plan.Taste switch{GiftTaste.Loved=>$"{name} strahlt: „Das ist genau mein Fall!“",  // ↳ Reaktion auf eine Lieblingsware
            GiftTaste.Liked=>$"{name} freut sich über {good}.",GiftTaste.Disliked=>$"{name} verzieht das Gesicht: „{FriendCards.Card(id).DislikeReason}“",  // ↳ Reaktion auf verwandte Ware oder Abneigung
            _=>$"{name} bedankt sich freundlich."};  // ↳ Reaktion auf neutrale Ware
        string points=plan.Points>=0?$"+{plan.Points}":$"−{-plan.Points}";  // ↳ Punkte mit Vorzeichen
        string birthday=plan.Birthday?"   ·   Geburtstag, dreifach":"";  // ↳ Hinweis auf den Geburtstag
        string extra=Rewards(f,before);  // ↳ Briefe neuer Stufen
        Revision++;  // ↳ Neuer Hofstand für Anzeige und Angebote
        return Yes($"{reaction}   ·   {points} Freundschaft{birthday}"+extra);  // ↳ Meldet Reaktion und Punkte
    }  // ↳ Ende von GiveGift
}  // ↳ Ende von Valley
