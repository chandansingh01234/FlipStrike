using TMPro;
using UnityEditor;
using UnityEngine;
using static UnityEngine.ParticleSystem;

namespace FlipStrike.EditorTools
{
    /// <summary>Hit / miss feedback objects: particle bursts, shockwave rings, popups, banner.</summary>
    public static partial class FlipStrikeSetup
    {
        private static void BuildFx(Transform fxGroup, Transform hud, GameManager gm, WaterRipples ripples,
                                    TargetMover mover, Transform targetBody, SpriteRenderer flash, Transform cam)
        {
            var mat = ParticleMaterial();
            var white = new Color(1, 1, 1, 1);
            var foam = new Color(0.75f, 0.95f, 1f, 1f);

            // Splash: droplets thrown outward from the target, slowing as they fly (seen from above).
            var hitSplash = Burst("HitSplash", fxGroup, mat, 40, new Vector2(3f, 9.5f), new Vector2(0.16f, 0.44f),
                                  new Vector2(0.35f, 0.65f), FadeGradient(white, foam), false, 3.2f, 20, 0.9f);
            // Sparks: lime / gold / white streaks - the "goal" celebration energy.
            var hitSparks = Burst("HitSparks", fxGroup, mat, 22, new Vector2(8f, 15f), new Vector2(0.09f, 0.15f),
                                  new Vector2(0.25f, 0.45f), FadeGradient(white, white), true, 4f, 21, 1.2f);
            var sparkMain = hitSparks.main;
            sparkMain.startColor = new MinMaxGradient(Palette(Lime, Gold, Color.white)) { mode = ParticleSystemGradientMode.RandomColor };
            // Miss: a small, quick splash.
            var missSplash = Burst("MissSplash", fxGroup, mat, 12, new Vector2(1.8f, 4.5f), new Vector2(0.07f, 0.18f),
                                   new Vector2(0.28f, 0.42f), FadeGradient(new Color(1, 1, 1, 0.85f), foam), false, 3f, 20, 0.15f);

            // Shockwave ring pool.
            var shocks = new SpriteRenderer[4];
            for (int i = 0; i < shocks.Length; i++)
            {
                shocks[i] = NewSprite($"Shockwave_{i + 1}", fxGroup, LoadSprite("Ring"), Color.white, 15);
                shocks[i].gameObject.SetActive(false);
            }

            // Popup pool (world-space text so it follows the target's position exactly).
            var popups = new FloatingText[4];
            for (int i = 0; i < popups.Length; i++)
            {
                var go = new GameObject($"Popup_{i + 1}");
                go.transform.SetParent(fxGroup, false);
                var t = go.AddComponent<TextMeshPro>();
                t.font = s_Display;
                t.fontSharedMaterial = s_DisplayShadow;
                t.fontSize = 13f;
                t.alignment = TextAlignmentOptions.Center;
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.rectTransform.sizeDelta = new Vector2(6f, 2f);
                t.sortingOrder = 40;
                var ft = go.AddComponent<FloatingText>();
                Set(ft, "text", t);
                popups[i] = ft;
            }

            // STRIKE! banner just below the timer badge.
            var banner = Txt((RectTransform)hud, "HitBanner", "STRIKE!", s_Display, 150, Lime, TextAlignmentOptions.Center,
                             new Vector2(0.5f, 1), new Vector2(0, -214), new Vector2(900, 170));
            banner.fontStyle = FontStyles.Italic;
            banner.fontSharedMaterial = s_DisplayShadow;
            banner.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            banner.rectTransform.anchoredPosition = new Vector2(0, -214 - 85);

            var fx = new GameObject("FXController").AddComponent<FXController>();
            fx.transform.SetParent(fxGroup, false);
            Set(fx, "game", gm);
            Set(fx, "ripples", ripples);
            Set(fx, "target", mover);
            Set(fx, "targetBody", targetBody);
            Set(fx, "targetFlash", flash);
            Set(fx, "hitSplash", hitSplash);
            Set(fx, "hitSparks", hitSparks);
            Set(fx, "hitCrown", BuildCrownSplash(fxGroup, mat));
            Set(fx, "missSplash", missSplash);
            SetArray(fx, "shockwaves", shocks);
            SetArray(fx, "popups", popups);
            Set(fx, "banner", banner);
            Set(fx, "cameraRig", cam);
        }

        /// <summary>Sound hooks: one 2D AudioSource, placeholder clips synthesised at runtime.</summary>
        private static void BuildAudio(GameManager gm)
        {
            var go = new GameObject("--- AUDIO ---");
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            var hooks = go.AddComponent<SfxHooks>();
            Set(hooks, "game", gm);
            Set(hooks, "fx", Object.FindAnyObjectByType<FXController>());
            Set(hooks, "timer", Object.FindAnyObjectByType<TimerView>());
            Set(hooks, "levelComplete", Object.FindAnyObjectByType<LevelCompleteView>(FindObjectsInactive.Include));
            Set(hooks, "source", src);
        }

        private static ParticleSystem Burst(string name, Transform parent, Material mat, int count, Vector2 speed,
                                            Vector2 size, Vector2 life, Gradient overLife, bool stretch, float drag,
                                            int order, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = new MinMaxCurve(life.x, life.y);
            main.startSpeed = new MinMaxCurve(speed.x, speed.y);
            main.startSize = new MinMaxCurve(size.x, size.y);
            main.startColor = Color.white;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;
            main.maxParticles = 128;

            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new Burst(0f, (short)count) });

            var sh = ps.shape;
            sh.enabled = true;
            sh.shapeType = ParticleSystemShapeType.Circle;
            sh.radius = radius;
            sh.radiusThickness = 0.15f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = overLife;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0.15f)));

            var lv = ps.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.drag = drag;
            lv.multiplyDragByParticleSize = false;
            lv.multiplyDragByParticleVelocity = true;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.sortingOrder = order;
            if (stretch)
            {
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = 0.05f;
                r.lengthScale = 1.5f;
            }
            return ps;
        }

        private static Gradient FadeGradient(Color start, Color end)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) },
                      new[] { new GradientAlphaKey(start.a, 0f), new GradientAlphaKey(start.a * 0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        /// <summary>Gradient used with RandomColor mode: picks one of the colours per particle.</summary>
        private static Gradient Palette(Color a, Color b, Color c)
        {
            var g = new Gradient { mode = GradientMode.Fixed };
            g.SetKeys(new[] { new GradientColorKey(a, 0.33f), new GradientColorKey(b, 0.66f), new GradientColorKey(c, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        private static Material ParticleMaterial()
        {
            const string path = Root + "/Materials/Particle.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(SpritesDir + "/Circle.png");
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
