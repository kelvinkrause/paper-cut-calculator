namespace PaperCutCalculator.Communication.Responses
{
    public class ResponseErrorJson
    {
        private IList<string> _errors;
        public ResponseErrorJson(IList<string> errors) => _errors = errors;
        public ResponseErrorJson(string error) => _errors = new List<string> { error };
        public IList<string> Errors => _errors;
    }
}
