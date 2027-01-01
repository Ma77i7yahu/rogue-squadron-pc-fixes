// Runs the exe's real code for the per-frame effects at several frame rates. test2 exe
#include <windows.h>
#include <stdio.h>
#include <math.h>
#include <string.h>
typedef unsigned char u8; typedef unsigned u32; typedef unsigned short u16;
#define F(p,o) (*(float*)((u8*)(p)+(o)))
#define D(p,o) (*(u32*)((u8*)(p)+(o)))
static void jmpto(u32 at,void*f){u8*q=(u8*)at;q[0]=0xe9;*(int*)(q+1)=(int)f-(int)at-5;}
static int gone; static int __cdecl del(int a){gone=1;return 0;}
static u8 save[8];
// run [from,to) with ebp = frame, all registers kept
extern u32 g_from asm("_g_from"),g_bp asm("_g_bp"),g_sp asm("_g_sp"); u32 g_from,g_bp,g_sp;
__attribute__((naked)) static void go(void){asm(".intel_syntax noprefix\n pushad\n mov [_g_sp],esp\n mov ebp,[_g_bp]\n jmp dword ptr [_g_from]\n .globl _back\n_back:\n mov esp,[_g_sp]\n popad\n ret\n.att_syntax");}
extern void back(void) asm("_back");
static void run(u32 from,u32 to,u8*bp){memcpy(save,(void*)to,5);jmpto(to,back);g_from=from;g_bp=(u32)bp;go();memcpy((void*)to,save,5);}
static const int fps[]={24,30,60,120,144,240,-1};
static float step(int f,int k){return f>0?1.f/f:(k%3==0?1/40.f:k%3==1?1/120.f:1/75.f);}
int main(int c,char**v){
  if(c<3){for(int t=0;t<30;t++){char cmd[900];sprintf(cmd,"\"%s\" \"%s\" child",v[0],v[1]);STARTUPINFOA si={sizeof si};PROCESS_INFORMATION pi;
      if(!CreateProcessA(0,cmd,0,0,1,CREATE_SUSPENDED,0,0,&si,&pi))return 3;
      if(!VirtualAllocEx(pi.hProcess,(void*)0x400000,0x410000,MEM_RESERVE|MEM_COMMIT,PAGE_EXECUTE_READWRITE)){TerminateProcess(pi.hProcess,9);continue;}
      ResumeThread(pi.hThread);if(WaitForSingleObject(pi.hProcess,30000))TerminateProcess(pi.hProcess,8);DWORD r;GetExitCodeProcess(pi.hProcess,&r);printf("exit %lx\n",r);return r!=0;}
    puts("could not reserve");return 4;}
  setvbuf(stdout,0,_IONBF,0);
  FILE*f=fopen(v[1],"rb");static u8 img[0x400000];fread(img,1,sizeof img,f);fclose(f);
  IMAGE_NT_HEADERS32*h=(void*)(img+*(u32*)(img+0x3c));IMAGE_SECTION_HEADER*s=IMAGE_FIRST_SECTION(h);
  for(int i=0;i<h->FileHeader.NumberOfSections;i++)if(s[i].VirtualAddress+s[i].SizeOfRawData<=0x410000)memcpy((u8*)0x400000+s[i].VirtualAddress,img+s[i].PointerToRawData,s[i].SizeOfRawData);
  jmpto(0x46e051,del);
  printf("%-34s","");for(int i=0;i<7;i++)fps[i]>0?printf("%8d",fps[i]):printf("  uneven\n");
  static u8 o[0x400]__attribute__((aligned(16))),p[0x400]__attribute__((aligned(16))),fr[0x400]__attribute__((aligned(16)));u8*bp=fr+0x200;
  for(int t=0;t<8;t++){static const char*nm[]={"puff: growth over its life","puff: lasts (seconds)","crash: speed after 2 s (from 3)","crash: spin after 1 s (from 60)","crash: spin after 1 s (from -60)","train: fall speed after 1 s","wreck on ground: speed after .5 s","wreck in air: speed after .5 s"};
    printf("%-34s",nm[t]);
    for(int i=0;i<7;i++){memset(o,0,sizeof o);memset(p,0,sizeof p);memset(fr,0,sizeof fr);float T=0,r=0;int k=0;
      if(t<2){D(o,4)=(u32)p;F(p,0x20)=F(p,0x24)=1;F(p,0x44)=255;gone=0;while(!gone){float d[8]={step(fps[i],k++)};float was=F(p,0x20);T+=d[0];((int(__cdecl*)(void*,int,void*))0x4c35f8)(o,3,d);if(F(p,0x20)!=F(p,0x24)){puts("SIZES DIFFER");return 1;}r=t?T:F(p,0x20);(void)was;}}
      else {float end=t==2?2:t<6?1:.5f;D(bp,8)=(u32)p;D(bp,-0x4c)=(u32)p;F(p,0xe8)=3;F(p,0x10)=.6f;F(p,0x14)=.8f;F(p,0x140)=t==4?-60:60;F(p,0x24)=F(p,0x2c)=t>5?10:0;
        while(T<end-1e-4f){float d=step(fps[i],k++);T+=d;F(bp,0xc)=d;
          if(t==2){run(0x412ed2,0x412f29,bp);if(fabsf(F(p,0x28)/F(p,0x2c)-.75f)>1e-5f){puts("DIRECTION WRONG");return 1;}}
          if(t==3)run(0x413109,0x413121,bp);if(t==4)run(0x413146,0x41315e,bp);if(t==5)run(0x4b55f9,0x4b5629,bp);
          if(t==6)run(0x4b8711,0x4b875b,bp);if(t==7)run(0x4b8737,0x4b875b,bp);}
        r=t==2?F(p,0xe8):t<5?F(p,0x140):t==5?F(p,0x28):F(p,0x24);if(t>5&&F(p,0x24)!=F(p,0x2c)){puts("AXES DIFFER");return 1;}}
      printf("%8.2f",r);}
    puts("");}
  printf("%-34s","suction effect: seconds between");for(int i=0;i<7;i++){memset(p,0,sizeof p);D(bp,8)=(u32)p;F(p,0x2b8)=.4f;float T=0;int k=0;while(F(p,0x2b8)>1e-5f){float d=step(fps[i],k++);T+=d;F(0x6d021c,0)=d;run(0x4bbcae,0x4bbcc6,bp);}printf("%8.2f",T);}puts("");
  u16 tg[14],sw;asm("fnstsw %0":"=m"(sw));asm("fnstenv %0":"=m"(tg));printf("FPU stack %s\n",((sw>>11)&7)==0&&tg[4]==0xffff?"clean":"DIRTY");return 0;}
