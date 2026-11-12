using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class EnemyRenderer
{
    private const int TileSize = 40;

    public void Draw(Game game, Canvas canvas)
    {
        double size = TileSize / 10.0;

        foreach (Enemy enemy in game.Enemies)
        {
            Ellipse circle = new Ellipse();
            circle.Width = size;
            circle.Height = size;
            circle.Fill = Brushes.Red;

            double x = game.GetEnemyX(enemy) * TileSize;
            double y = game.GetEnemyY(enemy) * TileSize;

            Canvas.SetLeft(circle, x + TileSize / 2 - size / 2);
            Canvas.SetTop(circle, y + TileSize / 2 - size / 2);
            canvas.Children.Add(circle);
        }
    }
}