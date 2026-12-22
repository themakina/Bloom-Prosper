using static Tal.PlantGuidance;  // ↳ Importiert Tal.PlantGuidance
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    PlantHistory? lossQuery;  // ↳ Nur eine unverbindliche Frage für den ausgewählten Bestand merken.
    int lossQueryDay;  // ↳ Beim Tageswechsel nie eine frühere Frage übernehmen.
    int selectedShoot;  // ↳ Legt selectedShoot vom Typ int an
    internal static string PodStatus(Tile bed){  // ↳ Definiert die Aktion PodStatus.
        string stage=WorldView.PhaseOf(bed) switch{  // ↳ Ergänzt SpecimenPage um string stage=WorldView.PhaseOf(bed)…
            0=>"Saat im Boden",  // ↳ Ergänzt SpecimenPage um 0=>"Saat im Boden",
            1=>"Keimlinge",  // ↳ Ergänzt SpecimenPage um 1=>"Keimlinge",
            2=>bed.Round>0?"Pflanzen treiben wieder aus":"Blätter wachsen",  // ↳ Ergänzt SpecimenPage um 2=>bed.Round>0?"Pflanzen treiben…
            3=>"Blüten und junge Hülsen",  // ↳ Ergänzt SpecimenPage um 3=>"Blüten und junge Hülsen",
            _=>"Hülsen erntereif"  // ↳ Ergänzt SpecimenPage um _=>"Hülsen erntereif"
        };  // ↳ Ende von SpecimenPage
        return $"{stage}   ·   Ernte {bed.Round+1} von {bed.Definition.Cycles}";  // ↳ Verknüpft die sichtbare Phase mit dem tatsächlich nächsten Erntedurchgang.
    }  // ↳ Ende von SpecimenPage
    void SpecimenPage(Site place,Tile t)  // ↳ Definiert die Aktion SpecimenPage
    {  // ↳ Beginn von SpecimenPage
        var r=V.History(t);  // ↳ Initialisiert r mit V.History(t)
        var layout=Planting.For(t);  // ↳ Initialisiert layout mit Planting.For(t)
        int n=layout.Plants;  // ↳ Initialisiert n mit layout.Plants
        selectedShoot=Math.Clamp(selectedShoot,0,n-1);  // ↳ Setzt selectedShoot auf den begrenzten Wert aus (selectedShoot,0,n-1)
        var s=V.Specimen(t,selectedShoot);  // ↳ Initialisiert s mit V.Specimen(t,selectedShoot)
        var p=V.RootLocation(t,selectedShoot);  // ↳ Initialisiert p mit V.RootLocation(t,selectedShoot)
        var m=V.Climate.At(p,t.Id,place.Kind=="glass");  // ↳ Initialisiert m mit V.Climate.At(p,t.Id,place.Kind=="glass")
        int gone=0;  // ↳ Initialisiert gone mit 0
        T(Valley.Content.Goods[t.Crop].Name+"   /   Einzelpflanzen",671,192,382,22,Ink,false,true);  // ↳ Lässt neben dem Namen Platz für das Versetzen.
        if(place is {Kind:"bed",Owner:0})Button(1063,171,192,39,"Versetzen",()=>OpenPlantPlace(t),size:17,control:"Pflanze versetzen",advice:"Wähle eine Nummer und verschiebe die Pflanze in diesem Beet.");  // ↳ Prüft die Bedingung (place is…
        string legend=t.Crop is "bean" or "pea"?PodStatus(t)+"   ·   Wuchs %   ·   ! belastet   × tot":"Nummer und Wuchs in % des Normalwerts   ·   ! belastet    × abgestorben";  // ↳ Erklärt bei Hülsenfrüchten die zweite Ernte und behält die Zeichen für Pflanzenschäden.
        T(legend,671,228,783,17,Fade);  // ↳ Zeigt Phase und Zeichenerklärung im Bestand über der Pflanzenauswahl.
        // Höchstens sechs Reihen passen über die Karte der gewählten Pflanze. Ein Beet mit wenigen Spalten und vielen Pflanzen,
        // etwa 25 Pflanzen in vier Spalten, verteilt sich deshalb auf mehr Spalten. Vorher lief die siebte Reihe in die Karte (BP-105.04).
        int across=n>42?7:Math.Max(layout.Across,(n+5)/6);  // ↳ Wie im Beet angeordnet, solange sechs Reihen reichen.
        int width=Math.Min(168,788/across);  // ↳ Initialisiert width mit den kleineren Wert aus (168,788/across)
        int start=selectedShoot/42*42;  // ↳ Initialisiert start mit selectedShoot/42*42
        if(n>42){  // ↳ Führt den Zweig aus, wenn n>42
            Button(1270,173,48,35,"‹",()=>selectedShoot=Math.Max(0,start-42),blocked:start==0?"Erste Seite":null,control:"Pflanzen zurück");  // ↳ Bietet „‹“ als Aktion an
            T($"{start+1}–{Math.Min(n,start+42)}",1320,191,82,15,Green,true);  // ↳ Ruft T auf
            Button(1406,173,48,35,"›",()=>selectedShoot=Math.Min(n-1,start+42),blocked:start+42>=n?"Letzte Seite":null,control:"Pflanzen weiter");  // ↳ Bietet „›“ als Aktion an
        }  // ↳ Ende von Bedingung n>42
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            var data=V.Specimen(t,i);  // ↳ Initialisiert data mit V.Specimen(t,i)
            if(data.Dead)gone++;  // ↳ Erhöht gone um eins, falls data.Dead
            if(i<start||i>=start+42)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i<start||i>=start+42
            int slot=i;  // ↳ Initialisiert slot mit i
            string label=(data.Dead?"×":data.Stress>=48?"!":"")+(i+1)+(data.Dead?"  tot":" · "+data.Height+"%");  // ↳ Initialisiert label mit (data.Dead?"×":data.Stress>=48?"!":"")+(i…
            ChoiceButton(669+(i-start)%across*width,251+(i-start)/across*43,width-5,38,label,  // ↳ Ruft ChoiceButton auf
                ()=>selectedShoot=slot,i==selectedShoot,size:15,control:"Pflanzplatz "+(i+1),  // ↳ Übergibt ()=>selectedShoot=slot
                advice:$"Stress {data.Stress} / 100 · Gewebeschaden {data.Necrosis} / 100. Anklicken für Standort und Hilfe.");  // ↳ Übergibt $"Stress {data.Stress} / 100 ·…
        }  // ↳ Ende von Zählschleife
        Card(667,522,795,103,Pine,13);  // ↳ Ruft Card auf
        string status=s.Dead?$"Zersetzung {s.Decay} %":$"Wuchs {s.Height} %";  // ↳ Initialisiert status mit je nach s.Dead entweder $"Zersetzung {s… oder $"Wuchs {s…
        T($"Nr. {selectedShoot+1}    ·    {status}    /    Stress {s.Stress}    /    Gewebeschaden {s.Necrosis} von 100",682,550,761,18,Milk,false,true);  // ↳ Ruft T auf
        T($"Wurzel {p.X} / {p.Z}    ·    {m.SunHours:0.0} h Licht    ·    {m.Breeze:0.0} m/s Wind    ·    {m.GroundTemperature:0.0} °C Boden",682,579,762,17,Mint);  // ↳ Ruft T auf
        var reading=V.InspectPlant(t);  // ↳ Verwendet dieselbe Standortprüfung für Empfehlung und Diagnose.
        string advice="Narben bleiben nach der Erholung.";  // ↳ Behält den allgemeinen Hinweis bei ausreichender Versorgung bei.
        if(!s.Dead&&!t.Ready&&place is {Kind:"bed",Owner:0}&&reading.Causes.HasFlag(Injury.Nutrition)){  // ↳ Bietet eine konkrete Reaktion bei Nährstoffmangel im eigenen Beet an.
            var roots=V.RootOverlap(t,selectedShoot,V.PlantPlaces(t));  // ↳ Prüft die aktuell ausgewählte Pflanze am gespeicherten Platz.
            if(roots.Previous>0)advice=$"Wurzeln mit Nr. {roots.Nearest+1} geteilt. Versetzen → Mehr Platz.";  // ↳ Nennt die betroffene Nachbarpflanze und den Weg zur Vorschau.
        }  // ↳ Ende der individuellen Empfehlung.
        T($"{n-gone} von {n} leben    ·    Ernteprognose {V.Game.HarvestUnits(t)} Stück    ·    {advice}",682,606,762,16,Sub);  // ↳ Zeigt die Empfehlung unter den Messwerten.

        string help=r?.Shoots==null?"Ab dem ersten Tageswechsel siehst du individuelle Messwerte. Jeder Platz beginnt mit 100 %.":  // ↳ Initialisiert help mit je nach r?.Shoots==null entweder "Ab dem ersten… oder s.Dead?"Abgestorb…
            s.Dead?"Abgestorben. Das Gewebe wird zu Humus. Schäden im Beet durch "+DamageNames(r.Scars)+". Die übrigen Pflanzen weiter versorgen.":  // ↳ Ergänzt den Wert für help
            Diagnosis(reading.Causes,r);  // ↳ Ruft Diagnosis auf
        if(!t.Ready&&r!=null&&V.Nature.Damage==3&&n-gone==1&&Valley.LastShoot(r))LossChoice(t,r);  // ↳ Erst bei akuter Gefährdung des letzten Triebs eine Ausnahme anbieten.
        else Hint(help,673,651,772,Ink,17,21);  // ↳ Alle anderen Bestände behalten die normale Diagnose.  // ↳ Ruft Hint auf
        CareButton("nurse",place.At);  // ↳ Ruft CareButton auf
    }  // ↳ Ende von SpecimenPage
    void LossChoice(Tile t,PlantHistory history){  // ↳ Ausnahme für genau diese Nacht mit getrennter Bestätigung.
        var block=V.LossBlock(t);int day=F.Day;bool allowed=history.LossDay==day;  // ↳ Nach einem neuen Vertrag den aktuellen Sperrgrund anzeigen.
        bool ask=!allowed&&block==null&&lossQuery==history&&lossQueryDay==day;  // ↳ Nur derselbe Bestand und derselbe Tag dürfen bestätigt werden.
        if(!ask)lossQuery=null;  // ↳ Die Frage nicht auf einen anderen Bestand übertragen.
        string note=block??(ask||allowed?"Nur diese Nacht · Stirbt die letzte Pflanze, gehen Ernte und Saat verloren.":"Letzte Pflanze schwer geschädigt. Die Mindesternte bleibt geschützt.");  // ↳ Eindeutige Folge vor dem zweiten Klick.
        T(note,672,650,776,17,block==null&&!allowed&&!ask?Ink:Rust);  // ↳ Aktuelle Schutzlage neben der Bestandsanzeige.
        if(allowed){  // ↳ Die Wahl noch vor der Nacht rückgängig machen.
            Button(670,679,379,42,"Mindesternte schützen",()=>App.Act(V.PermitLoss(t,history,day,false)),size:17,control:"Ausfall widerrufen");  // ↳ Rücknahme ist auch bei inzwischen gesperrtem Bestand möglich.
        }else if(ask){  // ↳ Zweiter Klick an anderer Stelle gegen unbeabsichtigten Doppelklick.
            Button(670,679,379,42,"Schutz behalten",()=>lossQuery=null,size:17,control:"Schutz behalten");  // ↳ Abbruch ohne Änderung der Spielwelt.
            Button(1062,679,392,42,"Nur heute · Ausfall zulassen",()=>{  // ↳ Erst diese Schaltfläche erlaubt den möglichen Ausfall.
                lossQuery=null;App.Act(V.PermitLoss(t,history,day,true));  // ↳ Der Kern prüft Verträge und Aufgaben nochmals.
            },size:17,control:"Ausfall zulassen");  // ↳ Keine automatische Freigabe durch eine Pflegeaktion.
        }else Button(670,679,379,42,"Totalausfall prüfen",()=>{lossQuery=history;lossQueryDay=day;},blocked:block,size:17,control:"Totalausfall prüfen");  // ↳ Aufrufen und Lesen haben keine Wirkung auf die Kultur.
    }  // ↳ Ende der bedingten Freigabe.
}  // ↳ Ende von Hud
