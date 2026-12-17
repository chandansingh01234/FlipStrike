using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// Level Complete screen. Works for both endings (flip goal reached, or timer ran out).
    /// Step 2 placeholder: shows the result as text. Full design + animation in Step 6.
    /// </summary>
    public class LevelCompleteView : MonoBehaviour
    {
        [SerializeField] private GameManager game;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text bodyText;

        private void Awake() => root.SetActive(false);

        private void OnEnable()
        {
            game.LevelEnded += Show;
            game.LevelStarted += Hide;
        }

        private void OnDisable()
        {
            game.LevelEnded -= Show;
            game.LevelStarted -= Hide;
        }

        private void Show(LevelResult r)
        {
            var next = game.NextLevel;
            string bonusLine = r.CompletedByFlips
                ? $"Time bonus: {r.SecondsLeft} s x {GameManager.BonusPerSecond} = {r.TimeBonus}"
                : "Time bonus: 0  (time's up)";
            string nextLine = next != null
                ? $"NEXT: LEVEL {next.levelNumber} - {next.flipsNeeded} FLIPS - {next.timeLimit:0} SEC\n{next.hintText}"
                : "";

            bodyText.text =
                "LEVEL COMPLETE\n\n" +
                $"Flips: {r.FlipsDone} / {r.FlipsNeeded}\n" +
                $"Flips: {r.FlipsDone} x {GameManager.PointsPerFlip} = {r.FlipPoints}\n" +
                bonusLine + "\n" +
                $"TOTAL: {r.Total}\n\n" +
                nextLine + "\n\nPRESS SPACE TO PLAY AGAIN";
            root.SetActive(true);
        }

        private void Hide() => root.SetActive(false);
    }
}
