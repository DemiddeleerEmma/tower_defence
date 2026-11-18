namespace tower_defence;

class TextScoreRepository : IScoreRepository
{
    private string path;

    public TextScoreRepository()
    {
        // dossier utilisateur : les scores survivent aux recompilations
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "tower_defence");
        Directory.CreateDirectory(folder);
        this.path = Path.Combine(folder, "scores.txt");
    }

    public void Save(HighScore highScore)
    {
        string line = highScore.Score + ";" + highScore.Difficulty + ";"
                    + highScore.MapName + ";" + highScore.Date;
        File.AppendAllLines(path, new List<string> { line });
    }

    public List<HighScore> GetTop(int count)
    {
        List<HighScore> scores = new List<HighScore>();

        if (!File.Exists(path))
        {
            return scores;
        }

        foreach (string line in File.ReadAllLines(path))
        {
            if (line.Trim() == "")
            {
                continue;
            }

            string[] parts = line.Split(';');
            int score = int.Parse(parts[0]);
            string difficulty = parts[1].Trim();
            string map_name = parts[2].Trim();
            string date = parts[3].Trim();

            scores.Add(new HighScore(score, difficulty, map_name, date));
        }

        scores.Sort();
        if (scores.Count > count)
        {
            return scores.GetRange(0, count);
        }
        return scores;
    }
}