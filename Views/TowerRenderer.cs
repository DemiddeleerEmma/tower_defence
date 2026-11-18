using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class TowerRenderer
{
    public void Draw(Game game, Canvas canvas)
    {
        int tileSize = RenderSettings.TileSize;
        double size = tileSize * 0.7;

        foreach (Tower tower in game.Towers)
        {
            double left = tower.X * tileSize + tileSize / 2 - size / 2;
            double top = tower.Y * tileSize + tileSize / 2 - size / 2;

            // Le carré, avec la couleur du type de tour
            Rectangle rect = new Rectangle();
            rect.Width = size;
            rect.Height = size;
            rect.Fill = Brush.Parse(tower.Color);
            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);
            canvas.Children.Add(rect);

            // La lettre et le niveau, centrés dans le carré
            TextBlock label = new TextBlock();
            label.Text = tower.Symbol + tower.Level;
            label.Foreground = Brushes.White;
            label.FontWeight = FontWeight.Bold;
            label.FontSize = 11;
            label.Width = size;
            label.TextAlignment = TextAlignment.Center;
            Canvas.SetLeft(label, left);
            Canvas.SetTop(label, top + size / 2 - 8);
            canvas.Children.Add(label);
        }
    }
}