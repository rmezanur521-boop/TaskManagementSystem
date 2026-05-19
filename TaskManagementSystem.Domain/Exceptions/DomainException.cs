namespace TaskManagement.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }

    public class NotFoundException : DomainException
    {
        public NotFoundException(string entityName, int id)
            : base($"{entityName} with ID {id} was not found.") { }
    }
}