using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Winterruhe und Austrieb der Obstbäume (BP-103.04). Kältestunden und Gradstunden werden jede Nacht unabhängig aus
// dem Tagesklima am Baum nachgerechnet. Zwei Winter mit verschiedenem Himmel werden für dieselbe Baumart am gleichen
// Kalendertag verglichen: Kältesumme, Ende der Ruhe und sichtbarer Austrieb je Art.
public static class TreeRestTests  // ↳ Kernprobe zu Valley.RestNight, Leafout und RestNote.
{  // ↳ Beginn von TreeRestTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Winterruhe · "+detail);}  // ↳ Bricht mit der Stelle der Abweichung ab.
    static void Work(Valley v,Result r)  // ↳ Führt einen Auftrag bis zum Ende aus.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Figur arbeiten.
    }  // ↳ Ende von Work
    // Eigene Rechnung des Tagesgangs: Dreieck von der Nacht zur Tageswärme, Anteil im Band und Grad über der Basis.
    static double Band(double low,double high,double lo,double hi)=>high<=low?(low>=lo&&low<hi?1:0):  // ↳ Gleichbleibender Tag ganz im Band oder daneben.
        Math.Clamp((Math.Min(high,hi)-Math.Max(low,lo))/(high-low),0,1);  // ↳ Überlappung, bezogen auf die Spanne des Tages.
    static double Warmth(double low,double high,double b)=>high<=b?0:low>=b?(low+high)/2-b:(high-b)*(high-b)/(2*(high-low));  // ↳ Mittlere Grad über der Basis.
    // Abtasten des Dreiecks in 4000 Schritten als zweite, formelfreie Rechnung.
    static double Sampled(double low,double high,Func<double,double> f)  // ↳ Mittel einer Größe über den Tagesgang.
    {  // ↳ Beginn von Sampled
        const int n=4000;double sum=0;  // ↳ Feine Schritte genügen für drei Nachkommastellen.
        for(int i=0;i<n;i++)sum+=f(low+(high-low)*(i+.5)/n);  // ↳ Mittelpunkte gleich langer Zeitabschnitte.
        return sum/n;  // ↳ Anteil oder Mittel über den Tag.
    }  // ↳ Ende von Sampled
    static int Hours(Valley v,double share)=>(int)Math.Round(24*365.25/(4*v.F.Options.Length)*share);  // ↳ Stunden eines Spieltags.
    // Nacht am Baum wie im Frostmodell: Nacht am Hof, um ein Drittel des Unterschieds im Tagesklima verschoben.
    static int Night(Valley v,Site site)  // ↳ Tiefste Temperatur der kommenden Nacht am Baum.
    {  // ↳ Beginn von Night
        float home=v.ClimateAt(v.Home).Temperature,here=v.ClimateAt(site).Temperature;  // ↳ Tageswärme am Hof und am Baum.
        int night=(int)Math.Floor(home-(v.F.Weather=="sun"?9f:v.F.Weather=="cloud"?5f:3f));  // ↳ Klarer Himmel strahlt am meisten ab.
        return night+Math.Clamp((int)((here-home)/3f),-2,1);  // ↳ Höchstens zwei Grad kälter und eines wärmer.
    }  // ↳ Ende von Night
    sealed class Expect{public int Since,Ended,Bud,Chill,Heat;}  // ↳ Nachgerechneter Stand eines Baums.
    // Ein Tageswechsel mit unabhängiger Nachrechnung beider Bäume vor dem Abschluss.
    static void Day(Valley v,string sky,Dictionary<int,Expect?> expect,Dictionary<string,Expect?>? wild=null)  // ↳ Setzt das Wetter für morgen und schließt den Tag.
    {  // ↳ Beginn von Day
        int length=v.F.Options.Length;  // ↳ Tage je Jahreszeit.
        bool spring=v.F.Season==0||v.F.Season==3&&v.F.Date==length,latest=v.F.Season==0&&v.F.Date==length;  // ↳ Morgen im Frühling, Morgen im Sommer.
        foreach(var kind in wild?.Keys.ToList()??[]){  // ↳ Jede Waldbaumart im Klima am Hof.
            var need=Valley.WildNeeds[kind];var e=wild![kind];  // ↳ Bedarf und Stand der Art.
            if(v.F.Season==2&&(e==null||e.Bud>0))wild[kind]=e=new(){Since=v.F.Day};  // ↳ Neue Ruhe ab dem Herbst.
            if(e==null||e.Bud>0)continue;  // ↳ Ohne Ruhe oder schon ausgetrieben.
            float high=v.ClimateAt(v.Home).Temperature;int low=Night(v,v.Home);  // ↳ Tagesgang am Haus.
            e.Chill+=Hours(v,Band(low,high,0,7.2));  // ↳ Kältestunden zählen bis zum Austrieb.
            if(e.Ended>0)e.Heat+=Hours(v,Warmth(low,high,4.5));  // ↳ Wärme erst nach dem Ende der Ruhe.
            else if(e.Chill>=need.Chill)e.Ended=v.F.Day+1;  // ↳ Ruhe endet zum nächsten Morgen.
            if(latest&&e.Ended==0)e.Ended=v.F.Day+1;  // ↳ Spätestens mit dem Frühling.
            if(e.Ended>0&&(spring&&e.Heat>=need.Heat||latest))e.Bud=v.F.Day+1;  // ↳ Sichtbarer Austrieb zum nächsten Morgen.
        }  // ↳ Ende von Schleife über Waldbaumarten
        foreach(var id in expect.Keys.ToList()){  // ↳ Jeder beobachtete Baum.
            var t=v.Fruit(id)!;t.Moisture=4;var site=v.By(id)!;var need=v.NeedOf(t);var e=expect[id];  // ↳ Baum, Ort und Bedarf.
            if(v.F.Season==2&&(e==null||e.Bud>0))expect[id]=e=new(){Since=v.F.Day};  // ↳ Neue Ruhe ab dem Herbst.
            if(e==null||e.Bud>0)continue;  // ↳ Ohne Ruhe oder schon ausgetrieben.
            float high=v.ClimateAt(site).Temperature;int low=Night(v,site);  // ↳ Tagesgang am Baum.
            e.Chill+=Hours(v,Band(low,high,0,7.2));  // ↳ Kältestunden zählen bis zum Austrieb.
            if(e.Ended>0)e.Heat+=Hours(v,Warmth(low,high,4.5));  // ↳ Wärme erst nach dem Ende der Ruhe.
            else if(e.Chill>=need.Chill)e.Ended=v.F.Day+1;  // ↳ Ruhe endet zum nächsten Morgen.
            if(latest&&e.Ended==0)e.Ended=v.F.Day+1;  // ↳ Spätestens mit dem Frühling.
            if(e.Ended>0&&(spring&&e.Heat>=need.Heat||latest))e.Bud=v.F.Day+1;  // ↳ Sichtbarer Austrieb zum nächsten Morgen.
        }  // ↳ Ende von Schleife über expect.Keys.ToList()
        v.F.Forecast=sky;  // ↳ Wetter des nächsten Tags.
        Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Schließt den Tag.
        foreach(var (kind,e) in wild??[]){  // ↳ Vergleicht Kern und Nachrechnung je Waldbaumart.
            var r=v.S.WildRest?.GetValueOrDefault(kind);  // ↳ Stand im Kern.
            Check(e==null?r==null:r!=null&&r.Since==e.Since&&r.Chill==e.Chill&&r.Heat==e.Heat&&r.Ended==e.Ended&&r.Bud==e.Bud,  // ↳ Jede Nacht exakt gleich.
                $"Tag {v.F.Day} · {Valley.WildNames[kind]} · Kern {r?.Chill}/{r?.Heat}/{r?.Ended}/{r?.Bud} · Probe {e?.Chill}/{e?.Heat}/{e?.Ended}/{e?.Bud}");  // ↳ Nennt beide Stände.
        }  // ↳ Ende von Schleife über Waldbaumarten
        foreach(var (id,e) in expect){  // ↳ Vergleicht Kern und Nachrechnung.
            var r=v.Fruit(id)!.Rest;  // ↳ Stand im Kern.
            Check(e==null?r==null:r!=null&&r.Since==e.Since&&r.Chill==e.Chill&&r.Heat==e.Heat&&r.Ended==e.Ended&&r.Bud==e.Bud,  // ↳ Jede Nacht exakt gleich.
                $"Tag {v.F.Day} · Baum {id} · Kern {r?.Chill}/{r?.Heat}/{r?.Ended}/{r?.Bud} · Probe {e?.Chill}/{e?.Heat}/{e?.Ended}/{e?.Bud}");  // ↳ Nennt beide Stände.
        }  // ↳ Ende von Schleife über expect
    }  // ↳ Ende von Day

    public static void Run()  // ↳ Alle Teile der Probe nacheinander.
    {  // ↳ Beginn von Run
        Needs();  // ↳ Bedarf je Baumart.
        Shape();  // ↳ Dreiecksverfahren gegen Abtasten.
        Winters();  // ↳ Zwei Winter am gleichen Kalendertag.
        Store();  // ↳ Speichern, Laden, alte Stände und Prüfregel.
    }  // ↳ Ende von Run

    // Jede Baumfrucht hat einen Bedarf. Kälte nach UC ANR Home Orchard (untere Grenze), Wärme in Austriebsfolge.
    static void Needs()  // ↳ Prüft die Tabelle RestNeeds.
    {  // ↳ Beginn von Needs
        Check(Valley.TreeFruits.All(f=>Valley.RestNeeds.ContainsKey(f.Key))&&Valley.RestNeeds.Count==Valley.TreeFruits.Length,"Bedarf je Baumfrucht");  // ↳ Keine Frucht ohne Bedarf, kein Bedarf ohne Frucht.
        var chill=new Dictionary<string,int>{["apple"]=1200,["quince"]=300,["plum"]=800,["apricot"]=700,["peach"]=650,["pomegranate"]=200,["cherry"]=1100,["pear"]=1200};  // ↳ Untere Grenzen der Quelle.
        Check(chill.All(c=>Valley.RestNeeds[c.Key].Chill==c.Value),"Kältebedarf nach Quelle");  // ↳ Unveränderte Quellwerte.
        string[] order=["apricot","peach","cherry","plum","pear","apple","quince","pomegranate"];  // ↳ Übliche Folge des Austriebs im Hausgarten.
        Check(order.Zip(order.Skip(1)).All(p=>Valley.RestNeeds[p.First].Heat<Valley.RestNeeds[p.Second].Heat),"Wärmebedarf in Austriebsfolge");  // ↳ Streng steigend.
    }  // ↳ Ende von Needs

    // Formeln des Kerns gegen das abgetastete Dreieck, mit flachen, kalten, warmen und gemischten Tagen.
    static void Shape()  // ↳ Prüft ShareBetween und MeanAbove.
    {  // ↳ Beginn von Shape
        int cases=0;  // ↳ Zählt geprüfte Tagesgänge.
        for(int low=-12;low<=16;low+=2)  // ↳ Nächte von −12 bis 16 °C.
            for(double span=0;span<=14;span+=1.75){  // ↳ Tagesspannen von 0 bis 14 Grad.
                double high=low+span;cases++;  // ↳ Tageswärme.
                double band=span==0?Band(low,high,0,7.2):Sampled(low,high,x=>x>=0&&x<7.2?1:0);  // ↳ Formelfreier Anteil.
                double warm=span==0?Warmth(low,high,4.5):Sampled(low,high,x=>Math.Max(0,x-4.5));  // ↳ Formelfreie Wärme.
                Check(Math.Abs(Valley.ShareBetween(low,high,0,7.2)-band)<.001&&Math.Abs(Valley.MeanAbove(low,high,4.5)-warm)<.001,  // ↳ Höchstens ein Tausendstel Abweichung.
                    $"Tagesgang {low}/{high}");  // ↳ Nennt den Tagesgang.
                Check(Valley.ShareBetween(low,high,0,7.2)==Band(low,high,0,7.2)&&Valley.MeanAbove(low,high,4.5)==Warmth(low,high,4.5),$"Gleiche Formel {low}/{high}");  // ↳ Exakt wie die eigene Rechnung.
            }  // ↳ Ende von Zählschleife
        Check(cases==135,"Anzahl Tagesgänge");  // ↳ 15 Nächte mal 9 Spannen.
    }  // ↳ Ende von Shape

    // Zwei gleiche Höfe mit je einem Apfelbaum und einer Aprikose erleben dieselben Jahre mit gleichem Frühling,
    // Sommer und Herbst. Nur der Winter unterscheidet sich: Auf dem einen Hof ist jeder Wintertag bewölkt, auf dem
    // anderen schneit es jeden Tag, und Schneetage bleiben unter 0 °C. Die übrige Tagesschwankung des Wetters ist auf
    // beiden Höfen gleich. Verglichen wird am Morgen, an dem der Apfel nach dem milden Winter sichtbar austreibt: Kältesumme,
    // Ende der Ruhe und Austrieb beider Arten auf beiden Höfen. Im dritten Jahr tauschen die Höfe den Winter, damit der
    // Befund nicht an einem einzelnen Jahr hängt.
    sealed class Farm{public Valley V=null!;public int Apple,Apricot;public Dictionary<int,Expect?> Expect=[];public TreeRest? Before;  // ↳ Hof mit zwei beobachteten Bäumen.
        public Dictionary<string,Expect?> Wild=Valley.WildNeeds.Keys.ToDictionary(k=>k,_=>(Expect?)null);}  // ↳ Dazu die Waldbaumarten am Hof, noch ohne Herbst.
    readonly record struct Seen(int Chill,int Heat,int Ended,int Bud,bool Out,float? Leaf);  // ↳ Stand eines Baums am Vergleichstag.
    static Farm Plant()  // ↳ Neuer Hof mit Apfel und Aprikose.
    {  // ↳ Beginn von Plant
        var v=Valley.Create(263,"Oskar",true);v.F.Money=500;  // ↳ Hof mit Geld für zwei Jungbäume.
        Cell appleAt=new(-4,1),apricotAt=new(-8,1);  // ↳ Zwei Standorte mit vier Metern Abstand.
        Work(v,v.BuildSite(new Site(0,"apple",appleAt,0,0){Cultivar="sort.cox"}));  // ↳ Apfel Cox Orange.
        Work(v,v.BuildSite(new Site(0,"apple",apricotAt,0,0){Cultivar="sort.ungarischebeste"}));  // ↳ Aprikose Ungarische Beste.
        int apple=v.At(appleAt)!.Id,apricot=v.At(apricotAt)!.Id;  // ↳ Kennungen der Bäume.
        Check(Valley.FruitOf(v.By(apple)!.Cultivar).Key=="apple"&&Valley.FruitOf(v.By(apricot)!.Cultivar).Key=="apricot","Baumarten");  // ↳ Zwei verschiedene Arten.
        return new(){V=v,Apple=apple,Apricot=apricot,Expect=new(){[apple]=null,[apricot]=null}};  // ↳ Noch kein Herbst erlebt.
    }  // ↳ Ende von Plant
    static Seen Look(Valley v,int id){var t=v.Fruit(id)!;var r=t.Rest!;return new(r.Chill,r.Heat,r.Ended,r.Bud,v.Sprouted(t),v.Leafout(t));}  // ↳ Stand am Vergleichstag.
    // Spieltag als Kalendertag, etwa „11. Wintertag“, für die Ausgabe.
    static readonly string[] SeasonDays=["Frühlingstag","Sommertag","Herbsttag","Wintertag"];  // ↳ Eigene Liste der Probe.
    static string When(Valley v,int day){int length=v.F.Options.Length,c=v.F.Calendar+day-v.F.Day;return $"{c%length+1}. {SeasonDays[c/length%4]}";}  // ↳ Wie im Standortfenster.
    // Eine Nacht auf einem Hof mit Nachrechnung und den Regeln für Herbst, Winter und Sommer.
    static void Night(Farm h,string sky)  // ↳ Schließt einen Tag mit vorgegebenem Himmel.
    {  // ↳ Beginn von Night
        Day(h.V,sky,h.Expect,h.Wild);  // ↳ Tageswechsel mit Nachrechnung der Obstbäume und Waldbaumarten.
        var v=h.V;var a=v.Fruit(h.Apple)!;bool first=v.F.Season==2&&v.F.Date==1;  // ↳ Erster Herbstmorgen: Die neue Ruhe beginnt erst in dieser Nacht.
        if(first&&a.Rest is {} last){Check(last.Bud>0&&v.Sprouted(a)&&v.Leafout(a)==null,"Erster Herbstmorgen mit dem Austrieb des Frühlings");h.Before=new(){Chill=last.Chill,Bud=last.Bud};}  // ↳ Merkt den Stand des vorigen Winters.
        if(v.F.Season is 2 or 3&&!first&&a.Rest is {} resting)Check(!v.Sprouted(a)&&v.Leafout(a)==null&&resting.Bud==0&&resting.Since>v.F.Day-2*v.F.Options.Length,"Herbst und Winter in Ruhe");  // ↳ Ab der ersten Herbstnacht ruht der Baum.
        if(v.F.Season==1&&a.Rest is {} done)Check(done.Bud>0&&done.Bud<=v.F.Day&&v.Leafout(a)==null&&v.Sprouted(a),"Im Sommer ausgetrieben");  // ↳ Spätestens zum Sommer treibt jeder Baum aus.
        foreach(var (kind,w) in v.S.WildRest??[]){  // ↳ Dieselben Regeln für jede Waldbaumart.
            if(v.F.Season is 2 or 3&&!first)Check(w.Bud==0&&v.WildLeafout(kind)==null,"Wald in Ruhe · "+Valley.WildNames[kind]);  // ↳ Herbst und Winter ohne Austrieb.
            if(v.F.Season==1)Check(w.Bud>0&&w.Bud<=v.F.Day&&v.WildLeafout(kind)==null,"Wald im Sommer ausgetrieben · "+Valley.WildNames[kind]);  // ↳ Spätestens zum Sommer.
        }  // ↳ Ende von Schleife über Waldbaumarten
    }  // ↳ Ende von Night
    static void Winters()  // ↳ Vergleich zweier Winter am gleichen Kalendertag.
    {  // ↳ Beginn von Winters
        Farm one=Plant(),two=Plant();  // ↳ Hof eins mit bewölktem, Hof zwei mit klarem erstem Winter.
        int length=one.V.F.Options.Length;  // ↳ Tage je Jahreszeit. Verglichen wird am Morgen, an dem der Apfel nach dem milden Winter austreibt.
        var young=one.V.Fruit(one.Apple)!;  // ↳ Apfelbaum im ersten Frühling.
        Check(one.V.Leafout(young)==null&&one.V.Sprouted(young)&&one.V.RestNote(young).Contains("gezählt ab dem ersten Herbsttag"),"Erster Frühling nach dem Kalender");  // ↳ Ohne Winter gilt der Kalender.
        Check(one.V.S.WildRest==null&&Valley.WildNeeds.Keys.All(k=>one.V.WildLeafout(k)==null),"Wald im ersten Frühling nach dem Kalender");  // ↳ Noch kein Herbst beobachtet.
        var woods=new List<string>();  // ↳ Messwerte der Waldbaumarten beider Jahre.
        var lines=new List<string>();var summary=new List<string>();  // ↳ Messwerte und Kurzfassung beider Jahre.
        for(int year=2;year<=3;year++){  // ↳ Zwei Winter hintereinander.
            var (mild,snowy)=year==2?(one,two):(two,one);  // ↳ Hof mit mildem und Hof mit verschneitem Winter.
            while(!(mild.V.F.Year==year&&mild.V.F.Season==0&&mild.V.Sprouted(mild.V.Fruit(mild.Apple)!))){  // ↳ Bis der Apfel nach dem milden Winter austreibt.
                var f=one.V.F;int c=f.Calendar+1,season=c/length%4,day=f.Day+1;  // ↳ Jahreszeit und Spieltag von morgen.
                string sky=season==3?"cloud":season==2?(day%3==0?"rain":day%3==1?"cloud":"sun"):day%3==0?"rain":"cloud";  // ↳ Gleiches Wetter außerhalb des Winters.
                Night(mild,sky);Night(snowy,season==3?"snow":sky);  // ↳ Im Winter schneit es nur auf dem einen Hof.
                Check(one.V.F.Day==two.V.F.Day&&one.V.F.Calendar==two.V.F.Calendar,"Gleicher Kalender");  // ↳ Beide Höfe am selben Tag.
                Check(!(one.V.F.Year>year),"Austrieb im Frühling");  // ↳ Spätestens zum Sommer treibt der Baum aus.
            }  // ↳ Ende von while
            foreach(var h in new[]{one,two}){  // ↳ Regeln auf beiden Höfen.
                var v=h.V;var t=v.Fruit(h.Apple)!;var r=t.Rest!;float? leaf=v.Leafout(t);  // ↳ Apfelbaum am Vergleichstag.
                Check(leaf==(r.Bud==0?1f:(v.F.Date-1-(v.F.Day-r.Bud))/(float)length),"Krone folgt dem Austrieb");  // ↳ 1 in Ruhe, sonst Anteil des Frühlings.
                Check(v.RestNote(t).StartsWith(r.Bud>0?"Ausgetrieben am":r.Ended>0?"Ruhe beendet am":"Winterruhe ·",StringComparison.Ordinal),"Text im Standortfenster · "+v.RestNote(t));  // ↳ Text passt zum Stand.
                if(year==3)Check(h.Before is {} b&&r.LastChill==b.Chill&&r.LastBud==b.Bud&&v.RestNote(t).Contains("voriger Winter"),"Vergleich mit dem vorigen Winter");  // ↳ Der erste Winter bleibt als Vergleich erhalten.
                var c=v.Fruit(h.Apricot)!.Rest!;  // ↳ Aprikose auf demselben Hof.
                Check(c.Ended>0&&c.Ended<=(r.Ended==0?int.MaxValue:r.Ended),"Aprikose mit geringerem Kältebedarf beendet die Ruhe nicht später als der Apfel");  // ↳ 700 statt 1.200 Kältestunden.
            }  // ↳ Ende von Schleife über Höfe
            Seen ma=Look(mild.V,mild.Apple),sa=Look(snowy.V,snowy.Apple),mc=Look(mild.V,mild.Apricot),sc=Look(snowy.V,snowy.Apricot);  // ↳ Beide Arten auf beiden Höfen.
            string Show(Valley v,Seen x,string fruit)=>$"{x.Chill} Kältestunden, Ruhe {(x.Ended==0?"dauert an":"beendet am "+When(v,x.Ended))}, {(x.Out?"ausgetrieben am "+When(v,x.Bud):$"nicht ausgetrieben ({x.Heat} von {Valley.RestNeeds[fruit].Heat} Gradstunden)")}";  // ↳ Stand in Worten.
            lines.Add($"Jahr {year}, {When(mild.V,mild.V.F.Day)} · Apfel mild {Show(mild.V,ma,"apple")} · verschneit {Show(snowy.V,sa,"apple")} · Aprikose mild {Show(mild.V,mc,"apricot")} · verschneit {Show(snowy.V,sc,"apricot")}");  // ↳ Messwerte des Jahres.
            Console.WriteLine("BEFUND Winterruhe · "+lines[^1]);  // ↳ Messwerte beider Höfe und Arten.
            Check(ma.Chill>sa.Chill&&mc.Chill>sc.Chill,$"Schneetage unter 0 °C bringen keine Kältestunden · Jahr {year}");  // ↳ Mehr Kälte im Band im milden Winter, für beide Arten.
            foreach(var h in new[]{mild,snowy}){  // ↳ Austriebsfolge im Wald auf beiden Höfen.
                var w=h.V.S.WildRest!;int Late(string k)=>w[k].Bud==0?int.MaxValue:w[k].Bud;  // ↳ Noch nicht ausgetrieben zählt als später.
                Check(Late("shrub")<=Late("maple")&&Late("maple")<=Late("beech")&&w["shrub"].Bud>0,$"Gebüsch vor Ahorn, Ahorn vor Buche · Jahr {year}");  // ↳ Reihenfolge der Richtwerte.
                foreach(var (k,r) in w)Check(h.V.WildLeafout(k)==(r.Bud==0?1f:(h.V.F.Date-1-(h.V.F.Day-r.Bud))/(float)length),"Waldkrone folgt dem Austrieb · "+Valley.WildNames[k]);  // ↳ Derselbe Anteil wie bei Obstbäumen.
            }  // ↳ Ende von Schleife über Höfe
            var (mw,sw)=(mild.V.S.WildRest!,snowy.V.S.WildRest!);  // ↳ Wald nach mildem und nach verschneitem Winter.
            Check(mw["beech"].Chill>sw["beech"].Chill,$"Schneetage bringen auch im Wald keine Kältestunden · Jahr {year}");  // ↳ Gleiche Regel wie am Obstbaum.
            string Wood(Valley v,TreeRest r)=>r.Bud>0?"ausgetrieben am "+When(v,r.Bud):r.Ended>0?"Ruhe beendet am "+When(v,r.Ended):"in Ruhe";  // ↳ Stand in Worten.
            woods.Add($"Jahr {year}: "+string.Join(", ",Valley.WildNeeds.Keys.Select(k=>$"{Valley.WildNames[k]} {mw[k].Chill}/{sw[k].Chill} Kältestunden, {Wood(mild.V,mw[k])}/{Wood(snowy.V,sw[k])}")));  // ↳ Messwerte des Jahres.
            Console.WriteLine("BEFUND Waldbäume · "+woods[^1]);  // ↳ Mild/verschneit je Art.
            Check(sa.Ended==0||ma.Ended<sa.Ended,$"Apfel beendet die Ruhe nach dem milden Winter früher · Jahr {year}");  // ↳ 1.200 Kältestunden früher erreicht.
            Check(ma.Out&&ma.Leaf<1&&(!sa.Out||sa.Bud==ma.Bud),$"Apfel treibt nach dem verschneiten Winter nicht früher aus · Jahr {year}");  // ↳ Wärme zählt dort erst später.
            if(year==2)Check(!sa.Out&&sa.Leaf==1&&mc.Out&&sc.Out,"Am gleichen Morgen treibt der Apfel nur nach dem milden Winter aus, die Aprikose nach beiden");  // ↳ Sichtbarer Unterschied je Art.
            summary.Add(year==2?$"Jahr 2 am {When(mild.V,mild.V.F.Day)}: Apfel {ma.Chill}/{sa.Chill} Kältestunden, Ruhe beendet am {When(mild.V,ma.Ended)}/{When(snowy.V,sa.Ended)}, nur nach dem milden Winter ausgetrieben, Aprikose nach beiden":  // ↳ Erstes Jahr in Worten.
                $"Jahr 3 mit getauschten Höfen am {When(mild.V,mild.V.F.Day)}: Apfel {ma.Chill}/{sa.Chill} Kältestunden, Ruhe beendet am {When(mild.V,ma.Ended)}/{When(snowy.V,sa.Ended)}, {(sa.Out?"beide ausgetrieben":"nur nach dem milden Winter ausgetrieben")}");  // ↳ Zweites Jahr in Worten.
            one.V=FarmFixtures.CheckedReload(one.V,Check);two.V=FarmFixtures.CheckedReload(two.V,Check);  // ↳ Speichern und Laden mitten im Frühling.
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK WINTERRUHE · {Valley.RestNeeds.Count} Baumarten · Kältestunden 0 bis 7,2 °C und Gradstunden über 4,5 °C jede Nacht nachgerechnet · "+  // ↳ Zusammenfassung der Probe.
            "milder gegen verschneiten Winter (Kältestunden mild/verschneit) · "+string.Join(" · ",summary)+" · Aprikose beendet die Ruhe nie später als der Apfel · Laden mitten im Frühling");  // ↳ Befund beider Jahre.
        Console.WriteLine($"OK WALDAUSTRIEB · {Valley.WildNeeds.Count} Waldbaumarten im Klima am Hof jede Nacht nachgerechnet · Gebüsch vor Ahorn vor Buche auf beiden Höfen · "+  // ↳ Zusammenfassung für den Wald.
            "mild/verschneit · "+string.Join(" · ",woods)+" · erster Frühling nach dem Kalender · Laden mitten im Frühling");  // ↳ Befund beider Jahre.
    }  // ↳ Ende von Winters

    // Speichern und Laden, alte Stände ohne Winterruhe, Prüfregel und spätester Austrieb.
    static void Store()  // ↳ Prüft Speicherformat und Grenzen.
    {  // ↳ Beginn von Store
        var v=Valley.Create(151,"Oskar",true);  // ↳ Neuer Hof.
        Work(v,v.Build("apple",new(-4,1)));  // ↳ Ein Apfelbaum ohne Sorte.
        var t=v.S.Trees.Single();  // ↳ Der Baum.
        Check(t.Rest==null,"Noch kein Herbst");  // ↳ Im ersten Frühling ohne Winterruhe.
        while(!(v.F.Season==0&&v.F.Date==v.F.Options.Length&&v.F.Year==2)){t.Moisture=4;v.F.Forecast="cloud";Check(v.Finish().Ok,"Jahr");}  // ↳ Bis zum letzten Frühlingstag des zweiten Jahres.
        t=v.S.Trees.Single();  // ↳ Derselbe Baum nach den Nächten.
        var rest=t.Rest!;rest.Ended=rest.Bud=rest.Heat=0;  // ↳ Als hätte der Baum noch nicht genug Kälte und Wärme.
        rest.Chill=0;  // ↳ Kältesumme von vorn, damit der Bedarf sicher fehlt.
        v.F.Forecast="cloud";Check(v.Finish().Ok,"Letzte Frühlingsnacht");  // ↳ Erster Sommermorgen.
        Check(v.F.Season==1&&rest.Ended==v.F.Day&&rest.Bud==v.F.Day&&rest.Chill<Valley.RestNeeds["apple"].Chill,"Spätester Austrieb zum ersten Sommermorgen");  // ↳ Auch ohne volle Kältesumme.
        v=FarmFixtures.CheckedReload(v,Check);t=v.S.Trees.Single();  // ↳ Bytegleich nach dem Laden.
        Check(t.Rest is {Bud:>0}&&v.Sprouted(t),"Austrieb nach dem Laden");  // ↳ Stand bleibt erhalten.
        void Reject(Action<TreeRest> spoil,string what)  // ↳ Eine unzulässige Änderung darf nicht gespeichert werden.
        {  // ↳ Beginn von Reject
            var copy=FarmFixtures.Reload(v);spoil(copy.S.Trees.Single().Rest!);  // ↳ Verdirbt eine Kopie.
            try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Die Prüfregel lehnt ab.
            Check(false,"Ungültige Winterruhe gespeichert · "+what);  // ↳ Sonst Fehler.
        }  // ↳ Ende von Reject
        Reject(r=>r.Ended=0,"Austrieb ohne Ende der Ruhe");  // ↳ Austrieb setzt das Ende der Ruhe voraus.
        Reject(r=>r.Bud=r.Ended-1,"Austrieb vor dem Ende der Ruhe");  // ↳ Reihenfolge.
        Reject(r=>r.Since=v.F.Day,"Ruhe beginnt heute");  // ↳ Beginn liegt in einer vergangenen Nacht.
        Reject(r=>r.Chill=-1,"Negative Kältesumme");  // ↳ Keine negativen Stunden.
        Reject(r=>{r.Ended=r.Bud=0;r.Heat=5;},"Wärme vor dem Ende der Ruhe");  // ↳ Wärme zählt erst danach.
        Check(v.S.WildRest is {Count:3} wild&&Valley.WildNeeds.Keys.SequenceEqual(wild.Keys)&&wild.Values.All(r=>r.Bud>0),"Waldbaumarten im Speicherstand");  // ↳ Je Art ein Eintrag, im Sommer ausgetrieben.
        void Spoil(Action<Valley> spoil,string what)  // ↳ Ein unzulässiger Waldstand darf nicht gespeichert werden.
        {  // ↳ Beginn von Spoil
            var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Verdirbt eine Kopie.
            try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Die Prüfregel lehnt ab.
            Check(false,"Ungültiger Waldstand gespeichert · "+what);  // ↳ Sonst Fehler.
        }  // ↳ Ende von Spoil
        Spoil(c=>c.S.WildRest!.Remove("maple"),"Waldbaumart fehlt");  // ↳ Jede Art genau einmal.
        Spoil(c=>c.S.WildRest!["oak"]=c.S.WildRest["beech"],"Unbekannte Waldbaumart");  // ↳ Nur Arten aus WildNeeds.
        Spoil(c=>{var r=c.S.WildRest!["beech"];r.Ended=r.Bud=0;r.Heat=5;},"Wärme vor dem Ende der Ruhe im Wald");  // ↳ Dieselbe Reihenfolge wie am Obstbaum.
        var bare=FarmFixtures.Reload(v);bare.S.WildRest=null;bare=FarmFixtures.Reload(bare);  // ↳ Alter Spielstand ohne Wald.
        Check(bare.S.WildRest==null&&Valley.WildNeeds.Keys.All(k=>bare.WildLeafout(k)==null),"Alter Stand ohne Wald folgt dem Kalender");  // ↳ Bis zum ersten Herbst.
        var old=FarmFixtures.Reload(v);old.S.Trees.Single().Rest=null;  // ↳ Alter Spielstand ohne Feld.
        old=FarmFixtures.Reload(old);  // ↳ Lädt das alte Format.
        Check(old.S.Trees.Single().Rest==null&&old.Sprouted(old.S.Trees.Single())&&old.Leafout(old.S.Trees.Single())==null,"Alter Stand folgt dem Kalender");  // ↳ Im Sommer ohne Ruhe sichtbar belaubt.
        Console.WriteLine("OK WINTERRUHE STAND · spätester Austrieb zum ersten Sommermorgen auch ohne volle Kältesumme · Laden bytegleich · fünf unzulässige Stände abgelehnt · alter Stand ohne Winterruhe folgt dem Kalender · "+  // ↳ Zusammenfassung.
            "Wald mit je einem Eintrag für Gebüsch, Ahorn und Buche · drei unzulässige Waldstände abgelehnt · alter Stand ohne Wald folgt dem Kalender");  // ↳ Waldbaumarten im Speicherstand.
    }  // ↳ Ende von Store
}  // ↳ Ende von TreeRestTests
