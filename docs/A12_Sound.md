# Assignment 12 — Sound: script map, mixer, licenses

## Script map

```mermaid
flowchart LR
    subgraph Mixer["GameAudioMixer.mixer"]
        MASTER[Master]
        MUSIC["Music<br/>exposed: MusicVolume"]
        DUCK["MusicDuck<br/>(quieter in Paused)"]
        SFX["SFX<br/>exposed: SFXVolume"]
        SNAP["Snapshots: Normal / Paused"]
        MUSIC --> MASTER
        DUCK --> MUSIC
        SFX --> MASTER
    end

    MM["MusicManagerA12<br/>menu ↔ level music, crossfade"] -- "2 AudioSources → MusicDuck" --> DUCK
    SND["SoundManagerA12<br/>pool of AudioSources"] -- "PlayJump/Hit/Coin/..." --> SFX
    PA["PauseAudioA12"] -- "TransitionTo(0.25 s)" --> SNAP

    GM["GameManager2D"] -- "PauseGame / ContinueGame" --> PA
    GM -- "PlayVictory / PlayDefeat" --> SND
    H["Health"] -- "PlayHit / PlayPlayerDeath" --> SND
    PL["Player2D"] -- "PlayJump / PlayCoin" --> SND
    SH["ShooterEnemyA10"] -- "PlayEnemyShoot" --> SND

    PRS["ProfileSettings<br/>(Settings sliders + toggle)"] -- "SetFloat MusicVolume / SFXVolume (dB)" --> Mixer
    PRS -- "SaveSettings, SaveMusicOn" --> SM["SaveManager → save.json"]
```

Volume is converted to decibels: `dB = 20 × log10(value)` (slider 0..1 → −80..0 dB).

## Volume saving (teacher: "volume in PlayerPrefs")

Before: volume was in PlayerPrefs (`Volume`, `SFXVolume`, `A12_MusicVolume`, `A12_SfxVolume`) and also in JSON.
Now: only `save.json` (`musicVolume`, `soundVolume`, `musicOn`). Old keys are moved once and deleted.
The AudioMixer, snapshots and music system were not changed.

## What to show on the AudioMixer screenshot / in the video

1. Window → Audio → Audio Mixer, select `GameAudioMixer`.
2. Groups: **Master → Music → MusicDuck** and **Master → SFX**.
3. **Exposed Parameters** (top right): `MusicVolume`, `SFXVolume`.
4. **Snapshots** panel: `Normal` and `Paused`. Click `Paused` and show that MusicDuck is quieter.
5. In Play Mode: press Pause in a level → music gets quieter (snapshot), press Resume → back.
6. Move the music and SFX sliders in Settings → the Music / SFX faders move.

## Audio files and license status

No license file or source note for these files was found in the project. **Nothing is invented here.**
Please check each file and write the real source and license.

| File | Used in the build | Status |
|---|---|---|
| `Assets/Audio/andriih-background-music-background-599243.mp3` | **Yes — level music** (teacher asked about it) | needs check |
| `Assets/SoundPassA12/Audio/Music/menu_theme.ogg` | Yes — menu music | needs check |
| `Assets/SoundPassA12/Audio/SFX/*.ogg` (ui_click, victory, defeat, jump, enemy_shoot, enemy_charge, enemy_warning, player_death) | Yes | needs check |
| `Assets/SoundPassA12/Audio/SFX/Pickup_coin 1.wav`, `Hit_hurt 28.wav` | Yes | needs check |
| `Assets/Audio/Explosion 4.wav` | Yes (Explosion prefab) | needs check |
| `Assets/Audio/vaitsez-gaming-gaming-music-607226.mp3`, `Assets/Resources/the_mountain-retro-game-593063.mp3`, `Assets/Resources/chieuk-coin-257878.mp3` | not found in build scenes/prefabs | needs check (or remove from the build later) |
| `Assets/Audio/Pickup_coin 3.wav`, `Laser_shoot 13.wav`, `Hit_hurt 18.wav`, `Boss_Magic_Cast.wav`, `Player_Hurt.wav`, `SoundPassA12/Audio/SFX/Powerup 4.wav`, `Powerup 20.wav` | not found in build scenes/prefabs | needs check |

Hint only (not a confirmed fact): names like `author-title-123456.mp3` look like downloads from a
stock music site, and names like `Pickup_coin 3.wav` look like sounds made in an sfxr-type generator.
Confirm on the original download page before writing it in the store page or the video.
