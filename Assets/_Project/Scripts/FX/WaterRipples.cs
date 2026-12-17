using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Feeds ripple rings to the water shader (FlipStrike/Water) as world-space globals.
    /// Spawns soft ambient ripples so the water never looks static, a faint wake behind the target,
    /// and exposes <see cref="Spawn"/> for hit / miss splashes.
    /// </summary>
    public class WaterRipples : MonoBehaviour
    {
        private const int MaxRipples = 16;
        private static readonly int RipplesId = Shader.PropertyToID("_FS_Ripples");
        private static readonly int CountId = Shader.PropertyToID("_FS_RippleCount");
        private static readonly int TimeId = Shader.PropertyToID("_FS_Time");

        [SerializeField] private TargetMover target;

        [Header("Ambient")]
        [SerializeField] private Rect ambientArea = new Rect(-9f, -5f, 18f, 10f);
        [SerializeField] private Vector2 ambientInterval = new Vector2(0.9f, 2.2f);
        [SerializeField] private Vector2 ambientStrength = new Vector2(0.18f, 0.32f);

        [Header("Target wake")]
        [SerializeField] private float wakeInterval = 0.85f;
        [SerializeField] private float wakeStrength = 0.28f;

        private readonly Vector4[] ripples = new Vector4[MaxRipples];
        private int next;
        private float nextAmbientAt;
        private float nextWakeAt;

        private void OnEnable()
        {
            for (int i = 0; i < MaxRipples; i++) ripples[i] = new Vector4(0, 0, -100f, 0);
            Push();
        }

        /// <summary>Start a ripple ring at a world position. Strength ~0.2 subtle, ~1 big splash.</summary>
        public void Spawn(Vector2 worldPos, float strength = 1f)
        {
            ripples[next] = new Vector4(worldPos.x, worldPos.y, Time.time, strength);
            next = (next + 1) % MaxRipples;
        }

        private void Update()
        {
            float now = Time.time;

            if (now >= nextAmbientAt)
            {
                var pos = new Vector2(Random.Range(ambientArea.xMin, ambientArea.xMax),
                                      Random.Range(ambientArea.yMin, ambientArea.yMax));
                Spawn(pos, Random.Range(ambientStrength.x, ambientStrength.y));
                nextAmbientAt = now + Random.Range(ambientInterval.x, ambientInterval.y);
            }

            if (target != null && now >= nextWakeAt)
            {
                // Ring sits just behind the target's rim so it reads as the target pushing water.
                Spawn(target.Position, wakeStrength);
                nextWakeAt = now + wakeInterval;
            }

            Push();
        }

        private void Push()
        {
            Shader.SetGlobalVectorArray(RipplesId, ripples);
            Shader.SetGlobalFloat(CountId, MaxRipples);
            Shader.SetGlobalFloat(TimeId, Time.time);
        }
    }
}
