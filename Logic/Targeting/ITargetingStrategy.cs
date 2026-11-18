namespace tower_defence;

interface ITargetingStrategy
{
    string Name { get; }
    Enemy SelectTarget(Tower tower, List<Enemy> candidates, Game game);
}