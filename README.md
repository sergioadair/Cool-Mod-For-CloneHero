# Cool Mod For Clone Hero

A set of quality-of-life features I always wanted Clone Hero to have. It
**turns any audio or video into a playable song**, **fills in the difficulties
a song is missing** so you can play that Expert-only chart on Medium, gives
every song a real **difficulty score** and a profile of *why* it is hard,
throws **note streak** and **SP Ready** callouts while you play, puts a **song clock** on
screen, lets you **replace any texture in the game** with your own, and adds
**custom menu backgrounds**, a background **slideshow**, a **Favorites** filter
and a **custom sound** when you finish a song.

The 1.1 build also lets you **use the mouse** in the menus, **imports your
profiles, settings and scores** from another copy of the game, **updates
itself** from this repo with one menu option, and is built to stay out of the
way while you are playing.

Two builds are available, one per game version:

| Game version | Folder | How it works |
|---|---|---|
| **1.1.0.6169-final**, **1.1.0.6161-final** and **1.1.0.6142-final** | [`v1.1-final/`](v1.1-final/) | MelonLoader mod (`.dll` you drop in) |
| **1.0.0.4080-final** | [`v1.0.0.4080-final/`](v1.0.0.4080-final/) | patched `Assembly-CSharp.dll` |

> Check your version in the upper corner of the main menu. Pick the folder that
> matches — they are **not** interchangeable.

---

## 📑 Contents

- [Features](#-features)
  - [Make a song out of any audio or video](#-make-a-song-out-of-any-audio-or-video)
  - [Generate missing difficulties](#-generate-missing-difficulties)
  - [Difficulty — a real 0–100 score for every song](#-difficulty--a-real-0100-score-for-every-song)
  - [Difficulty profile — *how* a song is hard, not just how much](#-difficulty-profile--how-a-song-is-hard-not-just-how-much)
  - [Note streak callout](#-note-streak-callout)
  - [SP Ready callout](#-sp-ready-callout)
  - [Images on screen while you play](#-images-on-screen-while-you-play)
  - [Song clock](#-song-clock)
  - [Replace any texture in the game](#-replace-any-texture-in-the-game)
  - [Custom menu backgrounds](#-custom-menu-backgrounds)
  - [Menu background slideshow](#-menu-background-slideshow)
  - [Favorites filter](#-favorites-filter)
  - [Even out song volumes](#-even-out-song-volumes)
  - [A random song to start](#-a-random-song-to-start)
  - [No failing in Versus](#-no-failing-in-versus)
  - [Import from another copy of the game](#-import-from-another-copy-of-the-game)
  - [Use the mouse in the menus](#-use-the-mouse-in-the-menus)
  - [Custom sound when you finish a song](#-custom-sound-when-you-finish-a-song)
  - [A volume for each sound effect](#-a-volume-for-each-sound-effect)
  - [One-click updates](#-one-click-updates)
  - [Works with GHLarp](#-works-with-ghlarp)
  - [Stays out of the way while you play](#-stays-out-of-the-way-while-you-play)
- [Installation](#-installation)
  - [For game version 1.1.0.6169-final, 1.1.0.6161-final or 1.1.0.6142-final](#for-game-version-1106169-final-1106161-final-or-1106142-final)
  - [For game version 1.0.0.4080-final](#for-game-version-1004080-final)
- [Settings](#-settings)
- [Building from source](#-building-from-source)
- [Special thanks for their feedback](#-special-thanks-for-their-feedback)

---

## ✨ Features

### 🎤 Make a song out of any audio or video

Got a song with no chart? A meme, a TikTok, a clip from a show? Drop it in and
play it.

**How to use it**

1. Make a folder inside your **Songs** folder, named `Artist - Song`.
2. Put the audio in it — `.ogg`, `.mp3`, `.opus`, `.wav` or `.flac`. The file
   can be called anything.
3. Go to `Settings > General >` **`Generate Charts From Audio/Video`**.
4. That's it — the mod rescans your songs by itself and it is there, ready to play.

That is it. You get **all four difficulties**, a difficulty score, and the song
shows up like any other.

**It works with video too.** Leave an `.mp4` (or `.webm`, `.mov`, `.avi`) in
the folder instead and the mod pulls the audio out of it — and the video plays
as the background while you play. If you drop both an audio
file and a video, it uses the audio and keeps the video as the background.

**No folder? No problem.** Drop the file straight into your **Songs** folder, or
next to other songs (say, in your `Caifanes` folder), named `Artist - Song.mp3`.
The mod makes its folder for you.

**Where the artist and title come from:** the folder's name if it reads
`Artist - Song`, otherwise the file's name. If neither does, the song is
credited to *Cool Mod*.

A three-minute song takes about six seconds.

> It reads what it can actually hear, so the chart follows the song: the
> drums, the singing, the guitar, whatever stands out. On a meme it follows
> the talking. Notes stay on the beat, and when a part of the song comes back,
> it is charted the same way again, so you can learn it. It will not match a
> chart someone spent a week on by hand — but it is something.
>
> Folders that already have a chart are never touched.

### 🎸 Generate missing difficulties

Half the charts out there are Expert only. If you are not an Expert player,
that is half your library you cannot touch.

Press `Select` on any song and pick **`Generate Song Difficulties`**. The mod
writes the Hard, Medium and Easy that were never charted, for every instrument
the song has.

Or do the whole library in one go: `Settings > General >`
**`Generate All Missing Difficulties`**. It skips every song that already has
them all, so it is mostly just a scan — a few thousand songs take under a
minute.

They are not random. The rules come from measuring **3,175 official charts** —
Guitar Hero 1 through Warriors of Rock, World Tour, Live, Rock Band — to see what real charters actually do when they write an easier
version of a song:

- they **keep the notes on the strong beats** and drop the ones in between
- they **thin it out** to about three quarters of the notes, then two thirds again
- they **shrink chords** — three notes on Expert, two on Hard and Medium, single
  notes on Easy
- they **use fewer frets** — all five on Hard, four on Medium, three on Easy

Which is exactly what the mod does. Checked against the real thing, the
generated Hard puts a note in the same place as the human charter **85% of the
time**.

**Your original is safe.** It gets backed up next to the song before anything is
written, and you can always put it back — **`Restore Song Chart`** for the one
you are on, **`Restore All Song Charts`** in `Settings > General` for everything
at once. Works with plain song folders and with `.sng` files. Your songs are
rescanned automatically afterwards, so the new difficulties show up right away.

> Only downwards, and only for instruments the song already has. Easy cannot be
> turned into Expert — those notes do not exist anywhere — and a song with no
> bass does not get one invented.

---

### 🎯 Difficulty — a real 0–100 score for every song

Clone Hero's built-in *Intensity* is typed in by hand by whoever made the chart,
so it means something different from one song to the next. **Difficulty** is
measured from the chart itself — how fast you actually have to play during its
densest stretch — so it means the same thing across your whole library.

It shows up under the instrument icons in the song panel:

```
Difficulty: 73
```

**Generate it**: `Settings > General > Calculate Difficulty`. It scans your songs
first, so newly added ones are included. It spreads the work
across your CPU cores, leaves one free so the game stays smooth, and skips songs
it has already done — running it again after adding a few songs takes seconds.

**Sort by it**: `(Hold) Sort List > Sort Options > Difficulty`, grouped in tens.
**Per player**: when you pick your instrument and difficulty, the number for
that exact chart shows next to the instrument icon.
**Hide it**: `Settings > Video > Show Difficulty`.
**Tune the scale**: `Settings > General > Difficulty Reference NPS`. Your songs
are recalculated with the new value.

---

### 📊 Difficulty profile — *how* a song is hard, not just how much

Two charts can both score 73 and feel nothing alike. Hold the blue button on any
song — the same **Show Scoring Info** you already use — and you get this too:

```
Difficulty 36                      336 notes
Expert Keys                 1.3 avg NPS   5.4 max

Chords      ▓░░░░░░░░░
Technical   ▓▓▓▓▓▓▓░░░
Endurance   ▓▓▓▓▓░░░░░
Guitar 39   Bass 33   Keys 34   Drums 37
Hardest stretch at 4:44
```

- **Chords** — how much of it is more than one note at a time
- **Technical** — how much your hand has to move around the frets
- **Endurance** — whether it is relentless all the way through, or just spiky

The three bars are independent of the score on purpose: a song can be easy
overall and still be the most technical thing in your library.

**It describes the chart you are about to play.** Switch instrument or
difficulty and the numbers follow — the line under the score says which chart
they belong to. Pick something the song does not have and it says so, the way
the game says *No Part*.

The row above it scores every instrument the song does have, so you can see at a
glance that the drums are the hard part and the bass is a warm-up.

And **Hardest stretch** points at the worst part of that chart, so you can jump
straight there in practice mode instead of hunting for it.

---

### 🔥 Note streak callout

A
**`50 Note Streak!`** flying across the screen when you hit 50 notes without
missing, then 100, then every 100 after that.

It animates in, holds, and fades out — gold with a black outline so it stays
readable over bright backgrounds. Miss a note and the count starts over.

Toggle it at `Settings > Gameplay > Show Cool Note Streak`, and restyle it in
`settings.ini` if you want:

```ini
note_streak_size = 72        ; 20 to 200
note_streak_color = FFD14A   ; RRGGBB
note_streak_font =           ; empty = the game's own
```

The font has to be one the game ships — Windows fonts are not reachable from a
mod here. Partial names work, so any of these will do:

`Lato-Heavy` (the default) · `Lato-Bold` · `Lato-Regular` · `Lato-Light` ·
`LiberationSans`

> It reads the streak counter the game already draws under your score, so
> nothing about scoring is reimplemented or altered. With the option off, the
> code does not run at all — see below.

### ⚡ SP Ready callout

**`SP Ready!`** pops up the moment your Star Power bar lights up and is ready
to use — so you know without looking away from the notes.

Blue with a black outline by default. Toggle it at
`Settings > Gameplay > Show Cool Star Power`, and restyle it in `settings.ini`
the same way as the streak:

```ini
star_power_size = 72         ; 20 to 200
star_power_color = 33B5FF    ; RRGGBB
star_power_font =            ; empty = the game's own
```

**Use your own images.** Drop a `cool_note_streak.png` and/or a
`cool_star_power.png` (`.jpg` works too) straight into your **Textures**
folder, and the callouts show your image instead of the text, with the same
animation. Images are stretched to fill the screen, whatever its resolution,
so a small image works fine on a 4K screen. The note streak keeps its number
where it always is, at the size set above. Remove the file to go back to the
text.

**Or your own animations.** Make a folder named `cool_note_streak` or
`cool_star_power` inside **Textures** and fill it with frames (`1.png`,
`2.png`, `3.png`…). They play in order, once, at the speed you set:

```ini
note_streak_fps = 10         ; frames per second
star_power_fps = 10
```

A folder wins over a single image, and an empty folder is ignored. Animations
play in place, filling the screen. The note streak still shows its number.

**Or a video.** Put a `.webm` file inside the callout's folder —
`Textures\cool_note_streak\` or `Textures\cool_star_power\` — with any name
you like. It plays once, full screen, every time the callout pops, and it wins
over frames and images. A WebM with transparency (VP8 with alpha) keeps the
game visible behind it. Videos load instantly, so they are the best choice
for long or detailed animations.

```
Custom\Textures\cool_note_streak\my_streak.webm
Custom\Textures\cool_star_power\sp_ready.webm
```

> Keep frames small. Every frame is held in memory at full size, so dozens of
> 4K frames make loading slow — 800×450 frames look the same once stretched.

Changed your images with the game open? Go back to the main menu and they
reload.

### 🖼️ Images on screen while you play

Put images or videos in a `during_song` folder inside **Textures** and they
stay on screen for the whole song, then go away when it ends. They are
stretched to fill the screen. `.webm` videos loop, muted.

```
Custom\Textures\during_song\1.webm
Custom\Textures\during_song\2.png
```

If there are several, they stack in order: `2.png` goes on top of `1.webm`,
and so on. Changes reload when you go back to the main menu.

### ⏱️ Song clock

**`1:25 / 2:30`** in the top right corner while you play, so you know where you
are in the song.

It is what makes **Hardest stretch** useful: knowing the worst part is at 3:42
does not help much if you cannot tell when 3:42 is.

Toggle it at `Settings > Video > Show Time Display`, and restyle it in
`settings.ini` the same way as the streak:

```ini
time_display_size = 28       ; 10 to 120
time_display_color = FFFFFF  ; RRGGBB
time_display_font =          ; empty = the game's own
```

> The time comes from the audio engine's own playback position, so it stays
> honest with song speed and practice mode. The text is only rebuilt when the
> second changes — every other frame is a couple of integer comparisons.

---

### 🎨 Replace any texture in the game

Frets, notes, the logo, menu icons — swap any of the game's artwork for your
own. Drop a `.png` into your **Textures** folder, named after the texture it
replaces, and it is there the moment the game draws it. The mod creates
the folder for you inside `Custom\` the first time it runs.

```
Custom\Textures\fiveFretAtlas.png
```

The usual way to do this is to open `resources.assets` with UABEA, replace the
texture and save. **This does not touch a single game file.** No backups to
keep, nothing to redo after a game update, and undoing a change is deleting the
`.png`.

Name it after the full texture name or any piece of it, so `fiveFretAtlas.png`
is enough. Files exported by asset tools work exactly as they come out
(`Logo_transparent-resources.assets-976.png`), so you can drop a whole folder in
at once. Subfolders are fine — use them to stay organised. If a name matches
more than one texture, nothing is touched and the log tells you which ones it
found, so you can be more specific.

> One thing worth knowing: a `.png` goes in uncompressed, so a big one costs
> memory. The 4K fret atlas adds about 64 MB. Icons and logos are free.

### 🖼️ Custom menu backgrounds

Drop any image (`.png`, `.jpg`) **or video** (`.mp4`, `.webm`, `.avi`, `.ogv`)
into your **Menu Backgrounds** folder and they show up as extra options in
`Settings > Video > Menu Backgrounds`, listed by file name. Videos play muted and
on a loop. Your choice is remembered between sessions.

A starter pack is included in [`assets/Menu Backgrounds/`](assets/Menu%20Backgrounds/).

### 🔀 Menu background slideshow

`Settings > Video > Menu BG Slideshow` — rotates through your custom
backgrounds automatically, every 5 minutes by default — change it at
`Settings > Video > Slideshow Interval`.
Pick a background by hand while it is on and it switches right away; the
slideshow carries on from there.

### ⭐ Favorites filter

The game already lets you favorite songs and sort by it, but there is no way to
**filter** by it. This adds `Favorites` to `(Hold) Sort List > Filter Options`.

It reuses the game's own favorites, so nothing is stored separately and your
existing favorites just work.

### 🔉 Even out song volumes

`Settings > General > Normalize Songs Volume` measures every song and evens out
the ones that are too quiet or too loud, both in the preview and when you play.
Your audio files are never touched. It works in the background: keep playing
while it measures, and the next time it only checks new songs.

`Settings > General > Restore Songs Volume` puts every song back as it was.

### 🎲 A random song to start

When you open the game or scan your songs, the song list starts on a random
song instead of always the first one.

It's off by default: turn on `Random Starting Song` in `Settings > General`.

### 🤝 No failing in Versus

Versus hides the health bar, so you could fail without any warning. Like in
earlier versions of the game, you can no longer fail in Versus. Your No Fail
setting is left untouched.

### 📦 Import from another copy of the game

Moving to a new copy of Clone Hero? `Settings > General > Import From Another
Copy` brings your stuff over. Press **Browse...**, choose the other copy's
folder and tick what you want: profiles, settings, scores and stats, favorites
and setlists, your Custom folder and Cool Mod's song volumes. Works from
versions 1.1.0.6142, 1.1.0.6161 and 1.1.0.6169.

What gets replaced is backed up first, and your Custom folder only gets what
it's missing — nothing in it is overwritten. The game restarts by itself when
it's done. Changed your mind? **Restore a Backup...** puts everything back the
way it was before that import.

You can use the mouse in this panel too.

### 🖱️ Use the mouse in the menus

The game's menus only listen to a controller or the keyboard. The 1.1 build
adds the mouse:

- **Main menu, the Settings sections and the Quit question:** point at an
  option to highlight it, click to pick it.
- **Lists that scroll** (each Settings screen, your profile options, the
  song list and the Modifiers page): scroll with the **wheel** or drag the
  **scroll bar**, and click an option to pick it. Moving the mouse alone does
  not move the list. In Settings, click a switch to flip it or drag a slider
  to set it.
- **After picking a song:** each player's panel (Ready, Instrument,
  Difficulty, Modifiers) works with the mouse, whoever's panel it is.
- **Pause menu:** Resume, Restart, Options, Song Settings and the rest, while
  the song is paused. While you play, the mouse does nothing.
- **Right click** goes back, like the red button.
- **Player 1's "Press Start" box:** click it to join with the keyboard and
  pick your profile. Click it again to open your profile options; click the
  name or anywhere outside to close them.
- **Credits:** click to leave.

It needs `Show Mouse Cursor` on (`Settings > Video`).

### 🔊 Custom sound when you finish a song

Plays the classic **"You Rock"** sound from GH3 when the results screen appears
— unless you failed the song, in which case the game's own failure sound gets
the last word. Replace the file to use your own: `.opus`, `.ogg`, `.mp3` and
`.wav` all work.

Toggle it and set its volume in `Settings > Audio`.

### 🔈 A volume for each sound effect

Too loud a miss sound, or a menu click you'd rather not hear? Each of the
game's sound effects has its own volume bar in `Settings > Audio`: song start,
Star Power (gained, ready, activate, end), miss note, lose multiplier, ghost
decrease, highway rewind, song fail, and the menu scroll, confirm and back
sounds.

100% is the game's normal volume, and the Master and Sound Effects volumes
still apply on top.

### 🔄 One-click updates

`Settings > General > Update Cool Mod` downloads the latest build straight from
this repo and installs it. The row tells you how it went — `up to date`,
`done, restart`, or `failed` — and the details go to `MelonLoader\Latest.log`.

There is no version number to keep track of: the mod compares what it downloads
with what you have installed, byte for byte. Restart the game to load the new
build.

You do not have to remember to check, either. On startup the mod looks for a
newer build, and if there is one the game's version label in the top right
corner turns into **Update CoolMod now!** until you take it. Set
`check_for_updates = 0` in `settings.ini` if you would rather it stayed quiet.

### 🎸 Works with GHLarp

[GHLarp](https://github.com/arceuss/GHLarp/releases) gives the game the look of
the Guitar Hero games (game version 1.1.0.6161 only). To use both, download
GHLarp and copy its files into your Clone Hero folder — Cool Mod has the
install ready for it.

- **Already have GHLarp?** Just extract the Cool Mod zip as usual. It leaves
  GHLarp's files alone.
- **Got Cool Mod before this was added?** Update first: press `Update Cool Mod`,
  restart the game once, and only then copy GHLarp. You are ready when your
  Clone Hero folder has a `winmm.dll` and no `version.dll`.
- **Copied GHLarp first and now Cool Mod does not load?** Extract the Cool Mod
  zip again over your Clone Hero folder.

### ⚡ Stays out of the way while you play

Every one of the mod's per-frame checks is switched off the moment the gameplay
scene loads, and switched back on when you return to the menus. No frame drops,
no stutter.

The callouts are the only parts that run during a song, and they are
budgeted for it: with an option off it costs a single boolean check per frame,
and with it on, next to nothing.

---

## 📥 Installation

### For game version 1.1.0.6169-final, 1.1.0.6161-final or 1.1.0.6142-final

It does not touch any game file.

1. Download [`CoolMod-v1.1-AllInOne.zip`](v1.1-final/CoolMod-v1.1-AllInOne.zip).
2. Extract it into your Clone Hero folder (the one with `Clone Hero.exe`).
3. Start the game. **The first launch takes a couple of minutes** — that only
   happens once.

It comes with a set of menu backgrounds, already in the slideshow.

The package includes [MelonLoader](https://github.com/LavaGang/MelonLoader) 0.7.3,
which is what loads the mod (its license is in `MelonLoader\Documentation`).

> **Already have MelonLoader?** Just copy
> [`v1.1-final/CloneHeroMod.dll`](v1.1-final/) into `Mods` and
> [`assets/Sounds/yourock.opus`](assets/Sounds/) into your **`Custom\Sounds\`** folder,
> and *(optionally)* the images from [`assets/Menu Backgrounds/`](assets/Menu%20Backgrounds/)
> into **`Custom\Menu Backgrounds\`**.

> **Where is that folder?** It depends on how the game is installed, and the
> mod detects it automatically — including when Documents is redirected to
> OneDrive:
>
> | Install | Folder |
> |---|---|
> | Portable | `PlayerData\Custom\` — next to `Clone Hero.exe` |
> | Normal | `Documents\Clone Hero\Custom\` |
> | Normal + OneDrive | `OneDrive\Documents\Clone Hero\Custom\` |
>
> The same applies to `settings.ini`. `MelonLoader\Latest.log` says which one
> it picked on startup — look for a `[Rutas]` line.
>
> If detection ever fails, it logs every path it tried and you can point it
> manually: create `MelonLoader\clone-hero-data-folder.txt` containing the
> full path to your `Clone Hero` data folder.

> After this first install you never have to download the `.dll` by hand
> again — `Settings > General > Update Cool Mod` does it for you.

**To uninstall**, delete `Mods\CloneHeroMod.dll`. To remove everything, delete
the `MelonLoader`, `Mods` and `Plugins` folders and `winmm.dll` (`version.dll`
on older installs).

### For game version 1.0.0.4080-final

This build replaces a game file, so **make a backup first**.

1. Back up
   `…\Clone Hero\Clone Hero_Data\Managed\Assembly-CSharp.dll`.
2. Replace it with [`v1.0.0.4080-final/Assembly-CSharp.dll`](v1.0.0.4080-final/).
3. Copy [`assets/Sounds/yourock.opus`](assets/Sounds/) into
   `Documents\Clone Hero\Custom\Sounds\` (create the folder if needed).
4. *(Optional)* Copy the images into
   `Documents\Clone Hero\Custom\Menu Backgrounds\`.

---

## ⚙️ Settings

The 1.1 build keeps its settings in a `[mods]` section of your
`settings.ini` (in the folder shown above), next to the game's own. The ones
you would change most also have a menu option.

| Key | Default | What it does |
|---|---|---|
| `difficulty_reference_nps` | `14` | Notes per second that equals 100/100. Raise it to compress the scale, lower it to expand |
| `menu_bg_slideshow` | `1` | Background slideshow on/off |
| `menu_bg_slideshow_seconds` | `300` | Seconds between background changes |
| `menu_background_custom` | — | Which custom background is selected (written by the mod) |
| `finished_song_sfx` | `1` | End-of-song sound on/off |
| `finished_song_sfx_volume` | `1` | Multiplies that sound's volume |
| `sfx_volume_…` | `1` | Volume of each game sound effect, `0` to `1` (e.g. `sfx_volume_miss_note`, `sfx_volume_menu_scroll`) |
| `show_difficulty` | `1` | Show the `Difficulty: X` label on the song panel |
| `show_cool_note_streak` | `1` | Show the note streak callout during a song |
| `note_streak_size` | `72` | Size of the note streak text |
| `note_streak_color` | `FFD14A` | Its colour, `RRGGBB` |
| `note_streak_font` | — | One of the game's fonts; empty uses the default |
| `show_cool_star_power` | `1` | Show the SP Ready callout during a song |
| `star_power_size` | `72` | Size of the SP Ready text |
| `star_power_color` | `33B5FF` | Its colour, `RRGGBB` |
| `star_power_font` | — | One of the game's fonts; empty uses the default |
| `note_streak_fps` | `10` | Speed of a custom note streak animation, 1 to 60 |
| `star_power_fps` | `10` | Speed of a custom SP Ready animation, 1 to 60 |
| `show_time_display` | `1` | Show the song clock while you play |
| `time_display_size` | `28` | Size of the song clock text |
| `time_display_color` | `FFFFFF` | Its colour, `RRGGBB` |
| `time_display_font` | — | One of the game's fonts; empty uses the default |
| `check_for_updates` | `1` | Look for a newer build on startup |
| `random_starting_song` | `0` | Start the song list on a random song after opening the game or scanning |
| `difficulty_last_ref` | — | Reference used on the last calculation (written by the mod) |

On the 1.0.0.4080 build the slideshow interval lives under `[video]` as
`menu_bg_slideshow_seconds`.

---

## 🔧 Building from source

The 1.1 mod source is in [`v1.1-final/src/`](v1.1-final/src/).
You need the .NET 6 SDK and a copy of the game with MelonLoader already run once
(the build references the interop assemblies it generates).

```bash
dotnet build src/CloneHeroMod.csproj -c Release -p:GameDir="C:\path\to\Clone Hero"
```

The resulting `.dll` is copied into the game's `Mods` folder automatically.

> **If you edit the source**: the `.cs` files **must** be saved as UTF-8 **with
> BOM**. They contain the game's obfuscated identifiers as Unicode modifier
> letters, and without a BOM the compiler reads them with the system ANSI
> codepage and silently corrupts them.

## 🗣️ Special thanks for their feedback

- daku_kuramakun
- ditto
- unkchannaman
