# Corellia (level 3) horizon/clear colour (+0x18) and fog colour (+0x1C) in the per-level table
# 0x5F8EB4 (stride 0x30). Bytes are R,G,B,A (stock after corsky = a8 98 80 ff, from level 6).
# Usage: corellia_haze.py <in> <out> <r,g,b>
import sys
src,dst=sys.argv[1],sys.argv[2]; r,g,b=[int(x) for x in sys.argv[3].split(',')]
e=bytearray(open(src,'rb').read()); a=0x5F8EB4-0x401800+3*0x30
for f in (0x18,0x1C):
    print('+%02x %s ->'%(f,e[a+f:a+f+4].hex()),end=' '); e[a+f:a+f+3]=bytes([r,g,b]); print(e[a+f:a+f+4].hex())
open(dst,'wb').write(e)
