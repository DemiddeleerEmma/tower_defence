using Avalonia.Controls;

namespace tower_defence;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        IMapLoader loader = new TextMapLoader();
        Map map = loader.Load(1, "Carte 1", "maps/map1.txt");
        Title = "Nombre de cases : " + map.Tiles.Count;

        MapRenderer renderer = new MapRenderer();
        renderer.Draw(map, GameCanvas);
    }
}