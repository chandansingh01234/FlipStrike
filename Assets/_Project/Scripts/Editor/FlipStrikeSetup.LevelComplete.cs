using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike.EditorTools
{
    /// <summary>Level Complete screen: card, title, result, score summary, level path, next card, countdown.</summary>
    public static partial class FlipStrikeSetup
    {
        private static readonly Color CardNavy = new Color(0.043f, 0.063f, 0.125f, 0.96f);
        private static readonly Color Panel2 = new Color(0.086f, 0.125f, 0.227f, 1f);   // #16203A

        // ---------------------------------------------------------------- icons

        [MenuItem("Flip Strike/6. Bake Level Complete Icons")]
        public static void BakeLevelCompleteIcons()
        {
            BakeSprite("Check", 256, CheckAlpha);
            BakeSprite("Lock", 256, LockAlpha);
            AssetDatabase.Refresh();
        }

        private static float CheckAlpha(int x, int y, int size)
        {
            Vector2 p = new Vector2(x / (float)(size - 1), y / (float)(size - 1));
            float d = Mathf.Min(Segment(p, new Vector2(0.2f, 0.52f), new Vector2(0.41f, 0.3f)),
                                Segment(p, new Vector2(0.41f, 0.3f), new Vector2(0.8f, 0.72f))) - 0.075f;
            return Mathf.Clamp01(0.5f - d * size);
        }

        private static float LockAlpha(int x, int y, int size)
        {
            Vector2 p = new Vector2(x / (float)(size - 1), y / (float)(size - 1));
            float body = RoundBox(p, new Vector2(0.5f, 0.36f), new Vector2(0.27f, 0.21f), 0.06f);
            float shackle = Mathf.Abs(RoundBox(p, new Vector2(0.5f, 0.6f), new Vector2(0.17f, 0.2f), 0.17f)) - 0.05f;
            if (p.y < 0.45f) shackle = 1f;
            float d = Mathf.Min(body, shackle);
            float keyhole = Mathf.Min((p - new Vector2(0.5f, 0.4f)).magnitude - 0.055f,
                                      RoundBox(p, new Vector2(0.5f, 0.31f), new Vector2(0.025f, 0.07f), 0.01f));
            d = Mathf.Max(d, -keyhole);
            return Mathf.Clamp01(0.5f - d * size);
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude;
        }

        // ---------------------------------------------------------------- prefab

        private static LevelNode MakeLevelNodePrefab()
        {
            var root = new GameObject("LevelNode", typeof(RectTransform));
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(96, 96);
            var node = root.AddComponent<LevelNode>();

            var glow = Img(rt, "Glow", LoadSprite("SoftCircle"), new Color(Lime.r, Lime.g, Lime.b, 0f));
            glow.rectTransform.sizeDelta = new Vector2(190, 190);
            var disc = Img(rt, "Disc", LoadSprite("Circle"), Navy);
            Stretchy(disc.rectTransform, 0);
            var ring = Img(rt, "Ring", LoadSprite("RingThick"), Color.white);
            Stretchy(ring.rectTransform, -2);
            var icon = Img(rt, "Icon", LoadSprite("Check"), Navy);
            icon.rectTransform.sizeDelta = new Vector2(54, 54);
            var number = Txt(rt, "Number", "2", s_Display, 64, Color.white, TextAlignmentOptions.Center,
                             new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(96, 90));
            var label = Txt(rt, "Label", "LEVEL 1", s_Label, 28, Color.white, TextAlignmentOptions.Center,
                            new Vector2(0.5f, 0.5f), new Vector2(0, -78), new Vector2(200, 36), spacing: 3);

            Set(node, "disc", disc);
            Set(node, "ring", ring);
            Set(node, "glow", glow);
            Set(node, "icon", icon);
            Set(node, "number", number);
            Set(node, "label", label);
            Set(node, "checkSprite", LoadSprite("Check"));
            Set(node, "lockSprite", LoadSprite("Lock"));

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/LevelNode.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<LevelNode>();
        }

        // ---------------------------------------------------------------- layout

        private static void BuildLevelComplete(Transform canvas, GameManager gm)
        {
            if (LoadSprite("Check") == null || LoadSprite("Lock") == null) BakeLevelCompleteIcons();
            var plate = LoadSprite("Plate");
            var nodePrefab = MakeLevelNodePrefab();
            var slotPrefab = AssetDatabase.LoadAssetAtPath<FlipSlot>($"{PrefabsDir}/FlipSlot.prefab");

            var lc = NewRect("LevelComplete", canvas);
            Stretch(lc);
            var view = lc.gameObject.AddComponent<LevelCompleteView>();

            var root = NewRect("Root", lc);
            Stretch(root);
            var rootGroup = root.gameObject.AddComponent<CanvasGroup>();
            rootGroup.blocksRaycasts = false;

            var dim = Img(root, "Dim", null, new Color(Navy.r, Navy.g, Navy.b, 0f));
            Stretchy(dim.rectTransform, 0);

            var card = Anchored(NewRect("Card", root), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1420, 950));
            var cardGroup = card.gameObject.AddComponent<CanvasGroup>();
            Stretchy(Sliced(card, "Bg", plate, CardNavy).rectTransform, 0);
            var stripe = Anchored(NewRect("TopStripe", card), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(1200, 12));
            var stripeImg = stripe.gameObject.AddComponent<Image>();
            stripeImg.sprite = plate; stripeImg.type = Image.Type.Sliced; stripeImg.color = Lime; stripeImg.raycastTarget = false;

            // Title block
            var logo = Txt(card, "Logo", "FLIP <color=#FF4A1C>STRIKE</color>", s_Display, 52, new Color(1, 1, 1, 0.9f),
                           TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0, 418), new Vector2(600, 60));
            logo.fontStyle = FontStyles.Italic;
            var title = Txt(card, "Title", "LEVEL COMPLETE", s_Display, 156, Lime, TextAlignmentOptions.Center,
                            new Vector2(0.5f, 0.5f), new Vector2(0, 326), new Vector2(1300, 170));
            title.fontStyle = FontStyles.Italic;
            title.fontSharedMaterial = s_DisplayShadow;

            var tagRoot = Anchored(NewRect("Tag", card), new Vector2(0.5f, 0.5f), new Vector2(0, 228), new Vector2(460, 60));
            var tagPlate = Sliced(tagRoot, "Plate", plate, Lime);
            Stretchy(tagPlate.rectTransform, 0);
            var tagText = Txt(tagRoot, "Text", "ALL FLIPS LANDED!", s_Label, 38, Navy, TextAlignmentOptions.Center,
                              new Vector2(0.5f, 0.5f), new Vector2(0, -1), new Vector2(440, 56), spacing: 4);

            // Result: same FlipSlots widget as the HUD
            var result = Anchored(NewRect("Result", card), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(560, 120));
            Txt(result, "Label", "FLIPS", s_Label, 46, new Color(1, 1, 1, 0.85f), TextAlignmentOptions.Right,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 60), spacing: 6);
            var slots = NewRect("Slots", result);
            slots.sizeDelta = new Vector2(234, 108);
            Row(slots.gameObject, 18, 0);
            slots.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var resultCount = Txt(result, "Count", "0/2", s_Display, 100, Color.white, TextAlignmentOptions.Left,
                                  new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(130, 110));
            Row(result.gameObject, 26, 0);
            result.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var resultSlots = result.gameObject.AddComponent<FlipSlots>();
            Set(resultSlots, "slotPrefab", slotPrefab);
            Set(resultSlots, "container", slots);
            Set(resultSlots, "countText", resultCount);

            // Score summary (left column)
            var summary = Anchored(NewRect("Summary", card), new Vector2(0.5f, 0.5f), new Vector2(-330, -52), new Vector2(620, 236));
            Stretchy(Sliced(summary, "Bg", plate, Panel2).rectTransform, 0);
            var r1 = SummaryRow(summary, "Row_Flips", 72, "FLIPS", out var flipsDetail, out var flipsValue, 64, Color.white);
            var r2 = SummaryRow(summary, "Row_Bonus", 14, "TIME BONUS", out var bonusDetail, out var bonusValue, 64, Color.white);
            var divider = Anchored(NewRect("Divider", summary), new Vector2(0.5f, 0.5f), new Vector2(0, -28), new Vector2(500, 3));
            divider.gameObject.AddComponent<Image>().color = new Color(1, 1, 1, 0.18f);
            var r3 = SummaryRow(summary, "Row_Total", -76, "TOTAL", out _, out var totalValue, 100, Gold);

            // Next level card (right column)
            var next = Anchored(NewRect("NextCard", card), new Vector2(0.5f, 0.5f), new Vector2(345, -52), new Vector2(590, 236));
            var nextGroup = next.gameObject.AddComponent<CanvasGroup>();
            Stretchy(Sliced(next, "Bg", plate, Panel2).rectTransform, 0);
            AccentChips(next, new Vector2(46, -24));
            var nextTitle = Txt(next, "Title", "NEXT: LEVEL 2", s_Display, 70, Color.white, TextAlignmentOptions.Left,
                                new Vector2(0, 1), new Vector2(98, -14), new Vector2(440, 80));
            var chipFlips = Chip(next, "Chip_Flips", new Vector2(98, -96), "3 FLIPS");
            var chipTime = Chip(next, "Chip_Time", new Vector2(298, -96), "30 SEC");
            var nextHint = Txt(next, "Hint", "Target is faster and smaller!", s_LabelSemi, 36, Lime, TextAlignmentOptions.Left,
                               new Vector2(0, 1), new Vector2(84, -168), new Vector2(480, 50));

            // Level path 1-5
            var pathRt = Anchored(NewRect("LevelPath", card), new Vector2(0.5f, 0.5f), new Vector2(0, -250), new Vector2(1000, 110));
            var pathView = pathRt.gameObject.AddComponent<LevelPathView>();
            var nodes = new LevelNode[5];
            var fills = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                float x = -440 + i * 220 + 110;
                var track = Anchored(NewRect($"Connector_{i + 1}", pathRt), new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(112, 8));
                var trackImg = track.gameObject.AddComponent<Image>();
                trackImg.sprite = LoadSprite("Square");
                trackImg.color = new Color(1, 1, 1, 0.16f);
                trackImg.raycastTarget = false;
                var fill = Img(track, "Fill", LoadSprite("Square"), Lime);
                Stretchy(fill.rectTransform, 0);
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.fillOrigin = (int)Image.OriginHorizontal.Left;
                fill.fillAmount = 0f;
                fills[i] = fill;
            }
            for (int i = 0; i < 5; i++)
            {
                var n = (LevelNode)PrefabUtility.InstantiatePrefab(nodePrefab, pathRt);
                n.name = $"Node_{i + 1}";
                var nrt = (RectTransform)n.transform;
                nrt.anchorMin = nrt.anchorMax = new Vector2(0.5f, 0.5f);
                nrt.anchoredPosition = new Vector2(-440 + i * 220, 0);
                nodes[i] = n;
            }
            SetArray(pathView, "nodes", nodes);
            SetArray(pathView, "connectorFills", fills);

            // Footer: countdown + play again
            var countdown = Txt(card, "Countdown", "GET READY", s_Display, 130, Color.white, TextAlignmentOptions.Center,
                                new Vector2(0.5f, 0.5f), new Vector2(0, -408), new Vector2(1000, 150));
            countdown.fontStyle = FontStyles.Italic;
            countdown.fontSharedMaterial = s_DisplayShadow;
            var press = Anchored(NewRect("PressSpace", card), new Vector2(0.5f, 0.5f), new Vector2(0, -412), new Vector2(700, 80));
            var pressGroup = press.gameObject.AddComponent<CanvasGroup>();
            Stretchy(Sliced(press, "Plate", plate, Lime).rectTransform, 0);
            Txt(press, "Text", "PRESS SPACE TO PLAY AGAIN", s_Label, 46, Navy, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(680, 80), spacing: 4);

            // Confetti on top of the card, bursting from the title
            var conf = Anchored(NewRect("Confetti", root), new Vector2(0.5f, 0.5f), new Vector2(0, 330), new Vector2(10, 10));
            var confetti = conf.gameObject.AddComponent<ConfettiBurst>();
            var pieces = new Image[44];
            for (int i = 0; i < pieces.Length; i++)
            {
                var piece = Img(conf, $"Piece_{i + 1}", LoadSprite("Square"), Color.white);
                piece.rectTransform.sizeDelta = i % 3 == 0 ? new Vector2(12, 30) : new Vector2(16, 22);
                pieces[i] = piece;
            }
            SetArray(confetti, "pieces", pieces);

            // Wire the view
            Set(view, "game", gm);
            Set(view, "root", rootGroup);
            Set(view, "dim", dim);
            Set(view, "card", card);
            Set(view, "cardGroup", cardGroup);
            Set(view, "title", title.rectTransform);
            Set(view, "tagRoot", tagRoot);
            Set(view, "tagPlate", tagPlate);
            Set(view, "tagText", tagText);
            Set(view, "confetti", confetti);
            Set(view, "resultSlots", resultSlots);
            SetArray(view, "summaryRows", r1, r2, r3);
            Set(view, "flipsDetail", flipsDetail);
            Set(view, "flipsValue", flipsValue);
            Set(view, "bonusDetail", bonusDetail);
            Set(view, "bonusValue", bonusValue);
            Set(view, "totalValue", totalValue);
            Set(view, "path", pathView);
            Set(view, "nextCard", next);
            Set(view, "nextCardGroup", nextGroup);
            Set(view, "nextTitle", nextTitle);
            Set(view, "nextFlips", chipFlips);
            Set(view, "nextTime", chipTime);
            Set(view, "nextHint", nextHint);
            Set(view, "countdown", countdown);
            Set(view, "pressSpace", press);
            Set(view, "pressSpaceGroup", pressGroup);
        }

        private static CanvasGroup SummaryRow(RectTransform parent, string name, float y, string label,
                                              out TextMeshProUGUI detail, out TextMeshProUGUI value, float valueSize, Color valueColor)
        {
            var row = Anchored(NewRect(name, parent), new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(560, 64));
            var group = row.gameObject.AddComponent<CanvasGroup>();
            bool total = label == "TOTAL";
            Txt(row, "Label", label, s_Label, total ? 48 : 38, total ? Lime : Color.white, TextAlignmentOptions.Left,
                new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(240, 60), spacing: 4);
            detail = Txt(row, "Detail", "", s_LabelSemi, 32, new Color(1, 1, 1, 0.6f), TextAlignmentOptions.Left,
                         new Vector2(0, 0.5f), new Vector2(230, 0), new Vector2(180, 50));
            value = Txt(row, "Value", "0", s_Display, valueSize, valueColor, TextAlignmentOptions.Right,
                        new Vector2(1, 0.5f), new Vector2(0, 0), new Vector2(220, valueSize + 10));
            return group;
        }

        private static TextMeshProUGUI Chip(RectTransform parent, string name, Vector2 topLeft, string text)
        {
            var chip = Anchored(NewRect(name, parent), new Vector2(0, 1), topLeft, new Vector2(180, 58));
            Stretchy(Sliced(chip, "Plate", LoadSprite("Plate"), new Color(1, 1, 1, 0.12f)).rectTransform, 0);
            return Txt(chip, "Text", text, s_Label, 36, Color.white, TextAlignmentOptions.Center,
                       new Vector2(0.5f, 0.5f), new Vector2(0, -1), new Vector2(170, 54), spacing: 3);
        }
    }
}
