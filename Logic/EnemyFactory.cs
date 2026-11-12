namespace tower_defence;

class EnemyFactory
{
    private List<EnemyType> types;

    public EnemyFactory(List<EnemyType> types)
    {
        this.types = types;
    }

    public Enemy Create(string name)
    {
        foreach (EnemyType type in types)
        {
            if (type.Name == name)
            {
                Enemy enemy = new Enemy(type.Name, type.Name);
                enemy.characteristics(type.Speed, type.Strength, type.Defense, type.DropValue);
                return enemy;
            }
        }
        throw new ArgumentException("Type d'ennemi inconnu : " + name);
    }
}