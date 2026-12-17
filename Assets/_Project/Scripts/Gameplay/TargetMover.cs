using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Drifts the target around the play area like something floating: it wanders towards
    /// random points with smoothed velocity (no straight-line ping-pong), plus a gentle bob.
    /// The whole disc always stays inside <see cref="playArea"/>, clear of the HUD bands.
    /// </summary>
    public class TargetMover : MonoBehaviour
    {
        [Tooltip("Area the whole target disc must stay inside (world units; 1 unit = 100 px).")]
        [SerializeField] private Rect playArea = new Rect(-7.4f, -3.4f, 14.8f, 6.8f);
        [SerializeField] private Transform visual;

        [Header("Wander")]
        [SerializeField] private float arriveDistance = 0.6f;
        [SerializeField] private float steerSmoothTime = 0.9f;
        [SerializeField] private float minLegDistance = 3.5f;

        [Header("Bob")]
        [SerializeField] private float bobScale = 0.03f;
        [SerializeField] private float bobSpeed = 1.6f;
        [SerializeField] private float wobbleDegrees = 4f;

        public float Radius { get; private set; } = 1.6f;
        public Vector2 Position => transform.position;

        private float speed = 1.2f;
        private Vector2 goal;
        private Vector2 velocity;
        private Vector2 smoothVelRef;
        private float bobPhase;

        public void Configure(LevelConfig level)
        {
            Radius = level.TargetRadiusWorld;
            speed = level.targetSpeed;
            transform.localScale = Vector3.one * (Radius * 2f);
        }

        /// <summary>Snap back to the centre and pick a fresh heading (used on replay).</summary>
        public void ResetPosition()
        {
            transform.position = playArea.center;
            velocity = smoothVelRef = Vector2.zero;
            PickGoal();
        }

        /// <summary>Hold the target at a spot (bob/wobble continue). Used for the Ready state.</summary>
        public void Park(Vector2 worldPos)
        {
            parked = true;
            transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
            velocity = smoothVelRef = Vector2.zero;
        }

        public void Release()
        {
            parked = false;
            PickGoal();
        }

        private bool parked;

        private void OnEnable()
        {
            bobPhase = Random.value * 10f;
            PickGoal();
        }

        private void Update()
        {
            Animate();
            if (parked) return;

            Vector2 pos = transform.position;
            if ((goal - pos).sqrMagnitude < arriveDistance * arriveDistance) PickGoal();

            Vector2 desired = (goal - pos).normalized * speed;
            velocity = Vector2.SmoothDamp(velocity, desired, ref smoothVelRef, steerSmoothTime);
            pos += velocity * Time.deltaTime;

            Rect inner = InnerArea();
            pos.x = Mathf.Clamp(pos.x, inner.xMin, inner.xMax);
            pos.y = Mathf.Clamp(pos.y, inner.yMin, inner.yMax);
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        }

        private void Animate()
        {
            if (visual == null) return;
            bobPhase += Time.deltaTime * bobSpeed;
            float s = 1f + Mathf.Sin(bobPhase) * bobScale;
            visual.localScale = new Vector3(s, s, 1f);
            visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(bobPhase * 0.7f) * wobbleDegrees);
        }

        private Rect InnerArea()
        {
            return new Rect(playArea.xMin + Radius, playArea.yMin + Radius,
                            Mathf.Max(0f, playArea.width - Radius * 2f),
                            Mathf.Max(0f, playArea.height - Radius * 2f));
        }

        private void PickGoal()
        {
            Rect inner = InnerArea();
            Vector2 pos = transform.position;
            for (int i = 0; i < 8; i++)
            {
                goal = new Vector2(Random.Range(inner.xMin, inner.xMax), Random.Range(inner.yMin, inner.yMax));
                if ((goal - pos).sqrMagnitude >= minLegDistance * minLegDistance) break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(playArea.center, playArea.size);
        }
    }
}
