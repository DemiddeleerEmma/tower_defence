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
        Map map = loader.Load(1, "Spirale", "maps/map2.txt");

        Tile spawn = map.FindTileOfType(TileType.Spawn)!;
        Tile baseTile = map.FindTileOfType(TileType.Base)!;
        List<Tile> path = new PathFinder().FindPath(map, spawn, baseTile);

        // Types d'ennemis et factory
        IEnemyLoader enemyLoader = new TextEnemyLoader();
        EnemyFactory factory = new EnemyFactory(enemyLoader.Load("data/enemies.txt"));

        // Vagues
        IWaveLoader waveLoader = new TextWaveLoader();
        List<Wave> waves = waveLoader.Load("data/waves_easy.txt");
        WaveManager waveManager = new WaveManager(waves, factory, 100);

        // Base et jeu
        Base playerBase = new Base(1, "Château", 50);
        game = new Game(map, path, playerBase, waveManager);

        // Tours de test, sur des cases constructibles de map2
        game.AddTower(new BasicTower(7, 2));
        Tower archers = new ArrowTower(6, 4);
        archers.Upgrade();
        game.AddTower(archers);
        game.AddTower(new SlowTower(12, 5));

        // Taille de la zone de jeu et barre de vie
        GameCanvas.Width = map.XSize * RenderSettings.TileSize;
        GameCanvas.Height = map.YSize * RenderSettings.TileSize;
        BaseHealthBar.Maximum = playerBase.MaxHitPoint;

        // Boucle de jeu
        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(50);
        timer.Tick += OnTick;
        timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        game.Update();

        // Dessin
        GameCanvas.Children.Clear();
        mapRenderer.Draw(game.Map, GameCanvas);
        enemyRenderer.Draw(game, GameCanvas);
        towerRenderer.Draw(game, GameCanvas);

        // Panneaux d'information
        int wave = Math.Min(game.WaveManager.CurrentWave + 1, game.WaveManager.TotalWaves);
        WaveText.Text = "Vague " + wave + " / " + game.WaveManager.TotalWaves;
        GoldText.Text = "Argent : " + game.Gold;
        BaseHealthBar.Value = game.PlayerBase.HitPoint;

        // Fin de partie
        if (game.IsLost())
        {
            timer.Stop();
            WaveText.Text = "Défaite !";
        }
        else if (game.IsWon())
        {
            timer.Stop();
            WaveText.Text = "Victoire !";
        }
    }
}