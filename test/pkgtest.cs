// pkgtest <installer> <folder> <step;step;...>  step = "ticks" (a+ b- ...) then "!" install, "R" restore, "?" show detected state. Uses the real form and buttons; messages go to the console.
using System; using System.IO; using System.Linq; using System.Reflection; using System.Windows.Forms; using System.Collections; using System.Collections.Generic; using System.Security.Cryptography;
class T { [STAThread] static int Main(string[] a) {
  var BF = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static;
  var ty = Assembly.LoadFrom(a[0]).GetType("InstallerForm"); var f = (Form)Activator.CreateInstance(ty, true);
  Func<string,object[],object> call = (n,p) => { try { return ty.GetMethods(BF).First(m => m.Name==n && m.GetParameters().Length==p.Length).Invoke(f,p); } catch (TargetInvocationException e) { throw e.InnerException; } };
  if (ty.GetField("Quiet",BF)!=null) ty.GetField("Quiet",BF).SetValue(null,(Action<string>)(s => Console.WriteLine("   [message] "+s.Replace("\r\n\r\n"," / ").Replace("\r\n"," "))));
  ty.GetField("cli",BF).SetValue(f,true); ((TextBox)ty.GetField("folder",BF).GetValue(f)).Text = a[1]; call("LoadFolder",new object[0]);
  Action show = () => { Console.WriteLine("   status: "+((Label)ty.GetField("status",BF).GetValue(f)).Text); var on=new List<string>(); foreach (var o in (IEnumerable)ty.GetField("options",BF).GetValue(f)) { var ot=o.GetType(); var c=(CheckBox)ot.GetField("Box").GetValue(o); on.Add(ot.GetField("Key").GetValue(o)+(c.Checked?"+":"-")+(c.Enabled?"":"(grey)")); } Console.WriteLine("   "+string.Join(" ",on)); };
  Action sum = () => { foreach (var n in new[]{"Rogue Squadron.EXE",@"DATA\OUT\DATA.DAT","Bundle.002"}) { string p=Path.Combine(a[1],n); if(File.Exists(p)) using(var m=MD5.Create()) using(var s=File.OpenRead(p)) Console.Write("   "+n+" "+BitConverter.ToString(m.ComputeHash(s)).Replace("-","").ToLower().Substring(0,8)); } Console.WriteLine("  files: "+string.Join(", ",Directory.GetFiles(a[1],"*",SearchOption.AllDirectories).Select(p=>p.Substring(a[1].Length+1)))); };
  foreach (var st in a[2].Split(';')) { Console.WriteLine("> "+st); var t=System.Diagnostics.Stopwatch.StartNew();
    foreach (var w in st.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)) {
      if (w=="!") { call("DoInstall",new object[0]); call("LoadFolder",new object[0]); sum(); }
      else if (w=="R") { call("DoRestore",new object[0]); call("LoadFolder",new object[0]); sum(); }
      else if (w=="?") show();
      else if (w=="W21") { var x=(byte[])call("Build",new object[]{new List<string>()}); File.Copy(a[1]+@"\Rogue Squadron.EXE",a[1]+@"\Rogue Squadron.original.EXE"); File.WriteAllBytes(a[1]+@"\Rogue Squadron.EXE",x); Console.WriteLine("   "+call("ApplyCorData",new object[]{a[1],true})); call("LoadFolder",new object[0]); sum(); }
      else if (w=="wait") System.Threading.Thread.Sleep(100);
      else { call("Set",new object[]{w.TrimEnd('+','-'),w.EndsWith("+")}); call("UpdateEnabled",new object[0]); } }
    Console.WriteLine("   ("+t.Elapsed.TotalSeconds.ToString("0.0")+" s)"); }
  return 0; } }
