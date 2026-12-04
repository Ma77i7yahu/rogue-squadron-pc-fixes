# Corellia (level 3) colour tweaks on top of the sunset lighting (installer "corsky" / test G):
#  - water: palette entries of water tiles scaled toward Gerrard V teal (lv_4 water avg 34,92,107)
#  - grass: olive palette entries made a little greener
#  - buildings: object light (hmp lights block +8..+A) raised
# Works on lv_3_TEXT palettes (each 0x830 block ends with 16 RGB entries) in place.
# Usage: corellia_colour.py apply [water r,g,b grass_g obj|r,g,b] | restore | preview <png> [same]
# (apply rebuilds from DATA.DAT.before-corcolour: re-run src/sky/corellia_skycopy.py afterwards)
import sys,struct,shutil,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import textures as T
BAK=T.DAT+'.before-corcolour'
COR_WATER=(38,66,82)

def clamp(x,a=0.0,b=1.0): return max(a,min(b,x))

def water_tile(pal): return any(b-r>20 for r,g,b in pal)

def recolour(pal,wr,wg,wb,gg):
    out=[]; wt=water_tile(pal)
    for r,g,b in pal:
        if (r,g,b)==(0,0,0): out.append((r,g,b)); continue
        if wt:
            # 0 = sand (b-r ~ -61), 1 = water (b-r ~ +44)
            w=clamp(((b-r)+61)/105.0)**1.5
            k=(1.0+w*(wr-1), 1.0+w*(wg-1), 1.0+w*(wb-1))
        else:
            mx=max(r,g); chroma=(min(r,g)-b)/mx if mx else 0
            w=clamp((g-r+12)/12.0)*clamp((chroma-0.15)/0.15)
            k=(1.0-0.06*w, 1.0+w*(gg-1), 1.0-0.06*w)
        out.append(tuple(int(round(clamp(c*f,0,255))) for c,f in zip((r,g,b),k)))
    return out

def light_block(d):
    off,sz,_=T.directory(d)['lv_3'][0]
    return off+struct.unpack_from('<I',d,off+0x20)[0]

def build(src,W,gg,obj):
    d=bytearray(src); off,sz=T.text_rec(d,'3')
    for i in range(sz//T.BLK):
        p=off+i*T.BLK+0x800
        pal=[tuple(d[p+k*3:p+k*3+3]) for k in range(16)]
        for k,c in enumerate(recolour(pal,*W,gg)): d[p+k*3:p+k*3+3]=bytes(c)
    lb=light_block(d); d[lb+8:lb+11]=bytes(obj)
    return d

args=sys.argv[1:]
cmd=args[0]
# obj = building light: one value (grey) or r,g,b
A=args[1:4] if cmd=='apply' else args[2:5]
A=A if len(A)==3 else ['1.03,1.28,1.22','1.1','240,215,190']
OBJ=[int(x) for x in A[2].split(',')]; OBJ=OBJ*3 if len(OBJ)==1 else OBJ
P=[[float(x) for x in A[0].split(',')],float(A[1]),OBJ]
if cmd=='apply':
    if not os.path.exists(BAK): shutil.copy2(T.DAT,BAK)
    d=build(open(BAK,'rb').read(),*P)
    open(T.DAT,'wb').write(d); print('applied',P)
elif cmd=='restore':
    shutil.copy2(BAK,T.DAT); print('restored')
elif cmd=='preview':
    from PIL import Image
    src=open(BAK if os.path.exists(BAK) else T.DAT,'rb').read(); new=build(src,*P)
    off,sz=T.text_rec(src,'3'); ids=[0,1,9,12,17,4,64,78,46,49,106,22]
    im=Image.new('RGB',(len(ids)*68,140),(40,40,40))
    for j,i in enumerate(ids):
        im.paste(T.decode(src[off+i*T.BLK:off+(i+1)*T.BLK]),(j*68+2,2))
        im.paste(T.decode(new[off+i*T.BLK:off+(i+1)*T.BLK]),(j*68+2,72))
    im.save(args[1]); print('preview',args[1])
