using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike.EditorTools
{
    /// <summary>
    /// "Top-down 2.5D" layer: everything stays a flat, straight-down view (the real screen lies like a table),
    /// but depth cues are added - a pool rim frame, a raised floating target with a visible side and a
    /// cast shadow, a crown splash, a simulated bottle flip and glossy glowing HUD plates.
    /// All art is generated here from code.
    /// </summary>
    public static partial class FlipStrikeSetup
    {
        private const float HalfW = 9.6f, HalfH = 5.4f;   // 1920x1080 at 100 px per unit
        private const float RimT = 0.42f;                 // pool deck thickness (42 px)

        // ---------------------------------------------------------------- sprites

        [MenuItem("Flip Strike/Bake 2.5D Sprites")]
        public static void BakePoolSprites()
        {
            Directory.CreateDirectory(SpritesDir);
            BakeColorSprite("BottleColor", 128, 256, BottleColor, new Vector2(0.5f, 0.5f), 190f);
            BakeRectSprite("PlateEdge", 256, 128, (x, y, w, h) =>
                Mathf.Clamp01(SlantAlpha(x, y, w, h, 0f) - SlantAlpha(x, y, w, h, 5f)), new Vector4(60, 0, 60, 0));
            BakeRectSprite("PlateGloss", 256, 128, (x, y, w, h) =>
            {
                float t = Mathf.Clamp01((y / (float)(h - 1) - 0.42f) / 0.58f);
                return SlantAlpha(x, y, w, h, 5f) * t * t;
            }, new Vector4(60, 0, 60, 0));
            AssetDatabase.Refresh();
        }

        /// <summary>Italic parallelogram (same shape as the HUD plate), shrunk by an inset in pixels.</summary>
        private static float SlantAlpha(int x, int y, int w, int h, float inset)
        {
            const float slant = 40f;
            if (y < inset - 0.5f || y > h - 1 - inset + 0.5f) return 0f;
            float t = y / (float)(h - 1);
            float k = 1f / Mathf.Sqrt(1f + (slant / h) * (slant / h));
            float left = slant * t + inset / k;
            float right = (w - 1) - slant * (1f - t) - inset / k;
            float vy = Mathf.Clamp01(y - inset + 0.5f) * Mathf.Clamp01((h - 1 - inset) - y + 0.5f);
            return Mathf.Clamp01((x - left) * k + 0.5f) * Mathf.Clamp01((right - x) * k + 0.5f) * (inset > 0 ? vy : 1f);
        }

        /// <summary>Clear plastic water bottle: blue water inside, cap, highlight stripe and a crisp edge.</summary>
        private static Color BottleColor(int x, int y, int w, int h)
        {
            float px = w - 1;
            var p = new Vector2(x / px, y / px);                                  // width 1, height ~2
            float d = RoundBox(p, new Vector2(0.5f, 0.75f), new Vector2(0.34f, 0.62f), 0.16f);       // body
            d = Mathf.Min(d, RoundBox(p, new Vector2(0.5f, 1.45f), new Vector2(0.26f, 0.12f), 0.14f)); // shoulder
            d = Mathf.Min(d, RoundBox(p, new Vector2(0.5f, 1.62f), new Vector2(0.14f, 0.10f), 0.02f)); // neck
            float cap = RoundBox(p, new Vector2(0.5f, 1.80f), new Vector2(0.19f, 0.11f), 0.04f);
            d = Mathf.Min(d, cap);
            float a = Mathf.Clamp01(0.5f - d * px);
            if (a <= 0f) return Color.clear;

            Color c;
            if (cap <= 0.004f)
                c = p.y < 1.72f ? new Color(0.07f, 0.27f, 0.68f, 1f) : new Color(0.12f, 0.39f, 0.84f, 1f);
            else if (p.y < 1.02f)
                c = Color.Lerp(new Color(0.12f, 0.45f, 0.92f, 0.95f), new Color(0.35f, 0.75f, 1f, 0.92f), p.y);
            else
                c = new Color(0.82f, 0.95f, 1f, 0.6f);
            // waterline
            if (Mathf.Abs(p.y - 1.02f) < 0.02f && cap > 0) c = new Color(0.9f, 0.98f, 1f, 1f);
            // ridges near the base
            if (p.y > 0.2f && p.y < 0.36f && Mathf.Repeat(p.y * 40f, 1f) < 0.25f && cap > 0) c = Color.Lerp(c, Color.white, 0.25f);
            // highlight stripe (light from the top-left)
            if (p.x > 0.24f && p.x < 0.33f && p.y > 0.25f && p.y < 1.45f) c = Color.Lerp(c, Color.white, 0.65f);
            // crisp dark edge so it reads on the water and on the target
            if (d * px > -3f) c = Color.Lerp(c, new Color(0.04f, 0.13f, 0.35f, 1f), 0.85f);
            c.a *= a;
            return c;
        }

        private delegate Color ColorFn(int x, int y, int w, int h);

        private static void BakeColorSprite(string name, int w, int h, ColorFn fn, Vector2 pivot, float ppu)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = fn(x, y, w, h);
            tex.SetPixels(px);
            string path = $"{SpritesDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = ppu;
            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            imp.SetTextureSettings(settings);
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
        }

        // ---------------------------------------------------------------- pool

        /// <summary>Deck around the screen edge with a gold lip and corner caps; water looks set into a pool.</summary>
        private static void BuildPoolRim(Transform parent, Material water)
        {
            var rim = new GameObject("PoolRim").transform;
            rim.SetParent(parent, false);
            var sq = LoadSprite("Square");
            var deck = Hex("#33415F");
            var deckTop = Hex("#4B5C84");
            var lip = Hex("#FFC93C");
            var lipDark = Hex("#C98A00");

            // deck bands
            Bar(rim, "Deck_Top", sq, deck, new Vector2(0, HalfH - RimT * 0.5f), new Vector2(HalfW * 2, RimT), -8);
            Bar(rim, "Deck_Bottom", sq, deck, new Vector2(0, -HalfH + RimT * 0.5f), new Vector2(HalfW * 2, RimT), -8);
            Bar(rim, "Deck_Left", sq, deck, new Vector2(-HalfW + RimT * 0.5f, 0), new Vector2(RimT, HalfH * 2), -8);
            Bar(rim, "Deck_Right", sq, deck, new Vector2(HalfW - RimT * 0.5f, 0), new Vector2(RimT, HalfH * 2), -8);
            // lit top edge of the deck (outer half)
            Bar(rim, "DeckLight_Top", sq, deckTop, new Vector2(0, HalfH - RimT * 0.25f), new Vector2(HalfW * 2, RimT * 0.5f), -8);
            Bar(rim, "DeckLight_Left", sq, deckTop, new Vector2(-HalfW + RimT * 0.25f, 0), new Vector2(RimT * 0.5f, HalfH * 2), -8);

            // gold lip where deck meets water (lit sides brighter, shadow sides darker)
            const float L = 0.07f;
            float ix = HalfW - RimT, iy = HalfH - RimT;
            Bar(rim, "Lip_Top", sq, lipDark, new Vector2(0, iy + L * 0.5f), new Vector2(ix * 2 + L * 2, L), -7);
            Bar(rim, "Lip_Left", sq, lipDark, new Vector2(-ix - L * 0.5f, 0), new Vector2(L, iy * 2 + L * 2), -7);
            Bar(rim, "Lip_Bottom", sq, lip, new Vector2(0, -iy - L * 0.5f), new Vector2(ix * 2 + L * 2, L), -7);
            Bar(rim, "Lip_Right", sq, lip, new Vector2(ix + L * 0.5f, 0), new Vector2(L, iy * 2 + L * 2), -7);
            // thin highlight on the lit lips
            Bar(rim, "LipShine_Bottom", sq, new Color(1, 1, 1, 0.55f), new Vector2(0, -iy - 0.012f), new Vector2(ix * 2, 0.022f), -7);
            Bar(rim, "LipShine_Right", sq, new Color(1, 1, 1, 0.45f), new Vector2(ix + 0.012f, 0), new Vector2(0.022f, iy * 2), -7);

            // corner caps: gold blocks with a navy bevel
            foreach (var s in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) })
            {
                var c = new Vector2(s.x * (HalfW - 0.3f), s.y * (HalfH - 0.3f));
                Bar(rim, "Corner", sq, lipDark, c, new Vector2(0.6f, 0.6f), -6);
                Bar(rim, "CornerTop", sq, lip, c + new Vector2(-0.03f, 0.03f), new Vector2(0.5f, 0.5f), -6);
                Bar(rim, "CornerInset", sq, deck, c + new Vector2(-0.03f, 0.03f), new Vector2(0.26f, 0.26f), -6);
            }

            // Water: brighter, glossier, with wall shadows inside the rim (shader params).
            water.SetVector("_PoolInner", new Vector4(ix, iy, 0, 0));
            water.SetColor("_ShallowColor", Hex("#1A8FEA"));
            water.SetColor("_DeepColor", Hex("#0A47A6"));
            water.SetFloat("_CausticStrength", 0.4f);
            water.SetFloat("_TileStrength", 0.1f);
            water.SetFloat("_Vignette", 0.18f);
            water.SetFloat("_Sparkle", 0.38f);
            EditorUtility.SetDirty(water);
        }

        private static void Bar(Transform parent, string name, Sprite sq, Color color, Vector2 pos, Vector2 size, int order)
        {
            var sr = NewSprite(name, parent, sq, color, order);
            sr.transform.localPosition = pos;
            sr.transform.localScale = new Vector3(size.x, size.y, 1);
        }

        // ---------------------------------------------------------------- target depth

        /// <summary>Gives the flat bullseye a thick gold side, a waterline ring and a floating shadow.</summary>
        private static void AddTargetDepth(Transform target, Transform visual, SpriteRenderer shadow)
        {
            var circle = LoadSprite("Circle");
            // side of the disc (seen because the light/eye is slightly to the south)
            var sideDark = NewSprite("Side_Dark", visual, circle, Hex("#A86A00"), -2);
            sideDark.transform.localPosition = new Vector3(0, -0.085f, 0);
            var side = NewSprite("Side", visual, circle, Hex("#FFC93C"), -1);
            side.transform.localPosition = new Vector3(0, -0.058f, 0);
            var sideShine = NewSprite("Side_Shine", visual, circle, new Color(1f, 0.93f, 0.65f, 1f), -1);
            sideShine.transform.localPosition = new Vector3(-0.012f, -0.03f, 0);
            sideShine.transform.localScale = new Vector3(0.985f, 0.985f, 1);
            // the disc floats: shadow sits further away and softer
            shadow.color = new Color(0.01f, 0.04f, 0.14f, 0.5f);
            shadow.transform.localPosition = new Vector3(0.1f, -0.17f, 0);
            shadow.transform.localScale = new Vector3(1.28f, 1.2f, 1);
            // waterline foam ring around the disc
            var line = NewSprite("Waterline", target, LoadSprite("Ring"), new Color(0.85f, 0.97f, 1f, 0.4f), -5);
            line.transform.localPosition = new Vector3(0, -0.075f, 0);
            line.transform.localScale = new Vector3(1.07f, 1.07f, 1);
        }

        // ---------------------------------------------------------------- crown splash + bottle

        private static ParticleSystem BuildCrownSplash(Transform fxGroup, Material mat)
        {
            var foam = new Color(0.75f, 0.95f, 1f, 1f);
            var crown = Burst("HitCrown", fxGroup, mat, 26, new Vector2(1.6f, 3.0f), new Vector2(0.09f, 0.2f),
                              new Vector2(0.45f, 0.62f), FadeGradient(Color.white, foam), false, 3.5f, 19, 1.55f);
            var sh = crown.shape;
            sh.radiusThickness = 0f;   // droplets leave from the disc edge, like a crown
            var sol = crown.sizeOverLifetime;
            // rises toward the camera (bigger) then falls back (smaller): reads as height from straight above
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.45f), new Keyframe(0.35f, 1.35f), new Keyframe(1f, 0.1f)));
            return crown;
        }

        private static BottleFlip BuildBottleFlip(Transform gameGroup, TargetMover mover)
        {
            var root = new GameObject("BottleFlip (mouse simulation only)").AddComponent<BottleFlip>();
            root.transform.SetParent(gameGroup, false);
            var bottleSprite = LoadSprite("BottleColor");
            var soft = LoadSprite("SoftCircle");
            var bottles = new SpriteRenderer[3];
            var shadows = new SpriteRenderer[3];
            for (int i = 0; i < 3; i++)
            {
                shadows[i] = NewSprite($"BottleShadow_{i + 1}", root.transform, soft, new Color(0.01f, 0.04f, 0.14f, 0f), 9);
                bottles[i] = NewSprite($"Bottle_{i + 1}", root.transform, bottleSprite, Color.white, 13);
                shadows[i].gameObject.SetActive(false);
                bottles[i].gameObject.SetActive(false);
            }
            SetArray(root, "bottles", bottles);
            SetArray(root, "shadows", shadows);
            Set(root, "target", mover);
            return root;
        }

        // ---------------------------------------------------------------- HUD gloss

        /// <summary>Outer glow + bright edge + top gloss on a parallelogram plate (glossy broadcast look).</summary>
        private static void GlossPlate(RectTransform plate, Color edge)
        {
            var glow = Sliced(plate, "Glow", LoadSprite("PlateEdge"), new Color(edge.r, edge.g, edge.b, 0.35f));
            Stretchy(glow.rectTransform, -5);
            glow.transform.SetSiblingIndex(0);
            glow.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;

            int after = plate.Find("Plate") != null ? plate.Find("Plate").GetSiblingIndex() + 1 : 1;
            var gloss = Sliced(plate, "Gloss", LoadSprite("PlateGloss"), new Color(1, 1, 1, 0.13f));
            Stretchy(gloss.rectTransform, 0);
            gloss.transform.SetSiblingIndex(after);
            gloss.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var line = Sliced(plate, "Edge", LoadSprite("PlateEdge"), edge);
            Stretchy(line.rectTransform, 0);
            line.transform.SetSiblingIndex(after + 1);
            line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        }
    }
}
