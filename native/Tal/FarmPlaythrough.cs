using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    void EarnGarden(){
        void Do(Result r){Must(r.Ok,r.Message);Drain();}
        void Day(){Must(V.Finish().Ok,"Tagesabschluss");}
        Do(V.Area("hoe",new(-8,0),new(2,0)));
        for(int i=0;i<80;i++){
            foreach(var b in V.F.Tiles.Where(b=>b.Ready))Do(V.Order("harvest",V.By(b.Id)!.At));
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);
                if(offer!=null)Do(V.Ship(offer));
            }
            if(V.F.Money>=555&&V.Stock==0&&V.F.Tiles.All(t=>t.Crop==""))break;
            foreach(var b in V.F.Tiles){
                Cell at=V.By(b.Id)!.At;
                if(b.Weed)Do(V.Order("weed",at));
                if(b.Crop==""){
                    if(V.F.Seeds["radish"]==0)Do(V.Buy("radish"));
                    Do(V.Order("sow",at,"radish"));
                }
                if(!V.Game.Wet(b))Do(V.Order("water",at));
            }
            Day();
        }
        Must(V.F.Money>=555,"Fortschritt aus Handarbeit");
    }
    // This part has its own in-memory farm. Slot 3 of the original restart test
    // remains untouched. All income comes from sales at displayed prices.
    IEnumerable<int> NewFarmChecks(){
        phase="Ausbau aus Gartenarbeit";
        LoadWorld(Valley.Create(263));
        yield return 0;
        void Do(Result r){Must(r.Ok,r.Message);Drain();}
        void Day(){Must(V.Finish().Ok,"Tagesabschluss");}
        EarnGarden();
        decimal cash=V.F.Money;
        GD.Print("OK GARTEN · Tag ",V.F.Day," · ",cash," € aus dem manuellen Spielbeginn");
        // Choose expansion as an alternative to spending the same money on the coop.
        var checkpoint=ValleyStore.Encode(V);
        int home=V.Home.Id,well=V.Well.Id,sites=V.S.Sites.Count;
        var extra=V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).OrderBy(p=>p.Price).First();
        Hit("Betrieb   K");yield return 0;
        Hit("Hof erweitern");yield return 0;
        Must(Panel=="land"&&Tool=="land"&&Overlay=="land","Erweiterungsmodus");
        Cell here=new(extra.Key.X*24,extra.Key.Z*24);
        Plot(here.X,here.Z);yield return 0;yield return 0;
        Shot("expand");
        Hit($"Grundstück kaufen   ·   {Euro.Show(extra.Price)}");yield return 0;yield return 0;Shot("joined");
        Must(V.S.Land.Count(p=>p.Owner==0)==2&&V.F.Money==cash-extra.Price&&V.Home.Id==home&&
          V.Well.Id==well&&V.S.Sites.Count==sites&&V.S.Name=="Mila","Kauf erweitert denselben Hof");
        Must(!Ui.Named($"Grundstück kaufen   ·   {Euro.Show(extra.Price)}"),"Kein erneuter Kauf");
        // The next parcel costs half its base price more, and the planner shows that price (BP-010).
        if(V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).OrderBy(p=>p.Price).FirstOrDefault() is {} next){
            Plot(next.Key.X*24,next.Key.Z*24);yield return 0;yield return 0;
            Must(V.LandPrice(next)==Euro.Round(next.Price*1.5m)&&Ui.Shows($"Grundstück kaufen   ·   {Euro.Show(V.LandPrice(next))}"),
                "Zweiter Zukauf mit Aufschlag im Planer");
            GD.Print($"OK LANDPREIS · zweiter Zukauf {Euro.Show(V.LandPrice(next))} statt {Euro.Show(next.Price)} · Preis und Grund im Planer");
        }
        GD.Print("OK HOF · 576 → 1152 m² · gleiche Unterkunft, gleicher Brunnen, gemeinsames Guthaben");
        LoadWorld(ValleyStore.Decode(checkpoint));yield return 0;
        // Grow three or more berries of equal grade. No money or produce is injected.
        Hit("Handel");yield return 0;
        decimal quoted=V.Game.PurchasePrice("berry",6);
        Ui.Widget<HSlider>("pack-size").Value=6;yield return 0;yield return 0;
        Must(V.F.Money==cash&&quoted==85.50m,"Vorschau der Rabattstaffel");Shot("discount");
        Hit("Einkauf berry");yield return 0;
        foreach(var frame in SettleAndCarry())yield return frame;
        Must(V.F.Money==cash-quoted&&V.F.Seeds["berry"]==6,"Gesamtpreis der Saat");
        Open("");yield return 0;
        GD.Print("OK Mengenwahl · sechs Portionen · 85,50 € nach 5 % Rabatt");
        Do(V.Area("sow",new(-8,0),new(2,0),"berry"));
        for(int n=0;n<3;n++){
            foreach(var t in V.F.Tiles){
                var p=V.By(t.Id)!.At;
                if(t.Weed)Do(V.Order("weed",p));
                if(!V.Game.Wet(t))Do(V.Order("water",p));
            }
            Day();
        }
        Do(V.Area("harvest",new(-8,0),new(2,0)));
        Must(V.Stock==6,"Fruchtmenge");
        var beforeBarrow=ValleyStore.Encode(V);
        decimal balance=V.F.Money;
        yield return 0;Hit("Handel");yield return 0;Hit("Schubkarre kaufen");yield return 0;
        Must(V.HasBarrow&&V.LoadLimit==24&&V.F.Money==balance-Valley.BarrowPrice,"Karre im Handel");
        Open("");World.Focus(WorldView.Locate(V.Home)+new Vector3(0,0,1),12);World.Pitch=.42f;World.Yaw=.28f;
        yield return 0;yield return 0;Shot("cottage");
        Hit("Handel");yield return 0;Hit("Charge berry "+V.S.Lots.First(l=>l.K=="berry").Q);yield return 0;
        Hit("Zum Markt bringen");V.Advance(4.5);
        Must(V.Player.Action=="carry"&&V.Selling,"Transport zum Dorf");
        World.Track(V.Player);World.Distance=5;World.Pitch=.39f;World.Yaw=1.18f;
        yield return 0;yield return 0;Shot("barrow");
        Drain();Must(V.F.Money>balance-Valley.BarrowPrice,"Erlös mit Schubkarre");
        GD.Print("OK SCHUBKARRE · Kauf im Handel · Beeren zum Markt · Übergabe");
        LoadWorld(ValleyStore.Decode(beforeBarrow));yield return 0;
        int q=V.S.Lots.GroupBy(x=>x.Q).OrderByDescending(x=>x.Count()).First().Key;
        World.Focus(new(4,0,3),22);World.Pitch=1.03f;World.Yaw=0;yield return 0;
        Hit("Betrieb   K");yield return 0;
        Hit("Hühnerstall planen   ·   96,00 €");yield return 0;
        Plot(7,3);yield return 0;Hit("Platzieren");yield return 0;
        int coop=V.S.Flocks.Single().Id;
        Hit("Stall öffnen");yield return 0;
        Hit("Henne kaufen");Drain();yield return 0;
        void Enter(int id){Open("info");Selected=id;}
        foreach(string action in new[]{"Hahn kaufen","Henne kaufen","Füttern","Tränke füllen"}){
            Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;
            if(action=="Füttern"){
                Hit("Vorrat kaufen");yield return 0;
                Ui.Widget<HSlider>("retail.count").Value=10;yield return 0;Hit("Auf die Liste");yield return 0;
                foreach(var frame in SettleAndCarry())yield return frame;
                Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;
            }
            Hit(action);Drain();yield return 0;
        }
        var flock=V.S.Flocks[0];Must(flock.Birds.Count==3&&flock.Feed==2&&flock.Water==2,"Stallversorgung");
        World.Focus(new(-6,0,5),23);World.Pitch=.91f;World.Yaw=0;yield return 0;
        Hit("Bauen");yield return 0;Hit("Einkochküche");yield return 0;
        Plot(-7,6);yield return 0;Hit("Platzieren");yield return 0;
        var kitchen=V.S.Workshops.Single();
        Hit("Küche öffnen");yield return 0;
        Hit("Kochen jam "+q);Drain();
        Must(V.Stock==4&&V.F.Kitchen.Single().Left==2,"Zutaten");
        Day();yield return 0;
        Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;
        Hit("Ei ausbrüten");Drain();yield return 0;
        Must(flock.Brood==3&&flock.Eggs.Count==1,"Brut");
        void Supply(){
            Do(V.Poultry(coop,"feed"));Do(V.Poultry(coop,"water"));Do(V.Poultry(coop,"care"));
        }
        Supply();Day();
        Enter(kitchen.Id);yield return 0;Hit("Küche öffnen");yield return 0;yield return 0;
        Shot("kitchen");
        Hit("Abholen "+kitchen.Batches.Single());Drain();
        Must(V.F.Amount("jam")==1,"Konfitüre");
        Supply();Day();Supply();Day();
        Must(flock.Birds.Count==4&&flock.Birds.Count(b=>!b.Adult)==1,"Küken");
        Supply();
        Enter(coop);yield return 0;Hit("Auslauf ansehen");yield return 0;yield return 0;
        Shot("birds");
        Hit("Betrieb   K");yield return 0;yield return 0;
        Shot("farm");
        Hit("Betreten "+coop);yield return 0;yield return 0;
        Shot("coop");
        Hit("Eier sammeln");Drain();yield return 0;
        Must(V.F.Amount("egg")>0&&flock.Eggs.Count==0,"Eier im Lager");
        Do(V.Build("stand",new(0,5)));
        var stall=V.S.Sites.Single(b=>b.Kind=="stand");
        Hit("Handel");yield return 0;Hit("Charge jam "+V.S.Lots.First(l=>l.K=="jam").Q);yield return 0;yield return 0;
        Must(!Ui.Named("Maximum"),"Mengenlimit des Verkaufs");Shot("goods");
        decimal before=V.F.Money;
        var stockCopy=ValleyStore.Encode(V);
        var priceField=Ui.Widget<LineEdit>("stand-price");
        priceField.Text="3,50";priceField.EmitSignal(LineEdit.SignalName.TextChanged,priceField.Text);
        yield return 0;yield return 0;
        Must(stockCopy.SequenceEqual(ValleyStore.Encode(V)),"Preisvorschau ohne Buchung");Shot("stand-price");
        Hit("Vor Ort verkaufen");Drain();yield return 0;
        Must(V.F.Money==before+3.50m,"Centpreis aus dem Eingabefeld");
        GD.Print("OK Hofpreis · 3,50 € über die Eingabe am eigenen Stand");
        LoadWorld(ValleyStore.Decode(stockCopy));yield return 0;
        Hit("Handel");yield return 0;Hit("Charge jam "+V.S.Lots.First(l=>l.K=="jam").Q);yield return 0;yield return 0;
        Hit("Vor Ort verkaufen");Drain();yield return 0;
        Must(V.F.Money>before&&V.F.Amount("jam")==0,"Verkauf am Stand");
        Hit("Handel");yield return 0;Hit("Mira buchen   ·   4 Wege heute   ·   18,00 €");yield return 0;
        Hit("Charge egg "+V.S.Lots.First(l=>l.K=="egg").Q);yield return 0;
        var offer2=V.Offer(V.Market.Id,"egg",V.S.Lots.First(l=>l.K=="egg").Q,6,true)!;
        Hit("Zum Markt bringen");V.Advance(.4);yield return 0;
        Must(World.Tracking(V.Helper)&&World.Look.DistanceTo(WorldView.Locate(V.Helper))<.01f,"Mira im Fokus");
        var saved=ValleyStore.Encode(V);
        LoadWorld(ValleyStore.Decode(saved));yield return 0;
        Hit("Folgen 1");yield return 0;
        Must(World.Tracking(V.Helper)&&V.Helper.Jobs[0].Tool=="load","Auftrag nach dem Laden verfolgen");
        Drain();
        Must(V.F.Log.Sales["egg"]==offer2.Units&&V.F.Log.Sales["jam"]==1,"Eierverkauf und Übernahme");
        Must(V.F.Money==before+V.F.Log.Income["Direktverkauf"]+V.F.Log.Income["Markt"]-18,"Getrennte Buchungen");
        World.Focus(WorldView.Locate(stall),29);World.Pitch=.77f;World.Yaw=-.48f;
        yield return 0;yield return 0;Shot("progress");
        GD.Print("OK BETRIEB · Stall, Nachzucht, Verarbeitung, Hofverkauf und Lieferweg durch Mira · Tag ",V.F.Day);
    }
}
