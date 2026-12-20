using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Ergänzt Main um die Probe der Stallausstattung
{  // ↳ Beginn von Main
    // BP-050.04, 051.02, 053.01, 053.03 · Bedient die Seite „Ausstattung“ im Hühnerstall mit echten Klicks:
    // Futterautomat füllen und leeren, einstreuen, Tank füllen, Rinne reinigen und öffnen, nasse Stelle
    // erneuern, eine Glucke wählen und Bruteier markieren. Zwischendurch wird gespeichert und geladen.
    IEnumerable<int> CoopGearChecks(){  // ↳ Definiert CoopGearChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Probe außerhalb des Testhofs ab
        phase="Stallausstattung";  // ↳ Setzt phase auf "Stallausstattung"
        void Do(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Führt einen Gang aus und wartet sein Ende ab
        Open("");LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Frischer Testhof mit Startkasse
        Must(Act(V.Build("coop",new(-9,0))),"Stall gebaut");  // ↳ Prüft „Stall gebaut“
        int coop=V.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit der Nummer des neuen Stalls
        foreach(var bird in new[]{"hen","hen","rooster"})Do(V.Poultry(coop,bird));  // ↳ Zwei Hennen und ein Hahn wie in der Personalprobe
        Must(Act(V.Game.Buy("wheat",20)),"Futter gekauft");  // ↳ Prüft „Futter gekauft“
        Flock Herd()=>V.S.Flocks.Single();  // ↳ Liest die Herde nach jedem Laden neu
        int controls=0;  // ↳ Zählt die geprüften Bedienflächen
        IEnumerable<int> Gear(){  // ↳ Öffnet den Stall wie im Spiel und wechselt zur Seite „Ausstattung“
            Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Über die Gebäudekarte in den Stall
            Must(Panel=="flock"&&!Ui.CoopGearShown&&Ui.HasAction("Seite Ausstattung"),"Stall öffnet auf der Seite Hühner");  // ↳ Jeder Besuch beginnt bei den Tieren
            Hit("Seite Ausstattung");yield return 0;  // ↳ Löst „Seite Ausstattung“ im Test aus
            Must(Ui.CoopGearShown&&Ui.HasAction("Seite Hühner"),"Seite Ausstattung");  // ↳ Prüft „Seite Ausstattung“
            controls+=Ui.AuditPremium();  // ↳ Prüft Lage und Überlagerung aller Bedienflächen dieser Ansicht
        }  // ↳ Ende von Gear
        void Night(){  // ↳ Versorgt den Stall wie ein sorgfältiger Hof und schließt den Tag ab
            var f=Herd();  // ↳ Initialisiert f mit der aktuellen Herde
            if(f.Feed<f.Need)Do(V.Poultry(coop,"feed"));  // ↳ Füllt den Trog aus dem Weizenvorrat auf
            if(f.Water<f.Need)Do(V.Poultry(coop,"water"));  // ↳ Füllt die Rinne, falls der Tank nicht reicht
            if(!f.Cared)Do(V.Poultry(coop,"care"));  // ↳ Pflegt die Tiere
            var dawn=V.Finish();Must(dawn.Ok,dawn.Message);  // ↳ Schließt den Tag mit den normalen Regeln ab
        }  // ↳ Ende von Night

        // Neue Ausstattung: Der Tank verlangt Einstreu, Einstreuen ist die Haupthandlung, leerer Automat gibt nichts her.
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Must(Ui.Locked("Tank füllen")&&Ui.TipFor("Tank füllen")=="Streue den Stall zuerst ein. Unter der Tanktränke wird der Boden nass."&&  // ↳ Prüft die Sperre des Tanks
            Ui.RoleOf("Einstreuen")==FaceRole.Primary&&Ui.Locked("Entnehmen")&&Ui.TipFor("Entnehmen")=="Im Futterautomaten liegen nur 0 g."&&  // ↳ Prüft Haupthandlung und leeren Behälter
            Ui.Widget<HSlider>("coop.grams").Value==1000,"Neue Ausstattung · erst einstreuen, Vorgabe 1 kg");  // ↳ Die Menge beginnt bei einem Kilogramm

        // BP-050.04 · 1 kg einfüllen, 200 g entnehmen. Behälter und Trog halten danach 800 g, auch nach dem Laden.
        Hit("Einfüllen");Drain();yield return 0;  // ↳ Löst „Einfüllen“ im Test aus
        Must(Herd().Feeder is {Bin:250,Sack:500}&&Herd().Feed==1&&V.F.Items["wheat"]==18,  // ↳ Zwei Portionen angebrochen, eine Portion rutscht in den Trog
            $"1 kg eingefüllt · Behälter {Herd().Feeder?.Bin} g, Anbruch {Herd().Feeder?.Sack} g, Trog {Herd().Feed}");  // ↳ Nennt die Mengen bei einer Abweichung
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Ui.Widget<HSlider>("coop.grams").Value=200;yield return 0;  // ↳ Stellt am Regler 200 g ein
        Must(Ui.HasAction("Entnehmen"),"200 g entnehmbar · "+Ui.TipFor("Entnehmen"));  // ↳ Prüft „200 g entnehmbar“
        Hit("Entnehmen");Drain();yield return 0;  // ↳ Löst „Entnehmen“ im Test aus
        int Held()=>(Herd().Feeder?.Bin??0)+Herd().Feed*Flock.PortionGrams;  // ↳ Futter in Behälter und Trog zusammen
        Must(Herd().Feeder is {Bin:50,Sack:700}&&Held()==800,$"200 g entnommen · zusammen {Held()} g");  // ↳ Prüft Behälter, Anbruch und Summe
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt den Hof
        Must(Held()==800&&Herd().Feeder is {Bin:50,Sack:700},"800 g nach dem Laden");  // ↳ Prüft „800 g nach dem Laden“

        // BP-053.01 · Einstreuen, dann den Tank füllen. Ist die Kanne leer, geht die Figur zuerst zum Brunnen.
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit der Kasse vor dem Kauf
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Hit("Einstreuen");Drain();yield return 0;  // ↳ Löst „Einstreuen“ im Test aus
        Must(V.F.Money==cash-Flock.BedPrice&&Herd().Litter is {Wet:0,Manure:0},"Frisch eingestreut für 6,00 €");  // ↳ Prüft „Frisch eingestreut für 6,00 €“
        decimal stock=V.S.Water.Can+V.S.Water.Well;  // ↳ Initialisiert stock mit Kanne und Brunnen vor dem Tankgang
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Hit("Tank füllen");Drain();yield return 0;  // ↳ Löst „Tank füllen“ im Test aus
        var drinker=Herd().Drinker;  // ↳ Initialisiert drinker mit der Tanktränke
        Must(drinker is {Shut:false,Tank:>0}&&Herd().Water==Herd().Need&&stock-V.S.Water.Can-V.S.Water.Well==drinker.Tank+Herd().Water,  // ↳ Was die Kanne hergab, liegt in Tank und Rinne
            $"Tank gefüllt · Tank {drinker?.Tank} l, Rinne {Herd().Water} l");  // ↳ Nennt die Mengen bei einer Abweichung

        // Eine versorgte Nacht: Die Hennen legen zwei befruchtete Eier, die Rinne wird benutzt, die Einstreu darunter feucht.
        Night();yield return 0;  // ↳ Ruft Night auf
        Must(Herd().Drinker is {Dirt:1}&&Herd().Litter is {Wet:1}&&Herd().Eggs.Count(e=>e.Fertile)==2,"Erste Nacht · Rinne benutzt, Stelle feucht, zwei befruchtete Eier");  // ↳ Prüft die erste Nacht

        // BP-053.03 · Rinne reinigen sperrt den Zulauf. Die Seite „Hühner“ verweist darauf, das Öffnen führt.
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Hit("Rinne reinigen");Drain();yield return 0;  // ↳ Löst „Rinne reinigen“ im Test aus
        Must(Herd().Drinker is {Shut:true,Dirt:0}&&Herd().Water==0,"Rinne gereinigt, Zulauf gesperrt");  // ↳ Prüft „Rinne gereinigt, Zulauf gesperrt“
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Öffnet den Stall auf der Seite „Hühner“
        Must(Ui.Locked("Tränke füllen")&&Ui.TipFor("Tränke füllen")=="Der Zulauf ist zur Reinigung gesperrt. Öffne ihn unter Ausstattung.","Seite Hühner verweist auf den Zulauf");  // ↳ Prüft den Verweis
        controls+=Ui.AuditPremium();  // ↳ Prüft auch die Seite „Hühner“ mit gesperrter Tränke
        Hit("Seite Ausstattung");yield return 0;  // ↳ Löst „Seite Ausstattung“ im Test aus
        Must(Ui.RoleOf("Zulauf öffnen")==FaceRole.Primary,"Zulauf öffnen führt");  // ↳ Prüft „Zulauf öffnen führt“
        int tank=Herd().Drinker!.Tank;  // ↳ Initialisiert tank mit dem Tankinhalt vor dem Öffnen
        Hit("Zulauf öffnen");Drain();yield return 0;  // ↳ Löst „Zulauf öffnen“ im Test aus
        Must(Herd().Drinker is {Shut:false} open&&open.Tank==tank-Herd().Need&&Herd().Water==Herd().Need,"Zulauf offen, der Tank sinkt genau um das nachgelaufene Wasser");  // ↳ Prüft Tank und Rinne nach dem Öffnen

        // BP-053.01 · Nur die nasse Stelle unter der Tränke erneuern: ein Viertel des Preises, nur diese Portion auf den Mist.
        cash=V.F.Money;int dung=Herd().Litter!.Dung[0];  // ↳ Merkt Kasse und Kot im Feld unter der Tränke
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        Hit("Nasse Stelle erneuern");Drain();yield return 0;  // ↳ Löst „Nasse Stelle erneuern“ im Test aus
        Must(V.F.Money==cash-Flock.FieldPrice&&Herd().Litter is {Wet:0} straw&&straw.Dung[0]==0&&straw.Dung[1]==dung&&straw.Manure==Flock.FieldStraw+dung,  // ↳ Prüft Preis, Feld und Mist
            "Nasse Stelle für 1,50 € erneuert, nur diese Portion auf dem Mist");  // ↳ Übergibt die Beschreibung

        // BP-051.02 · Die zweite Henne als Glucke wählen und beide befruchteten Eier markieren.
        foreach(var frame in Gear())yield return frame;  // ↳ Öffnet die Seite „Ausstattung“
        var hens=Herd().Birds.Where(b=>b.Adult&&!b.Male).ToList();  // ↳ Initialisiert hens mit den erwachsenen Hennen
        Must(hens.Count==2&&Ui.HasAction("Glucke "+hens[1].Id)&&Ui.HasAction("Bruteier markieren"),"Glucke wählbar");  // ↳ Prüft „Glucke wählbar“
        Hit("Glucke "+hens[1].Id);yield return 0;  // ↳ Wählt die zweite Henne
        Hit("Bruteier markieren");Drain();yield return 0;  // ↳ Löst „Bruteier markieren“ im Test aus
        Must(Herd().Nest is {Eggs.Count:2} nest&&nest.Hen==hens[1].Id&&Herd().Eggs.Count==0,"Zwei Bruteier unter der gewählten Glucke");  // ↳ Prüft Glucke und Bruteier
        Night();yield return 0;  // ↳ Die Glucke legt nicht, die andere Henne legt ins Nachbarnest
        Must(Herd().Nest is {} warm&&warm.Eggs.All(e=>e.Nights==1)&&Herd().Eggs.Count==1,"Glucke legt nicht, Bruteier zählen ihre Nacht");  // ↳ Prüft die Brutnacht
        int stored=V.F.Amount("egg");  // ↳ Initialisiert stored mit den Eiern im Lager
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Öffnet den Stall auf der Seite „Hühner“
        Hit("Eier sammeln");Drain();yield return 0;  // ↳ Löst „Eier sammeln“ im Test aus
        Must(V.F.Amount("egg")==stored+1&&Herd().Clutch==2&&Herd().Eggs.Count==0,"Nur das Ei aus dem Nachbarnest im Lager");  // ↳ Bruteier bleiben liegen
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichert und lädt mitten in der Brut
        Must(Herd().Nest is {} kept&&kept.Hen==hens[1].Id&&kept.Eggs.All(e=>e.Nights==1),"Brutzeit nach dem Laden erhalten");  // ↳ Prüft „Brutzeit nach dem Laden erhalten“
        int birds=Herd().Birds.Count;  // ↳ Initialisiert birds mit dem Bestand vor dem Schlüpfen
        Night();Night();yield return 0;  // ↳ Zwei weitere versorgte Nächte
        Must(Herd().Nest==null&&Herd().Birds.Count==birds+2&&Herd().Birds.Count(b=>!b.Adult)==2,"Zwei Küken nach drei versorgten Nächten");  // ↳ Prüft das Schlüpfen

        var issues=Ui.FaceIssues.Where(i=>i.Contains(" · flock · ")).ToList();  // ↳ Befunde der Bedienregeln in beiden Seiten des Stalls
        Must(issues.Count==0,"Bedienregeln im Stall · "+string.Join(" / ",issues));  // ↳ Prüft gekürzte Beschriftung, Haupthandlungen, Trefferflächen und Kontraste
        GD.Print("OK STALLPFLEGE · Seite Ausstattung im Hühnerstall · Futterautomat 1 kg eingefüllt und 200 g entnommen, Behälter und Trog 800 g auch nach dem Laden · ",  // ↳ Gibt das Ergebnis aus
            "eingestreut für 6,00 €, nasse Stelle für 1,50 € mit nur dieser Portion auf dem Mist · Tank erst nach dem Einstreuen, Rinne gereinigt und bis zum Öffnen gesperrt, ",  // ↳ Ergänzt Einstreu und Tränke
            "Tank sinkt um das nachgelaufene Wasser · zwei Bruteier unter der gewählten Glucke, ein Ei aus dem Nachbarnest ins Lager, Brutzeit nach dem Laden erhalten, ",  // ↳ Ergänzt das Brutnest
            "zwei Küken nach drei versorgten Nächten · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Ergänzt die geprüften Bedienflächen
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Hinterlässt einen frischen Hof ohne offenes Fenster
    }  // ↳ Ende von CoopGearChecks
}  // ↳ Ende von Main
