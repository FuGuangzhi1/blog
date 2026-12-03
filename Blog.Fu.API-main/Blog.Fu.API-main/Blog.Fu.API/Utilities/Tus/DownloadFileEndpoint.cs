using tusdotnet.Interfaces;
using tusdotnet.Models;

namespace Blog.Fu.API.Utilities.Tus;

internal static class DownloadFileEndpoint
{
    public static async Task HandleRoute(HttpContext context)
    {
        DefaultTusConfiguration config = context.RequestServices.GetRequiredService<DefaultTusConfiguration>();

        if (config.Store is not ITusReadableStore store)
        {
            return;
        }

        string? fileId = (string?)context.Request.RouteValues["fileId"];
        ITusFile file = await store.GetFileAsync(fileId, context.RequestAborted);

        if (file == null)
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync($"File with id {fileId} was not found.", context.RequestAborted);
            return;
        }

        Stream fileStream = await file.GetContentAsync(context.RequestAborted);
        Dictionary<string, Metadata> metadata = await file.GetMetadataAsync(context.RequestAborted);

        context.Response.ContentType = GetContentTypeOrDefault(metadata);
        context.Response.ContentLength = fileStream.Length;

        if (metadata.TryGetValue("name", out Metadata? nameMeta))
        {
            context.Response.Headers.Append("Content-Disposition",
                new[] { $"attachment; filename=\"{nameMeta.GetString(Encoding.UTF8)}\"" });
        }

        using (fileStream)
        {
            await fileStream.CopyToAsync(context.Response.Body, 81920, context.RequestAborted);
        }
    }

    private static string GetContentTypeOrDefault(Dictionary<string, Metadata> metadata)
    {
        return metadata.TryGetValue("contentType", out Metadata? contentType) ? contentType.GetString(Encoding.UTF8) : "application/octet-stream";
    }
}
