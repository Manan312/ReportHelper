namespace ReportHelperAPI.Exceptions
{
    public class CommonAPIException
    {
    }
    public class NotFoundException : BaseAPIException
    {
        public NotFoundException(string message)
            : base(message, StatusCodes.Status404NotFound) { }
    }

    public class BadRequestException : BaseAPIException
    {
        public BadRequestException(string message)
            : base(message, StatusCodes.Status400BadRequest) { }
    }

    public class UnauthorizedException : BaseAPIException
    {
        public UnauthorizedException(string message)
            : base(message, StatusCodes.Status401Unauthorized) { }
    }
}
