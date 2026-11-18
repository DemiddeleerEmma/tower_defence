namespace tower_defence;

class EnemyType
{
    private string name, color;
    private double speed;
    private int strength, defense, drop_value;

    public string Name { get { return name; } }
    public double Speed { get { return speed; } }
    public int Strength { get { return strength; } }
    public int Defense { get { return defense; } }
    public int DropValue { get { return drop_value; } }
    public string Color { get { return color; } }

    public EnemyType(string name, double speed, int strength, int defense, int drop_value, string color)
    {
        this.name = name;
        this.speed = speed;
        this.strength = strength;
        this.defense = defense;
        this.drop_value = drop_value;
        this.color = color;
    }
}