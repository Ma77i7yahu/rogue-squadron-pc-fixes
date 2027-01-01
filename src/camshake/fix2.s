.intel_syntax noprefix
# per-frame effects tied to real time (dt = frame time in seconds). The game was tuned for 30 frames a second: each matches the original there.
# dust puff size, 0x4c3783 (36 bytes): size *= 1 + 3*dt (was 1.1 per frame); both sizes are always equal
.section .puff,"ax"
 mov eax,[ebp-4]
 mov ecx,[ebp-0x10]
 fld dword ptr ds:0x5bf38c
 fmul dword ptr [ecx]
 fadd dword ptr ds:0x5bf2f8
 fmul dword ptr [eax+0x20]
 fst dword ptr [eax+0x20]
 fstp dword ptr [eax+0x24]
# own craft going down, 0x412ed2 (87 bytes): velocity = direction * speed, then speed *= 1 + 0.3*dt (was 1.01 per frame)
.section .tumble,"ax"
 mov eax,[ebp+8]
 fld dword ptr [eax+0xe8]
 fld st(0)
 fmul dword ptr [eax+0x10]
 fstp dword ptr [eax+0x28]
 fld st(0)
 fmul dword ptr [eax+0x14]
 fstp dword ptr [eax+0x2c]
 fld st(0)
 fmul dword ptr [eax+0x18]
 fstp dword ptr [eax+0x30]
 fld dword ptr ds:0x5bf680
 fmul dword ptr [ebp+0xc]
 fadd dword ptr ds:0x5bf2f8
 fmulp st(1),st
 fstp dword ptr [eax+0xe8]
# its roll, 0x413109 (24 bytes): += 60*dt (was 2 per frame)
.section .rollp,"ax"
 fld dword ptr ds:0x5bf704
 fmul dword ptr [ebp+0xc]
 mov edx,[ebp+8]
 fadd dword ptr [edx+0x140]
 fstp dword ptr [edx+0x140]
# 0x413146 (24 bytes): -= 60*dt
.section .rollm,"ax"
 fld dword ptr ds:0x5bf704
 fmul dword ptr [ebp+0xc]
 mov eax,[ebp+8]
 fsubr dword ptr [eax+0x140]
 fstp dword ptr [eax+0x140]
# derailed train, 0x4b55f9 (48 bytes): fall speed += pull*dt*30 (was += pull per frame)
.section .train,"ax"
 fld dword ptr ds:0x5c110c
 fmul dword ptr [ebp+0xc]
 mov eax,[ebp+8]
 fadd dword ptr [eax+0xb8]
 fst dword ptr [eax+0xb8]
 fmul dword ptr [ebp+0xc]
 fmul dword ptr ds:0x5bf334
 fadd dword ptr [eax+0x28]
 fstp dword ptr [eax+0x28]
# World Devastator wreck sliding, 0x4b8711 (36 bytes) on the ground: speed *= 1 - 3*dt (was 0.9 per frame)
.section .slide1,"ax"
 mov ecx,[ebp-0x4c]
 fld dword ptr ds:0x5bf38c
 fmul dword ptr [ebp+0xc]
 fsubr dword ptr ds:0x5bf2f8
 fld dword ptr [ecx+0x24]
 fmul st,st(1)
 fstp dword ptr [ecx+0x24]
 fmul dword ptr [ecx+0x2c]
 fstp dword ptr [ecx+0x2c]
# 0x4b8737 (36 bytes) otherwise: speed *= 1 - 1.2*dt (was 0.96 per frame)
.section .slide2,"ax"
 mov ecx,[ebp-0x4c]
 fld dword ptr ds:0x5bf474
 fmul dword ptr [ebp+0xc]
 fsubr dword ptr ds:0x5bf2f8
 fld dword ptr [ecx+0x24]
 fmul st,st(1)
 fstp dword ptr [ecx+0x24]
 fmul dword ptr [ecx+0x2c]
 fstp dword ptr [ecx+0x2c]
# World Devastator suction effect, 0x4bbcb7: timer -= the game's frame time (was 1/30 per frame)
.section .vacuum,"ax"
 fsub dword ptr ds:0x6d021c
