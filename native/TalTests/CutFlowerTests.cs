using Bloom;  // ↳ Prüft die Rückgaben der Spielhandlungen.
using Tal;  // ↳ Rosen und Lilien laufen im selben Spielkern wie Lavendel und Sonnenblume.

// BP-035.04: Rosen, Lilien, Zinnien und Schmuckkörbchen als Schnittblumen. Vom Beet über die Floristik bis zum Hofstand
// und zur Terrassenvase gelten dieselben Wege, Buchungen und Ladeprüfungen wie für die beiden ersten Blumen.
static class CutFlowerTests  // ↳ Kurzlauf Tal.Tests --schnittblumen
{  // ↳ Jede Probe beginnt mit einem eigenen Hof.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Schnittblumen · "+detail);}  // ↳ Ordnet einen Fehler dem geprüften Schritt zu.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Gibt bei einem gesperrten Auftrag den Spielgrund aus.
    static Valley Read(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Jeder Zwischenstand muss Byte für Byte gleich geladen werden.
    static void Until(Valley v,Func<bool> done){  // ↳ Wege und Handgriffe laufen in Spielminuten.
        for(int i=0;i<6000&&!done();i++)v.Advance(.05/Valley.ClockRate);  // ↳ Höchstens fünf Spielstunden für einen kurzen Hofweg.
        Check(done(),"Arbeit unvollständig · "+v.Message);  // ↳ Ein hängender Weg gilt nicht als Erfolg.
    }  // ↳ Ende des begrenzten Vorlaufs.
    static Valley Wait(Valley v){Until(v,()=>!v.Busy&&v.Player.Next==null);return Read(v);}  // ↳ Erst den ruhenden Hof weiter prüfen.

    // Atlas, Käufer, Dorfschau, Beetberatung und Kühlung kennen beide neuen Arten.
    static void Catalogue(){  // ↳ Stammdaten ohne Spielhandlung.
        var atlas=Valley.Atlas;  // ↳ Pflanzenkatalog mit Arten und Anbauprofilen.
        var blooms=atlas.Profiles.Values.Where(p=>p.Use=="Blüte").Select(p=>p.Key).Append(Valley.Wildflower).Order(StringComparer.Ordinal);  // ↳ Alle Kulturen, die man für die Blüte anbaut, und die Wiesenblumen.
        Check(blooms.SequenceEqual(Valley.CutFlowers.Order(StringComparer.Ordinal)),"Jede Blütenkultur ist eine Schnittblume");  // ↳ Eine neue Blütenkultur braucht zuerst ihre Formen.
        var rose=atlas.Profiles["rose"];var lily=atlas.Profiles["lily"];  // ↳ Beide Profile tragen eigene Anbauwerte.
        Check(rose.Added&&lily.Added&&rose.Good!.Cycles==4&&lily.Good!.Cycles==1,"Schnittfolge");  // ↳ Rosen treiben nach dem Schnitt neu aus, Lilien blühen einmal.
        Check(atlas.Names["FL-162"] is {Name:"Rose",Rank:"Hybride"} r&&r.Taxon.Latin=="Rosa × hybrida"&&  // ↳ Die Rose meint die Gartenrose.
            atlas.Names[lily.Ref] is {Name:"Lilie",Rank:"Art"} l&&l.Taxon.Latin=="Lilium candidum"&&  // ↳ Die Lilie meint die Madonnenlilie.
            atlas.Names["FL-074"].Taxon.Latin=="Rosa","Arten");  // ↳ Die Hagebutte bleibt bei der Gattung.
        var market=Valley.Content.Buyers["market"];  // ↳ Lotte sucht am Markt Blumen für einen Strauß.
        Check(market.Wants.Contains("rose")&&market.Wants.Contains("lily")&&Valley.Content.Goods["rose"] is {Name:"Rose",WeeklyDemand:true}&&
            Valley.Content.Goods["lily"] is {Name:"Lilie",WeeklyDemand:true},"Nachfrage am Markt");  // ↳ Beide Blumen haben eine Wochennachfrage.
        Check(ShowBook.ClassOf("rose")!.Key=="kraut"&&ShowBook.ClassOf("lily")!.Key=="kraut"&&ShowBook.ClassOf(Valley.Wildflower)!.Key=="kraut","Dorfschau");  // ↳ Klasse „Kräuter und Blüten“.
        Check(market.Wants.Contains(Valley.Wildflower)&&Valley.Content.Goods[Valley.Wildflower] is {Name:"Wiesenblumen",WeeklyDemand:true,Yield:Valley.WildflowerStems}&&
            Valley.Produce(Valley.Wildflower)&&!Valley.Content.Crop(Valley.Wildflower)&&Valley.ShelfLife(Valley.Wildflower)==4,"Wiesenblumen ohne Beet und Saat");  // ↳ Eine eigene Ware aus der Wiese.
        Check(atlas.Names["FL-120"] is {Name:"Löwenzahn",Rank:"Art"} d&&d.Taxon.Latin=="Taraxacum officinale","Löwenzahn als Art");  // ↳ BP-046.07: der Gewöhnliche Löwenzahn der Wiese.
        var zinnia=atlas.Profiles["zinnia"];var cosmos=atlas.Profiles["cosmos"];  // ↳ Zwei Korbblütler für den Sommerstrauß.
        Check(zinnia.Added&&cosmos.Added&&zinnia.Ref=="FL-335"&&cosmos.Ref=="FL-332"&&zinnia.Good!.Cycles==3&&cosmos.Good!.Cycles==4&&
            atlas.Names["FL-335"] is {Name:"Zinnie",Rank:"Art"} z&&z.Taxon.Latin=="Zinnia elegans"&&
            atlas.Names["FL-332"] is {Name:"Schmuckkörbchen",Rank:"Art"} c&&c.Taxon.Latin=="Cosmos bipinnatus","Zinnie und Schmuckkörbchen");  // ↳ Beide Arten standen schon mit Beleg im Pflanzenbuch.
        Check(market.Wants.Contains("zinnia")&&market.Wants.Contains("cosmos")&&Valley.Content.Goods["zinnia"] is {Name:"Zinnie",WeeklyDemand:true}&&
            Valley.Content.Goods["cosmos"] is {Name:"Schmuckkörbchen",WeeklyDemand:true}&&ShowBook.ClassOf("zinnia")!.Key=="kraut"&&ShowBook.ClassOf("cosmos")!.Key=="kraut"&&
            Valley.ShelfLife("zinnia")==7&&Valley.ShelfLife("cosmos")==5,"Sommerblumen am Markt und an der Dorfschau");  // ↳ Wochennachfrage, Schauklasse und Vasenfrist.
        var v=Valley.Create(263);FarmFixtures.Stock(v,"rose",1);FarmFixtures.Stock(v,"lily",1);  // ↳ Je eine Charge aus dem Hauslager.
        Check(v.S.Lots.All(x=>Valley.ExtraLimit(x)==Math.Min(10,Valley.ShelfLife(x.K)))&&Valley.ShelfLife("rose")==6&&Valley.ShelfLife("lily")==8,"Kühlung");  // ↳ Die Kühlzelle verlängert die Vasenfrist wie bei Gemüse.
        Check(v.PlanBouquet("tomato",1,out var why)==null&&why.Contains("Rosen")&&why.Contains("Lilien")&&why.Contains("Zinnien")&&why.Contains("Schmuckkörbchen"),"Hinweis nennt alle Blumen");  // ↳ Eine Tomate bindet keinen Strauß.
    }  // ↳ Ende der Stammdaten.

    // Vom Beet bis zum Hofstand: drei Schnitte Rosen derselben Güte binden und als Strauß verkaufen.
    static void Roses(){  // ↳ Rosen aus eigener Ernte.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Kasse für Stand, Jungpflanzen und Pflege.
        Yes(v.Build("stand",new(0,5)));  // ↳ Eigener Hofstand für den Straußverkauf.
        var at=new Cell(0,0);  // ↳ Ein freies Wiesenbeet.
        Yes(v.Order("hoe",at));v=Wait(v);  // ↳ Beet anlegen.
        int portions=Planting.For(Valley.Content.Goods["rose"]).Portions;  // ↳ Jungpflanzen für das normale Muster.
        Yes(v.Buy("rose",portions));Yes(v.Order("sow",at,"rose"));v=Wait(v);  // ↳ Rosen setzen.
        var bed=v.F.Find(v.At(at)!.Id)!;  // ↳ Das bepflanzte Beet.
        var consult=v.ConsultBed(v.At(at)!.Id)!;  // ↳ Beetberatung am Rosenbeet.
        Check(consult.Interpret("Sind die Lilien schon offen?")==BedTopic.OtherCrop&&consult.Interpret("Brauchen die Rosen Wasser?")!=BedTopic.OtherCrop&&
            consult.Interpret("Brauchen die Edelrosen Wasser?")!=BedTopic.OtherCrop,"Beetberatung");  // ↳ Die Lilie ist eine andere Pflanze, Rosen und Edelrosen gehören zum Beet.
        int cuts=0;  // ↳ Zählt die Schnitte.
        for(int day=0;day<20&&cuts<3;day++){  // ↳ Höchstens zwanzig Tage bis zum dritten Schnitt.
            bed=v.F.Find(v.At(at)!.Id)!;  // ↳ Nach jedem Laden das aktuelle Beet verwenden.
            if(bed.Ready){Yes(v.Order("harvest",at));v=Wait(v);cuts++;continue;}  // ↳ Reife Stiele schneiden.
            if(!bed.Feed){Yes(v.Buy("compost"));Yes(v.Order("feed",at));v=Wait(v);}  // ↳ Rosen zehren stark: Kompost zur Pflanzung und nach jedem Schnitt.
            if(bed.Weed){Yes(v.Order("weed",at));v=Wait(v);}  // ↳ Unkraut entfernen.
            if(v.S.Water.Need(bed)>0){Yes(v.Order("water",at));v=Wait(v);}  // ↳ Gießen nach Bedarf.
            Yes(v.Finish());v=Read(v);  // ↳ Tagesabschluss mit Laden.
        }  // ↳ Ende der Pflege.
        var lots=v.S.Lots.Where(l=>l.K=="rose").ToArray();  // ↳ Drei Ernteschnitte im Haus.
        Check(cuts==3&&lots.Length==3&&lots.All(l=>l.Store==0&&l.Until==l.Day+5)&&lots.All(l=>l.Q==2),"Drei Schnitte in Premium · "+string.Join(",",lots.Select(l=>$"{l.Day}/{l.Q}")));  // ↳ Jede Charge hält sechs Tage.
        Check(v.F.Find(v.At(at)!.Id)!.Crop=="rose","Beet treibt weiter");  // ↳ Nach drei von vier Schnitten bleibt die Pflanzung stehen.
        int grade=lots[0].Q;  // ↳ Güte der eigenen Ernte.
        var plan=v.PlanBouquet("rose",grade,out var reason)??throw new InvalidOperationException(reason);  // ↳ Die zuerst fälligen Stiele.
        Check(plan.Stems().SequenceEqual(lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).Select(l=>l.Id)),"Alle drei Schnitte im Strauß");  // ↳ Ältester Schnitt zuerst.
        Yes(v.TieBouquet(plan));v=Wait(v);  // ↳ Am Haus binden.
        Check(v.S.Bouquet is {K:"rose",Phase:BouquetPhase.Bound}&&v.FreeForSale("rose",grade)==0,"Gebunden");  // ↳ Die Stiele sind reserviert.
        int stand=v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;  // ↳ Eigener Hofstand.
        var offer=v.BouquetOffer(stand)??throw new InvalidOperationException("Kein Angebot für den Rosenstrauß");  // ↳ Ein Haushalt bietet für den ganzen Strauß.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Verkauf.
        Check(offer.Units==Bouquet.Size&&offer.K=="rose","Angebot über drei Stiele");  // ↳ Der Strauß wird ganz verkauft.
        Yes(v.SellBouquet(v.S.Bouquet!,offer));v=Wait(v);  // ↳ Die Figur bringt den Strauß zum Stand.
        Check(v.F.Money==cash+offer.Price&&v.S.Bouquet==null&&!v.S.Lots.Any(l=>l.K=="rose"),"Rosenstrauß verkauft · "+Euro.Show(offer.Price));  // ↳ Genau eine Zahlung, keine Stiele übrig.
        Console.WriteLine($"OK ROSEN · Beet mit {portions} Portion Jungpflanzen, Beetberatung, Kompost zu jedem Schnitt, drei Schnitte in Premium zu je sechs Tagen, Strauß gebunden und am Hofstand für {Euro.Show(offer.Price)} verkauft, jeder Schritt geladen");  // ↳ Kennzeichnet die abgeschlossene Probe.
    }  // ↳ Ende der Rosenprobe.

    // Zinnien und Schmuckkörbchen aus eigener Aussaat: Zinnien bis zum dritten und letzten Schnitt, danach ist das Beet frei,
    // drei Stiele derselben Güte gehen als Strauß an den Hofstand. Das Schmuckkörbchen bis zum ersten Schnitt mit Beetberatung.
    static void SummerFlowers(){  // ↳ Zwei Beete nebeneinander.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Kasse für Stand und Saat.
        Yes(v.Build("stand",new(0,5)));  // ↳ Eigener Hofstand für den Straußverkauf.
        var beds=new[]{(Cell:new Cell(0,0),Key:"zinnia"),(Cell:new Cell(3,0),Key:"cosmos")};  // ↳ Zwei freie Wiesenbeete.
        foreach(var (cell,key) in beds){  // ↳ Beet anlegen und säen.
            Yes(v.Order("hoe",cell));v=Wait(v);  // ↳ Beet anlegen.
            Yes(v.Buy(key,Planting.For(Valley.Content.Goods[key]).Portions));Yes(v.Order("sow",cell,key));v=Wait(v);  // ↳ Saat für das normale Muster.
        }  // ↳ Ende der Aussaat.
        var consult=v.ConsultBed(v.At(beds[1].Cell)!.Id)!;  // ↳ Beetberatung am Schmuckkörbchenbeet.
        Check(consult.Interpret("Sind die Zinnien schon offen?")==BedTopic.OtherCrop&&consult.Interpret("Brauchen die Schmuckkörbchen Wasser?")!=BedTopic.OtherCrop&&
            consult.Interpret("Blüht die Kosmee schon?")!=BedTopic.OtherCrop,"Beetberatung");  // ↳ Die Zinnie ist eine andere Pflanze, Schmuckkörbchen und Kosmee gehören zum Beet.
        var cuts=new int[2];Lot[] cosmos=[];  // ↳ Schnitte je Beet und die erste Ernte des Schmuckkörbchens, bevor sie welkt.
        for(int day=0;day<24&&(cuts[0]<3||cuts[1]<1);day++){  // ↳ Höchstens 24 Tage bis zum letzten Zinnienschnitt.
            for(int b=0;b<2;b++){  // ↳ Beide Beete pflegen.
                var bed=v.F.Find(v.At(beds[b].Cell)!.Id)!;  // ↳ Nach jedem Laden das aktuelle Beet verwenden.
                if(bed.Crop==""||b==1&&cuts[1]>=1)continue;  // ↳ Ein geräumtes Beet braucht keine Pflege, das Schmuckkörbchen nur bis zum ersten Schnitt.
                if(bed.Ready){Yes(v.Order("harvest",beds[b].Cell));v=Wait(v);cuts[b]++;if(b==1)cosmos=[..v.S.Lots.Where(l=>l.K=="cosmos")];continue;}  // ↳ Reife Stiele schneiden, die Charge des Schmuckkörbchens gleich festhalten.
                if(bed.Weed){Yes(v.Order("weed",beds[b].Cell));v=Wait(v);}  // ↳ Unkraut entfernen.
                if(v.S.Water.Need(bed)>0){Yes(v.Order("water",beds[b].Cell));v=Wait(v);}  // ↳ Gießen nach Bedarf.
            }  // ↳ Ende der Beete.
            Yes(v.Finish());v=Read(v);  // ↳ Tagesabschluss mit Laden.
        }  // ↳ Ende der Pflege.
        var zinnias=v.S.Lots.Where(l=>l.K=="zinnia").ToArray();  // ↳ Geerntete Zinnien.
        Check(cuts[0]==3&&zinnias.Length==3&&zinnias.All(l=>l.N==2&&l.Until==l.Day+6)&&v.F.Find(v.At(beds[0].Cell)!.Id)!.Crop=="","Drei Zinnienschnitte, danach frei · "+string.Join(",",zinnias.Select(l=>$"{l.Day}/{l.Q}/{l.N}")));  // ↳ Zwei Stiele je Schnitt, sieben Tage Vasenfrist, der dritte Schnitt räumt das Beet.
        Check(cuts[1]==1&&cosmos.Length==1&&cosmos[0] is {N:2} first&&first.Until==first.Day+4&&v.F.Find(v.At(beds[1].Cell)!.Id)!.Crop=="cosmos","Schmuckkörbchen treibt weiter · "+string.Join(",",cosmos.Select(l=>$"{l.Day}/{l.Until}/{l.N}")));  // ↳ Fünf Tage Vasenfrist, nach dem ersten von vier Schnitten bleibt die Aussaat stehen.
        int grade=new[]{2,1,0}.FirstOrDefault(q=>v.FreeForSale("zinnia",q)>=Bouquet.Size,-1);  // ↳ Beste Güte mit drei freien Stielen.
        Check(grade>=0,"Drei Zinnien derselben Güte");  // ↳ Sechs Stiele reichen für einen Strauß.
        var plan=v.PlanBouquet("zinnia",grade,out var reason)??throw new InvalidOperationException(reason);  // ↳ Die zuerst fälligen Stiele.
        Yes(v.TieBouquet(plan));v=Wait(v);  // ↳ Am Haus binden.
        int stand=v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;  // ↳ Eigener Hofstand.
        var offer=v.BouquetOffer(stand)??throw new InvalidOperationException("Kein Angebot für den Zinnienstrauß");  // ↳ Ein Haushalt bietet für den ganzen Strauß.
        decimal cash=v.F.Money;int left=v.S.Lots.Where(l=>l.K=="zinnia").Sum(l=>l.N);  // ↳ Kasse und Stiele vor dem Verkauf.
        Check(offer.Units==Bouquet.Size&&offer.K=="zinnia","Angebot über drei Stiele");  // ↳ Der Strauß wird ganz verkauft.
        Yes(v.SellBouquet(v.S.Bouquet!,offer));v=Wait(v);  // ↳ Die Figur bringt den Strauß zum Stand.
        Check(v.F.Money==cash+offer.Price&&v.S.Bouquet==null&&v.S.Lots.Where(l=>l.K=="zinnia").Sum(l=>l.N)==left-Bouquet.Size,"Zinnienstrauß verkauft · "+Euro.Show(offer.Price));  // ↳ Genau eine Zahlung, drei Stiele weniger.
        Console.WriteLine($"OK ZINNIEN · drei Schnitte zu je zwei Stielen, danach Beet frei, Strauß in Güte {Valley.Content.Quality[grade]} am Hofstand für {Euro.Show(offer.Price)} verkauft; Schmuckkörbchen mit Beetberatung und erstem von vier Schnitten, jeder Schritt geladen");  // ↳ Kennzeichnet die bestandene Probe.
    }  // ↳ Ende der Sommerblumen.

    // Lilien auf dem Gartentisch: binden, aufstellen, geladen zählen und zurückholen.
    static void Lilies(){  // ↳ Lilien aus dem Hauslager.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Kasse für die Terrasse.
        Yes(v.Build("terrace",new(3,-4)));  // ↳ Eigene Gartenterrasse.
        FarmFixtures.Stock(v,"lily",3);v=Read(v);  // ↳ Drei Lilienstiele derselben Güte.
        var plan=v.PlanBouquet("lily",1,out var reason)??throw new InvalidOperationException(reason);  // ↳ Entwurf ohne Buchung.
        Yes(v.TieBouquet(plan));v=Wait(v);  // ↳ Am Haus binden.
        int seat=v.S.Sites.Single(s=>s.Kind=="terrace"&&s.Owner==0).Id;  // ↳ Die Terrasse für die Vase.
        Yes(v.PlaceBouquet(seat));v=Wait(v);  // ↳ Zum Gartentisch tragen.
        Check(v.TableFlowers(seat,out int count)=="lily"&&count==3&&v.S.Bouquet is {Phase:BouquetPhase.Vase},"Lilien in der Vase");  // ↳ Der Tisch zeigt drei Lilien.
        Yes(v.CollectBouquet(seat));v=Wait(v);  // ↳ Zurück ins Haus.
        Check(v.S.Bouquet is {K:"lily",Phase:BouquetPhase.Bound,Terrace:0}&&v.TableFlowers(seat)==null,"Zurück im Haus");  // ↳ Der Strauß steht wieder gebunden im Haus.
        Yes(v.UntieBouquet(v.S.Bouquet!));v=Read(v);  // ↳ Lösen gibt die Stiele frei.
        Check(v.S.Bouquet==null&&v.FreeForSale("lily",1)==3,"Gelöst");  // ↳ Alle drei Stiele sind wieder frei.
        Console.WriteLine("OK LILIEN · drei Stiele gebunden, auf dem Gartentisch, geladen, zurückgeholt und gelöst");  // ↳ Kennzeichnet die abgeschlossene Probe.
    }  // ↳ Ende der Lilienprobe.

    // Von der eigenen Wiese zum Hofstand: drei Schnitte an derselben Stelle, ein Wiesenstrauß, Nachblühen über Nacht.
    public static void Meadow(){  // ↳ Wiesenblumen aus der eigenen Wiese, auch im Kurzlauf --preisschutz als neuer Weg, auf dem Ware den Hof erreicht.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Kasse für den Hofstand.
        Yes(v.Build("stand",new(0,5)));  // ↳ Eigener Hofstand für den Straußverkauf.
        bool Rich(Cell p)=>v.MeadowAllowed(p)&&v.FloraAt(p) is {Flowers:>=Valley.WildflowerBloom,Height:>=40};  // ↳ Ein Quadratmeter mit einem Stiel.
        var spot=Enumerable.Range(-11,22).SelectMany(z=>Enumerable.Range(-11,22).Select(x=>new Cell(x,z)))  // ↳ Feste Suchreihenfolge über den eigenen Grund.
            .First(c=>!v.DandelionSite(c)&&Enumerable.Range(-1,3).All(dz=>Enumerable.Range(-1,3).All(dx=>Rich(c.Offset(dx,dz))))&&v.CanTend("wildflowers",c).Ok);  // ↳ Neun blühende Felder in Armreichweite.
        var area=Enumerable.Range(-1,3).SelectMany(dz=>Enumerable.Range(-1,3).Select(dx=>spot.Offset(dx,dz))).ToArray();  // ↳ Die ganze Reichweite.
        var before=area.ToDictionary(p=>p,p=>v.FloraAt(p).Flowers);  // ↳ Blüten vor dem ersten Schnitt.
        var first=v.WildflowerPatch(spot).ToArray();  // ↳ Die drei üppigsten Felder.
        int grade=Valley.WildflowerGrade(first.Sum(p=>before[p])/3);  // ↳ Güte aus der mittleren Blüte.
        Check(v.CanTend("wildflowers",spot).Message.Contains("Güte "+Valley.Content.Quality[grade]),"Vorschau nennt die Güte");  // ↳ Vor dem Klick bekannt.
        Check(!v.CanTend("wildflowers",new Cell(0,5)).Ok&&!v.Order("wildflowers",new Cell(0,5)).Ok,"Kein Schnitt am Hofstand");  // ↳ Gebäude tragen keine Wiesenblumen.
        Yes(v.Order("wildflowers",spot));  // ↳ Die Figur geht zur Stelle.
        Check(!v.Order("wildflowers",spot).Ok,"Kein zweiter Auftrag während des Gangs");  // ↳ Ein einzelner Gang wie beim Löwenzahn.
        v=Wait(v);  // ↳ Schnitt bei Ankunft, danach geladen.
        var lot=v.S.Lots.Single(l=>l.K==Valley.Wildflower);  // ↳ Genau eine Charge.
        Check(lot.Q==grade&&lot.N==Valley.WildflowerStems&&lot.Until==lot.Day+3&&v.F.Stock(Valley.Wildflower,grade)==3,"Drei Stiele mit vier Tagen Frist");  // ↳ Charge und Bestand stimmen überein.
        Check(AlbumTests.Recorded(v,Valley.Wildflower,grade,true),"Wiesenblumen im Sammelbuch");  // ↳ Der erste Schnitt zählt mit Tag und Güte (BP-090.05).
        Check(first.All(p=>v.FloraAt(p).Flowers==before[p]/3&&v.FloraAt(p).Height>=40),"Ein Drittel der Blüten bleibt, das Gras steht");  // ↳ Kein Mähen.
        Check(area.Except(first).All(p=>v.FloraAt(p).Flowers==before[p]),"Nachbarn unverändert");  // ↳ Nur die geschnittenen Felder.
        for(int i=0;i<2;i++){Yes(v.Order("wildflowers",spot));v=Wait(v);}  // ↳ Zweiter und dritter Schnitt an derselben Stelle.
        Check(v.S.Lots.Count(l=>l.K==Valley.Wildflower)==3&&area.All(p=>v.FloraAt(p).Flowers<Valley.WildflowerBloom),"Drei Schnitte leeren die Reichweite");  // ↳ Neun Felder, drei Sträuße.
        var empty=v.CanTend("wildflowers",spot);  // ↳ Die Stelle ist abgeblüht.
        Check(!empty.Ok&&empty.Message.Contains("zu wenige")&&!v.Order("wildflowers",spot).Ok,"Vierter Schnitt gesperrt · "+empty.Message);  // ↳ Kein Stiel ohne Blüte.
        var plan=v.PlanBouquet(Valley.Wildflower,grade,out var reason)??throw new InvalidOperationException(reason);  // ↳ Strauß aus dem ältesten Schnitt.
        Yes(v.TieBouquet(plan));v=Wait(v);  // ↳ Am Haus binden.
        int stand=v.S.Sites.Single(s=>s.Kind=="stand"&&s.Owner==0).Id;  // ↳ Eigener Hofstand.
        var offer=v.BouquetOffer(stand)??throw new InvalidOperationException("Kein Angebot für den Wiesenstrauß");  // ↳ Ein Haushalt bietet für den ganzen Strauß.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Verkauf.
        Yes(v.SellBouquet(v.S.Bouquet!,offer));v=Wait(v);  // ↳ Die Figur bringt den Strauß zum Stand.
        Check(v.F.Money==cash+offer.Price&&v.S.Bouquet==null&&v.S.Lots.Where(l=>l.K==Valley.Wildflower).Sum(l=>l.N)==6,"Wiesenstrauß verkauft · "+Euro.Show(offer.Price));  // ↳ Genau eine Zahlung, sechs Stiele bleiben.
        Proven.Mark(ContentProof.Flowers,"ware.meadow","ware.bund");  // ↳ Wiesenblumen geschnitten, Strauß gebunden und verkauft, jeder Schritt geladen (BP-115.07).
        var cut=area.ToDictionary(p=>p,p=>v.FloraAt(p).Flowers);  // ↳ Blüten nach den drei Schnitten.
        for(int night=0;night<6;night++){Yes(v.Finish());v=Read(v);}  // ↳ Sechs Nächte im Frühling.
        Check(area.All(p=>v.FloraAt(p).Flowers>cut[p]),"Die Wiese blüht nach");  // ↳ Jedes geschnittene Feld treibt neue Blüten.
        Console.WriteLine($"OK WIESENSTRAUSS · drei Schnitte zu drei Stielen in Güte {Valley.Content.Quality[grade]} an derselben Stelle, vierter gesperrt, Strauß am Hofstand für {Euro.Show(offer.Price)} verkauft, Wiese blüht in sechs Nächten nach, jeder Schritt geladen");  // ↳ Kennzeichnet die abgeschlossene Probe.
    }  // ↳ Ende der Wiesenprobe.

    public static void Run(){  // ↳ Alle Schnittblumenproben.
        Catalogue();  // ↳ Stammdaten.
        Console.WriteLine("OK SCHNITTBLUMEN · Rose als Gartenrose, Lilie als Madonnenlilie, Zinnie und Schmuckkörbchen als Arten, Wiesenblumen ohne Beet, Löwenzahn als Art, Nachfrage am Markt, Dorfschau, Kühlung und Hinweis");  // ↳ Kennzeichnet die Stammdatenprobe.
        Roses();  // ↳ Vom Beet zum Hofstand.
        SummerFlowers();  // ↳ Zinnien und Schmuckkörbchen aus eigener Aussaat.
        Lilies();  // ↳ Vom Haus zur Vase.
        Meadow();  // ↳ Von der Wiese zum Hofstand.
        Console.WriteLine($"OK TESTNACHWEIS WIESE · {Proven.Settle(ContentProof.Flowers)} Katalogkarten mit Schnitt, Strauß, Verkauf am Hofstand und Laden");  // ↳ Nur hier, nicht im Kurzlauf --preisschutz, der die Wiesenprobe allein startet (BP-115.07).
    }  // ↳ Ende des Kurzlaufs.
}  // ↳ Ende von CutFlowerTests
