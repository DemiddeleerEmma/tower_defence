using tower_defence;

namespace tower_defence;

class Game
{
    private Map map;
    private List<Tile> path;
    private List<Enemy> enemies;
    private Base playerBase;
    private WaveManager waveManager;
    private int gold;
    private List<Tower> towers;
    private int kill_points;

    public Map Map { get { return map; } }
    public List<Enemy> Enemies { get { return enemies; } }
    public Base PlayerBase { get { return playerBase; } }
    public WaveManager WaveManager { get { return waveManager; } }
    public int Gold { get { return gold; } }
    public List<Tower> Towers { get { return towers; } }
    public int KillPoints { get { return kill_points; } }

    public Game(Map map, List<Tile> path, Base playerBase, WaveManager waveManager)
    {
        this.map = map;
        this.path = path;
        this.enemies = new List<Enemy>();
        this.playerBase = playerBase;
        this.waveManager = waveManager;
        this.gold = 100;
        this.towers = new List<Tower>();
        this.kill_points = 0;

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

        foreach (Tower tower in towers)
        {
            tower.Reload();
            if (!tower.IsReady())
            {
                continue;
            }

            List<Enemy> inRange = new List<Enemy>();
            foreach (Enemy enemy in enemies)
            {
                if (Distance(tower, enemy) <= tower.Range)
                {
                    inRange.Add(enemy);
                }
            }
            if (inRange.Count > 0)
            {
                tower.Attack(inRange, this);
                tower.ResetCooldown();
            }
        }

        List<Enemy> dead = new List<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsDead())
            {
                gold += enemy.DropValue;
                kill_points += enemy.DropValue;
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
            return path[path.Count - 1].X;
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
            return path[path.Count - 1].Y;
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

    public void AddTower(Tower tower)
    {
        towers.Add(tower);
    }

    public double Distance(Tower tower, Enemy enemy)
    {
        double dx = GetEnemyX(enemy) - tower.X;
        double dy = GetEnemyY(enemy) - tower.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public Tower? GetTowerAt(int x, int y)
    {
        foreach (Tower tower in towers)
        {
            if (tower.X == x && tower.Y == y)
            {
                return tower;
            }
        }
        return null;
    }

    public bool BuildTower(Tower tower)
    {
        Tile? tile = map.GetTile(tower.X, tower.Y);

        if (tile == null || tile.Type != TileType.Buildable)
        {
            return false;
        }
        if (GetTowerAt(tower.X, tower.Y) != null)
        {
            return false;
        }
        if (gold < tower.Cost)
        {
            return false;
        }

        gold -= tower.Cost;
        towers.Add(tower);
        return true;
    }

    public bool UpgradeTower(Tower tower)
    {
        if (!tower.CanUpgrade())
        {
            return false;
        }
        if (gold < tower.UpgradeCost)
        {
            return false;
        }

        gold -= tower.UpgradeCost;
        tower.Upgrade();
        return true;
    }

    public void SellTower(Tower tower)
    {
        gold += tower.SellValue;
        towers.Remove(tower);
    }
}