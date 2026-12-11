using SkiaSharp;

namespace Blog.Fu.Common.Helper.VerificationCode;

// 修改人：fgz
// 修改时间：2026-12-08 14:50
// 修改内容：ImageSharp.Drawing 3.x 改为商业授权包，验证码绘制改用项目已有的 SkiaSharp。
//           保留原有 100x40、4 位字符、旋转/干扰线/干扰点效果，输出 PNG。
public sealed class VerificationCodeHelper
{
    private static readonly Lazy<SKTypeface> Font = new(() =>
    {
        string basePath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "fonts", "SIMKAI.TTF");
        string currentPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "fonts", "SIMKAI.TTF");
        string? fontPath = System.IO.File.Exists(basePath) ? basePath
            : System.IO.File.Exists(currentPath) ? currentPath
            : null;
        return fontPath is null ? SKTypeface.Default : SKTypeface.FromFile(fontPath) ?? SKTypeface.Default;
    });

    public static string Generate(Stream stream)
    {
        List<char> codes = [];
        using SKBitmap bitmap = new(100, 40);
        using SKCanvas canvas = new(bitmap);
        canvas.Clear(SKColor.Parse("#ede4e4"));

        using SKPaint textPaint = new()
        {
            IsAntialias = true,
        };
        // 修改人：fgz
        // 修改时间：2026-12-10 17:55
        // 修改内容：SkiaSharp 3 将 SKPaint 的字体/字号/倾斜属性标记为过时，改用 SKFont。
        using SKFont font = new(Font.Value, 25)
        {
            SkewX = -0.15f,
        };

        int x = 28;
        for (int i = 0; i < 4; i++)
        {
            string code = RandCode();
            codes.Add(code[0]);
            textPaint.Color = RandColor();
            float angle = RandRadian() * 180f / MathF.PI;
            canvas.Save();
            canvas.RotateDegrees(angle, x, 30);
            canvas.DrawText(code, x, 30, SKTextAlign.Left, font, textPaint);
            canvas.Restore();
            x += 15;
        }

        for (int i = 0; i < 30; i++)
        {
            using SKPaint linePaint = new()
            {
                Color = RandColor(alpha: true),
                StrokeWidth = 1,
                IsAntialias = true,
            };
            canvas.DrawLine(RandPoint(), RandPoint(), linePaint);
        }

        for (int i = 0; i < 40; i++)
        {
            using SKPaint dotPaint = new()
            {
                Color = RandColor(alpha: true),
                IsAntialias = true,
            };
            SKPoint point = RandPoint();
            canvas.DrawRect(point.X, point.Y, 2, 2, dotPaint);
        }

        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
        data.SaveTo(stream);

        return string.Join(string.Empty, codes);
    }

    private static SKColor RandColor(bool alpha = false)
    {
        byte r = (byte)Random.Shared.Next(0, 256);
        byte g = (byte)Random.Shared.Next(0, 256);
        byte b = (byte)Random.Shared.Next(0, 256);
        byte a = alpha ? (byte)Random.Shared.Next(10, 80) : (byte)255;
        return new SKColor(r, g, b, a);
    }

    private static float RandRadian()
    {
        int radian = Random.Shared.Next(0, 50);
        return (float)(radian * Math.PI) / 180f;
    }

    private static SKPoint RandPoint()
    {
        return new SKPoint(Random.Shared.Next(0, 100), Random.Shared.Next(0, 40));
    }

    public static string RandCode()
    {
        List<char> seeds = [];
        for (int i = 0; i <= 9; i++)
        {
            seeds.Add((char)(i + 48));
        }
        for (int i = 'A'; i <= 'Z'; i++)
        {
            seeds.Add((char)i);
            seeds.Add((char)(i + 32));
        }
        return seeds[Random.Shared.Next(0, seeds.Count)].ToString();
    }

    public static string GetRandomHexColor()
    {
        return string.Concat("#", Guid.NewGuid().ToString().AsSpan(0, 6));
    }
}
