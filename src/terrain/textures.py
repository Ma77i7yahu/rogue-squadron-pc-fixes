# Rogue Squadron PC terrain textures: level/lv_X_TEXT in DATA.DAT = N blocks of 0x830 bytes
# (64x64 4bpp pixels 0x800, then 16 RGB palette entries). Usage: textures.py sheet <lv> <out.png> [scale]
import sys,struct
from PIL import Image,ImageDraw
DAT='G:/Game Files/LucasArts/Star Wars Rogue Squadron/DATA/OUT/DATA.DAT'
BLK=0x830
def directory(d):
    o=0x1e187e0
    while struct.unpack_from('<i',d,o-0x20+8)[0]==-1: o-=0x20
    ents={}; path=''
    while o+32<=len(d) and struct.unpack_from('<i',d,o+8)[0]==-1:
        off,sz,_,fl=struct.unpack_from('<IIiI',d,o); nm=d[o+16:o+32].split(b'\0')[0].decode('latin1')
        ents.setdefault(nm,[]).append((off,sz,o)); o+=32
    return ents
def text_rec(d,lv):
    off,sz,_=directory(d)['lv_%s_TEXT'%lv][0]; return off,sz
def decode(b,hi_first=True):
    pal=[tuple(b[0x800+i*3:0x800+i*3+3]) for i in range(16)]
    im=Image.new('RGB',(64,64)); px=[]
    for c in b[:0x800]:
        a,bb=(c>>4,c&15) if hi_first else (c&15,c>>4); px+= [pal[a],pal[bb]]
    im.putdata(px); return im
if __name__=='__main__':
    d=open(DAT,'rb').read()
    lv=sys.argv[2]; off,sz=text_rec(d,lv); n=sz//BLK
    hi = (len(sys.argv)<5 or sys.argv[4]!='lo')
    cols=12; cell=72; rows=(n+cols-1)//cols
    sheet=Image.new('RGB',(cols*cell,rows*(cell+12)),(40,40,40)); dr=ImageDraw.Draw(sheet)
    for i in range(n):
        im=decode(d[off+i*BLK:off+(i+1)*BLK],hi)
        x=(i%cols)*cell; y=(i//cols)*(cell+12)
        sheet.paste(im,(x+4,y+12)); dr.text((x+4,y),'%d'%i,fill=(255,255,0))
    sheet.save(sys.argv[3]); print(lv,'textures',n,'rem',sz%BLK)
