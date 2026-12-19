
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginContentScanAssessment
    {
        /// <summary>
        ///
        /// </summary>
        Fail,
        /// <summary>
        ///
        /// </summary>
        Pass,
        /// <summary>
        ///
        /// </summary>
        Unknown,
        /// <summary>
        ///
        /// </summary>
        Warn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginContentScanAssessmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginContentScanAssessment value)
        {
            return value switch
            {
                PluginContentScanAssessment.Fail => "fail",
                PluginContentScanAssessment.Pass => "pass",
                PluginContentScanAssessment.Unknown => "unknown",
                PluginContentScanAssessment.Warn => "warn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginContentScanAssessment? ToEnum(string value)
        {
            return value switch
            {
                "fail" => PluginContentScanAssessment.Fail,
                "pass" => PluginContentScanAssessment.Pass,
                "unknown" => PluginContentScanAssessment.Unknown,
                "warn" => PluginContentScanAssessment.Warn,
                _ => null,
            };
        }
    }
}