namespace tower_defence;

class PathFinder
{
    public List<Tile> FindPath(Map map, Tile start, Tile goal)
    {
        Queue<Tile> queue = new Queue<Tile>();
        Dictionary<Tile, Tile?> parent = new Dictionary<Tile, Tile?>();
        parent[start] = null;
        queue.Enqueue(start);

        Tile? node = null;
        while (queue.Count > 0)
        {
            node = queue.Dequeue();
            if (node == goal)
            {
                break;
            }
            foreach (Tile successor in Successors(map, node))
            {
                if (!parent.ContainsKey(successor))
                {
                    parent[successor] = node;
                    queue.Enqueue(successor);
                }
            }
            node = null;
        }

        List<Tile> path = new List<Tile>();
        while (node != null)
        {
            path.Add(node);
            node = parent[node];
        }
        path.Reverse();
        return path;
    }

    private List<Tile> Successors(Map map, Tile node)
    {
        int[,] directions = { { 0, 1 }, { 0, -1 }, { 1, 0 }, { -1, 0 } };
        List<Tile> neighbours = new List<Tile>();

        for (int i = 0; i < 4; i++)
        {
            int nx = node.X + directions[i, 0];
            int ny = node.Y + directions[i, 1];
            Tile? neighbour = map.GetTile(nx, ny);

            if (neighbour != null && (neighbour.Type == TileType.Path || neighbour.Type == TileType.Base))
            {
                neighbours.Add(neighbour);
            }
        }
        return neighbours;
    }
}