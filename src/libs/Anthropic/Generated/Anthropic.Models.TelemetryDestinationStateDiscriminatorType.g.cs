
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationStateDiscriminatorType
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
    public static class TelemetryDestinationStateDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationStateDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationStateDiscriminatorType.Disabled => "disabled",
                TelemetryDestinationStateDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationStateDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => TelemetryDestinationStateDiscriminatorType.Disabled,
                "enabled" => TelemetryDestinationStateDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}