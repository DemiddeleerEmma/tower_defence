namespace tower_defence;

class Game
{
    private Map map;
    private List<Tile> path;
    private List<Enemy> enemies;

    public Map Map { get { return map; } }
    public List<Enemy> Enemies { get { return enemies; } }

    public Game(Map map, List<Tile> path)
    {
        this.map = map;
        this.path = path;
        this.enemies = new List<Enemy>();
    }

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void Update()
    {
        foreach (Enemy enemy in enemies)
        {
            enemy.Move();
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
}