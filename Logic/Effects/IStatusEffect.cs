namespace tower_defence;

interface IStatusEffect
{
    string Name { get; }
    double SpeedMultiplier { get; }
    bool IsFinished { get; }
    void Update(Enemy enemy);
}