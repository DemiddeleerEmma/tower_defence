namespace tower_defence;

interface IScoreRepository
{
    void Save(HighScore highScore);
    List<HighScore> GetTop(int count);
}