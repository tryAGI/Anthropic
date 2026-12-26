
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginMarketplaceSyncStatus
    {
        /// <summary>
        ///
        /// </summary>
        FailedAuth,
        /// <summary>
        ///
        /// </summary>
        FailedContent,
        /// <summary>
        ///
        /// </summary>
        FailedLimits,
        /// <summary>
        ///
        /// </summary>
        FailedTransient,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Success,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginMarketplaceSyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginMarketplaceSyncStatus value)
        {
            return value switch
            {
                PluginMarketplaceSyncStatus.FailedAuth => "failed_auth",
                PluginMarketplaceSyncStatus.FailedContent => "failed_content",
                PluginMarketplaceSyncStatus.FailedLimits => "failed_limits",
                PluginMarketplaceSyncStatus.FailedTransient => "failed_transient",
                PluginMarketplaceSyncStatus.InProgress => "in_progress",
                PluginMarketplaceSyncStatus.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginMarketplaceSyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed_auth" => PluginMarketplaceSyncStatus.FailedAuth,
                "failed_content" => PluginMarketplaceSyncStatus.FailedContent,
                "failed_limits" => PluginMarketplaceSyncStatus.FailedLimits,
                "failed_transient" => PluginMarketplaceSyncStatus.FailedTransient,
                "in_progress" => PluginMarketplaceSyncStatus.InProgress,
                "success" => PluginMarketplaceSyncStatus.Success,
                _ => null,
            };
        }
    }
}