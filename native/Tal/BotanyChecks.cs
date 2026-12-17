using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    IEnumerable<int> BotanyChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        phase="Buchhandel";
        void Work(Result r){
            Must(r.Ok,r.Message);
            Drain();
        }
        void Text(string id,string value){
            var field=Ui.Widget<LineEdit>(id);
            field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);
        }
        LoadWorld(Valley.Create(263));yield return 0;
        Work(V.Order("hoe",new(0,0)));
        Hit("Saatgut");yield return 0;Hit("Saat weiter");yield return 0;
        Hit("Mangold");yield return 0;Hit("Pflanzenbuch");yield return 0;
        Must(Frozen&&Panel=="flora","Lexikon pausiert");
        var before=ValleyStore.Encode(V);
        Text("plant-name","beta");yield return 0;
        Hit("Eintrag FL-126");yield return 0;
        Hit("Vergleich merken");yield return 0;
        Hit("Eintrag FL-165");yield return 0;yield return 0;Shot("buch-vergleich");
        Hit("Erntevergleich");yield return 0;Choose("density",2);yield return 0;
        Hit("Erntevergleich");yield return 0;
        Hit("Alle anzeigen");yield return 0;Choose("plant-filter",5);yield return 0;
        Text("plant-name","amanita");yield return 0;
        Hit("Eintrag FL-230");yield return 0;yield return 0;Shot("buch-hinweis");
        Must(!Ui.Named("Zur Aussaat")&&before.SequenceEqual(ValleyStore.Encode(V)),"Hinweis ohne Vermehrung oder Kauf");
        Hit("Alle anzeigen");yield return 0;
        Text("plant-name","gartenerbse");yield return 0;Hit("Eintrag FL-047");yield return 0;
        Text("plant-note","Saat für das nächste Frühjahr");
        Hit("Pflanze merken");yield return 0;
        Choose("density",3);yield return 0;
        Hit("Buchsaat pea");yield return 0;yield return 0;Shot("buch-erbse");
        foreach(var frame in SettleAndCarry("flora"))yield return frame;
        Must(V.F.Money==32-Valley.Content.Goods["pea"].Seed&&V.FreeSeed("pea")==1,"bezahlte Saat");
        Hit("Zur Aussaat");yield return 0;
        Must(Crop=="pea"&&Density==-2&&Tool=="sow","Saat ins Beet");
        World.Focus(new(0,0,1),20);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);
        yield return 0;yield return 0;Shot("buch-plan");Plot(0,0);Drain();
        var tile=V.F.Tiles.Single();
        Must(tile.Crop=="pea"&&Planting.For(tile).Plants==1,"Einzelpflanze");
        void GrowDay(){
            foreach(var t in V.F.Tiles.Where(t=>!t.Ready)){
                var c=V.By(t.Id)!.At;
                if(t.Weed)Work(V.Order("weed",c));
                if(V.S.Water.Can+V.S.Water.Well>0&&V.S.Water.Need(t)>0)Work(V.Order("water",c));
            }
            var night=V.Finish();Must(night.Ok,night.Message);
        }
        for(int i=0;i<12&&!tile.Ready;i++)GrowDay();
        Must(tile.Ready&&tile.Ripening==0,"Erntereife");
        GrowDay();GrowDay();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(V.Diary.Notes["FL-047"].Contains("Frühjahr")&&V.Diary.Stars.Contains("FL-047"),"Hofnotiz");
        Inspect(tile.Id,false);yield return 0;yield return 0;Shot("buch-saat");
        Hit("Saat gewinnen");Drain();yield return 0;
        Must(V.FreeSeed("pea")==1&&V.Stock==0&&V.F.Tiles.Single().Crop=="","Ernteverzicht");
        GD.Print("OK PFLANZENBUCH · Suche, Vergleich, Pilzwarnung, Favorit, Notiz, Kauf, Einzelexemplar, Durchreifen, Laden, eigene Saat");
        phase="Gemüsegarten";
        LoadWorld(Valley.Create(263));V.F.Money=500;
        int n=0;
        foreach(var p in Valley.Atlas.Profiles.Values.Where(p=>p.Added)){
            var at=new Cell((n%5-2)*2,n/5*2);n++;
            Work(V.Order("hoe",at));Work(V.Buy(p.Key));Work(V.Order("sow",at,p.Key));
        }
        for(int i=0;i<15&&V.F.Tiles.Any(t=>!t.Ready);i++)GrowDay();
        int added=Valley.Atlas.Profiles.Values.Count(p=>p.Added);
        Must(n==added&&added>=10&&V.F.Tiles.Count(t=>t.Ready)==added,"alle neuen Kulturen");
        World.Focus(new(0,0,1),12);World.Pitch=.62f;World.Yaw=.32f;World.Camera(V,0,true);
        yield return 0;yield return 0;Shot("buch-garten");
        World.Focus(new(1,0,1),6);World.Yaw=-.48f;World.Pitch=.49f;World.Camera(V,0,true);
        yield return 0;yield return 0;Shot("buch-nah");
        Open("shop");yield return 0;Hit("Sortiment weiter");yield return 0;
        Hit("Einkauf chard");yield return 0;
        foreach(var frame in SettleAndCarry("shop"))yield return frame;
        Must(V.FreeSeed("chard")==1,"zweite Handelsseite");
        Hit("Sortiment weiter");yield return 0;Hit("Einkauf chive");yield return 0;
        foreach(var frame in SettleAndCarry("shop"))yield return frame;
        Must(V.FreeSeed("chive")==1,"dritte Handelsseite");Shot("buch-handel");
        Hit("Pflanzenbuch");yield return 0;Text("plant-name","Rote Bete");yield return 0;
        Hit("Eintrag FL-165");yield return 0;Hit("Erntevergleich");yield return 0;yield return 0;Shot("buch-kasse");
        Open("");yield return 0;
        var roots=V.F.Tiles.Single(t=>t.Crop=="beet");
        Work(V.Order("harvest",V.By(roots.Id)!.At));
        Must(V.Diary.Picks["beet"].Units==2,"Hofbilanz");
        Must(V.Build("kitchen",new(-10,6)).Ok,"Küche");
        Open("preserves");Selected=V.At(new(-10,6))!.Id;yield return 0;
        Hit("Gartenrezepte");yield return 0;Hit("Gartenrezepte");yield return 0;yield return 0;
        Shot("buch-rezepte");
        // Two recipes per page: walk on until the first garden page with the beet jar shows again.
        int gardenPages=(Valley.Atlas.Profiles.Values.Count(p=>p.Process!=null)+1)/2;
        for(int page=1;page<gardenPages;page++){Hit("Gartenrezepte");yield return 0;}
        yield return 0;
        Shot("buch-einkochen");Hit("Kochen beetjar "+V.S.Lots.Single().Q);Drain();
        Must(V.F.Kitchen.Single().K=="beetjar"&&V.Stock==0,"Küchenauftrag aus der Ernte");
        GD.Print("OK GARTENKÜCHE · Preiskurve, Ernteprotokoll, Rezeptwechsel und Bete im Glas");
        GD.Print($"OK KULTUREN · Saat aus dem Handel, {added} neue Beetkulturen bis zur Reife im selben Hof, drei Handelsseiten");
        LoadWorld(Valley.Create(263));yield return 0;
    }
}
