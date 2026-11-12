namespace tower_defence;

class Enemy
{
    private string name, type;
    private int id, strength, defense, drop_value;

    private double speed, progress;

    public string Name { get { return name; } }
    public string Type { get { return type; } }
    public int Id { get { return id; } }
    public int Strength { get { return strength; } }
    public int Defense { get { return defense; } }
    public int DropValue { get { return drop_value; } }
    public double Speed { get { return speed; } }
    public double Progress { get { return progress; } }


    public Enemy(int id, string name, string type)
    {
        this.id = id;
        this.name = name;
        this.type = type;
        this.strength = 0;
        this.defense = 0;
        this.drop_value = 0;
        this.speed = 0;
        this.progress = 0;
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
}