# Assignment 13 — Visual Effects: script map and demo guide

The A13 effects work and were **not changed**: particle prefabs, HitFlash shader, Volume,
camera shake and hit stop. RK2 only added small UI effects (listed at the end).

## Script map

```mermaid
flowchart LR
    subgraph Hit["Player is hit"]
        H["Health.TakeDamage()"]
    end

    HF["HitFlashA13<br/>_FlashAmount 0.15 s<br/>(HitFlashA13.shadergraph)"]
    CS["CameraFollowA10.Shake()<br/>unscaled time"]
    HS["HitStopA13.StopTime()<br/>timeScale 0 for 0.05 s"]
    HV["HitVFX.prefab"]
    DV["DeathVFX.prefab"]

    H -- "Flash()" --> HF
    H -- "Instantiate" --> HV
    H -- "Shake()" --> CS
    H -- "StopTime()" --> HS
    H -- "hp = 0: Instantiate" --> DV

    P["Player2D"] -- "coin: Instantiate" --> CV["CoinVFX.prefab"]
    P -- "landing: Instantiate" --> LV["LandingVFX.prefab"]
    GM["GameManager2D.WinGame()"] -- "Instantiate" --> WV["WinVFX.prefab"]
    GM -- "Pause / Lose / Revive:<br/>CancelHitStop()" --> HS

    VOL["Global Volume (URP)<br/>PostProcessingA13 Profile:<br/>Bloom, Color Adjustments, Vignette"]
    FPS["FPSCounterA13<br/>(level 3)"]
```

`GameManager2D` cancels a running hit stop before it pauses or ends the game, so
`Time.timeScale` is never left at 0 by the effect.

## Demo for the video (before / after)

| Effect | How to show it | Before / after |
|---|---|---|
| Hit flash | Touch an enemy in level 1 | Player sprite flashes white for 0.15 s. Before/after: untick `HitFlashA13` on the player and repeat. |
| Hit particles + camera shake + hit stop | Same touch | Small burst, short shake, a 0.05 s freeze frame. Show it in slow motion if possible. |
| Death VFX | Lose the last heart | Burst at the player, then Game Over. |
| Coin VFX | Collect a coin | Sparkles + "+1" text (the "+1" is new in RK2). |
| Landing VFX | Jump and land | Dust under the feet. |
| Win VFX | Reach the exit | Particles, then the Victory screen. |
| Volume | Level 3 (`Forest_Data_A11`): select `Global Volume`, untick it and tick it again | Bloom, colour and vignette off → on. |
| FPS | Level 3, FPS counter on screen | Read the number on your phone. Do not quote a value you did not see. |

To show "before / after" in one take: in the Inspector untick `HitFlashA13`, `HitStopA13`
or the Volume, play the same moment, then tick it again.

## Added in RK2 (UI only, not A13)

`SceneFader` (fade between scenes), `ButtonPressFX` (button squeeze), `PanelPopIn`
(Win / Lose / Pause / Settings appear with a bounce), `CoinPopText` ("+1").
All use unscaled time, so they also work while the game is paused.
