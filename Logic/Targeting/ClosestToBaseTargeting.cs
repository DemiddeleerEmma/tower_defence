namespace tower_defence;

class ClosestToBaseTargeting : ITargetingStrategy
{
    public string Name { get { return "Les plus proches de la base"; } }

    public Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game)
    {
        Enemy best = candidates[0];
        foreach (Enemy enemy in candidates)
        {
            if (enemy.Progress > best.Progress)
            {
                best = enemy;
            }
        }
        return best;
    }
}