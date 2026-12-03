using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

using System.Numerics;

namespace Blog.Fu.Common.Helper.VerificationCode;

public sealed class VerificationCodeHelper
{
    private static readonly Font _font;
    //private const string _SEEDS = "2346789qwertyuiopasdfghjklxcvbnmABCDEFGHJKLMNPRTUVWXY";
    static VerificationCodeHelper()
    {
        FontCollection collection = new();
        FontFamily family = collection.Add(@"./wwwroot/fonts/SIMKAI.TTF");
        _font = family.CreateFont(25, FontStyle.Italic);
    }
    public static string Generate(Stream stream)
    {
        List<char> codes = [];
        using Image<Rgba32> image = new(100, 40, Rgba32.ParseHex("#ede4e4"));
        image.Mutate(x =>
        {
            int p = 28;
            for (int i = 0; i < 4; i++)
            {
                string code = RandCode();
                codes.Add(code[0]);
                Matrix3x2 matrix = Matrix3x2.CreateRotation(RandRadian(), new Vector2(p, 8));
                _ = x.SetDrawingTransform(matrix);
                //旋转随机弧度，绘制验证码
                _ = x.DrawText(code, _font, RandCololr(), new PointF(p, 8));
                p += 15;
            }
            for (int i = 0; i < 30; i++)
            {
                //绘制干扰线
                _ = x.DrawLine(RandCololrA(), 1, RandPointF(), RandPointF());
            }
            for (int i = 0; i < 40; i++)
            {
                //绘制干扰点
                _ = x.Draw(RandCololrA(), 2, new RectangleF(RandPointF(), new SizeF(2, 2)));
            }
        });
        image.SaveAsPng(stream);

        return string.Join(string.Empty, codes);
    }
    private static Color RandCololr()
    {
        byte r = (byte)Random.Shared.Next(0, 256);
        byte g = (byte)Random.Shared.Next(0, 256);
        byte b = (byte)Random.Shared.Next(0, 256);
        return Color.FromRgb(r, g, b);
    }
    private static Color RandCololrA()
    {
        byte r = (byte)Random.Shared.Next(0, 256);
        byte g = (byte)Random.Shared.Next(0, 256);
        byte b = (byte)Random.Shared.Next(0, 256);
        byte a = (byte)Random.Shared.Next(10, 80);
        return Color.FromRgba(r, g, b, a);
    }
    private static float RandRadian()
    {
        int radian = Random.Shared.Next(0, 50);
        return (float)(radian * Math.PI) / 180f;
    }
    private static PointF RandPointF()
    {
        int x = Random.Shared.Next(0, 100);
        int y = Random.Shared.Next(0, 40);
        return new PointF(x, y);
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