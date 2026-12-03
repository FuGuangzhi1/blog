using Blog.Fu.Common.Helper.Excel.Attributes;

namespace Blog.Fu.Entities.DomainModels;

[Table("TestTable")]
public class TestTable : BaseModel
{
    [Sort(5)]
    [Title("数字测试")]
    public int IntTest { get; set; }
    [Title("字符串测试")]
    [Sort(3)]
    public string? StringTest { get; set; }
    [Title("时间测试")]
    [Sort(4)]
    public DateTime? DateTimeTest { get; set; }
    [Title("bit测试")]
    [Sort(6)]
    public bool BoolTest { get; set; }
    [Title("null测试")]
    [Sort(2)]
    public string? NullTest { get; set; } = null;
    [Title("空字符串测试")]
    [Sort(1)]
    public string? EmptyTest { get; set; } = string.Empty;

    /// <summary>
    /// rowversion，添加Timestamp特性标识, 乐观锁 异常 DbUpdateConcurrencyException
    /// </summary>
    //  [Timestamp]
    //  public byte[] TimeStamp { get; set; } = null!;
}

