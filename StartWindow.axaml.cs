using Avalonia.Controls;
using Avalonia.Interactivity;

namespace tower_defence;

public partial class StartWindow : Window
{
    private Difficulty selected = Difficulty.Easy;

    public StartWindow()
    {
        InitializeComponent();
        UpdateDifficultyText();
        JokeText.Text = new JokeProvider().PickRandom(AppPaths.Resolve("data/jokes.txt"));
        ShowScores();

        EasyButton.Click += OnEasy;
        MediumButton.Click += OnMedium;
        HardButton.Click += OnHard;
        StartButton.Click += OnStart;
    }

    private void ShowScores()
    {
        IScoreRepository repository = new TextScoreRepository();
        List<HighScore> top = repository.GetTop(5);

        if (top.Count == 0)
        {
            ScoresText.Text = "Aucune partie jouée pour l'instant.";
            return;
        }

        string text = "";
        for (int i = 0; i < top.Count; i++)
        {
            text += (i + 1) + ". " + top[i].Score + " pts  –  " + top[i].Difficulty
                  + "  –  " + top[i].MapName + "  –  " + top[i].Date + "\n";
        }
        ScoresText.Text = text;
    }

    private void UpdateDifficultyText()
    {
        DifficultyText.Text = "Difficulté choisie : " + selected.Name
                            + " (score × " + selected.ScoreMultiplier + ")";
    }

    private void OnEasy(object? sender, RoutedEventArgs e)
    {
        selected = Difficulty.Easy;
        UpdateDifficultyText();
    }

    private void OnMedium(object? sender, RoutedEventArgs e)
    {
        selected = Difficulty.Medium;
        UpdateDifficultyText();
    }

    private void OnHard(object? sender, RoutedEventArgs e)
    {
        selected = Difficulty.Hard;
        UpdateDifficultyText();
    }

    private void OnStart(object? sender, RoutedEventArgs e)
    {
        new MainWindow(selected).Show();
        Close();
    }
}