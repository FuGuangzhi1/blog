using ImageMagick;


namespace Blog.Fu.Common.Helper.Picture;

public static class ImageMagickExtensions
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class ImageExtensionAttribute(string extension) : Attribute
    {
        public string Extension { get; } = extension;
    }

    public static byte[] ConvertToFormat(this byte[] imageBytes, ImageMagickImageFormat format, uint maxWidth = 256, uint maxHeight = 256)
    {
        using MagickImage image = new(imageBytes);
        image.Format = GetImageFormat(format);
        if (image.Width > maxWidth || image.Height > maxHeight)
        {
            image.Resize(new MagickGeometry(maxWidth, maxHeight)
            {
                IgnoreAspectRatio = true
            });
        }
        return image.ToByteArray();
    }

    public static byte[] ConvertToFormat(this Stream imageStream, ImageMagickImageFormat format, uint maxWidth = 256, uint maxHeight = 256)
    {
        using MagickImage image = new(imageStream);
        image.Format = GetImageFormat(format);
        if (image.Width > maxWidth || image.Height > maxHeight)
        {
            image.Resize(new MagickGeometry(maxWidth, maxHeight)
            {
                IgnoreAspectRatio = true
            });
        }
        return image.ToByteArray();
    }


    private static MagickFormat GetImageFormat(ImageMagickImageFormat format)
    {
        Type enumType = typeof(ImageMagickImageFormat);
        System.Reflection.MemberInfo[] memberInfo = enumType.GetMember(format.ToString());
        if (memberInfo[0].GetCustomAttributes(typeof(ImageExtensionAttribute), false).FirstOrDefault() is ImageExtensionAttribute attribute)
        {
            string formatName = attribute.Extension;
            return MapImageFormat(formatName);
        }
        return MagickFormat.Unknown;
    }

    private static MagickFormat MapImageFormat(string formatName)
    {
        return formatName.ToLower() switch
        {
            "jpg" or "jpeg" => MagickFormat.Jpg,
            "png" => MagickFormat.Png,
            "gif" => MagickFormat.Gif,
            "ico" => MagickFormat.Ico,
            // 可以添加更多的映射
            _ => MagickFormat.Unknown,
        };
    }
    public enum ImageMagickImageFormat
    {
        [ImageExtension("png")]
        PNG,

        [ImageExtension("jpg")]
        JPEG,

        [ImageExtension("webp")]
        BMP,
        [ImageExtension("ico")]
        ICO,
    }
}