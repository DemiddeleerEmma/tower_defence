namespace tower_defence;

class RandomMapPicker
{
    private Random random = new Random();

    public string PickMap(string folder)
    {
        string[] files = Directory.GetFiles(folder, "*.txt");

        if (files.Length == 0)
        {
            throw new InvalidOperationException("Aucune carte trouvée dans le dossier " + folder);
        }

        int index = random.Next(files.Length);
        return files[index];
    }
}