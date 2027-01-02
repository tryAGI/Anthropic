
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The state of the tool call after this result. `running` keeps the call open, so that later `user` messages can send more results for it. `running` works only for a call to a custom tool that the request defines, and only when the model made that call directly, not from code execution. The request must then declare the `wait_20261101` tool. `completed` and `failed` end the call, and `failed` means the same as `is_error: true`. `status` and `is_error` cannot be sent together. Without `status`, the call ends as `failed` if `is_error` is true, and as `completed` otherwise.
    /// </summary>
    public enum BetaToolResultBlockParamStatus
    {
        /// <summary>
        /// true`. `status` and `is_error` cannot be sent together. Without `status`, the call ends as `failed` if `is_error` is true, and as `completed` otherwise.
        /// </summary>
        Completed,
        /// <summary>
        /// true`. `status` and `is_error` cannot be sent together. Without `status`, the call ends as `failed` if `is_error` is true, and as `completed` otherwise.
        /// </summary>
        Failed,
        /// <summary>
        /// true`. `status` and `is_error` cannot be sent together. Without `status`, the call ends as `failed` if `is_error` is true, and as `completed` otherwise.
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaToolResultBlockParamStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaToolResultBlockParamStatus value)
        {
            return value switch
            {
                BetaToolResultBlockParamStatus.Completed => "completed",
                BetaToolResultBlockParamStatus.Failed => "failed",
                BetaToolResultBlockParamStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaToolResultBlockParamStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => BetaToolResultBlockParamStatus.Completed,
                "failed" => BetaToolResultBlockParamStatus.Failed,
                "running" => BetaToolResultBlockParamStatus.Running,
                _ => null,
            };
        }
    }
}