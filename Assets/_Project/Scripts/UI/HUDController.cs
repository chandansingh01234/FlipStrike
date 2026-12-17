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
        [SerializeField] private GameObject readyPrompt;

        private void OnEnable()
        {
            game.StateChanged += OnStateChanged;
            game.LevelStarted += ResetHud;
            game.Hit += OnHit;
            game.TimerTick += timer.Tick;
            game.LevelEnded += OnLevelEnded;
        }

        private void OnDisable()
        {
            game.StateChanged -= OnStateChanged;
            game.LevelStarted -= ResetHud;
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

        private void OnStateChanged(GameState state)
        {
            if (readyPrompt != null) readyPrompt.SetActive(state == GameState.Ready);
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
