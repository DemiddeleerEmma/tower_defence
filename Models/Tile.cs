namespace tower_defence;

class Tile
{
    private int x, y;
    private TileType type;

    public int X { get { return x; } }
    public int Y { get { return y; } }
    public TileType Type
    {
        get { return type; }
        set { type = value; }
    }

    public Tile(int x, int y, TileType type)
    {
        this.x = x;
        this.y = y;
        this.type = type;
    }
}

enum TileType
{
    Grass,
    Path,
    Buildable,
    Spawn,
    Base,

}
