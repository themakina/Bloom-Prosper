using Godot;  // ↳ Nutzt Modelle, Netze und das Suchfeld von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um Regenschatten und Regenmesser.
{  // ↳ Beginn von Main
    // Regenschatten und Regenmesser (BP-103.14). Geprüft werden die Dachmaße des Kerns gegen die sichtbaren Modelle
    // (Landhaus in allen fünf Ausführungen, Einkochküche, Hühnerstall, Gewächshaus und neun Schuppengrößen), der Weg von
    // der Wetterstation ins Fenster, das Fenster ohne Regenmesser, der Sperrgrund ohne Geld, der Kauf mit einer Buchung,
    // Platzwahl, Zeigen, Umstellen und Tauschen, Sammeln am Regentag, Ablesen als Arbeitsgang, der Verweis aus der Karte
    // „Regenmesser“ im Hofatlas, die Hofsuche und die Regeln für Bedienelemente. Das Ansehen ohne Kauf ändert nichts.
    IEnumerable<int> RainChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Regenmesser";  // ↳ Benennt Fehlermeldungen dieser Probe.

        // Dachmaße: Die Dachfläche jedes Modells reicht so weit wie RoofShape. Ziegel und Schiefer liegen bis 16 cm über
        // der Dachebene, Rinnen und Bleche ragen bis 11 cm über die Dachkante.
        int models=0;  // ↳ Zählt verglichene Modelle.
        void Roof(string kind,int stock,string material,RoofShape shape,bool eave){  // ↳ Vergleicht ein Modell mit seinem Dach im Kern.
            var model=(MeshInstance3D)Architecture.Model(kind,stock);  // ↳ Das sichtbare Modell.
            try{  // ↳ Gibt das Modell auch bei einem Befund frei.
                var mesh=model.Mesh;var points=new List<Vector3>();  // ↳ Netz und Punkte der Dachfläche.
                for(int i=0;i<mesh.GetSurfaceCount();i++){  // ↳ Jede Fläche des Modells.
                    if(mesh.SurfaceGetMaterial(i)?.ResourceName!=material)continue;  // ↳ Nur das Dachmaterial.
                    using var arrays=mesh.SurfaceGetArrays(i);points.AddRange(arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array());  // ↳ Alle Punkte dieser Fläche.
                }  // ↳ Ende von Zählschleife
                Must(points.Count>0,$"Dach {kind} {stock} ohne {material}");  // ↳ Das Material muss vorkommen.
                float x0=points.Min(p=>p.X),x1=points.Max(p=>p.X),z0=points.Min(p=>p.Z),z1=points.Max(p=>p.Z),y0=points.Min(p=>p.Y),y1=points.Max(p=>p.Y);  // ↳ Ausdehnung der Dachfläche.
                bool fits=Math.Abs(x1-shape.RoofX)<=.02f&&Math.Abs(x0+shape.RoofX)<=.02f&&  // ↳ Breite des Dachs.
                    Math.Abs(z1-(shape.RoofAt+shape.RoofZ))<=.11f&&Math.Abs(z0-(shape.RoofAt-shape.RoofZ))<=.11f&&  // ↳ Tiefe und Lage des Dachs.
                    y1-shape.Ridge is >=-.02f and <=.16f&&(!eave||Math.Abs(y0-shape.Eave)<=.02f);  // ↳ First und Traufe.
                Must(fits,$"Dachmaß {kind} {stock} · Modell x {x0:0.000}..{x1:0.000} z {z0:0.000}..{z1:0.000} y {y0:0.000}..{y1:0.000} · Kern {shape}");  // ↳ Nennt beide Maße.
                models++;  // ↳ Ein Modell mehr.
            }finally{model.Free();}  // ↳ Gibt das Modell frei.
        }  // ↳ Ende von Roof
        RoofShape Shape(string kind,int bays=1,int rows=1)=>RoofShape.Of(new Site(1,kind,new(0,0),0,0){Extension=bays-1,ExtraRows=rows-1})!.Value;  // ↳ Dach im Kern.
        for(int finish=0;finish<5;finish++)Roof("hut",finish,"roof_slates_02",Shape("hut"),true);  // ↳ Alle Ausführungen des Landhauses.
        Roof("kitchen",0,"clay_roof_tiles_02",Shape("kitchen"),true);  // ↳ Einkochküche.
        Roof("coop",0,"roof_slates_02",Shape("coop"),true);  // ↳ Hühnerstall mit Dach nur über dem Stallhaus.
        Roof("glass",0,"Klarglas",Shape("glass"),false);  // ↳ Gewächshaus, Glas bis zum Boden.
        for(int stock=1;stock<=9;stock++)Roof("shed",stock,"Beschläge und Zink",Shape("shed",1+(stock-1)%3,1+(stock-1)/3),false);  // ↳ Schuppen mit bis zu drei Feldern und Reihen.
        yield return 0;  // ↳ Ein Bild zwischen Modellen und Fenster.

        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof ohne Regenmesser.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Ansehen.
        void Fits(string text,int size,float width,string where,bool serif=false)=>  // ↳ Misst einen Text in der Schrift des Fensters.
            Must(Ui.SkyWidth(text,size,serif)<=width,$"Text passt nicht · {where} · {text}");  // ↳ Nennt Ort und Text.

        // Wetterstation → Regenmesser. Ohne Regenmesser erklärt das Fenster den Nutzen, die Platzwahl zeigt alle Plätze.
        Open("sky");yield return 0;yield return 0;  // ↳ Die Wetterstation.
        Must(Ui.HasAction("Zu den Regenmessern"),"Verweis in der Wetterstation");  // ↳ Der Weg ist offen.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Die Wetterstation mit zwei Verweisen unten.
        Hit("Zu den Regenmessern");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        var spots=V.RainSpots();var north=spots.First(s=>s.Key.StartsWith("eave:",StringComparison.Ordinal));  // ↳ Plätze und erste Traufe.
        Must(Panel=="rain"&&Ui.RainPick==north.Key&&Ui.HasAction("Nächster Platz")&&Ui.HasAction("Platz zeigen")&&Ui.HasAction("Zur Wetterstation")&&  // ↳ Fenster mit Platzwahl.
            !Ui.HasAction("Regenmesser 1 ablesen"),"Fenster ohne Regenmesser");  // ↳ Noch nichts abzulesen.
        Must(Ui.Faces.Any(f=>f.Id=="Platz zeigen"&&f.Role==FaceRole.Secondary),"Zeigen ist eine Platte wie Vorige und Nächste");  // ↳ Nur die Kamera wandert, darum kein Verweis mit Pfeil (BP-105.05).
        KeyPress(Key.F1);yield return 0;Must(Ui.Explaining&&Ui.GuideTopic=="rain","Hilfe zu den Regenmessern · "+Ui.GuideTopic);  // ↳ F1 erklärt Plätze und Ablesen statt des Talboten (BP-136.01).
        KeyPress(Key.Escape);yield return 0;Must(!Ui.Explaining&&Panel=="rain"&&Ui.RainPick==north.Key,"Regenmesser nach der Hilfe");  // ↳ Escape schließt nur die Hilfe, die Platzwahl bleibt.
        foreach(var s in spots){Fits(s.Name,17,347,"Platz");Fits(s.Detail,14,347,"Lage");}  // ↳ Jeder Platzname und jede Lage passt.
        Fits($"{RainGauges.Show(200)} im offenen Tal",24,347,"Regen heute",true);  // ↳ Größte Tagesmenge.
        Fits("Wind aus Nordwest   ·   im Mittel 14 m/s",15,347,"Wind");  // ↳ Längste Windangabe.
        Fits("heute 100 % des Regens",15,177,"Anteil");  // ↳ Anteil am gewählten Platz.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster ohne Regenmesser.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(V.Gauges==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Ansehen ändert den Hof nicht");  // ↳ Lesen legt nichts an.

        // Ohne Geld gesperrt, mit Geld ein Kauf: zwei Becher im Freiland und unter der Nordtraufe des Landhauses.
        V.F.Money=5;Open("rain");yield return 0;yield return 0;  // ↳ Zu wenig Geld.
        Must(Ui.Locked("Regenmesser aufstellen")&&!Ui.HasAction("Regenmesser aufstellen")&&V.GaugeOffer().Reason.StartsWith("Für die Regenmesser fehlen",StringComparison.Ordinal),"Kauf ohne Geld gesperrt");  // ↳ Sperrgrund aus dem Kern.
        V.F.Money=500;yield return 0;yield return 0;  // ↳ Genug Geld.
        decimal kit=V.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben für Ausrüstung vor dem Kauf.
        Must(Ui.HasAction("Regenmesser aufstellen"),"Kauf angeboten");  // ↳ Die Hauptschaltfläche ist frei.
        Hit("Regenmesser aufstellen");yield return 0;yield return 0;  // ↳ Kauft das Paar.
        Must(Panel=="rain"&&V.Gauges is {} g&&g.Units[0].Spot=="open"&&g.Units[1].Spot==north.Key&&V.F.Money==488&&  // ↳ Zwei Becher, Kasse einmal belastet.
            V.F.Log.Expense["Ausrüstung"]==kit+RainGauges.Price&&Note.StartsWith("Zwei Regenmesser aufgestellt",StringComparison.Ordinal),"Kauf über das Fenster");  // ↳ Hauptbuch und Meldung.
        Must(!Ui.HasAction("Regenmesser aufstellen")&&Ui.HasAction("Regenmesser 1 ablesen")&&Ui.HasAction("Regenmesser 2 ablesen")&&  // ↳ Kein zweiter Kauf, beide ablesbar.
            Ui.Locked("Regenmesser 2 hierher")&&Ui.Locked("Regenmesser 1 hierher")&&Ui.HasAction("Regenmesser tauschen"),"Fenster mit Regenmessern");  // ↳ Am Platz von Becher 2 nichts umzustellen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit Regenmessern.

        // Platzwahl: Nächste bis zur Südtraufe, Zeigen führt die Kamera hin, Becher 2 zieht kostenlos um, Tauschen tauscht.
        var south=spots.Single(s=>s.Name=="Landhaus Süd");  // ↳ Der Platz vor der Tür.
        int steps=0;  // ↳ Zählt die Schritte.
        while(Ui.RainPick!=south.Key&&steps<spots.Count){Hit("Nächster Platz");yield return 0;steps++;}  // ↳ Rückt bis zur Südtraufe weiter.
        Hit("Voriger Platz");yield return 0;Must(Ui.RainPick!=south.Key,"Vorige wählt einen anderen Platz");  // ↳ Ein Schritt zurück.
        Hit("Nächster Platz");yield return 0;Hit("Platz zeigen");yield return 0;  // ↳ Wieder zur Südtraufe und hinschauen.
        Must(Panel=="rain"&&Ui.RainPick==south.Key&&Selected==V.Home.Id,"Zeigen markiert das Landhaus, das Fenster bleibt offen");  // ↳ Fenster und Wahl bleiben.
        Hit("Regenmesser 2 hierher");yield return 0;yield return 0;  // ↳ Becher 2 an die Südtraufe.
        Must(V.Gauges!.Units[1].Spot==south.Key&&V.F.Money==488&&Ui.Locked("Regenmesser 2 hierher"),"Umstellen ohne Kosten");  // ↳ Kostenlos, danach gesperrt.
        Hit("Regenmesser tauschen");yield return 0;yield return 0;  // ↳ Tauscht die Plätze.
        Must(V.Gauges!.Units[0].Spot==south.Key&&V.Gauges.Units[1].Spot=="open"&&Note.StartsWith("Regenmesser getauscht",StringComparison.Ordinal),"Tauschen");  // ↳ Becher 1 unter der Traufe.

        // Regentag: Beide sammeln ihren Anteil. Umstellen ist dann gesperrt, Ablesen geht hin und leert den Becher.
        for(int day=0;day<60&&V.F.Weather!="rain";day++){Must(Act(V.Finish()),"Tagesabschluss");yield return 0;}  // ↳ Bis zum nächsten Regentag.
        Must(V.F.Weather=="rain","Regentag gefunden");  // ↳ Seed 263 regnet regelmäßig.
        Open("rain");yield return 0;yield return 0;  // ↳ Das Fenster am Regentag.
        int caught=V.Gauges!.Units[1].Tenths;  // ↳ Menge im Freiland.
        Must(caught>0&&Ui.Locked("Regenmesser tauschen")&&V.GaugeSwapBlock()!="","Becher mit Regen");  // ↳ Mit Inhalt kein Tausch.
        Fits(RainCompareText(),15,347*3,"Vergleich");  // ↳ Der Vergleich bricht höchstens auf drei Zeilen um.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster am Regentag.
        Hit("Regenmesser 2 ablesen");int signals=V.Signals;yield return 0;Drain();yield return 0;yield return 0;  // ↳ Hingehen und ablesen.
        Must(V.Gauges!.Units[1].Tenths==0&&V.Gauges.Log.Count>0&&V.Gauges.Log[^1] is {Gauge:2,Spot:"open"} reading&&reading.Tenths==caught&&  // ↳ Eintrag mit der Menge.
            V.Message.StartsWith("Regenmesser 2   ·   Freiland   ·   ",StringComparison.Ordinal)&&V.Signals>signals,"Ablesen über das Fenster · "+V.Message);  // ↳ Rückmeldung mit Platz und Menge, im Spiel als Meldung.

        // Hofatlas: Die Karte „Regenmesser“ zeigt den Regen am Standort und führt zu den eigenen Regenmessern.
        Open("shop");yield return 0;Hit("Hofatlas");yield return 0;yield return 0;  // ↳ Öffnet den Katalog wie im Handel.
        Hit("Alle Kataloge");yield return 0;  // ↳ Entfernt einen Gruppenfilter.
        var search=Ui.Widget<LineEdit>("atlas.query");  // ↳ Das sichtbare Suchfeld.
        search.Text="werk.regen";search.EmitSignal(LineEdit.SignalName.TextChanged,"werk.regen");yield return 0;  // ↳ Sucht die Karte.
        Hit("Eintrag werk.regen");yield return 0;yield return 0;  // ↳ Öffnet die Karte.
        Must(Ui.HasAction("Atlas Regenmesser")&&Ui.AtlasReading.StartsWith("Regen heute",StringComparison.Ordinal),"Karte mit Regen am Standort · "+Ui.AtlasReading);  // ↳ Wert und Verweis.
        regions+=Ui.AuditPremium();  // ↳ Die Karte ohne Überlagerung.
        Hit("Atlas Regenmesser");yield return 0;yield return 0;  // ↳ Folgt dem Verweis.
        Must(Panel=="rain","Hofatlas führt zu den Regenmessern");  // ↳ Das Fenster ist offen.

        // Hofsuche: „Regenmesser“ führt in das Fenster.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld.
        global.GrabFocus();global.Text="Regenmesser";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Tippt den Suchbegriff.
        Hit("Treffer Regenmesser");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="rain","Hofsuche führt zu den Regenmessern");  // ↳ Das Fenster ist offen.
        Open("");yield return 0;  // ↳ Schließt das Fenster.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK REGENMESSER FENSTER · Dachmaße von {models} Modellen wie im Kern · Wetterstation, Hofatlas und Hofsuche führen hinein · Kauf ohne Geld gesperrt, einmal für {Euro.Show(RainGauges.Price)} gebucht · "+  // ↳ Meldet das Ergebnis.
            $"Platzwahl, Zeigen als Platte, kostenloses Umstellen und Tauschen · Regentag mit gesperrtem Tausch, Ablesen als Arbeitsgang · {regions} Bedienflächen ohne Überlagerung · Ansehen ohne Wirkung");  // ↳ Zählt die geprüften Flächen.
    }  // ↳ Ende von RainChecks
    // Vergleichssatz wie im Fenster, für die Breitenprobe.
    string RainCompareText()=>V.GaugeComparison() is {} c?$"Seit Tag {c.Since} fing Regenmesser 2 {c.Percent??0} % der Menge von Regenmesser 1.":"Für einen Vergleich beide Regenmesser am selben Tag ablesen.";  // ↳ Längste Form des Satzes.
}  // ↳ Ende von Main
