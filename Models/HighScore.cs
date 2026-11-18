namespace tower_defence;

class HighScore : IComparable<HighScore>
{
    private int score;
    private string difficulty, map_name, date;

    public int Score { get { return score; } }
    public string Difficulty { get { return difficulty; } }
    public string MapName { get { return map_name; } }
    public string Date { get { return date; } }

    public HighScore(int score, string difficulty, string map_name, string date)
    {
        this.score = score;
        this.difficulty = difficulty;
        this.map_name = map_name;
        this.date = date;
    }

    public int CompareTo(HighScore? other)
    {
        if (other == null)
        {
            return -1;
        }
        return other.score.CompareTo(this.score); // ordre décroissant
    }
}