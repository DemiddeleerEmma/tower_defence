namespace tower_defence;

class Tower
{
    private string name;
    private int x, y;
    private double range;
    private int damage, shots_per_fire, cooldown, cost;
    private int ticks_since_shot;
    private ITargetingStrategy targeting;

    public string Name { get { return name; } }
    public int X { get { return x; } }
    public int Y { get { return y; } }
    public double Range { get { return range; } }
    public int Damage { get { return damage; } }
    public int ShotsPerFire { get { return shots_per_fire; } }
    public int Cost { get { return cost; } }
    public ITargetingStrategy Targeting
    {
        get { return targeting; }
        set { targeting = value; }
    }
    public Tower(string name, int x, int y, double range, int damage, int shots_per_fire, int cooldown, int cost)
    {
        this.name = name;
        this.x = x;
        this.y = y;
        this.range = range;
        this.damage = damage;
        this.shots_per_fire = shots_per_fire;
        this.cooldown = cooldown;
        this.cost = cost;
        this.ticks_since_shot = 0;
        this.targeting = new ClosestToBaseTargeting();
    }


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

}