
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationTestResultDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Failure,
        /// <summary>
        ///
        /// </summary>
        Success,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryDestinationTestResultDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationTestResultDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationTestResultDiscriminatorType.Failure => "failure",
                TelemetryDestinationTestResultDiscriminatorType.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationTestResultDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "failure" => TelemetryDestinationTestResultDiscriminatorType.Failure,
                "success" => TelemetryDestinationTestResultDiscriminatorType.Success,
                _ => null,
            };
        }
    }
}