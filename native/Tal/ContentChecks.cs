using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> ContentChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");
        phase="Hofatlas";
        LoadWorld(Valley.Create(263));yield return 0;
        var before=ValleyStore.Encode(V);
        Open("shop");yield return 0;
        Hit("Hofatlas");yield return 0;yield return 0;
        Must(Frozen&&Panel=="catalog","Katalog pausiert");
        Shot("apfel-sorten");Hit("Maschinen");yield return 0;
        Ui.Widget<HSlider>("atlas.energy").Value=190;yield return 0;yield return 0;
        Shot("geraetevergleich");Hit("Gerät geraet.mulch");yield return 0;
        Hit("‹   Verlauf");yield return 0;Hit("Gebinde");yield return 0;yield return 0;
        Must(!Ui.Named("Gebinde kaufen")&&before.SequenceEqual(ValleyStore.Encode(V)),"kein Kauf ohne Küche");
        Hit("Alle Kataloge");yield return 0;
        var field=Ui.Widget<LineEdit>("atlas.query");
        field.Text="Cox";field.EmitSignal(LineEdit.SignalName.TextChanged,"Cox");yield return 0;
        Hit("Eintrag sort.cox");yield return 0;Hit("Sorte planen");yield return 0;
        Must(Proposed(new(1,1)).Cultivar=="sort.cox"&&V.F.Money==32,"Planung");
        World.Focus(new(0,0,1),20);World.Pitch=.87f;World.Yaw=0;yield return 0;
        Choose("sapling",1);yield return 0;Plot(-4,1);yield return 0;yield return 0;
        Must(Anchor!=null&&Proposed(Anchor.Value).Cultivar=="sort.discovery","Vorschau");
        Shot("obstplan");Hit("Platzieren");Drain();yield return 0;
        Must(V.S.Trees.Count==1&&V.F.Money==12.05m,"Echte Pflanzung");
        // The second half explicitly supplies capital so the UI test can focus on the equipment.
        Open("");V.F.Money+=200;
        var result=V.Build("kitchen",new(4,3));Must(result.Ok,result.Message);
        int stove=V.S.Workshops.Single().Id;
        var tree=V.By(V.S.Trees.Single().Id)!;
        for(int i=0;i<18&&V.S.Trees[0].Fruit==0;i++){
            if(V.F.Weather!="rain"&&V.S.Trees[0].Moisture<4){Must(V.Order("water",tree.At).Ok,"Wasser");Drain();}
            Must(V.Finish().Ok,"Tagesabschluss");
        }
        yield return 0;yield return 0;Shot("obstgarten");
        Inspect(tree.Id,false);yield return 0;Hit("Pflücken");Drain();yield return 0;
        Must(V.F.Amount("apple")==3,"Ernte");
        Open("preserves");Selected=stove;yield return 0;
        yield return 0;
        var saved=ValleyStore.Encode(V);
        Hit("Sperre jam 1");yield return 0;Hit("Zutat prüfen");yield return 0;
        Must(Panel=="flora","Anbauhinweis für fehlende Beeren");
        Open("preserves");Selected=stove;yield return 0;Hit("Fisch");yield return 0;
        Hit("Sperre broth 1");yield return 0;Hit("Zutat prüfen");yield return 0;
        Must(Panel=="fishery","Dorfsee bei fehlendem Fisch");
        Open("preserves");Selected=stove;yield return 0;Hit("Apfelrezepte");yield return 0;
        Must(!Ui.Named("Kochen apfelmus 1"),"Kein Kochen ohne Gebinde");
        Hit("Sperre apfelmus 1");yield return 0;Hit("Rezeptgüte 2");yield return 0;
        Must(!Ui.HasAction("Rezept ansetzen")&&saved.SequenceEqual(ValleyStore.Encode(V)),"keine Wirkung ohne Glas");
        Hit("Zurück zum Herd");yield return 0;Hit("Rezept prüfen apfelmus");yield return 0;
        Hit("Gebinde prüfen");yield return 0;Must(Panel=="catalog","Zum richtigen Glas");
        Ui.Widget<HSlider>("pack.count").Value=6;yield return 0;yield return 0;Shot("glas-regal");
        Hit("Gebinde kaufen");yield return 0;
        foreach(var frame in SettleAndCarry("catalog"))yield return frame;
        Must(V.Packs.Paid==5.13m&&V.Packs.Stored==6,"Mengenrabatt");
        Hit("Zur Küche");yield return 0;yield return 0;Shot("obst-kueche");
        Hit("Rezept prüfen apfelmus");yield return 0;Hit("Rezeptgüte 0");yield return 0;
        Must(!Ui.HasAction("Rezept ansetzen"),"Falsche Güte");
        var beforeDetails=ValleyStore.Encode(V);
        Hit("Hofkasse");yield return 0;Hit("Zurück zum Rezept");yield return 0;
        Must(Selected==stove&&!Ui.HasAction("Rezept ansetzen"),"Fehlende Güte bleibt ausgewählt");
        Hit("Rezeptgüte 1");yield return 0;Hit("Wasserbuch");yield return 0;Hit("Zurück zum Rezept");yield return 0;
        Must(Selected==stove&&Ui.HasAction("Rezept ansetzen"),"Güte nach Wasserbuch");
        Hit("Zutat prüfen");yield return 0;
        Must(Panel=="freight"&&V.Packs.Stored==6,"Charge ohne Verbrauch");
        Hit("Zurück zum Rezept");yield return 0;
        Must(Selected==stove&&beforeDetails.SequenceEqual(ValleyStore.Encode(V)),"Küche nach Chargenansicht");
        GD.Print("OK REZEPTRÜCKWEG 3D · gewählte Küche und Güte nach Hofkasse, Wasserbuch und Chargen");
        Hit("Rezept ansetzen");Drain();yield return 0;
        GD.Print("OK REZEPT 3D · fehlendes Glas, richtige Güte, Charge, Hofatlas und Kochauftrag");
        Must(V.Packs.Stored==5&&V.F.Amount("apple")==1&&V.F.Kitchen.Single().K=="apfelmus","Zutaten");
        Must(V.Finish().Ok,"Küchennacht");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Open("preserves");Selected=stove;yield return 0;Hit("Abholen "+V.F.Kitchen.Single().Id);Drain();yield return 0;
        Must(V.F.Amount("apfelmus")==1&&V.Packs.Stored==5,"Laden und Abholung");
        Open("");GD.Print("OK HOFATLAS · Suche, Gerätevergleich, Sortenwahl, 3D-Auftrag, Ernte, fehlendes Glas, 6 × Rabatt, Küche, Laden und Abholung");
    }
}
