namespace tower_defence;

class SlowTower : Tower
{
    private double slow_factor;

    public double SlowFactor { get { return slow_factor; } }
    public override string Color { get { return "#00CED1"; } }
    public override string Symbol { get { return "S"; } }

    public SlowTower(int x, int y) : base("Givre", x, y, 2.0, 3, 10, 60)
    {
        this.slow_factor = 0.5;
    }

    public override void Attack(List<Enemy> inRange, Game game)
    {
        Enemy target = Targeting.SelectTarget(this, inRange, game);
        target.TakeDamage(Damage);
        target.ApplySlow(slow_factor);
    }

    protected override void ApplyUpgrade()
    {
        IncreaseDamage(2);
    }
}