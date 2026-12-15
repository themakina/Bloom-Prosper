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
            Tell("Schaugarten auf Platz "+target+". Du kannst hier frei weiterspielen.");
        }
        catch(Exception e) when(e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Open("profiles");
            Tell("Schaugarten konnte nicht geöffnet werden. "+e.Message);
        }
    }
}
