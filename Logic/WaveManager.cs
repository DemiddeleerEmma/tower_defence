namespace tower_defence;

class WaveManager
{
    private List<Wave> waves;
    private EnemyFactory factory;
    private int current_wave;
    private int spawned_count;
    private int ticks_since_spawn;
    private int preparation_time;
    private int preparation_ticks;

    public int CurrentWave { get { return current_wave; } }
    public int PreparationTicksLeft { get { return preparation_time - preparation_ticks; } }
    public int TotalWaves { get { return waves.Count; } }
    public WaveManager(List<Wave> waves, EnemyFactory factory, int preparation_time)
    {
        this.waves = waves;
        this.factory = factory;
        this.preparation_time = preparation_time;
        this.current_wave = 0;
        this.spawned_count = 0;
        this.ticks_since_spawn = 0;
        this.preparation_ticks = 0;
    }

    public bool IsFinished()
    {
        return waves.Count == current_wave;
    }

    public Enemy? Update(int enemiesAlive)
    {
        if (IsFinished())
        {
            return null;
        }

        Wave wave = waves[current_wave];

        if (spawned_count >= wave.EnemyNames.Count)
        {
            if (enemiesAlive == 0)
            {
                preparation_ticks++;
                if (preparation_ticks >= preparation_time)
                {
                    current_wave += 1;
                    spawned_count = 0;
                    ticks_since_spawn = 0;
                    preparation_ticks = 0;
                }
            }
            return null;
        }

        ticks_since_spawn++;
        if (ticks_since_spawn >= wave.SpawnDelay)
        {
            ticks_since_spawn = 0;
            string name = wave.EnemyNames[spawned_count];
            spawned_count++;
            return factory.Create(name);
        }
        return null;
    }
}