namespace tower_defence;

class BasicTowerFactory : ITowerFactory
{
    public Tower Create(int x, int y)
    {
        return new BasicTower(x, y);
    }
}