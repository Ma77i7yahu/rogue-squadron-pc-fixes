# barkswitch: runs when a level's mission list has been read (hook 0x4CAB84, eax = list). Flag bytes: 0 = on (the package's list), 1 = off (original).
# Only acts on the package's Barkhesh list (89 objects, name table at 0xCEB0).
.intel_syntax noprefix
.text
.globl _start
_start:
 cmp dword ptr [eax],89
 jne 9f
 cmp dword ptr [eax+0x44],0xCEB0
 jne 9f
 cmp byte ptr ds:[0x942980],0
 je 1f
 lea edx,[eax+0x42F0]                # the nine extra bombers (objects 80-88): wait for start flag 127, which nothing sets, instead of 32-34
 push 9
 pop ecx
3:
 mov dword ptr [edx],127
 add edx,0x124
 dec ecx
 jne 3b
 inc ecx
 mov dword ptr [eax+0xC688],ecx      # last-ditch wave: one bomber in total,
 mov dword ptr [eax+0xC68C],ecx      # one at a time
1:
 cmp byte ptr ds:[0x942981],0
 je 9f
 lea edx,[eax+0x798]                 # E3_probe1-4: original sight cone, sight range and fire range
 push 4
 pop ecx
2:
 mov dword ptr [edx+0xA0],0x42B40000
 mov dword ptr [edx+0xA4],0x44FA0000
 mov dword ptr [edx+0xAC],0x41F00000
 add edx,0xEC
 dec ecx
 jne 2b
9:
 mov eax,dword ptr ds:[0x703FC0]
 push 0x4CAB89
 ret
