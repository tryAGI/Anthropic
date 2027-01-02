
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType.Disabled => "disabled",
                BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType.Disabled,
                "enabled" => BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}