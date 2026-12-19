
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationStateParamsDiscriminatorType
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
    public static class TelemetryDestinationStateParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationStateParamsDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationStateParamsDiscriminatorType.Disabled => "disabled",
                TelemetryDestinationStateParamsDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationStateParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => TelemetryDestinationStateParamsDiscriminatorType.Disabled,
                "enabled" => TelemetryDestinationStateParamsDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}