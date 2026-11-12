namespace tower_defence;

class Tower
{
    private string name, type;
    private int id, arrows_per_shot, value;
    private double fire_rate, damage;

    public string Name { get { return name; } }
    public string Type { get { return type; } }
    public int Id { get { return id; } }
    public int ArrowsPerShot { get { return arrows_per_shot; } }
    public int Value { get { return value; } }
    public double FireRate { get { return fire_rate; } }
    public double Damage { get { return damage; } }

    public Tower(int id, string name, string type)
    {
        this.id = id;
        this.name = name;
        this.type = type;
        this.fire_rate = 0;
        this.arrows_per_shot = 0;
        this.damage = 0;
        this.value = 0;
    }

    public void characteristics(double fire_rate, int arrows_per_shot, double damage, int value)
    {
        this.fire_rate = fire_rate;
        this.arrows_per_shot = arrows_per_shot;
        this.damage = damage;
        this.value = value;
    }
}