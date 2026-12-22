using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    static void Oilskin(Dictionary<string,ArrayMesh> kit,Material material,float width,int variant)  // ↳ Definiert die Aktion Oilskin
    {  // ↳ Beginn von Oilskin
        float w=width*1000;  // ↳ Initialisiert w mit width*1000
        string tint=(variant%4) switch{0=>"d6a039",1=>"37736a",2=>"446675",_=>"b76439"};  // ↳ Initialisiert tint mit den passenden Fall für (variant%4)
        string lining="2b474c",tape="c2d0bc";  // ↳ Legt lining, tape vom Typ string an
        var shell=new Skin();  // ↳ Initialisiert shell mit ein neues Objekt vom Typ Skin
        shell.Form(tint,new(45,174,136,-8),new(72,175,135,-8),new(99,161,126),  // ↳ Ruft shell.Form auf
            new(151,166,121),new(193,162,127),new(233,158,119),new(297,w-4,136,2),  // ↳ Übergibt new(151,166,121)
            new(381,w,138,4),new(437,w+8,119),new(466,w-13,98),new(486,120,87),new(509,87,85));  // ↳ Übergibt new(381,w,138,4)
        shell.Hollow(lining,new(48,176,138,-8),new(63,176,138,-8));  // ↳ Ruft shell.Hollow auf
        shell.Form(tint,new(454,113,122,-42),new(489,123,121,-29),new(514,106,109,-19),new(529,68,87,-14));  // ↳ Ruft shell.Form auf
        shell.Hollow(lining,new(498,88,93),new(522,83,88),new(531,75,79));  // ↳ Ruft shell.Hollow auf
        shell.Curve(lining,6,new(0,52,131),new(0,172,127),new(0,283,139),new(0,371,147),new(0,465,104),new(0,521,91));  // ↳ Ruft shell.Curve auf
        shell.Rod(Steel,new(-1,441,111),new(-1,474,104),4);  // ↳ Ruft shell.Rod auf
        foreach(int sign in new[]{-1,1}){  // ↳ Verarbeitet jedes sign aus new[]{-1,1}
            shell.Curve(lining,7,new(sign*48,199,124),new(sign*101,214,101),new(sign*146,219,63));  // ↳ Ruft shell.Curve auf
            shell.Curve(tape,5,new(sign*25,342,143),new(sign*97,342,122),new(sign*(w-17),342,68));  // ↳ Ruft shell.Curve auf
            shell.Curve(lining,4,new(39*sign,519,83),new(51*sign,474,97),new(61*sign,413,129));  // ↳ Ruft shell.Curve auf
            shell.Dot(Steel,61*sign,411,129,4,9,4);  // ↳ Ruft shell.Dot auf
        }  // ↳ Ende von Schleife über new[]{-1,1}
        kit.Add("Ölzeug",shell.Bake(material));  // ↳ Ergänzt "Ölzeug" in kit
        var shoulder=new Skin();  // ↳ Initialisiert shoulder mit ein neues Objekt vom Typ Skin
        shoulder.Form(tint,new(47,21,28),new(37,53,62),new(7,72,83),new(-43,76,82),new(-107,69,73),  // ↳ Ruft shoulder.Form auf
            new(-156,63,65),new(-171,67,66),new(-182,62,66),new(-266,59,58),new(-302,58,59),new(-328,48,51));  // ↳ Übergibt new(-156,63,65)
        shoulder.Hollow(tape,new(-123,70,73),new(-139,67,72));  // ↳ Ruft shoulder.Hollow auf
        kit.Add("Ölärmel",shoulder.Bake(material));  // ↳ Ergänzt "Ölärmel" in kit
        var wrist=new Skin();  // ↳ Initialisiert wrist mit ein neues Objekt vom Typ Skin
        wrist.Form(tint,new(25,47,53),new(-12,60,61),new(-36,57,56),new(-48,58,60),new(-93,49,55),  // ↳ Ruft wrist.Form auf
            new(-151,43,47),new(-181,47,48),new(-205,39,42),new(-227,41,43));  // ↳ Übergibt new(-151,43,47)
        wrist.Form(lining,new(-217,42,45),new(-234,41,44));  // ↳ Ruft wrist.Form auf
        kit.Add("Manschette",wrist.Bake(material));  // ↳ Ergänzt "Manschette" in kit
    }  // ↳ Ende von Oilskin

    readonly MeshInstance3D[] cuffs=new MeshInstance3D[2];  // ↳ Initialisiert cuffs mit new MeshInstance3D[2]
    void Rainwear(bool wet)  // ↳ Definiert die Aktion Rainwear
    {  // ↳ Beginn von Rainwear
        if(wet==weatherproof)return;  // ↳ Beendet den Aufruf, falls wet==weatherproof
        weatherproof=wet;  // ↳ Setzt weatherproof auf wet
        ((MeshInstance3D)shirt).Mesh=outfit[wet?"Ölzeug":"Arbeitshemd"];  // ↳ Setzt ((MeshInstance3D)shirt).Mesh auf outfit[wet?"Ölzeug":"Arbeitshemd"]
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            ((MeshInstance3D)sides[i].Sleeve).Mesh=outfit[wet?"Ölärmel":"Ärmel"+i];  // ↳ Setzt ((MeshInstance3D)sides[i]… auf outfit[wet?"Ölärmel":"Ärmel"+i]
            cuffs[i].Visible=wet;  // ↳ Setzt cuffs[i].Visible auf wet
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Rainwear

    float effort,headLead,turnRate;  // ↳ Legt effort, headLead, turnRate vom Typ float an
    CartSize? shopping;  // ↳ Legt shopping vom Typ CartSize? an
    internal void Prepare(Valley v,Agent a,Vector3 direction,float dt,bool paused)  // ↳ Definiert die Aktion Prepare
    {  // ↳ Beginn von Prepare
        bool inHall=v.Hall.Indoors(a.At);  // ↳ Initialisiert inHall mit v.Hall.Indoors(a.At)
        Rainwear(!inHall&&v.F.Weather is "rain" or "snow");  // ↳ Ruft Rainwear auf
        Stain(a.SoilMarks);  // ↳ Ruft Stain mit a.SoilMarks auf
        shopping=inHall&&a==v.Player?v.Cart?.Size:null;  // ↳ Setzt shopping auf je nach inHall&&a==v.Player entweder v.Cart?.Size oder null
        if(paused&&dt>0)return;  // ↳ In einer Pause dauert die letzte Haltung an.
        direction=Attend(v,a,direction,dt);  // ↳ Blickziel, Begrüßung, Wetterlage und Hinwenden im Gespräch fortschreiben (BodyLanguage.cs)
        shoppingEffort=0;  // ↳ Ein verlassener Markt beeinflusst den Weg mit dem Hofkorb nicht mehr.
        if(shopping is {} kind&&v.Cart is {} purchase){  // ↳ Der Fachmarkt erfasst das Gewicht im Wagen in Gramm.
            var load=Valley.LoadOf(kind,purchase.Lines);  // ↳ Den zulässigen Wert des gewählten Wagens verwenden.
            shoppingEffort=Math.Min(1,load.Grams/(load.MaxKg*1000f));  // ↳ Für das gemeinsame Ausrichten des Körpers merken.
        }  // ↳ Ende der Marktlast.
        float target=Rotation.Y;  // ↳ Initialisiert target mit Rotation.Y
        if(Math.Abs(direction.X)+Math.Abs(direction.Z)>.01)target=Mathf.Atan2(direction.X,direction.Z);  // ↳ Setzt target auf Mathf.Atan2(direction.X,direction.Z), falls Math.Abs(direction.X)+Math.Abs(direction…
        if(dt<=0){Rotation=new(0,target,0);headLead=turnRate=0;return;}  // ↳ Führt den Zweig aus, wenn dt<=0
        float delta=Mathf.AngleDifference(Rotation.Y,target);  // ↳ Initialisiert delta mit Mathf.AngleDifference(Rotation.Y,target)
        float speed=(shopping!=null||barrow?5.1f:7.45f)-effort*.61f;  // ↳ Initialisiert speed mit (shopping!=null||barrow?5.1f:7.45f…
        turnRate=Mathf.MoveToward(turnRate,Math.Clamp(delta*17,-speed,speed),dt*45);  // ↳ Setzt turnRate auf Mathf.MoveToward(turnRate,Math.Clamp…
        float turn=delta*turnRate<0?0:Mathf.Clamp(turnRate*dt,-Math.Abs(delta),Math.Abs(delta));  // ↳ Initialisiert turn mit je nach delta*turnRate<0 entweder 0 oder Mathf.Clamp…
        Rotation=new(0,Mathf.LerpAngle(Rotation.Y+turn,target,atTap?stepIn:0),0);  // ↳ Setzt Rotation auf eine neue Instanz mit (0,Mathf.LerpAngle(Rotation.Y+turn,target…
        headLead=Mathf.Lerp(headLead,Math.Clamp(delta-turn,-.69f,.69f),1-Mathf.Exp(-dt*14));  // ↳ Setzt headLead auf Mathf.Lerp(headLead,Math.Clamp(delta-turn…
    }  // ↳ Ende von Prepare

    float shoppingEffort;  // ↳ Der Markt kann das Gewicht vor dem Zusammensetzen des sichtbaren Korbs angeben.
    void BalanceLoad(string action,float dt,bool reset){  // ↳ Erst nach dem aktuellen Korb, der Karre und der Kannenfüllung berechnen.
        float desired=0;  // ↳ Ohne Ware oder Gerät zum freien Gang zurückkehren.
        if(shopping!=null)desired=shoppingEffort;  // ↳ Im Fachmarkt zählen die tatsächlichen Gewichte.
        else if(action is "carry" or "holding" or "load" or "harvest" or "deliver" or "sell"){  // ↳ Auch der Rückweg vom Beet und das Absetzen haben eine Last.
            int limit=barrow?Valley.BarrowLimit:basketScale>1?Valley.BasketLimit:Valley.HandLimit;  // ↳ Dieselben Kapazitäten wie beim Befüllen der beiden Körbe verwenden.
            desired=barrow?WheelLoad:Math.Min(1,loadedUnits/(float)limit);  // ↳ Beim Schieben dasselbe Gewicht wie am Reifenkontakt abstützen
        }else if(action is "carry_can" or "hold_can" or "water" or "fill" or "store" or "hen_water"){  // ↳ Der Füllstand gehört zur Kanne im Bild.
            desired=.84f*startingLitres/Math.Max(.1f,capacity);  // ↳ Auch eine volle Kanne bleibt etwas leichter als die maximale Korblast.
        }  // ↳ Ende der Lastzuordnung.
        effort=reset?desired:Mathf.MoveToward(effort,desired,Math.Max(0,dt)*3);  // ↳ Beim Laden sofort einnehmen, im laufenden Spiel allmählich übernehmen.
    }  // ↳ Ende von BalanceLoad.

    static void GardenTool(Skin tool,string name)  // ↳ Definiert die Aktion GardenTool
    {  // ↳ Beginn von GardenTool
        if(name=="mow"){  // ↳ Führt den Zweig aus, wenn name=="mow"
            tool.Rod("54736c",new(0,0,0),new(0,1095,0),16);  // ↳ Ruft tool.Rod auf
            tool.Rod("243d40",new(0,855,0),new(0,1021,0),23);  // ↳ Ruft tool.Rod auf
            tool.Rod("b7bdb1",new(0,0,0),new(0,-13,86),33);  // ↳ Ruft tool.Rod auf
            tool.Dot("e49a33",0,-6,119,159,32,96,16);  // ↳ Ruft tool.Dot auf
            tool.Dot("35464a",0,12,93,111,48,69);  // ↳ Ruft tool.Dot auf
            tool.Rod("ecb05a",new(0,786,0),new(103,782,-32),19);  // ↳ Ruft tool.Rod auf
        }else{  // ↳ Ende von Bedingung name=="mow"
            int s=name=="prune"?-1:1;  // ↳ Initialisiert s mit je nach name=="prune" entweder -1 oder 1
            {  // ↳ Beginn von Alternativzweig
                tool.Rod("d7793c",new(s*61,-146,-61),new(s*33,2,0),15,11);  // ↳ Ruft tool.Rod auf
                tool.Rod("58696c",new(s*33,2,0),new(-s*9,47,54),9,7);  // ↳ Ruft tool.Rod auf
                tool.Rod("9aaea4",new(-s*9,47,54),new(s*16,87,116),7,3);  // ↳ Ruft tool.Rod auf
            }  // ↳ Ende von Alternativzweig
            if(s<0){  // ↳ Führt den Zweig aus, wenn s<0
                tool.Dot(Copper,0,33,42,13,13,13);  // ↳ Ruft tool.Dot auf
                tool.Dot("5c4a39",0,33,54,5,5,4);  // ↳ Ruft tool.Dot auf
            }  // ↳ Ende von Bedingung s<0
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von GardenTool
    void Tend(string action,float progress,float weight)  // ↳ Definiert die Aktion Tend
    {  // ↳ Beginn von Tend
        float wave=MathF.Sin(MathF.Tau*progress*2);  // ↳ Initialisiert wave mit MathF.Sin(MathF.Tau*progress*2)
        if(action=="mow"){  // ↳ Führt den Zweig aus, wenn action=="mow"
            var at=new Vector3(.53f*wave*weight,.05f,.846f-.19f*wave*wave);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Vector3
            at.Y=LocalFloor(at)+.057f+.244f*(1-weight);  // ↳ Setzt at.Y auf LocalFloor(at)+.057f+.244f*(1-weight)
            var grip=new Vector3(.073f,1.021f,.313f);  // ↳ Initialisiert grip mit ein neues Objekt vom Typ Vector3
            Hold(implement,action,Upright(grip-at),at);  // ↳ Ruft Hold auf
        }else{  // ↳ Ende von Bedingung action=="mow"
            bool prune=action=="prune";  // ↳ Initialisiert prune mit action=="prune"
            var pair=new Vector3(.156f*wave,prune?1.65f+.128f*wave:.264f+.051f*wave,prune?.438f:.611f);  // ↳ Initialisiert pair mit ein neues Objekt vom Typ Vector3
            var work=new Vector3(.131f,.996f,.349f).Lerp(pair,weight);  // ↳ Initialisiert work mit new Vector3(.131f,.996f,.349f).Lerp(pair…
            var frame=Twist(-wave*.34f)*Pitch(prune?.38f:1.13f);  // ↳ Initialisiert frame mit Twist(-wave*.34f)*Pitch(prune?.38f:1.13f)
            var hinge=new Vector3(0,.033f,.042f);  // ↳ Initialisiert hinge mit ein neues Objekt vom Typ Vector3
            float opening=.137f*weight*MathF.Sin(6*MathF.Tau*progress);  // ↳ Initialisiert opening mit .137f*weight*MathF.Sin(6*MathF…
            for(int sign=-1;sign<=1;sign+=2){  // ↳ Wiederholt den Schritt, solange sign<=1
                var turn=frame*Roll(sign*opening);  // ↳ Initialisiert turn mit frame*Roll(sign*opening)
                Hold(sign<0?implement:accessory,sign<0?"prune":"companion",turn,work+frame*hinge-turn*hinge);  // ↳ Ruft Hold auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Tend
    Handle ToolGrip(string action,int side){  // ↳ Die Hand sitzt mittig am Gummi der tatsächlich bewegten Werkzeughälfte.
        if(action=="mow"){  // ↳ Der seitliche Zweitgriff steht schräg zum Stiel.
            var branch=new Vector3(103,-4,-32);  // ↳ Richtung des Quergriffs am Mähwerkzeug.
            return side<0?At(implement,new(0,974,0),Up,23):At(implement,new Vector3(0,786,0)+branch*.57f,branch,19);  // ↳ Vier Finger bleiben auf dem Griff.
        }  // ↳ Ende des Mähwerkzeugs.
        var a=new Vector3(side*61,-146,-61);var b=new Vector3(side*33,2,0);  // ↳ Enden der gummierten Scherenschenkel.
        return At(side<0?implement:accessory,a.Lerp(b,.29f),b-a,15);  // ↳ Beide Hände folgen der Öffnung um das gemeinsame Scharnier.
    }  // ↳ Ende von ToolGrip.
    Vector3 CartContact(CartSize kind,int side,Vector3 hand)  // ↳ Definiert CartContact mit Rückgabetyp Vector3
    {  // ↳ Beginn von CartContact
        if(kind==CartSize.Handkorb)return side<0?hand:new Vector3(.39f,.851f,.07f);  // ↳ Liefert je nach side<0 entweder hand oder new Vector3(.39f,…, falls kind==CartSize.Handkorb
        float d=kind==CartSize.Einkaufswagen?.64f:.825f;  // ↳ Initialisiert d mit je nach kind==CartSize… entweder .64f oder .825f
        var test=Position+Basis.Z*.665f;  // ↳ Initialisiert test mit Position+Basis.Z*.665f
        bool reversed=floor!=null&&!floor.ClearForCart(test);  // ↳ Initialisiert reversed mit floor!=null&&!floor.ClearForCart(test)
        return new(side*.205f,.865f,reversed?-.53f+d*.46f+.085f:.58f-d*.46f);  // ↳ Liefert eine neue Instanz mit (side*.205f,.865f,reversed?-.53f+d*.46f+…
    }  // ↳ Ende von CartContact
}  // ↳ Ende von Person

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal bool ClearForCart(Vector3 p)=>valley.Map.Free(new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Z)));  // ↳ ClearForCart liefert valley.Map.Free(new(Mathf.FloorToInt(p.X)…
}  // ↳ Ende von WorldView
