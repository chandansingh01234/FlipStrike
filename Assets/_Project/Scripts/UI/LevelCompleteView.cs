using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>
    /// Level Complete screen. One screen for both endings (flip goal reached, or timer ran out).
    /// Timeline: celebration beat -> dim + card in -> title slam + confetti -> result slots fill ->
    /// score lines count up one after another -> level path + next level card -> GET READY 3-2-1 ->
    /// "PRESS SPACE TO PLAY AGAIN". Space is unlocked once the card has finished entering.
    /// </summary>
    public class LevelCompleteView : MonoBehaviour
    {
        [SerializeField] private GameManager game;

        [Header("Frame")]
        [SerializeField] private CanvasGroup root;
        [SerializeField] private Image dim;
        [SerializeField] private RectTransform card;
        [SerializeField] private CanvasGroup cardGroup;

        [Header("Title")]
        [SerializeField] private RectTransform title;
        [SerializeField] private RectTransform tagRoot;
        [SerializeField] private Image tagPlate;
        [SerializeField] private TMP_Text tagText;
        [SerializeField] private ConfettiBurst confetti;

        [Header("Result")]
        [SerializeField] private FlipSlots resultSlots;

        [Header("Score summary")]
        [SerializeField] private CanvasGroup[] summaryRows;   // flips, bonus, total
        [SerializeField] private TMP_Text flipsDetail;
        [SerializeField] private TMP_Text flipsValue;
        [SerializeField] private TMP_Text bonusDetail;
        [SerializeField] private TMP_Text bonusValue;
        [SerializeField] private TMP_Text totalValue;

        [Header("Progress")]
        [SerializeField] private LevelPathView path;
        [SerializeField] private RectTransform nextCard;
        [SerializeField] private CanvasGroup nextCardGroup;
        [SerializeField] private TMP_Text nextTitle;
        [SerializeField] private TMP_Text nextFlips;
        [SerializeField] private TMP_Text nextTime;
        [SerializeField] private TMP_Text nextHint;

        [Header("Footer")]
        [SerializeField] private TMP_Text countdown;
        [SerializeField] private RectTransform pressSpace;
        [SerializeField] private CanvasGroup pressSpaceGroup;

        [Header("Colours")]
        [SerializeField] private Color lime = new Color(0.776f, 1f, 0.239f);
        [SerializeField] private Color warning = new Color(1f, 0.176f, 0.333f);
        [SerializeField] private Color navy = new Color(0.043f, 0.063f, 0.125f);

        [Header("Timing")]
        [Tooltip("Let the hit celebration play before the screen comes in.")]
        [SerializeField] private float delayAfterFlips = 0.9f;
        [SerializeField] private float delayAfterTimeUp = 0.85f;

        /// <summary>Sound hook: 0 = GET READY, then 3, 2, 1.</summary>
        public event System.Action<int> CountdownBeat;
        /// <summary>Sound hook: fires as score numbers roll up.</summary>
        public event System.Action ScoreTick;

        private Sequence show;
        private Tween pressLoop;

        private void Awake() => HideInstant();

        private void OnEnable()
        {
            game.LevelEnded += Show;
            game.LevelStarted += HideAnimated;
        }

        private void OnDisable()
        {
            game.LevelEnded -= Show;
            game.LevelStarted -= HideAnimated;
        }

        private void HideInstant()
        {
            show?.Kill();
            pressLoop?.Kill();
            confetti.Stop();
            root.alpha = 0f;
            root.gameObject.SetActive(false);
        }

        /// <summary>Replay: card drops away and the dim lifts quickly so play resumes at once.</summary>
        private void HideAnimated()
        {
            if (!root.gameObject.activeSelf) return;
            show?.Kill();
            pressLoop?.Kill();
            confetti.Stop();
            show = DOTween.Sequence().SetLink(gameObject)
                .Append(card.DOScale(0.92f, 0.22f).SetEase(Ease.InBack))
                .Join(root.DOFade(0f, 0.25f).SetEase(Ease.InQuad))
                .OnComplete(HideInstant);
        }

        private void Show(LevelResult r)
        {
            HideInstant();
            Fill(r);
            root.gameObject.SetActive(true);
            root.alpha = 1f;

            float t0 = r.CompletedByFlips ? delayAfterFlips : delayAfterTimeUp;
            show = DOTween.Sequence().SetLink(gameObject);

            // 1. Dim the game, card rises in with overshoot.
            show.Insert(t0, dim.DOFade(0.78f, 0.35f).SetEase(Ease.OutQuad));
            show.Insert(t0, cardGroup.DOFade(1f, 0.25f));
            show.Insert(t0, card.DOAnchorPosY(0f, 0.55f).From(new Vector2(0f, -160f)).SetEase(Ease.OutBack, 1.4f));
            show.Insert(t0, card.DOScale(1f, 0.55f).From(0.9f).SetEase(Ease.OutBack, 1.4f));

            // 2. Title slams in (big -> settle) + confetti + card kick.
            float tt = t0 + 0.25f;
            show.Insert(tt, title.DOScale(1f, 0.32f).From(1.6f).SetEase(Ease.OutBack, 2.2f));
            show.Insert(tt, title.GetComponent<TMP_Text>().DOFade(1f, 0.12f).From(0f));
            show.InsertCallback(tt + 0.22f, confetti.Burst);
            show.InsertCallback(tt + 0.22f, () => UIAnim.Punch(card, 0.03f, 0.3f));
            show.Insert(tt + 0.3f, tagRoot.DOScale(1f, 0.35f).From(0f).SetEase(Ease.OutBack, 2.5f));

            // 3. Result slots fill one by one.
            float ts = tt + 0.45f;
            for (int i = 1; i <= r.FlipsDone; i++)
            {
                int n = i;
                show.InsertCallback(ts + (i - 1) * 0.16f, () => resultSlots.Fill(n));
            }

            // 4. Score lines appear and count up one after another.
            float tc = ts + 0.25f;
            for (int i = 0; i < summaryRows.Length; i++)
            {
                var row = summaryRows[i];
                var rt = (RectTransform)row.transform;
                show.Insert(tc + i * 0.1f, row.DOFade(1f, 0.25f).From(0f));
                show.Insert(tc + i * 0.1f, rt.DOAnchorPosX(rt.anchoredPosition.x, 0.35f).From(new Vector2(rt.anchoredPosition.x - 60f, 0)).SetEase(Ease.OutCubic));
            }
            show.Insert(tc + 0.2f, UIAnim.CountTo(flipsValue, 0, r.FlipPoints, 0.5f, onStep: RaiseTick));
            show.Insert(tc + 0.65f, UIAnim.CountTo(bonusValue, 0, r.TimeBonus, 0.6f, onStep: RaiseTick));
            show.Insert(tc + 1.2f, UIAnim.CountTo(totalValue, 0, r.Total, 0.7f, onStep: RaiseTick));
            show.InsertCallback(tc + 1.9f, () => UIAnim.Punch(totalValue.transform, 0.25f, 0.45f));

            // 5. Level path and next level card.
            float tp = tc + 0.4f;
            path.Reveal(show, tp, r.LevelNumber);
            show.Insert(tp + 0.35f, nextCardGroup.DOFade(1f, 0.3f).From(0f));
            show.Insert(tp + 0.35f, nextCard.DOAnchorPosX(nextCard.anchoredPosition.x, 0.45f)
                                            .From(new Vector2(nextCard.anchoredPosition.x + 120f, 0)).SetEase(Ease.OutCubic));

            // The card is fully in: Space may restart from here.
            show.InsertCallback(tp + 0.5f, game.UnlockRestart);

            // 6. GET READY -> 3 -> 2 -> 1, then the play-again prompt.
            float tg = tc + 2.4f;
            Beat(tg, "GET READY", 0.75f, lime, 0.62f, 0);
            Beat(tg + 0.8f, "3", 0.6f, Color.white, 1f, 3);
            Beat(tg + 1.4f, "2", 0.6f, Color.white, 1f, 2);
            Beat(tg + 2.0f, "1", 0.6f, Color.white, 1f, 1);
            show.InsertCallback(tg + 2.65f, ShowPressSpace);
        }

        /// <summary>One countdown beat: punch in from big, hold, shrink away.</summary>
        private void RaiseTick() => ScoreTick?.Invoke();

        private void Beat(float at, string word, float length, Color color, float size, int beat)
        {
            var t = countdown.transform;
            show.InsertCallback(at, () =>
            {
                CountdownBeat?.Invoke(beat);
                countdown.text = word;
                countdown.color = color;
                countdown.alpha = 0f;
                t.localScale = Vector3.one * size * 1.8f;
            });
            show.Insert(at, countdown.DOFade(1f, 0.1f));
            show.Insert(at, t.DOScale(size, 0.25f).SetEase(Ease.OutBack, 2.5f));
            show.Insert(at + length - 0.2f, t.DOScale(size * 0.6f, 0.2f).SetEase(Ease.InBack));
            show.Insert(at + length - 0.2f, countdown.DOFade(0f, 0.2f));
        }

        private void ShowPressSpace()
        {
            pressSpace.gameObject.SetActive(true);
            pressSpaceGroup.alpha = 1f;
            UIAnim.PopIn(pressSpace, 0.45f);
            pressLoop = DOTween.Sequence().SetLink(pressSpace.gameObject).SetDelay(0.5f)
                .Append(pressSpace.DOScale(1.05f, 0.5f).SetEase(Ease.InOutSine))
                .Append(pressSpace.DOScale(1f, 0.5f).SetEase(Ease.InOutSine))
                .SetLoops(-1);
        }

        /// <summary>Put the result into the widgets and reset everything to its pre-animation state.</summary>
        private void Fill(LevelResult r)
        {
            dim.color = new Color(navy.r, navy.g, navy.b, 0f);
            cardGroup.alpha = 0f;
            title.localScale = Vector3.zero;
            tagRoot.localScale = Vector3.zero;

            bool perfect = r.CompletedByFlips;
            tagText.text = perfect ? "ALL FLIPS LANDED!" : "TIME'S UP";
            tagPlate.color = perfect ? lime : warning;
            tagText.color = perfect ? navy : Color.white;

            resultSlots.Build(r.FlipsNeeded);

            foreach (var row in summaryRows) row.alpha = 0f;
            flipsDetail.text = $"{r.FlipsDone} × {GameManager.PointsPerFlip}";
            flipsValue.text = "0";
            bonusDetail.text = perfect ? $"{r.SecondsLeft} S × {GameManager.BonusPerSecond}" : "TIME'S UP";
            bonusValue.text = "0";
            totalValue.text = "0";

            path.Setup(r.LevelNumber);

            var next = game.NextLevel;
            nextCardGroup.alpha = 0f;
            if (next != null)
            {
                nextTitle.text = $"NEXT: LEVEL {next.levelNumber}";
                nextFlips.text = $"{next.flipsNeeded} FLIPS";
                nextTime.text = $"{next.timeLimit:0} SEC";
                nextHint.text = next.hintText;
            }

            countdown.alpha = 0f;
            pressSpace.gameObject.SetActive(false);
        }
    }
}
