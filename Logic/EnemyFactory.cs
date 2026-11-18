namespace tower_defence;

class EnemyFactory
{
    private List<EnemyType> types;

    public EnemyFactory(List<EnemyType> types)
    {
        this.types = new List<EnemyType>(types);
    }

    public Enemy Create(string name)
    {
        foreach (EnemyType type in types)
        {
            if (type.Name == name)
            {
                return new Enemy(type);
            }
        }
        throw new ArgumentException("Type d'ennemi inconnu : " + name);
    }
}