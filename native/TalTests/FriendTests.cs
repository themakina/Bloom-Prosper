using System.Text.Json;  // ↳ Vergleicht Geschäftswerte als Text.
using Bloom;  // ↳ Nutzt Datenformat und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-058.01, BP-058.15 bis BP-058.17 · Freundschaft im Dorf. Plaudern nur bei echter Begegnung und einmal am Tag,
// das lokale Modell wählt nur unter erlaubten Zeilen und ändert nie die Punkte. Geschenke werden wie ein Stück für die
// Dorfschau gebucht, Vorlieben, Wochenlimit und Geburtstag bestimmen die Punkte. Briefe und Gegengeschenke kommen genau
// einmal je Stufe, Nachlassen ohne Kontakt endet an der erreichten Stufe. Vertrauen, Treue, Gebote, Preise und Kasse
// bleiben bei allen Vorgängen unverändert. Speicherstand und Gegenproben falscher Speicherteile laufen über den Kern.
public static class FriendTests  // ↳ Bündelt die Proben der Freundschaft.
{  // ↳ Beginn von FriendTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Freundschaft · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Stellt die Hoffigur zur Person: zu Hause an die Haustür, sobald Licht brennt, draußen auf ihr Feld.
    internal static void Meet(Valley v,int id)  // ↳ Ersetzt den Fußweg, den „Hingehen“ sonst geht.
    {  // ↳ Beginn von Meet
        var a=v.S.People[id];  // ↳ Die Person aus dem Dorf.
        for(int i=0;i<1440&&v.Indoors(a)&&!v.WindowsLit(a);i++)v.Advance(1/Valley.ClockRate);  // ↳ Nachts wartet die Hoffigur bis zum Morgenlicht.
        var spot=v.Indoors(a)?v.S.Sites.First(b=>b.Owner==id&&b.Kind is "house" or "inn").Door:a.At;  // ↳ Haustür oder Standfeld der Person.
        v.Player.Jobs.Clear();v.Player.Road.Clear();v.Player.Next=null;v.Player.Alpha=0;v.Player.At=spot;  // ↳ Die Hoffigur steht ohne Auftrag am Ziel.
        if(v.MeetBlock(id) is {Length:>0} block)throw new InvalidOperationException("Freundschaft · Begegnung · "+block);  // ↳ Danach muss die Begegnung gelten.
    }  // ↳ Ende von Meet
    // Was Geschäft und Kasse ausmacht: Vertrauen, Treue, Haustüraufschläge, Marktlage, Beziehungen, Kundenbuch, Erfahrungen und Geld.
    static string Business(Valley v)=>JsonSerializer.Serialize(new{  // ↳ Fasst alle Geschäftswerte zusammen.
        Trust=Enumerable.Range(2,4).Select(v.TrustBonus).ToArray(),Loyal=Enumerable.Range(2,4).Select(v.Loyalty).ToArray(),  // ↳ Vertrauen und Treue je Haushalt.
        Door=Enumerable.Range(2,4).SelectMany(id=>new[]{"apple","carrot","tomato","egg","onion"}.Select(k=>v.DoorPremium(id,k))).ToArray(),  // ↳ Haustüraufschläge.
        v.F.Market,v.F.World.Relations,Patrons=v.S.Chronicle?.Patrons,Actors=v.S.Intelligence?.Actors,v.F.Money},Data.Json);  // ↳ Markt, Beziehungen, Kundenbuch, Erfahrungen und Kasse.
    // Setzt eine Freundschaft auf einen Stand, als wäre er heute erreicht worden. Briefe früherer Stufen gelten als zugestellt.
    internal static void Prime(Valley v,int id,int points)  // ↳ Kürzt lange Spielzeiten in den Proben ab, auch im fünften Jahr der Talgeschichte.
    {  // ↳ Beginn von Prime
        var book=v.S.Friends??=new();book.People.RemoveAll(f=>f.Id==id);  // ↳ Ersetzt einen vorhandenen Eintrag.
        book.People.Add(new Friend{Id=id,Points=points,Reached=Valley.FriendLevelOf(points),Contact=v.F.Day});  // ↳ Stand mit Kontakt heute.
        book.People.Sort((a,b)=>a.Id.CompareTo(b.Id));  // ↳ Dieselbe Reihenfolge wie im Spiel.
    }  // ↳ Ende von Prime
    static void Sleep(Valley v,int days=1){for(int i=0;i<days;i++)Check(v.Finish().Ok,$"Tag {v.F.Day} · Tagesabschluss");}  // ↳ Schließt Tage ab.
    static int Seeds(Valley v)=>v.F.Seeds.Values.Sum();  // ↳ Alle Saatportionen im Lager.
    static Lot LotOf(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k&&l.Store==0&&l.N>0).MaxBy(l=>l.Until)!;  // ↳ Frischeste Charge einer Ware im Hoflager.
    // Ein Modell, das stets eine vorgegebene Zeile wählt, auch eine erfundene.
    sealed class Picker(Func<string[],string> pick):ILocalInference  // ↳ Künstliches lokales Modell.
    {  // ↳ Beginn von Picker
        public int Runs;  // ↳ Zählt die Anfragen.
        public Task<string> Complete(ModelQuery q,CancellationToken token){Runs++;return Task.FromResult(JsonSerializer.Serialize(new{choice=pick(q.Ids),tone="direct"}));}  // ↳ Antwortet sofort.
    }  // ↳ Ende von Picker
    // Für den Preisschutz: eine Kopie des Prüfhofs, auf der die Hoffigur vor dem Café steht.
    internal static Valley Met(Valley v){var x=ValleyStore.Decode(ValleyStore.Encode(v));Meet(x,4);return x;}  // ↳ Begegnung ohne Änderung am Original.
    // Vorschauen der Freundschaft: Auswahl, Wirkung eines Apfels, Gesprächszeilen und Modellwahl. Keine darf buchen.
    internal static (string Name,Func<Valley,object?> Ask)[] Views(Valley v)  // ↳ Wiederholbare Abfragen.
    {  // ↳ Beginn von Views
        int lot=LotOf(v,"apple").Id;  // ↳ Apfelcharge des Prüfhofs.
        return [("Geschenkwahl",x=>x.GiftChoices(4)),("Geschenkvorschau",x=>x.GiftPreview(4,lot)),("Freundschaft",x=>x.Friendship(4)),  // ↳ Geschenke und Stand.
            ("Gesprächszeilen",x=>x.ChatLines(4)),("Gesprächswahl",x=>x.Brain.Prepare(new(FriendChat.Key,4)) is {} t?new{t.Available,t.State.Block,t.State.Native,t.State.Options}:null)];  // ↳ Zeilen und Modellwahl.
    }  // ↳ Ende von Views
    // Entscheidungen der Freundschaft, die nach dem Laden gleich ausgehen müssen: Geschenk, Plaudern und Plaudern über das Modellverfahren.
    internal static (string Name,Func<Valley,Result> Act)[] Decisions(Valley v)  // ↳ Gleiche Wahl auf zwei Kopien.
    {  // ↳ Beginn von Decisions
        int lot=LotOf(v,"apple").Id;  // ↳ Apfelcharge des Prüfhofs.
        return [("Geschenk",x=>x.GiveGift(4,lot)),("Plaudern",x=>x.Chat(4)),  // ↳ Geschenk und Gespräch.
            ("Gesprächswahl",x=>x.Brain.Prepare(new(FriendChat.Key,4)) is {Available:true} t?x.Brain.Commit(t,t.Selected):Result.No("Kein Gespräch."))];  // ↳ Gespräch über die Bloom-Prüfung.
    }  // ↳ Ende von Decisions
    static MindAnswer Ask(Valley v,BloomTicket t,Picker model)=>v.Brain.AskLocal(t,new(true),new(.1,4096,512,.1),service:new MindService(model)).GetAwaiter().GetResult();  // ↳ Fragt das künstliche Modell.

    // Dorffeste und Geburtstag im Talboten (BP-058.15 und BP-058.17 mit BP-088.01) auf einem neuen Hof mit Dorfleben. Am
    // Markttag zählt ein Gespräch einfach, am Frühlingsfest auf dem Festplatz doppelt, vor Festbeginn einfach. Ein bekannter
    // Geburtstag steht im Talboten hinter einem Termin heute oder anstelle von Ort und Zeit eines späteren Termins.
    static (int Feast,int Market) Festival()  // ↳ Punkte am Fest und am Markttag.
    {  // ↳ Beginn von Festival
        Valley Farm(int market){  // ↳ Neuer Hof mit genau einem geplanten Markttag.
            var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();  // ↳ Dieselbe Welt wie in der Probe des Dorfkalenders.
            Check(v.VillageLife&&v.LeadEvents(true).Ok&&v.ScheduleEvent("markttag",market).Ok,$"Markttag an Tag {market}");  // ↳ Ohne Dorfrat gilt nur dieser Termin.
            Prime(v,2,Valley.FriendSteps[1]);  // ↳ Der Geburtstag von Haushalt 2 ist bekannt.
            return v;  // ↳ Hof am ersten Tag.
        }  // ↳ Ende von Farm
        void At(Valley v,int minute){Check(v.F.Minutes<=minute,$"Uhrzeit {v.F.Minutes} nach {minute}");v.Advance((minute-v.F.Minutes)/Valley.ClockRate);}  // ↳ Zeitsprung in Spielminuten.
        var probe=Valley.NewFarm(7,"Probe",false);var (season,date)=probe.Birthday(2);  // ↳ Geburtstag im ersten Frühling.
        int birthday=probe.F.Day+date-probe.F.Date;  // ↳ Spieltag des Geburtstags.
        Check(season==probe.F.Season&&birthday>=probe.F.Day+Valley.EventLead,$"Geburtstag im ersten Frühling · Tag {birthday}");  // ↳ Früh genug, um davor einen Markttag zu planen.
        // Markttag am Geburtstag: Der Geburtstag folgt Ort und Zeit, das Gespräch am Markt zählt einfach.
        var v=Farm(birthday);Sleep(v,birthday-v.F.Day);  // ↳ Morgen des Geburtstags.
        string name=v.S.People[2].Name;var (head,detail)=v.EventHeadline();  // ↳ Name und Termin des Tages.
        Check(v.BirthdayToday(2)&&v.EventToday?.Key=="markttag"&&v.VillageHeadline()==(head,$"{detail} · {name} hat Geburtstag","events")&&  // ↳ Termin heute mit Geburtstag.
            v.Edition().Contains(v.VillageLine()),"Talbote am Markttag mit Geburtstag · "+v.VillageLine());  // ↳ Im Talboten des Kerns.
        Check(v.F.Minutes<v.EventToday!.Spec.Open&&v.Buyers.All(a=>v.MarketTalk(a.Id)==null),"Vor Marktbeginn kein Gruß");  // ↳ Noch niemand am Markt.
        At(v,600);var buyer=v.Buyers.FirstOrDefault(v.AtEvent);  // ↳ Vormittags am Markt.
        Check(buyer!=null,"Haushalt am Markttag");Meet(v,buyer!.Id);int before=v.FriendPoints(buyer.Id);  // ↳ Begegnung am Marktstand.
        var lines=v.ChatLines(buyer.Id);  // ↳ Heute erlaubte Zeilen am Markt.
        Check(v.MarketTalk(buyer.Id)=="market"&&lines.Any(l=>l.Id=="market"&&l.Text==v.Voice(buyer.Id,"market|today"))&&  // ↳ Eigener Gruß zum Markttag (BP-058.15).
            v.NativeChat(buyer.Id,lines)?.Id==(lines.FirstOrDefault(l=>l.Id is "birthday" or "hello")?.Id??"market"),"Gruß am Markttag");  // ↳ Nur Geburtstag und Vorstellung gehen vor.
        Check(!v.FeastTalk(buyer.Id)&&v.Chat(buyer.Id).Ok&&v.FriendPoints(buyer.Id)-before==Valley.FriendTalk,"Markttag zählt einfach");  // ↳ Nur Feste zählen doppelt.
        int market=v.FriendPoints(buyer.Id)-before;  // ↳ Punkte am Markttag.
        // Frühlingsfest am Schautag: vor Festbeginn einfach, auf dem Festplatz doppelt, mit eigener Zeile zum Fest.
        var fest=v.NextFestival(v.F.Day);Check(fest!=null&&fest.Spec.Fixed,"Fest im Kalender");  // ↳ Das nächste Jahreszeitenfest.
        Sleep(v,fest!.Start-v.F.Day);At(v,600);  // ↳ Vormittag des Schautags.
        Check(v.EventToday?.Key==fest.Key&&v.Buyers.All(a=>!v.FeastTalk(a.Id)&&v.ChatGain(a.Id)==Valley.FriendTalk),"Vor Festbeginn zählt ein Gespräch einfach");  // ↳ Noch niemand auf dem Festplatz.
        At(v,930);var guest=v.Buyers.FirstOrDefault(v.AtEvent);  // ↳ Nachmittags auf dem Fest.
        Check(guest!=null,"Haushalt beim Fest");Meet(v,guest!.Id);before=v.FriendPoints(guest.Id);  // ↳ Begegnung auf dem Festplatz.
        Check(v.FeastTalk(guest.Id)&&v.ChatGain(guest.Id)==2*Valley.FriendTalk&&  // ↳ Doppelte Punkte am Fest.
            v.ChatLines(guest.Id).Any(l=>l.Id=="feast"&&l.Text==v.Voice(guest.Id,"feast|today",fest:fest.Name)&&l.Text.Contains("zum "+fest.Name,StringComparison.OrdinalIgnoreCase)),"Zeile zum Fest");  // ↳ Eigene Zeile zum Fest mit seinem Namen (BP-058.15).
        Check(v.Chat(guest.Id) is {Ok:true} party&&party.Message.Contains($"+{2*Valley.FriendTalk} Freundschaft am Fest",StringComparison.Ordinal)&&  // ↳ Meldung nennt den Anlass.
            v.FriendPoints(guest.Id)-before==2*Valley.FriendTalk&&v.ChatBlock(guest.Id)!="","Gespräch am Fest · "+v.Friendship(guest.Id).Line);  // ↳ Punkte gutgeschrieben.
        int feast=v.FriendPoints(guest.Id)-before;  // ↳ Punkte am Fest.
        // Markttag zwei Tage nach dem Geburtstag: Der Geburtstag ersetzt Ort und Zeit, der Verweis bleibt beim Kalender.
        var later=Farm(birthday+2);Sleep(later,birthday-later.F.Day);  // ↳ Morgen des Geburtstags.
        Check(later.EventToday==null&&later.EventHeadline().Head=="Dorfleben · In 2 Tagen Markttag"&&  // ↳ Späterer Termin.
            later.VillageHeadline()==("Dorfleben · In 2 Tagen Markttag",$"Heute hat {name} Geburtstag","events"),"Talbote mit späterem Termin · "+later.VillageLine());  // ↳ Geburtstag statt Ort und Zeit.
        return (feast,market);  // ↳ Zahlen für die Ergebniszeile.
    }  // ↳ Ende von Festival
    // Gruß beim Wanderhändler (BP-058.15 mit BP-088.01): Wer am Gasthof ist, grüßt mit einem eigenen Satz wie am Fest, und die
    // Kernregel nimmt ihn vor allen Themen. Das Gespräch zählt einfach. Der Händler bleibt zwei Tage, am zweiten klingt der Gruß anders.
    static int Trader()  // ↳ Zahl der verschiedenen Grüße an beiden Tagen.
    {  // ↳ Beginn von Trader
        var v=Valley.NewFarm(7,"Probe",false);v.BeginObserving();int day=v.F.Day+Valley.EventLead;  // ↳ Dieselbe Welt wie beim Markttag, frühester Tag.
        Check(v.VillageLife&&v.LeadEvents(true).Ok&&v.ScheduleEvent("haendler",day).Ok,$"Wanderhändler an Tag {day}");  // ↳ Ohne Dorfrat gilt nur dieser Termin.
        for(int i=2;i<=5;i++)Prime(v,i,Valley.FriendSteps[1]);  // ↳ Alle kennen die Hoffigur, die Vorstellung entfällt.
        Sleep(v,day-v.F.Day);  // ↳ Morgen des ersten Händlertags.
        Check(v.EventToday?.Key=="haendler"&&v.F.Minutes<v.EventToday.Spec.Open&&v.Buyers.All(a=>v.MarketTalk(a.Id)==null),"Vor der Ankunft kein Gruß");  // ↳ Noch niemand am Gasthof.
        v.Advance((600-v.F.Minutes)/Valley.ClockRate);int id=v.Buyers.FirstOrDefault(a=>v.AtEvent(a)&&!v.BirthdayToday(a.Id))?.Id??0;  // ↳ Vormittags am Gasthof.
        HashSet<string> said=[];  // ↳ Grüße beider Tage.
        for(int n=1;n<=2;n++){  // ↳ Erster und zweiter Händlertag.
            Check(id>=2&&v.EventToday?.Key=="haendler"&&v.AtEvent(v.S.People[id])&&v.MarketTalk(id)=="trader",$"Händlertag {n} · Person am Gasthof");  // ↳ Dieselbe Person an beiden Tagen.
            Meet(v,id);var lines=v.ChatLines(id);string greet=v.Voice(id,"trader|today");int before=v.FriendPoints(id);  // ↳ Begegnung und Gruß von heute.
            Check(FriendCards.Card(id).Voice["trader|today"].Select(v.TaleText).Contains(greet)&&lines.Any(l=>l.Id=="trader"&&l.Text==greet)&&  // ↳ Eigener Satz der Person.
                v.NativeChat(id,lines)?.Id=="trader",$"Händlertag {n} · Gruß vor allen Themen");  // ↳ Die Kernregel grüßt zuerst.
            Check(v.Chat(id) is {Ok:true} chat&&chat.Message.StartsWith($"{v.S.People[id].Name}: „{greet}“   ·   +{Valley.FriendTalk} Freundschaft",StringComparison.Ordinal)&&  // ↳ Meldung mit dem Gruß.
                !chat.Message.Contains("am Fest",StringComparison.Ordinal)&&v.FriendPoints(id)-before==Valley.FriendTalk,$"Händlertag {n} · Gespräch zählt einfach");  // ↳ Nur Feste zählen doppelt.
            said.Add(greet);  // ↳ Merkt den Gruß.
            if(n==1){Sleep(v);v.Advance((600-v.F.Minutes)/Valley.ClockRate);}  // ↳ Vormittag des zweiten Tags.
        }  // ↳ Ende der Händlertage
        Check(said.Count==2,"Am zweiten Händlertag ein anderer Gruß");  // ↳ Die Reihe rückt Tag für Tag weiter.
        return said.Count;  // ↳ Zwei verschiedene Grüße.
    }  // ↳ Ende von Trader

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Datentabelle: vier vollständige Karten, verschiedene Geburtstage, Abneigungen ohne Widerspruch zu Lieblingswaren.
        var probe=Valley.Create(263);  // ↳ Hof für Abfragen ohne Spiel.
        static bool Fish(string k)=>Fishery.IsFish(k)||Outskirts.Find(k)?.Place==Outskirts.Brook;  // ↳ Teichfische und Fische aus dem Talbach.
        Check(FriendCards.All.Count==4&&FriendCards.All.Values.All(c=>c.Letters.Count==5&&c.Tales.Count==FriendTales.Chapters),"Karten, Briefe und Geschichten");  // ↳ Vier Personen mit allen Texten, die Kapitel prüft TaleTests.
        Check(FriendCards.All.Values.Select(c=>(c.BirthSeason,c.BirthPart)).Distinct().Count()==4,"Verschiedene Geburtstage");  // ↳ Kein Tag mit zwei Geburtstagen.
        foreach(var c in FriendCards.All.Values){  // ↳ Je Person die Vorlieben prüfen.
            Check(c.Dislikes.All(k=>!probe.Favorite(c.Id,k)&&probe.Taste(c.Id,k)==GiftTaste.Disliked),$"Abneigung von {c.Id} ist keine Lieblingsware");  // ↳ Keine widersprüchliche Vorliebe.
            Check(Valley.Content.Goods.Keys.Where(k=>Valley.Content.Recipe(k)&&c.Dislikes.Contains(Valley.Content.Goods[k].Input)&&!probe.Favorite(c.Id,k)).All(k=>probe.Taste(c.Id,k)==GiftTaste.Disliked)&&  // ↳ Eingemachtes aus einer Abneigung, außer der Haushalt kauft es gern.
                c.Loves.All(k=>!Valley.Content.Recipe(k)||!c.Dislikes.Contains(Valley.Content.Goods[k].Input))&&  // ↳ Kein Lieblingsglas aus einer abgelehnten Ware.
                (!c.Dislikes.Any(Fish)||Valley.Content.Goods.Keys.Where(Fish).All(c.Dislikes.Contains)),$"Abneigung von {c.Id} gilt für Verwandtes");  // ↳ Wer einen Fisch ablehnt, lehnt auch neue Fische ab.
            Check(probe.Loved(c.Id).Order().SequenceEqual(c.Loves.Order())&&c.Loves.Count is >=3 and <=6&&probe.F.Seeds.ContainsKey(c.Seed),$"Lieblingswaren und Saatgut von {c.Id}");  // ↳ Wenige feste Lieblingswaren, Saatgut mit Lagerplatz.
            for(int length=1;length<=28;length++)Check(Valley.BirthDate(c,length) is var d&&d>=1&&d<=length&&(length==1||d<length),$"Geburtstag {c.Id} bei {length} Tagen");  // ↳ Nie auf dem Schautag am Ende der Jahreszeit.
        }  // ↳ Ende der Karten
        // „Mag es“: was der Haushalt an der Haustür bevorzugt kauft, und Waren derselben Schauklasse wie ein Lieblingsgeschenk.
        Check(probe.Favorite(4,"lambslettuce")&&probe.Taste(4,"lambslettuce")==GiftTaste.Liked&&!probe.Favorite(4,"quince")&&probe.Taste(4,"quince")==GiftTaste.Liked&&  // ↳ Feldsalat und Quitte im Café.
            probe.Taste(4,"radish")==GiftTaste.Neutral&&probe.Taste(4,"apple")==GiftTaste.Loved,"Vorlieben im Café");  // ↳ Radieschen neutral, Apfel Lieblingsgeschenk.
        // Eingemachtes aus einer Abneigung (Fund beim Durchspielen am 22.12.2026): Vorher freute sich das Café über Eingelegten
        // Knoblauch und Zwiebelconfit, obwohl es Knoblauch und Zwiebeln mit Grund ablehnt, und der Marktstand nahm die Bachfische neutral.
        Check(probe.Taste(4,"garlicjar")==GiftTaste.Disliked&&probe.Taste(4,"onionjar")==GiftTaste.Disliked&&probe.Taste(4,"jam")==GiftTaste.Loved&&  // ↳ Café.
            probe.Taste(5,"forelle")==GiftTaste.Disliked&&probe.Taste(5,"barsch")==GiftTaste.Disliked&&  // ↳ Marktstand, auch Bachfische.
            probe.Favorite(5,"broth")&&probe.Taste(5,"broth")==GiftTaste.Liked&&probe.Taste(5,"aspic")==GiftTaste.Liked&&probe.Taste(3,"broth")==GiftTaste.Liked,"Eingemachtes aus einer Abneigung");  // ↳ Fond und Aspik verkauft der Marktstand selbst.
        // Das Gespräch zur Jahreszeit nennt zuerst ein Lieblingsgeschenk, das gerade Saison hat, und weist so auf ein passendes Geschenk hin.
        int hinted=0;  // ↳ Personen mit einem Lieblingsgeschenk der Jahreszeit.
        for(int quarter=0;quarter<4;quarter++){  // ↳ Alle vier Jahreszeiten.
            var year=Valley.Create(263);while(year.F.Season!=quarter)Check(year.Finish().Ok,"Jahreszeit "+quarter);  // ↳ Hof in der gewünschten Jahreszeit.
            for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
                var loved=year.Loved(id).Where(k=>Valley.Content.Goods[k].Season.Contains(quarter)).Select(k=>Valley.Content.Goods[k].Name).ToArray();  // ↳ Lieblingsgeschenke mit Saison.
                if(loved.Length==0)continue;  // ↳ Sonst nennt die Zeile eine Ware, die der Haushalt an der Haustür gern kauft.
                var said=year.ChatLines(id).FirstOrDefault(l=>l.Id=="season");  // ↳ Zeile zur Jahreszeit.
                Check(said!=null&&loved.Any(n=>said.Text.EndsWith(" "+n+".",StringComparison.Ordinal)),$"Gespräch zur Jahreszeit {quarter} bei {id}");  // ↳ Nennt ein Lieblingsgeschenk.
                hinted++;  // ↳ Zählt die geprüften Fälle.
            }  // ↳ Ende der Haushalte
        }  // ↳ Ende der Jahreszeiten
        Check(hinted>=4,"Zu wenige Gespräche zur Jahreszeit geprüft");  // ↳ Mindestens ein Fall je Jahreszeit im Mittel.
        Check(Valley.FriendLevelOf(0)==0&&Valley.FriendLevelOf(59)==0&&Valley.FriendLevelOf(60)==1&&Valley.FriendLevelOf(899)==4&&  // ↳ Schwellen der Stufen.
            Valley.FriendLevelOf(900)==5&&Valley.FriendLevelOf(Valley.FriendMax)==5,"Stufenschwellen");  // ↳ Herzensfreundschaft ab 900.
        Check(ActionDirectory.Standard.Find(FriendChat.Key) is {} adapter&&ActionDirectory.Standard.In("relations").Contains(adapter.Spec)&&  // ↳ Die Gesprächszeile ist registriert.
            adapter.Spec.Right==Authority.Dispatch&&!adapter.Spec.Own&&DecisionNames.Title(FriendChat.Key)=="Plaudern","Gesprächszeile im Aktionskatalog");  // ↳ Die Zeile wählt die Gegenseite, nicht die Spielerin.

        // Erste Begegnung: aus der Ferne gesperrt ohne Buchung, „Hingehen“ führt hin, dann Vorstellung, Punkte, Geste und Tageslimit.
        var v=Valley.Create(263);  // ↳ Frischer Hof ohne Freundschaften.
        Check(v.S.Friends==null&&v.Friendship(3) is {Level:0,Points:0,IdleDays:-1,BirthdayKnown:false},"Frischer Hof ohne Freundschaft");  // ↳ Nichts im Spielstand.
        string far=v.MeetBlock(3);int revision=v.Revision;  // ↳ Sperrgrund aus der Ferne.
        Check(far!=""&&v.Chat(3) is {Ok:false} distant&&distant.Message==far&&v.S.Friends==null&&v.Revision==revision,"Plaudern aus der Ferne gesperrt");  // ↳ Nennt den Weg und bucht nichts.
        Check(v.GiveGift(3,0) is {Ok:false}&&v.S.Friends==null,"Geschenk aus der Ferne gesperrt");  // ↳ Auch ein Geschenk braucht die Begegnung.
        var walkState=ValleyStore.Encode(v);  // ↳ Spielstand vor der Vorschau.
        Check(v.MeetWalkBlock(3)==""&&v.Player.Jobs.Count==0&&ValleyStore.Encode(v).SequenceEqual(walkState),"Vorschau für Hingehen bucht nichts");  // ↳ Frei, ohne Auftrag und ohne Änderung (BP-058.01).
        Check(v.GoMeet(3) is {Ok:true} going&&going.Message.StartsWith("Unterwegs zu ",StringComparison.Ordinal),"Hingehen");  // ↳ Ein gewöhnlicher Gehauftrag.
        string queued=v.MeetWalkBlock(3);  // ↳ Vorschau mit vorgemerktem Weg.
        Check(queued!=""&&v.GoMeet(3) is {Ok:false} second&&second.Message==queued&&v.Player.Jobs.Count==1,$"Zweites Hingehen wie die Vorschau: {queued}");  // ↳ Derselbe Weg ist schon vorgemerkt.
        for(int i=0;v.Busy;i++){Check(i<20000,"Weg zur Person endet nicht");v.Advance(.2/Valley.ClockRate);}  // ↳ Die Hoffigur geht den Weg.
        Check(v.MeetBlock(3)=="","Hingehen trifft die Person am Morgen");  // ↳ Der Treffpunkt folgt dem Tagesplan bei Ankunft.
        string business=Business(v);  // ↳ Geschäftswerte vor dem Plaudern.
        var lines=v.ChatLines(3);  // ↳ Heute erlaubte Zeilen.
        Check(lines.Count>=3&&lines.Count<=16&&lines[0].Id=="hello"&&v.NativeChat(3,lines)?.Id=="hello","Vorstellung beim ersten Gespräch");  // ↳ Die Kernregel stellt sich zuerst vor.
        var first=v.Chat(3);  // ↳ Erstes Gespräch.
        Check(first.Ok&&first.Message.Contains($"+{Valley.FriendTalk} Freundschaft",StringComparison.Ordinal)&&v.FriendPoints(3)==Valley.FriendTalk&&  // ↳ Zwölf Punkte.
            v.TalkedToday(3)&&v.Friendship(3).Line.StartsWith("Schön, dich kennenzulernen.",StringComparison.Ordinal)&&Business(v)==business,"Erstes Gespräch");  // ↳ Zeile gemerkt, Geschäft unverändert.
        Check(v.ChatPartner(v.Player)==v.S.People[3]&&v.ChatPartner(v.S.People[3])==v.Player&&v.ChatPartner(v.S.People[2])==null,"Gesprächsgeste");  // ↳ Beide Figuren sehen einander an.
        Check(v.Chat(3) is {Ok:false} twice&&twice.Message.Contains("heute schon geplaudert",StringComparison.Ordinal)&&v.FriendPoints(3)==Valley.FriendTalk,"Ein Gespräch je Tag");  // ↳ Kein zweites Gespräch.
        v=Reload(v);  // ↳ Speicherstand nach dem ersten Gespräch.
        Check(v.FriendPoints(3)==Valley.FriendTalk&&v.TalkedToday(3)&&v.ChatPartner(v.Player)==v.S.People[3],"Gespräch nach dem Laden");  // ↳ Stand und Geste bleiben.
        v.Advance((Valley.FriendGesture+1)/Valley.ClockRate);  // ↳ Die Geste endet nach vier Spielminuten.
        Check(v.ChatPartner(v.Player)==null,"Geste endet");  // ↳ Danach geht jeder seiner Wege.

        // Hingehen zu verschiedenen Tageszeiten: Der Treffpunkt folgt dem Tagesplan bei Ankunft, nachts kein vergeblicher Weg.
        int tries=0,met=0,night=0,previews=0;  // ↳ Wege, Treffer, abgelehnte Nachtwege und verglichene Vorschauen.
        foreach(uint seed in new uint[]{263,1}){  // ↳ Zwei Welten.
            foreach(int start in new[]{0,120,330,480,600,900}){  // ↳ Vom Morgen bis in die Nacht.
                for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
                    var walk=Valley.Create(seed);walk.Advance(start/Valley.ClockRate);  // ↳ Frischer Hof zur gewählten Zeit.
                    if(walk.MeetBlock(id)=="")continue;  // ↳ Schon nah genug.
                    string preview=walk.MeetWalkBlock(id);  // ↳ Vorschau vor dem Klick.
                    var go=walk.GoMeet(id);  // ↳ Hingehen.
                    Check(preview==(go.Ok?"":go.Message),$"Vorschau „{preview}“ statt „{go.Message}“");previews++;  // ↳ Die Sperre nennt genau die spätere Ablehnung.
                    if(!go.Ok){Check(go.Message.StartsWith("Bis du dort bist, schläft ",StringComparison.Ordinal)&&walk.F.Minutes>=1200,$"Welt {seed} · {walk.F.Minutes} · {go.Message}");night++;continue;}  // ↳ Nur nachts abgelehnt.
                    for(int i=0;walk.Busy;i++){Check(i<20000,"Weg endet nicht");walk.Advance(.2/Valley.ClockRate);}  // ↳ Die Hoffigur geht den Weg.
                    tries++;if(walk.MeetBlock(id)=="")met++;  // ↳ Zählt die Treffer.
                }  // ↳ Ende der Haushalte
            }  // ↳ Ende der Tageszeiten
        }  // ↳ Ende der Welten
        Check(tries>=30&&met*10>=tries*9&&night>0,$"Hingehen trifft nur {met} von {tries}");  // ↳ Mindestens neun von zehn Wegen treffen beim ersten Versuch.
        // Ein laufender Besuch sperrt den Gehauftrag. Die Vorschau nennt den Grund, ohne den Besuch zu stören.
        var busy=Valley.Create(263);busy.Advance(120/Valley.ClockRate);  // ↳ Vormittag, alle Haushalte sind wach.
        var lawn=Enumerable.Range(-12,25).SelectMany(dx=>Enumerable.Range(-12,25).Select(dz=>new Cell(busy.Home.Door.X+dx,busy.Home.Door.Z+dz)))  // ↳ Felder um die Haustür.
            .First(c=>busy.CanTend("mow",c).Ok);  // ↳ Erste Wiese, die sich mähen lässt.
        Check(busy.MeetBlock(3)!=""&&busy.Order("mow",lawn).Ok,"Mähen vor dem Hingehen");  // ↳ Ein eigener Arbeitsgang ist vorgemerkt.
        var mowing=ValleyStore.Encode(busy);string held=busy.MeetWalkBlock(3);  // ↳ Stand und Vorschau während des Besuchs.
        Check(held!=""&&ValleyStore.Encode(busy).SequenceEqual(mowing)&&busy.GoMeet(3) is {Ok:false} declined&&declined.Message==held&&busy.Player.Jobs.Count==1,  // ↳ Gleicher Grund, Mähen bleibt.
            $"Vorschau während des Mähens: {held}");previews++;  // ↳ Nennt den Grund.

        // Lokales Modell: Es wählt eine erlaubte Zeile, die Punkte bleiben gleich. Eine erfundene Zeile fällt auf die Kernregel zurück.
        Sleep(v);Meet(v,3);  // ↳ Neuer Tag, neue Begegnung.
        Check(v.ConfigureMind("relations",new(Assistance.Decision)).Ok,"KI-Einstellung Plaudern");  // ↳ Das Modell darf entscheiden.
        var ticket=v.Brain.Prepare(new(FriendChat.Key,3))!;  // ↳ Erlaubte Zeilen ohne Buchung.
        var allowed=v.ChatLines(3);  // ↳ Dieselben Zeilen aus dem Kern.
        Check(ticket.Available&&ticket.State.Options.Select(o=>o.Id).SequenceEqual(allowed.Select(l=>l.Id))&&ticket.State.Native==v.NativeChat(3,allowed)!.Id&&  // ↳ Wahl nur unter den Kernzeilen.
            allowed.All(l=>l.Id!="hello")&&v.FriendPoints(3)==Valley.FriendTalk,"Gesprächszeilen als Wahl");  // ↳ Die Vorstellung kommt nur einmal, das Ansehen bucht nichts.
        string other=allowed.Select(l=>l.Id).Last(id=>id!=ticket.State.Native);  // ↳ Eine andere Zeile als die Kernregel.
        var model=new Picker(ids=>other);  // ↳ Modell wählt diese Zeile.
        var reply=Ask(v,ticket,model);  // ↳ Antwort des Modells.
        Check(model.Runs==1&&reply.Choice==other&&v.Brain.ApplyAnswer(ticket,reply).Ok&&ticket.Selected==other,"Modell wählt eine erlaubte Zeile");  // ↳ Die Wahl wird übernommen.
        business=Business(v);  // ↳ Geschäftswerte vor der Bestätigung.
        Check(v.Brain.Commit(ticket,ticket.Selected) is {Ok:true}&&v.Friendship(3).Line==allowed.First(l=>l.Id==other).Text&&  // ↳ Gesagt wird die gewählte Zeile.
            v.FriendPoints(3)==2*Valley.FriendTalk&&Business(v)==business,"Gewählte Zeile mit gleichen Punkten");  // ↳ Punkte unabhängig von der Wahl, Geschäft unverändert.
        Sleep(v);Meet(v,3);  // ↳ Noch ein Tag für die erfundene Zeile.
        ticket=v.Brain.Prepare(new(FriendChat.Key,3))!;reply=Ask(v,ticket,new Picker(ids=>"erfunden"));  // ↳ Das Modell nennt eine fremde Zeile.
        v.Brain.ApplyAnswer(ticket,reply);  // ↳ Eine fremde Antwort ändert die Wahl nicht.
        Check(reply.Choice==ticket.State.Native&&ticket.Selected==ticket.State.Native&&v.Brain.Commit(ticket,ticket.Selected).Ok&&  // ↳ Rückfall auf die Kernregel.
            v.FriendPoints(3)==3*Valley.FriendTalk&&v.S.Intelligence!.Trail!.Count(d=>d.Action==FriendChat.Key)==2,"Erfundene Zeile fällt auf die Kernregel");  // ↳ Zwei Gespräche im Entscheidungsprotokoll.
        Check(v.Brain.Prepare(new(FriendChat.Key,3)) is {Available:false} done&&done.State.Block.Contains("heute schon",StringComparison.Ordinal),"Nach dem Gespräch gesperrt");  // ↳ Auch das Modell plaudert nur einmal je Tag.
        Check(v.ConfigureMind("relations",new()).Ok,"KI-Einstellung zurück");  // ↳ Grundeinstellung für die übrigen Proben.
        v.Player.At=v.Home.Door;v.Player.Next=null;  // ↳ Die Hoffigur geht nach Hause.
        Check(v.Brain.Prepare(new(FriendChat.Key,3)) is {Available:false} gone&&gone.State.Block==v.MeetBlock(3)&&gone.State.Block!="","Modell ohne Begegnung gesperrt");  // ↳ Ohne Begegnung keine Zeile.
        v=Reload(v);  // ↳ Speicherstand mit Entscheidungsprotokoll.
        int talks=3;  // ↳ Gespräche mit derselben Person bisher.

        // Geschenke an das Café: Lieblingsware, Abneigung, Wochenlimit und Buchung wie bei der Dorfschau.
        FarmFixtures.Stock(v,"apple",4,1);FarmFixtures.Stock(v,"onion",2,1);FarmFixtures.Stock(v,"radish",1,1);  // ↳ Äpfel, Zwiebeln und Radieschen der Güte A.
        Meet(v,4);  // ↳ Begegnung mit dem Café.
        var apple=LotOf(v,"apple");  // ↳ Erste Apfelcharge.
        Check(v.GiftChoices(4).First(c=>c.Lot==apple.Id) is {Known:false,Points:0,Block:""}&&  // ↳ Vor dem ersten Kontakt ist die Vorliebe unbekannt.
            v.GiftPreview(4,apple.Id) is {Ok:true,Taste:GiftTaste.Loved,Known:false,Points:Valley.GiftLoved+Valley.GiftGrade,Birthday:false},"Vorschau Lieblingsware");  // ↳ Wirkung nur intern bekannt.
        int apples=v.F.Stock("apple",1),units=v.S.Lots.Where(l=>l.K=="apple").Sum(l=>l.N),own=v.Books.Totals.GetValueOrDefault("apple")?.Own??0;  // ↳ Bestand, Chargen und Eigenverbrauch davor.
        business=Business(v);  // ↳ Geschäftswerte vor dem Geschenk.
        var gift=v.GiveGift(4,apple.Id);  // ↳ Erstes Geschenk.
        Check(gift.Ok&&gift.Message.Contains("strahlt",StringComparison.Ordinal)&&gift.Message.Contains($"+{Valley.GiftLoved+Valley.GiftGrade} Freundschaft",StringComparison.Ordinal),"Lieblingsgeschenk");  // ↳ Reaktion und Punkte.
        Check(v.F.Stock("apple",1)==apples-1&&v.S.Lots.Where(l=>l.K=="apple").Sum(l=>l.N)==units-1&&v.Books.Totals["apple"].Own==own+1&&Business(v)==business,"Buchung wie Eigenverbrauch");  // ↳ Ein Stück weniger, als Eigenverbrauch gebucht, Kasse gleich.
        Check(v.Friendship(4) is {Points:Valley.GiftLoved+Valley.GiftGrade,GiftToday:true,GiftsThisWeek:1}&&v.TasteKnown(4,"apple")&&v.GiveGift(4,LotOf(v,"apple").Id) is {Ok:false} again&&  // ↳ Ein Geschenk je Tag.
            again.Message.Contains("heute schon ein Geschenk",StringComparison.Ordinal),"Ein Geschenk je Tag");  // ↳ Nennt den Grund.
        int giftDay=v.F.Day;  // ↳ Tag des ersten Geschenks.
        Sleep(v);Meet(v,4);  // ↳ Nächster Tag.
        var onion=LotOf(v,"onion");  // ↳ Zwiebelcharge.
        Check(v.GiftChoices(4).First(c=>c.Lot==onion.Id) is {Known:false}&&v.GiveGift(4,onion.Id) is {Ok:true} sour&&sour.Message.Contains("verzieht das Gesicht",StringComparison.Ordinal)&&  // ↳ Unbekannte Abneigung.
            sour.Message.Contains($"−{-Valley.GiftDisliked} Freundschaft",StringComparison.Ordinal)&&v.FriendPoints(4)==Valley.GiftLoved+Valley.GiftGrade+Valley.GiftDisliked,"Abneigung kostet Punkte");  // ↳ Zwanzig Punkte weniger.
        Check(v.GiftChoices(4).First(c=>c.Item=="onion") is {Known:true,Taste:GiftTaste.Disliked,Points:Valley.GiftDisliked},"Abneigung gemerkt");  // ↳ Nach dem Schenken bekannt.
        Sleep(v);Meet(v,4);  // ↳ Dritter Tag.
        var radish=LotOf(v,"radish");  // ↳ Radieschencharge.
        Check(v.GiveGift(4,radish.Id) is {Ok:false} limit&&limit.Message.Contains($"Ab Tag {giftDay+Valley.GiftWeek} wieder",StringComparison.Ordinal),"Zwei Geschenke je Woche");  // ↳ Nennt den Tag.
        Sleep(v,giftDay+Valley.GiftWeek-v.F.Day);Meet(v,4);  // ↳ Bis das erste Geschenk aus der Woche fällt.
        Check(v.FindLot(radish.Id)==null&&v.GiveGift(4,radish.Id) is {Ok:false} stale&&stale.Message=="Diese Charge gibt es nicht mehr.","Verdorbene Charge entsorgt");  // ↳ Radieschen halten keine Woche, der Tagesabschluss entsorgt sie.
        FarmFixtures.Stock(v,"radish",1,1);radish=LotOf(v,"radish");  // ↳ Frische Radieschen.
        Check(v.GiveGift(4,radish.Id) is {Ok:true} plain&&plain.Message.Contains($"+{Valley.GiftNeutral} Freundschaft",StringComparison.Ordinal)&&v.Friendship(4).GiftsThisWeek==2,"Wochenlimit endet");  // ↳ Neutral bringt zehn Punkte.
        v=Reload(v);  // ↳ Speicherstand mit Geschenken.
        Check(v.S.Friends!.People.First(f=>f.Id==4).Learned.SequenceEqual(["apple","onion","radish"]),"Gemerkte Waren nach dem Laden");  // ↳ Die Erfahrungen bleiben.

        // Geburtstag am Gasthof: Hofpost am Vortag, dreifache Punkte, kein Wochenlimit, Zeile für den Talboten.
        var w=Valley.Create(263);  // ↳ Frischer Hof für den Geburtstag.
        var (season,date)=w.Birthday(2);  // ↳ Geburtstag der Person im Gasthof.
        Check(season==0&&date==5&&w.BirthdayText(2)=="Frühling 5","Geburtstag am fünften Frühlingstag");  // ↳ Bei vierzehn Tagen je Jahreszeit.
        FarmFixtures.Stock(w,"tomato",6,1);FarmFixtures.Stock(w,"egg",2,2);  // ↳ Tomaten der Güte A und Eier der Güte Premium.
        w.Observe();Sleep(w,2);w.Observe();Meet(w,2);  // ↳ Tag 3.
        Check(w.GiveGift(2,LotOf(w,"tomato").Id).Ok&&w.FriendLevel(2)==0,"Erstes Tomatengeschenk");  // ↳ Fünfzig Punkte.
        Sleep(w);w.Observe();Meet(w,2);  // ↳ Tag 4.
        Check(w.GiveGift(2,LotOf(w,"tomato").Id) is {Ok:true} letter&&letter.Message.Contains("Neue Stufe: Nachbarschaft",StringComparison.Ordinal)&&w.FriendLevel(2)==1,"Stufe 1");  // ↳ Hundert Punkte.
        string name=w.S.People[2].Name;  // ↳ Aktueller Name der Person.
        Check(w.Notices.Any(n=>n.Path=="friends"&&n.Kind==BulletinKind.Farm&&n.Text.StartsWith($"Brief von {name}",StringComparison.Ordinal)&&  // ↳ Brief der Stufe 1.
            n.Text.Contains("Lieblingsgeschenke:",StringComparison.Ordinal)&&n.Text.Contains("Geburtstag: Frühling 5",StringComparison.Ordinal)),"Brief verrät Vorlieben und Geburtstag");  // ↳ Mit Ortsverweis zur Freundschaftsseite.
        Check(w.FriendNews().SequenceEqual([($"Morgen hat {name} Geburtstag. Ein Geschenk zählt dann dreifach.",w.AddressOf(2).Id)]),"Hofpost am Vortag");  // ↳ Ab Stufe 1 bekannt, mit dem Wohnhaus als Ort.
        Sleep(w);  // ↳ Tag 5, der Geburtstag.
        w.Observe();  // ↳ Hofpost am Morgen.
        Check(w.Notices.Any(n=>n.Path=="friends"&&n.Text==$"Heute hat {name} Geburtstag. Ein Geschenk zählt heute dreifach.")&&w.BirthdayToday(2)&&  // ↳ Erinnerung am Tag selbst.
            w.BirthdayChild()==w.S.People[2]&&w.VillageHeadline()==($"Dorfleben · Heute hat {name} Geburtstag","Ein Geschenk zählt heute dreifach","friends")&&  // ↳ Ohne Termin steht der Geburtstag allein.
            w.Edition().Contains(w.VillageLine()),"Geburtstag in Hofpost und Talbote");  // ↳ Dieselbe Zeile im Talboten des Kerns.
        var stranger=Valley.Create(263);Sleep(stranger,4);  // ↳ Derselbe Geburtstag ohne jeden Kontakt.
        Check(stranger.BirthdayToday(2)&&stranger.VillageLine()==""&&!stranger.Edition().Any(l=>l.Contains("Geburtstag",StringComparison.Ordinal)),"Unbekannter Geburtstag fehlt im Talboten");  // ↳ Erst ab Stufe 1 bekannt.
        // Fremder Geburtstag im Fenster (Fund aus dem Fensterdurchgang am 22.12.2026): Aus der Ferne nennt die Seite ihn nicht,
        // auch nicht über dreifache Punkte einer gemerkten Ware. Bei der Person erfährt die Hoffigur ihn, nach dem Gespräch
        // bleibt er für diesen Tag bekannt. Vorher zeigte die Seite „Heute Geburtstag“ schon auf Stufe 0 aus der Ferne.
        var guest=Valley.Create(263);  // ↳ Dieselbe Person auf Stufe 0.
        string ware=new[]{"radish","lettuce","onion","carrot","apple","potato"}.First(k=>guest.Taste(2,k) is GiftTaste.Liked or GiftTaste.Neutral);  // ↳ Eine Ware mit wenigen Punkten.
        int some=Valley.GiftPoints(guest.Taste(2,ware),1,false),three=Valley.GiftPoints(guest.Taste(2,ware),1,true);  // ↳ Punkte ohne und mit Geburtstag in Güte A.
        Check(some>0&&some+Valley.FriendTalk<Valley.FriendSteps[1]&&three==some*Valley.GiftBirthday,$"Ware für die Fremde · {ware}");  // ↳ Bleibt nach Geschenk und Gespräch auf Stufe 0.
        FarmFixtures.Stock(guest,ware,1,1);guest.Observe();Sleep(guest,2);guest.Observe();Meet(guest,2);  // ↳ Tag 3.
        Check(guest.GiveGift(2,LotOf(guest,ware).Id).Ok&&guest.FriendLevel(2)==0&&guest.TasteKnown(2,ware),"Geschenk an eine Fremde");  // ↳ Die Wirkung der Ware ist jetzt bekannt.
        Sleep(guest,2);guest.Observe();FarmFixtures.Stock(guest,ware,1,1);  // ↳ Tag 5, der Geburtstag, mit frischer Ware.
        void Away(){guest.Player.Jobs.Clear();guest.Player.Road.Clear();guest.Player.Next=null;guest.Player.Alpha=0;guest.Player.At=guest.Home.Door;}  // ↳ Die Hoffigur steht an der eigenen Haustür.
        Away();  // ↳ Aus der Ferne.
        Check(guest.BirthdayToday(2)&&guest.MeetBlock(2)!=""&&!guest.BirthdayNoticed(2)&&guest.Friendship(2) is {BirthdayToday:false,BirthdayKnown:false,Level:0}&&  // ↳ Seite ohne Geburtstag.
            guest.GiftChoices(2).Single(c=>c.Item==ware) is {Known:true} farChoice&&farChoice.Points==some&&guest.FriendNews().All(n=>!n.Text.Contains("Geburtstag",StringComparison.Ordinal)),"Fremder Geburtstag aus der Ferne verborgen");  // ↳ Auch die Punkte verraten ihn nicht.
        Meet(guest,2);  // ↳ Bei der Person.
        var near=guest.GiftChoices(2).Single(c=>c.Item==ware);  // ↳ Dieselbe Ware jetzt.
        Check(guest.Friendship(2).BirthdayToday&&near.Points==three&&guest.GiftPreview(2,near.Lot) is {Ok:true,Birthday:true} treat&&treat.Points==three,"Am Geburtstag bei der Person");  // ↳ Wahl und Vorschau nennen dieselben Punkte.
        Check(guest.Chat(2) is {Ok:true} told&&told.Message.Contains("Heute habe ich Geburtstag.",StringComparison.Ordinal)&&guest.FriendLevel(2)==0,"Die Fremde erzählt vom Geburtstag");  // ↳ Gespräch am Tag selbst.
        Away();  // ↳ Wieder aus der Ferne.
        Check(guest.Friendship(2).BirthdayToday&&guest.GiftChoices(2).Single(c=>c.Item==ware).Points==three,"Nach dem Gespräch bleibt der Geburtstag bekannt");  // ↳ Für den Rest des Tages.
        guest=Reload(guest);Check(guest.Friendship(2).BirthdayToday,"Nach dem Laden bekannt");Sleep(guest);  // ↳ Aus dem Spielstand, am nächsten Tag vorbei.
        Check(!guest.BirthdayToday(2)&&!guest.Friendship(2).BirthdayToday,"Am Folgetag kein Geburtstag");  // ↳ Nur am Tag selbst.
        Meet(w,2);  // ↳ Begegnung am Geburtstag.
        var egg=LotOf(w,"egg");  // ↳ Eier der Güte Premium.
        int party=(Valley.GiftLoved+2*Valley.GiftGrade)*Valley.GiftBirthday;  // ↳ Dreifache Punkte für eine Lieblingsware der besten Güte.
        Check(w.GiftBlock(2)==""&&w.GiftPreview(2,egg.Id) is {Ok:true,Birthday:true,Known:true,Taste:GiftTaste.Loved} cake&&cake.Points==party,"Geburtstag trotz Wochenlimit");  // ↳ Zwei Geschenke diese Woche zählen nicht.
        Check(w.GiveGift(2,egg.Id) is {Ok:true} feast&&feast.Message.Contains("Geburtstag, dreifach",StringComparison.Ordinal)&&w.FriendPoints(2)==100+party&&w.FriendLevel(2)==2&&  // ↳ Stufe 2 durch das Geburtstagsgeschenk.
            w.S.Friends!.People.First(f=>f.Id==2).BirthdayGift==w.F.Day,"Geburtstagsgeschenk");  // ↳ Gesondert vermerkt.
        Check(w.ChatLines(2)[0].Id=="birthday"&&w.Chat(2) is {Ok:true} wish&&wish.Message.Contains("Heute habe ich Geburtstag.",StringComparison.Ordinal)&&wish.Message.Contains("Tipp:",StringComparison.Ordinal),"Gespräch am Geburtstag mit Tipp");  // ↳ Ab Stufe 2 gibt es einen Tipp.
        w=Reload(w);  // ↳ Speicherstand mit Geburtstagsgeschenk.
        Sleep(w);Meet(w,2);FarmFixtures.Stock(w,"tomato",1,1);  // ↳ Tag 6 mit frischen Tomaten.
        Check(w.GiveGift(2,LotOf(w,"tomato").Id) is {Ok:false} after&&after.Message.Contains("Ab Tag 10 wieder",StringComparison.Ordinal),"Wochenlimit nach dem Geburtstag");  // ↳ Die Tage 3 und 4 zählen weiter.

        // Stufen 3 bis 5: Saatgut im Umschlag, Erholung beim Plaudern, Saatgut je Jahreszeit. Je Stufe genau ein Brief.
        var x=Valley.Create(11);  // ↳ Hof für die oberen Stufen.
        var market=FriendCards.Card(5);  // ↳ Karte des Wochenmarkts.
        // Der Tipp vom Wochenmarkt nennt die gefragteste Ware ohne Verb. Bis zum 23.12. hieß er „Am Markt ist Heidelbeeren gerade am gefragtesten.“
        string MarketTip(string key){var probe=Valley.Create(11);Check(probe.F.Market.TryGetValue(key,out var quote),"Kurs für "+key);quote!.Interest=99;return probe.TipTalk(5)??"";}  // ↳ Diese Ware ist am Markt mit Abstand am gefragtesten.
        string[] tips=[MarketTip("carrot"),MarketTip("heidelbeere")];  // ↳ Möhre heißt in der Einzahl, Heidelbeeren in der Mehrzahl.
        Check(market.Tip=="markt"&&tips.SequenceEqual(["Tipp: Am Markt gerade am gefragtesten: Möhre.","Tipp: Am Markt gerade am gefragtesten: Heidelbeeren."]),"Markttipp ohne Verb · "+string.Join(" | ",tips));  // ↳ Beide Sätze stimmen, gleich welche Zahl die Ware hat.
        Prime(x,5,Valley.FriendSteps[3]-10);Meet(x,5);  // ↳ Kurz vor Freundschaft.
        int seeds=Seeds(x),letters=x.Notices.Count(n=>n.Path=="friends");decimal money=x.F.Money;  // ↳ Saatgut, Briefe und Kasse davor.
        int sown=x.F.Seeds[market.Seed];  // ↳ Vorrat des Gegengeschenks.
        string opening=market.Tales[0][^1].Text;  // ↳ Erstes Kapitel des Wochenmarkts ohne besondere Bedingung (BP-058.19).
        Check(x.ChatLines(5).Any(l=>l.Id=="story"&&l.Text==opening),"Erstes Kapitel der Geschichte fällig");  // ↳ Persönliche Zeile aus der Geschichte.
        Check(x.Chat(5) is {Ok:true} third&&third.Message.Contains("Neue Stufe: Freundschaft",StringComparison.Ordinal)&&x.F.Seeds[market.Seed]==sown+Valley.FriendSeeds&&  // ↳ Drei Saatportionen.
            Seeds(x)==seeds+Valley.FriendSeeds&&x.F.Money==money&&x.Notices.Count(n=>n.Path=="friends")==letters+1&&  // ↳ Ein Brief, keine Kosten.
            third.Message.Contains($" erzählt Kapitel 1 von {FriendTales.Chapters}: ",StringComparison.Ordinal)&&x.Friendship(5).Line==opening,"Stufe 3 mit Saatgut und erstem Kapitel");  // ↳ Das Kapitel geht der Tageszeile vor, sein Text ist die gesagte Zeile.
        Sleep(x);Prime(x,5,Valley.FriendSteps[4]-5);Meet(x,5);  // ↳ Kurz vor Enge Freundschaft.
        x.S.Body=x.S.Body with{Fatigue=50};  // ↳ Müde Hoffigur.
        Check(x.Chat(5) is {Ok:true}&&x.FriendLevel(5)==4&&x.S.Body.Fatigue==50,"Stufe 4 ohne sofortige Erholung");  // ↳ Die Wirkung gilt ab dem nächsten Gespräch.
        Sleep(x);Meet(x,5);x.S.Body=x.S.Body with{Fatigue=50};  // ↳ Nächster Tag, wieder müde.
        Check(x.Chat(5) is {Ok:true} rest&&rest.Message.Contains($"Müdigkeit −{Valley.FriendRelief} %",StringComparison.Ordinal)&&x.S.Body.Fatigue==50-Valley.FriendRelief,"Erholung beim Plaudern");  // ↳ Drei Prozentpunkte weniger.
        Sleep(x);Prime(x,5,Valley.FriendSteps[5]-5);Meet(x,5);seeds=Seeds(x);  // ↳ Kurz vor Herzensfreundschaft.
        Check(x.Chat(5) is {Ok:true} heart&&x.FriendLevel(5)==5&&heart.Message.Contains("bringt",StringComparison.Ordinal)&&Seeds(x)==seeds+Valley.FriendSeasonSeeds,"Stufe 5 mit Saatgut zur Jahreszeit");  // ↳ Zwei Portionen sofort.
        int heartDay=x.F.Day;  // ↳ Tag der Herzensfreundschaft.
        Sleep(x);Meet(x,5);seeds=Seeds(x);  // ↳ Nächster Tag derselben Jahreszeit.
        Check(x.Chat(5).Ok&&Seeds(x)==seeds,"Saatgut nur einmal je Jahreszeit");  // ↳ Kein zweites Saatgut.
        int nextSeason=(heartDay-1)/x.F.Options.Length*x.F.Options.Length+x.F.Options.Length+1;  // ↳ Erster Tag der nächsten Jahreszeit.
        Sleep(x,nextSeason-x.F.Day);Meet(x,5);seeds=Seeds(x);  // ↳ Neue Jahreszeit.
        Check(x.Chat(5) is {Ok:true} summer&&summer.Message.Contains("bringt",StringComparison.Ordinal)&&Seeds(x)==seeds+Valley.FriendSeasonSeeds,"Saatgut in der neuen Jahreszeit");  // ↳ Wieder zwei Portionen.
        x=Reload(x);  // ↳ Speicherstand der Herzensfreundschaft.

        // Nachlassen ohne Kontakt: nach sieben Tagen drei Punkte je Tag, nie unter die erreichte Stufe.
        var y=Valley.Create(9331);  // ↳ Hof für das Nachlassen.
        Prime(y,3,Valley.FriendSteps[2]+20);int since=y.F.Day;  // ↳ Gute Nachbarschaft mit zwanzig Punkten Vorsprung.
        Sleep(y,Valley.FriendGrace);  // ↳ Schonfrist.
        Check(y.FriendPoints(3)==Valley.FriendSteps[2]+20&&y.Friendship(3).IdleDays==Valley.FriendGrace,"Schonfrist");  // ↳ Noch nichts verloren.
        Sleep(y,5);  // ↳ Fünf Tage danach.
        Check(y.FriendPoints(3)==Valley.FriendSteps[2]+20-5*Valley.FriendFade&&y.FriendLevel(3)==2,"Nachlassen nach der Schonfrist");  // ↳ Fünfzehn Punkte weniger.
        y=Reload(y);Sleep(y,20);  // ↳ Lange ohne Kontakt.
        Check(y.FriendPoints(3)==Valley.FriendSteps[2]&&y.FriendLevel(3)==2&&y.Friendship(3).IdleDays==y.F.Day-since,"Stufe bleibt erhalten");  // ↳ Endet an der Schwelle.
        Meet(y,3);  // ↳ Wiedersehen.
        Check(y.Chat(3).Ok&&y.FriendPoints(3)==Valley.FriendSteps[2]+Valley.FriendTalk&&y.S.Friends!.People[0].Points==Valley.FriendSteps[2]+Valley.FriendTalk,"Wiedersehen schreibt das Nachlassen fest");  // ↳ Neue Punkte ab der Schwelle.

        // Gegenproben: falsche Speicherteile werden beim Laden abgelehnt.
        int refused=0;  // ↳ Zählt die abgelehnten Speicherteile.
        foreach(var (what,spoil) in new (string,Action<FriendLedger>)[]{  // ↳ Je ein falscher Wert.
            ("Stufe ohne Punkte",b=>b.People[0].Reached=5),("Punkte über dem Höchstwert",b=>{b.People[0].Points=Valley.FriendMax+1;b.People[0].Reached=5;}),  // ↳ Stufe und Punkte.
            ("Kontakt in der Zukunft",b=>b.People[0].Contact=y.F.Day+1),("Gespräch nach dem Kontakt",b=>b.People[0].Talked=b.People[0].Contact+1),  // ↳ Zeitfolge.
            ("drei Geschenke",b=>b.People[0].Gifts=[1,2,3]),("doppelte Person",b=>b.People.Add(b.People[0])),("unbekannter Haushalt",b=>b.People[0].Id=6),  // ↳ Grenzen der Geschenke und Personen.
            ("unbekannte Ware",b=>b.People[0].Learned=["kuchen"]),("Saatgut ohne Herzensfreundschaft",b=>b.People[0].Seeded=1),  // ↳ Gemerkte Waren und Saatgut.
            ("Steuerzeichen",b=>b.People[0].Line="Hallo\u0007"),("leeres Buch",b=>b.People.Clear())}){  // ↳ Zeile und leeres Buch.
            var copy=FarmFixtures.Reload(y);  // ↳ Eine unabhängige Kopie.
            spoil(copy.S.Friends!);  // ↳ Verdirbt den Speicherteil.
            bool rejected=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){rejected=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(rejected,"Gegenprobe "+what);refused++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Friends==null,"Hof ohne Freundschaft lädt ohne Speicherteil");  // ↳ Ältere Höfe bleiben unverändert.
        // Erinnerung im Gespräch (BP-058.15 mit BP-083.05): Die stärkste wirksame Erinnerung eines Haushalts an Geschäfte mit
        // dem Hof steht ab dem Morgen danach unter seinen Zeilen. Sie bringt dieselben Punkte, Höfe ohne Dorfleben haben sie nicht.
        var r=Valley.NewFarm(263);  // ↳ Neuer Hof mit Dorfleben.
        r.Memorize(Valley.HomeCircle,"2","abgesagt","tomato");  // ↳ Die Gastwirtschaft hat vergeblich auf Tomaten gewartet.
        Check(r.ChatLines(2).All(l=>l.Id!="memory"),"Erinnerung im Gespräch erst ab dem Morgen danach");  // ↳ Am selben Tag wirkt sie noch nicht.
        Sleep(r);r=Reload(r);Meet(r,2);  // ↳ Nächster Morgen, nach dem Laden bei der Person.
        string remark=$"Auf „{Valley.Content.Goods["tomato"].Name}“ habe ich neulich vergeblich gewartet.";  // ↳ Satz aus Erinnerungen.psv mit dem Namen der Ware.
        Check(r.MemoryRemark(2)==remark&&r.ChatLines(2).Count(l=>l.Id=="memory"&&l.Text==remark)==1&&r.ChatLines(3).All(l=>l.Id!="memory"),"Erinnerung als Gesprächszeile");  // ↳ Nur bei diesem Haushalt.
        string calm=Business(r);  // ↳ Geschäftswerte vor dem Gespräch.
        Check(r.Chat(2,"memory") is {Ok:true} recalled&&recalled.Message.Contains($"„{remark}“",StringComparison.Ordinal)&&  // ↳ Die Person sagt den Satz selbst.
            r.FriendPoints(2)==Valley.FriendTalk&&r.Friendship(2).Line==remark&&Business(r)==calm,"Gespräch über die Erinnerung");  // ↳ Gleiche Punkte, Geschäft unverändert.
        var old=Valley.Create(263);old.Memorize(Valley.HomeCircle,"2","abgesagt","tomato");Sleep(old);  // ↳ Hof ohne Dorfleben mit demselben Anlass.
        Check(old.ChatLines(2).All(l=>l.Id!="memory"),"Ohne Dorfleben keine Erinnerung im Gespräch");  // ↳ Ältere Höfe plaudern wie bisher.
        // Eigene Stimme beim Plaudern (BP-058.15): Geburtstag, Fest, Wetter, Jahreszeit, Blick auf den Hof, Einkauf und Dorfschau sagt
        // jede Person mit eigenen Sätzen aus Freundschaft.psv. Kein Satz gehört zwei Personen, je Anlass stehen mindestens zwei, und sie
        // wechseln Tag für Tag der Reihe nach. Bis zum 23.12. sagten alle vier dieselben Sätze, und ein Beet hieß „1 Beete in Kultur“.
        // Die Sätze zum eigenen Tag (neighbour) zählen hier mit, ihren Wechsel mit dem Tagesplan prüft DayRoutineTests.
        int voices=0;  // ↳ Zahl der eigenen Sätze aller Personen.
        foreach(var c in FriendCards.All.Values){  // ↳ Je Person.
            Check(FriendCards.Voices.All(v=>c.Voice[v.Key].Count>=2),$"Mindestens zwei eigene Sätze je Anlass bei {c.Id}");  // ↳ Abwechslung in jedem Fall.
            Check(c.Voice["season|any"].All(t=>t.EndsWith(" {ware}.",StringComparison.Ordinal)),$"Ware am Satzende bei {c.Id}");  // ↳ So bleibt der Hinweis auf ein Geschenk deutlich.
            Check(c.Voice["birthday|today"].All(t=>t.StartsWith("Heute habe ich Geburtstag. ",StringComparison.Ordinal)),$"Geburtstag zuerst genannt bei {c.Id}");  // ↳ Der Anlass steht vorn.
            voices+=c.Voice.Values.Sum(l=>l.Count);  // ↳ Zählt die Sätze.
        }  // ↳ Ende der Personen
        var spoken=FriendCards.All.Values.SelectMany(c=>c.Voice.Values.SelectMany(l=>l)).ToArray();  // ↳ Alle Sätze aller Personen.
        Check(spoken.Distinct().Count()==spoken.Length&&spoken.Length==voices,"Kein Satz gehört zwei Personen");  // ↳ Jede Person klingt anders.
        var talk=Valley.Create(263);  // ↳ Hof ohne Dorfleben, die eigene Stimme gilt auf jedem Hof.
        string Said(int id,string key)=>talk.ChatLines(id).SingleOrDefault(l=>l.Id==key)?.Text??"";  // ↳ Die heutige Zeile eines Themas.
        HashSet<string> Own(int id,string key)=>FriendCards.Card(id).Voice[key].Select(talk.TaleText).ToHashSet();  // ↳ Eigene Sätze mit den Namen im Spielstand.
        List<string> heard=[];int rains=Own(3,"weather|rain").Count;  // ↳ Regensätze der Mühle, ein Tag je Satz.
        for(int day=0;day<rains;day++){  // ↳ So viele Regentage ohne Wechsel, wie die Mühle Regensätze hat.
            if(day>0)Sleep(talk);  // ↳ Nächster Tag.
            talk.F.Weather=talk.F.Forecast="rain";  // ↳ Heute und morgen Regen.
            var rain=Enumerable.Range(2,4).Select(id=>Said(id,"weather")).ToArray();  // ↳ Wetterzeile aller vier Personen.
            Check(rain.Distinct().Count()==4&&Enumerable.Range(2,4).All(id=>Own(id,"weather|rain").Contains(rain[id-2])),$"Regen in eigenen Worten an Tag {talk.F.Day}");  // ↳ Vier verschiedene eigene Sätze.
            heard.Add(rain[1]);  // ↳ Satz der Mühle.
        }  // ↳ Ende der Regentage
        Check(heard.Count==rains&&heard.ToHashSet().SetEquals(Own(3,"weather|rain")),"Sätze wechseln Tag für Tag der Reihe nach");  // ↳ Jeder Regensatz genau einmal.
        talk.F.Forecast="sun";  // ↳ Morgen Sonne.
        Check(Said(3,"weather")==heard[^1]+" "+FriendCards.Tomorrow["sun"],"Ansage für morgen hinter dem eigenen Satz");  // ↳ Die Ansage ist für alle gleich.
        for(int i=0;i<60&&talk.NextShow-talk.F.Day!=2;i++)Sleep(talk);  // ↳ Zwei Tage vor der nächsten Dorfschau.
        string show=talk.ShowName(talk.NextShow);  // ↳ Name der Schau.
        Check(talk.NextShow-talk.F.Day==2&&Enumerable.Range(2,4).All(id=>Said(id,"show") is var said&&said==talk.Voice(id,"show|soon",2,show)&&  // ↳ Eigener Satz zur Schau.
            said.Contains(show,StringComparison.Ordinal)&&said.Contains('2')&&!said.Contains('{')),"Dorfschau in zwei Tagen in eigenen Worten");  // ↳ Name und Tage stehen darin.
        int seasons=0;  // ↳ Personen mit einer Zeile zur Jahreszeit.
        for(int id=2;id<=5;id++){  // ↳ Alle vier Haushalte.
            if(Said(id,"season") is not {Length:>0} seasonLine)continue;  // ↳ Ohne Saisonware kein Thema.
            Check(seasonLine.StartsWith(talk.Voice(id,"season|any",ware:"")[..^1],StringComparison.Ordinal),"Jahreszeit in eigenen Worten bei "+id);  // ↳ Eigener Satz bis zur Ware am Ende.
            seasons++;  // ↳ Zählt die geprüften Zeilen.
        }  // ↳ Ende der Haushalte
        Check(seasons>=1&&talk.Voice(5,"patron|days",17) is var days&&days.Contains("17",StringComparison.Ordinal)&&!days.Contains('{'),"Einkaufstage in eigenen Worten");  // ↳ Zahl eingesetzt.
        foreach(var t in talk.F.Tiles){t.Crop="";t.Age=0;}  // ↳ Nichts in Kultur, ab hier ohne weiteren Tag.
        Check(Said(2,"farm")=="","Ohne Kultur kein Blick auf den Hof");  // ↳ Wie bisher kein Thema.
        Bloom.Tile[] beds=[new(){Crop="tomato"},new(){Crop="tomato"}];  // ↳ Zwei Beete wie in GuideTests, nur für diese Abfragen.
        talk.F.Tiles.Add(beds[0]);string one=Said(2,"farm");  // ↳ Ein Beet in Kultur.
        talk.F.Tiles.Add(beds[1]);string two=Said(2,"farm");  // ↳ Zwei Beete in Kultur.
        beds[0].Age=beds[0].Definition.Days;string ripe=Said(2,"farm");  // ↳ Eines davon reif.
        Check(Own(2,"farm|growing1").Contains(one)&&two==talk.Voice(2,"farm|growing",2)&&two.Contains('2')&&Own(2,"farm|ripe1").Contains(ripe),  // ↳ Einzahl und Mehrzahl.
            $"Ein Beet in der Einzahl · {one} · {two} · {ripe}");  // ↳ Nennt die Sätze.
        var (festTalk,marketTalk)=Festival();int traderTalk=Trader();  // ↳ Feste und Geburtstag im Talboten, Gruß beim Wanderhändler.
        Console.WriteLine($"OK FREUNDSCHAFT · Plaudern nur bei Begegnung, einmal je Tag, +{Valley.FriendTalk} Punkte unabhängig von der Zeile, Geste {Valley.FriendGesture} Spielminuten, "+  // ↳ Meldet das Ergebnis.
            $"Hingehen trifft {met} von {tries} beim ersten Weg, {night} Nachtwege abgelehnt, Vorschau gleich der Antwort in {previews} Fällen, beim Mähen „{held}“ · Modellwahl nur unter {allowed.Count} erlaubten Zeilen, erfundene Zeile fällt auf die Kernregel · {talks} Gespräche mit einer Person · {hinted} Gespräche zur Jahreszeit nennen ein Lieblingsgeschenk · "+  // ↳ Gespräche und Modell.
            $"Geschenke wie Eigenverbrauch gebucht, Lieblingsware +{Valley.GiftLoved+Valley.GiftGrade}, Abneigung −{-Valley.GiftDisliked} auch für Eingemachtes daraus, neutral +{Valley.GiftNeutral}, zwei je Woche, Geburtstag ×{Valley.GiftBirthday} ohne Wochenlimit · "+  // ↳ Geschenke.
            $"eigene Stimme beim Plaudern mit {voices} Sätzen in {FriendCards.Voices.Length} Anlässen, je Person und Anlass mindestens zwei im Wechsel von Tag zu Tag, ein Beet in der Einzahl · "+  // ↳ Eigene Sätze je Person.
            $"Briefe je Stufe einmal, Saatgut ab Stufe 3, Erholung ab Stufe 4, Saatgut zur Jahreszeit ab Stufe 5 in zwei Jahreszeiten · Nachlassen endet an der Stufe · "+  // ↳ Stufen und Nachlassen.
            $"Plaudern am Jahreszeitenfest +{festTalk}, am Markttag +{marketTalk} mit eigenem Gruß, beim Wanderhändler {traderTalk} Grüße an zwei Tagen, bekannter Geburtstag im Talboten, fremder erst bei der Person · "+  // ↳ Feste, Grüße und Talbote.
            "Erinnerung eines Haushalts ab dem Morgen danach als eigene Zeile mit gleichen Punkten, ohne Dorfleben keine · "+  // ↳ Erinnerung im Gespräch.
            $"Vertrauen, Treue, Aufschläge, Markt und Kasse unverändert · Laden gleich, {refused} falsche Speicherteile abgelehnt · Markttipp ohne Verb für Möhre und Heidelbeeren");  // ↳ Geschäft, Speicherstand und der Wortlaut des Markttipps.
    }  // ↳ Ende von Run
}  // ↳ Ende von FriendTests
