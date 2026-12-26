
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsSessionAsyncToolsDiscriminatorType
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
    public static class BetaManagedAgentsSessionAsyncToolsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsSessionAsyncToolsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsSessionAsyncToolsDiscriminatorType.Disabled => "disabled",
                BetaManagedAgentsSessionAsyncToolsDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsSessionAsyncToolsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => BetaManagedAgentsSessionAsyncToolsDiscriminatorType.Disabled,
                "enabled" => BetaManagedAgentsSessionAsyncToolsDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}