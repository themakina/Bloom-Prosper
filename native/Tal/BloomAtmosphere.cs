using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Surface moisture and airborne water are visual responses to the daily water
// budget. No secondary water store. All values can be reconstructed on load.
internal sealed class BloomAtmosphere  // ↳ Definiert die Klasse BloomAtmosphere
{  // ↳ Beginn von BloomAtmosphere
    const int Side=24;  // ↳ Initialisiert Side mit 24
    readonly byte[] pixels=new byte[Side*Side*4];  // ↳ Initialisiert pixels mit new byte[Side*Side*4]
    ClimateGrid? previous;  // ↳ Legt previous vom Typ ClimateGrid? an
    string sky="";  // ↳ Initialisiert sky mit ""
    LocalClimate region;  // ↳ Legt region vom Typ LocalClimate an
    static ImageTexture? field;  // ↳ Legt field vom Typ ImageTexture? an
    internal Vector4 State {get;private set;}  // ↳ Definiert die Eigenschaft State vom Typ Vector4

    static ImageTexture Field(){  // ↳ Definiert Field mit Rückgabetyp ImageTexture
        if(field!=null)return field;  // ↳ Liefert field, falls field!=null
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);  // ↳ Initialisiert img mit Image.CreateEmpty(Side,Side,false,Image…
        img.Fill(new(.55f,.5f,.2f,.2f));  // ↳ Ruft img.Fill mit new(.55f,.5f,.2f,.2f) auf
        return field=ImageTexture.CreateFromImage(img);  // ↳ Liefert field=ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Field
    internal static void Bind(ShaderMaterial target)=>target.SetShaderParameter("microclimate",Field());  // ↳ Bind liefert target.SetShaderParameter("microclimate"…

    static byte Byte(float x)=>(byte)Math.Clamp(Mathf.RoundToInt(x*255),0,255);  // ↳ Byte liefert (byte)Math.Clamp(Mathf.RoundToInt(x*255),0…

    // Reuse the same sun and wind obstacles as the plant inspector. One
    // texel per 3 m, centred on the sampled cell. Never rebuilt on zoom.
    void Sample(Valley v,ClimateGrid grid){  // ↳ Definiert die Aktion Sample
        int i=0;  // ↳ Initialisiert i mit 0
        float temp=0,humidity=0,breeze=0,evaporation=0;  // ↳ Legt temp, humidity, breeze, evaporation vom Typ float an
        for(int z=-35;z<36;z+=3)for(int x=-35;x<36;x+=3){  // ↳ Wiederholt den Schritt, solange z<36
            var cell=grid.At(new Cell(x,z));  // ↳ Initialisiert cell mit grid.At(new Cell(x,z))
            pixels[i++]=Byte(cell.Humidity*.01f);  // ↳ Setzt pixels[i++] auf Byte(cell.Humidity*.01f)
            pixels[i++]=Byte(cell.Evaporation/24);  // ↳ Setzt pixels[i++] auf Byte(cell.Evaporation/24)
            pixels[i++]=Byte(.53f*cell.Shelter+.47f*cell.Shade);  // ↳ Setzt pixels[i++] auf Byte(.53f*cell.Shelter+.47f*cell.Shade)
            pixels[i++]=Byte((cell.Height+4)*.05f);  // ↳ Setzt pixels[i++] auf Byte((cell.Height+4)*.05f)
            temp+=cell.Temperature;  // ↳ Ergänzt temp um cell.Temperature
            humidity+=cell.Humidity;  // ↳ Ergänzt humidity um cell.Humidity
            breeze+=cell.Breeze;  // ↳ Ergänzt breeze um cell.Breeze
            evaporation+=cell.Evaporation;  // ↳ Ergänzt evaporation um cell.Evaporation
            region=cell;  // ↳ Setzt region auf cell
        }  // ↳ Ende von Zählschleife
        const float k=1f/(Side*Side);  // ↳ Initialisiert k mit 1f/(Side*Side)
        region=region with {Temperature=temp*k,Humidity=humidity*k,Breeze=breeze*k,Evaporation=evaporation*k};  // ↳ Setzt region auf eine Kopie von region mit angepassten Werten
        using var img=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,pixels);  // ↳ Initialisiert img mit Image.CreateFromData(Side,Side,false,Image…
        Field().Update(img);  // ↳ Ruft Field().Update mit img auf
        sky=v.F.Weather;  // ↳ Setzt sky auf v.F.Weather
        previous=grid;  // ↳ Setzt previous auf grid
    }  // ↳ Ende von Sample

    internal static Vector4 Evaluate(LocalClimate c,float hour,float sun,float soil,float rain,float snow,float cover){  // ↳ Definiert Evaluate mit Rückgabetyp Vector4
        // The climate grid describes a daily mean. Estimate the night-time
        // temperature depression and the drying hours since local sunrise.
        float rise=12-c.DayLength*.5f;  // ↳ Initialisiert rise mit 12-c.DayLength*.5f
        float exposure=Math.Clamp(hour-rise,0,c.DayLength);  // ↳ Initialisiert exposure mit den begrenzten Wert aus (hour-rise,0,c.DayLength)
        float radiation=Mathf.SmoothStep(-.09f,.52f,sun)*(1-.68f*cover);  // ↳ Initialisiert radiation mit Mathf.SmoothStep(-.09f,.52f,sun)*(1-…
        float cooling=(1-radiation)*(8.3f-2.6f*cover)/(1+.075f*c.Breeze);  // ↳ Initialisiert cooling mit (1-radiation)*(8.3f-2.6f*cover)/(1+.075f*c…
        float surface=c.Temperature-cooling+radiation*4;  // ↳ Initialisiert surface mit c.Temperature-cooling+radiation*4
        float humidity=Math.Clamp(c.Humidity+37*soil+12*rain,0,100);  // ↳ Initialisiert humidity mit den begrenzten Wert aus (c.Humidity+37*soil+12*rain,0,100)
        float dewPoint=c.Temperature-.2f*(100-humidity);  // ↳ Initialisiert dewPoint mit c.Temperature-.2f*(100-humidity)
        float condensed=Mathf.SmoothStep(-1,2.4f,dewPoint-surface)*(1-radiation)*(1-rain);  // ↳ Initialisiert condensed mit Mathf.SmoothStep(-1,2.4f,dewPoint-surface…
        float freeze=1-Mathf.SmoothStep(-2,.9f,surface);  // ↳ Initialisiert freeze mit 1-Mathf.SmoothStep(-2,.9f,surface)
        float thaw=snow*(1-freeze)*Mathf.SmoothStep(-.2f,4.7f,surface);  // ↳ Initialisiert thaw mit snow*(1-freeze)*Mathf.SmoothStep(-.2f,4.7f…
        float loss=(.012f+.0042f*c.Evaporation+.0034f*c.Breeze)*(1-.61f*cover)*(1-.75f*freeze);  // ↳ Initialisiert loss mit (.012f+.0042f*c.Evaporation+.0034f*c…
        float residue=soil*(1-Mathf.SmoothStep(1,16,exposure)*Math.Min(.97f,loss*12));  // ↳ Initialisiert residue mit soil*(1-Mathf.SmoothStep(1,16,exposure…
        float film=Math.Max(Math.Max(rain,residue),thaw);  // ↳ Initialisiert film mit den größeren Wert aus (Math.Max(rain,residue),thaw)
        float frost=freeze*Math.Max(condensed,film);  // ↳ Initialisiert frost mit freeze*Math.Max(condensed,film)
        float vapour=Mathf.SmoothStep(.49f,.95f,humidity*.01f)*(.38f+.62f*soil)/  // ↳ Initialisiert vapour mit Mathf.SmoothStep(.49f,.95f,humidity*.01f)*…
            (1+.126f*c.Breeze)*(1-.83f*freeze);  // ↳ Ergänzt den Wert für vapour
        return new(condensed*(1-freeze),film,frost,vapour);  // ↳ Liefert eine neue Instanz mit (condensed*(1-freeze),film,frost,vapour)
    }  // ↳ Ende von Evaluate

    internal Vector4 Update(Valley v,float hour,float sun,float rain,float cover){  // ↳ Definiert Update mit Rückgabetyp Vector4
        var grid=v.Climate;  // ↳ Initialisiert grid mit v.Climate
        if(grid!=previous||sky!=v.F.Weather)Sample(v,grid);  // ↳ Ruft Sample auf, falls grid!=previous||sky!=v.F.Weather
        State=Evaluate(region,hour,sun,v.S.Water.OpenGround*.01f,rain,v.SnowCover,cover);  // ↳ Setzt State auf Evaluate(region,hour,sun,v.S.Water…
        RenderingServer.GlobalShaderParameterSet("bp_air",State);  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        return State;  // ↳ Liefert State
    }  // ↳ Ende von Update

    public const string Code="""
        global uniform vec4 bp_air;
        uniform sampler2D microclimate : filter_linear,repeat_disable;
        vec4 climate_at(vec2 p){
            return textureLod(microclimate,clamp(p/72.+.5,vec2(0.),vec2(1.)),0.);
        }
        float retained_water(vec4 climate,float film){
            float dry=climate.g*(1.-climate.b);
            float hold=climate.r*.36+.41*climate.b-.39*dry;
            return clamp(film+film*(1.-film)*hold,0.,1.);
        }

        """;  // ↳ Ergänzt das Feld Code
}  // ↳ Ende von BloomAtmosphere
