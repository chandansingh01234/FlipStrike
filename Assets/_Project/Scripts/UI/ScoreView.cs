using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>Score plate: the number rolls up to new values and the plate gives a small kick.</summary>
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text number;
        [SerializeField] private RectTransform plate;

        private int shown;

        public void SetInstant(int value)
        {
            number.DOKill();
            shown = value;
            number.text = value.ToString();
        }

        public void RollTo(int value, float delay = 0.15f)
        {
            int from = shown;
            shown = value;
            UIAnim.CountTo(number, from, value, 0.6f).SetDelay(delay);
            DOVirtual.DelayedCall(delay, () => UIAnim.Punch(plate, 0.08f, 0.4f)).SetLink(gameObject);
        }
    }
}
