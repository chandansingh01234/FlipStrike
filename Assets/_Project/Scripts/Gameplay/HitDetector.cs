using UnityEngine;

namespace FlipStrike
{
    /// <summary>Circular hit test against the target's outer ring, with a small forgiving margin.</summary>
    public class HitDetector : MonoBehaviour
    {
        [SerializeField] private TargetMover target;
        [Tooltip("Extra radius (world units) so near-edge landings still count.")]
        [SerializeField] private float forgiveness = 0.08f;

        public bool IsHit(Vector2 worldPos)
        {
            if (target == null) return false;
            float r = target.Radius + forgiveness;
            return (worldPos - target.Position).sqrMagnitude <= r * r;
        }
    }
}
