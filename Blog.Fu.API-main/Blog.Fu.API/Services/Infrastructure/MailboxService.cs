using Blog.Fu.Common.Helper.Mail;

using System.Net.Mail;

namespace Blog.Fu.API.Services.Infrastructure;

/// <summary>
/// send emails
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="mailboxConfig"></param>
public sealed class MailboxService(MailboxConfig mailboxConfig)
{

    /// <summary>
    /// Send Mail 发送邮件
    /// </summary>
    /// <param name="receiveAddress">收件人</param>
    /// <param name="sendNickName">发送人名称</param>
    /// <param name="title">标题</param>
    /// <param name="content">内容</param>
    /// <param name="isBodyHtml">是否是html格式</param>
    /// <returns></returns>
    public IActionResult SendMail(string receiveAddress,
        string sendNickName,
        string title,
        string content,
        bool isBodyHtml)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 19:08
        // 修改内容：Username 原来取的是收件人地址（SMTP 认证必然失败），改为发件地址；
        //           并补充配置校验，避免空配置时报晦涩的 SMTP 异常。
        if (string.IsNullOrWhiteSpace(mailboxConfig.Host)
            || string.IsNullOrWhiteSpace(mailboxConfig.SendAddress)
            || string.IsNullOrWhiteSpace(mailboxConfig.Password))
        {
            return Error(message: "邮件服务未配置，请设置 Mailbox__Host / Mailbox__SendAddress / Mailbox__Password", state: 503);
        }

        MailSender mailSender = new()
        {
            SendAddress = mailboxConfig.SendAddress,
            SendNickName = sendNickName,
            ReceiveAddress = receiveAddress,
            Host = mailboxConfig.Host,
            Port = mailboxConfig.Port,
            Username = mailboxConfig.SendAddress,
            Password = mailboxConfig.Password,
            Title = title,
            Content = content,
            IsBodyHtml = isBodyHtml,
            MailPriority = MailPriority.Normal
        };
        return MailHelper.Send(mailSender, out string errorMsg) ?
              Success() :
              Error(message: $"邮件发送失败:{errorMsg}", state: 502);
    }

}
