using Godot;
namespace Tal;

public partial class Main
{
    void TypeAmount(string id,string text){
        var box=Ui.Widget<LineEdit>(id+".number");
        Must(box.IsVisibleInTree(),"Eingabe nicht sichtbar: "+id);
        box.GrabFocus();box.Text=text;
        box.EmitSignal(LineEdit.SignalName.TextChanged,text);
    }

    IEnumerable<int> QualityChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");
        phase="Feindosis";
        LoadWorld(Valley.Create(263));yield return 0;
        Cell c=new(7,4);
        Must(V.Order("hoe",c).Ok,"Beet");Drain();
        Must(V.Order("sow",c,"radish").Ok,"Saat");Drain();yield return 0;
        Hit("Gießen");yield return 0;Hit("Liter je Beet");yield return 0;
        TypeAmount("water.litres","1,741");yield return 0;
        Use(c,c);Must(!V.Busy,"Falsche Genauigkeit");
        TypeAmount("water.litres","1.6");yield return 0;
        Ui.DismissEdit();Hit("water.litres.plus");yield return 0;
        Must(IrrigationLitres==1.7m&&V.S.Water.Total==0,"Zehntel literweise");
        Use(c,c);yield return 0;
        Must(V.Player.Jobs.Single().DoseLitres==1.7m,"Weltauftrag");
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;
        Hit("Gießmenge");yield return 0;
        TypeAmount("route.litres","1,8");yield return 0;
        Must(Ui.HasAction("Übernehmen"),"Entwurf");
        TypeAmount("route.litres","12");yield return 0;
        Must(!Ui.HasAction("Übernehmen")&&V.Player.Jobs.Single().DoseLitres==1.7m,"Ungültiger Entwurf");
        TypeAmount("route.litres","2,3");yield return 0;
        Hit("Übernehmen");yield return 0;Open("");Drain();
        Must(V.S.Water.Total==2.3m&&V.F.Tiles.Single().Soil.Moisture==23,"Übernahme und Ausführung");
        yield return 0;
        Hit("Gießen");yield return 0;Hit("Exakt bis Bedarf");yield return 0;
        Use(c,c);Drain();
        Must(V.S.Water.Total==4.5m&&V.F.Tiles.Single().Soil.Moisture==45,"Automatische Restgabe");
        GD.Print("OK DOSIERUNG · 1.6 + 0,1 · Grenzwert · Entwurf · 2,3 + 2,2 l · Weltauftrag");
        Open("");yield return 0;
        foreach(var frame in CreditChecks())yield return frame;
        foreach(var frame in InspectionChecks())yield return frame;
        foreach(var frame in JourneyChecks())yield return frame;
        foreach(var frame in MixtureChecks())yield return frame;
        foreach(var frame in WellDeliveryChecks())yield return frame;
        foreach(var frame in FieldChecks())yield return frame;
        foreach(var frame in ShopChecks())yield return frame;
        foreach(var frame in HallChecks())yield return frame;
    }
    IEnumerable<int> FieldChecks(){
        phase="Beetvergleich";
        LoadWorld(Valley.Create(263));yield return 0;
        var a=new Cell(0,0);var b=new Cell(3,0);
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;
        Must(!Ui.HasAction("Beobachtung starten")&&Ui.HasAction("Saatgut wählen"),"Hilfe vor der ersten Saat");
        Open("");
        foreach(var cell in new[]{a,b}){
            Must(V.Order("hoe",cell).Ok,"Beet");Drain();
            Must(V.Order("sow",cell,"radish").Ok,"Saat");Drain();
        }
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;
        Choose("trial.topic",1);yield return 0;
        Hit("Beobachtung starten");yield return 0;
        Must(V.Diary.Trials!.Runs.Single().Question==TrialQuestion.Spacing,"Versuchsfrage");
        var pair=V.Diary.Trials.Runs.Single();
        World.Display(V,0,true);
        Must(World.HasMarker(pair.A.Id,'A')&&World.HasMarker(pair.B.Id,'B'),"Zwei Versuchsmarken");
        var before=ValleyStore.Encode(V);
        Hit("Beide auf Karte");yield return 0;
        Must(Overlay=="trial"&&Tool=="look"&&before.SequenceEqual(ValleyStore.Encode(V)),"Karte ohne Buchung");
        Hit("Zum Vergleich");yield return 0;Hit("Zum Beet B");yield return 0;
        Hit("Versuch öffnen");yield return 0;Hit("Zum Beet B");yield return 0;
        Hit("Ausblenden");yield return 0;
        Must(Panel=="info","Sprung zum beobachteten Beet");Open("");
        foreach(var cell in new[]{a,b}){Must(V.Irrigate(cell,cell,10).Ok,"Gießwasser");Drain();}
        Must(V.Finish().Ok&&V.Finish().Ok&&V.Order("harvest",a).Ok,"Referenzernte");Drain();
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        var trial=V.Diary.Trials!.Runs.Single();
        World.Display(V,0,true);
        Must(!World.HasMarker(trial.A.Id,'A')&&World.HasMarker(trial.B.Id,'B'),"Nur zweites Versuchsschild");
        Must(trial.Running&&trial.A.Harvest!=null&&trial.B.Harvest==null,"Zwischenstand mit halber Ernte");
        Must(V.Order("harvest",b).Ok,"Vergleichsernte");Drain();
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;
        World.Display(V,0,true);
        Must(!World.HasMarker(trial.B.Id,'B'),"Kennzeichnung nach der Ernte entfernen");
        Must(trial.Completed&&!trial.Running&&trial.A.Water==10&&trial.B.Water==10,"Messwerte nach Laden");
        var result=ValleyStore.Encode(V);
        Hit("Kosten vergleichen");yield return 0;
        Must(Ui.HasAction("Zum Ergebnis")&&result.SequenceEqual(ValleyStore.Encode(V)),"Kostenvergleich ohne Buchung");
        Hit("Zum Ergebnis");yield return 0;
        Hit("Chargenlager");yield return 0;
        Must(Panel=="freight"&&V.F.Money==32&&V.S.Lots.Count==2,"Ernte ohne Verkauf");
        GD.Print("OK VERSUCHSKARTE · zwei 3D-Schilder → Doppelansicht → Inspektor → eine Marke nach Laden → keine nach der Ernte");
        GD.Print("OK BEETVERGLEICH · Einstieg ohne Beete → Aussaat → Versuchsfrage → Beet B → erste Ernte → Laden → zweite Ernte → Kostenvergleich → zwei Chargen, 32,00 €");
    }
    IEnumerable<int> WellDeliveryChecks(){
        phase="Wasserlieferung";
        var farm=Valley.Create(263);
        farm.F.Money=200;
        Must(farm.SetDryRule(3).Ok,"Trockenstufe");
        for(int i=0;i<9;i++){
            farm.F.Forecast="sun";
            Must(farm.Finish().Ok,"Tagesabschluss");
        }
        LoadWorld(farm);yield return 0;
        Hit("Info 2");yield return 0;
        Hit("Wasserlieferung");yield return 0;
        var before=ValleyStore.Encode(V);
        decimal cash=V.F.Money,well=V.S.Water.Well;
        TypeAmount("well.delivery","2,5");yield return 0;
        Must(!Ui.HasAction("Lieferung prüfen"),"Nur ganze Lieferliter");
        TypeAmount("well.delivery","2");yield return 0;
        Hit("Lieferung prüfen");yield return 0;
        Hit("Lieferung abbrechen");yield return 0;
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Absage verändert Hof");
        Hit("Lieferung prüfen");yield return 0;
        Hit("Lieferung bestätigen");yield return 0;
        Must(V.S.Water.Well==well+2&&V.F.Money==cash-.90m&&V.S.Dry!.Bought==2,"Lieferung einmalig gebucht");
        Hit("Zum Wasserbuch");yield return 0;
        Must(Ui.HasAction("Wasserbilanz beginnen"),"Bilanz bleibt freiwillig");
        Open("");yield return 0;
        GD.Print("OK BRUNNENLIEFERUNG · Info am Brunnen, Dezimalgrenze, Prüfung, Abbruch, 2 l für 0,90 €, Rückkehr ohne Aktivierung der Wasserbilanz");
    }

    IEnumerable<int> MixtureChecks(){
        phase="Wasserbuch";
        LoadWorld(Valley.Create(263));yield return 0;
        var start=ValleyStore.Encode(V);
        Hit("Info 2");yield return 0;
        Hit("Wasserbuch");yield return 0;
        Must(ValleyStore.Encode(V).SequenceEqual(start),"Wasserbuch nur ansehen");
        Hit("Wasserbilanz beginnen");yield return 0;
        var money=V.F.Money;
        Ui.Widget<CheckButton>("blend.filter").ButtonPressed=true;yield return 0;
        TypeAmount("blend.well","4,51");yield return 0;
        Must(!Ui.HasAction("Mischung beauftragen"),"Keine Drittstelle");
        TypeAmount("blend.well","4.5");yield return 0;
        TypeAmount("blend.tank","2,1");yield return 0;
        Must(!Ui.HasAction("Mischung beauftragen"),"Tonne fehlt");
        TypeAmount("blend.tank","0");yield return 0;
        Hit("Merken");yield return 0;Hit("Zurücksetzen");yield return 0;
        Hit("Mein Profil");yield return 0;
        Must(V.S.Water.Quality?.Favourite==new WaterRecipe(4.5m,0,true)&&V.F.Money==money&&V.S.Water.Can==0,"Profil ohne Buchung");
        Hit("Mischung beauftragen");yield return 0;
        Must(Panel=="jobs"&&V.Player.Jobs.Single().Tool=="purify"&&V.F.Money==money,"Weg zum Brunnen");
        V.Advance(.4);
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));
        void Pose(string key){
            for(int i=0;i<1000&&V.Player.Action!=key;i++)V.Advance(.05);
            Must(V.Player.Action==key,"Arbeit am Ziel "+key);
            V.Advance(.9);World.Display(V,0,true);
        }
        Pose("purify");
        Must(World.Actor(V.Player).FillingCan&&V.S.Water.Can==0&&V.F.Money==money,"Kanne vor der Übergabe");
        Drain();yield return 0;
        Must(V.S.Water.Can==4.5m&&V.S.Water.Well==63&&V.F.Money==money-.79m,"Dienstleistung");
        Hit("Gießen");yield return 0;Hit("Wasserbuch");yield return 0;
        Hit("Proben");yield return 0;Choose("probe.place",1);yield return 0;
        Ui.Widget<CheckButton>("probe.lab").ButtonPressed=true;yield return 0;
        Hit("Wasserprobe nehmen");Pose("water_sample");
        Must(World.Actor(V.Player).HandlingSample&&V.S.Water.Quality!.Samples.Count==0,"Probe erst nach der Entnahme");
        Drain();yield return 0;
        Must(V.S.Water.Quality!.Samples.Single().Lab&&V.F.Money==money-2.74m&&V.S.Water.Can==4.4m,"Laborgebühr und Probe");
        Open("");var c=new Cell(0,0);
        Must(V.Order("hoe",c).Ok,"Beet");Drain();
        Must(V.Order("sow",c,"radish").Ok,"Saat");Drain();
        Must(V.Irrigate(c,c,4.4m).Ok,"Mischwasser");Drain();
        Inspect(V.At(c)!.Id,true);yield return 0;Hit("Bodenbilanz");yield return 0;
        decimal root=V.S.Water.Quality!.Root[V.At(c)!.Id];
        Hit("Salzkarte");yield return 0;
        Hit("Salzfilter");yield return 0;
        Must(Overlay=="salt"&&Tool=="look"&&V.S.Water.Quality.Root[V.At(c)!.Id]==root,"Kartenfilter ohne Wirkung auf die Bilanz");
        Hit("Wasserbuch");yield return 0;
        Hit("Salzbeet "+V.At(c)!.Id);yield return 0;
        Must(Panel=="info"&&V.S.Water.Quality!.Root[V.At(c)!.Id]==.484m,"Rücksprung mit Salzfracht");
        Hit("Bodenbilanz");yield return 0;Hit("Bilanz");yield return 0;Hit("Proben");yield return 0;
        Open("");yield return 0;
        GD.Print("OK WASSERKARTE · Kanne und Probengefäß während der Arbeit · Salzkarte, Filter und Rückkehr zum Beet");
        GD.Print("OK WASSERBUCH · Profil, Sperre ohne Tonne, 4,5 l Filtrat, Neustart auf dem Weg, Labor, 0,484 g im Beet und Rücksprung");
    }
    IEnumerable<int> JourneyChecks(){
        phase="Hofübersicht";
        LoadWorld(Valley.Create(263));yield return 0;
        var before=ValleyStore.Encode(V);
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;
        Hit("Möglichkeit sow");yield return 0;
        Hit("Ziel sow");yield return 0;
        Must(Panel=="garden"&&Tool=="hoe"&&ValleyStore.Encode(V).SequenceEqual(before),"Einstieg ohne Buchung");
        Use(new(0,0),new(0,0));yield return 0;Hit("Beete anlegen");Drain();ObserveHof();yield return 0;
        Must(News.Any(n=>n.Path=="sow"&&!n.Read),"Saat neu");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Hit("Mehr");yield return 0;Hit("Schnell inbox");yield return 0;Choose("notice",2);yield return 0;
        Hit("Zur Möglichkeit");yield return 0;Hit("Ziel sow");yield return 0;
        Must(Panel=="seeds"&&News.Single(n=>n.Path=="sow").Read,"Navigation nach Laden");
        Hit("Radieschen");yield return 0;Use(new(0,0),new(0,0));Drain();ObserveHof();yield return 0;
        Must(V.F.Seeds["radish"]==3,"Aussaat mit einem Klick");
        void Type(string id,string value){
            var field=Ui.Widget<LineEdit>(id);
            field.GrabFocus();field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);
        }
        Hit("Mehr");yield return 0;Hit("Schnell find");yield return 0;Type("global","giessen");yield return 0;
        Hit("Treffer Gezielt gießen");yield return 0;Hit("Ziel water");yield return 0;
        Must(Panel=="waterplan"&&V.S.Water.Total==0,"Gießen ist nur ausgewählt");
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;
        Type("journey.find","kühlkette");yield return 0;Hit("Ziel cool");yield return 0;
        Must(Panel=="build"&&Plan=="shed"&&V.F.Money==32&&V.S.Sites.All(t=>t.Kind!="shed"),"Schuppen planen ohne Kapital");
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;
        Choose("journey.filter",4);yield return 0;
        Must(Ui.HasAction("Möglichkeit tractor")&&!Ui.HasAction("Möglichkeit garden"),"Studien von Freischaltungen getrennt");
        Hit("Möglichkeit tractor");yield return 0;
        Must(Ui.HasAction("Ziel tractor"),"Studie im gefilterten Verzeichnis öffnen");
        Hit("Hinweise anpassen");yield return 0;Ui.Widget<CheckButton>("post.Supply").ButtonPressed=false;
        Ui.Widget<CheckButton>("post.chime").ButtonPressed=false;yield return 0;
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(!V.BulletinEnabled(BulletinKind.Supply)&&V.S.Guide?.Chime==false,"Persönliche Post");
        GD.Print("OK HOFWEGE · Sperrgrund → Beet → Post → Laden → Saat → Suche → Gießen · Schuppenplanung ohne Kauf · Meldungseinstellungen gespeichert");
    }
    IEnumerable<int> InspectionChecks(){
        phase="Ernte bis Qualitätsprüfung";
        LoadWorld(Valley.Create(263));yield return 0;
        var at=new Cell(0,0);
        Must(V.Order("hoe",at).Ok,"Beet");Drain();
        Must(V.Order("sow",at,"radish").Ok,"Saat");Drain();
        Must(V.Irrigate(at,at,10).Ok,"Versorgung");Drain();
        Must(V.Finish().Ok&&V.Finish().Ok&&V.Order("harvest",at).Ok,"Ernte");Drain();
        var lot=V.S.Lots.Single();
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;
        Hit("Chargen");yield return 0;Hit("Charge prüfen");yield return 0;
        Ui.Widget<SpinBox>("qc.days.number").Value=30;yield return 0;
        Must(!Ui.HasAction("Menge Sperren")&&V.Standard.Days==1,"Vorschau sperrt keine Ware");
        Hit("Plan speichern");yield return 0;
        Hit("Abweichungen auswählen");yield return 0;
        Must(V.AvailableStock(lot.K,lot.Q)==lot.N,"Auswahl ist keine Buchung");
        Hit(lot.N+" Stück sperren");yield return 0;
        Must(V.Stock==lot.N&&V.AvailableStock(lot.K,lot.Q)==0,"Aktiver Prüfplan");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Open("shop");yield return 0;Hit("Sperre prüfen");yield return 0;
        Hit("Prüfverlauf");yield return 0;Hit("Prüfverlauf "+lot.Id);yield return 0;
        Hit("Menge Freigeben");yield return 0;
        Must(V.AvailableStock(lot.K,lot.Q)==lot.N&&V.FindLot(lot.Id)!.Until==lot.Until,"Frist und Menge nach Freigabe");
        Hit("Absatz vergleichen");yield return 0;
        var cash=V.F.Money;
        Hit("Absatz bestätigen");yield return 0;Drain();
        Must(V.F.Money>cash&&V.Stock==0&&V.S.Flow!.Receipts.First().Goods[0].Source==lot.Source,"Beleg mit Ursprung");
        GD.Print("OK PRÜFPLAN · Radieschen · Sammelsperre · Laden · Prüfverlauf · Freigabe · Auslieferung mit Beleg");
        Open("");yield return 0;
    }
    IEnumerable<int> CreditChecks(){
        phase="Hofkasse";
        LoadWorld(Valley.Create(263));yield return 0;
        Open("ledger");yield return 0;Hit("Hofkasse");yield return 0;
        Hit("Normal");yield return 0;Hit("Regeln speichern");yield return 0;
        Must(V.Bank.Rules.Risk==CreditRisk.Normal&&V.Bank.Loan==null,"neue Regeln");
        TypeAmount("credit.amount","23,99");yield return 0;
        Ui.DismissEdit();Hit("credit.amount.plus");yield return 0;
        Hit("2 Wochen");yield return 0;Hit("Angebot prüfen");yield return 0;
        Must(V.F.Money==32&&Ui.HasAction("Kredit verbindlich aufnehmen"),"keine Buchung bei Vorschau");
        Hit("Kredit verbindlich aufnehmen");yield return 0;
        Must(V.Bank.Loan?.Principal==24&&V.F.Money==56,"Auszahlung");
        Open("");
        for(int i=0;i<4;i++)Must(V.Build("lamp",new(i+2,4)).Ok,"Investition");
        for(int i=0;i<8;i++)Must(V.Finish().Ok,"Tagesabschluss");
        Must(V.F.Money==0&&V.Bank.Loan?.Due==8,"Zahlungsrückstand");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Open("paper");yield return 0;Hit("Hofkasse prüfen");yield return 0;
        Hit("Stunden");yield return 0;Hit("Änderung bestätigen");yield return 0;
        Hit("Strecken");yield return 0;Hit("Änderung bestätigen");yield return 0;
        Must(V.Bank.Loan is {Due:16,Weeks:4}&&V.Bank.Loan.Next.Total==6.48m,"Gestundete Zinsen");
        Hit("Bauteilverkauf");yield return 0;
        int site=V.S.Sites.First(b=>b.Kind=="lamp").Id;
        Hit("Restwert "+site);yield return 0;Hit("Behalten");yield return 0;
        Must(V.By(site)!=null&&V.F.Money==0,"Verkauf zurückgenommen");
        Hit("Restwert "+site);yield return 0;Hit("Abbauen und verkaufen");yield return 0;
        Must(V.By(site)==null&&V.F.Money==8.4m,"Rückbau und Auszahlung");
        Hit("Zum Hofbuch");yield return 0;
        Open("");while(V.F.Day<=16)Must(V.Finish().Ok,"Rate");
        Must(V.F.Money==1.92m&&V.Bank.Loan!.Principal==18,"Automatik nach Verkauf");
        GD.Print("OK HOFKASSE · 24,00 € · Vorwarnung · Rückstand · Stundung · 6,48 € · Rückbau · 1,92 € Restkasse");
        yield return 0;
    }
}
