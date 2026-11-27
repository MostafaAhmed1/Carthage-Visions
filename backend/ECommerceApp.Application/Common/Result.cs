namespace ECommerceApp.Application.Common
{
    public class Result<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; }
        public T? Data { get; init; }

        public Result() { }

        private Result(bool success, string message, T? data = default)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static Result<T> SuccessResult(T data, string message = "Operation succeeded") => new(true, message, data);

        public static Result<T> FailureResult(string message) => new(false, message);
    }
}
