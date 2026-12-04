# Defection at Corellia (level 3): Wedge's "Imperial probe droids... dead ahead! / Our defector must be
# hotter than we thought." (speech 0x275 + 0x234, handler 0x4E06FD) is a one-shot event on
# counter[4] >= 1. Counter 4 is only bumped by a wingman AI waypoint at the farms, so if the player
# gets there first and kills the probes, the line never plays.
# Fix: the level init's registration of that handler (0x4E0327, 21 bytes) becomes a call to a cave
# that registers it as before AND registers a new one-shot handler on counter[0x1D] >= 1 (probe droid
# kills; 0x1D >= 6 starts the "get back to the city" sequence) that does counter[4] += 1, firing the
# line on the first probe kill if the wingmen have not arrived yet. Whichever comes first plays it,
# once (events are one-shot). Cave = unreferenced Speech.c function 0x48B3FD (78 bytes, no callers).
# Usage: probe_line.py <exe in> <exe out>   |   probe_line.py check <exe>
import sys,struct
BASE=0x401000-0x400
def off(va): return va-BASE
def rel(src,dst): return struct.pack('<i',dst-(src+5))
HOOK=0x4E0327; CAVE=0x48B3FD
REG=0x40B526; ADDCNT=0x40B360; HANDLER=0x4E06FD
ORIG_HOOK=bytes.fromhex('6a016a046a006a0068fd064e00e8edb1f2ff83c414')
ORIG_CAVE=bytes.fromhex('558bec833d284d70000075198b451425ff00000085c0740f33c98a0d80c0640083f9107402eb258b551481e2ff000000f7da1bd283e208528b4510508a4d0c518b550852e80500000083c4105dc3')
def build():
    c=bytearray(); va=lambda: CAVE+len(c)
    K=CAVE+43  # new handler address (after the two registrations + ret)
    # original: Register(0x4E06FD, 0, 0, 4, 1)
    c+=bytes.fromhex('6a016a046a006a0068')+struct.pack('<I',HANDLER); c+=b'\xe8'+rel(va(),REG); c+=bytes.fromhex('83c414')
    # new: Register(K, 0, 0, 0x1D, 1)
    c+=bytes.fromhex('6a016a1d6a006a0068')+struct.pack('<I',K); c+=b'\xe8'+rel(va(),REG); c+=bytes.fromhex('83c414')
    c+=b'\xc3'
    assert va()==K
    # K: AddCounter(4, 1)
    c+=bytes.fromhex('6a016a04'); c+=b'\xe8'+rel(va(),ADDCNT); c+=bytes.fromhex('83c408c3')
    c+=b'\xcc'*(len(ORIG_CAVE)-len(c))
    h=b'\xe8'+rel(HOOK,CAVE)+b'\x90'*(len(ORIG_HOOK)-5)
    return bytes(c),h
cave,hook=build()
if sys.argv[1]=='check':
    e=open(sys.argv[2],'rb').read()
    s=lambda va,n: e[off(va):off(va)+n]
    print('patched' if s(HOOK,21)==hook and s(CAVE,78)==cave else 'original' if s(HOOK,21)==ORIG_HOOK and s(CAVE,78)==ORIG_CAVE else 'UNKNOWN')
    sys.exit()
e=bytearray(open(sys.argv[1],'rb').read())
assert e[off(HOOK):off(HOOK)+21]==ORIG_HOOK, 'hook site not stock'
assert e[off(CAVE):off(CAVE)+78]==ORIG_CAVE, 'cave site not stock'
e[off(HOOK):off(HOOK)+21]=hook; e[off(CAVE):off(CAVE)+78]=cave
open(sys.argv[2],'wb').write(e)
print('file 0x%X: %s'%(off(HOOK),hook.hex())); print('file 0x%X: %s'%(off(CAVE),cave.hex()))
