using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    public enum LevelNodeState { Done, Next, Locked }

    /// <summary>One stop on the Level 1-5 path: done (lime + check), next (glowing), or locked.</summary>
    public class LevelNode : MonoBehaviour
    {
        [SerializeField] private Image disc;
        [SerializeField] private Image ring;
        [SerializeField] private Image glow;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text number;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Sprite checkSprite;
        [SerializeField] private Sprite lockSprite;

        [SerializeField] private Color lime = new Color(0.776f, 1f, 0.239f);
        [SerializeField] private Color navy = new Color(0.043f, 0.063f, 0.125f);
        [SerializeField] private Color lockedDisc = new Color(0.16f, 0.2f, 0.3f);

        private Tween glowLoop;

        public void Setup(int level, LevelNodeState state)
        {
            glowLoop?.Kill();
            label.text = $"LEVEL {level}";
            number.text = level.ToString();
            glow.color = new Color(lime.r, lime.g, lime.b, 0f);
            transform.localScale = Vector3.one;

            switch (state)
            {
                case LevelNodeState.Done:
                    disc.color = lime;
                    ring.color = lime;
                    icon.enabled = true;
                    icon.sprite = checkSprite;
                    icon.color = navy;
                    number.enabled = false;
                    label.color = lime;
                    break;
                case LevelNodeState.Next:
                    disc.color = navy;
                    ring.color = Color.white;
                    icon.enabled = false;
                    number.enabled = true;
                    number.color = Color.white;
                    label.color = Color.white;
                    break;
                default:
                    disc.color = lockedDisc;
                    ring.color = new Color(1, 1, 1, 0.18f);
                    icon.enabled = true;
                    icon.sprite = lockSprite;
                    icon.color = new Color(1, 1, 1, 0.45f);
                    number.enabled = false;
                    label.color = new Color(1, 1, 1, 0.4f);
                    break;
            }
            State = state;
        }

        public LevelNodeState State { get; private set; }

        /// <summary>Pop in with overshoot; the "next" node then breathes with a lime glow.</summary>
        public Tween Reveal(float delay)
        {
            transform.DOKill();
            transform.localScale = Vector3.zero;
            var t = transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.4f).SetDelay(delay).SetLink(gameObject);
            if (State == LevelNodeState.Next)
            {
                t.OnComplete(() =>
                {
                    glow.rectTransform.localScale = Vector3.one;
                    glowLoop = DOTween.Sequence().SetLink(gameObject)
                        .Append(glow.DOFade(0.85f, 0.55f).SetEase(Ease.InOutSine))
                        .Join(glow.rectTransform.DOScale(1.2f, 0.55f).SetEase(Ease.InOutSine))
                        .Append(glow.DOFade(0.25f, 0.55f).SetEase(Ease.InOutSine))
                        .Join(glow.rectTransform.DOScale(1f, 0.55f).SetEase(Ease.InOutSine))
                        .SetLoops(-1);
                });
            }
            return t;
        }

        public void Hide()
        {
            glowLoop?.Kill();
            transform.DOKill();
            transform.localScale = Vector3.zero;
        }
    }
}
