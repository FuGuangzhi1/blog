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
        // 修改人：fgz
        // 修改时间：2026-12-10 19:25
        // 修改内容：原实现用 Directory.Exists 判断且条件取反，文件或目录不存在时会直接抛异常；
        //           改为文件不存在返回 null，由调用方返回 404/提示。
        if (!File.Exists(filePath))
        {
            return null;
        }

        return new FileStream(filePath, FileMode.Open, FileAccess.Read,
            FileShare.Delete | FileShare.ReadWrite | FileShare.Read | FileShare.Write);
    }
    /// <summary>
    /// 读取文件流
    /// </summary>
    /// <param name="filePath"></param>
    public static async Task<byte[]?> ReadFileToByteAsync(this string filePath)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 19:25
        // 修改内容：同 ReadFileToStream，文件不存在时返回 null 而不是抛 DirectoryNotFound/FileNotFound。
        if (!File.Exists(filePath))
        {
            return null;
        }

        await using FileStream stream = new(filePath, FileMode.Open, FileAccess.Read,
            FileShare.Delete | FileShare.ReadWrite | FileShare.Read | FileShare.Write);
        return stream.StreamToBytes();
    }
    public static string GetExtension(this string path)
    {
        return Path.GetExtension(path);
    }

}