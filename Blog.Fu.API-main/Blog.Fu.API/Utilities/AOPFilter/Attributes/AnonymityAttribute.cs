namespace Blog.Fu.API.Utilities.AOPFilter.Attributes;
/// <summary>
///  Anonymous identification of a controller that can be authenticated without authentication
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class AnonymityAttribute : Attribute
{
}

