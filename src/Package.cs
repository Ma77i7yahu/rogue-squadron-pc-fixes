// The "complete package" of 3.0: turns the original exe into the package exe (Exe.bin, embedded) and rebuilds DATA.DAT from the
// player's own file plus the .pak files next to the installer. The .pak files hold only the differences (gen: E:\Dev\RSPublic\tools).
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// LZMA ("alone" format) decoder, written as a pull reader so a file of any size needs only the 16 MB window.
class LzmaReader {
    readonly Stream s; readonly byte[] inb = new byte[1 << 16]; int ip, il;
    readonly byte[] win; int wp, avail, rd; long left;
    uint range = 0xFFFFFFFF, code;
    readonly int lc, lpMask, pbMask;
    int state, rep0, rep1, rep2, rep3;
    int pendLen;
    readonly ushort[] lit, isMatch = P(192), isRep = P(12), isRepG0 = P(12), isRepG1 = P(12), isRepG2 = P(12), isRep0Long = P(192);
    readonly ushort[] posSlot = P(256), posSpec = P(128), align = P(16);
    readonly Len len = new Len(), repLen = new Len();
    class Len { public ushort[] c = P(2), low = P(128), mid = P(128), high = P(256); }
    static ushort[] P(int n) { var a = new ushort[n]; for (int i = 0; i < n; i++) a[i] = 1024; return a; }
    public LzmaReader(Stream src) {
        s = src;
        int d = In(); lc = d % 9; d /= 9; int lp = d % 5, pb = d / 5; lpMask = (1 << lp) - 1; pbMask = (1 << pb) - 1;
        uint dict = 0; for (int i = 0; i < 4; i++) dict |= (uint)In() << (8 * i);
        ulong size = 0; for (int i = 0; i < 8; i++) size |= (ulong)In() << (8 * i);
        left = size == ulong.MaxValue ? long.MaxValue : (long)size;
        int w = 1; while (w < dict) w <<= 1; win = new byte[Math.Max(w, 1 << 16)];
        lit = P(0x300 << (lc + lp));
        if (In() != 0) throw new InvalidDataException("bad LZMA start");
        for (int i = 0; i < 4; i++) code = code << 8 | (uint)In();
    }
    int In() {
        if (ip == il) { il = s.Read(inb, 0, inb.Length); ip = 0; if (il <= 0) throw new EndOfStreamException("The package file is cut short."); }
        return inb[ip++];
    }
    int Bit(ushort[] p, int i) {
        uint b = (range >> 11) * p[i]; int r;
        if (code < b) { range = b; p[i] += (ushort)((2048 - p[i]) >> 5); r = 0; }
        else { range -= b; code -= b; p[i] -= (ushort)(p[i] >> 5); r = 1; }
        if (range < 1 << 24) { range <<= 8; code = code << 8 | (uint)In(); }
        return r;
    }
    int Direct(int n) {
        int r = 0;
        while (n-- > 0) {
            range >>= 1; uint t = (code - range) >> 31; code -= range & (t - 1); r = r << 1 | (int)(1 - t);
            if (range < 1 << 24) { range <<= 8; code = code << 8 | (uint)In(); }
        }
        return r;
    }
    int Tree(ushort[] p, int o, int bits) { int m = 1; for (int i = 0; i < bits; i++) m = m << 1 | Bit(p, o + m); return m - (1 << bits); }
    int Rev(ushort[] p, int o, int bits) { int m = 1, r = 0; for (int i = 0; i < bits; i++) { int b = Bit(p, o + m); m = m << 1 | b; r |= b << i; } return r; }
    int Length(Len l, int ps) {
        if (Bit(l.c, 0) == 0) return 2 + Tree(l.low, ps << 3, 3);
        if (Bit(l.c, 1) == 0) return 10 + Tree(l.mid, ps << 3, 3);
        return 18 + Tree(l.high, 0, 8);
    }
    void Put(byte b) { win[wp] = b; wp = wp + 1 & win.Length - 1; avail++; left--; }
    long total;
    // decode until at least half the window is waiting or the stream ends
    void Fill() {
        int mask = win.Length - 1, want = win.Length >> 2;
        while (avail < want && left > 0) {
            if (pendLen > 0) { while (pendLen > 0 && left > 0) { Put(win[wp - rep0 - 1 & mask]); total++; pendLen--; } continue; }
            int ps = (int)total & pbMask;
            if (Bit(isMatch, (state << 4) + ps) == 0) {
                int prev = total > 0 ? win[wp - 1 & mask] : 0;
                int o = 0x300 * ((((int)total & lpMask) << lc) + (prev >> (8 - lc))), sym = 1;
                if (state >= 7) {
                    int mb = win[wp - rep0 - 1 & mask];
                    do { int b = mb >> 7 & 1; mb <<= 1; int bit = Bit(lit, o + ((1 + b) << 8) + sym); sym = sym << 1 | bit; if (b != bit) break; } while (sym < 256);
                }
                while (sym < 256) sym = sym << 1 | Bit(lit, o + sym);
                Put((byte)sym); total++;
                state = state < 4 ? 0 : state < 10 ? state - 3 : state - 6;
                continue;
            }
            int n;
            if (Bit(isRep, state) != 0) {
                if (Bit(isRepG0, state) == 0) {
                    if (Bit(isRep0Long, (state << 4) + ps) == 0) { state = state < 7 ? 9 : 11; Put(win[wp - rep0 - 1 & mask]); total++; continue; }
                } else {
                    int d;
                    if (Bit(isRepG1, state) == 0) d = rep1;
                    else { if (Bit(isRepG2, state) == 0) d = rep2; else { d = rep3; rep3 = rep2; } rep2 = rep1; }
                    rep1 = rep0; rep0 = d;
                }
                n = Length(repLen, ps); state = state < 7 ? 8 : 11;
            } else {
                rep3 = rep2; rep2 = rep1; rep1 = rep0;
                n = Length(len, ps); state = state < 7 ? 7 : 10;
                int slot = Tree(posSlot, Math.Min(n - 2, 3) << 6, 6);
                if (slot < 4) rep0 = slot;
                else {
                    int nb = (slot >> 1) - 1; rep0 = (2 | slot & 1) << nb;
                    if (slot < 14) rep0 += Rev(posSpec, rep0 - slot, nb);
                    else rep0 += (Direct(nb - 4) << 4) + Rev(align, 0, 4);
                }
                if (rep0 == -1) { left = 0; break; }
            }
            if (rep0 >= total || rep0 >= win.Length) throw new InvalidDataException("The package file is damaged.");
            pendLen = n;
        }
    }
    public int Read(byte[] b, int o, int n) {
        int done = 0;
        while (done < n) {
            if (avail == 0) { Fill(); if (avail == 0) break; }
            int m = Math.Min(Math.Min(n - done, avail), win.Length - rd);
            Buffer.BlockCopy(win, rd, b, o + done, m); rd = rd + m & win.Length - 1; avail -= m; done += m;
        }
        return done;
    }
}

static class Package {
    public const string MainPak = "RogueSquadronPackage.pak", HdPak = "RogueSquadronHDTextures.pak";
    public class Toggle { public string Key; public Run[] Runs; }   // Old = switched off, New = on (as in the package exe)
    static Run[] main, d3d; static byte[] tail; static List<Toggle> toggles; static int origLen;
    static Run[] ReadRuns(BinaryReader r) {
        var a = new Run[r.ReadInt32()];
        for (int i = 0; i < a.Length; i++) { int o = r.ReadInt32(), n = r.ReadUInt16(); a[i] = new Run(o, r.ReadBytes(n), r.ReadBytes(n)); }
        return a;
    }
    static void Load() {
        if (main != null) return;
        using (var s = typeof(Package).Assembly.GetManifestResourceStream("Exe.bin")) using (var r = new BinaryReader(s)) {
            if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "RSX1") throw new InvalidDataException("package exe data");
            origLen = r.ReadInt32(); var m = ReadRuns(r); tail = r.ReadBytes(r.ReadInt32()); d3d = ReadRuns(r);
            toggles = new List<Toggle>(); int n = r.ReadInt32();
            for (int i = 0; i < n; i++) {
                string k = Encoding.ASCII.GetString(r.ReadBytes(r.ReadByte())); var q = ReadRuns(r);   // file order: ON bytes, OFF bytes
                for (int j = 0; j < q.Length; j++) q[j] = new Run(q[j].Offset, q[j].New, q[j].Old);
                toggles.Add(new Toggle { Key = k, Runs = q });
            }
            main = m;
        }
    }
    static void Put(byte[] b, Run[] runs, bool nw, string what) {
        foreach (var r in runs) {
            byte[] from = nw ? r.Old : r.New, to = nw ? r.New : r.Old;
            for (int i = 0; i < from.Length; i++) if (b[r.Offset + i] != from[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for " + what);
            Buffer.BlockCopy(to, 0, b, r.Offset, to.Length);
        }
    }
    public static byte[] BuildExe(byte[] orig, Func<string, bool> on, bool glide, int button, int w, int h) {
        Load();
        if (orig.Length != origLen) throw new InvalidOperationException("The original exe has an unexpected size.");
        var b = new byte[origLen + tail.Length];
        Buffer.BlockCopy(orig, 0, b, 0, origLen); Buffer.BlockCopy(tail, 0, b, origLen, tail.Length);
        Put(b, main, true, "the package");
        foreach (var t in toggles) if (!on(t.Key)) Put(b, t.Runs, false, t.Key);
        if (glide) Put(b, InstallerForm.FilmFix.Runs, true, "the Glide film fix");
        else {
            Put(b, d3d, true, "Direct3D");
            Buffer.BlockCopy(BitConverter.GetBytes(w), 0, b, PatchData.ResolutionOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(h), 0, b, PatchData.ResolutionOffset + 4, 4);
        }
        Buffer.BlockCopy(BitConverter.GetBytes(1 << (button - 1)), 0, b, PatchData.RlButtonOffset, 4);
        return b;
    }
    // Is this exe the package? If so, which switches are on. The bomb camera code near the end is unique to it.
    public static Dictionary<string, bool> Detect(byte[] exe) {
        Load();
        if (exe.Length != origLen + tail.Length) return null;
        int same = 0; for (int i = tail.Length - 0x2000; i < tail.Length; i++) if (exe[origLen + i] == tail[i]) same++;
        if (same < 0x1F00) return null;
        var d = new Dictionary<string, bool>();
        foreach (var t in toggles) d[t.Key] = new Patch(t.Key, t.Runs).IsIn(exe);
        return d;
    }

    // ---- game data ----
    public class Pak {
        public string Path; public long SrcLen, DstLen, RawLen, ZLen; public string SrcMd5, DstMd5; public const int Head = 68;
        public Pak(string p) {
            Path = p;
            using (var r = new BinaryReader(File.OpenRead(p))) {
                if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "RSD1") throw new InvalidDataException("\"" + System.IO.Path.GetFileName(p) + "\" isn't a package file.");
                SrcLen = r.ReadInt64(); SrcMd5 = Hex(r.ReadBytes(16)); DstLen = r.ReadInt64(); DstMd5 = Hex(r.ReadBytes(16)); RawLen = r.ReadInt64(); ZLen = r.ReadInt64();
                if (r.BaseStream.Length != Head + ZLen) throw new InvalidDataException("\"" + System.IO.Path.GetFileName(p) + "\" is incomplete. Download it again.");
            }
        }
    }
    static string Hex(byte[] b) { return BitConverter.ToString(b).Replace("-", "").ToLowerInvariant(); }
    public static string FileMd5(string p) {
        using (var m = MD5.Create()) using (var f = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan)) return Hex(m.ComputeHash(f));
    }
    // Mos Eisley's shaded sand, a little warmer (3.0.5; src\sandtint). Level 0's light record in the package's DATA.DAT, the same place with and without
    // the HD textures: ambient 70,78,106 -> 81,78,95 and sun 250,198,150 -> 239,198,161. The sum is the same, so fully lit sand keeps its colour.
    // Written after the .pak has been applied and checked, so the .pak files are still the 3.0 ones.
    const int SandAt = 0xFFE728;
    static readonly byte[] SandOld = Bytes("47000000464e6a00ffffff0000007a430000464300001643"), SandNew = Bytes("47000000514e5f00ffffff0000006f430000464300002143");
    static byte[] Bytes(string h) { var b = new byte[h.Length / 2]; for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(h.Substring(2 * i, 2), 16); return b; }
    static bool SandIs(string p, byte[] want) {
        var b = new byte[want.Length];
        using (var f = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.Read)) { f.Position = SandAt; if (f.Read(b, 0, b.Length) != b.Length) return false; }
        for (int i = 0; i < b.Length; i++) if (b[i] != want[i]) return false;
        return true;
    }
    public static void TintSand(string p) {
        if (!SandIs(p, SandOld)) throw new InvalidDataException("The finished game data didn't match (Mos Eisley's light).");
        using (var f = new FileStream(p, FileMode.Open, FileAccess.Write, FileShare.None)) { f.Position = SandAt; f.Write(SandNew, 0, SandNew.Length); }
        if (!SandIs(p, SandNew)) throw new IOException("The game data couldn't be written.");
    }
    // Is p this .pak's result with the sand change in it, and nothing else different?
    public static bool IsFinished(string p, Pak k) {
        if (new FileInfo(p).Length != k.DstLen || !SandIs(p, SandNew)) return false;
        using (var m = MD5.Create()) using (var f = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan)) {
            var b = new byte[1 << 20]; long at = 0; int g;
            while ((g = f.Read(b, 0, b.Length)) > 0) {
                for (int i = 0; i < SandOld.Length; i++) { long o = SandAt + i - at; if (o >= 0 && o < g) b[o] = SandOld[i]; }
                m.TransformBlock(b, 0, g, null, 0); at += g;
            }
            m.TransformFinalBlock(b, 0, 0); return Hex(m.Hash) == k.DstMd5;
        }
    }
    // Rebuilds dst from src + pak and checks the finished file; a wrong result is deleted.
    public static void Apply(Pak k, string src, string dst, Action<double> progress) {
        bool ok = false;
        try {
            using (var m = MD5.Create())
            using (var fs = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16))
            using (var fp = new FileStream(k.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan))
            using (var fo = new FileStream(dst, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20)) {
                if (fs.Length != k.SrcLen) throw new InvalidDataException("The game data file has an unexpected size.");
                fp.Position = Pak.Head; var z = new LzmaReader(fp); var h = new byte[9]; var buf = new byte[1 << 18]; long done = 0, next = 0;
                while (true) {
                    if (z.Read(h, 0, 1) != 1) throw new EndOfStreamException("The package file is cut short.");
                    if (h[0] == 0) break;
                    int extra = h[0] == 1 ? 8 : 4; if (h[0] > 2 || z.Read(h, 1, extra) != extra) throw new InvalidDataException("The package file is damaged.");
                    long n = BitConverter.ToUInt32(h, h[0] == 1 ? 5 : 1);
                    if (h[0] == 1) fs.Position = BitConverter.ToUInt32(h, 1);
                    while (n > 0) {
                        int c = (int)Math.Min(n, buf.Length), g = h[0] == 1 ? fs.Read(buf, 0, c) : z.Read(buf, 0, c);
                        if (g <= 0) throw new EndOfStreamException("The package file is damaged.");
                        fo.Write(buf, 0, g); m.TransformBlock(buf, 0, g, null, 0); n -= g; done += g;
                        if (progress != null && done >= next) { progress((double)done / k.DstLen); next = done + k.DstLen / 200; }
                    }
                }
                m.TransformFinalBlock(buf, 0, 0);
                if (done != k.DstLen || Hex(m.Hash) != k.DstMd5) throw new InvalidDataException("The finished game data didn't match (different version of the game data, or a damaged download).");
            }
            ok = true;
        } finally { if (!ok) try { File.Delete(dst); } catch { } }
    }
}
