# Star Wars: Rogue Squadron 3D (PC, Steam version) – Widescreen and Flight Mods

Optional fixes for the **Steam** release of **Star Wars: Rogue Squadron 3D**. Each one can be turned on or off on its own. All of them are changes to `Rogue Squadron.EXE`, except the in-game toggle for laser convergence, which edits `Bundle.002` (backed up first), and the Corellia sunset option's sky, lighting and colours in `DATA\OUT\DATA.DAT`, which are put back when you turn it off. The CD and GOG versions have their own installers.

## Installing

The Steam exe is the v1.2 exe wrapped in Steam's DRM, which encrypts the game code on disk, so it has to be unwrapped once with Steamless first:

1. Install the game in Steam, press **Play** once and wait for the main menu, then quit the game. Don't skip this, and do it again if you ever reinstall: Steam only tells Windows where the game's menu films are when you press Play. Without that, the game stops on a black screen with music after the logo.
2. Download [Steamless](https://github.com/atom0s/Steamless/releases) (tested with v3.1.0.5) and unzip it anywhere.
3. Run `Steamless.exe`, select `...\steamapps\common\RogueSquadron\ROGUE\Rogue Squadron.EXE` and click **Unpack File**. It saves `Rogue Squadron.EXE.unpacked.exe` next to it.
4. Rename `Rogue Squadron.EXE` to `Rogue Squadron.steam.EXE` (keep it), then rename `Rogue Squadron.EXE.unpacked.exe` to `Rogue Squadron.EXE`. Don't use the name `Rogue Squadron.original.EXE` for Steam's exe: the installer uses that name for its own backup of the unwrapped exe (if it finds Steam's exe there, it renames it to `Rogue Squadron.original-old.EXE`).

Then install the mods:

1. Run `RogueSquadronModInstaller-Steam.exe`. If it's inside the `ROGUE` folder it finds the game on its own. Otherwise, click **Browse…** and pick the folder that holds `Rogue Squadron.EXE`.
2. Tick the options you want. Point at any option to see what it does.
3. Click **Install selected**.
4. If you chose widescreen, start the game, open **Options → Video** and select the widescreen resolution. It replaces 1280 x 1024 in the list. If you also chose the Glide renderer, select 856 x 480 instead.

On first use the installer saves the unwrapped exe as `Rogue Squadron.original.EXE` (and `Bundle.002` as `Bundle.002.original` when you choose laser convergence). Every later install rebuilds the exe from that backup, so you can run the installer again at any time to change options. It shows the options that are installed now. **Restore original game** removes everything (it puts back the unwrapped exe; to get Steam's own exe back, use **Verify integrity of game files** in Steam).

The installer only accepts the Steam exe unwrapped with Steamless (2,492,928 bytes, MD5 `6684A72BDB34BB9657815740CBCF52CB`) or a folder holding that backup. That exe is identical to the CD v1.2 exe apart from Steam's own no-CD change, which none of the mods touch. A Steam update or **Verify integrity of game files** puts the wrapped exe back; just repeat the steps above. Close the game before installing.

## New in 3.0.5
**Crash after "Mission Complete" with Glide fixed.** The game could crash as it returned to the hangar after a mission. The ending has black bars at the top and bottom, and the game forgot about them when it drew the next full-screen picture: it started 70 rows too low and ran past the end of the screen's memory. That's a mistake in the original game. The official 1.2 update corrected it for Direct3D, but not for Glide. The fix is part of the Glide option. The crash was rare and couldn't be repeated at will, so if it still happens to you, please report it.

**Camera and shake fix for high frame rates is a new option**, on by default. The game was made for about 30 frames per second. On a fast PC the outside camera slowly fell behind your craft, TIE fighters and probe droids shook too fast, and the dust from shots hitting the ground swelled into huge clouds. They now look the same at any frame rate. It needs no extra files.

**Glide with dgVoodoo 2 now runs at your screen's refresh rate, up to 120 Hz.** The game always asks for 60 Hz. The installer adds your screen's rate to `dgVoodoo.conf` (`refrate` under `[Glide]`, and `EnumerateRefreshRates = true` under `[General]`). If you already set a rate there, it's kept. To go back to 60 Hz, set `refrate:60`.

**Warmer sand on Mos Eisley.** With the complete package, sand in shadow was a cold grey, almost like asphalt. It now has a slight brown tinge. Sunlit sand, the sky and the craft look as before.

**The installer checks the game's menu films.** The game finds them through a Windows setting, and when that's missing it stops on a black screen with music after the logo. The installer now tells you, and where it can, offers to repair it (Windows asks for permission).

To update, close the game, run this installer on your game folder and click install. It keeps your options and HD textures. The two `.pak` files haven't changed.

## Fixed in 3.0.4
**Glide with dgVoodoo 2 was too dark in full screen.** The game asks Glide to brighten the picture, and dgVoodoo only does that when `InheritColorProfileInFullScreenMode = true` is set in `dgVoodoo.conf`. The file the installer has created since 3.0.2 didn't have that line, so every mission was too dark, most of all in the shadows. The installer now sets it, also in a `dgVoodoo.conf` you already have (your first file is kept as `dgVoodoo.conf.original`). To update, run this installer and click install. Direct3D and nGlide aren't affected by this setting.

## New in 3.0.3
**Tougher probe droids is now its own option**, on by default with the complete package. The change has been in the package since 3.0, but these notes didn't mention it: every probe droid turns to face its target and goes for you first when you're in range. In the original, many ignored you. Untick it to get the original probe droids back.

**Extra TIE Bombers on Barkhesh is also its own option**, on by default with the complete package. Since 3.0, Barkhesh has had three more waves of three TIE Bombers attacking the convoy in the canyon, and a second bomber in the last attack. Untick it if the mission is too hard: you then get the original number of bombers.

**4K supersampling is a new option** for Glide with dgVoodoo 2, off by default. dgVoodoo draws the picture at 3840 x 2160 and shrinks it to your screen, so on a 1920 x 1080 screen edges are cleaner and the ground stays sharp much further away. It's four times the work for the graphics card. An RTX 3060 has plenty to spare; if the game gets slow, run the installer again and untick it.

The two `.pak` files haven't changed.

## Fixed in 3.0.2
**Glide with dgVoodoo 2 could show a black screen** if you followed the setup steps in 3.0.1. The game needs more texture memory than dgVoodoo gives it by default, and the installer only raised it if `dgVoodoo.conf` was already in the game folder. dgVoodoo 2.55 doesn't come with that file. The installer now creates it. If you have a black screen with Glide, run this installer again. Direct3D isn't affected.

## Fixed in 3.0.1
**The complete package now works with Direct3D**, which is what you get unless you tick the Glide option. In 3.0:
- with HD textures, the game stopped with `Assertion failed! ... world_pc.c, Line: 53, mat_ids[num]!=0xFFFF`
- without HD textures, craft and buildings were covered in black and white checks, and the game could crash as a mission started

To update, run this installer over 3.0 and click install. The two `.pak` files are the same as in 3.0, so you don't need to download the HD textures again.

## New in 3.0: the complete package
Everything made for the game since 2.1, as one option. It comes as `RogueSquadronPackage.pak`, which must sit next to the installer (it's in the same zip).

**What's in it**
- **Skies and light:** new skies, lighting, haze and distant landscapes across the missions, from a frozen Hoth morning to a dusk on Gerrard V and an ash night on Sullust. The far hills fade into the haze instead of popping up.
- **Sun shadows** under buildings and objects (can be turned off).
- **Cockpits:** redrawn cockpits for all craft with working displays, and a live bomb camera in the Y-wing. In cockpit view, hold the bomb button and let go to drop; the console screen shows where it will land. In the outside views, holding it still opens the full bombing view.
- **Collision fix:** craft crashed into buildings and terrain they should have missed, mostly in cockpit view and while rolling, because the game tested the wrong points.
- **Mission fixes:** cutscenes that crashed or showed the wrong thing, objects you could fly through, buildings on the wrong side on the radar, enemies shooting through walls, things vanishing at the screen edges, and more.
- **Flight:** updated steering, and X-Wing Alliance style flight in cockpit view (each can be turned off).
- **Extras:** front and rear radar scopes, targeting keys (T next, Y previous, R nearest, E attacking you), tougher TIE pilots, tougher probe droids and extra TIE Bombers on Barkhesh (each can be turned off).
- **Included from the list below:** joystick fix, no per-craft deadzones, laser auto-convergence, Rogue Leader style flight, faster lasers, linear stick, small stick movement fix, widescreen, draw distance x1.5, T-16, any craft on the airspeeder and Kessel missions, Kasan's biography, orange crosshair, Corellia sunset (in a newer version) and the probe droid line. The rest stay your choice.

**What you need**
- A full installation of the game, with `DATA\OUT\DATA.DAT` on the hard disk (31,670,192 bytes, MD5 `E4D1D1F16F6EB5CE0E2B3E482C7CE9FE`). A Corellia sunset from version 1.9 to 2.1 is fine.
- About 300 MB of free disk space, or 800 MB with the HD textures.
- **Glide with dgVoodoo 2 is recommended.** That's how the package was made and played. The game needs more Glide texture memory than dgVoodoo's default, or the screen stays black. The installer sets this in `dgVoodoo.conf` in the game folder (`NumberOfTMUs = 2`, `MemorySizeOfTMU = 65536`), along with the brightness setting (`InheritColorProfileInFullScreenMode = true`) and your screen's refresh rate (up to 120 Hz), and creates the file if it isn't there.

**Setting up dgVoodoo 2**
1. Download [dgVoodoo 2.55](https://github.com/dege-diosg/dgVoodoo2/releases/download/v2.55/dgVoodoo2_55.zip). That's the version the package was made with; newer ones aren't tested with it.
2. Copy these files from the zip into the game folder, next to `Rogue Squadron.EXE` (the files only, not their folders): `DDraw.dll` and `D3DImm.dll` from `MS`, and `Glide2x.dll` from `3Dfx`.
3. Run this installer, tick **Use the game's 3dfx Glide renderer** as well as the complete package, and install. It creates `dgVoodoo.conf` in the game folder, set to your screen's full resolution with 4x antialiasing. For a sharper picture on a strong graphics card, also tick **4K supersampling**. If the file is already there, the installer only changes the Glide texture memory, the brightness setting (`InheritColorProfileInFullScreenMode`), the refresh rate (if none is set yet) and, for the 4K option, `Resolution` and `ScalingMode`.
4. In the game, open **Options → Video** and select **856 x 480**. That's right even on a 1920 x 1080 or 4K screen: dgVoodoo draws the picture at your screen's resolution.

To change dgVoodoo's settings later, edit `dgVoodoo.conf` in the game folder with Notepad. If you use `dgVoodooCpl.exe` instead, make sure the game folder is selected at the top. By default it can save to a Windows user folder, which the game ignores once it has its own file.

If you play with Direct3D instead, select the widescreen resolution (for example 1920 x 1080) in **Options → Video**. Installing the mods doesn't select it for you.

**HD textures (optional, separate download).** Put `RogueSquadronHDTextures.pak` next to the installer as well and tick "HD textures". These are the game's own textures for the ground, craft and buildings, sharpened with AI to four times the detail. Without them those textures keep their original sharpness; the skies and cockpits are the same either way.

**Undo.** The installer keeps your own game data as `DATA\OUT\DATA.original.DAT`. Untick the package, or click **Restore original game**, to put it back. The `.pak` files hold only the differences from your own copy of the game, and the installer checks the finished file before it replaces anything.

**Status**
- With HD textures and Glide: flown by our tester across the missions while it was being made. The last few changes were checked by program only.
- With Direct3D: all 16 main missions load, with and without HD textures (checked on the CD version), but none has been flown to the end yet. Distant ground can shimmer a little more than with Glide.
- Without HD textures on Glide: built and checked file by file, but not flown yet.

## The mods

| Mod | Default | Status |
|---|---|---|
| **Complete package** (needs RogueSquadronPackage.pak) | Off | See above |
| HD textures (separate download) | Off | Tested with Glide |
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

Laser auto-convergence uses the game's own targeting, so it replaces "Remove aim assist" (the installer won't let you tick both). Rogue Leader style flight shares convergence's code section, so it switches convergence on with it; you can still turn convergence off in the game. Draw distance needs widescreen (it builds on widescreen's terrain changes). The Glide renderer turns off "Bigger, centred HUD numbers". Everything else can be combined freely. Laser auto-convergence and the T-16 each add their own code section to the exe.

### Joystick fix for Windows 10 and 11
On newer Windows versions the game can fail to find the joystick: nothing responds, or every button is called "BUTTON 1". When Windows reports itself as NT, the game asks for DirectInput 3, and Windows 10 lists no joysticks to that version. The game then reads leftover memory instead of your buttons. This makes it always ask for DirectInput 5, as it does on Windows 98 (1 byte). If you saved a pilot while it was broken, click **Defaults** in the joystick settings or assign the buttons again.

### Camera and shake fix for high frame rates
Several effects moved by a fixed amount per frame instead of by time, so they ran too fast above about 30 frames per second. This changes them in the exe itself, with no extra DLL:
- **Chase camera:** it took its step size from the shortest frame so far and ignored small corrections, so it fell further and further behind your craft.
- **TIE fighters and probe droids:** their weaving and bobbing was added once per frame, which looked like shaking.
- **Dust from shots hitting the ground:** it grew by 10% every frame, so it was several times too big at 60 frames per second and far worse at 120.
- **Also:** your own craft going down, the derailed train, and the World Devastators' wreck and suction effect.

It works with or without the complete package. It does much the same job as the camera fix in the third-party Wingman patch; using both together hasn't been tested, so pick one.

### Remove per-craft stick deadzones
Rogue Squadron applies three deadzones to the stick:

| Stage | Size |
|---|---|
| DirectInput | 5.12% |
| Shared game input code | 1.5% |
| Each craft's flight setup | 10–25% |

The per-craft one is subtracted on top of the others and never scaled back up. As a result, about 15% of travel around centre did nothing and full stick gave only about 90% input. You feel this as a numb centre, then a sudden turn, and slow turn reversals.

This mod sets all 20 per-craft values to 0, covering both axes on 10 craft setups:

| Craft | Roll/turn | Pitch |
|---|---|---|
| X-wing, A-wing, Falcon, TIE Interceptor, Naboo starfighter and others | 10% | 10% |
| Y-wing | 10% | 15% |
| Airspeeder | 20% | 15% |
| V-wing | 25% | 25% |

The DirectInput and shared deadzones stay. Battle for Naboo uses the same two.

### Remove aim assist (all craft except the Falcon)
Most craft bend their shots toward any enemy inside a cone around the nose. On the A-wing, the wingtip guns swivel to track the target at about 21°/s.

| Craft | Cone |
|---|---|
| A-wing | 15° |
| Y-wing ion turret | 15.2° |
| X-wing, TIE Interceptor, Naboo starfighter | 7.3° |
| V-wing, airspeeder | 9.2° |

The mod sets each cone's cosine to 2.0, which no angle can match, so shots always go where the crosshair points. The Millennium Falcon (27°) has its own option, below. The T-16 Skyhopper option uses the X-wing's cone, so it follows this setting.

### Remove aim assist for the Millennium Falcon
The Falcon's two laser turrets each lock onto any enemy inside a 27° cone around the nose and swing toward it. The mod sets that cone's cosine to 2.0 as well, so the turrets stay pointing straight ahead, as they do in the stock game when no enemy is in the cone, and shots go where the crosshair points. It's separate from "Remove aim assist" and works with or without laser auto-convergence, which never changed the Falcon.

### Laser auto-convergence (replaces aim assist)
This works like X-Wing's auto convergence and is **not** aim assist. The game's own targeting still picks the enemy in your crosshairs, but instead of bending your shots toward it, the mod moves the aim point onto the line straight ahead of your nose, at the target's range. Each craft also turned its bolts only part of the way toward the aim point (40–80%), so that's set to the full turn. The result: your lasers converge where the crosshair is, at the right range, so close-range shots no longer spread wide. All player craft except the Millennium Falcon, whose turrets keep tracking.

It adds **Enable Laser Convergence** to **Options → General Settings** in the game, on by default, with its own help line. Switched off there, shots fly straight with no aim assist at all. The setting is saved per pilot. The toggle is an edit to the settings screen inside `Bundle.002`, which the installer backs up as `Bundle.002.original` and puts back if you remove the option.

It works through a hook at the end of the game's target finder and a new `.conv` section.

### Rogue Leader style flight + tight-turn button
This changes turning to feel like Star Wars: Rogue Leader:
- **Turn:** about 36°/s at full stick, rising evenly with the stick.
- **Bank:** the craft banks with the stick (up to 50°) and levels out when you centre it.
- **Tight-turn button:** hold it to blend (over 0.3 s) to the game's own flight, with its tight turn. Choose the button in the installer (default 9). The number is the one Windows gives it (Control Panel → Game Controllers → Properties). Don't also bind that button to something in the game's controls.
- **Stock flight where it works better:** the game's own flight also takes over in steep climbs and dives (blending between 35° and 55°), when you roll far over (blending between about 66° and 84° of roll), and while towing an AT-AT with the airspeeder's tow cable.

The code lives in the `.conv` section, so this option needs laser auto-convergence and ticks it for you. If you don't want convergence, turn it off in the game's General Settings.

### Faster lasers
Your craft's laser bolts fly twice as fast (closer to Rogue Leader), so they reach the target sooner and need less lead. The same speed is the lead the targeting uses, so that's doubled too. The fire rate is unchanged, and enemy and wingman lasers are untouched. 20 single values change: the bolt speed in each player craft's fire call and the matching lead value in each craft's targeting call.

### Linear stick response
The game squares the roll/turn and pitch input (`X*|X|`). This curve suits a gamepad: 50% stick gives 25% input. On a joystick it makes the middle of the travel weak and the end sudden. The mod jumps over the squaring, so 50% stick gives 50% input on every craft.

### Small stick movement fix
The flight code zeroes any turn, pitch or roll rate under 0.1° per frame. At modern frame rates, that ignores stick movements under about 12%. The mod points the three compares at an existing 0.001 constant in the exe. Small movements now respond from about 3% stick, at roughly 1°/s per 1% of stick.

### Higher airspeeder ceiling
The airspeeder and V-wing have a ceiling that follows the terrain: the ground height under the craft plus a per-craft value, and never above the mission's own ceiling. Over the last 2.5 units the craft's climb fades out. The airspeeder's value is 10 and the V-wing's is 20. This mod raises the airspeeder's value to 20 (one float in its init code). Every other craft only has the mission ceiling, which is unchanged.

### 16:9 widescreen (Hor+)
- **Aspect ratio:** the renderer's fixed 4/3 is changed to 16/9. The vertical view is unchanged and the extra width is added at the sides, so nothing is cropped.
- **Resolution:** the chosen 16:9 resolution replaces the 1280 x 1024 entry in the video menu. 1920 x 1080 is tested. 1280 x 720, 1600 x 900, 2560 x 1440 and 3840 x 2160 are offered but untested.
- **Terrain edges:** the terrain view pyramid is widened from a corner of −4 to −16/3, so land is generated across the whole screen with no jagged edges.
- **Radar:** the radar map's sideways position and scale are multiplied by 4/3 (0.55 → 0.733 and 0.13 → 0.173), which puts it back inside its ring.
- **Draw distance:** the wider pyramid pulled the far terrain edge about 10–15% closer straight ahead. A small code cave multiplies the terrain distance by 1.16 so the fog hides the edge again.
- **Terrain grid overflow:** the terrain builder fills a fixed 64x64 grid with no bounds checks. The wider view could overflow it, which corrupted the terrain scale and the fog. The visible symptom was a white screen and broken terrain when Moff Seerden's shuttle lands in *Moff Seerden's Revenge*. A second code cave clamps the four frustum corners to ±30.5 cells around the camera.
- **Terrain piece budget:** each mission has a fixed budget of terrain pieces per frame (400-700). The wider view could run out of them in high camera shots, and the rest of the ground was then not drawn (black ground under the city in the *Defection at Corellia* ending cutscene). The budgets are doubled.

Known limits:
- The 2D HUD and menus are still stretched.
- Every menu resolution uses 16:9, so pick the widescreen one.

### Draw distance x1.5 (needs widescreen)
Pushes the fog back to 1.5 times its distance. The fog looks the same as in the stock game, just further away, and everything that used to appear at the fog line now appears at the new one.
- **View distance:** the per-frame view distance (and with it the fog and the far clipping distance) is multiplied by 1.5. Where the terrain grid can't reach that far, the factor is reduced just enough to keep the ground under the fog, so no bare terrain edge shows.
- **Terrain:** the terrain box loop fits the 64x64 grid to the longer view (replacing widescreen's corner clamp, which still runs in cutscenes), and the terrain pieces per frame go up to five times stock instead of widescreen's twice.
- **Objects:** everything drawn on the terrain (craft, walkers, buildings, the render-list objects) uses the longer distance.
- **Level objects:** buildings, turrets and ground units are only created once you're within a fixed range (12 cells), which in the stock game sits at about the fog line. The range is raised to 18 cells, so buildings appear as the fog clears instead of popping in on bare ground. Enemy ground units are therefore also created further out than in the stock game.
- **Kept as in the stock game:** cutscenes, and the visibility check that keeps enemy fighters from being created in plain view, so waves (the opening TIEs, the Corellia TIE Bombers) still arrive on time.

The code goes in the T-16's code section when that is installed together with laser convergence, otherwise the installer adds a small section of its own.

### 3dfx Glide renderer (needs a Glide wrapper)
Rogue Squadron has a second renderer next to Direct3D, written for 3dfx Voodoo cards (Glide). Through a Glide wrapper it gives sharper textures than the Direct3D renderer, and with dgVoodoo also antialiased edges, drawn at your desktop resolution. The wrapper is third-party and not included (see below).
- **Device:** the game normally picks its video device by the name saved in the registry. This option makes it always take the first Glide device (the same as starting it with `-d -1`), so no registry editing is needed. With no Glide wrapper the game falls back to Direct3D.
- **Resolution (with widescreen):** Glide only has fixed resolutions, and its only 16:9 one is 856 x 480. The game also offers just three modes on a Glide device (640 x 480, 800 x 600, 1024 x 768), and a larger resolution anywhere in the video menu crashes the Glide renderer before the first mission. So with this option the menu gets 856 x 480 instead of the 16:9 resolution, and 856 x 480 replaces 800 x 600 in the Glide mode list. The wrapper still renders the 3D at full resolution; the 2D HUD is drawn at 856 x 480 and scaled up. Without widescreen the stock 4:3 modes stay.
- **HUD numbers:** "Bigger, centred HUD numbers" is turned off. It's tuned for Direct3D's small font; Glide's font is drawn at 856 x 480, so it's already big.
- **Radar wedge fix:** under Glide the radar's orange objective wedge flashed into a solid cone every few frames. The game builds the wedge in slices and steps the slice angle with a calculation that, at Glide's floating-point precision, sometimes lands just short of the next slice, so one slice is repeated up to 8 times. The step is replaced with an exact one. (Under Direct3D the bug doesn't show, and the fix changes nothing there.)
- **Trooper colour fix:** under Glide, stormtroopers, rebel pilots and other animated sprites looked dark grey instead of white. Each animation frame keeps its own 16-colour palette, and the game's Glide code reserved and copied 3 bytes per colour while its Glide palette converter writes 4 (red, green, blue, alpha). Every frame swap therefore shifted the palette by 4 entries: the 4 brightest shades were lost and every pixel showed 4 shades darker. The Glide code now uses 4 bytes per colour throughout (6 small changes; Direct3D handles its palettes correctly and doesn't use this code).
- **Full-screen picture fix (3.0.5):** the game could crash after "Mission Complete", because the height of the ending's black bars was added to the address of the next full-screen picture. It no longer is.

To go back to Direct3D, run the installer again without this option.

**Setting up a Glide wrapper.** Either of these works (both tested):
- **dgVoodoo 2** (recommended, settings stay in the game folder): download a dgVoodoo 2 zip from https://github.com/dege-diosg/dgVoodoo2/releases (tested: v2.55). Copy `Glide2x.dll` from its `3Dfx` folder into the game folder. If you already use dgVoodoo's `DDraw.dll` for the menus, take `Glide2x.dll` from the same version. That is all: the installer creates `dgVoodoo.conf` with the right settings. To change them, run `dgVoodooCpl.exe` from the zip, add and select the game folder at the top and, on the Glide tab, set the resolution to your desktop resolution (or edit the `[Glide]` section of `dgVoodoo.conf`). Tested settings: `VideoCard = other_greater`, `OnboardRAM = 128`, `Resolution = h:1920, v:1080, refrate:119`, `Antialiasing = 8x`, `ForceVerticalSync = true`. Pick a card with at least 8 MB: the game offers fewer modes on smaller cards.
- **nGlide** (installs into Windows, so its settings apply to every Glide game): install nGlide 2.10 from https://www.zeus-software.com/downloads/nglide and in its configurator set Screen resolution to your desktop resolution and Aspect ratio to Entire screen.

Then start the game, open **Options → Video** and select **856 x 480**.
### T-16 Skyhopper as a selectable craft
The T-16 from Beggar's Canyon is complete in the game (model, cockpit, flight code), but you can only fly it in that bonus level. This option makes it selectable on every mission that allows the X-wing. With the airspeeder missions option it's offered on those too.

- **Hangar:** it gets its own bay between the V-wing and the Y-wing, with its own launch. The airspeeder keeps its bay.
- **Lasers:** the X-wing's laser sound and fire rate (10 shots/s; the T-16's own was 3.3/s), and the X-wing's target lock.
- **Torpedoes:** 6 proton torpedoes like the X-wing (the game gave it no secondary weapon).
- **Size:** the T-16 model is about three times the size of the other craft, and the game's camera and crosshair weren't made for that. In 1.3:
  - **Camera:** the chase camera is the X-wing's, three times further back and higher, so the T-16 sits in the frame like the X-wing does.
  - **Crosshair:** placed three times further out along the line of fire (it used X-wing distances, so it sat on the T-16's nose). Lasers and dumbfire torpedoes are aimed about 1.4° above the nose line so they land in it.
  - **Hit box:** the game tested hits against one box around the whole craft, so enemy shots that passed through the empty air beside the fin or over the wings still hit. It's now 13 boxes: the body, 4 stepped boxes up the fin and 4 along each wing.
- **Turning:** the X-wing's turn and roll rates (the T-16's own were sharper than the X-wing's).
- **Game bug fixes:** two bugs in the original T-16 code only show up outside Beggar's Canyon. It freed its control block before the weapon cleanup that still uses it, and that block was too small for the targeting data.

It adds a new code section, `.t16`, after the exe's last section, so it works with or without the other options. It has been flown in full missions (hangar launch, combat, end cutscene) with our tester's own set of mods, including the 1.3 changes.

### Any craft on the airspeeder missions
The game makes four levels airspeeder-only because they have AT-ATs: Defection at Corellia, Imperial Construction Yards, Escape from Fest and the Battle of Hoth. This option lifts the restriction on all four. (It replaces 1.2's mission 7 only option, which used the same code; if you had that installed, the installer shows this one ticked.)

A level's craft list starts from its default craft, and the X-wing, A-wing and V-wing unlocks only apply when that default is one of those three. These levels' default is the airspeeder, so taking them off the speeder-only list would still leave only the airspeeder. The patch therefore rewrites the start of both craft-list functions (the hangar's and the one the menus use) so that any level whose default is the airspeeder also gets the X-wing. Your normal unlocks then apply on top: A-wing, V-wing, Millennium Falcon and TIE Interceptor, plus the T-16 if that option is installed. The airspeeder stays the hangar default. AT-ATs can still only be brought down with the airspeeder's tow cable, so where a mission needs that, take the airspeeder.

### Any craft on Rescue on Kessel, all with the ion cannon
Rescue on Kessel only lets you fly the Y-wing, because you need its ion cannon to stop the prison trains. This option lets you pick any craft you've unlocked there; the Y-wing stays available and is still the hangar default. On this mission every craft gets the ion cannon as its secondary weapon (in place of torpedoes or missiles), with unlimited shots like the Y-wing, and the HUD hides the ammo number for it as it does for the Y-wing. With the T-16 option, the T-16's ion shots are aimed at its crosshair like its lasers.

### Killable Imperial landing craft (The Search for the Nonah)
The three Imperial landing craft in The Search for the Nonah aren't marked invulnerable; they just start with 1,000,000 health (the Rebel shuttles have 2,000, an AT-ST 400), so nothing you have can bring one down. This option lowers that to 8,000 when the shuttle's health is set up. Only shuttles with a health of 65,536 or more are changed, so the Rebel shuttles keep theirs. A kill may not add to your score, because the game gave these craft no score value. 2,000 was tested and felt too weak, 10,000 and 20,000 were tested, and 8,000 is the value our tester settled on, also tested.

### Kasan Moor's biography always reachable
Options → Biographies has six pages: Wedge, Dack, Hobbie, Zev, Wes Janson and Kasan Moor. The arrow from Janson's page to Kasan's only appears once the game thinks you've got far enough, and on some pilots who have finished the game it never appears. This removes that check, so all six pages can always be read. One 2-byte change.

### Game over returns to mission select
When you lose your last life, the game shows the end-of-mission screen and the high scores, then drops you back to the main menu, so you have to load your pilot again to retry. With this option the end-of-mission screen still plays, but you go straight back to the mission select screen with your lives reset, the same as after losing a life. Handy with the one life option. 2 edits in the game-over branch.

### Every craft repairs itself
In the stock game, the craft with an astromech droid or a crew slowly repair damage, at 1/180 of full health per second (full repair in 3 minutes). These are the X-wing, Y-wing, Naboo starfighter and Millennium Falcon. The A-wing, V-wing, airspeeder, TIE Interceptor and T-16 don't repair at all. This mod rewrites the repair function in place (same size, `src/caves/repair_all.s`) so every craft repairs at that rate.

In the stock game the X-wing, Y-wing and Naboo starfighter lose their droid when their health drops below a quarter (you hear R2 get hit), and then stop repairing for the rest of that life. The mod gives the A-wing, V-wing, airspeeder, TIE Interceptor and T-16 the same cut-off, without the droid speech. It uses the same "droid lost" flag, which on these craft does nothing else. The Millennium Falcon has a crew rather than a droid, so it keeps repairing at any health, as in the stock game. Repair stays off where the game turns it off for everyone.

### Single solid orange crosshair
The crosshair is two green rings: a big one drawn close to the craft and a small one further out. The lasers meet the small one; the big one sits well below it from the chase camera and only confuses where the shots go. The pale, half see-through green is also hard to see against the terrain.

This removes the big ring, in normal flight and in the torpedo targeting view, so the crosshair is the small ring only. It's drawn in orange at twice the stock opacity (200/255 instead of 100/255), matching the Battle for Naboo mod. The big ring's position and fade are still worked out, because the torpedo view's small ring takes its fade from it; it just isn't drawn. Aiming is unchanged, and missile and torpedo lock markers keep their colours. 13 bytes (`src/build_gunsight.py`).

### Bigger, centred HUD numbers
The torpedo/missile count in the bottom-left corner is small and sits off-centre in its triangle, and the lives number in the top-left sits off to the side of the craft icon. This draws both numbers 1.5 times bigger, centres the ammo count in its triangle and centres the lives number over the craft icon. 5 small edits to the HUD layout code (sizes and positions only).

### One life (hard mode)
Every mission normally starts with three lives. With this option you get one, so being shot down fails the mission and you restart it from the beginning. The lives number in the top-left would always read 1, so it's hidden; the craft icon and the torpedo count stay. The infinite-lives cheat code still works, because it adds its life before the check. 2 edits: the starting lives (3 to 1) and the HUD entry that draws the lives number.

### Sunset sky and lighting on Defection at Corellia
Defection at Corellia is set at night: a near-black sky, dark fog and ground lit by a dim blue-grey light. This option turns it into a sunset. Applies to the mission and its cutscenes; Imperial Construction Yards and every other mission are unchanged.
- **Sky:** each mission loads its sky as `level/sky_` plus its level number. Corellia's own sky record (sky 3) is replaced by a copy of Imperial Construction Yards' orange cloud sky (sky 6). That sky ends in a thin horizon strip, a tiny texture that fades from the cream of the cloud bottoms to Imperial Construction Yards' grey-beige haze; in Corellia's copy it fades into a golden-amber instead.
- **Horizon and haze:** Corellia's horizon and fog colour (near-black, which showed as a black band under the new sky) becomes the same golden-amber, so the sky runs smoothly from cream clouds through gold into the haze, and distant hills and buildings fade into a warm haze.
- **Lighting:** each level's terrain data carries its own lighting: an ambient light, a light for buildings and objects, and a sun. Corellia gets Gerrard V's sunset lighting (ambient 24 to 85, sun colour 32,48,48 to 169,64,46; Corellia's sun direction is kept), and the building light becomes a warm white (184 to 240,215,190) so the buildings catch the sunset instead of looking blue.
- **Terrain colours:** in Corellia's terrain textures the water becomes a deeper teal (the stock slate blue looked grey under the red sun) and the grass a little greener. Sand and rock are unchanged.

Everything apart from the horizon colour and the sky switch (two small exe changes) is in `DATA\OUT\DATA.DAT`: about 67 KB in 323 places. The installer checks that those bytes are the stock game's before writing, and writes the stock bytes back when you untick the option or click **Restore original game**, so no backup copy of the large file is needed. A 1.9 install of this option (sunset lighting only) is upgraded when you install again.

**Switching between sunset and stock.** `Switch Corellia sky.cmd` flips Corellia between this sunset look and the stock night look without opening the installer. Put it in the game folder next to `RogueSquadronModInstaller-Steam.exe` and double-click it. Every other option you have installed is kept; a message says which look is now active, and running it again switches back. (It runs the installer with `/corellia`; `/corellia on` and `/corellia off` set the look instead of flipping it.)

### Probe droid radio line always plays on Defection at Corellia
Early in Defection at Corellia, Wedge says "Imperial probe droids... dead ahead! Our defector must be hotter than we thought." The mission only plays that line when the wingmen reach the farms: their flight path raises a mission counter there, and the line waits for it. If you fly ahead and shoot the probe droids before the wingmen arrive, the line never plays.

With this option the first probe droid destroyed also raises that counter, so the line plays when the wingmen arrive or when you destroy the first probe droid, whichever comes first. It still plays only once. The code goes in an unused function in the exe (no new section).

## Credits
- Star Wars: Rogue Squadron 3D is by Factor 5 and LucasArts. These are unofficial fan-made mods, not connected to Lucasfilm, Disney or Factor 5. You need your own copy of the game.
- Hoth's skyline uses terrain height data from **© Kartverket** (Norwegian Mapping Authority), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for use here.
- Several skies are built from sky photos by [Poly Haven](https://polyhaven.com) (CC0).
- HD textures were sharpened with [Real-ESRGAN](https://github.com/xinntao/Real-ESRGAN).

## Not included
- **Glide wrappers (dgVoodoo 2, nGlide):** third-party. The Glide option needs one, but it isn't included (see the Glide section above).
- **DxWrapper, dinput.dll camera fix, rsLauncher, wingman.dll:** these are third-party files some setups use. They're not part of these mods and the installer doesn't touch them.
- **Roll sensitivity boost (1024 → 800 divisor):** tried, then reverted. The problem it targeted turned out to be worn joystick hardware.

## Files
- `RogueSquadronModInstaller-Steam.exe`: the installer for the Steam version. It's a .NET Framework 4 app, which is built into Windows 10 and 11.
- `RogueSquadronPackage.pak`: the complete package (differences only). `RogueSquadronHDTextures.pak`: the optional HD textures, a separate download.
- `Switch Corellia sky.cmd`: flips Defection at Corellia between the sunset option and the stock night look (see the Corellia section).
- `PATCHES.txt`: every changed byte with its file offset, virtual address, old and new value, and disassembly. Use it to apply the mods by hand or to port them.
- Source code (not needed to install): the installer's C# source, the patch generator, and the assembly source of the laser convergence, Rogue Leader flight, repair and T-16 code. It's in the `src` folder of the GitHub repo: https://github.com/Ma77i7yahu/rogue-squadron-pc-fixes
