using Blog.Fu.Common.Helper.File;

using ICSharpCode.SharpZipLib.Zip;

using Microsoft.AspNetCore.Http;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-08 12:35
// 新增内容：把原来放在 Blog.Fu.Common 中的 IFormFile 扩展（文件字节、zip 压缩、文件名转换、解压）
//           迁到 API 层，Common/Entities 不再需要引用 Microsoft.AspNetCore.App 框架。
public static class FormFileExtensions
{
    /// <summary>
    /// IFormFile 转字节数组
    /// </summary>
    public static byte[] FileToBytes(this IFormFile fileData)
    {
        using Stream inputStream = fileData.OpenReadStream();
        if (inputStream is not MemoryStream memoryStream)
        {
            memoryStream = new MemoryStream();
            inputStream.CopyTo(memoryStream);
        }
        using (memoryStream)
        {
            return memoryStream.ToArray();
        }
    }

    /// <summary>
    /// 压缩（zip 格式）
    /// </summary>
    /// <param name="file">上传文件</param>
    /// <param name="password">null 或空字符串表示不加密</param>
    // 修改人：fgz
    // 修改时间：2026-12-10 17:02
    // 修改内容：默认密码改为 null，不再为未传密码的压缩请求套用公开弱口令。
    public static byte[] ZipCompress(this IFormFile file, string? password = null)
    {
        return file.OpenReadStream().ZipCompress(file.FileName, password);
    }

    /// <summary>
    /// 按目标格式替换扩展名
    /// </summary>
    public static string ToFileType(this IFormFile file, string format)
    {
        return file.FileName.Replace(Path.GetExtension(file.FileName),
                format.Contains('.') ? format : $".{format}");
    }

    /// <summary>
    /// 解压 zip 文件到指定目录
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-03 18:02
    // 修改内容：原实现把客户端传入的 file.FileName 直接拼进路径并 File.Create，构造 ..\..\appsettings.json.zip
    //           即可路径穿越覆盖服务器文件。改为只取文件名、校验最终路径必须位于 basePath 下，并确保目录存在。
    // 修改人：fgz
    // 修改时间：2026-12-10 17:02
    // 修改内容：原实现用 GZipStream 解 ZIP，真实 zip 上传必然失败；改为 ZipInputStream 逐条目解压，
    //           并增加条目数、单文件、总大小和解压路径校验，防止 zip 炸弹与 zip-slip。
    public static void Decompress(this IFormFile file, string basePath)
    {
        const int maxEntries = 100;
        const long maxEntryBytes = 50L * 1024 * 1024;
        const long maxTotalBytes = 200L * 1024 * 1024;

        string fullBasePath = Path.GetFullPath(basePath);
        _ = Directory.CreateDirectory(fullBasePath);
        string basePathWithSeparator = fullBasePath.EndsWith(Path.DirectorySeparatorChar)
            ? fullBasePath
            : fullBasePath + Path.DirectorySeparatorChar;

        // 修改人：fgz
        // 修改时间：2026-12-10 19:00
        // 修改内容：SharpZipLib 对非法压缩包抛 ZipException，统一包装为 InvalidDataException，
        //           让上层返回 400 而不是 500。
        try
        {
        using Stream originalFileStream = file.OpenReadStream();
        using ZipInputStream zipStream = new(originalFileStream);
        long totalBytes = 0;
        int entryCount = 0;
        ZipEntry? entry;
        while ((entry = zipStream.GetNextEntry()) is not null)
        {
            entryCount++;
            if (entryCount > maxEntries)
            {
                throw new InvalidDataException("压缩包文件数量超过限制");
            }

            if (entry.IsDirectory)
            {
                continue;
            }

            string safeName = Path.GetFileName(entry.Name);
            if (string.IsNullOrWhiteSpace(safeName))
            {
                throw new InvalidDataException("压缩包包含非法文件名");
            }

            string targetPath = Path.GetFullPath(Path.Combine(fullBasePath, safeName));
            if (!targetPath.StartsWith(basePathWithSeparator, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("压缩包包含非法路径");
            }

            using (FileStream output = System.IO.File.Create(targetPath))
            {
                byte[] buffer = new byte[81920];
                long entryBytes = 0;
                int read;
                while ((read = zipStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    entryBytes += read;
                    totalBytes += read;
                    if (entryBytes > maxEntryBytes || totalBytes > maxTotalBytes)
                    {
                        throw new InvalidDataException("压缩包解压后体积超过限制");
                    }

                    output.Write(buffer, 0, read);
                }
            }
        }

        if (entryCount == 0)
        {
            throw new InvalidDataException("压缩包为空或格式不正确");
        }
        }
        catch (ZipException ex)
        {
            throw new InvalidDataException("压缩包格式不正确", ex);
        }
    }
}
