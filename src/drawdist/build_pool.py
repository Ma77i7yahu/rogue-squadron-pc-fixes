"""Draw distance v9 (2026-12-03): v7 rebased on the v1.5 terrain piece budget fix.

  build_pool.py <dd-v7 exe> <out.exe> [factor]

The per-mission terrain piece table WORD 0x5EDF68[20] (file 0x1EC768, read at 0x42A48E -> 0x4D7BE6) sizes
three heap buffers every mission load: the patch pool 0x703F90 (count*0x18), the block cache 0x704034
(count*0xB8, 0x4CF5E0) and the 0x703F8C table (count + extra)*0xC (0x4D8948). When the pool runs out the
grid fill loop 0x4D63FF stops and the remaining cells stay black. Widescreen alone needs x2 (installer v1.5);
draw distance x1.5 adds x2.25 area, so this build uses x5 by default (400..700 -> 2000..3500). The other
caller 0x46A26D passes 0x800, block ids are u16 with 0xFFFF as "none" and 0x703F8C ids are masked 0x7FFF,
so anything up to ~30000 stays in range.
"""
import struct, sys

TABLE = 0x1EC768
STOCK = (650, 600, 600, 600, 600, 600, 560, 700, 500, 500, 600, 550, 540, 575, 600, 600, 600, 600, 600, 400)

def main():
    src, dst = sys.argv[1], sys.argv[2]
    k = float(sys.argv[3]) if len(sys.argv) > 3 else 5.0
    b = bytearray(open(src, "rb").read())
    cur = struct.unpack_from("<20H", b, TABLE)
    assert cur == STOCK, "table is not stock: %r" % (cur,)
    new = tuple(min(int(round(v * k)), 0x7000) for v in STOCK)
    struct.pack_into("<20H", b, TABLE, *new)
    open(dst, "wb").write(b)
    print("wrote", dst, "table x%g:" % k, new)

if __name__ == "__main__":
    main()
