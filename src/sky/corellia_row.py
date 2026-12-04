# Copy fields of the per-level table (0x5F8EB4, stride 0x30) from one level's row into Corellia's (level 3).
# Usage: corellia_row.py <in> <out> <src level> <field offsets hex,comma>   e.g. 6 14 or 6 14,18,1c
import sys
src,dst,lv,fields=sys.argv[1],sys.argv[2],int(sys.argv[3],0),[int(x,16) for x in sys.argv[4].split(',')]
e=bytearray(open(src,'rb').read()); T=0x5F8EB4-0x401800
for f in fields:
    a=T+3*0x30+f; b=T+lv*0x30+f
    print('field +%02x: %s -> %s'%(f,e[a:a+4].hex(),e[b:b+4].hex())); e[a:a+4]=e[b:b+4]
open(dst,'wb').write(e)
