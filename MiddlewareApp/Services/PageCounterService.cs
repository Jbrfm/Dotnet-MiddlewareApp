namespace MiddlewareApp.Services;

public interface IPageCounterService
{
    void Increment(string path);
    int GetCount(string path);
}

public class PageCounterService : IPageCounterService
{
    private readonly Dictionary<string, int> _counts = new();

    public void Increment(string path)
    {
        if (_counts.ContainsKey(path))
            _counts[path]++;
        else
            _counts[path] = 1;
    }

    public int GetCount(string path) => _counts.ContainsKey(path) ? _counts[path] : 0;
}
