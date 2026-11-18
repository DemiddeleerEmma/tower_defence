namespace tower_defence;

class ScoreCalculator
{
    public const int PointsPerWave = 50;
    public const int PointsPerHitPoint = 10;

    public int Compute(Game game, int difficultyMultiplier)
    {
        int killPoints = game.KillPoints;
        int wavePoints = game.WaveManager.CurrentWave * PointsPerWave;
        int basePoints = game.PlayerBase.HitPoint * PointsPerHitPoint;

        return (killPoints + wavePoints + basePoints) * difficultyMultiplier;
    }
}