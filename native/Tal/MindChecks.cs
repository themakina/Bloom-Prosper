using Godot;
namespace Tal;
public partial class Main
{
    IEnumerable<int> MindChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");
        phase="Bloom Intelligence";
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");
        V.F.Bag["apple"][1]+=3;V.S.Lots.Add(new(V.F.Next++,"apple",1,3,V.F.Day,V.F.Day+Valley.ShelfLife("apple")-1));
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;
        Hit("Lokales Modell");yield return 0;
        Must(Ui.Widget<LineEdit>("model.name").Text=="qwen4-35b-a3b"&&!Ui.Widget<CheckButton>("model.enabled").ButtonPressed,"Lokal nur auf Wunsch");
        Choose("model.profile",2);yield return 0;
        Must(Ui.Widget<LineEdit>("model.name").Text=="gemma-4-e2b-it","Kleines Modell des Startskripts");
        Choose("model.profile",3);yield return 0;
        Must(Ui.Widget<LineEdit>("model.name").Text=="","Eigenes Modell");
        Choose("model.profile",1);yield return 0;
        Must(Ui.Widget<LineEdit>("model.name").Text=="gemma-4-12b-it","Modell wechseln");
        Hit("Bereiche");yield return 0;Choose("mind.mode",3);yield return 0;
        Must(V.Policy("market").Mode==Assistance.Decision,"Marktrecht");
        Hit("Zum Handel");yield return 0;Hit("Kundengebote");yield return 0;
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;
        var cash=V.F.Money;var wallet=V.S.People[who].Wallet;
        Hit("Verhandeln "+who);yield return 0;
        Hit("Zurück zu den Geboten");yield return 0;Must(V.Experience(who)==null,"Unverbindliche Auskunft");
        Hit("Verhandeln "+who);yield return 0;
        var edit=Ui.Widget<LineEdit>("talk.price");
        foreach(var text in new[]{"3,555","3,50"}){
            edit.Text=text;edit.EmitSignal(LineEdit.SignalName.TextChanged,text);yield return 0;
            Must(Ui.Named("Gegenangebot")==(text=="3,50"),"Preisvalidierung");
        }
        yield return 0;Hit("Lieferung zusagen");yield return 0;
        Must(V.F.Money==cash&&V.S.Intelligence?.Pending?.Actor==who,"Keine vorzeitige Buchung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();
        Must(V.F.Money==cash+3.50m&&V.S.People[who].Wallet==wallet-3.50m&&V.Experience(who)?.Sales==1,"Preis, Zahlung, Erinnerung");
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;
        Choose("memory.actor",who-2);yield return 0;Hit("Gespräche vergessen");yield return 0;Hit("Endgültig vergessen");yield return 0;
        Must(V.Experience(who)==null&&V.F.Money==cash+3.50m,"Vergessen ohne Rückbuchung");
        Hit("Tagesplanung");yield return 0;Hit("Dorfleben planen");yield return 0;
        Hit("Tagesplan übernehmen");yield return 0;Must(V.DayPlan!=null,"Dorfleben aktiviert");
        Hit("Pflegewege vergleichen");yield return 0;
        Hit("Zum Spielmenü");yield return 0;Open("");
        GD.Print("OK GESPRÄCH 3D · Geräteauswahl, Freigabe, Rückkehr, Gegenangebot, Lieferung, Laden unterwegs, Haushalt, selektives Vergessen");
    }
}
