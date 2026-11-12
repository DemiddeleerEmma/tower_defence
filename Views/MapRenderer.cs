using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class MapRenderer
{
    private const int TileSize = 40;

    public void Draw(Map map, Canvas canvas)
    {
        foreach (Tile tile in map.Tiles)
        {
            Rectangle rect = new Rectangle();
            rect.Width = TileSize;
            rect.Height = TileSize;
            rect.Fill = GetColor(tile.Type);

            Canvas.SetLeft(rect, tile.X * TileSize);
            Canvas.SetTop(rect, tile.Y * TileSize);
            canvas.Children.Add(rect);
        }
    }

    private IBrush GetColor(TileType type)
    {
        switch (type)
        {
            case TileType.Grass: return Brushes.Green;
            case TileType.Path: return Brushes.SandyBrown;
            case TileType.Buildable: return Brushes.Gray;
            case TileType.Spawn: return Brushes.Purple;
            case TileType.Base: return Brushes.Orange;
            default: return Brushes.DarkGreen;
        }
    }
}