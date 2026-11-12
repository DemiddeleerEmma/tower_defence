namespace tower_defence;

interface IMapLoader
{
    Map Load(int id, string name, string path);
}