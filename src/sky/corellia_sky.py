# Corellia (level 3) sky swap: rewrites the level->sky remap at 0x4CD64F..0x4CD68E (63 bytes).
# Usage: corellia_sky.py <in exe> <out exe> <sky level 0-18>
import sys
from capstone import *
src,dst,sky=sys.argv[1],sys.argv[2],int(sys.argv[3],0)
VA,END,BASE=0x4CD64F,0x4CD68E,0x401800
old=bytes.fromhex('8b4dfc898d50ffffff83bd50ffffff09741483bd50ffffff10741483bd50ffffff117414eb19c745fc08000000eb10c745fc00000000eb07c745fc05000000')
new=bytes.fromhex('8b45fc'            # mov eax,[ebp-4]
 +'83f8097502b008'                 # level 9 (Prisons of Kessel) -> 8
 +'83f8107502b000'                 # 0x10 (Beggar's Canyon) -> 0
 +'83f8117502b005'                 # 0x11 -> 5
 +'83f8037502b0%02x'%sky           # 3 (Corellia) -> sky
 +'8945fc')                        # mov [ebp-4],eax
new+=b'\x90'*(len(old)-len(new))
e=bytearray(open(src,'rb').read()); o=VA-BASE
assert e[o:o+len(old)]==old, 'unexpected bytes'
e[o:o+len(old)]=new; open(dst,'wb').write(e)
for i in Cs(CS_ARCH_X86,CS_MODE_32).disasm(new[:37],VA): print(hex(i.address),i.mnemonic,i.op_str)
