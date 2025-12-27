namespace ReportHelperAPI.Exceptions
{
    public abstract class BaseAPIException:Exception
    {
        public int StatusCode { get; }
        protected BaseAPIException(string message, int statusCode): base(message)
        {
            StatusCode = statusCode;
        }
    }
}
