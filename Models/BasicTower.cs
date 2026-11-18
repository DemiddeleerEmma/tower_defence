namespace tower_defence;

class BasicTower : Tower
{
    public override string Color { get { return "#808080"; } }
    public override string Symbol { get { return "N"; } }

    public BasicTower(int x, int y) : base("Normale", x, y, 2.0, 10, 10, 30)
    {
    }

    public override void Attack(List<Enemy> inRange, Game game)
    {
        Enemy target = Targeting.SelectTarget(this, inRange, game);
        target.TakeDamage(Damage);
    }

    protected override void ApplyUpgrade()
    {
        IncreaseDamage(5);
        ReduceCooldown(2);
    }
}