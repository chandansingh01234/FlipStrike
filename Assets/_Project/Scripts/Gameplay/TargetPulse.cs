using DG.Tweening;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// "Aim here" beacon: rings that swell out from the target and fade, on a loop.
    /// Makes the target the first thing a new player's eye lands on.
    /// </summary>
    public class TargetPulse : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] rings;
        [SerializeField] private float period = 1.6f;
        [SerializeField] private float startScale = 1.0f;
        [SerializeField] private float endScale = 1.6f;
        [SerializeField, Range(0, 1)] private float startAlpha = 0.85f;

        private Sequence[] loops;

        private void OnEnable()
        {
            loops = new Sequence[rings.Length];
            for (int i = 0; i < rings.Length; i++)
            {
                var ring = rings[i];
                ring.transform.localScale = Vector3.one * startScale;
                var c = ring.color; c.a = 0f; ring.color = c;

                // Each ring: swell outward with a decelerating ease while fading. Rings are offset
                // by an initial delay (applied once), so they stay evenly spaced on every loop.
                loops[i] = DOTween.Sequence()
                    .Append(ring.transform.DOScale(endScale, period).From(startScale).SetEase(Ease.OutCubic))
                    .Join(ring.DOFade(0f, period * 0.85f).From(startAlpha).SetEase(Ease.OutQuad))
                    .SetDelay(i * period / rings.Length)
                    .SetLoops(-1, LoopType.Restart)
                    .SetLink(ring.gameObject);
            }
        }

        private void OnDisable()
        {
            if (loops == null) return;
            foreach (var s in loops) s?.Kill();
        }
    }
}
