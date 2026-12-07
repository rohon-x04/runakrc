# RunakRC

3D arcade street racing and drifting game: nitro boosts, drift mechanics, AI rivals, coin collection, and a garage with car customization. Built with Three.js, everything procedural (no external assets).

## Features

- **Career:** 15 levels over 3 tracks (race, coin rush, drift score, time attack) with 3 stars each
- **Quick Race:** pick track, laps and rivals
- **Tracks:** Neon City (night), Sakura Run (cherry blossom day), Haunted Night (Halloween)
- **8 cars** unlocked with coins or diamonds (collect gems on the track, daily bonus)
- **Garage:** paint, rims, 5 wheel styles, stripes, stickers, underglow, spoiler, tuning sliders, upgrades
- **Records:** best laps, top speed, best drift score

## Play in a browser

Open `www/index.html` in a browser (needs internet once for the Three.js CDN), or serve the folder:

```
npx serve www
```

**Controls:** W/Up gas, S/Down brake, A/D or arrows steer, Space drift, Shift nitro, R reset on track, P/Esc pause. Touch buttons appear automatically on phones.

## Build the APK on GitHub

1. Create a new GitHub repo and push this folder to `main`.
2. Open the repo's **Actions** tab. The *Build RunakRC APK* workflow runs on every push (or press *Run workflow*).
3. When it finishes, open the run and download the **RunakRC-debug-apk** artifact. Unzip it, copy `app-debug.apk` to your phone, and install it (allow "install unknown apps").

The workflow bundles Three.js locally, so the APK works offline. It is a debug-signed APK, fine for installing and testing. For Play Store you need a signed release build.

## Build locally

```
npm install
node scripts/bundle-three.mjs
npx cap add android
npx cap sync android
cd android && ./gradlew assembleDebug
```

Needs Node 20+ and JDK 21. The APK lands in `android/app/build/outputs/apk/debug/`.

## Progress

Coins, unlocked cars, paint, rims, spoilers and upgrades are saved in `localStorage`.


## Unity (C#) mobile version
See [`unity/README.md`](unity/README.md) - Unity 2022.3 project with Career, Open World, garage and a GitHub Action that builds the APK.
