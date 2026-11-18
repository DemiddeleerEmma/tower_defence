namespace tower_defence;

class ArrowTower : Tower
{
    private int shots_per_fire;

    public int ShotsPerFire { get { return shots_per_fire; } }
    public override string Color { get { return "#4169E1"; } }
    public override string Symbol { get { return "A"; } }

    public ArrowTower(int x, int y) : base("Archers", x, y, 2.0, 10, 5, 50)
    {
        this.shots_per_fire = 2;
    }

    public override void Attack(List<Enemy> inRange, Game game)
    {
        for (int i = 0; i < ShotsPerFire && inRange.Count > 0; i++)
        {
            Enemy target = Targeting.SelectTarget(this, inRange, game);
            target.TakeDamage(Damage);
            inRange.Remove(target);
        }
    }

    protected override void ApplyUpgrade()
    {
        shots_per_fire += 1;
    }
}
