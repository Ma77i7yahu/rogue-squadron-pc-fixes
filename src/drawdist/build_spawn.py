"""Draw distance v13 (2026-12-03): level objects (Corellia buildings etc.) spawn at the pushed-out range.

  build_spawn.py <dd-v9 exe> <out.exe> [mult]

Found with the v12 diagnostic (no far cull at draw time and buildings still popped): buildings are not
culled, they are CREATED late. Level entities sit in a spawn grid (cells of 4.0 units, [0x5C147C];
origin 0x704044/0x704048, size 0x704054 x 0x704058, cell heads 0x70405C, 12-byte entries in 0x703F8C:
+4 state 3 = waiting, +8 entity record). Every frame 0x429F13 calls 0x4CBBCC with the player position
[0x647624]: it scans a box of +-10 cells (immediate 10.0 at 0x4CBBD2, mov [ebp-0xC],0x41200000) and
spawns each waiting entity whose squared cell distance is < 144 (0x4CC0A3 vs [0x5C1488] = 12 cells =
48 units) and whose script condition 0x4C1435 passes, via 0x4C0CB6 (creates the world object with
0x46DB96). Spawned entries leave the grid (no despawn distance). The stock range sits about at the stock
fog line, so with the fog x1.5 the buildings appeared inside the clear area.

This build scales both by mult (default 1.5, the draw distance factor): box 15 cells, radius 18 cells
(324). 0x5C1488 has a single reader (0x4CC0E2).
"""
import struct, sys

BOX_IMM = 0x4CBBD2 + 3          # c7 45 f4 <imm32>
RADIUS2 = 0x5C1488              # .rdata

def fo(va):
    if va >= 0x5BF000: return va - 0x5BF000 + 0x1BE400
    return va - 0x401000 + 0x400

def main():
    src, dst = sys.argv[1], sys.argv[2]
    k = float(sys.argv[3]) if len(sys.argv) > 3 else 1.5
    b = bytearray(open(src, "rb").read())
    assert b[fo(0x4CBBD2):fo(0x4CBBD2) + 3] == bytes([0xC7, 0x45, 0xF4]), "spawn box site changed"
    box = struct.unpack_from("<f", b, fo(BOX_IMM))[0]
    r2 = struct.unpack_from("<f", b, fo(RADIUS2))[0]
    assert box == 10.0 and abs(r2 - 144.0) < 0.01, "not stock: box %g r2 %g" % (box, r2)
    struct.pack_into("<f", b, fo(BOX_IMM), 10.0 * k)
    struct.pack_into("<f", b, fo(RADIUS2), r2 * k * k)
    open(dst, "wb").write(b)
    print("wrote %s: spawn box %g cells, radius %g cells" % (dst, 10.0 * k, 12.0 * k))

if __name__ == "__main__":
    main()
