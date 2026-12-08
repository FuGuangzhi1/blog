using PDFiumCore;

using SkiaSharp;

public unsafe class PdfImage : IDisposable
{
    private readonly FpdfBitmapT _pdfBitmap;

    public int Width { get; }

    public int Height { get; }

    public int Stride { get; }

    public SKBitmap ImageData { get; }

    internal PdfImage(
        FpdfBitmapT pdfBitmap,
        int width,
        int height)
    {
        _pdfBitmap = pdfBitmap;
        nint scan0 = fpdfview.FPDFBitmapGetBuffer(pdfBitmap);
        Stride = fpdfview.FPDFBitmapGetStride(pdfBitmap);
        Height = height;
        Width = width;

        // 修改人：fgz
        // 修改时间：2026-12-08 14:55
        // 修改内容：ImageSharp 改为 SkiaSharp，直接包装 PDFium 的 BGRA 缓冲区，避免复制像素。
        SKImageInfo info = new(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        ImageData = new SKBitmap();
        if (!ImageData.InstallPixels(info, scan0, Stride))
        {
            ImageData.Dispose();
            throw new InvalidOperationException("failed to wrap PDF bitmap");
        }
    }

    public void Dispose()
    {
        ImageData.Dispose();
        fpdfview.FPDFBitmapDestroy(_pdfBitmap);
    }
}
