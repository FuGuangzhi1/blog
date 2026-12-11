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
    // 修改人：fgz
    // 修改时间：2026-12-10 17:00
    // 修改内容：默认密码由 "123456" 改为 null，避免所有未传密码的压缩包都使用弱口令。
    public static byte[] ZipCompress(this Stream stream, string fileName, string? password = null)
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
        // 修改人：fgz
        // 修改时间：2026-12-10 17:00
        // 修改内容：原条件 password is not null and "" 只有空字符串才为 true，非空密码从未生效；
        //           改为非空才设置密码。
        if (!string.IsNullOrEmpty(password))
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
