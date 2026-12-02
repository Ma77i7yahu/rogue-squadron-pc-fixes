"""Draw distance split tests (2026-12-01): which scaled value delays the opening TIE wave?

  build_split.py <drawdist v3 exe> <out.exe> far      renderer far value [ecx+0x28] only (terrain stock)
  build_split.py <drawdist v3 exe> <out.exe> terrain  terrain pyramid 0x602714 only (far value stock)

Full v3 (build_drawdist.py): hook 0x4D8B97 -> cave 0x800E00 updates s, then writes d*mult*s back to
0x602710, so [ecx+0x28] (1.5d+2) and, next frame, the terrain pyramid (0x4D565C, in 0x4D5543 which runs
before 0x4D8AAF) both use the larger d.

far:     cave 0x800E00 also saves the stock d (0x800F10); exit hook 0x4D8BBB (mov esp,ebp/pop/ret/int3)
         -> jmp 0x800E60 restores 0x602710 before returning, so the terrain keeps the stock distance.
terrain: hook 0x4D8B97 restored to stock; hook 0x4D565C (fld [602710], 6 bytes) -> call 0x800E80:
         s update + fld d*mult*s (0x602710 itself untouched).
"""
import struct, sys

def fo(va):
    if va >= 0x800000: return va - 0x800000 + 0x261A00
    return va - 0x401000 + 0x400

FLD_D = bytes.fromhex("d90510276000")                       # fld [602710]
S, R, MULT, SMIN, SAVE = 0x800F00, 0x800F04, 0x800F08, 0x800F0C, 0x800F10
ONE = 0x5BEFF4
def m(op, a): return op + struct.pack("<I", a)
def call(src, dst): return b"\xe8" + struct.pack("<i", dst - (src + 5))
def jmp(src, dst): return b"\xe9" + struct.pack("<i", dst - (src + 5))

S_UPDATE = b"".join([m(b"\xf3\x0f\x10\x05", S), m(b"\xf3\x0f\x59\x05", R), m(b"\xf3\x0f\x5d\x05", ONE),
                     m(b"\xf3\x0f\x5f\x05", SMIN), m(b"\xf3\x0f\x11\x05", S)])

def put(b, va, data): b[fo(va):fo(va) + len(data)] = data

def main():
    src, dst, mode = sys.argv[1], sys.argv[2], sys.argv[3]
    b = bytearray(open(src, "rb").read())
    assert b[fo(0x4D8B97):fo(0x4D8B97) + 6] == call(0x4D8B97, 0x800E00) + b"\x90", "input is not drawdist v3"
    if mode == "far":
        assert b[fo(0x4D8BBB):fo(0x4D8BBB) + 5] == bytes.fromhex("8be55dc3cc")
        cave = (S_UPDATE + FLD_D + m(b"\xd9\x15", SAVE)            # fld d; fst [save]
                + m(b"\xd8\x0d", MULT) + m(b"\xd8\x0d", S)
                + m(b"\xd9\x15", 0x602710) + b"\xc3")              # fst [602710]; ret
        exitc = (b"\x50" + m(b"\xa1", SAVE) + m(b"\xa3", 0x602710) + b"\x58"   # push eax; restore d; pop eax
                 + bytes.fromhex("8be55dc3"))                      # mov esp,ebp; pop ebp; ret
        assert len(cave) <= 0x60
        put(b, 0x800E00, cave.ljust(0x60, b"\xcc"))
        put(b, 0x800E60, exitc)
        put(b, 0x4D8BBB, jmp(0x4D8BBB, 0x800E60))
    elif mode == "terrain":
        assert b[fo(0x4D565C):fo(0x4D565C) + 6] == FLD_D
        put(b, 0x4D8B97, FLD_D)                                    # far value back to stock
        cave = S_UPDATE + FLD_D + m(b"\xd8\x0d", MULT) + m(b"\xd8\x0d", S) + b"\xc3"
        put(b, 0x800E80, cave)
        put(b, 0x4D565C, call(0x4D565C, 0x800E80) + b"\x90")
    elif mode == "fix":
        # Full v3 rendering, but the sphere-in-view test 0x569100 (20 callers, all game code: spawners,
        # AI, weapons) keeps comparing against the STOCK far value. Its two far checks 0x5691B0 / 0x5693AE
        # (fcomp [esi+0x28]; fnstsw ax = 5 bytes) -> call 0x800EC0: if this camera's far is the value we
        # wrote this frame (FSCALED), compare with FSTOCK instead (other cameras untouched).
        FSCALED, FSTOCK = 0x800F14, 0x800F18
        assert b[fo(0x4D8BBB):fo(0x4D8BBB) + 5] == bytes.fromhex("8be55dc3cc")
        for va in (0x5691B0, 0x5693AE):
            assert b[fo(va):fo(va) + 5] == bytes.fromhex("d85e28dfe0"), hex(va)
        cave = (S_UPDATE + FLD_D + m(b"\xd9\x15", SAVE)            # as v3, plus save the stock d
                + m(b"\xd8\x0d", MULT) + m(b"\xd8\x0d", S)
                + m(b"\xd9\x15", 0x602710) + b"\xc3")
        exitc = (b"\x50" + bytes.fromhex("8b4128") + m(b"\xa3", FSCALED)      # push eax; eax=[ecx+28]; save
                 + m(b"\xd9\x05", SAVE) + m(b"\xd8\x35", 0x5C1540)           # stock far, same ops as game:
                 + m(b"\xd8\x2d", SAVE) + m(b"\xd8\x05", 0x5C1584)           # (d - d/4 + 1) * 2
                 + m(b"\xd8\x0d", 0x5C1530) + m(b"\xd9\x1d", FSTOCK)
                 + b"\x58" + bytes.fromhex("8be55dc3"))                      # pop eax; epilogue
        test = (b"\x50" + bytes.fromhex("8b4628") + m(b"\x3b\x05", FSCALED)  # push eax; eax=[esi+28]; cmp
                + b"\x75\x08" + m(b"\xd8\x1d", FSTOCK) + b"\xeb\x03"         # jne own; fcomp [stock]; jmp
                + bytes.fromhex("d85e28")                                    # own: fcomp [esi+28]
                + b"\x58" + bytes.fromhex("dfe0") + b"\xc3")                 # pop eax; fnstsw ax; ret
        assert len(cave) <= 0x60 and len(exitc) <= 0x60
        put(b, 0x800E00, cave.ljust(0x60, b"\xcc"))
        put(b, 0x800E60, exitc)
        put(b, 0x800EC0, test)
        put(b, 0x4D8BBB, jmp(0x4D8BBB, 0x800E60))
        for va in (0x5691B0, 0x5693AE):
            put(b, va, call(va, 0x800EC0))
    elif mode in ("fix2", "fix3", "fix4"):
        # fix4 (v7) = fix3 + (c) game-logic callers (FLAG 0) compare against min(own far, stock far) instead
        # of "stock only if own == this frame's scaled far": camera copies (0x5626F7.. copy +0x28) keep an
        # older scaled far when d changes per frame (Corellia altitude blend / s) -> TIE Bombers late at 1:30.
        # (d) in cutscenes the terrain uses the v1.4 path: v1 corner clamp (hook 0x4D5723 -> 0x800C00, consts
        # 0x800DF0) + stock pyramid bbox loop copied to 0x800C50 (hook 0x4D57F1 -> dispatcher 0x800D30);
        # terrain v3 left near ground black in the Corellia ending cutscene. 4th arg = v1.4 exe (source).
        # fix3 (v6) = fix2 + (a) 10 more draw callers get the long range: render-list callbacks registered
        # via 0x46DB96 (0x480FCA 0x484172 0x484B83 0x48545C 0x4875BF 0x4C2EF7 0x4C342F 0x4C381E 0x4C5E9C) and
        # the terrain structure (city building) draw 0x4CDDC2 (fn 0x4CD807 <- 0x4CC990, pushed by terrain
        # render 0x4D51BC); stock stays for 0x4015F6 0x42C245 0x44380B 0x487C74 (game logic / spawns).
        # (b) no scaling while a cutscene runs: byte 0x7041CF = 1 from cutscene start 0x429778 (0x429861)
        # until its end (0x42A024) -> Corellia ending cutscene black ground (stock cutscenes are fine).
        # v5 = fix + model drawing keeps the LONG range. The 6 callers of 0x569100 in the model draw code
        # (0x4716C7, 0x4717B4, 0x471807, 0x4719BB, 0x471A43, 0x473C28) call RW (0x800F40), which sets FLAG=1;
        # every other caller enters through the hooked entry (0x569100 -> 0x800EE0), which sets FLAG=0.
        # The far test cave (0x800F60) uses the stock far only when FLAG == 0.
        FSCALED, FSTOCK, FLAG = 0x800F14, 0x800F18, 0x800F1C
        RENDER = (0x4716C7, 0x4717B4, 0x471807, 0x4719BB, 0x471A43, 0x473C28)
        if mode in ("fix3", "fix4"):
            RENDER += (0x480FCA, 0x484172, 0x484B83, 0x48545C, 0x4875BF,
                       0x4C2EF7, 0x4C342F, 0x4C381E, 0x4C5E9C, 0x4CDDC2)
        ENTRY_ORIG = bytes.fromhex("83ec205657")                   # sub esp,20; push esi; push edi
        assert b[fo(0x569100):fo(0x569105)] == ENTRY_ORIG
        assert b[fo(0x4D8BBB):fo(0x4D8BBB) + 5] == bytes.fromhex("8be55dc3cc")
        for va in (0x5691B0, 0x5693AE):
            assert b[fo(va):fo(va) + 5] == bytes.fromhex("d85e28dfe0"), hex(va)
        for va in RENDER:
            assert b[fo(va):fo(va) + 5] == call(va, 0x569100), hex(va)
        cave = (S_UPDATE + FLD_D + m(b"\xd9\x15", SAVE) + m(b"\xd8\x0d", MULT) + m(b"\xd8\x0d", S)
                + m(b"\xd9\x15", 0x602710) + b"\xc3")
        if mode in ("fix3", "fix4"):
            stockd = FLD_D + m(b"\xd9\x15", SAVE) + b"\xc3"                  # fld d; fst [save]; ret
            cave = (m(b"\x80\x3d", 0x7041CF) + b"\x00" + b"\x75" + bytes([len(cave)])  # cutscene -> stock
                    + cave + stockd)
        exitc = (b"\x50" + bytes.fromhex("8b4128") + m(b"\xa3", FSCALED)
                 + m(b"\xd9\x05", SAVE) + m(b"\xd8\x35", 0x5C1540) + m(b"\xd8\x2d", SAVE)
                 + m(b"\xd8\x05", 0x5C1584) + m(b"\xd8\x0d", 0x5C1530) + m(b"\xd9\x1d", FSTOCK)
                 + b"\x58" + bytes.fromhex("8be55dc3"))
        own = bytes.fromhex("d85e28")                                # fcomp [esi+28]
        stock = m(b"\xd8\x1d", FSTOCK) + b"\xeb" + bytes([len(own)])  # fcomp [stock]; jmp done
        chk2 = bytes.fromhex("8b4628") + m(b"\x3b\x05", FSCALED) + b"\x75" + bytes([len(stock)])
        if mode == "fix4":                                           # eax=[esi+28]; cmp eax,[stock]; jle own
            chk2 = bytes.fromhex("8b4628") + m(b"\x3b\x05", FSTOCK) + b"\x7e" + bytes([len(stock)])
        chk1 = m(b"\x80\x3d", FLAG) + b"\x00" + b"\x75" + bytes([len(chk2) + len(stock)])  # cmp byte [flag],0; jne own
        test = b"\x50" + chk1 + chk2 + stock + own + b"\x58" + bytes.fromhex("dfe0") + b"\xc3"
        entry = m(b"\xc6\x05", FLAG) + b"\x00" + ENTRY_ORIG + jmp(0x800EE0 + 12, 0x569105)
        rw = m(b"\xc6\x05", FLAG) + b"\x01" + ENTRY_ORIG + jmp(0x800F40 + 12, 0x569105)
        assert len(test) <= 0x40 and len(entry) <= 0x20 and len(cave) <= 0x60
        put(b, 0x800E00, cave.ljust(0x60, b"\xcc"))
        put(b, 0x800E60, exitc)
        put(b, 0x800F60, test)
        put(b, 0x800EE0, entry)
        put(b, 0x800F40, rw)
        put(b, 0x4D8BBB, jmp(0x4D8BBB, 0x800E60))
        for va in (0x5691B0, 0x5693AE):
            put(b, va, call(va, 0x800F60))
        put(b, 0x569100, jmp(0x569100, 0x800EE0))
        for va in RENDER:
            put(b, va, call(va, 0x800F40))
        if mode == "fix4":
            ref = open(sys.argv[4], "rb").read()
            CUT, CLAMP, LOOP, DISP, VEC = 0x7041CF, 0x800C00, 0x800C50, 0x800D30, 0x800DF0
            clamp_v1 = bytearray(ref[fo(0x5BEFB4):fo(0x5BEFB4) + 57])
            assert clamp_v1[:5] == bytes.fromhex("b8a4086500") and clamp_v1[-1] == 0xC3
            assert clamp_v1.count(struct.pack("<I", 0x5BEFF0)) == 2
            clamp_v1 = clamp_v1.replace(struct.pack("<I", 0x5BEFF0), struct.pack("<I", VEC))
            loop = ref[fo(0x4D57F1):fo(0x4D57F1) + 0xDA]
            assert loop[:6] == bytes.fromhex("8b45088b0889") and loop[-5:] == jmp(0x4D58C6, 0x4D5817)
            assert b[fo(0x4D5723):fo(0x4D5723) + 6] == FLD_D.replace(struct.pack("<I", 0x602710), struct.pack("<I", 0x703FB4))
            assert b[fo(0x4D57F1):fo(0x4D57F1) + 8] == bytes.fromhex("568b7508f30f1006")
            skip = m(b"\xd9\x05", 0x703FB4) + b"\xc3"                  # fld [703FB4]; ret (stock op)
            body = bytes(clamp_v1[:-7])                               # v1 clamp loop without fld/ret
            cc = m(b"\x80\x3d", CUT) + b"\x00" + b"\x74" + bytes([len(body)]) + body + skip
            assert len(cc) <= LOOP - CLAMP
            put(b, CLAMP, cc)
            lp = loop + jmp(LOOP + 0xDA, 0x4D58CB)                     # rel32s in the loop are internal
            put(b, LOOP, lp)
            assert LOOP + len(lp) <= DISP
            disp = (m(b"\x80\x3d", CUT) + b"\x00" + b"\x0f\x85" + struct.pack("<i", LOOP - (DISP + 13))
                    + bytes.fromhex("568b7508f30f1006") + jmp(DISP + 21, 0x4D57F9))
            put(b, DISP, disp)
            put(b, VEC, struct.pack("<4f", 30.5, 1e30, 30.5, 1e30))
            put(b, 0x4D5723, call(0x4D5723, CLAMP) + b"\x90")
            put(b, 0x4D57F1, jmp(0x4D57F1, DISP) + b"\x90\x90\x90")
    else:
        sys.exit("mode: far | terrain | fix | fix2 | fix3 | fix4")
    open(dst, "wb").write(b)
    print("wrote", dst, mode)

if __name__ == "__main__":
    main()
