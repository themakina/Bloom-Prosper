using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static Tal.FarmFixtures;  // ↳ Ware für die Hofküche mit vollständiger Chargenbuchung.

// Fertigkeiten der Hofleitung (BP-056.08) und Freischaltungen (BP-094.07). Erfahrung entsteht in diesen Proben durch
// abgeschlossene eigene Arbeit. Wo eine Stufe hunderte Handgriffe bräuchte, bucht die Probe dieselbe Erfahrung über
// GainSkill, die jede abgeschlossene eigene Arbeit aufruft, und überschreitet die Schwelle mit echter Arbeit.
static class SkillTests  // ↳ Definiert die Klasse SkillTests
{  // ↳ Beginn von SkillTests
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Fertigkeiten · "+text);}  // ↳ Bricht mit dem Namen des Prüffalls ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss gelingen.
    static void Work(Valley v,Result r){  // ↳ Führt einen angenommenen Auftrag vollständig aus.
        Yes(r);  // ↳ Der Auftrag wurde angenommen.
        for(int i=0;i<40000&&(v.Busy||v.Player.Next!=null);i++)v.Advance(.05);  // ↳ Kleine Schritte wie bei flüssiger Bildrate.
        Check(!v.Busy&&v.Player.Next==null,"Auftrag hängt · "+v.Message);  // ↳ Nichts bleibt offen.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v){  // ↳ Speichert und lädt den Hof.
        byte[] raw=ValleyStore.Encode(v);  // ↳ Spielstand als Bytes.
        var w=ValleyStore.Decode(raw);  // ↳ Geladener Hof.
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Laden und erneutes Speichern ändern nichts.
        return w;  // ↳ Liefert den geladenen Hof.
    }  // ↳ Ende von Reload
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));  // ↳ Älterer Spielstand aus den Hofproben.
    static void Gain(Valley v,string tool,int n){for(int i=0;i<n;i++)v.GainSkill(tool);}  // ↳ Dieselbe Buchung wie nach jeder abgeschlossenen eigenen Arbeit.
    static void Below(Valley v,string field,int level,string tool)=>Gain(v,tool,SkillBook.Need[level]-v.SkillPoints(field)-1);  // ↳ Bis eine Einheit unter die Schwelle der Stufe.
    static void Reach(Valley v,string field,int level,string tool)=>Gain(v,tool,SkillBook.Need[level]-v.SkillPoints(field));  // ↳ Genau bis zur Schwelle der Stufe.
    static void Dig(Valley v,int x)=>Work(v,v.Order("hoe",new(x,0)));  // ↳ Lockert ein neues Beet, echte Gartenarbeit.
    static Bulletin[] News(Valley v)=>v.Notices.Where(n=>n.Path=="skills").ToArray();  // ↳ Meldungen zu Stufen und Freischaltungen, die jüngste zuerst.
    static UnlockState Unlock(Valley v,string key)=>v.Unlocks().Single(u=>u.Def.Key==key);  // ↳ Zeile der Übersicht für eine Freischaltung.
    static double Rate(Valley v,string tool)=>v.Rate(v.Player,new TaskOrder(tool,v.Home.Door));  // ↳ Arbeitstempo der Hofleitung für einen Handgriff.
    // Dieselbe Lage ohne Erfahrung. Körper, Werkzeug und Uhrzeit bleiben gleich, also zeigt der Quotient nur die Fertigkeit.
    static double Ratio(Valley v,string tool){  // ↳ Tempo mit Fertigkeit geteilt durch Tempo ohne.
        var plain=Reload(v);plain.S.Skills=null;  // ↳ Ein Hof ohne Fertigkeitsbuch ist ein gültiger Spielstand.
        return Rate(v,tool)/Rate(plain,tool);  // ↳ Faktor allein aus Stufe und Kniff.
    }  // ↳ Ende von Ratio
    static bool Near(double a,double b)=>Math.Abs(a-b)<1e-9;  // ↳ Gleich bis auf Rechenreste.

    // Fächer, Schwellen und Freischaltungen gegen die Regeln, die das Spiel schon kennt.
    static void Catalogue(){  // ↳ Prüft den Katalog ohne Spielstand.
        var fields=SkillBook.Fields;  // ↳ Die vier Fächer.
        Check(fields.Length==4&&fields.Select(f=>f.Key).Distinct().Count()==4&&fields.All(f=>SkillBook.Field(f.Key)==f),"Fächer");  // ↳ Eindeutige Schlüssel.
        var need=SkillBook.Need;  // ↳ Schwellen der Stufen 0 bis 5.
        Check(need.Length==6&&need[0]==0&&need.Zip(need.Skip(1)).All(p=>p.First<p.Second)&&SkillBook.Titles.Length==need.Length,"Schwellen");  // ↳ Streng steigend.
        for(int level=1;level<need.Length;level++)  // ↳ Jede Schwelle genau an ihrem Wert.
            Check(SkillBook.LevelOf(need[level])==level&&SkillBook.LevelOf(need[level]-1)==level-1,"Schwelle "+level);  // ↳ Eine Einheit darunter gilt die Stufe davor.
        Check(SkillBook.LevelOf(0)==0&&SkillBook.LevelOf(SkillBook.Ceiling)==need.Length-1,"Ränder");  // ↳ Anfang und Obergrenze.
        // Jeder zählende Handgriff hat eine Bezeichnung im Spiel. Wege, Wasser holen, Pausen, Bauen und Käufe zählen nicht.
        string[] counted=["hoe","sow","water","weed","feed","harvest","pick","plant","roots","uproot","mow","prune","nurse","gather_fallen","sort_fallen","save_seed","cross","blend","sift","tie",  // ↳ Gärtnern, auch Fallobst auflesen und sichten.
            "pas_compost",  // ↳ Mist zu Kompost umsetzen zählt zum Gärtnern wie Kompost ansetzen.
            "hen_feed","hen_water","hen_care","hen_collect","hen_breed","fish_filter","fish_catch","fish_stock","fish_clean","fish_feed","fish_probe","fish_skim",  // ↳ Tierhaltung, auch Wasser messen und Laub abschöpfen aus der Teichpflege.
            "pas_water","pas_care","pas_muck","pas_shear","pas_milk","pas_sort","pas_spin","bee_check","bee_harvest","bee_feed","bee_candle",  // ↳ Tierhaltung am Offenstall und am Bienenstand (BP-052.01, 052.02).
            "cook","jar","pas_cheese","pas_yogurt","sell","handout","load","deliver","return","unload","packrun","vase_set","vase_collect"];  // ↳ Küche mit Frischkäse und Joghurt, Handel.
        var unnamed=counted.Where(t=>SkillBook.FieldOf(t)==null||Valley.Label(t)=="Bummeln").ToArray();  // ↳ Zählende Handgriffe ohne Fach oder ohne Bezeichnung.
        Check(unnamed.Length==0,"Zählende Handgriffe · "+string.Join(", ",unnamed));  // ↳ Jeder hat Fach und Namen.
        string[] silent=["walk","fill","store","meal","drink","sit","meet","rest","visit","earth","mount","unbolt","hen_hen","hen_rooster","hen_give","fish_give","morning","round_started","view_rules","collect_goods","receive_goods",  // ↳ Schritte ohne Erfahrung.
            "pas_buy","pas_give","pas_hay","pas_trough","bee_buy","bee_give"];  // ↳ Tiere und Völker einsetzen oder abgeben, Heu kaufen und die Weidetränke bauen sind Käufe und Übergaben.
        Check(silent.All(t=>SkillBook.FieldOf(t)==null),"Nicht zählende Schritte");  // ↳ Gehen, Holen, Pausen, Käufe, Lernpfad.
        // Ein Streifzug zählt im Fach der gleichen Arbeit auf dem Hof, ohne bekannten Ort gar nicht.
        Check(Outskirts.Places.All(p=>SkillBook.FieldOf(Outskirts.Tool,p.Key)!=null)&&SkillBook.FieldOf(Outskirts.Tool)==null&&SkillBook.FieldOf(Outskirts.Tool,"mond")==null&&  // ↳ Jeder Ort hat ein Fach.
            SkillBook.FieldOf(Outskirts.Tool,Outskirts.Brook)==SkillBook.FieldOf("fish_catch")&&SkillBook.FieldOf(Outskirts.Tool,Outskirts.Forest)==SkillBook.FieldOf("gather_fallen")&&
            SkillBook.FieldOf(Outskirts.Tool,Outskirts.Hill)==SkillBook.FieldOf("gather_fallen")&&  // ↳ Angeln wie am Dorfsee, Sammeln in Wald und Hang wie Fallobst.
            SkillBook.Weight(Outskirts.Tool)==1&&SkillBook.KnackOf(Outskirts.Tool)==null,"Streifzug im Fach seines Orts");  // ↳ Ein Punkt je Gang, kein Kniff.
        var loose=Pasture.Tools.Concat(Apiary.Tools).Where(t=>!counted.Contains(t)&&!silent.Contains(t)).ToArray();  // ↳ Arbeiten an Offenstall und Bienenstand ohne Einordnung.
        Check(loose.Length==0,"Arbeiten ohne Einordnung · "+string.Join(", ",loose));  // ↳ Jede neue Arbeit dieser Fenster wird zählend oder stumm eingeordnet.
        Check(fields.All(f=>counted.Count(t=>SkillBook.FieldOf(t)==f)>=2)&&SkillBook.Weight("cook")==3&&counted.Where(t=>t!="cook").All(t=>SkillBook.Weight(t)==1),"Gewicht");  // ↳ Nur Einkochen zählt dreifach.
        var all=SkillBook.Unlocks;  // ↳ Alle Freischaltungen.
        Check(all.Select(u=>u.Key).Distinct().Count()==all.Length&&all.Select(u=>u.Title).Distinct().Count()==all.Length&&  // ↳ Eindeutige Schlüssel und Titel.
            all.All(u=>u.Benefit.EndsWith('.')&&u.Where!=""&&u.Path is "focus" or "seedbank" or "flock" or "kitchen" or "trade" or "fishery"&&  // ↳ Nutzen, Ort und Weg.
                (u.Field==""?u.Level==0:SkillBook.Field(u.Field)!=null&&u.Level is >=1 and <=5)&&u.Rank is >=0 and <=6&&(u.Field!=""||u.Rank>0)),"Freischaltungen");  // ↳ Stufe, Rang oder beides.
        // Öffnet der Rang eine Freischaltung, ändert sich genau dort eine vorhandene Regel des Spiels.
        for(int r=1;r<HonourBook.Ranks.Length;r++){  // ↳ Jeder Rang ab Bekannter Garten.
            bool place=FocusBook.Places(r)>FocusBook.Places(r-1),pool=Genome.PoolAt(r)>Genome.PoolAt(r-1);  // ↳ Mehr Schwerpunkt-Plätze oder größere Auslese.
            var opened=all.Where(u=>u.Rank==r).ToArray();  // ↳ Freischaltungen dieses Rangs.
            Check(opened.Count(u=>u.Path=="focus")==(place?1:0)&&opened.Count(u=>u.Path=="seedbank")==(pool?1:0)&&opened.Length==(place?1:0)+(pool?1:0),"Rang "+r);  // ↳ Katalog und Regel stimmen überein.
        }  // ↳ Ende der Ränge
        Check(new[]{"cook","sell","handout","load","deliver","unload","fish_catch","fish_stock","fish_clean","fish_feed"}  // ↳ Handgriffe mit Kniff.
            .All(t=>SkillBook.KnackOf(t) is {} k&&all.Any(u=>u.Key==k&&u.Field==SkillBook.FieldOf(t)!.Key&&u.Rank==0)),"Kniffe im eigenen Fach");  // ↳ Ein Kniff gehört zum Fach seines Handgriffs.
        Console.WriteLine($"OK FERTIGKEITSKATALOG · {fields.Length} Fächer mit {need.Length-1} Stufen ab {string.Join(", ",need.Skip(1))} Erfahrung · {counted.Length} zählende Handgriffe, Wege und Pausen zählen nicht, ein Streifzug im Fach seines Orts · {all.Length} Freischaltungen, {all.Count(u=>u.Field!="")} über Fertigkeiten, {all.Count(u=>u.Rank>0)} über den Rang · Rangstufen gleich mit Schwerpunkt-Plätzen und Auslese");  // ↳ Ergebnis des Katalogs.
    }  // ↳ Ende von Catalogue

    // Vom neuen Hof bis zur höchsten Stufe im Gärtnern, mit den Meldungen, die ein Spieler sähe.
    static Valley Growth(){  // ↳ Liefert den Hof für die Speicherproben.
        var v=Valley.Create(263);v.BeginObserving();  // ↳ Neuer Hof, Meldungen wie im Spiel.
        byte[] fresh=ValleyStore.Encode(v);  // ↳ Stand vor jedem Blick.
        Check(v.S.Skills==null&&v.Skills().All(s=>s is {Points:0,Level:0,Floor:0,Ceiling:25,Day:0,Percent:0,Title:"am Anfang"})&&  // ↳ Vier Fächer am Anfang.
            v.Unlocks().All(u=>!u.Open&&u.Day==0&&u.Progress==0)&&fresh.SequenceEqual(ValleyStore.Encode(v)),"Neuer Hof ohne Erfahrung");  // ↳ Der Blick schreibt nichts.
        int day=v.F.Day;  // ↳ Tag der ersten Arbeit.
        Dig(v,0);  // ↳ Erste echte Gartenarbeit.
        Check(v.S.Skills is {Reached.Count:0} book&&book.Since==day&&v.SkillPoints("garten")==1&&v.Skills().Sum(s=>s.Points)==1,"Erste Arbeit legt das Buch an");  // ↳ Ein Punkt im Gärtnern.
        Work(v,v.Order("walk",v.Home.Door));  // ↳ Ein Weg ohne Handgriff.
        Check(v.SkillPoints("garten")==1&&v.Skills().Sum(s=>s.Points)==1,"Gehen zählt nicht");  // ↳ Unverändert.
        v.F.Seeds["radish"]=Math.Max(1,v.F.Seeds["radish"]);  // ↳ Eine Saatportion für die Aussaat.
        Work(v,v.Order("sow",new(0,0),"radish"));  // ↳ Zweite echte Gartenarbeit.
        v.Observe();  // ↳ Wie jedes Bild im Spiel.
        Check(v.SkillPoints("garten")==2&&News(v).Length==0,"Unter der Schwelle keine Meldung");  // ↳ Zwei Punkte, keine Stufe.
        // Stufe 1: die letzte Einheit kommt aus echter Arbeit.
        Below(v,"garten",1,"water");  // ↳ 24 von 25.
        Check(v.SkillLevel("garten")==0&&v.S.Skills!.Reached.Count==0,"Eine Einheit vor Stufe 1");  // ↳ Noch keine Stufe.
        Dig(v,2);v.Observe();  // ↳ Die Arbeit überschreitet die Schwelle.
        var news=News(v);  // ↳ Neue Meldungen.
        Check(v.SkillLevel("garten")==1&&v.S.Skills!.Reached["garten"].SequenceEqual(new[]{v.F.Day})&&news.Length==1&&news[0] is {Kind:BulletinKind.Honour,Read:false}&&  // ↳ Stufe mit Tag und eine Meldung.
            news[0].Text=="Fertigkeit · Gärtnern Stufe 1 · Jetzt angelernt: Die Arbeit im Beet und im Garten geht dir 2 % schneller von der Hand.","Stufe 1 gemeldet · "+string.Join(" | ",news.Select(n=>n.Text)));  // ↳ Wortlaut der Meldung.
        Dig(v,4);v.Observe();  // ↳ Weitere Arbeit ohne neue Stufe.
        Check(News(v).Length==1,"Stufe 1 nur einmal");  // ↳ Keine Wiederholung.
        // Tempo: 2 % je Stufe, nur für die Hofleitung und nur im Fach des Handgriffs.
        Check(Near(Ratio(v,"hoe"),1.02)&&Near(Ratio(v,"harvest"),1.02)&&Near(Ratio(v,"sell"),1)&&Near(Ratio(v,"hen_feed"),1)&&Near(Ratio(v,"walk"),1)&&  // ↳ Nur das eigene Fach.
            v.Rate(v.Helper,new TaskOrder("harvest",v.Home.Door))==1,"Tempo Stufe 1");  // ↳ Mira arbeitet unverändert.
        // Stufe 3 öffnet die Auslese aus vier Nachkommen. Die Stufe zeigt sich zuerst, dann der Kniff.
        Below(v,"garten",3,"weed");  // ↳ Eine Einheit vor Stufe 3, Stufe 2 schon erreicht.
        Check(v.SelectionPool==3&&!Unlock(v,"auslese4").Open&&v.SkillLevel("garten")==2,"Vor Stufe 3");  // ↳ Auslese noch aus drei.
        Dig(v,6);v.Observe();  // ↳ Echte Arbeit an der Schwelle.
        news=News(v);  // ↳ Neue Meldungen, die jüngste zuerst.
        Check(news.Length==4&&news[0].Text.StartsWith("Fertigkeit · Gärtnern Stufe 3 · Jetzt erfahren: ")&&news[0].Text.EndsWith(" 6 % schneller von der Hand.")&&  // ↳ Stufe 3 vorn.
            news[1].Text.StartsWith("Fertigkeit · Gärtnern Stufe 2 · Jetzt geübt: ")&&  // ↳ Stufe 2 seit dem letzten Blick.
            news[2].Text=="Freigeschaltet · Auslese aus vier Nachkommen · Beim Saatgewinnen mit Auslese bleibt der beste von vier Nachkommen statt von drei. Grund: Gärtnern Stufe 3. Zu finden unter Saatgutbank › Merkmale.",  // ↳ Nutzen, Grund und Weg.
            "Stufe 3 öffnet die Auslese · "+string.Join(" | ",news.Select(n=>n.Text)));  // ↳ Wortlaut bei Abweichung.
        Check(Unlock(v,"auslese4") is {Open:true,Progress:1,Need:"Gärtnern Stufe 3 oder Rang Geschätzter Hof"} four&&four.Day==v.F.Day&&  // ↳ Übersicht mit Tag.
            Unlock(v,"auslese5") is {Open:false,Need:"Gärtnern Stufe 5 oder Rang Musterhof"} five&&Near(five.Progress,(double)v.SkillPoints("garten")/SkillBook.Need[5])&&  // ↳ Fortschritt zur Stufe.
            v.SelectionPool==4&&v.SelectionRank()==4&&v.SelectionOutlook()=="Ab dem Rang Musterhof von 5."&&Near(Ratio(v,"hoe"),1.06),"Auslese aus vier");  // ↳ Saatgutbank folgt der Stufe.
        // Stufe 5: Auslese aus fünf, höchstes Tempo, kein weiteres Ziel.
        Below(v,"garten",5,"harvest");Dig(v,8);v.Observe();  // ↳ Echte Arbeit an der letzten Schwelle.
        news=News(v);  // ↳ Neue Meldungen.
        Check(news.Length==7&&news[0].Text.StartsWith("Fertigkeit · Gärtnern Stufe 5 · Jetzt meisterlich: ")&&news[1].Text.StartsWith("Fertigkeit · Gärtnern Stufe 4 · Jetzt Fachkraft: ")&&  // ↳ Stufen 5 und 4.
            news[2].Text.StartsWith("Freigeschaltet · Auslese aus fünf Nachkommen · ")&&news[2].Text.Contains(" Grund: Gärtnern Stufe 5. "),"Stufe 5 · "+string.Join(" | ",news.Select(n=>n.Text)));  // ↳ Kniff mit Grund.
        Check(v.SelectionPool==5&&v.SelectionRank()==-1&&v.SelectionOutlook()==""&&Near(Ratio(v,"hoe"),1.10)&&  // ↳ Größte Auslese, 10 % schneller.
            v.Skills()[0] is {Level:5,Ceiling:0,Progress:1,Percent:10,Title:"meisterlich"}&&v.S.Skills!.Reached["garten"].Length==5,"Höchste Stufe");  // ↳ Kein nächstes Ziel.
        var top=Reload(v);top.S.Skills!.Points["garten"]=SkillBook.Ceiling-1;Gain(top,"cook",1);Gain(top,"harvest",2);  // ↳ Ein Hof an der Obergrenze.
        Check(top.SkillPoints("garten")==SkillBook.Ceiling&&top.SkillPoints("kueche")==3&&top.S.Skills.Reached["garten"].Length==5,"Obergrenze");  // ↳ Begrenzt, Einkochen zählt dreifach.
        // Chronik: je Stufe eine Zeile, die Stufe mit Kniff nennt ihn. Die Ansicht schreibt nichts.
        byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Blick.
        var lines=v.ChronicleLines().Where(l=>l.Kind=="Fertigkeit").ToArray();  // ↳ Zeilen der Hofchronik.
        Check(lines.Length==5&&lines.All(l=>l.Day==v.F.Day&&l.Year==1)&&lines.Single(l=>l.Title=="Gärtnern Stufe 3").Text=="Jetzt erfahren · Die Arbeit im Beet und im Garten geht 6 % schneller. Freigeschaltet: Auslese aus vier Nachkommen."&&  // ↳ Wortlaut mit Kniff.
            v.ChronicleLines("Gärtnern Stufe 5").Any(l=>l.Kind=="Fertigkeit")&&before.SequenceEqual(ValleyStore.Encode(v)),"Chronik");  // ↳ Suche findet die Stufe, nichts geschrieben.
        // Laden: alles Erreichte gilt als gemeldet.
        int count=News(v).Length;  // ↳ Bisherige Meldungen.
        var w=Reload(v);w.BeginObserving();Dig(w,10);w.Observe();  // ↳ Geladener Hof arbeitet weiter.
        Check(News(w).Length==count&&w.SkillLevel("garten")==5&&w.Unlocks().Count(u=>u.Open)==2,"Nach dem Laden keine Wiederholung");  // ↳ Keine neue Meldung.
        Console.WriteLine($"OK FERTIGKEITEN · eigene Arbeit zählt je Handgriff, Gehen nicht · Gärtnern Stufe 1 bis 5 je einmal gemeldet, die Stufe vor ihrem Kniff · Tempo 1,02 / 1,06 / 1,10 nur im eigenen Fach, Mira unverändert · Auslese 3 → 4 → 5 · {lines.Length} Chronikzeilen · Blick und Laden melden nichts nach");  // ↳ Ergebnis des Wachstums.
        return v;  // ↳ Hof für die Speicherproben.
    }  // ↳ Ende von Growth

    // Streifzüge ins Umland (BP-093.01, BP-093.04) zählen im Fach der gleichen Arbeit auf dem Hof: Sammeln im Talwald und
    // am Talhang wie Fallobst auflesen im Gärtnern, Angeln am Talbach wie am Dorfsee in der Tierhaltung. Die Stufe des
    // Fachs macht den ganzen Gang schneller, der Kniff Teichkunde bleibt beim Angeln an Teich und Dorfsee.
    static void Forays(){  // ↳ Drei echte Gänge vom Wanderweg, nach dem ersten wird gespeichert.
        var v=Valley.Create(263);v.F.Money=400;Yes(v.BuyRod());  // ↳ Neuer Hof mit Angel und Geld für die Tageskarte.
        var trail=v.Trailhead()!.Value;  // ↳ Wanderweg am Nordrand.
        double Pace(Valley x,string place)=>x.Rate(x.Player,new TaskOrder(Outskirts.Tool,trail,0,place));  // ↳ Tempo der Hofleitung für einen Streifzug an diesen Ort.
        string Points(Valley x)=>string.Join(", ",x.Skills().Select(s=>s.Points));  // ↳ Erfahrung aller Fächer für die Fehlermeldung.
        int Found(Valley x)=>x.S.Outskirts?.Found.Values.Sum()??0;  // ↳ Funde seit dem ersten Streifzug.
        int haul=0;  // ↳ Heimwege mit Fund. Das Einlagern zählt wie nach jeder Ernte, jedem Fang und jedem Eiersammeln im Handel.
        int found=Found(v);Work(v,v.Foray(v.PreviewForay(Outskirts.Forest)));if(Found(v)>found)haul++;  // ↳ Sammeln im Talwald bis zur Heimkehr.
        Check(v.SkillPoints("garten")==1&&v.SkillPoints("tiere")==0&&v.SkillPoints("kueche")==0&&v.SkillPoints("handel")==haul,"Talwald zählt im Gärtnern · "+Points(v));  // ↳ Ein Punkt im Fach des Orts, dazu höchstens das Einlagern.
        v=Reload(v);  // ↳ Speichern nach dem ersten Gang.
        found=Found(v);Work(v,v.Foray(v.PreviewForay(Outskirts.Brook)));if(Found(v)>found)haul++;  // ↳ Angeln am Talbach mit Tageskarte.
        Check(v.SkillPoints("tiere")==1&&v.SkillPoints("garten")==1&&v.SkillPoints("kueche")==0&&v.SkillPoints("handel")==haul,"Talbach zählt in der Tierhaltung · "+Points(v));  // ↳ Ein Punkt im Fach des Orts.
        found=Found(v);Work(v,v.Foray(v.PreviewForay(Outskirts.Hill)));if(Found(v)>found)haul++;  // ↳ Sammeln am Talhang am selben Tag, ein Gang je Ort.
        Check(v.SkillPoints("garten")==2&&v.SkillPoints("tiere")==1&&v.SkillPoints("kueche")==0&&v.SkillPoints("handel")==haul,"Talhang zählt im Gärtnern · "+Points(v));  // ↳ Wie der Talwald ein Punkt im Gärtnern.
        Reach(v,"garten",1,"gather_fallen");var plain=Reload(v);plain.S.Skills=null;  // ↳ Gärtnern Stufe 1 und derselbe Hof ohne Erfahrung zum Vergleich.
        double wood=Pace(v,Outskirts.Forest)/Pace(plain,Outskirts.Forest),hill=Pace(v,Outskirts.Hill)/Pace(plain,Outskirts.Hill),brook=Pace(v,Outskirts.Brook)/Pace(plain,Outskirts.Brook);  // ↳ Faktor allein aus der Stufe, je Ort.
        Check(Near(wood,1.02)&&Near(hill,1.02)&&Near(brook,1),$"Tempo nur im Fach des Orts · Talwald {wood} · Talhang {hill} · Talbach {brook}");  // ↳ Gärtnern beschleunigt Talwald und Talhang, nicht den Talbach.
        Reach(v,"tiere",5,"fish_catch");plain=Reload(v);plain.S.Skills=null;  // ↳ Tierhaltung Stufe 5 mit Teichkunde.
        brook=Pace(v,Outskirts.Brook)/Pace(plain,Outskirts.Brook);double pond=Ratio(v,"fish_catch");  // ↳ Talbach und Teich im Vergleich.
        Check(v.Knack("teich")&&Near(brook,1.10)&&Near(pond,1.25),$"Teichkunde nur am Teich · Talbach {brook} · Teich {pond}");  // ↳ Die Stufe gilt am Bach, der Kniff nicht.
        Console.WriteLine($"OK FERTIGKEIT IM UMLAND · Talwald +1 Gärtnern, Talbach +1 Tierhaltung, Talhang +1 Gärtnern, nach dem Laden weiter, {haul} Heimwege mit Fund wie jede Ernte im Handel · Tempo 1,02 in Talwald und Talhang ab Gärtnern Stufe 1, 1,10 am Talbach ab Tierhaltung Stufe 5 ohne Teichkunde, 1,25 am Teich mit ihr");  // ↳ Die Werte sind oben genau geprüft und stehen fest im deutschen Format.
    }  // ↳ Ende von Forays

    // Kniffe wirken im Spiel: Hühnerpflege, Einkochen, Handel und Teich. Das Personal behält seine Werte.
    static void Knacks(){  // ↳ Prüft die Wirkung der Freischaltungen über Fertigkeiten.
        var v=Valley.Create(263);v.F.Money=5000;v.BeginObserving();  // ↳ Versuchskapital, danach reguläre Käufe und Arbeit.
        Yes(v.Build("coop",new(-9,0)));  // ↳ Hühnerstall.
        int coop=v.S.Flocks.Single().Id;  // ↳ Standort des Stalls.
        Work(v,v.Poultry(coop,"hen"));Work(v,v.Poultry(coop,"hen"));  // ↳ Zwei Hennen ziehen ein.
        Yes(v.Game.Buy("wheat",40));  // ↳ Futter für mehrere Tage.
        Work(v,v.Poultry(coop,"feed"));Work(v,v.Poultry(coop,"water"));  // ↳ Füttern und Tränke füllen.
        Check(v.SkillPoints("tiere")==2&&v.SkillPoints("garten")==0,"Stallarbeit zählt zur Tierhaltung · "+v.SkillPoints("tiere"));  // ↳ Einzug zählt nicht, Versorgung schon.
        string Preview()=>v.ActionsAt(coop).Single(a=>a.Key=="hen_care").Effect;  // ↳ Vorschau im Weltmenü.
        int start=v.S.Flocks.Single().Joy;  // ↳ Wohlbefinden vor der Pflege.
        Check(Preview()==$"Wohlbefinden {start} → {Math.Min(100,start+8)} %","Vorschau ohne Ruhige Hand · "+Preview());  // ↳ Bisheriger Wert.
        Work(v,v.Poultry(coop,"care"));  // ↳ Eigene Pflege.
        Check(v.S.Flocks.Single().Joy==Math.Min(100,start+8),"Pflege ohne Ruhige Hand");  // ↳ Plus 8.
        Yes(v.Finish());  // ↳ Nächster Morgen.
        Below(v,"tiere",3,"hen_feed");Work(v,v.Poultry(coop,"feed"));v.Observe();  // ↳ Echte Stallarbeit an der Schwelle.
        int joy=v.S.Flocks.Single().Joy;  // ↳ Wohlbefinden am zweiten Morgen.
        Check(v.SkillLevel("tiere")==3&&v.Knack("ruhe")&&joy+12<=100&&Preview()==$"Wohlbefinden {joy} → {joy+12} %"&&  // ↳ Vorschau mit Ruhiger Hand.
            News(v).Any(n=>n.Text.StartsWith("Freigeschaltet · Ruhige Hand · Pflegst du die Hühner selbst, steigt ihr Wohlbefinden um 12 statt 8 Punkte. Grund: Tierhaltung Stufe 3. ")),"Vorschau mit Ruhiger Hand · "+Preview());  // ↳ Meldung mit Grund.
        Work(v,v.Poultry(coop,"water"));Work(v,v.Poultry(coop,"care"));  // ↳ Tränke und eigene Pflege.
        Check(v.S.Flocks.Single().Joy==joy+12,"Pflege mit Ruhiger Hand");  // ↳ Plus 12.
        // Selma pflegt am nächsten Arbeitstag mit dem bisherigen Wert, obwohl die Hofleitung die Ruhige Hand hat.
        Yes(v.Engage("selma",Contract.Vollzeit));  // ↳ Tierwirtin mit allen Stallaufgaben.
        int cared=-1,after=-1;  // ↳ Wohlbefinden vor und nach ihrer Pflege.
        for(int d=0;d<10&&after<0;d++){  // ↳ Bis zu zehn Tage, bis sie an einem Arbeitstag pflegt.
            Yes(v.Finish());  // ↳ Nächster Morgen.
            for(int i=0;i<2000&&v.F.Minutes<1020&&after<0;i++){  // ↳ Durch den Tag bis zum Abend.
                var f=v.S.Flocks.Single();int was=f.Joy;bool open=!f.Cared;  // ↳ Stand vor dem Schritt.
                v.Advance(1);  // ↳ Eine Spielminute.
                if(open&&v.S.Flocks.Single() is {Cared:true} now){cared=was;after=now.Joy;}  // ↳ Ihre Pflege in diesem Schritt.
            }  // ↳ Ende des Tages
            for(int i=0;i<2000&&(v.Busy||v.F.Minutes<1020);i++)v.Advance(1);  // ↳ Bis zum Abend und bis alle Arbeit ruht.
        }  // ↳ Ende der Tage
        Check(after>=0&&cared+8<=100&&after==cared+8&&v.Player.Jobs.Count==0&&v.Knack("ruhe"),$"Personal pflegt mit 8 · {cared} → {after}");  // ↳ Personal unverändert.
        // Eingespielte Küche: dieselbe Arbeit an derselben Stelle, einmal ohne und einmal mit Küche Stufe 3.
        var k=Valley.Create(263);k.F.Money=5000;  // ↳ Zweiter Hof für die Küche.
        Yes(k.Build("kitchen",new(-7,6)));  // ↳ Hofküche.
        int kitchen=k.S.Sites.First(s=>s.Kind=="kitchen"&&s.Owner==0).Id;  // ↳ Standort der Küche.
        Stock(k,"berry",4);  // ↳ Beeren mit Charge.
        var start2=Reload(k);  // ↳ Gemeinsamer Ausgangsstand.
        double Cook(Valley c){double t=c.F.Played;Work(c,c.Prepare(kitchen,"jam",1));return (c.F.Played-t)*Valley.ClockRate;}  // ↳ Spielminuten für einen Einkochauftrag.
        var slow=Reload(start2);var fast=Reload(start2);  // ↳ Zwei gleiche Höfe.
        Reach(fast,"kueche",3,"jar");  // ↳ Küche Stufe 3 mit Kniff.
        var pot=new TaskOrder("cook",fast.Home.Door);  // ↳ Ein Einkochgang.
        double r0=Rate(slow,"cook"),r1=Rate(fast,"cook"),a=Cook(slow),b=Cook(fast);  // ↳ Tempo und gemessene Dauer.
        double saved=Valley.Length(pot)/r0*(1-r0/r1);  // ↳ Erwartete Ersparnis allein am Herd.
        Check(fast.Knack("einkochen")&&Near(r1/r0,1.21)&&Math.Abs(a-b-saved)<=.1,$"Eingespielte Küche · {a:0.00} → {b:0.00} min, erwartet {saved:0.00} weniger");  // ↳ Die Uhr zeigt die Ersparnis.
        // Handel und Teich: Kniff zusätzlich zur Stufe, nur bei den genannten Handgriffen.
        var t=Reload(fast);  // ↳ Hof mit Küche Stufe 3.
        Reach(t,"handel",3,"sell");Reach(t,"tiere",5,"fish_feed");  // ↳ Handel 3, Tierhaltung 5.
        Check(t.Knack("uebergabe")&&t.Knack("teich")&&t.Knack("ruhe")&&Near(Ratio(t,"sell"),1.21)&&Near(Ratio(t,"load"),1.21)&&Near(Ratio(t,"return"),1.06)&&  // ↳ Übergabe 15 % zusätzlich.
            Near(Ratio(t,"fish_catch"),1.25)&&Near(Ratio(t,"hen_feed"),1.10)&&Near(Ratio(t,"cook"),1.21)&&Near(Ratio(t,"jar"),1.06),"Kniffe im Handel und am Teich");  // ↳ Teich 25 %, Stall 10 %.
        Console.WriteLine(FormattableString.Invariant($"OK FREISCHALTUNGEN · Ruhige Hand {start} → {start+8} ohne, {joy} → {joy+12} mit, Selma weiter +8 ({cared} → {after}) · Einkochen {a:0.00} → {b:0.00} min · Übergabe und Teich je +15 % zur Stufe"));  // ↳ Ergebnis der Kniffe.
    }  // ↳ Ende von Knacks

    // Freischaltungen über den Rang: Meldung mit Grund, die Rangmeldung zuerst. Ältere Höfe beginnen leise.
    static void Ranks(){  // ↳ Prüft den Weg über die Hofchronik.
        var r=Valley.Create(263);r.BeginObserving();  // ↳ Neuer Hof.
        Dig(r,0);r.Observe();  // ↳ Erste Arbeit.
        // Auszeichnungen nur im Speicher, damit der Rang ohne lange Spielzeit erreicht ist. Dieser Hof wird nicht gespeichert.
        int points=0;  // ↳ Summe des Ansehens.
        foreach(var h in HonourBook.All.Where(h=>h.Tier==0).OrderByDescending(h=>h.Points).ThenBy(h=>h.Id,StringComparer.Ordinal)){  // ↳ Erste Stufen mit viel Ansehen.
            if(points>=HonourBook.Ranks[1].Points)break;  // ↳ Rang Bekannter Garten erreicht.
            r.Annals.Honours.Add(new(h.Id,r.F.Day,1));points+=h.Points;  // ↳ Auszeichnung eintragen.
        }  // ↳ Ende der Auszeichnungen
        Check(r.Standing().Rank==1&&Unlock(r,"schwerpunkt1").Open,"Rang im Speicher");  // ↳ Rang 1 öffnet den ersten Schwerpunkt.
        Dig(r,2);r.Observe();  // ↳ Die nächste Arbeit löst den Vergleich aus.
        var news=News(r);var all=r.Notices.ToList();  // ↳ Meldungen, die jüngste zuerst.
        int rank=all.FindIndex(n=>n.Text.StartsWith("Neuer Rang · Bekannter Garten · ")),opened=all.FindIndex(n=>n.Path=="skills");  // ↳ Stellen in der Liste.
        Check(news.Length==1&&news[0].Text=="Freigeschaltet · Erster Schwerpunkt · Ein Platz für einen Schwerpunkt des Hofs. Für dessen Erzeugnisse zahlen Haushalte 2 % mehr. Grund: Rang Bekannter Garten. Zu finden unter Hofchronik › Schwerpunkte."&&  // ↳ Grund ist der Rang.
            rank>=0&&rank<opened&&r.FocusPlaces==1,"Rang öffnet den Schwerpunkt · "+string.Join(" | ",news.Select(n=>n.Text)));  // ↳ Die Rangmeldung steht vorn.
        var next=Unlock(r,"schwerpunkt2");  // ↳ Nächster Platz über den Rang.
        Check(Unlock(r,"schwerpunkt1") is {Open:true,Day:var day}&&day==r.F.Day&&next is {Open:false,Need:"Rang Angesehener Betrieb"}&&  // ↳ Übersicht mit Tag und Voraussetzung.
            Near(next.Progress,(double)points/HonourBook.Ranks[3].Points)&&Unlock(r,"ruhe") is {Open:false,Need:"Tierhaltung Stufe 3",Progress:0},"Übersicht nach Rang");  // ↳ Fortschritt zum Rang.
        // Ein älterer Hof mit Rang Bekannter Garten: der Schwerpunkt gilt als bekannt, die erste Arbeit legt das Buch an.
        var old=Fixture("Schaugarten029.bloomtal");  // ↳ Spielstand von Tag 74 ohne Fertigkeiten.
        byte[] raw=ValleyStore.Encode(old);old.BeginObserving();  // ↳ Laden wie im Spiel.
        Check(old.S.Skills==null&&old.Standing().Rank==1&&Unlock(old,"schwerpunkt1").Open&&!Unlock(old,"auslese4").Open&&raw.SequenceEqual(ValleyStore.Encode(old)),"Älterer Hof unverändert");  // ↳ Laden schreibt nichts.
        var (bed,act)=old.S.Sites.Where(s=>s.Grows).Select(s=>(s,old.ActionsAt(s.Id).FirstOrDefault(a=>a.Ready&&SkillBook.FieldOf(a.Key)?.Key=="garten")))  // ↳ Ein Beet mit möglicher Gartenarbeit.
            .First(x=>x.Item2!=null);  // ↳ Ernten, Gießen oder Jäten, was die Vorschau zuerst anbietet.
        Work(old,old.Perform(bed.Id,act!.Key));old.Observe();  // ↳ Erste gezählte Arbeit nach dem Laden.
        Check(old.S.Skills is {Since:var since}&&since==old.F.Day&&old.SkillPoints("garten")==1&&News(old).Length==0,"Älterer Hof beginnt leise");  // ↳ Keine Meldung für den schon offenen Schwerpunkt.
        Console.WriteLine($"OK FREISCHALTUNG ÜBER DEN RANG · Erster Schwerpunkt mit Grund Rang Bekannter Garten, Rangmeldung zuerst · Übersicht mit Tag und {next.Progress*100:0} % auf dem Weg zum nächsten Platz · älterer Hof von Tag {old.F.Day} beginnt leise");  // ↳ Ergebnis des Rangwegs.
    }  // ↳ Ende von Ranks

    // Ein manipuliertes Fertigkeitsbuch wird beim Speichern und Laden abgewiesen.
    static int Reject(Valley v,string what,Action<SkillBook> damage,string reason="Fertigkeiten"){  // ↳ Liefert 1 für die Zählung, der Grund steht in der Meldung.
        var w=Reload(v);damage(w.S.Skills!);  // ↳ Beschädigte Kopie.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den Stand.
        catch(InvalidDataException e){Check(e.Message.Contains(reason),what+" · aus anderem Grund abgewiesen · "+e.Message);return 1;}  // ↳ Richtiger Grund.
        throw new InvalidOperationException("Fertigkeiten · Manipulation angenommen · "+what);  // ↳ Darf nicht passieren.
    }  // ↳ Ende von Reject
    static void Tampering(Valley v){  // ↳ Zwölf Fälschungen am Hof aus dem Wachstum.
        Yes(v.Finish());Yes(v.Finish());  // ↳ Zwei Tage später, damit Daten vor dem Beginn möglich sind.
        v=Reload(v);int day=v.F.Day;  // ↳ Heute.
        int n=Reject(v,"Unbekanntes Fach",b=>b.Points["zauber"]=5)  // ↳ Schlüssel außerhalb des Katalogs.
            +Reject(v,"Negative Erfahrung",b=>b.Points["garten"]=-1)  // ↳ Unter null.
            +Reject(v,"Über der Obergrenze",b=>b.Points["garten"]=SkillBook.Ceiling+1)  // ↳ Über der Obergrenze.
            +Reject(v,"Stufe in der Zukunft",b=>b.Reached["garten"][4]=day+1)  // ↳ Nach heute.
            +Reject(v,"Stufe vor dem Beginn",b=>b.Since=day)  // ↳ Stufen vor dem Zählbeginn.
            +Reject(v,"Rückschritt im Datum",b=>b.Reached["garten"]=[day,1,1,1,1])  // ↳ Stufe 2 vor Stufe 1.
            +Reject(v,"Sechs Stufen",b=>b.Reached["garten"]=[1,1,1,1,1,1])  // ↳ Mehr als fünf.
            +Reject(v,"Leere Stufenliste",b=>b.Reached["garten"]=[])  // ↳ Ein Eintrag ohne Stufe.
            +Reject(v,"Stufe ohne Erfahrung",b=>b.Reached["kueche"]=[1])  // ↳ Fach ohne Punkte.
            +Reject(v,"Beginn in der Zukunft",b=>b.Since=day+1)  // ↳ Nach heute.
            +Reject(v,"Beginn vor Tag 1",b=>b.Since=0)  // ↳ Vor dem ersten Tag.
            +Reject(v,"Fehlende Erfahrung",b=>b.Points=null!);  // ↳ Unvollständiger Datensatz.
        Check(ValleyStore.Encode(Reload(v)).Length>0,"Unbeschädigter Hof");  // ↳ Das Original bleibt gültig.
        Console.WriteLine($"OK FERTIGKEITEN IM SPIELSTAND · Speichern und Laden byte-gleich · {n} Manipulationen abgewiesen, das Original bleibt gültig");  // ↳ Ergebnis der Speicherproben.
    }  // ↳ Ende von Tampering

    // Hausrezepte (BP-070.08): Für Proben anderer Pakete, die jedes Rezept einmal einkochen.
    internal static void Learn(Valley v,string recipe){  // ↳ Hebt die Küche bis zur Stufe eines Hausrezepts, sonst nichts.
        if(SkillBook.RecipeLock(recipe) is {} u&&!v.RecipeOpen(recipe))Gain(v,"jar",SkillBook.Need[u.Level]-v.SkillPoints(u.Field));  // ↳ Dieselbe Buchung wie nach jedem abgeholten Glas.
    }  // ↳ Ende von Learn
    // Zwetschgenröster ab Küche Stufe 2, Quittenbrot ab Stufe 4. Grundrezepte, Regeln und die Wahl der Charge bleiben wie bisher.
    static void HouseRecipes(){  // ↳ Sperre, Freischaltung, Einkochen, Verkauf und Spielstand.
        var locks=SkillBook.Unlocks.Where(u=>SkillBook.RecipeLock(u.Key)!=null).ToArray();  // ↳ Alle Hausrezepte der Übersicht.
        Check(locks.Select(u=>(u.Key,u.Level)).SequenceEqual(new[]{("zwetschgenroester",2),("quittenbrot",4)})&&  // ↳ Zwei Rezepte mit ihren Stufen.
            locks.All(u=>Valley.Content.Recipe(u.Key)&&Valley.Library.Recipes.ContainsKey(u.Key)&&u.Rank==0)&&  // ↳ Jedes ist ein Rezept im Katalog und hängt nicht am Rang.
            SkillBook.RecipeLock("einkochen")==null&&SkillBook.RecipeLock("pflaumenmus")==null&&SkillBook.RecipeLock("quittengelee")==null,"Hausrezepte im Katalog");  // ↳ Kniff und Grundrezepte sind keine Hausrezepte.
        var v=Valley.Create(263);v.F.Money=500;Yes(v.Build("kitchen",new(4,3)));int stove=v.S.Workshops.Single().Id;v.BeginObserving();  // ↳ Hof mit eigener Einkochküche wie in den Inhaltsproben.
        var r=Valley.Library.Recipes["zwetschgenroester"];var c=r.Cooking!;  // ↳ Hausrezept aus dem Katalog.
        v.F.Bag["plum"][1]=c.Count;var lot=new Lot(v.F.Next++,"plum",1,c.Count,v.F.Day,v.F.Day+9){Cultivar=c.Preferred};v.S.Lots.Add(lot);  // ↳ Drei Zwetschgen der Güte 1 am Haus.
        Yes(v.BuyPacks(r.Pack,2));  // ↳ Gläser für Röster oder Mus.
        string block=v.CheckCooking(stove,"zwetschgenroester",1).Block;  // ↳ Grund vor der Stufe.
        Check(block=="Hausrezept · Du lernst es mit Küche Stufe 2 (geübt). Bisher Stufe 0."&&!v.Prepare(stove,"zwetschgenroester",1).Ok&&v.Player.Jobs.Count==0,"Vor Stufe 2 gesperrt · "+block);  // ↳ Nichts wird vorgemerkt.
        Check(v.CheckCooking(stove,"pflaumenmus",1).Block==""&&v.CompareLot(lot.Id).Cook?.Recipe=="pflaumenmus","Grundrezept offen");  // ↳ Mus geht wie bisher, die Charge bietet das Mus an.
        var sneak=new TaskOrder("cook",v.By(stove)!.Door,stove,"zwetschgenroester",1);  // ↳ Auftrag am Bildschirm vorbei.
        Check(!v.ValidKitchen(sneak),"Auftrag vor Stufe 2 ungültig");  // ↳ Auch ein eingeschobener Auftrag kocht nichts.
        Below(v,"kueche",2,"jar");v.Observe();  // ↳ Eine Einheit vor Stufe 2.
        Check(!v.RecipeOpen("zwetschgenroester")&&v.CheckCooking(stove,"zwetschgenroester",1).Block.EndsWith("Bisher Stufe 1."),"Eine Einheit vor Stufe 2");  // ↳ Der Stand wird genannt.
        Gain(v,"jar",1);Work(v,v.Order("walk",v.Home.Door));v.Observe();  // ↳ Die letzte Einheit, danach ein Weg, damit der Blick einen neuen Stand sieht.
        var news=News(v);  // ↳ Meldungen, die jüngste zuerst.
        Check(v.RecipeOpen("zwetschgenroester")&&!v.RecipeOpen("quittenbrot")&&Unlock(v,"zwetschgenroester") is {Open:true} open&&open.Day==v.F.Day&&  // ↳ Röster offen, Quittenbrot noch nicht.
            news.Any(n=>n.Text.StartsWith("Freigeschaltet · Hausrezept Zwetschgenröster · ")&&n.Text.Contains("Grund: Küche Stufe 2")),"Freischaltung gemeldet · "+string.Join(" | ",news.Select(n=>n.Text)));  // ↳ Mit Grund.
        Check(v.CheckCooking(stove,"zwetschgenroester",1).Block==""&&v.ValidKitchen(sneak)&&v.CompareLot(lot.Id).Cook?.Recipe=="pflaumenmus","Ab Stufe 2 offen");  // ↳ Die Charge bleibt beim bisherigen Rezept.
        decimal start=v.F.Money;Work(v,v.Prepare(stove,"zwetschgenroester",1));v=Reload(v);  // ↳ Ansetzen, speichern, laden.
        Check(v.F.Money==start-c.Cost&&v.F.Kitchen.Single().K=="zwetschgenroester"&&v.S.Lots.All(l=>l.K!="plum"),"Ansatz");  // ↳ Zutaten und Kosten wie bei jedem Rezept.
        int cooked=Reject(v,"Röster ohne Küchenstufe",b=>{b.Points["kueche"]=SkillBook.Need[1];b.Reached["kueche"]=b.Reached["kueche"][..1];},"Küche");  // ↳ Ein Topf verlangt die Stufe.
        for(int i=0;i<c.Nights;i++)Yes(v.Finish());  // ↳ Eine Nacht am Herd.
        Work(v,v.FetchJar(stove,v.F.Kitchen.Single().Id));v=Reload(v);  // ↳ Glas abholen.
        var jar=v.S.Lots.Single(l=>l.K=="zwetschgenroester");  // ↳ Das neue Glas im Lager.
        var sale=v.Offer(v.Market.Id,"zwetschgenroester",jar.Q,1)!;decimal cash=v.F.Money;Work(v,v.Ship(sale));v=Reload(v);  // ↳ Verkauf wie jedes Glas.
        Check(jar.Cultivar==c.Preferred&&v.F.Money==cash+sale.Price&&v.F.Amount("zwetschgenroester")==0,"Glas und Verkauf");  // ↳ Sorte bleibt am Glas, Geld kommt an.
        Reach(v,"kueche",3,"jar");v.Observe();  // ↳ Stufe 3: Quittenbrot bleibt gesperrt.
        Check(!v.RecipeOpen("quittenbrot")&&v.CheckCooking(stove,"quittenbrot",1).Block=="Hausrezept · Du lernst es mit Küche Stufe 4 (Fachkraft). Bisher Stufe 3.","Quittenbrot vor Stufe 4");  // ↳ Grund mit Stand.
        Reach(v,"kueche",4,"jar");Work(v,v.Order("walk",v.Home.Door));v.Observe();  // ↳ Stufe 4, danach ein Weg für den neuen Stand.
        Check(v.RecipeOpen("quittenbrot")&&News(v).Any(n=>n.Text.StartsWith("Freigeschaltet · Hausrezept Quittenbrot · ")),"Quittenbrot ab Stufe 4");  // ↳ Gemeldet und offen.
        Console.WriteLine($"OK HAUSREZEPTE · Zwetschgenröster ab Küche Stufe 2, Quittenbrot ab Stufe 4 · vorher Grund mit Stand, kein Auftrag und Mus wie bisher · danach Ansatz, Glas mit Sorte und Verkauf für {Euro.Show(sale.Price)} · {cooked} Topf ohne Stufe beim Speichern abgewiesen");  // ↳ Ergebnis.
    }  // ↳ Ende von HouseRecipes

    public static void Run(){  // ↳ Alle Proben dieses Pakets.
        Catalogue();  // ↳ Katalog.
        Tampering(Growth());  // ↳ Wachstum, dann Fälschungen am selben Hof.
        Forays();  // ↳ Streifzüge ins Umland im Fach ihres Orts.
        Knacks();  // ↳ Wirkung der Kniffe.
        Ranks();  // ↳ Weg über den Rang und ältere Höfe.
        HouseRecipes();  // ↳ Hausrezepte über die Küchenstufe.
    }  // ↳ Ende von Run
}  // ↳ Ende von SkillTests
