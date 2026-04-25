namespace InnovateTaskManagerApp.Application.Exceptions
{
    public class ApiProblemException : Exception
    {
        public int StatusCode { get; }

        public ApiProblemException(string message, int statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}