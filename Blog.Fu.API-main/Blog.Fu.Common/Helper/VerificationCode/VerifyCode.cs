using Blog.Fu.Common.Extensions;

using SkiaSharp;

using System.Text;

namespace Blog.Fu.Common.Helper.VerificationCode;
public enum VerifyType
{
    数字和字母,
    加减乘除,
    点选文字,
    滑动验证
}

public sealed class VerifyCode
{
    private readonly Random _random = new();

    /// <summary>
    /// //验证码长度
    /// </summary>
    public int SetLength { get; set; } = 4;
    /// <summary>
    /// 验证码字符串
    /// </summary>
    public string SetVerifyCodeText { get; set; } = null!;
    /// <summary>
    /// 是否加入小写字母
    /// </summary>
    public bool SetAddLowerLetter { get; set; } = true;
    /// <summary>
    /// 是否加入大写字母
    /// </summary>
    public bool SetAddUpperLetter { get; set; } = true;
    /// <summary>
    /// 字体大小
    /// </summary>
    public int SetFontSize = 32;
    /// <summary>
    ///  //字体颜色
    /// </summary>
    public SKColor SetFontColor { get; set; } = SKColors.Blue;

    /// <summary>
    /// 背景色
    /// </summary>
    public SKColor SetBackgroundColor { get; set; } = SKColors.AliceBlue;
    /// <summary>
    /// 是否加入背景线
    /// </summary>
    public bool SetIsBackgroundLine { get; set; }

    /// <summary>
    /// 前景噪点数量
    /// </summary>
    public int SetForeNoisePointCount { get; set; } = 2;
    /// <summary>
    /// 随机码的旋转角度
    /// </summary>
    public int SetRandomAngle { get; set; } = 40;

    /// <summary>
    /// 是否随机字体颜色
    /// </summary>
    public bool SetIsRandomColor { get; set; } = true;
    /// <summary>
    /// 图片宽度
    /// </summary>
    private int SetWith { get; set; } = 200;
    /// <summary>
    /// 图片高度
    /// </summary>
    private int SetHeight { get; set; } = 40;

    public VerifyType VerifyType { get; init; }

    public Dictionary<string, string> KeyValuePairs { get; set; } = [];
    /// <summary>
    /// 问题验证码答案，适用于运算符
    /// </summary>
    public string VerifyCodeResult { get; set; } = null!;

    /// <summary>
    /// 获取验证码
    /// </summary>
    /// <param name="lineNum">干扰线数量</param>
    /// <param name="lineStrookeWidth">干扰线宽度</param>
    /// <returns></returns>
    public void GetVerifyCodeImage(Stream stream, int lineNum = 2, int lineStrookeWidth = 1)
    {
        SetHeight = SetFontSize * 2;
        SetWith = SetFontSize * SetLength;
        switch (VerifyType)
        {
            case VerifyType.数字和字母:
                GetVerifyCodeText();
                break;
            case VerifyType.加减乘除:
                KeyValuePair<string, string> dic = GetQuestion();
                SetVerifyCodeText = dic.Key;
                VerifyCodeResult = dic.Value;
                SetRandomAngle = 0;
                break;
            case VerifyType.点选文字:
                GetVerifyCodeTextZh();
                SetHeight = SetFontSize * SetLength;
                SetWith = SetFontSize * SetLength * 2;
                break;
            case VerifyType.滑动验证:
                break;
        }

        InitColors();
        //创建bitmap位图
        using SKBitmap image2d = new(SetWith, SetHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
        //创建画笔
        using SKCanvas canvas = new(image2d);
        //填充背景颜色为白色
        if (SetIsRandomColor)
        {
            SetFontColor = GetRandomColor();
        }

        //填充白色背景
        canvas.Clear(SetBackgroundColor);

        AddForeNoisePoint(image2d);
        AddBackgroundNoisePoint(image2d, canvas);

        //将文字写到画布上
        // 修改人：fgz
        // 修改时间：2026-12-10 17:55
        // 修改内容：SkiaSharp 3 的 SKPaint 字体属性已过时，文字绘制改用 SKFont。
        using SKPaint drawStyle = CreatePaint(SetFontColor);
        using SKFont drawFont = CreateFont(SetFontSize);
        int whoFirst = _random.Next(0, 2);
        for (int i = 0; i < SetVerifyCodeText.Length; i++)
        {
            int y = SetHeight / 3 * 2;
            int x = i * SetFontSize;
            string key = SetVerifyCodeText[i].ToString();
            if (VerifyType == VerifyType.点选文字)
            {
                y = whoFirst == 0 ? (SetHeight / (i % 2 == 0 ? 1 : 2)) - 20 : (SetHeight / (i % 2 != 0 ? 1 : 2)) - 20;
                x = (2 * i * SetFontSize) + 10;
                KeyValuePairs.Add(key, $"{x},{y}");
            }

            canvas.DrawText(key, x, y, SKTextAlign.Left, drawFont, drawStyle);
        }

        //画随机干扰线
        using SKPaint disturbStyle = new();

        for (int i = 0; i < lineNum; i++)
        {
            disturbStyle.Color = Colors[_random.Next(Colors.Length)];
            disturbStyle.StrokeWidth = lineStrookeWidth;
            canvas.DrawLine(_random.Next(0, SetWith), _random.Next(0, SetHeight), _random.Next(0, SetWith), _random.Next(0, SetHeight), disturbStyle);
        }

        //返回图片byte
        using SKImage img = SKImage.FromBitmap(image2d);
        using SKData p = img.Encode(SKEncodedImageFormat.Png, 100);
        p.SaveTo(stream);
    }


    /// <summary>
    /// 得到验证码字符串
    /// </summary>
    private void GetVerifyCodeText()
    {
        //没有外部输入验证码时随机生成
        if (string.IsNullOrEmpty(SetVerifyCodeText))
        {
            StringBuilder objStringBuilder = new();

            //加入数字1-9
            for (int i = 1; i <= 9; i++)
            {
                _ = objStringBuilder.Append(i);
            }

            //加入大写字母A-Z，不包括O
            if (SetAddUpperLetter)
            {
                for (int i = 0; i < 26; i++)
                {
                    char temp = Convert.ToChar(i + 65);

                    //如果生成的字母不是'O'
                    if (!temp.Equals('O'))
                    {
                        _ = objStringBuilder.Append(temp);
                    }
                }
            }

            //加入小写字母a-z，不包括o
            if (SetAddLowerLetter)
            {
                for (int i = 0; i < 26; i++)
                {
                    char temp = Convert.ToChar(i + 97);

                    //如果生成的字母不是'o'
                    if (!temp.Equals('o'))
                    {
                        _ = objStringBuilder.Append(temp);
                    }
                }
            }

            //生成验证码字符串
            {
                for (int i = 0; i < SetLength; i++)
                {
                    int index = _random.Next(0, objStringBuilder.Length);
                    SetVerifyCodeText += objStringBuilder[index];
                    _ = objStringBuilder.Remove(index, 1);
                }
            }
        }
    }
    /// <summary>
    /// 得到验证码字符串
    /// </summary>
    private void GetVerifyCodeTextZh()
    {
        VerifyCodeResult = "英俊潇洒";
        SetVerifyCodeText = VerifyCodeResult.OrderBy(s => Random.Shared.Next()).ToStringByArray();
    }

    /// <summary>
    /// 获取随机颜色
    /// </summary>
    /// <returns></returns>
    private static SKColor GetRandomColor()
    {
        Random randomNumFirst = new((int)DateTime.Now.Ticks);
        // 对于C#的随机数，没什么好说的
        Thread.Sleep(randomNumFirst.Next(50));
        Random randomNumSencond = new((int)DateTime.Now.Ticks);
        // 为了在白色背景上显示，尽量生成深色
        int intRed = randomNumFirst.Next(256);
        int intGreen = randomNumSencond.Next(256);
        int intBlue = intRed + intGreen > 400 ? 0 : 400 - intRed - intGreen;
        intBlue = intBlue > 255 ? 255 : intBlue;
        return SKColor.FromHsv(intRed, intGreen, intBlue);
    }

    /// <summary>
    /// 获取问题
    /// </summary>
    /// <param name="questionList">默认数字加减验证</param>
    /// <returns></returns>
    private KeyValuePair<string, string> GetQuestion(Dictionary<string, string>? questionList = null)
    {
        if (questionList == null)
        {
            questionList = [];
            string[] operArray = ["+", "*", "-", "/"];
            int left = _random.Next(0, 10);
            int right = _random.Next(0, 10);
            string oper = operArray[_random.Next(0, operArray.Length)];
            string key;
            string val;
            switch (oper)
            {
                case "+":
                    key = string.Format("{0}+{1}=?", left, right);
                    val = (left + right).ToString();
                    questionList.Add(key, val);
                    break;
                case "*":
                    key = string.Format("{0}×{1}=?", left, right);
                    val = (left * right).ToString();
                    questionList.Add(key, val);
                    break;
                case "-":
                    if (left < right)
                    {
                        (right, left) = (left, right);
                    }
                    questionList.Add(left + "-" + right + "= ?", (left - right).ToString());
                    break;
                case "/":
                    right = _random.Next(1, 10);
                    left = right * _random.Next(1, 10);
                    questionList.Add(left + "÷" + right + "= ?", (left / right).ToString());
                    break;
            }
        }
        return questionList.ToList()[_random.Next(0, questionList.Count)];
    }

    /// <summary>
    /// 干扰线的颜色集合
    /// </summary>
    private SKColor[] Colors { get; set; } = null!;
    private void InitColors()
    {
        Colors =
        [
            SKColors.AliceBlue,
            SKColors.PaleGreen,
            SKColors.PaleGoldenrod,
            SKColors.Orchid,
            SKColors.OrangeRed,
            SKColors.Orange,
            SKColors.OliveDrab,
            SKColors.Olive,
            SKColors.OldLace,
            SKColors.Navy,
            SKColors.NavajoWhite,
            SKColors.Moccasin,
            SKColors.MistyRose,
            SKColors.MintCream,
            SKColors.MidnightBlue,
            SKColors.MediumVioletRed,
            SKColors.MediumTurquoise,
            SKColors.MediumSpringGreen,
            SKColors.LightSlateGray,
            SKColors.LightSteelBlue,
            SKColors.LightYellow,
            SKColors.Lime,
            SKColors.LimeGreen,
            SKColors.Linen,
            SKColors.PaleTurquoise,
            SKColors.Magenta,
            SKColors.MediumAquamarine,
            SKColors.MediumBlue,
            SKColors.MediumOrchid,
            SKColors.MediumPurple,
            SKColors.MediumSeaGreen,
            SKColors.MediumSlateBlue,
            SKColors.Maroon,
            SKColors.PaleVioletRed,
            SKColors.PapayaWhip,
            SKColors.PeachPuff,
            SKColors.Snow,
            SKColors.SpringGreen,
            SKColors.SteelBlue,
            SKColors.Tan,
            SKColors.Teal,
            SKColors.Thistle,
            SKColors.SlateGray,
            SKColors.Tomato,
            SKColors.Violet,
            SKColors.Wheat,
            SKColors.White,
            SKColors.WhiteSmoke,
            SKColors.Yellow,
            SKColors.YellowGreen,
            SKColors.Turquoise,
            SKColors.LightSkyBlue,
            SKColors.SlateBlue,
            SKColors.Silver,
            SKColors.Peru,
            SKColors.Pink,
            SKColors.Plum,
            SKColors.PowderBlue,
            SKColors.Purple,
            SKColors.Red,
            SKColors.SkyBlue,
            SKColors.RosyBrown,
            SKColors.SaddleBrown,
            SKColors.Salmon,
            SKColors.SandyBrown,
            SKColors.SeaGreen,
            SKColors.SeaShell,
            SKColors.Sienna,
            SKColors.RoyalBlue,
            SKColors.LightSeaGreen,
            SKColors.LightSalmon,
            SKColors.LightPink,
            SKColors.Crimson,
            SKColors.Cyan,
            SKColors.DarkBlue,
            SKColors.DarkCyan,
            SKColors.DarkGoldenrod,
            SKColors.DarkGray,
            SKColors.Cornsilk,
            SKColors.DarkGreen,
            SKColors.DarkMagenta,
            SKColors.DarkOliveGreen,
            SKColors.DarkOrange,
            SKColors.DarkOrchid,
            SKColors.DarkRed,
            SKColors.DarkSalmon,
            SKColors.DarkKhaki,
            SKColors.DarkSeaGreen,
            SKColors.CornflowerBlue,
            SKColors.Chocolate,
            SKColors.AntiqueWhite,
            SKColors.Aqua,
            SKColors.Aquamarine,
            SKColors.Azure,
            SKColors.Beige,
            SKColors.Bisque,
            SKColors.Coral,
            SKColors.Black,
            SKColors.Blue,
            SKColors.BlueViolet,
            SKColors.Brown,
            SKColors.BurlyWood,
            SKColors.CadetBlue,
            SKColors.Chartreuse,
            SKColors.BlanchedAlmond,
            SKColors.Transparent,
            SKColors.DarkSlateBlue,
            SKColors.DarkTurquoise,
            SKColors.IndianRed,
            SKColors.Indigo,
            SKColors.Ivory,
            SKColors.Khaki,
            SKColors.Lavender,
            SKColors.LavenderBlush,
            SKColors.HotPink,
            SKColors.LawnGreen,
            SKColors.LightBlue,
            SKColors.LightCoral,
            SKColors.LightCyan,
            SKColors.LightGoldenrodYellow,
            SKColors.LightGray,
            SKColors.LightGreen,
            SKColors.LemonChiffon,
            SKColors.DarkSlateGray,
            SKColors.Honeydew,
            SKColors.Green,
            SKColors.DarkViolet,
            SKColors.DeepPink,
            SKColors.DeepSkyBlue,
            SKColors.DimGray,
            SKColors.DodgerBlue,
            SKColors.Firebrick,
            SKColors.GreenYellow,
            SKColors.FloralWhite,
            SKColors.Fuchsia,
            SKColors.Gainsboro,
            SKColors.GhostWhite,
            SKColors.Gold,
            SKColors.Goldenrod,
            SKColors.Gray,
            SKColors.ForestGreen
        ];
    }
    /// <summary>
    /// 创建画笔
    /// </summary>
    /// <param name="color"></param>
    /// <param name="fontSize"></param>
    /// <returns></returns>
    private static SKPaint CreatePaint(SKColor color)
    {
        return new SKPaint
        {
            IsAntialias = true,
            Color = color
        };
    }

    // 新增人：fgz
    // 新增时间：2026-12-10 17:55
    // 新增内容：统一加载验证码字体，供 SKFont 使用。
    private static readonly Lazy<SKTypeface> VerifyFont = new(() =>
        SKTypeface.FromFile("./wwwroot/fonts/SIMKAI.TTF") ?? SKTypeface.Default);

    private static SKFont CreateFont(float fontSize)
    {
        return new SKFont(VerifyFont.Value, fontSize);
    }

    private void AddForeNoisePoint(SKBitmap objBitmap)
    {
        for (int i = 0; i < objBitmap.Width * SetForeNoisePointCount; i++)
        {
            objBitmap.SetPixel(_random.Next(objBitmap.Width), _random.Next(objBitmap.Height), SetFontColor);
        }
    }

    private void AddBackgroundNoisePoint(SKBitmap objBitmap, SKCanvas objGraphics)
    {
        using SKPaint objPen = CreatePaint(SKColors.Azure);

        for (int i = 0; i < objBitmap.Width * 2; i++)
        {
            objGraphics.DrawRect(_random.Next(objBitmap.Width), _random.Next(objBitmap.Height), 1, 1, objPen);
        }

        if (SetIsBackgroundLine)
        {
            //画图片的背景噪音线
            for (int i = 0; i < 12; i++)
            {
                int x1 = _random.Next(objBitmap.Width);
                int x2 = _random.Next(objBitmap.Width);
                int y1 = _random.Next(objBitmap.Height);
                int y2 = _random.Next(objBitmap.Height);
                using SKPaint p = CreatePaint(SKColors.Silver);
                objGraphics.DrawLine(x1, y1, x2, y2, p);
            }
        }
    }


}