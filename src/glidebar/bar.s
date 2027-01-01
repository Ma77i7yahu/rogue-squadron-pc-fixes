# Glide screen lock 0x577A4C..0x577AB2: skip the black-bar offset when the lock is for WRITING (film/menu player draws all 480 rows); reading back (bl=0x80) keeps it
.intel_syntax noprefix
.text
 mov eax,[esp+0x10]
 xor ecx,ecx
 test bl,bl
 je 1f
 movsx ecx,word ptr ds:[0x72e078]
 imul ecx,eax
1: add ecx,[esp+0xc]
 mov byte ptr ds:[0x6d12f8],bl
 mov [esi],ecx
 mov edx,dword ptr ds:[0x7907e0]
 mov [esi+4],edx
 mov [esi+8],eax
 mov dword ptr [esi+0xc],4
 mov dword ptr [esi+0x10],0x05050b10
 mov dword ptr [esi+0x14],0x00050006
 mov byte ptr [esi+0x18],0
 pop esi
 mov al,1
 pop ebx
 add esp,0x14
 ret
