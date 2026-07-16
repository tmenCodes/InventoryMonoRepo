namespace IMS.Application.Contracts.Services
{
    public interface IEmailSender
    {
        Task SendEmail(IEnumerable<string> recepients, string subject, string content);
    }
}
