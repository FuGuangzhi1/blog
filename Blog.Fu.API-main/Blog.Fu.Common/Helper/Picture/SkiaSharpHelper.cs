using Blog.Fu.Common.Extensions;

using SkiaSharp;

using System.Reflection;

using Tesseract;

namespace Blog.Fu.Common.Helper.Picture;

public static class SkiaSharpHelper
{
    /// <summary>
    /// Add watermark 添加水印
    /// </summary>
    /// <param name="img"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="watermarkText"></param>
    /// <returns></returns>
    public static byte[] AddWatermark(this byte[] img, string watermarkText = "小付同学", float x = 10, float y = 10)
    {
        // 加载原图片
        using SKBitmap bitmap = SKBitmap.Decode(img);

        // 创建画布，并在上面绘制水印文本
        using SKCanvas canvas = new(bitmap);

        // 设置字体，颜色和文本布局
        // 修改人：fgz
        // 修改时间：2026-12-10 17:55
        // 修改内容：SkiaSharp 3 的 SKPaint 字体属性已过时，改用 SKFont + DrawText 新重载。
        using SKTypeface? loadedTypeface = SKTypeface.FromFile("./wwwroot/fonts/SIMKAI.TTF");
        using SKFont font = new(loadedTypeface ?? SKTypeface.Default, 32);
        using SKPaint paint = new()
        {
            IsAntialias = true,
            Color = SKColors.Red,
        };

        // 绘制水印文本
        canvas.DrawText(watermarkText, x, y, SKTextAlign.Left, font, paint);
        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, 100);
        return data.ToArray();

    }
    /// <summary>
    /// 图片识别文字
    /// </summary>
    /// <returns></returns>
    public static string RecognizingTextImg(this byte[] img, string language = "eng")
    {

        SKBitmap image = SKBitmap.Decode(img);
        //image.Save("原图");
        //二值化
        //var binaryImage = image.ToBinary();
        //binaryImage.Save("二值化");
        // 降噪
        //var denoisedImage = image.Denoise();
        //denoisedImage.Save("降噪");
        // 调整
        //var resizedImage = denoisedImage.Resize(new SKSize(1000, 1000));
        //resizedImage.Save("调整");
        //// 旋转
        //var rotatedImage = resizedImage.Rotate(90);
        //rotatedImage.Save("旋转");
        //// 切割
        //var croppedImage = rotatedImage.Crop(new SKRect(0, 0, 500, 500));
        //croppedImage.Save("切割");

        // 加载 OCR 引擎
        using TesseractEngine engine = new(@"./wwwroot/tessdata", language, EngineMode.Default);
        // 读取图片文件
        using Pix readImg = Pix.LoadFromMemory(image.Save());
        // 识别图片中的文字
        using Page page = engine.Process(readImg);
        string text = page.GetText();

        return text;
    }
    /// <summary>
    /// 图片压缩
    /// </summary>
    /// <param name="img"></param>
    /// <param name="quality"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>

    public static byte[] CompressImage(this byte[] img, int quality = 70, int? width = default, int? height = default)
    {
        using SKBitmap sourceImage = SKBitmap.Decode(img);
        // 创建新的缩略图
        using SKBitmap compressedImage = new(width ?? sourceImage.Width, height ?? sourceImage.Height);
        using (SKCanvas canvas = new(compressedImage))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.DrawBitmap(sourceImage, SKRect.Create(sourceImage.Width, sourceImage.Height), null);
        }
        // 将新的缩略图转换为 JPEG 格式，并设置压缩质量
        using SKData compressedData = compressedImage.Encode(SKEncodedImageFormat.Jpeg, quality);

        using SKImage image = SKImage.FromBitmap(SKBitmap.Decode(compressedData));
        using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, 100);
        return data.ToArray();
    }
    /// <summary>
    /// 压缩任意图片格式
    /// </summary>
    /// <param name="img"></param>
    /// <param name="quality"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="format">格式首字母大写比如 （Jpeg，Png）</param>
    /// <returns></returns>

    public static byte[] Compress(this byte[] img, int quality = 70, int? width = default, int? height = default, string format = "Jpeg")
    {
        using SKBitmap sourceImage = SKBitmap.Decode(img);
        using SKBitmap compressedImage = new(width ?? sourceImage.Width, height ?? sourceImage.Height);
        using (SKCanvas canvas = new(compressedImage))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.DrawBitmap(sourceImage, SKRect.Create(sourceImage.Width, sourceImage.Height), null);
        }
        SKEncodedImageFormat enumFormat = (SKEncodedImageFormat)Enum.Parse(typeof(SKEncodedImageFormat), format);
        using SKData compressedData = compressedImage.Encode(enumFormat, quality);

        using SKImage image = SKImage.FromBitmap(SKBitmap.Decode(compressedData));
        using SKData data = image.Encode(enumFormat, 100);
        return data.ToArray();
    }

    /// <summary>
    /// 图片格式转化 仅支持png jpg webp
    /// </summary>
    /// <param name="imageData"></param>
    /// <param name="format"></param>
    /// <returns></returns>
    public static byte[] ConvertToFormat(this byte[] imageData, SkiaSharpImageFormat format)
    {
        using MemoryStream inputStream = new(imageData);
        using SKImage originalImage = SKImage.FromEncodedData(inputStream);
        using MemoryStream outputStream = new();
        originalImage.ConvertToFormat(format, outputStream);
        return outputStream.ToArray();
    }

    public static byte[] ConvertToFormat(this Stream inputStream, SkiaSharpImageFormat format)
    {
        using SKImage originalImage = SKImage.FromEncodedData(inputStream);
        using MemoryStream outputStream = new();
        originalImage.ConvertToFormat(format, outputStream);
        return outputStream.ToArray();
    }

    private static void ConvertToFormat(this SKImage originalImage, SkiaSharpImageFormat format, Stream outputStream)
    {
        SKEncodedImageFormat formatske = format.GetImageEncoder() ?? throw new Exception("不支持类型");
        using SKData encodedData = originalImage.Encode(formatske, 100);
        if (encodedData is null) throw new Exception("转化失败");
        else encodedData.SaveTo(outputStream);
    }
    public static SkiaSharpImageFormat ToImageFormat(this string format)
    {
        var imageFormatType = typeof(SkiaSharpImageFormat);
        var imageFormats = Enum.GetValues(imageFormatType).Cast<SkiaSharpImageFormat>();
        var matchingFormat = imageFormats.FirstOrDefault(f => string.Equals(f.ToString(), format, StringComparison.OrdinalIgnoreCase));

        return matchingFormat;
    }
}

public enum SkiaSharpImageFormat
{
    [ImageFormat(".png", SKEncodedImageFormat.Png)]
    PNG,

    [ImageFormat(".jpg", SKEncodedImageFormat.Jpeg)]
    JPEG,

    [ImageFormat(".webp", SKEncodedImageFormat.Webp)]
    BMP
}

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class ImageFormatAttribute(string extension, SKEncodedImageFormat encodedImageFormat) : Attribute
{
    public string Extension { get; } = extension;
    public SKEncodedImageFormat EncodedImageFormat { get; } = encodedImageFormat;
}

public static class ImageFormatExtensions
{
    public static string? GetExtension(this SkiaSharpImageFormat format)
    {
        Type enumType = format.GetType();
        MemberInfo[] memberInfo = enumType.GetMember(format.ToString());
        ImageFormatAttribute? attribute = memberInfo[0].GetCustomAttribute<ImageFormatAttribute>();
        return attribute?.Extension;
    }

    public static SKEncodedImageFormat? GetImageEncoder(this SkiaSharpImageFormat format)
    {
        Type enumType = format.GetType();
        MemberInfo[] memberInfo = enumType.GetMember(format.ToString());
        ImageFormatAttribute? attribute = memberInfo[0].GetCustomAttribute<ImageFormatAttribute>();
        return attribute?.EncodedImageFormat;
    }
}