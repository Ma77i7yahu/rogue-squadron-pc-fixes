"""Adds the "drawdist" option data to PatchData.cs (2026-12-03).

  gen_drawdist.py <original exe> <v1.5 exe of the same install> <dd-v13 exe> <PatchData.cs>

dd-v13 = the confirmed draw distance build (v7 caves + terrain pieces x5 + spawn range x1.5) on top of
the user's v1.5 install. Its changes outside the .t16 section are taken relative to original + the
"widescreen" group (verified: every changed byte there equals original + widescreen in the v1.5 exe,
and no other group touches them), so the installer applies "drawdist" right after "widescreen" with
the old-byte checks matching widescreen's output (it rewrites 3 widescreen runs: the terrain hook at
0x4D5723, the terrain cave at 0x5BEFB4 and the terrain piece table x2 -> x5).

The code caves live at VA 0x800C00..0x800FFF (absolute addresses inside them), emitted as
DrawDistCave. The installer puts them there in every section layout (Installer.AddDrawDist).
"""
import re, struct, sys

TEXT_END = 0x261A00          # file offset where the appended sections start in the v1.5 + T-16 layout
CAVE_VA, CAVE_LEN = 0x800C00, 0x400
CAVE_FO = CAVE_VA - 0x800000 + 0x261A00

def load_groups(src):
    groups = {}
    for m in re.finditer(r'new Patch\("(\w+)", new Run\[\]\{(.*?)\n        \}\)', src, re.S):
        runs = []
        for r in re.finditer(r'new Run\((0x[0-9A-Fa-f]+), new byte\[\]\{([^}]*)\}, new byte\[\]\{([^}]*)\}\)', m.group(2)):
            bb = lambda t: bytes(int(x, 16) for x in t.split(",") if x.strip())
            runs.append((int(r.group(1), 16), bb(r.group(2)), bb(r.group(3))))
        groups[m.group(1)] = runs
    return groups

def va(o):
    if o >= 0x1E6800: return o - 0x1E6800 + 0x5E8000
    if o >= 0x1BE400: return o - 0x1BE400 + 0x5BF000
    return o - 0x400 + 0x401000

def hexs(b): return ",".join("0x%02X" % c for c in b)

NOTES = {
    0x4716C7: "object draw callers of the view test 0x569100 -> 0x800F40 (long range)",
    0x4717B4: "object draw call -> 0x800F40", 0x471807: "object draw call -> 0x800F40", 0x4719BB: "object draw call -> 0x800F40",
    0x471A43: "object draw call -> 0x800F40", 0x473C28: "object draw call -> 0x800F40",
    0x480FCA: "render list callback -> 0x800F40", 0x484172: "render list callback -> 0x800F40", 0x484B83: "render list callback -> 0x800F40",
    0x48545C: "render list callback -> 0x800F40", 0x4875BF: "render list callback -> 0x800F40", 0x4C2EF7: "render list callback -> 0x800F40",
    0x4C342F: "render list callback -> 0x800F40", 0x4C381E: "render list callback -> 0x800F40", 0x4C5E9C: "render list callback -> 0x800F40",
    0x4CDDC2: "sky layer draw -> 0x800F40", 0x5BEFF2: "constants at 0x5BEFF0: 61.0 (grid cells) and 1.0 for the grid fit (were the clamp's 30.5, 1e30, 30.5, 1e30)",
    0x4D5723: "terrain corners: cutscene -> stock clamp cave 0x800C00 (replaces widescreen's call 0x5BEFB4)",
    0x4D57F1: "terrain bbox loop: jmp dispatcher 0x800D30 (cutscene: stock loop copy at 0x800C50, else the grid-fitted loop inline from 0x4D57F9)",
    0x4D8B97: "after the view distance is set: call 0x800E00 (d *= 1.5 * grid fit s, stock in cutscenes)",
    0x4D8BBB: "exit: jmp 0x800E60 (save scaled and stock far for the view test)",
    0x569100: "view test entry -> 0x800EE0 (stock far unless called through 0x800F40)",
    0x5691B0: "far compare -> 0x800F60",
    0x5693AE: "far compare -> 0x800F60",
    0x5BEFB4: "widescreen's corner clamp cave cleared (moved to 0x800C00, still used in cutscenes)",
    0x4CBBD5: "level object spawn box: float in mov [ebp-0Ch],imm at 0x4CBBD2, 10.0 -> 15.0 cells",
    0x5C1488: "level object spawn radius^2 float at 0x5C1488: 144 -> 324 (12 -> 18 cells)",
    0x5EDF68: "terrain pieces per frame: widescreen's x2 -> x5",
}

def main():
    orig, v15, v13, pdpath = sys.argv[1:5]
    o = bytearray(open(orig, "rb").read())
    p = open(v15, "rb").read()
    d = open(v13, "rb").read()
    src = open(pdpath, encoding="utf-8-sig").read()
    assert '"drawdist"' not in src, "PatchData.cs already has drawdist"
    groups = load_groups(src)
    for off, old, new in groups["widescreen"]:
        assert o[off:off + len(old)] == old
        o[off:off + len(new)] = new
    diff = [i for i in range(min(TEXT_END, len(o))) if p[i] != d[i]]
    assert all(p[i] == o[i] for i in diff), "v1.5 exe differs from original + widescreen under drawdist"
    # merge into runs (gaps of up to 4 equal bytes are carried inside the run)
    runs, i = [], 0
    while i < len(diff):
        s = e = diff[i]
        while i + 1 < len(diff) and diff[i + 1] - e <= 5:
            i += 1; e = diff[i]
        runs.append((s, e + 1)); i += 1
    for name, rr in groups.items():
        if name == "widescreen": continue
        for off, old, new in rr:
            for s, e in runs:
                assert off + max(len(old), len(new)) <= s or off >= e, "drawdist overlaps %s at %X" % (name, off)
    lines = ['        new Patch("drawdist", new Run[]{   // draw distance x1.5 (needs widescreen; caves in DrawDistCave)']
    for s, e in runs:
        v = va(s)
        note = next((t for k, t in NOTES.items() if v - 2 <= k < v + (e - s)), "")
        lines.append("            new Run(0x%06X, new byte[]{%s}, new byte[]{%s}),%s" %
                     (s, hexs(o[s:e]), hexs(d[s:e]), ("   // VA %06X %s" % (v, note)).rstrip()))
    lines.append("        }),")
    cave = d[CAVE_FO:CAVE_FO + CAVE_LEN]
    assert any(cave)
    anchor = "    };\n    // T-16 section data"
    assert anchor in src
    src = src.replace(anchor, "\n".join(lines) + "\n" + anchor)
    tail = ("    // draw distance code caves, always at VA 0x800C00..0x800FFF (free tail of the T-16 section, or the\n"
            "    // installer's own \".dd\" section when there is no T-16 section at VA 0x800000)\n"
            "    public const int DrawDistCaveVa = 0x%X;\n"
            "    public static readonly byte[] DrawDistCave = new byte[]{%s};\n}\n" % (CAVE_VA, hexs(cave)))
    assert src.rstrip().endswith("}")
    src = src.rstrip()[:-1] + tail
    open(pdpath, "w", encoding="utf-8", newline="\n").write(src)
    print("drawdist: %d runs, %d bytes; cave %d bytes" % (len(runs), sum(e - s for s, e in runs), len(cave)))

if __name__ == "__main__":
    main()
