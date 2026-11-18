namespace tower_defence;

abstract class Tower
{
    private string name;
    private int x, y;
    private double range;
    private int damage, cooldown, cost, level;
    private int ticks_since_shot;
    private ITargetingStrategy targeting;

    public string Name { get { return name; } }
    public int X { get { return x; } }
    public int Y { get { return y; } }
    public double Range { get { return range; } }
    public int Damage { get { return damage; } }
    public int Cost { get { return cost; } }
    public int Level { get { return level; } }

    public ITargetingStrategy Targeting
    {
        get { return targeting; }
        set { targeting = value; }
    }

    public abstract string Color { get; }
    public abstract string Symbol { get; }

    protected Tower(string name, int x, int y, double range, int damage, int cooldown, int cost, int level)
    {
        this.name = name;
        this.x = x;
        this.y = y;
        this.range = range;
        this.damage = damage;
        this.cooldown = cooldown;
        this.cost = cost;
        this.level = 1;
        this.ticks_since_shot = 0;
        this.targeting = new ClosestToBaseTargeting();
    }

    public abstract void Attack(List<Enemy> inRange, Game game);

    public void Reload()
    {
        ticks_since_shot += 1;
    }

    public bool IsReady()
    {
        return ticks_since_shot >= cooldown;
    }

    public void ResetCooldown()
    {
        ticks_since_shot = 0;
    }

    public void Upgrade()
    {
        level += 1;
    }
}