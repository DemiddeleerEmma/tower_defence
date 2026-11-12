namespace tower_defence;

interface IEnemyLoader
{
    List<EnemyType> Load(string path);
}