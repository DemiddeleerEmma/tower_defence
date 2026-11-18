namespace tower_defence;

class Base
{
    private string name;
    private int id, hit_point, max_hit_point;

    public string Name { get { return name; } }
    public int Id { get { return id; } }
    public int HitPoint { get { return hit_point; } }
    public int MaxHitPoint { get { return max_hit_point; } }

    public Base(int id, string name, int hit_point)
    {
        this.id = id;
        this.name = name;
        this.hit_point = hit_point;
        this.max_hit_point = hit_point;
    }

    public void TakeDamage(int damage)
    {
        hit_point -= damage;
        if (hit_point < 0)
        {
            hit_point = 0;
        }
    }

    public bool IsDestroyed()
    {
        return hit_point <= 0;
    }
}