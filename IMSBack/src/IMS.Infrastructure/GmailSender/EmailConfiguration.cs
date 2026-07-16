namespace IMS.Infrastructure.GmailSender
{
    public class EmailConfiguration
    {
        public string From { get; init; }
        public string SmtpServer { get; init; }
        public int Port { get; init; }
        public string Username { get; init; }
        public string Password { get; init; }

        public static EmailConfiguration GetDefaultEmailConfiguration()
        {
            return new EmailConfiguration();
        }
    }
}
