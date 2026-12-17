using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike.EditorTools
{
    /// <summary>
    /// Editor helpers that create the level data, bake simple procedural sprites and (re)build the
    /// Main scene hierarchy. Menu: Flip Strike/...
    /// </summary>
    public static class FlipStrikeSetup
    {
        private const string Root = "Assets/_Project";
        private const string LevelsDir = Root + "/Data/Levels";
        private const string SpritesDir = Root + "/Sprites";
        private const string ScenePath = Root + "/Scenes/Main.unity";

        // ---------------------------------------------------------------- levels

        [MenuItem("Flip Strike/1. Create Level Assets")]
        public static void CreateLevelAssets()
        {
            Directory.CreateDirectory(LevelsDir);
            //               level flips time  speed diameter speedLabel     sizeLabel       hint
            MakeLevel(1, 2, 30f, 1.2f, 320f, "Slow",        "Large",        "Land it on the target!");
            MakeLevel(2, 3, 30f, 1.9f, 280f, "Medium",      "Medium-large", "Target is faster and smaller!");
            MakeLevel(3, 4, 30f, 2.6f, 240f, "Medium-fast", "Medium",       "Faster again - stay sharp!");
            MakeLevel(4, 5, 30f, 3.4f, 200f, "Fast",        "Medium-small", "Fast and small - time your flip!");
            MakeLevel(5, 6, 30f, 4.3f, 160f, "Very fast",   "Small",        "Final level - pure precision!");
            AssetDatabase.SaveAssets();
        }

        private static void MakeLevel(int n, int flips, float time, float speed, float diameter,
                                      string speedLabel, string sizeLabel, string hint)
        {
            string path = $"{LevelsDir}/Level{n}.asset";
            var lc = AssetDatabase.LoadAssetAtPath<LevelConfig>(path);
            if (lc == null)
            {
                lc = ScriptableObject.CreateInstance<LevelConfig>();
                AssetDatabase.CreateAsset(lc, path);
            }
            lc.levelNumber = n;
            lc.flipsNeeded = flips;
            lc.timeLimit = time;
            lc.targetSpeed = speed;
            lc.targetDiameter = diameter;
            lc.speedLabel = speedLabel;
            lc.sizeLabel = sizeLabel;
            lc.hintText = hint;
            EditorUtility.SetDirty(lc);
        }

        private static LevelConfig[] LoadLevels()
        {
            var list = new LevelConfig[5];
            for (int i = 0; i < 5; i++)
                list[i] = AssetDatabase.LoadAssetAtPath<LevelConfig>($"{LevelsDir}/Level{i + 1}.asset");
            return list;
        }

        // ---------------------------------------------------------------- sprites

        [MenuItem("Flip Strike/2. Bake Base Sprites")]
        public static void BakeBaseSprites()
        {
            Directory.CreateDirectory(SpritesDir);
            BakeSprite("Circle", 512, (x, y, s) => DiscAlpha(x, y, s, 0.5f));
            BakeSprite("Square", 16, (x, y, s) => 1f);
            BakeSprite("SoftCircle", 256, SoftAlpha);
            BakeSprite("Ring", 512, (x, y, s) => Mathf.Clamp01(DiscAlpha(x, y, s, 0.5f) - DiscAlpha(x, y, s, 0.465f)));
            AssetDatabase.Refresh();
        }

        /// <summary>Soft radial falloff (smoothstep) for shadows and glows.</summary>
        private static float SoftAlpha(int x, int y, int size)
        {
            float c = (size - 1) * 0.5f;
            float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (size * 0.5f);
            float a = Mathf.Clamp01(1f - d);
            return a * a * (3f - 2f * a);
        }

        /// <summary>Anti-aliased disc: radius as a fraction of the texture size.</summary>
        private static float DiscAlpha(int x, int y, int size, float radiusFrac)
        {
            float c = (size - 1) * 0.5f;
            float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
            float r = size * radiusFrac - 1f;
            return Mathf.Clamp01(r - d + 0.5f);
        }

        private delegate float AlphaFn(int x, int y, int size);

        private static void BakeSprite(string name, int size, AlphaFn alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                px[y * size + x] = new Color32(255, 255, 255, (byte)(alpha(x, y, size) * 255f));
            tex.SetPixels32(px);
            string path = $"{SpritesDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = size; // sprite is exactly 1 world unit wide
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
        }

        private static Sprite LoadSprite(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{name}.png");

        // ---------------------------------------------------------------- scene

        [MenuItem("Flip Strike/3. Rebuild Main Scene")]
        public static void RebuildMainScene()
        {
            CreateLevelAssets();
            if (LoadSprite("Circle") == null || LoadSprite("Ring") == null || LoadSprite("SoftCircle") == null)
                BakeBaseSprites();

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var go in scene.GetRootGameObjects())
                if (go.GetComponent<Camera>() == null && go.name != "Global Light 2D")
                    Object.DestroyImmediate(go);

            // Camera: 1 world unit = 100 px at 1920x1080.
            var cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#0A3D91");

            var gameGroup = new GameObject("--- GAME ---");
            var uiGroup = new GameObject("--- UI ---");
            var fxGroup = new GameObject("--- FX ---");

            // Game systems
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.transform.SetParent(gameGroup.transform);
            var levels = LoadLevels();
            var so = new SerializedObject(gm);
            var arr = so.FindProperty("levels");
            arr.arraySize = levels.Length;
            for (int i = 0; i < levels.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            // Water: animated shader on a quad that overfills 1920x1080 (no edge on other aspects).
            var water = NewSprite("Water", gameGroup.transform, LoadSprite("Square"), Color.white, -10);
            water.transform.localScale = new Vector3(30f, 16f, 1);
            water.sharedMaterial = WaterMaterial();

            // Target: bold bullseye built from flat circles (own art), with shadow, shine and pulse.
            var target = new GameObject("Target");
            target.transform.SetParent(gameGroup.transform);
            var mover = target.AddComponent<TargetMover>();
            var circle = LoadSprite("Circle");
            var soft = LoadSprite("SoftCircle");
            var ringSprite = LoadSprite("Ring");
            var orange = Hex("#FF4A1C");
            var navy = Hex("#0B1020");

            var shadow = NewSprite("Shadow", target.transform, soft, new Color(0.02f, 0.05f, 0.15f, 0.55f), -6);
            shadow.transform.localPosition = new Vector3(0.05f, -0.07f, 0);
            shadow.transform.localScale = Vector3.one * 1.3f;

            var pulse = new GameObject("Pulse").AddComponent<TargetPulse>();
            pulse.transform.SetParent(target.transform, false);
            var pulseA = NewSprite("PulseRing_A", pulse.transform, ringSprite, Color.white, -4);
            var pulseB = NewSprite("PulseRing_B", pulse.transform, ringSprite, Color.white, -4);
            SetArray(pulse, "rings", pulseA, pulseB);

            var visual = new GameObject("Visual").transform;
            visual.SetParent(target.transform, false);
            Ring(visual, "Outline", circle, navy, 1.00f, 0);
            Ring(visual, "Ring_1", circle, orange, 0.93f, 1);
            Ring(visual, "Ring_2", circle, Color.white, 0.74f, 2);
            Ring(visual, "Ring_3", circle, orange, 0.55f, 3);
            Ring(visual, "Ring_4", circle, Color.white, 0.36f, 4);
            Ring(visual, "Bull", circle, orange, 0.18f, 5);
            var shine = NewSprite("Shine", visual, soft, new Color(1f, 1f, 1f, 0.22f), 6);
            shine.transform.localPosition = new Vector3(-0.16f, 0.18f, 0);
            shine.transform.localScale = new Vector3(0.55f, 0.4f, 1);
            Set(mover, "visual", visual);

            // Water ripples (ambient + target wake; hits/misses use it in Step 5)
            var ripples = new GameObject("WaterRipples").AddComponent<WaterRipples>();
            ripples.transform.SetParent(fxGroup.transform);
            Set(ripples, "target", mover);

            var targetCtl = target.AddComponent<TargetController>();
            Set(targetCtl, "game", gm);
            Set(targetCtl, "mover", mover);

            var input = new GameObject("Input");
            input.transform.SetParent(gameGroup.transform);
            var hit = input.AddComponent<HitDetector>();
            Set(hit, "target", mover);
            var click = input.AddComponent<ClickInput>();
            Set(click, "game", gm);
            Set(click, "hitDetector", hit);
            Set(click, "worldCamera", cam);

            // UI
            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(uiGroup.transform);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var hudGo = NewRect("HUD", canvasGo.transform);
            Stretch(hudGo);
            var levelText = NewText("LevelText", hudGo, "LEVEL 1 / 5", 56, new Vector2(0, 1), new Vector2(40, -30), TextAlignmentOptions.TopLeft);
            var timerText = NewText("TimerText", hudGo, "30", 96, new Vector2(0.5f, 1), new Vector2(0, -20), TextAlignmentOptions.Top);
            var scoreText = NewText("ScoreText", hudGo, "0", 72, new Vector2(1, 1), new Vector2(-40, -30), TextAlignmentOptions.TopRight);
            var flipsText = NewText("FlipsText", hudGo, "FLIPS 0 / 2", 64, new Vector2(0.5f, 0), new Vector2(0, 40), TextAlignmentOptions.Bottom);
            var ready = NewText("ReadyPrompt", hudGo, "FLIP STRIKE\n<size=60%>PRESS SPACE TO START</size>", 110, new Vector2(0.5f, 0.5f), Vector2.zero, TextAlignmentOptions.Center);
            ready.rectTransform.sizeDelta = new Vector2(1600, 400);

            var hud = hudGo.gameObject.AddComponent<HUDController>();
            Set(hud, "game", gm);
            Set(hud, "levelText", levelText);
            Set(hud, "timerText", timerText);
            Set(hud, "scoreText", scoreText);
            Set(hud, "flipsText", flipsText);
            Set(hud, "readyPrompt", ready.gameObject);

            var lcGo = NewRect("LevelComplete", canvasGo.transform);
            Stretch(lcGo);
            var panel = NewRect("Panel", lcGo);
            Stretch(panel);
            var img = panel.gameObject.AddComponent<Image>();
            img.color = new Color(0.043f, 0.063f, 0.125f, 0.85f);
            var body = NewText("Body", panel, "", 48, new Vector2(0.5f, 0.5f), Vector2.zero, TextAlignmentOptions.Center);
            body.rectTransform.sizeDelta = new Vector2(1600, 1000);
            var lcView = lcGo.gameObject.AddComponent<LevelCompleteView>();
            Set(lcView, "game", gm);
            Set(lcView, "root", panel.gameObject);
            Set(lcView, "bodyText", body);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Flip Strike: Main scene rebuilt.");
        }

        // ---------------------------------------------------------------- helpers

        private static SpriteRenderer NewSprite(string name, Transform parent, Sprite sprite, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        private static void Ring(Transform parent, string name, Sprite sprite, Color color, float scale, int order)
        {
            NewSprite(name, parent, sprite, color, order).transform.localScale = Vector3.one * scale;
        }

        private static Material WaterMaterial()
        {
            const string path = Root + "/Materials/Water.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Directory.CreateDirectory(Root + "/Materials");
                mat = new Material(Shader.Find("FlipStrike/Water"));
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }

        private static void SetArray(Object target, string field, params Object[] values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static TextMeshProUGUI NewText(string name, Transform parent, string text, float size,
                                               Vector2 anchor, Vector2 pos, TextAlignmentOptions align)
        {
            var rt = NewRect(name, parent);
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(900, 200);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.fontStyle = FontStyles.Bold;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            return t;
        }

        private static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"Field '{field}' not found on {target.GetType().Name}"); return; }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}
