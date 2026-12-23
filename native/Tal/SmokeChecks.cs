using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Spielprobe der Räucherkammer (BP-047.13). Sie misst Modell und Auslage, plant die Kammer über den Hofrat, zeigt ohne
// Fisch den Weg zum Dorfsee, räuchert im Fenster einen Karpfen vom Dorfsee, nimmt eine Bachforelle über das Weltmenü,
// findet die Kammer über Hofübersicht und Hofsuche und speichert und lädt. Die Regeln der Bedienelemente laufen auf jeder
// besuchten Ansicht mit.
public partial class Main  // ↳ Ergänzt die Spielprobe um die Räucherkammer.
{  // ↳ Beginn von Main
    IEnumerable<int> SmokeChecks(){  // ↳ Einzeln mit --tal-raeucherkammer und im vollständigen Ablauf.
        phase="Räucherkammer";  // ↳ Benennt den Abschnitt in Fehlermeldungen.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"raeucherkammer"));  // ↳ Eigene Speicherplätze für die Probe.
        var issues=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen.
        int views=0;  // ↳ Zählt die geprüften Ansichten für den Beleg.
        void Audit(){Ui.AuditPremium();Ui.AuditFaces();views++;}  // ↳ Regeln der Bedienelemente auf der sichtbaren Ansicht.
        void Type(string id,string value){var field=Ui.Widget<LineEdit>(id);field.GrabFocus();field.Text=value;field.EmitSignal(LineEdit.SignalName.TextChanged,value);}  // ↳ Wie eine Eingabe über die Tastatur.
        void Fresh(string k,int n,int q){  // ↳ Frischer Fang wie aus Teich oder Talbach, je Fisch eine Charge.
            for(int i=0;i<n;i++){(V.F.Free(true)>0?V.F.Bag:V.F.House)[k][q]++;V.S.Lots.Add(new(V.F.Next++,k,q,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Korb zuerst, dann das Haus.
        }  // ↳ Ende von Fresh

        // Modell: gemauertes Haus in den zwei mal zwei Metern des Bauplatzes, First mit Abzug um 2,4 bis 2,9 m.
        var model=(MeshInstance3D)Architecture.Model(Smokery.Kind);  // ↳ Dasselbe Modell wie in der Welt.
        var bounds=model.GetAabb();model.Free();  // ↳ Hülle vor dem Freigeben lesen.
        Must(bounds.Position.X>=-1f&&bounds.End.X<=1f&&bounds.Position.Z>=-1f&&bounds.End.Z<=1f&&Math.Abs(bounds.Position.Y)<.01f&&  // ↳ Innerhalb des gebuchten Platzes und auf dem Boden.
            bounds.Size.Y is >2.4f and <2.9f,"Modell der Räucherkammer · "+bounds);  // ↳ Haus mit Dach und Abzug.
        foreach(var g in Smokery.Goods){  // ↳ Alle neun Räucherfische auf dem Hofstand.
            var booth=Architecture.Model("stand",6,g.Key);  // ↳ Ein Hofstand mit sechs Stück in der Auslage.
            var shelf=booth.GetNodeOrNull<MultiMeshInstance3D>("Auslage")?.Multimesh;  // ↳ Die Auslage aus Display.
            var piece=shelf?.Mesh.GetAabb().Size??Vector3.Zero;booth.Free();  // ↳ Größe eines Fischs, dann den Stand freigeben.
            Must(shelf is {InstanceCount:6}&&piece.X is >.3f and <.5f&&piece.Y<.15f&&piece.Z<.2f,"Auslage "+g.Key+" · "+piece);  // ↳ Ein ganzer Fisch in Tischgröße.
        }  // ↳ Ende der Auslage.

        // Planung über den Hofrat. Der Platz ist der erste, den der Baubefehl auf einer Kopie annimmt.
        var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Derselbe Starthof wie in der Imkereiprobe.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Der Hof im Spiel.
        var trial=ValleyStore.Decode(ValleyStore.Encode(V));Cell? spot=null;  // ↳ Die Kopie probiert die Plätze, der Hof bleibt unberührt.
        foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Dieselbe Suchordnung wie in SmokeryTests.
            if(trial.Build(Smokery.Kind,c).Ok){spot=c;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Must(spot!=null,"Platz für die Räucherkammer");var at=spot!.Value;  // ↳ Ohne Platz keine Probe.
        World.Focus(WorldView.Grid(at),22);World.Pitch=1.03f;World.Yaw=0;yield return 0;  // ↳ Dieselbe Draufsicht wie beim Bienenstand.
        decimal money=V.F.Money;  // ↳ Kasse vor dem Bau.
        Hit("Mehr");yield return 0;Hit("Möglichkeiten");yield return 0;  // ↳ Der Hofrat aus dem Hauptmenü.
        Type("journey.find","räuchern");yield return 0;Audit();  // ↳ Suche im Hofrat.
        Must(Ui.HasAction("Ziel "+Smokery.Kind),"Hofrat findet die Räucherkammer");  // ↳ Der Eintrag „Fisch räuchern“ ist gewählt.
        Hit("Ziel "+Smokery.Kind);yield return 0;  // ↳ „Standort planen“.
        Must(Panel=="build"&&Plan==Smokery.Kind,"Planung der Räucherkammer");  // ↳ Der Bauplan ist gewählt.
        Plot(at.X,at.Z);yield return 0;Hit("Platzieren");yield return 0;  // ↳ Ein Feld wählen und bauen.
        var house=V.S.Sites.Single(b=>b.Kind==Smokery.Kind&&b.Owner==0);  // ↳ Die neue Kammer.
        Must(Panel=="fishery"&&Target==house&&V.F.Money==money-Spec.All[Smokery.Kind].Price,"Bau öffnet das Fenster der Räucherkammer");Audit();  // ↳ Bau bezahlt, Fenster offen.
        Must(Ui.Locked("Fische räuchern")&&Ui.TipFor("Fische räuchern")=="Im Haus liegt kein frischer Fisch dieser Art."&&Ui.HasAction("Zum Dorfsee"),"Ohne Fisch gesperrt mit Weg zum See");  // ↳ Der nächste Schritt ist das Angeln.
        Hit("Zum Dorfsee");yield return 0;  // ↳ Der Weg zum See.
        var lake=V.S.Sites.Single(b=>b.Kind=="lake");  // ↳ Der Dorfsee.
        Must(Panel=="fishery"&&Target==lake,"Weg zum Dorfsee");  // ↳ Das Fenster am Steg.

        // Ein Karpfen vom Dorfsee, geräuchert im Fenster. Bezahlt wird erst an der Kammer.
        Open("");yield return 0;  // ↳ Freie Ansicht.
        Must(V.BuyRod().Ok&&V.Fish(V.PreviewFishing(lake.Id,"fish_catch","carp")).Ok,"Angel und Fang");Drain();yield return 0;  // ↳ Der Fang kommt ins Haus.
        var carp=V.S.Lots.Single(l=>l.K=="carp");  // ↳ Der gefangene Karpfen.
        Inspect(house.Id,false);yield return 0;Audit();  // ↳ Ein Klick auf die Kammer öffnet das Fenster.
        var quote=V.PreviewSmoke(house.Id,"carp",carp.Q,carp.N);decimal cash=V.F.Money;  // ↳ Vorschau des Gangs und Kasse davor.
        Must(Panel=="fishery"&&Target==house&&quote.Ok&&Ui.HasAction("Fische räuchern")&&!Ui.Locked("Fische räuchern"),"Karpfen im Fenster · "+quote.Problem);  // ↳ Der Gang ist frei.
        KeyPress(Key.F1);yield return 0;  // ↳ F1 im offenen Fenster.
        Must(Ui.Explaining&&Ui.GuideTopic==Smokery.Kind,"F1 an der Räucherkammer");Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Die Anleitung der Räucherkammer.
        Inspect(house.Id,false);yield return 0;Hit("Fische räuchern");yield return 0;  // ↳ Gang vormerken.
        Must(Panel==""&&V.F.Money==cash&&V.Player.Jobs.Any(j=>j.Tool==Smokery.Tool),"Gang vorgemerkt");  // ↳ Noch nichts bezahlt, die Figur geht los.
        Drain();yield return 0;  // ↳ Die Figur räuchert.
        var smoked=V.S.Lots.Single(l=>l.K=="raeucherkarpfen");  // ↳ Der neue Räucherfisch.
        Must(smoked.N==carp.N&&smoked.Q==carp.Q&&smoked.Source==house.Id&&smoked.Until==V.F.Day+Smokery.Keep-1&&V.F.Money==cash-quote.Cost&&V.S.Lots.All(l=>l.K!="carp"),  // ↳ Späne genau einmal, Fang verbraucht.
            $"Räucherkarpfen · {smoked.N} von {carp.N}, {V.F.Money} statt {cash-quote.Cost}");  // ↳ Nennt die Abweichung im Fehlerfall.

        // Eine Bachforelle über das Weltmenü: dieselben Zeilen wie der Katalog des Kerns.
        Fresh("forelle",2,2);  // ↳ Zwei Bachforellen bester Güte vom Talbach.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Die Karte erscheint in der Mitte des Fensters.
        var entries=V.ActionsAt(house.Id,Crop,Density);var before=ValleyStore.Encode(V);  // ↳ Zeilen und Stand vor dem Klick.
        Context(house,size*.5f);yield return 0;  // ↳ Rechtsklick auf die Kammer.
        Ui.AuditWorldMenu(entries,"Räucherkammer");views++;  // ↳ Jede Zeile wie im Katalog, ohne Überlagerung.
        Must(entries.Any(e=>e.Key=="smoke.forelle"&&e.Ready)&&entries.All(e=>e.Key!="smoke.carp")&&before.SequenceEqual(ValleyStore.Encode(V)),"Weltmenü ohne Wirkung");  // ↳ Nur Fischarten mit Fang im Haus.
        Hit("Objekthilfe");yield return 0;  // ↳ Hilfe zum Objekt.
        Must(Ui.Explaining&&Ui.GuideTopic==Smokery.Kind,"Objekthilfe an der Räucherkammer");Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Dasselbe Thema wie im Fenster.
        Context(house,size*.5f);yield return 0;  // ↳ Die Karte erneut öffnen.
        Mouse(Ui.MenuPoint("Bachforelle räuchern"));yield return 0;Drain();yield return 0;  // ↳ Klick auf die Zeile, die Figur räuchert.
        Must(V.S.Lots.Single(l=>l.K=="raeucherforelle") is {N:2,Q:2}&&V.S.Lots.All(l=>l.K!="forelle"),"Bachforelle über das Weltmenü");  // ↳ Zwei Räucherforellen bester Güte.
        Context(house,size*.5f);yield return 0;Hit("Räucherkammer öffnen");yield return 0;  // ↳ Verweis der Karte ins Fenster.
        Must(Panel=="fishery"&&Target==house,"Verweis ins Fenster der Räucherkammer");Audit();  // ↳ Das Fenster mit dem Lager.

        // Hofübersicht und Hofsuche führen zum selben Fenster. Der Verweis „Betrieb“ im Fensterkopf führt zur Hofübersicht (BP-105.05).
        Must(Ui.RoleOf("Betrieb")==FaceRole.Flat&&!Ui.Named("Betriebsübersicht"),"Verweis „Betrieb“ im Fensterkopf");  // ↳ Benannt wie die Navigation, nicht wie die Übersicht im Hofbuch.
        Hit("Betrieb");yield return 0;Audit();  // ↳ Der Verweis öffnet die Hofübersicht mit der Zeile der Kammer.
        Must(Panel=="farm","Verweis führt zur Hofübersicht");  // ↳ Dasselbe Fenster wie über die Navigation.
        Must(Ui.HasAction("Ansehen "+house.Id)&&Ui.HasAction("Betreten "+house.Id),"Zeile in der Hofübersicht");  // ↳ Beide Wege der Zeile.
        Hit("Betreten "+house.Id);yield return 0;  // ↳ Öffnen über die Zeile.
        Must(Panel=="fishery"&&Target==house,"Öffnen aus der Hofübersicht");  // ↳ Dasselbe Fenster.
        Open("");yield return 0;Open("find");yield return 0;Type("global","Räuchern");yield return 0;  // ↳ Hofsuche aus der freien Ansicht.
        Must(Ui.HasAction("Treffer Räucherkammer"),"Hofsuche findet die Räucherkammer");Audit();  // ↳ Der Treffer steht in der Liste.
        Hit("Treffer Räucherkammer");yield return 0;  // ↳ Der Spieler wählt den Treffer.
        Must(Panel=="fishery"&&Target==house,"Hofsuche führt zur Räucherkammer");  // ↳ Dasselbe Fenster wie über die Hofübersicht.

        // Speichern und Laden behalten Kammer und Räucherfisch.
        Open("");yield return 0;var saved=ValleyStore.Encode(V);  // ↳ Stand vor dem Speichern.
        Slot=3;Must(Save(false),"Speichern mit Räucherfisch");var old=V;Load(3);yield return 0;  // ↳ Speichern und erneut laden.
        Must(V!=old&&ValleyStore.Encode(V).SequenceEqual(saved)&&V.S.Lots.Count(l=>Smokery.IsGood(l.K))==2,"Räucherkammer nach dem Laden");  // ↳ Der geladene Hof gleicht dem gespeicherten.

        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine neuen Befunde an Beschriftungen und Trefferflächen.
        Open("");Store=primary;Slot=slot;  // ↳ Stellt Speicherort und Platz wieder her.
        GD.Print($"OK RÄUCHERKAMMER IM SPIEL · Modell im Bauplatz und Auslage für {Smokery.Goods.Length} Räucherfische · Planung über den Hofrat für {Euro.Show(Spec.All[Smokery.Kind].Price)} · ohne Fisch gesperrt mit Weg zum Dorfsee · Karpfen im Fenster geräuchert, Späne erst an der Kammer · Bachforelle über das Weltmenü · F1, Objekthilfe, Verweis „Betrieb“ zur Hofübersicht und Hofsuche · Speichern und Laden · {views} Ansichten ohne Befund");  // ↳ Beleg der Probe.
    }  // ↳ Ende von SmokeChecks
}  // ↳ Ende von Main
