"""Glide trooper colour fix for PC Rogue Squadron (CD v1.2 exe + mods).

Problem: under Glide, stormtroopers (st_run/st_sht), rebel pilots (rp_run) and other animated 16-colour sprites
look dark grey; under Direct3D they are white/light grey.
Cause (confirmed live 2026-12-05): animated palette textures keep each frame as texture + palette in one buffer.
The Glide frame code sizes that palette as 3 bytes per colour (0x30 for 16 colours, 0x300 for 256) unless the
texture flag 0x8000 is set, but the Glide palette converter (0x569D37/0x569D66 -> 0x570620) always writes 4 bytes
per colour (RGBA) at buffer end - 0x40 / - 0x400. The frame swap (0x570D60) then copies only 0x30 bytes from
end - 0x30 into the Glide palette -> Glide palette slots 0..11 get real colours 4..15 (the 4 brightest shades are
lost, every texel shows 4 shades darker), slots 12..15 keep stale data. Also the RGBA palette overwrote the last
16 bytes of texel data. Direct3D sizes and copies 3-byte palettes consistently (0x572EA0/0x572020), so it is fine.
Fix: Glide always reserves/copies 4 bytes per colour: 0x40 (16 colours) / 0x400 (256 colours) in
  0x570CE0 frame size (allocation uses it), 0x570D60 texture size split + palette copy size.
6 constant edits, Glide-only code. Addresses are real VAs; file offset = VA - 0x400C00.

usage: sprite_palette.py <in.exe> <out.exe>      (also: sprite_palette.py check <exe>)
"""
import sys, hashlib

DELTA = 0x400C00
# (va, stock, fixed)
EDITS = []
for va in (0x570D2D, 0x570D81, 0x570DC6):          # and eax,0x10 ; add eax,0x30  ->  and eax,0 ; add eax,0x40
    EDITS.append((va, bytes.fromhex("83e01083c030"), bytes.fromhex("83e00083c040")))
for va in (0x570D4B, 0x570D98, 0x570DDD):          # and eax,0x100 ; add eax,0x300 -> and eax,0 ; add eax,0x400
    EDITS.append((va, bytes.fromhex("25000100000500030000"), bytes.fromhex("25000000000500040000")))

def state(d):
    s = set()
    for va, old, new in EDITS:
        b = d[va - DELTA:va - DELTA + len(old)]
        s.add('stock' if b == old else 'patched' if b == new else 'unknown')
    return s.pop() if len(s) == 1 else 'mixed'

def main():
    if sys.argv[1] == 'check':
        print(state(open(sys.argv[2], 'rb').read()))
        return
    src, dst = sys.argv[1], sys.argv[2]
    d = bytearray(open(src, 'rb').read())
    st = state(d)
    if st != 'stock':
        sys.exit('palette code is %s - not a stock v1.2 Glide frame routine' % st)
    for va, old, new in EDITS:
        d[va - DELTA:va - DELTA + len(new)] = new
    open(dst, 'wb').write(d)
    print('ok', dst, hashlib.md5(d).hexdigest()[:8])

if __name__ == '__main__':
    main()
