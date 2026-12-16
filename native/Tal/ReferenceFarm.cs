namespace Tal;

public partial class Main
{
    internal bool GardenPreview;
    static Valley Example()
    {
        using var data=typeof(Main).Assembly.GetManifestResourceStream("Tal.Schaugarten")
            ?? throw new InvalidDataException("Der Schaugarten ist im Paket nicht enthalten.");
        using var bytes=new MemoryStream();
        data.CopyTo(bytes);
        return ValleyStore.Decode(bytes.ToArray());
    }
    internal void StartExample(int target)
    {
        if(!GardenPreview||Panel!="profiles"||target is <1 or >3||UsedSlots[target])return;
        try
        {
            var garden=Example();
            if(loaded&&!Save(false))return;
            Store.Create(target,garden);
            Slot=target;
            GardenPreview=false;
            LoadWorld(garden);
            Preferences();
            World.MorningView(garden);
            Tell("Schaugarten auf Platz "+target+". Du kannst hier frei weiterspielen.");
        }
        catch(Exception e) when(e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Open("profiles");
            Tell("Schaugarten konnte nicht geöffnet werden. "+e.Message);
        }
    }
}

public partial class WorldView
{
    internal void MorningView(Valley v)
    {
        if(v.S.Sites.FirstOrDefault(b=>b.Kind=="glass"&&b.Owner==0&&
            v.F.Find(b.Id) is {} t&&v.S.Water.Need(t)>0) is not {} house)return;
        // The first view keeps the glass roof and the open beds together.
        Follow=false;closeBed=0;facadeHeight=0;
        Yaw=angle=.33f;
        Distance=radius=17.8f;Pitch=elevation=.659f;
        Look=Target=Locate(house)+new Godot.Vector3(2.35f,.48f,-3.3f);
        Camera(v,0,true);
    }
}
