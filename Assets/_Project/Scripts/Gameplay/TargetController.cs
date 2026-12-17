using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Applies the level's size/speed to the target, parks it under the logo in the Ready state,
    /// and resets it when a level starts.
    /// </summary>
    public class TargetController : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private TargetMover mover;
        [Tooltip("Where the target waits (world units) before the first start, below the title.")]
        [SerializeField] private Vector2 readyPosition = new Vector2(0f, -1.55f);

        private void Awake() => mover.Configure(game.CurrentLevel);

        private void OnEnable()
        {
            game.LevelStarted += OnLevelStarted;
            game.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            game.LevelStarted -= OnLevelStarted;
            game.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Ready) mover.Park(readyPosition);
        }

        private void OnLevelStarted()
        {
            // Keep the current position: the target glides off from where it is (no teleport).
            mover.Configure(game.CurrentLevel);
            mover.Release();
        }
    }
}
