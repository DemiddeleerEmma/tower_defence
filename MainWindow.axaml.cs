using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace tower_defence;

public partial class MainWindow : Window
{
    private Game game;
    private DispatcherTimer timer;
    private MapRenderer mapRenderer = new MapRenderer();
    private EnemyRenderer enemyRenderer = new EnemyRenderer();
    private TowerRenderer towerRenderer = new TowerRenderer();
    private ScoreCalculator scoreCalculator = new ScoreCalculator();
    private IScoreRepository scoreRepository = new TextScoreRepository();
    private Difficulty difficulty;

    // Case sélectionnée par le joueur (-1 = aucune)
    private int selectedX = -1;
    private int selectedY = -1;

    public MainWindow() : this(new Difficulty("Facile", "data/waves_easy.txt", 1))
    {
    }

    public MainWindow(Difficulty difficulty)
    {
        InitializeComponent();
        this.difficulty = difficulty;


        // Carte et chemin
        IMapLoader loader = new TextMapLoader();
        string mapPath = new RandomMapPicker().PickMap("maps");
        Map map = loader.Load(1, System.IO.Path.GetFileNameWithoutExtension(mapPath), mapPath);

        Tile spawn = map.FindTileOfType(TileType.Spawn)!;
        Tile baseTile = map.FindTileOfType(TileType.Base)!;
        List<Tile> path = new PathFinder().FindPath(map, spawn, baseTile);

        // Types d'ennemis et factory
        IEnemyLoader enemyLoader = new TextEnemyLoader();
        EnemyFactory factory = new EnemyFactory(enemyLoader.Load("data/enemies.txt"));

        // Vagues
        IWaveLoader waveLoader = new TextWaveLoader();
        List<Wave> waves = waveLoader.Load(difficulty.WaveFile);
        WaveManager waveManager = new WaveManager(waves, factory, 100);

        // Base et jeu
        Base playerBase = new Base(1, "Château", 50);
        game = new Game(map, path, playerBase, waveManager);

        // Taille de la zone de jeu et barre de vie
        GameCanvas.Width = map.XSize * RenderSettings.TileSize;
        GameCanvas.Height = map.YSize * RenderSettings.TileSize;
        BaseHealthBar.Maximum = playerBase.MaxHitPoint;

        // Clics du joueur
        GameCanvas.PointerPressed += OnCanvasClicked;
        BuyBasicButton.Click += OnBuyBasic;
        BuyArrowButton.Click += OnBuyArrow;
        BuySlowButton.Click += OnBuySlow;
        UpgradeButton.Click += OnUpgrade;
        SellButton.Click += OnSell;
        WeakestButton.Click += OnWeakest;
        ClosestToTowerButton.Click += OnClosestToTower;
        ClosestToBaseButton.Click += OnClosestToBase;

        // Boucle de jeu
        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(50);
        timer.Tick += OnTick;
        timer.Start();
    }

    // ----- Boucle de jeu -----

    private void OnTick(object? sender, EventArgs e)
    {
        game.Update();

        // Dessin
        GameCanvas.Children.Clear();
        mapRenderer.Draw(game.Map, GameCanvas);
        enemyRenderer.Draw(game, GameCanvas);
        towerRenderer.Draw(game, GameCanvas);
        DrawSelection();

        // Panneaux d'information
        int wave = Math.Min(game.WaveManager.CurrentWave + 1, game.WaveManager.TotalWaves);
        WaveText.Text = "Vague " + wave + " / " + game.WaveManager.TotalWaves;
        GoldText.Text = "Argent : " + game.Gold + "\nScore : " + scoreCalculator.Compute(game, difficulty.ScoreMultiplier);
        BaseHealthBar.Value = game.PlayerBase.HitPoint;
        UpdateSelectionText();

        // Fin de partie
        if (game.IsLost())
        {
            timer.Stop();
            SaveScore();
            WaveText.Text = "Défaite !";
        }
        else if (game.IsWon())
        {
            timer.Stop();
            SaveScore();
            WaveText.Text = "Victoire !";
        }
    }

    // ----- Sélection d'une case -----

    private void OnCanvasClicked(object? sender, PointerPressedEventArgs e)
    {
        Point position = e.GetPosition(GameCanvas);
        int x = (int)(position.X / RenderSettings.TileSize);
        int y = (int)(position.Y / RenderSettings.TileSize);

        Tile? tile = game.Map.GetTile(x, y);

        if (tile != null && tile.Type == TileType.Buildable)
        {
            selectedX = x;
            selectedY = y;
        }
        else
        {
            selectedX = -1;
            selectedY = -1;
        }
    }

    private void DrawSelection()
    {
        if (selectedX < 0)
        {
            return;
        }

        int tileSize = RenderSettings.TileSize;
        Rectangle frame = new Rectangle();
        frame.Width = tileSize;
        frame.Height = tileSize;
        frame.Stroke = Brushes.Yellow;
        frame.StrokeThickness = 3;
        Canvas.SetLeft(frame, selectedX * tileSize);
        Canvas.SetTop(frame, selectedY * tileSize);
        GameCanvas.Children.Add(frame);
    }

    private void UpdateSelectionText()
    {
        Tower? selected = null;
        if (selectedX >= 0)
        {
            selected = game.GetTowerAt(selectedX, selectedY);
        }

        if (selectedX < 0)
        {
            SelectionText.Text = "Aucune case sélectionnée";
        }
        else if (selected == null)
        {
            SelectionText.Text = "Case libre";
        }
        else
        {
            SelectionText.Text = selected.Name + " – niveau " + selected.Level + " / " + Tower.MaxLevel
                               + "\nStratégie : " + selected.Targeting.Name;
        }

        // Les boutons ne sont actifs que si une tour est sélectionnée
        UpgradeButton.IsEnabled = selected != null && selected.CanUpgrade();
        WeakestButton.IsEnabled = selected != null;
        ClosestToTowerButton.IsEnabled = selected != null;
        ClosestToBaseButton.IsEnabled = selected != null;
        SellButton.IsEnabled = selected != null;

        if (selected != null && selected.CanUpgrade())
        {
            UpgradeButton.Content = "Améliorer (" + selected.UpgradeCost + ")";
        }
        else
        {
            UpgradeButton.Content = "Améliorer";
        }

        if (selected != null)
        {
            SellButton.Content = "Vendre (+" + selected.SellValue + ")";
        }
        else
        {
            SellButton.Content = "Vendre";
        }
    }

    // ----- Achat de tours -----

    private void OnBuyBasic(object? sender, RoutedEventArgs e)
    {
        if (selectedX >= 0)
        {
            TryBuild(new BasicTower(selectedX, selectedY));
        }
    }

    private void OnBuyArrow(object? sender, RoutedEventArgs e)
    {
        if (selectedX >= 0)
        {
            TryBuild(new ArrowTower(selectedX, selectedY));
        }
    }

    private void OnBuySlow(object? sender, RoutedEventArgs e)
    {
        if (selectedX >= 0)
        {
            TryBuild(new SlowTower(selectedX, selectedY));
        }
    }

    private void TryBuild(Tower tower)
    {
        if (game.BuildTower(tower))
        {
            MessageText.Text = "";
        }
        else
        {
            MessageText.Text = "Impossible : case occupée ou pas assez d'or.";
        }
    }

    // ----- Amélioration et vente -----

    private void OnUpgrade(object? sender, RoutedEventArgs e)
    {
        Tower? tower = game.GetTowerAt(selectedX, selectedY);
        if (tower == null)
        {
            MessageText.Text = "Sélectionne d'abord une tour.";
            return;
        }

        if (game.UpgradeTower(tower))
        {
            MessageText.Text = "";
        }
        else
        {
            MessageText.Text = "Impossible : niveau maximum ou pas assez d'or.";
        }
    }

    private void OnSell(object? sender, RoutedEventArgs e)
    {
        Tower? tower = game.GetTowerAt(selectedX, selectedY);
        if (tower == null)
        {
            MessageText.Text = "Sélectionne d'abord une tour.";
            return;
        }

        game.SellTower(tower);
        MessageText.Text = "";
    }
    // ----- Stratégies de ciblage -----

    private void OnWeakest(object? sender, RoutedEventArgs e)
    {
        SetStrategy(new WeakestTargeting());
    }

    private void OnClosestToTower(object? sender, RoutedEventArgs e)
    {
        SetStrategy(new ClosestToTowerTargeting());
    }

    private void OnClosestToBase(object? sender, RoutedEventArgs e)
    {
        SetStrategy(new ClosestToBaseTargeting());
    }

    private void SetStrategy(ITargetingStrategy strategy)
    {
        Tower? tower = game.GetTowerAt(selectedX, selectedY);
        if (tower == null)
        {
            MessageText.Text = "Sélectionne d'abord une tour.";
            return;
        }

        tower.Targeting = strategy;
        MessageText.Text = "";
    }

    private void SaveScore()
    {
        int score = scoreCalculator.Compute(game, difficulty.ScoreMultiplier);
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        scoreRepository.Save(new HighScore(score, "Facile", game.Map.Name, date));

        List<HighScore> top = scoreRepository.GetTop(5);
        MessageText.Text = "Score : " + score + "\nMeilleur score : " + top[0].Score;
    }
}