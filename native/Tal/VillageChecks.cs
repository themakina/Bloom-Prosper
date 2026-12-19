using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Dedicated, opt-in visual inspection. Never touches a player slot.
    IEnumerable<int> StreetSurvey(){  // ↳ Definiert StreetSurvey mit Rückgabetyp IEnumerable<int>
        SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
        void Look(Site b,float metres,float tilt,float heading,float forward=0,float right=0){  // ↳ Definiert die lokale Funktion Look
            float turn=-b.Dir*Mathf.Pi/2;  // ↳ Initialisiert turn mit -b.Dir*Mathf.Pi/2
            World.Focus(WorldView.Locate(b)+new Vector3(right,0,forward).Rotated(Vector3.Up,turn),metres);  // ↳ Ruft World.Focus auf
            World.Pitch=tilt;World.Yaw=turn+heading;World.Camera(V,0,true);  // ↳ Setzt World.Pitch auf tilt
        }  // ↳ Ende von Look
        foreach(var b in V.S.Sites.Where(b=>b.Kind is "hut" or "inn" or "house")){  // ↳ Verarbeitet jedes b aus V.S.Sites.Where(b=>b.Kind is "hut" or…
            World.FrameSite(b);  // ↳ Ruft World.FrameSite mit b auf
            yield return 0;yield return 0;Shot("Ort-"+V.AddressOf(b).Form);  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Schleife über V.S.Sites.Where(b=>b.Kind is…
        World.FrameSite(V.Market);  // ↳ Ruft World.FrameSite mit V.Market auf
        yield return 0;yield return 0;Shot("Platz");  // ↳ Gibt 0 als nächsten Wert aus
        // Zeitsprünge in Spielminuten, gleich für jede Tageslänge.
        V.Advance(336/Valley.ClockRate);  // ↳ Rückt die Simulation um 336/Valley.ClockRate vor
        Look(V.Market,11.8f,.562f,-.328f,1.52f,-4.18f);  // ↳ Ruft Look auf
        yield return 0;yield return 0;Shot("Mittag");  // ↳ Gibt 0 als nächsten Wert aus
        for(int i=0;i<5;i++){  // ↳ Wiederholt den Schritt, solange i<5
            var inn=V.S.Sites.Single(b=>b.Kind=="inn");  // ↳ Initialisiert inn mit den eindeutigen Treffer aus V.S.Sites
            if(i==0)Look(inn,15,.53f,-.62f,4.2f,1.65f);  // ↳ Ruft Look auf, falls i==0
            if(i==1)Look(inn,14,.46f,-.92f,3.8f,1.46f);  // ↳ Ruft Look auf, falls i==1
            if(i==2)Look(inn,14,.661f,-.874f,4,2.4f);  // ↳ Ruft Look auf, falls i==2
            if(i==3)Look(inn,16,.468f,-.459f,4,1.3f);  // ↳ Ruft Look auf, falls i==3
            if(i==4)Look(inn,14,.51f,-1.147f,3.8f,2.04f);  // ↳ Ruft Look auf, falls i==4
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Shot($"Ort-Nah-{i}");  // ↳ Ruft Shot mit $"Ort-Nah-{i}" auf
        }  // ↳ Ende von Zählschleife
        V.Advance(492/Valley.ClockRate);  // ↳ Rückt die Simulation um 492/Valley.ClockRate vor
        World.FrameSite(V.Market);  // ↳ Ruft World.FrameSite mit V.Market auf
        yield return 0;yield return 0;Shot("Abend");  // ↳ Gibt 0 als nächsten Wert aus
        V.Advance(180/Valley.ClockRate);  // ↳ Rückt die Simulation um 180/Valley.ClockRate vor
        yield return 0;yield return 0;Shot("Nacht");  // ↳ Gibt 0 als nächsten Wert aus
        SwitchPhoto();  // ↳ Ruft SwitchPhoto auf
        foreach(int frame in VillageChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus VillageChecks()
    }  // ↳ Ende von StreetSurvey

    IEnumerable<int> VillageChecks(){  // ↳ Definiert VillageChecks mit Rückgabetyp IEnumerable<int>
        phase="Dorfplatz";  // ↳ Setzt phase auf "Dorfplatz"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var homes=V.S.Sites.Where(b=>b.Kind is "hut" or "inn" or "house").ToArray();  // ↳ Initialisiert homes mit ein Array aus V.S.Sites.Where(b=>b.Kind is "hut" or…
        foreach(var b in homes){  // ↳ Verarbeitet jedes b aus homes
            var house=World.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(b)));  // ↳ Initialisiert house mit den eindeutigen Treffer aus World.GetChildren()…
            var bounds=house.Transform*house.GetAabb();  // ↳ Initialisiert bounds mit house.Transform*house.GetAabb()
            Must(bounds.Position.X>=b.At.X-.01f&&bounds.End.X<=b.At.X+b.W+.01f&&  // ↳ Prüft bounds.Position.X>=b.At.X-…
                 bounds.Position.Z>=b.At.Z-.01f&&bounds.End.Z<=b.At.Z+b.D+.01f,"Überstand "+b.Kind);  // ↳ Verknüpft die Teilausdrücke mit >=
        }  // ↳ Ende von Schleife über homes
        Must(V.Buyers.All(x=>!World.Outdoors(x.Id)),"Keine Doppelgänger");  // ↳ Prüft „Keine Doppelgänger“
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        Hit("Karte");yield return 0;Hit("Karte Ansicht");yield return 0;Hit(V.S.Village);yield return 0;yield return 0;  // ↳ Wählt das Dorf über den Reiter Ansicht der Karte.
        Must(Target==V.Market&&Panel=="info","Ortsname");  // ↳ Prüft „Ortsname“
        Hit("Haus Hanna");yield return 0;yield return 0;  // ↳ Löst „Haus Hanna“ im Test aus
        Must(Target?.Kind=="inn","Gasthof wählen");  // ↳ Prüft „Gasthof wählen“
        Hit("Zum Dorfplatz");yield return 0;  // ↳ Löst „Zum Dorfplatz“ im Test aus
        Hit("Besuch Leon");yield return 0;  // ↳ Löst „Besuch Leon“ im Test aus
        Must(World.Tracking(V.S.People[5])&&before.SequenceEqual(ValleyStore.Encode(V)),"Folgen ohne Buchung");  // ↳ Prüft „Folgen ohne Buchung“
        Audio.UpdateSound(V,.1f,false,true);  // ↳ Ruft Audio.UpdateSound auf
        int start=Audio.HeardSteps;  // ↳ Initialisiert start mit Audio.HeardSteps
        for(int i=0;i<80;i++){V.Advance(.1);Audio.UpdateSound(V,.1f,false,true);}  // ↳ Wiederholt den Schritt, solange i<80
        Must(Audio.HeardSteps>start,"Räumliche Schritte");  // ↳ Prüft „Räumliche Schritte“
        int contacts=Audio.HeardSteps;  // ↳ Initialisiert contacts mit Audio.HeardSteps
        for(int i=0;i<12;i++)Audio.UpdateSound(V,.15f,true,true);  // ↳ Wiederholt den Schritt, solange i<12
        Must(Audio.HeardSteps==contacts,"Ruhe bei Pause");  // ↳ Prüft „Ruhe bei Pause“
        // 320 Spielminuten weiter, gleich für jede Tageslänge.
        Audio.UpdateSound(V,.1f,false,false);V.Advance(320/Valley.ClockRate);yield return 0;yield return 0;  // ↳ Ruft Audio.UpdateSound auf
        Must(Audio.HeardSteps==contacts,"Stumm");  // ↳ Prüft „Stumm“
        Must(V.Buyers.All(a=>World.Outdoors(a.Id)&&V.Companion(a)!=null),"Paarweise Begegnung");  // ↳ Prüft „Paarweise Begegnung“
        Hit("Karte");yield return 0;Hit("Karte Ansicht");yield return 0;Hit(V.S.Village);yield return 0;yield return 0;Shot("village-street");  // ↳ Wählt das Dorf über den Reiter Ansicht der Karte.
        Hit("Haus Jonas");yield return 0;yield return 0;Shot("village-guest");  // ↳ Löst „Haus Jonas“ im Test aus
        Hit("Jonas folgen");yield return 0;  // ↳ Löst „Jonas folgen“ im Test aus
        Must(World.Tracking(V.S.People[3]),"Kamera auf Jonas");  // ↳ Prüft „Kamera auf Jonas“
        Hit("Karte");yield return 0;Hit("Karte Ansicht");yield return 0;Hit(V.S.Village);yield return 0;  // ↳ Wählt das Dorf über den Reiter Ansicht der Karte.
        Hit("Waren anbieten");yield return 0;  // ↳ Löst „Waren anbieten“ im Test aus
        Must(Panel=="shop"&&OfferId==V.Market.Id,"Marktangebot");  // ↳ Prüft „Marktangebot“
        Open("");V.S.Lights=false;V.Advance(492/Valley.ClockRate);yield return 0;  // ↳ Ruft Open mit "" auf
        var lamps=World.GetChildren().OfType<MeshInstance3D>().Select(b=>b.GetNodeOrNull<OmniLight3D>("Light")).OfType<OmniLight3D>().ToArray();  // ↳ Initialisiert lamps mit ein Array aus World.GetChildren().OfType<MeshInstance3D>…
        Must(lamps.Length==3&&lamps.All(l=>l.Visible),"Gemeinde unabhängig vom Hof");  // ↳ Prüft „Gemeinde unabhängig vom Hof“
        Must(V.Buyers.All(a=>!World.Outdoors(a.Id)&&World.Lamplight(a.Id)>.9f),"Abendfenster");  // ↳ Prüft „Abendfenster“
        V.Advance(180/Valley.ClockRate);yield return 0;  // ↳ Rückt die Simulation um 180/Valley.ClockRate vor
        Must(V.Buyers.All(a=>World.Lamplight(a.Id)==0&&!World.ThresholdLit(a.Id))&&lamps.All(l=>l.Visible),"Nachtruhe");  // ↳ Prüft „Nachtruhe“
        if(Store.Exists(3)&&!OS.GetCmdlineUserArgs().Contains("--tal-ort")){  // ↳ Führt den Zweig aus, wenn Store.Exists(3)&&!OS.GetCmdlineUserArgs(…
            LoadWorld(Store.Load(3));  // ↳ Ruft LoadWorld mit Store.Load(3) auf
            for(int i=0;i<1300&&V.Selling;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1300&&V.Selling
            var customer=V.Buyers.Single(a=>a.Shopping!=null);  // ↳ Initialisiert customer mit den eindeutigen Treffer aus V.Buyers
            Must(V.Stock==0&&customer.Shopping is {K:"radish",Units:1},"Einkauf geladen");  // ↳ Prüft „Einkauf geladen“
            World.Track(customer);World.Distance=7;World.Pitch=.384f;  // ↳ Ruft World.Track mit customer auf
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            var avatar=World.GetChildren().OfType<Person>().ElementAt(customer.Id);  // ↳ Initialisiert avatar mit World.GetChildren().OfType<Person>()…
            var cargo=avatar.GetNode<MeshInstance3D>("Erntekorb/Verkaufsware");  // ↳ Initialisiert cargo mit avatar.GetNode<MeshInstance3D>…
            Must(cargo.IsVisibleInTree()&&cargo.Mesh!=null,"Korb mit Ware");  // ↳ Prüft „Korb mit Ware“
            Shot("village-basket");  // ↳ Ruft Shot mit "village-basket" auf
            for(int i=0;i<1000&&customer.Shopping!=null;i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000&&customer.Shopping!=null
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(!cargo.IsVisibleInTree()&&customer.Shopping==null&&V.Stock==0&&customer.Visits==1,"Waren am Ziel");  // ↳ Prüft „Waren am Ziel“
            GD.Print("OK Einkauf · Übergabe, sichtbarer Korb, Heimweg, Ankunft und genau ein Besuch");  // ↳ Gibt "OK Einkauf · Übergabe,… aus
        }  // ↳ Ende von Bedingung Store.Exists(3)&&!OS…
        GD.Print("OK Dorfklang · 3D-Schrittimpulse im Wegtest, Pause und Stummschaltung");  // ↳ Gibt "OK Dorfklang · 3D-Schrittimpuls… aus
        GD.Print("OK Dorfleben · Hausgrenzen, Marktplatz, Adressen, Personenfokus, Treffen, Verkaufseinstieg, Straßenlicht und Nachtruhe");  // ↳ Gibt "OK Dorfleben · Hausgrenzen,… aus
    }  // ↳ Ende von VillageChecks
}  // ↳ Ende von Main
