using PDFiumCore;

using SkiaSharp;

using static PDFiumCore.fpdfview;

namespace Blog.Fu.Common.Helper.PDF.PDFiumCore;

public static class PDFHelpe
{
    static PDFHelpe()
    {
        FPDF_InitLibrary();
    }
    public static unsafe byte[][] PDFToPng(this Stream stream)
    {
        try
        {
            using MemoryStream ms = new();
            ms.Position = default;
            stream.CopyTo(ms);
            byte[] fileBytes = ms.ToArray();

            double pageWidth = default;
            double pageHeight = default;
            float scale = 1;
            // White color.
            uint color = uint.MaxValue;
            fixed (void* p = fileBytes)
            {
                //_ = FPDF_GetLastError();
                // Load the document.
                FpdfDocumentT document = FPDF_LoadMemDocument(new nint(p), fileBytes.Length, string.Empty);
                //FPDF_CloseDocument(document);
                int pageSize = FPDF_GetPageCount(document);
                byte[][] bytes = new byte[pageSize][];
                for (int index = 0; index < pageSize; index++)
                {
                    FpdfPageT page = FPDF_LoadPage(document, index);
                    _ = FPDF_GetPageSizeByIndex(document, index, ref pageWidth, ref pageHeight);

                    int viewportWidth = (int)pageWidth;
                    int viewportHeight = (int)pageHeight;
                    FpdfBitmapT bitmap = FPDFBitmapCreateEx(
                            viewportWidth,
                            viewportHeight,
                            (int)FPDFBitmapFormat.BGRA,
                            nint.Zero,
                            default) ?? throw new Exception("failed to create a bitmap object");

                    // Leave out if you want to make the background transparent.
                    FPDFBitmapFillRect(bitmap, default, default, viewportWidth, viewportHeight, color);

                    // |          | a b 0 |
                    // | matrix = | c d 0 |
                    // |          | e f 1 |
                    using FS_MATRIX_ matrix = new();
                    using FS_RECTF_ clipping = new();

                    matrix.A = scale;
                    matrix.B = default;
                    matrix.C = default;
                    matrix.D = scale;
                    matrix.E = 0;
                    matrix.F = 0;

                    clipping.Left = default;
                    clipping.Right = viewportWidth;
                    clipping.Bottom = default;
                    clipping.Top = viewportHeight;

                    FPDF_RenderPageBitmapWithMatrix(bitmap, page, matrix, clipping, (int)RenderFlags.RenderAnnotations);

                    // 修改人：fgz
                    // 修改时间：2026-12-08 14:55
                    // 修改内容：ImageSharp 改为 SkiaSharp 编码 PNG，并补上 PdfImage 的 Dispose，避免 PDFium 位图泄漏。
                    using PdfImage image = new(bitmap, viewportWidth, viewportHeight);
                    using MemoryStream ms1 = new();
                    using SKImage skImage = SKImage.FromBitmap(image.ImageData);
                    using SKData data = skImage.Encode(SKEncodedImageFormat.Png, 100);
                    data.SaveTo(ms1);
                    bytes[index] = ms1.ToArray();
                }
                return bytes;
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
            _ = FPDF_GetLastError();
            return [];
        }
    }
}

