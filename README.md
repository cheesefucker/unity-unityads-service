# Larje Ads Unity Ads

`com.larje.ads-unity`: Unity Ads provider for the `IAdsService` from `com.larje.core`: banner, interstitial with a cooldown, rewarded ads as `UniTask<bool>`, retrying loads and the core no-ads mode. It uses the Advertisement API of `com.unity.ads` 4.x.

## Install

UPM cannot resolve git dependencies, so add core, UniTask and this package to `Packages/manifest.json`:

```json
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.10",
"com.larje.core": "https://github.com/cheesefucker/unity-gameplay-core-services.git",
"com.larje.zenject": "https://github.com/cheesefucker/unity-zenject-upm.git",
"com.larje.ads-unity": "https://github.com/cheesefucker/unity-unityads-service.git"
```

Runtime code compiles only when `LARJE_UNITY_ADS` is defined, so the package is safe to install before the SDK. The Zenject installer additionally needs `com.larje.zenject` (`LARJE_ZENJECT`).

### SDK

`com.unity.ads` 4.x from the Unity registry (verified with 4.19.0): `"com.unity.ads": "4.19.0"`. `LARJE_UNITY_ADS` comes from `versionDefines`.

Unity now recommends LevelPlay (`com.unity.services.levelplay`) for new apps. This provider targets the legacy Advertisement API that the previous Larje module used.

## Setup

1. Create `UnityAdsConfig` (`Create > Larje > Ads > Unity Ads Config`) and fill the game ids from the Unity dashboard. Placement ids default to the dashboard defaults (`Interstitial_Android`, `Rewarded_iOS`, ...).
2. Create `UnityAdsInstaller` (`Create > Larje > Ads > Unity Ads Installer`), assign the config and add it to the `ProjectContext` next to `LarjeCoreInstaller`.
3. Use `IAdsService` from game code.

## Config

| Group | Fields |
|---|---|
| Ad Units | `android` and `ios`: game id and banner, interstitial, rewarded placement ids. |
| Interstitial | `interstitialCooldown` seconds after any fullscreen ad. |
| Banner | `useBanner`, `bannerPosition`. |
| System | `testMode`, `retryDelay`, `logs`. |

## Behavior

- `ShowRewardedAsync` returns `true` only for `UnityAdsShowCompletionState.COMPLETED`.
- App open ads are not supported (`ShowAppOpen` returns `false`).
- `BannerHeight` is an estimate in pixels: 50 dp converted with `Screen.dpi`.

## Status

Compiles against com.unity.ads 4.19.0 in Unity 6000.4.9f1. Not tested on a device yet.
