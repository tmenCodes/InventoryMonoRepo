using IMS.Application.Contracts.ObjectModels;
using MimeKit;

namespace IMS.Infrastructure.GmailSender
{
    public readonly record struct EmailVO : IEmail
    {
        public List<MailboxAddress> To { get; init; } = new List<MailboxAddress>();
        public string Subject { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;

        public EmailVO(IEnumerable<string> recepients, string subject, string content)
        {
            To = new List<MailboxAddress>();
            To.AddRange(recepients.Select(recepient => new MailboxAddress(string.Empty, recepient)));

            Subject = subject;
            Content = content;
        }
    }
}
