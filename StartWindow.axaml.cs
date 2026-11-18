using Avalonia.Controls;
using Avalonia.Interactivity;

namespace tower_defence;

public partial class StartWindow : Window
{
    private Difficulty easy = new Difficulty("Facile", "data/waves_easy.txt", 1);
    private Difficulty medium = new Difficulty("Moyen", "data/waves_medium.txt", 2);
    private Difficulty hard = new Difficulty("Difficile", "data/waves_hard.txt", 3);
    private Difficulty selected;

    public StartWindow()
    {
        InitializeComponent();

        selected = easy;
        UpdateDifficultyText();

        JokeText.Text = new JokeProvider().PickRandom("data/jokes.txt");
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
        selected = easy;
        UpdateDifficultyText();
    }

    private void OnMedium(object? sender, RoutedEventArgs e)
    {
        selected = medium;
        UpdateDifficultyText();
    }

    private void OnHard(object? sender, RoutedEventArgs e)
    {
        selected = hard;
        UpdateDifficultyText();
    }

    private void OnStart(object? sender, RoutedEventArgs e)
    {
        MainWindow game = new MainWindow(selected);
        game.Show();
        Close();
    }
}