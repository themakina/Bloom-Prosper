using Godot;
namespace Tal;

public partial class Main
{
    // Dedicated, opt-in visual inspection. Never touches a player slot.
    IEnumerable<int> StreetSurvey(){
        SwitchPhoto();
        void Look(Site b,float metres,float tilt,float heading,float forward=0,float right=0){
            float turn=-b.Dir*Mathf.Pi/2;
            World.Focus(WorldView.Locate(b)+new Vector3(right,0,forward).Rotated(Vector3.Up,turn),metres);
            World.Pitch=tilt;World.Yaw=turn+heading;World.Camera(V,0,true);
        }
        foreach(var b in V.S.Sites.Where(b=>b.Kind is "hut" or "inn" or "house")){
            World.FrameSite(b);
            yield return 0;yield return 0;Shot("Ort-"+V.AddressOf(b).Form);
        }
        World.FrameSite(V.Market);
        yield return 0;yield return 0;Shot("Platz");
        // Zeitsprünge in Spielminuten, gleich für jede Tageslänge.
        V.Advance(336/Valley.ClockRate);
        Look(V.Market,11.8f,.562f,-.328f,1.52f,-4.18f);
        yield return 0;yield return 0;Shot("Mittag");
        for(int i=0;i<5;i++){
            var inn=V.S.Sites.Single(b=>b.Kind=="inn");
            if(i==0)Look(inn,15,.53f,-.62f,4.2f,1.65f);
            if(i==1)Look(inn,14,.46f,-.92f,3.8f,1.46f);
            if(i==2)Look(inn,14,.661f,-.874f,4,2.4f);
            if(i==3)Look(inn,16,.468f,-.459f,4,1.3f);
            if(i==4)Look(inn,14,.51f,-1.147f,3.8f,2.04f);
            yield return 0;yield return 0;
            Shot($"Ort-Nah-{i}");
        }
        V.Advance(492/Valley.ClockRate);
        World.FrameSite(V.Market);
        yield return 0;yield return 0;Shot("Abend");
        V.Advance(180/Valley.ClockRate);
        yield return 0;yield return 0;Shot("Nacht");
        SwitchPhoto();
        foreach(int frame in VillageChecks())yield return frame;
    }

    IEnumerable<int> VillageChecks(){
        phase="Dorfplatz";
        LoadWorld(Valley.Create(263));
        yield return 0;yield return 0;
        var homes=V.S.Sites.Where(b=>b.Kind is "hut" or "inn" or "house").ToArray();
        foreach(var b in homes){
            var house=World.GetChildren().OfType<MeshInstance3D>().Single(m=>m.Position.IsEqualApprox(WorldView.Locate(b)));
            var bounds=house.Transform*house.GetAabb();
            Must(bounds.Position.X>=b.At.X-.01f&&bounds.End.X<=b.At.X+b.W+.01f&&
                 bounds.Position.Z>=b.At.Z-.01f&&bounds.End.Z<=b.At.Z+b.D+.01f,"Überstand "+b.Kind);
        }
        Must(V.Buyers.All(x=>!World.Outdoors(x.Id)),"Keine Doppelgänger");
        var before=ValleyStore.Encode(V);
        Hit("Karte");yield return 0;Hit(V.S.Village);yield return 0;yield return 0;
        Must(Target==V.Market&&Panel=="info","Ortsname");
        Hit("Haus Hanna");yield return 0;yield return 0;
        Must(Target?.Kind=="inn","Gasthof wählen");
        Hit("Zum Dorfplatz");yield return 0;
        Hit("Besuch Leon");yield return 0;
        Must(World.Tracking(V.S.People[5])&&before.SequenceEqual(ValleyStore.Encode(V)),"Folgen ohne Buchung");
        Audio.UpdateSound(V,.1f,false,true);
        int start=Audio.HeardSteps;
        for(int i=0;i<80;i++){V.Advance(.1);Audio.UpdateSound(V,.1f,false,true);}
        Must(Audio.HeardSteps>start,"Räumliche Schritte");
        int contacts=Audio.HeardSteps;
        for(int i=0;i<12;i++)Audio.UpdateSound(V,.15f,true,true);
        Must(Audio.HeardSteps==contacts,"Ruhe bei Pause");
        // 320 Spielminuten weiter, gleich für jede Tageslänge.
        Audio.UpdateSound(V,.1f,false,false);V.Advance(320/Valley.ClockRate);yield return 0;yield return 0;
        Must(Audio.HeardSteps==contacts,"Stumm");
        Must(V.Buyers.All(a=>World.Outdoors(a.Id)&&V.Companion(a)!=null),"Paarweise Begegnung");
        Hit("Karte");yield return 0;Hit(V.S.Village);yield return 0;yield return 0;Shot("village-street");
        Hit("Haus Jonas");yield return 0;yield return 0;Shot("village-guest");
        Hit("Jonas folgen");yield return 0;
        Must(World.Tracking(V.S.People[3]),"Kamera auf Jonas");
        Hit("Karte");yield return 0;Hit(V.S.Village);yield return 0;
        Hit("Waren anbieten");yield return 0;
        Must(Panel=="shop"&&OfferId==V.Market.Id,"Marktangebot");
        Open("");V.S.Lights=false;V.Advance(492/Valley.ClockRate);yield return 0;
        var lamps=World.GetChildren().OfType<MeshInstance3D>().Select(b=>b.GetNodeOrNull<OmniLight3D>("Light")).OfType<OmniLight3D>().ToArray();
        Must(lamps.Length==3&&lamps.All(l=>l.Visible),"Gemeinde unabhängig vom Hof");
        Must(V.Buyers.All(a=>!World.Outdoors(a.Id)&&World.Lamplight(a.Id)>.9f),"Abendfenster");
        V.Advance(180/Valley.ClockRate);yield return 0;
        Must(V.Buyers.All(a=>World.Lamplight(a.Id)==0&&!World.ThresholdLit(a.Id))&&lamps.All(l=>l.Visible),"Nachtruhe");
        if(Store.Exists(3)&&!OS.GetCmdlineUserArgs().Contains("--tal-ort")){
            LoadWorld(Store.Load(3));
            for(int i=0;i<1300&&V.Selling;i++)V.Advance(.05);
            var customer=V.Buyers.Single(a=>a.Shopping!=null);
            Must(V.Stock==0&&customer.Shopping is {K:"radish",Units:1},"Einkauf geladen");
            World.Track(customer);World.Distance=7;World.Pitch=.384f;
            yield return 0;yield return 0;
            var avatar=World.GetChildren().OfType<Person>().ElementAt(customer.Id);
            var cargo=avatar.GetNode<MeshInstance3D>("Erntekorb/Verkaufsware");
            Must(cargo.IsVisibleInTree()&&cargo.Mesh!=null,"Korb mit Ware");
            Shot("village-basket");
            for(int i=0;i<1000&&customer.Shopping!=null;i++)V.Advance(.05);
            yield return 0;
            Must(!cargo.IsVisibleInTree()&&customer.Shopping==null&&V.Stock==0&&customer.Visits==1,"Waren am Ziel");
            GD.Print("OK Einkauf · Übergabe, sichtbarer Korb, Heimweg, Ankunft und genau ein Besuch");
        }
        GD.Print("OK Dorfklang · 3D-Schrittimpulse im Wegtest, Pause und Stummschaltung");
        GD.Print("OK Dorfleben · Hausgrenzen, Marktplatz, Adressen, Personenfokus, Treffen, Verkaufseinstieg, Straßenlicht und Nachtruhe");
    }
}
