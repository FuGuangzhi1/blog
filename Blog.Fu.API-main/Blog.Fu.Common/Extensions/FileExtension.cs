using Microsoft.AspNetCore.Http;

/// <summary>
/// 文件扩展
/// </summary>
/// 
namespace Blog.Fu.Common.Extensions;

public static partial class Extensions
{
    /// <summary>
    /// 文件大小判断
    /// </summary>
    /// <param name="size"></param>
    /// <param name="legGalSize"></param>
    /// <param name="kbOrMB"></param>
    /// <returns></returns>
    public static bool FileLength(this long size, decimal legGalSize, bool kbOrMB = true)
    {
        if (kbOrMB)
        {
            decimal resultSize = size / 1024m;
            return legGalSize > resultSize;
        }
        else
        {
            decimal resultSize = size / 1024m;
            resultSize /= 1024;
            return legGalSize > resultSize;
        }
    }

    /// <summary>
    /// 创建文件
    /// </summary>
    /// <param name="filePath"></param>
    public static void CreateFile(this string filePath)
    {
        if (!Directory.Exists(filePath))
        {
            DirectoryInfo directoryInfo = new(filePath);
            directoryInfo.Create();
        }
    }

    /// <summary>
    /// 删除文件夹里面全部文件
    /// </summary>
    /// <param name="filePath"></param>
    public static void DeleteRootFile(this string filePath)
    {
        DirectoryInfo dir = new(filePath);
        FileSystemInfo[] fileinfo = dir.GetFileSystemInfos(); //返回目录中所有文件和子目录
        foreach (FileSystemInfo i in fileinfo)
        {
            if (i is DirectoryInfo) //判断是否文件夹
            {
                DirectoryInfo subdir = new(i.FullName);
                subdir.Delete(true); //删除子目录和文件
            }
            else
            {
                File.Delete(i.FullName); //删除指定文件
            }
        }
    }
    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="filePath"></param>
    public static void DeleteFile(this string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
    
    /// <summary>
    /// 读取文件流
    /// </summary>
    /// <param name="filePath"></param>
    public static Stream? ReadFileToStream(this string filePath)
    {
        return !Directory.Exists(filePath)
            ? new FileStream(filePath, FileMode.Open, FileAccess.Read,
      FileShare.Delete | FileShare.ReadWrite | FileShare.Read | FileShare.Write)
            : (Stream?)null;
    }
    /// <summary>
    /// 读取文件流
    /// </summary>
    /// <param name="filePath"></param>
    public static async Task<byte[]?> ReadFileToByteAsync(this string filePath)
    {
        await using var stream = (!Directory.Exists(filePath)
              ? new FileStream(filePath, FileMode.Open, FileAccess.Read,
        FileShare.Delete | FileShare.ReadWrite | FileShare.Read | FileShare.Write)
              : (Stream?)null);
        return stream?.StreamToBytes();
    }
    public static string GetExtension(this string path)
    {
        return Path.GetExtension(path);
    }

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
}