using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Hit and miss feedback. Listens to GameManager; never blocks input or slows the game.
    /// Hit  = target squash + flash, water splash + sparks, shockwave rings, "+100", STRIKE! banner, small shake.
    /// Miss = small splash + ripple at the landing point and a quick "MISS".
    /// </summary>
    public class FXController : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private WaterRipples ripples;
        [SerializeField] private TargetMover target;

        [Header("Target juice")]
        [SerializeField] private Transform targetBody;
        [SerializeField] private SpriteRenderer targetFlash;

        [Header("Particles")]
        [SerializeField] private ParticleSystem hitSplash;
        [SerializeField] private ParticleSystem hitSparks;
        [SerializeField] private ParticleSystem hitCrown;
        [SerializeField] private ParticleSystem missSplash;

        [Header("Pools")]
        [SerializeField] private SpriteRenderer[] shockwaves;
        [SerializeField] private FloatingText[] popups;

        [Header("Banner (UI)")]
        [SerializeField] private TMP_Text banner;
        [SerializeField] private string[] bannerWords = { "STRIKE!", "NICE ONE!", "BULLSEYE!" };

        [Header("Shake")]
        [SerializeField] private Transform cameraRig;
        [SerializeField] private float shakeStrength = 0.12f;

        [Header("Colours")]
        [SerializeField] private Color scoreColor = new Color(1f, 0.788f, 0.235f);   // gold
        [SerializeField] private Color missColor = new Color(1f, 1f, 1f, 0.85f);
        [SerializeField] private Color shockColor = Color.white;
        [SerializeField] private Color shockColor2 = new Color(0.776f, 1f, 0.239f);  // lime

        [Tooltip("Keep popups inside this world rect so they never slide under the HUD.")]
        [SerializeField] private Rect popupArea = new Rect(-8.5f, -3.4f, 17f, 6.6f);

        private int nextShock, nextPopup, hitCount;
        private Vector3 camHome;

        private void Awake()
        {
            if (cameraRig != null) camHome = cameraRig.localPosition;
            if (banner != null) banner.gameObject.SetActive(false);
            foreach (var s in shockwaves) s.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            game.Hit += OnHit;
            game.Missed += OnMiss;
            game.LevelStarted += OnLevelStarted;
            game.LevelEnded += OnLevelEnded;
        }

        private void OnDisable()
        {
            game.Hit -= OnHit;
            game.Missed -= OnMiss;
            game.LevelStarted -= OnLevelStarted;
            game.LevelEnded -= OnLevelEnded;
        }

        [SerializeField] private Color goColor = Color.white;
        [SerializeField] private Color timeUpColor = new Color(1f, 0.176f, 0.333f);   // #FF2D55
        [SerializeField] private Color bannerColor = new Color(0.776f, 1f, 0.239f);   // lime

        [Header("Streak (back-to-back hits, no miss in between)")]
        [SerializeField] private Color streakColor = new Color(1f, 0.788f, 0.235f);   // gold

        /// <summary>Consecutive hits without a miss. Fires on every hit (1, 2, ...) and with 0 on a miss.</summary>
        public event System.Action<int> StreakChanged;
        public int Streak { get; private set; }

        private void OnLevelStarted()
        {
            hitCount = 0;
            Streak = 0;
            Banner("GO!", goColor);
        }

        /// <summary>Time ran out: a short red beat so the ending reads clearly before the result card.</summary>
        private void OnLevelEnded(LevelResult r)
        {
            if (!r.CompletedByFlips) Banner("TIME'S UP!", timeUpColor);
        }

        private void OnHit(Vector2 clickPos, int flips, int score)
        {
            Vector2 c = target.Position; // celebrate on the target, not the exact click point

            // 1. Target squash + white flash (impact frame).
            targetBody.DOKill(complete: true);
            DOTween.Sequence().SetLink(targetBody.gameObject)
                .Append(targetBody.DOScale(new Vector3(1.18f, 0.84f, 1f), 0.06f).SetEase(Ease.OutQuad))
                .Append(targetBody.DOScale(new Vector3(0.92f, 1.08f, 1f), 0.09f).SetEase(Ease.InOutQuad))
                .Append(targetBody.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutElastic, 1.2f, 0.4f));
            targetFlash.DOKill();
            targetFlash.color = new Color(1, 1, 1, 0.9f);
            targetFlash.DOFade(0f, 0.25f).SetEase(Ease.OutQuad).SetLink(targetFlash.gameObject);

            // 2. Splash + sparks + water rings.
            Emit(hitSplash, c);
            Emit(hitSparks, c);
            Emit(hitCrown, c);
            ripples.Spawn(c, 1.2f);
            Shock(c, 0f, shockColor, 2.6f);
            Shock(c, 0.08f, shockColor2, 2.0f);

            // 3. "+100" rising from above the target.
            float r = target.Radius;
            Vector3 pp = ClampPopup(new Vector2(c.x, c.y + r + 0.35f));
            NextPopup().PlayScore($"+{GameManager.PointsPerFlip}", pp, scoreColor);

            // 4. Short banner below the timer (never over the middle for long).
            Streak++;
            if (Streak >= 2)
            {
                // Bonus: back-to-back streak - gold banner, a third (gold) shockwave, extra sparks, bigger kick.
                Banner($"{Streak}X STREAK!", streakColor);
                Shock(c, 0.16f, streakColor, 3.4f);
                DOVirtual.DelayedCall(0.12f, () => Emit(hitSparks, c)).SetLink(gameObject);
                ripples.Spawn(c, 1.6f);
            }
            else
            {
                Banner(bannerWords[hitCount % bannerWords.Length], bannerColor);
            }
            hitCount++;
            StreakChanged?.Invoke(Streak);

            // 7. Small shake (a bit bigger on a streak).
            Shake(Streak >= 2 ? shakeStrength * 1.6f : shakeStrength, 0.3f);
        }

        private void OnMiss(Vector2 pos)
        {
            if (Streak > 0) { Streak = 0; StreakChanged?.Invoke(0); }
            Emit(missSplash, pos);
            ripples.Spawn(pos, 0.7f);
            NextPopup().PlayMiss("MISS", ClampPopup(pos + new Vector2(0, 0.45f)), missColor);
        }

        private static void Emit(ParticleSystem ps, Vector2 pos)
        {
            if (ps == null) return;
            ps.transform.position = new Vector3(pos.x, pos.y, ps.transform.position.z);
            ps.Play(true);
        }

        private void Shock(Vector2 pos, float delay, Color color, float endScale)
        {
            if (shockwaves.Length == 0) return;
            var s = shockwaves[nextShock];
            nextShock = (nextShock + 1) % shockwaves.Length;
            float d = target.Radius * 2f;
            s.DOKill();
            s.transform.DOKill();
            s.gameObject.SetActive(true);
            s.transform.position = new Vector3(pos.x, pos.y, 0);
            s.transform.localScale = Vector3.one * d * 0.9f;
            s.color = new Color(color.r, color.g, color.b, 0f);
            DOTween.Sequence().SetLink(s.gameObject).SetDelay(delay)
                .Append(s.DOFade(0.95f, 0.04f))
                .Join(s.transform.DOScale(d * endScale, 0.55f).SetEase(Ease.OutCubic))
                .Insert(0.12f, s.DOFade(0f, 0.43f).SetEase(Ease.InQuad))
                .OnComplete(() => s.gameObject.SetActive(false));
        }

        private FloatingText NextPopup()
        {
            for (int i = 0; i < popups.Length; i++)
            {
                var p = popups[(nextPopup + i) % popups.Length];
                if (!p.Busy) { nextPopup = (nextPopup + i + 1) % popups.Length; return p; }
            }
            var any = popups[nextPopup];
            nextPopup = (nextPopup + 1) % popups.Length;
            return any;
        }

        private Vector3 ClampPopup(Vector2 p)
        {
            p.x = Mathf.Clamp(p.x, popupArea.xMin, popupArea.xMax);
            p.y = Mathf.Clamp(p.y, popupArea.yMin, popupArea.yMax - 1.2f); // leave room to rise
            return new Vector3(p.x, p.y, 0);
        }

        private void Banner(string word, Color color)
        {
            if (banner == null) return;
            banner.color = color;
            var t = banner.transform;
            banner.DOKill();
            t.DOKill();
            banner.text = word;
            banner.gameObject.SetActive(true);
            banner.alpha = 0f;
            t.localScale = Vector3.one * 1.7f;
            DOTween.Sequence().SetLink(banner.gameObject)
                .Append(banner.DOFade(1f, 0.08f))
                .Join(t.DOScale(1f, 0.2f).SetEase(Ease.OutBack, 2.5f))
                .AppendInterval(0.28f)
                .Append(t.DOScale(1.12f, 0.22f).SetEase(Ease.InQuad))
                .Join(banner.DOFade(0f, 0.22f).SetEase(Ease.InQuad))
                .OnComplete(() => banner.gameObject.SetActive(false));
        }

        private void Shake(float strength, float duration)
        {
            if (cameraRig == null) return;
            cameraRig.DOKill(complete: true);
            cameraRig.localPosition = camHome;
            cameraRig.DOShakePosition(duration, new Vector3(strength, strength, 0), 18, 90, false, true)
                     .SetLink(cameraRig.gameObject)
                     .OnComplete(() => cameraRig.localPosition = camHome);
        }
    }
}
