namespace tower_defence;

class Game
{
    private Map map;
    private List<Tile> path;
    private List<Enemy> enemies;
    private Base playerBase;

    public Map Map { get { return map; } }
    public List<Enemy> Enemies { get { return enemies; } }
    public Base PlayerBase { get { return playerBase; } }

    public Game(Map map, List<Tile> path, Base playerBase)
    {
        this.map = map;
        this.path = path;
        this.enemies = new List<Enemy>();
        this.playerBase = playerBase;

    }

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void Update()
    {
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


}