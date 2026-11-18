namespace tower_defence;

class TextWaveLoader : IWaveLoader
{
    public List<Wave> Load(string path)
    {
        List<Wave> waves = new List<Wave>();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            if (line.Trim() == "" || line.StartsWith("#"))
            {
                continue;
            }

            string[] parts = line.Split(';');

            int spawn_delay = int.Parse(parts[0]);

            List<string> enemy_names = new List<string>();
            for (int i = 1; i < parts.Length; i++)   // parts[0] est le déla
            {
                enemy_names.Add(parts[i].Trim());
            }

            waves.Add(new Wave(spawn_delay, enemy_names));
        }
        return waves;
    }
}