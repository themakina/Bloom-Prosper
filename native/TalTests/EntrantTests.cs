using System.Reflection;  // ↳ Liest die festen Namenslisten des Kerns für den Namensabgleich
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-094.21 · Mitbewerber und Sonderpreise der Dorfschau. Die Probe prüft beide Tabellen (Namen ohne Doppel im Spiel,
// Waren in den Klassen der Person, Sorten nur bei Waren mit Sorte, Preise mit passender Wertung, Anlässe ohne Namen und
// Zahlen), das Feld je Schau (Größe nach Jahr, niemand doppelt, fest je Hof, Tag und Klasse, jede Person und jeder Preis
// erreichbar), die Stärke im ersten und fünften Jahr, Platz und Gleichstand, die Regeln des Sonderpreises, die Hofpost
// am Vorabend, Meldung und Rückmeldung am Schautag, Speichern und Laden und dass das Lesen nichts bucht und keinen
// Zufallszug verbraucht. Kurzlauf: Tal.Tests --mitbewerber.
public static class EntrantTests  // ↳ Bündelt die Proben zu Mitbewerbern und Sonderpreisen
{  // ↳ Beginn von EntrantTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Mitbewerber · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein
    static Bulletin[] Notes(Valley v,string start)=>v.Notices.Where(n=>n.Day==v.F.Day&&n.Kind==BulletinKind.Honour&&n.Text.StartsWith(start,StringComparison.Ordinal)).ToArray();  // ↳ Heutige Ehrenmeldungen mit diesem Anfang
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Speichern und Laden
    static int Day(int year,int season)=>((year-1)*4+season+1)*14;  // ↳ Schautag bei vierzehn Tagen je Jahreszeit
    const int Worlds=200;  // ↳ Höfe für Verteilung und Erreichbarkeit

    public static void Run(){  // ↳ Alle Teilprüfungen in fester Reihenfolge
        int names=Tables();  // ↳ Tabellen und Namensabgleich
        var (fields,early,late,goldEarly,goldLate)=Fields();  // ↳ Feld, Stärke und Erreichbarkeit
        Rules();  // ↳ Wertung des Sonderpreises an gebauten Stücken
        var (place,prize,eve)=Play();  // ↳ Schau auf einem echten Hof
        Console.WriteLine($"OK MITBEWERBER · {EntrantBook.Entrants.Count} Leute aus dem Dorf und {EntrantBook.Prizes.Count} Sonderpreise, kein Vor- oder Nachname aus {names} Namen im Spiel doppelt, "+  // ↳ Marker der Kernprobe
            $"{fields} Felder über {Worlds} Höfe mit 2 bis 3 Leuten im ersten und 3 bis 4 ab dem dritten Jahr, alle Leute und Preise erreichbar, Ø {early:0.0} Punkte und {goldEarly:0} % Gold "+  // ↳ Mit Belegen aus dem Lauf
            $"im ersten Jahr, Ø {late:0.0} Punkte und {goldLate:0} % Gold ab dem fünften, Gleichstand für den Hof, Hofpost am Vorabend „{eve}“, "+  // ↳ Stärke und Vorabend
            $"Platz „{place}“, Sonderpreis „{prize}“, gleich nach dem Laden, ohne Zufallszug, Buchung und Spielstandsfeld");  // ↳ Ende des Markers
    }  // ↳ Ende von Run

    // Feste Namenslisten des Kerns, auch private, damit keine Person aus dem Dorf wie ein Huhn, ein Nachbar, eine Kuh oder
    // jemand aus einem Nachbardorf heißt. Eine umbenannte Liste fällt hier auf, statt still zu fehlen.
    static IEnumerable<string> Listed(Type type,string field){  // ↳ Eine Liste per Reflexion
        var info=type.GetField(field,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);  // ↳ Feld der Klasse
        Check(info?.GetValue(null) is string[],$"Namensliste {type.Name}.{field} fehlt");  // ↳ Die Liste muss es geben
        return (string[])info!.GetValue(null)!;  // ↳ Namen der Liste
    }  // ↳ Ende von Listed
    static int Tables(){  // ↳ Prüft Leute und Preise
        var entrants=EntrantBook.Entrants;var prizes=EntrantBook.Prizes;  // ↳ Beide Tabellen
        Check(entrants.Count==30&&prizes.Count==48,$"Tabellen mit {entrants.Count} Leuten und {prizes.Count} Preisen");  // ↳ Feste Zahl mit den drei Leuten und acht Preisen des sechsten Jahres, neue Zeilen ändern auch die Doku
        var world=Valley.Create(263);  // ↳ Ein gewöhnlicher Hof für Dorfleute und Betreiber
        HashSet<string> firsts=[  // ↳ Alle Vornamen und Rufnamen, die das Spiel schon nennt
            ..world.S.People.Select(p=>p.Name),..Valley.Content.Buyers.Values.Select(b=>b.Name),..Pasture.Names,  // ↳ Hofleitung, Dorfleute, Betreiber und Weidetiere
            ..Applicant.All.Select(a=>a.Name.Split(' ')[0]),..Listed(typeof(Bird),"hens"),..Listed(typeof(Bird),"roosters"),  // ↳ Bewerbungen und Hühner
            ..Listed(typeof(Valley),"neighbours"),..Listed(typeof(Townships),"women"),..Listed(typeof(Townships),"men"),  // ↳ Nachbarn im Ortsteil und in den Nachbardörfern
            ..Valley.Library.Groups["person"].Entries.Select(e=>e.Name.Split(' ')[0])];  // ↳ und die Personen des Ressourcenregisters
        HashSet<string> taken=[..firsts,..Applicant.All.SelectMany(a=>a.Name.Split(' ').Skip(1)),  // ↳ Dazu alle Nachnamen der Bewerbungen
            ..Valley.Library.Groups["person"].Entries.SelectMany(e=>e.Name.Split(' ').Skip(1)),  // ↳ und des Ressourcenregisters
            ..Listed(typeof(Townships),"families"),..Listed(typeof(Relics),"families")];  // ↳ und der Nachbardörfer und Fundstücke
        foreach(var r in entrants){  // ↳ Jede Person aus dem Dorf
            Check(r.Name.Split(' ').All(n=>!taken.Contains(n)),"Name schon im Spiel · "+r.Name);  // ↳ Weder Vor- noch Nachname doppelt
            Check(r.Goods.All(k=>r.Classes.Contains(ShowBook.ClassOf(k)!.Key))&&r.Classes.All(c=>r.Goods.Count(k=>ShowBook.ClassOf(k)!.Key==c)>=2),"Waren außerhalb der Klassen · "+r.Name);  // ↳ Je Klasse mindestens zwei
            Check(!r.Bred||r.Goods.Any(EntrantBook.Nameable),"eigene Sorte ohne Ware mit Sorte · "+r.Name);  // ↳ Die Angabe wirkt
        }  // ↳ Ende der Leute
        Check(new[]{"apple","apfelmus","pea","bean","pumpkin"}.All(EntrantBook.Nameable)&&new[]{"carrot","lavender","egg","berry","jam"}.All(k=>!EntrantBook.Nameable(k)),"Waren mit Sorte");  // ↳ Wie ShowBook.Score
        var people=entrants.SelectMany(r=>r.Name.Split(' ')).ToArray();  // ↳ Namensteile der Leute
        foreach(var p in prizes){  // ↳ Jeder Sonderpreis
            Check(!people.Any(n=>p.Reason.Contains(n,StringComparison.Ordinal))&&!firsts.Any(n=>System.Text.RegularExpressions.Regex.IsMatch(p.Reason,$@"\b{n}\b")),"Name im Anlass · "+p.Reason);  // ↳ Keine Leute und keine Vornamen, Familiennamen wie Winter sind auch gewöhnliche Wörter
            Check(!new[]{"fest","Fest","Markttag","Händler","Dorfprojekt","Tafel","Kranz"}.Any(w=>p.Reason.Contains(w,StringComparison.Ordinal)),"Fest, Termin oder Projekt im Anlass · "+p.Reason);  // ↳ Die haben eigene Meldungen
            Check(p.Rule!="saison"||p.Seasons.All(s=>ShowBook.Class(p.Class)!.Items.Any(k=>ShowBook.InSeason(k,s))),"Saisonpreis ohne Saisonware · "+p.Reason);  // ↳ Saisonware muss es geben
            Check(p.Rule!="sorte"||ShowBook.Class(p.Class)!.Items.Any(EntrantBook.Nameable),"Sortenpreis ohne Sorte · "+p.Reason);  // ↳ Benannte Sorten muss es geben
        }  // ↳ Ende der Preise
        foreach(var c in ShowBook.Classes)Check(prizes.Count(p=>p.Class==c.Key)>=3,"Klasse mit zu wenig Preisen · "+c.Key);  // ↳ Jede Klasse kommt dran
        return taken.Count;  // ↳ Zahl der geprüften Namen
    }  // ↳ Ende von Tables

    // Felder über viele Höfe: Größe nach Jahr, niemand doppelt, Waren aus der eigenen Liste, Sorte nur wo möglich, gleich
    // bei jedem Aufruf. Die Leute werden über die Jahre stärker, jede Person und jeder Preis kommt vor.
    static (int,double,double,double,double) Fields(){  // ↳ Rechnet nur, ändert nichts
        HashSet<string> seen=[],chosen=[];int fields=0;  // ↳ Erreichte Leute und Preise
        List<int> early=[],late=[];int goldEarly=0,goldLate=0;  // ↳ Punkte im ersten und ab dem fünften Jahr
        for(uint seed=1;seed<=Worlds;seed++)for(int year=1;year<=6;year++)for(int season=0;season<4;season++){  // ↳ Sechs Jahre auf jedem Hof
            int day=Day(year,season);  // ↳ Schautag
            var prize=Valley.PrizeOf(seed,day,year,season)!;  // ↳ Preis der Schau
            Check(prize.Seasons.Contains(season)&&(year>EntrantBook.LastYear||prize.Year==year)&&Valley.PrizeOf(seed,day,year,season)==prize,"Preis passt nicht zu Jahr oder Jahreszeit");  // ↳ Fest und passend
            chosen.Add(prize.Reason);  // ↳ Preis erreicht
            foreach(var c in ShowBook.Classes){  // ↳ Jede Klasse
                var field=Valley.EntrantField(seed,day,year,season,c.Key);fields++;  // ↳ Feld der Klasse
                Check(field.Length is >=2 and <=4&&(year>1||field.Length<=3)&&(year<2||field.Length>=3)&&field.Select(p=>p.Who).Distinct().Count()==field.Length,$"Feld {c.Key} Jahr {year} mit {field.Length} Leuten");  // ↳ Größe nach Jahr, jede Person einmal
                Check(field.SequenceEqual(Valley.EntrantField(seed,day,year,season,c.Key)),"Feld ändert sich beim zweiten Lesen");  // ↳ Fest je Hof, Tag und Klasse
                foreach(var p in field){  // ↳ Jedes Stück
                    var who=p.Who!;seen.Add(who.Name);  // ↳ Person erreicht
                    Check(who.Year<=year&&who.Classes.Contains(c.Key)&&who.Goods.Contains(p.Item)&&ShowBook.ClassOf(p.Item)==c,$"Stück passt nicht · {who.Name} {p.Item}");  // ↳ Eigene Ware der Klasse
                    Check(p.Score.Season==ShowBook.InSeason(p.Item,season)&&p.Score.Named==(who.Bred&&EntrantBook.Nameable(p.Item))&&p.Score.Fresh is >=1 and <=100&&p.Score.Grade is >=0 and <=2,$"Wertung passt nicht · {who.Name}");  // ↳ Regeln wie beim Hof
                    Check(p.Score.Season||!who.Goods.Any(k=>ShowBook.ClassOf(k)==c&&ShowBook.InSeason(k,season)),$"Saisonware nicht zuerst · {who.Name}");  // ↳ Mit Saisonware kommt Saisonware
                    if(year==1){early.Add(p.Score.Total);if(p.Score.Medal==3)goldEarly++;}  // ↳ Erstes Jahr
                    if(year>=5){late.Add(p.Score.Total);if(p.Score.Medal==3)goldLate++;}  // ↳ Ab dem fünften Jahr
                }  // ↳ Ende der Stücke
            }  // ↳ Ende der Klassen
        }  // ↳ Ende der Höfe
        Check(seen.Count==EntrantBook.Entrants.Count,$"nur {seen.Count} Leute erreichbar");  // ↳ Jede Person kommt vor
        Check(chosen.Count==EntrantBook.Prizes.Count,$"nur {chosen.Count} Preise erreichbar");  // ↳ Jeder Preis kommt vor
        double a=early.Average(),b=late.Average(),ga=100.0*goldEarly/early.Count,gb=100.0*goldLate/late.Count;  // ↳ Mittel und Goldanteil
        Check(a is >=65 and <=74&&b>=a+7&&ga<=15&&gb>=25,$"Stärke {a:0.0} und {ga:0} % Gold im ersten, {b:0.0} und {gb:0} % ab dem fünften Jahr");  // ↳ Die Leute wachsen mit dem Hof
        // Neue Leute im sechsten Jahr ändern die Stärke nicht: Ab dem fünften Jahr bringt jede Person bei gleichem Wurf dasselbe Stück.
        foreach(var who in EntrantBook.Entrants)for(uint roll=0;roll<16;roll++)  // ↳ Jede Person mit mehreren Würfen
            Check(Valley.EntrantPiece(who,who.Classes[0],EntrantBook.LastYear+1,1,roll)==Valley.EntrantPiece(who,who.Classes[0],EntrantBook.Grown,1,roll),"Stärke wächst nach dem fünften Jahr · "+who.Name);  // ↳ Gleiche Ware, Güte und Frische im fünften und siebten Jahr
        Check(Valley.EntrantField(1,Day(1,0),1,0,"preis").Length==0,"Unbekannte Klasse");  // ↳ Ohne Feld statt Fehler
        return (fields,a,b,ga,gb);  // ↳ Belege für den Marker
    }  // ↳ Ende von Fields

    // Der Sonderpreis an gebauten Stücken: nur mit Medaille, Saisonware und Sorte wo verlangt, Gleichstand für das frühere.
    static void Rules(){  // ↳ Rechnet nur, ändert nichts
        var someone=EntrantBook.Entrants[0];  // ↳ Eine Person für fremde Stücke
        ShowPiece Own(int grade,int fresh,bool season,bool named)=>new(null,"carrot",new(grade,fresh,season,named));  // ↳ Stück des Hofs
        ShowPiece Other(int grade,int fresh,bool season,bool named)=>new(someone,"carrot",new(grade,fresh,season,named));  // ↳ Fremdes Stück
        var weak=Own(0,30,false,false);  // ↳ 25 + 10 = 35 Punkte, ohne Medaille
        Check(weak.Score.Medal==0&&EntrantBook.Winner("punkte",[weak])==null,"Ohne Medaille kein Preis");  // ↳ Mindestens Bronze
        var farm=Own(1,90,true,false);var other=Other(1,90,true,false);  // ↳ Beide 80 Punkte
        Check(EntrantBook.Winner("punkte",[farm,other])==farm&&EntrantBook.Winner("frisch",[farm,other])==farm,"Gleichstand für den Hof");  // ↳ Das frühere Stück gewinnt
        var fresher=Other(1,96,true,false);  // ↳ Frischer bei gleichen Punkten
        Check(EntrantBook.Winner("frisch",[farm,fresher])==fresher&&EntrantBook.Winner("punkte",[farm,fresher])==farm,"Frische zählt nur beim Frischepreis");  // ↳ 96 % gegen 90 %, Punkte gleich
        var premium=Other(2,60,false,false);  // ↳ 55 + 20 = 75 Punkte, Güte Premium
        Check(EntrantBook.Winner("guete",[farm,premium])==premium&&EntrantBook.Winner("punkte",[farm,premium])==farm,"Güte vor Punkten");  // ↳ Premium schlägt A trotz weniger Punkten
        Check(EntrantBook.Winner("saison",[premium,farm])==farm&&EntrantBook.Winner("saison",[premium])==null,"Saisonpreis nur für Saisonware");  // ↳ Ohne Saisonware kein Gewinner
        var named=Other(1,60,false,true);  // ↳ 40 + 20 + 5 = 65 Punkte, benannte Sorte
        Check(EntrantBook.Winner("sorte",[farm,named])==named&&EntrantBook.Winner("sorte",[farm])==null,"Sortenpreis nur für benannte Sorten");  // ↳ Ohne Sorte kein Gewinner
        var prize=EntrantBook.Prizes[0];  // ↳ Sonderpreis der Mühle für die frischeste Ware
        Check(Valley.PrizeText(new(prize,farm))==$"Den {prize.Title} {prize.Aim} gewinnst du."&&  // ↳ Der Hof gewinnt
            Valley.PrizeText(new(prize,fresher))==$"Den {prize.Title} {prize.Aim} gewinnt {someone.Name} (Möhre, Frische 96 %)."&&  // ↳ Eine Person gewinnt mit ihrer Frische
            Valley.PrizeText(new(prize,null))==$"Den {prize.Title} {prize.Aim} vergibt die Jury diesmal nicht. {prize.Need}","Sätze zum Sonderpreis");  // ↳ Niemand erfüllt die Bedingung
        var place=new ShowPlace(1,3,null,other,weak);  // ↳ Platz 1 mit Gleichstand
        Check(Valley.PlaceText(place)==$"Platz 1 von 3, punktgleich mit {someone.Name} (Möhre, 80 Punkte)."&&Valley.PlaceText(new(2,4,other,null,weak))==$"Platz 2 von 4 hinter {someone.Name} (Möhre, 80 Punkte)."&&  // ↳ Gleichstand und Platz 2
            Valley.PlaceText(new(3,4,other,null,weak)).EndsWith($". Die Klasse gewinnt {someone.Name} (Möhre, 80 Punkte).",StringComparison.Ordinal)&&Valley.PlaceText(new(1,1,null,null,null))=="","Sätze zum Platz");  // ↳ Weiter hinten und ohne Feld
    }  // ↳ Ende von Rules

    // Eine Schau auf einem echten Hof mit siebentägigen Jahreszeiten: Vorabend, Einreichung in der Preisklasse und in
    // einer anderen Klasse, Platz in der Meldung, Rückmeldung wie bisher, nichts gebucht, gleich nach dem Laden.
    static (string,string,string) Play(){  // ↳ Belege für den Marker
        var v=ShowTests.Farm(5);  // ↳ Hof am fünften Morgen, die Schau ist an Tag 7
        Check(v.ShowPrizeOn(5)==null&&v.ShowField(6,"wurzel").Count==0&&v.ShowPrizeOn(7) is not null&&v.ShowField(7,"wurzel").Count>=2,"Feld und Preis nur am Schautag");  // ↳ Andere Tage ohne Feld
        Yes(v.Finish());v.Observe();  // ↳ Vorabend
        var prize=v.ShowPrizeOn(7)!;var cls=ShowBook.Class(prize.Class)!;  // ↳ Preis der Frühjahrsschau
        var eve=Notes(v,"Dorfschau · Sonderpreis ").Single();  // ↳ Genau eine Karte am Vorabend
        Check(eve.Text==$"Dorfschau · {prize.Title} · Morgen vergibt die Jury ihn {prize.Aim} in der Klasse {cls.Name}. {prize.Need} {prize.Reason}"&&eve.Path=="chronicle"&&  // ↳ Stifter, Ziel, Klasse, Bedingung und Anlass
            Notes(v,"Dorfschau · Morgen ist Frühjahrsschau · ").Length==1&&v.Notices.ToList().IndexOf(eve)>v.Notices.ToList().FindIndex(n=>n.Text.StartsWith("Dorfschau · Morgen ist",StringComparison.Ordinal)),"Karte am Vorabend unter der Ankündigung");  // ↳ Die Ankündigung bleibt oben
        Yes(v.Finish());v.Observe();  // ↳ Schautag
        Check(Notes(v,"Dorfschau · Sonderpreis ").Length==0&&v.PrizeOutcome(7)==null,"Am Schautag keine zweite Karte, Vergabe erst nach der Einreichung");  // ↳ Ohne Stück des Hofs offen
        var before=ValleyStore.Encode(v);int draws=v.F.World.Draws;  // ↳ Spielstand und Zufallszüge vorher
        var field=v.ShowField(7,cls.Key);_=v.ShowPrizeOn(7);  // ↳ Feld und Preis lesen
        Check(ValleyStore.Encode(v).SequenceEqual(before)&&v.F.World.Draws==draws,"Lesen ändert den Spielstand");  // ↳ Keine Buchung, kein Zug
        string item=cls.Items.First(k=>ShowBook.InSeason(k,0)&&!EntrantBook.Nameable(k));  // ↳ Frische Saisonware der Preisklasse
        decimal cash=v.F.Money;  // ↳ Geld vorher
        var done=v.EnterShow(cls.Key,ShowTests.Supply(v,item,2));  // ↳ Premium, frisch geerntet
        Yes(done);  // ↳ Angenommen
        var entry=v.ShowEntries.Single();var place=v.ShowPlaceOf(entry);  // ↳ Eintrag und Platz
        int own=v.ShowScoreOf(entry).Total;  // ↳ Punkte des Hofs
        Check(place.Place==1+field.Count(r=>r.Score.Total>own)&&place.Field==field.Count+1&&v.F.Money==cash,"Platz im Feld");  // ↳ Platz aus den fremden Punkten, ohne Geld
        Check(done.Message.Contains($"   ·   {own} Punkte",StringComparison.Ordinal)&&!done.Message.Contains("Platz",StringComparison.Ordinal),"Rückmeldung wie bisher · "+done.Message);  // ↳ Ohne Platz, so passt die Zeile im Tagebuch weiter in voller Schrift
        var outcome=v.PrizeOutcome(7)!;  // ↳ Vergabe nach der Einreichung
        Check(outcome.Prize==prize&&outcome.Winner==EntrantBook.Winner(prize.Rule,[new(null,item,v.ShowScoreOf(entry)),..field]),"Vergabe nach den Regeln");  // ↳ Hof vorn, dann das Feld
        v.Observe();  // ↳ Meldung zur Wertung
        var note=Notes(v,"Dorfschau · ").Single(n=>n.Text.Contains(" von 100 Punkten in der Klasse "+cls.Name+".",StringComparison.Ordinal));  // ↳ Meldung der Preisklasse
        string placeText=Valley.PlaceText(place),prizeText=Valley.PrizeText(outcome);  // ↳ Erwartete Sätze
        Check(note.Text.EndsWith(". "+placeText+" "+prizeText,StringComparison.Ordinal),"Meldung ohne Platz oder Preis · "+note.Text);  // ↳ Platz und Preis hinter der Wertung
        var other=ShowBook.Classes.First(c=>c.Key!=cls.Key&&c.Items.Any(k=>ShowBook.InSeason(k,0)&&!EntrantBook.Nameable(k)));  // ↳ Eine andere Klasse
        Yes(v.EnterShow(other.Key,ShowTests.Supply(v,other.Items.First(k=>ShowBook.InSeason(k,0)&&!EntrantBook.Nameable(k)),1)));v.Observe();  // ↳ Gütestufe A in der anderen Klasse
        var second=Notes(v,"Dorfschau · ").Single(n=>n.Text.Contains(" in der Klasse "+other.Name+".",StringComparison.Ordinal));  // ↳ Meldung der anderen Klasse
        Check(second.Text.EndsWith(" "+Valley.PlaceText(v.ShowPlaceOf(v.ShowEntries[^1])),StringComparison.Ordinal)&&!second.Text.Contains("Sonderpreis",StringComparison.Ordinal),"Andere Klasse ohne Sonderpreis");  // ↳ Nur Platz
        var w=Reload(v);  // ↳ Speichern und Laden
        Check(w.ShowPlaceOf(entry)==place&&w.PrizeOutcome(7)==outcome&&w.ShowField(7,cls.Key).SequenceEqual(field)&&ValleyStore.Encode(w).SequenceEqual(ValleyStore.Encode(v)),"Nach dem Laden anders");  // ↳ Gleich, ohne neues Feld im Spielstand
        // Gleichstand mit einer Person aus dem Feld: Der Hof liegt vorn, die Meldung sagt punktgleich.
        var tie=field[0];var level=entry with{Grade=tie.Score.Grade,Fresh=tie.Score.Fresh,Season=tie.Score.Season,Item=tie.Item};  // ↳ Gleiche Punkte wie die erste Person
        var even=v.ShowPlaceOf(level);  // ↳ Platz bei Gleichstand
        Check(v.ShowScoreOf(level).Total==tie.Score.Total&&even.Place==1+field.Count(r=>r.Score.Total>tie.Score.Total)&&(even.Place>1||Valley.PlaceText(even).Contains("punktgleich mit "+tie.Who!.Name,StringComparison.Ordinal)),"Gleichstand für den Hof");  // ↳ Niemand mit gleichen Punkten liegt vorn
        // Bis zum sechsten Jahr wählt die Schau unter den Preisen ihres Jahres, ab dem siebten unter allen ihrer Jahreszeit.
        Check(EntrantBook.PrizesOf(0,EntrantBook.LastYear+1).Count==EntrantBook.Prizes.Count(p=>p.Seasons.Contains(0))&&EntrantBook.PrizesOf(0,6).All(p=>p.Year==6)&&EntrantBook.PrizesOf(0,3).All(p=>p.Year==3),"Preise ab dem siebten Jahr");  // ↳ Im sechsten Jahr die eigenen Preise, danach alle der Jahreszeit
        return (placeText,prizeText,eve.Text);  // ↳ Sätze aus dem Lauf
    }  // ↳ Ende von Play
}  // ↳ Ende von EntrantTests
