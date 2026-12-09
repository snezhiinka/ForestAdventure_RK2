# DECISIONS.md

**Project:** Forest Adventure  
**Student:** Amanova Gulnura  
**Assignment:** Week 11 — Data and Saves  
**Development period:** November 17–19, 2026

## Week 10 — Enemy AI (previous work)

### November 11, 2026 — Enemy AI implementation

Developed three enemy types for the Forest Adventure Unity project:

- **Patroller:** Patrols between boundaries, detects the player using Raycast and field-of-view checks, chases the player, and attacks at close range.
- **Shooter:** Detects the player, charges a magical projectile, shoots towards the player's position, and enters a cooldown state.
- **Charger:** Detects the player, warns before attacking, performs a fast dash, and recovers before its next attack.

Each enemy uses a finite state machine (FSM) with clearly defined states.

### November 11, 2026 — AI assistance and debugging

Used ChatGPT to understand enemy state machines, detection systems, and attack mechanics.

During development, a modification to `PatrollerA10.cs` caused compilation errors because several methods were accidentally nested inside another method. I reviewed the script structure, corrected the misplaced methods, and tested the enemy again in Unity.

I also adjusted the level layout, camera movement, enemy positions, and attack settings during development.

### November 12, 2026 — Playtesting

Conducted a playtest with two new players using an iPhone.

- **Player 1:** Four attempts. The second enemy (Shooter) was difficult to pass.
- **Player 2:** Four attempts. The joystick was uncomfortable to control, and the second enemy (Shooter) was difficult.
- **Average attempts:** Four.

Both players completed the level within the target range of 2–4 attempts. Their feedback suggested reviewing the Shooter's projectile timing and speed, as well as the joystick touch area.

| Parameter | Previous value | Proposed value |
|---|---:|---:|
| Shooter cooldown | 2.0 seconds | 2.5 seconds |
| Enemy bullet speed | 7 | 6 |

**Status:** These were proposed changes. The final Inspector values and whether they were applied must be confirmed before reporting them as completed.

---

## Week 11 — Data and Saves

### November 17–18, 2026 — Scene and data structure

**Decision:** Keep the earlier playable scenes and create separate A11 versions so that previous assignments are not overwritten.

The three A11 scenes used for the level sequence are:

| Level | Scene |
|---|---|
| 1 | `Forest_Level1_A11` |
| 2 | `Forest_Level2_A11` |
| 3 | `Forest_Data_A11` |

Created three LevelData assets: `Level_01`, `Level_02`, and `Level_03`. Their fields include level names, scene names, enemy prefabs, enemy spawn positions, player spawn positions, goal positions, time limits, and required coin counts. Enemy prefabs and spawn positions were configured for Level 3 (Patroller, Shooter, Charger).

**Reason:** Scene-specific data is easier to edit in the Inspector, while the original scenes remain available as backups.

### November 18, 2026 — LevelLoader and scene transitions

**Decision:** Use `LevelLoader.cs` to identify the current scene, find its matching `LevelData`, set up the level, and instantiate enemies from prefabs. Use `GameManager2D.cs` to manage victory, defeat, pause, restart, and scene transitions.

**Problems found and fixes:**

1. A scene transition initially tried to open `Forest_Level2` instead of `Forest_Level2_A11`. The scene references and transition logic were corrected.
2. A LevelData lookup initially failed for `Forest_Level1_A11`. The scene-name matching and LevelData configuration were checked.
3. The exit trigger was moved to an incorrect position when `goal.position` was assigned from LevelData. Its automatic repositioning was temporarily disabled so the existing portal kept working.
4. Existing enemies could be duplicated when data-based enemies were spawned. The loader was configured to disable scene enemies before creating prefabs.

**Test result:** The game was played from Level 1 to Level 2 to Level 3, and the final Win screen appeared. The console showed successful level loading messages.

### November 18–19, 2026 — JSON saving and level unlocks

**Decision:** Use a `SaveManager` with `JsonUtility` and `Application.persistentDataPath` to save progress to `save.json`.

The save data contains:

- Save version.
- Last completed level.
- Best score.
- List of unlocked levels.
- Music volume and sound volume values.

Completing a level updates the completed-level number, unlocks the next level, and writes the JSON file. A `LevelSelectMenu` controls the first three level buttons using the saved unlock list. Levels 4 and 5 remain disabled for this A11 version. Locked buttons are shown in dark grey.

**Test result:** After completing Level 1, the JSON recorded `lastCompletedLevel: 1` and unlocked levels `[1, 2]`. The second level became available in the level menu.

### November 19, 2026 — Reset confirmation

**Decision:** Keep Reset Progress separate from Quit. Quit closes the application without intentionally deleting saved progress. Reset Progress asks the player for confirmation before resetting data.

The level menu contains a Reset Progress button and a confirmation panel with **YES, RESET** and **CANCEL**.

**Test result:** The confirmation flow and reset button were reported working in Unity.

### November 19, 2026 — Item points and best score

**Decision:** Store the value of a coin in an `ItemData` ScriptableObject (`CoinData`) instead of hard-coding the point value into the scoring calculation.

The `Player2D` script reports the collected coin count, and `GameManager2D` calculates:

`Level score = collected coins × points per coin`

`SaveManager` stores the highest score obtained from a completed level.

**Test result:** After collecting three coins at 100 points each, the Unity Console showed `Level score: 300`, `Completed level: 1`, and `Game saved!`. The game then loaded Level 2.

### November 19, 2026 — Settings and damaged-save recovery

**Decision:** Keep the existing settings interface and connect its music-volume slider to `SaveManager.SaveSettings()`, while preserving the other existing ProfileSettings controls.

**Test result:** A copy of the save file showed a non-default `musicVolume` value (approximately `0.67`), demonstrating that the slider value had been written to JSON. The separate sound-volume value exists in the data model but was not verified as a separate effects-volume control.

**Damaged-save test:** The `save.json` file was intentionally changed to invalid JSON while the game was stopped. On the next run, Unity displayed `Save damaged. Using defaults: JSON parse error...` and the game continued instead of crashing. This confirmed the fallback behaviour for malformed JSON.

### Known limitations and final checks

- **Time Limit and Required Coins:** Values are present in LevelData, but using those values to control the gameplay timer and win requirements has **not yet been verified**.
- **Exit position:** Automatic goal positioning in LevelLoader was disabled as a safe temporary fix. Existing scene portals worked in the tested playthrough.
- **iPhone A11 build:** A new Week 11 build and complete on-device test have **not yet been confirmed**. The Week 10 iPhone playtest should not be presented as a Week 11 test.
- **Audio:** The music-volume value is stored in JSON, but a single continuous music source across menu and gameplay scenes was not implemented.
- **Best score:** Records the highest score for one completed level, not a total campaign score.
- **Final submission:** Verify the ZIP contains the `Assets`, `Packages`, and `ProjectSettings` folders; check the Git commit and upload instructions before submitting.

### AI assistance disclosure

ChatGPT was used to explain the Unity workflow, suggest C# code, review errors, and help connect ScriptableObjects, level loading, JSON saving, menu buttons, and scores. Code suggestions were integrated and tested in Unity. The percentage of AI-generated code has **not been calculated or verified** against any assignment limit.

## Conclusion

The Week 11 work added a data-driven three-level structure, a JSON save file, persistent level unlocks, a best-score value, a reset confirmation menu, and recovery from malformed save data. The main level sequence and several save features were tested in the Unity Editor. The remaining checks are listed above and should not be marked complete without evidence.

# Assignment 12 — Sound Pass
Author: Amanova Gulnura

## AI Decisions Log

| Date | Problem | Decision and Changes |
|---|---|---|
| 2026-11-25 | The first generated sounds did not match my game's style. | I used JFXR to generate and select better sound effects. |
| 2026-11-25 | Old and new background music played together. | I checked the AudioSources and changed audio routing to avoid duplicate music. |
| 2026-11-26 | The pause snapshot was called, but the music volume did not change. | I tested the Console logs and added an AudioSource volume fallback in PauseAudioA12. |
| 2026-11-26 | The original settings had only one volume slider. | I added separate Music and SFX sliders using AudioSettingsA12 and PlayerPrefs. |

## Assignment 13 – Juice Pass

**Date: 30 November 2026**

- I used AI to add particle effects for coin pickup, landing, damage, death and victory.
- The first particle effects looked too similar. I changed their size, color, shape and movement to make them different.
- Death and victory particles were not visible for enough time. I added delays and used unscaled time.
- I used Shader Graph and MaterialPropertyBlock to create a white hit flash without creating a new material for every hit.
- I fixed overlapping background music and moved the FPS counter inside GameHUD. I tested the game on my iPhone 13 Pro and recorded around 30 FPS using Unity Profiler.
# RK2 (Assignments 8–15) — Final polish
**Date: 9 December 2026** · Branch: `mobile-ui` · Unity 6000.6.0f1

## My requests
Fix localization (EN/RU/KK), restyle Settings and Levels like the main menu, keep only 3 levels, 3 hearts on all levels, Rewarded Ad revive on the Game Over screen, fix the AdBehaviour error, check pooling and Android readiness, add light visual effects. No commits, no deleting files, no build without my permission.

## Problems found during analysis
| Problem | Cause |
|---|---|
| Some texts stayed in English | AutoLocalizeUI finds keys by the English text; keys for HOW TO PLAY, RESET PROGRESS, labels were missing |
| Text size jumped between languages, text covered the flowers | Auto-size 40–100% on every button separately |
| Levels 1–2 lost after the first enemy touch | `useThreeLives = 0`, hearts not assigned, `Player2D` called `LoseGame()` on contact |
| Level 2: `Health.gameManager` empty | death would reload the scene instead of showing Game Over |
| Level 1 has two GameManager2D | Health and Player used different managers |
| AdBehaviour error | ads were destroyed/reloaded inside the SDK callback and again when Play Mode closed |
| Editor ad placeholder sets `Time.timeScale = 1` on close | game continued behind Game Over after a skipped ad |
| Android package id was the template id | `com.UnityTechnologies...urpblank` |
| `MenuButtons.Play` loaded old scene `Forest_Level1` | scene is not in the build |

Correction: in the first analysis I wrote that there is no pause panel. That was wrong — `PausePanel` and `Btn_Pause` already exist as prefabs. The setup script reuses them.

## Decisions and changes
- **Editor tool instead of manual YAML editing:** `Assets/RK2/Editor/MagicForestSetupRK2.cs`, menu *Tools > Magic Forest*. It adds translations through the Localization API, restyles the menus, adds hearts / revive button, sets Android ids. It can be run again safely. Old objects (Level 4/5 buttons, old `Btn_Rewarded`) are **hidden, not deleted**.
- **Localization:** new keys `how_to_play, reset_progress, level_1..3, player_name, name_placeholder, ad_not_ready`; reward = "WATCH AD +1 HP / РЕКЛАМА +1 ЖИЗНЬ / ЖАРНАМА +1 ӨМІР". New `ButtonTextFitter`: buttons with the same sprite and height get one font size (the size that fits the longest word). 22 % side padding keeps text away from the flowers. Font Arsenal SDF already contains all Russian and Kazakh letters.
- **Settings / Levels:** main menu background + soft pink veil, flower plaque title and buttons, green slider with a flower handle and pink fill, EN/RU/KZ plaques (selected language is highlighted), player name field moved into Settings and saved. Levels: one column "LEVEL 1/2/3", locked = grey plaque + faded text.
- **Health:** one system (`Health.cs`). Enemy touch = −1 heart; 2 s invincibility with blinking prevents several hearts per collision. Falling = −1 heart and return to the last safe ground point. Restart reloads the scene → 3 hearts.
- **Rewarded revive:** `ReviveWithAd.cs` on the Game Over screen of all 3 levels. Reward only after the SDK reward callback; decision is made after the ad closes. Skipped/failed/not loaded ad → no reward, game stays paused. Once per attempt. After revive: 1 heart, 3 s invincibility, safe position, `GameManager2D.Revive()` restores HUD, time and audio; coins and enemies stay.
- **AdsManager:** `IsShowingFullscreenAd` blocks two full-screen ads, reload is delayed (not inside the SDK callback), no `Destroy()` while the app/Play Mode is quitting. Test ad unit ids only.
- **Effects (cheap):** `SceneFader` (fade between scenes, unscaled time), `ButtonPressFX` (button squeeze, added automatically), `PanelPopIn` (Win/Lose/Pause/Settings appear with a small bounce), `CoinPopText` ("+1" above a collected coin, lives 0.7 s).
- **Pooling:** `BulletPool` / `EnemyBulletA10` checked — no double return, state reset in `OnEnable`, speed/damage from `EnemyStats`. Not changed.
- **Android:** `com.amanova.magicforest`, company "Amanova", IL2CPP, ARM64, min SDK 26. Build was **not** started.

## What was tested
- Runtime and Editor scripts compiled with Unity's Roslyn compiler — 0 errors.
- Setup menu ran in the Editor: translations, 3 levels, main menu, Android settings — no errors in Editor.log.
- Entering/leaving Play Mode in the Editor produced no exceptions (no AdBehaviour error).
- **Not yet tested by me visually:** the look of Settings/Levels, the revive flow, font sizes in each language, on a phone. See the test list below.

## RK2 — design round 2 (my feedback after the first look)
**My feedback:** green frame in Settings/Levels does not match the game; player name is not needed; buttons on Game Over are badly placed; fonts are different in EN/RU/KK.

| Problem | Cause | Fix |
|---|---|---|
| Fonts look different | Main menu used both LiberationSans and Arsenal; LiberationSans has no Kazakh letters, so Ң/Ә came from a fallback font | New font asset `Assets/Fonts/Arsenal-Bold SDF.asset` (Arsenal Bold has all EN/RU/KK letters, 185 characters prepared). All texts in the 4 scenes and in PausePanel/Bomb prefabs use it; it is also the TMP default font |
| Green frame, logo through the panel | Settings/Levels used the green card and the main-menu picture with the big "Magic Forest" logo | Green card hidden (not deleted). Background = same valley picture without the logo (`Долина водопадов под старым деревом (1).png`) + soft veil |
| Labels hard to read | dark pink text on a busy picture | Light cream letters with a brown outline (`Arsenal-Bold SDF Outline.mat`), like the logo |
| Text sizes jump | level buttons were in one size group with "Reset progress" | Level plaques are bigger (own group); all plaque texts are the same brown colour |
| Player name | not needed | `Label_Name` and `Field_Name_NEW` hidden (not deleted) |
| Game Over buttons over the title ribbon | revive button at y=12 | Column under the title: revive (main action, bigger) → Play again → Main menu |
| Victory screen too dark, blue/green buttons, extra "YOU WIN!" | WinPanel image alpha 0.39, Button tint colours blue/green, text duplicated the title in the picture | Picture opaque, neutral tint (pressed = slightly darker), WinText hidden |
| Pause buttons not translated | buttons were pictures with English text | Flower plaques with translated text, dark veil, title "PAUSE" |

**Tool:** `Tools > Magic Forest > Debug: Render Preview Screens` renders menus and Game Over / Victory / Pause in EN/RU/KK to `Temp/RK2Preview/` without saving scenes. I used it to check the design.

## 2026-12-09 — Fixes after teacher feedback
- A10: teacher said the numbers after the playtest were only proposed. Checked the project: Shooter cooldown was already raised to 3.0 s in A11 (ShooterStats.asset) but never written down; bullet speed was still 7. Changed bullet speed 7 → 6 in ShooterStats.asset. Before/after table and script map: docs/A10_EnemyAI.md. A new playtest with the slower bullet is still needed.
- A11: teacher: no save on pause, old PlayerPrefs left. Pause button now calls SaveManager.Save(). Name, language, music on/off and volume moved from PlayerPrefs into save.json; old keys are copied once and deleted (progress kept, checked in Play Mode: levels 1–3, name and language survived). SaveManager now creates itself, so a level started from the Editor also saves. Scenes were not merged. Map: docs/A11_ContentAndData.md.
- A12: found a real bug while checking: music slider had no listener, SFX slider changed music and SFX. Re-wired in the setup tool. Mixer and snapshots unchanged. No license info exists in the project for the music — listed the files to check instead of inventing sources: docs/A12_Sound.md.
- A13: effects not changed (teacher: keep them). Added a script map and a demo guide with before/after (untick the component, replay): docs/A13_VisualEffects.md.
- Android: *.keystore / *.jks added to .gitignore. The keystore is created by me in Unity (Publishing Settings), passwords are never stored in the project.
- Design round 3 (optional, after the mandatory fixes): one font for EN/RU/KK — Nunito ExtraBold (SIL OFL 1.1, Google Fonts; license in Assets/Fonts/Nunito-OFL.txt and Nunito-LICENSE-INFO.md). All Kazakh letters Ә Ғ Қ Ң Ө Ұ Ү Һ І checked in the font file. Settings: rows on a cream "parchment" panel with a grass frame (existing UI sprite), brown labels, player name row back (saved in save.json, cleared by Reset). Levels: 3 cards with a picture of the level (existing backgrounds) and a flower plate. Locked card = darker picture; a lock icon appears only if Assets/Art/UI/Lock.png is added. Arsenal font files kept, not deleted. Checked with preview renders, not on a phone yet.
- 2026-12-09 Android build: first test APK failed — Unity 6.6 refuses Android builds with Active Input Handling = "Both". The game already uses only the new Input System (old Input class is only in practice scenes not in the build), so I set it to "Input System (new)". Second build: test APK 63 MB, target SDK 36, debug-signed (for testing only; the store AAB will use my own keystore). Added Tools > Magic Forest > Build Android menu (test APK / development APK for the Profiler / signed AAB).
- 2026-12-09 The first test APK installed but closed at start. Cause: the AdMob App ID was missing in the Android manifest. The active Unity 6 Build Profile was iOS, so the editor scripts were compiled for iOS and the Google Ads Android preprocessor (under UNITY_ANDROID) never ran. Fix: build script activates the Android Build Profile and builds only after the scripts reload. The Android Resolver dialog froze Unity during the build, so "prompt before auto-resolution" is off. New APK checked: manifest has the test App ID ca-app-pub-3940256099942544~3347511713.
- 2026-12-09 Phone test feedback: (1) "Reset all progress?" window slid to the right — its pivot was (350, 180); now full screen veil + centred card. (2) Joystick small/uncomfortable (same as the A10 playtest note) — floating joystick: touch anywhere in the lower-left zone, the ring jumps under the finger; ring 160 -> 240, knob 70 -> 110, range 40 -> 70. The ads plugin's pre-build resolve froze Unity twice, so it is off (dependencies are already in mainTemplate.gradle). Not yet tested on the phone.
- 2026-12-09 Store page: icon and feature graphic made by me; screenshots rendered from the real scenes with the Unity preview tool (world camera + HUD, 2532×1170); texts in EN/RU/KK in docs/store/STORE_LISTING.md, PDF in docs/store/MagicForest_StorePage.pdf. The AI's first text promised a boss and a FIRE button — the A11 levels have neither, so I removed those lines.
- 2026-12-09 Script map for the A14 video (docs/ScriptMap_A14.png), drawn from the real calls in the code. Earlier the AI's video script had no script map, although the brief asks for it — added it. Profiler could not connect to my phone, so I profiled in the Editor and checked FPS (30, Unity's Android default cap) on the phone.
