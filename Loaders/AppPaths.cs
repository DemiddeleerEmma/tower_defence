namespace tower_defence;

static class AppPaths
{
    public static string Resolve(string relativePath)
    {
        return Path.Combine(AppContext.BaseDirectory, relativePath);
    }
}