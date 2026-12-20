using Bloom;  // ↳ Prüft die Rückgaben der Spielhandlungen.
using Tal;  // ↳ Rosen und Lilien laufen im selben Spielkern wie Lavendel und Sonnenblume.

// BP-035.04: Rosen und Lilien als Schnittblumen. Vom Beet über die Floristik bis zum Hofstand und zur Terrassenvase
// gelten dieselben Wege, Buchungen und Ladeprüfungen wie für die beiden ersten Blumen.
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
        var blooms=atlas.Profiles.Values.Where(p=>p.Use=="Blüte").Select(p=>p.Key).Order(StringComparer.Ordinal);  // ↳ Alle Kulturen, die man für die Blüte anbaut.
        Check(blooms.SequenceEqual(Valley.CutFlowers.Order(StringComparer.Ordinal)),"Jede Blütenkultur ist eine Schnittblume");  // ↳ Eine neue Blütenkultur braucht zuerst ihre Formen.
        var rose=atlas.Profiles["rose"];var lily=atlas.Profiles["lily"];  // ↳ Beide Profile tragen eigene Anbauwerte.
        Check(rose.Added&&lily.Added&&rose.Good!.Cycles==4&&lily.Good!.Cycles==1,"Schnittfolge");  // ↳ Rosen treiben nach dem Schnitt neu aus, Lilien blühen einmal.
        Check(atlas.Names["FL-162"] is {Name:"Rose",Rank:"Hybride"} r&&r.Taxon.Latin=="Rosa × hybrida"&&  // ↳ Die Rose meint die Gartenrose.
            atlas.Names[lily.Ref] is {Name:"Lilie",Rank:"Art"} l&&l.Taxon.Latin=="Lilium candidum"&&  // ↳ Die Lilie meint die Madonnenlilie.
            atlas.Names["FL-074"].Taxon.Latin=="Rosa","Arten");  // ↳ Die Hagebutte bleibt bei der Gattung.
        var market=Valley.Content.Buyers["market"];  // ↳ Lotte sucht am Markt Blumen für einen Strauß.
        Check(market.Wants.Contains("rose")&&market.Wants.Contains("lily")&&Valley.Content.Goods["rose"] is {Name:"Rose",WeeklyDemand:true}&&
            Valley.Content.Goods["lily"] is {Name:"Lilie",WeeklyDemand:true},"Nachfrage am Markt");  // ↳ Beide Blumen haben eine Wochennachfrage.
        Check(ShowBook.ClassOf("rose")!.Key=="kraut"&&ShowBook.ClassOf("lily")!.Key=="kraut","Dorfschau");  // ↳ Klasse „Kräuter und Blüten“.
        var v=Valley.Create(263);FarmFixtures.Stock(v,"rose",1);FarmFixtures.Stock(v,"lily",1);  // ↳ Je eine Charge aus dem Hauslager.
        Check(v.S.Lots.All(x=>Valley.ExtraLimit(x)==Math.Min(10,Valley.ShelfLife(x.K)))&&Valley.ShelfLife("rose")==6&&Valley.ShelfLife("lily")==8,"Kühlung");  // ↳ Die Kühlzelle verlängert die Vasenfrist wie bei Gemüse.
        Check(v.PlanBouquet("tomato",1,out var why)==null&&why.Contains("Rosen")&&why.Contains("Lilien"),"Hinweis nennt alle Blumen");  // ↳ Eine Tomate bindet keinen Strauß.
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

    public static void Run(){  // ↳ Alle Schnittblumenproben.
        Catalogue();  // ↳ Stammdaten.
        Console.WriteLine("OK SCHNITTBLUMEN · Rose als Gartenrose, Lilie als Madonnenlilie, Nachfrage am Markt, Dorfschau, Kühlung und Hinweis");  // ↳ Kennzeichnet die Stammdatenprobe.
        Roses();  // ↳ Vom Beet zum Hofstand.
        Lilies();  // ↳ Vom Haus zur Vase.
    }  // ↳ Ende des Kurzlaufs.
}  // ↳ Ende von CutFlowerTests
