# Flip Strike — Notes

## Project
- **Unity version:** 6000.4.8f1 (Unity 6.4), Universal 2D (URP) template
- **Target:** WebGL, 1920×1080 landscape
- **Packages:** TextMeshPro (in uGUI 2.0), Timeline, Input System, URP, Shader Graph (with URP), DOTween 1.3.045 (free, from dotween.demigiant.com, in Assets/Plugins/DOTween)

## Design idea
_To be written once the screens are built._

## Style choices
_Palette, fonts and animation language — to be written._

## Fonts
- **Bebas Neue** (Google Fonts, SIL OFL) - big numbers, titles, logo
- **Barlow Condensed** Bold / SemiBold (Google Fonts, SIL OFL) - labels

## AI usage
Log of where AI (Claude, via Claude Code) helped. Update after every step.

| Step | What AI did | What I (the developer) did |
|---|---|---|
| Planning | Turned the task PDF into a build spec (`CLAUDE.md`) and a starter prompt (`PROMPT.md`) | Reviewed the spec |
| Step 1 | Created the Unity project from the command line, wrote `.gitignore`, set up folders, imported TMP essentials, added DOTween, moved the scene to `_Project/Scenes/Main.unity` | — |
| Step 2 | Wrote `LevelConfig`, `GameManager` (state machine, timer, scoring, events), `TargetMover`/`TargetController`/`HitDetector`/`ClickInput`, placeholder `HUDController` and `LevelCompleteView`, and the `Flip Strike` editor menu that creates level assets, bakes base sprites and rebuilds the scene. Tested both endings in Play mode | — |
| Step 3 | Wrote the water shader (`Shaders/Water.shader`, hand-written URP HLSL: layered noise waves, moving caustics, pool tiles, vignette, world-space ripple rings), `WaterRipples` (ambient ripples + target wake), `TargetPulse` (DOTween "aim here" rings), baked Circle/Ring/SoftCircle sprites and the layered bullseye (shadow, rings, shine) | — |
| Step 4 | Wrote the HUD views (`TimerView`, `FlipSlots`/`FlipSlot`, `ScoreView`, `UIAnim`, new `HUDController`), baked Plate/RingThick/Bottle sprites, created TMP font assets + shadow materials, the FlipSlot prefab and the HUD layout in the scene builder; parked the target under the logo in the Ready state | Chose fonts (approved download) |
| Step 5 | Wrote `FXController` (hit: target squash + flash, splash + spark particles, shockwave rings, ripples, "+100", STRIKE!/NICE ONE!/BULLSEYE! banner, small camera shake; miss: small splash, ripple, "MISS") and `FloatingText`; built particle systems, pools and banner in the scene builder | — |
| Fix | Found that the open Device Simulator tab disables the mouse; `ClickInput` now re-enables the mouse in the Editor and also accepts touch | Reported the bug |
| Step 6 | Wrote `LevelCompleteView` (full DOTween timeline for both endings), `LevelPathView`, `LevelNode`, `ConfettiBurst` (UI confetti from tweened rectangles), restart unlock in `GameManager`, HUD score sync; baked Check/Lock icons, LevelNode prefab and the Level Complete layout in the scene builder | — |
