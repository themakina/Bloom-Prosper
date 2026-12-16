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
        foreach(string key in new[]{"schau","gold","klassen","siegel"}){
            Hit("Wertung "+key);yield return 0;
            Must(Ui.ChronicleView.Track==key,"Wertung "+key);controls+=Ui.AuditPremium();
        }
        Hit("Wertungen zurück");yield return 0;
        Must(Ui.ShowView.Page==0&&Ui.HasAction("Wertung ernte"),"Zurück zur ersten Seite");
        Hit("Dorfschau");yield return 0;
        Must(Panel=="ledger"&&Frozen&&Ui.ChronicleView.Tab==4,"Seite Dorfschau");
        Must(ShowBook.Classes.All(c=>Ui.HasAction("Schauklasse "+c.Key))&&!Ui.HasAction("Einreichen radish"),"Sieben Klassen, keine Ware");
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
        GD.Print("OK DORFSCHAU SEITE · Hofbuch und Hofsuche führen hinein · 7 Schauklassen · 22 Wertungen auf 2 Seiten · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");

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
        decimal cash=V.F.Money;
        byte[] look=ValleyStore.Encode(V);
        foreach(var c in ShowBook.Classes){Hit("Schauklasse "+c.Key);yield return 0;Ui.AuditPremium();}
        Must(look.SequenceEqual(ValleyStore.Encode(V)),"Blättern bucht nichts");
        Hit("Schauklasse wurzel");yield return 0;
        Ui.ForgetAnnouncements();
        Hit("Einreichen radish");yield return 0;
        string title=ShowBook.Medals[medal]+" für Radieschen";
        var entry=V.ShowEntries.Single();
        Must(entry==new ShowEntry(7,"wurzel","radish",lot.Q,100,lot.Id)&&V.ShowScoreOf(entry).Total==points&&V.Stock==0&&V.F.Money==cash&&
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
        Ui.AuditPremium();
        Ui.OpenChronicle(Notes("Dorfschau · "+title+" · ").Single());yield return 0;
        Must(Ui.ChronicleView.Tab==4,"Wertung öffnet die Dorfschau");
        Hit("Chronik");yield return 0;
        var field=Ui.Widget<LineEdit>("chronicle.find");
        field.GrabFocus();field.Text="Dorfschau";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);yield return 0;
        Must(Ui.ChronicleView.Lines==V.ChronicleLines("Dorfschau").Count&&V.ChronicleLines("Dorfschau").Count(l=>l.Kind=="Dorfschau")==1,"Eintrag in der Chronik");
        Ui.AuditPremium();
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
        Open("");Store=primary;Slot=slot;
    }
}
