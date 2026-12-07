using System.Collections.Concurrent;

namespace Blog.Fu.API.Utilities.Localization;

// 新增人：fgz
// 新增时间：2026-12-08 09:05
// 新增内容：统一把 AJAXResult.Message 按 language 头翻译。现有业务代码里的中文提示不需要逐个改，
//           只要在 wwwroot/language/messages 下维护“中文原文 -> 目标语言”的词典即可；
//           未命中的消息保持原样，避免影响未知业务文案。
internal sealed class MessageLocalizationFilter(IWebHostEnvironment environment) : IAsyncResultFilter
{
    private static readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> Cache = new();

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult { Value: AJAXResult result }
            && !string.IsNullOrWhiteSpace(result.Message))
        {
            string language = LanguageResolver.Resolve(context.HttpContext);
            IReadOnlyDictionary<string, string> dictionary = Load(language);
            if (dictionary.Count == 0 && language != "en_GB")
            {
                dictionary = Load("en_GB");
            }
            if (dictionary.Count == 0 && language != "zh_CN")
            {
                dictionary = Load("zh_CN");
            }

            if (dictionary.TryGetValue(result.Message, out string? translated)
                && !string.IsNullOrWhiteSpace(translated))
            {
                result.Message = translated;
            }
        }

        _ = await next();
    }

    private IReadOnlyDictionary<string, string> Load(string language)
    {
        string root = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        string path = Path.Combine(root, "language", "messages", $"{language}.json");
        return Cache.GetOrAdd(path, static file =>
        {
            try
            {
                if (!File.Exists(file))
                {
                    return new Dictionary<string, string>();
                }

                return File.ReadAllText(file).ToObject<Dictionary<string, string>>()
                    ?? new Dictionary<string, string>();
            }
            catch (IOException)
            {
                return new Dictionary<string, string>();
            }
            catch (UnauthorizedAccessException)
            {
                return new Dictionary<string, string>();
            }
        });
    }
}
