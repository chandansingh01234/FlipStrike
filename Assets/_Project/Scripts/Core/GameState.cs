namespace FlipStrike
{
    public enum GameState
    {
        Ready,          // before the first start: water + target idle, "PRESS SPACE"
        Playing,        // Level 1 running
        LevelComplete   // result screen; Space plays again
    }

    /// <summary>Everything the Level Complete screen needs, captured when the level ends.</summary>
    public readonly struct LevelResult
    {
        public readonly int LevelNumber;
        public readonly int FlipsDone;
        public readonly int FlipsNeeded;
        public readonly int FlipPoints;
        public readonly int SecondsLeft;
        public readonly int TimeBonus;
        public readonly bool CompletedByFlips;

        public int Total => FlipPoints + TimeBonus;

        public LevelResult(int levelNumber, int flipsDone, int flipsNeeded, int flipPoints,
                           int secondsLeft, int timeBonus, bool completedByFlips)
        {
            LevelNumber = levelNumber;
            FlipsDone = flipsDone;
            FlipsNeeded = flipsNeeded;
            FlipPoints = flipPoints;
            SecondsLeft = secondsLeft;
            TimeBonus = timeBonus;
            CompletedByFlips = completedByFlips;
        }
    }
}
