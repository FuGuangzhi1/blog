namespace Blog.Fu.Common.Helper.Excel.Dictionary;

public sealed class SortSet
{
    private IEnumerable<(int, string)> set = [];
    public void Add(int sort, string Value)
    {
        set = set.Append((sort, Value)).OrderBy(x => x.Item1);
    }

    public IEnumerable<string> Get
      => set.Select(x => x.Item2);
    public void Clear()
    {
        set = [];
    }
}
