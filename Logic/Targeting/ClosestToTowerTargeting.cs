namespace tower_defence;

class ClosestToTowerTargeting : ITargetingStrategy
{
    public string Name { get { return "Les plus proches de la tour"; } }

    public Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game)
    {
        Enemy best = candidates[0];
        foreach (Enemy enemy in candidates)
        {
            if (game.Distance(tower, enemy) < game.Distance(tower, best))
            {
                best = enemy;
            }
        }
        return best;
    }
}