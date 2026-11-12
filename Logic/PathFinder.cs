namespace tower_defence;

class PathFinder
{
    public List<Tile> FindPath(Map map, Tile start, Tile goal)
    {
        Queue<Tile> q = new Queue<Tile>();
        Dictionary<Tile, Tile?> parent = new Dictionary<Tile, Tile?>();
        parent[start] = null;
        q.Enqueue(start);

        Tile? node = null;
        while (q.Count > 0)
        {
            node = q.Dequeue();
            if (node == goal)
            {
                break;
            }
            foreach (Tile successor in Successors(map, node))
            {
                if (!parent.ContainsKey(successor))
                {
                    parent[successor] = node;
                    q.Enqueue(successor);
                }
            }
            node = null;
        }

        List<Tile> res = new List<Tile>();
        while (node != null)
        {
            res.Add(node);
            node = parent[node];
        }
        res.Reverse();
        return res;
    }

    private List<Tile> Successors(Map map, Tile node)
    {
        int[,] directions = { { 0, 1 }, { 0, -1 }, { 1, 0 }, { -1, 0 } };
        List<Tile> res = new List<Tile>();

        for (int i = 0; i < 4; i++)
        {
            int nx = node.X + directions[i, 0];
            int ny = node.Y + directions[i, 1];
            Tile? neighbour = map.GetTile(nx, ny);

            if (neighbour != null && (neighbour.Type == TileType.Path || neighbour.Type == TileType.Base))
            {
                res.Add(neighbour);
            }
        }
        return res;
    }
}