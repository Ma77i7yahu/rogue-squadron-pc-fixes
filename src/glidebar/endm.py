# endm.py exe label seconds : menus -> mission, set "mission won" as soon as flying, press Enter through the results, repeat; log film-player screen pointer against the end of screen memory
import sys,os,time,struct,subprocess,shutil,ctypes as C
from ctypes import wintypes as W
from PIL import ImageGrab
T='E:/Rogue Squadron warmer sand test/';src,lab,LIM=sys.argv[1],sys.argv[2],float(sys.argv[3]);os.chdir('E:/Dev/RSPublic/glidebar')
K=r'HKCU\Software\Classes\VirtualStore\MACHINE\SOFTWARE\WOW6432Node\LucasArts Entertainment Company LLC\Rogue Squadron'
reg=lambda:subprocess.run(['reg','query',K,'/s'],capture_output=True,text=True).stdout
tl=subprocess.run(['tasklist'],capture_output=True,text=True).stdout.lower()
if any(x.startswith(('rogue squadron','rep.exe')) for x in tl.splitlines()):sys.exit('game running, not started')
r0=reg();assert 'REG_' in r0;bk=os.path.abspath('obj/reg.reg');subprocess.run(['reg','export',K,bk,'/y'],capture_output=True)
k=C.windll.kernel32;U=C.windll.user32;U.SetProcessDPIAware();k.OpenProcess.restype=C.c_void_p
for f in(k.ReadProcessMemory,k.WriteProcessMemory):f.argtypes=[C.c_void_p,C.c_void_p,C.c_void_p,C.c_size_t,C.c_void_p]
class MB(C.Structure):_fields_=[('b',C.c_void_p),('ab',C.c_void_p),('ap',W.DWORD),('pi',W.DWORD),('sz',C.c_size_t),('st',W.DWORD),('pr',W.DWORD),('ty',W.DWORD)]
k.VirtualQueryEx.argtypes=[C.c_void_p,C.c_void_p,C.c_void_p,C.c_size_t]
PP=T+'PlayerProfiles/';keep={f:open(PP+f,'rb').read() for f in os.listdir(PP) if os.path.isfile(PP+f)}
shutil.copy(src,T+'rep.EXE');p=subprocess.Popen([T+'rep.EXE','-d','-1'],cwd=T);t0=time.time();h=k.OpenProcess(0x438,False,p.pid)
rd=lambda a,n:(lambda b:b.raw if k.ReadProcessMemory(h,a,b,n,None) else b'\0'*n)(C.create_string_buffer(n))
wr=lambda a,d:k.WriteProcessMemory(h,a,d,len(d),None)
def fg():q=W.DWORD();U.GetWindowThreadProcessId(U.GetForegroundWindow(),C.byref(q));return q.value
def enter():U.keybd_event(0x0d,0x1c,0,0);time.sleep(.08);U.keybd_event(0x0d,0x1c,2,0)
def click():U.mouse_event(2,0,0,0,0);time.sleep(.1);U.mouse_event(4,0,0,0,0)
def room(a):
    e=a
    while 1:
        m=MB()
        if not k.VirtualQueryEx(h,e,C.byref(m),C.sizeof(m)) or m.st!=0x1000 or m.pr&0x101:return e-a
        e=(m.b or 0)+m.sz
        if e-a>0x200000:return e-a
st=[];n=won=0;fly=0;L=None;seen={};shots=0;last=0;wt=0
try:
    while time.time()-t0<LIM and p.poll() is None:
        time.sleep(.12);t=time.time()-t0;cut=rd(0x7041cf,1)[0];l=rd(0x704220,1)[0];s=struct.unpack('<H',rd(0x647ce4,2))[0];top=struct.unpack('<h',rd(0x72e078,2))[0];ptr=struct.unpack('<I',rd(0x657b60,4))[0]
        S=(l,s,top)
        if S!=L:L=S;print(' t%5.1f level %d state %d black bar %d'%(t,l,s,top),flush=True)
        if ptr and (ptr,top) not in seen:
            r=room(ptr);seen[ptr,top]=r;print('      film screen %x, room %d rows, needs 480 -> %s'%(ptr,r//1280,'OK' if r>=614400 else 'PAST THE END by %d rows'%(480-r//1280)),flush=True)
        if s==1 and t>40 and len(st)<6 and t-globals().get('ls',0)>.5:ls=t;st.append(1);ImageGrab.grab().convert('RGB').resize((640,360)).save('obj/%s_film%d.png'%(lab,len(st)))
        if fg()!=p.pid:continue
        if l<16 and not cut and t>12 and rd(0x6d021c,4)!=b'\0'*4 and s!=1:
            fly=fly or t
            if t-fly>2.5 and t-wt>12:
                d=struct.unpack('<I',rd(0x704d38,4))[0];wr(0x704d38,struct.pack('<I',d|1));wr(0x704944,b'\1');won+=1;wt=t;print(' t%5.1f mission set as won (%d)'%(t,won),flush=True)
            if t-wt<6 or not wt:continue
        else:fly=0
        if wt and t-wt<25 and t-last>1.2 and shots<12:ImageGrab.grab().convert('RGB').resize((480,270)).save('obj/%s_%02d.png'%(lab,shots));shots+=1;last=t
        if t>4 and t-globals().get('le',0)>1.4:le=t;(click if l==19 and t>14 and n%2 else enter)();n+=1
    print('after',round(time.time()-t0),'s: exit code',p.poll(),'->','CRASHED' if p.poll() not in(None,0) else 'still fine','| wins',won)
finally:
    if p.poll() is None:p.kill()
    p.wait();time.sleep(1);os.remove(T+'rep.EXE')
    for f in os.listdir(PP):
        if os.path.isfile(PP+f) and f not in keep:os.remove(PP+f)
    for f,d in keep.items():open(PP+f,'wb').write(d)
    if reg()!=r0:subprocess.run(['reg','delete',K,'/f'],capture_output=True);subprocess.run(['reg','import',bk],capture_output=True)
    print('settings same',reg()==r0)
