using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    // From the choice of a seed lot over sowing, flowering, crossing and seed
    // saving to sowing a named variety again after loading. The steps use the
    // controls of the seed menu, the bed panel and the seed bank.
    IEnumerable<int> BreedingChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        phase="Saatgutbank";
        void Work(Result r){Must(r.Ok,r.Message);Drain();}
        void GrowDay(){
            foreach(var t in V.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready)){
                var c=V.By(t.Id)!.At;
                if(t.Weed)Work(V.Order("weed",c));
                if(V.S.Water.Can+V.S.Water.Well>0&&V.S.Water.Need(t)>0)Work(V.Order("water",c));
            }
            var night=V.Finish();Must(night.Ok,night.Message);
        }
        string pea=Valley.Content.Goods["pea"].Name;
        int days=Valley.Content.Goods["pea"].Days;
        Cell[] cells=[new(-2,0),new(0,0),new(2,0)];
        Tile Bed(int n)=>V.F.Find(V.At(cells[n])!.Id)!;
        int Nights(Strain s)=>days-1-Genome.Head(s.Score(Trait.Pace),false);
        // Steps of the course "Eine eigene Sorte züchten" that real progress has met so far.
        int Lessons(){while(V.CheckLesson()){}return V.HelpState.Steps.GetValueOrDefault("breed");}
        IEnumerable<int> SeedMenu(){
            Open("");yield return 0;
            Hit("Saatgut");yield return 0;
            for(int i=0;i<4&&!Ui.HasAction(pea);i++){Hit("Saat weiter");yield return 0;}
            Hit(pea);yield return 0;
            World.Focus(new(0,0,1),20);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);
            yield return 0;yield return 0;
        }
        IEnumerable<int> Sow(int bed,int line){
            foreach(var f in SeedMenu())yield return f;
            Hit("Saatgutbank");yield return 0;
            Hit("Saatposten "+line);yield return 0;
            if(V.ChosenSeed("pea")!=line){Hit("Saat wählen");yield return 0;}
            Must(V.ChosenSeed("pea")==line&&Ui.SeedBankView.Line==line,"Saatposten gewählt");
            Hit("Zur Aussaat");yield return 0;
            Must(Panel=="seeds"&&Tool=="sow"&&Crop=="pea"&&Ui.HasAction("Saatgutbank"),"Von der Saatgutbank ins Saatmenü");
            Plot(cells[bed].X,cells[bed].Z);Drain();yield return 0;
            Must(Bed(bed).Crop=="pea"&&(V.History(Bed(bed))?.Line??0)==line,"Aussaat aus dem gewählten Posten");
        }

        LoadWorld(Valley.Create(263));V.F.Money=500;V.StudyCourse("breed");yield return 0;
        foreach(var c in cells)Work(V.Order("hoe",c));
        for(int i=0;i<3;i++)Work(V.Buy("pea"));
        foreach(var f in SeedMenu())yield return f;
        var before=ValleyStore.Encode(V);
        Hit("Saatgutbank");yield return 0;
        Must(Frozen&&Panel=="seedbank"&&Ui.SeedBankView is {Crop:"pea",Line:0,Tab:0},"Saatgutbank pausiert und zeigt Handelssaat");
        Must(Ui.HasAction("Saatposten 0")&&!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Handelssaat"),"Handelssaat ohne Sortennamen");
        int regions=Ui.AuditPremium();
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();
        Hit("Zucht Zuchthistorie");yield return 0;regions+=Ui.AuditPremium();
        Hit("Zucht Kreuzen");yield return 0;regions+=Ui.AuditPremium();
        Must(!Ui.HasAction("Kreuzen")&&Ui.BlockReason("Kreuzen").Contains(pea),"Kreuzen ohne Beet gesperrt");
        KeyPress(Key.F1);yield return 0;
        Must(Ui.Explaining&&Ui.GuideTopic=="breeding","Hilfe zur Saatgutbank");
        KeyPress(Key.Escape);yield return 0;
        Must(Panel=="seedbank"&&before.SequenceEqual(ValleyStore.Encode(V)),"Nachschlagen ändert den Hof nicht");
        foreach(var f in Sow(0,0))yield return f;
        foreach(var f in Sow(1,0))yield return f;
        Must(V.StrainOf(Bed(0)).Trade&&V.TradeStock("pea")==1&&V.BreedingRecord().Lines==0,"Handelssaat auf zwei Beeten");
        Must(Lessons()==0&&V.Lesson?.Topic=="seed","Lernweg wartet auf die erste eigene Saat");

        phase="Eigene Saat";
        for(int i=0;i<days+6&&!Bed(0).Ready;i++)GrowDay();
        Must(Bed(0).Ready&&Bed(1).Ready,"Erntereife");
        Inspect(Bed(0).Id,false);yield return 0;
        Must(Ui.HasAction("Zuchtbuch")&&!Ui.HasAction("Saat gewinnen"),"Sorte am Beet sichtbar, Saat noch nicht samenreif");
        for(int i=0;i<3&&Bed(0).Ripening<2;i++)GrowDay();
        for(int n=0;n<2;n++){
            Inspect(Bed(n).Id,false);yield return 0;
            Hit("Saat gewinnen");Drain();yield return 0;
        }
        var lines=V.SeedLines("pea").OrderBy(l=>l.Id).ToArray();
        Must(lines.Length==2&&lines.All(l=>l is {Generation:1,Filial:2,Seeds:>0,Crossbred:false})&&Bed(0).Crop==""&&V.Stock==0,"Zwei Linien aus Selbstung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        lines=V.SeedLines("pea").OrderBy(l=>l.Id).ToArray();
        Must(lines.Length==2&&V.OwnSeed("pea")==lines.Sum(l=>l.Seeds)&&V.Possibilities().Single(o=>o.Key=="breeding").Ready,"Saatgutbank nach dem Laden");
        Must(Lessons()==1,"Lernweg erkennt die eigene Saat nach dem Laden");

        phase="Wiederanbau";
        // The slower line is sown first, so that both flower on the same day.
        var mother=lines.OrderByDescending(Nights).ThenBy(l=>l.Id).First();
        var father=lines.Single(l=>l!=mother);
        int stock=mother.Seeds;
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        Must(Ui.SeedBankView.Line==0,"Ohne Wahl kommt Handelssaat zuerst");
        Hit("Saatposten "+mother.Id);yield return 0;
        Must(mother.Stability>=SeedBank.NameStability||!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Stabilität"),"Junge Linie noch ohne Namen");
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();
        Must(Ui.HasAction("Ahn "+mother.Dam),"Stammbaum nennt die Handelssaat als Mutter");
        Hit("Zucht Zuchthistorie");yield return 0;regions+=Ui.AuditPremium();
        Choose("seedbank.scope",1);yield return 0;
        Must(Ui.HasAction("Zuchtnotiz "+father.Id),"Zuchthistorie des ganzen Hofs");
        Hit("Zucht Merkmale");yield return 0;regions+=Ui.AuditPremium();
        foreach(var f in Sow(0,mother.Id))yield return f;
        Must(mother.Seeds==stock-1&&mother.Sown==1,"Saatposten um eine Portion kleiner");
        Must(Lessons()==3,"Lernweg erkennt Postenwahl und Aussaat der eigenen Linie");
        for(int i=Nights(mother)-Nights(father);i>0;i--)GrowDay();
        foreach(var f in Sow(1,father.Id))yield return f;
        GD.Print("OK ZUCHTBANK 3D · Saatgutbank aus dem Saatmenü, Sperrgründe an Handelssaat und junger Linie, Postenwahl, Aussaat, zwei Linien aus eigener Saat, ",
            "Speichern und Laden, Wiederanbau aus dem gewählten Saatposten, Stammbaum und Zuchthistorie · ",regions," Bedienflächen ohne Überlagerung");
        regions=0;

        phase="Kreuzung";
        for(int i=0;i<days+4&&!V.InBloom(Bed(0));i++)GrowDay();
        Must(V.InBloom(Bed(0))&&V.InBloom(Bed(1)),"Beide Linien blühen am selben Tag");
        Inspect(Bed(0).Id,false);yield return 0;
        Hit("Kreuzung planen");yield return 0;
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:3}&&Ui.SeedBankView.Mother==Bed(0).Id&&
            !Ui.HasAction("Kreuzen")&&Ui.BlockReason("Kreuzen").Contains("Pollenspender"),"Kreuzung wartet auf den Pollenspender");
        Hit("Pollenbeet "+Bed(1).Id);yield return 0;regions+=Ui.AuditPremium();
        Hit("Kreuzen");Drain();yield return 0;
        Must(Panel==""&&V.PollenOf(Bed(0))==father,"Blüten bestäubt");
        Must(Lessons()==4,"Lernweg erkennt die Kreuzung");
        Inspect(Bed(0).Id,false);yield return 0;
        Must(!Ui.HasAction("Kreuzung planen"),"Bestäubtes Beet nicht erneut kreuzen");
        for(int i=0;i<5&&!(Bed(0).Ready&&Bed(0).Ripening==2);i++)GrowDay();
        Inspect(Bed(0).Id,false);yield return 0;
        Hit("Saat gewinnen");Drain();yield return 0;
        var cross=V.SeedLines("pea").First();
        Must(cross is {Crossbred:true,Filial:1,Generation:2}&&cross.Dam==mother.Id&&cross.Sire==father.Id,"Kreuzungslinie mit Mutter und Vater");
        Work(V.Order("harvest",V.By(Bed(1).Id)!.At));
        Must(V.S.Lots.FirstOrDefault(l=>l.K=="pea"&&l.Line==father.Id) is {} crop&&V.TraitsOf(crop)?.Line==father.Id,"Erntecharge trägt die Linie");
        GD.Print("OK KREUZUNG 3D · gemeinsamer Blühtag zweier Linien, Kreuzung vom Beet aus geplant, Sperrgrund ohne Pollenspender, Elternvergleich, Blüten bestäubt, ",
            "Kreuzungssaat mit Mutter ",V.StrainName(mother)," und Vater ",V.StrainName(father),", Erntecharge trägt die Linie · ",regions," Bedienflächen ohne Überlagerung");
        regions=0;

        phase="Hofsorte";
        // Several more generations would only repeat the same steps. A stable line is prepared for the name.
        var bank=V.Diary.Bank!;
        int genes=0;
        int[] alleles=[2,2,2,1,2,0,2,1,0,2];
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,alleles[i]);
        var stable=new Strain{Id=bank.Next++,Crop="pea",Genes=genes,Dam=cross.Id,Generation=cross.Generation+1,Filial=2,
            Born=V.F.Day,Last=V.F.Day,Bed=Bed(0).Id,Seeds=2,Grade=2,Saved=2};
        bank.Lines.Add(stable);bank.Bred++;bank.Rare++;bank.Top=Math.Max(bank.Top,stable.Generation);V.F.Seeds["pea"]+=2;
        Must(stable.Stability==SeedBank.NameStability&&stable.Rarity==2,"Vorbereitete stabile Linie");
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        Hit("Saatposten "+stable.Id);yield return 0;
        Must(!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Namen"),"Ohne Namen gesperrt");
        Hit("Namensvorschlag");yield return 0;
        Hit("Sorte benennen");yield return 0;
        Must(stable.Name=="Reiche Schneeblüte"&&V.BreedingRecord().Named==1,"Vorgeschlagener Sortenname");
        var field=Ui.Widget<LineEdit>("seedbank.name");
        field.Text="Hofglück";field.EmitSignal(LineEdit.SignalName.TextChanged,"Hofglück");yield return 0;
        Hit("Sorte benennen");yield return 0;regions+=Ui.AuditPremium();
        Must(stable.Name=="Hofglück"&&V.BreedingRecord().Named==1,"Umbenennen zählt nicht doppelt");
        Must(Lessons()==5&&V.Lesson==null,"Lernweg mit dem Sortennamen abgeschlossen");
        Hit("Saat wählen");yield return 0;
        Must(V.ChosenSeed("pea")==stable.Id,"Hofsorte für die Aussaat gewählt");
        int crossId=cross.Id,motherId=mother.Id,fatherId=father.Id;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        var named=V.SeedLines("pea").Single(l=>l.Name=="Hofglück");
        Must(V.ChosenSeed("pea")==named.Id&&V.Line(crossId) is {Crossbred:true}&&V.BreedingRecord() is {Lines:4,Crosses:1,Named:1},"Zuchtbuch nach dem Laden");
        foreach(var f in Sow(2,named.Id))yield return f;
        Must(named.Seeds==1&&V.StrainName(V.StrainOf(Bed(2)))=="„Hofglück“","Hofsorte nach dem Laden erneut angebaut");
        Inspect(Bed(2).Id,false);yield return 0;
        Hit("Zuchtbuch");yield return 0;
        Must(Panel=="seedbank"&&Ui.SeedBankView.Line==named.Id,"Vom Beet ins Zuchtbuch");
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();
        Hit("Ahn "+crossId);yield return 0;
        Must(Ui.SeedBankView.Line==crossId&&Ui.HasAction("Ahn "+motherId)&&Ui.HasAction("Ahn "+fatherId),"Stammbaum bis zu Mutter und Vater der Kreuzung");

        phase="Merkmalswirkung";
        // The named variety carries the top level of yield. Its bed gives one piece more than the spacing forecast.
        Open("");yield return 0;
        for(int i=0;i<days+6&&!Bed(2).Ready;i++)GrowDay();
        int plain=Planting.For(Bed(2)).Yield,units=V.Game.HarvestUnits(Bed(2)),held=V.Stock;
        Must(Bed(2).Ready&&named.Score(Trait.Yield)==4&&V.LineYield(Bed(2))==1&&units==plain+1,"Ertragreiche Hofsorte trägt mehr als die Abstandsprognose");
        Hit("Ernten");yield return 0;
        Plot(cells[2].X,cells[2].Z);Drain();yield return 0;
        Must(V.Stock==held+units&&V.S.Lots.Any(l=>l.K=="pea"&&l.Line==named.Id)&&named.Picked==units,"Ernte der Hofsorte mit Mehrertrag im Lager");
        GD.Print("OK HOFSORTE 3D · Namensvorschlag, Umbenennen ohne Doppelzählung, Postenwahl, Speichern und Laden, Hofsorte erneut im Beet, vom Beet ins Zuchtbuch, ",
            "Stammbaum bis zu den Eltern der Kreuzung, Ernte ",units," statt ",plain," Stück durch die Erbanlage Ertrag, Lernweg in fünf Schritten erfüllt · ",regions," Bedienflächen ohne Überlagerung");
        regions=0;

        phase="Trockensorte";
        // Two beds carry the same four stress days of a dry spell: trade seed and a very hardy line.
        // The check sets the stress days itself. Counting them in real weather belongs to the drought chain.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;
        foreach(var c in cells.Take(2))Work(V.Order("hoe",c));
        Work(V.Buy("pea"));
        var book=V.Diary.Bank??=new();
        int hardy=0;
        int[] robust=[1,1,1,1,1,1,2,2,1,1];
        for(int i=0;i<Genome.Loci;i++)hardy=Genome.With(hardy,i,robust[i]);
        var tough=new Strain{Id=book.Next+1,Crop="pea",Genes=hardy,Dam=book.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=1,Grade=1,Saved=1};
        book.Next+=2;book.Lines.Add(tough);book.Bred++;book.Top=Math.Max(book.Top,1);V.F.Seeds["pea"]+=1;
        int toughId=tough.Id;
        Must(tough.Score(Trait.Hardiness)==4&&tough.Score(Trait.Yield)==2&&tough.Score(Trait.Pace)==2,"Vorbereitete sehr robuste Linie");
        foreach(var f in Sow(0,0))yield return f;
        foreach(var f in Sow(1,toughId))yield return f;
        Open("");yield return 0;
        for(int i=0;i<days+6&&!(Bed(0).Ready&&Bed(1).Ready);i++)GrowDay();
        int fair=V.Game.Grade(Bed(0)),sturdy=V.Game.Grade(Bed(1)),pieces=V.Game.HarvestUnits(Bed(0));
        Must(Bed(0).Ready&&Bed(1).Ready&&fair==sturdy&&fair>=1&&pieces==V.Game.HarvestUnits(Bed(1))&&V.S.Dry is {Rule:1},"Gleiche Ausgangslage unter der Regel Leicht");
        foreach(int n in new[]{0,1})V.History(Bed(n))!.Thirst=4;
        Must(V.DryToll(Bed(0))==(0,-1)&&V.DryToll(Bed(1))==(0,0)&&V.Game.Grade(Bed(0))==fair-1&&V.Game.Grade(Bed(1))==sturdy,
            "Vier Stresstage: Handelssaat verliert die Güte, die robuste Linie nicht");
        var chain=V.DroughtChain().Links;
        Must(chain.Single(l=>l.Key=="grade").Cause.Contains("Robuste eigene Linien")&&chain.All(Ui.ChainFits),"Wirkungskette nennt die Linien ungekürzt");
        Inspect(Bed(1).Id,false);yield return 0;
        Hit("Zuchtbuch");yield return 0;
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:0} view&&view.Line==toughId&&Ui.HasAction("Beet der Linie "+Bed(1).Id),"Vom Beet zur Linie");
        Must(Ui.SeedBankNote==$"Beet {Bed(1).Id}: Trockenstress 4 Tage, zählt bei dieser Linie wie 2."&&Ui.SeedBankNoteFits,"Zählung der Linie in der Saatgutbank · "+Ui.SeedBankNote);
        Must(Ui.TraitEffectMisfits.Length==0&&Genome.Effect(Trait.Hardiness,4)=="Belastung −30 %, hält zwei Nächte länger stand",
            "Wirkung jeder Merkmalsstufe ungekürzt · "+string.Join(" · ",Ui.TraitEffectMisfits));
        regions+=Ui.AuditPremium();
        Hit("Saatposten 0");yield return 0;
        Must(Ui.SeedBankNote==$"Beet {Bed(0).Id}: Trockenstress 4 Tage."&&Ui.SeedBankNoteFits,"Handelssaat zählt jeden Tag · "+Ui.SeedBankNote);
        regions+=Ui.AuditPremium();
        // Rot nights of a wet spell follow the same rule. The check sets them itself, the wet chain counts them in real weather.
        V.History(Bed(1))!.Thirst=0;
        foreach(int n in new[]{0,1})V.History(Bed(n))!.Rot=2;
        Must(V.S.Wet is {Rule:1}&&V.WetToll(Bed(0))==(0,-1)&&V.WetToll(Bed(1))==(0,0),"Zwei Fäulnisnächte: Handelssaat verliert die Güte, die robuste Linie nicht");
        var wet=V.WetChain().Links;
        Must(wet.Single(l=>l.Key=="grade").Cause.Contains("Robuste eigene Linien")&&wet.All(Ui.ChainFits),"Dauerregenkette nennt die Linien ungekürzt");
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;
        Hit("Natur Pflanzenverlauf");yield return 0;
        Must(Ui.PlantFigures.EndsWith("Fäulnis 2 Nächte (zählt nicht)")&&Ui.PlantFiguresFit,"Pflanzenverlauf nennt die Zählung der Linie · "+Ui.PlantFigures);
        regions+=Ui.AuditPremium();
        Ui.OpenSeedBank(bed:Bed(1).Id);yield return 0;
        Must(Ui.SeedBankNote==$"Beet {Bed(1).Id}: Fäulnis 2 Nächte, zählt bei dieser Linie nicht."&&Ui.SeedBankNoteFits,"Fäulnis in der Saatgutbank · "+Ui.SeedBankNote);
        regions+=Ui.AuditPremium();
        // Both counts on one stand: the figures line keeps both and is never cut.
        V.History(Bed(1))!.Thirst=4;
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;
        Hit("Natur Pflanzenverlauf");yield return 0;
        string both=Ui.PlantFigures;
        Must(both.Contains("Trockenstress 4 Tage")&&both.Contains("Fäulnis 2 Nächte")&&Ui.PlantFiguresFit,"Pflanzenverlauf mit beiden Zählungen ungekürzt · "+both);
        // The wind layer of the same window: the windload of the line bed carries the firmness of its line.
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;
        Hit("Klima Wind");yield return 0;
        var lineWind=Ui.CropDay.GetValueOrDefault();
        Ui.OpenNature(V.By(Bed(0).Id)!);yield return 0;
        var tradeWind=Ui.CropDay.GetValueOrDefault();
        Must(Ui.CropDay!=null&&lineWind==V.WindLoadOn(Bed(1))&&tradeWind==V.WindLoadOn(Bed(0))&&
             Math.Abs(V.LineFirmness(Bed(1))-1.08f)<1e-6&&V.LineFirmness(Bed(0))==1,"Windlast der Linie im Standortfenster");
        regions+=Ui.AuditPremium();
        Hit("Klima Sonne");yield return 0;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.DryRule==1&&V.History(Bed(1))!.Thirst==4&&V.DryToll(Bed(1))==(0,0)&&V.DryToll(Bed(0))==(0,-1)&&
             V.History(Bed(1))!.Rot==2&&V.WetToll(Bed(1))==(0,0)&&V.WetToll(Bed(0))==(0,-1),"Stresstage, Fäulnisnächte und Folgen nach dem Laden");
        Open("");yield return 0;
        Hit("Ernten");yield return 0;
        Plot(cells[0].X,cells[0].Z);Drain();yield return 0;
        Plot(cells[1].X,cells[1].Z);Drain();yield return 0;
        var poor=V.S.Lots.Single(l=>l.K=="pea"&&l.Line==0);var good=V.S.Lots.Single(l=>l.K=="pea"&&l.Line==toughId);
        Must(poor.N==pieces&&good.N==pieces&&poor.Q==fair-1&&good.Q==sturdy,"Ernte beider Beete");
        GD.Print("OK TROCKENSORTE 3D · zwei Beete mit je vier Stresstagen und zwei Fäulnisnächten, Handelssaat verliert eine Güteklasse, die sehr robuste Linie hält sie, ",
            "Zählung der Linie in Saatgutbank, Pflanzenverlauf und beiden Wirkungsketten, Windlast der Linie im Standortfenster, Wirkung aller Merkmalsstufen ungekürzt, Speichern und Laden, Ernte in Güte ",Valley.Content.Quality[poor.Q]," neben Güte ",Valley.Content.Quality[good.Q]," · ",regions," Bedienflächen ohne Überlagerung");
        regions=0;

        phase="Sortenversuch";
        // Two beds with trade seed and one with a prepared line of top yield and pace. The bed comparison
        // of the farm book asks for the variety and writes its result into the breeding history of the line.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;
        foreach(var c in cells)Work(V.Order("hoe",c));
        for(int i=0;i<2;i++)Work(V.Buy("pea"));
        var shelf=V.Diary.Bank??=new();
        int swift=0;
        int[] best=[2,2,1,1,2,2,1,1,1,1];
        for(int i=0;i<Genome.Loci;i++)swift=Genome.With(swift,i,best[i]);
        var champion=new Strain{Id=shelf.Next+1,Crop="pea",Genes=swift,Dam=shelf.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=1,Grade=1,Saved=1};
        shelf.Next+=2;shelf.Lines.Add(champion);shelf.Bred++;shelf.Top=Math.Max(shelf.Top,1);V.F.Seeds["pea"]+=1;
        int championId=champion.Id;
        Must(champion.Score(Trait.Yield)==4&&champion.Score(Trait.Pace)==4&&champion.Score(Trait.Hardiness)==2,"Vorbereitete ertragreiche und schnelle Linie");
        foreach(var f in Sow(0,0))yield return f;
        foreach(var f in Sow(1,0))yield return f;
        foreach(var f in Sow(2,championId))yield return f;
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;
        Must(Ui.HasAction("Beobachtung starten")&&V.VarietyPair() is {} offer&&offer.A.Id==Bed(0).Id&&offer.B.Id==Bed(2).Id,"Beetvergleich offen, Paar mit verschiedener Saat erkannt");
        Choose("trial.topic",3);yield return 0;
        Must(Ui.HasAction("Beobachtung starten"),"Frage Sorte wählt die Linie neben Handelssaat vor");
        regions+=Ui.AuditPremium();
        Choose("trial.B",0);yield return 0;
        Must(!Ui.HasAction("Beobachtung starten")&&Ui.BlockReason("Beobachtung starten").Contains("zwei verschiedene Saatposten"),
            "Sperrgrund bei gleicher Saat · "+Ui.BlockReason("Beobachtung starten"));
        regions+=Ui.AuditPremium();
        Choose("trial.B",1);yield return 0;
        Must(Ui.HasAction("Beobachtung starten"),"Linie neben Handelssaat wählbar");
        var idle=ValleyStore.Encode(V);
        Hit("Beobachtung starten");yield return 0;
        var study=V.Diary.Trials!.Runs.Single();
        Must(study.Question==TrialQuestion.Variety&&study.A.Id==Bed(0).Id&&study.B.Id==Bed(2).Id&&study.A.Line==0&&study.B.Line==championId&&
            study.B.Lead==1&&study.SameStart&&V.F.Money==500-2*V.Game.PurchasePrice("pea",1)&&!idle.SequenceEqual(ValleyStore.Encode(V)),"Sortenversuch gestartet, ohne Buchung");
        Must(Ui.HasAction("Zuchtbuch")&&Ui.HasAction("Beide auf Karte")&&!Ui.HasAction("Wasserbuch"),"Laufender Versuch führt ins Zuchtbuch");
        regions+=Ui.AuditPremium();
        Open("");yield return 0;
        for(int i=0;i<days+6&&!(Bed(0).Ready&&Bed(2).Ready);i++)GrowDay();
        Must(Bed(0).Ready&&Bed(2).Ready,"Beide Versuchsbeete erntereif");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Open("");yield return 0;
        Hit("Ernten");yield return 0;
        Plot(cells[2].X,cells[2].Z);Drain();yield return 0;
        Plot(cells[0].X,cells[0].Z);Drain();yield return 0;
        study=V.Diary.Trials!.Runs.Single();
        Must(study.Completed&&study.B.Harvest!.Units==study.A.Harvest!.Units+1&&study.A.Ripe==days&&study.B.Ripe==days-1,
            $"Ergebnis nach dem Laden · {study.A.Harvest?.Units}/{study.B.Harvest?.Units} Stück · reif nach {study.A.Ripe}/{study.B.Ripe}");
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;
        Must(Ui.HasAction("Kosten vergleichen")&&Ui.HasAction("Zuchtbuch"),"Abgeschlossener Versuch im Hofbuch");
        regions+=Ui.AuditPremium();
        Hit("Zuchtbuch");yield return 0;
        var verdict=V.BreedingLog(championId).Single(n=>n.Kind==BreedingEvent.Trial);
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:2} history&&history.Line==championId&&Ui.SeedBankLogFits,"Vom Versuch in die Zuchthistorie der Linie");
        Must(verdict.Text=="Versuch gegen Handelssaat: +1 Stück, 1 Nacht früher reif"&&V.BreedingRecord().Trials==1,"Ergebnis in der Zuchthistorie · "+verdict.Text);
        regions+=Ui.AuditPremium();
        GD.Print("OK SORTENVERSUCH 3D · Beetvergleich mit der Frage Sorte, Sperrgrund bei gleicher Saat, Linie neben Handelssaat, Speichern und Laden, Ernte ",
            study.B.Harvest!.Units," statt ",study.A.Harvest!.Units," Stück, reif nach ",study.B.Ripe," statt ",study.A.Ripe," Nächten, Ergebnis in der Zuchthistorie · ",regions," Bedienflächen ohne Überlagerung");
        regions=0;

        phase="Auslese";
        // Selection is chosen in the seed bank, costs one seed portion and names itself in the bed card and the breeding book.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;
        foreach(var c in cells.Take(2))Work(V.Order("hoe",c));
        for(int i=0;i<2;i++)Work(V.Buy("pea"));
        foreach(var f in Sow(0,0))yield return f;
        foreach(var f in Sow(1,0))yield return f;
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        Must(Ui.SeedBankCaption=="ERBANLAGEN   ·   WERDEN VERERBT"&&Ui.ControlTip("Auslese Ertrag").Contains("der beste von 3 Nachkommen, dafür eine Saatportion weniger. Ab dem Rang Geschätzter Hof von 4.")&&
            Ui.SeedBankTipFits(Ui.SelectionTip("bean",Trait.Hardiness)),"Auslese wählbar · "+Ui.ControlTip("Auslese Ertrag"));
        Hit("Auslese Widerstandskraft");yield return 0;
        Must(V.Selection("pea")==Trait.Hardiness&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE WIDERSTAND"&&Ui.SeedBankCaptionFits,"Auslese auf Widerstandskraft · "+Ui.SeedBankCaption);
        Hit("Auslese Ertrag");yield return 0;
        Must(V.Selection("pea")==Trait.Yield&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE ERTRAG"&&Ui.SeedBankCaptionFits&&Ui.ControlTip("Auslese Ertrag").Contains("aufheben"),"Auslese auf Ertrag");
        regions+=Ui.AuditPremium();
        for(int i=0;i<days+6&&!Bed(0).Ready;i++)GrowDay();
        for(int i=0;i<3&&Bed(0).Ripening<2;i++)GrowDay();
        int seeds=V.Game.HarvestUnits(Bed(0));
        Must(seeds>=2&&Bed(1).Ripening==2,"Samenreife beider Beete");
        Inspect(Bed(0).Id,false);yield return 0;
        Must(Ui.ControlTip("Saat gewinnen").Contains($"dafür {seeds-1} statt {seeds} Saatportionen"),"Beetkarte nennt die Auslese · "+Ui.ControlTip("Saat gewinnen"));
        Hit("Saat gewinnen");Drain();yield return 0;
        var picked=V.SeedLines("pea").Single();
        Must(picked.Selected==1+(int)Trait.Yield&&picked.Seeds==seeds-1&&V.S.Journal.Any(x=>x.Contains("Auslese Ertrag unter 3 Nachkommen")),"Saat mit Auslese · "+V.S.Journal.FirstOrDefault());
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.Selection("pea")==Trait.Yield&&V.Line(picked.Id)!.Selected==1+(int)Trait.Yield,"Auslese nach dem Laden");
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        Hit("Saatposten "+picked.Id);yield return 0;
        Hit("Zucht Zuchthistorie");yield return 0;
        Must(V.BreedingLog(picked.Id).Any(n=>n.Text.StartsWith("Neue Linie (Auslese Ertrag)"))&&Ui.SeedBankLogFits,"Zuchthistorie nennt die Auslese");
        regions+=Ui.AuditPremium();
        Hit("Zucht Merkmale");yield return 0;
        Hit("Auslese Ertrag");yield return 0;
        Must(V.Selection("pea")==null&&Ui.SeedBankCaption=="ERBANLAGEN   ·   WERDEN VERERBT","Auslese aufgehoben");
        Inspect(Bed(1).Id,false);yield return 0;
        int second=V.Game.HarvestUnits(Bed(1));
        Must(!Ui.ControlTip("Saat gewinnen").Contains("Auslese"),"Ohne Auslese die volle Saat");
        Hit("Saat gewinnen");Drain();yield return 0;
        Must(V.OwnSeed("pea")==seeds-1+second&&Bed(1).Crop=="","Zweites Beet bringt die volle Saat");
        GD.Print("OK AUSLESE 3D · Auslese in der Saatgutbank gewählt und gewechselt, Beetkarte nennt ",seeds-1," statt ",seeds," Saatportionen, ",
            "neue Linie mit Auslese Ertrag, Speichern und Laden, Zuchthistorie, Auslese aufgehoben, zweites Beet mit voller Saat · ",regions," Bedienflächen ohne Überlagerung");

        phase="Geschmack";
        // A lot of a line with fine taste earns its share on the door round. The loading slip names it,
        // the trade seed lot of the same grade beside it keeps number and shelf life.
        LoadWorld(Valley.Create(263));yield return 0;
        var pantry=V.Diary.Bank??=new();
        int sweet=0;
        int[] fine=[1,1,2,2,1,1,1,1,1,1];
        for(int i=0;i<Genome.Loci;i++)sweet=Genome.With(sweet,i,fine[i]);
        var tasty=new Strain{Id=pantry.Next+1,Crop="pea",Genes=sweet,Dam=pantry.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};
        pantry.Next+=2;pantry.Lines.Add(tasty);pantry.Bred++;pantry.Top=Math.Max(pantry.Top,1);
        int own=V.F.Next++,trade=V.F.Next++,keep=V.F.Day+Valley.ShelfLife("pea")-1;
        V.F.Bag["pea"][1]+=2;
        V.S.Lots.Add(new(own,"pea",1,1,V.F.Day,keep){Line=tasty.Id});
        V.S.Lots.Add(new(trade,"pea",1,1,V.F.Day,keep));
        Must(tasty.Score(Trait.Taste)==4&&V.TastePercent(V.FindLot(own)!)==10&&V.TastePercent(V.FindLot(trade)!)==0,"Vorbereitete Linie mit feinem Geschmack");
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;yield return 0;
        Must(Panel=="freight"&&Ui.SlipNotes.Contains("Geschmack +10 %")&&Ui.SlipNotes.Contains($"#{trade}   ·   bis Tag {keep}")&&Ui.SlipNotesFit,
            "Ladeschein nennt den Geschmack · "+string.Join(" | ",Ui.SlipNotes));
        regions=Ui.AuditPremium();
        decimal cash=V.F.Money;
        Hit("Dorfrunde starten");yield return 0;
        Must(V.Trip!=null,"Dorfrunde gestartet · "+V.Message);
        var tour=V.Trip!;
        decimal due=tour.Lines.Sum(l=>l.Value);
        Must(tour.Lines.Count==2&&tour.Lines.Any(l=>l.Lot==own),"Dorfrunde mit beiden Chargen");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Drain();yield return 0;
        Must(V.Trip==null&&V.F.Money==cash+due&&V.FindLot(own)==null&&V.FindLot(trade)==null,"Verkauf zum Preis des Ladescheins");
        GD.Print("OK GESCHMACK 3D · Ladeschein nennt „Geschmack +10 %“ für die eigene Linie, Handelssaat daneben mit Nummer und Haltbarkeit, ",
            "Dorfrunde gestartet, Speichern und Laden unterwegs, Kasse +",Euro.Show(due)," wie geplant · ",regions," Bedienflächen ohne Überlagerung");

        phase="Verwerfen";
        // Own seed that is no longer wanted leaves the seed bank after a second click. The line stays in the book.
        LoadWorld(Valley.Create(263));yield return 0;
        var store=V.Diary.Bank??=new();
        var spare=new Strain{Id=store.Next+1,Crop="pea",Genes=sweet,Dam=store.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=3,Grade=3,Saved=3};
        store.Next+=2;store.Lines.Add(spare);store.Bred++;store.Top=Math.Max(store.Top,1);V.F.Seeds["pea"]+=3;
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        Hit("Saatposten "+spare.Id);yield return 0;
        string ask=Ui.ControlTip("Saat verwerfen");
        Must(Ui.HasAction("Saat verwerfen")&&ask.Contains("3 Saatportionen")&&ask.Contains("bleibt im Zuchtbuch")&&ask.Contains("Verlust"),"Verwerfen nennt die Folgen · "+ask);
        Hit("Saat verwerfen");yield return 0;
        Must(spare.Seeds==3&&V.F.Seeds["pea"]>=3,"Erster Klick fragt nur nach");
        regions=Ui.AuditPremium();
        Hit("Saat verwerfen");yield return 0;
        Must(spare.Seeds==0&&V.Line(spare.Id)!=null&&V.BreedingLog(spare.Id).Any(n=>n.Text=="3 Saatportionen verworfen")&&
            !Ui.HasAction("Saat verwerfen")&&Ui.BlockReason("Saat verwerfen").Contains("keine Saat"),"Saat verworfen · "+V.Message);
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.Line(spare.Id) is {Seeds:0,Saved:3}&&V.BreedingRecord().Lines==1,"Zuchtbuch nach dem Laden");
        GD.Print("OK VERWERFEN 3D · Saatgutbank nennt Portionen, Zuchtbuch und Verlust, erster Klick fragt nach, zweiter verwirft 3 Saatportionen, ",
            "Linie und Zuchthistorie bleiben, Schaltfläche danach mit Sperrgrund, Speichern und Laden · ",regions," Bedienflächen ohne Überlagerung");

        phase="Ansehen";
        // Years of breeding raise the standing of the farm. From the rank Geschätzter Hof selection keeps the best of four children.
        LoadWorld(Valley.Create(263));yield return 0;
        var lineage=V.Diary.Bank??=new();
        lineage.Bred=60;lineage.Crossed=50;lineage.Named=8;lineage.Stable=10;lineage.Top=10;lineage.Rare=8;lineage.Mutations=3;
        GrowDay();yield return 0;
        int rank=V.Standing().Rank,pool=V.SelectionPool;
        Must(rank>=2&&pool==Genome.PoolAt(rank)&&pool>=4,"Rang nach Jahren der Zucht · "+V.Standing().Title);
        foreach(var f in SeedMenu())yield return f;
        Hit("Saatgutbank");yield return 0;
        string wide=Ui.ControlTip("Auslese Ertrag");
        Must(wide.Contains($"der beste von {pool} Nachkommen")&&(pool==5||wide.EndsWith("Ab dem Rang Musterhof von 5."))&&Ui.SeedBankTipFits(wide),"Saatgutbank nennt die größere Auslese · "+wide);
        Hit("Auslese Ertrag");yield return 0;
        Must(V.Selection("pea")==Trait.Yield&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE ERTRAG","Auslese gewählt");
        regions=Ui.AuditPremium();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.SelectionPool==pool&&V.Selection("pea")==Trait.Yield,"Nach dem Laden gleich");
        GD.Print("OK ANSEHEN 3D · Rang ",V.Standing().Title," nach Jahren der Zucht, Saatgutbank nennt die Auslese aus ",pool," Nachkommen",
            pool<5?" und den Rang für 5":"",", Hinweis passt in eine Zeile, Speichern und Laden · ",regions," Bedienflächen ohne Überlagerung");
        LoadWorld(Valley.Create(263));yield return 0;
    }
}
