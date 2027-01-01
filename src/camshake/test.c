// Runs the exe's real fighter weave (0x405788), probe droid bob (0x4a4cc9) and chase camera (0x45e03b) at several frame rates.
#include <windows.h>
#include <stdio.h>
#include <math.h>
#include <string.h>
typedef unsigned char u8; typedef unsigned short u16; typedef unsigned u32;
#define A __attribute__((aligned(16)))
#define F(p,o) (*(float*)((u8*)(p)+(o)))
#define D(p,o) (*(u32*)((u8*)(p)+(o)))
static void jmpto(u32 at,void*f){u8*q=(u8*)at;q[0]=0xe9;*(int*)(q+1)=(int)f-(int)at-5;}
static u32 seed; static int __cdecl rnd(){seed=seed*0x343fd+0x269ec3;return seed>>16&0x7fff;}
static const int fps[]={30,60,120,240};
// craft flies straight ahead at sp; returns up/down turns per second and how far it strays
static void weave(int f,float sp,float*turns,float*amp,float*vmax){static u8 p[0x200]A;static float m[16]A;memset(p,0,sizeof p);seed=1;
  F(p,0x74)=.05f;F(p,0x78)=.022f;F(p,0x80)=F(p,0x84)=.5f;F(p,0x70)=2;F(p,0xcc)=360;F(p,0x60)=.5f;F(p,0x7c)=0;F(p,0x48)=sp;F(p,0xc8)=1;
  float dt=1.f/f,py=0,pv=0,z=0;int n=0;*amp=*vmax=0;
  for(int k=0;k<f*60;k++){memset(m,0,64);z+=sp*dt;m[2]=z;m[5]=1;m[7]=1;m[9]=0;m[11]=sp;
    ((void(__cdecl*)(void*,void*,void*,float))0x405788)(0,p,m,dt);if(k<f*3){py=m[1];continue;}
    float v=(m[1]-py)/dt;py=m[1];if(v*pv<0)n++;if(v)pv=v;if(fabsf(v)>*vmax)*vmax=fabsf(v);float a=hypotf(m[0],m[1]);if(a>*amp)*amp=a;}
  *turns=n/57.f;}
static float bob(int f,float*lo,float*hi){static u8 d[0x100]A;memset(d,0,sizeof d);F(d,0x48)=.04f;F(d,0x4c)=.05f;F(d,0x50)=1.1f;*lo=9;*hi=0;int n=0;float was=0;
  for(int k=0;k<f*60;k++){((void(__cdecl*)(void*,float))0x4a4cc9)(d,1.f/f);float y=F(d,0x48);if(k>f*3){if(y<*lo)*lo=y;if(y>*hi)*hi=y;}if(F(d,0x4c)==0&&was>0)n++;was=F(d,0x4c);}return n/60.f;}
// craft cruises, one very short frame, then speeds up to 4.2; camera distance behind it
static void cam(int f,int blip,float*d0,float*d1,float*v1){static u8 c[0x100]A,opt[0x100]A;static float m[16]A;memset(c,0,sizeof c);memset(m,0,64);memset(opt,0,sizeof opt);
  *(u8**)0x705004=opt;*(u16*)c=1;*(u16*)(c+2)=3;D(c,0x70)=(u32)m;F(c,0xa4)=1/30.f;F(c,0x94)=1.5f;m[0]=m[4]=m[8]=1;m[3]=m[1]=0;
  float dt=1.f/f,sp=2.5f;F(c,0x18)=-2;F(c,0x98)=sp;for(int k=0;k<f*40;k++){float t=(float)k/f,h=blip&&k==f*5?.001f:dt;float w=t<10?2.5f:4.2f;float s=1.5f*h;if(sp<w)sp=sp+s>w?w:sp+s;
    m[11]+=sp*h;F(c,0x9c)=sp*1.5f;((void(__cdecl*)(void*,float))0x45e03b)(c,h);if(k==f*9)*d0=m[11]-F(c,0x18);}
  *d1=m[11]-F(c,0x18);*v1=F(c,0x98);}
int main(int c,char**v){
  if(c<3){for(int t=0;t<30;t++){char cmd[900];sprintf(cmd,"\"%s\" \"%s\" child",v[0],v[1]);STARTUPINFOA si={sizeof si};PROCESS_INFORMATION pi;
      if(!CreateProcessA(0,cmd,0,0,1,CREATE_SUSPENDED,0,0,&si,&pi))return 3;
      if(!VirtualAllocEx(pi.hProcess,(void*)0x400000,0x410000,MEM_RESERVE|MEM_COMMIT,PAGE_EXECUTE_READWRITE)){TerminateProcess(pi.hProcess,9);continue;}
      ResumeThread(pi.hThread);if(WaitForSingleObject(pi.hProcess,60000))TerminateProcess(pi.hProcess,8);DWORD r;GetExitCodeProcess(pi.hProcess,&r);printf("exit %lx\n",r);return r!=0;}
    puts("could not reserve");return 4;}
  setvbuf(stdout,0,_IONBF,0);
  FILE*f=fopen(v[1],"rb");static u8 img[0x400000];fread(img,1,sizeof img,f);fclose(f);
  IMAGE_NT_HEADERS32*h=(void*)(img+*(u32*)(img+0x3c));IMAGE_SECTION_HEADER*s=IMAGE_FIRST_SECTION(h);
  for(int i=0;i<h->FileHeader.NumberOfSections;i++)if(s[i].VirtualAddress+s[i].SizeOfRawData<=0x410000)memcpy((u8*)0x400000+s[i].VirtualAddress,img+s[i].PointerToRawData,s[i].SizeOfRawData);
  jmpto(0x59dcb0,rnd);jmpto(0x45e6d2,(void*)0x45eb16);
  for(int i=0;i<4;i++){float t,a,vm;weave(fps[i],3.1f,&t,&a,&vm);printf("fighter %3d fps: %.2f vertical turns/s, strays %.3f, fastest up/down %.2f\n",fps[i],t,a,vm);}
  for(int i=0;i<4;i++){float lo,hi,r=bob(fps[i],&lo,&hi);printf("droid   %3d fps: %.2f bobs/s, range %.3f..%.3f\n",fps[i],r,lo,hi);}
  for(int b=0;b<2;b++)for(int i=0;i<4;i++){float d0,d1,s1;cam(fps[i],b,&d0,&d1,&s1);printf("camera  %3d fps%s: behind by %.2f cruising, %.2f 30 s after speeding up (camera speed %.2f of 4.20)\n",fps[i],b?" + one 1 ms frame":"",d0,d1,s1);}
  u16 tg[14],sw;asm("fnstsw %0":"=m"(sw));asm("fnstenv %0":"=m"(tg));printf("FPU stack %s\n",((sw>>11)&7)==0&&tg[4]==0xffff?"clean":"DIRTY");return 0;}
