# bar.py in.EXE out.EXE
import sys,subprocess,hashlib
B='E:/msys64/mingw32/bin/';D='E:/Dev/RSPublic/glidebar/'
subprocess.run([B+'as.exe','-o',D+'obj/b.o',D+'bar.s'],check=True);subprocess.run([B+'objcopy.exe','-O','binary','-j','.text',D+'obj/b.o',D+'obj/b.bin'],check=True)
O=0x577A4C-0x400c00;L=0x67;c=open(D+'obj/b.bin','rb').read();c=c[:c.rindex(b'\x83\xc4\x14\xc3')+4]
st=open('E:/Dev/RSPublic/camjit/stock.EXE','rb').read()[O:O+L];assert len(c)<=L and st[-1]==0xc3;c+=b'\x90'*(L-len(c))
if __name__=='__main__':
    d=bytearray(open(sys.argv[1],'rb').read());assert d[O:O+L]==st,'unexpected';d[O:O+L]=c;open(sys.argv[2],'wb').write(d);print(len(c.rstrip(b'\x90')),'of',L,hashlib.md5(d).hexdigest()[:8])
