using System.ComponentModel;

namespace Blog.Fu.EFCore.Extension.Entities;

public enum OperatorEnum
{
    [Description("等于")] Equals,
    [Description("不等于")] NotEqual,
    [Description("包含")] Contains,
    [Description("由什么开始")] StartsWith,
    [Description("由什么结束")] EndsWith,
    [Description("大于")] Greater,
    [Description("大于等于")] GreaterEqual,
    [Description("小于")] Less,
    [Description("小于等于")] LessEqual,
}
