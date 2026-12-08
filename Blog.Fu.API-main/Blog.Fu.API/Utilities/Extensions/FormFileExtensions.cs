using Blog.Fu.Common.Helper.File;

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
    public static byte[] ZipCompress(this IFormFile file, string? password = "123456")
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
    /// 解压 gzip 文件到指定目录
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-03 18:02
    // 修改内容：原实现把客户端传入的 file.FileName 直接拼进路径并 File.Create，构造 ..\..\appsettings.json.zip
    //           即可路径穿越覆盖服务器文件。改为只取文件名、校验最终路径必须位于 basePath 下，并确保目录存在。
    public static void Decompress(this IFormFile file, string basePath)
    {
        string safeFileName = Path.GetFileName(file.FileName);
        string newFileName = Path.GetFileNameWithoutExtension(safeFileName);
        if (string.IsNullOrWhiteSpace(newFileName))
        {
            throw new InvalidDataException("非法的压缩包文件名");
        }

        string fullBasePath = Path.GetFullPath(basePath);
        _ = Directory.CreateDirectory(fullBasePath);

        string targetPath = Path.GetFullPath(Path.Combine(fullBasePath, newFileName));
        string basePathWithSeparator = fullBasePath.EndsWith(Path.DirectorySeparatorChar)
            ? fullBasePath
            : fullBasePath + Path.DirectorySeparatorChar;
        if (!targetPath.StartsWith(basePathWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("非法的压缩包文件名");
        }

        using var originalFileStream = file.OpenReadStream();
        using FileStream decompressedFileStream = System.IO.File.Create(targetPath);
        using var decompressionStream = new System.IO.Compression.GZipStream(
            originalFileStream, System.IO.Compression.CompressionMode.Decompress);
        decompressionStream.CopyTo(decompressedFileStream);
    }
}
