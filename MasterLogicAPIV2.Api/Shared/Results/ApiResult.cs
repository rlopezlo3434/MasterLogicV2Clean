using System.Text.Json.Serialization;

namespace MasterLogicAPIV2.Shared.Results
{
    public class ApiResult<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; init; }

        [JsonPropertyName("message")]
        public string? Message { get; init; }

        [JsonPropertyName("data")]
        public T? Data { get; init; }

        [JsonPropertyName("errors")]
        public IReadOnlyList<string>? Errors { get; init; }

        public static ApiResult<T> Ok(T data, string? message = null)
        {
            return new ApiResult<T> { Success = true, Data = data, Message = message };
        }

        public static ApiResult<T> Fail(string message, IReadOnlyList<string>? errors = null)
        {
            return new ApiResult<T> { Success = false, Message = message, Errors = errors };
        }
    }
}


