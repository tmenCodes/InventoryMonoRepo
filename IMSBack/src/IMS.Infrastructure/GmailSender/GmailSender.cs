using IMS.Application.Contracts.Services;
using IMS.Application.Exceptions;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace IMS.Infrastructure.GmailSender
{
    public class GmailSender : IEmailSender
    {
        private const bool SHOULD_USE_SSL = true;
        private const bool SHOULD_DISCONNECT_CLEANLY = true;

        private readonly EmailConfiguration _emailConfig;
        private readonly ILogger<GmailSender> _logger;

        public GmailSender(
            EmailConfiguration emailConfig, 
            ILogger<GmailSender> logger)
        {
            _emailConfig = emailConfig;
            _logger = logger;
        }

        public async Task SendEmail(IEnumerable<string> recepients, string subject, string content)
        {
            MimeMessage message;
            
            message = CreateEmailMessage(recepients, subject, content);
            await Send(message);
        }

        private MimeMessage CreateEmailMessage(IEnumerable<string> recepients, string subject, string content)
        {
            MimeMessage output;
            BodyBuilder bodyBuilder;
            IEnumerable<MailboxAddress> mailboxAddresses;

            output = new MimeMessage();
            bodyBuilder = new BodyBuilder();
            mailboxAddresses = recepients.ToList().Select(recepient => MailboxAddress.Parse(recepient));

            if (mailboxAddresses.TryGetNonEnumeratedCount(out int recepientCount) &&
                recepientCount > 0&& 
                !string.IsNullOrEmpty(content))
            {
                bodyBuilder.HtmlBody = content;

                output.From.Add(MailboxAddress.Parse(_emailConfig.From));
                output.To.AddRange(mailboxAddresses);
                output.Subject = subject;
                output.Body = bodyBuilder.ToMessageBody();
            }

            return output;
        }

        private async Task Send(MimeMessage emailMessage)
        {
            const string OATH2 = "XOAUTH2";

            using (var client = new SmtpClient())
            {
                try
                {
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, SHOULD_USE_SSL);
                    client.AuthenticationMechanisms.Remove(OATH2);
                    await client.AuthenticateAsync(_emailConfig.Username, _emailConfig.Password);

                    await client.SendAsync(emailMessage);
                }
                catch
                {
                    // TODO - BS - create unique exception messages depending on the reason
                    //             for sending email. Use the subject line to encode the
                    //             reason and parse the info here. For example:
                    //             "Item Expired: {Item Name} - {Item Lot Number} - {Item Expiration Date}"
                    throw new UnableToSendEmailException();
                }
                finally
                {
                    await client.DisconnectAsync(SHOULD_DISCONNECT_CLEANLY);
                    client.Dispose();
                }
            }
        }
    }
}
