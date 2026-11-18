using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace tower_defence;

class EnemyRenderer
{
    public void Draw(Game game, Canvas canvas)
    {
        int tileSize = RenderSettings.TileSize;
        double size = tileSize / 6.0;

        foreach (Enemy enemy in game.Enemies)
        {
            Ellipse circle = new Ellipse();
            circle.Width = size;
            circle.Height = size;
            circle.Fill = Brush.Parse(enemy.Color);

            double x = game.GetEnemyX(enemy) * tileSize;
            double y = game.GetEnemyY(enemy) * tileSize;

            Canvas.SetLeft(circle, x + tileSize / 2 - size / 2);
            Canvas.SetTop(circle, y + tileSize / 2 - size / 2);
            canvas.Children.Add(circle);
        }
    }
}