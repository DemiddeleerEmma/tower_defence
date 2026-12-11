namespace tower_defence;

class TowerCatalog
{
    private List<ITowerFactory> factories;

    public List<ITowerFactory> Factories { get { return new List<ITowerFactory>(factories); } }

    public TowerCatalog()
    {
        factories = new List<ITowerFactory>();
        factories.Add(new BasicTowerFactory());
        factories.Add(new ArrowTowerFactory());
        factories.Add(new SlowTowerFactory());
    }
}