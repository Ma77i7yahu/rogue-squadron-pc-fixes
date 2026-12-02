"""Widescreen terrain fix v3 (2026-11-26; v2 the same day was never released): caves/terrain_corners.s replaces the builder's bounding-box
loop at 4D57F1 and the version 1 corner clamp (hook 4D5723 -> cave 5BEFB4) is removed.

  build_terrain.py runs            print the new widescreen runs (offset, old, new) as hex
  build_terrain.py patchdata       rewrite PatchData.cs: "widescreen" = v2, old runs kept as "widescreen1"
  build_terrain.py exe <in> <out>  turn an exe with widescreen v1 into v2
"""
import os, re, struct, subprocess, sys, tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
BIN = r"G:\msys64\mingw64\bin"
BOX_OFF, BOX_LEN = 0x0D4BF1, 0xDA            # VA 4D57F1..4D58CA, builder bounding-box loop
HOOK_OFF = 0x0D4B23                          # VA 4D5723, v1 "call 5BEFB4 / nop" -> original fld [703FB4]
HOOK_ORIG = bytes.fromhex("d905b43f7000")
CAVE_OFF = 0x1BE3A0                          # VA 5BEFA0..5BEFFF, cave block of the widescreen option
CAVE_V1_FREE = (0x14, 0x50)                  # 5BEFB4..5BEFEF: v1 clamp code, now unused (zeros)
CONSTS = struct.pack("<4f", 61.0, 1.0, 0.0, 0.0)   # 5BEFF0: grid limit (cells), 1.0

def assemble():
    with tempfile.TemporaryDirectory() as tmp:
        obj, out = os.path.join(tmp, "t.o"), os.path.join(tmp, "t.bin")
        subprocess.check_call([os.path.join(BIN, "as"), "--32", "-o", obj, os.path.join(HERE, "caves", "terrain_corners.s")])
        subprocess.check_call([os.path.join(BIN, "objcopy"), "-O", "binary", "-j", ".text", obj, out])
        code = open(out, "rb").read()[:BOX_LEN]
    assert len(code) == BOX_LEN and code[-1] == 0xCC
    return code

def new_cave(v1):
    c = bytearray(v1)
    a, b = CAVE_V1_FREE
    c[a:b] = bytes(b - a)
    c[0x50:0x60] = CONSTS
    return bytes(c)

def convert(v1_runs, orig):
    """v1_runs: [(off, old, new)] of the v1 widescreen group -> v2 runs"""
    out = []
    for off, old, new in v1_runs:
        if off == HOOK_OFF:
            assert old == HOOK_ORIG
            continue                                  # hook removed: original bytes stay
        if off == CAVE_OFF:
            new = new_cave(new)
        out.append((off, old, new))
    out.append((BOX_OFF, orig[BOX_OFF:BOX_OFF + BOX_LEN], assemble()))
    return sorted(out)

def cs(b): return "new byte[]{" + ",".join("0x%02X" % x for x in b) + "}"

def load_patchdata():
    sys.path.insert(0, os.path.join(HERE, "v13pkg"))
    import pd
    g, order, secs = pd.load(os.path.join(HERE, "PatchData.cs"))
    return g

def main():
    orig = open(os.path.join(HERE, "v13pkg", "orig.exe"), "rb").read()
    mode = sys.argv[1]
    g = load_patchdata()
    v1 = g.get("widescreen1") or g["widescreen"]
    v2 = convert(v1, orig)
    for off, old, new in v2:
        assert orig[off:off + len(old)] == old, hex(off)
    if mode == "runs":
        for off, old, new in v2: print("%06X %s -> %s" % (off, old.hex(), new.hex()))
    elif mode == "patchdata":
        p = os.path.join(HERE, "PatchData.cs")
        t = open(p, encoding="utf-8", newline="").read()
        nl = "\r\n" if "\r\n" in t else "\n"
        refresh = "widescreen1" in t          # already split: only replace the current block
        m = re.search(r'        new Patch\("widescreen", new Run\[\]\{.*?\n        \}\),' + re.escape(nl), t, re.S)
        old_block = m.group(0)
        lines = ['        new Patch("widescreen", new Run[]{']
        for off, old, new in v2:
            lines.append("            new Run(0x%06X, %s, %s)," % (off, cs(old), cs(new)))
        lines.append("        }),")
        new_block = nl.join(lines) + nl
        if refresh:
            t = t.replace(old_block, new_block)
        else:
            legacy = old_block.replace('new Patch("widescreen",', 'new Patch("widescreen1",', 1)
            legacy = ("        // widescreen as in versions 1.0-1.4 (corner clamp cave at 5BEFB4); only read back, never applied" + nl + legacy)
            t = t.replace(old_block, new_block + legacy)
        open(p, "w", encoding="utf-8", newline="").write(t)
        print("PatchData.cs updated")
    elif mode == "exe":
        b = bytearray(open(sys.argv[2], "rb").read())
        for off, old, new in v1:
            assert b[off:off + len(new)] == new, "input exe lacks widescreen v1 at 0x%X" % off   # build from the 1.4 exe
        for off, old, new in v2:
            if off == BOX_OFF: assert b[off:off + len(old)] == old
            b[off:off + len(new)] = new
        b[HOOK_OFF:HOOK_OFF + 6] = HOOK_ORIG
        open(sys.argv[3], "wb").write(b)
        print("wrote", sys.argv[3])

if __name__ == "__main__":
    main()
