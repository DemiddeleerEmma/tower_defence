namespace tower_defence;

class ArrowTowerFactory : ITowerFactory
{
    public Tower Create(int x, int y)
    {
        return new ArrowTower(x, y);
    }
}