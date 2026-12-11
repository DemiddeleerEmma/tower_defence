namespace tower_defence;

interface ITowerFactory
{
    Tower Create(int x, int y);
}