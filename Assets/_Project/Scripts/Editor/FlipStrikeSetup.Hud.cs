using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace FlipStrike.EditorTools
{
    /// <summary>HUD assets (fonts, plate/ring/bottle sprites, FlipSlot prefab) and HUD layout.</summary>
    public static partial class FlipStrikeSetup
    {
        private const string FontsDir = Root + "/Fonts";
        private const string PrefabsDir = Root + "/Prefabs";

        // Palette (see CLAUDE.md section 6)
        private static readonly Color Navy = new Color(0.043f, 0.063f, 0.125f);       // #0B1020
        private static readonly Color Lime = new Color(0.776f, 1f, 0.239f);           // #C6FF3D
        private static readonly Color PlateEdgeColor = new Color(0.25f, 0.63f, 1f, 0.95f);   // glowing blue edge
        private static readonly Color Gold = new Color(1f, 0.788f, 0.235f);           // #FFC93C
        private static readonly Color OrangeC = new Color(1f, 0.29f, 0.11f);          // #FF4A1C

        private static TMP_FontAsset s_Display;   // Bebas Neue: numbers, titles
        private static TMP_FontAsset s_Label;     // Barlow Condensed Bold: labels
        private static TMP_FontAsset s_LabelSemi; // Barlow Condensed SemiBold: small labels
        private static Material s_DisplayShadow;
        private static Material s_LabelShadow;

        // ---------------------------------------------------------------- fonts

        [MenuItem("Flip Strike/4. Create Font Assets")]
        public static void CreateFontAssets()
        {
            s_Display = MakeFont("BebasNeue-Regular", "Bebas Neue SDF");
            s_Label = MakeFont("BarlowCondensed-Bold", "Barlow Condensed Bold SDF");
            s_LabelSemi = MakeFont("BarlowCondensed-SemiBold", "Barlow Condensed SemiBold SDF");
            s_DisplayShadow = MakeShadowMaterial(s_Display, "Bebas Neue SDF - Shadow");
            s_LabelShadow = MakeShadowMaterial(s_Label, "Barlow Condensed Bold SDF - Shadow");
            AssetDatabase.SaveAssets();
        }

        private static TMP_FontAsset MakeFont(string ttf, string assetName)
        {
            string path = $"{FontsDir}/{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null) return existing;

            var font = AssetDatabase.LoadAssetAtPath<Font>($"{FontsDir}/{ttf}.ttf");
            var fa = TMP_FontAsset.CreateFontAsset(font, 96, 10, GlyphRenderMode.SDFAA, 1024, 1024,
                                                   AtlasPopulationMode.Dynamic, true);
            fa.name = assetName;
            AssetDatabase.CreateAsset(fa, path);
            fa.atlasTextures[0].name = assetName + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = assetName + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);

            // Pre-bake printable ASCII so nothing is generated at runtime in WebGL.
            var chars = new System.Text.StringBuilder();
            for (char c = ' '; c <= '~'; c++) chars.Append(c);
            chars.Append("×·–—");
            fa.TryAddCharacters(chars.ToString());
            EditorUtility.SetDirty(fa);
            return fa;
        }

        private static Material MakeShadowMaterial(TMP_FontAsset fa, string name)
        {
            string path = $"{FontsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(fa.material) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.EnableKeyword("UNDERLAY_ON");
            mat.SetColor("_UnderlayColor", new Color(0.02f, 0.05f, 0.15f, 0.75f));
            mat.SetFloat("_UnderlayOffsetX", 0.5f);
            mat.SetFloat("_UnderlayOffsetY", -0.7f);
            mat.SetFloat("_UnderlayDilate", 0.2f);
            mat.SetFloat("_UnderlaySoftness", 0.35f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ---------------------------------------------------------------- sprites

        [MenuItem("Flip Strike/5. Bake HUD Sprites")]
        public static void BakeHudSprites()
        {
            Directory.CreateDirectory(SpritesDir);
            BakeSprite("RingThick", 512, (x, y, s) => Mathf.Clamp01(DiscAlpha(x, y, s, 0.5f) - DiscAlpha(x, y, s, 0.40f)));
            BakeSprite("Bottle", 256, BottleAlpha);
            BakeRectSprite("Plate", 256, 128, PlateAlpha, new Vector4(60, 0, 60, 0));
            AssetDatabase.Refresh();
        }

        /// <summary>Italic parallelogram: leans right like broadcast graphics. 40 px slant.</summary>
        private static float PlateAlpha(int x, int y, int w, int h)
        {
            const float slant = 40f;
            float t = y / (float)(h - 1);
            float left = slant * t;              // bottom-left at 0, top-left at slant
            float right = (w - 1) - slant * (1f - t);
            float k = 1f / Mathf.Sqrt(1f + (slant / h) * (slant / h)); // edge-distance correction
            float a = Mathf.Clamp01((x - left) * k + 0.5f) * Mathf.Clamp01((right - x) * k + 0.5f);
            return a;
        }

        /// <summary>Simple water-bottle silhouette from rounded boxes (signed distance, anti-aliased).</summary>
        private static float BottleAlpha(int x, int y, int size)
        {
            Vector2 p = new Vector2(x / (float)(size - 1), y / (float)(size - 1));
            float d = RoundBox(p, new Vector2(0.5f, 0.38f), new Vector2(0.17f, 0.30f), 0.08f);   // body
            d = Mathf.Min(d, RoundBox(p, new Vector2(0.5f, 0.66f), new Vector2(0.125f, 0.07f), 0.07f)); // shoulder
            d = Mathf.Min(d, RoundBox(p, new Vector2(0.5f, 0.77f), new Vector2(0.07f, 0.06f), 0.01f));  // neck
            d = Mathf.Min(d, RoundBox(p, new Vector2(0.5f, 0.875f), new Vector2(0.09f, 0.045f), 0.02f)); // cap
            // label groove across the body
            float groove = Mathf.Abs(p.y - 0.47f) - 0.012f;
            d = Mathf.Max(d, -groove);
            return Mathf.Clamp01(0.5f - d * size);
        }

        private static float RoundBox(Vector2 p, Vector2 c, Vector2 half, float r)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - c.x), Mathf.Abs(p.y - c.y)) - half + new Vector2(r, r);
            Vector2 qm = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
            return qm.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
        }

        private delegate float RectAlphaFn(int x, int y, int w, int h);

        private static void BakeRectSprite(string name, int w, int h, RectAlphaFn alpha, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = new Color32(255, 255, 255, (byte)(alpha(x, y, w, h) * 255f));
            tex.SetPixels32(px);
            string path = $"{SpritesDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100;
            imp.spriteBorder = border;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
        }

        // ---------------------------------------------------------------- prefab

        private static FlipSlot MakeFlipSlotPrefab()
        {
            Directory.CreateDirectory(PrefabsDir);
            var root = new GameObject("FlipSlot", typeof(RectTransform));
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(108, 108);
            var slot = root.AddComponent<FlipSlot>();

            var glow = Img(rt, "Glow", LoadSprite("SoftCircle"), new Color(Lime.r, Lime.g, Lime.b, 0f));
            glow.rectTransform.sizeDelta = new Vector2(170, 170);
            Stretchy(Img(rt, "Socket", LoadSprite("Circle"), new Color(1, 1, 1, 0.08f)).rectTransform, 0);
            Stretchy(Img(rt, "Outline", LoadSprite("Ring"), new Color(1, 1, 1, 0.6f)).rectTransform, 0);
            var empty = Img(rt, "EmptyIcon", LoadSprite("Bottle"), new Color(1, 1, 1, 0.28f));
            empty.rectTransform.sizeDelta = new Vector2(70, 70);

            var fill = Img(rt, "Fill", LoadSprite("Circle"), Lime);
            Stretchy(fill.rectTransform, 5);
            var icon = Img(fill.rectTransform, "Icon", LoadSprite("Bottle"), Navy);
            icon.rectTransform.sizeDelta = new Vector2(66, 66);
            fill.rectTransform.localScale = Vector3.zero;

            Set(slot, "fill", fill.rectTransform);
            Set(slot, "emptyIcon", empty);
            Set(slot, "glow", glow);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/FlipSlot.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<FlipSlot>();
        }

        // ---------------------------------------------------------------- HUD layout

        private static void EnsureHudAssets()
        {
            CreateFontAssets();
            if (LoadSprite("Plate") == null || LoadSprite("RingThick") == null || LoadSprite("Bottle") == null)
                BakeHudSprites();
        }

        private static void BuildHud(Transform canvas, GameManager gm)
        {
            EnsureHudAssets();
            var slotPrefab = MakeFlipSlotPrefab();
            var plateSprite = LoadSprite("Plate");
            var plateColor = new Color(Navy.r, Navy.g, Navy.b, 0.86f);

            var hud = NewRect("HUD", canvas);
            Stretch(hud);

            // --- LEVEL 1 / 5 (top-left)
            var lvl = Anchored(NewRect("LevelPlate", hud), new Vector2(0, 1), new Vector2(36, -24), new Vector2(330, 136));
            Stretchy(Sliced(lvl, "Plate", plateSprite, plateColor).rectTransform, 0);
            GlossPlate(lvl, PlateEdgeColor);
            AccentChips(lvl, new Vector2(30, -18));
            Txt(lvl, "Label", "LEVEL", s_LabelSemi, 34, new Color(1, 1, 1, 0.72f), TextAlignmentOptions.Left,
                new Vector2(0, 1), new Vector2(82, -14), new Vector2(220, 40), spacing: 10);
            var levelValue = Txt(lvl, "Value", "1 / 5", s_Display, 100, Color.white, TextAlignmentOptions.Left,
                new Vector2(0, 1), new Vector2(76, -44), new Vector2(240, 92));

            // --- SCORE (top-right)
            var sc = Anchored(NewRect("ScorePlate", hud), new Vector2(1, 1), new Vector2(-36, -24), new Vector2(380, 136));
            Stretchy(Sliced(sc, "Plate", plateSprite, plateColor).rectTransform, 0);
            GlossPlate(sc, PlateEdgeColor);
            Txt(sc, "Label", "SCORE", s_LabelSemi, 34, new Color(1, 1, 1, 0.72f), TextAlignmentOptions.Right,
                new Vector2(1, 1), new Vector2(-66, -14), new Vector2(260, 40), spacing: 10);
            var scoreValue = Txt(sc, "Value", "0", s_Display, 100, Gold, TextAlignmentOptions.Right,
                new Vector2(1, 1), new Vector2(-58, -44), new Vector2(300, 92));
            var scoreView = sc.gameObject.AddComponent<ScoreView>();
            Set(scoreView, "number", scoreValue);
            Set(scoreView, "plate", sc);

            // --- TIMER (top-centre): ring drains clockwise
            var timerRoot = Anchored(NewRect("Timer", hud), new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(184, 184));
            var badge = NewRect("Badge", timerRoot);
            Stretch(badge);
            Stretchy(Img(badge, "Disc", LoadSprite("Circle"), new Color(Navy.r, Navy.g, Navy.b, 0.92f)).rectTransform, 0);
            Stretchy(Img(badge, "Track", LoadSprite("RingThick"), new Color(1, 1, 1, 0.14f)).rectTransform, 10);
            var ringFill = Img(badge, "RingFill", LoadSprite("RingThick"), Lime);
            Stretchy(ringFill.rectTransform, 10);
            ringFill.type = Image.Type.Filled;
            ringFill.fillMethod = Image.FillMethod.Radial360;
            ringFill.fillOrigin = (int)Image.Origin360.Top;
            ringFill.fillClockwise = false; // drains clockwise from the top
            var ringFlash = Img(badge, "RingFlash", LoadSprite("RingThick"), new Color(1, 1, 1, 0));
            Stretchy(ringFlash.rectTransform, 2);
            var timerNum = Txt(badge, "Seconds", "30", s_Display, 108, Color.white, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0, -4), new Vector2(170, 130));
            var timerView = timerRoot.gameObject.AddComponent<TimerView>();
            Set(timerView, "number", timerNum);
            Set(timerView, "ringFill", ringFill);
            Set(timerView, "ringFlash", ringFlash);
            Set(timerView, "badge", badge);

            // --- FLIPS (bottom-centre): the most important element, biggest
            var fp = Anchored(NewRect("FlipsPlate", hud), new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(560, 144));
            // Plate background ignores layout; label, slots and count sit in a row that sizes the plate,
            // so the same setup grows for 3-6 slots in later levels.
            var fpBg = Sliced(fp, "Plate", plateSprite, plateColor);
            Stretchy(fpBg.rectTransform, 0);
            fpBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            GlossPlate(fp, PlateEdgeColor);
            Txt(fp, "Label", "FLIPS", s_Label, 46, new Color(1, 1, 1, 0.85f), TextAlignmentOptions.Right,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 60), spacing: 6);
            var slots = NewRect("Slots", fp);
            slots.sizeDelta = new Vector2(108 * 2 + 18, 108);
            Row(slots.gameObject, 18, 0);
            slots.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var count = Txt(fp, "Count", "0/2", s_Display, 100, Color.white, TextAlignmentOptions.Left,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(130, 110));
            Row(fp.gameObject, 26, 78);
            fp.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var flipSlots = fp.gameObject.AddComponent<FlipSlots>();
            Set(flipSlots, "slotPrefab", slotPrefab);
            Set(flipSlots, "container", slots);
            Set(flipSlots, "countText", count);

            // --- Ready state (not a menu: just the pre-start state of this screen)
            var ready = NewRect("ReadyPrompt", hud);
            Stretch(ready);
            var readyGroup = ready.gameObject.AddComponent<CanvasGroup>();
            readyGroup.blocksRaycasts = false;
            var logo = Anchored(NewRect("Logo", ready), new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(1400, 230));
            logo.gameObject.AddComponent<CanvasGroup>();
            var title = Txt(logo, "Title", "FLIP <color=#FF4A1C>STRIKE</color>", s_Display, 210, Color.white,
                TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 230));
            title.fontStyle = FontStyles.Italic;
            title.fontSharedMaterial = s_DisplayShadow;
            // Speed stripes trailing the logo (motion to the right, like the italic lean).
            var stripes = new RectTransform[3];
            float[] widths = { 300, 220, 150 };
            Color[] cols = { Lime, new Color(Lime.r, Lime.g, Lime.b, 0.55f), OrangeC };
            for (int i = 0; i < 3; i++)
            {
                var st = Anchored(NewRect($"Stripe_{i + 1}", ready), new Vector2(0.5f, 0.5f),
                                  new Vector2(-420 - widths[i] * 0.5f + i * 18, 292 - i * 40), new Vector2(widths[i], 16));
                st.pivot = new Vector2(0.5f, 0.5f);
                var img = Sliced(st, "Plate", plateSprite, cols[i]);
                Stretchy(img.rectTransform, 0);
                img.pixelsPerUnitMultiplier = 6f;
                stripes[i] = st;
            }
            var pressPlate = Anchored(NewRect("PressPlate", ready), new Vector2(0.5f, 0.5f), new Vector2(0, 92), new Vector2(620, 92));
            Stretchy(Sliced(pressPlate, "Plate", plateSprite, Lime).rectTransform, 0);
            Txt(pressPlate, "Text", "PRESS SPACE TO START", s_Label, 50, Navy, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(600, 80), spacing: 4);
            var readyView = ready.gameObject.AddComponent<ReadyView>();
            Set(readyView, "game", gm);
            Set(readyView, "group", readyGroup);
            Set(readyView, "logo", logo);
            SetArray(readyView, "stripes", stripes);
            Set(readyView, "pressPlate", pressPlate);

            var hudCtl = hud.gameObject.AddComponent<HUDController>();
            Set(hudCtl, "game", gm);
            Set(hudCtl, "levelValue", levelValue);
            Set(hudCtl, "flipSlots", flipSlots);
            Set(hudCtl, "score", scoreView);
            Set(hudCtl, "timer", timerView);
            SetArray(hudCtl, "introBlocks", lvl, timerRoot, sc, fp);
        }

        // ---------------------------------------------------------------- UI helpers

        /// <summary>Two small lime slanted chips: a sporty accent, kept off the numbers.</summary>
        private static void AccentChips(RectTransform parent, Vector2 topLeft)
        {
            var plate = LoadSprite("Plate");
            for (int i = 0; i < 2; i++)
            {
                var chip = Anchored(NewRect($"Chip_{i + 1}", parent), new Vector2(0, 1), topLeft + new Vector2(i * 16, 0), new Vector2(22, 44));
                var img = chip.gameObject.AddComponent<Image>();
                img.sprite = plate;
                img.color = i == 0 ? Lime : new Color(Lime.r, Lime.g, Lime.b, 0.45f);
                img.raycastTarget = false;
            }
        }

        private static void Row(GameObject go, float spacing, int padX)
        {
            var hl = go.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(padX, padX, 0, 0);
            hl.spacing = spacing;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = hl.childControlHeight = false;
            hl.childForceExpandWidth = hl.childForceExpandHeight = false;
        }

        private static RectTransform Anchored(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static void Stretchy(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }

        private static Image Img(RectTransform parent, string name, Sprite sprite, Color color)
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Image Sliced(RectTransform parent, string name, Sprite sprite, Color color)
        {
            var img = Img(parent, name, sprite, color);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            return img;
        }

        private static TextMeshProUGUI Txt(RectTransform parent, string name, string text, TMP_FontAsset font, float size,
                                           Color color, TextAlignmentOptions align, Vector2 anchor, Vector2 pos,
                                           Vector2 sizeDelta, float spacing = 0f)
        {
            var rt = Anchored(NewRect(name, parent), anchor, pos, sizeDelta);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.characterSpacing = spacing;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }
    }
}
