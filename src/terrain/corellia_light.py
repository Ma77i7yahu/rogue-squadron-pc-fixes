# Corellia (level 3) terrain lighting. Each level's hmp (level/lv_X in DATA.DAT) points
# (header +0x20) to a lights block: u32 count, ambient RGB bytes +4..+6, object light RGB
# bytes +8..+A (/255 -> 0x704000..0x704008), then 32-byte lights: RGB floats 0-255, +0xC type
# (0 = sun, 1 = point), +0x10 direction/position, +0x1C radius. Read by 0x4D8FBC..0x4D9470;
# the per-vertex shade is ambient + sun (0x4D33E1).
# Usage: corellia_light.py show | apply <donor lv> | restore
import sys,struct,shutil,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import textures as T
BAK=T.DAT+'.before-corlight'
def block(d,lv):
    off,sz,_=T.directory(d)['lv_'+lv][0]
    return off+struct.unpack_from('<I',d,off+0x20)[0]
def show(d,lv):
    b=block(d,lv)
    print('lv_'+lv,hex(b),'amb',tuple(d[b+4:b+7]),'obj',tuple(d[b+8:b+11]),'sun %.0f %.0f %.0f'%struct.unpack_from('<3f',d,b+0xc))
cmd=sys.argv[1]
if cmd=='show':
    d=open(T.DAT,'rb').read()
    for lv in '34c': show(d,lv)
elif cmd=='apply':
    if not os.path.exists(BAK): shutil.copy2(T.DAT,BAK)
    d=bytearray(open(BAK,'rb').read())
    s=block(d,sys.argv[2]); t=block(d,'3')
    d[t+4:t+11]=d[s+4:s+11]          # ambient, pad, object light
    d[t+0xc:t+0x18]=d[s+0xc:s+0x18]  # sun colour (direction kept)
    open(T.DAT,'wb').write(d); show(d,'3')
elif cmd=='restore':
    shutil.copy2(BAK,T.DAT); print('restored')
