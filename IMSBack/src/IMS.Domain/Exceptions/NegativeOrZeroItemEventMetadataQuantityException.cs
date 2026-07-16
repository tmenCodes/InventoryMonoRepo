namespace IMS.Domain.Exceptions
{
    public class NegativeOrZeroItemEventMetadataQuantityException : Exception
    {
        private const string NEGATIVE_OR_ZERO_METADATA_QUANTITY = "Metadata quantity cannot be <= 0. Unable to process request.";
        public NegativeOrZeroItemEventMetadataQuantityException(string message, Exception innerException) : base(message, innerException) { }
        public NegativeOrZeroItemEventMetadataQuantityException(string message) : base(message) { }
        public NegativeOrZeroItemEventMetadataQuantityException() : base(NEGATIVE_OR_ZERO_METADATA_QUANTITY) { }
    }
}
