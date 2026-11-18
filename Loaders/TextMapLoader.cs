namespace tower_defence;

class TextMapLoader : IMapLoader
{
    public Map Load(string name, string path)
    {
        string[] lines = File.ReadAllLines(path);
        int y_size = lines.Length;
        int x_size = lines[0].Length;

        Map map = new Map(name, x_size, y_size);

        for (int y = 0; y < y_size; y++)
        {
            if (lines[y].Length != x_size)
            {
                throw new FormatException("Carte " + path + ", ligne " + (y + 1) + " : longueur incorrecte.");
            }

            for (int x = 0; x < x_size; x++)
            {
                map.SetTileType(x, y, CharToTileType(lines[y][x]));
            }
        }
        return map;
    }

    private TileType CharToTileType(char c)
    {
        switch (c)
        {
            case 'S': return TileType.Spawn;
            case 'B': return TileType.Base;
            case '#': return TileType.Buildable;
            case '.': return TileType.Path;
            default: return TileType.Grass;
        }
    }
}