using Bloom;  // ↳ Nutzt Spielregeln und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-040.04 und BP-040.05 · Fruchtfolge mit Kohlpause. Räumt ein Kreuzblütler mit langer Standzeit ein Beet, beginnt dort
// eine Kohlpause von einem Spieljahr. Kohl aus einer Aussaat in dieser Pause verliert eine Gütestufe. Der Saatplan warnt
// vorher, nennt die Resttage und ein freies Beet ohne Pause, die Ursachen-Seite nennt den Abzug danach. Ölrettich lässt
// die Pause mit seiner Räumung neu beginnen, Phacelia lässt sie weiterlaufen, Radieschen zählen nicht. Alles wird über die
// gewöhnlichen Befehle gespielt, nach jedem Abschnitt gespeichert und geladen, falsche Speicherstände werden abgelehnt.
public static class RotationTests  // ↳ Bündelt die Proben der Kohlpause.
{  // ↳ Beginn von RotationTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Kohlpause · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Tile Bed(Valley v,Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Das Beet an dieser Stelle, nach jedem Laden neu gesucht.
    // Legt so viele Beete an, wie verlangt, auf den ersten freien Stellen des Hofs.
    static List<Cell> Dig(Valley v,int count)  // ↳ Liefert die Stellen der neuen Beete.
    {  // ↳ Beginn von Dig
        var beds=new List<Cell>();  // ↳ Sammelt die Stellen.
        for(int z=0;z<=14&&beds.Count<count;z+=2)for(int x=-2;x<=14&&beds.Count<count;x+=2){  // ↳ Probiert die Stellen im Raster.
            var at=new Cell(x,z);var r=v.Order("hoe",at);  // ↳ Hacken an dieser Stelle.
            if(!r.Ok)continue;  // ↳ Belegte oder ungeeignete Stellen überspringen.
            Work(v,r);beds.Add(v.By(v.At(at)!.Id)!.At);  // ↳ Merkt die Stelle des fertigen Beets.
        }  // ↳ Ende von Zählschleife
        Check(beds.Count==count,$"{count} Beete angelegt");  // ↳ Genug Platz auf dem Hof.
        return beds;  // ↳ Liefert die Stellen.
    }  // ↳ Ende von Dig
    // Kauft fehlendes Saatgut über den Handel und sät mit normalem Abstand.
    static void Sow(Valley v,Cell at,string crop)  // ↳ Aussaat über den gewöhnlichen Befehl.
    {  // ↳ Beginn von Sow
        for(int i=0;;i++){  // ↳ Kauft Packungen nach, bis die Saat reicht.
            var r=v.Order("sow",at,crop);  // ↳ Versucht die Aussaat.
            if(r.Ok){Work(v,r);break;}  // ↳ Sät und wartet, bis die Saat liegt.
            Check(i<4,$"Aussaat {crop}: {r.Message}");  // ↳ Mehr als vier Packungen braucht kein Beet.
            Work(v,v.Buy(crop));  // ↳ Eine Packung aus dem Handel.
        }  // ↳ Ende von Zählschleife
        Check(Bed(v,at).Crop==crop,"Aussaat "+crop);  // ↳ Die Kultur steht auf dem Beet.
    }  // ↳ Ende von Sow
    // Gießt und jätet alle genannten Beete, bis jede Kultur erntereif ist. Ein Tag endet mit dem Tagesabschluss.
    static void Grow(Valley v,params Cell[] beds)  // ↳ Bringt die Beete gemeinsam zur Reife.
    {  // ↳ Beginn von Grow
        for(int day=0;beds.Any(at=>!Bed(v,at).Ready);day++){  // ↳ Bis alle reif sind.
            Check(day<40,"Reife auf Beet "+string.Join(", ",beds.Select(at=>Bed(v,at).Id)));  // ↳ Keine Kultur braucht länger.
            foreach(var at in beds){  // ↳ Jedes Beet am heutigen Morgen.
                var bed=Bed(v,at);  // ↳ Das Beet an dieser Stelle.
                if(bed.Ready)continue;  // ↳ Reife Beete warten auf die Ernte.
                if(bed.Weed)Work(v,v.Order("weed",at));  // ↳ Unkraut entfernen.
                if(v.S.Water.Need(Bed(v,at))>0)Work(v,v.Order("water",at));  // ↳ Gießen, wenn das Beet Wasser braucht.
            }  // ↳ Ende von Schleife über beds
            Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Schließt den Tag ab.
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Grow
    // Erntet, bis das Beet leer ist. Kulturen mit Nachtrieb brauchen mehrere Ernten.
    static void Clear(Valley v,params Cell[] beds)  // ↳ Räumt die Beete über die gewöhnliche Ernte.
    {  // ↳ Beginn von Clear
        for(int round=0;beds.Any(at=>Bed(v,at).Crop!="");round++){  // ↳ Bis alle Beete leer sind.
            Check(round<6,"Räumung");  // ↳ Höchstens wenige Nachtriebe.
            var growing=beds.Where(at=>Bed(v,at).Crop!="").ToArray();  // ↳ Beete mit Kultur.
            Grow(v,growing);  // ↳ Bis zur nächsten Reife.
            foreach(var at in growing)Work(v,v.Order("harvest",at));  // ↳ Alle am selben Tag ernten.
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Clear
    // Schließt Tage ab, ohne auf dem Hof zu arbeiten.
    static void Days(Valley v,int n){for(int i=0;i<n;i++)Check(v.Finish().Ok,"Tagesabschluss");}  // ↳ Lässt n Tage vergehen.
    static bool Refused(Valley v,Action<Valley> spoil)  // ↳ Ob ein verdorbener Speicherstand abgelehnt wird.
    {  // ↳ Beginn von Refused
        var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Verdirbt eine unabhängige Kopie.
        try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){return true;}  // ↳ Speichern oder Laden muss ablehnen.
        return false;  // ↳ Der Fehler wurde nicht erkannt.
    }  // ↳ Ende von Refused

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Katalog: Kohl ist die Gattung Brassica, Wirte sind lange stehende Kreuzblütler.
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=3000;v.SetDryRule(0);  // ↳ Kurze Jahreszeiten, genug Geld, keine Trockenperioden.
        var g=v.Game;  // ↳ Regeln des Kerns für diesen Hof.
        Check(g.Cabbage("romanesco")&&g.Cabbage("broccoli")&&g.Cabbage("kale")&&g.Cabbage("kohlrabi"),"Kohl der Gattung Brassica");  // ↳ Romanesco zählt als Kohl.
        Check(!g.Cabbage("oilradish")&&!g.Cabbage("radish")&&!g.Cabbage("phacelia")&&!g.Cabbage("lettuce"),"Kein Kohl");  // ↳ Rettich und Phacelia sind kein Kohl.
        Check(g.Clubroot("oilradish")&&g.Clubroot("romanesco")&&g.Clubroot("kohlrabi")&&!g.Clubroot("radish")&&!g.Clubroot("phacelia"),"Wirte der Kohlhernie");  // ↳ Radieschen stehen zu kurz.
        Check(Valley.Content.Goods["oilradish"].Family==Game.Crucifers&&Valley.Content.Goods["phacelia"].Family=="Raublattgewächse"&&  // ↳ Familien aus dem Katalog.
            Valley.Content.Goods["romanesco"].Latin.StartsWith("Brassica ",StringComparison.Ordinal),"Familien und Gattung");  // ↳ Romanesco gehört zur Gattung Brassica.
        int year=g.CabbageYear;  // ↳ Ein Spieljahr bei sieben Tagen je Jahreszeit.
        Check(year==28&&Game.PauseDays(1)=="1 Tag"&&Game.PauseDays(year)=="28 Tage","Ein Spieljahr Pause");  // ↳ Vier Jahreszeiten der gewählten Länge.

        // BP-040.04 · Romanesco, dann Brokkoli auf derselben Fläche. Der Plan warnt und nennt ein Beet ohne Pause.
        var beds=Dig(v,6);  // ↳ Sechs Beete für alle Fälle.
        Cell roman=beds[0],compare=beds[1];  // ↳ Belastetes Beet und Vergleichsbeet.
        string fresh=g.Advice(Bed(v,roman),"romanesco",0);  // ↳ Hinweis vor der ersten Aussaat.
        Check(!fresh.Contains("Kohlpause"),"Unbelastetes Beet ohne Warnung · "+fresh);  // ↳ Ohne früheren Wirt keine Pause.
        Sow(v,roman,"romanesco");  // ↳ Romanesco auf das erste Beet.
        string planned=g.Advice(Bed(v,roman),"broccoli",0);  // ↳ Brokkoli als Folgekultur, solange Romanesco steht.
        Check(planned.StartsWith("Kohlpause ein Jahr ab Räumung  ·  Beet ",StringComparison.Ordinal),"Folgekultur während Romanesco steht · "+planned);  // ↳ Die Pause beginnt erst mit der Räumung.
        Clear(v,roman);  // ↳ Ernte räumt das Beet.
        var a=Bed(v,roman);int cleared=v.F.Day;  // ↳ Belastetes Beet am Erntetag.
        Check(a.Crop==""&&a.Last=="romanesco"&&a.CruciferDay==cleared&&g.PauseLeft(a)==year,"Ernte beginnt die Pause");  // ↳ Räumungstag gespeichert.
        v=Reload(v);g=v.Game;a=Bed(v,roman);  // ↳ Speicherstand nach der Räumung.
        var free=g.PauseFree(a);  // ↳ Freies Beet ohne Pause.
        Check(free!=null&&free!=a&&free.Crop==""&&g.PauseLeft(free)==0,"Beet ohne Pause gefunden");  // ↳ Es gibt ein Ausweichbeet.
        string warning=g.Advice(a,"broccoli",0);  // ↳ Saatplan für Brokkoli auf dem belasteten Beet.
        Check(warning.StartsWith($"Kohlpause noch 28 Tage  ·  Beet {free!.Id} ohne Pause  ·  ",StringComparison.Ordinal)&&!warning.Contains("Familienwechsel"),  // ↳ Resttage und Tauschbeet vorn.
            "Plan warnt beim Wechsel von Romanesco zu Brokkoli · "+warning);  // ↳ Meldet den Text bei Abweichung.
        var b=Bed(v,compare);  // ↳ Vergleichsbeet ohne Vorgeschichte.
        Check(g.PauseLeft(b)==0&&!g.Advice(b,"broccoli",0).Contains("Kohlpause")&&!g.Advice(free,"broccoli",0).Contains("Kohlpause"),"Vergleichsbeet ohne Warnung");  // ↳ Unbelastete Beete bleiben frei.
        string other=g.Advice(a,"lettuce",0);  // ↳ Eine andere Familie auf dem belasteten Beet.
        Check(other.StartsWith("Kohlpause läuft weiter, noch 28 Tage  ·  Familienwechsel  ·  ",StringComparison.Ordinal),"Andere Familie hält die Pause · "+other);  // ↳ Hinweis und Fruchtwechsel.
        Sow(v,roman,"broccoli");Sow(v,compare,"broccoli");  // ↳ Brokkoli auf beide Beete am selben Tag.
        a=Bed(v,roman);b=Bed(v,compare);  // ↳ Beete nach der Aussaat.
        int left=year-(v.F.Day-cleared);  // ↳ Offene Tage am Tag der Aussaat.
        Check(a.CabbagePause==left&&left>0&&b.CabbagePause==0&&g.CabbagePenalty(a)==1&&g.CabbagePenalty(b)==0,"Pause bei der Saat festgehalten");  // ↳ Nur das belastete Beet trägt den Abzug.
        int with=g.Grade(a);a.CabbagePause=0;int without=g.Grade(a);a.CabbagePause=left;  // ↳ Dieselbe Güte ohne Pause zum Vergleich.
        Check(with==Math.Max(0,without-1)&&g.Grade(b)>=with,$"Eine Stufe weniger · {with} statt {without}");  // ↳ Der Abzug kostet genau eine Stufe.
        var causes=v.CausesOf(a.Id)!;var cause=causes.Causes.SingleOrDefault(x=>x.Label=="Kohlpause");  // ↳ Ursachen-Seite des belasteten Beets.
        Check(cause!=null&&cause.Grade==-1&&cause.Advice==$"Gesät {Game.PauseDays(left)} zu früh. Kohl erst ein Jahr nach Kreuzblütlern säen."&&  // ↳ Abzug mit Resttagen und Rat.
            causes.GradeSum==causes.Grade&&causes.Grade==g.Grade(a),"Ursachen-Seite nennt die Kohlpause");  // ↳ Die Summe bleibt die Güte des Kerns.
        Check(v.CausesOf(b.Id)!.Causes.All(x=>x.Label!="Kohlpause"),"Vergleichsbeet ohne Ursache Kohlpause");  // ↳ Kein Eintrag ohne Wirkung.
        v=Reload(v);g=v.Game;a=Bed(v,roman);  // ↳ Speicherstand mit gesätem Kohl in der Pause.
        Check(a.CabbagePause==left&&g.CabbagePenalty(a)==1,"Pause nach dem Laden");  // ↳ Die gespeicherte Pause bleibt.
        Clear(v,roman);a=Bed(v,roman);  // ↳ Brokkoli mit Haupt- und Seitentrieben ernten.
        Check(a.CruciferDay==v.F.Day&&a.CabbagePause==0&&g.PauseLeft(a)==year,"Brokkoli beginnt die nächste Pause");  // ↳ Kohl ist selbst ein Wirt.

        // BP-040.05 · Ölrettich oder Phacelia zwischen zwei Kohlkulturen.
        Cell oil=beds[2],bee=beds[3];  // ↳ Je ein Beet für beide Zwischenfrüchte.
        Sow(v,oil,"kohlrabi");Sow(v,bee,"kohlrabi");Clear(v,oil,bee);int kohl=v.F.Day;  // ↳ Kohlrabi auf beiden Beeten, am selben Tag geerntet.
        Check(Bed(v,oil).CruciferDay==kohl&&Bed(v,bee).CruciferDay==kohl,"Kohlrabi beginnt die Pause");  // ↳ Gleicher Ausgangspunkt.
        string radishAdvice=g.Advice(Bed(v,oil),"oilradish",0),beeAdvice=g.Advice(Bed(v,bee),"phacelia",0);  // ↳ Hinweise beim Einfügen der Zwischenfrucht.
        Check(radishAdvice.StartsWith("Kreuzblütler: Kohlpause beginnt nach Räumung neu  ·  ",StringComparison.Ordinal),"Ölrettich unterbricht die Pause · "+radishAdvice);  // ↳ Ölrettich ist selbst Wirt.
        Check(beeAdvice.StartsWith("Kohlpause läuft weiter, noch 28 Tage  ·  Familienwechsel  ·  ",StringComparison.Ordinal),"Phacelia setzt die Pause fort · "+beeAdvice);  // ↳ Phacelia ist kein Kreuzblütler.
        Sow(v,oil,"oilradish");Sow(v,bee,"phacelia");  // ↳ Zwischenfrüchte am selben Tag.
        Check(Bed(v,oil).CabbagePause==0&&Bed(v,bee).CabbagePause==0,"Zwischenfrüchte tragen keinen Abzug");  // ↳ Nur Kohl verliert eine Stufe.
        v=Reload(v);g=v.Game;  // ↳ Speicherstand mit beiden Zwischenfrüchten.
        Clear(v,oil,bee);int catchDay=v.F.Day;  // ↳ Beide Zwischenfrüchte räumen am selben Tag.
        var o=Bed(v,oil);var p=Bed(v,bee);  // ↳ Beete nach der Zwischenfrucht.
        Check(catchDay>kohl&&o.CruciferDay==catchDay&&p.CruciferDay==kohl,"Ölrettich verschiebt den Beginn, Phacelia nicht");  // ↳ Nur der Wirt setzt den Räumungstag neu.
        Check(g.PauseLeft(o)==year&&g.PauseLeft(p)==year-(catchDay-kohl)&&g.PauseLeft(o)-g.PauseLeft(p)==catchDay-kohl,"Pause nach Ölrettich länger");  // ↳ Unterschied genau die Standzeit.
        Check(g.Advice(o,"kale",0).StartsWith("Kohlpause noch 28 Tage",StringComparison.Ordinal)&&  // ↳ Nach Ölrettich die volle Pause.
            g.Advice(p,"kale",0).StartsWith($"Kohlpause noch {Game.PauseDays(g.PauseLeft(p))}",StringComparison.Ordinal),"Grünkohl nach den Zwischenfrüchten");  // ↳ Nach Phacelia die Restpause.
        // Entfernen räumt wie eine Ernte: Ölrettich auf einem freien Beet beginnt die Pause sofort.
        Cell pulled=beds[4];  // ↳ Unbelastetes Beet für das Entfernen.
        Check(g.Advice(Bed(v,pulled),"oilradish",0).StartsWith("Kreuzblütler: danach ein Jahr Kohlpause  ·  ",StringComparison.Ordinal),"Ölrettich auf freiem Beet");  // ↳ Hinweis vor der Saat.
        Sow(v,pulled,"oilradish");Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Ein Tag Wachstum.
        Work(v,v.Order("uproot",pulled));var u=Bed(v,pulled);  // ↳ Kultur entfernen.
        Check(u.Crop==""&&u.CruciferDay==v.F.Day&&g.PauseLeft(u)==year,"Entfernen beginnt die Pause");  // ↳ Gleicher Weg wie die Ernte.

        // Radieschen stehen nur zwei Tage und hinterlassen keine Pause.
        Cell quick=beds[5];  // ↳ Unbelastetes Beet für Radieschen.
        Sow(v,quick,"radish");Clear(v,quick);var r=Bed(v,quick);  // ↳ Radieschen ernten.
        Check(r.Last=="radish"&&r.CruciferDay==0&&g.PauseLeft(r)==0&&!g.Advice(r,"kale",0).Contains("Kohlpause"),"Radieschen ohne Pause");  // ↳ Bestand des Einstiegs bleibt.
        v=Reload(v);g=v.Game;  // ↳ Speicherstand nach allen Zwischenfrüchten.

        // Ende der Pause: Am letzten Tag fehlt noch ein Tag, danach ist das Beet frei.
        p=Bed(v,bee);int rest=g.PauseLeft(p);  // ↳ Restpause nach Phacelia.
        Days(v,rest-1);p=Bed(v,bee);  // ↳ Bis zum letzten Pausentag.
        Check(g.PauseLeft(p)==1&&g.Advice(p,"kale",0).StartsWith("Kohlpause noch 1 Tag",StringComparison.Ordinal),"Letzter Tag der Pause");  // ↳ Einzahl im Hinweis.
        Days(v,1);p=Bed(v,bee);  // ↳ Ein Spieljahr nach der Räumung.
        Check(g.PauseLeft(p)==0&&!g.Advice(p,"kale",0).Contains("Kohlpause"),"Pause endet nach einem Spieljahr");  // ↳ Kein Hinweis mehr.
        Sow(v,bee,"kale");p=Bed(v,bee);  // ↳ Grünkohl nach der Pause.
        Check(p.CabbagePause==0&&g.CabbagePenalty(p)==0,"Kohl nach der Pause ohne Abzug");  // ↳ Volle Güte.
        v=Reload(v);  // ↳ Speicherstand nach dem Ende der Pause.

        // Gegenprobe: Falsche Kohlpausen werden beim Speichern und Laden abgelehnt.
        int spoiled=0;  // ↳ Zählt die abgelehnten Stände.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Räumung in der Zukunft",x=>x.F.Find(x.At(oil)!.Id)!.CruciferDay=x.F.Day+1),  // ↳ Zeitfolge verletzt.
            ("negativer Räumungstag",x=>x.F.Find(x.At(oil)!.Id)!.CruciferDay=-1),  // ↳ Wertebereich verletzt.
            ("Pause länger als ein Jahr",x=>x.F.Find(x.At(bee)!.Id)!.CabbagePause=Game.LongestYear+1),  // ↳ Obergrenze verletzt.
            ("Pause ohne Kohl",x=>x.F.Find(x.At(quick)!.Id)!.CabbagePause=3),  // ↳ Freies Beet mit Pause.
            ("Pause an einer Zwischenfrucht",x=>{var t=x.F.Find(x.At(pulled)!.Id)!;t.Crop="phacelia";t.CabbagePause=3;})}){  // ↳ Phacelia trägt keine Pause.
            Check(Refused(v,spoil),"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Check(FarmFixtures.Reload(Valley.Create(9)).F.Tiles.All(t=>t.CruciferDay==0&&t.CabbagePause==0),"Hof ohne Kohlpause lädt ohne neue Felder");  // ↳ Ältere Höfe bleiben unverändert.
        Console.WriteLine($"OK KOHLPAUSE · Romanesco, Brokkoli, Grünkohl und Kohlrabi als Kohl, Ölrettich als Wirt, Radieschen und Phacelia ohne Pause · "+  // ↳ Meldet das Ergebnis.
            $"Romanesco dann Brokkoli: Plan nennt {Game.PauseDays(year)} Pause und ein Beet ohne Pause, Vergleichsbeet ohne Warnung, "+  // ↳ BP-040.04, Hinweis vor der Saat.
            $"Güte {Valley.Content.Quality[with]} statt {Valley.Content.Quality[without]}, Ursache Kohlpause · "+  // ↳ BP-040.04, Abzug und Ursachen-Seite.
            $"Ölrettich verschiebt den Beginn um {catchDay-kohl} Tage, Phacelia lässt die Pause laufen, Entfernen räumt wie Ernte · "+  // ↳ BP-040.05.
            $"Pausenende nach einem Spieljahr, fünfmal Laden, {spoiled} falsche Speicherstände abgelehnt");  // ↳ Speicherstand und Gegenproben.
        Rework();  // ↳ Danach Teilen und Zusammenlegen eines Beets mit Kohlpause (BP-040.06).
        ZoneSow();  // ↳ Danach die Saat über eine Zone mit einem Beet in der Kohlpause.
        SeedPlan();  // ↳ Danach der gemerkte Saatplan mit Kohl auf einem Beet in der Kohlpause.
    }  // ↳ Ende von Run
    // BP-040.04, 040.06 · Teilen und Zusammenlegen. Romanesco wächst nur auf einer abgeteilten Fläche. Nach dem
    // Zusammenlegen steht diese Fläche im ganzen Beet, darum gilt ihre Pause für das ganze Beet. Teilen gibt sie an beide Teile weiter.
    static void Rework()  // ↳ Prüft die Kohlpause beim Umbau eines Beets.
    {  // ↳ Beginn von Rework
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=3000;v.SetDryRule(0);var g=v.Game;  // ↳ Kurze Jahreszeiten, genug Geld, keine Trockenperioden.
        var plot=Dig(v,1)[0];int main=Bed(v,plot).Id;var before=v.F.Tiles.Select(t=>t.Id).ToHashSet();  // ↳ Ein Beet, das gleich geteilt wird.
        Check(v.SplitBed(main,false,1).Ok,"Beet geteilt");  // ↳ Zwei Teilflächen, die zweite mit neuer Kennung.
        var part=v.By(v.F.Tiles.Single(t=>!before.Contains(t.Id)).Id)!.At;  // ↳ Stelle der abgeteilten Fläche.
        Sow(v,part,"romanesco");Clear(v,part);int cleared=v.F.Day;  // ↳ Romanesco nur auf der abgeteilten Fläche, bis zur Räumung.
        Check(Bed(v,part).CruciferDay==cleared&&v.F.Find(main)!.CruciferDay==0,"Pause nur auf der Teilfläche");  // ↳ Auf dem Hauptteil stand kein Kohl.
        Days(v,2);  // ↳ Zwei Tage bis zum Umbau.
        var joined=v.JoinBed(main);var whole=v.F.Find(main)!;int left=g.PauseLeft(whole);  // ↳ Zusammenlegen unter der ursprünglichen Nummer.
        Check(joined.Ok&&v.F.Find(Bed(v,part).Id)==whole&&whole.CruciferDay==cleared&&left==g.CabbageYear-2&&  // ↳ Der späteste Räumungstag gilt für das ganze Beet.
            joined.Message.EndsWith($"Kohlpause noch {Game.PauseDays(left)}.",StringComparison.Ordinal),"Zusammenlegen behält die Kohlpause · "+joined.Message);  // ↳ Die Meldung nennt die Resttage.
        string advice=g.Advice(whole,"broccoli",0);  // ↳ Hinweis vor einer Kohlsaat auf dem ganzen Beet.
        Check(advice.StartsWith($"Kohlpause noch {Game.PauseDays(left)}",StringComparison.Ordinal),"Hinweis nach dem Zusammenlegen · "+advice);  // ↳ Dieselbe Warnung wie auf jedem Beet mit Pause.
        v=Reload(v);g=v.Game;var halves=v.F.Tiles.Select(t=>t.Id).ToHashSet();  // ↳ Speicherstand nach dem Zusammenlegen.
        Check(v.SplitBed(main,true,1).Ok&&v.F.Tiles.Count==halves.Count+1&&v.F.Tiles.Where(t=>t.Id==main||!halves.Contains(t.Id)).All(t=>t.CruciferDay==cleared&&g.PauseLeft(t)==left),  // ↳ Beide neuen Teile tragen die Pause.
            "Teilen gibt die Pause an beide Teile weiter");  // ↳ Quer zur ersten Teilung.
        v=Reload(v);  // ↳ Speicherstand nach dem zweiten Teilen.
        Console.WriteLine($"OK KOHLPAUSE BEIM BEETUMBAU · Romanesco auf einer abgeteilten Fläche, nach dem Zusammenlegen gilt die Pause im ganzen Beet, Meldung „Kohlpause noch {Game.PauseDays(left)}“ · "+  // ↳ Meldet das Ergebnis.
            "erneutes Teilen gibt sie an beide Teile weiter · Laden");  // ↳ Speicherstände nach beiden Schritten.
    }  // ↳ Ende von Rework
    // BP-040.04 · Zonenwerkzeug. Brokkoli über eine Zone auf ein Beet mit Kohlpause und ein Beet ohne Pause säen. Die Meldung
    // nennt nur das Beet mit Pause. Gesät wird wie über das Beetfenster, der Abzug trifft nur dieses Beet.
    static void ZoneSow()  // ↳ Prüft die Warnung beim Säen über eine Zone.
    {  // ↳ Beginn von ZoneSow
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=3000;v.SetDryRule(0);var g=v.Game;  // ↳ Kurze Jahreszeiten, genug Geld, keine Trockenperioden.
        var beds=Dig(v,2);Cell hit=beds[0],calm=beds[1];  // ↳ Ein Beet bekommt eine Kohlpause, das andere nicht.
        Sow(v,hit,"romanesco");Clear(v,hit);int a=Bed(v,hit).Id,b=Bed(v,calm).Id;  // ↳ Romanesco räumt das erste Beet.
        Check(g.PauseLeft(Bed(v,hit))==g.CabbageYear&&g.PauseLeft(Bed(v,calm))==0,"Pause nur auf dem ersten Beet");  // ↳ Ausgangslage der Zone.
        Check(v.Group([a,b],0,"broccoli").Ok,"Zone mit Brokkoli");int zone=v.S.Zones[^1].Id;  // ↳ Beide Beete in einer gespeicherten Zone.
        for(int i=0;i<8;i++)Work(v,v.Buy("broccoli"));  // ↳ Genug Saat für beide Beete.
        var warned=v.PausedBeds([a,b],"broccoli");  // ↳ Dieselbe Prüfung wie im Zonenfenster vor dem Auftrag.
        Check(warned.SequenceEqual([a])&&Valley.PauseWarning(warned)==$"Kohlpause auf Beet {a}, dort eine Gütestufe weniger"&&  // ↳ Nur das Beet mit Pause wird vorab genannt.
            v.PausedBeds([a,b],"lettuce").Count==0&&Valley.PauseWarning(v.PausedBeds([b],"broccoli"))=="","Warnung vor dem Auftrag · "+Valley.PauseWarning(warned));  // ↳ Salat und ein Beet ohne Pause bleiben ohne Warnung.
        var order=v.GroupOrder(zone,"sow");  // ↳ Säen über das Zonenwerkzeug.
        Check(order.Ok&&order.Message.EndsWith($"Kohlpause auf Beet {a}, dort eine Gütestufe weniger",StringComparison.Ordinal)&&!order.Message.Contains($"Beet {b}",StringComparison.Ordinal),  // ↳ Nur das Beet mit Pause wird genannt.
            "Warnung beim Säen über die Zone · "+order.Message);  // ↳ Zeigt die tatsächliche Meldung.
        Work(v,order);  // ↳ Beide Saaten ausführen.
        Check(Bed(v,hit) is {Crop:"broccoli",CabbagePause:>0}&&Bed(v,calm) is {Crop:"broccoli",CabbagePause:0},"Abzug nur auf dem Beet mit Pause");  // ↳ Dieselbe Folge wie über das Beetfenster.
        Check(v.PausedBeds([a,b],"broccoli").Count==0,"Keine Warnung auf besäten Beeten");  // ↳ Besäte Beete fallen aus der Vorabwarnung.
        v=Reload(v);  // ↳ Speicherstand nach der Saat.
        Console.WriteLine($"OK KOHLPAUSE IN DER ZONE · Brokkoli über eine Zone auf zwei Beete gesät, Warnung vor dem Auftrag und Meldung nennen „Kohlpause auf Beet {a}, dort eine Gütestufe weniger“, "+  // ↳ Meldet das Ergebnis.
            "Salat und belegte Beete ohne Warnung · Abzug nur auf diesem Beet · Laden");  // ↳ Speicherstand nach der Saat.
    }  // ↳ Ende von ZoneSow
    // BP-040.04 · Gemerkter Saatplan. Brokkoli auf dem Beet in der Pause nennt Restdauer, Folge und Ausweichbeet, bevor die
    // Aussaat freigegeben wird. Radieschen, Salat und das Beet ohne Pause bleiben ohne Warnung, ein inzwischen belegter Bereich ebenso.
    static void SeedPlan()  // ↳ Prüft die Warnung im gemerkten Saatplan.
    {  // ↳ Beginn von SeedPlan
        var v=Valley.Create(263);v.F.Options.Length=7;v.F.Money=3000;v.SetDryRule(0);var g=v.Game;  // ↳ Kurze Jahreszeiten, genug Geld, keine Trockenperioden.
        var beds=Dig(v,2);Cell hit=beds[0],calm=beds[1];  // ↳ Ein Beet bekommt eine Kohlpause, das andere nicht.
        Sow(v,hit,"romanesco");Clear(v,hit);int a=Bed(v,hit).Id,b=Bed(v,calm).Id;  // ↳ Romanesco räumt das erste Beet.
        string expect=$"Kohlpause noch {Game.PauseDays(g.CabbageYear)}, Brokkoli verliert eine Gütestufe  ·  Beet {b} ohne Pause";  // ↳ Restdauer, Folge und Ausweichbeet.
        Check(v.RememberSowing(a,"broccoli",0).Ok&&v.SowingPause(v.Diary.Sowing!)==expect,"Warnung im Saatplan · "+v.SowingPause(v.Diary.Sowing!));  // ↳ Kohl auf dem Beet in der Pause.
        foreach(var (site,crop) in new[]{(a,"radish"),(a,"lettuce"),(b,"broccoli")})  // ↳ Kein Kohl oder keine Pause.
            Check(v.RememberSowing(site,crop,0).Ok&&v.SowingPause(v.Diary.Sowing!)=="",$"Ohne Warnung · Beet {site} · {crop}");  // ↳ Dieselbe Regel wie im Beetfenster.
        Check(v.RememberSowing(a,"broccoli",0).Ok,"Saatplan erneut");  // ↳ Brokkoli wieder auf dem Beet in der Pause.
        v=Reload(v);var plan=v.Diary.Sowing!;  // ↳ Der Merkzettel überdauert das Laden.
        Check(v.SowingPause(plan)==expect,"Warnung nach dem Laden · "+v.SowingPause(plan));  // ↳ Die Pause bleibt im Boden und im Saatplan.
        Sow(v,hit,"lettuce");  // ↳ Ein anderer Auftrag belegt den gemerkten Bereich.
        Check(v.SowingPause(plan)=="","Belegter Bereich ohne Warnung");  // ↳ Nach einer Belegung ist eine neue Auswahl nötig.
        Console.WriteLine($"OK KOHLPAUSE IM SAATPLAN · Brokkoli auf Beet {a} nennt vor der Freigabe „{expect}“ · "+  // ↳ Meldet das Ergebnis.
            $"Radieschen, Salat und Beet {b} ohne Warnung · Laden · belegter Bereich ohne Warnung");  // ↳ Gegenfälle und Speicherstand.
    }  // ↳ Ende von SeedPlan
}  // ↳ Ende von RotationTests
