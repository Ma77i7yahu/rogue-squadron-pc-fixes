# Building

You don't need any of this to install the mods. It's for anyone who wants to rebuild the installer or port the patches.

## Installer only

`src/PatchData.cs` already holds every patch, so the installer builds with the C# compiler that ships with Windows (.NET Framework 4):

```
cd src
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize /out:RogueSquadronModInstaller.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /resource:exe.bin,Exe.bin Installer.cs Package.cs PatchData.cs BundleMenu.cs CorData.cs
```

Add `/define:STEAM` or `/define:GOG` for the Steam or GOG build.

## Regenerating the patches

`src/build.cmd` runs `gen.py` first, which rebuilds `PatchData.cs` and `PATCHES.txt` by comparing a set of tested variant exes against the original v1.2 exe. Those exes are modified copies of the game's exe, so they aren't in this repo. The `build_*.py` scripts produce them from the original exe and the assembly in `src/caves/`. The crosshair, HUD numbers and one-life options are the exception: `gen.py` doesn't know them, so their bytes were added to `PatchData.cs` by hand (the crosshair from `build_gunsight.py`, the other two are listed in `PATCHES.txt`). Keep those blocks if you regenerate.

Version 1.4 adds one more hand-written block, `falconaim` (the Millennium Falcon turrets' 27° target cone, VA 0x417276, set to 2.0 like the other craft's cones), and changes the `nonah` health value to 8,000.

Version 1.3's options (Kessel, airspeeder missions, Nonah landing craft, Kasan Moor's biography, game over to mission select, and the T-16 update) are hand-written blocks too, generated once by `src/v13pkg/mkdata.py` from the tested exes. The scripts in `src/v13/` are the patches those exes were made with, one per change (`pex.py` is their PE helper; Python with the `capstone` module). Some were later tuned by argument: the Nonah landing craft ended at 10,000 health (8,000 from version 1.4) and the T-16 aim value at -0.025. `PatchData.cs` and `PATCHES.txt` hold the final bytes. `src/v13pkg/mkorig.py` rebuilds the original exe from an installer-built exe by reverting its patches. `test/livediff.cs` builds an option set with an installer and lists every byte that differs from a given exe.

Version 1.6 adds the `drawdist` block and `DrawDistCave` (the code caves at VA 0x800C00-0x800FFF), written by `src/drawdist/gen_drawdist.py` from the exe that was flown and confirmed: it takes the bytes that differ from the same install without draw distance, with the old values of original + widescreen, and checks no other option touches them. `src/drawdist/mk_patches_dd.py` appends the `[drawdist]` listing to `PATCHES.txt`. The exe itself was made in steps, each script's docstring explains its change: `build_terrain.py` (terrain box loop with the grid fit, "terrain v3") -> `build_drawdist.py` (view distance x1.5 with the grid-fit factor) -> `build_split.py` modes `fix`..`fix4` (the view test 0x569100 keeps the stock far for game logic such as TIE spawning, the long range for drawing, stock terrain in cutscenes) -> `build_pool.py` (terrain pieces x5) -> `build_spawn.py` (level object spawn range x1.5). The installer places the caves in the free tail of the `.t16` section when laser convergence and the T-16 are both installed, and otherwise appends a `.dd` section that maps that address; `test/ddlayout.cs` builds all four section layouts.

Version 2.0 reworks the Corellia sky option. Its game-data part is `CorData.Blob` in `src/CorData.cs`: every byte run that differs between the stock `DATA\OUT\DATA.DAT` and the tested sunset copy (lights block, Corellia's terrain texture palettes, and sky 6's model and textures copied over sky 3 with a recoloured horizon strip), gzipped, written by `src/v20/mkcordata.py <stock DATA.DAT> <sunset DATA.DAT> CorData.cs`. That sunset copy was made with `src/terrain/corellia_light.py` (lights), `src/terrain/corellia_colour.py` (palettes and building light, final values = its defaults) and `src/sky/corellia_skycopy.py` (sky copy, `198,156,110`); `src/sky/corellia_haze.py` sets the exe's horizon and fog colour, and `src/terrain/textures.py` decodes the terrain textures. The installer's `/corellia [on|off]` command line (used by `Switch Corellia sky.cmd`) is tested by `test/clitest.cs`. The radar wedge fix in the Glide option is a single 12-byte run, documented in `PATCHES.txt`.

The scripts were written for one machine, so check the paths at the top of each before running them:

- `GAME`: the Rogue Squadron folder holding the exes.
- `BIN`: a MinGW-w64 toolchain (`as`, `objcopy`, Python), for example from MSYS2.

## Tests

`test/harness.cs` and `test/gogtest.cs` load the installer by reflection and compare its output exes against known-good builds. `test/combotest.cs` builds random option sets with the CD, Steam and GOG installers, checks the three agree apart from each version's known bytes, and checks the installer reads every option back from the exe it built. `test/uia.ps1` holds small helpers for driving the installer's window.

Version 2.1 adds two small patches, both documented in `PATCHES.txt`: the trooper colour fix inside the Glide option (6 constant edits in the Glide animated-sprite frame code; standalone script `src/glide/sprite_palette.py`) and the "probeline" option for Defection at Corellia (a hook in the level init plus a cave in an unused function; standalone script `src/probeline/probe_line.py`, which also documents the mission event system it uses). `test/combotest.cs` covers the new option.

Version 3.0 adds the complete package. `src/Package.cs` installs it. `src/exe.bin` holds its exe changes and is built into the installer; `RogueSquadronPackage.pak` and `RogueSquadronHDTextures.pak` (on the release page) hold the game-data differences. They were made by comparing finished game files with the originals; neither those files nor the scripts that made them are in this repo. `test/pkgtest.cs` tests installing, switching, upgrading from 2.1 and undoing; `test/check_exe.cs` checks the option combinations.

Version 3.0.1 changes 7 bytes in `src/exe.bin`'s patch list (VA 0x572576, file offset 0x171976). The game's Direct3D texture creator (0x5724B0) refuses textures with more than one mipmap level, and the package's textures have several. It now always counts one level, so Direct3D uses the full-size picture only, as in the original game. When testing a release, start it with both renderers: `-d -1` on the command line picks the first Glide device, and `-d 1` picked Direct3D on a PC with one Glide device.

Version 3.0.2 only changes the installer and the README: with the complete package and the Glide option, `FixVoodoo` in `src/Installer.cs` creates `dgVoodoo.conf` in the game folder if there isn't one. With dgVoodoo's default texture memory the package shows a black screen. Before a release, follow the README's steps on a clean copy of the game with a fresh dgVoodoo download.

Version 3.0.3 adds two package switches and one Glide setting. `probedroids` puts the original probe droid code back. `barkbombers` is a flag byte read by `src/barkswitch/barkswitch.s` (code at VA 0x942900, hooked at 0x4CAB84 where a level's object list has just been read): when it's off, the nine extra bombers wait for a start flag that nothing on Barkhesh sets. Don't shorten the object list instead; the game crashes while loading. `glide4k` only edits `dgVoodoo.conf`: `Resolution` under `[Glide]`, and `ScalingMode = stretched_ar`, because with dgVoodoo's default scaling mode the display can switch to a mode that only some graphics drivers offer. `test/check_exe.cs` covers the two package switches.

Version 3.0.4 only changes the installer and the READMEs. The game asks Glide for gamma 1.3, and in full screen dgVoodoo 2.55 only applies it with `InheritColorProfileInFullScreenMode = true` under `[General]`. `SetGamma` in `src/Installer.cs` sets that line in every Glide install, and `dgVoodoo.conf` is now also created without the complete package.

Version 3.0.5 adds the `camshake` option (`src/camshake`: `fix.s` and `camjit.py` for the camera and the shaking, `fix2.s` and `fix2.py` for the other per-frame effects; `test.c` and `test2.c` run the patched code at 24 to 240 frames per second). Its bytes are in `PatchData.cs` and, for the complete package, in `exe.bin`. All of it is rewritten in place, without a code cave. The Glide option gains `FilmFix` (`src/glidebar/bar.s`): the Glide screen lock at VA 0x577A00 added the top black bar's height ([0x72E078]) to the address it returned, so a 640 x 480 picture drawn after a letterboxed ending ran past the end of the buffer (access violation at 0x4EA2B0). v1.2 corrected the same thing in the Direct3D lock (0x57C489). It's now only added when the screen is read back. `Package.TintSand` changes Mos Eisley's ambient and sun colour after `DATA.DAT` has been built and checked (`src/sandtint`), so the `.pak` files are still the 3.0 ones. `SetRate` writes the refresh rate to `dgVoodoo.conf`; dgVoodoo 2.55 ignores `refrate` unless `EnumerateRefreshRates = true` is set too. `CheckFilms` looks at the `Source Dir` value the game reads its menu films from (HKLM, 32-bit view, `LucasArts\Rogue Squadron\v1.0`).
