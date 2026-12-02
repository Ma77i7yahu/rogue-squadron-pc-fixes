# Rogue Squadron PC - terrain cell builder 4D57DC: view pyramid fit + bounding box (widescreen option, v3).
#
# Replaces the builder's bounding-box loop 4D57F1..4D58CA in place (same size, falls through to 4D58CB).
# [ebp+8] = 5 points (camera, then the 4 far corners of the view pyramid), 12 bytes each, cell units.
# The builder rasterises the pyramid's faces (4 sides from the camera + the far face as 2 triangles) into
# a fixed 64x64 cell grid without bounds checks; each face also writes the cells' height bounds from its
# plane. The 16:9 view (wider, and 1.16x further) can be too big for the grid.
#   v1 (1.0-1.4, cave 5BEFB4): clamped x and z of each corner separately -> side faces tilted, buildings
#      near the screen edges flickered (Corellia).
#   v2 (unreleased): slid each corner along its own ray -> sides exact, but the far face tilted and
#      overwrote the height bounds near the far end -> distant buildings flickered.
#   v3: the whole pyramid is scaled about the camera by one factor t, so every face keeps its plane (the
#      far face stays parallel to the real far plane). t = min(1, 61 / largest side of the bounding box of
#      all 5 points), the same 61-cell limit as before, but measured over the real footprint instead of
#      camera +-30.5, so it reaches further when the view runs diagonally across the grid.
# Bounding box out: [ebp-8] min x, [ebp-0x58] max x, [ebp-4] min z, [ebp-0x5C] max z (floats).
# Constants: 5BEFF0 = 61.0, 5BEFF4 = 1.0 (old cave block).
    .intel_syntax noprefix
    .text
start:
    push esi
    mov esi, [ebp+8]
    movss xmm0, [esi]                   # min x
    movss xmm1, [esi+8]                 # min z
    movaps xmm2, xmm0                   # max x
    movaps xmm3, xmm1                   # max z
    lea eax, [esi+12]
    mov ecx, 4
box:
    minss xmm0, [eax]
    maxss xmm2, [eax]
    minss xmm1, [eax+8]
    maxss xmm3, [eax+8]
    add eax, 12
    dec ecx
    jnz box

    movaps xmm4, xmm2
    subss xmm4, xmm0                    # x extent
    movaps xmm5, xmm3
    subss xmm5, xmm1                    # z extent
    maxss xmm4, xmm5
.ifdef DIAG                             # measurement build only: needed size -> .conv tail (exe with .conv)
    movss dword ptr ds:0x7FFFFC, xmm4
.endif
    movss xmm5, dword ptr ds:0x5BEFF0   # 61.0
    divss xmm5, xmm4                    # 61 / extent (0 extent gives +inf)
.ifdef RSTORE                           # draw distance test: grid headroom ratio for the next frame
    movss dword ptr ds:RSTORE, xmm5
.endif
    comiss xmm5, dword ptr ds:0x5BEFF4  # fits (t >= 1): leave everything as it is
    jae done_fit
    shufps xmm5, xmm5, 0                # t in all lanes
    movups xmm6, [esi]                  # camera (lane 3 = corner 0 x, unused)
    lea eax, [esi+12]
    mov ecx, 4
fit:
    movups xmm7, [eax]
    subps xmm7, xmm6
    mulps xmm7, xmm5
    addps xmm7, xmm6                    # camera + (corner - camera) * t
    movlps [eax], xmm7                  # x, y
    movhlps xmm7, xmm7
    movss [eax+8], xmm7                 # z (the next point's x is left alone)
    add eax, 12
    dec ecx
    jnz fit
    # the box scales about the camera the same way
    movhlps xmm7, xmm6                  # lane 0 = camera z
    subss xmm0, xmm6
    mulss xmm0, xmm5
    addss xmm0, xmm6
    subss xmm2, xmm6
    mulss xmm2, xmm5
    addss xmm2, xmm6
    subss xmm1, xmm7
    mulss xmm1, xmm5
    addss xmm1, xmm7
    subss xmm3, xmm7
    mulss xmm3, xmm5
    addss xmm3, xmm7
done_fit:
    movss [ebp-8], xmm0
    movss [ebp-0x58], xmm2
    movss [ebp-4], xmm1
    movss [ebp-0x5C], xmm3
    pop esi
    jmp done
    .fill 0xDA - (. - start), 1, 0xCC
done:                                   # = 4D58CB
