using Tal;
using Bloom;

// Ursachen für Güte und Ertrag (BP-091.07, erste Stufe): Für jedes bepflanzte Beet ergeben die gezeigten Einflüsse
// zusammen genau die Güte und die erwartete Ernte, die der Kern rechnet. Kein Einfluss erscheint ohne Wirkung.
// Geprüft über mehrere Höfe und Tage, gegossen und ungegossen, mit Trockenperioden.
static class CauseTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Ursachen · "+detail);}
    static void Work(Valley v,Result r)
    {
        Check(r.Ok,r.Message);
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}
    }

    public static void Run()
    {
        int beds=0,samples=0,losing=0;
        var lines=new SortedSet<string>(StringComparer.Ordinal);
        var labels=new SortedSet<string>(StringComparer.Ordinal);
        foreach(uint seed in new uint[]{263,264,265}){
            var v=Valley.Create(seed);v.F.Money=400;
            Check(v.CausesOf(-1)==null,"Kein Beet ohne Ursachen");
            // Drei Beete aus dem Startsaatgut, eines davon dicht gesät.
            var planted=new List<Tile>();
            for(int z=0;z<=12&&planted.Count<3;z+=2)for(int x=-2;x<=12&&planted.Count<3;x+=2){
                var c=new Cell(x,z);var r=v.Order("hoe",c);
                if(!r.Ok)continue;
                Work(v,r);
                string crop=v.F.Seeds.Where(p=>p.Value>0).Select(p=>p.Key).OrderBy(k=>k,StringComparer.Ordinal).FirstOrDefault()??"";
                if(crop==""){Work(v,v.Buy("radish",2));crop="radish";}
                var sow=v.Order("sow",c,crop,planted.Count==2?1:0);
                if(!sow.Ok)sow=v.Order("sow",c,crop);
                Work(v,sow);
                planted.Add(v.F.Find(v.At(c)!.Id)!);
            }
            Check(planted.Count==3&&planted.All(t=>t.Crop!=""),$"Drei Beete auf Hof {seed}");
            var d=v.S.Dry??=new DryLedger();d.Rule=1;
            for(int day=0;day<8;day++){
                foreach(var t in v.F.Tiles.Where(t=>t.Crop!="")){
                    var c=v.CausesOf(t.Id)!;
                    Check(c.Grade==v.Game.Grade(t)&&c.GradeSum==c.Grade,$"Güte Beet {t.Id} Tag {v.F.Day}: {c.GradeSum} / {c.Grade} / {v.Game.Grade(t)}");
                    Check(c.Units==v.Game.HarvestUnits(t)&&c.UnitSum==c.Units,$"Ernte Beet {t.Id} Tag {v.F.Day}: {c.UnitSum} / {c.Units} / {v.Game.HarvestUnits(t)}");
                    Check(c.Causes.All(x=>x.Grade!=0^x.Units!=0)&&c.Causes.All(x=>x.Advice!=""),"Jede Ursache mit genau einer Wirkung und Empfehlung");
                    foreach(var x in c.Causes)labels.Add(x.Label);
                    samples++;if(c.Losing)losing++;
                }
                var harvest=v.Overview().Single(l=>l.Key=="harvest");
                Check(OverviewTests.HarvestLine(v,harvest),$"Übersicht Tag {v.F.Day}: {harvest.Value} · {harvest.Cause} · {harvest.Target}");
                lines.Add((harvest.Target=="causes"?"Ursachen":"Ernte")+(harvest.Level>0?" mit Verlust":""));
                // Das erste Beet wird gegossen, die anderen bleiben trocken.
                var first=planted[0];
                if(first.Crop!=""&&!first.Ready&&!v.Game.Wet(first)){var w=v.Order("water",Valley.CentreOf(v.By(first.Id)!));if(w.Ok)Work(v,w);}
                var close=v.Finish();Check(close.Ok,close.Message);
            }
            // Sechs Durstnächte in einer Trockenzeit: Der Trockenstress kostet Güte und Ernte und steht als Ursache da.
            if(seed==263){
                var parched=v.F.Tiles.FirstOrDefault(t=>t.Crop!=""&&v.History(t)!=null);
                if(parched==null)throw new Exception($"Ursachen · Kein Beet mit Pflanzenverlauf: {string.Join(", ",v.F.Tiles.Where(t=>t.Crop!="").Select(t=>t.Id+(t.Ready?" reif":"")))}");
                var h=v.History(parched)!;h.Thirst=6;h.Rot=0;h.Frost=0;
                var c=v.CausesOf(parched.Id)!;
                Check(c.Grade==v.Game.Grade(parched)&&c.GradeSum==c.Grade&&c.Units==v.Game.HarvestUnits(parched)&&c.UnitSum==c.Units&&
                    c.Causes.Any(x=>x.Label=="Trockenstress"),$"Trockenstress als Ursache: {string.Join(", ",c.Causes.Select(x=>x.Label))}");
                foreach(var x in c.Causes)labels.Add(x.Label);
            }
            beds+=planted.Count;
            var list=v.CropCauses();
            Check(list.Count==v.F.Tiles.Count(t=>t.Crop!="")&&list.Zip(list.Skip(1)).All(p=>p.First.BaseUnits-p.First.Units>=p.Second.BaseUnits-p.Second.Units),
                "Beete nach Verlust geordnet");
        }
        Check(losing>0&&labels.Contains("Trockenstress")&&labels.Count>=3,$"Zu wenig Ursachen erprobt: {string.Join(", ",labels)}");
        Check(lines.Contains("Ursachen mit Verlust"),$"Übersicht ohne Verweis auf die Ursachen: {string.Join(", ",lines)}");
        Console.WriteLine($"OK URSACHEN · {beds} Beete auf 3 Höfen · {samples} Proben über 8 Tage · Güte und erwartete Ernte gleich der Rechnung des Kerns · {losing} mit Verlust · Einflüsse: {string.Join(", ",labels)} · Übersicht nennt die erwarteten Stück und führt zu {string.Join(", ",lines)}");
    }
}
