"""sandtint.py on|off|check DATA.DAT : Mos Eisley shaded sand, slight warm tinge. Level 0 lights block (ambient + sun only).
Full sun + ambient stays the same sum, so fully lit sand is unchanged. Objects use their own light (255,255,255), untouched."""
import sys,struct
OFF=0xFFE728; A0=bytes((70,78,106)); S0=(250.,198.,150.); A1=bytes((81,78,95)); S1=(239.,198.,161.)
m,f=sys.argv[1:3]; old,new=((A0+b'\0',S0),(A1+b'\0',S1))
pk=lambda s:struct.pack('<3f',*s)
with open(f,'r+b' if m!='check' else 'rb') as h:
    h.seek(OFF); b=h.read(44); assert struct.unpack_from('<I',b)[0]==71,'not the expected file'
    st='off' if (b[4:8],b[12:24])==(old[0],pk(S0)) else 'on' if (b[4:8],b[12:24])==(new[0],pk(S1)) else None; assert st,'unexpected bytes, nothing written'
    if m!='check' and st!=m:
        a,s=new if m=='on' else old; h.seek(OFF+4); h.write(a); h.seek(OFF+12); h.write(pk(s)); st=m
print(f,st)
