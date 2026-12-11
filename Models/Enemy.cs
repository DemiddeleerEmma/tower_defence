namespace tower_defence;

class Enemy
{
    private string name, color;
    private int strength, defense, drop_value;
    private double speed, progress;
    private List<IStatusEffect> effects;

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
        this.effects = new List<IStatusEffect>();
    }

    public void Move()
    {
        double multiplier = 1.0;
        List<IStatusEffect> finished = new List<IStatusEffect>();

        foreach (IStatusEffect effect in effects)
        {
            multiplier *= effect.SpeedMultiplier;
            effect.Update(this);
            if (effect.IsFinished)
            {
                finished.Add(effect);
            }
        }
        foreach (IStatusEffect effect in finished)
        {
            effects.Remove(effect);
        }

        progress += speed * multiplier;
    }

    public void TakeDamage(int damage)
    {
        defense -= damage;
        if (defense < 0)
        {
            defense = 0;
        }
    }

    public void AddEffect(IStatusEffect effect)
    {
        for (int i = 0; i < effects.Count; i++)
        {
            if (effects[i].Name == effect.Name)
            {
                effects[i] = effect;
                return;
            }
        }
        effects.Add(effect);
    }

    public bool IsDead()
    {
        return defense <= 0;
    }
}