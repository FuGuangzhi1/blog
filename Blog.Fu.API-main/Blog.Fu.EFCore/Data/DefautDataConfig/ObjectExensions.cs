using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.EFCore.Data.DefautDataConfig;

public static partial class Extensions
{
    /// <summary>
    /// Initialization of database entity base data
    /// </summary>
    /// <param name="object"></param>
    /// <param name="isAddIdValue"></param>
    public static void InitDomainEntity<T>(this T @object) where T : IEntityCommon, ISoftDelete
    {
        @object.CreateTime = DateTime.Now;
        @object.UpdateTime = null;
        @object.IsDeleted = false;
        @object.Creator = "System";
    }
    /// <summary>
    /// Initialization of database entity base data
    /// </summary>
    /// <param name="object"></param>
    /// <param name="isAddIdValue"></param>
    public static void InitDomainEntity<T>(this T @object, bool isAddIdValue = false) where T : BaseModel
    {
        @object.CreateTime = DateTime.Now;
        @object.UpdateTime = null;
        @object.IsDeleted = false;
        @object.Creator = "System";
        if (isAddIdValue)
        {
            @object.ID = GuidHelper.GetNewSqlGuid();
        }
    }

}

