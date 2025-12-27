namespace ReportHelperAPI.Models
{
    public class APIResponseModel<T>
    {
        public string? Message { get; set; }
        public bool Status { get; set; }
        public T? Data { get; set; }
        public List<ErrorDetailsModel>? Errors { get; set; } = [];
        public static APIResponseModel<T> Success(T data, string? message = null)
        {
            return new APIResponseModel<T>
            {
                Status = true,
                Message = message ?? "Request processed successfully.",
                Data = data
            };
        }

        public static APIResponseModel<T> Fail(string message, List<ErrorDetailsModel>? errors = null)
        {
            return new APIResponseModel<T>
            {
                Status = false,
                Message = message,
                Errors = errors
            };
        }
    }
}
