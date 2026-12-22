using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> TasteAtStand(byte[] source){  // ↳ Prüft eine echte Mischladung mit einer Erbse aus eigener Sorte und einer aus Handelssaat.
        int text=Desk.Text;Desk.Text=120;  // ↳ Das Gebot muss auch bei großer Schrift lesbar sein.
        LoadWorld(ValleyStore.Decode(source));Open("");yield return 0;  // ↳ Der ursprüngliche Hof bleibt für die unabhängige Dorfrunde erhalten.
        V.F.Money=300;Must(V.Build("stand",new(0,5)).Ok,"Verkaufsstand für eigene Erbsen");Drain();  // ↳ Eine eigene zugängliche Verkaufsstelle errichten.
        int stall=V.S.Sites.Single(t=>t.Kind=="stand").Id;  // ↳ Das Gebot muss an diesem Verkaufsort gelten.
        var pair=V.CompareStand(stall,"pea",1,2,false,0);  // ↳ Der Preisweg liefert die erlaubte Auswahl und den Endbetrag.
        var buyer=pair.Deals.First().Key;var sale=pair.Deals[buyer];  // ↳ Einen Käufer wählen, der beide Stücke bezahlen kann.
        Must(pair.Bids.Single(b=>b.Person==buyer).Taste==5,"Mittel der zwei Erbsen");  // ↳ Die Handelsware erhält für sich keinen Zuschlag.
        var saved=ValleyStore.Encode(V);  // ↳ Das reine Vergleichen darf den Hof nicht ändern.
        Open("shop");yield return 0;Hit("Charge pea 1");yield return 0;Hit("Kundengebote");yield return 0;  // ↳ Vom echten Lagerposten zu den Standpreisen wechseln.
        Ui.Widget<HSlider>("bids.amount").Value=2;yield return 0;yield return 0;  // ↳ Die zwei Chargen in einem persönlichen Gebot kombinieren.
        Hit("Gebot erklären "+buyer);yield return 0;yield return 0;  // ↳ Tatsächlich gezeichnete Preisbestandteile prüfen.
        int areas=Ui.AuditPremium();  // ↳ Alle sichtbaren Bedienelemente müssen getrennt erreichbar bleiben.
        Must(Ui.BidTasteShown&&Ui.BidView==(buyer,2,sale.UnitPrice,sale.Price),"Geschmack und Gesamtpreis für beide Chargen");  // ↳ Der Beleg darf keine zweite Rundung auslösen.
        Ui.Widget<HSlider>("bids.amount").Value=1;yield return 0;yield return 0;  // ↳ Der zuerst entnommene Posten stammt aus der eigenen Sorte.
        var single=V.Bids(stall,"pea",1,1,0).Single(b=>b.Person==buyer);  // ↳ Die geänderte Auswahl muss tatsächlich neu berechnet sein.
        Must(single.Taste==10&&Ui.BidTasteShown&&Ui.BidView.Unit==single.Limit,"Einzelpreis derselben Sorte");  // ↳ Die Einzelware darf keinen alten Mittelwert übernehmen.
        Hit("Alle Gebote");yield return 0;Must(saved.SequenceEqual(ValleyStore.Encode(V)),"Preisvergleich bleibt ohne Verkauf");  // ↳ Der Rückweg beendet die Prüfung ohne Zusage.
        Desk.Text=text;LoadWorld(ValleyStore.Decode(source));Open("");yield return 0;  // ↳ Die nächste Prüfung beginnt wieder beim ursprünglichen Hof.
        GD.Print("OK STANDGESCHMACK 3D · Kundengebot, Mischung und Einzelpreis, Rückweg, Laden, ",areas," Bedienflächen bei 120 %");  // ↳ Der Kernlauf prüft zusätzlich den Geldtransfer.
    }  // ↳ Der bestehende Ladeschein bleibt eine eigenständige Gegenprobe.
    void GrowTestDay(Action<Result> work){  // ↳ Zucht und Handgriffe teilen sich einen vollständigen Pflegetag im Testhof.
        foreach(var t in V.F.Tiles.Where(t=>t.Crop!=""&&!t.Ready)){  // ↳ Lässt freie und erntereife Beete aus.
            var c=V.By(t.Id)!.At;  // ↳ Ermittelt die zum Beet gehörende Stelle im Hof.
            if(t.Weed)work(V.Order("weed",c));  // ↳ Wartet bei Unkraut auf den echten Jätauftrag.
            if(V.S.Water.Can+V.S.Water.Well>0&&V.S.Water.Need(t)>0)work(V.Order("water",c));  // ↳ Gießt nur bei Bedarf und verfügbarem Wasser.
        }  // ↳ Alle wachsenden Kulturen sind versorgt.
        var night=V.Finish();  // ↳ Lässt Wachstum und Wetter mit den normalen Regeln fortschreiten.
        Must(night.Ok,night.Message);  // ↳ Meldet einen abgelehnten Tageswechsel in der laufenden Probe.
    }  // ↳ Ende des gemeinsamen Pflegetags.

    // From the choice of a seed lot over sowing, flowering, crossing and seed
    // saving to sowing a named variety again after loading. The steps use the
    // controls of the seed menu, the bed panel and the seed bank.
    IEnumerable<int> BreedingChecks(){  // ↳ Definiert BreedingChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Saatgutbank";  // ↳ Setzt phase auf "Saatgutbank"
        void Work(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Work
        void GrowDay()=>GrowTestDay(Work);  // ↳ Nutzt dieselben Pflegeaufträge und denselben Tageswechsel wie die zweite Anbauprobe.
        string pea=Valley.Content.Goods["pea"].Name;  // ↳ Initialisiert pea mit Valley.Content.Goods["pea"].Name
        int days=Valley.Content.Goods["pea"].Days;  // ↳ Initialisiert days mit Valley.Content.Goods["pea"].Days
        Cell[] cells=[new(-2,0),new(0,0),new(2,0)];  // ↳ Initialisiert cells mit [new(-2,0),new(0,0),new(2,0)]
        Tile Bed(int n)=>V.F.Find(V.At(cells[n])!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        int Nights(Strain s)=>days-1-Genome.Head(s.Score(Trait.Pace),false);  // ↳ Definiert die lokale Funktion Nights
        // Steps of the course "Eine eigene Sorte züchten" that real progress has met so far.
        int Lessons(){while(V.CheckLesson()){}return V.HelpState.Steps.GetValueOrDefault("breed");}  // ↳ Definiert die lokale Funktion Lessons
        void ConfirmWork(string text){  // ↳ Den echten Meldungsweg der Spieluhr statt eines direkten Kerns durchlaufen.
            Must(V.Busy&&!Note.StartsWith(text),"Keine vorzeitige Bestätigung · "+text);  // ↳ Vormerken allein genügt nicht.
            bool seen=false;  // ↳ Eine anschließende Einlagerung darf eine bereits gezeigte Ernte ablösen.
            for(int i=0;i<5000&&V.Busy;i++){  // ↳ Den vorhandenen Zeitrahmen der Handgriffsprobe einhalten.
                Simulate(.1f);  // ↳ Die aktive Oberfläche liest die ausgeführten Aufträge dieses Bildes.
                seen|=NoteTime>0&&Note.StartsWith(text)&&Note.Contains(V.Message);  // ↳ Die ursprüngliche Detailmeldung bleibt lesbar.
            }  // ↳ Ende des vollständigen Auftrags.
            Must(!V.Busy&&seen,"Ausführung sichtbar · "+text+" · "+Note);  // ↳ Ohne Ton und ohne Mausbewegung prüfen.
        }  // ↳ Ende der Bestätigungsprobe.
        IEnumerable<int> SeedMenu(){  // ↳ Definiert die lokale Funktion SeedMenu
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Hit("Saatgut");yield return 0;  // ↳ Löst „Saatgut“ im Test aus
            for(int i=0;i<4&&!Ui.HasAction(pea);i++){Hit("Saat weiter");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4&&!Ui.HasAction(pea)
            Hit(pea);yield return 0;  // ↳ Ruft Hit mit pea auf
            World.Focus(new(0,0,1),20);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von SeedMenu
        IEnumerable<int> Sow(int bed,int line){  // ↳ Definiert die lokale Funktion Sow
            foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
            Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
            Hit("Saatposten "+line);yield return 0;  // ↳ Ruft Hit mit "Saatposten "+line auf
            if(V.ChosenSeed("pea")!=line){Hit("Saat wählen");yield return 0;}  // ↳ Führt den Zweig aus, wenn V.ChosenSeed("pea")!=line
            Must(V.ChosenSeed("pea")==line&&Ui.SeedBankView.Line==line,"Saatposten gewählt");  // ↳ Prüft „Saatposten gewählt“
            Hit("Zur Aussaat");yield return 0;  // ↳ Löst „Zur Aussaat“ im Test aus
            Must(Panel=="seeds"&&Tool=="sow"&&Crop=="pea"&&Ui.HasAction("Saatgutbank"),"Von der Saatgutbank ins Saatmenü");  // ↳ Prüft „Von der Saatgutbank ins Saatmenü“
            Plot(cells[bed].X,cells[bed].Z);Drain();yield return 0;  // ↳ Ruft Plot auf
            Must(Bed(bed).Crop=="pea"&&(V.History(Bed(bed))?.Line??0)==line,"Aussaat aus dem gewählten Posten");  // ↳ Prüft „Aussaat aus dem gewählten Posten“
        }  // ↳ Ende von Sow

        LoadWorld(Valley.Create(263));V.F.Money=500;V.StudyCourse("breed");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        foreach(var c in cells)Work(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells
        for(int i=0;i<3;i++)Work(V.Buy("pea"));  // ↳ Wiederholt den Schritt, solange i<3
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Must(Frozen&&Panel=="seedbank"&&Ui.SeedBankView is {Crop:"pea",Line:0,Tab:0},"Saatgutbank pausiert und zeigt Handelssaat");  // ↳ Prüft „Saatgutbank pausiert und zeigt Handelssaat“
        Must(Ui.HasAction("Saatposten 0")&&!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Handelssaat"),"Handelssaat ohne Sortennamen");  // ↳ Prüft „Handelssaat ohne Sortennamen“
        int regions=Ui.AuditPremium();  // ↳ Initialisiert regions mit Ui.AuditPremium()
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Stammbaum“ im Test aus
        Hit("Zucht Zuchthistorie");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Zuchthistorie“ im Test aus
        Hit("Zucht Kreuzen");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Kreuzen“ im Test aus
        Must(!Ui.HasAction("Kreuzen")&&Ui.BlockReason("Kreuzen").Contains(pea),"Kreuzen ohne Beet gesperrt");  // ↳ Prüft „Kreuzen ohne Beet gesperrt“
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="breeding","Hilfe zur Saatgutbank");  // ↳ Prüft „Hilfe zur Saatgutbank“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(Panel=="seedbank"&&before.SequenceEqual(ValleyStore.Encode(V)),"Nachschlagen ändert den Hof nicht");  // ↳ Prüft „Nachschlagen ändert den Hof nicht“
        foreach(var f in Sow(0,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(0,0)
        foreach(var f in Sow(1,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(1,0)
        Must(V.StrainOf(Bed(0)).Trade&&V.TradeStock("pea")==1&&V.BreedingRecord().Lines==0,"Handelssaat auf zwei Beeten");  // ↳ Prüft „Handelssaat auf zwei Beeten“
        Must(Lessons()==0&&V.Lesson?.Topic=="seed","Lernweg wartet auf die erste eigene Saat");  // ↳ Prüft „Lernweg wartet auf die erste eigene Saat“

        phase="Eigene Saat";  // ↳ Setzt phase auf "Eigene Saat"
        for(int i=0;i<days+6&&!Bed(0).Ready;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+6&&!Bed(0).Ready
        Must(Bed(0).Ready&&Bed(1).Ready,"Erntereife");  // ↳ Prüft „Erntereife“
        Inspect(Bed(0).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Must(Ui.HasAction("Zuchtbuch")&&!Ui.HasAction("Saat gewinnen"),"Sorte am Beet sichtbar, Saat noch nicht samenreif");  // ↳ Prüft „Sorte am Beet sichtbar, Saat noch nicht samenreif“
        for(int i=0;i<3&&Bed(0).Ripening<2;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<3&&Bed(0).Ripening<2
        for(int n=0;n<2;n++){  // ↳ Wiederholt den Schritt, solange n<2
            Inspect(Bed(n).Id,false);yield return 0;  // ↳ Ruft Inspect auf
            Hit("Saat gewinnen");ConfirmWork("Saat gewonnen");yield return 0;  // ↳ Jede Saatgewinnung nach der tatsächlichen Buchung melden.
        }  // ↳ Ende von Zählschleife
        var lines=V.SeedLines("pea").OrderBy(l=>l.Id).ToArray();  // ↳ Initialisiert lines mit ein Array aus V.SeedLines("pea").OrderBy(l=>l.Id)
        Must(lines.Length==2&&lines.All(l=>l is {Generation:1,Filial:2,Seeds:>0,Crossbred:false})&&Bed(0).Crop==""&&V.Stock==0,"Zwei Linien aus Selbstung");  // ↳ Prüft „Zwei Linien aus Selbstung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        lines=V.SeedLines("pea").OrderBy(l=>l.Id).ToArray();  // ↳ Setzt lines auf ein Array aus V.SeedLines("pea").OrderBy(l=>l.Id)
        Must(lines.Length==2&&V.OwnSeed("pea")==lines.Sum(l=>l.Seeds)&&V.Possibilities().Single(o=>o.Key=="breeding").Ready,"Saatgutbank nach dem Laden");  // ↳ Prüft „Saatgutbank nach dem Laden“
        Must(Lessons()==1,"Lernweg erkennt die eigene Saat nach dem Laden");  // ↳ Prüft „Lernweg erkennt die eigene Saat nach dem Laden“

        phase="Wiederanbau";  // ↳ Setzt phase auf "Wiederanbau"
        // The slower line is sown first, so that both flower on the same day.
        var mother=lines.OrderByDescending(Nights).ThenBy(l=>l.Id).First();  // ↳ Initialisiert mother mit lines.OrderByDescending(Nights).ThenBy(l…
        var father=lines.Single(l=>l!=mother);  // ↳ Initialisiert father mit den eindeutigen Treffer aus lines
        byte[] freshSeed=ValleyStore.Encode(V);  // ↳ Den echten Saatgewinn vor dem Wiederanbau getrennt für die Lagerprobe sichern.
        int stock=mother.Seeds;  // ↳ Initialisiert stock mit mother.Seeds
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Must(Ui.SeedBankView.Line==0,"Ohne Wahl kommt Handelssaat zuerst");  // ↳ Prüft „Ohne Wahl kommt Handelssaat zuerst“
        Hit("Saatposten "+mother.Id);yield return 0;  // ↳ Ruft Hit auf
        Must(mother.Stability>=SeedBank.NameStability||!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Stabilität"),"Junge Linie noch ohne Namen");  // ↳ Prüft „Junge Linie noch ohne Namen“
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Stammbaum“ im Test aus
        Must(Ui.HasAction("Ahn "+mother.Dam),"Stammbaum nennt die Handelssaat als Mutter");  // ↳ Prüft „Stammbaum nennt die Handelssaat als Mutter“
        Hit("Zucht Zuchthistorie");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Zuchthistorie“ im Test aus
        Choose("seedbank.scope",1);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Zuchtnotiz "+father.Id),"Zuchthistorie des ganzen Hofs");  // ↳ Prüft „Zuchthistorie des ganzen Hofs“
        Hit("Zucht Merkmale");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Merkmale“ im Test aus
        foreach(var f in Sow(0,mother.Id))yield return f;  // ↳ Verarbeitet jedes f aus Sow(0,mother.Id)
        Must(mother.Seeds==stock-1&&mother.Sown==1,"Saatposten um eine Portion kleiner");  // ↳ Prüft „Saatposten um eine Portion kleiner“
        Must(Lessons()==3,"Lernweg erkennt Postenwahl und Aussaat der eigenen Linie");  // ↳ Prüft „Lernweg erkennt Postenwahl und Aussaat der eigenen Linie“
        for(int i=Nights(mother)-Nights(father);i>0;i--)GrowDay();  // ↳ Wiederholt den Schritt, solange i>0
        foreach(var f in Sow(1,father.Id))yield return f;  // ↳ Verarbeitet jedes f aus Sow(1,father.Id)
        GD.Print("OK ZUCHTBANK 3D · Saatgutbank aus dem Saatmenü, Sperrgründe an Handelssaat und junger Linie, Postenwahl, Aussaat, zwei Linien aus eigener Saat, ",  // ↳ Gibt "OK ZUCHTBANK 3D · Saatgutbank… aus
            "Speichern und Laden, Wiederanbau aus dem gewählten Saatposten, Stammbaum und Zuchthistorie · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Speichern und Laden, Wiederanbau aus dem…
        regions=0;  // ↳ Setzt regions auf 0

        phase="Kreuzung";  // ↳ Setzt phase auf "Kreuzung"
        for(int i=0;i<days+4&&!V.InBloom(Bed(0));i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+4&&!V.InBloom(Bed(0))
        Must(V.InBloom(Bed(0))&&V.InBloom(Bed(1)),"Beide Linien blühen am selben Tag");  // ↳ Prüft „Beide Linien blühen am selben Tag“
        Inspect(Bed(0).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Kreuzung planen");yield return 0;  // ↳ Löst „Kreuzung planen“ im Test aus
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:3}&&Ui.SeedBankView.Mother==Bed(0).Id&&  // ↳ Prüft „Kreuzung wartet auf den Pollenspender“
            !Ui.HasAction("Kreuzen")&&Ui.BlockReason("Kreuzen").Contains("Pollenspender"),"Kreuzung wartet auf den Pollenspender");  // ↳ Ergänzt die Argumente von Must
        Hit("Pollenbeet "+Bed(1).Id);yield return 0;regions+=Ui.AuditPremium();  // ↳ Ruft Hit auf
        Hit("Kreuzen");Drain();yield return 0;  // ↳ Löst „Kreuzen“ im Test aus
        Must(Panel==""&&V.PollenOf(Bed(0))==father,"Blüten bestäubt");  // ↳ Prüft „Blüten bestäubt“
        Must(Lessons()==4,"Lernweg erkennt die Kreuzung");  // ↳ Prüft „Lernweg erkennt die Kreuzung“
        IEnumerable<int> CheckReife(bool ready,bool crossed){  // ↳ Wiederholt die echte Kartenbedienung vor der Reife, nach dem Laden und nach der Ernte.
            bool running=!Paused,still=Desk.Still;int font=Desk.Text;Paused=true;Desk.Still=true;Desk.Text=120;  // ↳ Trennt Karteneingaben vom Uhrlauf und prüft die große, ruhige Ansicht.
            try{  // ↳ Die Optionen der Folgeproben auch bei einem Fehler wiederherstellen.
                Open("");World.Follow=false;World.Focus(new(0,0,1),12);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Nimmt Mutter und Spender nebeneinander in den Blick.
                var unchanged=ValleyStore.Encode(V);Ui.DrawnBedSigns=new();  // ↳ Beobachtet nur die tatsächlich gezeichneten Kartenfelder.
                Hit("Karte");yield return 0;Hit("Reife");yield return 0;  // ↳ Aktiviert die freiwillige Ebene.
                Must(Overlay=="ready"&&Ui.DrawnBedSigns.TryGetValue(Bed(0).Id,out var mat)&&mat==new BedSigns(ready,crossed,false,false),"Korb und Zweig der Mutter");  // ↳ Beide Zeichen sind unabhängig voneinander prüfbar.
                Must(Ui.DrawnBedSigns.TryGetValue(Bed(1).Id,out var donor)&&!donor.Cross&&donor.Ready==Bed(1).Ready,"Spender ohne Kreuzungszeichen");  // ↳ Eine eigene Reife ist beim Pollenspender weiter möglich.
                Hit("Karte");yield return 0;Hit("Reife");yield return 0;  // ↳ Blendet die Karte vor den weiteren Kontrollschritten aus.
                Must(Overlay==""&&Ui.DrawnBedSigns.Count==0&&unchanged.SequenceEqual(ValleyStore.Encode(V)),"Reifekarte ohne Ernteauftrag");  // ↳ Reine Anzeige ohne Buchung oder Restzeichen.
                if(crossed){  // ↳ Vergleicht das gezeichnete Zeichen mit der Prüfung am Beet.
                    Ui.InspectorSigns=default;Inspect(Bed(0).Id,false);yield return 0;  // ↳ Verwirft frühere Inspektorangaben vor der Auswahl.
                    Must(Ui.InspectorSigns.Id==Bed(0).Id&&Ui.InspectorSigns.Signs is {Cross:true} state&&state.Ready==ready,"Mutter im Inspektor");  // ↳ Zucht und Erntereife stimmen auch bei großer Schrift überein.
                    Open("");yield return 0;  // ↳ Gibt die Fläche wieder frei.
                }  // ↳ Ende des Vergleichs mit der Beetansicht.
            }finally{Ui.DrawnBedSigns=null;Desk.Text=font;Desk.Still=still;Paused=!running;}  // ↳ Keine dauerhafte Protokollierung und keine Änderung der Bedienvorgaben.
        }  // ↳ Ende der wiederverwendeten Reifekartenprobe.
        foreach(int step in CheckReife(false,true))yield return step;  // ↳ Bestäubung allein ist noch keine Erntereife.
        Inspect(Bed(0).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Must(!Ui.HasAction("Kreuzung planen"),"Bestäubtes Beet nicht erneut kreuzen");  // ↳ Prüft „Bestäubtes Beet nicht erneut kreuzen“
        for(int i=0;i<5&&!(Bed(0).Ready&&Bed(0).Ripening==2);i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<5&&!(Bed(0).Ready&&Bed(0).Ripening==2)
        var readyCross=ValleyStore.Encode(V);  // ↳ Prüft beide Entscheidungen aus derselben reifen Kreuzung.
        int crossedBed=Bed(0).Id;  // ↳ Verfolgt die Mutterpflanze unabhängig von der Wahl des Werkzeugs.
        SwitchTool("harvest");Use(cells[0],cells[0]);yield return 0;  // ↳ Ein direkter Werkzeugklick muss die Frage öffnen.
        Must(FreshChoice?.Site==crossedBed&&!V.Busy,"Frischernte wartet auf Zustimmung");regions+=Ui.AuditPremium();  // ↳ Keine vorzeitige Reservierung oder verdeckte Taste.
        Hit("Kreuzung behalten");yield return 0;  // ↳ Die sichere Wahl erhält das Ausgangsbeet.
        Must(FreshChoice==null&&!V.Busy&&V.PollenOf(Bed(0))==father,"Abbruch lässt das Zuchtbeet stehen");  // ↳ Weder Saat noch Ernte wird beauftragt.
        DoAt(V.By(crossedBed)!,"harvest");yield return 0;  // ↳ Der Objektweg verwendet dieselbe Rückfrage.
        var stale=FreshChoice!;  // ↳ Eine alte Freigabe darf nie auf den geladenen Hof übergehen.
        LoadWorld(ValleyStore.Decode(readyCross));yield return 0;  // ↳ Mutter und Spender bleiben im geladenen Spiel verfügbar.
        DecideFresh(stale,true);Must(!V.Busy&&FreshChoice==null,"Laden verwirft Zustimmung");  // ↳ Bestätigen nach Laden startet keinen Auftrag.
        foreach(int step in CheckReife(true,true))yield return step;  // ↳ Laden bewahrt sowohl die Erntereife als auch den Kreuzungsschutz.
        DoAt(V.By(crossedBed)!,"harvest");yield return 0;  // ↳ Erneutes Öffnen erfordert eine neue Freigabe.
        var current=FreshChoice!;Hit("Kreuzung aufgeben und ernten");DecideFresh(current,true);Drain();yield return 0;  // ↳ Auch zwei Bestätigungen führen zu einer einzigen Ernte.
        Must(!Bed(0).Ready&&V.PollenOf(Bed(0))==null&&V.S.Lots.Where(l=>l.Line==mother.Id).Sum(l=>l.N)==current.Units,"Bestätigte Ernte ohne Doppelbuchung");  // ↳ Nur die richtige Sorte landet im Lager.
        foreach(int step in CheckReife(false,false))yield return step;  // ↳ Die bestätigte Ernte lässt weder Korb noch Verzweigung zurück.
        GD.Print("OK REIFEZEICHEN · Karte und Inspektor · Mutter und Spender · reife Kreuzung nach Laden · Zeichen nach Ernte entfernt · 120 % Schrift und ruhige Ansicht");  // ↳ Meldet die drei voneinander getrennten Kartenproben.
        IEnumerable<int> SeedHintKeys(){  // ↳ Folgt dem Saatreifehinweis auf einer getrennten Kopie der echten Kreuzung.
            int text=Desk.Text;Desk.Text=120;  // ↳ Prüft die Zeile mit großer Schrift.
            try{  // ↳ Die anschließende Saatgewinnung behält ihre ursprüngliche Testumgebung.
                LoadWorld(ValleyStore.Decode(readyCross));Paused=true;  // ↳ Verwendet die bereits bis zur Saatreife gepflegte Mutter.
                Work(V.Order("harvest",V.By(Bed(1).Id)!.At));  // ↳ Holt die freie Ernte des Spenders vor der geschützten Kreuzung ein.
                V.StudyCourse("");NoteTime=0;yield return 0;yield return 0;  // ↳ Prüft zunächst den normalen Hofhinweis ohne Lernweg.
                void FocusHint(){  // ↳ Verwendet den Tastaturweg aus der Fokusprobe für die Wiese.
                    Ui.ClearCursor();KeyPress(Key.F6);  // ↳ Springt in die sichtbare Bedienleiste.
                    for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!="Nächster Schritt";i++)KeyPress(Key.Tab);  // ↳ Sucht den eigentlichen Einstieg in der Tabfolge.
                    Must(Ui.FocusName=="Nächster Schritt","Saatreifehinweis über Tab erreichbar");  // ↳ Verhindert eine Bestätigung am falschen Ziel.
                }  // ↳ Ende der Fokuswahl.
                string title=$"Saatreife auf Beet {crossedBed}";  // ↳ Prüft die konkrete Nummer des Mutterbeets.
                Must(Bed(1).Crop!=""&&!Bed(1).Ready&&Ui.StartLine!=title,"Nachwachsender Spender ohne Wasser geht der Saatreife vor · "+Ui.StartLine);  // ↳ Die Kreuzung wartet, solange ein Beet Wasser braucht (Codeprüfung vom 20.12.).
                Bed(1).Soil.Moisture=100;NoteTime=0;yield return 0;yield return 0;  // ↳ Der Spender ist gegossen, danach nennt die Zeile wieder zuerst die Kreuzung.
                Must(!Ui.StartGuided&&Ui.StartLine==title&&Ui.TipFor("Nächster Schritt").Contains("Jetzt Saat gewinnen."),  // ↳ Liest die tatsächlich gezeichnete Zeile samt Kurzinfo.
                    "Hinweis auf die Saatreife nach Spenderernte · "+Ui.StartLine);  // ↳ Bei einem Fehler bleibt das tatsächliche Ziel erkennbar.
                FocusHint();int seedCount=V.F.Seeds["pea"];V.F.Seeds["pea"]=100_000_000;  // ↳ Das Saatlager füllt sich nach dem Zeichnen und vor der Eingabe.
                KeyPress(Key.Enter);  // ↳ Fordert die erneute Prüfung über die noch sichtbare Schaltfläche.
                Must(Panel==""&&!V.Busy&&Note.Contains("Saatwahl hat sich geändert"),"Überholter Hinweis öffnet keinen Inspektor");  // ↳ Kein Auftrag aus einer abgelaufenen Auswahl.
                V.StudyCourse("start",true);NoteTime=0;yield return 0;yield return 0;  // ↳ Der geführte Einstieg muss die gesperrte Saatwahl erkennen.
                Must(Ui.FirstSaleGuided&&Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt")&&  // ↳ Weder Nachtruhe noch Säen bieten Abhilfe bei vollem Lager.
                    Ui.StartLine==$"Saatgewinnung auf Beet {crossedBed} gesperrt","Gesperrte Saat ohne Schlafpfeil · "+Ui.StartLine);  // ↳ Zeigt die Sperre am betroffenen Beet.
                V.F.Seeds["pea"]=seedCount;yield return 0;yield return 0;  // ↳ Gibt dieselbe echte Kreuzung für die Wahl frei.
                Must(Ui.FirstSaleGuided&&Ui.StartLine==title&&Ui.Pointer.Kind==Hud.AimKind.None&&Ui.HasAction("Nächster Schritt"),  // ↳ Eine reife Kreuzung erhält keinen Pfeil zum Ausruhen.
                    "Geführte Beetwahl nach Freigabe · "+Ui.StartLine);  // ↳ Bestätigt den sichtbaren Wiedereinstieg.
                int stock=V.Stock;decimal cash=V.F.Money;double time=V.F.Minutes;  // ↳ Hält die unabhängigen Spielwerte vor der Auswahl fest.
                Ui.InspectorSigns=default;FocusHint();KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Öffnet die Beetkarte ausschließlich mit der Tastatur.
                Must(Panel=="info"&&Target?.Id==crossedBed&&Ui.InspectorSigns.Id==crossedBed&&Ui.HasAction("Saat gewinnen"),  // ↳ Prüft das tatsächlich gezeichnete Ziel und den verfügbaren Auftrag.
                    "Saatreife führt zum Inspektor der Mutter · "+Panel);  // ↳ Verwechselt das Spenderbeet nicht mit der Kreuzung.
                Must(Paused&&!V.Busy&&V.F.Minutes==time&&V.F.Money==cash&&V.Stock==stock&&V.F.Seeds["pea"]==seedCount&&  // ↳ Die Zeile trifft keine Entscheidung für den Spieler.
                    V.PollenOf(Bed(0))?.Id==father.Id&&Bed(0).Ripening==2,"Weder Frischernte noch automatische Saatgewinnung");  // ↳ Beide Verwendungen bleiben offen.
                GD.Print("OK SAATREIFE 3D · Hofhinweis, überholte Wahl, Lagersperre ohne Schlafpfeil, F6 und Tab, Eingabe öffnet das Mutterbeet ohne Auftrag bei 120 % Schrift");  // ↳ Bestätigt die geprüfte Tastaturfolge.
            }finally{Desk.Text=text;Ui.ClearCursor();}  // ↳ Entfernt den Fokus vor dem Laden der nächsten Szene.
        }  // ↳ Ende des zusätzlichen Bedienwegs.
        foreach(int frame in SeedHintKeys())yield return frame;  // ↳ Der ursprüngliche Kreuzungsversuch läuft anschließend von seiner eigenen Sicherung weiter.
        IEnumerable<int> PartialHarvestKeys(){  // ↳ Prüft die gemeinsame Anzeige für angebrochene Hülsen in einem getrennten Hof.
            int font=Desk.Text;bool pause=Paused;Desk.Text=120;  // ↳ Die übrige Kreuzungsprobe behält ihre eigenen Einstellungen.
            try{  // ↳ Der ursprüngliche Zuchtstand wird unmittelbar danach erneut geladen.
                LoadWorld(Valley.Create(263));Paused=true;Open("");V.F.Money=200;V.F.Seeds["pea"]=5;  // ↳ Fünf Portionen reichen für zwanzig Quadratmeter.
                Work(V.PrepareBeds([new(0,0),new(5,0),new(5,4),new(0,4)],PlotStyle.Polygon));  // ↳ Erzwingt mehrere Gänge für die Erbsenernte.
                int id=V.F.Tiles.Single().Id;var where=V.By(id)!.At;Work(V.Order("sow",where,"pea"));  // ↳ Die gemeinsame Teilernteregel gilt auch für Handelssaat.
                var crop=V.F.Find(id)!;crop.Age=crop.Definition.Days;crop.Soil.Moisture=100;  // ↳ Richtet den erntereifen Ausgangsstand ein.
                Must(V.Order("harvest",where).Ok,"Erste Erbsen pflücken");  // ↳ Unterbricht die echte Ernte statt nur Restmengen einzutragen.
                for(int i=0;i<2000&&V.Busy&&V.InHand==0;i++)V.Advance(.05);  // ↳ Die erste Ladung ist auf dem Weg zum Haus.
                Must(V.InHand>0&&crop.RemainingCrop>0,"Rest auf dem Beet");V.Cancel();Drain();  // ↳ Liefert die angefangene Ladung ab.
                Must(V.Finish().Ok&&V.Finish().Ok,"Zwei Nächte bis zur sonst üblichen Saatreife");  // ↳ Ein reguläres Saatbeet bekäme jetzt die Schaltfläche.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;Ui.InspectorSigns=default;  // ↳ Prüft die Ansicht nach dem erneuten Öffnen des Hofs.
                Inspect(id,false);yield return 0;yield return 0;  // ↳ Wartet auf den tatsächlich gezeichneten Inspektor.
                Must(V.F.Find(id) is {Ripening:2,RemainingCrop:>0}&&Ui.InspectorSigns.Id==id&&Ui.InspectorSigns.Signs is {Ready:true,Cross:false},"Erntezeichen der übrigen Hülsen");  // ↳ Die Restware ist weiterhin erntereif.
                Must(Ui.HasAction("Ernten")&&!Ui.Faces.Any(f=>f.Id=="Saat gewinnen"),"Resternte statt unerfüllbarer Saatoption");Ui.AuditFaces();  // ↳ Auch eine ausgegraute Saatoption würde hier eine überholte Wahl anbieten.
                Hit("Ernten");Drain();yield return 0;  // ↳ Schließt die Ernte über den verbleibenden Handgriff ab.
                Must(FreshChoice==null&&V.F.Find(id)!.RemainingCrop==0&&V.F.Seeds["pea"]==0,"Ernte abgeschlossen ohne Saatgewinn");  // ↳ Die Nutzung des Restes ist keine neue Zuchtentscheidung.
                GD.Print("OK RESTERNTE 3D · Teilernte, zwei Nächte, Laden, 120 % und Ernten ohne Saatoption");  // ↳ Meldet die erfolgreiche Bedienung.
            }finally{Desk.Text=font;Paused=pause;}  // ↳ Stellt Größe und Pause vor dem nächsten Hof wieder her.
        }  // ↳ Ende der Bedienprobe.
        foreach(int frame in PartialHarvestKeys())yield return frame;  // ↳ Anschließend setzt der ursprüngliche Mutterstand seine Saatgewinnung fort.
        LoadWorld(ValleyStore.Decode(readyCross));yield return 0;  // ↳ Für die Saatgewinnung erneut dieselbe Ausgangslage herstellen.
        mother=V.Line(mother.Id)!;father=V.Line(father.Id)!;  // ↳ Folgende Vergleiche nutzen die Linien der geladenen Welt.
        GD.Print("OK KREUZUNGSSCHUTZ · Werkzeug, Beet, Abbruch, Laden, erneute Freigabe und einmalige Ernte");  // ↳ Getrennter Nachweis für die bewusste Frischernte.
        Inspect(Bed(0).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Saat gewinnen");Drain();yield return 0;  // ↳ Löst „Saat gewinnen“ im Test aus
        var cross=V.SeedLines("pea").First();  // ↳ Initialisiert cross mit V.SeedLines("pea").First()
        Must(cross is {Crossbred:true,Filial:1,Generation:2}&&cross.Dam==mother.Id&&cross.Sire==father.Id,"Kreuzungslinie mit Mutter und Vater");  // ↳ Prüft „Kreuzungslinie mit Mutter und Vater“
        Work(V.Order("harvest",V.By(Bed(1).Id)!.At));  // ↳ Ruft Work auf
        Must(V.S.Lots.FirstOrDefault(l=>l.K=="pea"&&l.Line==father.Id) is {} crop&&V.TraitsOf(crop)?.Line==father.Id,"Erntecharge trägt die Linie");  // ↳ Prüft „Erntecharge trägt die Linie“
        GD.Print("OK KREUZUNG 3D · gemeinsamer Blühtag zweier Linien, Kreuzung vom Beet aus geplant, Sperrgrund ohne Pollenspender, Elternvergleich, Blüten bestäubt, ",  // ↳ Gibt "OK KREUZUNG 3D · gemeinsamer… aus
            "Kreuzungssaat mit Mutter ",V.StrainName(mother)," und Vater ",V.StrainName(father),", Erntecharge trägt die Linie · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Kreuzungssaat mit Mutter "
        regions=0;  // ↳ Setzt regions auf 0

        phase="Hofsorte";  // ↳ Setzt phase auf "Hofsorte"
        // Several more generations would only repeat the same steps. A stable line is prepared for the name.
        var bank=V.Diary.Bank!;  // ↳ Initialisiert bank mit V.Diary.Bank!
        int genes=0;  // ↳ Initialisiert genes mit 0
        int[] alleles=[2,2,2,1,2,0,2,1,0,2];  // ↳ Initialisiert alleles mit [2,2,2,1,2,0,2,1,0,2]
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,alleles[i]);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        var stable=new Strain{Id=bank.Next++,Crop="pea",Genes=genes,Dam=cross.Id,Generation=cross.Generation+1,Filial=2,  // ↳ Initialisiert stable mit ein neues Objekt vom Typ Strain
            Born=V.F.Day,Last=V.F.Day,Bed=Bed(0).Id,Seeds=2,Grade=2,Saved=2};  // ↳ Setzt Born auf V.F.Day
        bank.Lines.Add(stable);bank.Bred++;bank.Rare++;bank.Top=Math.Max(bank.Top,stable.Generation);V.F.Seeds["pea"]+=2;  // ↳ Ergänzt stable in bank.Lines
        Must(stable.Stability==SeedBank.NameStability&&stable.Rarity==2,"Vorbereitete stabile Linie");  // ↳ Prüft „Vorbereitete stabile Linie“
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Hit("Saatposten "+stable.Id);yield return 0;  // ↳ Ruft Hit auf
        Must(!Ui.HasAction("Sorte benennen")&&Ui.BlockReason("Sorte benennen").Contains("Namen"),"Ohne Namen gesperrt");  // ↳ Prüft „Ohne Namen gesperrt“
        Hit("Namensvorschlag");yield return 0;  // ↳ Löst „Namensvorschlag“ im Test aus
        Hit("Sorte benennen");yield return 0;  // ↳ Löst „Sorte benennen“ im Test aus
        Must(stable.Name=="Reiche Schneeblüte"&&V.BreedingRecord().Named==1,"Vorgeschlagener Sortenname");  // ↳ Prüft „Vorgeschlagener Sortenname“
        var field=Ui.Widget<LineEdit>("seedbank.name");  // ↳ Initialisiert field mit Ui.Widget<LineEdit>("seedbank.name")
        field.Text="Hofglück";field.EmitSignal(LineEdit.SignalName.TextChanged,"Hofglück");yield return 0;  // ↳ Setzt field.Text auf "Hofglück"
        Hit("Sorte benennen");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Sorte benennen“ im Test aus
        Must(stable.Name=="Hofglück"&&V.BreedingRecord().Named==1,"Umbenennen zählt nicht doppelt");  // ↳ Prüft „Umbenennen zählt nicht doppelt“
        Must(Lessons()==5&&V.Lesson==null,"Lernweg mit dem Sortennamen abgeschlossen");  // ↳ Prüft „Lernweg mit dem Sortennamen abgeschlossen“
        Hit("Saat wählen");yield return 0;  // ↳ Löst „Saat wählen“ im Test aus
        Must(V.ChosenSeed("pea")==stable.Id,"Hofsorte für die Aussaat gewählt");  // ↳ Prüft „Hofsorte für die Aussaat gewählt“
        int crossId=cross.Id,motherId=mother.Id,fatherId=father.Id;  // ↳ Legt crossId, motherId, fatherId vom Typ int an
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        var named=V.SeedLines("pea").Single(l=>l.Name=="Hofglück");  // ↳ Initialisiert named mit den eindeutigen Treffer aus V.SeedLines("pea")
        Must(V.ChosenSeed("pea")==named.Id&&V.Line(crossId) is {Crossbred:true}&&V.BreedingRecord() is {Lines:4,Crosses:1,Named:1},"Zuchtbuch nach dem Laden");  // ↳ Prüft „Zuchtbuch nach dem Laden“
        foreach(var f in Sow(2,named.Id))yield return f;  // ↳ Verarbeitet jedes f aus Sow(2,named.Id)
        Must(named.Seeds==1&&V.StrainName(V.StrainOf(Bed(2)))=="„Hofglück“","Hofsorte nach dem Laden erneut angebaut");  // ↳ Prüft „Hofsorte nach dem Laden erneut angebaut“
        Inspect(Bed(2).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Zuchtbuch");yield return 0;  // ↳ Löst „Zuchtbuch“ im Test aus
        Must(Panel=="seedbank"&&Ui.SeedBankView.Line==named.Id,"Vom Beet ins Zuchtbuch");  // ↳ Prüft „Vom Beet ins Zuchtbuch“
        Hit("Zucht Stammbaum");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Zucht Stammbaum“ im Test aus
        Hit("Ahn "+crossId);yield return 0;  // ↳ Ruft Hit mit "Ahn "+crossId auf
        Must(Ui.SeedBankView.Line==crossId&&Ui.HasAction("Ahn "+motherId)&&Ui.HasAction("Ahn "+fatherId),"Stammbaum bis zu Mutter und Vater der Kreuzung");  // ↳ Prüft „Stammbaum bis zu Mutter und Vater der Kreuzung“

        phase="Merkmalswirkung";  // ↳ Setzt phase auf "Merkmalswirkung"
        // The named variety carries the top level of yield. Its bed gives one piece more than the spacing forecast.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<days+6&&!Bed(2).Ready;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+6&&!Bed(2).Ready
        int plain=Planting.For(Bed(2)).Yield,units=V.Game.HarvestUnits(Bed(2)),held=V.Stock;  // ↳ Legt plain, units, held vom Typ int an
        Must(Bed(2).Ready&&named.Score(Trait.Yield)==4&&V.LineYield(Bed(2))==1&&units==plain+1,"Ertragreiche Hofsorte trägt mehr als die Abstandsprognose");  // ↳ Prüft „Ertragreiche Hofsorte trägt mehr als die Abstandsprognose“
        Hit("Ernten");yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Plot(cells[2].X,cells[2].Z);ConfirmWork("Frisch geerntet");yield return 0;  // ↳ Frischware nach dem Schnitt und vor der Einlagerung bestätigen.
        Must(V.Stock==held+units&&V.S.Lots.Any(l=>l.K=="pea"&&l.Line==named.Id)&&named.Picked==units,"Ernte der Hofsorte mit Mehrertrag im Lager");  // ↳ Prüft „Ernte der Hofsorte mit Mehrertrag im Lager“
        GD.Print("OK HOFSORTE 3D · Namensvorschlag, Umbenennen ohne Doppelzählung, Postenwahl, Speichern und Laden, Hofsorte erneut im Beet, vom Beet ins Zuchtbuch, ",  // ↳ Gibt "OK HOFSORTE 3D ·… aus
            "Stammbaum bis zu den Eltern der Kreuzung, Ernte ",units," statt ",plain," Stück durch die Erbanlage Ertrag, Lernweg in fünf Schritten erfüllt · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Stammbaum bis zu den Eltern der Kreuzung,…
        regions=0;  // ↳ Setzt regions auf 0

        phase="Trockensorte";  // ↳ Setzt phase auf "Trockensorte"
        // Two beds carry the same four stress days of a dry spell: trade seed and a very hardy line.
        // The check sets the stress days itself. Counting them in real weather belongs to the drought chain.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        foreach(var c in cells.Take(2))Work(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells.Take(2)
        Work(V.Buy("pea"));  // ↳ Ruft Work mit V.Buy("pea") auf
        var book=V.Diary.Bank??=new();  // ↳ Initialisiert book mit V.Diary.Bank??=new()
        int hardy=0;  // ↳ Initialisiert hardy mit 0
        int[] robust=[1,1,1,1,1,1,2,2,1,1];  // ↳ Initialisiert robust mit [1,1,1,1,1,1,2,2,1,1]
        for(int i=0;i<Genome.Loci;i++)hardy=Genome.With(hardy,i,robust[i]);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        var tough=new Strain{Id=book.Next+1,Crop="pea",Genes=hardy,Dam=book.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=1,Grade=1,Saved=1};  // ↳ Initialisiert tough mit ein neues Objekt vom Typ Strain
        book.Next+=2;book.Lines.Add(tough);book.Bred++;book.Top=Math.Max(book.Top,1);V.F.Seeds["pea"]+=1;  // ↳ Ergänzt book.Next um 2
        int toughId=tough.Id;  // ↳ Initialisiert toughId mit tough.Id
        Must(tough.Score(Trait.Hardiness)==4&&tough.Score(Trait.Yield)==2&&tough.Score(Trait.Pace)==2,"Vorbereitete sehr robuste Linie");  // ↳ Prüft „Vorbereitete sehr robuste Linie“
        foreach(var f in Sow(0,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(0,0)
        foreach(var f in Sow(1,toughId))yield return f;  // ↳ Verarbeitet jedes f aus Sow(1,toughId)
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<days+6&&!(Bed(0).Ready&&Bed(1).Ready);i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+6&&!(Bed(0).Ready&&Bed(1).Ready)
        int fair=V.Game.Grade(Bed(0)),sturdy=V.Game.Grade(Bed(1)),pieces=V.Game.HarvestUnits(Bed(0));  // ↳ Legt fair, sturdy, pieces vom Typ int an
        Must(Bed(0).Ready&&Bed(1).Ready&&fair==sturdy&&fair>=1&&pieces==V.Game.HarvestUnits(Bed(1))&&V.S.Dry is {Rule:1},"Gleiche Ausgangslage unter der Regel Leicht");  // ↳ Prüft „Gleiche Ausgangslage unter der Regel Leicht“
        foreach(int n in new[]{0,1})V.History(Bed(n))!.Thirst=4;  // ↳ Verarbeitet jedes n aus new[]{0,1}
        Must(V.DryToll(Bed(0))==(0,-1)&&V.DryToll(Bed(1))==(0,0)&&V.Game.Grade(Bed(0))==fair-1&&V.Game.Grade(Bed(1))==sturdy,  // ↳ Prüft V.DryToll(Bed(0))==(0,-1)&&V…
            "Vier Stresstage: Handelssaat verliert die Güte, die robuste Linie nicht");  // ↳ Übergibt "Vier Stresstage: Handelssaat verliert die…
        var chain=V.DroughtChain().Links;  // ↳ Initialisiert chain mit V.DroughtChain().Links
        Must(chain.Single(l=>l.Key=="grade").Cause.Contains("Robuste eigene Linien")&&chain.All(Ui.ChainFits),"Wirkungskette nennt die Linien ungekürzt");  // ↳ Prüft „Wirkungskette nennt die Linien ungekürzt“
        Inspect(Bed(1).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Hit("Zuchtbuch");yield return 0;  // ↳ Löst „Zuchtbuch“ im Test aus
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:0} view&&view.Line==toughId&&Ui.HasAction("Beet der Linie "+Bed(1).Id),"Vom Beet zur Linie");  // ↳ Prüft „Vom Beet zur Linie“
        Must(Ui.SeedBankNote==$"Beet {Bed(1).Id}: Trockenstress 4 Tage, zählt bei dieser Linie wie 2."&&Ui.SeedBankNoteFits,"Zählung der Linie in der Saatgutbank · "+Ui.SeedBankNote);  // ↳ Prüft Ui.SeedBankNote==$"Beet {Bed(1)…
        Must(Ui.TraitEffectMisfits.Length==0&&Genome.Effect(Trait.Hardiness,4)=="Belastung −30 %, hält zwei Nächte länger stand",  // ↳ Prüft Ui.TraitEffectMisfits.Length=…
            "Wirkung jeder Merkmalsstufe ungekürzt · "+string.Join(" · ",Ui.TraitEffectMisfits));  // ↳ Übergibt "Wirkung jeder Merkmalsstufe ungekürzt · "…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Saatposten 0");yield return 0;  // ↳ Löst „Saatposten 0“ im Test aus
        Must(Ui.SeedBankNote==$"Beet {Bed(0).Id}: Trockenstress 4 Tage."&&Ui.SeedBankNoteFits,"Handelssaat zählt jeden Tag · "+Ui.SeedBankNote);  // ↳ Prüft Ui.SeedBankNote==$"Beet {Bed(0)…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        // Rot nights of a wet spell follow the same rule. The check sets them itself, the wet chain counts them in real weather.
        V.History(Bed(1))!.Thirst=0;  // ↳ Setzt V.History(Bed(1))!.Thirst auf 0
        foreach(int n in new[]{0,1})V.History(Bed(n))!.Rot=2;  // ↳ Verarbeitet jedes n aus new[]{0,1}
        Must(V.S.Wet is {Rule:1}&&V.WetToll(Bed(0))==(0,-1)&&V.WetToll(Bed(1))==(0,0),"Zwei Fäulnisnächte: Handelssaat verliert die Güte, die robuste Linie nicht");  // ↳ Prüft V.S.Wet is {Rule:1}&&V.WetToll…
        var wet=V.WetChain().Links;  // ↳ Initialisiert wet mit V.WetChain().Links
        Must(wet.Single(l=>l.Key=="grade").Cause.Contains("Robuste eigene Linien")&&wet.All(Ui.ChainFits),"Dauerregenkette nennt die Linien ungekürzt");  // ↳ Prüft „Dauerregenkette nennt die Linien ungekürzt“
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;  // ↳ Ruft Ui.OpenNature mit V.By(Bed(1).Id)! auf
        Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Löst „Natur Pflanzenverlauf“ im Test aus
        Must(Ui.PlantFigures.EndsWith("Fäulnis 2 Nächte (zählt nicht)")&&Ui.PlantFiguresFit,"Pflanzenverlauf nennt die Zählung der Linie · "+Ui.PlantFigures);  // ↳ Prüft Ui.PlantFigures.EndsWith…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Ui.OpenSeedBank(bed:Bed(1).Id);yield return 0;  // ↳ Ruft Ui.OpenSeedBank mit Bed(1).Id auf
        Must(Ui.SeedBankNote==$"Beet {Bed(1).Id}: Fäulnis 2 Nächte, zählt bei dieser Linie nicht."&&Ui.SeedBankNoteFits,"Fäulnis in der Saatgutbank · "+Ui.SeedBankNote);  // ↳ Prüft Ui.SeedBankNote==$"Beet {Bed(1)…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        // Both counts on one stand: the figures line keeps both and is never cut.
        V.History(Bed(1))!.Thirst=4;  // ↳ Setzt V.History(Bed(1))!.Thirst auf 4
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;  // ↳ Ruft Ui.OpenNature mit V.By(Bed(1).Id)! auf
        Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Löst „Natur Pflanzenverlauf“ im Test aus
        string both=Ui.PlantFigures;  // ↳ Initialisiert both mit Ui.PlantFigures
        Must(both.Contains("Trockenstress 4 Tage")&&both.Contains("Fäulnis 2 Nächte")&&Ui.PlantFiguresFit,"Pflanzenverlauf mit beiden Zählungen ungekürzt · "+both);  // ↳ Prüft both.Contains("Trockenstress 4…
        // The wind layer of the same window: the windload of the line bed carries the firmness of its line.
        Ui.OpenNature(V.By(Bed(1).Id)!);yield return 0;  // ↳ Ruft Ui.OpenNature mit V.By(Bed(1).Id)! auf
        Hit("Klima Wind");yield return 0;  // ↳ Löst „Klima Wind“ im Test aus
        var lineWind=Ui.CropDay.GetValueOrDefault();  // ↳ Initialisiert lineWind mit Ui.CropDay.GetValueOrDefault()
        Ui.OpenNature(V.By(Bed(0).Id)!);yield return 0;  // ↳ Ruft Ui.OpenNature mit V.By(Bed(0).Id)! auf
        var tradeWind=Ui.CropDay.GetValueOrDefault();  // ↳ Initialisiert tradeWind mit Ui.CropDay.GetValueOrDefault()
        Must(Ui.CropDay!=null&&lineWind==V.WindLoadOn(Bed(1))&&tradeWind==V.WindLoadOn(Bed(0))&&  // ↳ Prüft „Windlast der Linie im Standortfenster“
             Math.Abs(V.LineFirmness(Bed(1))-1.08f)<1e-6&&V.LineFirmness(Bed(0))==1,"Windlast der Linie im Standortfenster");  // ↳ Verknüpft die Teilausdrücke mit <
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Klima Sonne");yield return 0;  // ↳ Löst „Klima Sonne“ im Test aus
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.DryRule==1&&V.History(Bed(1))!.Thirst==4&&V.DryToll(Bed(1))==(0,0)&&V.DryToll(Bed(0))==(0,-1)&&  // ↳ Prüft „Stresstage, Fäulnisnächte und Folgen nach dem Laden“
             V.History(Bed(1))!.Rot==2&&V.WetToll(Bed(1))==(0,0)&&V.WetToll(Bed(0))==(0,-1),"Stresstage, Fäulnisnächte und Folgen nach dem Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Ernten");yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Plot(cells[0].X,cells[0].Z);Drain();yield return 0;  // ↳ Ruft Plot auf
        Plot(cells[1].X,cells[1].Z);Drain();yield return 0;  // ↳ Ruft Plot auf
        var poor=V.S.Lots.Single(l=>l.K=="pea"&&l.Line==0);var good=V.S.Lots.Single(l=>l.K=="pea"&&l.Line==toughId);  // ↳ Initialisiert poor mit den eindeutigen Treffer aus V.S.Lots
        Must(poor.N==pieces&&good.N==pieces&&poor.Q==fair-1&&good.Q==sturdy,"Ernte beider Beete");  // ↳ Prüft „Ernte beider Beete“
        GD.Print("OK TROCKENSORTE 3D · zwei Beete mit je vier Stresstagen und zwei Fäulnisnächten, Handelssaat verliert eine Güteklasse, die sehr robuste Linie hält sie, ",  // ↳ Gibt "OK TROCKENSORTE 3D · zwei Beete… aus
            "Zählung der Linie in Saatgutbank, Pflanzenverlauf und beiden Wirkungsketten, Windlast der Linie im Standortfenster, Wirkung aller Merkmalsstufen ungekürzt, Speichern und Laden, Ernte in Güte ",Valley.Content.Quality[poor.Q]," neben Güte ",Valley.Content.Quality[good.Q]," · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Zählung der Linie in Saatgutbank,…
        regions=0;  // ↳ Setzt regions auf 0

        phase="Sortenversuch";  // ↳ Setzt phase auf "Sortenversuch"
        // Two beds with trade seed and one with a prepared line of top yield and pace. The bed comparison
        // of the farm book asks for the variety and writes its result into the breeding history of the line.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        foreach(var c in cells)Work(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells
        for(int i=0;i<2;i++)Work(V.Buy("pea"));  // ↳ Wiederholt den Schritt, solange i<2
        var shelf=V.Diary.Bank??=new();  // ↳ Initialisiert shelf mit V.Diary.Bank??=new()
        int swift=0;  // ↳ Initialisiert swift mit 0
        int[] best=[2,2,1,1,2,2,1,1,1,1];  // ↳ Initialisiert best mit [2,2,1,1,2,2,1,1,1,1]
        for(int i=0;i<Genome.Loci;i++)swift=Genome.With(swift,i,best[i]);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        var champion=new Strain{Id=shelf.Next+1,Crop="pea",Genes=swift,Dam=shelf.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=1,Grade=1,Saved=1};  // ↳ Initialisiert champion mit ein neues Objekt vom Typ Strain
        shelf.Next+=2;shelf.Lines.Add(champion);shelf.Bred++;shelf.Top=Math.Max(shelf.Top,1);V.F.Seeds["pea"]+=1;  // ↳ Ergänzt shelf.Next um 2
        int championId=champion.Id;  // ↳ Initialisiert championId mit champion.Id
        Must(champion.Score(Trait.Yield)==4&&champion.Score(Trait.Pace)==4&&champion.Score(Trait.Hardiness)==2,"Vorbereitete ertragreiche und schnelle Linie");  // ↳ Prüft „Vorbereitete ertragreiche und schnelle Linie“
        foreach(var f in Sow(0,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(0,0)
        foreach(var f in Sow(1,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(1,0)
        foreach(var f in Sow(2,championId))yield return f;  // ↳ Verarbeitet jedes f aus Sow(2,championId)
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.HasAction("Beobachtung starten")&&V.VarietyPair() is {} offer&&offer.A.Id==Bed(0).Id&&offer.B.Id==Bed(2).Id,"Beetvergleich offen, Paar mit verschiedener Saat erkannt");  // ↳ Prüft „Beetvergleich offen, Paar mit verschiedener Saat erkannt“
        Choose("trial.topic",3);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Beobachtung starten"),"Frage Sorte wählt die Linie neben Handelssaat vor");  // ↳ Prüft „Frage Sorte wählt die Linie neben Handelssaat vor“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Choose("trial.B",0);yield return 0;  // ↳ Ruft Choose auf
        Must(!Ui.HasAction("Beobachtung starten")&&Ui.BlockReason("Beobachtung starten").Contains("zwei verschiedene Saatposten"),  // ↳ Prüft !Ui.HasAction("Beobachtung…
            "Sperrgrund bei gleicher Saat · "+Ui.BlockReason("Beobachtung starten"));  // ↳ Übergibt "Sperrgrund bei gleicher Saat · "+Ui…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Choose("trial.B",1);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Beobachtung starten"),"Linie neben Handelssaat wählbar");  // ↳ Prüft „Linie neben Handelssaat wählbar“
        var idle=ValleyStore.Encode(V);  // ↳ Initialisiert idle mit ValleyStore.Encode(V)
        Hit("Beobachtung starten");yield return 0;  // ↳ Löst „Beobachtung starten“ im Test aus
        var study=V.Diary.Trials!.Runs.Single();  // ↳ Initialisiert study mit den eindeutigen Treffer aus V.Diary.Trials!.Runs
        Must(study.Question==TrialQuestion.Variety&&study.A.Id==Bed(0).Id&&study.B.Id==Bed(2).Id&&study.A.Line==0&&study.B.Line==championId&&  // ↳ Prüft „Sortenversuch gestartet, ohne Buchung“
            study.B.Lead==1&&study.SameStart&&V.F.Money==500-2*V.Game.PurchasePrice("pea",1)&&!idle.SequenceEqual(ValleyStore.Encode(V)),"Sortenversuch gestartet, ohne Buchung");  // ↳ Verknüpft die Teilausdrücke mit ==
        Must(Ui.HasAction("Zuchtbuch")&&Ui.HasAction("Beide auf Karte")&&!Ui.HasAction("Wasserbuch"),"Laufender Versuch führt ins Zuchtbuch");  // ↳ Prüft „Laufender Versuch führt ins Zuchtbuch“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        for(int i=0;i<days+6&&!(Bed(0).Ready&&Bed(2).Ready);i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+6&&!(Bed(0).Ready&&Bed(2).Ready)
        Must(Bed(0).Ready&&Bed(2).Ready,"Beide Versuchsbeete erntereif");  // ↳ Prüft „Beide Versuchsbeete erntereif“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Ernten");yield return 0;  // ↳ Löst „Ernten“ im Test aus
        Plot(cells[2].X,cells[2].Z);Drain();yield return 0;  // ↳ Ruft Plot auf
        Plot(cells[0].X,cells[0].Z);Drain();yield return 0;  // ↳ Ruft Plot auf
        study=V.Diary.Trials!.Runs.Single();  // ↳ Setzt study auf den eindeutigen Treffer aus V.Diary.Trials!.Runs
        Must(study.Completed&&study.B.Harvest!.Units==study.A.Harvest!.Units+1&&study.A.Ripe==days&&study.B.Ripe==days-1,  // ↳ Prüft study.Completed&&study.B…
            $"Ergebnis nach dem Laden · {study.A.Harvest?.Units}/{study.B.Harvest?.Units} Stück · reif nach {study.A.Ripe}/{study.B.Ripe}");  // ↳ Übergibt $"Ergebnis nach dem Laden · {study.A…
        Open("ledger");yield return 0;Hit("Beetvergleich");yield return 0;  // ↳ Ruft Open mit "ledger" auf
        Must(Ui.HasAction("Kosten vergleichen")&&Ui.HasAction("Zuchtbuch"),"Abgeschlossener Versuch im Hofbuch");  // ↳ Prüft „Abgeschlossener Versuch im Hofbuch“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Zuchtbuch");yield return 0;  // ↳ Löst „Zuchtbuch“ im Test aus
        var verdict=V.BreedingLog(championId).Single(n=>n.Kind==BreedingEvent.Trial);  // ↳ Initialisiert verdict mit den eindeutigen Treffer aus V.BreedingLog(championId)
        Must(Panel=="seedbank"&&Ui.SeedBankView is {Tab:2} history&&history.Line==championId&&Ui.SeedBankLogFits,"Vom Versuch in die Zuchthistorie der Linie");  // ↳ Prüft „Vom Versuch in die Zuchthistorie der Linie“
        Must(verdict.Text=="Versuch gegen Handelssaat: +1 Stück, 1 Nacht früher reif"&&V.BreedingRecord().Trials==1,"Ergebnis in der Zuchthistorie · "+verdict.Text);  // ↳ Prüft verdict.Text=="Versuch gegen…
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        GD.Print("OK SORTENVERSUCH 3D · Beetvergleich mit der Frage Sorte, Sperrgrund bei gleicher Saat, Linie neben Handelssaat, Speichern und Laden, Ernte ",  // ↳ Gibt "OK SORTENVERSUCH 3D ·… aus
            study.B.Harvest!.Units," statt ",study.A.Harvest!.Units," Stück, reif nach ",study.B.Ripe," statt ",study.A.Ripe," Nächten, Ergebnis in der Zuchthistorie · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt study.B.Harvest!.Units
        regions=0;  // ↳ Setzt regions auf 0

        phase="Auslese";  // ↳ Setzt phase auf "Auslese"
        // Selection is chosen in the seed bank, costs one seed portion and names itself in the bed card and the breeding book.
        LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        foreach(var c in cells.Take(2))Work(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus cells.Take(2)
        for(int i=0;i<2;i++)Work(V.Buy("pea"));  // ↳ Wiederholt den Schritt, solange i<2
        foreach(var f in Sow(0,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(0,0)
        foreach(var f in Sow(1,0))yield return f;  // ↳ Verarbeitet jedes f aus Sow(1,0)
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Must(Ui.SeedBankCaption=="ERBANLAGEN   ·   WERDEN VERERBT"&&Ui.ControlTip("Auslese Ertrag").Contains("der beste von 3 Nachkommen, dafür eine Saatportion weniger. Ab dem Rang Geschätzter Hof von 4.")&&  // ↳ Prüft Ui.SeedBankCaption=="ERBANLAGEN…
            Ui.SeedBankTipFits(Ui.SelectionTip("bean",Trait.Hardiness)),"Auslese wählbar · "+Ui.ControlTip("Auslese Ertrag"));  // ↳ Ruft Ui.SeedBankTipFits auf
        Hit("Auslese Widerstandskraft");yield return 0;  // ↳ Löst „Auslese Widerstandskraft“ im Test aus
        Must(V.Selection("pea")==Trait.Hardiness&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE WIDERSTAND"&&Ui.SeedBankCaptionFits,"Auslese auf Widerstandskraft · "+Ui.SeedBankCaption);  // ↳ Prüft V.Selection("pea")==Trait…
        Hit("Auslese Ertrag");yield return 0;  // ↳ Löst „Auslese Ertrag“ im Test aus
        Must(V.Selection("pea")==Trait.Yield&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE ERTRAG"&&Ui.SeedBankCaptionFits&&Ui.ControlTip("Auslese Ertrag").Contains("aufheben"),"Auslese auf Ertrag");  // ↳ Prüft „Auslese auf Ertrag“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        for(int i=0;i<days+6&&!Bed(0).Ready;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+6&&!Bed(0).Ready
        for(int i=0;i<3&&Bed(0).Ripening<2;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<3&&Bed(0).Ripening<2
        int seeds=V.Game.HarvestUnits(Bed(0));  // ↳ Initialisiert seeds mit V.Game.HarvestUnits(Bed(0))
        Must(seeds>=2&&Bed(1).Ripening==2,"Samenreife beider Beete");  // ↳ Prüft „Samenreife beider Beete“
        Inspect(Bed(0).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        Must(Ui.ControlTip("Saat gewinnen").Contains($"dafür {seeds-1} statt {seeds} Saatportionen"),"Beetkarte nennt die Auslese · "+Ui.ControlTip("Saat gewinnen"));  // ↳ Prüft Ui.ControlTip("Saat gewinnen")…
        Hit("Saat gewinnen");Drain();yield return 0;  // ↳ Löst „Saat gewinnen“ im Test aus
        var picked=V.SeedLines("pea").Single();  // ↳ Initialisiert picked mit den eindeutigen Treffer aus V.SeedLines("pea")
        Must(picked.Selected==1+(int)Trait.Yield&&picked.Seeds==seeds-1&&V.S.Journal.Any(x=>x.Contains("Auslese Ertrag unter 3 Nachkommen")),"Saat mit Auslese · "+V.S.Journal.FirstOrDefault());  // ↳ Prüft picked.Selected==1+(int)Trait…
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Selection("pea")==Trait.Yield&&V.Line(picked.Id)!.Selected==1+(int)Trait.Yield,"Auslese nach dem Laden");  // ↳ Prüft „Auslese nach dem Laden“
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Hit("Saatposten "+picked.Id);yield return 0;  // ↳ Ruft Hit auf
        Hit("Zucht Zuchthistorie");yield return 0;  // ↳ Löst „Zucht Zuchthistorie“ im Test aus
        Must(V.BreedingLog(picked.Id).Any(n=>n.Text.StartsWith("Neue Linie (Auslese Ertrag)"))&&Ui.SeedBankLogFits,"Zuchthistorie nennt die Auslese");  // ↳ Prüft „Zuchthistorie nennt die Auslese“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Zucht Merkmale");yield return 0;  // ↳ Löst „Zucht Merkmale“ im Test aus
        Hit("Auslese Ertrag");yield return 0;  // ↳ Löst „Auslese Ertrag“ im Test aus
        Must(V.Selection("pea")==null&&Ui.SeedBankCaption=="ERBANLAGEN   ·   WERDEN VERERBT","Auslese aufgehoben");  // ↳ Prüft „Auslese aufgehoben“
        Inspect(Bed(1).Id,false);yield return 0;  // ↳ Ruft Inspect auf
        int second=V.Game.HarvestUnits(Bed(1));  // ↳ Initialisiert second mit V.Game.HarvestUnits(Bed(1))
        Must(!Ui.ControlTip("Saat gewinnen").Contains("Auslese"),"Ohne Auslese die volle Saat");  // ↳ Prüft „Ohne Auslese die volle Saat“
        Hit("Saat gewinnen");Drain();yield return 0;  // ↳ Löst „Saat gewinnen“ im Test aus
        Must(V.OwnSeed("pea")==seeds-1+second&&Bed(1).Crop=="","Zweites Beet bringt die volle Saat");  // ↳ Prüft „Zweites Beet bringt die volle Saat“
        GD.Print("OK AUSLESE 3D · Auslese in der Saatgutbank gewählt und gewechselt, Beetkarte nennt ",seeds-1," statt ",seeds," Saatportionen, ",  // ↳ Gibt "OK AUSLESE 3D · Auslese in der… aus
            "neue Linie mit Auslese Ertrag, Speichern und Laden, Zuchthistorie, Auslese aufgehoben, zweites Beet mit voller Saat · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "neue Linie mit Auslese Ertrag, Speichern…

        phase="Geschmack";  // ↳ Setzt phase auf "Geschmack"
        // A lot of a line with fine taste earns its share on the door round. The loading slip names it,
        // the trade seed lot of the same grade beside it keeps number and shelf life.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var pantry=V.Diary.Bank??=new();  // ↳ Initialisiert pantry mit V.Diary.Bank??=new()
        int sweet=0;  // ↳ Initialisiert sweet mit 0
        int[] fine=[1,1,2,2,1,1,1,1,1,1];  // ↳ Initialisiert fine mit [1,1,2,2,1,1,1,1,1,1]
        for(int i=0;i<Genome.Loci;i++)sweet=Genome.With(sweet,i,fine[i]);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        var tasty=new Strain{Id=pantry.Next+1,Crop="pea",Genes=sweet,Dam=pantry.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Saved=1};  // ↳ Initialisiert tasty mit ein neues Objekt vom Typ Strain
        pantry.Next+=2;pantry.Lines.Add(tasty);pantry.Bred++;pantry.Top=Math.Max(pantry.Top,1);  // ↳ Ergänzt pantry.Next um 2
        int own=V.F.Next++,trade=V.F.Next++,keep=V.F.Day+Valley.ShelfLife("pea")-1;  // ↳ Legt own, trade, keep vom Typ int an
        V.F.Bag["pea"][1]+=2;  // ↳ Ergänzt V.F.Bag["pea"][1] um 2
        V.S.Lots.Add(new(own,"pea",1,1,V.F.Day,keep){Line=tasty.Id});  // ↳ Ergänzt new(own,"pea",1,1,V.F.Day,keep… in V.S.Lots
        V.S.Lots.Add(new(trade,"pea",1,1,V.F.Day,keep));  // ↳ Ergänzt new(trade,"pea",1,1,V.F.Day,keep… in V.S.Lots
        Must(tasty.Score(Trait.Taste)==4&&V.TastePercent(V.FindLot(own)!)==10&&V.TastePercent(V.FindLot(trade)!)==0,"Vorbereitete Linie mit feinem Geschmack");  // ↳ Prüft „Vorbereitete Linie mit feinem Geschmack“
        foreach(var frame in TasteAtStand(ValleyStore.Encode(V)))yield return frame;  // ↳ Dieselbe Lagerlage getrennt für Stand und Dorfrunde prüfen.
        Open("shop");yield return 0;Hit("Lieferungen");yield return 0;yield return 0;  // ↳ Ruft Open mit "shop" auf
        Must(Panel=="freight"&&Ui.SlipNotes.Contains("Geschmack +10 %")&&Ui.SlipNotes.Contains($"#{trade}   ·   bis Tag {keep}")&&Ui.SlipNotesFit,  // ↳ Prüft Panel=="freight"&&Ui.SlipNotes…
            "Ladeschein nennt den Geschmack · "+string.Join(" | ",Ui.SlipNotes));  // ↳ Übergibt "Ladeschein nennt den Geschmack · "+string…
        regions=Ui.AuditPremium();  // ↳ Setzt regions auf Ui.AuditPremium()
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Hit("Dorfrunde starten");yield return 0;  // ↳ Löst „Dorfrunde starten“ im Test aus
        Must(V.Trip!=null,"Dorfrunde gestartet · "+V.Message);  // ↳ Prüft V.Trip!=null
        var tour=V.Trip!;  // ↳ Initialisiert tour mit V.Trip!
        decimal due=tour.Lines.Sum(l=>l.Value);  // ↳ Initialisiert due mit die Summe für tour.Lines
        Must(tour.Lines.Count==2&&tour.Lines.Any(l=>l.Lot==own),"Dorfrunde mit beiden Chargen");  // ↳ Prüft „Dorfrunde mit beiden Chargen“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.Trip==null&&V.F.Money==cash+due&&V.FindLot(own)==null&&V.FindLot(trade)==null,"Verkauf zum Preis des Ladescheins");  // ↳ Prüft „Verkauf zum Preis des Ladescheins“
        GD.Print("OK GESCHMACK 3D · Ladeschein nennt „Geschmack +10 %“ für die eigene Linie, Handelssaat daneben mit Nummer und Haltbarkeit, ",  // ↳ Gibt "OK GESCHMACK 3D · Ladeschein… aus
            "Dorfrunde gestartet, Speichern und Laden unterwegs, Kasse +",Euro.Show(due)," wie geplant · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Dorfrunde gestartet, Speichern und Laden…

        phase="Verwerfen";  // ↳ Setzt phase auf "Verwerfen"
        // Erst der zweite Klick entfernt freie Saat. Die Linie bleibt im Zuchtbuch.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var store=V.Diary.Bank??=new();  // ↳ Initialisiert store mit V.Diary.Bank??=new()
        var spare=new Strain{Id=store.Next+1,Crop="pea",Genes=sweet,Dam=store.Next,Generation=1,Filial=2,Born=V.F.Day,Last=V.F.Day,Seeds=3,Grade=3,Saved=3};  // ↳ Initialisiert spare mit ein neues Objekt vom Typ Strain
        store.Next+=2;store.Lines.Add(spare);store.Bred++;store.Top=Math.Max(store.Top,1);V.F.Seeds["pea"]+=3;  // ↳ Ergänzt store.Next um 2
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        Hit("Saatposten "+spare.Id);yield return 0;  // ↳ Ruft Hit mit "Saatposten "+spare.Id auf
        string ask=Ui.ControlTip("Saat verwerfen");  // ↳ Initialisiert ask mit Ui.ControlTip("Saat verwerfen")
        Must(Ui.HasAction("Saat verwerfen")&&ask.Contains("3 Saatportionen")&&ask.Contains("bleibt im Zuchtbuch")&&ask.Contains("Verlust"),"Verwerfen nennt die Folgen · "+ask);  // ↳ Prüft Ui.HasAction("Saat verwerfen"…
        Hit("Saat verwerfen");yield return 0;  // ↳ Löst „Saat verwerfen“ im Test aus
        Must(spare.Seeds==3&&V.F.Seeds["pea"]>=3,"Erster Klick fragt nur nach");  // ↳ Prüft „Erster Klick fragt nur nach“
        regions=Ui.AuditPremium();  // ↳ Setzt regions auf Ui.AuditPremium()
        Hit("Saat verwerfen");yield return 0;  // ↳ Löst „Saat verwerfen“ im Test aus
        Must(spare.Seeds==0&&V.Line(spare.Id)!=null&&V.BreedingLog(spare.Id).Any(n=>n.Text=="3 Saatportionen verworfen")&&  // ↳ Prüft spare.Seeds==0&&V.Line(spare.Id…
            !Ui.HasAction("Saat verwerfen")&&Ui.BlockReason("Saat verwerfen").Contains("keine Saat"),"Saat verworfen · "+V.Message);  // ↳ Ergänzt die Argumente von Must
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.Line(spare.Id) is {Seeds:0,Saved:3}&&V.BreedingRecord().Lines==1,"Zuchtbuch nach dem Laden");  // ↳ Prüft „Zuchtbuch nach dem Laden“
        GD.Print("OK VERWERFEN 3D · Saatgutbank nennt Portionen, Zuchtbuch und Verlust, erster Klick fragt nach, zweiter verwirft 3 Saatportionen, ",  // ↳ Gibt "OK VERWERFEN 3D · Saatgutbank… aus
            "Linie und Zuchthistorie bleiben, Schaltfläche danach mit Sperrgrund, Speichern und Laden · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Linie und Zuchthistorie bleiben,…

        phase="Ansehen";  // ↳ Setzt phase auf "Ansehen"
        // Nach mehreren Zuchtjahren steigen Ansehen und Auswahl auf vier Nachkommen ab dem Rang Geschätzter Hof.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        int oldText=Desk.Text;Desk.Text=120;  // ↳ Die zusätzliche Zeile neben dem Rang muss auch bei großer Schrift passen.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;  // ↳ Maßstab ist der sichtbare Rang eines neuen Hofes.
        Must(Ui.ChronicleSelection=="1 von 3"&&V.SelectionPool==3,"Erste Auslese neben dem Rang");  // ↳ Der Einstieg braucht keine Auszeichnung.
        Ui.AuditPremium();Open("");yield return 0;Desk.Text=oldText;  // ↳ Den bestehenden Langzeitfall unverändert vorbereiten.
        var lineage=V.Diary.Bank??=new();  // ↳ Initialisiert lineage mit V.Diary.Bank??=new()
        lineage.Bred=60;lineage.Crossed=50;lineage.Named=8;lineage.Stable=10;lineage.Top=10;lineage.Rare=8;lineage.Mutations=3;  // ↳ Setzt lineage.Bred auf 60
        GrowDay();yield return 0;  // ↳ Ruft GrowDay auf
        int rank=V.Standing().Rank,pool=V.SelectionPool;  // ↳ Legt rank, pool vom Typ int an
        Must(rank>=2&&pool==Genome.PoolAt(rank)&&pool>=4,"Rang nach Jahren der Zucht · "+V.Standing().Title);  // ↳ Prüft rank>=2&&pool==Genome.PoolAt…
        foreach(var f in SeedMenu())yield return f;  // ↳ Verarbeitet jedes f aus SeedMenu()
        Hit("Saatgutbank");yield return 0;  // ↳ Löst „Saatgutbank“ im Test aus
        string wide=Ui.ControlTip("Auslese Ertrag");  // ↳ Initialisiert wide mit Ui.ControlTip("Auslese Ertrag")
        Must(wide.Contains($"der beste von {pool} Nachkommen")&&(pool==5||wide.EndsWith("Ab dem Rang Musterhof von 5."))&&Ui.SeedBankTipFits(wide),"Saatgutbank nennt die größere Auslese · "+wide);  // ↳ Prüft wide.Contains($"der beste von…
        Hit("Auslese Ertrag");yield return 0;  // ↳ Löst „Auslese Ertrag“ im Test aus
        Must(V.Selection("pea")==Trait.Yield&&Ui.SeedBankCaption=="ERBANLAGEN   ·   AUSLESE ERTRAG","Auslese gewählt");  // ↳ Prüft „Auslese gewählt“
        regions=Ui.AuditPremium();  // ↳ Setzt regions auf Ui.AuditPremium()
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(V.SelectionPool==pool&&V.Selection("pea")==Trait.Yield,"Nach dem Laden gleich");  // ↳ Prüft „Nach dem Laden gleich“
        var savedFame=ValleyStore.Encode(V);Desk.Text=120;  // ↳ Geprüft wird ein höherer Rang nach dem Laden.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;  // ↳ Vom Hofbuch führt ein Klick zur Auslese des eigenen Rangs.
        Must(Ui.ChronicleSelection==$"1 von {pool}"&&savedFame.SequenceEqual(ValleyStore.Encode(V)),"Auslese der Saatgutbank auch in der Chronik");  // ↳ Die Anzeige verändert weder Ansehen noch Zuchtwahl.
        Ui.AuditPremium();Open("");yield return 0;Desk.Text=oldText;  // ↳ Die weiteren Prüfungen erhalten ihren bisherigen Schriftgrad.
        GD.Print($"OK RANGAUSLESE · Hofchronik und Saatgutbank, 1 von 3 bis 1 von {pool}, nach Laden bei 120 %");  // ↳ Beide tatsächlich geprüften Stufen nennen.
        GD.Print("OK ANSEHEN 3D · Rang ",V.Standing().Title," nach Jahren der Zucht, Saatgutbank nennt die Auslese aus ",pool," Nachkommen",  // ↳ Gibt „OK ANSEHEN 3D · Rang “ aus
            pool<5?" und den Rang für 5":"",", Hinweis passt in eine Zeile, Speichern und Laden · ",regions," Bedienflächen ohne Überlagerung");  // ↳ Übergibt pool<5?" und den Rang für 5":""
        var saved=ValleyStore.Decode(freshSeed);  // ↳ Vom unverbrauchten Mutterposten ausgehen.
        for(int n=0;n<4*saved.F.Options.Length;n++){var day=saved.Finish();Must(day.Ok,day.Message);}  // ↳ Dieselben Portionen vier volle Jahreszeiten lagern.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(saved)));yield return 0;  // ↳ Die gealterte Saat erneut laden.
        foreach(var f in SeedMenu())yield return f;  // ↳ Über die normale Saatpalette zur Erbse wechseln.
        Hit("Saatgutbank");yield return 0;  // ↳ Die Lagerung vor der Aussaat ansehen.
        Hit("Saatposten "+motherId);yield return 0;  // ↳ Die eigene Linie statt der Handelssaat ansehen.
        Must(Ui.SeedCondition.Contains("Keimkraft reduziert")&&V.Line(motherId)!.Seeds==stock,"Saatlager · "+Ui.SeedCondition);  // ↳ Kein Verbrauch durch die Vorschau.
        Hit("Saat wählen");yield return 0;  // ↳ Auch ältere Saat lässt sich gezielt auswählen.
        Must(V.ChosenSeed("pea")==motherId&&V.Line(motherId)!.Seeds==stock,"Wahl erhält Vorrat");  // ↳ Wählen verbraucht keine Portion.
        GD.Print("OK SAATLAGER · vier Jahreszeiten, geladene Saatgutbank, verminderte Keimkraft und Wahl ohne Verbrauch");  // ↳ Prüft den Spielerweg bis zur Postenwahl.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
    }  // ↳ Ende von BreedingChecks
}  // ↳ Ende von Main
