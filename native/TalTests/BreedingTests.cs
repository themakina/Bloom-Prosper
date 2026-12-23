using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Breeding (BP-038) on top of seed saving (BP-032): heredity, seed lots,
// crossing, trait effects and the breeding book, each with save and reload.
static class BreedingTests  // ↳ Definiert die Klasse BreedingTests
{  // ↳ Beginn von BreedingTests
    static void Check(bool ok,string label){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Züchtung · "+label);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void No(Result r,string part,string label)=>Check(!r.Ok&&r.Message.Contains(part),label+" · "+r.Message);  // ↳ No liefert Check(!r.Ok&&r.Message.Contains(part)…
    static void Done(Valley v){  // ↳ Definiert die Aktion Done
        int steps=0;  // ↳ Initialisiert steps mit 0
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){  // ↳ Wiederholt den Block, solange v.Busy||v.Player.Next!=null||v.Helper…
            Check(steps++<900,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
            v.Advance(.25);  // ↳ Rückt die Simulation um .25 vor
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Done
    static void Work(Valley v,Result r){Ok(r);Done(v);}  // ↳ Definiert die Aktion Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] file=ValleyStore.Encode(v);  // ↳ Initialisiert file mit ValleyStore.Encode(v)
        var other=ValleyStore.Decode(file);  // ↳ Initialisiert other mit ValleyStore.Decode(file)
        Check(file.SequenceEqual(ValleyStore.Encode(other)),"Wiedereinlesen nicht identisch");  // ↳ Prüft „Wiedereinlesen nicht identisch“
        return other;  // ↳ Liefert other
    }  // ↳ Ende von Reload
    static int rejected;  // ↳ Legt rejected vom Typ int an
    static void Rejected(Valley v,Action<Valley> damage,string label){  // ↳ Definiert die Aktion Rejected
        rejected++;  // ↳ Erhöht rejected um eins
        var copy=Reload(v);  // ↳ Initialisiert copy mit Reload(v)
        damage(copy);  // ↳ Ruft damage mit copy auf
        try{ValleyStore.Encode(copy);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){return;}  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Züchtung · beschädigter Stand gespeichert · "+label);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Rejected
    static int Genes(int yield,int taste,int pace,int hardiness,int first=2,int second=2){  // ↳ Definiert Genes mit Rückgabetyp int
        int genes=0;  // ↳ Initialisiert genes mit 0
        int[] levels=[yield,taste,pace,hardiness];  // ↳ Initialisiert levels mit [yield,taste,pace,hardiness]
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            genes=Genome.With(genes,2*i,Math.Min(2,levels[i]));  // ↳ Setzt genes auf Genome.With(genes,2*i,Math.Min(2,levels[i]…
            genes=Genome.With(genes,2*i+1,levels[i]-Math.Min(2,levels[i]));  // ↳ Setzt genes auf Genome.With(genes,2*i+1,levels[i]-Math.Min…
        }  // ↳ Ende von Zählschleife
        return Genome.With(Genome.With(genes,Genome.TraitLoci,first),Genome.TraitLoci+1,second);  // ↳ Liefert Genome.With(Genome.With(genes,Genome…
    }  // ↳ Ende von Genes
    // A line as an earlier game would have left it: its parent is no longer in the book.
    static Strain Inject(Valley v,string crop,int genes,int seeds,int grade=1){  // ↳ Definiert Inject mit Rückgabetyp Strain
        var bank=v.Diary.Bank??=new();  // ↳ Initialisiert bank mit v.Diary.Bank??=new()
        var line=new Strain{Id=bank.Next+1,Crop=crop,Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
            Seeds=seeds,Grade=seeds*grade,Saved=Math.Max(1,seeds)};  // ↳ Setzt Seeds auf seeds
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);  // ↳ Ergänzt bank.Next um 2
        v.F.Seeds[crop]+=seeds;  // ↳ Ergänzt v.F.Seeds[crop] um seeds
        return line;  // ↳ Liefert line
    }  // ↳ Ende von Inject
    static Tile Bed(Valley v,Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Bed liefert v.F.Find(v.At(at)!.Id)!
    static Tile Sow(Valley v,Cell at,string crop,int line=0,int density=0){  // ↳ Definiert Sow mit Rückgabetyp Tile
        if(v.At(at)==null)Work(v,v.Order("hoe",at));  // ↳ Ruft Work auf, falls v.At(at)==null
        Ok(v.ChooseSeed(crop,line));  // ↳ Ruft Ok auf
        if(line==0){  // ↳ Führt den Zweig aus, wenn line==0
            int missing=Planting.For(Valley.Content.Goods[crop],density).Portions-v.TradeStock(crop);  // ↳ Initialisiert missing mit Planting.For(Valley.Content.Goods[crop]…
            if(missing>0)Ok(v.Buy(crop,missing));  // ↳ Ruft Ok mit v.Buy(crop,missing) auf, falls missing>0
        }  // ↳ Ende von Bedingung line==0
        Work(v,v.Order("sow",at,crop,density));  // ↳ Ruft Work auf
        var bed=Bed(v,at);  // ↳ Initialisiert bed mit Bed(v,at)
        Check(bed.Crop==crop&&(line==0?v.StrainOf(bed).Trade:v.StrainOf(bed).Id==line),"Aussaat "+crop);  // ↳ Prüft bed.Crop==crop&&(line==0?v…
        return bed;  // ↳ Liefert bed
    }  // ↳ Ende von Sow
    static void Night(Valley v,Func<Tile,bool>? dry=null,bool sun=false){  // ↳ Definiert die Aktion Night
        foreach(var t in v.F.Tiles){  // ↳ Verarbeitet jedes t aus v.F.Tiles
            t.Weed=false;t.Care=0;  // ↳ Setzt t.Weed auf false
            if(t.Crop!="")t.Soil.Moisture=dry?.Invoke(t)==true?0:100;  // ↳ Setzt t.Soil.Moisture auf je nach dry?.Invoke(t)==true entweder 0 oder 100, falls t.Crop!=""
        }  // ↳ Ende von Schleife über v.F.Tiles
        if(sun)v.F.Weather="sun";  // ↳ Setzt v.F.Weather auf "sun", falls sun
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
    }  // ↳ Ende von Night
    static int Ripen(Valley v,Cell at,int extra=0){  // ↳ Definiert Ripen mit Rückgabetyp int
        int nights=0;  // ↳ Initialisiert nights mit 0
        while(!Bed(v,at).Ready){Check(nights++<12,"Reife bleibt aus");Night(v);}  // ↳ Wiederholt den Block, solange !Bed(v,at).Ready
        for(int i=0;i<extra;i++)Night(v);  // ↳ Wiederholt den Schritt, solange i<extra
        return nights;  // ↳ Liefert nights
    }  // ↳ Ende von Ripen

    static void Heredity(){  // ↳ Definiert die Aktion Heredity
        foreach(string crop in new[]{"pea","bean"})foreach(uint seed in new uint[]{1,61,263,90210}){  // ↳ Verarbeitet jedes crop aus new[]{"pea","bean"}
            int trade=Genome.Founder(seed,crop);  // ↳ Initialisiert trade mit Genome.Founder(seed,crop)
            Check(Genome.Valid(trade)&&Enum.GetValues<Trait>().All(t=>Genome.Score(trade,t)==2)&&Genome.Stability(trade)<=10&&  // ↳ Prüft „Handelssaat“
                Genome.Rarity(trade,false)==0&&!Genome.Recessive(trade,0)&&!Genome.Recessive(trade,1)&&Genome.Carrier(trade,0),"Handelssaat");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über new uint[]{1,61,263,90210}
        int hybrid=Genome.Founder(61,"pea");  // ↳ Initialisiert hybrid mit Genome.Founder(61,"pea")
        (int,bool)[] Family(uint seed,string crop)=>Enumerable.Range(0,12).Select(n=>Genome.Offspring(seed,crop,hybrid,hybrid,n)).ToArray();  // ↳ Definiert die lokale Funktion Family
        var family=Family(61,"pea");  // ↳ Initialisiert family mit Family(61,"pea")
        Check(family.SequenceEqual(Family(61,"pea"))&&family.Distinct().Count()>=8&&  // ↳ Prüft „Gleiche Eltern und Welt“
            !family.SequenceEqual(Family(62,"pea"))&&!family.SequenceEqual(Family(61,"bean")),"Gleiche Eltern und Welt");  // ↳ Ergänzt die Argumente von Check
        int[] split=new int[3];  // ↳ Initialisiert split mit new int[3]
        int mutants=0,draws=0;  // ↳ Legt mutants, draws vom Typ int an
        for(uint seed=1;seed<=40;seed++)for(int n=0;n<100;n++){  // ↳ Wiederholt den Schritt, solange seed<=40
            var (child,mutant)=Genome.Offspring(seed,"pea",hybrid,hybrid,n);  // ↳ Setzt var (child,mutant) auf Genome.Offspring(seed,"pea",hybrid,hybrid…
            Check(Genome.Valid(child),"Erbgang");  // ↳ Prüft „Erbgang“
            draws++;  // ↳ Erhöht draws um eins
            if(mutant){mutants++;continue;}  // ↳ Führt den Zweig aus, wenn mutant
            for(int i=0;i<Genome.TraitLoci;i++)split[Genome.At(child,i)]++;  // ↳ Wiederholt den Schritt, solange i<Genome.TraitLoci
            // The forecast shown before a cross never promises less or more than the draw can give.
            var (next,odd)=Genome.Offspring(seed,"pea",child,hybrid,n);  // ↳ Setzt var (next,odd) auf Genome.Offspring(seed,"pea",child,hybrid,n…
            if(!odd)foreach(var trait in Enum.GetValues<Trait>()){  // ↳ Führt den Zweig aus, wenn !odd
                var (low,high)=Genome.Range(child,hybrid,trait);  // ↳ Setzt var (low,high) auf Genome.Range(child,hybrid,trait)
                Check(Genome.Score(next,trait)>=low&&Genome.Score(next,trait)<=high,"Aussicht der Nachkommen");  // ↳ Prüft „Aussicht der Nachkommen“
            }  // ↳ Ende von Schleife über Enum.GetValues<Trait>()
        }  // ↳ Ende von Zählschleife
        Check(Genome.Range(hybrid,hybrid,Trait.Yield)==(0,4),"Aussicht der Hybridsaat");  // ↳ Prüft „Aussicht der Hybridsaat“
        double total=split.Sum();  // ↳ Initialisiert total mit die Summe für split
        Check(Math.Abs(split[1]/total-.5)<.02&&Math.Abs(split[0]/total-.25)<.02&&Math.Abs(split[2]/total-.25)<.02,"Spaltung 1:2:1");  // ↳ Prüft „Spaltung 1:2:1“
        Check(mutants*Genome.MutationOdds>draws/2&&mutants*Genome.MutationOdds<draws*2,"Mutationsrate");  // ↳ Prüft „Mutationsrate“
        // Pure lines breed true, their cross is uniform and mixed exactly where the parents differ.
        int rich=Genes(4,4,0,0,2,0),hardy=Genes(0,0,4,4,0,2),f1=0;  // ↳ Legt rich, hardy, f1 vom Typ int an
        for(int i=0;i<Genome.Loci;i++)f1=Genome.With(f1,i,Genome.At(rich,i)/2+Genome.At(hardy,i)/2);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        int changed=0;  // ↳ Initialisiert changed mit 0
        for(int n=0;n<240;n++){  // ↳ Wiederholt den Schritt, solange n<240
            var (self,odd)=Genome.Offspring(61,"pea",rich,rich,n);  // ↳ Setzt var (self,odd) auf Genome.Offspring(61,"pea",rich,rich,n)
            var (cross,rare)=Genome.Offspring(61,"pea",rich,hardy,n);  // ↳ Setzt var (cross,rare) auf Genome.Offspring(61,"pea",rich,hardy,n)
            if(odd){  // ↳ Führt den Zweig aus, wenn odd
                changed++;  // ↳ Erhöht changed um eins
                Check(Enumerable.Range(0,Genome.Loci).Count(i=>Genome.At(self,i)!=Genome.At(rich,i))==1&&  // ↳ Prüft „Mutation ändert eine Anlage“
                    Enumerable.Range(0,Genome.Loci).Sum(i=>Math.Abs(Genome.At(self,i)-Genome.At(rich,i)))==1,"Mutation ändert eine Anlage");  // ↳ Verknüpft die Teilausdrücke mit ==
            }else Check(self==rich,"Reine Linie bleibt sortenecht");  // ↳ Ende von Bedingung odd
            if(!rare)Check(cross==f1,"Einheitliche F1");  // ↳ Prüft „Einheitliche F1“, falls !rare
        }  // ↳ Ende von Zählschleife
        Check(Genome.Range(rich,rich,Trait.Yield)==(4,4)&&Genome.Range(rich,hardy,Trait.Pace)==(2,2)&&  // ↳ Prüft „Aussicht reiner Linien“
            Valley.Prospect(new Strain{Genes=rich},new Strain{Genes=rich})=="Ertrag 5   ·   Geschmack 5   ·   Wuchstempo 1   ·   Widerstandskraft 1","Aussicht reiner Linien");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(changed>0&&Genome.Stability(rich)==100&&Genome.Stability(f1)==0&&  // ↳ Prüft „Uniformität“
            Enum.GetValues<Trait>().All(t=>Genome.Score(f1,t)==2)&&!Genome.Recessive(f1,0)&&!Genome.Recessive(f1,1),"Uniformität");  // ↳ Ruft All auf
        Check(Genome.YieldShift(4,0)==1&&Genome.YieldShift(4,1)==1&&Genome.YieldShift(3,0)==1&&Genome.YieldShift(3,1)==0&&  // ↳ Prüft „Ertragsstufen“
            Genome.YieldShift(2,1)==0&&Genome.YieldShift(1,0)==0&&Genome.YieldShift(1,1)==-1&&Genome.YieldShift(0,0)==-1,"Ertragsstufen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Genome.Head(4,false)==1&&Genome.Head(3,false)==1&&Genome.Head(3,true)==0&&Genome.Head(4,true)==1&&Genome.Head(2,false)==0&&  // ↳ Prüft „Reifestufen“
            Genome.Head(1,false)==-1&&Genome.Head(1,true)==0&&Genome.Head(0,true)==-1,"Reifestufen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(Genome.Burden(20,4)==14&&Genome.Burden(20,2)==20&&Genome.Burden(20,0)==26&&Genome.Spare(4)==2&&Genome.Spare(2)==0,"Belastbarkeit");  // ↳ Prüft „Belastbarkeit“
        Check(Genome.Rarity(Genes(2,2,2,2,0,2),false)==1&&Genome.Rarity(Genes(4,2,2,2,0,0),false)==3&&  // ↳ Prüft „Seltenheit“
            Genome.Rarity(Genes(2,2,2,2),true)==1&&Genome.Rarity(Genes(4,4,2,2),false)==1&&Genome.Rarity(Genes(4,4,4,2),false)==2,"Seltenheit");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK ZÜCHTUNG Erbgang · {draws} Nachkommen aus 40 Welten, Spaltung {split[0]}:{split[1]}:{split[2]}, {mutants} Mutationen, reine Linien sortenecht, einheitliche F1, gleiche Eltern und Welt ergeben gleiche Kinder");  // ↳ Gibt $"OK ZÜCHTUNG Erbgang · {draws}… aus
    }  // ↳ Ende von Heredity

    static void StorageLife(){  // ↳ Frische eigene Saat über zwei Jahreswechsel verfolgen.
        var v=Valley.Create(61);v.F.Money=400;v.Game.SetLength(7);  // ↳ Vier kurze Jahreszeiten bilden ein Spieljahr.
        Cell a=new(0,0),b=new(3,0);  // ↳ Zwei gleich große Beete für denselben Aussaatmorgen.
        int first=Sow(v,a,"pea").Id;Ripen(v,a,2);  // ↳ Die eigene Mutterpflanze bis zur Saatreife bringen.
        Work(v,v.Perform(first,"save_seed"));  // ↳ Eigene Portionen über den Spielbefehl gewinnen.
        var line=v.SeedLines("pea").Single();int id=line.Id;  // ↳ Die ursprüngliche Linie bleibt Maßstab für Herkunft und Anlagen.
        Check(line is {Storage:0,Wear:0,Seeds:2,SeedGrade:1},$"Saat aus eigener Ernte · {line.Seeds} × Güte {line.SeedGrade}, Lagerzeit {line.Storage}");  // ↳ Volle Keimkraft ohne Zeit vor der Ernte.
        int best=Inject(v,"bean",Genome.Founder(61,"bean"),1,2).Id;  // ↳ Ein alter Hof ohne Lagerdaten beginnt mit der belegten ursprünglichen Güte.
        for(int i=0;i<27;i++)Night(v);  // ↳ Unmittelbar vor der Jahresgrenze anhalten.
        Check(line.Wear==0&&line.StoredSeasons==3,"Keine vorzeitige Abwertung");  // ↳ Ein angebrochenes Jahr reicht nicht.
        v=Reload(v);Night(v);  // ↳ Den ersten Alterswechsel nach dem Laden durchlaufen.
        Check(v.Line(id) is {StoredSeasons:4,Wear:1,SowingGrade:0}&&v.Line(best)!.SowingGrade==1,"Ein Lagerjahr");  // ↳ Nur die wirksame Saatgüte sinkt.
        for(int i=0;i<28;i++)Night(v);  // ↳ Am gleichen Tag im übernächsten Jahr wieder aussäen.
        v=Reload(v);  // ↳ Auch nach einem zweiten Laden den Posten nicht verjüngen.
        Check(v.Line(id) is {StoredSeasons:8,Wear:2,SowingGrade:0,Seeds:2,SeedGrade:1} old&&old.Genes==line.Genes&&v.Line(best)!.SowingGrade==0,"Zwei Lagerjahre");  // ↳ Keine Mengenverluste und keine Änderung am Erbgut.
        Rejected(v,x=>x.Line(id)!.Storage=long.MaxValue,"Unmögliches Saatalter");  // ↳ Eine längere Lagerzeit als das Alter der Linie sperren.
        var own=Sow(v,a,"pea",id);var trade=Sow(v,b,"pea");  // ↳ Eigener Posten und Handelssaat auf demselben Hof.
        Ok(v.BeginTrial(own.Id,trade.Id,TrialQuestion.Variety));  // ↳ Beide wirksamen Ausgangswerte in einem Versuch festhalten.
        v=Reload(v);  // ↳ Die Saatgüte darf nicht durch die Restmenge neu berechnet werden.
        Check(v.Line(id) is {Storage:224,Seeds:1}&&v.History(Bed(v,a)) is {SeedGrade:0,SeedWear:2}&&  // ↳ Die verbleibende Portion bleibt zwei Jahre alt.
            v.History(Bed(v,b)) is {SeedGrade:1,SeedWear:0},"Wirksame Startgüte");  // ↳ Neue Handelssaat übernimmt keine Lagerzeiten.
        Check(v.Diary.Trials!.Runs.Single() is {A.SeedWear:2,B.SeedWear:0},"Versuchsbeete mit Lageralter");  // ↳ Die Versuchsansicht liest unveränderliche Ausgangswerte.
        Night(v);  // ↳ Beide Kulturen gleich pflegen.
        Check(v.History(Bed(v,a))!.Vigor<v.History(Bed(v,b))!.Vigor,"Keimkraft in der Folgekultur");  // ↳ Wirkung im Beet statt bloßer Anzeige.
        Console.WriteLine("OK KEIMKRAFT · eigene Erbsen, zwei Lagerjahre, Buschbohne 2 → 1 → 0, Handelssaat, Wiederanbau und Laden");  // ↳ Eigenständiger Nachweis für die Lagerwirkung.
    }  // ↳ Ende des Versuchs zur Keimkraft.

    static void SeedLots(){  // ↳ Definiert die Aktion SeedLots
        var v=Valley.Create(61);v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(61)
        Cell a=new(0,0),b=new(3,0),c=new(6,0);  // ↳ Legt a, b, c vom Typ Cell an
        var bed=Sow(v,a,"pea");  // ↳ Initialisiert bed mit Sow(v,a,"pea")
        Check(v.Diary.Bank==null&&v.StrainOf(bed) is {Trade:true,Id:0}&&v.TraitsOf("pea") is {Yield:2,Own:false,Line:0}&&  // ↳ Prüft „Handelssaat ohne Zuchtbuch“
            v.TraitsOf("radish") is {Taste:2,Own:false}&&v.BreedingRecord().Lines==0,"Handelssaat ohne Zuchtbuch");  // ↳ Ruft v.TraitsOf mit "radish" auf
        Ripen(v,a,2);  // ↳ Ruft Ripen auf
        int units=v.Game.HarvestUnits(Bed(v,a)),source=Bed(v,a).Id;  // ↳ Legt units, source vom Typ int an
        var preview=v.ActionsAt(source).Single(x=>x.Key=="save_seed");  // ↳ Initialisiert preview mit den eindeutigen Treffer aus v.ActionsAt(source)
        Check(preview.Ready&&preview.Effect.Contains($"{units} Saatportionen")&&v.Player.Jobs.Count==0,  // ↳ Prüft „Handgriff nennt den tatsächlichen Ertrag vor der Buchung“
            "Handgriff nennt den tatsächlichen Ertrag vor der Buchung");  // ↳ Übergibt "Handgriff nennt den tatsächlichen Ertrag…
        Work(v,v.Perform(source,"save_seed"));  // ↳ Ruft Work auf
        Check(v.Message.Contains("2 Saatportionen")&&v.Message.Contains("Neue Linie")&&v.Message.Contains("Selbstung"),"Meldung · "+v.Message);  // ↳ Prüft v.Message.Contains("2…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var line=v.SeedLines("pea").Single();  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.SeedLines("pea")
        var hybrid=v.TradeSeed("pea");  // ↳ Initialisiert hybrid mit v.TradeSeed("pea")
        var (genes,mutant)=Genome.Offspring(v.S.Seed,"pea",hybrid.Genes,hybrid.Genes,0);  // ↳ Setzt var (genes,mutant) auf Genome.Offspring(v.S.Seed,"pea",hybrid…
        Check(units==2&&line.Seeds==2&&line.Saved==2&&line.Generation==1&&line.Filial==2&&hybrid.Id>0&&line.Dam==hybrid.Id&&line.Sire==0&&  // ↳ Prüft „Erste eigene Linie“
            line.Genes==genes&&line.Mutant==mutant&&line.Born==v.F.Day&&line.Bed==source&&v.TradeStock("pea")==0&&v.F.Seeds["pea"]==2&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.Diary.OwnSeeds["pea"]==2&&v.BreedingRecord().Lines==1&&v.BreedingLog().Any(n=>n.Kind==BreedingEvent.Line&&n.Line==line.Id),"Erste eigene Linie");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Origin(line).Contains("Selbstung")&&v.Origin(line).Contains("Handelssaat")&&v.Origin(line).Contains($"Beet {source}")&&  // ↳ Prüft „Herkunft und Stammbaum“
            v.Origin(hybrid).Contains("Handel")&&v.Pedigree(line.Id) is [{Depth:0},{Depth:1,Line.Founder:true}],"Herkunft und Stammbaum");  // ↳ Sucht "Handel" in v.Origin(hybrid)
        Check(v.SeedPlan("pea",0) is {Ok:true,Free:2} own&&own.Line==line.Id,"Eigene Saat ohne Handelssaat");  // ↳ Prüft „Eigene Saat ohne Handelssaat“
        Ok(v.Buy("pea",1));  // ↳ Ruft Ok mit v.Buy("pea",1) auf
        Check(v.SeedPlan("pea",0).Line==0&&v.TradeStock("pea")==1&&v.SeedPlan("pea",1) is {Ok:true} dense&&dense.Line==line.Id,  // ↳ Prüft „Handelssaat zuerst, Dichtsaat aus einem Posten“
            "Handelssaat zuerst, Dichtsaat aus einem Posten");  // ↳ Übergibt "Handelssaat zuerst, Dichtsaat aus einem…
        var split=v.PointSeedStock("pea",3);  // ↳ Zwei eigene Portionen und eine Handelssaat reichen nicht als ein Posten.
        Check(split is {Free:3,Required:3,Missing:0,Ready:false,Lot:{Ok:false,Line:0,Free:1}},"Geteilte Posten sperren Punkte trotz ausreichender Summe");  // ↳ Auch bei voller Deckung in der Summe darf der Kern die Linien nicht vermischen.
        Check(v.PointSeedStock("pea",2) is {Ready:true,Lot.Free:2} whole&&whole.Lot.Line==line.Id,"Ganze Linie für zwei Portionen");  // ↳ Die automatische Wahl findet eine ausreichend große Linie.
        No(v.ChooseSeed("pea",999),"Zuchtbuch","Fremde Linie");  // ↳ Meldet die Ablehnung „Zuchtbuch“
        No(v.ChooseSeed("bean",line.Id),"Zuchtbuch","Falsche Kultur");  // ↳ Meldet die Ablehnung „Zuchtbuch“
        Work(v,v.Order("hoe",b));Work(v,v.Order("hoe",c));  // ↳ Ruft Work auf
        Ok(v.ChooseSeed("pea",line.Id));v=Reload(v);  // ↳ Ruft Ok auf
        Ok(v.Order("sow",a,"pea"));Ok(v.Order("sow",b,"pea"));  // ↳ Ruft Ok mit v.Order("sow",a,"pea") auf
        Check(v.Player.Jobs.Where(j=>j.Tool=="sow").All(j=>j.Line==line.Id)&&v.FreeOf("pea",line.Id)==0&&v.FreeSeed("pea")==1,"Vormerkung je Posten");  // ↳ Prüft „Vormerkung je Posten“
        var held=v.PointSeedStock("pea",1);  // ↳ Beide zuvor bestätigten Aufträge beanspruchen die selbst gezüchtete Linie.
        Check(held is {Free:1,Reserved:2,Ready:false,Lot.Free:0}&&held.Lot.Line==line.Id,"Gewählte Linie für Punkte gesperrt");  // ↳ Die übrige Handelssaat darf den Engpass nicht verbergen.
        No(v.Order("sow",c,"pea"),"andere Saat","Gewählter Posten wird nie still ersetzt");  // ↳ Meldet die Ablehnung „andere Saat“
        v=Reload(v);v.Cancel();Done(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FreeOf("pea",line.Id)==2&&v.F.Seeds["pea"]==3,"Storno gibt den Posten frei");  // ↳ Prüft „Storno gibt den Posten frei“
        Check(v.PointSeedStock("pea",2) is {Free:3,Reserved:0,Ready:true,Lot.Free:2},"Storno gibt die Linie für Punkte frei");  // ↳ Die Übersicht bildet die Freigabe nach Speichern und Abbruch ab.
        Console.WriteLine("OK PUNKTPOSTEN · drei Portionen in zwei Posten, Auswahl einer Linie, zwei reserviert, Laden und Freigabe nach Storno");  // ↳ Die Kernprobe unabhängig vom Bedienweg nachweisen.
        Work(v,v.Order("sow",a,"pea"));v=Reload(v);  // ↳ Ruft Work auf
        Check(v.StrainOf(Bed(v,a)).Id==line.Id&&v.Line(line.Id) is {Seeds:1,Sown:1}&&v.F.Seeds["pea"]==2&&v.ChosenSeed("pea")==line.Id,"Aussaat aus dem Posten");  // ↳ Prüft „Aussaat aus dem Posten“
        Work(v,v.Order("sow",b,"pea"));  // ↳ Ruft Work auf
        Check(v.Line(line.Id)!.Seeds==0&&v.ChosenSeed("pea")==0&&v.SeedPlan("pea",0).Line==0,"Aufgebrauchter Posten gibt die Wahl frei");  // ↳ Prüft „Aufgebrauchter Posten gibt die Wahl frei“
        Work(v,v.Order("sow",c,"pea"));  // ↳ Ruft Work auf
        Check(v.StrainOf(Bed(v,c)).Trade&&v.F.Seeds["pea"]==0,"Handelssaat daneben");  // ↳ Prüft „Handelssaat daneben“
        Ripen(v,a);Ripen(v,c);  // ↳ Ruft Ripen auf
        int own1=v.Game.HarvestUnits(Bed(v,a));  // ↳ Initialisiert own1 mit v.Game.HarvestUnits(Bed(v,a))
        Work(v,v.Order("harvest",a));Work(v,v.Order("harvest",c));v=Reload(v);  // ↳ Ruft Work auf
        var bred=v.S.Lots.Single(l=>l.Source==Bed(v,a).Id);  // ↳ Initialisiert bred mit den eindeutigen Treffer aus v.S.Lots
        var plain=v.S.Lots.Single(l=>l.Source==Bed(v,c).Id);  // ↳ Initialisiert plain mit den eindeutigen Treffer aus v.S.Lots
        var traits=v.TraitsOf(bred)!;  // ↳ Initialisiert traits mit v.TraitsOf(bred)!
        line=v.Line(line.Id)!;  // ↳ Setzt line auf v.Line(line.Id)!
        Check(bred.Line==line.Id&&bred.N==own1&&traits.Line==line.Id&&traits.Own&&traits.Yield==line.Score(Trait.Yield)&&  // ↳ Prüft „Sorte der Charge“
            traits.Taste==line.Score(Trait.Taste)&&traits.TasteScore==25*traits.Taste&&traits.Stability==line.Stability&&  // ↳ Verknüpft die Teilausdrücke mit ==
            plain.Line==0&&v.TraitsOf(plain) is {Own:false,Line:0}&&line.Picked==own1&&v.StrainOf(Bed(v,a)).Id==line.Id,"Sorte der Charge");  // ↳ Verknüpft die Teilausdrücke mit ==
        Rejected(v,x=>x.Diary.Bank!.Lines.First(l=>!l.Founder).Seeds+=1,"Bestand ohne Saat");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Bank!.Lines[^1].Genes|=3,"Unmögliche Anlage");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.S.Lots[x.S.Lots.IndexOf(x.S.Lots.Single(l=>l.Line!=0))]=x.S.Lots.Single(l=>l.Line!=0) with{Line=999},"Charge fremder Linie");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Nature!.Beds[Bed(x,a).Id].Line=999,"Beet fremder Linie");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Bank!.Sow["pea"]=999,"Wahl fremder Linie");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Bank=null,"Verweise ohne Zuchtbuch");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Bank!.Lines[^1].Name="Zu früh",x=>x.Diary.Bank!.Lines[^1].Stability<SeedBank.NameStability,"Name ohne Stabilität");  // ↳ Ruft Rejected auf
        Console.WriteLine($"OK ZÜCHTUNG Saatgutbank · Handelssaat, erste Linie mit {units} Portionen, Herkunft, Postenwahl, Vormerkung, Storno, Aufbrauchen, Sorte der Erntecharge, {rejected} beschädigte Stände abgewiesen, Speichern und Laden in jedem Schritt");  // ↳ Gibt $"OK ZÜCHTUNG Saatgutbank ·… aus
    }  // ↳ Ende von SeedLots
    static void Rejected(Valley v,Action<Valley> damage,Func<Valley,bool> applies,string label){  // ↳ Definiert die Aktion Rejected
        if(applies(v))Rejected(v,damage,label);  // ↳ Ruft Rejected auf, falls applies(v)
    }  // ↳ Ende von Rejected

    internal static Valley HintFarm(bool second=false){  // ↳ Derselbe kleine Prüfhof dient dem Speichervergleich und den Erntehinweisen.
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Die feste Welt hat Platz für drei gleich große Erbsenbeete nebeneinander.
        int need=Planting.For(Valley.Content.Goods["pea"],0).Portions;  // ↳ Verwendet die echte Saatmenge für vier Quadratmeter.
        var line=Inject(v,"pea",Genome.Founder(v.S.Seed,"pea"),need);  // ↳ Eine eigene Linie liefert den Pollen mit den gleichen Erbanlagen wie die Handelssaat.
        v.F.Seeds["pea"]+=2*need;  // ↳ Die beiden übrigen Beete erhalten gewöhnliche Saat.
        Cell mother=new(0,0),father=new(2,0),third=new(4,0);  // ↳ Die erste Position wäre ohne Schutz das vorrangige Ernteziel.
        foreach(var at in new[]{mother,father,third})Ok(v.Order("hoe",at));  // ↳ Die Auftragsfolge legt die Reihenfolge der Beetnummern fest.
        Done(v);Sow(v,father,"pea",line.Id);Sow(v,mother,"pea");Sow(v,third,"pea");  // ↳ Die Aussaat ordnet den Beeten die tatsächlichen Saatposten zu.
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}  // ↳ Die Testkopie beginnt am gemeinsamen Blühtag ohne Wasserstress.
        Work(v,v.Cross(mother,Bed(v,father).Id));  // ↳ Bestäubt die Mutter über einen regulären Arbeitsauftrag.
        if(second)Work(v,v.Cross(third,Bed(v,father).Id));  // ↳ Die Gegenprobe schützt eine weitere Kreuzung desselben Pollenspenders.
        foreach(var t in v.F.Tiles)t.Age=t.Definition.Days;  // ↳ Alle drei Beete sind frisch erntereif, ihre Saat benötigt noch zwei Nächte.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Der erreichte Verkaufsstand aktiviert den Tageshinweis auf einem laufenden Hof.
        Check(v.F.Tiles.Count==3&&v.F.Tiles.All(t=>t.Ready&&v.Game.HarvestUnits(t)==2)&&v.F.Tiles.Select(t=>v.Game.Grade(t)).Distinct().Count()==1,"Drei gleich gute Ernten zu je zwei Stück");  // ↳ Kein Mengenunterschied darf aus der Kultur oder Güte stammen.
        return v;  // ↳ Nur die Testkopie verlässt die Vorbereitung.
    }  // ↳ Ende der reproduzierbaren Ausgangslage.

    // Befund der Codeprüfung vom 20.12.: Während eine Kreuzung für Saat nachreift, nannte „Heute am Hof“ mehrere Nächte
    // nur das Stehenlassen, auch wenn Ware heute Nacht verdarb oder ein Beet Wasser brauchte (BP-136.07, BP-038.09).
    static void CrossUrgency(){  // ↳ Die Kreuzung bleibt sichtbar, verdeckt aber keine dringende Arbeit mehr.
        Cell mother=new(0,0),freed=new(-3,0),third=new(4,0);  // ↳ Dieselben Beete wie in der Probe der Erntehinweise, dazu ein neues Beet links daneben.
        var v=HintFarm();Work(v,v.Area("harvest",mother,third));v=Reload(v);  // ↳ Vier freie Stück liegen im Haus, die Mutter reift weiter für Saat.
        int dam=Bed(v,mother).Id;  // ↳ Die Mutter behält ihre Beetnummer in jeder Kopie.
        var calm=v.NextStep();  // ↳ Ohne dringende Arbeit bleibt der Hinweis auf die Kreuzung stehen.
        Check(calm.Waiting&&calm.Site==dam&&calm.Title=="Kreuzung für Saat stehen lassen","Ohne Dringendes zuerst die Kreuzung · "+calm.Title);  // ↳ Die bisherige Auskunft bleibt erhalten.
        var spoil=Reload(v);  // ↳ Gleicher Hof, die eingelagerte Ware hält nur noch bis heute Abend.
        for(int i=0;i<spoil.S.Lots.Count;i++)spoil.S.Lots[i]=spoil.S.Lots[i] with{Until=spoil.F.Day};  // ↳ Beide Erntekörbe verderben über Nacht.
        var due=spoil.NextStep();  // ↳ Verderb ist dringender als das Stehenlassen.
        Check(due.Stage==StartStage.Stock&&due.Title=="4 Stück verderben heute Nacht","Verderb vor dem Warten auf Saatreife · "+due.Title);  // ↳ Vor der Korrektur nannte die Zeile nur die Kreuzung.
        var thirsty=Reload(v);var sown=Sow(thirsty,freed,"radish");sown.Soil.Moisture=0;  // ↳ Ein frisch gesätes Beet daneben trocknet aus.
        var water=thirsty.NextStep();  // ↳ Das trockene Beet steht vor der Kreuzung.
        Check(water.Stage==StartStage.Water&&water.Site==sown.Id,"Gießen vor dem Warten auf Saatreife · "+water.Title);  // ↳ Vor der Korrektur nannte die Zeile nur die Kreuzung.
        Bed(thirsty,mother).Ripening=2;thirsty=Reload(thirsty);  // ↳ Auch die saatreife Mutter wartet auf das trockene Beet.
        var first=thirsty.NextStep();  // ↳ Zuerst gießen, dann die Saatwahl.
        Check(first.Stage==StartStage.Water&&first.Site==Bed(thirsty,freed).Id,"Gießen vor der Saatwahl · "+first.Title);  // ↳ Die Saatwahl hat keine Frist.
        Bed(thirsty,freed).Soil.Moisture=100;thirsty=Reload(thirsty);  // ↳ Danach ist das Beet versorgt.
        var seed=thirsty.NextStep();  // ↳ Jetzt führt die Zeile zur Mutter.
        Check(seed is {Stage:StartStage.Grow,Tool:"inspect"}&&seed.Site==dam&&seed.Title==$"Saatreife auf Beet {dam}","Nach dem Gießen zur Saatreife · "+seed.Title);  // ↳ Dieselbe Rückkehr zum Mutterbeet wie bisher.
        var early=Reload(v);early.F.Stats["revenue"]=0;early.F.Stats["sold"]=0;early.S.Lots.Clear();  // ↳ Derselbe Hof vor dem ersten Verkauf, ohne Ware im Haus.
        var bed=Sow(early,freed,"radish");bed.Soil.Moisture=0;  // ↳ Auch im Lernabschnitt trocknet ein Beet aus.
        var guided=early.NextStep();  // ↳ Der Weg zum ersten Verkauf nennt das Gießen vor der Kreuzung.
        Check(!early.Established&&guided.Stage==StartStage.Water&&guided.Site==bed.Id,"Vor dem ersten Verkauf zuerst gießen · "+guided.Title);  // ↳ Beide Hofphasen folgen derselben Regel.
        bed.Soil.Moisture=100;  // ↳ Das gegossene Beet braucht heute kein Wasser mehr. Ohne Laden, denn der Hof ohne Erlös passt nicht zur Hofchronik.
        var resumed=early.NextStep();  // ↳ Ohne trockenes Beet gilt vor dem ersten Verkauf die bisherige Reihenfolge.
        Check(!early.Established&&resumed.Waiting&&resumed.Site==dam,"Vor dem ersten Verkauf nach dem Gießen die Kreuzung · "+resumed.Title);  // ↳ Die Kreuzung steht dann wieder vor Einlagern und Verkauf.
        Console.WriteLine($"OK KREUZUNG WARTET · Verderb und Gießen vor dem Stehenlassen, Saatreife nach dem Gießen, ohne Dringendes die Kreuzung an Beet {dam}, vor dem ersten Verkauf erst gießen, dann die Kreuzung");  // ↳ Meldet die geprüften Rangfolgen.
    }  // ↳ Ende der Rangfolgeprobe.
    static void PartialCross(){  // ↳ Prüft den unwiderruflichen Wechsel von Zuchtsaat zu Frischware beim ersten echten Ertrag.
        var v=Valley.Create(263);v.F.Money=200;Cell mother=new(0,0),father=new(-3,0);  // ↳ Neben der großen Mutterfläche bleibt Platz für den Spender.
        Work(v,v.PrepareBeds([new(0,0),new(5,0),new(5,4),new(0,4)],PlotStyle.Polygon));  // ↳ Zwanzig Quadratmeter erfordern mehrere Erntegänge.
        var line=Inject(v,"pea",Genome.Founder(v.S.Seed,"pea"),1);  // ↳ Der Pollenspender stammt aus einer eigenen Linie.
        v.F.Seeds["pea"]+=Planting.For(Valley.Content.Goods["pea"]).On(Bed(v,mother).SquareMetres).Portions;  // ↳ Stellt die Handelssaat für die vollständige Fläche bereit.
        var donor=Sow(v,father,"pea",line.Id);var dam=Sow(v,mother,"pea");  // ↳ Beide Eltern werden regulär ausgesät.
        foreach(var t in v.F.Tiles){t.Age=t.Definition.Days-1;t.Soil.Moisture=100;}  // ↳ Bereitet wie beim Tageshinweis einen gemeinsamen Blühtag vor.
        Work(v,v.Cross(mother,donor.Id));dam.Age=dam.Definition.Days;  // ↳ Nur die gekreuzte Mutter ist jetzt erntereif.
        int total=v.Game.HarvestUnits(dam),first=v.Picking(dam),seeds=v.F.Seeds["pea"];  // ↳ Ermittelt die echte Teilmenge und den unveränderten Saatbestand.
        Check(first>0&&first<total&&v.HarvestInfo(dam).Crossed,"Kreuzung vor dem ersten Korb");  // ↳ Ohne Restmenge wäre dies keine Teilernte.
        Ok(v.Order("harvest",mother));v.Cancel();Done(v);v=Reload(v);  // ↳ Allein die Zustimmung und ein Abbruch unterwegs geben die Kreuzung nicht auf.
        Check(v.Stock==0&&v.PollenOf(Bed(v,mother))?.Id==line.Id&&!v.Area("harvest",mother,mother).Ok,"Vor dem ersten Ertrag bleibt die Kreuzung geschützt");  // ↳ Automatische Ernte braucht weiterhin die bewusste Entscheidung.
        Ok(v.Order("harvest",mother));  // ↳ Bewusste Einzelernte der Mutter.
        for(int i=0;i<2000&&v.Busy&&v.InHand==0;i++)v.Advance(.05);  // ↳ Unterbricht nach dem ersten Pflücken vor dem nächsten Gang.
        Check(v.InHand==first&&Bed(v,mother).RemainingCrop==total-first,"Erster Gang und tatsächliche Restmenge");  // ↳ Der Auftrag hat erstmals Ware erzeugt.
        v=Reload(v);v.Cancel();Done(v);v=Reload(v);  // ↳ Die angefangene Lieferung kommt noch an, die Folgegänge entfallen.
        var rest=Bed(v,mother);var block=v.CanSaveSeed(rest);  // ↳ Fragt den tatsächlichen Sperrgrund bei leerem Saatlager ab.
        Check(v.Stock==first&&rest.PickedCrop==first&&rest.RemainingCrop==total-first&&v.F.Seeds["pea"]==seeds,"Nur der erste Korb im Haus");  // ↳ Der Abbruch darf weder Saat noch weitere Ware erzeugen.
        No(block,"Teilernte","Nach dem Pflücken hilft kein Warten auf Saatreife");  // ↳ Vor der Korrektur empfiehlt der Hof zwei weitere Nächte.
        Check(!v.HarvestInfo(rest).Crossed&&v.PollenOf(rest)==null&&v.BloomState(rest).Contains("Teilernte"),"Resthülsen ohne aktive Kreuzung");  // ↳ Auch ein gespeicherter Vaterverweis ist keine neue Saatfreigabe.
        Check(v.NextStep() is {Tool:"harvest"} step&&step.Site==rest.Id&&v.S.Journal.Count(s=>s.Contains("Kreuzung mit der Frischernte verworfen"))==1,"Resternte im Tageshinweis und einmalige Aufgabe der Kreuzung");  // ↳ Das Mutterbeet wird nicht mehr zum Stehenlassen empfohlen.
        Check(v.ConsultBed(rest.Id)?.FollowUp is {Tool:"harvest"} advice&&advice.Description.Contains(v.BloomState(rest)),"Pflanzenrat verweist auf die Resternte");  // ↳ Die Beratung darf keine zweite Saatentscheidung anbieten.
        var later=Reload(v);Night(later);Night(later);later=Reload(later);  // ↳ Lässt die beiden sonst nötigen Nächte in einem zweiten Verlauf verstreichen.
        Check(Bed(later,mother).Ripening==2&&later.F.Seeds["pea"]==seeds,"Zwei Nächte und unveränderte Saatmenge");  // ↳ Der gesonderte Grund muss auch bei ausgereiften Hülsen zutreffen.
        No(later.Order("save_seed",mother),"Teilernte","Keine Saat oder falsche Meldung über ein volles Saatlager");  // ↳ Prüft auch den tatsächlichen Auftrag nach erneutem Laden.
        var round=v.PlanMorning(new(CareWater.Aus,Harvest:CareHarvest.Alles),[rest.Id]);  // ↳ Die Morgenrunde darf ausschließlich den verbliebenen Ertrag einplanen.
        Check(round.Harvest==total-first,"Restmenge in der Morgenrunde");Work(v,v.StartMorning(round));v=Reload(v);  // ↳ Die automatische Wiederaufnahme braucht keine zweite Aufgabe derselben Kreuzung.
        Check(v.Stock==total&&v.F.Seeds["pea"]==seeds&&v.S.Journal.Count(s=>s.Contains("Kreuzung mit der Frischernte verworfen"))==1,"Genau eine vollständige Ernte ohne Saatgewinn und Doppelmeldung");  // ↳ Gleicht die beiden Ernteabschnitte gemeinsam ab.
        Console.WriteLine($"OK KREUZUNGSREST · {first} von {total} Erbsen, Abbruch, Laden, Tageshinweis, Saatblockade und Morgenrunde");  // ↳ Meldet die gemessene erste Ladung und die Gesamtmenge.
    }  // ↳ Ende der Teilernteprobe.
    static void HarvestHints(){  // ↳ Prüft die fachlich freien Mengen unabhängig von der Darstellung des Fensters.
        Cell mother=new(0,0),third=new(4,0);  // ↳ Die Ziele bleiben auch nach dem Laden dieselben.
        void Verify(Valley farm){  // ↳ Dieselben Abnahmen gelten vor und nach dem Laden sowie nach einem abgebrochenen Auftrag.
            var dam=Bed(farm,mother);var info=farm.HarvestInfo(dam);  // ↳ Die Mutter trägt zwei Stück, aber auch die noch unreife Kreuzung.
            Check(farm.Signs(dam)==new BedSigns(true,true,false,false)&&farm.Signs(Bed(farm,new(2,0)))==new BedSigns(true,false,false,false),"Erntekorb und Kreuzung nur gemeinsam auf der Mutter");  // ↳ Der Pollenspender bleibt als freie Ernte gekennzeichnet.
            Check(info is {Crossed:true,Units:2,Nights:2}&&info.Reason.Contains(dam.Id.ToString()),"Beetnummer und zwei Nächte für die Kreuzung");  // ↳ Eine allgemeine Warnung würde die betroffene Kreuzung nicht erkennen lassen.
            var next=farm.NextStep();  // ↳ Der laufende Betrieb muss zuerst zu einem der freien Beete führen.
            Check(next.Stage==StartStage.Ripe&&next.Site!=dam.Id&&farm.F.Find(next.Site) is {Ready:true}&&next.Title.Contains("2 Beete"),"Heute am Hof zählt nur die zwei freien Beete · "+next.Title);  // ↳ Prüft Anzahl und Ziel unabhängig voneinander.
            var staff=farm.OpenStaffTasks().Single(t=>t.Tool=="harvest"&&t.Site==dam.Id);  // ↳ Die Kreuzung bleibt auch im Personalplan sichtbar.
            Check(!staff.Wanted&&staff.Kept!="","Personal wartet auf die Entscheidung");  // ↳ Selbstständige Ernte darf keine Bestäubung aufgeben.
            var morning=farm.PlanMorning(new(Harvest:CareHarvest.Alles));  // ↳ Selbst die umfassende Morgenrunde ist keine Einzelbestätigung.
            Check(morning.Beds.Sum(b=>b.Picked)==4&&morning.Beds.Single(b=>b.Id==dam.Id).Picked==0,"Morgenrunde schützt genau zwei Stück");  // ↳ Erntemengen werden an den einzelnen Beeten verglichen.
            var quote=farm.DealQuote("pea",DealCycle.Standard,grade:0);  // ↳ Für alle Beete gilt dieselbe niedrigste Mindestgüte.
            Check(quote is {Ok:true,Growing:4,Crossed:2}&&farm.DealGrowing("pea",0,farm.F.Day)==4,"Liefervertrag trennt vier freie und zwei bedingte Stück");  // ↳ Die mögliche Aufgabe der Zucht darf keine Deckung vortäuschen.
        }  // ↳ Ende der gemeinsamen Fachprüfung.
        var v=HintFarm();Verify(v);v=Reload(v);Verify(v);  // ↳ Die ursprüngliche Abweichung trat auch nach dem Laden auf.
        int donor=v.PollenOf(Bed(v,mother))!.Id;  // ↳ Der Pollenspender muss bis zur tatsächlichen Ernte erhalten bleiben.
        Ok(v.Order("harvest",mother));v=Reload(v);v.Cancel();Done(v);  // ↳ Bricht den gezielten Ernteauftrag noch vor der Ausführung ab.
        Check(v.Stock==0&&v.PollenOf(Bed(v,mother))?.Id==donor,"Abbruch lässt die Kreuzung stehen");Verify(v);  // ↳ Die danach neu erstellte Vorschau muss wieder die Ausgangslage zeigen.
        Check(v.WorkReceipts==(0,0,0),"Abbruch meldet keine Frischernte");  // ↳ Eine Bestätigung gehört nie zum Auftrag allein.
        Work(v,v.Area("harvest",mother,third));v=Reload(v);  // ↳ Auch das Ziehen über alle drei Beete ist nur eine Sammelernte.
        Check(v.Stock==4&&v.F.Tiles.Count(t=>t.Ready)==1&&v.PollenOf(Bed(v,mother))?.Id==donor,"Vier Stück gesammelt und die Kreuzung erhalten");  // ↳ Die geschützte Mutter bleibt als einzige reife Pflanze stehen.
        var alone=v.NextStep();  // ↳ Nur die geschützte Mutter ist nach der Sammelernte noch reif.
        Check(alone.Stage==StartStage.Grow&&alone.Tool==""&&alone.Site==Bed(v,mother).Id&&alone.Detail.Contains("Saatreife"),"Saatreife am verbleibenden Beet statt Erntewerkzeug");  // ↳ Auch die Tageshilfe darf die Kreuzung nicht zur Ernte vorauswählen.
        Bed(v,mother).Ripening=1;v=Reload(v);  // ↳ Die erste Nacht reicht noch nicht für die eigene Saat.
        var night=v.NextStep();  // ↳ Nach dem Laden muss die verbleibende Zeit stimmen.
        Check(night.Waiting&&night.Site==alone.Site&&night.Detail.Contains("eine Nacht"),"Eine Nacht ohne vorzeitige Saatentscheidung");  // ↳ Die Tageshilfe wartet auf die zweite Nacht.
        Bed(v,mother).Ripening=2;v=Reload(v);  // ↳ Nur die geschützte Mutter bleibt zur Entscheidung stehen.
        var before=ValleyStore.Encode(v);var ripe=v.NextStep();  // ↳ Der Hinweis darf den gespeicherten Hof nicht verändern.
        Check(ripe is {Stage:StartStage.Grow,Tool:"inspect"}&&ripe.Site==alone.Site&&ripe.Title.Contains("Saat")&&!ripe.Title.Contains("stehen lassen")&&ripe.Detail.Contains("Jetzt Saat gewinnen."),"Nach der zweiten Nacht zurück zum Mutterbeet");  // ↳ Statt Nachtruhe oder Ernte ist allein die Ansicht verlinkt.
        Check(!v.Busy&&before.SequenceEqual(ValleyStore.Encode(v))&&v.PollenOf(Bed(v,mother))?.Id==donor,"Der Hinweis vergibt keinen Auftrag");  // ↳ Beide Nutzungen der Kreuzung bleiben offen.
        v.F.Seeds["pea"]=100_000_000;var block=v.CanSaveSeed(Bed(v,mother));var locked=v.NextStep();  // ↳ Der gefüllte Saatvorrat sperrt dieselbe reife Mutter.
        Check(!block.Ok&&locked.Waiting&&locked.Site==alone.Site&&locked.Detail.Contains(block.Message)&&!locked.Detail.Contains("Jetzt Saat gewinnen."),"Sperrgrund statt freier Saatwahl");  // ↳ Eine abgewiesene Wahl darf nicht mehr angeboten werden.
        v=ValleyStore.Decode(before);Ok(v.Order("save_seed",mother));v=Reload(v);  // ↳ Erst der ausdrückliche Auftrag entscheidet die Nutzung.
        Check(v.Busy&&v.NextStep().Tool!="inspect","Kein zweiter Verweis bei laufender Saatgewinnung");  // ↳ Die reservierte Mutter entfällt nach dem Laden.
        Console.WriteLine("OK SAATREIFE · Restnacht, Rückkehr zum Mutterbeet, volle Saat, freie Entscheidung und laufender Auftrag nach Laden");  // ↳ Der Nachweis betrifft die Tageshilfe im Spielkern.
        var choice=HintFarm(true);  // ↳ Zwei echte Bestäubungen machen ein ungewolltes Löschen benachbarter Kreuzungen sichtbar.
        Work(choice,choice.Order("harvest",mother));  // ↳ Die freie Entscheidung führt zur wirklichen Ernte.
        Check(choice.WorkReceipts==(1,0,0)&&choice.Signs(Bed(choice,mother))==default(BedSigns),"Genau eine Ernte und keine alten Beetzeichen");  // ↳ Erst der neue Posten räumt die Anzeige.
        choice=Reload(choice);  // ↳ Buchungen bleiben erhalten, die kurze Bestätigung verfällt.
        Check(choice.WorkReceipts==(0,0,0),"Keine wiederholte Erntebestätigung beim Laden");  // ↳ Das neue Spielbild beginnt ohne alte Meldung.
        Check(choice.Stock==2&&choice.PollenOf(Bed(choice,mother))==null&&choice.PollenOf(Bed(choice,third))?.Id==donor,"Zweite Kreuzung bleibt nach Einzelernte und Laden erhalten");  // ↳ Vergleicht den tatsächlichen Pollenspender und den Ertrag.
        var seed=HintFarm();Bed(seed,mother).Ripening=2;  // ↳ Gegenprobe unmittelbar vor der Saatgewinnung nach beiden Reifenächten.
        Ok(seed.Order("save_seed",mother));seed=Reload(seed);  // ↳ Ein vorgemerkter Saatauftrag bindet die Ernte auch nach dem Laden.
        Check(seed.DealQuote("pea",DealCycle.Standard,grade:0) is {Growing:4,Crossed:0},"Saatauftrag nicht zusätzlich als bedingte Ernte anbieten");  // ↳ Die bereits vergebene Mutter darf kein zweites Mal erscheinen.
        Check(seed.WorkReceipts==(0,0,0),"Keine Saatbestätigung beim Vormerken");  // ↳ Der gespeicherte Auftrag hat noch nichts eingebracht.
        Done(seed);  // ↳ Die Mutter bis zur tatsächlichen Saatgewinnung begleiten.
        Check(seed.WorkReceipts==(0,1,0)&&seed.Stock==0&&Bed(seed,mother).Crop=="","Saatgewinn ohne Frischware");  // ↳ Nur die gewählte Verwendung bestätigen.
        Console.WriteLine("OK BEETZEICHEN · reife Kreuzung, Pollenspender, Abbruch, Frischernte, Saatgewinn und Laden");  // ↳ Belegt die getrennten Zustände am echten Erbsenbeet.
        Console.WriteLine("OK ZUCHTHINWEIS · vier freie und zwei bedingte Stück, Auftrag, Laden, Abbruch, Sammelernte, zweite Kreuzung und Saatgewinnung");  // ↳ Protokolliert ausschließlich bestandene Gegenproben.
    }  // ↳ Ende der Prüfung für Hilfe und Vertragsplanung.

    static int[] Crossing(uint seed){  // ↳ Definiert Crossing mit Rückgabetyp int[]
        var v=Valley.Create(seed);v.F.Money=600;  // ↳ Initialisiert v mit Valley.Create(seed)
        var rich=Inject(v,"pea",Genes(4,0,2,2,2,2),4);  // ↳ Initialisiert rich mit Inject(v,"pea",Genes(4,0,2,2,2,2),4)
        var fine=Inject(v,"pea",Genes(0,4,2,2,0,2),4);  // ↳ Initialisiert fine mit Inject(v,"pea",Genes(0,4,2,2,0,2),4)
        Cell m=new(0,0),f=new(3,0),same=new(6,0),plain=new(0,3),second=new(3,3),bean=new(6,3);  // ↳ Legt m, f, same, plain, second, bean vom Typ Cell an
        Sow(v,m,"pea",rich.Id);Sow(v,same,"pea",rich.Id);Sow(v,f,"pea",fine.Id);  // ↳ Ruft Sow auf
        Sow(v,plain,"pea");Sow(v,second,"pea");Sow(v,bean,"bean");  // ↳ Ruft Sow auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int father=Bed(v,f).Id;  // ↳ Initialisiert father mit Bed(v,f).Id
        No(v.Cross(m,father),"blüht noch nicht","Vor der Blüte");  // ↳ Meldet die Ablehnung „blüht noch nicht“
        for(int i=0;i<3;i++)Night(v);  // ↳ Wiederholt den Schritt, solange i<3
        Check(v.InBloom(Bed(v,m))&&v.InBloom(Bed(v,f))&&v.InBloom(Bed(v,bean)),"Blühtag");  // ↳ Prüft „Blühtag“
        No(v.Cross(m,Bed(v,bean).Id),"kreuzen sich nicht","Artgrenze");  // ↳ Meldet die Ablehnung „kreuzen sich nicht“
        No(v.Cross(m,Bed(v,same).Id),"dieselbe Linie","Gleiche Linie");  // ↳ Meldet die Ablehnung „dieselbe Linie“
        No(v.Cross(plain,Bed(v,second).Id),"Handelssaat","Zwei Beete Handelssaat");  // ↳ Meldet die Ablehnung „Handelssaat“
        No(v.Cross(m,Bed(v,m).Id),"zweites","Eigener Pollen");  // ↳ Meldet die Ablehnung „zweites“
        No(v.Cross(m,999),"zweites","Unbekanntes Beet");  // ↳ Meldet die Ablehnung „zweites“
        No(v.Cross(new(9,9),father),"Beet","Kein Beet");  // ↳ Meldet die Ablehnung „Beet“
        Check(v.PollenDonors(Bed(v,m)).Count()==5&&v.PollenDonors(Bed(v,m)).Count(x=>x.Check.Ok)==3,"Elternliste mit Sperrgründen");  // ↳ Prüft „Elternliste mit Sperrgründen“
        Ok(v.Cross(m,father));  // ↳ Ruft Ok mit v.Cross(m,father) auf
        Check(v.Player.Jobs.Single() is {Tool:"cross"} job&&job.Mate==father&&job.K=="pea","Auftrag");  // ↳ Prüft „Auftrag“
        No(v.Cross(m,father),"vorgemerkt","Doppelauftrag");  // ↳ Meldet die Ablehnung „vorgemerkt“
        v.Advance(.4);v=Reload(v);Done(v);  // ↳ Rückt die Simulation um .4 vor
        Check(v.PollenOf(Bed(v,m))?.Id==fine.Id&&v.BreedingRecord().Crosses==1&&v.Message.Contains("bestäubt"),"Bestäubung · "+v.Message);  // ↳ Prüft v.PollenOf(Bed(v,m))?.Id==fine…
        No(v.Cross(m,Bed(v,plain).Id),"bereits bestäubt","Zweite Bestäubung");  // ↳ Meldet die Ablehnung „bereits bestäubt“
        // Trade seed may be a parent. A cross left in the queue is void after the night.
        Work(v,v.Cross(plain,father));  // ↳ Ruft Work auf
        var trade=v.TradeSeed("pea");  // ↳ Initialisiert trade mit v.TradeSeed("pea")
        Check(trade.Id>0&&v.PollenOf(Bed(v,plain))?.Id==fine.Id&&v.BreedingRecord().Crosses==2,"Handelssaat als Mutter");  // ↳ Prüft „Handelssaat als Mutter“
        v.F.Minutes=1439.6;  // ↳ Setzt v.F.Minutes auf 1439.6
        Ok(v.Cross(second,father));  // ↳ Ruft Ok mit v.Cross(second,father) auf
        v.Advance(1);  // ↳ Rückt die Simulation um 1 vor
        Check(v.F.Minutes<1439&&!v.Player.Jobs.Any(j=>j.Tool=="cross")&&v.PollenOf(Bed(v,second))==null,"Verblühter Auftrag");  // ↳ Prüft „Verblühter Auftrag“
        v=Reload(v);Done(v);  // ↳ Setzt v auf Reload(v)
        Ripen(v,m,2);  // ↳ Ruft Ripen auf
        Work(v,v.Order("harvest",plain));  // ↳ Ruft Work auf
        Check(v.S.Journal.Any(x=>x.Contains("verworfen"))&&v.PollenOf(Bed(v,plain))==null&&v.S.Lots.Single().Line==0,"Frischernte verwirft die Kreuzung · "+v.S.Journal[0]);  // ↳ Prüft v.S.Journal.Any(x=>x.Contains…
        Work(v,v.Order("save_seed",m));v=Reload(v);  // ↳ Ruft Work auf
        var f1=v.SeedLines("pea").First();  // ↳ Initialisiert f1 mit v.SeedLines("pea").First()
        var expected=Genome.Offspring(v.S.Seed,"pea",rich.Genes,fine.Genes,0);  // ↳ Initialisiert expected mit Genome.Offspring(v.S.Seed,"pea",rich.Genes…
        Check(f1.Dam==rich.Id&&f1.Sire==fine.Id&&f1.Crossbred&&f1.Filial==1&&f1.Generation==2&&f1.Genes==expected.Genes&&  // ↳ Prüft f1.Dam==rich.Id&&f1.Sire==fine…
            f1.Mutant==expected.Mutant&&f1.Seeds>=2&&v.Origin(f1).Contains("Kreuzung")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.BreedingLog(f1.Id).Any(n=>n.Kind==BreedingEvent.Line)&&v.BreedingLog(rich.Id).Any(n=>n.Kind==BreedingEvent.Cross),"F1 · "+v.Origin(f1));  // ↳ Ruft Any auf
        var tree=v.Pedigree(f1.Id);  // ↳ Initialisiert tree mit v.Pedigree(f1.Id)
        Check(tree.Count==5&&tree[1] is {Role:"Mutter",Line:not null}&&tree[1].Id==rich.Id&&tree[2].Line==null&&  // ↳ Prüft „Stammbaum“
            tree[3] is {Role:"Vater"}&&tree[3].Id==fine.Id,"Stammbaum");  // ↳ Ergänzt die Argumente von Check
        // Second generation: the selfed F1 segregates, same parents and world give the same family again.
        Cell g=new(9,0);  // ↳ Initialisiert g mit eine neue Instanz mit (9,0)
        Sow(v,g,"pea",f1.Id);  // ↳ Ruft Sow auf
        Ripen(v,g,2);  // ↳ Ruft Ripen auf
        Work(v,v.Order("save_seed",g));v=Reload(v);  // ↳ Ruft Work auf
        var f2=v.SeedLines("pea").First();  // ↳ Initialisiert f2 mit v.SeedLines("pea").First()
        f1=v.Line(f1.Id)!;  // ↳ Setzt f1 auf v.Line(f1.Id)!
        var again=Genome.Offspring(v.S.Seed,"pea",f1.Genes,f1.Genes,0);  // ↳ Initialisiert again mit Genome.Offspring(v.S.Seed,"pea",f1.Genes…
        Check(f2.Genes==again.Genes&&f2.Mutant==again.Mutant&&(f2.Id==f1.Id||f2.Dam==f1.Id&&f2.Sire==0&&f2.Filial==2&&f2.Generation==3)&&  // ↳ Prüft „F2“
            v.BreedingRecord().TopGeneration>=f2.Generation,"F2");  // ↳ Verknüpft die Teilausdrücke mit >=
        return [f1.Genes,f2.Genes,v.BreedingRecord().Lines,v.BreedingRecord().Crosses];  // ↳ Liefert [f1.Genes,f2.Genes,v.BreedingRecord()…
    }  // ↳ Ende von Crossing

    static void Effects(){  // ↳ Definiert die Aktion Effects
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var rich=Inject(v,"pea",Genes(4,2,2,2),5);  // ↳ Initialisiert rich mit Inject(v,"pea",Genes(4,2,2,2),5)
        var early=Inject(v,"pea",Genes(3,2,2,2),1);  // ↳ Initialisiert early mit Inject(v,"pea",Genes(3,2,2,2),1)
        var poor=Inject(v,"pea",Genes(0,2,2,2),1);  // ↳ Initialisiert poor mit Inject(v,"pea",Genes(0,2,2,2),1)
        var quick=Inject(v,"pea",Genes(2,2,4,2),1);  // ↳ Initialisiert quick mit Inject(v,"pea",Genes(2,2,4,2),1)
        var slow=Inject(v,"pea",Genes(2,2,0,2),1);  // ↳ Initialisiert slow mit Inject(v,"pea",Genes(2,2,0,2),1)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3),c6=new(6,3),c7=new(9,3);  // ↳ Legt c0, c1, c2, c3, c4, c5, c6, c7 vom Typ Cell an
        Sow(v,c0,"pea");Sow(v,c1,"pea",rich.Id);Sow(v,c2,"pea",early.Id);Sow(v,c3,"pea",poor.Id);  // ↳ Ruft Sow auf
        Sow(v,c4,"pea",quick.Id);Sow(v,c5,"pea",slow.Id);Sow(v,c6,"pea",rich.Id,1);Sow(v,c7,"pea",rich.Id,-2);  // ↳ Ruft Sow auf
        int days=Valley.Content.Goods["pea"].Days,regrow=Valley.Content.Goods["pea"].Regrow;  // ↳ Legt days, regrow vom Typ int an
        Check(Bed(v,c0).Age==0&&Bed(v,c4).Age==1&&Bed(v,c5).Age==0,"Vorsprung schneller Linien");  // ↳ Prüft „Vorsprung schneller Linien“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var first=new Dictionary<Cell,int>();  // ↳ Initialisiert first mit ein neues Objekt vom Typ Dictionary<Cell,int>
        Cell[] all=[c0,c1,c2,c3,c4,c5,c6,c7];  // ↳ Initialisiert all mit [c0,c1,c2,c3,c4,c5,c6,c7]
        for(int night=1;night<=days+2&&first.Count<all.Length;night++){  // ↳ Wiederholt den Schritt, solange night<=days+2&&first.Count<all.Length
            Night(v);  // ↳ Ruft Night mit v auf
            foreach(var c in all)if(Bed(v,c).Ready)first.TryAdd(c,night);  // ↳ Verarbeitet jedes c aus all
        }  // ↳ Ende von Zählschleife
        Check(first[c0]==days&&first[c4]==days-1&&first[c5]==days+1&&first[c1]==days,"Reifezeit · "+string.Join(",",all.Select(c=>first.GetValueOrDefault(c))));  // ↳ Prüft first[c0]==days&&first[c4]=…
        int Units(Cell c)=>v.Game.HarvestUnits(Bed(v,c));  // ↳ Definiert die lokale Funktion Units
        Check(Units(c0)==2&&Units(c1)==3&&Units(c2)==3&&Units(c3)==1&&Units(c4)==2&&Units(c7)==1,"Ertrag der ersten Ernte");  // ↳ Prüft „Ertrag der ersten Ernte“
        // Derselbe Trockenstress darf bei einer schwachen Linie keine
        // Phantomverluste und bei einer starken keine Extraeinheit erzeugen.
        var stress=Reload(v);  // ↳ Initialisiert stress mit Reload(v)
        Ok(stress.SetDryRule(2));  // ↳ Ruft Ok mit stress.SetDryRule(2) auf
        foreach(var c in new[]{c1,c3})stress.History(Bed(stress,c))!.Thirst=6;  // ↳ Verarbeitet jedes c aus new[]{c1,c3}
        var high=Bed(stress,c1);  // ↳ Initialisiert high mit Bed(stress,c1)
        var low=Bed(stress,c3);  // ↳ Initialisiert low mit Bed(stress,c3)
        Check(stress.Game.HarvestUnits(high)==1&&stress.DryLoss(high)==2&&  // ↳ Prüft „Tatsächliche Einbuße je Linie“
              stress.Game.HarvestUnits(low)==1&&stress.DryLoss(low)==0,"Tatsächliche Einbuße je Linie");  // ↳ Verknüpft die Teilausdrücke mit ==
        int lost=stress.S.Dry!.Lost;  // ↳ Initialisiert lost mit stress.S.Dry!.Lost
        Ok(stress.Order("harvest",c1));  // ↳ Ruft Ok auf
        stress=Reload(stress);Done(stress);  // ↳ Setzt stress auf Reload(stress)
        Work(stress,stress.Order("harvest",c3));  // ↳ Ruft Work auf
        Check(stress.S.Dry!.Lost==lost+2&&stress.Stock==2&&stress.S.Lots.Select(l=>l.Line).ToHashSet().SetEquals([rich.Id,poor.Id]),  // ↳ Prüft „Mindesternte, Verlust und Herkunft nach Laden“
            "Mindesternte, Verlust und Herkunft nach Laden");  // ↳ Übergibt "Mindesternte, Verlust und Herkunft nach…
        Console.WriteLine("OK LINIENERTRAG · Sechs Stressnächte, zwei Linien, Mindesternte je ein Stück, tatsächlicher Verlust zwei und null, Herkunft nach Laden");  // ↳ Gibt "OK LINIENERTRAG · Sechs… aus
        int dense=Units(c6);  // ↳ Initialisiert dense mit Units(c6)
        Check(dense==Planting.For(Bed(v,c6)).Yield+1-(Bed(v,c6).Soil.Deficit?1:0)&&dense>=3,"Dichtsaat");  // ↳ Prüft „Dichtsaat“
        foreach(var c in new[]{c0,c1,c2,c3,c4,c5,c6}){  // ↳ Verarbeitet jedes c aus new[]{c0,c1,c2,c3,c4,c5,c6}
            Work(v,v.Order("harvest",c));  // ↳ Ruft Work auf
            if(v.Stock>=6){var lot=v.S.Lots[0];Work(v,v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));}  // ↳ Führt den Zweig aus, wenn v.Stock>=6
        }  // ↳ Ende von Schleife über new[]{c0,c1,c2,c3,c4,c5,c6}
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(Bed(v,c0).Age==days-regrow&&Bed(v,c4).Age==days-regrow+1&&v.InBloom(Bed(v,c4)),"Nachwuchs mit Vorsprung");  // ↳ Prüft „Nachwuchs mit Vorsprung“
        var second=new Dictionary<Cell,int>();  // ↳ Initialisiert second mit ein neues Objekt vom Typ Dictionary<Cell,int>
        for(int night=1;night<=regrow+2&&second.Count<6;night++){  // ↳ Wiederholt den Schritt, solange night<=regrow+2&&second.Count<6
            Night(v);  // ↳ Ruft Night mit v auf
            foreach(var c in new[]{c0,c1,c2,c3,c4,c5})if(Bed(v,c).Ready)second.TryAdd(c,night);  // ↳ Verarbeitet jedes c aus new[]{c0,c1,c2,c3,c4,c5}
        }  // ↳ Ende von Zählschleife
        Check(second[c0]==regrow&&second[c4]==regrow-1&&second[c5]==regrow+1,"Nachreife");  // ↳ Prüft „Nachreife“
        Check(Units(c0)==2&&Units(c1)==3&&Units(c2)==2&&Units(c3)==1,"Ertrag der Nachernte");  // ↳ Prüft „Ertrag der Nachernte“
        // Drought stress and the line's yield meet on the same harvest. The stress takes its unit first,
        // the line then adds or removes its own, and the last unit always stays.
        Check(v.SetDryRule(2).Ok,"Regel Trockenperioden");  // ↳ Prüft „Regel Trockenperioden“
        foreach(var c in new[]{c0,c1,c3})v.History(Bed(v,c))!.Thirst=3;  // ↳ Verarbeitet jedes c aus new[]{c0,c1,c3}
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        string thirsty=$"{Units(c3)}/{Units(c0)}/{Units(c1)}";  // ↳ Initialisiert thirsty mit $"{Units(c3)}/{Units(c0)}/{Units(c1)}"
        Check(thirsty=="1/1/2"&&v.DryLoss(Bed(v,c1))==1&&v.Game.Grade(Bed(v,c1))<=1,"Trockenstress und Ertragsanlage · "+thirsty);  // ↳ Prüft thirsty=="1/1/2"&&v.DryLoss(Bed…
        Check(v.SetDryRule(0).Ok&&Units(c0)==2&&Units(c1)==3&&Units(c3)==1,"Ertrag ohne Trockenregel");  // ↳ Prüft „Ertrag ohne Trockenregel“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK ZÜCHTUNG Merkmale · Ertrag {Units(c3)}/{Units(c0)}/{Units(c1)} Stück, Dichtsaat {dense}, Einzelpflanze unverändert, Reife {first[c4]}/{first[c0]}/{first[c5]} Nächte, Nachreife {second[c4]}/{second[c0]}/{second[c5]}, unter Trockenstress {thirsty} Stück, Chargen über der Abstandsprognose speicherbar");  // ↳ Gibt $"OK ZÜCHTUNG Merkmale · Ertrag… aus
    }  // ↳ Ende von Effects

    static void Care(){  // ↳ Definiert die Aktion Care
        // Vitality of the seed follows the care of the stand, the genes do not.
        int pure=Genes(2,2,2,2);  // ↳ Initialisiert pure mit Genes(2,2,2,2)
        uint seed=Enumerable.Range(1,400).Select(i=>(uint)i).First(s=>  // ↳ Initialisiert seed mit Enumerable.Range(1,400).Select(i=>(uint)i)…
            !Genome.Offspring(s,"pea",pure,pure,0).Mutant&&!Genome.Offspring(s,"pea",pure,pure,1).Mutant);  // ↳ Verknüpft die Teilausdrücke mit &&
        var v=Valley.Create(seed);v.F.Money=600;v.F.Options.Length=7;  // ↳ Initialisiert v mit Valley.Create(seed)
        for(int i=0;i<7;i++)Ok(v.Finish());  // ↳ Wiederholt den Schritt, solange i<7
        var line=Inject(v,"pea",pure,2,2);  // ↳ Initialisiert line mit Inject(v,"pea",pure,2,2)
        var tough=Inject(v,"pea",Genes(2,2,2,4),2);  // ↳ Initialisiert tough mit Inject(v,"pea",Genes(2,2,2,4),2)
        var tender=Inject(v,"pea",Genes(2,2,2,0),2);  // ↳ Initialisiert tender mit Inject(v,"pea",Genes(2,2,2,0),2)
        Cell a=new(0,0),b=new(3,0),c=new(6,0),d=new(9,0),e=new(0,3),f=new(3,3),g=new(6,3),h=new(9,3);  // ↳ Legt a, b, c, d, e, f, g, h vom Typ Cell an
        Sow(v,a,"pea",line.Id);Sow(v,b,"pea",line.Id);  // ↳ Ruft Sow auf
        Sow(v,c,"pea");Sow(v,d,"pea",tough.Id);Sow(v,e,"pea",tender.Id);  // ↳ Ruft Sow auf
        Sow(v,f,"pea");Sow(v,g,"pea",tough.Id);Sow(v,h,"pea",tender.Id);  // ↳ Ruft Sow auf
        Check(v.History(Bed(v,a))!.SeedGrade==2&&v.History(Bed(v,c))!.SeedGrade==1&&v.Line(line.Id)!.Seeds==0,"Saatgüte des Postens");  // ↳ Prüft „Saatgüte des Postens“
        // Summer sun on a cool-season crop: two stress days cost the grade.
        var dry=new HashSet<int>{Bed(v,f).Id,Bed(v,g).Id,Bed(v,h).Id};  // ↳ Initialisiert dry mit ein neues Objekt vom Typ HashSet<int>
        int load=v.InspectPlant(Bed(v,f)) is var sample&&sample.Water>=0?0:0;  // ↳ Initialisiert load mit je nach v.InspectPlant(Bed(v,f))… entweder 0 oder 0
        v.F.Weather="sun";  // ↳ Setzt v.F.Weather auf "sun"
        foreach(var t in v.F.Tiles)t.Soil.Moisture=dry.Contains(t.Id)?0:100;  // ↳ Verarbeitet jedes t aus v.F.Tiles
        Check(v.Outlook(Bed(v,c),"pea",0).Heat,"Sommerhitze");  // ↳ Prüft „Sommerhitze“
        load=v.InspectPlant(Bed(v,f)).Burden;  // ↳ Setzt load auf v.InspectPlant(Bed(v,f)).Burden
        Night(v,t=>dry.Contains(t.Id),true);  // ↳ Ruft Night auf
        Check(Bed(v,c).Exposure==1&&Bed(v,d).Exposure==0&&Bed(v,e).Exposure==2,"Erster Stresstag");  // ↳ Prüft „Erster Stresstag“
        int plain=v.History(Bed(v,f))!.Stress,hard=v.History(Bed(v,g))!.Stress,soft=v.History(Bed(v,h))!.Stress;  // ↳ Legt plain, hard, soft vom Typ int an
        Check(load>0&&plain==Math.Max(0,load-6)&&hard==Math.Max(0,Genome.Burden(load,4)-6)&&soft==Math.Max(0,Genome.Burden(load,0)-6)&&hard<plain&&plain<soft,  // ↳ Prüft load>0&&plain==Math.Max(0,load-6…
            $"Belastung {hard}/{plain}/{soft} aus {load}");  // ↳ Übergibt $"Belastung {hard}/{plain}/{soft} aus…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Night(v,t=>dry.Contains(t.Id),true);  // ↳ Ruft Night auf
        Check(Bed(v,c).Exposure==2&&Bed(v,d).Exposure==0&&v.History(Bed(v,d))!.Spared==2,"Zweiter Stresstag");  // ↳ Prüft „Zweiter Stresstag“
        Check(v.Game.Grade(Bed(v,d))==v.Game.Grade(Bed(v,c))+1,"Güte bleibt bei robuster Linie");  // ↳ Prüft „Güte bleibt bei robuster Linie“
        Night(v,t=>dry.Contains(t.Id),true);  // ↳ Ruft Night auf
        Check(Bed(v,d).Exposure==1,"Dritter Stresstag");  // ↳ Prüft „Dritter Stresstag“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Night(v,t=>dry.Contains(t.Id),true);  // ↳ Ruft Night auf
        Check(Bed(v,d).Exposure==2&&Bed(v,d).Ready,"Vierter Stresstag");  // ↳ Prüft „Vierter Stresstag“
        // Two stands of the same pure line: one weakened, one in best condition.
        Ripen(v,a,2);Ripen(v,b,2);  // ↳ Ruft Ripen auf
        var weak=v.History(Bed(v,a))!;var best=v.History(Bed(v,b))!;  // ↳ Initialisiert weak mit v.History(Bed(v,a))!
        weak.Vigor=50;weak.Stress=80;best.Vigor=100;best.Stress=0;best.Scar=0;  // ↳ Setzt weak.Vigor auf 50
        Work(v,v.Order("save_seed",a));  // ↳ Ruft Work auf
        line=v.Line(line.Id)!;  // ↳ Setzt line auf v.Line(line.Id)!
        Check(line.Seeds==2&&line.SeedGrade==0&&line.Generation==1&&v.Message.Contains("Sortenecht"),"Schwache Saat, gleiche Anlagen · "+v.Message);  // ↳ Prüft line.Seeds==2&&line.SeedGrade=…
        Work(v,v.Order("save_seed",b));v=Reload(v);  // ↳ Ruft Work auf
        line=v.Line(line.Id)!;  // ↳ Setzt line auf v.Line(line.Id)!
        Check(line.Seeds==4&&line.Grade==4&&line.SeedGrade==1&&line.Genes==pure&&v.SeedLines("pea").Count()==3&&  // ↳ Prüft „Sortenecht nachgezogen“
            v.BreedingLog(line.Id).Count(n=>n.Kind==BreedingEvent.Seed)==2&&v.BreedingRecord().Lines==3,"Sortenecht nachgezogen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Sow(v,a,"pea",line.Id);  // ↳ Ruft Sow auf
        Check(v.History(Bed(v,a))!.SeedGrade==1&&v.Line(line.Id)!.Seeds==3,"Folgekultur");  // ↳ Prüft „Folgekultur“
        Console.WriteLine($"OK ZÜCHTUNG Pflege · Saatgüte folgt dem Bestand, Anlagen bleiben, Belastung {hard}/{plain}/{soft}, Stresstage 4/2/1 bis zum Güteverlust, sortenechter Nachbau mit Speichern und Laden");  // ↳ Gibt $"OK ZÜCHTUNG Pflege · Saatgüte… aus
    }  // ↳ Ende von Care

    static void Rot(){  // ↳ Definiert die Aktion Rot
        // A wet spell charges rot nights by the rule of the dry spell: hardy lines count fewer, tender ones one more. The chain keeps the raw count.
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);  // ↳ Initialisiert tender mit Inject(v,"pea",Genes(2,2,2,0),1)
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);  // ↳ Initialisiert firm mit Inject(v,"pea",Genes(2,2,2,3),1)
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);  // ↳ Initialisiert tough mit Inject(v,"pea",Genes(2,2,2,4),1)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);  // ↳ Legt c0, c1, c2, c3 vom Typ Cell an
        Cell[] all=[c0,c1,c2,c3];  // ↳ Initialisiert all mit [c0,c1,c2,c3]
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);  // ↳ Ruft Sow auf
        for(int night=0;all.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}  // ↳ Wiederholt den Schritt, solange all.Any(c=>!Bed(v,c).Ready)
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int First(Cell c,bool unit){  // ↳ Definiert die lokale Funktion First
            var record=v.History(Bed(v,c))!;  // ↳ Initialisiert record mit v.History(Bed(v,c))!
            for(int n=1;n<=9;n++){  // ↳ Wiederholt den Schritt, solange n<=9
                record.Rot=n;  // ↳ Setzt record.Rot auf n
                var toll=v.WetToll(Bed(v,c));  // ↳ Initialisiert toll mit v.WetToll(Bed(v,c))
                if(unit?toll.Missing>0:toll.Grade<0){record.Rot=0;return n;}  // ↳ Führt den Zweig aus, wenn unit?toll.Missing>0:toll.Grade<0
            }  // ↳ Ende von Zählschleife
            record.Rot=0;return 0;  // ↳ Setzt record.Rot auf 0
        }  // ↳ Ende von First
        string Table(bool unit)=>string.Join("/",new[]{c1,c0,c2,c3}.Select(c=>First(c,unit)));  // ↳ Definiert die lokale Funktion Table
        var rows=new List<string>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<string>
        foreach(var (rule,grade,unit) in new[]{(1,"1/2/3/4","3/4/5/6"),(2,"1/2/3/4","2/3/4/5"),(3,"1/1/2/3","1/2/3/4")}){  // ↳ Setzt Rot fort
            Ok(v.SetWetRule(rule));  // ↳ Ruft Ok mit v.SetWetRule(rule) auf
            Check(Table(false)==grade&&Table(true)==unit,$"Fäulnisschwellen Regel {rule} · Güte {Table(false)} · Stück {Table(true)}");  // ↳ Prüft Table(false)==grade&&Table(true)…
            rows.Add($"{grade} und {unit}");  // ↳ Ergänzt $"{grade} und {unit}" in rows
        }  // ↳ Ende von Rot
        // Two rot nights under the light rule: trade seed and the tender line lose the grade, the hardy lines keep it.
        int Grade(Cell c)=>v.Game.Grade(Bed(v,c));  // ↳ Definiert die lokale Funktion Grade
        int[] before=all.Select(Grade).ToArray();  // ↳ Initialisiert before mit ein Array aus all.Select(Grade)
        Ok(v.SetWetRule(1));  // ↳ Ruft Ok mit v.SetWetRule(1) auf
        foreach(var c in all)v.History(Bed(v,c))!.Rot=2;  // ↳ Verarbeitet jedes c aus all
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        string fall=string.Join(",",all.Select((c,i)=>before[i]-Grade(c)));  // ↳ Initialisiert fall mit string.Join(",",all.Select((c,i)=>before[i…
        Check(fall=="1,1,0,0"&&all.All(c=>v.History(Bed(v,c))!.Rot==2),"Zwei Fäulnisnächte · Güteverlust "+fall);  // ↳ Prüft fall=="1,1,0,0"&&all.All(c=>v…
        Check(v.RotNote(Bed(v,c0))=="Fäulnis 2 Nächte"&&v.RotNote(Bed(v,c1))=="Fäulnis 2 Nächte, zählt bei dieser Linie wie 3"&&  // ↳ Prüft „Hinweis am Beet“
              v.RotNote(Bed(v,c2))=="Fäulnis 2 Nächte, zählt bei dieser Linie wie 1"&&v.RotNote(Bed(v,c3))=="Fäulnis 2 Nächte, zählt bei dieser Linie nicht","Hinweis am Beet");  // ↳ Verknüpft die Teilausdrücke mit ==
        var links=v.WetChain().Links.ToDictionary(l=>l.Key);  // ↳ Initialisiert links mit v.WetChain().Links.ToDictionary(l=>l.Key)
        var calm=Valley.Create(61);Ok(calm.SetWetRule(2));  // ↳ Initialisiert calm mit Valley.Create(61)
        Check(links["grade"].Cause.Contains("Robuste eigene Linien")&&links["yield"].Cause.Contains("Widerstandskraft")&&  // ↳ Prüft links["grade"].Cause.Contains…
              calm.WetChain().Links.All(l=>!l.Cause.Contains("eigene")),"Glieder nennen die Linien nur auf einem Hof mit eigener Zucht");  // ↳ Ruft All auf
        Check(links["rot"].Figure=="4 Beete"&&links["grade"].Figure=="2 Beete",$"Kette zählt alle Beete · {links["rot"].Figure} · {links["grade"].Figure}");  // ↳ Prüft links["rot"].Figure=="4…
        Console.WriteLine($"OK ZÜCHTUNG Fäulnis · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Güteverlust und erstes Stück ab Fäulnisnacht {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · zwei Nächte: Güteverlust {fall} · Kette mit rohen Nächten · Speichern und Laden");  // ↳ Gibt $"OK ZÜCHTUNG Fäulnis ·… aus
    }  // ↳ Ende von Rot
    static void Blight(){  // ↳ Definiert die Aktion Blight
        // Pest and fungus pressure: hardy lines reach the damage threshold one or two nights later, tender ones one night early.
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);  // ↳ Initialisiert tender mit Inject(v,"pea",Genes(2,2,2,0),1)
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);  // ↳ Initialisiert firm mit Inject(v,"pea",Genes(2,2,2,3),1)
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);  // ↳ Initialisiert tough mit Inject(v,"pea",Genes(2,2,2,4),1)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);  // ↳ Legt c0, c1, c2, c3 vom Typ Cell an
        Cell[] order=[c1,c0,c2,c3];  // ↳ Initialisiert order mit [c1,c0,c2,c3]
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);  // ↳ Ruft Sow auf
        // Nights of full pressure until a stand crosses the threshold, per rule level, for fungus (9) and insects (8).
        int Nights(Cell c,int gain){int spread=v.Spread(Bed(v,c),gain);return (Valley.Outbreak+spread-1)/spread;}  // ↳ Definiert die lokale Funktion Nights
        string Table(int gain)=>string.Join("/",order.Select(c=>Nights(c,gain)));  // ↳ Definiert die lokale Funktion Table
        var rows=new List<string>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<string>
        foreach(var (level,fungus,insects) in new[]{(1,"2/3/4/5","3/4/5/6"),(2,"1/2/3/4","1/2/3/4"),(3,"1/1/2/3","1/2/3/4")}){  // ↳ Setzt Blight fort
            Check(Table(9*level)==fungus&&Table(8*level)==insects,$"Befallsschwellen Stufe {level} · Pilz {Table(9*level)} · Fraß {Table(8*level)}");  // ↳ Prüft Table(9*level)==fungus&&Table…
            Check(v.Spread(Bed(v,c0),9*level)==9*level&&v.Spread(Bed(v,c3),9*level)<=9*level&&v.Spread(Bed(v,c1),9*level)>=9*level,"Handelssaat unverändert, Richtung je Linie");  // ↳ Prüft „Handelssaat unverändert, Richtung je Linie“
            rows.Add($"{fungus} und {insects}");  // ↳ Ergänzt $"{fungus} und {insects}" in rows
        }  // ↳ Ende von Blight
        Check(order.All(c=>v.Spread(Bed(v,c),0)==0&&v.Spread(Bed(v,c),-12)==-12),"Abklingen unverändert");  // ↳ Prüft „Abklingen unverändert“
        // The same wet nights in the field under the middle rule: every stand counts its own pressure.
        // Spores need more than 8 °C. The first eight nights of the season warm up without the rule.
        void Wet(){  // ↳ Definiert die lokale Funktion Wet
            foreach(var t in v.F.Tiles.Where(t=>t.Crop!="")){t.Weed=false;t.Care=0;t.Soil.Moisture=60;if(t.Density==0)t.Density=1;}  // ↳ Verarbeitet jedes t aus v.F.Tiles.Where(t=>t.Crop!="")
            v.F.Weather="rain";Ok(v.Finish());  // ↳ Setzt v.F.Weather auf "rain"
        }  // ↳ Ende von Wet
        for(int night=0;night<8;night++)Wet();  // ↳ Wiederholt den Schritt, solange night<8
        Check(order.All(c=>v.History(Bed(v,c))!.Infection==0),"Ohne Regel kein Befall");  // ↳ Prüft „Ohne Regel kein Befall“
        v.SetNature(HabitatSettings.Relaxed with{Infestation=2});  // ↳ Ruft v.SetNature auf
        var first=order.ToDictionary(c=>c,_=>0);  // ↳ Initialisiert first mit order.ToDictionary(c=>c,_=>0)
        for(int night=1;night<=4;night++){  // ↳ Wiederholt den Schritt, solange night<=4
            Wet();  // ↳ Ruft Wet auf
            foreach(var c in order)if(first[c]==0&&v.History(Bed(v,c))!.Infection>=Valley.Outbreak)first[c]=night;  // ↳ Verarbeitet jedes c aus order
        }  // ↳ Ende von Zählschleife
        string field=string.Join("/",order.Select(c=>first[c]));  // ↳ Initialisiert field mit string.Join("/",order.Select(c=>first[c]))
        string pressure=string.Join("/",order.Select(c=>v.History(Bed(v,c))!.Infection));  // ↳ Initialisiert pressure mit string.Join("/",order.Select(c=>v.History…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(field=="1/2/3/4"&&string.Join("/",order.Select(c=>v.History(Bed(v,c))!.Infection))==pressure,$"Feld bei Mittel · erste Befallsnacht {field} · Befall {pressure}");  // ↳ Prüft field=="1/2/3/4"&&string.Join…
        Check(order.All(c=>v.InspectPlant(Bed(v,c)).Causes.HasFlag(Injury.Mildew)==v.History(Bed(v,c))!.Infection>=Valley.Outbreak),"Pilzbefall folgt der Schwelle");  // ↳ Prüft „Pilzbefall folgt der Schwelle“
        Console.WriteLine($"OK ZÜCHTUNG Befall · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Schwelle nach Pilznacht und Fraßnacht {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · vier warme nasse Nächte bei Mittel im Feld: erste Befallsnacht {field}, Befall {pressure} · Speichern und Laden");  // ↳ Gibt $"OK ZÜCHTUNG Befall ·… aus
    }  // ↳ Ende von Blight
    static void Gale(){  // ↳ Definiert die Aktion Gale
        // Hardy lines stand firmer in the wind. The air at the bed and the steady wind stay the same, only the gusts that lay or break the shoots move.
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);  // ↳ Initialisiert tender mit Inject(v,"pea",Genes(2,2,2,0),1)
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);  // ↳ Initialisiert firm mit Inject(v,"pea",Genes(2,2,2,3),1)
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);  // ↳ Initialisiert tough mit Inject(v,"pea",Genes(2,2,2,4),1)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);  // ↳ Legt c0, c1, c2, c3 vom Typ Cell an
        Cell[] order=[c1,c0,c2,c3];  // ↳ Initialisiert order mit [c1,c0,c2,c3]
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);  // ↳ Ruft Sow auf
        for(int night=0;order.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}  // ↳ Wiederholt den Schritt, solange order.Any(c=>!Bed(v,c).Ready)
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        // Same soil water and no stress on every bed, so only the line differs.
        foreach(var c in order){Bed(v,c).Soil.Moisture=60;v.History(Bed(v,c))!.Stress=0;}  // ↳ Verarbeitet jedes c aus order
        WindLoad Load(Cell c)=>v.WindLoadOn(Bed(v,c),new Wind(1,0,7,12));  // ↳ Definiert die lokale Funktion Load
        var trade=Load(c0);  // ↳ Initialisiert trade mit Load(c0)
        string share=string.Join("/",order.Select(c=>(int)Math.Round(100*Load(c).Firmness/trade.Firmness)));  // ↳ Initialisiert share mit string.Join("/",order.Select(c=>(int)Math…
        string Speeds(Func<WindLoad,float> limit)=>string.Join("/",order.Select(c=>limit(Load(c)).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)));  // ↳ Definiert die lokale Funktion Speeds
        float[] lay=order.Select(c=>Load(c).Lodge).ToArray(),snap=order.Select(c=>Load(c).Break).ToArray();  // ↳ Legt lay, snap vom Typ float[] an
        Check(share=="96/100/104/108"&&lay[0]<lay[1]&&lay[1]<lay[2]&&lay[2]<lay[3]&&snap[0]<snap[1]&&snap[1]<snap[2]&&snap[2]<snap[3]&&  // ↳ Prüft share=="96/100/104/108"&&lay[0…
              order.All(c=>Load(c).Plant.Strain==trade.Plant.Strain),$"Standfestigkeit je Linie · {share} · Kippen ab {Speeds(l=>l.Lodge)} · Brechen ab {Speeds(l=>l.Break)}");  // ↳ Ruft order.All auf
        // The same gust at the same place: trade seed is laid over, the toughest line still stands.
        var toughest=Load(c3);  // ↳ Initialisiert toughest mit Load(c3)
        var gust=trade.Air with{Gust=(trade.Lodge+toughest.Lodge)/2};  // ↳ Initialisiert gust mit eine Kopie von trade.Air mit angepassten Werten
        Check((trade with{Air=gust}).Level==WindStrain.Lodging&&(toughest with{Air=gust}).Level<WindStrain.Lodging,  // ↳ Prüft „Gleiche Böe: Handelssaat kippt, sehr robuste Linie steht“
            "Gleiche Böe: Handelssaat kippt, sehr robuste Linie steht");  // ↳ Übergibt "Gleiche Böe: Handelssaat kippt, sehr…
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(order.All(c=>Math.Abs(v.LineFirmness(Bed(v,c))-Genome.Firmness(v.StrainOf(Bed(v,c)).Score(Trait.Hardiness)))<1e-6),"Nach dem Laden gleich");  // ↳ Prüft „Nach dem Laden gleich“
        Console.WriteLine($"OK ZÜCHTUNG Wind · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Standfestigkeit {share} % · reife Erbsen kippen ab Böen von {Speeds(l=>l.Lodge)} m/s und brechen ab {Speeds(l=>l.Break)} m/s · gleiche Böe: Handelssaat kippt, sehr robuste Linie steht · Dauerwind gleich · Speichern und Laden");  // ↳ Gibt $"OK ZÜCHTUNG Wind ·… aus
    }  // ↳ Ende von Gale
    static void Selection(){  // ↳ Definiert die Aktion Selection
        // Selection keeps the best of three children for the chosen trait and costs one seed portion.
        // Two farms of the same world save seed from the same bed, one of them selects on yield.
        int founder=Genome.Founder(61,"pea");  // ↳ Initialisiert founder mit Genome.Founder(61,"pea")
        double Mean(Func<int,int> score)=>Enumerable.Range(0,400).Average(score);  // ↳ Definiert die lokale Funktion Mean
        double free=Mean(n=>Genome.Score(Genome.Offspring(61,"pea",founder,founder,n).Genes,Trait.Yield));  // ↳ Initialisiert free mit Mean(n=>Genome.Score(Genome.Offspring(61…
        double chosen=Mean(n=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield).Genes,Trait.Yield));  // ↳ Initialisiert chosen mit Mean(n=>Genome.Score(Genome.Selected(61…
        Check(Enumerable.Range(0,400).All(n=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield).Genes,Trait.Yield)>=  // ↳ Prüft Enumerable.Range(0,400).All(n…
              Genome.Score(Genome.Offspring(61,"pea",founder,founder,n).Genes,Trait.Yield))&&chosen>free+.4,$"Auslese hebt den Ertrag · {free:0.00} → {chosen:0.00}");  // ↳ Ruft Genome.Score auf
        var plain=Valley.Create(61);var picked=Valley.Create(61);  // ↳ Initialisiert plain mit Valley.Create(61)
        plain.F.Money=picked.F.Money=900;  // ↳ Setzt plain.F.Money auf picked.F.Money=900
        No(picked.SetSelection("lettuce",Trait.Yield),"kein Saatgut","Auslese bei Salat");  // ↳ Meldet die Ablehnung „kein Saatgut“
        No(picked.SetSelection("pea",null),"keine Auslese","Leere Auslese");  // ↳ Meldet die Ablehnung „keine Auslese“
        Ok(picked.SetSelection("pea",Trait.Taste));  // ↳ Ruft Ok auf
        Ok(picked.SetSelection("pea",Trait.Yield));  // ↳ Ruft Ok auf
        No(picked.SetSelection("pea",Trait.Yield),"bereits gewählt","Doppelte Auslese");  // ↳ Meldet die Ablehnung „bereits gewählt“
        picked=Reload(picked);  // ↳ Setzt picked auf Reload(picked)
        Check(picked.Selection("pea")==Trait.Yield&&picked.Selection("bean")==null&&plain.Selection("pea")==null&&picked.SeedLines().Count()==0,"Auslese gespeichert, Zuchtbuch ohne Linie");  // ↳ Prüft „Auslese gespeichert, Zuchtbuch ohne Linie“
        Cell at=new(0,0);  // ↳ Initialisiert at mit eine neue Instanz mit (0,0)
        foreach(var v in new[]{plain,picked}){Sow(v,at,"pea");Ripen(v,at,2);}  // ↳ Verarbeitet jedes v aus new[]{plain,picked}
        int units=plain.Game.HarvestUnits(Bed(plain,at));  // ↳ Initialisiert units mit plain.Game.HarvestUnits(Bed(plain,at))
        Check(units>=2&&picked.Game.HarvestUnits(Bed(picked,at))==units&&picked.SeedPortions(Bed(picked,at))==units-1&&plain.SeedPortions(Bed(plain,at))==units&&  // ↳ Prüft units>=2&&picked.Game…
              picked.CanSaveSeed(Bed(picked,at)).Message.EndsWith(" · Auslese Ertrag")&&!plain.CanSaveSeed(Bed(plain,at)).Message.Contains("Auslese"),"Eine Saatportion weniger · "+picked.CanSaveSeed(Bed(picked,at)).Message);  // ↳ Ruft EndsWith mit " · Auslese Ertrag" auf
        Work(plain,plain.Order("save_seed",at));Work(picked,picked.Order("save_seed",at));  // ↳ Ruft Work auf
        plain=Reload(plain);picked=Reload(picked);  // ↳ Setzt plain auf Reload(plain)
        var a=plain.SeedLines("pea").Single();var b=picked.SeedLines("pea").Single();  // ↳ Initialisiert a mit den eindeutigen Treffer aus plain.SeedLines("pea")
        var expected=Genome.Selected(61,"pea",founder,founder,0,Trait.Yield);  // ↳ Initialisiert expected mit Genome.Selected(61,"pea",founder,founder,0…
        Check(a.Genes==Genome.Offspring(61,"pea",founder,founder,0).Genes&&b.Genes==expected.Genes&&b.Mutant==expected.Mutant&&  // ↳ Prüft a.Genes==Genome.Offspring(61…
              a.Selected==0&&b.Selected==1+(int)Trait.Yield&&b.Score(Trait.Yield)>=a.Score(Trait.Yield)&&a.Seeds==units&&b.Seeds==units-1,  // ↳ Verknüpft die Teilausdrücke mit ==
              $"Saatgewinnung · Ertrag {a.Score(Trait.Yield)+1} gegen {b.Score(Trait.Yield)+1} von 5 · Saat {a.Seeds} gegen {b.Seeds}");  // ↳ Übergibt $"Saatgewinnung · Ertrag {a.Score(Trait…
        var note=picked.BreedingLog(b.Id).Single(n=>n.Kind==BreedingEvent.Line);  // ↳ Initialisiert note mit den eindeutigen Treffer aus picked.BreedingLog(b.Id)
        string portions=units-1==1?"1 Saatportion":$"{units-1} Saatportionen";  // ↳ Initialisiert portions mit je nach units-1==1 entweder "1 Saatportion" oder $"{units-1}…
        Check(note.Text==$"Neue Linie (Auslese Ertrag) · {portions} von Beet {b.Bed}","Zuchtbuch · "+note.Text);  // ↳ Prüft note.Text==$"Neue Linie (Auslese…
        // A line that breeds true has nothing to choose from: full seed, the same child.
        var pure=Inject(picked,"pea",Genes(4,2,2,2),3);  // ↳ Initialisiert pure mit Inject(picked,"pea",Genes(4,2,2,2),3)
        Check(pure.Stability==100,"Reinerbige Linie");  // ↳ Prüft „Reinerbige Linie“
        Cell second=new(3,0);  // ↳ Initialisiert second mit eine neue Instanz mit (3,0)
        Sow(picked,second,"pea",pure.Id);Ripen(picked,second,2);  // ↳ Ruft Sow auf
        int full=picked.Game.HarvestUnits(Bed(picked,second));  // ↳ Initialisiert full mit picked.Game.HarvestUnits(Bed(picked,second…
        Check(picked.Selecting(Bed(picked,second))==null&&picked.SeedPortions(Bed(picked,second))==full&&!picked.CanSaveSeed(Bed(picked,second)).Message.Contains("Auslese"),"Sortenechte Linie ohne Abzug");  // ↳ Prüft „Sortenechte Linie ohne Abzug“
        // A single plant gives one portion and has nothing to spare: no selection, no deduction.
        Cell lone=new(6,0);  // ↳ Initialisiert lone mit eine neue Instanz mit (6,0)
        Sow(picked,lone,"pea",0,-2);Ripen(picked,lone,2);  // ↳ Ruft Sow auf
        Check(picked.Game.HarvestUnits(Bed(picked,lone))==1&&picked.Selecting(Bed(picked,lone))==null&&picked.SeedPortions(Bed(picked,lone))==1&&  // ↳ Prüft picked.Game.HarvestUnits(Bed…
              picked.CanSaveSeed(Bed(picked,lone)).Message=="1 Saatportion statt Frischernte","Einzelpflanze ohne Auslese · "+picked.CanSaveSeed(Bed(picked,lone)).Message);  // ↳ Verknüpft die Teilausdrücke mit ==
        Ok(picked.SetSelection("pea",null));  // ↳ Ruft Ok auf
        picked=Reload(picked);  // ↳ Setzt picked auf Reload(picked)
        Check(picked.Selection("pea")==null&&picked.Diary.Bank!.Select==null,"Auslese aufgehoben");  // ↳ Prüft „Auslese aufgehoben“
        Console.WriteLine($"OK ZÜCHTUNG Auslese · bester von {Genome.Choice} Nachkommen je Saatgewinnung, Ertragsstufe im Mittel {free+1:0.00} → {chosen+1:0.00} von 5 über 400 Familien, nie schlechter · Saat {units} → {units-1} {(units-1==1?"Portion":"Portionen")} · Zuchtbuch nennt die Auslese · sortenechte Linie und Einzelpflanze ohne Abzug · Salat gesperrt · Speichern und Laden");  // ↳ Gibt $"OK ZÜCHTUNG Auslese · bester… aus
    }  // ↳ Ende von Selection
    static void Standing(){  // ↳ Definiert die Aktion Standing
        // Die Auslese wächst mit dem Rang von drei über vier bis auf fünf Kandidaten (BP-038.10).
        // Die größere Auswahl darf das Merkmal nicht verschlechtern und muss bei Wiederholung gleich bleiben.
        Check(Genome.Pools.Length==HonourBook.Ranks.Length&&Enumerable.Range(0,7).Select(Genome.PoolAt).SequenceEqual([3,3,4,4,5,5,5]),"Auslese je Rang");  // ↳ Prüft „Auslese je Rang“
        int founder=Genome.Founder(61,"pea");  // ↳ Initialisiert founder mit Genome.Founder(61,"pea")
        int Score(int n,int pool)=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield,pool).Genes,Trait.Yield);  // ↳ Definiert die lokale Funktion Score
        Check(Enumerable.Range(0,400).All(n=>Score(n,5)>=Score(n,4)&&Score(n,4)>=Score(n,3)&&  // ↳ Prüft „Mehr Nachkommen nie schlechter“
            Genome.Selected(61,"pea",founder,founder,n,Trait.Yield,3)==Genome.Selected(61,"pea",founder,founder,n,Trait.Yield)),"Mehr Nachkommen nie schlechter");  // ↳ Verknüpft die Teilausdrücke mit ==
        double three=Enumerable.Range(0,400).Average(n=>Score(n,3)),four=Enumerable.Range(0,400).Average(n=>Score(n,4)),five=Enumerable.Range(0,400).Average(n=>Score(n,5));  // ↳ Legt three, four, five vom Typ double an
        Check(four>three&&five>four,$"Auslese je Rang · {three+1:0.00} · {four+1:0.00} · {five+1:0.00}");  // ↳ Prüft four>three&&five>four
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        Check(v.SelectionPool==3&&v.SelectionRank()==2&&v.SelectionOutlook()=="Ab dem Rang Geschätzter Hof von 4.","Neuer Hof wählt aus 3");  // ↳ Prüft „Neuer Hof wählt aus 3“
        // Die nächtliche Auswertung trägt die Auszeichnungen nach mehreren Zuchtjahren ein.
        var bank=v.Diary.Bank??=new SeedBank();  // ↳ Initialisiert bank mit v.Diary.Bank??=new SeedBank()
        bank.Bred=60;bank.Crossed=50;bank.Named=8;bank.Stable=10;bank.Top=10;bank.Rare=8;bank.Mutations=3;  // ↳ Setzt bank.Bred auf 60
        Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        int rank=v.Standing().Rank,pool=v.SelectionPool;  // ↳ Legt rank, pool vom Typ int an
        Check(rank>=2&&pool==Genome.PoolAt(rank)&&pool>=4,$"Rang {v.Standing().Title} · Auslese aus {pool}");  // ↳ Prüft rank>=2&&pool==Genome.PoolAt…
        var chosen=v.SetSelection("pea",Trait.Yield);  // ↳ Initialisiert chosen mit v.SetSelection("pea",Trait.Yield)
        Check(chosen.Ok&&chosen.Message.Contains($"bleibt der beste von {pool} Nachkommen")&&(pool==5||chosen.Message.EndsWith("Ab dem Rang Musterhof von 5.")),"Meldung · "+chosen.Message);  // ↳ Prüft chosen.Ok&&chosen.Message…
        Cell at=new(0,0);  // ↳ Initialisiert at mit eine neue Instanz mit (0,0)
        Sow(v,at,"pea");Ripen(v,at,2);  // ↳ Ruft Sow auf
        Work(v,v.Order("save_seed",at));  // ↳ Ruft Work auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var line=v.SeedLines("pea").Single();  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.SeedLines("pea")
        var expected=Genome.Selected(61,"pea",founder,founder,0,Trait.Yield,pool);  // ↳ Initialisiert expected mit Genome.Selected(61,"pea",founder,founder,0…
        Check(line.Genes==expected.Genes&&line.Mutant==expected.Mutant&&line.Selected==1+(int)Trait.Yield&&  // ↳ Prüft line.Genes==expected.Genes&&line…
            v.S.Journal.Any(x=>x.Contains($"Auslese Ertrag unter {pool} Nachkommen"))&&v.SelectionPool==pool,$"Saat aus {pool} Nachkommen wie berechnet");  // ↳ Ruft v.S.Journal.Any auf
        Console.WriteLine($"OK ZÜCHTUNG Ansehen · Auslese aus 3, 4 und 5 Nachkommen je Rang, Ertragsstufe im Mittel {three+1:0.00} · {four+1:0.00} · {five+1:0.00} von 5 über 400 Familien, nie schlechter · "+  // ↳ Gibt $"OK ZÜCHTUNG Ansehen · Auslese… aus
            $"Rang {v.Standing().Title} nach Jahren der Zucht wählt aus {pool}, Saatgut wie berechnet, Meldung und Zuchtbuch · Speichern und Laden");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Standing
    static void Discard(){  // ↳ Definiert die Aktion Discard
        // Nur die freien Portionen der eigenen Linie verwerfen (BP-038.17). Zähler und Stammbaum bleiben erhalten.
        // Leert sich der gewählte Posten, wird die Wahl frei. Der Wert geht als Verlust in die Rechnung ein.
        var v=Valley.Create(263);decimal paid=400-v.F.Money;v.F.Money=400;  // ↳ Initialisiert v mit Valley.Create(263)
        int need=Planting.For(Valley.Content.Goods["pea"],0).Portions;  // ↳ Initialisiert need mit Planting.For(Valley.Content.Goods["pea"],0…
        var keep=Inject(v,"pea",Genes(3,3,3,3),need+2,2);var drop=Inject(v,"pea",Genes(1,1,1,1),4);  // ↳ Initialisiert keep mit Inject(v,"pea",Genes(3,3,3,3),need+2,2)
        Ok(v.Buy("pea",2));  // ↳ Ruft Ok mit v.Buy("pea",2) auf
        v=Reload(v);EnterpriseTests.Audit(v,paid);  // ↳ Setzt v auf Reload(v)
        No(v.DiscardSeed(0),"Handelssaat","Handelssaat bleibt");  // ↳ Meldet die Ablehnung „Handelssaat“
        No(v.CanDiscardSeed(v.TradeSeed("pea").Id),"Handelssaat","Eingetragene Hybride bleibt");  // ↳ Meldet die Ablehnung „Handelssaat“
        No(v.DiscardSeed(999),"Handelssaat","Fremde Linie");  // ↳ Meldet die Ablehnung „Handelssaat“
        var tally=v.BreedingRecord();  // ↳ Initialisiert tally mit v.BreedingRecord()
        int saved=v.Diary.OwnSeeds.GetValueOrDefault("pea"),total=v.F.Seeds["pea"];  // ↳ Legt saved, total vom Typ int an
        decimal stock=v.Books.Inputs["pea"],take=Euro.Round(stock*4/total),lost=v.Earnings(1).Losses;  // ↳ Legt stock, take, lost vom Typ decimal an
        Check(v.CanDiscardSeed(drop.Id) is {Ok:true} ask&&ask.Message.Contains("4 Saatportionen")&&ask.Message.Contains("bleibt im Zuchtbuch"),"Rückfrage nennt die Folgen");  // ↳ Prüft „Rückfrage nennt die Folgen“
        Ok(v.DiscardSeed(drop.Id));  // ↳ Ruft Ok mit v.DiscardSeed(drop.Id) auf
        Check(v.Line(drop.Id) is {Seeds:0,Grade:0,Saved:4}&&v.F.Seeds["pea"]==total-4&&v.TradeStock("pea")==2&&v.BreedingRecord()==tally&&  // ↳ Prüft „Verworfene Saat · Linie, Zähler und Zuchthistorie bleiben“
            v.Diary.OwnSeeds.GetValueOrDefault("pea")==saved&&v.BreedingLog(drop.Id).Any(n=>n.Kind==BreedingEvent.Discard&&n.Text=="4 Saatportionen verworfen"),  // ↳ Verknüpft die Teilausdrücke mit ==
            "Verworfene Saat · Linie, Zähler und Zuchthistorie bleiben");  // ↳ Übergibt "Verworfene Saat · Linie, Zähler und…
        Check(take>0&&v.Books.Inputs["pea"]==stock-take&&v.Earnings(1).Losses==lost+take,$"Saatwert als Verlust · {take} von {stock}");  // ↳ Prüft take>0&&v.Books.Inputs["pea"]=…
        EnterpriseTests.Audit(v,paid);  // ↳ Ruft EnterpriseTests.Audit auf
        No(v.DiscardSeed(drop.Id),"keine Saat","Leerer Posten");  // ↳ Meldet die Ablehnung „keine Saat“
        Cell a=new(0,0);  // ↳ Initialisiert a mit eine neue Instanz mit (0,0)
        Work(v,v.Order("hoe",a));  // ↳ Ruft Work auf
        Ok(v.ChooseSeed("pea",keep.Id));Ok(v.Order("sow",a,"pea"));  // ↳ Ruft Ok auf
        Check(v.CanDiscardSeed(keep.Id) is {Ok:true} part&&part.Message.Contains("2 Saatportionen")&&part.Message.Contains($"{Portions(need)} {(need==1?"bleibt":"bleiben")} für geplante Aussaaten"),"Nur freie Portionen · "+v.CanDiscardSeed(keep.Id).Message);  // ↳ Prüft v.CanDiscardSeed(keep.Id) is…
        Ok(v.DiscardSeed(keep.Id));  // ↳ Ruft Ok mit v.DiscardSeed(keep.Id) auf
        Check(v.Line(keep.Id)!.Seeds==need&&v.FreeOf("pea",keep.Id)==0&&v.ChosenSeed("pea")==keep.Id&&v.ValidSeedOrders(),"Vorgemerkte Aussaat behält ihre Saat");  // ↳ Prüft „Vorgemerkte Aussaat behält ihre Saat“
        No(v.DiscardSeed(keep.Id),need==1?"Die einzige Portion ist für eine geplante Aussaat vorgemerkt.":$"Alle {Portions(need)} sind für geplante Aussaaten vorgemerkt.","Alles vorgemerkt");  // ↳ Eine Portion in der Einzahl, vorher „Alle 1 Saatportion sind … vorgemerkt“ (BP-105.06).
        v=Reload(v);EnterpriseTests.Audit(v,paid);  // ↳ Setzt v auf Reload(v)
        Done(v);  // ↳ Ruft Done mit v auf
        Check(v.StrainOf(Bed(v,a)).Id==keep.Id&&v.Line(keep.Id)!.Seeds==0&&v.ChosenSeed("pea")==0,"Aussaat nach dem Verwerfen");  // ↳ Prüft „Aussaat nach dem Verwerfen“
        v=Reload(v);EnterpriseTests.Audit(v,paid);  // ↳ Setzt v auf Reload(v)
        Check(v.Line(drop.Id) is {Seeds:0,Saved:4}&&v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Discard)==2,"Nach dem Laden");  // ↳ Prüft „Nach dem Laden“
        Console.WriteLine($"OK ZÜCHTUNG Verwerfen · Handelssaat bleibt, 4 Portionen verworfen, {(need==1?"1 vorgemerkte Portion bleibt":$"{need} vorgemerkte Portionen bleiben")} für die Aussaat, "+  // ↳ Gibt $"OK ZÜCHTUNG Verwerfen ·… aus
            $"Linie, Zähler und Zuchthistorie bleiben, {Euro.Show(take)} Saatwert als Verlust, Betriebsrechnung stimmt, Speichern und Laden");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Discard
    static string Portions(int n)=>n==1?"1 Saatportion":$"{n} Saatportionen";  // ↳ Portions liefert je nach n==1 entweder "1 Saatportion" oder $"{n} Saatportion…
    static void StandTaste(){  // ↳ Prüft Herkunft, Gegenkonto und Manipulationsschutz beim persönlichen Gebot.
        var sample=Valley.Create(263);sample.F.Money=300;  // ↳ Gleicher Haushalt und gleiche Marktpreise in allen Varianten.
        Work(sample,sample.Build("stand",new(0,5)));  // ↳ Ein erreichbarer Stand ist Voraussetzung für jedes Gebot.
        int stall=sample.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Prüft die gebaute Verkaufsstelle.
        var fine=Inject(sample,"pea",Genes(2,4,2,2),0);var mild=Inject(sample,"pea",Genes(2,0,2,2),0);  // ↳ Die beiden Randstufen liefern gegenläufige Beiträge.
        Valley Stock(params int[] lines){  // ↳ Eine Charge je Stück trennt Herkunft und Qualität.
            var v=Reload(sample);  // ↳ Beim Vergleich variieren allein die angebotenen Linien.
            foreach(int line in lines){  // ↳ Die Reihenfolge entspricht der tatsächlichen Lagerentnahme.
                v.F.Bag["pea"][1]++;  // ↳ Alle Erbsen haben dieselbe Güte und Haltbarkeit.
                v.S.Lots.Add(new(v.F.Next++,"pea",1,1,v.F.Day,v.F.Day+Valley.ShelfLife("pea")-1){Line=line});  // ↳ Null bedeutet gewöhnliche Handelsware.
            }  // ↳ Die Hofkasse bleibt bis zur Zusage unberührt.
            return Reload(v);  // ↳ Die vollständige Ladung muss die Speicherprüfung bestehen.
        }  // ↳ Alle Einzelprüfungen starten mit einem frisch geladenen Hof.
        var plain=Stock(0);var sweet=Stock(fine.Id);var flat=Stock(mild.Id);  // ↳ Dieselbe Erbse mit drei verschiedenen Geschmackspreisen.
        var full=sweet.CompareStand(stall,"pea",1,1,false,0);  // ↳ Ohne eigenen Wunschpreis zählt das persönliche Höchstgebot.
        int buyer=full.Deals.Keys.First();  // ↳ Gebote immer beim gleichen Haushalt vergleichen.
        StandBid Bid(Valley v,int n=1)=>v.Bids(stall,"pea",1,n,0).Single(b=>b.Person==buyer);  // ↳ Bezieht die öffentliche Nachfrage der Spielhandlung ein.
        int basis=Bid(plain).BidPoints;  // ↳ Der handelsübliche Faktor enthält keinen Geschmack.
        decimal Expected(int delta)=>Math.Min(plain.S.People[buyer].Wallet,Euro.Round(plain.Game.Value("pea",1,1)*(basis+delta)/100));  // ↳ Unabhängiger Centvergleich vor dem Bestätigen.
        Check(Bid(plain).Taste==0&&Bid(sweet).Taste==10&&Bid(flat).Taste==-10&&Bid(sweet).Limit==Expected(10)&&Bid(flat).Limit==Expected(-10)&&Bid(plain).Limit==Expected(0),"Geschmack im Gebot");  // ↳ Kein pauschaler Aufschlag für alle Hofsorten.
        Check(Bid(Stock(fine.Id,0),2).Taste==5&&Bid(Stock(fine.Id,mild.Id),2).Taste==0&&Bid(Stock(mild.Id,0,0),3).Taste==-3,"Mengenanteil gemischter Ladungen");  // ↳ Positive und negative Werte werden stückweise verrechnet.
        var details=sweet.StandBidParts(stall,"pea",1,1,buyer);  // ↳ Die Aufschlüsselung stammt aus der sichtbaren Preisansicht.
        Check(details.Count(p=>p.Label=="Geschmack der Ladung +10 %")==1&&details.Sum(p=>p.Amount)==Expected(10),"Preisweg einschließlich Geschmack");  // ↳ Keine doppelte Berechnung der Rundung.
        var deal=full.Deals[buyer];var saved=ValleyStore.Encode(sweet);  // ↳ Manipulierte Zusagen dürfen keine Ladung auslösen.
        Check(!sweet.Ship(deal with{BidPoints=deal.BidPoints+1}).Ok&&saved.SequenceEqual(ValleyStore.Encode(sweet)),"Falscher Faktor abgelehnt");  // ↳ Die Zuteilung muss vor der Zusage frisch geprüft werden.
        var cash=sweet.F.Money;var wallet=sweet.S.People[buyer].Wallet;  // ↳ Der Erlös gehört zum Käufer und zum Hof.
        Ok(sweet.Ship(deal));  // ↳ Startet die tatsächliche Übergabe mit dem erklärten Gebot.
        Rejected(sweet,v=>v.Player.Jobs[1]=v.Player.Jobs[1] with{BidPoints=v.StandCeiling(buyer,"pea")+1},"Geschmack erweitert keine Obergrenze");  // ↳ Die unveränderte Preisgrenze schützt auch während des Hinwegs.
        sweet=Reload(sweet);Done(sweet);  // ↳ Nach dem Laden gilt ausschließlich die bestätigte Summe.
        Check(sweet.F.Money==cash+Expected(10)&&sweet.S.People[buyer].Wallet==wallet-Expected(10)&&sweet.F.Bag["pea"][1]==0,"Beide Kassen nach der Übergabe");  // ↳ Keine erneute Sortenprämie beim Verkauf.
        Console.WriteLine("OK STANDGESCHMACK · Mischung, Centbetrag, Preiszeile, Gebotsgrenze, Laden und beide Kassen");  // ↳ Bestätigt die gesamte Prüfung.
    }  // ↳ Die Dorfrunde bleibt ein eigener Preisweg.
    static void TastePrice(){  // ↳ Definiert die Aktion TastePrice
        // Taste of an own line on the door round (part of BP-038.09, agreed with Economy): the share joins the household
        // premium in one factor and is rounded once per piece. A trade seed lot of the same kind and grade is the control.
        Check(Enumerable.Range(0,5).Select(Genome.TasteShift).SequenceEqual([-10,-5,0,5,10])&&  // ↳ Prüft „Staffel des Geschmacks“
              Genome.Effect(Trait.Taste,4)=="Ausgezeichnet · +10 % auf der Dorfrunde"&&Genome.Effect(Trait.Taste,0)=="Fade · −10 % auf der Dorfrunde","Staffel des Geschmacks");  // ↳ Verknüpft die Teilausdrücke mit ==
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var fine=Inject(v,"pea",Genes(2,4,2,2),0);var flat=Inject(v,"pea",Genes(2,0,2,2),0);var even=Inject(v,"pea",Genes(2,2,2,2),0);  // ↳ Initialisiert fine mit Inject(v,"pea",Genes(2,4,2,2),0)
        int Lot(int line,int n=1){  // ↳ Definiert die lokale Funktion Lot
            int id=v.F.Next++;v.F.Bag["pea"][1]+=n;  // ↳ Initialisiert id mit v.F.Next++
            v.S.Lots.Add(new(id,"pea",1,n,v.F.Day,v.F.Day+Valley.ShelfLife("pea")-1){Line=line});  // ↳ Ergänzt new(id,"pea",1,n,v.F.Day,v.F.Day… in v.S.Lots
            return id;  // ↳ Liefert id
        }  // ↳ Ende von Lot
        const int person=2;  // ↳ Initialisiert person mit 2
        Manifest Plan(int lot,int n=1)=>v.PlanFreight(new(0,Valley.Village,n,Lot:lot,Mask:1<<(person-2)));  // ↳ Definiert die lokale Funktion Plan
        decimal Door(int lot,int n=1){  // ↳ Definiert die lokale Funktion Door
            var plan=Plan(lot,n);  // ↳ Initialisiert plan mit Plan(lot,n)
            Check(plan.CanStart&&plan.Count==n&&plan.Lines.All(l=>l.Person==person&&l.Lot==lot),"Tourenplan · "+plan.Reason);  // ↳ Prüft plan.CanStart&&plan.Count=…
            return plan.Value;  // ↳ Liefert plan.Value
        }  // ↳ Ende von Door
        int premium=v.DoorPremium(person,"pea");  // ↳ Initialisiert premium mit v.DoorPremium(person,"pea")
        decimal Expected(int shift,int n=1)=>Enumerable.Range(0,n).Sum(i=>Euro.Round(v.Game.Price("pea",1,i)*(100+premium+shift)/100m));  // ↳ Definiert die lokale Funktion Expected
        int top=Lot(fine.Id),low=Lot(flat.Id),mid=Lot(even.Id),trade=Lot(0);  // ↳ Legt top, low, mid, trade vom Typ int an
        Check(v.TastePercent(v.FindLot(top)!)==10&&v.TastePercent(v.FindLot(low)!)==-10&&v.TastePercent(v.FindLot(mid)!)==0&&v.TastePercent(v.FindLot(trade)!)==0,"Anteil je Charge");  // ↳ Prüft „Anteil je Charge“
        // Die Nachfrage im Haushaltsbuch (BP-066.03) rechnet mit der Charge, die die Dorfrunde zuerst nähme, samt Geschmack.
        decimal Foreseen()=>v.DoorShares("pea").Single(x=>x.Household==person).Top;  // ↳ Definiert die lokale Funktion Foreseen
        Check(Foreseen()==Expected(10)&&v.VillageDemand().Single(d=>d.K=="pea").Shares.Single(x=>x.Household==person).Top==Expected(10),  // ↳ Prüft Foreseen()==Expected(10)&&v…
            "Nachfrage mit Geschmack · "+Euro.Show(Foreseen()));  // ↳ Übergibt "Nachfrage mit Geschmack · "+Euro.Show…
        decimal best=Door(top),worst=Door(low),plain=Door(trade);  // ↳ Legt best, worst, plain vom Typ decimal an
        Check(best==Expected(10)&&worst==Expected(-10)&&plain==Expected(0)&&Door(mid)==plain&&worst<plain&&plain<best,  // ↳ Prüft best==Expected(10)&&worst=…
            $"Dorfrunde nach Geschmack · {Euro.Show(worst)} · {Euro.Show(plain)} · {Euro.Show(best)}");  // ↳ Übergibt $"Dorfrunde nach Geschmack · {Euro.Show…
        int n=Math.Min(3,v.Demand(person));  // ↳ Initialisiert n mit den kleineren Wert aus (3,v.Demand(person))
        Check(n>=2,"Bedarf des Haushalts");  // ↳ Prüft „Bedarf des Haushalts“
        int pack=Lot(fine.Id,n);  // ↳ Initialisiert pack mit Lot(fine.Id,n)
        Check(Door(pack,n)==Expected(10,n)&&Door(pack,n)!=Euro.Round(Expected(0,n)*1.1m),"Jedes Stück einmal gerundet");  // ↳ Prüft „Jedes Stück einmal gerundet“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(Door(top)==best&&Door(trade)==plain&&Door(low)==worst,"Gleicher Preis nach dem Laden");  // ↳ Prüft „Gleicher Preis nach dem Laden“
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Ok(v.Send(Plan(top)));  // ↳ Ruft Ok mit v.Send(Plan(top)) auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Done(v);  // ↳ Ruft Done mit v auf
        Check(v.Trip==null&&v.F.Money==cash+best&&v.FindLot(top)==null&&v.FindLot(trade)!.N==1,"Verkauf zum geplanten Preis");  // ↳ Prüft „Verkauf zum geplanten Preis“
        // Nach dem Verkauf nähme die Runde zuerst die fade Charge, und die Nachfrage folgt ihr.
        Check(Foreseen()==Euro.Round(v.Game.Price("pea",1,0)*(100+v.DoorPremium(person,"pea")-10)/100m),"Nachfrage folgt der nächsten Charge · "+Euro.Show(Foreseen()));  // ↳ Prüft Foreseen()==Euro.Round(v.Game…
        Console.WriteLine($"OK ZÜCHTUNG Geschmack · Dorfrunde je Stück {Euro.Show(worst)} · {Euro.Show(plain)} · {Euro.Show(best)} für Geschmack 1 · 3 · 5, "+  // ↳ Gibt $"OK ZÜCHTUNG Geschmack ·… aus
            $"Handelssaat und Linie mit Geschmack 3 gleich · {n} Stück einzeln gerundet · Verkauf zum geplanten Preis, Speichern und Laden · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "Nachfrage im Haushaltsbuch mit dem Geschmack der nächsten Charge");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von TastePrice
    static void Drought(){  // ↳ Definiert die Aktion Drought
        // Hardiness shifts the stress nights a dry spell charges to a stand. The count of the chain stays the same for every line.
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var plain=Inject(v,"pea",Genes(2,2,2,2),1);  // ↳ Initialisiert plain mit Inject(v,"pea",Genes(2,2,2,2),1)
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);  // ↳ Initialisiert firm mit Inject(v,"pea",Genes(2,2,2,3),1)
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);  // ↳ Initialisiert tough mit Inject(v,"pea",Genes(2,2,2,4),1)
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);  // ↳ Initialisiert tender mit Inject(v,"pea",Genes(2,2,2,0),1)
        var rich=Inject(v,"pea",Genes(4,2,2,4),1);  // ↳ Initialisiert rich mit Inject(v,"pea",Genes(4,2,2,4),1)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3);  // ↳ Legt c0, c1, c2, c3, c4, c5 vom Typ Cell an
        Cell[] all=[c0,c1,c2,c3,c4,c5];  // ↳ Initialisiert all mit [c0,c1,c2,c3,c4,c5]
        Sow(v,c0,"pea");Sow(v,c1,"pea",plain.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);Sow(v,c4,"pea",tender.Id);Sow(v,c5,"pea",rich.Id);  // ↳ Ruft Sow auf
        for(int night=0;all.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}  // ↳ Wiederholt den Schritt, solange all.Any(c=>!Bed(v,c).Ready)
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int Units(Cell c)=>v.Game.HarvestUnits(Bed(v,c));  // ↳ Definiert die lokale Funktion Units
        int Grade(Cell c)=>v.Game.Grade(Bed(v,c));  // ↳ Definiert die lokale Funktion Grade
        int[] units=all.Select(Units).ToArray(),grades=all.Select(Grade).ToArray();  // ↳ Legt units, grades vom Typ int[] an
        Check(units.SequenceEqual(new[]{2,2,2,2,2,3})&&grades.All(g=>g>=1),"Ausgangsernte · "+string.Join(",",units)+" · Güte "+string.Join(",",grades));  // ↳ Prüft units.SequenceEqual(new[]{2,2,2…
        Check(v.StressNote(Bed(v,c0),4)==""&&v.StressNote(Bed(v,c1),4)==""&&v.StressNote(Bed(v,c2),4)=="zählt bei dieser Linie wie 3"&&  // ↳ Prüft „Hinweis zur Zählung“
              v.StressNote(Bed(v,c3),2)=="zählt bei dieser Linie nicht"&&v.StressNote(Bed(v,c4),1)=="zählt bei dieser Linie wie 2"&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.DryStressNote(Bed(v,c3))=="","Hinweis zur Zählung");  // ↳ Verknüpft die Teilausdrücke mit ==
        // First stress night that costs the grade and the first that costs a unit, per line and rule.
        int First(Cell c,bool unit){  // ↳ Definiert die lokale Funktion First
            var record=v.History(Bed(v,c))!;  // ↳ Initialisiert record mit v.History(Bed(v,c))!
            for(int n=1;n<=9;n++){  // ↳ Wiederholt den Schritt, solange n<=9
                record.Thirst=n;  // ↳ Setzt record.Thirst auf n
                var toll=v.DryToll(Bed(v,c));  // ↳ Initialisiert toll mit v.DryToll(Bed(v,c))
                if(unit?toll.Missing>0:toll.Grade<0){record.Thirst=0;return n;}  // ↳ Führt den Zweig aus, wenn unit?toll.Missing>0:toll.Grade<0
            }  // ↳ Ende von Zählschleife
            record.Thirst=0;return 0;  // ↳ Setzt record.Thirst auf 0
        }  // ↳ Ende von First
        string Table(bool unit)=>string.Join("/",new[]{c4,c0,c2,c3}.Select(c=>First(c,unit)));  // ↳ Definiert die lokale Funktion Table
        var rows=new List<string>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<string>
        foreach(var (rule,grade,unit) in new[]{(1,"2/3/4/5","4/5/6/7"),(2,"1/2/3/4","2/3/4/5"),(3,"1/1/2/3","1/2/3/4")}){  // ↳ Setzt Drought fort
            Ok(v.SetDryRule(rule));  // ↳ Ruft Ok mit v.SetDryRule(rule) auf
            Check(Table(false)==grade&&Table(true)==unit&&First(c1,false)==First(c0,false)&&First(c1,true)==First(c0,true),  // ↳ Prüft Table(false)==grade&&Table(true)…
                $"Schwellen Regel {rule} · Güte {Table(false)} · Stück {Table(true)}");  // ↳ Übergibt $"Schwellen Regel {rule} · Güte {Table…
            rows.Add($"{grade} und {unit}");  // ↳ Ergänzt $"{grade} und {unit}" in rows
        }  // ↳ Ende von Drought
        Check(all.All(c=>v.StressNights(Bed(v,c),0)==0)&&v.StressNights(Bed(v,c4),1)==2&&v.StressNights(Bed(v,c3),2)==0&&v.StressNights(Bed(v,c0),2)==2,"Keine Stressnacht, keine Folge");  // ↳ Prüft „Keine Stressnacht, keine Folge“
        // Four stress nights under the light rule: the same count on every bed, different consequences.
        Ok(v.SetDryRule(1));  // ↳ Ruft Ok mit v.SetDryRule(1) auf
        foreach(var c in all)v.History(Bed(v,c))!.Thirst=4;  // ↳ Verarbeitet jedes c aus all
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        string after=string.Join(",",all.Select(Units)),fall=string.Join(",",all.Select((c,i)=>grades[i]-Grade(c)));  // ↳ Legt after, fall vom Typ string an
        Check(after=="2,2,2,2,1,3"&&fall=="1,1,1,0,1,0"&&v.DryLoss(Bed(v,c4))==1&&all.Where(c=>c!=c4).All(c=>v.DryLoss(Bed(v,c))==0),  // ↳ Prüft after=="2,2,2,2,1,3"&&fall=="1,1…
            $"Vier Stressnächte · Stück {after} · Güteverlust {fall}");  // ↳ Übergibt $"Vier Stressnächte · Stück {after} ·…
        Check(v.DryStressNote(Bed(v,c0))=="Trockenstress 4 Tage"&&v.DryStressNote(Bed(v,c3))=="Trockenstress 4 Tage, zählt bei dieser Linie wie 2"&&  // ↳ Prüft „Hinweis am Beet“
              v.DryStressNote(Bed(v,c4))=="Trockenstress 4 Tage, zählt bei dieser Linie wie 5","Hinweis am Beet");  // ↳ Verknüpft die Teilausdrücke mit ==
        var links=v.DroughtChain().Links.ToDictionary(l=>l.Key);  // ↳ Initialisiert links mit v.DroughtChain().Links.ToDictionary(l=>l…
        var calm=Valley.Create(61);Ok(calm.SetDryRule(2));  // ↳ Initialisiert calm mit Valley.Create(61)
        Check(v.LinesDiffer&&links["grade"].Cause.Contains("Robuste eigene Linien")&&links["yield"].Cause.Contains("Widerstandskraft")&&  // ↳ Prüft v.LinesDiffer&&links["grade"]…
              !calm.LinesDiffer&&calm.DroughtChain().Links.All(l=>!l.Cause.Contains("eigene")),"Glieder nennen die Linien nur auf einem Hof mit eigener Zucht");  // ↳ Ergänzt die Argumente von Check
        Check(links["stress"].Figure=="6 Beete"&&links["grade"].Figure=="4 Beete"&&links["yield"].Figure=="−1 Stück"&&  // ↳ Prüft links["stress"].Figure=="6…
              all.All(c=>v.History(Bed(v,c))!.Thirst==4),$"Kette zählt alle Beete · {links["stress"].Figure} · {links["grade"].Figure} · {links["yield"].Figure}");  // ↳ Ruft all.All auf
        int lost=v.S.Dry!.Lost,soft=Grade(c4),hard=Grade(c3);  // ↳ Legt lost, soft, hard vom Typ int an
        Work(v,v.Order("harvest",c4));  // ↳ Ruft Work auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Work(v,v.Order("harvest",c3));  // ↳ Ruft Work auf
        var weak=v.S.Lots.Single(l=>l.Line==tender.Id);var strong=v.S.Lots.Single(l=>l.Line==tough.Id);  // ↳ Initialisiert weak mit den eindeutigen Treffer aus v.S.Lots
        Check(weak.N==1&&weak.Q==soft&&strong.N==2&&strong.Q==hard&&hard==soft+1&&v.S.Dry!.Lost==lost+1,"Ernte beider Linien nach Laden");  // ↳ Prüft „Ernte beider Linien nach Laden“
        // Seven nights reach the hardiest line as well, and its yield trait still adds its unit.
        foreach(var c in new[]{c0,c5})v.History(Bed(v,c))!.Thirst=7;  // ↳ Verarbeitet jedes c aus new[]{c0,c5}
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(Units(c0)==1&&Units(c5)==2&&v.DryLoss(Bed(v,c5))==1&&v.DryLoss(Bed(v,c0))==1,"Sieben Stressnächte");  // ↳ Prüft „Sieben Stressnächte“
        Ok(v.SetDryRule(0));  // ↳ Ruft Ok mit v.SetDryRule(0) auf
        Check(new[]{c0,c1,c2,c5}.All(c=>v.DryToll(Bed(v,c))==(0,0))&&Units(c0)==2&&Units(c5)==3,"Ohne Regel keine Folge");  // ↳ Prüft „Ohne Regel keine Folge“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK ZÜCHTUNG Trockenheit · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Güteverlust und erstes Stück ab Stresstag {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · vier Stressnächte: Stück {after}, Kette zählt alle sechs Beete, Ernte nach Laden");  // ↳ Gibt $"OK ZÜCHTUNG Trockenheit ·… aus
    }  // ↳ Ende von Drought

    // The bed comparison of the farm book asks its fourth question: two seed lots under the same care.
    static void Varieties(){  // ↳ Definiert die Aktion Varieties
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Initialisiert v mit Valley.Create(61)
        var rich=Inject(v,"pea",Genes(4,2,4,2),4);  // ↳ Initialisiert rich mit Inject(v,"pea",Genes(4,2,4,2),4)
        var slow=Inject(v,"pea",Genes(2,2,0,2),4);  // ↳ Initialisiert slow mit Inject(v,"pea",Genes(2,2,0,2),4)
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3),c6=new(6,3),c7=new(9,3);  // ↳ Legt c0, c1, c2, c3, c4, c5, c6, c7 vom Typ Cell an
        Sow(v,c0,"pea");Sow(v,c1,"pea",rich.Id);Sow(v,c2,"pea");Sow(v,c3,"pea",slow.Id);  // ↳ Ruft Sow auf
        Check(!Valley.LineCrop("fennel"),"Fenchel ohne Linien");  // ↳ Radieschen haben seit BP-036.04 Handelssorten, Fenchel noch nicht.
        Sow(v,c6,"pea",rich.Id);Sow(v,c7,"pea",slow.Id);Sow(v,c4,"fennel");Sow(v,c5,"fennel");  // ↳ Zwei Beete einer Kultur ohne Linien.
        int Id(Cell c)=>Bed(v,c).Id;  // ↳ Definiert die lokale Funktion Id
        FieldTrial Run(int number)=>v.Diary.Trials!.Runs.Single(t=>t.Number==number);  // ↳ Definiert die lokale Funktion Run
        void Ship(){if(v.Stock>=6){var lot=v.S.Lots[0];Work(v,v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));}}  // ↳ Definiert die lokale Funktion Ship
        byte[] start=ValleyStore.Encode(v);  // ↳ Initialisiert start mit ValleyStore.Encode(v)
        Check(v.StudyBlock(Id(c0),Id(c2),TrialQuestion.Variety).StartsWith("Beide Beete tragen Handelssaat.")&&  // ↳ Prüft „Sperrgründe“
              v.StudyBlock(Id(c1),Id(c6),TrialQuestion.Variety).StartsWith($"Beide Beete tragen Linie {rich.Id}.")&&  // ↳ Ruft StartsWith auf
              v.StudyBlock(Id(c4),Id(c5),TrialQuestion.Variety).StartsWith("Von Fenchel gibt es nur Handelssaat.")&&  // ↳ Kultur ohne eigene Linien und ohne Handelssorten.
              v.StudyBlock(Id(c0),Id(c1),TrialQuestion.Variety)==""&&v.StudyBlock(Id(c0),Id(c2))==""&&v.StudyBlock(Id(c1),Id(c6),TrialQuestion.Spacing)=="","Sperrgründe");  // ↳ Verknüpft die Teilausdrücke mit ==
        No(v.BeginTrial(Id(c0),Id(c2),TrialQuestion.Variety),"zwei verschiedene Saatposten","Gleiche Saat");  // ↳ Meldet die Ablehnung „zwei verschiedene Saatposten“
        No(v.BeginTrial(Id(c4),Id(c5),TrialQuestion.Variety),"nur Handelssaat","Kultur ohne eigene Linien");  // ↳ Meldet die Ablehnung „nur Handelssaat“
        Check(start.SequenceEqual(ValleyStore.Encode(v)),"Abgelehnter Versuch ändert nichts");  // ↳ Prüft „Abgelehnter Versuch ändert nichts“
        Ok(v.BeginTrial(Id(c0),Id(c1),TrialQuestion.Variety));  // ↳ Ruft Ok auf
        Ok(v.BeginTrial(Id(c2),Id(c3),TrialQuestion.Irrigation));  // ↳ Ruft Ok auf
        Ok(v.BeginTrial(Id(c6),Id(c7),TrialQuestion.Variety));  // ↳ Ruft Ok auf
        Ok(v.BeginTrial(Id(c4),Id(c5),TrialQuestion.Spacing));  // ↳ Ruft Ok auf
        var first=Run(1);var water=Run(2);var duel=Run(3);var plain=Run(4);  // ↳ Initialisiert first mit Run(1)
        Check(first.A.Line==0&&first.B.Line==rich.Id&&first.A.Lead==0&&first.B.Lead==1&&first.B.Age==1&&first.SameStart&&!first.SameSeed&&  // ↳ Prüft „Saat je Versuchsbeet“
              water.B.Line==slow.Id&&water.B.Lead==0&&!water.SameStart&&duel.SameStart&&plain.SameStart&&plain.SameSeed&&plain.A.Line==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
              v.TrialSeed(first,first.A)=="Handelssaat"&&v.TrialSeed(first,first.B)==$"Linie {rich.Id}"&&v.TrialSeed(plain,plain.A)=="","Saat je Versuchsbeet");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int before=rejected;  // ↳ Initialisiert before mit rejected
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Line=rich.Id,"Sortenversuch mit gleicher Saat");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Line=x.Diary.Bank!.Next,"Unbekannte Linie am Versuchsbeet");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Line=-1,"Negative Linie");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Lead=2,"Vorsprung über einen Tag");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Lead=1,"Vorsprung ohne Linie");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==2).A.Ripe=1,"Reife vor der ersten Nacht");  // ↳ Ruft Rejected auf
        Check(first.A.Ripe==-1&&plain.B.Ripe==-1,"Reife noch offen");  // ↳ Prüft „Reife noch offen“
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==4).A.Line=rich.Id,"Linie an einer Kultur ohne Linien");  // ↳ Ruft Rejected auf
        Ok(v.EndTrial(4));  // ↳ Ruft Ok mit v.EndTrial(4) auf
        int days=Valley.Content.Goods["pea"].Days,regrow=Valley.Content.Goods["pea"].Regrow;  // ↳ Legt days, regrow vom Typ int an
        Cell[] peas=[c0,c1,c2,c3,c6,c7];  // ↳ Initialisiert peas mit [c0,c1,c2,c3,c6,c7]
        for(int night=0;peas.Any(c=>!Bed(v,c).Ready);night++){Check(night<14,"Reife bleibt aus");Night(v);}  // ↳ Wiederholt den Schritt, solange peas.Any(c=>!Bed(v,c).Ready)
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        first=Run(1);water=Run(2);duel=Run(3);  // ↳ Setzt first auf Run(1)
        // The slow line ripened in the night that just ended. Its entry follows with the next night or with the harvest.
        Check(first.A.Ripe==days&&first.B.Ripe==days-1&&water.A.Ripe==days&&water.B.Ripe==-1&&duel.A.Ripe==days-1&&duel.B.Ripe==-1&&first.A.Nights==days+1,  // ↳ Prüft first.A.Ripe==days&&first.B.Ripe…
            $"Nächte bis zur Reife · {first.A.Ripe}/{first.B.Ripe}/{water.B.Ripe} · Tage {days} · Nächte {first.A.Nights} · Duell {duel.A.Ripe}/{duel.B.Ripe}");  // ↳ Übergibt $"Nächte bis zur Reife · {first.A…
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Ripe=days+2,"Reife nach der letzten Nacht");  // ↳ Ruft Rejected auf
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Ripe=-2,"Reife unter dem Startwert");  // ↳ Ruft Rejected auf
        Work(v,v.Order("harvest",c1));  // ↳ Ruft Work auf
        Check(v.BreedingRecord().Trials==0&&v.BreedingLog().All(n=>n.Kind!=BreedingEvent.Trial),"Halbes Ergebnis ohne Notiz");  // ↳ Prüft „Halbes Ergebnis ohne Notiz“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Work(v,v.Order("harvest",c0));  // ↳ Ruft Work auf
        first=Run(1);  // ↳ Setzt first auf Run(1)
        var won=v.BreedingLog(rich.Id).Single(n=>n.Kind==BreedingEvent.Trial);  // ↳ Initialisiert won mit den eindeutigen Treffer aus v.BreedingLog(rich.Id)
        Check(first.Completed&&first.A.Harvest!.Units==2&&first.B.Harvest!.Units==3&&first.A.Harvest.Grade==first.B.Harvest.Grade&&v.F.Money==cash&&  // ↳ Prüft first.Completed&&first.A…
              won.Text=="Versuch gegen Handelssaat: +1 Stück, 1 Nacht früher reif"&&won.Day==v.F.Day&&v.BreedingRecord().Trials==1,"Ergebnis im Zuchtbuch · "+won.Text);  // ↳ Verknüpft die Teilausdrücke mit ==
        Ship();  // ↳ Ruft Ship auf
        // Another question between two different seed lots is flagged, counted nowhere and leaves the book alone.
        Work(v,v.Order("harvest",c2));Ship();Work(v,v.Order("harvest",c3));Ship();  // ↳ Ruft Work auf
        water=Run(2);  // ↳ Setzt water auf Run(2)
        Check(water.Completed&&!water.SameStart&&water.B.Ripe==days+1&&v.BreedingRecord().Trials==1&&v.BreedingLog(slow.Id).All(n=>n.Kind!=BreedingEvent.Trial),"Andere Frage ohne Zuchtnotiz");  // ↳ Prüft „Andere Frage ohne Zuchtnotiz“
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==2).B.Ripe=-1,"Ernte ohne Reife");  // ↳ Ruft Rejected auf
        // Two own lines against each other: each book gets its own side of the result.
        Work(v,v.Order("harvest",c6));Ship();  // ↳ Ruft Work auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Work(v,v.Order("harvest",c7));Ship();  // ↳ Ruft Work auf
        string mine=v.BreedingLog(rich.Id).Last(n=>n.Kind==BreedingEvent.Trial).Text,theirs=v.BreedingLog(slow.Id).Single(n=>n.Kind==BreedingEvent.Trial).Text;  // ↳ Legt mine, theirs vom Typ string an
        Check(mine==$"Versuch gegen Linie {slow.Id}: +1 Stück, 2 Nächte früher reif"&&theirs==$"Versuch gegen Linie {rich.Id}: −1 Stück, 2 Nächte später reif"&&  // ↳ Prüft mine==$"Versuch gegen Linie…
              v.BreedingRecord().Trials==2&&v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Trial)==3,"Zwei Linien im Vergleich · "+mine+" · "+theirs);  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Rejected(v,x=>x.Diary.Bank!.Trials=1,"Mehr Versuchsnotizen als Versuche");  // ↳ Ruft Rejected auf
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Other=log[i].Line};},"Versuch gegen sich selbst");  // ↳ Ruft Rejected auf
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Count=3<<12|65};},"Güte außerhalb der Stufen");  // ↳ Ruft Rejected auf
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Count=1<<28|65};},"Ergebnis außerhalb des Felds");  // ↳ Ruft Rejected auf
        // Second growth phase: seed instead of the fresh harvest ends the comparison without a result.
        Check(!Bed(v,c0).Ready&&!Bed(v,c3).Ready&&Bed(v,c1).Age==days-regrow+1,"Nachwuchs");  // ↳ Prüft „Nachwuchs“
        Ok(v.BeginTrial(Id(c0),Id(c3),TrialQuestion.Variety));  // ↳ Ruft Ok auf
        var seed=Run(5);  // ↳ Initialisiert seed mit Run(5)
        Check(seed.A.Round==1&&seed.B.Round==1&&seed.B.Line==slow.Id&&seed.A.Age==seed.B.Age,$"Versuch in der zweiten Wachstumsphase · Runde {seed.A.Round}/{seed.B.Round} · Alter {seed.A.Age}/{seed.B.Age}");  // ↳ Prüft seed.A.Round==1&&seed.B.Round=…
        for(int night=0;!v.SeedReady(Bed(v,c3));night++){Check(night<14,"Samenreife bleibt aus");Night(v);}  // ↳ Wiederholt den Schritt, solange !v.SeedReady(Bed(v,c3))
        Work(v,v.Order("save_seed",c3));  // ↳ Ruft Work auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        seed=Run(5);  // ↳ Setzt seed auf Run(5)
        Check(!seed.Running&&!seed.Completed&&seed.A.Ripe==regrow&&seed.B.Ripe==regrow+1&&v.BreedingRecord().Trials==2&&  // ↳ Prüft „Saatgewinnung beendet den Versuch ohne Ergebnis“
              v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Trial)==3,"Saatgewinnung beendet den Versuch ohne Ergebnis");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK ZÜCHTUNG Sortenversuch · Beetvergleich mit der Frage Sorte, Sperrgründe bei gleicher Saat und bei Fenchel, Linie gegen Handelssaat „{won.Text}“, "+  // ↳ Gibt $"OK ZÜCHTUNG Sortenversuch ·… aus
            $"zwei Linien gegeneinander, andere Frage mit verschiedener Saat als abweichender Start, Saatgewinnung ohne Ergebnis, {rejected-before} beschädigte Stände abgewiesen, Speichern und Laden in jeder Phase");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Varieties

    static void Book(){  // ↳ Definiert die Aktion Book
        var v=Valley.Create(61);v.F.Money=300;  // ↳ Initialisiert v mit Valley.Create(61)
        var mixed=Inject(v,"pea",Genome.Founder(61,"pea"),1);  // ↳ Initialisiert mixed mit Inject(v,"pea",Genome.Founder(61,"pea"),1)
        var steady=Inject(v,"pea",Genome.With(Genome.With(Genes(4,2,2,2),1,1),3,1),1);  // ↳ Initialisiert steady mit Inject(v,"pea",Genome.With(Genome.With…
        var pure=Inject(v,"bean",Genes(4,4,4,2,0,0),2);  // ↳ Initialisiert pure mit Inject(v,"bean",Genes(4,4,4,2,0,0),2)
        Check(Valley.Standing(mixed)=="Zuchtlinie"&&Valley.Standing(steady)=="Stabile Linie"&&Valley.Standing(pure)=="Samenfeste Linie"&&  // ↳ Prüft „Rang und Seltenheit“
            Valley.Standing(v.TradeSeed("pea")).Contains("Handel")&&steady.Stability==80&&pure.Rarity==3&&Valley.RarityName(pure.Rarity)=="Rarität","Rang und Seltenheit");  // ↳ Sucht "Handel" in Valley.Standing(v…
        No(v.NameLine(mixed.Id,"Zu früh"),"80 %","Name ohne Stabilität");  // ↳ Meldet die Ablehnung „80 %“
        No(v.CanName(v.TradeSeed("pea")),"Handelssaat","Handelssaat benennen");  // ↳ Meldet die Ablehnung „Handelssaat“
        No(v.NameLine(999,"Niemand"),"Zuchtbuch","Unbekannte Linie");  // ↳ Meldet die Ablehnung „Zuchtbuch“
        No(v.NameLine(pure.Id," \u0007 "),"zwei Zeichen","Leerer Name");  // ↳ Meldet die Ablehnung „zwei Zeichen“
        string idea=v.SuggestName(pure);  // ↳ Initialisiert idea mit v.SuggestName(pure)
        Ok(v.NameLine(pure.Id,"  „"+idea+"“  \n"));  // ↳ Ruft Ok auf
        Check(pure.Name==idea&&pure.NamedOn==v.F.Day&&Valley.Standing(pure)=="Samenfeste Hofsorte"&&v.StrainTitle(pure)==$"Buschbohne „{idea}“"&&  // ↳ Prüft pure.Name==idea&&pure.NamedOn==v…
            v.BreedingRecord().Named==1&&v.BreedingLog(pure.Id).Any(n=>n.Kind==BreedingEvent.Name),"Sortenname · "+idea);  // ↳ Verknüpft die Teilausdrücke mit ==
        No(v.NameLine(steady.Id,idea.ToUpperInvariant()),"andere Sorte","Doppelter Name");  // ↳ Meldet die Ablehnung „andere Sorte“
        Check(v.SuggestName(steady)!=idea&&v.SuggestName(steady).Length is >=5 and <=SeedBank.NameLength,"Namensvorschlag");  // ↳ Prüft „Namensvorschlag“
        Ok(v.NameLine(steady.Id,new string('x',60)));  // ↳ Ruft Ok auf
        Check(steady.Name!.Length==SeedBank.NameLength&&Valley.Standing(steady)=="Hofsorte","Namenslänge");  // ↳ Prüft „Namenslänge“
        Ok(v.NameLine(pure.Id,"Talgold"));  // ↳ Ruft Ok auf
        Check(v.BreedingRecord().Named==2&&v.TraitsOf(pure.Id) is {Named:true,Name:"„Talgold“",Rarity:3,Appeal:3},"Umbenennen zählt nicht doppelt");  // ↳ Prüft „Umbenennen zählt nicht doppelt“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        // Used-up lines leave a full book, living ones stay. A book full of stock blocks with a reason.
        Cell a=new(0,0);  // ↳ Initialisiert a mit eine neue Instanz mit (0,0)
        var mother=Sow(v,a,"pea",mixed.Id);  // ↳ Initialisiert mother mit Sow(v,a,"pea",mixed.Id)
        Ripen(v,a,2);  // ↳ Ruft Ripen auf
        var bank=v.Diary.Bank!;  // ↳ Initialisiert bank mit v.Diary.Bank!
        int before=bank.Bred;  // ↳ Initialisiert before mit bank.Bred
        while(bank.Lines.Count<SeedBank.Room-1)Inject(v,"pea",Genes(1,1,1,1),0);  // ↳ Wiederholt den Block, solange bank.Lines.Count<SeedBank.Room-1
        int crowd=bank.Lines.Count;  // ↳ Initialisiert crowd mit bank.Lines.Count
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Work(v,v.Order("save_seed",a));v=Reload(v);  // ↳ Ruft Work auf
        bank=v.Diary.Bank!;  // ↳ Setzt bank auf v.Diary.Bank!
        Check(crowd==SeedBank.Room-1&&bank.Lines.Count==SeedBank.Tidy+1&&bank.Bred==before+crowd-3+1&&  // ↳ Prüft crowd==SeedBank.Room-1&&bank…
            v.Line(pure.Id)!=null&&v.Line(steady.Id)!=null&&v.Line(mixed.Id)!=null&&v.SeedLines("pea").First().Dam==mixed.Id,  // ↳ Verknüpft die Teilausdrücke mit !=
            $"Aufräumen · {bank.Lines.Count} von {crowd} Linien");  // ↳ Übergibt $"Aufräumen · {bank.Lines.Count} von…
        var full=Valley.Create(61);full.F.Money=300;  // ↳ Initialisiert full mit Valley.Create(61)
        var parent=Inject(full,"pea",Genome.Founder(61,"pea"),1);  // ↳ Initialisiert parent mit Inject(full,"pea",Genome.Founder(61,"pea")…
        Sow(full,a,"pea",parent.Id);  // ↳ Ruft Sow auf
        Ripen(full,a,2);  // ↳ Ruft Ripen auf
        while(full.Diary.Bank!.Lines.Count<SeedBank.Room-1)Inject(full,"pea",Genes(1,1,1,1),1);  // ↳ Wiederholt den Block, solange full.Diary.Bank!.Lines.Count<SeedBank…
        No(full.Order("save_seed",a),"Zuchtbuch ist voll","Volles Zuchtbuch");  // ↳ Meldet die Ablehnung „Zuchtbuch ist voll“
        full=Reload(full);  // ↳ Setzt full auf Reload(full)
        Work(full,full.Order("harvest",a));  // ↳ Ruft Work auf
        Check(full.Stock>0&&full.Diary.Bank!.Lines.Count==SeedBank.Room-1,"Ernte bleibt möglich");  // ↳ Prüft „Ernte bleibt möglich“
        Console.WriteLine($"OK ZÜCHTUNG Zuchtbuch · Rang, Seltenheit, Sortenname ab {SeedBank.NameStability} % Stabilität, Vorschlag „{idea}“, Dublette, Länge, {crowd} → {bank.Lines.Count} Linien beim Aufräumen, volles Buch mit Sperrgrund");  // ↳ Gibt $"OK ZÜCHTUNG Zuchtbuch · Rang,… aus
    }  // ↳ Ende von Book

    // Four beds over several generations: select, self, cross, reload after every step.
    static void Generations(){  // ↳ Definiert die Aktion Generations
        var v=Valley.Create(263);v.F.Money=2000;  // ↳ Initialisiert v mit Valley.Create(263)
        Cell[] beds=[new(0,0),new(3,0),new(6,0),new(9,0)];  // ↳ Initialisiert beds mit [new(0,0),new(3,0),new(6,0),new(9,0)]
        foreach(var at in beds)Sow(v,at,"bean");  // ↳ Verarbeitet jedes at aus beds
        int crosses=0,steps=0,start=v.TradeSeed("bean").Stability;  // ↳ Legt crosses, steps, start vom Typ int an
        for(int round=1;round<=6;round++){  // ↳ Wiederholt den Schritt, solange round<=6
            bool bloom=false;  // ↳ Initialisiert bloom mit false
            for(int night=0;night<14&&!beds.All(at=>v.SeedReady(Bed(v,at)));night++){  // ↳ Wiederholt den Schritt, solange night<14&&!beds.All(at=>v.SeedReady(Bed(v…
                // Cross the first bed with the first compatible neighbour on the day both flower.
                if(!bloom&&round>1&&v.PollenDonors(Bed(v,beds[0])).FirstOrDefault(x=>x.Check.Ok) is {Bed:not null} donor){  // ↳ Führt den Zweig aus, wenn !bloom&&round>1&&v.PollenDonors(Bed(v…
                    Work(v,v.Cross(beds[0],donor.Bed.Id));bloom=true;crosses++;  // ↳ Ruft Work auf
                    v=Reload(v);steps++;  // ↳ Setzt v auf Reload(v)
                }  // ↳ Ende von Bedingung !bloom&&round>1&&v.PollenDonors…
                Night(v);  // ↳ Ruft Night mit v auf
            }  // ↳ Ende von Zählschleife
            Check(beds.All(at=>v.SeedReady(Bed(v,at))),"Samenreife in Runde "+round);  // ↳ Prüft beds.All(at=>v.SeedReady(Bed(v…
            foreach(var at in beds){Work(v,v.Order("save_seed",at));v=Reload(v);steps++;}  // ↳ Verarbeitet jedes at aus beds
            var bank=v.Diary.Bank!;  // ↳ Initialisiert bank mit v.Diary.Bank!
            Check(bank.Lines.Where(l=>l.Crop=="bean").Sum(l=>l.Seeds)==v.OwnSeed("bean")&&v.OwnSeed("bean")<=v.F.Seeds["bean"]&&  // ↳ Prüft bank.Lines.Where(l=>l.Crop=…
                v.TradeStock("bean")>=0&&bank.Top>=Math.Min(round,2),"Bilanz in Runde "+round);  // ↳ Verknüpft die Teilausdrücke mit >=
            // Selection: the most stable lines with seed, best trait sum first.
            var chosen=v.SeedLines("bean").Where(l=>l.Seeds>0).OrderByDescending(l=>l.Stability)  // ↳ Initialisiert chosen mit eine Liste aus v.SeedLines("bean").Where(l=>l.Seeds>0)…
                .ThenByDescending(l=>Enum.GetValues<Trait>().Sum(t=>l.Score(t))).ThenBy(l=>l.Id).ToList();  // ↳ Ergänzt die Argumente von v.SeedLines("bean").Where(l…
            int next=0;  // ↳ Initialisiert next mit 0
            foreach(var at in beds){  // ↳ Verarbeitet jedes at aus beds
                while(next<chosen.Count-1&&v.Line(chosen[next].Id)!.Seeds==0)next++;  // ↳ Wiederholt den Block, solange next<chosen.Count-1&&v.Line(chosen[next]…
                var line=v.Line(chosen[next].Id)!;  // ↳ Initialisiert line mit v.Line(chosen[next].Id)!
                if(line.Seeds==0){Sow(v,at,"bean");continue;}  // ↳ Führt den Zweig aus, wenn line.Seeds==0
                Sow(v,at,"bean",line.Id);  // ↳ Ruft Sow auf
                if(next<chosen.Count-1)next++;  // ↳ Erhöht next um eins, falls next<chosen.Count-1
                v=Reload(v);steps++;  // ↳ Setzt v auf Reload(v)
            }  // ↳ Ende von Schleife über beds
        }  // ↳ Ende von Zählschleife
        var book=v.BreedingRecord();  // ↳ Initialisiert book mit v.BreedingRecord()
        var top=v.SeedLines("bean").OrderByDescending(l=>l.Stability).ThenByDescending(l=>l.Generation).First();  // ↳ Initialisiert top mit v.SeedLines("bean").OrderByDescending(l=>l…
        Check(book.TopGeneration>=4&&book.Lines>=8&&crosses>=1&&book.Crosses==crosses&&top.Stability>start+30&&  // ↳ Prüft book.TopGeneration>=4&&book…
            v.Pedigree(top.Id).Count>=3&&v.BreedingLog().Count<=SeedBank.History,  // ↳ Verknüpft die Teilausdrücke mit >=
            $"Mehrere Generationen · {book} · {top.Stability} % · {crosses} Kreuzungen");  // ↳ Übergibt $"Mehrere Generationen · {book} · {top…
        Console.WriteLine($"OK ZÜCHTUNG Generationen · 6 Runden auf 4 Beeten, {book.Lines} Linien, {book.Crosses} Kreuzungen, Generation {book.TopGeneration}, Stabilität {start} → {top.Stability} %, {steps} Zwischenstände gespeichert und geladen");  // ↳ Gibt $"OK ZÜCHTUNG Generationen · 6… aus
    }  // ↳ Ende von Generations

    static void EarnedStanding(){  // ↳ BP-038.10 prüft den ersten größeren Auslesepool ohne vorgegebene Auszeichnungen, Anlagen oder Lebenszähler.
        var v=Valley.Create(61);  // ↳ Das gewöhnliche Startgeld reicht für je eine Portion Buschbohnen und Erbsen.
        Ok(v.Buy("pea"));Ok(v.Buy("bean"));  // ↳ Die erste Erbsenfamilie bleibt für den Vergleich vor und nach dem Aufstieg reserviert.
        Check(v.Standing().Points==0&&v.SelectionPool==3,"Neuer Zuchthof ohne Ansehen");  // ↳ Beide Vergleichshöfe beginnen mit derselben Ausgangslage.
        var start=Reload(v);  // ↳ Der zweite Hof setzt die erste Erbsenfamilie bereits ohne Rangvorteil an.
        void Mature(Valley farm,Cell[] beds){  // ↳ Wachstum, Pflege, Blüte und Samenreife laufen ausschließlich über reguläre Aufträge und Nächte.
            for(int night=0;night<14&&!beds.All(at=>farm.SeedReady(Bed(farm,at)));night++){  // ↳ Auch spätreife Linien und die beiden Nächte für die Samen berücksichtigen.
                foreach(var at in beds){  // ↳ Pflege nach dem tatsächlichen Bedarf jedes Beets.
                    var tile=Bed(farm,at);  // ↳ Der Standort bleibt auch bei wechselnden Eltern gleich.
                    if(tile.Ready)continue;  // ↳ Reife Hülsen bleiben bis zur Samenreife an der Pflanze.
                    if(tile.Weed)Work(farm,farm.Order("weed",at));  // ↳ Konkurrenz durch Wildwuchs mit dem normalen Jätauftrag entfernen.
                    if(!farm.Game.Wet(tile))Work(farm,farm.Order("water",at));  // ↳ Nur fehlendes Wasser aus der Kanne und dem Brunnen holen.
                }  // ↳ Ende der täglichen Pflege.
                foreach(var at in beds.Take(2)){  // ↳ Höchstens die ersten beiden Beete kreuzen, weitere durch Selbstung vermehren.
                    var mother=Bed(farm,at);  // ↳ Die Blühzeit hängt vom Wuchstempo der jeweiligen Linie ab.
                    if(farm.InBloom(mother)&&farm.PollenDonors(mother).FirstOrDefault(x=>x.Check.Ok) is {Bed:not null} donor)Work(farm,farm.Cross(at,donor.Bed.Id));  // ↳ Nur verschiedene, gleichzeitig blühende Linien sind zulässig.
                }  // ↳ Ende der Bestäubung.
                Ok(farm.Finish());  // ↳ Die Hofchronik wertet den unveränderten Spieltag aus.
            }  // ↳ Ende der Wachstumsnächte.
            Check(beds.All(at=>farm.SeedReady(Bed(farm,at))),"Samenreife im Zuchtjahr an Tag "+farm.F.Day);  // ↳ Keine Ernte durch künstliches Vorsetzen der Reife.
        }  // ↳ Ende der regulären Anzucht.
        Cell[] places=[new(0,0),new(3,0),new(6,0),new(9,0)];  // ↳ Von einem Startbeet auf bis zu vier gleichzeitig blühende Bestände erweitern.
        int rounds=0,prior=0;  // ↳ Den tatsächlich beobachteten Sprung über die Schwelle protokollieren.
        while(v.SelectionPool==3&&rounds<9){  // ↳ Sobald der größere Pool erreicht ist, endet die Zuchtfolge.
            prior=v.Standing().Points;  // ↳ Die vorherige Wertung liegt noch unter 25 Punkten.
            var beds=places.Take(rounds==0?1:v.OwnSeed("bean")).ToArray();  // ↳ Nach dem Start ausschließlich aus der eigenen Saat weiterzüchten.
            var used=new HashSet<int>();  // ↳ Verschiedene Eltern vor einer zweiten Portion derselben Linie bevorzugen.
            foreach(var at in beds){  // ↳ Nur tatsächlich verfügbare Saatposten verwenden.
                int line=rounds==0?0:v.SeedLines("bean").Where(l=>l.Seeds>0).OrderBy(l=>used.Contains(l.Id)).ThenByDescending(l=>l.Generation).ThenByDescending(l=>l.Id).First().Id;  // ↳ Jüngere Generationen bilden die nächste Runde.
                Sow(v,at,"bean",line);used.Add(line);  // ↳ Die Saatgutbank bucht jede ausgesäte Portion selbst ab.
            }  // ↳ Ende der Aussaat.
            Mature(v,beds);  // ↳ Der Blühtag der Pflanzen entscheidet über die möglichen Kreuzungen.
            foreach(var at in beds)Work(v,v.Order("save_seed",at));  // ↳ Eigene Saat anstelle der Frischernte einbringen.
            foreach(var line in v.SeedLines("bean").Where(l=>l.Name==null&&v.CanName(l).Ok))Ok(v.NameLine(line.Id,"Gartenbohne "+line.Id));  // ↳ Nur stabile, noch unbenannte Hofsorten bekommen einen eigenen Namen.
            v=Reload(v);rounds++;  // ↳ Ungemeldete Erfolge dürfen beim Laden weder verschwinden noch doppelt zählen.
            Ok(v.Finish());  // ↳ Die neuen Wertungen werden wie im Spiel am Abend gutgeschrieben.
        }  // ↳ Ende der mehrjährigen oder früher erfolgreichen Zuchtfolge.
        var earned=v.Standing();var book=v.BreedingRecord();  // ↳ Den erreichten Rang und die echten Lebenszähler vor dem Laden festhalten.
        Check(prior<25&&earned.Points>=25&&earned.Rank==2&&v.SelectionPool==4&&book.Crosses>0&&book.Named>0&&book.TopGeneration>=3,"Erarbeitete Auslese · "+earned+" · "+book);  // ↳ Mehrere Generationen, Kreuzungen und eigene Sorten müssen tatsächlich vorliegen.
        v=Reload(v);  // ↳ Der neu erreichte Rang muss auch im nächsten Spiel erhalten sein.
        Check(v.Standing()==earned&&v.BreedingRecord()==book&&v.SelectionPool==4,"Verdienter Rang nach Laden");  // ↳ Der Spielstand darf den Rang weder verdoppeln noch zurücksetzen.
        int Resistance(Valley farm,int count){  // ↳ Die erste Erbsenfamilie der Welt 61 hat einen stärkeren vierten Kandidaten.
            Cell at=new(0,3);  // ↳ Dasselbe bisher unbestellte Beet und keine Kreuzung mit den Buschbohnen.
            Ok(farm.SetSelection("pea",Trait.Hardiness));Sow(farm,at,"pea");Mature(farm,[at]);  // ↳ Die Spielerwahl und die Handelssaat sind auf beiden Höfen identisch.
            Check(farm.SelectionPool==count&&farm.Selecting(Bed(farm,at))==Trait.Hardiness,"Wirksame Auslese unter "+count+" Nachkommen");  // ↳ Ein Einzelertrag ohne Auslese wäre kein Vergleich.
            Work(farm,farm.Order("save_seed",at));farm=Reload(farm);  // ↳ Das tatsächliche, gespeicherte Ergebnis der Saatgewinnung vergleichen.
            var line=farm.SeedLines("pea").Single();  // ↳ Die erste Selbstung liefert genau eine gewählte Linie.
            Check(line.Selected==(int)Trait.Hardiness+1&&line.Seeds==1&&line.Generation==1,"Eine ausgewählte Saatportion der ersten Generation");  // ↳ Der bessere Rang schenkt keine weitere Portion.
            return line.Score(Trait.Hardiness);  // ↳ Die Erbanlage ist unabhängig von der Pflegegüte.
        }  // ↳ Ende des Vergleichsanbaus.
        int first=Resistance(start,3),later=Resistance(v,4);  // ↳ Beide Ergebnisse stammen aus derselben ersten Erbsenfamilie.
        Check(first==3&&later==4,"Widerstandskraft der Erbsen vor und nach Rangwechsel · "+first+" / "+later);  // ↳ Der vierte Nachkomme verbessert dieses Merkmal nachweisbar.
        Console.WriteLine($"OK ZUCHTFOLGE · {rounds} Runden Buschbohnen · Generation {book.TopGeneration}, {book.Crosses} Kreuzungen, {book.Named} Hofsorten · Ansehen {prior} auf {earned.Points} · Erbsen aus 3 und 4 Nachkommen, Widerstandskraft {first+1} auf {later+1} von 5 · Laden");  // ↳ Nur nach erfolgreich verglichenen Saatposten melden.
    }  // ↳ Ende von EarnedStanding.

    public static void Run(){  // ↳ Definiert die Aktion Run
        Heredity();  // ↳ Ruft Heredity auf
        StorageLife();  // ↳ Lagerung bis in die zweite Folgekultur mit echter Aussaat verfolgen.
        SeedLots();  // ↳ Ruft SeedLots auf
        HarvestHints();  // ↳ Prüft die Ernteentscheidung vor dem vollständigen Stammbaumvergleich.
        CrossUrgency();  // ↳ Eine reifende Kreuzung verdeckt weder Verderb noch trockene Beete.
        PartialCross();  // ↳ Grenzt die Wirkung des bloßen Auftrags vom ersten tatsächlich gepflückten Korb ab.
        var family=Crossing(263);  // ↳ Initialisiert family mit Crossing(263)
        Check(family.SequenceEqual(Crossing(263)),"Gleiche Welt, gleiche Kreuzung");  // ↳ Prüft „Gleiche Welt, gleiche Kreuzung“
        Console.WriteLine($"OK ZÜCHTUNG Kreuzung · Blühtag, Artgrenze, gleiche Linie, Handelssaat als Elter, verblühter Auftrag, verworfene Kreuzung, F1 und F2 mit Stammbaum, {family[2]} Linien, in gleicher Welt wiederholbar");  // ↳ Gibt $"OK ZÜCHTUNG Kreuzung · Blühtag… aus
        Effects();  // ↳ Ruft Effects auf
        Care();  // ↳ Ruft Care auf
        Drought();  // ↳ Ruft Drought auf
        Rot();  // ↳ Ruft Rot auf
        Blight();  // ↳ Ruft Blight auf
        Gale();  // ↳ Ruft Gale auf
        Selection();  // ↳ Ruft Selection auf
        Standing();  // ↳ Ruft Standing auf
        StandTaste();  // ↳ Das persönliche Haushaltsgebot getrennt von der Dorfrunde prüfen.
        TastePrice();  // ↳ Ruft TastePrice auf
        Discard();  // ↳ Ruft Discard auf
        Varieties();  // ↳ Ruft Varieties auf
        Book();  // ↳ Ruft Book auf
        EarnedStanding();  // ↳ Erspielt die erste Ausleseschwelle aus der Gründung heraus.
        Generations();  // ↳ Ruft Generations auf
    }  // ↳ Ende von Run
}  // ↳ Ende von BreedingTests
