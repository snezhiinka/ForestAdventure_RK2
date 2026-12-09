# Release sprint (A14–15): phone test and proof checklist

Build: `Builds/MagicForest_0.1.0_test.apk` (Tools > Magic Forest > Build Android > 1. Test APK).

## 1. Phone test — end to end (record the screen!)
- [ ] App starts, main menu, banner ad at the bottom (test ad)
- [ ] Settings: music slider, SFX slider, music on/off, EN / RU / KZ, type a name
- [ ] Close the app fully, open again → language, volume and name are kept
- [ ] Levels: level 1 open, 2 and 3 locked (after "Reset progress")
- [ ] Level 1: move, jump, coins, hearts, enemy hit (flash, shake)
- [ ] Pause → Resume / Restart / Main menu; music gets quieter in pause
- [ ] Lose → "Ad +1 life" (rewarded test ad) → continue with 1 heart only after the ad
- [ ] Win level 1 → interstitial test ad between levels → level 2
- [ ] Level 2 → level 3 (no second interstitial if less than 3 min passed)
- [ ] No banner inside levels
- [ ] Privacy policy link opens

## 2. Second phone (friend's)
- [ ] Install the same APK, play level 1, short clip

## 3. Proof files for Canvas
- [ ] Screen recording: banner, interstitial, rewarded
- [ ] Privacy policy URL
- [ ] FPS on both phones (level 3 has the FPS counter)
- [ ] Profiler GC Alloc before/after pooling — Development APK (menu item 2), phone connected by USB, Window > Analysis > Profiler
- [ ] Signed AAB — your keystore (Player Settings > Publishing Settings), then menu item 3
- [ ] Store page PDF: name ≤ 30, short description ≤ 80, full description, icon 512×512, feature graphic 1024×500, 4+ screenshots, in KK / RU / EN
- [ ] Video 2–3 min MP4, English, your voice: game on the phone, then the script map (docs/A10–A13, AdsManager, SaveManager, LanguageSwitcher, BulletPool)
- [ ] `git push` so the teacher sees the commits
