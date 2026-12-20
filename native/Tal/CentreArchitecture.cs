using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    internal static float PotRadius(float height)=>height<.45f?.128f:height<.85f?.146f:.176f;  // ↳ Modell und Grasnarbe verwenden dieselbe Größenklasse des Kübels.
    internal static Node3D Tub(Site b,int season){  // ↳ Definiert Tub mit Rückgabetyp Node3D
        var m=new Builder();m.GardenStock(b.Display!,season);  // ↳ Initialisiert m mit ein neues Objekt vom Typ Builder
        var model=new MeshInstance3D{Mesh=m.Finish(),Name="Kübel"};  // ↳ Initialisiert model mit ein neues Objekt vom Typ MeshInstance3D
        bases.Add(model,m.Sole());  // ↳ Ergänzt model in bases
        return model;  // ↳ Liefert model
    }  // ↳ Ende von Tub
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void GardenStock(string key,int season){  // ↳ Definiert die Aktion GardenStock
            bool apple=Valley.Library.Varieties.ContainsKey(key);  // ↳ Initialisiert apple mit Valley.Library.Varieties.ContainsKey(key)
            var p=apple?null:Valley.Pots[key];  // ↳ Initialisiert p mit je nach apple entweder null oder Valley.Pots[key]
            float height=(p?.Height??98)*.01f;  // ↳ Initialisiert height mit (p?.Height??98)*.01f
            float radius=PotRadius(height);  // ↳ Wählt die Öffnung passend zur Wuchshöhe.
            float rim=Math.Min(radius*1.41f,height*.41f);  // ↳ Initialisiert rim mit den kleineren Wert aus (radius*1.41f,height*.41f)
            string form=p?.Form??"Baum";  // ↳ Initialisiert form mit p?.Form oder ersatzweise "Baum"
            Color paint=form switch{"Baum" or "Nadel"=>graphite,"Fächer"=>silver,"Strauch"=>fir,_=>new("b56746")};  // ↳ Initialisiert paint mit den passenden Fall für form
            if(form is "Baum" or "Nadel" or "Fächer" or "Strauch")Crock(Vector3.Zero,radius,rim,paint,18);  // ↳ Ruft Crock auf, falls form is "Baum" or "Nadel" or "Fächer" or…
            else Pottery(radius,rim);  // ↳ Führt den Alternativzweig aus
            float span=height-rim;  // ↳ Initialisiert span mit height-rim
            var root=Y*(rim*.91f);  // ↳ Initialisiert root mit Y*(rim*.91f)
            bool tree=form is "Baum" or "Nadel";  // ↳ Initialisiert tree mit form is "Baum" or "Nadel"
            bool conifer=form=="Nadel",leafy=form=="Fächer";  // ↳ Legt conifer, leafy vom Typ bool an
            Color green=conifer?new("356150"):season switch{2 when tree=>new("ae6c32"),3=>new("72826a"),0=>new("8aad53"),_=>new("52824a")};  // ↳ Initialisiert green mit je nach conifer entweder new("356150") oder season switch{2…
            if(tree)Turn(root,Y*(height-.06f),.021f,.007f,oak,Coat.Timber,6);  // ↳ Ruft Turn auf, falls tree
            int count=tree?14:form=="Strauch"?10:8;  // ↳ Initialisiert count mit je nach tree entweder 14 oder form=="Strauch"?1…
            var flower=new Color(p?.Blossom??"fff3ed");  // ↳ Initialisiert flower mit ein neues Objekt vom Typ Color
            for(int i=0;i<count;i++){  // ↳ Wiederholt den Schritt, solange i<count
                float angle=i*2.39996f+height*7;  // ↳ Initialisiert angle mit i*2.39996f+height*7
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));  // ↳ Initialisiert dir mit ein neues Objekt vom Typ Vector3
                float a=i/(float)count;  // ↳ Initialisiert a mit i/(float)count
                var start=tree?root+Y*span*(.34f+.58f*a):root;  // ↳ Initialisiert start mit je nach tree entweder root+Y*span*(.34f… oder root
                float spread=Math.Min(.205f,span*.58f);  // ↳ Initialisiert spread mit den kleineren Wert aus (.205f,span*.58f)
                var tip=tree?start+dir*(spread*(conifer?.96f-a*.77f:.55f+.4f*Mathf.Sin(a*3.14f)))+Y*.05f:  // ↳ Initialisiert tip mit je nach tree entweder start+dir*… oder root+Y*(span*Rand…
                    root+Y*(span*Rand(.52f,1))+dir*spread*Rand(.42f,1);  // ↳ Verknüpft die Teilausdrücke mit +
                Beam(start,tip,.01f,.009f,tree?oak:green,tree?Coat.Timber:Coat.Linen);  // ↳ Ruft Beam auf
                if(tree&&!conifer&&season==3)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tree&&!conifer&&season==3
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    var bud=start.Lerp(tip,.3f+.21f*j);  // ↳ Initialisiert bud mit start.Lerp(tip,.3f+.21f*j)
                    var spreader=(dir*.4f+dir.Cross(Y)*(j%2==0?1:-1)).Normalized();  // ↳ Initialisiert spreader mit (dir*.4f+dir.Cross(Y)*(j%2==0?1:-1))…
                    var end=bud+spreader*(leafy?.118f:.057f)+Y*(conifer?-.044f:.04f);  // ↳ Initialisiert end mit bud+spreader*(leafy?.118f:.057f)+Y*…
                    Lamina(bud,end,Y+dir*.41f,conifer?.019f:leafy?.048f:.031f,Vary(green,.19f),false);  // ↳ Ruft Lamina auf
                }  // ↳ Ende von Zählschleife
                if(season!=3&&p!=null&&p.Blossom!="89a754"&&i%2==0){  // ↳ Führt den Zweig aus, wenn season!=3&&p!=null&&p.Blossom!…
                    Coneflower(tip,(Y+dir*.82f).Normalized(),.048f,flower,6,angle);  // ↳ Ruft Coneflower auf
                }  // ↳ Ende von Bedingung season!=3&&p!=null&&p.Blossom!…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von GardenStock
    }  // ↳ Ende von Builder
    // One static shell, an independent cutaway and a single batched aisle structure.
    internal static ArrayMesh CentreMesh(string part,MarketHall hall){  // ↳ Definiert CentreMesh mit Rückgabetyp ArrayMesh
        var id=(part=="base"?$"base/{hall.Shift}":part,hall.LimitZ);  // ↳ Nur der Boden enthält den vom Standort abhängigen Anschluss an die Dorfstraße.
        if(installations.TryGetValue(id,out var shared))return shared;  // ↳ Liefert shared, falls installations.TryGetValue(id,out var…
        var b=new Builder();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        switch(part){  // ↳ Wählt den Fall für part
            case "base":b.FloorAndParking(hall);break;  // ↳ Behandelt den Wert "base"
            case "roof":b.SalesRoof();b.NurseryRoof(hall);break;  // ↳ Behandelt den Wert "roof"
            case "lamps":b.Diffusers();break;  // ↳ Behandelt den Wert "lamps"
            case "door":b.Slider();break;  // ↳ Behandelt den Wert "door"
            case "bay":b.Racks(hall);break;  // ↳ Behandelt den Wert "bay"
            case "gate":b.LoadingGate();break;  // ↳ Behandelt den Wert "gate"
            default:throw new ArgumentException(part);  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für part
        return installations[id]=b.Finish();  // ↳ Liefert installations[id]=b.Finish()
    }  // ↳ Ende von CentreMesh
    internal static ArrayMesh Trolley(CartSize size){  // ↳ Definiert Trolley mit Rückgabetyp ArrayMesh
        if(carts.TryGetValue(size,out var mesh))return mesh;  // ↳ Liefert mesh, falls carts.TryGetValue(size,out var mesh)
        var b=new Builder();b.TrolleyFrame(size);return carts[size]=b.Finish();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
    }  // ↳ Ende von Trolley
    internal static ArrayMesh DisplayProduct(DisplayBay bay){  // ↳ Definiert DisplayProduct mit Rückgabetyp ArrayMesh
        if(assortment.TryGetValue(bay.Product,out var mesh))return mesh;  // ↳ Liefert mesh, falls assortment.TryGetValue(bay.Product,out…
        if(bay.Product=="werk.spaten")return assortment[bay.Product]=Haven.Model(Haven.Prop.Spade).Parts.Single().Mesh;  // ↳ Liefert assortment[bay.Product]=Haven.Model(Haven…, falls bay.Product=="werk.spaten"
        var b=new Builder();b.StockModel(bay);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        var product=Valley.RangeGoods[bay.Product];  // ↳ Initialisiert product mit Valley.RangeGoods[bay.Product]
        var model=b.Finish();  // ↳ Initialisiert model mit b.Finish()
        if(product.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen)  // ↳ Ruft PrintPacket auf, falls product.Kind is SupplyKind.Saatgut or…
            PrintPacket(model,Valley.SeedOf(product.Key));  // ↳ Ruft PrintPacket auf
        return assortment[bay.Product]=model;  // ↳ Liefert assortment[bay.Product]=model
    }  // ↳ Ende von DisplayProduct
    internal static Node3D SiteWork(Site site,ConstructionQuote plan){  // ↳ Definiert SiteWork mit Rückgabetyp Node3D
        var b=new Builder();b.Project(site,plan);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        var node=new MeshInstance3D{Mesh=b.Finish(),Name="Bauplatz"};  // ↳ Initialisiert node mit ein neues Objekt vom Typ MeshInstance3D
        Sign(node,$"{plan.Name}   {plan.Step}/{plan.Total}",new(0,.728f,(float)site.Depth*.5f+.031f),.131f,Colors.White);  // ↳ Ruft Sign auf
        return node;  // ↳ Liefert node
    }  // ↳ Ende von SiteWork
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        static readonly Color fir=new("14534b"),saffron=new("e8a236"),paper=new("f5f0d7"),silver=new("bdd0cb");  // ↳ Legt fir, saffron, paper, silver vom Typ Color an
        public void FloorAndParking(MarketHall hall){  // ↳ Definiert die Aktion FloorAndParking
            Box(52.5f,-.062f,(hall.LimitZ-12)*.5f,17.92f,.149f,-hall.LimitZ-11.8f,new("acada1"),Coat.HallFloor);  // ↳ Ruft Box auf
            for(int i=0;i<=hall.OutsideRows;i++){  // ↳ Wiederholt den Schritt, solange i<=hall.OutsideRows
                float z=-12.5f-i*3;  // ↳ Initialisiert z mit -12.5f-i*3
                for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                    Box(52.5f+j*8.9f,.61f,z,.107f,1.21f,.1f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(52.5f+j*8.9f,.94f,z-1.42f,.04f,.071f,2.95f,silver,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            Box(52.5f,.346f,hall.LimitZ+.04f,17.88f,.692f,.13f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(50,-.08f,0,28,.164f,28,new("666f72"),Coat.Asphalt);  // ↳ Ruft Box auf
            Box(52.5f,-.044f,0,18.89f,.11f,24.5f,new("b4aea1"),Coat.HallFloor);  // ↳ Ruft Box auf
            float village=2-hall.Shift;  // ↳ Die Dorfstraße trifft die äußere Kante weiterhin auf den beiden ursprünglichen Metern.
            Color paving=new("a79f8b");  // ↳ Helles Pflaster hebt den begehbaren Zugang vom Asphalt ab.
            if(hall.Shift==0)Box(39.5f,.007f,2,7,.01f,2,paving,Coat.Flagstone);  // ↳ Auf der bisherigen Achse führt der Weg gerade zur Schiebetür.
            else{  // ↳ Die Zufahrt überbrückt den seitlichen Abstand der neuen Marktlage.
                Box(37.5f,.007f,village,3,.01f,2,paving,Coat.Flagstone);  // ↳ Beginnt an der offenen Dorfgrenze und reicht bis zur ersten Kurve.
                Box(38,.007f,(village+2)*.5f,2,.01f,Math.Abs(hall.Shift)-2,paving,Coat.Flagstone);  // ↳ Führt ausschließlich über die begehbaren Spuren 37 und 38.
                Box(40,.007f,2,6,.01f,2,paving,Coat.Flagstone);  // ↳ Schließt an den markierten Übergang vor der Tür an.
            }  // ↳ Ende des Anschlusses
            for(int i=0;i<5;i++){  // ↳ Passt die Parkplatzmarkierungen an die tatsächliche Zuwegung an.
                float z=-11.6f+i*2.52f;  // ↳ Bewahrt die ursprünglichen Parkabstände.
                bool crossing=village<2&&z>=village-1;  // ↳ Vermeidet quer über den neuen Zugang laufende Parklinien.
                Box(crossing?40.24f:39,.012f,z,crossing?2.28f:4.76f,.012f,.081f,paper,Coat.Iron);  // ↳ Die kürzere Linie endet vor dem Gehweg.
                if(i!=4&&Math.Abs(z+1.24f-village)>1.9f)Box(36.43f,.091f,z+1.24f,.2f,.17f,1.64f,concrete,Coat.Mineral);  // ↳ Setzt Radstopper ausschließlich auf den gesperrten Rand und außerhalb der Einfahrt.
            }  // ↳ Ende der Stellplätze
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                Box(40+i*.33f,.012f,2,.17f,.011f,2.1f,paper,Coat.Mineral);  // ↳ Ruft Box auf
                Box(41.8f,.014f,6.83f+i*.65f,.7f,.016f,.105f,saffron,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(39,.011f,.34f,6,.012f,.065f,silver,Coat.Iron);  // ↳ Ruft Box auf
            Box(39,.011f,3.55f,6,.012f,.065f,silver,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<16;i++)Box(44+i,.017f,-1,.012f,.01f,21,concrete,Coat.Mineral);  // ↳ Wiederholt den Schritt, solange i<16
            for(int i=0;i<18;i++)Box(52,.017f,-11+i,16,.01f,.012f,concrete,Coat.Mineral);  // ↳ Wiederholt den Schritt, solange i<18
            // Slatted sill, glass shopfront, stockroom recess and dispatch ledge.
            Box(47.74f,.19f,-11.5f,8.48f,.38f,.19f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(57.76f,.19f,-11.5f,7.48f,.38f,.19f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(61.5f,.19f,0,.19f,.38f,23,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(52.5f,.19f,11.5f,18,.38f,.19f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
            Box(43.51f,.18f,-5.24f,.2f,.36f,12.41f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(43.51f,.18f,5.51f,.2f,.36f,5,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(43.51f,.18f,11.1f,.2f,.36f,1.1f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(52.41f,.59f,7.44f,17.8f,1.18f,.15f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(43.52f,.425f,9.43f,.93f,.85f,2.8f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(43.52f,.86f,9.43f,.97f,.073f,2.86f,oak);  // ↳ Ruft Box auf
            foreach(float z in new[]{.935f,3.065f}){  // ↳ Verarbeitet jedes z aus new[]{.935f,3.065f}
                Box(43.48f,1.35f,z,.18f,2.7f,.112f,fir,Coat.Iron);  // ↳ Ruft Box auf
                Box(43.37f,1.2f,z,.04f,.269f,.135f,saffron,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Schleife über new[]{.935f,3.065f}
            Box(43.48f,2.704f,2,.24f,.19f,2.28f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            // Scanner, belt, payment terminal and pickup point.
            Box(45.52f,.43f,5,.82f,.86f,1.92f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(45.52f,.88f,5,.9f,.082f,2,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            Box(45.52f,.93f,5.34f,.78f,.028f,1.25f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(45.52f,.94f,4.387f,.45f,.044f,.37f,new("399889"),Coat.Glass);  // ↳ Ruft Box auf
            Box(45.28f,1.07f,4.6f,.054f,.32f,.058f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(45.28f,1.28f,4.6f,.1f,.29f,.42f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(45.341f,1.29f,4.6f,.03f,.23f,.362f,new("142e34"),Coat.Iron);  // ↳ Dunkler Bildschirm für die wechselnde Kassenanzeige
            Box(45.846f,.946f,4.41f,.186f,.05f,.24f,graphite,Coat.Iron);  // ↳ Kartenleser auf der freien Kante neben dem Scanner
            Box(45.804f,.975f,4.41f,.078f,.008f,.196f,new("83c9bb"),Coat.Glass);  // ↳ Kleines Lesefeld auf der eingelassenen Konsole
            for(int i=0;i<3;i++)Box(45.895f,.975f,4.348f+i*.062f,.05f,.008f,.044f,i==2?fir:paper,Coat.Iron);  // ↳ Tasten zur Kundenseite
            Box(45.22f,.997f,4.183f,.236f,.152f,.257f,graphite,Coat.Iron);  // ↳ Drucker neben dem Bildschirmfuß
            Box(45.216f,1.075f,4.183f,.036f,.009f,.183f,new("142e34"),Coat.Iron);  // ↳ Ausgabeschlitz auf der Oberseite
            Box(45.216f,1.124f,4.183f,.004f,.095f,.125f,paper,Coat.Linen);  // ↳ Freies Papier der Bonrolle bleibt innerhalb des Tresens
            for(int i=0;i<5;i++)Box(46.43f,.03f,4.5f+i*.47f,.49f,.011f,.09f,saffron,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<5
            // Covered pickup lane and the warehouse's stock racks.
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                float x=47+i*3.93f;  // ↳ Initialisiert x mit 47+i*3.93f
                Box(x,.08f,9.47f,3.55f,.15f,1.78f,oak);  // ↳ Ruft Box auf
                for(int n=-1;n<=1;n+=2)Box(x+n*1.72f,.81f,9.46f,.075f,1.62f,1.8f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange n<=1
                Box(x,1.27f,9.45f,3.54f,.086f,1.78f,saffron,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von FloorAndParking
        public void Diffusers(){  // ↳ Definiert die Aktion Diffusers
            foreach(float x in new[]{46f,51f,56f,60f})  // ↳ Verarbeitet jedes x aus new[]{46f,51f,56f,60f}
                foreach(float z in new[]{-6f,-1.1f,3.8f})  // ↳ Verarbeitet jedes z aus new[]{-6f,-1.1f,3.8f}
                    Box(x,4.088f,z,.226f,.028f,2.38f,paper,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Diffusers
        public void SalesRoof(){  // ↳ Definiert die Aktion SalesRoof
            // Exposed steel rafters and suspended strip lights over the sales floor.
            foreach(float z in new[]{-6f,-1.1f,3.8f}){  // ↳ Verarbeitet jedes z aus new[]{-6f,-1.1f,3.8f}
                Box(52.5f,4.34f,z,18,.112f,.118f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                Box(52.5f,4.278f,z,18,.02f,.21f,silver,Coat.Iron);  // ↳ Ruft Box auf
                foreach(float x in new[]{46f,51f,56f,60f}){  // ↳ Verarbeitet jedes x aus new[]{46f,51f,56f,60f}
                    Box(x,4.197f,z,.076f,.177f,.112f,silver,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,4.136f,z,.275f,.078f,2.42f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Schleife über new[]{46f,51f,56f,60f}
            }  // ↳ Ende von Schleife über new[]{-6f,-1.1f,3.8f}
            Box(52.5f,4.54f,1,18.85f,.28f,21.95f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(52.5f,4.46f,-9.6f,18.94f,.113f,4.25f,new("b8dfdc"),Coat.Glass);  // ↳ Ruft Box auf
            for(int i=0;i<10;i++){  // ↳ Wiederholt den Schritt, solange i<10
                float x=43.5f+i*2;  // ↳ Initialisiert x mit 43.5f+i*2
                Box(x,4.55f,-9.6f,.083f,.144f,4.31f,silver,Coat.Iron);  // ↳ Ruft Box auf
                if(x<52||x>54)Box(x,2.33f,-11.5f,.093f,4.41f,.14f,graphite,Coat.Iron);  // ↳ Ruft Box auf, falls x<52||x>54
                Box(x,2.33f,11.5f,.093f,4.41f,.14f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(47.74f,2.37f,-11.5f,8.48f,4.06f,.112f,new("b0d7d1"),Coat.Glass);  // ↳ Ruft Box auf
            Box(57.76f,2.37f,-11.5f,7.48f,4.06f,.112f,new("b0d7d1"),Coat.Glass);  // ↳ Ruft Box auf
            Box(53,3.54f,-11.5f,2,1.72f,.113f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(52.5f,2.37f,11.5f,18,4.06f,.112f,new("c0cabf"),Coat.Iron);  // ↳ Ruft Box auf
            Box(61.5f,2.37f,0,.14f,4.06f,23,new("d7d4be"),Coat.Lime);  // ↳ Ruft Box auf
            Box(52.5f,2.86f,7.44f,17.8f,3.4f,.153f,fir,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=-11;i<12;i++){  // ↳ Wiederholt den Schritt, solange i<12
                if(i is 1 or 2 or 8 or 9 or 10)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i is 1 or 2 or 8 or 9 or 10
                Box(43.5f,2.23f,i+.5f,.068f,3.78f,.982f,new("9dc6cb"),Coat.Glass);  // ↳ Ruft Box auf
                Box(43.5f,2.23f,i,.11f,3.8f,.066f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(43.45f,4.11f,0,.36f,1.36f,23.5f,fir,Coat.Iron);  // ↳ Ruft Box auf
            Box(43.24f,3.51f,0,.096f,.086f,23.5f,saffron,Coat.Iron);  // ↳ Ruft Box auf
            Box(42.85f,3.28f,2,2,.153f,4.74f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(42.72f,3.3f,9.32f,2.43f,.18f,4.32f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<42;i++)Box(43.34f,2.23f,-11.32f+i*.167f,.138f,3.8f,.062f,Vary(oak));  // ↳ Wiederholt den Schritt, solange i<42
            for(int i=0;i<6;i++)for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange i<6
                float x=46+i*2.53f,z=1+j*2.11f;  // ↳ Legt x, z vom Typ float an
                Box(x,4.74f,z,2.44f,.083f,1.989f,new("254459"),Coat.Iron);  // ↳ Ruft Box auf
                for(int k=-1;k<=1;k++)Box(x+k*.59f,4.79f,z,.02f,.017f,1.987f,aluminium,Coat.Iron);  // ↳ Wiederholt den Schritt, solange k<=1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von SalesRoof
        public void Slider(){  // ↳ Definiert die Aktion Slider
            Box(0,1.3f,0,.045f,2.6f,.984f,new("c2dfe5"),Coat.Glass);  // ↳ Ruft Box auf
            for(int i=-1;i<=1;i+=2)Box(0,1.3f,i*.484f,.065f,2.6f,.037f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=1
            Box(0,1.09f,0,.056f,.083f,.97f,paper,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Slider
        public void LoadingGate(){  // ↳ Definiert die Aktion LoadingGate
            Box(0,1.18f,0,.07f,2.36f,2.93f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<17;i++)Box(-.05f,.077f+i*.134f,0,.048f,.118f,2.914f,silver,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<17
        }  // ↳ Ende von LoadingGate
        public void Racks(MarketHall hall){  // ↳ Definiert die Aktion Racks
            foreach(var d in hall.Bays){  // ↳ Verarbeitet jedes d aus hall.Bays
                var p=hall.Local(d.Shelf);  // ↳ Initialisiert p mit hall.Local(d.Shelf)
                float x=p.X+.5f,z=p.Z+.5f;  // ↳ Legt x, z vom Typ float an
                if(Valley.Potted(d.Product)||Valley.Library.Varieties.ContainsKey(d.Product)){  // ↳ Führt den Zweig aus, wenn Valley.Potted(d.Product)||Valley.Library…
                    // Open slats drain onto the gravel. Two feet support each bench.
                    for(int k=-2;k<=2;k++)Box(x,.164f,z+k*.153f,.983f,.042f,.139f,Vary(oak));  // ↳ Wiederholt den Schritt, solange k<=2
                    foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                        Box(x+side*.374f,.082f,z,.091f,.139f,.76f,iron,Coat.Iron);  // ↳ Ruft Box auf
                        Box(x+side*.374f,.029f,z,.154f,.023f,.8f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Schleife über new[]{-1,1}
                    Box(x,.133f,z+.398f,.99f,.072f,.016f,fir,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,1.45f,z-.35f,.036f,.9f,.039f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,.667f,z-.35f,.036f,.98f,.039f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,1.546f,z-.35f,.979f,.243f,.048f,fir,Coat.Iron);continue;  // ↳ Ruft Box auf
                }  // ↳ Ende von Bedingung Valley.Potted(d.Product)||Valley…
                Box(x,.68f,z-.38f,.991f,1.36f,.044f,fir,Coat.Iron);  // ↳ Ruft Box auf
                for(int k=-2;k<=2;k++)Box(x+k*.171f,.68f,z-.352f,.018f,1.36f,.016f,iron,Coat.Iron);  // ↳ Wiederholt den Schritt, solange k<=2
                for(int j=-1;j<=1;j+=2)Box(x+j*.475f,.72f,z,.047f,1.44f,.784f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange j<=1
                for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
                    if(d.Product=="werk.spaten"&&i>0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls d.Product=="werk.spaten"&&i>0
                    Box(x,.155f+.445f*i,z,.956f,.055f,.77f,oak);  // ↳ Ruft Box auf
                    Box(x,.163f+.445f*i,z+.392f,.99f,.087f,.038f,i==0?saffron:silver,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x,.163f+.445f*i,z+.414f,.235f,.071f,.009f,paper,Coat.Linen);  // ↳ Ruft Box auf
                    Box(x-.086f,.163f+.445f*i,z+.42f,.036f,.051f,.004f,fir,Coat.Linen);  // ↳ Ruft Box auf
                    Box(x+.022f,.173f+.445f*i,z+.42f,.125f,.011f,.004f,graphite,Coat.Linen);  // ↳ Ruft Box auf
                    Box(x+.003f,.153f+.445f*i,z+.42f,.087f,.006f,.004f,graphite,Coat.Linen);  // ↳ Ruft Box auf
                    // Thin shelf lip keeps the standing packs on the deck.
                    Box(x,.217f+.445f*i,z+.345f,.916f,.009f,.019f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                if(d.Product=="werk.spaten"){  // ↳ Führt den Zweig aus, wenn d.Product=="werk.spaten"
                    // Floor socket and two clips grip the shaft below the D-handle.
                    Box(x,.194f,z-.243f,.311f,.023f,.115f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    foreach(int side in new[]{-1,1})  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                        Box(x+side*.031f,1.033f,z-.281f,.016f,.038f,.192f,brass,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Bedingung d.Product=="werk.spaten"
                // Clip-on channel at eye level, vertical steel uprights and
                // anti-lift pins. Readable from the same aisle as the stock.
                Box(x,1.527f,z+.365f,.986f,.226f,.053f,fir,Coat.Iron);  // ↳ Ruft Box auf
                Box(x,1.652f,z+.369f,.995f,.021f,.078f,oak,Coat.Joinery);  // ↳ Ruft Box auf
                Box(x,1.419f,z+.399f,.974f,.023f,.019f,saffron,Coat.Iron);  // ↳ Ruft Box auf
                for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                    Box(x+j*.456f,.07f,z+.317f,.074f,.112f,.118f,iron,Coat.Iron);  // ↳ Ruft Box auf
                    Box(x+j*.458f,1.504f,z+.352f,.029f,.264f,.047f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                    for(int i=0;i<3;i++)  // ↳ Wiederholt den Schritt, solange i<3
                        Turn(new(x+j*.456f,.163f+i*.445f,z+.407f),new(x+j*.456f,.163f+i*.445f,z+.421f),.016f,.014f,brass,Coat.Iron,6);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über hall.Bays
        }  // ↳ Ende von Racks
        public void TrolleyFrame(CartSize size){  // ↳ Definiert die Aktion TrolleyFrame
            bool hand=size==CartSize.Handkorb;  // ↳ Initialisiert hand mit size==CartSize.Handkorb
            float y=hand?0:.18f,w=hand?.388f:.549f,d=hand?.28f:size==CartSize.Einkaufswagen?.64f:.825f;  // ↳ Legt y, w, d vom Typ float an
            Box(0,y+.024f,0,w,.049f,d,hand?fir:graphite,Coat.Iron);  // ↳ Ruft Box auf
            for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                if(!hand)for(int k=-1;k<=1;k+=2){  // ↳ Führt den Zweig aus, wenn !hand
                    Box(j*w*.409f,.163f,k*d*.36f,.038f,.079f,.049f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                    Box(j*w*.389f,.133f,k*d*.36f,.018f,.106f,.035f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                if(size!=CartSize.Plattformwagen){  // ↳ Führt den Zweig aus, wenn size!=CartSize.Plattformwagen
                    float h=hand?.219f:.363f;  // ↳ Initialisiert h mit je nach hand entweder .219f oder .363f
                    for(int k=-1;k<=1;k+=2)  // ↳ Wiederholt den Schritt, solange k<=1
                        Beam(new(j*w*.448f,y+.04f,k*d*.442f),new(j*w*.511f,y+h,k*d*.513f),.022f,.022f,silver,Coat.Iron);  // ↳ Ruft Beam auf
                    for(int k=1;k<=5;k++){  // ↳ Wiederholt den Schritt, solange k<=5
                        float p=k*.2f,a=.44f+p*.071f;  // ↳ Legt p, a vom Typ float an
                        float band=k==5?.032f:hand?.029f:.009f;  // ↳ Initialisiert band mit je nach k==5 entweder .032f oder hand?.029f:.009f
                        var tint=hand||k==5?fir:aluminium;  // ↳ Initialisiert tint mit je nach hand||k==5 entweder fir oder aluminium
                        Box(j*w*a,y+.034f+p*(h-.034f),0,.011f,band,d*a*2,tint,Coat.Iron);  // ↳ Ruft Box auf
                        Box(0,y+.034f+p*(h-.034f),j*d*a,w*a*2,band,.011f,tint,Coat.Iron);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                    for(int k=-3;k<=3;k++){  // ↳ Wiederholt den Schritt, solange k<=3
                        Beam(new(j*w*.44f,y+.043f,k*d*.119f),new(j*w*.51f,y+h,k*d*.121f),.008f,.009f,silver,Coat.Iron);  // ↳ Ruft Beam auf
                        Beam(new(k*w*.12f,y+.043f,j*d*.44f),new(k*w*.121f,y+h,j*d*.51f),.009f,.008f,silver,Coat.Iron);  // ↳ Ruft Beam auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Bedingung size!=CartSize.Plattformwagen
                float reach=hand?0:-d*.46f;  // ↳ Initialisiert reach mit je nach hand entweder 0 oder -d*.46f
                Beam(new(j*w*.43f,y+.035f,reach),new(j*w*.43f,hand?.444f:.862f,reach-.085f),.03f,.031f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
            }  // ↳ Ende von Zählschleife
            Box(0,hand?.442f:.867f,(hand?0:-d*.46f)-.085f,w,.043f,.043f,saffron,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von TrolleyFrame
        public void StockModel(DisplayBay bay){  // ↳ Definiert die Aktion StockModel
            var p=Valley.RangeGoods[bay.Product];  // ↳ Initialisiert p mit Valley.RangeGoods[bay.Product]
            if(p.Kind==SupplyKind.Obstbäume||Valley.Potted(p.Key)){GardenStock(p.Key,1);return;}  // ↳ Führt den Zweig aus, wenn p.Kind==SupplyKind.Obstbäume||Valley…
            if(p.Kind==SupplyKind.Werkzeuge){  // ↳ Führt den Zweig aus, wenn p.Kind==SupplyKind.Werkzeuge
                Box(0,.162f,0,.209f,.32f,.048f,graphite,Coat.Iron);  // ↳ Ruft Box auf
                if(p.Key=="werk.schnur"){  // ↳ Führt den Zweig aus, wenn p.Key=="werk.schnur"
                    Turn(new(0,.135f,.04f),new(0,.135f,.179f),.084f,.087f,oak,Coat.Linen);  // ↳ Ruft Turn auf
                }else if(p.Key=="werk.ernte"){  // ↳ Ende von Bedingung p.Key=="werk.schnur"
                    for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                        Beam(new(.067f*j,.03f,.061f),new(-.052f*j,.299f,.061f),.027f,.026f,aluminium,Coat.Iron);  // ↳ Ruft Beam auf
                        Box(.053f*j,.052f,.082f,.048f,.072f,.033f,saffron,Coat.Iron);  // ↳ Ruft Box auf
                    }  // ↳ Ende von Zählschleife
                }else{  // ↳ Ende von Bedingung p.Key=="werk.ernte"
                    Box(0,.134f,.053f,.031f,.251f,.035f,oak);  // ↳ Ruft Box auf
                    Box(0,.245f,.059f,p.Key=="werk.ratsche"?.057f:.155f,.091f,.035f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
                    Box(0,.051f,.053f,.061f,.081f,.041f,saffron,Coat.Iron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Alternativzweig
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung p.Kind==SupplyKind.Werkzeuge
            if(p.Kind==SupplyKind.Küche){Jar(p.Key);return;}  // ↳ Führt den Zweig aus, wenn p.Kind==SupplyKind.Küche
            if(p.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen){Packet(p);return;}  // ↳ Führt den Zweig aus, wenn p.Kind is SupplyKind.Saatgut or…
            if(Technical(p.Key))return;  // ↳ Beendet den Aufruf, falls Technical(p.Key)
            if(p.Key=="stoff.holz"){  // ↳ Führt den Zweig aus, wenn p.Key=="stoff.holz"
                for(int i=0;i<4;i++)Box(0,i*.049f+.031f,0,.202f,.046f,.286f,Vary(oak));  // ↳ Wiederholt den Schritt, solange i<4
                Box(0,.11f,0,.216f,.212f,.032f,fir,Coat.Linen);return;  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung p.Key=="stoff.holz"
            if(p.Key=="stoff.stein"){  // ↳ Führt den Zweig aus, wenn p.Key=="stoff.stein"
                for(int i=0;i<2;i++)Box(0,.053f+i*.105f,0,.203f,.1f,.278f,Vary(concrete),Coat.Mineral);return;  // ↳ Wiederholt den Schritt, solange i<2
            }  // ↳ Ende von Bedingung p.Key=="stoff.stein"
            if(p.Key=="netz.ventil"){  // ↳ Führt den Zweig aus, wenn p.Key=="netz.ventil"
                Turn(new(0,.092f,-.128f),new(0,.092f,.128f),.065f,.065f,brass);  // ↳ Ruft Turn auf
                Turn(new(0,.101f,0),new(0,.205f,0),.032f,.032f,graphite);  // ↳ Ruft Turn auf
                Box(0,.22f,0,.169f,.039f,.06f,new("c0503d"),Coat.Iron);return;  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung p.Key=="netz.ventil"
            if(p.Kind is SupplyKind.Garten or SupplyKind.Tierbedarf){Sack(p);return;}  // ↳ Führt den Zweig aus, wenn p.Kind is SupplyKind.Garten or…
            Box(0,.114f,0,.198f,.217f,.275f,p.Key=="stoff.stahl"?graphite:oak,Coat.Iron);  // ↳ Ruft Box auf
            Box(0,.114f,0,.042f,.227f,.284f,saffron,Coat.Linen);  // ↳ Ruft Box auf
            Box(0,.161f,.145f,.158f,.067f,.01f,paper,Coat.Linen);  // ↳ Ruft Box auf
        }  // ↳ Ende von StockModel
        public void Project(Site b,ConstructionQuote q){  // ↳ Definiert die Aktion Project
            float w=b.Width*.5f,d=b.Depth*.5f;  // ↳ Legt w, d vom Typ float an
            for(int j=-1;j<=1;j+=2){  // ↳ Wiederholt den Schritt, solange j<=1
                for(int k=-1;k<=1;k+=2){  // ↳ Wiederholt den Schritt, solange k<=1
                    Box(j*(w-.12f),.381f,k*(d-.12f),.07f,.77f,.07f,oak);  // ↳ Ruft Box auf
                    Box(j*(w-.12f),.72f,k*(d-.12f),.089f,.089f,.089f,saffron);  // ↳ Ruft Box auf
                }  // ↳ Ende von Zählschleife
                Box(j*(w-.12f),.113f,0,.022f,.023f,d*2-.25f,saffron);  // ↳ Ruft Box auf
                Box(0,.113f,j*(d-.12f),w*2-.25f,.023f,.022f,saffron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(0,.723f,d-.014f,1.65f,.276f,.059f,fir,Coat.Iron);  // ↳ Ruft Box auf
            for(int n=0;n<Math.Min(q.Step,b.Modules);n++){  // ↳ Wiederholt den Schritt, solange n<Math.Min(q.Step,b.Modules)
                var module=b.Spec.Width;  // ↳ Initialisiert module mit b.Spec.Width
                float x=(n%b.Bays-(b.Bays-1)*.5f)*module,z=(n/b.Bays-(b.Rows-1)*.5f)*b.Spec.Depth;  // ↳ Legt x, z vom Typ float an
                Box(x,.065f,z,module-.13f,.128f,b.Spec.Depth-.13f,concrete,Coat.Mineral);  // ↳ Ruft Box auf
                if(q.Step<=b.Modules+n)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls q.Step<=b.Modules+n
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)  // ↳ Wiederholt den Schritt, solange i<=1
                    Box(x+i*(module*.5f-.16f),1.25f,z+j*(b.Spec.Depth*.5f-.16f),.117f,2.5f,.117f,oak);  // ↳ Ruft Box auf
                for(int i=-1;i<=1;i+=2)Box(x,2.45f,z+i*(b.Spec.Depth*.5f-.16f),module-.2f,.148f,.145f,oak);  // ↳ Wiederholt den Schritt, solange i<=1
                if(q.Step>2*b.Modules+n)Box(x,2.58f,z,module-.06f,.117f,b.Spec.Depth-.06f,graphite,Coat.Iron);  // ↳ Ruft Box auf, falls q.Step>2*b.Modules+n
            }  // ↳ Ende von Zählschleife
            Deliveries(q,w,d);  // ↳ Ruft Deliveries auf
        }  // ↳ Ende von Project
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
