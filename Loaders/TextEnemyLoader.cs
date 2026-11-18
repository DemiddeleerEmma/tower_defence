using System.Globalization;

namespace tower_defence;

class TextEnemyLoader : IEnemyLoader
{
    public List<EnemyType> Load(string path)
    {
        List<EnemyType> types = new List<EnemyType>();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            if (line.Trim() == "" || line.StartsWith("#"))
            {
                continue;
            }

            string[] parts = line.Split(';');

            string name = parts[0].Trim();
            // point décimal, quelle que soit la langue de l'ordinateur
            double speed = double.Parse(parts[1], CultureInfo.InvariantCulture);
            int strength = int.Parse(parts[2], CultureInfo.InvariantCulture);
            int defense = int.Parse(parts[3], CultureInfo.InvariantCulture);
            int drop_value = int.Parse(parts[4], CultureInfo.InvariantCulture);
            string color = parts[5].Trim();

            types.Add(new EnemyType(name, speed, strength, defense, drop_value, color));
        }
        return types;
    }
}