namespace tower_defence;

class Wave
{

    private int spawn_delay;
    private List<string> enemy_names;

    public int SpawnDelay { get { return spawn_delay; } }
    public List<string> EnemyNames { get { return new List<string>(enemy_names); } }

    public Wave(int spawn_delay, List<string> enemy_names)
    {
        this.spawn_delay = spawn_delay;
        this.enemy_names = new List<string>(enemy_names);
    }
}