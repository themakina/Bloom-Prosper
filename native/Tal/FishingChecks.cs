using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> FishingChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        #if DEBUG
        phase="See im Bestand";
        var legacy=System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),"..","TalTests","Fixtures","Hof0214.bloomtal");
        if(System.IO.File.Exists(legacy)){
            LoadWorld(ValleyStore.Decode(System.IO.File.ReadAllBytes(legacy)));Drain();yield return 0;
            var ids=V.S.Sites.ToArray();decimal wallet=V.F.Money;
            Hit("Betrieb   K");yield return 0;Hit("See planen");yield return 0;
            Must(!V.Waters.Lake,"Bloße Planung");
            Hit("Zurück");yield return 0;
            Must(!V.Waters.Lake,"Abbruch");
            Hit("See planen");yield return 0;yield return 0;Shot("see-bestand");
            Hit("Dorfsee ergänzen");yield return 0;yield return 0;
            Must(V.Waters.Lake&&Panel=="fishery"&&V.F.Money==wallet&&ids.SequenceEqual(V.S.Sites.Take(ids.Length)),"Ergänzung");
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
            Hit("Betrieb   K");yield return 0;Hit("Fischen am See");yield return 0;
            Must(V.Waters.LaterLake==Selected&&Panel=="fishery","Einmaliger Ausbau");
            GD.Print("OK ALTUFER · 0.2.0.14 geöffnet, Abbruch, Bestätigung, Gemeindegewässer und Rücklesen");
        }
        #endif
        phase="Dorfsee";
        LoadWorld(Valley.Create(263));
        yield return 0;
        var lake=V.S.Sites.Single(b=>b.Kind=="lake");
        Must(World.PavedSites==V.S.Sites.Count(b=>b.Kind=="path"&&b.Owner==1)&&
            World.Borders==V.S.Sites.Count(b=>b.Kind=="border"),"alle Beläge und Stauden");
        Hit("Betrieb   K");yield return 0;
        Hit("Fischen am See");yield return 0;yield return 0;Shot("see-karte");
        Must(Frozen&&Panel=="fishery"&&V.F.Money==32&&!Ui.Named("Uferauftrag"),"Kauf freiwillig");
        Hit("Angel kaufen");yield return 0;
        Hit("Art tench");yield return 0;
        Ui.Widget<SpinBox>("fishing.number").Value=2;yield return 0;
        Must(V.F.Money==15.50m&&V.Stock==0&&V.Player.Jobs.Count==0,"Preisvorschau");
        yield return 0;Shot("see-fang");
        Hit("Uferauftrag");yield return 0;
        Must(!Frozen&&V.Player.Jobs.Single().Units==2,"Fangmenge");
        for(int i=0;i<2000&&V.Player.Work<3;i++)V.Advance(.05);
        Must(V.Player.Action=="fish_catch","Angelpose");
        World.Focus(WorldView.Locate(lake),11);World.Yaw=-Mathf.DegToRad(lake.Degrees)+.35f;World.Pitch=.86f;
        yield return 0;yield return 0;Shot("see-steg");
        World.Track(V.Player);World.Distance=5;World.Yaw+=1.02f;World.Pitch=.39f;
        for(int i=0;i<12;i++){
            V.Advance(.4);Audio.UpdateSound(V,.4f,false,true,World.Eye.Position);
            yield return 0;
        }
        Must(World.VisibleFish(lake.Id)==V.PoolAt(lake.Id)!.Total,"Fische der Gemeinde");
        Shot("see-nah");
        var snapshot=ValleyStore.Encode(V);
        LoadWorld(ValleyStore.Decode(snapshot));yield return 0;
        Drain();yield return 0;
        Must(V.F.Money==11.70m&&V.Stock==2&&V.AvailableStock("tench",1)==2,"Neustart am Ufer");
        Hit("Handel");yield return 0;yield return 0;Shot("see-handel");
        Hit("Zum Markt bringen");yield return 0;
        for(int i=0;i<1600&&V.Player.Action!="sell";i++)V.Advance(.05);
        Must(V.Player.Action=="sell","Verkauf am Stand");
        World.Focus(WorldView.Locate(V.Market),8);World.Yaw=-Mathf.DegToRad(V.Market.Degrees)+.7f;World.Pitch=.44f;
        yield return 0;yield return 0;Shot("see-auslage");
        Drain();
        Must(V.F.Money>32&&V.Stock==0,"Fangerlös");
        GD.Print("OK DORFSEE · Betriebsübersicht, Angelkauf, Auswahl, Menge, Schulteransicht, Speicherprobe, Heimweg, Dorfmarkt und Gemeindeflächen");
        LoadWorld(Valley.Create(263));
        V.F.Money=500;
        World.Focus(new(1,0,4),28);World.Pitch=1.22f;World.Yaw=0;
        yield return 0;yield return 0;
        Hit("Bauen");yield return 0;Hit("Fischteich");yield return 0;
        Plot(1,3);yield return 0;
        Ui.Widget<HSlider>("width.pond").Value=2;yield return 0;
        Ui.Widget<SpinBox>("bearing.number").Value=19;yield return 0;yield return 0;
        Must(Approach!=null&&V.F.Money==500,"Vorschau Teich");
        Shot("teich-plan");
        Hit("Platzieren");yield return 0;
        var pond=V.S.Sites.Single(b=>b.Kind=="pond");
        Must(pond.Width==10&&pond.Degrees==19&&V.F.Money==335,"Grundfläche, Drehung und Preis");
        void Water(){Open("fishery");Selected=pond.Id;}
        Hit("Fischerei");yield return 0;
        Hit("Einsetzen");yield return 0;
        Ui.Widget<HSlider>("fishing").Value=4;yield return 0;
        Hit("Uferauftrag");Drain();yield return 0;
        Water();yield return 0;Hit("Pflege");yield return 0;
        Hit("fish_filter");yield return 0;yield return 0;Shot("teich-filter");
        Hit("Uferauftrag");Drain();yield return 0;
        Water();yield return 0;Hit("Pflege");yield return 0;
        Hit("fish_feed");yield return 0;Hit("Uferauftrag");Drain();yield return 0;
        var pool=V.PoolAt(pond.Id)!;
        Must(pool.Fed&&pool.Reeds&&pool.Total==4&&pool.Capacity(pond)==12,"Pflege, Bestand und Filter");
        for(int i=0;i<5;i++)Must(V.Finish().Ok,"Tageswechsel");
        Water();yield return 0;
        Hit("Ufer ansehen");yield return 0;yield return 0;
        Must(World.VisibleFish(pond.Id)==4&&pool.Adults==4,"Größe und Sichtbarkeit");
        var water=World.WaterBody(pond.Id);
        Must(water.Filtered&&Mathf.IsEqualApprox(water.Clarity,pool.Quality*.01f)&&
            water.WaterDepth is >=.64f and <=1.86f,"Wasseroptik folgt Uferfilter, Grundfläche und Güte");
        water.SetLilies(1,.53f,1,0);Must(water.Lilies==(true,true),"Offene Seerosen im Sommer");
        water.SetLilies(1,.53f,.07f,0);Must(water.Lilies==(true,false),"Geschlossene Blüten bei Nacht");
        water.SetLilies(3,.53f,1,.8f);Must(water.Lilies==(false,false),"Winterruhe unter dem Eis");
        GD.Print("OK SEEROSEN · Sommerlicht, Nachtruhe und Winter am selben Teich");
        GD.Print("OK TEICHGRUND · Filter, Wasserqualität und optische Tiefe am bepflanzten Teich");
        Shot("teich-reif");
        Water();yield return 0;Hit("Angel kaufen");yield return 0;
        Hit("Uferauftrag");Drain();yield return 0;
        Must(V.Stock==1&&pool.Total==3,"Tatsächliche Entnahme");
        Must(V.Build("kitchen",new(-10,6)).Ok,"Küche");
        int stove=V.At(new(-10,6))!.Id;
        Open("preserves");Selected=stove;yield return 0;
        Hit("Fisch");yield return 0;yield return 0;Shot("teich-glas");
        Hit("Kochen broth "+V.S.Lots.Single().Q);Drain();
        Must(V.F.Kitchen.Single().K=="broth"&&V.Stock==0,"Fischgericht");
        GD.Print("OK TEICHBAU · Breite, 19 Grad, Kosten, Besatz, Filter, Futter, vier Alttiere, Entnahme und Fischrezept");
    }
}
