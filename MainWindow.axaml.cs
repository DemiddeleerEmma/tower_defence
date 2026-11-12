using Avalonia.Controls;
using Avalonia.Threading;

namespace tower_defence;

public partial class MainWindow : Window
{
    private Game game;
    private DispatcherTimer timer;                      // ← étape 2 : le timer en champ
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

        Base playerBase = new Base(1, "Château", 5);     // ← 5 PV pour tester la défaite
        game = new Game(map, path, playerBase);

        Enemy enemy = new Enemy(1, "Gobelin", "normal");
        enemy.characteristics(0.1, 5, 20, 10);
        game.AddEnemy(enemy);

        timer = new DispatcherTimer();                   // ← étape 2 : sans "DispatcherTimer" devant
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

        if (game.IsLost())                               // ← étape 3 : test de défaite
        {
            timer.Stop();
            Title = "Défaite ! La base est détruite.";
        }
    }
}