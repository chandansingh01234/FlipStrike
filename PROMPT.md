You are a senior Unity game developer and motion designer. Build **Flip Strike**, a bottle-flip target game, in **Unity 6 (URP 2D)** for **WebGL at 1920×1080**. Follow `FlipStrike_Claude_Instructions.md` (or `CLAUDE.md`) in this folder. That file is the full spec. If this prompt and the spec disagree, the spec wins.

**Context:** This is a job-application task with a 3–5 hour budget. The screen lies flat like a table, and players flip a real water bottle onto it, aiming for a moving target. The mouse stands in for the bottle:
- Left-click on the target = hit
- Left-click on the water = miss
- Space = start the level, or play again

**Build only these two screens:**
1. **Level 1 gameplay.** It shows animated water and one large, slow-moving bullseye target. The HUD has exactly these elements: LEVEL 1/5, big flip slots (0/2), score, and a 30-second timer that pulses in a warning colour for the last 10 seconds.
   - **Hit:** a celebration like a goal being scored. Play a splash, a "+100" popup, fill a flip slot and roll the score up.
   - **Miss:** a short splash with "MISS". No penalty.
2. **Level Complete.** It must work for both endings: 2 hits, or the timer reaching 0. Show:
   - the title animation
   - the flips achieved
   - a score count-up with the time bonus (10 × seconds left, or 0 if time ran out)
   - a path through Levels 1–5: Level 1 done, Level 2 next, Levels 3–5 locked
   - the Level 2 info: 3 flips, 30 seconds, a faster and smaller target
   - a GET READY 3-2-1 countdown, then "Press Space to play again"

**Non-negotiables:**
- **Clarity:** a first-time player must see where to aim and how many flips are left within 3 seconds. Keep the centre clear for the bottle, put the HUD on the edges, and use large, high-contrast text.
- **Style:** sporty, bright and competitive, like an arena scoreboard. Never childish.
- **Motion:** no linear easing. Use anticipation, overshoot and follow-through. Build all animation in Unity with DOTween (free), Animator, Shader Graph, Particle System and TextMeshPro.
- **Assets:** create all art yourself (procedural shapes, Shader Graph, TMP, and the logo). Don't use paid assets, ready-made kits or downloaded art. Use free Google Fonts only.
- **Code:** clean, event-driven code with a `LevelConfig` ScriptableObject, prefabs and a correctly anchored Canvas Scaler at 1920×1080. It must run at 60 fps in WebGL.
- **Git:** set up a public-repo-ready project with a Unity `.gitignore` that excludes `Library/`. Make small commits after each step.
- **Notes:** keep a log in `NOTES.md`: design idea, fonts, Unity version, and **every place AI was used**.

**How to work:**
- Follow the spec's build order one step at a time. After each step, commit and tell me what to check in Play mode.
- Before you call a step done, run the spec's acceptance checklist.
- Do the bonus items (Shader Graph ripples, a streak effect for back-to-back hits, SFX hooks) only after everything required is polished.
- At the end, make the WebGL build. Set Compression to Disabled or turn on Decompression Fallback.
- Give me step-by-step instructions for hosting on Unity Play or itch.io, recording the 1080p video, and submitting. I'll do the logins and uploads myself.

**Start now with Step 1:**
1. Confirm the Unity version.
2. Set up the project, the `.gitignore`, TextMeshPro and DOTween.
3. Show me the folder structure.
