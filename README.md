# Castle Defence

**EC-334 Game Design and Development**

**Student** Rizwan Naveed · **Roll number** BCSF22M546 · **GitHub** `RIZWANNAVEED`

Defend a medieval fortress for 90 seconds. Tap a flying dragon or its rider to aim the castle cannon and fire a cannonball. Intercept each dragon before it launches a fireball. The castle starts with 100 HP, and enemy spawns become more frequent during the round.

![Castle Defence battlefield with all three customized dragon riders](Documentation/Screenshots/01-battlefield-and-dragon-riders.png)

## Play

| Platform | Controls |
| --- | --- |
| Android | Tap a dragon or rider to fire. Simultaneous touches can target different enemies. |
| Unity Editor | Move the mouse to aim and left-click a dragon or rider to fire. |
| Both | Use Pause to suspend the round, toggle sound, resume, or restart. |

The three-second countdown gives you time to get ready. The HUD shows castle health, time, and kills. Victory requires surviving all 90 seconds. At zero HP, the castle collapses and Game Over displays the final survival time, health, kills by type, hits, and damage.

## Dragon riders

| Rider | Appearance | Flight speed | Fireball damage |
| --- | --- | --- | --- |
| Fast | Green dragon and light armor | 3.5 units/s | 5 HP |
| Heavy | Red dragon and heavy armor | 1.2 units/s | 20 HP |
| Progressive | Purple dragon and caped rider | Starts at 1.5 units/s and accelerates by 0.3 units/s² up to 5 units/s | 10 HP |

Each dragon and its rider share a single hit target. Their wings, tails, and riders animate in three flight lanes. A cannonball tracks its selected moving target and awards one kill on impact. Dragons telegraph their attack, then launch a visible fireball that deals damage once when it hits the castle.

The bonus cannon retains its triangular rotating support and is operated by the customized castle soldier. Fireball hits trigger explosions, dust, flying stone, and floating damage numbers. At 50 HP or below, the upper structure collapses while the cannon remains available. At zero HP, the remaining castle falls before the results screen appears.

## Android build

[Download TowerDefence.apk](https://github.com/RIZWANNAVEED/BCSF22M546_RizwanNaveed_TDGA/releases/download/v0.2.0/TowerDefence.apk) · [Release notes](https://github.com/RIZWANNAVEED/BCSF22M546_RizwanNaveed_TDGA/releases/tag/v0.2.0)

| Setting | Value |
| --- | --- |
| App | Castle Defence 0.2.0 · build 2 |
| APK size | 33.36 MiB |
| Android support | Android 8.0 (API 26) and newer · target API 36 |
| Player | Landscape Left · ARM64 · IL2CPP · OpenGLES3 · 60 FPS target |
| Package ID | `com.UnityTechnologies.com.unity.template.urpblank` |

Sign in with a GitHub account that has access to this private repository, transfer the APK to an ARM64 Android device, and open it from Files. If Android prompts, allow the relevant file manager to install apps from that source. Version 0.2.0 uses the same package identifier and debug signing certificate as version 0.1.0.

## Open the source project

1. Clone the repository and check out `prod`, the submission branch.
2. Open the cloned project in Unity Hub with **Unity 6.3 LTS (6000.3.29f1)**. Let Package Manager resolve the dependencies.
3. Open [GameScene](Assets/Scenes/GameScene.unity) and press Play. For a local Android build, use Unity's Android Build Support with the required SDK, NDK and OpenJDK, then select Android in Build Profiles.

## Screenshots

| Combat | Castle damage and results |
| --- | --- |
| [Countdown](Documentation/Screenshots/00-game-launch-countdown.png) | [Castle wear and damage](Documentation/Screenshots/07-castle-wear-and-damage.png) |
| [Customized rider close-up](Documentation/Screenshots/02-custom-progressive-rider.png) | [Castle at 50 HP](Documentation/Screenshots/08a-castle-at-50-hp.png) |
| [Small landscape layout](Documentation/Screenshots/03-mobile-landscape.png) | [Upper structure collapse](Documentation/Screenshots/08-upper-castle-collapse.png) |
| [Cannon firing](Documentation/Screenshots/04a-cannon-firing.png) | [Complete castle collapse](Documentation/Screenshots/09-complete-castle-collapse.png) |
| [Pause menu](Documentation/Screenshots/04b-pause-menu.png) | [Victory](Documentation/Screenshots/10-victory.png) |
| [Dragon defeat](Documentation/Screenshots/05-dragon-defeat.png) | [Game Over and rubble](Documentation/Screenshots/11-game-over-and-rubble.png) |
| [Dragon fireball attack](Documentation/Screenshots/06-dragon-fireball.png) | |

## Gameplay demonstration

[Download the gameplay video](https://github.com/RIZWANNAVEED/BCSF22M546_RizwanNaveed_TDGA/releases/download/v0.2.0/CastleDefence-Gameplay.mp4)

This 18-second Unity capture with game audio shows the countdown, customized riders, cannon fire, pause and resume, dragon fireballs, and both castle collapse stages. The final Victory view uses a shortened demonstration setup. The full-length survival test is summarized below.

## Verification

An automated Unity Play Mode run completed 90 seconds at normal speed with 60 kills and 100 HP. Controlled tests verified simultaneous touch targeting, cannon aiming, castle damage, collapse and restart. The HUD and riders fit at 1920 × 1080, 672 × 378, 604 × 378 and 1600 × 720. The student also installed and tested the final APK on an Android phone.

## Git workflow

- `master` preserves the original Unity project setup.
- `dev` contains the complete implementation and submission documentation.
- `prod` is created from `master` and receives `dev` through a pull request with a merge commit.

## Audio, credits, and limitations

The project uses the student-supplied character portraits, original project artwork, and locally generated sound effects and music. The [dragon asset generator](Tools/GenerateDragons.cs) contains the dragon artwork and sound synthesis code. Human laughter, dragon roars and cries, cannon fire, and castle impacts are implemented. The Urdu defeat dialogue has no assigned recording in this build.
