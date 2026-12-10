using Blog.Fu.API.Utilities.ExceptionClass;

using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// Ffmpeg控制器
/// </summary>
// 修改人：fgz
// 修改时间：2026-12-03 18:20
// 修改内容：原来是 [Anonymity]，任何人都能匿名触发 CPU 密集的 ffmpeg 转码（DoS），且 FileFormatConversion
//           把客户端后缀拼进 cmd.exe（命令注入）。改为需要“主角”角色，命令执行不再经过 shell。
[TypeFilter(typeof(CurrentLimitingAttribute))]
public sealed class FfmpegController(
    IWebHostEnvironment hostingEnvironment,
    ILogInterface logInterface,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    /// <summary>
    /// MP4转GIF并以流方式返回，文件大小需小于18MB
    /// </summary>
    /// <param name="file">输入的MP4文件</param>
    /// <returns></returns>
    public async Task MP4ToGifResponseStream(IFormFile file)
    {
        string id = GuidHelper.GetNewSqlGuid().ToString();
        string savePath = Path.Combine(hostingEnvironment.WebRootPath, "file", "useless", $"{id}.mp4");
        using (FileStream fileStream = new(savePath, FileMode.OpenOrCreate))
        {
            await file.CopyToAsync(fileStream);
        };

        string conversionPath = Path.Combine(hostingEnvironment.WebRootPath, "file", "newFile", $"{id}.gif");
        string output = await ExecuteFfmpegAsync(savePath, conversionPath, "-t", "8");

        _ = await logInterface.WriteLogAsync(ILogInterface.LogType.Info, $"output:{output}");

        await using Stream fileGif = conversionPath.ReadFileToStream()!;

        string[] fileArray =
        [
            savePath,
            conversionPath
        ];
        fileArray.MyForEach(x => x.DeleteFile());

        await HttpContext.DownloadAsync(fileGif, file.FileName.Replace(".mp4", ".gif"), "gif".FindContentTypeBySuffix());
    }

    /// <summary>
    /// MP4转GIF并以Base64格式返回，文件大小需小于18MB
    /// </summary>
    /// <param name="file">输入的MP4文件</param>
    /// <returns></returns>
    public async Task<IActionResult> MP4ToGifResponseBase64(IFormFile file)
    {
        string id = GuidHelper.GetNewSqlGuid().ToString();
        string savePath = Path.Combine(hostingEnvironment.WebRootPath, "file", "useless", $"{id}.mp4");
        using (FileStream fileStream = new(savePath, FileMode.OpenOrCreate))
        {
            await file.CopyToAsync(fileStream);
        };

        string conversionPath = Path.Combine(hostingEnvironment.WebRootPath, "file", "newFile", $"{id}.gif");
        string output = await ExecuteFfmpegAsync(savePath, conversionPath, "-t", "8");

        _ = await logInterface.WriteLogAsync(ILogInterface.LogType.Info, $"output:{output}");

        await using Stream fileGif = conversionPath.ReadFileToStream()!;

        string[] fileArray =
        [
            savePath,
            conversionPath
        ];
        fileArray.MyForEach(x => x.DeleteFile());

        return Success(
            data: new
            {
                dataBase64 = "data:image/gif;base64," + fileGif.ToBase64(),
                fileName = file.FileName.Replace(".mp4", ".gif")
            });
    }

    /// <summary>
    /// 文件格式转换
    /// </summary>
    /// <param name="file">输入的文件</param>
    /// <param name="newFileSuffix">新文件的后缀名</param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-07 09:41
    // 修改内容：移除冗余的 SystemFilter；类上已有 [Role("主角")]，继续由真实角色校验保护。
    public async Task FileFormatConversion(IFormFile file, string newFileSuffix)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:22
        // 修改内容：后缀只允许字母数字（1-8 位）并强制以点开头，杜绝命令注入；同时确保临时目录存在。
        newFileSuffix = newFileSuffix.StartsWith('.') ? newFileSuffix : '.' + newFileSuffix;
        if (!Regex.IsMatch(newFileSuffix, @"^\.[A-Za-z0-9]{1,8}$"))
        {
            throw new MyFormatException("非法的文件后缀");
        }

        string oldFileSuffix = Path.GetExtension(file.FileName);
        string id = GuidHelper.GetNewSqlGuid().ToString();
        string uselessDirectory = Path.Combine(hostingEnvironment.WebRootPath, "file", "useless");
        string newFileDirectory = Path.Combine(hostingEnvironment.WebRootPath, "file", "newFile");
        _ = Directory.CreateDirectory(uselessDirectory);
        _ = Directory.CreateDirectory(newFileDirectory);

        string savePath = Path.Combine(uselessDirectory, $"{id}.{oldFileSuffix}");
        using (FileStream fileStream = new(savePath, FileMode.OpenOrCreate))
        {
            await file.CopyToAsync(fileStream);
        };

        string conversionPath = Path.Combine(newFileDirectory, $"{id}{newFileSuffix}");
        string output = await ExecuteFfmpegAsync(savePath, conversionPath);

        _ = await logInterface.WriteLogAsync(ILogInterface.LogType.Info, $"output:{output}");

        await using Stream newFile = conversionPath.ReadFileToStream()!;

        string[] fileArray =
        [
            savePath,
            conversionPath
        ];
        fileArray.MyForEach(x => x.DeleteFile());

        await HttpContext.DownloadAsync(newFile, file.FileName.Replace(Path.GetExtension(file.FileName), newFileSuffix), newFileSuffix[1..].FindContentTypeBySuffix());
    }

    // 修改人：fgz
    // 修改时间：2026-12-03 18:24
    // 修改内容：不再通过 cmd.exe 拼接命令行，改为 ProcessStartInfo.ArgumentList 直接调用 ffmpeg，
    //           同时并行读取 stdout/stderr 避免管道缓冲区写满导致进程死锁。
    private static async Task<string> ExecuteFfmpegAsync(string inputPath, string outputPath, params string[] extraArguments)
    {
        ProcessStartInfo startInfo = new("ffmpeg")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        foreach (string argument in extraArguments)
        {
            startInfo.ArgumentList.Add(argument);
        }
        startInfo.ArgumentList.Add("-y");
        startInfo.ArgumentList.Add("-i");
        startInfo.ArgumentList.Add(inputPath);
        startInfo.ArgumentList.Add(outputPath);

        using Process process = new() { StartInfo = startInfo };
        _ = process.Start();

        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
        Task<string> standardError = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        string output = await standardError;
        _ = await standardOutput;
        return output;
    }
}