namespace Blog.Fu.EFCore.Exceptions
{
    public class DeleteException : Exception
    {
        public override string Message => "数据已经被删除了";
    }
    public class GuidException : Exception
    {
        public override string Message => $"Guid 不能是 00000000-0000-0000-0000-000000000000";
    }
    public class UpdateException : Exception
    {
        public override string Message => "修改数据不存在";

    }
}
