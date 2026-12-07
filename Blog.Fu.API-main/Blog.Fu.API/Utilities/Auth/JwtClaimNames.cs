namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 14:05
// 新增内容：标准 JWT claim 名称。新 token 使用 sub/unique_name/name/role，
//           旧 User JSON claim 仅在过渡期通过配置开关保留。
internal static class JwtClaimNames
{
    public const string Subject = "sub";
    public const string Account = "unique_name";
    public const string Name = "name";
    public const string Role = "role";
    public const string LegacyUser = "User";
}
