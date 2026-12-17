# Flip Strike — Level 1 + Level Complete (Unity)

The bottom-screen experience for **Flip Strike**, a physical arcade game where players flip a real water bottle onto a table-like screen and try to land it on a moving target. This project contains the **Level 1 gameplay screen** and the **Level Complete screen**, built for **WebGL at 1920×1080**.

- **Unity:** 6000.4.8f1 (Unity 6), Universal Render Pipeline 2D
- **Live build:** _add your link here_
- **Notes (design, style, tools, AI usage):** [NOTES.md](NOTES.md)

## Controls (mouse stands in for the bottle)
| Input | Action |
|---|---|
| **Space** | Start Level 1 / play again from Level Complete |
| **Left-click on the target** | Correct flip |
| **Left-click on the water** | Miss |
| **B** | Simulated bottle flip on/off (simulation only; the real game uses a physical bottle) |
| **M** | Mute sounds |

## Open and play
1. Open the folder in **Unity 6000.4.8f1** (Unity Hub → Add project from disk).
2. Open `Assets/_Project/Scenes/Main.unity` and press **Play**, with the Game view set to 1920×1080.
3. Click in the Game view and press **Space**.

## Build for WebGL
Menu **Flip Strike → Build WebGL** (output: `Builds/WebGL`, compression disabled so it runs on any static host).

## Project layout
```
Assets/_Project/
  Scenes/Main.unity
  Data/Levels/Level1..5.asset     level data (ScriptableObjects)
  Scripts/Core                    GameManager (state machine, timer, scoring, events)
  Scripts/Gameplay                target movement, input, hit detection, bottle-flip simulation
  Scripts/UI                      HUD, timer, score, flip slots, Level Complete, reusable tweens
  Scripts/FX                      hit/miss effects, water ripples
  Scripts/Audio                   sound hooks with placeholder sounds generated in code
  Scripts/Editor                  scene/art generator (menu "Flip Strike") and WebGL build
  Shaders/Water.shader            animated pool water (URP)
```

## Tools and assets
DOTween (free), TextMeshPro, Particle System, Input System. Fonts: Bebas Neue and Barlow Condensed (Google Fonts, SIL OFL). All art and sounds are generated in Unity from code; no asset packs or imported art.
