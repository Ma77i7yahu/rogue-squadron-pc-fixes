// Runs "<installer> /corellia [mode]" in <folder> (the installer must sit in that folder, as with
// "Switch Corellia sky.cmd"), clicks OK on its message box and prints the box text plus the MD5s of
// Rogue Squadron.EXE and DATA\OUT\DATA.DAT afterwards.
// Usage: clitest <folder> <installer file name> [mode]
using System; using System.Diagnostics; using System.IO; using System.Runtime.InteropServices; using System.Text; using System.Threading;
using System.Security.Cryptography;
class C {
  delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc f, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr p, EnumProc f, IntPtr l);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  static string Md5(string p) { using (var m = MD5.Create()) return BitConverter.ToString(m.ComputeHash(File.ReadAllBytes(p))).Replace("-", "").ToLower(); }
  static void Main(string[] a) {
    var psi = new ProcessStartInfo(Path.Combine(a[0], a[1]), "/corellia" + (a.Length > 2 ? " " + a[2] : "")) { WorkingDirectory = a[0], UseShellExecute = false };
    var p = Process.Start(psi); string text = null;
    for (int t = 0; t < 600 && !p.HasExited; t++) {
      Thread.Sleep(100);
      EnumWindows((h, l) => {
        uint pid; GetWindowThreadProcessId(h, out pid);
        var cls = new StringBuilder(64); GetClassName(h, cls, 64);
        if (pid != p.Id || cls.ToString() != "#32770" || !IsWindowVisible(h)) return true;
        var sb = new StringBuilder();
        EnumChildWindows(h, (c, l2) => { var cc = new StringBuilder(64); GetClassName(c, cc, 64);
          if (cc.ToString() == "Static") { var s = new StringBuilder(4096); GetWindowText(c, s, 4096); sb.Append(s); } return true; }, IntPtr.Zero);
        text = sb.ToString();
        SendMessage(h, 0x0111, (IntPtr)1, IntPtr.Zero);   // WM_COMMAND IDOK
        return false;
      }, IntPtr.Zero);
    }
    p.WaitForExit(10000);
    Console.WriteLine("box: " + (text ?? "(none)").Replace("\r\n", " / "));
    Console.WriteLine("exe  " + Md5(Path.Combine(a[0], "Rogue Squadron.EXE")));
    Console.WriteLine("data " + Md5(Path.Combine(a[0], @"DATA\OUT\DATA.DAT")));
  }
}
