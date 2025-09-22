namespace MissingNumberSolution.Domain.Exceptions
{
    public class BusinessValidationException : Exception
    {
        public BusinessValidationException(string message, string paramName)
            : base($"{message} (Parameter '{paramName}')")
        {
        }
        public BusinessValidationException(string message, string paramName, Exception innerException)
            : base($"{message} (Parameter '{paramName}')", innerException)
        {
        }
    }
}
