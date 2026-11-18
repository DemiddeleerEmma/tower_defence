namespace tower_defence;

class ScoreCalculator
{
    public const int PointsPerWave = 50;
    public const int PointsPerHitPoint = 10;

    public int Compute(Game game, int difficultyMultiplier)
    {
        int killPoints = game.KillPoints;
        int wavePoints = game.WaveManager.CurrentWave;
        int basePoints = game.PlayerBase.HitPoint;

        return (killPoints + wavePoints + basePoints) * difficultyMultiplier;
    }
}