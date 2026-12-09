# Magic Forest

A 2D fantasy mobile platform adventure built in **Unity 6.6**.
Explore magical forests, jump between platforms, collect coins, avoid enemies,
and face a boss in the third level.

## Project overview

- **Genre:** 2D platform adventure
- **Target:** iOS / Android landscape UI (Unity Device Simulator tested)
- **Scenes:** `Main menu`, `Forest_Level1`, `Forest_Level2`, `Forest_Level3`
- **Controls:** on-screen joystick, JUMP, FIRE (where available), PAUSE
- **Pause menu:** CONTINUE, RESTART, MAIN MENU
- **HUD:** player hearts; boss health where relevant; mobile controls

## Opening the project

1. Clone or download this repository.
2. Open its folder in Unity Hub using a compatible Unity 6.6 editor.
3. Open `Assets/Scenes/Main menu.unity` (or another scene in `Assets/Scenes`).
4. Use the Unity Device Simulator to inspect landscape layouts for a 16:9
   phone, a notched phone and a 4:3 tablet.

## Git workflow

The `mobile-ui` feature branch was merged into `main` using
[Pull Request #1](https://github.com/snezhiinka/ForestAdventure_RK2/pull/1).
Additional repository review was committed from a separate GitHub account.

## Documentation

- `Magic_Forest_GDD.pdf` — concise game design document
- `AI_LOG.txt` — AI assistance disclosure
- `REVIEW_NOTES.md` — repository review from a second account

## Important notes

The game is edited and tested in Unity; screenshots of the Device Simulator
are part of the course submission. Do not commit `Library/`, `Logs/`, build
folders or local Unity cache files. Asset attribution and final on-device
build verification should be completed before any public release.

---

# Assignment 13 — Juice Pass

**Student:** Amanova Gulnura  
**Game:** Magic Forest  
**Engine:** Unity 6  
**Platform:** iOS

## Particle Effects

Five particle effects were added:

- Coin pickup — golden particles.
- Landing — dust particles.
- Hit — red impact particles.
- Death — purple particles.
- Victory — colorful confetti.

## Game Feel

- Screen Shake when the player takes damage.
- Hit Stop for 0.05 seconds.
- Hit Flash using Shader Graph.

## Post-processing

- Bloom
- Color Adjustments
- Vignette

## Performance Testing

- Device: iPhone 13 Pro
- Observed performance: approximately 30 FPS
- Development Build enabled
- Unity Profiler used to check CPU, rendering and memory.

## New Scripts

- FPSCounterA13.cs
- HitFlashA13.cs
- HitStopA13.cs

## AI Usage

AI was used to support development and debugging. Problems, changes and decisions are described in DECISIONS.md.

## Result

The game includes three playable levels, sound effects, visual effects and a progress saving system.

---

# Assignment 12 — Sound Pass

**Student:** Amanova Gulnura
**Game:** Magic Forest
**Engine:** Unity 6

## Audio System

I added sound effects and music to my game.

The game uses an AudioMixer with four groups:
- Master
- Music
- MusicDuck
- SFX

## Sound Effects

The game includes:
- Jump
- Hit
- Coin pickup
- Enemy warning
- Player death
- UI click
- Victory
- Defeat
- Enemy shooting
- Enemy charge (audio asset)

SoundManagerA12 controls sound effects.
Repeated sounds use small pitch variations.

## Music

The game has separate music for the menu
and the levels.

MusicManagerA12 manages music between scenes.
MusicDuck controls the music during pauses.

## Volume Settings

The settings menu has two sliders:
- Music Volume
- SFX Volume

AudioSettingsA12 uses AudioMixer parameters
and saves the volume values with PlayerPrefs.

The volume settings were tested after restarting.

## Pause System

PauseAudioA12 uses two AudioMixer snapshots:
- Normal
- Paused

The Paused snapshot uses lower volume
and a low-pass filter.

## Audio Sources

Sound effects created with JFXR:
https://jfxr.frozenfractal.com/

Other sound effects were generated
for this project using procedural synthesis.

Music: menu_theme and the existing
level background music.

The exact original source and license
of the existing level music must be verified
before final submission.

## AI Usage

ChatGPT helped with the audio scripts,
AudioMixer setup, and debugging.

I tested the changes in Unity and
selected the sound effects.

See DECISIONS.md for details.
