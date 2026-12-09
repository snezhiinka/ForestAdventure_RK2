# Assignment 11 — Content and Data: script map and save fixes

## Script map

```mermaid
flowchart LR
    subgraph SO["ScriptableObjects (Assets/Data)"]
        LD["LevelData x3<br/>Level_01..03.asset<br/>scene, spawn points, enemies"]
        ES["EnemyStats x3"]
        PS["PlayerStats"]
        ID["ItemData (coin points)"]
    end

    LL["LevelLoader<br/>(in each level scene)"]
    GM["GameManager2D<br/>Win / Lose / Pause"]
    SM["SaveManager<br/>(DontDestroyOnLoad, created automatically)"]
    FILE[("save.json<br/>Application.persistentDataPath")]
    LSM["LevelSelectMenu<br/>locks / unlocks buttons"]
    PRS["ProfileSettings<br/>name, music, volume"]
    LS["LanguageSwitcher<br/>EN / RU / KK"]

    LD --> LL
    LL -- "Instantiate enemies, place player" --> GAME((Level))
    ES -- "values" --> GAME
    PS -- "speed, jump, HP" --> GAME
    ID -- "points per coin" --> GM

    GM -- "Win: CompleteLevel(level, score)" --> SM
    GM -- "Pause: Save()" --> SM
    LSM -- "read unlockedLevels" --> SM
    LSM -- "ResetProgress()" --> SM
    PRS -- "SaveSettings / SaveMusicOn / SavePlayerName" --> SM
    LS -- "SaveLanguage(code)" --> SM
    SM -- "JsonUtility.ToJson / FromJson" --> FILE
```

## What is in save.json

| Field | Written by | Read by |
|---|---|---|
| `unlockedLevels`, `lastCompletedLevel`, `bestScore` | GameManager2D (win) | LevelSelectMenu |
| `musicVolume`, `soundVolume` | ProfileSettings sliders | ProfileSettings, AudioSettingsA12, GameMusic |
| `musicOn` | music toggle | ProfileSettings, GameMusic |
| `playerName` | name field | ProfileSettings |
| `language` | LanguageSwitcher | LanguageSwitcher at start |
| `oldPrefsMoved` | SaveManager (once) | SaveManager |

## Fixes after the teacher's feedback

| Teacher's note | What was wrong in the code | Fix |
|---|---|---|
| "No save on pause" | Only `OnApplicationPause` (app goes to background) saved. The in-game Pause button did not. | `GameManager2D.PauseGame()` now calls `SaveManager.Instance.Save()`. |
| "Old PlayerPrefs remain" | Name, language, music on/off and volume were in PlayerPrefs; volume was saved twice (PlayerPrefs **and** JSON). | All of them are now fields in `save.json`. On the first start, `SaveManager.MoveOldPlayerPrefs()` copies the old keys into JSON and deletes them, so the player keeps name, language and progress. |
| Bug found during the check | The music slider had no listener; the SFX slider changed music **and** SFX. | Music slider → `SetVolume`, SFX slider → `SetSFXVolume`, toggle → `SetMusic`. |
| — | A level started directly in the Editor had no SaveManager. | `SaveManager` creates itself before the first scene (`RuntimeInitializeOnLoadMethod`). |

Old save files still load: the new fields simply get their default values (`JsonUtility`).
The format `version` stays 1.

Tested in the Editor (Play Mode, 9 Dec 2026): the log showed `Game loaded!` and
`Old PlayerPrefs moved to save.json`; the file kept levels 1–3 and moved the player name and language.

## Architecture check (honest)

- **Levels are separate scenes** (`Forest_Level1_A11`, `Forest_Level2_A11`, `Forest_Data_A11`). Each scene has a `LevelLoader` that reads its `LevelData` and spawns the enemies and the player. The scenes were **not** merged (decision: keep them; merging is a big risky change before the deadline).
- `LevelData.timeLimit` and `LevelData.requiredCoins` are stored but **not used** by any script yet.
- `GameManager.cs` and `PlayerPrefs "LevelReached"` belong to old practice scenes (Level 1–5) that are **not in the build**. Marked as LEGACY in the code.
