using tusdotnet.Interfaces;
using tusdotnet.Models;

namespace Blog.Fu.API.Utilities.Tus;

internal static class DownloadFileEndpoint
{
    public static async Task HandleRoute(HttpContext context, DefaultTusConfiguration config)
    {

        if (config.Store is not ITusReadableStore store)
        {
            return;
        }

        string? fileId = (string?)context.Request.RouteValues["fileId"];

        // 新增人：fgz
        // 新增时间：2026-12-24 18:10
        // 新增内容：仅接受 tusdotnet 默认 GuidFileIdProvider 生成的 GUID 文件 ID，非法输入直接 404，
        //           并只保留文件名部分，避免任意路径字符进入存储访问与归属校验流程。
        if (!Guid.TryParse(fileId, out _))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        string safeFileId = Path.GetFileName(fileId);
        ITusFile file = await store.GetFileAsync(safeFileId, context.RequestAborted);

        if (file == null)
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync($"File with id {fileId} was not found.", context.RequestAborted);
            return;
        }

        // 修改人：fgz
        // 修改时间：2026-12-08 12:25
        // 修改内容：下载前校验文件归属，只有上传者本人或管理员可以读取。
        string storagePath = context.RequestServices.GetRequiredService<TusDiskStorageOptionHelper>().StorageDiskPath;
        if (string.IsNullOrEmpty(fileId) || !TusOwnership.IsAllowed(context, storagePath, fileId))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        Stream fileStream = await file.GetContentAsync(context.RequestAborted);
        Dictionary<string, Metadata> metadata = await file.GetMetadataAsync(context.RequestAborted);

        // 修改人：fgz
        // 修改时间：2026-12-08 10:55
        // 修改内容：不再信任客户端上传时声明的 Content-Type，统一按二进制附件返回并加 nosniff，
        //           避免 text/html 等类型形成同源存储型 XSS；文件名去掉 CR/LF/引号并做 URL 编码。
        context.Response.ContentType = "application/octet-stream";
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.ContentLength = fileStream.Length;

        if (metadata.TryGetValue("name", out Metadata? nameMeta))
        {
            string fileName = nameMeta.GetString(Encoding.UTF8)
                .Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Replace("\"", string.Empty);
            context.Response.Headers.Append("Content-Disposition",
                new[] { $"attachment; filename*=UTF-8''{Uri.EscapeDataString(fileName)}" });
        }

        using (fileStream)
        {
            await fileStream.CopyToAsync(context.Response.Body, 81920, context.RequestAborted);
        }
    }
}
