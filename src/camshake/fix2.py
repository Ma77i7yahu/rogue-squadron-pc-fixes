# python fix2.py in.EXE out.EXE : per-frame effects -> real time
import sys,subprocess,hashlib,os
B='E:/msys64/mingw32/bin/';D=os.path.dirname(os.path.abspath(__file__)).replace('\\','/')+'/'
os.makedirs(D+'obj',exist_ok=True);subprocess.run([B+'as.exe','-o',D+'obj/f2.o',D+'fix2.s'],check=True)
P=(('puff',0x4c3783,36),('tumble',0x412ed2,87),('rollp',0x413109,24),('rollm',0x413146,24),('train',0x4b55f9,48),('slide1',0x4b8711,36),('slide2',0x4b8737,36),('vacuum',0x4bbcb7,6))
S='E:/Dev/RSPublic/camjit/stock.EXE'
def patches():
    st=open(S,'rb').read();r=[]
    for n,va,l in P:
        subprocess.run([B+'objcopy.exe','-O','binary','-j','.'+n,D+'obj/f2.o',D+'obj/'+n+'.bin'],check=True);c=open(D+'obj/'+n+'.bin','rb').read().rstrip(b'\x90') if n!='vacuum' else open(D+'obj/'+n+'.bin','rb').read()[:6]
        assert len(c)<=l,(n,len(c),l);g=l-len(c)
        c+=b'' if not g else (b'\xeb'+bytes([g-2])+b'\x90'*(g-2) if g>3 else b'\x90'*g);r.append((n,va-0x400c00,st[va-0x400c00:va-0x400c00+l],c))
    return r
if __name__=='__main__':
    d=bytearray(open(sys.argv[1],'rb').read())
    for n,o,a,c in patches():
        assert d[o:o+len(a)]==a,n+' already changed';d[o:o+len(c)]=c
    open(sys.argv[2],'wb').write(d);print(sys.argv[2],hashlib.md5(d).hexdigest()[:8],[(n,len(a)) for n,o,a,c in patches()])
