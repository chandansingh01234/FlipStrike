using System;
using DG.Tweening;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Owns the game state, timer, flips and score. Views and FX only listen to its events.
    /// Ready --Space--> Playing --(flips goal OR timer 0)--> LevelComplete --Space--> Playing
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const int PointsPerFlip = 100;
        public const int BonusPerSecond = 10;

        [Header("Levels (index 0 = Level 1)")]
        [SerializeField] private LevelConfig[] levels;
        [SerializeField] private int playLevelIndex = 0;

        [Tooltip("Safety fallback: Space can restart after this many seconds even if the Level Complete view never unlocks it.")]
        [SerializeField] private float restartLockSeconds = 4f;

        public GameState State { get; private set; } = GameState.Ready;
        public LevelConfig CurrentLevel => levels[playLevelIndex];
        public LevelConfig NextLevel => playLevelIndex + 1 < levels.Length ? levels[playLevelIndex + 1] : null;
        public int TotalLevels => levels.Length;
        public int Flips { get; private set; }
        public int Score { get; private set; }
        public float TimeLeft { get; private set; }
        public LevelResult LastResult { get; private set; }

        /// <summary>Whole seconds shown on the timer (ceil, so "30" shows for the first second).</summary>
        public int DisplaySeconds => Mathf.CeilToInt(TimeLeft);

        public event Action<GameState> StateChanged;
        public event Action LevelStarted;
        /// <summary>World position of the hit, flips done, new score.</summary>
        public event Action<Vector2, int, int> Hit;
        /// <summary>World position of the miss.</summary>
        public event Action<Vector2> Missed;
        /// <summary>Fires once per whole second change with the new displayed seconds.</summary>
        public event Action<int> TimerTick;
        public event Action<LevelResult> LevelEnded;

        private int lastDisplaySeconds;
        private float restartAllowedAt;
        private bool restartUnlocked;

        private void Awake()
        {
            // Enough room for confetti + HUD + FX without DOTween resizing mid-game.
            DOTween.SetTweensCapacity(1000, 250);

            if (levels == null || levels.Length == 0)
            {
                Debug.LogError("GameManager: no LevelConfig assets assigned.", this);
                enabled = false;
                return;
            }
            TimeLeft = CurrentLevel.timeLimit;
            lastDisplaySeconds = DisplaySeconds;
        }

        private void Start() => SetState(GameState.Ready);

        private void Update()
        {
            if (State != GameState.Playing) return;

            TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);

            int shown = DisplaySeconds;
            if (shown != lastDisplaySeconds)
            {
                lastDisplaySeconds = shown;
                TimerTick?.Invoke(shown);
            }

            if (TimeLeft <= 0f) EndLevel(completedByFlips: false);
        }

        /// <summary>Space: start from Ready, or replay from Level Complete. Ignored while playing.</summary>
        public void RequestStart()
        {
            if (State == GameState.Playing) return;
            if (State == GameState.LevelComplete && !restartUnlocked && Time.unscaledTime < restartAllowedAt) return;
            StartLevel();
        }

        /// <summary>Called by the Level Complete screen once its panel has finished entering.</summary>
        public void UnlockRestart() => restartUnlocked = true;

        public void RegisterHit(Vector2 worldPos)
        {
            if (State != GameState.Playing) return;

            Flips++;
            Score += PointsPerFlip;
            Hit?.Invoke(worldPos, Flips, Score);

            if (Flips >= CurrentLevel.flipsNeeded) EndLevel(completedByFlips: true);
        }

        public void RegisterMiss(Vector2 worldPos)
        {
            if (State != GameState.Playing) return;
            Missed?.Invoke(worldPos);
        }

        private void StartLevel()
        {
            Flips = 0;
            Score = 0;
            TimeLeft = CurrentLevel.timeLimit;
            lastDisplaySeconds = DisplaySeconds;
            SetState(GameState.Playing);
            LevelStarted?.Invoke();
            TimerTick?.Invoke(lastDisplaySeconds);
        }

        private void EndLevel(bool completedByFlips)
        {
            int secondsLeft = completedByFlips ? Mathf.FloorToInt(TimeLeft) : 0;
            int bonus = completedByFlips ? secondsLeft * BonusPerSecond : 0;

            LastResult = new LevelResult(CurrentLevel.levelNumber, Flips, CurrentLevel.flipsNeeded,
                                         Flips * PointsPerFlip, secondsLeft, bonus, completedByFlips);
            Score = LastResult.Total;
            restartAllowedAt = Time.unscaledTime + restartLockSeconds;
            restartUnlocked = false;

            SetState(GameState.LevelComplete);
            LevelEnded?.Invoke(LastResult);
        }

        private void SetState(GameState next)
        {
            State = next;
            StateChanged?.Invoke(next);
        }
    }
}
