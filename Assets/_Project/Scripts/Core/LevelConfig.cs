using UnityEngine;

namespace FlipStrike
{
    /// <summary>Data for one level. Only Level 1 is played; Level 2 feeds the "next level" card.</summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Flip Strike/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Min(1)] public int levelNumber = 1;
        [Min(1)] public int flipsNeeded = 2;
        [Min(1f)] public float timeLimit = 30f;

        [Tooltip("Target drift speed in world units per second (1 unit = 100 px at 1080p).")]
        [Min(0f)] public float targetSpeed = 1.2f;

        [Tooltip("Target outer diameter in pixels at 1920x1080.")]
        [Min(50f)] public float targetDiameter = 320f;

        [Tooltip("Readable labels for the Level Complete 'next level' card.")]
        public string speedLabel = "Slow";
        public string sizeLabel = "Large";

        [TextArea] public string hintText = "";

        /// <summary>Target radius in world units (camera maps 100 px to 1 unit).</summary>
        public float TargetRadiusWorld => targetDiameter * 0.5f / 100f;
    }
}
