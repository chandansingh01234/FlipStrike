# Flip Strike — Hosting, Recording & Submission Guide

Everything below is done by **you** (logins, uploads, form). The build is already made in `Builds/WebGL`.

---

## 1. Push the project to GitHub (public repo)

The project already has a git history of small commits. `Library/`, `Logs/`, `UserSettings/` and `Builds/` are ignored.

1. Go to https://github.com/new → name it `FlipStrike` → **Public** → don't add a README/.gitignore → **Create repository**.
2. In a terminal inside the `FlipStrike` folder run (replace the URL with yours):

```powershell
git remote add origin https://github.com/chandansingh01234/FlipStrike.git
```

```powershell
git push -u origin main
```

3. Open the repo URL in an **incognito** window to check it's public.

---

## 2. Host the WebGL build (pick one)

### Option A — Unity Play (recommended, fastest)
1. Zip the **contents** of `Builds/WebGL` (the folder with `index.html`, `Build/`, `TemplateData/`).
   - Right-click `Builds/WebGL` → *Compress to ZIP file*.
2. Go to https://play.unity.com → sign in → **Upload** (or *Create* → *Upload a game*).
3. Upload the zip, title **Flip Strike**, add a short description and a thumbnail (a screenshot from the game).
4. Publish → copy the game link.

*(Alternative: in Unity, Package Manager → install **WebGL Publisher**, then menu **Publish → WebGL Project** and follow the prompts.)*

### Option B — itch.io
1. https://itch.io → *Upload new project*.
2. **Kind of project: HTML**. Upload the zip from above, tick **"This file will be played in the browser"**.
3. Embed options: **Viewport 1920 × 1080**, tick **Fullscreen button**. (Optionally "Automatically start on page load".)
4. Visibility: **Public** → Save → copy the page URL.

### Option C — GitHub Pages
Compression is already **Disabled** in Player Settings, so it loads on Pages.
1. Create a second public repo (e.g. `FlipStrike-web`), copy the contents of `Builds/WebGL` into it, push.
2. Repo → Settings → Pages → Source: *Deploy from branch* → `main` / root → Save.
3. Your link: `https://<username>.github.io/FlipStrike-web/`.

**Check:** open the live link in **desktop Chrome, incognito**. Click once on the game, press **Space**, play both endings, press Space to replay.

---

## 3. Screen recording (1080p, 1–2 minutes)

Record the **live WebGL link** in fullscreen (or the Unity Game view at *Flip Strike 1080p*).

- Windows: **Xbox Game Bar** (Win + G → Capture) or **OBS Studio** (free) at 1920×1080, 60 fps.

Suggested script (~90 s):
1. Ready screen — logo animation (3 s), press **Space** (GO!).
2. Let the target drift so the water and movement are visible (5 s).
3. Click the water once → **MISS**.
4. Click the target → hit celebration (+100, slot fills, score rolls).
5. Click the target again → second hit → **Level Complete** (all flips) — wait for the count-up, level path, GET READY 3-2-1, "Press Space".
6. Press **Space** → play again; hit once, then let the timer run out (watch the red last-10-seconds pulse) → **TIME'S UP** → Level Complete with 1/2 and bonus 0.
7. Optional: show a back-to-back **2X STREAK!**

The drawn bottle (spins in, lands upright on a hit, tips over on a miss) makes each "landing" easy to follow in the video - keep it on.

Upload to **Google Drive** (Share → *Anyone with the link* → Viewer) or **YouTube** (*Unlisted*). Check the link in incognito.

---

## 4. Fill in and submit the PDF

1. Make your own copy of the task document (Google Docs or Word).
2. Fill the **Submission details** table:

| Field | Your answer |
|---|---|
| Full name | |
| Phone / email | |
| GitHub project link | https://github.com/... |
| Live hosted link (WebGL) | https://play.unity.com/... or itch.io / GitHub Pages |
| Unity version used | **Unity 6000.4.8f1 (Unity 6.4)** |

3. Add the **screen recording link** (the deliverables list asks for it).
4. Paste your **short notes** at the end — start from `NOTES.md` (Design idea, Style choices, Fonts, AI usage) and rewrite them in your own words, half a page.
5. Export as **`FlipStrike_YourName.pdf`**.
6. Open every link in an **incognito** window one last time.
7. Upload the PDF to the Google Form linked in the task document.

---

## Controls (for anyone testing)
- **Space** — start / play again
- **Left-click on the target** — correct flip · **anywhere else on the water** — miss
- **M** — mute sounds
- **B** — switch the simulated bottle flip on/off (on by default; the real arcade uses a physical bottle)
