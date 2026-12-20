using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Liest das liegende Obst am aktiven Baummodell.
{  // ↳ Beginn von WorldView
    internal int Lying(int id,string group)=>view[id].model.GetNodeOrNull<MultiMeshInstance3D>(group)?.Multimesh.InstanceCount??0;  // ↳ Gezeichnete Früchte einer Gruppe, 0 ohne Gruppe.
}  // ↳ Ende von WorldView

public partial class Main  // ↳ Ergänzt die Spielprobe um das Fallobst.
{  // ↳ Beginn von Main
    // Fallobst im Client (BP-034.13). Ein Apfel Discovery mit Bestäuber lässt im ersten Sommer fünf Äpfel fallen. Nach
    // einer trockenen Nacht liegen drei gesunde und zwei faule Früchte sichtbar unter der Krone, und das Standortfenster
    // nennt den Stand. Der Rechtsklick auf den Baum liest das Obst auf, der Rechtsklick auf das Haus sichtet es: Drei
    // Äpfel in Güte B kommen ins Lager, zwei faule fallen weg. Speichern und Laden ändern nichts. Verderb, Regen,
    // Rollsammler, Küche und unzulässige Stände rechnet die Kernprobe (Tal.Tests --fallobst).
    IEnumerable<int> WindfallChecks(){  // ↳ Ablauf vom Fallen bis zum Lager.
        phase="Fallobst";  // ↳ Name des Abschnitts im Protokoll.
        LoadWorld(Valley.Create(263,"Oskar",true));V.F.Money=500;Open("");yield return 0;  // ↳ Derselbe Hof wie in der Kernprobe.
        void Night(){foreach(var t in V.S.Trees)t.Moisture=4;V.F.Forecast="cloud";Must(Act(V.Finish()),"Tagesabschluss");}  // ↳ Trockener Tag, beide Bäume gegossen.
        while(V.F.Day<8)Night();  // ↳ Bis zum achten Frühlingstag, die Nächte sind dann frostfrei.
        Must(V.BuildSite(new Site(0,"apple",new(-4,1),0,0){Cultivar="sort.discovery"}).Ok,"Discovery pflanzen");Drain();  // ↳ Die Figur pflanzt den Sommerapfel selbst.
        Must(V.Build("apple",new(-8,1)).Ok,"Bestäuber pflanzen");Drain();  // ↳ Apfelbaum ohne Sorte vier Meter daneben.
        Site early=V.At(new(-4,1))!,donor=V.At(new(-8,1))!;var tree=V.Fruit(early.Id)!;  // ↳ Beide Standorte und der Baumstand der Discovery.
        while(tree.Fruit==0){Must(V.F.Day<30,"Fruchtansatz im ersten Sommer");Night();}  // ↳ Bis die Discovery ansetzt.
        while(tree.Fruit>0){Night();if(V.F.Day%7==0)yield return 0;}  // ↳ Niemand pflückt, nach sieben Tagen fallen die Äpfel.
        Must(tree.Ground==5&&tree.Rotten==0&&V.Fruit(donor.Id)!.Fruit>0,$"Fünf Äpfel gefallen, Bestäuber trägt noch · {tree.Ground}/{tree.Rotten}");  // ↳ Frisch gefallen, noch gesund.
        Night();  // ↳ Eine trockene Nacht.
        Must(tree.Ground==5&&tree.Rotten==2,$"Zwei faul nach einer trockenen Nacht · {tree.Ground}/{tree.Rotten}");  // ↳ Ein Drittel von fünf, aufgerundet.
        // Im Bild: drei gesunde und zwei faule Früchte unter der Discovery, unter dem Bestäuber sein eigener Stand.
        World.Follow=false;World.Focus(WorldView.Locate(early),14);World.Pitch=.75f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Bringt die Discovery in die Bildmitte.
        void Shown(string what,int sound,int rotten){  // ↳ Vergleicht beide Baummodelle mit dem Kern.
            World.RefreshModels(V);  // ↳ Baut geänderte Modelle wie im normalen Bildwechsel neu.
            foreach(var s in new[]{early,donor}){  // ↳ Discovery und Bestäuber.
                var t=V.Fruit(s.Id)!;int lying=Math.Min(t.Ground,OrchardTree.GroundShown),bad=Math.Min(t.Rotten,lying);  // ↳ Erwartung aus dem Kern, höchstens zwölf Früchte.
                int good=World.Lying(s.Id,"Fallobst"),brown=World.Lying(s.Id,"Faules Fallobst");  // ↳ Gezeichnete Früchte beider Gruppen.
                Must(good==lying-bad&&brown==bad,$"{what} · Baum {s.Id} zeigt {good} gesund und {brown} faul, im Kern {t.Ground} davon {t.Rotten} faul");  // ↳ Das Bild folgt dem Kern.
            }  // ↳ Ende von Schleife über beide Bäume
            Must(World.Lying(early.Id,"Fallobst")==sound&&World.Lying(early.Id,"Faules Fallobst")==rotten,$"{what} · Discovery mit {sound} gesunden und {rotten} faulen Früchten");  // ↳ Erwartete Zahl unter der Discovery.
        }  // ↳ Ende von Shown
        Shown("Nach der trockenen Nacht",3,2);  // ↳ Gesunde in Sortenfarbe, faule braun.
        Shot("fallobst");  // ↳ Bildprobe nur auf ausdrücklichen Wunsch (--tal-diagnose=fallobst).
        // Standortfenster: Fallobst steht zwischen Winterruhe und Schnitt.
        Ui.OpenNature(early);yield return 0;yield return 0;  // ↳ Öffnet „Natur“ an der Discovery.
        string note=Ui.TreeNote(early);  // ↳ Text unter „Bewuchs und Boden“.
        Must(Panel=="nature"&&note.Contains(". Fallobst: 5 Äpfel, 2 davon faul. Der Schnitt"),"Standortfenster · "+note);  // ↳ Zahl und Anteil fauler Früchte.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        // Speichern und Laden mit liegendem Obst: gleicher Stand, gleiches Bild.
        var saved=ValleyStore.Encode(V);  // ↳ Spielstand mit Fallobst am Boden.
        LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;yield return 0;  // ↳ Lädt den gespeicherten Hof.
        early=V.At(new(-4,1))!;donor=V.At(new(-8,1))!;tree=V.Fruit(early.Id)!;  // ↳ Standorte im geladenen Hof.
        Must(ValleyStore.Encode(V).SequenceEqual(saved)&&tree is {Ground:5,Rotten:2},"Fallobst nach dem Laden");  // ↳ Bytegleich.
        Shown("Nach dem Laden",3,2);  // ↳ Das Bild folgt dem geladenen Stand.
        // Rechtsklick auf den Baum: „Fallobst auflesen“ steht vorn und nennt die faulen Früchte.
        World.Follow=false;World.Focus(WorldView.Locate(early),14);World.Pitch=.75f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Dieselbe Ansicht wie vor dem Laden.
        var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(early)));  // ↳ Bildpunkt am Stamm.
        Mouse(point,MouseButton.Right);yield return 0;  // ↳ Öffnet das Weltmenü über die echte Maustaste.
        Must(Panel=="context"&&Selected==early.Id,"Rechtsklick auf die Discovery");  // ↳ Das Menü gehört zum getroffenen Baum.
        var entries=V.ActionsAt(early.Id,Crop,Density);var gather=entries.Single(a=>a.Key==Valley.GatherWork);  // ↳ Katalog am Baum.
        Must(gather is {Ready:true,Primary:true,Label:"Fallobst auflesen",Effect:"5 Äpfel auflesen, davon 2 faul. Der Behang am Baum bleibt."},"Eintrag am Baum · "+gather.Effect);  // ↳ Vorschau mit faulen Früchten.
        Ui.AuditWorldMenu(entries,"Discovery mit Fallobst");  // ↳ Zeilen, Sperren, Texte und Klickflächen wie im Katalog.
        Mouse(Ui.MenuPoint(gather.Label));yield return 0;  // ↳ Trifft die tatsächliche Schaltfläche.
        Must(Panel==""&&V.Player.Jobs.Any(j=>j.Tool==Valley.GatherWork&&j.Id==early.Id)&&!NoteFailed,"Klick startet das Auflesen");  // ↳ Der Auftrag liegt bei der Figur.
        Drain();yield return 0;  // ↳ Die Figur geht hin und liest auf.
        Must(tree.Ground==0&&V.WindfallBoxes.Single()==new WindfallBox(early.Id,"apple","sort.discovery",5,2)&&V.F.Stock("apple",0)==0,"Kiste nach dem Auflesen · "+V.Message);  // ↳ Alles in der Kiste, noch nichts im Lager.
        Shown("Nach dem Auflesen",0,0);  // ↳ Unter der Krone liegt nichts mehr.
        // Speichern und Laden mit voller Fallobstkiste.
        saved=ValleyStore.Encode(V);LoadWorld(ValleyStore.Decode(saved));Open("");yield return 0;  // ↳ Kiste im Spielstand.
        Must(ValleyStore.Encode(V).SequenceEqual(saved)&&V.WindfallBoxes.Count==1,"Kiste nach dem Laden");  // ↳ Bytegleich, Kiste erhalten.
        // Rechtsklick auf das Haus: „Fallobst sichten“ bringt nur die gesunden Früchte ins Lager.
        World.Follow=false;World.Focus(WorldView.Locate(V.Home),20);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Bringt das Haus in die Bildmitte.
        Mouse(World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.Home))),MouseButton.Right);yield return 0;  // ↳ Weltmenü des Hauses.
        Must(Panel=="context"&&Selected==V.Home.Id,"Rechtsklick auf das Haus");  // ↳ Das Menü gehört zum Haus.
        var house=V.ActionsAt(V.Home.Id,Crop,Density);var sort=house.Single(a=>a.Key==Valley.SortWork);  // ↳ Katalog am Haus.
        Must(sort is {Ready:true,Primary:true,Label:"Fallobst sichten",Effect:"3 gesunde Früchte in Güte B ins Lager für Saft und Küche, 2 faule aussortiert."},"Eintrag am Haus · "+sort.Effect);  // ↳ Vorschau der Sichtung.
        Ui.AuditWorldMenu(house,"Haus mit Fallobstkiste");  // ↳ Auch mit der zusätzlichen Zeile liegt das Menü im Bild.
        Mouse(Ui.MenuPoint(sort.Label));yield return 0;  // ↳ Löst das Sichten aus.
        Must(Panel==""&&V.Player.Jobs.Any(j=>j.Tool==Valley.SortWork)&&!NoteFailed,"Klick startet das Sichten");  // ↳ Der Auftrag liegt bei der Figur.
        Drain();yield return 0;  // ↳ Die Figur geht zum Haus und sichtet.
        var lot=V.S.Lots.Single(l=>l.K=="apple");  // ↳ Neue Charge.
        Must(lot is {Q:0,N:3,Cultivar:"sort.discovery"}&&lot.Until==V.F.Day+Valley.Library.Varieties["sort.discovery"].Orchard!.Keep-1&&V.F.Stock("apple",0)==3&&V.WindfallBoxes.Count==0,"Drei gesunde Äpfel im Lager · "+lot);  // ↳ Güte B, Frist der Sorte.
        Must(V.F.Log.Events.Contains("2 faule Früchte aus dem Fallobst aussortiert."),"Aussortierte Früchte im Tagesbericht");  // ↳ Der Verlust bleibt sichtbar.
        Must(!V.ActionsAt(V.Home.Id,Crop,Density).Any(a=>a.Key==Valley.SortWork),"Ohne Kiste kein Sichten");  // ↳ Der Eintrag verschwindet mit der leeren Kiste.
        GD.Print("OK AUFLESEN · Discovery: 5 Äpfel gefallen, nach einer trockenen Nacht 3 gesund und 2 faul unter der Krone im Bild · Standortfenster nennt das Fallobst · Rechtsklick am Baum liest auf, am Haus kommen 3 Äpfel in Güte B ins Lager · Laden bytegleich mit liegendem Obst und voller Kiste");  // ↳ Zusammenfassung.
    }  // ↳ Ende von WindfallChecks
}  // ↳ Ende von Main
