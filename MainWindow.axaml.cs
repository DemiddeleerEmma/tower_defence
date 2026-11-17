using Avalonia.Controls;
using Avalonia.Threading;

namespace tower_defence;

public partial class MainWindow : Window
{
    private Game game;
    private DispatcherTimer timer;
    private MapRenderer mapRenderer = new MapRenderer();
    private EnemyRenderer enemyRenderer = new EnemyRenderer();
    private TowerRenderer towerRenderer = new TowerRenderer();

    public MainWindow()
    {
        InitializeComponent();

        // Carte et chemin
        IMapLoader loader = new TextMapLoader();
        Map map = loader.Load(1, "Carte 1", "maps/map1.txt");

        Tile spawn = map.FindTileOfType(TileType.Spawn)!;
        Tile baseTile = map.FindTileOfType(TileType.Base)!;
        List<Tile> path = new PathFinder().FindPath(map, spawn, baseTile);

        // Types d'ennemis et factory
        IEnemyLoader enemyLoader = new TextEnemyLoader();
        EnemyFactory factory = new EnemyFactory(enemyLoader.Load("data/enemies.txt"));

        // Vagues
        IWaveLoader waveLoader = new TextWaveLoader();
        List<Wave> waves = waveLoader.Load("data/waves_easy.txt");
        WaveManager waveManager = new WaveManager(waves, factory, 100);   // 100 ticks = 5 s de préparation

        // Base et jeu
        Base playerBase = new Base(1, "Château", 1000);                    // 1000 PV pour tester la victoire
        game = new Game(map, path, playerBase, waveManager);
        Tower tower = new SlowTower(5, 1);
        tower.Targeting = new WeakestTargeting();
        game.AddTower(tower);
        tower.Targeting = new WeakestTargeting();
        game.AddTower(new BasicTower(5, 1));
        tower.Targeting = new WeakestTargeting();

        game.AddTower(new ArrowTower(3, 2));
        tower.Targeting = new WeakestTargeting();

        game.AddTower(new SlowTower(5, 4));
        // Boucle de jeu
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
        towerRenderer.Draw(game, GameCanvas);
        Title = "Vague " + (game.WaveManager.CurrentWave + 1) + " | Base : " + game.PlayerBase.HitPoint + " PV | Or : " + game.Gold;

        if (game.IsLost())
        {
            timer.Stop();
            Title = "Défaite ! La base est détruite.";
        }
        else if (game.IsWon())
        {
            timer.Stop();
            Title = "Victoire ! Toutes les vagues ont été repoussées.";
        }

    }
}