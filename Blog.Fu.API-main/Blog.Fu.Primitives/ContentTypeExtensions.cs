namespace Blog.Fu.Common.Extensions;

// 修改人：fgz
// 修改时间：2026-12-07 11:07
// 修改内容：把纯函数 FindContentTypeBySuffix 从 Blog.Fu.Common 迁到 Primitives。
//           命名空间保持不变，现有 using Blog.Fu.Common.Extensions 的调用方无需改动。
public static class ContentTypeExtensions
{
    public static string FindContentTypeBySuffix(this string suffix)
    {
        return suffix switch
        {
            "jpg" => "image/jpeg",
            "tiff" => "image/tiff",
            "gif" => "image/gif",
            "jfif" => "image/jpeg",
            "png" => "image/png",
            "tif" => "image/tiff",
            "ico" => "image/x-icon",
            "jpeg" => "image/jpeg",
            "wbmp" => "image/vnd.wap.wbmp",
            "fax" => "image/fax",
            "net" => "image/pnetvue",
            "jpe" => "image/jpeg",
            "rp" => "image/vnd.rn-realpix",
            "doc" => "application/msword",
            "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "bin" => "application/octet-stream",
            "exe" => "application/octet-stream",
            "so" => "application/octet-stream",
            "dll" => "application/octet-stream",
            "pdf" => "application/pdf",
            "ai" => "application/postscript",
            "xls" => "application/vnd.ms-excel",
            "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "ppt" => "application/vnd.ms-powerpoint",
            "dir" => "application/x-director",
            "js" => "application/x-javascript",
            "swf" => "application/x-shockwave-flash",
            "xhtml" => "application/xhtml+xml",
            "xht" => "application/xhtml+xml",
            "zip" => "application/zip",
            "mid" => "audio/midi",
            "midi" => "audio/midi",
            "mp3" => "audio/mpeg",
            "rm" => "audio/x-pn-realaudio",
            "rpm" => "audio/x-pn-realaudio-plugin",
            "wav" => "audio/x-wav",
            "bmp" => "image/bmp",
            "css" => "text/css",
            "html" => "text/html",
            "htm" => "text/html",
            "txt" => "text/plain",
            "xsl" => "text/xml",
            "xml" => "text/xml",
            "mpeg" => "video/mpeg",
            "mpg" => "video/mpeg",
            "avi" => "video/x-msvideo",
            "movie" => "video/x-sgi-movie",
            _ => throw new Exception("没有这个文件格式")
        };
    }
}
