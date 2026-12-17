using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>Reusable eased UI motions shared by the HUD and the Level Complete screen.</summary>
    public static class UIAnim
    {
        /// <summary>Quick scale kick that settles back (anticipation-free punch with overshoot).</summary>
        public static Tween Punch(Transform t, float strength = 0.15f, float duration = 0.35f)
        {
            t.DOKill(complete: true);
            return t.DOPunchScale(Vector3.one * strength, duration, vibrato: 6, elasticity: 0.6f).SetLink(t.gameObject);
        }

        /// <summary>Pop from zero with overshoot (0 -> ~1.2 -> 1).</summary>
        public static Tween PopIn(Transform t, float duration = 0.45f, float delay = 0f)
        {
            t.DOKill();
            t.localScale = Vector3.zero;
            return t.DOScale(1f, duration).SetEase(Ease.OutBack, 2.2f).SetDelay(delay).SetLink(t.gameObject);
        }

        /// <summary>Count a number up/down on a text with a decelerating ease.</summary>
        public static Tween CountTo(TMP_Text text, int from, int to, float duration, string format = "{0}",
                                    System.Action onStep = null)
        {
            text.DOKill();
            int shown = from;
            text.text = string.Format(format, from);
            return DOTween.To(() => shown, v =>
                          {
                              if (v != shown) onStep?.Invoke();
                              shown = v;
                              text.text = string.Format(format, v);
                          }, to, duration)
                          .SetEase(Ease.OutCubic).SetTarget(text).SetLink(text.gameObject);
        }
    }
}
