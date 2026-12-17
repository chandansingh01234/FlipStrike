# Instructions for Claude — Build "Flip Strike" (Unity, Level 1 + Level Complete)

> Paste this whole file into Claude Code (or save it as `CLAUDE.md` in the root of the Unity project).
> Claude: read all of it before writing any code. Work through the **Build order** one step at a time,
> and run the **Acceptance checklist** before saying a step is done.

---

## 1. What you are building

**Flip Strike** is a physical arcade game: players flip a real water bottle onto a screen that lies flat
like a table and try to land it upright on a moving target. We are building the **screen side** only,
in Unity, with the **mouse standing in for the bottle**.

Build exactly **two screens, for Level 1 only**:

1. **Level 1 gameplay screen** — animated water, one moving target, and a 5-element HUD.
2. **Level Complete screen** — shown when Level 1 ends (2 correct flips **or** 30 s timer hits 0).

**Out of scope — do not build:** Levels 2–5 gameplay, a separate Time Up / Game Over screen,
attract/menu screens.

Priority: **premium quality on the required items** over extras. Bonus items only after everything in
the checklist passes.

---

## 2. Hard rules (from the brief — never break these)

| Rule | Detail |
|---|---|
| Unity version | **Unity 6** (or 2022 LTS). Record the exact version in `NOTES.md`. |
| Target platform | **WebGL**, **1920×1080 landscape**. Must play in desktop Chrome with no login. |
| Allowed tools | Animator, Timeline, **DOTween (free)**, Particle System / VFX Graph, **Shader Graph**, **TextMeshPro**. |
| Not allowed | Paid Asset Store packs, ready-made UI or VFX kits, pre-animated assets, Lottie/GIF/video imports for main animations. |
| Art | All visuals (water, target, UI, icons, **Flip Strike logo**) must be original. Build them procedurally in Unity (sprites from simple shapes, Shader Graph, TMP) or from SVG/PNG the user makes. Do **not** download art. |
| Fonts | Free fonts only (Google Fonts). List them in `NOTES.md`. |
| Animation | All animation is built inside Unity (DOTween / Animator / Timeline / shaders / particles). |
| AI disclosure | Keep a running log in `NOTES.md` → "AI usage" of what you (Claude) wrote or generated, so the user can disclose it honestly. |
| Repo | Public GitHub repo, full project **without `Library/`** — add a proper Unity `.gitignore` first. Make small, meaningful commits as you go (normal history, not one giant commit). |

---

## 3. Controls and game flow

| Input | Effect |
|---|---|
| **Space** | Start Level 1 (from Ready state) or play again (from Level Complete). |
| **Left-click on the target** | Correct flip (hit). |
| **Left-click on water, not on target** | Miss. |

State machine (single `GameManager`):

```
Ready ──Space──▶ Playing ──(2 hits OR timer = 0)──▶ LevelComplete ──Space──▶ Playing (reset)
```

- **Ready**: water + target idle-animating, logo + big "PRESS SPACE" prompt. (This is not a menu screen —
  keep it minimal; it's just the pre-start state of the gameplay screen.)
- Ignore clicks outside `Playing`. Ignore Space during `Playing`.
- On replay: fully reset timer, score, flips, target position, all tweens (`DOTween.Kill` by target/ID).

---

## 4. Level data and scoring

Use a `ScriptableObject` `LevelConfig` with one asset per level (all 5 created; only Level 1 played —
Level 2 data feeds the "next level" panel).

| Level | Flips needed | Time (s) | Target speed | Target size |
|---|---|---|---|---|
| 1 | 2 | 30 | Slow | Large |
| 2 | 3 | 30 | Medium | Medium-large |
| 3 | 4 | 30 | Medium-fast | Medium |
| 4 | 5 | 30 | Fast | Medium-small |
| 5 | 6 | 30 | Very fast | Small |

Fields: `levelNumber, flipsNeeded, timeLimit, targetSpeed (float), targetDiameter (px), hintText`.

**Scoring**
- +100 per correct flip.
- Time bonus = **10 × whole seconds left** when the level is completed by reaching the flip goal.
- If the timer runs out → time bonus = **0**.
- Misses cost nothing.

---

## 5. Screen layout (1920×1080, viewed from above at ~1 m)

The bottle lands in the **middle**, so the centre is reserved for water + target. HUD lives on the edges.
Players stand on the **bottom long edge**, so all text is oriented to be read from there.

```
┌──────────────────────────────────────────────────────────────────────┐
│ [LEVEL 1/5]              [ ⏱ 30 ]                     [SCORE 0000]   │  ← top band, ~140 px
│                                                                      │
│        ┌──────────── TARGET SAFE ZONE ────────────┐                  │
│        │      target drifts only inside here       │                  │
│        │      x 260–1660, y 220–860 (approx)       │                  │
│        └───────────────────────────────────────────┘                  │
│                                                                      │
│                    [ ◯  ◯ ]  FLIPS 0/2                               │  ← bottom band, ~160 px
└──────────────────────────────────────────────────────────────────────┘
```

- Canvas: **Screen Space – Camera** (or Overlay), `CanvasScaler` = Scale With Screen Size,
  reference **1920×1080**, match **0.5**. Anchor every HUD block to its own corner/edge — no stretched
  magic numbers.
- Minimum sizes: big numbers **≥ 72 px**, labels **≥ 36 px**, flip slots **≥ 90 px** each.
- Contrast: HUD panels sit on solid/dark translucent plates so they read over moving water.
- The target must never pass under the HUD bands.

---

## 6. Visual direction — "sporty, bright, competitive, never childish"

Think stadium broadcast graphics / arena scoreboard, not cartoon.

- **Palette** (adjust if needed, keep the roles):
  - Water: deep pool blue `#0A3D91` → `#1478D4` with lighter caustic highlights `#5FD3FF`
  - Target: **hot orange/red + white rings** `#FF4A1C` / `#FFFFFF` with a dark outline `#0B1020` —
    must be the highest-contrast object on screen
  - HUD plates: navy `#0B1020` at ~80% alpha, white text
  - Accent / success: electric lime `#C6FF3D`
  - Warning (last 10 s): `#FF2D55`
  - Score/gold: `#FFC93C`
- **Fonts** (Google Fonts): a bold condensed display face for numbers/titles (e.g. *Bebas Neue*,
  *Anton* or *Oswald*) + a clean sans for small labels (e.g. *Inter* / *Barlow*). Create TMP font
  assets; add an outline/underlay material for readability.
- **Logo**: "FLIP STRIKE" wordmark built from TMP text + simple shapes (slanted, italic, speed-line
  accents). Shown on Ready state and small on the Level Complete screen.
- Shapes: slanted/parallelogram plates, chevrons, speed lines — conveys motion and sport.
- Decoration must never compete with the target or the HUD.

---

## 7. Screen 1 — Level 1 gameplay (5 required elements)

### 7.1 Animated water (must feel alive)
- Full-screen quad with a **Shader Graph** water material (URP 2D or Unlit):
  scrolling layered noise for waves, a caustic/highlight pattern, slow colour variation.
- If Shader Graph is not ready yet, start with two scrolling tiled sprites at different speeds/alpha
  and replace later.
- Subtle ambient ripples: occasional expanding ring sprites at random positions (low alpha).

### 7.2 Moving target
- Bold **bullseye** (3–4 rings, orange/white, dark outline, soft drop shadow on the water),
  Level 1 = **large** (~300–340 px diameter).
- Movement must look **natural, floating**, not linear: e.g. smooth Perlin-noise drift or a slow
  wander towards random points in the safe zone with ease-in-out, plus a gentle bob (scale 1.0↔1.03)
  and slight rotation wobble. Level 1 = **slow**.
- A faint wake/ripple ring trailing the target.
- Hit detection: circular — click is a hit if distance to centre ≤ target radius (use the
  outer ring radius; be generous).

### 7.3 LEVEL 1 / 5 (top-left)
Plate with "LEVEL" label + big "1 / 5".

### 7.4 Correct flips progress (bottom-centre — most important HUD element)
- **2 big slots** (bottle icon or ring icon inside a slot). Empty = outlined/dim; filled = lime with a
  bottle/check icon. Plus "1 / 2" number next to it.
- Slots are generated from `flipsNeeded` (so the same prefab works for 3–6 later).

### 7.5 Score (top-right)
"SCORE" label + big number. Changes **roll up** (count tween), never jump.

### 7.6 Timer (top-centre)
- Big "30" countdown (integer seconds, or 1 decimal under 10 s — your call, keep it readable),
  with a circular/radial depleting ring.
- **Warning state ≤ 10 s**: colour shifts to `#FF2D55`, a scale **pulse** on every second tick
  (punch 1.0 → 1.15 → 1.0), ring flashes. Optional tick SFX hook.

### 7.7 Feedback animations
**Correct flip (HIT) — the strongest moment, "goal/strike" energy:**
1. Brief hit-stop feel: target squash (scale punch) + white flash.
2. Water **splash particle burst** + 1–2 expanding shockwave rings at the target.
3. **"+100"** popup rises from the target with overshoot, then fades (keep it off the target's next path).
4. Optional short banner "STRIKE!" / "NICE!" near the top — must not cover the centre for long (< 0.8 s).
5. The next flip slot **fills** with a pop (scale 0 → 1.2 → 1.0, EaseOutBack) + sparkle.
6. Score **rolls up** with a small punch on the score plate.
7. Subtle camera/HUD shake (very small).

**MISS:**
- Small water splash at the click point + ripple ring, a quick "MISS" text (small, grey/white,
  fades in < 0.6 s), tiny shake of that text only. No penalty, no slowdown, no screen-wide flash.

Total hit sequence ≤ ~1.2 s and the player can click again immediately.

---

## 8. Screen 2 — Level Complete

Triggered by either ending; same screen, content adapts.

Sequence (use a DOTween `Sequence` or Timeline, staggered, all eased):
1. Gameplay dims/blurs slightly behind; panel slides/scales in with overshoot.
2. **"LEVEL COMPLETE"** title slams in (scale 1.4 → 1.0, EaseOutBack) + confetti/streamer particles
   (sporty colours, not childish).
3. **Result**: flips achieved, e.g. **2 / 2** (all slots lit) or **1 / 2** (one lit, one empty).
4. **Score summary** with lines that count up one after another:
   - Flips: `2 × 100 = 200`
   - Time bonus: `12 s × 10 = 120` (shows **0** with a "Time's up" note if the timer ran out)
   - **Total** counts up last, biggest, gold.
5. **Level path 1–5**: 5 nodes connected by a line — L1 done (check, lime), **L2 highlighted as next**
   (pulsing glow), L3–5 locked (lock icon, dim).
6. **Next level info** card: "LEVEL 2 · 3 FLIPS · 30 SEC" + hint "Target is faster and smaller!"
   (pull from `LevelConfig` for level 2).
7. **"GET READY" → 3 · 2 · 1** countdown animation at the end (each number punches in/out). It does
   **not** start Level 2. After it, show "PRESS SPACE TO PLAY AGAIN".

Space restarts Level 1 at any point after the panel has finished entering.

---

## 9. Animation quality rules

- **Nothing linear.** Use `OutBack`, `OutCubic`, `OutQuint`, `InOutSine`, `OutElastic` (sparingly).
- Apply anticipation (small wind-up), overshoot, and follow-through on every major element.
- Stagger groups (0.05–0.1 s between items).
- Reusable: put common tweens in a small `UIAnim` helper (PopIn, PunchScale, CountUp, FadeSlide) and
  reuse them across both screens.
- Kill/complete tweens on reset; use `SetLink(gameObject)` to avoid leaks.

---

## 10. Project structure

```
Assets/
  _Project/
    Scenes/Main.unity
    Scripts/
      Core/GameManager.cs, GameState.cs, LevelConfig.cs
      Gameplay/TargetMover.cs, ClickInput.cs, HitDetector.cs
      UI/HUDController.cs, FlipSlots.cs, TimerView.cs, ScoreView.cs,
         LevelCompleteView.cs, LevelPathView.cs, FloatingText.cs, UIAnim.cs
      FX/FXController.cs (splash, ripple, confetti spawns; pooled)
      Audio/SfxHooks.cs (empty hooks / placeholder clips)
    Prefabs/ Target, FlipSlot, FloatingText, Ripple, Splash, LevelNode
    Shaders/ Water.shadergraph (+ optional TargetShine)
    Materials/ Sprites/ Fonts/ Data/Levels/Level1..5.asset
```

Code rules:
- Events instead of tight coupling (`OnHit`, `OnMiss`, `OnTimerTick`, `OnLevelEnd(bool byFlips)`).
- No `FindObjectOfType` in `Update`; serialize references.
- Pool particles/popups. Target 60 fps in WebGL.
- Use the **new Input System** or legacy Input consistently (legacy is fine and simpler for WebGL).
- Clean, named hierarchy: `--- GAME ---`, `--- UI ---`, `--- FX ---` groups.

---

## 11. WebGL build & hosting

- Player Settings: default canvas **1920×1080**, Run In Background on.
- Publishing Settings: **Compression Format = Disabled** *or* **Decompression Fallback = on**
  (required for GitHub Pages; harmless elsewhere).
- Build to `Builds/WebGL` (add `Builds/` to `.gitignore` unless hosting via GitHub Pages from a separate repo/branch).
- Hosting options (user does the upload/login steps — do not handle their credentials):
  1. **Unity Play** (recommended) — WebGL Publisher package or upload zipped build.
  2. **itch.io** — Kind = HTML, upload zip, "played in browser", viewport 1920×1080, fullscreen button on.
  3. **GitHub Pages** — push build folder, enable Pages.
- Verify the live link in a Chrome **incognito** window: Space → play → hit/miss → Level Complete →
  Space replay.

---

## 12. Build order (do one step, commit, then continue)

1. Create Unity 6 project (URP 2D), `.gitignore`, install TextMeshPro essentials + DOTween (free).
   Commit.
2. `LevelConfig` assets, `GameManager` state machine, timer, scoring, Space/click input — plain
   placeholder visuals. Verify full flow works. Commit.
3. Water (scrolling version first) + bullseye target + natural movement + hit/miss detection. Commit.
4. HUD layout with correct anchors and fonts: level, flip slots, score, timer + warning state. Commit.
5. Hit and miss feedback (particles, popups, slot fill, score roll-up, shake). Commit.
6. Level Complete screen with both endings, count-ups, level path, next level card, GET READY
   countdown, replay. Commit.
7. Polish pass: easing, timings, colours, logo, readability check at 50% zoom (simulates distance).
   Commit.
8. Bonus (only if 1–7 are polished): Shader Graph water with landing ripples/caustics, streak/combo
   effect for back-to-back hits, SFX hooks with placeholder timing. Commit.
9. WebGL build, test locally, help user host it, test incognito.
10. Write `NOTES.md` (see §14).

After each step, tell the user what to look at in Play mode.

---

## 13. Acceptance checklist

- [ ] Space starts Level 1; Space replays from Level Complete; flow works in Game view **and** WebGL.
- [ ] A first-time viewer can tell **where to aim** and **how many flips are left** within 3 seconds.
- [ ] Target is the highest-contrast object, never blends into water, never goes under the HUD.
- [ ] Water visibly moves (waves/ripples/light), target drift feels natural (no straight-line ping-pong).
- [ ] HUD shows exactly 5 elements: target, LEVEL 1/5, flip slots, score, timer.
- [ ] Timer turns warning colour + pulses each second in the last 10 s.
- [ ] Hit: splash + "+100" + slot fills + score rolls up — feels like a goal celebration, done in ~1 s.
- [ ] Miss: short splash + "MISS", no penalty, no slowdown.
- [ ] 2 hits → Level Complete with correct time bonus (10 × seconds left).
- [ ] Timer 0 → Level Complete with flips shown (e.g. 1/2) and time bonus 0.
- [ ] Level path: L1 done, L2 highlighted, L3–5 locked. Next level card shows L2: 3 flips, 30 s, faster/smaller hint.
- [ ] GET READY / 3-2-1 animation plays at the end.
- [ ] No linear tweens on UI; overshoot/anticipation present.
- [ ] Canvas Scaler 1920×1080, all HUD anchored correctly; clean hierarchy and prefabs.
- [ ] No paid/kit assets, no downloaded art, free fonts listed.
- [ ] Repo has no `Library/`, has a normal commit history, project opens cleanly.
- [ ] Live WebGL link plays in desktop Chrome incognito, no login.

---

## 14. NOTES.md (user pastes this at the end of the submission PDF)

Draft for the user to edit (half a page):
- **Design idea**: arena/scoreboard sporty look; why the bullseye, colours, and HUD placement
  (centre kept clear for the bottle, read from the long side at 1 m).
- **Style choices**: palette roles, fonts used (names + Google Fonts), animation language
  (punchy eases, overshoot, stadium-style celebration).
- **Tools**: Unity version, DOTween, Shader Graph, TMP, Particle System.
- **AI usage**: honest list of what Claude/other AI helped with (e.g. C# scripts, shader setup,
  this notes draft) and what the user designed/tuned themselves.

---

## 15. Things the user does themselves (Claude: remind them, don't do these)

- Sign in to Unity Play / itch.io / GitHub and upload/publish.
- Record the **1080p, 1–2 min** screen recording showing: target moving, correct flips, a miss,
  and Level Complete for **both** endings. Upload to Google Drive (anyone with link) or YouTube (unlisted).
- Fill the submission table (name, contact, GitHub link, live link, Unity version), export as
  `FlipStrike_YourName.pdf`, and submit via the Google Form in the task PDF.
- Open every link in an incognito window before submitting.
