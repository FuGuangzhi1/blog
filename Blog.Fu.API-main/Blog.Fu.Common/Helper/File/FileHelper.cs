using Blog.Fu.Common.Extensions;

using ICSharpCode.SharpZipLib.Zip;

namespace Blog.Fu.Common.Helper.File;

public static class FileHelper
{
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
}
