namespace tower_defence;

interface IWaveLoader
{
    List<Wave> Load(string path);
}