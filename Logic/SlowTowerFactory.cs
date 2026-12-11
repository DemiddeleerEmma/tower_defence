namespace tower_defence;

class SlowTowerFactory : ITowerFactory
{
    public Tower Create(int x, int y)
    {
        return new SlowTower(x, y);
    }
}