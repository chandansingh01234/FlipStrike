using UnityEngine;

namespace FlipStrike
{
    /// <summary>Applies the level's size/speed to the target and resets it when a level starts.</summary>
    public class TargetController : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private TargetMover mover;

        private void Awake() => mover.Configure(game.CurrentLevel);

        private void OnEnable() => game.LevelStarted += OnLevelStarted;
        private void OnDisable() => game.LevelStarted -= OnLevelStarted;

        private void OnLevelStarted()
        {
            mover.Configure(game.CurrentLevel);
            mover.ResetPosition();
        }
    }
}
