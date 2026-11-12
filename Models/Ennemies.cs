class Ennemies
{
    public string name, type, ;
    public int ID, speed, strenght, defense, drop_value;

    public type_ennemy(int ID, string name, string type)
    {
        this.ID = ID;
        this.name = name;
        this.type = type;
        this.speed = 0;
        this.strenght = 0;
        this.defense = 0;
        this.drop_value = 0;
    }

    public void caracteristics(int speed, int strenght, int defense, int drop_value)
    {
        this.speed = speed;
        this.strenght = strenght;
        this.defense = defense;
        this.drop_value = drop_value;
    }
}