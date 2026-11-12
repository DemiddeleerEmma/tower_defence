class Map
{
    public string name;
    public int ID, X_size, Y_size, board;
    public Map(int ID, string name)
    {
        this.ID = ID;
        this.name = name;
        this.X_size = 0;
        this.Y_size = 0;
        this.board = 0;
    }
    public void characteristics(int X_size, int Y_size, int board)
    {
        this.X_size = X_size;
        this.Y_size = Y_size;
        this.board = board;
    }
}

