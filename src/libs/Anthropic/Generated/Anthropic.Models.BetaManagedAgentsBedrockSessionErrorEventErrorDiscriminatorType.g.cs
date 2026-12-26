
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        CompactionLimitReachedError,
        /// <summary>
        ///
        /// </summary>
        McpAuthenticationFailedError,
        /// <summary>
        ///
        /// </summary>
        McpConnectionFailedError,
        /// <summary>
        ///
        /// </summary>
        ModelOverloadedError,
        /// <summary>
        ///
        /// </summary>
        ModelRateLimitedError,
        /// <summary>
        ///
        /// </summary>
        ModelRequestFailedError,
        /// <summary>
        ///
        /// </summary>
        MountPathConflictError,
        /// <summary>
        ///
        /// </summary>
        S3AccessDeniedError,
        /// <summary>
        ///
        /// </summary>
        S3CopyError,
        /// <summary>
        ///
        /// </summary>
        S3MountError,
        /// <summary>
        ///
        /// </summary>
        S3NotFoundError,
        /// <summary>
        ///
        /// </summary>
        ToolUseLimitReachedError,
        /// <summary>
        ///
        /// </summary>
        UnknownError,
        /// <summary>
        ///
        /// </summary>
        WorkingDirectoryError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.CompactionLimitReachedError => "compaction_limit_reached_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpAuthenticationFailedError => "mcp_authentication_failed_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpConnectionFailedError => "mcp_connection_failed_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelOverloadedError => "model_overloaded_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRateLimitedError => "model_rate_limited_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRequestFailedError => "model_request_failed_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.MountPathConflictError => "mount_path_conflict_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3AccessDeniedError => "s3_access_denied_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3CopyError => "s3_copy_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3MountError => "s3_mount_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3NotFoundError => "s3_not_found_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ToolUseLimitReachedError => "tool_use_limit_reached_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.UnknownError => "unknown_error",
                BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.WorkingDirectoryError => "working_directory_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "compaction_limit_reached_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.CompactionLimitReachedError,
                "mcp_authentication_failed_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpAuthenticationFailedError,
                "mcp_connection_failed_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpConnectionFailedError,
                "model_overloaded_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelOverloadedError,
                "model_rate_limited_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRateLimitedError,
                "model_request_failed_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRequestFailedError,
                "mount_path_conflict_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.MountPathConflictError,
                "s3_access_denied_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3AccessDeniedError,
                "s3_copy_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3CopyError,
                "s3_mount_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3MountError,
                "s3_not_found_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3NotFoundError,
                "tool_use_limit_reached_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ToolUseLimitReachedError,
                "unknown_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.UnknownError,
                "working_directory_error" => BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.WorkingDirectoryError,
                _ => null,
            };
        }
    }
}