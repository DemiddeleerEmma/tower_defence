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
    private const int TickMilliseconds = 50;

    private Game game;
    private Difficulty difficulty;
    private DispatcherTimer timer;
    private MapRenderer mapRenderer = new MapRenderer();
    private EnemyRenderer enemyRenderer = new EnemyRenderer();
    private TowerRenderer towerRenderer = new TowerRenderer();
    private ScoreCalculator scoreCalculator = new ScoreCalculator();
    private IScoreRepository scoreRepository = new TextScoreRepository();
    private int selectedX = -1;   // -1 : aucune case sélectionnée
    private int selectedY = -1;
    private TowerCatalog catalog = new TowerCatalog();

    public MainWindow() : this(Difficulty.Easy)
    {
    }

    public MainWindow(Difficulty difficulty)
    {
        InitializeComponent();
        this.difficulty = difficulty;
        game = new GameFactory(new TextMapLoader(), new TextEnemyLoader(), new TextWaveLoader()).Create(difficulty);

        GameCanvas.Width = game.Map.XSize * RenderSettings.TileSize;
        GameCanvas.Height = game.Map.YSize * RenderSettings.TileSize;
        BaseHealthBar.Maximum = game.PlayerBase.MaxHitPoint;

        GameCanvas.PointerPressed += OnCanvasClicked;
        UpgradeButton.Click += OnUpgrade;
        SellButton.Click += OnSell;
        WeakestButton.Click += OnWeakest;
        ClosestToTowerButton.Click += OnClosestToTower;
        ClosestToBaseButton.Click += OnClosestToBase;
        BackButton.Click += OnBack;

        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromMilliseconds(TickMilliseconds);
        timer.Tick += OnTick;
        timer.Start();

        foreach (ITowerFactory factory in catalog.Factories)
        {
            Tower sample = factory.Create(0, 0);
            Button button = new Button();
            button.Content = sample.Name + " (" + sample.Cost + ")";
            button.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
            button.Tag = factory;
            button.Click += OnBuy;
            BuildPanel.Children.Add(button);
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        game.Update();
        DrawGame();
        UpdatePanels();

        if (game.IsLost())
        {
            EndGame("Défaite !");
        }
        else if (game.IsWon())
        {
            EndGame("Victoire !");
        }
    }

    private void DrawGame()
    {
        GameCanvas.Children.Clear();
        mapRenderer.Draw(game.Map, GameCanvas);
        enemyRenderer.Draw(game, GameCanvas);
        towerRenderer.Draw(game, GameCanvas);
        DrawSelection();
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

    private void UpdatePanels()
    {
        int wave = Math.Min(game.WaveManager.CurrentWave + 1, game.WaveManager.TotalWaves);
        WaveText.Text = "Vague " + wave + " / " + game.WaveManager.TotalWaves;
        GoldText.Text = "Argent : " + game.Gold + "\nScore : " + scoreCalculator.Compute(game, difficulty.ScoreMultiplier);
        BaseHealthBar.Value = game.PlayerBase.HitPoint;
        UpdateSelectionText();
        UpdateButtons();
    }

    private Tower? GetSelectedTower()
    {
        if (selectedX < 0)
        {
            return null;
        }
        return game.GetTowerAt(selectedX, selectedY);
    }

    private void UpdateSelectionText()
    {
        Tower? selected = GetSelectedTower();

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
    }

    private void UpdateButtons()
    {
        Tower? selected = GetSelectedTower();

        UpgradeButton.IsEnabled = selected != null && selected.CanUpgrade();
        SellButton.IsEnabled = selected != null;
        WeakestButton.IsEnabled = selected != null;
        ClosestToTowerButton.IsEnabled = selected != null;
        ClosestToBaseButton.IsEnabled = selected != null;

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

    private void OnBuy(object? sender, RoutedEventArgs e)
    {
        Button button = (Button)sender!;
        ITowerFactory factory = (ITowerFactory)button.Tag!;
        if (selectedX >= 0)
        {
            TryBuild(factory.Create(selectedX, selectedY));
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

    private void OnUpgrade(object? sender, RoutedEventArgs e)
    {
        Tower? tower = GetSelectedTower();
        if (tower == null)
        {
            return;
        }

        if (game.UpgradeTower(tower))
        {
            MessageText.Text = "";
        }
        else
        {
            MessageText.Text = "Impossible : pas assez d'or.";
        }
    }

    private void OnSell(object? sender, RoutedEventArgs e)
    {
        Tower? tower = GetSelectedTower();
        if (tower == null)
        {
            return;
        }

        game.SellTower(tower);
        MessageText.Text = "";
    }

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
        Tower? tower = GetSelectedTower();
        if (tower != null)
        {
            tower.Targeting = strategy;
        }
    }

    private void EndGame(string result)
    {
        timer.Stop();
        int score = scoreCalculator.Compute(game, difficulty.ScoreMultiplier);

        List<HighScore> best = scoreRepository.GetTop(1);   // lu avant d'enregistrer le nouveau score
        bool isRecord = best.Count == 0 || score > best[0].Score;

        string date = DateTime.Now.ToString("yyyy-MM-dd");
        scoreRepository.Save(new HighScore(score, difficulty.Name, game.Map.Name, date));

        WaveText.Text = result + "  –  " + score + " pts";
        if (isRecord)
        {
            MessageText.Text = "Nouveau record !";
        }
        else
        {
            MessageText.Text = "Record à battre : " + best[0].Score + " pts";
        }
        BackButton.IsVisible = true;
    }

    private void OnBack(object? sender, RoutedEventArgs e)
    {
        new StartWindow().Show();
        Close();
    }
}