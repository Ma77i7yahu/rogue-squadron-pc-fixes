# Our own fix for the lagging chase camera and the shaking fighters/probe droids. python camjit.py in.EXE out.EXE
import sys,subprocess,hashlib
B='E:/msys64/mingw32/bin/'
D='E:/Dev/RSPublic/camjit/'  # work folder (stock.EXE = original GOG exe, obj/)
def run(*a): subprocess.run(a,check=True)
run(B+'as.exe','-o',D+'obj/f.o',D+'fix.s')
def sec(n):
    run(B+'objcopy.exe','-O','binary','-j','.'+n,D+'obj/f.o',D+'obj/%s.bin'%n)
    return open(D+'obj/%s.bin'%n,'rb').read()
stock=open(D+'stock.EXE','rb').read(); d=bytearray(open(sys.argv[1],'rb').read())
w1,w2,bob=sec('weave1'),sec('weave2'),sec('bob')
assert not w2[33:].strip(b'\0\x90'); w2=w2[:33]
assert len(w1)==36 and len(w2)==33 and len(bob)<=237,(len(w1),len(w2),len(bob))
P=[(0x45e48e,b'\x90'*6),                          # camera: keep the 1/30 s step limit, don't shrink it to the shortest frame
   (0x45e573,(0x5c020c).to_bytes(4,'little')),    # camera: don't throw small speed corrections away
   (0x405a4e,w1),(0x405d06,w2),(0x4a4cc9,bob+b'\xcc'*(237-len(bob)))]
for va,b in P:
    o=va-0x400c00
    assert d[o:o+len(b)]==stock[o:o+len(b)],hex(va)+' already changed'
    d[o:o+len(b)]=b
open(sys.argv[2],'wb').write(d)
print(sys.argv[2],hashlib.md5(d).hexdigest()[:8],'bob',len(bob),'bytes')
