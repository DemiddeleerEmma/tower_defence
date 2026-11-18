namespace tower_defence;

class Base
{
    private int hit_point, max_hit_point;

    public int HitPoint { get { return hit_point; } }
    public int MaxHitPoint { get { return max_hit_point; } }

    public Base(int hit_point)
    {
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