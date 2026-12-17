using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Gameplay HUD: LEVEL x/5, flips, score, timer, plus the Ready-state prompt.
    /// Step 2 placeholder: plain text. Restyled with slots, plates and animation in Step 4.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text flipsText;
        [SerializeField] private GameObject readyPrompt;
        [SerializeField] private Color timerNormal = Color.white;
        [SerializeField] private Color timerWarning = new Color(1f, 0.176f, 0.333f); // #FF2D55
        [SerializeField] private int warningSeconds = 10;

        private void OnEnable()
        {
            game.StateChanged += OnStateChanged;
            game.LevelStarted += Refresh;
            game.Hit += OnHit;
            game.TimerTick += OnTimerTick;
        }

        private void OnDisable()
        {
            game.StateChanged -= OnStateChanged;
            game.LevelStarted -= Refresh;
            game.Hit -= OnHit;
            game.TimerTick -= OnTimerTick;
        }

        private void Start() => Refresh();

        private void Refresh()
        {
            levelText.text = $"LEVEL {game.CurrentLevel.levelNumber} / {game.TotalLevels}";
            scoreText.text = game.Score.ToString();
            flipsText.text = $"FLIPS {game.Flips} / {game.CurrentLevel.flipsNeeded}";
            OnTimerTick(game.DisplaySeconds);
        }

        private void OnStateChanged(GameState state)
        {
            if (readyPrompt != null) readyPrompt.SetActive(state == GameState.Ready);
        }

        private void OnHit(Vector2 _, int flips, int score)
        {
            flipsText.text = $"FLIPS {flips} / {game.CurrentLevel.flipsNeeded}";
            scoreText.text = score.ToString();
        }

        private void OnTimerTick(int seconds)
        {
            timerText.text = seconds.ToString();
            timerText.color = seconds <= warningSeconds && game.State == GameState.Playing ? timerWarning : timerNormal;
        }
    }
}
