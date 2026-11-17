namespace tower_defence;

interface ITargetingStrategy
{
    Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game);
}