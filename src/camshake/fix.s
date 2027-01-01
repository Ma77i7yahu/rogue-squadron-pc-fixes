.intel_syntax noprefix
# fighter weave, 0x405a4e (36 bytes): phase += speed/4 * rate * dt*30
.section .weave1,"ax"
 mov ecx,[ebp+0xc]
 fld dword ptr [ecx+0x48]
 fdiv dword ptr ds:0x5bf34c
 fmul dword ptr [ebp+0x14]
 fmul dword ptr ds:0x5bf334
 fmul dword ptr [ecx+0x74]
 fadd dword ptr [ecx+0x8c]
 fstp dword ptr [ecx+0x8c]
# fighter weave direction, 0x405d06 (33 bytes): phase += rate * dt*30
.section .weave2,"ax"
 mov eax,[ebp+0xc]
 fld dword ptr [eax+0x78]
 fmul dword ptr [ebp+0x14]
 fmul dword ptr ds:0x5bf334
 fadd dword ptr [eax+0xa4]
 fstp dword ptr [eax+0xa4]
 fld dword ptr [eax+0xa4]
# probe droid bob, whole function 0x4a4cc9 (max 237 bytes): (droid, dt)
.section .bob,"ax"
 push ebp
 mov ebp,esp
 mov eax,[ebp+8]
 mov ecx,eax
 fld dword ptr [ebp+0xc]
 fmul dword ptr ds:0x5bf334       # k = dt*30
 fld dword ptr [ecx+0x4c]
 fcomp dword ptr ds:0x5c0da8
 fnstsw ax
 test ah,0x41
 jne 5f
 fld dword ptr [ecx+0x48]
 fcomp dword ptr ds:0x5c0de8
 fnstsw ax
 test ah,0x41
 jne 1f
 fld dword ptr ds:0x5c0e34        # growth eases off: *0.98 per 1/30 s
 fsub dword ptr ds:0x5c0e38
 fmul st,st(1)
 fadd dword ptr ds:0x5c0e38
 fmul dword ptr [ecx+0x50]
 fstp dword ptr [ecx+0x50]
 fld dword ptr [ecx+0x50]
 fcomp dword ptr ds:0x5c0e38
 fnstsw ax
 test ah,1
 je 1f
 mov dword ptr [ecx+0x50],0x3f800000
1:fld dword ptr [ecx+0x50]
 fsub dword ptr ds:0x5c0e38
 fmul st,st(1)
 fadd dword ptr ds:0x5c0e38
 fmul dword ptr [ecx+0x4c]
 fst dword ptr [ecx+0x4c]
 fst dword ptr [ecx+0x48]
 fcomp dword ptr ds:0x5c0e38
 fnstsw ax
 test ah,1
 je 2f
 cmp dword ptr [ecx+0x50],0x3f800000
 jne 9f
2:mov dword ptr [ecx+0x4c],0
 jmp 9f
5:fld dword ptr ds:0x5c0e3c       # fade: *0.9 per 1/30 s
 fsub dword ptr ds:0x5c0e38
 fmul st,st(1)
 fadd dword ptr ds:0x5c0e38
 fmul dword ptr [ecx+0x48]
 fst dword ptr [ecx+0x48]
 fcomp dword ptr ds:0x5c0e40
 fnstsw ax
 test ah,1
 je 9f
 mov dword ptr [ecx+0x4c],0x3d4ccccd
 mov dword ptr [ecx+0x50],0x3f8ccccd
9:fstp st(0)
 pop ebp
 ret
