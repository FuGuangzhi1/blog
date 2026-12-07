using System.Text.Json.Serialization;

namespace Blog.Fu.API.Utilities.Internal;

// 修改人：fgz
// 修改时间：2026-12-07 15:35
// 修改内容：原文件同时放着动态 API 的 ApiFeatureProvider 与日期转换器；保留日期转换器，供全局 JSON 配置使用。
internal class DateTimeConverterUsingDateTimeParse : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return DateTime.Parse(reader.GetString()!);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("yyyy-MM-dd HH:mm:ss"));
    }
}
