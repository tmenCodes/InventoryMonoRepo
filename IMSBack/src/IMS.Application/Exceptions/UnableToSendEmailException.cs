namespace IMS.Application.Exceptions
{
    public class UnableToSendEmailException : Exception
    {
        private const string UNABLE_TO_SEND_EMAIL_MESSAGE = "There was a problem with the SMTP server when sending an email.";
        public UnableToSendEmailException(string message, Exception innerException) : base(message, innerException) { }
        public UnableToSendEmailException(string message) : base(message) { }
        public UnableToSendEmailException(): base(UNABLE_TO_SEND_EMAIL_MESSAGE) { }
    }
}
