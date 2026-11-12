namespace tower_defence;

class TextMapLoader : IMapLoader
{
    public Map Load(int id, string name, string path)
    {
        string[] lines = File.ReadAllLines(path);
        int y_size = lines.Length;
        int x_size = lines[0].Length;

        Map map = new Map(id, name, x_size, y_size);

        for (int y = 0; y < y_size; y++)
        {
            for (int x = 0; x < x_size; x++)
            {
                char c = lines[y][x];
                map.SetTileType(x, y, CharToTileType(c));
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
            case '-': return TileType.Grass;
            default: return TileType.Grass;
        }
    }
}