namespace tower_defence;

class WaveManager
{
    private List<Wave> waves;
    private EnemyFactory factory;
    private int current_wave, spawned_count, ticks_since_spawn, preparation_time, preparation_ticks;
    private double health_growth;

    public int CurrentWave { get { return current_wave; } }
    public int TotalWaves { get { return waves.Count; } }

    public WaveManager(List<Wave> waves, EnemyFactory factory, int preparation_time, double health_growth)
    {
        this.waves = new List<Wave>(waves);
        this.factory = factory;
        this.preparation_time = preparation_time;
        this.health_growth = health_growth;
        this.current_wave = 0;
        this.spawned_count = 0;
        this.ticks_since_spawn = 0;
        this.preparation_ticks = 0;
    }

    public bool IsFinished()
    {
        return current_wave >= waves.Count;
    }

    public Enemy? Update(int enemiesAlive)
    {
        if (IsFinished())
        {
            return null;
        }

        Wave wave = waves[current_wave];

        if (spawned_count >= wave.EnemyCount)
        {
            if (enemiesAlive == 0)
            {
                bool isLastWave = current_wave == waves.Count - 1;
                preparation_ticks++;
                if (isLastWave || preparation_ticks >= preparation_time)
                {
                    current_wave++;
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
            string name = wave.GetEnemyName(spawned_count);
            spawned_count++;
            return factory.Create(name, 1 + health_growth * current_wave);
        }
        return null;
    }
}