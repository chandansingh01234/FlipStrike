using UnityEngine;
using UnityEngine.InputSystem;

namespace FlipStrike
{
    /// <summary>
    /// Mouse stands in for the bottle: left-click on the target = hit, anywhere else = miss.
    /// Space starts Level 1 or plays again. Touch also works (tap = bottle landing).
    /// </summary>
    public class ClickInput : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private HitDetector hitDetector;
        [SerializeField] private Camera worldCamera;

        private void Update()
        {
#if UNITY_EDITOR
            // Unity's Device Simulator switches the mouse off while its tab is open, which makes
            // clicks in the Game view do nothing. Keep the mouse on so the Game view always works.
            var m = Mouse.current;
            if (m != null && !m.enabled) InputSystem.EnableDevice(m);
#endif
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                game.RequestStart();

            if (!TryGetPress(out Vector2 screen)) return;
            if (game.State != GameState.Playing) return;

            Vector2 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -worldCamera.transform.position.z));

            if (hitDetector.IsHit(world)) game.RegisterHit(world);
            else game.RegisterMiss(world);
        }

        private static bool TryGetPress(out Vector2 screen)
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.enabled && mouse.leftButton.wasPressedThisFrame)
            {
                screen = mouse.position.ReadValue();
                return true;
            }

            var touch = Touchscreen.current;
            if (touch != null && touch.enabled && touch.primaryTouch.press.wasPressedThisFrame)
            {
                screen = touch.primaryTouch.position.ReadValue();
                return true;
            }

            screen = default;
            return false;
        }
    }
}
