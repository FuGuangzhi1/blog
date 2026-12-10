using SkiaSharp;
using SkiaSharp.QrCode;

using System.Text;

using ZXing;
using ZXing.QrCode;

namespace Blog.Fu.Common.Helper.Barcode;
public sealed class BarcodeHelper
{
    public class QRCodeConfig
    {
        public required string Text { get; set; } = default!;
        public int Width { get; set; }
        public int Height { get; set; }
        public byte[]? LogoImgae { get; set; }
        public int KeepWhiteBorderPixelVal { get; set; } = -1;
        public string BackgroundColor { get; set; } = "ffffff";
        public string CodeColor { get; set; } = "000000";
    }
    public static byte[] CreateQRCode(string content, int width, int high)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:08
        // 修改内容：宽高限制在 64-2048，内容长度限制在 2048，避免匿名接口用超大画布/超长文本消耗内存。
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("二维码内容不能为空", nameof(content));
        }

        if (content.Length > 2048)
        {
            throw new ArgumentException("二维码内容长度不能超过 2048", nameof(content));
        }

        width = Math.Clamp(width, 64, 2048);
        high = Math.Clamp(high, 64, 2048);

        using QRCodeGenerator generator = new();
        QRCodeData qr = generator.CreateQrCode(content, ECCLevel.H);
        SKImageInfo info = new(width, high);
        using SKSurface surface = SKSurface.Create(info);
        SKCanvas canvas = surface.Canvas;
        canvas.Render(qr, info.Width, info.Height);
        using SKImage image = surface.Snapshot();
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
    //public static string TwoDimensionalCodeAnalysis(byte[] bytes)
    //{
    //    // 加载原图片
    //    using var bitmap = SKBitmap.Decode(bytes);

    //    var reader = new BarcodeReader<SKBitmap>(x=>x.);
    //    var result = reader.Decode(bitmap);

    //}
    /// <summary>
    /// Qr code generation
    /// </summary>
    /// <param name="qRCodeConfig"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException">qRCodeConfig.Text not null</exception>
    public static byte[] CreateLogoQRCode(QRCodeConfig qRCodeConfig)
    {
        qRCodeConfig.Text = qRCodeConfig.Text ?? throw new ArgumentNullException(nameof(qRCodeConfig));
        // 修改人：fgz
        // 修改时间：2026-12-10 17:08
        // 修改内容：二维码文本长度限制，避免匿名接口生成超大二维码。
        if (qRCodeConfig.Text.Length > 2048)
        {
            throw new ArgumentException("二维码内容长度不能超过 2048", nameof(qRCodeConfig));
        }
        int keepWhiteBorderPixelVal = qRCodeConfig.KeepWhiteBorderPixelVal is >= -1 and < 10 ? qRCodeConfig.KeepWhiteBorderPixelVal : -1;
        int width = qRCodeConfig.Width is > 100 and < 1200 ? qRCodeConfig.Width : 500;
        int height = qRCodeConfig.Height is > 100 and < 1200 ? qRCodeConfig.Height : 500; ;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        QRCodeWriter qRCodeWriter = new();
        Dictionary<EncodeHintType, object> hints = new()
        {
            { EncodeHintType.CHARACTER_SET, "UTF-8" },
            { EncodeHintType.QR_VERSION, 8 },
            { EncodeHintType.ERROR_CORRECTION, ZXing.QrCode.Internal.ErrorCorrectionLevel.H }
        };
        ZXing.Common.BitMatrix bitMatrix = qRCodeWriter.encode(qRCodeConfig.Text, BarcodeFormat.QR_CODE, width, height, hints);
        int w = bitMatrix.Width;
        int h = bitMatrix.Height;
        SKBitmap sKBitmap = new(w, h);
        int blackStartPointX = 0;
        int blackStartPointY = 0;
        int blackEndPointX = w;
        int blackEndPointY = h;
        using SKCanvas sKCanvas = new(sKBitmap);
        SKColor sKColorBlack = SKColor.Parse(qRCodeConfig.CodeColor);
        SKColor sKColorWihte = SKColor.Parse(qRCodeConfig.BackgroundColor);
        sKCanvas.Clear(sKColorWihte);
        bool blackStartPointIsNotWriteDown = true;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool flag = bitMatrix[x, y];
                if (flag)
                {
                    if (blackStartPointIsNotWriteDown)
                    {
                        blackStartPointX = x;
                        blackStartPointY = y;
                        blackStartPointIsNotWriteDown = false;
                    }
                    blackEndPointX = x;
                    blackEndPointY = y;
                    sKCanvas.DrawPoint(x, y, sKColorBlack);
                }
                else
                {
                    sKCanvas.DrawPoint(x, y, sKColorWihte);
                }
            }
        }
        int qrcodeRealWidth = blackEndPointX - blackStartPointX;
        int qrcodeRealHeight = blackEndPointY - blackStartPointY;
        if (keepWhiteBorderPixelVal > -1)
        {
            int borderMaxWidth = (int)Math.Floor((double)qrcodeRealWidth / 10);
            if (keepWhiteBorderPixelVal > borderMaxWidth)
            {
                keepWhiteBorderPixelVal = borderMaxWidth;
            }
            int nQrcodeRealWidth = width - keepWhiteBorderPixelVal - keepWhiteBorderPixelVal;
            int nQrcodeRealHeight = height - keepWhiteBorderPixelVal - keepWhiteBorderPixelVal;

            SKBitmap sKBitmap2 = new(width, height);
            SKCanvas sKCanvas2 = new(sKBitmap2);
            sKCanvas2.Clear(sKColorWihte);
            sKCanvas2.DrawBitmap(
                sKBitmap,
                new SKRect
                {
                    Location = new SKPoint { X = blackStartPointX, Y = blackStartPointY },
                    Size = new SKSize { Height = qrcodeRealHeight, Width = qrcodeRealWidth }
                },
                new SKRect
                {
                    Location = new SKPoint { X = keepWhiteBorderPixelVal, Y = keepWhiteBorderPixelVal },
                    Size = new SKSize { Width = nQrcodeRealWidth, Height = nQrcodeRealHeight }
                });

            blackStartPointX = keepWhiteBorderPixelVal;
            blackStartPointY = keepWhiteBorderPixelVal;
            qrcodeRealWidth = nQrcodeRealWidth;
            qrcodeRealHeight = nQrcodeRealHeight;

            sKCanvas2.Dispose();
            sKBitmap.Dispose();
            sKBitmap = sKBitmap2;
        }
        if (qRCodeConfig is { LogoImgae.Length: > 0 })
        {
            using SKBitmap sKBitmapLogo = SKBitmap.Decode(qRCodeConfig.LogoImgae);
            if (!sKBitmapLogo.IsEmpty)
            {
                // 修改人：fgz
                // 修改时间：2026-12-10 17:57
                // 修改内容：SkiaSharp 3 移除 SKPaint.FilterQuality，改用 DrawBitmap 的 SKSamplingOptions。
                int logoTargetMaxWidth = (int)Math.Floor((double)qrcodeRealWidth / 6);
                int logoTargetMaxHeight = (int)Math.Floor((double)qrcodeRealHeight / 6);
                int qrcodeCenterX = (int)Math.Floor((double)qrcodeRealWidth / 2);
                int qrcodeCenterY = (int)Math.Floor((double)qrcodeRealHeight / 2);
                int logoResultWidth = sKBitmapLogo.Width;
                int logoResultHeight = sKBitmapLogo.Height;
                if (logoResultWidth > logoTargetMaxWidth)
                {
                    double r = (double)logoTargetMaxWidth / logoResultWidth;
                    logoResultWidth = logoTargetMaxWidth;
                    logoResultHeight = (int)Math.Floor(logoResultHeight * r);
                }
                if (logoResultHeight > logoTargetMaxHeight)
                {
                    double r = (double)logoTargetMaxHeight / logoResultHeight;
                    logoResultHeight = logoTargetMaxHeight;
                    logoResultWidth = (int)Math.Floor(logoResultWidth * r);
                }
                int pointX = qrcodeCenterX - (int)Math.Floor((double)logoResultWidth / 2) + blackStartPointX;
                int pointY = qrcodeCenterY - (int)Math.Floor((double)logoResultHeight / 2) + blackStartPointY;

                using SKCanvas sKCanvas3 = new(sKBitmap);
                using SKImage logoImage = SKImage.FromBitmap(sKBitmapLogo);
                using SKPaint sKPaint = new()
                {
                    IsAntialias = true
                };
                SKSamplingOptions sampling = new(SKFilterMode.Linear, SKMipmapMode.None);
                sKCanvas3.DrawImage(
                    logoImage,
                    new SKRect
                    {
                        Location = new SKPoint { X = 0, Y = 0 },
                        Size = new SKSize { Height = sKBitmapLogo.Height, Width = sKBitmapLogo.Width }
                    },
            new SKRect
            {
                Location = new SKPoint { X = pointX, Y = pointY },
                Size = new SKSize { Height = logoResultHeight, Width = logoResultWidth }
            }, sampling, sKPaint);
            }
        }
        using SKImage sKImage = SKImage.FromBitmap(sKBitmap);
        sKBitmap.Dispose();
        using SKData data = sKImage.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
