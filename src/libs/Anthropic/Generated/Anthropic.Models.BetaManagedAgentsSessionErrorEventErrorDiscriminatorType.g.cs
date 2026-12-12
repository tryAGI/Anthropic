
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsSessionErrorEventErrorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        BillingError,
        /// <summary>
        ///
        /// </summary>
        CompactionLimitReachedError,
        /// <summary>
        ///
        /// </summary>
        CredentialHostUnreachableError,
        /// <summary>
        ///
        /// </summary>
        FileNotFoundError,
        /// <summary>
        ///
        /// </summary>
        ImageDimensionsTooLargeError,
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
        MediaDownloadFailedError,
        /// <summary>
        ///
        /// </summary>
        MediaProcessingFailedError,
        /// <summary>
        ///
        /// </summary>
        MediaRejectedError,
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
        RepositoryAuthenticationError,
        /// <summary>
        ///
        /// </summary>
        RepositoryCheckoutError,
        /// <summary>
        ///
        /// </summary>
        RepositoryCloneError,
        /// <summary>
        ///
        /// </summary>
        RepositoryForbiddenError,
        /// <summary>
        ///
        /// </summary>
        RepositoryNotFoundError,
        /// <summary>
        ///
        /// </summary>
        ToolUseLimitReachedError,
        /// <summary>
        ///
        /// </summary>
        UnknownError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsSessionErrorEventErrorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsSessionErrorEventErrorDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.BillingError => "billing_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.CompactionLimitReachedError => "compaction_limit_reached_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.CredentialHostUnreachableError => "credential_host_unreachable_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.FileNotFoundError => "file_not_found_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ImageDimensionsTooLargeError => "image_dimensions_too_large_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.McpAuthenticationFailedError => "mcp_authentication_failed_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.McpConnectionFailedError => "mcp_connection_failed_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaDownloadFailedError => "media_download_failed_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaProcessingFailedError => "media_processing_failed_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaRejectedError => "media_rejected_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelOverloadedError => "model_overloaded_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelRateLimitedError => "model_rate_limited_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelRequestFailedError => "model_request_failed_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryAuthenticationError => "repository_authentication_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryCheckoutError => "repository_checkout_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryCloneError => "repository_clone_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryForbiddenError => "repository_forbidden_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryNotFoundError => "repository_not_found_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ToolUseLimitReachedError => "tool_use_limit_reached_error",
                BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.UnknownError => "unknown_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsSessionErrorEventErrorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "billing_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.BillingError,
                "compaction_limit_reached_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.CompactionLimitReachedError,
                "credential_host_unreachable_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.CredentialHostUnreachableError,
                "file_not_found_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.FileNotFoundError,
                "image_dimensions_too_large_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ImageDimensionsTooLargeError,
                "mcp_authentication_failed_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.McpAuthenticationFailedError,
                "mcp_connection_failed_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.McpConnectionFailedError,
                "media_download_failed_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaDownloadFailedError,
                "media_processing_failed_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaProcessingFailedError,
                "media_rejected_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.MediaRejectedError,
                "model_overloaded_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelOverloadedError,
                "model_rate_limited_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelRateLimitedError,
                "model_request_failed_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ModelRequestFailedError,
                "repository_authentication_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryAuthenticationError,
                "repository_checkout_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryCheckoutError,
                "repository_clone_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryCloneError,
                "repository_forbidden_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryForbiddenError,
                "repository_not_found_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.RepositoryNotFoundError,
                "tool_use_limit_reached_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.ToolUseLimitReachedError,
                "unknown_error" => BetaManagedAgentsSessionErrorEventErrorDiscriminatorType.UnknownError,
                _ => null,
            };
        }
    }
}