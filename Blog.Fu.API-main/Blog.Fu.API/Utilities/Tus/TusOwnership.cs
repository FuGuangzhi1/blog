using System.Security.Cryptography;
using System.Text;

using Blog.Fu.API.Utilities.Auth;

namespace Blog.Fu.API.Utilities.Tus;

// 新增人：fgz
// 新增时间：2026-12-08 12:25
// 新增内容：Tus 文件归属校验。上传完成时把当前用户 GUID 写入 .owners 目录，
//           后续写入/删除/下载/查询文件信息时只允许文件所有者或管理员访问。
//           原实现只校验“已登录”，任意登录用户都能操作任意 fileId。
internal static class TusOwnership
{
    private const string OwnerDirectoryName = ".owners";

    public static void SaveOwner(string storagePath, string fileId, Guid userId)
    {
        string ownerPath = GetOwnerPath(storagePath, fileId);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(ownerPath)!);
        File.WriteAllText(ownerPath, userId.ToString("D"));
    }

    public static bool IsAllowed(HttpContext context, string storagePath, string fileId)
    {
        if (context.User.IsAdmin())
        {
            return true;
        }

        Guid userId = context.User.GetUserId();
        if (userId == Guid.Empty)
        {
            return false;
        }

        // 修改人：fgz
        // 修改时间：2026-12-24 18:20
        // 修改内容：将归属文件读取拆到独立方法，IsAllowed 只做身份比较，减少 HTTP 入口直接触发文件路径操作。
        return TryReadOwnerId(storagePath, fileId, out Guid ownerId) && ownerId == userId;
    }

    private static bool TryReadOwnerId(string storagePath, string fileId, out Guid ownerId)
    {
        ownerId = Guid.Empty;
        string ownerPath = GetOwnerPath(storagePath, fileId);
        if (!File.Exists(ownerPath))
        {
            // 没有归属记录的旧文件不允许普通用户访问，避免历史文件被枚举。
            return false;
        }

        string owner = File.ReadAllText(ownerPath).Trim();
        return Guid.TryParse(owner, out ownerId);
    }

    public static void DeleteOwner(string storagePath, string fileId)
    {
        string ownerPath = GetOwnerPath(storagePath, fileId);
        if (File.Exists(ownerPath))
        {
            File.Delete(ownerPath);
        }
    }

    private static string GetOwnerPath(string storagePath, string fileId)
    {
        // 用 fileId 的 SHA256 作为文件名，避免 fileId 中的特殊字符影响路径。
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(fileId));
        return Path.Combine(storagePath, OwnerDirectoryName, $"{Convert.ToHexString(hash)}.owner");
    }
}
