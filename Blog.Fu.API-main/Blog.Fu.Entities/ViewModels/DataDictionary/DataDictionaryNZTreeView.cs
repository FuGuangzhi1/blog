namespace Blog.Fu.Entities.ViewModels.DataDictionary;

/// <summary>
/// NG-zorro 树形数据格式
/// </summary>
public class DataDictionaryNZTreeView
{
    public DataDictionaryNZTreeView()
    {
        Children = new List<DataDictionaryNZTreeView>();
    }
    public string Title { get; set; } = null!;
    public string? Key { get; set; }
    public int Sort { get; set; }
    public bool Checked { get; set; }
    public bool Selectable { get; set; }
    public IList<DataDictionaryNZTreeView> Children { get; set; }

}
