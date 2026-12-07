using System.Globalization;

namespace Blog.Fu.API.Utilities.Localization;

// 新增人：fgz
// 新增时间：2026-12-08 09:00
// 新增内容：后端语言解析。支持浏览器/前端传 language 头（zh-CN、en、de-DE、ja-JP 等），
//           没有时回退 Accept-Language，再回退中文；统一映射到资源文件名。
internal static class LanguageResolver
{
    public const string HeaderName = "language";

    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zh"] = "zh_CN",
        ["zh_cn"] = "zh_CN",
        ["zh_hans"] = "zh_CN",
        ["zh-hans"] = "zh_CN",
        ["chinese"] = "zh_CN",
        ["en"] = "en_GB",
        ["en_gb"] = "en_GB",
        ["en_us"] = "en_GB",
        ["en-us"] = "en_GB",
        ["english"] = "en_GB",
        ["de"] = "de_DE",
        ["de_de"] = "de_DE",
        ["de-de"] = "de_DE",
        ["german"] = "de_DE",
        ["ja"] = "ja_JP",
        ["ja_jp"] = "ja_JP",
        ["ja-jp"] = "ja_JP",
        ["japanese"] = "ja_JP"
    };

    public static string Normalize(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return "zh_CN";
        }

        string clean = language.Split(',', ';')[0].Trim();
        if (Aliases.TryGetValue(clean, out string? mapped))
        {
            return mapped;
        }

        try
        {
            CultureInfo culture = CultureInfo.GetCultureInfo(clean.Replace('_', '-'));
            string name = culture.Name.Replace('-', '_');
            if (name.StartsWith("de", StringComparison.OrdinalIgnoreCase))
            {
                return "de_DE";
            }
            if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            {
                return "ja_JP";
            }
            if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            {
                return "en_GB";
            }
            if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            {
                return "zh_CN";
            }
        }
        catch (CultureNotFoundException)
        {
            // 未知语言按中文处理。
        }

        return "zh_CN";
    }

    public static string Resolve(HttpContext context)
    {
        string header = context.Request.Headers[HeaderName].ToString();
        if (!string.IsNullOrWhiteSpace(header))
        {
            return Normalize(header);
        }

        string acceptLanguage = context.Request.Headers.AcceptLanguage.ToString();
        return Normalize(acceptLanguage);
    }
}
