using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>World-space popup ("+100", "MISS"): pops in with overshoot, rises, fades. Pooled.</summary>
    public class FloatingText : MonoBehaviour
    {
        [SerializeField] private TextMeshPro text;

        private Sequence seq;

        public bool Busy => seq != null && seq.IsActive() && seq.IsPlaying();

        private void Awake() => gameObject.SetActive(false);

        /// <summary>Big celebratory popup: anticipation squash, overshoot pop, rise, fade.</summary>
        public void PlayScore(string value, Vector3 pos, Color color)
        {
            Begin(value, pos, color, 1f);
            seq.Append(transform.DOScale(1.25f, 0.16f).SetEase(Ease.OutQuad))
               .Append(transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack, 3f))
               .Insert(0f, transform.DOMoveY(pos.y + 1.15f, 0.8f).SetEase(Ease.OutCubic))
               .Insert(0.55f, Fade(0.3f))
               .Insert(0.55f, transform.DOScale(0.85f, 0.3f).SetEase(Ease.InQuad));
        }

        /// <summary>Small, quick, non-punishing popup with a little side shake.</summary>
        public void PlayMiss(string value, Vector3 pos, Color color)
        {
            Begin(value, pos, color, 0.55f);
            seq.Append(transform.DOScale(1f, 0.14f).SetEase(Ease.OutBack, 2f))
               .Append(transform.DOPunchPosition(new Vector3(0.12f, 0, 0), 0.25f, 10, 0.5f))
               .Insert(0f, transform.DOMoveY(pos.y + 0.35f, 0.55f).SetEase(Ease.OutCubic))
               .Insert(0.3f, Fade(0.25f));
        }

        /// <summary>Alpha fade for a world-space TextMeshPro (DOTween free has no TMP module).</summary>
        private Tween Fade(float duration) =>
            DOTween.ToAlpha(() => text.color, c => text.color = c, 0f, duration).SetEase(Ease.InQuad);

        private void Begin(string value, Vector3 pos, Color color, float startScale)
        {
            seq?.Kill();
            gameObject.SetActive(true);
            text.text = value;
            text.color = color;
            transform.position = pos;
            transform.localScale = Vector3.one * (startScale == 1f ? 0.2f : startScale);
            seq = DOTween.Sequence().SetLink(gameObject)
                .OnComplete(() => gameObject.SetActive(false));
        }
    }
}
