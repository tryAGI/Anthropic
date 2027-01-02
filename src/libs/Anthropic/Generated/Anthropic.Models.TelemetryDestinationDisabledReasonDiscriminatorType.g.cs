
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationDisabledReasonDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Caller,
        /// <summary>
        ///
        /// </summary>
        InvalidAddress,
        /// <summary>
        ///
        /// </summary>
        Redirect,
        /// <summary>
        ///
        /// </summary>
        SustainedFailure,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryDestinationDisabledReasonDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationDisabledReasonDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationDisabledReasonDiscriminatorType.Caller => "caller",
                TelemetryDestinationDisabledReasonDiscriminatorType.InvalidAddress => "invalid_address",
                TelemetryDestinationDisabledReasonDiscriminatorType.Redirect => "redirect",
                TelemetryDestinationDisabledReasonDiscriminatorType.SustainedFailure => "sustained_failure",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationDisabledReasonDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "caller" => TelemetryDestinationDisabledReasonDiscriminatorType.Caller,
                "invalid_address" => TelemetryDestinationDisabledReasonDiscriminatorType.InvalidAddress,
                "redirect" => TelemetryDestinationDisabledReasonDiscriminatorType.Redirect,
                "sustained_failure" => TelemetryDestinationDisabledReasonDiscriminatorType.SustainedFailure,
                _ => null,
            };
        }
    }
}