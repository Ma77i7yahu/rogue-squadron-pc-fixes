# Star Wars: Rogue Squadron 3D (PC) – Widescreen and Flight Mods

Optional fixes and improvements for the PC version of **Star Wars: Rogue Squadron 3D**: 16:9 widescreen, a longer draw distance, the game's 3dfx Glide renderer (through a Glide wrapper), stick deadzone and response fixes, aim assist removal or laser auto-convergence, a single orange crosshair, bigger HUD numbers, a one-life hard mode, a sunset sky for Defection at Corellia and a fix for its missing probe droid radio line, a playable T-16 Skyhopper, any craft on the airspeeder missions and on Rescue on Kessel, and more. Version 3.0 adds the **complete package**: new skies, lighting and haze across the missions, redrawn cockpits, sun shadows, a collision fix and many mission fixes, as one option. Each mod can be turned on or off on its own, and the installer keeps a backup so you can change options or undo everything at any time.

**This is a patch only.** The package and HD texture files hold only the differences from your own copy of the game, and don't work without it. You need your own copy of the game.

## Download

**New in 3.0.5:** fixes a crash after "Mission Complete" with Glide, the camera that fell behind your craft and the shaking enemies at high frame rates. Glide with dgVoodoo 2 now runs at up to 120 Hz. If you play with Glide, please update.

**Fixed in 3.0.4:** with Glide and dgVoodoo 2, the picture was too dark in every mission.

**New in 3.0.3:** turn off the tougher probe droids or the extra TIE Bombers on Barkhesh if the complete package is too hard, and an optional 4K supersampling setting for Glide.

**If you have 3.0 or 3.0.1, please update.** In 3.0 the complete package was broken with Direct3D, the default (`mat_ids[num]!=0xFFFF` error, black and white checks, crashes). In 3.0.1 the Glide setup steps could give a black screen. The HD textures file hasn't changed.

Get the latest version from the [**Releases**](https://github.com/Ma77i7yahu/rogue-squadron-pc-fixes/releases/latest) page. Pick the one that matches your copy of the game:

| Your copy | Download | Instructions |
|---|---|---|
| CD, with the official v1.2 update | `RogueSquadronMods-CD-v3.0.5.zip` | [README-CD](docs/README-CD.md) |
| Steam | `RogueSquadronMods-Steam-v3.0.5.zip` | [README-Steam](docs/README-Steam.md) (unwrap the exe with Steamless first) |
| GOG | `RogueSquadronMods-GOG-v3.0.5.zip` | [README-GOG](docs/README-GOG.md) (read the joystick note before creating a pilot) |

**Optional:** `RogueSquadronHDTextures.pak` (147 MB) on the same page adds sharper ground, craft and building textures. Put it next to the installer.

Each zip holds the installer, the complete package (`RogueSquadronPackage.pak`), its README, `PATCHES.txt` and `Switch Corellia sky.cmd` (flips Defection at Corellia between the sunset option and the stock night look). The installer checks your exe's MD5 and won't touch a version it doesn't recognise. `SHA256SUMS.txt` on the release page lets you check your download.

## The mods

| Mod | Default | Status |
|---|---|---|
| **Complete package** (new in 3.0) | Off | Flown with HD textures and Glide on the CD version; with Direct3D all 16 main missions load (3.0.1), not flown through |
| HD textures (separate download) | Off | Tested with Glide |
| Tougher probe droids (needs the package; can be turned off from 3.0.3) | On with the package | On: tested. Off: puts the original droid code back, not flown to the end |
| Extra TIE Bombers on Barkhesh (needs the package; can be turned off from 3.0.3) | On with the package | On: tested. Off: checked in the mission, not flown to the end |
| Joystick fix for Windows 10 and 11 | On | Tested on the CD version |
| Camera and shake fix for high frame rates | On | Flown with Glide at 60 and 120 Hz; with Direct3D checked by program only |
| Remove per-craft stick deadzones | On | Tested |
| Remove aim assist (all craft except the Falcon) | On | Tested |
| Remove aim assist for the Millennium Falcon | Off | Tested |
| Laser auto-convergence (replaces aim assist) | Off | Tested |
| Rogue Leader style flight + tight-turn button | Off | Tested |
| Faster lasers | Off | Tested |
| Linear stick response | On | Tested |
| Small stick movement fix | On | Tested |
| Higher airspeeder ceiling | On | Tested |
| 16:9 widescreen (Hor+) | On | Tested at 1920 x 1080 |
| Draw distance x1.5 (needs widescreen) | Off | Tested on Corellia and other missions |
| 3dfx Glide renderer (needs a Glide wrapper) | Off | Tested with dgVoodoo 2.55 and nGlide 2.10 at 856 x 480 |
| 4K supersampling (needs Glide with dgVoodoo 2) | Off | Tested with dgVoodoo 2.55 on an RTX 3060 |
| T-16 Skyhopper as a selectable craft | Off | Tested in full missions (1.3 changes tested) |
| Any craft on the airspeeder missions | Off | Tested on mission 7 and one other |
| Any craft on Rescue on Kessel, all with the ion cannon | Off | Tested |
| Killable Imperial landing craft (The Search for the Nonah) | Off | Tested |
| Kasan Moor's biography always reachable | On | Tested |
| Game over returns to mission select | Off | Tested |
| Every craft repairs itself | Off | Tested |
| Single solid orange crosshair | On | Tested |
| Bigger, centred HUD numbers | On | Tested at 1920 x 1080 |
| One life (hard mode) | Off | Tested |
| Sunset sky and lighting on Defection at Corellia | Off | Tested (full mission and ending cutscene) |
| Probe droid radio line always plays on Defection at Corellia | On | Tested |

What each one changes, and how, is explained in the README for your version.

## What's in this repo

- `docs/`: the README for each version (the same files as in the zips).
- `PATCHES.txt`: every changed byte with its file offset, virtual address, old and new value, and disassembly. Use it to apply the mods by hand or to port them.
- `src/`: the installer's C# source, the patch generator and the assembly source of the code caves. See [BUILDING.md](BUILDING.md).
- `test/`: the test tools used to check the installer's output.

## Licence

The code, patches and documentation here are under the [MIT licence](LICENSE): reuse or port them freely, with credit. The game itself isn't covered.

## Disclaimer

Unofficial fan-made mods, not affiliated with or endorsed by Lucasfilm, LucasArts, Disney, Factor 5, Steam or GOG. Star Wars and Rogue Squadron are trademarks of their owners. No game files are distributed here. Use at your own risk, and keep the backups the installer makes.
