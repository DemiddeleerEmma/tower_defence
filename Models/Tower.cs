namespace tower_defence;

abstract class Tower
{
    private string name;
    private int x, y;
    private double range;
    private int damage, cooldown, cost, level;
    private int ticks_since_shot;
    private int total_spent;
    private ITargetingStrategy targeting;

    public const int MaxLevel = 5;

    public string Name { get { return name; } }
    public int X { get { return x; } }
    public int Y { get { return y; } }
    public double Range { get { return range; } }
    public int Damage { get { return damage; } }
    public int Cost { get { return cost; } }
    public int Level { get { return level; } }
    public int UpgradeCost { get { return cost / 2 * level; } }
    public int SellValue { get { return total_spent / 2; } }

    public ITargetingStrategy Targeting
    {
        get { return targeting; }
        set { targeting = value; }
    }

    public abstract string Color { get; }
    public abstract string Symbol { get; }

    protected Tower(string name, int x, int y, double range, int damage, int cooldown, int cost)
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
        this.total_spent = cost;
        this.targeting = new ClosestToBaseTargeting();
    }

    // ----- Attaque -----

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

    // ----- Amélioration (pattern Template Method) -----

    public bool CanUpgrade()
    {
        return level < MaxLevel;
    }

    public void Upgrade()
    {
        total_spent += UpgradeCost;   // avant level++, car le prix dépend du niveau actuel
        level += 1;
        ApplyUpgrade();
    }

    // Chaque type de tour applique son propre effet
    protected abstract void ApplyUpgrade();

    // Outils pour les classes filles
    protected void IncreaseDamage(int amount)
    {
        damage += amount;
    }

    protected void ReduceCooldown(int amount)
    {
        cooldown -= amount;
        if (cooldown < 1)
        {
            cooldown = 1;
        }
    }
}