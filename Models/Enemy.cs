class Enemy
{
    public string name, type;
    public int ID, speed, strength, defense, drop_value;

    public Enemy(int ID, string name, string type)
    {
        this.ID = ID;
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