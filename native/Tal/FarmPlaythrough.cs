using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    void EarnGarden(){  // ↳ Definiert die Aktion EarnGarden
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Do
        void Day(){Must(V.Finish().Ok,"Tagesabschluss");}  // ↳ Definiert die lokale Funktion Day
        Do(V.Area("hoe",new(-8,0),new(2,0)));  // ↳ Ruft Do auf
        for(int i=0;i<80;i++){  // ↳ Wiederholt den Schritt, solange i<80
            foreach(var b in V.F.Tiles.Where(b=>b.Ready))Do(V.Order("harvest",V.By(b.Id)!.At));  // ↳ Verarbeitet jedes b aus V.F.Tiles.Where(b=>b.Ready)
            foreach(var group in V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()){  // ↳ Verarbeitet jedes group aus V.S.Lots.GroupBy(l=>(l.K,l.Q)).ToList()
                var offer=V.Offer(V.Market.Id,group.Key.K,group.Key.Q,6);  // ↳ Initialisiert offer mit V.Offer(V.Market.Id,group.Key.K,group.Key…
                if(offer!=null)Do(V.Ship(offer));  // ↳ Ruft Do mit V.Ship(offer) auf, falls offer!=null
            }  // ↳ Ende von Schleife über V.S.Lots.GroupBy(l=>(l.K,l.Q…
            if(V.F.Money>=555&&V.Stock==0&&V.F.Tiles.All(t=>t.Crop==""))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls V.F.Money>=555&&V.Stock==0&&V.F.Tiles…
            foreach(var b in V.F.Tiles){  // ↳ Verarbeitet jedes b aus V.F.Tiles
                Cell at=V.By(b.Id)!.At;  // ↳ Initialisiert at mit V.By(b.Id)!.At
                if(b.Weed)Do(V.Order("weed",at));  // ↳ Ruft Do mit V.Order("weed",at) auf, falls b.Weed
                if(b.Crop==""){  // ↳ Führt den Zweig aus, wenn b.Crop==""
                    if(V.F.Seeds["radish"]==0)Do(V.Buy("radish"));  // ↳ Ruft Do mit V.Buy("radish") auf, falls V.F.Seeds["radish"]==0
                    Do(V.Order("sow",at,"radish"));  // ↳ Ruft Do auf
                }  // ↳ Ende von Bedingung b.Crop==""
                if(!V.Game.Wet(b))Do(V.Order("water",at));  // ↳ Ruft Do mit V.Order("water",at) auf, falls !V.Game.Wet(b)
            }  // ↳ Ende von Schleife über V.F.Tiles
            Day();  // ↳ Ruft Day auf
        }  // ↳ Ende von Zählschleife
        Must(V.F.Money>=555,"Fortschritt aus Handarbeit");  // ↳ Prüft „Fortschritt aus Handarbeit“
    }  // ↳ Ende von EarnGarden
    // This part has its own in-memory farm. Slot 3 of the original restart test
    // remains untouched. All income comes from sales at displayed prices.
    IEnumerable<int> NewFarmChecks(){  // ↳ Definiert NewFarmChecks mit Rückgabetyp IEnumerable<int>
        phase="Ausbau aus Gartenarbeit";  // ↳ Setzt phase auf "Ausbau aus Gartenarbeit"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Do
        void Day(){Must(V.Finish().Ok,"Tagesabschluss");}  // ↳ Definiert die lokale Funktion Day
        EarnGarden();  // ↳ Ruft EarnGarden auf
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        GD.Print("OK GARTEN · Tag ",V.F.Day," · ",cash," € aus dem manuellen Spielbeginn");  // ↳ Gibt „OK GARTEN · Tag “ aus
        // Choose expansion as an alternative to spending the same money on the coop.
        var checkpoint=ValleyStore.Encode(V);  // ↳ Initialisiert checkpoint mit ValleyStore.Encode(V)
        int home=V.Home.Id,well=V.Well.Id,sites=V.S.Sites.Count;  // ↳ Legt home, well, sites vom Typ int an
        var extra=V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).OrderBy(p=>p.Price).First();  // ↳ Initialisiert extra mit V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent…
        Hit("Betrieb   K");yield return 0;  // ↳ Löst „Betrieb  K“ im Test aus
        Hit("Hof erweitern");yield return 0;  // ↳ Löst „Hof erweitern“ im Test aus
        Must(Panel=="land"&&Tool=="land"&&Overlay=="land","Erweiterungsmodus");  // ↳ Prüft „Erweiterungsmodus“
        Cell here=new(extra.Key.X*24,extra.Key.Z*24);  // ↳ Initialisiert here mit eine neue Instanz mit (extra.Key.X*24,extra.Key.Z*24)
        Plot(here.X,here.Z);yield return 0;yield return 0;  // ↳ Ruft Plot auf
        Shot("expand");  // ↳ Ruft Shot mit "expand" auf
        Hit($"Grundstück kaufen   ·   {Euro.Show(extra.Price)}");yield return 0;yield return 0;Shot("joined");  // ↳ Ruft Hit auf
        Must(V.S.Land.Count(p=>p.Owner==0)==2&&V.F.Money==cash-extra.Price&&V.Home.Id==home&&  // ↳ Prüft „Kauf erweitert denselben Hof“
          V.Well.Id==well&&V.S.Sites.Count==sites&&V.S.Name=="Mila","Kauf erweitert denselben Hof");  // ↳ Verknüpft die Teilausdrücke mit ==
        Must(!Ui.Named($"Grundstück kaufen   ·   {Euro.Show(extra.Price)}"),"Kein erneuter Kauf");  // ↳ Prüft „Kein erneuter Kauf“
        // The next parcel costs half its base price more, and the planner shows that price (BP-010).
        if(V.S.Land.Where(p=>p.Owner==-1&&V.Adjacent(p)).OrderBy(p=>p.Price).FirstOrDefault() is {} next){  // ↳ Führt den Zweig aus, wenn V.S.Land.Where(p=>p.Owner==-1&&V…
            Plot(next.Key.X*24,next.Key.Z*24);yield return 0;yield return 0;  // ↳ Ruft Plot auf
            Must(V.LandPrice(next)==Euro.Round(next.Price*1.5m)&&Ui.Shows($"Grundstück kaufen   ·   {Euro.Show(V.LandPrice(next))}"),  // ↳ Prüft „Zweiter Zukauf mit Aufschlag im Planer“
                "Zweiter Zukauf mit Aufschlag im Planer");  // ↳ Übergibt "Zweiter Zukauf mit Aufschlag im Planer"
            GD.Print($"OK LANDPREIS · zweiter Zukauf {Euro.Show(V.LandPrice(next))} statt {Euro.Show(next.Price)} · Preis und Grund im Planer");  // ↳ Gibt $"OK LANDPREIS · zweiter Zukauf… aus
        }  // ↳ Ende von Bedingung V.S.Land.Where(p=>p.Owner==-1&&V…
        // Ohne freie Fläche endet „Hof erweitern“ rund 30 Punkte unter seinem Hinweis. Die Probe gibt dafür jede freie Fläche dem Hof,
        // ohne Buchung. LoadWorld stellt den Stand danach wieder her. Die Regel „Leerer Fensterboden“ prüft das Fenster zusätzlich (BP-105.05).
        for(int i=0;i<V.S.Land.Count;i++)if(V.S.Land[i].Owner==-1)V.S.Land[i]=V.S.Land[i] with {Owner=0};  // ↳ Das Dorf bleibt Gemeindeland.
        yield return 0;yield return 0;  // ↳ Das Fenster zeichnet den Hinweis statt der Angebote.
        float floorGap=Ui.PaneGap;  // ↳ Leere Fläche unter dem Hinweis.
        Must(Panel=="land"&&floorGap is >0 and <=60,$"Hof erweitern ohne freie Fläche endet unter dem Hinweis · {floorGap:0} Punkte");  // ↳ Früher rund 210 Punkte.
        GD.Print($"OK HOF · 576 → 1152 m² · gleiche Unterkunft, gleicher Brunnen, gemeinsames Guthaben · ohne freie Fläche endet „Hof erweitern“ {floorGap:0} Punkte unter dem Hinweis");  // ↳ Gibt "OK HOF · 576 → 1152 m² ·… aus
        LoadWorld(ValleyStore.Decode(checkpoint));yield return 0;  // ↳ Ruft LoadWorld auf
        // Grow three or more berries of equal grade. No money or produce is injected.
        Hit("Handel");yield return 0;  // ↳ Löst „Handel“ im Test aus
        decimal quoted=V.Game.PurchasePrice("berry",6);  // ↳ Initialisiert quoted mit V.Game.PurchasePrice("berry",6)
        Ui.Widget<HSlider>("pack-size").Value=6;yield return 0;yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("pack-size"… auf 6
        Must(V.F.Money==cash&&quoted==85.50m,"Vorschau der Rabattstaffel");Shot("discount");  // ↳ Prüft „Vorschau der Rabattstaffel“
        Hit("Einkauf berry");yield return 0;  // ↳ Löst „Einkauf berry“ im Test aus
        foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry()
        Must(V.F.Money==cash-quoted&&V.F.Seeds["berry"]==6,"Gesamtpreis der Saat");  // ↳ Prüft „Gesamtpreis der Saat“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK Mengenwahl · sechs Portionen · 85,50 € nach 5 % Rabatt");  // ↳ Gibt „OK Mengenwahl · sechs Portionen · 85,50 € nach 5 % Rabatt“ aus
        Do(V.Area("sow",new(-8,0),new(2,0),"berry"));  // ↳ Ruft Do auf
        for(int n=0;n<3;n++){  // ↳ Wiederholt den Schritt, solange n<3
            foreach(var t in V.F.Tiles){  // ↳ Verarbeitet jedes t aus V.F.Tiles
                var p=V.By(t.Id)!.At;  // ↳ Initialisiert p mit V.By(t.Id)!.At
                if(t.Weed)Do(V.Order("weed",p));  // ↳ Ruft Do mit V.Order("weed",p) auf, falls t.Weed
                if(!V.Game.Wet(t))Do(V.Order("water",p));  // ↳ Ruft Do mit V.Order("water",p) auf, falls !V.Game.Wet(t)
            }  // ↳ Ende von Schleife über V.F.Tiles
            Day();  // ↳ Ruft Day auf
        }  // ↳ Ende von Zählschleife
        Do(V.Area("harvest",new(-8,0),new(2,0)));  // ↳ Ruft Do auf
        Must(V.Stock==6,"Fruchtmenge");  // ↳ Prüft „Fruchtmenge“
        var beforeBarrow=ValleyStore.Encode(V);  // ↳ Initialisiert beforeBarrow mit ValleyStore.Encode(V)
        decimal balance=V.F.Money;  // ↳ Initialisiert balance mit V.F.Money
        yield return 0;Hit("Handel");yield return 0;Hit("Schubkarre kaufen");yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(V.HasBarrow&&V.LoadLimit==24&&V.F.Money==balance-Valley.BarrowPrice,"Karre im Handel");  // ↳ Prüft „Karre im Handel“
        Open("");World.Focus(WorldView.Locate(V.Home)+new Vector3(0,0,1),12);World.Pitch=.42f;World.Yaw=.28f;  // ↳ Ruft Open mit "" auf
        yield return 0;yield return 0;Shot("cottage");  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Handel");yield return 0;Hit("Charge berry "+V.S.Lots.First(l=>l.K=="berry").Q);yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Zum Markt bringen");V.Advance(4.5);  // ↳ Löst „Zum Markt bringen“ im Test aus
        Must(V.Player.Action=="carry"&&V.Selling,"Transport zum Dorf");  // ↳ Prüft „Transport zum Dorf“
        World.Track(V.Player);World.Distance=5;World.Pitch=.39f;World.Yaw=1.18f;  // ↳ Ruft World.Track mit V.Player auf
        yield return 0;yield return 0;Shot("barrow");  // ↳ Gibt 0 als nächsten Wert aus
        Drain();Must(V.F.Money>balance-Valley.BarrowPrice,"Erlös mit Schubkarre");  // ↳ Ruft Drain auf
        GD.Print("OK SCHUBKARRE · Kauf im Handel · Beeren zum Markt · Übergabe");  // ↳ Gibt "OK SCHUBKARRE · Kauf im Handel… aus
        LoadWorld(ValleyStore.Decode(beforeBarrow));yield return 0;  // ↳ Ruft LoadWorld auf
        int q=V.S.Lots.GroupBy(x=>x.Q).OrderByDescending(x=>x.Count()).First().Key;  // ↳ Initialisiert q mit V.S.Lots.GroupBy(x=>x.Q).OrderByDescending…
        World.Focus(new(4,0,3),22);World.Pitch=1.03f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Betrieb   K");yield return 0;  // ↳ Löst „Betrieb  K“ im Test aus
        Hit("Hühnerstall planen   ·   96,00 €");yield return 0;  // ↳ Löst „Hühnerstall planen  ·  96,00 €“ im Test aus
        Plot(7,3);yield return 0;Hit("Platzieren");yield return 0;  // ↳ Ruft Plot auf
        int coop=V.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit V.S.Flocks.Single().Id
        Hit("Stall öffnen");yield return 0;  // ↳ Löst „Stall öffnen“ im Test aus
        Hit("Henne kaufen");Drain();yield return 0;  // ↳ Löst „Henne kaufen“ im Test aus
        void Enter(int id){Open("info");Selected=id;}  // ↳ Definiert die lokale Funktion Enter
        foreach(string action in new[]{"Hahn kaufen","Henne kaufen","Füttern","Tränke füllen"}){  // ↳ Verarbeitet jedes action aus new[]{"Hahn kaufen","Henne kaufen"…
            Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Ruft Enter mit coop auf
            if(action=="Füttern"){  // ↳ Führt den Zweig aus, wenn action=="Füttern"
                Hit("Vorrat kaufen");yield return 0;  // ↳ Löst „Vorrat kaufen“ im Test aus
                Ui.Widget<HSlider>("retail.count").Value=10;yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Setzt Ui.Widget<HSlider>("retail… auf 10
                foreach(var frame in SettleAndCarry())yield return frame;  // ↳ Verarbeitet jedes frame aus SettleAndCarry()
                Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Ruft Enter mit coop auf
            }  // ↳ Ende von Bedingung action=="Füttern"
            Hit(action);Drain();yield return 0;  // ↳ Ruft Hit mit action auf
        }  // ↳ Ende von Schleife über new[]{"Hahn kaufen","Henne…
        var flock=V.S.Flocks[0];Must(flock.Birds.Count==3&&flock.Feed==2&&flock.Water==2,"Stallversorgung");  // ↳ Initialisiert flock mit V.S.Flocks[0]
        World.Focus(new(-6,0,5),23);World.Pitch=.91f;World.Yaw=0;yield return 0;  // ↳ Ruft World.Focus auf
        Hit("Bauen");yield return 0;Hit("Einkochküche");yield return 0;  // ↳ Löst „Bauen“ im Test aus
        Plot(-7,6);yield return 0;Hit("Platzieren");yield return 0;  // ↳ Ruft Plot auf
        var kitchen=V.S.Workshops.Single();  // ↳ Initialisiert kitchen mit den eindeutigen Treffer aus V.S.Workshops
        Hit("Küche öffnen");yield return 0;  // ↳ Löst „Küche öffnen“ im Test aus
        Hit("Kochen jam "+q);Drain();  // ↳ Ruft Hit mit "Kochen jam "+q auf
        Must(V.Stock==4&&V.F.Kitchen.Single().Left==2,"Zutaten");  // ↳ Prüft „Zutaten“
        Day();yield return 0;  // ↳ Ruft Day auf
        Enter(coop);yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Ruft Enter mit coop auf
        Hit("Ei ausbrüten");Drain();yield return 0;  // ↳ Löst „Ei ausbrüten“ im Test aus
        Must(flock.Brood==3&&flock.Eggs.Count==1,"Brut");  // ↳ Prüft „Brut“
        void Supply(){  // ↳ Definiert die lokale Funktion Supply
            Do(V.Poultry(coop,"feed"));Do(V.Poultry(coop,"water"));Do(V.Poultry(coop,"care"));  // ↳ Ruft Do mit V.Poultry(coop,"feed") auf
        }  // ↳ Ende von Supply
        Supply();Day();  // ↳ Ruft Supply auf
        Enter(kitchen.Id);yield return 0;Hit("Küche öffnen");yield return 0;yield return 0;  // ↳ Ruft Enter mit kitchen.Id auf
        Shot("kitchen");  // ↳ Ruft Shot mit "kitchen" auf
        Hit("Abholen "+kitchen.Batches.Single());Drain();  // ↳ Ruft Hit auf
        Must(V.F.Amount("jam")==1,"Konfitüre");  // ↳ Prüft „Konfitüre“
        Supply();Day();Supply();Day();  // ↳ Ruft Supply auf
        Must(flock.Birds.Count==4&&flock.Birds.Count(b=>!b.Adult)==1,"Küken");  // ↳ Prüft „Küken“
        Supply();  // ↳ Ruft Supply auf
        Enter(coop);yield return 0;Hit("Auslauf ansehen");yield return 0;yield return 0;  // ↳ Ruft Enter mit coop auf
        Shot("birds");  // ↳ Ruft Shot mit "birds" auf
        Hit("Betrieb   K");yield return 0;yield return 0;  // ↳ Löst „Betrieb  K“ im Test aus
        Shot("farm");  // ↳ Ruft Shot mit "farm" auf
        Hit("Betreten "+coop);yield return 0;yield return 0;  // ↳ Ruft Hit mit "Betreten "+coop auf
        Shot("coop");  // ↳ Ruft Shot mit "coop" auf
        Hit("Eier sammeln");Drain();yield return 0;  // ↳ Löst „Eier sammeln“ im Test aus
        Must(V.F.Amount("egg")>0&&flock.Eggs.Count==0,"Eier im Lager");  // ↳ Prüft „Eier im Lager“
        Do(V.Build("stand",new(0,5)));  // ↳ Ruft Do auf
        var stall=V.S.Sites.Single(b=>b.Kind=="stand");  // ↳ Initialisiert stall mit den eindeutigen Treffer aus V.S.Sites
        Hit("Handel");yield return 0;Hit("Charge jam "+V.S.Lots.First(l=>l.K=="jam").Q);yield return 0;yield return 0;  // ↳ Löst „Handel“ im Test aus
        Must(!Ui.Named("Maximum"),"Mengenlimit des Verkaufs");Shot("goods");  // ↳ Prüft „Mengenlimit des Verkaufs“
        decimal before=V.F.Money;  // ↳ Initialisiert before mit V.F.Money
        var stockCopy=ValleyStore.Encode(V);  // ↳ Initialisiert stockCopy mit ValleyStore.Encode(V)
        var priceField=Ui.Widget<LineEdit>("stand-price");  // ↳ Initialisiert priceField mit Ui.Widget<LineEdit>("stand-price")
        priceField.Text="3,50";priceField.EmitSignal(LineEdit.SignalName.TextChanged,priceField.Text);  // ↳ Setzt priceField.Text auf "3,50"
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(stockCopy.SequenceEqual(ValleyStore.Encode(V)),"Preisvorschau ohne Buchung");Shot("stand-price");  // ↳ Prüft „Preisvorschau ohne Buchung“
        Hit("Vor Ort verkaufen");Drain();yield return 0;  // ↳ Löst „Vor Ort verkaufen“ im Test aus
        Must(V.F.Money==before+3.50m,"Centpreis aus dem Eingabefeld");  // ↳ Prüft „Centpreis aus dem Eingabefeld“
        GD.Print("OK Hofpreis · 3,50 € über die Eingabe am eigenen Stand");  // ↳ Gibt „OK Hofpreis · 3,50 € über die Eingabe am eigenen Stand“ aus
        LoadWorld(ValleyStore.Decode(stockCopy));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Handel");yield return 0;Hit("Charge jam "+V.S.Lots.First(l=>l.K=="jam").Q);yield return 0;yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Vor Ort verkaufen");Drain();yield return 0;  // ↳ Löst „Vor Ort verkaufen“ im Test aus
        Must(V.F.Money>before&&V.F.Amount("jam")==0,"Verkauf am Stand");  // ↳ Prüft „Verkauf am Stand“
        Hit("Handel");yield return 0;Hit("Mira buchen   ·   4 Wege heute   ·   18,00 €");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Hit("Charge egg "+V.S.Lots.First(l=>l.K=="egg").Q);yield return 0;  // ↳ Ruft Hit auf
        var offer2=V.Offer(V.Market.Id,"egg",V.S.Lots.First(l=>l.K=="egg").Q,6,true)!;  // ↳ Initialisiert offer2 mit V.Offer(V.Market.Id,"egg",V.S.Lots.First(l…
        Hit("Zum Markt bringen");V.Advance(.4);yield return 0;  // ↳ Löst „Zum Markt bringen“ im Test aus
        Must(World.Tracking(V.Helper)&&World.Look.DistanceTo(WorldView.Locate(V.Helper))<.01f,"Mira im Fokus");  // ↳ Prüft „Mira im Fokus“
        var saved=ValleyStore.Encode(V);  // ↳ Initialisiert saved mit ValleyStore.Encode(V)
        LoadWorld(ValleyStore.Decode(saved));yield return 0;  // ↳ Ruft LoadWorld auf
        Hit("Folgen 1");yield return 0;  // ↳ Löst „Folgen 1“ im Test aus
        Must(World.Tracking(V.Helper)&&V.Helper.Jobs[0].Tool=="load","Auftrag nach dem Laden verfolgen");  // ↳ Prüft „Auftrag nach dem Laden verfolgen“
        Drain();  // ↳ Ruft Drain auf
        Must(V.F.Log.Sales["egg"]==offer2.Units&&V.F.Log.Sales["jam"]==1,"Eierverkauf und Übernahme");  // ↳ Prüft „Eierverkauf und Übernahme“
        Must(V.F.Money==before+V.F.Log.Income["Direktverkauf"]+V.F.Log.Income["Markt"]-18,"Getrennte Buchungen");  // ↳ Prüft „Getrennte Buchungen“
        World.Focus(WorldView.Locate(stall),29);World.Pitch=.77f;World.Yaw=-.48f;  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;Shot("progress");  // ↳ Gibt 0 als nächsten Wert aus
        GD.Print("OK BETRIEB · Stall, Nachzucht, Verarbeitung, Hofverkauf und Lieferweg durch Mira · Tag ",V.F.Day);  // ↳ Gibt "OK BETRIEB · Stall, Nachzucht,… aus
    }  // ↳ Ende von NewFarmChecks
}  // ↳ Ende von Main
