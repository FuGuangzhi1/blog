namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 文件格式限制
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal class FileFormatAttribute(string strings) : ActionFilterAttribute
{
    public string Strings { get; } = strings;

    // 修改人：fgz
    // 修改时间：2026-12-05 15:35
    // 修改内容：扩展名比较改为忽略大小写，并支持 IFormFile 数组；
    //           空文件名直接拒绝，避免 GetExtension 抛异常。
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        string[] allowedExtensions = Strings.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => $".{x.Trim()}")
            .ToArray();

        foreach (KeyValuePair<string, object?> argument in context.ActionArguments)
        {
            IEnumerable<IFormFile> files = argument.Value switch
            {
                IFormFile file => [file],
                IEnumerable<IFormFile> fileList => fileList,
                _ => []
            };

            foreach (IFormFile file in files)
            {
                string extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(extension)
                    || !allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    context.Result = Warning(message: $"文件格式只能是{Strings}格式！");
                    return;
                }

                // 修改人：fgz
                // 修改时间：2026-12-08 11:15
                // 修改内容：只校验扩展名可以被改名的恶意文件绕过，补常见类型的文件头（魔数）校验；
                //           没有稳定签名的文本类扩展名保持放行，避免误伤合法文件。
                if (!HasValidSignature(file, extension))
                {
                    context.Result = Warning(message: $"文件内容与扩展名 {extension} 不匹配！");
                    return;
                }
            }
        }

        base.OnActionExecuting(context);
    }

    private static bool HasValidSignature(IFormFile file, string extension)
    {
        string normalizedExtension = extension.ToLowerInvariant();
        ReadOnlySpan<byte> expected = normalizedExtension switch
        {
            ".jpg" or ".jpeg" => [0xFF, 0xD8, 0xFF],
            ".png" => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A],
            ".gif" => "GIF8"u8,
            ".bmp" => "BM"u8,
            ".webp" => "RIFF"u8,
            ".pdf" => "%PDF"u8,
            ".zip" or ".xlsx" or ".docx" or ".pptx" => "PK"u8,
            ".xls" or ".doc" => [0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1],
            ".rar" => "Rar!"u8,
            ".7z" => [0x37, 0x7A, 0xBC, 0xAF, 0x27, 0x1C],
            _ => default
        };

        try
        {
            using Stream stream = file.OpenReadStream();
            Span<byte> header = stackalloc byte[12];
            int read = stream.Read(header);

            if (normalizedExtension is ".mp4" or ".mov")
            {
                return read >= 8 && header.Slice(4, 4).SequenceEqual("ftyp"u8);
            }

            if (normalizedExtension == ".webp")
            {
                return read >= 12
                    && header[..4].SequenceEqual("RIFF"u8)
                    && header.Slice(8, 4).SequenceEqual("WEBP"u8);
            }

            return expected.IsEmpty || (read >= expected.Length && header[..expected.Length].SequenceEqual(expected));
        }
        catch (Exception)
        {
            return false;
        }
    }
}
