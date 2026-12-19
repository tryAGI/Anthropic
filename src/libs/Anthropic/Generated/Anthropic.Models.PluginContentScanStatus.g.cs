
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `processing` while a scan runs, `completed` when it ran to completion, `errored` when it could not run. Once a scan of the version has completed, `content_scan` describes the newest completed scan, even while a later scan runs. While the scan outcome cannot be read, `status` is `errored` instead.
    /// </summary>
    public enum PluginContentScanStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Errored,
        /// <summary>
        ///
        /// </summary>
        Processing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginContentScanStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginContentScanStatus value)
        {
            return value switch
            {
                PluginContentScanStatus.Completed => "completed",
                PluginContentScanStatus.Errored => "errored",
                PluginContentScanStatus.Processing => "processing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginContentScanStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => PluginContentScanStatus.Completed,
                "errored" => PluginContentScanStatus.Errored,
                "processing" => PluginContentScanStatus.Processing,
                _ => null,
            };
        }
    }
}