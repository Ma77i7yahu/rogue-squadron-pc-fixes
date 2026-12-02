// 2026-12-03: builds widescreen + draw distance in the four section layouts (none / .conv / .t16 /
// .conv + .t16) with the CD installer (reflection) and writes them to <out dir>\layout_<c><t>.exe.
// Usage: ddlayout <cd installer> <folder with the original exe> <out dir>
using System; using System.IO; using System.Reflection; using System.Windows.Forms; using System.Collections.Generic;
class D { static void Main(string[] a) {
  var BF = BindingFlags.NonPublic | BindingFlags.Instance;
  var ty = Assembly.LoadFrom(a[0]).GetType("InstallerForm");
  var f = (Form)Activator.CreateInstance(ty, true);
  ((TextBox)ty.GetField("folder", BF).GetValue(f)).Text = a[1];
  ty.GetMethod("LoadFolder", BF).Invoke(f, null);
  Action<string, bool> set = (k, v) => ty.GetMethod("Set", BF).Invoke(f, new object[] { k, v });
  foreach (var k in new[] { "deadzone", "aimassist", "linear", "smallmoves", "ceiling", "gunsight", "hudnumbers", "bios" }) set(k, false);
  foreach (int c in new[] { 0, 1 }) foreach (int t in new[] { 0, 1 }) {
    set("widescreen", true); set("drawdist", true); set("convergence", c == 1); set("rlflight", false); set("t16", t == 1);
    ty.GetMethod("UpdateEnabled", BF).Invoke(f, null);
    var x = (byte[])ty.GetMethod("Build", BF).Invoke(f, new object[] { new List<string>() });
    string p = Path.Combine(a[2], "layout_" + c + t + ".exe");
    File.WriteAllBytes(p, x);
    Console.WriteLine(p + " " + x.Length);
  }
} }
