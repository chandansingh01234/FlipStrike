using UnityEngine;
using UnityEngine.InputSystem;

namespace FlipStrike
{
    /// <summary>
    /// Mouse stands in for the bottle: left-click on the target = hit, anywhere else = miss.
    /// Space starts Level 1 or plays again.
    /// </summary>
    public class ClickInput : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private HitDetector hitDetector;
        [SerializeField] private Camera worldCamera;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                game.RequestStart();

            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
            if (game.State != GameState.Playing) return;

            Vector2 screen = mouse.position.ReadValue();
            Vector2 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -worldCamera.transform.position.z));

            if (hitDetector.IsHit(world)) game.RegisterHit(world);
            else game.RegisterMiss(world);
        }
    }
}
