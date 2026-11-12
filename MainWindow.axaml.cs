using Avalonia.Controls;
using Avalonia.Threading;

namespace tower_defence;

public partial class MainWindow : Window
{
    private Game game;
    private DispatcherTimer timer;
    private MapRenderer mapRenderer = new MapRenderer();
    private EnemyRenderer enemyRenderer = new EnemyRenderer();

    public MainWindow()
    {
        InitializeComponent();

        IMapLoader loader = new TextMapLoader();
        Map map = loader.Load(1, "Carte 1", "maps/map1.txt");

        Tile spawn = map.FindTileOfType(TileType.Spawn)!;
        Tile baseTile = map.FindTileOfType(TileType.Base)!;
        List<Tile> path = new PathFinder().FindPath(map, spawn, baseTile);

        Base playerBase = new Base(1, "Château", 5);
        game = new Game(map, path, playerBase);

        // Chargement des types d'ennemis et création via la factory
        IEnemyLoader enemyLoader = new TextEnemyLoader();
        EnemyFactory factory = new EnemyFactory(enemyLoader.Load("data/enemies.txt"));
        game.AddEnemy(factory.Create("Gremlins"));

        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(50);
        timer.Tick += OnTick;
        timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        game.Update();

        GameCanvas.Children.Clear();
        mapRenderer.Draw(game.Map, GameCanvas);
        enemyRenderer.Draw(game, GameCanvas);

        Title = "Base : " + game.PlayerBase.HitPoint + " PV";

        if (game.IsLost())
        {
            timer.Stop();
            Title = "Défaite ! La base est détruite.";
        }
    }
}