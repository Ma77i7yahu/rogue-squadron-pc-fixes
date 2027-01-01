// Star Wars: Rogue Squadron 3D (PC v1.2) mod installer.
// Applies any combination of the optional exe patches in PatchData.cs to a
// copy of the untouched exe. The original is always kept as
// "Rogue Squadron.original.EXE", so every option can be changed or removed later.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

class Run {
    public readonly int Offset; public readonly byte[] Old, New;
    public Run(int offset, byte[] old, byte[] nw) { Offset = offset; Old = old; New = nw; }
}

class Patch {
    public readonly string Key; public readonly Run[] Runs;
    public Patch(string key, Run[] runs) { Key = key; Runs = runs; }
    public int End { get { return Runs.Max(r => r.Offset + r.New.Length); } }
    public bool IsIn(byte[] exe) {
        foreach (var r in Runs) {
            if (r.Offset + r.New.Length > exe.Length) return false;
            for (int i = 0; i < r.New.Length; i++) if (exe[r.Offset + i] != r.New[i]) return false;
        }
        return true;
    }
}

class Option {
    public string Key, Title, Info;
    public Control Box;
}

class InstallerForm : Form {
    const string ExeName = "Rogue Squadron.EXE";
    const string BackupName = "Rogue Squadron.original.EXE";
#if STEAM
    // Steam build (csc /define:STEAM). The Steam release is the same v1.2 exe wrapped in SteamStub 3.1.
    // Unwrapped with Steamless 3.1.0.5 it differs from the CD exe only in the blanked DOS stub and
    // Steam's 1-byte no-CD patch at 0x4EC47E, which no option touches, so the same patches apply.
    const string SteamPackedMd5 = "63c5c36b04ed2b47a0c84b45d0a43223";
    const string SteamUnpackedMd5 = "6684a72bdb34bb9657815740cbcf52cb";
#elif GOG
    // GOG build (csc /define:GOG). GOG's exe is the CD v1.2 exe with the same 1-byte no-CD patch as
    // Steam's (0x4EC47E), so the same patches apply.
    const string GogMd5 = "2b1658c168e1c379b2298a5acae60daf";
#endif

    static readonly int[][] Resolutions = {
        new[]{1920,1080}, new[]{1280,720}, new[]{1600,900}, new[]{2560,1440}, new[]{3840,2160} };

    readonly TextBox folder = new TextBox();
    readonly Label status = new Label();
    readonly TextBox info = new TextBox();
    readonly ComboBox res = new ComboBox(), rlButton = new ComboBox();
    readonly List<Option> options = new List<Option>();
    readonly Button install = new Button(), restore = new Button();
    byte[] baseExe;

    Option Opt(string key) { return options.First(o => o.Key == key); }
    bool On(string key) {
        var b = Opt(key).Box;
        return ((CheckBox)b).Checked;
    }
    void Set(string key, bool v) {
        var b = Opt(key).Box;
        ((CheckBox)b).Checked = v;
    }

    InstallerForm() {
        Text = "Star Wars: Rogue Squadron 3D - Mod Installer";
#if STEAM
        Text += " (Steam version)";
#elif GOG
        Text += " (GOG version)";
#endif
        Font = new Font("Segoe UI", 9f);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(10);

        var root = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        Controls.Add(root);

        // game folder
        var fl = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        fl.Controls.Add(new Label { Text = "Game folder:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) });
        folder.Width = 470;
        folder.Margin = new Padding(0, 3, 4, 0);
        folder.Leave += (s, e) => LoadFolder();
        fl.Controls.Add(folder);
        var browse = new Button { Text = "Browse...", AutoSize = true };
        browse.Click += (s, e) => {
            using (var d = new FolderBrowserDialog { Description = "Select the Rogue Squadron folder (the one containing \"Rogue Squadron.EXE\")" }) {
                if (Directory.Exists(folder.Text)) d.SelectedPath = folder.Text;
                if (d.ShowDialog(this) == DialogResult.OK) { folder.Text = d.SelectedPath; LoadFolder(); }
            }
        };
        fl.Controls.Add(browse);
        root.Controls.Add(fl);
        status.AutoSize = true; status.MaximumSize = new Size(1290, 0); status.Margin = new Padding(0, 4, 0, 6);
        root.Controls.Add(status);

        // option groups, in two columns
        var cols = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        var left = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0, 0, 8, 0) };
        var right = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        cols.Controls.Add(left); cols.Controls.Add(right); root.Controls.Add(cols);

        var g0 = Group(left, "Complete package (new in 3.0)");
        Check(g0, "full", "Install the complete package (needs RogueSquadronPackage.pak)",
            "Everything made for the game since version 2.1, in one go:\r\n" +
            "- every mission has its own new sky, lighting, haze and far landscape, and sun shadows\r\n" +
            "- redrawn cockpits for every craft, with a live bomb camera in the Y-wing\r\n" +
            "- mission fixes: cutscenes, floating or passable objects, building sides, flickering and more\r\n" +
            "- collision fix: craft no longer crash into things they should miss, mainly in cockpit view\r\n\r\n" +
            "Made and tested with the Glide renderer (tick it on the right; it needs dgVoodoo 2), which is the recommended way to play it. It builds on the flight, widescreen and craft options, so those are included and shown greyed out. The rest stay " +
            "your choice.\r\n\r\nYour game data file is rebuilt from your own copy, which is kept as \"DATA.original.DAT\". Needs about " +
            "700 MB of free space and takes a minute or two. Unticking this later puts everything back.");
        Check(g0, "hd", "HD textures (needs the separate RogueSquadronHDTextures.pak)",
            "The game's own textures for the ground, craft and buildings, sharpened with AI to four times the detail.\r\n\r\n" +
            "This is a separate, optional download. Without it the package uses these textures at their original sharpness; the new skies " +
            "and cockpits look the same either way. The game data file becomes about 440 MB instead of 210 MB.");
        Check(g0, "xwacockpit", "X-Wing Alliance style flight in cockpit view",
            "In cockpit view the craft handle like in X-Wing Alliance: turning and climbing follow the stick directly, the craft rolls " +
            "freely and doesn't level itself (the V-wing and airspeeder fly as in the outside views). The outside views keep their own flight model.\r\n\r\nUntick it to have the same flight in every view.");
        Check(g0, "steering", "Updated steering",
            "Sharper, evenly rising steering with each craft's own turn rate, smooth turns while climbing or diving, and a V-wing that " +
            "keeps turning in steep climbs.\r\n\r\nUntick it for the steering of version 2.1.");
        Check(g0, "scopes", "Front and rear radar scopes",
            "Two round scopes at the top of the screen, like in X-Wing and TIE Fighter: the left one shows what's in front of you, the right " +
            "one what's behind.");
        Check(g0, "targeting", "Targeting keys (T, Y, R, E)",
            "Pick a target from the keyboard: T next, Y previous, R nearest, E the next enemy that is attacking you. The target gets " +
            "corner brackets with its distance, an arrow when it's off screen, and a ringed dot on the scopes.\r\n\r\n" +
            "It only marks the target. It doesn't aim for you.");
        Check(g0, "sunshadow", "Sun shadows",
            "Buildings and other objects cast shadows on the ground, in the direction of each mission's sun.");
        Check(g0, "tiepilots", "Tougher TIE pilots",
            "TIEs fire when you're in front of them and in range, keep up their speed, turn aside before ramming you, and take a little more " +
            "damage (a TIE Fighter two laser hits).\r\n\r\nUntick it for the original TIEs.");
        Check(g0, "probedroids", "Tougher probe droids",
            "Every probe droid turns to face its target and goes for you first when you're in range. Out of range, it still attacks " +
            "buildings and other Rebel craft. In the original, many ignored you and hardly turned. This applies to every mission.\r\n\r\n" +
            "Untick it for the original probe droids.");
        Check(g0, "barkbombers", "Extra TIE Bombers on Barkhesh",
            "Barkhesh gets three more waves of three TIE Bombers, which attack the convoy in the canyon, and a second bomber in the last " +
            "attack. They make the mission quite a bit harder: you can lose transports to them.\r\n\r\n" +
            "Untick it for the original number of bombers.");

        var g1 = Group(left, "Flight and controls");
        Check(g1, "joystick", "Joystick fix for Windows 10 and 11",
            "On newer Windows versions the game can fail to find the joystick: nothing responds, or every button is called \"BUTTON 1\". " +
            "The game asks for a very old joystick interface that no longer lists any devices.\r\n\r\n" +
            "This makes it always use the newer one, so no compatibility settings are needed. Assign your buttons again in the game if " +
            "they were saved while it was broken.\r\n\r\nStatus: tested.");
        Check(g1, "camshake", "Camera and shake fix for high frame rates",
            "The game was made for about 30 frames per second. On a fast PC the outside camera slowly falls further and further behind your " +
            "craft, fighters and probe droids shake up and down much faster than they should, and the dust from shots hitting the ground swells up into huge clouds.\r\n\r\n" +
            "With this, they look the same at any frame rate. The same goes for your own craft going down, the derailed train, and the World Devastators. No extra files are " +
            "needed.\r\n\r\nStatus: the camera and shaking were flown in Glide at 60 frames per second. Everything was checked by program from 24 to 240.");
        Check(g1, "deadzone", "Remove per-craft stick deadzones",
            "Every craft subtracted its own 10-25% deadzone from the stick on top of the 5% DirectInput one, so " +
            "about 15% of travel around centre did nothing and full stick only gave ~90% input.\r\n\r\n" +
            "Sets all 20 per-craft deadzone values (X-wing, A-wing, Y-wing, airspeeder, V-wing, Falcon, TIE " +
            "Interceptor, Naboo starfighter and others) to 0. The 5% DirectInput and 1.5% shared deadzones stay, " +
            "same as Battle for Naboo.\r\n\r\nStatus: tested.");
        Check(g1, "aimassist", "Remove aim assist (all craft except the Millennium Falcon)",
            "Most craft bend their lasers toward any enemy inside a small cone around the nose: A-wing 15 deg, " +
            "Y-wing ion turret 15 deg, X-wing / TIE Interceptor / Naboo starfighter 7.3 deg, V-wing / airspeeder 9.2 deg.\r\n\r\n" +
            "This sets each cone so nothing can ever match, so shots go where the crosshair points. The Falcon's " +
            "turrets (27 deg) have their own option below. The T-16 Skyhopper option uses the " +
            "X-wing's cone, so it follows this setting.\r\n\r\nStatus: tested.");
        Check(g1, "falconaim", "Remove aim assist for the Millennium Falcon",
            "The Falcon's two laser turrets each lock onto any enemy inside a wide 27 deg cone around the nose and " +
            "swing toward it, so most shots hit without precise aiming.\r\n\r\n" +
            "This sets the turrets' cone so nothing can ever match, so the turrets stay pointing straight ahead (as they " +
            "do in the stock game when no enemy is in the cone) and shots go where the crosshair points. Separate from " +
            "\"Remove aim assist\" above, and works with or without laser auto-convergence (which never touched the " +
            "Falcon).\r\n\r\nStatus: tested.");
        Check(g1, "convergence", "Laser auto-convergence (X-Wing style, replaces aim assist)",
            "Like X-Wing's auto convergence (NOT aim assist): when the game's own targeting picks up an enemy in your " +
            "crosshairs, your lasers converge at its range on the line straight ahead of your nose, instead of bending " +
            "toward the target. They hit what the crosshair is on, and close-range shots no longer spread wide. All " +
            "player craft except the Millennium Falcon, whose turrets keep their tracking (see the Falcon option above).\r\n\r\n" +
            "Adds \"Enable Laser Convergence\" to Options > General Settings in the game (on by default). Switched off " +
            "there, shots fly straight with no aim assist at all. This edits the game's Bundle.002 file, which is backed " +
            "up as \"Bundle.002.original\" first.\r\n\r\n" +
            "Can't be combined with \"Remove aim assist\" (it uses the game's targeting).\r\n\r\nStatus: tested.");
        var rlRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        Check(rlRow, "rlflight", "Rogue Leader style flight + tight-turn button",
            "Turning like Star Wars: Rogue Leader: about 36 deg/s at full stick, rising evenly with the stick, and the " +
            "craft banks with the stick (up to 50 deg) and levels out when you centre it.\r\n\r\n" +
            "Hold the tight-turn joystick button to blend (over 0.3 s) to the game's own flight with its tight turn. " +
            "The game's own flight also takes over in steep climbs and dives, when upside down, and while towing an AT-AT " +
            "with the airspeeder. The button number is the one Windows gives it (Game Controllers > Properties); don't " +
            "also bind it to something in the game's controls.\r\n\r\n" +
            "Needs laser auto-convergence (it shares its code section). If you don't want convergence, switch it off " +
            "in the game's General Settings.\r\n\r\nStatus: tested.");
        rlButton.DropDownStyle = ComboBoxStyle.DropDownList;
        for (int i = 1; i <= 16; i++) rlButton.Items.Add("Button " + i);
        rlButton.SelectedIndex = 8;
        rlButton.Margin = new Padding(12, 2, 0, 0);
        rlButton.Width = 100;
        rlRow.Controls.Add(rlButton);
        Panel(g1).Controls.Add(rlRow);
        Check(g1, "lasers", "Faster lasers",
            "Your craft's laser bolts fly twice as fast, closer to Rogue Leader, so they reach the target sooner and " +
            "need less lead. The targeting's lead is doubled to match. The fire rate is unchanged, and enemy and " +
            "wingman lasers are untouched.\r\n\r\nStatus: tested.");
        Check(g1, "linear", "Linear stick response",
            "The game squares roll/turn and pitch input (50% stick = 25% input), a gamepad-style curve that makes " +
            "the middle of a joystick's travel feel weak and the end sudden.\r\n\r\n" +
            "Skips the squaring, so 50% stick = 50% input on every craft.\r\n\r\nStatus: tested.");
        Check(g1, "smallmoves", "Small stick movement fix",
            "The flight code throws away any turn/pitch/roll rate under 0.1 degrees per frame. At high frame rates " +
            "that ignores stick movements under about 12%, so fine aiming corrections do nothing.\r\n\r\n" +
            "Lowers the cut-off to 0.001 degrees per frame. Small movements now respond from about 3% stick.\r\n\r\n" +
            "Status: tested.");
        Check(g1, "ceiling", "Higher airspeeder ceiling",
            "The airspeeder can only climb 10 units above the ground under it, and its climb fades out over the " +
            "last 2.5 units, which feels like flying into an invisible lid.\r\n\r\n" +
            "Doubles that to 20 units, the same as the V-wing. The mission's own ceiling still applies on top, as it " +
            "does for every craft.\r\n\r\nStatus: tested.");

        var g2 = Group(right, "Widescreen and renderer");
        var wsRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0) };
        Check(wsRow, "widescreen", "16:9 widescreen (Hor+)",
            "Changes the 3D view from 4:3 to 16:9 by adding width at the sides (Hor+), so nothing is cropped.\r\n\r\n" +
            "Includes:\r\n- terrain generated across the full width (no jagged edges)\r\n- radar map back inside its ring\r\n" +
            "- terrain distance x1.16 so the fog still hides the terrain edge\r\n" +
            "- a terrain-grid overflow fix (stops the white screen / broken terrain when Moff Seerden's shuttle lands)\r\n" +
            "- twice the terrain pieces per frame (stops the black ground in Corellia's ending cutscene)\r\n" +
            "- the chosen 16:9 resolution replaces 1280x1024 in the video menu. Select it in Options > Video.\r\n\r\n" +
            "Known limits: the 2D HUD and menus are still stretched. All menu resolutions use 16:9, so pick the widescreen one.\r\n\r\n" +
            "Status: tested at 1920x1080. Other resolutions are untested.");
        res.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (var r in Resolutions) res.Items.Add(r[0] + " x " + r[1] + (r[0] == 1920 ? "  (tested)" : "  (untested)"));
        res.SelectedIndex = 0;
        res.Margin = new Padding(12, 2, 0, 0);
        res.Width = 160;
        wsRow.Controls.Add(new Label { Text = "Resolution:", AutoSize = true, Margin = new Padding(16, 6, 0, 0) });
        wsRow.Controls.Add(res);
        Panel(g2).Controls.Add(wsRow);
        Check(g2, "drawdist", "Draw distance x1.5 (needs widescreen)",
            "Pushes the fog back to 1.5 times its distance, so you can see about half as far again. The fog looks " +
            "the same as in the stock game, just further away.\r\n\r\n" +
            "Everything follows the fog: the terrain, the objects drawn on it, and the point where level objects " +
            "(buildings, turrets, walkers) are created, so buildings appear as the fog clears instead of popping in on " +
            "bare ground. Enemy ground units are therefore also created further out than in the stock game.\r\n\r\n" +
            "Kept as in the stock game: cutscenes, and the check that keeps enemy fighters from appearing in plain " +
            "view, so waves still arrive on time. Terrain pieces per frame go up to five times stock (instead of " +
            "widescreen's twice) for the larger area.\r\n\r\n" +
            "Status: tested on Corellia (buildings, TIE Bomber timing, ending cutscene) and other missions.");

        Check(g2, "glide", "Use the game's 3dfx Glide renderer (needs a Glide wrapper, see README)",
            "The game has a second, Glide (3dfx Voodoo) renderer next to Direct3D. Through a Glide wrapper (dgVoodoo 2 " +
            "or nGlide) it gives sharper textures, and with dgVoodoo also antialiased edges, at your desktop " +
            "resolution. The wrapper is not included: see the README for where to get it and how to set it up.\r\n\r\n" +
            "This option:\r\n- makes the game always pick the Glide device, so no registry editing is needed (with no " +
            "Glide wrapper the game falls back to Direct3D)\r\n- with widescreen: puts 856 x 480, Glide's own 16:9 mode, " +
            "in the video menu instead of the 16:9 resolution, and in place of 800 x 600 in the Glide device's mode list. " +
            "Glide has no larger 16:9 mode, and a larger one in the menu crashes the Glide renderer before the first " +
            "mission. The wrapper renders the 3D at full resolution; the 2D HUD is drawn at 856 x 480 and scaled up.\r\n" +
            "- turns off \"Bigger, centred HUD numbers\" (tuned for Direct3D's small font; Glide's font is already big).\r\n" +
            "- fixes stormtroopers, rebel pilots and other animated sprites looking dark grey instead of white (a " +
            "palette size bug in the game's Glide code: each frame's palette lost its 4 brightest shades).\r\n" +
            "- fixes the radar's orange objective wedge flickering to a solid cone every few frames (a rounding bug " +
            "in the game that only shows up under Glide).\r\n" +
            "- fixes a crash that could happen after \"Mission Complete\" (version 1.2 corrected it for Direct3D only).\r\n\r\n" +
            "In the game, select 856 x 480 in Options > Video. To go back to Direct3D, install again without this " +
            "option.\r\n\r\nStatus: tested with dgVoodoo 2.55 and nGlide 2.10 together with every other option (Corellia, " +
            "Tatooine), at 856 x 480.");
        Check(g2, "glide4k", "4K supersampling (Glide with dgVoodoo 2, for strong graphics cards)",
            "dgVoodoo draws the picture at 3840 x 2160 and shrinks it to your screen. On a 1920 x 1080 screen that gives cleaner edges and " +
            "sharper detail in the distance. In the game, still select 856 x 480.\r\n\r\nIt's four times the work of 1920 x 1080 for the graphics card. If the " +
            "game gets slow, install again without this option.\r\n\r\nThis sets Resolution (and ScalingMode, if you haven't) in dgVoodoo.conf in the game folder " +
            "(the file is created if it isn't there). Unticking it goes back to your screen's full resolution. It does nothing with nGlide or Direct3D.");

        var g4 = Group(right, "Miscellaneous improvements");
        Check(g4, "t16", "T-16 Skyhopper as a selectable craft",
            "The T-16 from Beggar's Canyon becomes selectable on every mission that allows the X-wing (and on the " +
            "airspeeder missions with the option below). It gets its own bay in the hangar, between the V-wing and the Y-wing, with its " +
            "own launch.\r\n\r\n" +
            "In flight: X-wing laser sound and fire rate (10 shots/s), 6 proton torpedoes like the X-wing, the " +
            "X-wing's target lock and the X-wing's turn rates. The T-16 model is about three times the size of the " +
            "others, so its chase camera sits three times further back (like the X-wing's view, scaled up), the " +
            "crosshair is placed three times further out so shots land in it, and its hit box is made of 13 boxes " +
            "around the body, fin and wings instead of one big box (enemy shots no longer hit the empty air " +
            "around the fin and wings).\r\n\r\n" +
            "Also fixes two bugs in the game's own T-16 code that only show up outside Beggar's Canyon " +
            "(memory freed in the wrong order, and a control block too small for the targeting data).\r\n\r\n" +
            "Adds a new code section to the exe. Works with or without the options above.\r\n\r\n" +
            "Status: tested in full missions (hangar launch, combat, end cutscene) together with our tester's " +
            "other mods.");
        Check(g4, "anycraft", "Any craft on the airspeeder missions",
            "Defection at Corellia, Imperial Construction Yards, Escape from Fest and the Battle of Hoth only let you " +
            "fly the airspeeder, because they have AT-ATs.\r\n\r\n" +
            "Lets you pick the X-wing there, plus the A-wing, V-wing, Falcon and TIE Interceptor once you've " +
            "unlocked them, the same as a normal X-wing mission, and the T-16 if that option is installed. The " +
            "airspeeder stays the default in the hangar. AT-ATs can still only be brought down with the airspeeder's " +
            "tow cable, so where a mission needs that, take the airspeeder. (Replaces the earlier mission 7 only " +
            "option.)\r\n\r\n" +
            "Status: tested by our tester on mission 7 and on another airspeeder mission.");
        Check(g4, "kessel", "Any craft on Rescue on Kessel, all with the ion cannon",
            "Rescue on Kessel only lets you fly the Y-wing, because you need its ion cannon to stop the prison " +
            "trains.\r\n\r\n" +
            "Lets you pick any craft you've unlocked there (the Y-wing stays available and is still the default), " +
            "and every craft gets the Y-wing's ion cannon as its secondary weapon on this mission, with unlimited " +
            "shots like the Y-wing (the ammo number is hidden for it). With the T-16 option, the T-16's ion shots " +
            "are aimed at its crosshair like its lasers.\r\n\r\n" +
            "Status: tested.");
        Check(g4, "nonah", "Killable Imperial landing craft (The Search for the Nonah)",
            "The three Imperial landing craft in The Search for the Nonah have 1,000,000 health, so they can't be " +
            "shot down.\r\n\r\n" +
            "Lowers that to 8,000 (the Rebel shuttles have 2,000), so a sustained attack brings one down. Only " +
            "craft with that huge health value are changed.\r\n\r\n" +
            "Status: tested.");
        Check(g4, "bios", "Kasan Moor's biography always reachable",
            "Kasan Moor's page in Options > Biographies is only reachable once the game thinks you've got far " +
            "enough, and on some finished pilots the arrow from Wes Janson's page to hers never appears.\r\n\r\n" +
            "Always shows the arrow, so all six pages can be read.\r\n\r\nStatus: tested.");
        Check(g4, "failselect", "Game over returns to mission select",
            "When you run out of lives the game shows the high scores and drops you back to the main menu, so you " +
            "have to load your pilot again to retry.\r\n\r\n" +
            "Goes back to the mission select screen instead, with your lives reset, the same as after losing a " +
            "life. Handy with the one life option.\r\n\r\nStatus: tested.");
        Check(g4, "repair", "Every craft repairs itself",
            "In the stock game only the craft with an astromech droid or a crew slowly repair damage: the X-wing, " +
            "Y-wing, Naboo starfighter and Millennium Falcon (full health in 3 minutes).\r\n\r\n" +
            "Gives the same repair to the A-wing, V-wing, airspeeder, TIE Interceptor and T-16. Like the X-wing " +
            "losing its R2 unit, these craft stop repairing for the rest of that life once their health drops below " +
            "a quarter (there's no droid speech, as there's no droid). The Falcon keeps repairing as in the stock game.\r\n\r\n" +
            "Status: tested.");
        Check(g4, "gunsight", "Single solid orange crosshair",
            "The crosshair is two green rings: a big one close to the craft that the lasers never go through, and a " +
            "small one further out where the shots actually meet. The pale green is also hard to see against the " +
            "terrain.\r\n\r\n" +
            "Removes the big ring (also in the torpedo targeting view), so the crosshair is the small ring only, and " +
            "draws it in solid orange at twice the stock opacity, matching the Battle for Naboo mod. Aiming is " +
            "unchanged. Missile and torpedo lock markers keep their colours.\r\n\r\n" +
            "Status: tested.");
        Check(g4, "hudnumbers", "Bigger, centred HUD numbers",
            "The torpedo/missile count in the bottom-left is small and sits off-centre in its triangle, and the " +
            "lives number in the top-left sits off to the side of the craft icon.\r\n\r\n" +
            "Draws both numbers 1.5 times bigger, with the ammo count centred in its triangle and the lives number " +
            "centred over the craft icon.\r\n\r\nStatus: tested at 1920x1080 with the widescreen option.");
        Check(g4, "onelife", "One life (hard mode)",
            "You start every mission with one life instead of three, so being shot down fails the mission and you " +
            "restart it from the beginning. The lives number in the top-left (which would always read 1) is hidden; " +
            "the craft icon and torpedo count stay. The infinite-lives cheat code still works.\r\n\r\n" +
            "Status: tested.");
        Check(g4, "corsky", "Sunset sky and lighting on Defection at Corellia",
            "Defection at Corellia is set at night with a near-black sky and dark ground. This turns it into a " +
            "sunset: a copy of Imperial Construction Yards' orange cloud sky fading into a golden-amber horizon " +
            "and haze, Gerrard V's sunset lighting with warm light on the buildings, deeper teal water and " +
            "slightly greener grass. The sky, lighting and colours are stored in the game data (DATA\\OUT\\DATA.DAT); " +
            "Imperial Construction Yards and every other mission are unchanged.\r\n\r\n" +
            "To flip between this and the stock night look later, run \"Switch Corellia sky.cmd\" (see README).\r\n\r\n" +
            "Status: tested (full mission and ending cutscene).");
        Check(g4, "probeline", "Probe droid radio line always plays on Defection at Corellia",
            "Wedge's \"Imperial probe droids... dead ahead! Our defector must be hotter than we thought.\" is only " +
            "triggered when the wingmen reach the farms. If you get there first and shoot the probe droids, the " +
            "line never plays.\r\n\r\nThe line now also plays when the first probe droid is destroyed, whichever " +
            "comes first, and still only once.\r\n\r\nStatus: tested.");

        // info box
        info.Multiline = true; info.ReadOnly = true; info.ScrollBars = ScrollBars.Vertical;
        info.Size = new Size(1300, 118); info.BackColor = SystemColors.Info;
        info.Text = "Point at an option to see what it does.";
        root.Controls.Add(info);

        var bl = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0, 8, 0, 0) };
        install.Text = "Install selected"; install.AutoSize = true;
        install.Click += (s, e) => DoInstall();
        restore.Text = "Restore original game"; restore.AutoSize = true;
        restore.Click += (s, e) => DoRestore();
        var close = new Button { Text = "Close", AutoSize = true };
        close.Click += (s, e) => Close();
        bl.Controls.AddRange(new Control[] { install, restore, close });
        root.Controls.Add(bl);

        foreach (var key in new[] { "convergence", "rlflight", "full" })
            ((CheckBox)Opt(key).Box).CheckedChanged += (s, e) => UpdateEnabled();
        ((CheckBox)Opt("widescreen").Box).CheckedChanged += (s, e) => UpdateEnabled();
        // ticking Glide picks up a 4K setting that is already in dgVoodoo.conf, so installing never undoes it unasked
        ((CheckBox)Opt("glide").Box).CheckedChanged += (s, e) => { if (!loading) Set("glide4k", On("glide") && Voodoo4K(folder.Text.Trim().Trim('"'))); UpdateEnabled(); };

        string here = AppDomain.CurrentDomain.BaseDirectory;
        if (File.Exists(Path.Combine(here, ExeName))) folder.Text = here.TrimEnd('\\');
#if GOG
        else if (File.Exists(Path.Combine(here, "ROGUE", ExeName))) folder.Text = Path.Combine(here, "ROGUE");
#endif
        LoadFolder();
    }

    GroupBox Group(Control parent, string title) {
        var g = new GroupBox { Text = title, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Width = 640, MinimumSize = new Size(640, 0), Padding = new Padding(8, 4, 8, 6) };
        var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Location = new Point(8, 20) };
        g.Controls.Add(p);
        parent.Controls.Add(g);
        return g;
    }
    Control Panel(Control g) { return g is GroupBox ? g.Controls[0] : g; }

    void Hook(Option o) {
        o.Box.MouseEnter += (s, e) => info.Text = o.Title + "\r\n\r\n" + o.Info;
        o.Box.GotFocus += (s, e) => info.Text = o.Title + "\r\n\r\n" + o.Info;
        options.Add(o);
    }
    void Check(Control g, string key, string title, string text) {
        var c = new CheckBox { Text = title, AutoSize = true };
        Panel(g).Controls.Add(c);
        Hook(new Option { Key = key, Title = title, Info = text, Box = c });
    }
    void UpdateEnabled() {
        bool ok = baseExe != null;
        bool full = On("full"), canFull = ok && PakFile(Package.MainPak) != null;
        if (full && !canFull) { Set("full", false); full = false; }
        Opt("full").Box.Enabled = canFull;
        if (On("hd") && (!full || PakFile(Package.HdPak) == null)) Set("hd", false);
        Opt("hd").Box.Enabled = full && PakFile(Package.HdPak) != null;
        foreach (var k in PackageOnly) { if (!full) Set(k, false); Opt(k).Box.Enabled = full; }
        foreach (var k in PackageHas) { if (full) Set(k, true); Opt(k).Box.Enabled = ok && !full; }
        // RL flight lives in the convergence section; convergence drives the aim-assist finder
        if (On("rlflight")) Set("convergence", true);
        if (On("convergence")) Set("aimassist", false);
        Opt("convergence").Box.Enabled = ok && !On("rlflight") && !full;
        Opt("aimassist").Box.Enabled = ok && !On("convergence");
        rlButton.Enabled = ok && On("rlflight");
        // Glide: the menu gets 856x480 instead of the chosen 16:9 size, and the HUD numbers patch is for Direct3D
        res.Enabled = On("widescreen") && !On("glide") && ok;
        if (On("glide")) Set("hudnumbers", false); else Set("glide4k", false);
        Opt("glide4k").Box.Enabled = ok && On("glide");
        if (full && !fullWas && !loading) foreach (var k in PackageOnly.Concat(new[] { "camshake", "repair", "nonah", "failselect", "ceiling", "falconaim" })) Set(k, true);
        fullWas = full;
        if (full && !On("glide")) Set("hudnumbers", true);
        Opt("hudnumbers").Box.Enabled = ok && !On("glide") && !full;
        // draw distance replaces three widescreen runs and builds on the rest
        if (!On("widescreen")) Set("drawdist", false);
        Opt("drawdist").Box.Enabled = ok && On("widescreen") && !full;
    }
    // options that only exist in the package, and options the package always contains
    static readonly string[] PackageOnly = { "xwacockpit", "steering", "scopes", "targeting", "sunshadow", "tiepilots", "probedroids", "barkbombers" };
    static readonly string[] PackageHas = { "joystick", "deadzone", "convergence", "rlflight", "lasers", "linear", "smallmoves", "widescreen", "drawdist",
        "t16", "anycraft", "kessel", "bios", "gunsight", "corsky", "probeline" };
    bool fullWas;
    // the .pak files are looked for next to the installer, then in the game folder
    string PakFile(string name) {
        foreach (var d in new[] { AppDomain.CurrentDomain.BaseDirectory, folder.Text.Trim().Trim('"') })
            try { if (d.Length > 0 && File.Exists(Path.Combine(d, name))) return Path.Combine(d, name); } catch (ArgumentException) { }
        return null;
    }

    // Glide option (1.7). Device select 0x46BBB0 matches the registry VDEVICE name unless the override at
    // 0x5F888C (.data, default -2) is >= -1; -1 = first Glide device (same as the -d -1 switch), and with no
    // Glide device the loop ends on the last (Direct3D) device.
    static readonly Patch GlideDevice = new Patch("glide", new[] {
        new Run(0x1F708C, new byte[] { 0xFE, 0xFF, 0xFF, 0xFF }, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF }) });
    // Glide device mode list (fn 0x576880): mode 2 800x600 -> 856x480 (imm16 at 0x576B0B / 0x576B1C), so the
    // menu's 856x480 entry is offered; Glide's resolution table already maps 856x480 to GR_RESOLUTION_856x480.
    static readonly Patch GlideModes = new Patch("glidemodes", new[] {
        new Run(0x175F0B, new byte[] { 0x20, 0x03 }, new byte[] { 0x58, 0x03 }),
        new Run(0x175F1C, new byte[] { 0x58, 0x02 }, new byte[] { 0xE0, 0x01 }) });
    const int GlideW = 856, GlideH = 480;

    // Corellia sky. Sky loader 0x4CD590 loads "level/sky_%c" from the level number [0x704220] after a remap
    // (9->8, 0x10->0, 0x11->5); the remap at 0x4CD64F is rewritten compactly. 1.8/1.9 sent level 3 (Corellia)
    // to sky 6 (Imperial Construction Yards); 2.0 keeps level 3 on its own sky_3 record, which the DATA.DAT
    // part overwrites with a copy of sky 6 (warm horizon strip). Corellia's row of the per-level table
    // (0x5F8EB4, 0x30 each) takes level 6's +0x14 sky value and a golden-amber +0x18 / +0x1C sky and fog colour.
    static readonly Patch CorSky = new Patch("corsky", new[] {
        new Run(0xCBE4F, Hex("8b4dfc898d50ffffff83bd50ffffff09741483bd50ffffff10741483bd50ffffff117414eb19c745fc08000000eb10c745fc00000000eb07c745fc05000000"),
                         Hex("8b45fc83f8097502b00883f8107502b00083f8117502b00583f8037502b0038945fc9090909090909090909090909090909090909090909090909090909090")),
        new Run(0x1F7758, Hex("000040400d0f13ff101010ff"), Hex("0000c03fc69c6effc69c6eff")) });
    // the 1.8 / 1.9 version (sky 6, its grey-beige colours): still reads as this option, so reinstalling upgrades it
    static readonly Patch CorSky19 = new Patch("corsky19", new[] {
        new Run(0xCBE4F, CorSky.Runs[0].Old, Hex("8b45fc83f8097502b00883f8107502b00083f8117502b00583f8037502b0068945fc9090909090909090909090909090909090909090909090909090909090")),
        new Run(0x1F7758, CorSky.Runs[1].Old, Hex("0000c03fa89880ffa89880ff")) });
    // Joystick fix (3.0). The input setup 0x586050 asks DirectInput 3 when Windows reports NT and 5 on Windows 9x; Windows 10 / 11
    // list no joystick to DirectInput 3, and the game then reads leftover memory (every button = "BUTTON 1"). Always 5.
    static readonly Patch JoyFix = new Patch("joystick", new[] { new Run(0x185462, new byte[] { 0x25 }, new byte[] { 0xB8 }) });
    // Radar wedge fix (2.0, part of the Glide option). The wedge builder steps a slice angle with
    // a += 1 - frac(a + 0.5) stored as a float, which under Glide's FPU precision sometimes lands just below
    // the slice boundary, so one slice repeats up to 8 times and the wedge flashes as a solid cone. At real VA
    // 0x4776F4: a = trunc + 0.5 exactly (flds 0.5 [0x5C04A8]; fiaddl [ebp-0x38]; nop x3).
    static readonly Patch WedgeFix = new Patch("wedgefix", new[] {
        new Run(0x76AF4, Hex("d9054c045c00d865d4d845dc"), Hex("d905a8045c00da45c8909090")) });
    // Trooper colour fix (2.1, part of the Glide option). Animated palette sprites (stormtroopers, rebel pilots)
    // keep texture + palette per frame in one buffer; the Glide frame code (size 0x570CE0, swap 0x570D60) sizes
    // the palette at 3 bytes per colour (0x30 / 0x300) unless flag 0x8000, but the Glide palette converter writes
    // RGBA (4 bytes) at end - 0x40 / - 0x400, so each frame swap moved real colours 4..15 into slots 0..11 (4
    // shades darker). Always 0x40 / 0x400. Direct3D sizes its 3-byte palettes consistently.
    static readonly Patch TrooperFix = new Patch("trooperfix", new[] {
        new Run(0x17012D, Hex("83e01083c030"), Hex("83e00083c040")),
        new Run(0x17014B, Hex("25000100000500030000"), Hex("25000000000500040000")),
        new Run(0x170181, Hex("83e01083c030"), Hex("83e00083c040")),
        new Run(0x170198, Hex("25000100000500030000"), Hex("25000000000500040000")),
        new Run(0x1701C6, Hex("83e01083c030"), Hex("83e00083c040")),
        new Run(0x1701DD, Hex("25000100000500030000"), Hex("25000000000500040000")) });
    // Full-screen picture fix (3.0.5, part of the Glide option; src\glidebar: bar.s, bar.py, endm.py). The hangar and mission results are set up
    // by a player that writes a 640 x 480 picture straight to the screen. The Glide screen lock 0x577A00 adds the height of the top black bar
    // ([0x72E078], 70 rows, left on after a mission) to the address, so the picture ran past the end of the screen memory and the game could crash
    // (0x4EA2B0) after "Mission Complete". Version 1.2 corrected the same thing for Direct3D only (0x57C489). Now not added when writing.
    public static readonly Patch FilmFix = new Patch("filmfix", new[] {
        new Run(0x176E4C, Hex("0fbf0d78e072008b4424108b54240c0fafc803ca881df8126d00890e668b15e007790066895604668b0de2077900894608b00566894e06c7460c04000000c6461010c646110b884612884613c6461406c6461500884616c6461700c64618005eb0015b83c414c3"),
                         Hex("8b44241031c984db740a0fbf0d78e072000fafc8034c240c881df8126d00890e8b15e0077900895604894608c7460c04000000c74610100b0505c7461406000500c64618005eb0015b83c414c39090909090909090909090909090909090909090909090909090")) });
    // Probe droid line (2.1). Corellia's init registers Wedge's probe droid line (handler 0x4E06FD, speech 0x275
    // + 0x234) as a one-shot event on counter[4] >= 1, which only a wingman AI waypoint at the farms raises. The
    // registration at 0x4E0327 now calls a cave in the unreferenced Speech.c function 0x48B3FD that registers it
    // as before plus a new one-shot event on counter[0x1D] >= 1 (probe droid kills) doing counter[4] += 1.
    static readonly Patch ProbeLine = new Patch("probeline", new[] {
        new Run(0xDF727, Hex("6a016a046a006a0068fd064e00e8edb1f2ff83c414"), Hex("e8d1b0faff90909090909090909090909090909090")),
        new Run(0x8A7FD, Hex("558bec833d284d70000075198b451425ff00000085c0740f33c98a0d80c0640083f9107402eb258b551481e2ff000000f7da1bd283e208528b4510508a4d0c518b550852e80500000083c4105dc3"),
                         Hex("6a016a046a006a0068fd064e00e81701f8ff83c4146a016a1d6a006a006828b44800e80201f8ff83c414c36a016a04e82ffff7ff83c408c3cccccccccccccccccccccccccccccccccccccccccccc")) });

    // Corellia data (part of the sky option, DATA\OUT\DATA.DAT). 1.9 wrote only the lights block: each level's
    // terrain (level/lv_X) points to one (ambient RGB, object light RGB, sun RGB floats); Corellia's (lv_3) is
    // lit for night (ambient 24, objects 184, sun 32,48,48) and took Gerrard V's sunset values (ambient 85,
    // objects 207, sun 169,64,46). LightOld / LightNew are that 1.9 change, found by content (unique), so a 1.9
    // install is first put back to stock. 2.0's full change is CorData.Blob (runs, stock -> sunset): the lights
    // block with warm object light 240,215,190, Corellia's terrain texture palettes (lv_3_TEXT: deeper teal
    // water, greener grass) and sky 6's model and textures copied over sky_3 with a golden-amber horizon strip.
    static readonly byte[] LightOld = Hex("9500000018181800b8b8b80000000042000040420000404200000000");
    static readonly byte[] LightNew = Hex("9500000055555500cfcfcf0000002943000080420000384200000000");
    const string DataRel = @"DATA\OUT\DATA.DAT";
    static byte[] Hex(string h) {
        var b = new byte[h.Length / 2];
        for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(h.Substring(i * 2, 2), 16);
        return b;
    }

    // RL flight with any tight-turn button is the same patch: compare with the tested mask (button 9)
    static bool RlIsIn(byte[] exe, out int button) {
        button = 9;
        int o = PatchData.RlButtonOffset;
        if (exe.Length < o + 4) return false;
        uint mask = BitConverter.ToUInt32(exe, o);
        for (int i = 0; i < 32; i++) if (mask == 1u << i) button = i + 1;
        var norm = (byte[])exe.Clone();
        Buffer.BlockCopy(BitConverter.GetBytes(1 << 8), 0, norm, o, 4);
        return PatchFor("rlflight").IsIn(norm);
    }

    static string Md5(byte[] b) {
        using (var m = MD5.Create()) return BitConverter.ToString(m.ComputeHash(b)).Replace("-", "").ToLowerInvariant();
    }
    static Patch PatchFor(string key) { return PatchData.Groups.First(p => p.Key == key); }
    // widescreen run added in 1.5: per-mission terrain piece budget table (0x5EDF68, 20 x u16) doubled, so the
    // wider 16:9 view no longer runs out of pieces (black ground in Corellia's ending cutscene)
    const int PoolOffset = 0x1EC768;

    void LoadFolder() {
        baseExe = null;
        string dir = folder.Text.Trim().Trim('"');
#if GOG
        // GOG installs the game in a ROGUE subfolder of the folder you pick in GOG Galaxy / the setup
        if (dir.Length > 0 && !File.Exists(Path.Combine(dir, ExeName)) && File.Exists(Path.Combine(dir, "ROGUE", ExeName)))
            folder.Text = dir = Path.Combine(dir, "ROGUE");
#endif
        string exe = Path.Combine(dir, ExeName), bak = Path.Combine(dir, BackupName);
        install.Enabled = restore.Enabled = false;
        foreach (var o in options) o.Box.Enabled = false;
        res.Enabled = false;
        if (dir.Length == 0 || !File.Exists(exe)) {
            status.ForeColor = Color.DarkRed;
            status.Text = dir.Length == 0 ? "Choose the folder where Rogue Squadron is installed."
                                          : "\"" + ExeName + "\" was not found in that folder.";
            return;
        }
        byte[] cur;
        try { cur = File.ReadAllBytes(exe); }
        catch (Exception ex) { status.ForeColor = Color.DarkRed; status.Text = "Can't read the exe: " + ex.Message; return; }

#if STEAM
        string md5 = Md5(cur);
        if (md5 == SteamUnpackedMd5) {
            baseExe = cur;
            status.ForeColor = Color.DarkGreen;
            status.Text = "Found the Steam exe, unwrapped with Steamless. It will be backed up as \"" + BackupName + "\" before patching.";
        } else if (File.Exists(bak) && Md5(File.ReadAllBytes(bak)) == SteamUnpackedMd5) {
            baseExe = File.ReadAllBytes(bak);
            status.ForeColor = Color.DarkGreen;
            status.Text = "The exe is already modified. The installer will rebuild it from your backup \"" + BackupName + "\". The ticked options show what's installed now.";
        } else if (md5 == SteamPackedMd5) {
            status.ForeColor = Color.DarkRed;
            status.Text = "This is the Steam exe, still wrapped in Steam's DRM. Run Steamless on \"" + ExeName +
                          "\" and replace the exe with the \"" + ExeName + ".unpacked.exe\" it makes (see README), then try again.";
            return;
        } else if (File.Exists(bak) && Md5(File.ReadAllBytes(bak)) == SteamPackedMd5) {
            status.ForeColor = Color.DarkRed;
            status.Text = "The exe is modified, but the backup \"" + BackupName + "\" is Steam's wrapped exe, so there's nothing to rebuild from. " +
                          "Run Steamless on \"" + BackupName + "\" and rename the \".unpacked.exe\" it makes to \"" + BackupName +
                          "\" (replacing it), or use Verify integrity of game files in Steam and start again.";
            return;
        } else {
            status.ForeColor = Color.DarkRed;
            status.Text = "This isn't the Steam exe unwrapped with Steamless (MD5 " + SteamUnpackedMd5.ToUpper() +
                          "), and there's no matching \"" + BackupName + "\". For the CD or GOG version, use that version's installer.";
            return;
        }
#elif GOG
        if (Md5(cur) == GogMd5) {
            baseExe = cur;
            status.ForeColor = Color.DarkGreen;
            status.Text = "Found the GOG exe. It will be backed up as \"" + BackupName + "\" before patching.";
        } else if (File.Exists(bak) && Md5(File.ReadAllBytes(bak)) == GogMd5) {
            baseExe = File.ReadAllBytes(bak);
            status.ForeColor = Color.DarkGreen;
            status.Text = "The exe is already modified. The installer will rebuild it from your backup \"" + BackupName + "\". The ticked options show what's installed now.";
        } else {
            status.ForeColor = Color.DarkRed;
            status.Text = "This isn't the GOG version's exe (MD5 " + GogMd5.ToUpper() + "), and there's no matching \"" + BackupName +
                          "\". For the CD or Steam version, use that version's installer.";
            return;
        }
#else
        if (Md5(cur) == PatchData.OriginalMd5) {
            baseExe = cur;
            status.ForeColor = Color.DarkGreen;
            status.Text = "Found the original Rogue Squadron v1.2 exe. It will be backed up as \"" + BackupName + "\" before patching.";
        } else if (File.Exists(bak) && Md5(File.ReadAllBytes(bak)) == PatchData.OriginalMd5) {
            baseExe = File.ReadAllBytes(bak);
            status.ForeColor = Color.DarkGreen;
            status.Text = "The exe is already modified. The installer will rebuild it from your backup \"" + BackupName + "\". The ticked options show what's installed now.";
        } else {
            status.ForeColor = Color.DarkRed;
            status.Text = "This exe isn't the unmodified Rogue Squadron 3D v1.2 (US) exe (MD5 " + PatchData.OriginalMd5.ToUpper() +
                          "), and there's no matching \"" + BackupName + "\". Install the 1.2 update or restore the original exe, then try again. " +
                          "For the Steam or GOG version, use that version's installer.";
            return;
        }
#endif
        foreach (var o in options) o.Box.Enabled = true;
        install.Enabled = true;
        restore.Enabled = !ReferenceEquals(baseExe, cur);

        // reflect what is installed now (defaults for a clean exe)
        bool clean = ReferenceEquals(baseExe, cur);
        loading = true;
        var pk = clean ? null : Package.Detect(cur);
        fullWas = pk != null;
        Set("full", pk != null); Set("joystick", clean || JoyFix.IsIn(cur));
        foreach (var k in PackageOnly) Set(k, pk != null && pk[k]);
        if (pk != null) {
            foreach (var k in PackageHas) Set(k, true);
            foreach (var k in new[] { "camshake", "falconaim", "repair", "nonah", "failselect", "onelife", "ceiling" }) Set(k, pk[k]);
            if (cur[0x5D88E] == 0x90) Set("camshake", true);   // the first 3.0.5 build had only the camera and shake part: show it as on, installing again adds the rest
            Set("aimassist", false); Set("glide", GlideDevice.IsIn(cur)); Set("hudnumbers", !On("glide")); Set("glide4k", On("glide") && Voodoo4K(dir));
            uint bm = BitConverter.ToUInt32(cur, PatchData.RlButtonOffset);
            for (int i = 0; i < 16; i++) if (bm == 1u << i) rlButton.SelectedIndex = i;
            if (!On("glide")) SelectRes(cur);
            try { Set("hd", new FileInfo(Path.Combine(dir, DataRel)).Length > 300000000); } catch (IOException) { Set("hd", false); }
            if (PakFile(Package.MainPak) == null) status.Text += " To change anything, put \"" + Package.MainPak + "\" next to this installer first.";
            loading = false; UpdateEnabled();
            return;
        }
        Set("hd", false);
        foreach (var k in new[] { "camshake", "deadzone", "aimassist", "linear", "smallmoves", "ceiling", "gunsight", "hudnumbers", "bios" })
            Set(k, clean || PatchFor(k).IsIn(cur));
        Set("probeline", clean || ProbeLine.IsIn(cur));
        // versions 1.0-1.4 had no terrain piece budget run (0x1EC768): those installs still read as widescreen.
        // Draw distance rewrites three widescreen runs, so with it installed widescreen is in too.
        bool dd = !clean && PatchFor("drawdist").IsIn(cur);
        Set("widescreen", clean || dd || PatchFor("widescreen").IsIn(cur)
            || new Patch("widescreen", PatchFor("widescreen").Runs.Where(r => r.Offset != PoolOffset).ToArray()).IsIn(cur));
        Set("drawdist", dd);
        Set("onelife", !clean && PatchFor("onelife").IsIn(cur));
        // the T-16 section rewrites the section count (0xDE) and SizeOfImage (0x128) that convergence also sets
        Set("convergence", !clean && new Patch("convergence", PatchFor("convergence").Runs.Where(r => r.Offset != 0xDE && r.Offset != 0x129).ToArray()).IsIn(cur));
        int button = 9;
        Set("rlflight", !clean && RlIsIn(cur, out button));
        rlButton.SelectedIndex = Math.Min(Math.Max(button, 1), 16) - 1;
        Set("lasers", !clean && PatchFor("lasers").IsIn(cur));
        Set("t16", !clean && (PatchFor("t16").IsIn(cur) || PatchFor("t16x").IsIn(cur)));
        // the 1.2 "mission7" option is a subset of "anycraft" (same bytes), so it reads as anycraft
        Set("anycraft", !clean && (PatchFor("anycraft").IsIn(cur) || PatchFor("mission7").IsIn(cur)));
        Set("repair", !clean && PatchFor("repair").IsIn(cur));
        foreach (var k in new[] { "kessel", "nonah", "failselect", "falconaim" })
            Set(k, !clean && PatchFor(k).IsIn(cur));
        // version 1.3 gave the Nonah landing craft 10,000 health (now 8,000): still reads as this option
        if (!clean && !On("nonah")) {
            var r = PatchFor("nonah").Runs[0];
            var old13 = (byte[])r.New.Clone(); old13[10] = 0x10; old13[11] = 0x27;
            Set("nonah", new Patch("nonah", new[] { new Run(r.Offset, r.Old, old13) }).IsIn(cur));
        }
        Set("glide", !clean && GlideDevice.IsIn(cur));
        Set("glide4k", On("glide") && Voodoo4K(dir));
        Set("corsky", !clean && (CorSky.IsIn(cur) || CorSky19.IsIn(cur)));
        if (!clean && On("widescreen")) SelectRes(cur);
        loading = false;
        UpdateEnabled();
    }
    bool loading;
    void SelectRes(byte[] cur) {
        int w = BitConverter.ToInt32(cur, PatchData.ResolutionOffset), h = BitConverter.ToInt32(cur, PatchData.ResolutionOffset + 4);
        for (int i = 0; i < Resolutions.Length; i++) if (Resolutions[i][0] == w && Resolutions[i][1] == h) res.SelectedIndex = i;
    }

    byte[] Build(List<string> applied) {
        if (On("full")) {
            var rs = Resolutions[res.SelectedIndex];
            var pkg = Package.BuildExe(baseExe, k => k == "bios" || k == "probeline" || On(k), On("glide"), rlButton.SelectedIndex + 1, rs[0], rs[1]);
            applied.Add("The complete package" + (On("hd") ? " with HD textures" : ""));
            foreach (var k in PackageOnly.Concat(new[] { "camshake", "falconaim", "ceiling", "nonah", "failselect", "repair", "onelife" })) if (On(k)) applied.Add(Opt(k).Title);
            applied.Add("Tight turn on joystick button " + (rlButton.SelectedIndex + 1));
            applied.Add(On("glide") ? "Glide renderer (856 x 480 in the video menu)" : "Video menu: 1280 x 1024 replaced by " + rs[0] + " x " + rs[1]);
            return pkg;
        }
        var keys = new List<string>();
        // convergence before rlflight: RL flight's code goes into the section convergence adds
        // drawdist right after widescreen: its old bytes are widescreen's output
        foreach (var k in new[] { "camshake", "deadzone", "aimassist", "falconaim", "linear", "widescreen", "drawdist", "ceiling", "smallmoves", "convergence", "rlflight", "lasers", "anycraft", "kessel", "nonah", "bios", "repair", "gunsight", "hudnumbers", "onelife", "failselect" })
            if (On(k)) keys.Add(k);
        if (keys.Contains("rlflight") && !keys.Contains("convergence")) throw new InvalidOperationException("Rogue Leader flight needs laser convergence.");
        if (keys.Contains("drawdist") && !keys.Contains("widescreen")) throw new InvalidOperationException("Draw distance needs widescreen.");
        if (keys.Contains("convergence")) keys.Remove("aimassist");

        int len = Math.Max(baseExe.Length, keys.Select(k => PatchFor(k).End).DefaultIfEmpty(0).Max());
        var img = new byte[len];
        Buffer.BlockCopy(baseExe, 0, img, 0, baseExe.Length);
        foreach (var k in keys) {
            foreach (var r in PatchFor(k).Runs) {
                for (int i = 0; i < r.Old.Length; i++)
                    if (img[r.Offset + i] != r.Old[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for " + k);
                Buffer.BlockCopy(r.New, 0, img, r.Offset, r.New.Length);
            }
            applied.Add(Opt(k).Title + (k == "rlflight" ? " (tight turn on joystick button " + (rlButton.SelectedIndex + 1) + ")" : ""));
        }
        if (keys.Contains("rlflight"))
            Buffer.BlockCopy(BitConverter.GetBytes(1 << rlButton.SelectedIndex), 0, img, PatchData.RlButtonOffset, 4);
        if (On("joystick")) { foreach (var r in JoyFix.Runs) { if (img[r.Offset] != r.Old[0]) throw new InvalidOperationException("Unexpected bytes for the joystick fix"); img[r.Offset] = r.New[0]; } applied.Add(Opt("joystick").Title); }
        if (On("t16")) { img = AddT16(img, keys.Contains("kessel")); applied.Add(Opt("t16").Title); }
        // after the T-16: its section must keep the RVA its runs were built for
        if (keys.Contains("drawdist")) img = AddDrawDist(img);
        bool glide = On("glide");
        if (keys.Contains("widescreen")) {
            var r = glide ? new[] { GlideW, GlideH } : Resolutions[res.SelectedIndex];
            Buffer.BlockCopy(BitConverter.GetBytes(r[0]), 0, img, PatchData.ResolutionOffset, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(r[1]), 0, img, PatchData.ResolutionOffset + 4, 4);
            applied.Add("Video menu: 1280 x 1024 replaced by " + r[0] + " x " + r[1]);
        }
        if (glide) {
            var gp = (keys.Contains("widescreen") ? GlideDevice.Runs.Concat(GlideModes.Runs) : GlideDevice.Runs).Concat(WedgeFix.Runs).Concat(TrooperFix.Runs).Concat(FilmFix.Runs);
            foreach (var r in gp) {
                for (int i = 0; i < r.Old.Length; i++)
                    if (img[r.Offset + i] != r.Old[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for glide");
                Buffer.BlockCopy(r.New, 0, img, r.Offset, r.New.Length);
            }
            applied.Add(Opt("glide").Title.Split('(')[0].Trim() + (keys.Contains("widescreen") ? " (856 x 480 in the Glide mode list)" : ""));
        }
        if (On("corsky")) {
            foreach (var r in CorSky.Runs) {
                for (int i = 0; i < r.Old.Length; i++)
                    if (img[r.Offset + i] != r.Old[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for corsky");
                Buffer.BlockCopy(r.New, 0, img, r.Offset, r.New.Length);
            }
            applied.Add(Opt("corsky").Title);
        }
        if (On("probeline")) {
            foreach (var r in ProbeLine.Runs) {
                for (int i = 0; i < r.Old.Length; i++)
                    if (img[r.Offset + i] != r.Old[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for probeline");
                Buffer.BlockCopy(r.New, 0, img, r.Offset, r.New.Length);
            }
            applied.Add(Opt("probeline").Title);
        }
        return img;
    }

    // Appends the ".t16" section after the exe's last section (RVA 0x3FF000 on its own, 0x400000
    // after the .conv section of the laser convergence option) and applies the runs built for that RVA:
    // the 1.2 T-16 runs, the 1.3 update (camera, crosshair, turn values, hit boxes) and, with the
    // Kessel option, the T-16 ion cannon aim.
    static byte[] AddT16(byte[] img, bool ion) {
        int pe = BitConverter.ToInt32(img, 0x3C);
        int n = BitConverter.ToUInt16(img, pe + 6);
        int tab = pe + 24 + BitConverter.ToUInt16(img, pe + 20);
        int last = tab + (n - 1) * 40;
        int vs = BitConverter.ToInt32(img, last + 8), va = BitConverter.ToInt32(img, last + 12), rs = BitConverter.ToInt32(img, last + 16);
        int rva = (va + Math.Max(vs, rs) + 0xFFF) & ~0xFFF;
        Patch p, upd, pion; byte[] sec;
        if (rva == 0x3FF000) { p = PatchFor("t16"); upd = PatchFor("t16b"); pion = PatchFor("t16ion"); sec = PatchData.T16Section_3FF000; }
        else if (rva == 0x400000) { p = PatchFor("t16x"); upd = PatchFor("t16xb"); pion = PatchFor("t16xion"); sec = PatchData.T16Section_400000; }
        else throw new InvalidOperationException("Unexpected section layout for the T-16 (next RVA 0x" + rva.ToString("X") + ")");
        int size = PatchData.T16SectionSize, h = tab + n * 40;
        for (int i = 0; i < 40; i++) if (img[h + i] != 0) throw new InvalidOperationException("No free section header for the T-16");
        var outp = new byte[img.Length + size];
        Buffer.BlockCopy(img, 0, outp, 0, img.Length);
        var name = new byte[] { (byte)'.', (byte)'t', (byte)'1', (byte)'6', 0, 0, 0, 0 };
        Buffer.BlockCopy(name, 0, outp, h, 8);
        Buffer.BlockCopy(BitConverter.GetBytes(size), 0, outp, h + 8, 4);          // VirtualSize
        Buffer.BlockCopy(BitConverter.GetBytes(rva), 0, outp, h + 12, 4);          // VirtualAddress
        Buffer.BlockCopy(BitConverter.GetBytes(size), 0, outp, h + 16, 4);         // SizeOfRawData
        Buffer.BlockCopy(BitConverter.GetBytes(img.Length), 0, outp, h + 20, 4);   // PointerToRawData
        Buffer.BlockCopy(BitConverter.GetBytes(unchecked((int)0xE0000020)), 0, outp, h + 36, 4);
        Buffer.BlockCopy(BitConverter.GetBytes((ushort)(n + 1)), 0, outp, pe + 6, 2);
        Buffer.BlockCopy(BitConverter.GetBytes(rva + size), 0, outp, pe + 0x50, 4); // SizeOfImage
        var runs = p.Runs.Concat(upd.Runs);
        if (ion) runs = runs.Concat(pion.Runs);
        foreach (var r in runs) {
            for (int i = 0; i < r.Old.Length; i++)
                if (outp[r.Offset + i] != r.Old[i]) throw new InvalidOperationException("Unexpected bytes at 0x" + r.Offset.ToString("X") + " for the T-16");
            Buffer.BlockCopy(r.New, 0, outp, r.Offset, r.New.Length);
        }
        Buffer.BlockCopy(sec, 0, outp, img.Length, size);
        return outp;
    }

    // The draw distance code caves use absolute addresses at VA 0x800C00..0x800FFF. With convergence and
    // the T-16 that is the unused tail of the ".t16" section (RVA 0x400000); otherwise a ".dd" section is
    // appended that maps it: at RVA 0x400000 after ".conv" or a ".t16" at 0x3FF000, or at RVA 0x3FF000
    // (2 pages) when no section has been added.
    static byte[] AddDrawDist(byte[] img) {
        var cave = PatchData.DrawDistCave;
        int crva = PatchData.DrawDistCaveVa - 0x400000;
        int pe = BitConverter.ToInt32(img, 0x3C);
        int n = BitConverter.ToUInt16(img, pe + 6);
        int tab = pe + 24 + BitConverter.ToUInt16(img, pe + 20);
        for (int s = 0; s < n; s++) {
            int h = tab + s * 40;
            int vs = BitConverter.ToInt32(img, h + 8), va = BitConverter.ToInt32(img, h + 12);
            int rs = BitConverter.ToInt32(img, h + 16), ptr = BitConverter.ToInt32(img, h + 20);
            if (crva < va || crva >= va + Math.Max(vs, rs)) continue;
            if (crva + cave.Length > va + Math.Min(vs, rs)) throw new InvalidOperationException("No room for the draw distance code at VA 0x" + PatchData.DrawDistCaveVa.ToString("X"));
            int fo = ptr + crva - va;
            for (int i = 0; i < cave.Length; i++)
                if (img[fo + i] != 0) throw new InvalidOperationException("The draw distance code area at VA 0x" + PatchData.DrawDistCaveVa.ToString("X") + " is in use");
            var copy = (byte[])img.Clone();
            Buffer.BlockCopy(cave, 0, copy, fo, cave.Length);
            return copy;
        }
        int last = tab + (n - 1) * 40;
        int lvs = BitConverter.ToInt32(img, last + 8), lva = BitConverter.ToInt32(img, last + 12), lrs = BitConverter.ToInt32(img, last + 16);
        int rva = (lva + Math.Max(lvs, lrs) + 0xFFF) & ~0xFFF;
        if (rva != 0x3FF000 && rva != 0x400000) throw new InvalidOperationException("Unexpected section layout for draw distance (next RVA 0x" + rva.ToString("X") + ")");
        int size = (crva & ~0xFFF) + 0x1000 - rva, hd = tab + n * 40;
        for (int i = 0; i < 40; i++) if (img[hd + i] != 0) throw new InvalidOperationException("No free section header for draw distance");
        var outp = new byte[img.Length + size];
        Buffer.BlockCopy(img, 0, outp, 0, img.Length);
        var name = new byte[] { (byte)'.', (byte)'d', (byte)'d', 0, 0, 0, 0, 0 };
        Buffer.BlockCopy(name, 0, outp, hd, 8);
        Buffer.BlockCopy(BitConverter.GetBytes(size), 0, outp, hd + 8, 4);          // VirtualSize
        Buffer.BlockCopy(BitConverter.GetBytes(rva), 0, outp, hd + 12, 4);          // VirtualAddress
        Buffer.BlockCopy(BitConverter.GetBytes(size), 0, outp, hd + 16, 4);         // SizeOfRawData
        Buffer.BlockCopy(BitConverter.GetBytes(img.Length), 0, outp, hd + 20, 4);   // PointerToRawData
        Buffer.BlockCopy(BitConverter.GetBytes(unchecked((int)0xE0000020)), 0, outp, hd + 36, 4);
        Buffer.BlockCopy(BitConverter.GetBytes((ushort)(n + 1)), 0, outp, pe + 6, 2);
        Buffer.BlockCopy(BitConverter.GetBytes(rva + size), 0, outp, pe + 0x50, 4); // SizeOfImage
        Buffer.BlockCopy(cave, 0, outp, img.Length + crva - rva, cave.Length);
        return outp;
    }

    const string BundleName = "Bundle.002", BundleBackup = "Bundle.002.original";

    // The convergence option's in-game toggle lives in Bundle.002 (BundleMenu.cs). Adds it when
    // wanted, otherwise puts the backed-up file back. Problems here never stop the exe install:
    // without the toggle convergence simply stays on.
    static string ApplyMenu(string dir, bool want) {
        string b = Path.Combine(dir, BundleName), bb = Path.Combine(dir, BundleBackup);
        try {
            if (!File.Exists(b)) return want ? "\"" + BundleName + "\" wasn't found, so the in-game convergence toggle wasn't added (convergence is always on)." : "";
            byte[] cur = File.ReadAllBytes(b);
            bool patched = BundleMenu.IsPatched(cur);
            if (!want) {
                if (patched && File.Exists(bb) && !BundleMenu.IsPatched(File.ReadAllBytes(bb))) {
                    File.Copy(bb, b, true);
                    return "\"" + BundleName + "\" was restored from \"" + BundleBackup + "\".";
                }
                return "";
            }
            if (patched) return "";
            if (!File.Exists(bb)) File.WriteAllBytes(bb, cur);
            File.WriteAllBytes(b, BundleMenu.Patch(cur));
            return "\"Enable Laser Convergence\" was added to Options > General Settings (\"" + BundleName + "\" backed up as \"" + BundleBackup + "\").";
        } catch (Exception ex) {
            return want ? "The in-game convergence toggle couldn't be added (" + ex.Message + "), so convergence is always on." : "";
        }
    }

    // Index of the only occurrence of p in d; -1 if none, -2 if more than one.
    static int Find(byte[] d, byte[] p) {
        int hit = -1;
        for (int i = 0; i + p.Length <= d.Length; i++) {
            if (d[i] != p[0]) continue;
            int j = 1;
            while (j < p.Length && d[i + j] == p[j]) j++;
            if (j < p.Length) continue;
            if (hit >= 0) return -2;
            hit = i;
        }
        return hit;
    }

    static List<Run> corRuns;
    static List<Run> CorRuns() {
        if (corRuns != null) return corRuns;
        var list = new List<Run>();
        using (var z = new System.IO.Compression.GZipStream(new MemoryStream(Convert.FromBase64String(CorData.Blob)), System.IO.Compression.CompressionMode.Decompress))
        using (var r = new BinaryReader(z)) {
            while (true) {
                byte[] h = r.ReadBytes(8);
                if (h.Length < 8) break;
                int off = BitConverter.ToInt32(h, 0), n = BitConverter.ToInt32(h, 4);
                list.Add(new Run(off, r.ReadBytes(n), r.ReadBytes(n)));
            }
        }
        return corRuns = list;
    }
    static bool RunsAre(byte[] d, List<Run> runs, bool nw) {
        foreach (var r in runs) {
            byte[] b = nw ? r.New : r.Old;
            if (r.Offset + b.Length > d.Length) return false;
            for (int i = 0; i < b.Length; i++) if (d[r.Offset + i] != b[i]) return false;
        }
        return true;
    }

    // The data part of the Corellia sky option: writes the sunset changes when wanted, otherwise puts the stock
    // bytes back (both are known, so no backup file is needed). Every run is checked first, so the file is
    // either fully changed or left alone. Problems here never stop the exe install.
    static string ApplyCorData(string dir, bool want) {
        string p = Path.Combine(dir, DataRel);
        try {
            if (!File.Exists(p))
                return want ? "\"" + DataRel + "\" wasn't found, so Corellia keeps its night sky colours and lighting." : "";
            byte[] d = File.ReadAllBytes(p);
            var writes = new List<KeyValuePair<int, byte[]>>();
            int l19 = Find(d, LightNew);
            if (l19 >= 0) {   // 1.9 install: back to stock lighting first
                Buffer.BlockCopy(LightOld, 0, d, l19, LightOld.Length);
                writes.Add(new KeyValuePair<int, byte[]>(l19, LightOld));
            }
            var runs = CorRuns();
            bool isNew = RunsAre(d, runs, true), isOld = RunsAre(d, runs, false);
            string msg;
            if (want ? isNew : isOld) msg = "";
            else if (want ? isOld : isNew) {
                foreach (var r in runs) writes.Add(new KeyValuePair<int, byte[]>(r.Offset, want ? r.New : r.Old));
                msg = want ? "Corellia's sunset sky, lighting and colours were written to \"" + DataRel + "\" (unticking the option puts the original data back)."
                           : "Corellia's original sky, lighting and colours were put back in \"" + DataRel + "\".";
            } else {
                msg = want ? "Corellia's data in \"" + DataRel + "\" isn't the stock game's (different or modified game data?), so it was left alone: Corellia keeps its night look."
                           : "Corellia's data in \"" + DataRel + "\" isn't the version this installer writes, so it was left alone.";
                if (writes.Count == 0) return msg;
            }
            if (writes.Count > 0)
                using (var f = new FileStream(p, FileMode.Open, FileAccess.Write))
                    foreach (var w in writes) { f.Position = w.Key; f.Write(w.Value, 0, w.Value.Length); }
            return msg;
        } catch (Exception ex) {
            return want ? "Corellia's data couldn't be changed (" + ex.Message + "), so it keeps its night look."
                        : "Corellia's original data couldn't be put back in \"" + DataRel + "\" (" + ex.Message + ").";
        }
    }

    // command-line mode (Switch Corellia sky.cmd) has no visible window to own the message boxes
    bool cli;
    public static Action<string> Quiet;   // tests: collects the messages instead of showing them
    DialogResult Msg(string text, string title, MessageBoxButtons b, MessageBoxIcon i) {
        if (Quiet != null) { Quiet(text); return b == MessageBoxButtons.YesNo ? DialogResult.Yes : DialogResult.OK; }
        return cli ? MessageBox.Show(text, title, b, i) : MessageBox.Show(this, text, title, b, i);
    }

    const string DataBackup = "DATA.original.DAT";
    const long StockLen = 31670192;

    // Finds the player's untouched game data (the backup, or the current file after undoing a 1.9 - 2.1 Corellia sky) and makes sure
    // it is saved as DATA.original.DAT. Returns null with a reason if there is none.
    string StockData(string dir, string wantMd5, out string why) {
        string p = Path.Combine(dir, DataRel), b = Path.Combine(Path.GetDirectoryName(p), DataBackup);
        why = null;
        if (File.Exists(b)) { if (Package.FileMd5(b) == wantMd5) return b; why = "\"" + DataBackup + "\" isn't the original game data."; }
        if (!File.Exists(p)) { why = "\"" + DataRel + "\" wasn't found. The package needs a full installation of the game (all data copied to the hard disk)."; return null; }
        if (new FileInfo(p).Length != StockLen) { why = why ?? "\"" + DataRel + "\" isn't the original v1.2 game data, and there's no \"" + DataBackup + "\" to go back to."; return null; }
        byte[] d = File.ReadAllBytes(p);
        int l19 = Find(d, LightNew);
        if (l19 >= 0) Buffer.BlockCopy(LightOld, 0, d, l19, LightOld.Length);
        if (RunsAre(d, CorRuns(), true)) foreach (var r in CorRuns()) Buffer.BlockCopy(r.Old, 0, d, r.Offset, r.Old.Length);
        if (Md5(d) != wantMd5) { why = "\"" + DataRel + "\" is different from the v1.2 game data this package was made for (MD5 " + Md5(d).ToUpper() + ")."; return null; }
        if (File.Exists(b)) File.Move(b, NewName(b));
        File.WriteAllBytes(b, d);
        why = null;
        return b;
    }
    static string NewName(string p) { for (int i = 1; ; i++) { string n = p + ".old" + i; if (!File.Exists(n)) return n; } }

    // Prepares the wanted game data as DATA.DAT.new. Returns "" when nothing has to change; null + why when it can't be done.
    string PrepareData(string dir, bool full, bool hd, Action<string, double> report, out string why) {
        string p = Path.Combine(dir, DataRel), n = p + ".new", t = p + ".tmp", b = Path.Combine(Path.GetDirectoryName(p), DataBackup);
        why = null;
        foreach (var x in new[] { n, t }) if (File.Exists(x)) File.Delete(x);
        if (!full) {
            if (!File.Exists(b) || !File.Exists(p) || new FileInfo(p).Length <= StockLen) return "";   // the package isn't there
            report("Putting the original game data back", 0);
            File.Copy(b, n); return n;
        }
        var m = new Package.Pak(PakFile(Package.MainPak)); var h = hd ? new Package.Pak(PakFile(Package.HdPak)) : null;
        if (h != null && h.SrcMd5 != m.DstMd5) { why = "The HD textures file belongs to another version of the package."; return null; }
        var want = h ?? m;
        report("Checking the game data", 0);
        if (File.Exists(p) && Package.IsFinished(p, want)) return "";
        string src = StockData(dir, m.SrcMd5, out why);
        if (src == null) return null;
        long need = m.DstLen + (h != null ? h.DstLen : 0) + 50000000;
        var drive = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(p)));
        if (drive.AvailableFreeSpace < need) { why = "Drive " + drive.Name + " needs " + need / 1000000 + " MB of free space (it has " + drive.AvailableFreeSpace / 1000000 + " MB)."; return null; }
        if (h == null) { Package.Apply(m, src, n, x => report("Building the game data", x)); Sand(n); return n; }
        try {
            Package.Apply(m, src, t, x => report("Building the game data (1 of 2)", x));
            Package.Apply(h, t, n, x => report("Adding the HD textures (2 of 2)", x));
        } finally { File.Delete(t); }
        Sand(n); return n;
    }
    static void Sand(string n) { try { Package.TintSand(n); } catch { try { File.Delete(n); } catch (Exception) { } throw; } }

    // Runs the long part on its own thread behind a small progress window.
    void Work(Action<Action<string, double>> job) {
        if (cli) { job((a, b) => { }); return; }
        Exception err = null; bool done = false;
        using (var f = new Form { Text = Text, FormBorderStyle = FormBorderStyle.FixedDialog, ControlBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(420, 84), Font = Font, ShowInTaskbar = false }) {
            var l = new Label { Location = new Point(14, 14), Size = new Size(392, 20), Text = "Working..." };
            var bar = new ProgressBar { Location = new Point(14, 42), Size = new Size(392, 22), Maximum = 1000 };
            f.Controls.Add(l); f.Controls.Add(bar);
            f.FormClosing += (s, e) => { if (!done) e.Cancel = true; };
            f.Shown += (s, e) => new System.Threading.Thread(() => {
                try { job((a, x) => f.BeginInvoke((Action)(() => { l.Text = a + "..."; bar.Value = Math.Max(0, Math.Min(1000, (int)(x * 1000))); }))); }
                catch (Exception ex) { err = ex; }
                f.BeginInvoke((Action)(() => { done = true; f.Close(); }));
            }) { IsBackground = true }.Start();
            f.ShowDialog(this);
        }
        if (err != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(err).Throw();
    }

    // The Resolution line of dgVoodoo.conf's [Glide] section ([DirectX] has one too). Group 2 = the value.
    static readonly System.Text.RegularExpressions.Regex GlideRes = new System.Text.RegularExpressions.Regex(@"(?m)(^[ \t]*\[Glide\][^\r\n]*(?:\r?\n(?![ \t]*\[)[^\r\n]*)*?\r?\n[ \t]*Resolution[ \t]*=[ \t]*)([^\r\n]*)");
    static readonly System.Text.Encoding ConfEnc = System.Text.Encoding.GetEncoding(28591);
    static bool Is4K(string value) {   // "h:3840, v:2160" or "3840x2160", or larger
        var m = System.Text.RegularExpressions.Regex.Match(value, @"h:\s*(\d{3,5})|(\d{3,5})\s*x\s*\d{3,5}");
        return m.Success && int.Parse(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) >= 3840;
    }
    // 4K is larger than most screens. With dgVoodoo's default ("unspecified") the picture then depends on display modes the driver may or may not
    // offer; with stretched_ar dgVoodoo keeps the screen's own mode and does the shrinking itself.
    const string General = "[General]\r\n\r\nScalingMode = stretched_ar\r\n\r\n";
    static string SetScaling(string t) {
        var rx = new System.Text.RegularExpressions.Regex(@"(?m)^([ \t]*ScalingMode[ \t]*=[ \t]*)([^\r\n]*)");
        var m = rx.Match(t);
        if (m.Success) return m.Groups[2].Value.Trim().Length > 0 && m.Groups[2].Value.Trim() != "unspecified" ? t : t.Substring(0, m.Groups[2].Index) + "stretched_ar" + t.Substring(m.Groups[2].Index + m.Groups[2].Length);
        m = System.Text.RegularExpressions.Regex.Match(t, @"(?m)^[ \t]*\[General\][^\r\n]*");
        if (m.Success) return t.Insert(m.Index + m.Length, "\r\nScalingMode = stretched_ar");
        m = System.Text.RegularExpressions.Regex.Match(t, @"(?m)^[ \t]*\[Glide\]");
        return m.Success ? t.Insert(m.Index, General) : t;
    }
    // The game asks Glide for gamma 1.3. In full screen dgVoodoo 2.55 only applies it with this setting on (its default is off), and without it
    // the whole picture is too dark.
    static string SetGamma(string t) { return TurnOn(t, "InheritColorProfileInFullScreenMode"); }
    static string TurnOn(string t, string name) {   // sets a true/false line of [General] to true
        string line = name + " = true";
        var rx = new System.Text.RegularExpressions.Regex(@"(?mi)^([ \t]*" + name + @"[ \t]*=[ \t]*)([^\r\n;]*)");
        var m = rx.Match(t);
        if (m.Success) return m.Groups[2].Value.Trim().ToLowerInvariant() == "true" ? t : t.Substring(0, m.Groups[2].Index) + "true" + t.Substring(m.Groups[2].Index + m.Groups[2].Length);
        m = System.Text.RegularExpressions.Regex.Match(t, @"(?mi)^[ \t]*\[General\][^\r\n]*");
        if (m.Success) return t.Insert(m.Index + m.Length, "\r\n" + line);
        m = System.Text.RegularExpressions.Regex.Match(t, @"(?mi)^[ \t]*\[Glide\]");
        return m.Success ? t.Insert(m.Index, "[General]\r\n\r\n" + line + "\r\n\r\n") : t;
    }
    // The game always asks Glide for 60 Hz (grSstWinOpen, VA 0x5767FE), whatever the screen can do. refrate in dgVoodoo.conf overrides that. Capped at
    // 120, the fastest the game was flown at. Returns 0 (leave it out) when nothing above 60 fits.
    const int MaxRate = 120;
    static int PickRate(int now, IEnumerable<int> listed) {
        int top = Math.Min(now, MaxRate), r = listed.Where(x => x <= top).DefaultIfEmpty(0).Max();
        return r > 60 ? r : 0;
    }
    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    static extern bool EnumDisplaySettingsA(string device, int mode, byte[] devmode);
    static int[] DisplayMode(int i) {   // width, height, Hz of the main screen's mode i (-1 = now), null = no such mode
        var b = new byte[156]; b[36] = 156;
        return EnumDisplaySettingsA(null, i, b) ? new[] { BitConverter.ToInt32(b, 108), BitConverter.ToInt32(b, 112), BitConverter.ToInt32(b, 120) } : null;
    }
    static int ScreenRate() {
        try {
            var now = DisplayMode(-1); if (now == null) return 0;
            var all = new List<int>(); int[] m;
            for (int i = 0; (m = DisplayMode(i)) != null; i++) if (m[0] == now[0] && m[1] == now[1]) all.Add(m[2]);
            return PickRate(now[2], all);
        } catch (Exception) { return 0; }
    }
    // adds the rate to [Glide] Resolution, unless the player's file already has one ("refrate:119" or "1920x1080@119"). dgVoodoo 2.55 ignores
    // it and stays at 60 Hz unless EnumerateRefreshRates is on as well (its default is off).
    static string SetRate(string t, int rate) {
        var g = GlideRes.Match(t);
        if (rate == 0 || !g.Success) return t;
        string v = g.Groups[2].Value.Split(';')[0].TrimEnd();
        if (v.Length == 0 || v.Contains("@") || v.IndexOf("refrate", StringComparison.OrdinalIgnoreCase) >= 0) return t;
        return TurnOn(t.Insert(g.Groups[2].Index + v.Length, ", refrate:" + rate), "EnumerateRefreshRates");
    }
    static bool Voodoo4K(string dir) {
        try { var m = GlideRes.Match(File.ReadAllText(Path.Combine(dir, "dgVoodoo.conf"), ConfEnc)); return m.Success && Is4K(m.Groups[2].Value); } catch (Exception) { return false; }
    }

    // dgVoodoo gives the Glide renderer 1998-sized texture memory by default; the package's skies and textures need more. Also sets the brightness (SetGamma) and sets or clears 4K.
    string FixVoodoo(string dir, bool full, bool k4) {
        string c = Path.Combine(dir, "dgVoodoo.conf"), size = k4 ? "h:3840, v:2160" : "max"; int hz = ScreenRate();
        try {
            if (!File.Exists(c)) {
                // dgVoodoo 2.55 comes without a dgVoodoo.conf, and its control panel saves to the user folder by default. With dgVoodoo's
                // default texture memory the package shows a black screen, and without its colour setting every picture is too dark, so write a small file here
                // (it wins over the user folder).
                File.WriteAllText(c, SetRate("Version = 0x255\r\n\r\n[General]\r\n\r\n" + (k4 ? "ScalingMode = stretched_ar\r\n" : "") + "InheritColorProfileInFullScreenMode = true\r\n\r\n[Glide]\r\n\r\nVideoCard = other_greater\r\nOnboardRAM = 128\r\nMemorySizeOfTMU = 65536\r\nNumberOfTMUs = 2\r\nResolution = " + size + "\r\nAntialiasing = 4x\r\n3DfxWatermark = false\r\n", hz), System.Text.Encoding.ASCII);
                return "dgVoodoo.conf was created in the game folder with the Glide settings the game needs (" + (k4 ? "drawn at 3840 x 2160" : "your screen's full resolution") + (hz > 0 ? ", " + hz + " Hz" : "") + ", 4x antialiasing). dgVoodoo 2 uses it; other Glide wrappers ignore it.";
            }
            string t = File.ReadAllText(c, ConfEnc), o = t, said = "";
            if (full) foreach (var kv in new[] { new[] { "NumberOfTMUs", "2" }, new[] { "MemorySizeOfTMU", "65536" } })
                t = System.Text.RegularExpressions.Regex.Replace(t, "(?m)^(\\s*" + kv[0] + "\\s*=[ \\t]*)([^\\r\\n;]*)", x => { int v; return int.TryParse(x.Groups[2].Value.Trim(), out v) && v >= int.Parse(kv[1]) ? x.Value : x.Groups[1].Value + kv[1]; });
            if (t != o) said = "the Glide texture memory was set to 2 x 64 MB, which the package needs";
            var g = GlideRes.Match(t);
            if (!g.Success && k4) throw new InvalidDataException("no Resolution line under [Glide]");
            if (g.Success && Is4K(g.Groups[2].Value) != k4) {
                var rate = System.Text.RegularExpressions.Regex.Match(g.Groups[2].Value, @"refrate:\s*\d+");   // the player's refresh rate stays
                t = t.Substring(0, g.Groups[2].Index) + size + (rate.Success ? ", " + rate.Value : "") + t.Substring(g.Groups[2].Index + g.Groups[2].Length);
                said += (said.Length > 0 ? ", and " : "") + (k4 ? "Glide now draws at 3840 x 2160" : "Glide draws at your screen's full resolution again");
            }
            if (k4) { string b4 = t; t = SetScaling(t); if (t != b4 && said.Length == 0) said = "the scaling mode was set for 4K"; }
            string b5 = t; t = SetGamma(t);
            if (t != b5) said += (said.Length > 0 ? ", and " : "") + "the game's own brightness is now used in full screen (it was too dark)";
            string b6 = t; t = SetRate(t, hz);
            if (t != b6) said += (said.Length > 0 ? ", and " : "") + "Glide now runs at " + hz + " Hz instead of 60";
            if (t == o) return "";
            if (!File.Exists(c + ".original")) File.Copy(c, c + ".original");
            File.WriteAllText(c, t, ConfEnc);
            return "dgVoodoo.conf: " + said + " (your first file is saved as \"dgVoodoo.conf.original\").";
        } catch (Exception ex) { return "dgVoodoo.conf couldn't be changed (" + ex.Message + "). Under [Glide], set " + (full ? "NumberOfTMUs to 2, MemorySizeOfTMU to 65536 and " : "") + "Resolution to " + size + ", and under [General], InheritColorProfileInFullScreenMode to true."; }
    }

    // The game builds the folder of its menu films from a Windows setting, "Source Dir" + "Rogue\Data\" (exe 0x4EC741). Without it, it opens the
    // small BUNDLE.001 next to the exe instead and waits behind a message nobody can see: a black screen with music after the logo. Steam only
    // writes the setting when the game is started from Steam, and removing the game deletes it.
    const string GameKey = @"SOFTWARE\LucasArts Entertainment Company LLC\Rogue Squadron\v1.0", Films = @"Rogue\Data\BUNDLE.001";
    const int MaxSource = 68;   // the game's buffer is 80 bytes, with "Rogue\Data\" and the end of the text in it
    public static Func<string> ReadSource = () => {
        using (var b = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32))
        using (var k = b.OpenSubKey(GameKey)) return k == null ? null : k.GetValue("Source Dir") as string;
    };
    static string SaveArgs(string v) { return "add \"HKLM\\" + GameKey + "\" /v \"Source Dir\" /t REG_SZ /d \"" + v + "\\\" /f /reg:32"; }   // v ends in \, doubled before the quote
    public static Action<string> SaveSource = v => {   // needs administrator rights, so Windows asks the player
        var s = new System.Diagnostics.ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "reg.exe"), SaveArgs(v)) {
            Verb = "runas", UseShellExecute = true, WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden };
        using (var p = System.Diagnostics.Process.Start(s)) p.WaitForExit();
    };
    static bool HasFilms(string source) {   // as the game does it: the texts are simply joined
        if (string.IsNullOrEmpty(source)) return false;
        try { var f = new FileInfo(source + Films); return f.Exists && f.Length > 1000000; } catch (Exception) { return false; }
    }
    // The setting that fits this game folder ("...\" above a folder called ROGUE that holds the films), or null
    static string SourceFor(string dir) {
        try {
            var d = new DirectoryInfo(Path.GetFullPath(dir).TrimEnd('\\'));
            if (d.Parent == null || !d.Name.Equals("Rogue", StringComparison.OrdinalIgnoreCase)) return null;
            string s = d.Parent.FullName.TrimEnd('\\') + "\\";
            return HasFilms(s) ? s : null;
        } catch (Exception) { return null; }
    }
    string CheckFilms(string dir) {
        try {
            string now = ReadSource();
            if (HasFilms(now) && now.Length <= MaxSource) return "";
            const string black = "the game would stop on a black screen with music after the logo";
            string want = SourceFor(dir);
            if (want != null && want.Length > MaxSource)
                return "WARNING: the path of the game folder is too long for the game to find its menu films, so " + black + ". Move the game to a folder with a shorter path (\"" + want + "\" has " + want.Length + " characters, the game can use " + MaxSource + ").";
            if (want == null) return string.IsNullOrEmpty(now)
                ? "WARNING: the Windows setting that tells the game where its menu films are is missing, so " + black + ". Reinstall the game (Steam: also press Play once), then run this installer again."
                : "NOTE: the game's menu films weren't found in \"" + now + "\". If you play with the CD, insert it before you start the game; without the films, " + black + ".";
            string later = "WARNING: the setting for the menu films wasn't repaired, so " + black + ". Run this installer again to repair it" +
#if STEAM
                ", or start the game once from Steam.";
#else
                ", or reinstall the game.";
#endif
            if (Msg("The Windows setting that tells the game where its menu films are is " + (string.IsNullOrEmpty(now) ? "missing" : "wrong") + ". Without it, " + black +
                    ".\r\n\r\nRepair it now? Windows will ask for permission to let \"Registry Console Tool\" make the change.", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return later;
            try { SaveSource(want); } catch (System.ComponentModel.Win32Exception) { }   // the player said no to Windows
            return HasFilms(ReadSource()) ? "The Windows setting for the game's menu films was repaired." : later;
        } catch (Exception ex) { return "The Windows setting for the game's menu films couldn't be checked (" + ex.Message + ")."; }
    }

    void WriteExe(byte[] img, string done, bool menu, bool light) { WriteExe(img, done, menu, light, false, false); }
    void WriteExe(byte[] img, string done, bool menu, bool light, bool full, bool hd) {
        string dir = folder.Text.Trim().Trim('"');
        string exe = Path.Combine(dir, ExeName), bak = Path.Combine(dir, BackupName), data = Path.Combine(dir, DataRel);
        string ready = null, why = null; byte[] before = null;
        try {
            before = File.ReadAllBytes(exe);
            using (new FileStream(exe, FileMode.Open, FileAccess.ReadWrite, FileShare.Read)) { }   // fails now, not after minutes, if the game is running or the folder is protected
            Work(rep => ready = PrepareData(dir, full, hd, rep, out why));
        } catch (UnauthorizedAccessException ex) {
            Msg("Windows denied access to the game folder. Right-click the installer and choose \"Run as administrator\".\r\n\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        } catch (Exception ex) { why = ex.Message; ready = null; }
        if (ready == null) {
            Msg("Nothing was changed.\r\n\r\n" + why + "\r\n\r\nIf Rogue Squadron is running, close it and try again.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        try {
            // a file already using the backup name that isn't the base exe (e.g. Steam's wrapped exe
            // renamed by hand) is moved aside, never trusted or overwritten
            if (File.Exists(bak) && Md5(File.ReadAllBytes(bak)) != Md5(baseExe)) {
                string old = Path.Combine(dir, "Rogue Squadron.original-old.EXE");
                for (int i = 2; File.Exists(old); i++) old = Path.Combine(dir, "Rogue Squadron.original-old" + i + ".EXE");
                File.Move(bak, old);
                done += "\r\n\r\nThe file that was already called \"" + BackupName + "\" wasn't the original exe, so it was renamed to \"" +
                        Path.GetFileName(old) + "\".";
            }
            if (!File.Exists(bak)) File.WriteAllBytes(bak, baseExe);
            File.WriteAllBytes(exe + ".tmp", img);
            File.Copy(exe + ".tmp", exe, true);
            File.Delete(exe + ".tmp");
            if (ready.Length > 0) {   // swap the game data in; if that fails the old exe goes back too, so the two always match
                try {
                    string old = data + ".old";
                    File.Delete(old); File.Move(data, old);
                    try { File.Move(ready, data); } catch { File.Move(old, data); throw; }
                    File.Delete(old);
                } catch { File.WriteAllBytes(exe, before); throw; }
            }
        } catch (IOException ex) {
            try { File.Delete(exe + ".tmp"); if (ready.Length > 0) File.Delete(ready); } catch { }
            Msg("Couldn't write the exe. Close Rogue Squadron if it's running and try again.\r\n\r\n" + ex.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        } catch (UnauthorizedAccessException ex) {
            Msg("Windows denied access to the game folder. Right-click the installer and choose \"Run as administrator\".\r\n\r\n" + ex.Message,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        string m = ApplyMenu(dir, menu);
        if (m.Length > 0) done += "\r\n\r\n" + m;
        m = !full ? ApplyCorData(dir, light) : "";
        if (m.Length > 0) done += "\r\n\r\n" + m;
        m = On("glide") && !ReferenceEquals(img, baseExe) ? FixVoodoo(dir, full, On("glide4k")) : "";
        if (m.Length > 0) done += "\r\n\r\n" + m;
        if (full) done += "\r\n\r\nYour original game data is saved as \"" + DataBackup + "\" (in DATA\\OUT). Keep it: it's what lets you undo or change the package.";
        m = CheckFilms(dir);
        if (m.Length > 0) done += "\r\n\r\n" + m;
        Msg(done, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        if (!cli) LoadFolder();
    }

    // Switch Corellia sky.cmd: "/corellia" flips the sky option (sunset <-> stock) and keeps every other
    // installed option; "/corellia on" / "/corellia off" set it.
    void CliCorellia(string mode) {
        cli = true;
        if (baseExe == null) {
            Msg(status.Text.Length > 0 ? status.Text : "Rogue Squadron wasn't found. Put this installer and the .cmd in the game folder.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (On("full")) { Msg("The complete package is installed, and Corellia's new sky is part of it. Untick the package in the installer first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        string dir = folder.Text.Trim().Trim('"');
        bool clean = Md5(File.ReadAllBytes(Path.Combine(dir, ExeName))) == Md5(baseExe);
        bool want = mode == "on" ? true : mode == "off" ? false : !On("corsky");
        if (clean) foreach (var o in options) Set(o.Key, false);   // an unmodded exe gets only this option
        Set("corsky", want);
        UpdateEnabled();
        var applied = new List<string>();
        byte[] img;
        try { img = Build(applied); }
        catch (Exception ex) { Msg(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        string msg = want ? "Defection at Corellia now uses the SUNSET sky and lighting." : "Defection at Corellia is back to the STOCK night sky and lighting.";
        msg += "\r\n\r\nYour other installed options were kept. Run \"Switch Corellia sky.cmd\" again to switch back.";
        WriteExe(img, msg, On("convergence"), want);
    }

    void DoInstall() {
        if (baseExe == null) return;
        var applied = new List<string>();
        byte[] img;
        try { img = Build(applied); }
        catch (Exception ex) { Msg(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        string msg = applied.Count == 0 ? "No options were selected, so the exe is now the original."
                                        : "Installed:\r\n  - " + string.Join("\r\n  - ", applied);
        if (On("glide4k")) msg += "\r\n  - 4K supersampling";
        if (On("glide")) msg += "\r\n\r\nGlide needs a Glide wrapper in the game folder or in Windows (dgVoodoo 2 or nGlide, see README)." +
                                (On("widescreen") ? " In the game, open Options > Video and select 856 x 480." : "");
        else if (On("widescreen")) msg += "\r\n\r\nIn the game, open Options > Video and select the widescreen resolution.";
        msg += "\r\n\r\nYour untouched exe is saved as \"" + BackupName + "\".";
        WriteExe(img, msg, On("convergence"), On("corsky"), On("full"), On("hd"));
    }

    void DoRestore() {
        if (baseExe == null) return;
        if (Msg("Put the original, unmodified game back?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        WriteExe(baseExe, "The original game has been restored. Every mod is removed.", false, false);
    }

    [STAThread]
    static void Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (args.Length > 0 && args[0].Equals("/corellia", StringComparison.OrdinalIgnoreCase)) {
            using (var f = new InstallerForm()) f.CliCorellia(args.Length > 1 ? args[1].ToLowerInvariant() : "toggle");
            return;
        }
        Application.Run(new InstallerForm());
    }
}
