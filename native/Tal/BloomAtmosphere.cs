using Godot;
namespace Tal;

// Surface moisture and airborne water are visual responses to the daily water
// budget. No secondary water store. All values can be reconstructed on load.
internal sealed class BloomAtmosphere
{
    const int Side=24;
    readonly byte[] pixels=new byte[Side*Side*4];
    ClimateGrid? previous;
    string sky="";
    LocalClimate region;
    static ImageTexture? field;
    internal Vector4 State {get;private set;}

    static ImageTexture Field(){
        if(field!=null)return field;
        using var img=Image.CreateEmpty(Side,Side,false,Image.Format.Rgba8);
        img.Fill(new(.55f,.5f,.2f,.2f));
        return field=ImageTexture.CreateFromImage(img);
    }
    internal static void Bind(ShaderMaterial target)=>target.SetShaderParameter("microclimate",Field());

    static byte Byte(float x)=>(byte)Math.Clamp(Mathf.RoundToInt(x*255),0,255);

    // Reuse the same sun and wind obstacles as the plant inspector. One
    // texel per 3 m, centred on the sampled cell. Never rebuilt on zoom.
    void Sample(Valley v,ClimateGrid grid){
        int i=0;
        float temp=0,humidity=0,breeze=0,evaporation=0;
        for(int z=-35;z<36;z+=3)for(int x=-35;x<36;x+=3){
            var cell=grid.At(new Cell(x,z));
            pixels[i++]=Byte(cell.Humidity*.01f);
            pixels[i++]=Byte(cell.Evaporation/24);
            pixels[i++]=Byte(.53f*cell.Shelter+.47f*cell.Shade);
            pixels[i++]=Byte((cell.Height+4)*.05f);
            temp+=cell.Temperature;
            humidity+=cell.Humidity;
            breeze+=cell.Breeze;
            evaporation+=cell.Evaporation;
            region=cell;
        }
        const float k=1f/(Side*Side);
        region=region with {Temperature=temp*k,Humidity=humidity*k,Breeze=breeze*k,Evaporation=evaporation*k};
        using var img=Image.CreateFromData(Side,Side,false,Image.Format.Rgba8,pixels);
        Field().Update(img);
        sky=v.F.Weather;
        previous=grid;
    }

    internal static Vector4 Evaluate(LocalClimate c,float hour,float sun,float soil,float rain,float snow,float cover){
        // The climate grid describes a daily mean. Estimate the night-time
        // temperature depression and the drying hours since local sunrise.
        float rise=12-c.DayLength*.5f;
        float exposure=Math.Clamp(hour-rise,0,c.DayLength);
        float radiation=Mathf.SmoothStep(-.09f,.52f,sun)*(1-.68f*cover);
        float cooling=(1-radiation)*(8.3f-2.6f*cover)/(1+.075f*c.Breeze);
        float surface=c.Temperature-cooling+radiation*4;
        float humidity=Math.Clamp(c.Humidity+37*soil+12*rain,0,100);
        float dewPoint=c.Temperature-.2f*(100-humidity);
        float condensed=Mathf.SmoothStep(-1,2.4f,dewPoint-surface)*(1-radiation)*(1-rain);
        float freeze=1-Mathf.SmoothStep(-2,.9f,surface);
        float thaw=snow*(1-freeze)*Mathf.SmoothStep(-.2f,4.7f,surface);
        float loss=(.012f+.0042f*c.Evaporation+.0034f*c.Breeze)*(1-.61f*cover)*(1-.75f*freeze);
        float residue=soil*(1-Mathf.SmoothStep(1,16,exposure)*Math.Min(.97f,loss*12));
        float film=Math.Max(Math.Max(rain,residue),thaw);
        float frost=freeze*Math.Max(condensed,film);
        float vapour=Mathf.SmoothStep(.49f,.95f,humidity*.01f)*(.38f+.62f*soil)/
            (1+.126f*c.Breeze)*(1-.83f*freeze);
        return new(condensed*(1-freeze),film,frost,vapour);
    }

    internal Vector4 Update(Valley v,float hour,float sun,float rain,float cover){
        var grid=v.Climate;
        if(grid!=previous||sky!=v.F.Weather)Sample(v,grid);
        State=Evaluate(region,hour,sun,v.S.Water.OpenGround*.01f,rain,v.SnowCover,cover);
        RenderingServer.GlobalShaderParameterSet("bp_air",State);
        return State;
    }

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

        """;
}
