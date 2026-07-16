namespace IMS.Application.Exceptions
{
    public class DepartmentNotFoundException : Exception
    {
        private const string DEPARTMENT_NOT_FOUND_WITH_ID_MESSAGE = "There was no department found with id: ";
        private const string DEPARTMENT_NOT_FOUND_MESSAGE = "There was no department found with the given id.";        
        public DepartmentNotFoundException(string message, Exception innerException) : base(message, innerException) { }
        public DepartmentNotFoundException(string message) : base(message) { }
        public DepartmentNotFoundException(Guid id) : base(DEPARTMENT_NOT_FOUND_WITH_ID_MESSAGE + id) { }
        public DepartmentNotFoundException() : base(DEPARTMENT_NOT_FOUND_MESSAGE) { }
    }
}
