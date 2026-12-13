# BATTLE STRIKE 3D (starter)
Native Unity 2022.3 offline third-person shooter vs AI bots, Android ARM64, package `com.rahul.battlestrike`.

## Status (honest)
Written but NOT yet compiled or built by me. Expect to fix small compile errors on the first Actions run.
Included: scene generator (Editor menu BattleStrike > Generate All), touch controls (joystick, look, fire, jump, reload, sprint), shooting/reload, camera collision, NavMesh bots with FSM (Patrol/Chase/Attack/Reload/Retreat/Dead), shrinking zone + damage, win/lose screen, bot-count setting (PlayerPrefs), GitHub Actions APK build.
Not yet: URP, animations, audio, loot/weapon variety (only one rifle), crouch/aim, minimap, character select, splash scene, LOD/occlusion/pooling.

## Upload to GitHub
1. Create a repo, upload all files (keep `.github/workflows`), push to `main`.
## Unity license (GameCI)
Repo Settings > Secrets and variables > Actions: add `UNITY_LICENSE` (contents of .ulf), `UNITY_EMAIL`, `UNITY_PASSWORD`. See game.ci/docs/github/activation.
## Build
Actions tab > Android Build > Run workflow. Download the `BattleStrike3D-apk` artifact. Also: open in Unity 2022.3.45f1 and run BattleStrike > Generate All.
