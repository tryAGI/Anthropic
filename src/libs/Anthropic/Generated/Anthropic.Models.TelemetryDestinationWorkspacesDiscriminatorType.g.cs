
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationWorkspacesDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Exclude,
        /// <summary>
        ///
        /// </summary>
        Include,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryDestinationWorkspacesDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationWorkspacesDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationWorkspacesDiscriminatorType.All => "all",
                TelemetryDestinationWorkspacesDiscriminatorType.Exclude => "exclude",
                TelemetryDestinationWorkspacesDiscriminatorType.Include => "include",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationWorkspacesDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "all" => TelemetryDestinationWorkspacesDiscriminatorType.All,
                "exclude" => TelemetryDestinationWorkspacesDiscriminatorType.Exclude,
                "include" => TelemetryDestinationWorkspacesDiscriminatorType.Include,
                _ => null,
            };
        }
    }
}