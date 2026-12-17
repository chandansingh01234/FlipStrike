using DG.Tweening;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Pre-start state of the gameplay screen (not a menu): the FLIP STRIKE logo slams in, speed
    /// stripes swipe across, then the logo floats and the PRESS SPACE plate breathes until Space.
    /// </summary>
    public class ReadyView : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform logo;
        [SerializeField] private RectTransform[] stripes;
        [SerializeField] private RectTransform pressPlate;

        private Sequence intro;
        private Tween floatLoop, pulseLoop;
        private Vector2 logoHome;
        private Vector2[] stripeHome;

        private void Awake()
        {
            logoHome = logo.anchoredPosition;
            stripeHome = new Vector2[stripes.Length];
            for (int i = 0; i < stripes.Length; i++) stripeHome[i] = stripes[i].anchoredPosition;
        }

        private void OnEnable() => game.StateChanged += OnState;
        private void OnDisable() => game.StateChanged -= OnState;

        private void OnState(GameState s)
        {
            if (s == GameState.Ready) PlayIntro();
            else if (gameObject.activeSelf && group.alpha > 0f) PlayExit();
        }

        private void PlayIntro()
        {
            KillAll();
            gameObject.SetActive(true);
            group.alpha = 1f;
            logo.anchoredPosition = logoHome;
            logo.localScale = Vector3.one * 1.6f;
            pressPlate.localScale = Vector3.zero;

            intro = DOTween.Sequence().SetLink(gameObject)
                // Anticipation: logo arrives big and settles with overshoot.
                .Append(logo.DOScale(1f, 0.45f).SetEase(Ease.OutBack, 2f))
                .Join(logo.GetComponent<CanvasGroup>().DOFade(1f, 0.15f).From(0f));
            for (int i = 0; i < stripes.Length; i++)
            {
                var st = stripes[i];
                st.anchoredPosition = stripeHome[i] + new Vector2(-900f, 0);
                intro.Insert(0.15f + i * 0.06f, st.DOAnchorPos(stripeHome[i], 0.4f).SetEase(Ease.OutCubic));
            }
            intro.Insert(0.4f, pressPlate.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.5f))
                 .OnComplete(StartIdle);
        }

        private void StartIdle()
        {
            floatLoop = logo.DOAnchorPosY(logoHome.y + 10f, 1.4f).SetEase(Ease.InOutSine)
                            .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            pulseLoop = pressPlate.DOScale(1.06f, 0.6f).SetEase(Ease.InOutSine)
                                  .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void PlayExit()
        {
            KillAll();
            DOTween.Sequence().SetLink(gameObject)
                .Append(pressPlate.DOScale(0f, 0.2f).SetEase(Ease.InBack))
                .Join(logo.DOScale(1.15f, 0.25f).SetEase(Ease.InQuad))
                .Join(group.DOFade(0f, 0.25f))
                .OnComplete(() => gameObject.SetActive(false));
        }

        private void KillAll()
        {
            intro?.Kill();
            floatLoop?.Kill();
            pulseLoop?.Kill();
            logo.DOKill();
            pressPlate.DOKill();
            group.DOKill();
        }
    }
}
