using Bloom;
using Tal;

// Breeding (BP-038) on top of seed saving (BP-032): heredity, seed lots,
// crossing, trait effects and the breeding book, each with save and reload.
static class BreedingTests
{
    static void Check(bool ok,string label){
        if(!ok)throw new InvalidOperationException("Züchtung · "+label);
    }
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void No(Result r,string part,string label)=>Check(!r.Ok&&r.Message.Contains(part),label+" · "+r.Message);
    static void Done(Valley v){
        int steps=0;
        while(v.Busy||v.Player.Next!=null||v.Helper.Next!=null){
            Check(steps++<900,"Arbeit hängt");
            v.Advance(.25);
        }
    }
    static void Work(Valley v,Result r){Ok(r);Done(v);}
    static Valley Reload(Valley v){
        byte[] file=ValleyStore.Encode(v);
        var other=ValleyStore.Decode(file);
        Check(file.SequenceEqual(ValleyStore.Encode(other)),"Wiedereinlesen nicht identisch");
        return other;
    }
    static int rejected;
    static void Rejected(Valley v,Action<Valley> damage,string label){
        rejected++;
        var copy=Reload(v);
        damage(copy);
        try{ValleyStore.Encode(copy);}
        catch(InvalidDataException){return;}
        throw new InvalidOperationException("Züchtung · beschädigter Stand gespeichert · "+label);
    }
    static int Genes(int yield,int taste,int pace,int hardiness,int first=2,int second=2){
        int genes=0;
        int[] levels=[yield,taste,pace,hardiness];
        for(int i=0;i<4;i++){
            genes=Genome.With(genes,2*i,Math.Min(2,levels[i]));
            genes=Genome.With(genes,2*i+1,levels[i]-Math.Min(2,levels[i]));
        }
        return Genome.With(Genome.With(genes,Genome.TraitLoci,first),Genome.TraitLoci+1,second);
    }
    // A line as an earlier game would have left it: its parent is no longer in the book.
    static Strain Inject(Valley v,string crop,int genes,int seeds,int grade=1){
        var bank=v.Diary.Bank??=new();
        var line=new Strain{Id=bank.Next+1,Crop=crop,Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,
            Seeds=seeds,Grade=seeds*grade,Saved=Math.Max(1,seeds)};
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Top=Math.Max(bank.Top,1);
        v.F.Seeds[crop]+=seeds;
        return line;
    }
    static Tile Bed(Valley v,Cell at)=>v.F.Find(v.At(at)!.Id)!;
    static Tile Sow(Valley v,Cell at,string crop,int line=0,int density=0){
        if(v.At(at)==null)Work(v,v.Order("hoe",at));
        Ok(v.ChooseSeed(crop,line));
        if(line==0){
            int missing=Planting.For(Valley.Content.Goods[crop],density).Portions-v.TradeStock(crop);
            if(missing>0)Ok(v.Buy(crop,missing));
        }
        Work(v,v.Order("sow",at,crop,density));
        var bed=Bed(v,at);
        Check(bed.Crop==crop&&(line==0?v.StrainOf(bed).Trade:v.StrainOf(bed).Id==line),"Aussaat "+crop);
        return bed;
    }
    static void Night(Valley v,Func<Tile,bool>? dry=null,bool sun=false){
        foreach(var t in v.F.Tiles){
            t.Weed=false;t.Care=0;
            if(t.Crop!="")t.Soil.Moisture=dry?.Invoke(t)==true?0:100;
        }
        if(sun)v.F.Weather="sun";
        Ok(v.Finish());
    }
    static int Ripen(Valley v,Cell at,int extra=0){
        int nights=0;
        while(!Bed(v,at).Ready){Check(nights++<12,"Reife bleibt aus");Night(v);}
        for(int i=0;i<extra;i++)Night(v);
        return nights;
    }

    static void Heredity(){
        foreach(string crop in new[]{"pea","bean"})foreach(uint seed in new uint[]{1,61,263,90210}){
            int trade=Genome.Founder(seed,crop);
            Check(Genome.Valid(trade)&&Enum.GetValues<Trait>().All(t=>Genome.Score(trade,t)==2)&&Genome.Stability(trade)<=10&&
                Genome.Rarity(trade,false)==0&&!Genome.Recessive(trade,0)&&!Genome.Recessive(trade,1)&&Genome.Carrier(trade,0),"Handelssaat");
        }
        int hybrid=Genome.Founder(61,"pea");
        (int,bool)[] Family(uint seed,string crop)=>Enumerable.Range(0,12).Select(n=>Genome.Offspring(seed,crop,hybrid,hybrid,n)).ToArray();
        var family=Family(61,"pea");
        Check(family.SequenceEqual(Family(61,"pea"))&&family.Distinct().Count()>=8&&
            !family.SequenceEqual(Family(62,"pea"))&&!family.SequenceEqual(Family(61,"bean")),"Gleiche Eltern und Welt");
        int[] split=new int[3];
        int mutants=0,draws=0;
        for(uint seed=1;seed<=40;seed++)for(int n=0;n<100;n++){
            var (child,mutant)=Genome.Offspring(seed,"pea",hybrid,hybrid,n);
            Check(Genome.Valid(child),"Erbgang");
            draws++;
            if(mutant){mutants++;continue;}
            for(int i=0;i<Genome.TraitLoci;i++)split[Genome.At(child,i)]++;
            // The forecast shown before a cross never promises less or more than the draw can give.
            var (next,odd)=Genome.Offspring(seed,"pea",child,hybrid,n);
            if(!odd)foreach(var trait in Enum.GetValues<Trait>()){
                var (low,high)=Genome.Range(child,hybrid,trait);
                Check(Genome.Score(next,trait)>=low&&Genome.Score(next,trait)<=high,"Aussicht der Nachkommen");
            }
        }
        Check(Genome.Range(hybrid,hybrid,Trait.Yield)==(0,4),"Aussicht der Hybridsaat");
        double total=split.Sum();
        Check(Math.Abs(split[1]/total-.5)<.02&&Math.Abs(split[0]/total-.25)<.02&&Math.Abs(split[2]/total-.25)<.02,"Spaltung 1:2:1");
        Check(mutants*Genome.MutationOdds>draws/2&&mutants*Genome.MutationOdds<draws*2,"Mutationsrate");
        // Pure lines breed true, their cross is uniform and mixed exactly where the parents differ.
        int rich=Genes(4,4,0,0,2,0),hardy=Genes(0,0,4,4,0,2),f1=0;
        for(int i=0;i<Genome.Loci;i++)f1=Genome.With(f1,i,Genome.At(rich,i)/2+Genome.At(hardy,i)/2);
        int changed=0;
        for(int n=0;n<240;n++){
            var (self,odd)=Genome.Offspring(61,"pea",rich,rich,n);
            var (cross,rare)=Genome.Offspring(61,"pea",rich,hardy,n);
            if(odd){
                changed++;
                Check(Enumerable.Range(0,Genome.Loci).Count(i=>Genome.At(self,i)!=Genome.At(rich,i))==1&&
                    Enumerable.Range(0,Genome.Loci).Sum(i=>Math.Abs(Genome.At(self,i)-Genome.At(rich,i)))==1,"Mutation ändert eine Anlage");
            }else Check(self==rich,"Reine Linie bleibt sortenecht");
            if(!rare)Check(cross==f1,"Einheitliche F1");
        }
        Check(Genome.Range(rich,rich,Trait.Yield)==(4,4)&&Genome.Range(rich,hardy,Trait.Pace)==(2,2)&&
            Valley.Prospect(new Strain{Genes=rich},new Strain{Genes=rich})=="Ertrag 5   ·   Geschmack 5   ·   Wuchstempo 1   ·   Widerstandskraft 1","Aussicht reiner Linien");
        Check(changed>0&&Genome.Stability(rich)==100&&Genome.Stability(f1)==0&&
            Enum.GetValues<Trait>().All(t=>Genome.Score(f1,t)==2)&&!Genome.Recessive(f1,0)&&!Genome.Recessive(f1,1),"Uniformität");
        Check(Genome.YieldShift(4,0)==1&&Genome.YieldShift(4,1)==1&&Genome.YieldShift(3,0)==1&&Genome.YieldShift(3,1)==0&&
            Genome.YieldShift(2,1)==0&&Genome.YieldShift(1,0)==0&&Genome.YieldShift(1,1)==-1&&Genome.YieldShift(0,0)==-1,"Ertragsstufen");
        Check(Genome.Head(4,false)==1&&Genome.Head(3,false)==1&&Genome.Head(3,true)==0&&Genome.Head(4,true)==1&&Genome.Head(2,false)==0&&
            Genome.Head(1,false)==-1&&Genome.Head(1,true)==0&&Genome.Head(0,true)==-1,"Reifestufen");
        Check(Genome.Burden(20,4)==14&&Genome.Burden(20,2)==20&&Genome.Burden(20,0)==26&&Genome.Spare(4)==2&&Genome.Spare(2)==0,"Belastbarkeit");
        Check(Genome.Rarity(Genes(2,2,2,2,0,2),false)==1&&Genome.Rarity(Genes(4,2,2,2,0,0),false)==3&&
            Genome.Rarity(Genes(2,2,2,2),true)==1&&Genome.Rarity(Genes(4,4,2,2),false)==1&&Genome.Rarity(Genes(4,4,4,2),false)==2,"Seltenheit");
        Console.WriteLine($"OK ZÜCHTUNG Erbgang · {draws} Nachkommen aus 40 Welten, Spaltung {split[0]}:{split[1]}:{split[2]}, {mutants} Mutationen, reine Linien sortenecht, einheitliche F1, gleiche Eltern und Welt ergeben gleiche Kinder");
    }

    static void SeedLots(){
        var v=Valley.Create(61);v.F.Money=400;
        Cell a=new(0,0),b=new(3,0),c=new(6,0);
        var bed=Sow(v,a,"pea");
        Check(v.Diary.Bank==null&&v.StrainOf(bed) is {Trade:true,Id:0}&&v.TraitsOf("pea") is {Yield:2,Own:false,Line:0}&&
            v.TraitsOf("radish") is {Taste:2,Own:false}&&v.BreedingRecord().Lines==0,"Handelssaat ohne Zuchtbuch");
        Ripen(v,a,2);
        int units=v.Game.HarvestUnits(Bed(v,a)),source=Bed(v,a).Id;
        var preview=v.ActionsAt(source).Single(x=>x.Key=="save_seed");
        Check(preview.Ready&&preview.Effect.Contains($"{units} Saatportionen")&&v.Player.Jobs.Count==0,
            "Handgriff nennt den tatsächlichen Ertrag vor der Buchung");
        Work(v,v.Perform(source,"save_seed"));
        Check(v.Message.Contains("2 Saatportionen")&&v.Message.Contains("Neue Linie")&&v.Message.Contains("Selbstung"),"Meldung · "+v.Message);
        v=Reload(v);
        var line=v.SeedLines("pea").Single();
        var hybrid=v.TradeSeed("pea");
        var (genes,mutant)=Genome.Offspring(v.S.Seed,"pea",hybrid.Genes,hybrid.Genes,0);
        Check(units==2&&line.Seeds==2&&line.Saved==2&&line.Generation==1&&line.Filial==2&&hybrid.Id>0&&line.Dam==hybrid.Id&&line.Sire==0&&
            line.Genes==genes&&line.Mutant==mutant&&line.Born==v.F.Day&&line.Bed==source&&v.TradeStock("pea")==0&&v.F.Seeds["pea"]==2&&
            v.Diary.OwnSeeds["pea"]==2&&v.BreedingRecord().Lines==1&&v.BreedingLog().Any(n=>n.Kind==BreedingEvent.Line&&n.Line==line.Id),"Erste eigene Linie");
        Check(v.Origin(line).Contains("Selbstung")&&v.Origin(line).Contains("Handelssaat")&&v.Origin(line).Contains($"Beet {source}")&&
            v.Origin(hybrid).Contains("Handel")&&v.Pedigree(line.Id) is [{Depth:0},{Depth:1,Line.Founder:true}],"Herkunft und Stammbaum");
        Check(v.SeedPlan("pea",0) is {Ok:true,Free:2} own&&own.Line==line.Id,"Eigene Saat ohne Handelssaat");
        Ok(v.Buy("pea",1));
        Check(v.SeedPlan("pea",0).Line==0&&v.TradeStock("pea")==1&&v.SeedPlan("pea",1) is {Ok:true} dense&&dense.Line==line.Id,
            "Handelssaat zuerst, Dichtsaat aus einem Posten");
        No(v.ChooseSeed("pea",999),"Zuchtbuch","Fremde Linie");
        No(v.ChooseSeed("bean",line.Id),"Zuchtbuch","Falsche Kultur");
        Work(v,v.Order("hoe",b));Work(v,v.Order("hoe",c));
        Ok(v.ChooseSeed("pea",line.Id));v=Reload(v);
        Ok(v.Order("sow",a,"pea"));Ok(v.Order("sow",b,"pea"));
        Check(v.Player.Jobs.Where(j=>j.Tool=="sow").All(j=>j.Line==line.Id)&&v.FreeOf("pea",line.Id)==0&&v.FreeSeed("pea")==1,"Vormerkung je Posten");
        No(v.Order("sow",c,"pea"),"andere Saat","Gewählter Posten wird nie still ersetzt");
        v=Reload(v);v.Cancel();Done(v);
        Check(v.FreeOf("pea",line.Id)==2&&v.F.Seeds["pea"]==3,"Storno gibt den Posten frei");
        Work(v,v.Order("sow",a,"pea"));v=Reload(v);
        Check(v.StrainOf(Bed(v,a)).Id==line.Id&&v.Line(line.Id) is {Seeds:1,Sown:1}&&v.F.Seeds["pea"]==2&&v.ChosenSeed("pea")==line.Id,"Aussaat aus dem Posten");
        Work(v,v.Order("sow",b,"pea"));
        Check(v.Line(line.Id)!.Seeds==0&&v.ChosenSeed("pea")==0&&v.SeedPlan("pea",0).Line==0,"Aufgebrauchter Posten gibt die Wahl frei");
        Work(v,v.Order("sow",c,"pea"));
        Check(v.StrainOf(Bed(v,c)).Trade&&v.F.Seeds["pea"]==0,"Handelssaat daneben");
        Ripen(v,a);Ripen(v,c);
        int own1=v.Game.HarvestUnits(Bed(v,a));
        Work(v,v.Order("harvest",a));Work(v,v.Order("harvest",c));v=Reload(v);
        var bred=v.S.Lots.Single(l=>l.Source==Bed(v,a).Id);
        var plain=v.S.Lots.Single(l=>l.Source==Bed(v,c).Id);
        var traits=v.TraitsOf(bred)!;
        line=v.Line(line.Id)!;
        Check(bred.Line==line.Id&&bred.N==own1&&traits.Line==line.Id&&traits.Own&&traits.Yield==line.Score(Trait.Yield)&&
            traits.Taste==line.Score(Trait.Taste)&&traits.TasteScore==25*traits.Taste&&traits.Stability==line.Stability&&
            plain.Line==0&&v.TraitsOf(plain) is {Own:false,Line:0}&&line.Picked==own1&&v.StrainOf(Bed(v,a)).Id==line.Id,"Sorte der Charge");
        Rejected(v,x=>x.Diary.Bank!.Lines.First(l=>!l.Founder).Seeds+=1,"Bestand ohne Saat");
        Rejected(v,x=>x.Diary.Bank!.Lines[^1].Genes|=3,"Unmögliche Anlage");
        Rejected(v,x=>x.S.Lots[x.S.Lots.IndexOf(x.S.Lots.Single(l=>l.Line!=0))]=x.S.Lots.Single(l=>l.Line!=0) with{Line=999},"Charge fremder Linie");
        Rejected(v,x=>x.Diary.Nature!.Beds[Bed(x,a).Id].Line=999,"Beet fremder Linie");
        Rejected(v,x=>x.Diary.Bank!.Sow["pea"]=999,"Wahl fremder Linie");
        Rejected(v,x=>x.Diary.Bank=null,"Verweise ohne Zuchtbuch");
        Rejected(v,x=>x.Diary.Bank!.Lines[^1].Name="Zu früh",x=>x.Diary.Bank!.Lines[^1].Stability<SeedBank.NameStability,"Name ohne Stabilität");
        Console.WriteLine($"OK ZÜCHTUNG Saatgutbank · Handelssaat, erste Linie mit {units} Portionen, Herkunft, Postenwahl, Vormerkung, Storno, Aufbrauchen, Sorte der Erntecharge, {rejected} beschädigte Stände abgewiesen, Speichern und Laden in jedem Schritt");
    }
    static void Rejected(Valley v,Action<Valley> damage,Func<Valley,bool> applies,string label){
        if(applies(v))Rejected(v,damage,label);
    }

    static int[] Crossing(uint seed){
        var v=Valley.Create(seed);v.F.Money=600;
        var rich=Inject(v,"pea",Genes(4,0,2,2,2,2),4);
        var fine=Inject(v,"pea",Genes(0,4,2,2,0,2),4);
        Cell m=new(0,0),f=new(3,0),same=new(6,0),plain=new(0,3),second=new(3,3),bean=new(6,3);
        Sow(v,m,"pea",rich.Id);Sow(v,same,"pea",rich.Id);Sow(v,f,"pea",fine.Id);
        Sow(v,plain,"pea");Sow(v,second,"pea");Sow(v,bean,"bean");
        v=Reload(v);
        int father=Bed(v,f).Id;
        No(v.Cross(m,father),"blüht noch nicht","Vor der Blüte");
        for(int i=0;i<3;i++)Night(v);
        Check(v.InBloom(Bed(v,m))&&v.InBloom(Bed(v,f))&&v.InBloom(Bed(v,bean)),"Blühtag");
        No(v.Cross(m,Bed(v,bean).Id),"kreuzen sich nicht","Artgrenze");
        No(v.Cross(m,Bed(v,same).Id),"dieselbe Linie","Gleiche Linie");
        No(v.Cross(plain,Bed(v,second).Id),"Handelssaat","Zwei Beete Handelssaat");
        No(v.Cross(m,Bed(v,m).Id),"zweites","Eigener Pollen");
        No(v.Cross(m,999),"zweites","Unbekanntes Beet");
        No(v.Cross(new(9,9),father),"Beet","Kein Beet");
        Check(v.PollenDonors(Bed(v,m)).Count()==5&&v.PollenDonors(Bed(v,m)).Count(x=>x.Check.Ok)==3,"Elternliste mit Sperrgründen");
        Ok(v.Cross(m,father));
        Check(v.Player.Jobs.Single() is {Tool:"cross"} job&&job.Mate==father&&job.K=="pea","Auftrag");
        No(v.Cross(m,father),"vorgemerkt","Doppelauftrag");
        v.Advance(.4);v=Reload(v);Done(v);
        Check(v.PollenOf(Bed(v,m))?.Id==fine.Id&&v.BreedingRecord().Crosses==1&&v.Message.Contains("bestäubt"),"Bestäubung · "+v.Message);
        No(v.Cross(m,Bed(v,plain).Id),"bereits bestäubt","Zweite Bestäubung");
        // Trade seed may be a parent. A cross left in the queue is void after the night.
        Work(v,v.Cross(plain,father));
        var trade=v.TradeSeed("pea");
        Check(trade.Id>0&&v.PollenOf(Bed(v,plain))?.Id==fine.Id&&v.BreedingRecord().Crosses==2,"Handelssaat als Mutter");
        v.F.Minutes=1439.6;
        Ok(v.Cross(second,father));
        v.Advance(1);
        Check(v.F.Minutes<1439&&!v.Player.Jobs.Any(j=>j.Tool=="cross")&&v.PollenOf(Bed(v,second))==null,"Verblühter Auftrag");
        v=Reload(v);Done(v);
        Ripen(v,m,2);
        Work(v,v.Order("harvest",plain));
        Check(v.S.Journal.Any(x=>x.Contains("verworfen"))&&v.PollenOf(Bed(v,plain))==null&&v.S.Lots.Single().Line==0,"Frischernte verwirft die Kreuzung · "+v.S.Journal[0]);
        Work(v,v.Order("save_seed",m));v=Reload(v);
        var f1=v.SeedLines("pea").First();
        var expected=Genome.Offspring(v.S.Seed,"pea",rich.Genes,fine.Genes,0);
        Check(f1.Dam==rich.Id&&f1.Sire==fine.Id&&f1.Crossbred&&f1.Filial==1&&f1.Generation==2&&f1.Genes==expected.Genes&&
            f1.Mutant==expected.Mutant&&f1.Seeds>=2&&v.Origin(f1).Contains("Kreuzung")&&
            v.BreedingLog(f1.Id).Any(n=>n.Kind==BreedingEvent.Line)&&v.BreedingLog(rich.Id).Any(n=>n.Kind==BreedingEvent.Cross),"F1 · "+v.Origin(f1));
        var tree=v.Pedigree(f1.Id);
        Check(tree.Count==5&&tree[1] is {Role:"Mutter",Line:not null}&&tree[1].Id==rich.Id&&tree[2].Line==null&&
            tree[3] is {Role:"Vater"}&&tree[3].Id==fine.Id,"Stammbaum");
        // Second generation: the selfed F1 segregates, same parents and world give the same family again.
        Cell g=new(9,0);
        Sow(v,g,"pea",f1.Id);
        Ripen(v,g,2);
        Work(v,v.Order("save_seed",g));v=Reload(v);
        var f2=v.SeedLines("pea").First();
        f1=v.Line(f1.Id)!;
        var again=Genome.Offspring(v.S.Seed,"pea",f1.Genes,f1.Genes,0);
        Check(f2.Genes==again.Genes&&f2.Mutant==again.Mutant&&(f2.Id==f1.Id||f2.Dam==f1.Id&&f2.Sire==0&&f2.Filial==2&&f2.Generation==3)&&
            v.BreedingRecord().TopGeneration>=f2.Generation,"F2");
        return [f1.Genes,f2.Genes,v.BreedingRecord().Lines,v.BreedingRecord().Crosses];
    }

    static void Effects(){
        var v=Valley.Create(61);v.F.Money=900;
        var rich=Inject(v,"pea",Genes(4,2,2,2),5);
        var early=Inject(v,"pea",Genes(3,2,2,2),1);
        var poor=Inject(v,"pea",Genes(0,2,2,2),1);
        var quick=Inject(v,"pea",Genes(2,2,4,2),1);
        var slow=Inject(v,"pea",Genes(2,2,0,2),1);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3),c6=new(6,3),c7=new(9,3);
        Sow(v,c0,"pea");Sow(v,c1,"pea",rich.Id);Sow(v,c2,"pea",early.Id);Sow(v,c3,"pea",poor.Id);
        Sow(v,c4,"pea",quick.Id);Sow(v,c5,"pea",slow.Id);Sow(v,c6,"pea",rich.Id,1);Sow(v,c7,"pea",rich.Id,-2);
        int days=Valley.Content.Goods["pea"].Days,regrow=Valley.Content.Goods["pea"].Regrow;
        Check(Bed(v,c0).Age==0&&Bed(v,c4).Age==1&&Bed(v,c5).Age==0,"Vorsprung schneller Linien");
        v=Reload(v);
        var first=new Dictionary<Cell,int>();
        Cell[] all=[c0,c1,c2,c3,c4,c5,c6,c7];
        for(int night=1;night<=days+2&&first.Count<all.Length;night++){
            Night(v);
            foreach(var c in all)if(Bed(v,c).Ready)first.TryAdd(c,night);
        }
        Check(first[c0]==days&&first[c4]==days-1&&first[c5]==days+1&&first[c1]==days,"Reifezeit · "+string.Join(",",all.Select(c=>first.GetValueOrDefault(c))));
        int Units(Cell c)=>v.Game.HarvestUnits(Bed(v,c));
        Check(Units(c0)==2&&Units(c1)==3&&Units(c2)==3&&Units(c3)==1&&Units(c4)==2&&Units(c7)==1,"Ertrag der ersten Ernte");
        // Derselbe Trockenstress darf bei einer schwachen Linie keine
        // Phantomverluste und bei einer starken keine Extraeinheit erzeugen.
        var stress=Reload(v);
        Ok(stress.SetDryRule(2));
        foreach(var c in new[]{c1,c3})stress.History(Bed(stress,c))!.Thirst=6;
        var high=Bed(stress,c1);
        var low=Bed(stress,c3);
        Check(stress.Game.HarvestUnits(high)==1&&stress.DryLoss(high)==2&&
              stress.Game.HarvestUnits(low)==1&&stress.DryLoss(low)==0,"Tatsächliche Einbuße je Linie");
        int lost=stress.S.Dry!.Lost;
        Ok(stress.Order("harvest",c1));
        stress=Reload(stress);Done(stress);
        Work(stress,stress.Order("harvest",c3));
        Check(stress.S.Dry!.Lost==lost+2&&stress.Stock==2&&stress.S.Lots.Select(l=>l.Line).ToHashSet().SetEquals([rich.Id,poor.Id]),
            "Mindesternte, Verlust und Herkunft nach Laden");
        Console.WriteLine("OK LINIENERTRAG · Sechs Stressnächte, zwei Linien, Mindesternte je ein Stück, tatsächlicher Verlust zwei und null, Herkunft nach Laden");
        int dense=Units(c6);
        Check(dense==Planting.For(Bed(v,c6)).Yield+1-(Bed(v,c6).Soil.Deficit?1:0)&&dense>=3,"Dichtsaat");
        foreach(var c in new[]{c0,c1,c2,c3,c4,c5,c6}){
            Work(v,v.Order("harvest",c));
            if(v.Stock>=6){var lot=v.S.Lots[0];Work(v,v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));}
        }
        v=Reload(v);
        Check(Bed(v,c0).Age==days-regrow&&Bed(v,c4).Age==days-regrow+1&&v.InBloom(Bed(v,c4)),"Nachwuchs mit Vorsprung");
        var second=new Dictionary<Cell,int>();
        for(int night=1;night<=regrow+2&&second.Count<6;night++){
            Night(v);
            foreach(var c in new[]{c0,c1,c2,c3,c4,c5})if(Bed(v,c).Ready)second.TryAdd(c,night);
        }
        Check(second[c0]==regrow&&second[c4]==regrow-1&&second[c5]==regrow+1,"Nachreife");
        Check(Units(c0)==2&&Units(c1)==3&&Units(c2)==2&&Units(c3)==1,"Ertrag der Nachernte");
        // Drought stress and the line's yield meet on the same harvest. The stress takes its unit first,
        // the line then adds or removes its own, and the last unit always stays.
        Check(v.SetDryRule(2).Ok,"Regel Trockenperioden");
        foreach(var c in new[]{c0,c1,c3})v.History(Bed(v,c))!.Thirst=3;
        v=Reload(v);
        string thirsty=$"{Units(c3)}/{Units(c0)}/{Units(c1)}";
        Check(thirsty=="1/1/2"&&v.DryLoss(Bed(v,c1))==1&&v.Game.Grade(Bed(v,c1))<=1,"Trockenstress und Ertragsanlage · "+thirsty);
        Check(v.SetDryRule(0).Ok&&Units(c0)==2&&Units(c1)==3&&Units(c3)==1,"Ertrag ohne Trockenregel");
        v=Reload(v);
        Console.WriteLine($"OK ZÜCHTUNG Merkmale · Ertrag {Units(c3)}/{Units(c0)}/{Units(c1)} Stück, Dichtsaat {dense}, Einzelpflanze unverändert, Reife {first[c4]}/{first[c0]}/{first[c5]} Nächte, Nachreife {second[c4]}/{second[c0]}/{second[c5]}, unter Trockenstress {thirsty} Stück, Chargen über der Abstandsprognose speicherbar");
    }

    static void Care(){
        // Vitality of the seed follows the care of the stand, the genes do not.
        int pure=Genes(2,2,2,2);
        uint seed=Enumerable.Range(1,400).Select(i=>(uint)i).First(s=>
            !Genome.Offspring(s,"pea",pure,pure,0).Mutant&&!Genome.Offspring(s,"pea",pure,pure,1).Mutant);
        var v=Valley.Create(seed);v.F.Money=600;v.F.Options.Length=7;
        for(int i=0;i<7;i++)Ok(v.Finish());
        var line=Inject(v,"pea",pure,2,2);
        var tough=Inject(v,"pea",Genes(2,2,2,4),2);
        var tender=Inject(v,"pea",Genes(2,2,2,0),2);
        Cell a=new(0,0),b=new(3,0),c=new(6,0),d=new(9,0),e=new(0,3),f=new(3,3),g=new(6,3),h=new(9,3);
        Sow(v,a,"pea",line.Id);Sow(v,b,"pea",line.Id);
        Sow(v,c,"pea");Sow(v,d,"pea",tough.Id);Sow(v,e,"pea",tender.Id);
        Sow(v,f,"pea");Sow(v,g,"pea",tough.Id);Sow(v,h,"pea",tender.Id);
        Check(v.History(Bed(v,a))!.SeedGrade==2&&v.History(Bed(v,c))!.SeedGrade==1&&v.Line(line.Id)!.Seeds==0,"Saatgüte des Postens");
        // Summer sun on a cool-season crop: two stress days cost the grade.
        var dry=new HashSet<int>{Bed(v,f).Id,Bed(v,g).Id,Bed(v,h).Id};
        int load=v.InspectPlant(Bed(v,f)) is var sample&&sample.Water>=0?0:0;
        v.F.Weather="sun";
        foreach(var t in v.F.Tiles)t.Soil.Moisture=dry.Contains(t.Id)?0:100;
        Check(v.Outlook(Bed(v,c),"pea",0).Heat,"Sommerhitze");
        load=v.InspectPlant(Bed(v,f)).Burden;
        Night(v,t=>dry.Contains(t.Id),true);
        Check(Bed(v,c).Exposure==1&&Bed(v,d).Exposure==0&&Bed(v,e).Exposure==2,"Erster Stresstag");
        int plain=v.History(Bed(v,f))!.Stress,hard=v.History(Bed(v,g))!.Stress,soft=v.History(Bed(v,h))!.Stress;
        Check(load>0&&plain==Math.Max(0,load-6)&&hard==Math.Max(0,Genome.Burden(load,4)-6)&&soft==Math.Max(0,Genome.Burden(load,0)-6)&&hard<plain&&plain<soft,
            $"Belastung {hard}/{plain}/{soft} aus {load}");
        v=Reload(v);
        Night(v,t=>dry.Contains(t.Id),true);
        Check(Bed(v,c).Exposure==2&&Bed(v,d).Exposure==0&&v.History(Bed(v,d))!.Spared==2,"Zweiter Stresstag");
        Check(v.Game.Grade(Bed(v,d))==v.Game.Grade(Bed(v,c))+1,"Güte bleibt bei robuster Linie");
        Night(v,t=>dry.Contains(t.Id),true);
        Check(Bed(v,d).Exposure==1,"Dritter Stresstag");
        v=Reload(v);
        Night(v,t=>dry.Contains(t.Id),true);
        Check(Bed(v,d).Exposure==2&&Bed(v,d).Ready,"Vierter Stresstag");
        // Two stands of the same pure line: one weakened, one in best condition.
        Ripen(v,a,2);Ripen(v,b,2);
        var weak=v.History(Bed(v,a))!;var best=v.History(Bed(v,b))!;
        weak.Vigor=50;weak.Stress=80;best.Vigor=100;best.Stress=0;best.Scar=0;
        Work(v,v.Order("save_seed",a));
        line=v.Line(line.Id)!;
        Check(line.Seeds==2&&line.SeedGrade==0&&line.Generation==1&&v.Message.Contains("Sortenecht"),"Schwache Saat, gleiche Anlagen · "+v.Message);
        Work(v,v.Order("save_seed",b));v=Reload(v);
        line=v.Line(line.Id)!;
        Check(line.Seeds==4&&line.Grade==4&&line.SeedGrade==1&&line.Genes==pure&&v.SeedLines("pea").Count()==3&&
            v.BreedingLog(line.Id).Count(n=>n.Kind==BreedingEvent.Seed)==2&&v.BreedingRecord().Lines==3,"Sortenecht nachgezogen");
        Sow(v,a,"pea",line.Id);
        Check(v.History(Bed(v,a))!.SeedGrade==1&&v.Line(line.Id)!.Seeds==3,"Folgekultur");
        Console.WriteLine($"OK ZÜCHTUNG Pflege · Saatgüte folgt dem Bestand, Anlagen bleiben, Belastung {hard}/{plain}/{soft}, Stresstage 4/2/1 bis zum Güteverlust, sortenechter Nachbau mit Speichern und Laden");
    }

    static void Rot(){
        // A wet spell charges rot nights by the rule of the dry spell: hardy lines count fewer, tender ones one more. The chain keeps the raw count.
        var v=Valley.Create(61);v.F.Money=900;
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);
        Cell[] all=[c0,c1,c2,c3];
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);
        for(int night=0;all.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}
        v=Reload(v);
        int First(Cell c,bool unit){
            var record=v.History(Bed(v,c))!;
            for(int n=1;n<=9;n++){
                record.Rot=n;
                var toll=v.WetToll(Bed(v,c));
                if(unit?toll.Missing>0:toll.Grade<0){record.Rot=0;return n;}
            }
            record.Rot=0;return 0;
        }
        string Table(bool unit)=>string.Join("/",new[]{c1,c0,c2,c3}.Select(c=>First(c,unit)));
        var rows=new List<string>();
        foreach(var (rule,grade,unit) in new[]{(1,"1/2/3/4","3/4/5/6"),(2,"1/2/3/4","2/3/4/5"),(3,"1/1/2/3","1/2/3/4")}){
            Ok(v.SetWetRule(rule));
            Check(Table(false)==grade&&Table(true)==unit,$"Fäulnisschwellen Regel {rule} · Güte {Table(false)} · Stück {Table(true)}");
            rows.Add($"{grade} und {unit}");
        }
        // Two rot nights under the light rule: trade seed and the tender line lose the grade, the hardy lines keep it.
        int Grade(Cell c)=>v.Game.Grade(Bed(v,c));
        int[] before=all.Select(Grade).ToArray();
        Ok(v.SetWetRule(1));
        foreach(var c in all)v.History(Bed(v,c))!.Rot=2;
        v=Reload(v);
        string fall=string.Join(",",all.Select((c,i)=>before[i]-Grade(c)));
        Check(fall=="1,1,0,0"&&all.All(c=>v.History(Bed(v,c))!.Rot==2),"Zwei Fäulnisnächte · Güteverlust "+fall);
        Check(v.RotNote(Bed(v,c0))=="Fäulnis 2 Nächte"&&v.RotNote(Bed(v,c1))=="Fäulnis 2 Nächte, zählt bei dieser Linie wie 3"&&
              v.RotNote(Bed(v,c2))=="Fäulnis 2 Nächte, zählt bei dieser Linie wie 1"&&v.RotNote(Bed(v,c3))=="Fäulnis 2 Nächte, zählt bei dieser Linie nicht","Hinweis am Beet");
        var links=v.WetChain().Links.ToDictionary(l=>l.Key);
        var calm=Valley.Create(61);Ok(calm.SetWetRule(2));
        Check(links["grade"].Cause.Contains("Robuste eigene Linien")&&links["yield"].Cause.Contains("Widerstandskraft")&&
              calm.WetChain().Links.All(l=>!l.Cause.Contains("eigene")),"Glieder nennen die Linien nur auf einem Hof mit eigener Zucht");
        Check(links["rot"].Figure=="4 Beete"&&links["grade"].Figure=="2 Beete",$"Kette zählt alle Beete · {links["rot"].Figure} · {links["grade"].Figure}");
        Console.WriteLine($"OK ZÜCHTUNG Fäulnis · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Güteverlust und erstes Stück ab Fäulnisnacht {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · zwei Nächte: Güteverlust {fall} · Kette mit rohen Nächten · Speichern und Laden");
    }
    static void Blight(){
        // Pest and fungus pressure: hardy lines reach the damage threshold one or two nights later, tender ones one night early.
        var v=Valley.Create(61);v.F.Money=900;
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);
        Cell[] order=[c1,c0,c2,c3];
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);
        // Nights of full pressure until a stand crosses the threshold, per rule level, for fungus (9) and insects (8).
        int Nights(Cell c,int gain){int spread=v.Spread(Bed(v,c),gain);return (Valley.Outbreak+spread-1)/spread;}
        string Table(int gain)=>string.Join("/",order.Select(c=>Nights(c,gain)));
        var rows=new List<string>();
        foreach(var (level,fungus,insects) in new[]{(1,"2/3/4/5","3/4/5/6"),(2,"1/2/3/4","1/2/3/4"),(3,"1/1/2/3","1/2/3/4")}){
            Check(Table(9*level)==fungus&&Table(8*level)==insects,$"Befallsschwellen Stufe {level} · Pilz {Table(9*level)} · Fraß {Table(8*level)}");
            Check(v.Spread(Bed(v,c0),9*level)==9*level&&v.Spread(Bed(v,c3),9*level)<=9*level&&v.Spread(Bed(v,c1),9*level)>=9*level,"Handelssaat unverändert, Richtung je Linie");
            rows.Add($"{fungus} und {insects}");
        }
        Check(order.All(c=>v.Spread(Bed(v,c),0)==0&&v.Spread(Bed(v,c),-12)==-12),"Abklingen unverändert");
        // The same wet nights in the field under the middle rule: every stand counts its own pressure.
        // Spores need more than 8 °C. The first eight nights of the season warm up without the rule.
        void Wet(){
            foreach(var t in v.F.Tiles.Where(t=>t.Crop!="")){t.Weed=false;t.Care=0;t.Soil.Moisture=60;if(t.Density==0)t.Density=1;}
            v.F.Weather="rain";Ok(v.Finish());
        }
        for(int night=0;night<8;night++)Wet();
        Check(order.All(c=>v.History(Bed(v,c))!.Infection==0),"Ohne Regel kein Befall");
        v.SetNature(HabitatSettings.Relaxed with{Infestation=2});
        var first=order.ToDictionary(c=>c,_=>0);
        for(int night=1;night<=4;night++){
            Wet();
            foreach(var c in order)if(first[c]==0&&v.History(Bed(v,c))!.Infection>=Valley.Outbreak)first[c]=night;
        }
        string field=string.Join("/",order.Select(c=>first[c]));
        string pressure=string.Join("/",order.Select(c=>v.History(Bed(v,c))!.Infection));
        v=Reload(v);
        Check(field=="1/2/3/4"&&string.Join("/",order.Select(c=>v.History(Bed(v,c))!.Infection))==pressure,$"Feld bei Mittel · erste Befallsnacht {field} · Befall {pressure}");
        Check(order.All(c=>v.InspectPlant(Bed(v,c)).Causes.HasFlag(Injury.Mildew)==v.History(Bed(v,c))!.Infection>=Valley.Outbreak),"Pilzbefall folgt der Schwelle");
        Console.WriteLine($"OK ZÜCHTUNG Befall · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Schwelle nach Pilznacht und Fraßnacht {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · vier warme nasse Nächte bei Mittel im Feld: erste Befallsnacht {field}, Befall {pressure} · Speichern und Laden");
    }
    static void Gale(){
        // Hardy lines stand firmer in the wind. The air at the bed and the steady wind stay the same, only the gusts that lay or break the shoots move.
        var v=Valley.Create(61);v.F.Money=900;
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0);
        Cell[] order=[c1,c0,c2,c3];
        Sow(v,c0,"pea");Sow(v,c1,"pea",tender.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);
        for(int night=0;order.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}
        v=Reload(v);
        // Same soil water and no stress on every bed, so only the line differs.
        foreach(var c in order){Bed(v,c).Soil.Moisture=60;v.History(Bed(v,c))!.Stress=0;}
        WindLoad Load(Cell c)=>v.WindLoadOn(Bed(v,c),new Wind(1,0,7,12));
        var trade=Load(c0);
        string share=string.Join("/",order.Select(c=>(int)Math.Round(100*Load(c).Firmness/trade.Firmness)));
        string Speeds(Func<WindLoad,float> limit)=>string.Join("/",order.Select(c=>limit(Load(c)).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)));
        float[] lay=order.Select(c=>Load(c).Lodge).ToArray(),snap=order.Select(c=>Load(c).Break).ToArray();
        Check(share=="96/100/104/108"&&lay[0]<lay[1]&&lay[1]<lay[2]&&lay[2]<lay[3]&&snap[0]<snap[1]&&snap[1]<snap[2]&&snap[2]<snap[3]&&
              order.All(c=>Load(c).Plant.Strain==trade.Plant.Strain),$"Standfestigkeit je Linie · {share} · Kippen ab {Speeds(l=>l.Lodge)} · Brechen ab {Speeds(l=>l.Break)}");
        // The same gust at the same place: trade seed is laid over, the toughest line still stands.
        var toughest=Load(c3);
        var gust=trade.Air with{Gust=(trade.Lodge+toughest.Lodge)/2};
        Check((trade with{Air=gust}).Level==WindStrain.Lodging&&(toughest with{Air=gust}).Level<WindStrain.Lodging,
            "Gleiche Böe: Handelssaat kippt, sehr robuste Linie steht");
        v=Reload(v);
        Check(order.All(c=>Math.Abs(v.LineFirmness(Bed(v,c))-Genome.Firmness(v.StrainOf(Bed(v,c)).Score(Trait.Hardiness)))<1e-6),"Nach dem Laden gleich");
        Console.WriteLine($"OK ZÜCHTUNG Wind · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Standfestigkeit {share} % · reife Erbsen kippen ab Böen von {Speeds(l=>l.Lodge)} m/s und brechen ab {Speeds(l=>l.Break)} m/s · gleiche Böe: Handelssaat kippt, sehr robuste Linie steht · Dauerwind gleich · Speichern und Laden");
    }
    static void Selection(){
        // Selection keeps the best of three children for the chosen trait and costs one seed portion.
        // Two farms of the same world save seed from the same bed, one of them selects on yield.
        int founder=Genome.Founder(61,"pea");
        double Mean(Func<int,int> score)=>Enumerable.Range(0,400).Average(score);
        double free=Mean(n=>Genome.Score(Genome.Offspring(61,"pea",founder,founder,n).Genes,Trait.Yield));
        double chosen=Mean(n=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield).Genes,Trait.Yield));
        Check(Enumerable.Range(0,400).All(n=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield).Genes,Trait.Yield)>=
              Genome.Score(Genome.Offspring(61,"pea",founder,founder,n).Genes,Trait.Yield))&&chosen>free+.4,$"Auslese hebt den Ertrag · {free:0.00} → {chosen:0.00}");
        var plain=Valley.Create(61);var picked=Valley.Create(61);
        plain.F.Money=picked.F.Money=900;
        No(picked.SetSelection("lettuce",Trait.Yield),"kein Saatgut","Auslese bei Salat");
        No(picked.SetSelection("pea",null),"keine Auslese","Leere Auslese");
        Ok(picked.SetSelection("pea",Trait.Taste));
        Ok(picked.SetSelection("pea",Trait.Yield));
        No(picked.SetSelection("pea",Trait.Yield),"bereits gewählt","Doppelte Auslese");
        picked=Reload(picked);
        Check(picked.Selection("pea")==Trait.Yield&&picked.Selection("bean")==null&&plain.Selection("pea")==null&&picked.SeedLines().Count()==0,"Auslese gespeichert, Zuchtbuch ohne Linie");
        Cell at=new(0,0);
        foreach(var v in new[]{plain,picked}){Sow(v,at,"pea");Ripen(v,at,2);}
        int units=plain.Game.HarvestUnits(Bed(plain,at));
        Check(units>=2&&picked.Game.HarvestUnits(Bed(picked,at))==units&&picked.SeedPortions(Bed(picked,at))==units-1&&plain.SeedPortions(Bed(plain,at))==units&&
              picked.CanSaveSeed(Bed(picked,at)).Message.EndsWith(" · Auslese Ertrag")&&!plain.CanSaveSeed(Bed(plain,at)).Message.Contains("Auslese"),"Eine Saatportion weniger · "+picked.CanSaveSeed(Bed(picked,at)).Message);
        Work(plain,plain.Order("save_seed",at));Work(picked,picked.Order("save_seed",at));
        plain=Reload(plain);picked=Reload(picked);
        var a=plain.SeedLines("pea").Single();var b=picked.SeedLines("pea").Single();
        var expected=Genome.Selected(61,"pea",founder,founder,0,Trait.Yield);
        Check(a.Genes==Genome.Offspring(61,"pea",founder,founder,0).Genes&&b.Genes==expected.Genes&&b.Mutant==expected.Mutant&&
              a.Selected==0&&b.Selected==1+(int)Trait.Yield&&b.Score(Trait.Yield)>=a.Score(Trait.Yield)&&a.Seeds==units&&b.Seeds==units-1,
              $"Saatgewinnung · Ertrag {a.Score(Trait.Yield)+1} gegen {b.Score(Trait.Yield)+1} von 5 · Saat {a.Seeds} gegen {b.Seeds}");
        var note=picked.BreedingLog(b.Id).Single(n=>n.Kind==BreedingEvent.Line);
        string portions=units-1==1?"1 Saatportion":$"{units-1} Saatportionen";
        Check(note.Text==$"Neue Linie (Auslese Ertrag) · {portions} von Beet {b.Bed}","Zuchtbuch · "+note.Text);
        // A line that breeds true has nothing to choose from: full seed, the same child.
        var pure=Inject(picked,"pea",Genes(4,2,2,2),3);
        Check(pure.Stability==100,"Reinerbige Linie");
        Cell second=new(3,0);
        Sow(picked,second,"pea",pure.Id);Ripen(picked,second,2);
        int full=picked.Game.HarvestUnits(Bed(picked,second));
        Check(picked.Selecting(Bed(picked,second))==null&&picked.SeedPortions(Bed(picked,second))==full&&!picked.CanSaveSeed(Bed(picked,second)).Message.Contains("Auslese"),"Sortenechte Linie ohne Abzug");
        // A single plant gives one portion and has nothing to spare: no selection, no deduction.
        Cell lone=new(6,0);
        Sow(picked,lone,"pea",0,-2);Ripen(picked,lone,2);
        Check(picked.Game.HarvestUnits(Bed(picked,lone))==1&&picked.Selecting(Bed(picked,lone))==null&&picked.SeedPortions(Bed(picked,lone))==1&&
              picked.CanSaveSeed(Bed(picked,lone)).Message=="1 Saatportion statt Frischernte","Einzelpflanze ohne Auslese · "+picked.CanSaveSeed(Bed(picked,lone)).Message);
        Ok(picked.SetSelection("pea",null));
        picked=Reload(picked);
        Check(picked.Selection("pea")==null&&picked.Diary.Bank!.Select==null,"Auslese aufgehoben");
        Console.WriteLine($"OK ZÜCHTUNG Auslese · bester von {Genome.Choice} Nachkommen je Saatgewinnung, Ertragsstufe im Mittel {free+1:0.00} → {chosen+1:0.00} von 5 über 400 Familien, nie schlechter · Saat {units} → {units-1} {(units-1==1?"Portion":"Portionen")} · Zuchtbuch nennt die Auslese · sortenechte Linie und Einzelpflanze ohne Abzug · Salat gesperrt · Speichern und Laden");
    }
    static void Standing(){
        // Selection grows with the standing of the farm (BP-038.10): best of three, of four from the rank Geschätzter Hof,
        // of five from Musterhof. A wider choice only adds candidates, so it is never worse and stays reproducible.
        Check(Genome.Pools.Length==HonourBook.Ranks.Length&&Enumerable.Range(0,7).Select(Genome.PoolAt).SequenceEqual([3,3,4,4,5,5,5]),"Auslese je Rang");
        int founder=Genome.Founder(61,"pea");
        int Score(int n,int pool)=>Genome.Score(Genome.Selected(61,"pea",founder,founder,n,Trait.Yield,pool).Genes,Trait.Yield);
        Check(Enumerable.Range(0,400).All(n=>Score(n,5)>=Score(n,4)&&Score(n,4)>=Score(n,3)&&
            Genome.Selected(61,"pea",founder,founder,n,Trait.Yield,3)==Genome.Selected(61,"pea",founder,founder,n,Trait.Yield)),"Mehr Nachkommen nie schlechter");
        double three=Enumerable.Range(0,400).Average(n=>Score(n,3)),four=Enumerable.Range(0,400).Average(n=>Score(n,4)),five=Enumerable.Range(0,400).Average(n=>Score(n,5));
        Check(four>three&&five>four,$"Auslese je Rang · {three+1:0.00} · {four+1:0.00} · {five+1:0.00}");
        var v=Valley.Create(61);v.F.Money=900;
        Check(v.SelectionPool==3&&v.SelectionRank()==2&&v.SelectionOutlook()=="Ab dem Rang Geschätzter Hof von 4.","Neuer Hof wählt aus 3");
        // Years of breeding raise the standing. The night enters the distinctions.
        var bank=v.Diary.Bank??=new SeedBank();
        bank.Bred=60;bank.Crossed=50;bank.Named=8;bank.Stable=10;bank.Top=10;bank.Rare=8;bank.Mutations=3;
        Ok(v.Finish());
        int rank=v.Standing().Rank,pool=v.SelectionPool;
        Check(rank>=2&&pool==Genome.PoolAt(rank)&&pool>=4,$"Rang {v.Standing().Title} · Auslese aus {pool}");
        var chosen=v.SetSelection("pea",Trait.Yield);
        Check(chosen.Ok&&chosen.Message.Contains($"bleibt der beste von {pool} Nachkommen")&&(pool==5||chosen.Message.EndsWith("Ab dem Rang Musterhof von 5.")),"Meldung · "+chosen.Message);
        Cell at=new(0,0);
        Sow(v,at,"pea");Ripen(v,at,2);
        Work(v,v.Order("save_seed",at));
        v=Reload(v);
        var line=v.SeedLines("pea").Single();
        var expected=Genome.Selected(61,"pea",founder,founder,0,Trait.Yield,pool);
        Check(line.Genes==expected.Genes&&line.Mutant==expected.Mutant&&line.Selected==1+(int)Trait.Yield&&
            v.S.Journal.Any(x=>x.Contains($"Auslese Ertrag unter {pool} Nachkommen"))&&v.SelectionPool==pool,$"Saat aus {pool} Nachkommen wie berechnet");
        Console.WriteLine($"OK ZÜCHTUNG Ansehen · Auslese aus 3, 4 und 5 Nachkommen je Rang, Ertragsstufe im Mittel {three+1:0.00} · {four+1:0.00} · {five+1:0.00} von 5 über 400 Familien, nie schlechter · "+
            $"Rang {v.Standing().Title} nach Jahren der Zucht wählt aus {pool}, Saatgut wie berechnet, Meldung und Zuchtbuch · Speichern und Laden");
    }
    static void Discard(){
        // Discarding own seed (BP-038.17): only the free portions of an own line. The line keeps its counters and history,
        // a chosen lot that runs empty frees the choice, and the seed value leaves the books as a loss.
        var v=Valley.Create(263);decimal paid=400-v.F.Money;v.F.Money=400;
        int need=Planting.For(Valley.Content.Goods["pea"],0).Portions;
        var keep=Inject(v,"pea",Genes(3,3,3,3),need+2,2);var drop=Inject(v,"pea",Genes(1,1,1,1),4);
        Ok(v.Buy("pea",2));
        v=Reload(v);EnterpriseTests.Audit(v,paid);
        No(v.DiscardSeed(0),"Handelssaat","Handelssaat bleibt");
        No(v.CanDiscardSeed(v.TradeSeed("pea").Id),"Handelssaat","Eingetragene Hybride bleibt");
        No(v.DiscardSeed(999),"Handelssaat","Fremde Linie");
        var tally=v.BreedingRecord();
        int saved=v.Diary.OwnSeeds.GetValueOrDefault("pea"),total=v.F.Seeds["pea"];
        decimal stock=v.Books.Inputs["pea"],take=Euro.Round(stock*4/total),lost=v.Earnings(1).Losses;
        Check(v.CanDiscardSeed(drop.Id) is {Ok:true} ask&&ask.Message.Contains("4 Saatportionen")&&ask.Message.Contains("bleibt im Zuchtbuch"),"Rückfrage nennt die Folgen");
        Ok(v.DiscardSeed(drop.Id));
        Check(v.Line(drop.Id) is {Seeds:0,Grade:0,Saved:4}&&v.F.Seeds["pea"]==total-4&&v.TradeStock("pea")==2&&v.BreedingRecord()==tally&&
            v.Diary.OwnSeeds.GetValueOrDefault("pea")==saved&&v.BreedingLog(drop.Id).Any(n=>n.Kind==BreedingEvent.Discard&&n.Text=="4 Saatportionen verworfen"),
            "Verworfene Saat · Linie, Zähler und Zuchthistorie bleiben");
        Check(take>0&&v.Books.Inputs["pea"]==stock-take&&v.Earnings(1).Losses==lost+take,$"Saatwert als Verlust · {take} von {stock}");
        EnterpriseTests.Audit(v,paid);
        No(v.DiscardSeed(drop.Id),"keine Saat","Leerer Posten");
        Cell a=new(0,0);
        Work(v,v.Order("hoe",a));
        Ok(v.ChooseSeed("pea",keep.Id));Ok(v.Order("sow",a,"pea"));
        Check(v.CanDiscardSeed(keep.Id) is {Ok:true} part&&part.Message.Contains("2 Saatportionen")&&part.Message.Contains($"{Portions(need)} {(need==1?"bleibt":"bleiben")} für geplante Aussaaten"),"Nur freie Portionen · "+v.CanDiscardSeed(keep.Id).Message);
        Ok(v.DiscardSeed(keep.Id));
        Check(v.Line(keep.Id)!.Seeds==need&&v.FreeOf("pea",keep.Id)==0&&v.ChosenSeed("pea")==keep.Id&&v.ValidSeedOrders(),"Vorgemerkte Aussaat behält ihre Saat");
        No(v.DiscardSeed(keep.Id),"vorgemerkt","Alles vorgemerkt");
        v=Reload(v);EnterpriseTests.Audit(v,paid);
        Done(v);
        Check(v.StrainOf(Bed(v,a)).Id==keep.Id&&v.Line(keep.Id)!.Seeds==0&&v.ChosenSeed("pea")==0,"Aussaat nach dem Verwerfen");
        v=Reload(v);EnterpriseTests.Audit(v,paid);
        Check(v.Line(drop.Id) is {Seeds:0,Saved:4}&&v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Discard)==2,"Nach dem Laden");
        Console.WriteLine($"OK ZÜCHTUNG Verwerfen · Handelssaat bleibt, 4 Portionen verworfen, {(need==1?"1 vorgemerkte Portion bleibt":$"{need} vorgemerkte Portionen bleiben")} für die Aussaat, "+
            $"Linie, Zähler und Zuchthistorie bleiben, {Euro.Show(take)} Saatwert als Verlust, Betriebsrechnung stimmt, Speichern und Laden");
    }
    static string Portions(int n)=>n==1?"1 Saatportion":$"{n} Saatportionen";
    static void TastePrice(){
        // Taste of an own line on the door round (part of BP-038.09, agreed with Economy): the share joins the household
        // premium in one factor and is rounded once per piece. A trade seed lot of the same kind and grade is the control.
        Check(Enumerable.Range(0,5).Select(Genome.TasteShift).SequenceEqual([-10,-5,0,5,10])&&
              Genome.Effect(Trait.Taste,4)=="Ausgezeichnet · +10 % auf der Dorfrunde"&&Genome.Effect(Trait.Taste,0)=="Fade · −10 % auf der Dorfrunde","Staffel des Geschmacks");
        var v=Valley.Create(263);
        var fine=Inject(v,"pea",Genes(2,4,2,2),0);var flat=Inject(v,"pea",Genes(2,0,2,2),0);var even=Inject(v,"pea",Genes(2,2,2,2),0);
        int Lot(int line,int n=1){
            int id=v.F.Next++;v.F.Bag["pea"][1]+=n;
            v.S.Lots.Add(new(id,"pea",1,n,v.F.Day,v.F.Day+Valley.ShelfLife("pea")-1){Line=line});
            return id;
        }
        const int person=2;
        Manifest Plan(int lot,int n=1)=>v.PlanFreight(new(0,Valley.Village,n,Lot:lot,Mask:1<<(person-2)));
        decimal Door(int lot,int n=1){
            var plan=Plan(lot,n);
            Check(plan.CanStart&&plan.Count==n&&plan.Lines.All(l=>l.Person==person&&l.Lot==lot),"Tourenplan · "+plan.Reason);
            return plan.Value;
        }
        int premium=v.DoorPremium(person,"pea");
        decimal Expected(int shift,int n=1)=>Enumerable.Range(0,n).Sum(i=>Euro.Round(v.Game.Price("pea",1,i)*(100+premium+shift)/100m));
        int top=Lot(fine.Id),low=Lot(flat.Id),mid=Lot(even.Id),trade=Lot(0);
        Check(v.TastePercent(v.FindLot(top)!)==10&&v.TastePercent(v.FindLot(low)!)==-10&&v.TastePercent(v.FindLot(mid)!)==0&&v.TastePercent(v.FindLot(trade)!)==0,"Anteil je Charge");
        decimal best=Door(top),worst=Door(low),plain=Door(trade);
        Check(best==Expected(10)&&worst==Expected(-10)&&plain==Expected(0)&&Door(mid)==plain&&worst<plain&&plain<best,
            $"Dorfrunde nach Geschmack · {Euro.Show(worst)} · {Euro.Show(plain)} · {Euro.Show(best)}");
        int n=Math.Min(3,v.Demand(person));
        Check(n>=2,"Bedarf des Haushalts");
        int pack=Lot(fine.Id,n);
        Check(Door(pack,n)==Expected(10,n)&&Door(pack,n)!=Euro.Round(Expected(0,n)*1.1m),"Jedes Stück einmal gerundet");
        v=Reload(v);
        Check(Door(top)==best&&Door(trade)==plain&&Door(low)==worst,"Gleicher Preis nach dem Laden");
        decimal cash=v.F.Money;
        Ok(v.Send(Plan(top)));
        v=Reload(v);
        Done(v);
        Check(v.Trip==null&&v.F.Money==cash+best&&v.FindLot(top)==null&&v.FindLot(trade)!.N==1,"Verkauf zum geplanten Preis");
        Console.WriteLine($"OK ZÜCHTUNG Geschmack · Dorfrunde je Stück {Euro.Show(worst)} · {Euro.Show(plain)} · {Euro.Show(best)} für Geschmack 1 · 3 · 5, "+
            $"Handelssaat und Linie mit Geschmack 3 gleich · {n} Stück einzeln gerundet · Verkauf zum geplanten Preis, Speichern und Laden");
    }
    static void Drought(){
        // Hardiness shifts the stress nights a dry spell charges to a stand. The count of the chain stays the same for every line.
        var v=Valley.Create(61);v.F.Money=900;
        var plain=Inject(v,"pea",Genes(2,2,2,2),1);
        var firm=Inject(v,"pea",Genes(2,2,2,3),1);
        var tough=Inject(v,"pea",Genes(2,2,2,4),1);
        var tender=Inject(v,"pea",Genes(2,2,2,0),1);
        var rich=Inject(v,"pea",Genes(4,2,2,4),1);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3);
        Cell[] all=[c0,c1,c2,c3,c4,c5];
        Sow(v,c0,"pea");Sow(v,c1,"pea",plain.Id);Sow(v,c2,"pea",firm.Id);Sow(v,c3,"pea",tough.Id);Sow(v,c4,"pea",tender.Id);Sow(v,c5,"pea",rich.Id);
        for(int night=0;all.Any(c=>!Bed(v,c).Ready);night++){Check(night<12,"Reife bleibt aus");Night(v);}
        v=Reload(v);
        int Units(Cell c)=>v.Game.HarvestUnits(Bed(v,c));
        int Grade(Cell c)=>v.Game.Grade(Bed(v,c));
        int[] units=all.Select(Units).ToArray(),grades=all.Select(Grade).ToArray();
        Check(units.SequenceEqual(new[]{2,2,2,2,2,3})&&grades.All(g=>g>=1),"Ausgangsernte · "+string.Join(",",units)+" · Güte "+string.Join(",",grades));
        Check(v.StressNote(Bed(v,c0),4)==""&&v.StressNote(Bed(v,c1),4)==""&&v.StressNote(Bed(v,c2),4)=="zählt bei dieser Linie wie 3"&&
              v.StressNote(Bed(v,c3),2)=="zählt bei dieser Linie nicht"&&v.StressNote(Bed(v,c4),1)=="zählt bei dieser Linie wie 2"&&
              v.DryStressNote(Bed(v,c3))=="","Hinweis zur Zählung");
        // First stress night that costs the grade and the first that costs a unit, per line and rule.
        int First(Cell c,bool unit){
            var record=v.History(Bed(v,c))!;
            for(int n=1;n<=9;n++){
                record.Thirst=n;
                var toll=v.DryToll(Bed(v,c));
                if(unit?toll.Missing>0:toll.Grade<0){record.Thirst=0;return n;}
            }
            record.Thirst=0;return 0;
        }
        string Table(bool unit)=>string.Join("/",new[]{c4,c0,c2,c3}.Select(c=>First(c,unit)));
        var rows=new List<string>();
        foreach(var (rule,grade,unit) in new[]{(1,"2/3/4/5","4/5/6/7"),(2,"1/2/3/4","2/3/4/5"),(3,"1/1/2/3","1/2/3/4")}){
            Ok(v.SetDryRule(rule));
            Check(Table(false)==grade&&Table(true)==unit&&First(c1,false)==First(c0,false)&&First(c1,true)==First(c0,true),
                $"Schwellen Regel {rule} · Güte {Table(false)} · Stück {Table(true)}");
            rows.Add($"{grade} und {unit}");
        }
        Check(all.All(c=>v.StressNights(Bed(v,c),0)==0)&&v.StressNights(Bed(v,c4),1)==2&&v.StressNights(Bed(v,c3),2)==0&&v.StressNights(Bed(v,c0),2)==2,"Keine Stressnacht, keine Folge");
        // Four stress nights under the light rule: the same count on every bed, different consequences.
        Ok(v.SetDryRule(1));
        foreach(var c in all)v.History(Bed(v,c))!.Thirst=4;
        v=Reload(v);
        string after=string.Join(",",all.Select(Units)),fall=string.Join(",",all.Select((c,i)=>grades[i]-Grade(c)));
        Check(after=="2,2,2,2,1,3"&&fall=="1,1,1,0,1,0"&&v.DryLoss(Bed(v,c4))==1&&all.Where(c=>c!=c4).All(c=>v.DryLoss(Bed(v,c))==0),
            $"Vier Stressnächte · Stück {after} · Güteverlust {fall}");
        Check(v.DryStressNote(Bed(v,c0))=="Trockenstress 4 Tage"&&v.DryStressNote(Bed(v,c3))=="Trockenstress 4 Tage, zählt bei dieser Linie wie 2"&&
              v.DryStressNote(Bed(v,c4))=="Trockenstress 4 Tage, zählt bei dieser Linie wie 5","Hinweis am Beet");
        var links=v.DroughtChain().Links.ToDictionary(l=>l.Key);
        var calm=Valley.Create(61);Ok(calm.SetDryRule(2));
        Check(v.LinesDiffer&&links["grade"].Cause.Contains("Robuste eigene Linien")&&links["yield"].Cause.Contains("Widerstandskraft")&&
              !calm.LinesDiffer&&calm.DroughtChain().Links.All(l=>!l.Cause.Contains("eigene")),"Glieder nennen die Linien nur auf einem Hof mit eigener Zucht");
        Check(links["stress"].Figure=="6 Beete"&&links["grade"].Figure=="4 Beete"&&links["yield"].Figure=="−1 Stück"&&
              all.All(c=>v.History(Bed(v,c))!.Thirst==4),$"Kette zählt alle Beete · {links["stress"].Figure} · {links["grade"].Figure} · {links["yield"].Figure}");
        int lost=v.S.Dry!.Lost,soft=Grade(c4),hard=Grade(c3);
        Work(v,v.Order("harvest",c4));
        v=Reload(v);
        Work(v,v.Order("harvest",c3));
        var weak=v.S.Lots.Single(l=>l.Line==tender.Id);var strong=v.S.Lots.Single(l=>l.Line==tough.Id);
        Check(weak.N==1&&weak.Q==soft&&strong.N==2&&strong.Q==hard&&hard==soft+1&&v.S.Dry!.Lost==lost+1,"Ernte beider Linien nach Laden");
        // Seven nights reach the hardiest line as well, and its yield trait still adds its unit.
        foreach(var c in new[]{c0,c5})v.History(Bed(v,c))!.Thirst=7;
        v=Reload(v);
        Check(Units(c0)==1&&Units(c5)==2&&v.DryLoss(Bed(v,c5))==1&&v.DryLoss(Bed(v,c0))==1,"Sieben Stressnächte");
        Ok(v.SetDryRule(0));
        Check(new[]{c0,c1,c2,c5}.All(c=>v.DryToll(Bed(v,c))==(0,0))&&Units(c0)==2&&Units(c5)==3,"Ohne Regel keine Folge");
        v=Reload(v);
        Console.WriteLine($"OK ZÜCHTUNG Trockenheit · empfindliche Linie, Handelssaat, robuste und sehr robuste Linie · Güteverlust und erstes Stück ab Stresstag {rows[0]} bei Leicht, {rows[1]} bei Mittel, {rows[2]} bei Stark · vier Stressnächte: Stück {after}, Kette zählt alle sechs Beete, Ernte nach Laden");
    }

    // The bed comparison of the farm book asks its fourth question: two seed lots under the same care.
    static void Varieties(){
        var v=Valley.Create(61);v.F.Money=900;
        var rich=Inject(v,"pea",Genes(4,2,4,2),4);
        var slow=Inject(v,"pea",Genes(2,2,0,2),4);
        Cell c0=new(0,0),c1=new(3,0),c2=new(6,0),c3=new(9,0),c4=new(0,3),c5=new(3,3),c6=new(6,3),c7=new(9,3);
        Sow(v,c0,"pea");Sow(v,c1,"pea",rich.Id);Sow(v,c2,"pea");Sow(v,c3,"pea",slow.Id);
        Sow(v,c6,"pea",rich.Id);Sow(v,c7,"pea",slow.Id);Sow(v,c4,"radish");Sow(v,c5,"radish");
        int Id(Cell c)=>Bed(v,c).Id;
        FieldTrial Run(int number)=>v.Diary.Trials!.Runs.Single(t=>t.Number==number);
        void Ship(){if(v.Stock>=6){var lot=v.S.Lots[0];Work(v,v.Ship(v.Offer(v.Market.Id,lot.K,lot.Q,lot.N)!));}}
        byte[] start=ValleyStore.Encode(v);
        Check(v.StudyBlock(Id(c0),Id(c2),TrialQuestion.Variety).StartsWith("Beide Beete tragen Handelssaat.")&&
              v.StudyBlock(Id(c1),Id(c6),TrialQuestion.Variety).StartsWith($"Beide Beete tragen Linie {rich.Id}.")&&
              v.StudyBlock(Id(c4),Id(c5),TrialQuestion.Variety).StartsWith("Von Radieschen gibt es nur Handelssaat.")&&
              v.StudyBlock(Id(c0),Id(c1),TrialQuestion.Variety)==""&&v.StudyBlock(Id(c0),Id(c2))==""&&v.StudyBlock(Id(c1),Id(c6),TrialQuestion.Spacing)=="","Sperrgründe");
        No(v.BeginTrial(Id(c0),Id(c2),TrialQuestion.Variety),"zwei verschiedene Saatposten","Gleiche Saat");
        No(v.BeginTrial(Id(c4),Id(c5),TrialQuestion.Variety),"nur Handelssaat","Kultur ohne eigene Linien");
        Check(start.SequenceEqual(ValleyStore.Encode(v)),"Abgelehnter Versuch ändert nichts");
        Ok(v.BeginTrial(Id(c0),Id(c1),TrialQuestion.Variety));
        Ok(v.BeginTrial(Id(c2),Id(c3),TrialQuestion.Irrigation));
        Ok(v.BeginTrial(Id(c6),Id(c7),TrialQuestion.Variety));
        Ok(v.BeginTrial(Id(c4),Id(c5),TrialQuestion.Spacing));
        var first=Run(1);var water=Run(2);var duel=Run(3);var plain=Run(4);
        Check(first.A.Line==0&&first.B.Line==rich.Id&&first.A.Lead==0&&first.B.Lead==1&&first.B.Age==1&&first.SameStart&&!first.SameSeed&&
              water.B.Line==slow.Id&&water.B.Lead==0&&!water.SameStart&&duel.SameStart&&plain.SameStart&&plain.SameSeed&&plain.A.Line==0&&
              v.TrialSeed(first,first.A)=="Handelssaat"&&v.TrialSeed(first,first.B)==$"Linie {rich.Id}"&&v.TrialSeed(plain,plain.A)=="","Saat je Versuchsbeet");
        v=Reload(v);
        int before=rejected;
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Line=rich.Id,"Sortenversuch mit gleicher Saat");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Line=x.Diary.Bank!.Next,"Unbekannte Linie am Versuchsbeet");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Line=-1,"Negative Linie");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).B.Lead=2,"Vorsprung über einen Tag");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Lead=1,"Vorsprung ohne Linie");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==2).A.Ripe=1,"Reife vor der ersten Nacht");
        Check(first.A.Ripe==-1&&plain.B.Ripe==-1,"Reife noch offen");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==4).A.Line=rich.Id,"Linie an einer Kultur ohne Linien");
        Ok(v.EndTrial(4));
        int days=Valley.Content.Goods["pea"].Days,regrow=Valley.Content.Goods["pea"].Regrow;
        Cell[] peas=[c0,c1,c2,c3,c6,c7];
        for(int night=0;peas.Any(c=>!Bed(v,c).Ready);night++){Check(night<14,"Reife bleibt aus");Night(v);}
        v=Reload(v);
        first=Run(1);water=Run(2);duel=Run(3);
        // The slow line ripened in the night that just ended. Its entry follows with the next night or with the harvest.
        Check(first.A.Ripe==days&&first.B.Ripe==days-1&&water.A.Ripe==days&&water.B.Ripe==-1&&duel.A.Ripe==days-1&&duel.B.Ripe==-1&&first.A.Nights==days+1,
            $"Nächte bis zur Reife · {first.A.Ripe}/{first.B.Ripe}/{water.B.Ripe} · Tage {days} · Nächte {first.A.Nights} · Duell {duel.A.Ripe}/{duel.B.Ripe}");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Ripe=days+2,"Reife nach der letzten Nacht");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==1).A.Ripe=-2,"Reife unter dem Startwert");
        Work(v,v.Order("harvest",c1));
        Check(v.BreedingRecord().Trials==0&&v.BreedingLog().All(n=>n.Kind!=BreedingEvent.Trial),"Halbes Ergebnis ohne Notiz");
        v=Reload(v);
        decimal cash=v.F.Money;
        Work(v,v.Order("harvest",c0));
        first=Run(1);
        var won=v.BreedingLog(rich.Id).Single(n=>n.Kind==BreedingEvent.Trial);
        Check(first.Completed&&first.A.Harvest!.Units==2&&first.B.Harvest!.Units==3&&first.A.Harvest.Grade==first.B.Harvest.Grade&&v.F.Money==cash&&
              won.Text=="Versuch gegen Handelssaat: +1 Stück, 1 Nacht früher reif"&&won.Day==v.F.Day&&v.BreedingRecord().Trials==1,"Ergebnis im Zuchtbuch · "+won.Text);
        Ship();
        // Another question between two different seed lots is flagged, counted nowhere and leaves the book alone.
        Work(v,v.Order("harvest",c2));Ship();Work(v,v.Order("harvest",c3));Ship();
        water=Run(2);
        Check(water.Completed&&!water.SameStart&&water.B.Ripe==days+1&&v.BreedingRecord().Trials==1&&v.BreedingLog(slow.Id).All(n=>n.Kind!=BreedingEvent.Trial),"Andere Frage ohne Zuchtnotiz");
        Rejected(v,x=>x.Diary.Trials!.Runs.Single(t=>t.Number==2).B.Ripe=-1,"Ernte ohne Reife");
        // Two own lines against each other: each book gets its own side of the result.
        Work(v,v.Order("harvest",c6));Ship();
        v=Reload(v);
        Work(v,v.Order("harvest",c7));Ship();
        string mine=v.BreedingLog(rich.Id).Last(n=>n.Kind==BreedingEvent.Trial).Text,theirs=v.BreedingLog(slow.Id).Single(n=>n.Kind==BreedingEvent.Trial).Text;
        Check(mine==$"Versuch gegen Linie {slow.Id}: +1 Stück, 2 Nächte früher reif"&&theirs==$"Versuch gegen Linie {rich.Id}: −1 Stück, 2 Nächte später reif"&&
              v.BreedingRecord().Trials==2&&v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Trial)==3,"Zwei Linien im Vergleich · "+mine+" · "+theirs);
        v=Reload(v);
        Rejected(v,x=>x.Diary.Bank!.Trials=1,"Mehr Versuchsnotizen als Versuche");
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Other=log[i].Line};},"Versuch gegen sich selbst");
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Count=3<<12|65};},"Güte außerhalb der Stufen");
        Rejected(v,x=>{var log=x.Diary.Bank!.Log;int i=log.FindIndex(e=>e.Kind==BreedingEvent.Trial);log[i]=log[i] with{Count=1<<28|65};},"Ergebnis außerhalb des Felds");
        // Second growth phase: seed instead of the fresh harvest ends the comparison without a result.
        Check(!Bed(v,c0).Ready&&!Bed(v,c3).Ready&&Bed(v,c1).Age==days-regrow+1,"Nachwuchs");
        Ok(v.BeginTrial(Id(c0),Id(c3),TrialQuestion.Variety));
        var seed=Run(5);
        Check(seed.A.Round==1&&seed.B.Round==1&&seed.B.Line==slow.Id&&seed.A.Age==seed.B.Age,$"Versuch in der zweiten Wachstumsphase · Runde {seed.A.Round}/{seed.B.Round} · Alter {seed.A.Age}/{seed.B.Age}");
        for(int night=0;!v.SeedReady(Bed(v,c3));night++){Check(night<14,"Samenreife bleibt aus");Night(v);}
        Work(v,v.Order("save_seed",c3));
        v=Reload(v);
        seed=Run(5);
        Check(!seed.Running&&!seed.Completed&&seed.A.Ripe==regrow&&seed.B.Ripe==regrow+1&&v.BreedingRecord().Trials==2&&
              v.BreedingLog().Count(n=>n.Kind==BreedingEvent.Trial)==3,"Saatgewinnung beendet den Versuch ohne Ergebnis");
        Console.WriteLine($"OK ZÜCHTUNG Sortenversuch · Beetvergleich mit der Frage Sorte, Sperrgründe bei gleicher Saat und bei Radieschen, Linie gegen Handelssaat „{won.Text}“, "+
            $"zwei Linien gegeneinander, andere Frage mit verschiedener Saat als abweichender Start, Saatgewinnung ohne Ergebnis, {rejected-before} beschädigte Stände abgewiesen, Speichern und Laden in jeder Phase");
    }

    static void Book(){
        var v=Valley.Create(61);v.F.Money=300;
        var mixed=Inject(v,"pea",Genome.Founder(61,"pea"),1);
        var steady=Inject(v,"pea",Genome.With(Genome.With(Genes(4,2,2,2),1,1),3,1),1);
        var pure=Inject(v,"bean",Genes(4,4,4,2,0,0),2);
        Check(Valley.Standing(mixed)=="Zuchtlinie"&&Valley.Standing(steady)=="Stabile Linie"&&Valley.Standing(pure)=="Samenfeste Linie"&&
            Valley.Standing(v.TradeSeed("pea")).Contains("Handel")&&steady.Stability==80&&pure.Rarity==3&&Valley.RarityName(pure.Rarity)=="Rarität","Rang und Seltenheit");
        No(v.NameLine(mixed.Id,"Zu früh"),"80 %","Name ohne Stabilität");
        No(v.CanName(v.TradeSeed("pea")),"Handelssaat","Handelssaat benennen");
        No(v.NameLine(999,"Niemand"),"Zuchtbuch","Unbekannte Linie");
        No(v.NameLine(pure.Id," \u0007 "),"zwei Zeichen","Leerer Name");
        string idea=v.SuggestName(pure);
        Ok(v.NameLine(pure.Id,"  „"+idea+"“  \n"));
        Check(pure.Name==idea&&pure.NamedOn==v.F.Day&&Valley.Standing(pure)=="Samenfeste Hofsorte"&&v.StrainTitle(pure)==$"Buschbohne „{idea}“"&&
            v.BreedingRecord().Named==1&&v.BreedingLog(pure.Id).Any(n=>n.Kind==BreedingEvent.Name),"Sortenname · "+idea);
        No(v.NameLine(steady.Id,idea.ToUpperInvariant()),"andere Sorte","Doppelter Name");
        Check(v.SuggestName(steady)!=idea&&v.SuggestName(steady).Length is >=5 and <=SeedBank.NameLength,"Namensvorschlag");
        Ok(v.NameLine(steady.Id,new string('x',60)));
        Check(steady.Name!.Length==SeedBank.NameLength&&Valley.Standing(steady)=="Hofsorte","Namenslänge");
        Ok(v.NameLine(pure.Id,"Talgold"));
        Check(v.BreedingRecord().Named==2&&v.TraitsOf(pure.Id) is {Named:true,Name:"„Talgold“",Rarity:3,Appeal:3},"Umbenennen zählt nicht doppelt");
        v=Reload(v);
        // Used-up lines leave a full book, living ones stay. A book full of stock blocks with a reason.
        Cell a=new(0,0);
        var mother=Sow(v,a,"pea",mixed.Id);
        Ripen(v,a,2);
        var bank=v.Diary.Bank!;
        int before=bank.Bred;
        while(bank.Lines.Count<SeedBank.Room-1)Inject(v,"pea",Genes(1,1,1,1),0);
        int crowd=bank.Lines.Count;
        v=Reload(v);
        Work(v,v.Order("save_seed",a));v=Reload(v);
        bank=v.Diary.Bank!;
        Check(crowd==SeedBank.Room-1&&bank.Lines.Count==SeedBank.Tidy+1&&bank.Bred==before+crowd-3+1&&
            v.Line(pure.Id)!=null&&v.Line(steady.Id)!=null&&v.Line(mixed.Id)!=null&&v.SeedLines("pea").First().Dam==mixed.Id,
            $"Aufräumen · {bank.Lines.Count} von {crowd} Linien");
        var full=Valley.Create(61);full.F.Money=300;
        var parent=Inject(full,"pea",Genome.Founder(61,"pea"),1);
        Sow(full,a,"pea",parent.Id);
        Ripen(full,a,2);
        while(full.Diary.Bank!.Lines.Count<SeedBank.Room-1)Inject(full,"pea",Genes(1,1,1,1),1);
        No(full.Order("save_seed",a),"Zuchtbuch ist voll","Volles Zuchtbuch");
        full=Reload(full);
        Work(full,full.Order("harvest",a));
        Check(full.Stock>0&&full.Diary.Bank!.Lines.Count==SeedBank.Room-1,"Ernte bleibt möglich");
        Console.WriteLine($"OK ZÜCHTUNG Zuchtbuch · Rang, Seltenheit, Sortenname ab {SeedBank.NameStability} % Stabilität, Vorschlag „{idea}“, Dublette, Länge, {crowd} → {bank.Lines.Count} Linien beim Aufräumen, volles Buch mit Sperrgrund");
    }

    // Four beds over several generations: select, self, cross, reload after every step.
    static void Generations(){
        var v=Valley.Create(263);v.F.Money=2000;
        Cell[] beds=[new(0,0),new(3,0),new(6,0),new(9,0)];
        foreach(var at in beds)Sow(v,at,"bean");
        int crosses=0,steps=0,start=v.TradeSeed("bean").Stability;
        for(int round=1;round<=6;round++){
            bool bloom=false;
            for(int night=0;night<14&&!beds.All(at=>v.SeedReady(Bed(v,at)));night++){
                // Cross the first bed with the first compatible neighbour on the day both flower.
                if(!bloom&&round>1&&v.PollenDonors(Bed(v,beds[0])).FirstOrDefault(x=>x.Check.Ok) is {Bed:not null} donor){
                    Work(v,v.Cross(beds[0],donor.Bed.Id));bloom=true;crosses++;
                    v=Reload(v);steps++;
                }
                Night(v);
            }
            Check(beds.All(at=>v.SeedReady(Bed(v,at))),"Samenreife in Runde "+round);
            foreach(var at in beds){Work(v,v.Order("save_seed",at));v=Reload(v);steps++;}
            var bank=v.Diary.Bank!;
            Check(bank.Lines.Where(l=>l.Crop=="bean").Sum(l=>l.Seeds)==v.OwnSeed("bean")&&v.OwnSeed("bean")<=v.F.Seeds["bean"]&&
                v.TradeStock("bean")>=0&&bank.Top>=Math.Min(round,2),"Bilanz in Runde "+round);
            // Selection: the most stable lines with seed, best trait sum first.
            var chosen=v.SeedLines("bean").Where(l=>l.Seeds>0).OrderByDescending(l=>l.Stability)
                .ThenByDescending(l=>Enum.GetValues<Trait>().Sum(t=>l.Score(t))).ThenBy(l=>l.Id).ToList();
            int next=0;
            foreach(var at in beds){
                while(next<chosen.Count-1&&v.Line(chosen[next].Id)!.Seeds==0)next++;
                var line=v.Line(chosen[next].Id)!;
                if(line.Seeds==0){Sow(v,at,"bean");continue;}
                Sow(v,at,"bean",line.Id);
                if(next<chosen.Count-1)next++;
                v=Reload(v);steps++;
            }
        }
        var book=v.BreedingRecord();
        var top=v.SeedLines("bean").OrderByDescending(l=>l.Stability).ThenByDescending(l=>l.Generation).First();
        Check(book.TopGeneration>=4&&book.Lines>=8&&crosses>=1&&book.Crosses==crosses&&top.Stability>start+30&&
            v.Pedigree(top.Id).Count>=3&&v.BreedingLog().Count<=SeedBank.History,
            $"Mehrere Generationen · {book} · {top.Stability} % · {crosses} Kreuzungen");
        Console.WriteLine($"OK ZÜCHTUNG Generationen · 6 Runden auf 4 Beeten, {book.Lines} Linien, {book.Crosses} Kreuzungen, Generation {book.TopGeneration}, Stabilität {start} → {top.Stability} %, {steps} Zwischenstände gespeichert und geladen");
    }

    public static void Run(){
        Heredity();
        SeedLots();
        var family=Crossing(263);
        Check(family.SequenceEqual(Crossing(263)),"Gleiche Welt, gleiche Kreuzung");
        Console.WriteLine($"OK ZÜCHTUNG Kreuzung · Blühtag, Artgrenze, gleiche Linie, Handelssaat als Elter, verblühter Auftrag, verworfene Kreuzung, F1 und F2 mit Stammbaum, {family[2]} Linien, in gleicher Welt wiederholbar");
        Effects();
        Care();
        Drought();
        Rot();
        Blight();
        Gale();
        Selection();
        Standing();
        TastePrice();
        Discard();
        Varieties();
        Book();
        Generations();
    }
}
