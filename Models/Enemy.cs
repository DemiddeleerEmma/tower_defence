namespace tower_defence;

class Enemy
{
    private string name, type;
    private int strength, defense, drop_value;

    private double speed, progress;
    private bool is_slowed;

    public string Name { get { return name; } }
    public string Type { get { return type; } }
    public int Strength { get { return strength; } }
    public int Defense { get { return defense; } }
    public int DropValue { get { return drop_value; } }
    public double Speed { get { return speed; } }
    public double Progress { get { return progress; } }



    public Enemy(string name, string type)
    {
        this.name = name;
        this.type = type;
        this.strength = 0;
        this.defense = 0;
        this.drop_value = 0;
        this.speed = 0;
        this.progress = 0;
        this.is_slowed = false;
    }

    public void characteristics(double speed, int strength, int defense, int drop_value)
    {
        this.speed = speed;
        this.strength = strength;
        this.defense = defense;
        this.drop_value = drop_value;
    }

    public void Move()
    {
        progress += speed;
    }

    public void TakeDamage(int damage)
    {
        defense -= damage;
        if (defense < 0)
            defense = 0;
    }

    public void ApplySlow(double factor)
    {
        if (is_slowed == false)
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