using Godot;
using System.Text.Json;
using System.IO.Compression;
namespace Tal;

public partial class PreviewModel:Node3D{
 readonly Dictionary<string,List<object>> parts=new();
 readonly Dictionary<string,List<object>> motion=new();
 readonly List<object> scenery=new();
 readonly MemoryStream buffer=new();
 BinaryWriter writer=null!;
 static float[] Pose(Transform3D t){
   var p=t.Origin;var q=t.Basis.Orthonormalized().GetRotationQuaternion();
   return [p.X,p.Y,p.Z,q.X,q.Y,q.Z,q.W];
 }
 static byte Byte(float x)=>(byte)Math.Clamp(Math.Round(x*255),0,255);
 void Save(string key,Mesh mesh){
  if(parts.ContainsKey(key))return;
  parts[key]=[];
  for(int s=0;s<mesh.GetSurfaceCount();s++){
   using var a=mesh.SurfaceGetArrays(s);
   var pos=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
   if(pos.Length==0)continue;
   var colour=a[(int)Mesh.ArrayType.Color].AsColorArray()??[];
   var normal=a[(int)Mesh.ArrayType.Normal].AsVector3Array()??[];
   int[] ind=a[(int)Mesh.ArrayType.Index].AsInt32Array()??[];
   var mat=mesh.SurfaceGetMaterial(s) as StandardMaterial3D;
   var alb=mat?.AlbedoColor??Colors.White;
   if(mesh.SurfaceGetMaterial(s)?.ResourceName=="Klarglas")alb.A=.24f;
   if(ind.Length==0)ind=Enumerable.Range(0,pos.Length).ToArray();
   long offset=buffer.Position;
   parts[key].Add(new{offset,n=pos.Length,m=ind.Length,alpha=alb.A,rough=mat?.Roughness??.76f,metal=mat?.Metallic??0});
   foreach(var p in pos){writer.Write(p.X);writer.Write(p.Y);writer.Write(p.Z);}
   for(int i=0;i<pos.Length;i++){
    var n=normal.Length>i?normal[i]:Vector3.Up;
    writer.Write((sbyte)(n.X*127));writer.Write((sbyte)(n.Y*127));writer.Write((sbyte)(n.Z*127));writer.Write((byte)0);
   }
   for(int i=0;i<pos.Length;i++){
    var c=colour.Length>i?colour[i]*alb:alb;
    writer.Write(Byte(c.R));writer.Write(Byte(c.G));writer.Write(Byte(c.B));writer.Write((byte)255);
   }
   for(int i=0;i<ind.Length;i+=3){writer.Write(ind[i]);writer.Write(ind[i+2]);writer.Write(ind[i+1]);}
  }
 }
 IEnumerable<MeshInstance3D> Pieces(Node parent){
  if(parent is MeshInstance3D m&&m.Mesh!=null&&m.IsVisibleInTree())yield return m;
  foreach(Node child in parent.GetChildren())foreach(var n in Pieces(child))yield return n;
 }
 public override void _Ready(){
  try{
   var v=Enumerable.Range(1,100).Select(i=>Valley.Create((uint)i)).First(v=>v.Hall.Turn==0);
   var h=v.Hall;
   writer=new BinaryWriter(buffer);
   foreach(string key in new[]{"base","roof","bay","door","gate"})Save(key,Architecture.CentreMesh(key,h));
   foreach(var trolley in Enum.GetValues<CartSize>())Save("cart"+(int)trolley,Architecture.Trolley(trolley));
   foreach(var b in h.Bays) Save("p"+b.Product,Architecture.DisplayProduct(b));
   GD.Print("Market: ",parts.Count," • ",buffer.Position);
   foreach(var b in v.S.Sites.Where(b=>b.Kind is "hut" or "house" or "inn" or "market" or "well" or "border" or "lantern" or "wood" or "path")){
    int variant=b.Kind is "hut" or "house" or "inn"?v.AddressOf(b).ModelKey:b.Kind is "wood"?b.Id%5:b.Kind=="border"?v.F.Season*3+b.Id%3:0;
    string key="v"+b.Kind+variant;
    if(b.Kind!="path"&&!parts.ContainsKey(key+"-0")){
     Node3D model=b.Kind=="wood"?OrchardTree.Model(b.Id%5,3,0,v.F.Season,true,Valley.Variety(b)):Architecture.Model(b.Kind,variant);
     AddChild(model);int n=0;
     foreach(var piece in Pieces(model))if(piece.Mesh is ArrayMesh geo){string name=key+"-"+n++;Save(name,geo);}
     model.Free();
    }
    scenery.Add(new{key,x=b.X,z=b.Z,rotation=-b.Degrees*Math.PI/180,width=b.W,depth=b.D});
   }
   var actor=new Person();AddChild(actor);actor.Build(false,0);actor.Pose(.4f,0,"idle",0);
   var body=Pieces(actor).ToArray();
   for(int i=0;i<body.Length;i++)Save("body"+i,body[i].Mesh);
   foreach(string act in new[]{"idle","walk","hoe","sow","feed","carry","load"}){
    motion[act]=[];
    for(int i=0;i<20;i++){
     float u=i/20f;actor.Pose(.7f+u*(act=="idle"?3.24f:1),u*1.28f,act,u);
     motion[act].Add(body.Select(p=>Pose(p.GlobalTransform)).ToArray());
    }
   }
   string folder=System.Environment.GetEnvironmentVariable("LIVEOUT")!;
   var json=JsonSerializer.Serialize(new{parts,motion,scenery});
   System.IO.File.WriteAllText(folder+"/models.json",json);
   using(var zip=new GZipStream(System.IO.File.Create(folder+"/world.bin"),CompressionLevel.SmallestSize))zip.Write(buffer.GetBuffer(),0,(int)buffer.Length);
   GD.Print("World: ",parts.Count," meshes, ",body.Length," body parts, ",buffer.Length," bytes, ",scenery.Count," sites");
   GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}
 }
}
