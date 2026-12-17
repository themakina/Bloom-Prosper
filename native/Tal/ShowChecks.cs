using Godot;
using Bloom;
namespace Tal;

// Client probe for the village show (BP-094.04) and its seals (BP-063.02). The farm
// grows its own entry. Only the button on the show page books anything.
public partial class Main
{
    IEnumerable<int> ShowChecks(){
        phase="Dorfschau";
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"dorfschau"));
        var start=Valley.Create(263);start.F.Options.Length=7;
        LoadWorld(start);Open("");yield return 0;
        byte[] untouched=ValleyStore.Encode(V);
        // The way a player takes: ledger, chronicle, show.
        IEnumerable<int> Page(){
            Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Dorfschau");yield return 0;
            Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");
        }
        void Night(){
            var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();
        }
        Bulletin[] Notes(string head)=>News.Where(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith(head)).ToArray();

        // Reading: the honour board has a second page, the show page lists seven classes.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;
        Must(Ui.ChronicleView.Tab==0&&HonourBook.Tracks.Take(18).All(t=>Ui.HasAction("Wertung "+t.Key))&&
            !Ui.HasAction("Wertung schau")&&Ui.HasAction("Wertungen weiter"),"Erste Seite der Wertungen");
        int controls=Ui.AuditPremium();
        Hit("Wertungen weiter");yield return 0;
        Must(Ui.ShowView.Page==1&&HonourBook.Tracks.Skip(18).All(t=>Ui.HasAction("Wertung "+t.Key))&&!Ui.HasAction("Wertung ernte"),"Zweite Seite der Wertungen");
        foreach(string key in HonourBook.Tracks.Skip(18).Select(t=>t.Key)){
            Hit("Wertung "+key);yield return 0;
            Must(Ui.ChronicleView.Track==key,"Wertung "+key);controls+=Ui.AuditPremium();
        }
        // No name, title or text of the catalogue has to be shrunk or cut on this page.
        Must(Ui.HonourMisfit()=="","Text der Wertungen passt nicht · "+Ui.HonourMisfit());
        Hit("Wertungen zurück");yield return 0;
        Must(Ui.ShowView.Page==0&&Ui.HasAction("Wertung ernte"),"Zurück zur ersten Seite");
        Hit("Dorfschau");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");
        Must(ShowBook.Classes.All(c=>Ui.HasAction("Schauklasse "+c.Key))&&!Ui.HasAction("Einreichen radish"),"Sieben Klassen, keine Ware");
        Shot("dorfschau");
        foreach(var c in ShowBook.Classes){
            Hit("Schauklasse "+c.Key);yield return 0;
            Must(Ui.ShowView.Class==c.Key,"Klasse "+c.Name);controls+=Ui.AuditPremium();
        }
        Open("find");yield return 0;
        var global=Ui.Widget<LineEdit>("global");
        global.GrabFocus();global.Text="Medaille";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;
        Hit("Treffer Dorfschau");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4,"Hofsuche führt zur Dorfschau");
        Open("");yield return 0;
        Must(V.ShowDate()=="Frühjahrsschau an Tag 7, in 6 Tagen."&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");
        GD.Print("OK DORFSCHAU SEITE · Hofbuch und Hofsuche führen hinein · 7 Schauklassen · ",HonourBook.Tracks.Count," Wertungen auf 2 Seiten, alle ",HonourBook.All.Count," Stufen ohne gekürzten Text · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");

        // Playing: sow for the show, follow the announcement, hand in one piece.
        while(V.F.Day<5)Night();
        Must(Notes("Dorfschau").Length==0,"Keine Ankündigung vor dem Vortag");
        var at=new Cell(0,0);
        Must(Act(V.Order("hoe",at)),"Beet");Drain();
        Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();
        while(V.F.Day<7){
            if(!V.Game.Wet(V.F.Tiles.Single())){Must(Act(V.Order("water",at)),"Gießen");Drain();}
            Ui.ForgetAnnouncements();
            Night();
            if(V.F.Day==6)Must(Notes("Dorfschau · Morgen ist Frühjahrsschau · ").Length==1,"Ankündigung am Vortag");
        }
        Must(V.ShowToday&&V.F.Tiles.Single().Ready&&Notes("Dorfschau · Heute ist Frühjahrsschau · ").Single() is {Read:false,Path:"chronicle"},"Schautag mit reifem Beet");
        Open("");yield return 0;yield return 0;
        Must(Ui.HasAction("Meldung ansehen"),"Karte zum Schautag");Ui.AuditPremium();
        Hit("Meldung ansehen");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==4&&Notes("Dorfschau · Heute ist ").Single().Read&&!Ui.HasAction("Einreichen radish"),"Karte öffnet die Dorfschau");
        Open("");yield return 0;
        Must(Act(V.Order("harvest",at)),"Ernte");Drain();ObserveHof();
        var lot=V.S.Lots.Single();
        var pick=V.ShowCandidates("wurzel").Single();
        int points=ShowScore.GradePoints[lot.Q]+40,medal=points>=85?3:points>=70?2:1;
        Must(pick.Ready&&pick.Lot==lot&&pick.Score.Total==points,"Vorschau der Jury");
        foreach(int frame in Page())yield return frame;
        Hit("Schauklasse wurzel");yield return 0;
        Must(Ui.HasAction("Einreichen radish"),"Einreichen am Schautag");Ui.AuditPremium();
        Shot("schautag");
        decimal cash=V.F.Money;
        byte[] look=ValleyStore.Encode(V);
        foreach(var c in ShowBook.Classes){Hit("Schauklasse "+c.Key);yield return 0;Ui.AuditPremium();}
        Must(look.SequenceEqual(ValleyStore.Encode(V)),"Blättern bucht nichts");
        Hit("Schauklasse wurzel");yield return 0;
        Ui.ForgetAnnouncements();
        Hit("Einreichen radish");yield return 0;
        string title=ShowBook.Medals[medal]+" für Radieschen";
        var entry=V.ShowEntries.Single();
        Must(entry==new ShowEntry(7,"wurzel","radish",lot.Q,100,lot.Id){Season=true}&&V.ShowScoreOf(entry).Total==points&&V.Stock==0&&V.F.Money==cash&&
            Note.StartsWith(title+"   ·   "+points+" Punkte")&&!Ui.HasAction("Einreichen radish"),"Eintrag ohne Geld");
        Must(Notes("Dorfschau · "+title+" · ").Length==1&&Notes("Auszeichnung · Erste Medaille · ").Length==1&&
            V.Annals.Records["schau"]==new Mark(points,7)&&V.ShowMedals().Medals==1&&V.Seal("radish")==0,"Meldung, Auszeichnung und Rekord");
        Ui.AuditPremium();
        Open("");yield return 0;yield return 0;
        Must(Ui.HasAction("Meldung ansehen"),"Karte zur Wertung");Ui.AuditPremium();
        Hit("Meldung ansehen");yield return 0;
        Must(Panel=="ledger"&&(Ui.ChronicleView.Tab==4||Ui.ChronicleView is {Tab:0,Track:"schau" or "gold"}&&Ui.ShowView.Page==1),"Karte führt zum Eintrag");
        Ui.OpenChronicle(Notes("Auszeichnung · Erste Medaille · ").Single());yield return 0;
        Must(Ui.ChronicleView is {Tab:0,Track:"schau"}&&Ui.ShowView.Page==1&&Ui.HasAction("Wertung schau"),"Auszeichnung öffnet ihre Wertung auf Seite 2");
        Ui.AuditPremium();Shot("schauwertung");
        Ui.OpenChronicle(Notes("Dorfschau · "+title+" · ").Single());yield return 0;
        Must(Ui.ChronicleView.Tab==4,"Wertung öffnet die Dorfschau");
        Hit("Chronik");yield return 0;
        var field=Ui.Widget<LineEdit>("chronicle.find");
        field.GrabFocus();field.Text="Dorfschau";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;
        Must(Ui.ChronicleView.Lines==V.ChronicleLines("Dorfschau").Count&&V.ChronicleLines("Dorfschau").Count(l=>l.Kind=="Dorfschau")==1,"Eintrag in der Chronik");
        Ui.AuditPremium();Shot("schauchronik");
        Hit("Jahre");yield return 0;Ui.AuditPremium();

        // The seal counts from the next morning and survives saving and loading.
        Open("");yield return 0;
        Night();
        Must(V.ShowSeals().Single()==new ShowSeal("radish",medal,35)&&V.Seal("radish")==medal&&V.NextShow==14,"Schausiegel ab dem nächsten Morgen");
        foreach(int frame in Page())yield return frame;Ui.AuditPremium();
        int honours=V.Annals.Honours.Count,notes=Notes("").Length;
        Slot=3;Must(Save(false),"Speichern");
        var farm=V;Load(3);yield return 0;ObserveHof();
        Must(V!=farm&&!Store.Recovered&&V.ShowEntries.Single()==entry&&V.Seal("radish")==medal&&V.Annals.Honours.Count==honours&&
            Notes("").Length==notes&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Dorfschau nach dem Laden");
        foreach(int frame in Page())yield return frame;
        Must(ShowBook.Classes.All(c=>Ui.HasAction("Schauklasse "+c.Key)),"Seite nach dem Laden");
        GD.Print("OK DORFSCHAU SPIEL · Radieschen an Tag 5 gesät, am Schautag 7 geerntet und eingereicht · ",title," mit ",points," Punkten · Karte am Schautag und zur Wertung · Schausiegel ab Tag 8 bis Tag 35 · nach Speichern und Laden unverändert");

        // A full store on the next show day: every class has its candidates, a lot without
        // provenance says why it stays out, and seven seals need a second page.
        Open("");yield return 0;
        while(V.F.Day<14)Night();
        Must(V.ShowToday&&V.ShowName(14)=="Sommerschau","Zweiter Schautag");
        string variety=Valley.Library.Varieties.First(e=>e.Value.Orchard!=null).Key;
        // One piece as a harvest, a nest or the kitchen would have stored it.
        int Put(string k,int grade,int age=0,bool traced=true,string? sort=null,int line=0){
            int id=V.F.Next++,born=V.F.Day-age;
            int keep=sort!=null?Valley.Library.Varieties[sort].Orchard!.Keep:Valley.ShelfLife(k);
            List<Ingredient>? inputs=null;
            if(Valley.Content.Recipe(k)){
                var g=Valley.Content.Goods[k];
                inputs=Enumerable.Range(0,g.Count).Select(_=>new Ingredient(id-1,1,g.Input,grade,1,born,null)).ToList();
            }
            V.F.Bag[k][grade]++;
            V.S.Lots.Add(new Lot(id,k,grade,1,born,born+keep-1){Source=traced?1:0,Cultivar=sort,Inputs=inputs,Line=line});
            return id;
        }
        // A pure bean line as longer breeding would have left it. It receives its name today.
        var bank=V.Diary.Bank??=new();
        int genes=0;
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,i>=Genome.TraitLoci||i%2==0?2:0);
        var own=new Strain{Id=bank.Next+1,Crop="bean",Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};
        bank.Next+=2;bank.Lines.Add(own);bank.Bred++;bank.Stable++;bank.Top=Math.Max(bank.Top,1);
        var naming=V.NameLine(own.Id,"Talbohne");
        Must(naming.Ok,naming.Message);
        Put("carrot",2);Put("beet",1,2);Put("kohlrabi",0);Put("radish",1);
        Put("lettuce",1,1);Put("spinach",2);
        Put("tomato",1);int bred=Put("bean",1,line:own.Id);int unproven=Put("pumpkin",1,traced:false);
        Put("lavender",0,6);
        Put("apple",1,sort:variety);Put("berry",1);
        Put("egg",2);
        Put("jam",2);
        int stocked=V.S.Lots.Count,goldBefore=V.ShowMedals().Gold;
        cash=V.F.Money;
        foreach(int frame in Page())yield return frame;
        int handed=0,total=0;
        foreach(var c in ShowBook.Classes){
            Hit("Schauklasse "+c.Key);yield return 0;Ui.AuditPremium();
            if(c.Key=="frucht"){
                var held=V.ShowCandidates(c.Key);
                Must(held.Count==3&&held[^1] is {Ready:false,Lot.Id:var blocked}&&blocked==unproven&&held[^1].Blocked.StartsWith("Herkunft nicht lückenlos")&&
                    !Ui.HasAction("Einreichen pumpkin")&&Ui.HasAction("Einreichen tomato")&&Ui.HasAction("Einreichen bean"),"Charge ohne Herkunft bleibt außen vor");
                // Same grade and freshness: the harvest of the named farm variety leads by its five points.
                Must(held[0].Lot.Id==bred&&held[0].Score.Named&&!held[1].Score.Named&&held[0].Score.Total==held[1].Score.Total+ShowScore.NameBonus&&
                    V.ShowLine(held[0].Lot)==own.Id,"Hofsorte führt die Klasse an");
                Shot("schaulager");
            }
            var best=V.ShowCandidates(c.Key)[0];
            Must(best.Ready,"Freie Ware in "+c.Name);
            Hit("Einreichen "+best.Lot.K);yield return 0;
            Must(V.EnteredToday(c.Key) is {} judged&&judged.Item==best.Lot.K&&V.ShowScoreOf(judged)==best.Score&&judged.Line==(c.Key=="frucht"?own.Id:0)&&
                !V.ShowCandidates(c.Key).Any(p=>Ui.HasAction("Einreichen "+p.Lot.K)),"Einreichung in "+c.Name);
            Ui.AuditPremium();
            handed++;total+=best.Score.Total;
        }
        var tally=V.ShowMedals();
        Must(handed==7&&V.S.Lots.Count==stocked-7&&V.F.Money==cash&&V.Annals.Records["schau"]==new Mark(total,14)&&tally.Entries==8&&tally.Gold==goldBefore+6&&
            ShowBook.Classes.Count(c=>V.ClassMedal(c.Key)==3)>=6&&V.ClassMedal("kraut")==0,"Sieben Einreichungen, sechsmal Gold");
        var named=V.ChronicleLines("Talbohne");
        Must(V.ClassMedal("frucht")==3&&named.Count==2&&named.Any(l=>l.Kind=="Hofsorte"&&l.Title=="Buschbohne „Talbohne“ benannt")&&
            named.Any(l=>l.Kind=="Dorfschau"&&l.Text.Contains("Hofsorte „Talbohne“")),"Hofsorte mit Gold in der Chronik");
        Shot("eingereicht");
        Open("");yield return 0;
        Night();
        var seals=V.ShowSeals();
        Must(seals.Count==7&&seals.Count(x=>x.Until==42)==6&&V.Seal("carrot")==3&&V.Seal("lavender")==0&&
            V.HonourTracks().Single(t=>t.Track.Key=="siegel") is {Value:7,Earned:2},"Sieben Schausiegel");
        foreach(int frame in Page())yield return frame;
        Must(Ui.HasAction("7 Schausiegel weiter"),"Siegelliste blättert");Ui.AuditPremium();
        Hit("7 Schausiegel weiter");yield return 0;Hit("7 Schausiegel weiter");yield return 0;
        Must(!Ui.HasAction("7 Schausiegel weiter")&&Ui.HasAction("7 Schausiegel zurück"),"Letzte Seite der Siegel");Ui.AuditPremium();
        Shot("schausiegel");
        // The seal is part of every household's bid at the farm stand.
        Open("");yield return 0;
        V.F.Money=350;
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");
        Put("carrot",2);
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;
        Open("shop");yield return 0;
        for(int i=0;i<4&&!Ui.HasAction("Charge carrot 2");i++){Hit("Weiter");yield return 0;}
        Hit("Charge carrot 2");yield return 0;Hit("Kundengebote");yield return 0;
        var bids=V.Bids(stall,"carrot",2,1,0);
        Must(bids.Count==V.Buyers.Count()&&bids.All(b=>b.Seal==3)&&V.Bids(stall,"radish",1,1,0).All(b=>b.Seal==2),"Siegelanteil in den Geboten");
        Ui.AuditPremium();Shot("siegelgebot");
        Open("");yield return 0;
        Slot=3;Must(Save(false),"Speichern mit Siegeln");
        farm=V;Load(3);yield return 0;ObserveHof();
        Must(V!=farm&&!Store.Recovered&&V.ShowEntries.Count==8&&V.ShowSeals().Count==7&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Siegel nach dem Laden");
        GD.Print("OK DORFSCHAU LAGER · Sommerschau an Tag 14 mit ",stocked," Chargen in 7 Klassen · 7 Einreichungen über die Seite, ",total," Punkte, sechsmal Gold, darunter die Hofsorte „Talbohne“ in Güte A · Charge ohne Herkunft bleibt außen vor · 7 Schausiegel auf 3 Seiten · Siegelanteil in ",bids.Count," Kundengeboten · gespeichert und geladen");
        // The focus of the farm: the medals of this show open six classes, the standing the places.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Schwerpunkte");yield return 0;
        int places=V.FocusPlaces,picked=0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==5&&places>=1&&V.FocusUsed==0&&ShowBook.Classes.All(c=>Ui.HasAction("Schwerpunkt "+c.Key)==(c.Key!="kraut")),
            "Sechs Klassen mit Medaille wählbar, Kräuter ohne Medaille gesperrt");
        controls=Ui.AuditPremium();
        while(picked<places){
            string key=ShowBook.Classes.Where(c=>c.Key!="kraut").ElementAt(picked).Key;
            Hit("Schwerpunkt "+key);yield return 0;picked++;
            Must(V.FocusEntries.Count==picked&&V.FocusEntries[^1]==new FocusEntry(key,16)&&V.FocusOf(key)!.From==16,"Schwerpunkt ab morgen · "+key);
            controls+=Ui.AuditPremium();
        }
        Must(V.FocusUsed==places&&V.Focus("carrot")==0&&ShowBook.Classes.Count(c=>Ui.HasAction("Schwerpunkt "+c.Key))==places,"Alle Plätze belegt, heute noch ohne Aufschlag");
        Hit("Schwerpunkt wurzel");yield return 0;
        Must(V.FocusOf("wurzel")==null&&V.FocusUsed==places-1&&Ui.HasAction("Schwerpunkt wurzel"),"Wahl zurückgenommen");
        Hit("Schwerpunkt wurzel");yield return 0;
        Must(V.FocusOf("wurzel") is {From:16,Until:0},"Wieder gewählt");
        Open("");yield return 0;
        Night();
        Must(V.F.Day==16&&V.Focus("carrot")==2&&V.Focus("lavender")==0,"Schwerpunkt ab Tag 16");
        Open("shop");yield return 0;
        for(int i=0;i<4&&!Ui.HasAction("Charge carrot 2");i++){Hit("Weiter");yield return 0;}
        Hit("Charge carrot 2");yield return 0;Hit("Kundengebote");yield return 0;
        var focused=V.Bids(stall,"carrot",2,1,0);
        Must(focused.Count==V.Buyers.Count()&&focused.All(b=>b.Focus==2&&b.Seal==3)&&V.Bids(stall,"radish",1,1,0).All(b=>b.Focus==2&&b.Seal==2),"Schwerpunkt in den Geboten");
        controls+=Ui.AuditPremium();
        Open("");yield return 0;
        Slot=3;Must(Save(false),"Speichern mit Schwerpunkt");
        farm=V;Load(3);yield return 0;ObserveHof();
        Must(V!=farm&&!Store.Recovered&&V.FocusEntries.SequenceEqual(farm.FocusEntries)&&V.Focus("carrot")==2,"Schwerpunkt nach dem Laden");
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;Hit("Schwerpunkte");yield return 0;
        Hit("Schwerpunkt wurzel");yield return 0;
        Must(V.FocusOf("wurzel") is {From:16,Until:22}&&!Ui.HasAction("Schwerpunkt wurzel")&&V.Focus("carrot")==2,"Beendet nach der ersten Jahreszeit");
        controls+=Ui.AuditPremium();
        Must(V.ChronicleLines("Schwerpunkt").Count(l=>l.Kind=="Schwerpunkt")==places,"Schwerpunkte in der Chronik");
        Open("find");yield return 0;
        global=Ui.Widget<LineEdit>("global");
        global.GrabFocus();global.Text="Spezialisierung";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;
        Hit("Treffer Schwerpunkte");yield return 0;
        Must(Panel=="ledger"&&Ui.ChronicleView.Tab==5,"Hofsuche führt zu den Schwerpunkten");
        Open("");yield return 0;
        GD.Print("OK SCHWERPUNKTE · Medaillen der Sommerschau öffnen 6 Klassen, ",places==1?"1 Platz":$"{places} Plätze"," mit dem Rang ",V.Standing().Title," · Wahl, Zurücknehmen und Ende über die Seite · ab Tag 16 je Gebot +2 % neben dem Schausiegel · nach Speichern und Laden unverändert · Hofsuche führt hinein · ",controls," Bedienflächen ohne Überlagerung");
        Open("");Store=primary;Slot=slot;
    }
}
