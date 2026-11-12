namespace tower_defence;

class Enemy
{
    private string name, type;
    private int id, speed, strength, defense, drop_value;

    public string Name { get { return name; } }
    public string Type { get { return type; } }
    public int Id { get { return id; } }
    public int Speed { get { return speed; } }
    public int Strength { get { return strength; } }
    public int Defense { get { return defense; } }
    public int DropValue { get { return drop_value; } }

    public Enemy(int id, string name, string type)
    {
        this.id = id;
        this.name = name;
        this.type = type;
        this.speed = 0;
        this.strength = 0;
        this.defense = 0;
        this.drop_value = 0;
    }

    public void characteristics(int speed, int strength, int defense, int drop_value)
    {
        this.speed = speed;
        this.strength = strength;
        this.defense = defense;
        this.drop_value = drop_value;
    }
}