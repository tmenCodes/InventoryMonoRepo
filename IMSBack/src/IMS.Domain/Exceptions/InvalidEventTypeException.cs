namespace IMS.Domain.Exceptions
{
    public class InvalidEventTypeException : Exception
    {
        private const string UNSUPPORTED_EVENT_TYPE = "Unsupported event type encountered. Unable to process request";
        public InvalidEventTypeException(string message, Exception innerException) : base(message, innerException) { }
        public InvalidEventTypeException(string message) : base(message) { }
        public InvalidEventTypeException() : base(UNSUPPORTED_EVENT_TYPE) { }
    }
}
