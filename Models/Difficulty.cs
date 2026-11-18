namespace tower_defence;

public class Difficulty
{
    private string name, wave_file;
    private int score_multiplier;

    public string Name { get { return name; } }
    public string WaveFile { get { return wave_file; } }
    public int ScoreMultiplier { get { return score_multiplier; } }

    public Difficulty(string name, string wave_file, int score_multiplier)
    {
        this.name = name;
        this.wave_file = wave_file;
        this.score_multiplier = score_multiplier;
    }
}