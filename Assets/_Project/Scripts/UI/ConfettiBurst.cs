using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>
    /// UI confetti/streamers made from small rectangles animated with DOTween (no imported VFX):
    /// each piece shoots up and out, then falls with a flutter (scaleX flip) and spin.
    /// </summary>
    public class ConfettiBurst : MonoBehaviour
    {
        [SerializeField] private Image[] pieces;
        [SerializeField] private Color[] colors =
        {
            new Color(0.776f, 1f, 0.239f),  // lime
            new Color(1f, 0.788f, 0.235f),  // gold
            new Color(1f, 0.29f, 0.11f),    // orange
            Color.white,
            new Color(0.373f, 0.827f, 1f)   // cyan
        };
        [SerializeField] private Vector2 spread = new Vector2(1100f, 520f);
        [SerializeField] private float duration = 1.8f;

        private Sequence[] seqs;

        private void Awake()
        {
            seqs = new Sequence[pieces.Length];
            foreach (var p in pieces) p.gameObject.SetActive(false);
        }

        public void Burst()
        {
            Stop();
            for (int i = 0; i < pieces.Length; i++)
            {
                var p = pieces[i];
                var rt = p.rectTransform;
                p.gameObject.SetActive(true);
                p.color = colors[Random.Range(0, colors.Length)];
                rt.anchoredPosition = Vector2.zero;
                rt.localScale = Vector3.one * Random.Range(0.7f, 1.2f);
                rt.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

                float side = Random.Range(-1f, 1f);
                float upT = Random.Range(0.35f, 0.55f);
                var peak = new Vector2(side * spread.x * 0.5f, Random.Range(0.35f, 1f) * spread.y);
                var land = new Vector2(peak.x * Random.Range(1.1f, 1.4f), peak.y - Random.Range(500f, 800f));
                float fall = duration - upT;

                seqs[i] = DOTween.Sequence().SetLink(p.gameObject)
                    .Append(rt.DOAnchorPos(peak, upT).SetEase(Ease.OutCubic))
                    .Append(rt.DOAnchorPosY(land.y, fall).SetEase(Ease.InQuad))
                    .Join(rt.DOAnchorPosX(land.x, fall).SetEase(Ease.OutSine))
                    .Insert(0f, rt.DOLocalRotate(new Vector3(0, 0, Random.Range(360f, 900f) * Mathf.Sign(side)), duration, RotateMode.FastBeyond360).SetEase(Ease.OutQuad))
                    .Insert(upT, rt.DOScaleX(-rt.localScale.x, 0.18f).SetLoops(Mathf.RoundToInt(fall / 0.18f), LoopType.Yoyo).SetEase(Ease.InOutSine))
                    .Insert(duration - 0.45f, p.DOFade(0f, 0.45f))
                    .OnComplete(() => p.gameObject.SetActive(false));
            }
        }

        public void Stop()
        {
            if (seqs == null) seqs = new Sequence[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                seqs[i]?.Kill();
                pieces[i].gameObject.SetActive(false);
            }
        }
    }
}
