namespace tower_defence;

class JokeProvider
{
    private Random random = new Random();

    public string PickRandom(string path)
    {
        if (!File.Exists(path))
        {
            return "";
        }

        List<string> jokes = new List<string>();
        foreach (string line in File.ReadAllLines(path))
        {
            if (line.Trim() != "")
            {
                jokes.Add(line.Trim());
            }
        }

        if (jokes.Count == 0)
        {
            return "";
        }
        return jokes[random.Next(jokes.Count)];
    }
}