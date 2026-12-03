using Blog.Fu.Entities.DomainModels.Attributes;

namespace Blog.Fu.API.Utilities.Extensions;
internal static partial class Extensions
{
    public static IEnumerable<SelectData> GetEntityFieldAndDescribe<Entity>()
    {
        return typeof(Entity).GetProperties()
         .Where(x => !Enumerable.Empty<string>().Append("ID")
         .Append("IsDeleted")
         .Append("CreatorID")
         .Append("LastModifiedID").Contains(x.Name))
         .Select(x => new SelectData
         {
             Id = x.Name,
             Value = (Attribute.GetCustomAttribute(x, typeof(DescriptionAttribute), false) as DescriptionAttribute)?.Description,
             Type = (Attribute.GetCustomAttribute(x, typeof(TypeAttribute), false) as TypeAttribute)?.TypeName.ToString(),
         });
    }

    public static async Task<Entity[]?> ActionResultToEntitiesAsync<Entity>(this Task<IActionResult> actionResult)
    {
        ObjectResult? data = (await actionResult) as ObjectResult;
        AJAXResult dataList = (data?.Value as AJAXResult)!;
        return dataList.Data as Entity[];
    }

}
