namespace IMS.Domain.Exceptions
{
    public class NegativeItemQuantityException : Exception
    {
        private const string NEGATIVE_QUANTITIES_NOT_ALLOWED = "Negative item quantities are not allowed. Unable to process request.";
        public NegativeItemQuantityException(string message, Exception innerException) : base(message, innerException) { }
        public NegativeItemQuantityException(string message) : base(message) { }
        public NegativeItemQuantityException(): base(NEGATIVE_QUANTITIES_NOT_ALLOWED) { }
    }
}
