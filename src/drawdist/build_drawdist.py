"""Draw distance test v3, adaptive (2026-12-01).

  build_drawdist.py <terrain-v3 exe> <out.exe> [mult=1.5]

View distance 0x602710 (cells) is rebuilt every frame by 0x4D8AAF. After it computes the terrain LOD
radius 0x6528E4 (left at stock: scaling it overflowed a buffer in v1), the hook at 0x4D8B97 multiplies d
for the rest of the frame: renderer far value [ecx+0x28] (fog) and the terrain pyramid 0x602714.

v2 used a fixed x1.5. On Barkhesh the bigger pyramid no longer fit the 64-cell grid, so the terrain v3
guard shrank the terrain while fog stayed at x1.5 -> bare terrain edges against the sky.
v3: the terrain box loop (copy of parked terrain_corners.s, assembled with RSTORE) stores its headroom
ratio r = 61 / extent each frame. The draw distance cave keeps a factor s:
    s = clamp(s * r, 1/mult, 1);   d *= mult * s
so the next frame's terrain just fits the grid and fog follows it, never below stock.

Data/code in the free tail of .t16 (RWX, unreferenced past 0x800BAE): cave 0x800E00, data 0x800F00.
"""
import os, struct, subprocess, sys, tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
BIN = r"G:\msys64\mingw64\bin"
def fo(va):
    if va >= 0x800000: return va - 0x800000 + 0x261A00
    return va - 0x401000 + 0x400

HOOK, HOOK_ORIG = 0x4D8B97, bytes.fromhex("d90510276000")     # fld [602710]
BOX, BOX_LEN = 0x4D57F1, 0xDA
CAVE, DATA = 0x800E00, 0x800F00
S, R, MULT, SMIN = DATA, DATA + 4, DATA + 8, DATA + 12
ONE = 0x5BEFF4                                                # 1.0 (terrain v3 consts)

def assemble_box():
    with tempfile.TemporaryDirectory() as tmp:
        obj, out = os.path.join(tmp, "t.o"), os.path.join(tmp, "t.bin")
        subprocess.check_call([os.path.join(BIN, "as"), "--32", "--defsym", "RSTORE=0x%X" % R,
                               "-o", obj, os.path.join(HERE, "terrain_corners.s")])
        subprocess.check_call([os.path.join(BIN, "objcopy"), "-O", "binary", "-j", ".text", obj, out])
        code = open(out, "rb").read()[:BOX_LEN]
    assert len(code) == BOX_LEN and code[-1] == 0xCC
    return code

def m(op, addr): return op + struct.pack("<I", addr)

def main():
    src, dst = sys.argv[1], sys.argv[2]
    mult = float(sys.argv[3]) if len(sys.argv) > 3 else 1.5
    b = bytearray(open(src, "rb").read())
    assert b[fo(HOOK):fo(HOOK) + 6] == HOOK_ORIG, "hook site changed"
    assert b[fo(0x5BEFF0):fo(0x5BEFF0) + 8] == struct.pack("<2f", 61.0, 1.0), "input lacks terrain v3"
    assert b.find(b".t16") > 0 and not any(b[fo(0x800C00):fo(0x801000)]), ".t16 tail not free"
    cave = b"".join([
        m(b"\xf3\x0f\x10\x05", S),          # movss xmm0,[s]
        m(b"\xf3\x0f\x59\x05", R),          # mulss xmm0,[r]
        m(b"\xf3\x0f\x5d\x05", ONE),        # minss xmm0,[1.0]
        m(b"\xf3\x0f\x5f\x05", SMIN),       # maxss xmm0,[1/mult]
        m(b"\xf3\x0f\x11\x05", S),          # movss [s],xmm0
        m(b"\xd9\x05", 0x602710),           # fld  [602710]
        m(b"\xd8\x0d", MULT),               # fmul [mult]
        m(b"\xd8\x0d", S),                  # fmul [s]
        m(b"\xd9\x15", 0x602710),           # fst  [602710]  (st0 stays for the caller)
        b"\xc3"])
    b[fo(CAVE):fo(CAVE) + len(cave)] = cave
    b[fo(DATA):fo(DATA) + 16] = struct.pack("<4f", 1.0, 1.0, mult, 1.0 / mult)
    box = assemble_box()
    old = bytes(b[fo(BOX):fo(BOX) + BOX_LEN])
    assert old[:0x30] == box[:0x30], "terrain box loop is not v3"
    b[fo(BOX):fo(BOX) + BOX_LEN] = box
    b[fo(HOOK):fo(HOOK) + 6] = b"\xe8" + struct.pack("<i", CAVE - (HOOK + 5)) + b"\x90"
    open(dst, "wb").write(b)
    print("wrote", dst, "mult", mult)

if __name__ == "__main__":
    main()
