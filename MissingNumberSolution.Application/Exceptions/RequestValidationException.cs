namespace MissingNumberSolution.Application.Exceptions
{
    public class RequestValidationException : Exception
    {
        public RequestValidationException(string message, string paramName)
            : base($"{message} (Parameter '{paramName}')")
        {
        }
        public RequestValidationException(string message, string paramName, Exception innerException)
            : base($"{message} (Parameter '{paramName}')", innerException)
        {
        }
    }
}
