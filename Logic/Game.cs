namespace tower_defence;

class Game
{
    private Map map;
    private List<Tile> path;
    private List<Enemy> enemies;
    private Base playerBase;
    private WaveManager waveManager;
    private int gold;

    public Map Map { get { return map; } }
    public List<Enemy> Enemies { get { return enemies; } }
    public Base PlayerBase { get { return playerBase; } }
    public WaveManager WaveManager { get { return waveManager; } }
    public int Gold { get { return gold; } }

    public Game(Map map, List<Tile> path, Base playerBase, WaveManager waveManager)
    {
        this.map = map;
        this.path = path;
        this.enemies = new List<Enemy>();
        this.playerBase = playerBase;
        this.waveManager = waveManager;
        this.gold = 100;

    }

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void Update()
    {
        Enemy? newEnemy = waveManager.Update(enemies.Count);
        if (newEnemy != null)
        {
            enemies.Add(newEnemy);
        }
        List<Enemy> arrived = new List<Enemy>();

        foreach (Enemy enemy in enemies)
        {
            enemy.Move();

            if (enemy.Progress >= path.Count - 1)
            {
                playerBase.TakeDamage(enemy.Strength);
                arrived.Add(enemy);
            }
        }

        foreach (Enemy enemy in arrived)
        {
            enemies.Remove(enemy);
        }

        List<Enemy> dead = new List<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsDead())
            {
                gold += enemy.DropValue;
                dead.Add(enemy);
            }
        }
        foreach (Enemy enemy in dead)
        {
            enemies.Remove(enemy);
        }

    }

    public double GetEnemyX(Enemy enemy)
    {
        int index = (int)enemy.Progress;
        if (index >= path.Count - 1)
        {
            return path[path.Count - 1].X;   // l'ennemi est arrivé : il reste sur la base
        }
        double fraction = enemy.Progress - index;
        Tile current = path[index];
        Tile next = path[index + 1];

        return current.X + (next.X - current.X) * fraction;
    }
    public double GetEnemyY(Enemy enemy)
    {
        int index = (int)enemy.Progress;
        if (index >= path.Count - 1)
        {
            return path[path.Count - 1].Y;   // l'ennemi est arrivé : il reste sur la base
        }
        double fraction = enemy.Progress - index;
        Tile current = path[index];
        Tile next = path[index + 1];

        return current.Y + (next.Y - current.Y) * fraction;
    }

    public bool IsLost()
    {
        return playerBase.IsDestroyed();
    }
    public bool IsWon()
    {
        return waveManager.IsFinished() && enemies.Count == 0;
    }

}