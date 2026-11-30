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