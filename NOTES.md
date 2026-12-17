# Flip Strike — Notes

## Project
- **Unity version:** 6000.4.8f1 (Unity 6.4), Universal 2D (URP) template
- **Target:** WebGL, 1920×1080 landscape
- **Packages:** TextMeshPro (in uGUI 2.0), Timeline, Input System, URP, Shader Graph (with URP), DOTween 1.3.045 (free, from dotween.demigiant.com, in Assets/Plugins/DOTween)

## Design idea
Flip Strike is styled like a **stadium scoreboard over a swimming pool**. The table screen is a lit pool: moving caustics, pool tiles under the surface and soft ripples keep it alive, while the centre stays free for the bottle. The **bullseye** is the only warm, high-contrast object (orange/white rings with a navy outline and a pulsing "aim here" ring), so a first-time player knows where to aim at once. The HUD sits on the edges in **slanted broadcast plates**: LEVEL top-left, the timer ring top-centre, SCORE top-right, and the **flip slots** - the most important info - big at the bottom edge nearest the player. A correct flip is treated like a goal: impact squash, splash, shockwave, "+100", a STRIKE! banner and the slot popping lime. A miss is short and friendly. The Level Complete card works for both endings and turns the result into a clear story: what you scored, where you are on the 5-level path, and what comes next.

## Style choices
- **Palette:** pool blues (#0A3D91 / #1478D4 / caustic #5FD3FF), target orange #FF4A1C + white, HUD navy #0B1020, success lime #C6FF3D, score gold #FFC93C, warning red #FF2D55. Warm colours are reserved for the target and rewards, so the eye always finds them.
- **Shapes:** italic parallelogram plates, speed stripes and chips - motion and sport, never cartoonish.
- **Type:** condensed, all-caps, high contrast; numbers 100 px+ so they read from ~1 m above and from a distance (checked at 25-50% scale).
- **Motion:** nothing linear - OutBack/OutElastic overshoot on pops, anticipation dips before fills, OutCubic decelerating rises, InOutSine idle loops; feedback is fast (~1 s) so it never slows the game or blocks the play area.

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
| Step 7 | Polish: `ReadyView` (logo slam, speed stripes, idle float, exit), GO! and TIME'S UP! beats, HUD kick-in on level start, target no longer teleports on start, Level Complete fades out on replay, DOTween capacity set at startup, readability check at 25-50% scale; drafted the design notes above | Reviewed and will edit the notes |
| Step 8 (bonus) | Back-to-back streak in `FXController` (gold 2X STREAK! banner, third shockwave, extra sparks, bigger ripple/shake); `SfxHooks` sound hooks for every moment (GO whistle, hit ding, streak chord, splash, miss bloop, warning ticks, count-up ticks, countdown beeps, fanfare / time-up buzzer; M mutes) with placeholder clips synthesised in code by `SfxSynth` (no imported audio). Note: the landing ripples are in the hand-written water shader, not Shader Graph | — |
| Step 9 | `WebGLBuild` editor script (1920x1080 canvas, compression Disabled, Run In Background, default template with fullscreen button), batch WebGL build, local browser test (start, miss, hit, warning timer, time-up ending, replay), `SUBMISSION_GUIDE.md` for hosting/recording/submission | — |
| 2.5D upgrade | Top-down 2.5D look (user picked it from a reference image used only as mood inspiration): pool rim with gold lip and corner caps, wall shadows + caustic sparkle in the water shader, raised gold-sided floating target with waterline ring and offset shadow, crown splash, glossy glowing HUD plates, and a mouse-simulation-only bottle flip (`BottleFlip`: spins in, lands upright on hits / tips over and skids on misses, fades out; B toggles; the real arcade uses a physical bottle). All art generated in code | Chose the direction and the reference look |
