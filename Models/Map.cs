namespace tower_defence;

class Map
{
    private string name;
    private int id, x_size, y_size;
    private List<Tile> tiles;

    public string Name { get { return name; } }
    public int Id { get { return id; } }
    public int XSize { get { return x_size; } }
    public int YSize { get { return y_size; } }
    public List<Tile> Tiles { get { return tiles; } }

    public Map(int id, string name, int x_size, int y_size)
    {
        this.id = id;
        this.name = name;
        this.x_size = x_size;
        this.y_size = y_size;
        this.tiles = new List<Tile>();

        for (int y = 0; y < y_size; y++)
        {
            for (int x = 0; x < x_size; x++)
            {
                tiles.Add(new Tile(x, y, TileType.Grass));
            }
        }
    }

    public void SetTileType(int x, int y, TileType type)
    {
        foreach (Tile tile in tiles)
        {
            if (tile.X == x && tile.Y == y)
            {
                tile.Type = type;
            }
        }
    }


    public Tile? GetTile(int x, int y)
    {
        foreach (Tile tile in tiles)
        {
            if (tile.X == x && tile.Y == y)
            {
                return tile;
            }
        }
        return null;
    }
    public Tile? FindTileOfType(TileType type)
    {
        foreach (Tile tile in tiles)
        {
            if (tile.Type == type)
            {
                return tile;
            }
        }
        return null;
    }
}