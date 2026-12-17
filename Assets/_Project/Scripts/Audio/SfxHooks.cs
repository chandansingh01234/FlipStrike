using UnityEngine;
using UnityEngine.InputSystem;

namespace FlipStrike
{
    /// <summary>
    /// Sound hooks with placeholder timing. Every gameplay moment that should make a sound is wired here
    /// from existing events; each slot can take a real clip later, otherwise a synthesised placeholder
    /// (<see cref="SfxSynth"/>) is used. Press M to mute.
    /// </summary>
    public class SfxHooks : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private FXController fx;
        [SerializeField] private TimerView timer;
        [SerializeField] private LevelCompleteView levelComplete;
        [SerializeField] private AudioSource source;
        [SerializeField, Range(0f, 1f)] private float volume = 0.7f;

        [Header("Optional real clips (leave empty to use the synthesised placeholders)")]
        [SerializeField] private AudioClip hit;
        [SerializeField] private AudioClip streak;
        [SerializeField] private AudioClip splash;
        [SerializeField] private AudioClip miss;
        [SerializeField] private AudioClip tick;
        [SerializeField] private AudioClip go;
        [SerializeField] private AudioClip complete;
        [SerializeField] private AudioClip timeUp;
        [SerializeField] private AudioClip countdownBeep;
        [SerializeField] private AudioClip countdownGo;
        [SerializeField] private AudioClip countTick;

        private bool muted;
        private float lastCountTick;

        private void Awake()
        {
            hit = hit ? hit : SfxSynth.Hit();
            streak = streak ? streak : SfxSynth.Streak();
            splash = splash ? splash : SfxSynth.Splash();
            miss = miss ? miss : SfxSynth.Miss();
            tick = tick ? tick : SfxSynth.Tick();
            go = go ? go : SfxSynth.Whistle();
            complete = complete ? complete : SfxSynth.Fanfare();
            timeUp = timeUp ? timeUp : SfxSynth.Buzzer();
            countdownBeep = countdownBeep ? countdownBeep : SfxSynth.Beep(880f);
            countdownGo = countdownGo ? countdownGo : SfxSynth.Beep(1320f, 0.3f);
            countTick = countTick ? countTick : SfxSynth.CountUp();
        }

        private void OnEnable()
        {
            game.LevelStarted += OnLevelStarted;
            game.Hit += OnHit;
            fx.StreakChanged += OnStreak;
            game.Missed += OnMiss;
            game.LevelEnded += OnLevelEnded;
            timer.WarningTick += OnWarningTick;
            levelComplete.CountdownBeat += OnCountdownBeat;
            levelComplete.ScoreTick += OnScoreTick;
        }

        private void OnDisable()
        {
            game.LevelStarted -= OnLevelStarted;
            game.Hit -= OnHit;
            fx.StreakChanged -= OnStreak;
            game.Missed -= OnMiss;
            game.LevelEnded -= OnLevelEnded;
            timer.WarningTick -= OnWarningTick;
            levelComplete.CountdownBeat -= OnCountdownBeat;
            levelComplete.ScoreTick -= OnScoreTick;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame) muted = !muted;
        }

        private void OnLevelStarted() => Play(go);

        private void OnHit(Vector2 _, int flips, int score) => Play(splash, 0.8f);

        /// <summary>Fires on every hit with the current streak (0 = a miss broke it).</summary>
        private void OnStreak(int n)
        {
            if (n == 1) Play(hit);
            else if (n >= 2) Play(streak);
        }

        private void OnMiss(Vector2 _) { Play(miss); Play(splash, 0.4f); }

        private void OnLevelEnded(LevelResult r) => Play(r.CompletedByFlips ? complete : timeUp);

        private void OnWarningTick(int seconds) => Play(tick, seconds <= 3 ? 1f : 0.6f);

        /// <summary>3, 2, 1 -> short beep; 0 (GET READY) -> longer higher beep.</summary>
        private void OnCountdownBeat(int n) => Play(n > 0 ? countdownBeep : countdownGo);

        private void OnScoreTick()
        {
            // Rate-limit so fast count-ups make a quick rattle, not a buzz.
            if (Time.unscaledTime - lastCountTick < 0.045f) return;
            lastCountTick = Time.unscaledTime;
            Play(countTick, 0.5f);
        }

        private void Play(AudioClip clip, float scale = 1f)
        {
            if (muted || clip == null || source == null) return;
            source.PlayOneShot(clip, volume * scale);
        }
    }
}
