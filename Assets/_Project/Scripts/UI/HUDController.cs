using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Gameplay HUD with exactly the required elements: LEVEL x / 5, flip slots, score, timer.
    /// Only listens to GameManager events; each element animates itself.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private TMP_Text levelValue;
        [SerializeField] private FlipSlots flipSlots;
        [SerializeField] private ScoreView score;
        [SerializeField] private TimerView timer;
        [Tooltip("HUD blocks that kick in (scale pop, staggered) when a level starts.")]
        [SerializeField] private RectTransform[] introBlocks;

        private void OnEnable()
        {
            game.LevelStarted += ResetHud;
            game.LevelStarted += PlayIntro;
            game.Hit += OnHit;
            game.TimerTick += timer.Tick;
            game.LevelEnded += OnLevelEnded;
        }

        private void OnDisable()
        {
            game.LevelStarted -= ResetHud;
            game.LevelStarted -= PlayIntro;
            game.Hit -= OnHit;
            game.TimerTick -= timer.Tick;
            game.LevelEnded -= OnLevelEnded;
        }

        private void Start() => ResetHud();

        private void Update()
        {
            if (game.State == GameState.Playing)
                timer.SetFraction(game.TimeLeft / game.CurrentLevel.timeLimit);
        }

        private void ResetHud()
        {
            var level = game.CurrentLevel;
            levelValue.text = $"{level.levelNumber}<size=62%><color=#FFFFFF99> / {game.TotalLevels}</color></size>";
            flipSlots.Build(level.flipsNeeded);
            score.SetInstant(0);
            timer.ResetView(Mathf.CeilToInt(level.timeLimit));
        }

        /// <summary>Level start: each HUD block dips and pops back with overshoot, staggered left to right.</summary>
        private void PlayIntro()
        {
            for (int i = 0; i < introBlocks.Length; i++)
            {
                var b = introBlocks[i];
                b.DOKill(complete: true);
                DOTween.Sequence().SetLink(b.gameObject).SetDelay(i * 0.06f)
                    .Append(b.DOScale(0.82f, 0.08f).SetEase(Ease.OutQuad))
                    .Append(b.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.6f));
            }
        }

        /// <summary>Keep the HUD score in step with the final total (incl. time bonus) behind the result screen.</summary>
        private void OnLevelEnded(LevelResult r) => score.RollTo(r.Total, 1.2f);

        private void OnHit(Vector2 _, int flips, int newScore)
        {
            flipSlots.Fill(flips);
            score.RollTo(newScore);
        }
    }
}
