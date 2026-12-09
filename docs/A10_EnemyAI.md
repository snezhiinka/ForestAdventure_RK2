# Assignment 10 — Enemy AI: script map and balance changes

## Script map

```mermaid
flowchart LR
    subgraph Data["Data (ScriptableObjects)"]
        PS[PatrollerStats.asset]
        SS[ShooterStats.asset]
        CS[ChargerStats.asset]
    end

    subgraph Enemies["Enemy scripts (one FSM each)"]
        P["PatrollerA10<br/>Patrol → Chase → Attack"]
        S["ShooterEnemyA10<br/>Idle → Aim → Shoot → Cooldown"]
        C["ChargerA10<br/>Idle → WindUp → Dash → Recovery"]
    end

    BP["BulletPool<br/>(created by Shooter, 5 bullets)"]
    B["EnemyBulletA10<br/>moves, hits, returns to pool"]
    H["Health (player)<br/>3 hearts, invincibility"]
    GM["GameManager2D<br/>LoseGame()"]

    PS -- "Start(): copy values" --> P
    SS -- "Start(): copy values" --> S
    CS -- "Start(): copy values" --> C

    S -- "Initialize(prefab, 5)" --> BP
    S -- "GetBullet() + speed, damage from stats" --> B
    B -- "ReturnBullet() on hit / timeout" --> BP

    P -- "TakeDamage(damage)" --> H
    C -- "TakeDamage(damage)" --> H
    B -- "TakeDamage(damage)" --> H
    H -- "hp = 0 → LoseGame()" --> GM
```

**How to explain it:** every enemy reads its numbers from its own `EnemyStats` asset in `Start()`.
So balance is changed in one asset, not in every scene. All damage goes through one
`Health.TakeDamage()`, and only `Health` decides when the game is lost.

## States

| Enemy | States | Switch condition |
|---|---|---|
| Patroller | Patrol → Chase → Attack | sees the player (raycast + view angle) → close enough → cooldown |
| Shooter | Idle → Aim → Shoot → Cooldown | player in vision range and not behind a wall → wind-up → bullet → cooldown |
| Charger | Idle → WindUp → Dash → Recovery | player in detection range → warning → fast dash → rest |

## Playtest (12 Nov 2026, iPhone, 2 new players)

Source: `DECISIONS_A10.md`. Real feedback only:

- Player 1: 4 attempts, "the Shooter was difficult to pass".
- Player 2: 4 attempts, joystick uncomfortable, "the Shooter was difficult".

## Balance: before and after

| Parameter (Shooter) | Before playtest (A10 build) | Proposed after playtest | Changed in A11 (not recorded then) | Now (9 Dec 2026) |
|---|---|---|---|---|
| Cooldown between shots | 2.0 s (`ShooterEnemyA10.cooldown`) | 2.5 s | 3.0 s (`ShooterStats.asset`) | **3.0 s** |
| Bullet speed | 7 | 6 | 7 (not changed) | **6** |
| Wind-up before shot | 0.6 s | — | 0.6 s | 0.6 s |

Why: both testers named the Shooter as the hardest enemy. A slower bullet and a longer pause give the
player time to jump over the shot, but the enemy still attacks. The cooldown is already 3.0 s
(easier than the proposed 2.5 s), so it was kept; only the bullet speed was still waiting.

Not tested yet after the change: a new playtest with the slower bullet. The numbers above
are values in the project, not test results.

Joystick feedback (Player 2): not changed in this pass; it is listed as an open item.
