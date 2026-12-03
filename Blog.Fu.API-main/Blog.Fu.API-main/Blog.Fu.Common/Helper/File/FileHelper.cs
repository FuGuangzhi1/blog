using Blog.Fu.Common.Extensions;

using ICSharpCode.SharpZipLib.Zip;

using Microsoft.AspNetCore.Http;

namespace Blog.Fu.Common.Helper.File;

public static class FileHelper
{
    /// <summary>
    /// 压缩（zip格式）
    /// </summary>
    /// <param name="file"></param>
    /// <param name="password">null或者 Empty 就是没有密码</param>
    /// <returns></returns>
    public static byte[] ZipCompress(this IFormFile file, string? password = "123456")
    {
        return file.OpenReadStream().StreamToBytes().ZipCompress(file.FileName, password);
    }

    /// <summary>
    /// 文件压缩
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="fileName"></param>
    /// <param name="password">null或者 Empty 就是没有密码</param>
    /// <returns></returns>
    public static byte[] ZipCompress(this Stream stream, string fileName, string? password = "123456")
    {
        return stream.StreamToBytes().ZipCompress(fileName, password);
    }

    /// <summary>
    /// 文件压缩
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="fileName"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    public static byte[] ZipCompress(this byte[] bytes, string fileName, string? password)
    {
        using MemoryStream memoryStream = new();
        using ZipOutputStream zipStream = new(memoryStream);
        if (password is not null and "")
        {
            zipStream.Password = password;//设置压缩包密码
        }

        ZipEntry entry = new(fileName)
        {
            DateTime = DateTime.Now,//创建时间
            IsUnicodeText = true
        };
        zipStream.PutNextEntry(entry);
        zipStream.Write(bytes, 0, bytes.Length);
        zipStream.CloseEntry();
        zipStream.Flush();//将缓冲区的数据写入到基础流
        zipStream.IsStreamOwner = false;
        zipStream.Finish();
        zipStream.Close();
        memoryStream.Position = 0;//重置流的位置为0，以保证读取整个压缩后的数据
        return memoryStream.ToArray();//将压缩后的数据读取到字节数组中
    }
    public static string ToFileType(this IFormFile file, string format)
    {
        return file.FileName.Replace(Path.GetExtension(file.FileName),
                format.Contains('.') ? format : $".{format}");
    }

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
        using var decompressionStream = new System.IO.Compression.GZipStream(originalFileStream, System.IO.Compression.CompressionMode.Decompress);
        decompressionStream.CopyTo(decompressedFileStream);
    }
}
