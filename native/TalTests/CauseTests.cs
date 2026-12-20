using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Ursachen für Güte und Ertrag (BP-091.07, erste Stufe): Für jedes bepflanzte Beet ergeben die gezeigten Einflüsse
// zusammen genau die Güte und die erwartete Ernte, die der Kern rechnet. Kein Einfluss erscheint ohne Wirkung.
// Geprüft über mehrere Höfe und Tage, gegossen und ungegossen, mit Trockenperioden.
static class CauseTests  // ↳ Definiert die Klasse CauseTests
{  // ↳ Beginn von CauseTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Ursachen · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work

    static void WeatherLoss()  // ↳ Prüft einzelne und überlagerte Witterungsfolgen auf demselben Beet.
    {  // ↳ Ein fester Hof hält Boden und Saat bei allen Gegenproben gleich.
        var v=Valley.Create(263);var at=new Cell(0,0);  // ↳ Start mit verfügbarem Radieschensaatgut.
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish",1));  // ↳ Erst die reguläre Aussaat legt den Pflanzenverlauf an.
        var t=v.F.Find(v.At(at)!.Id)!;var h=v.History(t)!;  // ↳ Das Protokoll bleibt an die gesäte Pflanze gebunden.
        Check(v.SetChainRules(3,3,3).Ok,"Wetterregeln");h.Hail=1;  // ↳ Ein Hageltreffer auf hoher Stufe kostet auch Ertrag.
        var c=v.CausesOf(t.Id)!;  // ↳ Dieselbe Rechnung wird im Hofbuch angezeigt.
        Check(c.Units==v.Game.HarvestUnits(t)&&c.Causes.Any(x=>x.Label=="Hagel"&&x.Units<0),$"Hagel im Hofbuch {c.Units} statt {v.Game.HarvestUnits(t)} Stück");  // ↳ Fehlt der Treffer, ist die Erwartung zu hoch.
        Check(c.Weather.Single() is {Label:"Hagel",Count:1,Grade:-1}&&c.WeatherLoss==v.HailToll(t).Missing,"Hagel als eigener Wetterbeleg");  // ↳ Besonders die zuvor fehlenden Stücke prüfen.
        h.Rot=6;h.Thirst=6;h.Frost=3;  // ↳ Die maximalen Einzelverluste treffen dieselbe Ernte.
        var saved=ValleyStore.Encode(v);  // ↳ Die Vorschau darf weder Verlauf noch Hofzustand ändern.
        c=v.CausesOf(t.Id)!;  // ↳ Das Hofbuch muss alle Belege nebeneinander zeigen.
        Check(c.Weather.Count==4&&c.Weather.All(w=>w.Advice.Length>0)&&c.WeatherGrade==-1&&c.WeatherLoss==3,"Vier Wetterfolgen ohne Addition");  // ↳ Die stärksten drei Fälle kosten zusammen drei Stück vor der Mindesternte.
        Check(c.Causes.Count(x=>x.Label=="Mehrere Wetterfolgen")==2&&c.UnitSum==v.Game.HarvestUnits(t)&&c.GradeSum==v.Game.Grade(t),"Gleichstand bei Güte und Ernte");  // ↳ Grenzen bleiben als eigene Einflüsse sichtbar.
        Check(saved.SequenceEqual(ValleyStore.Encode(v)),"Einzelvergleich ohne Buchung");  // ↳ Das Öffnen ist rein lesend.
        var copy=FarmFixtures.CheckedReload(v,Check);var next=copy.CausesOf(t.Id)!;  // ↳ Nur der bestehende Verlauf wird gespeichert.
        Check(next.Weather.SequenceEqual(c.Weather)&&c.Causes.SequenceEqual(next.Causes),"Wetterbelege nach dem Laden");  // ↳ Die Neuberechnung soll identisch ausfallen.
        v.SetNature(HabitatSettings.Active);h.Missing=4;c=v.CausesOf(t.Id)!;  // ↳ Eine höhere Einbuße aus dem Schadensmodell hat für die Stücke Vorrang.
        Check(c.WeatherLoss==0&&c.WeatherGrade==-1&&c.Causes.Any(x=>x.Label=="Schäden an der Pflanze"&&x.Units==-4)&&c.UnitSum==v.Game.HarvestUnits(t),"Keine Zusatzstücke bei stärkerem Pflanzenschaden");  // ↳ Die Güte bleibt weiterhin durch Wetter bestimmt.
        Check(v.SetChainRules(0,0,0).Ok&&v.CausesOf(t.Id)!.Weather.Count==0,"Keine wirksame Wetterregel");  // ↳ Gespeicherte Zähler allein rechtfertigen keine Schadensanzeige.
        Console.WriteLine("OK WETTERBELEGE · Hagel, Nässe, Trockenstress und Frost vor und nach Laden · stärkster Abzug je Wert · Pflanzenschaden und ausgeschaltete Regeln");  // ↳ Den geprüften Umfang von den Langzeitproben trennen.
    }  // ↳ Ende der Gegenprobe.
    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        WeatherLoss();  // ↳ Hagel und konkurrierende Belastungen vor dem Hofvergleich prüfen.
        int beds=0,samples=0,losing=0;  // ↳ Legt beds, samples, losing vom Typ int an
        var lines=new SortedSet<string>(StringComparer.Ordinal);  // ↳ Initialisiert lines mit ein neues Objekt vom Typ SortedSet<string>
        var labels=new SortedSet<string>(StringComparer.Ordinal);  // ↳ Initialisiert labels mit ein neues Objekt vom Typ SortedSet<string>
        foreach(uint seed in new uint[]{263,264,265}){  // ↳ Verarbeitet jedes seed aus new uint[]{263,264,265}
            var v=Valley.Create(seed);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(seed)
            Check(v.CausesOf(-1)==null,"Kein Beet ohne Ursachen");  // ↳ Prüft „Kein Beet ohne Ursachen“
            // Drei Beete aus dem Startsaatgut, eines davon dicht gesät.
            var planted=new List<Tile>();  // ↳ Initialisiert planted mit ein neues Objekt vom Typ List<Tile>
            for(int z=0;z<=12&&planted.Count<3;z+=2)for(int x=-2;x<=12&&planted.Count<3;x+=2){  // ↳ Wiederholt den Schritt, solange z<=12&&planted.Count<3
                var c=new Cell(x,z);var r=v.Order("hoe",c);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
                if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
                Work(v,r);  // ↳ Ruft Work auf
                string crop=v.F.Seeds.Where(p=>p.Value>0).Select(p=>p.Key).OrderBy(k=>k,StringComparer.Ordinal).FirstOrDefault()??"";  // ↳ Initialisiert crop mit v.F.Seeds.Where(p=>p… oder ersatzweise ""
                if(crop==""){Work(v,v.Buy("radish",2));crop="radish";}  // ↳ Führt den Zweig aus, wenn crop==""
                var sow=v.Order("sow",c,crop,planted.Count==2?1:0);  // ↳ Initialisiert sow mit v.Order("sow",c,crop,planted.Count==2?1:0)
                if(!sow.Ok)sow=v.Order("sow",c,crop);  // ↳ Setzt sow auf v.Order("sow",c,crop), falls !sow.Ok
                Work(v,sow);  // ↳ Ruft Work auf
                planted.Add(v.F.Find(v.At(c)!.Id)!);  // ↳ Ergänzt v.F.Find(v.At(c)!.Id)! in planted
            }  // ↳ Ende von Zählschleife
            Check(planted.Count==3&&planted.All(t=>t.Crop!=""),$"Drei Beete auf Hof {seed}");  // ↳ Prüft planted.Count==3&&planted.All(t…
            var d=v.S.Dry??=new DryLedger();d.Rule=1;  // ↳ Initialisiert d mit v.S.Dry??=new DryLedger()
            for(int day=0;day<8;day++){  // ↳ Wiederholt den Schritt, solange day<8
                foreach(var t in v.F.Tiles.Where(t=>t.Crop!="")){  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>t.Crop!="")
                    var c=v.CausesOf(t.Id)!;  // ↳ Initialisiert c mit v.CausesOf(t.Id)!
                    Check(c.Grade==v.Game.Grade(t)&&c.GradeSum==c.Grade,$"Güte Beet {t.Id} Tag {v.F.Day}: {c.GradeSum} / {c.Grade} / {v.Game.Grade(t)}");  // ↳ Prüft c.Grade==v.Game.Grade(t)&&c…
                    Check(c.Units==v.Game.HarvestUnits(t)&&c.UnitSum==c.Units,$"Ernte Beet {t.Id} Tag {v.F.Day}: {c.UnitSum} / {c.Units} / {v.Game.HarvestUnits(t)}");  // ↳ Prüft c.Units==v.Game.HarvestUnits(t…
                    Check(c.Causes.All(x=>x.Grade!=0^x.Units!=0)&&c.Causes.All(x=>x.Advice!=""),"Jede Ursache mit genau einer Wirkung und Empfehlung");  // ↳ Prüft „Jede Ursache mit genau einer Wirkung und Empfehlung“
                    foreach(var x in c.Causes)labels.Add(x.Label);  // ↳ Verarbeitet jedes x aus c.Causes
                    samples++;if(c.Losing)losing++;  // ↳ Erhöht samples um eins
                }  // ↳ Ende von Schleife über v.F.Tiles.Where(t=>t.Crop!…
                var harvest=v.Overview().Single(l=>l.Key=="harvest");  // ↳ Initialisiert harvest mit den eindeutigen Treffer aus v.Overview()
                Check(OverviewTests.HarvestLine(v,harvest),$"Übersicht Tag {v.F.Day}: {harvest.Value} · {harvest.Cause} · {harvest.Target}");  // ↳ Prüft OverviewTests.HarvestLine(v…
                lines.Add((harvest.Target=="causes"?"Ursachen":"Ernte")+(harvest.Level>0?" mit Verlust":""));  // ↳ Ergänzt (harvest.Target=… in lines
                // Das erste Beet wird gegossen, die anderen bleiben trocken.
                var first=planted[0];  // ↳ Initialisiert first mit planted[0]
                if(first.Crop!=""&&!first.Ready&&!v.Game.Wet(first)){var w=v.Order("water",Valley.CentreOf(v.By(first.Id)!));if(w.Ok)Work(v,w);}  // ↳ Führt den Zweig aus, wenn first.Crop!=""&&!first.Ready&&!v.Game…
                var close=v.Finish();Check(close.Ok,close.Message);  // ↳ Initialisiert close mit v.Finish()
            }  // ↳ Ende von Zählschleife
            // Sechs Durstnächte in einer Trockenzeit: Der Trockenstress kostet Güte und Ernte und steht als Ursache da.
            if(seed==263){  // ↳ Führt den Zweig aus, wenn seed==263
                var parched=v.F.Tiles.FirstOrDefault(t=>t.Crop!=""&&v.History(t)!=null);  // ↳ Initialisiert parched mit den ersten Treffer oder den Standardwert aus v.F.Tiles
                if(parched==null)throw new Exception($"Ursachen · Kein Beet mit Pflanzenverlauf: {string.Join(", ",v.F.Tiles.Where(t=>t.Crop!="").Select(t=>t.Id+(t.Ready?" reif":"")))}");  // ↳ Lehnt die Eingabe mit Exception ab, falls parched==null
                var h=v.History(parched)!;h.Thirst=6;h.Rot=0;h.Frost=0;  // ↳ Initialisiert h mit v.History(parched)!
                var c=v.CausesOf(parched.Id)!;  // ↳ Initialisiert c mit v.CausesOf(parched.Id)!
                Check(c.Grade==v.Game.Grade(parched)&&c.GradeSum==c.Grade&&c.Units==v.Game.HarvestUnits(parched)&&c.UnitSum==c.Units&&  // ↳ Prüft c.Grade==v.Game.Grade(parched…
                    c.Causes.Any(x=>x.Label=="Trockenstress"),$"Trockenstress als Ursache: {string.Join(", ",c.Causes.Select(x=>x.Label))}");  // ↳ Ruft c.Causes.Any auf
                foreach(var x in c.Causes)labels.Add(x.Label);  // ↳ Verarbeitet jedes x aus c.Causes
            }  // ↳ Ende von Bedingung seed==263
            beds+=planted.Count;  // ↳ Ergänzt beds um planted.Count
            var list=v.CropCauses();  // ↳ Initialisiert list mit v.CropCauses()
            Check(list.Count==v.F.Tiles.Count(t=>t.Crop!="")&&list.Zip(list.Skip(1)).All(p=>p.First.BaseUnits-p.First.Units>=p.Second.BaseUnits-p.Second.Units),  // ↳ Prüft „Beete nach Verlust geordnet“
                "Beete nach Verlust geordnet");  // ↳ Übergibt "Beete nach Verlust geordnet"
        }  // ↳ Ende von Schleife über new uint[]{263,264,265}
        Check(losing>0&&labels.Contains("Trockenstress")&&labels.Count>=3,$"Zu wenig Ursachen erprobt: {string.Join(", ",labels)}");  // ↳ Prüft losing>0&&labels.Contains…
        Check(lines.Contains("Ursachen mit Verlust"),$"Übersicht ohne Verweis auf die Ursachen: {string.Join(", ",lines)}");  // ↳ Prüft lines.Contains("Ursachen mit…
        Console.WriteLine($"OK URSACHEN · {beds} Beete auf 3 Höfen · {samples} Proben über 8 Tage · Güte und erwartete Ernte gleich der Rechnung des Kerns · {losing} mit Verlust · Einflüsse: {string.Join(", ",labels)} · Übersicht nennt die erwarteten Stück und führt zu {string.Join(", ",lines)}");  // ↳ Gibt $"OK URSACHEN · {beds} Beete auf… aus
        QuestionTests.Run();  // ↳ Die Warum-Fragen zum Betrieb (BP-091.08) stehen auf derselben Seite Ursachen und laufen mit.
    }  // ↳ Ende von Run
}  // ↳ Ende von CauseTests
