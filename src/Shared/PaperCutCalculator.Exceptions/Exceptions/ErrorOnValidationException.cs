using System.Net;

namespace PaperCutCalculator.Exceptions.Exceptions
{
    public class ErrorOnValidationException : PaperCutCalculateException
    {
        private IList<string> _errorsMessage;
        public ErrorOnValidationException(IList<string> errorMessage) => _errorsMessage = errorMessage;
        public IList<string> ErrorsMessage => _errorsMessage;
        public HttpStatusCode HttpStatusCode => HttpStatusCode.BadRequest;
    }
}
