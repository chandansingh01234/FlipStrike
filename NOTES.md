# Flip Strike — Notes

## Project
- **Unity version:** 6000.4.8f1 (Unity 6.4), Universal 2D (URP) template
- **Target:** WebGL, 1920×1080 landscape
- **Packages:** TextMeshPro (in uGUI 2.0), Timeline, Input System, URP, Shader Graph (with URP), DOTween 1.3.045 (free, from dotween.demigiant.com, in Assets/Plugins/DOTween)

## Short notes (paste at the end of the PDF — edit into your own words)

**Design idea.** Flip Strike looks like a stadium broadcast over a swimming pool, in a top-down 2.5D style because the real screen lies flat and is seen from above. The water feels alive (caustics, sparkles, ripples, a gold-lipped pool rim) but stays calm in the middle, where the bottle lands. The bullseye is the only warm, high-contrast object (a floating orange/white disc with a pulsing "aim here" ring), so anyone knows where to aim at once. The HUD sits on the edges in slanted broadcast plates: level top-left, timer top-centre, score top-right, and the flip slots, the most important information, big at the bottom edge nearest the players. A hit is a goal celebration (splash, shockwave, "+100", STRIKE!, the slot popping lime, the score rolling up); a miss is a short splash and "MISS". The Level Complete card works for both endings and shows the result, a counting score summary, the 1–5 level path, the Level 2 preview and a GET READY 3-2-1.

**Style choices.** Pool blues with orange reserved for the target, lime for success, gold for score and red for the last 10 seconds. Italic plates and speed stripes give a sporty, never childish feel. Condensed all-caps type (Bebas Neue, Barlow Condensed — Google Fonts) with numbers of 100 px or more, readable from about 1 m. Motion is never linear: overshoot, anticipation, staggered entrances and quick (about 1 s) reactions.

**Tools.** Unity 6000.4.8f1 (URP 2D), DOTween (free), TextMeshPro, Particle System and a URP water shader. All art and placeholder sounds are made in Unity from code. A drawn bottle flip shows each mouse "landing" in this simulation only (B toggles it). Bonus: a streak effect and sound hooks.

**AI usage.** I used Claude (Claude Code) as a coding assistant to move fast within the 3–5 hour budget. It generated the C# scripts, the water shader, the scene-building tool and the DOTween animation sequences, plus a first draft of these notes. I directed the work. I set the design direction (a sporty stadium-over-a-pool look, then a top-down 2.5D style based on my own reference), chose the fonts and tools, and decided what to build and what to leave out to stay within the brief. I tested every step in Unity and in the browser, found and reported a bug where clicks failed in the Editor, and reviewed each result before moving on. Working this way let me spend my time on design decisions, clarity and polish. After playtesting, I retuned the difficulty myself: with the mouse, Level 1 felt too slow, so I raised its target speed and made the target a little smaller, then shifted Levels 2–5 up so every level is still faster and smaller than the one before. A detailed log is in NOTES.md in the repo.

## Fonts
- **Bebas Neue** (Google Fonts, SIL OFL): big numbers, titles, logo
- **Barlow Condensed** Bold / SemiBold (Google Fonts, SIL OFL): labels

## Controls
- **Space**: start Level 1 / play again
- **Left-click on the target**: correct flip · **left-click on the water**: miss
- **B**: simulated bottle on/off · **M**: mute

## AI usage — detailed log
Step-by-step record of where AI (Claude, via Claude Code) helped.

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
| Step 10 | Final `NOTES.md`: half-page notes (design idea, style choices, tools, mouse simulation, AI usage) plus this log | Will rewrite the notes in my own words before submitting |
| My tuning | — | Playtested and retuned the level data myself: Level 1 target speed 1.2 → 3 and diameter 320 → 300; Levels 2–5 speeds raised to 3.5 / 4 / 4.5 / 5 so the progression still gets faster and smaller; bottle flip flight time 0.26 → 0.3 s and toss size 1.55 → 2.2 |
