using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class MapRenderer
{
    public void Draw(Map map, Canvas canvas)
    {
        int tileSize = RenderSettings.TileSize;

        foreach (Tile tile in map.Tiles)
        {
            Rectangle rect = new Rectangle();
            rect.Width = tileSize;
            rect.Height = tileSize;
            rect.Fill = GetColor(tile.Type);

            Canvas.SetLeft(rect, tile.X * tileSize);
            Canvas.SetTop(rect, tile.Y * tileSize);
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