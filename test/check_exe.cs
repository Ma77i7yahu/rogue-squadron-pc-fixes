// every on/off combination of the package switches (plus Glide / Direct3D and all three base exes): builds, is recognised again exactly, and with everything as in the confirmed exe gives that exe
using System; using System.IO; using System.Linq; using System.Reflection; using System.Collections.Generic;
class C { static void Main(string[] a) {
  var P=Assembly.LoadFrom(a[0]).GetType("Package"); var BF=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic; var B=P.GetMethod("BuildExe",BF); var D=P.GetMethod("Detect",BF);
  string[] k={"xwacockpit","steering","scopes","targeting","sunshadow","tiepilots","falconaim","repair","nonah","failselect","onelife","ceiling","probedroids","barkbombers","camshake"}; var want=File.ReadAllBytes(a[1]); int n=0,bad=0;
  var bases=a.Skip(2).Select(File.ReadAllBytes).ToArray();
  for(int m=0;m<1<<k.Length;m++) foreach(bool g in new[]{true,false}) { int bi=(m+(g?1:0))%bases.Length; if(m==(1<<k.Length)-1) bi=0;
    Func<string,bool> on=s=>s=="bios"||s=="probeline"||(m>>Array.IndexOf(k,s)&1)==1; var x=(byte[])B.Invoke(null,new object[]{bases[bi],on,g,9,1920,1080}); var d=(Dictionary<string,bool>)D.Invoke(null,new object[]{x}); n++;
    if(d==null||k.Any(s=>d[s]!=on(s))) { bad++; if(bad<4) Console.WriteLine("not recognised "+m+" "+g); }
    if(m==(1<<k.Length)-1&&g) Console.WriteLine("all on + Glide = confirmed exe: "+x.SequenceEqual(want)); }
  Console.WriteLine(n+" combinations, "+bad+" wrong"); } }
