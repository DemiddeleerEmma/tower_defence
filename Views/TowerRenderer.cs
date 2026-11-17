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
            double left = tower.X * TileSize + TileSize / 2 - size / 2;
            double top = tower.Y * TileSize + TileSize / 2 - size / 2;

            Rectangle rect = new Rectangle();
            rect.Width = size;
            rect.Height = size;
            rect.Fill = Brush.Parse(tower.Color);
            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);
            canvas.Children.Add(rect);

            TextBlock label = new TextBlock();
            label.Text = tower.Symbol;
            label.Foreground = Brushes.White;
            label.FontWeight = FontWeight.Bold;
            label.FontSize = 16;
            label.Width = size;
            label.TextAlignment = TextAlignment.Center;
            Canvas.SetLeft(label, left);
            Canvas.SetTop(label, top + size / 2 - 11);
            canvas.Children.Add(label);
        }
    }
}