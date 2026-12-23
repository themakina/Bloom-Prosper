using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Spielprobe der Weidetiere (BP-052.02, BP-052.04, BP-054.01, BP-048.02). Sie baut den Offenstall über die Hofübersicht,
// kauft im Fenster ein Schaf und eine Ziege, legt Heu ein, füllt die Tränke, pflegt, schert, melkt, spinnt und käst,
// mistet aus, findet den Stall über Weltmenü, Hofübersicht und Hofsuche, speichert und lädt und gibt ein Tier mit
// Rückfrage ab. Modell, Auslage, Hilfe und die Regeln der Bedienelemente laufen auf jeder besuchten Ansicht mit.
public partial class Main  // ↳ Ergänzt die Spielprobe um die Weidetiere.
{  // ↳ Beginn von Main
    IEnumerable<int> PastureChecks(){  // ↳ Einzeln mit --tal-weide und im vollständigen Ablauf.
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Probe außerhalb des Testhofs ab.
        phase="Weidetiere";  // ↳ Benennt den Abschnitt in Fehlermeldungen.
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"weidetiere"));  // ↳ Eigene Speicherplätze für die Probe.
        var issues=Ui.FaceIssues.ToHashSet();  // ↳ Nur neue Befunde dieser Probe zählen.
        int views=0;  // ↳ Zählt die geprüften Ansichten für den Beleg.
        void Audit(){Ui.AuditPremium();Ui.AuditFaces();views++;}  // ↳ Regeln der Bedienelemente auf der sichtbaren Ansicht.

        // Modell: Der Stall bleibt in seiner Fläche von 5 × 4 m, nur das Dach steht etwas über. Tiere ändern das Modell.
        var meshes=new List<Mesh>();  // ↳ Die Netze der drei Belegungen.
        foreach(int stock in new[]{0,6,20}){  // ↳ Leer, ein Schaf und eine Ziege, vier Schafe.
            var model=(MeshInstance3D)Architecture.Model(Pasture.Kind,stock);  // ↳ Dasselbe Modell wie in der Welt.
            var box=model.GetAabb();meshes.Add(model.Mesh);model.Free();  // ↳ Hülle und Netz lesen, dann den Knoten freigeben.
            Must(box.Position.X>=-2.7f&&box.End.X<=2.7f&&box.Position.Z>=-2.15f&&box.End.Z<=2.1f&&Math.Abs(box.Position.Y)<.02f&&box.Size.Y is >2f and <2.4f,  // ↳ In der Fläche, auf dem Boden, gut zwei Meter hoch.
                $"Modell des Offenstalls mit Variante {stock} · {box}");  // ↳ Nennt die gemessene Hülle im Fehlerfall.
        }  // ↳ Ende der Belegungen.
        Must(meshes.Distinct().Count()==3&&meshes[1].GetFaces().Length>meshes[0].GetFaces().Length,"Tiere im Modell");  // ↳ Jede Belegung hat ihr eigenes Netz mit Tieren.
        foreach(string good in Pasture.Goods){  // ↳ Alle Waren der Weidetiere auf dem Hofstand.
            var booth=Architecture.Model("stand",6,good);  // ↳ Ein Hofstand mit sechs Stück in der Auslage.
            var shelf=booth.GetNodeOrNull<MultiMeshInstance3D>("Auslage")?.Multimesh;  // ↳ Die Auslage aus Display.
            var piece=shelf?.Mesh.GetAabb().Size??Vector3.Zero;booth.Free();  // ↳ Größe einer Ware, dann den Stand freigeben.
            Must(shelf is {InstanceCount:6}&&piece.X is >.05f and <.25f&&piece.Z is >.03f and <.25f&&piece.Y is >.01f and <.3f,"Auslage "+good+" · "+piece);  // ↳ Tischgröße.
        }  // ↳ Ende der Auslage.

        // Bau über die Hofübersicht. Der Platz ist der erste der Kernprobe, den der Baubefehl auf einer Kopie annimmt.
        var farm=Valley.Create(263);farm.F.Money=2000;  // ↳ Starthof mit Geld für Stall, Tiere und Heu.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Der Hof im Spiel.
        var trial=ValleyStore.Decode(ValleyStore.Encode(V));Cell? spot=null;  // ↳ Die Kopie probiert die Plätze, der Hof bleibt unberührt.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Dieselben Kandidaten wie in PastureTests.
            if(trial.Build(Pasture.Kind,c).Ok){spot=c;break;}  // ↳ Der erste Platz, den der Bau annimmt.
        Must(spot!=null,"Platz für den Offenstall");var corner=spot!.Value;var at=corner.Offset(2,2);  // ↳ Die Planung setzt den Stall mittig unter den Zeiger.
        World.Focus(WorldView.Grid(at),22);World.Pitch=1.03f;World.Yaw=0;yield return 0;  // ↳ Draufsicht auf den Bauplatz.
        decimal money=V.F.Money;  // ↳ Kasse vor dem Bau.
        Open("farm");yield return 0;Audit();  // ↳ Hofübersicht mit vier Bauknöpfen.
        Must(Ui.HasAction("Offenstall planen")&&!Ui.FaceIssues.Except(issues).Any(i=>i.Contains("Offenstall")),"Bauknopf in der Hofübersicht");  // ↳ Der Knopf passt ungekürzt in die Zeile.
        Hit("Offenstall planen");yield return 0;  // ↳ Der Spieler wählt den Offenstall.
        Must(Plan==Pasture.Kind,"Planung des Offenstalls");  // ↳ Der Bauplan ist gewählt.
        Plot(at.X,at.Z);yield return 0;Hit("Platzieren");yield return 0;  // ↳ Den Platz wählen und bauen.
        var stall=V.S.Sites.Single(b=>b.Kind==Pasture.Kind&&b.Owner==0);int id=stall.Id;  // ↳ Der neue Stall und seine Nummer.
        Herd Herd()=>V.HerdAt(id)!;  // ↳ Liest die Tiergruppe nach jedem Laden neu.
        Must(stall.At==corner&&Panel=="flock"&&Target?.Id==id&&V.F.Money==money-Spec.All[Pasture.Kind].Price&&Herd().Animals.Count==0,  // ↳ Bau bezahlt, Stall leer.
            $"Bau öffnet die Tierhaltung · {stall.At} statt {corner}");  // ↳ Nennt die Lage im Fehlerfall.

        // Jede Bedienfläche zeigt die Sperre und den Grund aus dem Kern.
        (string Control,string Tool,string Key,int Units)[] works=[("Schaf kaufen","pas_buy","schaf",0),("Ziege kaufen","pas_buy","ziege",0),  // ↳ Kauf der Tiere.
            ("Heuballen kaufen","pas_hay","",1),("Heuvorrat kaufen","pas_hay","",Pasture.MaxBales),("Weidetränke füllen","pas_water","",0),  // ↳ Heu und Wasser.
            ("Weidetiere pflegen","pas_care","",0),("Offenstall ausmisten","pas_muck","",0),("Schafe scheren","pas_shear","",0),("Melken","pas_milk","",0),  // ↳ Pflege und Ertrag, Melken gilt für Ziegen und Kühe.
            ("Mist zu Kompost","pas_compost","",0),("Verdorbenes Heu aussortieren","pas_sort","",0),("Weidetränke bauen","pas_trough","",0)];  // ↳ Misthaufen, Heuboden und die Weidetränke für Rinder (BP-051.03).
        void Same(string where){  // ↳ Vergleicht das Fenster mit den Vorschauen des Kerns.
            foreach(var w in works){  // ↳ Jede Arbeit am Stall.
                var q=V.PreviewHerding(id,w.Tool,w.Key,0,w.Units);  // ↳ Vorschau aus dem Kern.
                Must(Ui.Locked(w.Control)==!q.Ok&&(q.Ok||Ui.TipFor(w.Control)==q.Problem),$"{where} · {w.Control} · {Ui.TipFor(w.Control)} / {q.Problem}");  // ↳ Gleiche Sperre, gleicher Grund.
            }  // ↳ Ende der Arbeiten.
        }  // ↳ Ende von Same
        Audit();Same("Leerer Stall");  // ↳ Fenster mit leerem Stall.
        Must(Hud.HeapLine(V.ViewFold(id)!)=="Haufen leer"&&!Ui.FoldAlarm(Herd()),$"Leerer Stall · Haufen leer ohne Warnung · {Hud.HeapLine(V.ViewFold(id)!)}");  // ↳ Kein „0 kg reif von 0 kg“, ein leerer Stall ist nicht dringend.
        Must(Ui.RoleOf("Schaf kaufen")==FaceRole.Primary&&Ui.Locked("Weidetiere pflegen"),"Leerer Stall · erst Tiere kaufen");  // ↳ Der Kauf ist die Haupthandlung.

        // Ein Schaf und eine Ziege kaufen. Bezahlt wird erst am Stall.
        Hit("Schaf kaufen");yield return 0;  // ↳ Der Kauf wird vorgemerkt.
        Must(Panel==""&&V.F.Money==money-Spec.All[Pasture.Kind].Price&&V.Player.Jobs.Any(j=>j.Tool=="pas_buy"),"Kauf vorgemerkt");  // ↳ Noch nichts bezahlt, die Figur geht los.
        Drain();yield return 0;  // ↳ Die Figur holt das Schaf.
        Inspect(id,false);yield return 0;  // ↳ Ein Klick auf den Stall öffnet die Tierhaltung.
        Must(Panel=="flock"&&Target?.Id==id,"Klick auf den Offenstall");  // ↳ Dasselbe Fenster wie nach dem Bau.
        Hit("Ziege kaufen");yield return 0;Drain();yield return 0;  // ↳ Die Ziege dazu.
        decimal animals=Pasture.Profile("schaf").Price+Pasture.Profile("ziege").Price;  // ↳ Preis beider Tiere.
        Must(Herd().Animals.Select(a=>a.Kind).SequenceEqual(["schaf","ziege"])&&V.F.Money==money-Spec.All[Pasture.Kind].Price-animals&&  // ↳ Beide Tiere bezahlt.
            Architecture.FoldStock(Herd())==6,"Schaf und Ziege im Stall und im Modell");  // ↳ Die Welt zeigt ein Schaf und eine Ziege.

        // Heu, Wasser und Pflege über das Fenster.
        int cared=Ui.MissingCare;  // ↳ Unversorgte Ställe bei voller Tränke.
        Herd().Trough=0;  // ↳ Der neue Stall kommt mit voller Tränke. Hier haben die Tiere sie leer getrunken, ein gültiger Stand.
        Must(Ui.MissingCare==cared+1&&Ui.FoldAlarm(Herd())&&Hud.CareWarning(1,1)=="In einem Stall fehlt Futter oder Wasser. Vor Mitternacht versorgen, sonst verlieren die Weidetiere Gesundheit."&&  // ↳ Stallhinweis, Ruhefenster, Hofübersicht und Fenster warnen beim Offenstall.
            Hud.CareWarning(2,1).EndsWith("damit die Hühner Eier legen und die Weidetiere gesund bleiben.",StringComparison.Ordinal),$"Leere Tränke im Stallhinweis · {cared} → {Ui.MissingCare}");  // ↳ Mit Hühnerstall nennt die Warnung beide Folgen, seit den Rindern für alle Weidetiere.
        Inspect(id,false);yield return 0;Audit();Same("Zwei Tiere");  // ↳ Fenster mit zwei Tieren.
        Must(Ui.RoleOf("Weidetränke füllen")==FaceRole.Primary,$"Leere Tränke führt · {Ui.RoleOf("Weidetränke füllen")} · {V.PreviewHerding(id,"pas_water").Problem} · Tränke {Herd().Trough} l");  // ↳ Wasser zuerst.
        // Morgenrunde und Flächengießen lassen das Wasser für die leere Tränke im Brunnen (BP-052.02, BP-024.02, BP-042.02).
        var dry=ValleyStore.Encode(V);  // ↳ Stand mit leerer Tränke, nach dem Abstecher wieder geladen.
        V.F.Seeds["radish"]=6;Must(V.Area("hoe",new(0,0),new(4,2)).Ok,"Beete für die Morgenrunde");Drain();  // ↳ Sechs Beete wie in der Kernprobe.
        Must(V.Area("sow",new(0,0),new(4,2),"radish").Ok,"Radieschen für die Morgenrunde");Drain();yield return 0;  // ↳ Alle mit demselben Feuchteziel.
        int need=V.TroughNeed;foreach(var t in V.F.Tiles)t.Soil.SetMoisture(0);V.S.Water.Can=0;V.S.Water.Well=need+11;  // ↳ Ohne die Tränke passten vier Gaben zu 4,5 l, mit ihr zwei.
        Open("");NoteTime=0;yield return 0;Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Audit();  // ↳ Die Morgenrunde wie im Spiel, ohne Fenster und Hofpost davor.
        Must(need>0&&Panel=="morning"&&!Ui.HasAction("Runde starten")&&Ui.HasAction("Teilmenge prüfen")&&  // ↳ Knappes Wasser verlangt die Teilmenge.
            Ui.TipFor("Teilmenge prüfen").Contains("Tränke",StringComparison.Ordinal),$"Morgenrunde nennt die Tränke · {need} l · {Ui.TipFor("Teilmenge prüfen")}");  // ↳ Der Grund steht am Knopf.
        Hit("Teilmenge prüfen");yield return 0;Audit();Hit("Teilmenge starten");yield return 0;Drain();yield return 0;  // ↳ Zwei Beete gießen.
        Must(V.S.Water.Can+V.S.Water.Well==need+2&&V.TroughNeed==need&&V.F.Tiles.Count(t=>V.Game.Wet(t))==2,  // ↳ Das Wasser für die Nacht bleibt.
            $"Morgenrunde lässt das Tränkenwasser · {V.S.Water.Can+V.S.Water.Well} l, {V.F.Tiles.Count(t=>V.Game.Wet(t))} Beete");  // ↳ Nennt Vorrat und Beete im Fehlerfall.
        foreach(var t in V.F.Tiles)t.Soil.SetMoisture(0);V.S.Water.Well=need+4;V.S.Water.Can=0;  // ↳ Für eine ganze Gabe fehlt nur das Tränkenwasser.
        SwitchTool("water");yield return 0;Hit("Exakt bis Bedarf");yield return 0;  // ↳ Gießkanne mit exaktem Bedarf.
        World.Focus(new(2,0,1),18);World.Pitch=.93f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Die Beete frei im Bild.
        Plot(0,0,5,3);yield return 0;Audit();  // ↳ Über alle sechs Beete ziehen.
        Must(Panel=="morning"&&Ui.Locked("Fläche gießen")&&Ui.TipFor("Fläche gießen")==Valley.TroughFirst+".",$"Flächengießen nennt die Tränke · {Ui.TipFor("Fläche gießen")}");  // ↳ Statt „Keine ganze Gabe möglich.“
        LoadWorld(ValleyStore.Decode(dry));yield return 0;Inspect(id,false);yield return 0;  // ↳ Zurück zum Stand mit leerer Tränke und ohne Beete, das Fenster wieder offen.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Heukauf.
        Hit("Heuvorrat kaufen");yield return 0;Drain();yield return 0;  // ↳ Vier Ballen auf den Heuboden.
        Must(V.ViewFold(id)!.Usable==Pasture.MaxBales*Pasture.BaleGrams&&V.F.Money==cash-Pasture.BalePrice*Pasture.MaxBales,"Heuvorrat gekauft");  // ↳ 60 kg für 27,60 €.
        // Heu aus der eigenen Mahd (BP-052.05): Mährechteck an einem trockenen Tag über die Leiste. Hinweis, Rückmeldung und
        // Heuboden nennen dieselbe Menge wie der Kern. Danach kehrt das Wetter des Tages zurück.
        string sky=V.F.Weather;V.F.Weather="sun";  // ↳ Ein trockener Tag, ein gültiger Stand.
        var lawn=Enumerable.Range(-12,25).SelectMany(dx=>Enumerable.Range(-12,25).Select(dz=>new Cell(V.Home.Door.X+dx,V.Home.Door.Z+dz))).First(c=>V.CuttingArea(c).Count()==9);  // ↳ Neun mähbare Meter um die Haustür.
        int mown=V.HayFromCut(V.MowingHay(lawn,511)),loft=V.ViewFold(id)!.Stored;  // ↳ Menge aus dem Kern und Heuboden vorher.
        // Der Standort der Vegetationskarte zeigt die Vorschau in einer Zeile von 770 px. Die Kopie prüft knappen Platz, Regen und vollen Heuboden.
        var spare=ValleyStore.Decode(ValleyStore.Encode(V));spare.StoreHay(Math.Max(0,spare.HayRoom-mown/2),"Kauf");string tight=spare.CanTend("mow",lawn).Message;  // ↳ Platz für die Hälfte: Menge und Rest, die längste Fassung.
        spare.F.Weather="rain";string wet=spare.CanTend("mow",lawn).Message;spare.F.Weather="sun";spare.StoreHay(spare.HayRoom,"Kauf");string full=spare.CanTend("mow",lawn).Message;  // ↳ Regen und voller Boden.
        Must(mown>0&&new[]{tight,wet,full}.All(m=>m.Contains("Humus")&&Ui.TextWidth(m,17)<=770),$"Mähvorschau am Standort in einer Zeile · {mown} g · {tight} / {wet} / {full}");  // ↳ Die Wiese gibt Heu, kein Text läuft über den Rand.
        Open("");yield return 0;Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;Hit("Mährechteck");yield return 0;  // ↳ Der Weg über die Leiste.
        const string mowTip="Klicken oder Fläche ziehen. Mäht sofort. An trockenen Tagen wird Schnittgut Heu.";  // ↳ Hinweis der Leiste mit Offenstall.
        Must(Tool=="mow"&&Ui.Rows(mowTip,350,15).Count<=2,"Mähhinweis mit Offenstall in zwei Zeilen");Audit();  // ↳ Der Hinweis passt in die Leiste.
        Use(lawn.Offset(-1,-1),lawn.Offset(1,1));yield return 0;  // ↳ Ein Rechteck von 3 × 3 m.
        Must(mown>0&&Note==$"Rasen mähen   ·   9 m²   ·   etwa {Pasture.Weight(mown)} Heu für den Heuboden.",$"Mährechteck nennt das Heu · {Note}");  // ↳ Dieselbe Menge wie im Kern.
        Drain();yield return 0;  // ↳ Die Figur mäht.
        Must(V.ViewFold(id)!.Stored==loft+mown&&V.S.Pasture!.Hay[^1].Origin=="Mahd"&&V.FloraAt(lawn).Height==23,$"Heu aus der Mahd auf dem Heuboden · {Pasture.Weight(V.ViewFold(id)!.Stored)}");  // ↳ Der Heuboden wächst um genau diese Menge.
        KeyPress(Key.Escape);yield return 0;V.F.Weather=sky;  // ↳ Esc beendet das Mähwerkzeug, das Wetter des Tages kehrt zurück.
        Must(Tool!="mow",$"Esc beendet das Mähwerkzeug · {Tool}");  // ↳ Die folgenden Klicks treffen wieder den Stall.
        GD.Print($"OK HEU AUS DER MAHD IM SPIEL · Vorschau am Standort in einer Zeile bei knappem Platz, Regen und vollem Heuboden, Mährechteck über die Leiste mit Hinweis in zwei Zeilen, Rückmeldung mit etwa {Pasture.Weight(mown)} Heu, Heuboden um dieselbe Menge voller");  // ↳ Eigener Beleg der Mahd.
        var water=V.PreviewHerding(id,"pas_water");  // ↳ Menge der Tränke vor dem Gang.
        Inspect(id,false);yield return 0;Hit("Weidetränke füllen");yield return 0;Drain();yield return 0;  // ↳ Die Figur füllt die Tränke.
        Must(water.Ok&&Herd().Trough==water.Amount&&Herd().Trough>=Herd().Animals.Sum(a=>a.Profile.Water)&&Ui.MissingCare==cared&&!Ui.FoldAlarm(Herd()),$"Tränke gefüllt · {Herd().Trough} l · {Ui.MissingCare} Ställe ohne Versorgung · Warnung {Ui.FoldAlarm(Herd())}");  // ↳ Genug für die Nacht, Stallhinweis und Warnung in Fenster und Hofübersicht sind still.
        // Sommerhitze und Regen der Nacht: Fenster, Hofübersicht und Stallhinweis rechnen das Wasser gleich (BP-052.02).
        // Die Probe stellt Jahreszeit, Wetter und Tränke ohne ein Bild dazwischen um und danach zurück.
        (int calendar,string weather,int trough)=(V.F.Calendar,V.F.Weather,Herd().Trough);  // ↳ Stand mit gefüllter Tränke.
        int length=V.F.Options.Length;  // ↳ Tage je Jahreszeit.
        V.F.Calendar=length+calendar%length;V.F.Weather="sun";Herd().Trough=Herd().Drink;  // ↳ Sonniger Sommertag, die Tränke deckt nur den gewöhnlichen Bedarf.
        var heat=(V.Lacking(Herd()),Ui.FoldAlarm(Herd()),Ui.FoldHint(Herd(),V.ViewFold(id)!),Ui.MissingCare);  // ↳ Je Tier fehlt ein Liter, alle Stellen warnen.
        V.F.Calendar=calendar;V.F.Weather="rain";Herd().Trough=Math.Max(0,Herd().Drink-Pasture.RainLitres);  // ↳ Regentag, der Regen füllt die fehlenden Liter nachts nach.
        var rain=(V.Lacking(Herd()),Ui.FoldAlarm(Herd()),Ui.FoldHint(Herd(),V.ViewFold(id)!),Ui.MissingCare);  // ↳ Nichts fehlt, keine Stelle warnt.
        V.F.Weather=weather;Herd().Trough=trough;  // ↳ Zurück zum gefüllten Stand.
        Must(heat==(Herd().Animals.Count,true,"Tränke nachfüllen",cared+1)&&rain.Item1==0&&!rain.Item2&&rain.Item3!="Tränke nachfüllen"&&rain.Item4==cared&&
            V.F.Calendar==calendar&&V.F.Weather==weather&&Herd().Trough==trough,$"Sommerhitze und Regen in Fenster, Hofübersicht und Stallhinweis · {heat} · {rain}");  // ↳ Vorher warnte das Fenster bei Regen und schwieg bei Sommerhitze.
        // Zeile „Pflege und Einstreu“ (BP-105.05): Zwei Zeilen Wirkung beginnen 23 Punkte unter dem Titel, eine Zeile bleibt, wo sie war.
        var (twoRows,oneRow)=(Ui.CareRows("Wohlbefinden +8   ·   Mist 14,7 kg"),Ui.CareRows("Heute gepflegt"));  // ↳ Lange und kurze Wirkung, dieselbe Rechnung wie im Fenster.
        Must(twoRows is {Two:true}&&twoRows.Effect-twoRows.Title>=23&&oneRow==(431f,458f,false),$"Pflegezeile mit Abstand zum Titel · {twoRows} · {oneRow}");  // ↳ Vorher 17,5 Punkte.
        Inspect(id,false);yield return 0;Hit("Weidetiere pflegen");yield return 0;Drain();yield return 0;  // ↳ Klauen, Fell und Euter pflegen.
        Must(Herd().Cared,"Tiere gepflegt");  // ↳ Die Pflege gilt bis zur Nacht.
        var dawn=V.Finish();Must(dawn.Ok,dawn.Message);yield return 0;  // ↳ Eine Nacht mit den normalen Regeln.
        Must(Herd() is {Short:0,Thirst:0,Grazed:>0},$"Erste Nacht auf der Weide · Gras {Herd().Grazed} g, Heu {Herd().Fed} g");  // ↳ Satt und ohne Durst.

        // Schur, Melken, Spinnen, Käsen und Joghurt. Vlies und Euter stehen wie nach einigen Wochen auf der Weide.
        var flock=Herd();flock.Animals[0].Wool=1200;flock.Animals[1].Udder=2*Pasture.MilkUnit;flock.Trough=Pasture.TroughLitres;  // ↳ Gültiger Stand, Regen hat die Tränke wieder gefüllt.
        var shear=V.PreviewHerding(id,"pas_shear");var milking=V.PreviewHerding(id,"pas_milk");  // ↳ Vorschau beider Arbeiten.
        Inspect(id,false);yield return 0;Audit();Same("Volles Vlies");  // ↳ Fenster mit vollem Vlies und Euter.
        Must(shear is {Ok:true,Units:2}&&milking is {Ok:true,Units:2}&&Ui.RoleOf("Schafe scheren")==FaceRole.Primary,$"Schur führt vor dem Melken · {shear.Units} {shear.Problem} · {milking.Units} {milking.Problem} · {Ui.RoleOf("Schafe scheren")} · Tränke {Herd().Trough} l");  // ↳ Zwei Portionen Wolle, zwei Liter Milch.
        Hit("Schafe scheren");yield return 0;Drain();yield return 0;  // ↳ Die Figur schert.
        Inspect(id,false);yield return 0;Hit("Melken");yield return 0;Drain();yield return 0;  // ↳ Die Figur melkt.
        Must(V.S.Lots.Single(l=>l.K=="wolle") is {N:2} wool&&wool.Q==shear.Grade&&V.S.Lots.Single(l=>l.K=="milch") is {N:2} milk&&milk.Q==milking.Grade&&  // ↳ Wolle und Milch im Lager.
            Herd().Animals[0].Wool==0&&Herd().Animals[1].Udder==0,"Geschoren und gemolken");  // ↳ Ganze Portionen und Liter, der Vliesrest unter einer Portion fällt beim Scheren ab.
        Inspect(id,false);yield return 0;Hit("Seite Verarbeitung");yield return 0;  // ↳ Zur Verarbeitung.
        Must(Ui.FoldProductsShown,"Seite Verarbeitung");Audit();  // ↳ Die zweite Seite ist offen.
        int woolGrade=V.S.Lots.Single(l=>l.K=="wolle").Q,milkGrade=V.S.Lots.Single(l=>l.K=="milch").Q;  // ↳ Güte der Zutaten.
        Must(Ui.RoleOf("Wolle spinnen 1")==FaceRole.Primary&&Ui.HasAction("Frischkäse 1")&&Ui.Locked("Frischkäse 2")&&  // ↳ Spinnen führt, zwei Käse brauchen vier Liter.
            Ui.TipFor("Frischkäse 2")==V.PreviewHerding(V.Home.Id,"pas_cheese","",milkGrade,2).Problem,"Verarbeitung · "+Ui.TipFor("Frischkäse 2"));  // ↳ Grund aus dem Kern.
        Hit("Wolle spinnen 1");yield return 0;Drain();yield return 0;  // ↳ Eine Portion spinnen.
        Must(V.S.Lots.Single(l=>l.K=="garn") is {N:Pasture.YarnPerWool} yarn&&yarn.Q==woolGrade&&V.AvailableStock("wolle",woolGrade)==1,"Garn gesponnen");  // ↳ Vier Stränge, eine Portion bleibt.
        Inspect(id,false);yield return 0;  // ↳ Neuer Besuch.
        Must(!Ui.FoldProductsShown,"Neuer Besuch beginnt bei den Tieren");Hit("Seite Verarbeitung");yield return 0;  // ↳ Wie im Hühnerstall.
        cash=V.F.Money;Hit("Frischkäse 1");yield return 0;Drain();yield return 0;  // ↳ Einen Frischkäse aus zwei Litern.
        Must(V.S.Lots.Single(l=>l.K=="kaese") is {N:1} cheese&&cheese.Q==milkGrade&&V.AvailableStock("milch",milkGrade)==0&&V.F.Money==cash-Pasture.CheeseCost,"Frischkäse hergestellt");  // ↳ Lab und Salz bezahlt.
        // Ein einzelner Liter reicht nicht für Käse, aber für zwei Gläser Joghurt. Die übrige Wolle führt weiter.
        Herd().Animals[1].Udder=Pasture.MilkUnit;  // ↳ Ein Liter im Euter wie nach einem Tag.
        Inspect(id,false);yield return 0;Hit("Melken");yield return 0;Drain();yield return 0;  // ↳ Die Figur melkt einen Liter.
        int cupGrade=V.S.Lots.Single(l=>l.K=="milch").Q;  // ↳ Güte des neuen Liters.
        Inspect(id,false);yield return 0;Hit("Seite Verarbeitung");yield return 0;Audit();  // ↳ Verarbeitung mit einem Liter Milch.
        Must(Ui.RoleOf("Wolle spinnen 1")==FaceRole.Primary&&Ui.HasAction("Joghurt 1")&&Ui.Locked("Frischkäse 1")&&Ui.Locked("Joghurt 2")&&  // ↳ Joghurt aus einem Liter ist frei, Käse und zwei Liter fehlen.
            Ui.TipFor("Joghurt 2")==V.PreviewHerding(V.Home.Id,"pas_yogurt","",cupGrade,2).Problem,"Joghurt · "+Ui.TipFor("Joghurt 2"));  // ↳ Grund aus dem Kern.
        cash=V.F.Money;Hit("Joghurt 1");yield return 0;Drain();yield return 0;  // ↳ Einen Liter ansetzen.
        Must(V.S.Lots.Single(l=>l.K=="joghurt") is {N:Pasture.JarsPerLitre} jar&&jar.Q==cupGrade&&V.AvailableStock("milch",cupGrade)==0&&  // ↳ Zwei Gläser derselben Güte.
            V.F.Money==cash-Pasture.YogurtCost*Pasture.JarsPerLitre,"Joghurt angesetzt");  // ↳ Kultur und Gläser bezahlt.

        // Hilfe über F1 und das Weltmenü erklärt die Weidetiere, nicht die Hühner.
        Inspect(id,false);yield return 0;KeyPress(Key.F1);yield return 0;  // ↳ F1 im offenen Fenster des Offenstalls.
        Must(Ui.Explaining&&Ui.GuideTopic==Pasture.Kind,"F1 am Offenstall");Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Die Anleitung der Weidetiere.
        Open("");yield return 0;  // ↳ Freie Ansicht.
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Die Karte erscheint in der Mitte des Fensters.
        var entries=V.ActionsAt(id,Crop,Density);  // ↳ Zeilen der Karte aus dem Kern.
        Context(V.By(id)!,size*.5f);yield return 0;  // ↳ Rechtsklick auf den Stall.
        Ui.AuditWorldMenu(entries,"Offenstall");views++;  // ↳ Jede Zeile wie im Katalog, der Verweis ist bekannt.
        Hit("Objekthilfe");yield return 0;  // ↳ Hilfe zum Objekt.
        Must(Ui.Explaining&&Ui.GuideTopic==Pasture.Kind,"Objekthilfe am Offenstall");Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Dasselbe Thema wie im Fenster.
        Context(V.By(id)!,size*.5f);yield return 0;Hit(Hud.FoldLink);yield return 0;  // ↳ Verweis ins Fenster.
        Must(Panel=="flock"&&Target?.Id==id,"Verweis ins Fenster der Weidetiere");  // ↳ Dasselbe Fenster wie über den Stall.

        // Hofübersicht und Hofsuche führen zum selben Fenster.
        Open("farm");yield return 0;Audit();  // ↳ Die Zeile des Stalls.
        Must(Ui.HasAction("Ansehen "+id)&&Ui.HasAction("Betreten "+id),"Zeile in der Hofübersicht");  // ↳ Beide Wege der Zeile.
        Hit("Ansehen "+id);yield return 0;Must(Panel=="","Ansehen schließt die Übersicht");  // ↳ Der Blick geht in die Welt.
        Open("farm");yield return 0;Hit("Betreten "+id);yield return 0;  // ↳ Öffnen über die Zeile.
        Must(Panel=="flock"&&Target?.Id==id,"Öffnen aus der Hofübersicht");  // ↳ Dasselbe Fenster.
        Open("");yield return 0;Open("find");yield return 0;  // ↳ Hofsuche aus der freien Ansicht.
        var find=Ui.Widget<LineEdit>("global");  // ↳ Das Suchfeld der Hofsuche.
        find.GrabFocus();find.Text="Schaf";find.EmitSignal(LineEdit.SignalName.TextChanged,"Schaf");yield return 0;  // ↳ Wie eine Eingabe über die Tastatur.
        Must(Ui.HasAction("Treffer Schafe und Ziegen"),"Hofsuche findet die Weidetiere unter Schaf");Audit();  // ↳ Der Treffer steht in der Liste.
        Hit("Treffer Schafe und Ziegen");yield return 0;  // ↳ Der Spieler wählt den Treffer.
        Must(Panel=="flock"&&Target?.Id==id,"Hofsuche führt zum Offenstall");  // ↳ Dasselbe Fenster wie über die Hofübersicht.

        // Speichern und Laden behalten Tiere, Heu, Tränke und Waren.
        Open("");yield return 0;var saved=ValleyStore.Encode(V);  // ↳ Stand vor dem Speichern.
        Slot=3;Must(Save(false),"Speichern mit Weidetieren");var old=V;Load(3);yield return 0;  // ↳ Speichern und erneut laden.
        Must(V!=old&&ValleyStore.Encode(V).SequenceEqual(saved)&&Herd().Animals.Count==2&&V.S.Pasture!.Spun==1&&V.S.Pasture.Cheese==1,"Weidetiere nach dem Laden");  // ↳ Der geladene Hof gleicht dem gespeicherten.

        // Ausmisten bei verschmutzter Einstreu: der Mist geht auf den Haufen.
        var dirty=Herd();var pasture=V.S.Pasture!;int extra=dirty.DirtyLimit+1-dirty.Dung;  // ↳ Mist bis knapp über die Grenze, für Schafe und Ziegen 4 kg je Tier.
        if(extra>0){dirty.Dung+=extra;pasture.DungMade+=extra;}  // ↳ Als angefallener Mist gebucht, die Bilanz bleibt geschlossen.
        int dung=dirty.Dung,heap=pasture.HeapGrams;  // ↳ Mengen vor dem Ausmisten.
        Inspect(id,false);yield return 0;Audit();Same("Verschmutzte Einstreu");Must(Ui.FoldAlarm(Herd()),$"Verschmutzte Einstreu warnt in Fenster und Hofübersicht · Hunger {Herd().Short}, Durst {Herd().Thirst}");  // ↳ Fenster mit verschmutzter Einstreu, Schmutz allein zählt als dringend.
        Must(Ui.RoleOf("Offenstall ausmisten")==FaceRole.Primary,"Ausmisten führt");  // ↳ Schmutz vor Ertrag.
        Hit("Offenstall ausmisten");yield return 0;Drain();yield return 0;  // ↳ Die Figur mistet aus.
        Must(Herd().Dung==0&&V.S.Pasture!.HeapGrams==heap+dung,"Ausgemistet");  // ↳ Kein Gramm geht verloren.
        Must(Hud.HeapLine(V.ViewFold(id)!).EndsWith($"reif von {Pasture.Weight(heap+dung)}",StringComparison.Ordinal),$"Misthaufen nach dem Ausmisten · {Hud.HeapLine(V.ViewFold(id)!)}");  // ↳ Der Haufen nennt jetzt reifen Anteil und ganze Menge.

        // Abgabe mit Rückfrage: der erste Klick fragt nach, ein neuer Besuch verwirft die Frage.
        var goat=Herd().Animals.Single(a=>a.Kind=="ziege");  // ↳ Die Ziege soll gehen.
        Inspect(id,false);yield return 0;Hit("Abgeben "+goat.Id);yield return 0;  // ↳ Erster Klick.
        Must(V.Player.Jobs.Count==0&&Ui.RoleOf("Abgeben "+goat.Id)==FaceRole.Critical&&Herd().Animals.Count==2,"Rückfrage vor der Abgabe");Audit();  // ↳ Noch nichts vorgemerkt.
        Open("");yield return 0;Inspect(id,false);yield return 0;Hit("Abgeben "+goat.Id);yield return 0;  // ↳ Neuer Besuch, wieder nur die Frage.
        Must(V.Player.Jobs.Count==0,"Neuer Besuch fragt erneut");Hit("Abgeben "+goat.Id);yield return 0;Drain();yield return 0;  // ↳ Bestätigen und abgeben.
        Must(Herd().Animals.Select(a=>a.Kind).SequenceEqual(["schaf"])&&V.S.Pasture!.Given==1&&Architecture.FoldStock(Herd())==5,"Ziege abgegeben");  // ↳ Nur das Schaf bleibt.
        Inspect(id,false);yield return 0;Hit("Offenstall bearbeiten");yield return 0;  // ↳ Verweis zur Karte mit Versetzen und Abbau.
        Must(Panel=="info"&&Target?.Id==id,"Karte des Offenstalls");Audit();  // ↳ Die Gebäudekarte des Stalls.

        var found=Ui.FaceIssues.Except(issues).ToArray();Must(found.Length==0,string.Join(" / ",found));  // ↳ Keine neuen Befunde an Beschriftungen und Trefferflächen.
        Open("");Store=primary;Slot=slot;  // ↳ Stellt Speicherort und Platz wieder her.
        GD.Print($"OK WEIDETIERE SPIEL · Modell in der Fläche mit Tieren und Auslage für Milch, Käse, Joghurt, Wolle, Garn und Kuhmilch · Bau über die Hofübersicht für {Euro.Show(Spec.All[Pasture.Kind].Price)}, ",  // ↳ Gibt das Ergebnis aus.
            $"Schaf und Ziege erst am Stall bezahlt · Heu, Tränke und Pflege, leere Tränke im Stallhinweis, Wasser bei Sommerhitze und Regen in Fenster und Hofübersicht wie im Stallhinweis, Morgenrunde und Flächengießen lassen das Tränkenwasser, erste Nacht auf der Weide · Schur, Melken, Garn, Frischkäse und Joghurt über das Fenster · ",  // ↳ Ergänzt die Arbeiten.
            $"F1, Objekthilfe, Weltmenü, Hofübersicht und Hofsuche führen zum Offenstall · Speichern und Laden · Ausmisten ohne Verlust · Schmutz warnt wie in der Hofübersicht, Misthaufen erst leer · Abgabe mit Rückfrage · Pflegezeile auch in zwei Zeilen mit Abstand zum Titel · {views} Ansichten ohne neue Befunde");  // ↳ Ergänzt Wege und Regeln.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Hinterlässt einen frischen Hof ohne offenes Fenster.
    }  // ↳ Ende von PastureChecks
}  // ↳ Ende von Main
