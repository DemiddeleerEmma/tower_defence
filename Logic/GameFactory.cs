namespace tower_defence;

class GameFactory
{
    private const int BaseHitPoints = 50;
    private const int PreparationTicks = 200;
    private IMapLoader mapLoader;
    private IEnemyLoader enemyLoader;
    private IWaveLoader waveLoader;

    public GameFactory(IMapLoader mapLoader, IEnemyLoader enemyLoader, IWaveLoader waveLoader)
    {
        this.mapLoader = mapLoader;
        this.enemyLoader = enemyLoader;
        this.waveLoader = waveLoader;
    }

    public Game Create(Difficulty difficulty)
    {
        string mapPath = new RandomMapPicker().PickMap(AppPaths.Resolve("maps"));
        Map map = mapLoader.Load(Path.GetFileNameWithoutExtension(mapPath), mapPath);

        Tile? spawn = map.FindTileOfType(TileType.Spawn);
        Tile? baseTile = map.FindTileOfType(TileType.Base);
        if (spawn == null || baseTile == null)
        {
            throw new InvalidOperationException("La carte " + map.Name + " doit contenir un S et un B.");
        }
        List<Tile> path = new PathFinder().FindPath(map, spawn, baseTile);

        EnemyFactory enemyFactory = new EnemyFactory(enemyLoader.Load(AppPaths.Resolve("data/enemies.txt")));

        WaveManager waveManager = new WaveManager(waveLoader.Load(AppPaths.Resolve(difficulty.WaveFile)), enemyFactory, PreparationTicks, difficulty.HealthGrowth);

        return new Game(map, path, new Base(BaseHitPoints), waveManager);
    }
}