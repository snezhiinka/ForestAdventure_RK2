# Android build (APK for testing, AAB for Google Play)

Current settings (checked in ProjectSettings): package `com.amanova.magicforest`, version 0.1.0,
version code 1, min SDK 26, target SDK = highest installed, IL2CPP, ARM64.
Build scenes: Main menu, Forest_Level1_A11, Forest_Level2_A11, Forest_Data_A11.
Ads use Google **test** IDs only.

## Steps (you do these yourself)

1. File → Build Profiles → Android → **Switch Platform** (if not already Android).
2. Assets → External Dependency Manager → Android Resolver → **Resolve** (Google Mobile Ads libraries).
3. **APK for testing on your phone:** untick *Build App Bundle*, click **Build**, name it `MagicForest_0.1.0.apk`,
   install it, play all 3 levels, pause, change volume/language, close and reopen the game — check that everything is kept.
4. **Keystore (only you):** Player Settings → Publishing Settings → Keystore Manager → Create New.
   Save the `.keystore` file **outside** the project folder and remember the passwords. It is in `.gitignore`.
5. **AAB for Google Play:** tick *Build App Bundle (Google Play)*, choose your keystore and key, Build →
   `MagicForest_0.1.0.aab`.
6. Every new upload to Google Play: increase **Version Code** (1 → 2 → 3).

Not done yet / needs you: app icon, feature graphic, store page screenshots, real device test, Profiler numbers.
