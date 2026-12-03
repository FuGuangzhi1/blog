
using SkiaSharp;

namespace Blog.Fu.Common.Extensions;

public static partial class Extensions
{
    public static SKBitmap ToBinary(this SKBitmap bitmap)
    {
        SKBitmap binaryBitmap = new(bitmap.Width, bitmap.Height);

        for (int x = 0; x < bitmap.Width; x++)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                SKColor color = bitmap.GetPixel(x, y);
                int gray = (int)((color.Red * 0.3) + (color.Green * 0.59) + (color.Blue * 0.11));
                SKColor binaryColor = gray > 128 ? SKColors.White : SKColors.Black;
                binaryBitmap.SetPixel(x, y, binaryColor);
            }
        }

        return binaryBitmap;
    }

    public static SKBitmap Denoise(this SKBitmap bitmap)
    {
        SKBitmap denoisedBitmap = new(bitmap.Width, bitmap.Height);

        for (int x = 0; x < bitmap.Width; x++)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                SKColor color = bitmap.GetPixel(x, y);
                bool isWhite = color.Equals(SKColors.White);
                bool isBlack = color.Equals(SKColors.Black);

                if (isWhite || isBlack)
                {
                    denoisedBitmap.SetPixel(x, y, color);
                }
                else
                {
                    SKColor leftColor = bitmap.GetPixel(x - 1, y);
                    SKColor rightColor = bitmap.GetPixel(x + 1, y);
                    SKColor topColor = bitmap.GetPixel(x, y - 1);
                    SKColor bottomColor = bitmap.GetPixel(x, y + 1);

                    bool isLeftWhite = leftColor.Equals(SKColors.White);
                    bool isRightWhite = rightColor.Equals(SKColors.White);
                    bool isTopWhite = topColor.Equals(SKColors.White);
                    bool isBottomWhite = bottomColor.Equals(SKColors.White);

                    if (isLeftWhite && isRightWhite && isTopWhite && isBottomWhite)
                    {
                        denoisedBitmap.SetPixel(x, y, SKColors.White);
                    }
                    else
                    {
                        denoisedBitmap.SetPixel(x, y, SKColors.Black);
                    }
                }
            }
        }

        return denoisedBitmap;
    }

    public static SKBitmap Resize(this SKBitmap bitmap, SKSize size)
    {
        SKBitmap resizedBitmap = new((int)size.Width, (int)size.Height);
        using (SKCanvas canvas = new(resizedBitmap))
        {
            canvas.DrawBitmap(bitmap, new SKRect(0, 0, size.Width, size.Height));
        }

        return resizedBitmap;
    }

    public static SKBitmap Rotate(this SKBitmap bitmap, float angle)
    {
        SKBitmap rotatedBitmap = new(bitmap.Width, bitmap.Height);
        using (SKCanvas canvas = new(rotatedBitmap))
        {
            canvas.RotateDegrees(angle, bitmap.Width / 2, bitmap.Height / 2);
            canvas.DrawBitmap(bitmap, 0, 0);
        }

        return rotatedBitmap;
    }

    public static SKBitmap Crop(this SKBitmap bitmap, SKRect rect)
    {
        SKBitmap croppedBitmap = new((int)rect.Width, (int)rect.Height);
        using (SKCanvas canvas = new(croppedBitmap))
        {
            canvas.DrawBitmap(bitmap, -rect.Left, -rect.Top);
        }

        return croppedBitmap;
    }

    public static byte[] Save(this SKBitmap bitmap)
    {
        using SKImage imageNew = SKImage.FromBitmap(bitmap);
        using SKData data = imageNew.Encode(SKEncodedImageFormat.Jpeg, 100);
        return data.ToArray();
    }
    public static byte[] To25D(this byte[] bytes)
    {
        using SKBitmap bitmap = SKBitmap.Decode(bytes);
        SKBitmap rotated = new((int)Math.Sqrt((bitmap.Width * bitmap.Width) + (bitmap.Height * bitmap.Height)) - 20, bitmap.Height - 20);

        using SKCanvas surface = new(rotated);
        SKMatrix matrix = SKMatrix.CreateScale(1, 0.5f);
        surface.Clear(SKColors.White);
        surface.SetMatrix(matrix);
        surface.Translate(rotated.Width / 2, bitmap.Height / 4);
        surface.RotateDegrees(45);
        surface.DrawBitmap(bitmap, 0, 0);
        return rotated.Save();
    }
}
