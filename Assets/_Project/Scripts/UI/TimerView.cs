using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>
    /// Round timer badge: big seconds number inside a ring that drains clockwise.
    /// Last 10 s: number and ring turn warning red and the badge pulses on every tick.
    /// </summary>
    public class TimerView : MonoBehaviour
    {
        [SerializeField] private TMP_Text number;
        [SerializeField] private Image ringFill;
        [SerializeField] private Image ringFlash;
        [SerializeField] private RectTransform badge;
        [SerializeField] private Color normalColor = new Color(0.776f, 1f, 0.239f);     // #C6FF3D
        [SerializeField] private Color warningColor = new Color(1f, 0.176f, 0.333f);    // #FF2D55
        [SerializeField] private int warningSeconds = 10;

        public event System.Action<int> WarningTick;   // hook for a tick SFX

        private bool warning;

        public void ResetView(int seconds)
        {
            warning = false;
            badge.DOKill(complete: true);
            number.DOKill(); ringFill.DOKill();
            number.color = Color.white;
            ringFill.color = normalColor;
            ringFill.fillAmount = 1f;
            if (ringFlash != null) ringFlash.color = new Color(1, 1, 1, 0);
            number.text = seconds.ToString();
        }

        /// <summary>Smooth drain, called every frame while playing.</summary>
        public void SetFraction(float fraction) => ringFill.fillAmount = Mathf.Clamp01(fraction);

        public void Tick(int seconds)
        {
            number.text = seconds.ToString();
            if (seconds > warningSeconds || seconds <= 0) return;

            if (!warning)
            {
                warning = true;
                number.DOColor(warningColor, 0.25f).SetLink(gameObject);
                ringFill.DOColor(warningColor, 0.25f).SetLink(gameObject);
            }

            // Heartbeat: stronger in the final 3 seconds.
            float strength = seconds <= 3 ? 0.22f : 0.14f;
            badge.DOKill(complete: true);
            DOTween.Sequence().SetLink(gameObject)
                .Append(badge.DOScale(1f + strength, 0.09f).SetEase(Ease.OutQuad))
                .Append(badge.DOScale(1f, 0.4f).SetEase(Ease.OutElastic, 1.1f, 0.35f));

            if (ringFlash != null)
            {
                ringFlash.DOKill();
                ringFlash.color = new Color(warningColor.r, warningColor.g, warningColor.b, 0.85f);
                ringFlash.DOFade(0f, 0.5f).SetEase(Ease.OutQuad).SetLink(gameObject);
            }
            WarningTick?.Invoke(seconds);
        }
    }
}
