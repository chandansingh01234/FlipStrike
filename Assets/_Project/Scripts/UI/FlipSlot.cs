using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>One flip slot: an outlined empty socket that fills lime with a bottle when a flip lands.</summary>
    public class FlipSlot : MonoBehaviour
    {
        [SerializeField] private RectTransform fill;      // lime disc + navy bottle, scaled 0 when empty
        [SerializeField] private Graphic emptyIcon;       // faint bottle outline shown while empty
        [SerializeField] private Image glow;              // soft flash behind the slot on fill

        public bool IsFilled { get; private set; }

        public void SetEmpty()
        {
            IsFilled = false;
            fill.DOKill();
            fill.localScale = Vector3.zero;
            emptyIcon.DOKill();
            emptyIcon.color = WithAlpha(emptyIcon.color, 0.28f);
            if (glow != null) { glow.DOKill(); glow.color = WithAlpha(glow.color, 0f); }
        }

        public void SetFilled(bool animate)
        {
            IsFilled = true;
            if (!animate)
            {
                fill.localScale = Vector3.one;
                emptyIcon.color = WithAlpha(emptyIcon.color, 0f);
                return;
            }

            // Anticipation: tiny dip on the socket, then the fill pops past full size and settles.
            var socket = (RectTransform)transform;
            socket.DOKill(complete: true);
            DOTween.Sequence().SetLink(gameObject)
                .Append(socket.DOScale(0.88f, 0.07f).SetEase(Ease.OutQuad))
                .Append(socket.DOScale(1f, 0.35f).SetEase(Ease.OutBack, 3f));

            fill.DOKill();
            fill.localScale = Vector3.zero;
            fill.DOScale(1f, 0.45f).SetDelay(0.05f).SetEase(Ease.OutBack, 2.6f).SetLink(gameObject);
            emptyIcon.DOFade(0f, 0.15f).SetLink(gameObject);

            if (glow != null)
            {
                glow.DOKill();
                glow.rectTransform.localScale = Vector3.one * 0.8f;
                glow.color = WithAlpha(glow.color, 0.9f);
                glow.rectTransform.DOScale(1.9f, 0.6f).SetEase(Ease.OutCubic).SetLink(gameObject);
                glow.DOFade(0f, 0.6f).SetEase(Ease.InQuad).SetLink(gameObject);
            }
        }

        private static Color WithAlpha(Color c, float a) { c.a = a; return c; }
    }
}
