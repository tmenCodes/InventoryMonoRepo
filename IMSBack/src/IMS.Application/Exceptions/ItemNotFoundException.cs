namespace IMS.Application.Exceptions
{
    public class ItemNotFoundException : Exception
    {
        private const string ITEM_NOT_FOUND_WITH_ID_MESSAGE = "There was no item found with id: ";
        private const string ITEM_NOT_FOUND_MESSAGE = "There was no item found with the given id.";
        public ItemNotFoundException(string message, Exception innerException) : base(message, innerException) { }
        public ItemNotFoundException(string message) : base(message) { }
        public ItemNotFoundException(Guid id) : base(ITEM_NOT_FOUND_WITH_ID_MESSAGE + id) { }
        public ItemNotFoundException(): base(ITEM_NOT_FOUND_MESSAGE) { }
    }
}
