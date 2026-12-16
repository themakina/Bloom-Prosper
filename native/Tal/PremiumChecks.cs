using Godot;
namespace Tal;

public partial class Hud
{
    internal int AuditPremium(){
        var viewport=new Rect2(Vector2.Zero,ScreenSize).Grow(.5f);
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();
        if(bounds.Count==0)throw new InvalidOperationException("Bedienung fehlt · "+App.Panel);
        for(int i=0;i<bounds.Count;i++){
            var (rect,label)=bounds[i];
            if(!viewport.Encloses(rect)||!rect.HasArea())
                throw new InvalidOperationException($"Außerhalb · {App.Panel} · {label} {rect}");
            foreach(var next in bounds.Skip(i+1)){
                if(rect.Grow(-.5f).Intersects(next.rect))
                    throw new InvalidOperationException($"Überlagerung · {App.Panel} · {label} {rect} / {next.label} {next.rect}");
            }
        }
        return bounds.Count;
    }
}

public partial class WorldView
{
    internal (float X,float Z,float Storm) Lodged(Site bed)=>signals.Lodged(bed);
}

public partial class Main
{
    IEnumerable<int> PremiumChecks(){
        phase="Hofansicht";
        // Apply after window creation so the window manager cannot silently
        // substitute the desktop work area for the requested test resolution.
        if(OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--tal-format=")) is {} requested){
            var parts=requested[13..].Split('x');
            var size=new Vector2I(int.Parse(parts[0]),int.Parse(parts[1]));
            Must(size.X is >=1280 and <=4096&&size.Y is >=720 and <=2160,"Prüfformat");
            GetWindow().Borderless=true;
            GetWindow().Size=size;
            for(int i=0;i<4;i++)yield return 0;
            Must(GetWindow().Size==size,"Fenster "+GetWindow().Size+" statt "+size);
        }
        var desk=Desk;
        Desk=new();
        int regions=0;
        LoadWorld(Example());World.MorningView(V);
        for(int i=0;i<7;i++)yield return 0;
        regions+=Ui.AuditPremium();
        Must(Ui.HasAction("Feuchte am Beet")&&Ui.HasAction("Markthalle"),"Beet und Markt erreichbar");
        var water=V.S.Water.Can;
        Hit("Karte");yield return 0;
        Hit("Vegetation");yield return 0;
        Hit("Klima Wind");yield return 0;
        var glass=V.S.Sites.First(x=>x.Kind=="glass"&&x.Owner==0);
        Ui.OpenNature(glass);yield return 0;
        Must(Frozen&&Ui.HasAction("Windvergleich")&&Ui.SelectedWind.Shelter==.95f,"Unter Glas");
        var reference=Ui.SelectedWind;
        Must(reference.Speed==V.Airflow.Speed*(1-.95f),"Wind zur Spielzeit");
        Hit("Windvergleich");yield return 0;
        Hit("Nächste Fläche");yield return 0;
        Must(Ui.ComparedWind==reference&&Ui.SelectedWind!=reference,"Vergleich über Flächengrenze");
        Hit("Vorige Fläche");yield return 0;
        Hit("Windvergleich");yield return 0;
        Must(Ui.ComparedWind==null&&V.S.Water.Can==water,"Vergleich lösen");
        var shifted=new Rect2(418,223,480,480);
        Must(Hud.MapIndex(shifted,new(419,224))==0&&Hud.MapIndex(shifted,new(897,702))==575&&
            Hud.MapIndex(shifted,new(513,279))==52,"Kartenränder und Versatz");
        // The map, its readings and the moving meadow share one local air.
        var regional=V.Airflow;
        var meadow=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.At(c)==null)
            .Select(c=>(Cell:c,Air:V.Climate.WindAt(c,regional))).ToArray();
        var eddy=meadow.FirstOrDefault(m=>m.Air.Character==AirCharacter.Eddy);
        var open=meadow.FirstOrDefault(m=>m.Air.Character==AirCharacter.Open&&m.Air.Shelter<.02f);
        Must(eddy.Air.Speed>0&&open.Air.Speed>0,"Wirbel und freies Feld im Schaugarten");
        Ui.OpenNature(eddy.Cell);yield return 0;
        Must(Ui.SelectedWind==eddy.Air&&Ui.MapFlow is {Turned:>0,Eddies:>0},"Wirbel auf der Karte");
        Ui.OpenNature(open.Cell);yield return 0;
        var aloft=Ui.WindAloft;
        Must(Ui.SelectedWind==open.Air&&aloft.Length==3&&aloft[0].Speed<aloft[1].Speed&&aloft[1].Speed<aloft[2].Speed
            &&aloft[1].Speed==open.Air.Speed,"Höhenwerte");
        float angle=WindField.Heading(regional)*MathF.Tau/WindField.Headings;
        var sampled=new Wind(MathF.Cos(angle),MathF.Sin(angle),1,1);
        int whirls=Enumerable.Range(0,72*72).Count(i=>V.Climate.WindAt(new(i%72-36,i/72-36),sampled).Character==AirCharacter.Eddy);
        Must(whirls>0&&World.AirPattern.Eddies==whirls&&World.AirPattern.Turned>0,"Pflanzenbewegung aus dem Kartenmodell");
        GD.Print($"OK WINDKARTE · Navigation, Ortswind, lokale Pfeile ({Ui.MapFlow.Turned} gedreht, {Ui.MapFlow.Eddies} Wirbel, {Ui.MapFlow.Jets} Düsen), Höhenwerte, Pflanzenfeld, Feldwechsel, Vergleich, Lösen und Kartenversatz");
        // A crop is asked at the height of its own crown: now for its motion
        // and at the reference hour for strain and storm.
        var tall=V.F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id) is {Kind:not "glass"})
            .OrderByDescending(t=>PlantMechanics.Of(t.Crop).Height).First();
        Ui.OpenNature(V.By(tall.Id)!);yield return 0;
        var felt=Ui.CropWind.GetValueOrDefault();
        Must(Ui.CropWind!=null&&felt==V.WindLoadOn(tall,regional)&&Ui.CropDay==V.WindLoadOn(tall)
            &&felt.Crown>.05f&&felt.Air.Gust>=felt.Air.Speed&&felt.Lodge<felt.Break,"Wind in Kronenhöhe im Standortfenster");
        Ui.OpenNature(open.Cell);yield return 0;
        Must(Ui.CropWind==null&&Ui.CropDay==null&&Ui.WindAloft.Length==3,"Freies Feld ohne Kultur");
        // The meshes carry the table that also decides about wind damage.
        foreach(var key in new[]{"sunflower","lettuce","chive","tomato","carrot"}){
            var sway=Crops.Sway(key,4);
            var model=Crops.Model(key,4,false,false,1,0);
            try{
                var mesh=model.GetNode<MeshInstance3D>("Kultur").Mesh;
                using var parts=mesh.SurfaceGetArrays(0);
                var tissue=parts[(int)Mesh.ArrayType.Custom2].AsByteArray();
                var tags=parts[(int)Mesh.ArrayType.TexUV2].AsVector2Array();
                Must(tags.Length>100&&tissue.Length==4*tags.Length&&Enumerable.Range(0,tags.Length).All(i=>
                    tissue[4*i+2]==sway.Swing&&tissue[4*i+3]==sway.Temper&&tags[i].Y>=.789f*sway.Give&&tags[i].Y<=1.181f*sway.Give),
                    "Mechanik im Pflanzennetz "+key);
            }finally{model.Free();}
        }
        var stalk=Crops.Sway("sunflower",4);
        Must(stalk.Period>2*Crops.Sway("lettuce",4).Period&&Crops.Sway("sunflower",2).Period<stalk.Period
            &&Crops.Sway("chive",4).Give>stalk.Give&&stalk.Give>3*Crops.Sway("lettuce",4).Give
            &&Crops.Sway("carrot",4).Temper%16>Crops.Sway("kale",4).Temper%16,"Arten schwingen verschieden");
        var limbs=OrchardTree.Limbs();
        string canopy=GetTree().Root.FindChild("Äste",true,false) is MeshInstance3D{MaterialOverride:ShaderMaterial bark}?bark.Shader.Code:"";
        Must(limbs.Trunk<limbs.Bough&&limbs.Bough<limbs.Leaf&&limbs.BoughPeriod<limbs.TrunkPeriod&&limbs.TrunkSettle>limbs.TrunkPeriod
            &&canopy.Contains("const float bough_give=")&&canopy.Contains("rebound(gust,trunk_period,trunk_settle)"),"Stamm, Ast und Blatt");
        Hit("Klima Sonne");yield return 0;
        Open("");yield return 0;
        Hit("Gießen");yield return 0;
        Must(Tool=="water"&&Panel=="waterplan","Gießkanne aktiv");
        regions+=Ui.AuditPremium();
        Hit("Gießvergleich");yield return 0;Must(Overlay=="water","Alle Beete");
        Hit("Gießvergleich");yield return 0;Must(Overlay=="","Einzelnes Beet");
        Hit("Feuchte am Beet");yield return 0;
        Must(Panel=="nature"&&V.S.Water.Can==water,"Pflanzenrat ohne Verbrauch");
        regions+=Ui.AuditPremium();
        Open("");yield return 0;
        KeyPress(Key.F6);yield return 0;Must(Ui.HasCursor,"Tastaturfokus");
        KeyPress(Key.Escape);yield return 0;
        Hit("Mehr");yield return 0;regions+=Ui.AuditPremium();
        Hit("Mehr");yield return 0;
        Desk.HudSize=80;Desk.CompactNav=Desk.Still=Desk.ColourAssist=Desk.Contrast=true;
        Desk.Size=113;Desk.Text=115;Desk.Dock=-1;
        Hit("Karte");yield return 0;regions+=Ui.AuditPremium();
        Hit("Wasser");yield return 0;
        Must(Overlay=="water","Kartenebene");
        Overlay="";Hit("Schnell supply");yield return 0;regions+=Ui.AuditPremium();
        Hit("Einklappen");yield return 0;regions+=Ui.AuditPremium();
        Open("");Desk=new();yield return 0;
        SwitchPhoto();yield return 0;Must(!Ui.Visible,"Freie Hofansicht");SwitchPhoto();yield return 0;
        var money=V.F.Money;
        string crop=Valley.Atlas.Profiles["tomato"].Ref;
        Ui.OpenPlant(crop);yield return 0;regions+=Ui.AuditPremium();
        Hit("Produkt ansehen");yield return 0;regions+=Ui.AuditPremium();
        Must(Ui.Examining&&Ui.HasPreview&&Frozen,"Modell in eigener Ansicht");
        Hit("Vorschau rechts");yield return 0;
        Hit("Vorschau größer");yield return 0;
        Hit("Vorschau merken");yield return 0;
        Hit("Vorschau vergleichen");yield return 0;
        Hit("Vorschau schließen");yield return 0;
        Must(!Ui.Examining&&!Ui.HasPreview&&Panel=="flora","Rückkehr");
        Open("shop");yield return 0;Hit("Fachmarkt");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Produkt ansehen");yield return 0;regions+=Ui.AuditPremium();
        Must(Ui.HasPreview&&Ui.HasAction("Vergleich lösen"),"Zweiter Artikel");
        Hit("Zuletzt plant/"+crop);yield return 0;
        Must(V.HelpState.Shelf.Bookmarks.Contains("plant/"+crop),"Favorit");
        KeyPress(Key.Escape);yield return 0;
        Must(!Ui.Examining&&V.PendingPurchase==null&&V.F.Money==money&&V.S.Water.Can==water,"Keine Buchung beim Vergleichen");
        Open("catalog");yield return 0;regions+=Ui.AuditPremium();
        Hit("Atlasvorschau");yield return 0;regions+=Ui.AuditPremium();
        Hit("Vorschau schließen");yield return 0;
        var save=ValleyStore.Decode(ValleyStore.Encode(V));
        Must(save.HelpState.Shelf.Bookmarks.Contains("plant/"+crop),"Gespeicherter Favorit");
        // Two storm nights in the core. The picture reads the lean of the
        // shoots and the storm mark from the same record.
        var gale=Valley.Create(263);
        void Wait(Bloom.Result order){
            Must(order.Ok,order.Message);
            for(int i=0;i<1000&&gale.Busy;i++)gale.Advance(.2);
            Must(!gale.Busy,"Auftrag im Sturmhof");
        }
        Wait(gale.Order("hoe",new(0,0)));
        if(gale.F.Seeds["sunflower"]==0)Must(gale.Buy("sunflower").Ok,"Saatgut");
        Wait(gale.Order("sow",new(0,0),"sunflower"));
        gale.F.Options.Weeds=false;
        gale.SetNature(HabitatSettings.Active);
        var row=gale.F.Tiles.Single();
        var hit=default(WindLoad);
        while(gale.F.Day<=4){
            gale.F.Weather=gale.F.Day==4?"rain":"sun";
            row.Soil.Moisture=82;
            if(gale.F.Day==4)row.Age=row.Definition.Days-1;
            hit=gale.WindLoadOn(row);
            Must(gale.Finish().Ok,"Sturmnacht");
        }
        var record=gale.History(row)!;
        Must(hit.Level==WindStrain.Lodging&&(record.Causes&Injury.Storm)!=0&&record.Scar>0,"Sturmnacht im Kern");
        LoadWorld(gale);yield return 0;yield return 0;
        var lodged=World.Lodged(V.By(row.Id)!);
        Must(MathF.Abs(lodged.X-record.LeanX)<.01f&&MathF.Abs(lodged.Z-record.LeanZ)<.01f&&MathF.Abs(lodged.Storm-.59f)<.01f
            &&lodged.X*hit.Air.X+lodged.Z*hit.Air.Z>.4f,$"Sturmneigung im Pflanzenbild {lodged}");
        GD.Print($"OK PFLANZENWIND · Krone der höchsten Beetkultur in {felt.Crown:0.00} m, Tageswert 14 Uhr, fünf Pflanzennetze mit Auslenkung, Schwingdauer und Blattspiel aus der Kerntabelle, Stamm, Ast und Blatt, Sturmneigung {MathF.Sqrt(lodged.X*lodged.X+lodged.Z*lodged.Z):0.00} in Windrichtung");
        LoadWorld(Valley.Create(263));yield return 0;
        Hit("Beete");yield return 0;Use(new(0,0),new(0,0));yield return 0;
        Hit("Beete anlegen");Drain();ObserveHof();Open("");yield return 0;
        regions+=Ui.AuditPremium();
        Hit("Meldung später");yield return 0;
        Must(News.Any(n=>n.Path=="sow"&&!n.Read),"Zurückgestellte Freischaltung");
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;
        Must(!Ui.HasAction("Meldung später")&&News.Any(n=>n.Path=="sow"&&!n.Read),"Verlauf ohne Wiederholung");
        Desk=desk;
        GD.Print($"OK HOFANSICHT · {GetWindow().Size} · Fläche {GetViewport().GetVisibleRect().Size} · {regions} Ziele · Pflanzenrat, Fokus, Karten, Modelle, Vergleich, Merkliste, Abbruch, Meldung, Laden");
    }
}
