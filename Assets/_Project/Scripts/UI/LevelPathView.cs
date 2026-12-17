using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace FlipStrike
{
    /// <summary>Levels 1-5 as connected nodes: completed levels done, the next one highlighted, the rest locked.</summary>
    public class LevelPathView : MonoBehaviour
    {
        [SerializeField] private LevelNode[] nodes;
        [SerializeField] private Image[] connectorFills; // between node i and i+1; Filled Horizontal

        /// <param name="completedLevel">Level just finished (1-based).</param>
        public void Setup(int completedLevel)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                int level = i + 1;
                var state = level <= completedLevel ? LevelNodeState.Done
                          : level == completedLevel + 1 ? LevelNodeState.Next
                          : LevelNodeState.Locked;
                nodes[i].Setup(level, state);
                nodes[i].Hide();
            }
            foreach (var c in connectorFills) { c.DOKill(); c.fillAmount = 0f; }
        }

        public void Reveal(Sequence seq, float at, int completedLevel)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                int idx = i;
                seq.InsertCallback(at + i * 0.08f, () => nodes[idx].Reveal(0f));
            }
            // Progress line runs from the finished level to the next one.
            for (int i = 0; i < connectorFills.Length && i < completedLevel; i++)
                seq.Insert(at + 0.35f + i * 0.2f, connectorFills[i].DOFillAmount(1f, 0.45f).SetEase(Ease.InOutCubic));
        }
    }
}
