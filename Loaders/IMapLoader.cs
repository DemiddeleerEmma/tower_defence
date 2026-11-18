namespace tower_defence;

interface IMapLoader
{
    Map Load(string name, string path);
}