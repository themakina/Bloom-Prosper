using Godot;  // ↳ Importiert Godot
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.IO.Compression;  // ↳ Importiert System.IO.Compression
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class PreviewModel:Node3D{  // ↳ Definiert die Klasse PreviewModel mit Node3D
 readonly Dictionary<string,List<object>> parts=new();  // ↳ Initialisiert parts mit eine neue Instanz mit ()
 readonly Dictionary<string,List<object>> motion=new();  // ↳ Initialisiert motion mit eine neue Instanz mit ()
 readonly List<object> scenery=new();  // ↳ Initialisiert scenery mit eine neue Instanz mit ()
 readonly MemoryStream buffer=new();  // ↳ Initialisiert buffer mit eine neue Instanz mit ()
 BinaryWriter writer=null!;  // ↳ Initialisiert writer mit null!
 static float[] Pose(Transform3D t){  // ↳ Definiert Pose mit Rückgabetyp float[]
   var p=t.Origin;var q=t.Basis.Orthonormalized().GetRotationQuaternion();  // ↳ Initialisiert p mit t.Origin
   return [p.X,p.Y,p.Z,q.X,q.Y,q.Z,q.W];  // ↳ Liefert [p.X,p.Y,p.Z,q.X,q.Y,q.Z,q.W]
 }  // ↳ Ende von Pose
 static byte Byte(float x)=>(byte)Math.Clamp(Math.Round(x*255),0,255);  // ↳ Byte liefert (byte)Math.Clamp(Math.Round(x*255),0,255)
 void Save(string key,Mesh mesh){  // ↳ Definiert die Aktion Save
  if(parts.ContainsKey(key))return;  // ↳ Beendet den Aufruf, falls parts.ContainsKey(key)
  parts[key]=[];  // ↳ Setzt parts[key] auf []
  for(int s=0;s<mesh.GetSurfaceCount();s++){  // ↳ Wiederholt den Schritt, solange s<mesh.GetSurfaceCount()
   using var a=mesh.SurfaceGetArrays(s);  // ↳ Initialisiert a mit mesh.SurfaceGetArrays(s)
   var pos=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert pos mit a[(int)Mesh.ArrayType.Vertex]…
   if(pos.Length==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls pos.Length==0
   var colour=a[(int)Mesh.ArrayType.Color].AsColorArray()??[];  // ↳ Initialisiert colour mit a[(int)Mesh… oder ersatzweise []
   var normal=a[(int)Mesh.ArrayType.Normal].AsVector3Array()??[];  // ↳ Initialisiert normal mit a[(int)Mesh… oder ersatzweise []
   int[] ind=a[(int)Mesh.ArrayType.Index].AsInt32Array()??[];  // ↳ Initialisiert ind mit a[(int)Mesh… oder ersatzweise []
   var mat=mesh.SurfaceGetMaterial(s) as StandardMaterial3D;  // ↳ Initialisiert mat mit mesh.SurfaceGetMaterial(s) as…
   var alb=mat?.AlbedoColor??Colors.White;  // ↳ Initialisiert alb mit mat?.AlbedoColor oder ersatzweise Colors.White
   if(mesh.SurfaceGetMaterial(s)?.ResourceName=="Klarglas")alb.A=.24f;  // ↳ Setzt alb.A auf .24f, falls mesh.SurfaceGetMaterial(s)?.ResourceName…
   if(ind.Length==0)ind=Enumerable.Range(0,pos.Length).ToArray();  // ↳ Setzt ind auf ein Array aus Enumerable.Range(0,pos.Length), falls ind.Length==0
   long offset=buffer.Position;  // ↳ Initialisiert offset mit buffer.Position
   parts[key].Add(new{offset,n=pos.Length,m=ind.Length,alpha=alb.A,rough=mat?.Roughness??.76f,metal=mat?.Metallic??0});  // ↳ Ergänzt new{offset,n=pos.Length,m=ind… in parts[key]
   foreach(var p in pos){writer.Write(p.X);writer.Write(p.Y);writer.Write(p.Z);}  // ↳ Verarbeitet jedes p aus pos
   for(int i=0;i<pos.Length;i++){  // ↳ Wiederholt den Schritt, solange i<pos.Length
    var n=normal.Length>i?normal[i]:Vector3.Up;  // ↳ Initialisiert n mit je nach normal.Length>i entweder normal[i] oder Vector3.Up
    writer.Write((sbyte)(n.X*127));writer.Write((sbyte)(n.Y*127));writer.Write((sbyte)(n.Z*127));writer.Write((byte)0);  // ↳ Gibt (sbyte)(n.X*127) aus
   }  // ↳ Ende von Zählschleife
   for(int i=0;i<pos.Length;i++){  // ↳ Wiederholt den Schritt, solange i<pos.Length
    var c=colour.Length>i?colour[i]*alb:alb;  // ↳ Initialisiert c mit je nach colour.Length>i entweder colour[i]*alb oder alb
    writer.Write(Byte(c.R));writer.Write(Byte(c.G));writer.Write(Byte(c.B));writer.Write((byte)255);  // ↳ Gibt Byte(c.R) aus
   }  // ↳ Ende von Zählschleife
   for(int i=0;i<ind.Length;i+=3){writer.Write(ind[i]);writer.Write(ind[i+2]);writer.Write(ind[i+1]);}  // ↳ Wiederholt den Schritt, solange i<ind.Length
  }  // ↳ Ende von Zählschleife
 }  // ↳ Ende von Save
 IEnumerable<MeshInstance3D> Pieces(Node parent){  // ↳ Definiert Pieces mit Rückgabetyp IEnumerable<MeshInstance3D>
  if(parent is MeshInstance3D m&&m.Mesh!=null&&m.IsVisibleInTree())yield return m;  // ↳ Gibt m als nächsten Wert aus, falls parent is MeshInstance3D m&&m.Mesh!…
  foreach(Node child in parent.GetChildren())foreach(var n in Pieces(child))yield return n;  // ↳ Verarbeitet jedes child aus parent.GetChildren()
 }  // ↳ Ende von Pieces
 public override void _Ready(){  // ↳ Definiert die Aktion _Ready
  try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
   var v=Enumerable.Range(1,100).Select(i=>Valley.Create((uint)i)).First(v=>v.Hall.Turn==0);  // ↳ Initialisiert v mit Enumerable.Range(1,100).Select(i=>Valley…
   var h=v.Hall;  // ↳ Initialisiert h mit v.Hall
   writer=new BinaryWriter(buffer);  // ↳ Setzt writer auf ein neues Objekt vom Typ BinaryWriter
   foreach(string key in new[]{"base","roof","bay","door","gate"})Save(key,Architecture.CentreMesh(key,h));  // ↳ Verarbeitet jedes key aus new[]{"base","roof","bay","door","gate"}
   foreach(var trolley in Enum.GetValues<CartSize>())Save("cart"+(int)trolley,Architecture.Trolley(trolley));  // ↳ Verarbeitet jedes trolley aus Enum.GetValues<CartSize>()
   foreach(var b in h.Bays) Save("p"+b.Product,Architecture.DisplayProduct(b));  // ↳ Verarbeitet jedes b aus h.Bays
   GD.Print("Market: ",parts.Count," • ",buffer.Position);  // ↳ Gibt „Market: “ aus
   foreach(var b in v.S.Sites.Where(b=>b.Kind is "hut" or "house" or "inn" or "market" or "well" or "border" or "lantern" or "wood" or "path")){  // ↳ Verarbeitet jedes b aus v.S.Sites.Where(b=>b.Kind is "hut" or…
    int variant=b.Kind is "hut" or "house" or "inn"?v.AddressOf(b).ModelKey:b.Kind is "wood"?b.Id%5:b.Kind=="border"?v.F.Season*3+b.Id%3:0;  // ↳ Initialisiert variant mit je nach b.Kind is "hut" or… entweder v.AddressOf(b)… oder b.Kind is…
    string key="v"+b.Kind+variant;  // ↳ Initialisiert key mit "v"+b.Kind+variant
    if(b.Kind!="path"&&!parts.ContainsKey(key+"-0")){  // ↳ Führt den Zweig aus, wenn b.Kind!="path"&&!parts.ContainsKey(key…
     Node3D model=b.Kind=="wood"?OrchardTree.Model(b.Id%5,3,0,v.F.Season,true,Valley.Variety(b)):Architecture.Model(b.Kind,variant);  // ↳ Initialisiert model mit je nach b.Kind=="wood" entweder OrchardTree.Model… oder Architecture…
     AddChild(model);int n=0;  // ↳ Hängt model in den Szenenbaum ein
     foreach(var piece in Pieces(model))if(piece.Mesh is ArrayMesh geo){string name=key+"-"+n++;Save(name,geo);}  // ↳ Verarbeitet jedes piece aus Pieces(model)
     model.Free();  // ↳ Ruft model.Free auf
    }  // ↳ Ende von Bedingung b.Kind!="path"&&!parts…
    scenery.Add(new{key,x=b.X,z=b.Z,rotation=-b.Degrees*Math.PI/180,width=b.W,depth=b.D});  // ↳ Ergänzt new{key,x=b.X,z=b.Z,rotation=-b… in scenery
   }  // ↳ Ende von Schleife über v.S.Sites.Where(b=>b.Kind is…
   var actor=new Person();AddChild(actor);actor.Build(false,0);actor.Pose(.4f,0,"idle",0);  // ↳ Initialisiert actor mit ein neues Objekt vom Typ Person
   var body=Pieces(actor).ToArray();  // ↳ Initialisiert body mit ein Array aus Pieces(actor)
   for(int i=0;i<body.Length;i++)Save("body"+i,body[i].Mesh);  // ↳ Wiederholt den Schritt, solange i<body.Length
   foreach(string act in new[]{"idle","walk","hoe","sow","feed","carry","load"}){  // ↳ Verarbeitet jedes act aus new[]{"idle","walk","hoe","sow","feed"…
    motion[act]=[];  // ↳ Setzt motion[act] auf []
    for(int i=0;i<20;i++){  // ↳ Wiederholt den Schritt, solange i<20
     float u=i/20f;actor.Pose(.7f+u*(act=="idle"?3.24f:1),u*1.28f,act,u);  // ↳ Initialisiert u mit i/20f
     motion[act].Add(body.Select(p=>Pose(p.GlobalTransform)).ToArray());  // ↳ Ergänzt body.Select(p=>Pose(p… in motion[act]
    }  // ↳ Ende von Zählschleife
   }  // ↳ Ende von Schleife über new[]{"idle","walk","hoe"…
   string folder=System.Environment.GetEnvironmentVariable("LIVEOUT")!;  // ↳ Initialisiert folder mit System.Environment.GetEnvironmentVariable…
   var json=JsonSerializer.Serialize(new{parts,motion,scenery});  // ↳ Initialisiert json mit JsonSerializer.Serialize(new{parts,motion…
   System.IO.File.WriteAllText(folder+"/models.json",json);  // ↳ Ruft System.IO.File.WriteAllText auf
   using(var zip=new GZipStream(System.IO.File.Create(folder+"/world.bin"),CompressionLevel.SmallestSize))zip.Write(buffer.GetBuffer(),0,(int)buffer.Length);  // ↳ Begrenzt die Lebensdauer von var zip=new GZipStream(System.IO.File…
   GD.Print("World: ",parts.Count," meshes, ",body.Length," body parts, ",buffer.Length," bytes, ",scenery.Count," sites");  // ↳ Gibt „World: “ aus
   GetTree().Quit();  // ↳ Ruft GetTree().Quit auf
  }catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}  // ↳ Ende von geschützter Abschnitt
 }  // ↳ Ende von _Ready
}  // ↳ Ende von PreviewModel
