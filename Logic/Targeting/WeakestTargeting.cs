namespace tower_defence;

class WeakestTargeting : ITargetingStrategy
{
    public string Name { get { return "Les plus faibles d'abord"; } }

    public Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game)
    {
        Enemy best = candidates[0];
        foreach (Enemy enemy in candidates)
        {
            if (enemy.Defense < best.Defense)
            {
                best = enemy;
            }
        }
        return best;
    }
}