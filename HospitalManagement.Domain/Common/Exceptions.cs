namespace HospitalManagement.Domain.Common.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
        public NotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ReverseMapException : Exception
    {
        public ReverseMapException(string message) : base(message) { }
        public ReverseMapException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AppointmentConflictException : Exception
    {
        public AppointmentConflictException(string message) : base(message) { }
        public AppointmentConflictException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class BusinessRuleViolationException : Exception
    {
        public BusinessRuleViolationException(string message) : base(message) { }
        public BusinessRuleViolationException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class AppException : Exception
    {
        public AppException(string message) : base(message) { }
        public AppException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class UnauthorizeException : Exception
    {
        public UnauthorizeException(string message) : base(message) { }
        public UnauthorizeException(string message, Exception innerException) : base(message, innerException) { }
    }
}
