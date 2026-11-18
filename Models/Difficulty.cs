namespace tower_defence;

public class Difficulty
{
    public static readonly Difficulty Easy = new Difficulty("Facile", "data/waves_easy.txt", 1, 1.0);
    public static readonly Difficulty Medium = new Difficulty("Moyen", "data/waves_medium.txt", 2, 1.2);
    public static readonly Difficulty Hard = new Difficulty("Difficile", "data/waves_hard.txt", 3, 1.3);

    private string name, wave_file;
    private int score_multiplier;
    private double health_growth;

    public string Name { get { return name; } }
    public string WaveFile { get { return wave_file; } }
    public int ScoreMultiplier { get { return score_multiplier; } }
    public double HealthGrowth { get { return health_growth; } }

    public Difficulty(string name, string wave_file, int score_multiplier, double health_growth)
    {
        this.name = name;
        this.wave_file = wave_file;
        this.score_multiplier = score_multiplier;
        this.health_growth = health_growth;
    }
}