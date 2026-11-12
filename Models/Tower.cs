class Tower
{
    public string name, type;
    public int ID, arrows_per_shot, value, damage;
    public double fire_rate;

    public Tower(int ID, string name, string type)
    {
        this.ID = ID;
        this.name = name;
        this.type = type;
        this.fire_rate = 0;
        this.arrows_per_shot = 0;
        this.damage = 0;
        this.value = 0;
    }

    public void characteristics(double fire_rate, int arrows_per_shot, int damage, int value)
    {
        this.fire_rate = fire_rate;
        this.arrows_per_shot = arrows_per_shot;
        this.damage = damage;
        this.value = value;
    }
}