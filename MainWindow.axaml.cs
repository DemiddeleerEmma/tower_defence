using Avalonia.Controls;

namespace tower_defence;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        IMapLoader loader = new TextMapLoader();
        Map map = loader.Load(1, "Carte 1", "maps/map1.txt");

        MapRenderer renderer = new MapRenderer();
        renderer.Draw(map, GameCanvas);

        Tile? spawn = map.FindTileOfType(TileType.Spawn);
        Tile? baseTile = map.FindTileOfType(TileType.Base);

        if (spawn != null && baseTile != null)
        {
            PathFinder pathFinder = new PathFinder();
            List<Tile> path = pathFinder.FindPath(map, spawn, baseTile);
            Title = "Longueur du chemin : " + path.Count;
        }
        else
        {
            Title = "Erreur : pas de Spawn ou pas de Base dans la carte";
        }
    }
}