# Video script — Weeks 14–15 (2–3 min, English, your voice)

Record the phone screen (Android: swipe down → Screen recorder) and the Unity screen (macOS: Cmd+Shift+5).
Read slowly; each block is about 20–30 seconds. Total ≈ 2:30.

| Time | Show on screen | Say |
|---|---|---|
| 0:00–0:15 | Phone: game starts, main menu with the test banner | "Hi, I'm Gulnura. This is Magic Forest, my 2D platformer in Unity 6. Today I show the release sprint: ads, the Android build and the store page." |
| 0:15–0:40 | Phone: play level 1 with the floating joystick, collect coins | "The game has three levels. After my phone test the joystick was too small, so I made it floating: it appears under your finger. It is also bigger now." |
| 0:40–1:05 | Phone: banner in the menu → finish level → interstitial → die → "Watch ad +1 HP" → rewarded → continue | "Ads use AdMob in test mode. The banner is only in menus. An interstitial shows between levels, not more often than every three minutes. The rewarded ad gives plus one heart, but only inside the reward callback." |
| 1:05–1:25 | Phone: Settings → change language KK / RU / EN, change volume, restart the app | "The UI has Kazakh, Russian and English. I use the Nunito font because it has all Kazakh letters. Settings and progress are saved in one JSON file." |
| 1:25–1:45 | Unity: Profiler connected to the phone (CPU, GC Alloc) + BulletPool.cs | "I tested a development build on the phone with the Profiler. Bullets use an object pool, so there is almost no garbage while playing. The game runs at about 60 FPS." |
| 1:45–2:15 | Unity: Tools → Build Android menu, Player Settings (IL2CPP, ARM64), the APK/AAB file | "Problems: the first APK crashed at start. The reason was the active build profile was still iOS, so the AdMob App ID was not added to the manifest. I switched to the Android profile and checked the manifest. Also the dependency resolver froze Unity during the build, so I turned off its auto-resolve popup." |
| 2:15–2:35 | The store page PDF, DECISIONS.md | "This is my store page draft with the icon, feature graphic, screenshots and texts in three languages. In DECISIONS.md I wrote what I asked the AI, what it got wrong and what I changed." |
| 2:35–2:45 | Phone: main menu | "Thank you for watching." |

Before recording, check on the phone yourself: the interstitial and the rewarded ad really appear (test ads).
Do not say something works if you did not see it on the phone.

## Script map (end of the video, ~40 s) — show docs/ScriptMap_A14.png

Simple English (A2). Point at each box while you speak.

> This is my script map. In the middle is the SaveManager. It keeps everything in one file, save.json.
> GameManager2D saves when I finish a level and when I pause. The Settings save the volume and the player name. The Level Select menu reads the save and shows locked levels.
> On the left are languages. The LanguageSwitcher changes the language, and AutoLocalizeUI changes all texts. The language is also saved in the SaveManager.
> On the right are ads. The AdsManager lives in all scenes. It shows the banner only in the menu, and the interstitial between levels, not more than once in three minutes. When I lose, the ReviveWithAd button asks for a rewarded ad. Only in the reward callback the player gets one more heart.
> At the top is the bullet pool. The shooter enemy takes a bullet from the pool. The bullet goes back to the pool when it hits something or after three seconds. So the game does not create new objects all the time.
