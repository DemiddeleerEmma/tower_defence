namespace tower_defence;

class Enemy
{
    private string name, color;
    private int strength, defense, drop_value;
    private double speed, progress;
    private bool is_slowed;

    public string Name { get { return name; } }
    public string Color { get { return color; } }
    public int Strength { get { return strength; } }
    public int Defense { get { return defense; } }
    public int DropValue { get { return drop_value; } }
    public double Speed { get { return speed; } }
    public double Progress { get { return progress; } }

    public Enemy(EnemyType type, double healthMultiplier)
    {
        this.name = type.Name;
        this.color = type.Color;
        this.speed = type.Speed;
        this.strength = type.Strength;
        this.defense = (int)Math.Round(type.Defense * healthMultiplier);
        this.drop_value = type.DropValue;
        this.progress = 0;
        this.is_slowed = false;
    }

    public void Move()
    {
        progress += speed;
    }

    public void TakeDamage(int damage)
    {
        defense -= damage;
        if (defense < 0)
        {
            defense = 0;
        }
    }

    public void ApplySlow(double factor)
    {
        if (!is_slowed)
        {
            speed *= factor;
            is_slowed = true;
        }
    }

    public bool IsDead()
    {
        return defense <= 0;
    }
}