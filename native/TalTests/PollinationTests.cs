using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Kernprobe für die Bestäubung von Hand (BP-038.20) und abgestimmte Blütezeiten (BP-038.22).
// Beide laufen über den bestehenden Kreuzungsauftrag und das Zuchtbuch, jeweils mit Speichern und Laden.
static class PollinationTests  // ↳ Prüft Kürbissaat je Frucht und Blühpläne im Spielkern.
{  // ↳ Beginn von PollinationTests
    static void Check(bool ok,string label){  // ↳ Bricht die Probe mit einer lesbaren Meldung ab.
        if(!ok)throw new InvalidOperationException("Bestäubung · "+label);  // ↳ Nennt den verletzten Prüfpunkt.
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Erwartet eine Zusage und zeigt sonst den Sperrgrund.
    static void No(Result r,string part,string label)=>Check(!r.Ok&&r.Message.Contains(part),label+" · "+r.Message);  // ↳ Erwartet eine Ablehnung mit dem genannten Grund.
    static void Done(Valley v){  // ↳ Lässt alle Aufträge bis zum Ende laufen.
        int steps=0;  // ↳ Zählt die Zeitschritte gegen eine hängende Arbeit.
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){  // ↳ Wartet auf Spielfigur und Aushilfe.
            Check(steps++<900,"Arbeit hängt");  // ↳ Schützt vor einer Endlosschleife.
            v.Advance(.25);  // ↳ Rückt die Simulation um eine Viertelminute vor.
        }  // ↳ Ende der Warteschleife
    }  // ↳ Ende von Done
    static void Work(Valley v,Result r){Ok(r);Done(v);}  // ↳ Gibt einen Auftrag und wartet auf sein Ende.
    static Valley Reload(Valley v){  // ↳ Speichert, lädt und vergleicht den Spielstand Byte für Byte.
        byte[] file=ValleyStore.Encode(v);  // ↳ Schreibt den Hof mit allen Prüfungen.
        var other=ValleyStore.Decode(file);  // ↳ Liest ihn zurück.
        Check(file.SequenceEqual(ValleyStore.Encode(other)),"Wiedereinlesen nicht identisch");  // ↳ Kein Feld darf beim Laden verloren gehen.
        return other;  // ↳ Die Probe läuft mit dem geladenen Hof weiter.
    }  // ↳ Ende von Reload
    static int rejected;  // ↳ Zählt die abgewiesenen beschädigten Stände.
    static void Rejected(Valley v,Action<Valley> damage,string label){  // ↳ Ein beschädigter Stand darf nicht gespeichert werden.
        rejected++;  // ↳ Zählt den Versuch.
        var copy=Reload(v);  // ↳ Arbeitet an einer Kopie.
        damage(copy);  // ↳ Beschädigt die Kopie gezielt.
        try{ValleyStore.Encode(copy);}  // ↳ Versucht zu speichern.
        catch(InvalidDataException){return;}  // ↳ Erwartete Ablehnung.
        throw new InvalidOperationException("Bestäubung · beschädigter Stand gespeichert · "+label);  // ↳ Die Ladeprüfung hat eine Lücke.
    }  // ↳ Ende von Rejected
    static int Genes(int yield,int taste,int pace,int hardiness){  // ↳ Baut ein Erbgut mit den gewünschten Stufen.
        int genes=0;  // ↳ Beginnt ohne Allele.
        int[] levels=[yield,taste,pace,hardiness];  // ↳ Stufen 0 bis 4 je Merkmal.
        for(int i=0;i<4;i++){  // ↳ Verteilt jede Stufe auf zwei Genorte.
            genes=Genome.With(genes,2*i,Math.Min(2,levels[i]));  // ↳ Erster Genort bis zwei Allele.
            genes=Genome.With(genes,2*i+1,levels[i]-Math.Min(2,levels[i]));  // ↳ Zweiter Genort mit dem Rest.
        }  // ↳ Ende der Merkmale
        return Genome.With(Genome.With(genes,Genome.TraitLoci,2),Genome.TraitLoci+1,2);  // ↳ Beide Merkmalsfarben reinerbig gewöhnlich.
    }  // ↳ Ende von Genes
    // Eine Linie, wie ein früherer Hof sie hinterlassen hätte: Die Mutter steht nicht mehr im Buch.
    static Strain Inject(Valley v,string crop,int genes,int seeds,int bed=0,int fruit=0){  // ↳ Legt eine eigene Linie mit Saat an.
        var bank=v.Diary.Bank??=new();  // ↳ Legt das Zuchtbuch bei Bedarf an.
        var line=new Strain{Id=bank.Next+1,Crop=crop,Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,  // ↳ Linie mit fehlender Mutter.
            Seeds=seeds,Grade=seeds,Saved=Math.Max(1,seeds),Bed=bed,Fruit=fruit};  // ↳ Kürbislinien tragen Frucht und Herkunftsbeet.
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);  // ↳ Hält die Lebenszähler stimmig.
        v.F.Seeds[crop]+=seeds;  // ↳ Die Saat liegt im Saatlager.
        return line;  // ↳ Liefert die neue Linie.
    }  // ↳ Ende von Inject
    static Tile Bed(Valley v,Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Beet an einer Zelle.
    static void Hoe(Valley v,Cell at){if(v.At(at)==null)Work(v,v.Order("hoe",at));}  // ↳ Legt ein Beet an, falls dort keines ist.
    static Tile Sow(Valley v,Cell at,string crop,int line=0){  // ↳ Sät Handelssaat oder einen eigenen Posten.
        Hoe(v,at);  // ↳ Ohne Beet keine Aussaat.
        Ok(v.ChooseSeed(crop,line));  // ↳ Wählt den Saatposten.
        if(line==0){  // ↳ Handelssaat wird bei Bedarf gekauft.
            int missing=Planting.For(Valley.Content.Goods[crop]).Portions-v.TradeStock(crop);  // ↳ Fehlende Portionen.
            if(missing>0)Ok(v.Buy(crop,missing));  // ↳ Kauft nur das Nötige.
        }  // ↳ Ende des Kaufs
        Work(v,v.Order("sow",at,crop,0));  // ↳ Sät mit normalem Abstand.
        var bed=Bed(v,at);  // ↳ Das gesäte Beet.
        Check(bed.Crop==crop&&v.LineOf(bed)==line,"Aussaat "+crop);  // ↳ Prüft Art und Linie.
        return bed;  // ↳ Liefert das Beet.
    }  // ↳ Ende von Sow
    static void Night(Valley v,Func<Tile,bool>? dry=null){  // ↳ Eine Nacht mit Wasser für alle Beete außer den trockenen.
        foreach(var t in v.F.Tiles){  // ↳ Setzt Pflege und Feuchte jedes Beets.
            t.Weed=false;t.Care=0;  // ↳ Unkraut stört die Probe nicht.
            if(t.Crop!="")t.Soil.Moisture=dry?.Invoke(t)==true?0:100;  // ↳ Trockene Beete wachsen in dieser Nacht nicht.
        }  // ↳ Ende der Pflege
        Ok(v.Finish());  // ↳ Schließt den Tag ab.
    }  // ↳ Ende von Night

    // Kürbis: einzelne Blüten kennzeichnen, je Frucht ein eigener Saatposten mit dokumentiertem Vater (BP-038.20).
    static string Fruits(){  // ↳ Liefert die Kennzahlen für die Erfolgszeile.
        var v=Valley.Create(263);decimal paid=900-v.F.Money;v.F.Money=900;  // ↳ Ein Hof mit genug Geld für Saat und Beete, die Zugabe ist nicht gebucht.
        Cell m=new(0,0),a=new(3,0),b=new(6,0),plain=new(0,3),bean=new(3,3),spare=new(6,3),late=new(9,0);  // ↳ Mutter, zwei Väter, Handelssaat, Bohne, freies Beet und ein späterer Kürbis.
        Hoe(v,a);Hoe(v,b);  // ↳ Die Herkunftsbeete der Vaterlinien.
        var lineA=Inject(v,"pumpkin",Genes(4,1,2,2),2,Bed(v,a).Id,1);  // ↳ Ertragreiche Vaterlinie aus einer früheren Frucht.
        var lineB=Inject(v,"pumpkin",Genes(1,4,2,2),2,Bed(v,b).Id,2);  // ↳ Wohlschmeckende Vaterlinie aus einer zweiten Frucht.
        var mother=Sow(v,m,"pumpkin");Sow(v,a,"pumpkin",lineA.Id);Sow(v,b,"pumpkin",lineB.Id);  // ↳ Mutter mit Handelssaat, Väter mit eigenen Linien.
        Sow(v,plain,"pumpkin");Sow(v,bean,"bean");  // ↳ Zweiter Handelssaat-Kürbis und eine andere Art.
        v=Reload(v);  // ↳ Laden vor der Blüte.
        int idM=Bed(v,m).Id,idA=Bed(v,a).Id,idB=Bed(v,b).Id,idP=Bed(v,plain).Id;  // ↳ Beetnummern der Probe.
        No(v.Cross(m,idA),"blüht noch nicht","Vor der Blüte");  // ↳ Gekennzeichnet wird nur am Blühtag.
        No(v.CanSaveSeed(Bed(v,m)),"je gekennzeichneter Frucht","Kürbis ohne Etikett");  // ↳ Ohne Etikett gibt es keine Kürbissaat.
        for(int i=0;i<4;i++)Night(v);  // ↳ Vier Nächte bis zur Kürbisblüte.
        Sow(v,late,"pumpkin");  // ↳ Ein später gesäter Kürbis blüht noch nicht.
        Check(v.InBloom(Bed(v,m))&&v.InBloom(Bed(v,a))&&v.InBloom(Bed(v,b))&&v.InBloom(Bed(v,plain)),"Blühtag");  // ↳ Alle früh gesäten Kürbisse blühen heute.
        No(v.Cross(m,Bed(v,bean).Id),"kreuzen sich nicht","Artgrenze");  // ↳ Bohnenpollen bestäubt keinen Kürbis.
        No(v.Cross(m,Bed(v,late).Id),"blüht noch nicht","Spender ohne offene Blüte");  // ↳ Ohne gleichzeitig offene Blüten keine Bestäubung.
        No(v.Cross(m,999),"Pollenspender","Unbekanntes Beet");  // ↳ Nur eigene Beete geben Pollen.
        No(v.CanMother(Bed(v,m)),"Erbse und Buschbohne","Weltmenü unverändert");  // ↳ Der bisherige Kreuzungsweg der Oberfläche bleibt bei Hülsen.
        Check(v.CanCross(Bed(v,m),idA).Message.Contains("Frucht 1"),"Vorschau Frucht 1");  // ↳ Die Vorschau nennt die künftige Fruchtnummer.
        Work(v,v.Cross(m,idA));  // ↳ Frucht 1 mit Pollen der Linie A.
        Check(v.FruitsOf(Bed(v,m)) is [{Sire:var s1}]&&s1==lineA.Id&&v.Message.Contains("Frucht 1")&&v.BreedingRecord().Crosses==1,"Frucht 1 · "+v.Message);  // ↳ Vater dokumentiert, Kreuzung gezählt.
        Ok(v.Cross(m,idB));  // ↳ Frucht 2 wird vorgemerkt.
        No(v.Cross(m,idB),"vorgemerkt","Doppelauftrag");  // ↳ Ein Beet nimmt einen Kreuzungsauftrag zur Zeit.
        v.Advance(.4);v=Reload(v);Done(v);  // ↳ Laden mitten im Auftrag.
        Work(v,v.Cross(m,idM));  // ↳ Frucht 3 mit Pollen der eigenen Pflanze.
        Work(v,v.Cross(m,idP));  // ↳ Frucht 4 mit Pollen eines Beets derselben Handelssaat.
        var tags=v.FruitsOf(Bed(v,m));  // ↳ Alle Etiketten der Mutter.
        Check(tags.Count==4&&tags[1].Sire==lineB.Id&&tags[2].Sire==0&&tags[3].Sire==0&&v.BreedingRecord().Crosses==2,"Vier Etiketten");  // ↳ Eigener Pollen zählt als Selbstung, nicht als Kreuzung.
        No(v.Cross(m,idA),"schon 4 Früchte","Jede Pflanze eine Frucht");  // ↳ Vier Pflanzen tragen höchstens vier Etiketten.
        Check(v.BreedingLog(lineB.Id).Any(n=>n.Kind==BreedingEvent.Fruit&&n.Text.Contains($"Beet {idM}")),"Zuchtbuch des Vaters");  // ↳ Auch der Vater sieht die Bestäubung.
        v=Reload(v);  // ↳ Etiketten überstehen das Laden.
        Ripenings(v,m,plain);  // ↳ Nachreife nur mit Etikett.
        decimal centre=v.Books.Centres[idM].Value,inputs=v.Books.Inputs.GetValueOrDefault("pumpkin");  // ↳ Kosten des Mutterbeets und Saatbestand vor dem Öffnen.
        Work(v,v.Order("save_seed",m));v=Reload(v);  // ↳ Öffnet die Früchte und lädt danach.
        Check(centre>0&&v.Books.Inputs["pumpkin"]==inputs+centre&&!v.Books.Centres.ContainsKey(idM),"Beetkosten in der Kürbissaat");  // ↳ Wie bei Hülsen wandern die Kosten des Beets in den Saatbestand.
        EnterpriseTests.Audit(v,paid);  // ↳ Die Betriebsrechnung bleibt geschlossen.
        var lots=v.SeedLines("pumpkin").Where(l=>l.Bed==idM).OrderBy(l=>l.Fruit).ToArray();  // ↳ Die neuen Posten vom Mutterbeet.
        var trade=v.TradeSeed("pumpkin");  // ↳ Die Handelssaat steht als Mutter im Zuchtbuch.
        Check(lots.Length==4&&lots.Select(l=>l.Fruit).SequenceEqual([1,2,3,4])&&lots.All(l=>l.Seeds==1&&l.Dam==trade.Id&&l.Born==v.F.Day),"Vier Posten · "+v.Message);  // ↳ Je Frucht ein Posten mit einer Portion.
        Check(lots[0].Sire==lineA.Id&&lots[1].Sire==lineB.Id&&lots[2].Sire==0&&lots[3].Sire==0,"Väter je Frucht");  // ↳ Zwei Früchte, zwei Väter, zwei Posten.
        var first=Genome.Offspring(v.S.Seed,"pumpkin",trade.Genes,lineA.Genes,0);  // ↳ Erwartete Familie der ersten Frucht.
        var fourth=Genome.Offspring(v.S.Seed,"pumpkin",trade.Genes,trade.Genes,1);  // ↳ Zweite Selbstung derselben Mutter.
        Check(lots[0].Genes==first.Genes&&lots[3].Genes==fourth.Genes&&lots[2].Id!=lots[3].Id,"Erbgang je Frucht");  // ↳ Gleicher Vater bleibt trotzdem ein eigener Posten.
        Check(v.Origin(lots[1]).Contains($"aus Frucht 2 von Beet {idM}")&&v.BreedingLog(lots[1].Id).Any(n=>n.Text.Contains("Frucht 2 einzeln geöffnet")),"Zuordnung zur Frucht · "+v.Origin(lots[1]));  // ↳ Die Frucht bleibt nach dem Öffnen erkennbar.
        Check(v.Diary.OwnSeeds.GetValueOrDefault("pumpkin")==4&&v.OwnSeed("pumpkin")==4+lineA.Seeds+lineB.Seeds&&Bed(v,m).Crop=="","Saatlager und Beet");  // ↳ Vier Portionen eigene Saat, Beet geräumt.
        // Eine frisch geerntete gekennzeichnete Frucht verwirft das Etikett wie bei Hülsen.
        Check(v.CrossProtected(Bed(v,plain))&&v.HarvestInfo(Bed(v,plain)).Crossed,"Geschützte Mutter");  // ↳ Aushilfe und Morgenrunde ernten sie nicht.
        Work(v,v.Order("harvest",plain));  // ↳ Die Spielfigur erntet trotzdem frisch.
        Check(v.S.Journal.Any(x=>x.Contains("verworfen"))&&v.FruitsOf(Bed(v,plain)).Count==0,"Frischernte verwirft das Etikett");  // ↳ Nach der Frischernte gibt es keine Saat mehr.
        EnterpriseTests.Audit(v,paid);  // ↳ Die Frischernte bucht wie jede Ernte.
        // Ein Fruchtposten wird ganz normal gesät.
        Sow(v,spare,"pumpkin",lots[1].Id);  // ↳ Frucht 2 als eigener Saatposten im Beet.
        Check(v.StrainOf(Bed(v,spare)).Fruit==2&&v.Line(lots[1].Id)!.Seeds==0,"Aussaat aus Frucht 2");  // ↳ Die Linie ist gesät.
        v=Reload(v);  // ↳ Laden mit gesätem Fruchtposten.
        Damaged(v,idA);  // ↳ Beschädigte Stände werden abgewiesen.
        return $"vier Früchte auf Beet {idM} mit Pollen von Linie A, Linie B, eigener Pflanze und gleicher Handelssaat, {lots.Length} getrennte Posten zu je einer Portion, Zuordnung zur Frucht nach Laden";  // ↳ Messwerte für die Erfolgszeile.
    }  // ↳ Ende von Fruits
    // Reife, zwei Nachreifenächte und Sperrgründe, ein unmarkierter Kürbis reift nicht für Saat nach.
    static void Ripenings(Valley v,Cell m,Cell plain){  // ↳ Prüft die Nachreife der gekennzeichneten Früchte.
        Ok(v.Cross(plain,Bed(v,new Cell(3,0)).Id));  // ↳ Auch der zweite Handelssaat-Kürbis erhält eine Frucht mit Vater A.
        Done(v);  // ↳ Wartet auf den Auftrag.
        No(v.Order("save_seed",m),"Erst reifen","Vor der Reife");  // ↳ Unreife Kerne keimen nicht.
        Night(v);  // ↳ Fünfte Nacht: Der Kürbis ist reif.
        Check(Bed(v,m).Ready&&v.HarvestInfo(Bed(v,m)).Nights==2,"Reif mit zwei Saatnächten");  // ↳ Die Ernteauskunft zählt die Nachreife mit.
        No(v.Order("save_seed",m),"zwei Nächte","Ohne Nachreife");  // ↳ Zwei Nächte Nachreife wie bei Hülsen.
        Night(v);  // ↳ Erste Nachreifenacht.
        No(v.Order("save_seed",m),"noch eine Nacht","Eine Nachreifenacht");  // ↳ Noch eine Nacht.
        Night(v);  // ↳ Zweite Nachreifenacht.
        Check(Bed(v,m).Ripening==2&&Bed(v,new Cell(3,0)).Ripening==0&&Bed(v,new Cell(6,0)).Ripening==0,"Nachreife nur mit Etikett");  // ↳ Die reifen Vaterkürbisse ohne Etikett bleiben Frischware.
        Check(v.CanSaveSeed(Bed(v,m)).Message.Contains("4 gekennzeichnete Früchte einzeln öffnen"),"Vorschau Öffnen · "+v.CanSaveSeed(Bed(v,m)).Message);  // ↳ Die Vorschau nennt jede Frucht.
    }  // ↳ Ende von Ripenings
    static void Damaged(Valley v,int donor){  // ↳ Beschädigte Etiketten, Posten und Gartenbuch werden abgewiesen.
        Tile Spare(Valley x)=>Bed(x,new Cell(6,3));  // ↳ Das Beet mit dem gesäten Fruchtposten.
        PlantHistory Record(Valley x)=>x.History(Spare(x))!;  // ↳ Sein Pflanzenverlauf.
        Rejected(v,x=>Record(x).Fruits=[new(999,x.F.Day)],"Unbekannter Vater");  // ↳ Ein Etikett nennt nur Linien im Zuchtbuch.
        Rejected(v,x=>Record(x).Fruits=[new(Record(x).Line,x.F.Day)],"Mutterlinie als Vater");  // ↳ Eigener Pollen steht als 0.
        Rejected(v,x=>Record(x).Fruits=[new(0,x.F.Day),new(0,x.F.Day),new(0,x.F.Day),new(0,x.F.Day),new(0,x.F.Day)],"Mehr Etiketten als Pflanzen");  // ↳ Höchstens eine Frucht je Pflanze.
        Rejected(v,x=>Record(x).Fruits=[new(0,Record(x).Started-1)],"Etikett vor der Aussaat");  // ↳ Bestäubt wird nach der Aussaat.
        Rejected(v,x=>Record(x).Fruits=[],"Leere Etikettliste");  // ↳ Ohne Etikett fehlt das Feld.
        Rejected(v,x=>{Record(x).Fruits=[new(0,x.F.Day)];Record(x).Sire=x.TradeSeed("pumpkin").Id;},"Etikett und Beetbestäubung");  // ↳ Ein Kürbisbeet trägt keine Bestäubung ganzer Beete.
        Rejected(v,x=>x.History(Bed(x,new Cell(3,3)))!.Fruits=[new(0,x.F.Day)],"Etikett auf Bohne");  // ↳ Etiketten gibt es nur auf Kürbis.
        Rejected(v,x=>x.SeedLines("pumpkin").First().Fruit=0,"Kürbislinie ohne Frucht");  // ↳ Jede eigene Kürbislinie stammt aus einer Frucht.
        Rejected(v,x=>x.SeedLines("pumpkin").First().Fruit=SeedBank.FruitTags+1,"Fruchtnummer zu groß");  // ↳ Höchstens acht Früchte je Beet.
        Rejected(v,x=>x.TradeSeed("pumpkin").Fruit=1,"Handelssaat mit Frucht");  // ↳ Handelssaat stammt aus keiner Frucht.
        Rejected(v,x=>{x.Diary.Bank!.Lines.Add(new Strain{Id=x.Diary.Bank.Next,Crop="radish",Genes=Genome.Founder(x.S.Seed,"radish"),Founder=true,Filial=1,Born=1});x.Diary.Bank.Next++;},"Radieschen im Zuchtbuch");  // ↳ Nur züchtbare Arten haben Linien.
        Rejected(v,x=>x.Diary.OwnSeeds["radish"]=1,"Eigene Radieschensaat");  // ↳ Eigene Saat gibt es nur von Hülsen und Kürbis.
        Rejected(v,x=>Spare(x).Ripening=1,"Nachreife ohne Etikett");  // ↳ Ein unmarkierter Kürbis reift nicht für Saat nach.
        Rejected(v,x=>x.Diary.Bank!.Log.Add(new(x.F.Day,BreedingEvent.Fruit,x.TradeSeed("pumpkin").Id,x.TradeSeed("pumpkin").Id,Spare(x).Id)),"Etikett mit Mutter als Vater im Zuchtbuch");  // ↳ Der Eintrag nennt einen fremden Vater oder 0.
        Rejected(v,x=>{var copy=x.History(Spare(x))!;copy.Fruits=[new(donor,x.F.Day)];x.Diary.Bank=null;},"Etikett ohne Zuchtbuch");  // ↳ Ohne Zuchtbuch gibt es keine Etiketten.
    }  // ↳ Ende von Damaged

    // Blühplan: Aussaat eines Elternbestands verschieben, nach dem Aufgang korrigieren, Verzögerung hebt die Überschneidung auf (BP-038.22).
    static string Timing(){  // ↳ Liefert die Kennzahlen für die Erfolgszeile.
        var v=Valley.Create(9331);v.F.Money=900;  // ↳ Ein zweiter Hof mit anderer Welt.
        Cell m=new(0,0),q=new(3,0),p=new(6,0),r=new(9,0),spare=new(0,3),pea=new(3,3);  // ↳ Mutter, drei Elternbestände, ein freies Beet und eine Erbse.
        foreach(var c in new[]{m,q,p,r,spare})Hoe(v,c);  // ↳ Alle Beete liegen bereit.
        int[] ids=[Bed(v,m).Id,Bed(v,q).Id,Bed(v,p).Id,Bed(v,r).Id,Bed(v,spare).Id];  // ↳ Beetnummern der Probe.
        var slow=Inject(v,"bean",Genes(2,2,1,2),2);  // ↳ Langsame Mutterlinie: eine Nacht Pause.
        var normal=Inject(v,"bean",Genes(2,4,2,2),2);  // ↳ Normale Vaterlinie mit feinem Geschmack.
        var quick=Inject(v,"bean",Genes(4,2,3,2),2);  // ↳ Schnelle Vaterlinie: ein Tag Vorsprung.
        var peaLine=Inject(v,"pea",Genes(2,2,2,2),2);  // ↳ Eine Erbsenlinie gehört nicht zur Bohne.
        int d0=v.F.Day;  // ↳ Tag der Aussaat der Mutter.
        var mother=Sow(v,m,"bean",slow.Id);  // ↳ Die Mutter wächst mit der langsamen Linie.
        Sow(v,pea,"pea");  // ↳ Eine Erbse ohne Blühplan.
        Check(v.BloomDay(mother)==d0+4&&v.SownBloomDay("bean",quick.Id,d0)==d0+2&&v.SownBloomDay("bean",0,d0)==d0+3,"Blühvorhersage");  // ↳ Langsam +1, schnell −1.
        No(v.CanPlanBloom(mother,ids[1],slow.Id),"dieselbe Linie","Gleiche Linie");  // ↳ Für eine Kreuzung braucht es zwei Linien.
        No(v.CanPlanBloom(mother,ids[1],peaLine.Id),"gehört nicht zu","Fremde Art");  // ↳ Erbsenlinien kreuzen sich nicht mit Bohnen.
        No(v.CanPlanBloom(mother,ids[0],normal.Id),"zweites eigenes Beet","Mutterbeet als Elternbestand");  // ↳ Der Elternbestand braucht ein eigenes Beet.
        No(v.CanPlanBloom(mother,Bed(v,pea).Id,normal.Id),"wächst schon","Belegtes Beet");  // ↳ Geplant wird eine neue Aussaat.
        No(v.CanPlanBloom(Bed(v,pea),ids[1],0),"Handelssaat","Erbse mit Handelssaat");  // ↳ Zwei Bestände mit Handelssaat ergeben keine Kreuzung.
        Ok(v.PlanBloom(ids[0],ids[1],normal.Id));  // ↳ Normale Linie: einen Tag später säen.
        var plan=v.CanPlanBloom(mother,ids[2],quick.Id);  // ↳ Schnelle Linie: zwei Tage später säen.
        Check(plan.Ok&&plan.Message.Contains($"an Tag {d0+2}")&&plan.Message.Contains($"Tag {d0+4}"),"Verschobene Aussaat · "+plan.Message);  // ↳ Nennt Aussaattag und gemeinsame Blüte.
        Ok(v.PlanBloom(ids[0],ids[2],quick.Id));  // ↳ Legt den zweiten Plan an.
        Ok(v.PlanBloom(ids[0],ids[3],0));  // ↳ Handelssaat als dritter Elternbestand.
        Check(v.BloomPlans().Count==3&&v.BloomPlans().All(x=>x.State.Stage==BloomStage.Planned&&x.Plan.Bloom==d0+4)&&  // ↳ Drei Pläne mit derselben angekündigten Blüte.
            v.BloomPlans()[1].Plan.Sow==d0+2&&v.BloomPlans()[0].Plan.Sow==d0+1,"Drei Pläne");  // ↳ Unterschiedliche Aussaattage.
        No(v.CorrectBloom(ids[1]),"Erst an Tag","Korrektur vor der Aussaat");  // ↳ Korrigiert wird nach dem Aufgang.
        v=Reload(v);  // ↳ Pläne überstehen das Laden.
        Night(v);  // ↳ Erste Nacht: Die langsame Mutter hält an.
        Sow(v,q,"bean",normal.Id);Sow(v,r,"bean");  // ↳ Tag 1: normale Linie und Handelssaat säen.
        Check(v.BloomCheck(v.BloomPlans()[0].Plan).Stage==BloomStage.Sown,"Gesät");  // ↳ Vor dem Aufgang.
        No(v.CorrectBloom(ids[1]),"noch nicht aufgegangen","Korrektur vor dem Aufgang");  // ↳ Erst nach der ersten Wachstumsnacht.
        Night(v,t=>t.Id==ids[0]||t.Id==ids[1]||t.Id==ids[3]);  // ↳ Mutter und beide frischen Saaten bleiben eine Nacht trocken.
        Sow(v,p,"bean",quick.Id);  // ↳ Tag 2: die schnelle Linie pünktlich säen.
        var today=v.CanPlanBloom(Bed(v,m),ids[4],0);  // ↳ Vorschau für Handelssaat auf dem freien Beet.
        Check(today.Ok&&today.Message.Contains("heute")&&today.Message.Contains($"Tag {d0+5}"),"Mutter verzögert · "+today.Message);  // ↳ Die trockene Nacht der Mutter verschiebt den Plan, heute gesät passt es noch.
        v=Reload(v);  // ↳ Laden mit gesäten Elternbeständen.
        Night(v);  // ↳ Alle wachsen.
        No(v.PlanBloom(ids[0],ids[4],0),"Zu spät","Verpasster Aussaattag");  // ↳ Einen Tag später käme die Handelssaat zu spät.
        var states=v.BloomPlans().Select(x=>x.State.Stage).ToArray();  // ↳ Stand nach dem Aufgang.
        Check(states.All(s=>s==BloomStage.Emerged),"Aufgegangen · "+string.Join(",",states));  // ↳ Alle drei warten auf die Korrektur.
        var corrected=v.CorrectBloom(ids[1]);  // ↳ Normale Linie nach dem Aufgang.
        Check(corrected.Ok&&corrected.Message.Contains($"gemeinsame Blüte an Tag {d0+5}"),"Korrigiert auf den neuen Tag · "+corrected.Message);  // ↳ Die trockene Nacht verschiebt beide gleich.
        Ok(v.CorrectBloom(ids[3]));  // ↳ Handelssaat ebenso.
        var off=v.CorrectBloom(ids[2]);  // ↳ Die schnelle Linie wuchs weiter.
        Check(off.Ok&&off.Message.Contains("keine gemeinsame Blüte")&&v.BloomPlans()[1].State.Stage==BloomStage.Broken,"Korrektur ohne Überschneidung · "+off.Message);  // ↳ Die Korrektur nennt die Lücke.
        Check(v.BloomPlans()[0].State is {Stage:BloomStage.Announced,Mother:var day}&&day==d0+5,"Angekündigt");  // ↳ Normale Linie und Mutter blühen gemeinsam.
        v=Reload(v);  // ↳ Laden mit korrigierten Plänen.
        Night(v);  // ↳ Tag 4: Die schnelle Linie blüht allein.
        No(v.Cross(m,ids[2]),"Die Mutterpflanze blüht noch nicht","Schnelle Linie zu früh");  // ↳ Ohne gleichzeitig offene Blüten keine Kreuzung.
        Night(v,t=>t.Id==ids[3]);  // ↳ Unerwartet trockene Nacht für die Handelssaat.
        var broken=v.BloomPlans()[2].State;  // ↳ Stand der Handelssaat am angekündigten Tag.
        Check(broken.Stage==BloomStage.Broken&&broken.Text.Contains("hängt eine Nacht zurück"),"Verzögerung hebt auf · "+broken.Text);  // ↳ Die Überschneidung ist aufgehoben.
        No(v.Cross(m,ids[3]),"Der Pollenspender blüht noch nicht","Kreuzung ohne offene Blüte");  // ↳ Die Kreuzung bleibt gesperrt.
        Check(v.BloomPlans()[0].State.Text.Contains("Beide blühen heute"),"Blüht heute gemeinsam");  // ↳ Der zweite Plan hält.
        Work(v,v.Cross(m,ids[1]));  // ↳ Kreuzung mit der normalen Linie am angekündigten Tag.
        Check(v.PollenOf(Bed(v,m))?.Id==normal.Id&&v.Diary.Bank!.Blooms!.Count==3,"Kreuzung am angekündigten Tag");  // ↳ Die Mutter trägt den geplanten Vater.
        v=Reload(v);  // ↳ Laden nach der Kreuzung.
        Ok(v.DropBloom(ids[2]));No(v.DropBloom(ids[2]),"keinen Blühplan","Doppelt gestrichen");  // ↳ Ein Plan lässt sich streichen.
        Planned(v,ids,normal.Id);  // ↳ Beschädigte Pläne werden abgewiesen.
        return $"Mutter mit langsamer Linie blüht an Tag {d0+4}, normale Linie einen Tag und schnelle zwei Tage später gesät, Korrektur nach dem Aufgang auf Tag {d0+5}, schnelle Linie ohne Überschneidung, trockene Nacht hebt die Handelssaat auf, Kreuzung am angekündigten Tag";  // ↳ Messwerte für die Erfolgszeile.
    }  // ↳ Ende von Timing
    // Ein Vergleich zweier Kürbisbeete, eines davon aus eigener Frucht, muss sich speichern lassen.
    static string Trial(){  // ↳ Liefert die Kennzahl für die Erfolgszeile.
        var v=Valley.Create(263);v.F.Money=900;  // ↳ Genug Geld für Handelssaat und Beete.
        Cell own=new(0,0),trade=new(3,0);  // ↳ Ein Beet mit eigener Kürbislinie, eines mit Handelssaat.
        Hoe(v,own);  // ↳ Herkunftsbeet der eigenen Linie.
        var line=Inject(v,"pumpkin",Genes(2,2,2,2),2,Bed(v,own).Id,1);  // ↳ Eigene Kürbislinie aus Frucht 1 dieses Beets.
        var a=Sow(v,own,"pumpkin",line.Id);var b=Sow(v,trade,"pumpkin");  // ↳ Beide Beete wachsen mit derselben Kultur.
        Ok(v.BeginTrial(a.Id,b.Id,TrialQuestion.Irrigation));  // ↳ Die Frage Bewässerung braucht keine zwei Saatposten.
        v=Reload(v);  // ↳ Bis 1.5.0.0 lehnte die Ladeprüfung diesen Stand ab, weil sie eigene Linien nur bei Hülsen kannte.
        var run=v.Diary.Trials!.Runs[0];  // ↳ Der gerade begonnene Vergleich.
        Check(run.A.Line==line.Id&&run.B.Line==0,"Kürbisvergleich behält die Linie");  // ↳ Die eigene Linie bleibt im Versuch vermerkt.
        Rejected(v,x=>x.Diary.Trials!.Runs[0].A.Line=x.Diary.Bank!.Next,"Kürbisvergleich mit unbekannter Linie");  // ↳ Eine Linie außerhalb des Zuchtbuchs bleibt verboten.
        return "Vergleich mit eigener Kürbislinie gespeichert";  // ↳ Teil der Erfolgszeile.
    }  // ↳ Ende von Trial
    // Ein verspätet gesäter Elternbestand ohne gemeinsame Blüte: Die Korrektur nach dem Aufgang muss sich speichern lassen.
    static string Late(){  // ↳ Liefert die Kennzahlen für die Erfolgszeile.
        var v=Valley.Create(9331);v.F.Money=900;  // ↳ Genug Geld für Handelssaat und Beete.
        Cell m=new(0,0),q=new(3,0);Hoe(v,m);Hoe(v,q);  // ↳ Mutterbeet und Beet für den Elternbestand.
        var normal=Inject(v,"bean",Genes(2,4,2,2),2);  // ↳ Normale Vaterlinie.
        var mother=Sow(v,m,"bean");int parent=Bed(v,q).Id;  // ↳ Mutter mit Handelssaat.
        Ok(v.PlanBloom(mother.Id,parent,normal.Id));  // ↳ Plan mit Aussaat heute.
        int bloom=v.BloomPlans()[0].Plan.Bloom;  // ↳ Angekündigter gemeinsamer Blühtag.
        while(v.F.Day<=bloom)Night(v,t=>t.Id==mother.Id);  // ↳ Die Mutter bleibt trocken, der Blühtag verstreicht ohne Aussaat.
        int late=v.F.Day;Sow(v,q,"bean",normal.Id);  // ↳ Der Elternbestand kommt erst nach dem angekündigten Blühtag in die Erde.
        Night(v,t=>t.Id==mother.Id);  // ↳ Der Elternbestand geht auf, die Mutter bleibt zurück.
        var fix=v.CorrectBloom(parent);Check(fix.Ok&&fix.Message.Contains("keine gemeinsame Blüte"),"Spät gesät ohne Überschneidung · "+fix.Message);  // ↳ Die Korrektur gelingt und nennt die Lücke ehrlich.
        v=Reload(v);  // ↳ Bis 1.5.0.0 scheiterte hier das Speichern, weil die Aussaat hinter dem angekündigten Blühtag lag.
        var plan=v.BloomPlans()[0].Plan;  // ↳ Der korrigierte Plan.
        Check(plan.Sow==late&&plan.Bloom==bloom&&plan.Checked==v.F.Day,"Korrektur hält die tatsächliche Aussaat fest");  // ↳ Tatsächliche Aussaat, alter Blühtag, Tag der Korrektur.
        Rejected(v,x=>x.Diary.Bank!.Blooms![0].Checked=0,"Unkorrigierter Plan mit Aussaat nach der Blüte");  // ↳ Vor einer Korrektur bleibt diese Reihenfolge verboten.
        return $"verspätete Aussaat an Tag {late} nach angekündigter Blüte an Tag {bloom} korrigiert und gespeichert";  // ↳ Teil der Erfolgszeile.
    }  // ↳ Ende von Late
    // Ein Elternbestand im Gewächshaus beginnt mit einem Wachstumstag Vorsprung. Der Plan sät ihn deshalb einen Tag später.
    static string Glass(){  // ↳ Liefert die Kennzahlen für die Erfolgszeile.
        var v=Valley.Create(9331);v.F.Money=900;  // ↳ Genug Geld für Gewächshaus, Saat und Beet.
        Cell m=new(0,0),house=new(4,4);Hoe(v,m);  // ↳ Mutterbeet im Freiland.
        Work(v,v.Build("glass",house));  // ↳ Das Gewächshaus trägt den Elternbestand.
        var normal=Inject(v,"bean",Genes(2,4,2,2),2);  // ↳ Normale Vaterlinie ohne Vorsprung und Pause.
        int d0=v.F.Day;var mother=Sow(v,m,"bean");int parent=v.At(house)!.Id;  // ↳ Mutter mit Handelssaat.
        Ok(v.PlanBloom(mother.Id,parent,normal.Id));  // ↳ Plan für das Gewächshaus.
        var plan=v.BloomPlans()[0].Plan;  // ↳ Der neue Plan.
        Check(plan.Sow==d0+1&&plan.Bloom==d0+3,$"Aussaat unter Glas einen Tag später · Saat {plan.Sow}, Blüte {plan.Bloom}");  // ↳ Bis 1.5.0.0 nannte der Plan den Tag einer Freilandsaat.
        while(v.F.Day<plan.Sow)Night(v);  // ↳ Bis zum geplanten Aussaattag.
        var bed=Sow(v,house,"bean",normal.Id);  // ↳ Pünktliche Aussaat unter Glas.
        Check(v.BloomDay(bed)==plan.Bloom&&v.BloomDay(mother)==plan.Bloom,"Gemeinsame Blüte unter Glas");  // ↳ Beide blühen am angekündigten Tag.
        v=Reload(v);  // ↳ Plan und Gewächshaus überstehen das Laden.
        return $"Elternbestand unter Glas an Tag {plan.Sow} gesät, gemeinsame Blüte an Tag {plan.Bloom}";  // ↳ Teil der Erfolgszeile.
    }  // ↳ Ende von Glass
    static void Planned(Valley v,int[] ids,int line){  // ↳ Beschädigte Blühpläne werden abgewiesen.
        BloomPlan First(Valley x)=>x.Diary.Bank!.Blooms![0];  // ↳ Der erste gespeicherte Plan.
        Rejected(v,x=>First(x).Bed=First(x).Mother,"Mutter als Elternbestand");  // ↳ Zwei verschiedene Beete.
        Rejected(v,x=>x.Diary.Bank!.Blooms!.Add(new(){Crop="bean",Mother=ids[0],Started=First(x).Started,Bed=First(x).Bed,Line=line,Sow=First(x).Sow,Bloom=First(x).Bloom,Made=First(x).Made}),"Zwei Pläne für ein Beet");  // ↳ Ein Beet, ein Plan.
        Rejected(v,x=>First(x).Line=x.SeedLines("pea").First().Id,"Erbsenlinie im Bohnenplan");  // ↳ Linie und Art passen zusammen.
        Rejected(v,x=>First(x).Checked=x.F.Day+1,"Korrektur in der Zukunft");  // ↳ Korrigiert wird an einem vergangenen oder heutigen Tag.
        Rejected(v,x=>First(x).Bloom=First(x).Made+40,"Blüte weit nach dem Plan");  // ↳ Höchstens eine Wachstumsrunde voraus.
        Rejected(v,x=>First(x).Crop="radish","Radieschenplan");  // ↳ Nur züchtbare Arten.
        Rejected(v,x=>x.Diary.Bank!.Blooms!.Clear(),"Leere Planliste");  // ↳ Ohne Plan fehlt das Feld.
        Rejected(v,x=>First(x).Made=x.F.Day+1,"Planung in der Zukunft");  // ↳ Geplant wird höchstens heute.
    }  // ↳ Ende von Planned

    public static void Run(){  // ↳ Führt beide Teile der Probe aus.
        rejected=0;  // ↳ Zählt die beschädigten Stände dieser Probe.
        string fruits=Fruits();  // ↳ Kürbissaat je Frucht.
        fruits+=", "+Trial();  // ↳ Ein Vergleich auf Kürbisbeeten mit eigener Linie lässt sich speichern.
        int afterFruits=rejected;  // ↳ Beschädigte Stände des ersten Teils.
        Console.WriteLine($"OK KÜRBISSAAT · {fruits}, Bestäubung vor der Blüte, Artgrenze, Spender ohne offene Blüte, Platz je Pflanze, Nachreife, Frischernte verwirft, Aussaat aus Frucht 2, Beetkosten in der Saat und Betriebsrechnung stimmt, {afterFruits} beschädigte Stände abgewiesen, Speichern und Laden in jedem Schritt");  // ↳ Erfolgszeile für BP-038.20.
        string timing=Timing();  // ↳ Abgestimmte Blütezeiten.
        timing+=", "+Late();  // ↳ Eine verspätete Aussaat ohne gemeinsame Blüte lässt sich nach der Korrektur speichern.
        timing+=", "+Glass();  // ↳ Im Gewächshaus rechnet der Plan mit dem Wachstumstag Vorsprung.
        Console.WriteLine($"OK BLÜHPLAN · {timing}, Sperrgründe für gleiche Linie, fremde Art, belegtes Beet und verpasste Aussaat, {rejected-afterFruits} beschädigte Stände abgewiesen, Speichern und Laden in jedem Schritt");  // ↳ Erfolgszeile für BP-038.22.
    }  // ↳ Ende von Run
}  // ↳ Ende von PollinationTests
