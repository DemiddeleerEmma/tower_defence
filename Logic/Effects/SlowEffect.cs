namespace tower_defence;

class SlowEffect : IStatusEffect
{
    private double factor;
    private int remaining_ticks;


    public string Name { get { return "Ralentissement"; } }
    public double SpeedMultiplier { get { return factor; } }
    public bool IsFinished { get { return remaining_ticks <= 0; } }

    public SlowEffect(double factor, int duration)
    {
        this.factor = factor;
        this.remaining_ticks = duration;
    }

    public void Update(Enemy enemy)
    {
        remaining_ticks--;
    }
}