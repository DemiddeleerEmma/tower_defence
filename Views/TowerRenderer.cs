using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class TowerRenderer
{
    private const int TileSize = 40;

    public void Draw(Game game, Canvas canvas)
    {
        double size = TileSize * 0.7;

        foreach (Tower tower in game.Towers)
        {
            Rectangle rect = new Rectangle();
            rect.Width = size;
            rect.Height = size;
            rect.Fill = Brushes.RoyalBlue;

            Canvas.SetLeft(rect, tower.X * TileSize + TileSize / 2 - size / 2);
            Canvas.SetTop(rect, tower.Y * TileSize + TileSize / 2 - size / 2);
            canvas.Children.Add(rect);
        }
    }
}