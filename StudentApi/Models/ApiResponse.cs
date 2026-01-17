namespace StudentApi.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int? Count { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public string Version { get; set; } = "old version";
    public int? Port { get; set; }

    public static ApiResponse<T> SuccessResponse(string message, T? data = default, int? count = null, string version = "old version", int? port = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Count = count,
            Version = version,
            Port = port
        };
    }

    public static ApiResponse<T> ErrorResponse(string message, IEnumerable<string>? errors = null, string version = "old version", int? port = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors,
            Version = version,
            Port = port
        };
    }
}

public class ApiResponse : ApiResponse<object>
{
    public new static ApiResponse SuccessResponse(string message, object? data = null, int? count = null, string version = "old version", int? port = null)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Data = data,
            Count = count,
            Version = version,
            Port = port
        };
    }

    public new static ApiResponse ErrorResponse(string message, IEnumerable<string>? errors = null, string version = "old version", int? port = null)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            Errors = errors,
            Version = version,
            Port = port
        };
    }
}
