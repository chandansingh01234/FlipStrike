using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Placeholder sound effects synthesised in code at startup (no imported audio).
    /// Each clip is short PCM built from sine/triangle/square tones, pitch sweeps and filtered noise.
    /// Swap any of them for real recordings by assigning a clip on <see cref="SfxHooks"/>.
    /// </summary>
    public static class SfxSynth
    {
        private const int Rate = 44100;

        public static AudioClip Hit() => Build("sfx_hit", 0.5f, (t, i) =>
        {
            // Bright two-note "ding" (C6 -> G6) over a short splash of noise.
            float a = Tone(t, 1046.5f, 0.00f, 0.32f) + Tone(t, 1568f, 0.07f, 0.4f) * 0.9f;
            float splash = Noise(i) * Env(t, 0f, 0.003f, 0.16f) * 0.25f;
            return a * 0.45f + splash;
        });

        public static AudioClip Streak() => Build("sfx_streak", 0.6f, (t, i) =>
            (Tone(t, 1318.5f, 0.0f, 0.3f) + Tone(t, 1568f, 0.06f, 0.3f) + Tone(t, 2093f, 0.12f, 0.45f)) * 0.33f);

        public static AudioClip Splash() => Build("sfx_splash", 0.35f, (t, i) => LowNoise(i, 0.25f) * Env(t, 0f, 0.004f, 0.22f) * 0.6f);

        public static AudioClip Miss() => Build("sfx_miss", 0.25f, (t, i) =>
        {
            // Soft "bloop": sine sweeping down, plus a little water.
            float f = Mathf.Lerp(320f, 120f, t / 0.25f);
            float s = Mathf.Sin(2f * Mathf.PI * f * t) * Env(t, 0f, 0.005f, 0.2f);
            return s * 0.45f + LowNoise(i, 0.2f) * Env(t, 0f, 0.003f, 0.12f) * 0.2f;
        });

        public static AudioClip Tick() => Build("sfx_tick", 0.07f, (t, i) => Mathf.Sin(2f * Mathf.PI * 1200f * t) * Env(t, 0f, 0.001f, 0.05f) * 0.5f);

        public static AudioClip Whistle() => Build("sfx_go", 0.4f, (t, i) =>
        {
            // Referee-style whistle: high tone with fast vibrato.
            float f = 2300f + Mathf.Sin(2f * Mathf.PI * 32f * t) * 120f;
            return Mathf.Sin(2f * Mathf.PI * f * t) * Env(t, 0f, 0.02f, 0.35f) * 0.3f;
        });

        public static AudioClip Fanfare() => Build("sfx_complete", 0.9f, (t, i) =>
            (Tone(t, 523.25f, 0.0f, 0.25f) + Tone(t, 659.25f, 0.11f, 0.25f) +
             Tone(t, 783.99f, 0.22f, 0.25f) + Tone(t, 1046.5f, 0.33f, 0.55f) * 1.2f) * 0.32f);

        public static AudioClip Buzzer() => Build("sfx_timeup", 0.55f, (t, i) =>
        {
            float sq = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 150f * t)) * 0.5f + Mathf.Sin(2f * Mathf.PI * 300f * t) * 0.3f;
            return sq * Env(t, 0f, 0.01f, 0.5f) * 0.22f;
        });

        public static AudioClip Beep(float freq, float len = 0.14f) => Build($"sfx_beep_{freq:0}", len + 0.05f, (t, i) =>
            Triangle(freq * t) * Env(t, 0f, 0.004f, len) * 0.4f);

        public static AudioClip CountUp() => Build("sfx_count", 0.04f, (t, i) => Mathf.Sin(2f * Mathf.PI * 1800f * t) * Env(t, 0f, 0.001f, 0.03f) * 0.25f);

        // ------------------------------------------------------------ building blocks

        private delegate float SampleFn(float t, int i);

        private static AudioClip Build(string name, float seconds, SampleFn fn)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(fn(i / (float)Rate, i), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A note starting at <paramref name="start"/> with a plucky envelope (sine + a bit of triangle).</summary>
        private static float Tone(float t, float freq, float start, float decay)
        {
            float lt = t - start;
            if (lt < 0f) return 0f;
            float s = Mathf.Sin(2f * Mathf.PI * freq * lt) * 0.75f + Triangle(freq * lt) * 0.25f;
            return s * Env(lt, 0f, 0.004f, decay);
        }

        /// <summary>Attack then exponential-style decay; zero after attack + decay.</summary>
        private static float Env(float t, float start, float attack, float decay)
        {
            float lt = t - start;
            if (lt < 0f) return 0f;
            if (lt < attack) return lt / attack;
            float d = (lt - attack) / decay;
            return d >= 1f ? 0f : (1f - d) * (1f - d);
        }

        private static float Triangle(float phase)
        {
            float p = phase - Mathf.Floor(phase);
            return 4f * Mathf.Abs(p - 0.5f) - 1f;
        }

        private static uint s_Seed = 22222u;
        private static float Noise(int i)
        {
            s_Seed ^= s_Seed << 13; s_Seed ^= s_Seed >> 17; s_Seed ^= s_Seed << 5;
            return (s_Seed / (float)uint.MaxValue) * 2f - 1f;
        }

        private static float s_Low;
        /// <summary>One-pole low-passed noise (softer, more "watery").</summary>
        private static float LowNoise(int i, float k)
        {
            if (i == 0) s_Low = 0f;
            s_Low += (Noise(i) - s_Low) * k;
            return s_Low * 2.2f;
        }
    }
}
