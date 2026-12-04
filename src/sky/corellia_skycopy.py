# Give Corellia its own copy of the mission 7 sunset sky so its horizon strip can be recoloured
# without touching mission 7. sky_6 HOB/HMT are copied over the sky_3 records (sky_3 slots are the
# same size / larger; directory sizes left as-is, HMT offsets are record-relative), then texture 7
# of the HMT ("sky_horizon", 2x2 RGB24: top row = cloud-bottom cream, bottom row = horizon) gets a
# new bottom row. The exe remap must then send level 3 to sky 3 (identity), not sky 6.
# HMT: u32 nmat, u32 textab; materials 0x20 each; textab: u32 n, entries 0x34 (+0 data off,
# +0x28 u16 w,h, +0x2C fmt 01 01 03 03 = RGB24).
# Usage: corellia_skycopy.py <DATA.DAT in> <DATA.DAT out> <bottom r,g,b> [top r,g,b]
#        corellia_skycopy.py exe <exe in> <exe out> <sky level>   (sets the level 3 remap byte)
import sys,struct,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','terrain'))
import textures as T

def rgb(s): return bytes(int(x) for x in s.split(','))

if sys.argv[1]=='exe':
    e=bytearray(open(sys.argv[2],'rb').read()); o=0x4CD64F-0x401800
    pat=bytes.fromhex('83f8037502b0'); i=e.find(pat,o,o+63); assert i>0,'remap not found'
    print('level 3 -> sky %d (was %d)'%(int(sys.argv[4]),e[i+6])); e[i+6]=int(sys.argv[4])
    open(sys.argv[3],'wb').write(e); sys.exit()

d=bytearray(open(sys.argv[1],'rb').read()); D=T.directory(d)
for kind in ('HOB','HMT'):
    so,ss,_=D['sky_6_'+kind][0]; to,ts,_=D['sky_3_'+kind][0]; assert ss<=ts
    d[to:to+ts]=d[so:so+ss]+bytes(ts-ss)
to=D['sky_3_HMT'][0][0]
n=struct.unpack_from('<I',d,to+4)[0]; tab=to+n  # textab offset
e=to+0x270+7*0x34; off=struct.unpack_from('<I',d,e)[0]; w,h=struct.unpack_from('<HH',d,e+0x28)
assert (w,h)==(2,2) and d[to+off-16:to+off-5]==b'sky_horizon'
p=to+off
if len(sys.argv)>4: d[p:p+6]=rgb(sys.argv[4])*2
d[p+6:p+12]=rgb(sys.argv[3])*2
print('sky_horizon',d[p:p+12].hex(' '))
open(sys.argv[2],'wb').write(d)
