using System.Net;
using System.Net.Mail;
using System.Text;

namespace Blog.Fu.Common.Helper.Mail;

public static class MailHelper
{
    public static bool Send(MailSender sender, out string errorMsg)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 19:06
        // 修改内容：原来只 new SmtpClient(Host)，配置里的 Port/Username 完全没生效，QQ 邮箱在 25 端口必然发信失败；
        //           改为使用配置的端口和用户名（默认回退到发件地址）。
        using SmtpClient client = new(sender.Host, sender.Port > 0 ? sender.Port : 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(sender.Username ?? sender.SendAddress, sender.Password)
        };
        MailAddress from = new(sender.SendAddress, sender.SendNickName, Encoding.UTF8);
        MailAddress to = new(sender.ReceiveAddress, string.Empty, Encoding.UTF8);
        using MailMessage message = new(from, to)
        {
            Body = sender.Content,
            BodyEncoding = Encoding.UTF8,
            Subject = sender.Title,
            SubjectEncoding = Encoding.UTF8,
            IsBodyHtml = sender.IsBodyHtml
        };
        try
        {
            client.Send(message);
            errorMsg = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            errorMsg = ex.Message;
            return false;
        }
    }

    public static async Task<bool> SendAsync(MailSender sender)
    {
        using SmtpClient client = new(sender.Host, sender.Port > 0 ? sender.Port : 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(sender.Username ?? sender.SendAddress, sender.Password)
        };
        MailAddress from = new(sender.SendAddress, sender.SendNickName, Encoding.UTF8);
        MailAddress to = new(sender.ReceiveAddress, string.Empty, Encoding.UTF8);
        using MailMessage message = new(from, to)
        {
            Body = sender.Content,
            BodyEncoding = Encoding.UTF8,
            Subject = sender.Title,
            SubjectEncoding = Encoding.UTF8,
            IsBodyHtml = sender.IsBodyHtml
        };
        try
        {
            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

public class MailSender
{
    public string SendAddress { get; init; } = default!;
    public string? SendNickName { get; init; }
    public string ReceiveAddress { get; init; } = default!;
    public string? Title { get; init; }
    public string? Content { get; init; }
    //public IEnumerable<Attachment>? Attachments { get; set; }
    public bool IsBodyHtml { get; init; }
    public MailPriority MailPriority { get; set; }
    public string Host { get; init; } = null!;
    public int Port { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    //public IEnumerable<string>? Cc { get; set; }
}
public class MailboxConfig
{
    public string Host { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int Port { get; set; }
    public string SendAddress { get; set; } = null!;
}