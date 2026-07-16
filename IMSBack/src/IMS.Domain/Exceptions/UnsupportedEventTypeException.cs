namespace IMS.Domain.Exceptions
{
    public class UnsupportedEventTypeException : Exception
    {
        private const string DEFUALT_UNSUPPORTED_EVENT_TYPE = "Unsupported event type encountered. Unable to process request";
        public UnsupportedEventTypeException(string message, Exception innerException) : base(message, innerException) { }
        public UnsupportedEventTypeException(string message) : base(message) { }
        public UnsupportedEventTypeException(): base(DEFUALT_UNSUPPORTED_EVENT_TYPE) { }
    }
}
