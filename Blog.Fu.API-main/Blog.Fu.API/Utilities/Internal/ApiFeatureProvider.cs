using System.Text.Json.Serialization;

namespace Blog.Fu.API.Utilities.Internal;
internal class ApiFeatureProvider : ControllerFeatureProvider
{
    protected override bool IsController(TypeInfo typeInfo)
    {
        return !(!typeof(IAutoApi).IsAssignableFrom(typeInfo) ||
                !typeInfo.IsPublic ||
                typeInfo.IsAbstract ||
                typeInfo.IsGenericType);
    }
}
//全局时间格式序列化处理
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
