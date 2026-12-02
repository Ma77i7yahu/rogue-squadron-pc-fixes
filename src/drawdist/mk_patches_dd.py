"""Appends the [drawdist] listing to dist\\PATCHES.txt (and the Steam/GOG copies) - 2026-12-03.

  mk_patches_dd.py <PatchData.cs> <PATCHES.txt> [more PATCHES.txt ...]
"""
import re, struct, sys
import capstone

sys.path.insert(0, __file__.rsplit("\\", 1)[0].rsplit("/", 1)[0])
from gen_drawdist import load_groups, NOTES, va

MD = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
DATA_RUNS = {0x1BE3F2: "note", 0x1C088A: "note", 0x0CAFD7: "note", 0x1BE3B4: "note", 0x1EC768: "u16"}
CAVE_DATA = [(0x800DF0, 0x800E00, "clamp constants: 30.5, 1e30, 30.5, 1e30"),
             (0x800F00, 0x800F40, "data: +00 grid fit s, +04 grid ratio r, +08 mult 1.5, +0C 1/mult, +10 saved d, "
                                  "+14 scaled far, +18 stock far, +1C view test flag")]

def dis(code, at, indent="        "):
    out = []
    for i in MD.disasm(code, at):
        out.append("%s%08X  %-24s %s %s" % (indent, i.address, i.bytes.hex(), i.mnemonic, i.op_str))
    return out

def hexs(b, n=24):
    return b.hex() if len(b) <= n else b[:n].hex() + "...(%d bytes)" % len(b)

def section(o):
    if o >= 0x1E6800: return ".data"
    if o >= 0x1BE400: return ".rdata" if o >= 0x1BEC00 else ".text"
    return ".text"

def main():
    src = open(sys.argv[1], encoding="utf-8").read()
    runs = load_groups(src)["drawdist"]
    cave = bytes(int(x, 16) for x in re.search(r"DrawDistCave = new byte\[\]\{([^}]*)\}", src).group(1).split(","))
    L = ["", "=" * 78,
         "[drawdist] Draw distance x1.5 (needs widescreen; applied after it)  (%d changes + code caves)" % len(runs),
         "=" * 78,
         "  The old bytes are widescreen's output: this rewrites widescreen's terrain hook (004D5723), its terrain",
         "  cave (005BEFB4) and its terrain piece table (x2 -> x5). The caves below use absolute addresses at",
         "  VA 00800C00-00800FFF: the free tail of .t16 with laser convergence + T-16, otherwise a '.dd' section",
         "  the installer appends (RVA 0x400000 after .conv or a .t16 at 0x3FF000, or RVA 0x3FF000 with 2 pages)."]
    for off, old, new in runs:
        v = va(off)
        sec = ".text" if off < 0x1BE400 or (0x1BE400 <= off < 0x1BE400 + 0x800 and v < 0x5BF000) else (".rdata" if off < 0x1E6800 else ".data")
        L.append("  off %06X  (VA %08X %s)  %s -> %s" % (off, v, sec, hexs(old), hexs(new)))
        note = next((t for k, t in NOTES.items() if v - 2 <= k < v + len(new)), "")
        if note: L.append("        ; " + note)
        kind = DATA_RUNS.get(off)
        if kind == "u16":
            L.append("        ; " + ", ".join(str(x) for x in struct.unpack("<%dH" % (len(old) // 2), old)) + " ->")
            L.append("        ; " + ", ".join(str(x) for x in struct.unpack("<%dH" % (len(new) // 2), new)))
        elif kind == "note":
            pass
        elif sec == ".text" and len(new) == 3:
            # the low three bytes of a call's rel32 (high byte 00 unchanged): call at v-1
            t = lambda b: (v - 1) + 5 + struct.unpack("<i", b + bytes(1))[0]
            L.append("        %08X  call 0x%X -> call 0x%X" % (v - 1, t(old), t(new)))
        elif sec == ".text" and len(new) >= 5:
            L += dis(new, v)
    L += ["", "[drawdist caves] VA 00800C00-00800FFF (%d bytes)" % len(cave)]
    data = {a: (e, t) for a, e, t in CAVE_DATA}
    a = 0x800C00
    end = 0x800C00 + len(cave)
    while a < end:
        if a in data:
            e, t = data[a]
            L.append("        ; %08X-%08X %s" % (a, e - 1, t))
            blk = cave[a - 0x800C00:e - 0x800C00]
            L.append("        %08X  %s" % (a, " ".join("%g" % x for x in struct.unpack("<%df" % (len(blk) // 4), blk)) if a == 0x800DF0 else blk.hex()))
            a = e; continue
        # code span up to the next data block or zero gap of 8+
        nxt = min([d for d in data if d > a] + [end])
        b = cave[a - 0x800C00:nxt - 0x800C00]
        k = len(b)
        z = b.find(bytes(8))
        if z == 0:
            j = 0
            while j < len(b) and b[j] == 0: j += 1
            a += j; continue
        if z > 0: k = z
        L += dis(b[:k], a)
        a += k
    text = "\n".join(L) + "\n"
    for p in sys.argv[2:]:
        s = open(p, encoding="ascii").read()
        assert "[drawdist]" not in s, p
        crlf = "\r\n" in s
        open(p, "w", encoding="ascii", newline="").write(s.rstrip("\r\n") + "\n" + (text.replace("\n", "\r\n") if crlf else text) if not crlf else
                                                          s.rstrip("\r\n") + "\r\n" + text.replace("\n", "\r\n"))
        print("appended to", p)

if __name__ == "__main__":
    main()
